export default function MonthlyRhythm() {
  // Create a simple calendar heatmap (7 days x ~5 weeks)
  const days = ['MA', 'DI', 'WO', 'DO', 'VR', 'ZA', 'ZO'];
  
  // Generate sample data for the calendar (0 = no session, 1 = trained, 2 = project achieved)
  const generateCalendarData = () => {
    const data = [];
    for (let week = 0; week < 5; week++) {
      const weekData = [];
      for (let day = 0; day < 7; day++) {
        const random = Math.random();
        if (random < 0.3) weekData.push(0); // No session
        else if (random < 0.8) weekData.push(1); // Trained
        else weekData.push(2); // Project achieved
      }
      data.push(weekData);
    }
    return data;
  };

  const calendarData = generateCalendarData();

  const getStatusColor = (status: number) => {
    if (status === 0) return 'bg-tertiary-background';
    if (status === 1) return 'bg-gray-600';
    return 'bg-low-green';
  };

  return (
    <div className="bg-secondary-background rounded-lg p-6">
      <h3 className="text-white text-xl font-bold mb-2">Je ritme deze maand</h3>
      <p className="text-secondary-foreground text-sm mb-4">
        Je was lekker bezig deze maand 💪
      </p>

      <div className="mb-6">
        <div className="flex items-center gap-3 mb-3">
          <span className="text-white font-bold">Copper Canyon</span>
          <span className="text-secondary-foreground">- 6B+</span>
        </div>

        <div className="mb-3">
          <p className="text-xs text-secondary-foreground mb-2">Slab - technisch - balans</p>
        </div>

        {/* Day labels */}
        <div className="flex gap-2 mb-2">
          <div className="w-8"></div>
          {days.map((day) => (
            <div key={day} className="w-4 text-xs text-secondary-foreground text-center">
              {day}
            </div>
          ))}
        </div>

        {/* Calendar grid */}
        <div className="space-y-1">
          {calendarData.map((week, weekIndex) => (
            <div key={weekIndex} className="flex gap-2 items-center">
              <span className="text-xs text-secondary-foreground w-8">
                {20 + weekIndex * 7}
              </span>
              {week.map((status, dayIndex) => (
                <div
                  key={dayIndex}
                  className={`w-4 h-4 rounded-sm ${getStatusColor(status)}`}
                />
              ))}
            </div>
          ))}
        </div>
      </div>

      {/* Legend */}
      <div className="flex gap-6 text-xs">
        <div className="flex items-center gap-2">
          <div className="w-4 h-4 rounded-sm bg-tertiary-background"></div>
          <span className="text-secondary-foreground">Geen sessie</span>
        </div>
        <div className="flex items-center gap-2">
          <div className="w-4 h-4 rounded-sm bg-gray-600"></div>
          <span className="text-secondary-foreground">Getraind</span>
        </div>
        <div className="flex items-center gap-2">
          <div className="w-4 h-4 rounded-sm bg-low-green"></div>
          <span className="text-secondary-foreground">Project gehaald</span>
        </div>
      </div>
    </div>
  );
}
