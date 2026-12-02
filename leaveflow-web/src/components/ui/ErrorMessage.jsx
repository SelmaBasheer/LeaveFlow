import { CircleAlert } from 'lucide-react';

export default function ErrorMessage({ message }) {
  if (!message) return null;

  return (
    <div
      role="alert"
      className="flex items-center gap-3 rounded-lg
        border border-red-200 bg-red-50 p-4
        text-sm text-red-700"
    >
      <CircleAlert size={20} className="shrink-0" />
      <span>{message}</span>
    </div>
  );
}
