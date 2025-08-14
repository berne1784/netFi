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