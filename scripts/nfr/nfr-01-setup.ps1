<#
IHD-79 / NFR-01: prepares the usability test. It does not measure anything.

NFR-01: "The system shall allow 5 out of 5 first-time test users to create a ticket from a
mobile phone browser without help in 60 seconds or less, for the task 'report a broken
barcode scanner'."

What the script does:
  1. Checks that the API is running (GET /health).
  2. Registers one synthetic requester account per participant (p1 ... p5@logistics.example),
     so that each participant sees only their own ticket. An account that already exists is
     reported and kept.
  3. Prints the addresses a phone on the same Wi-Fi can use to open the web page.

Run from the repository root, with the API started by Docker on a fresh database:
  docker compose down -v
  docker compose up --build -d
  powershell -ExecutionPolicy Bypass -File scripts/nfr/nfr-01-setup.ps1

The password is a synthetic test password for these local accounts only, not a real password.
If the phone cannot open the page, allow inbound TCP port 8080 in Windows Defender Firewall.

Works with Windows PowerShell 5.1 and PowerShell 7.
#>
param(
    [string]$BaseUrl = "http://localhost:8080",
    [int]$Participants = 5,
    [string]$Domain = "logistics.example",
    [string]$Password = "Usability-Test-2026",
    [int]$Port = 8080
)

$ErrorActionPreference = "Stop"

# 1. Health check
try {
    $health = Invoke-RestMethod -Uri "$BaseUrl/health" -Method Get
}
catch {
    Write-Error "The API is not reachable at $BaseUrl. Start it with 'docker compose up --build -d'."
}
if ($health.status -ne "ok") {
    Write-Error "The API answered, but the health check is not ok: $($health | ConvertTo-Json -Compress)"
}
Write-Host "API is running at $BaseUrl (database: $($health.database))."

# 2. One requester account per participant
Write-Host ""
Write-Host "Participant accounts"
Write-Host "--------------------"
for ($i = 1; $i -le $Participants; $i++) {
    $email = "p$i@$Domain"
    $body = @{ email = $email; password = $Password; displayName = "Participant P$i" } | ConvertTo-Json
    try {
        Invoke-RestMethod -Uri "$BaseUrl/auth/register" -Method Post -ContentType "application/json" -Body $body | Out-Null
        Write-Host "P$i : $email  (created)"
    }
    catch {
        $status = $_.Exception.Response.StatusCode.value__
        if ($status -eq 409) {
            Write-Host "P$i : $email  (already exists, kept)"
        }
        else {
            Write-Error "Registering $email failed with HTTP $status."
        }
    }
}
Write-Host "Password for all participant accounts: $Password"

# 3. Addresses for the phone
Write-Host ""
Write-Host "Open one of these addresses on the phone (same Wi-Fi as this computer):"
$addresses = [System.Net.Dns]::GetHostAddresses([System.Net.Dns]::GetHostName()) |
    Where-Object { $_.AddressFamily -eq [System.Net.Sockets.AddressFamily]::InterNetwork -and -not $_.ToString().StartsWith("127.") }
if (-not $addresses) {
    Write-Host "  No network address found. Check that this computer is connected to Wi-Fi."
}
foreach ($address in $addresses) {
    Write-Host "  http://$($address):$Port"
}
Write-Host ""
Write-Host "Before each participant: log in on the phone with that participant's account, so the"
Write-Host "test starts on the 'Report a problem' form (see docs/nfr/nfr-01-usability.md)."
