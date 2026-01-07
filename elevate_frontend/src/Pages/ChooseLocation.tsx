import { useEffect, useState } from 'react';
import { useAuth } from 'react-oidc-context';
import axios from 'axios';
import LoadingView from '../Components/Layouts/Feedbacks/LoadingView';
import ErrorView from '../Components/Layouts/Feedbacks/ErrorView';
import NoItemsView from '../Components/Layouts/Feedbacks/NoItemsView';
import ChooseLocationBox from '../Components/General/Locations/ChooseLocationBox';
import GradeSelect from '../Components/General/GradeSelect/GradeSelect';

const API_BASE_URL = 'http://localhost:5044';

interface ChooseLocationProps {
  onLocationSelected: () => void;
}

const ChooseLocation = ({ onLocationSelected }: ChooseLocationProps) => {
  const { user } = useAuth();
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
          axios.get<ClimbLocation[]>(`${API_BASE_URL}/climblocation`),
          axios.get<Grade[]>(`${API_BASE_URL}/grade`)
        ]);
        setClimbLocations(locationsResponse.data);
        setGrades(gradesResponse.data);
      } catch (err) {
        console.error('Error fetching data:', err);
        if (axios.isAxiosError(err)) {
          setLoadError(`Failed to load data: ${err.response?.status || 'Network error'}. ${err.response?.data || 'Please check if the API is running.'}`);
        } else {
          setLoadError('Failed to load data. Please try again.');
        }
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, []);

  const handleSelectLocation = async () => {
    if (!selectedLocationId && !gradeId) {
      setSubmitError('Please select both a location and a grade level');
      return;
    }
    
    if (!selectedLocationId) {
      setSubmitError('Please select a location');
      return;
    }

    if (!gradeId) {
      setSubmitError('Please select a grade level');
      return;
    }

    setSubmitting(true);
    setSubmitError(null);

    try {
      await axios.post(
        `${API_BASE_URL}/userlocations`,
        {
          userId: user?.profile.sub,
          climbLocationId: selectedLocationId,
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

      onLocationSelected();
    } catch (err) {
      console.error('Error creating user location:', err);
      if (axios.isAxiosError(err)) {
        setSubmitError(`Failed to set your location: ${err.response?.data?.message || err.message}. Please try again.`);
      } else {
        setSubmitError('Failed to set your location. Please try again.');
      }
      setSubmitting(false);
    }
  };

  return (
    <div className="relative w-screen overflow-y-auto h-screen">
      <div className="fixed inset-0 bg-[url('/Inlogging_Background.png')] bg-cover bg-center z-0" />
      <div className={`relative z-10 flex items-center justify-center p-4 ${loading || loadError ? 'h-full' : 'py-8'}`}>
        <div className={`bg-secondary-background rounded-lg shadow-2xl max-w-2xl w-full p-8 mx-4 ${!loading && !loadError ? 'my-8' : ''}`}>
          {loading && <LoadingView message="Loading climbing locations..." />}
          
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
                  <NoItemsView message="No climbing locations available. Please contact an administrator." />
                ) : (
                  climbLocations.map((location) => (
                    <ChooseLocationBox
                      key={location.id}
                      location={location}
                      isSelected={selectedLocationId === location.id}
                      onClick={() => setSelectedLocationId(location.id!)}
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
                label="Select Your Grade Level"
              />

              <button
                onClick={handleSelectLocation}
                disabled={submitting}
                className={`w-full px-6 py-3 font-semibold rounded-lg transition-colors shadow-lg focus:outline-none focus:ring-4 focus:ring-indigo-300
                ${submitting
                    ? 'bg-gray-400 text-white cursor-not-allowed'
                    : 'bg-indigo-600 text-white hover:bg-indigo-700'
                  }
              `}
              >
                {submitting ? (
                  <span className="flex items-center justify-center">
                    <LoadingView />
                    <span className="ml-2">Setting location...</span>
                  </span>
                ) : (
                  'Continue'
                )}
              </button>

              {submitError && (
                <div className="mt-4">
                  <ErrorView message={submitError} />
                </div>
              )}

              <p className="text-sm text-tertiary-foreground mt-6 text-center">
                You can change/add locations later in the settings
              </p>
            </>
          )}
        </div>
      </div>
    </div>
  );
};

export default ChooseLocation;