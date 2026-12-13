@echo off
setlocal
if "%~1"=="" (
  python "%~dp0Play-Alpha.py"
) else (
  python "%~dp0Play-Alpha.py" "%~f1"
)
pause
