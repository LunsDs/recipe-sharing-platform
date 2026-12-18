import './Navbar.css';

interface NavbarProps {
  onGoHome: () => void;
}

export function Navbar({ onGoHome }: NavbarProps) {
  return (
    <header className="navbar">
        <div className="navbar__inner">
            <button type="button" className="navbar__brand" onClick={onGoHome}>
            Przepisownik
            </button>
            <nav className="navbar__nav">
                <button type="button" className="navbar__link" onClick={onGoHome}>
                Przepisy
                </button>
            </nav>
        </div>
    </header>
  )
}