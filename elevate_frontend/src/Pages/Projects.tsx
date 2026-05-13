import { useEffect, useState } from 'react';
import { useToast } from '../Hooks/useToast';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import LocationBox from '../Components/General/Page/Projects/LocationBox';
import ProjectsListing from '../Components/General/Page/Projects/ProjectsListing';
import LoadingView from '../Components/Layouts/Feedbacks/LoadingView';
import ErrorView from '../Components/Layouts/Feedbacks/ErrorView';
import NoItemsView from '../Components/Layouts/Feedbacks/NoItemsView';
import AddProjectModal from '../Components/General/Modals/AddProjectModal';

const Projects = () => {
    const { user, isAuthenticated } = useAuth();
    const toast = useToast();
    const [locations, setLocations] = useState<UserLocation[]>([]);
    const [loadingLocation, setLoadingLocation] = useState(true);
    const [errorLocation, setErrorLocation] = useState<string | null>(null);
    const [activeLocation, setActiveLocation] = useState<UserLocation>();
    const [isAddProductModalOpen, setIsAddProductModalOpen] = useState<boolean>(false);
    const [projectsRefreshKey, setProjectsRefreshKey] = useState<number>(0);

    useEffect(() => {
        if (!isAuthenticated || !user) {
            setLoadingLocation(false);
            setErrorLocation('Not authenticated');
            return;
        }

        const fetchLocations = async () => {
            try {
                const response = await axios.get<UserLocation[]>(
                    import.meta.env.VITE_BASEURL_API+`/userlocations`,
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
                let msg = '';
                if (axios.isAxiosError(err)) {
                    if (err.response?.status === 401) {
                        msg = 'Unauthorized - Gelieve opnieuw in te loggen';
                    } else if (err.response?.status === 403) {
                        msg = 'Forbidden - Je hebt geen toegang tot deze resource';
                    } else {
                        msg = err.response?.data?.message || err.message;
                    }
                } else {
                    msg = err instanceof Error ? err.message : 'Er is een fout opgetreden';
                }
                setErrorLocation(msg);
                toast.error(msg);
            } finally {
                setLoadingLocation(false);
            }
        };

        fetchLocations();
    }, [isAuthenticated, user]);

    const handleProjectRefresh = () => {
        // Trigger projects refresh by updating the key
        setProjectsRefreshKey(prev => prev + 1);
    };

    if (!isAuthenticated) {
        return (
            <div className="p-6 h-full flex items-center justify-center">
                <div className="text-center">
                    <h2 className="text-xl text-white font-bold mb-4">Niet ingelogd</h2>
                    <p className="text-gray-300">Gelieve in te loggen om je projecten te bekijken</p>
                </div>
            </div>
        );
    }

    return (
        <div className="p-6">
            <div className="flex flex-row justify-between mb-4">
                <p className="text-3xl text-white font-bold">Mijn projects</p>
                <button className='bg-low-green hover:bg-high-green text-background font-bold py-3 px-4 rounded-lg transition-colors' onClick={() => setIsAddProductModalOpen(true)}>Project toevoegen</button>
            </div>

            <div className='m-4'>
                <p className="text-2xl text-white font-bold mb-4">Mijn zallen</p>
                <div className='flex flex-row gap-2'>
                    {loadingLocation ? (
                        <LoadingView message="Locaties laden..." />
                    ) : errorLocation ? (
                        <ErrorView message={errorLocation} />
                    ) : (
                        locations.length === 0 ? (
                            <NoItemsView message="Geen locaties gevonden. Voeg je eerste climbing locatie toe!" />
                        ) : (
                            <>
                                {locations.map((location) => (
                                    <div key={location.id} className="text-white mb-2">
                                        <LocationBox location={location} onClick={() => setActiveLocation(location)} isActive={location == activeLocation} />
                                    </div>
                                ))}

                            </>
                        )
                    )}
                </div>
                <div className='mt-6'>
                    {activeLocation && activeLocation.climbLocation ? (
                        <ProjectsListing key={projectsRefreshKey} location={activeLocation.climbLocation} onAttemptAdded={handleProjectRefresh} />
                    ) : (
                        <NoItemsView message="Selecteer een locatie om projecten te bekijken." />
                    )}
                </div>
            </div>

            {<AddProjectModal isOpen={isAddProductModalOpen} setIsOpen={setIsAddProductModalOpen} onProjectCreated={handleProjectRefresh} />}
        </div >

    );
}

export default Projects