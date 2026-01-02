import { User } from './User';
import { ClimbLocation } from './ClimbLocation';

interface Session {
  id?: number;
  startSession?: string;
  endSession?: string;
  userId: number;
  climbLocationId: number;
  user?: User;
  climbLocation?: ClimbLocation;
}
