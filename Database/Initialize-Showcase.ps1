$ErrorActionPreference = 'Stop'
$database = 'FixStepsShowcase'
Add-Type -AssemblyName System.Data
$connection = New-Object System.Data.SqlClient.SqlConnection('Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=15')
try {
    $connection.Open()
    foreach ($file in @('01_schema.sql', '02_seed_data.sql', '03_showcase.sql')) {
        $script = (Get-Content -Raw (Join-Path $PSScriptRoot $file)).Replace('FixStepsDB', $database)
        foreach ($batch in [regex]::Split($script, '(?im)^\s*GO\s*$')) {
            if ($batch.Trim()) {
                $command = $connection.CreateCommand()
                $command.CommandText = $batch
                $command.CommandTimeout = 60
                try { [void]$command.ExecuteNonQuery() } finally { $command.Dispose() }
            }
        }
    }
    Write-Output "Created fictional presentation database $database. Existing databases were not changed."
} finally { $connection.Dispose() }
