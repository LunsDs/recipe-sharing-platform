import './App.css';
import { RecipesPage } from './features/recipes/RecipesPage/RecipesPage';
import { Navbar } from './components/Navbar/Navbar';

function App() {
  return (
    <div className="app">
      <Navbar onGoHome={() => console.log('Powrót do listy')} />

      <main className="app__content">
        <RecipesPage onSelectRecipe={(id) => console.log('Wybrano:', id)} />
      </main>
    </div>
  );
}

export default App;