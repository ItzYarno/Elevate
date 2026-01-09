import { type Dispatch, type SetStateAction, useState, useEffect } from 'react'
import Modal from './Modal';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import { getAngelTypeLabel, getTechnicalStyleLabel, getMovementTypeLabel } from '../../../utils/enumHelpers';
import LoadingView from '../../Layouts/Feedbacks/LoadingView';
import ErrorView from '../../Layouts/Feedbacks/ErrorView';
import NoItemsView from '../../Layouts/Feedbacks/NoItemsView';

const API_BASE_URL = 'http://localhost:5044';

interface ProjectModalProps {
    project: Project;
    isOpen: boolean;
    setIsOpen: Dispatch<SetStateAction<boolean>>;
}

const ProjectModal = ({ project, setIsOpen, isOpen }: ProjectModalProps) => {
    const { user } = useAuth();
    const [attempts, setAttempts] = useState<Attempt[]>([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [newAttemptResult, setNewAttemptResult] = useState<string>('');
    const [sessionId, setSessionId] = useState<number>(1);
    const [submitting, setSubmitting] = useState(false);
    const [submitError, setSubmitError] = useState<string | null>(null);
    const [addingAttempt, setAddingAttempt] = useState<boolean>();

    useEffect(() => {
        if (isOpen && project.id) {
            fetchAttempts();
        }
    }, [isOpen, project.id]);

    const fetchAttempts = async () => {
        if (!user?.access_token || !project.id) return;

        setLoading(true);
        setError(null);
        try {
            const response = await axios.get<Attempt[]>(
                `${API_BASE_URL}/attempt`,
                {
                    headers: {
                        'Authorization': `Bearer ${user.access_token}`,
                        'Content-Type': 'application/json',
                    }
                }
            );
            // Filter attempts for this project
            const projectAttempts = response.data.filter(a => a.projectId === project.id);
            setAttempts(projectAttempts);
        } catch (err) {
            if (axios.isAxiosError(err)) {
                setError(err.response?.data?.message || err.message || 'Fout bij ophalen van pogingen');
            } else {
                setError('Er is een onbekende fout opgetreden');
            }
        } finally {
            setLoading(false);
        }
    };

    const handleAddAttempt = async () => {
        if (!user?.access_token || !project.id || !newAttemptResult.trim()) return;

        setSubmitting(true);
        setSubmitError(null);
        try {
            const response = await axios.post<Attempt>(
                `${API_BASE_URL}/attempt`,
                {
                    projectId: project.id,
                    sessionId: sessionId,
                    results: newAttemptResult
                },
                {
                    headers: {
                        'Authorization': `Bearer ${user.access_token}`,
                        'Content-Type': 'application/json',
                    }
                }
            );

            setAttempts([...attempts, response.data]);
            setNewAttemptResult('');
        } catch (err) {
            if (axios.isAxiosError(err)) {
                setSubmitError(err.response?.data?.message || err.message || 'Fout bij toevoegen van poging');
            } else {
                setSubmitError('Er is een onbekende fout opgetreden');
            }
        } finally {
            setSubmitting(false);
        }
    };

    return (
        <Modal
            isOpen={isOpen}
            onClose={() => setIsOpen(false)}
            title='Project bewerken'
            size='lg'>
            <div className="space-y-6">
                {/* Project info */}
                <div>
                    <div className='flex justify-between items-start'>
                        <div>
                            <p className="text-white font-semibold text-lg">{project.route?.name}</p>
                            <span
                                className="inline-block px-3 py-1 rounded-full text-sm font-semibold text-white mt-1"
                                style={{ backgroundColor: project.route?.grade?.color || '#6b7280' }}
                            >
                                {project.route?.grade?.name || 'Grade niet gevonden.'}
                            </span>
                        </div>
                        <p className="text-secondary-foreground text-sm">{project.route?.climbLocation?.name}</p>
                    </div>

                    {/* Route characteristics */}
                    <div className="flex gap-3 mt-3 flex-wrap">
                        <div className="bg-tertiary-background px-3 py-1 rounded-full">
                            <span className="text-secondary-foreground text-xs">{project.route?.angelType}</span>
                        </div>
                        <div className="bg-tertiary-background px-3 py-1 rounded-full">
                            <span className="text-secondary-foreground text-xs">{project.route?.technicalStyle}</span>
                        </div>
                        <div className="bg-tertiary-background px-3 py-1 rounded-full">
                            <span className="text-secondary-foreground text-xs">{project.route?.movementType}</span>
                        </div>
                    </div>
                </div>

                <div>
                    <h3 className="text-white font-semibold mb-3">Pogingen ({attempts.length})</h3>
                    {loading ? (
                        <LoadingView message="Pogingen laden..." />
                    ) : error ? (
                        <ErrorView message={error} />
                    ) : attempts.length === 0 ? (
                        <NoItemsView message="Nog geen pogingen" />
                    ) : (
                        <div className="space-y-2 max-h-48 overflow-y-auto">
                            {attempts.map((attempt, index) => (
                                <div key={attempt.id} className="bg-tertiary-background p-3 rounded-lg">
                                    <div className="flex justify-between items-start">
                                        <span className="text-white text-sm">Poging {index + 1}</span>
                                        <span className="text-secondary-foreground text-xs">
                                            {attempt.session?.startSession ? new Date(attempt.session.startSession).toLocaleDateString() : ''}
                                        </span>
                                    </div>
                                    <p className="text-secondary-foreground text-sm mt-1">{attempt.results}</p>
                                </div>
                            ))}
                        </div>
                    )}
                    <button className="w-full bg-tertiary-background p-3 rounded-lg mt-2 items-center flex justify-between flex-row hover:cursor-pointer border-2 border-transparent hover:border-tertiary-foreground" onClick={() => setAddingAttempt(true)}>
                        <span className="text-white text-sm">+ Poging </span>
                        <span className="text-secondary-foreground text-xs">
                            {new Date().toLocaleDateString()}
                        </span>
                    </button>
                </div>

                {/* Add new attempt */}
                <div className="border-t border-tertiary-foreground pt-4">
                    <h3 className="text-white font-semibold mb-3">Nieuwe poging toevoegen</h3>
                    {submitError && (
                        <div className="mb-3">
                            <ErrorView message={submitError} />
                        </div>
                    )}
                    <div className="space-y-3">
                        <div>
                            <label className="text-secondary-foreground text-sm block mb-1">Resultaat</label>
                            <input
                                type="text"
                                value={newAttemptResult}
                                onChange={(e) => setNewAttemptResult(e.target.value)}
                                placeholder="bijv. Gevallen op move 5, bijna top..."
                                className="w-full bg-tertiary-background text-white px-3 py-2 rounded-lg border border-tertiary-foreground focus:border-secondary-foreground focus:outline-none"
                            />
                        </div>
                        <button
                            onClick={handleAddAttempt}
                            disabled={submitting || !newAttemptResult.trim()}
                            className="w-full bg-icon-brown hover:bg-active-icon-brown disabled:bg-tertiary-foreground text-background font-bold py-2 px-4 rounded-lg transition-colors disabled:cursor-not-allowed cursor-pointer"
                        >
                            {submitting ? 'Toevoegen...' : 'Poging toevoegen'}
                        </button>
                    </div>
                </div>
            </div>
        </Modal>
    )
}

export default ProjectModal