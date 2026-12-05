import {
  BrowserRouter,
  Link,
  NavLink,
  Navigate,
  Outlet,
  Route,
  Routes,
} from 'react-router';
import GenerateView from './views/GenerateView';
import { LuLogIn, LuLogOut, LuRadiation, LuUndo } from 'react-icons/lu';

const pages = [
  {
    path: '/generate',
    label: 'Generovat',
    icon: LuRadiation,
    Component: GenerateView,
  },
];

type AppProps = {
  onLogout?: () => void;
};

function AppLayout({ onLogout }: AppProps) {
  return (
    <div className="flex min-h-screen bg-stone-50 text-stone-900">
      <aside className="sticky top-0 flex h-dvh w-40 shrink-0 flex-col border-r border-stone-200 bg-white p-3 sm:w-56 sm:p-4">
        <Link to="/generate" className="mb-6 px-3 text-lg font-semibold">
          PL Generator
        </Link>

        <nav aria-label="Main navigation" className="flex flex-col gap-1">
          {pages.map(({ path, label, icon }) => (
            <NavLink
              key={path}
              to={path}
              className={({ isActive }) =>
                `flex items-center rounded-md px-3 py-2 text-sm font-medium ${
                  isActive
                    ? 'bg-teal-50 text-teal-800'
                    : 'text-stone-600 hover:bg-stone-100'
                }`
              }>
              {icon.apply(null, [{ className: 'inline-block mr-2' }])}
              {label}
            </NavLink>
          ))}
        </nav>

        <div className="mt-auto border-t border-stone-200 pt-3">
          {onLogout ? (
            <button
              type="button"
              onClick={onLogout}
              className="flex items-center w-full rounded-md px-3 py-2 text-left text-sm hover:bg-stone-100">
              <LuLogOut className="inline-block mr-2" />
              Odhlásit se
            </button>
          ) : (
            <NavLink
              to="/login"
              className="flex items-center rounded-md px-3 py-2 text-sm hover:bg-stone-100">
              <LuLogIn className="inline-block mr-2" />
              Přihlásit se
            </NavLink>
          )}
        </div>
      </aside>

      <main className="min-w-0 flex-1 p-4 sm:p-8">
        <Outlet />
      </main>
    </div>
  );
}

function LoginView() {
  return (
    <section>
      <h1 className="text-2xl font-semibold">Přihlášení</h1>
      <p className="mt-2 text-stone-600">
        Přihlášení přes Google bude dostupné později.
      </p>
    </section>
  );
}

function NotFoundView() {
  return (
    <section>
      <h1 className="text-2xl font-semibold">Stránka nenalezena</h1>
      <Link
        to="/generate"
        className="mt-2 inline-block text-teal-800 underline">
        <LuUndo className="inline-block mr-1" />
        Zpět na generátor
      </Link>
    </section>
  );
}

export default function App({ onLogout }: AppProps) {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<AppLayout onLogout={onLogout} />}>
          <Route index element={<Navigate to="/generate" replace />} />

          {pages.map(({ path, Component }) => (
            <Route key={path} path={path} element={<Component />} />
          ))}

          <Route path="/login" element={<LoginView />} />
          <Route path="*" element={<NotFoundView />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}
