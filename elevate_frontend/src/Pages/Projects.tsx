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
    const [loadingLocation, setLoadingLocation] = useState(true);
    const [errorLocation, setErrorLocation] = useState<string | null>(null);
    const [loadingRoute, setLoadingRoute] = useState(true);
    const [errorRoute, setErrorRoute] = useState<string | null>(null);

    useEffect(() => {
        const fetchLocations = async () => {
            try {
                const data = await getLocations();
                console.log('Received data:', data);
                setLocations(data);
            } catch (err) {
                console.error('Error fetching locations:', err);
                setErrorLocation(err instanceof Error ? err.message : 'An error occurred');
            } finally {
                setLoadingLocation(false);
            }
        };

        // const fetchRoute = async () => {
        //     try {
        //         const data = wait getRouteFromLocation
        //     }
        // }

        fetchLocations();
    }, []);

    // const HandleLocationChange = (locationId) => {

    // }

    return (
        <div className="p-6 h-full">
            <h1 className="text-2xl text-white font-bold mb-6">Mijn projects</h1>
            <div className=''>
                <p className="text-3xl text-white font-bold mb-6">Mijn zallen </p>
                <div className='flex flex-row gap-2'>
                    {loadingLocation && <div className="text-white">Loading...</div>}
                    {errorLocation && <div className="text-red-500">Error: {errorLocation}</div>}
                    {!loadingLocation && !errorLocation && locations.map((location) => (
                        <div key={location.id} className="text-white mb-2">
                            <LocationBox location={location}/>
                        </div>
                    ))}
                </div>

            </div>
        </div>
    )
}

export default Projects