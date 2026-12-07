import { useEffect, useState } from 'react';
import { getMyLeaveBalances } from '../api/leaveBalanceApi';

export default function LeaveBalanceCards() {
    const [balances, setBalances] = useState([]);
    const [error, setError] = useState('');

    useEffect(() => {
        let active = true;

        async function load() {
            try {
                const data = await getMyLeaveBalances();
                if (active) setBalances(data);
            } catch {
                if (active) setError('Unable to load leave balances.');
            }
        }

        load();

        return () => {
            active = false;
        };
    }, []);

    if (error) {
        return (
            <p role="alert" className="text-sm text-red-600">
                {error}
            </p>
        );
    }

    return (
        <section aria-label="Leave balances" className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
            {balances.map((balance) => (
                <article key={balance.leaveTypeId} className="rounded-xl bg-white p-4 shadow">
                    <h2 className="font-medium text-slate-800">{balance.leaveTypeName}</h2>

                    {balance.entitlement == null ? (
                        <p className="mt-2 text-sm text-slate-600">
                            No yearly limit · {balance.usedDays} days used
                        </p>
                    ) : (
                        <>
                            <p className="mt-2 text-2xl font-semibold text-sky-700">
                                {balance.remainingDays}
                                <span className="ml-1 text-sm font-normal text-slate-500">
                                    of {balance.entitlement} left
                                </span>
                            </p>
                            <p className="text-sm text-slate-500">{balance.usedDays} used this year</p>
                        </>
                    )}

                    {balance.maxConsecutiveDays != null && (
                        <p className="mt-2 text-xs text-slate-500">
                            Up to {balance.maxConsecutiveDays} days in one go
                        </p>
                    )}
                </article>
            ))}
        </section>
    );
}