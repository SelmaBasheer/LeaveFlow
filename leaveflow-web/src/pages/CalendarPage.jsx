import { useMemo, useState } from 'react';
import { useEffect } from 'react';
import { ChevronLeft, ChevronRight } from 'lucide-react';

import { getCalendarLeaves } from '../api/calendarApi';
import { LEAVE_STATUS } from '../constants/leaveStatus';
import LoadingSpinner from '../components/ui/LoadingSpinner';
import ErrorMessage from '../components/ui/ErrorMessage';

const WEEKDAYS = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];

const PALETTE = [
    'bg-sky-100 text-sky-800',
    'bg-emerald-100 text-emerald-800',
    'bg-violet-100 text-violet-800',
    'bg-amber-100 text-amber-800',
    'bg-rose-100 text-rose-800',
];

const MAX_CHIPS_PER_DAY = 3;

const pad = (value) => String(value).padStart(2, '0');

const monthKeyOf = (year, month) => `${year}-${pad(month)}`;

const dayKeyOf = (date) =>
    `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;

// Every calendar day a leave covers, as "YYYY-MM-DD" keys.
function dayKeysBetween(startIso, endIso) {
    const keys = [];
    const day = new Date(`${startIso}T00:00:00`);
    const end = new Date(`${endIso}T00:00:00`);

    while (day <= end) {
        keys.push(dayKeyOf(day));
        day.setDate(day.getDate() + 1);
    }

    return keys;
}

const colorFor = (leaveTypeId) => PALETTE[leaveTypeId % PALETTE.length];

export default function CalendarPage() {
    const today = new Date();

    const [cursor, setCursor] = useState({
        year: today.getFullYear(),
        month: today.getMonth() + 1,
    });

    const [result, setResult] = useState(null);

    const monthKey = monthKeyOf(cursor.year, cursor.month);

    useEffect(() => {
        let active = true;

        getCalendarLeaves(cursor.year, cursor.month)
            .then((items) => {
                if (active) setResult({ monthKey, items });
            })
            .catch((err) => {
                if (active) {
                    setResult({
                        monthKey,
                        error: err.response?.data?.detail ?? 'Unable to load the calendar.',
                    });
                }
            });

        return () => {
            active = false;
        };
    }, [cursor.year, cursor.month, monthKey]);

    // Results from an earlier month are ignored, so the grid never shows stale leave.
    const isLoading = result?.monthKey !== monthKey;
    const error = !isLoading ? result.error : '';

    const leaves = useMemo(() => {
        if (isLoading || !result.items) return [];
        return result.items;
    }, [isLoading, result]);

    const leavesByDay = useMemo(() => {
        const map = new Map();

        for (const leave of leaves) {
            for (const key of dayKeysBetween(leave.startDate, leave.endDate)) {
                map.set(key, [...(map.get(key) ?? []), leave]);
            }
        }

        return map;
    }, [leaves]);

    function moveMonth(delta) {
        setCursor(({ year, month }) => {
            const date = new Date(year, month - 1 + delta, 1);
            return { year: date.getFullYear(), month: date.getMonth() + 1 };
        });
    }

    const firstWeekday = new Date(cursor.year, cursor.month - 1, 1).getDay();
    const daysInMonth = new Date(cursor.year, cursor.month, 0).getDate();

    const monthTitle = new Date(cursor.year, cursor.month - 1, 1).toLocaleString('en-US', {
        month: 'long',
        year: 'numeric',
    });

    return (
        <div className="space-y-6">
            <div className="flex flex-wrap items-center justify-between gap-4">
                <div>
                    <h1 className="text-2xl font-semibold text-slate-800">Leave Calendar</h1>
                    <p className="mt-1 text-sm text-slate-500">
                        See who is on leave. Days with two or more people off are highlighted.
                    </p>
                </div>

                <div className="flex items-center gap-3">
                    <button
                        type="button"
                        aria-label="Previous month"
                        onClick={() => moveMonth(-1)}
                        className="rounded-md border border-slate-200 bg-white p-2 hover:bg-slate-100"
                    >
                        <ChevronLeft size={18} />
                    </button>

                    <span className="min-w-40 text-center font-medium text-slate-800">{monthTitle}</span>

                    <button
                        type="button"
                        aria-label="Next month"
                        onClick={() => moveMonth(1)}
                        className="rounded-md border border-slate-200 bg-white p-2 hover:bg-slate-100"
                    >
                        <ChevronRight size={18} />
                    </button>
                </div>
            </div>

            <div className="flex flex-wrap gap-4 text-xs text-slate-600">
                <span className="flex items-center gap-2">
                    <span className="h-3 w-3 rounded bg-sky-200" /> Approved
                </span>
                <span className="flex items-center gap-2">
                    <span className="h-3 w-3 rounded border border-dashed border-slate-500 bg-slate-100" />
                    Pending
                </span>
                <span className="flex items-center gap-2">
                    <span className="h-3 w-3 rounded bg-amber-200" /> Two or more people off
                </span>
            </div>

            {isLoading && <LoadingSpinner message="Loading calendar..." />}
            {!isLoading && error && <ErrorMessage message={error} />}

            {!isLoading && !error && (
                <div className="overflow-x-auto">
                    <div className="grid min-w-[700px] grid-cols-7 gap-2">
                        {WEEKDAYS.map((weekday) => (
                            <div key={weekday} className="pb-1 text-center text-xs font-medium text-slate-500">
                                {weekday}
                            </div>
                        ))}

                        {Array.from({ length: firstWeekday }, (_, index) => (
                            <div key={`blank-${index}`} />
                        ))}

                        {Array.from({ length: daysInMonth }, (_, index) => {
                            const day = index + 1;
                            const key = `${cursor.year}-${pad(cursor.month)}-${pad(day)}`;
                            const dayLeaves = leavesByDay.get(key) ?? [];
                            const peopleOff = new Set(dayLeaves.map((leave) => leave.employeeId)).size;
                            const hasConflict = peopleOff >= 2;
                            const isToday = key === dayKeyOf(today);

                            return (
                                <div
                                    key={key}
                                    className={`min-h-28 rounded-lg border p-2 ${hasConflict ? 'border-amber-400 bg-amber-50' : 'border-slate-200 bg-white'
                                        } ${isToday ? 'ring-2 ring-sky-300' : ''}`}
                                >
                                    <div className="flex items-center justify-between text-sm">
                                        <span className="font-medium text-slate-800">{day}</span>
                                        {hasConflict && (
                                            <span className="text-xs font-semibold text-amber-700">{peopleOff} off</span>
                                        )}
                                    </div>

                                    <ul className="mt-1 space-y-1">
                                        {dayLeaves.slice(0, MAX_CHIPS_PER_DAY).map((leave) => {
                                            const isPending = leave.status === LEAVE_STATUS.PENDING;

                                            return (
                                                <li
                                                    key={`${leave.employeeId}-${leave.leaveTypeId}-${leave.startDate}`}
                                                    title={`${leave.employeeName} · ${leave.leaveTypeName} · ${leave.status}`}
                                                    className={`truncate rounded px-1.5 py-0.5 text-xs ${colorFor(
                                                        leave.leaveTypeId,
                                                    )} ${isPending ? 'border border-dashed border-slate-500 opacity-70' : ''}`}
                                                >
                                                    {leave.employeeName}
                                                </li>
                                            );
                                        })}

                                        {dayLeaves.length > MAX_CHIPS_PER_DAY && (
                                            <li className="text-xs text-slate-500">
                                                +{dayLeaves.length - MAX_CHIPS_PER_DAY} more
                                            </li>
                                        )}
                                    </ul>
                                </div>
                            );
                        })}
                    </div>
                </div>
            )}
        </div>
    );
}