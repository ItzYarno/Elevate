import { Project } from './Project';
import { Session } from './Session';

interface Attempt {
  id?: number;
  projectId: number;
  sessionId: number;
  results: string;
  project?: Project;
  session?: Session;
}
