import { LEAVE_STATUS } from '../../constants/leaveStatus';

const statusStyles = {
  [LEAVE_STATUS.PENDING]: 'bg-amber-100 text-amber-700',
  [LEAVE_STATUS.APPROVED]: 'bg-green-100 text-green-700',
  [LEAVE_STATUS.REJECTED]: 'bg-red-100 text-red-700',
};

export default function StatusBadge({ status }) {
  return (
    <span
      className={`inline-flex rounded-full px-2.5 py-1
        text-xs font-medium
        ${statusStyles[status] ?? 'bg-slate-100 text-slate-600'}`}
    >
      {status}
    </span>
  );
}
