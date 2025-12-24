import ClimbingLevel from "../Components/General/Page/Home/ClimbingLevel";
import MonthlyRhythm from "../Components/General/Page/Home/MonthlyRhythm";
import CurrentProjects from "../Components/General/Page/Home/CurrentProjects";
import TodayClimbing from "../Components/General/Page/Home/TodayClimbing";
import NextGoal from "../Components/General/Page/Home/NextGoal";

export default function Home() {
  return (
    <div className="p-6 h-full">
      <h1 className="text-2xl text-white font-bold mb-6">Climbing dashboard</h1>
      
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Left column - Main content (2/3) */}
        <div className="lg:col-span-2 space-y-6">
          <ClimbingLevel />
          <MonthlyRhythm />
          <CurrentProjects />
        </div>
        
        {/* Right column - Sidebar (1/3) */}
        <div className="space-y-6">
          <TodayClimbing />
          <NextGoal />
        </div>
      </div>
    </div>
  );
}