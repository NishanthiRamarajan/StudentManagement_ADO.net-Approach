# ER diagram

```mermaid
erDiagram
    Users ||--o| Students : "is a"
    Users ||--o| Teachers : "is a"
    Students ||--o{ StudentSubjects : enrols
    Subjects ||--o{ StudentSubjects : has
    Teachers ||--o{ TeacherSubjects : teaches
    Subjects ||--o{ TeacherSubjects : taught_by
    Students ||--o{ StudentTeacherAssignments : mentored
    Teachers ||--o{ StudentTeacherAssignments : mentors
    Students ||--o{ Attendance : has
    Subjects ||--o{ Attendance : for
    Subjects ||--o{ Examinations : has
    Examinations ||--o{ Marks : has
    Students ||--o{ Marks : scores
    Students ||--o{ Timetable : attends
    Teachers ||--o{ Timetable : conducts
    Subjects ||--o{ Timetable : covers
```

## Normalization
- **1NF** - every column holds one atomic value; every table has a primary key.
- **2NF** - non-key columns depend on the whole key. Many-to-many data lives in its own tables
  (`StudentSubjects`, `TeacherSubjects`), not in repeated columns.
- **3NF** - person data (name, DOB, email, password) is stored once in `Users`; `Students` and
  `Teachers` only hold role-specific attributes. `Marks` stores `MarksObtained` only; total marks,
  percentage and grade come from `Examinations` through a JOIN instead of being duplicated.

## Joins used by the API
- Students + Users: `Students s INNER JOIN Users u ON s.UserId = u.UserId`
- Marks + Examinations: `Marks M INNER JOIN Examinations E ON M.ExaminationId = E.ExaminationId`
- Dashboard uses sub-queries (`SELECT COUNT(*) ...`, `AVG(MarksObtained)`) per student.
