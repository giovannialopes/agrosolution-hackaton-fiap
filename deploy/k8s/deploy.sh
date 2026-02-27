#!/bin/bash
set -e

echo "============================================="
echo "  AgroSolutions - Kubernetes Deploy (Minikube)"
echo "============================================="

echo ""
echo "[1/10] Creating namespace..."
kubectl apply -f namespace.yaml

echo ""
echo "[2/10] Creating secrets and configmaps..."
kubectl apply -f secrets.yaml
kubectl apply -f configmap.yaml

echo ""
echo "[3/10] Deploying PostgreSQL..."
kubectl apply -f postgres/postgres.yaml
echo "Waiting for PostgreSQL to be ready..."
kubectl wait --for=condition=ready pod -l app=postgres -n agrosolutions --timeout=120s

echo ""
echo "[4/10] Deploying RabbitMQ..."
kubectl apply -f rabbitmq/rabbitmq.yaml
echo "Waiting for RabbitMQ to be ready..."
kubectl wait --for=condition=ready pod -l app=rabbitmq -n agrosolutions --timeout=120s

echo ""
echo "[5/10] Deploying Identity Service..."
kubectl apply -f identity/identity.yaml

echo ""
echo "[6/10] Deploying Property Service..."
kubectl apply -f property/property.yaml

echo ""
echo "[7/10] Deploying Sensor Ingestion & Alert Services..."
kubectl apply -f sensor-ingestion/sensor-ingestion.yaml
kubectl apply -f alert/alert.yaml

echo ""
echo "[8/10] Deploying API Gateway & Ingress..."
kubectl apply -f gateway/gateway.yaml
kubectl apply -f ingress.yaml

echo ""
echo "[9/10] Deploying Observability Stack..."
kubectl apply -f observability/prometheus.yaml
kubectl apply -f observability/grafana.yaml
kubectl apply -f observability/jaeger.yaml
kubectl apply -f observability/seq.yaml
echo "Observability stack deployed (Prometheus, Grafana, Jaeger, Seq)"

echo ""
echo "[10/10] Deploying Jenkins CI/CD..."
kubectl apply -f observability/jenkins.yaml
echo "Jenkins deployed"

echo ""
echo "============================================="
echo "  Waiting for all services to be ready..."
echo "============================================="
kubectl wait --for=condition=ready pod -l app=identity-service -n agrosolutions --timeout=120s
kubectl wait --for=condition=ready pod -l app=property-service -n agrosolutions --timeout=120s
kubectl wait --for=condition=ready pod -l app=sensor-service -n agrosolutions --timeout=120s
kubectl wait --for=condition=ready pod -l app=alert-service -n agrosolutions --timeout=120s
kubectl wait --for=condition=ready pod -l app=api-gateway -n agrosolutions --timeout=120s

echo ""
echo "============================================="
echo "  Deploy complete! All services are running."
echo "============================================="
echo ""
kubectl get pods -n agrosolutions
echo ""
kubectl get services -n agrosolutions
echo ""
echo "Access Points:"
echo "  1. Add '127.0.0.1 agro.local' to /etc/hosts"
echo "  2. Run: minikube tunnel"
echo "  3. Application:  http://agro.local"
echo "  4. Grafana:      http://agro.local/grafana"
echo "  5. Jaeger:       http://agro.local/jaeger"
echo "  6. Seq:          http://agro.local/seq"
echo "  7. Prometheus:   http://agro.local/prometheus"
