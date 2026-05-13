import { useEffect, useState } from 'react';
import type { FormEvent } from 'react';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';



const angelTypes = [
  { value: 0, label: 'Slab' },
  { value: 1, label: 'Verticaal' },
  { value: 2, label: 'Overhang' },
  { value: 3, label: 'Roof' },
];

const movementTypes = [
  { value: 0, label: 'Balans' },
  { value: 1, label: 'Crimpy' },
  { value: 2, label: 'Sloper' },
];

const technicalStyles = [
  { value: 0, label: 'Technisch' },
  { value: 1, label: 'Kracht' },
  { value: 2, label: 'Uithoudingvermogen' },
];

interface Grade {
  id: number;
  name: string;
  color: string;
}

interface AddRouteFormProps {
  climbLocationId: number;
  onAdded?: () => void;
  onClose?: () => void;
}

const AddRouteForm = ({ climbLocationId, onAdded, onClose } : AddRouteFormProps) => {
  const { user } = useAuth();
  const [name, setName] = useState<string>('');
  const [grades, setGrades] = useState<Grade[]>([]);
  const [gradeId, setGradeId] = useState<number>(0);
  const [angelType, setAngelType] = useState<number>(angelTypes[0].value);
  const [movementType, setMovementType] = useState<number>(movementTypes[0].value);
  const [technicalStyle, setTechnicalStyle] = useState<number>(technicalStyles[0].value);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string>('');

  useEffect(() => {
    const fetchGrades = async () => {
      try {
        const res = await axios.get<Grade[]>(`${import.meta.env.VITE_BASEURL_API}/grade`, {
          headers: { Authorization: `Bearer ${user?.access_token}` }
        });
        setGrades(res.data);
        if (res.data.length > 0) setGradeId(Number(res.data[0].id));
      } catch {
        setGrades([]);
      }
    };
    fetchGrades();
  }, [user]);

  const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    try {
      await axios.post(
        `${import.meta.env.VITE_BASEURL_API}/route`,
        {
          name,
          gradeId,
          climbLocationId,
          angelType,
          movementType,
          technicalStyle,
          posX: 0,
          posY: 0,
        },
        { headers: { Authorization: `Bearer ${user?.access_token}` } }
      );
      onAdded?.();
      onClose?.();
    } catch {
      setError('Fout bij toevoegen van route');
    } finally {
      setLoading(false);
    }
  };

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-4">
      <label className="block text-sm font-medium text-gray-300">Naam</label>
      <input value={name} onChange={e => setName(e.target.value)} placeholder="Naam" className="bg-secondary-background rounded-2xl p-3 w-full text-white" required />

      <label className="block text-sm font-medium text-gray-300">Grade</label>
      <select value={gradeId} onChange={e => setGradeId(Number(e.target.value))} className="bg-secondary-background rounded-2xl p-3 w-full text-white">
        {grades.length === 0 ? (
          <option value="">Geen grades gevonden</option>
        ) : (
          grades.map(g => <option key={g.id} value={g.id}>{g.name}</option>)
        )}
      </select>

      <label className="block text-sm font-medium text-gray-300">Angel type</label>
      <select value={angelType} onChange={e => setAngelType(Number(e.target.value))} className="bg-secondary-background rounded-2xl p-3 w-full text-white">
        {angelTypes.map(a => <option key={a.value} value={a.value}>{a.label}</option>)}
      </select>

      <label className="block text-sm font-medium text-gray-300">Movement type</label>
      <select value={movementType} onChange={e => setMovementType(Number(e.target.value))} className="bg-secondary-background rounded-2xl p-3 w-full text-white">
        {movementTypes.map(m => <option key={m.value} value={m.value}>{m.label}</option>)}
      </select>

      <label className="block text-sm font-medium text-gray-300">Technical style</label>
      <select value={technicalStyle} onChange={e => setTechnicalStyle(Number(e.target.value))} className="bg-secondary-background rounded-2xl p-3 w-full text-white">
        {technicalStyles.map(t => <option key={t.value} value={t.value}>{t.label}</option>)}
      </select>

      <button type="submit" className="bg-low-green text-background px-6 py-2 rounded-lg font-bold transition-colors hover:bg-high-green disabled:opacity-50" disabled={loading}>Toevoegen</button>
      {error && <div className="text-red-500">{error}</div>}
    </form>
  );
};

export default AddRouteForm;
