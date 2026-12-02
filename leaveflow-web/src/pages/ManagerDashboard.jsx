import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Users,
  ClipboardList,
  Clock,
  CircleCheck,
  CircleX,
  CalendarDays,
  ArrowRight,
} from 'lucide-react';

import useAuth from '../hooks/useAuth';

import { getTeamLeaveReport } from '../api/reportApi';
import { getTeamLeaveRequests } from '../api/leaveRequestApi';

import { LEAVE_STATUS } from '../constants/leaveStatus';
import { formatDate } from '../utils/formatDate';

import Button from '../components/ui/Button';
import StatCard from '../components/ui/StatCard';
import DataTable from '../components/ui/DataTable';
import StatusBadge from '../components/ui/StatusBadge';
import LoadingSpinner from '../components/ui/LoadingSpinner';
import ErrorMessage from '../components/ui/ErrorMessage';

const columns = [
  {
    header: 'Employee',
    cell: (row) => <span className="font-medium text-slate-800">{row.employeeName}</span>,
  },
  {
    header: 'Leave Type',
    cell: (row) => row.leaveTypeName,
  },
  {
    header: 'Start Date',
    cell: (row) => formatDate(row.startDate),
  },
  {
    header: 'End Date',
    cell: (row) => formatDate(row.endDate),
  },
  {
    header: 'Days',
    cell: (row) => row.totalDays,
  },
  {
    header: 'Status',
    cell: (row) => <StatusBadge status={row.status} />,
  },
];

const initialSummary = {
  totalRequests: 0,
  pendingRequests: 0,
  approvedRequests: 0,
  rejectedRequests: 0,
  totalApprovedDays: 0,
};

export default function ManagerDashboard() {
  const { user } = useAuth();
  const navigate = useNavigate();

  const [reports, setReports] = useState([]);
  const [requests, setRequests] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;

    async function loadDashboard() {
      try {
        const [reportData, requestData] = await Promise.all([
          getTeamLeaveReport(),
          getTeamLeaveRequests(),
        ]);

        if (active) {
          setReports(reportData);
          setRequests(requestData);
        }
      } catch (err) {
        if (active) {
          setError(err.response?.data?.detail || 'Unable to load manager dashboard.');
        }
      } finally {
        if (active) {
          setIsLoading(false);
        }
      }
    }

    loadDashboard();

    return () => {
      active = false;
    };
  }, []);

  const summary = reports.reduce(
    (total, report) => ({
      totalRequests: total.totalRequests + report.totalRequests,

      pendingRequests: total.pendingRequests + report.pendingRequests,

      approvedRequests: total.approvedRequests + report.approvedRequests,

      rejectedRequests: total.rejectedRequests + report.rejectedRequests,

      totalApprovedDays: total.totalApprovedDays + report.totalApprovedDays,
    }),
    initialSummary,
  );

  const pendingRequests = requests.filter((request) => request.status === LEAVE_STATUS.PENDING);

  if (isLoading) {
    return <LoadingSpinner message="Loading manager dashboard..." />;
  }

  if (error) {
    return <ErrorMessage message={error} />;
  }

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold text-slate-800">Manager Dashboard</h1>

          <p className="mt-1 text-sm text-slate-500">
            Welcome back, {user?.given_name ?? 'Manager'}. Here is your team's leave overview.
          </p>
        </div>

        <Button onClick={() => navigate('/team-leaves')}>
          Review Requests
          <ArrowRight size={16} />
        </Button>
      </div>

      {/* Team Statistics */}
      <div
        className="grid grid-cols-1 gap-4
        sm:grid-cols-2 xl:grid-cols-3"
      >
        <StatCard title="Total Team Members" value={reports.length} icon={Users} color="sky" />

        <StatCard
          title="Total Leave Requests"
          value={summary.totalRequests}
          icon={ClipboardList}
          color="sky"
        />

        <StatCard
          title="Pending Review"
          value={summary.pendingRequests}
          icon={Clock}
          color="amber"
        />

        <StatCard
          title="Approved Requests"
          value={summary.approvedRequests}
          icon={CircleCheck}
          color="green"
        />

        <StatCard
          title="Rejected Requests"
          value={summary.rejectedRequests}
          icon={CircleX}
          color="red"
        />

        <StatCard
          title="Total Approved Leave Days"
          value={summary.totalApprovedDays}
          icon={CalendarDays}
          color="sky"
        />
      </div>

      {/* Pending Leave Requests */}
      <section className="space-y-4">
        <div
          className="flex flex-wrap items-center
          justify-between gap-3"
        >
          <div>
            <h2 className="text-lg font-semibold text-slate-800">Requests Awaiting Approval</h2>

            <p className="mt-1 text-sm text-slate-500">
              {pendingRequests.length} requests require your attention.
            </p>
          </div>

          <Button variant="outline" size="sm" onClick={() => navigate('/team-leaves')}>
            View All
            <ArrowRight size={14} />
          </Button>
        </div>

        <DataTable
          columns={columns}
          rows={pendingRequests.slice(0, 5)}
          emptyMessage="No leave requests awaiting approval."
        />
      </section>

      {/* Quick Actions */}
      <section className="space-y-4">
        <h2 className="text-lg font-semibold text-slate-800">Quick Actions</h2>

        <div className="grid gap-4 sm:grid-cols-2">
          <button
            type="button"
            onClick={() => navigate('/team-members')}
            className="flex items-center gap-4 rounded-xl
              border border-slate-200 bg-white p-5
              text-left shadow-sm transition-colors
              hover:border-sky-300 hover:bg-sky-50"
          >
            <div className="rounded-lg bg-sky-100 p-3 text-sky-700">
              <Users size={24} />
            </div>

            <div className="flex-1">
              <p className="font-semibold text-slate-800">Team Members</p>

              <p className="text-sm text-slate-500">View your employee directory</p>
            </div>

            <ArrowRight size={18} className="text-slate-400" />
          </button>

          <button
            type="button"
            onClick={() => navigate('/reports')}
            className="flex items-center gap-4 rounded-xl
              border border-slate-200 bg-white p-5
              text-left shadow-sm transition-colors
              hover:border-sky-300 hover:bg-sky-50"
          >
            <div className="rounded-lg bg-sky-100 p-3 text-sky-700">
              <ClipboardList size={24} />
            </div>

            <div className="flex-1">
              <p className="font-semibold text-slate-800">Leave Reports</p>

              <p className="text-sm text-slate-500">View team leave statistics</p>
            </div>

            <ArrowRight size={18} className="text-slate-400" />
          </button>
        </div>
      </section>
    </div>
  );
}
