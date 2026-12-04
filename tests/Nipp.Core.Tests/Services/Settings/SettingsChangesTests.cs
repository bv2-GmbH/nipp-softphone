using Microsoft.Extensions.Logging.Abstractions;
using Nipp.Core.Services.Settings;
using Nipp.Core.Services.Telephony;

namespace Nipp.Core.Tests.Services.Settings;

/// <summary>
/// Welches Feld sich beim Speichern geändert hat (04.12.2026).
///
/// <para><b>Der Befund.</b> Im Protokoll stand bei jedem Speichern nur der
/// Dateiname. Die Echounterdrückung ging seit dem 04.11.2026 mehrfach
/// unbemerkt an und aus, und es war nie zu belegen, wann und durch wen.
/// Geschrieben werden dürfen nur <b>Pfade</b> — nie Werte (§21.2,
/// ADR-022).</para>
/// </summary>
public sealed class SettingsChangesTests
{
    [Fact]
    public void Ein_geaendertes_Feld_ergibt_genau_seinen_Pfad()
    {
        var alt = new NippSettings();
        var neu = alt with { Audio = alt.Audio with { EchoCancellation = !alt.Audio.EchoCancellation } };

        Assert.Equal(["Audio.EchoCancellation"], SettingsChanges.Paths(alt, neu));
    }

    [Fact]
    public void Nichts_geaendert_ergibt_keine_Pfade()
    {
        var alt = new NippSettings();

        Assert.Empty(SettingsChanges.Paths(alt, alt with { }));
    }

    [Fact]
    public void Die_Buchfuehrung_UserOverrides_ist_kein_Feld()
    {
        var alt = new NippSettings();
        var neu = alt with { UserOverrides = ["Audio.EchoCancellation"] };

        Assert.Empty(SettingsChanges.Paths(alt, neu));
    }

    [Fact]
    public void Ein_geaendertes_Passwort_ergibt_den_Pfad_aber_nie_den_Wert()
    {
        const string geheim = "Streng-Geheim-4711";

        var konto = new SipAccountSettings { Username = "151", Domain = "pbx.test", Password = "alt" };
        var alt = new NippSettings { Accounts = [konto] };
        var neu = alt with { Accounts = [konto with { Password = geheim }] };

        var pfade = SettingsChanges.Paths(alt, neu);

        Assert.Contains("Accounts[0].Password", pfade);

        var zeile = SettingsChanges.Describe(pfade);
        Assert.DoesNotContain(geheim, zeile);
        Assert.DoesNotContain("alt", zeile.Replace("Accounts[0].Password", string.Empty));
    }

    [Fact]
    public void Eine_Liste_anderer_Laenge_wird_als_Ganzes_gemeldet()
    {
        var alt = new NippSettings();
        var neu = alt with
        {
            Contacts = alt.Contacts with
            {
                Team = [new TeamExtension("Frau Muster", "200")],
            },
        };

        var pfade = SettingsChanges.Paths(alt, neu);

        Assert.Contains("Contacts.Team", pfade);
        Assert.DoesNotContain("Muster", SettingsChanges.Describe(pfade));
    }

    [Fact]
    public void Die_Zeile_ist_auf_zwanzig_Pfade_gedeckelt()
    {
        var pfade = Enumerable.Range(0, 27).Select(i => $"Feld{i}").ToList();

        var zeile = SettingsChanges.Describe(pfade);

        Assert.EndsWith(" und 7 weitere", zeile);
        Assert.Contains("Feld19", zeile);
        Assert.DoesNotContain("Feld20", zeile);
    }

    [Fact]
    public void Eine_leere_Liste_wird_benannt_statt_leer_gelassen()
    {
        Assert.False(string.IsNullOrWhiteSpace(SettingsChanges.Describe([])));
    }

    [Fact]
    public void Speichern_schreibt_eine_Zeile_mit_Herkunft_und_Pfad_ohne_Wert()
    {
        var verzeichnis = Path.Combine(Path.GetTempPath(), "nipp-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(verzeichnis);

        try
        {
            var logger = new SammelLogger();
            var dienst = new SettingsService(
                new SecretStore(NullLogger<SecretStore>.Instance, Path.Combine(verzeichnis, "secrets.dat")),
                logger,
                Path.Combine(verzeichnis, "settings.json"));

            dienst.Save(dienst.Current with
            {
                Audio = dienst.Current.Audio with { OutputDeviceId = "Geheimes-Geraet-42" },
            });

            var zeilen = logger.Zeilen.Where(z => z.Contains("Audio.OutputDeviceId")).ToList();

            Assert.Single(zeilen);
            Assert.Contains("Save", zeilen[0]);
            Assert.DoesNotContain("Geheimes-Geraet-42", zeilen[0]);

            dienst.SaveViewState(dienst.Current with
            {
                Audio = dienst.Current.Audio with { PlaybackVolume = 31 },
            });

            Assert.Contains(logger.Zeilen, z => z.Contains("SaveViewState") && z.Contains("Audio.PlaybackVolume"));
        }
        finally
        {
            Directory.Delete(verzeichnis, recursive: true);
        }
    }

    private sealed class SammelLogger : Microsoft.Extensions.Logging.ILogger<SettingsService>
    {
        public List<string> Zeilen { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel) => true;

        public void Log<TState>(
            Microsoft.Extensions.Logging.LogLevel logLevel,
            Microsoft.Extensions.Logging.EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Zeilen.Add(formatter(state, exception));
    }
}
