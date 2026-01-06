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
  angelType?: AngelType;
  technicalStyle?: TechnicalStyle;
  movementType?: MovementType;
}
