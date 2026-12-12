import axios from 'axios';

// kopia axios z dodatkowymi ustawieniami domyślmynmi 
export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL || '/api/v1',
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json',
  },
});