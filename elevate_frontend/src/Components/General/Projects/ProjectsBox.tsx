import { useState, useEffect } from 'react';
import axios from 'axios';
import { useAuth } from 'react-oidc-context';
import { getAngelTypeIcon } from '../../../utils/enumHelpers';

const API_BASE_URL = 'http://localhost:5044';

interface ActiveProjectBoxProps {
    project: Project;
    onClick: () => void;
}

const ProjectsBox = ({onClick, project} : ActiveProjectBoxProps) => {
  const { user } = useAuth();
  const [tryCount, setTryCount] = useState<number>(0);
  const [loading, setLoading] = useState<boolean>(false);
  const gradeColor = project.route?.grade?.color || '#22c55e';

  useEffect(() => {
    if (project.id) {
      fetchAttempts();
    }
  }, [project.id]);

  const fetchAttempts = async () => {
    if (!user?.access_token || !project.id) return;
    
    setLoading(true);
    try {
      const response = await axios.get<Attempt[]>(
        `${API_BASE_URL}/attempt/project/${project.id}`,
        {
          headers: {
            'Authorization': `Bearer ${user.access_token}`,
            'Content-Type': 'application/json',
          }
        }
      );
      setTryCount(response.data.length);
    } catch (err) {
      console.error('Error fetching attempts:', err);
      setTryCount(0);
    } finally {
      setLoading(false);
    }
  };
  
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
          <span className='text-xl'>{getAngelTypeIcon(project.route?.angelType)}</span>
          <h3 className='text-white font-semibold text-lg'>{project.route?.name}</h3>
          <span className='text-gray-400 text-sm'>{project.route?.grade?.name}</span>
        </div>
        <p className='text-gray-400 text-sm'>
          {project.route?.climbLocation?.name || 'Slab'} - {loading ? 'Loading...' : `${tryCount} try's`}
        </p>
      </div>
    </div>
  )
}

export default ProjectsBox