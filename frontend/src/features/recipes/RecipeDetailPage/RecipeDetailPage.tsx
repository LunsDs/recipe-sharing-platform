import type { Recipe } from '../../../types/recipe';
import './RecipeDetailPage.css';
import { IngredientList } from '../IngredientList/IngredientList'
import { StepList } from '../StepList/StepList'
import { RecipeMeta } from '../RecipeMeta/RecipeMeta';

interface RecipeDetailPageProps {
  recipe: Recipe;
}

export function RecipeDetailPage({ recipe }: RecipeDetailPageProps) {
  return (
    <section className="recipe-detail">
      <h2 className="recipe-detail__title">{recipe.title}</h2>
      <p className="recipe-detail__description">{recipe.description}</p>

      <h3 className="recipe-metadata">Informacje o przepisie</h3>
      <RecipeMeta recipe={recipe} />
      <h3 className="recipe-detail__heading">Składniki</h3>
      <IngredientList ingredients={recipe.ingredients} />
      <h3 className="recipe-steps_heading">Kroki</h3>
      <StepList steps={recipe.steps} />
    </section>
  );
}