import { useCallback, useEffect, useState } from 'react';
import { api } from './api/client';
import type { BookCopy, CatalogBook, Member } from './types';
import './App.css';

type Tab = 'copies' | 'members' | 'books';

export default function App() {
  const [tab, setTab] = useState<Tab>('copies');
  const [members, setMembers] = useState<Member[]>([]);
  const [books, setBooks] = useState<CatalogBook[]>([]);
  const [copies, setCopies] = useState<BookCopy[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  const refresh = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [m, b, c] = await Promise.all([
        api.listMembers(),
        api.listBooks(),
        api.listCopies(),
      ]);
      setMembers(m);
      setBooks(b);
      setCopies(c);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Failed to load data');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const availableCount = copies.filter((c) => c.isAvailable).length;

  return (
    <div className="app">
      <header className="header">
        <div className="header-inner">
          <div className="brand">
            <span className="brand-mark" aria-hidden>
              📚
            </span>
            <div>
              <h1>Mini Library</h1>
              <p className="tagline">DDD lending — members, catalog & copies</p>
            </div>
          </div>
          <div className="stats" aria-live="polite">
            <div className="stat">
              <span className="stat-value">{members.length}</span>
              <span className="stat-label">Members</span>
            </div>
            <div className="stat">
              <span className="stat-value">{books.length}</span>
              <span className="stat-label">Titles</span>
            </div>
            <div className="stat">
              <span className="stat-value">{availableCount}</span>
              <span className="stat-label">Available</span>
            </div>
          </div>
        </div>
      </header>

      <nav className="tabs" role="tablist">
        {(['copies', 'members', 'books'] as Tab[]).map((t) => (
          <button
            key={t}
            role="tab"
            aria-selected={tab === t}
            className={tab === t ? 'tab active' : 'tab'}
            onClick={() => setTab(t)}
          >
            {t === 'copies' ? 'Copies & lending' : t.charAt(0).toUpperCase() + t.slice(1)}
          </button>
        ))}
      </nav>

      <main className="main">
        {error && (
          <div className="alert" role="alert">
            {error}
            <button type="button" className="link-btn" onClick={() => void refresh()}>
              Retry
            </button>
          </div>
        )}

        {loading ? (
          <p className="loading">Loading…</p>
        ) : (
          <>
            {tab === 'copies' && (
              <CopiesPanel
                copies={copies}
                members={members}
                books={books}
                onChanged={refresh}
                onError={setError}
              />
            )}
            {tab === 'members' && (
              <MembersPanel members={members} onChanged={refresh} onError={setError} />
            )}
            {tab === 'books' && (
              <BooksPanel books={books} onChanged={refresh} onError={setError} />
            )}
          </>
        )}
      </main>
    </div>
  );
}

function MembersPanel({
  members,
  onChanged,
  onError,
}: {
  members: Member[];
  onChanged: () => Promise<void>;
  onError: (msg: string | null) => void;
}) {
  const [name, setName] = useState('');
  const [busy, setBusy] = useState(false);

  async function submit(e: React.FormEvent) {
    e.preventDefault();
    if (!name.trim()) return;
    setBusy(true);
    onError(null);
    try {
      await api.registerMember(name.trim());
      setName('');
      await onChanged();
    } catch (err) {
      onError(err instanceof Error ? err.message : 'Failed');
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="panel">
      <form className="card form-card" onSubmit={(e) => void submit(e)}>
        <h2>Register member</h2>
        <label>
          Name
          <input value={name} onChange={(e) => setName(e.target.value)} placeholder="Alice Smith" />
        </label>
        <button type="submit" disabled={busy}>
          {busy ? 'Saving…' : 'Register'}
        </button>
      </form>
      <ul className="card-list">
        {members.map((m) => (
          <li key={m.id} className="card item-card">
            <strong>{m.name}</strong>
            <code className="id">{m.id}</code>
          </li>
        ))}
        {members.length === 0 && <li className="empty">No members yet.</li>}
      </ul>
    </section>
  );
}

function BooksPanel({
  books,
  onChanged,
  onError,
}: {
  books: CatalogBook[];
  onChanged: () => Promise<void>;
  onError: (msg: string | null) => void;
}) {
  const [isbn, setIsbn] = useState('9780132350884');
  const [title, setTitle] = useState('');
  const [busy, setBusy] = useState(false);

  async function submit(e: React.FormEvent) {
    e.preventDefault();
    setBusy(true);
    onError(null);
    try {
      await api.addBook(isbn.trim(), title.trim());
      setTitle('');
      await onChanged();
    } catch (err) {
      onError(err instanceof Error ? err.message : 'Failed');
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="panel">
      <form className="card form-card" onSubmit={(e) => void submit(e)}>
        <h2>Add catalog book</h2>
        <label>
          ISBN-13
          <input value={isbn} onChange={(e) => setIsbn(e.target.value)} />
        </label>
        <label>
          Title
          <input value={title} onChange={(e) => setTitle(e.target.value)} placeholder="Clean Code" />
        </label>
        <button type="submit" disabled={busy || !title.trim()}>
          {busy ? 'Saving…' : 'Add to catalog'}
        </button>
      </form>
      <ul className="card-list">
        {books.map((b) => (
          <li key={b.id} className="card item-card">
            <strong>{b.title}</strong>
            <span className="meta">ISBN {b.isbn}</span>
            <code className="id">{b.id}</code>
          </li>
        ))}
        {books.length === 0 && <li className="empty">No books in catalog.</li>}
      </ul>
    </section>
  );
}

function CopiesPanel({
  copies,
  members,
  books,
  onChanged,
  onError,
}: {
  copies: BookCopy[];
  members: Member[];
  books: CatalogBook[];
  onChanged: () => Promise<void>;
  onError: (msg: string | null) => void;
}) {
  const [catalogBookId, setCatalogBookId] = useState('');
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (!catalogBookId && books[0]) setCatalogBookId(books[0].id);
  }, [books, catalogBookId]);

  async function addCopy(e: React.FormEvent) {
    e.preventDefault();
    if (!catalogBookId) return;
    setBusy(true);
    onError(null);
    try {
      await api.addCopy(catalogBookId);
      await onChanged();
    } catch (err) {
      onError(err instanceof Error ? err.message : 'Failed');
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="panel copies-panel">
      <form className="card form-card" onSubmit={(e) => void addCopy(e)}>
        <h2>Add physical copy</h2>
        <label>
          Catalog book
          <select value={catalogBookId} onChange={(e) => setCatalogBookId(e.target.value)}>
            <option value="">Select…</option>
            {books.map((b) => (
              <option key={b.id} value={b.id}>
                {b.title}
              </option>
            ))}
          </select>
        </label>
        <button type="submit" disabled={busy || !catalogBookId}>
          {busy ? 'Saving…' : 'Add copy'}
        </button>
      </form>

      <div className="copy-grid">
        {copies.map((c) => (
          <CopyCard
            key={c.id}
            copy={c}
            members={members}
            onChanged={onChanged}
            onError={onError}
          />
        ))}
        {copies.length === 0 && <p className="empty card">No copies yet. Add a book, then a copy.</p>}
      </div>
    </section>
  );
}

function CopyCard({
  copy,
  members,
  onChanged,
  onError,
}: {
  copy: BookCopy;
  members: Member[];
  onChanged: () => Promise<void>;
  onError: (msg: string | null) => void;
}) {
  const [memberId, setMemberId] = useState('');
  const [dueDate, setDueDate] = useState('');
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (!memberId && members[0]) setMemberId(members[0].id);
  }, [members, memberId]);

  async function lend() {
    setBusy(true);
    onError(null);
    try {
      await api.lend(copy.id, memberId, dueDate);
      await onChanged();
    } catch (err) {
      onError(err instanceof Error ? err.message : 'Failed');
    } finally {
      setBusy(false);
    }
  }

  async function returnCopy() {
    setBusy(true);
    onError(null);
    try {
      await api.returnCopy(copy.id);
      await onChanged();
    } catch (err) {
      onError(err instanceof Error ? err.message : 'Failed');
    } finally {
      setBusy(false);
    }
  }

  return (
    <article className={`card copy-card ${copy.isAvailable ? 'available' : 'on-loan'}`}>
      <div className="copy-header">
        <h3>{copy.catalogTitle}</h3>
        <span className={`badge ${copy.isAvailable ? 'ok' : 'warn'}`}>
          {copy.isAvailable ? 'Available' : 'On loan'}
        </span>
      </div>
      <code className="id">{copy.id}</code>
      {!copy.isAvailable && (
        <p className="loan-info">
          {copy.memberName} · due {copy.dueDate}
        </p>
      )}
      {copy.isAvailable ? (
        <div className="actions">
          <select value={memberId} onChange={(e) => setMemberId(e.target.value)}>
            {members.map((m) => (
              <option key={m.id} value={m.id}>
                {m.name}
              </option>
            ))}
          </select>
          <input
            type="date"
            value={dueDate}
            onChange={(e) => setDueDate(e.target.value)}
            aria-label="Due date"
          />
          <button type="button" disabled={busy || !dueDate || !memberId} onClick={() => void lend()}>
            Lend
          </button>
        </div>
      ) : (
        <button type="button" className="secondary" disabled={busy} onClick={() => void returnCopy()}>
          Return
        </button>
      )}
    </article>
  );
}
