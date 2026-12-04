<#
    Holt die Gespraechsberichte aus den Protokollen und legt sie als Tabelle
    nebeneinander (ADR-077).

    Dafuer ist die Berichtszeile gebaut: eine Zeile je Gespraech, auf
    Information, mit allen Zahlen. Dieses Skript ist nur der Leser dazu —
    es rechnet nichts aus, was nicht schon dasteht, ausser den Stoerungen
    je Minute. Genau die machen lange und kurze Gespraeche vergleichbar,
    und ohne sie sieht ein Gespraech von 50 Minuten mit 22 Verwuerfen
    schlimmer aus als eines von 9 Minuten mit 13.

    Aufruf:
        .\tools\Zeige-Gespraeche.ps1
        .\tools\Zeige-Gespraeche.ps1 -Tage 7
        .\tools\Zeige-Gespraeche.ps1 -NurAuffaellige

    Verwuerfe je Minute vergleichen nur Gespraeche mit gleicher Ausgaberate.
    Gemessen vom 22.11. bis 04.12.2026: bei Ausgabe mit 48000 Hz und 2
    Kanaelen 10,85 Verwuerfe je Minute (37 Gespraeche), bei 16000 Hz und 1
    Kanal 0,03 (12 Gespraeche); hoerbar war keiner. Die Spalte AusHz nennt die
    Rate, das Objektfeld Ausgabe den ganzen Text. «?» heisst: das Protokoll
    nennt sie nicht — die Zeile ist aelter als dieses Feld, oder es stand
    weder die initialized-Zeile (nur auf Debug) noch eine Keep-Warnung da.
#>
[CmdletBinding()]
param(
    # Wie viele Tage zurueck. 0 heisst: alle Protokolle, die da sind.
    [int]$Tage = 7,

    # Nur Gespraeche mit Stoerungen zeigen.
    [switch]$NurAuffaellige,

    # Gibt die Zeilen als Objekte zurueck statt als Tabelle — zum Sortieren,
    # Filtern und Exportieren. Ohne den Schalter formatiert das Skript selbst,
    # und dann ist in der Pipeline nichts mehr zu holen.
    [switch]$AlsObjekte,

    [string]$Verzeichnis = "$env:LOCALAPPDATA\bv2\nipp\logs"
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path $Verzeichnis)) {
    throw "Protokollverzeichnis nicht gefunden: $Verzeichnis"
}

$dateien = Get-ChildItem -Path $Verzeichnis -Filter 'nipp-*.log' |
    Where-Object { $Tage -le 0 -or $_.LastWriteTime -ge (Get-Date).AddDays(-$Tage) } |
    Sort-Object Name

if (-not $dateien) {
    Write-Warning "Keine Protokolle im gewaehlten Zeitraum."
    return
}

# Der Name haengt an TelephonyLog.CallReport. Aendert er sich dort, findet
# dieses Skript nichts mehr — und das faellt sofort auf, weil die Tabelle
# leer bleibt.
$muster = '^(?<zeit>\S+ \S+).*Gespraech (?<id>\w+) ausgewertet: (?<rest>.+)$'

$zeilen = foreach ($d in $dateien) {
    foreach ($treffer in (Select-String -Path $d.FullName -Pattern $muster -AllMatches)) {
        $m = [regex]::Match($treffer.Line, $muster)
        if (-not $m.Success) { continue }

        $rest = $m.Groups['rest'].Value
        function Feld($name, $text) {
            $t = [regex]::Match($text, "$name ([^,]+)")
            if ($t.Success) { $t.Groups[1].Value.Trim() } else { '' }
        }

        $dauerText = Feld 'Dauer' $rest
        $minuten = 0.0
        if ($dauerText -match '^(\d+):(\d+)$') {
            $minuten = [int]$Matches[1] + ([int]$Matches[2] / 60.0)
        }

        $verwuerfe = 0
        if ($rest -match 'Verwuerfe (\d+)') { $verwuerfe = [int]$Matches[1] }
        $maxVerwurf = 0
        if ($rest -match 'Verwuerfe \d+ \(max (\d+) ms\)') { $maxVerwurf = [int]$Matches[1] }
        $spaet = 0
        if ($rest -match 'Ticker spaet (\d+)') { $spaet = [int]$Matches[1] }
        $maxSpaet = 0
        if ($rest -match 'Ticker spaet \d+ \(max (\d+) ms\)') { $maxSpaet = [int]$Matches[1] }
        $pufferfehler = 0
        if ($rest -match 'Pufferfehler (\d+)') { $pufferfehler = [int]$Matches[1] }

        # $null und nicht 0, genau wie bei $hoerbar weiter unten: Protokolle
        # von vor dem 30.10.2026 (vor R1.3, LOGBEFUNDE-PLAN.md L4) tragen diese
        # beiden Felder nicht, und "nicht gemessen" ist etwas anderes als
        # "nichts gefunden" — als 0 saehe ein altes Gespraech aus, als waere
        # es schon geprueft worden.
        $pufferVoll = $null
        if ($rest -match 'Ausgabepuffer voll (\d+)') { $pufferVoll = [int]$Matches[1] }
        $maxPufferVoll = 0
        if ($rest -match 'Ausgabepuffer voll \d+ \(max (\d+) Abtastwerte\)') { $maxPufferVoll = [int]$Matches[1] }

        # Seit dem 30.11.2026 (Flusspuffer des Echo-Cancellers). $null aus
        # demselben Grund wie oben: aeltere Zeilen tragen das Feld nicht.
        # "Flusspuffer verworfen" kollidiert mit keinem anderen Feld —
        # "Verwuerfe" steht gross und ohne "verworfen".
        $flussVerw = $null
        if ($rest -match 'Flusspuffer verworfen (\d+)') { $flussVerw = [int]$Matches[1] }
        $maxFlussVerw = 0
        if ($rest -match 'Flusspuffer verworfen \d+ \(max (\d+) ms\)') { $maxFlussVerw = [int]$Matches[1] }

        # "Ticker spaet" ist kein Praefix von "Ticker Aufwachen spaet" (das
        # Wort "Aufwachen" steht dazwischen) — die beiden Muster koennen sich
        # also nicht gegenseitig treffen.
        $tickerAufwachen = $null
        if ($rest -match 'Ticker Aufwachen spaet (\d+)') { $tickerAufwachen = [int]$Matches[1] }
        $maxTickerAufwachen = 0
        if ($rest -match 'Ticker Aufwachen spaet \d+ \(max (\d+) ms\)') { $maxTickerAufwachen = [int]$Matches[1] }

        # Das SDK schreibt mit Punkt als Dezimaltrenner. Auf einer de-CH
        # Maschine macht [double]'2.8' daraus 28 — die Zahl waere nicht
        # falsch gerundet, sondern zehnmal zu gross, und ein stilles
        # Zehnfaches sieht aus wie ein Messwert.
        $alsZahl = {
            param($text)
            $wert = 0.0
            if ([double]::TryParse($text, [Globalization.NumberStyles]::Float,
                    [Globalization.CultureInfo]::InvariantCulture, [ref]$wert)) { $wert } else { 0.0 }
        }

        # $null und nicht 0: Protokolle vor dem 12.10.2026 tragen das Feld
        # nicht, und «nicht gemessen» ist etwas anderes als «nichts gefunden».
        # Als 0 saehe jedes alte Gespraech aus, als waere es geprueft worden.
        $hoerbar = $null
        if ($rest -match 'davon hoerbar (\d+)') { $hoerbar = [int]$Matches[1] }

        # Seit dem 04.12.2026 traegt die Zeile «Ausgabe 48000 Hz/2 Kanaele» und
        # «Eingabe …». $null aus demselben Grund wie oben: eine aeltere Zeile
        # kennt das Feld nicht, und «nicht gemessen» ist nicht «unbekannt im
        # Protokoll» — beides erscheint in der Tabelle als «?», im Objekt
        # unterscheidet sich $null (alt) von '?' (neu, aber nicht ermittelbar).
        # Das Muster beginnt mit «Ausgabe » samt Leerzeichen: «Ausgabepuffer
        # voll» trifft es nicht.
        $ausgabe = $null
        if ($rest -match '(?<![\w-])Ausgabe ([^,]+)') { $ausgabe = $Matches[1].Trim() }
        $eingabe = $null
        if ($rest -match '(?<![\w-])Eingabe ([^,]+)') { $eingabe = $Matches[1].Trim() }
        $ausHz = $null
        if ($ausgabe -match '^(\d+) Hz') { $ausHz = [int]$Matches[1] }

        $mosMin = 0.0
        if ($rest -match 'MOS [\d.]+ \(min ([\d.]+)\)') { $mosMin = & $alsZahl $Matches[1] }
        $verlustMax = 0.0
        if ($rest -match 'Verlust max ([\d.]+)%') { $verlustMax = & $alsZahl $Matches[1] }

        [pscustomobject]@{
            Zeit        = $m.Groups['zeit'].Value
            Id          = $m.Groups['id'].Value
            Dauer       = $dauerText
            ProMinute   = if ($minuten -gt 0) { [math]::Round($verwuerfe / $minuten, 2) } else { 0 }
            Hoerbar     = $hoerbar
            MosMin      = $mosMin
            VerlustMax  = $verlustMax
            Codec       = Feld 'Codec' $rest
            Echo        = Feld 'Echo' $rest
            Ausgabe     = $ausgabe
            Eingabe     = $eingabe
            AusHz       = $ausHz
            Verwuerfe   = $verwuerfe
            MaxVerwurf  = $maxVerwurf
            PufferVoll      = $pufferVoll
            MaxPufferVoll   = $maxPufferVoll
            FlussVerw       = $flussVerw
            MaxFlussVerw    = $maxFlussVerw
            Spaet       = $spaet
            MaxSpaet   = $maxSpaet
            TickerAufwachen    = $tickerAufwachen
            MaxTickerAufwachen = $maxTickerAufwachen
            Pufferfehl  = $pufferfehler
            Stufe       = Feld 'SDK-Stufe' $rest
        }
    }
}

if (-not $zeilen) {
    Write-Warning @"
Keine Berichtszeilen gefunden.

Das heisst eines von dreien, und sie sind zu unterscheiden:
  - die Protokolle sind aelter als ADR-077 (08.10.2026),
  - es wurde im Zeitraum nicht telefoniert,
  - oder der Meldungstext in TelephonyLog.CallReport hat sich geaendert und
    dieses Skript sucht nach dem falschen Muster.
"@
    return
}

if ($NurAuffaellige) {
    # FlussVerw ist bei alten Zeilen $null; "$null -gt 0" ist $false, das
    # alte Gespraech gilt also nicht als auffaellig, nur weil es nichts weiss.
    $zeilen = $zeilen | Where-Object { $_.Verwuerfe -gt 0 -or $_.FlussVerw -gt 0 -or $_.Spaet -gt 0 -or $_.Pufferfehl -gt 0 }
}

if ($AlsObjekte) {
    return $zeilen
}

# Die Spalten stehen hier ausgeschrieben, und das ist der Punkt:
# -AutoSize allein waehlt alle Eigenschaften und schneidet ab, was nicht mehr
# in die Konsole passt — ProMinute stand als vorletzte und fiel damit als
# erste heraus. Ausgerechnet die Spalte, auf die es ankommt, war unsichtbar.
$zeilen | Format-Table -AutoSize -Property Zeit, Id, Dauer,
    @{ Name = 'ProMin'; Expression = { $_.ProMinute }; FormatString = '0.00' },
    @{ Name = 'MOSmin'; Expression = { $_.MosMin }; FormatString = '0.0' },
    @{ Name = 'Verlust%'; Expression = { $_.VerlustMax }; FormatString = '0.0' },
    Codec, Echo,
    @{ Name = 'AusHz'; Expression = { if ($null -ne $_.AusHz) { $_.AusHz } else { '?' } } },
    Verwuerfe,
    @{ Name = 'Hoerbar'; Expression = { if ($null -eq $_.Hoerbar) { '?' } else { $_.Hoerbar } } },
    @{ Name = 'MaxMs'; Expression = { $_.MaxVerwurf } },
    @{ Name = 'PufVoll'; Expression = { if ($null -eq $_.PufferVoll) { '?' } else { $_.PufferVoll } } },
    @{ Name = 'FlussVerw'; Expression = { if ($null -eq $_.FlussVerw) { '?' } else { $_.FlussVerw } } },
    @{ Name = 'Spaet'; Expression = { $_.Spaet } },
    @{ Name = 'TickAufw'; Expression = { if ($null -eq $_.TickerAufwachen) { '?' } else { $_.TickerAufwachen } } },
    @{ Name = 'PufFhl'; Expression = { $_.Pufferfehl } }

$mitDauer = $zeilen | Where-Object { $_.ProMinute -gt 0 }

Write-Host ""
Write-Host "Gespraeche: $($zeilen.Count)" -ForegroundColor Cyan

if ($mitDauer) {
    $schnitt = [math]::Round(($mitDauer | Measure-Object -Property ProMinute -Average).Average, 2)
    $schlimmstes = $mitDauer | Sort-Object ProMinute -Descending | Select-Object -First 1
    Write-Host "Verwuerfe je Minute: Schnitt $schnitt, am meisten $($schlimmstes.ProMinute) ($($schlimmstes.Zeit), $($schlimmstes.Dauer))" -ForegroundColor Cyan
}

$ohneEcho = $zeilen | Where-Object { $_.Echo -like 'AUS*' }
if ($ohneEcho) {
    Write-Host "Ohne Echounterdrueckung: $($ohneEcho.Count) von $($zeilen.Count)" -ForegroundColor Yellow
}
