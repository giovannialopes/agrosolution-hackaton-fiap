import { useState } from 'react';
import { COMPONENTS, LAYERS } from './data';
import './App.css';

function MethodBadge({ method }) {
  const colors = { GET: '#22c55e', POST: '#3b82f6', PUT: '#f59e0b', DELETE: '#ef4444', ALL: '#8b5cf6' };
  const c = colors[method] || '#94a3b8';
  return (
    <span className="method-badge" style={{ color: c, background: c + '15', borderColor: c + '30' }}>
      {method}
    </span>
  );
}

function Sidebar({ selected }) {
  const comp = COMPONENTS.find(c => c.id === selected);

  if (!comp) {
    return (
      <aside className="sidebar">
        <div className="sb-header">
          <div className="sb-eyebrow">ARQUITETURA</div>
          <h2 className="sb-title">AgroSolutions</h2>
          <p className="sb-subtitle">Selecione um componente no diagrama para ver detalhes</p>
        </div>
        <div className="sb-section">
          <h3 className="sb-section-title">Visão Geral</h3>
          <div className="stat-grid">
            <div className="stat-card"><div className="stat-val" style={{color:'var(--green)'}}>4</div><div className="stat-label">Microsserviços</div></div>
            <div className="stat-card"><div className="stat-val" style={{color:'var(--blue)'}}>4</div><div className="stat-label">Databases</div></div>
            <div className="stat-card"><div className="stat-val" style={{color:'var(--purple)'}}>13</div><div className="stat-label">Pods K8s</div></div>
            <div className="stat-card"><div className="stat-val" style={{color:'var(--orange)'}}>37</div><div className="stat-label">Unit Tests</div></div>
          </div>
        </div>
        <div className="sb-section">
          <h3 className="sb-section-title">Tecnologias</h3>
          <div className="tech-grid">
            {['.NET 8','C#','PostgreSQL 16','RabbitMQ','Kubernetes','Docker','React','YARP','OpenTelemetry','Jenkins','Clean Architecture','DDD','CQRS','MediatR','FluentValidation','Serilog'].map(t => (
              <span className="tech-chip" key={t}>{t}</span>
            ))}
          </div>
        </div>
        <div className="sb-section">
          <h3 className="sb-section-title">Legenda</h3>
          <div className="legend-list">
            {LAYERS.filter(l => l.id !== 'external-api').map(l => (
              <div className="legend-item" key={l.id}>
                <span className="legend-dot" style={{background:l.color}} />
                {l.label}
              </div>
            ))}
          </div>
        </div>
        <div className="sb-footer">
          <div className="sb-footer-item"><span style={{color:'var(--green)',fontWeight:800}}>NET 8</span><span>Backend</span></div>
          <div className="sb-footer-item"><span style={{color:'var(--blue)',fontWeight:800}}>React</span><span>Frontend</span></div>
          <div className="sb-footer-item"><span style={{color:'var(--purple)',fontWeight:800}}>K8s</span><span>Orquestração</span></div>
        </div>
      </aside>
    );
  }

  return (
    <aside className="sidebar">
      <div className="sb-header">
        <div className="sb-eyebrow">COMPONENTE</div>
        <h2 className="sb-title">
          <span style={{marginRight:10}}>{comp.icon}</span>
          {comp.label}
        </h2>
        <p className="sb-subtitle">{comp.sub}</p>
        <div className="sb-tags">
          {comp.tags.map(t => <span className="sb-tag" key={t}>{t}</span>)}
        </div>
      </div>

      {comp.stats && (
        <div className="sb-section">
          <h3 className="sb-section-title">Métricas</h3>
          <div className="stat-grid">
            {comp.stats.map((s, i) => (
              <div className="stat-card" key={i}>
                <div className="stat-val" style={{color:s.color}}>{s.value}</div>
                <div className="stat-label">{s.label}</div>
              </div>
            ))}
          </div>
        </div>
      )}

      {comp.endpoints && (
        <div className="sb-section">
          <h3 className="sb-section-title">Endpoints</h3>
          <ul className="endpoint-list">
            {comp.endpoints.map((e, i) => (
              <li key={i}>
                <MethodBadge method={e.method} />
                <code>{e.path}</code>
              </li>
            ))}
          </ul>
        </div>
      )}

      {comp.features && (
        <div className="sb-section">
          <h3 className="sb-section-title">Características</h3>
          <ul className="feature-list">
            {comp.features.map((f, i) => (
              <li key={i}>
                <span className="feature-dot" style={{background: comp.color}} />
                {f}
              </li>
            ))}
          </ul>
        </div>
      )}

      {comp.pipeline && (
        <div className="sb-section">
          <h3 className="sb-section-title">Pipeline Stages</h3>
          <div className="pipeline-row">
            {comp.pipeline.map((s, i) => (
              <div key={i} className="pipeline-item">
                <span className="pipeline-stage">{s}</span>
                {i < comp.pipeline.length - 1 && <span className="pipeline-arrow">→</span>}
              </div>
            ))}
          </div>
        </div>
      )}

      <div className="sb-footer">
        <div className="sb-footer-item"><span style={{color:'var(--green)',fontWeight:800}}>NET 8</span><span>Backend</span></div>
        <div className="sb-footer-item"><span style={{color:'var(--blue)',fontWeight:800}}>React</span><span>Frontend</span></div>
        <div className="sb-footer-item"><span style={{color:'var(--purple)',fontWeight:800}}>K8s</span><span>Orquestração</span></div>
      </div>
    </aside>
  );
}

function DiagramNode({ comp, isSelected, onClick }) {
  const c = comp.color;
  return (
    <button
      className={`diagram-node ${isSelected ? 'selected' : ''}`}
      style={{ '--node-color': c, '--node-bg': c + '10', '--node-border': c + (isSelected ? '' : '40') }}
      onClick={() => onClick(comp.id)}
    >
      <span className="node-icon">{comp.icon}</span>
      <div className="node-info">
        <span className="node-label">{comp.label}</span>
        <span className="node-sub">{comp.sub}</span>
      </div>
      <span className="node-dot" style={{background: c}} />
    </button>
  );
}

function LayerRow({ layer, children }) {
  return (
    <div className="layer-row">
      <div className="layer-label" style={{'--lc': layer.color}}>
        <span className="layer-line" style={{background: layer.color}} />
        <span className="layer-text">{layer.label}</span>
      </div>
      <div className="layer-content">
        {children}
      </div>
    </div>
  );
}

function FlowArrow({ label, color = '#334155' }) {
  return (
    <div className="flow-arrow">
      <div className="flow-line" style={{background: `linear-gradient(to bottom, transparent, ${color}40, transparent)`}}>
        <div className="flow-particle" style={{background: color}} />
      </div>
      {label && <span className="flow-label">{label}</span>}
    </div>
  );
}

function MsgFlow() {
  return (
    <div className="msg-flow-row">
      <div className="msg-tag producer">📊 Sensor Ingestion</div>
      <div className="msg-connector">
        <div className="msg-line pub" />
        <span className="msg-connector-label">publish</span>
      </div>
      <div className="msg-tag exchange">📬 agro.events<br/><small>sensor.data.received</small></div>
      <div className="msg-connector">
        <div className="msg-line con" />
        <span className="msg-connector-label">consume</span>
      </div>
      <div className="msg-tag consumer">🚨 Alert Service<br/><small>BackgroundService</small></div>
    </div>
  );
}

function RegrasView() {
  const principios = [
    { icon: '🏛️', title: 'Clean Architecture', desc: 'Separação em camadas: Domain, Application, Infrastructure, API. Dependências apontam para o centro (Domain), garantindo independência de frameworks.' },
    { icon: '📦', title: 'Domain-Driven Design (DDD)', desc: 'Aggregate Roots, Entities e Value Objects no Property Service. Cada microsserviço possui seu Bounded Context isolado.' },
    { icon: '⚡', title: 'CQRS (Command Query Separation)', desc: 'Commands e Queries separados via MediatR Pipeline. Handlers independentes com responsabilidade única.' },
    { icon: '🔄', title: 'Event-Driven Architecture', desc: 'Comunicação assíncrona entre Sensor Ingestion e Alert Service via RabbitMQ. Desacoplamento total entre produtores e consumidores.' },
    { icon: '🧩', title: 'Strategy Pattern', desc: 'Motor de regras de alerta extensível. Novas regras (seca, calor, inundação) podem ser adicionadas sem modificar código existente (OCP).' },
    { icon: '📐', title: 'SOLID Principles', desc: 'Single Responsibility nos Handlers, Open/Closed no motor de alertas, Dependency Inversion em todas as camadas, Interface Segregation nos repositórios.' },
  ];

  const techStack = [
    { category: 'Backend', color: '#8b5cf6', items: [
      { name: '.NET 8', detail: 'LTS, ASP.NET Core Web API' },
      { name: 'C#', detail: 'Linguagem principal' },
      { name: 'Entity Framework Core', detail: 'ORM, Code-First Migrations' },
      { name: 'MediatR', detail: 'CQRS, Pipeline Behaviors' },
      { name: 'FluentValidation', detail: 'Validação de Commands/DTOs' },
      { name: 'Serilog', detail: 'Structured Logging → Seq' },
      { name: 'BCrypt.Net', detail: 'Password Hashing' },
      { name: 'YARP', detail: 'Reverse Proxy / API Gateway' },
    ]},
    { category: 'Frontend', color: '#22c55e', items: [
      { name: 'React 18', detail: 'SPA com Hooks' },
      { name: 'Vite', detail: 'Build tool (HMR)' },
      { name: 'Recharts', detail: 'AreaChart para dados IoT' },
      { name: 'React Router', detail: 'Navegação SPA' },
      { name: 'Nginx', detail: 'Serve build estático' },
    ]},
    { category: 'Banco de Dados', color: '#f59e0b', items: [
      { name: 'PostgreSQL 16', detail: 'Database-per-Service (4 DBs)' },
      { name: 'identity_db', detail: 'Users, credenciais (BCrypt)' },
      { name: 'property_db', detail: 'RuralProperties + Plots (1:N)' },
      { name: 'sensor_db', detail: 'SensorReadings (alto volume)' },
      { name: 'alert_db', detail: 'Alerts (tipo, severidade, status)' },
    ]},
    { category: 'Mensageria', color: '#ef4444', items: [
      { name: 'RabbitMQ 3.13', detail: 'Message Broker AMQP' },
      { name: 'Topic Exchange', detail: 'agro.events (roteamento flexível)' },
      { name: 'Durable Queues', detail: 'Sobrevive a restarts' },
      { name: 'Manual ACK', detail: 'Garante processamento' },
      { name: 'BackgroundService', detail: 'Consumer .NET nativo' },
    ]},
    { category: 'Orquestração', color: '#8b5cf6', items: [
      { name: 'Kubernetes', detail: 'Minikube (local)' },
      { name: 'Docker', detail: 'Multi-stage Dockerfiles' },
      { name: 'Docker Compose', detail: 'Dev environment local' },
      { name: 'NGINX Ingress', detail: 'agro.local routing' },
      { name: 'Helm-like YAMLs', detail: 'Deployments, Services, PVCs, Secrets' },
    ]},
    { category: 'Observabilidade', color: '#06b6d4', items: [
      { name: 'Prometheus', detail: 'Métricas pull-based (:9090)' },
      { name: 'Grafana', detail: 'Dashboards visuais (:3000)' },
      { name: 'Jaeger', detail: 'Distributed Tracing (:16686)' },
      { name: 'Seq', detail: 'Structured Logging (:5341)' },
      { name: 'OpenTelemetry', detail: 'SDK em todos os serviços' },
    ]},
    { category: 'CI/CD', color: '#ec4899', items: [
      { name: 'Jenkins', detail: 'LTS JDK17 (:9080)' },
      { name: 'Jenkinsfile', detail: 'Pipeline-as-Code declarativo' },
      { name: 'Blue Ocean', detail: 'UI moderna para pipelines' },
      { name: 'Parallel Stages', detail: '4 testes + 5 builds simultâneos' },
    ]},
    { category: 'API Externa', color: '#22c55e', items: [
      { name: 'Open-Meteo', detail: 'Dados climáticos (gratuita)' },
      { name: 'Previsão 7 dias', detail: 'Máx/mín, chuva, UV, WMO' },
      { name: 'Insights Agrícolas', detail: 'Recomendações automáticas' },
    ]},
  ];

  const errorStrategy = [
    { level: '1', title: 'Validação de Entrada', desc: 'FluentValidation nos Commands/DTOs', color: '#22c55e' },
    { level: '2', title: 'Exceções de Domínio', desc: 'DomainException, NotFoundException', color: '#3b82f6' },
    { level: '3', title: 'Middleware Global', desc: 'ExceptionHandlingMiddleware → ProblemDetails (RFC 7807)', color: '#8b5cf6' },
    { level: '4', title: 'Circuit Breaker', desc: 'Polly para chamadas entre serviços', color: '#f59e0b' },
    { level: '5', title: 'Retry com Backoff', desc: 'Para operações de mensageria', color: '#ef4444' },
    { level: '6', title: 'Dead Letter Queue', desc: 'Mensagens que falharam N vezes vão para DLQ', color: '#ec4899' },
  ];

  const security = [
    { icon: '🔑', text: 'JWT com expiração de 1 hora (HS256)' },
    { icon: '🔒', text: 'Senhas hasheadas com BCrypt (salt automático)' },
    { icon: '🛡️', text: 'HTTPS no Ingress (self-signed para local)' },
    { icon: '🗝️', text: 'Kubernetes Secrets para connection strings e JWT key' },
    { icon: '⏱️', text: 'Rate limiting no API Gateway' },
    { icon: '🌐', text: 'CORS configurado por serviço' },
    { icon: '👤', text: 'Isolamento de dados por OwnerId via JWT claims' },
  ];

  return (
    <div className="regras-view">
      <div className="flow-view-header">
        <h2>Regras, Princípios & Tecnologias</h2>
        <p>Toda a infraestrutura, padrões de projeto e stack tecnológica da plataforma</p>
      </div>

      {/* PRINCIPIOS */}
      <div className="rv-section">
        <h3 className="rv-section-title"><span className="rv-dot" style={{background:'#8b5cf6'}} />Princípios & Padrões de Projeto</h3>
        <div className="rv-principles-grid">
          {principios.map((p, i) => (
            <div className="rv-principle-card" key={i}>
              <div className="rv-principle-icon">{p.icon}</div>
              <div>
                <strong>{p.title}</strong>
                <p>{p.desc}</p>
              </div>
            </div>
          ))}
        </div>
      </div>

      {/* TECH STACK */}
      <div className="rv-section">
        <h3 className="rv-section-title"><span className="rv-dot" style={{background:'#3b82f6'}} />Stack Tecnológica Completa</h3>
        <div className="rv-tech-grid">
          {techStack.map((cat, i) => (
            <div className="rv-tech-category" key={i}>
              <div className="rv-tech-cat-header" style={{borderColor: cat.color + '40'}}>
                <span className="rv-tech-cat-dot" style={{background: cat.color}} />
                <span style={{color: cat.color}}>{cat.category}</span>
              </div>
              <ul className="rv-tech-list">
                {cat.items.map((item, j) => (
                  <li key={j}>
                    <span className="rv-tech-name">{item.name}</span>
                    <span className="rv-tech-detail">{item.detail}</span>
                  </li>
                ))}
              </ul>
            </div>
          ))}
        </div>
      </div>

      {/* ERROR STRATEGY */}
      <div className="rv-section">
        <h3 className="rv-section-title"><span className="rv-dot" style={{background:'#ef4444'}} />Estratégia de Tratamento de Erros</h3>
        <div className="rv-error-levels">
          {errorStrategy.map((e, i) => (
            <div className="rv-error-level" key={i}>
              <div className="rv-error-num" style={{background: e.color}}>{e.level}</div>
              <div className="rv-error-info">
                <strong>{e.title}</strong>
                <span>{e.desc}</span>
              </div>
            </div>
          ))}
        </div>
      </div>

      {/* SECURITY */}
      <div className="rv-section">
        <h3 className="rv-section-title"><span className="rv-dot" style={{background:'#22c55e'}} />Segurança</h3>
        <div className="rv-security-grid">
          {security.map((s, i) => (
            <div className="rv-security-item" key={i}>
              <span className="rv-security-icon">{s.icon}</span>
              <span>{s.text}</span>
            </div>
          ))}
        </div>
      </div>

      {/* CONSISTENCY & SCALABILITY */}
      <div className="rv-section-row">
        <div className="rv-section rv-half">
          <h3 className="rv-section-title"><span className="rv-dot" style={{background:'#f59e0b'}} />Consistência Eventual</h3>
          <ul className="rv-bullet-list">
            <li>Microsserviços eventualmente consistentes</li>
            <li>Sensor Ingestion: persiste local + publica evento</li>
            <li>Se RabbitMQ offline, dados ficam no sensor_db</li>
            <li>Outbox Pattern (simplificado) para reenvio</li>
            <li>Sem transações distribuídas (2PC)</li>
            <li>Cada serviço é autônomo</li>
          </ul>
        </div>
        <div className="rv-section rv-half">
          <h3 className="rv-section-title"><span className="rv-dot" style={{background:'#06b6d4'}} />Escalabilidade</h3>
          <ul className="rv-bullet-list">
            <li>Escala horizontal via Kubernetes (replicas)</li>
            <li>Sensor Ingestion: 2 réplicas (alto throughput)</li>
            <li>Competing consumers pattern (RabbitMQ)</li>
            <li>PostgreSQL: read replicas (futuro)</li>
            <li>API Gateway (YARP): load balancing</li>
            <li>Cada serviço pode escalar independentemente</li>
          </ul>
        </div>
      </div>

      {/* RESPONSE PATTERN */}
      <div className="rv-section">
        <h3 className="rv-section-title"><span className="rv-dot" style={{background:'#8b5cf6'}} />Padrão de Resposta de Erro (RFC 7807)</h3>
        <pre className="rv-code-block">{`{
  "type": "https://tools.ietf.org/html/rfc7807",
  "title": "Validation Error",
  "status": 400,
  "detail": "One or more validation errors occurred.",
  "errors": {
    "email": ["Email is required"],
    "password": ["Password must be at least 6 characters"]
  }
}`}</pre>
      </div>
    </div>
  );
}

function DataFlowView() {
  const steps = [
    { icon: '📡', title: 'Sensor IoT', desc: 'Dispositivo no campo coleta dados de temperatura, umidade do solo e precipitação', color: '#22c55e' },
    { icon: '🌐', title: 'NGINX Ingress', desc: 'Recebe POST /api/sensors/readings via HTTP. Aplica CORS, rate limiting e encaminha', color: '#22c55e' },
    { icon: '🔀', title: 'API Gateway (YARP)', desc: 'Roteia para o Sensor Ingestion Service na porta 5003. Adiciona tracing OpenTelemetry', color: '#3b82f6' },
    { icon: '📊', title: 'Sensor Ingestion', desc: 'Valida dados (FluentValidation), persiste no sensor_db (Write-Through) e publica evento no RabbitMQ', color: '#8b5cf6' },
    { icon: '🗄️', title: 'sensor_db', desc: 'PostgreSQL persiste a leitura com timestamp, plotId, soilMoisture, temperature e precipitation', color: '#f59e0b' },
    { icon: '📬', title: 'RabbitMQ', desc: 'Exchange agro.events (Topic) recebe mensagem com routing key sensor.data.received', color: '#ef4444' },
    { icon: '🚨', title: 'Alert Service', desc: 'BackgroundService consome o evento (Manual ACK). Aplica 3 regras via Strategy Pattern', color: '#f59e0b' },
    { icon: '⚡', title: 'Regras de Alerta', desc: 'Seca (<30% umidade 24h) · Calor Extremo (>40°C) · Inundação (>100mm precipitação)', color: '#ef4444' },
    { icon: '🗄️', title: 'alert_db', desc: 'Se regra dispara, alerta é persistido com tipo, severidade, plotId e timestamp', color: '#f59e0b' },
    { icon: '🖥️', title: 'Dashboard React', desc: 'Frontend consulta GET /api/alerts/active e exibe alertas com badge de tipo e botão resolver', color: '#22c55e' },
  ];

  return (
    <div className="flow-view">
      <div className="flow-view-header">
        <h2>Fluxo de Dados Principal</h2>
        <p>Caminho completo: do sensor IoT no campo até o alerta no dashboard do produtor</p>
      </div>
      <div className="flow-steps">
        {steps.map((s, i) => (
          <div key={i} className="flow-step-wrapper">
            <div className="flow-step" style={{ '--sc': s.color }}>
              <div className="flow-step-number" style={{ background: s.color }}>{i + 1}</div>
              <div className="flow-step-icon">{s.icon}</div>
              <div className="flow-step-info">
                <strong>{s.title}</strong>
                <span>{s.desc}</span>
              </div>
            </div>
            {i < steps.length - 1 && (
              <div className="flow-step-connector">
                <div className="fsc-line" style={{ background: `linear-gradient(to bottom, ${s.color}50, ${steps[i + 1].color}50)` }}>
                  <div className="fsc-particle" style={{ background: steps[i + 1].color }} />
                </div>
              </div>
            )}
          </div>
        ))}
      </div>
    </div>
  );
}

function InfraView() {
  const pods = [
    { name: 'identity-service', status: 'Running', ready: '1/1', restarts: 0, image: 'agro-identity:latest', color: '#8b5cf6' },
    { name: 'property-service', status: 'Running', ready: '1/1', restarts: 0, image: 'agro-property:latest', color: '#8b5cf6' },
    { name: 'sensor-service', status: 'Running', ready: '2/2', restarts: 0, image: 'agro-sensor:latest', color: '#8b5cf6' },
    { name: 'alert-service', status: 'Running', ready: '1/1', restarts: 0, image: 'agro-alert:latest', color: '#8b5cf6' },
    { name: 'api-gateway', status: 'Running', ready: '1/1', restarts: 0, image: 'agro-gateway:latest', color: '#3b82f6' },
    { name: 'postgres', status: 'Running', ready: '1/1', restarts: 0, image: 'postgres:16-alpine', color: '#f59e0b' },
    { name: 'rabbitmq', status: 'Running', ready: '1/1', restarts: 0, image: 'rabbitmq:3.13-management', color: '#ef4444' },
    { name: 'prometheus', status: 'Running', ready: '1/1', restarts: 0, image: 'prom/prometheus', color: '#06b6d4' },
    { name: 'grafana', status: 'Running', ready: '1/1', restarts: 0, image: 'grafana/grafana', color: '#06b6d4' },
    { name: 'jaeger', status: 'Running', ready: '1/1', restarts: 0, image: 'jaegertracing/all-in-one', color: '#06b6d4' },
    { name: 'seq', status: 'Running', ready: '1/1', restarts: 0, image: 'datalust/seq', color: '#06b6d4' },
    { name: 'jenkins', status: 'Running', ready: '1/1', restarts: 0, image: 'jenkins/jenkins:lts-jdk17', color: '#ec4899' },
  ];
  const services = [
    { name: 'identity-service', type: 'ClusterIP', port: '5001', target: '5001' },
    { name: 'property-service', type: 'ClusterIP', port: '5002', target: '5002' },
    { name: 'sensor-service', type: 'ClusterIP', port: '5003', target: '5003' },
    { name: 'alert-service', type: 'ClusterIP', port: '5004', target: '5004' },
    { name: 'api-gateway', type: 'ClusterIP', port: '8080', target: '8080' },
    { name: 'postgres-service', type: 'ClusterIP', port: '5432', target: '5432' },
    { name: 'rabbitmq-service', type: 'ClusterIP', port: '5672, 15672', target: '5672, 15672' },
    { name: 'prometheus', type: 'ClusterIP', port: '9090', target: '9090' },
    { name: 'grafana', type: 'ClusterIP', port: '3000', target: '3000' },
    { name: 'jaeger', type: 'ClusterIP', port: '16686, 4317', target: '16686, 4317' },
    { name: 'seq', type: 'ClusterIP', port: '5341, 80', target: '5341, 80' },
    { name: 'jenkins', type: 'ClusterIP', port: '9080', target: '8080' },
  ];

  return (
    <div className="infra-view">
      <div className="flow-view-header">
        <h2>Infraestrutura Kubernetes</h2>
        <p>Minikube v1.38 · Docker Driver · Namespace: agrosolutions · 13 Pods</p>
      </div>

      <div className="infra-stats-row">
        <div className="infra-stat"><div className="infra-stat-val" style={{color:'var(--green)'}}>13</div><div className="infra-stat-label">Pods Running</div></div>
        <div className="infra-stat"><div className="infra-stat-val" style={{color:'var(--blue)'}}>12</div><div className="infra-stat-label">Services</div></div>
        <div className="infra-stat"><div className="infra-stat-val" style={{color:'var(--purple)'}}>1</div><div className="infra-stat-label">Ingress</div></div>
        <div className="infra-stat"><div className="infra-stat-val" style={{color:'var(--orange)'}}>3</div><div className="infra-stat-label">PVCs</div></div>
        <div className="infra-stat"><div className="infra-stat-val" style={{color:'var(--cyan)'}}>1</div><div className="infra-stat-label">ConfigMap</div></div>
        <div className="infra-stat"><div className="infra-stat-val" style={{color:'var(--red)'}}>1</div><div className="infra-stat-label">Secret</div></div>
      </div>

      <div className="infra-section">
        <h3 className="infra-section-title">
          <span className="infra-section-dot" style={{background:'var(--green)'}} />
          Pods
        </h3>
        <div className="infra-table">
          <div className="infra-table-head">
            <span>Nome</span><span>Status</span><span>Ready</span><span>Restarts</span><span>Imagem</span>
          </div>
          {pods.map(p => (
            <div className="infra-table-row" key={p.name}>
              <span className="infra-pod-name" style={{color: p.color}}>{p.name}</span>
              <span className="infra-status-badge">
                <span className="status-dot-sm" />
                {p.status}
              </span>
              <span className="mono">{p.ready}</span>
              <span className="mono">{p.restarts}</span>
              <span className="mono dim">{p.image}</span>
            </div>
          ))}
        </div>
      </div>

      <div className="infra-section">
        <h3 className="infra-section-title">
          <span className="infra-section-dot" style={{background:'var(--blue)'}} />
          Services
        </h3>
        <div className="infra-table cols-4">
          <div className="infra-table-head">
            <span>Nome</span><span>Tipo</span><span>Port</span><span>Target Port</span>
          </div>
          {services.map(s => (
            <div className="infra-table-row" key={s.name}>
              <span className="infra-pod-name" style={{color:'var(--blue)'}}>{s.name}</span>
              <span className="mono">{s.type}</span>
              <span className="mono">{s.port}</span>
              <span className="mono dim">{s.target}</span>
            </div>
          ))}
        </div>
      </div>

      <div className="infra-section">
        <h3 className="infra-section-title">
          <span className="infra-section-dot" style={{background:'var(--green)'}} />
          Ingress
        </h3>
        <div className="infra-ingress-card">
          <div className="iic-row"><span className="iic-label">Name</span><span className="iic-val">agro-ingress</span></div>
          <div className="iic-row"><span className="iic-label">Class</span><span className="iic-val">nginx</span></div>
          <div className="iic-row"><span className="iic-label">Host</span><span className="iic-val" style={{color:'var(--green)'}}>agro.local</span></div>
          <div className="iic-row"><span className="iic-label">Address</span><span className="iic-val">192.168.49.2</span></div>
          <div className="iic-row"><span className="iic-label">Ports</span><span className="iic-val">80</span></div>
        </div>
      </div>
    </div>
  );
}

export default function App() {
  const [selected, setSelected] = useState(null);
  const [tab, setTab] = useState('arch');
  const byId = (id) => COMPONENTS.find(c => c.id === id);

  return (
    <div className={`app-layout${tab !== 'arch' ? ' full-width' : ''}`}>
      {/* TOPBAR */}
      <header className="topbar">
        <div className="topbar-logo">
          <div className="logo-icon">🌾</div>
          <span className="logo-text">AgroSolutions</span>
        </div>
        <nav className="topbar-nav">
          <button className={`nav-pill ${tab === 'arch' ? 'active' : ''}`} onClick={() => { setTab('arch'); setSelected(null); }}>Arquitetura</button>
          <button className={`nav-pill ${tab === 'flow' ? 'active' : ''}`} onClick={() => { setTab('flow'); setSelected(null); }}>Fluxo de Dados</button>
          <button className={`nav-pill ${tab === 'infra' ? 'active' : ''}`} onClick={() => { setTab('infra'); setSelected(null); }}>Infraestrutura</button>
          <button className={`nav-pill ${tab === 'regras' ? 'active' : ''}`} onClick={() => { setTab('regras'); setSelected(null); }}>Regras</button>
        </nav>
        <div className="topbar-status">
          <span className="status-dot" />
          <span>13 Pods Running</span>
        </div>
      </header>

      {/* MAIN CONTENT */}
      <main className="diagram-area" onClick={(e) => { if (tab === 'arch' && (e.target === e.currentTarget || e.target.classList.contains('diagram-scroll') || e.target.classList.contains('diagram-canvas'))) setSelected(null); }}>
        <div className="diagram-scroll">
          <div className="diagram-canvas">

            {tab === 'flow' && <DataFlowView />}
            {tab === 'infra' && <InfraView />}
            {tab === 'regras' && <RegrasView />}

            {tab === 'arch' && (
              <>
                {/* CLIENTS */}
                <LayerRow layer={{label:'Clientes Externos', color:'#22c55e'}}>
                  <DiagramNode comp={byId('clients')} isSelected={selected==='clients'} onClick={setSelected} />
                </LayerRow>

                <FlowArrow label="HTTP / REST / JSON" color="#22c55e" />

                {/* K8S CLUSTER */}
                <div className="k8s-cluster">
                  <div className="k8s-badge">☸ Kubernetes Cluster — Minikube — Namespace: agrosolutions</div>

                  <LayerRow layer={{label:'Ingress Layer', color:'#22c55e'}}>
                    <DiagramNode comp={byId('ingress')} isSelected={selected==='ingress'} onClick={setSelected} />
                  </LayerRow>

                  <FlowArrow color="#22c55e" />

                  <LayerRow layer={{label:'API Gateway', color:'#3b82f6'}}>
                    <DiagramNode comp={byId('gateway')} isSelected={selected==='gateway'} onClick={setSelected} />
                  </LayerRow>

                  <FlowArrow color="#3b82f6" />

                  <LayerRow layer={{label:'Microsserviços', color:'#8b5cf6'}}>
                    <div className="nodes-grid four">
                      {['identity','property','sensor','alert'].map(id => (
                        <DiagramNode key={id} comp={byId(id)} isSelected={selected===id} onClick={setSelected} />
                      ))}
                    </div>
                  </LayerRow>

                  <FlowArrow color="#f59e0b" />

                  <LayerRow layer={{label:'Data Layer', color:'#f59e0b'}}>
                    <div className="nodes-grid four">
                      {['identityDb','propertyDb','sensorDb','alertDb'].map(id => (
                        <DiagramNode key={id} comp={byId(id)} isSelected={selected===id} onClick={setSelected} />
                      ))}
                    </div>
                    <div className="layer-note">PostgreSQL 16 · Database-per-Service · EF Core Code-First Migrations · PVC 1Gi</div>
                  </LayerRow>

                  <FlowArrow color="#ef4444" />

                  <LayerRow layer={{label:'Mensageria', color:'#ef4444'}}>
                    <DiagramNode comp={byId('rabbitmq')} isSelected={selected==='rabbitmq'} onClick={setSelected} />
                    <MsgFlow />
                  </LayerRow>

                  <FlowArrow color="#06b6d4" />

                  <LayerRow layer={{label:'Observabilidade', color:'#06b6d4'}}>
                    <div className="nodes-grid four">
                      {['prometheus','grafana','jaeger','seq'].map(id => (
                        <DiagramNode key={id} comp={byId(id)} isSelected={selected===id} onClick={setSelected} />
                      ))}
                    </div>
                  </LayerRow>

                  <FlowArrow color="#ec4899" />

                  <LayerRow layer={{label:'CI/CD', color:'#ec4899'}}>
                    <DiagramNode comp={byId('jenkins')} isSelected={selected==='jenkins'} onClick={setSelected} />
                    <div className="pipeline-visual">
                      {['Checkout','Restore','Build','Tests ×4 ∥','Docker ×5 ∥','Tag Latest','Validate'].map((s,i) => (
                        <div key={i} className="pv-item">
                          <span className="pv-stage">{s}</span>
                          {i < 6 && <span className="pv-sep" />}
                        </div>
                      ))}
                    </div>
                  </LayerRow>
                </div>

                <FlowArrow label="HTTPS (API Externa)" color="#22c55e" />

                <LayerRow layer={{label:'API Externa', color:'#22c55e'}}>
                  <DiagramNode comp={byId('weather')} isSelected={selected==='weather'} onClick={setSelected} />
                </LayerRow>
              </>
            )}

          </div>
        </div>
      </main>

      {/* SIDEBAR */}
      {tab === 'arch' && <Sidebar selected={selected} />}
    </div>
  );
}
