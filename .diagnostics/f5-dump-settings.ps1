param([ValidateSet('Enable', 'Disable')][string]$Mode)
$ErrorActionPreference = 'Stop'
$diagnosticDirectory = 'D:\1. Projects\_Y2026\03 FILM INSP\CodeWorks\VISION_20260911_13H_KYM_1\.diagnostics'
$dumpDirectory = Join-Path $diagnosticDirectory 'f5-crash'
$dumpKey = 'HKLM:\SOFTWARE\Microsoft\Windows\Windows Error Reporting\LocalDumps\WindowsFormsApp1.exe'
$resultPath = Join-Path $diagnosticDirectory ('f5-dump-settings-' + $Mode + '.txt')
try {
    if ($Mode -eq 'Enable') {
        if (Test-Path -LiteralPath $dumpKey) { throw '기존 앱별 덤프 설정이 있으므로 변경하지 않습니다.' }
        $null = New-Item -Path $dumpKey -Force
        try {
            $null = New-ItemProperty -LiteralPath $dumpKey -Name DumpFolder -PropertyType ExpandString -Value $dumpDirectory
            $null = New-ItemProperty -LiteralPath $dumpKey -Name DumpCount -PropertyType DWord -Value 2
            $null = New-ItemProperty -LiteralPath $dumpKey -Name DumpType -PropertyType DWord -Value 2
        } catch {
            Remove-Item -LiteralPath $dumpKey
            throw
        }
    } else {
        try {
            $reportDirectory = 'C:\ProgramData\Microsoft\Windows\WER\ReportArchive\AppCrash_WindowsFormsApp1_92ad5368189a71247365ec341981d5142d34206c_8938b384_16369ee5-1115-446d-9833-8921031935d0'
            Get-ChildItem -LiteralPath $reportDirectory | Select-Object Name, Length |
                Out-String | Set-Content -LiteralPath (Join-Path $diagnosticDirectory 'f5-report-files.txt') -Encoding UTF8
            Get-Content -LiteralPath (Join-Path $reportDirectory 'Report.wer') |
                Set-Content -LiteralPath (Join-Path $diagnosticDirectory 'f5-report.txt') -Encoding UTF8
        } catch {
            Set-Content -LiteralPath (Join-Path $diagnosticDirectory 'f5-report-read-error.txt') -Value $_.Exception.Message -Encoding UTF8
        }
        if (Test-Path -LiteralPath $dumpKey) {
            $settings = Get-ItemProperty -LiteralPath $dumpKey
            $registryKey = Get-Item -LiteralPath $dumpKey
            # 이번 진단이 만든 정확한 설정만 제거하며 다른 설정은 건드리지 않습니다.
            if ($settings.DumpFolder -ne $dumpDirectory -or $settings.DumpCount -ne 2 -or
                $settings.DumpType -ne 2 -or $registryKey.SubKeyCount -ne 0 -or $registryKey.ValueCount -ne 3) {
                throw '설정이 예상과 달라 자동으로 제거하지 않습니다.'
            }
            Remove-Item -LiteralPath $dumpKey
        }
    }
    Set-Content -LiteralPath $resultPath -Value ($Mode + ': OK') -Encoding UTF8
} catch {
    Set-Content -LiteralPath $resultPath -Value ($Mode + ': ERROR: ' + $_.Exception.Message) -Encoding UTF8
    exit 1
}
