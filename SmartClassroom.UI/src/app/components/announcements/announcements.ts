import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ClassroomService } from '../../services/classroom';
import { Announcement } from '../../models/classroom-models';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-announcements',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './announcements.html',
  styleUrl: './announcements.css'
})
export class AnnouncementsComponent implements OnInit {
  announcements: Announcement[] = [];
  userRole: string = '';
  newAnnouncement: Announcement = { title: '', content: '' };
  showForm = false;

  constructor(private classroomService: ClassroomService, private authService: AuthService) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.userRole = user?.role || '';
    });
    this.loadAnnouncements();
  }

  loadAnnouncements() {
    this.classroomService.getAnnouncements().subscribe(data => this.announcements = data.reverse());
  }

  postAnnouncement() {
    this.classroomService.createAnnouncement(this.newAnnouncement).subscribe(() => {
      this.loadAnnouncements();
      this.showForm = false;
      this.newAnnouncement = { title: '', content: '' };
    });
  }
}
