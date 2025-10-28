import { User } from "../../../shared/models/user.model";

export interface CreateChatQuery {
  chatName: string;
  adminId: number;
  participants: User[];
}
