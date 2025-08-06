import {
  Component,
  OnInit,
  ElementRef,
  ViewChild,
  HostListener,
  inject
} from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { RouterModule, RouterOutlet } from '@angular/router';
import { PasswordFormComponent } from '../users/password-form';
import { NgFor } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { UserService } from '../../services/user';
import { UserListDto } from '../../models/user';
import { ConfirmDialogComponent } from '../shared/confirm-dialog';
import { MatTableModule } from '@angular/material/table';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    RouterOutlet,
    RouterModule,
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
    FormsModule,
  ],
  templateUrl: './layout.html',
  styleUrls: ['./layout.scss']
})
export class LayoutComponent implements OnInit {
  userName: string = '';
  currentUserId: string = '';
  currentUserRole: string = ''; 
  dropdownOpen: boolean = false;
  sidebarCollapsed: boolean = false;

  @ViewChild('dropdown') dropdownRef!: ElementRef;

  // Inject services
  private userService = inject(UserService);
  private authService = inject(AuthService);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

ngOnInit(): void {
  this.userName = localStorage.getItem('user') ?? 'User';
this.currentUserId = localStorage.getItem('userId') ?? '';
this.currentUserRole = localStorage.getItem('role') ?? '';


  console.log('User from LayoutComponent:',this.userName, this.currentUserId, this.currentUserRole);
}


  toggleDropdown(): void {
    this.dropdownOpen = !this.dropdownOpen;
  }

  toggleSidebar(): void {
    this.sidebarCollapsed = !this.sidebarCollapsed;
  }

  logout(): void {
    this.authService.logout();
  }

 openChangePassword(): void {
  const dialogRef = this.dialog.open(PasswordFormComponent, {
    width: '400px',
    data: { userId: this.currentUserId },
    disableClose: true,
  });

  dialogRef.afterClosed().subscribe((payload: any) => {
    if (payload) {
      this.userService.changePassword(this.currentUserId, payload).subscribe({
        next: () => {
          this.snackBar.open('✅ Password changed successfully', 'Close', { duration: 3000 });
        },
        error: (err) => {
          if (err.status === 403) {
            this.snackBar.open('❌ You are not authorized to change this password', 'Close', { duration: 3000 });
          } else {
            const errorMessage = err?.error?.message || 'Failed to change password';
            this.snackBar.open(errorMessage, 'Close', { duration: 3000 });
          }
        }
      });
    }
  });
}


  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (
      this.dropdownOpen &&
      this.dropdownRef &&
      !this.dropdownRef.nativeElement.contains(event.target)
    ) {
      this.dropdownOpen = false;
    }
  }
}
