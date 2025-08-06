import { Component, OnInit } from '@angular/core';
import { ResourceService } from '../../../services/resource';
import { MatDialog } from '@angular/material/dialog';
import { ResourceFormComponent } from '../resource-form/resource-form';
import { InterviewFormComponent } from '../interview-form/interview-form';
import { ConfirmDialogComponent } from '../../shared/confirm-dialog';
import { ResourceListDto } from '../../../models/resource';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule } from '@angular/material/dialog';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar } from '@angular/material/snack-bar';
import { InterviewListComponent } from '../interview-list/interview-list';
import { ViewAssignedQuestionnairesComponent } from '../../view-assigned-questionnaires/view-assigned-questionnaires';
@Component({
  selector: 'app-resource-list',
  templateUrl: './resource-list.html',
  styleUrls: ['./resource-list.scss'],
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
    MatDialogModule,
    InterviewFormComponent,
    InterviewListComponent
  ],
})
export class ResourceListComponent implements OnInit {
  displayedColumns: string[] = [
    'expand',
    'fullName',
    'email',
    'age',
    'experienceYears',
    'interviewCount',
    'primaryTechs',
    'otherTechs',
    'resume',
    'actions'
  ];

  resources: ResourceListDto[] = [];
  totalItems = 0;
  pageSize = 10;
  pageIndex = 0;
  searchTerm = '';
  expandedResourceId: string | null = null;

  constructor(
    private resourceService: ResourceService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.fetchResources();
  }

  fetchResources(): void {
    this.resourceService.getResources(this.pageIndex + 1, this.pageSize, this.searchTerm).subscribe(res => {
      this.resources = res.items.map(r => ({
        ...r,
        displayPrimaryTechs: r.technologyStacks?.filter(t => t.type === 'Primary').map(t => t.name),
        displayOtherTechs: r.technologyStacks?.filter(t => t.type === 'Other').map(t => t.name),
        interviewCount: r.interviewCount ?? 0 
      }));
      this.totalItems = res.totalCount;
    });
  }

  toggleExpand(resourceId: string): void {
    this.expandedResourceId = this.expandedResourceId === resourceId ? null : resourceId;
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.fetchResources();
  }

  onSearch(): void {
    this.pageIndex = 0;
    this.fetchResources();
  }

  openForm(resource: any = null): void {
    const dialogRef = this.dialog.open(ResourceFormComponent, {
      width: '600px',
      data: resource ? {
        id: resource.id,
        fullName: resource.fullName,
        email: resource.email,
        age: resource.age,
        experienceYears: resource.experienceYears,
        primaryTechs: resource.technologyStacks?.filter((t: any) => t.type === 'Primary').map((t: any) => t.techId) || [],
        otherTechs: resource.technologyStacks?.filter((t: any) => t.type === 'Other').map((t: any) => t.techId) || [],
        resumePath: resource.resumePath,
        questionnaireIds: resource.questionnaireIds || []
      } : null,
      disableClose: false,
      autoFocus: false
    });

    dialogRef.afterClosed().subscribe(saved => {
      if (saved) {
        this.fetchResources();
      }
    });
  }

  deleteResource(resource: ResourceListDto): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: { message: 'Are you sure you want to delete this resource?' },
      width: '350px',
      disableClose: false
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.resourceService.deleteResource(resource.id).subscribe({
          next: () => {
            this.snackBar.open(
              `Deleted: ${resource.fullName} (${resource.email})`,
              'Close',
              { duration: 4000 }
            );
            this.fetchResources();
          },
          error: err => {
            if (err.status === 403) {
              this.snackBar.open(
                `Unauthorized: You cannot delete ${resource.fullName} (${resource.email})`,
                'Close',
                { duration: 4000 }
              );
            } else {
              console.error('Delete failed:', err);
              this.snackBar.open('Failed to delete resource', 'Close', { duration: 4000 });
            }
          }
        });
      }
    });
  }

  openInterviewForm(resourceId: string): void {
    const dialogRef = this.dialog.open(InterviewFormComponent, {
      width: '500px',
      data: { resourceId },
      autoFocus: false,
      disableClose: false
    });

    dialogRef.afterClosed().subscribe(saved => {
      if (saved) {
        this.snackBar.open('Interview added for resource!', 'Close', { duration: 3000 });
      }
    });
  }
viewAssignedQuestionnaires(resourceId: string): void {
  this.dialog.open(ViewAssignedQuestionnairesComponent, {
    width: '600px',
    data: { resourceId }
  });
}
  downloadResume(resource: ResourceListDto): void {
    if (!resource.resumePath) {
      this.snackBar.open('No resume available', 'Close', { duration: 3000 });
      return;
    }

    
    window.open(`https://localhost:7063/${resource.resumePath}`, '_blank');
  }
}
