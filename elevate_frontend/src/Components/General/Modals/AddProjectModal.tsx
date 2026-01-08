import { useState, type Dispatch, type SetStateAction } from "react";
import Modal from "./Modal"
import axios from "axios";
import ClimbLocationDropdown from "../Locations/ClimbLocationDropdown";
import RouteDropdown from "../Route/RouteDropdown";
import { useAuth } from 'react-oidc-context';
import LoadingView from "../../Layouts/Feedbacks/LoadingView";
import ErrorView from "../../Layouts/Feedbacks/ErrorView";

interface AddProjectModalProps {
    isOpen: boolean,
    setIsOpen: Dispatch<SetStateAction<boolean>>;
    onProjectCreated?: () => void;
}

const API_BASE_URL = 'http://localhost:5044';

const AddProjectModal = ({ isOpen, setIsOpen, onProjectCreated }: AddProjectModalProps) => {
    const { user } = useAuth();
    const [selectedClimbLocation, setSelectedLocation] = useState<ClimbLocation | null>(null);
    const [selectedRoute, setSelectedRoute] = useState<Route | null>(null);
    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const onModalClose = () => {
        setSelectedLocation(null);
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

            // Success - close modal and refresh
            if (onProjectCreated) {
                onProjectCreated();
            }
            onModalClose();
        } catch (err) {
            console.error('Error creating project:', err);
            if (axios.isAxiosError(err)) {
                if (err.response?.status === 401) {
                    setError('Unauthorized - Please log in again');
                } else if (err.response?.status === 403) {
                    setError('Forbidden - You do not have access to this resource');
                } else {
                    setError(err.response?.data?.message || err.message || 'Failed to create project');
                }
            } else {
                setError(err instanceof Error ? err.message : 'An error occurred while creating project');
            }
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
                        <ClimbLocationDropdown onClimblocationSelected={(climblocation) => {
                            setSelectedLocation(climblocation);
                            setSelectedRoute(null);
                        }} />
                    </div>
                    {selectedClimbLocation && (
                        <div>
                            <label className="block text-sm font-medium text-gray-300 mb-2">Route</label>
                            <RouteDropdown onRouteSelected={(route) => setSelectedRoute(route)} climblocation={selectedClimbLocation} />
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
                        className="px-4 py-2 text-gray-300 hover:text-white transition-colors disabled:opacity-50"
                    >
                        Annuleren
                    </button>
                    <button 
                        onClick={onSubmitting}
                        disabled={submitting || !selectedRoute}
                        className="px-6 py-2 bg-primary text-white rounded-lg hover:bg-primary/90 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center gap-2"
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