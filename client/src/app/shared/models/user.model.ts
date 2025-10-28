import { WritableSignal } from "@angular/core";

export enum UserApprovalStatus {
    Disapproved = 0,
    Approved = 1,
    Pending = 2,
}

export interface User {
    id: number;
    firstName: string;
    lastName: string;
    company: string;
    email: string;
    role: 'Admin' | 'User';
    isApproved: boolean;
    createdOn: string;
    approvalStatus: number;
    initialApprovalStatus: number;
    editingStatus?: WritableSignal<boolean>;
    profilePicture: string | null,
}
