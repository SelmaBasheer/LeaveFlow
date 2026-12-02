import { LoaderCircle } from 'lucide-react';

export default function LoadingSpinner({ message = 'Loading...' }) {
  return (
    <div role="status" className="flex items-center justify-center gap-3 py-16">
      <LoaderCircle className="h-6 w-6 animate-spin text-sky-700" />

      <span className="text-sm text-slate-500">{message}</span>
    </div>
  );
}
