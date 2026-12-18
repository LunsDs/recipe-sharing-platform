import type { AuthorSummary } from './user';

// Komentarz pobierany z API i wyświetlany pod przepisem
export interface Comment {
    id: number;
    recipeId: string;
    author: AuthorSummary;
    content: string;
    createdAt: Date;
}

// Treść nowego komentarza wysyłana do POST /api/v1/recipes/{recipeId}/comments
export interface CreateCommentRequest {
    content: string;
}