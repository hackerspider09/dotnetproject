select * from Users;

select * from Students;

select * from Teachers;

select * from Appointments;

select * from TeacherAvailabilities;


update Users
set Role='Admin'
where UserId=1003;


delete Students
where StudentId=1002