const colors = {
  sky: 'bg-sky-50 text-sky-700',
  amber: 'bg-amber-50 text-amber-700',
  green: 'bg-green-50 text-green-700',
  red: 'bg-red-50 text-red-700',
  slate: 'bg-slate-100 text-slate-700',
};

export default function StatCard({ title, value, icon: Icon, color = 'sky', description }) {
  return (
    <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="flex items-center justify-between gap-4">
        <div>
          <p className="text-sm font-medium text-slate-500">{title}</p>

          <p className="mt-2 text-3xl font-semibold text-slate-800">{value}</p>
        </div>

        {Icon && (
          <div className={`rounded-xl p-3 ${colors[color] ?? colors.sky}`}>
            <Icon size={24} />
          </div>
        )}
      </div>

      {description && <p className="mt-3 text-xs text-slate-500">{description}</p>}
    </div>
  );
}
