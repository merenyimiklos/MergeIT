@echo off
setlocal
cd /d "%~dp0.." || exit /b 1
set "BIN=C:\jdk\bin"
if not exist "%BIN%\jarsigner.exe" set "BIN=%JAVA_HOME%\bin"
set "KEY=%USERPROFILE%\.android\mergeit-upload.p12"
for /f "tokens=2 delims=<>" %%V in ('findstr /C:"<ApplicationDisplayVersion>" Android\MergeIT.csproj') do set "VER=%%V"
if not defined VER goto fail
set "SRC=Builds\MergeIT-%VER%-unsigned.aab"
set "OUT=Builds\MergeIT-%VER%-play.aab"
set "TMPBUNDLE=Builds\MergeIT-%VER%-%RANDOM%-%RANDOM%.aab"
if not exist "%SRC%" goto fail
if exist "%OUT%" goto exists
if exist "%TMPBUNDLE%" goto fail
if not exist "%KEY%" goto fail
:sign
echo Signing with %KEY%
"%BIN%\jarsigner.exe" -keystore "%KEY%" -signedjar "%TMPBUNDLE%" "%SRC%" mergeit-upload || goto fail
"%BIN%\jarsigner.exe" -verify "%TMPBUNDLE%" || goto fail
"%BIN%\keytool.exe" -printcert -jarfile "%TMPBUNDLE%" | findstr /C:"SHA256:" || goto fail
ren "%TMPBUNDLE%" "MergeIT-%VER%-play.aab" || goto fail
echo Signed bundle ready: %CD%\%OUT%
pause
exit /b 0
:exists
echo Already exists: %OUT%. Move it to a safe place before signing again.
pause
exit /b 1
:fail
echo Signing failed. Check the JDK, unsigned bundle and key. Do not upload temporary files.
pause
exit /b 1