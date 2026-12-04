# Lehren, die nicht im Code stehen können

Die teuren Stellen dieses Projekts, gruppiert — was jemanden Stunden oder
Tage gekostet hat und woran man es beim nächsten Mal erkennt. Jede stand
hier schon einmal als flache Liste von vierundvierzig Punkten; was man
darin nicht findet, hilft niemandem.

**Bis zum 13.09.2026 stand das alles in `CLAUDE.md`**, zusammen mit den
Grenzen, den Befehlen und dem Stand — auf 1554 Zeilen. Eine Datei, die man
vor jeder Änderung lesen soll, muss lesbar bleiben; sie ist deshalb auf die
Regeln zusammengezogen, und was Erfahrung ist, steht hier.

Verwandte Dokumente: `docs/decisions.md` (warum etwas so entschieden wurde),
`docs/stand.md` (was zuletzt passiert ist), `CLAUDE.md` (die Regeln selbst).

---


Die teuren Stellen, gruppiert. Jede stand hier schon einmal als flache
Liste von vierundvierzig Punkten — was man darin nicht findet, hilft
niemandem.

### Telefonie: Zustände, Anrufe und das SDK

- **Eine Ausnahme aus einem SDK-Callback hat keinen Fänger.** Die Callbacks
  kommen aus `linphone_core_iterate` über einen Reverse-P/Invoke-Rahmen — der
  `try` in `SipPumpHost.OnTick` liegt **ausserhalb** davon und sieht sie nie.
  An `CallStateChanged` hingen acht Abonnenten, darunter `ContentFrame.Navigate`
  und der Schreibzugriff auf die Anrufliste; **`LinphoneException` wurde im
  ganzen `src/` nirgends gefangen**, obwohl `Pause`, `Resume`, `SendDtmf` und
  `Terminate` sie werfen. «Stumm» drücken, während die Gegenseite auflegt, war
  ein Absturz — `SipService` vergisst ein Gespräch bei `End`, also **bevor** die
  Oberfläche nachzieht, und die Knöpfe bleiben einen Wimpernschlag klickbar.
  Seit ADR-053 liegt die Grenze an drei Stellen, und `ExceptionBoundaryTests`
  hält sie.
- **Ein Ereignis, das niemand abonniert, ist kein Ereignis.**
  `OnTransferStateChanged` war nicht angemeldet, und `TransferAsync`
  protokollierte «übergeben» **vor** jeder Antwort der Anlage; der Kommentar
  daneben gab sogar zu, dass der Wrapper den Rückgabewert verschluckt. Ein 403
  auf den REFER war damit unsichtbar: kein Fehlertext, das Gespräch blieb je
  nach Anlage gehalten stehen, und im Protokoll stand Erfolg. **Wer eine
  Handlung anstösst, deren Ergebnis später kommt, protokolliert «angestossen»
  und wartet auf die Antwort.**
- **Was ein Zustand des SDK bedeutet, wird über seinen Namen entschieden**, nicht
  über den Enum-Wert (`TransferOutcomes`, `MapKnownRegistrationStatus`). Zwei
  Gründe: die Regel bleibt ohne SDK prüfbar, und ein Wert, den diese Fassung
  nicht kennt, fällt in den Zwischenfall statt in «gescheitert». Bei
  `Refreshing` hat genau das eine halbe Sekunde lang eine rote Lampe erzeugt.

- **Eine Meldung ist ein Auftrag, keine Auskunft — und zweimal am selben Tag
  dieselbe Form** (13.09.2026, ADR-060). Auf einem Arbeitsplatz mit **zwei
  aktiven Netzwegen** hielt die Anmeldung nicht: das Konto lief im Sekundentakt
  `Ok → Progress → Failed → Ok`, die Präsenz aller zehn Nebenstellen stand auf
  «offline». Der Mobilfunkadapter wechselte seine Adresse von selbst, und
  `ConnectivityMonitor` reichte **jedes** Windows-Netzereignis an das SDK weiter
  — auch wenn sich nichts geändert hatte. **Jede solche Meldung ist dort eine
  Neuregistrierung**, und die Anlage sah einen Anmeldesturm.
  **Die Entprellung fing das nicht**, und das war kein Versäumnis, sondern eine
  andere Frage: sie fasst zusammen, was in zwei Sekunden kommt — hier kam es
  über Minuten. Was fehlte, war nicht ein längeres Fenster, sondern die Frage,
  **ob sich überhaupt etwas geändert hat**.
- **Und im selben Protokoll eine Kette ohne Ende.** Alle neun Millisekunden
  derselbe Block: gespeichert, auf den Core übertragen, Kürzel angemeldet,
  Erscheinungsbild gesetzt — und wieder gespeichert. An `Changed` hängen vier
  Empfänger, und einer schrieb zurück. **248 MB Protokoll in sechs Minuten.**
  Wer die Kette auslöst, ist die falsche Frage: sie konnte entstehen, weil
  niemand geprüft hat, ob es etwas zu schreiben gibt. Diese Prüfung gehört an
  die **eine** Stelle, durch die jeder Schreibweg läuft — nicht in vier
  Empfänger, die sich daran erinnern müssten.
- **Die Gegenprobe ist bei so einer Bremse die wichtigere Hälfte.** Beim
  Wechsel WLAN → LAN bleibt «erreichbar» true, und trotzdem *muss* neu
  registriert werden: der Contact-Header trägt sonst die alte Adresse. Eine
  Bremse, die nur die Erreichbarkeit vergleicht, verschluckt genau den Fall,
  für den es den Dienst gibt. Deshalb gehören die **lokalen Adressen** in den
  Vergleich.
- **Ein Test, der aus dem falschen Grund rot ist, hat trotzdem recht.** Der
  erste Test der Schleifenbremse zählte zwei Meldungen statt einer — nicht
  wegen der Bremse, sondern weil `MarkUserChanges` die Benutzermarkierungen aus
  dem **übergebenen** Objekt nahm. Wer ein `NippSettings` speichert, das er
  einen Augenblick früher aus `Current` abgeleitet hat, bringt eine veraltete
  Liste mit und **löscht damit, was der Benutzer angefasst hat** — beim
  nächsten Start hätte das Profil wieder gewonnen (ADR-054).
- **Ein entprellter Wert ist beim Anwenden alt.** `ConnectivityMonitor` fror
  die Erreichbarkeit beim Ereignis ein und meldete sie zwei Sekunden später an
  das SDK. Beim Wechsel WLAN → LAN meldete Windows fünfzehn Ereignisse in
  neunzig Sekunden; die Meldungen stauten sich auf dem blockierten UI-Thread,
  und **die älteste kam zuletzt an** — nipp sagte dem SDK „kein Netz“, 1,7
  Sekunden nachdem das Netz wieder da war. Folge: Registrierung zweimal
  verloren, jedes Präsenz-Abo mit `481 Call/transaction does not exist`
  quittiert. **Wer entprellt, liest den Zustand im Moment des Meldens** — und
  lässt nur eine Meldung zur Zeit hinein (`SemaphoreSlim`), weil `Cancel()`
  nichts mehr ausrichtet, sobald der Aufruf schon auf dem UI-Thread wartet.
  Gemessen am 08.09.2026, geprüft in `ConnectivityMonitorTests`.
- **Zwei je für sich richtige Entscheidungen ergeben nicht automatisch ein
  richtiges Ergebnis.** ADR-044 legte den Fokus beim Klingeln auf «Annehmen» —
  richtig, denn die zeitkritischste Handlung war die am schlechtesten
  erreichbare. `MainWindow` holte das Fenster beim Klingeln nach vorn —
  nachvollziehbar, denn nipp lebt im Infobereich. **Zusammen hiess das: wer in
  einer anderen Anwendung tippte, bekam nipp vor die Nase, und die nächste
  Leertaste nahm den Anruf an.** Keine der beiden Stellen war für sich falsch,
  und keine kannte die andere. Die Spezifikation sagte es übrigens wörtlich —
  §8.6 nennt den Vordergrund beim *Klick auf Annehmen*. **Wer zwei Regeln an
  zwei Stellen setzt, prüft sie einmal gemeinsam** (ADR-049).
- **Eine Antwort, zwei Wirkungen — das ist die gute Form der Wiederverwendung.**
  Seit ADR-046 ist das Nummernfeld auch das Suchfeld, und die Frage «ist das
  überhaupt wählbar?» stellt sich zweimal: bei der Eingabetaste und bei der
  Frage, welche Liste steht. Sie steht einmal im Kern
  (`NumberNormalizer.IsDialable`, die Gegenfrage zu `Normalize`) und wird
  zweimal gelesen. **Zwei Antworten wären zwei Gelegenheiten, sie
  auseinanderlaufen zu lassen** (ADR-049, ADR-051).
- **Was nicht protokolliert wird, ist im Zweifel nicht passiert — oder doch.**
  Nach drei nicht zustande gekommenen Gesprächen liess sich nicht entscheiden,
  ob niemand gedrückt hatte oder ob der Druck verlorenging: `AcceptAsync`
  schrieb keine Zeile. Der SIP-Trace zeigt nur, was **beim SDK ankam** — genau
  die offene Frage. Jede Benutzerhandlung, die eine Zustandsänderung auslöst,
  gehört ins Protokoll, mit Kennung und ohne Nummer.
- **Nicht auf Zustandsübergänge navigieren, sondern auf die Anrufkennung.**
  Welche Zustände das SDK in welcher Reihenfolge meldet, ist für ein- und
  ausgehende Anrufe verschieden: ein eingehender wird bereits klingelnd
  angelegt, ein ausgehender läuft `Dialing → Ringing → Connected`. Eine Liste
  erlaubter Übergänge muss beide kennen — **drei Anläufe haben je eine
  Richtung vergessen**, und die Gesprächsansicht erschien mal bei eingehenden,
  mal bei ausgehenden Anrufen nicht. `MainWindow` merkt sich jetzt, welche
  Anrufe die Ansicht schon geholt haben (`_announcedCalls`); jeder holt sie
  genau einmal. Von der Reihenfolge unabhängig, und §8.2 bleibt erfüllt.
- **Eine Zustandsregel gehört an das Ereignis, nicht in die Empfänger.** Die
  Frage „beginnt hier ein Anruf zu klingeln?" stand wörtlich gleich in
  `MainWindow` und im `ToastService` — und war an beiden Stellen falsch. Ein
  eingehender Anruf war dadurch **unsichtbar**: kein Toast, und weil nipp im
  Infobereich lebt, gar kein Zeichen. Zwei Kopien einer Regel sind zwei
  Gelegenheiten, sie falsch zu haben, und eine Gelegenheit, nur die eine zu
  korrigieren. Sie steht jetzt einmal an `CallStateEventArgs` und ist prüfbar.
- **Ein neuer Anruf hat keinen Vorzustand — das muss `null` heissen.**
  `SipService.Track()` legt einen eingehenden Anruf schon mit
  `CallStatus.Incoming` an. Wird derselbe Wert als „previous" gemeldet, sieht
  jeder Empfänger, der auf den Übergang prüft, einen Anruf, der schon immer
  geklingelt hat. Der Übergang findet dann nie statt.
- **Nichts Zustandsänderndes aus einem SDK-Callback.** `Call.Accept` aus
  `OnCallStateChanged` heraus lässt das SDK sofort die nächsten Zustände
  melden, mitten im laufenden Aufruf; der äussere Rahmen schreibt danach
  seinen veralteten Zustand zurück. Vormerken und im nächsten `Pump()`
  ausführen.
- **`FriendList` nie ersetzen.** `linphone.db` hat `UNIQUE (name)` auf
  `friends_list`; ein zweites `AddFriendList` gleichen Namens wirft eine
  SEH-Ausnahme. Einmal anlegen (oder per `GetFriendListByName` übernehmen),
  dann nur `AddFriend`/`RemoveFriend`.
- **SDK-Adressen mit `AsStringUriOnly()` vergleichen**, nicht `AsString()` —
  letzteres trägt den Anzeigenamen. `SipUri.Same` normalisiert beide Seiten.
- **`RegistrationState.Refreshing` ist kein Fehler.** Nur ein ausdrücklicher
  Fehlerzustand ist einer; Unbekanntes wird protokolliert, nicht alarmiert.
- **SIP-Trace sehen:** Protokollierung auf Debug stellen, dann leitet
  `SdkLogBridge` die SDK-Meldungen samt SIP-Nachrichten ins Log.
  `tools\Test-Blf.ps1` wertet den letzten Start aus.
- **Ein blockierender Aufruf im Startpfad sieht wie ein Erfolg aus.**
  `HidD_SetOutputReport` wartet auf die Bestätigung des Geräts. Auf dem
  UI-Thread heisst das: **nipp startet nicht** — kein Fenster, keine Anmeldung,
  und die letzte Protokollzeile ist „Headset-Tasten angebunden". Sie liest sich
  wie ein abgeschlossener Schritt und ist die Stelle, an der alles stehenblieb.
  Wer einen Aufhänger sucht, schaut auf die **erste fehlende** Zeile: fehlten
  Klingelton und Kontoanmeldung, liegt es davor. Suchen und Schreiben am
  Headset laufen jetzt auf eigenen Threads.

#### Aus `CLAUDE.md` hierher, 04.12.2026 — Telefonie

- **Eine Ausnahme kommt nie in den nativen Rahmen zurück — und das Muster kann
  verdreht sein** (ADR-053, 22.09.2026). Die Callbacks des SDK kommen über einen
  Reverse-P/Invoke-Rahmen; der `try` in `SipPumpHost.OnTick` liegt **ausserhalb**
  davon. Deshalb drei Stellen (`CallbackGuard.Run`, `SipService.Sdk(…)`,
  `GuardAsync`), die `ExceptionBoundaryTests` erzwingt. Eine **vierte** wurde am
  22.09.2026 belegt: der Zugriff auf die Anrufliste (`CallHistoryStore.Guarded`).
  Dort war das Muster verdreht — die private `…Core`-Methode trug den Schutz und
  rief sich selbst, der öffentliche Weg lief ungeschützt —, und ein Klick auf
  einen verpassten Anruf bei schreibgeschützter `history.db` beendete nipp mit
  `0xc000027b`. **Ein Schutz, der an einer toten Methode hängt, sieht aus wie
  ein funktionierender:** der Compiler warnt nicht, und jeder Test auf einer
  heilen Datei bleibt grün. Öffentlich ist die Methode mit dem
  `Guarded`-Aufruf, privat die mit dem Körper; `Query` machte es seit jeher vor.
- **Was ein Dienst zu sehen bekommt, darf nicht an der Erzeugungsreihenfolge
  hängen** (24.09.2026, gemessen). `BlfService` und `ShellViewModel` hingen
  beide an `SettingsService.Changed`; der Dienst lief zuerst und zählte einen
  `ContactStore`, den erst das ViewModel über `ReloadTeam()` aktualisiert. Wer
  zuerst lief, entschied der Container — **und das stand nirgends geschrieben**.
  Folge: eine geänderte SIP-Adresse bekam ihr Lampen-Abo erst beim übernächsten
  Ereignis. Behoben über `ContactStore.TeamReloaded`: das Ereignis meldet nicht,
  dass jemand gespeichert hat, sondern dass die Daten stehen.
- **Ein Konto, das niemand mehr kannte, lief vierzehn Tage weiter** (L1, T335,
  seit 0.9.16). Das SDK führt seine **eigene** Kontenliste in
  `%APPDATA%\nipp\linphonerc` und schreibt sie selbst fort; nipp glich bis dahin
  nur in eine Richtung ab. Ein Testkonto erzeugte so **211 Fehlerzeilen und 132
  Registrierungsversuche**, und `RemoveAccountAsync` war die ganze Zeit da und
  richtig — sie wurde nur von der Einstellungsseite gerufen. Abgeglichen wird
  am Start, nach dem ersten vollständigen Anwenden, **nicht an
  `SettingsService.Changed`**: ein Konto, dessen Eintrag noch nicht geschrieben
  ist, darf nicht weggeräumt werden. Jede Entfernung steht auf `Information`:
  eine Anmeldung, die still verschwindet, ist die Sorte Stille, die dieses
  Projekt zweimal bezahlt hat.
- **Anmeldelücken sind Augenblicke, nicht Minuten** (30.10.2026,
  `tools\Zeige-Anmeldeluecken.ps1`). Über vierzehn Tage 197 Lücken, 726
  Minuten, **Median 0,08 Sekunden** — die Salven aus L5 kosten Augenblicke, die
  Entprellung bleibt bei zwei Sekunden. Die wenigen langen Lücken sehen nach
  ausgeschaltetem Rechner aus; **gemessen ist das nicht**. Eine am Anfang oder
  Ende einer Datei offene Lücke bekommt keine erfundene Zahl, sondern steht
  als «mindestens» daneben. (Ausführlicher: `docs/stand.md`.)
- **Jedes Speichern baute die SIP-Kanäle ab** (ADR-086, 04.12.2026). Am
  04.12.2026 folgte auf 21 von 21 Speichervorgängen innerhalb einer Millisekunde
  `Listening point destroying [2] channels`, die Anmeldung ging auf «InProgress»
  (`Register refresher [503] reason [io error]`), alle zwölf BLF-Abos wurden
  neu aufgebaut — auch für den Echo-Schalter oder die Codec-Reihenfolge.
  Dieselbe Familie wie ADR-060: eine Meldung an ein System, das darauf handelt,
  ist ein Auftrag. Welcher Setter der Auslöser ist, ist **nicht gemessen**
  (Kandidaten: DSCP, IPv6, Keep-Alive, Zertifikate, NAT-Richtlinie); deshalb
  gilt die Bremse `NetworkApplyGate` für alle.

### Audio, Töne und Geräte

- **Die Klänge des SDK liegen tiefer, als der Name sagt:**
  `share/sounds/linphone/` und `share/sounds/linphone/rings/`. Zeigt
  `RingResourcesDir` auf `share/sounds`, findet das SDK seinen Klingelton
  nicht — und ein eingehender Anruf klingelt lautlos.
- **Das SDK hat zwei Geräte-APIs, und die Töne lesen die alte.** nipp wählt
  Geräte über `AudioDevice` (`UseForCall`, `UseForRinging`); der Tonspieler
  greift auf `sound_conf.play_sndcard` zu. Die war leer, `ring_sndcard` nicht —
  deshalb klingelte es bei eingehenden Anrufen und **das Freizeichen beim
  Wählen war stumm**. Im Protokoll stand der Ton als gespielt: Datei offen,
  Stream läuft. Nur endete die Filterkette in `MSVoidSink` statt
  `MSWASAPIWrite`. `SettingsApplier.ApplyToneCards` zieht die alte API nach.
  Wer einen Ton nicht hört, vergleicht die Filterkette mit der eines Tons, der
  funktioniert — der Unterschied steht in der letzten Zeile.
- **Early Media ohne Audio ist Stille, und das SDK meldet keinen Fehler.**
  Schickt die Anlage auf einen ausgehenden Anruf ein `183 Session Progress`
  **mit SDP**, geht linphone in `OutgoingEarlyMedia` und hält den empfangenen
  Strom für die Audioquelle — es spielt dann **keinen eigenen Rufton**. Sendet
  die Anlage anschliessend kein RTP, hört man nichts. Im Protokoll fehlt
  `startRingbackTone` einfach; erkennbar ist es am Jitter-Puffer, der nie
  konvergiert („stays unconverged for one second"). Einen Schalter dagegen gibt
  es nicht: `set_ringback` setzt nur die Datei,
  `set_remote_ringback_tone` ist der Ton **für die Gegenseite**, und
  `set_ring_during_incoming_early_media` gilt nur eingehend. nipp spielt
  deshalb selbst (`RingbackWatch`, ADR-029).
- **„Es kommt Audio an“ heisst nicht „man hoert etwas“.** `RingbackWatch`
  schwieg, sobald mehr als 5 kbit/s hereinkamen — in der Annahme, das sei das
  Laeuten der Anlage. Am 08.09.2026 lief der eigene Rufton deshalb
  **402 Millisekunden** und war dann aus, ohne dass sich der Anrufzustand
  geaendert haette; zu hoeren war nichts, und der Jitter-Puffer konvergierte
  nie. Ein Strom aus Stille ist kein Laeuten. Die Regel prueft jetzt
  zusaetzlich den **Pegel** (`Call.PlayVolume`, dBm0) und schweigt nur bei
  hoerbarem Empfang; ist der Pegel nicht messbar, entscheidet wie bisher die
  Bandbreite. **Und die Stopp-Zeile nennt jetzt die Messwerte** — vorher
  stand dort „gestartet“ und 402 ms spaeter „beendet“, ohne jeden Hinweis
  auf den Grund. **Am Gerät bestätigt am 08.09.2026** (T78b, T138): der Ton
  läuft jetzt 2,3 s und endet mit `Empfang 73.5 kbit/s, Pegel -5.0 dBm0` —
  also mit echtem Audio. **Diese Messwerte haben die Erklärung vom Verdacht
  zum Beleg gemacht**; ohne die erweiterte Protokollzeile wäre es bei
  „geht jetzt“ geblieben, und niemand wüsste, warum.
- **Ein Messwert, der einmal pro Sekunde entsteht, kann keine Entscheidung nach
  800 ms tragen.** `RingbackWatch` fragte `Call.AudioStats.DownloadBandwidth` —
  ein **Sekundenmittel**, das liblinphone einmal pro Sekunde neu setzt, davor
  0. Am 10.09.2026 legte nipp deshalb zweimal seinen eigenen Rufton über den
  Anfang des Anlagentons, **168 und 193 ms lang**, einmal 200 ms *nachdem* der
  fremde Strom begonnen hatte. Und die Karenzzeit war zusätzlich zu kurz: der
  Strom setzte 0,91 und 1,04 s nach dem Läuten ein, entschieden wurde nach 0,8
  — **wer zu früh entscheidet, sieht auch mit dem besten Messgerät nichts.**
  Jetzt entscheidet `CallStats.RtpPacketRecv` (pro Paket geführt), die
  Karenzzeit läuft ab dem SIP-Ereignis, und ein *ankommender* Strom bekommt
  fünf Sekunden statt 1,4. **Die naheliegende Erklärung war übrigens falsch:**
  nicht die Kadenz 1 s / 4 s — über 5,07 s kamen 252 Pakete, der Strom war
  lückenlos. Nachtrag zu ADR-029.
- **Und die Zeile, die es erklären sollte, behauptete eine Ursache, die sie
  nicht gemessen hatte:** „die Gegenstelle schickt Early Media ohne Audio" —
  beide Male gab es Audio. **Eine solche Protokollzeile ist schlechter als
  keine**, weil sie die Suche in die falsche Richtung schickt. Sie nennt jetzt
  Grund, Paketzahl und Wartezeit.
- **Ein Rufzustand, den es nie gab, kann nicht abgenommen werden.** T78 galt
  als bestanden, weil „der Rufton hörbar" war — die geprüften Anrufe waren
  aber intern und gingen `Dialing → Connected`. Ohne `Ringing` gibt es keinen
  Rufton, also war nichts geprüft. Wer einen Ton abnimmt, prüft **zuerst den
  Zustandsverlauf**, nicht das Gehör: `tools\Test-Ton.ps1` liest ihn samt
  Filterkette aus dem Protokoll.
- **Die sanften Klingeltöne des SDK sind nicht abspielbar.**
  `soft_as_snow`, `notes_of_the_optimistic` und die vier anderen liegen als
  `.mkv` vor, und `bcmatroska2.dll` fehlt im win64-Prebuilt. Deshalb stand die
  alte Telefonglocke da — sie war neben `toy-mono.wav` die einzige WAV. Eigene
  Klänge kommen jetzt aus `tools\Build-Sounds.py`; wer einen Ton einträgt, der
  nicht `.wav` ist, bekommt ein Klingeln, das stumm bleibt.
- **Die alte und die neue Geräte-API des SDK benennen dasselbe Gerät
  verschieden.** `Core.DefaultOutputAudioDevice.DeviceName` liefert
  „Kopfhörer (Jabra Link 400)", `Core.SoundDevicesList` dieselbe Karte als
  „WASAPI: Kopfhörer (Jabra Link 400)". Der Setter `Core.PlaybackDevice`
  **wirft** bei einem Namen, den er nicht kennt — ein blind übergebener
  Anzeigename endet also in einer Ausnahme und einem stummen Ton.
  `ToneCardChooser` liefert deshalb mehrere Kandidaten, und der Aufrufer nimmt
  den ersten, der sich setzen lässt. Am Gerät bestätigt: seither steht dort
  `WASAPI: Default Playback` statt `Default Playback`.
- **Die Filterstatistik des SDK ist das Messgerät für Audioprobleme, und
  niemand hatte je hineingesehen.** Am 16.09.2026 war „teilweise starkes
  Rauschen" gemeldet; gefunden wurde die Ursache nicht am Gerät, sondern in
  den Zeilen `FILTER USAGE STATISTICS`, die auf Debug ohnehin im Protokoll
  stehen. Dort stand `MSNoiseSuppressor` mit **max 77,24 ms je Tick** — bei
  einem Ticker, der alle **10 ms** läuft. Die Folge steht drei Zeilen weiter
  im selben Protokoll: `Ticker: We are late of 136 miliseconds`, dann
  `Could not get buffer from the MSWASAPI audio output interface`, dann ein
  Jitterpuffer, der von 40 auf 154 ms springt. **Wer ein Audioproblem sucht,
  liest zuerst diese Tabelle** — sie nennt den Filter, der den Tick überzieht,
  und damit meistens schon die Antwort.
- **„Kostet 80 Prozent" und „ist zu langsam" sind nicht dasselbe.** Derselbe
  Filter stand in der CPU-Spalte immer bei 77 bis 87 % — aber sein **Mittel**
  lag bei 0,7 bis 0,9 ms von 10 ms, und in vier von sechs Gesprächen blieb
  auch sein Maximum unter 6,2 ms, darunter eines über acht Minuten. Er ist
  also normalerweise harmlos; **nur zweimal schoss er auf fast genau denselben
  Wert** (77,24 und 77,76 ms). Bei einem Mittel von 0,7 ms ist das Faktor 110
  — kein Rechenaufwand, sondern ein Stillstand, vermutlich der x64-Emulator.
  Die erste Fassung dieses Befundes schrieb „kostet 77 bis 87 Prozent der
  Rechenzeit"; das war wörtlich richtig (die Spalte nennt den Anteil **an der
  Kette**) und hätte beinahe zur falschen Konsequenz geführt, nämlich den
  Filter im Standard abzuschalten. **Ein Mittelwert und ein Maximum
  beantworten verschiedene Fragen.**
- **Die Rauschunterdrückung wirkt nur auf das, was gesendet wird.** In der
  Kette steht sie ausschliesslich in der Senderichtung
  (`MSWASAPIRead → MSNoiseSuppressor → … → MSRtpSend`); empfangen wird über
  `MSRtpRecv → MSUlawDec → MSAudioMixer → MSGenericPLC → MSAudioFlowControl →
  MSDtmfGen → MSResample → MSWASAPIWrite` — **kein Rauschfilter darin**. Wer
  den Schalter gegen ein Rauschen im eigenen Hörer betätigt, ändert nichts.
  Einstellbar ist daran auch nichts weiter: `msnoisesuppressor.h` kennt genau
  zwei Methoden, Bypass ein und Bypass aus. Seit dem 16.09.2026 sagt die
  Beschreibung in den Einstellungen, worauf der Schalter wirkt — dieselbe
  Antwort, die ADR-006 Punkt 2 der Echounterdrückung gegeben hat.

#### Aus `CLAUDE.md` hierher, 04.12.2026 — Audio

- **Die Kalibrierung kennt drei Antworten, nicht zwei** (ADR-078). Neben «Echo
  gemessen» und «gescheitert» gibt es **`DoneNoEcho`**: durchgelaufen, kein Echo
  gefunden. Das ist eine nützliche Auskunft und war **vier Wochen lang als
  Fehlschlag getarnt**, weil der alte Code `EchoCancellationCalibration` pollte
  und nur Werte über null als Ergebnis nahm — `DoneNoEcho` legt dort eine Null
  ab. Gelesen wird jetzt das Ereignis `OnEcCalibrationResult`, übersetzt in
  `EchoKalibrierung` (kein SDK-Enum nach aussen, ADR-074).
- **Die Echounterdrückung ist hier AUS — und sprang mehrfach unbemerkt an.**
  Auf dieser Maschine lautet die Antwort der Kalibrierung «kein Echo». Vom
  04. bis 30.11.2026 stand sie unbemerkt wieder auf «an» (Ursache unbelegt),
  zuletzt bis 04.12.2026 (am 30.11. alle Gespräche «Echo an», am 04.12. um
  14:44 aus, ab 15:10:57 wieder an; Dominic hat sie danach wieder
  ausgeschaltet). Sie verschlechterte nach einem Halten hörbar das Gespräch und
  kostete messbar: **10,2 Verwürfe je Gesprächsminute gegen 0,15 bis 1,78
  ohne sie**, dazu 124 Mal `Not enough ref samples, using zeroes`, hörbar als
  «Rauschen und leichte Verzerrung gegen Ende». **Belegen liess sich der
  Auslöser nicht**, weil das Protokoll beim Speichern nur den Dateinamen nannte
  und der Applier den Echo-Zustand gar nicht. Seit 0.9.21 (ADR-086) schreibt
  `SettingsService` auf `Information`, **welche Felder** sich geändert haben
  (`Einstellungen geaendert (Save): Audio.EchoCancellation`, Weg `Save`,
  `SaveFromProfile` oder `SaveViewState`, nie Werte), und der Applier bei jedem
  Anwenden Echo-, Rausch- und AGC-Zustand. **Vor jeder Aussage:** zuerst diese
  Zeile, dann `settings.json`, dann die Spalte `Echo` im Bericht. Die
  Einstellung ist eine Entscheidung je Arbeitsplatz; §9.4 führt «ein» als
  Standard für den unbekannten Fall.
- **Welcher Echo-Canceller gilt, steht an einer Stelle — und die Acht war
  keine Eigenschaft der Echounterdrückung** (ADR-076). Die Grenze stand als
  Literal im Dienst — `clockRate > 8000` —, war die Grenze von `MSWebRTCAEC`,
  sah aber aus wie eine Eigenschaft der Echounterdrückung überhaupt. Wer Echo
  hat, bekommt seit ADR-076 einen Filter, der bei 8 kHz greift, statt eines,
  der sich abschaltet. Der **Preis** steht als Test da: 48 kHz deckt Speex
  nicht ab.
- **Der Anklopfton spielte in den Audioweg des laufenden Gesprächs**
  (ADR-081, gemessen 23.10.2026, seit 0.9.16). Der `ToneManager` des SDK spielte
  ihn mit `amplitude=1.000000` alle zwei Sekunden **unbegrenzt** und
  `using audio from current call` — nipp hatte das nie entschieden, es war
  unverändertes SDK-Verhalten, und es machte ein Kundengespräch unbrauchbar.
  Jetzt spielt `Core.SetTone(ToneID.CallWaiting, …)` eine eigene Datei aus
  `tools\Build-Sounds.py` (`NippSounds.CallWaiting`,
  `SettingsApplier.ApplyCallWaiting`). **Fehlt die Datei, wird `SetTone` nicht
  gerufen** — ein stiller Rückfall auf das abgestellte Verhalten wäre die
  unangenehme Sorte; stattdessen steht eine Protokollzeile da. **Ausdrücklich
  nicht gewählt: `CallToneIndicationsEnabled = false`** — das nähme Besetztton
  und den Ton bei abgerissener Verbindung mit. **Gehört am 02.11.2026** (T341):
  die Gegenseite bleibt verständlich, der wartende Anruf fällt trotzdem auf.
  **Ungemessen bleibt**, ob das SDK eine eigene Datei wiederholt.
- **Der Gesprächsbericht** (ADR-077, `GespraechsBericht`): eine Zeile am Ende
  jedes Gesprächs auf `Information`, **unabhängig von der Protokollstufe** — Debug
  kostet rund 20 MB am Tag und wäre im Alltag aus, also genau dann, wenn die
  Probleme auftreten. (Stand 04.12.2026: auf dem Arbeitsplatz steht
  `Logging: Debug`, 15–23 MB je Tag; ob die Stufe `Information` für `Hoerbar`
  reicht, ist ungemessen — ADR-086, deshalb bleibt Debug.) **Bei einer Meldung
  über Sprachqualität zuerst `.\tools\Zeige-Gespraeche.ps1`**, nicht ins
  Rohprotokoll: die Zahlen von Hand aus Zeitfenstern zusammenzusuchen hat am
  08.10.2026 eine Stunde gekostet. **Verglichen werden Verwürfe je Minute**,
  nie die absolute Zahl — ein langes Gespräch sammelt mehr.
- **Ein Verwurf ist keine hörbare Störung** (ADR-080, 12.10.2026). Die
  Flusskontrolle läuft auf `strategy=soft` und sucht sich eine leise Stelle; an
  einem Tag mit 45 Verwürfen hat sie **45-mal** eine gefunden. Was sie nicht
  konnte, sagt sie selbst, und **das** steht als Spalte `Hoerbar` im Bericht.
  `ProMinute` vergleicht Gespräche miteinander und misst nicht Hörbarkeit; der
  frühere Satz «1,4/Min ist hörbar gestört» war eine Annahme und ist gestrichen —
  am 02.11.2026 stand `Hoerbar` auch bei 4,59 je Minute auf null. Ein `?` in
  einer Spalte heisst: das Protokoll ist älter als die Messung.
- **Verwürfe hängen am Ausgabegerät** (ADR-086, 04.12.2026; 22.11. bis 04.12.,
  67 Gespräche). 48 kHz/2 Kanäle: 37 Gespräche, **10,85 je Minute** (fast genau
  einer alle fünf Sekunden); 16 kHz/1 Kanal: 0,03; Jabra mit 16 kHz: 1,46. Hörbar
  war keiner (`Hoerbar 0`). Der Bericht trägt deshalb `Ausgabe N Hz/K Kanaele`
  und `Eingabe …` (`SdkAudioFormat`, aus `output initialized` oder der Warnung
  `Keep N Hz`, sonst `?`), `Zeige-Gespraeche.ps1` die Spalte `AusHz`.
  **Verwürfe je Minute vergleichen nur Gespräche mit gleicher Ausgaberate.**
  Keine neunte Störungsart — die Rate ist eine Eigenschaft, keine Störung.
- **Die Störungszählung liest SDK-Protokolltexte im Wortlaut** (ADR-077,
  `SdkStoerung`) — kein Umweg, sondern der einzige Weg: Verwürfe,
  Ticker-Verspätungen, Pufferfehler, volle Ausgabepuffer und die
  Selbstabschaltung des Echo-Cancellers meldet das SDK **ausschliesslich** über
  das Protokoll. **Es sind acht Arten, und jede neue bekommt eine eigene Art und
  eine eigene Spalte** — wer zwei zusammenzählt, kann sie nie wieder trennen.
  Was `AusgabepufferVoll`, `TickerAufwachenSpaet` und `FlusspufferVerwurf` (der
  Puffer im Echo-Canceller) bedeuten, ist offen (L4). **Eine Zeile, die die
  Zählung nicht kennt, sieht im Bericht aus wie ein gutes Gespräch** — bei einem
  SDK-Wechsel, und am 30.11.2026 auch ohne: alle Gespräche meldeten «Verwuerfe
  0», im Protokoll standen elf Echo-Canceller-Verwürfe. **Wer einem Bericht mit
  null nicht traut, zählt im Rohprotokoll nach** (T338 hat es am 02.11.2026
  vorgemacht). `SdkStoerungTests` hält zwölf Zeilen im Wortlaut fest.
### WinUI und XAML

- **Ein Dienst, der auf das Netz wartet, meldet danach vom falschen
  Thread.** `UpdateService` feuerte sein `Changed` nach einem
  `await … ConfigureAwait(false)`; im ViewModel wurde daraus ein
  `OnPropertyChanged` an eine gebundene Oberfläche, und das ist in WinUI
  kein Fehlverhalten, sondern ein **Absturz**. Gemeldet am 08.09.2026 von
  einem Windows-10-Arbeitsplatz: „stürzt ab, wenn ich nach Updates
  suche“. **Hier konnte es nicht auffallen** — auf der
  Entwicklungsmaschine ist nipp nicht installiert, der Dienst kehrt vor dem
  ersten `await` zurück, und der Threadwechsel findet nie statt. Der Pfad
  lief erst auf dem Zielrechner vollständig. Wer aus dem Kern heraus
  meldet, fängt den `SynchronizationContext` ein und postet dorthin, wie
  `ShellViewModel` und `ConnectivityMonitor` es tun.


- **`GroupStyle.Panel` wird von den virtualisierenden Panels gar nicht
  gelesen.** Die Team-Kacheln standen untereinander, jede über die volle Breite
  gestreckt — das Raster lag im `GroupStyle.Panel`, das `ItemsPanel` war ein
  `ItemsStackPanel`, und gezeichnet hat das `ItemsStackPanel`.
  `ItemsStackPanel` und `ItemsWrapGrid` tragen die Gruppierung **eingebaut**
  (`GroupHeaderPlacement`); `GroupStyle.Panel` gehört zur alten, nicht
  virtualisierenden Gruppierung. **Der Kommentar daneben behauptete seit
  ADR-047 das Gegenteil** («ein gruppiertes GridView virtualisiert NUR so») und
  war genau die Begründung, die Stelle nicht anzufassen — es sah aus wie zu
  wenig Platz und war das falsche Panel. Gemessen am 12.09.2026, ADR-052:
  **eine Erklärung, die niemand gemessen hat, ist eine Behauptung.**
- **Zwei Sternspalten mit Höchstbreiten verschenken den Rest.** WinUI verteilt
  Sternplatz gleichmässig und kürzt **erst danach** an `MaxWidth` — den frei
  gewordenen Anteil gibt es nicht weiter (anders als WPF). Links `*` mit
  `MaxWidth=480`, rechts `*` mit `MaxWidth=1070`: auf 1920 Pixeln blieben
  **468 tot**. Wer eine feste und eine wachsende Spalte will, macht die feste
  **absolut** (ADR-052). **Und der Spaltenabstand gilt auch für eine Spalte der
  Breite 0** — im einspaltigen Zustand ist er ein toter Streifen am Rand.
- **`DragItemsCompleted` sagt nicht, wohin gezogen wurde.** Die Ereignisdaten
  tragen die gezogenen Zeilen und `DropResult` — keinen Zielindex, keine
  Gruppe. **Und der Zustand der Sammlungen beantwortet die Frage auch nicht:**
  hier stand bis zum 13.09.2026, WinUI habe sie bereits umgebaut, bevor das
  Ereignis feuert. Das kam aus ADR-042, war nie gemessen und ist falsch — bei
  einer gruppierten `CollectionViewSource` endet jeder Drop mit `None`, und
  umgebaut wird gar nichts. **Zum dritten Mal dieselbe Lehre, und diesmal
  stand die Behauptung in einem ADR** und hat sich von dort in vier weitere
  Dokumente fortgeschrieben. Wer das Ziel wissen will, wertet den Zug selbst
  aus (ADR-065).
- **Ein gruppiertes `GridView` startet keinen Zug.** Dieselben Zieh-Ereignisse,
  die in einem `ListView` feuern, kommen im Kachelraster gar nicht an — weder
  `DragItemsStarting` der Liste noch `DragStarting` eines Elements mit
  `CanDrag`, und auch nicht ohne Cross-Slide. Der Weg, der in beiden Ansichten
  trägt: den Zug **selbst** starten — Druck merken, nach acht Pixeln
  `StartDragAsync` am Vorlagenelement (ADR-065).
- **Ein `ListViewItem` markiert `PointerPressed` als behandelt** — für seine
  Auswahl —, und ein behandeltes Ereignis steigt nicht zur Liste auf. Ein
  `PointerPressed="…"` an der Liste bekommt deshalb **nie** einen Druck auf
  eine Zeile zu sehen; eine Protokollzeile im Behandler blieb stumm. Nur
  `AddHandler(PointerPressedEvent, …, handledEventsToo: true)` sieht ihn.
- **Wer nach einem Neuaufbau eine alte Instanz sucht, findet nichts — und ein
  «nichts» sieht aus wie «anders».** Die Frage «hat die Zeile die Gruppe
  gewechselt» wurde zweimal falsch beantwortet: einmal über einen
  Referenzvergleich, einmal über die Suche nach der gezogenen Zeile in den
  neuen Gruppen. Beide Male lautete die Antwort immer «ja». Die Antwort kennt
  das Ablegeziel — dort wird sie festgehalten.
- **Eine Kennung, die einen Index enthält, ist keine.** `IdOf(member, index)`
  war die Zuordnung zwischen Zeile und gespeichertem Eintrag — nach dem ersten
  Umsortieren zeigte jede auf die falsche. Der zweite Ziehvorgang schlug
  deshalb fehl, **ohne Fehlermeldung**: die Zuordnung fand nichts, das Ergebnis
  war „unverändert", und die Prüfung „nichts zu speichern" traf zu. Sichtbar
  war es erst nach einem Neustart. Wer eine Kennung braucht, nimmt etwas aus
  dem **Inhalt** (ADR-042).
- **`ThemeService.Attach` merkt sich genau ein Wurzelelement.** Ein zweites
  Fenster, das es ruft, **entzieht dem ersten das Erscheinungsbild**: ein
  Systemwechsel kommt danach nur noch im neuen Fenster an und nach seinem
  Schliessen nirgends mehr. WinUI kennt kein anwendungsweites Erscheinungsbild
  — es hängt am Element. Ein zweites Fenster setzt `RequestedTheme` selbst und
  hört auf `EffectiveThemeChanged`.
- **Ein `record` in einer Liste liest sich für die Sprachausgabe als
  `ToString()`.** Ohne `AutomationProperties.Name` war der Name einer
  Katalogzeile die ganze Aufstellung — Endpunkte, Mapping-Typen und die
  vollständige Beispielantwort, mehrere Tausend Zeichen. Gerade weil ein
  `record` ein hilfreiches `ToString()` hat, ist er dort unbrauchbar. Gemessen
  über UI-Automation, nicht vermutet.
- **Zwei ListViews in einem ScrollViewer verlieren die Virtualisierung.** Sie
  bekommen unendliche Höhe angeboten und erzeugen jede ihrer Zeilen. Bei den
  Kontakten wären das über hundert auf einmal, auf demselben Thread, der alle
  20 ms `Core.Iterate()` bedient. Deshalb ein `Grid` mit `Auto`/`*`-Zeilen und
  eine gedeckelte Höhe für die Team-Liste — jede Liste scrollt selbst. Wer die
  äussere Struktur ändert, prüft das am Gerät nach: der Fehler ist kein
  Absturz, sondern ein Ruckeln beim Wechsel auf den Kontakte-Tab.
- **`NavigationCacheMode.Required` und Verdrahtung im Konstruktor vertragen
  sich nicht.** Mit Zwischenspeicher läuft der Konstruktor genau einmal; wer
  dort abonniert und in `OnUnloaded` abmeldet, hat nach der ersten Navigation
  eine taube Seite, die aus dem Speicher zurückkommt und nichts mehr
  mitbekommt. Abonnements gehören in `OnLoaded`, gelöst wird in `OnUnloaded`
  — nur `Loaded` und `Unloaded` selbst bleiben dauerhaft verbunden.
- **`BitmapImage` löst kein `file:`-URI auf.** Ein Bild aus dem
  Ausgabeverzeichnis kommt über `ms-appx:///…` herein — das funktioniert auch
  unpackaged. Ein Fehlschlag meldet sich nur über `ImageFailed`, sonst bleibt
  die Stelle einfach leer.
- **`Windows.*` ist innerhalb von `Nipp.App` verdeckt.** Der eigene Namespace
  `Nipp.App.Windows` gewinnt: `Windows.UI.Color` wird zu
  `Nipp.App.Windows.UI.Color` und der Compiler meldet einen fehlenden
  Assemblyverweis. `global::Windows.…` oder ein Alias. Dieselbe Falle wie
  `Nipp.Core` gegen `Linphone.Core`.
- **Ein Themenwörterbuch heraussuchen heisst nicht, das eigene zu finden.**
  `XamlControlsResources` steht in `App.xaml` vor `Tokens.xaml` und bringt
  eigene ThemeDictionaries für „Light", „Dark" und „HighContrast" mit. Wer die
  MergedDictionaries nur nach dem Themennamen durchsucht, bekommt das der
  Steuerelemente — und darin steht kein einziger unserer Schlüssel.
  `ThemeService` prüft deshalb zusätzlich auf einen bekannten Schlüssel.
  Verschärfend kam der werfende Indexer dazu: `dictionary[key]` wirft bei
  einem fehlenden Schlüssel, und weil das aus dem Konstruktor von
  `MainWindow` läuft, **startete nipp gar nicht mehr** — kein Fenster, keine
  Meldung, nur ein Eintrag im Protokoll. `TryGetValue` nehmen.
- **XAML-Ressourcen werden erst zur Laufzeit aufgelöst.** Ein fehlender
  Schlüssel ist ein Absturz beim Öffnen der Seite, kein Build-Fehler.
  `XamlResourceTests` prüft alle `StaticResource`-Verweise. Konverter gehören
  nach `App.xaml`. Typfehler (`x:Double` an `GridLength`) findet der Test
  nicht.
- **Ein Ressourcenwörterbuch gilt nur für den Teilbaum darunter.** Ein Stil in
  `<Grid.Resources>` ist für ein Geschwister-Grid nicht sichtbar — auch wenn
  `XamlResourceTests` zufrieden ist, denn der Schlüssel existiert ja. Beim
  Umbau der Gesprächsansicht bekam eine zweite Knopfreihe denselben Stil wie
  die erste, und die Seite liess sich danach **gar nicht mehr öffnen**:
  `XamlParseException` aus dem Konstruktor, mitten im SDK-Callback, bei einem
  Telefon also genau dann, wenn ein Anruf kommt. Aufgefallen ist es erst beim
  Anrufen am Gerät. `XamlResourceScopeTests` prüft das jetzt mit einem
  XML-Parser: Definitionsort gegen Verwendungsort im Baum.
- **`AppWindow` rechnet in physischen Pixeln**, XAML in logischen.
  `WindowPlacement` multipliziert mit `GetDpiForWindow/96`; ohne das ist ein
  400er-Fenster bei 150 % nur 267 logische Pixel breit.

#### Aus `CLAUDE.md` hierher, 04.12.2026 — WinUI

- **Auf der Einstellungsseite gibt es keinen «Speichern»-Knopf** (ADR-045), und
  das hat drei Fallen gehabt. **`LostFocus` und nicht `LosingFocus`** (Befund
  A1-7): das zweite läuft, während der Fokus noch wechselt — `TextBox` und
  `NumberBox` übertragen ihren Inhalt aber erst mit `LostFocus` in die Bindung.
  Vom 17. bis 21.09.2026 las `ApplyEdits` dort den alten Stand und schrieb ihn
  zurück; neun Felder kamen **gar nicht** an. **Eine Eigenschaft ohne
  öffentlichen Setter speichert gar nicht** (A1-22, 23.09.2026): `RefreshAccounts`
  meldet nach jedem Kontoereignis drei berechnete Werte, und weil sie in keiner
  Liste standen, schrieb nipp an einem Tag mit wackelnder Anmeldung **727-mal**
  die Einstellungen und **787-mal** die verschlüsselte Datei mit den
  Zugangsdaten. `OhneSetter` liest das aus dem Typ und wird nicht von Hand
  geführt (anders als `NurAnzeige` für Eigenschaften *mit* Setter, die nichts
  einstellen; `ErstBeimVerlassen` für Freitextfelder) — **eine Sperrliste und
  keine Erlaubnisliste**, damit ein Vergessen eine überflüssige
  Schreiboperation kostet und keinen stillen Datenverlust. Und: für die neun
  Felder der Sperrliste ist `ApplyEdits` der **einzige** Weg auf die Platte;
  ein kaputter einziger Weg sieht aus wie ein funktionierender, und die zwei
  Reflexionstests halten die Listen vollständig, prüfen aber nicht, dass ein
  Wert ankommt. **Wer hier etwas ändert, misst am laufenden Programm nach.**
- **Die Einstellungsseite muss fremde Änderungen nachladen** (ADR-086,
  04.12.2026). Das Einstellungs-ViewModel ist ein Singleton, las die
  Einstellungen nur beim Start und schrieb beim Speichern alle Felder aus seinem
  eigenen Stand — eine Änderung von anderswo (Audiogerät im Infobereich, im
  Gespräch) wurde vermutlich zurückgeschrieben (am Programm nicht gemessen, im
  Test nachgestellt). Jetzt `SettingsViewModel.ReloadIfChangedElsewhere`, beim
  Anzeigen und bei `SettingsService.Changed`, über `DispatcherQueue.Post`;
  eigene Speichervorgänge erkennt das ViewModel am Stand und lässt sie aus.
- **Ein Dienstereignis erreicht die Oberfläche über genau eine Stelle** (L2,
  T336, seit 0.9.16; `Nipp.App/Threading/UiDispatch.cs`). **Gemessen,
  `crash.txt` vom 20.10.2026:** `COMException 0x80070580 — Unzulässiges Fenster.
  Es gehört zu einem anderen Thread.` Das Kontextmenü des Infobereich-Symbols
  läuft im Nachrichtenfenster von `H.NotifyIcon`, **nicht** im UI-Thread; wer
  dort das Audiogerät umstellt, schreibt die Einstellungen,
  `SettingsService.Changed` feuert auf diesem fremden Thread, und der nächste
  Zugriff auf das `AppWindow` beendete nipp. Zwölf Empfänger laufen jetzt über
  diese Stelle. **Die Regel ist der Thread, nicht die Zeile** — wer einen neuen
  Empfänger anlegt, führt ihn ebenso, statt den einen Zugriff abzusichern; sonst
  steht in vier Wochen der nächste daneben. **Nicht erfasst und bewusst
  offen:** die Menüklicks im `TrayIconHost`, die selbst ins SDK oder in die
  Einstellungen rufen — dieselbe Wurzel, aber kein Empfänger; eine Korrektur
  müsste das ganze Kontextmenü auf den UI-Thread verlegen.
- **Wer auf einen Zustand wartet, hängt sich an das Ereignis, nicht an den
  nächsten Tick** (A1-6 und A1-10). Ein `DispatcherQueue.TryEnqueue` ist eine
  Wette darauf, dass ein Durchlauf reicht; beim Inhalt eines nie aufgeklappten
  `Expander` reichte er nicht, und das Schloss eines gesperrten Feldes fehlte
  beim ersten Aufklappen. Richtig ist das `Loaded` des Inhalts. **Dasselbe für
  den Fokus:** wer eine Ansicht neu baut, unter der der Fokus lag, setzt ihn
  danach selbst — sonst vergibt WinUI ihn weiter, und im Karten-Designer landete
  er im Vorschau-Textfeld, wo die `TextBox` das eigene Strg+Z hat.
- **Eine Farbe aus `Resource(...)` ist eine Momentaufnahme des Themas** (A1-11).
  Der Helfer löst **einmal** auf und liefert einen festen `SolidColorBrush`;
  beim Themenwechsel bleibt er stehen. Im Karten-Designer stand deshalb schwarze
  Schrift auf dunkelblauem Grund, nachdem das Fenster dunkel gebaut und danach
  auf hell gestellt worden war. **Erben oder binden, nicht setzen** — auf einer
  Akzentfläche den Vordergrund gar nicht angeben, dann führt ihn der Knopfstil
  dem Thema nach.
- **Wo der Fokus liegt, sagt nicht, womit gedrückt wurde** (ADR-044 Nachtrag,
  21.09.2026, A1-12). **Windows setzt den Fokus beim Mausklick auf den Knopf,
  bevor `Click` feuert** — die Abfrage «liegt der Fokus schon hier?» ist danach
  für Maus und Tastatur gleich wahr. Die Wähltastatur hing daran und verlor nach
  jedem Mausklick die nächste getippte Ziffer. Wer die Herkunft braucht, fragt
  `Button.FocusState` (`Keyboard` gegen `Pointer`) an der Taste selbst, die
  einzige Stelle, die es noch weiss; sie gibt es als `KeypadPress` weiter.
- **Eine Zustandsfarbe eines Bedienelements entsteht im Inhalt, nicht über
  WinUI-Ressourcenschlüssel** (ADR-067). Sechs überschriebene Schlüssel in
  `Button.Resources` — der dokumentierte Weg für Lightweight-Styling — haben
  nipp **siebenmal beim blossen Überfahren des Auflegen-Knopfes beendet**:
  `0xc000027b` in `combase.dll`, ohne verwaltete Ausnahme, ohne `crash.txt`,
  ohne eine Zeile im Protokoll. Flach, als Verweis und in `ThemeDictionaries` —
  alle drei Formen stürzten ab. Der Knopf ist jetzt durchsichtig, die Farbe
  trägt ein Rahmen darin, die Rückmeldung macht dessen Deckkraft. **Ein Absturz
  ohne `crash.txt` ist der Hinweis auf einen WinRT-Rahmen** — gesucht wird er im
  Ereignisprotokoll (Modulname und Ausnahmecode), nicht im eigenen.
- **Ein Statuston färbt Schrift und Rand, nie die Fläche** (ADR-044). Als
  Fläche erbt der Text seine Farbe vom Thema und stand im Dunkeln fast weiss auf
  `#FCE100` — rund 1,4:1. Als Vordergrund sind dieselben Pinsel in beiden Themen
  geprüft. **Dasselbe für jede Akzentfläche mit Text**, auch für die
  Auswahlfarbe einer Liste. Am 17.09.2026 an den Pixeln gemessen (A1-11): auf
  einer ausgewählten Zeile des Karten-Designers schaltet die Beschriftung
  korrekt um (10,47:1 dunkel, 5,67:1 hell), **die Zeile darunter nicht** — sie
  behält ihre Sekundärfarbe und steht bei **1,16:1**, in beiden Themen. Ein
  zweiter Text auf einer Auswahlfläche bekommt einen eigenen Pinsel, der
  mitschaltet.
- **Der Detailbereich der Kontakte steht an einer Stelle** — seit ADR-048 in der
  Zeile, für alle drei Listen gleich. Der Ort hat dreimal gewechselt (ADR-041
  unten, ADR-042 in der Zeile nur fürs Team, ADR-046 wieder unten); was jedes
  Mal zählte, war **nicht der Ort, sondern dass es einer ist**. Wer ihn wieder
  nur für eine Liste anders macht, baut die Ungleichheit neu auf. Der
  Leistungseinwand aus ADR-042 hängt an `x:Load`: ohne das steht der Detailteil
  in **jeder** der 137 Outlook-Zeilen im Baum.
- **Die Schwelle 960 gilt für die Seite, nicht für das Fenster** (ADR-047,
  §23; Hysterese 40, `ShellViewModel.ApplyWidth`). Am 13.09.2026 gemessen
  kippt es ins breite Layout erst zwischen **974 und 980** Fensterbreite und
  zurück zwischen **935 und 930** — rund 15 bis 20 logische Pixel Unterschied.
  Wer zum Prüfen das Fenster auf 960 zieht, sieht das schmale Layout und
  meldet einen Fehlschlag, der keiner ist. Die Seite meldet nur ihre Breite
  und zeichnet, was folgt; ein `AdaptiveTrigger` stünde daneben und könnte die
  Sektionsregel («Nebenstellen links nur im schmalen Layout») nicht mitrechnen,
  ohne sie ein zweites Mal auszuschreiben. **Die Deckelung aus ADR-046 ist seit
  ADR-052 weg:** der Inhalt füllt das Fenster, breit ist die linke Spalte
  **fest** 480 statt gedeckelt. `ApplyLayout` zeichnet nur, `ApplyWidth`
  entscheidet.
- **Wo ein laufendes Gespräch steht** (`ShellPage.ApplyCallView`, aus `IsWide`
  und `HasActiveCall`). Breit steht das Gespräch in der linken Spalte (der
  `CallFrame` nimmt dieselbe `ActiveCallPage` auf, kein zweites XAML), rechts
  bleiben die Nebenstellen mit ihren Lampen anklickbar; schmal navigiert
  `MainWindow` wie bisher auf die ganze Seite. **`MainWindow` liest das Layout,
  es entscheidet es nicht** (`IstBreit()` fragt `ShellViewModel`) — sonst stünde
  die Schwelle aus ADR-047 ein zweites Mal da. Wird das Fenster **während** eines
  Gesprächs schmal, navigiert `ApplyCallView` selbst: diesen Wechsel merkt sonst
  niemand, denn `MainWindow` navigiert nur bei Beginn und Ende. **Zwei Dinge
  bleiben stehen, und beide mit Grund:** die Meldungszeile (`MessagePanel`) —
  wer im Gespräch eine dritte Nebenstelle anklickt, bekommt die Ablehnung aus
  §8.2, und ohne diese Ausnahme passierte scheinbar nichts —, und der Hinweis
  auf ein gewechseltes Audiogerät, der im Gespräch wichtiger ist als sonst. Die
  übrige linke Spalte wird über die Spalte ausgeblendet und nicht über eine
  Namensliste, damit ein später hinzugefügtes Element nicht vergessen wird.
- **Der Ziehvorgang gehört uns, nicht WinUI** (ADR-065, ADR-066). Der eingebaute
  Weg ist keiner — gemessen: mit gruppierter `CollectionViewSource` endet jeder
  Drop mit `None`, im Kachelraster startet gar kein Zug. Die Zeigerereignisse
  hängen über `AddHandler(…, handledEventsToo: true)` an der Liste, weil das
  `ListViewItem` den Druck als behandelt markiert. **`AllowDrop` steht an
  `TeamList` und `TeamTiles`, nicht an der Zeile** — zwischen den Zeilen lag
  totes Gebiet, und ein Zug, der dort endete, ging stumm verloren (gemessen:
  *letztes Ziel Zeile, vor 703 ms*). **Ein Vorschauschritt braucht eine
  Zeigerbewegung** (`VorschauSchwelle`) — ohne sie zittert es an der
  Gruppengrenze, weil das Layout unter dem stehenden Zeiger wandert. Was
  gezogen wird, zeigt `ContactRow.DragOpacity` — an der Zeile gebunden, nie am
  Container gesetzt: die Listen virtualisieren. Wer neben der Vorschau eine
  zweite Rechnung fürs Zeichnen baut, baut die Doppelwahrheit wieder auf.
- **Der Name des Infobereich-Symbols ist der erste ToolTip nach `Create()`**
  (A1-2). Windows hält ihn als Anzeigenamen fest und stellt ihn jedem späteren
  ToolTip voran — der vorgelesene Name ist «erster Text» + «aktueller Text».
  Deshalb trägt der Text beim Anlegen den Namen («nipp») und wird nicht
  überschrieben, während `UpdateToolTip` nur den Zustand führt. Mit «nipp — …»
  an beiden Stellen las eine Sprachausgabe «nipp nipp — angemeldet».

### Windows-Integration: Infobereich, HID, Symbole

- **`GetActiveObject` will eine CLSID, keine ProgID.** Mit einer Zeichenfolge
  als erstem Parameter liest die Funktion die ersten sechzehn Bytes des
  Textes als CLSID, scheitert immer, und das Ergebnis ist von „läuft nicht"
  nicht zu unterscheiden. Erst `CLSIDFromProgID`, dann `GetActiveObject`.
- **Ein natives Handle überlebt sein verwaltetes Objekt nicht.**
  `using var icon = new Icon(path); return icon.Handle;` gibt das Symbol frei,
  bevor der Infobereich es zeichnet — `Icon.Dispose` ruft `DestroyIcon`.
  Zurück kommt eine Zahl, die auf nichts zeigt: **nipp stand im Infobereich
  ohne Symbol**, und das Protokoll meldete Erfolg. Tückisch daran ist, dass
  ein freigegebenes Handle erst ungültig wird, wenn Windows den Platz neu
  vergibt — es sah mal richtig aus und mal nicht. Wer ein Handle weitergibt,
  hält das Objekt am Leben, solange es benutzt wird; beim Austausch wird das
  alte erst **nach** dem Wechsel freigegeben.
- **«Beenden» aus dem Infobereich lief fünf Tage lang ins Leere, und die
  Ursache war die letzte Anweisung.** Das Herunterfahren lief vollständig durch
  — bis «Core gestoppt» im Protokoll —, und der Prozess blieb trotzdem liegen;
  jeder folgende Build scheiterte an MSB3027, obwohl nichts mehr offen war.
  **`Application.Exit()` auf dem Thread des Infobereich-Symbols ist ein stiller
  Leerlauf:** die XAML-Nachrichtenschleife läuft auf dem
  `[STAThread]`-Hauptthread weiter, und der ist der einzige Vordergrundthread
  des Prozesses. Der Aufruf muss über die `DispatcherQueue` gehen, wie der
  Nachbarpfad «Öffnen». **Die Korrektur vom 07.09.2026 erfasste
  `OpenRequested` und übersah `ExitRequested`** — acht Zeilen Kommentar
  darüber erklärten, warum es nötig ist. **Verraten hat es die Uhr:** zwischen
  der letzten Abbauzeile und dem Zugriff des Wächters lagen achtmal konstant
  6,8 Sekunden, während der ganze Abbau **eine** dauert. Es hing nicht in einem
  Dienst, es hing in der letzten Anweisung. Behoben am 12.09.2026, am Gerät
  abzunehmen als T134.
- **`Windows.Media.Devices.CallControl` gibt es auf dem Desktop nicht.** Die
  Klasse steht in den Metadaten, hat `AnswerRequested`/`HangUpRequested` und
  kompiliert fehlerfrei; zur Laufzeit scheitern `FromId` **und** `GetDefault`
  mit `0x80040111` (`CLASS_E_CLASSNOTAVAILABLE`). Der naheliegende Ersatz
  `Windows.Devices.HumanInterfaceDevice` sperrt genau die Usage Page aus, um
  die es geht — Telefonie (0x0B) ist reserviert. Bleibt Win32-HID über
  SetupAPI und `hid.dll` (ADR-028). Der Prozess heisst übrigens **`Nipp.App`**,
  nicht `nipp` — `Stop-Process -Name nipp` trifft nichts, und der Build
  scheitert danach weiter an MSB3027.
- **Ein geteiltes Handle heisst geteilte Wirkung — und derselbe Fehler eine
  Prozessgrenze weiter.** „Bin ich in einem Teams-Meeting und es klingelt auf
  nipp, fliege ich aus dem Meeting", schon beim Läuten. nipp schreibt den
  Ring-Report, das Gerät verhandelt seinen Zustand und meldet den Wechsel
  zurück, und weil das Handle geteilt geöffnet ist, sieht Teams dieselbe
  Meldung — **ohne `HookWatch`**, also als Tastendruck des Benutzers. Im
  Meeting heisst das auflegen. Belegt ist, dass Teams am selben Interface hängt
  (beim Beitritt meldete das Engage 75 off-hook, ohne dass nipp etwas geschickt
  hatte); **die Kette bis zum Abbruch ist gemessen worden, nicht bewiesen** —
  einer von acht Ring-Reports. Deshalb: **ein Ausgangsreport ist keine Lampe,
  sondern eine Mitteilung an ein Gerät, das nipp mit anderen teilt.** Er geht
  nur bei eigenem Anlass hinaus (`HeadsetSignalGate`), und der Ring schweigt bei
  Fremdbelegung. Damit entfielen auch die 13 Reports vom 10.09.2026, die ohne
  jeden Anruf hinausgingen — beim Start und bei **jedem** Audiogerätewechsel,
  weil jedes Anbinden in einem Report endete. ADR-028 Nachtrag 4.
- **Ein Zustandsspiegel, den auch die eigene Absicht beschreibt, erfindet
  Ereignisse.** `HeadsetCallControl.PushState` zog den Gabelzustand des Headsets
  nach, indem es ihn mit `SyncHook(imGespraech)` in genau das Feld schrieb, aus
  dem der Lese-Thread seine Flanken ableitet. Damit stand dort „abgenommen",
  sobald ein Gespräch verbunden war — **ohne dass das Gerät je eine Taste
  gemeldet hatte**. Und weil der Zustand aus der *Abwesenheit* der Hook-Usage
  abgeleitet wurde, war der nächste gewöhnliche Eingangsreport eine Flanke nach
  unten, die es physisch nie gab: **10 ms nach jedem Annehmen legte nipp wieder
  auf**, bei ausgehenden Anrufen 331 ms nach dem Verbinden. Der Beweis steckte
  im Abstand und darin, dass es auch bei einer Annahme **im Toast** geschah, wo
  niemand eine Taste berührt hatte. Ein Spiegel dessen, was ein Gerät gemeldet
  hat, wird nur aus Gerätemeldungen gefüllt; was nipp will, ist eine
  **Erwartung mit Ablauf** (`HookWatch`) — nicht dasselbe Feld. Gemessen am
  09.09.2026, Nachtrag zu ADR-028.
- **`HidD_SetOutputReport` ist der falsche Weg für Output-Reports — es hängt.**
  Am Jabra Engage 75 gemessen: **10,9 s, 13,8 s, 21,3 s und 83,2 s** für einen
  Report von drei Byte. Die Funktion nimmt die Control-Pipe; der reguläre Weg
  ist `WriteFile` über die Interrupt-Out-Pipe, und genau den ging auch HIDAPI —
  das Modul, dessen Entfernung aus dem SDK ADR-028 überhaupt ausgelöst hat.
  Nach der Umstellung: **3 Millisekunden**. Ein eigenes Handle dafür, denn ein
  `FileStream` ist nicht threadsicher und im Lese-Thread steht ein blockierender
  `Read`.
- **Und was daran hing, war keine Lampe.** Der Ring-Report erreichte das Gerät
  nie rechtzeitig — deshalb tat „das Headset aus der Ladeschale nehmen" nichts:
  das Gerät wusste nicht, dass es klingelt. Dazu läutete es nach dem Annehmen
  weiter, und die Taste wirkte „verzögert und unkontrollierbar". **Drei
  Meldungen aus dem Alltag, ein Aufruf.** Der Hinweis, der zählte: dieselbe
  Bedienung funktioniert in Bria am selben Headset — **wenn ein anderes
  Programm es kann, ist es kein Gerätefehler.**
- **Eine Schutzregel, deren Fenster von einer Latenz abhängt, ist nur so gut wie
  die Latenz.** Solange ein eigener Report unterwegs ist und 800 ms darüber
  hinaus, gilt jede Gabelmeldung als Antwort des Geräts und nicht als Absicht
  (`HookWatch`) — richtig bei 3 ms, und bei 83 Sekunden hätte dasselbe Fenster
  jeden Tastendruck verworfen. Die Protokollzeile nennt deshalb die **Dauer**:
  ohne sie waren „läutet weiter" und „nimmt nicht ab" zwei Fehler statt einer.
- **Und `HookSwitch` (0x20) ist an diesem Gerät kein Tastendruck, sondern ein
  Zustand, den das Gerät mitverhandelt.** Auf „ein Gespräch läuft" hin gibt das
  Engage 75 seinen Off-Hook-Zustand **auf**. Die Annahme, ein Gerät spiegele
  den gemeldeten Zustand, war der zweite Anlauf und auch falsch: die Antwort kam
  in der Gegenrichtung. **Was trägt, ist nicht „was hat das Gerät gemeldet",
  sondern „habe ich gerade selbst hineingeredet"** — das kann nipp beantworten,
  ohne über das Gerät etwas zu wissen.
- **Und die Bedeutung eines Tastendrucks gehört nicht an den Gerätezustand.**
  Dieselbe Wurzel hatte T82 („jeder zweite Druck falsch", nachdem ein Gespräch
  in der Oberfläche endete). Beides ist weg, seit die Frage „was heisst dieser
  Druck" allein aus den laufenden Anrufen beantwortet wird — klingelt es,
  annehmen; sonst das Gespräch im Vordergrund auflegen. Der globale Hotkey
  machte das seit immer so und hat nie ein Gespräch verloren; die Regel stand
  zweimal im Code, und die Fassung am Headset war die falsche. Jetzt einmal, in
  `HeadsetPolicy.Interpret`. Nebenwirkung, die zählt: ob ein Gerät seine Taste
  als Schalter oder als Momentan-Taster meldet, ist gleichgültig — und nipp
  läuft an drei Headsets.
- **Über empfangene HID-Reports stand nie eine Zeile im Protokoll.** Deshalb
  war „die Taste tut nichts" nicht von „hier kommt gar nichts an" zu
  unterscheiden, und der Fehler lag zwei Tage im Log ohne Spur. Auf Debug
  steht jetzt jeder Ein- und Ausgangsreport da, samt der Frage, ob das Gerät
  Usage `0x20` überhaupt führt; `tools\Test-Headset.ps1` wertet es aus und
  prüft den Befund gegen. **Dieselbe Lücke wie beim Symbol im Infobereich** —
  zum zweiten Mal.
- **Ein bestandenes „Auflegen" belegt keine funktionierende Taste.** T79 galt
  seit dem 07.09.2026 als bestanden, T80 (Annehmen) hatte nie ein Ergebnis —
  und in **keinem** Protokoll dieses Projekts steht je „Annehmen am Headset
  gedrueckt". Die Taste traf zufällig eine der beiden Richtungen. Wer eine
  Taste abnimmt, löst **beide** Bedeutungen einmal aus.
- **Ein HID-Gerät nummeriert seine Reports selbst.** Beim Jabra Link 400 ist
  die Report-Kennung 2. Kennung, Tasten und Lampen kommen aus dem
  Report-Deskriptor (`HidP_GetButtonCaps`, `HidP_GetUsages`,
  `HidP_SetUsages`), nie aus dem Quelltext. Und die Off-Hook-Lampe ist keine
  Anzeige: das Gerät führt seinen eigenen Gabelzustand, und wer ihn nicht
  nachzieht, hat ab dem ersten in der Oberfläche beendeten Gespräch **jeden
  zweiten Tastendruck falsch**.
- **Ein Klick auf das Symbol im Infobereich ist kein Mausereignis.** Der
  Doppelklick öffnete das Fenster nicht mehr, und der Handler dafür war da:
  `MouseEventReceived` mit `IconLeftDoubleClick`. Er trifft nur nie ein.
  H.NotifyIcon registriert das Symbol als `NOTIFYICON_VERSION_4`
  (`TrayIcon.Version` steht auf `Vista`, mit **privatem** Setter — nicht
  umstellbar), und in diesem Modus schickt die Shell keine Mausnachrichten
  mehr, sondern `NIN_SELECT`. Die Bibliothek meldet das als
  **`KeyboardEvent.Select` über `KeyboardEventReceived`** — ein ganz anderes
  Ereignis; einen Doppelklick gibt es dort begrifflich nicht. Nachgemessen,
  indem die Nachrichten von Hand an das Nachrichtenfenster geschickt wurden
  (`CallbackMessageId` ist `0x400`, nicht `0x800`): `WM_LBUTTONDBLCLK` ergibt
  `IconDoubleClick` **und** `IconLeftDoubleClick`, `NIN_SELECT` ergibt beim
  Mausereignis **nichts**. Beide Ereignisse sind jetzt abonniert, und jedes
  empfangene steht auf Debug im Protokoll — ohne das war „der Doppelklick tut
  nichts" nicht von „hier kommt gar nichts an" zu unterscheiden.
- **Und es kommt nicht auf dem UI-Thread an.** H.NotifyIcon führt für sein
  Symbol ein eigenes Nachrichtenfenster mit eigener Pumpe. `AppWindow.Show()`
  von dort aus wirft `COMException: „Unzulässiges Fenster. Es gehört zu einem
  anderen Thread."` — und das Fenster bleibt weg. `App` reicht den Aufruf
  jetzt über die `DispatcherQueue`, wie `OnRedirectedActivation` es von Anfang
  an tat. Verraten hat es erst eine Protokollzeile im Rückfallpfad: der
  Win32-Weg (`ShowWindow` + `SetForegroundWindow`) hatte das Fenster gezeigt
  und dabei aufgeschrieben, dass der reguläre Weg gescheitert war. **Ein Weg,
  dessen Erfolg niemand prüft, fällt genau dann aus, wenn er gebraucht wird** —
  und dieser hier ist der einzige zurück ins Fenster (§10).
- **Beim Messen von Fenstersichtbarkeit ist `Process.MainWindowHandle` eine
  Falle.** Für einen Prozess ohne sichtbares Hauptfenster liefert es **0**, und
  `IsWindowVisible(0)` ist immer `false`. Damit „bewies" ein Test zweimal einen
  Fehler, den es nicht gab (`ShowFromTray` sei kaputt). Das Handle gehört über
  `EnumWindows` und die Fensterklasse geholt (`WinUIDesktopWin32WindowClass`
  für das Fenster, `H.NotifyIcon_*` für das Nachrichtenfenster) — oder vor dem
  Verstecken einmal gemerkt.
- **Ein Logo, das nicht nachkommt, liegt an drei Stellen fest — keine davon
  ist der Code.** Der Explorer-Symbolcache (ein angepinnter Verweis liest das
  Symbol nicht neu, solange der Pfad gleich bleibt), ein **verwaistes
  registriertes Paket** (zeigt auf ein Verzeichnis ohne `AppxManifest.xml`,
  weil der letzte Build unpackaged war — Windows behält dann seine gecachten
  Kachelbilder), und fehlende Zielgrössen: für eine angepinnte **packaged** App
  liest Windows `Square44x44Logo.targetsize-<N>_altform-unplated.png`, nicht
  `Square44x44Logo.png`. Davon lag lange nur die 24er im Paket. Die Reihenfolge
  bei der Suche: zuerst prüfen, **wie** gestartet wurde. Rezepte in
  `docs/packaging.md`.

#### Aus `CLAUDE.md` hierher, 04.12.2026 — Windows-Integration

- **nipp teilt das HID-Call-Control-Interface mit anderen Programmen — auch der
  Bericht, der aufräumt, ist ein Eingriff** (`HeadsetSignalGate.Erlaubt`,
  ADR-028 Nachtrag 4, ADR-068). Am 14.09.2026 war es der **Abschlussbericht beim
  Ablehnen**, der ein Teams-Meeting beendete, nicht der Ring. Verschwiegene
  Berichte werden auch nicht zurückgenommen — daran hängt `jeGemeldet`.
- **Ob ein anderes Programm das Gerät hält, sagt die Audio-Sitzung, nicht der
  Gabelzustand** (ADR-068). `HookWatch.Fremdbelegung` erkennt nur einen fremden
  **Anruf**; in einem Teams-**Meeting** meldet das Jabra durchgehend
  «aufgelegt». `AudioSessionWatch` fragt stattdessen, ob ein fremder Prozess
  eine aktive Sitzung hält — **im Zweifel frei**, denn ein Fehler an der
  Audio-Schnittstelle darf kein Headset ohne Lampen bedeuten. **Das eigene
  Gespräch schlägt die Fremdbelegung:** wer annimmt, hat entschieden; ein
  klingelnder Anruf ist noch keine Entscheidung.
- **Ein anklopfender Anruf beeinträchtigt das laufende Gespräch nicht**
  (ADR-084, 30.11.2026, auf Dominics Wunsch «ich möchte immer am ersten Call
  bleiben»): weder Headset-Taste noch globales Kürzel noch automatische Annahme
  halten den ersten Anrufer. Das tut nur ein ausdrücklicher Druck auf «Annehmen
  und halten» oder «Makeln». (Anlass und Chronologie: `docs/stand.md`, 30.11.2026.)
- **Die Log-Klasse der Windows-Integration heisst `WindowsIntegrationLog`**
  (`WindowsIntegration.cs` und `GlobalHotkeyService.cs` teilen sie sich), **nicht
  `IntegrationLog`** — dieser Name gehört zur Integrationsplattform, deren sechs
  Log-Klassen in `Integrations/IntegrationLogs.cs` liegen (`CallerContextLog`,
  `CardLog`, `CardDesignerLog`, `CatalogLog`, `ConnectorLog`,
  `ContactSearchLog`). Eine Klasse `IntegrationLog` gibt es nicht; hier stand es
  vier Wochen lang so, als gäbe es sie (nachgesehen am 08.10.2026).
- **Der Startanlass hat zwei Haken, und einer allein genügt nicht.**
  `OnFirstRun` feuert nach einer **Installation**, `OnRestarted` nach einem
  **Update**; beide setzen nur `Program.Anlass`, `App` zeigt die Sprechblase,
  sobald das Symbol im Infobereich steht — angezeigt wird in den Haken selbst
  nichts, sie liegen vor WinUI. Wer nur den ersten setzt, schweigt nach
  **jedem** Update; am 14.09.2026 fiel das erst auf, als der Dialog weg war und
  gar nichts mehr zu sehen blieb.
- **Ein Update läuft still, und dass nipp sich beendet, ist nipps Aufgabe.**
  `ApplyUpdatesAndRestart` bringt ein eigenes Fortschrittsfenster **mit
  OK-Knopf** mit, und dieser Knopf bricht die Installation ab. Deshalb
  `WaitExitThenApplyUpdates(…, silent: true, restart: true)`: der Vorgang wartet
  auf das Ende des Prozesses. Herbeigeführt über `UpdateService.RestartRequested`,
  das `App` in die eigene Abmeldung führt — ein Prozess, der seine DLLs offen
  hält, lässt jedes Update scheitern. **Der Einstiegspunkt ist
  `Nipp.App/Program.cs`:** `DISABLE_XAML_GENERATED_MAIN` schaltet die generierte
  Main ab, `VelopackApp.Build().Run()` muss vor jeder WinUI-Initialisierung
  laufen, die Startlogik bleibt `XamlGeneratedProgram.XamlGeneratedMain()` —
  nachgebaut wäre sie eine zweite Wahrheit. **Nichts Wartendes davor**, sonst
  startet nipp nicht.

### Konfiguration, Karten und Modelle

- **Ein `[JsonConverter]` an einer Eigenschaft schlägt den Konverter aus den
  Optionen.** Die Enums der Integrationsdatei trugen
  `[JsonConverter(typeof(JsonStringEnumConverter))]` **ohne** Benennungsregel,
  während der Store seine Optionen mit `CamelCase` aufsetzte — nipp schrieb
  `"Bearer"` und `"ActiveExpanded"`, wo jede Vorlage `"bearer"` zeigt.
  **Aufgefallen wäre das nie:** Enums werden unabhängig von der Schreibweise
  gelesen, eine von Hand geschriebene Vorlage lief, eine ausgegebene Datei
  lief, und dass beide verschieden aussahen, merkte nur, wer sie
  nebeneinanderlegte. Jetzt `CamelCaseEnumConverter`, und die JSON-Optionen
  liegen an **einer** Stelle (`IntegrationJson`) statt in zwei Kopien, von
  denen einer der Enum-Konverter fehlte.
- **`WhenWritingNull` verliert die Bedeutung von `null`, wenn die Vorgabe nicht
  `null` ist.** `CardField.EmptyText = null` heisst „die Zeile verschwindet";
  die Vorgabe ist `"—"`. Beim Speichern fiel das `null` weg, beim Lesen griff
  die Vorgabe — **eine Karte änderte auf dem Weg durch die Datei ihr
  Verhalten**, und die mitgelieferten setzen `null` sechsmal. Dieselbe Falle
  steckte in `SearchContactsCapability.TimeoutMs`. Wer ein Feld hat, bei dem
  `null` etwas bedeutet und die Vorgabe etwas anderes ist, schreibt
  `[JsonIgnore(Condition = JsonIgnoreCondition.Never)]` daran.
- **Ein Rückweg, der seinen Eingang unverändert ausgibt, passt auf alles.**
  `DraftValueMode.Field` gibt seinen Text unverändert aus und war damit ein
  gültiger Rückweg für **jeden** Ausdruck — `Expression` war nie erreichbar.
  Zeichengleich war es trotzdem, der Fehler also unsichtbar; erst der
  Eigenschaftenbereich hätte `concat(a, ' ', b)` als „Feld" mit diesem Namen
  angeboten. Wer eine Zeichenkette in Formulare zerlegt, prüft den Rückweg
  **zeichengleich** — und muss dann noch prüfen, dass die Kandidaten nicht
  alles fressen.
- **Nicht alles, was konfigurierbar sein soll, lässt sich lesbar
  konfigurieren.** Der Toast setzt seine erste Zeile aus drei Werten zusammen
  und lässt Teile weg; als Karte wären das drei
  `concat(if(isEmpty(...)))`-Ungetüme, im Editor nur als „Ausdruck"
  bearbeitbar. Die bewährte Fassung bleibt deshalb Code, und eine eingerichtete
  Karte **ersetzt** sie (ADR-034). Der Grundsatz „die mitgelieferten Karten
  sind gewöhnliche Beschreibungen" gilt für die beiden anderen Arten
  unverändert.
- **Eine Angabe, die nur die erste nimmt, versteckt den Rest vollständig.**
  `Contact.PrimaryNumber` ist `Numbers[0]`. `ContactRow` gab nur die weiter,
  und damit war die Mobilnummer eines CRM-Kontakts in der ganzen
  Oberfläche unerreichbar — Liste **und** Vorschlagsliste im Wählfeld. Das
  Mapping war die ganze Zeit richtig; gesucht wurde der Fehler dort. Wenn ein
  Modell eine Liste führt und die Oberfläche ein Feld zeigt, ist die Frage
  nicht ob, sondern wo etwas verlorengeht.
- **Ein Name, der wie eine Antwort klingt, ist keine.**
  `CallInfo.DisplayLabel` hiess wie die Antwort auf „wie heisst der Anrufer",
  stand am zentralsten Typ der Telefonie — und kannte keine Kontakte. Sein
  Kommentar sagte es sogar („solange kein Kontakt aufgelöst ist"), nur las ihn
  niemand mehr: der Name allein reichte, um ihn überall einzusetzen. Bei
  eingehenden Anrufen kaschierte der Anzeigename der Anlage die Lücke, bei
  **ausgehenden** stand deshalb die blosse Nummer in Kopfzeile, Makel-Liste,
  Toast und Infobereich. **Wer einer Eigenschaft einen Namen gibt, der mehr
  verspricht als sie hält, baut die nächste Fehlersuche ein.** Gelöscht mit
  ADR-043; die Frage beantwortet jetzt `CallPartyResolver`, und zwar zweimal
  verschieden — „Name oder nichts" und „nie leer" sind nicht dieselbe Frage.
- **Ein Windows-Toast nimmt drei Textzeilen, nicht mehr.** Plus die
  Attributionszeile, die klein und grau darunter steht. Was nicht passt,
  schneidet Windows mitten im Wort ab. Und was darin steht, **bleibt im
  Benachrichtigungscenter liegen**, bis jemand es wegklickt — bei
  Gesprächsinhalten ist das eine Entscheidung, keine Anzeige (ADR-030,
  ADR-027). Der Toast wird deshalb beim Anrufende entfernt.

#### Aus `CLAUDE.md` hierher, 04.12.2026 — Konfiguration

- **Wo nipp seine Daten ablegt, entscheidet genau eine Stelle: `NippPfade`**
  (ADR-079) — `%LOCALAPPDATA%\bv2\nipp`, **nicht** `…\nipp`. Der Herstellerordner
  ist kein Schmuck: Velopack packt mit `packId nipp` und installiert nach
  `%LOCALAPPDATA%\nipp`. Lagen die Daten dort, fand das Setup sein eigenes
  Verzeichnis vor und fragte, ob es überschreiben solle — **eine Installation war
  damit auf jedem Rechner unmöglich, auf dem nipp schon einmal gelaufen war**,
  und eine Deinstallation hätte die Anrufliste mitgenommen. Der Pfad stand vorher
  an **elf** Stellen von Hand im Code. **Die Einstellungen ziehen nicht mit** und
  bleiben unter `%APPDATA%\nipp`: dorthin installiert Velopack nicht, dort gab es
  nie einen Konflikt. `DatenUebernahme` holt Altbestand einmalig herüber — sie
  **wirft nie** (sie läuft in `Program.Main`, vor dem Protokoll und vor WinUI),
  verschiebt statt zu kopieren und lässt stehen, was am Ziel schon liegt.
- **Was der Benutzer selbst eingestellt hat, überschreibt kein Profil**
  (ADR-054). `NippSettings.UserOverrides` führt die Pfade; eingetragen wird an
  **einer** Stelle, in `SettingsService.Write`. Das Profil speichert über
  `SaveFromProfile` und vermerkt nichts — sonst gälte sein eigener Wert sofort
  als Benutzerentscheidung. Eine **Sperre** gewinnt immer und löscht die
  Markierung. Welche Pfade es gibt, steht in `ProvisioningCatalog` und **nur
  dort**; `nippprov` liest dieselbe Liste.
- **Wer ein Provisionierungsprofil einspielt, sichert die Geheimnisdatei mit**
  (A1-9). Ein Profil mit `<accounts>` **ersetzt die Kontenliste und nimmt die
  gespeicherten Passwörter mit**; `settings.json` zurückzuspielen holt sie nicht
  zurück, und nipp meldet danach «Zugangsdaten abgelehnt». **Das hat zweimal eine
  Anmeldung gekostet — am 17. und am 21.09.2026**, das zweite Mal, obwohl diese
  Warnung schon in `CLAUDE.md` stand und von demselben geschrieben war, der sie
  dann übersah. Deshalb steht die Vorsicht seit dem 21.09.2026 nicht mehr nur
  dort: `Sichern-Und-Zuruecksetzen.ps1` im Aufbau sichert die Datei mit und spielt
  sie zuerst zurück, und **nipp sagt es selbst** — fehlt das Passwort, nennt die
  Anmeldemeldung genau das.
- **Eine Anbietervorlage ist genau eine Datei, und der Leser lehnt ab**
  (ADR-040). **Was in einer fremden Datei steht, hat niemand geprüft:** ein Wert,
  der wie ein Geheimnis aussieht, ist ein Ablehnungsgrund, und `Enabled` wird
  beim Lesen auf `false` normalisiert. Wer das umgeht, gibt Zugangsschlüssel
  weiter oder lässt nipp beim ersten Anruf eine Adresse fragen, die niemand
  gesehen hat.
- **Zwei Zeitgrenzen auf dieselbe Dauer heben sich auf** (A1-8). Eine Suche in
  einer fremden Quelle läuft durch **zwei** Stellen, die beide aus
  `Traits.Timeout` eine eigene `CancellationTokenSource` machen:
  `ContactSearchService.AskAsync` und, eine Ebene tiefer,
  `IntegrationHttpClient`. Löst die äussere zuerst aus — sie ist die ältere —,
  sieht es unten aus wie **«von aussen abgebrochen»**, obwohl niemand abgebrochen
  hat; und dieser Fall schweigt bewusst: keine Meldung, keine Protokollzeile,
  kein Fehlschlag für den Schutzschalter. **Aufgelöst am 21.09.2026 an der
  unteren Stelle:** der HTTP-Zugang prüft beim Abbruch zuerst, ob **seine eigene**
  Zeitgrenze ausgelöst hat — die genauere Aussage gewinnt. **Die obere
  Zeitgrenze grosszügiger zu machen war der naheliegende und falsche Griff:** für
  einen Provider ohne eigene Zeitgrenze ist sie die einzige, ein Aufschlag
  verlängert nur die Wartezeit; ein bestehender Test hat das sofort gefangen.
  Beide Stellen tragen denselben Kommentar.
- **Wo ein Dienst gleich zwei Quellen für dieselbe Entscheidung hat** — die
  Kennung einer Nebenstelle (`TeamContactSource.IdOf`) hängt am **Inhalt**, nie
  am Platz; `IdsOf` ist die einzige Stelle, die den Zähler bildet (ADR-042, siehe
  «Eine Kennung, die einen Index enthält, ist keine»). `TeamOrder.ApplyLayout`
  schreibt Gruppe und Reihenfolge zusammen und endet mit `TeamGroups.Normalize` —
  die Invariante aus ADR-041 ist damit eine Eigenschaft des Ergebnisses und kein
  Vertrag, an den sich Aufrufer erinnern müssen.
- **Die Namen der beiden bv2-eigenen Systeme stehen nicht mehr im Repo**
  (`PublicRepositoryTests`, ADR-059). Wer eine Erfahrung aufschreibt, nennt die
  **Art** des Systems («das CRM», «das Gesprächsjournal») und die
  Beispielkennung (`crm`, `journal`) — der Erfahrungswert gehört erhalten, der
  Systemname nicht. **Seit dem 13.09.2026 stimmt der Satz auch:** der Wächter sah
  die dreizehn Pläne im Wurzelverzeichnis nie, und beim Umzug nach `docs/plans/`
  meldete er 67 Stellen. Dasselbe gilt für den Hostnamen der Anlage.
- **Outlook-Kontakte: es bleibt bei COM** (ADR-018, §22.4). Die
  Entwicklungsmaschine hat das **neue** Outlook (`olk.exe`,
  `Microsoft.OutlookForWindows`); es bietet **kein COM** an — es gibt kein
  `Outlook.Application` und keinen ROT-Eintrag. Der Weg aus §8.4 ist dort nicht
  kaputt, sondern nicht vorhanden. Microsoft Graph wurde erwogen und
  **zurückgestellt**, weil die Entra-App-Registrierung einen Administrator bindet
  und Wochen dauert; Team-Nebenstellen und die Suche im CRM decken den Alltag ab.
  ADR-009 bleibt in seiner Wahl gültig; **seine Begründung** («lohnt sich nicht,
  solange nipp intern läuft») ist durch ADR-018 ersetzt, weil sie eine Annahme
  enthielt, die nicht mehr trägt.

### Bauen, Tests und Werkzeug

- **Wer die Oberfläche mit der Maus misst, braucht drei Dinge, und jedes
  einzelne lässt den Klick ins Leere gehen** (24.09.2026, beim Nachholen von
  T311 und der Ziehvorschau gemessen). Alle drei sehen gleich aus: das
  Programm reagiert scheinbar nicht.
  **Erstens DPI.** Windows steht hier auf 150 %. Ein Prozess ohne
  DPI-Bewusstsein bekommt von `SetCursorPos` nicht die Koordinaten, die er
  hineingibt — gesetzt auf (1766, 1496), gelandet bei (1840, 1475). Bei
  grossen Knöpfen bleibt der Versatz im Ziel, bei einem Reiter am Rand nicht.
  `SetProcessDPIAware()` einmal je Prozess, und die Rechtecke aus UI
  Automation stimmen wieder.
  **Zweitens der Vordergrund.** Das Fenster der Konsole, aus der gemessen
  wird, steht bei jedem Befehl selbst im Vordergrund; der Klick landet dann
  dort. Genau das steckte hinter dem Satz «ein Mausklick auf die errechnete
  Stelle landete in einem fremden Fenster», an dem T311 am 22.09.2026
  liegenblieb — es war kein fremdes Programm, es war das eigene Terminal.
  **Drittens echte Eingabeereignisse.** `SetCursorPos` setzt den Zeiger, aber
  ein Zug entsteht daraus nicht: WinUI zählt die acht Pixel aus ADR-065 an
  Zeigerereignissen, die den Eingabestapel durchlaufen. Erst `SendInput` mit
  absoluten Koordinaten zieht wirklich.
  Alle drei stehen jetzt in `tools/Test-Ui.ps1` (`Set-NippVordergrund`,
  `Invoke-NippKlick`, `Invoke-NippZug`) — **und die vierte Stolperstelle ist
  gar keine des Werkzeugs:** Team-Zeilen lassen sich nur im
  **Umsortier-Modus** ziehen, und ohne ihn bleibt jeder Zug folgenlos, ohne
  Fehler und ohne Protokollzeile.
- **Ein Test, der Fehlalarme liefert, wird abgeschaltet und schützt dann
  nichts.** Der erste Anlauf von `UserTextTests` las ganze Zeilen und meldete
  zwei Dutzend Kommentare; der zweite suchte `ae|oe|ue` als Buchstabenfolge und
  meldete «zuerst», «Steuer» und «genauer». Was trägt, ist eine **Wortliste**
  der Formen, die in diesem Projekt wirklich aufgetreten sind — sie hat keine
  Fehlalarme und wächst um einen Eintrag, wenn jemand eine neue findet.
  Dasselbe beim Kontrasttest: 4,5:1 für **alles** meldete Trennlinien, also
  ordnet jetzt eine Tabelle jede Farbe ausdrücklich ein.
- **Ein Skript, das Code schreibt, frisst Backslashes.** Beim Einsetzen eines
  Regex-Musters wurde aus `\b` ein **Backspace-Zeichen** (0x08), und das Muster
  stand danach buchstäblich als `@"<BS>(nonce|…)"` im Quelltext. Es passte auf
  nichts, der Build war grün, und die Tests meldeten nur «nicht maskiert».
  Gefunden hat es erst `cat -A` auf der Attributzeile. **Wer ein Muster über
  ein Skript einsetzt, liest die erzeugte Zeile byteweise nach** — nicht das
  Skript.
- **`SqliteConnection.Dispose` schliesst die Datei nicht, es gibt sie an den
  Pool zurück.** Eine kaputte `history.db` liess sich deshalb nicht zur Seite
  legen: `File.Move` traf auf ein offenes Handle. Der Test dazu lief **einzeln
  grün und im vollen Lauf rot** — genau das Zeitverhalten, das ein Pool
  erzeugt. `SqliteConnection.ClearPool` vor dem Zug.

- **Ein Editor gehört in den Kern, nicht ins Fenster.** `Nipp.App` hat kein
  Testprojekt, und ein Editor hat mehr Zustand als alles andere: Auswahl,
  Einfügen, Verschieben, Rückgängig, Prüfung, Vorschau. Rückgängig über
  **Schnappschüsse** und nicht über umgekehrte Befehle — eine Karte hat zwanzig
  Bausteine, ein Schnappschuss kostet nichts, und man kann ihn nicht falsch
  zurücklegen.
- **Eine `.gitignore`-Regel kann Quellcode verschlucken, und lokal merkt es
  niemand.** `secrets/` stand dort für Zugangsdaten und traf den Quellordner
  `Services/Integrations/Secrets/` mit: **`IntegrationSecrets.cs` war seit ihrem
  ersten Tag nie eingecheckt.** Hier baute alles — die Datei lag ja da. Der
  erste frische Klon (GitHub Actions, 07.09.2026) brach mit zehn Compilerfehlern
  ab, und **keiner zeigte auf die fehlende Datei**: gemeldet wurden die
  Verwender eines Namensraums, den es dort nicht gab. Wer so eine Meldung sieht,
  prüft zuerst `git ls-files`, nicht die Verwender. Muster für Ablageordner
  gehören verankert (`/secrets/`), und eine Ausnahme mit `!` hilft nicht, wenn
  schon das Verzeichnis ausgeschlossen ist. `RepositoryCompletenessTests` prüft
  das jetzt.
- **Eine Ersetzung über das ganze Repo trifft auch Bezeichner.** Beim
  Entfernen zweier Systemnamen (ADR-040) wurde aus dem Namen eines Testfeldes
  mitten im Code ein ganzer Satz — der Compiler fing es, aber erst nach sechzig
  Dateien. Und was er
  **nicht** fängt, ist der Fliesstext: „nicht aus das CRM", „die das
  CRM-Suche". Wer so etwas macht, baut danach einmal, liest den Diff auf
  Grammatik durch und lässt einen Wächter zurück (`PublicRepositoryTests`) —
  sonst kommt der Name innerhalb eines Monats zurück.
- **`settings.json` ist PascalCase, `integrations.json` camelCase.**
  `SettingsService` setzt keine Benennungsregel, `IntegrationJson` schon. Ein
  Test, der eine „alte settings.json" in camelCase nachbaut, ist deshalb grün,
  ohne je eine echte Datei zu beschreiben: er lädt schlicht null Einträge, und
  genau das prüft er dann. Wer eine Datei nachbaut, sieht vorher in eine echte.
- **`System.Threading.Lock` gibt es erst ab .NET 9.** Hier ist .NET 8 LTS
  festgelegt (§4); `private readonly Lock _gate = new()` baut nicht. `object`
  nehmen.
- **`dotnet format` auf Solution-Ebene richtet in diesem Repo Schaden an.** Es
  zieht in `SipService.cs` einen `using`-Alias über den Kommentar, der ihn
  erklärt, und entfernt BOMs in sechzig unbeteiligten Dateien. Nur die eigenen
  Dateien formatieren.
- **Das deutsche Anführungszeichenpaar endet mit einem geraden `"` — und das
  beendet den String.** In diesem Projekt stehen Benutzertexte in XAML und C#
  (ADR-021), und geschrieben werden sie als `„Text"`. Das Schlusszeichen ist
  ASCII: in einem C#-Literal endet dort die Zeichenkette, in einem
  XAML-Attribut das Attribut. Der Compiler meldet dann `CS1002 ; erwartet`
  beziehungsweise `WMC9997`, und **beide Meldungen zeigen auf die Folgezeile**,
  nicht auf das Zeichen. Am 11.09.2026 viermal zugeschlagen. In Meldungen, die
  im Code stehen, deshalb `«…»` nehmen — in Markdown und in XML-Kommentaren
  bleibt `„…"` richtig.
- **Kein Backslash in einer `[LoggerMessage]`-Vorlage.** Der Quellgenerator
  übernimmt den Text unverändert in ein Literal, und `\s` ist dort eine
  ungültige Escapesequenz (CS1009). Schrägstriche nehmen.
- **Eine Wanderung fragt die Tabelle, nicht die Fassungsnummer.** `history.db`
  hat am 07.09.2026 ihre erste bekommen (`seen_at`, Fassung 2). Der naheliegende
  Weg — bei `user_version < 2` ein `ALTER TABLE` — ist an einer Stelle falsch,
  die man beim Schreiben nicht sieht: eine **frisch angelegte** Datei bringt die
  Spalte schon aus `CREATE TABLE` mit und steht trotzdem auf `user_version 0`.
  Das `ALTER TABLE` wäre dort ein „duplicate column name" — beim **ersten Start
  auf einem neuen Gerät**, also ausgerechnet dort, wo nichts zu wandern war.
  `PRAGMA table_info` fragen; der Weg ist dann unabhängig davon, wie die Datei
  in ihren Zustand gekommen ist. Und: die Anrufliste ist die einzige
  Nutzerdatei, die nipp **nicht** wiederherstellen kann — vor dem ersten Lauf
  am Gerät kopieren.
- **Eine Protokollzeile, die eine Ursache nahelegt, die sie nicht gemessen hat,
  ist schlechter als keine — zum zweiten Mal.** Seit nipp zwei systemweite
  Kürzel anmeldet, stand untereinander: «Tastenkuerzel Ctrl+Shift+A ist bereits
  von einer anderen Anwendung belegt» und «Tastenkuerzel abgeschaltet». Die
  zweite Zeile gehörte zum **zweiten** Kürzel — dem leeren Stummkürzel, das
  nipp erwartungsgemäss nicht anmeldet — und las sich wie die Folge der ersten.
  Wer mehrere gleichartige Dinge protokolliert, schreibt in **jede** Zeile,
  welches gemeint ist; und zwar in der Sprache der Oberfläche («stumm
  schalten»), nicht als Bezeichner, denn das Protokoll landet beim Support.
  Dasselbe Muster wie beim Rufton, wo eine Zeile «die Gegenstelle schickt Early
  Media ohne Audio» behauptete, obwohl beide Male Audio da war.
- **Ein Wächtertest, der anschlägt, wird begründet erweitert und nicht
  umgangen.** `HistoryStoresNoContextTests` zählt die erlaubten Spalten der
  Anrufliste auf und meldete `seen_at`. Er hatte recht zu fragen; die Antwort
  („ein Zeitstempel, kein Gesprächsinhalt — ADR-027 ist nicht berührt") steht
  jetzt als Kommentar an der Liste. Wer sie ohne Satz erweitert, nimmt der
  nächsten Änderung die Prüfung.
- **Tests nie auf `%APPDATA%` oder `%LOCALAPPDATA%`.** Ein `dotnet test` hat
  das SIP-Konto des Benutzers samt Passwort gelöscht. `SettingsService`,
  `SecretStore` und `DiagnosticsBundle` nehmen den Pfad per Konstruktor;
  `TestIsolationTests` erzwingt es.
- **Unpackaged immer mit `-t:Rebuild`** bauen — ein inkrementeller Build
  stirbt mit REGDB_E_CLASSNOTREG (docs/packaging.md).

#### Aus `CLAUDE.md` hierher, 04.12.2026 — Bauen und Werkzeug

- **Der Build, der Compiler und Tests prüft, erzeugt keine startbare App.**
  `.\build.ps1 build Nipp.sln -c Debug` — wer nipp danach startet, sieht es
  **sofort sterben**, mit `REGDB_E_CLASSNOTREG` im Ereignisprotokoll und **ohne
  eine einzige Zeile im eigenen Protokoll**: der Fehler fällt im
  Modul-Initialisierer des Windows App SDK, vor jedem eigenen Code. Zum Starten
  gehört `build src\Nipp.App -c Debug -p:WindowsPackageType=None -t:Rebuild` —
  **beides**: ohne `-t:Rebuild` warnt `build.ps1`, und die App stirbt trotzdem.
  Am 16.09.2026 hat genau diese Zeile eine halbe Stunde gekostet — gesucht wurde
  der Fehler im frisch umgebauten XAML, und er lag im Build-Befehl, der in
  `CLAUDE.md` stand.
- **Ein Kommentar, der eine Ursache behauptet, nennt die Messung** (W2.7,
  Befund A8) — die Fälle, in der Reihenfolge, in der sie auffielen:
  - *Zum dritten Mal am 13.09.2026, und damals stand der Satz in einem ADR:*
    ADR-042 behauptete, WinUI hänge eine gezogene Zeile selbst um. Niemand
    hatte es geprüft, es stimmte nicht, und das Ziehen zwischen Gruppen hat
    deshalb nie funktioniert — gemerkt hat es niemand, weil der Fehlerfall
    schwieg (ADR-065). **Ein ADR ist keine Messung.**
  - *Zum vierten Mal am 25.09.2026, und diesmal stand die Annahme zusätzlich als
    grüner Test da* (ADR-075): «Der Fall, den es nie geben darf: das SDK spielt
    bei `OutgoingRinging` selbst, und ein zweiter Ton darüber wäre lauter, nicht
    deutlicher.» Niemand hatte es gemessen; tatsächlich hängt das SDK seinen
    Ruftonstrom an eine **Leersenke**, und beim Rauswählen war es still. **Ein
    Test, der eine Annahme festhält, macht sie nicht wahr — er schützt sie**,
    und zwar besser als ein Kommentar.
  - *Zum fünften Mal am 08.10.2026, diesmal ein Hinweis an den Benutzer:* in den
    Einstellungen stand seit P5, die Echounterdrückung schalte sich bei 8 kHz
    ab — «eine Eigenschaft des SDK, keine Fehlfunktion». Die erste Hälfte war
    gemessen und stimmte; die zweite war eine Annahme, und sie hat die Frage aus
    ADR-006 Punkt 2 **einen Monat lang beantwortet aussehen lassen**, obwohl dort
    ausdrücklich stand, was noch zu prüfen sei. Es brauchte eine Zeile Code.
    **Ein erklärter Mangel wird nicht mehr gesucht** — in einen solchen Satz
    gehört, was gemessen ist, und sonst nichts.
  - *Zum sechsten und siebten Mal am 12.10.2026, an einem Abend und gegen die
    eigene Messung.* Erst hiess es «der Velopack-Stub reicht das Argument nicht
    durch» — tatsächlich wartete die Probe nach dem Start nur vier Sekunden, und
    der Weg über den Stub muss erst einen Prozess starten. Dann «Bria in HKLM
    fängt `tel:` ab» — tatsächlich scheitert auch `sips:`, das **nur nipp**
    beansprucht. **Beide standen schon als Befund im Repo**, beide waren in
    dreissig Sekunden zu widerlegen. Die Lehre ist nicht «vorsichtiger
    formulieren», sondern: **eine Messung, die nichts findet, ist erst dann ein
    Befund, wenn eine zweite Messung zeigt, dass sie etwas hätte finden
    können.** Eine Wartezeit, die beim schnellsten Weg reicht, reicht beim
    langsamsten nicht — **nicht der Messwert, sondern das Ausbleiben ist die
    gefährliche Beobachtung.**
  - Und der Ursprung: der Kommentar am `GroupStyle.Panel` (siehe «WinUI») und
    «die Gegenstelle schickt Early Media ohne Audio» (siehe «Audio»).
- **Eine gemessene Zahl kann richtig sein und trotzdem die falsche Frage
  beantworten** (16.09.2026, `docs/plans/AUDIOQUALITAET-PLAN.md`). Der
  Rauschfilter stand in der Filterstatistik bei «77 bis 87 Prozent» — das ist
  der Anteil **an der Filterkette**, und daraus wurde erst «der Filter ist zu
  teuer». Sein **Mittel** lag bei 0,7 bis 0,9 ms von 10 ms, sein Maximum in vier
  von sechs Gesprächen unter 6,2 ms; nur zweimal schoss es auf 77 ms. Das ist
  kein Rechenaufwand, sondern ein Stillstand — und die Konsequenz aus der ersten
  Lesart (den Filter im Standard abschalten) hätte jeden ausgelieferten
  Arbeitsplatz verschlechtert. Die zugehörige Zeile für die x64-Maschine:
  `MSNoiseSuppressor`, `max` in `FILTER USAGE STATISTICS` — bleibt er unter 6 ms,
  war es die Emulation und T38 ist beantwortet.
- **Die Versionsnummer wird beim Release gezogen** (08.10.2026). `VersionPrefix`
  in `Directory.Build.props` und `Release-Nipp.ps1 -Version` tragen dieselbe
  Zahl; am 08.10.2026 stand dort 0.9.2, während draussen v0.9.13 lief, und ein
  lokaler Build meldete im Protokoll eine Version, die dreizehn Releases alt
  aussah. **Der Kommentar in der Datei warnte wörtlich davor** und hat es nicht
  verhindert, weil er nicht sagte, *wann* zu ziehen ist; seit dem 09.10.2026
  steht es dort. Auch als Beispiel für `-Version` stand hier bis zum 08.10.2026
  `0.9.0`, zu dem Zeitpunkt dreizehn Releases alt.
- **`-SkipBuild` überspringt nur den Publish, nicht das Paketieren**
  (24.09.2026). `vpk pack` läuft danach trotzdem und bricht ab, sobald im
  Ausgabeverzeichnis schon ein Release dieser Version liegt: *«There is a
  release in channel win-stable which is equal or greater to the current
  version»*. Ein fertig gebautes Paket nur **hochladen**: direkt `vpk upload
  github` mit denselben Argumenten wie das Skript und **mit dem x64-Host**. Der
  andere Weg wäre, die 0.9.x-Dateien im Ausgabeverzeichnis vorher wegzuräumen.
  **Der hochgeladene Feed ist absichtlich klein:** `releases.<kanal>.json` am
  Release trägt nur die Assets **dieses** Releases (rund 500 Bytes), während die
  Fassung in `dist\releases` die ganze Historie führt — seit 0.9.6 so, kein
  halber Upload. **Ein Fix am Update-Pfad liefert sich nie selbst aus:** den
  Vorgang führt die **laufende** Fassung aus; wer das nicht bedenkt, baut drei
  Fassungen und hält den Fix für kaputt.
- **Das SDK-ZIP liegt im eigenen Abhängigkeits-Repo** (ADR-069, 17.09.2026). Ab
  dem 07.09.2026 lag bei `download.linphone.org` unter derselben Adresse und
  derselben Versionsnummer **eine andere Datei** — 198 342 Bytes mehr, ein
  stilles Neuablegen desselben Release. Damit brach jeder CI-Lauf im öffentlichen
  Repo an der Prüfsumme ab, **siebzehn Läufe lang vom ersten Commit an**, und
  zwar bevor `PublicRepositoryTests` lief: die letzte Kontrolle vor der
  Öffentlichkeit hat seit dem Repo-Wechsel nur noch lokal gegriffen. **Die
  Prüfsumme nachzuziehen wäre die falsche Antwort gewesen** — sie ist die
  Kontrolle dagegen, dass ein unbesehen verändertes SDK in den Build kommt
  (dieselbe Überlegung wie ADR-040).
- **Die Maus-, Beenden- und Einspiel-Regeln der Oberflächenprüfung** (aus der
  Befehlsliste). **Setzen ist nicht Tippen:** `Set-NippText` schreibt über
  `ValuePattern`, und das klemmt einen Wert ausserhalb des Bereichs auf das
  Maximum **und übernimmt ihn** — beim Tippen bleibt er stehen und wird gar nicht
  gespeichert; am 14.09.2026 hat es so den SIP-Port des Benutzers verstellt.
  **Nach einer Eingabe eine Sekunde warten**, bevor die Datei gelesen wird: vom 17.
  bis zum 21.09.2026 kam ein Wert bei neun Feldern gar nicht an (A1-7, behoben),
  seither kommt er, aber nicht sofort. **nipp schreibt `settings.json` beim
  Beenden vollständig zurück:** am 17.09.2026 waren vierzig von Hand
  eingetragene Nebenstellen nach dem Neustart wieder zehn. **`Beende-Nipp.ps1`**
  kennt zwei Fallen: das Symbol kann im **Überlauf** liegen (Windows 11 blendet
  das Symbol einer App aus, die es noch nicht kennt, und ein neuer Pfad ist für
  Windows eine neue App — am 08.10.2026 beim Wechsel aufs Build-Verzeichnis, am
  09.10. beim Wechsel auf die Installation), und `SetCursorPos` mit
  `mouse_event` genügt für den Rechtsklick nicht — es braucht `SendInput`.
  Der Name des Symbols hiess bis zum 21.09.2026 «nipp nipp — angemeldet»
  (A1-2); wer ein Werkzeug an diesen Namen hängt, sucht über den Zustand.
- **Ein Befehl, der auf stdin wartet, hängt das Bash-Werkzeug — und das Stoppen
  tötet das Kind nicht** (04.12.2026). Ein `python -` hing, die Shell wurde
  gestoppt, und der Kindprozess lief **28 Minuten mit Last** weiter. Nach einem
  gestoppten Befehl mit `Get-Process` nachsehen.
- **`git commit -F -` mit einem Here-String funktioniert in PowerShell nicht**
  (04.12.2026): git hält die weitergereichte Nachricht für einen Pfad. Die
  Nachricht in eine Datei schreiben und `-F <datei>`.
- **Der Alltag-Arbeitsplatz hat Debug eingestellt** (04.12.2026, nebenbei
  gefunden): `Logging: Debug`, 15–23 MB je Tag — nicht Information, wie
  `CLAUDE.md` es bis dahin beschrieb. Ob `Information` für die `Hoerbar`-Zeile
  reicht, ist ungemessen (ADR-086).
- **Die Aufbauten für den Gerätetag liegen neben dem Repo**, nicht darin
  (`C:\dev_claude\nipp-testaufbauten\`): die Rüstzeit ist der eigentliche
  Aufwand des Gerätetags, und für Provisionierungsserver und REST-Attrappe ist
  sie schon bezahlt. **Windows steht hier auf 150 %:** XAML rechnet logisch,
  `AppWindow` physisch; 830 physische Pixel sind logisch 553.
- **Der x64-Rechner ist der frische Rechner** (26.11.2026): auf ihm sind L7,
  T21/T22 und T344 gemessen worden — **ein frischer Rechner sieht, was ein
  eingerichteter verdeckt.** Fällig vor der ersten Kundenabgabe: T38, AP7.8, das
  M1-Gate in seiner Beweiskraft, AP9.5 — es fehlt nur das SIP-Konto.
- **Der öffentliche Zweig hat eine eigene Historie** (14.09.2026, erster Commit
  `c4da665`): in 60 der alten Commits standen zwei firmeneigene Systemnamen und
  der Hostname der Anlage; deshalb gibt es keine Verbindung zu `review-umsetzung`
  und `main-archiv-06-09`. Das alte, private Repo `bv2-GmbH/nipp` ist
  archiviert (erste 181 Commits, Brücke 0.9.5); auf der ARM64-Maschine ist es als
  Remote `archiv` eingetragen, ein frischer Klon hat es nicht — seit 0.9.18 hängt
  kein Arbeitsplatz mehr daran (ADR-083). `PublicRepositoryTests` hat am
  14.09.2026 den Plan erwischt, der genau das erklärt; und in der CI greift er
  erst seit dem 17.09.2026.

### Packaged und unpackaged

**Seit ADR-038 sind es drei Wege, nicht zwei:** packaged (MSIX), unpackaged
(der Entwicklungsalltag) und **publish self-contained** (die Auslieferung).
Wer der nativen Kette ein Ziel hinzufügt, bedenkt alle drei — die publish-
Lücke war grün gebaut und hätte erst beim Kunden gefehlt.

**Packaged und unpackaged teilen ein Ausgabeverzeichnis und räumen sich gegenseitig ab.** Belegt am
07.09.2026:

| Build | `AppxManifest.xml` | `Assets\` |
|---|---|---|
| `build src\Nipp.App -c Debug -t:Rebuild` (packaged) | da | **war leer** |
| dasselbe mit `-p:WindowsPackageType=None` (unpackaged) | **weg** | gefüllt |

Das kostete alle Symbole gleichzeitig — Infobereich, Titelleiste und
Startmenü —, weil `bin\...\win-x64\` die Paketwurzel bei
`Add-AppxPackage -Register` ist. Sie lagen vorher nur dort, weil ein früherer
unpackaged Build sie hinterlassen hatte. Die neun einzelnen `Content`-Zeilen im
csproj sind jetzt ein Sammeleintrag mit `CopyToOutputDirectory` und nehmen auch
`TrayLight.ico`, `TrayDark.ico` und die `nipp-*.png` mit, die vorher gar nicht
darin standen. **Wer die Lösung baut, baut danach den Weg neu, den er
benutzt.**

**Der Alltag läuft unpackaged, und das war eine Folge, keine Wahl: packaged
bekommt keine Toasts.** `AppNotificationManager.Register()` scheiterte dort mit
`0x80004005` (`E_FAIL`), weil im Manifest zwei Erweiterungen fehlten.
Unpackaged legt `Register()` die COM-Einträge selbst an und funktioniert.

**Aufgefallen ist es, weil ein Wechsel des Startwegs wie ein Fehler im Code
aussah:** ab dem ersten `shell:appsFolder`-Start stand „Benachrichtigungen
nicht verfügbar" im Protokoll, und ein eingehender Anruf hätte bei geschlossenem
Fenster **kein Zeichen** gegeben. Wer einen Rückschritt sucht, vergleicht
deshalb zuerst, **wie** gestartet wurde — die Zeile „Autostart regelt der
StartupTask des Pakets" verrät packaged.

**Stand 07.09.2026 abends: die beiden Erweiterungen sind eingetragen, und es
geht trotzdem noch nicht.** `com:ComServer` mit einer `com:Class` und
`desktop:Extension Category="windows.toastNotificationActivation"` gehören
zusammen und müssen dieselbe CLSID tragen; beide stehen jetzt im Manifest. Der
Fehler ist dadurch von `0x80004005` auf `0x80070490` (ERROR_NOT_FOUND)
gewandert, und die Benachrichtigungsplattform registriert nipp jetzt
erfolgreich (Ereignis 2413) — die Erweiterungen waren also **nötig und nicht
ausreichend**. Die verbleibende Ursache liegt in `Register()` selbst;
ausgeschlossen sind fehlende Namensräume, ein veralteter Registrierungscache
und eine fehlende CLSID in der Registrierung (bei MSIX virtualisiert, also kein
Hinweis). Offen als **T110**, Details im Nachtrag zu ADR-008.

**Packaged testen:** `Add-AppxPackage -Register <out>\AppxManifest.xml`, dann
`Start-Process "shell:appsFolder\bv2.nipp_b06ws4ca5ehbg!App"`. Nie über
`dotnet run` oder die EXE direkt — ohne Paketidentität scheitert die Runtime
mit REGDB_E_CLASSNOTREG.


---

## Integrationsplattform: was beim Anbinden zu lernen war


- **Das Anmeldeschema ist je Quelle verschieden, und die Kopfzeile lügt.**
  das CRM verlangt `Authorization: Token`, das Gesprächsjournal `Bearer` — und **beide**
  senden bei `401` dasselbe `WWW-Authenticate: Bearer`. Dafür gibt es
  `auth.scheme` (Standard `Bearer`). Das Schema gehört nie in den
  Geheimniswert, sonst steckt ein Teil des Protokolls in der DPAPI-Ablage, wo
  es niemand vermutet.
- **Eine Vorlage wird nie eingeschaltet ausgeliefert**, sondern nach dem
  Hinzufügen per Testabruf geprüft und dann eingeschaltet. Ein Test erzwingt
  das — seit dem 07.09.2026 auch für den Katalog.
- **Gegen die echte Antwort testen, nicht gegen die vereinbarte.**
  `ExpectedResponseTests` hält beides. Ein Befund steht darin fest:
  `summary_short` von das Gesprächsjournal ist nicht kurz geschrieben, sondern die lange
  Fassung bei 120 Zeichen abgeschnitten, mitten im Wort.
- **Eine Rufnummer ist keine Zahl.** `decimal.TryParse("+41791234567")`
  gelingt — das `+` ist ein Vorzeichen. `ContextValue` wandelt Text deshalb
  nirgends stillschweigend um; wer eine Zahl will, schreibt `as: number`.
- **Ein Objekt ist nicht dasselbe wie ein fehlendes Feld.** Sonst ist
  `isEmpty($.contact)` immer wahr, und jede Antwort gilt als leer.
- **Datum nur in ISO-Form annehmen.** `06.09.2026` ist anderswo der 9. Juni.
