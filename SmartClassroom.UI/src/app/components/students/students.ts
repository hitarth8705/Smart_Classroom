import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClassroomService } from '../../services/classroom';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class StudentsComponent implements OnInit {
  students: any[] = [];

  constructor(private classroomService: ClassroomService) {}

  ngOnInit(): void {
    this.classroomService.getStudents().subscribe(data => this.students = data);
  }
}
