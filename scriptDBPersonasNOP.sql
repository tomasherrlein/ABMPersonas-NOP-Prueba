create database DBPersonas
GO
use DBPersonas
GO

CREATE TABLE Sectores (
	Id INT NOT NULL IDENTITY(1,1),
	Nombre varchar(50) not null,
	CONSTRAINT PK_Sectores PRIMARY KEY(Id)
)
GO

CREATE TABLE Puestos (
	Id INT NOT NULL IDENTITY(1,1),
	Nombre varchar(50) not null,
	SectorId INT not null,
	CONSTRAINT PK_Puestos PRIMARY KEY(Id),
	CONSTRAINT FK_Puestos_Sectores FOREIGN KEY(SectorId) REFERENCES Sectores(Id)

)
GO

CREATE TABLE Personas (
	Id INT NOT NULL IDENTITY(1,1),
	Nombre varchar(50) not null,
	Apellido varchar(50) not null,
	PuestoId int not null,

	CONSTRAINT PK_Personas PRIMARY KEY(Id),
	CONSTRAINT FK_Personas_Puestos FOREIGN KEY(PuestoId) REFERENCES Puestos(Id)
)
GO

Insert into Sectores Select 'Sistemas' UNION Select 'Compras'
insert into Puestos Select 'Programador', 1 UNION Select 'Lider Tecnico'
insert into Puestos Select 'Gerente', 2 UNION Select 'Asistente', 2
GO

insert into Personas Select 'Tomás', 'Herrlein', 1
insert into Personas Select 'Juan', 'Dominguez', 2
GO

--Consulta de prueba
select PE.Nombre, PE.Apellido, PU.Nombre AS Puesto, S.Nombre As Sector from personas PE 
inner join Puestos PU on PuestoId = PU.Id
inner join Sectores S on SectorId = S.Id
GO