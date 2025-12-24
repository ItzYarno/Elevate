export default function TodayClimbing() {
  return (
    <div className="bg-secondary-background rounded-lg p-6">
      <h3 className="text-white text-xl font-bold mb-2">Vandaag klimmen?</h3>
      <p className="text-secondary-foreground text-sm mb-4">
        Log je sessie of pak een project.
      </p>
      
      <button className="w-full bg-low-green hover:bg-high-green text-background font-bold py-3 px-4 rounded-lg transition-colors">
        + Nieuwe sessie
      </button>
    </div>
  );
}
