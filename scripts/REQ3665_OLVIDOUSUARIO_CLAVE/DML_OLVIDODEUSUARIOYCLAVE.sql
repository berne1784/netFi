------------------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 05/08/2024
-- Descripcion: Parametrizacion de URL para consumir el API Send Mail
------------------------------------------------------------------------------------------
/*------------------------------------------------------------------------------------------------------------------------
                            PARAMETRIZACION DE URLS API REST SEND MAIL
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.clasificacion_productos (
    id_producto,
    descripcion,
    fecha_creacion,
    estado
) VALUES (
    7,
    'NUEVO SEND MAIL CREA',
    sysdate,
    'A'
);

-------------------------SCORE-------------------------
---Ambiente Desarrollo
INSERT INTO coopcrea.productos_credenciales (
    id_credenciales,
    descripcion,
    url,
    usuario,
    contrasena,
    ambiente,
    id_producto
) VALUES (
    (
        SELECT
            nvl(MAX(id_credenciales), 0) + 1
        FROM
            coopcrea.productos_credenciales
    ),
    'URL API REST NOTIFICACIONES CREA',
    'http://localhost:9090/api/send',
    '.',
    '.',
    0,
    7
);
---Ambiente Productivo
INSERT INTO coopcrea.productos_credenciales (
    id_credenciales,
    descripcion,
    url,
    usuario,
    contrasena,
    ambiente,
    id_producto
) VALUES (
    (
        SELECT
            nvl(MAX(id_credenciales), 0) + 1
        FROM
            coopcrea.productos_credenciales
    ),
    'URL API REST NOTIFICACIONES CREA',
    'https://ws.crea.fin.ec/creaServices/notificacion/api/send',
    '.',
    '.',
    1,
    7
);
