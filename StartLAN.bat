@echo off
cd /d "%~dp0"
if exist "Server\Rooms.exe" (
  Server\Rooms.exe --lan
) else (
  dotnet build Rooms -c Release
  if errorlevel 1 goto error
  dotnet Rooms\bin\Release\net11.0\Rooms.dll --lan
)
:error
if errorlevel 1 pause
