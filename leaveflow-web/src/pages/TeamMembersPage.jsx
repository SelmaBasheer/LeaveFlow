import { useEffect, useState } from 'react';
import { Search, Users } from 'lucide-react';

import { getTeamMembers } from '../api/employeeApi';

import DataTable from '../components/ui/DataTable';
import StatCard from '../components/ui/StatCard';
import LoadingSpinner from '../components/ui/LoadingSpinner';
import ErrorMessage from '../components/ui/ErrorMessage';

const columns = [
  {
    header: 'Employee',
    cell: (row) => (
      <div className="flex items-center gap-3">
        <div
          className="flex h-10 w-10 shrink-0 items-center
            justify-center rounded-full bg-sky-100
            text-sm font-semibold text-sky-700"
        >
          {row.firstName?.charAt(0)}
          {row.lastName?.charAt(0)}
        </div>

        <span className="font-medium text-slate-800">
          {row.firstName} {row.lastName}
        </span>
      </div>
    ),
  },
  {
    header: 'Employee ID',
    cell: (row) => `EMP-${String(row.id).padStart(3, '0')}`,
  },
  {
    header: 'Email',
    cell: (row) => row.email,
  },
];

export default function TeamMembersPage() {
  const [members, setMembers] = useState([]);
  const [search, setSearch] = useState('');
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;

    async function loadTeamMembers() {
      try {
        const data = await getTeamMembers();

        if (active) {
          setMembers(data);
        }
      } catch (err) {
        if (active) {
          setError(err.response?.data?.detail || 'Unable to load team members.');
        }
      } finally {
        if (active) {
          setIsLoading(false);
        }
      }
    }

    loadTeamMembers();

    return () => {
      active = false;
    };
  }, []);

  const searchTerm = search.trim().toLowerCase();

  const filteredMembers = members.filter((member) => {
    const fullName = `${member.firstName} ${member.lastName}`.toLowerCase();

    const employeeId = `EMP-${String(member.id).padStart(3, '0')}`.toLowerCase();

    return (
      fullName.includes(searchTerm) ||
      member.email.toLowerCase().includes(searchTerm) ||
      employeeId.includes(searchTerm)
    );
  });

  if (isLoading) {
    return <LoadingSpinner message="Loading team members..." />;
  }

  if (error) {
    return <ErrorMessage message={error} />;
  }

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-2xl font-semibold text-slate-800">Team Members</h1>

        <p className="mt-1 text-sm text-slate-500">View employees reporting directly to you.</p>
      </div>

      {/* Team Statistics */}
      <div className="max-w-sm">
        <StatCard
          title="Total Team Members"
          value={members.length}
          icon={Users}
          color="sky"
          description="Employees reporting to you"
        />
      </div>

      {/* Search */}
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 className="text-lg font-semibold text-slate-800">Employee Directory</h2>

        <div className="relative w-full sm:w-72">
          <Search
            size={16}
            className="pointer-events-none absolute left-3
              top-3 text-slate-400"
          />

          <input
            type="search"
            aria-label="Search team members"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="Search name, email or ID..."
            className="h-10 w-full rounded-md border
              border-slate-300 bg-white pl-9 pr-3 text-sm
              outline-none focus:ring-2 focus:ring-sky-200"
          />
        </div>
      </div>

      {/* Employee Table */}
      <DataTable
        columns={columns}
        rows={filteredMembers}
        emptyMessage="No matching team members found."
      />

      <p className="text-sm text-slate-500">
        Showing {filteredMembers.length} of {members.length} employees
      </p>
    </div>
  );
}
