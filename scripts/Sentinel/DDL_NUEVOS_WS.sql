--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 09-MAYO-2023
-- Descripcion: Tablas para registrar parametros de nuevos WS 
--------------------------------------------------------------------------------------


COMMENT ON TABLE COOPCREA.PRODUCTOS_CREDENCIALES IS 'Tabla para almacenar urls de los servicios a consumir';
COMMENT ON COLUMN COOPCREA.PRODUCTOS_CREDENCIALES.DESCRIPCION IS 'Descripcion del servicio';
COMMENT ON COLUMN COOPCREA.PRODUCTOS_CREDENCIALES.URL IS 'Url para consumir WS';
COMMENT ON COLUMN COOPCREA.PRODUCTOS_CREDENCIALES.USUARIO IS 'Usuario para consumir';
COMMENT ON COLUMN COOPCREA.PRODUCTOS_CREDENCIALES.CONTRASENA IS 'Contraseña para consumir';
COMMENT ON COLUMN COOPCREA.PRODUCTOS_CREDENCIALES.ID_PRODUCTO IS 'Id de producto para consultar';
COMMENT ON COLUMN COOPCREA.PRODUCTOS_CREDENCIALES.AMBIENTE IS 'Ambiente Desarrollo(0) Produccion(1)';






