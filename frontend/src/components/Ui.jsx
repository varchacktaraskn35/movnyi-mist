import { AlertCircle, LoaderCircle, CheckCircle2 } from 'lucide-react';

export function Loading({ text = 'Завантаження…' }) {
  return <div className="state-card"><LoaderCircle className="spin" size={22} /><span>{text}</span></div>;
}

export function ErrorState({ message, onRetry }) {
  return (
    <div className="state-card state-error">
      <AlertCircle size={22} />
      <div><strong>Не вдалося виконати запит</strong><p>{message}</p></div>
      {onRetry && <button className="btn btn-secondary" onClick={onRetry}>Спробувати ще</button>}
    </div>
  );
}

export function Success({ text }) {
  return <div className="inline-success"><CheckCircle2 size={18} /> {text}</div>;
}
