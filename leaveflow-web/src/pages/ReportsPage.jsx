import { useEffect, useState } from 'react';
import { ClipboardList, Clock, CircleCheck, CircleX, CalendarDays } from 'lucide-react';

import useAuth from '../hooks/useAuth';
import { ROLES } from '../constants/roles';

import { getMyLeaveReport, getTeamLeaveReport } from '../api/reportApi';

import StatCard from '../components/ui/StatCard';
import DataTable from '../components/ui/DataTable';
import LoadingSpinner from '../components/ui/LoadingSpinner';
import ErrorMessage from '../components/ui/ErrorMessage';

const columns = [
  {
    header: 'Employee',
    cell: (row) => <span className="font-medium text-slate-800">{row.employeeName}</span>,
  },
  {
    header: 'Total Requests',
    cell: (row) => row.totalRequests,
  },
  {
    header: 'Pending',
    cell: (row) => <span className="font-medium text-amber-700">{row.pendingRequests}</span>,
  },
  {
    header: 'Approved',
    cell: (row) => <span className="font-medium text-green-700">{row.approvedRequests}</span>,
  },
  {
    header: 'Rejected',
    cell: (row) => <span className="font-medium text-red-700">{row.rejectedRequests}</span>,
  },
  {
    header: 'Approved Leave Days',
    cell: (row) => <span className="font-semibold text-sky-700">{row.totalApprovedDays}</span>,
  },
];

const initialSummary = {
  totalRequests: 0,
  pendingRequests: 0,
  approvedRequests: 0,
  rejectedRequests: 0,
  totalApprovedDays: 0,
};

export default function ReportsPage() {
  const { hasRole } = useAuth();

  const isManager = hasRole(ROLES.MANAGER);
  const isEmployee = hasRole(ROLES.EMPLOYEE);

  const [view, setView] = useState(isManager ? 'team' : 'personal');

  const [reports, setReports] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;

    async function loadReports() {
      try {
        const data = view === 'team' ? await getTeamLeaveReport() : [await getMyLeaveReport()];

        if (active) {
          setReports(data);
        }
      } catch (err) {
        if (active) {
          setError(err.response?.data?.detail || 'Unable to load leave reports.');
        }
      } finally {
        if (active) {
          setIsLoading(false);
        }
      }
    }

    loadReports();

    return () => {
      active = false;
    };
  }, [view]);

  function changeView(value) {
    if (value === view) return;

    setIsLoading(true);
    setError('');
    setReports([]);
    setView(value);
  }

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

  const statusItems = [
    {
      label: 'Approved',
      count: summary.approvedRequests,
      color: 'bg-green-600',
      textColor: 'text-green-700',
    },
    {
      label: 'Pending',
      count: summary.pendingRequests,
      color: 'bg-amber-500',
      textColor: 'text-amber-700',
    },
    {
      label: 'Rejected',
      count: summary.rejectedRequests,
      color: 'bg-red-600',
      textColor: 'text-red-700',
    },
  ];

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-2xl font-semibold text-slate-800">Leave Reports</h1>

        <p className="mt-1 text-sm text-slate-500">
          View leave statistics and approved leave duration.
        </p>
      </div>

      {/* Report Selection */}
      {isManager && isEmployee && (
        <div className="flex flex-wrap gap-2">
          {[
            { value: 'team', label: 'Team Report' },
            { value: 'personal', label: 'My Report' },
          ].map((item) => (
            <button
              key={item.value}
              type="button"
              aria-pressed={view === item.value}
              onClick={() => changeView(item.value)}
              className={`rounded-md border px-4 py-2
                text-sm font-medium transition-colors ${
                  view === item.value
                    ? 'border-sky-700 bg-sky-700 text-white'
                    : 'border-slate-200 bg-white text-slate-600 hover:bg-slate-100'
                }`}
            >
              {item.label}
            </button>
          ))}
        </div>
      )}

      {isLoading ? (
        <LoadingSpinner message="Loading leave reports..." />
      ) : error ? (
        <ErrorMessage message={error} />
      ) : (
        <>
          {/* Summary Cards */}
          <div
            className="grid grid-cols-1 gap-4
            sm:grid-cols-2 xl:grid-cols-4"
          >
            <StatCard
              title="Total Requests"
              value={summary.totalRequests}
              icon={ClipboardList}
              color="sky"
            />

            <StatCard
              title="Pending Requests"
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
          </div>

          <div className="grid gap-4 lg:grid-cols-2">
            <StatCard
              title="Total Approved Leave Days"
              value={summary.totalApprovedDays}
              icon={CalendarDays}
              color="sky"
              description="Total calendar days of approved leave"
            />

            {/* Status Distribution */}
            <section
              className="rounded-xl border
              border-slate-200 bg-white p-5 shadow-sm"
            >
              <h2 className="font-semibold text-slate-800">Leave Status Distribution</h2>

              <div className="mt-4 space-y-4">
                {statusItems.map((item) => {
                  const percentage =
                    summary.totalRequests === 0
                      ? 0
                      : Math.round((item.count / summary.totalRequests) * 100);

                  return (
                    <div key={item.label}>
                      <div
                        className="mb-1 flex
                        justify-between text-sm"
                      >
                        <span className={item.textColor}>{item.label}</span>

                        <span className="text-slate-600">
                          {item.count} ({percentage}%)
                        </span>
                      </div>

                      <div
                        role="progressbar"
                        aria-label={`${item.label} requests`}
                        aria-valuemin={0}
                        aria-valuemax={100}
                        aria-valuenow={percentage}
                        className="h-2 overflow-hidden
                          rounded-full bg-slate-100"
                      >
                        <div
                          className={`h-full rounded-full
                            ${item.color}`}
                          style={{
                            width: `${percentage}%`,
                          }}
                        />
                      </div>
                    </div>
                  );
                })}
              </div>
            </section>
          </div>

          {/* Detailed Report */}
          <section className="space-y-4">
            <h2 className="text-lg font-semibold text-slate-800">
              {view === 'team' ? 'Employee-wise Leave Report' : 'Personal Leave Report'}
            </h2>

            <DataTable
              columns={columns}
              rows={reports}
              rowKey={(row) => row.employeeId}
              emptyMessage="No leave report data available."
            />
          </section>

          <p className="text-xs text-slate-500">
            Reports include all recorded leave requests. Leave duration is calculated using calendar
            days.
          </p>
        </>
      )}
    </div>
  );
}
