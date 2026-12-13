@echo off
setlocal
cd /d "%~dp0.." || exit /b 1
set "BIN=C:\jdk\bin"
if not exist "%BIN%\jarsigner.exe" set "BIN=%JAVA_HOME%\bin"
set "KEY=%USERPROFILE%\.android\mergeit-upload.p12"
set "SRC=Builds\MergeIT-0.9.0-unsigned.aab"
set "OUT=Builds\MergeIT-0.9.0-play.aab"
set "TMPBUNDLE=Builds\MergeIT-0.9.0-%RANDOM%-%RANDOM%.aab"
if not exist "%SRC%" goto fail
if exist "%OUT%" goto exists
if exist "%TMPBUNDLE%" goto fail
if exist "%KEY%" goto sign
echo New MergeIT upload key. Only continue for a new app without a registered upload key.
echo Choose a new password. Type it twice, then again to sign. Keep a safe backup of the key.
echo %KEY%
if not exist "%USERPROFILE%\.android" mkdir "%USERPROFILE%\.android"
"%BIN%\keytool.exe" -genkeypair -storetype PKCS12 -keystore "%KEY%" -alias mergeit-upload -keyalg RSA -keysize 3072 -validity 10000 -dname "CN=MergeIT Upload" || goto fail
:sign
echo Signing with %KEY%
"%BIN%\jarsigner.exe" -keystore "%KEY%" -signedjar "%TMPBUNDLE%" "%SRC%" mergeit-upload || goto fail
"%BIN%\jarsigner.exe" -verify "%TMPBUNDLE%" || goto fail
"%BIN%\keytool.exe" -printcert -jarfile "%TMPBUNDLE%" | findstr /C:"SHA256:" || goto fail
ren "%TMPBUNDLE%" "MergeIT-0.9.0-play.aab" || goto fail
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