import './App.css';
import { LoadingSpinner } from './components/LoadingSpinner/LoadingSpinner';

function App() {
  return (
    <main style={{ padding: 24 }}>
      <LoadingSpinner label="Testuję spinner..." />
    </main>
  );
}

export default App;