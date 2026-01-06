interface RecentProjectsProps {
    project: Project;
    onClick?: () => void;
}

const RecentProjectBox = ({ project, onClick }: RecentProjectsProps) => {
    return (
        <div className="bg-background rounded-2xl">
            <button className="w-full"  onClick={onClick}>
                <div className="text-left">

                    <div className="flex-1">
                        <div className="flex items-center gap-2 mb-1">
                            <span className="text-white font-bold text-xl">{project.route?.name}</span>
                            <span className="text-secondary-foreground text-xl">- {project.route?.grade?.name}</span>
                        </div>
                        <p className="text-md text-secondary-foreground mb-2">
                            {project.route?.angelType} - {project.route?.movementType} - {project.route?.technicalStyle}
                        </p>
                    </div>
                </div>
            </button>
        </div>
    )
}

export default RecentProjectBox