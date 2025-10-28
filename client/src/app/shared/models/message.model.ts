import { UserDto } from "./userDto.model";

export interface Message {
    id: number;
    sender: UserDto;
    content: string;
    timestamp: string;
    chatId: number;
}
