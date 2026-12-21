import { apiClient } from "./apiClient";
import type { Recipe, RecipeFilterState } from "../types/recipe";

// typ w jakim mają przyjść przepisy w odpowiedzi z backendu API
// Omit kopiuje Recipe bez createdAt, a & dokleja createdAt z powrotem jako string (json nie obsługuje typu Date)
type RecipeApiResponse = Omit<Recipe, 'createdAt'> & {
    createdAt: string;
};

// Funkcja pomocnicza która, kopiuje wszystkie pola przepisu (...raw) i zamienia samo createdAt ze stringa na obiekt Date
function mapRecipe(raw: RecipeApiResponse): Recipe {
    return{
        ...raw,
        createdAt: new Date(raw.createdAt)
    };
}

// Serwis obsługujący komunikację z backendem dla przepisów
export const recipeService = {
     // Pobiera jeden konkretny przepis po jego ID (GET /api/v1/recipes/{id})
    async getById(id: string, signal?: AbortSignal): Promise<Recipe>{
        const response = await apiClient.get<RecipeApiResponse>(`/recipes/${id}`, {
            signal: signal
        });

        // zwracamy zmapowanego JSON-a z backendu (zamieniamy createat: string z powortem na Date)
        return mapRecipe(response.data);
    },

    // Pobiera listę przepisów z opcjonalnymi filtrami, wyszukiwarką i sortowaniem (GET /api/v1/recipes)
    // Partial sprawia, że wszystkie pola z RecipeFilterState są opcjonalne (można podać tylko wybrane filtry albo nic)
    async getAll(filters?: Partial<RecipeFilterState>, signal?: AbortSignal): Promise<Recipe[]> {
        // słownik/obiekt parametrów URL (klucz wartość)
        const params: Record<string, string> = {};

        // Wkłądamy istniejeące filtry do obiektu/słownika
        if (filters?.search) {
        params.search = filters.search;
        }
        if (filters?.category) {
        params.category = filters.category;
        }
        if (filters?.difficulty) {
        params.difficulty = filters.difficulty;
        }
        if (filters?.sortBy) {
        params.sortBy = filters.sortBy;
        }
        if (filters?.sortDir) {
        params.sortDir = filters.sortDir;
        }

        const response = await apiClient.get<RecipeApiResponse[]>('/recipes', {
            params: params,
            signal: signal,
        });
        // Przechodzimy po każdym przepisie z tablicy i zamieniamy createdAt na Date
        return response.data.map(mapRecipe);
    },
};

