import { useState } from 'react';
import { Navigate, useLocation, useNavigate } from 'react-router-dom';
import useAuth from '../hooks/useAuth';

export default function LoginPage() {
    const { isAuthenticated, login } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();

    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');
    const [submitting, setSubmitting] = useState(false);

    if (isAuthenticated && !submitting) {
        return <Navigate to="/" replace />;
    }

    async function handleSubmit(event) {
        event.preventDefault();
        setError('');
        setSubmitting(true);

        try {
            const session = await login(email.trim(), password);
            const target = session.mustChangePassword
                ? '/change-password'
                : (location.state?.from ?? '/');
            navigate(target, { replace: true });
        } catch (err) {
            setError(
                err.response?.status === 401
                    ? 'Email or password is incorrect.'
                    : 'Unable to sign in. Try again.',
            );
        } finally {
            setSubmitting(false);
        }
    }

    return (
        <div className="flex min-h-screen items-center justify-center bg-slate-50 p-6">
            <form
                onSubmit={handleSubmit}
                className="w-full max-w-sm space-y-4 rounded-xl bg-white p-8 shadow"
            >
                <h1 className="text-2xl font-semibold text-slate-900">Sign in to LeaveFlow</h1>

                <label className="block text-sm text-slate-700">
                    Email
                    <input
                        type="email"
                        required
                        autoComplete="username"
                        value={email}
                        onChange={(event) => setEmail(event.target.value)}
                        className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"
                    />
                </label>

                <label className="block text-sm text-slate-700">
                    Password
                    <input
                        type="password"
                        required
                        autoComplete="current-password"
                        value={password}
                        onChange={(event) => setPassword(event.target.value)}
                        className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"
                    />
                </label>

                {error && (
                    <p role="alert" className="text-sm text-red-600">
                        {error}
                    </p>
                )}

                <button
                    type="submit"
                    disabled={submitting}
                    className="w-full rounded-lg bg-sky-700 px-4 py-2 text-white disabled:opacity-60"
                >
                    {submitting ? 'Signing in...' : 'Sign in'}
                </button>
            </form>
        </div>
    );
}