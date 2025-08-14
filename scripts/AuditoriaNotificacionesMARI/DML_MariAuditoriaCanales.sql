--------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 27-MAYO-2022
-- Descripcion: Auditoria para notificaciones MARI
---------------------------------------

spool DML_MariAuditoriaCanales.log

/*--------------------------------------------------------------------------------------------------------------------------
                                           INSERT TABLA COOPCREA.CONF_CANAL
*--------------------------------------------------------------------------------------------------------------------------*/

INSERT INTO coopcrea.conf_canal (codigo_canal, siglas_canal, descripcion_canal) VALUES (1, 'MVL', 'MOVIL');
INSERT INTO coopcrea.conf_canal (codigo_canal, siglas_canal, descripcion_canal) VALUES (2, 'ATM', 'ATM');
INSERT INTO coopcrea.conf_canal (codigo_canal, siglas_canal, descripcion_canal) VALUES (3, 'WEB', 'WEB');
INSERT INTO coopcrea.conf_canal (codigo_canal, siglas_canal, descripcion_canal) VALUES (4, 'VNT', 'VENTANILLA');


COMMIT;
prompt Done. 
spool off