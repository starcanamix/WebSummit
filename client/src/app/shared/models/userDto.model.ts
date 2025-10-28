export interface UserDto {
    id: number;
    firstName: string;
    lastName: string;
    email: string;
    role: 'Admin' | 'User';
    profilePicture: string | null,
}
