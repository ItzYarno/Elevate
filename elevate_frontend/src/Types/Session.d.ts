interface Session {
  id?: number;
  startSession?: string;
  endSession?: string;
  userId: number;
  climbLocationId: number;
  isActive: boolean;
  user?: User;
  climbLocation?: ClimbLocation;
}
