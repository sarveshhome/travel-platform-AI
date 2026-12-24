import axios from 'axios';

export const httpClient = axios.create({
  baseURL: '/api',
  timeout: 15000,
  headers: { 'Content-Type': 'application/json' }
});

httpClient.interceptors.response.use(
  (res) => res.data,
  (err) => Promise.reject({
    status: err?.response?.status,
    message: err?.response?.data?.message || err?.response?.data?.error || err.message
  })
);