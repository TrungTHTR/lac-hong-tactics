$ErrorActionPreference='Stop'
Push-Location (Join-Path $PSScriptRoot '../PrivateVPN')
try {
    go build -trimpath -ldflags="-s -w" -o ../BuildLocal/Server/PrivateVPN.exe .
    if ($LASTEXITCODE) { throw 'VPN build failed' }
    $modules = go list -deps -f '{{with .Module}}{{.Path}}|{{.Dir}}{{end}}' .
    if ($LASTEXITCODE) { throw 'VPN modules unavailable' }
    $licenses = foreach ($mod in (($modules + "Go|$(go env GOROOT)") | Sort-Object -Unique)) {
        if (!$mod -or $mod.StartsWith('lac-hong/')) { continue }
        $name, $dir = $mod.Split('|')
        if (!$dir) { throw "Missing module for $name" }
        foreach ($item in Get-ChildItem -LiteralPath $dir -File) {
            if ($item.Name -match '^(LICENSE|NOTICE|COPYING)([-.].*)?$') {
                "===== $name / $($item.Name) ====="
                Get-Content -LiteralPath $item.FullName -Encoding UTF8 -Raw
            }
        }
    }
    $licenses | Set-Content '../BuildLocal/Server/VPN-LICENSES.txt' -Encoding UTF8
} finally {
    Pop-Location
}
