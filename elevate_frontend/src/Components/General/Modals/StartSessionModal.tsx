import { useState, type Dispatch, type SetStateAction } from "react";
import { useToast } from '../../../Hooks/useToast';
import Modal from "./Modal";
import axios from "axios";
import ClimbLocationDropdown from "../Locations/UserLocationDropdown";
import { useAuth } from 'react-oidc-context';
import LoadingView from "../../Layouts/Feedbacks/LoadingView";
import ErrorView from "../../Layouts/Feedbacks/ErrorView";
import { API_BASE_URL } from '../../../utils/api';

interface StartSessionModalProps {
    isOpen: boolean;
    setIsOpen: Dispatch<SetStateAction<boolean>>;
    onSessionCreated?: (session: Session) => void;
}

const StartSessionModal = ({ isOpen, setIsOpen, onSessionCreated }: StartSessionModalProps) => {
    const { user } = useAuth();
    const toast = useToast();
    const [selectedUserLocation, setSelectedUserLocation] = useState<UserLocation | null>(null);
    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const onModalClose = () => {
        setSelectedUserLocation(null);
        setError(null);
        setIsOpen(false);
    }

    const onSubmitting = async () => {
        if (!selectedUserLocation || !user) {
            setError('Selecteer een locatie om een sessie te starten');
            return;
        }

        setSubmitting(true);
        setError(null);

        try {
            const sessionRequest = {
                UserId: user.profile.sub,
                ClimbLocationId: selectedUserLocation.climbLocation?.id,
                StartSession: new Date().toISOString(),
                IsActive: true
            };

            const response = await axios.post(
                `${API_BASE_URL}/session`,
                sessionRequest,
                {
                    headers: {
                        'Authorization': `Bearer ${user.access_token}`,
                        'Content-Type': 'application/json',
                    }
                }
            );

            toast.success('Sessie gestart!');
            // Success - close modal and refresh
            if (onSessionCreated && response.data) {
                onSessionCreated(response.data);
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
                    msg = err.response?.data?.message || err.message || 'Sessie aanmaken mislukt';
                }
            } else {
                msg = err instanceof Error ? err.message : 'Er is een fout opgetreden bij het aanmaken van de sessie';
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
            title='Sessie starten'
            size='md'>
            <div className="space-y-6">
                <div className="space-y-4">
                    <div>
                        <label className="block text-sm font-medium text-gray-300 mb-2">Climbing Locatie</label>
                        <ClimbLocationDropdown 
                            onUserLocationSelected={(userLocation) => {
                                setSelectedUserLocation(userLocation);
                            }} 
                        />
                    </div>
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
                        disabled={submitting || !selectedUserLocation}
                        className="px-6 py-2 bg-low-green hover:bg-high-green text-background font-bold rounded-lg transition-colors disabled:opacity-50 disabled:cursor-not-allowed cursor-pointer flex items-center gap-2"
                    >
                        {submitting ? (
                            <>
                                <LoadingView />
                            </>
                        ) : (
                            'Start sessie'
                        )}
                    </button>
                </div>
            </div>
        </Modal>
    )
}

export default StartSessionModal