import { ClimbVariant } from './ClimbVariant';

interface ClimbLocationResponse {
  id: number;
  name: string;
  adres: string;
  type: ClimbVariant;
}

interface ClimbLocationRequest {
  name: string;
  adres: string;
  type: ClimbVariant;
}
