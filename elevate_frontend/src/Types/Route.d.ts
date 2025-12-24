import { GradeResponse } from './Grade';
import { ClimbLocationResponse } from './ClimbLocation';

interface RouteResponse {
  id: number;
  grade: GradeResponse;
  climbLocation: ClimbLocationResponse;
  name: string;
  createAt?: string;
  posX: number;
  posY: number;
}

export interface RouteRequest {
  gradeId: number;
  climbLocationId: number;
  name: string;
  createAt?: string;
  posX: number;
  posY: number;
}
