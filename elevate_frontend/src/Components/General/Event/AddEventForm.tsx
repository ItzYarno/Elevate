
import { useState } from 'react';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';

interface AddEventFormProps {
  climbLocationId: number;
  onAdded?: () => void;
  onClose?: () => void;
}

const AddEventForm = ({ climbLocationId, onAdded, onClose }: AddEventFormProps) => {
  const { user } = useAuth();
  const [name, setName] = useState('');
  const [dateTime, setDateTime] = useState('');
  const [description, setDescription] = useState('');
  const [duration, setDuration] = useState(60);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async () => {
    setLoading(true);
    setError('');
    try {
      await axios.post(
        `${import.meta.env.VITE_BASEURL_API}/event`,
        {
          name,
          climbLocationId,
          dateTime,
          discription: description,
          duration,
        },
        { headers: { Authorization: `Bearer ${user?.access_token}` } }
      );
      if (onAdded) onAdded();
      if (onClose) onClose();
      window.location.reload();
    } catch {
      setError('Fout bij toevoegen van event');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="flex flex-col gap-4">
      <label className="block text-sm font-medium text-gray-300">Naam</label>
      <input value={name} onChange={e => setName(e.target.value)} placeholder="Naam" className="bg-secondary-background rounded-2xl p-3 w-full text-white" />

      <label className="block text-sm font-medium text-gray-300">Datum & tijd</label>
      <input type="datetime-local" value={dateTime} onChange={e => setDateTime(e.target.value)} className="bg-secondary-background rounded-2xl p-3 w-full text-white" />

      <label className="block text-sm font-medium text-gray-300">Beschrijving</label>
      <input value={description} onChange={e => setDescription(e.target.value)} placeholder="Beschrijving" className="bg-secondary-background rounded-2xl p-3 w-full text-white" />

      <label className="block text-sm font-medium text-gray-300">Duur (minuten)</label>
      <input type="number" value={duration} onChange={e => setDuration(Number(e.target.value))} min={1} className="bg-secondary-background rounded-2xl p-3 w-full text-white" placeholder="Duur (minuten)" />

      <button onClick={handleSubmit} className="bg-low-green text-background px-6 py-2 rounded-lg font-bold transition-colors hover:bg-high-green disabled:opacity-50" disabled={loading}>Toevoegen</button>
      {error && <div className="text-red-500">{error}</div>}
    </div>
  );
};

export default AddEventForm;
