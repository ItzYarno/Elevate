import { useEffect, useState } from 'react';
import { useToast } from '../Hooks/useToast';
import { useAuth } from 'react-oidc-context';
import axios from 'axios';
import LoadingView from '../Components/Layouts/Feedbacks/LoadingView';
import ErrorView from '../Components/Layouts/Feedbacks/ErrorView';
import NoItemsView from '../Components/Layouts/Feedbacks/NoItemsView';
import ChooseLocationBox from '../Components/General/Locations/ChooseLocationBox';
import GradeSelect from '../Components/General/Grade/GradeSelect';
import DownloadSessionYearlyPdf from '../Components/DownloadSessionYearlyPdf';

// Use global types declared in .d.ts files



interface ChooseLocationProps {
  onLocationSelected: () => void;
}

const ChooseLocation = ({ onLocationSelected }: ChooseLocationProps) => {
  const { user } = useAuth();
  const toast = useToast();
  const [userTestResult, setUserTestResult] = useState<string | null>(null);
  const [userTestError, setUserTestError] = useState<string | null>(null);

  const [climbLocations, setClimbLocations] = useState<ClimbLocation[]>([]);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [selectedLocationId, setSelectedLocationId] = useState<number | null>(null);
  const [gradeId, setGradeId] = useState<number | null>(null);
  const [grades, setGrades] = useState<Grade[]>([]);

  useEffect(() => {
    const fetchData = async () => {
      try {
        const [locationsResponse, gradesResponse] = await Promise.all([
          axios.get<ClimbLocation[]>(import.meta.env.VITE_BASEURL_API + `/climblocation`),
          axios.get<Grade[]>(import.meta.env.VITE_BASEURL_API + `/grade`)
        ]);
        setClimbLocations(locationsResponse.data);
        setGrades(gradesResponse.data);
      } catch (err) {
        if (axios.isAxiosError(err)) {
          setLoadError(`Fout bij laden van data: ${err.response?.status || 'Netwerkfout'}. ${err.response?.data || 'Controleer of de API draait.'}`);
        } else {
          setLoadError('Fout bij laden van data. Probeer het opnieuw.');
        }
      } finally {
        setLoading(false);
      }
    };
    fetchData();
  }, []);

  const handleUserTest = async () => {
    setUserTestResult(null);
    setUserTestError(null);
    try {
      const response = await axios.get(import.meta.env.VITE_BASEURL_API + '/userTest', {
        headers: {
          Authorization: `Bearer ${user?.access_token}`,
        },
      });
      setUserTestResult(response.data);
      toast.success('UserTest uitgevoerd!');
    } catch (err) {
      setUserTestError('UserTest mislukt');
      toast.error('UserTest mislukt');
    }
  };

  const handleSelectLocation = async () => {
    setSubmitting(true);
    setSubmitError(null);
    try {
      await axios.post(
        import.meta.env.VITE_BASEURL_API + '/userlocation',
        {
          locationId: selectedLocationId,
          main: true,
          gradeId: gradeId
        },
        {
          headers: {
            Authorization: `Bearer ${user?.access_token}`,
            'Content-Type': 'application/json',
          },
        }
      );

      toast.success('Locatie ingesteld!');
      onLocationSelected();
    } catch (err) {
      let msg = '';
      if (axios.isAxiosError(err)) {
        msg = `Fout bij instellen van locatie: ${err.response?.data?.message || err.message}. Probeer het opnieuw.`;
      } else {
        msg = 'Fout bij instellen van locatie. Probeer het opnieuw.';
      }
      setSubmitError(msg);
      toast.error(msg);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="relative w-screen overflow-y-auto h-screen">
      <div className="fixed inset-0 bg-[url('/Inlogging_Background.png')] bg-cover bg-center z-0" />
      <div className={`relative z-10 flex items-center justify-center p-4 ${loading || loadError ? 'h-full' : 'py-8'}`}>
        <div className={`bg-secondary-background rounded-lg shadow-2xl max-w-2xl w-full p-8 mx-4 ${!loading && !loadError ? 'my-8' : ''}`}>
          {/* Admin UserTest button */}
          <div className="absolute top-4 right-4 z-50">
            <button
              className="px-4 py-2 bg-blue-600 text-white rounded-lg shadow hover:bg-blue-700"
              onClick={handleUserTest}
            >
              Voer UserTest uit (admin)
            </button>
            {userTestResult && (
              <div className="mt-2 text-green-600">UserId: {userTestResult}</div>
            )}
            {userTestError && (
              <div className="mt-2 text-red-600">{userTestError}</div>
            )}
          </div>
          {loading && <LoadingView message="Climbing locaties laden..." />}
          {loadError && <ErrorView message={loadError} />}
          {!loading && !loadError && (
            <>
              <div className="text-center mb-8">
                <h1 className="text-4xl font-bold text-white mb-2">
                  Welcome to Elevate
                </h1>
                <p className="text-secondary-foreground">
                  Choose your primary climbing location
                </p>
              </div>

              <div className="space-y-3 mb-8">
                {climbLocations.length === 0 ? (
                  <NoItemsView message="Geen climbing locaties beschikbaar. Contacteer een beheerder." />
                ) : (
                  climbLocations.map((location) => (
                    <ChooseLocationBox
                      key={location.id}
                      location={location}
                      isSelected={selectedLocationId === location.id}
                      onClick={() => setSelectedLocationId(location.id ?? null)}
                      disabled={submitting}
                    />
                  ))
                )}
              </div>

              <GradeSelect
                grades={grades}
                selectedGradeId={gradeId}
                onGradeSelect={setGradeId}
                disabled={submitting}
                label="Selecteer je niveau"
              />

              <button
                onClick={handleSelectLocation}
                disabled={submitting}
                className={`w-full px-6 py-3 font-bold rounded-lg transition-colors
                ${submitting
                    ? 'bg-gray-400 text-white cursor-not-allowed'
                    : 'bg-low-green hover:bg-high-green text-background cursor-pointer'
                  }
              `}
              >
                {submitting ? (
                  <span className="flex items-center justify-center">
                    <LoadingView />
                    <span className="ml-2">Locatie instellen...</span>
                  </span>
                ) : (
                  'Doorgaan'
                )}
              </button>

              {submitError && (
                <div className="mt-4">
                  <ErrorView message={submitError} />
                </div>
              )}

              <p className="text-sm text-tertiary-foreground mt-6 text-center">
                Je kan later locaties wijzigen/toevoegen in de instellingen
              </p>
              <div className="mt-6 flex justify-center">
                <DownloadSessionYearlyPdf />
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
};

export default ChooseLocation;