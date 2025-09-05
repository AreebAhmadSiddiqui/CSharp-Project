

-- CREATE TABLE
-- IF NOT EXISTS Department
-- (
--     departmentId INTEGER PRIMARY KEY AUTOINCREMENT,
--     departmentName TEXT
-- );

-- insert into Department( departmentName)
-- values ("CSE"),("ECE"),("EEE");


-- select * from Department;


-- drop table course;

-- CREATE TABLE IF NOT EXISTS Course
-- (
--     courseId INTEGER PRIMARY KEY AUTOINCREMENT,
--     courseName TEXT,
--     departmentId INTEGER NOT NULL,
--     FOREIGN KEY (departmentId) REFERENCES Department (departmentId) 
-- );

-- insert into Course( courseName, departmentId)
-- values ("Data Structures",1),("Operating Systems",1),("Machine Learning",1),("Digital Electronics",2),("Signal Processing",2),("Microcontrollers",2),("Power Systems",3),("Electrical Machines",3),("Control Systems",3);


-- select * from Course;


-- select departmentName,courseName
-- from Department d
-- join course c
-- on d.departmentId=c.departmentId;

drop table student;
select * from Student;
-- SELECT (datetime('now','localtime'));