import { Grade } from './Grade';
import { ClimbLocation } from './ClimbLocation';

interface Route {
  id?: number;
  gradeId?: number;
  climbLocationId?: number;
  grade?: Grade;
  climbLocation?: ClimbLocation;
  name: string;
  createAt?: string;
  posX: number;
  posY: number;
}
