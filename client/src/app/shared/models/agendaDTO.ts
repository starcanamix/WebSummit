import { ParticipantDTO } from './participantDTO';

export class AgendaDTO {
    constructor(
        public id: number,
        public title: string,
        public description: string,
        public event_Time_Start: Date,
        public event_Time_End: Date,
        public presenter: string,
        public participants: ParticipantDTO[],
    ) {}
}
