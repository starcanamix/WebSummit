import { User } from '../../../shared/models/user.model';

export interface LoginResponse {
    token: string;
    user: User;
}
