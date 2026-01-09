import { AltArrowDown } from "@solar-icons/react";
import axios from "axios";
import { useEffect, useState } from "react";
import { useAuth } from "react-oidc-context";
import LoadingView from "../../Layouts/Feedbacks/LoadingView";
import ErrorView from "../../Layouts/Feedbacks/ErrorView";
import NoItemsView from "../../Layouts/Feedbacks/NoItemsView";

interface UserLocationDropdownProps {
    onUserLocationSelected?: (userLocation: UserLocation) => void;
}

const API_BASE_URL = 'http://localhost:5044';

const UserLocationDropdown = ({ onUserLocationSelected }: UserLocationDropdownProps) => {
    const { user } = useAuth();
    const [userLocations, setUserLocations] = useState<UserLocation[]>([]);
    const [isOpen, setIsOpen] = useState<boolean>(false);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    const [selectedLocation, setSelectedLocation] = useState<UserLocation | null>(null);

    useEffect(() => {
        if (user) {
            fetchUserLocations();
        }
    }, [user]);

    const fetchUserLocations = async () => {
        if (!user) return;
        setLoading(true);
        setError(null);
        try {
            const response = await axios.get<UserLocation[]>(
                `${API_BASE_URL}/userlocations`,
                {
                    headers: {
                        'Authorization': `Bearer ${user.access_token}`,
                        'Content-Type': 'application/json',
                    }
                }
            );
            setUserLocations(response.data);
        } catch (err) {
            if (axios.isAxiosError(err)) {
                if (err.response?.status === 401) {
                    setError('Unauthorized - Gelieve opnieuw in te loggen');
                } else if (err.response?.status === 403) {
                    setError('Forbidden - Je hebt geen toegang tot deze resource');
                } else {
                    setError(err.response?.data?.message || err.message || 'Fout bij ophalen van gebruikerslocaties');
                }
            } else {
                setError(err instanceof Error ? err.message : 'Er is een fout opgetreden bij het ophalen van gebruikerslocaties');
            }
        } finally {
            setLoading(false);
        }
    };

    const handleSelectLocation = (location: UserLocation) => {
        setSelectedLocation(location);
        setIsOpen(false);
        if (onUserLocationSelected) {
            onUserLocationSelected(location);
        }
    };

    return (
        <div className="relative w-full">
            <button
                className="bg-secondary-background rounded-2xl p-3 w-full text-left cursor-pointer"
                onClick={() => setIsOpen(!isOpen)}
                type="button"
            >
                <div className="flex flex-row justify-between items-center">
                    <p className="text-white">{selectedLocation ? selectedLocation.climbLocation?.name : 'Selecteer climblocatie...'}</p>
                    <AltArrowDown className={`transition-transform ${isOpen ? 'rotate-180' : ''}`} />
                </div>
            </button>
            {isOpen && (
                <div
                    className='absolute z-60 flex flex-col bg-secondary-background border border-tertiary-background mt-2 w-full rounded-lg shadow-lg'
                    style={{ maxHeight: '280px' }}
                >
                    <div className='max-h-70 overflow-y-auto'>
                        {loading ? (
                            <div className='p-4'>
                                <LoadingView />
                            </div>
                        ) : error ? (
                            <div className='p-4'>
                                <ErrorView message={error} />
                            </div>
                        ) : (
                            <>
                                {userLocations.length === 0 ? (
                                    <div className='p-4'>
                                        <NoItemsView message="Geen locaties gevonden" />
                                    </div>
                                ) : (
                                    <div className='p-2'>
                                        {userLocations.map((location) => (
                                            <button
                                                key={location.id}
                                                onClick={() => handleSelectLocation(location)}
                                                className='w-full text-left p-2 hover:bg-tertiary-background rounded-lg transition-colors text-white cursor-pointer'
                                            >
                                                {location.climbLocation?.name}
                                            </button>
                                        ))}
                                    </div>
                                )}
                            </>
                        )}
                    </div>
                </div>
            )}
        </div>
    );
};

export default UserLocationDropdown;