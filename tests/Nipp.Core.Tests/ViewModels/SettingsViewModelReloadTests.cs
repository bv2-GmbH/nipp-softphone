using Microsoft.Extensions.Logging.Abstractions;
using Nipp.Core.Services.Settings;
using Nipp.Core.Services.Telephony;
using Nipp.Core.Services.Telephony.Model;
using Nipp.Core.Services.Updates;
using Nipp.Core.Services.Windows;
using Nipp.Core.ViewModels;
using NSubstitute;

namespace Nipp.Core.Tests.ViewModels;

/// <summary>
/// Das Einstellungs-ViewModel zieht eine fremde Änderung nach (04.12.2026,
/// vermutet, nicht am laufenden Programm gemessen).
///
/// <para><b>Der Fall.</b> Das ViewModel ist ein Singleton und las die
/// Einstellungen nur im Konstruktor; <c>Compose()</c> baut alle Felder, die es
/// führt, aus dem eigenen Stand. Stellte jemand im Infobereich das Audiogerät
/// um, schrieb die nächste Änderung auf der Einstellungsseite das alte Gerät
/// zurück. Geprüft wird die ganze Kette über echte Dienste; nur
/// <c>ISipService</c> ist ein Ersatz.</para>
/// </summary>
public sealed class SettingsViewModelReloadTests : IDisposable
{
    private readonly string _verzeichnis = Path.Combine(
        Path.GetTempPath(),
        "nipp-tests",
        Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_verzeichnis))
        {
            Directory.Delete(_verzeichnis, recursive: true);
        }
    }

    private (SettingsService Dienst, SettingsViewModel Modell) Aufbau()
    {
        Directory.CreateDirectory(_verzeichnis);

        var secrets = new SecretStore(
            NullLogger<SecretStore>.Instance,
            Path.Combine(_verzeichnis, "secrets.dat"));

        var dienst = new SettingsService(
            secrets,
            NullLogger<SettingsService>.Instance,
            Path.Combine(_verzeichnis, "settings.json"));

        // Kein Zugriff auf das Benutzerprofil: der Aufnahmeordner liegt im
        // Temp-Verzeichnis, und das Gerät "A" ist gewählt.
        dienst.Save(dienst.Current with
        {
            Advanced = dienst.Current.Advanced with
            {
                RecordingDirectory = Path.Combine(_verzeichnis, "aufnahmen"),
            },
            Audio = dienst.Current.Audio with { OutputDeviceId = "A" },
        });

        var sip = Substitute.For<ISipService>();
        sip.Accounts.Returns([]);
        sip.GetAudioDevices().Returns(
        [
            new AudioDeviceInfo("A", "Gerät A", CanRecord: true, CanPlay: true),
            new AudioDeviceInfo("B", "Gerät B", CanRecord: true, CanPlay: true),
        ]);

        var modell = new SettingsViewModel(
            dienst,
            secrets,
            new PolicyService(),
            sip,
            new GlobalHotkeyService(NullLogger<GlobalHotkeyService>.Instance),
            new UpdateService(
                NullLogger<UpdateService>.Instance,
                Substitute.For<IUpdateGateway>(),
                () => false),
            NullLogger<SettingsViewModel>.Instance);

        return (dienst, modell);
    }

    [Fact]
    public void Eine_fremde_Aenderung_geht_beim_naechsten_Speichern_nicht_verloren()
    {
        var (dienst, modell) = Aufbau();

        // Das Infobereich-Menü stellt das Audiogerät um.
        dienst.Save(dienst.Current with
        {
            Audio = dienst.Current.Audio with { OutputDeviceId = "B" },
        });

        Assert.True(modell.ReloadIfChangedElsewhere());
        Assert.Equal("B", modell.SelectedOutput?.Id);

        // Danach ändert der Benutzer etwas anderes auf der Seite.
        modell.EchoCancellation = !modell.EchoCancellation;

        Assert.Equal("B", dienst.Current.Audio.OutputDeviceId);
        Assert.Equal(modell.EchoCancellation, dienst.Current.Audio.EchoCancellation);
    }

    [Fact]
    public void Ohne_Nachladen_ginge_die_fremde_Aenderung_verloren()
    {
        // Die Gegenprobe: ohne den Aufruf schreibt das ViewModel das alte
        // Gerät zurück — das ist der Befund, nicht das gewünschte Verhalten.
        var (dienst, modell) = Aufbau();

        dienst.Save(dienst.Current with
        {
            Audio = dienst.Current.Audio with { OutputDeviceId = "B" },
        });

        modell.EchoCancellation = !modell.EchoCancellation;

        Assert.Equal("A", dienst.Current.Audio.OutputDeviceId);
    }

    [Fact]
    public void Eine_eigene_Aenderung_loest_kein_Nachladen_aus()
    {
        var (_, modell) = Aufbau();

        modell.EchoCancellation = !modell.EchoCancellation;

        Assert.False(modell.ReloadIfChangedElsewhere());
    }

    [Fact]
    public void Ein_Nachladen_laesst_Meldung_und_Fehler_stehen()
    {
        var (dienst, modell) = Aufbau();

        modell.Message = "Einstellungen übernommen.";
        modell.Error = "Etwas ist schiefgegangen.";

        dienst.Save(dienst.Current with
        {
            Audio = dienst.Current.Audio with { OutputDeviceId = "B" },
        });

        Assert.True(modell.ReloadIfChangedElsewhere());
        Assert.Equal("Einstellungen übernommen.", modell.Message);
        Assert.Equal("Etwas ist schiefgegangen.", modell.Error);
    }

    [Fact]
    public void Nach_einem_Nachladen_wirkt_ein_Codec_Schalter_weiter()
    {
        // Die Codec-Zeilen werden beim Nachladen neu gebaut; ihr Abonnement
        // muss an den neuen hängen (OnCodecsChanged), sonst schriebe das
        // Umschalten nichts.
        var (dienst, modell) = Aufbau();

        dienst.Save(dienst.Current with
        {
            Audio = dienst.Current.Audio with { OutputDeviceId = "B" },
        });

        Assert.True(modell.ReloadIfChangedElsewhere());

        var codec = modell.Codecs.First(c => c.IsEnabled);
        codec.IsEnabled = false;

        Assert.DoesNotContain(codec.Name, dienst.Current.Codecs.Enabled, StringComparer.OrdinalIgnoreCase);
        Assert.Equal("B", dienst.Current.Audio.OutputDeviceId);
    }
}
