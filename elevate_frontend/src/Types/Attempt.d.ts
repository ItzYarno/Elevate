import { ProjectResponse } from './Project';
import { SessionResponse } from './Session';

interface AttemptResponse {
  id: number;
  projectId: number;
  sessionId: number;
  results: string;
  project: ProjectResponse;
  session: SessionResponse;
}

interface AttemptRequest {
  projectId: number;
  sessionId: number;
  results: string;
}
