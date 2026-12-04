using Nipp.Core.Services.Telephony.Model;

namespace Nipp.Core.Services.Telephony;

/// <summary>
/// Sammelt über ein Gespräch hinweg, was danach zur Beurteilung gebraucht
/// wird, und fasst es in einen Satz Zahlen (§8.2, ADR-077).
///
/// <para><b>Warum es das gibt.</b> Am 08.10.2026 ist eine gemeldete
/// Sprachqualität («ein paar Mal Probleme, vor allem beim letzten Call») aus
/// 57 MB Rohprotokoll von Hand rekonstruiert worden — Gespräche aus
/// Zustandswechseln zusammengesucht, Störungen über Zeitfenster zugeordnet,
/// Verlustwerte aus verstreuten Analysatorzeilen gelesen. Das hat eine Stunde
/// gekostet und ist jedes Mal neu zu tun. <b>Die Zahlen waren alle da, nur
/// nicht an einer Stelle.</b></para>
///
/// <para><b>Was hier bewusst nicht entschieden wird:</b> ob ein Gespräch gut
/// war. Der Bericht urteilt nicht und stuft nicht ein — dafür gibt es
/// <see cref="CallQuality.Rating"/> in der Oberfläche, und das beantwortet
/// eine andere Frage (was der Benutzer <i>jetzt</i> sieht). Hier stehen die
/// Messwerte, damit jemand sie später vergleichen kann. <b>Ein Mittelwert und
/// ein Maximum beantworten nie dieselbe Frage</b> (CLAUDE.md, 16.09.2026),
/// deshalb trägt der Bericht beide.</para>
/// </summary>
public sealed class GespraechsBericht
{
    private readonly List<CallQuality> _messungen = [];
    private readonly Dictionary<StoerungsArt, (int Anzahl, int Hoechstwert)> _stoerungen = [];
    private readonly FormatSeite _ausgabe = new();
    private readonly FormatSeite _eingabe = new();

    /// <summary>Rate und Kanäle einer Geräteseite, mit der Rangfolge der Quellen.</summary>
    private sealed class FormatSeite
    {
        private int _initHertz;
        private int _initKanaele;
        private int _beibehaltenHertz;
        private int _beibehaltenKanaele;
        private readonly HashSet<int> _gesehen = [];

        public int Hertz => _initHertz > 0 ? _initHertz : _beibehaltenHertz;

        public int Kanaele => _initKanaele > 0 ? _initKanaele : _beibehaltenKanaele;

        public bool Gewechselt => _gesehen.Count > 1;

        public void Nimm(AudioFormatMeldung f)
        {
            if (f.Hertz > 0)
            {
                _gesehen.Add(f.Hertz);
            }

            if (f.Quelle == AudioFormatQuelle.Initialisiert)
            {
                // Die letzte Initialisierung gilt, ein fehlender Wert in ihr
                // lässt den früheren stehen.
                _initHertz = f.Hertz > 0 ? f.Hertz : _initHertz;
                _initKanaele = f.Kanaele > 0 ? f.Kanaele : _initKanaele;
            }
            else
            {
                _beibehaltenHertz = f.Hertz > 0 ? f.Hertz : _beibehaltenHertz;
                _beibehaltenKanaele = f.Kanaele > 0 ? f.Kanaele : _beibehaltenKanaele;
            }
        }

        public string Text()
        {
            if (Hertz == 0 && Kanaele == 0)
            {
                return "?";
            }

            var hz = Hertz > 0 ? $"{Hertz} Hz" : "? Hz";
            var k = Kanaele > 0 ? $"{Kanaele} Kanaele" : "? Kanaele";

            return Gewechselt ? $"{hz}/{k} (wechselte)" : $"{hz}/{k}";
        }
    }

    /// <summary>Wann das Gespräch verbunden wurde.</summary>
    public DateTimeOffset Beginn { get; }

    /// <summary>Der verhandelte Codec, sobald er feststeht.</summary>
    public string? Codec { get; set; }

    /// <summary>Die Abtastrate des Codecs in Hertz; <c>0</c>, solange unbekannt.</summary>
    public int Abtastrate { get; set; }

    /// <summary>Das Aufnahmegerät, wie das SDK es nennt.</summary>
    public string? Eingabegeraet { get; set; }

    /// <summary>Das Wiedergabegerät, wie das SDK es nennt.</summary>
    public string? Ausgabegeraet { get; set; }

    /// <summary>
    /// Was das SDK über die Echounterdrückung <b>im Stream</b> sagt, nicht was
    /// eingestellt ist. <c>null</c>, solange nicht gelesen.
    ///
    /// <para>Steht hier <c>true</c> und zählt gleichzeitig
    /// <see cref="StoerungsArt.EchoAbgeschaltet"/>, dann meldet das SDK den
    /// Wunsch und nicht den Zustand — <b>und dann ist die Zählung die
    /// verlässlichere Quelle.</b> Genau dafür stehen beide im Bericht.</para>
    /// </summary>
    public bool? EchoLautSdk { get; set; }

    public GespraechsBericht(DateTimeOffset beginn) => Beginn = beginn;

    /// <summary>Nimmt eine Sekundenmessung auf.</summary>
    public void Erfasse(CallQuality quality) => _messungen.Add(quality);

    /// <summary>Nimmt eine erkannte Störung auf.</summary>
    public void Erfasse(Stoerung stoerung)
    {
        var bisher = _stoerungen.GetValueOrDefault(stoerung.Art);

        _stoerungen[stoerung.Art] = (
            bisher.Anzahl + 1,
            Math.Max(bisher.Hoechstwert, stoerung.Wert));
    }

    /// <summary>
    /// Nimmt ein gemeldetes Audioformat auf (04.12.2026). <b>Das ist keine
    /// Störung</b> und zählt nirgends mit: es ist eine Eigenschaft des
    /// Gesprächs, die erklärt, wie <c>ProMin</c> zu lesen ist.
    ///
    /// <para><b>Mehrere Meldungen in einem Gespräch</b> (Halten und
    /// Fortsetzen öffnen das Gerät neu, ein Gerätewechsel ebenso — im Protokoll
    /// vom 04.12.2026 steht pro Halten/Fortsetzen eine neue <c>initialized</c>-
    /// Zeile): <b>die letzte gilt</b>, denn sie beschreibt das Gerät, mit dem
    /// das Gespräch endete. Das Maximum wäre falsch, sobald auf ein
    /// langsameres Gerät gewechselt wurde. <b>Wechselt die Rate im Lauf des
    /// Gesprächs wirklich</b>, steht «wechselte» daneben — dann vergleicht
    /// <c>ProMin</c> zwei Formate in einer Zahl.</para>
    ///
    /// <para><b>Vorrang hat die <c>initialized</c>-Zeile</b>, weil sie sagt,
    /// was geöffnet wurde. Fehlt sie (sie kommt nur auf Debug-Stufe), gilt
    /// die Rate aus <c>Keep N Hz</c>. Fehlt auch die, bleibt <c>?</c>: ein
    /// Gerät, das die gewünschten 8000 Hz selbst kann, warnt nicht, und eine
    /// erfundene Rate wäre schlimmer als keine.</para>
    /// </summary>
    public void Erfasse(AudioFormatMeldung format)
    {
        var seite = format.Richtung == AudioRichtung.Ausgabe ? _ausgabe : _eingabe;

        seite.Nimm(format);
    }

    /// <summary>Die Rate, die der Bericht für diese Seite führt; <c>0</c>, wenn unbekannt.</summary>
    public int Hertz(AudioRichtung richtung) =>
        (richtung == AudioRichtung.Ausgabe ? _ausgabe : _eingabe).Hertz;

    /// <summary>Die Kanalzahl für diese Seite; <c>0</c>, wenn unbekannt.</summary>
    public int Kanaele(AudioRichtung richtung) =>
        (richtung == AudioRichtung.Ausgabe ? _ausgabe : _eingabe).Kanaele;

    /// <summary>Wie oft eine Störungsart vorkam.</summary>
    public int Anzahl(StoerungsArt art) => _stoerungen.GetValueOrDefault(art).Anzahl;

    /// <summary>Der grösste Wert, der zu einer Störungsart gemeldet wurde.</summary>
    public int Hoechstwert(StoerungsArt art) => _stoerungen.GetValueOrDefault(art).Hoechstwert;

    /// <summary>Wie viele Sekundenmessungen eingegangen sind.</summary>
    public int Messungen => _messungen.Count;

    /// <summary>
    /// Der fertige Bericht als eine Zeile, zum Protokollieren.
    ///
    /// <para>Eine Zeile und nicht mehrere, <b>weil sie gegriffen werden
    /// soll</b>: ein <c>Select-String</c> über eine Woche Protokoll liefert
    /// damit eine Tabelle aller Gespräche. Mehrzeilig wäre sie schöner zu
    /// lesen und für genau diesen Zweck unbrauchbar.</para>
    /// </summary>
    /// <param name="ende">Wann das Gespräch endete.</param>
    /// <param name="stufeIstDebug">
    /// Ob das SDK-Protokoll auf Debug stand. <b>Steht hier <c>false</c> und
    /// sind null Störungen gezählt, heisst das nicht «es war alles gut»</b> —
    /// es heisst, dass die Zeilen durchgekommen sein müssten und keine kam.
    /// Der Unterschied gehört in den Bericht, sonst liest ihn jemand falsch.
    /// </param>
    public string AlsZeile(DateTimeOffset ende, bool stufeIstDebug)
    {
        var dauer = ende - Beginn;
        var t = new List<string>
        {
            $"Dauer {(int)dauer.TotalMinutes}:{dauer.Seconds:D2}",
            $"Codec {Codec ?? "?"}/{Abtastrate}",
            $"Echo {EchoText()}",
            $"Aus {Kurz(Ausgabegeraet)}",
            $"Ein {Kurz(Eingabegeraet)}",

            // Die Rate, mit der das Geraet laeuft — keine Stoerung, sondern
            // die Eigenschaft, an der die Verwuerfe je Minute haengen:
            // 22.11. bis 04.12.2026 gemessen 10,85/Min bei 48000 Hz und 2
            // Kanaelen gegen 0,03/Min bei 16000 Hz und 1 Kanal. Verwuerfe je
            // Minute vergleichen nur Gespraeche mit gleicher Ausgaberate.
            // «?» heisst: im Protokoll stand nichts davon (die initialized-
            // Zeile kommt nur auf Debug, die Keep-Warnung nur, wenn das Geraet
            // die gewuenschte Rate nicht kann).
            $"Ausgabe {_ausgabe.Text()}",
            $"Eingabe {_eingabe.Text()}",
        };

        if (_messungen.Count > 0)
        {
            t.Add($"Verlust max {Max(q => q.ReceiverLossPercent):0.0}%");
            t.Add($"Umlauf {Median(q => q.RoundTripSeconds * 1000):0} ms (max {Max(q => q.RoundTripSeconds * 1000):0})");
            t.Add($"Puffer {Median(q => q.JitterBufferMilliseconds):0} ms (max {Max(q => q.JitterBufferMilliseconds):0})");

            var mos = _messungen.Where(q => q.Mos > 0).Select(q => q.Mos).ToList();
            t.Add(mos.Count > 0
                ? $"MOS {MedianVon(mos):0.0} (min {mos.Min():0.0})"
                : "MOS keiner");
        }
        else
        {
            t.Add("keine Qualitaetsmessung");
        }

        t.Add($"Verwuerfe {Anzahl(StoerungsArt.Verwurf)} (max {Hoechstwert(StoerungsArt.Verwurf)} ms)");

        // Steht direkt neben den Verwuerfen, und zwar immer — auch bei null.
        // Eine Zahl, die nur im schlechten Fall dasteht, laesst den guten Fall
        // wie ein fehlendes Feld aussehen, und niemand weiss dann, ob gemessen
        // oder nur nichts gefunden wurde.
        t.Add($"davon hoerbar {Anzahl(StoerungsArt.VerwurfHoerbar)}");

        // Eigene Angabe und nicht Teil von "Verwuerfe": ein voller
        // Ausgabepuffer beim Schreiben ist nicht derselbe Vorgang wie ein
        // verworfener Verwurf, auch wenn beides nach "Puffer" klingt
        // (LOGBEFUNDE-PLAN.md, L4). Der Wert ist die Zahl der Abtastwerte,
        // nicht Millisekunden — deshalb "Abtastwerte" statt "ms" daneben.
        t.Add($"Ausgabepuffer voll {Anzahl(StoerungsArt.AusgabepufferVoll)} (max {Hoechstwert(StoerungsArt.AusgabepufferVoll)} Abtastwerte)");

        // Eigene Angabe, nicht Teil von "Verwuerfe": ein anderer Puffer (der
        // des Echo-Cancellers) und ein anderer Wortlaut im SDK. Am 30.11.2026
        // meldeten sechs Gespraeche "Verwuerfe 0", obwohl 11 solche Zeilen im
        // Protokoll standen. Ob sie hoerbar sind, ist ungemessen. Der Wert
        // sind Millisekunden.
        t.Add($"Flusspuffer verworfen {Anzahl(StoerungsArt.FlusspufferVerwurf)} (max {Hoechstwert(StoerungsArt.FlusspufferVerwurf)} ms)");

        t.Add($"Ticker spaet {Anzahl(StoerungsArt.TickerZuSpaet)} (max {Hoechstwert(StoerungsArt.TickerZuSpaet)} ms)");

        // Ebenfalls eigene Angabe, aus demselben Grund: andere Zeile im SDK,
        // nicht in "Ticker spaet" einzusortieren.
        t.Add($"Ticker Aufwachen spaet {Anzahl(StoerungsArt.TickerAufwachenSpaet)} (max {Hoechstwert(StoerungsArt.TickerAufwachenSpaet)} ms)");

        t.Add($"Pufferfehler {Anzahl(StoerungsArt.Pufferfehler)}");
        t.Add($"Messungen {_messungen.Count}");
        t.Add($"SDK-Stufe {(stufeIstDebug ? "Debug" : "normal")}");

        return string.Join(", ", t);
    }

    private string EchoText()
    {
        var abgeschaltet = Anzahl(StoerungsArt.EchoAbgeschaltet);

        if (abgeschaltet > 0)
        {
            return $"AUS (SDK meldete Abschaltung bei {Hoechstwert(StoerungsArt.EchoAbgeschaltet)} Hz)";
        }

        return EchoLautSdk switch
        {
            true => "an",
            false => "aus",
            _ => "unbekannt",
        };
    }

    /// <summary>
    /// Der mittlere Wert, <b>nicht der Durchschnitt</b> — und das ist gemessen,
    /// nicht Geschmack (09.10.2026).
    ///
    /// <para>In einem Gespräch von 19:37 meldete das SDK für den Jitterpuffer
    /// 222 Werte: 220 davon zwischen 34 und 79 ms, einer bei 102 ms — und
    /// einer bei <b>2 334 266 ms</b>. Das sind neununddreissig Minuten Puffer
    /// in einem Gespräch von zwanzig; es ist kein Messwert, sondern Müll aus
    /// dem SDK. Der Durchschnitt stand dadurch bei 12 031 ms statt bei 40, und
    /// der ganze Eintrag war wertlos.</para>
    ///
    /// <para><b>Weggefiltert wird trotzdem nichts.</b> Eine Schwelle, ab der
    /// ein Wert als Müll gilt, wäre eine erfundene Zahl — und sie würde
    /// irgendwann einen echten Ausreisser verschlucken, also genau den Fall,
    /// den man sucht. Der Median kommt ohne sie aus, und <b>das Maximum bleibt
    /// daneben stehen</b>: wer beides liest, sieht sofort, dass einer der
    /// Werte nicht stimmen kann.</para>
    /// </summary>
    private double Median(Func<CallQuality, double> wahl) =>
        MedianVon(_messungen.Select(wahl).ToList());

    private static double MedianVon<T>(List<T> werte) where T : IConvertible
    {
        var sortiert = werte.Select(w => w.ToDouble(null)).OrderBy(w => w).ToList();
        var mitte = sortiert.Count / 2;

        return sortiert.Count % 2 == 1
            ? sortiert[mitte]
            : (sortiert[mitte - 1] + sortiert[mitte]) / 2;
    }

    private double Max(Func<CallQuality, double> wahl) => _messungen.Max(wahl);

    /// <summary>
    /// Gerätenamen sind lang («Speakers (Qualcomm(R) Aqstic(TM) Audio Adapter
    /// Device)»). Für den Bericht reicht, was sie unterscheidet.
    /// </summary>
    private static string Kurz(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "?";
        }

        var kurz = name.Trim();

        return kurz.Length <= 40
            ? kurz
            : string.Concat(kurz.AsSpan(0, 39), "…");
    }
}
