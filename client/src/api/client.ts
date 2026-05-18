import type { ApiError, BookCopy, CatalogBook, Member } from '../types';

async function request<T>(url: string, init?: RequestInit): Promise<T> {
  const res = await fetch(url, {
    ...init,
    headers: { 'Content-Type': 'application/json', ...init?.headers },
  });
  if (!res.ok) {
    const body = (await res.json().catch(() => ({}))) as ApiError;
    throw new Error(body.error ?? `Request failed (${res.status})`);
  }
  if (res.status === 204) return undefined as T;
  return res.json() as Promise<T>;
}

export const api = {
  listMembers: () => request<Member[]>('/api/members'),
  registerMember: (name: string) =>
    request<{ id: string }>('/api/members', {
      method: 'POST',
      body: JSON.stringify({ name }),
    }),

  listBooks: () => request<CatalogBook[]>('/api/books'),
  addBook: (isbn: string, title: string) =>
    request<{ id: string }>('/api/books', {
      method: 'POST',
      body: JSON.stringify({ isbn, title }),
    }),

  listCopies: () => request<BookCopy[]>('/api/copies'),
  addCopy: (catalogBookId: string) =>
    request<{ id: string }>('/api/copies', {
      method: 'POST',
      body: JSON.stringify({ catalogBookId }),
    }),
  lend: (copyId: string, memberId: string, dueDate: string) =>
    request<{ message: string }>(`/api/copies/${copyId}/lend`, {
      method: 'POST',
      body: JSON.stringify({ memberId, dueDate }),
    }),
  returnCopy: (copyId: string) =>
    request<{ message: string }>(`/api/copies/${copyId}/return`, {
      method: 'POST',
      body: JSON.stringify({}),
    }),
};
