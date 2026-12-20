import './StepList.css'

interface StepsListProps {
    steps: readonly string[];
}

export function StepList({steps}: StepsListProps) {
    return (
        <ol>
            {steps.map((step, index) => (
                <li key={index}>{step}</li>
            ))}
        </ol>
    );
}
/* ol zamiast ul bo numerowane bardziej mają sens
Index ma sens bo moga być podobne kroki, zaczyna się od zera
potem index + 1, btw to znaczy po prostu położenie w tablicy.

Key - rozpoznaje który element jest który gdy lista się zmienia */