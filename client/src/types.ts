export interface Member {
  id: string;
  name: string;
}

export interface CatalogBook {
  id: string;
  isbn: string;
  title: string;
}

export interface BookCopy {
  id: string;
  catalogBookId: string;
  catalogTitle: string;
  isAvailable: boolean;
  memberId: string | null;
  memberName: string | null;
  dueDate: string | null;
  lentOn: string | null;
}

export interface ApiError {
  error?: string;
}
