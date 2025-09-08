-- Step 1: Create the employee table
CREATE TABLE employee (
    emp_id INT PRIMARY KEY,
    emp_name VARCHAR(100),
    emp_age INT,
    city VARCHAR(100),
    emp_salary DECIMAL(10,2)
);

-- Step 2: Insert 20 employee records
INSERT INTO employee (emp_id, emp_name, emp_age, city, emp_salary) VALUES
(1, 'Rahul Sharma', 28, 'Delhi', 55000.00),
(2, 'Priya Verma', 26, 'Mumbai', 60000.00),
(3, 'Amit Kumar', 35, 'Bangalore', 72000.00),
(4, 'Sneha Reddy', 30, 'Hyderabad', 65000.00),
(5, 'Vikram Singh', 40, 'Chennai', 80000.00),
(6, 'Meena Joshi', 27, 'Pune', 52000.00),
(7, 'Rohit Mehta', 33, 'Delhi', 70000.00),
(8, 'Anita Desai', 29, 'Mumbai', 58000.00),
(9, 'Karan Patel', 32, 'Ahmedabad', 61000.00),
(10, 'Divya Kapoor', 24, 'Kolkata', 47000.00),
(11, 'Sunil Yadav', 45, 'Jaipur', 90000.00),
(12, 'Ritika Rao', 31, 'Bangalore', 63000.00),
(13, 'Ajay Nair', 36, 'Kochi', 75000.00),
(14, 'Neha Gupta', 25, 'Delhi', 54000.00),
(15, 'Suresh Babu', 38, 'Hyderabad', 82000.00),
(16, 'Pooja Mishra', 27, 'Lucknow', 51000.00),
(17, 'Arjun Das', 34, 'Kolkata', 67000.00),
(18, 'Kavya Iyer', 29, 'Chennai', 59000.00),
(19, 'Rajesh Pawar', 41, 'Pune', 78000.00),
(20, 'Shalini Menon', 26, 'Bangalore', 56000.00);


create function dbo.empcheck()

RETURNS table 
as
RETURN
select * from employee where emp_id=14

/* -----------------------------------------------------*/

Scalar valued functions:

CREATE FUNCTION dbo.Calculate

(

@Price DECIMAL (10,2),
@Quantity INT
)

RETURNS DECIMAL (10,2)

AS

BEGIN

RETURN @Price @Quantity;

END

SELECT dbo.CalculateTotal (100.50 3 AS TotalAmount:

/* ----------------------------------------------------------*/

--another example on scalar valued functions

-- Function to calculate discounted price based on price and discount rate
CREATE FUNCTION dbo.GetDiscountedPrice
(
    @Price DECIMAL(10,2), 
    @DiscountRate DECIMAL(5,2)
)
RETURNS DECIMAL(10,2)
AS
BEGIN
    RETURN @Price - (@Price * @DiscountRate / 100);
END;

SELECT dbo.GetDiscountedPrice(1000.00, 15.00) AS DiscountedPrice;
-- Output: 850.00

--create a scalar valued function to calculate and display area of a circle.

-- Function to calculate area of a circle given the radius
CREATE FUNCTION dbo.GetCircleArea
(
    @Radius DECIMAL(10,2)
)
RETURNS DECIMAL(20,4)
AS
BEGIN
    DECLARE @Area DECIMAL(20,4);
    SET @Area = PI() * POWER(@Radius, 2);
    RETURN @Area;
END;

-- Example: radius = 5.50
SELECT dbo.GetCircleArea(5.50) AS CircleArea;
-- Output: 95.0332
============================================================================

--Department table
CREATE TABLE Department (
    dept_id INT PRIMARY KEY,
    dept_name VARCHAR(100)
);
INSERT INTO Department (dept_id, dept_name) VALUES
(1, 'HR'),
(2, 'Finance'),
(3, 'IT'),
(4, 'Marketing');

-- Employee1 table
CREATE TABLE Employee1 (
    emp_id INT PRIMARY KEY,
    emp_name VARCHAR(100),
    emp_age INT,
    emp_salary DECIMAL(10,2),
    dept_id INT,
    FOREIGN KEY (dept_id) REFERENCES Department(dept_id)
);

INSERT INTO Employee1 (emp_id, emp_name, emp_age, emp_salary, dept_id) VALUES
(101, 'Rahul Sharma', 28, 55000.00, 1),
(102, 'Priya Verma', 26, 60000.00, 3),
(103, 'Amit Kumar', 35, 72000.00, 2),
(104, 'Sneha Reddy', 30, 65000.00, 3),
(105, 'Rohit Mehta', 33, 70000.00, NULL); 

/*-- inner join */

SELECT e.emp_name, d.dept_name
FROM Employee1 e
INNER JOIN Department d ON e.dept_id = d.dept_id;

--LEFT JOIN

SELECT e.emp_name, d.dept_name
FROM Employee1 e
LEFT JOIN Department d ON e.dept_id = d.dept_id;

--RIGHT JOIN

SELECT e.emp_name, d.dept_name
FROM Employee1 e
RIGHT JOIN Department d ON e.dept_id = d.dept_id;

--FULL OUTER JOIN

SELECT e.emp_name, d.dept_name
FROM Employee1 e
FULL OUTER JOIN Department d ON e.dept_id = d.dept_id;

--LEFT OUTER join

SELECT e.emp_name, d.dept_name
FROM Employee1 e
LEFT OUTER JOIN Department d ON e.dept_id = d.dept_id;

 -- RIGHT OUTER JOIN
 
SELECT e.emp_name, d.dept_name
FROM Employee1 e
RIGHT OUTER JOIN Department d ON e.dept_id = d.dept_id;

-- CROSS JOIN
SELECT e.emp_name, d.dept_name
FROM Employee1 e
CROSS JOIN Department d

SELECT e.emp_name, d.dept_name, e.emp_salary
FROM Employee1 e
INNER JOIN Department d ON e.dept_id = d.dept_id
WHERE e.emp_salary > 60000;


select * from Employee1
intersect
select * from customer
========================================================================================

CREATE TABLE Students (
    student_id INT PRIMARY KEY,
    student_name VARCHAR(100),
    age INT
);
INSERT INTO Students (student_id, student_name, age) VALUES
(1, 'Rahul Sharma', 20),
(2, 'Priya Verma', 21),
(3, 'Amit Kumar', 22),
(4, 'Sneha Reddy', 23),
(5, 'Karan Patel', 21),
(6, 'Neha Gupta', 20);  

CREATE TABLE Courses (
    course_id INT PRIMARY KEY,
    course_name VARCHAR(100),
    student_id INT  -- Foreign key to Students table
);

INSERT INTO Courses (course_id, course_name, student_id) VALUES
(101, 'Math', 1),
(102, 'Science', 2),
(103, 'English', 3),
(104, 'History', 4),
(105, 'Computer Science', 7); 

select * from Students where student_id = 1
except
select * from Courses where course_id =1

/*------------------------------------------------------*/

-- Stored Procedures


create proc displayallempdetails
as
  begin
     select * from Employee1
  end

  exec displayallempdetails


  --------Input and Output Parameters

CREATE PROCEDURE SimpleInOutProcedure

     @input INT,

      @inOutParam INT OUTPUT
AS
BEGIN
SET @inOutParam = @inOutParam + @input
END

DECLARE @val INT = 5

EXEC SimpleInOutProcedure @input = 3, @inOutParam = @val OUTPUT

PRINT @val -- Output will be 8

Declare @val1 int;
Declare @val2 int;

BEGIN TRY
Set @val1=8;
Set @val2=@val1%2;

if @val1=1
    Print ' Error Not Occur'
else
Begin
    Print 'Error Occur';
    Throw 60000,'Number Is Even',5
End

END TRY
BEGIN CATCH
Print 'Error Occur that is:'
Print Error_Message()
END CATCH









