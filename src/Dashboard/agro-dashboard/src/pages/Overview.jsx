import { useState, useEffect } from 'react';
import { api, weatherApi } from '../api';
import { IconProperty, IconMap, IconActivity, IconAlert, IconEye, IconSun, IconCloud, IconCloudRain, IconThermometer } from '../components/Icons';

export default function Overview({ onNavigate }) {
  const [properties, setProperties] = useState([]);
  const [alerts, setAlerts] = useState([]);
  const [weather, setWeather] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const coords = weatherApi.getDefaultCoords();
    Promise.all([
      api.getProperties().catch(() => ({ data: [] })),
      api.getActiveAlerts().catch(() => ({ data: [] })),
      weatherApi.getForecast(coords.latitude, coords.longitude).catch(() => null),
    ]).then(([propRes, alertRes, weatherRes]) => {
      setProperties(propRes.data || []);
      setAlerts(alertRes.data || []);
      setWeather(weatherRes);
      setLoading(false);
    });
  }, []);

  if (loading) {
    return (
      <div className="loading">
        <div className="loading-spinner" />
        <p>Carregando dados...</p>
      </div>
    );
  }

  const totalPlots = properties.reduce((sum, p) => sum + (p.plotCount || 0), 0);
  const totalArea = properties.reduce((sum, p) => sum + (p.totalAreaHectares || 0), 0);
  const userName = localStorage.getItem('userName') || 'Produtor';

  return (
    <>
      <div className="page-header">
        <h1>Bom dia, {userName.split(' ')[0]}!</h1>
        <p>Aqui esta o resumo da sua plataforma AgroSolutions</p>
      </div>

      <div className="stats-grid">
        <div className="stat-card success">
          <div className="stat-icon success">
            <IconProperty style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Propriedades</div>
          <div className="stat-value">{properties.length}</div>
          <div className="stat-sub">cadastradas na plataforma</div>
        </div>

        <div className="stat-card info">
          <div className="stat-icon info">
            <IconMap style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Talhoes</div>
          <div className="stat-value">{totalPlots}</div>
          <div className="stat-sub">ativos e monitorados</div>
        </div>

        <div className="stat-card warning">
          <div className="stat-icon warning">
            <IconActivity style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Area Total</div>
          <div className="stat-value">{totalArea.toFixed(0)}<span style={{ fontSize: '0.9rem', fontWeight: 500, marginLeft: 4 }}>ha</span></div>
          <div className="stat-sub">hectares sob gestao</div>
        </div>

        <div className="stat-card danger">
          <div className="stat-icon danger">
            <IconAlert style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Alertas Ativos</div>
          <div className="stat-value">{alerts.length}</div>
          <div className="stat-sub">requerem sua atencao</div>
        </div>
      </div>

      {/* Weather Mini Card */}
      {weather && (
        <div className="weather-overview-card" onClick={() => onNavigate?.('weather')} style={{ cursor: 'pointer' }}>
          <div className="weather-overview-left">
            <div className="weather-overview-icon">
              <OverviewWeatherIcon code={weather.current.weather_code} />
            </div>
            <div>
              <div style={{ fontSize: '1.8rem', fontWeight: 800, letterSpacing: '-0.03em', color: 'var(--text)' }}>
                {Math.round(weather.current.temperature_2m)}°C
              </div>
              <div style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>
                {getWeatherLabel(weather.current.weather_code)}
              </div>
            </div>
          </div>
          <div className="weather-overview-forecast">
            {weather.daily.time.slice(1, 5).map((date, i) => (
              <div key={date} className="weather-overview-day">
                <span style={{ fontSize: '0.7rem', color: 'var(--text-muted)', textTransform: 'capitalize' }}>
                  {new Date(date + 'T12:00:00').toLocaleDateString('pt-BR', { weekday: 'short' }).replace('.', '')}
                </span>
                <OverviewWeatherIcon code={weather.daily.weather_code[i + 1]} size={18} />
                <span style={{ fontSize: '0.75rem', fontWeight: 600, color: 'var(--text)' }}>
                  {Math.round(weather.daily.temperature_2m_max[i + 1])}°
                </span>
                <span style={{ fontSize: '0.7rem', color: 'var(--text-muted)' }}>
                  {Math.round(weather.daily.temperature_2m_min[i + 1])}°
                </span>
              </div>
            ))}
          </div>
          <div style={{ fontSize: '0.72rem', color: 'var(--text-muted)', alignSelf: 'center' }}>
            Ver previsao completa →
          </div>
        </div>
      )}

      <div className="grid-2">
        <div className="card">
          <div className="card-header">
            <div className="card-title">
              <div className="card-title-icon" />
              Propriedades Recentes
            </div>
            <button className="btn btn-ghost btn-sm" onClick={() => onNavigate?.('properties')}>
              Ver todas
            </button>
          </div>

          {properties.length === 0 ? (
            <div className="empty-state">
              <div className="empty-state-icon">
                <IconProperty style={{ width: 32, height: 32, color: '#94a3b8' }} />
              </div>
              <h3>Nenhuma propriedade</h3>
              <p>Cadastre sua primeira propriedade rural para comecar</p>
            </div>
          ) : (
            <div className="table-container">
              <table>
                <thead>
                  <tr>
                    <th>Nome</th>
                    <th>Localizacao</th>
                    <th>Area (ha)</th>
                    <th>Talhoes</th>
                  </tr>
                </thead>
                <tbody>
                  {properties.slice(0, 5).map(p => (
                    <tr key={p.id}>
                      <td><strong>{p.name}</strong></td>
                      <td>{p.location}</td>
                      <td>{p.totalAreaHectares}</td>
                      <td>
                        <span className="badge badge-info">{p.plotCount || 0}</span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>

        <div className="card">
          <div className="card-header">
            <div className="card-title">
              <div className="card-title-icon" style={{ background: '#ef4444' }} />
              Alertas Ativos
            </div>
            <button className="btn btn-ghost btn-sm" onClick={() => onNavigate?.('alerts')}>
              Ver todos
            </button>
          </div>

          {alerts.length === 0 ? (
            <div className="empty-state">
              <div className="empty-state-icon" style={{ background: '#f0fdf4' }}>
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="#22c55e" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" style={{ width: 32, height: 32 }}>
                  <path d="M22 11.08V12a10 10 0 11-5.93-9.14"/>
                  <polyline points="22 4 12 14.01 9 11.01"/>
                </svg>
              </div>
              <h3>Tudo em ordem!</h3>
              <p>Nenhum alerta ativo no momento</p>
            </div>
          ) : (
            <div>
              {alerts.slice(0, 5).map(a => {
                const aType = a.alertType || a.type;
                return (
                  <div className="alert-card-item" key={a.id}>
                    <div className={`alert-type-icon ${getAlertClass(aType)}`}>
                      {getAlertIcon(aType)}
                    </div>
                    <div className="alert-card-info">
                      <h4>{ALERT_TYPE_MAP[aType] || aType}</h4>
                      <p>{a.description || a.message}</p>
                    </div>
                    <span className={`badge ${(a.severity === 'Critical' || a.severity === 'High') ? 'badge-danger' : 'badge-warning'}`}>
                      {(a.severity === 'Critical' || a.severity === 'High') ? 'Critico' : 'Aviso'}
                    </span>
                  </div>
                );
              })}
            </div>
          )}
        </div>
      </div>
    </>
  );
}

const WMO_LABELS = {
  0: 'Ceu Limpo', 1: 'Predomin. Limpo', 2: 'Parc. Nublado', 3: 'Nublado',
  45: 'Nevoeiro', 48: 'Nevoeiro', 51: 'Garoa', 53: 'Garoa', 55: 'Garoa',
  61: 'Chuva Leve', 63: 'Chuva', 65: 'Chuva Forte', 80: 'Pancadas', 81: 'Pancadas',
  82: 'Pancadas Fortes', 95: 'Tempestade', 96: 'Tempestade', 99: 'Tempestade',
};

function getWeatherLabel(code) {
  return WMO_LABELS[code] || 'N/A';
}

function OverviewWeatherIcon({ code, size = 26 }) {
  const style = { width: size, height: size };
  if ([0, 1].includes(code)) return <IconSun style={{ ...style, color: '#fbbf24' }} />;
  if ([61, 63, 65, 80, 81, 82, 95, 96, 99, 51, 53, 55].includes(code)) return <IconCloudRain style={{ ...style, color: '#60a5fa' }} />;
  return <IconCloud style={{ ...style, color: '#94a3b8' }} />;
}

const ALERT_TYPE_MAP = {
  Drought: 'Alerta de Seca',
  ExtremeHeat: 'Calor Extremo',
  FloodRisk: 'Risco de Inundacao',
};

function getAlertClass(type) {
  if (type === 'Drought') return 'drought';
  if (type === 'ExtremeHeat') return 'heat';
  if (type === 'FloodRisk') return 'flood';
  return '';
}

function getAlertIcon(type) {
  const style = { width: 22, height: 22 };
  if (type === 'ExtremeHeat') {
    return (
      <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="#ef4444" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" style={style}>
        <circle cx="12" cy="12" r="5"/><line x1="12" y1="1" x2="12" y2="3"/><line x1="12" y1="21" x2="12" y2="23"/><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/><line x1="1" y1="12" x2="3" y2="12"/><line x1="21" y1="12" x2="23" y2="12"/><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/>
      </svg>
    );
  }
  if (type === 'FloodRisk') {
    return (
      <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="#3b82f6" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" style={style}>
        <line x1="16" y1="13" x2="16" y2="21"/><line x1="8" y1="13" x2="8" y2="21"/><line x1="12" y1="15" x2="12" y2="23"/><path d="M20 16.58A5 5 0 0018 7h-1.26A8 8 0 104 15.25"/>
      </svg>
    );
  }
  return (
    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="#f59e0b" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" style={style}>
      <path d="M7 16.3c2.2 0 4-1.83 4-4.05 0-1.16-.57-2.26-1.71-3.19S7.29 6.75 7 5.3c-.29 1.45-1.14 2.84-2.29 3.76S3 11.1 3 12.25c0 2.22 1.8 4.05 4 4.05z"/>
      <path d="M17 16.3c2.2 0 4-1.83 4-4.05 0-1.16-.57-2.26-1.71-3.19S17.29 6.75 17 5.3c-.29 1.45-1.14 2.84-2.29 3.76S13 11.1 13 12.25c0 2.22 1.8 4.05 4 4.05z"/>
    </svg>
  );
}
