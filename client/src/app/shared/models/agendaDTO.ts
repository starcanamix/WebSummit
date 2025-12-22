import { LectureFeedback } from './lectureFeedback.model';
import { ParticipantDTO } from './participantDTO';

export interface AgendaDTO {
     id: number;
     documentId: string;
     title: string;
     description: string;
     event_Time_Start: Date;
     event_Time_End: Date;
     presenter: string;
     participants: ParticipantDTO[];
     about_Presenter: string;
     picture: PictureModel;
     isLecture: boolean;
     averageRating?: number;
}

class PictureModel {
    constructor(
        public url: string,
    ){}
}
