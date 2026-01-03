import { useEffect, useState } from 'react';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import LocationBox from '../Components/General/Projects/LocationBox';
import ProjectsListing from '../Components/General/Projects/ProjectsListing';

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

    useEffect(() => {
        // Only fetch if authenticated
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
                console.error('Error fetching locations:', err);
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
            <div className="mb-4">
                <p className="text-3xl text-white font-bold">Mijn projects</p>
            </div>

            <div className='m-4'>
                <p className="text-2xl text-white font-bold mb-6">Mijn zallen</p>
                <div className='flex flex-row gap-2'>
                    {loadingLocation && (
                        <div className="text-white flex items-center gap-2">
                            <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></div>
                            Loading locations...
                        </div>
                    )}

                    {errorLocation && (
                        <div className="bg-red-500/20 border border-red-500 text-red-200 p-4 rounded-lg">
                            <strong>Error:</strong> {errorLocation}
                        </div>
                    )}

                    {!loadingLocation && !errorLocation && locations.length === 0 && (
                        <div className="text-gray-300">
                            Geen locaties gevonden. Voeg je eerste climbing locatie toe!
                        </div>
                    )}

                    {!loadingLocation && !errorLocation && locations.map((location) => (
                        <div key={location.id} className="text-white mb-2">
                            <LocationBox location={location} onClick={() => setActiveLocation(location)} isActive={location == activeLocation} />
                        </div>
                    ))}
                </div>
                <div className='mt-10'>
                    {loadingProject && (
                        <div className="text-white flex items-center gap-2">
                            <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></div>
                            Loading projects...
                        </div>
                    )}

                    {errorProjects && (
                        <div className="bg-red-500/20 border border-red-500 text-red-200 p-4 rounded-lg">
                            <strong>Error:</strong> {errorProjects}
                        </div>
                    )}

                    {!loadingProject && !errorProjects && projects.length === 0 && (
                        <div className="text-gray-300">
                            Geen projecten gevonden.
                        </div>
                    )}

                    {!loadingProject && !errorProjects && projects.length > 0  && activeLocation && activeLocation.climbLocation && (
                        <div>
                            <ProjectsListing projects={projects} location={activeLocation.climbLocation}/>
                        </div>
                    )}


                </div>
            </div>
        </div >
    );
}

export default Projects