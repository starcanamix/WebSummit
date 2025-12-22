import { AgendaDTO } from "./agendaDTO";
import { User } from "./user.model";

export interface LectureFeedback {
    id: number;
    documentId: string;
    rating: number;
    comment: string;
    createdAt: string;
    updatedAt: string;
    agenda: AgendaDTO;
    user_id: number;
    user?: User;
}
