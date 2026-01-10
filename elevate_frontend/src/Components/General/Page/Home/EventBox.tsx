import { Calendar, ClockCircle, MapPoint } from "@solar-icons/react";

interface EventBoxProps {
    climbEvent: climbEvent;
    locationName: string;
}

const EventBox = ({ climbEvent, locationName }: EventBoxProps) => {
    const formatDate = (date: Date) => {
        const eventDate = new Date(date);
        return eventDate.toLocaleDateString('nl-BE', {
            day: 'numeric',
            month: 'short',
            year: 'numeric'
        });
    };

    const formatTime = (date: Date) => {
        const eventDate = new Date(date);
        return eventDate.toLocaleTimeString('nl-BE', {
            hour: '2-digit',
            minute: '2-digit'
        });
    };

    const getTimeRange = () => {
        const startDate = new Date(climbEvent.dateTime);
        const endDate = new Date(startDate.getTime() + climbEvent.duration * 60000);
        
        return `${formatTime(startDate)} - ${formatTime(endDate)}`;
    };

    return (
        <div className="bg-secondary-background hover:bg-tertiary-background rounded-lg p-3 transition-all cursor-pointer border border-gray-700 hover:border-gray-500">
            <div className="flex justify-between items-start mb-2">
                <div className="flex-1">
                    <h3 className="text-white font-semibold text-base mb-1">{climbEvent.Name}</h3>
                    <div className="flex items-center gap-1.5 text-low-green text-xs font-medium">
                        <MapPoint size={14} />
                        <span>{locationName}</span>
                    </div>
                </div>
                <span className="text-xs text-secondary-foreground bg-tertiary-background px-2 py-1 rounded">
                    {climbEvent.duration}min
                </span>
            </div>
            
            <div className="space-y-1.5 text-sm">
                <div className="flex items-center gap-2 text-secondary-foreground">
                    <Calendar size={16} />
                    <span>{formatDate(climbEvent.dateTime)}</span>
                </div>
                
                <div className="flex items-center gap-2 text-secondary-foreground">
                    <ClockCircle size={16} />
                    <span>{getTimeRange()}</span>
                </div>
            </div>
            
            {climbEvent.discription && (
                <p className="text-secondary-foreground text-xs mt-2 pt-2 border-t border-gray-700 line-clamp-2">
                    {climbEvent.discription}
                </p>
            )}
        </div>
    );
}

export default EventBox