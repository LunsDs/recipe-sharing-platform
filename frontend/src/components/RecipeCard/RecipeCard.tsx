import type { Recipe } from '../../types/recipe';
import { AuthorBadge } from '../AuthorBadge/AuthorBadge';
import './RecipeCard.css';

interface RecipeCardProps {
    recipe: Recipe;
    showAuthor: boolean;
    onSelect: (recipeId: string) => void;
}

/**
 * Karta pojedynczego przepisu używana na liście (np. w RecipeGrid).
 *
 * Przyjmuje (przez destrukturyzację `RecipeCardProps`):
 * - `recipe: Recipe` — dane przepisu (tytuł, zdjęcie, metadane, opis, autor, data),
 * - `showAuthor: boolean` — flaga widoczności sekcji autora,
 * - `onSelect: (recipeId: string) => void` — callback obsługujący wybór karty.
 *
 * Jak działa:
 * - Renderuje element `<article>` z kliknięciem wywołującym `onSelect(recipe.id), docelowo przekazującym id (!UWAGA nie zaimplenotwano)`.
 * - Po lewej wyświetla zdjęcie albo tekst zastępczy („Brak zdjęcia”), gdy `imageUrl` jest pusty.
 * - Po prawej kolejno pokazuje tytuł, metadane (kategorię, trudność, czas), opis i opcjonalnego autora, wykorzystując komponent AuthorBadge.
 * - Style są napisane w konwencji BEM (`recipe-card` jako blok, `__element` jako poszczególne moduły).
 */
export function RecipeCard({
    recipe,
    showAuthor,
    onSelect,
    }: RecipeCardProps) {
    return (
        // Główny kontener karty; kliknięcie dowolnego miejsca przekazuje id przepisu wyżej.
        // Uwaga: obsługa klawiatury (np. <button> / onKeyDown) nie jest tu jeszcze zaimplementowana.
        <article className="recipe-card" onClick={() => onSelect(recipe.id)}>

            {/* Lewa kolumna: zdjęcie przepisu albo fallback, gdy recipe.imageUrl jest pustym stringiem */}
            <div className="recipe-card__media">
                {recipe.imageUrl ? (
                    <img
                        className="recipe-card__image"
                        src={recipe.imageUrl}
                        alt={recipe.title}
                    />
                ) : (
                    <div className="recipe-card__placeholder">
                        Brak zdjęcia
                    </div>
                )}
            </div>

            {/* Prawa kolumna: wszystkie informacje tekstowe o przepisie */}
            <div className="recipe-card__body">
                {/* Tytuł przepisu */}
                <h2 className="recipe-card__title">{recipe.title}</h2>

                {/* Pasek metadanych, każdy element renderuje się tylko wtedy, gdy ma wartość */}
                <div className="recipe-card__meta">
                    {/* Kategoria */}
                    {recipe.category && <span className="recipe-card__badge">{recipe.category}</span>}
                    {/* Poziom trudności */}
                    {recipe.difficulty && <span className="recipe-card__badge">{recipe.difficulty}</span>}
                    {/* Czas przygotowania, null omija 0 */}
                    {recipe.prepTimeMinutes !== null && (
                        <span className="recipe-card__time">{recipe.prepTimeMinutes} min</span>
                    )}
                </div>

                {/* Krótki opis, tylko gdy nie pusty */}
                {recipe.description && (
                    <p className="recipe-card__description">{recipe.description}</p>
                )}

                {/* Informacje o autorze i dacie w mniejszym wariancie */}
                {showAuthor && (
                    <AuthorBadge
                        author={recipe.author}
                        createdAt={recipe.createdAt}
                        size="sm"
                    />
                )}
                
            </div>
        </article>
    )
}