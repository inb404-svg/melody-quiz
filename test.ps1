$ErrorActionPreference = 'Stop'
$app = Join-Path $PSScriptRoot 'src\release\Угадай мелодию.exe'
$proc = Start-Process -FilePath $app -ArgumentList '--check' -PassThru -WindowStyle Hidden
if (!$proc.WaitForExit(60000)) { throw 'Check timed out' }
if ($proc.ExitCode -ne 0) { throw "Check failed ($($proc.ExitCode))" }
Get-Content (Join-Path $PSScriptRoot 'src\release\Checks\tests.txt')
