import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClassroomService } from '../../services/classroom';
import { Notification } from '../../models/classroom-models';

@Component({
  selector: 'app-notification-bell',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="notification-container">
      <button class="bell-btn" (click)="toggleDropdown()">
        🔔
        <span *ngIf="unreadCount() > 0" class="badge">{{unreadCount()}}</span>
      </button>
      
      <div *ngIf="showDropdown" class="dropdown glass-card">
        <div class="dropdown-header">
          <h3>Notifications</h3>
          <button class="btn-text" (click)="loadNotifications()">Refresh</button>
        </div>
        <div class="notification-list">
          <div *ngFor="let n of notifications()" 
               [class.unread]="!n.isRead"
               class="notification-item" 
               (click)="markAsRead(n)">
            <div class="n-title">{{n.title}}</div>
            <div class="n-message">{{n.message}}</div>
            <div class="n-date">{{n.createdAt | date:'short'}}</div>
          </div>
          <div *ngIf="notifications().length === 0" class="empty">
            No notifications
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .notification-container { position: relative; display: inline-block; }
    .bell-btn { background: none; border: none; font-size: 1.5rem; cursor: pointer; color: var(--text); position: relative; padding: 5px; }
    .badge { position: absolute; top: 0; right: 0; background: #ff4757; color: white; border-radius: 50%; padding: 2px 6px; font-size: 0.7rem; box-shadow: 0 2px 4px rgba(0,0,0,0.2); }
    .dropdown { position: absolute; top: calc(100% + 15px); left: -100px; width: 320px; max-height: 480px; overflow-y: auto; z-index: 1000; padding: 15px; background: white; border-radius: 16px; border: 1px solid var(--border); box-shadow: 0 20px 40px rgba(0,0,0,0.15); }
    .dropdown-header { display: flex; justify-content: space-between; align-items: center; border-bottom: 1px solid var(--border); padding-bottom: 12px; margin-bottom: 12px; }
    .dropdown-header h3 { margin: 0; font-size: 1.1rem; color: var(--text); }
    .notification-item { padding: 12px; border-radius: 12px; cursor: pointer; transition: all 0.2s; margin-bottom: 8px; border-left: 4px solid transparent; background: rgba(0,0,0,0.01); }
    .notification-item:hover { background: rgba(0,0,0,0.03); transform: translateX(2px); }
    .notification-item.unread { background: rgba(99, 102, 241, 0.08); border-left-color: var(--primary); }
    .n-title { font-weight: 700; font-size: 0.95rem; color: var(--text); margin-bottom: 4px; }
    .n-message { font-size: 0.85rem; color: var(--text-muted); line-height: 1.4; margin-bottom: 6px; }
    .n-date { font-size: 0.75rem; color: var(--text-muted); opacity: 0.8; }
    .btn-text { background: none; border: none; color: var(--primary); cursor: pointer; font-size: 0.85rem; font-weight: 700; padding: 4px 8px; border-radius: 6px; }
    .btn-text:hover { background: rgba(99, 102, 241, 0.1); }
    .empty { text-align: center; padding: 30px 20px; color: var(--text-muted); font-style: italic; }
  `]
})
export class NotificationBellComponent implements OnInit {
  notifications = signal<Notification[]>([]);
  unreadCount = signal(0);
  showDropdown = false;

  constructor(private classroomService: ClassroomService) {}

  ngOnInit(): void {
    this.loadNotifications();
    // Poll for notifications every 30 seconds
    setInterval(() => this.loadNotifications(), 30000);
  }

  loadNotifications() {
    this.classroomService.getNotifications().subscribe(res => {
      this.notifications.set(res);
      this.unreadCount.set(res.filter(n => !n.isRead).length);
    });
  }

  toggleDropdown() {
    this.showDropdown = !this.showDropdown;
    if (this.showDropdown) this.loadNotifications();
  }

  markAsRead(notification: Notification) {
    if (!notification.isRead) {
      this.classroomService.markNotificationRead(notification.id!).subscribe(() => {
        this.loadNotifications();
      });
    }
  }
}
