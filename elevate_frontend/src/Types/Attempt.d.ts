interface Attempt {
  id?: number;
  projectId: number;
  sessionId: number;
  results: string;
  project?: Project;
  session?: Session;
}
