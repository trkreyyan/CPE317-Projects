\# Week 09 - KBU Student Affairs Workstation (Lab \& Assignment 9)



\## Description

An integrated Windows Forms desktop workstation built in C# (.NET Framework) demonstrating all \*\*seven functional groups\*\* of the Windows Forms Toolbox: Standard Controls, Containers, Menus \& Toolbars, Data-Bound Controls, Standard Dialogs, Non-Visual Components, and Printing.



\## Implemented Deliverables (A1 – A4)

\- \*\*A1 (Full Coverage):\*\* Integrates `MenuStrip`, `ToolStrip`, `StatusStrip`, adaptive `ContextMenuStrip`, `TabControl`, `SplitContainer`, `GroupBox`, `DataGridView` + `BindingSource` + `BindingNavigator`, `OpenFileDialog`, `SaveFileDialog`, `FontDialog`, `ColorDialog`, `Timer`, `BackgroundWorker`, `ErrorProvider`, `ToolTip`, `NotifyIcon`, and `PrintDocument` + `PrintPreviewDialog`.

\- \*\*A2 (Validation \& Test Table):\*\* Live `ErrorProvider` checks on E-mail format and semantic GPA boundaries (`0.00` – `4.00`).

\- \*\*A3 (CSV Round-Trip):\*\* Exports all student records to `.csv` via `SaveFileDialog` and re-imports them asynchronously without UI freezing via `OpenFileDialog` + `BackgroundWorker`.

\- \*\*A4 (Paged Print Report):\*\* Renders a multi-page report with headers and margin bounds via `PrintPreviewDialog`.



\## A2 — Validation Test Table

| Field | Test Input | Expected Result | Status |

| :--- | :--- | :--- | :--- |

| \*\*E-Mail\*\* | `ayse.yilmaz@ogrenci.karabuk.edu.tr` | ErrorProvider icon cleared; valid input accepted | \*\*Accepted\*\* |

| \*\*E-Mail\*\* | `ayse.yilmaz#uni.edu` | Red `ErrorProvider` icon displayed (`@` missing) | \*\*Rejected\*\* |

| \*\*E-Mail\*\* | `""` (Empty / Whitespace) | Red `ErrorProvider` icon displayed | \*\*Rejected\*\* |

| \*\*GPA\*\* | `3.42` | ErrorProvider icon cleared; within `\[0.00, 4.00]` | \*\*Accepted\*\* |

| \*\*GPA\*\* | `0.00` / `4.00` | Boundary values accepted cleanly | \*\*Accepted\*\* |

| \*\*GPA\*\* | `4.75` | Red `ErrorProvider` icon displayed (`> 4.00`) | \*\*Rejected\*\* |

| \*\*GPA\*\* | `-0.50` | Red `ErrorProvider` icon displayed (`< 0.00`) | \*\*Rejected\*\* |



\## Screenshots

\- `screenshots/01\_main\_grid\_and\_validation.png` — Master-detail grid view and `ErrorProvider` validation.

\- `screenshots/02\_preferences\_tab.png` — `TabControl` customization with `FontDialog` and `ColorDialog`.

\- `screenshots/03\_print\_preview.png` — Multi-page student report in `PrintPreviewDialog`.

