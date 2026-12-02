import { useEffect, useState } from 'react';
import { Search, Check, X, CircleCheck } from 'lucide-react';

import { getTeamLeaveRequests, approveLeave, rejectLeave } from '../api/leaveRequestApi';

import { LEAVE_STATUS } from '../constants/leaveStatus';
import { formatDate } from '../utils/formatDate';

import Button from '../components/ui/Button';
import DataTable from '../components/ui/DataTable';
import StatusBadge from '../components/ui/StatusBadge';
import LoadingSpinner from '../components/ui/LoadingSpinner';
import ErrorMessage from '../components/ui/ErrorMessage';
import ConfirmDialog from '../components/ui/ConfirmDialog';

const FILTERS = [LEAVE_STATUS.PENDING, 'All', LEAVE_STATUS.APPROVED, LEAVE_STATUS.REJECTED];

export default function TeamLeavesPage() {
  const [requests, setRequests] = useState([]);
  const [filter, setFilter] = useState(LEAVE_STATUS.PENDING);
  const [search, setSearch] = useState('');

  const [isLoading, setIsLoading] = useState(true);
  const [processingId, setProcessingId] = useState(null);
  const [confirmation, setConfirmation] = useState(null);

  const [error, setError] = useState('');
  const [successMessage, setSuccessMessage] = useState('');

  useEffect(() => {
    let active = true;

    async function loadRequests() {
      try {
        const data = await getTeamLeaveRequests();

        if (active) {
          setRequests(data);
        }
      } catch (err) {
        if (active) {
          setError(err.response?.data?.detail || 'Unable to load team leave requests.');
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

  function openConfirmation(request, action) {
    setConfirmation({
      request,
      action,
    });
  }

  function closeConfirmation() {
    if (processingId === null) {
      setConfirmation(null);
    }
  }

  async function handleReview(request, action) {
    if (processingId !== null) return;

    setProcessingId(request.id);
    setError('');
    setSuccessMessage('');

    try {
      if (action === 'approve') {
        await approveLeave(request.id);
      } else {
        await rejectLeave(request.id);
      }

      const updatedStatus = action === 'approve' ? LEAVE_STATUS.APPROVED : LEAVE_STATUS.REJECTED;

      setSuccessMessage(`Leave request ${updatedStatus.toLowerCase()} successfully.`);

      // Update the local state after successful API response.
      setRequests((previous) =>
        previous.map((item) =>
          item.id === request.id
            ? {
                ...item,
                status: updatedStatus,
              }
            : item,
        ),
      );

      // Retrieve the latest details from the backend.
      try {
        const updatedRequests = await getTeamLeaveRequests();
        setRequests(updatedRequests);
      } catch {
        setError('Request reviewed successfully, but unable to refresh the latest details.');
      }
    } catch (err) {
      setError(err.response?.data?.detail || 'Unable to review leave request.');
    } finally {
      setProcessingId(null);
      setConfirmation(null);
    }
  }

  const searchTerm = search.trim().toLowerCase();

  const filteredRequests = requests.filter((request) => {
    const matchesStatus = filter === 'All' || request.status === filter;

    const matchesSearch =
      request.employeeName.toLowerCase().includes(searchTerm) ||
      request.leaveTypeName.toLowerCase().includes(searchTerm) ||
      request.reason.toLowerCase().includes(searchTerm);

    return matchesStatus && matchesSearch;
  });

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
      header: 'Duration',
      cell: (row) => (
        <div className="whitespace-nowrap">
          <p>{formatDate(row.startDate)}</p>

          <p className="text-xs text-slate-500">to {formatDate(row.endDate)}</p>
        </div>
      ),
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
      header: 'Action',
      cell: (row) =>
        row.status === LEAVE_STATUS.PENDING ? (
          <div className="flex flex-wrap gap-2">
            <Button
              variant="success"
              size="sm"
              disabled={processingId !== null}
              onClick={() => openConfirmation(row, 'approve')}
            >
              <Check size={14} />
              Approve
            </Button>

            <Button
              variant="danger"
              size="sm"
              disabled={processingId !== null}
              onClick={() => openConfirmation(row, 'reject')}
            >
              <X size={14} />
              Reject
            </Button>
          </div>
        ) : (
          <span className="text-xs text-slate-500">Reviewed</span>
        ),
    },
  ];

  if (isLoading) {
    return <LoadingSpinner message="Loading team requests..." />;
  }

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-2xl font-semibold text-slate-800">Team Leave Requests</h1>

        <p className="mt-1 text-sm text-slate-500">
          Review and manage leave requests submitted by your team.
        </p>
      </div>

      {/* Error Notification */}
      <ErrorMessage message={error} />

      {/* Success Notification */}
      {successMessage && (
        <div
          role="status"
          className="flex items-center gap-3 rounded-lg
            border border-green-200 bg-green-50 p-4
            text-sm text-green-700"
        >
          <CircleCheck size={20} className="shrink-0" />

          <span className="flex-1">{successMessage}</span>

          <button
            type="button"
            aria-label="Dismiss notification"
            onClick={() => setSuccessMessage('')}
          >
            <X size={18} />
          </button>
        </div>
      )}

      {/* Filters and Search */}
      <div className="flex flex-wrap items-center gap-2">
        {FILTERS.map((value) => (
          <button
            key={value}
            type="button"
            aria-pressed={filter === value}
            onClick={() => setFilter(value)}
            className={`rounded-full border px-4 py-1.5
              text-sm transition-colors ${
                filter === value
                  ? 'border-sky-700 bg-sky-700 text-white'
                  : 'border-slate-200 bg-white text-slate-600 hover:bg-slate-100'
              }`}
          >
            {value === LEAVE_STATUS.PENDING ? 'Pending Review' : value}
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
            aria-label="Search team leave requests"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search employee or leave..."
            className="h-10 w-full rounded-md border
              border-slate-300 bg-white pl-9 pr-3 text-sm
              outline-none focus:ring-2 focus:ring-sky-200"
          />
        </div>
      </div>

      {/* Leave Requests Table */}
      <DataTable
        columns={columns}
        rows={filteredRequests}
        emptyMessage="No matching team leave requests."
      />

      <p className="text-sm text-slate-500">
        Showing {filteredRequests.length} of {requests.length} requests
      </p>

      {/* Approval and Rejection Confirmation Modal */}
      <ConfirmDialog
        isOpen={confirmation !== null}
        title={
          confirmation?.action === 'approve' ? 'Approve Leave Request' : 'Reject Leave Request'
        }
        description={`Please confirm that you want to ${
          confirmation?.action ?? ''
        } this leave request.`}
        confirmLabel={confirmation?.action === 'approve' ? 'Approve Request' : 'Reject Request'}
        variant={confirmation?.action === 'approve' ? 'success' : 'danger'}
        isProcessing={processingId !== null}
        onCancel={closeConfirmation}
        onConfirm={() => {
          if (confirmation) {
            handleReview(confirmation.request, confirmation.action);
          }
        }}
      >
        {confirmation && (
          <div className="space-y-3 text-sm">
            <div className="flex justify-between gap-3">
              <span className="text-slate-500">Employee</span>

              <span className="font-medium text-slate-800">
                {confirmation.request.employeeName}
              </span>
            </div>

            <div className="flex justify-between gap-3">
              <span className="text-slate-500">Leave Type</span>

              <span className="font-medium text-slate-800">
                {confirmation.request.leaveTypeName}
              </span>
            </div>

            <div className="flex justify-between gap-3">
              <span className="text-slate-500">Start Date</span>

              <span className="font-medium text-slate-800">
                {formatDate(confirmation.request.startDate)}
              </span>
            </div>

            <div className="flex justify-between gap-3">
              <span className="text-slate-500">End Date</span>

              <span className="font-medium text-slate-800">
                {formatDate(confirmation.request.endDate)}
              </span>
            </div>

            <div className="flex justify-between gap-3">
              <span className="text-slate-500">Total Days</span>

              <span className="font-medium text-slate-800">
                {confirmation.request.totalDays}{' '}
                {confirmation.request.totalDays === 1 ? 'day' : 'days'}
              </span>
            </div>

            <div className="border-t border-slate-200 pt-3">
              <p className="text-slate-500">Reason</p>

              <p className="mt-1 break-words font-medium text-slate-800">
                {confirmation.request.reason}
              </p>
            </div>
          </div>
        )}
      </ConfirmDialog>
    </div>
  );
}
