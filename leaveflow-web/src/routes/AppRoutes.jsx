import { Navigate, Route, Routes } from 'react-router-dom';
import ProtectedRoute from './ProtectedRoute';
import DashboardLayout from '../layouts/DashboardLayout';
import DashboardPage from '../pages/DashboardPage';
import LoginPage from '../pages/LoginPage';
import SetPasswordPage from '../pages/SetPasswordPage';
import ChangePasswordPage from '../pages/ChangePasswordPage';
import UnauthorizedPage from '../pages/UnauthorizedPage';
import ApplyLeavePage from '../pages/ApplyLeavePage';
import MyLeavesPage from '../pages/MyLeavesPage';
import TeamLeavesPage from '../pages/TeamLeavesPage';
import TeamMembersPage from '../pages/TeamMembersPage';
import ReportsPage from '../pages/ReportsPage';
import PeoplePage from '../pages/PeoplePage';
import CalendarPage from '../pages/CalendarPage';
import { ROLES } from '../constants/roles';

export default function AppRoutes() {
    return (
        <Routes>
            <Route path="login" element={<LoginPage />} />
            <Route path="set-password" element={<SetPasswordPage />} />

            <Route element={<ProtectedRoute />}>
                <Route path="change-password" element={<ChangePasswordPage />} />

                <Route element={<DashboardLayout />}>
                    <Route index element={<DashboardPage />} />

                    <Route
                        element={<ProtectedRoute allowedRoles={[ROLES.EMPLOYEE, ROLES.MANAGER]} />}
                    >
                        <Route path="apply-leave" element={<ApplyLeavePage />} />
                        <Route path="my-leaves" element={<MyLeavesPage />} />
                    </Route>

                    <Route element={<ProtectedRoute allowedRoles={[ROLES.MANAGER, ROLES.ADMIN]} />}>
                        <Route path="team-leaves" element={<TeamLeavesPage />} />
                    </Route>

                    <Route element={<ProtectedRoute allowedRoles={[ROLES.MANAGER]} />}>
                        <Route path="team-members" element={<TeamMembersPage />} />
                    </Route>

                    <Route element={<ProtectedRoute allowedRoles={[ROLES.ADMIN]} />}>
                        <Route path="people" element={<PeoplePage />} />
                    </Route>

                    <Route path="reports" element={<ReportsPage />} />
                    <Route path="calendar" element={<CalendarPage />} />
                </Route>

                <Route path="unauthorized" element={<UnauthorizedPage />} />
            </Route>

            <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
    );
}