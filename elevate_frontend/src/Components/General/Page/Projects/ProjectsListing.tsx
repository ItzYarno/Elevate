import { useState, useEffect } from 'react';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import ProjectModal from '../../Modals/ProjectModal';
import ProjectsBox from './ProjectsBox';
import LoadingView from '../../../Layouts/Feedbacks/LoadingView';
import ErrorView from '../../../Layouts/Feedbacks/ErrorView';
import NoItemsView from '../../../Layouts/Feedbacks/NoItemsView';
import { API_BASE_URL } from '../../../../utils/api';

interface ProjectsListingProps {
    location: ClimbLocation;
    refreshTrigger?: number;
    onAttemptAdded?: () => void;
}

const ProjectsListing = ({ location, refreshTrigger = 0, onAttemptAdded }: ProjectsListingProps) => {
    const { user } = useAuth();
    const [isProductModalOpen, setIsProductModalOpen] = useState<boolean>(false);
    const [project, setProduct] = useState<Project>();
    const [projects, setProjects] = useState<Project[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchProjectsByLocation = async () => {
            if (!user) return;
            setLoading(true);
            setError(null);
            try {
                const response = await axios.get<Project[]>(
                    import.meta.env.VITE_BASEURL_API+`/project/location/${location.id}`,
                    {
                        headers: {
                            'Authorization': `Bearer ${user.access_token}`,
                            'Content-Type': 'application/json',
                        }
                    }
                );

                setProjects(response.data);
            } catch (err) {
                if (axios.isAxiosError(err)) {
                    if (err.response?.status === 401) {
                        setError('Niet gemachtigd - Gelieve opnieuw in te loggen');
                    } else if (err.response?.status === 403) {
                        setError('Verboden - Je hebt geen toegang tot deze bron');
                    } else {
                        setError(err.response?.data?.message || err.message);
                    }
                } else {
                    setError(err instanceof Error ? err.message : 'Er is een fout opgetreden');
                }
            } finally {
                setLoading(false);
            }
        };

        fetchProjectsByLocation();
    }, [location.id, user, refreshTrigger]);

    const OpenProjectModal = (project: Project) => {
        setProduct(project);
        setIsProductModalOpen(true);
    };

    const activeProjects = projects.filter(project => !project.dateFinished);
    const completedProjects = projects.filter(project => project.dateFinished);

    return (
        <div>
            {loading ? (
                <LoadingView message="Projecten laden..." />
            ) : error ? (
                <ErrorView message={error} />
            ) : (
                projects.length === 0 ? (
                    <NoItemsView message="Geen projecten gevonden voor deze locatie." />
                ) : (
                    <>
                        {activeProjects.length > 0 && (
                            <>
                                <p className="text-xl text-white font-bold mb-4">Actieve projecten</p>
                                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 mb-6   ">
                                    {activeProjects.map((project) => (
                                        <ProjectsBox
                                            key={project.id}
                                            project={project}
                                            onClick={() => OpenProjectModal(project)}
                                        />
                                    ))}
                                </div>
                            </>
                        )}

                        {completedProjects.length > 0 && (
                            <>
                                <p className="text-xl text-white font-bold mb-4">Afgeronde projecten</p>
                                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                                    {completedProjects.map((project) => (
                                        <ProjectsBox
                                            key={project.id}
                                            project={project}
                                            onClick={() => OpenProjectModal(project)}
                                        />
                                    ))}
                                </div>
                            </>
                        )}
                    </>
                )
            )}

            {project && <ProjectModal isOpen={isProductModalOpen} setIsOpen={setIsProductModalOpen} project={project} onAttemptAdded={onAttemptAdded} />}

        </div>
    )
}

export default ProjectsListing