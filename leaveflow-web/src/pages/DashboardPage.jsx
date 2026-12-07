import useAuth from '../hooks/useAuth';
import { ROLES } from '../constants/roles';
import EmployeeDashboard from './EmployeeDashboard';
import ManagerDashboard from './ManagerDashboard';
import AdminDashboard from './AdminDashboard';

export default function DashboardPage() {
  const { hasRole } = useAuth();

  if (hasRole(ROLES.ADMIN)) {
    return <AdminDashboard />;
  }

  if (hasRole(ROLES.MANAGER)) {
    return <ManagerDashboard />;
  }

  return <EmployeeDashboard />;
}