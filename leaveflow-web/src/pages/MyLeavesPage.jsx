import { useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { Plus, Search, CircleCheck, X } from 'lucide-react';

import { getMyLeaveRequests } from '../api/leaveRequestApi';
import { LEAVE_STATUS } from '../constants/leaveStatus';
import { formatDate } from '../utils/formatDate';

import Button from '../components/ui/Button';
import DataTable from '../components/ui/DataTable';
import StatusBadge from '../components/ui/StatusBadge';
import LoadingSpinner from '../components/ui/LoadingSpinner';
import ErrorMessage from '../components/ui/ErrorMessage';
import LeaveBalanceCards from '../components/LeaveBalanceCards';

const FILTERS = ['All', LEAVE_STATUS.PENDING, LEAVE_STATUS.APPROVED, LEAVE_STATUS.REJECTED];

const PAGE_SIZE = 5;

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
    header: 'Reason',
    cell: (row) => <p className="max-w-xs break-words">{row.reason}</p>,
  },
  {
    header: 'Status',
    cell: (row) => <StatusBadge status={row.status} />,
  },
  {
    header: 'Applied On',
    cell: (row) => formatDate(row.appliedAt),
  },
  {
    header: 'Reviewed By',
    cell: (row) => row.reviewedByName ?? '—',
  },
];

export default function MyLeavesPage() {
  const navigate = useNavigate();
  const location = useLocation();

  const [requests, setRequests] = useState([]);
  const [filter, setFilter] = useState('All');
  const [search, setSearch] = useState('');
  const [page, setPage] = useState(1);

  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  const [successMessage, setSuccessMessage] = useState(location.state?.message ?? '');

  useEffect(() => {
    let active = true;

    async function loadRequests() {
      try {
        const data = await getMyLeaveRequests();

        if (active) {
          setRequests(data);
        }
      } catch (err) {
        if (active) {
          setError(err.response?.data?.detail || 'Unable to load leave requests.');
        }
      } finally {
        if (active) {
          setIsLoading(false);
        }
      }
    }

    loadRequests();

    return () => {
      active = false;
    };
  }, []);

  function changeFilter(value) {
    setFilter(value);
    setPage(1);
  }

  function changeSearch(value) {
    setSearch(value);
    setPage(1);
  }

  const searchTerm = search.trim().toLowerCase();

  const filteredRequests = requests.filter((request) => {
    const matchesStatus = filter === 'All' || request.status === filter;

    const matchesSearch =
      request.leaveTypeName.toLowerCase().includes(searchTerm) ||
      request.reason.toLowerCase().includes(searchTerm);

    return matchesStatus && matchesSearch;
  });

  const totalPages = Math.max(1, Math.ceil(filteredRequests.length / PAGE_SIZE));

  const startIndex = (page - 1) * PAGE_SIZE;

  const paginatedRequests = filteredRequests.slice(startIndex, startIndex + PAGE_SIZE);

  if (isLoading) {
    return <LoadingSpinner message="Loading leave requests..." />;
  }

  if (error) {
    return <ErrorMessage message={error} />;
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold text-slate-800">My Leaves</h1>

          <p className="mt-1 text-sm text-slate-500">
            View and track your submitted leave requests.
          </p>
        </div>

        <Button onClick={() => navigate('/apply-leave')}>
          <Plus size={18} />
          Apply Leave
        </Button>
      </div>

      <LeaveBalanceCards />

      {successMessage && (
        <div
          role="status"
          className="flex items-center gap-3 rounded-lg
            border border-green-200 bg-green-50 p-4
            text-sm text-green-700"
        >
          <CircleCheck size={20} />

          <span className="flex-1">{successMessage}</span>

          <button aria-label="Dismiss success message" onClick={() => setSuccessMessage('')}>
            <X size={18} />
          </button>
        </div>
      )}

      <div className="flex flex-wrap items-center gap-2">
        {FILTERS.map((value) => (
          <button
            key={value}
            onClick={() => changeFilter(value)}
            aria-pressed={filter === value}
            className={`rounded-full border px-4 py-1.5 text-sm
              transition-colors ${filter === value
                ? 'border-sky-700 bg-sky-700 text-white'
                : 'border-slate-200 bg-white text-slate-600 hover:bg-slate-100'
              }`}
          >
            {value}
          </button>
        ))}

        <div className="relative w-full sm:ml-auto sm:w-64">
          <Search
            size={16}
            className="pointer-events-none absolute left-3
              top-3 text-slate-400"
          />

          <input
            type="search"
            aria-label="Search leave requests"
            value={search}
            onChange={(event) => changeSearch(event.target.value)}
            placeholder="Search leave requests..."
            className="h-10 w-full rounded-md border
              border-slate-300 bg-white pl-9 pr-3 text-sm
              outline-none focus:ring-2 focus:ring-sky-200"
          />
        </div>
      </div>

      <DataTable
        columns={columns}
        rows={paginatedRequests}
        emptyMessage="No leave requests match your search."
      />

      <div className="flex flex-wrap items-center justify-between gap-3">
        <p className="text-sm text-slate-500">
          Showing {filteredRequests.length === 0 ? 0 : startIndex + 1}
          {' – '}
          {Math.min(startIndex + PAGE_SIZE, filteredRequests.length)}
          {' of '}
          {filteredRequests.length} requests
        </p>

        <div className="flex items-center gap-3">
          <Button
            variant="outline"
            size="sm"
            disabled={page === 1}
            onClick={() => setPage((previous) => previous - 1)}
          >
            Previous
          </Button>

          <span className="text-sm text-slate-600">
            {page} / {totalPages}
          </span>

          <Button
            variant="outline"
            size="sm"
            disabled={page >= totalPages}
            onClick={() => setPage((previous) => previous + 1)}
          >
            Next
          </Button>
        </div>
      </div>
    </div>
  );
}
