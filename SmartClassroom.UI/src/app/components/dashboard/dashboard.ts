import { Component, OnInit } from '@angular/core';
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
  announcements: Announcement[] = [];
  assignments: Assignment[] = [];
  userRole: string = '';

  constructor(private classroomService: ClassroomService, private authService: AuthService) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.userRole = user?.role || '';
    });
    this.loadData();
  }

  loadData() {
    this.classroomService.getAnnouncements().subscribe(data => this.announcements = data.slice(0, 3));
    this.classroomService.getAssignments().subscribe(data => this.assignments = data.slice(0, 3));
  }
}
