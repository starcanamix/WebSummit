import { NotificationType } from "../enums/notificationType.enum";

export interface AddNotificationDTO {
  userId: number;
  title: string;
  message: string;
  notificationType: NotificationType;
  isRead: boolean;
  recievedAt: Date;
  chatId: number;
}
