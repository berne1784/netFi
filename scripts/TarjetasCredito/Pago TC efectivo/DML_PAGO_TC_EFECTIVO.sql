

--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 20-DICIEMBRE-2023
-- Descripcion: Insert para los reportes de pago de tc en efectivo
--------------------------------------------------------------------------------------


UPDATE COOPCREA.CONF_CONSULTAS_REPORTEADOR
SET CONSULTA_SQL='SELECT 
    TN.CODIGO_MOVIMIENTO,
    ccs.codigo_socio,
    TN.CUEN_NUMERO_CUENTA,
    s.mcli_numero_id   as identificacion,
   case when S.SING_TIPOPERSONA = 1 THEN 
    S.MCLI_APELLIDO_PAT || '' '' || S.MCLI_APELLIDO_MAT || '' '' || S.MCLI_NOMBRES
   ELSE
    s.mcli_razon_social
   END AS NOMBRES,
    TN.MOVI_NUMERO_COMPROB,
    to_char(TN.MOVI_FECHA_TRANSA,''dd/mm/yyyy'')MOVI_FECHA_TRANSA,
    codigo_concepto,
    TN.CODIGO_USUARIO,
    (SELECT USU_APELLIDOS || '' '' || USU_NOMBRES
         FROM SIFV_USUARIOS_SISTEMA US
         WHERE US.CODIGO_USUARIO = tn.codigo_usuario) RESPONSABLE,
    TN.ABREVIADO,
    (select DESCRIPCION from conf_codigo_conceptos_tran_tn CTN 
     where ctn.codigo_producto = tn.codigo_producto
     and ctn.codigo_transaccion = tn.codigo_transaccion
     and ctn.codigo_concepto = tn.codigo_concepto
     and ctn.codigo_act_financiera =1 
     and ctn.codigo_tipo_cli =1 
    ) as CONCEPTO,
    TN.DEB_CRE,TN.CODIGO_TRANSACCION,TN.MOVI_TOTAL_TRANSA,
    TN.MOVI_TOTAL_EFEC,TN.MOVI_TOTAL_CHEQ,
    TN.CODIGO_PRODUCTO,
    TN.MOVI_OBSERVAC || CASE WHEN TN.CODIGO_PRODUCTO=10 THEN
    (SELECT '' Ref: ''||referencia  FROM
    (select to_char(rp.referencia) referencia, row_number() OVER( ORDER BY 1 DESC ) row_num
                  from MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                              inner join MDT_PAGOSERVICIOS.mdt_transa_recaudacion tr on rp.secuencia_pago = tr.secuencia_pago 
                              inner join coopcrea.capta_transacciones_tn tnsub on tr.secuencia_pago=tnsub.MOVI_NUMERO_COMPROB and tr.codigo_movimiento=tnsub.codigo_movimiento
                              where tn.MOVI_NUMERO_COMPROB=tnsub.MOVI_NUMERO_COMPROB
                              AND tr.CODIGO_MOVIMIENTO = tnsub.CODIGO_MOVIMIENTO
                            ) WHERE row_num = 1) ELSE '''' END MOVI_OBSERVAC,
    TN.CODIGO_SUCURSAL,
    TN.CODIGO_CONCEPTO,TN.CODIGO_MAQUINA,
    TN.AFECTA_CAJA,TN.SALDO_TRANSA,
(select descripcion from sifv_agencias a
    where a.codigo_sucursal=s.codigo_sucursal
    and a.codigo_empresa=s.codigo_empresa
    and a.codigo_agencia=s.codigo_agencia) as agencia_socio,
(select X.REFERENCIA from EMOV_TRANSA_RECAUDACION X 
    WHERE X.CODIGO_MOVIMIENTO=TN.CODIGO_MOVIMIENTO) PLACA,
    (SELECT cc.descripcion_canal canal FROM COOPCREA.TC_PAGOS_TARJETA tpt INNER JOIN conf_canal cc ON
cc.codigo_canal = tpt.CODIGO_CANAL WHERE tpt.NUMERO_PAGO = tn.MOVI_NUMERO_COMPROB
AND tn.CODIGO_TRANSACCION = 4 AND TN.CODIGO_CONCEPTO = 190) CANAL
  FROM  CAPTA_TRANSACCIONES_TN TN,capta_cuentas_socios ccs, SOCIOS S
  WHERE  tn.cuen_numero_cuenta = ccs.cuen_numero_cuenta
  and tn.codigo_producto = ccs.codigo_producto
  AND S.CODIGO_SOCIO = CCS.CODIGO_SOCIO
  and ccs.CODIGO_PRODUCTO = &CodigoProd_Ini&
  AND CODIGO_TRANSACCION >= &CodigoTransa_Ini&
  AND CODIGO_TRANSACCION <= &CodigoTransa_Fin&
  AND CODIGO_CONCEPTO >= &CodigoConcepto_Ini&
  AND CODIGO_CONCEPTO <= &CodigoConcepto_Fin&
  AND TRUNC(MOVI_FECHA_TRANSA) >=&fecha_ini&
  AND TRUNC(MOVI_FECHA_TRANSA) <=&fecha_fin&
  AND tn.CODIGO_SUCURSAL >= &CodigoSucursal_Ini&
  AND tn.CODIGO_SUCURSAL <= &CodigoSucursal_Fin&
  ORDER BY TN.CODIGO_MOVIMIENTO'
WHERE CODIGO_GRUPO='100' AND ORDEN=105;





UPDATE COOPCREA.CONF_CONSULTAS_REPORTEADOR
SET CONSULTA_SQL='SELECT CT.CODIGO_SOCIO,
B.CODIGO_PRODUCTO,
CODIGO_TRANSACCION,
CODIGO_CONCEPTO,
       (SELECT SS.MCLI_NUMERO_ID FROM SOCIOS SS WHERE SS.CODIGO_SOCIO=S.CODIGO_SOCIO)AS IDENTIFICACION,
       (SELECT SS.CODIGO_ESTADO_SOLI FROM SOCIOS SS WHERE SS.CODIGO_SOCIO=S.CODIGO_SOCIO) as ESTADO,
       S.CODIGO_SUCURSAL AS   SUCURSAL_SOCIO,
       B.CODIGO_USUARIO,
       (SELECT USU_APELLIDOS || '' '' || USU_NOMBRES
          FROM SIFV_USUARIOS_SISTEMA
         WHERE B.CODIGO_USUARIO = CODIGO_USUARIO) RESPONSABLE,
       B.CODIGO_MOVIMIENTO,
       B.CUEN_NUMERO_CUENTA,
       (SELECT NOMBRES
          FROM SOCIOS_CLIENTES_CUENTAS
         WHERE CUEN_NUMERO_CUENTA = B.CUEN_NUMERO_CUENTA
           AND CODIGO_PRODUCTO = B.CODIGO_PRODUCTO
           AND CODIGO_EMPRESA = 1) NOMBRES,
       B.MOVI_FECHA_TRANSA,
       (select cp.descripcion from conf_productos cp where cp.codigo_act_financiera = 1 and cp.codigo_producto=b.codigo_producto)
       as PRODUCTO,
       B.MOVI_TOTAL_TRANSA,
       b.codigo_transaccion,
       B.ABREVIADO,
       b.codigo_concepto,
    (select max(DESCRIPCION) from conf_codigo_conceptos_tran_tn CTN where ctn.abreviado = b.abreviado) as CONCEPTO,
    B.MOVI_OBSERVAC || CASE WHEN B.CODIGO_PRODUCTO=10 THEN
    (SELECT '' Ref: ''||referencia  FROM
    (select to_char(rp.referencia) referencia, row_number() OVER( ORDER BY 1 DESC ) row_num
                  from MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                              inner join MDT_PAGOSERVICIOS.mdt_transa_recaudacion tr
                              on rp.secuencia_pago=tr.secuencia_pago
                              inner join coopcrea.capta_transacciones_tn tnsub
                              on tr.secuencia_pago=tnsub.MOVI_NUMERO_COMPROB and tr.codigo_movimiento=tnsub.codigo_movimiento
                              where B.MOVI_NUMERO_COMPROB=tnsub.MOVI_NUMERO_COMPROB
                              AND tr.CODIGO_MOVIMIENTO = tnsub.CODIGO_MOVIMIENTO
                            ) WHERE row_num = 1) ELSE '''' END MOVI_OBSERVAC,
       B.CODIGO_SUCURSAL AS  OFICINA_ELABORA,
       (SELECT cc.descripcion_canal canal FROM COOPCREA.TC_PAGOS_TARJETA tpt INNER JOIN conf_canal cc ON
cc.codigo_canal = tpt.CODIGO_CANAL WHERE tpt.NUMERO_PAGO = B.MOVI_NUMERO_COMPROB
AND B.CODIGO_TRANSACCION IN (4,2) AND B.CODIGO_CONCEPTO IN (190, 102)) CANAL
  FROM CAPTA_TRANSACCIONES_TN B, CAPTA_CUENTAS_SOCIOS CT,SOCIOS S
 WHERE CT.CUEN_NUMERO_CUENTA = B.CUEN_NUMERO_CUENTA
   AND CT.CODIGO_PRODUCTO = B.CODIGO_PRODUCTO 
   AND S.CODIGO_SOCIO = CT.CODIGO_SOCIO
   AND TRUNC(b.MOVI_FECHA_TRANSA) >= &fecha_ini&
   AND TRUNC(b.MOVI_FECHA_TRANSA) <= &fecha_fin&
   AND B.CODIGO_PRODUCTO >= &CodigoProd_Ini&
   AND B.CODIGO_PRODUCTO <= &CodigoProd_Fin&
   AND B.CODIGO_TRANSACCION >= &CodigoTransa_Ini&
   AND B.CODIGO_TRANSACCION <= &CodigoTransa_Fin&
   AND B.CODIGO_CONCEPTO >= &CodigoConcepto_Ini&
   AND B.CODIGO_CONCEPTO <= &CodigoConcepto_Fin&'
WHERE CODIGO_GRUPO='100' AND ORDEN=106;



UPDATE COOPCREA.CONF_CONSULTAS_REPORTEADOR
SET CONSULTA_SQL='select * from 
(
SELECT CT.CODIGO_MOVIMIENTO_OT AS CODIGO_MOVIMIENTO,
        trunc(CT.MOVI_FECHA_TRANSA) AS FECHA_TRANSA,
       (SELECT USU_APELLIDOS || '' '' || USU_NOMBRES
          FROM SIFV_USUARIOS_SISTEMA
         WHERE codigo_usuario = CT.CODIGO_USUARIO) AS USUARIO,
       ct.movi_total_transa as valor_movimiento,
       ct.numero_transac as numero_de_transacciones,
       (select case when count(*) > 0 then  
        ''Transaccion Reversada'' else ''Transaccion Exitosa'' end
       from capta_transac_num_ot_transac 
       where codigo_movimiento_ot = ct.codigo_movimiento_ot
       and nvl(codigo_movimiento_ot_reverso,0) > 0 )
          Estado_Transaccion,
       ct.abreviado,
       (select descripcion
          from conf_codigo_conceptos_tran_ot
         where codigo_ot_transaccion = ct.codigo_ot_transaccion
           and codigo_concepto_ot = ct.codigo_concepto_ot) concepto,
       (SELECT DESCRIPCION
          FROM SIFV_SUCURSALES
         WHERE CODIGO_SUCURSAL = ct.codigo_sucursal) SUCURSAL_fuente,
       (SELECT DESCRIPCION
          FROM SIFV_SUCURSALES
         WHERE CODIGO_SUCURSAL = ct.codigo_sucursal_destino) SUCURSAL_destino,
       afecta_caja,
       ct.movi_observac,
       (SELECT cc.descripcion_canal canal FROM COOPCREA.TC_PAGOS_TARJETA tpt INNER JOIN conf_canal cc ON
cc.codigo_canal = tpt.CODIGO_CANAL WHERE tpt.NUMERO_PAGO = ct.MOVI_NUMERO_COMPROB
AND ct.CODIGO_OT_TRANSACCION = 2 AND ct.CODIGO_CONCEPTO_OT = 102) CANAL
  FROM CAPTA_TRANSACCIONES_OT CT
WHERE TRUNC(MOVI_FECHA_TRANSA)>=&fecha_ini&
AND TRUNC(MOVI_FECHA_TRANSA)<=&fecha_fin&
and codigo_movimiento_ot not in(select codigo_movimiento_ot 
                               from capta_transacciones_ot
                               where codigo_ot_transaccion = 2
                               and codigo_concepto_ot in (46,57)--46 = 57= I/C FALTANTE ATM
                               union
                               select codigo_movimiento_ot
                               from capta_transacciones_ot
                               where codigo_ot_transaccion in (1)
                               and codigo_concepto_ot  = 53)--53 = E/C FALTANTE ATM
--and codigo_movimiento_ot not in (select codigo_movimiento_ot from capta_transac_num_ot_transac where para_reversar=''R'')
union
select tr.secuencia_pago CODIGO_MOVIMIENTO , 
       tr.fecha_registro fecha_transa, us.usu_apellidos || '' '' || us.usu_nombres usuario, 
       tr.total_rubros valor_movimiento,0 numero_de_transacciones,''Transaccion Exitosa'' Estado_Transaccion,''TC'' abreviado, ''Recaudacio tarjeta de credito'' 
       concepto, suc.descripcion sucursal_fuente,suc.descripcion sucursal_destino, 
       ''N'' afecta_caja, ''Contribuyente:'' || tr.apellidos || '' '' || tr.nombres || '' ID: '' || tr.identificacion || '' Secuencia Pago: '' || tr.secuencia_pago  movi_observac, ''''  
from emov_transa_recaudacion tr,
     sifv_sucursales suc,
     sifv_usuarios_sistema us
where tr.codigo_sucursal = suc.codigo_sucursal
and tr.codigo_usuario = us.codigo_usuario
and trunc(tr.fecha_registro) between &fecha_ini& and &fecha_fin&
and tr.tipo_pago=''T''
and tr.estado in (''N'',''G'')
) tab order by codigo_movimiento
--select * from emov_transa_recaudacion;'
WHERE CODIGO_GRUPO='800' AND ORDEN=802;
