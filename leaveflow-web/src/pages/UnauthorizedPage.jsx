import { ShieldAlert } from 'lucide-react';
import { Link } from 'react-router-dom';

export default function UnauthorizedPage() {
  return (
    <div className="flex min-h-screen items-center justify-center bg-slate-100 p-6">
      <div className="rounded-2xl bg-white p-10 text-center shadow-lg">
        <ShieldAlert className="mx-auto mb-4 h-16 w-16 text-red-500" />

        <h1 className="text-3xl font-bold text-slate-800">Access Denied</h1>

        <p className="mt-3 text-slate-500">You do not have permission to access this page.</p>

        <Link to="/" className="mt-6 inline-block rounded-lg bg-sky-700 px-6 py-3 text-white">
          Back to Dashboard
        </Link>
      </div>
    </div>
  );
}
