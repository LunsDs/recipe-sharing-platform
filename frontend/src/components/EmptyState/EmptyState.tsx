import './EmptyState.css';

interface EmptyStateProps {
  title: string;
  description?: string;
}

export function EmptyState({ title, description }: EmptyStateProps) {
  return (
    <section className="empty-state" role="status">
      <div className="empty-state__icon" aria-hidden="true">
        <span className="empty-state__symbol">∅</span>
      </div>
      <h2 className="empty-state__title">{title}</h2>
      {description && <p className="empty-state__description">{description}</p>}
    </section>
  );
}