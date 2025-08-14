--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 09-MAYO-2023
-- Descripcion: Script para registrar parametros de nuevos WS 
--------------------------------------------------------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
                                DML: SE INGRESA REGISTRO PARA LA URL DE SENTINEL
*--------------------------------------------------------------------------------------------------------------------------*/

INSERT INTO COOPCREA.CLASIFICACION_PRODUCTOS
(ID_PRODUCTO, DESCRIPCION, FECHA_CREACION, ESTADO)
VALUES(1, 'SENTINEL', sysdate, 'A');	

INSERT INTO COOPCREA.PRODUCTOS_CREDENCIALES
(ID_CREDENCIALES, DESCRIPCION, URL, USUARIO, CONTRASENA, ID_PRODUCTO, AMBIENTE)
VALUES('Consulta Sentinel', 'http://10.1.208.21:8091/online-evaluator/evaluate', NULL, NULL, 1, 0);

INSERT INTO COOPCREA.PRODUCTOS_CREDENCIALES
(DESCRIPCION, URL, USUARIO, CONTRASENA, ID_PRODUCTO, AMBIENTE)
VALUES('Consulta Sentinel', 'http://10.0.226.21:8091/online-evaluator/evaluate', NULL, NULL, 1, 1);



