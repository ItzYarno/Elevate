import { useState, type Dispatch, type SetStateAction } from "react";
import Modal from "./Modal"
import axios from "axios";
import ClimbLocationDropdown from "../Locations/UserLocationDropdown";
import RouteDropdown from "../Route/RouteDropdown";
import { useAuth } from 'react-oidc-context';
import LoadingView from "../../Layouts/Feedbacks/LoadingView";
import ErrorView from "../../Layouts/Feedbacks/ErrorView";
import { useToast } from "../../../Hooks/useToast";
import { API_BASE_URL } from '../../../utils/api';

interface AddProjectModalProps {
    isOpen: boolean,
    setIsOpen: Dispatch<SetStateAction<boolean>>;
    onProjectCreated?: () => void;
}

const AddProjectModal = ({ isOpen, setIsOpen, onProjectCreated }: AddProjectModalProps) => {
    const { user } = useAuth();
    const toast = useToast();
    const [selectedUserLocation, setselectedUserLocation] = useState<UserLocation | null>(null);
    const [selectedRoute, setSelectedRoute] = useState<Route | null>(null);
    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const onModalClose = () => {
        setselectedUserLocation(null);
        setSelectedRoute(null);
        setError(null);
        setIsOpen(false);
    }

    const onSubmitting = async () => {
        if (!selectedRoute || !user) {
            setError('Selecteer een route om een project aan te maken');
            return;
        }

        setSubmitting(true);
        setError(null);

        try {
            const projectRequest = {
                userId: user.profile.sub,
                routeId: selectedRoute.id,
                dateStarted: new Date().toISOString(),
                dateFinished: null
            };

            await axios.post(
                `${API_BASE_URL}/project`,
                projectRequest,
                {
                    headers: {
                        'Authorization': `Bearer ${user.access_token}`,
                        'Content-Type': 'application/json',
                    }
                }
            );

            toast.success('Project succesvol aangemaakt!');
            // Success - close modal and refresh
            if (onProjectCreated) {
                onProjectCreated();
            }
            onModalClose();
        } catch (err) {
            let msg = '';
            if (axios.isAxiosError(err)) {
                if (err.response?.status === 401) {
                    msg = 'Unauthorized - Gelieve opnieuw in te loggen';
                } else if (err.response?.status === 403) {
                    msg = 'Forbidden - Je hebt geen toegang tot deze resource';
                } else {
                    msg = err.response?.data?.message || err.message || 'Project aanmaken mislukt';
                }
            } else {
                msg = err instanceof Error ? err.message : 'Er is een fout opgetreden bij het aanmaken van het project';
            }
            setError(msg);
            toast.error(msg);
        } finally {
            setSubmitting(false);
        }
    }

    return (
        <Modal
            isOpen={isOpen}
            onClose={() => onModalClose()}
            title='Project maken'
            size='lg'>
            <div className="space-y-6">
                <div className="space-y-4">
                    <div>
                        <label className="block text-sm font-medium text-gray-300 mb-2">Climbing Locatie</label>
                        <ClimbLocationDropdown onUserLocationSelected={(userLocation) => {
                            setselectedUserLocation(userLocation);
                            setSelectedRoute(null);
                        }} />
                    </div>
                    {selectedUserLocation && (
                        <div>
                            <label className="block text-sm font-medium text-gray-300 mb-2">Route</label>
                            <RouteDropdown onRouteSelected={(route) => setSelectedRoute(route)} userLocation={selectedUserLocation} />
                        </div>
                    )}
                </div>

                {error && (
                    <ErrorView message={error} />
                )}

                <div className="flex justify-end gap-3 pt-4 border-t border-tertiary-background">
                    <button
                        onClick={onModalClose}
                        disabled={submitting}
                        className="px-4 py-2 text-secondary-foreground hover:text-white transition-colors disabled:opacity-50 cursor-pointer rounded-lg"
                    >
                        Annuleren
                    </button>
                    <button
                        onClick={onSubmitting}
                        disabled={submitting || !selectedRoute}
                        className="px-6 py-2 bg-low-green hover:bg-high-green text-background font-bold rounded-lg transition-colors disabled:opacity-50 disabled:cursor-not-allowed cursor-pointer flex items-center gap-2"
                    >
                        {submitting ? (
                            <>
                                <LoadingView />
                            </>
                        ) : (
                            'Maak project'
                        )}
                    </button>
                </div>
            </div>
        </Modal>
    )
}

export default AddProjectModal