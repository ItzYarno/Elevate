import ProjectsBox from './ActiveProjectsBox';

interface ProjectsListingProps {
    projects: Project[];
    location: ClimbLocation;
}

const ProjectsListing = ({ projects, location }: ProjectsListingProps) => {
    const activeProjects = projects.filter(project => !project.dateFinished).filter(project => project.route?.climbLocation?.id === location.id);
    const completedProjects = projects.filter(project => project.dateFinished).filter(project => project.route?.climbLocation?.id === location.id);

    return (
        <div>
            <p className="text-xl text-white font-bold mb-4">Active projecten</p>
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 mb-8">
                {activeProjects.map((project) => (
                    <ProjectsBox
                        key={project.id}
                        project={project}
                        onClick={() => console.log('Project clicked:', project)}
                    />
                ))}
            </div>
            <p className="text-xl text-white font-bold mb-4">Completed projecten</p>
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                {completedProjects.map((project) => (
                    <ProjectsBox
                        key={project.id}
                        project={project}
                        onClick={() => console.log('Project clicked:', project)}
                    />
                ))}
            </div>
        </div>
    )
}

export default ProjectsListing