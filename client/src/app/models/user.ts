export interface UserListDto {
  userId: string;
  fullName: string;
  email: string;
  role: string;
  createdAt: string;
}

export interface UserCreateRequest {
  fullName: string;
  email: string;
  password: string;
  role: string;
}

export interface UserUpdateRequest {
  fullName: string;
  email: string;
  role: string;
}

export interface ChangePasswordRequest {
  oldPassword?: string;
  newPassword: string;
}
export interface UserDropdownDto {
  userId: string;
  fullName: string;
}

