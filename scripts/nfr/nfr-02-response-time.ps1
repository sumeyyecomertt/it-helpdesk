<#
IHD-63 / NFR-02: measures the API response time in the Docker test environment.

NFR-02: "The system shall answer 95% of 200 ticket creation and status change requests
within 500 ms, in the local Docker environment with a database of 5,000 synthetic tickets."

What the script does:
  1. Checks that the API is running (GET /health).
  2. Setup (not measured): creates synthetic tickets until the database holds -TotalTickets
     tickets (default 5,000). Only synthetic text is used.
  3. Warm-up (not measured): 5 create + 5 status change requests.
  4. Measurement: 100 x (create a ticket, then move it to In Progress) = 200 requests.
     Each request is timed from sending until the full answer is received.
  5. Prints the summary and writes every measured request to a CSV file.

Run from the repository root, with the API started by Docker on a fresh database:
  docker compose down -v
  docker compose up --build -d
  powershell -ExecutionPolicy Bypass -File scripts/nfr/nfr-02-response-time.ps1

Since IHD-72 the ticket endpoints need a login: the script logs in as the seeded synthetic
requester (creates tickets) and IT staff member (takes them). The demo password is the
synthetic Seed:DemoPassword from appsettings.json, not a real password.

Works with Windows PowerShell 5.1 and PowerShell 7.
#>
param(
    [string]$BaseUrl = "http://localhost:8080",
    [int]$TotalTickets = 5000,
    [int]$ExistingTickets = 5,      # tickets created by SeedData on a fresh database
    [int]$Pairs = 100,              # 100 creates + 100 status changes = 200 requests
    [int]$ThresholdMs = 500,
    [double]$RequiredShare = 0.95,
    [string]$CsvPath = "docs/nfr/nfr-02-raw-results.csv",
    [string]$RequesterEmail = "requester@logistics.example",
    [string]$StaffEmail = "staff1@logistics.example",
    [string]$DemoPassword = "Demo-Pass-2026"
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Net.Http

# One client per user, so each keeps its own login cookie.
function New-Client {
    $handler = New-Object System.Net.Http.HttpClientHandler
    $handler.UseCookies = $true
    $handler.CookieContainer = New-Object System.Net.CookieContainer
    $c = New-Object System.Net.Http.HttpClient($handler)
    $c.BaseAddress = New-Object System.Uri($BaseUrl)
    $c.Timeout = [TimeSpan]::FromSeconds(30)
    $c
}

$client = New-Client          # requester: health check and ticket creation
$staffClient = New-Client     # IT staff: status changes

function Send-Json {
    param([string]$Method, [string]$Path, [string]$Body, $Client = $client)

    $request = New-Object System.Net.Http.HttpRequestMessage((New-Object System.Net.Http.HttpMethod($Method)), $Path)
    if ($Body) {
        $request.Content = New-Object System.Net.Http.StringContent($Body, [System.Text.Encoding]::UTF8, "application/json")
    }

    $watch = [System.Diagnostics.Stopwatch]::StartNew()
    $response = $Client.SendAsync($request).GetAwaiter().GetResult()
    $text = $response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
    $watch.Stop()

    [pscustomobject]@{
        Status = [int]$response.StatusCode
        Ms     = $watch.Elapsed.TotalMilliseconds
        Body   = $text
    }
}

function New-Ticket([int]$n) {
    $body = '{"whatHappened":"Synthetic NFR-02 ticket ' + $n + '","where":"Warehouse 1"}'
    $result = Send-Json "POST" "/tickets" $body
    if ($result.Status -ne 201) { throw "Create failed with HTTP $($result.Status): $($result.Body)" }
    $id = ($result.Body | ConvertFrom-Json).id
    [pscustomobject]@{ Id = $id; Ms = $result.Ms; Status = $result.Status }
}

function Start-Work([int]$id) {
    $body = '{"status":"InProgress"}'
    $result = Send-Json "PATCH" "/tickets/$id/status" $body $staffClient
    if ($result.Status -ne 200) { throw "Status change failed for ticket ${id} with HTTP $($result.Status): $($result.Body)" }
    $result
}

# 1. Health check
$health = Send-Json "GET" "/health" $null
if ($health.Status -ne 200) { throw "API not healthy at $BaseUrl (HTTP $($health.Status)). Start it with 'docker compose up --build -d'." }
Write-Host "API is healthy at $BaseUrl"

# Log in (not measured)
function Connect-User([string]$Email, $Client) {
    $login = Send-Json "POST" "/auth/login" ('{"email":"' + $Email + '","password":"' + $DemoPassword + '"}') $Client
    if ($login.Status -ne 200) { throw "Login failed for $Email (HTTP $($login.Status)). Start the API on a fresh database: 'docker compose down -v'." }
}
Connect-User $RequesterEmail $client
Connect-User $StaffEmail $staffClient
Write-Host "Logged in as the synthetic requester and IT staff member"

# 2. Setup: fill the database to $TotalTickets (not measured)
$toCreate = $TotalTickets - $ExistingTickets - (2 * $Pairs) - 5
if ($toCreate -lt 0) { $toCreate = 0 }
Write-Host "Creating $toCreate synthetic tickets (setup, not measured)..."
for ($i = 1; $i -le $toCreate; $i++) {
    [void](New-Ticket $i)
    if ($i % 500 -eq 0) { Write-Host "  $i / $toCreate" }
}

# 3. Warm-up (not measured)
for ($i = 1; $i -le 5; $i++) {
    $t = New-Ticket (100000 + $i)
    [void](Start-Work $t.Id)
}
Write-Host "Warm-up done. Database holds about $($ExistingTickets + $toCreate + 5 + $Pairs) tickets during the measurement."

# 4. Measurement: 100 x (create, status change) = 200 requests
$results = New-Object System.Collections.Generic.List[object]
for ($i = 1; $i -le $Pairs; $i++) {
    $created = New-Ticket (200000 + $i)
    $results.Add([pscustomobject]@{ No = $results.Count + 1; Request = "POST /tickets"; TicketId = $created.Id; HttpStatus = $created.Status; Ms = [math]::Round($created.Ms, 1) })

    $changed = Start-Work $created.Id
    $results.Add([pscustomobject]@{ No = $results.Count + 1; Request = "PATCH /tickets/{id}/status"; TicketId = $created.Id; HttpStatus = $changed.Status; Ms = [math]::Round($changed.Ms, 1) })
}

# 5. Summary
$times = $results | ForEach-Object { [double]$_.Ms } | Sort-Object
$count = $times.Count
$within = ($times | Where-Object { $_ -le $ThresholdMs }).Count
$share = $within / $count

function Get-Percentile([double[]]$sorted, [double]$p) {
    $index = [math]::Ceiling($p * $sorted.Count) - 1
    if ($index -lt 0) { $index = 0 }
    $sorted[$index]
}

$creates = $results | Where-Object { $_.Request -eq "POST /tickets" } | ForEach-Object { [double]$_.Ms } | Sort-Object
$changes = $results | Where-Object { $_.Request -ne "POST /tickets" } | ForEach-Object { [double]$_.Ms } | Sort-Object

$dir = Split-Path -Parent $CsvPath
if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }
$results | Export-Csv -Path $CsvPath -NoTypeInformation -Encoding UTF8

$met = $share -ge $RequiredShare
Write-Host ""
Write-Host "NFR-02 result"
Write-Host "-------------"
Write-Host ("Requests measured      : {0} ({1} create, {2} status change)" -f $count, $creates.Count, $changes.Count)
Write-Host ("Within {0} ms          : {1} of {2} = {3:P1}" -f $ThresholdMs, $within, $count, $share)
Write-Host ("Required               : {0:P0}" -f $RequiredShare)
Write-Host ("Median / p95 / max (ms): {0:N1} / {1:N1} / {2:N1}" -f (Get-Percentile $times 0.5), (Get-Percentile $times 0.95), $times[-1])
Write-Host ("Create  p95 / max (ms) : {0:N1} / {1:N1}" -f (Get-Percentile $creates 0.95), $creates[-1])
Write-Host ("Status  p95 / max (ms) : {0:N1} / {1:N1}" -f (Get-Percentile $changes 0.95), $changes[-1])
Write-Host ("Threshold met          : {0}" -f $(if ($met) { "YES" } else { "NO" }))
Write-Host "Raw results            : $CsvPath"

$client.Dispose()
$staffClient.Dispose()
