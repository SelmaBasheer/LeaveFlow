import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { CalendarDays, Send } from 'lucide-react';

import { getLeaveTypes } from '../api/leaveTypeApi';
import { applyLeave } from '../api/leaveRequestApi';

import Button from '../components/ui/Button';
import LoadingSpinner from '../components/ui/LoadingSpinner';
import ErrorMessage from '../components/ui/ErrorMessage';

const initialForm = {
  leaveTypeId: '',
  startDate: '',
  endDate: '',
  reason: '',
};

const inputClass = `w-full rounded-md border border-slate-300
  bg-white px-3 py-2.5 text-sm text-slate-700
  outline-none focus:border-sky-500 focus:ring-2
  focus:ring-sky-200`;

export default function ApplyLeavePage() {
  const navigate = useNavigate();

  const [form, setForm] = useState(initialForm);
  const [leaveTypes, setLeaveTypes] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [loadError, setLoadError] = useState('');
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;

    async function loadLeaveTypes() {
      try {
        const data = await getLeaveTypes();

        if (active) {
          setLeaveTypes(data);
        }
      } catch (err) {
        if (active) {
          setLoadError(err.response?.data?.detail || 'Unable to load leave types.');
        }
      } finally {
        if (active) {
          setIsLoading(false);
        }
      }
    }

    loadLeaveTypes();

    return () => {
      active = false;
    };
  }, []);

  function handleChange(event) {
    const { name, value } = event.target;

    setForm((previous) => ({
      ...previous,
      [name]: value,
    }));

    setError('');
  }

  const totalDays =
    form.startDate && form.endDate && form.endDate >= form.startDate
      ? (Date.parse(form.endDate) - Date.parse(form.startDate)) / 86400000 + 1
      : 0;

  async function handleSubmit(event) {
    event.preventDefault();

    if (isSubmitting) return;

    setError('');

    if (!form.leaveTypeId || !form.startDate || !form.endDate) {
      setError('Please complete all required fields.');
      return;
    }

    if (form.endDate < form.startDate) {
      setError('End date cannot be earlier than start date.');
      return;
    }

    if (!form.reason.trim()) {
      setError('Please provide a reason for your leave.');
      return;
    }

    try {
      setIsSubmitting(true);

      await applyLeave({
        leaveTypeId: Number(form.leaveTypeId),
        startDate: form.startDate,
        endDate: form.endDate,
        reason: form.reason.trim(),
      });

      navigate('/my-leaves', {
        state: {
          message: 'Leave request submitted successfully.',
        },
      });
    } catch (err) {
      setError(err.response?.data?.detail || 'Unable to submit leave request. Please try again.');
    } finally {
      setIsSubmitting(false);
    }
  }

  if (isLoading) {
    return <LoadingSpinner message="Loading leave types..." />;
  }

  if (loadError) {
    return <ErrorMessage message={loadError} />;
  }

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-semibold text-slate-800">Apply Leave</h1>

        <p className="mt-1 text-sm text-slate-500">
          Submit a new leave request for your manager's approval.
        </p>
      </div>

      <div
        className="max-w-3xl rounded-xl border
        border-slate-200 bg-white p-6 shadow-sm"
      >
        <form onSubmit={handleSubmit} className="space-y-6">
          <ErrorMessage message={error} />

          <fieldset disabled={isSubmitting} className="space-y-6">
            <div>
              <label
                htmlFor="leaveTypeId"
                className="mb-2 block text-sm font-medium text-slate-700"
              >
                Leave Type *
              </label>

              <select
                id="leaveTypeId"
                name="leaveTypeId"
                value={form.leaveTypeId}
                onChange={handleChange}
                className={inputClass}
                required
              >
                <option value="">Select leave type</option>

                {leaveTypes.map((type) => (
                  <option key={type.id} value={type.id}>
                    {type.name}
                  </option>
                ))}
              </select>
            </div>

            <div className="grid gap-4 sm:grid-cols-2">
              <div>
                <label
                  htmlFor="startDate"
                  className="mb-2 block text-sm font-medium text-slate-700"
                >
                  Start Date *
                </label>

                <input
                  id="startDate"
                  type="date"
                  name="startDate"
                  value={form.startDate}
                  onChange={handleChange}
                  className={inputClass}
                  required
                />
              </div>

              <div>
                <label htmlFor="endDate" className="mb-2 block text-sm font-medium text-slate-700">
                  End Date *
                </label>

                <input
                  id="endDate"
                  type="date"
                  name="endDate"
                  value={form.endDate}
                  min={form.startDate || undefined}
                  onChange={handleChange}
                  className={inputClass}
                  required
                />
              </div>
            </div>

            <div
              className="flex items-center gap-3 rounded-lg
              border border-sky-100 bg-sky-50 p-4 text-sky-800"
            >
              <CalendarDays size={22} />

              <div>
                <p className="text-sm font-medium">Total Leave Duration</p>

                <p className="text-xl font-semibold">
                  {totalDays} {totalDays === 1 ? 'day' : 'days'}
                </p>
              </div>
            </div>

            <div>
              <label htmlFor="reason" className="mb-2 block text-sm font-medium text-slate-700">
                Reason *
              </label>

              <textarea
                id="reason"
                name="reason"
                value={form.reason}
                onChange={handleChange}
                placeholder="Enter the reason for your leave..."
                rows={4}
                maxLength={500}
                className={`${inputClass} resize-y`}
                required
              />

              <p className="mt-1 text-right text-xs text-slate-500">
                {form.reason.length}/500 characters
              </p>
            </div>
          </fieldset>

          <div
            className="flex flex-wrap justify-end gap-3
            border-t border-slate-200 pt-5"
          >
            <Button variant="outline" disabled={isSubmitting} onClick={() => navigate('/')}>
              Cancel
            </Button>

            <Button type="submit" disabled={isSubmitting}>
              <Send size={16} />

              {isSubmitting ? 'Submitting...' : 'Submit Request'}
            </Button>
          </div>
        </form>
      </div>
    </div>
  );
}
