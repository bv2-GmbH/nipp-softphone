using System.Globalization;

namespace Nipp.Core.Services.Telephony;

/// <summary>Auf welcher Seite des Audiogeräts ein Format gilt.</summary>
public enum AudioRichtung
{
    /// <summary>Wiedergabe (Lautsprecher, Kopfhörer).</summary>
    Ausgabe,

    /// <summary>Aufnahme (Mikrofon).</summary>
    Eingabe,
}

/// <summary>Woher ein Format stammt; die Quelle entscheidet, was Vorrang hat.</summary>
public enum AudioFormatQuelle
{
    /// <summary>
    /// <c>mswasapi: output initialized for […] at 48000 Hz, 2 channels, …</c> —
    /// was das Gerät tatsächlich geöffnet hat. Das SDK schreibt die Zeile auf
    /// Stufe <c>Message</c>, sie kommt also <b>nur auf Debug</b> durch.
    /// </summary>
    Initialisiert,

    /// <summary>
    /// <c>mswasapi: changing output rate to 8000 Hz is not supported by the
    /// device. Keep 48000 Hz</c> (und die Kanalzeile dazu), als <c>Warning</c>
    /// gemeldet und damit auch im Alltag da. Trägt <b>nur eines</b> von beidem:
    /// Rate <b>oder</b> Kanäle, das andere ist <c>0</c>.
    /// </summary>
    Beibehalten,
}

/// <summary>
/// Ein Audioformat, wie das SDK es für ein Gerät meldet. <c>0</c> heisst: die
/// Zeile hat es nicht gesagt.
/// </summary>
public readonly record struct AudioFormatMeldung(
    AudioRichtung Richtung,
    AudioFormatQuelle Quelle,
    int Hertz,
    int Kanaele);

/// <summary>
/// Liest aus einer SDK-Protokollzeile, mit welcher Rate und Kanalzahl das
/// Audiogerät läuft (04.12.2026).
///
/// <para><b>Warum das gebraucht wird.</b> Über vierzehn Tage (22.11. bis
/// 04.12.2026) hingen die Verwürfe fast nur am Ausgabegerät: bei Ausgabe mit
/// 48000 Hz und zwei Kanälen 37 Gespräche mit 10,85 Verwürfen je Minute
/// (rund einer alle fünf Sekunden), bei 16000 Hz und einem Kanal 12 Gespräche
/// mit 0,03 je Minute, beim Jabra mit 16000 Hz 1,46. Hörbar war keiner
/// (<c>Hoerbar 0</c>). <b>Ohne die Rate sieht <c>ProMin</c> wie
/// Gesprächsqualität aus</b> und wird falsch gedeutet.</para>
///
/// <para><b>Eine Eigenschaft, keine Störung.</b> Darum steht das hier und
/// nicht in <see cref="SdkStoerung"/>: dort zählt jede Art, hier hat ein
/// Gespräch ein Format. Eine neunte Störungsart wäre falsch.</para>
///
/// <para><b>Die Wortlaute</b> stammen aus den Protokollen vom 22.11. bis
/// 04.12.2026 und stehen in <c>SdkAudioFormatTests</c> wörtlich. Ändert eine
/// SDK-Fassung sie, steht im Bericht <c>?</c> — das ist gewollt und besser
/// als eine erfundene Rate.</para>
/// </summary>
public static class SdkAudioFormat
{
    /// <summary>
    /// Prüft eine SDK-Zeile. <c>null</c> heisst: kein Audioformat — der
    /// weitaus häufigste Fall, die Prüfung läuft über jede Zeile.
    /// </summary>
    public static AudioFormatMeldung? Lies(string zeile)
    {
        if (string.IsNullOrEmpty(zeile)
            || !zeile.Contains("mswasapi: ", StringComparison.Ordinal))
        {
            return null;
        }

        foreach (var (wort, richtung) in Seiten)
        {
            // «output initialized for [Name] at 48000 Hz, 2 channels, with
            // buffer size 9600 (200 ms), …». Rückwärts vom «with buffer size»
            // gelesen, weil der Gerätename in den Klammern alles enthalten
            // kann, auch « at » oder « Hz, ».
            if (zeile.Contains($"mswasapi: {wort} initialized for", StringComparison.Ordinal))
            {
                var ende = zeile.IndexOf(", with buffer size", StringComparison.Ordinal);

                if (ende < 0)
                {
                    return null;
                }

                var vorne = zeile[..ende];
                var hertz = ZahlVorLetztem(vorne, " Hz, ");
                var kanaele = ZahlVorLetztem(vorne + " ", " channels ");

                return hertz > 0 || kanaele > 0
                    ? new AudioFormatMeldung(richtung, AudioFormatQuelle.Initialisiert, hertz, kanaele)
                    : null;
            }

            // «changing output rate to 8000 Hz is not supported by the device.
            // Keep 48000 Hz» — die Zahl nach «Keep» gilt, nicht die erste.
            if (zeile.Contains($"mswasapi: changing {wort} rate to", StringComparison.Ordinal))
            {
                var hertz = ZahlNach(zeile, "Keep ");

                return hertz > 0
                    ? new AudioFormatMeldung(richtung, AudioFormatQuelle.Beibehalten, hertz, 0)
                    : null;
            }

            // «trying to change output channel to 1 is not supported by the
            // device. Keep 2 channels».
            if (zeile.Contains($"mswasapi: trying to change {wort} channel to", StringComparison.Ordinal))
            {
                var kanaele = ZahlNach(zeile, "Keep ");

                return kanaele > 0
                    ? new AudioFormatMeldung(richtung, AudioFormatQuelle.Beibehalten, 0, kanaele)
                    : null;
            }
        }

        return null;
    }

    private static readonly (string Wort, AudioRichtung Richtung)[] Seiten =
    [
        ("output", AudioRichtung.Ausgabe),
        ("input", AudioRichtung.Eingabe),
    ];

    private static int ZahlVorLetztem(string text, string anker)
    {
        var ende = text.LastIndexOf(anker, StringComparison.Ordinal);

        if (ende <= 0)
        {
            return 0;
        }

        var start = ende;

        while (start > 0 && char.IsAsciiDigit(text[start - 1]))
        {
            start--;
        }

        return Teil(text, start, ende);
    }

    private static int ZahlNach(string text, string anker)
    {
        var start = text.IndexOf(anker, StringComparison.Ordinal);

        if (start < 0)
        {
            return 0;
        }

        start += anker.Length;
        var ende = start;

        while (ende < text.Length && char.IsAsciiDigit(text[ende]))
        {
            ende++;
        }

        return Teil(text, start, ende);
    }

    private static int Teil(string text, int start, int ende) =>
        ende > start
        && int.TryParse(
            text.AsSpan(start, ende - start),
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out var wert)
            ? wert
            : 0;
}
