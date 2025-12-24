import { UserResponse } from './User';
import { RouteResponse } from './Route';

interface ProjectResponse {
  id: number;
  dateStarted: string;
  dateFinished?: string;
  userId: number;
  routeId: number;
  user: UserResponse;
  route: RouteResponse;
}

export interface ProjectRequest {
  userId: number;
  routeId: number;
  dateStarted?: string;
  dateFinished?: string;
}
