create or replace PROCEDURE P_GENERA_CIERRE_CISNERGIA_LOJA(  pn_fecha	IN DATE,
                                                                            pv_error    out varchar2) IS
  ln_total_recaudacion    number(16,2):=0;
  --ln_fecha_actual		  DATE:=trunc(pn_fecha);
  ln_fecha_actual            date := to_date(pn_fecha,'dd/MM/yyyy');
  ln_codigo_ip            number:=102;
  ln_secuencia_pago       number(16,2):=0;
  lv_result_WS            varchar2(5000):=null;
  lv_error                varchar2(5000):=null;
  lv_cta_origen           varchar2(100):=null;
  lv_cta_destino          varchar2(100):=null;
  lv_codigo_error          varchar2(5000):=null;
  ln_cont_fec_especial    number:=0;
  ln_tot_recaudo_por_cierre number:=0;
  ln_total                  number :=0;
  
BEGIN
 
    SELECT CUEN_NUMERO_CUENTA, CTA_CTE_DES 
    INTO lv_cta_origen, lv_cta_destino
    FROM mdt_pagoservicios.MDT_SRP_CUENTAS 
    WHERE ID_ENTIDAD = ln_codigo_ip;
    
    SELECT max(mtr.secuencia_pago)
    into ln_secuencia_pago
    FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
    WHERE TRUNC(FECHA_SRP) =  TRUNC(ln_fecha_actual)  
    AND ID_ENTIDAD = ln_codigo_ip;    

    begin
        MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS.P_CIERRE_CAJA_FECHA_ESPECIAL(ln_codigo_ip, to_char(ln_fecha_actual,'dd-MM-yyyy'), ln_tot_recaudo_por_cierre, lv_error);
        
    exception when others then
          pv_error:='Error al momento de realizar el cierre de fechas especiales : ' || sqlerrm;
          rollback;
          return;
        end;
    --IF ln_cont_fec_especial = 1 then      
    --    return;
    --end if;
     --Primero generamos el cierre
  begin
    MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS.P_CIERRE_RECAUDACION('GRABAR',--pv_accion              in varchar2,
                                             3,--pn_codigo_usuario      in number,
                                             1,--pn_codigo_empresa      in number,
                                             1,--pn_codigo_sucursal     in number,
                                             1,--pn_codigo_agencia      in number,
                                             'PROCESOS_AUTOMATICOS',--pv_codigo_maquina      in varchar2,
                                             ln_tot_recaudo_por_cierre,--ln_total_recaudacion,--pn_valor_total_recua   in number,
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
      MDT_PAGOSERVICIOS.pk_mdt_cierre_servicios.p_genera_transa_cisnergia_loja(1,--Pn_Codigo_Empresa     in number,
                                              1,--Pn_codigo_sucursal    in number,
                                              ln_tot_recaudo_por_cierre,--ln_total_recaudacion,--Pn_Valor_Transaccion  in number,
                                              'PROCESOS_AUTOMATICOS',--Pv_Host               in varchar2,
                                              lv_cta_origen,		-- cuenta origen
                                              lv_cta_destino,	-- cuenta destino
                                              3,--Pn_Codigo_Usuario,--     in number,
                                              ln_codigo_ip,--          in number,
                                              lv_error --Pv_codigoError        out varchar2
                                              );
      if lv_error is not null then
         pv_error:='Error al generar las transacciones: ' || lv_error;
      end if;
    exception when others then
      pv_error:='Exception: Generar transacciones: ' || sqlerrm;
    end;
    
      if pv_error is null then
        lv_result_WS:=F_SOAP_CIERRE_CISNERGIA_LOJA(ln_total_recaudacion, ln_secuencia_pago, ln_fecha_actual);
    
        select
        substr(lv_result_WS,
        INSTR(lv_result_WS,'MsgErr')+LENGTH('<sCodigoError>'),
        INSTR(lv_result_WS,'Respuesta')-(INSTR(lv_result_WS,'Respuesta')+LENGTH('Respuesta')))
        into lv_codigo_error
        from dual;
    
        if lv_codigo_error <> '0' then
          pv_error:='Error F_SOAP_CIERRE_CISNERGIA_LOJA: ' || lv_result_WS;
        end if;
      end if;
  
  end if;

  
  --En caso de existir algun error guardamos el error..
  
      --==llamamos a la funcion para realizar el cierre en la empresa CISNERGIA LOJA

  
  --Si existe algun error guardamos en auditoria-+
  
  if pv_error is not null then
    rollback;

    PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO_EMP_ELE_LOJA',--pv_codigo_opcion        in varchar2,
                                  'P_GENERA_CIERRE_EMP_ELE_LOJA',--pv_nombre_forma         in varchar2,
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
    return;
  end if;
 
   --Si no existe ningun error guardamos el cierre y la generacion de las transacciones.
  commit;


Exception when others then
  rollback;
  
   pv_error:='Error al generar cierre CISNERGIA_LOJA: ' || sqlerrm;

  PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO_EMP_ELE_LOJA',--pv_codigo_opcion        in varchar2,
                                'P_GENERA_CIERRE_EMP_ELE_LOJA',--pv_nombre_forma         in varchar2,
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
END P_GENERA_CIERRE_CISNERGIA_LOJA;