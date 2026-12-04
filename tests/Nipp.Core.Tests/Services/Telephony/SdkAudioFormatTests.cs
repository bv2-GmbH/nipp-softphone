using Nipp.Core.Services.Telephony;

namespace Nipp.Core.Tests.Services.Telephony;

/// <summary>
/// Ob eine SDK-Protokollzeile das Audioformat eines Geräts nennt (04.12.2026).
///
/// <para><b>Die Zeilen stehen wörtlich</b>, aus <c>nipp-20261204.log</c>
/// kopiert (ohne die Zeitmarke und den Protokollkopf). Ändert eine SDK-Fassung
/// den Wortlaut, steht im Gesprächsbericht danach «?» — und diese Datei ist
/// die Stelle, an der das auffällt. Stufen im Protokoll: <c>initialized</c> als
/// <c>[DBG]</c> (SDK-Stufe Message, nur auf Debug), die <c>Keep</c>-Zeilen als
/// <c>[WRN]</c> (auch im Alltag).</para>
/// </summary>
public class SdkAudioFormatTests
{
    [Fact]
    public void Ausgabe_initialisiert_nennt_Rate_und_Kanaele()
    {
        var f = SdkAudioFormat.Lies(
            "mswasapi: output initialized for [Default Playback] at 48000 Hz, 2 channels, with buffer size 9600 (200 ms), device period is 10, 16-bit frames are on 32 bits");

        Assert.Equal(
            new AudioFormatMeldung(AudioRichtung.Ausgabe, AudioFormatQuelle.Initialisiert, 48000, 2),
            f);
    }

    [Fact]
    public void Eingabe_initialisiert_nennt_Rate_und_Kanaele()
    {
        var f = SdkAudioFormat.Lies(
            "mswasapi: input initialized for [Default Capture] at 48000 Hz, 2 channels, with buffer size 12000 (250 ms), device period is 10, 16-bit frames are on 32 bits");

        Assert.Equal(
            new AudioFormatMeldung(AudioRichtung.Eingabe, AudioFormatQuelle.Initialisiert, 48000, 2),
            f);
    }

    /// <summary>Der Gerätename trägt Klammern und ein «(R)»; die Zahlen dahinter gelten.</summary>
    [Fact]
    public void Ein_langer_Geraetename_stoert_nicht()
    {
        var f = SdkAudioFormat.Lies(
            "mswasapi: output initialized for [Speakers (Qualcomm(R) Aqstic(TM) Audio Adapter Device)] at 48000 Hz, 2 channels, with buffer size 9600 (200 ms), device period is 10, 16-bit frames are on 32 bits");

        Assert.Equal(48000, f!.Value.Hertz);
        Assert.Equal(2, f.Value.Kanaele);
    }

    [Fact]
    public void Keep_Rate_gilt_nicht_die_gewuenschte()
    {
        var f = SdkAudioFormat.Lies(
            "mswasapi: changing output rate to 8000 Hz is not supported by the device. Keep 48000 Hz");

        Assert.Equal(
            new AudioFormatMeldung(AudioRichtung.Ausgabe, AudioFormatQuelle.Beibehalten, 48000, 0),
            f);
    }

    [Fact]
    public void Keep_Kanaele_gilt_nicht_die_gewuenschten()
    {
        var f = SdkAudioFormat.Lies(
            "mswasapi: trying to change output channel to 1 is not supported by the device. Keep 2 channels");

        Assert.Equal(
            new AudioFormatMeldung(AudioRichtung.Ausgabe, AudioFormatQuelle.Beibehalten, 0, 2),
            f);
    }

    [Fact]
    public void Eingabeseite_analog()
    {
        Assert.Equal(
            new AudioFormatMeldung(AudioRichtung.Eingabe, AudioFormatQuelle.Beibehalten, 48000, 0),
            SdkAudioFormat.Lies("mswasapi: changing input rate to 8000 Hz is not supported by the device. Keep 48000 Hz"));
        Assert.Equal(
            new AudioFormatMeldung(AudioRichtung.Eingabe, AudioFormatQuelle.Beibehalten, 0, 2),
            SdkAudioFormat.Lies("mswasapi: trying to change input channel to 1 is not supported by the device. Keep 2 channels"));
    }

    /// <summary>Störungszeilen und fremde Zeilen sind kein Format — und umgekehrt keine Störung.</summary>
    [Fact]
    public void Andere_Zeilen_sind_kein_Format()
    {
        Assert.Null(SdkAudioFormat.Lies(""));
        Assert.Null(SdkAudioFormat.Lies(
            "mswasapi: output buffer was filled with at least 46 ms in the last 5000 ms, asking to drop."));
        Assert.Null(SdkAudioFormat.Lies("MSTicker: late wakeup by 20 ms"));

        // Und die Format-Zeilen zaehlen nicht als Stoerung: es gibt keine neunte Art.
        Assert.Null(SdkStoerung.Lies(
            "mswasapi: changing output rate to 8000 Hz is not supported by the device. Keep 48000 Hz"));
        Assert.Null(SdkStoerung.Lies(
            "mswasapi: output initialized for [Default Playback] at 48000 Hz, 2 channels, with buffer size 9600 (200 ms), device period is 10, 16-bit frames are on 32 bits"));
    }
}
