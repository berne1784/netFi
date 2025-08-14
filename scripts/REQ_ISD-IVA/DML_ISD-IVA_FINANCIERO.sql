/*------------------------------------------------------------------------------------------------------------------------
                                     PARAMETRIZACION REPORTE ESTRUCTURAS
*------------------------------------------------------------------------------------------------------------------------*/
--Insert nuevo reporte
insert into coopcrea.SIFV_OPCIONES_GENERADOR (codigo_opcion, descripcion, ruta) values (28, 'REPORTE ISD', 'ReporteISD.aspx');


/*------------------------------------------------------------------------------------------------------------------------
                                     PARAMETRIZACION URLS API REPORTE ESTRUCTURAS
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.clasificacion_productos (
    id_producto,
    descripcion,
    fecha_creacion,
    estado
) VALUES (
    11,
    'ISD-IVA',
    sysdate,
    'A'
);

-------------------------API ESTRUCTURAS ISD-------------------------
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
    'ESTRUCTURAS ISD',
    'http://10.1.198.81:2013/anexo/process',
    '.',
    '.',
    0,
    11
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
    'ESTRUCTURAS ISD',
    'http://172.18.1.82:2013/anexo/process',
    '.',
    '.',
    1,
    11
);