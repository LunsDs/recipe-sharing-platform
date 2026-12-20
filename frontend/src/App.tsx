import './App.css';
import { LoadingSpinner } from './components/LoadingSpinner/LoadingSpinner';
import { ErrorBanner } from './components/ErrorBanner/ErrorBanner';
import { EmptyState } from './components/EmptyState/EmptyState';
import { AuthorBadge } from './components/AuthorBadge/AuthorBadge';
import { Navbar } from './components/Navbar/Navbar';
import avatarImg from './assets/images.jpg';
import { RecipeDetailPage } from './features/recipes/RecipeDetailPage/RecipeDetailPage';

function App() {
  return (
    <div className="app">
      <Navbar onGoHome={() => console.log('Powrót do listy')} />
      <h1>Serwis z przepisami kulinarnymi</h1>
      <LoadingSpinner label="wczytywanie danych..."/>
      <ErrorBanner message="błąd wczytywania"/>
      <EmptyState title='brak przepisów' description='nie znaleziono przepisów spełniających to wyszukiwanie'/>
      <AuthorBadge
          author={{
            id: '11111111-1111-1111-1111-111111111111',
            username: 'Maciej Cyuńczyk',
            avatarUrl: avatarImg,
          }}
          createdAt={new Date('2026-12-15T12:00:00Z')}
      />
      <br></br>
      <AuthorBadge
        author={{
          id: '22222222-2222-2222-2222-222222222222',
          username: 'Jan Kucharz',
          avatarUrl: null,
        }}
        createdAt={new Date()}
        size="md"
      />
      <RecipeDetailPage
        recipe={{
          id: '1',
          title: 'Makaroni',
          description: 'Yummers',
          imageUrl: '', /* Jeszcze nie działa */
          category: 'Obiad',
          difficulty: 'Łatwy',
          prepTimeMinutes: 25,
          servings: 2,
          createdAt: new Date(), /* Tego nie ma */
          author: { /* I tego */
            id: '1',
            username: 'Ania',
            avatarUrl: null,
          }, /* Aż tu (chodzi o to że nie ma na karcie) */
          ingredients: [
            {
              id: 1,
              name: 'Makaron',
              amount: 1,
              unit: 'g',
            },
            {
              id: 2,
              name: 'Kolejny Makaron',
              amount: 1,
              unit: 'g',
            },
          ],
          steps: [
            'Dodaj pierwszy makaron',
            'Dodaj drugi makaron',
          ],
          isFavorite: false, /* To też na potem */
        }}
      />
    </div>
  );
}

export default App;