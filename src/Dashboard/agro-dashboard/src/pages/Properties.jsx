import { useState, useEffect } from 'react';
import { api } from '../api';
import { IconPlus, IconProperty, IconEye, IconMap } from '../components/Icons';

export default function Properties() {
  const [properties, setProperties] = useState([]);
  const [selected, setSelected] = useState(null);
  const [detail, setDetail] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [showPlotForm, setShowPlotForm] = useState(false);
  const [loading, setLoading] = useState(true);
  const [form, setForm] = useState({ name: '', location: '', totalAreaHectares: '' });
  const [plotForm, setPlotForm] = useState({ name: '', cropType: '', areaHectares: '' });

  const load = async () => {
    try {
      const res = await api.getProperties();
      setProperties(res.data || []);
    } catch { }
    setLoading(false);
  };

  useEffect(() => { load(); }, []);

  const loadDetail = async (id) => {
    try {
      const res = await api.getProperty(id);
      setDetail(res.data);
      setSelected(id);
    } catch { }
  };

  const handleCreate = async (e) => {
    e.preventDefault();
    try {
      await api.createProperty(form.name, form.location, parseFloat(form.totalAreaHectares));
      setShowForm(false);
      setForm({ name: '', location: '', totalAreaHectares: '' });
      load();
    } catch { }
  };

  const handleAddPlot = async (e) => {
    e.preventDefault();
    try {
      await api.addPlot(selected, plotForm.name, plotForm.cropType, parseFloat(plotForm.areaHectares));
      setShowPlotForm(false);
      setPlotForm({ name: '', cropType: '', areaHectares: '' });
      loadDetail(selected);
      load();
    } catch { }
  };

  if (loading) {
    return (
      <div className="loading">
        <div className="loading-spinner" />
        <p>Carregando propriedades...</p>
      </div>
    );
  }

  return (
    <>
      <div className="page-header" style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
        <div>
          <h1>Propriedades Rurais</h1>
          <p>Gerencie suas propriedades e talhoes de producao</p>
        </div>
        <button className="btn btn-primary" onClick={() => setShowForm(!showForm)}>
          <IconPlus style={{ width: 18, height: 18 }} />
          Nova Propriedade
        </button>
      </div>

      {showForm && (
        <div className="card" style={{ marginBottom: 24 }}>
          <div className="card-header">
            <div className="card-title">
              <div className="card-title-icon" />
              Cadastrar Nova Propriedade
            </div>
          </div>
          <form onSubmit={handleCreate} className="inline-form" style={{ gridTemplateColumns: '1fr 1fr 1fr auto' }}>
            <div className="form-group">
              <label>Nome da Propriedade</label>
              <input
                className="form-input"
                placeholder="Ex: Fazenda Boa Vista"
                value={form.name}
                onChange={e => setForm({ ...form, name: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>Localizacao</label>
              <input
                className="form-input"
                placeholder="Ex: Ribeirao Preto, SP"
                value={form.location}
                onChange={e => setForm({ ...form, location: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>Area Total (ha)</label>
              <input
                className="form-input"
                type="number"
                step="0.01"
                placeholder="0.00"
                value={form.totalAreaHectares}
                onChange={e => setForm({ ...form, totalAreaHectares: e.target.value })}
                required
              />
            </div>
            <button className="btn btn-primary" type="submit">Cadastrar</button>
          </form>
        </div>
      )}

      <div className="grid-2">
        <div className="card">
          <div className="card-header">
            <div className="card-title">
              <div className="card-title-icon" />
              Minhas Propriedades
            </div>
            <span style={{ fontSize: '0.78rem', color: 'var(--text-muted)' }}>
              {properties.length} {properties.length === 1 ? 'propriedade' : 'propriedades'}
            </span>
          </div>

          {properties.length === 0 ? (
            <div className="empty-state">
              <div className="empty-state-icon">
                <IconProperty style={{ width: 32, height: 32, color: '#94a3b8' }} />
              </div>
              <h3>Nenhuma propriedade</h3>
              <p>Clique em "Nova Propriedade" para comecar</p>
            </div>
          ) : (
            <div className="table-container">
              <table>
                <thead>
                  <tr>
                    <th>Propriedade</th>
                    <th>Area</th>
                    <th>Talhoes</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {properties.map(p => (
                    <tr
                      key={p.id}
                      style={{ cursor: 'pointer', background: selected === p.id ? 'var(--primary-bg)' : '' }}
                      onClick={() => loadDetail(p.id)}
                    >
                      <td>
                        <strong>{p.name}</strong>
                        <br />
                        <span style={{ fontSize: '0.78rem', color: 'var(--text-muted)' }}>
                          {p.location}
                        </span>
                      </td>
                      <td>
                        <strong>{p.totalAreaHectares}</strong>
                        <span style={{ fontSize: '0.78rem', color: 'var(--text-muted)', marginLeft: 4 }}>ha</span>
                      </td>
                      <td>
                        <span className="badge badge-info">{p.plotCount || 0}</span>
                      </td>
                      <td>
                        <button
                          className="btn btn-sm btn-outline"
                          onClick={(e) => { e.stopPropagation(); loadDetail(p.id); }}
                        >
                          <IconEye style={{ width: 14, height: 14 }} />
                          Detalhes
                        </button>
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
              <div className="card-title-icon" style={{ background: 'var(--info)' }} />
              Talhoes {detail ? <span style={{ fontWeight: 400, color: 'var(--text-muted)', fontSize: '0.85rem' }}> - {detail.name}</span> : ''}
            </div>
            {detail && (
              <button className="btn btn-sm btn-primary" onClick={() => setShowPlotForm(!showPlotForm)}>
                <IconPlus style={{ width: 14, height: 14 }} />
                Novo Talhao
              </button>
            )}
          </div>

          {showPlotForm && (
            <form onSubmit={handleAddPlot} className="inline-form" style={{ gridTemplateColumns: '1fr 1fr 1fr auto' }}>
              <div className="form-group">
                <label>Nome do Talhao</label>
                <input
                  className="form-input"
                  placeholder="Ex: Talhao Norte"
                  value={plotForm.name}
                  onChange={e => setPlotForm({ ...plotForm, name: e.target.value })}
                  required
                />
              </div>
              <div className="form-group">
                <label>Cultura</label>
                <input
                  className="form-input"
                  placeholder="Ex: Soja"
                  value={plotForm.cropType}
                  onChange={e => setPlotForm({ ...plotForm, cropType: e.target.value })}
                  required
                />
              </div>
              <div className="form-group">
                <label>Area (ha)</label>
                <input
                  className="form-input"
                  type="number"
                  step="0.01"
                  placeholder="0.00"
                  value={plotForm.areaHectares}
                  onChange={e => setPlotForm({ ...plotForm, areaHectares: e.target.value })}
                  required
                />
              </div>
              <button className="btn btn-primary" type="submit">Adicionar</button>
            </form>
          )}

          {!detail ? (
            <div className="empty-state">
              <div className="empty-state-icon">
                <IconMap style={{ width: 32, height: 32, color: '#94a3b8' }} />
              </div>
              <h3>Selecione uma propriedade</h3>
              <p>Clique em uma propriedade ao lado para ver seus talhoes</p>
            </div>
          ) : detail.plots?.filter(p => p.isActive).length === 0 ? (
            <div className="empty-state">
              <div className="empty-state-icon">
                <IconMap style={{ width: 32, height: 32, color: '#94a3b8' }} />
              </div>
              <h3>Nenhum talhao</h3>
              <p>Adicione talhoes a esta propriedade</p>
            </div>
          ) : (
            <div className="table-container">
              <table>
                <thead>
                  <tr>
                    <th>Talhao</th>
                    <th>Cultura</th>
                    <th>Area</th>
                    <th>Status</th>
                  </tr>
                </thead>
                <tbody>
                  {detail.plots?.filter(p => p.isActive).map(p => (
                    <tr key={p.id}>
                      <td><strong>{p.name}</strong></td>
                      <td>{p.cropType}</td>
                      <td>
                        <strong>{p.areaHectares}</strong>
                        <span style={{ fontSize: '0.78rem', color: 'var(--text-muted)', marginLeft: 4 }}>ha</span>
                      </td>
                      <td><span className="badge badge-normal">Ativo</span></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>
    </>
  );
}
