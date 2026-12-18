import type { AuthorSummary } from "./user";

// Dozwolone kategorie, poziomy trudności i opcje sortowania
export type RecipeCategory = 'Śniadanie' | 'Obiad' | 'Kolacja' | 'Deser' | 'Przekąska';
export type RecipeDifficulty = 'Łatwy' | 'Średni' | 'Trudny';
export type RecipeSortBy = 'createdAt' | 'prepTimeMinutes';
export type SortDirection = 'asc' | 'desc';

// Składnik zapisany w bazie danych
export interface Ingredient {
    id: number;
    name: string;
    amount: number;
    unit: string;
}

// Składnik z formularza przed zapisem (jeszcze bez id z bazy) (Omit kopiuje typ Ingredient i pomija w nim pole 'id')
export type IngredientInput = Omit<Ingredient, 'id'>;

// Pełny przepis pobierany z API
export interface Recipe {
    id: string;
    title: string;
    description: string;
    imageUrl: string;
    category: RecipeCategory | null;
    difficulty: RecipeDifficulty | null;
    prepTimeMinutes: number | null;
    servings: number;
    createdAt: Date;
    author: AuthorSummary;
    ingredients: Ingredient[];
    steps: string[];
    isFavorite: boolean;
}

// Pola opisowe przepisu edytowane w RecipeMetaEditor
export interface RecipeMetaInput {
    title: string;
    description: string;
    imageUrl: string;
    category: RecipeCategory | '';
    difficulty: RecipeDifficulty | '';
    prepTimeMinutes: number | null;
    servings: number;
}

// Kompletny przepis wysyłany przy dodawaniu i edycji (POST/PUT /api/v1/recipes)
export interface RecipePayload extends RecipeMetaInput {
    ingredients: IngredientInput[];
    steps: string[];
}

// Stan wyszukiwarki, filtrów i sortowania w katalogu
export interface RecipeFilterState {
    search: string;
    category: RecipeCategory | '';
    difficulty: RecipeDifficulty | '';
    sortBy: RecipeSortBy;
    sortDir: SortDirection;
}