import axios from 'axios';
import { useEffect, useState } from 'react'
import { useAuth } from 'react-oidc-context';
import EventBox from './EventBox';
import LoadingView from '../../../Layouts/Feedbacks/LoadingView';
import ErrorView from '../../../Layouts/Feedbacks/ErrorView';
import NoItemsView from '../../../Layouts/Feedbacks/NoItemsView';
import { CalendarDate } from '@solar-icons/react';

const EventListing = () => {
    const { user, isAuthenticated } = useAuth();
    const [error, setError] = useState<string | null>();
    const [loading, setLoading] = useState<boolean>();
    const [events, setEvents] = useState<climbEvent[]>([]);
    const [userLocations, setUserLocations] = useState<UserLocation[]>([]);

    const fetchEvents = () => {
        if (!isAuthenticated || !user) {
            setError('Niet ingelogd');
            return;
        }

        setLoading(true);
        axios.get(import.meta.env.VITE_BASEURL_EVENT+"/event", {
            headers: {
                Authorization: `Bearer ${user.access_token}`,
                'Content-Type': 'application/json',
            },
        })
            .then((response) => {
                // Filter events that are in the future and sort by date
                const upcomingEvents = response.data
                    .filter((event: climbEvent) => new Date(event.dateTime) > new Date())
                    .sort((a: climbEvent, b: climbEvent) => 
                        new Date(a.dateTime).getTime() - new Date(b.dateTime).getTime()
                    );
                setEvents(upcomingEvents);
                setError(null);
            })
            .catch((err) => {
                if (axios.isAxiosError(err)) {
                    setError(err.response?.data?.message || err.message || 'Fout bij ophalen events');
                } else {
                    setError('Er is een fout opgetreden bij het ophalen van events');
                }
            })
            .finally(() => {
                setLoading(false);
            });
    };

    useEffect(() => {
        fetchEvents();
        fetchUserLocations();
    }, [isAuthenticated, user])

    const fetchUserLocations = async () => {
        if (!isAuthenticated || !user) return;
        
        try {
            const response = await axios.get<UserLocation[]>(
                import.meta.env.VITE_BASEURL_API+'/userlocations',
                {
                    headers: {
                        Authorization: `Bearer ${user.access_token}`,
                        'Content-Type': 'application/json',
                    }
                }
            );
            setUserLocations(response.data);
        } catch (err) {
            console.error('Error fetching locations:', err);
        }
    }; 

    const getLocationName = (locationId: number): string => {
        const userLocation = userLocations.find(ul => ul.climbLocation?.id === locationId);
        return userLocation?.climbLocation?.name || 'Onbekende locatie';
    };

    return (
        <div className="space-y-4">
            <div className="bg-secondary-background rounded-lg p-6">
                <div className="flex items-center justify-between mb-4">
                    <div className="flex items-center gap-2">
                        <span className='text-3xl'><CalendarDate/></span>
                        <h3 className="text-white text-lg font-bold">Opkomende events</h3>
                    </div>
                </div>

                {loading ? (
                    <LoadingView message="Events laden..." />
                ) : error ? (
                    <ErrorView message={error} />
                ) : (
                    events.length === 0 ? (
                        <NoItemsView message="Geen opkomende events gevonden. Maak je eerste event aan!" />
                    ) : (
                        <div className="space-y-3 max-h-96 overflow-y-auto pr-2">
                            {events.map((event) => (
                                <EventBox 
                                    key={event.id} 
                                    climbEvent={event} 
                                    locationName={getLocationName(event.climbLocationId)}
                                />
                            ))}
                        </div>
                    )
                )}
            </div>
        </div>
    )
}
export default EventListing;