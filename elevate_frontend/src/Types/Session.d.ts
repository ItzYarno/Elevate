import { UserResponse } from './User';
import { ClimbLocationResponse } from './ClimbLocation';

interface SessionResponse {
  id: number;
  startSession?: string;
  endSession?: string;
  userId: number;
  climbLocationId: number;
  user: UserResponse;
  climbLocation: ClimbLocationResponse;
}

export interface SessionRequest {
  userId: number;
  climbLocationId: number;
  startSession?: string;
  endSession?: string;
}
