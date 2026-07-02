// src/api/client.ts
import axios from "axios";

export const api = axios.create({ baseURL: "http://localhost:5xxx/api/v1" }); // your Api port

api.interceptors.request.use((cfg) => {
  const token = localStorage.getItem("itms_token");
  if (token) cfg.headers.Authorization = `Bearer ${token}`;
  return cfg;
});

api.interceptors.response.use(
  (r) => r,
  (err) => {
    if (err.response?.status === 401) {
      localStorage.removeItem("itms_token");
      window.location.href = "/login";
    }
    return Promise.reject(err);
  }
);