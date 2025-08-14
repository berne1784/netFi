create or replace PROCEDURE  P_GENERA_CIERRE_ETAPA(  pn_fecha	IN DATE,
                                                                            pv_error    out varchar2) IS
  ln_total_recaudacion    number(16,2):=0;
  ln_fecha_actual		  DATE:=trunc(pn_fecha);
  ln_codigo_ip            number:=101;
  lv_result_WS            varchar2(5000):=null;
  lv_error                varchar2(5000):=null;
  lv_cta_origen           varchar2(100):=null;
  lv_cta_destino          varchar2(100):=null;
 lv_codigo_error          varchar2(5000):=null;
BEGIN
	
	/*
SELECT sum(mtr.TOTAL_RUBROS) 
into ln_total_recaudacion
FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
WHERE TRUNC(FECHA_REGISTRO) =  TRUNC(SYSDATE)  
AND ESTADO = 'N'
AND ID_ENTIDAD = ln_codigo_ip;
*/

SELECT sum(mtr.TOTAL_RUBROS) 
into ln_total_recaudacion
FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
WHERE TRUNC(FECHA_SRP) =  TRUNC(ln_fecha_actual)  
AND ID_ENTIDAD = ln_codigo_ip;


SELECT CUEN_NUMERO_CUENTA, CTA_CTE_DES 
INTO lv_cta_origen, lv_cta_destino
FROM mdt_pagoservicios.MDT_SRP_CUENTAS 
WHERE ID_ENTIDAD = ln_codigo_ip;
 
   --Primero generamos el cierre
  begin
    MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS.P_CIERRE_RECAUDACION('GRABAR',--pv_accion              in varchar2,
                                             3,--pn_codigo_usuario      in number,
                                             1,--pn_codigo_empresa      in number,
                                             1,--pn_codigo_sucursal     in number,
                                             1,--pn_codigo_agencia      in number,
                                             'PROCESOS_AUTOMATICOS',--pv_codigo_maquina      in varchar2,
                                             ln_total_recaudacion,--pn_valor_total_recua   in number,
                                             ln_codigo_ip,--pn_codigo_ip           in number,
                                             trunc(ln_fecha_actual),--pd_fecha_cierre        in date,
                                             lv_error --pv_error               out varchar2
                                             );
    if lv_error is not null then
      pv_error:='Error al registrar el cierre: ' || lv_error;
    end if;
  exception when others then
    pv_error:='Exception: registrar el cierre: ' || sqlerrm;
  end;
 
  --Si no existe ningun error generamos las transacciones.
  if pv_error is null then
    begin
      MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS.P_GENERA_TRANSA_ETAPA(1,--Pn_Codigo_Empresa     in number,
                                              1,--Pn_codigo_sucursal    in number,
                                              ln_total_recaudacion,--Pn_Valor_Transaccion  in number,
                                              'PROCESOS_AUTOMATICOS',--Pv_Host               in varchar2,
                                              lv_cta_origen,		-- cuenta origen
                                              lv_cta_destino,	-- cuenta destino
                                              3,--Pn_Codigo_Usuario,--     in number,
                                              ln_codigo_ip,--          in number,
                                              ln_fecha_actual,
                                              lv_error --Pv_codigoError        out varchar2
                                              );
      if lv_error is not null then
         pv_error:='Error al generar las transacciones 1: ' || lv_error || ' - ' || DBMS_UTILITY.FORMAT_ERROR_BACKTRACE;
      end if;
    exception when others then
      pv_error:='Exception: Generar transacciones: ' || sqlerrm ;
    end;
  end if; 
 
   --En caso de existir algun error guardamos el error.
  if pv_error is not null then
    rollback;

    PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO_ETAPA',--pv_codigo_opcion        in varchar2,
                                  'P_GENERA_CIERRE_ETAPA',--pv_nombre_forma         in varchar2,
                                  'ERROR REGISTRO CIERRE 1',--pv_descripcion_error    in varchar2,
                                  pv_error,--pc_mensaje_error        in clob,
                                  3,--pn_codigo_usuario       in number,
                                  1,--pn_codigo_empresa       in number,
                                  1,--pn_codigo_sucursal      in number,
                                  1,--pn_codigo_agencia       in number,
                                  'PROCESOS_AUTOMATICOS',--pv_nombre_maquina       in varchar2,
                                  lv_error --                out varchar2
                                 );
    commit;
    return;
  end if;
 
   --Si no existe ningun error guardamos el cierre y la generacion de las transacciones.
  commit;


Exception when others then
  rollback;

  pv_error:='Error al generar cierre ETAPA: ' || sqlerrm;

  PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO_ETAPA',--pv_codigo_opcion        in varchar2,
                                'P_GENERA_CIERRE_ETAPA',--pv_nombre_forma         in varchar2,
                                'ERROR REGISTRO CIERRE',--pv_descripcion_error    in varchar2,
                                pv_error,--pc_mensaje_error        in clob,
                                3,--pn_codigo_usuario       in number,
                                1,--pn_codigo_empresa       in number,
                                1,--pn_codigo_sucursal      in number,
                                1,--pn_codigo_agencia       in number,
                                'PROCESOS_AUTOMATICOS',--pv_nombre_maquina       in varchar2,
                                lv_error --                out varchar2
                               );
  commit;
END P_GENERA_CIERRE_ETAPA;