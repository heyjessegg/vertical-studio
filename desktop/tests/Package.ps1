param([Parameter(Mandatory=$true)][string]$Archive)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\..\deploy.ps1"
Add-Type -AssemblyName System.IO.Compression.FileSystem
$expected = @((Get-StudioProgramFiles | ForEach-Object { $_.Replace('\','/') }), 'Demo/Original demo.mp4', 'Read me first.md', 'LICENSE.txt', 'Build manifest.json') | ForEach-Object { $_ }
$zip = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $Archive).Path)
try {
    $entries = @($zip.Entries | Where-Object { $_.Name })
    if (@($entries | Where-Object { $_.FullName.Contains('\') }).Count) { throw 'ZIP paths must use forward slashes for in-app updates.' }
    $names = @($entries | ForEach-Object { $_.FullName.Replace('\','/') })
    $wanted = @($expected | ForEach-Object { 'Vertical Studio/' + $_ })
    if ($names.Count -ne $wanted.Count -or (Compare-Object ($names | Sort-Object) ($wanted | Sort-Object))) { throw 'Package inventory differs from the exact public allowlist.' }
    $manifestEntry = $entries | Where-Object { $_.FullName.Replace('\','/') -eq 'Vertical Studio/Build manifest.json' }
    $reader = [IO.StreamReader]::new($manifestEntry.Open())
    try { $manifest = $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
    if ($manifest.Format -ne 1 -or $manifest.SourceRevision -notmatch '^[a-f0-9]{40}$' -or $manifest.Files.Count -ne ($wanted.Count-1)) { throw 'Invalid build manifest.' }
    $listed = @($manifest.Files | ForEach-Object { 'Vertical Studio/' + $_.Path })
    if (Compare-Object ($listed | Sort-Object) ($wanted | Where-Object { $_ -ne 'Vertical Studio/Build manifest.json' } | Sort-Object)) { throw 'Manifest inventory mismatch.' }
    foreach ($file in $manifest.Files) {
        $entry = $entries | Where-Object { $_.FullName.Replace('\','/') -ceq ('Vertical Studio/'+$file.Path) }
        if ($entry.Length -ne $file.Bytes) { throw 'Package file length mismatch.' }
        $stream = $entry.Open(); $sha = [Security.Cryptography.SHA256]::Create()
        try { $digest = [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-','').ToLowerInvariant() } finally { $stream.Dispose(); $sha.Dispose() }
        if ($digest -cne $file.SHA256) { throw 'Package file hash mismatch.' }
    }
    Write-Output "Package verified: $($entries.Count) allowlisted files, matching lengths and SHA-256 hashes."
} finally { $zip.Dispose() }
