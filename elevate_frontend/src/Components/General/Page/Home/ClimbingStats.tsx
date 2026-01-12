import { useEffect, useState } from 'react';
import { useAuth } from 'react-oidc-context';
import axios from 'axios';
import LoadingView from '../../../Layouts/Feedbacks/LoadingView';
import ErrorView from '../../../Layouts/Feedbacks/ErrorView';
import { ArrowRightUp } from '@solar-icons/react';

export default function ClimbingStats() {
  const { user, isAuthenticated } = useAuth();
  const [climbstats, setClimbStats] = useState<ClimbStats>();
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isAuthenticated || !user) {
      setError('Niet ingelogd');
      return;
    }
    
    setLoading(true);
    axios
      .get(import.meta.env.VITE_BASEURL_API+'/Climbstats', {
        headers: {
          Authorization: `Bearer ${user.access_token}`,
          'Content-Type': 'application/json',
        },
      })
      .then((response) => {
        setClimbStats(response.data);
        setError(null);
      })
      .catch((err) => {
        setError(err.message);
      })
      .finally(() => {
        setLoading(false);
      });
  }, [isAuthenticated, user])

  return (
    <div className="bg-secondary-background rounded-lg p-6">
      {loading ? (
        <LoadingView message="Klimstatistieken laden..." />
      ) : error ? (
        <ErrorView message={error} />
      ) : (
        <>
          <h2 className="text-5xl font-bold text-white mb-2">{climbstats?.climbLevel ?? '-'}</h2>
          <p className="text-secondary-foreground text-sm mb-4">Je huidige klimniveau</p>
          <div className="flex items-center gap-2 mb-2">
            <span className="text-low-green text-2xl"><ArrowRightUp/></span>
            <span className="text-white text-sm">{'-'}</span>
          </div>
          <div className="flex gap-6">
            <div>
              <span className="text-white text-2xl font-bold">{climbstats?.completedProjects ?? '-'}</span>
              <span className="text-secondary-foreground text-sm ml-2">routes afgerond</span>
            </div>
            <div>
              <span className="text-white text-2xl font-bold">{climbstats?.activeProjects ?? '-'}</span>
              <span className="text-secondary-foreground text-sm ml-2">actieve projecten</span>
            </div>
          </div>
        </>
      )}
    </div>
  );
}
