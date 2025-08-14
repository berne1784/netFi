--Modificado por: Bernardo Cuzco
--Fecha: 23-agosto-2022
--Descripción: Actualización de paquete por nuevos procedimientos.



CREATE OR REPLACE PACKAGE MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS
AS
TYPE ref_cursor IS REF CURSOR;
 --===========================================================================
 --===========================================================================
PROCEDURE P_GENERA_TRANSA_ETAPA(Pn_Codigo_Empresa     in number,
                                    Pn_codigo_sucursal    in number,
                                    Pn_Valor_Transaccion  in number,
                                    Pv_Host               in varchar2,
                                    pn_cta_origen		IN varchar2,
                                    pn_cta_destino		IN varchar2,
                                    Pn_Codigo_Usuario     in number,
                                    pn_codigo_ip           in number,
                                     pd_fecha_cierre   in date,
                                    Pv_codigoError        out varchar2);
 --===========================================================================
 --===========================================================================   
    PROCEDURE P_GENERA_TRANSA_MMACAS(Pn_Codigo_Empresa     in number,
                                    Pn_codigo_sucursal    in number,
                                    Pn_Valor_Transaccion  in number,
                                    Pv_Host               in varchar2,
                                    pn_cta_origen		IN varchar2,
                                    pn_cta_destino		IN varchar2,
                                    Pn_Codigo_Usuario     in number,
                                    pn_codigo_ip           in number,
                                    Pv_codigoError        out varchar2);

 --===========================================================================
 --===========================================================================     
          
PROCEDURE P_CIERRE_RECAUDACION(pv_accion              in varchar2,          
                                 pn_codigo_usuario      in number,
                                 pn_codigo_empresa      in number,
                                 pn_codigo_sucursal     in number,
                                 pn_codigo_agencia      in number,
                                 pv_codigo_maquina      in varchar2,
                                 pn_valor_total_recua   in number,
                                 pn_codigo_ip           in number,
                                 pd_fecha_cierre        in date,
                                 pv_error               out varchar2);

  --===========================================================================
  --===========================================================================
  
  PROCEDURE P_GENERA_TRANSA_CISNERGIA_LOJA(Pn_Codigo_Empresa     in number,
                                    Pn_codigo_sucursal    in number,
                                    Pn_Valor_Transaccion  in number,
                                    Pv_Host               in varchar2,
                                    pn_cta_origen		IN varchar2,
                                    pn_cta_destino		IN varchar2,
                                    Pn_Codigo_Usuario     in number,
                                    pn_codigo_ip           in number,
                                    Pv_codigoError        out varchar2);
 --===========================================================================
 --===========================================================================   
  
  PROCEDURE P_TOTAL_RECAUDACION(pn_entidad      in varchar2,
                                pn_fecha        in varchar2,
                                pv_total        out varchar2,
                                pv_error        out varchar2);
  --===========================================================================
  --===========================================================================  
                               
 PROCEDURE P_INFO_ENTIDADES_CIERRE( C_DATOS_ENT       out ref_cursor,
                                    pv_error      out  varchar2);
                               
 --=============================================================================    
 --=============================================================================  
 
 PROCEDURE P_INFO_ENTIDADES_ANULACION(  C_DATOS_ENT       out ref_cursor,
                                        pv_error      out  varchar2);
                               
                                
 --=============================================================================    
 --=============================================================================     
   
  PROCEDURE P_CIERRE_CAJA_FECHA_ESPECIAL(pn_entidad       in varchar2,
                                               pn_fecha        	in varchar2,
                                                pv_totalRecaudo  out number,
                                               pv_error         out varchar2                                                
                                               );
                                               

                                               
 --=============================================================================    
 --=============================================================================    
 
END PK_MDT_CIERRE_SERVICIOS;

CREATE OR REPLACE PACKAGE BODY MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS
AS
  --===========================================================================
   --Descripcion: Genera transacciones para recaudaciones de etapa, al realizar un cierre de caja
  --===========================================================================
 
     PROCEDURE P_GENERA_TRANSA_ETAPA(Pn_Codigo_Empresa     in number,
                                    Pn_codigo_sucursal    in number,
                                    Pn_Valor_Transaccion  in number,
                                    Pv_Host               in varchar2,
                                    pn_cta_origen		IN varchar2,
                                    pn_cta_destino		IN varchar2,
                                    Pn_Codigo_Usuario     in number,
                                    pn_codigo_ip          in number,
                                    pd_fecha_cierre   in date,
                                    Pv_codigoError        out varchar2)
    IS
      Lv_Identificacion        varchar2(30):=null;
      Ln_NumeroTrx_Origen      number:=0;
      Ln_NumeroTrx_Destino     number:=0; 
      Ln_Numero_Transferencia  number:=0;
      Lv_fecha_transaccion     varchar2(20):=null;
      Lv_Consep                varchar2(10):=null;
      Ln_NumeroTrx             number:=0;
      Lv_codigoError           varchar2(300):=null;
      ln_verifica_cierre       number:=0;
      lv_licitud               varchar2(100);
    BEGIN
       --Valida permisos
       COOPCREA.p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'SRP_RECAU_ETAPA', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   Pv_codigoError);
       if Pv_codigoError is not null then 
          return;
       end if;
       --fin validacion permisos
        
       
        BEGIN
          select count(*)
          into ln_verifica_cierre 
          from COOPCREA.CAPTA_CIERRE_RECAUDACION_IP
          where trunc(fecha_sistema_cierre) = trunc(pd_fecha_cierre)
          and estado = 'C'
          and codigo_ip = pn_codigo_ip;
        exception when others then
          Pv_codigoError := 'Error al momento de verificar le cierre.' || sqlerrm;
          return;
        end;    
        if ln_verifica_cierre <> 1 then
          Pv_codigoError := ('No se encuentra realizado el cierre. Debe ejecutar el cierre de caja antes de realizar la Generacion de Transacciones..');
          return;
        end if;
        
        --realizo primero la transferencia de la cuenta de recaudacion (transitoria) 
        --a la cuenta consolidada
        select mcli_numero_id 
        into Lv_Identificacion 
        from COOPCREA.socios
        where codigo_socio=264908;
        begin
        COOPCREA.PK_TRANSACCIONES.P_GRABAR_TRANSFERENCIA ( Pn_Codigo_Empresa,
                                                  1,--Pn_Codigo_moneda
                                                  1,--Pn_Tipo_cliente
                                                  Pn_codigo_sucursal,
                                                  1,--Pn_codigo_Agencia
                                                  10,--Pn_Codigo_Producto_Origen
                                                  2,--Pn_Codigo_Transaccion_Origen (retiro)
                                                  1,--Pn_Codigo_Concepto_Origen
                                                  pn_cta_origen,--Pn_Cuen_Numero_Cuenta_Origen
                                                  '.',--Pn_Cuen_Numero_Libreta_Origen
                                                  10,--Pn_Codigo_Producto_Dest
                                                  1,--Pn_Codigo_Transaccion_Dest(deposito)
                                                  2,--Pn_Codigo_Concepto_Dest
                                                  pn_cta_destino,--Pn_Cuen_Numero_Cuenta_Dest
                                                  '.',--Pn_Cuen_Numero_Libreta_Dest
                                                  Lv_Identificacion,
                                                  Lv_Identificacion,
                                                  'RECAUDACION-'||trunc(pd_fecha_cierre),--Pv_Numero_Comprobante
                                                  Pn_Valor_Transaccion,
                                                  'TRANSFERENCIA DE LA RECAUDACION ETAPA CON FECHA '||TRUNC(pd_fecha_cierre),--OBS
                                                  Pv_Host,
                                                  Pn_Codigo_Usuario,
                                                  Ln_NumeroTrx_Origen,
                                                  Ln_NumeroTrx_Destino,
                                                  Ln_Numero_Transferencia,
                                                  Lv_codigoError,
                                                  lv_licitud);
        if Lv_codigoError is not null then
          Pv_codigoError:=Lv_codigoError;
          rollback;
          return;
        end if;  
        exception when others then
          Pv_codigoError:='Error al momento de realizar la transferencia : ' || sqlerrm;
          rollback;
          return;
        end;
        --GENERO LA N/D DE LA CUENTA CONSOLIDADA
        COOPCREA.PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN ( Pn_Codigo_Empresa,
                                                  1,--Pn_Codigo_moneda
                                                  1,--Pn_Tipo_cliente
                                                  Pn_codigo_sucursal,
                                                  1,--Pn_codigo_Agencia
                                                  10,--Pn_Codigo_Producto
                                                  4,--Pn_Codigo_Transaccion
                                                  1,--Pn_Codigo_Concepto
                                                  null,--Pv_Cuenta_Bancos,
                                                  pn_cta_destino,--Pn_Cuen_Numero_Cuenta
                                                  Lv_Identificacion,
                                                  Ln_Numero_Transferencia,--Pv_Numero_Comprobante
                                                  Pn_Valor_Transaccion,
                                                  0,--Pn_ValorCheque
                                                  'SRP DE LA RECAUDACION ETAPA CON FECHA '||TRUNC(pd_fecha_cierre)||' TRANF.#'||Ln_Numero_Transferencia,
                                                  Pv_Host,
                                                  Pn_Codigo_Usuario,
                                                  '.',--Pv_ced_realiza_transa
                                                  '.',--Pv_nomb_realiza_transa
                                                  null, --cuenta contable que mod. en transa
                                                  Lv_fecha_transaccion,
                                                  Lv_Consep,
                                                  Ln_NumeroTrx,
                                                  Lv_codigoError);
        if Lv_codigoError is not null then
          Pv_codigoError:=Lv_codigoError;
          return;
        end if;
    END P_GENERA_TRANSA_ETAPA;      

  --===========================================================================
  --Descripcion: Genera transacciones para recaudaciones de municipio de macas, al realizar un cierre de caja
  --===========================================================================
   
    PROCEDURE P_GENERA_TRANSA_MMACAS(Pn_Codigo_Empresa     in number,
                                    Pn_codigo_sucursal    in number,
                                    Pn_Valor_Transaccion  in number,
                                    Pv_Host               in varchar2,
                                    pn_cta_origen		IN varchar2,
                                    pn_cta_destino		IN varchar2,
                                    Pn_Codigo_Usuario     in number,
                                    pn_codigo_ip          in number,
                                    Pv_codigoError        out varchar2)
    IS
      Lv_Identificacion        varchar2(30):=null;
      Ln_NumeroTrx_Origen      number:=0;
      Ln_NumeroTrx_Destino     number:=0; 
      Ln_Numero_Transferencia  number:=0;
      Lv_fecha_transaccion     varchar2(20):=null;
      Lv_Consep                varchar2(10):=null;
      Ln_NumeroTrx             number:=0;
      Lv_codigoError           varchar2(300):=null;
      ln_verifica_cierre       number:=0;
      lv_licitud               varchar2(100);
    BEGIN
       --Valida permisos
       COOPCREA.p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'SRP_RECAU_MUNI_MACAS', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   Pv_codigoError);
       if Pv_codigoError is not null then 
          return;
       end if;
       --fin validacion permisos
       
       
        BEGIN
          select count(*)
          into ln_verifica_cierre 
          from COOPCREA.CAPTA_CIERRE_RECAUDACION_IP
          where trunc(fecha_sistema_cierre) = trunc(sysdate-43)
          and estado = 'C'
          and codigo_ip = pn_codigo_ip;
        exception when others then
          Pv_codigoError := 'Error al momento de verificar le cierre.' || sqlerrm;
          return;
        end;    
        if ln_verifica_cierre <> 1 then
          Pv_codigoError := ('No se encuentra realizado el cierre. Debe ejecutar el cierre de caja antes de realizar la Generacion de Transacciones..');
          return;
        end if;
        
        --realizo primero la transferencia de la cuenta de recaudacion (transitoria) 
        --a la cuenta consolidada
        select mcli_numero_id 
        into Lv_Identificacion 
        from COOPCREA.socios
        where codigo_socio=31116;
        begin
        COOPCREA.PK_TRANSACCIONES.P_GRABAR_TRANSFERENCIA ( Pn_Codigo_Empresa,
                                                  1,--Pn_Codigo_moneda
                                                  1,--Pn_Tipo_cliente
                                                  Pn_codigo_sucursal,
                                                  1,--Pn_codigo_Agencia
                                                  10,--Pn_Codigo_Producto_Origen
                                                  2,--Pn_Codigo_Transaccion_Origen (retiro)
                                                  1,--Pn_Codigo_Concepto_Origen
                                                  pn_cta_origen,--Pn_Cuen_Numero_Cuenta_Origen
                                                  '.',--Pn_Cuen_Numero_Libreta_Origen
                                                  10,--Pn_Codigo_Producto_Dest
                                                  1,--Pn_Codigo_Transaccion_Dest(deposito)
                                                  2,--Pn_Codigo_Concepto_Dest
                                                  pn_cta_destino,--Pn_Cuen_Numero_Cuenta_Dest
                                                  '.',--Pn_Cuen_Numero_Libreta_Dest
                                                  Lv_Identificacion,
                                                  Lv_Identificacion,
                                                  'RECAUDACION-'||trunc(sysdate),--Pv_Numero_Comprobante
                                                  Pn_Valor_Transaccion,
                                                  'TRANSFERENCIA DE LA RECAUDACION GAD MACAS CON FECHA '||TRUNC(SYSDATE),--OBS
                                                  Pv_Host,
                                                  Pn_Codigo_Usuario,
                                                  Ln_NumeroTrx_Origen,
                                                  Ln_NumeroTrx_Destino,
                                                  Ln_Numero_Transferencia,
                                                  Lv_codigoError,
                                                  lv_licitud);
        if Lv_codigoError is not null then
          Pv_codigoError:=Lv_codigoError;
          rollback;
          return;
        end if;  
        exception when others then
          Pv_codigoError:='Error al momento de realizar la transferencia : ' || sqlerrm;
          rollback;
          return;
        end;
        --GENERO LA N/D DE LA CUENTA CONSOLIDADA
        COOPCREA.PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN ( Pn_Codigo_Empresa,
                                                  1,--Pn_Codigo_moneda
                                                  1,--Pn_Tipo_cliente
                                                  Pn_codigo_sucursal,
                                                  1,--Pn_codigo_Agencia
                                                  10,--Pn_Codigo_Producto
                                                  4,--Pn_Codigo_Transaccion
                                                  1,--Pn_Codigo_Concepto
                                                  null,--Pv_Cuenta_Bancos,
                                                  pn_cta_destino,--Pn_Cuen_Numero_Cuenta
                                                  Lv_Identificacion,
                                                  Ln_Numero_Transferencia,--Pv_Numero_Comprobante
                                                  Pn_Valor_Transaccion,
                                                  0,--Pn_ValorCheque
                                                  'SRP DE LA RECAUDACION GAD MACAS CON FECHA '||TRUNC(SYSDATE)||' TRANF.#'||Ln_Numero_Transferencia,
                                                  Pv_Host,
                                                  Pn_Codigo_Usuario,
                                                  '.',--Pv_ced_realiza_transa
                                                  '.',--Pv_nomb_realiza_transa
                                                  null, --cuenta contable que mod. en transa
                                                  Lv_fecha_transaccion,
                                                  Lv_Consep,
                                                  Ln_NumeroTrx,
                                                  Lv_codigoError);
        if Lv_codigoError is not null then
          Pv_codigoError:=Lv_codigoError;
          return;
        end if;
    END P_GENERA_TRANSA_MMACAS;      

  --===========================================================================
  --Descripcion: Genera cierres de recaudaciones para cada una de las entidades parametrizadas
  --===========================================================================
  PROCEDURE P_CIERRE_RECAUDACION(pv_accion              in varchar2,          
                                 pn_codigo_usuario      in number,
                                 pn_codigo_empresa      in number,
                                 pn_codigo_sucursal     in number,
                                 pn_codigo_agencia      in number,
                                 pv_codigo_maquina      in varchar2,
                                 pn_valor_total_recua   in number,
                                 pn_codigo_ip           in number,
                                 pd_fecha_cierre        in date,
                                 pv_error               out varchar2)
                                   
  IS
    ln_codigo_cierre       number:=0;
    ln_verifica_cierre     number:=0;
    ln_verifica_generacion number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        select  nvl(max(codigo_cierre),0) + 1
        into ln_codigo_cierre
        from coopcrea.CAPTA_CIERRE_RECAUDACION_IP;
        
        select count(*)
        into ln_verifica_cierre 
        from coopcrea.CAPTA_CIERRE_RECAUDACION_IP
        where trunc(fecha_sistema_cierre) = trunc(pd_fecha_cierre)
        and estado = 'C'
        and codigo_ip = pn_codigo_ip;
        
        if ln_verifica_cierre > 0 then
          pv_error:='Ya se relizo el cierre de caja.';
          return;
        end if;
        
        insert into coopcrea.CAPTA_CIERRE_RECAUDACION_IP 
               values (ln_codigo_cierre,--           NUMBER,
                       pn_codigo_usuario,--          NUMBER(5),
                       pn_codigo_empresa,--          NUMBER(4),
                       pn_codigo_sucursal,--         NUMBER(4),
                       pn_codigo_agencia,--          NUMBER(4),
                       pv_codigo_maquina,--          VARCHAR2(100),
                       pn_valor_total_recua,--       NUMBER(16,2),
                       pd_fecha_cierre,
                       --case when pn_codigo_usuario = 3 then sysdate else pd_fecha_cierre end,--fecha_sistema_cierre    DATE,
                       'C',--estado                  VARCHAR2(1),
                       NULL,--codigo_usuario_elimina  NUMBER(5),
                       NULL,--codigo_sucursal_elimina NUMBER(4),
                       NULL,--codigo_agencia_elimina  NUMBER(4),
                       NULL,--codigo_maquina_elimina  VARCHAR2(100),
                       NULL,--valor_total_elmina      NUMBER(16,2),
                       NULL, --fecha_sistema_elimina   DATE
                       pn_codigo_ip
                       );
      exception when others then
        pv_error:='Error al momento de guardar el cierre de caja' || sqlerrm;
        return;
      end;          
     end if;
     
     if pv_accion = 'ELIMINAR' then
      begin
        BEGIN
          select count(*)
          into ln_verifica_generacion 
          from coopcrea.CAPTA_CIERRE_RECAUDACION_IP
          where trunc(fecha_sistema_cierre) = trunc(pd_fecha_cierre)
          and estado = 'G'
          and codigo_ip = pn_codigo_ip;
        exception when others then
          pv_error := 'Error al momento de verificar le cierre.' || sqlerrm;
          return;
        end;
        
        if ln_verifica_generacion <> 0 then
          pv_error := ('No se puede eliminar el cierre por que se realizo el proceso de generacion de transacciones.');
          return;
        end if;
        
        
        begin
          select codigo_cierre
          into ln_codigo_cierre 
          from coopcrea.CAPTA_CIERRE_RECAUDACION_IP
          where trunc(fecha_sistema_cierre) = trunc(pd_fecha_cierre)
          and estado = 'C'
          and codigo_ip = pn_codigo_ip;
        exception when no_data_found then
          ln_codigo_cierre:=-1;
        end;
        
        /*if ln_codigo_cierre= -1 then
          select codigo_cierre
          into ln_codigo_cierre 
          from CAPTA_CIERRE_RECAUDACION_IP
          where trunc(fecha_sistema_cierre) = trunc(pd_fecha_cierre)
          and codigo_ip = pn_codigo_ip;
        end if;
        
        if ln_codigo_cierre <= 0 then
          pv_error:='No existe ningun cierre de caja.';
          return;
        end if;*/
        
        update coopcrea.CAPTA_CIERRE_RECAUDACION_IP
        set estado = 'E',--                  VARCHAR2(1),
           codigo_usuario_elimina = pn_codigo_usuario,--  NUMBER(5),
           codigo_sucursal_elimina = pn_codigo_sucursal,-- NUMBER(4),
           codigo_agencia_elimina = pn_codigo_agencia,--  NUMBER(4),
           codigo_maquina_elimina = pv_codigo_maquina,--  VARCHAR2(100),
           valor_total_elmina = pn_valor_total_recua,--      NUMBER(16,2),
           fecha_sistema_elimina = sysdate --   DATE
        where codigo_cierre = ln_codigo_cierre
        and codigo_ip = pn_codigo_ip;
      exception when others then
        pv_error:='Error al momento de eliminar el cierre de caja' || sqlerrm;
        return;
      end;          
     end if;     
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de guardar la informacion del pago' || sqlerrm;
  END P_CIERRE_RECAUDACION;
  
  --===========================================================================
  --Descripcion: Genera trransacciones de recaudaciones para la empresa electrica de loja
  --===========================================================================  
  PROCEDURE P_GENERA_TRANSA_CISNERGIA_LOJA(Pn_Codigo_Empresa     in number,
                                    Pn_codigo_sucursal    in number,
                                    Pn_Valor_Transaccion  in number,
                                    Pv_Host               in varchar2,
                                    pn_cta_origen		IN varchar2,
                                    pn_cta_destino		IN varchar2,
                                    Pn_Codigo_Usuario     in number,
                                    pn_codigo_ip          in number,
                                    Pv_codigoError        out varchar2)
    IS
      Lv_Identificacion        varchar2(30):=null;
      Ln_NumeroTrx_Origen      number:=0;
      Ln_NumeroTrx_Destino     number:=0; 
      Ln_Numero_Transferencia  number:=0;
      Lv_fecha_transaccion     varchar2(20):=null;
      Lv_Consep                varchar2(10):=null;
      Ln_NumeroTrx             number:=0;
      Lv_codigoError           varchar2(300):=null;
      ln_verifica_cierre       number:=0;
      lv_licitud               varchar2(100);
    BEGIN
       --Valida permisos
       COOPCREA.p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'RP_RECAU_ELECTRICA_SUR_LOJA', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   Pv_codigoError);
       if Pv_codigoError is not null then 
          return;
       end if;
       --fin validacion permisos
       
       
        BEGIN
          select count(*)
          into ln_verifica_cierre 
          from COOPCREA.CAPTA_CIERRE_RECAUDACION_IP
          where trunc(fecha_sistema_cierre) >= trunc(sysdate)
          and estado = 'C'
          and codigo_ip = pn_codigo_ip;
        exception when others then
          Pv_codigoError := 'Error al momento de verificar le cierre.' || sqlerrm;
          return;
        end;    
        if ln_verifica_cierre <> 1 then
          Pv_codigoError := ('No se encuentra realizado el cierre. Debe ejecutar el cierre de caja antes de realizar la Generacion de Transacciones..');
          return;
        end if;
        
        --realizo primero la transferencia de la cuenta de recaudacion (transitoria) 
        --a la cuenta consolidada
        select mcli_numero_id 
        into Lv_Identificacion 
        from COOPCREA.socios        
        where codigo_socio=265362;  
        begin                       
        COOPCREA.PK_TRANSACCIONES.P_GRABAR_TRANSFERENCIA ( Pn_Codigo_Empresa,
                                                  1,--Pn_Codigo_moneda
                                                  1,--Pn_Tipo_cliente
                                                  Pn_codigo_sucursal,
                                                  1,--Pn_codigo_Agencia
                                                  10,--Pn_Codigo_Producto_Origen
                                                  2,--Pn_Codigo_Transaccion_Origen (retiro)
                                                  1,--Pn_Codigo_Concepto_Origen
                                                  pn_cta_origen,--Pn_Cuen_Numero_Cuenta_Origen
                                                  '.',--Pn_Cuen_Numero_Libreta_Origen
                                                  10,--Pn_Codigo_Producto_Dest
                                                  1,--Pn_Codigo_Transaccion_Dest(deposito)
                                                  2,--Pn_Codigo_Concepto_Dest
                                                  pn_cta_destino,--Pn_Cuen_Numero_Cuenta_Dest
                                                  '.',--Pn_Cuen_Numero_Libreta_Dest
                                                  Lv_Identificacion,
                                                  Lv_Identificacion,
                                                  'RECAUDACION-'||trunc(sysdate),--Pv_Numero_Comprobante
                                                  Pn_Valor_Transaccion,
                                                  'TRANSF DE LA RECAU_ELECTRICA_SUR_LOJA CON FECHA '||TRUNC(SYSDATE),--OBS
                                                  Pv_Host,
                                                  Pn_Codigo_Usuario,
                                                  Ln_NumeroTrx_Origen,
                                                  Ln_NumeroTrx_Destino,
                                                  Ln_Numero_Transferencia,
                                                  Lv_codigoError,
                                                  lv_licitud);
        if Lv_codigoError is not null then
          Pv_codigoError:=Lv_codigoError;
          rollback;
          return;
        end if;  
        exception when others then
          Pv_codigoError:='Error al momento de realizar la transferencia : ' || sqlerrm;
          rollback;
          return;
        end;
        --GENERO LA N/D DE LA CUENTA CONSOLIDADA
        COOPCREA.PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN ( Pn_Codigo_Empresa,
                                                  1,--Pn_Codigo_moneda
                                                  1,--Pn_Tipo_cliente
                                                  Pn_codigo_sucursal,
                                                  1,--Pn_codigo_Agencia
                                                  10,--Pn_Codigo_Producto
                                                  4,--Pn_Codigo_Transaccion
                                                  1,--Pn_Codigo_Concepto
                                                  null,--Pv_Cuenta_Bancos,
                                                  pn_cta_destino,--Pn_Cuen_Numero_Cuenta
                                                  Lv_Identificacion,
                                                  Ln_Numero_Transferencia,--Pv_Numero_Comprobante
                                                  Pn_Valor_Transaccion,
                                                  0,--Pn_ValorCheque
                                                  'SRP DE LA RECAUDACION RECAU_ELECTRICA_SUR_LOJA CON FECHA '||TRUNC(SYSDATE)||' TRANF.#'||Ln_Numero_Transferencia,
                                                  Pv_Host,
                                                  Pn_Codigo_Usuario,
                                                  '.',--Pv_ced_realiza_transa
                                                  '.',--Pv_nomb_realiza_transa
                                                  null, --cuenta contable que mod. en transa
                                                  Lv_fecha_transaccion,
                                                  Lv_Consep,
                                                  Ln_NumeroTrx,
                                                  Lv_codigoError);
        if Lv_codigoError is not null then
          Pv_codigoError:=Lv_codigoError;
          return;
        end if;
    END P_GENERA_TRANSA_CISNERGIA_LOJA;      

  --===========================================================================
  --Descripcion: Obtiene el total de recaudaciones considerando la hora de cierre parametrizada en la tabla de MDT_CONCILIACION_RECAUDACION, llamado desde el menu de financiero
  --===========================================================================
  
    PROCEDURE P_TOTAL_RECAUDACION(pn_entidad      in varchar2,
                                pn_fecha        in varchar2,
                                 pv_total        out varchar2,
                                pv_error        out varchar2                                                
                                )
    IS
        ln_total_recaudado  varchar2(100):=null;
        fecha date:=to_date(pn_fecha,'dd/MM/yyyy');        
    begin
        
       --OPEN c_total for 
        /*SELECT nvl(sum(mtr.TOTAL_RUBROS),0) as total into ln_total_recaudado
        FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
        WHERE TRUNC(mtr.FECHA_SRP) =  TRUNC(fecha)
        AND mtr.estado not in ('R')
        AND mtr.ID_ENTIDAD = pn_entidad;
       */
      
        MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS.P_CIERRE_CAJA_FECHA_ESPECIAL(pn_entidad, pn_fecha, ln_total_recaudado, pv_error);
        
   
        pv_total := to_char(ln_total_recaudado);
     EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm;     
    END P_TOTAL_RECAUDACION;

    --===========================================================================
    --Descripcion: Metodo que obtiene las entidades que realicen cajas automaticas
  --===========================================================================
   
   PROCEDURE P_INFO_ENTIDADES_CIERRE( C_DATOS_ENT       out ref_cursor,
                                			pv_error      out  varchar2)
  IS 
  BEGIN
      OPEN C_DATOS_ENT FOR
      SELECT *
        FROM MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD 
      WHERE CIERRE_CAJA_M = 1;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm;
  END P_INFO_ENTIDADES_CIERRE;
 
  --=============================================================================
  --Descripcion: Metodo que obtiene las entidades que realicen anulaciones de caja
 --=============================================================================   
 
    PROCEDURE P_INFO_ENTIDADES_ANULACION( C_DATOS_ENT       out ref_cursor,
                                			pv_error      out  varchar2)
  IS 
  BEGIN
      OPEN C_DATOS_ENT FOR
      SELECT *
        FROM MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD 
      WHERE ANULACION_CAJA = 1;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm;
  END P_INFO_ENTIDADES_ANULACION;
    
    --===========================================================================
    --Descripcion: Metodo que obtiene lo totalizado de recaudaciones para los cierres y anulaciones de caja, considerando la hora de cierre y fechas fines de sabado y feriados
  --===========================================================================
  
  PROCEDURE P_CIERRE_CAJA_FECHA_ESPECIAL(pn_entidad       in varchar2,
                                               pn_fecha        	in varchar2,
                                               pv_totalRecaudo  out number,
                                               pv_error         out varchar2                                                
                                               )  
IS	
    fechaingreso 			date := to_date(pn_fecha,'dd/MM/yyyy');
 	secuencia 				varchar2(9):='';
    lv_estado 				varchar2(5);
    fechaEspecial 			varchar2(50):= '';
    ln_verifica_fecha       number:=0;
    ln_reg_fecha_laboral    number:=0;
    ln_aux_entidad          varchar2(5):='';
    ln_query_hora_cierre    varchar2(500):='';
    
  BEGIN
        if pn_entidad=101 then
            ln_query_hora_cierre := '(select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where tipo_registro=02 and cr.id_entidad='||to_number(pn_entidad)||')';
        else
            ln_query_hora_cierre := '(select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad='||to_number(pn_entidad)||')';
        end if;
  
	   BEGIN
          select count(*)
          into ln_verifica_fecha
          from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
         WHERE FECHA  = to_date(pn_fecha,'dd/MM/yyyy');
        exception when others then
          pv_error := 'Error al momento de verificar fecha.' || sqlerrm;
          return;
        end;    
        if ln_verifica_fecha <> 0 then
          pv_error := ('El día seleccionado no se puede generar datos para conciliación. Verificar la siguiente fecha laborable');
          return;
       end if;  
       
      delete FROM MDT_PAGOSERVICIOS.MDT_RECAUDACION_FINSEMANA_FERIADO where CODIGO_IP=pn_entidad;
        BEGIN
          select nvl(count(*),0)
          into ln_reg_fecha_laboral
          from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
         WHERE FECHA_LABORAL  = to_date(pn_fecha,'dd/MM/yyyy');
        exception when others then
          pv_error := 'Error al momento de verificar fecha laboral.' || sqlerrm;
          return;
        end;
        
               if pn_entidad = '102' then
            delete FROM MDT_PAGOSERVICIOS.MDT_RECAUDACION_FINSEMANA_FERIADO where CODIGO_IP=pn_entidad;
            BEGIN
              select nvl(count(*),0)
              into ln_reg_fecha_laboral
              from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
             WHERE FECHA_LABORAL  = to_date(pn_fecha,'dd/MM/yyyy');
            exception when others then
              pv_error := 'Error al momento de verificar fecha laboral.' || sqlerrm;
              return;
            end;    
            
            if ln_reg_fecha_laboral = 0  then
            --Para el caso de fechas normales que no se encuentren contemplados en la tabla de de fechas especiales. 
                DBMS_OUTPUT.PUT_LINE('----fechaingreso----');
                FOR rant IN (                
                    select nvl(sum(mtr.TOTAL_RUBROS),0) aS ln_total_recaudacion--, to_char(mtr.fecha_registro,'dd-MM-yyyy HH24:mi:ss') as diahora
                    FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
                    where mtr.estado not in ('R') and mtr.id_entidad=pn_entidad 
                    and trunc(mtr.fecha_registro) = fechaingreso
                    and to_char(mtr.fecha_registro,'HH24:MI') <= (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad )
                    --group by mtr.fecha_registro
                    union
                    select nvl(sum(mtr.TOTAL_RUBROS),0) aS ln_total_recaudacion--, to_char(mtr.fecha_registro,'dd-MM-yyyy HH24:mi:ss') as diahora
                    FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
                    where mtr.estado not in ('R') and mtr.id_entidad=pn_entidad
                    and trunc(mtr.fecha_registro) = fechaingreso-1
                    and to_char(mtr.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad )
                    --group by mtr.fecha_registro
                    )
                    LOOP 
                    --DBMS_OUTPUT.PUT_LINE('DIAANTERIOR: '||rant.secu||'----'||rant.fechaRegistro);
                        INSERT INTO MDT_PAGOSERVICIOS.MDT_RECAUDACION_FINSEMANA_FERIADO values (rant.ln_total_recaudacion, pn_entidad, pn_fecha);
                                 
                    END LOOP;
                    commit;
                        SELECT nvl(sum(total_rubros),0) into pv_totalRecaudo
                        FROM MDT_PAGOSERVICIOS.MDT_RECAUDACION_FINSEMANA_FERIADO
                        where codigo_ip=pn_entidad;
                    return;
           ELSE 
        
             --Realiza la busqueda de las fechas especiales, tanto como feriados como sabados y domingos.    
              FOR FEC IN (
                    select fsf.fecha AS fecha, fsf.fecha_laboral as laboral from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fsf 
                    where trunc(fsf.fecha_laboral) = fechaingreso
                    
              )
              LOOP
                DBMS_OUTPUT.PUT_LINE(FEC.FECHA||'-----'||FEC.laboral);
               --Recorre los dias especiales fecha, que integran la fecha contable o laboral.
                FOR reg IN (
                
                    select nvl(sum(mtr.TOTAL_RUBROS),0) aS ln_total_recaudacion--, to_char(mtr.fecha_registro,'dd-MM-yyyy HH24:mi:ss') as diahora
                    FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
                    where mtr.estado not in ('R') and mtr.id_entidad=pn_entidad 
                    and trunc(mtr.fecha_registro) = FEC.fecha
                    --group by mtr.fecha_registro
                    )
                    LOOP 
                    --DBMS_OUTPUT.PUT_LINE(reg.secu||'----'||reg.fechaRegistro);
                         INSERT INTO MDT_PAGOSERVICIOS.MDT_RECAUDACION_FINSEMANA_FERIADO values (reg.ln_total_recaudacion, pn_entidad, pn_fecha);
                    END LOOP;
                    
                     DBMS_OUTPUT.PUT_LINE('----');                 
            END LOOP;
            
            --Recorre los comprobantes que  integran la fecha contable o laboral
             FOR FECLAB IN (
                    select fsf.fecha_laboral as laboral from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fsf 
                    where trunc(fsf.fecha_laboral) = fechaingreso and rownum <=1
                    
              )LOOP
                     FOR reglab IN (                     
                        select nvl(sum(mtr.TOTAL_RUBROS),0) aS ln_total_recaudacion--, to_char(mtr.fecha_registro,'dd-MM-yyyy HH24:mi:ss') as diahora
                        FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
                        where mtr.estado not in ('R') and mtr.id_entidad=pn_entidad 
                        and trunc(mtr.fecha_registro) = FECLAB.laboral
                        and to_char(mtr.fecha_registro,'HH24:MI') <= (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad )
                        --group by mtr.fecha_registro
                    )
                    LOOP 
                    --DBMS_OUTPUT.PUT_LINE(reglab.secu||'----'||reglab.fechaRegistro);
                         INSERT INTO MDT_PAGOSERVICIOS.MDT_RECAUDACION_FINSEMANA_FERIADO values (reglab.ln_total_recaudacion, pn_entidad, pn_fecha);
                    END LOOP;                
                END LOOP;
              
            
            --Recorre el dia anterior del primer dia especial, para pagos posteriores a la hora del cierre de corte
            FOR ant01 IN (
                    select min(fant.fecha-1) AS fecha from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fant 
                    where trunc(fant.fecha_laboral) = fechaingreso
                    
                )
                loop
                DBMS_OUTPUT.PUT_LINE('DiaAnterior: '||'----'||ant01.fecha);
                FOR rant IN (                
                        select nvl(sum(mtr.TOTAL_RUBROS),0) aS ln_total_recaudacion--, to_char(mtr.fecha_registro,'dd-MM-yyyy HH24:mi:ss') as diahora
                        FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
                        where mtr.estado not in ('R') and mtr.id_entidad=pn_entidad 
                        and trunc(mtr.fecha_registro) = ant01.fecha
                        and to_char(mtr.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad)
                        --group by mtr.fecha_registro
                    )
                    LOOP 
                    --DBMS_OUTPUT.PUT_LINE('DIAANTERIOR: '||rant.secu||'----'||rant.fechaRegistro);
                        INSERT INTO MDT_PAGOSERVICIOS.MDT_RECAUDACION_FINSEMANA_FERIADO values (rant.ln_total_recaudacion, pn_entidad, pn_fecha);
                                
                    END LOOP;
                    
                end loop;
                COMMIT;                
                  SELECT nvl(sum(total_rubros),0) into pv_totalRecaudo
                  FROM MDT_PAGOSERVICIOS.MDT_RECAUDACION_FINSEMANA_FERIADO
                  where codigo_ip=pn_entidad;
                return;
                      
            end if;
       end if;       
        
    EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm; 
    
    
  END P_CIERRE_CAJA_FECHA_ESPECIAL;
   
 
   --=============================================================================
 --=============================================================================
 

  
END PK_MDT_CIERRE_SERVICIOS;
