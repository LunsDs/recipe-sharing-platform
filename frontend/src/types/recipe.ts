import type { AuthorSummary } from "./user";

// Dozwolone kategorie, poziomy trudności i opcje sortowania
export type RecipeCategory = 'Breakfast' | 'Lunch' | 'Dinner' | 'Dessert' | 'Snack';
export type RecipeDifficulty = 'Easy' | 'Medium' | 'Hard';
export type RecipeSortBy = 'createdAt' | 'prepTimeMinutes';
export type SortDirection = 'asc' | 'desc';

// Składnik zapisany w bazie danych
export interface Ingredient {
    id: number;
    name: string;
    amount: number;
    unit: string;
}

// Składnik z formularza przed zapisem (jeszcze bez id z bazy) (Omit kopiuje typ Ingredient i pomija w nim pole 'id', tworząc w ten sposób nowy typ obiektowy)
export type IngredientInput = Omit<Ingredient, 'id'>;

// Pełny przepis pobierany z API
export interface Recipe {
    id: string;
    title: string;
    description: string;
    imageUrl: string | null;
    category: RecipeCategory;
    difficulty: RecipeDifficulty;
    prepTimeMinutes: number;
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
    imageUrl: string | null;
    category: RecipeCategory | '';
    difficulty: RecipeDifficulty | '';
    prepTimeMinutes: number;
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