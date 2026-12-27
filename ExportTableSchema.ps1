$dbPath = 'c:\Users\igorg\MioGestionaleAccess\Sagre_0.001.accdb'
$connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=$dbPath;"

$conn = New-Object System.Data.OleDb.OleDbConnection
$conn.ConnectionString = $connString
$conn.Open()

# Ottieni lo schema della tabella Ordini_clienti_testata
$columns = $conn.GetSchema('Columns', @($null, $null, 'Ordini_clienti_testata', $null))

Write-Host "=== SCHEMA TABELLA: Ordini_clienti_testata ===" -ForegroundColor Green
Write-Host ""
Write-Host "Campi:" -ForegroundColor Yellow
$columns | ForEach-Object {
    $name = $_['COLUMN_NAME']
    $type = $_['DATA_TYPE']
    $nullable = $_['IS_NULLABLE']
    $size = if ($_['CHARACTER_MAXIMUM_LENGTH'] -ne [DBNull]::Value) { $_['CHARACTER_MAXIMUM_LENGTH'] } else { '-' }
    Write-Host "  - $name : $type (nullable: $nullable, size: $size)"
}

Write-Host ""
Write-Host "Indici e Chiavi:" -ForegroundColor Yellow
$indexes = $conn.GetSchema('Indexes', @($null, $null, 'Ordini_clienti_testata'))
$indexes | ForEach-Object {
    $indexName = $_['INDEX_NAME']
    $columnName = $_['COLUMN_NAME']
    $isPrimary = $_['PRIMARY_KEY']
    $isUnique = $_['UNIQUE']
    $type = if ($isPrimary) { 'PRIMARY KEY' } elseif ($isUnique) { 'UNIQUE' } else { 'INDEX' }
    Write-Host "  - $indexName ($type) su colonna: $columnName"
}

$conn.Close()
