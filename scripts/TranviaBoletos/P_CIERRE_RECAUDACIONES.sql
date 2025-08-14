 -------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 31-OCTUBRE-2022
-- Cambios: Se agrega un nuevo procedimiento para realizar automaticamente los cierres de caja
-------------------------------------------------------------------------------

/*---------------------------------------------------------------------------------
*                         COOPCREA.P_CIERRE_RECAUDACIONES
*									DECLARACION				
*Agregar despues de P_GENERA_CIERRE_MMACAS el siguiete procedimiento
*---------------------------------------------------------------------------------*/		


 --=== 
  begin
    P_GENERA_CIERRE_TRANVIA(lv_error);
  exception when others then
    rollback;  
    PK_ACCESOS.P_GUARDA_AUDITORIA('CIERRE_AUTOMATICO',--pv_codigo_opcion        in varchar2,
                                'P_CIERRE_RECAUDACIONES',--pv_nombre_forma         in varchar2,
                                'ERROR REGISTRO CIERRE',--pv_descripcion_error    in varchar2,
                                'Error cierre TRANVIA: ' || lv_error,--pc_mensaje_error        in clob,
                                3,--pn_codigo_usuario       in number,
                                1,--pn_codigo_empresa       in number,
                                1,--pn_codigo_sucursal      in number,
                                1,--pn_codigo_agencia       in number,
                                'PROCESOS_AUTOMATICOS',--pv_nombre_maquina       in varchar2,
                                lv_error --                out varchar2
                                 );
    commit;
  end;
  --===								