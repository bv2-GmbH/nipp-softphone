# Stand und Vorgeschichte

Was zuletzt gebaut wurde, was am Gerät noch aussteht, und die Chronologie
dahinter. **Von unten nach oben lesen, wenn man den Faden sucht.**

Dieser Abschnitt stand bis zum 13.09.2026 in `CLAUDE.md` und ist von dort
herausgelöst worden (W2.7): eine Datei mit den Regeln wächst nicht mit
jedem Arbeitstag, eine mit dem Stand schon.

Was am Gerät zu prüfen ist, steht vollständig in `docs/test-matrix.md`;
die Tabelle hier fasst nur die Gruppen zusammen.



**Stand der offenen Punkte, 26.11.2026 — aus `CLAUDE.md` hierher verschoben.**
Diese Zeilen standen bis heute in der Kopftabelle von `CLAUDE.md`. Dort
gehören sie nicht hin (W2.7: die Datei mit den Regeln wächst nicht mit jedem
Arbeitstag). Wortlaut vom 02.11.2026, darunter, was sich seither geändert hat.

| Was | Wo |
|---|---|
| **Was noch offen ist** | **`docs/plans/BEWEIS-PLAN.md`** — der Gerätetag (W2.8) und die Tests für die SDK-Schicht (W2.1), in Runden nach Rüstzeug. **Die Schreibtisch-Runde A1 ist am 23.09.2026 durch**: fünfzehn Messrunden, 79 Zeilen abgenommen, **24 Befunde — 22 repariert und nachgemessen**, einer ein falscher Alarm (A1-15), einer bewusst offen (A1-19, zweite Hälfte: die Prüflücke bei zehn `async void`). Die sechs Befunde, die eine Entscheidung brauchten, stehen in **ADR-072**. **Nach dem Tag an der Anlage tragen zwei Zeilen «nicht bestanden»:** T310 (der Rufton, A7 — jetzt mit einer Spur) und **T143**, dessen Eintrag am selben Tag zurückgenommen werden musste, weil er aus dem Protokoll allein entstanden war und die Zeile ausdrücklich verlangt, **zu hören**. Gezählt: **133 offen von 332**, 199 mit Ergebnis, 7 gestrichen — nachgerechnet am 02.11.2026 mit `Zaehle-Matrix.ps1`, nachdem T337 und T338 bestanden und T341 teilweise abgenommen war. (Am 08.10. stand hier 321; die Zahl war schon vor T332 bis T334 um zwei zu niedrig.) Davon nur noch **fünf am Schreibtisch** — T25, T93, T95, T128, T273 (T33 ist mit ADR-078 beantwortet; **T21 und T22 sind am 12.10.2026 durchgefallen** und gehören jetzt zu «frischer Rechner», siehe `docs/stand.md`). **Bei jeder dieser fünf steht im Plan, was ihr fehlt**, und es ist nie Zeit: ein Windows-Neustart, Ohren, ein neues Logo oder eine Beta-Fassung. Die übrigen **125 brauchen die Anlage, ein Headset, einen frischen Rechner, Windows 10 oder x64-Hardware** — nachgesehen am 24.09.2026: Windows Sandbox ist hier nicht installiert, Hyper-V auch nicht, die Konsole läuft ohne Adminrechte, und ein x64-Gast wäre auf ARM64 ohnehin keiner. **Die Zahl ist nachrechenbar**: `Zaehle-Matrix.ps1` in den Testaufbauten trägt die Zählregel — sie zählt **geprüft gegen ungeprüft**, nicht bestanden gegen durchgefallen, und die bisher fortgeschriebenen 190 von 303 liessen sich aus der Matrix nicht herstellen. **Repariert wird gesammelt, nicht mitten in einer Messrunde** — sonst prüft die halbe Runde gegen einen anderen Build als die andere |
| **Was als Naechstes zu pruefen ist** | **`docs/plans/LOGBEFUNDE-PLAN.md`** (30.10.2026) — zwoelf Befunde aus vierzehn Tagen Protokoll, Pruefzeilen **T335 bis T342**. **Runde 1 und 2 sind gebaut und als 0.9.16 ausgeliefert, Runde 3 zur Haelfte**; der Umsetzungsstand steht vorn im Plan. **Abgenommen am 02.11.2026: T337** (die Spalte `Hoerbar` traegt Zahlen), **T338** (die zwei neuen Stoerungsarten, gegen die Protokollzeilen gezaehlt) und die beiden hoerbaren Haelften von **T341** — der Anklopfton stoert das Gespraech nicht mehr und faellt trotzdem auf. **Was offen ist, braucht keine Entscheidung, sondern Handgriffe:** **T336** (Audiogeraet ueber das Infobereich-Menue wechseln, auch im Gespraech — **per UI Automation nicht hinzubekommen**, siehe `docs/stand.md` zum 02.11.), die zweite Haelfte von **T340** (wo eine Aufnahme wirklich landet — der Pfad in den Einstellungen ist nicht dasselbe) und **T342** (Toasts, seit dem 30.10. ein eigener Befund und nicht mehr ein Anhaengsel von T110). **Gebaut am 26.11.2026, ungeprueft am Geraet (T343):** dass nipp bei einer Provisionierungsadresse mit 404 oder 410 deutlicher wird (L9 — die Adresse selbst ist geleert); Netz-, 5xx- und Timeout-Fehler behalten die alte Meldung. **Und eine Beobachtung ist umgezogen:** die zweite `MSWASAPIWrite`-Kette beim Anklopfen bleibt bestehen, hat aber nichts gekostet (`Hoerbar 0`); sie gehoert seit ADR-081 zu **L6 und A7**, nicht mehr zu L12 |
| Was am 14.09.2026 gebaut wurde | `docs/plans/ZIEHVORSCHAU-PLAN.md` (ADR-066) und `docs/plans/HEADSET-FREMDBELEGUNG-PLAN.md` (ADR-068) — beide mit ihren Messungen im Protokoll; **offen ist dort H5**, der Notausgang als Einstellung |
| Pläne und Reviews | `docs/plans/` — vierundzwanzig Stück, von `IMPLEMENTATION-PLAN.md` bis `LOGBEFUNDE-PLAN.md`. **Laufend sind acht:** `LOGBEFUNDE-PLAN.md` (30.10.2026, **Runde 1 und 2 gebaut und als 0.9.16 ausgeliefert, Runde 3 zur Haelfte** — der Umsetzungsstand steht vorn im Plan, die offenen Pruefzeilen in der eigenen Zeile oben), `BEWEIS-PLAN.md` (**A1 ist durch, Teil B angefangen** — B0 bis B8 sind am 24./25.09.2026 gebaut, siehe ADR-074), `ALLEINGANG-PLAN.md` (was ohne Dominic zu holen war; Runden 1 bis 4 durch, offen ist nur noch der Entscheid zu einem Befund aus B8), `ZIEHVORSCHAU-PLAN.md` (V8: **der Zug auf einen Gruppenkopf trägt**, offen bleibt nur «hell bei 150 %», eine Augenprüfung), `HEADSET-FREMDBELEGUNG-PLAN.md` (**H5 ist gebaut** — die Einstellung «Meldungen ans Headset senden», am Gerät abzunehmen mit T330; offen bleibt T300), `AUDIOQUALITAET-PLAN.md` (**A7 hat seit dem 23.09.2026 eine Spur**: jedem `Could not get buffer`-Burst geht ein Jitterpuffer-Reset voraus, über vier Messungen — und der Fremdton ist **hörbar, jedes Mal**. Nächster Schritt: T307. **Am 08.10.2026 ist eine Woche Alltag nachgemessen**: das Rauschen ist weg, die Aussetzer nicht — und sie stehen bei **null Prozent Paketverlust**, die Ursache sitzt also lokal. **Am 09.10.2026 kam ein falscher Verdächtiger dazu und wieder weg:** der Echo-Canceller aus ADR-076 verstärkte sie auf 5,4 je Minute und ist seither aus (ADR-078). **Die Gegenprobe läuft** — installiert ist seit dem 30.10.2026 **0.9.16**, kein Canceller; auszuwerten mit `Zeige-Gespraeche.ps1`, sobald ein paar längere Gespräche vorliegen. Offen bleiben die Senderichtung und T38) und `SHELL-IM-GESPRAECH-PLAN.md` (T313 und T317 sind bestanden; T314 ist nach der Reparatur vom 23.09.2026 abgenommen; **offen: T315 und T316**), `VERMITTELN-PLAN.md` (**gebaut und am Gerät abgenommen**, ADR-073 — T321–T323 bestanden; offen: externe Ziele und die Vorschlagsliste). **`ALLTAG-PLAN-3.md`** ist seit dem 23.09.2026 **abgeschlossen** (alle drei Meldungen gebaut, T324–T329 bestanden); der Rest ebenso |

**Seit dem 02.11.2026 geändert (26.11.2026):** L7 (Toasts) und L9
(Provisionierungsadresse mit 404) sind gebaut und mit **0.9.17** ausgeliefert;
T342 ist damit nur noch offen, weil ein Toast **gesehen** werden muss. Neu sind
**ADR-082** (nipp als wählbare Anwendung für `tel`, `sip`, `sips`,
`callto` — T344 bestanden) und **ADR-083** (kein Update-Token mehr, mit
**0.9.18** ausgeliefert, PAT widerrufen — T345 bestanden). T21/T22 haben eine
erklärte Ursache (Teams hielt die Protokolle) und warten auf einen Arbeitsplatz
mit Konto und Outlook. **Es gibt jetzt eine echte x64-Maschine** (frisch
aufgesetzt, mit Teams, ohne SIP-Konto) — siehe «Umgebungsvorbehalt» in
`CLAUDE.md`.

---
---


**04.12.2026 — vierzehn Tage Protokoll ausgewertet, acht Befunde, ADR-086.**

Ausgewertet die Protokolle vom 22.11. bis 04.12.2026 (67 Gespräche, rund
220 MB, Arbeitsplatz von Dominic). **Als 0.9.21 ausgeliefert** (04.12.2026,
Workflow, Kanal stable, mit Delta-Paket); Prüfzeilen T351–T356, alle offen:

- **Jedes Speichern der Einstellungen baute die SIP-Kanäle ab** (21 von 21
  am 04.12.) und kostete eine Neuanmeldung samt Neuabo aller Lampen. Der
  `SettingsApplier` setzt Netz, Zertifikate und NAT jetzt nur bei Änderung
  (`NetworkApplyGate`). Welcher Setter der Auslöser war, ist nicht gemessen.
- **Die Echounterdrückung steht wieder an** — seit dem 30.11. alle Gespräche
  «Echo an», am 04.12. um 14:44 aus, ab 15:10:57 wieder an. Belegen liess es
  sich nicht; deshalb schreibt nipp jetzt, **welches Feld** beim Speichern
  geändert wurde, und bei jedem Anwenden den Echo-Zustand.
- **Verwürfe hängen am Ausgabegerät:** 10,85 je Minute bei 48 kHz/Stereo,
  nahe null bei 16 kHz, nie hörbar. Der Bericht nennt jetzt die Ausgaberate,
  `Zeige-Gespraeche.ps1` die Spalte `AusHz`.
- Die Einstellungsseite lädt Änderungen von anderswo nach (vermuteter
  Rückschreibfehler, im Test nachgestellt); das belegte Tastenkürzel warnt
  einmal je Sitzung.
- **Offen gelassen, mit Grund** (ADR-086): Netzverlust sofort melden (L5 —
  zwei Debug-Zeilen messen die fehlenden 2,3 s), Chat-Teile des SDK
  abschalten (kein sicherer Schalter; vermutlich Chatrooms in `linphone.db`),
  Protokoll auf Information (die Stufe der `Hoerbar`-Zeile ist ungemessen).
- **Nebenbei:** das Protokoll steht im Alltag auf Debug (15–23 MB je Tag),
  nicht auf Information, wie `CLAUDE.md` es beschreibt.

---


**30.11.2026 — ein Anklopfer unterbrach ein Gespräch, und danach klang es schlechter.**

Gemeldet von Dominic: im Gespräch kam ein zweiter Anruf, das Gespräch wurde
unterbrochen, danach war die Sprachqualität schlechter. **Aus dem Protokoll
(Debug-Stufe, 0.9.18):** Gespräch `d866bc25` lief 10:02–11:03. Um 10:21:55
klingelte `115fc6fa`, um 10:21:59 ein Klick auf den Toast-Körper («open» —
holt nur das Fenster). Um 10:22:04 ging das laufende Gespräch auf Halten, um
10:22:08 zurück, und 30 ms danach kam das CANCEL des Anrufers. **Keine** von
nipps Halte-Zeilen steht da (`CallPausedForSecond`, `LastCallResumed`,
`CallAccepted`) — übrig bleibt durch Ausschluss «Halten» bzw. Strg+H, der
einzige Weg, der nicht protokollierte. **Die Ursache dahinter ist eine Lücke
in der Oberfläche:** «Annehmen» hängt am gewählten Gespräch, und bei einem
Anklopfer bleibt das gewollt das laufende. Für den wartenden Anruf gab es
keinen sichtbaren Knopf. Dazu nahm «Makeln» einen klingelnden Anruf nicht an.

**Die Sprachqualität:** das Netz war sauber (Verlust in einer einzigen Minute,
Jitter 10–13 ms, Umlauf unter 30 ms). Lokal dagegen: nach dem Wiederaufnehmen
wurde der Audioweg neu aufgebaut, und der Echo-Canceller verwarf in zwei
Minuten **8**-mal aus seinem Puffer (vorher 1-mal in zwanzig), dazu 9-mal
`Not enough ref samples`. Das ist das Muster aus ADR-078 — und die
Echounterdrückung ist in `settings.json` **an** (seit spätestens 04.11.,
Ursache weiter unbelegt). Die Rauschunterdrückung ist ebenfalls an und war
unauffällig (`MSNoiseSuppressor` max 6,6 ms). Der Bericht meldete trotzdem
«Verwuerfe 0», weil die Zählung diese Zeile nicht kannte.

**Neues Logo, als 0.9.20 ausgeliefert (04.12.2026, Workflow, Kanal stable):**
der blaue Vogel ersetzt die Tasse in jedem Symbol (EXE, Taskleiste,
Infobereich, Titelleiste, Kacheln, Startbild des Setups); «Einstellungen →
Info» zeigt das Logo mit Schriftzug (ADR-085). T350 am selben Tag bestanden.
**Nebenbefund, offen:** zwei Testläufe hatten je **einen** roten Test, jedes
Mal einen anderen, und ohne Änderung lief alles grün —
`IntegrationSettingsViewModelTests.Eine_ausgegebene_Datei_laesst_sich_wieder_einlesen`
und `BlfSynchronizationTests.Eine_nachgetragene_SIP_Adresse_wird_sofort_abonniert`
(x64-Maschine). Vermutlich zeitabhängig; nicht untersucht.

**Gebaut und als 0.9.19 ausgeliefert (30.11.2026, Workflow, Kanal stable):** die Leiste «Zweiter Anruf» mit «Annehmen und
halten» und «Abweisen» (T346), «Makeln» nimmt einen klingelnden Anruf an
(T347), Halten/Fortsetzen hinterlässt zwei Zeilen und die achte Störungsart
`FlusspufferVerwurf` mit Spalte `FlussVerw` (T348).

**Nachgeschoben am selben Abend, auf Dominics Wunsch** («ich möchte immer am
ersten Call bleiben»): **ADR-084** — Headset-Taste, globales Kürzel und
automatische Annahme halten den ersten Anrufer nicht mehr; das Headset bleibt
bei einem Anklopfer im Gespräch (T349). Die Echounterdrückung hat Dominic
selbst wieder ausgeschaltet.

---


**26.11.2026 — das Update-Token entfällt (ADR-083): nipp sendet nie mehr eines, und ein altes wird weggeräumt.**

Dominic hat heute bestätigt, dass kein Arbeitsplatz mehr vor 0.9.6 steht — damit
ist die Bedingung aus `OEFFENTLICH-PLAN.md` (OE6) erfüllt, unter der das
GitHub-PAT aus der Zeit des privaten Repos wegfallen darf. **Gebaut:** das
Gateway baut die `GithubSource` immer ohne Token; beim Start räumt
`ObsoleteUpdateToken` einen Eintrag `update:github-token` aus dem `SecretStore`
(eine Zeile, ohne Wert, einmalig); `update.token` in einem Profil oder einer
`nipp-factory.xml` wird angenommen, ignoriert und nirgends gespeichert; `nippprov`
bietet den Pfad nicht mehr an und nennt ihn beim Prüfen als überflüssig. Eine
Token-Anzeige in den Einstellungen gab es nie. **Gebaut, nicht am Gerät
geprüft:** T345 (ein Arbeitsplatz mit gespeichertem Token findet nach dem Update
weiter Updates, das Protokoll meldet das Aufräumen); T133 ist gestrichen.

**Warum die Reihenfolge der eigentliche Entscheid ist:** schickt ein Client ein
**widerrufenes** Token, antwortet GitHub auch für öffentliche Ressourcen mit 401
«Bad credentials» — die Prüfung bräche still. **Erst diese Fassung ausliefern und
auf den Arbeitsplätzen ankommen lassen, dann das PAT widerrufen, dann
`update.token` aus Factory-Dateien und Profilen nehmen.** Wer das PAT vorher
widerruft, sperrt jeden Arbeitsplatz mit älterer Fassung und gespeichertem Token
aus der Selbstaktualisierung aus. **Offen:** `docs/updates.md`, `README.md` und
`build/Release-Nipp.ps1` sprechen noch vom Token (bearbeitet ein anderer
Zweig); das Hochlade-Token des Release-Skripts ist ein eigenes Ding, aber wenn es
dasselbe PAT ist, wird es mit widerrufen.

**26.11.2026 — erste Installation auf einem frischen x64-Rechner: ShellExecute erreicht nipp auch hier nicht (T21/T22 nur Teilbefund), und das Toast-Modul ist gefunden (L7).**

Erstmals läuft nipp auf **echter x64-Hardware** (Windows 11, Build 26300 / 26H2),
und zwar die **öffentliche** Fassung: `nipp-win-stable-Setup.exe` aus dem
Release **v0.9.16** von GitHub, Benutzerinstallation. SHA256
`46AB3EA02B25C5ECE8DBFA68EC32487540425DF318FA25FBAEB4992737E9EFA9`,
nicht signiert. Auf dem Rechner gab es vorher weder `%APPDATA%\nipp` noch
`%LOCALAPPDATA%\bv2\nipp` noch Bria. **Frisch ist er nur für nipp:** Microsoft
Teams (Store-Fassung `MSTeams_26288…`) ist installiert und angemeldet — und
das ist, wie sich zeigt, der Kern von Teil 1. Kein Konto, keine Anrufe.

### Teil 1 — T21/T22: der Weg über Windows ist auch hier zu

**Die Registrierung ist vollständig, und sie ist nicht das Problem.** nipp
schreibt beim ersten Start `tel`, `sip`, `sips` und `callto` nach
`HKCU\Software\Classes` (`URL:…`, `URL Protocol`,
`shell\open\command` = `"C:\Users\…\AppData\Local\nipp\Nipp.App.exe" "%1"`);
im Protokoll `18:01:37.171 Protokolle registriert: tel, sip, sips, callto`.
In **HKLM** gibt es keinen der vier Schlüssel (`telnet` ausgenommen), und eine
**`UserChoice` gibt es für keines der vier** — weder in HKCU noch in HKLM.

**Aber ein anderes Programm beansprucht dieselben Protokolle:** das
Paketmanifest von Teams (`AppxManifest.xml`, `windows.protocol`) führt
`callto`, `im`, `sip`, `sips`, `tel`, `action-sip`. Was Windows daraus für
`open` macht, sagt `AssocQueryString` (nur lesen, nichts verändert):

| Protokoll | Windows löst auf zu |
|---|---|
| `tel` | `C:\WINDOWS\system32\OpenWith.exe "%1"` — «App auswählen» |
| `sip`, `sips`, `callto` | **Microsoft Teams** (kein Befehl, nur der Anzeigename) |

**Die Proben** (`Start-Process '…'`, Prozessliste alle 0,5 s, mindestens 17 s,
Protokoll durchsucht nach `URI` und `xyztest`):

| Uhrzeit | nipp | Aufruf | Was geschah | «Anruf-URI empfangen» |
|---|---|---|---|---|
| 18:02:12 | läuft | `tel:xyztest` | nach 1,2 s `OpenWith.exe -Embedding`, danach nichts; **kein** Nipp-Prozess, kein sichtbarer Dialog (Bildschirm nach 4 s angesehen) | **nein** |
| 18:03:12 | läuft | `sips:xyztest` | nach 2,8 s `ms-teams.exe sips:xyztest` — **Teams startete**, dazu seine WebView- und Update-Prozesse | **nein** |
| 18:04:03 | läuft | `tel:xyztest` (Teams lief inzwischen) | kein neuer Prozess, kein Fenster, kein Dialog | **nein** |
| 18:04:45 | läuft | `tel:xyztest` | dasselbe, nach 8 s kein neues Fenster | **nein** |
| 18:05:13 | **aus** | `tel:xyztest` | nach 0,9 s `OpenWith.exe -Embedding`, danach nichts; nach 17 s **kein** Nipp-Prozess | **nein** |
| 18:05:34 | **aus** | `sips:xyztest` | nach 0,8 s `ms-teams.exe sips:xyztest`; nach 17 s **kein** Nipp-Prozess | **nein** |
| 18:06:09 | **aus** | **Kontrolle:** `…\nipp\Nipp.App.exe "tel:xyztest"` von Hand | Kindprozess `"…\nipp\current\Nipp.App.exe" tel:xyztest` | **ja** — `18:06:16.595 nipp startet`, `18:06:17.533 Anruf-URI empfangen: …` (Rufnummer maskiert), 7,8 s nach dem Aufruf, der Kaltstart mit eingerechnet |

**Ergebnis: ShellExecute erreicht nipp auf diesem Rechner nicht — mit
laufendem und mit nicht laufendem nipp, für `tel:` wie für `sips:`.** Das
Muster vom 12.10.2026 (stummes Nichts bei `tel:`) kehrt auf einer frischen
Maschine wieder; es lag **nicht** an der alten. nipps eigene Kette ist
dagegen wieder in Ordnung (Kontrolle, 7,8 s). **Ohne Konto wird die URI
trotzdem protokolliert** — `WaehleAusAktivierung` schreibt die Zeile, bevor es
den `DialCommand` fragt (`App.xaml.cs`); fehlt sie, ist die URI nicht
angekommen, nicht «ohne Konto verschluckt».

**Was das stützt und was nicht:** gemessen ist, dass Windows **ohne
`UserChoice`** für `sip`/`sips`/`callto` die Teams-Anmeldung vorzieht und für
`tel` bei «App auswählen» landet, ohne dass ein Dialog zu sehen ist. nipps
HKCU-Eintrag allein wird nicht als Standard gewählt. Das passt zu dem, was am
12.10. auf dem alten Arbeitsplatz zu sehen war (kein Dialog, kein Ereignis,
kein Prozessstart) — **ob dort ebenfalls Teams oder etwas anderes die
Protokolle hielt, ist dort nie nachgesehen worden** und gehört zur Prüfung.
**Nicht gemessen:** Process Monitor (braucht Administratorrechte, die diese
Sitzung nicht hat), und **was passiert, wenn der Benutzer nipp unter
Einstellungen → Standard-Apps zum Standard für `tel` macht** — das setzt eine
`UserChoice` und wäre eine Systemeinstellung. Offen bleibt auch, ob nipp sich
über `RegisteredApplications` und `Capabilities\UrlAssociations` so eintragen
sollte, dass es in dieser Liste überhaupt erscheint — **das wäre eine
Entscheidung und eine eigene Messung, keine Folgerung aus diesem Abend.**

**T21 und T22 sind nicht bestanden und bleiben es:** sie verlangen Outlook
bzw. einen Browser-Klick und eine Wahl. Dazu kommt die Warnung für jeden, der
sie wiederholt: **Teams ist hier kein Zuschauer.** Der `sips:`-Aufruf hat es
gestartet (es war nicht gestartet), und ein `tel:`-Link aus Outlook wird auf
diesem Rechner voraussichtlich bei Teams landen, nicht bei nipp.

### Teil 2 — L7/T342: das fehlende Modul ist benannt

**Derselbe Fehler, auf einem frischen Rechner, bei jedem Start:**

    18:02:04.731 [WRN] ToastService Benachrichtigungen nicht verfuegbar: COMException 0x8007007E
                 (Das angegebene Modul wurde nicht gefunden.
                 Unable to load resource dll. Microsoft.WindowsAppRuntime.Insights.Resource.dll)

Der Plan (L7) und T342 zitieren nur die erste Zeile; **die zweite nennt das
Modul.** Es ist nicht der Rechner und keine Paketidentität:
`Microsoft.WindowsAppRuntime.Insights.Resource.dll` fehlt im Installationsordner
(`…\nipp\current`, 487 Dateien, keine mit «Insights»). Der self-contained
Publish (`WindowsAppSDKSelfContained=true`, `build\Release-Nipp.ps1`) legt die
übrigen Framework-DLLs neben die EXE, **diese nicht** — sie liegt nur im MSIX
des NuGet-Pakets `microsoft.windowsappsdk.runtime` (nicht in `…foundation`,
dort nur die Kopfdatei).

**Gemessen, mit nur dieser einen Datei als Unterschied** (derselbe Rechner,
derselbe Build, `publish` mit den Argumenten des Release-Skripts in einen
eigenen Ordner):

| Fassung | Protokoll |
|---|---|
| Publish ohne die Datei (Kontrolle, 18:11:21) | `Benachrichtigungen nicht verfuegbar: COMException 0x8007007E` |
| dieselbe, Datei aus dem MSIX daneben gelegt (18:11:32) | `Benachrichtigungen angemeldet` |
| Publish **nach der Reparatur** (18:18:53) | `Benachrichtigungen angemeldet` |

**Repariert** in `src/Nipp.App/Nipp.App.csproj`: das Target
`NippInsightsResource` holt die Datei bei `WindowsPackageType=None` aus dem
MSIX und legt sie ins Ausgabe- und Publish-Verzeichnis; die Version des
Windows App SDK steht dafür einmal (`NippWinAppSdkVersion`). `build\Release-Nipp.ps1`
prüft sie in der Vollständigkeitsprüfung. **Die ausgelieferte 0.9.16 hat den
Fehler weiter**; die Reparatur wirkt erst mit dem nächsten Release.

**Was offen bleibt, ausdrücklich:** **ob ein Toast sichtbar erscheint, ist
nicht gesehen** — es gab keinen eingehenden Anruf (kein Konto), und der
Erfolg ist hier nur die Zeile «angemeldet». T342 bleibt offen. **Nicht
gemessen** ist auch, ob Windows einem unpackaged Prozess ohne eigene
`AppUserModelID` einen Toast zustellt; `Register()` gelingt, mehr sagt das
nicht. Und: der **lokale Debug-Build** (unpackaged, nicht self-contained)
scheitert an **anderer** Stelle — `COMException 0x80040154 (Klasse nicht
registriert)` — **mit und ohne die Datei**; das ist die Framework-abhängige
Form, nicht die ausgelieferte, und wurde hier nicht weiter verfolgt.

**Build und Tests nach der Änderung:** `build Nipp.sln -c Debug` 0 Warnungen,
0 Fehler; `test Nipp.sln` 37 (Architektur) + 1 455 (Kern), alle grün.
### Nachtrag am selben Tag — nipp meldet sich als Anwendung an (ADR-082)

**Entschieden von Dominic am 26.11.2026:** nipp meldet sich bei Windows so an,
dass es unter «Standard-Apps» für `tel`, `sip`, `sips` und `callto` **wählbar**
ist und in «App auswählen» erscheint — `RegisteredApplications` +
`Capabilities\URLAssociations` + eine eigene ProgID, alles in HKCU. **`UserChoice`
schreibt nipp nicht** (Hash-geschützt, und die Wahl gehört dem Benutzer).

**Gemessen** mit `SHAssocEnumHandlersForProtocolByApplication` (die Liste, die
«App auswählen» speist; nur gelesen, nie `MakeDefault`):

| Zustand | `tel` | `sip`, `sips`, `callto` |
|---|---|---|
| nur nackte Schlüssel (0.9.16) | Teams, Smartphone-Link, Edge — **kein nipp** | Teams — **kein nipp** |
| mit Anmeldung (lokaler Debug-Build) | Teams, Smartphone-Link, **nipp**, Edge | Teams, **nipp** |

Gebaut: `ProtocolRegistry` (Naht `IRegistryStore`), von `WindowsIntegration`
gerufen; Knopf «Standard-Apps öffnen» auf der Einstellungsseite. Aufräumen beim
Deinstallieren: der vorhandene Velopack-Haken `OnBeforeUninstallFastCallback`
(`Program.RaeumeAuf`) ruft dieselbe Methode und zieht die neuen Schlüssel mit.

**Nicht gemessen:** dass ein `tel:`-Klick nach der Wahl von nipp in
Standard-Apps wirklich in nipp ankommt (T344, T21, T22) — das setzt eine
`UserChoice`, und die setzt der Benutzer. Die ausgelieferte 0.9.16 trägt die
Anmeldung nicht; sie wirkt erst mit dem nächsten Release. Auf diesem Rechner
stehen die neuen Schlüssel von Hand auf den installierten Stub
(`%LOCALAPPDATA%\nipp\Nipp.App.exe`), damit der Zustand zur Installation passt.

**Build und Tests:** `build Nipp.sln -c Debug` 0 Warnungen, 0 Fehler;
`test Nipp.sln` 37 (Architektur) + 1 470 (Kern), alle grün.

**Und der alte Arbeitsplatz vom 12.10.2026:** dort ist dieselbe Teams-Fassung
installiert (`MSTeams 26288.2004.5269.3420`, von Dominic am 26.11.2026
nachgesehen). Damit ist die offene Ursache aus dem Befund vom 12.10. **sehr
wahrscheinlich dieselbe** — Teams hielt die Protokolle, nipp war kein Kandidat.
**Belegt ist es nicht:** die Zuordnung (`AssocQueryString`) wurde dort nicht
gemessen. Nachzumessen lohnt sich nicht mehr; nach dem Update auf die Fassung
mit ADR-082 wird T21 dort ohnehin neu geprüft.

---


**02.11.2026 — der Anklopfton ist gehört, und drei Prüfzeilen sind durch.**
Erster Arbeitstag auf 0.9.16, fünf Gespräche. Dominic hat während eines
ausgehenden Gesprächs zweimal anklopfen lassen (6 und 17 Sekunden).

**T341, die Zeile, die gehört und nicht gelesen wird:** «der erste Call blieb
dran» und «anklopfen gehört und im nipp den zweiten Anruf gesehen». Damit
stimmen **beide** hörbaren Hälften — das Gespräch überlebt den Anklopfer, und
der Anklopfer fällt trotzdem auf. Im Protokoll zweimal `playFile …
nipp-callwaiting.wav`; `amplitude=1.000000` kommt im ganzen Tag nicht mehr
vor. Der Bericht des Gesprächs: 10 Verwürfe, **`Hoerbar 0`**, kein
Paketverlust.

**Die zweite `MSWASAPIWrite`-Kette ist geblieben** — 1 687 Durchläufe, exakt
die 16,9 Sekunden des Anklopfens. Nach dem Wortlaut von T341 ist die Zeile
damit nicht bestanden. **Aber die Messung sagt mehr als das Kriterium:** die
Annahme dahinter — bleibt die Kette, liegt darunter ein Problem — wird von
diesem Gespräch nicht gestützt. Die Kette war da und hat **null** hörbare
Störungen, **null** volle Ausgabepuffer und **null** Tickerverspätungen
gekostet. Der Ton war das Problem. Die Kette gehört ab jetzt zu L6 und A7,
nicht mehr zu L12 (ADR-081, Nachtrag).

**T337 bestanden, und es ist die deutlichste Bestätigung von ADR-080 bisher:**
in allen fünf Gesprächen trägt `Hoerbar` eine Zahl, und zwar **null** — auch
im schlechtesten, das 32 Minuten lief, 147 Verwürfe hatte und bei 4,59 je
Minute stand. Nach der alten Skala wäre das «hörbar gestört» gewesen; hörbar
war nichts.

**T338 bestanden, mit Gegenprobe und gezählt statt geschätzt:** der Bericht
meldet `Ausgabepuffer voll 25` und `Ticker spaet 2`, im Protokoll desselben
Zeitraums stehen 25 und 2 — deckungsgleich, ebenso 1 und 2 im nächsten
Gespräch, und null, wo der Bericht null sagt. `late wakeup by` kam an diesem
Tag nicht vor und bleibt ungeprüft.

**T336 ist nicht abgenommen, und zwar an mir gescheitert:** das
Infobereich-Menü liess sich in vier Anläufen nicht per UI Automation öffnen
(dreimal «Menü kam nicht», einmal `E_UNEXPECTED` in der UIA-Suche), während
`Beende-Nipp.ps1` denselben Rechtsklick zuverlässig schafft. Der Unterschied
ist ungeklärt. nipp blieb dabei unbeschädigt, kein `crash.txt`. Die Zeile
braucht jetzt drei Klicks von Hand.

**30.10.2026, abends — Runde 1 und 2 des Logbefunde-Plans gebaut, 0.9.16 ist
draussen.** Sechs Reparaturen in einem Zug, zentral getestet (1 492 Tests),
als Release ausgeliefert und auf dem Arbeitsplatz installiert. Umgesetzt mit
fünf parallelen Subagenten, je einer pro Dateikreis; gebaut und geprüft
wurde zentral.

**Was jetzt anders ist:**

- **Der Anklopfton gehört nipp** (R1.0, L12, **ADR-081**).
  `Core.SetTone(ToneID.CallWaiting, …)` mit einer eigenen Datei aus
  `Build-Sounds.py` — ein kurzer absteigender Doppelton bei −18 dBFS statt
  Vollaussteuerung alle zwei Sekunden. **Die Zahlen sind gewählt, nicht
  gehört**, und das steht im Skript, im ADR und in T341 genau so da.
- **Das Geisterkonto ist weg** (R1.1, L1) — und zwar nachgemessen, nicht nur
  gebaut: der Arbeitsplatz hatte den Zustand aus T335 tatsächlich, nach dem
  Start steht die Entfernung auf `[INF]` im Protokoll, `linphonerc` führt nur
  noch das echte Konto, **`No listening point matching` von 108 auf null**.
  **T335 ist damit am Schreibtisch bestanden.**
- **Dienstereignisse laufen über eine Stelle auf den UI-Thread** (R1.2, L2):
  `Nipp.App/Threading/UiDispatch.cs`, zwölf Empfänger umgestellt. Nicht der
  eine Zugriff abgesichert, der am 20.10. abgestürzt ist — *die Regel ist der
  Thread, nicht die Zeile*. T336 braucht das Gerät.
- **Zwei Störungsarten werden gezählt** (R1.3, L4): `cannot write output
  buffer` und `MSTicker: late wakeup by`, als **eigene** Arten und mit zwei
  eigenen Spalten im Werkzeug. Die Deutung bleibt offen, und sie steht auch so
  im Code.
- **Der Aufnahmeordner zieht nach** (R1.4, L8) — die Vermutung im Plan trug,
  der Mechanismus war ein anderer: `settings.json` zieht bei ADR-079 bewusst
  nicht um, aber das Ansichtsmodell löst den Pfad beim Laden auf und schreibt
  ihn bei **jeder** Änderung zurück; der alte Standard fror als Literal ein.
- **Die Einstellungsseite zeigt ein belegtes Tastenkürzel** (R1.5, L11). Die
  Anzeige existierte längst — es fehlte die Bindung im XAML, der berechnete
  Text ging ins Leere.

**0.9.16 ist installiert und angemeldet.** Damit ist **L3 erledigt**: ADR-080
war seit dem 12.10. gebaut und nie ausgeliefert, weshalb alle 60 Gespräche
`Hoerbar = ?` meldeten. **Die Zahl selbst liefert erst das nächste Gespräch —
T337 steht aus.**

**Gemessen statt entschieden, und das ist das zweitwichtigste Ergebnis des
Tages:** `tools/Zeige-Anmeldeluecken.ps1` beantwortet die Frage aus L5, die
bisher niemand gestellt hatte. Über vierzehn Tage **197 Lücken, 726 Minuten,
Median 0,08 Sekunden** — 150 kürzer als fünf Sekunden, nur elf länger als zehn
Minuten. **Die Entprellung bleibt deshalb, wie sie ist.** Die Gesamtminuten
kommen aus den wenigen langen Lücken, und die sehen nach ausgeschaltetem
Rechner aus; *gemessen ist das nicht*, und wer die Entprellung doch anfasst,
misst es zuerst.

**Drei Entscheide von Dominic** (30.10.): Debug bleibt an, solange die
A7-Jagd läuft; die Provisionierungsadresse auf diesem Arbeitsplatz ist
geleert; die fehlenden Toasts sind **ein eigener Befund** und nicht länger
ein Anhängsel von T110 — neue Prüfzeile **T342**.

**Was offen bleibt und eine Person braucht:** **T341** (der Hörtest zum
Anklopfton, und mit ihm die unsichere Hälfte — bleibt die zweite
Ausgabekette?), **T337** (ein Gespräch für die Spalte `Hoerbar`), **T338**
(die neuen Störungsarten im Bericht), **T336** (Gerätewechsel über das
Infobereich-Menü), die zweite Hälfte von **T340** (wo eine Aufnahme wirklich
landet), und **T342**.

**30.10.2026 — Vierzehn Tage Protokoll ausgewertet: zwölf Befunde, ein Plan,
sieben neue Prüfzeilen.** Gelesen wurden die Protokolle vom 17. bis 30.10.
(224 MB), `crash.txt` und `settings.json` des laufenden Arbeitsplatzes. Alles
steht in **`docs/plans/LOGBEFUNDE-PLAN.md`**, die Prüfzeilen sind **T335 bis
T341**.

**Der schwerste Befund kam nicht aus den Protokollen, sondern von Dominic**
(L12): während eines Gesprächs übertönt ein zweiter eingehender Anruf das
laufende. Nachvollzogen — der `ToneManager` des SDK spielt den Anklopfton mit
`amplitude=1.000000` alle zwei Sekunden unbegrenzt **in den Audioweg des
laufenden Gesprächs** (`using audio from current call`), dazu eine **zweite
`MSWASAPIWrite`-Kette** auf demselben Gerät, am 23.10. elf Sekunden lang.
**nipp steuert diesen Ton nirgends** — `SetTone`, `ToneID` und
`CallToneIndicationsEnabled` kommen im ganzen Code nicht vor; es ist
unverändertes SDK-Verhalten, das nie jemand entschieden hat. **Und er erzeugt
keine einzige Fehlerzeile.** Das ist die Lehre dieser Auswertung: *was am
meisten stört, muss sich nicht beschweren* — eine Fehlerstatistik hätte L12
nie gefunden.

**Was sonst gefunden wurde, in der Reihenfolge der Wirkung:**

| | Befund | Beleg |
|---|---|---|
| **L1** | Ein Konto, das nur noch das SDK kennt — das Testkonto steht in `linphonerc` mit `reg_sendregister=1`, nicht in `settings.json` | 211 Fehlerzeilen, 132 Registrierungsversuche. `RemoveAccountAsync` räumt richtig auf, **wird aber nur von der Einstellungsseite gerufen** |
| **L2** | Absturz beim Audiogerät-Wechsel über das Infobereich-Menü | `crash.txt` 20.10. 11:51:47, `COMException 0x80070580` — das Menü von H.NotifyIcon läuft nicht im UI-Thread, `OnSettingsChanged` greift von dort auf `AppWindow` |
| **L3** | **ADR-080 ist gebaut und nie ausgeliefert** | 60 von 60 Gesprächen melden `Hoerbar = ?`; installiert ist 0.9.15, der Commit ist vom 12.10. Die Erklärung in CLAUDE.md («Protokoll von vor dem 12.10.») ist für diese Protokolle **falsch** |
| **L4** | `SdkStoerung` zählt zwei Störungstexte nicht | `cannot write output buffer … not enough space` (149×) und `MSTicker: late wakeup by N ms` (8×), beide auf `[ERR]`, beide in keinem Muster |
| **L5** | Netzwerkwechsel in Salven | 2 126 erkannt, 979 ans SDK gemeldet, bei 2 s Entprellung. **Ungemessen ist, worauf es ankommt:** wie lange nipp danach abgemeldet war |
| **L6** | Die Audiokette wird je Gespräch mehrfach aufgebaut | 304 `output initialized` auf 60 Gespräche. Ohne Deutung — gehört zu A7 |
| **L7–L11** | Toasts unpackaged nicht verfügbar (3×, §8.6/T110); `RecordingDirectory` zeigt noch ins Velopack-Verzeichnis (gegen ADR-079); `ProvisioningUri` zeigt auf eine Kontaktsuch-Adresse und liefert bei jedem Start 404; Debug dauerhaft an (16 MB/Tag); `Ctrl+Shift+A` dauerhaft belegt, ohne dass es die Oberfläche zeigt | |

**Was ausdrücklich kein Befund ist:** die rund 5 000 Fehlerzeilen vom 22. und
23.10. An beiden Tagen war das Netz weg, und nipp hat sich jedes Mal selbst
wieder angemeldet. Zu kritisieren ist die Lautstärke des Protokolls, nicht das
Verhalten.

**Umsetzung in vier Runden**, siehe Plan: R1.0 ist der Anklopfton (vor allem
anderen, er braucht die Anlage und ein Ohr), dann die Schreibtisch-Reparaturen,
dann das Release 0.9.16 — **nach** den Reparaturen, damit eine Fassung alles
trägt —, dann die Messung zu L5 und drei Fragen, die eine Entscheidung
brauchen.

---


**Befund 12.10.2026 — `tel:`-Links erreichen nipp auf diesem Arbeitsplatz
nicht (T21, T22 nicht bestanden) — und die erste Erklärung dafür war falsch.**

**Zuerst die Korrektur, weil sie die lehrreichere Hälfte ist.** Der erste
Befund lautete: «der Velopack-Stub reicht das Argument nicht durch». Das war
**falsch, und zwar aus einem Messfehler**: die Probe wartete nach dem Start
vier Sekunden auf die Protokollzeile. Der Weg über den Stub muss aber erst
einen Prozess starten, und das dauert länger. Nachgemessen mit einer Wartezeit
von 15 Sekunden **und** mit der Kommandozeile des Kindprozesses:

    "…\nipp\current\Nipp.App.exe" tel:xyztest        <- der Stub reicht durch
    Anruf-URI empfangen, 0,6 s nach dem Aufruf       <- und nipp verarbeitet es

**Der Stub macht seine Arbeit.** Eine zu kurze Wartezeit sah aus wie eine
Ursache — dieselbe Klasse Fehler wie die Kommentare, die eine Ursache
behaupten, ohne sie gemessen zu haben (CLAUDE.md, W2.7).

**Was wirklich gemessen ist:**

| Weg | Ergebnis |
|---|---|
| `…\nipp\Nipp.App.exe tel:xyztest` (Stub von Hand) | **funktioniert**, 0,6 s |
| `…\nipp\current\Nipp.App.exe tel:xyztest` (direkt) | **funktioniert** |
| `Start-Process 'tel:xyztest'` (über die Registrierung) | **nichts nach 15 s** |

nipps eigene Kette ist also in Ordnung — Aktivierung, Entpacken der Nummer,
Wählen. **Was nicht funktioniert, ist der Weg dorthin über Windows.**

**Ein Verdacht kam dazu und ist wieder weg.** In **HKLM** steht ein zweiter
`tel:`-Handler — **Bria Enterprise**, der Drittanbieter-Client, den nipp
ablösen soll, auf dieser Maschine noch installiert. nipp registriert sich in
HKCU, und es lag nahe, dass HKLM gewinnt.

**Der Trenntest widerlegt das.** nipp registriert vier Protokolle, Bria nur
drei: `sips:` beansprucht **nur nipp**, ohne jeden Konkurrenten. Es scheitert
**genauso**. Damit ist Bria entlastet.

| Protokoll | HKLM (Bria) | HKCU (nipp) | über ShellExecute |
|---|---|---|---|
| `tel:` | ja | ja | scheitert |
| `sips:` | **nein** | ja | **scheitert auch** |

**Und das Messwerkzeug ist es auch nicht.** Drei verschiedene Wege zu
ShellExecute — `Start-Process`, `explorer.exe`, `cmd /c start` — bleiben alle
folgenlos. Es erscheint **kein Auswahldialog**, es steht **nichts im
Ereignisprotokoll**, und es wird **kein Prozess gestartet**. Es passiert
stumm nichts.

**Damit ist der Stand:** nipps Kette ist nachweislich in Ordnung, der Weg über
Windows erreicht sie nicht, und **die Ursache ist offen**. Die Registrierung
sieht vollständig aus (`URL:tel`, `URL Protocol`, `shell\open\command` auf den
Stub); eine `UserChoice` für `tel:` gibt es nicht.

**Der nächste Schritt** ist ein Werkzeug, kein Rateschritt: Process Monitor
(Sysinternals) zeigt, welchen Registrierungsschlüssel ShellExecute liest und
wo es aufgibt. Alternativ sagt ein **frischer Rechner**, ob es an dieser
Maschine liegt — und deshalb gehören T21 und T22 dorthin und nicht an den
Schreibtisch.

**Zwei Dinge, die dieser Abend gekostet hat und die hier stehen bleiben
sollen:** eine zu kurze Wartezeit sah aus wie eine Ursache, und ein
naheliegender Verdächtiger (Bria) sah aus wie eine Erklärung. **Beide waren
falsch, und beide hätten als Befund im Repo gestanden**, wenn nicht
nachgemessen worden wäre. Der Trenntest über `sips:` hat dreissig Sekunden
gekostet.

---


**Stand 12.10.2026 — die Gegenprobe zu ADR-078 hält, und die Zahl, an der sie
gemessen wurde, mass das Falsche.**

Ein Arbeitstag mit vier Gesprächen, ausgewertet statt nacherzählt.

### Die Gegenprobe ist durch — ADR-078 bestätigt

Zwei lange Gespräche ohne Echo-Canceller (24:24 und 12:52) liegen bei **0,86
und 0,47 Verwürfen je Minute** gegen **5,40** mit Canceller am 09.10. Das ist
das erwartete Band (0,15 bis 1,78), und die Entscheidung, die Echounterdrückung
auf dieser Maschine aus zu lassen, steht.

### ADR-080 — ein verworfener Puffer ist noch keine hörbare Störung

Beim Nachmessen fiel auf, dass die Flusskontrolle mit
`strategy=[1]` (`soft`) läuft: sie **sucht sich zum Wegwerfen eine leise
Stelle**. An diesem Tag stand bei **45 Verwürfen 45-mal** eine zur Verfügung —
die Meldung «too many samples to drop, dropping entire frame» kam **kein
einziges Mal**. Die 45 Verwürfe waren damit mit grosser Wahrscheinlichkeit
**nicht hörbar**, und der Bericht meldete sie trotzdem als Störungen; bei
einem Gespräch von 2:55 ergab das 4,46 je Minute.

Gebaut: `StoerungsArt.VerwurfHoerbar`, der Bericht trägt `davon hoerbar`
**immer** mit (auch bei null), zwei neue Tests in `SdkStoerungTests`, und der
Satz in `CLAUDE.md` («1,4/Min ist hörbar gestört») ist gestrichen — er war
eine Annahme. **ADR-078 wird davon nicht schwächer:** dort war die Hörbarkeit
gehört, nicht aus der Zahl erschlossen.

### Das Werkzeug zeigte die Spalte nicht, auf die es ankommt

`Zeige-Gespraeche.ps1` rechnet `ProMinute` seit dem 08.10. aus und stellte sie
als vorletzte Spalte in ein `Format-Table -AutoSize` — womit sie an der
Konsolenbreite **als erste abgeschnitten** wurde. `MOS min` und `Verlust max`
standen in der Berichtszeile und wurden gar nicht gelesen. Beides ist
nachgezogen; dazu `-AlsObjekte` für die Weiterverarbeitung, denn das Skript
formatierte selbst und gab nichts an die Pipeline. Nebenbei sichtbar
geworden: `ProMinute` und `MOS min` laufen sauber gegenläufig.

### Neue Spur für A7, nicht entschieden

**`Could not get buffer` — die bisherige Signatur — kam in keinem der vier
Gespräche vor.** Stattdessen steht dort ein Ausgabepuffer von **200 ms** bei
10 ms Geräteperiode, der dauerhaft zu **90 %** voll läuft, und ein Gerät, das
8 kHz mono ablehnt (1:6 hochgerechnet, auf Stereo verdoppelt). Der Überlauf
entspricht **0,4 % Taktunterschied**. nipp stellt an dieser Kette heute
nichts ein. **Was fehlt, ist ein Hörtest** — nach ADR-080 taugt die
Verwurfzahl nicht mehr als Beleg. Einzelheiten in
`docs/plans/AUDIOQUALITAET-PLAN.md`.

---


**Stand 09.10.2026 — der Echo-Canceller vom Vortag war falsch, und auf dem Weg
zur Installation fiel ein Datenverlust-Risiko auf.**

Ein Tag mit drei ADRs, zwei Releases und einem Befund gegen die eigene Arbeit
vom Vortag.

### ADR-078 — die Echounterdrückung ist aus, weil es kein Echo gibt

Die Nachmessung zu ADR-076 zeigte das Gegenteil des Erhofften: der tags zuvor
eingeschaltete Canceller **verschlechtert** die Sprachqualität.

| | Verwürfe je Gesprächsminute |
|---|---|
| ohne Canceller (05.–07.10.) | 0,15 – 1,78 |
| **erstes Gespräch mit Canceller** (08.10., 14:28) | **10,2** |
| **09.10., 19:37 Gespräch** | **5,4** |

Dazu **124 Mal** `Not enough ref samples, using zeroes` — null an allen zwölf
Protokolltagen davor. Und hörbar, aus dem Betrieb: «gut, aber gegen Ende des
Gesprächs war ein Rauschen und leichte Verzerrung». Die Verwürfe setzen um
09:40:08 ein, das Gespräch lief bis 09:49:56.

**Die nachgeholte Kalibrierung (T33, seit P5 offen) erklärt warum:** auf dieser
Maschine gibt es **kein Echo** — gemessen mit den Notebook-Lautsprechern als
Standardgerät, also im ungünstigsten Fall.

**Und sie lag seit P5 in Reichweite.** Das SDK meldete `Echo calibration
succeeded, no echo has been detected`; nipp schrieb «lieferte kein Ergebnis»,
weil der Code `EchoCancellationCalibration` pollte und nur Werte über null als
Ergebnis nahm — der Status `DoneNoEcho` legt dort eine Null ab. **Hätte nipp
das gelesen, wäre ADR-076 nie entstanden.** Jetzt liest es
`OnEcCalibrationResult`; nebenbei dauert die Messung 4 statt 25 Sekunden, weil
das Pollen immer in die Zeitgrenze lief.

**T332 und T333 sind trotzdem bestanden:** `MSSpeexEC` mit Count 117714 in
einem 19-Minuten-Gespräch, und der Gesprächsbericht trägt 1168 Messungen bei
1177 Sekunden. Beides funktioniert wie gebaut — es war die falsche Sache.

### ADR-079 — die Daten liegen jetzt unter `bv2\nipp`

Beim Umstellen vom Build-Verzeichnis auf eine richtige Installation brach das
Setup ab:

```
Installation Directory: "C:\Users\...\AppData\Local\nipp"
Directory already exists, and user cancelled overwrite.
```

Velopack installiert mit `packId nipp` nach `%LOCALAPPDATA%\nipp` — **genau
dorthin, wo die Daten lagen**. Zwei Folgen: eine Installation war auf jedem
Rechner unmöglich, auf dem nipp schon einmal gelaufen war, und **eine
Deinstallation hätte Anrufliste und Zugangsdaten mitgenommen**.

Möglich wurde das, weil der Pfad an **elf Stellen** von Hand im Code stand.
Jetzt entscheidet ihn `NippPfade`; `DatenUebernahme` holt Altbestand einmalig
herüber und wirft dabei nie — sie läuft vor dem Protokoll und vor WinUI.

### Zwei Releases

**0.9.14** ging raus, bevor der Umzug gebaut war. **0.9.15** folgte
unmittelbar und ist die Fassung, die jetzt läuft — installiert, aus
`%LOCALAPPDATA%\nipp\current`, Daten unter `bv2\nipp`.

Dabei behoben: `VersionPrefix` stand auf 0.9.2, während draussen v0.9.13 lief.
Ein lokaler Build meldete im Protokoll eine Version, die dreizehn Releases alt
aussah.

### Was am Gerät aussteht

| Zeile | was fehlt |
|---|---|
| **Die Aussetzer** | Die Gegenprobe ohne Canceller. Ein paar längere Gespräche auf 0.9.15, dann `Zeige-Gespraeche.ps1` — **die Auswertung ist für die Woche ab dem 13.10.2026 verabredet** |
| **T334** | Dass eine **Deinstallation** die Daten stehen lässt. Gehört auf einen frischen Rechner; auf einem Arbeitsplatz mit echten Zugangsdaten wird das nicht ausprobiert |
| **T332, zweite Hälfte** | Gegenstandslos, solange der Canceller aus ist |

---



**Stand 08.10.2026 — eine Woche Alltag nachgemessen, und zwei Dinge gebaut,
die den nächsten Durchgang billiger machen.**

Anlass war eine Meldung aus dem Betrieb: «Ich hatte ein paar Mal Probleme mit
der Sprachqualität, vor allem beim letzten Call.» Ausgewertet wurden vier
Protokolltage (05. bis 08.10.2026, 57 MB, Debug), **25 verbundene Gespräche**.

### Was die Woche ergeben hat

| | |
|---|---|
| **Das Rauschen ist weg** | `MSNoiseSuppressor` steht in keiner Filterstatistik mehr. Die Gegenprobe A6 vom 16.09.2026 hält im Alltag |
| **Die Aussetzer nicht** | Das gemeldete Gespräch: 13 Verwürfe bis 46 ms, drei Ticker-Verspätungen bis 87 ms, geballt in den ersten zwei Minuten. **1,4 Verwürfe je Minute** gegen 0,04 beim besten Gespräch der Woche |
| **Das Netz ist ausgeschlossen** | Null Prozent Verlust, 0,5 bis 1,75 ms Jitter, 5 bis 25 ms Laufzeit — durchgehend. Die Ursache sitzt **lokal in der Wiedergabe** |
| **Ein einzelner Filter auch** | Höchste Einzellast 11,17 ms. Die Erklärung vom 16.09.2026 (ein Filter überzieht den Tick) trägt hier nicht |

**Offen und ungemessen bleibt die Ursache.** Der nächstliegende Kandidat war
der **Debug-Build**, auf dem der Arbeitsplatz monatelang lief; seit diesem Tag
läuft er auf **Release** (`src\Nipp.App\bin\x64\Release\…`), und das ist die
laufende Gegenprobe. Alles dazu im `AUDIOQUALITAET-PLAN.md`, Abschnitt
«Nachmessung im Alltag».

### ADR-076 — der Echo-Canceller, einen Monat zu spät

Bei derselben Durchsicht stand die Zahl da, die ADR-006 Punkt 2 seit dem
07.09.2026 vorhergesagt hatte: **`MSWebRTCAEC` mit `Count 0` in allen 128
Filterstatistiken.** Die Echounterdrückung hat in keinem Gespräch dieser Woche
gearbeitet, bei 27 Abschaltmeldungen und 29 von 29 Verhandlungen bei 8 kHz.

Das war **nicht neu** — es stand im ADR, im Audioplan unter H5 und als Hinweis
in den Einstellungen. Neu war nur, dass die **Folgefrage** nie jemand angefasst
hatte: ob `EchoCancellerFilterName` einen Filter zulässt, der 8 kHz kann. Er
lässt. `MSSpeexEC` steht in `mediastreamer2.dll`, es brauchte eine Zeile.

**T332, Protokollhälfte bestanden am selben Tag:** vier Anrufe, alle PCMU/8000,
`MSSpeexEC` mit Count 14, 12, 12 und 14 — Mittel um 0,11 ms. Die
Abschaltmeldung steht zuletzt um 13:44:17, also vor dem Wechsel. **Offen bleibt
das Gehör:** ob die Gegenseite sich noch selbst hört.

### ADR-077 — jedes Gespräch hinterlässt eine Zeile

Die Auswertung oben hat **eine Stunde von Hand** gekostet: Gespräche aus
Zustandswechseln zusammengesucht, Störungen über Zeitfenster zugeordnet,
Verlustwerte aus verstreuten Analysatorzeilen gelesen. Die Zahlen waren alle
da, nur nicht an einer Stelle.

Seither schreibt jedes verbundene Gespräch beim Ende **eine Zeile** auf
`Information` — Dauer, Codec, Echo-Zustand, Geräte, Verlust, Umlauf,
Jitterpuffer, MOS, und gezählt: Verwürfe, Ticker-Verspätungen, Pufferfehler.
Gelesen wird sie mit **`.\tools\Zeige-Gespraeche.ps1`**.

Dass nipp dafür seine eigenen Protokollzeilen liest, ist kein Umweg: diese vier
Ereignisse meldet das SDK **ausschliesslich** über das Protokoll. Sie kommen
als `Warning` und `Error` durch, also auch ohne Debug — und Debug kostet rund
20 MB am Tag und ist im Alltag aus, also genau dann, wenn die Probleme
auftreten.

**T333 ist zur Hälfte abgenommen:** die Zeile erscheint, Kennung und
Echo-Zustand stimmen. Die Audiozahlen fehlen — beide Testanrufe dauerten eine
halbe Sekunde, und darin liegt kein Sekundentakt.

### Was am Gerät aussteht

| Zeile | was fehlt |
|---|---|
| **T332** | Ein Gespräch über Lautsprecher: hört sich die Gegenseite selbst? |
| **T333** | Ein Gespräch von mehr als ein paar Sekunden — dann müssen `Messungen` ungefähr der Dauer in Sekunden entsprechen |
| **Die Aussetzer** | Ein paar Tage Alltag auf dem Release-Build, dann Verwürfe je Minute gegen die Werte dieser Woche halten |

---



**Stand 23.09.2026, abends — der erste Tag an der Anlage, und er war schon
gelaufen, bevor er begann.** nipp lief an diesem Tag **11 Stunden 55 Minuten
am Stück** im echten Betrieb, auf Debug, mit **17 Gesprächen** und einem
Headset. Damit lag ein vollständiger Messtag im Protokoll, bevor irgendjemand
eine Prüfzeile aufgeschlagen hatte — **197 532 Zeilen**, aus denen sich fünf
Zeilen der Matrix abnehmen liessen, ohne dass ein einziger Anruf dafür geführt
werden musste.

| Zeile | was jetzt gilt |
|---|---|
| **T255** (Abbruchkriterium) | **bestanden.** Alle 864 `response="…"` und alle 15 355 Anzeigenamen maskiert, die Benutzerteile der Adressen ebenso; keine der 3 423 Ziffernfolgen ab sieben Stellen ist eine Rufnummer. Gegenprobe bestanden — Antwortcodes, Zustände und Filterketten lesbar, `Test-Blf.ps1` läuft durch |
| **T256** | **bestanden, mit einer Korrektur an der Erwartung:** ein voller Tag ergibt **197 532 Zeilen**, nicht die dort angenommenen ~34 000 |
| **T143** | **bestanden.** Early Media, Audiostrom nach 418 ms, `RingbackWatch` schweigt — so soll es sein |
| **T82** | **bestanden am Jabra Link 400.** Vier Annahmen und vier Auflegen am Gerät, kein `DeviceLost`. Engage 75 und PRO 9470 stehen aus |
| **T34** | 11 h 55 min, **0 Abstürze, 0 fehlgeschlagene Anmeldungen** bei 36 Erneuerungen. Die Zeitvorgabe ist übererfüllt, **die 50 Anrufe fehlen** |

**T310 ist geschärft, ohne dass die Ursache gefunden wäre.** Die
`Could not get buffer`-Fehler liegen nicht verstreut, sondern als **Burst in
ein bis zwei Millisekunden, rund 1,9 s nach Beginn des Audiostroms** — zweimal
an diesem Tag, 68 und 9 Stück, beide Male im Early Media, und beide Gespräche
liefen danach sauber weiter. Damit ist es **kein Dauerzustand, sondern ein
einmaliger Stall, der in einer Schleife gemeldet wird**: die Zahl sagt, wie
lang die Schleife lief, nicht wie schlimm es war. Das erklärt, warum sie über
sechs Messungen zwischen 2 und 68 schwankt. A7 bleibt offen.

## 25.09.2026, abends: das Tuten beim Rauswählen

**Gemeldet:** «Wenn ich raus wähle, höre ich nicht immer den Summton und das
Tuten.» **Es war nicht «nicht immer» — es war jedes Mal, wenn der Ton von nipp
hätte kommen sollen.** Was hörbar war, kam von der Anlage.

**Die Messung, und sie ist eine Zeile im Trace:**

```
ausgehend, ohne Early Media:  MSFilePlayer → … → MSTee → MSVoidSink      still
eingehendes Klingeln:         MSFilePlayer → … → MSTee → MSWASAPIWrite   hörbar
```

Das SDK baut den Ruftonstrom und hängt ihn an eine **Leersenke**, weil der
Anrufstrom die Wiedergabekarte **532 ms vorher** reserviert hat. Drei von drei
Anrufen an einem Tag, dazu die Protokolle zweier Vortage — **und es lag nicht
am Umbau der Nacht davor**, am 23. und 24.09. endete dieselbe Kette ebenso.

**Behoben (ADR-075):** `RingbackWatch` springt jetzt auch ohne Early Media ein.
Der Abbruch mit der Begründung «kein Early Media heisst, das SDK spielt seinen
eigenen Rufton» ist entfallen — **er war nie gemessen, stand aber als Kommentar
im Code und als grüner Test daneben.** Ein Test, der eine Annahme festhält,
macht sie nicht wahr; er schützt sie.

**Am selben Abend gehört: T331 bestanden**, beide Hälften. Und der befürchtete
Doppelton ist ausgeschlossen — das SDK spielt weiter in die Leersenke, nipps
Player öffnet das Gerät; nur einer der beiden Wege erreicht eine Karte.

**Was dabei nebenbei belegt wurde:** der umgebaute Telefonie-Kern aus der Nacht
zuvor trägt. An diesem Tag liefen **sieben Gespräche** darüber — bis zu zehn
Minuten, alle verbunden, alle sauber beendet, **kein einziger Fehlschlag im
Protokoll**. T04 bis T09 bleiben trotzdem als Zeilen offen; gehört ist nicht
gemessen.

## 24.09.2026, abends und nachts: was ohne Dominic zu holen war

**Auftrag:** «Was könntest du erledigen, ohne dass ich etwas machen muss?» —
dann «los», dann «zieh alles durch bis morgen früh». Der Plan dazu steht in
`docs/plans/ALLEINGANG-PLAN.md`.

**Das Erste, was der Plan gekostet hat, war eine ehrliche Zahl:** von 137
offenen Prüfzeilen sind **120 ohne Dominic nicht zu haben** — die Anlage, die
Headsets, ein frischer Rechner (Sandbox und Hyper-V sind hier nicht
installiert, die Konsole läuft ohne Adminrechte, und die Maschine ist ARM64),
Windows 10, Outlook mit COM, x64-Hardware.

### Sieben Zeilen haben ein Ergebnis bekommen

| | |
|---|---|
| **T174** | **bestanden.** Frischer Klon von GitHub, SDK nach eigener Anleitung, Prüfsumme stimmt, 0 Warnungen, 1311 Tests grün — die ganze Kette in **4 Minuten** statt der veranschlagten halben Stunde |
| **T72, T246, T288** | **bestanden.** Alle drei hingen an einer fehlenden Datenlage; die Attrappe neben dem Repo kann jetzt eine Antwort über 8 KB, zwei Personen mit derselben Zentrale und einen Namen, der im Team **und** in der Quelle steht |
| **T311** | **bestanden nach einer Reparatur am selben Abend** — siehe unten |
| **T101** | **bestanden.** Das Ziehen im Karten-Designer ist gebaut (K4); die Zeile stand seit Monaten mit «noch nicht gebaut» da |
| **Ziehvorschau V8** | Der **Zug auf einen Gruppenkopf trägt.** Offen bleibt dort nur «hell bei 150 %», eine Augenprüfung |

### Zwei Befunde, einer repariert

**Die Lampe hing einen Takt zu spät an einer geänderten SIP-Adresse.** Direkt
nach der Änderung meldete nipp «11 Nebenstellen abonniert (0 neu)», erst die
nächste beliebige Änderung brachte «12 (1 neu)». **Ursache im Code belegt:**
`BlfService` und `ShellViewModel` hingen beide an `SettingsService.Changed`,
der Dienst lief zuerst und las einen `ContactStore`, den erst das ViewModel
aktualisiert — **was ein Dienst zu sehen bekam, entschied die
Erzeugungsreihenfolge im Container.** Behoben über `ContactStore.TeamReloaded`:
der Speicher meldet jetzt, **dass die Daten stehen**, statt dass jemand
gespeichert hat. Am laufenden Programm zweimal nachgemessen.

**Drei Gründe, warum ein Mausklick still ins Leere geht** — alle am Werkzeug:
fehlendes DPI-Bewusstsein (bei 150 % rund 70 Pixel daneben), das Fenster der
messenden Konsole im Vordergrund, und `SetCursorPos`, aus dem gar kein Zug
entsteht. **Der zweite erklärt rückwirkend, woran T311 am 22.09. liegenblieb**
— es war kein fremdes Programm, es war das eigene Terminal. `Test-Ui.ps1` kann
jetzt die echte Maus.

### H5 ist gebaut

Die Einstellung **«Meldungen ans Headset senden»**, vorbelegt mit ein, auch als
Profilpfad `advanced.send-headset-signals`. **Aus heisst aus — auch für den
Abschlussbericht**: wer mitten im Klingeln abschaltet, löscht die Lampe am
Gerät selbst. Prüfzeile **T330** steht in der Matrix.

### W2.1 ist angefangen: B0 bis B8 in einer Nacht

**Die Regel steht als ADR-074.** Die vorgeschlagene `ISdkCore`-Fassade wäre der
falsche Weg gewesen — 46 Core-Member ohne virtuelle Member, rund achtzig
Durchreichungen, die selbst ungetestet blieben. Stattdessen: **was das SDK
liest**, wird einmal übersetzt; **was daraus folgt**, entscheidet eine reine
Klasse; **was das SDK tut**, bleibt im Dienst und wird am Gerät geprüft.

| Etappe | Was daraus wurde |
|---|---|
| **B1** | `CallSnapshot` + `CallFlow`; `OnBridgeCallStateChanged` von **165 auf 27 Codezeilen**, keine Entscheidung mehr darin. 24 Tests für die sechs teuer bezahlten Regeln |
| **B2** | `AccountRegistry` — drei Wörterbücher wurden eine Klasse, dazu die Gegenprobe aus ADR-060 (nur echte Änderungen melden). 20 Tests |
| **B3** | `AudioDeviceChoice` — was ein Gerätewechsel bedeutet. 9 Tests |
| **B4** | `PresenceWatch` — welcher Abonnementzustand gemeldet wird. 10 Tests. **Das Erneuern bewusst nicht gebaut** |
| **B5** | `CallAddressing` — wählbare Adresse und Aufnahmename. 17 Tests |
| **B6** | Zwei der drei Zusagen hatten schon Tests; gefehlt hat `RequiresRestart`. 6 Tests |
| **B7** | `HidReportDeutung` und `LampenSammler`. 15 Tests |
| **B8** | `CallbackFanOutTests` — **und ein Befund**, siehe unten. 6 Tests |

**Aus 1274 Tests sind 1433 geworden.** nipp läuft nach jedem Schritt, meldet
sich an und protokolliert fehlerfrei.

**Der Befund aus B8:** der Wächter rettet den Prozess, **aber nicht das
Ereignis**. Ein Multicast-Delegat bricht beim ersten Fehler ab — wer **nach**
dem werfenden Abonnenten angemeldet ist, bekommt nichts. An `CallStateChanged`
hängen acht Abonnenten, darunter die Seitennavigation und der Schreibzugriff
auf die Anrufliste; **welche Reihenfolge gilt, steht an keiner Stelle
geschrieben**. Drei Wege stehen in ADR-074, entschieden ist nichts.

### Der Vorbehalt, und er ist der wichtigste Satz dieses Abschnitts

**Auf dem Arbeitsplatz läuft jetzt ein umgebauter Telefonie-Kern, durch den
noch kein einziges Gespräch gegangen ist.** Die Tests zeigen, dass die
Entscheidungen stimmen — nicht, dass das SDK danach tut, was es soll.
**T04 bis T09 sind erneut fällig** und tragen den Nachtrag in der Matrix. Der
erste Anruf ist der erste echte Test; der Stand von vorher ist Commit
`826a568`.

## 24.09.2026, morgens: 0.9.13 ist draussen

**Das erste Release seit dem 16.09.** Dazwischen lagen **63 Commits** — die
ganze Schreibtisch-Runde A1, der Umbau des Vermittelns (ADR-073), was der
erste Tag an der Anlage gekostet und gebracht hat, und die drei
Alltagsmeldungen. Nichts davon war bei irgendeinem Arbeitsplatz angekommen:
«Aktualisieren» fand 0.9.12 und meldete, es sei alles aktuell.

**Was geprüft wurde, bevor es hochging** — und nicht erst danach:

| | |
|---|---|
| Native Kette | 325 DLLs, **8 von 8 Grammatiken**, 346 MB. Das ist der Befund aus R0, der lokal unsichtbar bleibt und erst auf dem Zielrechner zuschlägt |
| Fassung | die EXE meldet `0.9.13+01253e8` — genau der Commit, der gepusht wurde |
| Delta | gegen 0.9.12 gebaut: 7 Dateien gepatcht, 647 unverändert, **1,8 MB** statt 141 |

**Und danach am veröffentlichten Release**, nicht am lokalen Verzeichnis:
`v0.9.13` steht als **Latest**, kein Entwurf, keine Vorabversion; der Tag zeigt
auf denselben Commit; alle fünf Dateien hängen dran; `Setup.exe` und Delta
liefern **HTTP 200** mit exakt den erwarteten Bytezahlen.

**Zwei Dinge haben dabei Zeit gekostet und stehen jetzt in CLAUDE.md:**

- **`-SkipBuild` überspringt nur den Publish, nicht das Paketieren.** `vpk pack`
  lief trotzdem und brach ab, weil das Paket schon dalag. Zum reinen Hochladen
  eines fertigen Pakets gibt es `vpk upload github` direkt — mit dem x64-Host.
- **Der hochgeladene Feed ist 500 Bytes, der lokale 6,5 KB.** Das sah nach
  halbem Upload aus und ist keiner: am Release hängt nur der Feed **dieses**
  Releases. 0.9.12 hat ebenfalls 500 Bytes, es ist seit 0.9.6 bei jedem so.

**Der Vorbehalt bleibt, und er ist der wichtigste Satz dieses Abschnitts:**
belegt ist, dass das Release **vollständig und abrufbar** ist — nicht, dass ein
installiertes nipp es findet und einspielt. **T120 bis T133 sind offen**, alle
mit Rüstzeug F. Die Update-Kette ist seit dem 07.09. gebaut und bis heute nie
abgenommen. Dazu kommt: das Setup ist **unsigniert** (AP9.2, T130) — beim
ersten Start sagt Windows «Unbekannter Herausgeber».

## Noch später: drei Meldungen aus der Benutzung

**Drei Sachen, die im Alltag störten**, gemeldet nach dem Gerätetag und am
selben Abend gebaut — `docs/plans/ALLTAG-PLAN-3.md`, Prüfzeilen **T324 bis
T329, alle sechs bestanden**.

| | Meldung | Was es war |
|---|---|---|
| **A** | Ein Suchtreffer mit zwei Nummern zeigte die zweite nicht | **Eine fehlende Zeile XAML.** `SelectionChanged` hing an der Team- und an der Outlook-Liste, **nicht** an der Trefferliste — der aufklappbare Bereich war in der Vorlage längst da, `UpdateContactDetails` zählte die Liste schon mit auf, ausgelöst hat ihn nie jemand |
| **B** | Beim Bearbeiten einer Nebenstelle musste man ganz nach unten scrollen | Das Formular stand unter einer **ungedeckelten** Liste, und der Stift bewegte weder Bildlauf noch Fokus. Jetzt sind beide Listen gedeckelt (wie die Integrationsquellen seit jeher), der Stift holt das Formular ins Bild und den Fokus hinein, und über dem Team-Formular steht wie bei den Konten, ob es hinzufügt oder bearbeitet |
| **C** | Die zuletzt gewählten Nummern blieben offen, wenn man in ein anderes Fenster klickte | **Es gab keinen Auslöser, der sie schliesst** — ausser einem zweiten Druck auf denselben Knopf. Jetzt drei: Fenster verliert den Vordergrund, Fokus verlässt Feld/Knopf/Liste, Druck auf eine Fläche, die den Fokus gar nicht bewegt |

**Zwei Kommentare haben dabei etwas behauptet, das es nicht gab** — beide an
der Wahlwiederholung: «gerufen, wenn das Nummernfeld den Fokus bekommt» und
«räumt die Liste weg, wenn das Feld den Fokus verliert». Der erste beschrieb
den Zustand vor §22.2, der zweite genau die Mechanik, die erst dieser Abend
gebaut hat. Dieselbe Regel wie bei A: **ein Kommentar, der eine Mechanik
behauptet, ist keine Messung.**

**Gemessen wurde mit einer echten Maus**, nicht nur über UI Automation, und
das war der Punkt: ein `InvokePattern` bewegt den Fokus gar nicht. Die Falle
aus ADR-044 — Windows setzt den Fokus beim Mausklick, **bevor** `Click` feuert
— wäre über UIA nie gestellt worden, und der Verlaufsknopf wäre nie wieder
zugegangen. Deshalb steht der `RecentButton` ausdrücklich in der Ausnahmeliste.

**Die offene Frage des Plans ist beantwortet:** die Anbietervorlage des CRM
bildet **beide** Nummern ab (T325). Die Ursache lag vollständig in der
Oberfläche. Dass die meisten Kontakte dieser Quelle nur eine Nummer haben,
machte den Befund schwerer auffindbar, war aber nicht seine Ursache.

## Spät am Abend: das Vermitteln umgebaut — und die Abnahme hat es erst fertig gemacht

**Der Auftrag kam aus dem Betrieb**, in einem Satz: für die blinde Abgabe sei
alles richtig, für die begleitete solle es **genauso** gehen — im Gespräch
weiterleiten, das Ziel aussuchen, dann die Wahl zwischen *direkt abgeben* und
*zuerst anrufen*, und danach ein Knopf, der übergibt.

**Der Blick in die Oberfläche zeigte, wie nah das war:** Eingabefeld,
Vorschlagsliste mit Präsenzpunkt und beide Knöpfe standen längst da. Es fehlte
**ein** Schritt — «Erst ankündigen» war grau und schickte den Benutzer per
`InfoBar` aus der Ansicht, um das Ziel **noch einmal** zu suchen, das er
gerade ausgewählt hatte. Gebaut, getestet, gepusht: **ADR-073**.

**Und dann hat die Abnahme am Gerät zwei Dinge gefunden, die keine Zeile Code
vorher gezeigt hätte.**

**Die Auswahl folgte dem falschen Gespräch.** Nimmt das Ziel nicht ab, drückt
man «Auflegen» — und beendete damit **den Anrufer** statt der Rückfrage; im
Protokoll um 22:14:28 belegt. Der Ausweg war, erst umzuschalten und dann
aufzulegen. Die Regel dahinter stand seit jeher da und war bewusst so gebaut:
«ein zweiter eingehender Anruf soll die Ansicht nicht mitten im Gespräch
wegreissen». **Für einen eingehenden Anruf ist das richtig; für einen, den der
Benutzer selbst aufgebaut hat, ist es das Gegenteil dessen, was er will.**
Derselbe Denkfehler wie in ADR-043 — eine Regel, die nicht zwischen «passiert
mir» und «habe ich getan» unterscheidet.

**Und ein allein gehaltenes Gespräch kam nicht von selbst zurück.** Jetzt
schon (`ResumeLastRemainingCall`), vorgemerkt statt im Callback ausgeführt —
dieselbe Reentranz wie bei `_pendingDecline`. **Nur bei genau einem übrigen
Gespräch:** bleiben zwei stehen, hat der Benutzer eines selbst gehalten.

**Beides zusammen macht aus zwei Schritten einen.** T321, T322 und T323 sind
bestanden, einschliesslich der Gegenprobe, dass die blinde Abgabe nichts
gekostet hat. **Ein Test hat die Reparatur übrigens sofort gefangen:** der
bestehende Test zum eingehenden Anruf prüfte mit `Direction: Outgoing`, weil
der Testhelfer sie pauschal setzte — solange die Richtung niemanden
interessierte, fiel das nicht auf.

**T314 ist im selben Zug repariert und abgenommen.** Die Gesprächsansicht
meldet ihre Breite jetzt selbst, solange sie die ganze Fläche einnimmt; die
Schwelle bleibt in `ApplyWidth` (ADR-047). Gemessen über den UIA-Baum, mit
laufendem Gespräch: 1150 → 880 → 1150 → 880 → 1150, **beide Richtungen**,
vier Wechsel, ohne dass das Gespräch etwas gemerkt hätte.

**Die Lehre des Abends steht damit doppelt da:** an T143, wo ein vollständiges
Protokoll die falsche Frage beantwortete und erst ein Ohr den Befund fand —
und hier, wo ein sauber gebauter, getesteter und gepushter Umbau erst am
Gerät fertig wurde. **Gebaut ist nicht abgenommen.**

**Stand am Ende des Tages: 137 offen von 313.**

## Der Abend: vier Zeilen geprüft, und A7 hat nach sieben Tagen eine Spur

**Am Abend wurde zum ersten Mal an diesem Projekt gezielt mit echten
Gesprächen geprüft** — in Bündeln, nicht Zeile für Zeile, weil der Aufwand am
Gerät nicht der Anruf ist, sondern das Herstellen der Situation.

**T09 (Makeln) ist bestanden**, auf dem heutigen Build nachgemessen: drei
Wechsel hintereinander, jeder als sauberes Paar — das eine Gespräch auf
Halten, das andere aktiv, 34 bis 65 ms auseinander, **nie zwei gleichzeitig
aktiv**. **T261 bleibt offen**, obwohl nipp bei vier Anläufen nicht abgestürzt
ist: der Fall trat gar nicht ein. Das Zeitfenster ist die Spanne zwischen «das
SDK meldet Ended» und «die Oberfläche navigiert weg» — **von Hand kaum zu
treffen**, und weitere Anläufe lohnen nicht. Abgenommen wird die Zeile künftig
im Alltag.

**Denn dabei fiel die dritte stille Stelle auf, und sie ist die grösste.**
`ActiveCallViewModel.GuardedTrueAsync` trägt **alle sechs Befehle** der
Gesprächsansicht — Annehmen, Auflegen, Stumm, Halten, Makeln, Tastentöne — und
fing ihr Scheitern, ohne eine Zeile zu schreiben. Im Kommentar darüber steht
seit jeher die Regel, die dort selbst nicht eingehalten wurde: «Jede
Benutzerhandlung, die einen Anrufzustand ändert, gehört ins Protokoll — mit
Kennung, ohne Nummer.» Jetzt steht der Name des Befehls und die Anrufkennung
da; **T261 nimmt sich damit von selbst ab, sobald das Rennen im Alltag
eintritt.** Ein Wächter hat den ersten Versuch übrigens zurückgewiesen:
`"Makeln (zurueckholen)"` sah für `UserTextTests` wie ein Benutzertext aus.

### Ein Ohr hat mehr gefunden als ein Tag Protokoll

**Der wichtigste Fund des Tages kam aus einem Wort.** Auf die Frage nach dem
ersten Moment eines ausgehenden Gesprächs: **«Fremdton»** — und auf Nachfrage:
**jedes Mal**.

**Damit fällt ein Eintrag desselben Tages.** T143 war am Vormittag aus dem
Protokoll als **bestanden** eingetragen worden: «Audiostrom beginnt nach
418 ms», `RingbackWatch` schweigt, das Werkzeug urteilt «so soll es sein».
Die Zeile verlangt aber ausdrücklich, **auf den ersten Moment zu hören**, und
das hatte niemand getan. **Sie ist jetzt «nicht bestanden».** Die
Protokollhälfte stimmt weiterhin — nipp legt sich **nicht** über den
Anlagenton; der Fremdton kommt woanders her.

**Und dort läuft die Spur zusammen, die seit dem 16.09.2026 offen ist.** Im
selben Fenster verwirft `ortp` **19 Pakete** als «zu alt», der Jitterpuffer
konvergiert eine Sekunde lang nicht, wird zurückgesetzt und meldet danach
**5 651 631 ms** beziehungsweise **6 883 358 ms**. Entscheidend ist die
**Reihenfolge**, die bis dahin niemand gemessen hatte — `AUDIOQUALITAET-PLAN.md`
führte Reset und Fehler seit einer Woche als Dinge auf, die *zusammen*
dastehen:

| Anruf | Reset | erster `Could not get buffer` | Abstand | Zahl |
|---|---|---|---|---|
| 09:10 | 43,777 | 43,778 | **1 ms** | 9 |
| 10:20 | 08,475 | 09,535 | 1 060 ms | 68 |
| 21:11 | 32,293 | 32,295 | **2 ms** | 8 |
| 21:11 | 54,700 | 54,704 | **4 ms** | 17 |

**Vier von vier: erst der Reset, dann der Burst.** Der Auslöser ist damit
**nicht WASAPI, sondern der Reset davor** — die Wiedergabe hat einen Moment
nichts zu liefern, und die Zahl misst, wie lange sie leerlief. Das erklärt die
Schwankung zwischen 2 und 68, an der A7 eine Woche lang hing. **Korrelation
über vier Fälle, keine bewiesene Ursache** — und der Satz «das macht es klein»
im Plan ist gestrichen: betroffen ist der erste Eindruck **jedes** ausgehenden
Gesprächs. Der nächste Schritt steht fest und kostet keine Zeile Code: **T307**,
die Gegenprobe mit einem zweiten Softphone am selben Trunk, diesmal auf den
**Anfang** gehört.

**Die Lehre daran ist dieselbe wie dreimal zuvor an diesem Tag** — und diesmal
die teuerste: **ein Protokoll kann vollständig sein und trotzdem die falsche
Frage beantworten.** Ohne das Ohr hätte T143 als bestanden dagestanden, und
A7 wäre weiter ohne Richtung gewesen.

## Die Zwei-Gespräche-Meldung, und warum sie eine Stunde gekostet hat

Gemeldet war: das begleitete Weiterleiten habe nicht funktioniert, nipp habe
gemeldet, es gingen nur zwei Kanäle. Die Suche danach hat den Tag bestimmt und
**drei Dinge ergeben, von denen nur das letzte zählt**.

**Erstens: die Episode lag anderthalb Stunden später als erinnert.** Gesucht
wurde bei 10:00, gelaufen ist sie um 13:29 — und zwar **erfolgreich**, Schritt
für Schritt so, wie sie beschrieben war: Gespräch angenommen, auf Halten
gelegt, die interne Nebenstelle angerufen, gesprochen, die Gegenseite legt
auf, sofort blind übergeben, «die Übergabe steht». **Zwei gleichzeitige
Gespräche funktionieren nachweislich**, und T07 ist damit auf dem heutigen
Build nachgemessen.

**Zweitens: es gibt drei verschiedene Zwei-Gespräche-Texte**, und das ist der
eigentliche Fund. `DialIssue` unter dem grauen «Anrufen»-Knopf,
`DescribeTooManyCalls` nach einem abgelehnten Aufbau, und die Ablehnung der
begleiteten Übergabe. **Nur die letzten beiden waren Ausnahmen, und keine der
drei hinterliess eine Spur** — beide `catch`-Zweige setzten `LastError` und
schrieben nichts. Deshalb waren elf Minuten Gespräch im Protokoll nicht von
elf Minuten Nichtstun zu unterscheiden.

**Drittens, und das ist die Lehre: die naheliegende Reparatur war die falsche.**
Eingebaut wurde eine Protokollzeile in **beiden** `catch`-Zweigen, mit der
Zahl der offenen Gespräche. Beim Nachprüfen am laufenden Programm zeigte sich:
**die Zeile in `DialAsync` ist tot.** `CanDial` macht den Knopf bei zwei
Gesprächen vorher grau, `PlaceCallAsync` wird über die Oberfläche nie
erreicht, und die Ausnahme, die dort gefangen wird, kann gar nicht mehr
entstehen. Sie bleibt stehen, weil sie nichts kostet — **aber sie war nicht
die Lösung, als die sie eine Stunde lang galt.** Nützlich ist die Zeile im
Übergabepfad: zwei Gespräche, das zweite klingelt noch, «Erst ankündigen» ist
aktiv und findet kein verbundenes Ziel.

**Was bleibt, ist kein Fehler, sondern der Weg dorthin.** Das Vermitteln
funktioniert; unschön ist die Bedienung, und Dominic hat sie am selben Abend
benannt: für die blinde Abgabe ist alles richtig, für die begleitete soll es
**genauso** gehen — im Gespräch weiterleiten, das Ziel aussuchen, und dann die
Wahl zwischen *direkt abgeben* und *zuerst anrufen*; nach dem Ankündigen ein
Knopf, der übergibt.

**Der Blick in die Oberfläche zeigt, wie nah das ist:** Eingabefeld,
Vorschlagsliste mit Präsenzpunkt und beide Knöpfe stehen längst da. Es fehlt
**ein** Schritt — «Erst ankündigen» ruft das eben ausgewählte Ziel nicht an,
sondern fordert auf, die Ansicht zu verlassen und es von Hand noch einmal zu
suchen. Die Auswahl, die der Benutzer gerade getroffen hat, wird dabei
weggeworfen. `TransferAsync` selbst ist richtig gebaut und bleibt unberührt;
was fehlt, liegt darüber. Plan, offene Entscheidungen und Prüfzeilen
(T321–T323): **`docs/plans/VERMITTELN-PLAN.md`**. **Gebaut wird nach dem
Gerätetag** — die Gesprächsansicht steht gerade selbst in der Abnahme
(T313–T317).

**T320** bleibt angelegt und fängt den Fall, falls doch ein Zählfehler
dahintersteckt.

## Zwei eigene Fehlgriffe an diesem Tag, beide derselben Art

**«nipp protokolliert nicht» war eine Fehldiagnose.** Nach dem Neustart stand
die Logdatei still, der Prozess hielt sie nicht offen, und das sah eine
Viertelstunde lang nach einem ernsten Betriebsbefund aus. Tatsächlich schrieb
nipp die ganze Zeit in die **Nebendatei** `nipp-20260923_001.log`: Serilog
weicht aus, wenn die Hauptdatei belegt ist — belegt war sie **durch die
eigenen Leseaufrufe der Untersuchung**. Die Nebendatei lag die ganze Zeit im
Verzeichnis und war beim ersten Blick 0,2 KB gross; sie wurde abgehakt.

**Und T81 und T85 waren zu schnell als «belegt» gemeldet.** T81 verlangt den
Abbruch eines **klingelnden ausgehenden** Anrufs — alle vier Auflegen am
Headset lagen bei `Connected`. T85 verlangt Abziehen im Gespräch, das ist nie
passiert. Beide bleiben offen.

**Beides ist dieselbe Sorte Fehler wie A1-15 am 22.09.2026:** sorgfältig
gemessen, aber die falsche Sache angesehen. **Die Sorgfalt im Messen ersetzt
nicht das Lesen dessen, was man misst** — und dreimal in zwei Tagen ist keine
Häufung mehr, sondern ein Muster.

**Nebenbei gefunden, nicht verfolgt:** ein zweites Konto in der SDK-Datenbank,
das in `settings.json` nicht steht und bei jedem Start Fehler erzeugt
(`No listening point matching`, 17×, dazu 57× ein fehlgeschlagenes Abo auf das
Conference-Event-Package). Vermutlich ein Rest aus einer Provisionierungsrunde
— gemessen ist nur, dass es da ist.

**Stand der Matrix: 144 offen von 310.** Die Kopftabelle stand bis heute auf
dem Stand vor der A1-Abnahme (45 S-Zeilen, 178 offen) und ist nachgezogen.


**Stand 23.09.2026, früh.** **Die Runde A1 am Schreibtisch ist durch.** Die
sechs Befunde aus der Entscheidungsvorlage **ADR-072** sind entschieden und
fünf davon repariert — jeder mit eigenem Commit und **am laufenden Programm
nachgemessen**:

| Befund | was jetzt gilt |
|---|---|
| **A1-23** | nach einem Explorer-Neustart legt nipp sein Symbol selbst wieder an — mit Wiederholung, denn ein Abonnement allein hätte nicht gereicht |
| **A1-22** | berechnete Eigenschaften speichern nicht mehr, und `SecretStore.Set` vergleicht wie `Remove` daneben |
| **A1-24** | die Statusfarben folgen dem Kontrastmodus **und** dem Hell/Dunkel-Wechsel jetzt auch im Betrieb |
| **A1-21** | die drei toten Tastenkürzel sind gestrichen, die ToolTips ehrlich |
| **A1-17** | die 23 zu hellen Textstellen stehen auf der zweiten Fluent-Stufe, hell 6,03:1 statt 3,28:1 |
| **A1-19** (zweite Hälfte) | **bewusst offen** — die Wurzel ist repariert, die zehn Filter bleiben, bis einer wirklich etwas durchlässt |

**In der Matrix stehen damit nur noch drei Zeilen auf «nicht bestanden»**, und
zwei davon tragen den Zusatz «dann behoben». Übrig bleibt **T310** — der
Rufton, und der gehört an die Anlage, nicht an den Schreibtisch.

**Bei drei von sechs war die Ursache eine andere, als der Befund sie nannte**,
und das ist die eigentliche Ausbeute des Abends:

- **A1-22** hiess «ein Klick, 62 Schreibvorgänge». Der Klick war unschuldig —
  vor jedem Block steht ein `Register refresher [503] reason [io error]`. Es
  war die fail2ban-Schleife, und geschrieben haben drei berechnete
  Eigenschaften, die in keiner Sperrliste aus ADR-045 standen.
- **A1-24** lag nicht an den Farben. `ApplyStatusBrushes` war seit dem
  13.09.2026 richtig; gerufen wurde es nur nie, weil
  `SystemEvents.UserPreferenceChanged` **in dieser Anwendung gar nicht feuert**
  — gemessen mit einer Zeile vor jeder Prüfung, während der Kontrastmodus
  nachweislich anging. Das betraf auch den gewöhnlichen Themenwechsel im
  Betrieb, den der Klassenkommentar versprach.
- **A1-23** wäre mit dem naheliegenden Einzeiler nicht behoben gewesen: die
  Nachricht kam an, und `Create()` warf trotzdem sofort «TryCreate failed».

**Der Tag davor:** **79 Matrixzeilen abgenommen** — von 190 offenen auf **147
von 309**, am Schreibtisch von 69 auf **14**. Acht Befunde gefunden (A1-17 bis
A1-24).

**Die vierzehn verbleibenden S-Zeilen brauchen etwas, das ein Werkzeug nicht
hat:** einen Windows-Neustart, Ohren, ein neues Logo, eine Beta-Fassung, eine
halbe Stunde Bauzeit oder eine Datenlage in der Quelle. Bei jeder steht es im
`BEWEIS-PLAN.md`.

**Drei Dinge waren teurer als jede einzelne Zeile:** eine Fehlanmeldung sperrt
die Adresse (fail2ban auf der Asterisk, nipp eine Viertelstunde offline); das
WLAN zu trennen kappt die Verbindung des Werkzeugs und verbindet sich nach
einer Minute stillschweigend wieder; und ein Explorer-Neustart nimmt nipp das
Symbol im Infobereich — und damit den einzigen Weg, es zu beenden.

## Ein Befund, der keiner war (22.09.2026)

**A1-15 stand eine Stunde lang im Repo und war falsch.** Behauptet war, ein
API-Token lasse sich nicht eintragen — gemessen mit echtem Tippen, zweimal
gegengeprüft, Protokoll und Datei verglichen. **Nur hatte ich den falschen
Knopf gedrückt:** das Tokenfeld hat ein eigenes «Ablegen» direkt darunter,
«Übernehmen» weiter unten gehört zu den Verbindungsdaten. Mit «Ablegen» geht
es auf Anhieb — «Zugangsdaten abgelegt (4 Einträge)» statt 3, und am Feld
steht «API-Token ist hinterlegt».

**Sorgfalt im Messen ersetzt nicht das Lesen der Oberfläche, die man misst.**
Der Knopf stand an diesem Abend mehrfach mit Namen im Baum; ich habe ihn für
etwas anderes gehalten und nicht nachgesehen. Dasselbe wie A1-4 am 21.09.2026.

**Was als Beobachtung bleibt:** wer ein Token eintippt und «Übernehmen»
drückt, verliert die Eingabe stillschweigend — Feld geleert, keine Warnung,
Rückmeldung «Übernommen.». Zwei Knöpfe mit verschiedenem Wirkungsbereich in
einem Abschnitt sind eine Falle, und dass ich selbst hineingetreten bin, ist
das Argument dafür, dass sie eine ist.

**Dafür ist T108 jetzt beantwortet:** Quelle mit Token entfernt und neu
angelegt, die Zugangsdaten sind noch da — und die Rückfrage sagt es vorher zu.

## Drei Tastenkürzel, die nichts tun (23.09.2026)

**T222, T241, T289 und T319 bestanden**, T210 nicht. Der Karten-Designer warnt
vor dem Verwerfen und legt den Fokus auf «Weiterbearbeiten»; T319 ist die
Abnahme der eigenen Reparatur von A1-19.

**A1-21:** Strg+1 bis Strg+3 wechseln den Bereich **nicht** — weder über
`SendKeys` noch über echte Tastendrücke, weder mit dem Fokus im Feld noch auf
einem Reiterknopf. **Strg+F am selben Grid wirkt.** Ein Klick auf denselben
Reiter wechselt sofort, und der Code nimmt für beides denselben Weg. **Die Spur kam diesmal
als Erstes** und hat vier Dinge geklärt: der Handler wird bei Strg+2 nie
erreicht, bei Strg+F schon; derselbe Handler mit `Key="G"` feuert sofort; und
kein fremdes Fenster fängt die Taste ab. **Es liegt an der Taste, nicht am
Code.** Ein Reparaturversuch über `KeyDown` am Grid ist gescheitert und
zurückgenommen — auch dort kommen die Ziffern nicht an.

**Eine Spur über jede Taste hat es dann geklärt:** bei Strg+2 kommt nur
`Key=Control` an, die Ziffer nicht; ohne Strg kommt `Number2` normal durch.
**Strg+Ziffer erreicht weder den Accelerator noch `KeyDown`** — die Taste
verschwindet, bevor die Seite sie sieht.

Weiter kommt man von aussen nicht. Was bleibt, ist eine Entscheidung: andere
Tasten wählen (Buchstaben kommen an) oder die Kürzel streichen und die
ToolTips ehrlich machen. **Nichts zu tun ist die schlechteste Wahl** — heute
verspricht der ToolTip «Kontakte (Strg+1)», und das stimmt nicht.

## Für ein totes Netz legt man die Quelle tot (23.09.2026)

**T281 bestanden**, T204 zur Hälfte: mit getrenntem WLAN stehen die lokalen
Vorschläge nach 1,3 Sekunden da — das Netz liegt nicht im Tippweg. Die Zeile
«welche Quelle nicht antwortet» war dagegen nirgends zu finden.

**Zwei Fehler auf dem Weg dorthin, und beide sind lehrreich.** Das WLAN zu
trennen kappt auf dieser Maschine auch die Verbindung des Werkzeugs — Dominic
hat es bemerkt, bevor ich mich selbst abgeschnitten hatte. Und **Windows
verbindet nach rund einer Minute von selbst wieder**: die zweite Messung lief
längst mit Netz, während ich noch von einer Trennung ausging.

**Die Regel:** für «keine Verbindung zur Quelle» wird die Quelle totgelegt
(`http://127.0.0.1:9/`), nicht das Netz. Das hält, kostet niemanden seine
Verbindung und ist in Sekunden gesetzt.

## Die Suche trägt, nur die Tastatur kommt nicht hin (23.09.2026)

**T41, T59, T203, T249 und T260 bestanden.** Die Klammernull aus einer
Outlook-Signatur wird richtig entfernt, das Filtern räumt Gruppen und Kacheln
ab und bringt sie zurück, und die Treffer der Quelle stehen mit
Herkunftsabzeichen in einer einzigen Liste.

**A1-20 ist behoben** — und die Reparatur brauchte vier Anläufe, weil ich
dreimal geraten habe. Der Code sprang durchaus, nur in die falsche Liste; meine
Annahme «bei einem Namen ist nur die Trefferliste gefüllt» war falsch. Eine
Spur im Protokoll hat es gezeigt: **beide** Listen sind gefüllt, ausgeblendet
ist nur eine, und eine unsichtbare `ListView` erzeugt keine Container —
`Focus()` scheiterte still, und sein Rückgabewert hätte es gesagt.

Richtig ist die Frage «welche Liste **steht**», und die beantwortet
`ShowSearchResults`: dieselbe Eigenschaft, die über die Bedeutung der
Eingabetaste entscheidet (ADR-051). Nachgemessen in beide Richtungen.

## Die Einstellungen halten, und die Matrix stempelt richtig (23.09.2026)

**T86, T194, T196, T201 und T280 bestanden**, ohne neue Befunde. T280 ist das
Gegenstück zu T318: `settings.json` schreibgeschützt, ein Konto entfernt —
**nipp bleibt stehen**, die Meldung nennt Ursache und Abhilfe, das Protokoll
schreibt mit. Hier sitzt der Schutz an der richtigen Stelle.

**Vier Zeilen sind umgestempelt**, weil sie nie Schreibtischfälle waren: T42,
T46, T219 und T220 brauchen klassisches Outlook mit COM (neuer Code `O`,
ADR-018), T228 wählt wirklich (`P`), T132 erreicht seinen Pfad nur installiert
(`F`). Damit sind es **41 offene S-Zeilen** statt der 52, die vorher als «am
Schreibtisch offen» gezählt wurden, obwohl niemand sie hier herstellen kann.

## Eine Vorlage mit Zugangsschlüssel kam durch (22./23.09.2026)

**A1-18, und es war die Zusage, auf der der ganze Importweg steht.** Eine
Anbietervorlage mit einem Wert unter `secrets[].value` wurde **angenommen**;
der Schlüssel lag danach im Klartext im Vorlagenordner. Die Prüfung lief nur
über den Knoten `source` und suchte Feldnamen auf «token» oder «key» — `value`
in `secrets` traf keines von beidem.

**Repariert** über eine Prüfung, die nach dem **Ort** fragt statt nach dem
Namen: in einem Geheimnis-Eintrag ist alles ausser `ref`, `label` und `hint`
ein Fund. Umgekehrt ginge es nicht — `value` in die Namensliste zu nehmen
träfe jede Feldzuordnung mit einem Feld «value». Nachgemessen, zwei Tests mit
Gegenprobe. **Was hielt:** die Quelle kam auch vorher schon abgeschaltet
herein.

**A1-19 — zwei Meldungen hintereinander haben nipp beendet.** WinUI lässt
genau einen `ContentDialog` zu; der zweite wirft eine `COMException`, und der
Behandler fängt nur `IOException`. Die Wurzel ist repariert (`ShowAsync` zeigt
keine zweite Meldung und protokolliert das), Prüfzeile T319 angelegt.

**Die Prüflücke dahinter bleibt offen und ist der grössere Teil:**
`ExceptionBoundaryTests` akzeptiert jedes `catch` im Rumpf eines `async void`,
auch eines mit engem Filter. **Zehn Behandler stehen so da.** Dieselbe Sorte
Befund wie A1-13 — ein Schutz, der aussieht wie einer. Wo die Grenze zwischen
«fangen» und «Programmierfehler auffallen lassen» liegt, gehört in einen ADR.

## Eine Zeile unter der Kontrastschwelle (22.09.2026)

**T74, T94 und T282 bestanden** — Textskalierung auf 150 %, hell und dunkel,
nichts schief, alle Beschriftungen lesbar bis hin zu den Buchstabengruppen der
Wähltastatur.

**A1-17:** «© 2026 bv2 GmbH» steht im **hellen** Thema bei **3,28:1**, verlangt
sind 4,5:1. Die Farbe ist `TextFillColorTertiaryBrush` — ein Fluent-Pinsel,
keine nipp-eigene Farbe, und deshalb prüft ihn `ThemedBrushTests` nicht.
**Derselbe Pinsel färbt 23 Textstellen.** Repariert ist nichts: 23 Stellen
umzufärben ist eine Gestaltungsentscheidung und gehört in einen ADR.

## Zehn Listen ohne Namen, und die schlimmste war die Wählliste (22.09.2026)

**A1-16, gefunden in der Quellenliste, beim Reparieren deutlich grösser
geworden.** Ein Durchgang durch alle Vorlagen der App fand **zehn** ohne
`AutomationProperties.Name`. Die schlimmste sind die **Wählvorschläge**: dort
stand der `ToString()` des Records — die Nummer **zweimal**, dazu
`HasSubtitle = True`, und das bei jedem Tastendruck für fünf Zeilen neu. Wer
nipp mit einer Sprachausgabe bedient, hört beim Wählen nichts anderes mehr.

Alle zehn tragen jetzt einen `AccessibleName` am Modell, gebunden in der
Vorlage — dasselbe Muster wie `ContactRow` und `HistoryRow` seit jeher.
Nachgemessen: «AV, 152, Team», und im ganzen Baum kein Typname mehr.

**`ListenNamenTests` hält es fest.** Der Test liest jede XAML-Datei der App und
verlangt für jedes `DataTemplate` einen Namen; ein eigenes `ToString()` lässt
er bewusst nicht als Ausweg gelten. **Dass derselbe Fehler dreimal
hereinkam** — 07.09. an Katalog und Palette, jetzt an Quellenliste und
Vorschlägen —, lag daran, dass nichts ihn sehen konnte: `UserTextTests` liest
Literale, ein Komponententest sieht die Oberfläche gar nicht.

**T98 dagegen hält** — zwei Quellen nacheinander angelegt, beide abgeschaltet,
die bestehenden unangetastet, die Wartezeiten unverändert.

**Und zweimal hat das Werkzeug fast einen Befund erfunden.** Der Quellenbereich
liegt unter «Für Administratoren», nicht bei «Kontakte» — dort gesucht, findet
man ihn nie. Und `ValuePattern.SetValue` füllt das Tokenfeld sichtbar, ohne
dass das Programm es sieht; erst echtes Tippen bei Fenster im Vordergrund hat
gemessen, was A1-15 behauptet.

## A1-13 hätte nipp jederzeit beenden können (22.09.2026)

**Der Befund kam beim Lesen, der Beweis vom laufenden Programm.** In
`CallHistoryStore` trug die private `…Core`-Methode den `Guarded`-Aufruf und
rief sich selbst; der öffentliche Weg, den alle Aufrufer nehmen, hatte kein
`try`. Sechs von sieben Zugriffen waren so gebaut, seit dem 13.09.2026 —
eingeführt ausgerechnet von dem Commit, der ADR-053 umsetzt und den
Schreibzugriff auf die Anrufliste als einen der drei Absturzpfade nennt.

**T318, am selben Weg gemessen:** `history.db` schreibgeschützt, ein Klick auf
einen ungelesenen verpassten Anruf. **Vorher** war nipp weg — `0xc000027b` in
`combase.dll`, der Stapel endet in `Do_Abi_Invoke`. **Nachher** bleibt es
stehen und schreibt `[WRN] Zugriff auf die Anrufliste fehlgeschlagen
(MarkSeen)`; beim Start dasselbe für `Purge`, die Liste bleibt lesbar.

**Zwei Fehlversuche gehören zur Messung dazu.** Wer die Datei im laufenden
Betrieb schützt, misst den Verbindungspool von `Microsoft.Data.Sqlite`: eine
offene, schreibfähige Verbindung schreibt weiter, und der Fehlerfall tritt gar
nicht ein. Die Datei gehört **vor** dem Start geschützt.

**A1-14 ist ebenfalls repariert**: eine Meldung statt acht, und sie nennt jeden
Baustein mit seiner Beschriftung. Wie ein Baustein heisst, entscheidet jetzt
`CardElementNames` — **der Karten-Designer ist noch nicht darauf gezogen**,
das bleibt die zweite Stelle. Und die Prüflücke, an der der .NET-Typname
vorbeikam, ist geschlossen: `CardElementNameTests` baut für jeden Bausteintyp
eine Karte und prüft die fertige Meldung, nicht das Literal im Code.

## Die Anrufliste und die Karten tragen (22.09.2026)

**T111 bis T118**, gemessen gegen den unpackaged Debug-Build von `29452bc` —
der erste Lauf nach den zwölf Reparaturen vom Vortag. Keine davon ist dabei
negativ aufgefallen.

Das Abzeichen zählt richtig und überlebt den Neustart; die eigentliche Abnahme
von ADR-035 ist dabei die Nebenprobe mit einer `history.db` vom 07.09.2026,
**ohne** die Spalte `seen_at`: nipp ergänzt sie beim Start, alle 55 alten
Einträge sind da, die drei verpassten gelten als ungesehen. Der Detailbereich
wächst und schrumpft mit dem Inhalt, das Kreuz hebt die Auswahl auf, und bei
150 % steht in beiden Themen alles vollständig da — 34,3 % der Höhe bei einer
Grenze von 60 %. Eine Änderung im Karten-Designer erscheint im **offenen**
Bereich, ohne ihn zu schliessen, und überlebt den Neustart; eine von Hand
kaputt gemachte Karte kostet nur sich selbst, und der Befund steht mit
`cards[history-default]` in den Einstellungen.

**Zwei Befunde:**

- **A1-13 — `Guarded` schützt in `CallHistoryStore` sechs von sieben
  Zugriffen nicht.** Die `…Core`-Methode trägt den Schutz und ruft sich
  selbst; der öffentliche Weg, den alle Aufrufer nehmen, hat keinen `try`.
  Eingeführt am 13.09.2026 mit ADR-053 — und **derselbe Commit nennt den
  Schreibzugriff auf die Anrufliste als einen der drei Pfade, auf denen eine
  Ausnahme nipp beendet hat**. Was daraus im Betrieb folgt, ist nicht
  gemessen; dafür gibt es jetzt **T318**, das Gegenstück zu T280.
- **A1-14 — die Meldung in T118 sagt nicht, welcher Baustein gemeint ist.**
  Achtmal wortgleich «Ein Baustein der Art 'CardField' erscheint in einer
  Benachrichtigung nicht», davon fünf Zeilen sichtbar. `CardField` ist ein
  .NET-Typname im Benutzertext — er entsteht aus `element.GetType().Name`, und
  **genau deshalb konnte `UserTextTests` ihn nie sehen**.

**Zweimal hat die Messung eine fertige Behauptung umgeworfen.** Die
Beschriftungen im Detailbereich sehen blass aus — gemessen stehen sie bei
7,02:1 und 6,53:1, klar über den verlangten 4,5:1. Und «in den Einstellungen
steht kein Befund» war halb geschrieben, als sich zeigte, dass er dasteht: eine
Gruppe tiefer, in einem zweiten Expander, den der erste Griff nicht geöffnet
hatte. **Ein leerer UIA-Baum ist keine Abwesenheit, sondern oft ein
zugeklappter Expander.**

**Die Zählung stimmte nicht, und jetzt steht die Regel da.** Die
fortgeschriebenen «190 von 303» lassen sich aus der Matrix nicht herstellen —
je nachdem, ob man Zeilen mitzählt, deren Ergebnisspalte ausdrücklich *kein*
Ergebnis trägt («offen», «Vorbehalt», «bewusst nicht getestet»), kommt man auf
verschiedene Zahlen. `Zaehle-Matrix.ps1` in den Testaufbauten trägt die Regel
und rechnet sie aus; es sind **190 von 308**, und dass dieselbe Zahl
herauskommt, ist Zufall.

**Das Rüstzeug bleibt liegen** (`nipp-testaufbauten`): ein Werkzeug, das
verpasste Anrufe in `history.db` schreibt, eines, das nipp über das
Infobereich-Menü beendet, und zwei für alles, was keinen Namen im UIA-Baum hat
— Bildschirmfoto und Kontrastmessung nach WCAG. **Die Ausgabe der Anrufliste
maskiert**, und das ist keine Förmlichkeit: der erste Lauf hat 220 echte
Anrufe mit Namen und Nummern ausgegeben.

**Stand 17.09.2026, abends.** 1252 Komponententests und 34 Architekturtests
grün — **lokal.** Die CI ist es nicht, und das ist der erste Punkt.

## Zwei Aufbauten abgearbeitet — elf Zeilen, vier neue Befunde

Am Abend des 17.09.2026 sind die beiden Aufbauten, die seit dem Nachmittag
fertig danebenlagen, benutzt worden — der Provisionierungsserver und die lokale
REST-Attrappe —, und daran anschliessend der Karten-Designer.
**Zweiunddreissig Zeilen haben ein Ergebnis.** Offen sind damit **190 von
303**, davon 69 am Schreibtisch.

## Die Tastaturrunde findet die Wurzel von A1-7

**T190, T191, T233, T237, T239.** Der Fokus bleibt beim Tippen auf der
Wähltastatur, Escape und Alt+Links navigieren zurück, «Abbrechen» trägt in den
destruktiven Dialogen den Fokus und Enter wählt ihn, und die Nummernknöpfe
sagen die Art der Nummer statt nur die Ziffern.

**Zwei Dinge halten nicht, und sie hängen zusammen:**

- **A1-12 (neu):** nach einem **Mausklick** auf die Wähltastatur bleibt der
  Fokus auf dem Knopf, und die nächste getippte Ziffer geht verloren. Die
  Tastaturseite derselben Regel ist in Ordnung — die Korrektur vom 12.09.2026
  hält. Der Kommentar über der Stelle behauptet allerdings, mit der Maus sei
  der Rücksprung «richtig»; das ist die Absicht, nicht das Verhalten.
- **A1-7 ist grösser als gedacht.** Der STUN-Server kommt beim Verlassen des
  Feldes nicht an — **und auch beim Beenden nicht**. Damit ist die Vermutung
  widerlegt, es gehe nur um `NumberBox`-Felder: betroffen sind **alle neun**
  aus `ErstBeimVerlassen` (SIP-Port, Keep-Alive, STUN, Landesvorwahl,
  Aufnahmeordner, Aufbewahrungsdauer, beide Tastenkürzel, Provisioning-Adresse),
  und genau diese Felder sind vom automatischen Speichern ausgenommen. Läuft
  `ApplyEdits` zu früh, gibt es keinen zweiten Weg auf die Platte.

## Und das Layout im breiten Fenster hält ebenfalls

**Sechs Zeilen: T213, T214, T217, T218, T221, T254**, gemessen mit vierzig
erfundenen Nebenstellen in vier Gruppen. Der Gruppenumbruch stimmt auf die
Reihe, das Kachelfeld steht beim Bereichswechsel auf den Pixel still, zwei
Verschiebungen hintereinander sitzen und überleben den Neustart (die
Gegenprobe zu T176), und ein maximiertes Fenster kommt maximiert zurück —
`WindowPlacement` speichert dafür das Wort `maximized` statt vier Zahlen.

**Zwei Dinge sind bewusst nicht gemessen worden:** «Enter wählt» hätte einen
echten Wählversuch über die Anlage ausgelöst, und das Ziehen mit der Maus ist
seit ADR-065 ein eigener Vorgang, der sich mit synthetischen Zeigerereignissen
nicht verlässlich nachstellen lässt. Beides steht mit Grund in der Matrix.

## Der Karten-Designer trägt

**Zehn Zeilen: T100, T103, T104, T106, T107, T119, T156, T157, T158, T283.**
Das war nicht selbstverständlich — er ist der grösste Einzelteil, den niemand
je systematisch geprüft hatte, und sein Zustand liegt seit ADR-046 im Kern,
weil `Nipp.App` kein Testprojekt hat.

Der Rückgängig-Stapel stimmt auf den Schritt genau: 55 Eingaben, 50 Schritte
zurück, die fünf ältesten Stände aus dem Stapel gefallen, nichts abgestürzt.
Die Mindestbreite von 1000 logischen Pixeln greift für alle vier Kartenarten,
und die Palette liegt dort **über** dem ersten Knopf statt darunter. Alle vier
Löschwege entfernen denselben Baustein. Ein abbrechender Ausdruck sperrt das
Speichern und nennt die Stelle; dieselbe Karte von Hand in die Datei
geschrieben, und nipp nimmt die mitgelieferte und schreibt den Grund ins
Protokoll. Die Vorschau vergisst die echte Antwort beim Neustart (§21.2). Und
mit offenem Designer folgt das **Hauptfenster** einem Themenwechsel — die
Stelle, an der `ThemeService` sein Wurzelelement hätte verlieren können.

**Zwei Befunde daraus:**

- **A1-10 — Strg+Z und Strg+Y wirken genau einmal.** Jeder Tastendruck wirft
  den Fokus in das Vorschau-Textfeld, und dort greifen die Kurzbefehle nicht
  mehr: dreimal Strg+Z hintereinander nahm **einen** Schritt zurück. Die
  Knöpfe sind davon nicht betroffen.
- **A1-11 — 1,16:1 Kontrast, in beiden Themen.** Der Ausdruckstext einer
  ausgewählten Zeile behält seine Sekundärfarbe, während die Beschriftung
  daneben korrekt auf die Akzentfläche umschaltet (10,47:1 dunkel, 5,67:1
  hell). Das ist ADR-044 wörtlich an einer neuen Stelle — und die Zahl ist
  schlechter als die 1,4:1, die damals den Anlass gaben.

## Die Attrappenrunde — was trägt und was nicht

**T40, T43, T45 bestanden, T44 teilweise.** Die Entprellung und die Generationen
arbeiten genau wie beschrieben: sechs Anschläge in einer halben Sekunde ergeben
**eine** Anfrage je Quelle mit dem vollständigen Suchtext, und eine überholte
Antwort verwirft sich selbst — eigens gemessen, indem mitten in eine
Fünf-Sekunden-Antwort hinein umgetippt wurde. Eine langsame Quelle hält die
schnelle nicht auf.

**Aber der Fall, für den die ganze Vorsicht gebaut ist, hat einen Befund
(A1-8):** eine Quelle, die die Verbindung annimmt und dann schweigt, heisst in
der Oberfläche «übersprungen» — **ohne Grund und ohne Hinweis, was zu tun
ist** —, hinterlässt im Protokoll **keine einzige Zeile**, und wird vom
Schutzschalter **nicht gezählt**: sieben Anfragen in vierzig Sekunden, wo nach
fünf eine Minute Pause gelten sollte. Der Zustand «antwortet nicht» ist
gebaut und wird nicht erreicht. Zum Vergleich: dieselbe Quelle **ganz weg**
meldet sauber «ist nicht erreichbar. Netzwerk und Adresse prüfen.»

**Und ein Befund, der dem Verfahren gilt (A1-9):** ein Profil, das ein Konto
mitbringt, überschreibt die Geheimnisdatei — nach dem Rückweg stand das eigene
Konto wieder da, aber nipp meldete «Zugangsdaten abgelehnt». Repariert aus der
Sicherung von 17:54. **`settings.json` zurückzuspielen genügt nicht**, und das
steht nirgends: weder sagt nipp es, noch nennt es die Dokumentation, noch
sichert der Aufbau die Datei. Wer einen Gerätetag mit Profilen fährt, muss das
wissen.

## Die Provisionierungsrunde — sieben Zeilen, zwei neue Befunde

**T29, T30, T31, T167, T245, T257 und T258.** Fünf bestanden, zwei teilweise.

**Was jetzt am laufenden Programm bewiesen ist:** ADR-054 in beide Richtungen.
Ein von Hand eingestellter Keep-Alive-Wert überlebt ein Profil, das etwas
anderes will, und das Protokoll sagt auf Debug, dass es ihn übersprungen hat;
eine **Sperre** holt den Profilwert zurück und löscht die Markierung, und beim
nächsten Start bleibt es dabei; eine Konfiguration von vor dem 13.09.2026 — ohne
das Feld `UserOverrides` — lässt das Profil gewinnen. Das stand bisher nur in
Komponententests. Dazu: ein Profil richtet ein Konto vollständig ein (T29),
Gruppen entstehen in der Reihenfolge des Profils (T167), ein nicht erreichbarer
Server hält nipp nicht vom Start ab und sagt es in der Oberfläche (T30), und
`integrations` grautet beide Gruppen aus, die dazugehören (T245).

**Zwei neue Befunde, beide liegen gelassen** (Regel der Runde), vollständig in
`docs/plans/BEWEIS-PLAN.md`:

- **A1-6 — das Schloss an einem gesperrten Feld kommt zu spät.** Nach frischem
  Start und einmaligem Aufklappen der Gruppe fehlt es; zu- und wieder
  aufklappen, dann steht es da. Reproduziert, mit Bildbeleg. Die **Sperre**
  wirkt dabei von Anfang an — es geht nur um die Anzeige. Der Kommentar über
  `FindSettingCards` sagt das Problem richtig voraus und beschreibt eine
  Abhilfe, die nicht greift.
- **A1-7 — ein getippter Zahlenwert wirkt nicht beim Verlassen des Feldes.**
  Dreimal gemessen: das Feld zeigt den neuen Wert, der Fokus ist weiter, und
  Datei **und Modell** tragen den alten («Nichts zu speichern» im Protokoll).
  Geschrieben wird er erst bei einem späteren Anlass — beim Zuklappen der
  Gruppe oder beim Beenden. Betroffen sind die **vier** `NumberBox`-Felder,
  darunter SIP-Port und die Dauer der Anmeldung. ADR-045 verspricht das
  Gegenteil.
  **Und es ist zugleich eine Warnung für jede weitere Messung:** wer einen Wert
  über die Oberfläche setzt und gleich danach die Datei liest, misst den alten
  Stand.

**Ausserdem korrigiert:** T167 nannte `nippprov show`. Den Befehl gibt es
nicht — gemeint ist `pruefen`. Eine Zeile, die so stehen bleibt, produziert
einen Fehlschlag, der keiner ist.

**Der Rückweg wurde ganz gegangen:** `-Aktion Wiederherstellen` hat den
Ausgangszustand vollständig hergestellt, nachgesehen und nicht angenommen —
Keep-Alive 30, alle sechs Einträge in `UserOverrides`, zehn Nebenstellen, keine
graue Gruppe, keine Leiste, Werksdatei gelöscht.

## Alle zwölf Befunde aus A1 sind erledigt (21.09.2026)

**A1-2 war der letzte**, und er hat eine Regel zutage gefördert, die niemand
kannte: **Windows hält den ersten ToolTip nach `Create()` als Anzeigenamen des
Infobereich-Symbols fest** und stellt ihn jedem späteren voran. Der vorgelesene
Name ist «erster Text» + «aktueller Text» — mit «nipp» beim Anlegen und
«nipp — angemeldet» danach also «nipp nipp — angemeldet».

Vier Messungen waren nötig, und zwei Zwischenschritte gingen daneben: den
Anlege-ToolTip wegzulassen verschob die Doppelung nur, und `UpdateToolTip()`
sofort nach `Create()` liess das «nipp» ganz verschwinden. **Jetzt trägt der
Anlege-Text den Namen und der ToolTip nur den Zustand:** «nipp angemeldet».

Belegt ist die Regel durch eine Probe — stand beim Anlegen «PROBE-ANLEGEN»,
hiess das Symbol «PROBE-ANLEGEN nipp — angemeldet». Der vorangestellte Text
kommt also von Windows und nicht aus einer zweiten Stelle im Code.

**Damit ist die Schreibtisch-Runde A1 ohne offenen Befund.** Was bleibt, sind
die Matrixzeilen: 190 von 303, davon 69 am Schreibtisch.

## Zehn Befunde erledigt (21.09.2026) — A1-4 war eine Diagnose

**Einer bleibt offen: A1-2.**

**A1-4 war kein Fehler.** Die Annahme im Code hiess: «Application.Exit()
verlässt die Nachrichtenschleife; der Aufruf kehrt nicht zurück, wenn er
wirkt» — und die Zeile darunter meldete entsprechend Alarm, seit dem
13.09.2026 bei jedem einzelnen Beenden.

**Zweimal mit drei Zeitpunkten gemessen:** zwischen «Dienste freigegeben» und
dem Rücksprung liegen 42 bis 103 ms, zwischen Rücksprung und Prozessende
**163 bis 337 ms** — regulär, und weit vor den drei Sekunden des Wächters, der
deshalb nie meldet. `Application.Exit()` signalisiert das Ende und kehrt
zurück; abgebaut wird danach.

**Repariert wurde die Aussage, nicht das Verhalten.** Die Zeile bleibt als
letzte Wegmarke stehen und sagt jetzt, was sie misst. Hängt es doch einmal,
meldet das der Wächter drei Sekunden später.

**Vier Tage lang stand ein falscher Alarm in einer Datei, die eigens dafür
geschrieben wurde, dass jemand hinsieht** — und niemand sah hin. Dieselbe
Lehre wie bei Befund A8 der Welle 2.7: ein Satz, der eine Ursache behauptet,
braucht eine Messung. Hier war es ein Satz über das Framework.

**Nebenbei repariert:** in T134 stand `logs\beenden.txt` als
`logseenden.txt` — beim Eintragen am 17.09.2026 hatte ein `\b` als
Backspace-Zeichen in der Datei gelandet. Dieselbe Falle wie die drei Pfade,
die A0 am 13.09.2026 gefunden hat.

## Neun Befunde behoben (21.09.2026) — zuletzt A1-5

**Zwei bleiben offen: A1-2 und A1-4.**

**A1-5:** `RebuildTeamGroups` baute für jeden Gruppennamen eine Zeile, auch
ohne Treffer. Der Kommentar daneben begründete das richtig — eine Gruppe, die
nur existiert, solange jemand darin steht, liesse sich nicht befüllen —, **nur
gilt das beim Suchen nicht: wer sucht, will finden, nicht zuordnen.** Die
Namensliste wird jetzt gefiltert, wenn eine Suche läuft.

Der subtile Teil war die Liste daneben: `TeamGroupNames` speist das
Kontextmenü «In Gruppe verschieben» und bleibt vollständig, sonst könnte man
beim Suchen nicht mehr in eine unsichtbare Gruppe verschieben. Beides
gemessen. **T248 ist damit ganz bestanden.**

## Acht Befunde behoben (21.09.2026) — A1-9 anders als geplant

**Drei bleiben offen: A1-2, A1-4, A1-5.**

**Bei A1-9 war ein Teil des Befundes falsch, und das ist die eigentliche
Geschichte.** «Es steht nirgends» stimmte nicht: nipp schreibt beim Entfernen
eines Geheimnisses eine Zeile auf **Information**, mit Grund und Kontokennung,
und sie stand bei beiden Vorfällen im Protokoll. Gefehlt hat nicht die
Meldung, sondern dass jemand sie liest — niemand liest das Protokoll in dem
Moment, in dem er ein Profil einspielt.

**Deshalb ist die Massnahme eine andere geworden** als die, über die
entschieden wurde: eine zweite Protokollzeile hätte dasselbe Schicksal gehabt.
Sichtbar wird der Fall dort, wo der Schaden auftritt — in der Anmeldemeldung.
Sie schickte auf die Suche nach einem Tippfehler in drei Angaben, die alle
stimmten, während die vierte gar nicht da war. Jetzt bekommt
`SipErrorCatalog.DescribeRegistrationFailure` mit, ob überhaupt ein Passwort
hinterlegt ist, und sagt es. **Das trifft auch den Fall ohne Profil.**

**Und ein Vorfall gehört dazu:** beim Nachmessen von A1-6 ist derselbe Fehler
noch einmal passiert — Profil eingespielt, `settings.json` zurückgespielt, das
Telefon zwanzig Minuten nicht angemeldet. Die Warnung stand seit vier Tagen in
`CLAUDE.md`, geschrieben von dem, der sie dann übersah. Seither sichert
`Sichern-Und-Zuruecksetzen.ps1` die Geheimnisdatei mit.

## Sieben Befunde behoben (21.09.2026) — zuletzt A1-8

**Vier bleiben offen: A1-2, A1-4, A1-5, A1-9.**

**A1-8 ist der inhaltlich schwerste gewesen**, und die verworfene Hälfte der
Reparatur ist die interessantere. Geplant waren zwei Handgriffe:

Der **erste blieb** — `IntegrationHttpClient` prüft beim Abbruch jetzt, ob
**seine eigene** Zeitgrenze ausgelöst hat, und nicht nur, ob von aussen
abgebrochen wurde. Sind beide gesetzt, ist es ein Timeout: die genauere
Aussage gewinnt.

Der **zweite wurde verworfen** — der äusseren Zeitgrenze eine Reserve
aufzuschlagen, damit die innere zuerst zieht. Naheliegend, und falsch: für
einen Provider, der seine Zeitgrenze nicht selbst durchsetzt, ist die äussere
die einzige, und ein Aufschlag verlängert nur die Wartezeit. **Ein bestehender
Test hat es sofort gefangen.** Die Begründung steht jetzt als Kommentar dort.

**Gemessen mit der Attrappe im Modus `tot`:** die Meldung heisst jetzt
«antwortet nicht» statt «übersprungen», im Protokoll steht «Quelle
attrappe-tot antwortet nicht innerhalb von 3000 ms» — vorher stand dort
**nichts** —, und der Schutzschalter greift nach **fünf** Anfragen statt gar
nicht. Ab der sechsten Suche heisst es wieder «übersprungen», und das ist dort
richtig: die Quelle wird wirklich übersprungen.

**Neu abgesichert:** `Sind_beide_Zeitgrenzen_abgelaufen_gewinnt_die_eigene`.
Die beiden Randfälle daneben waren längst getestet; genau der Fall dazwischen
fehlte.

## Sechs Befunde behoben (21.09.2026)

**A1-1, A1-6, A1-7, A1-10, A1-11 und A1-12**, dazu der Nebenbefund aus A1-4.
**Fünf bleiben offen: A1-2, A1-4, A1-5, A1-8, A1-9.**

**Die letzten beiden waren zweimal derselbe Denkfehler — ein falsch gewählter
Zeitpunkt.**

**A1-6:** Das Schloss an einem gesperrten Feld fehlte beim ersten Aufklappen,
weil der Code die Frage mit `DispatcherQueue.TryEnqueue` um einen Durchlauf
schob und das nicht reichte. Jetzt hängt er sich an das `Loaded` des
Expander-Inhalts. Gemessen: frischer Start, einmal aufgeklappt, Schloss da.

**A1-10:** Nach Strg+Z baut `Refresh()` den Aufbau neu, das fokussierte
Element verschwindet, und WinUI vergab den Fokus ins Vorschau-Textfeld — wo
die `TextBox` ihr eigenes Strg+Z hat. Jetzt holt `FokusInDenAufbau()` ihn
zurück. Gemessen: dreimal Strg+Z nimmt drei Schritte zurück, dreimal Strg+Y
bringt sie wieder.

**Daraus die Regel in `CLAUDE.md`:** wer in WinUI auf einen Zustand wartet,
hängt sich an das Ereignis, das ihn meldet — nicht an den nächsten Tick. Und
wer eine Ansicht neu baut, unter der der Fokus lag, setzt ihn danach selbst.

## Vier Befunde behoben (21.09.2026)

**A1-1, A1-7, A1-11 und A1-12**, dazu der Nebenbefund aus A1-4. **Sechs
bleiben offen.**

**A1-1** — die beiden Schieberegler der Audio-Gruppe sind über
`AutomationProperties.LabeledBy` mit ihrer Beschriftung verbunden; auf der
Seite steht kein bedienbares Element mehr ohne Namen.

**A1-11 brauchte drei Anläufe, und der Umweg ist die Lehre.** Erst
`TextOnAccentFillColorSecondaryBrush` (3,38:1, zu wenig), dann Primary
(10,47:1 dunkel — aber im Hellen **3,70:1 mit schwarzer Schrift auf
Dunkelblau**). Der Grund: `Resource(...)` löst **einmal** auf und liefert einen
festen Pinsel, der dem Themenwechsel nicht folgt. Die Lösung ist, gar keinen zu
setzen: dann erbt der Text vom Knopf, und der Stil führt die Farbe nach.
**Gemessen: 10,47:1 dunkel, 5,67:1 hell**, vorher beide 1,16:1.

**Der Nebenbefund aus A1-4** ist erledigt: `AppLog.ExitForced` meldete «acht
Sekunden», der Wächter wartet drei. Der Hauptbefund bleibt offen.

## Die ersten zwei Befunde sind behoben (21.09.2026)

**A1-7 und A1-12**, beide am laufenden Programm nachgemessen mit derselben
Messung, die sie gefunden hat. **Neun Befunde bleiben offen.**

**A1-7 war eine Zeile, und die Ursachenkette ist die eigentliche Ausbeute.**
`OnPropertyChanged` nimmt die neun Felder aus `ErstBeimVerlassen` vom
automatischen Speichern aus — für sie ist `ApplyEdits()` aus der Oberfläche der
**einzige** Weg auf die Platte. Und der hing an `FocusManager.LosingFocus`,
also an dem Moment, in dem der Fokus noch wechselt: `TextBox` und `NumberBox`
übertragen ihren Inhalt erst mit `LostFocus`. `ApplyEdits` las den alten Stand
und schrieb ihn zurück; feuerte die Bindung danach, sprang `OnPropertyChanged`
wegen `ErstBeimVerlassen` sofort wieder heraus. **Kein zweiter Weg, kein
Hinweis.** Jetzt hängt es an `FocusManager.LostFocus` — das Ereignis gibt es,
der Compiler hat es bestätigt —, und der Wert steht nach einer Sekunde in der
Datei, samt Benutzermarkierung.

**A1-12 dreht die Frage um.** Statt «wo liegt der Fokus» fragt die Wähltastatur
jetzt «womit wurde gedrückt»: das Keypad meldet einen `KeypadPress` mit `Key`
und `VonTastatur`, und die Herkunft kommt aus `Button.FocusState`. Die alte
Fokusabfrage konnte den Mausklick nicht erkennen, weil Windows den Fokus auf
den Knopf setzt, bevor `Click` feuert. Gemessen nach der Reparatur: Klick auf
die «5», dann «7» getippt — im Feld steht «57». Die Tastaturseite ist
unverändert.

**T190 und T233 sind neu gemessen und jetzt beide bestanden** (vorher
«teilweise»). Beide ADRs haben einen Nachtrag bekommen: ADR-045 sagt jetzt,
dass «wirkt beim Verlassen des Feldes» vier Tage lang nicht zutraf, ADR-044,
dass die Fokusbedingung die falsche Frage stellte.

**Und die CI ist auch mit Code grün** — `eca6987` war der erste Commit mit
Quelltextänderungen seit der SDK-Umstellung, und er ist durchgelaufen. Damit
ist belegt, dass der neue Bezugsweg nicht nur für Dokumentation trägt.

## Zwei Entscheidungen vom 17.09.2026, abends

**Dominic hat beide offenen Fragen beantwortet.**

**Das geprüfte SDK-ZIP liegt jetzt unter eigener Kontrolle** (ADR-069). Es
liegt unverändert als Release-Asset in `bv2-GmbH/nipp-build-deps` — einem
öffentlichen Repo ohne Code —, und `ci.yml`, `release.yml` und
`docs/sdk-setup.md` zeigen dorthin. Die Prüfsumme bleibt dieselbe, es ist
dieselbe Datei. **Ein eigenes Repo und nicht ein Release im Hauptrepo**, weil
Velopack dort nach dem neuesten Release sucht und ein SDK-Release den
Auslieferungspfad der installierten Arbeitsplätze hätte treffen können.
**Und die CI ist grün** — Lauf `35265182712`, am 17.09.2026 um 19:32, der
**erste grüne Lauf des öffentlichen Repos überhaupt**. `PublicRepositoryTests`
ist dort zum ersten Mal gelaufen und hat bestanden: kein Systemname, kein
interner Hostname, keine Antwort, die sich als echt mitgeschnitten ausgibt.
Die Kontrolle vor der Öffentlichkeit greift damit nicht mehr nur lokal.

**«Präsenz setzen» ist aus §10 gestrichen.** ADR-055 hatte die Sache am
13.09.2026 entschieden — «Nicht stören» ist ein stummer Klingelton auf Zeit,
kein Präsenzzustand —, liess aber §10 im alten Wortlaut stehen. Genau deshalb
hat die Runde A1 vier Tage später das Menü durchgegangen, die Präsenz nicht
gefunden und sie als Befund A1-3 eingetragen. Jetzt steht in §10, was das Menü
wirklich trägt; **C8 und A1-3 sind geschlossen**, ohne eine Zeile Code. Die
Lehre steht im Nachtrag zu ADR-055: wer eine Fähigkeit streicht, streicht sie
in der Spezifikation, nicht nur im ADR.

## Die CI im öffentlichen Repo hatte nie grün gebaut — bis zum 17.09.2026 abends

**Alle 17 Läufe seit dem ersten Commit am 14.09.2026 sind rot**, und jeder
scheitert an derselben Stelle: der Prüfsumme des Linphone-SDK.

**Gemessen am 17.09.2026:** Unter der URL aus `docs/sdk-setup.md` liegt eine
**andere Datei** als die, mit der hier gebaut wird — dieselbe Adresse,
dieselbe Versionsnummer **5.5.18**, aber `Last-Modified: 07.09.2026 20:19
GMT` und **313 666 099 Bytes** gegen die 313 467 757 der Fassung vom
04.09.2026. **198 342 Bytes Unterschied**, `Content-Type: application/zip` —
also **keine Fehlerseite, sondern ein stilles Neuablegen desselben Release.**
Das lokale ZIP trägt weiterhin genau den Wert, der in `ci.yml`, `release.yml`
und `docs/sdk-setup.md` steht.

**Was daran zählt, ist nicht der rote Haken.** Erstens: `PublicRepositoryTests`
ist laut `CLAUDE.md` «ab jetzt kein Formalismus mehr, sondern die letzte
Kontrolle vor der Öffentlichkeit» — und sie **läuft in der CI nie**, weil der
Build vorher abbricht. Seit dem Repo-Wechsel hat sie nur noch lokal gegriffen.
Zweitens: `release.yml` trägt dieselbe Prüfsumme, **ein Release über GitHub
Actions würde genauso scheitern.**

**Die Prüfsumme einfach auf den neuen Wert zu setzen, wäre die falsche
Antwort** — sie ist die Kontrolle, die verhindert, dass ein unbesehen
verändertes SDK in den Build kommt, und dieselbe Überlegung wie in ADR-040
(«Was in einer fremden Datei steht, hat niemand geprüft»). Zwei Wege stehen
zur Wahl, und die Entscheidung ist offen: **(a)** das neue ZIP holen, den
Unterschied zur Fassung vom 04.09. ansehen und ihn bewusst übernehmen — dann
bauen CI und Arbeitsplatz wieder dasselbe; **(b)** das geprüfte ZIP unter
eigene Kontrolle bringen (eigenes Release-Asset), womit ADR-005 zu Ende
gedacht wäre: dort steht schon, dass der Feed des Herstellers unzuverlässig
ist.

## Die Schreibtisch-Runde A1 hat angefangen

Der Teil des Gerätetags, der weder Anlage noch Headset noch einen zweiten
Rechner braucht.

**Zuerst hat die Runde einen Befund über sich selbst hervorgebracht.**
**Vierzehn Zeilen — T304 bis T317 — waren in zwei Plänen ausformuliert und nie
in `docs/test-matrix.md` übertragen** (`AUDIOQUALITAET-PLAN.md` und
`SHELL-IM-GESPRAECH-PLAN.md`). **T312 galt derweil als bestanden** — im Plan,
nicht in der Matrix. Wer die Matrix abgearbeitet hätte, hätte das Gespräch im
breiten Fenster nie geprüft. Sie stehen jetzt drin; die Zählung geht damit von
252 von 282 auf **222 offen von 303**. Eine Zeile, die nur im Plan steht, ist
keine Zeile.

**Zehn Zeilen haben ein Ergebnis**, sieben davon heute gemessen: T134, T209,
T215, T243, T247, T248, T250. **Fünf Befunde**, alle eingetragen und liegen
gelassen, wie die Regel der Runde es verlangt — vollständig in
`docs/plans/BEWEIS-PLAN.md` unter «Befunde aus A1».

**Der unangenehme ist A1-4.** In `%LOCALAPPDATA%\nipp\logs\beenden.txt` steht
bei **jedem** Beenden «Exit() ist zurückgekehrt, ohne den Prozess zu beenden»
— fünfmal, vom 14. bis zum 17.09.2026. Der Kommentar über der Zeile sagt:
*«Hierher kommt niemand, und genau das ist die Aussage.»* `Application.Exit()`
kehrt nicht zurück, wenn es wirkt. **Der Fehler vom 07. bis 12.09.2026, der
als behoben gilt, erfüllt weiter seine eigene Anzeigebedingung** — und
niemand hat die Datei je angesehen, obwohl sie genau dafür geschrieben wurde.
Was den Prozess dann beendet, ist **nicht gemessen**: der Drei-Sekunden-
Wächter käme in Frage, aber seine Meldung fehlt in derselben Datei, und einmal
war der Prozess schon nach 1,5 Sekunden weg.

Die übrigen vier: die beiden Schieberegler der Audio-Gruppe haben **keinen
vorlesbaren Namen** (die einzigen zwei bedienbaren Elemente ohne, über alle
Reiter und alle sieben Gruppen geprüft); das Infobereich-Symbol wird als
«nipp nipp — angemeldet» **doppelt angesagt**; **«Präsenz setzen» fehlt** im
Infobereich-Menü, womit Befund C8 des Reviews am laufenden Programm bestätigt
ist; und **leere Gruppen verschwinden beim Filtern nicht** — bei einem Treffer
in einer von vier Gruppen stehen die anderen drei als «(0)» da, je 48 Pixel
hoch, obwohl T248 das Gegenteil verlangt.

**Und das lange Gespräch aus dem Audioplan stand längst im Protokoll.** Am
17.09.2026 liegen elf Gespräche im Tagesprotokoll, darunter eines über **30
Minuten**, alle ohne Rauschfilter — der Alltagsbeleg, an dem A6 zweimal
gescheitert war (13 und 23 Sekunden). **Kein Filter überzieht den 10-ms-Tick**
(teuerster `MSRtpSend`, max 9,37 ms gegen 77,24 mit Filter). **Aber fünf
Ticker-Verspätungen stehen trotzdem drin**, 53 bis 79 ms über die halbe
Stunde: der Rauschfilter war die **häufige** Ursache, nicht die einzige. Eine
Verspätung von 79 ms in einer Kette, deren teuerster Schritt 9,37 ms braucht,
kommt nicht aus der Rechenarbeit — **derselbe Verdacht wie bei T38**, und
dieselbe Zeile auf echter x64-Hardware beantwortet beide. A7 steht damit bei
13 / 2 / 14 / **15**, immer im Early Media, danach 30 Minuten sauber.

**Was die Runde sich selbst beigebracht hat:** wer `settings.json` bei
laufendem nipp ändert, verliert die Änderung — beim Beenden schreibt nipp
seinen Stand vollständig zurück. Vierzig von Hand eingetragene Nebenstellen
waren nach dem Neustart wieder zehn.

**Was am Gerät aussteht:** rund 95 der S-Zeilen. Zwei Aufbauten liegen fertig
bereit und sind noch ungenutzt — eine lokale REST-Attrappe (T43, T44, T45) und
ein Provisionierungs-Server samt Profilen (T29, T30, T31, T167, T245, T257,
T258). Dabei sind schon zwei Befunde abgefallen, ohne dass eine Zeile lief:
**`nippprov show` aus T167 gibt es nicht** (das Werkzeug kennt `neu`,
`pruefen`, `schema`), und das Keep-Alive-Feld trägt kein Schloss, weil ihm der
`SettingPath` fehlt.

---


**Stand 16.09.2026, nachts.** Build ohne Warnungen, **1252 Komponententests**
und **34 Architekturtests** grün. Zweig `main`, gepusht. **Release 0.9.12
veröffentlicht** (Kanal `win-stable`, Delta von 0.9.11, unsigniert wie
bisher).

**Der Tag hatte drei Stränge, und zwei davon fingen mit einer Meldung aus dem
Alltag an.**

**1 — «Teilweise starkes Rauschen» (`docs/plans/AUDIOQUALITAET-PLAN.md`).**
Gefunden wurde die Ursache nicht am Gerät, sondern in den Zeilen
`FILTER USAGE STATISTICS`, die auf Debug ohnehin im Protokoll stehen und in
die noch nie jemand gesehen hat.

- **`MSNoiseSuppressor` überzieht sporadisch den Tick**: max **77,24 ms** bei
  einem Ticker, der alle **10 ms** läuft. Die Folge steht im selben
  Protokoll — `Ticker: We are late of 136 miliseconds`, dann
  `Could not get buffer`, dann ein Jitterpuffer, der von 40 auf 154 ms
  springt. Jeder Sprung folgt drei bis sechs Sekunden auf eine Verspätung.
- **Die Gegenprobe (T304) hat es belegt:** ohne den Filter keine
  Ticker-Verspätung, Spitzenlast 11,99 statt 77,24 ms, Jitterpuffer stabil —
  und das Geräusch weg.
- **Der Filter steht nur in der Senderichtung.** Der Schalter in den
  Einstellungen konnte gegen ein Rauschen im eigenen Hörer nie etwas
  ausrichten; seit heute sagt die Beschreibung das auch.
- **Der Standard bleibt trotzdem «ein».** In vier von sechs Gesprächen blieb
  das Maximum unter 6,2 ms, in einem davon über acht Minuten — der Filter ist
  normalerweise unauffällig, und was hier passiert, sieht nach der Emulation
  aus. Ihn überall abzuschalten verschlechterte jeden Arbeitsplatz wegen
  eines Problems, das es dort womöglich gar nicht gibt. **T38 hat damit
  endlich eine konkrete Zeile**: auf echter x64-Hardware den `max`-Wert
  ablesen, unter 6 ms heisst «es war die Emulation».

**2 — Eine ergänzte Mobilnummer erschien erst nach einem Neustart.**
`SameContacts` verglich nur Kennung und Gruppe, und die Kennung einer
Nebenstelle ist `team:{zähler}:{kurzwahl}` — eine Mobilnummer ändert sie
nicht. Dieselbe Lücke verschluckte einen geänderten **Namen** und eine
korrigierte **SIP-Adresse** (dort blieb zusätzlich die Lampe aus). Es war der
dritte Anlauf an der Stelle, deshalb vergleicht sie jetzt den **ganzen**
Datensatz statt eines weiteren Feldes. Sieben Tests, davon vier Gegenproben.

**3 — Das Gespräch im breiten Layout** (`docs/plans/SHELL-IM-GESPRAECH-PLAN.md`).
Bisher ersetzte ein Gespräch die ganze Seite; jetzt steht es breit in der
linken Spalte, und rechts bleiben die Nebenstellen mit ihren Lampen sichtbar
und anklickbar. **T312 ist am Gerät bestanden** (23:28, 13,6 Sekunden
verbunden, keine Ausnahme). **Zwei Dinge brauchten keinen Code:** der zweite
Anruf per Kachel steht schon im `SipService`, und die DTMF-Regel fällt
vermutlich aus dem Ereignisbaum — *vermutlich*, denn gemessen ist sie nicht.

**Was am Gerät aussteht:** T313 bis T317 (Kachelklick im Gespräch,
Layoutwechsel **während** eines Gesprächs, DTMF, Anruf vor dem ersten Messen,
zwei Gespräche breit) — und aus dem Audioplan **ein langes Gespräch** ohne
Rauschunterdrückung: zweimal versucht, zweimal waren es 13 und 23 Sekunden.

**Ein Befund, der sich dreimal bestätigt hat und offen bleibt (A7):** zwischen
`Ringing` und `Connected` wirft WASAPI jedes Mal einen Schwung
`Could not get buffer` — 13, 2 und 14 Mal, **unabhängig vom Rauschfilter**.
Immer im Rufton, nie im Gespräch.

**Und eine Zeile in `CLAUDE.md` hat eine halbe Stunde gekostet:** unter
«Befehle» stand `build.ps1 build Nipp.sln -c Debug` als *der* Bauen-Befehl.
Das prüfen Compiler und Tests, erzeugt aber **keine startbare App** — nipp
stirbt dann sofort mit `REGDB_E_CLASSNOTREG`, ohne eine einzige Zeile im
eigenen Protokoll. Gesucht wurde der Fehler im frisch umgebauten XAML;
gefunden hat ihn die Gegenprobe mit der Release-Exe vom 14.09. Die Zeile
nennt jetzt beides.

---


**Stand 14.09.2026, nachmittags.** Build ohne Warnungen, **1237
Komponententests** und **34 Architekturtests** grün.

**Zuletzt behoben: nipp stürzte im Gespräch ab** (**ADR-067**). Gemeldet als
«während dem Call abgeschmiert», sieben Mal reproduziert — und der Auslöser war
am Ende das **blosse Überfahren des Auflegen-Knopfes** mit der Maus.

- **Der Fehler hinterliess nichts:** keine verwaltete Ausnahme, kein
  `crash.txt`, keine Protokollzeile. Im Ereignisprotokoll stand `0xc000027b` in
  `combase.dll` — eine WinRT-«stowed exception», genau die Sorte, für die
  ADR-053 die drei Wälle aufgestellt hat. Sie greifen nicht, weil nie eine
  verwaltete Ausnahme entsteht.
- **Die Ursache war das Lightweight-Styling am Knopf**: sechs überschriebene
  Zustands-Schlüssel in `Button.Resources`, eingeführt am 13.09.2026 mit
  Befund D14, damit das Rot unter der Maus nicht verschwindet. Aufgelöst
  werden sie genau beim Überfahren. **Alle drei Formen stürzten ab** — flach,
  als Verweis und in `ThemeDictionaries`.
- **Ausgeschlossen wurde der Reihe nach:** die Ziehvorschau vom selben Tag
  (derselbe Absturz auf dem Stand davor), eine verwaltete Ausnahme
  (`FirstChanceException` über alle Threads: kein Eintrag), die
  Qualitätsanzeige im Sekundentakt (Sonde je Teilschritt: Runde vollständig
  durchgelaufen), die Pinselform und der ToolTip.
- **Die rote Rückmeldung ist erhalten**, nur anders gebaut: der Knopf ist
  durchsichtig, die Farbe trägt ein Rahmen darin, die Abstufung macht dessen
  Deckkraft.
- **Zwei Lehren, die teurer waren als der Fix:** «funktioniert nicht» und
  «funktioniert meistens» sehen am Fenster gleich aus — die erste Quote in
  diesem Befund («jeder dritte Zug») stammte aus zwei Stichproben von sieben
  und sechs und war zu hoch gegriffen. Und: *das einzige Ende mitten im
  Gespräch in zwei Tagen* war wertlos als Aussage, weil es **auch das einzige
  Gespräch** dieser beiden Tage war.

**Ebenfalls am 14.09.2026: nipp beendete fremde Teams-Meetings — behoben
(ADR-068).** Nicht der Ring war es, sondern der **Abschlussbericht beim
Ablehnen**; die erste Diagnose hier behauptete den Ring und war falsch.

- **Der gebaute Schutz versagte dreifach:** er prüfte die Fremdbelegung nur
  beim Klingeln, `HookWatch.Fremdbelegung` erkennt ein Meeting gar nicht (das
  Jabra meldet darin durchgehend «aufgelegt»), und `calls.Count > 0` machte
  die Prüfung beim Klingeln ohnehin immer falsch.
- **Vier Messungen vor dem ersten Codezeichen.** Die teuerste Antwort: ohne
  Abschlussbericht **klingelt das Gerät weiter**, auch wenn der Anrufer
  auflegt — der einfache Weg war damit tot. Die Audio-Sitzung dagegen zeigt
  ein Meeting eindeutig, in Wiedergabe **und** Aufnahme, und kostet 3,2 bis
  10,8 ms.
- **Gebaut:** `AudioSessionWatch` über Core Audio (im Zweifel «frei», damit
  ein Fehler an der Audio-Schnittstelle kein Headset ohne Lampen bedeutet),
  das Gate prüft jetzt **jeden** Bericht, und das eigene Gespräch schlägt die
  Fremdbelegung — wer annimmt, hat entschieden. Verschwiegene Berichte werden
  auch nicht zurückgenommen; daran hängt `jeGemeldet`.
- **Am Gerät geprüft:** T298, T299, T301. **Offen:** T300 — gefragt werden die
  Standardgeräte, nicht das Headset. Solange beides dasselbe ist, stimmt es;
  das ist eine Annahme und keine Messung. Und der Notausgang (eine Einstellung
  «Signale ans Headset senden») ist noch nicht gebaut.

---

**Stand 14.09.2026.** Build ohne Warnungen, **1237 Komponententests** und
**34 Architekturtests** grün. Zweig `review-umsetzung`.

**Zuletzt gebaut: die Ziehvorschau** (`docs/plans/ZIEHVORSCHAU-PLAN.md`,
**ADR-066**). Gewünscht war, beim Ziehen zu sehen, wo die Zeile landet — die
anderen sollen ausweichen. Gemeldet war ausserdem, ein Gruppenwechsel sei nicht
möglich.

- **Der Gruppenwechsel war nicht kaputt.** 16 Züge, 15 mit Ergebnis, 14
  Schreibvorgänge — ADR-065 trägt. Aber einer ging **stumm** verloren, und ein
  Fehlschlag, der schweigt, macht aus «geht meistens» in der Wahrnehmung «geht
  nicht». **Die erste Quote, die hier stand, war zu hoch gegriffen** («jeder
  dritte Zug») — sie stammte aus zwei Stichproben von sieben und sechs Zügen,
  in denen gewollte Abbrüche mitzählten.
- **Die Sonde nannte den Grund:** *letztes Ziel Zeile, vor 703 ms*. Beim
  Loslassen stand kein Ablegeziel unter dem Zeiger — zwischen den Zeilen lag
  totes Gebiet. **Das Ablegeziel ist seit ADR-066 die Liste**, die die Stelle
  aus der Zeigerposition rechnet. Damit erledigt sich auch der zweite Befund:
  vier von fünf Drops kamen auf der *gezogenen* Zeile an, weil sie nach dem
  ersten Vorschauschritt unter dem Zeiger liegt.
- **Die Vorschau ist der Auftrag**, kein Bild davon: beim Loslassen wird nicht
  mehr gerechnet, sondern geschrieben, was dasteht. Der Zustand liegt im Kern
  (`TeamDragPreview`, 14 Tests) — der teuerste Fall ist der Abbruch, und der
  muss die Ordnung **exakt** zurückstellen.
- **Gegen das Zittern braucht ein Vorschauschritt eine Zeigerbewegung.** An der
  Gruppengrenze sprang die Vorschau hin und her, in vier von sieben Zügen, 25
  bis 50 ms zwischen Hin und Zurück — nicht wegen des Zeigers, der steht still,
  sondern weil das Layout unter ihm wandert. Die Schwelle (6 Pixel) ist
  **gewählt und nicht gemessen**: T293.
- **Eine Regel, die es nur im Kommentar gab, gibt es jetzt:** im Sortiermodus
  bleibt der Detailbereich zu. Der Kommentar an `IsTeamReorderMode` führte sie
  seit ADR-042 als eine von dreien auf; geschlossen wurde er aber nur beim
  Einschalten, ein Klick öffnete ihn wieder. **Zum vierten Mal ein Satz, den
  niemand geprüft hatte.**
- **Am Gerät geprüft (14.09.2026):** T292 bis T297 bestanden — schmal und
  breit, Gruppenkopf, Abbruch mit Escape, dunkles Erscheinungsbild, und der
  Auflegen-Knopf mehrfach überfahren. **Die Schwelle von 6 Pixeln gegen das
  Zittern ist damit bewährt, nicht gemessen** (T293).

---

**Stand 13.09.2026.** Build ohne Warnungen, **1213 Komponententests** und
**34 Architekturtests** grün. Zweig `review-umsetzung`, **gepusht und von der
CI auf echter x64-Hardware bestätigt**, aber **nicht nach `main` gemergt** —
`main` steht auf dem 06.09.2026. Was den Merge noch trennt, ist kein Code,
sondern der Gerätetag: **252 der 282 Zeilen der Testmatrix haben kein
Ergebnis.**

**Zuletzt gebaut: der Plan für den Rest, und sein erster Schritt**
(`docs/plans/BEWEIS-PLAN.md`). Der Plan deckt die beiden Posten ab, die den
Merge trennen: **W2.8** (der Tag am Gerät) und **W2.1** (Tests für die
SDK-Schicht). **A0 daraus ist umgesetzt.**

- **Die Testmatrix trägt jetzt eine Spalte `Rüstzeug`** — S (Schreibtisch), P
  (Anlage), H (Headset), F (frischer Rechner), W (Windows 10), X (echte
  x64-Hardware). Der Aufwand dieser Matrix war nie die Zahl der Zeilen, sondern
  das Umrüsten; wer sie von oben nach unten abarbeitet, steckt dreimal dasselbe
  Headset um. **288 Zeilen gestempelt.**
- **Und es zählte mehr, als es zählte.** **139 der 252 offenen Zeilen brauchen
  gar kein Gerät** — geschätzt waren 110. Mehr als die Hälfte des Rückstands
  ist am Schreibtisch abzuarbeiten, **bevor** jemand ein Gerät anfasst.
- **Drei Zeilen waren überholt, und niemand hatte sie gestrichen:** T17, T205
  und T232 — alle drei von ADR-062 und ADR-048 erledigt. Bei **T205** stand die
  Streichung seit dem 12.09.2026 im Fliesstext über der Tabelle („T205 und
  T206: beide sind überholt"); T206 war gestrichen, T205 nicht. **Vier weitere
  Zeilen verlangten die Mailbox**, die es seit ADR-062 nicht mehr gibt (T154,
  T193, T210, T213) — wer sie am Gerät geprüft hätte, hätte vier Fehlschläge
  gemeldet, die keine sind.
- **Zwei Zeilen waren als Tabelle kaputt** (T197 und die Testumgebung ganz oben:
  aus einem Pfad war ein echter Zeilenumbruch geworden; T79 hatte eine Spalte zu
  viel) — seit jeher, und niemandem aufgefallen.

**Für Teil B (W2.1) weicht der Plan von der Massnahme ab und braucht dafür
ADR-066:** keine `ISdkCore`-Fassade über achtzig Member, weil die Wrapper-Typen
weder virtuelle Member noch Schnittstellen haben und die Fassade selbst
ungeprüft bliebe. Stattdessen der Weg, den `RingbackWatch`, `HeadsetPolicy` und
sieben weitere schon gegangen sind: die Entscheidung heraustrennen, das
Ausführen am Gerät prüfen.

**Davor gebaut: drei Meldungen aus dem Alltag** (`docs/plans/ALLTAG-PLAN-2.md`,
**ADR-061** bis **ADR-063**). **T287 bis T289.**

- **Die Vorschau im Karten-Designer zeigte nach einem echten Abruf weiter die
  erfundenen Beispieldaten** (ADR-061). Die Ursache lag **nicht** im Zeichnen:
  der Designer bekam die *Anzeigefassung* der Antwort — bei 8192 Zeichen
  abgeschnitten —, der Leser warf, und der Fänger kehrte **still** zurück.
  Weil der Zähler vor der Prüfung stand, meldete die Statuszeile trotzdem
  Erfolg. **Derselbe Fehler stand ein zweites Mal auf der Einstellungsseite**,
  und der Name `RawResponse` war die halbe Ursache.
- **Der Mailbox-Reiter ist weg, und zwar ganz** (ADR-062). Drei Reiter statt
  vier. Entfernt ist die ganze Kette bis in die SDK-Schicht und die
  Provisionierung — der Reiter war der **einzige** Weg zu «Mailbox anrufen»
  und die **einzige** Anzeige für wartende Nachrichten. **Eine Abweichung von
  der Spezifikation**, an acht Stellen dort vermerkt.
- **Eine Gliederungsebene weniger bei den Nebenstellen** (ADR-063). Der
  äussere Aufklapper «Nebenstellen (10)» ist weg; «Team» und «Dienste» stehen
  direkt da. Die Gruppen konnten das Klappen und Merken schon — zu tun war,
  eine Ebene zu entfernen. **Die Falle dabei:** bei genau einer Gruppe wurde
  gar kein Kopf gezeichnet.

**Davor gebaut: Welle 2 der Standortbestimmung** — der Weg auf den
Arbeitsplatz, zwei Absturzpfade und die Tokens. **ADR-055 bis ADR-059.**

- **Ein Arbeitsplatz war vier Handgriffe weit weg, und einer stand nur in der
  Dokumentation** (W2.3). `build\Install-Nipp.ps1` legt den
  Auslieferungszustand ab und startet das Setup; ohne die Factory-Datei nimmt
  ein Arbeitsplatz kein Kundenprofil entgegen, weil die Provisioning-Adresse
  darin steht. **Wer das nicht wusste, suchte den Fehler beim Server.** Das
  Skript prüft die Datei **vor** dem Kopieren und läuft mit `-Silent` als
  Startskript.
- **nipp läuft jetzt einmal, auch ohne Paketidentität** (W2.4). §10 verlangt
  das, und `AppInstance` liefert es nur *mit* — ausgeliefert wird unpackaged,
  der Normalfall im Feld war also der Fall ohne Schutz. Zwei Instanzen
  verdrängen einander an der Anlage, schreiben `settings.json` gegeneinander
  und melden dasselbe Kürzel zweimal an. **Am laufenden Programm bestätigt:**
  ein zweiter Start mit `tel:999` reichte die Nummer weiter.
- **«Nicht stören» ist ein stummer Klingelton auf Zeit** (W2.5, ADR-055) —
  kein SIP-Zustand, keine Mitteilung an die Anlage, und **er überlebt keinen
  Neustart**: ein Schalter, den man einschaltet und vergisst, nimmt Anrufe
  entgegen, die niemand hört.
- **Ein Schreibfehler ist eine Meldung, kein Absturz** (W2.2, ADR-057). Seit
  ADR-045 schreibt jede Feldänderung sofort, und «Konto entfernen» lief aus
  einem `async void` — ein Virenscanner, der die Datei kurz hielt, nahm den
  Prozess mit. Dazu meldete der `ContactStore` aus dem Hintergrund an gebundene
  Oberflächen, **derselbe Absturz wie beim `UpdateService` am 08.09.2026.**
- **Die Tokens beschreiben, was gezeichnet wird** (W2.6, ADR-058). Die Skala
  sagte 3/6/10/14, gezeichnet wurde ein zweites Raster aus Literalen —
  einundfünfzig mal die 8 gegen **zwei** Verwendungen von `NippGapLarge`. Zwei
  Eckradien waren von Fluent abgeschrieben, achtunddreissig Symbolgrössen
  standen als Zahl da, und der Auflegen-Knopf hatte alle drei Zustände auf
  demselben Pinsel. **Am gebauten Fenster nachgeprüft, nicht angenommen.**
- **Die Dokumentation ist umgezogen** (W2.7). Dreizehn Pläne und Reviews
  liegen unter `docs/plans/`, `CLAUDE.md` ist von **1554 auf unter 400 Zeilen**
  zusammengezogen, und was Erfahrung ist statt Regel, steht in dieser Datei und
  in `docs/lehren.md`.

**Davor gebaut: Welle 1 der Standortbestimmung** — sieben Massnahmen,
alle mit CI auf echter x64-Hardware bestätigt. **T263 bis T273.**

- **Der Fokusklau kehrte im Rückfallpfad zurück.** Kommt keine
  Benachrichtigung durch, holte das Fenster sich den Vordergrund, während der
  Fokus auf «Annehmen» lag — **ADR-049 war damit auf genau den Arbeitsplätzen
  neu gebaut, auf denen der Rückfall überhaupt greift.** Es erscheint jetzt
  ohne Vordergrundwechsel; der Fokus in einem nicht aktiven Fenster bekommt
  keine Tastendrücke, und beide Regeln stehen unverändert nebeneinander.
- **Das Ergebnis einer Weiterleitung war unsichtbar.**
  `OnTransferStateChanged` war nicht abonniert, und «übergeben» stand im
  Protokoll, **bevor die Anlage geantwortet hatte**. Ein 403 auf den REFER
  liess das Gespräch je nach Anlage gehalten stehen, ohne ein Wort.
- **Acht stille Lesezugriffe aufs SDK** gaben einen Ersatzwert zurück, ohne
  eine Zeile. Jede bei jedem Pump-Durchlauf zu protokollieren wäre Rauschen —
  `QuietFailures` meldet **einmal je Stelle und Sitzung**.
- **Meldungen, die sagen was zu tun ist:** ein Klick auf den Toast-Körper tat
  nichts, der Weg von der gescheiterten Anmeldung zum Passwortfeld kostete
  vier Schritte, dreizehn Stellen zeigten einen rohen Ausnahmetext, und das
  erste Schliessen in den Infobereich geschah wortlos.
- **`TrayDark.ico` und `TrayLight.ico` hatten dieselbe Prüfsumme**,
  `nipp-dark` und `nipp-light` auch. Die Wahl nach Erscheinungsbild hat seit
  dem Logowechsel nie etwas bewirkt. Dazu vier WinUI-Pinsel, die dem
  **System**thema folgten statt der Wahl des Benutzers, und ein Warnton mit
  4,14:1 gegen Mica.
- **Der Rückbau beim Deinstallieren stand im Plan als erledigt und war nicht
  angemeldet** — das Muster «gebaut, nicht angeschlossen», **zum sechsten
  Mal**. Und die Update-Prüfung lief nur beim Start, obwohl nipp im
  Infobereich wochenlang durchläuft.
- **Zwei Anführungszeichenpaare, «Unverschluesselt zulassen», drei
  Dauerformate.** `UserTextTests` hält die Regeln jetzt fest — über den
  sichtbaren Text, nicht über ganze Zeilen: der erste Anlauf meldete zwei
  Dutzend Kommentare und Wörter wie «zuerst».

**Davor gebaut: Welle 0 der Standortbestimmung** (`docs/plans/REVIEW-2026-09-12.md`,
`docs/plans/WELLE-0-PLAN.md`, **ADR-053** und **ADR-054**, dazu Nachträge zu **ADR-019**
und **ADR-022**). Fünf Schritte, die vor jeder weiteren Entwicklung stehen
mussten:

- **Die Ausnahmegrenze** (ADR-053). Drei Wege, auf denen eine Ausnahme nipp
  beendete, und keiner war Absicht: die SDK-Callbacks liefen ungeschützt an
  acht Abonnenten, **`LinphoneException` wurde im ganzen `src/` nirgends
  gefangen**, und fünf `async void`-Behandler hatten kein `try`. «Stumm»
  drücken, während die Gegenseite auflegt, war ein Absturz. Dazu
  `CallHistoryStore` **ohne einen einzigen `catch`** — eine kaputte
  `history.db` hiess: nipp startet nicht.
- **Der SIP-Trace wird maskiert** (ADR-022, Nachtrag). Auf Debug standen im
  Protokoll dieser Maschine **714 Zeilen mit Digest-Kopfzeilen und 4 282 mit
  Rufnummern**. Entschieden: der Support darf Debug einschalten lassen, also
  wird maskiert. Der Preis steht in der ADR — eine dreistellige Nebenstelle
  verschwindet ganz.
- **Der Benutzer gewinnt** (ADR-054). Das Profil überschrieb bei **jedem
  Start** alles, was es nannte; `IsLocked` kam in `ProvisioningService` nicht
  vor, während die Dokumentation das Gegenteil zusagte.
  `NippSettings.UserOverrides` schliesst das, eingetragen an **einer** Stelle.
- **Der SIP-Port kommt an** (ADR-019, Nachtrag). Feld, Eingabe,
  Profilschlüssel, Validator und Neustart-Hinweis waren da —
  **`core.Transports` kam im ganzen Telefonie-Ordner nicht vor.** ADR-019 hatte
  genau diese Einstellung ins Profil verwiesen und behauptet, sie sei
  umgesetzt. **Das Muster «gebaut, nicht angeschlossen» zum fünften Mal.**
- **Die Klammer-Null.** `+41 (0)79 123 45 67` — die Schreibweise aus Outlook
  und jeder zweiten Signatur — wurde als `+410791234567` gewählt, ohne
  Fehlermeldung.

**Zwei Befunde kamen erst durch die Tests heraus**, nicht durchs Nachdenken:
der Verbindungspool von SQLite hielt die kaputte `history.db` offen, sodass der
Zug zur Seite zeitabhängig scheiterte (der Test lief einzeln grün und im vollen
Lauf rot); und im Maskierungsmuster stand ein **Backspace-Zeichen statt einer
Wortgrenze** — das Muster passte auf nichts, und nur die Ausgabe im Testlauf
hat es gezeigt.

**Davor gebaut: die Breite gehört dem Fenster** (**ADR-052**, **T251 bis
T254**). Drei Meldungen aus dem Alltag, und zwei davon waren dieselbe Ursache:

- **Die Deckelung ist weg.** Zwischen 480 und 960 Pixeln stand der Inhalt als
  schmaler Block in der Mitte, links und rechts leerer Rand — das war ADR-046
  und ist zurückgenommen. **Die zerfallende Zeile ist damit ein bewusst
  getragener Preis**, kein übersehener Fehler; die Milderung steht in ADR-052.
- **Die Kacheln standen untereinander, nicht zu wenige nebeneinander.** Das
  `ItemsWrapGrid` lag im `GroupStyle.Panel` — **und das lesen die
  virtualisierenden Panels gar nicht.** Gezeichnet hat das `ItemsStackPanel`
  daneben: eine Kachel je Reihe, über die volle Breite gestreckt. Der Kommentar
  daneben behauptete seit ADR-047 das Gegenteil und war die Begründung, die
  Stelle nicht anzufassen. **Am gebauten Fenster gesehen, nicht im Code.**
- **Und 468 Pixel blieben auf einem 1920er Fenster tot:** zwei Sternspalten,
  beide mit Höchstbreite, geben den gekürzten Anteil nicht weiter. Die linke
  Spalte ist jetzt **absolut** 480 breit, die rechte nimmt den Rest. Die
  Umschaltleiste steht breit nur noch unter der linken Spalte, der
  Kachelbereich reicht daneben bis an den unteren Rand.

**Davor gebaut: das zweite UX-Review** (`docs/plans/UX-REVIEW-2.md`, **ADR-049** bis
**ADR-051**). Zwanzig Befunde, **achtzehn umgesetzt**, zwei begründet offen.
**T222 bis T250.**

- **Phase 1 — was ein Fehlgriff kosten darf** (ADR-049). Der Karten-Designer
  verlor die Arbeit beim Schliessen über das Kreuz, **lautlos**: er führte
  `HasUnsavedChanges` und las es an einer einzigen Stelle — während der
  Kommentar in `Show` seit jeher das Gegenteil behauptete. **Das Fenster sprang
  beim Klingeln nach vorn, mit dem Fokus auf «Annehmen»** — zwei je für sich
  richtige Entscheidungen, zusammen ein Anruf, den die nächste Leertaste
  entgegennahm. Die Aufnahme startete mit einem Klick, zwei Spalten neben
  «Stumm». **Enter auf einem Namen wählte den Namen.** Drei Knöpfe taten
  stillschweigend nichts. **T222 bis T230.**
- **Phase 2 — der Alltag** (ADR-050). Die Wähltastatur ist **standardmässig
  zu**: sie kostete auf 400 × 660 rund 200 der 450 verfügbaren Pixel, und die
  Kontaktliste zeigt jetzt zehn Zeilen statt fünf. Im Gespräch gibt es
  Tastenkürzel, und **ein zweites systemweites Kürzel schaltet stumm, ohne nipp
  nach vorn zu holen** (weitet §22.5). «Mailboxnummer eintragen» landet im
  Feld statt in der Gruppe. Escape und Alt+Links gehen zurück. **T231 bis
  T240.**
- **Phase 3 — die Struktur** (ADR-051). **Eine Liste je Eingabeart:** eine
  Nummer zeigt die Vorschlagsliste, ein Name die Trefferliste — dieselbe Regel,
  die seit Phase 1 die Eingabetaste trägt. Die **Anruferkarte** ist eine Gruppe
  erster Ebene und per Rechtsklick aus dem Gespräch erreichbar; die Quellen
  stehen unter «Für Administratoren». Das **Kachelraster filtert mit**. **T241
  bis T250.**

**Offen, beide mit Grund:** **C16** (Mailbox in der Navigation) trägt einen
Widerspruch — Fassung A versteckt die Fläche, auf der der Knopf steht, den C8
gerade repariert hat. **C15** («Nicht stören») ist die einzige neue Fähigkeit
der Runde und wartet auf einen Entscheid.

**Und ein Alltagsbefund vom Start der gebauten Fassung, den keine Testzeile
abdeckt:** `Ctrl+Shift+A` — das vorgegebene systemweite Kürzel — ist **auf
dieser Maschine von einer anderen Anwendung belegt** (Windows-Fehler 1408). Der
globale Hotkey wirkt hier also nicht, bis jemand in den Einstellungen ein
anderes einträgt. Die Meldung dazu ist richtig und sagt, was zu tun ist; sie
steht nur im Protokoll und in den Einstellungen, nicht im Blickfeld.

**Davor gebaut: das breite Fenster** (`docs/plans/BREITBILD-PLAN.md`, **§23**,
**ADR-047** und **ADR-048**). Ab **960 logischen Pixeln** stehen zwei Spalten:
links Konto, Nummernfeld, Wähltastatur und der gewählte Bereich, rechts die
**Nebenstellen als Kacheln**, nach Gruppen gegliedert und mit allem darauf, was
die Zeile erst nach einem Klick zeigt. Die Umschaltleiste steuert die linke
Spalte; die Kacheln stehen unabhängig davon. **Und ein angeklickter Kontakt
klappt wieder in der Zeile auf** — in allen drei Listen, unabhängig von der
Breite. **T211 bis T221.**

- **Die Deckelung aus ADR-046 wandert, sie verschwindet nicht:** breit gilt sie
  für die linke Spalte. Eine Kontaktzeile ist nie breiter als im schmalen
  Fenster. — **Einen Tag später mit ADR-052 zurückgenommen:** sie verschwindet
  doch, und die linke Spalte ist fest statt gedeckelt.
- **Das Umsortieren zwischen Gruppen übersteht den Umbau ohne eine Zeile
  Änderung.** `TeamLayout.From` liest die Ordnung aus dem Zustand der
  Sammlungen und nicht aus dem Ziehereignis (ADR-042) — das gilt für ein
  `GridView` wörtlich gleich. Dass das so ist, war beim Schreiben von ADR-042
  kein Ziel; es fällt ab, weil die Antwort dort nicht am Steuerelement hing.
- **Der Einwand, wegen dem ADR-042 den Detailbereich aus der Zeile genommen
  hatte, ist ausgeräumt statt umgangen:** `x:Load` erzeugt den Teilbaum erst
  beim Aufklappen. Geprüft ist der erzeugte Code (`FindName` / `UnloadObject`),
  **die Messung am Gerät steht aus: T220.**

**Der Nebenbefund, und er wäre sonst erst im Alltag aufgefallen: ein
maximiertes Fenster kam nicht maximiert zurück.** `WindowPlacement.Capture`
schrieb Position und Grösse, nicht den Zustand des Presenters, und
`TryApplyRemembered` klemmt zusätzlich auf 92 Prozent des Arbeitsbereichs — wer
nipp maximiert schloss, fand es als beinahe volles Fenster mit Rand ringsum
wieder. Solange das schmale Fenster der Normalfall war, war das eine
Kleinigkeit; wenn Vollbild der Anlass für ein ganzes Layout ist, ist es einer.
**T221.**

**Davor gebaut: die Bedienbarkeit, in drei Phasen** (`docs/plans/UX-REVIEW.md`,
**ADR-044 bis ADR-046**). Ein UX-Review der ganzen Oberfläche hat
fünfundzwanzig Befunde ergeben; umgesetzt sind vierundzwanzig, einer ist
begründet zurückgestellt.

- **Phase 1 — die scharfen Kanten** (ADR-044). Ein Wort je Zustand statt drei
  beziehungsweise vier. Die **Kontaktliste ist ohne Maus bedienbar** — die
  Kontextmenüs hingen am Zelleninhalt, und Menütaste und Umschalt+F10 griffen
  ins Leere, während der Kommentar daneben seit ADR-042 das Gegenteil
  behauptete. Ein Statuston färbt Schrift statt Fläche (im Dunkeln stand fast
  weisser Text auf Gelb, **1,4:1**). **Enter im Weiterleitungsfeld gab das
  Gespräch bis dahin sofort und unwiderruflich ab.** Der Fokus liegt beim
  Klingeln auf „Annehmen". **T185 bis T193.**
- **Phase 2 — der Weg hinein** (ADR-045). **Fünf Speicherregeln werden eine:**
  ein Konto wurde beim Klick geschrieben, eine Nebenstelle nicht — sie erschien
  in der Liste und war beim Verlassen der Seite lautlos weg. Der
  „Speichern"-Knopf ist entfallen. Jeder Hinweis führt jetzt dorthin, wohin er
  verweist (es gab **null** `InfoBar.ActionButton` im ganzen Programm), der
  Erststart klappt die Kontogruppe von selbst auf, und eine SIP-Adresse im
  Domainfeld fällt sofort auf statt nach zwölf Sekunden. **T194 bis T201.**
- **Phase 3 — die Struktur** (ADR-046). Zwei Ebenen in den Einstellungen (114
  Eingabeelemente standen auf einer), **ein Suchfeld statt zwei**, **ein
  Detailbereich statt zwei**, die Inhaltsbreite gedeckelt (gemessen stand das
  Fenster auf **1023 Pixeln**), das Wiedergabegerät im Gespräch und im
  Infobereich, Präsenz und Anrufergebnis in der Sprachausgabe, Tastenkürzel.
  **T202 bis T210.** — **Zwei Punkte davon sind einen Tag später anders
  entschieden worden:** der Detailbereich steht wieder in der Zeile (ADR-048),
  und die Deckelung gilt je Spalte statt fürs Fenster (ADR-047). Die Regel
  dahinter — *ein* Ort für alle Listen, *eine* Zeilenbreite — ist in beiden
  Fällen dieselbe geblieben. **Die gedeckelte Breite ist inzwischen ganz
  weg** (ADR-052); der Befund dahinter bleibt richtig und ist ein bewusst
  getragener Preis.

**Der Befund, der über die drei hinausgeht:** `App.SdkStatus` wurde beim Start
gesetzt, als öffentliche Eigenschaft angeboten — und von **keiner Ansicht
gelesen**. Eine unvollständige Installation sah dadurch aus wie „noch kein
Konto eingerichtet". **Dasselbe Muster wie `CardKind.History`,
`IntegrationConfig.cards` und `ClipResolver.DescribeCaller` — zum vierten
Mal.**

**Bewusst zurückgestellt: B20** — eine geführte Feldzuordnung statt des
JSON-Textfelds. Sie lohnt erst, wenn jemand eine Quelle **ohne** Vorlage
anbinden soll; solange Vorlagen importiert werden, trägt die kurze Fassung.

**Davor gebaut: fünf Meldungen aus dem ersten Tag mit den Gruppen, und eine
davon war T134.**

- **„Beenden" beendet jetzt wirklich** (Etappe E). `Application.Exit()` lief
  auf dem Thread des Infobereich-Symbols und ist dort wirkungslos. Vollständig
  in `CLAUDE.md` unter „Bauen auf dieser Maschine"; **T134**.
- **Ziehen zwischen Gruppen** (Etappen F und G, **ADR-042**). Dahinter lagen
  **zwei Fehler übereinander**: der Ziehvorgang schrieb die Gruppe nirgends,
  und die Kennung einer Nebenstelle enthielt ihren **Index** — deshalb schlug
  schon der zweite Zug fehl, **ohne Fehlermeldung und ohne Protokollzeile**,
  während die Anzeige ihn zeigte. Dazu der Detailbereich **in der Zeile** (nur
  im Team), ein Kontextmenü „In Gruppe verschieben" für den Weg ohne Maus, und
  eine neue Gruppe erscheint **ohne Neustart**. **T175 bis T180.**
- **Der Name bei ausgehenden Anrufen** (Etappe H, **ADR-043**). Der Befund
  steckte in einem Namen: `CallInfo.DisplayLabel` war der einzige
  richtungsneutrale „Name" im System und schaute **nie auf Kontakte**. Bei
  eingehenden Anrufen kaschierte das der Anzeigename der Anlage. Es gibt jetzt
  **einen** `CallPartyResolver` mit zwei Fragen — `NameOf` (Name oder nichts)
  und `Describe` (nie leer) —, und `DisplayLabel` ist gelöscht. **T181 bis
  T184.**

**Der Befund, der über diese vier hinausgeht:** `ClipResolver.DescribeCaller`
war als „die eine Stelle für alle" gebaut und hatte im ganzen `src/`
**keinen einzigen Aufrufer**, während dieselbe Regel dreimal ausgeschrieben
danebenstand. **Eine Fähigkeit zu bauen heisst nicht, sie anzuschliessen** —
dasselbe Muster wie `CardKind.History` und wie `IntegrationConfig.cards`, zum
dritten Mal.

**Davor gebaut: der Quelltext wird offengelegt** (Etappe B, **ADR-040**).
nipp steht unter der **AGPLv3** — `LICENSE` und `NOTICE` liegen im Repo, und
damit ist die Frage beantwortet, die seit dem 04.09.2026 jede Abgabe ausser
Haus sperrte. Möglich wurde das, weil die beiden bv2-eigenen Systeme den
Quelltext verlassen haben: eine **Anbietervorlage** ist jetzt **eine** Datei,
die importiert wird (`ConnectorLibrary`, `ConnectorTemplateReader`), und die
beiden liegen in einem privaten Vorlagen-Repo. **Mitgeliefert wird nur noch
„Eigene REST-API".** Die beiden Zusagen des Katalogs sind dabei vom Test in den
Leser gewandert: eine Vorlage kommt nie eingeschaltet herein, und eine mit
einem Zugangsschlüssel darin wird **abgelehnt** — System.Text.Json schluckt ein
unbekanntes `token` sonst still. **Nichts davon ist am Gerät abgenommen: T169
bis T174.**

**Und ein Befund, der nichts mit den Systemnamen zu tun hatte:** im Repo standen
**echte Kundendaten** — eine als „echte Antwort" deklarierte
Gesprächszusammenfassung mit Klarnamen, Firma und Rufnummer, dazu Klarnamen in
der Testmatrix und in zwei Toast-Testdateien. Alles durch Musternamen ersetzt.
`PublicRepositoryTests` hält es fest.

**Davor gebaut: die Team-Kontakte** (Etappe C, **ADR-041**) — eine
**Handynummer** am Kollegen, ein **Detailbereich** unter der Liste mit Präsenz
und jeder Nummer einzeln wählbar, und **eigene Gruppen** neben „Team". Das
meiste davon war gebaut und nicht angeschlossen: `ContactNumberKind.Mobile`,
`ContactRow.Choices` und `CallNumberCommand` gibt es längst, und `ClipResolver`
läuft beim eingehenden Anruf über **alle** Nummern — die Lücke war eine Zeile in
`TeamContactSource`, die genau eine Nummer baute. **Und sie wog schwerer, als
sie klang:** auf dem neuen Outlook gibt es kein COM (ADR-018), also war eine
Handynummer eines Kollegen bisher nirgends auflösbar. Gruppen stehen als eigene
Liste in den Einstellungen, gezeichnet wird **eine** gruppierte ListView statt N
Expander, und der Detailbereich hängt an der Auswahl. **Nichts davon ist am
Gerät abgenommen: T160 bis T168.**

**Davor gebaut: der Toast bekennt Farbe, und der Karten-Designer stolpert
nicht mehr** (Etappen A und D des Plans vom 10.09.2026). Der Toast setzt
„Annehmen" grün und „Ablehnen" rot über `AppNotificationButtonStyle`, mit
Fähigkeitsprüfung, weil im Feld Windows-10-Arbeitsplätze stehen. Im Designer
lagen **zwei Knopfgruppen über beziehungsweise ausserhalb ihrer Fläche** —
abgeschnitten wurden ausgerechnet „Linie" und „Abstand", und genau daraus wurde
die Meldung, die beiden liessen sich nicht löschen. **Löschen konnte der Kern
immer** (`RemoveSelected` prüft keinen Feldtyp, ein Test belegt es seit K4); es
war ein Auffindbarkeitsfehler, und es gibt jetzt vier Wege dorthin. Dazu rechnet
die Vorschau mit einer **eingegebenen Nummer samt echtem Abruf** — den Parameter
nahm `BuildSnapshot` von Anfang an, nur verdrahtete der Designer ihn fest.
**Nichts davon ist am Gerät abgenommen: T154 bis T159.**

**Davor gebaut: zwei Meldungen aus dem Alltag, beide am Protokoll
aufgeklärt.** Erstens „ein Anruf auf nipp wirft mich aus dem Teams-Meeting" —
Ursache ist der Ring-Report an ein HID-Gerät, das sich nipp mit Teams teilt;
Reports gehen jetzt nur bei eigenem Anlass hinaus (`HeadsetSignalGate`, ADR-028
Nachtrag 4). Zweitens „beim Wählen höre ich einen nipp-eigenen Rufton statt den
der Anlage" — nipp entschied nach 800 ms auf einem Sekundenmittel, das noch auf
0 stand, und legte sich 168 ms über den Anfang des Anlagentons (Nachtrag zu
ADR-029). **Beides ist am Gerät noch nicht abgenommen: T143 bis T153.**

**Am Gerät abgenommen (Engage 75, 09.09.2026):** Annehmen mit der Taste
(**T80**), Annehmen durch Herausnehmen aus der Ladeschale (**T80b**), Auflegen
mit der Taste (**T79**) und ein Gespräch, das stehen bleibt (**T141**).
**Für Link 400 und PRO 9470 offen** — der Engage 75 hat gerade gezeigt, wie
unterschiedlich sich diese Geräte verhalten.

**Am 09.09.2026 repariert: eingehende Anrufe liessen sich nicht annehmen.** Der
Fehler war so gross wie einfach: nipp legte 10 ms nach jedem Annehmen wieder
auf, und bei ausgehenden Anrufen 331 ms nach dem Verbinden. Ursache war das
Nachziehen des Gabelzustands am Headset — es schrieb in dasselbe Feld, aus dem
der Lese-Thread seine Flanken ableitet, und erfand damit Tastendrücke. Die
Bedeutung eines Drucks hängt jetzt am Anrufzustand und nicht mehr am Gerät;
damit ist auch **T82** strukturell gelöst statt geflickt. Vollständig im
**Nachtrag zu ADR-028**; `docs/lehren.md` unter „Windows-Integration".

**Es brauchte drei Anläufe, und jeder wurde erst durch die Messung möglich.**
`HookSwitch` ist an diesem Gerät kein Tastendruck, sondern ein Zustand, den das
Gerät mitverhandelt — solange ein eigener Report unterwegs ist, gilt jede
Gabelmeldung deshalb als Antwort. Und die Reports brauchten **10,9 bis 83,2
Sekunden**, weil `HidD_SetOutputReport` über die Control-Pipe hängt; über
`WriteFile` sind es **3 ms**. Daran hingen drei Alltagsmeldungen auf einmal:
„das Headset läutet weiter, obwohl ich den anderen höre", „extrem verzögert"
und „aus der Ladeschale nehmen tut nichts" — Letzteres, weil das Gerät nie
rechtzeitig erfuhr, dass es klingelt.

**Der Befund daran, und er ist der teuerste bisher:** über empfangene
HID-Reports stand **nie eine Zeile im Protokoll**. Zwei Tage lag der Fehler im
Log ohne Spur, und „die Taste tut nichts" war nicht von „hier kommt gar nichts
an" zu unterscheiden — **dieselbe Lücke wie beim Symbol im Infobereich, zum
zweiten Mal.** Dazu: **T79 (Auflegen) war bestanden und belegte nichts.** In
keinem Protokoll dieses Projekts steht je „Annehmen am Headset gedrueckt"; die
Taste traf zufällig eine der beiden Richtungen. T79 ist zurückgenommen, T80 bis
T84 sind je Gerät neu zu prüfen (drei sind im Alltag), und
`tools\Test-Headset.ps1` wertet aus, was das Gerät wirklich schickt.

**Davor gebaut: Installer und Update-Verteilung** (R0 bis R8) — ein
Velopack-Setup statt MSIX (**ADR-038**), Updates über GitHub Releases mit den
Kanälen stable und beta, beim Start wird **gefragt und nicht geladen**
(**ADR-039**). Vollständig in **`docs/plans/RELEASE-PLAN.md`**, Bedienung in
`docs/updates.md`.

**Der Befund daran, und er ist wieder derselbe:** beim ersten
`dotnet publish` lagen 229 MB Laufzeit im Ausgabeverzeichnis und **keine
einzige Linphone-DLL**. `Linphone.Sdk.targets` kopierte die native Kette an
`Build` (nach `$(OutDir)`) und für MSIX ins Paketlayout — publish sammelt aber
seine eigene Dateiliste und kannte beides nicht. Zwei Wege waren gebaut, der
dritte fehlte, und **nichts hat es gemeldet**: der Build war grün, das Ergebnis
startklar aussehend. Aufgefallen wäre es erst auf dem Zielrechner, mit der
Meldung aus §14.2, die nicht sagt, welche Datei fehlt. Deshalb prüft
`Release-Nipp.ps1` das fertige Verzeichnis noch einmal nach — **ein Target, das
lautlos nichts tut, sieht wie ein Erfolg aus.**

**Die Lizenzfrage ist beantwortet: AGPLv3** (11.09.2026, **ADR-040**).
`LICENSE` und `NOTICE` liegen im Repo, `docs/licensing.md` ist umgeschrieben.
Damit ist der Posten weg, der seit dem 04.09.2026 jede Abgabe ausser Haus
gesperrt hat.

**Das Repo selbst ist aber noch privat** — vollzogen ist die Wahl, nicht der
Schritt. Solange es privat ist, braucht die Update-Prüfung weiterhin ein Token
aus dem Provisioning. Was bis zum Öffentlichmachen fehlt, steht als **R10** in
`docs/plans/RELEASE-PLAN.md`: der Scan über **alle** Commits, der SDK-Quelltext als
Spiegel und der Repo-Wechsel selbst. **Achtung beim Wechsel:**
`VelopackUpdateGateway.RepositoryUrl` ist eine Konstante im Code (dazu
`build/Release-Nipp.ps1`) — ein Repo unter neuem Namen heisst, dass jeder
installierte Arbeitsplatz weiter im alten sucht.

**Davor gebaut: Anrufliste und Designer** (L0 bis L6) — ein verpasster Anruf
gilt als gesehen, sobald er angeklickt wurde (**ADR-035**, Schemafassung 2 der
`history.db`), der Kontextbereich unter der Liste ist die **vierte Kartenart**
und klappt auf (**ADR-036**), und der Designer kennt Abstand, ausblendbare
Beschriftung und „von anderer Karte übernehmen" (**ADR-037**). Vollständig in
**`docs/plans/ANRUFLISTE-PLAN.md`**.

**Der Befund daran, und es ist derselbe wie im Plan davor:** `CardKind.History`
stand seit I4 im Modell, mit dem Kommentar „noch nicht verwendet" — der
Kontextbereich baute seine Zeilen selbst und beschriftete sie maschinell aus dem
Feldnamen. Auf der Gesprächskarte war „Letzte arbeit zeile" ein Fehler, hier war
es der Normalfall. **Ein Test hätte es finden können und zählte stattdessen mit:**
`Die_Kartenuebersicht_nennt_alle_drei_Arten` war grün, weil er drei erwartete.

**Davor gebaut: Einrichtung und Karten** (§21.6, K0 bis K6) — der Katalog
„Quelle hinzufügen" mit bv2-Einträgen als *intern bv2* gekennzeichnet
(**ADR-033**), die Quellen-Oberfläche als ein Ort statt drei Aufklapper, ein
Feldkatalog, der Karten-Designer als eigenes Fenster (**ADR-032**) und der
Toast als Kartenart (**ADR-034**). Vollständig in **`docs/plans/EINRICHTUNG-PLAN.md`**, mit
Umsetzungsstand ganz vorn.

**Der wichtigste Befund daran:** der Wunsch „ich möchte die Werte selber
anordnen" traf keine schlechte Bedienung, sondern eine **Lücke**.
`IntegrationConfig` hatte kein `cards`, obwohl `docs/plans/INTEGRATION-PLAN.md` D.2 die
Datei genau so beschreibt und `CardLayoutEngine` jede Karte übersetzen konnte.
Eine eigene Karte war nicht schwer einzurichten, sondern unmöglich. **Wer hier
eine Fähigkeit als „gebaut" liest, prüft, ob sie auch angeschlossen ist.**

### Am Gerät ist nichts davon abgenommen

Und nicht nur davon: **261 von 284 Zeilen der Testmatrix haben kein Ergebnis.**
Das ist der grösste offene Posten des Projekts, nicht der Code — und **die Zahl
wächst schneller als sie schrumpft**: seit dem 09.09.2026 sind 133 Zeilen
dazugekommen und zwei abgehakt worden. (Zwei sind überholt und gestrichen:
T206 und T242.)

| Gruppe | Was |
|---|---|
| **T274–T283** | **Welle 2 der Standortbestimmung** (13.09.2026, ADR-055 bis ADR-059). Wichtigste: **T275** (nipp zweimal starten, dann mit einer Nummer in der Kommandozeile — die zweite Instanz muss sich beenden und die Nummer weiterreichen), **T278/T279** (ein Arbeitsplatz in einem Befehl, einmal von Hand und einmal als Startskript — der Weg, der beim Kunden zählt), **T280** (die `settings.json` sperren und ein Konto entfernen: bis zum 13.09. nahm dieser Klick den Prozess mit), **T274** («Nicht stören» — es darf nicht klingeln, aber der Toast muss kommen) und **T282** (die Optik nach der Token-Umstellung, in beiden Themen und bei 150 Prozent Textskalierung) |
| **T263–T273** | **Welle 1 der Standortbestimmung** (13.09.2026). Wichtigste: **T263** (in Word tippen, anrufen lassen — mit **abgeschalteten** Benachrichtigungen: das Fenster darf den Fokus nicht nehmen), **T264** (blind an eine Nummer weiterleiten, die es nicht gibt), **T269** (das Infobereich-Symbol auf heller **und** dunkler Taskleiste — die offene Frage: es gibt nur noch eine Datei), **T270/T271** (dunkles Thema bei hellem Windows, Kontrastmodus im Betrieb) und **T272** (deinstallieren und die Registrierung prüfen) |
| **T255–T262** | **Welle 0 der Standortbestimmung** (13.09.2026, ADR-053, ADR-054, Nachträge zu ADR-019 und ADR-022). Wichtigste: **T261** (im Gespräch «Halten» drücken, während die Gegenseite auflegt — bis zum 13.09. ein Absturz), **T255** (Debug einschalten und das Protokoll durchsuchen: keine Rufnummer, keine Digest-Antwort), **T257/T258** (der Handwert überlebt das Profil, und die alte Datei wandert richtig), **T259** (der SIP-Port kommt endlich an) und **T262** (kaputte `history.db` — nipp muss starten). **Vorher `history.db` und `settings.json` kopieren** |
| **T251–T254** | **Die Breite gehört dem Fenster** (12.09.2026, ADR-052). Wichtigste: **T252** (auf einem maximierten Fenster darf rechts kein toter Streifen bleiben, und es stehen sechs bis sieben Kacheln je Reihe) und **T254** (vierzig Nebenstellen, Tab-Wechsel — die Virtualisierung nach dem Panelwechsel; der Fehler wäre ein Ruckeln). **T206 und T242 sind überholt** — die Deckelung ist weg (T251), die Kachelspalte ungedeckelt (T252) |
| **T222–T250** | **Das zweite UX-Review** (12.09.2026, ADR-049 bis ADR-051). Wichtigste: **T223** (in Word tippen, anrufen lassen — das Fenster darf den Fokus nicht mehr nehmen, und die Leertaste darf den Anruf nicht annehmen), **T222** (Designer über das Kreuz schliessen — bis dahin ging die Arbeit lautlos verloren), **T225** (die Aufnahme fragt), **T227** (Enter auf einem Namen wählt nicht mehr), **T246/T247** (eine Liste je Eingabeart) und **T249** (im Sortiermodus tippen: der Modus muss ausgehen, sonst verlöre die gespeicherte Reihenfolge die ausgefilterten Einträge) |
| **T211–T221** | **Das breite Fenster** (12.09.2026, ADR-047, ADR-048). Wichtigste: **T214** (zweimal hintereinander eine Kachel in eine andere Gruppe ziehen — die Gegenprobe zu T176, jetzt im Raster), **T215** (vierzig Nebenstellen, Tab-Wechsel: die Virtualisierung des gruppierten Rasters, und der Fehler wäre ein Ruckeln), **T220** (137 Outlook-Kontakte auf- und zuklappen — die Messung zu `x:Load`) und **T211/T212** (der Umbau passiert einmal, nicht bei jedem Pixel). **T205 und T206 sind überholt** — der Detailbereich steht jetzt in der Zeile (T219), und die Deckelung ist seit ADR-052 ganz weg (T251) |
| **T202–T210** | **Struktur** (12.09.2026, ADR-046). Wichtigste: **T203/T204** (die zusammengeführte Suche, und die Gegenprobe mit getrenntem Netz: die lokalen Treffer müssen sofort kommen) und **T207/T208** (das Wiedergabegerät im Gespräch und im Infobereich). **T205 und T206 nicht mehr prüfen** — sie verlangen den Detailbereich unter der Liste und 480 Pixel fürs ganze Fenster; beides gilt seit ADR-047/ADR-048 anders (T219, T211) |
| **T194–T201** | **Speichermodell und Erststart** (12.09.2026, ADR-045). Wichtigste: **T194** (eine Nebenstelle anlegen und sofort zurück — bis zum 12.09.2026 war sie **lautlos weg**; denselben Test für Gruppe, Audiogerät und Codec-Reihenfolge), **T197** (der Weg vom ersten Start zum ersten Konto) und **T200** (eine DLL entfernen: es muss nach kaputter Installation aussehen, nicht nach „kein Konto") |
| **T185–T193** | **Bedienbarkeit** (12.09.2026, ADR-044). Wichtigste: **T188** (Enter im Weiterleitungsfeld darf das Gespräch **nicht mehr** abgeben — der gefährlichste Fall der ganzen Liste), **T185** (Kontextmenü mit der Menütaste; ohne Maus war die Kontaktliste nicht bedienbar) und **T187** (der Chip „unverschlüsselt" im dunklen Erscheinungsbild) |
| **T175–T184** | **Kontaktliste und der Name beim Hinauswählen** (12.09.2026, ADR-042, ADR-043). Wichtigste: **T176** (zweimal hintereinander ziehen — der Zug, der bis dahin **stumm** verlorenging), **T182** (der Name eines Fremdsystems trifft nach dem letzten Zustandswechsel ein und muss an allen vier Stellen nachkommen, ohne die Ansicht viermal neu zu zeichnen), **T178** (eine neue Gruppe ohne Neustart) und **T180** (kein Ruckeln — die Team-Vorlage ist um den Detailbereich gewachsen). Dazu **T134**: „Beenden" beendet wirklich, **und `beenden.txt` ansehen** — keine Wächterzeile mehr |
| **T169–T174** | **Anbietervorlagen und der Weg danach** (11.09.2026, ADR-040). Wichtigste: **T172** (eine Vorlage mit einem Token darin wird abgelehnt — die Zusage, auf der der ganze Weg steht), **T169** (importieren, Quelle anlegen, Token, Testabruf, einschalten) und **T174** (frischer Klon ohne SDK baut durch — die Gegenprobe zum Öffentlichmachen) |
| **T160–T168** | **Team-Kontakte: Mobilnummer, Detailbereich, Gruppen** (11.09.2026, ADR-041). Wichtigste: **T163** (vier Gruppen und 137 Outlook-Kontakte, Tab-Wechsel — **kein Ruckeln**; die Gegenprobe zur Virtualisierung, und der Fehler wäre kein Absturz), **T162** (eine zweite Nummer darf kein zweites SUBSCRIBE kosten, §14.8), **T161** (ein Anruf von der Handynummer zeigt den Kollegen) und **T168** (eine `settings.json` von vorher — **vorher kopieren**) |
| **T154–T159** | **Toast-Farben und Karten-Designer** (11.09.2026). Wichtigste: **T158** (Vorschau mit echtem Abruf — dabei prüfen, dass **keine Rufnummer im Protokoll** landet), **T159** (Designer offen während eines Gesprächs, dabei abrufen — er teilt sich den Thread mit `Core.Iterate()`; das ist T99 in neuer Lage) und **T155** (der Toast auf einem Windows-10-Arbeitsplatz: die Farben dürfen fehlen, ein Absturz nicht) |
| **T143–T153** | **Der Rufton beim Wählen und die Koexistenz am Headset** (10.09.2026). Wichtigste: **T147** (ein Teams-Meeting endet, sobald es auf nipp klingelt — die gemeldete Störung; **auch mit Notebook-Audio prüfen**), **T150** (ob die Erkennung einer Fremdbelegung überhaupt etwas sieht — sie liest einen gehaltenen Gabelzustand, und ob ein Gerät einen führt, steht in seinem Report-Deskriptor), **T143** (kein Fremdton am Anfang des Anlagentons) und **T153** (die Gegenprobe: die Reparatur darf T80b nicht kosten) |
| **T120–T134** | **Installer und Updates.** Wichtigste: **T120** (Installation auf einem Rechner ohne .NET und ohne App SDK — die Zusage von self-contained), **T122** (`tel:`-Link nach einem Update; zeigt der Registrierungseintrag in `current\`, ist ab dem ersten Update Schluss), **T131** (Toasts — die Voraussetzung, wegen der überhaupt unpackaged ausgeliefert wird), **T134** („Beenden“ beendet wirklich; hängt der Prozess, scheitert jedes Update). **Vor T124 `history.db` kopieren** |
| **T111–T119** | Anrufliste und Designer. Wichtigste: **T112** (der „gesehen"-Zustand überlebt einen Neustart — im Arbeitsspeicher hätte alles davor auch funktioniert), **T113** (der Bereich wächst, und die Liste behält ihre Virtualisierung — **mit Tab-Wechsel** prüfen), **T116** (kaputte Karte kostet nur sich selbst). **Vorher `history.db` kopieren**: Fassung 2 ist ihre erste Wanderung |
| **T98–T110** | Katalog, Designer, Toast-Karte, packaged. Wichtigste: **T99** (Designer während eines Gesprächs — er läuft auf dem Thread, der alle 20 ms `Core.Iterate()` bedient), **T104** (kaputte Karte darf nur sich selbst kosten), **T105** (Toast-Karte, dabei T90–T92 mitfahren) |
| **T90–T97** | Toast mit Kontext, Klingelton, Info-Bereich, Anpinnen, Infobereich-Symbol. T96 bestanden |
| **T78a–c, T80–T86** | Headset. Wichtigster: **T82** — Gespräch in der Oberfläche beenden, dann die Taste beim nächsten Anruf. Ist der Gabelzustand nicht nachgezogen, ist ab da jeder zweite Druck falsch |
| **T40–T59** | Die Integrationen. Besonders T46 (Virtualisierung im Kontakte-Tab) und T51/T52/T57 (beide Quellen aus, Netz getrennt, Protokoll ohne Rufnummern) |
| **T02–T37, T67–T76** | Netz, Registrierung, Oberfläche. Substanziell: **T03 (TLS)** — §9.2 gibt TLS als Standard vor, das Konto läuft über UDP, die Prüfung ist eingebaut und ungeprüft |

**Nicht gebaut, mit Absicht:** **T101** — Ziehen aus der Palette im Designer.
Eingefügt wird über Doppelklick und Knopf.

**Offen mit Befund:** **T110** — packaged bekommt keine Toasts. Die beiden
Manifest-Erweiterungen fehlten und sind nachgetragen; der Fehler wanderte von
`0x80004005` auf `0x80070490`, und die Benachrichtigungsplattform registriert
nipp jetzt erfolgreich. Nötig war es also, ausreichend nicht. Details im
Nachtrag zu ADR-008. **Bis das geht, wird unpackaged ausgeliefert.**

### Von aussen abhängig

- **AP0.5 / AP9.2** Zertifikat — Beschaffung dauert Wochen, früh anstossen.
  **Seit dem 07.09.2026 abends der einzige echte Blocker vor einer Abgabe
  ausser Haus**: das Setup ist unsigniert, SmartScreen hält den ersten Start
  auf (T130). Intern einmal wegzuklicken, beim Kunden nicht
- ~~**AP9.3** Update-Prüfung~~ **erledigt am 07.09.2026** (ADR-039): GitHub
  Releases, Kanäle stable/beta, Prüfung beim Start. `docs/updates.md`
- ~~**AP9.6** Lizenz~~ **erledigt am 11.09.2026** (ADR-040): AGPLv3, der
  Quelltext wird offengelegt. Offen bleibt nur der Repo-Wechsel selbst —
  **das ist keine Lizenzfrage mehr, sondern Handarbeit** (`docs/plans/RELEASE-PLAN.md` R10)
- **AP7.8, T38, AP9.5** — brauchen x64-Hardware. **Es gibt keine** (ADR-001,
  entschieden am 07.09.2026): damit sind die vier nichtfunktionalen Ziele aus
  §2 ungemessen, das M1-Gate unter Emulation abgenommen und der Jitter-Befund
  aus ADR-006 ein unbestätigter Verdacht. Bewusst getragen, **fällig vor der
  ersten Kundenabgabe** — und es braucht kein eigenes Gerät, nur einmal Zugang
  zu einem

Dazu ein Test, den nur Dominic machen kann: eine Team-Nebenstelle anrufen
lassen und schauen, ob die Lampe auf „im Gespräch" springt („klingelt" kennt
das SDK über `presence` nicht, siehe docs/blf-pruefung.md).

### Vorgeschichte

Was wann passiert ist, und wo es vollständig steht. **Von unten nach oben
lesen, wenn man den Faden sucht.**

| Wann | Was | Wo |
|---|---|---|
| 13.09. | **Welle 1** — Fokus beim Klingeln, Ergebnis der Weiterleitung, Meldungen mit Handlung, Symbole und Farben, der Betriebsrand, die Textregeln | **docs/plans/REVIEW-2026-09-12.md** Welle 1, `docs/test-matrix.md` T263–T273 |
| 13.09. | **Welle 0 der Standortbestimmung** — die Ausnahmegrenze, der maskierte SIP-Trace, «der Benutzer gewinnt», der SIP-Port, die Klammer-Null | **docs/plans/REVIEW-2026-09-12.md**, **docs/plans/WELLE-0-PLAN.md**, **ADR-053**, **ADR-054**, `docs/test-matrix.md` T255–T262 |
| 12.09. | **Standortbestimmung** — fünf Achsen, 83 Befunde mit Datei und Zeile, 16 davon hoch, keiner blockierend | **docs/plans/REVIEW-2026-09-12.md** |
| 12.09. | **Die Breite gehört dem Fenster** — die Deckelung fällt, die linke Spalte wird fest, die Kacheln stehen endlich nebeneinander (`GroupStyle.Panel` war wirkungslos) | **ADR-052**, `docs/test-matrix.md` T251–T254 |
| 13.09. abends | **Zweites UX-Review** — was ein Fehlgriff kosten darf, der Alltag, die Struktur. Achtzehn von zwanzig Befunden umgesetzt | **docs/plans/UX-REVIEW-2.md**, **ADR-049** bis **ADR-051**, `docs/test-matrix.md` T222–T250 |
| 13.09. | **Das breite Fenster** — zwei Spalten ab 960 Pixeln, die Nebenstellen als Kacheln, der Detailbereich wieder in der Zeile; dazu ein maximiertes Fenster, das maximiert zurückkommt | **docs/plans/BREITBILD-PLAN.md**, **§23**, **ADR-047**, **ADR-048**, `docs/test-matrix.md` T211–T221 |
| 12.09. abends | **Die Bedienbarkeit, in drei Phasen** — ein Wort je Zustand und die Liste ohne Maus; ein Speichermodell statt fünf und ein Erststart mit Einstieg; zwei Ebenen in den Einstellungen, ein Suchfeld, ein Detailbereich, eine gedeckelte Breite | **docs/plans/UX-REVIEW.md**, **ADR-044** bis **ADR-046**, `docs/test-matrix.md` T185–T210 |
| 12.09. | **„Beenden" beendete nicht** (T134, Ursache gefunden), **Ziehen zwischen Gruppen** und der Detailbereich in der Zeile, **der Name bei ausgehenden Anrufen** | **ADR-042**, **ADR-043**, `docs/test-matrix.md` T175–T184 |
| 11.09. | **Der Quelltext wird offengelegt (B)** — AGPLv3, `LICENSE` und `NOTICE`; die beiden bv2-eigenen Anbieter verlassen den Quelltext und kommen als importierbare Vorlagendatei zurück. Echte Kundendaten aus Tests und Doku entfernt | **ADR-040**, `docs/licensing.md`, `docs/test-matrix.md` T169–T174 |
| 11.09. | **Team-Kontakte (C)** — Handynummer, Detailbereich unter der Liste, eigene Gruppen. Das meiste war gebaut und nicht angeschlossen; die Gruppen brachten die Invariante mit, ohne die ein Ziehvorgang eine Reihenfolge zurückschreibt, die niemand hergestellt hat | **ADR-041**, `docs/test-matrix.md` T160–T168 |
| 11.09. | **Toast-Farben (A) und der Karten-Designer (D)** — grün/rot mit Fähigkeitsprüfung; im Designer lag ein Knopf über der Palette und vier Knöpfe ausserhalb ihrer Spalte, das Löschen war unauffindbar statt kaputt, und die Vorschau rechnet jetzt mit einer eingegebenen Nummer | `docs/test-matrix.md` T154–T159, Plan vom 10.09.2026 |
| 10.09. | **Ein Anruf auf nipp warf den Benutzer aus dem Teams-Meeting** (Reports nur noch bei eigenem Anlass) und **der Rufton beim Wählen war der eigene statt der der Anlage** (blind entschieden auf einem Sekundenmittel) | ADR-028 **Nachtrag 4**, Nachtrag zu **ADR-029**, `docs/test-matrix.md` T143–T153 |
| 09.09. | **Eingehende Anrufe waren nicht annehmbar** — das Nachziehen des Gabelzustands erfand Tastendrücke und legte auf. Bedeutung der Taste jetzt am Anrufzustand, HID-Reports im Protokoll, T82 mit gelöst | Nachtrag zu **ADR-028**, `tools\Test-Headset.ps1` |
| 08.09. | Netzwechsel (entprellt und doch veraltet), der eigene Rufton am Gerät bestätigt, Absturz bei der Update-Prüfung (Ereignis vom falschen Thread) | `docs/lehren.md`, `docs/test-matrix.md` T135–T140 |
| 07.09. abends | **Installer und Updates** (R0–R8): Velopack statt MSIX, GitHub-Kanäle stable/beta, Prüfung beim Start | `docs/plans/RELEASE-PLAN.md`, `docs/updates.md` |
| 07.09. abends | **Anrufliste und Designer** (L0–L6): gesehen/ungesehen, die Karte in der Anrufliste, Abstand und Beschriftung | `docs/plans/ANRUFLISTE-PLAN.md` |
| 07.09. abends | ADR-001, ADR-004 und ADR-006 entschieden beziehungsweise nachgetragen; zwei standen drei Tage falsch auf „offen" | `docs/decisions.md` |
| 07.09. nachmittags | **Einrichtung und Karten** (K0–K6) | `docs/plans/EINRICHTUNG-PLAN.md` |
| 07.09. 14:10 | Der Weg zurück ins Fenster war zu — Doppelklick auf das Infobereich-Symbol öffnete nicht mehr. Zwei Ursachen, beide gemessen; **T96 bestanden** | `docs/lehren.md`, „Windows-Integration" |
| 07.09. mittags | Fünf Wünsche aus dem Alltag: Toast mit Anruferkontext, Rufton beim Wählen, wählbarer Klingelton, Info-Bereich, Logo beim Anheften | ADR-029 bis ADR-031, `docs/packaging.md` |
| 07.09. vormittags | Headset-Tasten und das Freizeichen. Auflegen bestätigt (T79) | §22.5, ADR-028 |
| 07.09. morgens | **T06 bestanden** — ein eingehender Anruf holt die Gesprächsansicht auch bei verstecktem Fenster. Damit ist der Blocker widerlegt, an dem seit dem 05.09. alles hing | `docs/test-matrix.md` |
| 06.09. abends | Beide Quellen angebunden und am Gerät bestätigt: Kontaktsuche, Anruferkontext, Karte | `docs/integrations/` |
| 06.09. | Gesamtprüfung der Anwendung. Der Befund: ein Blocker in acht Zeilen — `MainWindow` meldete bei jedem Klick aufs Fensterkreuz alle Abonnements ab, obwohl `App` das Fenster nur versteckt | **`docs/plans/GESAMT-REVIEW.md`** |
| 06.09. | Integrationsplattform **I0 bis I8**, dazu **I9 und I12 vorgezogen** — 50 Dateien unter `Services/Integrations/`: eigene Konfigurationsdatei mit Store und Validator, Geheimnisse über den bestehenden `SecretStore` mit Präfix `integration:`, HTTP mit Zeit- und Grössengrenze und Schutzschalter, JSONPath-Mapping, eine eingeschränkte Ausdruckssprache, Kontaktsuche über mehrere Quellen, Anruferkontext, Karten samt Feldkatalog, Anbietervorlagen samt Import. Verwaltung, Designer und Verteilung stehen in den Einstellungen. **Zwei Quellen laufen seit dem 06.09.2026 am Gerät** — ein CRM und ein Gesprächsjournal, mit echten Daten bestätigt (aus `CLAUDE.md` hierher gezogen am 13.09.2026: eine Regeldatei führt keinen Umsetzungsstand) | `docs/plans/INTEGRATION-PLAN.md` |
| 05.09. | Erster Tag im Alltag, sechs Befunde | `docs/plans/ALLTAG-PLAN.md` |
| 05.09. nachts | Review der Umsetzung, §7 fand noch acht Fehler | `docs/plans/REVIEW.md` |
| 04.09. | P0 bis P9, M1-Gate, SDK-Beschaffung | `docs/plans/IMPLEMENTATION-PLAN.md` |

**`ABNAHME-ALLTAG.md`** ist der Einstieg für einen Tag mit dem Gerät: was schon
bestanden hat, woran im Alltag zu denken ist, und was heute nicht funktioniert.
