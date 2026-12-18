import type { AuthorSummary } from '../../types/user';
import './AuthorBadge.css';

interface AuthorBadgeProps {
    author: AuthorSummary;
    createdAt: Date;
    size?: 'sm' | 'md'; // 'sm' na karcie przepisu, 'md' w szczegółach przepisu
}
/*AuthorBadge przyjmuję obiekt AuthorSummary z id, username oraz avatarUrl
 przy czym avatar może być pusty, w tym wypadku jakko avatar, wyświetlana jest pierwsza litera z username,
 size 'sm'-> 'small-karta przepisu', 'md'-> 'medium- sczegóły pzepisu' do określnia rozimaru wyświetlanego komponentu,
 , data jest konwertowana najpierw na format, a dopiero potem na polski format daty (np. "18 grudnia 2026").
 Do css użyłem konwencji BEM (Block – Element – Modifier), czyli block np. author-badge, elemnt po __, modifier po -- */
export function AuthorBadge({ author, createdAt, size = 'sm' }: AuthorBadgeProps) {
    return (
        <div className={`author-badge author-badge--${size}`}>
            {author.avatarUrl 
                ? (
                <img className="author-badge__avatar"
                    src={author.avatarUrl}
                    alt={author.username}
                />
                ) : (
                <span className="author-badge__avatar author-badge__avatar--fallback">
                    {author.username.charAt(0).toUpperCase()}
                </span>
                )
            }
            <div className="author-badge__info">
                <span className="author-badge__name">{author.username}</span>
                <time className="author-badge__date" dateTime={createdAt.toISOString()}>
                    {createdAt.toLocaleDateString('pl-PL', { day: 'numeric', month: 'long', year: 'numeric' })}
                </time>
            </div>
        </div>
    )
}