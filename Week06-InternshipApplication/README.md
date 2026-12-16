\# Week 06 - Internship Application (Windows Forms)



\## Description

A professional Windows Forms desktop application developed in C# (.NET Framework) for managing student internship applications. The project applies modern GUI design principles, input masking, bounded date selection, and two-layer (format and semantic) validation.



\## Features

\- \*\*Grouped \& Ordered Layout:\*\* Organized into `Student Information` and `Application Details` GroupBoxes with logical TabIndex order.

\- \*\*Controlled Input:\*\* Uses `MaskedTextBox` for 8-digit Student ID and 11-digit phone number, `ComboBox` (`DropDownList`) for 8 engineering departments and 6 industry sectors, and `DateTimePicker` for bounded date selection.

\- \*\*Two-Layer Validation (`ValidateApplication()`):\*\* Verifies both input format (`MaskCompleted`, non-empty strings) and semantic rules (start date strictly between today and one year ahead).

\- \*\*State Reset (`ClearForm()`):\*\* Resets all controls to their default state and returns focus to the first input field.



\## Controls Used

\- `GroupBox` (`grpStudent`, `grpApplication`)

\- `MaskedTextBox` (`mtxtStudentId`, `mtxtPhone`)

\- `TextBox` (`txtName`)

\- `ComboBox` (`cmbDepartment`, `cmbSector`)

\- `DateTimePicker` (`dtpStartDate`)

\- `Button` (`btnSubmit`, `btnClear`)

\- `Label` (`lblStatus` and field captions)



\## Validation Rules

1\. \*\*Student ID:\*\* Must contain exactly 8 numeric digits (`Mask = "00000000"` and `MaskCompleted == true`).

2\. \*\*Full Name:\*\* Cannot be empty or whitespace; must be at least 3 characters long.

3\. \*\*Department \& Sector:\*\* Must have a valid selected item (`SelectedIndex != -1`).

4\. \*\*Start Date:\*\* Must be a real calendar date between `DateTime.Today` and `DateTime.Today.AddYears(1)`.

5\. \*\*Phone Number:\*\* Must match the complete `0000-000-0000` mask pattern.



\## How to Run

1\. Open `Forms/InternshipApplication/InternshipApplication.slnx` (or `.sln`) in \*\*Visual Studio 2022\*\*.

2\. Press \*\*F5\*\* or click \*\*Start\*\* to build and run the application.

3\. Fill in all required fields and click \*\*Submit\*\* to validate and submit the application.



\## AI Usage

1\. \*\*AI Tool Used:\*\* Gemini

2\. \*\*Prompt:\*\* "Create a Windows Forms Internship Application in C# (.NET Framework) with GroupBoxes, MaskedTextBox for 8-digit ID and phone, DateTimePicker bounded within 1 year, ComboBoxes for department and sector, ValidateApplication(), and ClearForm() methods."

3\. \*\*Generated Code:\*\* Generated the form layout setup (`SetupUI`), event handlers (`btnSubmit\_Click`, `btnClear\_Click`), `ValidateApplication()`, and `ClearForm()` in `Form1.cs`.

4\. \*\*What I Understood:\*\* How `MaskedTextBox.MaskCompleted` prevents incomplete format inputs, how `DateTimePicker.MinDate` and `MaxDate` enforce semantic date boundaries at the UI level, and how separating `ValidateApplication()` and `ClearForm()` keeps button event handlers clean.

5\. \*\*What I Tested:\*\* Tested empty fields, partial Student IDs (e.g., 5 digits), incomplete phone numbers, unselected ComboBoxes, and valid submissions.

6\. \*\*Problem Found:\*\* Initially, after `MessageBox.Show("Success")` closed, `ClearForm()` reset `lblStatus.Text` back to `"Status: Ready"` before the user could see the confirmation status on the form.

7\. \*\*Modification I Made:\*\* Reordered the statements inside `btnSubmit\_Click` so that `lblStatus.Text = "Status: Application submitted successfully!";` executes right after `ClearForm()`.

8\. \*\*Why My Modification Was Necessary:\*\* Ensures the user receives persistent visual confirmation on the form's status bar even after the input fields are cleared for the next entry.



\## Known Limitations

\- Submitted applications are displayed in a summary dialog and not yet persisted to a file or database (scheduled for Week 09).

