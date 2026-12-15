$ErrorActionPreference = 'Stop'
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
Push-Location $PSScriptRoot
try {
    & "$fx\csc.exe" /nologo /target:winexe /platform:x64 /codepage:65001 /out:Kanabi.exe /lib:"$fx\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,System.IO.Compression.dll /resource:JapaneseAudio.zip,Kanabi.JapaneseAudio.zip Kanabi.cs Kanabi.Audio.cs Kanabi.Calendar.cs SpeakingPractice.cs
    if ($LASTEXITCODE) { exit 1 }
} finally { Pop-Location }
