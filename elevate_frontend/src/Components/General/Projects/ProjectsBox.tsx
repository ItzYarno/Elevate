interface ActiveProjectBoxProps {
    project: Project;
    onClick: () => void;
}

const ProjectsBox = ({onClick, project} : ActiveProjectBoxProps) => {
  const gradeColor = project.route?.grade?.color || '#22c55e';
  
  const tryCount = project.route?.name ? 16 : 0;
  
  return (
    <div 
      onClick={onClick}
      className='bg-background border border-secondary-foreground rounded-2xl p-4 flex gap-3 cursor-pointer hover:border-gray-500 transition-colors'
    >
      <div 
        className='w-2 rounded-full flex-shrink-0'
        style={{ backgroundColor: gradeColor }}
      ></div>
      
      <div className='flex-1'>
        <div className='flex items-center gap-2 mb-1'>
          <h3 className='text-white font-semibold text-lg'>{project.route?.name}</h3>
          <span className='text-gray-400 text-sm'>{project.route?.grade?.name}</span>
        </div>
        <p className='text-gray-400 text-sm'>
          {project.route?.climbLocation?.name || 'Slab'} - {tryCount} try's
        </p>
      </div>
    </div>
  )
}

export default ProjectsBox