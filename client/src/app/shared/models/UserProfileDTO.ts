export class UserProfileDTO {
    constructor(
        public id: number,
        public firstName: string,
        public lastName: string,
        public email: string,
        public jobTitle: string,
        public company: string,
        public department: string,
        public officeLocation: string,
        public position: string,
        public profilePicture: number,
        public profilePictureFile: string | null,
        public mimeType:  string,
    ) {}
}
