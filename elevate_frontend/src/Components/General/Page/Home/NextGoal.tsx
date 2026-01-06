export default function NextGoal() {
  return (
    <div className="space-y-4">
      {/* First goal */}
      <div className="bg-secondary-background rounded-lg p-6">
        <div className="flex items-center gap-2 mb-2">
          <span className="text-2xl">🏔️</span>
          <h3 className="text-white text-lg font-bold">Volgend doel</h3>
        </div>
        <p className="text-secondary-foreground text-sm mb-3">Op weg naar U9</p>
        
        {/* Progress bar */}
        <div className="relative w-full h-3 bg-tertiary-background rounded-full overflow-hidden">
          <div 
            className="absolute left-0 top-0 h-full bg-low-green rounded-full"
            style={{ width: '70%' }}
          />
        </div>
      </div>

      {/* Second goal */}
      <div className="bg-secondary-background rounded-lg p-6">
        <div className="flex items-center gap-2 mb-2">
          <span className="text-2xl">🏔️</span>
          <h3 className="text-white text-lg font-bold">Volgend doel</h3>
        </div>
        <p className="text-secondary-foreground text-sm mb-3">Op weg naar U9</p>
        
        {/* Progress bar */}
        <div className="relative w-full h-3 bg-tertiary-background rounded-full overflow-hidden">
          <div 
            className="absolute left-0 top-0 h-full bg-low-green rounded-full"
            style={{ width: '45%' }}
          />
        </div>
      </div>
    </div>
  );
}
