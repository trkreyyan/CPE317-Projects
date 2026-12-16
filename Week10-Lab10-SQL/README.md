# Week 10 - Lab 10 (Part A): SQL & SQLite Fundamentals

## Overview
This folder contains the SQLite database (`StudentManagement.db`), executed SQL script (`lab10_queries.sql`), and verification screenshot for **Lab 10 — Part A: Seven Steps (SQL)**.

## Completed Steps
1. **Create Database & Table:** Created `StudentManagement.db` and the `Students` table with `PRIMARY KEY`, `NOT NULL`, and `CHECK` constraints.
2. **Insert Data:** Populated 10 student records (`20250001` – `20250010`).
3. **Select Queries:** Executed 5 distinct `SELECT` queries using column projection, `WHERE`, `LIKE`, and `ORDER BY`.
4. **Safe Update:** Updated student `20250002` using the Safety Trio (`SELECT` -> `UPDATE` -> `SELECT`).
5. **Safe Delete:** Removed student `20250006` and verified deletion (`SELECT` -> `DELETE` -> `SELECT`).
6. **Extension:** Queried the highest GPA using `SELECT Name, Department, MAX(GPA)`.

## Screenshot
![Lab 10 SQL Execution](screenshot_v2.png)