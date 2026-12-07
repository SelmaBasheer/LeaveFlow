import axios from 'axios';
import { clearSession, getAccessToken } from '../auth/session';

const axiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 15000,
});

axiosInstance.interceptors.request.use((config) => {
  const token = getAccessToken();
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

axiosInstance.interceptors.response.use(
  (response) => response,
  (error) => {
    const url = error.config?.url ?? '';
    const isAuthCall = url.endsWith('/auth/login') || url.endsWith('/auth/set-password');

    if (error.response?.status === 401 && !isAuthCall) {
      clearSession();
      window.location.assign('/login');
    }

    return Promise.reject(error);
  },
);

export default axiosInstance;