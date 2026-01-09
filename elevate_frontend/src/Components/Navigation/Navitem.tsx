import { NavLink } from "react-router-dom";

interface NavItemProps {
  icon: string;
  destination: string;
}

export const Navitem = ({icon, destination} : NavItemProps) => {
  return (
    <NavLink to={destination} className="block">
      {({ isActive }) => (
        <div className={`${isActive ? "bg-active-icon-brown" : "bg-icon-brown"} w-15 h-15 rounded-2xl p-2 flex items-center`}>
          <img src={icon}/>
        </div>
      )}
    </NavLink>
  )
}
