import { useState } from 'react';
import { Eye, EyeOff } from 'lucide-react';

export default function PasswordInput(inputProps) {
    const [visible, setVisible] = useState(false);

    return (
        <div className="relative mt-1">
            <input
                {...inputProps}
                type={visible ? 'text' : 'password'}
                className="w-full rounded-lg border border-slate-300 py-2 pl-3 pr-10"
            />
            <button
                type="button"
                onClick={() => setVisible((current) => !current)}
                aria-label={visible ? 'Hide password' : 'Show password'}
                className="absolute inset-y-0 right-0 flex items-center px-3 text-slate-500 hover:text-slate-700"
            >
                {visible ? <EyeOff size={18} /> : <Eye size={18} />}
            </button>
        </div>
    );
}