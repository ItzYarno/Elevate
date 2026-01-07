import { useEffect, useState } from 'react';
import { useAuth } from 'react-oidc-context';
import axios from 'axios';
import ChooseLocation from '../../Pages/ChooseLocation';
import LoadingView from '../Layouts/Feedbacks/LoadingView';

const API_BASE_URL = 'http://localhost:5044';

interface UserLocation {
  // Add the properties of UserLocation based on your API response
  id?: string;
  // ... other properties
}

interface LocationGuardProps {
  children: React.ReactNode;
}

export function LocationGuard({ children }: LocationGuardProps) {
  const { user } = useAuth();
  const [checkingLocation, setCheckingLocation] = useState(true);
  const [hasLocation, setHasLocation] = useState(false);

  useEffect(() => {
    const checkUserLocation = async () => {
      if (!user?.access_token) {
        setCheckingLocation(false);
        return;
      }

      try {
        const response = await axios.get<UserLocation[]>(
          `${API_BASE_URL}/userlocations`,
          {
            headers: {
              Authorization: `Bearer ${user.access_token}`,
            },
          }
        );
        
        setHasLocation(response.data && response.data.length > 0);
      } catch (error) {
        console.error('Error checking user locations:', error);
        setHasLocation(false);
      } finally {
        setCheckingLocation(false);
      }
    };

    checkUserLocation();
  }, [user?.access_token]);

  if (checkingLocation) {
    return (
      <div className="h-screen w-full flex items-center justify-center bg-background">
        <LoadingView />
      </div>
    );
  }

  if (!hasLocation) {
    return (
      <ChooseLocation onLocationSelected={() => setHasLocation(true)} />
    );
  }

  return <>{children}</>;
}
