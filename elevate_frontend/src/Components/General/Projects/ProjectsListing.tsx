import { useState, useEffect } from 'react';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import ProjectModal from '../Modals/ProjectModal';
import ProjectsBox from './ProjectsBox';
import LoadingView from '../../Layouts/Feedbacks/LoadingView';
import ErrorView from '../../Layouts/Feedbacks/ErrorView';
import NoItemsView from '../../Layouts/Feedbacks/NoItemsView';

const API_BASE_URL = 'http://localhost:5044';

interface ProjectsListingProps {
    location: ClimbLocation;
    refreshTrigger?: number;
}

const ProjectsListing = ({ location, refreshTrigger = 0 }: ProjectsListingProps) => {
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
                    `${API_BASE_URL}/project/location/${location.id}`,
                    {
                        headers: {
                            'Authorization': `Bearer ${user.access_token}`,
                            'Content-Type': 'application/json',
                        }
                    }
                );
                
                setProjects(response.data);
            } catch (err) {
                console.error('Error fetching projects:', err);
                if (axios.isAxiosError(err)) {
                    if (err.response?.status === 401) {
                        setError('Unauthorized - Please log in again');
                    } else if (err.response?.status === 403) {
                        setError('Forbidden - You do not have access to this resource');
                    } else {
                        setError(err.response?.data?.message || err.message);
                    }
                } else {
                    setError(err instanceof Error ? err.message : 'An error occurred');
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
                <LoadingView message="Loading projects..." />
            ) : error ? (
                <ErrorView message={error} />
            ) : (
                projects.length === 0 ? (
                    <NoItemsView message="Geen projecten gevonden voor deze locatie." />
                ) : (
                    <>
                        {activeProjects.length > 0 && (
                            <>
                                <p className="text-xl text-white font-bold mb-4">Active projecten</p>
                                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 mb-8">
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
                                <p className="text-xl text-white font-bold mb-4">Completed projecten</p>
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

            {project && <ProjectModal isOpen={isProductModalOpen} setIsOpen={setIsProductModalOpen} project={project} />}

        </div>
    )
}

export default ProjectsListing