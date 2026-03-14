import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClassroomService } from '../../services/classroom';
import { Announcement, Assignment } from '../../models/classroom-models';
import { AuthService } from '../../services/auth';

import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class DashboardComponent implements OnInit {
  announcements = signal<Announcement[]>([]);
  assignments = signal<Assignment[]>([]);
  userRole = signal<string>('');

  constructor(private classroomService: ClassroomService, private authService: AuthService) { }

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.userRole.set(user?.role || '');
    });
    this.loadData();
  }

  loadData() {
    this.classroomService.getAnnouncements().subscribe(data => this.announcements.set(data.slice(0, 3)));
    this.classroomService.getAssignments().subscribe(data => this.assignments.set(data.slice(0, 3)));
  }
}
