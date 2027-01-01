# Hitbase 2012 - Die professionelle Software zur Verwaltung deiner Musiksammlung

![Hitbase 2012](http://www.hitbase.de/hitbase/2012/images/Hitbase2012_large400.jpg)

## Wir sind wieder da! :tada:

Das letzte Update von Hitbase erschien am 2. Februar 2014. Danach haben wir uns eine kleine Kaffeepause gegönnt. Sie hat dann doch fast 13 Jahre gedauert. :coffee:

Jetzt gibt es wieder ein kleines Update: **Hitbase 2012, Version 13.1.2**. Ja, das Programm heißt immer noch Hitbase 2012. Wir wollten nichts überstürzen. :wink:

Was sich in der Zwischenzeit getan hat:

- Hitbase ist jetzt kostenlos und Open Source. Die Seriennummer darfst du also endlich vergessen, falls dir das nicht längst gelungen ist.
- Hitbase läuft auf aktuellem Technikstand unter Windows 10 und 11. Von Windows XP mussten wir uns schweren Herzens verabschieden.
- Der Fenstertitel wird nur noch einmal angezeigt. Wir hatten ihn sicherheitshalber doppelt eingebaut.

Und falls du noch CDs im Regal stehen hast: Die sind inzwischen fast wieder modern. Ein guter Zeitpunkt, sie ordentlich zu verwalten!

**[Hitbase 13.1.2 herunterladen](https://github.com/Big3Software/hitbase/releases/latest)**

Vielen Dank an alle, die Hitbase über die Jahre die Treue gehalten haben. Das nächste Update kommt bestimmt. Wir versuchen, diesmal unter 13 Jahren zu bleiben.

## Nutzt du Hitbase noch?

Dann erzähl uns davon! Wir würden gerne wissen, wofür du Hitbase nutzt und was dir fehlt.

- **Ideen, Fragen und Erfahrungen:** [GitHub Discussions](https://github.com/Big3Software/hitbase/discussions)
- **Fehler melden:** [GitHub Issues](https://github.com/Big3Software/hitbase/issues)
- **Ohne GitHub-Konto:** [Feedback per E-Mail geben](mailto:info@hitbase.de?subject=Feedback%20zu%20Hitbase&body=Hallo%20Big%203%20Software%2C%0D%0A%0D%0A1.%20Welche%20Version%20von%20Hitbase%20nutzt%20du%3F%0D%0A%0D%0A%0D%0A2.%20Wof%C3%BCr%20nutzt%20du%20Hitbase%2C%20und%20wie%20oft%3F%0D%0A%0D%0A%0D%0A3.%20Was%20fehlt%20dir%2C%20oder%20was%20k%C3%B6nnen%20wir%20besser%20machen%3F%0D%0A%0D%0A%0D%0A) (info@hitbase.de)

## Was kann Hitbase?

- Verwaltung für deine CD- und MP3-Sammlung! 
- Spiele Audio-Dateien ab! 
- Erstelle Wiedergabelisten! 
- Drucke umfangreiche Listen! 
- Suche nach bestimmten Liedern oder Alben! 
- Extrahiere Musikstücke direkt von der CD (Ripping)! 
- Brenne deine Lieblingsstücke auf CD! 
- Erzeuge HTML-Seiten aus deinem Katalog! 
- Durchstöbere deinen Katalog auch online (my.Hitbase! Webdienst)! 

## Download

Das aktuelle Setup gibt es unter [Releases](https://github.com/Big3Software/hitbase/releases/latest).

**Voraussetzungen**

- Windows 11 oder Windows 10 ab Version 20H2
- [.NET Framework 4.8.1](https://dotnet.microsoft.com/download/dotnet-framework/net481) (ab Windows 11 22H2 bereits enthalten)

Hitbase ist Open Source. Eine Registrierung oder Seriennummer ist nicht mehr nötig.

**Tipp:** Vor einem Update den Katalog (`.hdbx`, normalerweise unter `Dokumente\Hitbase`) sichern.

## Neu in Version 13.1.2

- Behoben: CDs ließen sich nicht kopieren, wenn Interpret oder Albumtitel mit einem Leerzeichen oder mit "..." endete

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
