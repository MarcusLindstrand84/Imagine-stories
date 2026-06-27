import { Link, Outlet, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function Layout() {
  const { user, logout } = useAuth();
  const location = useLocation();

  return (
    <div className="app-shell">
      <header className="topbar">
        <Link to="/" className="brand">
          <span className="brand__mark">✦</span>
          Imagine-stories
        </Link>
        <nav className="topbar__nav">
          <Link
            to="/"
            className={location.pathname === '/' ? 'nav-link nav-link--active' : 'nav-link'}
          >
            Bibliotek
          </Link>
          <Link
            to="/create"
            className={location.pathname === '/create' ? 'nav-link nav-link--active' : 'nav-link'}
          >
            Ny berättelse
          </Link>
        </nav>
        <div className="topbar__user">
          <span className="credits" title="Krediter kvar">
            {user?.creditsRemaining ?? 0} krediter
          </span>
          <span className="email">{user?.email}</span>
          <button type="button" className="btn btn--ghost" onClick={logout}>
            Logga ut
          </button>
        </div>
      </header>
      <main className="main">
        <Outlet />
      </main>
    </div>
  );
}