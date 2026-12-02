import { CalendarDays, LogOut, X } from 'lucide-react';
import { NavLink } from 'react-router-dom';
import { NAVIGATION_ITEMS } from '../constants/navigation';
import useAuth from '../hooks/useAuth';

export default function Sidebar({ isOpen, onClose }) {
  const { hasRole, logout } = useAuth();

  const visibleItems = NAVIGATION_ITEMS.filter(
    (item) => !item.roles || item.roles.some((role) => hasRole(role)),
  );

  return (
    <>
      {isOpen && (
        <button
          type="button"
          aria-label="Close navigation"
          onClick={onClose}
          className="fixed inset-0 z-40 bg-black/50 lg:hidden"
        />
      )}

      <aside
        className={`fixed inset-y-0 left-0 z-50 flex w-64
          flex-col bg-slate-700 text-white transition-transform
          lg:translate-x-0
          ${isOpen ? 'translate-x-0' : '-translate-x-full'}`}
      >
        <div className="flex h-20 items-center justify-between px-6">
          <div className="flex items-center gap-3">
            <div className="rounded-xl bg-sky-700 p-2">
              <CalendarDays size={24} />
            </div>

            <div>
              <h1 className="text-xl font-bold">LeaveFlow</h1>
              <p className="text-xs text-slate-400">Leave Management</p>
            </div>
          </div>

          <button onClick={onClose} aria-label="Close sidebar" className="lg:hidden">
            <X size={22} />
          </button>
        </div>

        <nav aria-label="Main navigation" className="flex-1 space-y-2 overflow-y-auto px-4 py-6">
          {visibleItems.map((item) => {
            const Icon = item.icon;

            return (
              <NavLink
                key={item.path}
                to={item.path}
                end={item.path === '/'}
                onClick={onClose}
                className={({ isActive }) =>
                  `flex items-center gap-3 rounded-lg px-4 py-3
                  text-sm font-medium transition-colors
                  ${isActive ? 'bg-sky-700 text-white' : 'text-slate-300 hover:bg-slate-800'}`
                }
              >
                <Icon size={20} />
                {item.label}
              </NavLink>
            );
          })}
        </nav>

        <div className="border-t border-slate-800 p-4">
          <button
            onClick={logout}
            className="flex w-full items-center gap-3 rounded-lg
              px-4 py-3 text-sm text-slate-300
              hover:bg-slate-800 hover:text-white"
          >
            <LogOut size={20} />
            Sign Out
          </button>
        </div>
      </aside>
    </>
  );
}
