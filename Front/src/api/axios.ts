import axios from "axios";

export const api = axios.create({
  baseURL: "https://localhost:7044/api",
});

api.interceptors.response.use(
  response => response,
  error => Promise.reject(error)
);