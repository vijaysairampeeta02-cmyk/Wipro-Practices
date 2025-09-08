create table person
(
id int primary key,
lastname varchar(50),
firstname varchar(50),
age int
)

insert into person (id, lastname, firstname, age) values 
(122, 'shaik','vaseem',22),
(123, 'vemula','durgaprasad',25),(124,'challa','dhanush',23),
(125,'peeta','sairam',23)

select * from person


/*default constarints*/

create table emp 
(
id int ,
lastname varchar(50),
firstname varchar(50),
city varchar(60) default 'Mumbai'
)

insert into emp (id, lastname, firstname) values (122, 'shaik','vaseem')
select * from emp

/* ------------------------------------------------------------------------*/



CREATE TABLE orders
(
  orderid INT,
  number INT,
  person_id INT,
  PRIMARY KEY (orderid),
  FOREIGN KEY (person_id) REFERENCES person(id)
);

select * from orders

/* -----------------------------------------------------------*/

select abs(15),abs(-15),abs(0)

select ceiling(3.14526)

select ascii ('B')

select replicate ('india',10)

/* date -----------------------------------------------------*/
select getdate()

select dateadd(day, 2,getdate())

select dateadd(month, 2, getdate())

select dateadd(year, 2,getdate())

select datepart(day,getdate())

select datepart (day, '2025-08-1')

select datepart (month, '2025-08-1')

select datepart (year, '2025-08-1')

select datepart(dayofweek, '2025-08-01')



-- displays 
select datediff (day, '2025/8/1', '2025/8/25')

select datediff (month, '2025/8/1','2025/8/25')

select datediff(year, '2025/8/1', '2025/8/25')

create table emp1
(
id int not null,
emp_name varchar(30),
emp_age int
)




begin

delete from employee where empid=1000

commit

begin

delete from employee where empid=1000

rollback transaction

end