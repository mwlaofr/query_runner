import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5000/api',
  withCredentials: true 
});

export const getSavedQueries = () => api.get("/queries");
export const listConnections = () => api.get("/connections/list");

export const executeQueries = (data: {
  queryIds: number[];
  connectionIds: number[];
  emails?: string[];
}) => api.post("/executions", data);

export const createConnection = (connectionData: any) =>
  api.post("/connections/create", connectionData);
export const saveQuery = (query: { name: string; sql: string }) =>
  api.post("/queries", query);
export const getExecutionHistory = () => api.get("/executions/history");


export default api;
