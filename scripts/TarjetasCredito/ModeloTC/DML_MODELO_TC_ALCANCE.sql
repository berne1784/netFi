--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 01-DICIEMBRE-2023
-- Descripcion: Insert para el proceso de solicitud de TC por MODELO ALCANCE
--------------------------------------------------------------------------------------
 
 
INSERT INTO COOPCREA.TC_DOCUMENTOS
(TCDO_DOCUMENTO_ID, TCDO_DESCRIPCION, TCDO_FECHACREACION, TCDO_ACTIVO)
VALUES('1', 'Solicitud', sysdate, 1);

INSERT INTO COOPCREA.TC_DOCUMENTOS
(TCDO_DOCUMENTO_ID, TCDO_DESCRIPCION, TCDO_FECHACREACION, TCDO_ACTIVO)
VALUES('2', 'Contrato', sysdate, 1);

INSERT INTO COOPCREA.TC_DOCUMENTOS
(TCDO_DOCUMENTO_ID, TCDO_DESCRIPCION, TCDO_FECHACREACION, TCDO_ACTIVO)
VALUES('3', 'Tarifario', sysdate, 1);

INSERT INTO COOPCREA.TC_DOCUMENTOS
(TCDO_DOCUMENTO_ID, TCDO_DESCRIPCION, TCDO_FECHACREACION, TCDO_ACTIVO)
VALUES('4', 'Entrega', sysdate, 1);

INSERT INTO COOPCREA.TC_DOCUMENTOS
(TCDO_DOCUMENTO_ID, TCDO_DESCRIPCION, TCDO_FECHACREACION, TCDO_ACTIVO)
VALUES('5', 'Seg. Desgravamen', sysdate, 1);


UPDATE COOPCREA.CONF_CONSULTAS_REPORTEADOR
SET CONSULTA_SQL='SELECT
    *
FROM
    (
        SELECT
            am.tprem_fecha_modelo                         fecha_carga_modelo,
            am.tprem_fecha_estado                         fecha_gestion,
            --decode(am.tprem_estado_solicitud, ''N'', ''SOCIO NO ACEPTA'')                   estado,
            (
                SELECT TCES_DESCRIPCION
                FROM
                    coopcrea.tc_solicitud_modelo tc
                    INNER JOIN coopcrea.TC_ESTADO te ON tc.TSOLM_ESTADO = te.TCES_ESTADO
                WHERE
                        tc.tsolm_codigo_socio = s.codigo_socio
            )                                             estado,
            s.mcli_numero_id                              identificacion,
            s.codigo_socio,
            coopcrea.f_nombre_socio(s.codigo_socio)       nombres,
            coopcrea.f_nombre_sucursal(s.codigo_sucursal) agencia,
            rm.cupo_asignado                              monto_preaprobado,
            (
                SELECT
                    tsolm_observacion
                FROM
                    coopcrea.tc_solicitud_modelo
                WHERE
                        tsolm_codigo_socio = s.codigo_socio
            )                                             observacion,
            s.email                                       correo_electronico,
            am.tprem_celular_socio                        celular,
            decode(rm.rating_code, 2, ''A'', 3, ''AA'',
                   4, ''AAA'')                              segmentacion_modelo,
            --rm.score                                      score_modelo,
            c.descripcion_canal                           canal
        FROM
                 coopcrea.socios s
            INNER JOIN coopcrea.tc_resultado_modelo    rm ON rm.codigo_socio = s.codigo_socio
                                                          AND rm.codigo_empresa = s.codigo_empresa
            INNER JOIN coopcrea.tc_preaprobadas_modelo am ON am.tprem_codigo_socio = s.codigo_socio
                                                             AND am.tprem_codigo_empresa = s.codigo_empresa
            INNER JOIN coopcrea.conf_canal             c ON c.codigo_canal = rm.codigo_canal
        WHERE
            rm.rating_code IN ( 0, 1, 2, 3, 4 )
            AND am.tprem_estado_solicitud = ''N''
    ) a
WHERE
    trunc(a.fecha_gestion) BETWEEN &fecha_ini&  AND &fecha_fin&
ORDER BY
    a.nombres'
WHERE CODIGO_GRUPO='972' AND ORDEN=13;




INSERT INTO COOPCREA.CONF_CONSULTAS_REPORTEADOR
(NOMBRE_REPORTE, CONSULTA_SQL, TITULO_REPORTE, CODIGO_GRUPO, ORDEN)
VALUES('REPORTE REFERIDOS POR TARJETAS DE CREDITO', 'select 	aas.FECHA_HORA, 
		s.MCLI_NUMERO_ID, 
		s.mcli_apellido_pat ||'' ''|| s.mcli_apellido_mat ||'' ''|| s.mcli_nombres as nombres,
		tst.CUPO_SOLICITADO,  
		sus.USU_NOMBRES  ||'' ''|| sus.USU_APELLIDOS as ASESOR, 
		tst.LUGAR_DIRECCION  ||'' / ''|| tst.DIRECCION  as LUGAR_ENTREGA, 
		sus.USU_CARGO 
from COOPCREA.APP_ASESOR_SMART aas 
	INNER JOIN COOPCREA.SIFV_USUARIOS_SISTEMA sus on aas.CODIGO_USUARIO = sus.CODIGO_USUARIO
	INNER JOIN COOPCREA.SOCIOS s ON aas.CODIGO_SOCIO = s.CODIGO_SOCIO 
	INNER JOIN COOPCREA.TC_SOLICITUD_TC tst ON aas.CODIGO_SOCIO = tst.CODIGO_SOCIO 
WHERE tst.TIPO_SOLICITUD = ''M''
	AND aas.PRODUCTO_COLOCADO = ''TCS_APP''
	AND trunc(tst.FECHA_SOLICITUD) BETWEEN &fecha_ini& AND &fecha_fin&', 'REPORTE REFERIDOS POR TARJETAS DE CREDITO', '972', 15);
	
INSERT INTO COOPCREA.CONF_PERMISOS_REPORTES
(CODIGO_GRUPO, ORDEN, CODIGO_USUARIO)
VALUES('972', 15, 737);
INSERT INTO COOPCREA.CONF_PERMISOS_REPORTES
(CODIGO_GRUPO, ORDEN, CODIGO_USUARIO)
VALUES('972', 15, 778);
INSERT INTO COOPCREA.CONF_PERMISOS_REPORTES
(CODIGO_GRUPO, ORDEN, CODIGO_USUARIO)
VALUES('972', 15, 979);
INSERT INTO COOPCREA.CONF_PERMISOS_REPORTES
(CODIGO_GRUPO, ORDEN, CODIGO_USUARIO)
VALUES('972', 15, 16);
INSERT INTO COOPCREA.CONF_PERMISOS_REPORTES
(CODIGO_GRUPO, ORDEN, CODIGO_USUARIO)
VALUES('972', 15, 998);	