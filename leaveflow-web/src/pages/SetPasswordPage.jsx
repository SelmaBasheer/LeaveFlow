import { useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { setPassword } from '../api/authApi';
import PasswordInput from '../components/ui/PasswordInput';

const RULES_TEXT =
'At least 8 characters, with an uppercase letter, a lowercase letter, a digit and a symbol.';

export default function SetPasswordPage() {
const [searchParams] = useSearchParams();
const email = searchParams.get('email') ?? '';
const token = searchParams.get('token') ?? '';

const [newPassword, setNewPassword] = useState('');
const [confirmPassword, setConfirmPassword] = useState('');
const [error, setError] = useState('');
const [submitting, setSubmitting] = useState(false);
const [done, setDone] = useState(false);

const linkIsComplete = Boolean(email && token);

async function handleSubmit(event) {
event.preventDefault();
setError('');

if (newPassword !== confirmPassword) {
setError('The passwords do not match.');
return;
}

setSubmitting(true);

try {
await setPassword({ email, token, newPassword });
setDone(true);
} catch (err) {
setError(err.response?.data?.detail ?? 'Could not set your password.');
} finally {
setSubmitting(false);
}
}

if (!linkIsComplete) {
return (
<Shell>
    <p role="alert" className="text-sm text-red-600">
        This link is incomplete. Open the link from your email again.
    </p>
</Shell>
);
}

if (done) {
return (
<Shell>
    <p role="status" className="text-slate-800">
        Your password is set. You can now sign in.
    </p>
    <Link to="/login" className="mt-4 inline-block text-sky-700 underline">
    Go to sign in
    </Link>
</Shell>
);
}

return (
<Shell>
    <h1 className="text-2xl font-semibold text-slate-900">Set your password</h1>
    <p className="mt-1 text-sm text-slate-600">Signing in as {email}</p>

    <form onSubmit={handleSubmit} className="mt-6 space-y-4">
        <label className="block text-sm text-slate-700">
            New password
            <PasswordInput required autoComplete="new-password" value={newPassword} onChange={(event)=>
                setNewPassword(event.target.value)}
                className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"
                />
        </label>

        <label className="block text-sm text-slate-700">
            Confirm password
            <PasswordInput required autoComplete="new-password" value={confirmPassword} onChange={(event)=>
                setConfirmPassword(event.target.value)}
                className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"
                />
        </label>

        <p className="text-xs text-slate-500">{RULES_TEXT}</p>

        {error && (
        <p role="alert" className="text-sm text-red-600">
            {error}
        </p>
        )}

        <button type="submit" disabled={submitting}
            className="w-full rounded-lg bg-sky-700 px-4 py-2 text-white disabled:opacity-60">
            {submitting ? 'Saving...' : 'Set password'}
        </button>
    </form>
</Shell>
);
}

function Shell({ children }) {
return (
<div className="flex min-h-screen items-center justify-center bg-slate-100 p-4">
    <div className="w-full max-w-md rounded-xl bg-white p-8 shadow">{children}</div>
</div>
);
}