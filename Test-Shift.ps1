param([Parameter(Mandatory)][string]$Exe)
$ErrorActionPreference = 'Stop'
$start = New-Object System.Diagnostics.ProcessStartInfo
$start.FileName = (Resolve-Path -LiteralPath $Exe).Path
$start.UseShellExecute = $false
$start.RedirectStandardInput = $true
$start.RedirectStandardOutput = $true
$start.StandardOutputEncoding = [System.Text.Encoding]::UTF8

# Одна смена. После каждой ошибки проверяем, что данные не изменились.
$commands = @(
    '2','2','Max','4'
    '2','2','2','3','max','4'
    '3','2','0','4'
    '3','2','16','4'
    '3','2'
    '2','2','Ира','3','2','15','4','0'
)
$process = [System.Diagnostics.Process]::Start($start)
try {
    $output = $process.StandardOutput.ReadToEndAsync()
    $bytes = [System.Text.Encoding]::UTF8.GetBytes(($commands -join "`n") + "`n")
    $process.StandardInput.BaseStream.Write($bytes, 0, $bytes.Length)
    $process.StandardInput.Close()
    if (!$process.WaitForExit(10000)) {
        $process.Kill()
        throw "Программа не завершилась за 10 секунд."
    }
    $log = $output.GetAwaiter().GetResult()
    if ($process.ExitCode -ne 0) { throw "Код выхода $($process.ExitCode).$([Environment]::NewLine)$log" }
} finally {
    $process.Dispose()
}

$first = 'Свободно: 4','Занято: 1','Завершено: 0','Выручка: 0 ₽'
$expected = @(
    $first
    'Место занято'
    'Ник уже используется'
    $first
    'Введите целое число больше нуля'
    $first
    'Оплата: 60 ₽'
    'Свободно: 5','Занято: 0','Завершено: 1','Выручка: 60 ₽'
    'Место свободно'
    'Оплата: 30 ₽'
    'Свободно: 5','Занято: 0','Завершено: 2','Выручка: 90 ₽'
)
$pos = 0
foreach ($phrase in $expected) {
    $index = $log.IndexOf($phrase, $pos, [StringComparison]::Ordinal)
    if ($index -lt 0) { throw "Не найден ожидаемый результат «$phrase».`n$log" }
    $pos = $index + $phrase.Length
}
if ([regex]::Matches($log, 'Оплата: [0-9]+ ₽').Count -ne 2) {
    throw "Ожидалось ровно две оплаты.`n$log"
}
Write-Output 'Проверка пройдена. Завершено 2 сеанса, выручка 90 ₽, свободно 5 мест.'
