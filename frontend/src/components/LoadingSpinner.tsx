interface LoadingSpinnerProps {
    label?: string;
}

export function LoadingSpinner({ label = 'Ładowanie...' }: LoadingSpinnerProps) {
    return <p>{label}</p>;
}
