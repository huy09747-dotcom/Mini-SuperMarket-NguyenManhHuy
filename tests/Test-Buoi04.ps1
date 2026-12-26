# Checks the sample accounts without changing business data.
param([string]$BaseUrl = "https://localhost:7213/api")
$ErrorActionPreference = "Stop"
if (-not ([uri]$BaseUrl).IsLoopback) { throw "Only use a local test API." }

function Get-TestHeader([string]$Name, [string]$ExpectedRole) {
    $payload = @{ username = $Name; password = "123456" } | ConvertTo-Json
    $result = Invoke-RestMethod -Uri "$BaseUrl/auth/login" -Method Post -ContentType "application/json" -Body $payload
    if ($result.role -ne $ExpectedRole -or !$result.token) { throw "Login failed for $Name" }
    return @{ Authorization = "Bearer $($result.token)" }
}

function Test-Endpoint([hashtable]$Headers, [string]$Route, [int]$Expected, [string]$Method = "GET") {
    try {
        $response = Invoke-WebRequest -Uri "$BaseUrl/$Route" -Headers $Headers -Method $Method -UseBasicParsing
        $actual = [int]$response.StatusCode
    } catch {
        if (!$_.Exception.Response) { throw }
        $actual = [int]$_.Exception.Response.StatusCode
    }
    if ($actual -ne $Expected) { throw "$Route returned $actual, expected $Expected" }
    Write-Output "PASS  $actual  $Method /api/$Route"
}

Test-Endpoint @{} "users" 401
$admin = Get-TestHeader "admin01" "Admin"
$cashier = Get-TestHeader "cashier01" "Cashier"
$warehouse = Get-TestHeader "ware01" "Warehouse"
$report = "reports/daily?date=$(Get-Date -Format yyyy-MM-dd)"
foreach ($path in @("users", "orders", $report)) {
    Test-Endpoint $admin $path 200
    Test-Endpoint $cashier $path 403
    Test-Endpoint $warehouse $path 403
}
foreach ($path in @("products", "categories", "brands", "productbatches")) {
    Test-Endpoint $admin $path 200
    Test-Endpoint $cashier $path 403
    Test-Endpoint $warehouse $path 200
}
foreach ($path in @("pos/products", "pos/receipts")) {
    Test-Endpoint @{} $path 401
    Test-Endpoint $admin $path 200
    Test-Endpoint $cashier $path 200
    Test-Endpoint $warehouse $path 403
}
$receipts = Invoke-RestMethod -Uri "$BaseUrl/pos/receipts" -Headers $cashier
foreach ($receipt in $receipts) {
    if ($receipt.details -and $receipt.details.cashier -ne "cashier01") { throw "Unexpected cashier in receipt" }
    if (!$receipt.details -and $receipt.orderNumber -notmatch '^SD-261211-0(0[1-9]|1[0-5])$') { throw "Unexpected manual order" }
}
$catalog = Invoke-RestMethod -Uri "$BaseUrl/pos/products" -Headers $cashier
$products = Invoke-RestMethod -Uri "$BaseUrl/products" -Headers $warehouse
if (!$products) { throw "The test needs a product with a barcode." }
if ($catalog.Count -ne $products.Count) { throw "Incomplete POS catalog" }
$barcode = [uri]::EscapeDataString($products[0].barcode)
Test-Endpoint $admin "customers" 200
Test-Endpoint $cashier "customers" 200
Test-Endpoint $warehouse "customers" 403
$expectedLookup = if ($products[0].price -gt 0) { 200 } else { 409 }
Test-Endpoint $admin "products/barcode/$barcode" $expectedLookup
Test-Endpoint $cashier "products/barcode/$barcode" $expectedLookup
Test-Endpoint $warehouse "products/barcode/$barcode" 403

$batches = Invoke-RestMethod -Uri "$BaseUrl/productbatches" -Headers $warehouse
foreach ($batch in $batches) {
    if (!$batch.rowVersion) { throw "Missing version for batch $($batch.batchId)" }
}

# Verify the short form resolves to the same product, including leading zeroes.
foreach ($product in $products) {
    if ($product.barcode -cnotmatch '^[0-9]{3}$') { throw "Expected a three-digit barcode. Run Update-Database." }
    $shortCode = [int]$product.barcode
    $stock = 0
    foreach ($batch in $batches) {
        if ($batch.productId -eq $product.productId) { $stock += $batch.quantity }
    }
    if ($product.stockQuantity -ne $stock) { throw "Stock mismatch for $shortCode" }
    $entry = @($catalog | Where-Object { $_.barcode -eq $product.barcode })
    if ($entry.Count -ne 1 -or $entry[0].productName -ne $product.productName -or
        $entry[0].price -ne $product.price -or $entry[0].PSObject.Properties["importPrice"]) {
        throw "Invalid POS catalog entry for $shortCode"
    }
    if ($product.price -le 0) {
        Test-Endpoint $cashier "products/barcode/$shortCode" 409
        continue
    }
    $item = Invoke-RestMethod -Uri "$BaseUrl/products/barcode/$shortCode" -Headers $cashier
    if ($item.stockQuantity -ne $entry[0].stockQuantity -or $item.productId -ne $product.productId -or $item.barcode -ne $product.barcode) {
        throw "Incorrect POS lookup for $shortCode"
    }
}
Write-Output "PASS  $($products.Count) stock and barcode checks"
Test-Endpoint $cashier "products/barcode/0001" 400
Test-Endpoint $cashier "products/barcode/1a" 400

# The API must reject the same token after logout.
foreach ($header in @($admin, $warehouse, $cashier)) {
    Test-Endpoint $header "auth/logout" 204 "POST"
    Test-Endpoint $header "categories/staff-pos" 401
}
