import { AltArrowDown } from "@solar-icons/react";
import { useState, useRef, useEffect } from "react";
import { createPortal } from "react-dom";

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
    const buttonRef = useRef<HTMLButtonElement>(null);
    const [dropdownPosition, setDropdownPosition] = useState({ top: 0, left: 0, width: 0 });

    useEffect(() => {
        if (isOpen && buttonRef.current) {
            const rect = buttonRef.current.getBoundingClientRect();
            setDropdownPosition({
                top: rect.bottom + window.scrollY + 8,
                left: rect.left + window.scrollX,
                width: rect.width
            });
        }
    }, [isOpen]);

    useEffect(() => {
        const handleClickOutside = (event: MouseEvent) => {
            if (buttonRef.current && !buttonRef.current.contains(event.target as Node)) {
                const dropdown = document.getElementById('results-dropdown-portal');
                if (dropdown && !dropdown.contains(event.target as Node)) {
                    setIsOpen(false);
                }
            }
        };

        if (isOpen) {
            document.addEventListener('mousedown', handleClickOutside);
        }

        return () => {
            document.removeEventListener('mousedown', handleClickOutside);
        };
    }, [isOpen]);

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
                ref={buttonRef}
                className="bg-secondary-background rounded-2xl p-3 w-full text-left cursor-pointer"
                onClick={() => setIsOpen(!isOpen)}
                type="button"
            >
                <div className="flex flex-row justify-between items-center">
                    <p className="text-white">{getSelectedLabel()}</p>
                    <AltArrowDown className={`transition-transform ${isOpen ? 'rotate-180' : ''}`} />
                </div>
            </button>
            {isOpen && createPortal(
                <div
                    id="results-dropdown-portal"
                    className='fixed z-[9999] flex flex-col bg-secondary-background border border-tertiary-background rounded-lg shadow-lg'
                    style={{ 
                        top: `${dropdownPosition.top}px`,
                        left: `${dropdownPosition.left}px`,
                        width: `${dropdownPosition.width}px`,
                        maxHeight: '280px'
                    }}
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
                </div>,
                document.body
            )}
        </div>
    );
};

export default ResultsDropdown;
