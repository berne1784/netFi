create or replace  procedure  P_CIERRE_RECAU_EMP_ELEC(pv_error out varchar2)

is
lv_error                varchar2(5000);
ln_cont_fec_especial    number:=0;
begin
  --===
  begin--De acuerdo al correo que envia Raquel Adriana Pinos Crespo "Deshabilitar cierre autom?tico de EERCS" se comenta el proceso Fecha 06/12/2021
   P_GENERA_CIERRE_EMP_ELEC(lv_error);
  exception when others then
    rollback;
    PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO',--pv_codigo_opcion        in varchar2,
                                'P_CIERRE_RECAUDACIONES',--pv_nombre_forma         in varchar2,
                                'ERROR REGISTRO CIERRE',--pv_descripcion_error    in varchar2,
                                'Error cierre EMP. ELEC: ' || lv_error,--pc_mensaje_error        in clob,
                                3,--pn_codigo_usuario       in number,
                                1,--pn_codigo_empresa       in number,
                                1,--pn_codigo_sucursal      in number,
                                1,--pn_codigo_agencia       in number,
                                'PROCESOS_AUTOMATICOS',--pv_nombre_maquina       in varchar2,
                                lv_error --                out varchar2
                                 );
    commit;
  end;
  --====
  
  --====
  begin
   P_GENERA_CIERRE_EMP_ELEC_AZO(lv_error);
  exception when others then
    rollback;
    PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO',--pv_codigo_opcion        in varchar2,
                                'P_CIERRE_RECAUDACIONES',--pv_nombre_forma         in varchar2,
                                'ERROR REGISTRO CIERRE',--pv_descripcion_error    in varchar2,
                                'Error cierre EMP. ELEC. AZO.: ' || lv_error,--pc_mensaje_error        in clob,
                                3,--pn_codigo_usuario       in number,
                                1,--pn_codigo_empresa       in number,
                                1,--pn_codigo_sucursal      in number,
                                1,--pn_codigo_agencia       in number,
                                'PROCESOS_AUTOMATICOS',--pv_nombre_maquina       in varchar2,
                                lv_error --                out varchar2
                                 );
    commit;
  end;

  begin
   P_GENERA_CIERRE_ETAPA(sysdate, lv_error);
  exception when others then
    rollback;
    PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO',--pv_codigo_opcion        in varchar2,
                                'P_CIERRE_RECAUDACIONES',--pv_nombre_forma         in varchar2,
                                'ERROR REGISTRO CIERRE',--pv_descripcion_error    in varchar2,
                                'Error cierre ETAPA.: ' || lv_error,--pc_mensaje_error        in clob,
                                3,--pn_codigo_usuario       in number,
                                1,--pn_codigo_empresa       in number,
                                1,--pn_codigo_sucursal      in number,
                                1,--pn_codigo_agencia       in number,
                                'PROCESOS_AUTOMATICOS',--pv_nombre_maquina       in varchar2,
                                lv_error --                out varchar2
                                 );
    commit;
  end;
  
  
    begin
        select count(*)
        into ln_cont_fec_especial
        from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
        where trunc(fecha) =  trunc(sysdate) and rownum <=1;
        
        if ln_cont_fec_especial = 0 then --No existe registros en feriados y fines de semana
            P_GENERA_CIERRE_CISNERGIA_LOJA(sysdate, lv_error);
        end if;
        
  exception when others then
    rollback;
    PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO',--pv_codigo_opcion                            in varchar2,
                                'P_CIERRE_RECAUDACIONES',--pv_nombre_forma                          in varchar2,
                                'ERROR REGISTRO CIERRE',--pv_descripcion_error                      in varchar2,
                                'Error cierre EMP_ELE_LOJA.: ' || lv_error,--pc_mensaje_error       in clob,
                                3,--pn_codigo_usuario                                               in number,
                                1,--pn_codigo_empresa                                               in number,
                                1,--pn_codigo_sucursal                                              in number,
                                1,--pn_codigo_agencia                                               in number,
                                'PROCESOS_AUTOMATICOS',--pv_nombre_maquina                          in varchar2,
                                lv_error --                                                         out varchar2
                                 );
    commit;
  end;
 
 
exception when others then
  rollback;
  pv_error:='ERROR GENERAR CIERRE: ' || sqlerrm;
  PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO',--pv_codigo_opcion        in varchar2,
                                'P_CIERRE_RECAUDACIONES',--pv_nombre_forma         in varchar2,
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
end P_CIERRE_RECAU_EMP_ELEC;