# nipp — Projektkontext

Windows-Softphone (WinUI 3, .NET 8, x64) auf Basis des Linphone SDK 5.5.18.

**Diese Datei sind die Regeln** — was gilt, wenn jemand an nipp arbeitet.
Sie ist auf genau das zusammengezogen (W2.7, Befund A8; zuletzt am
04.12.2026 von 987 Zeilen): eine Datei, die man vor jeder Änderung liest, muss
lesbar bleiben. **Eine Regel steht hier mit dem, was gilt, der Stelle, die
entscheidet, einem Satz Warum und höchstens der einen begründenden Zahl.** Wie
es dazu kam: `docs/lehren.md`; der Stand eines Arbeitstages: `docs/stand.md`.

| Was | Wo |
|---|---|
| Was nipp tun soll | **`NIPP-BUILD.md`** — die Spezifikation. Im Zweifel dort nachlesen |
| Warum etwas davon abweicht | **`docs/decisions.md`** — ADR-001 bis **ADR-086**, neueste oben. **ADR-074** sagt, was «testbar» in der SDK-Schicht heisst (Regel unten unter «Grenzen») |
| **Was zuletzt passiert ist, was offen ist, was als Nächstes zu prüfen ist** | **`docs/stand.md`**, ganz oben, und **`docs/test-matrix.md`**; der laufende Plan ist **`docs/plans/LOGBEFUNDE-PLAN.md`** |
| **Was Erfahrung ist, nicht Regel** | **`docs/lehren.md`** — die teuren Stellen, gruppiert: Telefonie, Audio, WinUI, Windows-Integration, Konfiguration, Bauen, packaged |
| Wo das Projekt insgesamt steht | **`docs/plans/REVIEW-2026-09-12.md`** — 83 Befunde auf fünf Achsen, Massnahmen in Wellen; **`docs/plans/WELLE-0-PLAN.md`** — die fünf Schritte davor, alle umgesetzt |
| Bedienung, breites Fenster | `docs/plans/UX-REVIEW-2.md` (20 Befunde), `docs/plans/UX-REVIEW.md` (25), `docs/plans/BREITBILD-PLAN.md` (zwei Spalten, Kacheln) |
| Der Einstieg für einen Tag am Gerät | `ABNAHME-ALLTAG.md`; was am Gerät zu prüfen ist, steht in `docs/test-matrix.md` (was ohne Anlage geht, nimmt `tools/Test-Ui.ps1` ab) |
| Wie richte ich eine Quelle ein / stelle eine Karte zusammen? | `docs/integrations/einrichten.md`, `docs/integrations/karten.md` |
| Welcher Feldname bedeutet was? | `docs/integrations/feldnamen.md` (aus dem `FieldCatalog` erzeugt) |
| Wie liefere ich aus und verteile Updates? | **`docs/updates.md`** (Setup, Kanäle, Delta, kaputtes Release); wie es dazu kam: `docs/plans/RELEASE-PLAN.md` |
| Warum ist das Repo öffentlich, und was hing daran? | `docs/plans/OEFFENTLICH-PLAN.md` — sechs Schritte, alle erledigt |
| Wie baue und paketiere ich? | `docs/packaging.md` (MSIX), `docs/environment.md` |
| Wo weicht die SDK-API von der Spezifikation ab? | `docs/sdk-api-notes.md` |
| Lizenz, Überblick, ältere Prüfungen | `LICENSE` (AGPLv3), `NOTICE`, `docs/licensing.md`; `README.md`; `docs/review-oberflaeche.md` (05.09.2026), `docs/blf-pruefung.md` |

## Grenzen

- `using Linphone` ausschliesslich in `src/Nipp.Core/Services/Telephony/`;
  ein Architekturtest erzwingt das. ViewModels kennen keine SDK-Typen, nur
  eigene Modelle.
- `Core.Iterate()` läuft im UI-Thread (DispatcherQueueTimer, 20 ms). Nichts
  Blockierendes in SDK-Callbacks.
- **Was das SDK liest, wird einmal übersetzt; was daraus folgt, entscheidet
  eine reine Klasse; was das SDK tut, bleibt in `SipService`** (ADR-074,
  W2.1). Übersetzt wird in `SipEventBridge` (heraus kommt ein `CallSnapshot`
  ohne jeden SDK-Typ, auch ohne Enum); entschieden in `CallFlow`,
  `AccountRegistry`, `AudioDeviceChoice`, `PresenceWatch`, `CallAddressing`,
  `HidReportDeutung`, `LampenSammler` — alle ohne Gerät prüfbar. **Keine
  `ISdkCore`-Fassade** (46 Core-Member, achtzig ungetestete Durchreichungen).
  **Die Ausführung bleibt ungetestet** — wer «`SipService` ist getestet»
  liest, soll dort finden, dass das nie behauptet wurde.
- **Was im SDK steht und in den Einstellungen fehlt, wird beim Start
  entfernt** (L1, T335, seit 0.9.16). Das SDK führt eine **eigene**
  Kontenliste in `%APPDATA%\nipp\linphonerc`; nipp glich nur in eine Richtung
  ab, und ein vergessenes Testkonto kostete 211 Fehlerzeilen und 132
  Registrierungsversuche. Entschieden in `AccountRegistry.IdentitaetenOhneEinstellung`,
  ausgeführt in `SipService.ReconcileAccountsAsync`. **Gerufen am Start, nach
  dem ersten vollständigen Anwenden — nicht an `SettingsService.Changed`**
  (ein Konto, dessen Eintrag noch nicht geschrieben ist, darf nicht
  weggeräumt werden). Jede Entfernung steht auf `Information` im Protokoll.
- **Was ein Dienst zu sehen bekommt, darf nicht an der Erzeugungsreihenfolge
  hängen** (24.09.2026). `BlfService` und `ShellViewModel` hingen beide an
  `SettingsService.Changed`; wer zuerst lief, entschied der Container. Behoben
  über `ContactStore.TeamReloaded`: das Ereignis meldet nicht, **dass jemand
  gespeichert hat**, sondern **dass die Daten stehen**.
- **Wo nipp seine Daten ablegt, entscheidet genau eine Stelle: `NippPfade`**
  (ADR-079) — `%LOCALAPPDATA%\bv2\nipp`, **nicht** `…\nipp`: dort installiert
  Velopack (`packId nipp`), und eine Installation wäre auf jedem Rechner, auf
  dem nipp schon lief, an der Rückfrage «überschreiben?» gescheitert.
  **Die Einstellungen ziehen nicht mit** und bleiben unter `%APPDATA%\nipp`.
  `DatenUebernahme` holt Altbestand einmalig herüber — sie **wirft nie** (läuft
  in `Program.Main`, vor Protokoll und WinUI), verschiebt statt zu kopieren und
  lässt stehen, was am Ziel liegt.
- **Die Kalibrierung kennt drei Antworten, nicht zwei** (ADR-078): «Echo
  gemessen», «gescheitert» und **`DoneNoEcho`** (durchgelaufen, kein Echo —
  eine nützliche Auskunft, keine Fehlschlag). Gelesen wird das Ereignis
  `OnEcCalibrationResult`, übersetzt in `EchoKalibrierung`; nicht der Wert von
  `EchoCancellationCalibration`, der bei `DoneNoEcho` null ist.
  **Auf dieser Maschine lautet die Antwort «kein Echo», die
  Echounterdrückung ist deshalb AUS.** Sie sprang mehrfach **unbemerkt** an
  (zuletzt bis 04.12.2026; am 04.12. wieder ausgeschaltet) und kostete messbar:
  10,2 Verwürfe je Gesprächsminute gegen 0,15 bis 1,78 ohne sie, dazu
  `Not enough ref samples, using zeroes`, hörbar als «Rauschen und leichte
  Verzerrung». Seit 0.9.21 steht jede Änderung als
  `Einstellungen geaendert (Save): Audio.EchoCancellation` im Protokoll —
  **dort zuerst nachsehen**, dann `settings.json`, dann die Spalte `Echo` im
  Bericht. **Die Einstellung ist eine Entscheidung je Arbeitsplatz:** bei einem
  neuen einmal kalibrieren, und was die Messung sagt, gilt. §9.4 führt
  «Echounterdrückung: ein» als Standard für den unbekannten Fall.
- **Welcher Echo-Canceller gilt und bei welchen Raten er arbeitet, steht an
  einer Stelle:** `EchoCancellerChoice` (ADR-076) — auch wenn er hier aus
  ist. Die 8 kHz waren die Grenze von `MSWebRTCAEC`, standen aber als Literal
  im Dienst und sahen aus wie eine Eigenschaft der Echounterdrückung. Der
  **Preis** steht als Test da: 48 kHz deckt Speex nicht ab.
- **Welchen Anklopfton nipp spielt, entscheidet genau eine Stelle:**
  `NippSounds.CallWaiting` und `SettingsApplier.ApplyCallWaiting` (ADR-081,
  seit 0.9.16). Der `ToneManager` des SDK spielte ihn mit `amplitude=1.0`
  alle zwei Sekunden unbegrenzt **in den Audioweg des laufenden Gesprächs**
  (gemessen 23.10.2026). Jetzt `Core.SetTone(ToneID.CallWaiting, …)` mit einer
  eigenen Datei aus `tools\Build-Sounds.py`. **Fehlt die Datei, wird `SetTone`
  nicht gerufen** (ein stiller Rückfall wäre die unangenehme Sorte) — es steht
  eine Protokollzeile da. **Nicht gewählt: `CallToneIndicationsEnabled =
  false`**, das nähme Besetztton und Verbindungsabriss-Ton mit. Gehört am
  02.11.2026 (T341); ungemessen, ob das SDK eine eigene Datei wiederholt.
- **Was ein Gespräch an Qualität hatte, steht am Ende in einer Zeile**
  (ADR-077, `GespraechsBericht`), auf `Information` und damit unabhängig von
  der Protokollstufe. Auf dem Arbeitsplatz steht `Logging: Debug` (15–23 MB je
  Tag); ob die Stufe `Information` für `Hoerbar` reicht, ist ungemessen
  (ADR-086), deshalb bleibt Debug. **Bei einer Meldung über Sprachqualität
  zuerst `.\tools\Zeige-Gespraeche.ps1`**, nicht ins Rohprotokoll.
  **Verglichen werden Verwürfe je Minute, nie die absolute Zahl — und nur
  Gespräche mit gleicher Ausgaberate** (Spalte **`AusHz`**: 48 kHz/Stereo
  rund 11 je Minute, 16 kHz rund 0, beide unhörbar; ADR-086).
  **Ein Verwurf ist keine hörbare Störung** (ADR-080): die Flusskontrolle läuft
  auf `strategy=soft` und sucht eine leise Stelle; was sie nicht unterbringt,
  steht als Spalte **`Hoerbar`** — die Zahl, auf die es ankommt. `ProMinute`
  vergleicht Gespräche und misst nicht Hörbarkeit (am 02.11.2026 stand
  `Hoerbar` bei 4,59 je Minute auf null). Ein `?` in einer Spalte: das
  Protokoll ist älter als die Messung.
- **Die Störungszählung liest SDK-Protokolltexte im Wortlaut** (ADR-077,
  `SdkStoerung`) — der einzige Weg, denn Verwürfe, Ticker-Verspätungen,
  Pufferfehler, volle Ausgabepuffer und die Selbstabschaltung des
  Echo-Cancellers meldet das SDK **nur** über das Protokoll. **Es sind acht
  Arten, jede neue bekommt eine eigene Art und eine eigene Spalte** (sonst nie
  wieder trennbar). Was `AusgabepufferVoll`, `TickerAufwachenSpaet` und
  `FlusspufferVerwurf` bedeuten, ist offen (L4). **Eine Zeile, die die Zählung
  nicht kennt, sieht im Bericht aus wie ein gutes Gespräch** (SDK-Wechsel;
  am 30.11.2026 «Verwuerfe 0» bei elf Echo-Canceller-Verwürfen). **Wer einem
  Bericht mit null nicht traut, zählt im Rohprotokoll nach.** `SdkStoerungTests`
  hält zwölf Zeilen im Wortlaut fest; nach einem SDK-Wechsel dort zuerst.
- **Eine Ausnahme kommt nie in den nativen Rahmen zurück** (ADR-053). Der `try`
  in `SipPumpHost.OnTick` liegt **ausserhalb** des Reverse-P/Invoke-Rahmens der
  SDK-Callbacks. Drei Stellen: `CallbackGuard.Run` um **jeden** Callback in
  `SipEventBridge`, `SipService.Sdk(…)` um **jeden** Aufruf ins SDK (übersetzt
  `LinphoneException`), `GuardAsync` um **jeden** `async void`;
  `ExceptionBoundaryTests` erzwingt alle drei. `App.OnUnhandledException`
  setzt bewusst **kein** `Handled`. **Vierte Stelle: der Zugriff auf die
  Anrufliste** (`CallHistoryStore.Guarded`): **öffentlich ist die Methode mit
  dem `Guarded`-Aufruf, privat die mit dem Körper** (`Query` macht es vor).
  Ein Schutz an einer toten Methode sieht aus wie ein funktionierender.
- **Ein Dienstereignis erreicht die Oberfläche über genau eine Stelle:**
  `Nipp.App/Threading/UiDispatch.cs`, `DispatcherQueue.Post` (L2, T336, seit
  0.9.16). Das Kontextmenü des Infobereich-Symbols läuft im Nachrichtenfenster
  von `H.NotifyIcon`, **nicht** im UI-Thread — `COMException 0x80070580`
  (`crash.txt` 20.10.2026). Zwölf Empfänger laufen darüber. **Die Regel ist der
  Thread, nicht die Zeile:** wer in `Nipp.App` einen neuen Empfänger eines
  Dienstereignisses anlegt, führt ihn ebenso. **Bewusst offen:** die
  Menüklicks im `TrayIconHost`, die selbst ins SDK oder in die Einstellungen
  rufen — ein eigener Befund.
- **Was der Benutzer selbst eingestellt hat, überschreibt kein Profil**
  (ADR-054). `NippSettings.UserOverrides` führt die Pfade; eingetragen wird in
  `SettingsService.Write`. Das Profil speichert über `SaveFromProfile` und
  vermerkt nichts. Eine **Sperre** gewinnt immer und löscht die Markierung.
  Welche Pfade es gibt, steht **nur** in `ProvisioningCatalog`; `nippprov`
  liest dieselbe Liste.
- `src/Nipp.Core/Services/Integrations/` kennt **weder das SDK noch WinUI**
  (§21.2); `using Json.Path` nur unter `Integrations/Mapping/`.
  `IntegrationBoundaryTests` erzwingt beides.
- **Was ein Druck auf die Headset-Taste bedeutet, entscheidet genau eine
  Stelle:** `HeadsetPolicy.Interpret` — aus den laufenden Anrufen, nie aus dem
  Gabelzustand des Geräts; `HandleHotkey` in `App.xaml.cs` ruft dieselbe
  Funktion. Ob eine Gerätemeldung ein Druck war, entscheidet `HookWatch`;
  **`HidTelephonyDevice` schreibt seinen Gabelspiegel nur aus Gerätereports**
  (ADR-028 Nachtrag). **Ein anklopfender Anruf beeinträchtigt das laufende
  Gespräch nicht** (ADR-084): weder Headset-Taste noch globales Kürzel noch
  automatische Annahme halten den ersten Anrufer; das tut nur ein
  ausdrücklicher Druck auf «Annehmen und halten» oder «Makeln».
- **nipp teilt das HID-Call-Control-Interface mit anderen Programmen. Jeder
  Ausgangsreport ist ein Eingriff in deren Gespräch** — Teams liest die Antwort
  des Geräts als Tastendruck und legt auf. Ob einer hinausgeht, entscheidet
  genau eine Stelle: `HeadsetSignalGate.Erlaubt` (ADR-028 Nachtrag 4,
  ADR-068) — **auch der aufräumende Abschlussbericht** (am 14.09.2026 beendete
  er beim Ablehnen ein Teams-Meeting). Verschwiegene Berichte werden nicht
  zurückgenommen — daran hängt `jeGemeldet`.
- **Ob ein anderes Programm das Gerät hält, sagt die Audio-Sitzung, nicht der
  Gabelzustand** (ADR-068). `HookWatch.Fremdbelegung` erkennt nur einen
  fremden **Anruf**; in einem Teams-**Meeting** meldet das Jabra «aufgelegt».
  `AudioSessionWatch` fragt, ob ein fremder Prozess eine aktive Sitzung hält —
  **im Zweifel frei** (ein Fehler an der Audio-Schnittstelle darf kein Headset
  ohne Lampen bedeuten). **Das eigene Gespräch schlägt die Fremdbelegung**;
  ein klingelnder Anruf ist noch keine Entscheidung.
- Die Log-Klasse der Windows-Integration heisst **`WindowsIntegrationLog`**
  (`WindowsIntegration.cs`, `GlobalHotkeyService.cs`), **nicht
  `IntegrationLog`**. Die Integrationsplattform hat sechs Log-Klassen in
  `Integrations/IntegrationLogs.cs`: `CallerContextLog`, `CardLog`,
  `CardDesignerLog`, `CatalogLog`, `ConnectorLog`, `ContactSearchLog`. Eine
  Klasse namens `IntegrationLog` gibt es nicht.
- **Der Zustand des Karten-Designers liegt im Kern:** `ViewModels/CardDraft.cs`
  und `ViewModels/CardDesignerViewModel.cs`. `Nipp.App` hat kein Testprojekt;
  `CardDesignerWindow` zeichnet und ruft.
- **Welcher Feldname was bedeutet, entscheidet genau eine Stelle:**
  `Cards/FieldCatalog.cs`. Keine Feldliste in einem Empfänger (Toast, Karte,
  Vorschlagsliste) — ADR-032. `docs/integrations/feldnamen.md` wird daraus
  erzeugt; zwei Tests halten beides zusammen.
- **Wie ein Zustand heisst, entscheidet genau eine Stelle:**
  `ViewModels/CallStateCatalog.cs` und `ViewModels/AccountStateCatalog.cs`
  (ADR-044). **«Anmeldung» statt «Registrierung», «Gegenseite» statt
  «Gegenstelle»**; die technischen Wörter bleiben im Protokoll.
  `StateCatalogTests` hält es fest.
- **Auf der Einstellungsseite gibt es keinen «Speichern»-Knopf** (ADR-045).
  Jede Änderung wirkt sofort; Freitext- und Zahlenfelder beim Verlassen
  (`ApplyEdits`, gerufen aus **`FocusManager.LostFocus`** — **nicht
  `LosingFocus`**, denn `TextBox` und `NumberBox` übertragen ihren Inhalt erst
  mit `LostFocus`; A1-7). Eine Eigenschaft *mit* Setter, die nichts einstellt,
  kommt in `NurAnzeige`, ein Freitextfeld in `ErstBeimVerlassen` — **Sperrliste,
  keine Erlaubnisliste** (ein Vergessen kostet eine Schreiboperation, keinen
  Datenverlust). Eine Eigenschaft **ohne** öffentlichen Setter speichert gar
  nicht; `OhneSetter` liest das aus dem Typ (A1-22: 727 Schreibvorgänge an
  einem Tag mit wackelnder Anmeldung). `SettingsSaveModelTests` prüft beides
  per Reflexion. **Für die neun Felder der Sperrliste ist `ApplyEdits` der
  einzige Weg auf die Platte** — die Tests prüfen nicht, dass ein Wert
  ankommt: **wer hier ändert, misst am laufenden Programm nach.**
  **Die Einstellungsseite lädt fremde Änderungen nach**
  (`SettingsViewModel.ReloadIfChangedElsewhere`, beim Anzeigen und bei
  `SettingsService.Changed`, über `DispatcherQueue.Post`) — das
  Singleton-ViewModel schriebe sonst seinen veralteten Stand zurück
  (ADR-086); eigene Speichervorgänge erkennt es am Stand.
- **Zwei Zeitgrenzen auf dieselbe Dauer heben sich auf** (A1-8).
  `ContactSearchService.AskAsync` und `IntegrationHttpClient` machen beide aus
  `Traits.Timeout` eine eigene `CancellationTokenSource`; löst die äussere
  zuerst aus, sieht es unten wie «von aussen abgebrochen» aus und schweigt.
  **Aufgelöst an der unteren Stelle:** der HTTP-Zugang prüft beim Abbruch
  zuerst, ob **seine eigene** Zeitgrenze ausgelöst hat. **Die obere grosszügiger
  zu machen war der falsche Griff** (ohne eigene Zeitgrenze ist sie die
  einzige). Beide Stellen tragen denselben Kommentar.
- **Der Name des Infobereich-Symbols ist der erste ToolTip nach `Create()`**
  (A1-2): der Text beim Anlegen trägt den Namen («nipp») und wird nicht
  überschrieben; `UpdateToolTip` führt nur den Zustand.
- **Wer in WinUI auf einen Zustand wartet, hängt sich an das Ereignis, das ihn
  meldet, nicht an den nächsten Tick** (A1-6, A1-10): bei einem nie
  aufgeklappten `Expander` das `Loaded` des Inhalts. Wer eine Ansicht neu
  baut, setzt den Fokus danach selbst.
- **Eine Farbe aus `Resource(...)` ist eine Momentaufnahme des Themas**
  (A1-11): **erben oder binden, nicht setzen.**
- **Wo der Fokus liegt, sagt nicht, womit gedrückt wurde** (ADR-044 Nachtrag,
  A1-12): Windows setzt den Fokus beim Mausklick vor `Click`. Die Herkunft
  sagt **`Button.FocusState`** an der Taste (`Keyboard` gegen `Pointer`),
  weitergegeben als `KeypadPress`.
- **Eine Zustandsfarbe eines Bedienelements entsteht im Inhalt, nicht über
  WinUI-Ressourcenschlüssel** (ADR-067): überschriebene Schlüssel in
  `Button.Resources` beendeten nipp siebenmal beim Überfahren des
  Auflegen-Knopfes (`0xc000027b`, `combase.dll`, **keine `crash.txt`**).
  Der Knopf ist durchsichtig, die Farbe trägt ein Rahmen darin, die
  Rückmeldung macht dessen Deckkraft. **Ein Absturz ohne `crash.txt` ist der
  Hinweis auf einen WinRT-Rahmen** — gesucht wird im Ereignisprotokoll
  (Modulname, Ausnahmecode).
- **Ein Statuston färbt Schrift und Rand, nie die Fläche** (ADR-044; als Fläche
  stand Text mit rund 1,4:1 auf `#FCE100`). **Dasselbe für jede Akzentfläche mit
  Text**, auch die Auswahlfarbe einer Liste: ein zweiter Text darauf bekommt
  einen eigenen Pinsel, der mitschaltet (A1-11: 1,16:1 gemessen).
- **Der Detailbereich der Kontakte steht an einer Stelle — in der Zeile**, für
  alle drei Listen gleich (ADR-048). Nicht der Ort zählte, sondern dass es einer
  ist. `x:Load` hält ihn aus den 137 Outlook-Zeilen heraus.
- **Ob eine Eingabe gewählt werden kann, entscheidet genau eine Stelle:**
  `NumberNormalizer.IsDialable` (ADR-049, ADR-051) — die Gegenfrage zu
  `Normalize`. Seit ADR-046 ist das Nummernfeld auch das Suchfeld, und dieselbe
  Antwort trägt zwei Wirkungen: was die Eingabetaste tut und welche Liste
  steht. Keine dritte Stelle für «ist das eine Nummer?».
- **Ein systemweites Kürzel hat genau eine Bedeutung je Rolle:**
  `HeadsetPolicy.Interpret` für Annehmen und Auflegen, `App.HandleMuteHotkey`
  fürs Stummschalten (ADR-050). `GlobalHotkeyService` trägt eine `HotkeyRole`
  je Registrierung und **entscheidet nichts**; die Warnung «belegt» kommt
  einmal je Sitzung, Rolle und Kürzel.
- **Wie breit das Fenster ist, entscheidet genau eine Stelle:**
  `ShellViewModel.ApplyWidth` (ADR-047, §23) — Schwelle **960**, Hysterese
  **40**, **beide für die Breite der Seite, nicht des Fensters**: am 13.09.2026
  gemessen kippt es ins breite Layout zwischen **974 und 980** Fensterbreite,
  zurück zwischen **935 und 930**. Wer das Fenster auf 960 zieht, sieht das
  schmale Layout und meldet einen Fehlschlag, der keiner ist. Breit ist die
  linke Spalte **fest 480** (ADR-052; zwei Sternspalten mit Höchstbreiten
  verschenken den Restplatz). `ApplyLayout` zeichnet nur, `ApplyWidth`
  entscheidet; kein `AdaptiveTrigger`.
- **Wo ein laufendes Gespräch steht, entscheidet genau eine Stelle:**
  `ShellPage.ApplyCallView` — aus `IsWide` und `HasActiveCall`. **Breit** steht
  es in der linken Spalte (`CallFrame` nimmt dieselbe `ActiveCallPage`),
  rechts bleiben die Nebenstellen anklickbar; **schmal** navigiert `MainWindow`
  auf die ganze Seite. **`MainWindow` liest das Layout** (`IstBreit()`), es
  entscheidet es nicht. Wird das Fenster **während** eines Gesprächs schmal,
  navigiert `ApplyCallView` selbst. Zwei Dinge bleiben stehen: die
  Meldungszeile (`MessagePanel`, Ablehnung nach §8.2) und der Hinweis auf ein
  gewechseltes Audiogerät. Die übrige linke Spalte wird **über die Spalte**
  ausgeblendet, nicht über eine Namensliste. Plan:
  `docs/plans/SHELL-IM-GESPRAECH-PLAN.md`.
- **Wie der Gesprächspartner heisst, entscheidet genau eine Stelle:**
  `Integrations/Context/CallPartyResolver.cs` (ADR-043): `NameOf` gibt einen
  Namen oder nichts (**nie eine Nummer**), `Describe` gibt immer etwas (**nie
  leer**). Richtungsneutral; `Nipp.App` trägt kein Auflösungswissen, `CallInfo`
  hat kein `DisplayLabel`.
- **Gruppe und Reihenfolge der Team-Kontakte werden zusammen geschrieben:**
  `TeamOrder.ApplyLayout` (ADR-042), es endet mit `TeamGroups.Normalize`. Die
  Kennung einer Nebenstelle (`TeamContactSource.IdOf`) hängt am **Inhalt**,
  nie am Platz; `IdsOf` bildet den Zähler.
- **Der Ziehvorgang gehört uns, nicht WinUI** (ADR-065): `ShellPage` merkt sich
  das Drücken und startet nach acht Pixeln `StartDragAsync` am Element der
  Vorlage — darunter bleibt es ein Klick. Der eingebaute Weg endet mit
  gruppierter `CollectionViewSource` immer mit `None`, im Kachelraster startet
  er nicht. Die Zeigerereignisse hängen über `AddHandler(…,
  handledEventsToo: true)` an der Liste.
- **Die Vorschau ist der Auftrag, das Ablegeziel ist die Liste** (ADR-066):
  beim Überfahren wird die Zeile **wirklich** umgehängt (`TeamDragPreview`),
  beim Loslassen geschrieben, was dasteht (`ApplyTeamLayout()`) — keine zweite
  Rechnung fürs Zeichnen. **`AllowDrop` an `TeamList` und `TeamTiles`, nicht an
  der Zeile**; der **Gruppenkopf** bleibt ein eigenes Ziel (leere Gruppe). Ein
  Vorschauschritt braucht eine Zeigerbewegung (`VorschauSchwelle`).
  `ContactRow.DragOpacity` ist **an der Zeile gebunden, nie am Container
  gesetzt** (Virtualisierung). `TeamLayout.Move` bleibt für das Kontextmenü.
- **`using Velopack` steht nur unter `Services/Updates/` und in
  `Nipp.App/Program.cs`** (ADR-039, `UpdateBoundaryTests`); `UpdateService`
  kennt keinen Velopack-Typ.
- **Der Einstiegspunkt ist `Nipp.App/Program.cs`** (`DISABLE_XAML_GENERATED_MAIN`);
  `VelopackApp.Build().Run()` muss vor jeder WinUI-Initialisierung laufen,
  **nichts Wartendes davor**. Die Startlogik bleibt
  `XamlGeneratedProgram.XamlGeneratedMain()`.
- **Der Startanlass hat zwei Haken, und einer allein genügt nicht:**
  `OnFirstRun` (nach **Installation**) und `OnRestarted` (nach **Update**)
  setzen nur `Program.Anlass`; `App` zeigt die Sprechblase, sobald das Symbol
  steht. Wer nur den ersten setzt, schweigt nach jedem Update.
- **Ein Update läuft still, und dass nipp sich beendet, ist nipps Aufgabe.**
  `ApplyUpdatesAndRestart` bringt ein Fortschrittsfenster mit OK-Knopf mit, der
  die Installation abbricht — deshalb `WaitExitThenApplyUpdates(…, silent: true,
  restart: true)`. Herbeigeführt über `UpdateService.RestartRequested`, das
  `App` in die eigene Abmeldung führt (offene DLLs lassen jedes Update
  scheitern).
- **Eine Anbietervorlage ist genau eine Datei, und der Leser lehnt ab**
  (ADR-040). Mitgeliefert nur `Catalog/templates/custom-rest.json`; alles andere
  über «API-Anbieter importieren» unter `%APPDATA%\nipp\connectors`. Ein Wert,
  der wie ein Geheimnis aussieht, ist ein Ablehnungsgrund; `Enabled` wird beim
  Lesen auf `false` normalisiert.
- **Die Namen der beiden bv2-eigenen Systeme stehen nicht im Repo**
  (`PublicRepositoryTests`). Wer eine Erfahrung aufschreibt, nennt die **Art**
  des Systems («das CRM», «das Gesprächsjournal») und die Beispielkennung
  (`crm`, `journal`). Dasselbe gilt für `pbx.example.ch` — der Hostname der
  Anlage gehört nicht ins Repo.

## Wo gearbeitet wird

Das Repo ist **öffentlich**: `github.com/bv2-GmbH/nipp-softphone`, Zweig `main`,
lokal als `origin`. Das alte private Repo `bv2-GmbH/nipp` ist **archiviert**
(volle Historie der ersten 181 Commits, Brücke 0.9.5); ein frischer Klon hat es
nicht und braucht es nicht (ADR-083). **Der öffentliche Zweig hat eine
eigene, frische Historie** (erster Commit `c4da665`) — keine Verbindung zu
`review-umsetzung` und `main-archiv-06-09`, den alten Linien.

**`PublicRepositoryTests` ist die letzte Kontrolle vor der Öffentlichkeit**
(in der CI seit 17.09.2026, ADR-069). Trotzdem vor jedem Push
`.\build.ps1 test Nipp.sln` — ein Systemname, der erst auf GitHub auffällt,
steht dort schon. **Wer über die verbotenen Muster schreibt** (ADR, Plan,
zitierte Protokollzeile), **setzt sie zusammen, statt sie auszuschreiben.**

## Befehle

- Bauen: `.\build.ps1 build Nipp.sln -c Debug` — **prüfen Compiler und Tests,
  erzeugt aber keine startbare App.** Wer nipp danach startet, sieht es sofort
  sterben (`REGDB_E_CLASSNOTREG` im Ereignisprotokoll, **keine Zeile im
  eigenen Protokoll**; der Fehler fällt im Modul-Initialisierer des Windows App
  SDK). **Zum Starten gehört der unpackaged Build:**

      .\build.ps1 --% build src\Nipp.App -c Debug -p:WindowsPackageType=None -t:Rebuild

  **Beides gehört dazu**: ohne `-t:Rebuild` warnt `build.ps1`, und die App
  stirbt trotzdem. Details: docs/packaging.md.
- Tests: `.\build.ps1 test Nipp.sln`
- Formatieren: **nur die eigenen Dateien** — `dotnet format --include <pfad> ...`.
  Auf der ganzen Projektmappe zieht es in `SipService.cs` einen `using`-Alias
  über den erklärenden Kommentar und entfernt BOMs in sechzig Dateien.
- **Kein `python -` und kein anderer Befehl, der auf stdin wartet, im
  Bash-Werkzeug**: am 04.12.2026 hing so ein Aufruf, und das Stoppen der Shell
  beendete den Kindprozess nicht (28 Minuten Last). Nach einem gestoppten
  Befehl mit `Get-Process` nachsehen.
- **In PowerShell gibt `git commit -F -` mit einem Here-String die Nachricht
  nicht weiter** (git hält sie für einen Pfad): Nachricht in eine Datei
  schreiben und `-F <datei>`.
- **Ein Release veröffentlichen geht über den Workflow** (seit 0.9.17):
  `VersionPrefix` in `Directory.Build.props` ziehen, committen, pushen, dann
  `gh workflow run release.yml -R bv2-GmbH/nipp-softphone -f version=<x.y.z>
  -f channel=stable` und mit `gh run watch` verfolgen. Der Workflow testet,
  baut, holt den Vorgänger fürs Delta, taggt und lädt hoch (eigenes
  `GITHUB_TOKEN`, kein PAT).
- Setup lokal bauen: `.\build\Release-Nipp.ps1 -Version <x.y.z> -Channel stable`
  (Velopack, ADR-038; `-Publish` nach GitHub, `-UploadRepo` wählt das Ziel und
  steht auf dem öffentlichen Repo). **Die Nummer wird gesetzt, nicht
  abgeschrieben** — `git tag` sagt, was zuletzt draussen ist. Details:
  docs/updates.md. **Ein Fix am Update-Pfad liefert sich nie selbst aus:** den
  Vorgang führt die **laufende** Fassung aus, die Wirkung zeigt sich erst beim
  übernächsten Schritt; was das **Setup** betrifft, sieht nur, wer den Installer
  startet (`docs/plans/RELEASE-PLAN.md`).
  **`-SkipBuild` überspringt nur den Publish, nicht das Paketieren:** `vpk pack`
  bricht ab, sobald im Ausgabeverzeichnis ein Release dieser Version liegt
  (*«There is a release in channel win-stable which is equal or greater…»*).
  Ein fertiges Paket nur **hochladen**: direkt `vpk upload github` mit den
  Argumenten des Skripts (Repo-Adresse, Kanal, `--outputDir dist\releases`,
  `--tag`, `--releaseName`, `--publish`) und **mit dem x64-Host**
  (`C:\Program Files\dotnet\x64\`), nie mit dem `dotnet` im PATH. **Der
  hochgeladene Feed ist absichtlich klein** (`releases.<kanal>.json` trägt nur
  die Assets **dieses** Releases, rund 500 Bytes) — seit 0.9.6 so.
- **Gespräche auswerten: `.\tools\Zeige-Gespraeche.ps1`** (`-Tage 7`,
  `-NurAuffaellige`, `-AlsObjekte` für die Pipeline). Einstieg bei jeder
  Meldung über Sprachqualität, **vor** dem Rohprotokoll. Spalten: **`ProMin`**
  (vergleicht Gespräche; nur bei gleichem **`AusHz`**), **`Hoerbar`** (ADR-080),
  `PufVoll`, `FlussVerw`, `TickAufw` (offen, L4), `MOSmin`, `Verlust%`, `Echo`.
  Ein `?` heisst «altes Protokoll». Findet es nichts: zu alte Protokolle, nicht
  telefoniert, oder der Meldungstext in `TelephonyLog.CallReport` hat sich
  geändert — das Skript sagt es selbst.
- **Anmeldelücken messen: `.\tools\Zeige-Anmeldeluecken.ps1`** (`-Tage`,
  `-AlsObjekte`) — Minuten **ohne** `Registered` je Tag und Konto. Gemessen
  (14 Tage): 197 Lücken, **Median 0,08 s**; die Entprellung bleibt deshalb bei
  zwei Sekunden, und wer sie anfasst, misst zuerst. Eine am Dateiende offene
  Lücke steht als «mindestens» da.
- Oberfläche maschinell prüfen: `. .\tools\Test-Ui.ps1` — UIA-Baum
  (`Get-NippTree`), `Invoke-NippElement`, `Test-NippAccessibleNames`;
  `Get-NippWindow -Titel` für ein zweites Fenster, `Set-NippWindowSize`
  (logische Breite), `Get-NippSkalierung` (hier 150 %; **Rechtecke physisch,
  Matrix logisch**); die echte Maus: `Invoke-NippKlick`, `Invoke-NippZug`,
  `Invoke-NippRad`, `Show-NippElement`. Drei Dinge müssen stimmen, sonst geht
  ein Klick still ins Leere: **DPI-bewusster Prozess, nipp im Vordergrund,
  Eingabe über `SendInput`** — im Werkzeug erledigt, begründet in
  `docs/lehren.md`. **Team-Zeilen ziehen nur im Umsortier-Modus.**
  **`Set-NippText` schreibt über `ValuePattern`** (klemmt einen Wert ausserhalb
  des Bereichs auf das Maximum **und übernimmt ihn** — misst das Bedienelement,
  nicht die Regel) **und in die echten Einstellungen** — vorher sichern.
  **Nach einer Eingabe eine Sekunde warten, bevor die Datei gelesen wird.**
- **nipp beenden, dann die Datei schreiben, dann starten** — in dieser
  Reihenfolge: nipp schreibt `settings.json` beim Beenden vollständig zurück.
  Sauber beendet wird über das Infobereich-Menü (nicht `Stop-Process`); das
  Symbol ist über UI Automation erreichbar (`Shell_TrayWnd`, Button
  `nipp angemeldet`), sein Name trägt den **Zustand**, ein
  `-like 'nipp*'` erwischt zuerst das angeheftete Taskleistensymbol. **Dafür
  gibt es ein Skript:** `..\nipp-testaufbauten\Beende-Nipp.ps1` — es kennt die
  zwei Fallen: das Symbol kann im **Überlauf** liegen
  (`TopLevelWindowForOverflowXamlIsland`, erst bei offenem Überlauf), und der
  Rechtsklick braucht `SendInput`.
- **Wer ein Provisionierungsprofil einspielt, sichert die Geheimnisdatei mit**
  (A1-9): ein Profil mit `<accounts>` **ersetzt die Kontenliste und nimmt die
  Passwörter mit**; `settings.json` zurückzuspielen holt sie nicht zurück
  («Zugangsdaten abgelehnt»). Die Datei liegt neben `history.db` unter
  `%LOCALAPPDATA%\bv2\nipp`. `Sichern-Und-Zuruecksetzen.ps1` im Aufbau sichert
  sie mit, und nipp nennt ein fehlendes Passwort selbst.
- **Die Aufbauten für den Gerätetag liegen neben dem Repo:**
  `C:\dev_claude\nipp-testaufbauten\` — Provisionierungsserver mit fünf
  Profilen, lokale REST-Attrappe (schnell, langsam, tot), Sicherungen. Jeder
  Aufbau hat eine `LIESMICH.md`. **Vor dem Neubauen dort nachsehen.**
- MSIX (nicht ausgeliefert, wartet auf T110 und AP9.2): docs/packaging.md

Nie ein blankes `dotnet build` — siehe «Bauen auf dieser Maschine».

## Regeln

- Nullable ein, Warnungen sind Fehler.
- Benutzertexte auf Hochdeutsch (ss statt ß), **mit Umlauten** (ADR-045). Sie
  stehen in **XAML und C#**; eine `Strings/de-CH.resw` gibt es nicht (ADR-021).
  Kein Paragrafenverweis, keine ADR-Nummer, kein Repo-Pfad, kein Methodenname,
  kein .NET-Typname, kein nackter HTTP-Code als ganze Aussage, und jede Meldung
  sagt, was zu tun ist; ein Rohtext darf bleiben, aber hinter einem eigenen
  Satz (`UserMessage.WithCause`). In Kommentaren sind `ae`/`oe`/`ue` Absicht.
- **In der Oberfläche gilt `«…»`**, nicht `„…"` (W1.6): das deutsche Paar
  schliesst mit einem geraden `"` und beendet ein C#-Literal wie ein
  XAML-Attribut. In Kommentaren und Markdown bleibt `„…"` richtig.
  **`UserTextTests` erzwingt beides** über den sichtbaren Text; Protokollvorlagen
  und Ausnahmen für Programmierfehler sind ausgenommen.
- Kein Feature ohne Auftrag aus NIPP-BUILD.md. Abweichungen als ADR in
  docs/decisions.md.
- Nie gegen Kundentenants testen — nur der Test-Trunk.
- **Eine einzige Fehlanmeldung sperrt die Adresse** (T267): fail2ban auf der
  Asterisk greift sofort; danach meldet nipp «Server nicht erreichbar», und die
  Sperre muss **auf der Anlage** aufgehoben werden. Mit falschen Zugangsdaten
  nur am Ende eines Gerätetags prüfen, den Zugang zur Anlage bereit.
- **Keine Rufnummer, kein Name, kein Suchtext und kein Antwortinhalt ins
  Protokoll** (§21.2, ADR-022). Nummern werden maskiert (`LogMasking`), das
  Diagnosepaket nimmt sie gefiltert mit; `PrivacyLogTests` prüft die
  Platzhalternamen. **Auch der SDK-Trace** (ADR-022 Nachtrag): `LogMasking.SipLine`
  läuft über jede SDK-Zeile; ein **rein numerischer** Benutzerteil wird immer
  maskiert, auch dreistellig, eine Kontokennung wie `151bv2` bleibt lesbar.
- **Ein erwarteter Fehlschlag wird einmal je Sitzung gemeldet**
  (`QuietFailures`, W1.7): eine stille Rückgabe ohne Protokollzeile ist die
  Lücke, die dieses Projekt zweimal bezahlt hat; jede Zeile bei jedem
  Pump-Durchlauf wäre Rauschen.
- **`SettingsService` protokolliert auf `Information`, welche Felder sich
  geändert haben und über welchen Weg** (`Save`, `SaveFromProfile`,
  `SaveViewState`) — Pfade, nie Werte (§21.2); der Applier schreibt bei jedem
  Anwenden Echo-, Rausch- und AGC-Zustand (ADR-086).
- **Eine neue Farbe in `Tokens.xaml` braucht eine Einordnung** in
  `ThemedBrushTests.Schwellen`: Schrift (4,5:1), Bedienelement (3:1) oder Fläche
  (nicht gemessen). Ohne Eintrag ist der Test rot.
- **Ein Kommentar, der eine Ursache behauptet, nennt die Messung** (W2.7,
  A8). **Wer nicht gemessen hat, schreibt «vermutlich» hin — oder misst.**
  Ein ADR ist keine Messung, und **ein Test, der eine Annahme festhält, macht
  sie nicht wahr, er schützt sie.** **Eine Messung, die nichts findet, ist erst
  dann ein Befund, wenn eine zweite zeigt, dass sie etwas hätte finden können**
  (eine Wartezeit, die beim schnellsten Weg reicht, reicht beim langsamsten
  nicht). **Ein erklärter Mangel wird nicht mehr gesucht** — in einen
  Hinweissatz gehört, was gemessen ist, und sonst nichts. Die sieben Fälle
  (ADR-042, ADR-075, ADR-006 Punkt 2, Velopack-Stub und Bria, `GroupStyle.Panel`,
  Early Media): `docs/lehren.md`, «Bauen, Tests und Werkzeug».
- **Eine gemessene Zahl kann richtig sein und die falsche Frage beantworten**
  (`docs/plans/AUDIOQUALITAET-PLAN.md`): 77 bis 87 % für den Rauschfilter ist
  der Anteil **an der Filterkette**; sein **Mittel** lag bei 0,7 bis 0,9 ms von
  10 ms. **Wer eine Zahl zitiert, sagt dazu, worauf sie sich bezieht** — Mittel
  und Maximum beantworten nie dieselbe Frage.
- **Was an ein System weitergereicht wird, das darauf handelt, wird vorher
  verglichen** (ADR-060, ADR-086). Eine Meldung an `Core.NetworkReachable` ist
  ein Auftrag (sie kostet eine Neuregistrierung), ein `Changed` der
  Einstellungen auch (vier Empfänger). Geprüft wird an **einer** Stelle, ob sich
  etwas geändert hat: `ConnectivityMonitor.Signatur` (Erreichbarkeit **und**
  lokale Adressen) und `SettingsService.Write` (der Text, der auf die Platte
  ginge). **Ebenso der `SettingsApplier`: Netz, Zertifikate und NAT setzt er
  nur bei Änderung** (`NetworkApplyGate`; vorher baute jedes Speichern die
  SIP-Kanäle ab — 21 von 21 am 04.12.2026 —, was eine Neuanmeldung samt
  Neuabo aller Lampen kostete; der auslösende Setter ist ungemessen).
  **Die Gegenprobe ist die wichtigere Hälfte** — eine zu grobe Bremse
  verschluckt den echten Netzwechsel.
- **Wer eine Fähigkeit entfernt, streicht ihre Testzeilen im selben Commit**
  (ADR-062: Mailbox-Reiter). Eine gestrichene Zeile trägt `~~…~~`, den Grund und
  die Zeile, die sie ersetzt.
- **Wer in einem Plan eine Prüfzeile formuliert, trägt sie im selben Commit in
  `docs/test-matrix.md` ein.** Ein Plan begründet eine Zeile; die Matrix ist
  die Stelle, an der sie **steht** (am 17.09.2026 fehlten vierzehn, T312 galt
  im Plan als bestanden).
- **Eine Zahl in einer Testzeile nennt die Grösse, die sie meint:** Fenster
  oder Seite (siehe 960/40), logisch oder physisch (hier 150 %).
- **Abstände stehen als Name da, nicht als Zahl** (ADR-058): `NippGapHair` (1),
  `NippGapSmall` (3), `NippGapMedium` (6), `NippGapLarge` (8),
  `NippGapSection` (12); `SpacingTokenTests` erzwingt kein Literal und genau
  diese fünf Stufen. Eckradien aus `ControlCornerRadius` und
  `OverlayCornerRadius`.

## SDK beschaffen (nach einem frischen Klon nötig)

Das Linphone SDK liegt **nicht im Repo** (299 MB, gitignoriert). Der
GitLab-NuGet-Feed ist unzuverlässig (ADR-005); deshalb das Prebuilt-ZIP **aus
dem eigenen Abhängigkeits-Repo** (ADR-069):

    https://github.com/bv2-GmbH/nipp-build-deps/releases/download/linphone-sdk-5.5.18/linphone-sdk-win64-5.5.18.zip
    -> nach sdk/ herunterladen, nach sdk/extracted/ entpacken

**Warum nicht von `download.linphone.org`:** dort lag ab 07.09.2026 unter
derselben Adresse und Versionsnummer **eine andere Datei** (198 342 Bytes
mehr), und jeder CI-Lauf brach an der Prüfsumme ab. **Die Prüfsumme
nachzuziehen wäre falsch gewesen** — sie ist die Kontrolle dagegen, dass ein
unbesehen verändertes SDK in den Build kommt. Das geprüfte ZIP liegt jetzt
unverändert unter eigener Kontrolle.

**Beim nächsten SDK-Wechsel** wird die neue Fassung erst geholt, angesehen und
gegen die alte verglichen; dann liegt sie im Abhängigkeits-Repo, und erst dann
wandern Version, Adresse und Prüfsumme in `ci.yml`, `release.yml` und
`docs/sdk-setup.md` — **drei Stellen, zusammen gepflegt.** **Und dabei
`SdkStoerungTests` laufen lassen** und die Zeilen gegen eine frische
Protokolldatei halten (siehe Störungszählung oben).

SHA256 und Layout in docs/sdk-setup.md. Der Wrapper unter
`sdk/extracted/linphone-sdk/win64/share/linphonecs/LinphoneWrapper.cs` ist die
einzige Wahrheit über die API; Abweichungen von der Spezifikation stehen in
docs/sdk-api-notes.md.

## Bauen auf dieser Maschine

**Die Versionsnummer wird beim Release gezogen** — `VersionPrefix` in
`Directory.Build.props` und `Release-Nipp.ps1 -Version` tragen dieselbe Zahl.

**Windows steht hier auf 150 %.** Der Bildschirm ist physisch 2880 × 1800,
logisch 1920 × 1200; XAML rechnet logisch. **Jede Zahl in `docs/test-matrix.md`
ist logisch gemeint** (830 physische Pixel sind 553 logische).

Auf der ARM64-Maschine liegt das x64-SDK unter `C:\Program Files\dotnet\x64`
und ist vom `dotnet` im PATH **nicht** sichtbar; auf der x64-Maschine unter
`C:\Program Files\dotnet`. Immer `.\build.ps1 <args>`, nie ein blankes
`dotnet` — das Skript löst den richtigen Host auf.

**Auf der x64-Maschine** (nachgesehen am 04.12.2026): `dotnet`, `gh` und
Python 3.12 **mit Pillow** (für `tools\Build-Icons.py`) liegen im PATH der
Bash-Shell. **Eine Git-Identität ist dort nicht eingerichtet:** ein Commit
scheitert mit *Author identity unknown*, solange er nicht
`git -c user.name=… -c user.email=…` mitbekommt. **Ein `!` im Prompt läuft in
Bash, nicht in PowerShell** — ein PowerShell-Befehl dort bricht beim Einlesen
ab und tut nichts. Und `powershell -Command .\build.ps1` aus Bash scheitert an
der Ausführungsrichtlinie; das PowerShell-Werkzeug kann es.

**Argumente mit `-p:` oder `-t:` brauchen den Stopp-Parser `--%`** (sonst
*parameter name 'p' is ambiguous*):

    .\build.ps1 --% build src\Nipp.App -c Debug -p:WindowsPackageType=None -t:Rebuild

**Läuft nipp gerade, scheitert der Build** am gesperrten `Nipp.Core.dll`
(MSB3027). Erst beenden — über das Infobereich-Symbol, nicht das Fensterkreuz
(Schliessen beendet nicht, §10). **Beendet sich nipp scheinbar nicht**, ist der
Prozess **`Nipp.App`** (nicht `nipp`) im **Task-Manager** zu prüfen; ein
Prozess mit offenen DLLs lässt jedes Update scheitern.

## Zweite Arbeitslinie: Integrationsplattform (§21)

Eine **generische** Anbindung an CRM, ERP, Ticketing und beliebige REST-APIs
für Anruferkontext und Kontaktsuche. Auftrag: NIPP-BUILD.md §21 (Rev. 6) und
**§21.6** (Rev. 8). Phasen und Zielarchitektur: `docs/plans/INTEGRATION-PLAN.md`;
Einrichtung und Karten: `docs/plans/EINRICHTUNG-PLAN.md`; Entscheidungen:
ADR-015 bis ADR-017, ADR-032 bis ADR-037, **ADR-040**. Gebaut unter
`Services/Integrations/`; **was davon steht, sagt `docs/stand.md`.** Die
Vorlagen der beiden bv2-eigenen Quellen liegen als importierbare Dateien im
privaten Vorlagen-Repo; ohne sie steht im Katalog nur «Eigene REST-API».

**Die drei Regeln, die über allem stehen:**

- **Telefonieren hängt von keiner Integration ab.** Fällt jedes externe System
  aus, klingelt und wählt nipp unverändert.
- **Nichts Blockierendes im SDK-Callback.** Ein Lookup wird im Ereignis
  angestossen, nie erwartet; die Gesprächsansicht erscheint sofort.
- **Kein Cache auf der Platte.** Personenbezogene Daten fremder Systeme bleiben
  im Arbeitsspeicher — auch die Testdaten der Kartenvorschau; deshalb bringt
  jede Vorlage eine **erfundene** Beispielantwort mit.

**Zur Suche:** `OutlookContactSource` ist unangetastet; die Migration ist ein
Adapter (`LocalSnapshotSearchProvider`), der aus dem `ContactStore` liest —
Outlook wird nicht je Tastendruck über COM gefragt. Das Suchfeld erscheint nur,
wenn eine Quelle über das Netz sucht (ADR-014).

**Outlook-Kontakte: es bleibt bei COM, und auf dem neuen Outlook fehlen sie
deshalb.** Das **neue** Outlook (`olk.exe`) bietet kein COM — der Weg aus §8.4
ist dort nicht kaputt, sondern nicht vorhanden (die Entwicklungsmaschine hat es).
Entschieden (**ADR-018**, §22.4): Microsoft Graph **zurückgestellt**, weil die
Entra-App-Registrierung einen Administrator bindet und Wochen dauert; nipp nennt
in der Oberfläche den Grund, statt eine leere Liste zu zeigen. **Wieder
aufgemacht wird die Frage**, sobald der erste Arbeitsplatz ausserhalb der
Entwicklung auf das neue Outlook wechselt und Kontakte vermisst — Antwort
vorbereitet: Graph über die Integrationsplattform, Registrierung sofort
anstossen. ADR-009 bleibt in der Wahl gültig, seine Begründung ersetzt ADR-018.

## Umgebungsvorbehalt

Das Produkt ist **x64 only**; entwickelt wird auf **zwei Maschinen**: der
**ARM64-Maschine** (x64 nur emuliert; ADR-001, bewusst getragenes Risiko) und
einer **echten x64-Maschine seit dem 26.11.2026** — frisch aufgesetzt, mit
Microsoft Teams, **ohne SIP-Konto**; gebaut und getestet wird dort genauso,
T38-artige Messungen brauchen erst ein Konto. **Ein frischer Rechner sieht, was
ein eingerichteter verdeckt** (am 26.11.2026 dort L7, T21/T22 und T344
gemessen; Chronologie: `docs/stand.md`).

**Ungemessen bleiben bis zu einem Gespräch auf x64:** die vier
nichtfunktionalen Ziele aus §2 (AP7.8), das M1-Gate in seiner Beweiskraft, der
Jitter-Befund aus ADR-006 Punkt 3 (T38) und AP9.5 — **fällig vor der ersten
Kundenabgabe**; es fehlt nur das Konto. **Die konkrete Zeile:** ein Gespräch
führen, im Protokoll `FILTER USAGE STATISTICS` suchen und den Wert `max` von
`MSNoiseSuppressor` ablesen (hier sporadisch 77 ms bei einem 10-ms-Ticker, und
dann setzt das Audio aus). **Bleibt er auf echter Hardware unter 6 ms, war es
die Emulation** und T38 ist beantwortet. Kette: `docs/plans/AUDIOQUALITAET-PLAN.md`.

Packaged und unpackaged laufen beide (ADR-008); Voraussetzung Entwicklermodus
(AllowDevelopmentWithoutDevLicense=1), sonst scheitert die Paketregistrierung
mit 0x80073CFF. **Ausgeliefert wird unpackaged**, solange T110 offen ist —
packaged bekommt keine Toasts, und ohne Toast ist §8.6 nicht erfüllt. Details:
docs/environment.md.
