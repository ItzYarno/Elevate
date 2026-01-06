import axios from "axios";
import { useEffect, useState } from "react";
import { useAuth } from "react-oidc-context";
import LoadingView from "../../../Layouts/Feedbacks/LoadingView";
import ErrorView from "../../../Layouts/Feedbacks/ErrorView";
import NoItemsView from "../../../Layouts/Feedbacks/NoItemsView";
import RecentProjectBox from "./RecentProjectBox";

const API_BASE_URL = 'http://localhost:5044';

export default function CurrentProjects() {
  const { user } = useAuth();
  const [recentprojects, setRecentProjects] = useState<Project[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    fetchRecentProjects();
  }, []);

  const fetchRecentProjects = async () => {
    if (!user?.access_token) return;

    setLoading(true);
    try {
      const response = await axios.get<Project[]>(
        `${API_BASE_URL}/project/user/recent`,
        {
          headers: {
            'Authorization': `Bearer ${user.access_token}`,
            'Content-Type': 'application/json',
          }
        }
      );
      setRecentProjects(response.data);
      setError(null);
    } catch (err) {
      console.error('Error fetching recent projects:', err);
      if (axios.isAxiosError(err)) {
        setError(err.response?.data?.message || err.message);
      } else {
        setError(err instanceof Error ? err.message : 'An error occurred');
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="bg-secondary-background rounded-lg p-6">
      <div className="flex items-center justify-between mb-6">
        <h3 className="text-white text-2xl font-bold flex items-center gap-2">
          Waar je nu aan werkt
        </h3>
        {/* <button className="text-secondary-foreground text-sm hover:text-white">
          Bekijk alles →
        </button> */}
      </div>

      <div className="space-y-2">
        {loading ? (
          <LoadingView message="Loading recent projects..." />
        ) : error ? (
          <ErrorView message={error} />
        ) : (
          recentprojects.length === 0 ? (
            <NoItemsView message="Geen recente projecten gevonden." />
          ) : (
            recentprojects.map((project) => (
              <RecentProjectBox project={project} />
            ))
          )
        )}
      </div>
    </div>
  );
}

