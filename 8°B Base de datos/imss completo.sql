CREATE DATABASE  clinica_IMSS;
USE clinica_IMSS;

CREATE TABLE titulares (
    id_titular INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    direccion VARCHAR(100),
    telefono VARCHAR(15)
);

CREATE TABLE beneficiarios (
    id_beneficiario INT PRIMARY KEY AUTO_INCREMENT,
    id_titular INT,
    nombre VARCHAR(50) NOT NULL,
    fecha_nacimiento DATE,
    FOREIGN KEY (id_titular) REFERENCES titulares(id_titular)
);

CREATE TABLE historiales (
    id_historial INT PRIMARY KEY AUTO_INCREMENT,
    id_beneficiario INT,
    fecha_consulta DATE,
    diagnostico TEXT,
    FOREIGN KEY (id_beneficiario) REFERENCES beneficiarios(id_beneficiario)
);

CREATE TABLE medicamentos (
    id_medicamento INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    descripcion TEXT
);

CREATE TABLE clinicas (
    id_clinica INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    direccion VARCHAR(100),
    telefono VARCHAR(15)
);

CREATE TABLE medicos (
    id_medico INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    especialidad VARCHAR(50),
    id_clinica INT,
    FOREIGN KEY (id_clinica) REFERENCES clinicas(id_clinica)
);

CREATE TABLE responsables (
    id_responsable INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    id_clinica INT,
    FOREIGN KEY (id_clinica) REFERENCES clinicas(id_clinica)
);

CREATE TABLE areas (
    id_area INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL
);

CREATE TABLE pisos (
    id_piso INT PRIMARY KEY AUTO_INCREMENT,
    numero INT,
    id_area INT,
    FOREIGN KEY (id_area) REFERENCES areas(id_area)
);

CREATE TABLE citas (
    id_cita INT PRIMARY KEY AUTO_INCREMENT,
    id_medico INT,
    id_beneficiario INT,
    fecha_cita DATETIME,
    motivo TEXT,
    FOREIGN KEY (id_medico) REFERENCES medicos(id_medico),
    FOREIGN KEY (id_beneficiario) REFERENCES beneficiarios(id_beneficiario)
);

CREATE TABLE tratamientos (
    id_tratamiento INT PRIMARY KEY AUTO_INCREMENT,
    id_historial INT,
    id_medicamento INT,
    dosis VARCHAR(20),
    duracion INT,
    FOREIGN KEY (id_historial) REFERENCES historiales(id_historial),
    FOREIGN KEY (id_medicamento) REFERENCES medicamentos(id_medicamento)
);

CREATE TABLE facturas (
    id_factura INT PRIMARY KEY AUTO_INCREMENT,
    id_beneficiario INT,
    fecha_emision DATE,
    monto DECIMAL(10, 2),
    pagada BOOLEAN,
    FOREIGN KEY (id_beneficiario) REFERENCES beneficiarios(id_beneficiario)
);

CREATE TABLE usuarios (
    id_usuario INT PRIMARY KEY AUTO_INCREMENT,
    nombre_usuario VARCHAR(50) NOT NULL,
    contrasena VARCHAR(255) NOT NULL,
    id_medico INT,
    id_responsable INT,
    FOREIGN KEY (id_medico) REFERENCES medicos(id_medico),
    FOREIGN KEY (id_responsable) REFERENCES responsables(id_responsable)
);

CREATE TABLE documentos (
    id_documento INT PRIMARY KEY AUTO_INCREMENT,
    id_historial INT,
    tipo_documento VARCHAR(50),
    archivo BLOB,
    FOREIGN KEY (id_historial) REFERENCES historiales(id_historial)
);
