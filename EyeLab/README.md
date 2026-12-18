# Eye Lab für XREAL

Bleibt ein Dashboard im Raum fixiert, während die XREAL Eye ein Livebild liefert? Mit diesem kleinen Unity-Projekt kannst du das am Gerät prüfen. Die Anzeige zeigt Uhrzeit, Trackingmodus und den Eingang von Positionsdaten. Die optionale Vorschau verwendet den Helligkeitskanal der Kamera.

Eye Lab benötigt weder die Raumfenster-Szenen noch deren Medienarchiv.

## Projekt öffnen

1. Installiere Unity **6000.6.7f1** mit Android Build Support, SDK, NDK und OpenJDK.
2. Besorge das XREAL Unity SDK **3.1.0** beim Anbieter. Lege dessen entpackten Paketinhalt unter **EyeLab/LocalPackages/com.xreal.xr/** ab. Die Datei package.json muss direkt in diesem Ordner liegen. Das SDK bleibt lokal.
3. Öffne **EyeLab** in Unity Hub. Warte, bis die Pakete geladen sind. Aktiviere bei entsprechender Rückfrage das neue Eingabesystem und starte Unity neu.
4. Wähle unter *File → Build Profiles* die Plattform Android. Erstelle die Szene über *Eye Lab → 1 - Szene erstellen*. Der erste Aufruf erzeugt die Szene und das Material.
5. Öffne *Project Settings → XR Plug-in Management → Android*. Aktiviere XREAL und die Initialisierung beim Start. Prüfe die XREAL-Einstellungen und behebe gemeldete SDK-Konflikte. Der Build wählt 6DoF.
6. Wähle *Eye Lab → 2 - Android APK bauen*. Bei Erfolg liegt die Datei unter **Build/EyeLab.apk**. Installiere sie nur auf einem kompatiblen Testgerät.

## Bedienung

| Eingabe | Erwartete Reaktion |
| --- | --- |
| Kurz tippen | Zwischen Kopfausrichtung und fixiertem Panel wechseln |
| Vertikal ziehen | Panel vergrössern oder verkleinern |
| Länger als 0,75 Sekunden halten und loslassen | Kameravorschau starten oder beenden |

Nach der Android-Berechtigungsabfrage erneut halten. Im Unity-Editor kannst du Platzierung und Grösse mit der Maus testen. Die Kamera benötigt das Android-Gerät.

## Was am Gerät zu prüfen bleibt

- Vorschau ohne Kamerafreigabe testen. Das Dashboard muss bedienbar bleiben.
- Bei laufender Vorschau das Panel fixieren, den Kopf seitlich bewegen und auf Verschiebung und Bildorientierung achten.
- Die App in den Hintergrund legen. Beim Wiederöffnen soll die Vorschau aus bleiben, bis sie erneut gestartet wird.
- Auch bei ausbleibenden Bildern und Positionsdaten die Anzeige und das erneute Zentrieren prüfen.

Das Panel hat keinen dauerhaften Raumanker. Ein angezeigter Trackingmodus allein belegt keine stabile Raumposition. Die App enthält keine eigene Funktion zum Speichern oder Versenden der Vorschau. Teste die Kamera nur mit Einwilligung aller erkennbaren Personen.

**Stand 18. Dezember 2026** · Ich habe das Projekt mit dem separat bereitgestellten SDK in Unity kompiliert und die Szene im Batchmodus erzeugt. Die kombinierte Funktion von Brille, Kamera und Android-Host bleibt am Gerät zu prüfen.
