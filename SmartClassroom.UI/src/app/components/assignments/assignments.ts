import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClassroomService } from '../../services/classroom';
import { Assignment, Submission } from '../../models/classroom-models';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-assignments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './assignments.html',
  styleUrl: './assignments.css'
})
export class AssignmentsComponent implements OnInit {
  assignments = signal<Assignment[]>([]);
  userRole = signal<string>('');
  newAssignment: Assignment = { title: '', description: '', dueDate: '' };
  showCreateForm = signal<boolean>(false);
  submissions = signal<Submission[]>([]);
  mySubmissions = signal<Submission[]>([]);
  activeTab = signal<'Pending' | 'Completed'>('Pending');
  selectedAssignment = signal<Assignment | null>(null);
  submissionContent = signal<string>('');
  selectedFile: File | null = null;
  isUploading = signal(false);
  private apiBaseUrl = 'http://localhost:5006';

  constructor(private classroomService: ClassroomService, private authService: AuthService) { }

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.userRole.set(user?.role || '');
    });
    this.loadAssignments();
  }

  loadAssignments() {
    this.classroomService.getAssignments().subscribe(data => {
      this.assignments.set(data);
      if (this.userRole() === 'Student') {
        this.classroomService.getMySubmissions().subscribe(subs => {
          this.mySubmissions.set(subs);
        });
      }
    });
  }

  getFilteredAssignments() {
    const all = this.assignments();
    const mySubs = this.mySubmissions();
    
    if (this.userRole() === 'Teacher') return all;

    if (this.activeTab() === 'Pending') {
      return all.filter(a => !mySubs.find(s => s.assignmentId === a.id));
    } else {
      return all.filter(a => mySubs.find(s => s.assignmentId === a.id));
    }
  }

  getSubmissionForAssignment(assignmentId: number) {
    return this.mySubmissions().find(s => s.assignmentId === assignmentId);
  }

  createAssignment() {
    this.classroomService.createAssignment(this.newAssignment).subscribe(() => {
      this.loadAssignments();
      this.showCreateForm.set(false);
      this.newAssignment = { title: '', description: '', dueDate: '' };
    });
  }

  selectAssignment(assignment: Assignment) {
    this.selectedAssignment.set(assignment);
    if (this.userRole() === 'Teacher') {
      this.classroomService.getSubmissions(assignment.id!).subscribe(data => this.submissions.set(data));
    }
  }

  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
  }

  submitAssignment() {
    const selected = this.selectedAssignment();
    if (!selected?.id) return;

    if (this.selectedFile) {
      this.isUploading.set(true);
      this.classroomService.uploadFile(this.selectedFile).subscribe({
        next: (res) => {
          this.submissionContent.set(this.apiBaseUrl + res.url);
          this.executeSubmission(selected.id!);
        },
        error: (err) => {
          this.isUploading.set(false);
          alert('Upload failed: ' + err.message);
        }
      });
    } else {
      this.executeSubmission(selected.id!);
    }
  }

  private executeSubmission(assignmentId: number) {
    const submission: Submission = {
      assignmentId: assignmentId,
      content: this.submissionContent()
    };
    console.log('[UI-SUBMIT] Sending submission for Assignment ID:', assignmentId, submission);
    this.classroomService.submitAssignment(assignmentId, submission).subscribe({
      next: () => {
        console.log('[UI-SUBMIT] Submission successful');
        alert('Assignment submitted successfully!');
        this.selectedAssignment.set(null);
        this.submissionContent.set('');
        this.selectedFile = null;
        this.isUploading.set(false);
        this.loadAssignments(); // Refresh lists
      },
      error: (err) => {
        console.error('[UI-SUBMIT] Submission failed:', err);
        alert('Submission failed: ' + err.message);
        this.isUploading.set(false);
      }
    });
  }

  gradeSubmission(submissionId: number, grade: string) {
    this.classroomService.gradeSubmission({ id: submissionId, grade: grade }).subscribe(() => {
      alert('Grade saved and student notified!');
      const selected = this.selectedAssignment();
      if (selected) this.selectAssignment(selected); // Refresh list
    });
  }
}
