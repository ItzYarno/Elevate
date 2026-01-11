import { AltArrowDown } from "@solar-icons/react";
import { useState, useEffect } from "react";

interface ResultsDropdownProps {
    onResultSelected?: (result: string) => void;
    selectedValue?: string;
}

const ATTEMPT_RESULT_TYPES = [
    { value: 'Fail', label: 'Fail' },
    { value: 'Finished', label: 'Finished' },
    { value: 'Progress', label: 'Progress' },
    { value: 'Flash', label: 'Flash' },
    { value: 'OnSight', label: 'OnSight' },
];

const ResultsDropdown = ({ onResultSelected, selectedValue }: ResultsDropdownProps) => {
    const [isOpen, setIsOpen] = useState<boolean>(false);
    const [selectedResult, setSelectedResult] = useState<string>(selectedValue || '');

    useEffect(() => {
        if (selectedValue) {
            setSelectedResult(selectedValue);
        }
    }, [selectedValue]);

    const handleSelectResult = (value: string) => {
        setSelectedResult(value);
        setIsOpen(false);
        if (onResultSelected) {
            onResultSelected(value);
        }
    };

    const getSelectedLabel = () => {
        const selected = ATTEMPT_RESULT_TYPES.find(type => type.value === selectedResult);
        return selected ? selected.label : 'Selecteer resultaat type...';
    };

    return (
        <div className="relative w-full">
            <button
                className="bg-secondary-background rounded-2xl p-3 w-full text-left cursor-pointer"
                onClick={() => setIsOpen(!isOpen)}
                type="button"
            >
                <div className="flex flex-row justify-between items-center">
                    <p className="text-white">{getSelectedLabel()}</p>
                    <AltArrowDown className={`transition-transform ${isOpen ? 'rotate-180' : ''}`} />
                </div>
            </button>
            {isOpen && (
                <div
                    className='absolute z-60 flex flex-col bg-secondary-background border border-tertiary-background w-full rounded-lg shadow-lg bottom-full mb-2'
                    style={{ maxHeight: '280px' }}
                >
                    <div className='max-h-70 overflow-y-auto'>
                        <div className='p-2'>
                            {ATTEMPT_RESULT_TYPES.map((type) => (
                                <button
                                    key={type.value}
                                    onClick={() => handleSelectResult(type.value)}
                                    className='w-full text-left p-2 hover:bg-tertiary-background rounded-lg transition-colors text-white cursor-pointer'
                                >
                                    {type.label}
                                </button>
                            ))}
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default ResultsDropdown;
