// Słownika błędów walidacji formularza (Record<string, string> tworzy obiekt par klucz: nazwa pola, wartość: treść błędu)
export type FieldErrors = Record<string, string>;

// Ujednolicona odpowiedź błędu zwracana przez backend API
export interface ApiError {
    status: number;
    message: string;
    errors?: FieldErrors;
}