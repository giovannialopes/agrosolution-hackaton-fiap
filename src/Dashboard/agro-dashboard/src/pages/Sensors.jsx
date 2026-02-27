import { useState, useEffect } from 'react';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer, Area, AreaChart } from 'recharts';
import { api } from '../api';
import { IconSensor, IconDroplets, IconThermometer, IconCloudRain, IconSend, IconActivity } from '../components/Icons';

const CUSTOM_TOOLTIP_STYLE = {
  background: 'rgba(15, 23, 42, 0.92)',
  border: 'none',
  borderRadius: '12px',
  padding: '12px 16px',
  boxShadow: '0 8px 32px rgba(0,0,0,0.2)',
  fontSize: '0.8rem',
  color: '#e2e8f0',
};

function CustomTooltip({ active, payload, label }) {
  if (!active || !payload?.length) return null;
  return (
    <div style={CUSTOM_TOOLTIP_STYLE}>
      <p style={{ fontWeight: 600, marginBottom: 8, color: '#f1f5f9' }}>{label}</p>
      {payload.map((p, i) => (
        <div key={i} style={{ display: 'flex', alignItems: 'center', gap: 8, marginBottom: 4 }}>
          <div style={{ width: 8, height: 8, borderRadius: '50%', background: p.color }} />
          <span style={{ color: '#94a3b8' }}>{p.name}:</span>
          <span style={{ fontWeight: 600, color: 'white' }}>{p.value}</span>
        </div>
      ))}
    </div>
  );
}

export default function Sensors() {
  const [properties, setProperties] = useState([]);
  const [selectedPlot, setSelectedPlot] = useState(null);
  const [selectedPlotName, setSelectedPlotName] = useState('');
  const [readings, setReadings] = useState([]);
  const [allPlots, setAllPlots] = useState([]);
  const [loading, setLoading] = useState(true);
  const [sending, setSending] = useState(false);
  const [simForm, setSimForm] = useState({ soilMoisture: 55, temperature: 28, precipitation: 5 });

  useEffect(() => {
    api.getProperties().then(async (res) => {
      const props = res.data || [];
      setProperties(props);
      const plots = [];
      for (const p of props) {
        try {
          const detail = await api.getProperty(p.id);
          (detail.data?.plots || []).filter(pl => pl.isActive).forEach(pl => {
            plots.push({ ...pl, propertyName: p.name });
          });
        } catch { }
      }
      setAllPlots(plots);
      setLoading(false);
    }).catch(() => setLoading(false));
  }, []);

  const loadReadings = async (plotId, plotName) => {
    setSelectedPlot(plotId);
    setSelectedPlotName(plotName || '');
    try {
      const res = await api.getReadings(plotId, 100);
      const data = (res.data || []).map(r => ({
        ...r,
        time: new Date(r.readingTimestamp).toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' }),
      })).reverse();
      setReadings(data);
    } catch { setReadings([]); }
  };

  const handleSimulate = async () => {
    if (!selectedPlot) return;
    setSending(true);
    try {
      await api.ingestReading(
        selectedPlot,
        parseFloat(simForm.soilMoisture),
        parseFloat(simForm.temperature),
        parseFloat(simForm.precipitation)
      );
      loadReadings(selectedPlot, selectedPlotName);
    } catch { }
    setSending(false);
  };

  if (loading) {
    return (
      <div className="loading">
        <div className="loading-spinner" />
        <p>Carregando sensores...</p>
      </div>
    );
  }

  const latest = readings.length > 0 ? readings[readings.length - 1] : null;

  return (
    <>
      <div className="page-header">
        <h1>Sensores IoT</h1>
        <p>Monitoramento em tempo real e simulacao de leituras de campo</p>
      </div>

      <div className="stats-grid">
        <div className="stat-card info">
          <div className="stat-icon info">
            <IconSensor style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Talhoes Monitorados</div>
          <div className="stat-value">{allPlots.length}</div>
          <div className="stat-sub">com sensores ativos</div>
        </div>

        <div className="stat-card" style={{ borderColor: 'var(--border)' }}>
          <div className="stat-icon" style={{ background: '#eff6ff', color: '#3b82f6' }}>
            <IconDroplets style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Umidade do Solo</div>
          <div className="stat-value" style={{ color: '#3b82f6' }}>
            {latest ? `${latest.soilMoisture}%` : '--'}
          </div>
          <div className="stat-sub">ultima leitura</div>
        </div>

        <div className="stat-card warning">
          <div className="stat-icon warning">
            <IconThermometer style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Temperatura</div>
          <div className="stat-value" style={{ color: '#f59e0b' }}>
            {latest ? `${latest.temperature}°C` : '--'}
          </div>
          <div className="stat-sub">ultima leitura</div>
        </div>

        <div className="stat-card success">
          <div className="stat-icon success">
            <IconCloudRain style={{ width: 22, height: 22 }} />
          </div>
          <div className="stat-label">Precipitacao</div>
          <div className="stat-value" style={{ color: '#22c55e' }}>
            {latest ? `${latest.precipitation}mm` : '--'}
          </div>
          <div className="stat-sub">ultima leitura</div>
        </div>
      </div>

      <div className="card" style={{ marginBottom: 24 }}>
        <div className="card-header">
          <div className="card-title">
            <div className="card-title-icon" />
            Selecionar Talhao para Monitoramento
          </div>
        </div>

        {allPlots.length === 0 ? (
          <div className="empty-state">
            <div className="empty-state-icon">
              <IconSensor style={{ width: 32, height: 32, color: '#94a3b8' }} />
            </div>
            <h3>Nenhum talhao disponivel</h3>
            <p>Cadastre propriedades e talhoes primeiro</p>
          </div>
        ) : (
          <div style={{ display: 'flex', flexWrap: 'wrap', gap: 10 }}>
            {allPlots.map(p => (
              <button
                key={p.id}
                className={`plot-chip ${selectedPlot === p.id ? 'active' : ''}`}
                onClick={() => loadReadings(p.id, p.name)}
              >
                <IconActivity style={{ width: 14, height: 14 }} />
                <span><strong>{p.name}</strong> - {p.propertyName}</span>
                <span style={{ opacity: 0.7, fontSize: '0.75rem' }}>({p.cropType})</span>
              </button>
            ))}
          </div>
        )}
      </div>

      <div className="card" style={{ marginBottom: 24 }}>
        <div className="card-header">
          <div className="card-title">
            <div className="card-title-icon" style={{ background: 'var(--accent)' }} />
            Simular Leitura de Sensor
          </div>
          {selectedPlotName && (
            <span className="badge badge-info">{selectedPlotName}</span>
          )}
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 16, marginBottom: 16 }}>
          <div className="form-group" style={{ marginBottom: 0 }}>
            <label style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
              <IconDroplets style={{ width: 14, height: 14, color: '#3b82f6' }} />
              Umidade Solo (%)
            </label>
            <input
              className="form-input"
              type="number"
              step="0.1"
              min="0"
              max="100"
              value={simForm.soilMoisture}
              onChange={e => setSimForm({ ...simForm, soilMoisture: e.target.value })}
            />
          </div>
          <div className="form-group" style={{ marginBottom: 0 }}>
            <label style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
              <IconThermometer style={{ width: 14, height: 14, color: '#f59e0b' }} />
              Temperatura (°C)
            </label>
            <input
              className="form-input"
              type="number"
              step="0.1"
              min="-50"
              max="60"
              value={simForm.temperature}
              onChange={e => setSimForm({ ...simForm, temperature: e.target.value })}
            />
          </div>
          <div className="form-group" style={{ marginBottom: 0 }}>
            <label style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
              <IconCloudRain style={{ width: 14, height: 14, color: '#22c55e' }} />
              Precipitacao (mm)
            </label>
            <input
              className="form-input"
              type="number"
              step="0.1"
              min="0"
              value={simForm.precipitation}
              onChange={e => setSimForm({ ...simForm, precipitation: e.target.value })}
            />
          </div>
        </div>

        <button
          className="btn btn-primary"
          onClick={handleSimulate}
          disabled={!selectedPlot || sending}
          style={{ width: '100%' }}
        >
          {sending && <span className="loading-spinner" style={{ width: 16, height: 16, borderWidth: 2 }} />}
          <IconSend style={{ width: 16, height: 16 }} />
          {!selectedPlot ? 'Selecione um talhao acima' : sending ? 'Enviando...' : 'Enviar Leitura do Sensor'}
        </button>
      </div>

      {readings.length > 0 && (
        <div className="card chart-card">
          <div className="card-header">
            <div className="card-title">
              <div className="card-title-icon" style={{ background: 'var(--info)' }} />
              Historico de Leituras
              {selectedPlotName && (
                <span style={{ fontWeight: 400, color: 'var(--text-muted)', fontSize: '0.85rem' }}> - {selectedPlotName}</span>
              )}
            </div>
            <span className="badge badge-info">{readings.length} leituras</span>
          </div>
          <ResponsiveContainer width="100%" height={380}>
            <AreaChart data={readings}>
              <defs>
                <linearGradient id="gradientMoisture" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="5%" stopColor="#3b82f6" stopOpacity={0.15}/>
                  <stop offset="95%" stopColor="#3b82f6" stopOpacity={0}/>
                </linearGradient>
                <linearGradient id="gradientTemp" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="5%" stopColor="#f59e0b" stopOpacity={0.15}/>
                  <stop offset="95%" stopColor="#f59e0b" stopOpacity={0}/>
                </linearGradient>
                <linearGradient id="gradientRain" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="5%" stopColor="#22c55e" stopOpacity={0.15}/>
                  <stop offset="95%" stopColor="#22c55e" stopOpacity={0}/>
                </linearGradient>
              </defs>
              <CartesianGrid strokeDasharray="3 3" stroke="#f1f5f9" />
              <XAxis dataKey="time" fontSize={11} tick={{ fill: '#94a3b8' }} axisLine={{ stroke: '#e2e8f0' }} tickLine={false} />
              <YAxis fontSize={11} tick={{ fill: '#94a3b8' }} axisLine={false} tickLine={false} />
              <Tooltip content={<CustomTooltip />} />
              <Legend
                iconType="circle"
                wrapperStyle={{ fontSize: '0.8rem', paddingTop: 16 }}
              />
              <Area type="monotone" dataKey="soilMoisture" stroke="#3b82f6" fill="url(#gradientMoisture)" name="Umidade (%)" strokeWidth={2.5} dot={false} activeDot={{ r: 5, fill: '#3b82f6' }} />
              <Area type="monotone" dataKey="temperature" stroke="#f59e0b" fill="url(#gradientTemp)" name="Temperatura (°C)" strokeWidth={2.5} dot={false} activeDot={{ r: 5, fill: '#f59e0b' }} />
              <Area type="monotone" dataKey="precipitation" stroke="#22c55e" fill="url(#gradientRain)" name="Precipitacao (mm)" strokeWidth={2.5} dot={false} activeDot={{ r: 5, fill: '#22c55e' }} />
            </AreaChart>
          </ResponsiveContainer>
        </div>
      )}
    </>
  );
}
