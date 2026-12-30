@echo off
setlocal
cd /d "%~dp0"
set "FW=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "META=%SystemRoot%\System32\WinMetadata"
if not exist "%FW%\csc.exe" exit /b 2
if not exist bin mkdir bin
"%FW%\csc.exe" /nologo /codepage:65001 /target:winexe /out:bin\JJU-Pixel.exe /r:"%FW%\System.Runtime.dll" /r:"%META%\Windows.Foundation.winmd" /r:"%META%\Windows.Media.winmd" Mini.cs
exit /b %errorlevel%

