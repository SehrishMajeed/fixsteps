$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$database='FixStepsTests_'+(Get-Date -Format 'yyyyMMddHHmmss')
Add-Type -AssemblyName System.Data
$connection=New-Object System.Data.SqlClient.SqlConnection('Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=15')
try {
    $connection.Open()
    foreach($file in @('01_schema.sql','02_seed_data.sql')) {
        $script=(Get-Content -Raw (Join-Path $root "Database/$file")).Replace('FixStepsDB',$database)
        foreach($batch in [regex]::Split($script,'(?im)^\s*GO\s*$')) {
            if($batch.Trim()) { $command=$connection.CreateCommand(); $command.CommandText=$batch; $command.CommandTimeout=60; [void]$command.ExecuteNonQuery(); $command.Dispose() }
        }
    }
} finally { $connection.Dispose() }
$executable=Join-Path $PSScriptRoot 'bin/Release/net48/FixSteps.Tests.exe'
$configuration=Get-Content -Raw (Join-Path $root 'FixSteps/App.config')
$configuration.Replace('Initial Catalog=FixStepsDB',"Initial Catalog=$database") | Set-Content -Encoding utf8 "$executable.config"
Write-Output "Isolated test database: $database (retained for audit; production database untouched)"
& $executable --integration
if($LASTEXITCODE -ne 0) { throw 'Integration tests failed.' }
