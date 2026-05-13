import { useEffect, useState } from 'react';
import { useAuth } from 'react-oidc-context';
import axios from 'axios';
import ChooseLocation from '../../Pages/ChooseLocation';
import LoadingView from '../Layouts/Feedbacks/LoadingView';

interface UserLocation {
  id?: string;
}

interface LocationGuardProps {
  children: React.ReactNode;
}


export function LocationGuard({ children }: LocationGuardProps) {
  const { user } = useAuth();
  const [checkingLocation, setCheckingLocation] = useState(true);
  const [hasLocation, setHasLocation] = useState(false);

  // Admins hoeven geen locatie te kiezen
  const isAdmin = (() => {
    const roles = user?.profile?.role || user?.profile?.roles || [];
    return Array.isArray(roles) ? roles.includes('admin') : roles === 'admin';
  })();


  useEffect(() => {
    if (isAdmin) {
      setCheckingLocation(false);
      setHasLocation(true);
      return;
    }
    const checkUserLocation = async () => {
      if (!user?.access_token) {
        setCheckingLocation(false);
        return;
      }
      try {
        const response = await axios.get<UserLocation[]>(
          import.meta.env.VITE_BASEURL_API+`/userlocations`,
          {
            headers: {
              Authorization: `Bearer ${user.access_token}`,
            },
          }
        );
        setHasLocation(response.data && response.data.length > 0);
      } catch (error) {
        setHasLocation(false);
      } finally {
        setCheckingLocation(false);
      }
    };
    checkUserLocation();
  }, [user?.access_token, isAdmin]);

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
