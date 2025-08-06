import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

import { TechStackService } from '../../services/techstack';
import { TechnologyStackDto } from '../../models/techstack';
import { TechStackFormComponent } from './techstack-form';
import { ConfirmDialogComponent } from '../shared/confirm-dialog';

@Component({
  selector: 'app-techstack-list',
  standalone: true,
  templateUrl: './techstack-list.html',
  styleUrls: ['./techstack-list.scss'],
  imports: [
    CommonModule,
    MatTableModule,
    MatPaginatorModule,
    MatFormFieldModule,
    MatInputModule,
    MatDialogModule,
    MatSnackBarModule,
    MatButtonModule,
    MatIconModule,
    FormsModule
  ]
})
export class TechStackListComponent implements OnInit {
  displayedColumns: string[] = ['name', 'actions'];
  techStacks: TechnologyStackDto[] = [];
  filteredTechs: TechnologyStackDto[] = [];
  totalItems = 0;
  pageSize = 10;
  pageIndex = 0;
  searchTerm = '';

  private techService = inject(TechStackService);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  ngOnInit(): void {
    this.loadTechStacks();
  }

  loadTechStacks(): void {
    this.techService.getPaged(1, 1000).subscribe({
      next: (res) => {
        this.techStacks = [...res];
        this.applySearch();
      },
      error: () =>
        this.snackBar.open('Failed to load tech stacks', 'Close', { duration: 3000 })
    });
  }

  applySearch(): void {
    const term = this.searchTerm.trim().toLowerCase();
    const filtered = this.techStacks.filter(t => t.name.toLowerCase().includes(term));
    this.totalItems = filtered.length;
    this.filteredTechs = filtered.slice(
      this.pageIndex * this.pageSize,
      (this.pageIndex + 1) * this.pageSize
    );
  }

  onPageChange(event: PageEvent): void {
    this.pageSize = event.pageSize;
    this.pageIndex = event.pageIndex;
    this.applySearch();
  }

  onSearch(): void {
    this.pageIndex = 0;
    this.applySearch();
  }

  openCreate(): void {
    const dialogRef = this.dialog.open(TechStackFormComponent, {
      width: '400px',
      data: { mode: 'create' },
      disableClose: false, // ✅ Allow click outside to close
      autoFocus: false
    });

    dialogRef.afterClosed().subscribe(formData => {
      if (formData) {
        this.techService.create(formData).subscribe({
          next: () => {
            this.snackBar.open('✅ Tech stack created', 'Close', { duration: 3000 });
            this.loadTechStacks();
          },
          error: () =>
            this.snackBar.open('Failed to create tech stack', 'Close', { duration: 3000 })
        });
      }
    });
  }

  openEdit(tech: TechnologyStackDto): void {
    const dialogRef = this.dialog.open(TechStackFormComponent, {
      width: '400px',
      data: { mode: 'edit', initialData: tech },
      disableClose: false, // ✅ Allow click outside to close
      autoFocus: false
    });

    dialogRef.afterClosed().subscribe(updated => {
      if (updated) {
        this.techService.update(tech.techId, updated).subscribe({
          next: () => {
            this.snackBar.open('✅ Tech stack updated', 'Close', { duration: 3000 });
            this.loadTechStacks();
          },
          error: () =>
            this.snackBar.open('Failed to update tech stack', 'Close', { duration: 3000 })
        });
      }
    });
  }

  deleteTech(tech: TechnologyStackDto): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: { message: `Are you sure you want to delete ${tech.name}?` },
      width: '350px',
      disableClose: false // ✅ Allow cancel by clicking outside or Esc
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.techService.delete(tech.techId).subscribe({
          next: () => {
            this.snackBar.open(`✅ Deleted: ${tech.name}`, 'Close', { duration: 3000 });
            this.loadTechStacks();
          },
          error: err => {
            const message = err.status === 403
              ? `❌ Unauthorized to delete ${tech.name}`
              : 'Failed to delete';
            this.snackBar.open(message, 'Close', { duration: 3000 });
            console.error('Delete error:', err);
          }
        });
      }
    });
  }
}
