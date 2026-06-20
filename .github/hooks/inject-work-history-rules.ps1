[Console]::InputEncoding = [System.Text.UTF8Encoding]::new($false)
[Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
$OutputEncoding = [System.Text.UTF8Encoding]::new($false)

$null = [Console]::In.ReadToEnd()

$rules = @'
Work history calculator rules:
- Calculate tenure for each submitted period separately.
- In the list of entered periods, append each period tenure after the dates using: <start date> - <end date> - <years>/<months>/<days>.
- From date 1 to date 2, count every full calendar year and every full calendar month.
- If days remain after full years and months are counted, use the rule that one work month equals 21 working days.
- When summing days across multiple periods, every 21 days become one month of work tenure.
- When summing months, every 12 months become one year of work tenure.
- The final result must show only the total sum of all entered periods as: <years> years, <months> months, <days> days.
'@

$response = @{
    continue = $true
    systemMessage = $rules.Trim()
} | ConvertTo-Json -Compress

[Console]::Out.Write($response)