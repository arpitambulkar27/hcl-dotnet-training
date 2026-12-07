 create table deoartment5(
    dno number(4),
    dname varchar2(10),
    eno number(4),
    ecity varchar2(9),
    foreign key (eno) references emp5(eno));
