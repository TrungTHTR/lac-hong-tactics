$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot)
if (!(Test-Path Build/index.html)) {throw 'Run Tools/build.ps1 first.'}
$target = 'BuildLocal'
New-Item -Type Directory -Force $target, "$target/Tools", "$target/Build", "$target/Build/Packs" | Out-Null
Copy-Item Tools/serve.py "$target/Tools/" -Force
# Single-file publishing adds SDK-specific ILLink tasks. Keep the Linux restore lock intact.
dotnet publish Rooms -c Release -r win-x64 --self-contained true -p:NuGetLockFilePath=obj/windows.lock.json -p:PublishSingleFile=true -p:DebugType=None -o "$target/Server"
if ($LASTEXITCODE) { throw 'Room server build failed' }
& ./Tools/build-vpn.ps1
Copy-Item StartVPN.bat, StartLAN.bat, StartGame.bat, README.md, GDD.md, NOTES.md $target -Force
New-Item -ItemType Directory -Force "$target/QA" | Out-Null
Copy-Item QA/vietnam-0.png,QA/vietnam-2.png,QA/README.md,QA/review.webm,QA/*.json,QA/shore.png,QA/grove.png,QA/launch.png,QA/salvo.png,QA/burst.png,QA/tide.png,QA/kit.png,QA/knees.png,QA/settle.png "$target/QA/" -Force
Copy-Item QA/World.html,QA/world "$target/QA/" -Recurse -Force
Copy-Item QA/Review.html,QA/transport.webm,QA/actions.webm,QA/fleet.webm,QA/motion.webm,QA/poses.png,QA/climb.png "$target/QA/" -Force
Copy-Item QA/vn,QA/vn05,QA/vn04,QA/vn03,QA/vn02,QA/comparison "$target/QA/" -Recurse -Force
Copy-Item QA/samples $target -Recurse -Force
Copy-Item Build/Build, Web/* "$target/Build/" -Recurse -Force
Copy-Item Build/Packs/*.bundle "$target/Build/Packs/" -Force
# The host may have run from BuildLocal. Never include RoomsData in a client ZIP.
$entries = 'Build','Server','Tools','QA','samples','StartVPN.bat','StartLAN.bat','StartGame.bat','README.md','GDD.md','NOTES.md'
Compress-Archive -LiteralPath ($entries | ForEach-Object { Join-Path $target $_ }) -DestinationPath BuildLocal.zip -Force -CompressionLevel Fastest

