--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 08-febrero-2023
-- Descripcion: Se agrega una nueva ventana dentro del Financiero
--------------------------------------------------------------------------------

insert into COOPCREA.SIFV_OPCIONES_DEL_SISTEMA(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, NIVEL)  values ('PAW','Parametrización APP/WEB',null,900,'N1');


INSERT INTO COOPCREA.SIFV_OPCIONES_DEL_SISTEMA
(CODIGO_OPCION, DESCRIPCION, PERTENECE_A, ORDEN, OPCION_NET, OPCION_JAVA, OPCION_ESCRITORIO, NIVEL)
VALUES('PAW_RT', 'Registro TOKEN', 'PAW', '1', 'ParametrizacionAPPWEB/RegistroEnvioToken.aspx', NULL, NULL, NULL);

--Se da permiso unicamente a Coordinador de Servicios
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('COOR_SE', 'PAW', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('COOR_SE', 'PAW_RT', 'S', 1);