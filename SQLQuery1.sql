create database Biblioteca 

Create table Autor (CodigoAutor int primary key identity (1,1),
Nombre varchar (55),
FechaNacimiento varchar (30),
Nacionalidad varchar (50)
);

insert into Autor values ('Angel Arguera','2008-07-14','Salvadoreño')
insert into Autor values ('Nelson Arguera','1971-07-24','Salvadoreño')
insert into Autor values ('Emerson Gonzalez','1999-05-14','Mexicano')


Create table Libro (Codigolibro int primary key identity (1,1),
Titulo varchar (50),
ISBN varchar (50),
AñoEdicion varchar (50),
CodigoEditorial int 
foreign key (CodigoEditorial) references Editorial (CodigoEditorial)
)

insert into Libro Values ('La caperusita roja','AD45S','2019-05-01', 2)
insert into Libro Values ('Los ojos de mi princesa','6584JSA','2020-01-20', 4)
insert into Libro Values ('Los tres cerditos','WQJ58','2000-07-12', 6 )



Create table Editorial (CodigoEditorial int primary key identity (2,2),
Nombre  varchar (50),
Pais varchar (50)
);

Insert into Editorial values ('Santillana','El Salvador')
insert into Editorial values ('La constancia', 'Mexico')
insert into Editorial values ('Espaguetini', 'Italia')





Create table Detalles_AutorLibro (
CodigoAutor int 
foreign key (CodigoAutor) references Autor (CodigoAutor),
CodigoLibro int 
foreign key (CodigoLibro) references Libro (CodigoLibro),
fecha varchar (30)
)


insert into Detalles_AutorLibro values (1,2,'2020-01-20')
insert into Detalles_AutorLibro values (2,1,'2019-05-01')
insert into Detalles_AutorLibro values (3,3,'2000-07-12')

select *from Autor
select *from Libro
select *from Editorial
select *from Detalles_AutorLibro


drop table Autor 
drop table Libro
drop table Editorial
Drop table Detalles_AutorLibro

 