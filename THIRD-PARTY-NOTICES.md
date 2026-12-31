# Fremdkomponenten

Die [MIT-Lizenz](LICENSE) von Hitbase gilt nur für den eigenen Code von Big 3 Software, Gebr. Schmitz GbR.
Dieses Repository enthält außerdem Code und Bibliotheken anderer Urheber. Für sie gelten deren eigene Bedingungen,
auch wenn sie im selben Ordner wie eigener Code liegen. Maßgeblich sind immer die Hinweise in den jeweiligen Dateien.

Die Liste wurde nach bestem Wissen aus den Hinweisen im Repository zusammengestellt und kann unvollständig sein.
Hinweise auf Fehler oder fehlende Einträge bitte als [Issue](https://github.com/Big3Software/hitbase/issues) melden.

Pfadangaben beziehen sich auf das [Repository](https://github.com/Big3Software/hitbase). Das Setup installiert die
Lizenztexte in den Unterordner `Lizenzen` des Programmverzeichnisses.

## Einschränkungen bei der Nutzung

FMOD ist nicht unter einer freien Lizenz verfügbar. **Hitbase als Ganzes darf deshalb nicht ohne
Weiteres kommerziell genutzt oder weitergegeben werden.**

| Komponente | Ort | Bedingungen |
|---|---|---|
| FMOD Ex, © Firelight Technologies Pty, Ltd. | `ThirdParty/FMOD Programmers API`, `fmodex.dll` | Proprietär. Kostenlos nur für nicht kommerzielle Produkte, Namensnennung erforderlich. Siehe `ThirdParty/FMOD Programmers API/documentation/LICENSE.TXT`, im Setup `FMOD-LICENSE.txt` |

FMOD Sound System, copyright © Firelight Technologies Pty, Ltd., 1994-2011.

## Komponenten in der ausgelieferten Anwendung

| Komponente | Ort | Lizenz laut Repository |
|---|---|---|
| TagLib#, © 2006-2007 Brian Nickel, © 2009-2010 weitere Mitwirkende | `ThirdParty/TagLib-Sharp`, `taglib-sharp.dll` | LGPL 2.1, siehe `COPYING.txt` im Ordner, im Setup `TagLib-Sharp-LGPL-2.1.txt`. Quellcode im selben Ordner des Repositorys |
| XPTable, © 2005 Mathew Hall | `Lib/XPTable` | BSD-Lizenz (2 Klauseln), Text siehe unten |
| CButtonST, CThemeHelperST, CXPStyleButtonST von Davide Calabro' | `Lib/hitmisc` | Frei für private Nutzung und Freeware. Bei kommerzieller oder Shareware-Nutzung wird um eine Spende an den Autor gebeten |
| MD5, © 2002 Gary McNickle, © 1991-2 RSA Data Security, Inc. | `Lib/hitmisc/md5.*` | RSA-MD5-Lizenz, Text siehe unten |
| WPF TWAIN, © 2011 IBN Labs, Ltd | `Lib/Misc/Twain` | Code Project Open License (CPOL) 1.02 |
| TWAIN-Anbindung von NETMaster (CodeProject) | `Lib/Misc/Twain` | Keine Lizenz im Repository angegeben |
| Audio-, LAME- und CD-Klassen, © 2002-2003 Idael Cardoso | `Lib/MediaRipper`, `Lib/SoundEngineNET/CDText` | Kostenlose Weitergabe erlaubt, solange der Dateikopf unverändert bleibt |
| SplitButton, © Huy Pham | `Lib/Controls/SplitButton.cs` | Microsoft Public License (Ms-PL) |
| Fluent Ribbon, © 2009-2010 Degtyarev Daniel, Rikker Serg. | `ThirdParty/Fluent Ribbon` | Keine Lizenz im Repository angegeben |
| Lpfm.LastFmScrobbler, © 2011 Daniel Larsen | `ThirdParty/Lpfm.LastFmScrobbler` | Keine Lizenz im Repository angegeben |
| Transitionals, © 2008 Microsoft | `ThirdParty/Transitionals` | Keine Lizenz im Repository angegeben |
| Windows API Code Pack, © 2010 Microsoft | `ThirdParty/Windows API Code Pack` | Keine Lizenz im Repository angegeben |
| Microsoft.Windows.Shell, © Microsoft | `ThirdParty/Microsoft Ribbon` | Keine Lizenz im Repository angegeben |
| WPF Toolkit, © Microsoft | `ThirdParty/WPFToolkit` | Keine Lizenz im Repository angegeben |
| SQL Server Compact 4.0, © Microsoft | `ThirdParty/SQL Server Compact 4.0` | Proprietär, Lizenzbedingungen von Microsoft |
| Microsoft Visual C++ Runtime und MFC, © Microsoft | nur im Setup enthalten | Proprietär, Lizenzbedingungen von Microsoft |

## Nur im Repository enthalten

Diese Bestandteile stammen aus älteren Versionen und werden mit den aktuellen Solutions nicht gebaut.

| Komponente | Ort | Lizenz laut Repository |
|---|---|---|
| AKRip, © 1999 Jay A. Key | `Lib/AKRip` | LGPL bzw. GPL, Version 2 oder neuer, je nach Datei |
| SoundTouch, © Olli Parviainen | `Lib/SoundTouch` | LGPL 2.1 oder neuer, Text in den Quelldateien |
| BTNexgenIPL, © 1999-2003 Binary Technologies | `Lib/BTNexgenIPL` | Siehe `ReadMe.txt` im Ordner |
| yeti.mp3, yeti.mmedia, © 2002-2003 Idael Cardoso | `Lib/yeti.mp3`, `Lib/yeti.mmedia` | Kostenlose Weitergabe erlaubt, solange der Dateikopf unverändert bleibt |
| Ribbon für Windows Forms, © 2009 menendezpoo.com | `Lib/RibbonForms` | Keine Lizenz im Repository angegeben |
| LAME | `ThirdParty/LAME` | Keine Lizenz im Repository angegeben |
| BurningSDK | `Lib/BurningSDK` | Keine Lizenz im Repository angegeben |
| Windows Media Format SDK 9, © Microsoft | `Lib/WMFSDK9` | Proprietär, Lizenzbedingungen von Microsoft |
| Chart Controls, © Microsoft | `ThirdParty/Chart Control` | Keine Lizenz im Repository angegeben |
| Windows 7 Taskbar / Vista Bridge | `ThirdParty/Windows7TaskBar` | Keine Lizenz im Repository angegeben |

## Lizenztexte

### XPTable

```text
Copyright © 2005, Mathew Hall
Copyright © 2004, Daniel Turini (NativeWindow.cs)
Includes Adobe Color Picker Clone 1 Copyright © 2005 Danny Blanchard
All rights reserved.

Redistribution and use in source and binary forms, with or without modification,
are permitted provided that the following conditions are met:

    - Redistributions of source code must retain the above copyright notice,
      this list of conditions and the following disclaimer.

    - Redistributions in binary form must reproduce the above copyright notice,
      this list of conditions and the following disclaimer in the documentation
      and/or other materials provided with the distribution.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND
ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED.
IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT,
INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT
NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA,
OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY,
WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE)
ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY
OF SUCH DAMAGE.
```

### MD5

```text
This C++ Class implementation of the original RSA Data Security, Inc.
MD5 Message-Digest Algorithm is copyright (c) 2002, Gary McNickle.
All rights reserved.  This software is a derivative of the "RSA Data
Security, Inc. MD5 Message-Digest Algorithm"

You may use this software free of any charge, but without any
warranty or implied warranty, provided that you follow the terms
of the original RSA copyright, listed below.

Original RSA Data Security, Inc. Copyright notice


Copyright (C) 1991-2, RSA Data Security, Inc. Created 1991. All
rights reserved.

License to copy and use this software is granted provided that it
is identified as the "RSA Data Security, Inc. MD5 Message-Digest
Algorithm" in all material mentioning or referencing this software
or this function.
License is also granted to make and use derivative works provided
that such works are identified as "derived from the RSA Data
Security, Inc. MD5 Message-Digest Algorithm" in all material
mentioning or referencing the derived work.
RSA Data Security, Inc. makes no representations concerning either
the merchantability of this software or the suitability of this
software for any particular purpose. It is provided "as is"
without express or implied warranty of any kind.
These notices must be retained in any copies of any part of this
documentation and/or software.
```
