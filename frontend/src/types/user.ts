// Dane zalogowane użytkownika zwracane z API
export interface User {
    id: string;
    username: string;
    email: string;
    bio: string;
    avatarUrl: string | null;
    createdAt: Date;
    favoriteRecipeIds: string[];
}

// Skrócone dane autora wyświetlane przy przepisach i komentarzach
export interface AuthorSummary {
    id: string;
    username: string;
    avatarUrl: string | null;
}

// Dane wysyłane z formularza rejestracji (POST /api/v1/auth/register)
export interface RegisterRequest {
    username: string;
    email: string;
    password: string;
}

// Dane wysyłane z formularza logowania (POST /api/v1/auth/login)
export interface LoginRequest {
    email: string;
    password: string;
}

// Pola aktualizowane przy edycji profilu (PATCH /api/v1/users/me)
export interface UpdateProfileRequest {
    bio: string;
    avatarUrl: string | null;
}

