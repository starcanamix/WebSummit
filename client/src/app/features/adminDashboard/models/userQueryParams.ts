export interface UserQueryParams {
    id?: number;
    email?: string;
    role?: string;
    firstName?: string;
    lastName?: string;
    pageIndex?: number;
    pageSize?: number;
    sortBy?: string;
    ascending?: boolean;
    approvalStatus?: number;
}
