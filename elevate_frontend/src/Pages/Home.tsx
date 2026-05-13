import MonthlySession from "../Components/General/Page/Home/MonthlySession";
import CurrentProjects from "../Components/General/Page/Home/CurrentProjects";
import StartSessionModal from "../Components/General/Modals/StartSessionModal";
import FinishOldSessionModal from "../Components/General/Modals/FinishOldSessionModal";
import LoadingView from "../Components/Layouts/Feedbacks/LoadingView";
import ErrorView from "../Components/Layouts/Feedbacks/ErrorView";
import { useState, useEffect } from "react";
import { useToast } from '../Hooks/useToast';
import axios from "axios";
import { useAuth } from "react-oidc-context";
import { useNavigate } from "react-router-dom";
import ClimbingStats from "../Components/General/Page/Home/ClimbingStats";
import EventListing from "../Components/General/Page/Home/EventListing";

export default function Home() {
  const { user } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    if (user) {
      const roles = user.profile?.role || user.profile?.roles || [];
      const isAdmin = Array.isArray(roles)
        ? roles.map((r: string) => r.toLowerCase()).includes('Admin')
        : typeof roles === 'string' && roles.toLowerCase() === 'Admin';
      if (isAdmin) {
        navigate('/admin', { replace: true });
      }
    }
  }, [user, navigate]);

  const toast = useToast();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isFinishOldSessionModalOpen, setIsFinishOldSessionModalOpen] = useState(false);
  const [oldSession, setOldSession] = useState<Session | null>(null);
  const [sessionActive, setSessionActive] = useState<Session | null>();
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [sessionRefreshKey, setSessionRefreshKey] = useState(0);

  // Check of de laatste sessie van vandaag is en nog actief moet zijn
  useEffect(() => {
    const checkLastSession = async () => {
      if (!user) return;

      try {
        const response = await axios.get(
          import.meta.env.VITE_BASEURL_API+`/session/latest`,
          {
            headers: {
              'Authorization': `Bearer ${user.access_token}`,
            }
          }
        );

        const lastSession: Session = response.data;

        // Check of de laatste sessie geen eindtijd heeft (endSession is null/undefined)
        if (!lastSession.endSession && lastSession.startSession) {
          const sessionDate = new Date(lastSession.startSession);
          const today = new Date();

          // Check of de session van vandaag is (zelfde dag)
          const isSameDay = sessionDate.getDate() === today.getDate() &&
            sessionDate.getMonth() === today.getMonth() &&
            sessionDate.getFullYear() === today.getFullYear();

          if (isSameDay) {
            setSessionActive(lastSession);
          } else {
            setOldSession(lastSession);
            setIsFinishOldSessionModalOpen(true);
          }
        }
      } catch (err) {
        if (axios.isAxiosError(err) && err.response?.status !== 404) {
          console.error('Fout bij ophalen laatste sessie:', err);
        }
      }
    };

    checkLastSession();
  }, [user]);

  const onOldSessionFinished = () => {
    setOldSession(null);
    setSessionRefreshKey(prev => prev + 1);
    toast.success('Sessie succesvol beëindigd!');
  };

  const onSessionCreated = (session: Session) => {
    setSessionActive(session);
    setSessionRefreshKey(prev => prev + 1);
    toast.success('Sessie gestart!');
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
          import.meta.env.VITE_BASEURL_API+`/session/${sessionActive.id}`,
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
        toast.success('Sessie succesvol beëindigd!');
      }
      catch (err) {
        let msg = '';
        if (axios.isAxiosError(err)) {
          if (err.response?.status === 401) {
            msg = 'Unauthorized - Gelieve opnieuw in te loggen';
          } else if (err.response?.status === 403) {
            msg = 'Forbidden - Je hebt geen toegang tot deze resource';
          } else {
            msg = err.response?.data?.message || err.message || 'Sessie beëindigen mislukt';
          }
        } else {
          msg = err instanceof Error ? err.message : 'Er is een fout opgetreden bij het beëindigen van de sessie';
        }
        setError(msg);
        toast.error(msg);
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
          <EventListing />
        </div>
      </div>

      <StartSessionModal
        isOpen={isModalOpen}
        setIsOpen={setIsModalOpen}
        onSessionCreated={onSessionCreated}
      />

      <FinishOldSessionModal
        isOpen={isFinishOldSessionModalOpen}
        setIsOpen={setIsFinishOldSessionModalOpen}
        session={oldSession}
        onSessionFinished={onOldSessionFinished}
      />
    </div>
  );
}
