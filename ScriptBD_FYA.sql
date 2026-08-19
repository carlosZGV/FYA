IF DB_ID('FYA_ColegioDB') IS NULL
BEGIN
    CREATE DATABASE FYA_ColegioDB;
END;
GO

USE FYA_ColegioDB;
GO


DROP TABLE IF EXISTS TurnosLimpiezaDetalle;
DROP TABLE IF EXISTS Comunicados;
DROP TABLE IF EXISTS AnotacionesConducta;
DROP TABLE IF EXISTS Asistencias;
DROP TABLE IF EXISTS Notas;
DROP TABLE IF EXISTS Horarios;
DROP TABLE IF EXISTS Evaluaciones;
DROP TABLE IF EXISTS TurnosLimpieza;
DROP TABLE IF EXISTS AsignacionesDocente;
DROP TABLE IF EXISTS Alumnos;
DROP TABLE IF EXISTS Docentes;
DROP TABLE IF EXISTS Cursos;
DROP TABLE IF EXISTS Aulas;
DROP TABLE IF EXISTS Secciones;
DROP TABLE IF EXISTS Grados;
DROP TABLE IF EXISTS Usuarios;
DROP TABLE IF EXISTS Roles;
GO


CREATE TABLE Roles (
    RolID INT IDENTITY(1,1) NOT NULL,
    Nombre VARCHAR(50) NOT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (RolID),
    CONSTRAINT UQ_Roles_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE Usuarios (
    UsuarioID INT IDENTITY(1,1) NOT NULL,
    Username VARCHAR(50) NOT NULL,
    Password VARCHAR(255) NOT NULL,
    Nombres VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NULL,
    RolID INT NOT NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT (1),
    CONSTRAINT PK_Usuarios PRIMARY KEY (UsuarioID),
    CONSTRAINT UQ_Usuarios_Username UNIQUE (Username),
    CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (RolID)
        REFERENCES Roles(RolID)
);
GO

CREATE TABLE Grados (
    GradoID INT IDENTITY(1,1) NOT NULL,
    Nombre VARCHAR(50) NOT NULL,
    CONSTRAINT PK_Grados PRIMARY KEY (GradoID),
    CONSTRAINT UQ_Grados_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE Secciones (
    SeccionID INT IDENTITY(1,1) NOT NULL,
    Nombre VARCHAR(50) NOT NULL,
    GradoID INT NOT NULL,
    CONSTRAINT PK_Secciones PRIMARY KEY (SeccionID),
    CONSTRAINT UQ_Secciones_Grado_Nombre UNIQUE (GradoID, Nombre),
    CONSTRAINT FK_Secciones_Grados FOREIGN KEY (GradoID)
        REFERENCES Grados(GradoID)
        ON DELETE CASCADE
);
GO

CREATE TABLE Aulas (
    AulaID INT IDENTITY(1,1) NOT NULL,
    Codigo VARCHAR(50) NOT NULL,
    Capacidad INT NOT NULL CONSTRAINT DF_Aulas_Capacidad DEFAULT (35),
    CONSTRAINT PK_Aulas PRIMARY KEY (AulaID),
    CONSTRAINT UQ_Aulas_Codigo UNIQUE (Codigo),
    CONSTRAINT CK_Aulas_Capacidad CHECK (Capacidad > 0)
);
GO

CREATE TABLE Cursos (
    CursoID INT IDENTITY(1,1) NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Nivel VARCHAR(50) NOT NULL CONSTRAINT DF_Cursos_Nivel DEFAULT ('Secundaria'),
    CONSTRAINT PK_Cursos PRIMARY KEY (CursoID),
    CONSTRAINT UQ_Cursos_Nombre_Nivel UNIQUE (Nombre, Nivel)
);
GO

CREATE TABLE Docentes (
    DocenteID INT IDENTITY(1,1) NOT NULL,
    UsuarioID INT NOT NULL,
    Especialidad VARCHAR(100) NOT NULL,
    DNI VARCHAR(15) NOT NULL,
    Telefono VARCHAR(20) NULL,
    CONSTRAINT PK_Docentes PRIMARY KEY (DocenteID),
    CONSTRAINT UQ_Docentes_UsuarioID UNIQUE (UsuarioID),
    CONSTRAINT UQ_Docentes_DNI UNIQUE (DNI),
    CONSTRAINT FK_Docentes_Usuarios FOREIGN KEY (UsuarioID)
        REFERENCES Usuarios(UsuarioID)
        ON DELETE CASCADE
);
GO

CREATE TABLE Alumnos (
    AlumnoID INT IDENTITY(1,1) NOT NULL,
    UsuarioID INT NOT NULL,
    GradoID INT NOT NULL,
    SeccionID INT NOT NULL,
    DNI VARCHAR(15) NOT NULL,
    FechaNacimiento DATE NULL,
    NombreApoderado VARCHAR(150) NULL,
    TelefonoApoderado VARCHAR(20) NULL,
    CONSTRAINT PK_Alumnos PRIMARY KEY (AlumnoID),
    CONSTRAINT UQ_Alumnos_UsuarioID UNIQUE (UsuarioID),
    CONSTRAINT UQ_Alumnos_DNI UNIQUE (DNI),
    CONSTRAINT FK_Alumnos_Usuarios FOREIGN KEY (UsuarioID)
        REFERENCES Usuarios(UsuarioID)
        ON DELETE CASCADE,
    CONSTRAINT FK_Alumnos_Grados FOREIGN KEY (GradoID)
        REFERENCES Grados(GradoID),
    CONSTRAINT FK_Alumnos_Secciones FOREIGN KEY (SeccionID)
        REFERENCES Secciones(SeccionID)
);
GO

CREATE TABLE AsignacionesDocente (
    AsignacionID INT IDENTITY(1,1) NOT NULL,
    DocenteID INT NOT NULL,
    CursoID INT NOT NULL,
    SeccionID INT NOT NULL,
    CONSTRAINT PK_AsignacionesDocente PRIMARY KEY (AsignacionID),
    CONSTRAINT UQ_AsignacionesDocente UNIQUE (DocenteID, CursoID, SeccionID),
    CONSTRAINT FK_AsignacionesDocente_Docentes FOREIGN KEY (DocenteID)
        REFERENCES Docentes(DocenteID),
    CONSTRAINT FK_AsignacionesDocente_Cursos FOREIGN KEY (CursoID)
        REFERENCES Cursos(CursoID),
    CONSTRAINT FK_AsignacionesDocente_Secciones FOREIGN KEY (SeccionID)
        REFERENCES Secciones(SeccionID)
);
GO

CREATE TABLE Evaluaciones (
    EvaluacionID INT IDENTITY(1,1) NOT NULL,
    AsignacionID INT NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Tipo VARCHAR(30) NOT NULL,
    Bimestre INT NOT NULL,
    Peso DECIMAL(5,2) NOT NULL,
    Fecha DATE NULL,
    CONSTRAINT PK_Evaluaciones PRIMARY KEY (EvaluacionID),
    CONSTRAINT FK_Evaluaciones_AsignacionesDocente FOREIGN KEY (AsignacionID)
        REFERENCES AsignacionesDocente(AsignacionID)
        ON DELETE CASCADE,
    CONSTRAINT CK_Evaluaciones_Bimestre CHECK (Bimestre BETWEEN 1 AND 4),
    CONSTRAINT CK_Evaluaciones_Peso CHECK (Peso > 0 AND Peso <= 100)
);
GO

CREATE TABLE Horarios (
    HorarioID INT IDENTITY(1,1) NOT NULL,
    AsignacionID INT NOT NULL,
    DiaSemana VARCHAR(20) NOT NULL,
    HoraInicio TIME NOT NULL,
    HoraFin TIME NOT NULL,
    AulaID INT NOT NULL,
    CONSTRAINT PK_Horarios PRIMARY KEY (HorarioID),
    CONSTRAINT FK_Horarios_AsignacionesDocente FOREIGN KEY (AsignacionID)
        REFERENCES AsignacionesDocente(AsignacionID)
        ON DELETE CASCADE,
    CONSTRAINT FK_Horarios_Aulas FOREIGN KEY (AulaID)
        REFERENCES Aulas(AulaID),
    CONSTRAINT CK_Horarios_DiaSemana CHECK (
        DiaSemana IN ('Lunes', 'Martes', 'Miercoles', 'Miércoles', 'Jueves', 'Viernes', 'Sabado', 'Sábado')
    ),
    CONSTRAINT CK_Horarios_Horas CHECK (HoraInicio < HoraFin)
);
GO

CREATE TABLE Notas (
    NotaID INT IDENTITY(1,1) NOT NULL,
    AlumnoID INT NOT NULL,
    EvaluacionID INT NOT NULL,
    NotaEvaluacion DECIMAL(4,2) NOT NULL,
    Observacion VARCHAR(255) NULL,
    FechaRegistro DATETIME2 NOT NULL CONSTRAINT DF_Notas_FechaRegistro DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Notas PRIMARY KEY (NotaID),
    CONSTRAINT FK_Notas_Alumnos FOREIGN KEY (AlumnoID)
        REFERENCES Alumnos(AlumnoID),
    CONSTRAINT FK_Notas_Evaluaciones FOREIGN KEY (EvaluacionID)
        REFERENCES Evaluaciones(EvaluacionID)
        ON DELETE CASCADE,
    CONSTRAINT CK_Notas_Rango CHECK (NotaEvaluacion BETWEEN 0 AND 20),
    CONSTRAINT UQ_Notas_Alumno_Evaluacion UNIQUE (AlumnoID, EvaluacionID)
);
GO

CREATE TABLE Asistencias (
    AsistenciaID INT IDENTITY(1,1) NOT NULL,
    AlumnoID INT NOT NULL,
    AsignacionID INT NOT NULL,
    Fecha DATE NOT NULL,
    Estado VARCHAR(20) NOT NULL,
    Observacion VARCHAR(255) NULL,
    FechaRegistro DATETIME2 NOT NULL CONSTRAINT DF_Asistencias_FechaRegistro DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Asistencias PRIMARY KEY (AsistenciaID),
    CONSTRAINT FK_Asistencias_Alumnos FOREIGN KEY (AlumnoID)
        REFERENCES Alumnos(AlumnoID),
    CONSTRAINT FK_Asistencias_AsignacionesDocente FOREIGN KEY (AsignacionID)
        REFERENCES AsignacionesDocente(AsignacionID)
        ON DELETE CASCADE,
    CONSTRAINT CK_Asistencias_Estado CHECK (
        Estado IN ('Presente', 'Ausente', 'Tardanza', 'Justificado')
    ),
    CONSTRAINT UQ_Asistencias_Alumno_Asignacion_Fecha
        UNIQUE (AlumnoID, AsignacionID, Fecha)
);
GO

CREATE TABLE AnotacionesConducta (
    AnotacionID INT IDENTITY(1,1) NOT NULL,
    AlumnoID INT NOT NULL,
    DocenteID INT NOT NULL,
    AsignacionID INT NULL,
    Fecha DATE NOT NULL CONSTRAINT DF_AnotacionesConducta_Fecha DEFAULT (CONVERT(DATE, GETDATE())),
    Tipo VARCHAR(20) NOT NULL CONSTRAINT DF_AnotacionesConducta_Tipo DEFAULT ('Negativa'),
    Gravedad VARCHAR(20) NOT NULL,
    Descripcion VARCHAR(500) NOT NULL,
    MedidaTomada VARCHAR(500) NULL,
    FechaRegistro DATETIME2 NOT NULL CONSTRAINT DF_AnotacionesConducta_FechaRegistro DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_AnotacionesConducta PRIMARY KEY (AnotacionID),
    CONSTRAINT FK_AnotacionesConducta_Alumnos FOREIGN KEY (AlumnoID)
        REFERENCES Alumnos(AlumnoID),
    CONSTRAINT FK_AnotacionesConducta_Docentes FOREIGN KEY (DocenteID)
        REFERENCES Docentes(DocenteID),
    CONSTRAINT FK_AnotacionesConducta_AsignacionesDocente FOREIGN KEY (AsignacionID)
        REFERENCES AsignacionesDocente(AsignacionID),
    CONSTRAINT CK_AnotacionesConducta_Tipo CHECK (Tipo IN ('Positiva', 'Negativa')),
    CONSTRAINT CK_AnotacionesConducta_Gravedad CHECK (
        Gravedad IN ('Leve', 'Moderada', 'Grave')
    )
);
GO

CREATE TABLE TurnosLimpieza (
    TurnoID INT IDENTITY(1,1) NOT NULL,
    SeccionID INT NOT NULL,
    Fecha DATE NOT NULL,
    Estado VARCHAR(20) NOT NULL CONSTRAINT DF_TurnosLimpieza_Estado DEFAULT ('Pendiente'),
    Observacion VARCHAR(255) NULL,
    FechaRegistro DATETIME2 NOT NULL CONSTRAINT DF_TurnosLimpieza_FechaRegistro DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_TurnosLimpieza PRIMARY KEY (TurnoID),
    CONSTRAINT FK_TurnosLimpieza_Secciones FOREIGN KEY (SeccionID)
        REFERENCES Secciones(SeccionID),
    CONSTRAINT UQ_TurnosLimpieza_Seccion_Fecha UNIQUE (SeccionID, Fecha),
    CONSTRAINT CK_TurnosLimpieza_Estado CHECK (
        Estado IN ('Pendiente', 'Cumplido', 'Incumplido', 'Justificado')
    )
);
GO

CREATE TABLE TurnosLimpiezaDetalle (
    TurnoDetalleID INT IDENTITY(1,1) NOT NULL,
    TurnoID INT NOT NULL,
    AlumnoID INT NOT NULL,
    CONSTRAINT PK_TurnosLimpiezaDetalle PRIMARY KEY (TurnoDetalleID),
    CONSTRAINT FK_TurnosLimpiezaDetalle_TurnosLimpieza FOREIGN KEY (TurnoID)
        REFERENCES TurnosLimpieza(TurnoID)
        ON DELETE CASCADE,
    CONSTRAINT FK_TurnosLimpiezaDetalle_Alumnos FOREIGN KEY (AlumnoID)
        REFERENCES Alumnos(AlumnoID),
    CONSTRAINT UQ_TurnosLimpiezaDetalle_Turno_Alumno UNIQUE (TurnoID, AlumnoID)
);
GO

CREATE TABLE Comunicados (
    ComunicadoID INT IDENTITY(1,1) NOT NULL,
    DocenteID INT NOT NULL,
    SeccionID INT NOT NULL,
    Titulo VARCHAR(150) NOT NULL,
    Contenido VARCHAR(MAX) NOT NULL,
    EsImportante BIT NOT NULL CONSTRAINT DF_Comunicados_EsImportante DEFAULT (0),
    FechaPublicacion DATETIME2 NOT NULL CONSTRAINT DF_Comunicados_FechaPublicacion DEFAULT (SYSDATETIME()),
    FechaExpiracion DATETIME2 NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Comunicados_Activo DEFAULT (1),
    CONSTRAINT PK_Comunicados PRIMARY KEY (ComunicadoID),
    CONSTRAINT FK_Comunicados_Docentes FOREIGN KEY (DocenteID)
        REFERENCES Docentes(DocenteID),
    CONSTRAINT FK_Comunicados_Secciones FOREIGN KEY (SeccionID)
        REFERENCES Secciones(SeccionID),
    CONSTRAINT CK_Comunicados_Fechas CHECK (
        FechaExpiracion IS NULL OR FechaExpiracion > FechaPublicacion
    )
);
GO


CREATE INDEX IX_Usuarios_RolID ON Usuarios(RolID);
CREATE INDEX IX_Secciones_GradoID ON Secciones(GradoID);
CREATE INDEX IX_Alumnos_SeccionID ON Alumnos(SeccionID);
CREATE INDEX IX_AsignacionesDocente_DocenteID ON AsignacionesDocente(DocenteID);
CREATE INDEX IX_AsignacionesDocente_SeccionID ON AsignacionesDocente(SeccionID);
CREATE INDEX IX_Evaluaciones_Asignacion_Bimestre ON Evaluaciones(AsignacionID, Bimestre);
CREATE INDEX IX_Asistencias_Asignacion_Fecha ON Asistencias(AsignacionID, Fecha);
CREATE INDEX IX_Notas_EvaluacionID ON Notas(EvaluacionID);
CREATE INDEX IX_Comunicados_SeccionID ON Comunicados(SeccionID);
GO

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
