
--------------------------------------------------------------------------------
-- Creado por: Ing. Juan Solano
-- Fecha creacion: 17-AGOSTO-2022
-- Descripcion: Se crea un paquete nuevo para las conciliaciones de BanRed y Empresas Externas (Etapa, Loja)
--------------------------------------------------------------------------------


PREREQUISITO:
-- GRANT DESDE EL ESQUEMA COOPCREA PARA MDT_PAGOSERVICIOS
GRANT SELECT ON CAPTA_TRAMAS_TRANSFER_IN_OUT TO MDT_PAGOSERVICIOS;
GRANT SELECT ON CAPTA_TRANSACCIONES_TN TO MDT_PAGOSERVICIOS;




--=========================================================================================================================================================================================================================================================
--
-- DECLARACION MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES
-- Añadir las siguientes lineas en la declaracion 
--
--=========================================================================================================================================================================================================================================================

                                		
 PROCEDURE P_COMPENSACION_BR(pn_entidad               in number,
  							 pv_fecha                 in varchar2,
	                         C_CAB_CONCILIACION       out ref_cursor,
	                         C_DET_CONCILIACION       out ref_cursor,
	                         pv_error                 out varchar2);                               		




--=========================================================================================================================================================================================================================================================
--
-- CUERPO de paquete MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO
-- Añadir las siguientes lineas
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
					'CANAL' CANAL,
					'SEC_TRX' SEC_TRX,
					'CUENTA_ORDENANTE' CUENTA_ORDENANTE,
					'ID_ORDENANTE' ID_ORDENANTE,
					'NOM_ORDENANTE' NOM_ORDENANTE,
					'CUENTA_RECEPTORA' CUENTA_RECEPTORA,
					'ID_RECEPTOR' ID_RECEPTOR,
					'NOM_RECEPTOR' NOM_RECEPTOR,
					'INST_ORD' INST_ORD,
					'INST_REC' INST_REC,
					'FECHA_TRX' FECHA_TRX,
					'CTA_ORDENATE' CTA_ORDENATE,
					'CTA_RECEPTORA' CTA_RECEPTORA,
					'MONTO_TRX' MONTO_TRX,
					'TRANOBSERVACIONES' TRANOBSERVACIONES,
					'FECHA_SISTEMA' FECHA_SISTEMA,
					'FECHA_CONCILIACION' FECHA_CONCILIACION,
					'FECHA_CONTABLE' FECHA_CONTABLE
			from dual;
            
        open C_DET_CONCILIACION for
            select in_out tipo_trama,
			       canal, 
			       sec_trx,
			       cuenta_ordenante,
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
			       cuenta_receptora,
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
			       (select nombre from MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD a where a.ent = decode(instr(in_out, 'ORDENANTE'), 0, CODIGOINSFINANCIERA, 'CCR')) INST_ORD,
			       (select nombre from MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD a where a.ent = decode(instr(in_out, 'RECEPTOR'), 0, CODIGOINSFINANCIERA, 'CCR')) INST_REC,
			       fecha_trx,
			       (select nombre from MDT_PAGOSERVICIOS.MDT_PD_TIPOCUENTA a where a."DESC" = cta_ordenate) cta_ordenate,
			       (select nombre from MDT_PAGOSERVICIOS.MDT_PD_TIPOCUENTA a where a."DESC" = cta_receptora) cta_receptora,
			       monto_trx,
			       tranobservaciones,
			       fecha_sistema,
			       fecha_conciliacion,
			       fecha_contable
			        
			from (
			        select (CASE WHEN cttio.in_out = 'I' AND mpctt2.ESTADO_VALOR = 'C' THEN 'RECEPTOR'
			                     WHEN cttio.in_out = 'I' AND mpctt2.ESTADO_VALOR = 'D' THEN 'ORDENANTE - REVERSO'
			                     WHEN cttio.in_out = 'E' AND mpctt2.ESTADO_VALOR = 'D' THEN 'ORDENANTE'
			                     WHEN cttio.in_out = 'E' AND mpctt2.ESTADO_VALOR = 'C' THEN 'RECEPTOR - REVERSO'
			               END) in_out,
			               cttio.CUENUMEROCUENTAORIGEN cuenta_ordenante,
			               cttio.CUENUMEROCUENTADESTINO cuenta_receptora,
			               cttio.cliIdentificacionOrigen id_ordenante,
			               cttio.cliIdentificacionDestino id_receptor,
			               cttio.TRANPLATAFORMA canal,
			               ctt.movi_numero_comprob sec_trx,
			               cttio.CODIGOINSFINANCIERA cod_recep,               
			               cttio.CODIGOINSFINANCIERA,
			               TO_CHAR(cttio.TRANFECHA, 'YYYY/MM/DD') fecha_trX,
			               decode(mpctt2.ESTADO_VALOR, 'D', 'ca', CODIGOTIPOCUENTA) cta_ordenate,
			               decode(mpctt2.ESTADO_VALOR, 'C', 'ca', CODIGOTIPOCUENTA) cta_receptora,
			               cttio.tranvalor monto_trx,               
			               cttio.TRANOBSERVACIONES,               
			               mpctt2.fecha_sistema,
			               TO_CHAR(mpctt2.FECHA_CONCILIACION, 'YYYY/MM/DD') FECHA_CONCILIACION,
			               TO_CHAR(mpctt2.FECHA_CONTABLE, 'YYYY/MM/DD') FECHA_CONTABLE
			        from COOPCREA.CAPTA_TRAMAS_TRANSFER_IN_OUT cttio 
			        join MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSF mpctt2 on CTTIO.codigo_movimiento = MPCTT2.codigo_movimiento
			             and mpctt2.fecha_dep = trunc(cttio.TRANFECHA) AND trunc(mpctt2.FECHA_CONTABLE) = fechaingreso 
			        join coopcrea.CAPTA_TRANSACCIONES_TN ctt ON CTTIO.codigo_movimiento = CTT.codigo_movimiento
			             and trunc(cttio.TRANFECHA) = trunc(ctt.MOVI_FECHA_TRANSA) and ctt.codigo_empresa = 1     
			        where cttio.tipo_transferencia like 'TransferenciaPD%'
			        order by in_out, cttio.CODIGOINSFINANCIERA, cttio.fecha_sistema
			);  
    
     
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener datos de compensacion de BANRED: ' || sqlerrm;    
  END P_COMPENSACION_BR;
 
  --=============================================================================
  --=============================================================================
