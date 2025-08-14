-----------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 12-AGOSTO-2022
-- Descripcion: Respaldo de la tablas para el pago de Cisnergia
------------------------------------------------------------------------------

spool Backup.log

---Respaldo tabla: MDT_CODIGOS_MEDIATOR
CREATE TABLE MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR_backup
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR;
			
			
---Respaldo tabla: MDT_SRP_ENTIDAD
CREATE TABLE MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD_backup
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD;	

---Respaldo tabla: MDT_SRP_RUBROS
CREATE TABLE MDT_PAGOSERVICIOS.MDT_SRP_RUBROS_backup
    AS
        SELECT
            *
        FROM
            MDT_PAGOSERVICIOS.MDT_SRP_RUBROS;				

COMMIT;
prompt Done. 
spool off