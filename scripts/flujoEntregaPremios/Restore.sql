--------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 13-ABRIL-2022
-- Descripcion: Reverso de la tabla COOPCREA.MNF_BANDEJA_PREMIOS
---------------------------------------

spool Restore.log

---Reverso tabla: mnf_bandeja_premios
DROP TABLE coopcrea.mnf_bandeja_premios;

CREATE TABLE coopcrea.mnf_bandeja_premios
    AS
        SELECT
            *
        FROM
            coopcrea.mnf_bandeja_premios_backup;

ALTER TABLE coopcrea.mnf_bandeja_premios ADD CONSTRAINT pk_numero_transa PRIMARY KEY ( codigo_movimiento );


---Reverso tabla: mnf_obsequios
DROP TABLE coopcrea.mnf_obsequios;

CREATE TABLE coopcrea.mnf_obsequios
    AS
        SELECT
            *
        FROM
            coopcrea.mnf_obsequios_backup;

ALTER TABLE coopcrea.mnf_obsequios ADD CONSTRAINT pk_mnf_obsequios PRIMARY KEY ( codigo_obsequio );

COMMIT;
prompt Done. 
spool off