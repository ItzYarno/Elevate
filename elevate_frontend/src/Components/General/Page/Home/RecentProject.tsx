interface RecentProjectsProps {
    project: Project
}

const RecentProject = ({ project} : RecentProjectsProps) => {
    return (
        <div className="bg-background p-3 rounded-2xl">
            <div className="flex items-center">

                <div className="flex-1">
                    <div className="flex items-center gap-2 mb-1">
                        <span className="text-white font-bold">{project.route?.name}</span>
                        <span className="text-secondary-foreground">- {project.route?.grade?.name}</span>
                    </div>

                    <p className="text-xs text-secondary-foreground mb-2">
                        Slab - technisch - balans
                    </p>
                </div>
            </div>
        </div>
    )
}

export default RecentProject