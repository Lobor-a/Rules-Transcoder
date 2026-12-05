$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$source = Join-Path $PSScriptRoot 'src'
$output = Join-Path $PSScriptRoot 'dist'
$icon = Join-Path $PSScriptRoot 'assets\Transcoder.ico'
New-Item -ItemType Directory -Force -Path $output | Out-Null

& $compiler /nologo /target:winexe /optimize+ /codepage:65001 `
    "/out:$output\Transcoder.exe" "/resource:$source\Codebook.txt,Codebook" "/win32icon:$icon" `
    "$source\Program.cs" "$source\Transcoder.cs" "$source\TranscoderWindow.cs"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
