import { Component, OnInit } from '@angular/core';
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
  attendanceRecords: Attendance[] = [];
  students: any[] = [];
  userRole: string = '';
  markingMode = false;
  attendanceDate = new Date().toISOString().split('T')[0];

  constructor(private classroomService: ClassroomService, private authService: AuthService) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe(user => {
      this.userRole = user?.role || '';
      if (this.userRole === 'Teacher') {
        this.classroomService.getStudents().subscribe(data => {
          this.students = data.map(s => ({ ...s, isPresent: true }));
        });
      }
    });
    this.loadAttendance();
  }

  loadAttendance() {
    this.classroomService.getAttendance().subscribe(data => this.attendanceRecords = data);
  }

  saveAttendance() {
    const records: Attendance[] = this.students.map(s => ({
      studentId: s.id,
      date: this.attendanceDate,
      isPresent: s.isPresent
    }));

    this.classroomService.markAttendance(records).subscribe(() => {
      alert('Attendance saved!');
      this.markingMode = false;
      this.loadAttendance();
    });
  }
}
