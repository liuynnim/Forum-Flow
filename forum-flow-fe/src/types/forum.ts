export interface Category {
  id: string;
  name: string;
  slug: string;
  description: string | null;
  icon: string | null;
  color: string | null;
  displayOrder: number;
  postCount: number;
}

export interface PostAuthor {
  id: string;
  username: string;
  displayName: string;
  avatarUrl: string | null;
}

export interface PostSummary {
  id: string;
  title: string;
  slug: string;
  status: number | string;
  isPinned: boolean;
  viewCount: number;
  voteScore: number;
  commentCount: number;
  createAt: string;
  author: PostAuthor;
  category: {
    id: string;
    name: string;
    slug: string;
  };
  createdAt: string;
}
