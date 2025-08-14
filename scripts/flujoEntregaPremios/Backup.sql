--------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 13-ABRIL-2022
-- Descripcion: Respaldo de la tabla COOPCREA.MNF_BANDEJA_PREMIOS
---------------------------------------

spool Backup.log

---Respaldo tabla: mnf_bandeja_premios_backup
CREATE TABLE coopcrea.mnf_bandeja_premios_backup
    AS
        SELECT
            *
        FROM
            coopcrea.mnf_bandeja_premios;

---Respaldo tabla: mnf_obsequios_backup
CREATE TABLE coopcrea.mnf_obsequios_backup
    AS
        SELECT
            *
        FROM
            coopcrea.mnf_obsequios;


COMMIT;
prompt Done. 
spool off