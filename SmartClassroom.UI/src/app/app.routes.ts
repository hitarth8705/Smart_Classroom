import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { DashboardComponent } from './components/dashboard/dashboard';
import { AssignmentsComponent } from './components/assignments/assignments';
import { AttendanceComponent } from './components/attendance/attendance';
import { AnnouncementsComponent } from './components/announcements/announcements';
import { StudentsComponent } from './components/students/students';
import { ResourceLibraryComponent } from './components/resource-library/resource-library';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  {
    path: '',
    runGuardsAndResolvers: 'always',
    canActivate: [authGuard],
    children: [
      { path: 'dashboard', component: DashboardComponent },
      { path: 'assignments', component: AssignmentsComponent },
      { path: 'attendance', component: AttendanceComponent },
      { path: 'announcements', component: AnnouncementsComponent },
      { path: 'students', component: StudentsComponent },
      { path: 'resources', component: ResourceLibraryComponent },
    ]
  }
];
