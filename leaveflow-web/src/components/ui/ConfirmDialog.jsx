import { useEffect, useRef } from 'react';
import { CircleCheck, CircleAlert, X } from 'lucide-react';
import Button from './Button';

export default function ConfirmDialog({
  isOpen,
  title,
  description,
  confirmLabel = 'Confirm',
  variant = 'success',
  isProcessing = false,
  onConfirm,
  onCancel,
  children,
}) {
  const dialogRef = useRef(null);
  const isDanger = variant === 'danger';

  useEffect(() => {
    const dialog = dialogRef.current;

    if (isOpen && !dialog.open) {
      dialog.showModal();
    } else if (!isOpen && dialog.open) {
      dialog.close();
    }
  }, [isOpen]);

  const Icon = isDanger ? CircleAlert : CircleCheck;

  return (
    <dialog
      ref={dialogRef}
      aria-labelledby="confirm-dialog-title"
      aria-describedby="confirm-dialog-description"
      onCancel={(event) => {
        event.preventDefault();

        if (!isProcessing) {
          onCancel();
        }
      }}
      className="fixed inset-0 m-auto w-[calc(100%-2rem)]
        max-w-md rounded-xl border border-slate-200
        bg-white p-0 shadow-xl backdrop:bg-slate-900/40"
    >
      <div className="p-6">
        <div className="flex items-start justify-between">
          <div
            className={`rounded-full p-3 ${
              isDanger ? 'bg-red-100 text-red-700' : 'bg-green-100 text-green-700'
            }`}
          >
            <Icon size={26} />
          </div>

          <button
            type="button"
            aria-label="Close dialog"
            disabled={isProcessing}
            onClick={onCancel}
            className="rounded-md p-1 text-slate-400
              hover:bg-slate-100 hover:text-slate-700"
          >
            <X size={20} />
          </button>
        </div>

        <h2 id="confirm-dialog-title" className="mt-4 text-xl font-semibold text-slate-800">
          {title}
        </h2>

        <p id="confirm-dialog-description" className="mt-2 text-sm text-slate-500">
          {description}
        </p>

        {children && <div className="mt-4 rounded-lg bg-slate-50 p-4">{children}</div>}

        <div
          className="mt-6 flex flex-wrap justify-end gap-3
          border-t border-slate-200 pt-4"
        >
          <Button variant="outline" onClick={onCancel} disabled={isProcessing} autoFocus>
            Cancel
          </Button>

          <Button variant={variant} onClick={onConfirm} disabled={isProcessing}>
            {isProcessing ? 'Processing...' : confirmLabel}
          </Button>
        </div>
      </div>
    </dialog>
  );
}
