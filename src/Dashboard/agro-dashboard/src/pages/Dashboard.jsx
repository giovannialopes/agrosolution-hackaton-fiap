import { useState } from 'react';
import Overview from './Overview';
import Properties from './Properties';
import Sensors from './Sensors';
import Alerts from './Alerts';
import Weather from './Weather';
import {
  IconDashboard,
  IconProperty,
  IconSensor,
  IconAlert,
  IconLogout,
  IconLeaf,
  IconCloud,
} from '../components/Icons';

const PAGES = [
  { id: 'overview', label: 'Visao Geral', icon: IconDashboard },
  { id: 'properties', label: 'Propriedades', icon: IconProperty },
  { id: 'sensors', label: 'Sensores IoT', icon: IconSensor },
  { id: 'alerts', label: 'Alertas', icon: IconAlert },
  { id: 'weather', label: 'Clima', icon: IconCloud },
];

export default function Dashboard({ onLogout }) {
  const [page, setPage] = useState('overview');
  const userName = localStorage.getItem('userName') || 'Produtor';
  const userInitials = userName.split(' ').map(n => n[0]).join('').substring(0, 2).toUpperCase();

  const renderPage = () => {
    switch (page) {
      case 'overview': return <Overview onNavigate={setPage} />;
      case 'properties': return <Properties />;
      case 'sensors': return <Sensors />;
      case 'alerts': return <Alerts />;
      case 'weather': return <Weather />;
      default: return <Overview onNavigate={setPage} />;
    }
  };

  return (
    <div className="app-layout">
      <aside className="sidebar">
        <div className="sidebar-header">
          <div className="sidebar-brand">
            <div className="sidebar-brand-icon">
              <IconLeaf style={{ width: 22, height: 22, color: 'white' }} />
            </div>
            <div className="sidebar-brand-text">
              <h2>AgroSolutions</h2>
              <span>Agricultura 4.0</span>
            </div>
          </div>
        </div>

        <nav className="sidebar-nav">
          <div className="sidebar-label">Menu Principal</div>
          {PAGES.map(p => {
            const Icon = p.icon;
            return (
              <button
                key={p.id}
                className={`nav-item ${page === p.id ? 'active' : ''}`}
                onClick={() => setPage(p.id)}
              >
                <Icon />
                <span>{p.label}</span>
              </button>
            );
          })}
        </nav>

        <div className="sidebar-footer">
          <div className="sidebar-user">
            <div className="sidebar-avatar">{userInitials}</div>
            <div className="sidebar-user-info">
              <p>{userName}</p>
              <span>Produtor</span>
            </div>
            <button className="sidebar-logout" onClick={onLogout} title="Sair">
              <IconLogout />
            </button>
          </div>
        </div>
      </aside>

      <main className="main-content">
        {renderPage()}
      </main>
    </div>
  );
}
