export interface User {
    username: string;
    fullName: string;
    token: string;
    role: string;
}

export interface Assignment {
    id?: number;
    title: string;
    description: string;
    dueDate: string;
    teacherId?: number;
}

export interface Attendance {
    studentId: number;
    date: string;
    isPresent: boolean;
    studentName?: string;
}

export interface Announcement {
    id?: number;
    title: string;
    content: string;
    createdAt?: string;
    createdBy?: string;
}

export interface Submission {
    id?: number;
    assignmentId: number;
    content: string;
    studentName?: string;
}
