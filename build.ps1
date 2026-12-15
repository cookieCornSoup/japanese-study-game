$fx="C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
& "$fx\csc.exe" /nologo /target:winexe /codepage:65001 /out:Kanabi.exe /lib:"$fx\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,System.Speech.dll Kanabi.cs
if ($LASTEXITCODE) {exit 1}
