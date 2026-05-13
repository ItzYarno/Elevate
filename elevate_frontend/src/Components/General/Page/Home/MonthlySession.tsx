import axios from "axios";
import { useEffect, useState } from "react"
import { useAuth } from "react-oidc-context";
import LoadingView from "../../../Layouts/Feedbacks/LoadingView";
import ErrorView from "../../../Layouts/Feedbacks/ErrorView";
import DownloadSessionYearlyPdf from "../../../DownloadSessionYearlyPdf";

const MonthlySession = () => {
    const { user } = useAuth();
    const [error, setError] = useState<string | null>();
    const [loading, setLoading] = useState<boolean>(true);
    const [sessions, setSessions] = useState<Session[]>([]);
    const [attempts, setAttempts] = useState<Attempt[]>([]);

    useEffect(() => {
        const fetchData = async () => {
            if (!user) {
                setError("Je moet ingelogt zijn!");
                setLoading(false);
                return;
            }

            try {
                const [sessionsResponse, attemptsResponse] = await Promise.all([
                    axios.get<Session[]>(import.meta.env.VITE_BASEURL_API+`/session/months/5`, {
                        headers: { 'Authorization': `Bearer ${user?.access_token}` }
                    }),
                    axios.get<Attempt[]>(import.meta.env.VITE_BASEURL_API+`/attempt`, {
                        headers: { 'Authorization': `Bearer ${user?.access_token}` }
                    })
                ]);
                setSessions(sessionsResponse.data);
                setAttempts(attemptsResponse.data);
                setError(null);
            } catch (err) {
                setError('Er ging iets mis bij het ophalen van de data');
            } finally {
                setLoading(false);
            }
        };
        fetchData();
    }, [user]);

    const getDayStatus = (date: Date) => {
        // Gebruik locale datum string voor vergelijking zonder timezone conversie
        const year = date.getFullYear();
        const month = date.getMonth();
        const day = date.getDate();
        
        const hasSession = sessions.some(s => {
            if (!s.startSession) return false;
            const sessionDate = new Date(s.startSession);
            return sessionDate.getFullYear() === year && 
                   sessionDate.getMonth() === month && 
                   sessionDate.getDate() === day;
        });

        const hasCompleted = attempts.some(attempt => {
            if (!attempt.session?.startSession) return false;
            const attemptDate = new Date(attempt.session.startSession);
            const isCompleted = attempt.results === 'Flash' || attempt.results === 'OnSight';
            return attemptDate.getFullYear() === year && 
                   attemptDate.getMonth() === month && 
                   attemptDate.getDate() === day && 
                   isCompleted;
        });

        return { hasSession, hasCompleted };
    };

    const getDayColor = (date: Date) => {
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        const checkDate = new Date(date);
        checkDate.setHours(0, 0, 0, 0);
        
        if (checkDate > today) return 'bg-tertiary-foreground opacity-30';
        
        const { hasSession, hasCompleted } = getDayStatus(date);
        if (hasCompleted) return 'bg-green-500';
        if (hasSession) return 'bg-blue-500';
        return 'bg-tertiary-foreground';
    };

    const getLast6Months = () => {
        const today = new Date();
        const months = [];
        
        for (let i = 5; i >= 0; i--) {
            const date = new Date(today.getFullYear(), today.getMonth() - i, 1);
            months.push({
                name: date.toLocaleDateString('nl-NL', { month: 'short' }),
                year: date.getFullYear(),
                month: date.getMonth()
            });
        }
        return months;
    };

    const getDaysInMonth = (year: number, month: number) => {
        const firstDay = new Date(year, month, 1);
        const lastDay = new Date(year, month + 1, 0);
        const days = [];
        
        for (let d = new Date(firstDay); d <= lastDay; d.setDate(d.getDate() + 1)) {
            days.push(new Date(d));
        }
        return days;
    };

    const months = getLast6Months();
    const climbedDays = sessions.length;

    return (
        <div className="bg-secondary-background rounded-lg p-6">
            <h3 className="text-white text-xl font-bold mb-6">
                Je ritme: {climbedDays} {climbedDays === 1 ? 'klimdag' : 'klimdagen'}
            </h3>
            
            {loading ? (
                <LoadingView message="Laden..." />
            ) : error ? (
                <ErrorView message={error} />
            ) : (
                <>
                    <div className="mb-6 overflow-x-auto pb-2">
                        <div className="flex gap-4">
                            {months.map((month, idx) => {
                                const days = getDaysInMonth(month.year, month.month);
                                return (
                                    <div key={idx} className="flex flex-col gap-2">
                                        <div className="text-sm font-medium text-white capitalize">
                                            {month.name}
                                        </div>
                                        <div className="grid grid-cols-7 gap-0.5">
                                            {days.map((day, dayIdx) => (
                                                <div
                                                    key={dayIdx}
                                                    className={`w-3 h-3 rounded-sm ${getDayColor(day)} hover:ring-2 hover:ring-white hover:scale-110 transition-all cursor-pointer`}
                                                    title={day.toLocaleDateString('nl-NL')}
                                                />
                                            ))}
                                        </div>
                                    </div>
                                );
                            })}
                        </div>
                    </div>

                    <div className="flex gap-6 text-sm">
                        <div className="flex items-center gap-2">
                            <div className="w-4 h-4 rounded-sm bg-tertiary-foreground"></div>
                            <span className="text-secondary-foreground">Geen sessie</span>
                        </div>
                        <div className="flex items-center gap-2">
                            <div className="w-4 h-4 rounded-sm bg-blue-500"></div>
                            <span className="text-secondary-foreground">Getraind</span>
                        </div>
                        <div className="flex items-center gap-2">
                            <div className="w-4 h-4 rounded-sm bg-green-500"></div>
                            <span className="text-secondary-foreground">Project gehaald</span>
                        </div>
                    </div>

                    {/* Download Session Button - consistent style */}
                    <div className="mt-4">
                        
                      <DownloadSessionYearlyPdf buttonText="Download Jaar Overzicht" className="w-full bg-background rounded-2xl px-4 py-3 cursor-pointer flex justify-center items-center text-white font-bold hover:bg-tertiary-background transition-colors" />
                    </div>
                </>
            )}
        </div>
    );
}

export default MonthlySession;