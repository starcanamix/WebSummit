export interface UserProfile {
    id: number;
    firstName: string;
    lastName: string;
    email: string;
    jobTitle: string;
    company: string;
    department: string;
    officeLocation: string;
    position: string;
    profilePicture: number;
    profilePictureFile: string | null;
    mimeType: string;
}
