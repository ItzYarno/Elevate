import { useState } from 'react';
import EventListing from '../Components/General/Page/Home/EventListing';
import Modal from '../Components/General/Modals/Modal';
import RouteListing from '../Components/General/Route/RouteListing';
import { useAdminClimbLocationId } from '../Hooks/useAdminClimbLocationId';
import AddRouteForm from '../Components/General/Route/AddRouteForm';
import AddEventForm from '../Components/General/Event/AddEventForm';

const AdminDashboard = () => {
  const [isAddRouteModalOpen, setIsAddRouteModalOpen] = useState(false);
  const [isEditRouteModalOpen, setIsEditRouteModalOpen] = useState(false);
  const [isAddEventModalOpen, setIsAddEventModalOpen] = useState(false);
  const [isEditEventModalOpen, setIsEditEventModalOpen] = useState(false);
  const [routesRefreshKey, setRoutesRefreshKey] = useState(0);

  const climbLocationId = useAdminClimbLocationId();

  const handleRouteAdded = () => {
    setIsAddRouteModalOpen(false);
    setRoutesRefreshKey(prev => prev + 1);
  };

  return (
    <div className="p-6 h-full">
      <h1 className="text-2xl text-white font-bold mb-6">Admin dashboard</h1>
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <div className="bg-secondary-background rounded-lg p-6">
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-white text-lg font-bold">Routes</h2>
            <button
              className="bg-low-green text-background px-4 py-2 rounded-lg font-bold hover:bg-high-green transition-colors"
              onClick={() => setIsAddRouteModalOpen(true)}
            >
              + Route toevoegen
            </button>
          </div>
          {climbLocationId ? (
            <RouteListing climbLocationId={climbLocationId} key={routesRefreshKey} />
          ) : (
            <div className="text-secondary-foreground">Geen klimlocatie gevonden voor deze admin.</div>
          )}
        </div>

        {/* EVENTS OVERZICHT */}
        <div className="bg-secondary-background rounded-lg p-6">
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-white text-lg font-bold">Events</h2>
            <button
              className="bg-low-green text-background px-4 py-2 rounded-lg font-bold hover:bg-high-green transition-colors"
              onClick={() => setIsAddEventModalOpen(true)}
            >
              + Event toevoegen
            </button>
          </div>
          <EventListing />
        </div>
      </div>

      <Modal isOpen={isAddRouteModalOpen} onClose={() => setIsAddRouteModalOpen(false)} title="Route toevoegen">
        {climbLocationId && (
          <AddRouteForm climbLocationId={climbLocationId} onAdded={handleRouteAdded} onClose={() => setIsAddRouteModalOpen(false)} />
        )}
      </Modal>
      <Modal isOpen={isEditRouteModalOpen} onClose={() => setIsEditRouteModalOpen(false)} title="Route bewerken">
        <div>Formulier voor route bewerken...</div>
      </Modal>
      <Modal isOpen={isAddEventModalOpen} onClose={() => setIsAddEventModalOpen(false)} title="Event toevoegen">
        {climbLocationId && (
          <AddEventForm climbLocationId={climbLocationId} onAdded={() => setIsAddEventModalOpen(false)} onClose={() => setIsAddEventModalOpen(false)} />
        )}
      </Modal>
      <Modal isOpen={isEditEventModalOpen} onClose={() => setIsEditEventModalOpen(false)} title="Event bewerken">
        <div>Formulier voor event bewerken...</div>
      </Modal>
    </div>
  );
};

export default AdminDashboard;
