# Hitbase 2012 - Die professionelle Software zur Verwaltung Ihrer Musiksammlung

![Hitbase 2012](http://www.hitbase.de/hitbase/2012/images/Hitbase2012_large400.jpg)

- Verwaltung für Ihre CD- und MP3-Sammlung! 
- Spielen Sie Audio-Dateien ab! 
- Erstellen Sie Wiedergabelisten! 
- Drucken Sie umfangreiche Listen! 
- Suchen Sie nach bestimmten Liedern oder Alben! 
- Extrahieren Sie Musikstücke direkt von der CD (Ripping)! 
- Brennen Sie Ihre Lieblingsstücke auf CD! 
- Erzeugen Sie HTML-Seiten aus Ihrem Katalog! 
- Durchstöbern Sie ihren Katalog auch online (my.Hitbase! Webdienst)! 

## Download

Das aktuelle Setup gibt es unter [Releases](https://github.com/Big3Software/hitbase/releases/latest).

**Voraussetzungen**

- Windows 11 oder Windows 10 ab Version 20H2
- [.NET Framework 4.8.1](https://dotnet.microsoft.com/download/dotnet-framework/net481) (ab Windows 11 22H2 bereits enthalten)

Hitbase ist Open Source. Eine Registrierung oder Seriennummer ist nicht mehr nötig.

**Tipp:** Vor einem Update den Katalog (`.hdbx`, normalerweise unter `Dokumente\Hitbase`) sichern.

## Neu in Version 13.1.1

- Info-Dialog nennt jetzt die MIT-Lizenz
- Setup installiert die Lizenztexte im Ordner "Lizenzen" mit
- Programmteil für Audioformate (Rippen und Umwandeln) durch eigenen Code ersetzt

## Neu in Version 13.1.0

- Keine Registrierung oder Seriennummer mehr nötig
- Umstellung auf .NET Framework 4.8.1
- Setup ersetzt eine vorhandene Installation von Hitbase 2012 automatisch
- Setup bringt die benötigte C++-Laufzeit mit
- Behoben: Fenstertitel wurde doppelt angezeigt
- Behoben: Farbverlauf im Fensterhintergrund wurde nicht angezeigt
- Hinweis: Windows XP, Vista, 7, 8 und 8.1 werden nicht mehr unterstützt

Die Release-Notes stehen auch auf der [Release-Seite](https://github.com/Big3Software/hitbase/releases).

## Lizenz

Der eigene Code von Hitbase steht unter der [MIT-Lizenz](LICENSE).

Hitbase enthält außerdem Komponenten anderer Urheber mit eigenen Bedingungen, siehe [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). Die Audio-Bibliothek FMOD ist nur für nicht kommerzielle Produkte kostenlos. Hitbase als Ganzes darf deshalb nicht ohne Weiteres kommerziell genutzt oder weitergegeben werden.

FMOD Sound System, copyright © Firelight Technologies Pty, Ltd., 1994-2011.

## How to compile

**Prerequisites**

- Visual Studio 2026 with the workloads ".NET desktop development" and "Desktop development with C++"
- Individual components: "C++ MFC for latest v145 build tools (x86 & x64)" and ".NET Framework 4.8.1 targeting pack"
- [WiX Toolset 3.14.1](https://github.com/wixtoolset/wix3/releases/tag/wix3141rtm) (only for the setup project)

**Build**

Use the platform `Mixed Platforms` and the same configuration (`Debug` or `Release`) for both solutions.

1. Open `Lib\NativeLibs.sln` and build the solution
2. Open `Hitbase.sln` and build the solution

The program is written to `App\Application\bin\<Configuration>`. A `Release` build also creates the installer `Setup\Setup\bin\Release\hitbase.msi`.

Have fun! :smile:
