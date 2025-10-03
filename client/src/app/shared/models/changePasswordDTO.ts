export class ChangePasswordDTO {
    constructor(
        public userId: number,
        public currentPassword: string,
        public newPassword: string
    ) {}
}
