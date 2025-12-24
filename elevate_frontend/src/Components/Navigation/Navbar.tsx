import loogooo from "../../assets/Loogooo.png"
import image8 from "../../assets/image 8.svg"
import image25 from "../../assets/Frame 24.svg"
import naamloos from "../../assets/Naaamloos 1.svg"
import naamloos2 from "../../assets/Naamlooss 2.svg"


import { Navitem } from "./Navitem"

const Navbar = () => {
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
            <div className="justify-items-center mb-4">
                <div className={`w-15 h-15 rounded-2xl p-2 flex items-center`}>
                    <img src={image25}></img>
                </div>
            </div>
        </div>
    )
}

export default Navbar