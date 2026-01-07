import { useEffect, useState } from 'react';
import { useAuth } from 'react-oidc-context';
import axios from 'axios';
import LoadingView from '../Components/Layouts/Feedbacks/LoadingView';
import ErrorView from '../Components/Layouts/Feedbacks/ErrorView';
import NoItemsView from '../Components/Layouts/Feedbacks/NoItemsView';
import ChooseLocationBox from '../Components/General/Locations/ChooseLocationBox';

const API_BASE_URL = 'http://localhost:5044';

interface ChooseLocationProps {
  onLocationSelected: () => void;
}

const ChooseLocation = ({ onLocationSelected }: ChooseLocationProps) => {
  const { user } = useAuth();
  const [climbLocations, setClimbLocations] = useState<ClimbLocation[]>([]);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [selectedLocationId, setSelectedLocationId] = useState<number | null>(null);
  const [gradeId, setGradeId] = useState<number | null>(null);
  const [grades, setGrades] = useState<Grade[]>([]);

  useEffect(() => {
    const fetchClimbLocations = async () => {
      try {
        const response = await axios.get<ClimbLocation[]>(
          `${API_BASE_URL}/climblocation`
        );
        setClimbLocations(response.data);
      } catch (err) {
        if (axios.isAxiosError(err)) {
          setError(`Failed to load climb locations: ${err.response?.status || 'Network error'}. ${err.response?.data || 'Please check if the API is running.'}`);
        } else {
          setError('Failed to load climb locations. Please try again.');
        }
      } finally {
        setLoading(false);
      }
    };

    const fetchGrades = async () => {
      try {
        const response = await axios.get<Grade[]>(
          `${API_BASE_URL}/grade`
        );
        setGrades(response.data);
      } catch (err) {
        console.error('Error fetching climb grades:', err);
        if (axios.isAxiosError(err)) {
          setError(`Failed to load climb grades: ${err.response?.status || 'Network error'}. ${err.response?.data || 'Please check if the API is running.'}`);
        } else {
          setError('Failed to load climb grades. Please try again.');
        }
      } finally {
        setLoading(false);
      }
    };

    fetchGrades();
    fetchClimbLocations();
  }, []);

  const handleSelectLocation = async () => {
    if (!selectedLocationId) {
      setError('Please select a location');
      return;
    }

    setSubmitting(true);
    setError(null);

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
      setError('Failed to set your location. Please try again.');
      setSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="relative w-screen overflow-y-auto h-screen">
        <div className="fixed inset-0 bg-[url('/Inlogging_Background.png')] bg-cover bg-center z-0" />
        <div className="relative z-10 flex items-center justify-center h-full p-4">
          <div className="bg-secondary-background rounded-lg shadow-2xl max-w-2xl w-full p-8 mx-4">
            <LoadingView message="Loading climbing locations..." />
          </div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="relative w-screen overflow-y-auto h-screen">
        <div className="fixed inset-0 bg-[url('/Inlogging_Background.png')] bg-cover bg-center z-0" />
        <div className="relative z-10 flex items-center justify-center h-full p-4">
          <div className="bg-secondary-background rounded-lg shadow-2xl max-w-2xl w-full p-8 mx-4">
            <ErrorView message={error} />
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="relative w-screen overflow-y-auto h-screen">
      <div className="fixed inset-0 bg-[url('/Inlogging_Background.png')] bg-cover bg-center z-0" />
      <div className="relative z-10 flex items-center justify-center p-4 py-8">
        <div className="bg-secondary-background rounded-lg shadow-2xl max-w-2xl w-full p-8 mx-4 my-8">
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

          <div className="mb-8">
            <label htmlFor="grade-select" className="block text-white text-lg font-semibold mb-3">
              Select Your Grade Level
            </label>
            <select
              id="grade-select"
              value={gradeId || ''}
              onChange={(e) => setGradeId(e.target.value ? Number(e.target.value) : null)}
              disabled={submitting}
              className="w-full px-4 py-3 rounded-lg bg-secondary-background border-2 border-primary text-white font-medium focus:outline-none focus:ring-4 focus:ring-primary focus:border-primary disabled:bg-gray-700 disabled:cursor-not-allowed transition-colors"
            >
              <option value="" className="bg-secondary-background text-secondary-foreground">Choose a grade...</option>
              {grades.map((grade) => (
                <option key={grade.id} value={grade.id} className="bg-secondary-background text-white">
                  {grade.name}
                </option>
              ))}
            </select>
          </div>

          <button
            onClick={handleSelectLocation}
            disabled={!selectedLocationId || !gradeId || submitting}
            className={`w-full px-6 py-3 font-semibold rounded-lg transition-colors shadow-lg focus:outline-none focus:ring-4 focus:ring-indigo-300
            ${!selectedLocationId || !gradeId || submitting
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

          <p className="text-sm text-tertiary-foreground mt-6 text-center">
            You can change your location later in the settings
          </p>
        </div>
      </div>
    </div>
  );
};

export default ChooseLocation;