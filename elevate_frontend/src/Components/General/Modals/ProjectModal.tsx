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
            setAddingAttempt(false);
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
            title='Project Details'
            size='lg'>
            <div className="space-y-5">
                {/* Project info */}
                <div className="bg-tertiary-background p-5 rounded-lg">
                    <div className='flex justify-between items-start mb-3'>
                        <div className="flex-1">
                            <h2 className="text-white font-bold text-xl mb-2">{project.route?.name}</h2>
                            <div className="flex items-center gap-3">
                                <span
                                    className="inline-block px-3 py-1.5 rounded-md text-sm font-semibold text-white shadow-sm transition-all hover:shadow-md"
                                    style={{ backgroundColor: project.route?.grade?.color || '#6b7280' }}
                                >
                                    {project.route?.grade?.name || 'Grade niet gevonden'}
                                </span>
                                <span className="text-secondary-foreground text-sm">
                                    {project.route?.climbLocation?.name}
                                </span>
                            </div>
                        </div>
                    </div>

                    {/* Route characteristics */}
                    <div className="flex gap-2 flex-wrap">
                        {project.route?.angelType && (
                            <div className="bg-background/40 backdrop-blur-sm px-3 py-1.5 rounded-md transition-all hover:bg-background/60">
                                <span className="text-white text-xs font-medium">{project.route.angelType}</span>
                            </div>
                        )}
                        {project.route?.technicalStyle && (
                            <div className="bg-background/40 backdrop-blur-sm px-3 py-1.5 rounded-md transition-all hover:bg-background/60">
                                <span className="text-white text-xs font-medium">{project.route.technicalStyle}</span>
                            </div>
                        )}
                        {project.route?.movementType && (
                            <div className="bg-background/40 backdrop-blur-sm px-3 py-1.5 rounded-md transition-all hover:bg-background/60">
                                <span className="text-white text-xs font-medium">{project.route.movementType}</span>
                            </div>
                        )}
                    </div>
                </div>

                {/* Attempts section */}
                <div>
                    <div className="flex items-center justify-between mb-3">
                        <h3 className="text-white font-semibold text-lg">
                            Pogingen <span className="text-secondary-foreground text-sm font-normal ml-1">({attempts.length})</span>
                        </h3>
                    </div>
                    
                    {loading ? (
                        <div className="py-6">
                            <LoadingView message="Pogingen laden..." />
                        </div>
                    ) : error ? (
                        <div className="py-4">
                            <ErrorView message={error} />
                        </div>
                    ) : attempts.length === 0 ? (
                        <div className="bg-tertiary-background/30 rounded-lg p-6 text-center">
                            <NoItemsView message="Nog geen pogingen geregistreerd" />
                        </div>
                    ) : (
                        <div className="space-y-2.5 max-h-64 overflow-y-auto pr-2">
                            {attempts.map((attempt, index) => (
                                <div 
                                    key={attempt.id} 
                                    className="bg-tertiary-background/60 p-3.5 rounded-lg hover:bg-tertiary-background transition-all duration-150"
                                >
                                    <div className="flex justify-between items-center mb-1.5">
                                        <span className="text-white font-medium text-sm">
                                            Poging {index + 1}
                                        </span>
                                        <span className="text-secondary-foreground text-xs">
                                            {attempt.session?.startSession ? new Date(attempt.session.startSession).toLocaleDateString('nl-NL') : ''}
                                        </span>
                                    </div>
                                    <p className="text-secondary-foreground text-sm leading-relaxed">{attempt.results}</p>
                                </div>
                            ))}
                        </div>
                    )}
                    
                    {!addingAttempt && (
                        <button 
                            className="w-full bg-high-green hover:bg-low-green text-white font-semibold py-3 px-4 rounded-lg mt-4 transition-all" 
                            onClick={() => setAddingAttempt(true)}
                        >
                            + Poging toevoegen
                        </button>
                    )}
                </div>

                {addingAttempt && (
                    <div className="bg-tertiary-background/30 p-4 rounded-lg">
                        <h3 className="text-white font-semibold mb-3">Nieuwe poging toevoegen</h3>
                        
                        {submitError && (
                            <div className="mb-3">
                                <ErrorView message={submitError} />
                            </div>
                        )}
                        
                        <div className="space-y-3">
                            <div>
                                <label className="text-secondary-foreground text-sm block mb-1.5">Resultaat</label>
                                <textarea
                                    value={newAttemptResult}
                                    onChange={(e) => setNewAttemptResult(e.target.value)}
                                    placeholder="Beschrijf je poging... bijv. 'Gevallen op move 5, greep was te klein'"
                                    rows={3}
                                    className="w-full bg-background text-white px-3 py-2.5 rounded-lg border border-tertiary-foreground focus:border-high-green focus:outline-none focus:ring-1 focus:ring-high-green/50 transition-all resize-none placeholder-secondary-foreground/50"
                                />
                            </div>
                            
                            <div className="flex gap-2">
                                <button
                                    onClick={handleAddAttempt}
                                    disabled={submitting || !newAttemptResult.trim()}
                                    className="flex-1 bg-high-green hover:bg-low-green disabled:bg-tertiary-foreground text-white font-semibold py-2.5 px-4 rounded-lg transition-all disabled:cursor-not-allowed cursor-pointer shadow-sm hover:shadow-md"
                                >
                                    {submitting ? (
                                        <span className="flex items-center justify-center gap-2">
                                            <svg className="animate-spin h-4 w-4" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
                                                <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
                                                <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                                            </svg>
                                            Toevoegen...
                                        </span>
                                    ) : 'Toevoegen'}
                                </button>
                                <button
                                    onClick={() => {
                                        setAddingAttempt(false);
                                        setNewAttemptResult('');
                                        setSubmitError(null);
                                    }}
                                    className="px-4 py-2.5 bg-secondary-background hover:bg-tertiary-background text-secondary-foreground hover:text-white rounded-lg transition-all font-medium"
                                >
                                    Annuleren
                                </button>
                            </div>
                        </div>
                    </div>
                )}
            </div>
        </Modal>
    )
}

export default ProjectModal