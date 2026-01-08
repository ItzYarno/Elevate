import { useState, useRef, useEffect } from 'react';

interface Grade {
  id?: number;
  name: string;
  color: string;
}

interface GradeSelectProps {
  grades: Grade[];
  selectedGradeId: number | null;
  onGradeSelect: (gradeId: number | null) => void;
  disabled?: boolean;
  label?: string;
}

const GradeSelect = ({ grades, selectedGradeId, onGradeSelect, disabled = false, label = 'Select Your Grade Level' }: GradeSelectProps) => {
  const [isOpen, setIsOpen] = useState(false);
  const containerRef = useRef<HTMLDivElement>(null);
  const selectedGrade = grades.find(g => g.id === selectedGradeId);

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (containerRef.current && !containerRef.current.contains(event.target as Node)) setIsOpen(false);
    };
    if (isOpen) document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, [isOpen]);

  return (
    <div className="w-full relative mb-8" ref={containerRef}>
      {label && <label className="block text-white text-lg font-semibold mb-3">{label}</label>}
      <div
        className={`w-full px-3 py-2 bg-white border-2 rounded-lg flex items-center gap-2 cursor-pointer ${disabled ? 'bg-gray-700 opacity-60 cursor-not-allowed' : 'border-indigo-600 hover:border-indigo-700'}`}
        onClick={() => !disabled && setIsOpen(!isOpen)}
      >
        {selectedGrade ? (
          <>
            <div className="w-5 h-5 rounded" style={{ backgroundColor: selectedGrade.color }} />
            <span className="text-gray-800 font-semibold">{selectedGrade.name}</span>
          </>
        ) : (
          <span className="text-gray-500">Choose a grade...</span>
        )}
      </div>
      {isOpen && !disabled && (
        <div className="absolute top-full mt-2 left-0 right-0 bg-white border-2 border-gray-200 rounded-lg shadow-lg z-50 max-h-60 overflow-y-auto">
          {grades.map((grade) => (
            <div
              key={grade.id}
              className={`flex items-center gap-2 px-3 py-2 cursor-pointer ${selectedGradeId === grade.id ? 'bg-indigo-50' : 'hover:bg-gray-100'}`}
              onClick={() => { onGradeSelect(grade.id || null); setIsOpen(false); }}
            >
              <div className="w-5 h-5 rounded" style={{ backgroundColor: grade.color }} />
              <span className="text-gray-800 font-semibold">{grade.name}</span>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default GradeSelect;
