export class ParticipantDTO {
    constructor(
        public id: number,
        public username: string,
        public email: string,
        public name: string,
        public surname: string,
    ) {}
}
