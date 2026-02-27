Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "  Building Docker Images for Minikube" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan

$root = (Get-Item $PSScriptRoot).Parent.Parent.FullName
Set-Location $root

Write-Host "`n[1/5] Building Identity Service..." -ForegroundColor Yellow
docker build -t agro-identity:latest -f src/Services/Identity/AgroSolutions.Identity.API/Dockerfile .

Write-Host "`n[2/5] Building Property Service..." -ForegroundColor Yellow
docker build -t agro-property:latest -f src/Services/Property/AgroSolutions.Property.API/Dockerfile .

Write-Host "`n[3/5] Building Sensor Ingestion Service..." -ForegroundColor Yellow
docker build -t agro-sensor:latest -f src/Services/SensorIngestion/AgroSolutions.SensorIngestion.API/Dockerfile .

Write-Host "`n[4/5] Building Alert Service..." -ForegroundColor Yellow
docker build -t agro-alert:latest -f src/Services/Alert/AgroSolutions.Alert.API/Dockerfile .

Write-Host "`n[5/5] Building API Gateway..." -ForegroundColor Yellow
docker build -t agro-gateway:latest -f src/Gateway/AgroSolutions.ApiGateway/Dockerfile .

Write-Host "`n=============================================" -ForegroundColor Cyan
Write-Host "  Loading images into Minikube..." -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan

minikube image load agro-identity:latest
minikube image load agro-property:latest
minikube image load agro-sensor:latest
minikube image load agro-alert:latest
minikube image load agro-gateway:latest

Write-Host "`n=============================================" -ForegroundColor Green
Write-Host "  All images built and loaded into Minikube!" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green
