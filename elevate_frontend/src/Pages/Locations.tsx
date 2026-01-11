import axios from 'axios';
import { useEffect, useState } from 'react';
import { useAuth } from 'react-oidc-context';
import LoadingView from '../Components/Layouts/Feedbacks/LoadingView';
import ErrorView from '../Components/Layouts/Feedbacks/ErrorView';
import NoItemsView from '../Components/Layouts/Feedbacks/NoItemsView';
import LocationBox from '../Components/General/Page/Projects/LocationBox';
import { useToast } from '../Hooks/useToast';

import { API_BASE_URL } from '../utils/api';


const Locations = () => {
  const { user, isAuthenticated } = useAuth();
  const toast = useToast();
  const [locations, setLocations] = useState<UserLocation[]>([]);
  const [loadingLocation, setLoadingLocation] = useState(true);
  const [errorLocation, setErrorLocation] = useState<string | null>(null);
  const [activeLocation, setActiveLocation] = useState<UserLocation>();

  useEffect(() => {
    if (!isAuthenticated || !user) {
      setLoadingLocation(false);
      setErrorLocation('Niet ingelogt');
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

  return (
    <div className="p-6">
      <div className="flex flex-row justify-between mb-4">
        <p className="text-3xl text-white font-bold">Mijn kliml locaties</p>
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
              locations.map((location) => (
                <div key={location.id} className="text-white mb-2">
                  <LocationBox location={location} onClick={() => setActiveLocation(location)} isActive={location == activeLocation} />
                </div>
              ))
            )
          )}
        </div>
        <div className='mt-6'>
          {activeLocation && activeLocation.climbLocation ? (
            <div className='flex flex-col'>
              <p className="text-xl text-white font-bold mb-4">Plategrond van {activeLocation.climbLocation.name}</p>
              <img 
                src={activeLocation.climbLocation.url} 
                alt={`Plategrond van ${activeLocation.climbLocation.name}`}
                className='w-full max-w-4xl rounded-lg shadow-lg'
              />
            </div>
          ) : (
            <NoItemsView message="Selecteer een locatie om plategrond te bekijken." />
          )}
        </div>
      </div>
    </div >
  )
}

export default Locations