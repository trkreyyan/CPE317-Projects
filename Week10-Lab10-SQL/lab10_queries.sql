-- 1. CREATE TABLE (Slayt 37 & 116)
CREATE TABLE Students (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    Department TEXT NOT NULL,
    Level INTEGER CHECK (Level BETWEEN 1 AND 4),
    GPA REAL DEFAULT 0.0 CHECK (GPA BETWEEN 0 AND 4)
);

-- 2. INSERT 10 STUDENTS (Ids 20250001 - 20250010)
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250001, 'Elif Demir', 'Computer Engineering', 3, 3.40);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250002, 'Ali Yilmaz', 'Mechanical Engineering', 1, 2.85);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250003, 'Zeynep Kaya', 'Computer Engineering', 2, 3.75);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250004, 'Mert Aslan', 'Electrical Engineering', 4, 3.12);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250005, 'Ayse Sahin', 'Industrial Engineering', 2, 3.58);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250006, 'Can Ozturk', 'Computer Engineering', 1, 2.60);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250007, 'Selin Celik', 'Mechanical Engineering', 3, 3.25);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250008, 'Burak Aydin', 'Electrical Engineering', 2, 2.95);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250009, 'Deniz Yildiz', 'Industrial Engineering', 4, 3.82);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250010, 'Ece Karaca', 'Computer Engineering', 3, 3.48);

-- 3. FIVE SELECTs (Columns, WHERE, LIKE, ORDER BY, Named columns)
SELECT * FROM Students;
SELECT Name, Department, GPA FROM Students WHERE Department = 'Computer Engineering';
SELECT Id, Name, GPA FROM Students WHERE Name LIKE '%a%';
SELECT Name, Level, GPA FROM Students ORDER BY GPA DESC;
SELECT Name, GPA FROM Students WHERE Level >= 3 ORDER BY Name ASC;

-- 4. UPDATE ONE STUDENT BY KEY (Safety Trio: SELECT -> UPDATE -> SELECT)
SELECT * FROM Students WHERE Id = 20250002;
UPDATE Students SET GPA = 3.20 WHERE Id = 20250002;
SELECT * FROM Students WHERE Id = 20250002;

-- 5. DELETE ONE STUDENT (Safety Trio: SELECT -> DELETE -> SELECT)
SELECT * FROM Students WHERE Id = 20250006;
DELETE FROM Students WHERE Id = 20250006;
SELECT * FROM Students WHERE Id = 20250006;

-- 7. EXTENSION: BEST STUDENT
SELECT Name, Department, MAX(GPA) AS HighestGPA FROM Students;