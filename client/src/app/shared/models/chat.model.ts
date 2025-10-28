import { ChatParticipant } from "./chatParticipant.model";
import { Message } from "./message.model";
import { User } from "./user.model";

export interface Chat {
    id: number;
    name: string;
    isGroup: boolean;
    isCompany: boolean;
    users: User[];
    adminId?: number;
    lastMessage: Message;
    lastReadMessage: Message;
    createdOn: string;
    newMessages: number;
    participants: ChatParticipant[]
}
