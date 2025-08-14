--------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 26-MAYO-2022
-- Descripcion: Reverso de la tabla MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION
---------------------------------------

spool Restore.log

---Reverso tabla: MDT_TRANSA_RECAUDACION
DROP TABLE MDT_PAGOSERVICIOS.mdt_transa_recaudacion;

CREATE TABLE  MDT_PAGOSERVICIOS.mdt_transa_recaudacion
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.mdt_transa_recaudacion_backup;

ALTER TABLE MDT_PAGOSERVICIOS.mdt_transa_recaudacion ADD CONSTRAINT PK_TRANSA_RECAUDACN PRIMARY KEY ( SECUENCIA_PAGO );

COMMIT;
prompt Done. 
spool off