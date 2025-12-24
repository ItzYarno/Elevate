import type { ClimbLocationResponse } from '../../../Types'

interface LocationBoxProps {
  location: ClimbLocationResponse;
  onClick: () => void;
  isActive: boolean;
}

const LocationBox = ({ location, onClick, isActive = false }: LocationBoxProps) => {
  return (
    <div className={`bg-secondary-background rounded-full border-2 ${isActive ? "border-white" : "border-tertiary-foreground"} justify-center w-fit py-2 px-4 cursor-pointer`} onClick={onClick}>
      <p>{location.name}</p>
    </div>
  )
}

export default LocationBox