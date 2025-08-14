--------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 11-JUNIO-2022
-- Descripcion: Mejoras - Flujo entrega de Premios
---------------------------------------

spool DML_MejorasFlujoEntregaPremios.log

/*--------------------------------------------------------------------------------------------------------------------------
                         SE PARAMETRIZA OPCIONES DE MENU (INCENTIVOS) PARA SUPERVISORES DE VENTANILLA
*--------------------------------------------------------------------------------------------------------------------------*/

-- Se agrega menu incentivos para el Supervisor de Ventanilla
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('SUP_VENT', 'I', 'S', 1);

--Se agrega submenu de Bandeja Premios para Supervidor de Ventanilla 
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('SUP_VENT', 'BANDEJA_ENTREGA_PREMIOS', 'S', 1);

COMMIT;
prompt Done. 
spool off