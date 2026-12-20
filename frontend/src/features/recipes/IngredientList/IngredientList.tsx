import './IngredientList.css';
import type { Ingredient } from '../../../types/recipe';

interface IngredientListProps {
  ingredients: readonly Ingredient[];
}

export function IngredientList({ ingredients }: IngredientListProps) {
  return (
    <ul>
      {ingredients.map((ingredient) => (
        <li key={ingredient.id}>
          {ingredient.name}: {ingredient.amount} {ingredient.unit}
        </li>
      ))}
    </ul>
  );
}