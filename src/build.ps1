$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory release -Force | Out-Null
$fw="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$refs='WindowsBase','PresentationCore','PresentationFramework','System.Xaml' | ForEach-Object { if(Test-Path "$fw\WPF\$_.dll"){"/r:$fw\WPF\$_.dll"}else{"/r:$fw\$_.dll"} }
& "$fw\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll /resource:seed.md,seed $refs '/out:release\Угадай мелодию.exe' *.cs
exit $LASTEXITCODE
