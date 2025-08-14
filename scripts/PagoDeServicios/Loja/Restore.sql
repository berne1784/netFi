--------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 26-MAYO-2022
-- Descripcion: Reverso de la tablas tablas
---------------------------------------

spool Restore.log

---Reverso tabla: MDT_CODIGOS_MEDIATOR
DROP TABLE MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR;

CREATE TABLE  MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR_backup;
			
			
DROP TABLE MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD;

CREATE TABLE  MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD_backup;

DROP TABLE MDT_PAGOSERVICIOS.MDT_SRP_RUBROS;

CREATE TABLE  MDT_PAGOSERVICIOS.MDT_SRP_RUBROS
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.MDT_SRP_RUBROS_backup;			


COMMIT;
prompt Done. 
spool off