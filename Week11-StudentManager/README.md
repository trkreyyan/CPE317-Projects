# Week 11 Lab — Student Manager (CRUD in Practice)

## Overview
A Windows Forms CRUD desktop application built with C# and SQLite (`Microsoft.Data.Sqlite`) using parameterised queries, `DataTable` binding, `ExecuteScalar()`, and UI validation.

## Project Structure
- `Data/Db.cs`: Centralised connection management (`kbu_students.db`) and parameterised CRUD methods (`LoadStudents`, `GetStudentCount`, `CreateStudent`, `UpdateStudent`, `DeleteStudent`).
- `Form1.cs`: UI validation gate, `DataGridView` selection binding, and Add/Edit/Delete/Refresh event handlers.

## Test Cases (Slide 69)
| # | Test | Expected | Status |
|---|---|---|---|
| 1 | Open the form | All students and count shown | Pass |
| 2 | Add a valid student | Added; grid refreshed | Pass |
| 3 | Add with an empty name | Rejected with a message | Pass |
| 4 | GPA = abc | Rejected | Pass |
| 5 | GPA = -1 | Rejected | Pass |
| 6 | GPA = 5 | Rejected | Pass |
| 7 | Click a grid row | Editors filled | Pass |
| 8 | Edit an existing student | Updated; rows == 1 | Pass |
| 9 | Edit a record deleted elsewhere | 0 rows; message and refresh | Pass |
| 10 | Delete and confirm | Deleted | Pass |
| 11 | Delete and cancel | Student remains | Pass |
| 12 | Restart the application | Data still present | Pass |

## Screenshot
![Student Manager Week 11 Lab](screenshot.png)