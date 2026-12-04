$solutionPath = Join-Path $PSScriptRoot "ShareProject.sln"
$settingsPath = Join-Path $PSScriptRoot "coverage.runsettings"

# ファイルの存在確認
if (-not (Test-Path -LiteralPath $solutionPath -PathType Leaf)) {
    throw "Solution file not found: $solutionPath"
}

if (-not (Test-Path -LiteralPath $settingsPath -PathType Leaf)) {
    throw "Runsettings file not found: $settingsPath"
}

Write-Host "File validation succeeded." -ForegroundColor Green

# テストプロジェクトの定義
$testProjects = @(
    @{
        Name = "ServerProject.Tests"
        Path = Join-Path $PSScriptRoot "..\ServerProject\ServerProject.Tests\ServerProject.Tests.csproj"
    },
    @{
        Name = "ShareProject.Tests"
        Path = Join-Path $PSScriptRoot "ShareProject.Tests\ShareProject.Tests.csproj"
    }
)

# テストプロジェクトの存在確認
foreach ($project in $testProjects) {
    if (-not (Test-Path -LiteralPath $project.Path -PathType Leaf)) {
        throw "Test project not found: $($project.Path)"
    }
}

# 外部ツールの存在確認
if (-not (Get-Command dotnet -CommandType Application -ErrorAction SilentlyContinue)) {
    throw "dotnet CLI was not found."
}

if (-not (Get-Command reportgenerator -CommandType Application -ErrorAction SilentlyContinue)) {
    throw "ReportGenerator was not found."
}

Write-Host "Tool validation succeeded." -ForegroundColor Green

# テスト結果出力先の設定
$timestamp = Get-Date -Format "yyyyMMdd-HHmmss"
$uniqueId = [Guid]::NewGuid().ToString("N").Substring(0, 8)
$runId = "$timestamp-$uniqueId"

$resultsRoot = Join-Path $PSScriptRoot "TestResults"
$resultsPath = Join-Path $resultsRoot $runId

# テスト結果出力ディレクトリの作成
New-Item -ItemType Directory -Path $resultsRoot `
    -Force -ErrorAction Stop | Out-Null

New-Item -ItemType Directory -Path $resultsPath `
    -ErrorAction Stop | Out-Null

Write-Host "Test results directory: $resultsPath" -ForegroundColor Green

# テストプロジェクト単位で単体テストを実行
foreach ($project in $testProjects) {

    $projectResultsPath = Join-Path $resultsPath $project.Name

    New-Item -ItemType Directory `
        -Path $projectResultsPath `
        -ErrorAction Stop | Out-Null

    Write-Host "Running $($project.Name)..." -ForegroundColor Cyan

    dotnet test $project.Path `
        --collect:"XPlat Code Coverage" `
        --settings $settingsPath `
        --results-directory $projectResultsPath

    if ($LASTEXITCODE -ne 0) {
        throw "Unit tests failed: $($project.Name). Exit code: $LASTEXITCODE"
    }

    Write-Host "$($project.Name) succeeded." -ForegroundColor Green
}

Write-Host "All unit tests succeeded." -ForegroundColor Green

# カバレッジファイルの取得及び整理
foreach ($project in $testProjects) {

    $projectResultsPath = Join-Path $resultsPath $project.Name

    $coverageFiles = @(
        Get-ChildItem `
            -LiteralPath $projectResultsPath `
            -Recurse `
            -Filter "coverage.cobertura.xml" `
            -File `
            -ErrorAction Stop
    )

    # カバレッジファイルの件数確認
    if ($coverageFiles.Count -ne 1) {
        throw "Unexpected coverage file count: $($project.Name). Count: $($coverageFiles.Count)"
    }

    # カバレッジファイルのコピー
    $destinationPath = Join-Path $resultsPath "$($project.Name).xml"

    Copy-Item `
        -LiteralPath $coverageFiles[0].FullName `
        -Destination $destinationPath `
        -ErrorAction Stop

    Write-Host "Coverage file saved: $destinationPath" -ForegroundColor Green
}

# カバレッジファイルの検証
foreach ($project in $testProjects) {

    $coveragePath = Join-Path $resultsPath "$($project.Name).xml"

    # XML の読み込み
    try {
        [xml]$coverageXml = Get-Content `
            -LiteralPath $coveragePath `
            -Raw `
            -Encoding UTF8 `
            -ErrorAction Stop
    }
    catch {
        throw "Failed to read coverage XML: $coveragePath. $($_.Exception.Message)"
    }

    # ルートノードの確認
    $coverage = $coverageXml.SelectSingleNode("/coverage")

    if ($null -eq $coverage) {
        throw "Invalid coverage XML: $coveragePath"
    }

    # 測定対象アセンブリの確認
    $assemblyName = $project.Name -replace '\.Tests$', ''

    $packageNames = @(
        $coverageXml.SelectNodes("/coverage/packages/package") |
            ForEach-Object { $_.GetAttribute("name") }
    )

    if ($packageNames -notcontains $assemblyName) {
        throw "Expected assembly not found: $assemblyName"
    }

    # カバレッジ測定値の取得及び検証
    $counts = @{}

    foreach ($attribute in @(
        "lines-covered",
        "lines-valid",
        "branches-covered",
        "branches-valid"
    )) {
        $value = 0L

        if (-not [long]::TryParse(
            $coverage.GetAttribute($attribute), [ref]$value
        ) -or $value -lt 0) {
            throw "Invalid coverage attribute: $attribute in $coveragePath"
        }

        $counts[$attribute] = $value
    }

    if ($counts["lines-valid"] -eq 0 -or
        $counts["lines-covered"] -gt $counts["lines-valid"] -or
        $counts["branches-covered"] -gt $counts["branches-valid"]) {
        throw "Invalid coverage counts: $coveragePath"
    }

    # カバレッジ測定結果の表示
    $lineCoverage = "{0:P2}" -f (
        $counts["lines-covered"] / $counts["lines-valid"]
    )

    $branchCoverage = "N/A"

    if ($counts["branches-valid"] -gt 0) {
        $branchCoverage = "{0:P2}" -f (
            $counts["branches-covered"] / $counts["branches-valid"]
        )
    }

    Write-Host ""
    Write-Host $project.Name -ForegroundColor Cyan
    Write-Host "Line Coverage   : $lineCoverage"
    Write-Host "Branch Coverage : $branchCoverage"
    Write-Host "Coverage validation succeeded." -ForegroundColor Green
}

# カバレッジレポート出力先の設定
$reportPath = Join-Path $resultsPath "CoverageReport"

# カバレッジファイルパスの取得
$reportFiles = @(
    foreach ($project in $testProjects) {
        Join-Path $resultsPath "$($project.Name).xml"
    }
)

# カバレッジファイルパスの連結
$reports = $reportFiles -join ";"

# カバレッジレポートの生成
Write-Host "Generating coverage report..." -ForegroundColor Cyan

reportgenerator `
    "-reports:$reports" `
    "-targetdir:$reportPath" `
    "-reporttypes:Html"

# レポート生成結果の確認
if ($LASTEXITCODE -ne 0) {
    throw "Report generation failed. Exit code: $LASTEXITCODE"
}

# HTML ファイルの存在確認
$indexPath = Join-Path $reportPath "index.html"

if (-not (Test-Path -LiteralPath $indexPath -PathType Leaf)) {
    throw "Coverage report not found: $indexPath"
}

Write-Host "Coverage report generated successfully." -ForegroundColor Green
Write-Host "Report path: $indexPath"

# カバレッジレポートの表示
Write-Host "Opening coverage report..." -ForegroundColor Cyan

Start-Process -FilePath $indexPath -ErrorAction Stop

Write-Host ""
Write-Host "All processes completed successfully." -ForegroundColor Green