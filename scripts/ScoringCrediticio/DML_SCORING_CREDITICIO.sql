------------------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 16/08/2024
-- Descripcion: Parametrizacion de URL para consumir el API Scoring Crediticio
------------------------------------------------------------------------------------------
/*------------------------------------------------------------------------------------------------------------------------
                            PARAMETRIZACION DE URLS SCORING CREDITICIO
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.clasificacion_productos (
    id_producto,
    descripcion,
    fecha_creacion,
    estado
) VALUES (
    5,
    'SCORING CREDITICIO',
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
    'SCORING CREDITICIO',
    'http://10.1.198.81:8003/api/predict',
    '.',
    '.',
    0,
    5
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
    'SCORING CREDITICIO',
    'https://oci-srv-ml.cloudcrea.ec:10005/scoring_crediticio/api/predict',
    '.',
    '.',
    1,
    5
);

/*------------------------------------------------------------------------------------------------------------------------
                            PARAMETRIZACION DE URLS GENERACION DE DOCUMENTOS
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.clasificacion_productos (
    id_producto,
    descripcion,
    fecha_creacion,
    estado
) VALUES (
    6,
    'DOCUMENTOS PERSONALES',
    sysdate,
    'A'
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
    'DOCUMENTOS EQUIFAX 360 Y SCORING INTERNO',
    'https://ws.crea.fin.ec/creaServices/generadorPdf/',
    '.',
    '.',
    1,
    6
);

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
    'DOCUMENTOS EQUIFAX 360 Y SCORING INTERNO',
    'http://10.1.198.81:6060/',
    '.',
    '.',
    0,
    6
);
