# Read-only smoke tests for the Development profile and the original sample accounts.
param([string]$BaseUrl = "https://localhost:7213/api")
$ErrorActionPreference = "Stop"
if (-not ([uri]$BaseUrl).IsLoopback) { throw "Only use a local test API." }

function Get-TestHeader([string]$Name, [string]$ExpectedRole) {
    $payload = @{ username = $Name; password = "123456" } | ConvertTo-Json
    $result = Invoke-RestMethod -Uri "$BaseUrl/auth/login" -Method Post -ContentType "application/json" -Body $payload
    if ($result.role -ne $ExpectedRole -or !$result.token) { throw "Login failed for $Name" }
    return @{ Authorization = "Bearer $($result.token)" }
}

function Test-Endpoint([hashtable]$Headers, [string]$Route, [int]$Expected) {
    try {
        $response = Invoke-WebRequest -Uri "$BaseUrl/$Route" -Headers $Headers -UseBasicParsing
        $actual = [int]$response.StatusCode
    } catch {
        if (!$_.Exception.Response) { throw }
        $actual = [int]$_.Exception.Response.StatusCode
    }
    if ($actual -ne $Expected) { throw "$Route returned $actual, expected $Expected" }
    Write-Output "PASS  $actual  GET /api/$Route"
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
$products = Invoke-RestMethod -Uri "$BaseUrl/products" -Headers $warehouse
if (!$products) { throw "The test needs a product with a barcode." }
$barcode = [uri]::EscapeDataString($products[0].barcode)
foreach ($path in @("customers", "products/barcode/$barcode")) {
    Test-Endpoint $admin $path 200
    Test-Endpoint $cashier $path 200
    Test-Endpoint $warehouse $path 403
}

# Verify the short form resolves to the same product, including leading zeroes.
foreach ($product in $products) {
    if ($product.barcode -cnotmatch '^[0-9]{3}$') { throw "Expected a three-digit barcode. Run Update-Database." }
    $shortCode = [int]$product.barcode
    $item = Invoke-RestMethod -Uri "$BaseUrl/products/barcode/$shortCode" -Headers $cashier
    if ($item.productId -ne $product.productId -or $item.barcode -ne $product.barcode) {
        throw "Incorrect POS lookup for $shortCode"
    }
}
Write-Output "PASS  $($products.Count) short barcode lookups"
Test-Endpoint $cashier "products/barcode/0001" 400
Test-Endpoint $cashier "products/barcode/1a" 400
