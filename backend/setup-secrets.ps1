# Stores the connection string and a random JWT signing key in dotnet user-secrets
# (kept outside the repository, in your Windows profile). Run once per machine:
#     cd backend
#     .\setup-secrets.ps1
$project = Join-Path $PSScriptRoot "StudentManagement.API"

$server = Read-Host "SQL Server name (for example PSILENL154 or localhost)"
if (-not $server) { $server = "localhost" }

$db = Read-Host "Database name [StudentsManagement_ADO]"
if (-not $db) { $db = "StudentsManagement_ADO" }

$connection = "Server=$server;Database=$db;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"

$bytes = New-Object byte[] 48
$rng = New-Object System.Security.Cryptography.RNGCryptoServiceProvider
$rng.GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connection --project $project
dotnet user-secrets set "Jwt:Key" $key --project $project

Write-Host ""
Write-Host "Done. Current secrets:" -ForegroundColor Green
dotnet user-secrets list --project $project
