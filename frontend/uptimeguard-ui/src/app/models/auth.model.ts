export interface LoginRequest {
  usernameOrEmail: string;
  password: string;
}

export interface AdminProfile {
  id: number;
  username: string;
  email: string;
  createdAt: string;
}

export interface AuthResponse {
  accessToken: string;
  expiresAtUtc: string;
  admin: AdminProfile;
}
