CREATE DATABASE ADT
GO
USE ADT
GO

--Tabla Incidencias
CREATE TABLE Incidencias (
  Id INTEGER identity (1,1) primary key not null,
  Titulo nvarchar(40) NOT NULL,
  Descripcion nvarchar(300),
  Categoria nvarchar(25),
  Estado nvarchar(10) DEFAULT 'Abierta',
  Urgencia nvarchar(10),
  Fecha DATETIME,
  Ubicacion nvarchar(50)
);

--Insertamos las Incidencias
INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Luz averiada', 'Fallo en el alumbrado del pasillo B', 'Instalaciones', 'Abierta', 'Alta', '2025-10-01 09:30', 'B104');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Ordenador no enciende', 'El PC del aula 12 no arranca', 'Hardware', 'Abierta', 'Alta', '2025-10-02 08:15', 'B105');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Impresora atascada', 'Papel atascado en impresora principal', 'Perifericos', 'Abierta', 'Media', '2025-10-02 10:40', 'A303');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Puerta bloqueada', 'La puerta 3 no abre desde dentro', 'Instalaciones', 'Abierta', 'Alta', '2025-10-03 11:00', 'B205');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Aplicación falla', 'Error al guardar en la app interna', 'Software', 'Abierta', 'Alta', '2025-10-04 14:20', 'B104');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Red inestable', 'Cortes intermitentes de red wifi', 'Red', 'Abierta', 'Alta', '2025-10-05 09:45', 'B105');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Proyector apagado', 'Proyector clase 5 no enciende', 'Hardware', 'Abierta', 'Baja', '2025-10-05 13:00', 'A303');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Aire acondicionado', 'Temperatura excesiva en sala 2', 'Instalaciones', 'Abierta', 'Media', '2025-10-06 12:00', 'B205');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Fugas agua', 'Goteo en techo pasillo principal', 'Instalaciones', 'Abierta', 'Alta', '2025-10-07 07:30', 'B104');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Usuario bloqueado', 'No puede acceder a correo', 'Software', 'Abierta', 'Media', '2025-10-07 09:00', 'B105');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Teclado roto', 'Teclado con teclas sueltas', 'Hardware', 'Abierta', 'Baja', '2025-10-08 10:10', 'A303');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Backup fallido', 'No se realizó copia de seguridad programada', 'Software', 'Abierta', 'Alta', '2025-10-08 23:50', 'B205');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Sensores fuego', 'Falso positivo alarma en planta baja', 'Seguridad', 'Abierta', 'Media', '2025-10-09 02:20', 'B104');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Pantalla rota', 'Rotura de cristal pantalla de monitor', 'Hardware', 'Abierta', 'Media', '2025-10-09 15:45', 'B105');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Cámara caída', 'Cámara de seguridad caída', 'Seguridad', 'Abierta', 'Alta', '2025-10-10 06:30', 'A303');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Actualización pendiente', 'Equipo necesita actualizaciones críticas', 'Software', 'Abierta', 'Media', '2025-10-11 08:00', 'B205');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Correo SPAM', 'Inundación de emails SPAM en buzón colectivo', 'Red', 'Abierta', 'Baja', '2025-10-12 11:11', 'B104');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Luz averiada', 'Fallo en el alumbrado del pasillo B', 'Instalaciones', 'Abierta', 'Alta', '2025-10-01 09:30:00', 'B105');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Ordenador no enciende', 'El PC del aula 12 no arranca', 'Hardware', 'Abierta', 'Alta', '2025-10-02 08:15:00', 'A303');

INSERT INTO Incidencias (Titulo, Descripcion, Categoria, Estado, Urgencia, Fecha, Ubicacion) VALUES
('Impresora atascada', 'Papel atascado en impresora principal', 'Perifericos', 'Abierta', 'Media', '2025-10-02 10:40:00', 'B205');
