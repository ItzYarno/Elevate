
import { useEffect, useState } from 'react';
import DeleteConfirmModal from '../Modals/DeleteConfirmModal';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import LoadingView from '../../Layouts/Feedbacks/LoadingView';
import ErrorView from '../../Layouts/Feedbacks/ErrorView';

type Route = {
  id: number;
  name: string;
  grade?: { name: string };
};

type Props = { climbLocationId: number };

const RouteListing = ({ climbLocationId }: Props) => {
  const { user } = useAuth();
  const [routes, setRoutes] = useState<Route[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [deleteId, setDeleteId] = useState<number | null>(null);
  const [deleteLoading, setDeleteLoading] = useState(false);

  const fetchRoutes = () => {
    if (!climbLocationId) return;
    setLoading(true);
    axios.get<Route[]>(
      `${import.meta.env.VITE_BASEURL_API}/route/location/${climbLocationId}`,
      { headers: { Authorization: `Bearer ${user?.access_token}` } }
    )
      .then(res => { setRoutes(res.data); setError(null); })
      .catch(() => setError('Fout bij ophalen van routes'))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    fetchRoutes();
    // eslint-disable-next-line
  }, [climbLocationId, user]);

  const handleDelete = async () => {
    if (!deleteId) return;
    setDeleteLoading(true);
    try {
      await axios.delete(
        `${import.meta.env.VITE_BASEURL_API}/route/${deleteId}`,
        { headers: { Authorization: `Bearer ${user?.access_token}` } }
      );
      setDeleteId(null);
      fetchRoutes();
    } catch {
      setError('Fout bij verwijderen van route');
    } finally {
      setDeleteLoading(false);
    }
  };

  if (loading) return <LoadingView message="Routes laden..." />;
  if (error) return <ErrorView message={error} />;
  if (routes.length === 0) return <div className="text-gray-400">Geen routes gevonden.</div>;

  return (
    <>
      <ul className="divide-y divide-gray-700">
        {routes.map(route => (
          <li key={route.id} className="py-2 text-white flex items-center justify-between">
            <span>
              <span className="font-bold">{route.name}</span> - Grade: {route.grade?.name ?? '-'}
            </span>
            <button
              className="ml-4 bg-red-600 text-white px-3 py-1 rounded hover:bg-red-700"
              onClick={() => setDeleteId(route.id)}
            >
              Delete
            </button>
          </li>
        ))}
      </ul>
      <DeleteConfirmModal
        isOpen={!!deleteId}
        onClose={() => setDeleteId(null)}
        onConfirm={handleDelete}
        loading={deleteLoading}
        title="Route verwijderen?"
      />
    </>
  );
};

export default RouteListing;
