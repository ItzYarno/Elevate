import { useEffect, useState } from 'react';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import type { ClimbLocationResponse } from '../Types';
import LocationBox from '../Components/General/Projects/LocationBox';

const API_BASE_URL = 'http://localhost:5044';

const Projects = () => {
    const { user, isAuthenticated } = useAuth();
    const [locations, setLocations] = useState<ClimbLocationResponse[]>([]);
    const [loadingLocation, setLoadingLocation] = useState(true);
    const [errorLocation, setErrorLocation] = useState<string | null>(null);

    useEffect(() => {
        // Only fetch if authenticated
        if (!isAuthenticated || !user) {
            setLoadingLocation(false);
            setErrorLocation('Not authenticated');
            return;
        }

        const fetchLocations = async () => {
            try {
                // API call with Bearer token
                const response = await axios.get<ClimbLocationResponse[]>(
                    `${API_BASE_URL}/climblocation`,
                    {
                        headers: {
                            'Authorization': `Bearer ${user.access_token}`,
                            'Content-Type': 'application/json',
                        }
                    }
                );
                
                console.log('Received data:', response.data);
                console.log('User ID:', user.profile.sub);
                console.log('User Name:', user.profile.name || user.profile.email);
                
                setLocations(response.data);
                setErrorLocation(null);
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

        fetchLocations();
    }, [isAuthenticated, user]);

    const HandleLocationChange = (locationId) => {
        
    }

    // Show not authenticated message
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
        <div className="p-6 h-full">
            <div className="mb-6">
                <h1 className="text-2xl text-white font-bold mb-2">Mijn projects</h1>
                {user && (
                    <p className="text-gray-300 text-sm">
                        Ingelogd als: {user.profile.name || user.profile.email || user.profile.sub}
                    </p>
                )}
            </div>
            
            <div className=''>
                <p className="text-3xl text-white font-bold mb-6">Mijn zallen</p>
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
                            <LocationBox location={location} onClick={HandleLocationChange}/>
                        </div>
                    ))}
                </div>
            </div>
        </div>
    );
}

export default Projects