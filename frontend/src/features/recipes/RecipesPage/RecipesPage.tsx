import { useEffect, useState } from 'react';
import type { Recipe } from '../../../types/recipe';
import { LoadingSpinner } from '../../../components/LoadingSpinner';
import { ErrorBanner } from '../../../components/ErrorBanner';
import { RecipeGrid } from '../RecipeGrid/RecipeGrid';
import type { ApiError } from '../../../types/common';
import { recipeService } from '../../../services/recipeService';
import './RecipesPage.css';

interface RecipesPageProps {
  onSelectRecipe: (recipeId: string) => void;
}

export function RecipesPage({ onSelectRecipe }: RecipesPageProps) {
    const [recipes, setRecipes] = useState<Recipe[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

  useEffect(() => {
      const controller = new AbortController();
      
      recipeService
      .getAll(undefined, controller.signal)
      .then((data) => {
        setRecipes(data);
      })
      .catch((err: unknown) => {
        // Jeśli sami anulowaliśmy żądanie (StrictMode albo wyjście ze strony), to nie jest błąd
        if (controller.signal.aborted) return;

        // Interceptor w apiClient.ts zamienia błędy HTTP/sieci na ApiError z polem message
        const apiError = err as Partial<ApiError>;
        setError(apiError.message ?? 'Nie udało się pobrać przepisów.');
      })
      .finally(() => {
        if (!controller.signal.aborted) {
          setIsLoading(false);
        }
      });

    return () => controller.abort();
  }, []);

  if (isLoading) return <LoadingSpinner label="Wczytywanie przepisów..." />;
  if (error) return <ErrorBanner message={error} />;

  return (
    <section className="recipes-page">
      <h1 className="recipes-page__title">Przepisy kulinarne</h1>
      <RecipeGrid recipes={recipes} onSelectRecipe={onSelectRecipe} />
    </section>
  );
}