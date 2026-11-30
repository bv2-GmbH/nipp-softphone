using Microsoft.Extensions.Logging.Abstractions;
using Nipp.Core.Services.Contacts;
using Nipp.Core.Services.Integrations.Context;
using Nipp.Core.Services.Settings;
using Nipp.Core.Services.Telephony;
using Nipp.Core.Services.Telephony.Model;
using Nipp.Core.ViewModels;
using NSubstitute;

namespace Nipp.Core.Tests.ViewModels;

/// <summary>
/// Die Zustandsmaschine der Gesprächsansicht (§8.2).
///
/// <b>Warum es diese Tests gibt.</b> Genau hier lagen die drei Fehler, die
/// erst die Abnahme vom 04.09.2026 zeigen konnte: die Ansicht blieb leer, wenn
/// ein Anruf schon lief; sie wurde leer, sobald man „Halten" drückte; und die
/// Auswahl ging bei jedem Zustandswechsel verloren, weil <c>CallInfo</c>
/// unveränderlich ist und die Instanz getauscht wird. Alle drei sind behoben —
/// ohne Test bleibt das aber nur bis zur nächsten Änderung so.
///
/// Möglich ist das, weil <c>ISipService</c> die SDK-Grenze markiert (§6): der
/// Dienst lässt sich vollständig ersetzen.
/// </summary>
public sealed class ActiveCallViewModelTests
{
    private static CallInfo Call(
        CallHandle handle,
        CallStatus status = CallStatus.Connected,
        string number = "0791234567",
        bool muted = false,
        CallDirection direction = CallDirection.Outgoing) =>
        new(
            Handle: handle,
            RemoteNumber: number,
            RemoteDisplayName: null,
            Direction: direction,
            Status: status,
            StatusMessage: null,
            StartedAt: DateTimeOffset.UtcNow,
            ConnectedAt: status == CallStatus.Connected ? DateTimeOffset.UtcNow : null,
            IsMuted: muted,
            IsRecording: false,
            Codec: "PCMU",
            Encryption: MediaEncryptionMode.None);

    private static ISipService Service(params CallInfo[] active)
    {
        var sip = Substitute.For<ISipService>();
        sip.ActiveCalls.Returns(active);
        return sip;
    }

    /// <summary>
    /// Kontakte und Präsenz braucht das ViewModel seit §22.1 für die
    /// Vorschlagsliste beim Weiterleiten. Beide bekommen hier einen leeren
    /// Stand: die Tests hier prüfen die Zustandsmaschine des Gesprächs, nicht
    /// die Vorschläge, und ein Store ohne Quellen liefert eine leere Liste,
    /// ohne irgendetwas anzufassen.
    ///
    /// <b>Der Pfad kommt aus dem temporären Verzeichnis</b> — kein Test darf
    /// auf die Einstellungen des angemeldeten Benutzers greifen
    /// (<c>TestIsolationTests</c>).
    /// </summary>
    private static ActiveCallViewModel Create(ISipService sip)
    {
        var verzeichnis = Path.Combine(
            Path.GetTempPath(),
            "nipp-tests",
            Guid.NewGuid().ToString("N"));

        var einstellungen = new SettingsService(
            new SecretStore(NullLogger<SecretStore>.Instance, Path.Combine(verzeichnis, "secrets.dat")),
            NullLogger<SettingsService>.Instance,
            Path.Combine(verzeichnis, "settings.json"));

        var kontakte = new ContactStore([], einstellungen, NullLogger<ContactStore>.Instance);

        return new ActiveCallViewModel(
            sip,
            kontakte,
            new BlfService(sip, kontakte, einstellungen, NullLogger<BlfService>.Instance),

            // Ohne Kontextquelle: die Tests hier pruefen die Zustandsmaschine,
            // nicht die Namensaufloesung. Die hat eigene Tests.
            new CallPartyResolver(new ClipResolver(kontakte)),

            // Seit ADR-046 laesst sich das Wiedergabegeraet auch im Gespraech
            // waehlen; das geht ueber die Einstellungen, wie ueberall sonst.
            einstellungen,
            NullLogger<ActiveCallViewModel>.Instance);
    }

    [Fact]
    public void Ein_bereits_laufendes_Gespraech_wird_uebernommen()
    {
        // Der Fehler aus der Abnahme: das ViewModel entstand erst beim Öffnen
        // der Seite und hatte die Ereignisse des laufenden Anrufs nie gesehen.
        var handle = CallHandle.New();
        var model = Create(Service(Call(handle)));

        Assert.True(model.HasCall);
        Assert.Equal(handle, model.SelectedCall?.Handle);
    }

    [Fact]
    public void Die_Auswahl_ueberlebt_einen_Zustandswechsel()
    {
        // CallInfo ist unveränderlich: „Halten" tauscht die Instanz aus. Wird
        // die Auswahl über die Referenz geführt, ist die Ansicht danach leer.
        var handle = CallHandle.New();
        var sip = Service(Call(handle));
        var model = Create(sip);

        sip.CallStateChanged += Raise.Event<EventHandler<CallStateEventArgs>>(
            sip,
            new CallStateEventArgs(Call(handle, CallStatus.OnHold), CallStatus.Connected));

        Assert.Equal(handle, model.SelectedCall?.Handle);
        Assert.True(model.IsOnHold);
        Assert.Single(model.Calls);
    }

    [Fact]
    public void Ein_zweites_Gespraech_reisst_die_Ansicht_nicht_weg()
    {
        var first = CallHandle.New();
        var second = CallHandle.New();
        var sip = Service(Call(first));
        var model = Create(sip);

        sip.CallStateChanged += Raise.Event<EventHandler<CallStateEventArgs>>(
            sip,
            new CallStateEventArgs(
                Call(second, CallStatus.Incoming, direction: CallDirection.Incoming),
                CallStatus.Incoming));

        Assert.Equal(2, model.Calls.Count);
        Assert.True(model.CanSwap);
        Assert.True(model.CanTransferAttended);

        // Die Wahl bleibt beim laufenden Gespräch.
        //
        // <b>Die Richtung steht hier seit dem 23.09.2026 ausdrücklich da.</b>
        // Der Helfer setzte sie pauschal auf ausgehend, und das fiel nicht
        // auf, solange sie niemanden interessierte — dieser Test meinte aber
        // immer schon den eingehenden Anruf, der die Ansicht nicht wegreissen
        // soll. Für den ausgehenden gilt das Gegenteil, siehe den Test
        // darunter.
        Assert.Equal(first, model.SelectedCall?.Handle);
    }

    /// <summary>
    /// Wer selbst wählt, landet auch dort (T322).
    ///
    /// <para>Beim begleiteten Vermitteln blieb die Auswahl am 23.09.2026 auf
    /// dem gehaltenen ersten Gespräch, während der Rückfrageanruf klingelte —
    /// «Auflegen» beendete damit den Anrufer statt der Rückfrage.</para>
    /// </summary>
    [Fact]
    public void Ein_selbst_aufgebauter_Anruf_wird_gewaehlt()
    {
        var first = CallHandle.New();
        var second = CallHandle.New();
        var sip = Service(Call(first, CallStatus.OnHold));
        var model = Create(sip);

        sip.CallStateChanged += Raise.Event<EventHandler<CallStateEventArgs>>(
            sip,
            new CallStateEventArgs(
                Call(second, CallStatus.Dialing, direction: CallDirection.Outgoing),
                CallStatus.Dialing));

        Assert.Equal(2, model.Calls.Count);
        Assert.Equal(second, model.SelectedCall?.Handle);
    }

    [Fact]
    public void Endet_das_gewaehlte_Gespraech_rueckt_das_andere_nach()
    {
        var first = CallHandle.New();
        var second = CallHandle.New();
        var sip = Service(Call(first), Call(second));
        var model = Create(sip);

        Assert.Equal(first, model.SelectedCall?.Handle);

        sip.CallStateChanged += Raise.Event<EventHandler<CallStateEventArgs>>(
            sip,
            new CallStateEventArgs(Call(first, CallStatus.Ended), CallStatus.Connected));

        Assert.Equal(second, model.SelectedCall?.Handle);
        Assert.False(model.CanSwap);
    }

    [Fact]
    public async Task Makeln_haelt_zuerst_und_holt_dann()
    {
        // Umgekehrt gäbe es kurz zwei aktive Gespräche — also zwei offene
        // Mikrofone.
        var first = CallHandle.New();
        var second = CallHandle.New();
        var sip = Service(Call(first), Call(second, CallStatus.OnHold));
        var model = Create(sip);

        await model.SwapCommand.ExecuteAsync(null);

        await sip.Received(1).SetHoldAsync(first, true, Arg.Any<CancellationToken>());
        await sip.Received(1).SetHoldAsync(second, false, Arg.Any<CancellationToken>());
        Assert.Equal(second, model.SelectedCall?.Handle);
    }

    [Fact]
    public async Task Stumm_gilt_nur_dem_gewaehlten_Gespraech()
    {
        var first = CallHandle.New();
        var second = CallHandle.New();
        var sip = Service(Call(first), Call(second));
        var model = Create(sip);

        await model.ToggleMuteCommand.ExecuteAsync(null);

        await sip.Received(1).SetMutedAsync(first, true, Arg.Any<CancellationToken>());
        await sip.DidNotReceive().SetMutedAsync(second, Arg.Any<bool>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Eine_gescheiterte_Weiterleitung_wird_gemeldet()
    {
        // §15 und der Review-Befund: LastError wurde gesetzt und nirgends
        // angezeigt. Die Anzeige hängt jetzt daran — der Wert muss stimmen.
        var handle = CallHandle.New();
        var sip = Service(Call(handle));

        sip.TransferAsync(
                Arg.Any<CallHandle>(),
                Arg.Any<string>(),
                Arg.Any<TransferMode>(),
                Arg.Any<CancellationToken>())
            .Returns(_ => throw new InvalidOperationException("Kein zweites Gespräch."));

        var model = Create(sip);
        model.TransferTarget = "151";

        await model.TransferBlindCommand.ExecuteAsync(null);

        Assert.Equal("Kein zweites Gespräch.", model.LastError);
    }

    private static ActiveCallViewModel MitAnklopfer(
        out ISipService sip, out CallHandle laufend, out CallHandle wartend)
    {
        laufend = CallHandle.New();
        wartend = CallHandle.New();
        sip = Service(Call(laufend));
        var model = Create(sip);

        sip.CallStateChanged += Raise.Event<EventHandler<CallStateEventArgs>>(
            sip,
            new CallStateEventArgs(
                Call(wartend, CallStatus.Incoming, direction: CallDirection.Incoming),
                CallStatus.Incoming));

        return model;
    }

    [Fact]
    public void Ein_wartender_Anruf_ist_sichtbar_und_die_Auswahl_bleibt()
    {
        var model = MitAnklopfer(out _, out var laufend, out var wartend);

        Assert.Equal(laufend, model.SelectedCall?.Handle);
        Assert.True(model.HasWaitingCall);
        Assert.Equal(wartend, model.WaitingRow?.Handle);
    }

    [Fact]
    public void Ohne_zweiten_Anruf_wartet_keiner()
    {
        var model = Create(Service(Call(CallHandle.New())));

        Assert.False(model.HasWaitingCall);
        Assert.Null(model.WaitingRow);
    }

    [Fact]
    public void Ein_einziger_eingehender_Anruf_ist_kein_wartender()
    {
        // Er ist selbst gewaehlt; dafuer gilt der normale Annehmen-Knopf.
        var model = Create(Service(Call(CallHandle.New(), CallStatus.Incoming, direction: CallDirection.Incoming)));

        Assert.False(model.HasWaitingCall);
    }

    [Fact]
    public async Task Wartenden_annehmen_nimmt_ihn_an_und_waehlt_ihn()
    {
        var model = MitAnklopfer(out var sip, out var laufend, out var wartend);

        await model.AcceptWaitingCommand.ExecuteAsync(null);

        await sip.Received(1).AcceptAsync(wartend, Arg.Any<CancellationToken>());
        await sip.DidNotReceive().SetHoldAsync(Arg.Any<CallHandle>(), Arg.Any<bool>(), Arg.Any<CancellationToken>());
        Assert.Equal(wartend, model.SelectedCall?.Handle);
        _ = laufend;
    }

    [Fact]
    public async Task Wartenden_abweisen_legt_nur_ihn_auf()
    {
        var model = MitAnklopfer(out var sip, out var laufend, out var wartend);

        await model.DeclineWaitingCommand.ExecuteAsync(null);

        await sip.Received(1).HangUpAsync(wartend, Arg.Any<CancellationToken>());
        await sip.DidNotReceive().HangUpAsync(laufend, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Makeln_mit_klingelndem_Anruf_nimmt_an_statt_nur_zu_halten()
    {
        var model = MitAnklopfer(out var sip, out _, out var wartend);

        await model.SwapCommand.ExecuteAsync(null);

        await sip.Received(1).AcceptAsync(wartend, Arg.Any<CancellationToken>());
        await sip.DidNotReceive().SetHoldAsync(Arg.Any<CallHandle>(), Arg.Any<bool>(), Arg.Any<CancellationToken>());
        Assert.Equal(wartend, model.SelectedCall?.Handle);
    }

    [Fact]
    public void Ein_leeres_Auswaehlen_leert_die_Ansicht_nicht()
    {
        // Eine ListView verliert ihre Auswahl beim Austausch der Instanz und
        // meldet null zurück. Das ist keine Benutzeraktion.
        var handle = CallHandle.New();
        var model = Create(Service(Call(handle)));

        model.SelectCall(null);

        Assert.Equal(handle, model.SelectedCall?.Handle);
    }
}
