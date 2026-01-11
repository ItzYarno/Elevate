import { CheckCircle, CloseCircle, InfoCircle, DangerTriangle } from '@solar-icons/react';
import { useToastContext } from '../../../Context/ToastContext';

interface ToastItemProps {
  id: string;
  message: string;
  type: 'success' | 'error' | 'warning' | 'info';
  onRemove: (id: string) => void;
}

function ToastItem({ id, message, type, onRemove }: ToastItemProps) {
  // Icon and color mapping
  const iconMap = {
    success: <CheckCircle size={22} className="text-high-green" />,
    error: <CloseCircle size={22} className="text-red-500" />,
    warning: <DangerTriangle size={22} className="text-high-yellow" />,
    info: <InfoCircle size={22} className="text-secondary-foreground" />,
  };
  const borderMap = {
    success: 'border-high-green',
    error: 'border-red-500',
    warning: 'border-high-yellow',
    info: 'border-secondary-background',
  };
  const bgMap = {
    success: 'bg-background/80',
    error: 'bg-background/80',
    warning: 'bg-background/80',
    info: 'bg-background/80',
  };
  const shadowMap = {
    success: 'shadow-green-400/30',
    error: 'shadow-red-400/30',
    warning: 'shadow-yellow-400/30',
    info: 'shadow-secondary-background/30',
  };
  return (
    <div
      className={`animate-fade-in-up flex items-center gap-3 rounded-2xl overflow-hidden w-fit min-w-60 max-w-90 border-2 ${borderMap[type] || 'border-tertiary-background'} ${bgMap[type] || 'bg-background/80'} backdrop-blur-lg shadow-xl ${shadowMap[type] || ''} transition-all duration-300`}
      style={{ boxShadow: '0 8px 32px 0 rgba(0,0,0,0.25)' }}
    >
      <div className="pl-4 pr-1 py-3 flex items-center">
        {iconMap[type] || iconMap.info}
      </div>
      <div className="flex-1 py-3 pr-2">
        <p className="text-base font-medium text-white/90 whitespace-pre-line tracking-wide drop-shadow-sm">
          {message}
        </p>
      </div>
      <button
        className="rounded-full p-1.5 hover:bg-high-green/20 transition-colors flex items-center justify-center mr-3"
        onClick={() => onRemove(id)}
        aria-label="Sluit toast"
        style={{ minWidth: 32, minHeight: 32 }}
      >
        <CloseCircle size={20} className="text-secondary-foreground hover:text-high-green transition-colors" />
      </button>
    </div>
  );
}

export default function ToastContainer() {
  const { toasts, removeToast } = useToastContext();
  return (
    <div className="fixed bottom-8 right-8 z-100 flex flex-col gap-4 pointer-events-none">
      <div className="flex flex-col gap-4 pointer-events-auto">
        {toasts.map((toast) => (
          <ToastItem
            key={toast.id}
            id={toast.id}
            message={toast.message}
            type={toast.type}
            onRemove={removeToast}
          />
        ))}
      </div>
    </div>
  );
}

