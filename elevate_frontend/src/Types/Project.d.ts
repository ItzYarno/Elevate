interface Project {
  id?: number;
  dateStarted?: string;
  dateFinished?: string;
  userId: number;
  routeId: number;
  user?: User;
  route?: Route;
}
