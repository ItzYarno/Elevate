interface RecentProjectsProps {
    project: Project;
    onClick?: () => void;
}

const RecentProjectBox = ({ project, onClick }: RecentProjectsProps) => {
    const gradeColor = project.route?.grade?.color;

    return (
        <button className="bg-background rounded-2xl px-4 py-1 w-full cursor-pointer flex flex-row justify-between items-center" onClick={onClick}>
            <div className="text-left flex-1">
                <div className="flex items-center gap-2">
                    <span className="text-white font-bold text-xl">{project.route?.name}</span>
                </div>
                <p className="text-md text-secondary-foreground mb-2">
                    {project.route?.angelType} - {project.route?.movementType} - {project.route?.technicalStyle}
                </p>
            </div>
            <span
                className={`text-xl bg-white w-11 h-11 rounded-full flex items-center justify-center ${!gradeColor && 'text-tertiary-foreground'}`}
                style={gradeColor ? { color: gradeColor } : undefined}
            >
                {project.route?.grade?.name}
            </span>
        </button>
    )
}

export default RecentProjectBox