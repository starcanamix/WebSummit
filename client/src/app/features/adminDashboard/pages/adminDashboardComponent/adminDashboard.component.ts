import { AuthService } from './../../../../shared/services/authService/auth.service';
import { ChangeDetectionStrategy, Component, ElementRef, inject, signal, ViewChild, WritableSignal, DestroyRef } from '@angular/core';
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
import { LocalStorageService } from '../../../../shared/services/localStorage/localStorage.service';
import { TranslateService } from '../../../../core/internationalization/translate.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subscription } from 'rxjs';

@Component({
    selector: 'app-admin-dashboard.component',
    imports: [SharedImportsModule],
    templateUrl: './adminDashboard.component.html',
    styleUrl: './adminDashboard.component.scss',
    changeDetection: ChangeDetectionStrategy.OnPush,
})

export class AdminDashboardComponent {
    @ViewChild('scrollTarget') scrollTarget!: ElementRef;
    readonly panelOpenState = signal(false);

    snackBar: MatSnackBar = inject(MatSnackBar);
    userService: UserService = inject(UserService);
    matDialog: MatDialog = inject(MatDialog);
    authService: AuthService = inject(AuthService);
    localStorageService: LocalStorageService = inject(LocalStorageService);
    loaderService: LoaderService = inject(LoaderService);

    protected sortBy: WritableSignal<string> = signal<string>('createdOn');
    protected ascending: WritableSignal<boolean> = signal<boolean>(true);
    protected approvalStatus: WritableSignal<number> = signal<number>(0);
    protected users: WritableSignal<User[]> = signal<User[]>([]);
    protected totalCount: WritableSignal<number> = signal<number>(0);
    protected  pageIndex: WritableSignal<number> = signal<number>(1);
    protected pageSize: WritableSignal<number> = signal<number>(10);
    protected firstNameFilter: WritableSignal<string> = signal<string>('');
    protected lastNameFilter: WritableSignal<string> = signal<string>('');
    protected emailFilter: WritableSignal<string> = signal<string>('');
    protected companyFilter: WritableSignal<string> = signal<string>('');
    protected roleFilter: WritableSignal<string> = signal<string>('');
    protected isLoading: WritableSignal<boolean> = signal<boolean>(false);

    roleControl = new FormControl('');
    private destroyRef = inject(DestroyRef);
    private readonly translateService: TranslateService = inject(TranslateService);

    constructor() {
        this.loaderService.connectToSignal(this.isLoading);
    }
    statusLabels: { [key: number]: string } = {};
    ngOnInit(): void {
        this.loadFiltersFromLocalStorage();
        this.loadUsers();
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

    applyFilters(): void {
        this.localStorageService.saveAdminFilters({
            firstName: this.firstNameFilter(),
            lastName: this.lastNameFilter(),
            email: this.emailFilter(),
            role: this.roleFilter(),
            company: this.companyFilter(),
        });
        this.pageIndex.set(1);
        this.loadUsers();
    }

    clearFilters(): void {
        this.firstNameFilter.set('');
        this.lastNameFilter.set('');
        this.emailFilter.set('');
        this.roleFilter.set('');
        this.companyFilter.set('');
        this.localStorageService.clearAdminFilters();
        this.pageIndex.set(1);
        this.loadUsers();
    }

    loadFiltersFromLocalStorage(): void {
        const filters = this.localStorageService.getAdminFilters();
        this.roleControl.setValue(this.roleFilter());
        if (filters) {
            this.firstNameFilter.set(filters.firstName || '');
            this.lastNameFilter.set(filters.lastName || '');
            this.emailFilter.set(filters.email || '');
            this.roleFilter.set(filters.role || '');
            this.companyFilter.set(filters.company || '');
        }
    }


    scrollToTop(): void {
        if (this.scrollTarget) {
        this.scrollTarget.nativeElement.scrollTo({ top: 0, behavior: 'smooth' });
        }
    }

    loadUsers(): void {
        this.loadFiltersFromLocalStorage();
        this.isLoading.set(true);

        const queryParams: UserQueryParams = {
            firstName: this.firstNameFilter(),
            lastName: this.lastNameFilter(),
            email: this.emailFilter(),
            role: this.roleFilter(),
            company: this.companyFilter(),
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
    }

    updateCompanyFilter(value: string): void {
        this.companyFilter.set(value);
    }

    updateRoleFilter(value: string): void {
        this.roleFilter.set(value);
    }

    updateFirstNameFilter(value: string): void {
        this.firstNameFilter.set(value);
    }

    updateLastNameFilter(value: string): void {
        this.lastNameFilter.set(value);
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
        this.sortBy.set('createdOn');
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
