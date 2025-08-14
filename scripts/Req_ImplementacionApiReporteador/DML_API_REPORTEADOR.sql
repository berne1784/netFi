/**
 * Parametrizacion url API REPORTEADOR
 * Fecha: 07-03-2025
 * /
/*------------------------------------------------------------------------------------------------------------------------
                                     PARAMETRIZACION URLS API REPORTEADOR
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.clasificacion_productos (
    id_producto,
    descripcion,
    fecha_creacion,
    estado
) VALUES (
    12,
    'API REPORTEADOR',
    sysdate,
    'A'
);

-------------------------API REPORTEADOR-------------------------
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
    27,
    'API REPORTEADOR DESARROLLO',
    'http://10.1.198.43:8000/objects/reportsCore',
    '.',
    '.',
    0,
    12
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
    28,
    'API REPORTEADOR PRODUCCION',
    'https://cloudcrea-srv-bd-etl.coopcrea.fin.ec:1443/objects/reportsCore',
    '.',
    '.',
    1,
    12
);