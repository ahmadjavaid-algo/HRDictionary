import { Component, OnInit } from '@angular/core';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { OpenPositionDto } from '../../models/open-position';
import { OpenPositionService } from '../../services/open-position';
import { ConfirmDialogComponent } from '../shared/confirm-dialog';
import { OpenPositionFormComponent } from '../open-position-form/open-position-form';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatTableModule } from '@angular/material/table';

@Component({
  selector: 'app-open-position-list',
  templateUrl: './open-position-list.html',
  styleUrls: ['./open-position-list.scss'],
  standalone: true,  
  imports: [
    CommonModule,
    MatTableModule,
    MatInputModule,
    MatPaginatorModule,
    MatIconModule,
    MatFormFieldModule,
    MatButtonModule,
    FormsModule,
    MatDialogModule
  ],
})
export class OpenPositionListComponent implements OnInit {
  displayedColumns: string[] = ['team', 'experience', 'priority', 'status', 'technologies', 'assignedToName', 'actions'];
  positions: OpenPositionDto[] = [];
  totalItems = 0;
  pageSize = 10;
  pageIndex = 0;
  searchTerm = '';

  constructor(
    private openPositionService: OpenPositionService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    console.log('[INIT] Fetching positions...');
    this.fetchPositions();
  }

  fetchPositions(): void {
    const currentPage = this.pageIndex + 1;
    console.log(`[FETCH] Page: ${currentPage}, Size: ${this.pageSize}, Search: "${this.searchTerm}"`);

    this.openPositionService.getOpenPositions(currentPage, this.pageSize, this.searchTerm).subscribe({
      next: (res) => {
        console.log('[RESPONSE] Received positions:', res);
        this.positions = [...res.items]; // Ensure Angular detects changes
        this.totalItems = res.totalCount;
      },
      error: (err) => {
        console.error('[ERROR] Failed to fetch positions:', err);
      }
    });
  }

  onSearch(): void {
    console.log('[SEARCH] Term entered:', this.searchTerm);
    this.pageIndex = 0;
    this.fetchPositions();
  }

  onPageChange(event: PageEvent): void {
    console.log('[PAGINATOR] Page change event:', event);
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.fetchPositions();
  }

  openForm(position: OpenPositionDto | null = null): void {
    if (!position) {
      console.log('[FORM] Opening in create mode');
      this.dialog.open(OpenPositionFormComponent, {
        width: '600px',
        data: null,
        disableClose: false,
        autoFocus: false
      }).afterClosed().subscribe(saved => {
        if (saved) {
          console.log('[FORM] New position saved, refreshing list...');
          this.fetchPositions();
        }
      });
    } else {
      console.log('[FORM] Opening in edit mode for:', position.positionId);
      this.openPositionService.getOpenPositionById(position.positionId).subscribe(fullPosition => {
        this.dialog.open(OpenPositionFormComponent, {
          width: '600px',
          data: fullPosition,
          disableClose: false,
          autoFocus: false
        }).afterClosed().subscribe(saved => {
          if (saved) {
            console.log('[FORM] Position updated, refreshing list...');
            this.fetchPositions();
          }
        });
      });
    }
  }

  deletePosition(position: OpenPositionDto): void {
    console.log('[DELETE] Attempting to delete:', position.positionId);
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: { message: `Delete position in ${position.team}?` },
      width: '350px'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.openPositionService.deleteOpenPosition(position.positionId).subscribe({
          next: () => {
            console.log('[DELETE] Success, refreshing list...');
            this.snackBar.open('Position deleted successfully', 'Close', { duration: 4000 });
            this.fetchPositions();
          },
          error: err => {
            console.error('[DELETE] Failed:', err);
            if (err.status === 403) {
              this.snackBar.open('Unauthorized to delete this position', 'Close', { duration: 4000 });
            } else {
              this.snackBar.open('Failed to delete position', 'Close', { duration: 4000 });
            }
          }
        });
      } else {
        console.log('[DELETE] Cancelled by user');
      }
    });
  }
}
