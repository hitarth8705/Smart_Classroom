import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClassroomService } from '../../services/classroom';
import { AuthService } from '../../services/auth';
import { Resource } from '../../models/classroom-models';

@Component({
  selector: 'app-resource-library',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './resource-library.html',
  styleUrls: ['./resource-library.css']
})
export class ResourceLibraryComponent implements OnInit {
  resources = signal<Resource[]>([]);
  user = signal<any>(null);
  showAddModal = false;
  newResource: Resource = {
    title: '',
    description: '',
    url: '',
    type: 'PDF',
    subject: ''
  };
  selectedFile: File | null = null;
  isUploading = signal(false);
  private apiBaseUrl = 'http://localhost:5006';

  constructor(
    private classroomService: ClassroomService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => this.user.set(user));
    this.loadResources();
  }

  loadResources() {
    this.classroomService.getResources().subscribe(res => {
      this.resources.set(res);
    });
  }

  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
  }

  addResource() {
    if (!this.selectedFile && !this.newResource.url) {
      alert('Please either upload a file or provide a URL.');
      return;
    }

    if (this.selectedFile) {
      this.isUploading.set(true);
      this.classroomService.uploadFile(this.selectedFile).subscribe({
        next: (res) => {
          this.newResource.url = this.apiBaseUrl + res.url;
          this.saveResource();
        },
        error: (err) => {
          this.isUploading.set(false);
          alert('File upload failed: ' + (err.error?.message || err.message));
        }
      });
    } else {
      this.saveResource();
    }
  }

  private saveResource() {
    // Detect type from URL
    const url = this.newResource.url.toLowerCase();
    if (url.endsWith('.pdf')) {
      this.newResource.type = 'PDF';
    } else if (url.match(/\.(doc|docx|txt|rtf)$/)) {
      this.newResource.type = 'Document';
    } else {
      this.newResource.type = 'Link';
    }

    this.classroomService.createResource(this.newResource).subscribe({
      next: () => {
        this.loadResources();
        this.showAddModal = false;
        this.isUploading.set(false);
        this.selectedFile = null;
        this.newResource = { title: '', description: '', url: '', type: 'PDF', subject: '' };
        alert('Resource saved successfully!');
      },
      error: (err) => {
        this.isUploading.set(false);
        alert('Failed to save resource: ' + (err.error?.message || err.message));
      }
    });
  }

  deleteResource(id: number) {
    if (confirm('Are you sure you want to delete this resource?')) {
      this.classroomService.deleteResource(id).subscribe(() => {
        this.loadResources();
      });
    }
  }
}
