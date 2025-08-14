--------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 25-junio-2022
-- Descripcion: Respaldo de tablas que se van a modificar
-----------------------------------------------------------

--*******************************************************
--RESPALDO DE LAS TABLAS
--******************************************************


spool Backup.log

---Respaldo tabla: MDT_SRP_CANAL_backup
CREATE TABLE MDT_PAGOSERVICIOS.MDT_SRP_CANAL_backup
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.MDT_SRP_CANAL;

---Respaldo tabla: MDT_SRP_ENTIDAD_backup
CREATE TABLE MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD_backup
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD;


---Respaldo tabla: CAPTA_CUENTAS_TRANSF_WEB_EXT_backup
CREATE TABLE COOPCREA.CAPTA_CUENTAS_TRANSF_WEB_EXT_backup
    AS
        SELECT
            *
        FROM
            COOPCREA.CAPTA_CUENTAS_TRANSF_WEB_EXT;

---Respaldo tabla: AUDI_CAPTA_CUEN_TRANS_WEB_EXT_backup
CREATE TABLE COOPCREA.AUDI_CAPTA_CUEN_TRANS_WEB_EXT_backup
    AS
        SELECT
            *
        FROM
            COOPCREA.AUDI_CAPTA_CUEN_TRANS_WEB_EXT;

