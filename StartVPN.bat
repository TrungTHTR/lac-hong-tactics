@echo off
cd /d "%~dp0"
echo Open http://127.0.0.1:8766/vpn on this PC to sign in.
if exist "Server\Rooms.exe" (
  Server\Rooms.exe --vpn
) else (
  if exist "BuildLocal\Server\PrivateVPN.exe" (
    BuildLocal\Server\Rooms.exe --vpn
  ) else (
    dotnet build Rooms -c Release
    if errorlevel 1 goto error
    go -C PrivateVPN build -trimpath -o ../Rooms/bin/Release/net11.0/PrivateVPN.exe .
    if errorlevel 1 goto error
    dotnet Rooms\bin\Release\net11.0\Rooms.dll --vpn
  )
)
:error
if errorlevel 1 pause
