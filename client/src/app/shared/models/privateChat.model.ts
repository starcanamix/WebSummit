import { ChatUser } from "./chatUser.model";

export interface PrivateChat {
    id: number;
    name?: number;
    users: ChatUser[];
    isGroup: boolean;
    adminId?: number;
}
