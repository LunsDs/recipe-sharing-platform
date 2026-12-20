import './LoadingSpinner.css';

interface LoadingSpinnerProps {
    label?: string;
}

export function LoadingSpinner({ label = 'Ładowanie...' }: LoadingSpinnerProps) {
    return (
        <div className="loading-spinner" role="status" aria-live="polite">
            <span className="loading-spinner__icon" aria-hidden="true" />
            <span>{label}</span>
        </div>
    );
}
