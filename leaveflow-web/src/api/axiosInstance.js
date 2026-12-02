import axios from 'axios';
import keycloak from '../auth/keycloak';

const axiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 15000,
});

axiosInstance.interceptors.request.use(async (config) => {
  if (!keycloak.authenticated) {
    throw new Error('Authentication is required.');
  }

  try {
    await keycloak.updateToken(30);
  } catch (error) {
    await keycloak.login();
    throw error;
  }

  config.headers.Authorization = `Bearer ${keycloak.token}`;

  return config;
});

export default axiosInstance;
