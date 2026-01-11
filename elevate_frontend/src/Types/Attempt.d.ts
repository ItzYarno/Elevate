interface Attempt {
  id?: number;
  projectId: number;
  sessionId?: number;
  results: string;
  attemptNumber: number;
  attemptDate: Date; 
  project?: Project;
  session?: Session;
}
