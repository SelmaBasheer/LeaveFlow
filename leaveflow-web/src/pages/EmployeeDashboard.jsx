import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { ClipboardList, Clock, CircleCheck, CircleX, CalendarDays, Plus } from 'lucide-react';

import useAuth from '../hooks/useAuth';
import { getMyLeaveReport } from '../api/reportApi';
import { getMyLeaveRequests } from '../api/leaveRequestApi';

import Button from '../components/ui/Button';
import StatCard from '../components/ui/StatCard';
import StatusBadge from '../components/ui/StatusBadge';
import DataTable from '../components/ui/DataTable';
import LoadingSpinner from '../components/ui/LoadingSpinner';
import ErrorMessage from '../components/ui/ErrorMessage';

import { formatDate } from '../utils/formatDate';

const columns = [
  {
    header: 'Leave Type',
    cell: (row) => <span className="font-medium text-slate-800">{row.leaveTypeName}</span>,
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

export default function EmployeeDashboard() {
  const { user } = useAuth();
  const navigate = useNavigate();

  const [report, setReport] = useState(null);
  const [requests, setRequests] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;

    async function loadDashboard() {
      try {
        const [reportData, requestData] = await Promise.all([
          getMyLeaveReport(),
          getMyLeaveRequests(),
        ]);

        if (active) {
          setReport(reportData);
          setRequests(requestData);
        }
      } catch (err) {
        if (active) {
          setError(err.response?.data?.detail || 'Unable to load dashboard details.');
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

  if (isLoading) {
    return <LoadingSpinner message="Loading dashboard..." />;
  }

  if (error) {
    return <ErrorMessage message={error} />;
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold text-slate-800">Dashboard</h1>

          <p className="mt-1 text-sm text-slate-500">
            Welcome back, {user?.given_name ?? 'Employee'}. Here is your personal leave overview.
          </p>
        </div>

        <Button onClick={() => navigate('/apply-leave')}>
          <Plus size={18} />
          Apply Leave
        </Button>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <StatCard
          title="Total Requests"
          value={report?.totalRequests ?? 0}
          icon={ClipboardList}
          color="sky"
        />

        <StatCard
          title="Pending Requests"
          value={report?.pendingRequests ?? 0}
          icon={Clock}
          color="amber"
        />

        <StatCard
          title="Approved Requests"
          value={report?.approvedRequests ?? 0}
          icon={CircleCheck}
          color="green"
        />

        <StatCard
          title="Rejected Requests"
          value={report?.rejectedRequests ?? 0}
          icon={CircleX}
          color="red"
        />
      </div>

      <StatCard
        title="Total Approved Leave Days"
        value={report?.totalApprovedDays ?? 0}
        icon={CalendarDays}
        color="sky"
        description="Total calendar days of approved leave"
      />

      <section>
        <div className="mb-4 flex items-center justify-between gap-3">
          <h2 className="text-lg font-semibold text-slate-800">Recent Leave Requests</h2>

          <Button variant="outline" size="sm" onClick={() => navigate('/my-leaves')}>
            View All
          </Button>
        </div>

        <DataTable
          columns={columns}
          rows={requests.slice(0, 5)}
          emptyMessage="You haven't submitted any leave requests yet."
        />
      </section>
    </div>
  );
}
