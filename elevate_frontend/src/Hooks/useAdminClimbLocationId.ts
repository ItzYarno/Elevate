
import { useEffect, useState } from 'react';
import { useAuth } from 'react-oidc-context';
import axios from 'axios';

export function useAdminClimbLocationId() {
  const { user, isAuthenticated } = useAuth();
  const [climbLocationId, setClimbLocationId] = useState<number | null>(null);

  useEffect(() => {
    if (!isAuthenticated || !user) return;
    axios.get(
      import.meta.env.VITE_BASEURL_API + '/userlocations',
      { headers: { Authorization: `Bearer ${user.access_token}` } }
    ).then(res => {
      const mainLoc = res.data.find((l: any) => l.main && l.climbLocation?.id);
      setClimbLocationId(mainLoc?.climbLocation?.id ?? res.data[0]?.climbLocation?.id ?? null);
    });
  }, [isAuthenticated, user]);

  return climbLocationId;
}
