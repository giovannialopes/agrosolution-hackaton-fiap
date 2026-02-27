const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:8080';

async function request(path, options = {}) {
  const token = localStorage.getItem('token');
  const headers = { 'Content-Type': 'application/json', ...options.headers };
  if (token) headers['Authorization'] = `Bearer ${token}`;

  const res = await fetch(`${API_URL}${path}`, { ...options, headers });
  const data = await res.json();
  if (!res.ok) throw new Error(data.message || 'Erro na requisição');
  return data;
}

export const api = {
  login: (email, password) =>
    request('/api/auth/login', { method: 'POST', body: JSON.stringify({ email, password }) }),

  register: (fullName, email, password) =>
    request('/api/auth/register', { method: 'POST', body: JSON.stringify({ fullName, email, password }) }),

  me: () => request('/api/auth/me'),

  getProperties: () => request('/api/properties'),

  getProperty: (id) => request(`/api/properties/${id}`),

  createProperty: (name, location, totalAreaHectares) =>
    request('/api/properties', { method: 'POST', body: JSON.stringify({ name, location, totalAreaHectares }) }),

  addPlot: (propertyId, name, cropType, areaHectares) =>
    request(`/api/properties/${propertyId}/plots`, {
      method: 'POST', body: JSON.stringify({ name, cropType, areaHectares })
    }),

  getReadings: (plotId, limit = 50) =>
    request(`/api/sensors/readings?plotId=${plotId}&limit=${limit}`),

  ingestReading: (plotId, soilMoisture, temperature, precipitation) =>
    request('/api/sensors/readings', {
      method: 'POST', body: JSON.stringify({ plotId, soilMoisture, temperature, precipitation })
    }),

  getActiveAlerts: () => request('/api/alerts/active'),

  getPlotStatus: (plotId) => request(`/api/alerts/plot/${plotId}`),

  resolveAlert: (alertId) =>
    request(`/api/alerts/${alertId}/resolve`, { method: 'PUT' }),
};

const OPEN_METEO_BASE = 'https://api.open-meteo.com/v1/forecast';

const DEFAULT_COORDS = { latitude: -21.1767, longitude: -47.8208, name: 'Ribeirao Preto, SP' };

export const weatherApi = {
  async getForecast(latitude, longitude) {
    const lat = latitude || DEFAULT_COORDS.latitude;
    const lon = longitude || DEFAULT_COORDS.longitude;

    const params = new URLSearchParams({
      latitude: lat,
      longitude: lon,
      current: 'temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m,wind_direction_10m',
      daily: 'weather_code,temperature_2m_max,temperature_2m_min,precipitation_sum,precipitation_probability_max,wind_speed_10m_max,uv_index_max',
      timezone: 'America/Sao_Paulo',
      forecast_days: 7,
    });

    const res = await fetch(`${OPEN_METEO_BASE}?${params}`);
    if (!res.ok) throw new Error('Erro ao buscar previsao do tempo');
    return res.json();
  },

  getDefaultCoords() {
    return DEFAULT_COORDS;
  },
};
