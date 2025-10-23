import { AuthService } from './../../../../shared/services/authService/auth.service';
import { Component, DestroyRef, inject, signal, WritableSignal } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { User } from '../../../../shared/models/user.model';
import { PageEvent } from '@angular/material/paginator';
import { FormControl } from '@angular/forms';
import { UserService } from '../../../../shared/services/userService/user.service';
import { UserQueryParams } from '../../models/userQueryParams';
import { SortableUserColumn } from '../../models/sortableUserColumn';
import { MatDialog } from '@angular/material/dialog';
import { LoaderService } from '../../../../shared/services/loaderService/loader.service';
import { SharedImportsModule } from '../../../../shared/modules/sharedImports.module';
import { ConfirmationDialogComponent } from '../../../../shared/components/confirmationDialog/confirmationDialog.component';
import { TranslateService } from '../../../../core/internationalization/translate.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subscription } from 'rxjs';

@Component({
    selector: 'app-admin-dashboard.component',
    imports: [SharedImportsModule],
    templateUrl: './adminDashboard.component.html',
    styleUrl: './adminDashboard.component.scss',
})
export class AdminDashboardComponent {
    private snackBar: MatSnackBar = inject(MatSnackBar);
    private userService: UserService = inject(UserService);
    public matDialog: MatDialog = inject(MatDialog);
    private authService: AuthService = inject(AuthService);

    public sortBy: WritableSignal<string> = signal<string>('createdAt');
    public ascending: WritableSignal<boolean> = signal<boolean>(true);
    public approvalStatus: WritableSignal<number> = signal<number>(0);
    public loaderService: LoaderService = inject(LoaderService);

    public users: WritableSignal<User[]> = signal<User[]>([]);
    public totalCount: WritableSignal<number> = signal<number>(0);
    public pageIndex: WritableSignal<number> = signal<number>(1);
    public pageSize: WritableSignal<number> = signal<number>(10);
    public firstNameFilter: WritableSignal<string> = signal<string>('');
    public lastNameFilter: WritableSignal<string> = signal<string>('');
    public emailFilter: WritableSignal<string> = signal<string>('');
    public roleFilter: WritableSignal<string> = signal<string>('');
    public isLoading: WritableSignal<boolean> = signal<boolean>(false);
    private destroyRef = inject(DestroyRef);

    public roleControl = new FormControl('');
    private readonly translateService: TranslateService = inject(TranslateService);

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }
    statusLabels: { [key: number]: string } = {};
    ngOnInit(): void {
        this.translateService.languageChanges$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe((lang) => {
                this.statusLabels = {
                    0: this.translateService.translate('Disapproved'),
                    1: this.translateService.translate('Approved'),
                    2: this.translateService.translate('Pending'),
                };

                this.loadUsers();
            });
    }

    loadUsers(): void {
        this.isLoading.set(true);

        const queryParams: UserQueryParams = {
            firstName: this.firstNameFilter(),
            lastName: this.lastNameFilter(),
            email: this.emailFilter(),
            role: this.roleFilter(),
            pageIndex: this.pageIndex(),
            pageSize: this.pageSize(),
            sortBy: this.sortBy(),
            ascending: this.ascending(),
            approvalStatus: this.approvalStatus(),
        };
        this.userService.getUsers(queryParams).subscribe({
            next: (res) => {
                this.users.set(
                    res.items.map((u) => {
                        return {
                            ...u,
                            initialApprovalStatus: u.approvalStatus,
                            editingStatus: signal<boolean>(false),
                        };
                    })
                );
                this.totalCount.set(res.count);
                this.isLoading.set(false);
            },
            error: () => {
                this.snackBar.open(this.translateService.translate('userLoadError'), 'Close', {
                    duration: 3000,
                });
                this.isLoading.set(false);
            },
        });
    }

    onPageChange(event: PageEvent): void {
        this.pageIndex.set(event.pageIndex + 1);
        this.pageSize.set(event.pageSize);
        this.loadUsers();
    }

    updateEmailFilter(value: string): void {
        this.emailFilter.set(value);
        this.pageIndex.set(1);
    }

    updateRoleFilter(value: string): void {
        this.roleFilter.set(value);
        this.pageIndex.set(1);
    }

    updateFirstNameFilter(value: string): void {
        this.firstNameFilter.set(value);
        this.pageIndex.set(1);
    }

    updateLastNameFilter(value: string): void {
        this.lastNameFilter.set(value);
        this.pageIndex.set(1);
    }

    private dialogSubscription?: Subscription;

    resetPassword(email: string): void {
        const dialogRef = this.matDialog.open(ConfirmationDialogComponent, {
            data: {
                title: this.translateService.translate('confAction'),
                message: `${this.translateService.translate('sendLink')} ${email}?`,
            },
        });

        this.dialogSubscription = dialogRef.afterClosed().subscribe((result) => {
            if (result) {
                this.authService.requestPasswordReset(email).subscribe({
                    next: () => {
                        this.snackBar.open(
                            this.translateService.translate('sentResetLinkSucc'),
                            'Close',
                            {
                                duration: 3000,
                                panelClass: ['snackbar-success'],
                            }
                        );
                    },
                    error: () => {
                        this.snackBar.open(
                            this.translateService.translate('sentResetLinkFail'),
                            'Close',
                            {
                                duration: 3000,
                                panelClass: ['snackbar-error'],
                            }
                        );
                    },
                });

                return;
            }
        });
    }

    sortByColumn(column: SortableUserColumn): void {
        if (this.sortBy() === column) {
            this.ascending.update((prev) => !prev);
        } else {
            this.sortBy.set(column);
            this.ascending.set(true);
        }

        this.pageIndex.set(1);
        this.loadUsers();
    }

    sortByDate(): void {
        this.sortBy.set('createdAt');
        this.ascending.update((prev) => !prev);
        this.loadUsers();
    }

    getStatusLabel(status: number): string {
        return this.statusLabels[status] || '';
    }

    startEditingStatus(user: User): void {
        user.editingStatus?.set(true);
    }

    cancelEditingStatus(user: User): void {
        user.editingStatus?.set(false);
        user.approvalStatus = user.initialApprovalStatus;
    }

    confirmStatusChange(user: User): void {
        const newStatus = user.approvalStatus;

        this.userService.updateApproval(user.id, { approvalStatus: newStatus }).subscribe({
            next: () => {
                user.editingStatus?.set(false);
                user.initialApprovalStatus = newStatus;
                this.snackBar.open(
                    `${this.translateService.translate('userStatusUpdated')} ${this.getStatusLabel(
                        newStatus
                    )}`,
                    'Close',
                    { duration: 3000 }
                );
            },
            error: () => {
                this.snackBar.open(
                    this.translateService.translate('userStatusUpdateFailed'),
                    'Close',
                    { duration: 3000 }
                );
            },
        });
    }

    ngOnDestroy(): void {
        this.loaderService.disconnect();
        this.dialogSubscription?.unsubscribe();
    }
}
