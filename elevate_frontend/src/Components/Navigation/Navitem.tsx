interface NavItemProps {
  isActive: boolean;
  icon: string;
}

export const Navitem = ({isActive=false, icon} : NavItemProps) => {
  return (
    <div className={`${isActive ? "bg-active-icon-brown" : "bg-icon-brown"} w-15 h-15 rounded-2xl p-2 flex items-center`}>
      <img src={icon}></img>
    </div>
  )
}
