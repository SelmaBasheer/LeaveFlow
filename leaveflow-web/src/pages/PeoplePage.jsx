import { useEffect, useMemo, useState } from 'react';
import { UserPlus } from 'lucide-react';
import {
    getEmployees,
    registerEmployee,
    resetEmployeePassword,
} from '../api/adminEmployeeApi';

const EMPTY_FORM = {
    firstName: '',
    lastName: '',
    email: '',
    role: 'Employee',
    managerId: '',
};

const INPUT_CLASS = 'mt-1 w-full rounded-lg border border-slate-300 px-3 py-2';

function Field({ label, children }) {
    return (
        <label className="block text-sm text-slate-700">
            {label}
            {children}
        </label>
    );
}

export default function PeoplePage() {
    const [employees, setEmployees] = useState([]);
    const [loading, setLoading] = useState(true);
    const [loadError, setLoadError] = useState('');
    const [reloadKey, setReloadKey] = useState(0);

    const [form, setForm] = useState(EMPTY_FORM);
    const [formError, setFormError] = useState('');
    const [submitting, setSubmitting] = useState(false);

    const [notice, setNotice] = useState('');
    const [actionError, setActionError] = useState('');
    const [pendingResetId, setPendingResetId] = useState(null);

    useEffect(() => {
        let active = true;

        async function load() {
            try {
                const data = await getEmployees();
                if (active) {
                    setEmployees(data);
                    setLoadError('');
                }
            } catch {
                if (active) setLoadError('Unable to load employees.');
            } finally {
                if (active) setLoading(false);
            }
        }

        load();

        return () => {
            active = false;
        };
    }, [reloadKey]);

    const managers = useMemo(
        () => employees.filter((employee) => employee.role === 'Manager'),
        [employees],
    );

    function updateField(name, value) {
        setForm((current) => ({ ...current, [name]: value }));
    }

    async function handleRegister(event) {
        event.preventDefault();
        setFormError('');
        setNotice('');
        setSubmitting(true);

        const name = `${form.firstName.trim()} ${form.lastName.trim()}`;
        const email = form.email.trim();

        try {
            await registerEmployee({
                firstName: form.firstName.trim(),
                lastName: form.lastName.trim(),
                email,
                role: form.role,
                managerId: form.managerId ? Number(form.managerId) : null,
            });

            setNotice(
                `${name} was added. A password link was sent to ${email}. The link is valid for 24 hours.`,
            );
            setForm(EMPTY_FORM);
            setReloadKey((key) => key + 1);
        } catch (err) {
            setFormError(err.response?.data?.detail ?? 'Could not add the person.');
        } finally {
            setSubmitting(false);
        }
    }

    async function handleReset(employee) {
        setPendingResetId(null);
        setActionError('');
        setNotice('');

        try {
            await resetEmployeePassword(employee.id);
            setNotice(`A new password link was sent to ${employee.email}.`);
        } catch {
            setActionError('Could not send the password link.');
        }
    }

    return (
        <div className="space-y-6 p-6">
            <div>
                <h1 className="text-2xl font-semibold text-slate-900">People</h1>
                <p className="text-sm text-slate-600">
                    Add employees and managers, and send their password links.
                </p>
            </div>

            {notice && (
                <div role="status" className="rounded-lg border border-emerald-300 bg-emerald-50 p-4">
                    <p className="text-emerald-900">{notice}</p>
                    <button
                        type="button"
                        onClick={() => setNotice('')}
                        className="mt-2 text-sm text-emerald-900 underline"
                    >
                        Dismiss
                    </button>
                </div>
            )}

            <form
                onSubmit={handleRegister}
                className="grid gap-4 rounded-xl bg-white p-6 shadow md:grid-cols-2"
            >
                <h2 className="flex items-center gap-2 text-lg font-semibold text-slate-900 md:col-span-2">
                    <UserPlus size={20} /> Add a person
                </h2>

                <Field label="First name">
                    <input
                        required
                        value={form.firstName}
                        onChange={(event) => updateField('firstName', event.target.value)}
                        className={INPUT_CLASS}
                    />
                </Field>

                <Field label="Last name">
                    <input
                        required
                        value={form.lastName}
                        onChange={(event) => updateField('lastName', event.target.value)}
                        className={INPUT_CLASS}
                    />
                </Field>

                <Field label="Email">
                    <input
                        type="email"
                        required
                        value={form.email}
                        onChange={(event) => updateField('email', event.target.value)}
                        className={INPUT_CLASS}
                    />
                </Field>

                <Field label="Role">
                    <select
                        value={form.role}
                        onChange={(event) => updateField('role', event.target.value)}
                        className={INPUT_CLASS}
                    >
                        <option value="Employee">Employee</option>
                        <option value="Manager">Manager</option>
                    </select>
                </Field>

                <Field label="Manager">
                    <select
                        value={form.managerId}
                        onChange={(event) => updateField('managerId', event.target.value)}
                        className={INPUT_CLASS}
                    >
                        <option value="">No manager</option>
                        {managers.map((manager) => (
                            <option key={manager.id} value={manager.id}>
                                {manager.firstName} {manager.lastName}
                            </option>
                        ))}
                    </select>
                </Field>

                <div className="flex items-end">
                    <button
                        type="submit"
                        disabled={submitting}
                        className="rounded-lg bg-sky-700 px-4 py-2 text-white disabled:opacity-60"
                    >
                        {submitting ? 'Adding...' : 'Add person'}
                    </button>
                </div>

                {formError && (
                    <p role="alert" className="text-sm text-red-600 md:col-span-2">
                        {formError}
                    </p>
                )}
            </form>

            {loading && <p className="text-slate-500">Loading people...</p>}
            {loadError && (
                <p role="alert" className="text-sm text-red-600">
                    {loadError}
                </p>
            )}
            {actionError && (
                <p role="alert" className="text-sm text-red-600">
                    {actionError}
                </p>
            )}

            {!loading && !loadError && (
                <div className="overflow-x-auto rounded-xl bg-white shadow">
                    <table className="min-w-full text-left text-sm">
                        <thead className="bg-slate-50 text-slate-600">
                            <tr>
                                <th className="px-4 py-3">Name</th>
                                <th className="px-4 py-3">Email</th>
                                <th className="px-4 py-3">Role</th>
                                <th className="px-4 py-3">Manager</th>
                                <th className="px-4 py-3">
                                    <span className="sr-only">Actions</span>
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            {employees.map((employee) => (
                                <tr key={employee.id} className="border-t border-slate-100">
                                    <td className="px-4 py-3">
                                        {employee.firstName} {employee.lastName}
                                    </td>
                                    <td className="px-4 py-3">{employee.email}</td>
                                    <td className="px-4 py-3">{employee.role}</td>
                                    <td className="px-4 py-3">{employee.managerName ?? '—'}</td>
                                    <td className="px-4 py-3 text-right">
                                        {pendingResetId === employee.id ? (
                                            <span className="flex items-center justify-end gap-3">
                                                <span className="text-xs text-slate-600">
                                                    Current password will stop working.
                                                </span>
                                                <button
                                                    type="button"
                                                    onClick={() => handleReset(employee)}
                                                    className="text-red-600 hover:underline"
                                                >
                                                    Confirm
                                                </button>
                                                <button
                                                    type="button"
                                                    onClick={() => setPendingResetId(null)}
                                                    className="text-slate-600 hover:underline"
                                                >
                                                    Cancel
                                                </button>
                                            </span>
                                        ) : (
                                            <button
                                                type="button"
                                                onClick={() => setPendingResetId(employee.id)}
                                                className="text-sky-700 hover:underline"
                                            >
                                                Send new link
                                            </button>
                                        )}
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            )}
        </div>
    );
}