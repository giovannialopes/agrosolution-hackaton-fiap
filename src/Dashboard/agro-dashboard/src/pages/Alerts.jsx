import { useState, useEffect } from 'react';
import { api } from '../api';
import { IconAlert, IconCheck, IconWarning, IconSun, IconCloudRain } from '../components/Icons';

const ALERT_TYPE_MAP = {
  Drought: 'Alerta de Seca',
  ExtremeHeat: 'Calor Extremo',
  FloodRisk: 'Risco de Inundacao',
};

const ALERT_TYPE_ICON = {
  Drought: { icon: 'drought', color: '#f59e0b', bg: '#fffbeb' },
  ExtremeHeat: { icon: 'heat', color: '#ef4444', bg: '#fef2f2' },
  FloodRisk: { icon: 'flood', color: '#3b82f6', bg: '#eff6ff' },
};

function AlertTypeIcon({ type }) {
  const style = { width: 20, height: 20 };
  const config = ALERT_TYPE_ICON[type] || { color: '#f59e0b', bg: '#fffbeb' };

  return (
    <div style={{
      width: 42, height: 42, borderRadius: 12,
      background: config.bg,
      display: 'flex', alignItems: 'center', justifyContent: 'center',
      flexShrink: 0,
    }}>
      {type === 'ExtremeHeat' && <IconSun style={{ ...style, color: config.color }} />}
      {type === 'FloodRisk' && <IconCloudRain style={{ ...style, color: config.color }} />}
      {type !== 'ExtremeHeat' && type !== 'FloodRisk' && <IconWarning style={{ ...style, color: config.color }} />}
    </div>
  );
}

export default function Alerts() {
  const [alerts, setAlerts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [resolving, setResolving] = useState(null);

  const load = async () => {
    try {
      const res = await api.getActiveAlerts();
      setAlerts(res.data || []);
    } catch { }
    setLoading(false);
  };

  useEffect(() => { load(); }, []);

  const handleResolve = async (id) => {
    setResolving(id);
    try {
      await api.resolveAlert(id);
      load();
    } catch { }
    setResolving(null);
  };

  if (loading) {
    return (
      <div className="loading">
        <div className="loading-spinner" />
        <p>Carregando alertas...</p>
      </div>
    );
  }

  const criticalCount = alerts.filter(a => a.severity === 'Critical' || a.severity === 'High').length;
  const warningCount = alerts.filter(a => a.severity !== 'Critical' && a.severity !== 'High').length;

  return (
    <>
      <div className="page-header">
        <h1>Central de Alertas</h1>
        <p>Monitore, analise e resolva alertas de suas propriedades</p>
      </div>

      <div className="stats-grid">
        <div className="stat-card danger">
          <div className="stat-icon danger">
            <IconAlert style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Alertas Criticos</div>
          <div className="stat-value" style={{ color: 'var(--danger)' }}>{criticalCount}</div>
          <div className="stat-sub">acao imediata necessaria</div>
        </div>

        <div className="stat-card warning">
          <div className="stat-icon warning">
            <IconWarning style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Avisos</div>
          <div className="stat-value" style={{ color: 'var(--warning)' }}>{warningCount}</div>
          <div className="stat-sub">requerem atencao</div>
        </div>

        <div className="stat-card info">
          <div className="stat-icon info">
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" style={{ width: 22, height: 22 }}>
              <polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/>
            </svg>
          </div>
          <div className="stat-label">Total Ativos</div>
          <div className="stat-value">{alerts.length}</div>
          <div className="stat-sub">alertas em monitoramento</div>
        </div>
      </div>

      <div className="card">
        <div className="card-header">
          <div className="card-title">
            <div className="card-title-icon" style={{ background: alerts.length > 0 ? 'var(--danger)' : 'var(--success)' }} />
            {alerts.length > 0 ? 'Alertas Ativos' : 'Status do Sistema'}
          </div>
          {alerts.length > 0 && (
            <span className="badge badge-danger">{alerts.length} ativo{alerts.length !== 1 ? 's' : ''}</span>
          )}
        </div>

        {alerts.length === 0 ? (
          <div className="empty-state">
            <div className="empty-state-icon" style={{ background: 'var(--success-light)' }}>
              <IconCheck style={{ width: 36, height: 36, color: 'var(--success)' }} />
            </div>
            <h3>Tudo em ordem!</h3>
            <p>Nenhum alerta ativo no momento. Seus talhoes estao saudaveis.</p>
          </div>
        ) : (
          <div className="table-container">
            <table>
              <thead>
                <tr>
                  <th>Tipo</th>
                  <th>Descricao</th>
                  <th>Severidade</th>
                  <th>Talhao</th>
                  <th>Data</th>
                  <th>Acao</th>
                </tr>
              </thead>
              <tbody>
                {alerts.map(a => (
                  <tr key={a.id}>
                    <td>
                      <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
                        <AlertTypeIcon type={a.alertType || a.type} />
                        <strong>{ALERT_TYPE_MAP[a.alertType || a.type] || a.alertType || a.type}</strong>
                      </div>
                    </td>
                    <td style={{ maxWidth: 300, fontSize: '0.84rem', color: 'var(--text-secondary)' }}>
                      {a.description || a.message}
                    </td>
                    <td>
                      <span className={`badge ${(a.severity === 'Critical' || a.severity === 'High') ? 'badge-danger' : 'badge-warning'}`}>
                        {(a.severity === 'Critical' || a.severity === 'High') ? 'Critico' : 'Aviso'}
                      </span>
                    </td>
                    <td>
                      <code style={{
                        fontSize: '0.75rem',
                        background: 'var(--border-light)',
                        padding: '3px 8px',
                        borderRadius: 6,
                        color: 'var(--text-secondary)',
                      }}>
                        {a.plotId?.substring(0, 8)}...
                      </code>
                    </td>
                    <td style={{ fontSize: '0.82rem', color: 'var(--text-muted)', whiteSpace: 'nowrap' }}>
                      {a.createdAt ? new Date(a.createdAt).toLocaleString('pt-BR') : '--'}
                    </td>
                    <td>
                      <button
                        className="btn btn-sm btn-primary"
                        onClick={() => handleResolve(a.id)}
                        disabled={resolving === a.id}
                      >
                        {resolving === a.id ? (
                          <span className="loading-spinner" style={{ width: 14, height: 14, borderWidth: 2 }} />
                        ) : (
                          <IconCheck style={{ width: 14, height: 14 }} />
                        )}
                        Resolver
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </>
  );
}
