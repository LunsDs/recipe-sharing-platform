import type { Recipe } from '../../../types/recipe';
import { RecipeCard } from '../../../components/RecipeCard/RecipeCard';
import { EmptyState } from '../../../components/EmptyState';
import './RecipeGrid.css'

/**
 * Propsy komponentu {@link RecipeGrid}.
 * - `recipes` — tablica przepisów do wyświetlenia (`readonly` oznacza, że komponent nie modyfikuje tablicy).
 * - `showAuthor` — opcjonalna flaga przekazywana do każdej karty `RecipeCard` (domyślnie `true`).
 * - `onSelectRecipe` — callback wywoływany po kliknięciu wybranej karty; otrzymuje `recipeId`.
 */
interface RecipeGridProps {
  recipes: readonly Recipe[];
  showAuthor?: boolean;
  onSelectRecipe: (recipeId: string) => void;
}

/**
 * Kontener listy kart przepisów.
 *
 * Jak działa:
 * - Jeśli `recipes` jest puste (`length === 0`), zwraca komponent `EmptyState` z komunikatem o braku przepisów.
 * - W przeciwnym razie mapuje tablicę `recipes` na kolejne komponenty `RecipeCard` ułożone pionowo.
 * - Każda karta dostaje unikalny `key={recipe.id}`,
 *   obiekt `recipe`, flagę `showAuthor` oraz `onSelectRecipe` przekazany pod nazwą propsa `onSelect`.
 */
export function RecipeGrid({ recipes, onSelectRecipe, showAuthor = true}: RecipeGridProps) {
    // Stan pustej listy — od razu kończymy renderowanie komunikatem zastępczym
    if (recipes.length === 0) {
        return (
        <EmptyState title="Brak przepisów" description="Nie znaleziono żadnych przepisów do wyświetlenia." />
    )}
    
   return (
    <div className="recipe-grid">
      {recipes.map((recipe) => (
        <RecipeCard key={recipe.id} recipe={recipe} showAuthor={showAuthor} onSelect={onSelectRecipe}/>
      ))}
    </div>
  );
}