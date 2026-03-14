import { Component, OnInit, signal } from '@angular/core';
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
  announcements = signal<Announcement[]>([]);
  userRole = signal<string>('');
  newAnnouncement: Announcement = { title: '', content: '' };
  showForm = signal<boolean>(false);

  constructor(private classroomService: ClassroomService, private authService: AuthService) { }

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.userRole.set(user?.role || '');
    });
    this.loadAnnouncements();
  }

  loadAnnouncements() {
    this.classroomService.getAnnouncements().subscribe(data => this.announcements.set(data.reverse()));
  }

  postAnnouncement() {
    this.classroomService.createAnnouncement(this.newAnnouncement).subscribe(() => {
      this.loadAnnouncements();
      this.showForm.set(false);
      this.newAnnouncement = { title: '', content: '' };
    });
  }
}
