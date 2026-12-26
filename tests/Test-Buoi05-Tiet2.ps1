# Start the Development API with the Buoi04 data and sample accounts first.
# All business data access in this script is read-only.
param([string]$BaseUrl = "https://localhost:7213/api")
$ErrorActionPreference = "Stop"
$BaseUrl = $BaseUrl.TrimEnd("/")
if (-not ([uri]$BaseUrl).IsLoopback) { throw "Only use a local test API." }

function Get-TestHeader([string]$Name, [string]$Role) {
    $payload = @{ username = $Name; password = "123456" } | ConvertTo-Json
    $result = Invoke-RestMethod "$BaseUrl/auth/login" -Method Post -ContentType "application/json" -Body $payload
    if ($result.role -ne $Role -or !$result.token) { throw "Login failed for $Name" }
    return @{ Authorization = "Bearer $($result.token)" }
}

function Test-Status([hashtable]$Headers, [string]$Path, [int]$Expected) {
    try {
        $response = Invoke-WebRequest "$BaseUrl/ado-products/$Path" -Headers $Headers -UseBasicParsing
        $status = [int]$response.StatusCode
    } catch {
        if (!$_.Exception.Response) { throw }
        $status = [int]$_.Exception.Response.StatusCode
    }
    if ($status -ne $Expected) { throw "$Path returned $status instead of $Expected" }
}

function Test-Product($Actual, $Expected) {
    foreach ($field in "productId", "barcode", "productName", "price", "stockQuantity") {
        if ($null -eq $Expected.$field -or $Actual.$field -cne $Expected.$field) {
            throw "Mismatch for barcode $($Expected.barcode) on $field"
        }
    }
    if (@($Actual.PSObject.Properties).Count -ne 5) { throw "Unexpected product fields" }
}

function Test-Snapshot([hashtable]$Headers, [string]$Query, $Expected) {
    $snapshot = Invoke-RestMethod "$BaseUrl/ado-products/disconnected-cache$Query" -Headers $Headers
    if ($snapshot.totalLoaded -ne $Expected.Count -or $snapshot.data.Count -ne $Expected.Count -or
        $snapshot.cachedAt -notmatch '^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}$') { throw "Bad snapshot metadata" }
    for ($i = 0; $i -lt $Expected.Count; $i++) { Test-Product $snapshot.data[$i] $Expected[$i] }
}

$admin = $cashier = $warehouse = $null
try {
    $admin = Get-TestHeader "admin01" "Admin"
    $cashier = Get-TestHeader "cashier01" "Cashier"
    $warehouse = Get-TestHeader "ware01" "Warehouse"
    foreach ($path in "barcode/001", "disconnected-cache") {
        Test-Status @{} $path 401
        Test-Status $warehouse $path 403
    }
    foreach ($path in "filter-stock", "count-by-category") {
        Test-Status @{} $path 401
        Test-Status $cashier $path 403
        Test-Status $admin $path 200
    }
    Write-Output "PASS  Role checks for all four endpoints"

    $products = Invoke-RestMethod "$BaseUrl/products" -Headers $warehouse
    $inventory = @($products | Sort-Object productId)
    $catalog = Invoke-RestMethod "$BaseUrl/pos/products" -Headers $cashier
    $sample = $inventory | Where-Object { $_.barcode -ceq "001" }
    if (!$sample) { throw "This exercise needs product 001 from the sample database." }
    Test-Snapshot $admin "" $inventory
    Test-Snapshot $admin "?forPos=true" $catalog
    Test-Snapshot $cashier "?forPos=false" $catalog
    Write-Output "PASS  $($inventory.Count) products in inventory and POS snapshots"

    foreach ($code in "1", "01", "001", "893456789001") {
        Test-Product (Invoke-RestMethod "$BaseUrl/ado-products/barcode/$code" -Headers $admin) $sample
    }
    Test-Status $admin "barcode/999999999999" 404
    Test-Status $admin "barcode/999999999001" 404
    Test-Status $admin "barcode/0001" 400
    Test-Status $admin "barcode/1a" 400
    foreach ($item in $catalog) {
        $path = "barcode/$($item.barcode)?forPos=false"
        if ($item.price -le 0) { Test-Status $cashier $path 409; continue }
        Test-Product (Invoke-RestMethod "$BaseUrl/ado-products/$path" -Headers $cashier) $item
        Test-Product (Invoke-RestMethod "$BaseUrl/ado-products/barcode/$($item.barcode)?forPos=true" -Headers $admin) $item
    }
    Write-Output "PASS  Short codes, classroom alias, missing/invalid codes and POS quantities"

    Test-Status $warehouse "filter-stock?minStock=-1" 400
    foreach ($limit in @(0, 50, $sample.stockQuantity)) {
        $expected = @($inventory | Where-Object { $_.stockQuantity -le $limit } | Sort-Object stockQuantity,productId)
        $actual = Invoke-RestMethod "$BaseUrl/ado-products/filter-stock?minStock=$limit" -Headers $warehouse
        if ($actual.Count -ne $expected.Count) { throw "Bad filter for $limit" }
        for ($i = 0; $i -lt $expected.Count; $i++) { Test-Product $actual[$i] $expected[$i] }
        Write-Output "PASS  Stock <= $limit returned $($expected.Count) products"
    }

    $groups = @($inventory | Group-Object categoryId)
    $counts = Invoke-RestMethod "$BaseUrl/ado-products/count-by-category" -Headers $warehouse
    if ($counts.Count -ne $groups.Count) { throw "Bad category count" }
    foreach ($group in $groups) {
        $row = @($counts | Where-Object { $_.categoryId -eq $group.Name })
        if ($row.Count -ne 1 -or $row[0].total -ne $group.Count -or
            $row[0].categoryName -cne $group.Group[0].categoryName) { throw "Bad totals for category $($group.Name)" }
    }
    Write-Output "PASS  $($groups.Count) categories match the inventory"

    $times = 1..20 | ForEach-Object {
        $timer = [Diagnostics.Stopwatch]::StartNew()
        $null = Invoke-RestMethod "$BaseUrl/ado-products/barcode/893456789001" -Headers $admin
        $timer.Stop()
        $timer.Elapsed.TotalMilliseconds
    }
    $sorted = @($times | Sort-Object)
    Write-Output ("Warm barcode requests (20), p95 {0:N1} ms, max {1:N1} ms" -f $sorted[18], $sorted[19])
} finally {
    foreach ($headers in $admin, $cashier, $warehouse) {
        if ($headers) { $null = Invoke-RestMethod "$BaseUrl/auth/logout" -Method Post -Headers $headers }
    }
}
