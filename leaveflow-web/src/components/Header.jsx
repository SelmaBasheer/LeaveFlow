import { Menu } from 'lucide-react';
import useAuth from '../hooks/useAuth';
import { ROLES } from '../constants/roles';

export default function Header({ onMenuClick }) {
  const { user, hasRole } = useAuth();

  const role = hasRole(ROLES.ADMIN) ? 'Admin' : hasRole(ROLES.MANAGER) ? 'Manager' : 'Employee';
  const initials =
    `${user?.firstName?.[0] ?? ''}${user?.lastName?.[0] ?? ''}`.toUpperCase() || 'U';

  return (
    <header
      className="sticky top-0 z-30 flex h-20 items-center
        justify-between border-b border-slate-200
        bg-white px-4 sm:px-6"
    >
      <div className="flex items-center gap-4">
        <button
          onClick={onMenuClick}
          aria-label="Open navigation"
          className="rounded-lg p-2 hover:bg-slate-100 lg:hidden"
        >
          <Menu size={24} />
        </button>

        <div>
          <h2 className="font-semibold text-slate-800">Leave Management</h2>

          <p className="hidden text-xs text-slate-500 sm:block">Manage your leaves efficiently</p>
        </div>
      </div>

      <div className="flex items-center gap-3">
        <div className="hidden text-right sm:block">
          <p className="text-sm font-semibold text-slate-800">
            {user?.firstName} {user?.lastName}
          </p>

          <p className="text-xs text-slate-500">{role}</p>
        </div>

        <div
          className="flex h-10 w-10 items-center justify-center
            rounded-full bg-sky-100 font-semibold text-sky-800"
        >
          {initials}
        </div>
      </div>
    </header>
  );
}
