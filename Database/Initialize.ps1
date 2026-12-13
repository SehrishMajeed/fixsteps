param([string]$Server = '(localdb)\MSSQLLocalDB')
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data
$connection = New-Object System.Data.SqlClient.SqlConnection("Data Source=$Server;Initial Catalog=master;Integrated Security=True;Connect Timeout=15")
try {
    $connection.Open()
    $check = $connection.CreateCommand()
    $check.CommandText = "SELECT COUNT(*) FROM sys.databases WHERE name=N'FixStepsDB'"
    if ([int]$check.ExecuteScalar() -gt 0) { throw 'FixStepsDB exists. No scripts executed; use a reviewed migration.' }
    foreach ($file in @('01_schema.sql','02_seed_data.sql')) {
        $script = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot $file)
        foreach ($batch in [regex]::Split($script, '(?im)^\s*GO\s*$')) {
            if ($batch.Trim()) {
                $command = $connection.CreateCommand()
                $command.CommandText = $batch
                $command.CommandTimeout = 60
                [void]$command.ExecuteNonQuery()
                $command.Dispose()
            }
        }
    }
    Write-Output 'FixStepsDB schema and fictional seed data initialized.'
} finally { $connection.Dispose() }
