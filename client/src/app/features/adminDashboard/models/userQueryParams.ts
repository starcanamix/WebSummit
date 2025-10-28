export interface UserQueryParams {
    id?: number;
    email?: string;
    role?: string;
    company?: string;
    firstName?: string;
    lastName?: string;
    username?: string;
    pageIndex?: number;
    pageSize?: number;
    sortBy?: string;
    ascending?: boolean;
    approvalStatus?: number;
}
