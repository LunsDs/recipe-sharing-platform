import './RecipeMeta.css'
import type { Recipe } from '../../../types/recipe';

interface RecipeMetaProps {
    recipe: Recipe;
}

export function RecipeMeta({recipe}: RecipeMetaProps) {
    return (
        <ul>
            <li>Kategoria: {recipe.category ?? 'Nie podano'}</li>
            <li>Trudność: {recipe.difficulty ?? 'Nie podano'}</li>
            <li>Czas: {recipe.prepTimeMinutes ?? 'Nie podano'} min</li>
            <li>Porcje: {recipe.servings}</li>
        </ul>
    );
}