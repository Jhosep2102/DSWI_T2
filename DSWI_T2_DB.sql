CREATE DATABASE DSWI_T2_DB;
GO

USE DSWI_T2_DB;
GO

CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(20) NULL,
    EnrollmentDate DATE NOT NULL CONSTRAINT DF_Students_EnrollmentDate DEFAULT (CAST(GETDATE() AS DATE)),
    IsActive BIT NOT NULL CONSTRAINT DF_Students_IsActive DEFAULT (1),
    CONSTRAINT PK_Students PRIMARY KEY (StudentId),
    CONSTRAINT UQ_Students_Email UNIQUE (Email)
);
GO

CREATE TABLE Courses (
    CourseId INT IDENTITY(1,1) NOT NULL,
    Code NVARCHAR(20) NOT NULL,
    Name NVARCHAR(150) NOT NULL,
    Credits INT NOT NULL,
    Description NVARCHAR(500) NULL,
    CONSTRAINT PK_Courses PRIMARY KEY (CourseId),
    CONSTRAINT UQ_Courses_Code UNIQUE (Code)
);
GO

CREATE TABLE StudentCourses (
    StudentCourseId INT IDENTITY(1,1) NOT NULL,
    StudentId INT NOT NULL,
    CourseId INT NOT NULL,
    EnrolledAt DATETIME2 NOT NULL CONSTRAINT DF_StudentCourses_EnrolledAt DEFAULT (GETDATE()),
    Grade DECIMAL(5, 2) NULL,
    CONSTRAINT PK_StudentCourses PRIMARY KEY (StudentCourseId),
    CONSTRAINT UQ_StudentCourses_Student_Course UNIQUE (StudentId, CourseId),
    CONSTRAINT FK_StudentCourses_Students FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
    CONSTRAINT FK_StudentCourses_Courses FOREIGN KEY (CourseId) REFERENCES Courses(CourseId) ON DELETE CASCADE
);
GO

INSERT INTO Courses (Code, Name, Credits, Description)
VALUES
    ('DSWI-101', 'Desarrollo de Servicios Web I', 4, 'Fundamentos de arquitectura web, ASP.NET Core MVC y acceso a datos.'),
    ('BDAT-201', 'Base de Datos Avanzada', 4, 'Modelado relacional, normalizacion, consultas SQL y optimizacion.'),
    ('POOI-102', 'Programacion Orientada a Objetos', 3, 'Principios SOLID, patrones de diseno y arquitectura en capas.'),
    ('APIR-301', 'Arquitectura de APIs REST', 4, 'Diseno e implementacion de servicios RESTful con .NET y OpenAPI.'),
    ('SEGU-204', 'Seguridad en Aplicaciones Web', 3, 'Autenticacion, autorizacion, JWT y proteccion contra vulnerabilidades.'),
    ('CLOU-305', 'Desarrollo en la Nube', 3, 'Despliegue de aplicaciones web, contenedores y servicios cloud.');
GO
