import { NavLink } from "react-router-dom";

interface NavItemProps {
  isActive: boolean;
  icon: string;
  destination: string;
  // onClick() => void:
}

export const Navitem = ({isActive=false, icon, destination} : NavItemProps) => {
  return (
    <div className={`${isActive ? "bg-active-icon-brown" : "bg-icon-brown"} w-15 h-15 rounded-2xl p-2 flex items-center`}>
      
      <NavLink to={destination}><img src={icon}/></NavLink>
    </div>
  )
}
