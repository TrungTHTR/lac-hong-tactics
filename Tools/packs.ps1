$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot)
$editor="C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"
$job=Start-Process -FilePath $editor -WindowStyle Hidden -ArgumentList "-batchmode -nographics -projectPath `"$PWD`" -buildTarget WebGL -executeMethod Ship.Packs -quit -logFile `"$PWD\packs.log`"" -Wait -PassThru
if ($job.ExitCode -or !(Select-String 'PACKS_OK' packs.log)) {Get-Content packs.log -Tail 30;throw 'Unity build failed'}

