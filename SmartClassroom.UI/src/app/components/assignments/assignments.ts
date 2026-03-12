import { Component, OnInit } from '@angular/core';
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
  assignments: Assignment[] = [];
  userRole: string = '';
  newAssignment: Assignment = { title: '', description: '', dueDate: '' };
  selectedAssignment: Assignment | null = null;
  submissionContent: string = '';
  showCreateForm = false;
  submissions: Submission[] = [];

  constructor(private classroomService: ClassroomService, private authService: AuthService) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.userRole = user?.role || '';
    });
    this.loadAssignments();
  }

  loadAssignments() {
    this.classroomService.getAssignments().subscribe(data => this.assignments = data);
  }

  createAssignment() {
    this.classroomService.createAssignment(this.newAssignment).subscribe(() => {
      this.loadAssignments();
      this.showCreateForm = false;
      this.newAssignment = { title: '', description: '', dueDate: '' };
    });
  }

  selectAssignment(assignment: Assignment) {
    this.selectedAssignment = assignment;
    if (this.userRole === 'Teacher') {
      this.classroomService.getSubmissions(assignment.id!).subscribe(data => this.submissions = data);
    }
  }

  submitAssignment() {
    if (!this.selectedAssignment?.id) return;
    const submission: Submission = {
      assignmentId: this.selectedAssignment.id,
      content: this.submissionContent
    };
    this.classroomService.submitAssignment(this.selectedAssignment.id, submission).subscribe(() => {
      alert('Assignment submitted successfully!');
      this.selectedAssignment = null;
      this.submissionContent = '';
    });
  }
}
