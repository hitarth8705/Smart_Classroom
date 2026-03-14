import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClassroomService } from '../../services/classroom';
import { Attendance } from '../../models/classroom-models';
import { AuthService } from '../../services/auth';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-attendance',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './attendance.html',
  styleUrl: './attendance.css'
})
export class AttendanceComponent implements OnInit {
  attendanceRecords = signal<Attendance[]>([]);
  students = signal<any[]>([]);
  userRole = signal<string>('');
  markingMode = signal<boolean>(false);
  attendanceDate = new Date().toISOString().split('T')[0];

  constructor(private classroomService: ClassroomService, private authService: AuthService) { }

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.userRole.set(user?.role || '');
      if (this.userRole() === 'Teacher') {
        this.classroomService.getStudents().subscribe(data => {
          this.students.set(data.map(s => ({ ...s, isPresent: true })));
        });
      }
    });
    this.loadAttendance();
  }

  loadAttendance() {
    this.classroomService.getAttendance().subscribe(data => this.attendanceRecords.set(data));
  }

  saveAttendance() {
    const records: Attendance[] = this.students().map(s => ({
      studentId: s.id,
      date: this.attendanceDate,
      isPresent: s.isPresent
    }));

    this.classroomService.markAttendance(records).subscribe(() => {
      alert('Attendance saved!');
      this.markingMode.set(false);
      this.loadAttendance();
    });
  }
}
