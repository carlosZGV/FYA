CREATE DATABASE FYA_ColegioDB;
GO

USE FYA_ColegioDB;
GO

IF OBJECT_ID('Roles', 'U') IS NOT NULL DROP TABLE Roles;
CREATE TABLE Roles (
    RolID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL
);

IF OBJECT_ID('Usuarios', 'U') IS NOT NULL DROP TABLE Usuarios;
CREATE TABLE Usuarios (
    UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    Nombres VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NULL,
    RolID INT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (RolID) REFERENCES Roles(RolID)
);

IF OBJECT_ID('Grados', 'U') IS NOT NULL DROP TABLE Grados;
CREATE TABLE Grados (
    GradoID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL
);

IF OBJECT_ID('Secciones', 'U') IS NOT NULL DROP TABLE Secciones;
CREATE TABLE Secciones (
    SeccionID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    GradoID INT NOT NULL,
    FOREIGN KEY (GradoID) REFERENCES Grados(GradoID) ON DELETE CASCADE
);

IF OBJECT_ID('Aulas', 'U') IS NOT NULL DROP TABLE Aulas;
CREATE TABLE Aulas (
    AulaID INT IDENTITY(1,1) PRIMARY KEY,
    Codigo VARCHAR(50) NOT NULL,
    Capacidad INT NOT NULL DEFAULT 35
);

IF OBJECT_ID('Cursos', 'U') IS NOT NULL DROP TABLE Cursos;
CREATE TABLE Cursos (
    CursoID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Nivel VARCHAR(50) NOT NULL DEFAULT 'Secundaria'
);

IF OBJECT_ID('Docentes', 'U') IS NOT NULL DROP TABLE Docentes;
CREATE TABLE Docentes (
    DocenteID INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioID INT NOT NULL,
    Especialidad VARCHAR(100) NOT NULL,
    DNI VARCHAR(15) NOT NULL UNIQUE,
    Telefono VARCHAR(20) NULL,
    FOREIGN KEY (UsuarioID) REFERENCES Usuarios(UsuarioID) ON DELETE CASCADE
);

IF OBJECT_ID('Alumnos', 'U') IS NOT NULL DROP TABLE Alumnos;
CREATE TABLE Alumnos (
    AlumnoID INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioID INT NOT NULL,
    GradoID INT NOT NULL,
    SeccionID INT NOT NULL,
    DNI VARCHAR(15) NOT NULL UNIQUE,
    FechaNacimiento DATE NULL,
    NombreApoderado VARCHAR(150) NULL,
    TelefonoApoderado VARCHAR(20) NULL,
    FOREIGN KEY (UsuarioID) REFERENCES Usuarios(UsuarioID) ON DELETE CASCADE,
    FOREIGN KEY (GradoID) REFERENCES Grados(GradoID),
    FOREIGN KEY (SeccionID) REFERENCES Secciones(SeccionID)
);

IF OBJECT_ID('AsignacionesDocente', 'U') IS NOT NULL DROP TABLE AsignacionesDocente;
CREATE TABLE AsignacionesDocente (
    AsignacionID INT IDENTITY(1,1) PRIMARY KEY,
    DocenteID INT NOT NULL,
    CursoID INT NOT NULL,
    SeccionID INT NOT NULL,
    FOREIGN KEY (DocenteID) REFERENCES Docentes(DocenteID),
    FOREIGN KEY (CursoID) REFERENCES Cursos(CursoID),
    FOREIGN KEY (SeccionID) REFERENCES Secciones(SeccionID)
);

IF OBJECT_ID('Horarios', 'U') IS NOT NULL DROP TABLE Horarios;
CREATE TABLE Horarios (
    HorarioID INT IDENTITY(1,1) PRIMARY KEY,
    AsignacionID INT NOT NULL,
    DiaSemana VARCHAR(20) NOT NULL,
    HoraInicio TIME NOT NULL,
    HoraFin TIME NOT NULL,
    AulaID INT NOT NULL,
    FOREIGN KEY (AsignacionID) REFERENCES AsignacionesDocente(AsignacionID) ON DELETE CASCADE,
    FOREIGN KEY (AulaID) REFERENCES Aulas(AulaID)
);

IF OBJECT_ID('Notas', 'U') IS NOT NULL DROP TABLE Notas;
CREATE TABLE Notas (
    NotaID INT IDENTITY(1,1) PRIMARY KEY,
    AlumnoID INT NOT NULL,
    CursoID INT NOT NULL,
    Bimestre INT NOT NULL,
    NotaEvaluacion DECIMAL(4,2) NOT NULL,
    Observacion VARCHAR(255) NULL,
    FOREIGN KEY (AlumnoID) REFERENCES Alumnos(AlumnoID),
    FOREIGN KEY (CursoID) REFERENCES Cursos(CursoID)
);

IF OBJECT_ID('Asistencias', 'U') IS NOT NULL DROP TABLE Asistencias;
CREATE TABLE Asistencias (
    AsistenciaID INT IDENTITY(1,1) PRIMARY KEY,
    AlumnoID INT NOT NULL,
    CursoID INT NOT NULL,
    Fecha DATE NOT NULL,
    Estado VARCHAR(20) NOT NULL,
    Observacion VARCHAR(255) NULL,
    FOREIGN KEY (AlumnoID) REFERENCES Alumnos(AlumnoID),
    FOREIGN KEY (CursoID) REFERENCES Cursos(CursoID)
);

IF OBJECT_ID('AnotacionesConducta', 'U') IS NOT NULL DROP TABLE AnotacionesConducta;
CREATE TABLE AnotacionesConducta (
    AnotacionID INT IDENTITY(1,1) PRIMARY KEY,
    AlumnoID INT NOT NULL,
    DocenteID INT NOT NULL,
    Fecha DATE NOT NULL,
    Gravedad VARCHAR(20) NOT NULL,
    Descripcion VARCHAR(500) NOT NULL,
    FOREIGN KEY (AlumnoID) REFERENCES Alumnos(AlumnoID),
    FOREIGN KEY (DocenteID) REFERENCES Docentes(DocenteID)
);

IF OBJECT_ID('TurnosLimpieza', 'U') IS NOT NULL DROP TABLE TurnosLimpieza;
CREATE TABLE TurnosLimpieza (
    TurnoID INT IDENTITY(1,1) PRIMARY KEY,
    SeccionID INT NOT NULL,
    Fecha DATE NOT NULL,
    AlumnoID1 INT NOT NULL,
    AlumnoID2 INT NOT NULL,
    AlumnoID3 INT NOT NULL,
    FOREIGN KEY (SeccionID) REFERENCES Secciones(SeccionID),
    FOREIGN KEY (AlumnoID1) REFERENCES Alumnos(AlumnoID),
    FOREIGN KEY (AlumnoID2) REFERENCES Alumnos(AlumnoID),
    FOREIGN KEY (AlumnoID3) REFERENCES Alumnos(AlumnoID)
);

IF OBJECT_ID('Comunicados', 'U') IS NOT NULL DROP TABLE Comunicados;
CREATE TABLE Comunicados (
    ComunicadoID INT IDENTITY(1,1) PRIMARY KEY,
    DocenteID INT NOT NULL,
    SeccionID INT NOT NULL,
    Titulo VARCHAR(150) NOT NULL,
    Contenido VARCHAR(MAX) NOT NULL,
    FechaPublicacion DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (DocenteID) REFERENCES Docentes(DocenteID),
    FOREIGN KEY (SeccionID) REFERENCES Secciones(SeccionID)
);
GO

--DATOS DE PRUEBA(YA ME DIO FLOJERA)

INSERT INTO Roles (Nombre) VALUES ('Administrador'), ('Docente'), ('Alumno');

INSERT INTO Usuarios (Username, Password, Nombres, Apellidos, Email, RolID) VALUES
('admin', '123456', 'Carlos Zair', 'Guadalupe Veis', 'admin@fya.edu.pe', 1),
('docente1', '123456', 'Luis Angel', 'Salvatierra Aquino', 'lsalvatierra@fya.edu.pe', 2),
('docente2', '123456', 'María Elena', 'Cordero Vargas', 'mcordero@fya.edu.pe', 2),
('docente3', '123456', 'Roberto Carlos', 'Gómez Bolaños', 'rgomez@fya.edu.pe', 2),
('alumno1', '123456', 'Juan Diego', 'Pérez Mendoza', 'jperez@fya.edu.pe', 3),
('alumno2', '123456', 'Ana Sofía', 'Ramírez Castro', 'aramirez@fya.edu.pe', 3),
('alumno3', '123456', 'Mateo Gabriel', 'Torres Silva', 'mtorres@fya.edu.pe', 3);

INSERT INTO Grados (Nombre) VALUES 
('1ro de Secundaria'),
('2do de Secundaria'),
('3ro de Secundaria'),
('4to de Secundaria'),
('5to de Secundaria');

INSERT INTO Secciones (Nombre, GradoID) VALUES 
('Sección A', 1), ('Sección B', 1),
('Sección A', 2), ('Sección B', 2),
('Sección A', 3), ('Sección B', 3),
('Sección A', 4), ('Sección B', 4),
('Sección A', 5), ('Sección B', 5);

INSERT INTO Aulas (Codigo, Capacidad) VALUES 
('Aula 1ro A', 35), ('Aula 1ro B', 35),
('Aula 2do A', 35), ('Aula 2do B', 35),
('Aula 3ro A', 35), ('Aula 3ro B', 35),
('Aula 4to A', 35), ('Aula 4to B', 35),
('Aula 5to A', 35), ('Aula 5to B', 35),
('Laboratorio de Cómputo', 40);

INSERT INTO Cursos (Nombre, Nivel) VALUES 
('Matemáticas', 'Secundaria'),
('Comunicación', 'Secundaria'),
('Razonamiento Matemático (RM)', 'Secundaria'),
('Razonamiento Verbal (RV)', 'Secundaria'),
('Álgebra', 'Secundaria'),
('Geometría', 'Secundaria'),
('Aritmética', 'Secundaria'),
('Ciencia, Tecnología y Ambiente (CTA)', 'Secundaria'),
('Persona, Familia y Relaciones Humanas (PFRH)', 'Secundaria'),
('Historia, Geografía y Economía', 'Secundaria'),
('Inglés Técnico', 'Secundaria');

INSERT INTO Docentes (UsuarioID, Especialidad, DNI, Telefono) VALUES 
(2, 'Matemáticas y Áreas Exactas', '45879632', '987654321'),
(3, 'Comunicación y Letras', '41236589', '912345678'),
(4, 'Ciencias Sociales y Ciencias Naturales', '43567890', '955443322');

INSERT INTO Alumnos (UsuarioID, GradoID, SeccionID, DNI, FechaNacimiento, NombreApoderado, TelefonoApoderado) VALUES 
(4, 5, 9, '78965412', '2008-05-14', 'Roberto Pérez', '998877665'),
(5, 5, 9, '74125896', '2008-09-22', 'Laura Castro', '988776655'),
(6, 5, 10, '75395146', '2008-01-30', 'Elena Silva', '977665544');

INSERT INTO AsignacionesDocente (DocenteID, CursoID, SeccionID) VALUES 
(1, 1, 9),
(1, 3, 9),
(2, 2, 9), 
(3, 8, 9),
(1, 1, 10);

INSERT INTO Horarios (AsignacionID, DiaSemana, HoraInicio, HoraFin, AulaID) VALUES 
(1, 'Lunes', '08:00:00', '09:30:00', 9),     
(3, 'Martes', '08:00:00', '09:30:00', 9),    
(2, 'Miércoles', '10:00:00', '11:30:00', 9);

GO

IF OBJECT_ID('sp_ValidarUsuario', 'P') IS NOT NULL DROP PROCEDURE sp_ValidarUsuario;
GO
CREATE PROCEDURE sp_ValidarUsuario
    @p_Username VARCHAR(50),
    @p_Password VARCHAR(100)
AS
BEGIN
    SELECT u.UsuarioID, u.Username, u.Nombres, u.Apellidos, u.Email, u.RolID, r.Nombre AS NombreRol
    FROM Usuarios u
    INNER JOIN Roles r ON u.RolID = r.RolID
    WHERE u.Username = @p_Username AND u.Password = @p_Password AND u.Activo = 1;
END;
GO

IF OBJECT_ID('sp_RegistrarAlumno', 'P') IS NOT NULL DROP PROCEDURE sp_RegistrarAlumno;
GO
CREATE PROCEDURE sp_RegistrarAlumno
    @p_Username VARCHAR(50),
    @p_Password VARCHAR(100),
    @p_Nombres VARCHAR(100),
    @p_Apellidos VARCHAR(100),
    @p_Email VARCHAR(100),
    @p_GradoID INT,
    @p_SeccionID INT,
    @p_DNI VARCHAR(15),
    @p_NombreApoderado VARCHAR(150),
    @p_TelefonoApoderado VARCHAR(20)
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        INSERT INTO Usuarios (Username, Password, Nombres, Apellidos, Email, RolID, Activo)
        VALUES (@p_Username, @p_Password, @p_Nombres, @p_Apellidos, @p_Email, 3, 1);

        DECLARE @v_UsuarioID INT = SCOPE_IDENTITY();

        INSERT INTO Alumnos (UsuarioID, GradoID, SeccionID, DNI, FechaNacimiento, NombreApoderado, TelefonoApoderado)
        VALUES (@v_UsuarioID, @p_GradoID, @p_SeccionID, @p_DNI, GETDATE(), @p_NombreApoderado, @p_TelefonoApoderado);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

IF OBJECT_ID('sp_RegistrarDocente', 'P') IS NOT NULL DROP PROCEDURE sp_RegistrarDocente;
GO
CREATE PROCEDURE sp_RegistrarDocente
    @p_Username VARCHAR(50),
    @p_Password VARCHAR(100),
    @p_Nombres VARCHAR(100),
    @p_Apellidos VARCHAR(100),
    @p_Email VARCHAR(100),
    @p_Especialidad VARCHAR(100),
    @p_DNI VARCHAR(15),
    @p_Telefono VARCHAR(20)
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        INSERT INTO Usuarios (Username, Password, Nombres, Apellidos, Email, RolID, Activo)
        VALUES (@p_Username, @p_Password, @p_Nombres, @p_Apellidos, @p_Email, 2, 1);

        DECLARE @v_UsuarioID INT = SCOPE_IDENTITY();

        INSERT INTO Docentes (UsuarioID, Especialidad, DNI, Telefono)
        VALUES (@v_UsuarioID, @p_Especialidad, @p_DNI, @p_Telefono);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

IF OBJECT_ID('sp_AsignarHorario', 'P') IS NOT NULL DROP PROCEDURE sp_AsignarHorario;
GO
CREATE PROCEDURE sp_AsignarHorario
    @p_AsignacionID INT,
    @p_DiaSemana VARCHAR(20),
    @p_HoraInicio TIME,
    @p_HoraFin TIME,
    @p_AulaID INT
AS
BEGIN
    INSERT INTO Horarios (AsignacionID, DiaSemana, HoraInicio, HoraFin, AulaID)
    VALUES (@p_AsignacionID, @p_DiaSemana, @p_HoraInicio, @p_HoraFin, @p_AulaID);
END;
GO

IF OBJECT_ID('sp_EditarHorario', 'P') IS NOT NULL DROP PROCEDURE sp_EditarHorario;
GO
CREATE PROCEDURE sp_EditarHorario
    @p_HorarioID INT,
    @p_AsignacionID INT,
    @p_DiaSemana VARCHAR(20),
    @p_HoraInicio TIME,
    @p_HoraFin TIME,
    @p_AulaID INT
AS
BEGIN
    UPDATE Horarios
    SET AsignacionID = @p_AsignacionID,
        DiaSemana = @p_DiaSemana,
        HoraInicio = @p_HoraInicio,
        HoraFin = @p_HoraFin,
        AulaID = @p_AulaID
    WHERE HorarioID = @p_HorarioID;
END;
GO
