import { useEffect, useState } from 'react';
import { useAuth } from 'react-oidc-context';
import axiosClient from '../../Axios/axiosClient';
import axios from 'axios';

export default function ClimbingLevel() {
  const { user, isAuthenticated } = useAuth();
  const [climbstats, setClimbStats] = useState<ClimbStats | null>(null);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isAuthenticated || !user) {
      setLoading(false);
      setError('Niet ingelogd');
      return;
    }
    axios
      .get('http://localhost:5044/Climbstats', {
        headers: {
          Authorization: `Bearer ${user.access_token}`,
          'Content-Type': 'application/json',
        },
      })
      .then((response) => {
        setClimbStats(response.data);
        setLoading(false);
      })
      .catch((err) => {
        setError(err.message);
        setLoading(false);
      });
  }, [isAuthenticated, user])

  if (loading) return <div>Laden...</div>;
  if (error) return <div>{error}</div>;

  return (
    <div className="bg-secondary-background rounded-lg p-6">
      <h2 className="text-5xl font-bold text-white mb-2">{climbstats?.currentLevel ?? '-'}</h2>
      <p className="text-secondary-foreground text-sm mb-4">Je huidige klimniveau</p>
      <div className="flex items-center gap-2 mb-6">
        <span className="text-low-green text-2xl">↗</span>
        <span className="text-white text-sm">{climbstats?.levelProgress ?? '-'}</span>
      </div>
      <div className="flex gap-6">
        <div>
          <span className="text-white text-2xl font-bold">{climbstats?.routesCompleted ?? '-'}</span>
          <span className="text-secondary-foreground text-sm ml-2">routes afgerond</span>
        </div>
        <div>
          <span className="text-white text-2xl font-bold">{climbstats?.activeProjects ?? '-'}</span>
          <span className="text-secondary-foreground text-sm ml-2">actieve projecten</span>
        </div>
      </div>
    </div>
  );
}
