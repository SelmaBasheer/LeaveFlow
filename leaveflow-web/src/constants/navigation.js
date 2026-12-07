import {
  LayoutDashboard,
  CalendarPlus,
  ClipboardList,
  Users,
  CalendarCheck,
  CalendarDays,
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
    label: 'Calendar',
    path: '/calendar',
    icon: CalendarDays,
    roles: [ROLES.EMPLOYEE, ROLES.MANAGER, ROLES.ADMIN],
  },
  {
    label: 'Apply Leave',
    path: '/apply-leave',
    icon: CalendarPlus,
    roles: [ROLES.EMPLOYEE, ROLES.MANAGER],
  },
  {
    label: 'My Leaves',
    path: '/my-leaves',
    icon: ClipboardList,
    roles: [ROLES.EMPLOYEE, ROLES.MANAGER],
  },
  {
    label: 'Team Requests',
    path: '/team-leaves',
    icon: CalendarCheck,
    roles: [ROLES.MANAGER, ROLES.ADMIN],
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