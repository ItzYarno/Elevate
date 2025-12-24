interface UserResponse {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  displayName?: string;
  createdAt: string;
}

interface UserRequest {
  email: string;
  password: string;
  firstName?: string;
  lastName?: string;
  displayName?: string;
}
