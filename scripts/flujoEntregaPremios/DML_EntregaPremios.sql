--------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 12-ABRIL-2022
-- Descripcion: Flujo entrega de Premios
---------------------------------------

spool DML_EntregaPremios.log

/*--------------------------------------------------------------------------------------------------------------------------
                                SE PARAMETRIZA OPCIONES DE MENU PARA MARKETING Y JEFE DE AGENCIA
*--------------------------------------------------------------------------------------------------------------------------*/

--Se agrega submenu de Bandeja Premios para Marketing 
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('ASIS_COM', 'BANDEJA_ENTREGA_PREMIOS', 'S', 1);

-- Se agrega menu incentivos para el Jefe de Agencia
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('JEF_AGEN', 'I', 'S', 1);

--Se agrega submenu de Bandeja Premios para Jefe de Agencia 
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('JEF_AGEN', 'BANDEJA_ENTREGA_PREMIOS', 'S', 1);


/*--------------------------------------------------------------------------------------------------------------------------
                                SE INSERTA LOS PARAMETROS DE CALIFICACIÓN
*--------------------------------------------------------------------------------------------------------------------------*/
/*INSERT PRODUCTO ENTREGA_PREMIOS PARA RELACIONAR CON CONF_CALIFICACIONES*/
INSERT INTO COOPCREA.CONF_PRODUCTOS(CODIGO_PRODUCTO, DESCRIPCION, CODIGO_ACT_FINANCIERA, CODIGO_GRUPO, CODIGO_MONEDA, CODIGO_EMPRESA, ESTADO, CODIGO_EQUIFAX, COLOR) VALUES(100, 'ENTREGA DE PREMIOS', 1, 5, 1, 1, 'A', NULL, '#bf2b2b');

/*INSERT CONF_CALIFICACIONES*/
INSERT INTO COOPCREA.CONF_CALIFICACIONES (CODIGO_CALIFICACION, PESO, DESCRIPCION, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) VALUES (1, 1, 'Regular', 100, 1, 1, 1);
INSERT INTO COOPCREA.CONF_CALIFICACIONES (CODIGO_CALIFICACION, PESO, DESCRIPCION, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) VALUES (2, 2, 'Bien', 100, 1, 1, 1);
INSERT INTO COOPCREA.CONF_CALIFICACIONES (CODIGO_CALIFICACION, PESO, DESCRIPCION, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) VALUES (3, 3, 'Muy bien', 100, 1, 1, 1);
INSERT INTO COOPCREA.CONF_CALIFICACIONES (CODIGO_CALIFICACION, PESO, DESCRIPCION, CODIGO_PRODUCTO, CODIGO_EMPRESA, CODIGO_MONEDA, CODIGO_ACT_FINANCIERA) VALUES (4, 4, 'Excelente', 100, 1, 1, 1);


/*--------------------------------------------------------------------------------------------------------------------------
                            SE PARAMETRIZA EL REPORTE DE PREMIOS SOLICITADOS Y ENTREGADOS AL SOCIO
*--------------------------------------------------------------------------------------------------------------------------*/
/* SE PARAMETRIZA EL REPORTE DE ENTREGA DE PREMIOS */
INSERT INTO COOPCREA.CONF_CONSULTAS_REPORTEADOR (NOMBRE_REPORTE, CONSULTA_SQL, TITULO_REPORTE, CODIGO_GRUPO, ORDEN)
VALUES('REPORTE DE PREMIOS SOLICITADOS Y ENTREGADOS AL SOCIO', 
'SELECT
    a.codigo_movimiento   AS "CÓDIGO MOVIMIENTO",
    a.socio,
    a.estado,
    a.puntaje_premio      AS "PUNTAJE DEL PREMIO",
    a.cantidad            AS "CANTIDAD DE PREMIOS",
    a.total_transaccion   AS "TOTAL CANJE PREMIO",
    a.premio,
    a.agencia_retira      AS "AGENCIA RETIRA PREMIO",
    a.observaciones_socio AS "OBSERVACIONES SOCIO",
    a.calificacion        AS "CALIFICACIÓN",
    a.precio
FROM
    (
        SELECT
            bp.codigo_movimiento,
            f_nombre_socio(bp.codigo_socio) socio,
            CASE
                WHEN bp.estado = ''P'' THEN
                    ''SOLICITADO''
                WHEN bp.estado = ''G'' THEN
                    ''GESTIÓN AL PROVEEDOR''
                WHEN bp.estado = ''E'' THEN
                    ''ENVIADO AL JEFE DE AGENCIA''
                WHEN bp.estado = ''R'' THEN
                    ''RECIBIDO POR EL JEFE DE AGENCIA''
                WHEN bp.estado = ''D'' THEN
                    ''ENTREGADO''
            END                             estado,
            bp.codigo_obsequio,
            bp.prod_codigo,
            (
                SELECT
                    mo.valor_equivalencia
                FROM
                    mnf_obsequios mo
                WHERE
                    mo.codigo_obsequio = bp.codigo_obsequio
            )                               puntaje_premio,
            (
                SELECT
                    mo.descripcion
                FROM
                    mnf_obsequios mo
                WHERE
                    mo.codigo_obsequio = bp.codigo_obsequio
            )                               premio,
            ag.descripcion                  agencia_retira,
            bp.cantidad,
            bp.total_transaccion,
            bp.observaciones_socio,
            cc.descripcion                  AS calificacion,
            0                               AS precio,
            bp.fecha_transa
        FROM
            mnf_bandeja_premios bp
            LEFT OUTER JOIN conf_calificaciones cc ON cc.codigo_calificacion = bp.codigo_calificacion
                                                      AND cc.codigo_producto = 100
            LEFT OUTER JOIN sifv_agencias       ag ON ag.codigo_sucursal = bp.codigo_suc_retira
        WHERE
                bp.fhasta = TO_DATE(''31-12-2999'', ''dd-mm-yyyy'')
            AND bp.cantidad > 0
            AND trunc(bp.fecha_transa) >=  &fecha_ini&
            AND trunc(bp.fecha_transa) <=  &fecha_fin&
    ) a
ORDER BY
    a.socio'
, 'REPORTE DE PREMIOS SOLICITADOS Y ENTREGADOS AL SOCIO','200', 216);

---Se actualiza los premios solicitados a fhasta=to_date('31-12-2999','dd-mm-yyyy')
UPDATE COOPCREA.MNF_BANDEJA_PREMIOS SET fhasta=to_date('31-12-2999','dd-mm-yyyy') WHERE ESTADO = 'P';

/*--------------------------------------------------------------------------------------------------------------------------
                                     SE ACTUALIZA LOS REGISTRO DE LOS PREMIOS MNF_OBSEQUIOS
*--------------------------------------------------------------------------------------------------------------------------*/
/*SE ACTUALIZA LOS CODIGOS DE LOS PRODUCTOS PARA LOS PREMIOS EXISTENTES*/
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB001' WHERE CODIGO_OBSEQUIO = 1;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB002' WHERE CODIGO_OBSEQUIO = 2;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB003' WHERE CODIGO_OBSEQUIO = 3;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB004' WHERE CODIGO_OBSEQUIO = 4;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB005' WHERE CODIGO_OBSEQUIO = 5;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB006' WHERE CODIGO_OBSEQUIO = 6;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB007' WHERE CODIGO_OBSEQUIO = 7;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB008' WHERE CODIGO_OBSEQUIO = 8;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB009' WHERE CODIGO_OBSEQUIO = 9;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB010' WHERE CODIGO_OBSEQUIO = 10;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB011' WHERE CODIGO_OBSEQUIO = 11;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB012' WHERE CODIGO_OBSEQUIO = 12;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB013' WHERE CODIGO_OBSEQUIO = 13;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB014' WHERE CODIGO_OBSEQUIO = 14;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB015' WHERE CODIGO_OBSEQUIO = 15;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB016' WHERE CODIGO_OBSEQUIO = 16;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB017' WHERE CODIGO_OBSEQUIO = 17;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB018' WHERE CODIGO_OBSEQUIO = 18;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB019' WHERE CODIGO_OBSEQUIO = 19;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB020' WHERE CODIGO_OBSEQUIO = 20;
UPDATE coopcrea.MNF_OBSEQUIOS SET PROD_CODIGO = 'PRODOB021' WHERE CODIGO_OBSEQUIO = 21;


/*SE ACTUALIZA EL CODIGO DE PRODUCTO EN MNF_BANDEJA_PREMIOS - PREMIOS SOLICITADOS*/
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB001' WHERE CODIGO_OBSEQUIO = 1;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB002' WHERE CODIGO_OBSEQUIO = 2;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB003' WHERE CODIGO_OBSEQUIO = 3;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB004' WHERE CODIGO_OBSEQUIO = 4;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB005' WHERE CODIGO_OBSEQUIO = 5;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB006' WHERE CODIGO_OBSEQUIO = 6;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB007' WHERE CODIGO_OBSEQUIO = 7;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB008' WHERE CODIGO_OBSEQUIO = 8;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB009' WHERE CODIGO_OBSEQUIO = 9;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB010' WHERE CODIGO_OBSEQUIO = 10;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB011' WHERE CODIGO_OBSEQUIO = 11;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB012' WHERE CODIGO_OBSEQUIO = 12;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB013' WHERE CODIGO_OBSEQUIO = 13;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB014' WHERE CODIGO_OBSEQUIO = 14;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB015' WHERE CODIGO_OBSEQUIO = 15;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB016' WHERE CODIGO_OBSEQUIO = 16;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB017' WHERE CODIGO_OBSEQUIO = 17;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB018' WHERE CODIGO_OBSEQUIO = 18;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB019' WHERE CODIGO_OBSEQUIO = 19;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB020' WHERE CODIGO_OBSEQUIO = 20;
UPDATE coopcrea.MNF_BANDEJA_PREMIOS SET PROD_CODIGO = 'PRODOB021' WHERE CODIGO_OBSEQUIO = 21;

COMMIT;
prompt Done. 
spool off