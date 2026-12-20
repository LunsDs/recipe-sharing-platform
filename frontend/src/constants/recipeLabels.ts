import type { RecipeCategory, RecipeDifficulty } from "../types/recipe";

// Polskie etykiety kategorii i trudności do wyświetlania w UI
export const RecipeCategoryLabels: Record<RecipeCategory, string> = {
    Breakfast: 'Śniadanie',
    Lunch: 'Obiad',
    Dinner: 'Kolacja',
    Dessert: 'Deser',
    Snack: 'Przekąska',
};

export const RecipeDifficultyLabels: Record<RecipeDifficulty, string> = {
    Easy: 'Łatwy',
    Medium: 'Średni',
    Hard: 'Trudny',
};