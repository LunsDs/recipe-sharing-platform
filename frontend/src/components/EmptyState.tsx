interface EmptyStateProps {
  title: string;
  description?: string;
}
// Jeżeli descrition nie jest pustę, to pojawi się w <p>
export function EmptyState({ title, description }: EmptyStateProps) {
    return (
        <div>
            <h2>{title}</h2>
            {description && <p>{description}</p>}
        </div>
    );
}