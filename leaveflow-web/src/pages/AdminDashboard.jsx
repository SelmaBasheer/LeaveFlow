import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { CalendarCheck, CalendarDays, Clock, UserCheck, UserPlus, Users } from 'lucide-react';

import { getAdminDashboard } from '../api/adminDashboardApi';
import { formatDate } from '../utils/formatDate';

import StatusBadge from '../components/ui/StatusBadge';
import LoadingSpinner from '../components/ui/LoadingSpinner';
import ErrorMessage from '../components/ui/ErrorMessage';

function StatCard({ label, value, icon: Icon }) {
    return (
        <div className="rounded-xl bg-white p-5 shadow">
            <div className="flex items-center justify-between">
                <span className="text-sm text-slate-500">{label}</span>
                <Icon size={20} className="text-sky-700" />
            </div>
            <p className="mt-3 text-3xl font-semibold text-slate-800">{value}</p>
        </div>
    );
}

const QUICK_LINKS = [
    { label: 'Add a person', to: '/people', icon: UserPlus },
    { label: 'Leave calendar', to: '/calendar', icon: CalendarDays },
    { label: 'Approve requests', to: '/team-leaves', icon: CalendarCheck },
];

export default function AdminDashboard() {
    const [data, setData] = useState(null);
    const [error, setError] = useState('');

    useEffect(() => {
        let active = true;

        getAdminDashboard()
            .then((result) => {
                if (active) setData(result);
            })
            .catch((err) => {
                if (active) setError(err.response?.data?.detail ?? 'Unable to load the dashboard.');
            });

        return () => {
            active = false;
        };
    }, []);

    if (error) {
        return <ErrorMessage message={error} />;
    }

    if (!data) {
        return <LoadingSpinner message="Loading dashboard..." />;
    }

    return (
        <div className="space-y-6">
            <div>
                <h1 className="text-2xl font-semibold text-slate-800">Administration</h1>
                <p className="mt-1 text-sm text-slate-500">Overview of people and leave across the company.</p>
            </div>

            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
                <StatCard label="Employees" value={data.totalEmployees} icon={Users} />
                <StatCard label="Managers" value={data.totalManagers} icon={UserCheck} />
                <StatCard label="Waiting for approval" value={data.pendingRequests} icon={Clock} />
                <StatCard label="On leave today" value={data.onLeaveToday} icon={CalendarDays} />
            </div>

            <div className="flex flex-wrap gap-3">
                {QUICK_LINKS.map(({ label, to, icon: Icon }) => (
                    <Link
                        key={to}
                        to={to}
                        className="flex items-center gap-2 rounded-lg border border-slate-200 bg-white px-4 py-2 text-sm text-slate-700 hover:bg-slate-100"
                    >
                        <Icon size={16} />
                        {label}
                    </Link>
                ))}
            </div>

            <section className="rounded-xl bg-white p-6 shadow">
                <h2 className="text-lg font-semibold text-slate-800">Leave in the next 14 days</h2>

                {data.upcoming.length === 0 ? (
                    <p className="mt-3 text-sm text-slate-500">No leave is scheduled in this period.</p>
                ) : (
                    <ul className="mt-4 divide-y divide-slate-100">
                        {data.upcoming.map((item) => (
                            <li
                                key={`${item.employeeId}-${item.startDate}-${item.leaveTypeName}`}
                                className="flex flex-wrap items-center justify-between gap-3 py-3"
                            >
                                <div>
                                    <p className="font-medium text-slate-800">{item.employeeName}</p>
                                    <p className="text-sm text-slate-500">
                                        {item.leaveTypeName} · {formatDate(item.startDate)} – {formatDate(item.endDate)}
                                    </p>
                                </div>
                                <StatusBadge status={item.status} />
                            </li>
                        ))}
                    </ul>
                )}
            </section>
        </div>
    );
}