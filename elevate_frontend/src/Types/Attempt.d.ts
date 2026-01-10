interface Attempt {
  id?: number;
  projectId: number;
  sessionId?: number;
  results: string;
  attemptNumber: number;
  project?: Project;
  session?: Session;
}
