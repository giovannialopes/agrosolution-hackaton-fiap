# ============================================================
# AgroSolutions - Pipeline CI/CD Local (sem Jenkins)
# Execute este script para rodar a pipeline manualmente
# ============================================================

param(
    [switch]$SkipTests,
    [switch]$SkipDocker,
    [string]$Tag = "latest"
)

$ErrorActionPreference = "Stop"
$sw = [System.Diagnostics.Stopwatch]::StartNew()

function Write-Step($step, $msg) {
    Write-Host ""
    Write-Host "============================================================" -ForegroundColor Cyan
    Write-Host "  [$step] $msg" -ForegroundColor Cyan
    Write-Host "============================================================" -ForegroundColor Cyan
}

function Write-Success($msg) {
    Write-Host "  [OK] $msg" -ForegroundColor Green
}

function Write-Fail($msg) {
    Write-Host "  [FAIL] $msg" -ForegroundColor Red
    exit 1
}

# --- STAGE 1: Restore ---
Write-Step "1/6" "Restaurando pacotes NuGet..."
dotnet restore AgroSolutions.sln
if ($LASTEXITCODE -ne 0) { Write-Fail "Restore falhou" }
Write-Success "Pacotes restaurados"

# --- STAGE 2: Build ---
Write-Step "2/6" "Compilando solucao (Release)..."
dotnet build AgroSolutions.sln --configuration Release --no-restore
if ($LASTEXITCODE -ne 0) { Write-Fail "Build falhou" }
Write-Success "Build concluido"

# --- STAGE 3: Tests ---
if (-not $SkipTests) {
    Write-Step "3/6" "Executando testes unitarios..."

    $testProjects = @(
        "tests/Identity.UnitTests/Identity.UnitTests.csproj",
        "tests/Property.UnitTests/Property.UnitTests.csproj",
        "tests/SensorIngestion.UnitTests/SensorIngestion.UnitTests.csproj",
        "tests/Alert.UnitTests/Alert.UnitTests.csproj"
    )

    $failedTests = 0
    foreach ($proj in $testProjects) {
        $name = (Split-Path $proj -Leaf).Replace(".csproj", "")
        Write-Host "  Rodando $name..." -ForegroundColor Yellow
        dotnet test $proj --configuration Release --no-build --verbosity minimal
        if ($LASTEXITCODE -ne 0) {
            Write-Host "  [FAIL] $name" -ForegroundColor Red
            $failedTests++
        } else {
            Write-Host "  [PASS] $name" -ForegroundColor Green
        }
    }

    if ($failedTests -gt 0) {
        Write-Fail "$failedTests projeto(s) de teste falharam"
    }
    Write-Success "Todos os testes passaram"
} else {
    Write-Step "3/6" "Testes pulados (flag -SkipTests)"
}

# --- STAGE 4: Docker Build ---
if (-not $SkipDocker) {
    Write-Step "4/6" "Construindo imagens Docker..."

    $services = @(
        @{ Name = "identity-service";  Dockerfile = "src/Services/Identity/AgroSolutions.Identity.API/Dockerfile" },
        @{ Name = "property-service";  Dockerfile = "src/Services/Property/AgroSolutions.Property.API/Dockerfile" },
        @{ Name = "sensor-service";    Dockerfile = "src/Services/SensorIngestion/AgroSolutions.SensorIngestion.API/Dockerfile" },
        @{ Name = "alert-service";     Dockerfile = "src/Services/Alert/AgroSolutions.Alert.API/Dockerfile" },
        @{ Name = "api-gateway";       Dockerfile = "src/Gateway/AgroSolutions.ApiGateway/Dockerfile" }
    )

    foreach ($svc in $services) {
        Write-Host "  Building $($svc.Name):$Tag..." -ForegroundColor Yellow
        docker build -t "agrosolutions/$($svc.Name):$Tag" -f $svc.Dockerfile .
        if ($LASTEXITCODE -ne 0) { Write-Fail "Docker build falhou: $($svc.Name)" }
        Write-Success "$($svc.Name):$Tag construido"
    }
} else {
    Write-Step "4/6" "Docker build pulado (flag -SkipDocker)"
}

# --- STAGE 5: Validate Compose ---
Write-Step "5/6" "Validando docker-compose.yml..."
docker compose config --quiet 2>&1
Write-Success "Docker Compose valido"

# --- STAGE 6: Summary ---
$sw.Stop()
$elapsed = $sw.Elapsed

Write-Host ""
Write-Host "============================================================" -ForegroundColor Green
Write-Host "  PIPELINE CONCLUIDA COM SUCESSO!" -ForegroundColor Green
Write-Host "============================================================" -ForegroundColor Green
Write-Host ""
Write-Host "  Tempo total: $($elapsed.Minutes)m $($elapsed.Seconds)s" -ForegroundColor White
Write-Host "  Tag:         $Tag" -ForegroundColor White
Write-Host ""
Write-Host "  Proximo passo - Deploy local:" -ForegroundColor Yellow
Write-Host "    docker compose up -d --build" -ForegroundColor White
Write-Host ""
Write-Host "  Ou apenas rebuild de um servico:" -ForegroundColor Yellow
Write-Host "    docker compose up -d --build <service-name>" -ForegroundColor White
Write-Host ""
