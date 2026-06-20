[Console]::InputEncoding = [System.Text.UTF8Encoding]::new($false)
[Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
$OutputEncoding = [System.Text.UTF8Encoding]::new($false)

$rawInput = [Console]::In.ReadToEnd()
if ([string]::IsNullOrWhiteSpace($rawInput)) {
    [Console]::Out.Write('{"continue":true}')
    exit 0
}

try {
    $payload = $rawInput | ConvertFrom-Json
}
catch {
    [Console]::Out.Write('{"continue":true}')
    exit 0
}

if ($payload.stop_hook_active -eq $true) {
    [Console]::Out.Write('{"continue":true}')
    exit 0
}

$transcriptPath = $payload.transcript_path
if ([string]::IsNullOrWhiteSpace($transcriptPath) -or -not (Test-Path $transcriptPath)) {
    [Console]::Out.Write('{"continue":true}')
    exit 0
}

$transcript = Get-Content -Path $transcriptPath -Raw -Encoding utf8
if ([string]::IsNullOrWhiteSpace($transcript)) {
    [Console]::Out.Write('{"continue":true}')
    exit 0
}

$tailLength = [Math]::Min(12000, $transcript.Length)
$tail = $transcript.Substring($transcript.Length - $tailLength, $tailLength)

$datePattern = '(?<!\d)(?:\d{1,2}[./-]\d{1,2}[./-]\d{2,4}|\d{4}[./-]\d{1,2}[./-]\d{1,2})(?!\d)'
$periodPattern = "(?is)$datePattern.{0,80}?$datePattern"
$resultPattern = '(?m)^\s*(?:[-*]|\d+\.)?\s*.+?\s-\s\d+/\d+/\d+\s*$'
$totalPattern = '(?m)^\s*(?:[-*]|\d+\.)?\s*.+?\s-\s\d+\s+\S+,\s*\d+\s+\S+,\s*\d+\s+\S+\s*$'

$hasPeriodRequest = [regex]::IsMatch($tail, $periodPattern)
if (-not $hasPeriodRequest) {
    [Console]::Out.Write('{"continue":true}')
    exit 0
}

$hasFormattedResult = [regex]::IsMatch($tail, $resultPattern)
$hasTotalFormattedResult = [regex]::IsMatch($tail, $totalPattern)

if ($hasFormattedResult -and $hasTotalFormattedResult) {
    [Console]::Out.Write('{"continue":true}')
    exit 0
}

$reason = 'If you provide work history for periods, include each period as: <period> - <years>/<months>/<days> and add a final total line as: <label> - <years> years, <months> months, <days> days.'
$systemMessage = 'Work history output format check failed.'

if (-not $hasFormattedResult) {
    $reason = 'If you provide work history for periods, include each period as: <period> - <years>/<months>/<days>.'
    $systemMessage = 'Period output format check failed.'
}

if ($hasFormattedResult -and -not $hasTotalFormattedResult) {
    $reason = 'Add a final total line as: <label> - <years> years, <months> months, <days> days.'
    $systemMessage = 'Total output format check failed.'
}

$response = @{
    hookSpecificOutput = @{
        hookEventName = 'Stop'
        decision = 'block'
        reason = $reason
    }
    systemMessage = $systemMessage
} | ConvertTo-Json -Compress

[Console]::Out.Write($response)