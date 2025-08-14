
--------------------------------------------------------------------------------
-- Creado por: Ing. Juan Solano
-- Fecha creacion: 06-OCTUMBRE-2022
--------------------------------------------------------------------------------



--=========================================================================================================================================================================================================================================================
--
-- DECLARACION MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES
-- Añadir las siguientes lineas en la declaracion 
--
--=========================================================================================================================================================================================================================================================

                                		
 PROCEDURE P_COMPENSACION_BR_RESUMEN(pn_entidad               in number,
		                             pv_fecha                 in varchar2,
			                         C_CAB_CONCILIACION       out ref_cursor,
			                         C_DET_CONCILIACION       out ref_cursor,
			                         pv_error                 out varchar2);



--=========================================================================================================================================================================================================================================================
--
-- CUERPO de paquete MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES
-- Añadir las siguientes lineas
--=========================================================================================================================================================================================================================================================

--===========================================================================
--Descripcion: Obtiene reporte de pago directo por fecha de contable - Resumen
--===========================================================================
 PROCEDURE P_COMPENSACION_BR_RESUMEN(pn_entidad               in number,
		                             pv_fecha                 in varchar2,
			                         C_CAB_CONCILIACION       out ref_cursor,
			                         C_DET_CONCILIACION       out ref_cursor,
			                         pv_error                 out varchar2)
  IS    
    fechaingreso date := to_date(pv_fecha,'dd/MM/yyyy');
  BEGIN
    
        open C_CAB_CONCILIACION for
	        select 'IFI_ORDENANTE' IFI_ORDENANTE,
					'CANT_TRF' CANT_TRF1,
					'PAGAR' PAGAR,
					'CANT_TRF' CANT_TRF2,
					'COBRAR' COBRAR,
					'COMPENSAR' COMPENSAR
			from dual;
            
        open C_DET_CONCILIACION for
            select ifi_ordenante,
			       sum(cant_trf1) cant_trf1,
			       sum(pagar) pagar,
			       sum(cant_trf2) cant_trf2,
			       sum(cobrar) cobrar,
			       sum(cobrar) - sum(pagar) compensar
			from (
					/* ifi a pagar*/
			        select ent.nombre ifi_ordenante,
			               count(b.CODIGOINSFINANCIERA) cant_trf1,
			               nvl(sum(b.tranvalor),0) pagar,
			               0 cant_trf2,
			               0 cobrar
			        from MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD ent
			        left join(
			                select a.* 
			                from coopcrea.CAPTA_TRAMAS_TRANSFER_IN_OUT a
			                join coopcrea.CAPTA_TRANSACCIONES_TN b on a.TRANNUMEROMOVIMIENTO = b.codigo_movimiento 
			                     and a.CUENUMEROCUENTAORIGEN = b.CUEN_NUMERO_CUENTA 
			                     and a.TRANVALOR = b.MOVI_TOTAL_TRANSA
			                join MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSF c on c.codigo_movimiento = a.codigo_movimiento
			                     and c.fecha_dep = trunc(a.TRANFECHA) AND trunc(c.FECHA_CONTABLE) = fechaingreso
			                where a.tipo_transferencia like 'TransferenciaPD%' 
			                and instr(a.TRANOBSERVACIONES, '(ORD)') > 0 
			                and not exists (select 1
			                                from coopcrea.CAPTA_TRAMAS_TRANSFER_IN_OUT c
			                                join coopcrea.CAPTA_TRANSACCIONES_TN d on c.TRANNUMEROMOVIMIENTO = d.codigo_movimiento 
			                                     and c.CUENUMEROCUENTAORIGEN = d.CUEN_NUMERO_CUENTA 
			                                     and c.TRANVALOR = d.MOVI_TOTAL_TRANSA
			                                where c.tipo_transferencia like 'TransferenciaPD%'
			                                and trunc(c.TRANFECHA) = trunc(a.TRANFECHA)
			                                and instr(c.TRANOBSERVACIONES, '(ORD) Reverso') > 0 
			                                and c.CODIGOINSFINANCIERA = a.CODIGOINSFINANCIERA
			                                and d.MOVI_NUMERO_COMPROB = b.MOVI_NUMERO_COMPROB)
			        ) b on ent.ent = b.CODIGOINSFINANCIERA
			        group by ent.nombre, ent.ent
			        
			        union all
			        
			        /* ifi a cobrar*/
			        select ent.nombre ifi_ordenante,
			               0 cant_trf1,
			               0 pagar,
			               count(b.CODIGOINSFINANCIERA) cant_trf2,
			               nvl(sum(b.tranvalor),0) cobrar
			        from MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD ent
			        left join (
			                select a.* 
			                from coopcrea.CAPTA_TRAMAS_TRANSFER_IN_OUT a
			                join coopcrea.CAPTA_TRANSACCIONES_TN b on a.TRANNUMEROMOVIMIENTO = b.codigo_movimiento 
			                     and a.CUENUMEROCUENTADESTINO = b.CUEN_NUMERO_CUENTA 
			                     and a.TRANVALOR = b.MOVI_TOTAL_TRANSA
			                join MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSF c on c.codigo_movimiento = a.codigo_movimiento
			                     and c.fecha_dep = trunc(a.TRANFECHA) AND trunc(c.FECHA_CONTABLE) = fechaingreso
			                where a.tipo_transferencia like 'TransferenciaPD%' 
			                and instr(a.TRANOBSERVACIONES, '(REC)') > 0 
			                and not exists (select 1
			                                from coopcrea.CAPTA_TRAMAS_TRANSFER_IN_OUT c
			                                join coopcrea.CAPTA_TRANSACCIONES_TN d on c.TRANNUMEROMOVIMIENTO = d.codigo_movimiento 
			                                     and c.CUENUMEROCUENTADESTINO = d.CUEN_NUMERO_CUENTA 
			                                     and c.TRANVALOR = d.MOVI_TOTAL_TRANSA
			                                where c.tipo_transferencia like 'TransferenciaPD%'
			                                and trunc(c.TRANFECHA) = trunc(a.TRANFECHA)
			                                and instr(c.TRANOBSERVACIONES, '(REC) Reverso') > 0 
			                                and c.CODIGOINSFINANCIERA = a.CODIGOINSFINANCIERA
			                                and d.MOVI_NUMERO_COMPROB = b.MOVI_NUMERO_COMPROB)
			        ) b on ent.ent = b.CODIGOINSFINANCIERA
			        group by ent.nombre, ent.ent
			) group by ifi_ordenante;
    
     
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener datos de compensacion de BANRED: ' || sqlerrm;    
  END P_COMPENSACION_BR_RESUMEN;
 
 

--=========================================================================================================================================================================================================================================================
--
-- CUERPO de paquete MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES
-- Reemplazar el siguiente procedimiento
--=========================================================================================================================================================================================================================================================
 
 --=============================================================================
 --===================== PAGO DIRECTO REPORTE =================================== 
 PROCEDURE P_COMPENSACION_BR(pn_entidad               in number,
                             pv_fecha                 in varchar2,
	                         C_CAB_CONCILIACION       out ref_cursor,
	                         C_DET_CONCILIACION       out ref_cursor,
	                         pv_error                 out varchar2)
  IS    
    fechaingreso date := to_date(pv_fecha,'dd/MM/yyyy');
  BEGIN
    
        open C_CAB_CONCILIACION for
	        select 'TIPO_TRAMA' TIPO_TRAMA,
					'COD_TRX' COD_TRX,
					'COD_RESP_BR' COD_RESP_BR,
					'DES_RESP_BR' DES_RESP_BR,
					'SEC_TRX' SEC_TRX,
					'CANAL' CANAL,
					'IFI_ORD' IFI_ORD,
					'ABABIN_ORD' ABABIN_ORD,
					'IFI_ORD_NOMBRE' IFI_ORD_NOMBRE,
					'TIPO_CTA_ORD' TIPO_CTA_ORD,
					'COD_TIPO_CTA_ORD' COD_TIPO_CTA_ORD,
					'NOM_TIPO_CTA_ORD' NOM_TIPO_CTA_ORD,
					'CTA_ORD' CTA_ORD,
					'ID_ORDENANTE' ID_ORDENANTE,
					'NOM_ORDENANTE' NOM_ORDENANTE,
					'IFI_REC' IFI_REC,
					'ABABIN_REC' ABABIN_REC,
					'IFI_REC_NOMBRE' IFI_REC_NOMBRE,
					'TIPO_CTA_REC' TIPO_CTA_REC,
					'COD_TIPO_CTA_REC' COD_TIPO_CTA_REC,
					'NOM_TIPO_CTA_REC' NOM_TIPO_CTA_REC,
					'CTA_REC' CTA_REC,
					'ID_RECEPTOR' ID_RECEPTOR,
					'NOM_RECEPTOR' NOM_RECEPTOR,
					'MONTO_TRX' MONTO_TRX,
					'TRANOBSERVACIONES' TRANOBSERVACIONES,
					'FECHA_TRX' FECHA_TRX,
					'HORA_TRX' HORA_TRX,
					'FECHA_CONCILIACION' FECHA_CONCILIACION,
					'FECHA_CONTABLE' FECHA_CONTABLE
			from dual;
            
        open C_DET_CONCILIACION for
            select in_out tipo_trama,
			       (select ts.codigo from MDT_PAGOSERVICIOS.MDT_PD_TIPOSERVICIO ts where ts."DESC" = decode(instr(aa.in_out, 'REVERSO'), 0, '', 'rr') ||
			                                                                                 'trf' ||
			                                                                                 cta_ordenate) cod_trx,
                   aa.ERRORCODIGO, 
                   (select descripcion from mdt_pagoservicios.MDT_PD_RESP_TRANS rt where rt.codigo = aa.ERRORCODIGO and rownum = 1) des_error,			                                                                                 
			       sec_trx,
			       canal, 
			       /* Datos ordenante*/
			       ent_ord.ord ifi_ord,
			       lpad(ent_ord.ababin, 10, '0') ababin_ord,
			       ent_ord.nombre ifi_ord_nombre,  
			       cta_ordenate tipo_cta_ord, 
			       (select codigo from MDT_PAGOSERVICIOS.MDT_PD_TIPOCUENTA a where a."DESC" = cta_ordenate) cod_tipo_cta_ord,
			       (select nombre from MDT_PAGOSERVICIOS.MDT_PD_TIPOCUENTA a where a."DESC" = cta_ordenate) nom_tipo_cta_ord,
			       cuenta_ordenante cta_ord,
			       id_ordenante,
			       decode(instr(in_out, 'ORDENANTE'), 0, 
			                substr(TRANOBSERVACIONES, instr(TRANOBSERVACIONES, 'Orig:') + 5, instr(TRANOBSERVACIONES, 'Cta Orig.') - instr(TRANOBSERVACIONES, 'Orig:') - 6), 
			                (select (select case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
			                            else mcli_razon_social end 
			                        from coopcrea.socios 
			                        where codigo_socio=cs.codigo_socio)
			                from coopcrea.capta_cuentas_socios cs
			                where cuen_numero_cuenta=cuenta_ordenante
			                and codigo_producto=1)) nom_ordenante,       
			       
			       /* Datos Receptor*/
			       ent_rec.ord ifi_rec,
			       lpad(ent_rec.ababin, 10, '0') ababin_rec,
			       ent_rec.nombre ifi_rec_nombre,
			       cta_receptora tipo_cta_rec,
			       (select codigo from MDT_PAGOSERVICIOS.MDT_PD_TIPOCUENTA a where a."DESC" = cta_receptora) cod_tipo_cta_rec,
			       (select nombre from MDT_PAGOSERVICIOS.MDT_PD_TIPOCUENTA a where a."DESC" = cta_receptora) nom_tipo_cta_rec,
			       cuenta_receptora cta_rec,       
			       id_receptor,
			       decode(instr(in_out, 'RECEPTOR'), 0, 
			                substr(TRANOBSERVACIONES, instr(TRANOBSERVACIONES, 'Dest:') + 5, instr(TRANOBSERVACIONES, 'Cta Dest.') - instr(TRANOBSERVACIONES, 'Dest:') - 6), 
			                (select (select case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
			                            else mcli_razon_social end 
			                        from coopcrea.socios 
			                        where codigo_socio=cs.codigo_socio)
			                from coopcrea.capta_cuentas_socios cs
			                where cuen_numero_cuenta=cuenta_receptora
			                and codigo_producto=1)) nom_receptor,
			       monto_trx,
			       tranobservaciones,       
			       fecha_trx,
			       --fecha_sistema,
			       to_char(aa.fecha_sistema, 'hh24miss') hora_trx,
			       fecha_conciliacion,
			       fecha_contable
			        
			from (
			        select (CASE WHEN instr(cttio.TRANOBSERVACIONES, '(REC) Reverso') > 0 THEN 'RECEPTOR - REVERSO'
			                     WHEN instr(cttio.TRANOBSERVACIONES, '(REC)') > 0 THEN 'RECEPTOR'
			                     WHEN instr(cttio.TRANOBSERVACIONES, '(ORD) Reverso') > 0 THEN 'ORDENANTE - REVERSO'
			                     WHEN instr(cttio.TRANOBSERVACIONES, '(ORD)') > 0 THEN 'ORDENANTE'
			               END) in_out,
			               cttio.CUENUMEROCUENTAORIGEN cuenta_ordenante,
			               cttio.CUENUMEROCUENTADESTINO cuenta_receptora,
			               cttio.cliIdentificacionOrigen id_ordenante,
			               cttio.cliIdentificacionDestino id_receptor,
			               cttio.TRANPLATAFORMA canal,
			               ctt.movi_numero_comprob sec_trx,
			               cttio.CODIGOINSFINANCIERA cod_recep,               
			               cttio.CODIGOINSFINANCIERA,
			               TO_CHAR(cttio.TRANFECHA, 'YYYYMMDD') fecha_trX,
			               decode(mpctt2.ESTADO_VALOR, 'D', 'ca', CODIGOTIPOCUENTA) cta_ordenate,
			               decode(mpctt2.ESTADO_VALOR, 'C', 'ca', CODIGOTIPOCUENTA) cta_receptora,
			               cttio.tranvalor monto_trx,               
			               cttio.TRANOBSERVACIONES,               
			               mpctt2.fecha_sistema,
			               TO_CHAR(mpctt2.FECHA_CONCILIACION, 'YYYY/MM/DD') FECHA_CONCILIACION,
			               TO_CHAR(mpctt2.FECHA_CONTABLE, 'YYYY/MM/DD') FECHA_CONTABLE,
			               cttio.ERRORCODIGO
			        from COOPCREA.CAPTA_TRAMAS_TRANSFER_IN_OUT cttio 
			        join MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSF mpctt2 on CTTIO.codigo_movimiento = MPCTT2.codigo_movimiento
			             and mpctt2.fecha_dep = trunc(cttio.TRANFECHA) AND trunc(mpctt2.FECHA_CONTABLE) = fechaingreso 
			        join coopcrea.CAPTA_TRANSACCIONES_TN ctt ON CTTIO.codigo_movimiento = CTT.codigo_movimiento
			             and trunc(cttio.TRANFECHA) = trunc(ctt.MOVI_FECHA_TRANSA) and ctt.codigo_empresa = 1     
			        where cttio.tipo_transferencia like 'TransferenciaPD%'
			        --order by in_out, cttio.CODIGOINSFINANCIERA, cttio.fecha_sistema
			) aa
			left join MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD ent_ord on ent_ord.ent = decode(instr(aa.in_out, 'ORDENANTE'), 0, aa.CODIGOINSFINANCIERA, 'CCR')
			left join MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD ent_rec on ent_rec.ent = decode(instr(aa.in_out, 'RECEPTOR'), 0, aa.CODIGOINSFINANCIERA, 'CCR')
			order by aa.fecha_sistema; 
    
     
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener datos de compensacion de BANRED: ' || sqlerrm;    
  END P_COMPENSACION_BR;
  --=============================================================================
  --=============================================================================
