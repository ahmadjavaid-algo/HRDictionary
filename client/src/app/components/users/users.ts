import { Component, inject, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { NgFor } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { UserService } from '../../services/user';
import { UserListDto } from '../../models/user';
import { AuthService } from '../../services/auth';

import { UserFormComponent } from './user-form';
import { PasswordFormComponent } from './password-form';
import { ConfirmDialogComponent } from '../shared/confirm-dialog';

import { MatTableModule } from '@angular/material/table';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [
    CommonModule,
    NgFor,
    DatePipe,
    HttpClientModule,
    MatDialogModule,
    MatSnackBarModule,
    MatTableModule,
    MatInputModule,
    MatPaginatorModule,
    MatIconModule,
    MatFormFieldModule,
    MatButtonModule,
    FormsModule,
  ],
  templateUrl: './users.html',
  styleUrls: ['./users.scss']
})
export class UsersComponent implements OnInit {
  users: UserListDto[] = [];
  currentUserId: string = '';
  currentUserRole: string = '';

  displayedColumns: string[] = ['fullName', 'email', 'role', 'createdAt', 'actions'];
  searchTerm = '';
  pageSize = 10;
  totalItems = 0;
  pageIndex = 0;

  private userService = inject(UserService);
  private authService = inject(AuthService);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  ngOnInit(): void {
    this.currentUserId = this.authService.getUserId();
    this.currentUserRole = this.authService.getUserRole();
    this.loadUsers();
  }

  loadUsers(): void {
    this.userService.getUsers(this.pageIndex + 1, this.pageSize, this.searchTerm).subscribe({
      next: (res) => {
        this.users = res.items;
        this.totalItems = res.totalCount;
      },
      error: () => this.snackBar.open('Failed to load users', 'Close', { duration: 3000 }),
    });
  }

  onSearch(): void {
    this.pageIndex = 0;
    this.loadUsers();
  }

  onPageChange(event: any): void {
    this.pageSize = event.pageSize;
    this.pageIndex = event.pageIndex;
    this.loadUsers();
  }

  openCreateUser(): void {
    const dialogRef = this.dialog.open(UserFormComponent, {
      width: '450px',
      data: {
        mode: 'create',
        initialData: {},
        currentUserId: this.currentUserId
      },
      disableClose: false,
      autoFocus: false,
      id: `createUserDialog_${Date.now()}`
    });

    dialogRef.afterClosed().subscribe((formData: any) => {
      if (formData) {
        this.userService.createUser(formData).subscribe({
          next: () => {
            this.snackBar.open('✅ User created successfully', 'Close', { duration: 3000 });
            this.loadUsers();
          },
          error: (err) => {
            const msg = err.status === 403
              ? '❌ You are not authorized to create users'
              : 'Failed to create user';
            this.snackBar.open(msg, 'Close', { duration: 3000 });
          }
        });
      }
    });
  }

  editUser(user: UserListDto): void {
    const dialogRef = this.dialog.open(UserFormComponent, {
      width: '450px',
      data: {
        mode: 'edit',
        initialData: user,
        currentUserId: this.currentUserId
      },
      disableClose: false
    });

    dialogRef.afterClosed().subscribe((updatedData: any) => {
      if (updatedData) {
        this.userService.updateUser(user.userId, updatedData).subscribe({
          next: () => {
            this.snackBar.open('User updated successfully', 'Close', { duration: 3000 });
            this.loadUsers();
          },
          error: (err) => {
            const msg = err.status === 403
              ? '❌ You are not authorized to edit users'
              : 'Failed to update user';
            this.snackBar.open(msg, 'Close', { duration: 3000 });
          }
        });
      }
    });
  }

deleteUser(userId: string): void {
  console.log(' Attempting to delete user with ID:', userId);
  console.log('Logged-in user ID:', this.currentUserId);

  if (String(userId) === String(this.currentUserId)) {
    console.warn('Self-deletion attempt detected.');
    this.snackBar.open('You cannot delete the logged-in user', 'Close', {
      duration: 3000
    });
    return;
  }

  console.log('User ID check passed. Opening confirmation dialog...');

  const dialogRef = this.dialog.open(ConfirmDialogComponent, {
    width: '350px',
    data: {
      title: 'Delete User',
      message: 'Are you sure you want to delete this user?',
    },
    disableClose: false
  });

  dialogRef.afterClosed().subscribe((confirmed: boolean) => {
    console.log(' Dialog closed. User confirmed:', confirmed);

    if (confirmed) {
      console.log('Proceeding to delete user:', userId);
      this.userService.deleteUser(userId).subscribe({
        next: () => {
          console.log('User deleted on server:', userId);
          this.snackBar.open('User deleted successfully', 'Close', {
            duration: 3000
          });
          this.loadUsers();
        },
        error: (err) => {
          console.error('Failed to delete user:', err);
          const msg =
            err.status === 403
              ? ' You are not authorized to delete users'
              : 'Failed to delete user';
          this.snackBar.open(msg, 'Close', { duration: 3000 });
        }
      });
    } else {
      console.log('Deletion cancelled by user.');
    }
  });
}



  openChangePassword(user: UserListDto): void {
    const dialogRef = this.dialog.open(PasswordFormComponent, {
      width: '400px',
      data: { userId: user.userId },
      disableClose: false
    });

    dialogRef.afterClosed().subscribe((payload: any) => {
      if (payload) {
        this.userService.changePassword(user.userId, payload).subscribe({
          next: () => {
            this.snackBar.open('✅ Password changed successfully', 'Close', { duration: 3000 });
          },
          error: (err) => {
            const errorMessage =
              err.status === 403
                ? '❌ You are not authorized to change this password'
                : err?.error?.message || 'Failed to change password';
            this.snackBar.open(errorMessage, 'Close', { duration: 3000 });
          }
        });
      }
    });
  }
}
