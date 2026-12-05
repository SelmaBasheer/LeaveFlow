import useAuth from '../hooks/useAuth';
import { ROLES } from '../constants/roles';
import EmployeeDashboard from './EmployeeDashboard';
import ManagerDashboard from './ManagerDashboard';

export default function DashboardPage() {
  const { hasRole } = useAuth();

  if (hasRole(ROLES.ADMIN)) {
    return (
      <div className="p-6">
        <h2 className="text-xl font-semibold text-slate-900">Administration</h2>
        <p className="mt-2 text-slate-600">
          Manage employee accounts and roles. The People page will be available here.
        </p>
      </div>
    );
  }

  if (hasRole(ROLES.MANAGER)) {
    return <ManagerDashboard />;
  }

  return <EmployeeDashboard />;
}