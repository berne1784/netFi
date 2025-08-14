
-------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 31-OCTUBRE-2022
-- Cambios: Se modifica el select para los datos del tranvia
-------------------------------------------------------------------------------
								
											
/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS
*									CUERPO									
*---------------------------------------------------------------------------------*/

PROCEDURE P_GENERA_TRANSA_MCUE(Pn_Codigo_Empresa     in number,
                                    Pn_codigo_sucursal    in number,
                                    Pn_Valor_Transaccion  in number,
                                    Pv_Host               in varchar2,
                                    Pn_Codigo_Usuario     in number,
                                    pn_codigo_ip          in number,
                                    Pv_codigoError        out varchar2); 
									
/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS
*									CUERPO									
*---------------------------------------------------------------------------------*/
/*
* SE AGREGA UN NUEVO PROCEDIMIENTO PARA EL CIERRE DE TRANVIA P_GENERA_TRANSA_MCUE
*/
 --=============================================================================
 --Descripcion: Procedimiento para el cierre de caja de Municipio de Cuenca Tranvia
 --=============================================================================
     PROCEDURE P_GENERA_TRANSA_MCUE(Pn_Codigo_Empresa     in number,
                                    Pn_codigo_sucursal    in number,
                                    Pn_Valor_Transaccion  in number,
                                    Pv_Host               in varchar2,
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
      Lv_licitud               varchar2(30):=null;
    BEGIN
       --Valida permisos
       COOPCREA.p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'SRP2_RE_EMP_ELEC', --pv_codigo_opcion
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
          where trunc(fecha_sistema_cierre) = trunc(sysdate)
          and estado = 'C'
          and codigo_ip = pn_codigo_ip;
        exception when others then
          Pv_codigoError := 'Error al momento de verificar le cierre.' || sqlerrm;
          return;
        end;   
       
       --comentar aqui cuando haya error en cierre.
        if ln_verifica_cierre <> 1 then
          Pv_codigoError := ('No se encuentra realizado el cierre. Debe ejecutar el cierre de caja antes de realizar la Generacion de Transacciones..');
          return;
        end if;
        --fin
       
       
        --realizo primero la transferencia de la cuenta de recaudacion (transitoria) 
        --a la cuenta consolidada
        select mcli_numero_id 
        into Lv_Identificacion 
        from COOPCREA.socios
        where codigo_socio=247147;
        begin
        COOPCREA.PK_TRANSACCIONES.P_GRABAR_TRANSFERENCIA ( Pn_Codigo_Empresa,
                                                  1,--Pn_Codigo_moneda
                                                  1,--Pn_Tipo_cliente
                                                  Pn_codigo_sucursal,
                                                  1,--Pn_codigo_Agencia
                                                  10,--Pn_Codigo_Producto_Origen
                                                  2,--Pn_Codigo_Transaccion_Origen (retiro)
                                                  1,--Pn_Codigo_Concepto_Origen
                                                  3310023,--Pn_Cuen_Numero_Cuenta_Origen
                                                  '.',--Pn_Cuen_Numero_Libreta_Origen
                                                  10,--Pn_Codigo_Producto_Dest
                                                  1,--Pn_Codigo_Transaccion_Dest(deposito)
                                                  2,--Pn_Codigo_Concepto_Dest
                                                  3310020,--Pn_Cuen_Numero_Cuenta_Dest
                                                  '.',--Pn_Cuen_Numero_Libreta_Dest
                                                  Lv_Identificacion,
                                                  Lv_Identificacion,
                                                  'RECAUDACION-'||trunc(sysdate),--Pv_Numero_Comprobante
                                                  Pn_Valor_Transaccion,
                                                  'TRANSFERENCIA DE LA RECAUDACION TRANVIA GAD CUENCA CON FECHA '||TRUNC(SYSDATE),--OBS
                                                  Pv_Host,
                                                  Pn_Codigo_Usuario,
                                                  Ln_NumeroTrx_Origen,
                                                  Ln_NumeroTrx_Destino,
                                                  Ln_Numero_Transferencia,
                                                  Lv_codigoError,
                                                  Lv_licitud);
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
                                                  3310020,--Pn_Cuen_Numero_Cuenta
                                                  Lv_Identificacion,
                                                  Ln_Numero_Transferencia,--Pv_Numero_Comprobante
                                                  Pn_Valor_Transaccion,
                                                  0,--Pn_ValorCheque
                                                  'SRP DE LA RECAUDACION TRANVIA GAD CUENCA CON FECHA '||TRUNC(SYSDATE)||' TRANF.#'||Ln_Numero_Transferencia,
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
    END P_GENERA_TRANSA_MCUE; 
