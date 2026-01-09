import loogooo from "../../assets/Loogooo.png"
import image8 from "../../assets/image 8.svg"
import image25 from "../../assets/Frame 24.svg"
import naamloos from "../../assets/Naaamloos 1.svg"
import naamloos2 from "../../assets/Naamlooss 2.svg"

import { Navitem } from "./Navitem"
import { useState, useRef, useEffect } from "react"
import { useAuth } from "react-oidc-context"
import { Logout2 } from "@solar-icons/react"

const Navbar = () => {
    const [isDropdownOpen, setIsDropdownOpen] = useState(false);
    const dropdownRef = useRef<HTMLDivElement>(null);
    const { signoutRedirect } = useAuth();

    // Close dropdown when clicking outside
    useEffect(() => {
        const handleClickOutside = (event: MouseEvent) => {
            if (dropdownRef.current && !dropdownRef.current.contains(event.target as Node)) {
                setIsDropdownOpen(false);
            }
        };

        document.addEventListener('mousedown', handleClickOutside);
        return () => {
            document.removeEventListener('mousedown', handleClickOutside);
        };
    }, []);

    const handleLogout = () => {
        signoutRedirect();
    };

    return (
        <div className="bg-secondary-background w-[7%] rounded-r-3xl h-screen flex flex-col justify-between">
            <div>
                <img src={loogooo} className="p-5" />
                <hr className="mx-3 border-tertiary-foreground border-2" />
                <div className="space-y-2 mt-5 justify-items-center">
                    <Navitem destination="" isActive={true} icon={image8} />
                    <Navitem destination="projects" isActive={false} icon={naamloos} />
                    <Navitem destination="Locations" isActive={false} icon={naamloos2} />
                </div>
            </div>
            <div className="justify-items-center mb-4 relative m-5" ref={dropdownRef}>
                <div 
                    onClick={() => setIsDropdownOpen(!isDropdownOpen)}
                    className="hover: cursor-pointer"
                >
                    <img src={image25} alt="Profile" />
                </div>
                
                {isDropdownOpen && (
                    <div className="absolute bottom-0 left-full ml-2 bg-secondary-background rounded-lg shadow-lg overflow-hidden whitespace-nowrap">
                        <button
                            onClick={handleLogout}
                            className="px-4 py-3 text-white hover:bg-tertiary-background transition-colors flex items-center gap-2 cursor-pointer"
                        >
                            <Logout2/>
                            Uitloggen
                        </button>
                    </div>
                )}
            </div>
        </div>
    )
}

export default Navbar