import { useState, type Dispatch, type SetStateAction } from "react";
import { useToast } from '../../../Hooks/useToast';
import Modal from "./Modal";
import axios from "axios";
import { useAuth } from 'react-oidc-context';
import LoadingView from "../../Layouts/Feedbacks/LoadingView";
import ErrorView from "../../Layouts/Feedbacks/ErrorView";
import { API_BASE_URL } from '../../../utils/api';

interface FinishOldSessionModalProps {
    isOpen: boolean;
    setIsOpen: Dispatch<SetStateAction<boolean>>;
    session: Session | null;
    onSessionFinished?: () => void;
}

const FinishOldSessionModal = ({ isOpen, setIsOpen, session, onSessionFinished }: FinishOldSessionModalProps) => {
    const { user } = useAuth();
    const toast = useToast();
    const [endTime, setEndTime] = useState("");
    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const onModalClose = () => {
        setEndTime("");
        setError(null);
        setIsOpen(false);
    }

    const onSubmitting = async () => {
        if (!session?.startSession || !user || !endTime) {
            setError('Selecteer een eindtijd');
            return;
        }

        const sessionDate = new Date(session.startSession);
        const [hours, minutes] = endTime.split(':');
        const endDateTime = new Date(sessionDate);
        endDateTime.setHours(parseInt(hours), parseInt(minutes), 0, 0);

        if (endDateTime <= sessionDate) {
            setError('Eindtijd moet na de starttijd zijn');
            return;
        }

        if (endDateTime > new Date()) {
            setError('Eindtijd kan niet in de toekomst zijn');
            return;
        }

        setSubmitting(true);
        setError(null);

        try {
            await axios.put(
                `${API_BASE_URL}/session/${session.id}`,
                { ...session, endSession: endDateTime.toISOString(), isActive: false },
                { headers: { 'Authorization': `Bearer ${user.access_token}`, 'Content-Type': 'application/json' } }
            );

            toast.success('Sessie succesvol beëindigd!');
            onSessionFinished?.();
            onModalClose();
        } catch (err) {
            let msg = '';
            if (axios.isAxiosError(err)) {
                msg = err.response?.status === 401 ? 'Unauthorized - Gelieve opnieuw in te loggen' 
                    : err.response?.status === 403 ? 'Forbidden - Je hebt geen toegang' 
                    : err.response?.data?.message || 'Sessie beëindigen mislukt';
            } else {
                msg = 'Er is een fout opgetreden';
            }
            setError(msg);
            toast.error(msg);
        } finally {
            setSubmitting(false);
        }
    }

    const formatDate = (date: string | undefined, format: 'full' | 'time') => {
        if (!date) return '';
        const d = new Date(date);
        return format === 'full' 
            ? d.toLocaleDateString('nl-BE', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' })
            : d.toLocaleTimeString('nl-BE', { hour: '2-digit', minute: '2-digit' });
    };

    return (
        <Modal isOpen={isOpen} onClose={onModalClose} title='Oude sessie afsluiten' size='md'>
            <div className="space-y-6">
                <div className="bg-tertiary-background rounded-lg p-4">
                    <p className="text-secondary-foreground text-sm mb-2">
                        Je hebt een onafgemaakte sessie van een vorige dag:
                    </p>
                    <p className="text-white font-semibold">{formatDate(session?.startSession, 'full')}</p>
                    <p className="text-secondary-foreground text-sm mt-1">
                        Gestart om {formatDate(session?.startSession, 'time')}
                    </p>
                    {session?.climbLocation?.name && (
                        <p className="text-secondary-foreground text-sm">Locatie: {session.climbLocation.name}</p>
                    )}
                </div>

                <div>
                    <label className="block text-sm font-medium text-gray-300 mb-2">
                        Eindtijd van {formatDate(session?.startSession, 'full').split(' ')[0]}
                    </label>
                    <input
                        type="time"
                        value={endTime}
                        onChange={(e) => setEndTime(e.target.value)}
                        className="w-full px-4 py-2 bg-tertiary-background text-white rounded-lg border border-gray-600 focus:border-low-green focus:outline-none"
                        disabled={submitting}
                    />
                    <p className="text-xs text-secondary-foreground mt-1">
                        Moet na {formatDate(session?.startSession, 'time')} zijn
                    </p>
                </div>

                {error && <ErrorView message={error} />}

                <div className="flex justify-end gap-3 pt-4 border-t border-tertiary-background">
                    <button 
                        onClick={onModalClose}
                        disabled={submitting}
                        className="px-4 py-2 text-secondary-foreground hover:text-white transition-colors disabled:opacity-50 rounded-lg"
                    >
                        Annuleren
                    </button>
                    <button 
                        onClick={onSubmitting}
                        disabled={submitting || !endTime}
                        className="px-6 py-2 bg-low-green hover:bg-high-green text-background font-bold rounded-lg transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center gap-2"
                    >
                        {submitting ? <LoadingView /> : 'Sessie afsluiten'}
                    </button>
                </div>
            </div>
        </Modal>
    )
}

export default FinishOldSessionModal;
