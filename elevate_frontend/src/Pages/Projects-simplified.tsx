import { useEffect, useState } from 'react';
import { useApi } from '../hooks/useApi';
import type { ClimbLocationResponse } from '../Types';
import LocationBox from '../Components/General/Projects/LocationBox';

const Projects = () => {
    const { get, userName, isAuthenticated } = useApi();
    const [locations, setLocations] = useState<ClimbLocationResponse[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if (!isAuthenticated) {
            setLoading(false);
            return;
        }

        const fetchLocations = async () => {
            try {
                const response = await get<ClimbLocationResponse[]>('/climblocation');
                console.log('Received data:', response.data);
                setLocations(response.data);
                setError(null);
            } catch (err: any) {
                console.error('Error fetching locations:', err);
                if (err.response?.status === 401) {
                    setError('Unauthorized - Please log in again');
                } else if (err.response?.status === 403) {
                    setError('Forbidden - You do not have access');
                } else {
                    setError(err.response?.data?.message || err.message || 'An error occurred');
                }
            } finally {
                setLoading(false);
            }
        };

        fetchLocations();
    }, [isAuthenticated, get]);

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
                {userName && (
                    <p className="text-gray-300 text-sm">
                        Ingelogd als: {userName}
                    </p>
                )}
            </div>
            
            <div>
                <p className="text-3xl text-white font-bold mb-6">Mijn zallen</p>
                <div className='flex flex-row gap-2'>
                    {loading && (
                        <div className="text-white flex items-center gap-2">
                            <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></div>
                            Loading locations...
                        </div>
                    )}
                    
                    {error && (
                        <div className="bg-red-500/20 border border-red-500 text-red-200 p-4 rounded-lg">
                            <strong>Error:</strong> {error}
                        </div>
                    )}
                    
                    {!loading && !error && locations.length === 0 && (
                        <div className="text-gray-300">
                            Geen locaties gevonden. Voeg je eerste climbing locatie toe!
                        </div>
                    )}
                    
                    {!loading && !error && locations.map((location) => (
                        <div key={location.id} className="text-white mb-2">
                            <LocationBox location={location}/>
                        </div>
                    ))}
                </div>
            </div>
        </div>
    );
}

export default Projects;
