import { useEffect, useState } from 'react';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import LocationBox from '../Components/General/Projects/LocationBox';
import ProjectsListing from '../Components/General/Projects/ProjectsListing';
import LoadingView from '../Components/Layouts/Feedbacks/LoadingView';
import ErrorView from '../Components/Layouts/Feedbacks/ErrorView';
import NoItemsView from '../Components/Layouts/Feedbacks/NoItemsView';
import AddProjectModal from '../Components/General/Modals/AddProjectModal';

const API_BASE_URL = 'http://localhost:5044';

const Projects = () => {
    const { user, isAuthenticated } = useAuth();
    const [locations, setLocations] = useState<UserLocation[]>([]);
    const [loadingLocation, setLoadingLocation] = useState(true);
    const [errorLocation, setErrorLocation] = useState<string | null>(null);
    const [activeLocation, setActiveLocation] = useState<UserLocation>();
    const [projects, setProjects] = useState<Project[]>([]);
    const [loadingProject, setLoadingProject] = useState(true);
    const [errorProjects, setErrorProjects] = useState<string | null>(null);
    const [isAddProductModalOpen, setIsAddProductModalOpen] = useState<boolean>(false);

    useEffect(() => {
        if (!isAuthenticated || !user) {
            setLoadingLocation(false);
            setErrorLocation('Not authenticated');
            return;
        }

        const fetchLocations = async () => {
            try {
                const response = await axios.get<UserLocation[]>(
                    `${API_BASE_URL}/userlocations`,
                    {
                        headers: {
                            'Authorization': `Bearer ${user.access_token}`,
                            'Content-Type': 'application/json',
                        }
                    }
                );

                setLocations(response.data);
                setErrorLocation(null);

                // Set the active location to the one with main == true
                const mainLocation = response.data.find(l => l.main === true);
                if (mainLocation) {
                    setActiveLocation(mainLocation);
                }
            } catch (err) {
                if (axios.isAxiosError(err)) {
                    if (err.response?.status === 401) {
                        setErrorLocation('Unauthorized - Please log in again');
                    } else if (err.response?.status === 403) {
                        setErrorLocation('Forbidden - You do not have access to this resource');
                    } else {
                        setErrorLocation(err.response?.data?.message || err.message);
                    }
                } else {
                    setErrorLocation(err instanceof Error ? err.message : 'An error occurred');
                }
            } finally {
                setLoadingLocation(false);
            }
        };

        const fetchProjects = async () => {
            try {
                const response = await axios.get<Project[]>(
                    `${API_BASE_URL}/project`,
                    {
                        headers: {
                            'Authorization': `Bearer ${user.access_token}`,
                            'Content-Type': 'application/json',
                        }
                    }
                );

                setProjects(response.data);
                setErrorProjects(null);
            } catch (err) {
                console.error('Error fetching projects:', err);
                if (axios.isAxiosError(err)) {
                    if (err.response?.status === 401) {
                        setErrorLocation('Unauthorized - Please log in again');
                    } else if (err.response?.status === 403) {
                        setErrorLocation('Forbidden - You do not have access to this resource');
                    } else {
                        setErrorProjects(err.response?.data?.message || err.message);
                    }
                } else {
                    setErrorProjects(err instanceof Error ? err.message : 'An error occurred');
                }
            } finally {
                setLoadingProject(false);
            }
        };

        fetchProjects();
        fetchLocations();
    }, [isAuthenticated, user]);

    const handleProjectCreated = async () => {
        if (!isAuthenticated || !user) return;
        
        try {
            const response = await axios.get<Project[]>(
                `${API_BASE_URL}/project`,
                {
                    headers: {
                        'Authorization': `Bearer ${user.access_token}`,
                        'Content-Type': 'application/json',
                    }
                }
            );
            setProjects(response.data);
        } catch (err) {
            console.error('Error refetching projects:', err);
        }
    };

    if (!isAuthenticated) {
        return (
            <div className="p-6 h-full flex items-center justify-center">
                <div className="text-center">
                    <h2 className="text-xl text-white font-bold mb-4">Not Authenticated</h2>
                    <p className="text-gray-300">Please log in to view your projects</p>
                </div>
            </div>
        );
    }

    return (
        <div className="p-6">
            <div className="flex flex-row justify-between mb-4">
                <p className="text-3xl text-white font-bold">Mijn projects</p>
                <button className='bg-red-500 p-3' onClick={() => setIsAddProductModalOpen(true) }>Add project</button>
            </div>

            <div className='m-4'>
                <p className="text-2xl text-white font-bold mb-6">Mijn zallen</p>
                <div className='flex flex-row gap-2'>
                    {loadingLocation ? (
                        <LoadingView message="Loading locations..." />
                    ) : errorLocation ? (
                        <ErrorView message={errorLocation} />
                    ) : (
                        locations.length === 0 ? (
                            <NoItemsView message="Geen locaties gevonden. Voeg je eerste climbing locatie toe!" />
                        ) : (
                            locations.map((location) => (
                                <div key={location.id} className="text-white mb-2">
                                    <LocationBox location={location} onClick={() => setActiveLocation(location)} isActive={location == activeLocation} />
                                </div>
                            ))
                        )
                    )}
                </div>
                <div className='mt-10'>
                    {loadingProject ? (
                        <LoadingView message="Loading projects..." />
                    ) : errorProjects ? (
                        <ErrorView message={errorProjects} />
                    ) : (
                        projects.length === 0 ? (
                            <NoItemsView message="Geen projecten gevonden." />
                        ) : activeLocation && activeLocation.climbLocation ? (
                            <ProjectsListing projects={projects} location={activeLocation.climbLocation} />
                        ) : null
                    )}
                </div>
            </div>

            {<AddProjectModal isOpen={isAddProductModalOpen} setIsOpen={setIsAddProductModalOpen} onProjectCreated={handleProjectCreated}/>}

        </div >

    );
}

export default Projects