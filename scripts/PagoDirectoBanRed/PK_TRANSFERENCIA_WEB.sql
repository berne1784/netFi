--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 20-JULIO-2022
-- Descripcion: Se modifica un procedumiento 
--------------------------------------------------------------------------------


--===========================================================================================================================
--
-- CUERPO PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS
-- Modificar el procedimiento P_TRAMAS_TRANSFERENCIAS las siguientes lineas en el cuerpo 
--===========================================================================================================================

  PROCEDURE P_TRAMAS_TRANSFERENCIAS ( Pv_cuenumerocuentaorigen     in varchar2,
                                      Pv_cuenumerocuentadestino    in varchar2, 
                                      Pv_tranplataforma            in varchar2,
                                      Pd_tranfecha                 in date, 
                                      Pv_trandispositivo           in varchar2,
                                      Pv_tranreferencia            in varchar2,
                                      Pv_tranobservaciones         in varchar2,
                                      Pv_transubtipo               in varchar2, 
                                      Pv_serid                     in varchar2,
                                      Pv_sernombre                 in varchar2, 
                                      Pn_tranvalor                 in number, 
                                      Pv_estadotransaccion         in varchar2, 
                                      Pn_trannumeromovimiento      in number,
                                      Pv_tranmensaje               in varchar2,
                                      Pn_errorcodigo               in number,
                                      Pv_errortipo                 in varchar2,
                                      Pv_errordescripcion          in varchar2,
                                      Pv_cliIdentificacionOrigen   in varchar2,
                                      Pv_cliIdentificacionDestino  in varchar2,
                                      Pv_cliNombreCompletoDestino  in varchar2,
                                      Pv_codigoInsFinanciera       in varchar2,
                                      Pv_codigoTipoCuenta          in varchar2,
                                      Pv_cliCodigoCore             in varchar2,
                                      Pn_codigoMovimiento          in number,
                                      Pv_In_Out                    in varchar2,
                                      Pv_Tipo_Transf               in varchar2,
                                      Pv_error                     out varchar2)
  IS
    ln_codigo_producto     number:=0; 
    ln_numero_cuenta       number:=0; 
    ln_codigo_movimiento   number:=0; 
    ln_codigo_socio        number:=0;
    Ln_codigo_mov_origen   number:=0;
    ln_codigo_mov_destino  number:=0;
    lv_tipo_transaccion    varchar2(50):=null;
    Lv_fechaActual         varchar2(20):=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
    Lv_FechaMaxTransa      varchar2(20):=null;
    Lv_Accion              varchar2(20):=null;
  BEGIN
    --=========================
    --=========================
    --01/09/2020 Patricio Villalta
    --verifico si existe la trama de entrada para q no deje realizar nuevamente la transferencia sino q lo hace depues de 70 segundos
    select MAX(FECHA_SISTEMA) into Lv_FechaMaxTransa from capta_tramas_transfer_in_out
    where cuenumerocuentaorigen=trim(Pv_cuenumerocuentaorigen)
    and cliidentificaciondestino=trim(Pv_cliIdentificacionDestino)
    and trunc(tranfecha)=trunc(sysdate)
    and tranvalor=Pn_tranvalor
    and upper(tipo_transferencia)=upper('TRANSFERENCIASPI');
    
    if Lv_FechaMaxTransa is null then
      Lv_FechaMaxTransa:=trunc(sysdate);
    end if;     
    
    select case when to_date(Lv_fechaActual,'dd/mm/yyyy HH24:MI:SS') >= to_date(Lv_FechaMaxTransa,'dd/mm/yyyy HH24:MI:SS') + 70 / 86400 then 
             'APROBADO' 
           ELSE 
             'NEGADO' 
           END  
    into Lv_Accion
    from dual;

    if Lv_Accion = 'NEGADO' then
      pv_error:='Existio un inconveniente, Por favor, genere nuevamente la transferencia..';
      return;                 
    end if;    

    --=========================
    --=========================

    insert into capta_tramas_transfer_in_out
    values
      (Pv_cuenumerocuentaorigen, Pv_cuenumerocuentadestino, Pv_tranplataforma, Pd_tranfecha, Pv_trandispositivo, 
       Pv_tranreferencia, Pv_tranobservaciones, Pv_transubtipo, Pv_serid, Pv_sernombre, Pn_tranvalor, 
       Pv_estadotransaccion, Pn_trannumeromovimiento, Pv_tranmensaje, Pn_errorcodigo, Pv_errortipo, 
       Pv_errordescripcion, Pv_cliIdentificacionOrigen, Pv_cliIdentificacionDestino, Pv_cliNombreCompletoDestino,
       Pv_codigoInsFinanciera, Pv_codigoTipoCuenta, Pv_cliCodigoCore, Pn_codigoMovimiento, Pv_In_Out,sysdate,Pv_Tipo_Transf);
       
     
        begin
          if Pv_Tipo_Transf='TransferenciaInterna' or Pv_Tipo_Transf='BotonPago' or Pv_Tipo_Transf='Transfer_pago_AppNomina' then 
               --obtiene datos de cabecera transferencias.          
               begin
                 SELECT CODIGO_PRODUCTO,NUM_CUENTA_ORI,CODIGO_MOVIMIENTO_ORI,
                 (SELECT CODIGO_SOCIO FROM CAPTA_CUENTAS_SOCIOS WHERE CUEN_NUMERO_CUENTA=T.NUM_CUENTA_ORI AND CODIGO_PRODUCTO=T.CODIGO_PRODUCTO) CODIGO_SOCIO
                 into ln_codigo_producto, ln_numero_cuenta, ln_codigo_movimiento, ln_codigo_socio
                 FROM CAPTA_TRANSF_ENTRE_CUEN T 
                 WHERE NUMERO_TRANSFER=Pn_codigoMovimiento;             
               exception when others then 
                 pv_error:='Error al tratar de obtener informacion de cabecera de transferencia.';
                 return;
               end;        

               if Pv_Tipo_Transf='BotonPago' then
                  lv_tipo_transaccion:='BOTON_PAGO';
               end if;
               
               if Pv_Tipo_Transf='TransferenciaInterna' then 
                  lv_tipo_transaccion:='TRANSF_INTERNA';
               end if;

               if Pv_Tipo_Transf='Transfer_pago_AppNomina' then 
                  lv_tipo_transaccion:='TRANSF_PAGO_NOMINA';
               end if;

               /*
               insert into SIFV_AUDI_TRANSA_WEB_APP 
               values (
               lv_tipo_transaccion, --pv_servicio, 
               Pv_tranplataforma, --pv_plataforma,
               Pv_trandispositivo, --pv_codigo_maquina, 
               ln_codigo_socio, 
               ln_numero_cuenta,
               ln_codigo_producto,
               ln_codigo_movimiento,
               Pn_codigoMovimiento,  --es el numero de la transferencia.
               sysdate
               );
               */
               --actualiza las observaciones de la transf. en tabla de movimientos.
               begin
                 select codigo_movimiento_ori,codigo_movimiento_d
                 into Ln_codigo_mov_origen, ln_codigo_mov_destino
                 from capta_transf_entre_cuen
                 where numero_transfer=Pn_codigoMovimiento;
               exception when others then
                 pv_error:='PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS- Error al tratar de obtener los codigos de movimientos de la transf. ' 
                 || SQLERRM;
                 return;                 
               end;
               
               --
               if Pv_Tipo_Transf='BotonPago' then 
                 update capta_transacciones_tn
                 set movi_observac='-Boton Pago- ' || Pv_tranobservaciones || movi_observac
                 where codigo_movimiento in (Ln_codigo_mov_origen,ln_codigo_mov_destino);
               end if;
               
               if Pv_Tipo_Transf='TransferenciaInterna' or Pv_Tipo_Transf='Transfer_pago_AppNomina' then
                 update capta_transacciones_tn
                 set movi_observac= Pv_tranobservaciones || movi_observac
                 where codigo_movimiento in (Ln_codigo_mov_origen,ln_codigo_mov_destino);
               end if;               
               --           
               ---ENVIA MENSAJE DE TEXTO Y CORREO
               p_mensaje_transf_interna(Pn_codigoMovimiento, --pn_numero_transf 
                                        pv_tipo_transf,
                                        pv_error); 
               if pv_error is not null then --se agrega esta validaci?n el 22/01/2021 en vista que cuando daba error en el correo se enviaba el mensaje y no se generaba la transaccion.
                  pv_error:=null;
               end if;
               
          elsif (Pv_Tipo_Transf in ('TransferenciaPD', 'TransferenciaPD REV')) then
            null;
                       
          else  --transf. SPI
               --obtiene datos de cabecera transferencias.
               begin
                 SELECT CODIGO_PRODUCTO,CUEN_NUMERO_CUENTA,       
                 (SELECT CODIGO_SOCIO FROM CAPTA_CUENTAS_SOCIOS WHERE CUEN_NUMERO_CUENTA=T.CUEN_NUMERO_CUENTA AND CODIGO_PRODUCTO=T.CODIGO_PRODUCTO) CODIGO_SOCIO
                 into ln_codigo_producto, ln_numero_cuenta,ln_codigo_socio
                 FROM CAPTA_TRANSACCIONES_TRANSFP T 
                 WHERE CODIGO_MOVIMIENTO=Pn_codigoMovimiento;
               exception when others then 
                 pv_error:='Error al tratar de obtener informacion de cabecera de transferencia SPI.';
                 return;
               end; 
                   /*
               insert into SIFV_AUDI_TRANSA_WEB_APP 
               values (
               'S-TRANSF_SPI', --pv_servicio, 
               Pv_tranplataforma, --pv_plataforma,
               Pv_trandispositivo, --pv_codigo_maquina, 
               ln_codigo_socio, 
               ln_numero_cuenta,
               ln_codigo_producto,
               0,
               Pn_codigoMovimiento,  --es el numero de la transferencia.
               sysdate
               );
*/
               ---ENVIA MENSAJE DE TEXTO Y CORREO
               
               p_mensaje_transf_spi(Pn_codigoMovimiento, --pn_numero_transf 
                                    'SPI',
                                    pv_error);   
                                    
               if pv_error is not null then --se agrega esta validaci?n el 22/01/2021 en vista que cuando daba error en el correo se enviaba el mensaje y no se generaba la transaccion.
                  pv_error:=null;
               end if;                                                     
               
          end if;


                                             
       exception when others then
             Pv_error:='Error. ' || sqlerrm;
             return;
       end; 
  EXCEPTION WHEN OTHERS THEN
       Pv_error:='PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS...' || sqlerrm;
  END P_TRAMAS_TRANSFERENCIAS;