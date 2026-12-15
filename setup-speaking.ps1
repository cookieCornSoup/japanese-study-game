$ErrorActionPreference = 'Stop'
$target = Join-Path $env:LOCALAPPDATA 'Kanabi\whisper-v1.8.3'
$stage = Join-Path (Split-Path $target) ("whisper-setup-" + [guid]::NewGuid())
$model = 'ggml-small-q5_1.bin'
$files = 'whisper-cli.exe','whisper.dll','ggml.dll','ggml-base.dll','ggml-cpu.dll'
function Receive-VerifiedFile($url, $file, $hash) {
    & curl.exe --fail --location --silent --show-error --retry 2 $url --output $file
    if ($LASTEXITCODE -ne 0 -or (Get-FileHash -LiteralPath $file).Hash -ne $hash) {
        throw "Download verification failed for $file"
    }
}

New-Item -ItemType Directory -Path $stage -Force | Out-Null
try {
    $archive = Join-Path $stage 'engine.zip'
    Receive-VerifiedFile 'https://github.com/ggml-org/whisper.cpp/releases/download/v1.8.3/whisper-bin-x64.zip' $archive 'D824B1E37599F882B396E73F1EE0BFD5D0529F700314C48311DCBD00B803321D'
    Expand-Archive -LiteralPath $archive -DestinationPath $stage
    Receive-VerifiedFile "https://huggingface.co/ggerganov/whisper.cpp/resolve/main/$model" (Join-Path $stage $model) 'AE85E4A935D7A567BD102FE55AFC16BB595BDB618E11B2FC7591BC08120411BB'
    New-Item -ItemType Directory -Path $target -Force | Out-Null
    foreach ($file in $files) {
        Copy-Item -LiteralPath (Join-Path $stage "Release\$file") -Destination $target -Force
    }
    Move-Item -LiteralPath (Join-Path $stage $model) -Destination $target -Force
    Write-Host 'Kanabi speaking practice is ready.'
} finally {
    Remove-Item -LiteralPath $stage -Recurse -Force
}
