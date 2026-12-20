import axios from 'axios';
import type { ApiError, FieldErrors } from '../types/common';

// kopia axios z dodatkowymi ustawieniami domyślmynmi 
export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL || '/api/v1',
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Wyciągamy interceptor odpowiedzi i go napsiujemy 
apiClient.interceptors.response.use(
	function (response) {
		return response;
	},

	function (error){
		// Sprawdzenie czy błąd pochodzi z anulowanego zapytania, jeżeli tak bez zmian zwracamy obiekt error, bo do niczego sie nie przydaje
		if(axios.isCancel(error)) {
			return Promise.reject(error);
		}
		// Zmienne z podstawowymi wartościami na wypadek braku odpowiedzi od serwera
		let status = 0;
		let message = 'Nie można połączyć się z serwerem.';
		let errors: FieldErrors | undefined;

		// Sprawdzamy czy błąd wysątpił i czy posiada w sobie jakąkolwiek odpowiedź
		if(axios.isAxiosError(error) && error.response) {
			status = error.response.status;
			message = error.response.data?.message || 'Wystąpił błąd podczas komunikacji z serwerem';
			errors = error.response.data?.errors;
		}

		// Tworzymy obiekt na podstawie typu ApiError i zwracamy go jako odpowiedź serwera
		const apiError: ApiError = {
			status,
			message,
			errors
		};

		return Promise.reject(apiError);
	}
);