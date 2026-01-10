import MonthlySession from "../Components/General/Page/Home/MonthlySession";
import CurrentProjects from "../Components/General/Page/Home/CurrentProjects";
import StartSessionModal from "../Components/General/Modals/StartSessionModal";
import LoadingView from "../Components/Layouts/Feedbacks/LoadingView";
import ErrorView from "../Components/Layouts/Feedbacks/ErrorView";
import { useState } from "react";
import axios from "axios";
import { useAuth } from "react-oidc-context";
import ClimbingStats from "../Components/General/Page/Home/ClimbingStats";
import EventBox from "../Components/General/Page/Home/EventBox";
import EventListing from "../Components/General/Page/Home/EventListing";

const API_BASE_URL = 'http://localhost:5044';

export default function Home() {
  const { user } = useAuth();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [sessionActive, setSessionActive] = useState<Session | null>();
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [sessionRefreshKey, setSessionRefreshKey] = useState(0);

  const onSessionCreated = (session: Session) => {
    setSessionActive(session);
    setSessionRefreshKey(prev => prev + 1);
  }

  const SessionHandler = async () => {
    if (!user)
      return;
    if (sessionActive) {
      setLoading(true);
      setError(null);
      try {
        const updatedSession = {
          ...sessionActive,
          endSession: new Date().toISOString(),
          isActive: false
        };

        await axios.put(
          `${API_BASE_URL}/session/${sessionActive.id}`,
          updatedSession,
          {
            headers: {
              'Authorization': `Bearer ${user.access_token}`,
              'Content-Type': 'application/json',
            }
          }
        );

        setSessionActive(null);
        setSessionRefreshKey(prev => prev + 1);
      }
      catch (err) {
        if (axios.isAxiosError(err)) {
          if (err.response?.status === 401) {
            setError('Unauthorized - Gelieve opnieuw in te loggen');
          } else if (err.response?.status === 403) {
            setError('Forbidden - Je hebt geen toegang tot deze resource');
          } else {
            setError(err.response?.data?.message || err.message || 'Sessie beëindigen mislukt');
          }
        } else {
          setError(err instanceof Error ? err.message : 'Er is een fout opgetreden bij het beëindigen van de sessie');
        }
      } finally {
        setLoading(false);
      }
    }
    else {
      setIsModalOpen(true)
    }
  }

  return (
    <div className="p-6 h-full">
      <h1 className="text-2xl text-white font-bold mb-6">Climbing dashboard</h1>
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-6 pb-4">
          <ClimbingStats />
          <MonthlySession key={sessionRefreshKey} />
          <CurrentProjects />
        </div>
        <div className="space-y-6">
          <div className="bg-secondary-background rounded-lg p-6">
            <h3 className="text-white text-xl font-bold mb-2">Vandaag klimmen?</h3>
            <p className="text-secondary-foreground text-sm mb-4">
              Log je sessie of pak een project.
            </p>

            {error && (
              <div className="mb-4">
                <ErrorView message={error} />
              </div>
            )}

            <button
              className={`w-full hover:cursor-pointer ${sessionActive ? 'bg-red-600 hover:bg-red-700' : 'bg-low-green hover:bg-high-green'} text-background font-bold py-3 px-4 rounded-lg transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center`}
              onClick={() => SessionHandler()}
              disabled={loading}
            >
              {loading ? (
                <LoadingView message={sessionActive ? "Beëindigen..." : "Starten..."} />
              ) : (
                sessionActive ? "end sessie" : "start sessie"
              )}
            </button>
          </div>
          <EventListing/>
        </div>
      </div>

      <StartSessionModal
        isOpen={isModalOpen}
        setIsOpen={setIsModalOpen}
        onSessionCreated={onSessionCreated}
      />
    </div>
  );
}
