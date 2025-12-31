import axios from 'axios';

const MediumLevel = axios.get("/")

export default function ClimbingLevel() {
  return (
    <div className="bg-secondary-background rounded-lg p-6">
      <h2 className="text-5xl font-bold text-white mb-2">U7-U8</h2>
      <p className="text-secondary-foreground text-sm mb-4">Je huidige klimniveau</p>
      
      <div className="flex items-center gap-2 mb-6">
        <span className="text-low-green text-2xl">↗</span>
        <span className="text-white text-sm">+1 niveau in 2 maanden</span>
      </div>
      
      <div className="flex gap-6">
        <div>
          <span className="text-white text-2xl font-bold">23</span>
          <span className="text-secondary-foreground text-sm ml-2">routes afgerond</span>
        </div>
        <div>
          <span className="text-white text-2xl font-bold">8</span>
          <span className="text-secondary-foreground text-sm ml-2">actieve projecten</span>
        </div>
      </div>
    </div>
  );
}
