select * from Employee1

Create view empview1

as

select emp_id, emp_name, emp_salary from Employee1 where emp_id=103

select * from empview1

Create view empview2

as

select * from Employee1 where emp_salary > 50000.00

=======================================================================================
alter view empview1
as 
select * from Employee1 where emp_age = 45

select * from empview1

-----------------------------------------------------------------
drop view empview1

-------------------------------------------------------------------

CREATE VIEW emp_view AS
SELECT *
FROM Employee1 E
JOIN Department D ON E.dept_name = D.dept_id
select * from Department


/*-----------------------------------------------------------------*/

CREATE TABLE Customers (
    customer_id INT ,
    name VARCHAR(100),
    city VARCHAR(100)
);

INSERT INTO Customers (customer_id, name, city) VALUES
(101, 'Alice', 'New York'),
(102, 'Bob', 'Los Angeles'),
(103, 'Charlie', 'Chicago');

CREATE TABLE Orders (
    order_id INT PRIMARY KEY,
    customer_id INT,
    amount DECIMAL(10, 2),
    
);

INSERT INTO Orders (order_id, customer_id, amount) VALUES
(101, 1, 250.00),
(102, 1, 125.50),
(103, 2, 300.00),
(104, 3, 75.75);

                                                              select * from Students
CREATE VIEW customer_orders_view AS
SELECT e.emp_name, d.dept_name
FROM Employee1 e
INNER JOIN Department d ON e.dept_id = d.dept_id;

select * from customer_orders_view


/*-------------------------------------------------------------------*/

create index idx_student_id
on Students (student_id ,age);
drop index idx_student_id on Students