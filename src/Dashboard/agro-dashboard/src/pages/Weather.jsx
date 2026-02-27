import { useState, useEffect } from 'react';
import { weatherApi } from '../api';
import {
  IconSun, IconCloud, IconCloudRain, IconDroplets,
  IconThermometer, IconWind, IconMapPin, IconLeaf,
} from '../components/Icons';

const WMO_CODES = {
  0: { label: 'Ceu Limpo', icon: 'sun', color: '#f59e0b' },
  1: { label: 'Predomin. Limpo', icon: 'sun', color: '#f59e0b' },
  2: { label: 'Parcialmente Nublado', icon: 'cloud-sun', color: '#64748b' },
  3: { label: 'Nublado', icon: 'cloud', color: '#64748b' },
  45: { label: 'Nevoeiro', icon: 'cloud', color: '#94a3b8' },
  48: { label: 'Nevoeiro Gelado', icon: 'cloud', color: '#94a3b8' },
  51: { label: 'Garoa Leve', icon: 'rain', color: '#3b82f6' },
  53: { label: 'Garoa Moderada', icon: 'rain', color: '#3b82f6' },
  55: { label: 'Garoa Intensa', icon: 'rain', color: '#2563eb' },
  61: { label: 'Chuva Leve', icon: 'rain', color: '#3b82f6' },
  63: { label: 'Chuva Moderada', icon: 'rain', color: '#2563eb' },
  65: { label: 'Chuva Forte', icon: 'rain', color: '#1d4ed8' },
  80: { label: 'Pancadas Leves', icon: 'rain', color: '#3b82f6' },
  81: { label: 'Pancadas Moderadas', icon: 'rain', color: '#2563eb' },
  82: { label: 'Pancadas Fortes', icon: 'rain', color: '#1d4ed8' },
  95: { label: 'Tempestade', icon: 'rain', color: '#7c3aed' },
  96: { label: 'Tempestade c/ Granizo', icon: 'rain', color: '#7c3aed' },
  99: { label: 'Tempestade Severa', icon: 'rain', color: '#7c3aed' },
};

function getWeatherInfo(code) {
  return WMO_CODES[code] || { label: 'Desconhecido', icon: 'cloud', color: '#64748b' };
}

function WeatherIcon({ code, size = 28 }) {
  const info = getWeatherInfo(code);
  const style = { width: size, height: size, color: info.color };

  if (info.icon === 'sun') return <IconSun style={style} />;
  if (info.icon === 'rain') return <IconCloudRain style={style} />;
  return <IconCloud style={style} />;
}

function getWindDirection(deg) {
  const dirs = ['N', 'NE', 'L', 'SE', 'S', 'SO', 'O', 'NO'];
  return dirs[Math.round(deg / 45) % 8];
}

function getDayName(dateStr, index) {
  if (index === 0) return 'Hoje';
  if (index === 1) return 'Amanha';
  const date = new Date(dateStr + 'T12:00:00');
  return date.toLocaleDateString('pt-BR', { weekday: 'short' }).replace('.', '');
}

function getAgricultureTips(current, daily) {
  const tips = [];

  if (current.relative_humidity_2m < 30) {
    tips.push({
      type: 'danger',
      title: 'Umidade Critica',
      text: `Umidade do ar em ${current.relative_humidity_2m}%. Risco de estresse hidrico nas culturas. Considere irrigacao suplementar.`,
    });
  } else if (current.relative_humidity_2m < 50) {
    tips.push({
      type: 'warning',
      title: 'Umidade Baixa',
      text: `Umidade do ar em ${current.relative_humidity_2m}%. Monitore a umidade do solo nos talhoes.`,
    });
  }

  if (current.temperature_2m > 35) {
    tips.push({
      type: 'danger',
      title: 'Calor Extremo',
      text: `Temperatura de ${current.temperature_2m}°C. Risco de danos as culturas sensiveis. Evite aplicacoes de defensivos.`,
    });
  }

  const totalPrecip = daily.precipitation_sum?.slice(0, 3).reduce((s, v) => s + v, 0) || 0;
  if (totalPrecip > 80) {
    tips.push({
      type: 'warning',
      title: 'Chuva Acumulada Prevista',
      text: `${totalPrecip.toFixed(0)}mm previstos nos proximos 3 dias. Risco de encharcamento do solo.`,
    });
  } else if (totalPrecip < 2) {
    tips.push({
      type: 'info',
      title: 'Sem Chuva Prevista',
      text: 'Pouca ou nenhuma chuva nos proximos 3 dias. Planeje irrigacao conforme necessidade dos talhoes.',
    });
  }

  if (daily.uv_index_max?.[0] >= 8) {
    tips.push({
      type: 'warning',
      title: 'Indice UV Alto',
      text: `UV maximo de ${daily.uv_index_max[0]}. Evite trabalhos de campo entre 10h e 15h.`,
    });
  }

  if (tips.length === 0) {
    tips.push({
      type: 'success',
      title: 'Condicoes Favoraveis',
      text: 'As condicoes climaticas estao favoraveis para as atividades agricolas.',
    });
  }

  return tips;
}

export default function Weather() {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [coords] = useState(weatherApi.getDefaultCoords());

  useEffect(() => {
    weatherApi.getForecast(coords.latitude, coords.longitude)
      .then(setData)
      .catch(err => setError(err.message))
      .finally(() => setLoading(false));
  }, [coords]);

  if (loading) {
    return (
      <div className="loading">
        <div className="loading-spinner" />
        <p>Carregando previsao do tempo...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="card" style={{ textAlign: 'center', padding: 48 }}>
        <p style={{ color: 'var(--danger)', marginBottom: 8 }}>Erro ao carregar dados climaticos</p>
        <p style={{ color: 'var(--text-muted)', fontSize: '0.85rem' }}>{error}</p>
      </div>
    );
  }

  const current = data.current;
  const daily = data.daily;
  const weatherInfo = getWeatherInfo(current.weather_code);
  const tips = getAgricultureTips(current, daily);

  return (
    <>
      <div className="page-header">
        <h1>Previsao do Tempo</h1>
        <p style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
          <IconMapPin style={{ width: 14, height: 14 }} />
          {coords.name} - Dados via Open-Meteo (API externa)
        </p>
      </div>

      {/* Current Weather Hero */}
      <div className="weather-hero">
        <div className="weather-hero-main">
          <div className="weather-hero-icon">
            <WeatherIcon code={current.weather_code} size={56} />
          </div>
          <div className="weather-hero-temp">
            <span className="weather-temp-value">{Math.round(current.temperature_2m)}</span>
            <span className="weather-temp-unit">°C</span>
          </div>
          <div className="weather-hero-info">
            <h3>{weatherInfo.label}</h3>
            <p>Sensacao termica de {Math.round(current.apparent_temperature)}°C</p>
          </div>
        </div>
        <div className="weather-hero-details">
          <div className="weather-detail">
            <IconDroplets style={{ width: 18, height: 18, color: '#3b82f6' }} />
            <div>
              <span className="weather-detail-value">{current.relative_humidity_2m}%</span>
              <span className="weather-detail-label">Umidade</span>
            </div>
          </div>
          <div className="weather-detail">
            <IconCloudRain style={{ width: 18, height: 18, color: '#6366f1' }} />
            <div>
              <span className="weather-detail-value">{current.precipitation}mm</span>
              <span className="weather-detail-label">Precipitacao</span>
            </div>
          </div>
          <div className="weather-detail">
            <IconWind style={{ width: 18, height: 18, color: '#64748b' }} />
            <div>
              <span className="weather-detail-value">{Math.round(current.wind_speed_10m)} km/h</span>
              <span className="weather-detail-label">Vento {getWindDirection(current.wind_direction_10m)}</span>
            </div>
          </div>
        </div>
      </div>

      {/* 7-Day Forecast */}
      <div className="card" style={{ marginBottom: 24 }}>
        <div className="card-header">
          <div className="card-title">
            <div className="card-title-icon" style={{ background: 'var(--info)' }} />
            Previsao 7 Dias
          </div>
        </div>
        <div className="forecast-grid">
          {daily.time.map((date, i) => (
            <div key={date} className={`forecast-day ${i === 0 ? 'today' : ''}`}>
              <span className="forecast-day-name">{getDayName(date, i)}</span>
              <span className="forecast-date">
                {new Date(date + 'T12:00:00').toLocaleDateString('pt-BR', { day: '2-digit', month: '2-digit' })}
              </span>
              <div className="forecast-icon">
                <WeatherIcon code={daily.weather_code[i]} size={32} />
              </div>
              <span className="forecast-condition">{getWeatherInfo(daily.weather_code[i]).label}</span>
              <div className="forecast-temps">
                <span className="forecast-max">{Math.round(daily.temperature_2m_max[i])}°</span>
                <span className="forecast-min">{Math.round(daily.temperature_2m_min[i])}°</span>
              </div>
              <div className="forecast-precip">
                <IconDroplets style={{ width: 12, height: 12, color: '#3b82f6' }} />
                <span>{daily.precipitation_probability_max[i]}%</span>
              </div>
            </div>
          ))}
        </div>
      </div>

      {/* Agricultural Insights */}
      <div className="card">
        <div className="card-header">
          <div className="card-title">
            <div className="card-title-icon" style={{ background: 'var(--primary)' }} />
            Insights Agricolas
          </div>
          <span className="badge badge-info">Baseado no clima atual</span>
        </div>
        <div className="tips-list">
          {tips.map((tip, i) => (
            <div key={i} className={`tip-card tip-${tip.type}`}>
              <div className="tip-icon">
                <IconLeaf style={{ width: 20, height: 20 }} />
              </div>
              <div className="tip-content">
                <h4>{tip.title}</h4>
                <p>{tip.text}</p>
              </div>
            </div>
          ))}
        </div>
      </div>
    </>
  );
}
