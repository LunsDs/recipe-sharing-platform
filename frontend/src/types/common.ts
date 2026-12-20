// Słownik błędów walidacji formularza (Record<string, string> buduje typ obiektowy gdzie każdy klucz posiada swoją wartość - klucz: wartość)
export type FieldErrors = Record<string, string>;

// Ujednolicona odpowiedź błędu zwracana przez backend API
export interface ApiError {
    status: number;
    message: string;
    errors?: FieldErrors;
}