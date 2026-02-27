import { useState } from 'react';
import { api } from '../api';
import { IconLeaf, IconSensor, IconBarChart, IconShield, IconWifi } from '../components/Icons';

export default function Login({ onLogin }) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [fullName, setFullName] = useState('');
  const [isRegister, setIsRegister] = useState(false);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);

    try {
      let res;
      if (isRegister) {
        res = await api.register(fullName, email, password);
      } else {
        res = await api.login(email, password);
      }

      if (res.success && res.data) {
        localStorage.setItem('userId', res.data.user.id);
        localStorage.setItem('userName', res.data.user.fullName || res.data.user.email);
        onLogin(res.data.token);
      } else {
        setError(res.message || 'Erro ao autenticar');
      }
    } catch (err) {
      setError(err.message || 'Erro de conexao com o servidor');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-page">
      <div className="login-hero">
        <div className="login-hero-content">
          <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginBottom: 48 }}>
            <div style={{
              width: 48, height: 48,
              background: 'linear-gradient(135deg, #22c55e, #16a34a)',
              borderRadius: 14,
              display: 'flex', alignItems: 'center', justifyContent: 'center',
              boxShadow: '0 4px 14px rgba(34,197,94,0.35)'
            }}>
              <IconLeaf style={{ width: 26, height: 26, color: 'white' }} />
            </div>
            <div>
              <div style={{ fontSize: '1.15rem', fontWeight: 800, color: 'white', letterSpacing: '-0.02em' }}>AgroSolutions</div>
              <div style={{ fontSize: '0.65rem', color: 'rgba(255,255,255,0.4)', textTransform: 'uppercase', letterSpacing: '0.12em', fontWeight: 600 }}>Agricultura 4.0</div>
            </div>
          </div>

          <h1>
            Cultive o futuro<br />
            com <span>tecnologia</span>
          </h1>
          <p>
            Plataforma inteligente de agricultura de precisao com IoT,
            monitoramento em tempo real e alertas automatizados para
            maximizar sua producao.
          </p>

          <div className="login-features">
            <div className="login-feature">
              <div className="login-feature-icon"><IconSensor style={{ width: 20, height: 20 }} /></div>
              <span>Sensores IoT em tempo real</span>
            </div>
            <div className="login-feature">
              <div className="login-feature-icon"><IconBarChart style={{ width: 20, height: 20 }} /></div>
              <span>Analytics e dashboard inteligente</span>
            </div>
            <div className="login-feature">
              <div className="login-feature-icon"><IconShield style={{ width: 20, height: 20 }} /></div>
              <span>Alertas automaticos de risco</span>
            </div>
            <div className="login-feature">
              <div className="login-feature-icon"><IconWifi style={{ width: 20, height: 20 }} /></div>
              <span>Arquitetura de microsservicos escalavel</span>
            </div>
          </div>
        </div>
      </div>

      <div className="login-form-side">
        <div className="login-card">
          <div className="login-card-header">
            <h2>{isRegister ? 'Criar conta' : 'Bem-vindo de volta'}</h2>
            <p>{isRegister ? 'Preencha os dados para se cadastrar' : 'Entre com suas credenciais para acessar'}</p>
          </div>

          {error && (
            <div className="login-error">
              <IconWarningSmall />
              {error}
            </div>
          )}

          <form onSubmit={handleSubmit}>
            {isRegister && (
              <div className="form-group">
                <label>Nome Completo</label>
                <input
                  className="form-input"
                  type="text"
                  placeholder="Seu nome completo"
                  value={fullName}
                  onChange={e => setFullName(e.target.value)}
                  required
                />
              </div>
            )}

            <div className="form-group">
              <label>Email</label>
              <input
                className="form-input"
                type="email"
                placeholder="seu@email.com"
                value={email}
                onChange={e => setEmail(e.target.value)}
                required
              />
            </div>

            <div className="form-group">
              <label>Senha</label>
              <input
                className="form-input"
                type="password"
                placeholder="Sua senha"
                value={password}
                onChange={e => setPassword(e.target.value)}
                required
              />
            </div>

            <button
              className="btn btn-primary"
              type="submit"
              style={{ width: '100%', marginTop: 8, padding: '13px 20px', fontSize: '0.95rem' }}
              disabled={loading}
            >
              {loading && <span className="loading-spinner" style={{ width: 18, height: 18, borderWidth: 2 }} />}
              {loading ? 'Processando...' : isRegister ? 'Criar conta' : 'Entrar na plataforma'}
            </button>
          </form>

          <div className="login-switch">
            {isRegister ? 'Ja tem uma conta?' : 'Ainda nao tem conta?'}{' '}
            <button onClick={() => { setIsRegister(!isRegister); setError(''); }}>
              {isRegister ? 'Fazer login' : 'Cadastre-se'}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}

function IconWarningSmall() {
  return (
    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" style={{ width: 16, height: 16, flexShrink: 0 }}>
      <circle cx="12" cy="12" r="10"/>
      <line x1="12" y1="8" x2="12" y2="12"/>
      <line x1="12" y1="16" x2="12.01" y2="16"/>
    </svg>
  );
}
