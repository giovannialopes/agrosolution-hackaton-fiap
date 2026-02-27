# 🌾 AgroSolutions — Plataforma de Agricultura 4.0

> Plataforma IoT de agricultura de precisão baseada em microsserviços que permite a produtores rurais monitorar suas propriedades em tempo real, receber alertas inteligentes e tomar decisões baseadas em dados climáticos e de sensores.

---

## Sumário

- [Visão Geral](#visão-geral)
- [Arquitetura](#arquitetura)
- [Stack Tecnológica](#stack-tecnológica)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Pré-requisitos](#pré-requisitos)
- [Como Executar](#como-executar)
  - [Docker Compose (recomendado)](#docker-compose-recomendado)
  - [Kubernetes (Minikube)](#kubernetes-minikube)
- [Microsserviços](#microsserviços)
- [API Endpoints](#api-endpoints)
- [Mensageria (RabbitMQ)](#mensageria-rabbitmq)
- [Observabilidade](#observabilidade)
- [CI/CD (Jenkins)](#cicd-jenkins)
- [Testes](#testes)
- [Princípios e Padrões](#princípios-e-padrões)
- [Segurança](#segurança)
- [Coleção Postman](#coleção-postman)
- [Dashboard Interativo de Arquitetura](#dashboard-interativo-de-arquitetura)
- [Equipe](#equipe)

---

## Visão Geral

A **AgroSolutions** é uma plataforma completa de agricultura de precisão que conecta sensores IoT no campo a um dashboard inteligente. O sistema:

- Recebe dados de sensores (umidade do solo, temperatura, precipitação)
- Processa eventos de forma assíncrona via mensageria
- Aplica regras de negócio para gerar alertas automáticos (seca, calor extremo, inundação)
- Integra dados climáticos em tempo real via API Open-Meteo
- Exibe tudo em um dashboard React moderno e responsivo

---

## Arquitetura

```
                    ┌──────────┐   ┌──────────┐   ┌──────────────┐
                    │ React SPA│   │  Mobile  │   │ Sensores IoT │
                    └─────┬────┘   └────┬─────┘   └──────┬───────┘
                          │             │                 │
                          ▼             ▼                 ▼
            ┌─────────────────────────────────────────────────────┐
            │            NGINX Ingress (agro.local)               │
            ├─────────────────────────────────────────────────────┤
            │            API Gateway (YARP :8080)                 │
            ├──────┬──────────┬──────────────┬────────────────────┤
            │      │          │              │                    │
            │  Identity   Property    SensorIngestion    Alert    │
            │   :5001      :5002         :5003          :5004    │
            │      │          │              │              │     │
            │  ┌───┴──┐  ┌───┴──┐     ┌────┴───┐    ┌────┴──┐  │
            │  │id_db │  │prop_db│     │sens_db │    │alt_db │  │
            │  └──┬───┘  └──┬───┘     └──┬─────┘    └──┬────┘  │
            │     └─────────┴────────────┴──────────────┘       │
            │              PostgreSQL 16                         │
            │                                                    │
            │   SensorIngestion ──► RabbitMQ ──► AlertService    │
            │                                                    │
            │   Prometheus │ Grafana │ Jaeger │ Seq │ Jenkins    │
            └────────────────────────────────────────────────────┘
                          │
                          ▼
                   Open-Meteo API
                 (Dados Climáticos)
```

---

## Stack Tecnológica

| Camada | Tecnologia | Versão |
|--------|-----------|--------|
| **Backend** | .NET / ASP.NET Core | 8.0 LTS |
| **Frontend** | React + Vite | 18 / 7.x |
| **Banco de Dados** | PostgreSQL | 16 |
| **Mensageria** | RabbitMQ | 3.13 |
| **API Gateway** | YARP (Reverse Proxy) | - |
| **Autenticação** | JWT (HS256) + BCrypt | - |
| **ORM** | Entity Framework Core | 8.x |
| **Validação** | FluentValidation | - |
| **CQRS** | MediatR | - |
| **Métricas** | Prometheus | 2.51 |
| **Dashboards** | Grafana | 10.4 |
| **Tracing** | Jaeger + OpenTelemetry | 1.55 |
| **Logging** | Serilog → Seq | 2024.1 |
| **CI/CD** | Jenkins (Pipeline-as-Code) | LTS JDK17 |
| **Containers** | Docker + Docker Compose | - |
| **Orquestração** | Kubernetes (Minikube) | 1.35 |
| **API Clima** | Open-Meteo | Gratuita |

---

## Estrutura do Projeto

```
AgroSolutions/
├── AgroSolutions.sln                  # Solution .NET
├── docker-compose.yml                 # Orquestração completa
├── Jenkinsfile                        # Pipeline CI/CD
│
├── src/
│   ├── BuildingBlocks/
│   │   ├── AgroSolutions.Common/          # DTOs, Middlewares, API Response
│   │   ├── AgroSolutions.MessageBus/      # Abstração RabbitMQ
│   │   └── AgroSolutions.Observability/   # OpenTelemetry, Serilog
│   │
│   ├── Gateway/
│   │   └── AgroSolutions.ApiGateway/      # YARP Reverse Proxy
│   │
│   ├── Services/
│   │   ├── Identity/                      # Autenticação (JWT + BCrypt)
│   │   │   ├── .API/
│   │   │   ├── .Application/
│   │   │   ├── .Domain/
│   │   │   └── .Infrastructure/
│   │   │
│   │   ├── Property/                      # CRUD Propriedades + Talhões
│   │   │   ├── .API/
│   │   │   ├── .Application/
│   │   │   ├── .Domain/
│   │   │   └── .Infrastructure/
│   │   │
│   │   ├── SensorIngestion/               # Ingestão IoT + Publish MQ
│   │   │   ├── .API/
│   │   │   ├── .Application/
│   │   │   ├── .Domain/
│   │   │   └── .Infrastructure/
│   │   │
│   │   └── Alert/                         # Motor de Regras + Consumer
│   │       ├── .API/
│   │       ├── .Application/
│   │       ├── .Domain/
│   │       └── .Infrastructure/
│   │
│   └── Dashboard/
│       └── agro-dashboard/                # React SPA (Vite + Nginx)
│
├── tests/
│   ├── Identity.UnitTests/
│   ├── Property.UnitTests/
│   ├── SensorIngestion.UnitTests/
│   └── Alert.UnitTests/
│
├── deploy/
│   ├── docker/                            # Docker Compose infra
│   ├── jenkins/                           # Jenkins Dockerfile + config
│   ├── k8s/                               # Manifests Kubernetes
│   └── observability/                     # Prometheus + Grafana configs
│
├── postman/                               # Coleção + Environment Postman
│
└── docs/
    └── architecture-app/                  # App React interativo do diagrama
```

---

## Pré-requisitos

| Ferramenta | Versão Mínima |
|-----------|--------------|
| [Docker Desktop](https://www.docker.com/products/docker-desktop) | 24.x |
| [Docker Compose](https://docs.docker.com/compose/) | 2.x |
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | 8.0 |
| [Node.js](https://nodejs.org/) | 18.x |
| [Minikube](https://minikube.sigs.k8s.io/) (opcional) | 1.35 |
| [kubectl](https://kubernetes.io/docs/tasks/tools/) (opcional) | 1.28+ |

---

## Como Executar

### Docker Compose (recomendado)

```bash
# 1. Clone o repositório
git clone <repo-url>
cd AgroSolutions

# 2. Suba toda a infraestrutura + serviços
docker compose up -d --build

# 3. Aguarde ~60s para todos os serviços iniciarem

# 4. Acesse
#    Dashboard:   http://localhost:3001
#    API Gateway: http://localhost:8080
#    Grafana:     http://localhost:3000  (admin/admin)
#    RabbitMQ:    http://localhost:15672 (guest/guest)
#    Jaeger:      http://localhost:16686
#    Seq:         http://localhost:8081
#    Jenkins:     http://localhost:9080
#    Prometheus:  http://localhost:9090
```

**Verificar saúde dos serviços:**

```bash
curl http://localhost:8080/health
# Deve retornar: 200 OK - Healthy
```

### Kubernetes (Minikube)

```powershell
# 1. Iniciar Minikube com recursos adequados
minikube start --driver=docker --cpus=4 --memory=4096 --addons=ingress

# 2. Buildar as imagens Docker
.\deploy\k8s\build-images.ps1

# 3. Carregar imagens no Minikube
minikube image load agro-identity:latest
minikube image load agro-property:latest
minikube image load agro-sensor:latest
minikube image load agro-alert:latest
minikube image load agro-gateway:latest

# 4. Deploy dos recursos
cd deploy\k8s
.\deploy.ps1

# 5. Iniciar tunnel (em terminal separado)
minikube tunnel

# 6. Adicionar ao hosts (como administrador)
# Adicione a linha: 127.0.0.1 agro.local
# Acessar via: http://agro.local
```

---

## Microsserviços

### Identity Service (`:5001`)

Autenticação e autorização de produtores rurais.

| Funcionalidade | Detalhes |
|----------------|---------|
| Registro | Criação de conta com validação |
| Login | Geração de JWT (1h expiração) |
| Senha | Hashing com BCrypt |
| Token | Claims: sub, email, name, role |

### Property Service (`:5002`)

CRUD de propriedades rurais e talhões.

| Funcionalidade | Detalhes |
|----------------|---------|
| Propriedades | Create, Read, Update, Delete |
| Talhões | Relação 1:N com Propriedade |
| Isolamento | Dados filtrados por OwnerId (JWT) |
| Culturas | Soja, Milho, Café, Cana, etc. |

### Sensor Ingestion Service (`:5003`)

Recepção de dados IoT e publicação na mensageria.

| Funcionalidade | Detalhes |
|----------------|---------|
| Ingestão | Leitura individual ou batch |
| Persistência | Write-through (DB + fila) |
| Publicação | Evento `sensor.data.received` |
| Histórico | Query por talhão, data, limite |

### Alert Service (`:5004`)

Motor de regras inteligente com consumo assíncrono.

| Regra | Condição | Severidade |
|-------|---------|-----------|
| Seca | Umidade solo < 30% | Medium/High |
| Calor Extremo | Temperatura > 40°C | Medium/High |
| Inundação | Precipitação > 100mm | Medium/High |

O motor usa **Strategy Pattern**, permitindo adicionar novas regras sem alterar código existente (Open/Closed Principle).

---

## API Endpoints

Todos os endpoints passam pelo **API Gateway** (`http://localhost:8080`).

### Autenticação

| Método | Endpoint | Descrição | Auth |
|--------|---------|-----------|------|
| POST | `/api/auth/register` | Registro de produtor | Não |
| POST | `/api/auth/login` | Login (retorna JWT) | Não |
| GET | `/api/auth/me` | Dados do usuário logado | Sim |

### Propriedades

| Método | Endpoint | Descrição | Auth |
|--------|---------|-----------|------|
| GET | `/api/properties` | Listar propriedades | Sim |
| POST | `/api/properties` | Criar propriedade | Sim |
| GET | `/api/properties/{id}` | Detalhes (com talhões) | Sim |
| PUT | `/api/properties/{id}` | Atualizar propriedade | Sim |
| DELETE | `/api/properties/{id}` | Remover propriedade | Sim |
| POST | `/api/properties/{id}/plots` | Adicionar talhão | Sim |

### Sensores

| Método | Endpoint | Descrição | Auth |
|--------|---------|-----------|------|
| POST | `/api/sensors/readings` | Enviar leitura | Sim |
| POST | `/api/sensors/readings/batch` | Enviar lote | Sim |
| GET | `/api/sensors/readings?plotId=&from=&to=&limit=` | Histórico | Sim |

### Alertas

| Método | Endpoint | Descrição | Auth |
|--------|---------|-----------|------|
| GET | `/api/alerts/active` | Alertas ativos | Sim |
| GET | `/api/alerts/plot/{plotId}` | Status do talhão | Sim |
| PUT | `/api/alerts/{id}/resolve` | Resolver alerta | Sim |

### Health Check

| Método | Endpoint | Descrição |
|--------|---------|-----------|
| GET | `/health` | Status do API Gateway |

---

## Mensageria (RabbitMQ)

A comunicação assíncrona entre microsserviços é feita via RabbitMQ com Topic Exchange.

```
Sensor Ingestion ──publish──► agro.events (Topic Exchange)
                                   │
                              routing key: sensor.data.received
                                   │
                              consume (Manual ACK)
                                   │
                              Alert Service (BackgroundService)
                                   │
                              Aplica regras ──► Gera alertas no alert_db
```

| Configuração | Valor |
|-------------|-------|
| Exchange | `agro.events` (Topic, Durable) |
| Routing Key | `sensor.data.received` |
| Queue | Durable, Manual ACK |
| Consumer | .NET BackgroundService |
| DLQ | Dead Letter Queue para falhas |

---

## Observabilidade

A plataforma implementa os 3 pilares da observabilidade:

| Pilar | Ferramenta | Porta | Credenciais |
|-------|-----------|-------|-------------|
| **Métricas** | Prometheus | `:9090` | - |
| **Dashboards** | Grafana | `:3000` | admin / admin |
| **Tracing** | Jaeger | `:16686` | - |
| **Logging** | Seq | `:8081` | - |

### Instrumentação

- **OpenTelemetry SDK** em todos os microsserviços
- Métricas customizadas: `request_duration`, `sensor_readings_total`, `alerts_generated_total`
- Traces distribuídos com correlation ID entre serviços
- Structured Logging via Serilog → Seq
- Dashboard Grafana pré-configurado com datasource Prometheus

---

## CI/CD (Jenkins)

Pipeline declarativo definido em `Jenkinsfile` com estágios paralelos.

```
Checkout → NuGet Restore → .NET Build → Unit Tests (4x paralelo) → Docker Build (5x paralelo) → Tag Latest → Validação
```

| Detalhes | Valor |
|---------|-------|
| Porta | `:9080` |
| Imagem | jenkins/jenkins:lts-jdk17 |
| Pipeline | Declarativo (Pipeline-as-Code) |
| Testes | 37 testes unitários (4 projetos em paralelo) |
| Docker | 5 imagens buildadas em paralelo |
| Plugins | Blue Ocean, Pipeline, Git |

---

## Testes

Testes unitários com **xUnit** + **Moq** + **FluentAssertions**, cobrindo domínio e handlers.

```bash
# Rodar todos os testes
dotnet test AgroSolutions.sln

# Rodar testes de um serviço específico
dotnet test tests/Alert.UnitTests
```

| Projeto | Testes | Cobertura |
|---------|--------|-----------|
| Identity.UnitTests | 9 | Login, Register, User entity |
| Property.UnitTests | 10 | CRUD Property, AddPlot, RuralProperty entity |
| SensorIngestion.UnitTests | 7 | Ingest handler, SensorReading entity |
| Alert.UnitTests | 11 | Processor, Entity, 3 regras de alerta |
| **Total** | **37** | - |

---

## Princípios e Padrões

| Princípio/Padrão | Aplicação |
|------------------|----------|
| **Clean Architecture** | Camadas API → Application → Domain ← Infrastructure |
| **Domain-Driven Design** | Aggregate Roots, Entities, Value Objects |
| **CQRS** | Commands e Queries separados via MediatR |
| **Event-Driven** | RabbitMQ entre Sensor Ingestion e Alert Service |
| **Strategy Pattern** | Motor de regras de alerta extensível |
| **SOLID** | SRP nos handlers, OCP no motor de alertas, DIP em todas as camadas |
| **Database-per-Service** | 4 bancos isolados (identity, property, sensor, alert) |
| **API Gateway** | YARP como ponto único de entrada |
| **Consistência Eventual** | Sem 2PC, cada serviço é autônomo |
| **Write-Through** | Sensor persiste local + publica evento |
| **RFC 7807** | ProblemDetails para respostas de erro padronizadas |

---

## Segurança

| Mecanismo | Implementação |
|----------|--------------|
| Autenticação | JWT com expiração de 1 hora |
| Senha | BCrypt com salt automático |
| Transporte | HTTPS no Ingress (self-signed local) |
| Segredos | Kubernetes Secrets / env vars |
| Rate Limiting | Configurado no API Gateway |
| CORS | Configurado por serviço |
| Isolamento de Dados | OwnerId extraído do JWT claims |

---

## Coleção Postman

A pasta `postman/` contém a coleção completa para testar todos os endpoints:

```
postman/
├── AgroSolutions-API.postman_collection.json
└── AgroSolutions-Environment.postman_environment.json
```

**Como usar:**

1. Importe ambos os arquivos no Postman
2. Selecione o environment "AgroSolutions - Local"
3. Execute o request "Register" ou "Login" para obter o token
4. O token é salvo automaticamente na variável `{{token}}`
5. Explore os demais endpoints

**Credenciais de teste:**

| Campo | Valor |
|-------|-------|
| Email | `giovanni@agro.com` |
| Senha | `123457` |
| Nome | `Giovanni Lopes` |

---

## Dashboard Interativo de Arquitetura

Além do dashboard principal, o projeto inclui uma aplicação React interativa para visualização da arquitetura, ideal para apresentações.

```bash
cd docs/architecture-app
npm install
npm run dev
```

Funcionalidades:

- **Arquitetura** — Diagrama interativo com todos os componentes e conexões
- **Fluxo de Dados** — Passo a passo do fluxo sensor → alerta
- **Infraestrutura** — Visão dos pods, services e ingress no Kubernetes
- **Regras** — Princípios, padrões, stack completa, segurança e estratégias

---

## Portas dos Serviços

| Serviço | Porta | Descrição |
|---------|-------|-----------|
| API Gateway | 8080 | Ponto de entrada único |
| Dashboard | 3001 | Frontend React |
| Identity Service | 5001 | Autenticação |
| Property Service | 5002 | Propriedades |
| Sensor Ingestion | 5003 | Dados IoT |
| Alert Service | 5004 | Alertas |
| PostgreSQL | 5432 | Banco de dados |
| RabbitMQ (AMQP) | 5672 | Mensageria |
| RabbitMQ (UI) | 15672 | Management console |
| Prometheus | 9090 | Métricas |
| Grafana | 3000 | Dashboards |
| Jaeger | 16686 | Tracing |
| Seq | 8081 | Logging |
| Jenkins | 9080 | CI/CD |

---

## Licença

Projeto acadêmico desenvolvido para hackathon — uso educacional.
