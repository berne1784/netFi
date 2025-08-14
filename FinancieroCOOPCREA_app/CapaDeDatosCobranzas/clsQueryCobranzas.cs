using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCobranzas
{
    public class clsQueryCobranzas
    {
        public static string SQL_INFO_SOCIO_TC = @"SELECT
                                                        dc.*
                                                    FROM
                                                        (
                                                            SELECT
                                                                ta.codigo_socio,
                                                                p.numero_identificacion                  AS cedula,
                                                                coopcrea.f_nombre_socio(ta.codigo_socio) AS socio,
                                                                pd.latitud
                                                                || ' '
                                                                || pd.longitud                           AS coordenadas,
                                                                t1.id_tarjeta,
                                                                (
                                                                    SELECT
                                                                        to_char(fecha_sistema, 'dd/mm/yyyy')
                                                                    FROM
                                                                        coopcrea.tc_estados_solicitud_tc
                                                                    WHERE
                                                                            codigo_socio = ts.codigo_socio
                                                                        AND numero_solicitud = ts.numero_solicitud
                                                                        AND codigo_empresa = 1
                                                                        AND estado_cred = 'A'
                                                                        AND modulo IN ( 'AP', 'TM' )
                                                                )                                        AS fecha_aprobacion_tarjeta,
                                                                ta.cuen_numero_cuenta                    AS numero_cuenta_tc,
                                                                ta.cupo,
                                                                ttc_dias                                 AS dias_vencido,
                                                                sector
                                                                || ', '
                                                                || calle_principal
                                                                || ' - '
                                                                || numero_casa
                                                                || ' - '
                                                                || calle_secundaria                      direccion_socio,
                                                                tc.ttc_monto_total                       AS deuda_total,
                                                                tc.ttc_monto                             AS pago_minimo,
                                                                tc.ttc_pagos_pendientes                  AS pagos_vencidos,
                                                                tc.ttc_monto_mensual                     AS monto_mensual,
                                                                1                                        AS codigo_moneda,
                                                                'DOLARES'                                AS nombre_moneda,
                                                                (
                                                                    SELECT
                                                                        MAX(numero)
                                                                    FROM
                                                                        vimacoop.pers_telefonos_movil snc
                                                                    WHERE
                                                                            snc.codigo_persona = ta.codigo_socio
                                                                        AND snc.numero_registro = 1
                                                                )                                        celular1,
                                                                (
                                                                    SELECT
                                                                        coalesce(MAX(numero), ' ')
                                                                    FROM
                                                                        vimacoop.pers_telefonos_movil snc
                                                                    WHERE
                                                                            snc.codigo_persona = ta.codigo_socio
                                                                        AND snc.numero_registro = 2
                                                                )                                        celular2,
                                                                (select to_char(sysdate,'DD-MM-YYYY') from dual) as fecha,
                                                                105 as codigo_producto,
                                                                'Tarjeta de Crédito' as nombre_producto,
                                                                ( select nvl(codigo_usuario||' '||usu_nombres || ' ' || usu_apellidos,null)
                                                                  from ca_usuarios_sistema
                                                                  where codigo_usuario = :codigo_usuario
                                                                ) as usuario_nombres,
                                                                (SELECT 
                                                                    COUNT(*) total 
                                                                 FROM 
                                                                    ( 
                                                                        SELECT 
                                                                            a.id_gestion_tc                                AS id, 
                                                                            to_date(trunc(sysdate, 'MONTH'), 'dd/mm/yyyy') AS finicial, 
                                                                            to_date(sysdate, 'dd/mm/yyyy')                 AS ffinal, 
                                                                            to_date(a.fecha_realiza_gestion, 'dd/mm/yyyy') AS fecha_realiza_gestion 
                                                                        FROM 
                                                                            coopcrea.cob_gestiones_realizadas_tc a 
                                                                        WHERE 
                                                                            a.id_numero_tarjeta = :id_tarjeta 
                                                                    ) 
                                                                 WHERE 
                                                                    fecha_realiza_gestion BETWEEN finicial AND ffinal 
                                                                ) AS total_gestiones 
                                                            FROM
                                                                     coopcrea.tc_tarjetas_activas ta
                                                                INNER JOIN coopcrea.t_tc_noti_masi_o tc ON tc.ttc_tarjeta = ta.id_numero_tarjeta
                                                                INNER JOIN (
                                                                    SELECT
                                                                        MAX(ttc_id)             AS id_tc,
                                                                        MAX(ttc_identificacion) AS identificacion,
                                                                        MAX(ttc_fchproceso)     AS fecha_proceso,
                                                                        MAX(ttc_tarjeta)        AS id_tarjeta
                                                                    FROM
                                                                        coopcrea.t_tc_noti_masi_o
                                                                    GROUP BY
                                                                        ttc_identificacion
                                                                )                         t1 ON tc.ttc_id = t1.id_tc
                                                                        AND ta.id_numero_tarjeta = t1.id_tarjeta
                                                                INNER JOIN vimacoop.pers_personas    p ON ta.codigo_socio = p.codigo_persona
                                                                INNER JOIN vimacoop.pers_direcciones pd ON p.codigo_persona = pd.codigo_persona
                                                                                                           AND pd.principal = 1
                                                                                                           AND pd.estado = 1
                                                                INNER JOIN coopcrea.tc_solicitud_tc  ts ON ta.codigo_socio = ts.codigo_socio
                                                                                                          AND ts.estado_cred <> 'N'
                                                            WHERE
                                                                    ta.codigo_empresa = 1
                                                                AND ta.id_numero_tarjeta = :id_tarjeta
                                                        ) dc
                                                    WHERE
                                                        dc.dias_vencido > 0";

        public static string SQL_GET_GESTIONES_COB_TC_BY_ID_TARJETA = @"SELECT
                                                                            xy.id_tarjeta,
                                                                            xy.fecha,
                                                                            xy.ordnotifica,
                                                                            xy.codigo_gestion,
                                                                            xy.codigo_no_pago,
                                                                            xy.observaciones,
                                                                            xy.codigo_usuario,
                                                                            xy.nombre_usuario,
                                                                            xy.fecha_compromiso,
                                                                            xy.hora_compromiso,
                                                                            xy.monto_compromiso,
                                                                            xy.monto_total,
                                                                            xy.monto_mensual,
                                                                            xy.monto_minimo,
                                                                            xy.pagos_pendientes,
                                                                            xy.dias_mora,
                                                                            xy.codigo_notificacion,
                                                                            xy.notificacion,
                                                                            xy.nombres_usuario,
                                                                            xy.cargo_usuario,
                                                                            xy.fecha_realiza_gestion,
                                                                            xy.latitud,
                                                                            xy.longitud,
                                                                            xy.foto,
                                                                            xy.codigo_usuario
                                                                            || ' '
                                                                            || xy.nombres_usuario as realizado_por
                                                                        FROM
                                                                            (
                                                                                SELECT
                                                                                    ges.id_numero_tarjeta                                       AS id_tarjeta,
                                                                                    to_char(ges.fecha_realiza_gestion, 'DD/MM/YYYY HH24:MI:SS') AS fecha,
                                                                                    ges.ordnotifica,
                                                                                    ges.codigo_gestion,
                                                                                    ges.codigo_nopago                                           AS codigo_no_pago,
                                                                                    ges.observaciones,
                                                                                    ges.codigo_usuario,
                                                                                    ges.nombre_usuario,
                                                                                    ges.fecha_compromiso,
                                                                                    ges.hora_compromiso,
                                                                                    ges.monto_compromiso,
                                                                                    ges.monto_total,
                                                                                    ges.monto_mensual,
                                                                                    ges.monto_minimo,
                                                                                    ges.pagos_pendientes,
                                                                                    ges.dias_mora,
                                                                                    ges.codigo_notificacion,
                                                                                    CASE
                                                                                        WHEN codigo_notificacion = 3 THEN
                                                                                            'Llamada Telefónica'
                                                                                        WHEN codigo_notificacion = 7 THEN
                                                                                            'Visita in situ'
                                                                                        WHEN codigo_notificacion = 8 THEN
                                                                                            'Presencial Garante'
                                                                                        ELSE
                                                                                            ''
                                                                                    END                                                         notificacion,
                                                                                    upper(usu_nombres
                                                                                          || ' '
                                                                                          || usu_apellidos)                                           AS nombres_usuario,
                                                                                    upper(usu_cargo)                                            AS cargo_usuario,
                                                                                    to_char(ges.fecha_realiza_gestion, 'DD/MM/YYYY HH24:MI:SS') AS fecha_realiza_gestion,
                                                                                    ges.latitud,
                                                                                    ges.longitud,
                                                                                    ges.foto
                                                                                FROM
                                                                                         coopcrea.cob_gestiones_realizadas_tc ges
                                                                                    INNER JOIN coopcrea.sifv_usuarios_sistema usr ON ges.codigo_usuario = usr.codigo_usuario
                                                                                WHERE
                                                                                        ges.id_numero_tarjeta = :id_tarjeta
                                                                                    AND ges.codigo_notificacion IN ( 3, 7 )
                                                                            ) xy
                                                                        ORDER BY
                                                                            xy.fecha_realiza_gestion DESC";
    }
}
