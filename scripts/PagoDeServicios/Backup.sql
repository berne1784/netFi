--------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 13-ABRIL-2022
-- Descripcion: Respaldo de la tabla MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION
---------------------------------------

spool Backup.log

---Respaldo tabla: MDT_TRANSA_RECAUDACION
CREATE TABLE MDT_PAGOSERVICIOS.mdt_transa_recaudacion_backup
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION;

COMMIT;
prompt Done. 
spool off