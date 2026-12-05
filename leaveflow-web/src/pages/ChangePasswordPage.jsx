import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import useAuth from '../hooks/useAuth';

export default function ChangePasswordPage() {
    const { changePassword } = useAuth();
    const navigate = useNavigate();

    const [currentPassword, setCurrentPassword] = useState('');
    const [newPassword, setNewPassword] = useState('');
    const [confirmPassword, setConfirmPassword] = useState('');
    const [error, setError] = useState('');
    const [submitting, setSubmitting] = useState(false);

    async function handleSubmit(event) {
        event.preventDefault();
        setError('');

        if (newPassword !== confirmPassword) {
            setError('The new passwords do not match.');
            return;
        }

        setSubmitting(true);

        try {
            await changePassword(currentPassword, newPassword);
            navigate('/', { replace: true });
        } catch (err) {
            setError(err.response?.data?.detail ?? 'Could not change the password. Try again.');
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
                <h1 className="text-2xl font-semibold text-slate-900">Choose a new password</h1>
                <p className="text-sm text-slate-600">
                    Your password was set by an administrator. Choose your own before continuing.
                </p>

                <label className="block text-sm text-slate-700">
                    Current password
                    <input
                        type="password"
                        required
                        autoComplete="current-password"
                        value={currentPassword}
                        onChange={(event) => setCurrentPassword(event.target.value)}
                        className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"
                    />
                </label>

                <label className="block text-sm text-slate-700">
                    New password
                    <input
                        type="password"
                        required
                        autoComplete="new-password"
                        value={newPassword}
                        onChange={(event) => setNewPassword(event.target.value)}
                        className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2"
                    />
                </label>

                <label className="block text-sm text-slate-700">
                    Confirm new password
                    <input
                        type="password"
                        required
                        autoComplete="new-password"
                        value={confirmPassword}
                        onChange={(event) => setConfirmPassword(event.target.value)}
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
                    {submitting ? 'Saving...' : 'Change password'}
                </button>
            </form>
        </div>
    );
}