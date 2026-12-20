import './App.css';
import { EmptyState } from './components/EmptyState/EmptyState';

function App() {
  return (
    <main style={{ padding: 24 }}>
      <EmptyState
        title="Nie znaleziono przepisów"
        description="Zmień kryteria wyszukiwania albo wróć później, aby sprawdzić nowe przepisy."
      />
    </main>
  );
}

export default App;