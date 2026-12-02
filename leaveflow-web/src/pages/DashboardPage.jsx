import useAuth from '../hooks/useAuth';
import { ROLES } from '../constants/roles';

import EmployeeDashboard from './EmployeeDashboard';
import ManagerDashboard from './ManagerDashboard';

export default function DashboardPage() {
  const { hasRole } = useAuth();

  if (hasRole(ROLES.MANAGER)) {
    return <ManagerDashboard />;
  }

  return <EmployeeDashboard />;
}
