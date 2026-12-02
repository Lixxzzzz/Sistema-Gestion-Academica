-- Ejecutar conectado a la base "postgres" (por ejemplo desde pgAdmin o psql).
-- Después, conectarse a la nueva base y ejecutar 02_esquema_y_datos.sql

CREATE DATABASE gestion_academica
    WITH ENCODING = 'UTF8'
         TEMPLATE = template0;
