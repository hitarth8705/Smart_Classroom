import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Assignment, Attendance, Announcement, Submission, Resource, Notification } from '../models/classroom-models';

@Injectable({
  providedIn: 'root'
})
export class ClassroomService {
  private baseUrl = 'http://localhost:5006/api/';

  constructor(private http: HttpClient) { }

  private getOptions() {
    const user = JSON.parse(sessionStorage.getItem('user') || '{}');
    return {
      headers: new HttpHeaders({
        'Authorization': `Bearer ${user.token}`
      })
    };
  }

  getAssignments() {
    return this.http.get<Assignment[]>(this.baseUrl + 'assignments', this.getOptions());
  }

  createAssignment(model: Assignment) {
    return this.http.post<Assignment>(this.baseUrl + 'assignments', model, this.getOptions());
  }

  submitAssignment(assignmentId: number, model: Submission) {
    return this.http.post(this.baseUrl + `assignments/${assignmentId}/submit`, model, this.getOptions());
  }

  getSubmissions(assignmentId: number) {
    return this.http.get<Submission[]>(this.baseUrl + `assignments/${assignmentId}/submissions`, this.getOptions());
  }

  getMySubmissions() {
    return this.http.get<Submission[]>(this.baseUrl + 'submissions/my-submissions', this.getOptions());
  }

  getAttendance() {
    return this.http.get<Attendance[]>(this.baseUrl + 'attendance', this.getOptions());
  }

  markAttendance(model: Attendance[]) {
    return this.http.post(this.baseUrl + 'attendance', model, this.getOptions());
  }

  getAnnouncements() {
    return this.http.get<Announcement[]>(this.baseUrl + 'announcements', this.getOptions());
  }

  createAnnouncement(model: Announcement) {
    return this.http.post<Announcement>(this.baseUrl + 'announcements', model, this.getOptions());
  }

  getStudents() {
    return this.http.get<any[]>(this.baseUrl + 'students', this.getOptions());
  }

  // Resources
  getResources() {
    return this.http.get<Resource[]>(this.baseUrl + 'resources', this.getOptions());
  }

  createResource(model: Resource) {
    return this.http.post<Resource>(this.baseUrl + 'resources', model, this.getOptions());
  }

  deleteResource(id: number) {
    return this.http.delete(this.baseUrl + `resources/${id}`, this.getOptions());
  }

  uploadFile(file: File) {
    const formData = new FormData();
    formData.append('file', file);
    
    // We need to omit the default Content-Type header for FormData to work correctly
    const user = JSON.parse(sessionStorage.getItem('user') || '{}');
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${user.token}`
    });

    return this.http.post<{url: string}>(this.baseUrl + 'resources/upload', formData, { headers });
  }

  // Notifications
  getNotifications() {
    return this.http.get<Notification[]>(this.baseUrl + 'notifications', this.getOptions());
  }

  markNotificationRead(id: number) {
    return this.http.post(this.baseUrl + `notifications/mark-read/${id}`, {}, this.getOptions());
  }

  sendAlert(model: { title: string, message: string }) {
    return this.http.post(this.baseUrl + 'notifications/send-alert', model, this.getOptions());
  }

  // Submission Management
  gradeSubmission(model: { id: number, grade: string }) {
    return this.http.post(this.baseUrl + 'submissions/grade', model, this.getOptions());
  }
}
