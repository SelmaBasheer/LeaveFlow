import {
  LayoutDashboard,
  CalendarPlus,
  ClipboardList,
  Users,
  CalendarCheck,
  ChartNoAxesCombined,
  UserPlus,
} from 'lucide-react';

import { ROLES } from './roles';

export const NAVIGATION_ITEMS = [
  {
    label: 'Dashboard',
    path: '/',
    icon: LayoutDashboard,
  },
  {
    label: 'Apply Leave',
    path: '/apply-leave',
    icon: CalendarPlus,
    roles: [ROLES.EMPLOYEE],
  },
  {
    label: 'My Leaves',
    path: '/my-leaves',
    icon: ClipboardList,
    roles: [ROLES.EMPLOYEE],
  },
  {
    label: 'Team Requests',
    path: '/team-leaves',
    icon: CalendarCheck,
    roles: [ROLES.MANAGER],
  },
  {
    label: 'Team Members',
    path: '/team-members',
    icon: Users,
    roles: [ROLES.MANAGER],
  },
  {
    label: 'Reports',
    path: '/reports',
    icon: ChartNoAxesCombined,
    roles: [ROLES.EMPLOYEE, ROLES.MANAGER],
  },
  {
    label: 'People',
    path: '/people',
    icon: UserPlus,
    roles: [ROLES.ADMIN],
  },
];