# Chạy trên Windows PowerShell với Microsoft Access Database Engine (ACE) đúng kiến trúc x64.
$ErrorActionPreference = 'Stop'
$dbFolder = Join-Path $env:LOCALAPPDATA 'ThucHanhFinal\C1'
New-Item -ItemType Directory -Path $dbFolder -Force | Out-Null
$dbPath = Join-Path $dbFolder 'QLSV.accdb'
if (Test-Path $dbPath) { Write-Host "Đã có CSDL: $dbPath (không ghi đè dữ liệu)"; exit 0 }
try {
    $catalog = New-Object -ComObject ADOX.Catalog
    $catalog.Create("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=$dbPath;")
    [void][Runtime.InteropServices.Marshal]::ReleaseComObject($catalog)
    $sqlPath = Join-Path $PSScriptRoot 'CreateAccess.sql'
    $statements = [IO.File]::ReadAllText($sqlPath,[Text.Encoding]::UTF8) -split ';' |
        ForEach-Object { ($_ -split "`n" | Where-Object { $_ -notmatch '^\s*--' }) -join "`n" } |
        Where-Object { -not [string]::IsNullOrWhiteSpace($_) }
    $con = New-Object System.Data.OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=$dbPath;")
    $con.Open()
    try { foreach ($statement in $statements) { $cmd=$con.CreateCommand(); $cmd.CommandText=$statement.Trim(); [void]$cmd.ExecuteNonQuery(); $cmd.Dispose() } }
    finally { $con.Close(); $con.Dispose() }
    Write-Host "Đã tạo dữ liệu mẫu: $dbPath"
} catch {
    Remove-Item $dbPath -ErrorAction SilentlyContinue
    throw "Không thể tạo Access DB. Kiểm tra ACE 64-bit và chạy lại. Chi tiết: $($_.Exception.Message)"
}
