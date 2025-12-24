import { useEffect, useState } from 'react';
import axios from 'axios';
import type { ClimbLocationResponse } from '../Types';
import LocationBox from '../Components/General/Projects/LocationBox';

const API_BASE_URL = 'http://localhost:5044';

const getLocations = async (): Promise<ClimbLocationResponse[]> => {
    const response = await axios.get<ClimbLocationResponse[]>(`${API_BASE_URL}/climblocation`);
    return response.data;
};

const Projects = () => {
    const [locations, setLocations] = useState<ClimbLocationResponse[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchLocations = async () => {
            try {
                const data = await getLocations();
                console.log('Received data:', data);
                setLocations(data);
            } catch (err) {
                console.error('Error fetching locations:', err);
                setError(err instanceof Error ? err.message : 'An error occurred');
            } finally {
                setLoading(false);
            }
        };

        fetchLocations();
    }, []);

    const HandleLocationChange = (locationId) => {
        
    }

    return (
        <div className="p-6 h-full">
            <h1 className="text-2xl text-white font-bold mb-6">Mijn projects</h1>
            <div className=''>
                <p className="text-3xl text-white font-bold mb-6">Mijn Zale </p>
                <div className='flex flex-row gap-2'>
                    {loading && <div className="text-white">Loading...</div>}
                    {error && <div className="text-red-500">Error: {error}</div>}
                    {!loading && !error && locations.map((location) => (
                        <div key={location.id} className="text-white mb-2">
                            <LocationBox location={location} onClick={}/>
                        </div>
                    ))}
                </div>

            </div>
        </div>
    )
}

export default Projects