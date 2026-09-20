const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:8080/api';
const TOKEN_KEY = 'movnyi_mist_token';
const USER_KEY = 'movnyi_mist_user';

export function getToken() {
  return localStorage.getItem(TOKEN_KEY);
}

export function getStoredUser() {
  const raw = localStorage.getItem(USER_KEY);
  if (!raw) return null;
  try { return JSON.parse(raw); } catch { return null; }
}

export function saveSession(auth) {
  localStorage.setItem(TOKEN_KEY, auth.token);
  localStorage.setItem(USER_KEY, JSON.stringify({ email: auth.email, displayName: auth.displayName }));
}

export function clearSession() {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(USER_KEY);
}

function extractMessage(payload, fallback) {
  if (!payload) return fallback;
  if (typeof payload === 'string') return payload;
  if (payload.error) return payload.error;
  if (Array.isArray(payload.errors)) {
    return payload.errors.map(x => x.description || x).join(' ');
  }
  if (payload.errors && typeof payload.errors === 'object') {
    return Object.values(payload.errors).flat().join(' ');
  }
  if (payload.title) return payload.title;
  return fallback;
}

export async function api(path, options = {}) {
  const token = getToken();
  const headers = new Headers(options.headers || {});
  headers.set('Accept', 'application/json');
  if (options.body && !headers.has('Content-Type')) headers.set('Content-Type', 'application/json');
  if (token) headers.set('Authorization', `Bearer ${token}`);

  let response;
  try {
    response = await fetch(`${API_URL}${path}`, { ...options, headers });
  } catch {
    throw new Error('Не вдалося підключитися до сервера. Перевірте, чи запущено Back-end на localhost:8080.');
  }

  if (response.status === 204) return null;
  const type = response.headers.get('content-type') || '';
  const payload = type.includes('application/json') ? await response.json() : await response.text();
  if (!response.ok) {
    const error = new Error(extractMessage(payload, `Помилка сервера: ${response.status}`));
    error.status = response.status;
    throw error;
  }
  return payload;
}

export { API_URL };
