import { AltArrowDown } from "@solar-icons/react";
import axios from "axios";
import { useEffect, useState } from "react";
import LoadingView from "../../Layouts/Feedbacks/LoadingView";
import ErrorView from "../../Layouts/Feedbacks/ErrorView";
import NoItemsView from "../../Layouts/Feedbacks/NoItemsView";

interface RouteDropdownProps {
    onRouteSelected?: (Route: Route) => void;
    userLocation: UserLocation;
}

const API_BASE_URL = 'http://localhost:5044';

const RouteDropdown = ({ onRouteSelected, userLocation }: RouteDropdownProps) => {
    const [Routes, setRoutes] = useState<Route[]>([]);
    const [isOpen, setIsOpen] = useState<boolean>(false);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    const [selectedRoute, setSelectedRoute] = useState<Route | null>(null);

    useEffect(() => {
        fetchRoute();
    }, []);

    const fetchRoute = async () => {
        setLoading(true);
        setError(null);
        try {
            const response = await axios.get<Route[]>(
                import.meta.env.VITE_BASEURL_API+`/route/location/${userLocation.climbLocation?.id}`
            );
            setRoutes(response.data);
        } catch (err) {
            if (axios.isAxiosError(err)) {
                if (err.response?.status === 401) {
                    setError('Unauthorized - Gelieve opnieuw in te loggen');
                } else if (err.response?.status === 403) {
                    setError('Forbidden - Je hebt geen toegang tot deze resource');
                } else {
                    setError(err.response?.data?.message || err.message || 'Fout bij ophalen van routes');
                }
            } else {
                setError(err instanceof Error ? err.message : 'Er is een fout opgetreden bij het ophalen van routes');
            }
        } finally {
            setLoading(false);
        }
    };

    const handleSelectRoute = (Route: Route) => {
        setSelectedRoute(Route);
        setIsOpen(false);
        if (onRouteSelected) {
            onRouteSelected(Route);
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
                    <p className="text-white">{selectedRoute ? selectedRoute.name : 'Selecteer route...'}</p>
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
                                {Routes.length === 0 ? (
                                    <div className='p-4'>
                                        <NoItemsView message="Geen locaties gevonden" />
                                    </div>
                                ) : (
                                    <div className='p-2'>
                                        {Routes.map((Route) => (
                                            <button
                                                key={Route.id}
                                                onClick={() => handleSelectRoute(Route)}
                                                className='w-full text-left p-2 hover:bg-tertiary-background rounded-lg transition-colors text-white cursor-pointer'
                                            >
                                                {Route.name}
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

export default RouteDropdown;