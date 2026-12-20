import './App.css';
import { ErrorBanner } from './components/ErrorBanner/ErrorBanner';

function App() {
  return (
    <main style={{ padding: 24 }}>
      <ErrorBanner
        message="Strona niezaładowana poprawnie"
      />
    </main>
  );
}

export default App;