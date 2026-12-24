param([Parameter(Mandatory=$true)][string]$Archive)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root=Join-Path $PSScriptRoot ('..\.cache\package-guards-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $root | Out-Null
foreach($mode in 'unexpected','duplicate','changed','missing','backslash') {
    $copy=Join-Path $root ($mode+'.zip')
    Copy-Item -LiteralPath $Archive -Destination $copy
    $zip=[IO.Compression.ZipFile]::Open($copy,[IO.Compression.ZipArchiveMode]::Update)
    try {
        if($mode -eq 'missing') { $zip.GetEntry('Vertical Studio/LICENSE.txt').Delete() }
        elseif($mode -eq 'backslash') {
            $original=$zip.GetEntry('Vertical Studio/LICENSE.txt');$reader=[IO.StreamReader]::new($original.Open())
            try{$content=$reader.ReadToEnd()}finally{$reader.Dispose()}
            $original.Delete();$entry=$zip.CreateEntry('Vertical Studio\LICENSE.txt');$writer=[IO.StreamWriter]::new($entry.Open())
            try{$writer.Write($content)}finally{$writer.Dispose()}
        }
        else {
            $name=if($mode -eq 'unexpected'){'Vertical Studio/FixturePrivate.txt'}else{'Vertical Studio/LICENSE.txt'}
            if($mode -eq 'changed'){$zip.GetEntry($name).Delete()}
            $entry=$zip.CreateEntry($name);$writer=[IO.StreamWriter]::new($entry.Open())
            try{$writer.Write('Synthetic invalid package fixture')}finally{$writer.Dispose()}
        }
    } finally {$zip.Dispose()}
    $rejected=$false
    try { & "$PSScriptRoot\Package.ps1" -Archive $copy | Out-Null } catch { $rejected=$true }
    if(!$rejected){throw "Package validator accepted $mode contents"}
}
Write-Output 'Package guards passed: unexpected, duplicate, changed, missing and noncanonical paths rejected.'
