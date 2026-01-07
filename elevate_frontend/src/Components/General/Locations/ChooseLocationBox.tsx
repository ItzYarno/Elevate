interface ChooseLocationBoxProps {
  location: ClimbLocation;
  isSelected: boolean;
  onClick: () => void;
  disabled?: boolean;
}

const ChooseLocationBox = ({ location, isSelected, onClick, disabled = false }: ChooseLocationBoxProps) => {
  return (
    <button
      onClick={onClick}
      disabled={disabled}
      className={`w-full p-4 rounded-lg border-2 transition-all text-left
        ${
          isSelected
            ? 'border-indigo-600 bg-background'
            : 'border-tertiary-foreground hover:border-secondary-foreground hover:bg-tertiary-background'
        }
        ${disabled ? 'opacity-50 cursor-not-allowed' : 'cursor-pointer'}
      `}
    >
      <div className="flex items-center justify-between">
        <div>
          <h3 className="font-semibold text-white text-lg">
            {location.name}
          </h3>
          <p className="text-secondary-foreground text-sm">{location.adres}</p>
          <p className="text-tertiary-foreground text-xs mt-1">
            Type: {location.type}
          </p>
        </div>
        {isSelected && (
          <div className="w-6 h-6 bg-indigo-600 rounded-full flex items-center justify-center">
            <svg
              className="w-4 h-4 text-white"
              fill="none"
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth="2"
              viewBox="0 0 24 24"
              stroke="currentColor"
            >
              <path d="M5 13l4 4L19 7"></path>
            </svg>
          </div>
        )}
      </div>
    </button>
  );
};

export default ChooseLocationBox;
