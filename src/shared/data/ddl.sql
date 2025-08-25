/* Aqui iran las instrucciones DDL para crear las tablas necesarias */
-- Ejemplo:
DROP DATABASE IF EXISTS examen_cs;
CREATE DATABASE examen_cs;
USE examen_cs;

CREATE TABLE IF NOT EXISTS ejemplo_carpeta1 (
id INT AUTO_INCREMENT PRIMARY KEY,
data VARCHAR(255) NOT NULL,
created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);