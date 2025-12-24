export default function CurrentProjects() {
  return (
    <div className="bg-secondary-background rounded-lg p-6">
      <div className="flex items-center justify-between mb-6">
        <h3 className="text-white text-xl font-bold flex items-center gap-2">
          <span>🏔️</span>
          Waar je nu aan werkt
        </h3>
        <button className="text-secondary-foreground text-sm hover:text-white">
          Bekijk alles →
        </button>
      </div>

      <div className="space-y-4">
        {/* Project item */}
        <div className="flex items-center gap-4">
          <div className="w-12 h-12 bg-tertiary-background rounded-lg flex items-center justify-center">
            <span className="text-2xl">🏔️</span>
          </div>
          
          <div className="flex-1">
            <div className="flex items-center gap-2 mb-1">
              <span className="text-white font-bold">Copper Canyon</span>
              <span className="text-secondary-foreground">- 6B+</span>
            </div>
            
            <p className="text-xs text-secondary-foreground mb-2">
              Slab - technisch - balans
            </p>
            
            {/* Progress bar */}
            <div className="relative w-full h-2 bg-tertiary-background rounded-full overflow-hidden">
              <div 
                className="absolute left-0 top-0 h-full bg-low-green rounded-full"
                style={{ width: '60%' }}
              />
            </div>
          </div>
          
          <span className="text-white font-bold text-lg">60%</span>
        </div>
      </div>
    </div>
  );
}
