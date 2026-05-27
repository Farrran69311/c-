@echo off
setlocal

set ROOT=%~dp0
set EXE=%ROOT%artifacts\publish\win-x64-Release\DesktopPet.WinForms.exe

if not exist "%EXE%" (
    echo Publish output not found.
    echo Run publish.ps1 first.
    exit /b 1
)

set TARGET=%LocalAppData%\DesktopPetSuite\App
if not exist "%TARGET%" mkdir "%TARGET%"

copy /Y "%EXE%" "%TARGET%\DesktopPetSuite.exe" >nul

echo Installed to:
echo   %TARGET%\DesktopPetSuite.exe
echo.
echo Create a desktop shortcut manually if you want quick access.

endlocal
