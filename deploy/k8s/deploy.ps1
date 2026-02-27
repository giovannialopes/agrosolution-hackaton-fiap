Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "  AgroSolutions - Kubernetes Deploy (Minikube)" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan

Write-Host "`n[1/10] Creating namespace..." -ForegroundColor Yellow
kubectl apply -f namespace.yaml

Write-Host "`n[2/10] Creating secrets and configmaps..." -ForegroundColor Yellow
kubectl apply -f secrets.yaml
kubectl apply -f configmap.yaml

Write-Host "`n[3/10] Deploying PostgreSQL..." -ForegroundColor Yellow
kubectl apply -f postgres/postgres.yaml
Write-Host "Waiting for PostgreSQL to be ready..."
kubectl wait --for=condition=ready pod -l app=postgres -n agrosolutions --timeout=120s

Write-Host "`n[4/10] Deploying RabbitMQ..." -ForegroundColor Yellow
kubectl apply -f rabbitmq/rabbitmq.yaml
Write-Host "Waiting for RabbitMQ to be ready..."
kubectl wait --for=condition=ready pod -l app=rabbitmq -n agrosolutions --timeout=120s

Write-Host "`n[5/10] Deploying Identity Service..." -ForegroundColor Yellow
kubectl apply -f identity/identity.yaml

Write-Host "`n[6/10] Deploying Property Service..." -ForegroundColor Yellow
kubectl apply -f property/property.yaml

Write-Host "`n[7/10] Deploying Sensor & Alert Services..." -ForegroundColor Yellow
kubectl apply -f sensor-ingestion/sensor-ingestion.yaml
kubectl apply -f alert/alert.yaml

Write-Host "`n[8/10] Deploying API Gateway & Ingress..." -ForegroundColor Yellow
kubectl apply -f gateway/gateway.yaml
kubectl apply -f ingress.yaml

Write-Host "`n[9/10] Deploying Observability Stack..." -ForegroundColor Yellow
kubectl apply -f observability/prometheus.yaml
kubectl apply -f observability/grafana.yaml
kubectl apply -f observability/jaeger.yaml
kubectl apply -f observability/seq.yaml
Write-Host "Observability stack deployed (Prometheus, Grafana, Jaeger, Seq)"

Write-Host "`n[10/10] Deploying Jenkins CI/CD..." -ForegroundColor Yellow
kubectl apply -f observability/jenkins.yaml
Write-Host "Jenkins deployed"

Write-Host "`n=============================================" -ForegroundColor Cyan
Write-Host "  Waiting for all services to be ready..." -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan

kubectl wait --for=condition=ready pod -l app=identity-service -n agrosolutions --timeout=120s
kubectl wait --for=condition=ready pod -l app=property-service -n agrosolutions --timeout=120s
kubectl wait --for=condition=ready pod -l app=sensor-service -n agrosolutions --timeout=120s
kubectl wait --for=condition=ready pod -l app=alert-service -n agrosolutions --timeout=120s
kubectl wait --for=condition=ready pod -l app=api-gateway -n agrosolutions --timeout=120s

Write-Host "`n=============================================" -ForegroundColor Green
Write-Host "  Deploy complete! All services running." -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green

kubectl get pods -n agrosolutions
Write-Host ""
kubectl get services -n agrosolutions
Write-Host ""
Write-Host "Access Points:" -ForegroundColor Yellow
Write-Host "  1. Add '127.0.0.1 agro.local' to C:\Windows\System32\drivers\etc\hosts"
Write-Host "  2. Run: minikube tunnel"
Write-Host "  3. Application:  http://agro.local"
Write-Host "  4. Grafana:      http://agro.local/grafana"
Write-Host "  5. Jaeger:       http://agro.local/jaeger"
Write-Host "  6. Seq:          http://agro.local/seq"
Write-Host "  7. Prometheus:   http://agro.local/prometheus"
