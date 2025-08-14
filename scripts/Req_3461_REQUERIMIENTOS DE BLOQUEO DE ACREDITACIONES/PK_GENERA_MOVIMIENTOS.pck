CREATE OR REPLACE PACKAGE PK_GENERA_MOVIMIENTOS IS

  TYPE ref_cursor IS REF CURSOR;

  PROCEDURE P_TRANSACCION ( Pn_CodigoEmpresa       in Number,
                            Pn_ActividadFinanciera in Number,
                            Pn_TipoCliente         in Number,
                            Pn_Producto            in Number,
                            Pn_Moneda              in Number,
                            Pn_CodigoConcepto      in Number,
                            Pv_Cuenta              in Varchar2,
                            Pv_Cedula              in Varchar2,
                            Pn_CodigoTrx           in Number,
                            Pv_NumeroCmpte         in Varchar2,
                            Pn_ValorEfectivo       in Number,
                            Pn_ValorCheque         in Number,
                            Pv_Observaciones       in Varchar2,
                            Pn_CodigoSucursal      in Number,
                            Pn_CodigoAgencia       in Number, 
                            Pv_Maquina             in Varchar2,
                            Pn_CodigoUsuario       in Number,
                            Pn_SucursalSocio       in Number,  
                            Pv_cuenta_contable     in Varchar2,                          
                            Pn_NumeroTrx           out Number,
                            Pv_CodigoError         in out Varchar2);
                            
   PROCEDURE P_CONTA_EN_LINEA ( Pn_CodigoTransaccion       in Number,
                                Pn_ActividadFinanciera     in Number,
                                Pn_Producto                in Number,
                                Pn_Moneda                  in Number,
                                Pn_TipoCliente             in Number,
                                Pn_CodigoConcepto          in Number,
                                Pn_CodigoSucursal          in Number,
                                Pn_CodigoEmpresa           in Number,
                                Pn_Secuencia               in Number,
                                Pn_ValorRubro              in Number,
                                Pv_Adicional               in varchar2,
                                Pv_CodigoError             out Varchar2 );

   PROCEDURE P_CONTA_PROCCON_EN_LINEA ( Pn_CodigoTransaccion       in Number,
                                        Pn_ActividadFinanciera     in Number,
                                        Pn_Producto                in Number,
                                        Pn_Moneda                  in Number,
                                        Pn_TipoCliente             in Number,
                                        Pn_CodigoConcepto          in Number,
                                        Pn_CodigoSucursal          in Number,
                                        Pn_CodigoEmpresa           in Number,
                                        Pn_Secuencia               in Number,
                                        Pn_ValorRubro              in Number,                             
                                        Pn_CodigoProcContable      in Number,
                                        Pv_Adicional               in varchar2,
                                        Pv_CodigoError             out Varchar2);

   PROCEDURE P_CONTA_PROCCON_ADMIN_EN_LINEA ( Pn_CodigoTransaccion       in Number,
                                              Pn_ActividadFinanciera     in Number,
                                              Pn_Producto                in Number,
                                              Pn_Moneda                  in Number,
                                              Pn_TipoCliente             in Number,
                                              Pn_CodigoConcepto          in Number,
                                              Pn_CodigoSucursal          in Number,
                                              Pn_CodigoEmpresa           in Number,
                                              Pn_Secuencia               in Number,
                                              Pn_ValorRubro              in Number,                             
                                              Pn_CodigoProcContable      in Number,
                                              Pn_SucursalSocio           in Number,
                                              Pv_Adicional               in varchar2,
                                              Pv_CodigoError             out Varchar2 );
                            

PROCEDURE P_CONTABILIZA ( Pn_CodigoTransaccion       in Number,
                             Pn_ActividadFinanciera     in Number,
                             Pn_Producto                in Number,
                             Pn_Moneda                  in Number,
                             Pn_TipoCliente             in Number,
                             Pn_CodigoConcepto          in Number,
                             Pn_CodigoSucursal          in Number,
                             Pn_CodigoEmpresa           in Number,
                             Pn_CodigoUsuario           in Number,
                             Pn_Secuencia               in Number,
                             Pn_ValorRubro              in Number,
                             Pv_CodigoError                out Varchar2 );

   PROCEDURE P_PROCESOS_CONTABILIZA ( Pn_CodigoTransaccion       in Number,
                                      Pn_ActividadFinanciera     in Number,
                                      Pn_Producto                in Number,
                                      Pn_Moneda                  in Number,
                                      Pn_TipoCliente             in Number,
                                      Pn_CodigoConcepto          in Number,
                                      Pn_CodigoSucursal          in Number,
                                      Pn_CodigoEmpresa           in Number,
                                      Pn_CodigoUsuario           in Number,
                                      Pn_CodigoTrx               in Number,
                                      Pn_ValorRubro              in Number,
                                      Pn_CodigoProcContable      in Number,
                                      Pv_CodigoError                out Varchar2 );

PROCEDURE P_PROCESOS_CONTABILIZA_ADMIN ( Pn_CodigoTransaccion       in Number,
                                          Pn_ActividadFinanciera     in Number,
                                          Pn_Producto                in Number,
                                          Pn_Moneda                  in Number,
                                          Pn_TipoCliente             in Number,
                                          Pn_CodigoConcepto          in Number,
                                          Pn_CodigoSucursal          in Number,
                                          Pn_CodigoEmpresa           in Number,
                                          Pn_CodigoUsuario           in Number,
                                          Pn_NumeroTrx               in Number,
                                          Pn_ValorRubro              in Number,
                                          Pn_CodigoProcContable      in Number,
                                          Pn_SucursalSocio           in Number,
                                          Pv_CodigoError             out Varchar2 );

PROCEDURE P_TRANSACCIONTRANSF ( Pn_CodigoEmpresa       in Number,
                          Pn_ActividadFinanciera in Number,
                          Pn_TipoCliente         in Number,
                          Pn_Producto            in Number,
                          Pn_Moneda              in Number,
                          Pn_CodigoConcepto      in Number,
                          Pv_Cuenta              in Varchar2,
                          Pv_Cedula              in Varchar2,
                          Pn_CodigoTrx           in Number,
                          Pv_NumeroCmpte         in Varchar2,
                          Pn_ValorEfectivo       in Number,
                          Pn_ValorCheque         in Number,
                          Pv_Observaciones       in Varchar2,
                          Pn_CodigoSucursal      in Number,
                          Pn_CodigoAgencia       in Number,
                          Pv_Maquina             in Varchar2,
                          Pn_CodigoUsuario       in Number,
                          Pn_NumeroTrx           out Number,
                          Pv_CodigoError         out Varchar2,
                          Pd_transfecha          in date,
                          Pv_transcuenta         in Varchar2,
                          Pv_transduenio         in Varchar2,
                          Pn_transbanco          in Varchar2,
                          Pv_transtipcue         in Varchar2,
                          Pn_transSucursal       in Number,
                          Pn_transAgencia        in Number,
                          pd_fechavalor          out date,
                          pv_ceduladestino       in varchar2,
                          pv_OrigenOrdenPago     in varchar2,
                          pv_ConceptoOrdenPago   in varchar2,
                          pv_tipo_IntFinan       in varchar2);

PROCEDURE P_TRANSACCIONTRANSF2 ( Pn_CodigoEmpresa       in Number,
                          Pn_ActividadFinanciera in Number,
                          Pn_TipoCliente         in Number,
                          Pn_Producto            in Number,
                          Pn_Moneda              in Number,
                          Pn_CodigoConcepto      in Number,
                          Pv_Cuenta              in Varchar2,
                          Pv_Cedula              in Varchar2,
                          Pn_CodigoTrx           in Number,
                          Pv_NumeroCmpte         in Varchar2,
                          Pn_ValorEfectivo       in Number,
                          Pn_ValorCheque         in Number,
                          Pv_Observaciones       in Varchar2,
                          Pn_CodigoSucursal      in Number,
                          Pn_CodigoAgencia       in Number,
                          Pv_Maquina             in Varchar2,
                          Pn_CodigoUsuario       in Number,
                          Pn_NumeroTrx           out Number,
                          Pv_CodigoError         out Varchar2,
                          Pd_transfecha          in varchar2,
                          Pv_transcuenta         in Varchar2,
                          Pv_transduenio         in Varchar2,
                          Pn_transbanco          in Varchar2,
                          Pv_transtipcue         in Varchar2,
                          Pv_Tipo_InstFinan      in Varchar2,
                          pv_OrigenOrdenPago     in varchar2,
                          pv_ConceptoOrdenPago   in varchar2,
                          Pn_transSucursal       in Number,
                          Pn_transAgencia        in Number,
                          pd_fechavalor          out varchar2);                          
                          
PROCEDURE P_COMPLETATRANS ( Pn_CodigoEmpresa       in Number,
                            Pn_ActividadFinanciera in Number,
                            Pn_TipoCliente         in Number,
                            Pn_Producto            in Number,
                            Pn_Moneda              in Number,
                            Pn_CodigoConcepto      in Number,
                            Pv_Cuenta              in Varchar2,
                            Pv_Cedula              in Varchar2,
                            Pn_CodigoTrx           in Number,
                            Pv_NumeroCmpte         in Varchar2,
                            Pn_ValorEfectivo       in Number,
                            Pn_ValorCheque         in Number,
                            Pv_Observaciones       in Varchar2,
                            Pn_CodigoSucursal      in Number,
                            Pn_CodigoAgencia       in Number,
                            Pv_Maquina             in Varchar2,
                            Pn_CodigoUsuario       in Number,
                            Pn_NumeroTrx           out Number,
                            Pv_CodigoError         out Varchar2,
                            Pn_SucursalSocio       in Number,
                            Pn_transbanco          in Number,
                            pn_gennum              in number--0 genera cualquier otro no
                            );
                          

  --======================================================================================================== 
  --======================================================================================================== 

  PROCEDURE P_CONTA_OT_EN_LINEA ( Pn_CodigoTransaccion       in Number,
                                  Pn_ActividadFinanciera     in Number,
                                  Pn_Producto                in Number,
                                  Pn_Moneda                  in Number,
                                  Pn_TipoCliente             in Number,
                                  Pn_CodigoConcepto          in Number,
                                  Pn_CodigoSucursal          in Number,
                                  Pn_CodigoEmpresa           in Number,
                                  Pn_CodigoUsuario           in Number,                             
                                  Pn_Secuencia               in Number,
                                  Pn_ValorRubro              in Number,                             
                                  Pv_CodigoError             out Varchar2) ;
                                  
   PROCEDURE P_CONTABILIZA_OT ( Pn_CodigoTransaccion       in Number,
                                Pn_ActividadFinanciera     in Number,
                                Pn_Producto                in Number,
                                Pn_Moneda                  in Number,
                                Pn_TipoCliente             in Number,
                                Pn_CodigoConcepto          in Number,
                                Pn_CodigoSucursal          in Number,
                                Pn_CodigoEmpresa           in Number,
                                Pn_CodigoUsuario           in Number,
                                Pn_Secuencia               in Number,
                                Pn_ValorRubro              in Number,
                                Pv_CodigoError                out Varchar2 );


  PROCEDURE P_TRANSACCION_OT ( Pn_CodigoEmpresa       in Number,
                               Pn_Moneda              in Number,
                               Pn_CodigoConcepto      in Number,
                               Pn_CodigoTrx           in Number,
                               Pv_NumeroCmpte         in Varchar2,
                               Pd_Fecha               in Date,
                               Pn_ValorEfectivo       in Number,
                               Pn_ValorCheque         in Number,
                               Pv_Observaciones       in Varchar2,
                               Pv_Origen              in Varchar2,
                               Pv_Destino             in Varchar2,
                               Pn_CodigoSucursal      in Number,
                               Pn_CodigoAgencia       in Number,
                               Pv_Maquina             in Varchar2,
                               Pn_CodigoUsuario       in Number,
                               Pn_SucursalSocio       in Number,
                               Pn_NumeroTrx           out Number,
                               Pv_CodigoError         in out Varchar2,
                               Pn_NumTransac          in Number default 0);

  PROCEDURE P_TRANSA_AREGLO ( Pn_CodigoEmpresa       in Number,
                            Pn_ActividadFinanciera in Number,
                            Pn_TipoCliente         in Number,
                            Pn_Producto            in Number,
                            Pn_Moneda              in Number,
                            Pn_CodigoConcepto      in Number,
                            Pv_Cuenta              in Varchar2,
                            Pv_Cedula              in Varchar2,
                            Pn_CodigoTrx           in Number,
                            Pv_NumeroCmpte         in Varchar2,
                            Pn_ValorEfectivo       in Number,
                            Pn_ValorCheque         in Number,
                            Pv_Observaciones       in Varchar2,
                            Pn_CodigoSucursal      in Number,
                            Pn_CodigoAgencia       in Number,
                            Pv_Maquina             in Varchar2,
                            Pn_CodigoUsuario       in Number,
                            Pn_SucursalSocio       in Number,
                            Pn_NumeroTrx              out Number,
                            Pv_CodigoError            out Varchar2 );

   PROCEDURE P_PROC_CONTAB_ENTREGA_PF ( Pn_CodigoTransaccion       in Number,
                                      Pn_ActividadFinanciera     in Number,
                                      Pn_Producto                in Number,
                                      Pn_Moneda                  in Number,
                                      Pn_TipoCliente             in Number,
                                      Pn_CodigoConcepto          in Number,
                                      Pn_CodigoSucursal          in Number,
                                      Pn_CodigoEmpresa           in Number,
                                      Pn_CodigoUsuario           in Number,
                                      Pn_CodigoTrx               in Number,
                                      Pn_ValorRubro              in Number,
                                      Pn_CodigoProcContable      in Number,
                                      Pn_CodigoMovimiento        in Number,
                                      Pd_FechaMovimiento         in Date,
                                      Pv_CodigoError                out Varchar2 );

   ---SOLO PARA TRANSFERENCIAS ENTRE CUENTAS DE SOCIOS
  PROCEDURE P_TRANSF_CUENTAS_SOCIOS ( Pn_CodigoEmpresa       in Number,
                                              Pn_ActividadFinanciera in Number,
                                              Pn_TipoCliente         in Number,
                                              Pn_Producto            in Number,
                                              Pn_Moneda              in Number,
                                              Pn_CodigoConcepto      in Number,
                                              Pv_Cuenta              in Varchar2,
                                              Pv_Cedula              in Varchar2,
                                              Pn_CodigoTrx           in Number,
                                              Pv_NumeroCmpte         in Varchar2,
                                              Pn_ValorEfectivo       in Number,
                                              Pn_ValorCheque         in Number,
                                              Pv_Observaciones       in Varchar2,
                                              Pn_CodigoSucursal      in Number,
                                              Pn_CodigoAgencia       in Number,
                                              Pv_Maquina             in Varchar2,
                                              Pn_CodigoUsuario       in Number,
                                              Pn_SucursalSocio       in Number,
                                              Pn_NumeroTrx           out Number,
                                              Pv_FormaConta          in Varchar2,
                                              Pv_CodigoError         in out Varchar2 );
     PROCEDURE P_PAGCRE_TRANSAC ( Pn_CodigoEmpresa   in Number,
                                 Pn_Moneda          in number,
                                 Pn_Producto        in number,
                                 Pn_CodigoTrx       in number,
                                 Pn_Cuenta          in number,
                                 Pn_Codigo_Sucursal in number,
                                 Pn_codigoUsuario   in number,
                                 Pv_Bloqueo         out varchar2,
                                 Pv_error           out varchar2);


    PROCEDURE P_VALOR_CUOTAS_A_PAGAR(Pn_codigo_empresa   in number,
                                     Pn_Codigo_Moneda    in number,
                                     Pn_Numero_Credito   in number,
                                     Pn_Valor_Cancela    in number,
                                     Pn_NumeroCuotas     out number,
                                     Pn_TotalCuotasPaga  out number,
                                     Pn_Valor_Restante   out number,   
                                     Pv_Error           out varchar2 );

  --=======================================
  --=======================================  

  PROCEDURE P_NOTIF_CRED_VENCIDO_DEPCHEQ(Pn_CodigoEmpresa  in number,
                                         Pn_CodigoSocio    in number,
                                         Pn_CodigoUsuario  in number,
                                         Pv_Error          out varchar2 );

  --=======================================
  --=======================================  

  PROCEDURE P_PARA_REVERSAR_TRANSAC(Pn_CodigoEmpresa       in number,
                                    Pn_CodigoTrx           in number,
                                    Pv_Observacion_Reversa in varchar2,
                                    Pv_Error               out varchar2 );                                         

  --=======================================
  --=======================================  

  PROCEDURE P_LISTADO_PARA_REVERSAR ( pn_codigo_empresa in number,
                                      pn_codigo_sucursal in number,
                                      C_TRANSAC_PARA_REVERSAR OUT ref_cursor);
  --======================================================  
  --======================================================  

  PROCEDURE P_APROBACION_REVERSO(Pn_CodigoEmpresa       in number,
                                 Pn_CodigoTrx           in number,
                                 Pv_Estado              in varchar2,
                                 pn_codigo_usuario      in number,
                                 Pv_Maquina             in varchar2,
                                 Pv_Error               out varchar2 );
                                    
  --======================================================  
  --======================================================  
                                    
  PROCEDURE P_MUESTRA_CAMPOS(Pn_CodigoEmpresa     in number,
                             Pn_NumeroTrx         in Number,        
                             Pn_CodigoTrx         in number,
                             Pn_CodigoConceptoTrx in number,
                             C_mostrar_campos     out ref_cursor);

  --======================================================  
  --======================================================  
  PROCEDURE P_ACTUALIZA_REVERSO_OT(Pn_CodigoEmpresa     in number,
                                   Pn_NumeroTrx_ant     in Number,
                                   Pn_codigoUsuario     in number,
                                   Pn_NumeroTrx         in number);

  --=======================================
  --=======================================  
  PROCEDURE P_TRANSACCION ( Pn_CodigoEmpresa       in Number,
                            Pn_ActividadFinanciera in Number,
                            Pn_TipoCliente         in Number,
                            Pn_Producto            in Number,
                            Pn_Moneda              in Number,
                            Pn_CodigoConcepto      in Number,
                            Pv_Cuenta              in Varchar2,
                            Pv_Cedula              in Varchar2,
                            Pn_CodigoTrx           in Number,
                            Pv_NumeroCmpte         in Varchar2,
                            Pn_ValorEfectivo       in Number,
                            Pn_ValorCheque         in Number,
                            Pv_Observaciones       in Varchar2,
                            Pn_CodigoSucursal      in Number,
                            Pn_CodigoAgencia       in Number, 
                            Pv_Maquina             in Varchar2,
                            Pn_CodigoUsuario       in Number,
                            Pn_SucursalSocio       in Number,  
                            Pv_cuenta_contable     in Varchar2,                          
                            Pn_NumeroTrx           out Number,
                            Pv_licitud             out varchar2,
                            Pn_socio_origen        IN out number,
                            Pv_CodigoError         in out Varchar2);                                 
                                         
END PK_GENERA_MOVIMIENTOS;
/
create or replace package body PK_GENERA_MOVIMIENTOS IS

  --------------------- Procedimiento que Graba las Transacciones Normales ---------------------------------------------
  PROCEDURE P_TRANSACCION ( Pn_CodigoEmpresa       in Number,
                            Pn_ActividadFinanciera in Number,
                            Pn_TipoCliente         in Number,
                            Pn_Producto            in Number,
                            Pn_Moneda              in Number,
                            Pn_CodigoConcepto      in Number,
                            Pv_Cuenta              in Varchar2,
                            Pv_Cedula              in Varchar2,
                            Pn_CodigoTrx           in Number,
                            Pv_NumeroCmpte         in Varchar2,
                            Pn_ValorEfectivo       in Number,
                            Pn_ValorCheque         in Number,
                            Pv_Observaciones       in Varchar2,
                            Pn_CodigoSucursal      in Number,
                            Pn_CodigoAgencia       in Number, 
                            Pv_Maquina             in Varchar2,
                            Pn_CodigoUsuario       in Number,
                            Pn_SucursalSocio       in Number,  
                            Pv_cuenta_contable     in Varchar2,                          
                            Pn_NumeroTrx           out Number,
                            Pv_CodigoError         in out Varchar2)
  IS
      Lv_licitud     varchar2(20):=null;
      Ln_socio_dest  number:=0;
  BEGIN
                         
      PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_CodigoEmpresa,
                                           Pn_ActividadFinanciera,
                                           Pn_TipoCliente,
                                           Pn_Producto,
                                           Pn_Moneda,
                                           Pn_CodigoConcepto,
                                           Pv_Cuenta,
                                           Pv_Cedula,
                                           Pn_CodigoTrx,
                                           Pv_NumeroCmpte,
                                           Pn_ValorEfectivo,
                                           Pn_ValorCheque,
                                           Pv_Observaciones,
                                           Pn_CodigoSucursal,
                                           Pn_CodigoAgencia,
                                           Pv_Maquina,
                                           Pn_CodigoUsuario,
                                           Pn_SucursalSocio,
                                           Pv_cuenta_contable,
                                           Pn_NumeroTrx,
                                           Lv_licitud,
                                           Ln_socio_dest,
                                           Pv_CodigoError
                                           );
 
  EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError := 'Error generar transaccion..' || Pv_CodigoError || sqlerrm;
  END;
---==================================== Fin Proceso que Graba las Transacciones Normales ======================================

  ----------------------- Procedimiento de Contabilizacion de Transacciones ---------------------------------------------

   PROCEDURE P_CONTA_EN_LINEA ( Pn_CodigoTransaccion       in Number,
                                Pn_ActividadFinanciera     in Number,
                                Pn_Producto                in Number,
                                Pn_Moneda                  in Number,
                                Pn_TipoCliente             in Number,
                                Pn_CodigoConcepto          in Number,
                                Pn_CodigoSucursal          in Number,
                                Pn_CodigoEmpresa           in Number,
                                Pn_Secuencia               in Number,
                                Pn_ValorRubro              in Number,
                                Pv_Adicional               in varchar2,
                                Pv_CodigoError             out Varchar2 ) 
   IS
      Ln_TipoDoc                Number(10):=null;
      Lv_ComConcepto            Varchar2(200):=null;
      Lv_ComEstado              Varchar2(1):=null;
      Lv_RubroOTrx              Varchar2(1):=null;
      Ln_PerCodigo              Number(4):=0; 
      Ln_CodigoRubro            Number(3):=0;
      Ln_Cantidad               Number := 0;
      Lv_Cue_codigo             varchar2(50):=null;
      Lv_cuenta_cambia          varchar2(50):=null;
      LV_NUMERO_COMPROBANTE     VARCHAR2(50):=null;
      PARTE_INICIAL             VARCHAR2(50):=null;
      LV_CONCEPTO_COM           VARCHAR2(500):=null;
      LV_NUM_CHEQUE             varchar2(20):='.';
      LV_BENEFICIARIO           varchar2(200):=null;
      FECHA_COMPROBANTES        DATE:=null;--Fecha que se contabilizara en la cabecera del comprobante   
      Ln_Reintentos             number:=10;--numero de reintentos por duplicidad
      Ln_termina_For            number:=0;
   BEGIN
      Pv_CodigoError := NULL;
      FECHA_COMPROBANTES := sysdate;

      BEGIN
        SELECT tip_doc_codigo, com_concepto, com_estado, rubro_o_transaccion, per_codigo, codigo_rubro
        INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
        FROM   CONF_CABECERA_CONTABILIZA_TN
        WHERE  codigo_transaccion    = Pn_CodigoTransaccion
        AND    codigo_act_financiera = Pn_ActividadFinanciera
        AND    codigo_producto       = Pn_Producto
        AND    codigo_moneda         = Pn_Moneda
        AND    codigo_tipo_cli       = Pn_TipoCliente
        AND    codigo_concepto       = Pn_CodigoConcepto;
      EXCEPTION WHEN NO_DATA_FOUND THEN
       Pv_CodigoError := null; --'No existe definido cabecera comprobante Prod.'|| Pn_Producto || ' Tran. ' ||Pn_CodigoTransaccion|| '  Concep. '||Pn_CodigoConcepto;
       return;
      END;

      begin
        /*select s.mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres beneficiario
        into lv_beneficiario
        from capta_transacciones_tn tn,capta_cuentas_socios c, socios s
        where codigo_movimiento=Pn_Secuencia
        and c.cuen_numero_cuenta=tn.cuen_numero_cuenta
        and c.codigo_producto=tn.codigo_producto
        and c.codigo_socio=s.codigo_socio;*/
        SELECT pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres
        INTO lv_beneficiario
        FROM capta_transacciones_tn tn
           inner join capta_cuentas_socios c on c.cuen_numero_cuenta = tn.cuen_numero_cuenta
                      and c.codigo_producto = tn.codigo_producto
           inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = c.codigo_socio
        WHERE codigo_movimiento = Pn_Secuencia;         
      exception when OTHERS then
        lv_beneficiario:='No encontro beneficiario al subir conta.';
      end;

      LV_CONCEPTO_COM:=Lv_ComConcepto;
      
      --P.V. 29/11/2022
      --este for sirve para realizar reintentos por llave duplicada

      for c in 1.. Ln_Reintentos loop

        SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
        INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
        FROM CON_TIPODOCUMENTOS 
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=Pn_CodigoSucursal
        AND PER_CODIGO=to_char(sysdate,'yyyy')
        and codigo_empresa=Pn_CodigoEmpresa;
                      
        LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');

        UPDATE CON_TIPODOCUMENTOS
        SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=Pn_CodigoSucursal
        AND PER_CODIGO=to_char(sysdate,'yyyy')
        and codigo_empresa=Pn_CodigoEmpresa;

        begin
          insert into con_cabecera_comprobantes values (Ln_TipoDoc,
                                                        Pn_Moneda,
                                                        LV_NUMERO_COMPROBANTE,
                                                        LV_CONCEPTO_COM||' '||Pv_Adicional,
                                                        'Codigo Mov. #:' || Pn_Secuencia,
                                                        55,
                                                        55,
                                                        lv_beneficiario,
                                                        '.',
                                                        0,
                                                        LV_NUM_CHEQUE, --num_chque
                                                        '.',
                                                        '.',
                                                        'PROCESOAUT' || FECHA_COMPROBANTES,
                                                        trunc(FECHA_COMPROBANTES),
                                                        'M',
                                                        to_char(sysdate,'yyyy'),
                                                        1,
                                                        1,
                                                        Pn_CodigoSucursal);                                                    
          --forza la salida del for si realiza el insert
          Ln_termina_For:=1;
          Pv_CodigoError := null;
        exception 
          when dup_val_on_index then
           LV_NUMERO_COMPROBANTE:=null;
           PARTE_INICIAL:=null;
           LV_NUMERO_COMPROBANTE:=null;
           Pv_CodigoError := 'Atencion. Duplicado. '||sqlerrm;
          when others then
           Pv_CodigoError := 'Atencion. Error '||sqlerrm;
           return;
        end;
        --forza la salida del for cuando es 1
        EXIT WHEN Ln_termina_For = 1;
      end loop;
      
      if Pv_CodigoError is not null then
           Pv_CodigoError := 'Atencion. Error '||sqlerrm;
           return;
      end if;                   
      
      for conta in ( SELECT * FROM CONF_DETALLE_CONTABILIZA_TN 
                    WHERE  codigo_transaccion    = Pn_CodigoTransaccion
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_tipo_cli       = Pn_TipoCliente
                    AND    codigo_concepto       = Pn_CodigoConcepto) 
      loop

           Lv_Cue_codigo:=conta.cue_codigo;
           
           if conta.codigo_campo=5 then 
              begin
                select cue_codigo 
                into Lv_cuenta_cambia
                from capta_transac_tn_cta_contable
                where codigo_movimiento=Pn_Secuencia;
              exception when no_data_found then 
                Lv_cuenta_cambia:=null;
              when others then 
                Pv_CodigoError:='-PK_GENERA_MOVIMIENTOS.P_CONTABILIZA- Error al tratar de obtener la cuenta contable que cambia en transaccioes..' || sqlerrm;
                return;
              end;

              if Lv_cuenta_cambia is not null then 
                 Lv_Cue_Codigo:=Lv_cuenta_cambia;
              end if;
           end if;

           Ln_Cantidad := Ln_Cantidad + 1;  

           begin
             INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                         1,--codigo de moneda
                                                         0,
                                                         3,
                                                         Lv_Cue_codigo,
                                                         LV_CONCEPTO_COM||' '||Pv_Adicional,
                                                         conta.com_cre_deb,
                                                         Pn_ValorRubro,
                                                         0,
                                                         0,
                                                         0,
                                                         1,
                                                         to_char(sysdate,'yyyy'),
                                                         1,
                                                         1,
                                                         Pn_CodigoSucursal);
        exception when others then
          Pv_CodigoError := 'Atencion. Error '||sqlerrm||'Cod Camp:' || conta.codigo_campo;
          return;
        end;                                                  

        begin
           INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES (conta.com_reingreso,
                                                            conta.tip_cue_codigo,
                                                            Lv_Cue_codigo,
                                                            conta.com_concepto,
                                                            conta.com_cre_deb,
                                                            conta.com_compromiso,
                                                            conta.com_deven_ga,
                                                            conta.com_deven_in,
                                                            conta.numero_linea,
                                                            Pn_CodigoEmpresa,
                                                            Pn_CodigoTransaccion,
                                                            Pn_ActividadFinanciera,
                                                            Pn_Producto,
                                                            conta.codigo_rubro,
                                                            conta.codigo_moneda,
                                                            conta.codigo_concepto,
                                                            conta.codigo_tipo_cli,
                                                            conta.per_codigo,
                                                            Pn_Secuencia,
                                                            Pn_ValorRubro,
                                                            SYSDATE,
                                                            Pn_CodigoSucursal,
                                                            LV_NUMERO_COMPROBANTE);
        exception when others then
           Pv_CodigoError := 'Atencion. Error '||sqlerrm||'Cod Camp:' || conta.codigo_campo;
           return;
        end;                                                  

      end loop;

                   
      if Ln_Cantidad = 0 then
        Pv_CodigoError := 'No existe definido detalle de transaccion';
        return;
      end if;
   END P_CONTA_EN_LINEA;                             
---================ Temina proceso de contabilizacion de transacciones ==============================================

------------  Procedimiento de contabilizacion de procesos contables ------------------------------------------------   
   PROCEDURE P_CONTA_PROCCON_EN_LINEA ( Pn_CodigoTransaccion       in Number,
                                        Pn_ActividadFinanciera     in Number,
                                        Pn_Producto                in Number,
                                        Pn_Moneda                  in Number,
                                        Pn_TipoCliente             in Number,
                                        Pn_CodigoConcepto          in Number,
                                        Pn_CodigoSucursal          in Number,
                                        Pn_CodigoEmpresa           in Number,
                                        Pn_Secuencia               in Number,
                                        Pn_ValorRubro              in Number,                             
                                        Pn_CodigoProcContable      in Number,
                                        Pv_Adicional               in varchar2,
                                        Pv_CodigoError             out Varchar2) 
   is
      Ln_TipoDoc       Number(10);
      Lv_ComConcepto   Varchar2(200);
      Lv_ComEstado     Varchar2(1);
      Lv_RubroOTrx     Varchar2(1);
      Ln_PerCodigo     Number(4); 
      Ln_CodigoRubro   Number(3);
      Ln_Cantidad      Number := 0;   
      Lv_MayorCuenta   Varchar2(30):=null; 
      Ln_IdTransa      Number:=0;
      Lv_Cue_Codigo    Varchar2(30):=null;
      Lv_cuenta_cambia Varchar2(50):=null;
      lv_beneficiario  varchar2(200):=null;
      LV_NUMERO_COMPROBANTE VARCHAR2(50);
      PARTE_INICIAL VARCHAR2(50);
      LV_NUM_CHEQUE   varchar2(20):='.';
      FECHA_COMPROBANTES DATE:=sysdate;--Fecha que se contabilizara en la cabecera del comprobante                                                     
      Ln_Reintentos             number:=10;--numero de reintentos por duplicidad
      Ln_termina_For            number:=0;
      ln_tipo_comprobante number:=0;
   BEGIN
      Pv_CodigoError := null;
      --PV. 14-06-2023
      -- se realiza el cambio para forzar a coger el documento parametrizado 
      -- en la tabla de acuerdo a la configuracion contable de la transaccion
      begin
        select TIP_DOC_CODIGO into ln_tipo_comprobante 
        from conf_transa_cajeros_conta 
        where codigo_producto = Pn_Producto
        and codigo_transaccion = Pn_CodigoTransaccion
        and codigo_concepto = Pn_CodigoConcepto;
      exception when others then
        ln_tipo_comprobante:=0;
      end;        


      begin
       SELECT case when ln_tipo_comprobante = 0 then tip_doc_codigo else ln_tipo_comprobante end, com_concepto, com_estado, null, per_codigo, null
       INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
       FROM   CONF_CABECERA_PROCESOS_CONTA
       WHERE  codigo_proc_contable = Pn_CodigoProcContable
       AND    codigo_moneda        = Pn_Moneda
       AND    codigo_empresa       = Pn_CodigoEmpresa;
      exception when no_data_found then
         Pv_CodigoError := nulL;--'No existe definido cabecera de proceso comprobantes '||Pn_CodigoProcContable;
         return;
      end;

      begin
        /*select s.mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres beneficiario
        into lv_beneficiario
        from capta_transacciones_tn tn,capta_cuentas_socios c, socios s
        where codigo_movimiento=Pn_Secuencia
        and c.cuen_numero_cuenta=tn.cuen_numero_cuenta
        and c.codigo_producto=tn.codigo_producto
        and c.codigo_socio=s.codigo_socio;*/
        SELECT pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres
        INTO lv_beneficiario
        FROM capta_transacciones_tn tn
             inner join capta_cuentas_socios c on c.cuen_numero_cuenta = tn.cuen_numero_cuenta
                        and c.codigo_producto = tn.codigo_producto
             inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = c.codigo_socio
        WHERE codigo_movimiento  = Pn_Secuencia;          
      exception when OTHERS then
        lv_beneficiario:='No encontro beneficiario al subir conta.';
      end;

      --P.V. 29/11/2022
      --este for sirve para realizar reintentos por llave duplicada

      for c in 1.. Ln_Reintentos loop
        SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
        INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
        FROM CON_TIPODOCUMENTOS 
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=Pn_CodigoSucursal
        AND PER_CODIGO=to_char(sysdate,'yyyy')
        and codigo_empresa=Pn_CodigoEmpresa;
                      
        LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');

        UPDATE CON_TIPODOCUMENTOS
        SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=Pn_CodigoSucursal
        AND PER_CODIGO=to_char(sysdate,'yyyy')
        and codigo_empresa=Pn_CodigoEmpresa;

        begin
          insert into con_cabecera_comprobantes values (Ln_TipoDoc,
                                                        Pn_Moneda,
                                                        LV_NUMERO_COMPROBANTE,
                                                        Lv_ComConcepto||' '||Pv_Adicional,
                                                        'Codigo Mov. #:' || Pn_Secuencia,
                                                        55,
                                                        55,
                                                        lv_beneficiario,
                                                        '.',
                                                        0,
                                                        LV_NUM_CHEQUE, --num_chque
                                                        '.',
                                                        '.',
                                                        'PROCESOAUT' || FECHA_COMPROBANTES,
                                                        trunc(FECHA_COMPROBANTES),
                                                        'M',
                                                        to_char(sysdate,'yyyy'),
                                                        1,
                                                        1,
                                                        Pn_CodigoSucursal);                                                    
          --forza la salida del for si realiza el insert
          Ln_termina_For:=1;
          Pv_CodigoError := null;
        exception 
          when dup_val_on_index then
           LV_NUMERO_COMPROBANTE:=null;
           PARTE_INICIAL:=null;
           LV_NUMERO_COMPROBANTE:=null;
           Pv_CodigoError := 'Atencion. Duplicado. '||sqlerrm;
          when others then
           Pv_CodigoError := 'Atencion. Error '||sqlerrm;
           return;
        end;
        --forza la salida del for cuando es 1
        EXIT WHEN Ln_termina_For = 1;
     end loop;

     if Pv_CodigoError is not null then
       Pv_CodigoError := 'Atencion. Error '||sqlerrm;
       return;
     end if;                   

     for conta in (SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                    WHERE  codigo_proc_contable = Pn_CodigoProcContable
                    AND    codigo_moneda        = Pn_Moneda
                    AND    codigo_empresa       = Pn_CodigoEmpresa
                    order by cue_codigo
                   ) loop
                         Ln_Cantidad := Ln_Cantidad + 1;
                         Lv_Cue_Codigo:=conta.cue_codigo;
                         IF SUBSTR(TRIM(CONTA.CUE_CODIGO),LENGTH(TRIM(CONTA.CUE_CODIGO))-1,1)='B' THEN
                            Lv_MayorCuenta:=F_BUSCA_CODIGO_CONTABLE(conta.cue_codigo,'B');
                            if Lv_MayorCuenta is not null then
                               begin 
                                 select id_transa into Ln_IdTransa from conf_codigo_conceptos_tran_tn
                                WHERE  codigo_empresa        = Pn_CodigoEmpresa
                                AND    codigo_moneda         = Pn_Moneda
                                AND    codigo_act_financiera = Pn_ActividadFinanciera
                                AND    codigo_producto       = Pn_Producto
                                AND    codigo_transaccion    = Pn_CodigoTransaccion
                                AND    codigo_concepto       = Pn_CodigoConcepto
                                AND    codigo_tipo_cli       = Pn_TipoCliente;
                               exception when no_data_found then
                                Ln_IdTransa := 0;
                               end;
                               if Ln_IdTransa = 14 then --solo para transacciones con cuentas bancarias 
                                 begin 
                                   select cue_codigo into Lv_Cue_Codigo 
                                   from capta_transacciones_bancos
                                   where codigo_movimiento=Pn_Secuencia
                                   and codigo_empresa = Pn_CodigoEmpresa;
                                 exception when no_data_found then
                                  Lv_Cue_Codigo := NULL;
                                 end;
                               else
                                    null;
                               end If;
                            end if;   
                         END IF;
                         --mod. 15/11/2018 Mv.
                         if conta.codigo_campo=5 then 
                            begin
                              select cue_codigo 
                              into Lv_cuenta_cambia
                              from capta_transac_tn_cta_contable
                              where codigo_movimiento=Pn_Secuencia;
                            exception when no_data_found then 
                              Lv_cuenta_cambia:=null;
                            when others then 
                              Pv_CodigoError:='-PK_GENERA_MOVIMIENTOS.P_PROCESSOS_CONTABILIZA- Error al tratar de obtener la cuenta contable que cambia en transaccioes..' || sqlerrm;
                              return;
                            end;
                            if Lv_cuenta_cambia is not null then 
                               Lv_Cue_Codigo:=Lv_cuenta_cambia;
                            end if;
                         end if;
                         -- fin mod.

                         begin
                           INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                                       1,--codigo de moneda
                                                                       0,
                                                                       3,
                                                                       Lv_Cue_codigo,
                                                                       conta.com_concepto||' '||Pv_Adicional,
                                                                       conta.com_cre_deb,
                                                                       Pn_ValorRubro,
                                                                       0,
                                                                       0,
                                                                       0,
                                                                       1,
                                                                       to_char(sysdate,'yyyy'),
                                                                       1,
                                                                       1,
                                                                       Pn_CodigoSucursal);
                      exception when others then
                        Pv_CodigoError := 'pk_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA '|| 'Atencion. Error '||sqlerrm;
                        return;
                      end;                                                  

                      begin
                        INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( conta.com_reingreso,
                                                                          conta.tip_cue_codigo,
                                                                          Lv_Cue_Codigo,
                                                                          conta.com_concepto,
                                                                          conta.com_cre_deb,
                                                                          conta.com_compromiso,
                                                                          conta.com_deven_ga,
                                                                          conta.com_deven_in,
                                                                          conta.numero_linea,
                                                                          Pn_CodigoEmpresa,
                                                                          Pn_CodigoTransaccion,
                                                                          Pn_ActividadFinanciera,
                                                                          Pn_Producto,
                                                                          null,
                                                                          conta.codigo_moneda,
                                                                          Pn_CodigoConcepto, 
                                                                          Pn_TipoCliente,
                                                                          conta.per_codigo,
                                                                          Pn_Secuencia, 
                                                                          Pn_ValorRubro,
                                                                          SYSDATE,
                                                                          Pn_CodigoSucursal,
                                                                          LV_NUMERO_COMPROBANTE);
                      exception when others then
                        Pv_CodigoError := 'pk_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA '|| 'Atencion. Error '||sqlerrm;
                        return;
                      end;                                              

                    end loop;
                    Ln_Cantidad := Ln_Cantidad + 1;
                    
                    if Ln_Cantidad = 0 then
                       Pv_CodigoError := 'No existe detalle de procesos contables ';
                       return;
                    end if;
   END P_CONTA_PROCCON_EN_LINEA;                                      
----======================== Termina Proceso de contabilizacion de procesos contables ========================


   PROCEDURE P_CONTA_PROCCON_ADMIN_EN_LINEA ( Pn_CodigoTransaccion       in Number,
                                              Pn_ActividadFinanciera     in Number,
                                              Pn_Producto                in Number,
                                              Pn_Moneda                  in Number,
                                              Pn_TipoCliente             in Number,
                                              Pn_CodigoConcepto          in Number,
                                              Pn_CodigoSucursal          in Number,
                                              Pn_CodigoEmpresa           in Number,
                                              Pn_Secuencia               in Number,
                                              Pn_ValorRubro              in Number,                             
                                              Pn_CodigoProcContable      in Number,
                                              Pn_SucursalSocio           in Number,
                                              Pv_Adicional               in varchar2,
                                              Pv_CodigoError             out Varchar2 ) 
   is

      Ln_TipoDoc       Number(10);
      Lv_ComConcepto   Varchar2(200);
      Lv_ComEstado     Varchar2(1);
      Lv_RubroOTrx     Varchar2(1);
      Ln_PerCodigo     Number(4); 
      Ln_CodigoRubro   Number(3);
      Ln_Cantidad      Number := 0;   
      Lv_MayorCuenta   Varchar2(30):=null; 
      Ln_IdTransa      Number:=0;
      Lv_Cue_Codigo    Varchar2(30):=null;
      Ln_Completa      Number:=0;
      ln_primera_vez   Number:=1;
      lv_beneficiario  varchar2(200):=null;
      LV_NUMERO_COMPROBANTE VARCHAR2(50);
      PARTE_INICIAL VARCHAR2(50);
      LV_NUM_CHEQUE   varchar2(20):='.';
      FECHA_COMPROBANTES DATE:=sysdate;--Fecha que se contabilizara en la cabecera del comprobante                                                     
      Ln_Reintentos             number:=10;--numero de reintentos por duplicidad
      Ln_termina_For            number:=0;
      ln_tipo_comprobante number:=0;
   BEGIN
      Pv_CodigoError := null;
      --PV. 14-06-2023
      -- se realiza el cambio para forzar a coger el documento parametrizado 
      -- en la tabla de acuerdo a la configuracion contable de la transaccion
      begin
        select TIP_DOC_CODIGO into ln_tipo_comprobante 
        from conf_transa_cajeros_conta 
        where codigo_producto = Pn_Producto
        and codigo_transaccion = Pn_CodigoTransaccion
        and codigo_concepto = Pn_CodigoConcepto;
      exception when others then
        ln_tipo_comprobante:=0;
      end;        

      begin
       SELECT case when ln_tipo_comprobante = 0 then tip_doc_codigo else ln_tipo_comprobante end, com_concepto, com_estado, null, per_codigo, null
       INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
       FROM   CONF_CABECERA_PROCESOS_CONTA
       WHERE  codigo_proc_contable = Pn_CodigoProcContable
       AND    codigo_moneda        = Pn_Moneda
       AND    codigo_empresa       = Pn_CodigoEmpresa;
      exception when no_data_found then
         Pv_CodigoError := nulL;--'No existe definido cabecera de proceso comprobantes '||Pn_CodigoProcContable;
         return;
      end;

      begin
        /*select s.mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres beneficiario
        into lv_beneficiario
        from capta_transacciones_tn tn,capta_cuentas_socios c, socios s
        where codigo_movimiento=Pn_Secuencia
        and c.cuen_numero_cuenta=tn.cuen_numero_cuenta
        and c.codigo_producto=tn.codigo_producto
        and c.codigo_socio=s.codigo_socio;*/
        SELECT pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres
        INTO lv_beneficiario
        FROM capta_transacciones_tn tn
           inner join capta_cuentas_socios c on c.cuen_numero_cuenta = tn.cuen_numero_cuenta
                      and c.codigo_producto = tn.codigo_producto
           inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = c.codigo_socio
        WHERE codigo_movimiento = Pn_Secuencia;        
      exception when OTHERS then
        lv_beneficiario:='No encontro beneficiario al subir conta.';
      end;

      --P.V. 29/11/2022
      --este for sirve para realizar reintentos por llave duplicada

      for c in 1.. Ln_Reintentos loop
        SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
        INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
        FROM CON_TIPODOCUMENTOS 
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=0
        AND PER_CODIGO=to_char(sysdate,'yyyy')
        and codigo_empresa=Pn_CodigoEmpresa;
                      
        LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');

        UPDATE CON_TIPODOCUMENTOS
        SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=0
        AND PER_CODIGO=to_char(sysdate,'yyyy')
        and codigo_empresa=Pn_CodigoEmpresa;

        begin
          insert into con_cabecera_comprobantes values (Ln_TipoDoc,
                                                        Pn_Moneda,
                                                        LV_NUMERO_COMPROBANTE,
                                                        Lv_ComConcepto||' '||Pv_Adicional,
                                                        'Codigo Mov. #:' || Pn_Secuencia,
                                                        55,
                                                        55,
                                                        lv_beneficiario,
                                                        '.',
                                                        0,
                                                        LV_NUM_CHEQUE, --num_chque
                                                        '.',
                                                        '.',
                                                        'PROCESOAUT' || FECHA_COMPROBANTES,
                                                        trunc(FECHA_COMPROBANTES),
                                                        'M',
                                                        to_char(sysdate,'yyyy'),
                                                        1,
                                                        1,
                                                        0);                                                    
          --forza la salida del for si realiza el insert
          Ln_termina_For:=1;
          Pv_CodigoError := null;
        exception 
          when dup_val_on_index then
           LV_NUMERO_COMPROBANTE:=null;
           PARTE_INICIAL:=null;
           LV_NUMERO_COMPROBANTE:=null;
           Pv_CodigoError := 'Atencion. Duplicado. '||sqlerrm;
          when others then
           Pv_CodigoError := 'Atencion. Error '||sqlerrm;
           return;
        end;
        --forza la salida del for cuando es 1
        EXIT WHEN Ln_termina_For = 1;
      end loop;

      if Pv_CodigoError is not null then
         Pv_CodigoError := 'Atencion. Error '||sqlerrm;
         return;
      end if;                   

     for conta in ( SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                    WHERE  codigo_proc_contable = Pn_CodigoProcContable
                    AND    codigo_moneda        = Pn_Moneda
                    AND    codigo_empresa       = Pn_CodigoEmpresa
                    order by cue_codigo ) 
     loop
         Ln_Cantidad := Ln_Cantidad + 1;
         Lv_Cue_Codigo:=conta.cue_codigo;
     
         IF SUBSTR(TRIM(CONTA.CUE_CODIGO),LENGTH(TRIM(CONTA.CUE_CODIGO))-1,1)='B' THEN
            Lv_MayorCuenta:=F_BUSCA_CODIGO_CONTABLE(conta.cue_codigo,'B');
            if Lv_MayorCuenta is not null   then
               IF Pn_Producto=0 AND Pn_ActividadFinanciera=0 THEN
                 begin 
                  select id_transa into Ln_IdTransa from CONF_CODIGO_CONCEPTOS_TRAN_OT
                  WHERE  codigo_empresa        = Pn_CodigoEmpresa
                  AND    codigo_moneda         = Pn_Moneda
                  AND    codigo_ot_transaccion = Pn_CodigoTransaccion
                  AND    codigo_concepto_ot    = Pn_CodigoConcepto;
                 exception when no_data_found then
                  Ln_IdTransa := 0;
                 end;
               ELSE
                 begin 
                  select id_transa into Ln_IdTransa from conf_codigo_conceptos_tran_tn
                  WHERE  codigo_empresa        = Pn_CodigoEmpresa
                  AND    codigo_moneda         = Pn_Moneda
                  AND    codigo_act_financiera = Pn_ActividadFinanciera
                  AND    codigo_producto       = Pn_Producto
                  AND    codigo_transaccion    = Pn_CodigoTransaccion
                  AND    codigo_concepto       = Pn_CodigoConcepto
                  AND    codigo_tipo_cli       = Pn_TipoCliente;
                 exception when no_data_found then
                  Ln_IdTransa := 0;
                 end;
               END IF;               
               
               if Ln_IdTransa = 14 and ln_primera_vez = 1 then --solo para transacciones con cuentas bancarias 
                   ln_primera_vez := ln_primera_vez+1;                                  
                   begin 
                     select cue_codigo into Lv_Cue_Codigo 
                     from capta_transacciones_bancos
                     where codigo_movimiento=Pn_Secuencia
                     and codigo_empresa = Pn_CodigoEmpresa;
                   exception when no_data_found then
                     Lv_Cue_Codigo := NULL;
                   end;
               else
                  Ln_Completa:=(length(trim(conta.cue_codigo))-1)-length(trim(Lv_MayorCuenta));
                    
                  IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('E') then --OFICINA ELABORA
                    Lv_Cue_Codigo:=Lv_MayorCuenta||lpad(Pn_CodigoSucursal,Ln_Completa,'0');
                  END IF;
                  
                  IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('P') then --PERTENECE SOCIO
                    Lv_Cue_Codigo:=Lv_MayorCuenta||lpad(Pn_SucursalSocio,Ln_Completa,'0');
                  END IF;
                  
                  IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('A') then -- ADMINISTRACION
                    Lv_Cue_Codigo:=Lv_MayorCuenta||lpad('0',Ln_Completa,'0');
                  END IF;
               end If;
            end if;   
         END IF;

         begin
            INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                        1,--codigo de moneda
                                                        0,
                                                        3,
                                                        Lv_Cue_codigo,
                                                        conta.com_concepto||' '||Pv_Adicional,
                                                        conta.com_cre_deb,
                                                        Pn_ValorRubro,
                                                        0,
                                                        0,
                                                        0,
                                                        1,
                                                        to_char(sysdate,'yyyy'),
                                                        1,
                                                        1,
                                                        0);
        exception when others then
          Pv_CodigoError := 'pk_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA_ADMIN '|| 'Atencion. Error '||sqlerrm;
          return;
        end;                                                  

        begin
          INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( conta.com_reingreso,
                                                            conta.tip_cue_codigo,
                                                            Lv_Cue_Codigo,
                                                            conta.com_concepto,
                                                            conta.com_cre_deb,
                                                            conta.com_compromiso,
                                                            conta.com_deven_ga,
                                                            conta.com_deven_in,
                                                            conta.numero_linea,
                                                            Pn_CodigoEmpresa,
                                                            Pn_CodigoTransaccion,
                                                            Pn_ActividadFinanciera,
                                                            Pn_Producto,
                                                            null,
                                                            conta.codigo_moneda,
                                                            Pn_CodigoConcepto, 
                                                            Pn_TipoCliente,
                                                            conta.per_codigo,
                                                            Pn_Secuencia, 
                                                            Pn_ValorRubro,
                                                            SYSDATE,
                                                            0,
                                                            LV_NUMERO_COMPROBANTE);
        exception when others then
          Pv_CodigoError := 'pk_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA_ADMIN '|| 'Atencion. Error '||sqlerrm;
          return;
        end;   
                            
     end loop;
     Ln_Cantidad := Ln_Cantidad + 1;
     if Ln_Cantidad = 0 then
         Pv_CodigoError := 'No existe detalle de procesos contables ';
         return;
     end if;
   END P_CONTA_PROCCON_ADMIN_EN_LINEA; 

  ----------------------- Procedimiento de Contabilizacion de Transacciones ---------------------------------------------

   PROCEDURE P_CONTABILIZA ( Pn_CodigoTransaccion       in Number,
                             Pn_ActividadFinanciera     in Number,
                             Pn_Producto                in Number,
                             Pn_Moneda                  in Number,
                             Pn_TipoCliente             in Number,
                             Pn_CodigoConcepto          in Number,
                             Pn_CodigoSucursal          in Number,
                             Pn_CodigoEmpresa           in Number,
                             Pn_CodigoUsuario           in Number,                             
                             Pn_Secuencia               in Number,
                             Pn_ValorRubro              in Number,
                             Pv_CodigoError                out Varchar2 ) IS
                             
    Ln_TipoDoc       Number(10);
    Lv_ComConcepto   Varchar2(200);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number(4); 
    Ln_CodigoRubro   Number(3);
    Ln_Cantidad      Number := 0;
    Lv_Cue_codigo    varchar2(50):=null;
    Lv_cuenta_cambia varchar2(50):=null;
   BEGIN
      Pv_CodigoError := NULL;
      BEGIN
       SELECT tip_doc_codigo, com_concepto, com_estado, rubro_o_transaccion, per_codigo, codigo_rubro
       INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
       FROM   CONF_CABECERA_CONTABILIZA_TN
       WHERE  codigo_transaccion    = Pn_CodigoTransaccion
       AND    codigo_act_financiera = Pn_ActividadFinanciera
       AND    codigo_producto       = Pn_Producto
       AND    codigo_moneda         = Pn_Moneda
       AND    codigo_tipo_cli       = Pn_TipoCliente
       AND    codigo_concepto       = Pn_CodigoConcepto;
      EXCEPTION WHEN NO_DATA_FOUND THEN
         Pv_CodigoError := null; --'No existe definido cabecera comprobante Prod.'|| Pn_Producto || ' Tran. ' ||Pn_CodigoTransaccion|| '  Concep. '||Pn_CodigoConcepto;
         return;
      END;
     begin
       INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                   Lv_ComConcepto,
                                                   Lv_ComEstado,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoTransaccion,
                                                   Pn_ActividadFinanciera,
                                                   Pn_Producto,
                                                   Lv_RubroOTrx,
                                                   Ln_CodigoRubro,
                                                   Pn_Moneda,
                                                   Pn_TipoCliente,
                                                   Pn_CodigoConcepto,
                                                   Ln_PerCodigo,
                                                   Pn_CodigoUsuario,
                                                   Pn_Secuencia,
                                                   SYSDATE,
                                                   Pn_CodigoSucursal );
     exception when others then
         Pv_CodigoError := 'Atencion. Error '||sqlerrm;
         return;
     end;

     for conta in ( SELECT * FROM CONF_DETALLE_CONTABILIZA_TN 
                    WHERE  codigo_transaccion    = Pn_CodigoTransaccion
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_tipo_cli       = Pn_TipoCliente
                    AND    codigo_concepto       = Pn_CodigoConcepto 
     ) loop

/*      ESTO SIRVE CUANDO SE DESGLOSA EL IVA

         --nuevo Miguel 22/11/2012
         --verifico si la transaccion contabiliza por separado el efectivo con el valor en cheques
         if conta.codigo_campo<>0 then
            --implica que se va a contabilizar los valores de efectivo y cheques por separado
            --por tanto buscamos la transaccion para obtener los valores de efectivo y cheques
            select movi_total_efec,movi_total_cheq
            into ln_total_efec, ln_total_cheq
            from capta_transacciones_tn
            where codigo_movimiento=Pn_Secuencia;

            if conta.codigo_campo=1 then --implica que es efectivo
               ln_Valor_Contab:=ln_total_efec;
            end if;

            if conta.codigo_campo=2 then --implica que es cheque
               ln_Valor_Contab:=ln_total_cheq;
            end if;
            --
            --
            if conta.codigo_campo=3 then --implica que es valor del iva
             --  ln_Valor_Contab:=round((round(Pn_ValorRubro/1.12,3))*(12/100),2);
              SELECT valor into lv_valor
              FROM FACT_PARAM_GENERALES
              WHERE CODIGO_PARAMETRO=1 AND VALOR_DEFECTO=1;

              ln_Valor_Contab:=round((round(Pn_ValorRubro/(lv_valor/100+1),2))*(lv_valor/100),2);
            end if;

            if conta.codigo_campo=4 then --implica que es el valor del ingreso menos el iva
             --  ln_Valor_Contab:=round(Pn_ValorRubro/1.12,2);
              SELECT valor into lv_valor
              FROM FACT_PARAM_GENERALES
              WHERE CODIGO_PARAMETRO=1 AND VALOR_DEFECTO=1;

              ln_Valor_Contab:=round(Pn_ValorRubro/(lv_valor/100+1),2);
            end if;

         else
            ln_Valor_Contab:=Pn_ValorRubro;
         end if;
         -- fin Miguel

*/
           --mod. 15/11/2018 Mv.
           Lv_Cue_codigo:=conta.cue_codigo;
           
           if conta.codigo_campo=5 then 
              begin
                select cue_codigo 
                into Lv_cuenta_cambia
                from capta_transac_tn_cta_contable
                where codigo_movimiento=Pn_Secuencia;
              exception when no_data_found then 
                Lv_cuenta_cambia:=null;
              when others then 
                Pv_CodigoError:='-PK_GENERA_MOVIMIENTOS.P_CONTABILIZA- Error al tratar de obtener la cuenta contable que cambia en transaccioes..' || sqlerrm;
                return;
              end;
              if Lv_cuenta_cambia is not null then 
                 Lv_Cue_Codigo:=Lv_cuenta_cambia;
              end if;
           end if;
           -- fin mod
           
           Ln_Cantidad := Ln_Cantidad + 1;  
           begin
           INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES (conta.com_reingreso,
                                                            conta.tip_cue_codigo,
                                                            Lv_Cue_codigo,
                                                            conta.com_concepto,
                                                            conta.com_cre_deb,
                                                            conta.com_compromiso,
                                                            conta.com_deven_ga,
                                                            conta.com_deven_in,
                                                            conta.numero_linea,
                                                            Pn_CodigoEmpresa,
                                                            Pn_CodigoTransaccion,
                                                            Pn_ActividadFinanciera,
                                                            Pn_Producto,
                                                            conta.codigo_rubro,
                                                            conta.codigo_moneda,
                                                            conta.codigo_concepto,
                                                            conta.codigo_tipo_cli,
                                                            conta.per_codigo,
                                                            Pn_Secuencia,
                                                            Pn_ValorRubro,
                                                            SYSDATE,
                                                            Pn_CodigoSucursal,
                                                            'N');
       exception when others then
           Pv_CodigoError := 'Atencion. Error '||sqlerrm||'Cod Camp:' || conta.codigo_campo;
           return;
       end;                                                  
     end loop;
                   
     if Ln_Cantidad = 0 then
         Pv_CodigoError := 'No existe definido detalle de transaccion';
         return;
     end if;
   END;                             
---================ Temina proceso de contabilizacion de transacciones ==============================================





------------  Procedimiento de contabilizacion de procesos contables ------------------------------------------------   
   PROCEDURE P_PROCESOS_CONTABILIZA ( Pn_CodigoTransaccion       in Number,
                                      Pn_ActividadFinanciera     in Number,
                                      Pn_Producto                in Number,
                                      Pn_Moneda                  in Number,
                                      Pn_TipoCliente             in Number,
                                      Pn_CodigoConcepto          in Number,
                                      Pn_CodigoSucursal          in Number,
                                      Pn_CodigoEmpresa           in Number,
                                      Pn_CodigoUsuario           in Number,                             
                                      Pn_CodigoTrx               in Number,
                                      Pn_ValorRubro              in Number,                             
                                      Pn_CodigoProcContable      in Number,
                                      Pv_CodigoError                out Varchar2) is
    Ln_TipoDoc       Number(10);
    Lv_ComConcepto   Varchar2(200);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number(4); 
    Ln_CodigoRubro   Number(3);
    Ln_Cantidad      Number := 0;   
    Lv_MayorCuenta   Varchar2(30):=null; 
    Ln_IdTransa      Number:=0;
    Lv_Cue_Codigo    Varchar2(30):=null;
    Lv_cuenta_cambia Varchar2(50):=null;
    
    ln_total_efec    Number(16,2):=0;
    ln_total_cheq    Number (16,2):=0;
    ln_Valor_Contab  Number(16,2):=Pn_ValorRubro;
    
    lv_valor         Number(16,2):=0;
   BEGIN
      Pv_CodigoError := NULL;
      begin
       SELECT tip_doc_codigo, com_concepto, com_estado, null, per_codigo, null
       INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
       FROM   CONF_CABECERA_PROCESOS_CONTA
       WHERE  codigo_proc_contable = Pn_CodigoProcContable
       AND    codigo_moneda        = Pn_Moneda
       AND    codigo_empresa       = Pn_CodigoEmpresa;
      exception when no_data_found then
         Pv_CodigoError := nulL;--'No existe definido cabecera de proceso comprobantes '||Pn_CodigoProcContable;
         return;
      end;
     begin
       INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                   Lv_ComConcepto,
                                                   Lv_ComEstado,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoTransaccion,
                                                   Pn_ActividadFinanciera,
                                                   Pn_Producto,
                                                   Lv_RubroOTrx,
                                                   Ln_CodigoRubro,
                                                   Pn_Moneda,
                                                   Pn_TipoCliente,
                                                   Pn_CodigoConcepto,
                                                   Ln_PerCodigo,
                                                   Pn_CodigoUsuario,
                                                   Pn_CodigoTrx,
                                                   SYSDATE,
                                                   Pn_CodigoSucursal );
     exception when others then
         Pv_CodigoError := 'Atencion. Error '||sqlerrm;
         return;
     end;

     for conta in (SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                    WHERE  codigo_proc_contable = Pn_CodigoProcContable
                    AND    codigo_moneda        = Pn_Moneda
                    AND    codigo_empresa       = Pn_CodigoEmpresa
                    order by cue_codigo
                   ) loop
                         Ln_Cantidad := Ln_Cantidad + 1;
                         Lv_Cue_Codigo:=conta.cue_codigo;
                         IF SUBSTR(TRIM(CONTA.CUE_CODIGO),LENGTH(TRIM(CONTA.CUE_CODIGO))-1,1)='B' THEN
                            Lv_MayorCuenta:=F_BUSCA_CODIGO_CONTABLE(conta.cue_codigo,'B');
                            if Lv_MayorCuenta is not null then
                               begin 
                                 select id_transa into Ln_IdTransa from conf_codigo_conceptos_tran_tn
                                WHERE  codigo_empresa        = Pn_CodigoEmpresa
                                AND    codigo_moneda         = Pn_Moneda
                                AND    codigo_act_financiera = Pn_ActividadFinanciera
                                AND    codigo_producto       = Pn_Producto
                                AND    codigo_transaccion    = Pn_CodigoTransaccion
                                AND    codigo_concepto       = Pn_CodigoConcepto
                                AND    codigo_tipo_cli       = Pn_TipoCliente;
                               exception when no_data_found then
                                Ln_IdTransa := 0;
                               end;
                               if Ln_IdTransa = 14 then --solo para transacciones con cuentas bancarias 
                                 begin 
                                   select cue_codigo into Lv_Cue_Codigo 
                                   from capta_transacciones_bancos
                                   where codigo_movimiento=Pn_CodigoTrx
                                   and codigo_empresa = Pn_CodigoEmpresa;
                                 exception when no_data_found then
                                  Lv_Cue_Codigo := NULL;
                                 end;
                               else
                                    null;
                               end If;
                            end if;   
                         END IF;
                         
                       --verifico si la transaccion contabiliza por separado el efectivo con el valor en cheques
                       if conta.codigo_campo<>0 then
                          --implica que se va a contabilizar los valores de efectivo y cheques por separado
                          --por tanto buscamos la transaccion para obtener los valores de efectivo y cheques
                          IF NVL(Pn_ActividadFinanciera,0) <> 0 THEN 
                              begin
                                select movi_total_efec,movi_total_cheq
                                into ln_total_efec, ln_total_cheq  
                                from capta_transacciones_tn
                                where codigo_movimiento=Pn_CodigoTrx;
                              exception when others then
                                Pv_CodigoError:='Cod. Proceso contable Nro.: '|| Pn_CodigoProcContable || ' Error en contabilizar pk_genera_movimientos.p_procesos_contabiliza. No se encuentra transaccion en tabla "capta_transacciones_tn" de transacciones normales....';
                                return;
                              end;
                          ELSE
                              --otras transacciones 
                              begin
                                select movi_total_efec,movi_total_cheq
                                into ln_total_efec, ln_total_cheq  
                                from capta_transacciones_ot
                                where codigo_movimiento_ot=Pn_CodigoTrx;
                              exception when others then
                                Pv_CodigoError:='Cod. Proceso contable Nro.: '|| Pn_CodigoProcContable || ' Error en contabilizar pk_genera_movimientos.p_procesos_contabiliza. No se encuentra transaccion en tabla "capta_transacciones_ot" de otras transacciones....';
                                return;
                              end;
                          END IF;


              ---         MOD EL 29 DE DIC. DEL 2014
                          if conta.codigo_campo=1 then --implica que es efectivo
                             ln_Valor_Contab:=ln_total_efec;
                          end if;
                          
                          if conta.codigo_campo=2 then --implica que es cheque
                             ln_Valor_Contab:=ln_total_cheq;
                          end if;
                          --
                          --
                          if conta.codigo_campo=3 then --implica que es valor del iva
                            -- ln_Valor_Contab:=round((round(Pn_ValorRubro/1.12,2))*(12/100),2);
                            SELECT valor into lv_valor 
                            FROM FACT_PARAM_GENERALES 
                            WHERE CODIGO_PARAMETRO=1 AND VALOR_DEFECTO=1;

                            ln_Valor_Contab:=round((round(Pn_ValorRubro/(lv_valor/100+1),2))*(lv_valor/100),2);
                            
                          end if;

                          if conta.codigo_campo=4 then --implica que es el valor del ingreso menos el iva
                           --  ln_Valor_Contab:=round(Pn_ValorRubro/1.12,2);
                            SELECT valor into lv_valor 
                            FROM FACT_PARAM_GENERALES 
                            WHERE CODIGO_PARAMETRO=1 AND VALOR_DEFECTO=1;

                            --========
                            --quitar el comentario si es q se va a generar con iva y comentar la linea siguiente
                            ln_Valor_Contab:=round(Pn_ValorRubro/(lv_valor/100+1),2);
                            --========
                            --ln_Valor_Contab:=Pn_ValorRubro;

                          end if;
                       else
                          ln_Valor_Contab:=Pn_ValorRubro;               
                       end if;
                       -- fin Miguel

                         
                         
                         --mod. 15/11/2018 Mv.
                         if conta.codigo_campo=5 then 
                            begin
                              select cue_codigo 
                              into Lv_cuenta_cambia
                              from capta_transac_tn_cta_contable
                              where codigo_movimiento=Pn_CodigoTrx;
                            exception when no_data_found then 
                              Lv_cuenta_cambia:=null;
                            when others then 
                              Pv_CodigoError:='-PK_GENERA_MOVIMIENTOS.P_PROCESSOS_CONTABILIZA- Error al tratar de obtener la cuenta contable que cambia en transaccioes..' || sqlerrm;
                              return;
                            end;
                            if Lv_cuenta_cambia is not null then 
                               Lv_Cue_Codigo:=Lv_cuenta_cambia;
                            end if;
                         end if;
                         -- fin mod.
                         begin
                         INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( conta.com_reingreso,
                                                                    conta.tip_cue_codigo,
                                                                    Lv_Cue_Codigo,
                                                                    conta.com_concepto,
                                                                    conta.com_cre_deb,
                                                                    conta.com_compromiso,
                                                                    conta.com_deven_ga,
                                                                    conta.com_deven_in,
                                                                    conta.numero_linea,
                                                                    Pn_CodigoEmpresa,
                                                                    Pn_CodigoTransaccion,
                                                                    Pn_ActividadFinanciera,
                                                                    Pn_Producto,
                                                                    null,
                                                                    conta.codigo_moneda,
                                                                    Pn_CodigoConcepto, 
                                                                    Pn_TipoCliente,
                                                                    conta.per_codigo,
                                                                    Pn_CodigoTrx, 
                                                                    ln_Valor_Contab,--Pn_ValorRubro,
                                                                    SYSDATE,
                                                                    Pn_CodigoSucursal,
                                                                    'N');
                    exception when others then
                     Pv_CodigoError := 'pk_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA '|| 'Atencion. Error '||sqlerrm;
                    return;
                    end;                                              
                    end loop;
                     Ln_Cantidad := Ln_Cantidad + 1;
                     if Ln_Cantidad = 0 then
                         Pv_CodigoError := 'No existe detalle de procesos contables ';
                         return;
                     end if;
   END;                                      
----======================== Termina Proceso de contabilizacion de procesos contables ========================

PROCEDURE P_PROCESOS_CONTABILIZA_ADMIN ( Pn_CodigoTransaccion       in Number,
                                          Pn_ActividadFinanciera     in Number,
                                          Pn_Producto                in Number,
                                          Pn_Moneda                  in Number,
                                          Pn_TipoCliente             in Number,
                                          Pn_CodigoConcepto          in Number,
                                          Pn_CodigoSucursal          in Number,
                                          Pn_CodigoEmpresa           in Number,
                                          Pn_CodigoUsuario           in Number,                             
                                          Pn_NumeroTrx               in Number,
                                          Pn_ValorRubro              in Number,                             
                                          Pn_CodigoProcContable      in Number,
                                          Pn_SucursalSocio           in Number,
                                          Pv_CodigoError             out Varchar2 ) is

    Ln_TipoDoc       Number(10);
    Lv_ComConcepto   Varchar2(200);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number(4); 
    Ln_CodigoRubro   Number(3);
    Ln_Cantidad      Number := 0;   
    Lv_MayorCuenta   Varchar2(30):=null; 
    Ln_IdTransa      Number:=0;
    Lv_Cue_Codigo    Varchar2(30):=null;
    Ln_Completa      Number:=0;
    ln_primera_vez   Number:=1;
   BEGIN
      Pv_CodigoError := NULL;
      begin
       SELECT tip_doc_codigo, com_concepto, com_estado, null, per_codigo, null
       INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
       FROM   CONF_CABECERA_PROCESOS_CONTA
       WHERE  codigo_proc_contable = Pn_CodigoProcContable
       AND    codigo_moneda        = Pn_Moneda
       AND    codigo_empresa       = Pn_CodigoEmpresa;
      exception when no_data_found then
         Pv_CodigoError := nulL;--'No existe definido cabecera de proceso comprobantes '||Pn_CodigoProcContable;
         return;
      end;
     begin
       INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                   Lv_ComConcepto,
                                                   Lv_ComEstado,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoTransaccion,
                                                   Pn_ActividadFinanciera,
                                                   Pn_Producto,
                                                   Lv_RubroOTrx,
                                                   Ln_CodigoRubro,
                                                   Pn_Moneda,
                                                   Pn_TipoCliente,
                                                   Pn_CodigoConcepto,
                                                   Ln_PerCodigo,
                                                   Pn_CodigoUsuario,
                                                   Pn_NumeroTrx,
                                                   SYSDATE,
                                                   0 );
     exception when others then
         Pv_CodigoError := 'Atencion. Error '||sqlerrm;
         return;
     end;

     for conta in ( SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                    WHERE  codigo_proc_contable = Pn_CodigoProcContable
                    AND    codigo_moneda        = Pn_Moneda
                    AND    codigo_empresa       = Pn_CodigoEmpresa
                    order by cue_codigo ) loop
         Ln_Cantidad := Ln_Cantidad + 1;
         Lv_Cue_Codigo:=conta.cue_codigo;
         IF SUBSTR(TRIM(CONTA.CUE_CODIGO),LENGTH(TRIM(CONTA.CUE_CODIGO))-1,1)='B' THEN
            Lv_MayorCuenta:=F_BUSCA_CODIGO_CONTABLE(conta.cue_codigo,'B');
            if Lv_MayorCuenta is not null   then
               IF Pn_Producto=0 AND Pn_ActividadFinanciera=0 THEN
                 begin 
                  select id_transa into Ln_IdTransa from CONF_CODIGO_CONCEPTOS_TRAN_OT
                  WHERE  codigo_empresa        = Pn_CodigoEmpresa
                  AND    codigo_moneda         = Pn_Moneda
                  AND    codigo_ot_transaccion = Pn_CodigoTransaccion
                  AND    codigo_concepto_ot    = Pn_CodigoConcepto;
                 exception when no_data_found then
                  Ln_IdTransa := 0;
                 end;
               ELSE
                 begin 
                  select id_transa into Ln_IdTransa from conf_codigo_conceptos_tran_tn
                  WHERE  codigo_empresa        = Pn_CodigoEmpresa
                  AND    codigo_moneda         = Pn_Moneda
                  AND    codigo_act_financiera = Pn_ActividadFinanciera
                  AND    codigo_producto       = Pn_Producto
                  AND    codigo_transaccion    = Pn_CodigoTransaccion
                  AND    codigo_concepto       = Pn_CodigoConcepto
                  AND    codigo_tipo_cli       = Pn_TipoCliente;
                 exception when no_data_found then
                  Ln_IdTransa := 0;
                 end;
               END IF;               
               if Ln_IdTransa = 14 and ln_primera_vez = 1 then --solo para transacciones con cuentas bancarias 
                   ln_primera_vez := ln_primera_vez+1;                                  
                   begin 
                     select cue_codigo into Lv_Cue_Codigo 
                     from capta_transacciones_bancos
                     where codigo_movimiento=Pn_NumeroTrx
                     and codigo_empresa = Pn_CodigoEmpresa;
                   exception when no_data_found then
                    Lv_Cue_Codigo := NULL;
                   end;
               else
                  Ln_Completa:=(length(trim(conta.cue_codigo))-1)-length(trim(Lv_MayorCuenta));
                    
                  IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('E') then --OFICINA ELABORA
                      Lv_Cue_Codigo:=Lv_MayorCuenta||lpad(Pn_CodigoSucursal,Ln_Completa,'0');
                  END IF;
                  IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('P') then --PERTENECE SOCIO
                    Lv_Cue_Codigo:=Lv_MayorCuenta||lpad(Pn_SucursalSocio,Ln_Completa,'0');
                  END IF;
                  IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('A') then -- ADMINISTRACION
                    Lv_Cue_Codigo:=Lv_MayorCuenta||lpad('0',Ln_Completa,'0');
                  END IF;
               end If;
            end if;   
         END IF;
         begin
         INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( conta.com_reingreso,
                                                    conta.tip_cue_codigo,
                                                    Lv_Cue_Codigo,
                                                    conta.com_concepto,
                                                    conta.com_cre_deb,
                                                    conta.com_compromiso,
                                                    conta.com_deven_ga,
                                                    conta.com_deven_in,
                                                    conta.numero_linea,
                                                    Pn_CodigoEmpresa,
                                                    Pn_CodigoTransaccion,
                                                    Pn_ActividadFinanciera,
                                                    Pn_Producto,
                                                    null,
                                                    conta.codigo_moneda,
                                                    Pn_CodigoConcepto, 
                                                    Pn_TipoCliente,
                                                    conta.per_codigo,
                                                    Pn_NumeroTrx, 
                                                    Pn_ValorRubro,
                                                    SYSDATE,
                                                    0,
                                                    'N');
        exception when others then
         Pv_CodigoError := 'pk_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA_ADMIN '|| 'Atencion. Error '||sqlerrm;
        return;
        end;   
                            
     end loop;
     Ln_Cantidad := Ln_Cantidad + 1;
     if Ln_Cantidad = 0 then
         Pv_CodigoError := 'No existe detalle de procesos contables ';
         return;
     end if;
   END P_PROCESOS_CONTABILIZA_ADMIN;                                      
----======================== Termina Proceso de contabilizacion de procesos contables ========================



  ----=================================== TRANSFERENCIAS A BANCOS ========================================================
  PROCEDURE P_TRANSACCIONTRANSF ( Pn_CodigoEmpresa       in Number,
                                  Pn_ActividadFinanciera in Number,
                                  Pn_TipoCliente         in Number,
                                  Pn_Producto            in Number,
                                  Pn_Moneda              in Number,
                                  Pn_CodigoConcepto      in Number,
                                  Pv_Cuenta              in Varchar2,
                                  Pv_Cedula              in Varchar2,
                                  Pn_CodigoTrx           in Number,
                                  Pv_NumeroCmpte         in Varchar2,
                                  Pn_ValorEfectivo       in Number,
                                  Pn_ValorCheque         in Number,
                                  Pv_Observaciones       in Varchar2,
                                  Pn_CodigoSucursal      in Number,
                                  Pn_CodigoAgencia       in Number,
                                  Pv_Maquina             in Varchar2,
                                  Pn_CodigoUsuario       in Number,
                                  Pn_NumeroTrx           out Number,
                                  Pv_CodigoError         out Varchar2,
                                  Pd_transfecha          in date,
                                  Pv_transcuenta         in Varchar2,
                                  Pv_transduenio         in Varchar2,
                                  Pn_transbanco          in Varchar2,
                                  Pv_transtipcue         in Varchar2,
                                  Pn_transSucursal       in Number,
                                  Pn_transAgencia        in Number,
                                  pd_fechavalor          out date,
                                  pv_ceduladestino       in varchar2,
                                  pv_OrigenOrdenPago     in varchar2,
                                  pv_ConceptoOrdenPago   in varchar2,
                                  pv_tipo_IntFinan       in varchar2)
  IS
    Ln_NumeroTrx     Number := 0;
    Ln_SaldoDisp     Number; 
    --valor_tran        number(10,2);
    pag_tran          number(10,2):=0;
    --Datos para colocar que el pago se haga al siguiente dia
    ld_fechasis      date:=sysdate;
    ld_fechavalor   date;
    --ld_fechafinbloq date;
    lv_quedia       varchar2(5);
    lv_estadotran   varchar2(5):=null;
    recorre         boolean;
    ln_esfinsemana  number;
    ln_esfestivo  number;
    ln_socio_compara number;
    lv_Error varchar2(2000);
    Lv_LugarTransaccion varchar2(10):=null;
  BEGIN
    dbms_output.put_line('inicio');
    Pv_CodigoError := null;
    Ln_NumeroTrx   := 0;
    
    
    if Pn_ValorEfectivo=0 and Pn_ValorCheque=0 then
      Pv_CodigoError:='Error: Transaccion no permitida con Valor en 0:';
      return;
    end if;
    

    --Verifico que el exita valor disponible 
    SELECT  cuen_saldo_disp INTO Ln_SaldoDisp
    FROM   CAPTA_CUENTAS_SOCIOS
    WHERE  cuen_numero_cuenta    = Pv_Cuenta
    AND    codigo_act_financiera = Pn_ActividadFinanciera
    AND    codigo_moneda         = Pn_Moneda
    AND    codigo_estado         in (1,3)
    AND    codigo_producto       = Pn_Producto
    AND    codigo_empresa        = Pn_CodigoEmpresa;     
    
   
    if Pn_ValorEfectivo > Ln_SaldoDisp then
       Pv_CodigoError := 'Atencion. Saldo no Disponible ...' || Pv_Cuenta || ' ' || Pn_Producto;
        return;
     end if;

    Lv_LugarTransaccion:=substr(Pv_Observaciones,1,5);
    IF Lv_LugarTransaccion = 'LOCAL' THEN --SI ES LOCAL ES EN LA OFICINA, O SINO TRANSFERENCIA WEB
        BEGIN
          SELECT BAN_COSTO_TRANSF INTO pag_tran
          FROM CON_BANCOS_SEC 
          WHERE BAN_CODIGO=1;
        EXCEPTION WHEN NO_DATA_FOUND THEN
          pag_tran:=0;
        END;  
    ELSE
        BEGIN
          SELECT BAN_DEB_COSTO_TRANSF into pag_tran
          FROM CON_BANCOS_SEC 
          WHERE BAN_CODIGO=1;
        EXCEPTION WHEN NO_DATA_FOUND THEN
          pag_tran:=0;
        END;  

        --valida si el socio es la coop. crea  28/09/2017
        BEGIN
          select codigo_socio
          into ln_socio_compara
          from capta_cuentas_socios 
          where cuen_numero_cuenta=Pv_Cuenta
          and codigo_producto=Pn_Producto;
        EXCEPTION WHEN NO_DATA_FOUND THEN
          Pv_CodigoError := 'Error al tratar de obtener el codigo de socio para comparar si pertenece a la coop CREA ' || sqlerrm;
        END;  
        
        if ln_socio_compara=3637 then
           --si el socio es la coop crea no cobra ningun costo en la transf. 
           pag_tran:=0;
        end if; 

    END IF;
    
    --Veo que dia debo mandar el cheque al banco
    BEGIN
      select 'SD' INTO lv_quedia
      FROM DUAL
      WHERE ld_fechasis-trunc(ld_fechasis)>0.5
      OR TO_NUMBER(TO_CHAR(ld_fechasis,'D','NLS_DATE_LANGUAGE = American')) IN (1,7);
    EXCEPTION WHEN OTHERS THEN
      lv_quedia:='MD';
    END;
    /*
    select CASE WHEN ld_fechasis-trunc(ld_fechasis)>0.5 THEN 'SD' ELSE 'MD' END --si pasa del medio dia va al siguiente
    into lv_quedia
    from dual;
    */

    if lv_quedia='MD' then
      ld_fechavalor:=trunc(sysdate);
    else
      ld_fechavalor:=trunc(sysdate+1);
      recorre:=true;

      while recorre loop --Coloco la fecha que se va a hacer la transaccion 
        select COUNT(*) into ln_esfinsemana
        from dual
        where to_number(to_char(ld_fechavalor,'d')) in (7,1); --Sabado o Domingo
        
        select COUNT(*) into ln_esfestivo
        from CONF_FESTIVOS
        where codigo_sucursal=1 AND codigo_empresa=1
        and trunc(diaf)=trunc(ld_fechavalor);--Feriado
        
        if ln_esfinsemana>0 or ln_esfestivo>0 then
           ld_fechavalor:=ld_fechavalor+1;
        else
            recorre:=false;
        end if;
      end loop;      
    end if;

    pd_fechavalor:=ld_fechavalor;
   IF pd_fechavalor IS NULL THEN
   	 Pv_CodigoError := 'Atencion. No existe la fecha de conciliacion ...';
       return;
   END IF;
    lv_estadotran := SUBSTR(Pv_NumeroCmpte,1,2);--SI ES Q ES UNA TRANSFERENCIA NUEVA SIEMPRE ENVIO CON 'P-' DESDE EL PARAMETRO EN FORMS
/*
    ---ojo quitar
    Pv_CodigoError:='Servicio no disponible intentelo mas tarde...';
    return;
    ---ojo quitar
*/    
    IF TRUNC(ld_fechasis)=TRUNC(ld_fechavalor) AND (lv_estadotran <> 'P-' OR lv_estadotran IS NULL) THEN --
      lv_estadotran:='D';
      P_COMPLETATRANS ( Pn_CodigoEmpresa,
                        Pn_ActividadFinanciera,
                        Pn_TipoCliente,
                        Pn_Producto,
                        Pn_Moneda,
                        Pn_CodigoConcepto,
                        Pv_Cuenta,
                        Pv_Cedula,
                        Pn_CodigoTrx,
                        Pv_NumeroCmpte,
                        Pn_ValorEfectivo,
                        Pn_ValorCheque,
                        Pv_Observaciones,
                        Pn_CodigoSucursal,
                        1,--Pn_CodigoAgencia,
                        Pv_Maquina,
                        Pn_CodigoUsuario,
                        Ln_NumeroTrx,--salida
                        lv_Error,--salida
                        Pn_transSucursal,
                        Pn_transbanco,0);
      if lv_Error is not null then
         Pv_CodigoError:= 'Error 1020: ' || lv_Error;
         return;
      end if;
      Pn_NumeroTrx:=Ln_NumeroTrx;
      dbms_output.put_line('movimiento DEBITADO ok');
    ELSE
      SELECT secuencia3.nextval 
      INTO   Ln_NumeroTrx
      FROM   sys.dual;

      if Ln_NumeroTrx = 0 then
       Pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
       return;
      end if;

      Pn_NumeroTrx := Ln_NumeroTrx;
      dbms_output.put_line('secuencia ok');

      lv_estadotran:='P';
         INSERT INTO CAPTA_TRANSACCIONES_TRANSFP VALUES ( Ln_NumeroTrx,
                                                          Pv_Cuenta,
                                                          Pv_NumeroCmpte,
                                                          sysdate,
                                                          sysdate,
                                                          Pn_CodigoUsuario,
                                                          null,--Lv_Abreviado
                                                          null,--Lv_DebitoCredito
                                                          'N',
                                                          Pn_CodigoTrx,
                                                          null,--nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0)
                                                          nvl(Pn_ValorEfectivo,0),
                                                          nvl(Pn_ValorCheque,0),
                                                          Pn_Producto,
                                                          1,--Pn_CodigoAgencia,
                                                          null,   -- 0 cuando se imprima libreta
                                                          null, -- '.' cuando se imprima libreta
                                                          nvl(Pv_Observaciones,'.'),
                                                          Pn_Moneda,
                                                          Pn_CodigoEmpresa,
                                                          Pn_CodigoSucursal,
                                                          Pn_TipoCliente,
                                                          Pn_ActividadFinanciera,
                                                          Pn_CodigoConcepto,
                                                          Pv_Maquina,
                                                          null,--Lv_AfectaCaja
                                                          null );--Ln_SaldoTotal
      dbms_output.put_line('movimiento pendientes ok');

    END IF;  

    INSERT INTO CAPTA_TRANSACCIONES_TRANSF VALUES(Pn_CodigoEmpresa,
                                                  Ln_NumeroTrx,
                                                  Pd_transfecha,
                                                  Pn_transbanco,
                                                  REGEXP_REPLACE(Pv_transduenio,'[^A-Za-z0-9AEIOUaeiou ]', ''),
                                                  REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(replace
                                                  (trim(replace(replace(upper(Pv_transcuenta),'-',''),'.','')), CHR(11)),CHR(10) 
                                                  ),CHR(13) ),CHR(27) ),CHR(32) ),CHR(39)),
                                                  Pv_transtipcue,
                                                  Pn_transSucursal,
                                                  1,'SC','SR','SD','.',4,34,null,
                                                  ld_fechavalor,lv_estadotran,ld_fechasis,pv_ceduladestino,
                                                  pv_tipo_IntFinan,pv_OrigenOrdenPago,pv_ConceptoOrdenPago,0,Pn_CodigoUsuario);
    dbms_output.put_line('movimientotransf ok');

    --GENERO LA TRANSACCION DE DEBITO EN EL MOMENTO Q GENERO LA SOLICITUD DEL SPI
    PK_TRANSFERENCIAS_BCO_CENTRAL.P_DEBITA_SPI_SOLICITUD( Pn_CodigoEmpresa,
                                                          Pn_Moneda,
                                                          ln_socio_compara,
                                                          Pv_Cuenta,
                                                          Pn_Producto,
                                                          Pn_CodigoTrx,
                                                          Pn_CodigoConcepto,
                                                          Pn_ValorEfectivo,
                                                          pag_tran,--costo de la transaccion
                                                          Pv_NumeroCmpte,
                                                          Pv_Observaciones ||'Mov.'||Ln_NumeroTrx,
                                                          Pn_CodigoSucursal,
                                                          1,--Pn_codigo_agencia,
                                                          Pn_transSucursal,
                                                          Pn_CodigoUsuario,
                                                          Pv_Maquina,
                                                          Pn_transbanco,
                                                          Ln_NumeroTrx,
                                                          lv_Error);
      if lv_Error is not null then
         Pv_CodigoError:= 'Error debito: ' || lv_Error;
         return;
      end if;
    
    

  EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError := 'ERROR GENERAL: ' || sqlerrm;
  END P_TRANSACCIONTRANSF;


  -----------COMPLETA LA TRANSFERENCIA
  PROCEDURE P_TRANSACCIONTRANSF2 ( Pn_CodigoEmpresa       in Number,
                                  Pn_ActividadFinanciera in Number,
                                  Pn_TipoCliente         in Number,
                                  Pn_Producto            in Number,
                                  Pn_Moneda              in Number,
                                  Pn_CodigoConcepto      in Number,
                                  Pv_Cuenta              in Varchar2,
                                  Pv_Cedula              in Varchar2,
                                  Pn_CodigoTrx           in Number,
                                  Pv_NumeroCmpte         in Varchar2,
                                  Pn_ValorEfectivo       in Number,
                                  Pn_ValorCheque         in Number,
                                  Pv_Observaciones       in Varchar2,
                                  Pn_CodigoSucursal      in Number,
                                  Pn_CodigoAgencia       in Number,
                                  Pv_Maquina             in Varchar2,
                                  Pn_CodigoUsuario       in Number,
                                  Pn_NumeroTrx           out Number,
                                  Pv_CodigoError         out Varchar2,
                                  Pd_transfecha          in varchar2,
                                  Pv_transcuenta         in Varchar2,
                                  Pv_transduenio         in Varchar2,
                                  Pn_transbanco          in Varchar2,
                                  Pv_transtipcue         in Varchar2,
                                  Pv_tipo_InstFinan      in Varchar2,
                                  pv_OrigenOrdenPago     in varchar2,
                                  pv_ConceptoOrdenPago   in varchar2,
                                  Pn_transSucursal       in Number,
                                  Pn_transAgencia        in Number,
                                  pd_fechavalor          out varchar2
  )IS
  ld_fechavalor date;
  begin
    P_TRANSACCIONTRANSF ( Pn_CodigoEmpresa       ,
                              Pn_ActividadFinanciera ,
                              Pn_TipoCliente         ,
                              Pn_Producto            ,
                              Pn_Moneda              ,
                              Pn_CodigoConcepto      ,
                              Pv_Cuenta              ,
                              Pv_Cedula              ,
                              Pn_CodigoTrx           ,
                              Pv_NumeroCmpte         ,
                              Pn_ValorEfectivo       ,
                              Pn_ValorCheque         ,
                              Pv_Observaciones       ,
                              Pn_CodigoSucursal      ,
                              Pn_CodigoAgencia       ,
                              Pv_Maquina             ,
                              Pn_CodigoUsuario       ,
                              Pn_NumeroTrx           ,
                              Pv_CodigoError         ,
                              TRUNC(to_date(Pd_transfecha,'dd/mm/yyyy hh24:mi:ss'))          ,
                              Pv_transcuenta         ,
                              Pv_transduenio         ,
                              Pn_transbanco          ,
                              Pv_transtipcue         ,
                              Pn_transSucursal       ,
                              Pn_transAgencia        ,
                              ld_fechavalor,
                              Pv_Cedula,
                              pv_OrigenOrdenPago,
                              pv_ConceptoOrdenPago,
                              Pv_tipo_InstFinan
                              );
    pd_fechavalor:=to_char(ld_fechavalor,'dd/mm/yyyy hh24:mi:ss');
  end;

  PROCEDURE P_COMPLETATRANS ( Pn_CodigoEmpresa       in Number,
                            Pn_ActividadFinanciera in Number,
                            Pn_TipoCliente         in Number,
                            Pn_Producto            in Number,
                            Pn_Moneda              in Number,
                            Pn_CodigoConcepto      in Number,
                            Pv_Cuenta              in Varchar2,
                            Pv_Cedula              in Varchar2,
                            Pn_CodigoTrx           in Number,
                            Pv_NumeroCmpte         in Varchar2,
                            Pn_ValorEfectivo       in Number,
                            Pn_ValorCheque         in Number,
                            Pv_Observaciones       in Varchar2,
                            Pn_CodigoSucursal      in Number,
                            Pn_CodigoAgencia       in Number,
                            Pv_Maquina             in Varchar2,
                            Pn_CodigoUsuario       in Number,
                            Pn_NumeroTrx           out Number,
                            Pv_CodigoError         out Varchar2,
                            Pn_SucursalSocio       in Number,
                            Pn_transbanco          in Number,
                            pn_gennum              in number--0 genera cualquier otro no
                            )
  IS
      Ln_NumeroTrx     Number := 0;

      Lv_DebitoCredito Varchar2(1); 
      Ln_Signo         Number;
      Lv_Abreviado     Varchar2(15);
      Lv_AfectaCaja    Varchar2(1);
      Lv_Contabiliza   Varchar2(1);
      pag_tran          number(10,2):=0;
      ln_socio_compara  number;
      lv_Error varchar2(500);
      Lv_LugarTransaccion varchar2(10):=null;
      Ln_codConcepto number:=0;
  BEGIN
    Lv_LugarTransaccion:=substr(Pv_Observaciones,1,5);
    IF Lv_LugarTransaccion = 'LOCAL' THEN --SI ES LOCAL ES EN LA OFICINA, O SINO TRANSFERENCIA WEB
        BEGIN
          SELECT BAN_COSTO_TRANSF INTO pag_tran
          FROM CON_BANCOS_SEC 
          WHERE BAN_CODIGO=1;
        EXCEPTION WHEN NO_DATA_FOUND THEN
          pag_tran:=0;
        END;  
    ELSE
        BEGIN
          SELECT BAN_DEB_COSTO_TRANSF into pag_tran
          FROM CON_BANCOS_SEC 
          WHERE BAN_CODIGO=1;
        EXCEPTION WHEN NO_DATA_FOUND THEN
          pag_tran:=0;
        END; 
    END IF;     
  ----
       --valida si el socio es la coop. crea  28/09/2017
        BEGIN
          select codigo_socio
          into ln_socio_compara
          from capta_cuentas_socios 
          where cuen_numero_cuenta=Pv_Cuenta
          and codigo_producto=Pn_Producto;
        EXCEPTION WHEN NO_DATA_FOUND THEN
          Pv_CodigoError := 'Error al tratar de obtener el codigo de socio para comparar si pertenece a la coop CREA ' || sqlerrm;
        END;  
        
        if ln_socio_compara=3637 then
           --si el socio es la coop crea no cobra ningun costo en la transf. 
           pag_tran:=0;
        end if; 
  ----      


    if pn_gennum=0 then
      SELECT secuencia3.nextval  INTO   Ln_NumeroTrx
      FROM   sys.dual;
      if Ln_NumeroTrx = 0 then
        Pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
        return;
      end if;
    else
        Ln_NumeroTrx:=pn_gennum;
    end if;
    Pn_NumeroTrx := Ln_NumeroTrx;
    dbms_output.put_line('secuencia ok');

    begin
      SELECT deb_cre, decode(deb_cre, 'C', 1, -1)
      INTO   Lv_DebitoCredito, Ln_Signo
      FROM   CONF_TRANSACCIONES_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx;
    exception when no_data_found then
       Pv_CodigoError := 'Atencion. No existe el Tipo de Transaccion ...';
       return;      
    end;
    dbms_output.put_line('con trx ok');
            
    begin
      SELECT abreviado, afecta_caja, contabiliza
      INTO   Lv_Abreviado, Lv_AfectaCaja, Lv_Contabiliza
      FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx
      AND    codigo_concepto       = Pn_CodigoConcepto;
    exception when no_data_found then
       Pv_CodigoError := 'Atencion. No existe el Concepto ...';
       return;      
    end;
    dbms_output.put_line('conceptos trx ok');
    --Descuento el valor de la transferencia
    IF pag_tran>0 then 
        if Pn_CodigoTrx=4 then
          Ln_codConcepto:=5;
        end if;
        if Pn_CodigoTrx=3 then
          Ln_codConcepto:= 65;
        end if;
           
        PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_CodigoEmpresa,
                                             Pn_ActividadFinanciera,
                                             Pn_TipoCliente,
                                             Pn_Producto,
                                             Pn_Moneda,
                                             Ln_codConcepto,--:bl_caja.codigo_concepto
                                             Pv_Cuenta,
                                             Pv_Cedula,
                                             Pn_CodigoTrx,--:bl_caja.codigo_transaccion
                                             Pv_NumeroCmpte,
                                             pag_tran,--Efectivo
                                             0,--Cheque
                                             Pv_Observaciones,
                                             Pn_CodigoSucursal,
                                             Pn_CodigoAgencia,
                                             Pv_Maquina,
                                             Pn_CodigoUsuario,
                                             Pn_SucursalSocio,-- REVISAR :global.codigo_sucursal_socio,
                                             NULL, --cuenta contable
                                             Pn_NumeroTrx,
                                             lv_Error  );
        if lv_Error is not null then
          Pv_CodigoError:='Error al insertar en P_COMPLETATRANS. '||lv_Error;
          return;
        end if;
        Pn_NumeroTrx:=Ln_NumeroTrx;
    END IF; -- pag_tran>0
  END;

----=================================== TERMINA PROCESO DE TRANSFERENCIAS ========================================================

  --======================================================================================================== 
  --======================================================================================================== 

  PROCEDURE P_CONTA_OT_EN_LINEA ( Pn_CodigoTransaccion       in Number,
                                  Pn_ActividadFinanciera     in Number,
                                  Pn_Producto                in Number,
                                  Pn_Moneda                  in Number,
                                  Pn_TipoCliente             in Number,
                                  Pn_CodigoConcepto          in Number,
                                  Pn_CodigoSucursal          in Number,
                                  Pn_CodigoEmpresa           in Number,
                                  Pn_CodigoUsuario           in Number,                             
                                  Pn_Secuencia               in Number,
                                  Pn_ValorRubro              in Number,                             
                                  Pv_CodigoError             out Varchar2) 
  IS
    Ln_TipoDoc            Number(10);
    Lv_ComConcepto        Varchar2(200);
    Lv_ComEstado          Varchar2(1);
    Lv_RubroOTrx          Varchar2(1);
    Ln_PerCodigo          Number(4);
    Ln_CodigoRubro        Number(3);                 
    ln_Valor_Contab       Number(16,2):=0;
    lv_valor              Number(16,2):=0;
    ln_sucursal_conta     Number:=0;
    Ln_Completa           Number:=0;
    Lv_MayorCuenta        Varchar2(30):=null; 
    Lv_Cue_Codigo         varchar2(50):=null;
    LV_NUMERO_COMPROBANTE varchar2(50):=null;
    PARTE_INICIAL         varchar2(50):=null;
    LV_CONCEPTO_COM       varchar2(50):=null;
    LV_NUM_CHEQUE         varchar2(20):='.';
    LV_BENEFICIARIO       varchar2(20):='.';
    FECHA_COMPROBANTES    DATE;--Fecha que se contabilizara en la cabecera del comprobante                                                     
  BEGIN
      Pv_CodigoError := NULL;
      FECHA_COMPROBANTES := sysdate;

      FOR CON IN (
          SELECT *
          FROM   CONF_CABECERA_CONTABILIZA_OT
          WHERE  codigo_ot_transaccion = Pn_CodigoTransaccion
          AND    codigo_moneda         = Pn_Moneda
          AND    codigo_concepto_ot    = Pn_CodigoConcepto
          AND    codigo_empresa        = Pn_CodigoEmpresa
          ORDER BY CODIGO_CONTABILIZA) 
      LOOP                   
          begin
              SELECT tip_doc_codigo, com_concepto, com_estado, rubro_o_transaccion, per_codigo
             INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo
             FROM   CONF_CABECERA_CONTABILIZA_OT
             WHERE  codigo_ot_transaccion = Pn_CodigoTransaccion
             AND    codigo_moneda         = Pn_Moneda
             AND    codigo_concepto_ot    = Pn_CodigoConcepto
             AND    codigo_empresa        = Pn_CodigoEmpresa
             AND    codigo_contabiliza    = con.codigo_contabiliza;
          exception when no_data_found then
             Pv_CodigoError :='No existe definido cabecera de comprobantes para tipo conta: ' || con.codigo_contabiliza;
             return;
          end;

          SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
          INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
          FROM CON_TIPODOCUMENTOS 
          WHERE TIP_DOC_CODIGO=Ln_TipoDoc
          AND CODIGO_SUCURSAL=Pn_CodigoSucursal
          AND PER_CODIGO=to_char(sysdate,'yyyy')
          and codigo_empresa=Pn_CodigoEmpresa;
                        
          LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');

          UPDATE CON_TIPODOCUMENTOS
          SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
          WHERE TIP_DOC_CODIGO=Ln_TipoDoc
          AND CODIGO_SUCURSAL=Pn_CodigoSucursal
          AND PER_CODIGO=to_char(sysdate,'yyyy')
          and codigo_empresa=Pn_CodigoEmpresa;

          LV_CONCEPTO_COM:=Lv_ComConcepto;

                      
          ln_sucursal_conta:=case when con.codigo_contabiliza=1 then Pn_CodigoSucursal else 0 end; --0 es administracion.   
           
          begin
            insert into con_cabecera_comprobantes values (Ln_TipoDoc,
                                                          Pn_Moneda,
                                                          LV_NUMERO_COMPROBANTE,
                                                          LV_CONCEPTO_COM,
                                                          'Codigo Mov. #:' || Pn_Secuencia,
                                                          55,
                                                          55,
                                                          lv_beneficiario,
                                                          '.',
                                                          0,
                                                          LV_NUM_CHEQUE, --num_chque
                                                          '.',
                                                          '.',
                                                          'PROCESOAUT' || FECHA_COMPROBANTES,
                                                          trunc(FECHA_COMPROBANTES),
                                                          'M',
                                                          to_char(sysdate,'yyyy'),
                                                          1,
                                                          1,
                                                          ln_sucursal_conta);                                                    
          exception when others then
            Pv_CodigoError := 'Atencion. Error '||sqlerrm;
            return;
          end;
          
          for conta in (SELECT * FROM CONF_DETALLE_CONTABILIZA_OT
                        WHERE  codigo_ot_transaccion = Pn_CodigoTransaccion
                        AND    codigo_moneda         = Pn_Moneda
                        AND    codigo_concepto_ot    = Pn_CodigoConcepto
                        AND    codigo_empresa        = Pn_CodigoEmpresa 
                        and    codigo_contabiliza    = con.codigo_contabiliza) 
          loop
               ln_Valor_Contab:=0;
               Lv_Cue_Codigo:=CONTA.CUE_CODIGO;
               
               --agregado el 4/06/2021
               IF SUBSTR(TRIM(CONTA.CUE_CODIGO),LENGTH(TRIM(CONTA.CUE_CODIGO))-1,1)='B' THEN
                   Lv_MayorCuenta:=F_BUSCA_CODIGO_CONTABLE(conta.cue_codigo,'B');
                   Ln_Completa:=(length(trim(conta.cue_codigo))-1)-length(trim(Lv_MayorCuenta));
                        
                   IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('E') then --OFICINA ELABORA
                       Lv_Cue_Codigo:=Lv_MayorCuenta||lpad(Pn_CodigoSucursal,Ln_Completa,'0');
                   END IF;

                   IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('A') then -- ADMINISTRACION
                     Lv_Cue_Codigo:=Lv_MayorCuenta||lpad('0',Ln_Completa,'0');
                   END IF;
               END IF;
               --fin 4/06/2021
                                 
               --ESTO SIRVE CUANDO SE DESGLOSA EL IVA

               --verifico si la transaccion contabiliza por separado el efectivo 
               if conta.codigo_campo<>0 then

                  --implica que se va a contabilizar los valores de efectivo 
                  --por tanto buscamos la transaccion para obtener los valores de efectivo y cheques
                  if conta.codigo_campo=1 then --implica que es efectivo
                     ln_Valor_Contab:=Pn_ValorRubro;
                  end if;

                  if conta.codigo_campo=3 then --implica que es valor del iva
                    SELECT valor into lv_valor
                    FROM FACT_PARAM_GENERALES
                    WHERE CODIGO_PARAMETRO=1 AND VALOR_DEFECTO=1;

                    ln_Valor_Contab:=round((round(Pn_ValorRubro/(lv_valor/100+1),2))*(lv_valor/100),2);
                  end if;

                  if conta.codigo_campo=4 then --implica que es el valor del ingreso menos el iva
                   --  ln_Valor_Contab:=round(Pn_ValorRubro/1.12,2);
                    SELECT valor into lv_valor
                    FROM FACT_PARAM_GENERALES
                    WHERE CODIGO_PARAMETRO=1 AND VALOR_DEFECTO=1;

                    ln_Valor_Contab:=round(Pn_ValorRubro/(lv_valor/100+1),2);
                  end if;

               else
                  ln_Valor_Contab:=Pn_ValorRubro;
               end if;

               begin
                 INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                             1,--codigo de moneda
                                                             0,
                                                             3,
                                                             Lv_Cue_codigo,
                                                             LV_CONCEPTO_COM,
                                                             conta.com_cre_deb,
                                                             ln_Valor_Contab,
                                                             0,
                                                             0,
                                                             0,
                                                             1,
                                                             to_char(sysdate,'yyyy'),
                                                             1,
                                                             1,
                                                             ln_sucursal_conta);
            exception when others then
              Pv_CodigoError := 'Atencion. Error '||sqlerrm||'Cod Camp:' || conta.codigo_campo;
              return;
            end;                                                  
          end loop;
      END LOOP; --CON    
  END P_CONTA_OT_EN_LINEA;
  
  --======================================================================================================== 
  --======================================================================================================== 

  PROCEDURE P_CONTABILIZA_OT ( Pn_CodigoTransaccion       in Number,
                                Pn_ActividadFinanciera     in Number,
                                Pn_Producto                in Number,
                                Pn_Moneda                  in Number,
                                Pn_TipoCliente             in Number,
                                Pn_CodigoConcepto          in Number,
                                Pn_CodigoSucursal          in Number,
                                Pn_CodigoEmpresa           in Number,
                                Pn_CodigoUsuario           in Number,                             
                                Pn_Secuencia               in Number,
                                Pn_ValorRubro              in Number,                             
                                Pv_CodigoError                out Varchar2 ) IS
    Ln_TipoDoc         Number(10);
    Lv_ComConcepto     Varchar2(200);
    Lv_ComEstado       Varchar2(1);
    Lv_RubroOTrx       Varchar2(1);
    Ln_PerCodigo       Number(4);
    Ln_CodigoRubro     Number(3);                 
    ln_Valor_Contab    Number(16,2):=0;
    lv_valor           Number(16,2):=0;
    ln_sucursal_conta  Number:=0;
    Ln_Completa        Number:=0;
    Lv_MayorCuenta     Varchar2(30):=null; 
    Lv_Cue_Codigo      varchar2(50):=null;
   BEGIN
      --mod por M.V. el 4/06/2021
      FOR CON IN (
          SELECT *
          FROM   CONF_CABECERA_CONTABILIZA_OT
          WHERE  codigo_ot_transaccion = Pn_CodigoTransaccion
          AND    codigo_moneda         = Pn_Moneda
          AND    codigo_concepto_ot    = Pn_CodigoConcepto
          AND    codigo_empresa        = Pn_CodigoEmpresa
          ORDER BY CODIGO_CONTABILIZA) 
      LOOP                   
           begin
               SELECT tip_doc_codigo, com_concepto, com_estado, rubro_o_transaccion, per_codigo
               INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo
               FROM   CONF_CABECERA_CONTABILIZA_OT
               WHERE  codigo_ot_transaccion = Pn_CodigoTransaccion
               AND    codigo_moneda         = Pn_Moneda
               AND    codigo_concepto_ot    = Pn_CodigoConcepto
               AND    codigo_empresa        = Pn_CodigoEmpresa
               AND    codigo_contabiliza    = con.codigo_contabiliza;
           exception when no_data_found then
               Pv_CodigoError :='No existe definido cabecera de comprobantes para tipo conta: ' || con.codigo_contabiliza;
               return;
           end;
            
           ln_sucursal_conta:=case when con.codigo_contabiliza=1 then Pn_CodigoSucursal else 0 end; --0 es administracion.   
           
           begin
              INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                         Lv_ComConcepto,
                                                         Lv_ComEstado,
                                                         Pn_CodigoEmpresa,
                                                         Pn_CodigoTransaccion,
                                                         Pn_ActividadFinanciera,
                                                         Pn_Producto,
                                                         Lv_RubroOTrx,
                                                         Ln_CodigoRubro,
                                                         Pn_Moneda,
                                                         Pn_TipoCliente,
                                                         Pn_CodigoConcepto,
                                                         Ln_PerCodigo,
                                                         Pn_CodigoUsuario,
                                                         Pn_Secuencia,
                                                         SYSDATE,
                                                         ln_sucursal_conta);
           exception when others then
               Pv_CodigoError := 'Atencion. Error '||sqlerrm;
               return;
           end;
           for conta in ( SELECT * FROM CONF_DETALLE_CONTABILIZA_OT
                          WHERE  codigo_ot_transaccion = Pn_CodigoTransaccion
                          AND    codigo_moneda         = Pn_Moneda
                          AND    codigo_concepto_ot    = Pn_CodigoConcepto
                          AND    codigo_empresa        = Pn_CodigoEmpresa 
                          and    codigo_contabiliza    = con.codigo_contabiliza
           ) loop
               ln_Valor_Contab:=0;
               Lv_Cue_Codigo:=CONTA.CUE_CODIGO;
               --agregado el 4/06/2021
               IF SUBSTR(TRIM(CONTA.CUE_CODIGO),LENGTH(TRIM(CONTA.CUE_CODIGO))-1,1)='B' THEN
                   Lv_MayorCuenta:=F_BUSCA_CODIGO_CONTABLE(conta.cue_codigo,'B');
                   Ln_Completa:=(length(trim(conta.cue_codigo))-1)-length(trim(Lv_MayorCuenta));
                        
                   IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('E') then --OFICINA ELABORA
                       Lv_Cue_Codigo:=Lv_MayorCuenta||lpad(Pn_CodigoSucursal,Ln_Completa,'0');
                   END IF;

                   IF substr(trim(conta.cue_codigo),length(trim(conta.cue_codigo)),1) in ('A') then -- ADMINISTRACION
                     Lv_Cue_Codigo:=Lv_MayorCuenta||lpad('0',Ln_Completa,'0');
                   END IF;
               END IF;
               --fin 4/06/2021
                                 
               --ESTO SIRVE CUANDO SE DESGLOSA EL IVA

               --verifico si la transaccion contabiliza por separado el efectivo 
               if conta.codigo_campo<>0 then

                  --implica que se va a contabilizar los valores de efectivo 
                  --por tanto buscamos la transaccion para obtener los valores de efectivo y cheques
                  if conta.codigo_campo=1 then --implica que es efectivo
                     ln_Valor_Contab:=Pn_ValorRubro;
                  end if;

                  if conta.codigo_campo=3 then --implica que es valor del iva
                    SELECT valor into lv_valor
                    FROM FACT_PARAM_GENERALES
                    WHERE CODIGO_PARAMETRO=1 AND VALOR_DEFECTO=1;

                    ln_Valor_Contab:=round((round(Pn_ValorRubro/(lv_valor/100+1),2))*(lv_valor/100),2);
                  end if;

                  if conta.codigo_campo=4 then --implica que es el valor del ingreso menos el iva
                   --  ln_Valor_Contab:=round(Pn_ValorRubro/1.12,2);
                    SELECT valor into lv_valor
                    FROM FACT_PARAM_GENERALES
                    WHERE CODIGO_PARAMETRO=1 AND VALOR_DEFECTO=1;

                    ln_Valor_Contab:=round(Pn_ValorRubro/(lv_valor/100+1),2);
                  end if;

               else
                  ln_Valor_Contab:=Pn_ValorRubro;
               end if;

               
               INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 0,
                                                          conta.tip_cue_codigo,
                                                          Lv_Cue_Codigo, --conta.cue_codigo,
                                                          conta.com_concepto,
                                                          conta.com_cre_deb,
                                                          conta.com_compromiso,
                                                          conta.com_deven_ga,
                                                          conta.com_deven_in,
                                                          conta.numero_linea,
                                                          Pn_CodigoEmpresa,
                                                          Pn_CodigoTransaccion,
                                                          Pn_ActividadFinanciera,
                                                          Pn_Producto,
                                                          null,
                                                          conta.codigo_moneda,
                                                          conta.codigo_concepto_ot,
                                                          Pn_TipoCliente,
                                                          conta.per_codigo,
                                                          Pn_Secuencia,
                                                          ln_Valor_Contab,
                                                          SYSDATE,
                                                          ln_sucursal_conta,
                                                          'N');
           end loop;
      END LOOP; --CON    
  END P_CONTABILIZA_OT;                                

----------- Procedimiento que graba las Otras Transacciones --------------------------------------------------------------
  PROCEDURE P_TRANSACCION_OT ( Pn_CodigoEmpresa       in Number,
                               Pn_Moneda              in Number,
                               Pn_CodigoConcepto      in Number,
                               Pn_CodigoTrx           in Number,
                               Pv_NumeroCmpte         in Varchar2,
                               Pd_Fecha               in Date,
                               Pn_ValorEfectivo       in Number,
                               Pn_ValorCheque         in Number,
                               Pv_Observaciones       in Varchar2,
                               Pv_Origen              in Varchar2,
                               Pv_Destino             in Varchar2,
                               Pn_CodigoSucursal      in Number,
                               Pn_CodigoAgencia       in Number,
                               Pv_Maquina             in Varchar2,
                               Pn_CodigoUsuario       in Number,   
                               Pn_SucursalSocio       in Number,   
                               Pn_NumeroTrx           out Number,        
                               Pv_CodigoError         in out Varchar2,
                               Pn_NumTransac          in Number default 0)
IS
    Lv_DebitoCredito Varchar2(1);
    Lv_DebitoCreditoR Varchar2(1);
    Lv_AfectaCaja    Varchar2(1);
    Lv_AfectaCajaR   Varchar2(1);
    Lv_Contabiliza   Varchar2(1);
    Lv_ContabilizaR  Varchar2(1);
    Ln_SaldoActual   Number;
    Lv_EstadoCuenta  Varchar2(1);
    Ln_NumeroTrx     Number := 0;
    Lv_Abreviado     Varchar2(15);
    Lv_AbreviadoR    Varchar2(15);
    Ln_Signo         Number;
    Ln_SignoR        Number;
    Ln_Total         Number := Pn_ValorEfectivo + Pn_ValorCheque;
    Ln_ValorRubro    Number := 0;
    Ln_TipoDoc       Number(10);
    Lv_ComConcepto   Varchar2(200);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number(4);
    Ln_CodigoRubro   Number(3);
    Ln_SaldoTotal    Number;
    Ln_SaldoDisp     Number; 
    Lv_CodigoError   Varchar2(200);
    LV_DESCRIPCION_BLOQUEO   Varchar2(200);
    Pn_GeneraContaAdministracion  number:=0;
    Lv_CuentaContableBanco varchar2(30):=null;
    Ln_IdTransa      Number:=0;
    Ln_ExisteRevOtTransac number:=0;
    Lv_Contabiliza_en_Linea VARCHAR2(1):='N';
    ln_sucursal_Contabiliza number:=100;
  BEGIN

    Lv_CuentaContableBanco := Pv_CodigoError;
    Pv_CodigoError := null;
    -- Llamar a Validacion
    dbms_output.put_line('inicio');
    Pv_CodigoError := null;
    Ln_NumeroTrx   := 0;

    SELECT secuencia3.nextval
    INTO   Ln_NumeroTrx
    FROM   sys.dual;
    if Ln_NumeroTrx = 0 then
       Pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
       return;
    end if;
    dbms_output.put_line('secuencia ok');
    Pn_NumeroTrx := Ln_NumeroTrx;

    --==============================================          
    --==============================================          
    --verifica si es q existe la transaccion para generar la contabilidad en los temporales o directos en el modulo contable
    begin
       select 'S' 
       INTO Lv_Contabiliza_en_Linea 
       from CONF_TRANSA_OT_CONTA_EN_LINEA
       where codigo_OT_transaccion=Pn_CodigoTrx
       and codigo_concepto_ot=Pn_CodigoConcepto;
    exception when no_data_found then
      Lv_Contabiliza_en_Linea:='N';
    end;  

    --para sacar la sucursal de las ventanillas
    if Lv_Contabiliza_en_Linea='S' then
      begin
        SELECT codigo_sucursal 
        into ln_sucursal_Contabiliza
        FROM sifv_ventanillas_sucursales
        where codigo_ventanilla=Pn_CodigoSucursal
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when others then
        ln_sucursal_Contabiliza:=Pn_CodigoSucursal;
      end;
    end if;        
    --==============================================          
    --==============================================  


    begin
      SELECT deb_cre, decode(deb_cre, 'C', 1, -1)
      INTO   Lv_DebitoCredito, Ln_Signo
      FROM   CONF_TRANSACCIONES_OT
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_ot_transaccion = Pn_CodigoTrx;
    exception when no_data_found then
      Pv_CodigoError := 'Atencion. No existe el Tipo de Transaccion ...';
      return;      
    end;
    dbms_output.put_line('con trx ok');

    begin
      SELECT abreviado, afecta_caja, contabiliza
      INTO   Lv_Abreviado, Lv_AfectaCaja, Lv_Contabiliza
      FROM   CONF_CODIGO_CONCEPTOS_TRAN_OT
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_ot_transaccion = Pn_CodigoTrx
      AND    codigo_concepto_ot    = Pn_CodigoConcepto;
    exception when no_data_found then
      Pv_CodigoError := 'Atencion. No existe el Concepto ...';
      return;      
    end;
    dbms_output.put_line('conceptos trx ok');

    begin
    INSERT INTO CAPTA_TRANSACCIONES_OT VALUES ( Ln_NumeroTrx,
                                        Pv_NumeroCmpte,
                                        sysdate,
                                        sysdate,
                                        Pn_CodigoUsuario,
                                        Lv_Abreviado,
                                        Lv_DebitoCredito,
                                        'N',
                                        Pn_CodigoTrx,
                                        nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0),
                                        nvl(Pn_ValorEfectivo,0),
                                        nvl(Pn_ValorCheque,0),
                                        Pn_CodigoConcepto,
                                        Pn_CodigoAgencia,
                                        0,   -- cuando se imprima libreta
                                        '.', -- cuando se imprima libreta
                                        nvl(Pv_Observaciones,'.'),
                                        Pn_Moneda,
                                        Pn_CodigoEmpresa,
                                        Pn_CodigoSucursal,
                                        Pv_Maquina,
                                        Lv_AfectaCaja,
                                        Pn_SucursalSocio,
                                        Pn_NumTransac );
    dbms_output.put_line('movimiento ok');
    EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError := sqlerrm;
    END;  
    --============================================
    --============================================
    --cambio 23-03-2021 autor:PV
    --PROCESO PARA GUARDAR EL CAMPO DE NUMERO DE TRANSACCIONES

    begin
      select count(*) 
      into Ln_ExisteRevOtTransac 
      from capta_param_transac_numtrac
      where codigo_ot_transaccion=Pn_CodigoTrx
      and codigo_concepto_ot=Pn_CodigoConcepto
      and codigo_empresa=Pn_CodigoEmpresa;
    exception when no_data_found then
      Ln_ExisteRevOtTransac:=0;
    end;
    
    --Se comenta la validacion porque todas las transacciones tienen reverso.
    --if Ln_ExisteRevOtTransac > 0 then
    /*  
      if Pn_NumTransac <= 0 then
        Pv_CodigoError:='Por favor ingrese el numero de transacciones para realizar el reverso.';
        return;
      end if;
      */  
        insert into capta_transac_num_ot_transac
        values
          (Pn_codigoempresa, Pn_codigosucursal, Pn_codigoagencia, Pn_codigousuario, 
           Ln_NumeroTrx, Pn_CodigoTrx, Pn_CodigoConcepto, Pd_Fecha, nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0), 
           Pn_NumTransac, nvl(Pv_Observaciones,'.'), Lv_DebitoCredito, 'P',null,null,null);
    
    
    --end if;        

    --============================================
    --============================================

    -- Contabilizacion
    dbms_output.put_line('voy a contabilizar ok');
    if Lv_Contabiliza = 'S' then
       --veo si es q es una transaccion con contabilizacion en administracion
       begin
        SELECT COUNT(*) 
        INTO Pn_GeneraContaAdministracion 
        FROM CONF_PROCESOS_CONTABLES_OT
        WHERE  codigo_empresa        = Pn_CodigoEmpresa
        AND    codigo_moneda         = Pn_Moneda
        AND    codigo_ot_transaccion    = Pn_CodigoTrx
        AND    codigo_concepto_ot       = Pn_CodigoConcepto;
       exception when no_data_found then
        Pn_GeneraContaAdministracion := 0;
       end;
       
       if Pn_GeneraContaAdministracion > 0 then  --genera la contabilizacion en Administracion
          --contabiliza en temporales                      
          IF Lv_Contabiliza_en_Linea = 'N' THEN         
            for pc in ( SELECT * FROM CONF_PROCESOS_CONTABLES_OT
                         WHERE  codigo_empresa        = Pn_CodigoEmpresa
                         AND    codigo_moneda         = Pn_Moneda
                         AND    codigo_ot_transaccion    = Pn_CodigoTrx
                         AND    codigo_concepto_ot       = Pn_CodigoConcepto)
            loop                         
                  if pc.codigo_contabiliza = 1 then
                      -- Efectua asiento contable de la oficina que utiliza la transaccion
                      PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA (Pn_CodigoTrx,
                                                                    0, -- Pn_ActividadFinanciera
                                                                    0, -- Pn_Producto,
                                                                    Pn_Moneda,
                                                                    0, -- Pn_TipoCliente,
                                                                    Pn_CodigoConcepto,
                                                                    Pn_CodigoSucursal,
                                                                    Pn_CodigoEmpresa,
                                                                    Pn_CodigoUsuario,
                                                                    Ln_NumeroTrx,
                                                                    Ln_Total,
                                                                    pc.codigo_proc_contable,
                                                                    Lv_CodigoError  );
                    if Lv_CodigoError is not null then
                        Pv_CodigoError := 'PROCESO CONTABILIZA: ' || Lv_CodigoError;
                        return;
                    end if;     
                  end if;  
                  
                  if pc.codigo_contabiliza = 2 then
                      begin 
                        select id_transa 
                        into Ln_IdTransa 
                        from CONF_CODIGO_CONCEPTOS_TRAN_OT
                        WHERE  codigo_empresa         = Pn_CodigoEmpresa
                        AND    codigo_moneda          = Pn_Moneda
                        AND    codigo_ot_transaccion  = Pn_CodigoTrx
                        AND    codigo_concepto_ot     = Pn_CodigoConcepto;
                      exception when no_data_found then
                        Ln_IdTransa := 0;
                      end;
                      if Ln_IdTransa = 14 then --solo para transacciones con cuentas bancarias 
                        begin                                      
                          INSERT INTO CAPTA_TRANSACCIONES_BANCOS VALUES ( Pn_NumeroTrx,
                                                                        Pn_CodigoEmpresa,
                                                                        Lv_CuentaContableBanco,--se utiliza pra recibir la cuenta contable del banco
                                                                        'Banco'
                                                                        );                                      
                        EXCEPTION WHEN OTHERS THEN
                          Pv_CodigoError := sqlerrm;
                        END;                                      
                      end if;
                      
                      begin
                        -- Efectua asiento contable en Administracion
                        PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA_ADMIN ( Pn_CodigoTrx,
                                                              0, -- Pn_ActividadFinanciera,
                                                              0, -- Pn_Producto,
                                                              Pn_Moneda,
                                                              0, -- Pn_TipoCliente,
                                                              Pn_CodigoConcepto,
                                                              Pn_CodigoSucursal,
                                                              Pn_CodigoEmpresa,
                                                              Pn_CodigoUsuario,
                                                              Ln_NumeroTrx,
                                                              Ln_Total,
                                                              pc.codigo_proc_contable,
                                                              Pn_CodigoSucursal,
                                                              Lv_CodigoError  );
                      if Lv_CodigoError is not null then
                          Pv_CodigoError := 'ERROR CONTABILIZA OT ADMIN: ' || Lv_CodigoError;
                          return;
                      end if;
                    exception when others then
                      Pv_CodigoError := 'Exception CONTABILIZA OT ADMIN: ' || sqlerrm;
                      return;
                    end;
                                               
                  end if;                             
            end loop;
          ELSE
             --contabiliza en linea, pasa los asientos directos al modulo de conta
                      
            for pc in ( SELECT * FROM CONF_PROCESOS_CONTABLES_OT
                         WHERE  codigo_empresa        = Pn_CodigoEmpresa
                         AND    codigo_moneda         = Pn_Moneda
                         AND    codigo_ot_transaccion    = Pn_CodigoTrx
                         AND    codigo_concepto_ot       = Pn_CodigoConcepto)
            loop                         
                  if pc.codigo_contabiliza = 1 then
                      -- Efectua asiento contable de la oficina que utiliza la transaccion
                        PK_GENERA_MOVIMIENTOS.P_CONTA_PROCCON_EN_LINEA (Pn_CodigoTrx,
                                                                        0, -- Pn_ActividadFinanciera
                                                                        0, -- Pn_Producto,
                                                                        Pn_Moneda,
                                                                        0, --Pn_TipoCliente,
                                                                        Pn_CodigoConcepto,
                                                                        ln_sucursal_Contabiliza,
                                                                        Pn_CodigoEmpresa,
                                                                        Ln_NumeroTrx,
                                                                        Ln_Total,
                                                                        pc.codigo_proc_contable,
                                                                        'CONTA EN LINEA',
                                                                        Lv_CodigoError  );
                      if Lv_CodigoError is not null then
                          Pv_CodigoError := Lv_CodigoError;
                          return;
                      end if;                           
                  end if;  
                  
                  if pc.codigo_contabiliza = 2 then
                      begin 
                        select id_transa 
                        into Ln_IdTransa 
                        from CONF_CODIGO_CONCEPTOS_TRAN_OT
                        WHERE  codigo_empresa         = Pn_CodigoEmpresa
                        AND    codigo_moneda          = Pn_Moneda
                        AND    codigo_ot_transaccion  = Pn_CodigoTrx
                        AND    codigo_concepto_ot     = Pn_CodigoConcepto;
                      exception when no_data_found then
                        Ln_IdTransa := 0;
                      end;
                      
                      if Ln_IdTransa = 14 then --solo para transacciones con cuentas bancarias 
                        begin                                      
                          INSERT INTO CAPTA_TRANSACCIONES_BANCOS VALUES ( Pn_NumeroTrx,
                                                                        Pn_CodigoEmpresa,
                                                                        Lv_CuentaContableBanco,--se utiliza pra recibir la cuenta contable del banco
                                                                        'Banco'
                                                                        );                                      
                        EXCEPTION WHEN OTHERS THEN
                          Pv_CodigoError := sqlerrm;
                        END;                                      
                      end if;
                      
                      -- Efectua asiento contable en Administracion
                      begin
                        PK_GENERA_MOVIMIENTOS.P_CONTA_PROCCON_ADMIN_EN_LINEA (Pn_CodigoTrx,
                                                                              0, -- Pn_ActividadFinanciera,
                                                                              0, -- Pn_Producto,
                                                                              Pn_Moneda,
                                                                              0, -- Pn_TipoCliente,
                                                                              Pn_CodigoConcepto,
                                                                              ln_sucursal_Contabiliza,
                                                                              Pn_CodigoEmpresa,
                                                                              Ln_NumeroTrx,
                                                                              Ln_Total,
                                                                              pc.codigo_proc_contable,
                                                                              ln_sucursal_Contabiliza,
                                                                              'CONTA EN LINEA',
                                                                              Lv_CodigoError  );
                      if Lv_CodigoError is not null then
                          Pv_CodigoError := 'ERROR CONTABILIZA OT ADMIN: ' || Lv_CodigoError;
                          return;
                      end if;
                    exception when others then
                      Pv_CodigoError := 'Exception CONTABILIZA OT ADMIN: ' || sqlerrm;
                      return;
                    end;
                                               
                  end if;                             
            end loop;
            
          END IF;  
       else  --genera solo en la oficina q elabora la transaccion
          if Lv_Contabiliza_en_Linea='N' then
              begin
                PK_GENERA_MOVIMIENTOS.P_CONTABILIZA_OT (Pn_CodigoTrx,
                                                        0, -- Pn_ActividadFinanciera,
                                                        0, -- Pn_Producto,
                                                        Pn_Moneda,
                                                        0, -- Pn_TipoCliente,
                                                        Pn_CodigoConcepto,
                                                        Pn_CodigoSucursal,
                                                        Pn_CodigoEmpresa,
                                                        Pn_CodigoUsuario,
                                                        Ln_NumeroTrx,
                                                        Ln_Total,
                                                        Lv_CodigoError );
                if Lv_CodigoError is not null then
                    Pv_CodigoError := 'ERROR CONTABILIZA OT OFICINA: ' || Lv_CodigoError;
                    return;
                end if; 
              exception when others then
                Pv_CodigoError := 'Exception CONTABILIZA OT OFICINA: ' || sqlerrm;
                return;
              end;
          else

              begin
                PK_GENERA_MOVIMIENTOS.P_CONTA_OT_EN_LINEA ( Pn_CodigoTrx,
                                                            0,--Pn_ActividadFinanciera,
                                                            0,--Pn_Producto,
                                                            Pn_Moneda,
                                                            0,--Pn_TipoCliente,
                                                            Pn_CodigoConcepto,
                                                            ln_sucursal_Contabiliza,
                                                            Pn_CodigoEmpresa,
                                                            Pn_CodigoUsuario,
                                                            Ln_NumeroTrx,
                                                            Ln_Total,
                                                            Lv_CodigoError );
                if Lv_CodigoError is not null then
                  Pv_CodigoError := Lv_CodigoError;
                  return;
                end if;                                                                             
              exception when others then
                Pv_CodigoError := 'Exception CONTABILIZA OT OFICINA: ' || sqlerrm;
                return;
              end;
          end if;
        end if;

      end if;
  EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError := 'ERROR GENERAL TRANSACCION OT 1 : ' || sqlerrm;
  END;  

----================================== Fin Proceso de Grabar Otras Transcciones ==============================================

--- NUEVO MIGUEL
  PROCEDURE P_TRANSA_AREGLO ( Pn_CodigoEmpresa       in Number,
                            Pn_ActividadFinanciera in Number,
                            Pn_TipoCliente         in Number,
                            Pn_Producto            in Number,
                            Pn_Moneda              in Number,
                            Pn_CodigoConcepto      in Number,
                            Pv_Cuenta              in Varchar2,
                            Pv_Cedula              in Varchar2,
                            Pn_CodigoTrx           in Number,
                            Pv_NumeroCmpte         in Varchar2,
                            Pn_ValorEfectivo       in Number,
                            Pn_ValorCheque         in Number,
                            Pv_Observaciones       in Varchar2,
                            Pn_CodigoSucursal      in Number,
                            Pn_CodigoAgencia       in Number, 
                            Pv_Maquina             in Varchar2,
                            Pn_CodigoUsuario       in Number,
                            Pn_SucursalSocio       in Number,                            
                            Pn_NumeroTrx              out Number,
                            Pv_CodigoError            out Varchar2 )
  IS
    Lv_DebitoCredito Varchar2(1);
    Lv_DebitoCreditoR Varchar2(1);
    Lv_AfectaCaja    Varchar2(1);
    Lv_AfectaCajaR   Varchar2(1);
    Lv_Contabiliza   Varchar2(1);
    Lv_ContabilizaR  Varchar2(1);
    Ln_SaldoActual   Number;
    Lv_EstadoCuenta  Varchar2(1);
    Ln_NumeroTrx     Number := 0;
    Lv_Abreviado     Varchar2(15);
    Lv_AbreviadoR    Varchar2(15);
    Ln_Signo         Number;
    Ln_SignoR        Number;
    Ln_Total         Number := Pn_ValorEfectivo + Pn_ValorCheque;
    Ln_ValorRubro    Number := 0;
    Ln_TipoDoc       Number(10);
    Lv_ComConcepto   Varchar2(200);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number(4); 
    Ln_CodigoRubro   Number(3);
    Ln_SaldoTotal    Number;
    Ln_SaldoDisp     Number; 
    Lv_CodigoError   Varchar2(200);
    LV_DESCRIPCION_BLOQUEO   Varchar2(200);
    Ln_CodigoBloqueo Number;
    /*
    CURSOR c_secuencia IS
           SELECT secuencia
           FROM   CONF_SECUENCIAS_SISTEMA
           WHERE  codigo_secuencia = 3
           AND    codigo_empresa   = Pn_CodigoEmpresa
           FOR UPDATE OF secuencia;
    */       
  BEGIN
    -- Llamar a Validacion
    --dbms_output.put_line('inicio');
    Pv_CodigoError := null;
    Ln_NumeroTrx   := 0;
    /*
    for s in c_secuencia loop
         Ln_NumeroTrx := s.secuencia + 1;
         UPDATE CONF_SECUENCIAS_SISTEMA
         SET    secuencia = Ln_NumeroTrx
         WHERE  current of c_secuencia;
    end loop;
    */
    SELECT secuencia3.nextval
    INTO   Ln_NumeroTrx
    FROM   sys.dual;
    if Ln_NumeroTrx = 0 then
       Pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
       return;
    end if;
    --dbms_output.put_line('secuencia ok');
    Pn_NumeroTrx := Ln_NumeroTrx;
    begin
      SELECT deb_cre, decode(deb_cre, 'C', 1, -1)
      INTO   Lv_DebitoCredito, Ln_Signo
      FROM   CONF_TRANSACCIONES_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx;
    exception when no_data_found then
      Pv_CodigoError := 'Atencion. No existe el Tipo de Transaccion ...';
      return;      
    end;
    --dbms_output.put_line('con trx ok');
    begin
      SELECT abreviado, afecta_caja, contabiliza
      INTO   Lv_Abreviado, Lv_AfectaCaja, Lv_Contabiliza
      FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx
      AND    codigo_concepto       = Pn_CodigoConcepto;
    exception when no_data_found then
      Pv_CodigoError := 'Atencion. No existe el Concepto ...';
      return;      
    end;
    --dbms_output.put_line('conceptos trx ok');
    --dbms_output.put_line('va actualizar #cta: ' || pv_cuenta || ' Prod: ' || Pn_producto);
    begin
      SELECT cuen_saldo_total, cuen_saldo_disp
      INTO   Ln_SaldoTotal, Ln_SaldoDisp
      FROM   CAPTA_CUENTAS_SOCIOS
      WHERE  cuen_numero_cuenta    = Pv_Cuenta
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_estado         = 1
      AND    codigo_producto       = Pn_Producto
      AND    codigo_empresa        = Pn_CodigoEmpresa;   
    exception when no_data_found then
      Pv_CodigoError := 'No existe cuenta #cta: ' || pv_cuenta || ' Prod: ' || Pn_producto || ' Con estado=1';
      return;
    end;
    
    
    --dbms_output.put_line('cuenta ok');

    INSERT INTO CAPTA_TRANSACCIONES_TN VALUES ( Ln_NumeroTrx,
                                     Pv_Cuenta,
                                     Pv_NumeroCmpte,
                                     sysdate,
                                     sysdate,
                                     Pn_CodigoUsuario,
                                     Lv_Abreviado,
                                     Lv_DebitoCredito,
                                     'N',
                                     Pn_CodigoTrx,
                                     nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0),
                                     nvl(Pn_ValorEfectivo,0),
                                     nvl(Pn_ValorCheque,0),
                                     Pn_Producto,
                                     Pn_CodigoAgencia,
                                     0,   -- cuando se imprima libreta
                                     '.', -- cuando se imprima libreta
                                     nvl(Pv_Observaciones,'.'),
                                     Pn_Moneda,
                                     Pn_CodigoEmpresa,
                                     Pn_CodigoSucursal,
                                     Pn_TipoCliente,
                                     Pn_ActividadFinanciera,
                                     Pn_CodigoConcepto,
                                     Pv_Maquina,
                                     Lv_AfectaCaja,
                                     Ln_SaldoTotal );
    
    -- dbms_output.put_line('movimiento ok');
    
    --Si el valor del cheque es mayor a 0 agrego en cuentas bloqueadas el motivo  
    --Antes de crear primero verificar que si existe el codigo de bloqueo 1 y si existe sumar el total de cheques en valor.  
    if ( Pn_ValorCheque * Ln_Signo ) > 0 then
         SELECT DESCRIPCION 
         INTO   LV_DESCRIPCION_BLOQUEO 
         FROM   CAPTA_CONCEPTOS_BLOQUEOS 
         WHERE  CODIGO_BLOQUEO=1;      
         UPDATE CAPTA_CUENTAS_BLOQUEADAS SET valor_bloqueo = nvl(valor_bloqueo,0) + ( Pn_ValorCheque * Ln_Signo )
         WHERE  cuen_numero_cuenta    = Pv_Cuenta
         AND    codigo_bloqueo        = 1
         AND    codigo_moneda         = Pn_Moneda
         AND    codigo_producto       = Pn_Producto
         AND    codigo_act_financiera = Pn_ActividadFinanciera
         AND    codigo_empresa        = Pn_CodigoEmpresa
         AND    codigo_tipo_cli       = Pn_TipoCliente;
         if sql%notfound then
            INSERT INTO CAPTA_CUENTAS_BLOQUEADAS VALUES ( Pn_Producto,
                                                    Pn_Moneda,
                                                    Pn_CodigoEmpresa,
                                                    Pn_ActividadFinanciera,
                                                    Pv_Cuenta,
                                                    sysdate,
                                                    null,
                                                    sysdate,
                                                    1,
                                                    LV_DESCRIPCION_BLOQUEO,
                                                    Pn_ValorCheque * Ln_Signo,
                                                    Pn_TipoCliente );
         end if;
    end if;
    for r in ( SELECT codigo_regla, val_porc_rubro, Valor_Rubro, codigo_transaccion_rubro, codigo_concepto_transa_rubro,
                      mod_valor_rubro, cli_cont_rubro, tipo_ingegr_rubro
               FROM   CONF_RUBROS_TRANSAC_CAPTA
               WHERE  codigo_transaccion    = Pn_CodigoTrx
               AND    codigo_empresa        = Pn_CodigoEmpresa
               AND    codigo_producto       = Pn_Producto
               AND    codigo_act_financiera = Pn_ActividadFinanciera
               AND    codigo_moneda         = Pn_Moneda
               AND    codigo_concepto       = Pn_CodigoConcepto
               --AND    codigo_tipo_cli       = Pn_TipoCliente
                ) loop
               for rd in ( SELECT * 
                          FROM   CONF_DETALLE_REGLAS_CALC_RUB
                          WHERE  codigo_regla   = r.codigo_regla
                          AND    codigo_empresa = Pn_CodigoEmpresa ) loop
                   null;
               end loop;
    --           dbms_output.put_line('bucle ok');
               if r.val_porc_rubro = 'V' then
                   Ln_ValorRubro := r.valor_rubro;
               end if;
               if r.val_porc_rubro = 'P' then
                   Ln_ValorRubro := Ln_Total * r.val_porc_rubro / 100;
               end if;
--               if r.mod_valor_rubro = 'S' then
--                   Ln_ValorRubro := Pn_ValorRubroDigitado;
--               end if;
               if r.cli_cont_rubro = 'C' then
                     Ln_ValorRubro := 0;   -- Pendiente segun documento
               end if;
               if r.cli_cont_rubro = 'S' then
                  begin
                    SELECT deb_cre, decode(deb_cre, 'C', 1, -1)
                    INTO   Lv_DebitoCreditoR, Ln_SignoR
                    FROM   CONF_TRANSACCIONES_TN
                    WHERE  codigo_empresa        = Pn_CodigoEmpresa
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_tipo_cli       = Pn_TipoCliente
                    AND    codigo_transaccion    = r.codigo_transaccion_rubro;
                  exception when no_data_found then
                    Pv_CodigoError := 'Atencion. No existe el Tipo de Transaccion ...';
                    return;      
                  end;
                  
                  begin
                    SELECT abreviado, afecta_caja, contabiliza
                    INTO   Lv_AbreviadoR, Lv_AfectaCajaR, Lv_ContabilizaR
                    FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
                    WHERE  codigo_empresa        = Pn_CodigoEmpresa
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_tipo_cli       = Pn_TipoCliente
                    AND    codigo_transaccion    = r.codigo_transaccion_rubro
                    AND    codigo_concepto       = r.codigo_concepto_transa_rubro;
                  exception when no_data_found then
                    Pv_CodigoError := 'Atencion. No tiene definido contabilizacion para rubro ...';
                    --return;      
                    Pv_CodigoError:=null;
                  end;

                  BEGIN
                    SELECT cuen_saldo_total
                    INTO   Ln_SaldoTotal
                    FROM   CAPTA_CUENTAS_SOCIOS
                    WHERE  cuen_numero_cuenta    = Pv_Cuenta
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_estado         = 1
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_empresa        = Pn_CodigoEmpresa;     
                  EXCEPTION WHEN NO_DATA_FOUND THEN
                    dbms_output.put_line('No existe cuenta '||Pv_Cuenta||' '||Pn_Producto);
                  END;

                  INSERT INTO CAPTA_TRANSACCIONES_TN VALUES ( Ln_NumeroTrx,
                                                   Pv_Cuenta,
                                                   Pv_NumeroCmpte,
                                                   sysdate,
                                                   sysdate,
                                                   Pn_CodigoUsuario,
                                                   Lv_AbreviadoR,
                                                   Lv_DebitoCreditoR,
                                                   'N',
                                                   r.codigo_transaccion_rubro,
                                                   Ln_ValorRubro,
                                                   Ln_ValorRubro,
                                                   0,
                                                   Pn_Producto,
                                                   Pn_CodigoAgencia,
                                                   0,   -- cuando se imprima libreta
                                                   '.', -- cuando se imprima libreta
                                                   nvl(Pv_Observaciones,'.'),
                                                   Pn_Moneda,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoSucursal,
                                                   Pn_TipoCliente,
                                                   Pn_ActividadFinanciera,
                                                   r. codigo_concepto_transa_rubro,
                                                   Pv_Maquina,
                                                   Lv_AfectaCajaR,
                                                   Ln_SaldoTotal );
      --         dbms_output.put_line('movimientos 2 ok');                                                   
              -- Contabiliza rubro 
                   if Lv_ContabilizaR = 'S' then
                      PK_GENERA_MOVIMIENTOS.P_CONTABILIZA ( r.codigo_transaccion_rubro,
                                                     Pn_ActividadFinanciera,
                                                     Pn_Producto,
                                                     Pn_Moneda,
                                                     Pn_TipoCliente,
                                                     r.codigo_concepto_transa_rubro,
                                                     Pn_CodigoSucursal,
                                                     Pn_CodigoEmpresa,
                                                     Pn_CodigoUsuario,
                                                     Ln_NumeroTrx,
                                                     Ln_ValorRubro,
                                                     Lv_CodigoError );
                       if Lv_CodigoError is not null then
                           Pv_CodigoError := Lv_CodigoError;
                           return;
                       end if;                                                     
                  end if;
               end if;
    end loop;
    -- Contabilizacion
    -- dbms_output.put_line('voy a contabilizar ok');
    if Lv_Contabiliza = 'S' then
       if Pn_CodigoSucursal <> Pn_SucursalSocio then
           for pc in ( SELECT * FROM CONF_PROCESOS_CONTABLES_TN
                       WHERE  codigo_empresa        = Pn_CodigoEmpresa
                       AND    codigo_moneda         = Pn_Moneda
                       AND    codigo_act_financiera = Pn_ActividadFinanciera
                       AND    codigo_producto       = Pn_Producto
                       AND    codigo_transaccion    = Pn_CodigoTrx
                       AND    codigo_concepto       = Pn_CodigoConcepto
                       AND    codigo_tipo_cli       = Pn_TipoCliente ) loop
                if pc.tipo = 1 then
                    -- Efectua asiento contable de la oficina que utiliza la transaccion
                    PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                          Pn_ActividadFinanciera,
                                                          Pn_Producto,
                                                          Pn_Moneda,
                                                          Pn_TipoCliente,
                                                          Pn_CodigoConcepto,
                                                          Pn_CodigoSucursal,
                                                          Pn_CodigoEmpresa,
                                                          Pn_CodigoUsuario,
                                                          Ln_NumeroTrx,
                                                          Ln_Total,
                                                          pc.codigo_proc_contable,
                                                          Lv_CodigoError  );
                  if Lv_CodigoError is not null then
                      Pv_CodigoError := Lv_CodigoError;
                      return;
                  end if;                           
                end if;         
                if pc.tipo = 2 then
                    -- Efectua asiento contable de la oficina donde corresponde el socio
                    PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                          Pn_ActividadFinanciera,
                                                          Pn_Producto,
                                                          Pn_Moneda,
                                                          Pn_TipoCliente,
                                                          Pn_CodigoConcepto,
                                                          Pn_SucursalSocio,
                                                          Pn_CodigoEmpresa,
                                                          Pn_CodigoUsuario,
                                                          Ln_NumeroTrx,
                                                          Ln_Total,
                                                          pc.codigo_proc_contable,
                                                          Lv_CodigoError  );
                  if Lv_CodigoError is not null then
                      Pv_CodigoError := Lv_CodigoError;
                      return;
                  end if;                           
                end if;                             
          end loop;
       else
          PK_GENERA_MOVIMIENTOS.P_CONTABILIZA ( Pn_CodigoTrx,
                                         Pn_ActividadFinanciera,
                                         Pn_Producto,
                                         Pn_Moneda,
                                         Pn_TipoCliente,
                                         Pn_CodigoConcepto,
                                         Pn_CodigoSucursal,
                                         Pn_CodigoEmpresa,
                                         Pn_CodigoUsuario,
                                         Ln_NumeroTrx,
                                         Ln_Total,
                                         Lv_CodigoError );
          if Lv_CodigoError is not null then
              Pv_CodigoError := Lv_CodigoError;
              return;
          end if;                                                     
        end if;
    end if;
  EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError := sqlerrm;
  END;
---==================================== Fin MIGUEL ======================================
--************************************Nuevas Caontabilizaciones Plazo Fijo**************************************
   PROCEDURE P_PROC_CONTAB_ENTREGA_PF ( Pn_CodigoTransaccion       in Number,
                                      Pn_ActividadFinanciera     in Number,
                                      Pn_Producto                in Number,
                                      Pn_Moneda                  in Number,
                                      Pn_TipoCliente             in Number,
                                      Pn_CodigoConcepto          in Number,
                                      Pn_CodigoSucursal          in Number,
                                      Pn_CodigoEmpresa           in Number,
                                      Pn_CodigoUsuario           in Number,                             
                                      Pn_CodigoTrx               in Number,
                                      Pn_ValorRubro              in Number,                             
                                      Pn_CodigoProcContable      in Number,
                                      Pn_CodigoMovimiento        in Number,
                                      Pd_FechaMovimiento         in Date,
                                      Pv_CodigoError                out Varchar2 ) is
    Ln_TipoDoc       Number;
    Lv_ComConcepto   Varchar2(400);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number; 
    Ln_CodigoRubro   Number;
    Ln_Cantidad      Number := 0;    
   BEGIN
      Pv_CodigoError := NULL;
      begin
       SELECT tip_doc_codigo, com_concepto, com_estado, null, per_codigo, null
       INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
       FROM   CONF_CABECERA_PROCESOS_CONTA
       WHERE  codigo_proc_contable = Pn_CodigoProcContable
       AND    codigo_moneda        = Pn_Moneda
       AND    codigo_empresa       = Pn_CodigoEmpresa;
      exception when no_data_found then
         Pv_CodigoError := 'No existe definido cabecera de proceso comprobantes '||Pn_CodigoProcContable;
         return;
      end;
     begin
       INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                   trim(Lv_ComConcepto),
                                                   Lv_ComEstado,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoTransaccion,
                                                   Pn_ActividadFinanciera,
                                                   Pn_Producto,
                                                   Lv_RubroOTrx,
                                                   Ln_CodigoRubro,
                                                   Pn_Moneda,
                                                   Pn_TipoCliente,
                                                   Pn_CodigoConcepto,
                                                   Ln_PerCodigo,
                                                   Pn_CodigoUsuario,
                                                   Pn_CodigoTrx,
                                                   Pd_FechaMovimiento,
                                                   Pn_CodigoSucursal );
     exception when others then
         dbms_output.put_line(Ln_TipoDoc||'*'||
                                                   trim(Lv_ComConcepto)||'*'||
                                                   Lv_ComEstado||'*'||
                                                   Pn_CodigoEmpresa||'*'||
                                                   Pn_CodigoTransaccion||'*'||
                                                   Pn_ActividadFinanciera||'*'||
                                                   Pn_Producto||'*'||
                                                   Lv_RubroOTrx||'*'||
                                                   Ln_CodigoRubro||'*'||
                                                   Pn_Moneda||'*'||
                                                   Pn_TipoCliente||'*'||
                                                   Pn_CodigoConcepto||'*'||
                                                   Ln_PerCodigo||'*'||
                                                   Pn_CodigoUsuario||'*'||
                                                   Pn_CodigoTrx||'*'||
                                                   Pd_FechaMovimiento||'*'||
                                                   Pn_CodigoSucursal||'*'||Pn_CodigoMovimiento);
         Pv_CodigoError := 'Atencion. Error cab cmpte'||sqlerrm;
         return;
     end;

     for conta in ( SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                    WHERE  codigo_proc_contable = Pn_CodigoProcContable
                    AND    codigo_moneda        = Pn_Moneda
                    AND    codigo_empresa       = Pn_CodigoEmpresa order by numero_linea) loop
         Ln_Cantidad := Ln_Cantidad + 1;
         INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 1,-- guardo este campo con 1 cuando corresponde a proceso contable conta.com_reingreso,
                                                    conta.tip_cue_codigo,
                                                    conta.cue_codigo,
                                                    conta.com_concepto,
                                                    conta.com_cre_deb,
                                                    conta.com_compromiso,
                                                    conta.com_deven_ga,
                                                    conta.com_deven_in,
                                                    conta.numero_linea,
                                                    Pn_CodigoEmpresa,
                                                    Pn_CodigoProcContable, -- se guarda el codigo del proceso contable Pn_CodigoTransaccion,
                                                    Pn_ActividadFinanciera,
                                                    Pn_Producto,
                                                    null,
                                                    conta.codigo_moneda,
                                                    Pn_CodigoConcepto, 
                                                    Pn_TipoCliente,
                                                    conta.per_codigo,
                                                    Pn_CodigoTrx, 
                                                    Pn_ValorRubro,
                                                    Pd_FechaMovimiento,
                                                    Pn_CodigoSucursal,
                                                    'N');
     end loop;
     Ln_Cantidad := Ln_Cantidad + 1;
     if Ln_Cantidad = 0 then
         Pv_CodigoError := 'No existe detalle de procesos contables ';
         return;
     end if;
   END;                                      
-------------------------------------------------------

  PROCEDURE P_TRANSF_CUENTAS_SOCIOS ( Pn_CodigoEmpresa       in Number,
                                              Pn_ActividadFinanciera in Number,
                                              Pn_TipoCliente         in Number,
                                              Pn_Producto            in Number,
                                              Pn_Moneda              in Number,
                                              Pn_CodigoConcepto      in Number,
                                              Pv_Cuenta              in Varchar2,
                                              Pv_Cedula              in Varchar2,
                                              Pn_CodigoTrx           in Number,
                                              Pv_NumeroCmpte         in Varchar2,
                                              Pn_ValorEfectivo       in Number,
                                              Pn_ValorCheque         in Number,
                                              Pv_Observaciones       in Varchar2,
                                              Pn_CodigoSucursal      in Number,
                                              Pn_CodigoAgencia       in Number, 
                                              Pv_Maquina             in Varchar2,
                                              Pn_CodigoUsuario       in Number,
                                              Pn_SucursalSocio       in Number,                            
                                              Pn_NumeroTrx           out Number,
                                              Pv_FormaConta          in Varchar2,
                                              Pv_CodigoError         in out Varchar2 )
  IS
    Lv_DebitoCredito Varchar2(1);
    Lv_DebitoCreditoR Varchar2(1);
    Lv_AfectaCaja    Varchar2(1);
    Lv_AfectaCajaR   Varchar2(1);
    Lv_Contabiliza   Varchar2(1);
    Lv_ContabilizaR  Varchar2(1);
    Ln_SaldoActual   Number;
    Lv_EstadoCuenta  Varchar2(1);
    Ln_NumeroTrx     Number := 0;
    Lv_Abreviado     Varchar2(15);
    Lv_AbreviadoR    Varchar2(15);
    Ln_Signo         Number;
    Ln_SignoR        Number;
    Ln_Total         Number := Pn_ValorEfectivo + Pn_ValorCheque;
    Ln_ValorRubro    Number := 0;
    Ln_TipoDoc       Number(10);
    Lv_ComConcepto   Varchar2(200);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number(4); 
    Ln_CodigoRubro   Number(3);
    Ln_SaldoTotal    Number;
    Ln_SaldoDisp     Number; 
    Lv_CodigoError   Varchar2(200);
    LV_DESCRIPCION_BLOQUEO   Varchar2(200);
    Ln_CodigoBloqueo Number;
    ln_codigo_proc_contable NUMBER:=0;
    Ln_IdTransa      Number:=0;
    Lv_CuentaContableBanco varchar2(30):=null;
    LN_FORZAR_CONTABILIZACION  number:=0;
  BEGIN
    -- Llamar a Validacion
    --dbms_output.put_line('inicio');
    Lv_CuentaContableBanco := Pv_CodigoError;
    Pv_CodigoError := null;
    Ln_NumeroTrx   := 0;
    /*
    for s in c_secuencia loop
         Ln_NumeroTrx := s.secuencia + 1;
         UPDATE CONF_SECUENCIAS_SISTEMA
         SET    secuencia = Ln_NumeroTrx
         WHERE  current of c_secuencia;
    end loop;
    */
    SELECT secuencia3.nextval
    INTO   Ln_NumeroTrx
    FROM   sys.dual;
    if Ln_NumeroTrx = 0 then
       Pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
       return;
    end if;
    --dbms_output.put_line('secuencia ok');
    Pn_NumeroTrx := Ln_NumeroTrx;
    begin
      SELECT deb_cre, decode(deb_cre, 'C', 1, -1)
      INTO   Lv_DebitoCredito, Ln_Signo
      FROM   CONF_TRANSACCIONES_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx;
    exception when no_data_found then
      Pv_CodigoError := 'Atencion. No existe el Tipo de Transaccion ...';
      return;      
    end;
    --dbms_output.put_line('con trx ok');
    begin
      SELECT abreviado, afecta_caja, contabiliza
      INTO   Lv_Abreviado, Lv_AfectaCaja, Lv_Contabiliza
      FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx
      AND    codigo_concepto       = Pn_CodigoConcepto;
    exception when no_data_found then
      Pv_CodigoError := 'Atencion. No existe el Concepto ...';
      return;      
    end;
    --dbms_output.put_line('conceptos trx ok');
    --dbms_output.put_line('va actualizar #cta: ' || pv_cuenta || ' Prod: ' || Pn_producto);
    begin
      SELECT cuen_saldo_total, cuen_saldo_disp
      INTO   Ln_SaldoTotal, Ln_SaldoDisp
      FROM   CAPTA_CUENTAS_SOCIOS
      WHERE  cuen_numero_cuenta    = Pv_Cuenta
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_moneda         = Pn_Moneda
--      AND    codigo_estado         = 1
      AND    codigo_producto       = Pn_Producto
      AND    codigo_empresa        = Pn_CodigoEmpresa;   
    exception when no_data_found then
      Pv_CodigoError := 'No existe cuenta #cta: ' || pv_cuenta || ' Prod: ' || Pn_producto || ' Con estado=1';
      return;
    end;
    
    if Ln_SaldoDisp < 0 then
       Pv_CodigoError := 'Atencion.. Saldo no Disponible ...' || pv_cuenta || '  ' || Pn_producto || ' ' || to_char(Ln_SaldoDisp) ;
       return;
    end if;
    
    --dbms_output.put_line('cuenta ok');

    INSERT INTO CAPTA_TRANSACCIONES_TN VALUES ( Ln_NumeroTrx,
                                     Pv_Cuenta,
                                     Pv_NumeroCmpte,
                                     sysdate,
                                     sysdate,
                                     Pn_CodigoUsuario,
                                     Lv_Abreviado,
                                     Lv_DebitoCredito,
                                     'N',
                                     Pn_CodigoTrx,
                                     nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0),
                                     nvl(Pn_ValorEfectivo,0),
                                     nvl(Pn_ValorCheque,0),
                                     Pn_Producto,
                                     Pn_CodigoAgencia,
                                     0,   -- cuando se imprima libreta
                                     '.', -- cuando se imprima libreta
                                     nvl(Pv_Observaciones,'.'),
                                     Pn_Moneda,
                                     Pn_CodigoEmpresa,
                                     Pn_CodigoSucursal,
                                     Pn_TipoCliente,
                                     Pn_ActividadFinanciera,
                                     Pn_CodigoConcepto,
                                     Pv_Maquina,
                                     Lv_AfectaCaja,
                                     Ln_SaldoTotal );
    
    -- dbms_output.put_line('movimiento ok');
    
    --Si el valor del cheque es mayor a 0 agrego en cuentas bloqueadas el motivo  
    --Antes de crear primero verificar que si existe el codigo de bloqueo 1 y si existe sumar el total de cheques en valor.  
    if ( Pn_ValorCheque * Ln_Signo ) > 0 then
         SELECT DESCRIPCION 
         INTO   LV_DESCRIPCION_BLOQUEO 
         FROM   CAPTA_CONCEPTOS_BLOQUEOS 
         WHERE  CODIGO_BLOQUEO=1;      
         UPDATE CAPTA_CUENTAS_BLOQUEADAS SET valor_bloqueo = nvl(valor_bloqueo,0) + ( Pn_ValorCheque * Ln_Signo )
         WHERE  cuen_numero_cuenta    = Pv_Cuenta
         AND    codigo_bloqueo        = 1
         AND    codigo_moneda         = Pn_Moneda
         AND    codigo_producto       = Pn_Producto
         AND    codigo_act_financiera = Pn_ActividadFinanciera
         AND    codigo_empresa        = Pn_CodigoEmpresa
         AND    codigo_tipo_cli       = Pn_TipoCliente;
         if sql%notfound then
            INSERT INTO CAPTA_CUENTAS_BLOQUEADAS VALUES ( Pn_Producto,
                                                    Pn_Moneda,
                                                    Pn_CodigoEmpresa,
                                                    Pn_ActividadFinanciera,
                                                    Pv_Cuenta,
                                                    sysdate,
                                                    null,
                                                    sysdate,
                                                    1,
                                                    LV_DESCRIPCION_BLOQUEO,
                                                    Pn_ValorCheque * Ln_Signo,
                                                    Pn_TipoCliente );
         end if;
    end if;
    for r in ( SELECT codigo_regla, val_porc_rubro, Valor_Rubro, codigo_transaccion_rubro, codigo_concepto_transa_rubro,
                      mod_valor_rubro, cli_cont_rubro, tipo_ingegr_rubro
               FROM   CONF_RUBROS_TRANSAC_CAPTA
               WHERE  codigo_transaccion    = Pn_CodigoTrx
               AND    codigo_empresa        = Pn_CodigoEmpresa
               AND    codigo_producto       = Pn_Producto
               AND    codigo_act_financiera = Pn_ActividadFinanciera
               AND    codigo_moneda         = Pn_Moneda
               AND    codigo_concepto       = Pn_CodigoConcepto
               --AND    codigo_tipo_cli       = Pn_TipoCliente 
               ) loop
               for rd in ( SELECT * 
                          FROM   CONF_DETALLE_REGLAS_CALC_RUB
                          WHERE  codigo_regla   = r.codigo_regla
                          AND    codigo_empresa = Pn_CodigoEmpresa ) loop
                   null;
               end loop;
    --           dbms_output.put_line('bucle ok');
               if r.val_porc_rubro = 'V' then
                   Ln_ValorRubro := r.valor_rubro;
               end if;
               if r.val_porc_rubro = 'P' then
                   Ln_ValorRubro := Ln_Total * r.val_porc_rubro / 100;
               end if;
--               if r.mod_valor_rubro = 'S' then
--                   Ln_ValorRubro := Pn_ValorRubroDigitado;
--               end if;
               if r.cli_cont_rubro = 'C' then
                     Ln_ValorRubro := 0;   -- Pendiente segun documento
               end if;
               if r.cli_cont_rubro = 'S' then
                  begin
                    SELECT deb_cre, decode(deb_cre, 'C', 1, -1)
                    INTO   Lv_DebitoCreditoR, Ln_SignoR
                    FROM   CONF_TRANSACCIONES_TN
                    WHERE  codigo_empresa        = Pn_CodigoEmpresa
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_tipo_cli       = Pn_TipoCliente
                    AND    codigo_transaccion    = r.codigo_transaccion_rubro;
                  exception when no_data_found then
                    Pv_CodigoError := 'Atencion. No existe el Tipo de Transaccion ...';
                    return;      
                  end;
                  
                  begin
                    SELECT abreviado, afecta_caja, contabiliza
                    INTO   Lv_AbreviadoR, Lv_AfectaCajaR, Lv_ContabilizaR
                    FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
                    WHERE  codigo_empresa        = Pn_CodigoEmpresa
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_tipo_cli       = Pn_TipoCliente
                    AND    codigo_transaccion    = r.codigo_transaccion_rubro
                    AND    codigo_concepto       = r.codigo_concepto_transa_rubro;
                  exception when no_data_found then
                    Pv_CodigoError := 'Atencion. No tiene definido contabilizacion para rubro ...';
                    Pv_CodigoError:=null;
                    --return;      
                  end;

                  
                  BEGIN
                    SELECT cuen_saldo_total
                    INTO   Ln_SaldoTotal
                    FROM   CAPTA_CUENTAS_SOCIOS
                    WHERE  cuen_numero_cuenta    = Pv_Cuenta
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_estado         = 1
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_empresa        = Pn_CodigoEmpresa;     
                  EXCEPTION WHEN NO_DATA_FOUND THEN
                    dbms_output.put_line('No existe cuenta '||Pv_Cuenta||' '||Pn_Producto);
                  END;

                  INSERT INTO CAPTA_TRANSACCIONES_TN VALUES ( Ln_NumeroTrx,
                                                   Pv_Cuenta,
                                                   Pv_NumeroCmpte,
                                                   sysdate,
                                                   sysdate,
                                                   Pn_CodigoUsuario,
                                                   Lv_AbreviadoR,
                                                   Lv_DebitoCreditoR,
                                                   'N',
                                                   r.codigo_transaccion_rubro,
                                                   Ln_ValorRubro,
                                                   Ln_ValorRubro,
                                                   0,
                                                   Pn_Producto,
                                                   Pn_CodigoAgencia,
                                                   0,   -- cuando se imprima libreta
                                                   '.', -- cuando se imprima libreta
                                                   nvl(Pv_Observaciones,'.'),
                                                   Pn_Moneda,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoSucursal,
                                                   Pn_TipoCliente,
                                                   Pn_ActividadFinanciera,
                                                   r. codigo_concepto_transa_rubro,
                                                   Pv_Maquina,
                                                   Lv_AfectaCajaR,
                                                   Ln_SaldoTotal );
      --         dbms_output.put_line('movimientos 2 ok');                                                   
              -- Contabiliza rubro 
                   if Lv_ContabilizaR = 'S' then
                      PK_GENERA_MOVIMIENTOS.P_CONTABILIZA ( r.codigo_transaccion_rubro,
                                                             Pn_ActividadFinanciera,
                                                             Pn_Producto,
                                                             Pn_Moneda,
                                                             Pn_TipoCliente,
                                                             r.codigo_concepto_transa_rubro,
                                                             Pn_CodigoSucursal,
                                                             Pn_CodigoEmpresa,
                                                             Pn_CodigoUsuario,
                                                             Ln_NumeroTrx,
                                                             Ln_ValorRubro,
                                                             Lv_CodigoError );
                       if Lv_CodigoError is not null then
                           Pv_CodigoError := Lv_CodigoError;
                           return;
                       end if;                                                     
                  end if;
               end if;
    end loop;
    
          
    begin 
      select id_transa into Ln_IdTransa from conf_codigo_conceptos_tran_tn
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_producto       = Pn_Producto
      AND    codigo_transaccion    = Pn_CodigoTrx
      AND    codigo_concepto       = Pn_CodigoConcepto
      AND    codigo_tipo_cli       = Pn_TipoCliente;
    exception when no_data_found then
      Ln_IdTransa := 0;
    end;
    if Ln_IdTransa = 14 then --solo para transacciones con cuentas bancarias 
      begin                                      
        INSERT INTO CAPTA_TRANSACCIONES_BANCOS VALUES ( Pn_NumeroTrx,
                                                      Pn_CodigoEmpresa,
                                                      Lv_CuentaContableBanco,--se utiliza pra recibir la cuenta contable del banco
                                                      'Banco'
                                                      );                                      
      EXCEPTION WHEN OTHERS THEN
        Pv_CodigoError := sqlerrm;
      END;                                      
    end if;
    -- Contabilizacion
    if Lv_Contabiliza = 'S' then
       if Pv_FormaConta='S'  then  --CUANDO ES S CONTABILIZA CON EL ASIENTO ADICIONAL EN LA 0
           for pc in ( SELECT * FROM CONF_PROCESOS_CONTABLES_TN
                       WHERE  codigo_empresa        = Pn_CodigoEmpresa
                       AND    codigo_moneda         = Pn_Moneda
                       AND    codigo_act_financiera = Pn_ActividadFinanciera
                       AND    codigo_producto       = Pn_Producto
                       AND    codigo_transaccion    = Pn_CodigoTrx
                       AND    codigo_concepto       = Pn_CodigoConcepto
                       AND    codigo_tipo_cli       = Pn_TipoCliente ) loop
                if pc.tipo = 1 then
                    -- Efectua asiento contable de la oficina que utiliza la transaccion
                    PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                          Pn_ActividadFinanciera,
                                                          Pn_Producto,
                                                          Pn_Moneda,
                                                          Pn_TipoCliente,
                                                          Pn_CodigoConcepto,
                                                          Pn_CodigoSucursal,
                                                          Pn_CodigoEmpresa,
                                                          Pn_CodigoUsuario,
                                                          Ln_NumeroTrx,
                                                          Ln_Total,
                                                          pc.codigo_proc_contable,
                                                          Lv_CodigoError  );
                  if Lv_CodigoError is not null then
                      Pv_CodigoError := Lv_CodigoError;
                      return;
                  end if;                           
                end if;         
                if pc.tipo = 2 then
                    -- Efectua asiento contable de la oficina donde corresponde el socio
                    PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                          Pn_ActividadFinanciera,
                                                          Pn_Producto,
                                                          Pn_Moneda,
                                                          Pn_TipoCliente,
                                                          Pn_CodigoConcepto,
                                                          Pn_SucursalSocio,
                                                          Pn_CodigoEmpresa,
                                                          Pn_CodigoUsuario,
                                                          Ln_NumeroTrx,
                                                          Ln_Total,
                                                          pc.codigo_proc_contable,
                                                          Lv_CodigoError  );
                  if Lv_CodigoError is not null then
                      Pv_CodigoError := Lv_CodigoError;
                      return;
                  end if;                           
                end if;                             



                    if pc.tipo = 3 then --OFICINA ADMINISTRACION
  
                      PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA_ADMIN ( Pn_CodigoTrx,
                                                                          Pn_ActividadFinanciera,
                                                                          Pn_Producto,
                                                                          Pn_Moneda,
                                                                          Pn_TipoCliente,
                                                                          Pn_CodigoConcepto,
                                                                          Pn_CodigoSucursal,
                                                                          Pn_CodigoEmpresa,
                                                                          Pn_CodigoUsuario,
                                                                          Ln_NumeroTrx,
                                                                          Ln_Total,
                                                                          pc.codigo_proc_contable,
                                                                          Pn_SucursalSocio,
                                                                          Lv_CodigoError  );
                      if Lv_CodigoError is not null then
                          Pv_CodigoError := Lv_CodigoError||' tip3 ';
                          return;
                      end if;                           
                    end if;                             

                    if pc.tipo = 4 then --OFICINA ADMINISTRACION
                      --dbms_output.put_line('hace asiento contable');
                      p_revconta_administracion(Pn_CodigoTrx,
                                                  Pn_ActividadFinanciera,
                                                  Pn_Producto,
                                                  Pn_Moneda,
                                                  Pn_TipoCliente,
                                                  Pn_CodigoConcepto,
                                                  Pn_CodigoSucursal,--Donde se origina la transaccion                                                  
                                                  Pn_CodigoEmpresa,
                                                  Pn_CodigoUsuario,                             
                                                  Ln_NumeroTrx,                                                  
                                                  pc.codigo_proc_contable,                                                  
                                                  Ln_NumeroTrx,--trx.codigo_movimiento
                                                  sysdate,
                                                  Ln_Total,
                                                  Lv_CodigoError,
                                                  Pn_SucursalSocio --Donde es le socio
                                                  );



                      if Lv_CodigoError is not null then
                          Pv_CodigoError := Lv_CodigoError||' tip4 ';
                          return;
                      end if;                           
                    end if;                             

          end loop;
       else 
          BEGIN 
            select COUNT(FORZAR_CONTABILIZACION) INTO LN_FORZAR_CONTABILIZACION FROM CONF_PROCESOS_CONTABLES_TN
             WHERE  codigo_empresa        = Pn_CodigoEmpresa
             AND    codigo_moneda         = Pn_Moneda
             AND    codigo_act_financiera = Pn_ActividadFinanciera
             AND    codigo_producto       = Pn_Producto
             AND    codigo_transaccion    = Pn_CodigoTrx
             AND    codigo_concepto       = Pn_CodigoConcepto
             AND    codigo_tipo_cli       = Pn_TipoCliente
             AND    FORZAR_CONTABILIZACION = 'S';
          exception when no_data_found then
            LN_FORZAR_CONTABILIZACION:=0;
          end;  
          if LN_FORZAR_CONTABILIZACION = 0 THEN
            PK_GENERA_MOVIMIENTOS.P_CONTABILIZA ( Pn_CodigoTrx,
                                           Pn_ActividadFinanciera,
                                           Pn_Producto,
                                           Pn_Moneda,
                                           Pn_TipoCliente,
                                           Pn_CodigoConcepto,
                                           Pn_CodigoSucursal,
                                           Pn_CodigoEmpresa,
                                           Pn_CodigoUsuario,
                                           Ln_NumeroTrx,
                                           Ln_Total,
                                           Lv_CodigoError );
            if Lv_CodigoError is not null then
                Pv_CodigoError := Lv_CodigoError;
                return;
            end if;           

          else
  --====================================================================
             for pc in ( SELECT * FROM CONF_PROCESOS_CONTABLES_TN
                         WHERE  codigo_empresa        = Pn_CodigoEmpresa
                         AND    codigo_moneda         = Pn_Moneda
                         AND    codigo_act_financiera = Pn_ActividadFinanciera
                         AND    codigo_producto       = Pn_Producto
                         AND    codigo_transaccion    = Pn_CodigoTrx
                         AND    codigo_concepto       = Pn_CodigoConcepto
                         AND    codigo_tipo_cli       = Pn_TipoCliente ) 
             loop
                  
                  if pc.tipo = 1 then
                      -- Efectua asiento contable de la oficina que utiliza la transaccion
                      PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                            Pn_ActividadFinanciera,
                                                            Pn_Producto,
                                                            Pn_Moneda,
                                                            Pn_TipoCliente,
                                                            Pn_CodigoConcepto,
                                                            Pn_CodigoSucursal,
                                                            Pn_CodigoEmpresa,
                                                            Pn_CodigoUsuario,
                                                            Ln_NumeroTrx,
                                                            Ln_Total,
                                                            pc.codigo_proc_contable,
                                                            Lv_CodigoError  );
                    if Lv_CodigoError is not null then
                        Pv_CodigoError := Lv_CodigoError;
                        return;
                    end if;                           
                  end if;         
                  if pc.tipo = 2 then
                      -- Efectua asiento contable de la oficina donde corresponde el socio
                      PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                            Pn_ActividadFinanciera,
                                                            Pn_Producto,
                                                            Pn_Moneda,
                                                            Pn_TipoCliente,
                                                            Pn_CodigoConcepto,
                                                            Pn_SucursalSocio,
                                                            Pn_CodigoEmpresa,
                                                            Pn_CodigoUsuario,
                                                            Ln_NumeroTrx,
                                                            Ln_Total,
                                                            pc.codigo_proc_contable,
                                                            Lv_CodigoError  );
                    if Lv_CodigoError is not null then
                        Pv_CodigoError := Lv_CodigoError;
                        return;
                    end if;                           
                  end if;                             

                  if pc.tipo = 3 then --OFICINA ADMINISTRACION
    
                    PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA_ADMIN ( Pn_CodigoTrx,
                                                                        Pn_ActividadFinanciera,
                                                                        Pn_Producto,
                                                                        Pn_Moneda,
                                                                        Pn_TipoCliente,
                                                                        Pn_CodigoConcepto,
                                                                        Pn_CodigoSucursal,
                                                                        Pn_CodigoEmpresa,
                                                                        Pn_CodigoUsuario,
                                                                        Ln_NumeroTrx,
                                                                        Ln_Total,
                                                                        pc.codigo_proc_contable,
                                                                        Pn_SucursalSocio,
                                                                        Lv_CodigoError  );
                    if Lv_CodigoError is not null then
                        Pv_CodigoError := Lv_CodigoError||' tip3 ';
                        return;
                    end if;                           
                  end if;                             

            end loop;
          end if;  
        end if;
    end if;
  EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError := sqlerrm;
  END P_TRANSF_CUENTAS_SOCIOS;

  --=======================================
  --=======================================
  
  PROCEDURE P_PAGCRE_TRANSAC ( Pn_CodigoEmpresa   in Number,
                               Pn_Moneda          in number,
                               Pn_Producto        in number,
                               Pn_CodigoTrx       in number,
                               Pn_Cuenta          in number,
                               Pn_Codigo_Sucursal in number,
                               Pn_codigoUsuario   in number,
                               Pv_Bloqueo         out varchar2,
                               Pv_error           out varchar2)
  is
    Ln_SaldoDisp   Number(16,2); 
    Ln_codigoSocio number:=0;
    LN_DEBEPAGARC            NUMBER(16,2);
    LN_DEBEPAGARD            NUMBER(16,2);
    Lv_Error                 varchar2(500):=null;
    LN_NPAGO                 NUMBER:=0;
    Ln_TotalPago             NUMBER(16,2);
    Ln_NumeroCuotas          NUMBER(16,2);
    Ln_TotalCuotasPaga       NUMBER(16,2);
    Ln_Valor_Restante        NUMBER(16,2); 
    ln_existe_novado         number;
  begin                                     
  --  se ejecuta en el proceso de pago lagarto
  --return;
  
  
    if Pn_Producto=1 and Pn_CodigoTrx in (1,3) then

        begin
          SELECT cuen_saldo_disp, codigo_socio
          INTO   Ln_SaldoDisp, Ln_codigoSocio
          FROM   CAPTA_CUENTAS_SOCIOS
          WHERE  cuen_numero_cuenta    = Pn_Cuenta
          AND    codigo_act_financiera = 1
          AND    codigo_moneda         = Pn_Moneda
          AND    codigo_estado         in (1,3)
          AND    codigo_producto       = Pn_Producto
          AND    codigo_empresa        = Pn_CodigoEmpresa;   
        exception when no_data_found then
          Pv_Error := 'No existe cuenta #cta: ' || pn_cuenta || ' Prod: ' || Pn_producto || ' Con estado = 1';
          return;
        end;
        
      select count(*) into ln_existe_novado 
      from cred_creditos c
      inner join conf_productos cf on c.codigo_producto = cf.codigo_producto
      where cf.codigo_act_financiera = 2 
      and c.codigo_socio = Ln_codigoSocio
      and c.estado_cred not in ('L','E','C','N')
      and c.codigo_producto = cf.codigo_producto
      and c.codigo_producto in (110,111,112,113,114,115,116);--credito x novacion
     
     if nvl(ln_existe_novado,0) >0 then
      return;-------no se cobra el tema de novacion de credito
     end if;
       
       
        --Ln_SaldoDisp:=1500;
        for c in (select numero_credito,judicial
                  from (
                        select a.numero_credito, min(fecfincal) fecfincal, min(a.Judicial) judicial 
                        from Cred_Creditos a,Cred_Tabla_Amortiza_Variable b
                                              where a.Numero_Credito=b.Numero_Credito
                                              and a.Codigo_Empresa=b.Codigo_Empresa
                                              and estado_cred='L'
                                              and codigo_socio=Ln_codigoSocio
                                              and a.codigo_empresa=Pn_CodigoEmpresa
                                              and trunc(fecfincal)<=trunc(sysdate)
                                              and estadocal='P'
                                              group by a.numero_credito
                        )
                  order by fecfincal)
        loop

            if Ln_SaldoDisp<=0 then
              return;
            end if;


            if c.Judicial in ('S') then
              --bloqueo los valores
              P_BLOQUEA_VALOR_CUENTAS(Pn_Cuenta,
                                      Pn_Moneda,
                                      Pn_Producto,
                                      7,--bloqueo por Reserva para Cuota de Credito
                                      Ln_SaldoDisp,
                                      Lv_Error);
              if Lv_Error is not null then
                Pv_Error:='Atencion. Error al bloquear la cuenta. '||Lv_Error;
                return;
              else
                --deja bloqueando y termina el proceso
                Pv_Bloqueo:='BLOQUEO';
                return;
              end if;
            else 
              --saco los valores de las cuotas vencidas
              PK_GENERA_MOVIMIENTOS.P_VALOR_CUOTAS_A_PAGAR(Pn_CodigoEmpresa,
                                                           1,--Pn_Codigo_Moneda,
                                                           c.Numero_Credito,
                                                           Ln_SaldoDisp,
                                                           Ln_NumeroCuotas,
                                                           Ln_TotalCuotasPaga,
                                                           Ln_Valor_Restante,
                                                           Lv_Error);
              if Lv_Error is not null then
                  PK_GENERA_MOVIMIENTOS.P_VALOR_CUOTAS_A_PAGAR(Pn_CodigoEmpresa,
                                                               1,--Pn_Codigo_Moneda,
                                                               c.Numero_Credito,
                                                               Ln_TotalCuotasPaga,
                                                               Ln_NumeroCuotas,
                                                               Ln_TotalCuotasPaga,
                                                               Ln_Valor_Restante,
                                                               Lv_Error);
              end if;                  
                                          
              if Ln_SaldoDisp>=Ln_TotalCuotasPaga then
                  --genero el pago total de la cuota vencidas o el pago parcial de la cuota
                  IF Ln_TotalCuotasPaga > 0 then
                    PK_CREDITO.P_PAGCREGENERA(Ln_codigoSocio,
                                              c.Numero_Credito,
                                              Ln_NumeroCuotas,--NRO_CUOTAS_APAGAR
                                              Ln_TotalCuotasPaga,
                                              Pn_Codigo_Sucursal,
                                              3,--Pn_codigoUsuario,
                                              LN_NPAGO,
                                              null,
                                              'PAGO DE CUOTA DE CREDITO NRO. '||c.Numero_Credito,
                                              0,
                                              LV_ERROR);
                    if Lv_Error is not null then
                      Pv_Error:='Atencion. Error al Generar el pago de Credito. '||Lv_Error;
                      return;
                    end if;

                    --GENERO LA CONTABILIDAD DEL PAGO DE CREDITO  
                    PK_CREDITO.P_PAGCRECONT(LN_NPAGO,
                                            LV_ERROR);
                    if Lv_Error is not null then
                      Pv_Error:='ERROR CONTABILIZA PAGO:' || LV_ERROR;
                      RETURN;
                    END IF;
                    
                    Ln_SaldoDisp:=Ln_SaldoDisp-Ln_TotalCuotasPaga;
                  END IF;  
              end if; 
            end if;     
        end loop;
            
    end if; 
    
  END P_PAGCRE_TRANSAC;

  --=======================================
  --=======================================  

  PROCEDURE P_VALOR_CUOTAS_A_PAGAR(Pn_codigo_empresa   in number,
                                   Pn_Codigo_Moneda   in number,
                                   Pn_Numero_Credito  in number,
                                   Pn_Valor_Cancela   in number,
                                   Pn_NumeroCuotas    out number,
                                   Pn_TotalCuotasPaga out number,
                                   Pn_Valor_Restante  out number,   
                                   Pv_Error           out varchar2 )
  IS
      LN_CUOTAS_VENCIDAS     NUMBER(16,2):=0;
      LN_VALOR_VENCIDO       NUMBER(16,2):=0;
      N                      number:=0;
      PN_VALOR               number(16,2):=0;
      CUOTAS_VENCIDAS        number;
      LN_CAPITAL             NUMBER(16,2):=0;
      LN_INTERES             NUMBER(16,2):=0;
      LN_INTERES_1           NUMBER(16,2):=0;
     
      LN_MORA                NUMBER(16,2):=0;
      LN_RUBROS              NUMBER(16,2):=0;
      LN_GESTION_COBRO       NUMBER(16,2):=0;
      LN_NOTIFICACIONES      NUMBER(16,2):=0;
      LN_COSTO_JUDICIAL      NUMBER(16,2):=0;
      Lv_PrimeraCuotaPend    VARCHAR2(1):='S';
      LN_ABONO_RUBROS        NUMBER(16,2):=0;
      Pn_Cuotas              NUMBER:=0;
      ln_valor_cuota         number:=0;
      Lv_cob_rub_adelantado  varchar2(1):='N'; --OJO PONER "S"  si no cobra los valores del rubro en cuotas adelantadas. 
      Ln_NumeroCuotas        number:=0;
      Ln_valorTotalCuotasPag number:=0;
      
    BEGIN
      LN_CAPITAL:=0;
      LN_INTERES:=0;
      LN_INTERES_1:=0;
      LN_MORA:=0;
      LN_RUBROS:=0;
      LN_NOTIFICACIONES :=0;
      LN_COSTO_JUDICIAL :=0;
     --Veo que primero se pagen la cuotas vencidas
    Pn_Valor:=Pn_Valor_Cancela;
    PK_PAGOS_CREDITO.P_CUOTASVENCIDAS(Pn_codigo_empresa,
                                      Pn_Codigo_Moneda,
                                      Pn_Numero_Credito,
                                      LN_CUOTAS_VENCIDAS,
                                      LN_VALOR_VENCIDO);
    if CUOTAS_VENCIDAS > 0  then
      if Pn_valor is null OR Pn_valor = 0 then
        Pn_valor:=LN_VALOR_VENCIDO;
      end if;
      if Pn_valor > LN_VALOR_VENCIDO then
        pv_error:=('Primero debe cancelar las ' || CUOTAS_VENCIDAS || ' cuotas vencidas...(' || LN_VALOR_VENCIDO || ')' );
        Pn_valor:=LN_VALOR_VENCIDO;
        return;
      end if;
    end if;

      BEGIN
        SELECT NOTIFICACIONES,COSTO_JUDICIAl
        INTO LN_NOTIFICACIONES,LN_COSTO_JUDICIAL
        FROM CRED_CREDITOS A
        where NUMERO_CREDITO=Pn_Numero_credito
        and codigo_moneda=Pn_Codigo_Moneda
        and codigo_empresa=Pn_Codigo_Empresa;
      EXCEPTION WHEN NO_DATA_FOUND THEN
        LN_NOTIFICACIONES:=0;
        LN_COSTO_JUDICIAL:=0;
        END;

      if Pn_valor>=round(LN_COSTO_JUDICIAL,2) then
        Pn_valor:=Pn_valor-LN_COSTO_JUDICIAL;
      else
        LN_COSTO_JUDICIAL:=round(Pn_valor,2);
        Pn_valor:=0;
      end if;
      if Pn_valor>=round(LN_NOTIFICACIONES,2) then
        Pn_valor:=Pn_valor-LN_NOTIFICACIONES;
      else
        LN_NOTIFICACIONES:=round(Pn_valor,2);
        Pn_valor:=0;
      end if;
      
      for c in (
                select ordencal,numero_credito,fecinical,FECFINCAL,CAPITALCAL,INTERESCAL,INTERES_1,MORACAL,
                F_VALOR_SEGURO_DESGRAVAMEN(TAB.numero_credito,tAB.ordencal,TAB.rubroscal) rubroscal,
                rubro_original,
                gestion_cobro, 
                round(NVL(CAPITALCAL,0),2)+round(NVL(INTERESCAL,0),2)+round(NVL(INTERES_1,0),2)+round(NVL(MORACAL,0),2)+round(NVL(GESTION_COBRO,0),2)+
                F_VALOR_SEGURO_DESGRAVAMEN(TAB.numero_credito,tAB.ordencal,TAB.rubroscal) VALOR_CUOTA
                from (
                    select ordencal,numero_credito,fecinical,FECFINCAL,CAPITALCAL,INTERESCAL,INTERES_1,MORACAL,RUBROSCAL,
                    (select rubros from cred_tabla_amortiza_contratada where numero_credito=t.numero_credito and orden=t.ordencal) rubro_original,
                    NVL(GESTION_COBRO,0) GESTION_COBRO,
                    round(NVL(CAPITALCAL,0),2)+round(NVL(INTERESCAL,0),2)+round(NVL(MORACAL,0),2)+round(NVL(GESTION_COBRO,0),2)+round(NVL(RUBROSCAL,0),2) VALOR_CUOTA
                    from CRED_TABLA_AMORTIZA_VARIABLE t
                    where numero_Credito=Pn_Numero_Credito
                    and estadocal='P'
                    --solo las vencidas cobra
                    and trunc(fecfincal)<=trunc(sysdate)
                    --====
                    and codigo_empresa=Pn_codigo_empresa
                ) tab order by ordencal                
      ) loop
          if Lv_cob_rub_adelantado='S' THEN
              --cobra los rubros unicamente de las cuotas vencidas o calculadas hasta la fecha
              if (trunc(c.fecfincal) > trunc(sysdate) and Lv_PrimeraCuotaPend='S') or trunc(C.fecinical)<trunc(sysdate) then 
                 LN_ABONO_RUBROS:=C.RUBROSCAL ;
                 Lv_PrimeraCuotaPend:='N';
              else
                 LN_ABONO_RUBROS:=0 ;
              end if;
          else
              --cobra los rubros asi se adelante la cuota
              LN_ABONO_RUBROS:=C.RUBROSCAL ;
              Lv_PrimeraCuotaPend:='N';
          end if;
          
          ln_valor_cuota:=round(NVL(c.CAPITALCAL,0),2)+round(NVL(c.INTERESCAL,0),2)+round(NVL(c.INTERES_1,0),2)+round(NVL(c.MORACAL,0),2)+round(NVL(c.gestion_cobro,0),2)+round(NVL(LN_ABONO_RUBROS,0),2);
          
          if Pn_valor>=round(ln_valor_cuota,2) THEN
            Pn_valor:=round(Pn_valor-ln_valor_cuota,2);
            LN_CAPITAL:=round(LN_CAPITAL + C.Capitalcal,2);
            LN_INTERES:=round(LN_INTERES + C.INTERESCAL,2);
            LN_INTERES_1:=round(LN_INTERES_1 + C.Interes_1,2);
            LN_MORA:=round(LN_MORA + C.MORACAL,2);
            LN_GESTION_COBRO:=round(LN_GESTION_COBRO + C.GESTION_COBRO,2);
            LN_RUBROS:=round(LN_RUBROS + LN_ABONO_RUBROS,2);
            N:=N+1;
          ELSE
            if Pn_valor>0 then
            
                if Pn_valor>0 then
                  if Pn_valor>=round(c.gestion_cobro) then
                    LN_GESTION_COBRO:=round(LN_GESTION_COBRO + c.gestion_cobro,2);
                    Pn_valor:=Pn_valor - c.gestion_cobro;
                  else
                    LN_GESTION_COBRO:=round(LN_GESTION_COBRO +  Pn_valor,2);
                    Pn_valor:=0;
                  end if;
              end if;
              
              if Pn_valor>0 then
                  if Pn_valor>=round(C.RUBROSCAL,2) then
                    LN_RUBROS:=round(LN_RUBROS + LN_ABONO_RUBROS,2);
                    Pn_valor:=Pn_valor-LN_ABONO_RUBROS;
                  else
                    LN_RUBROS:=round(LN_RUBROS + Pn_valor,2);
                    Pn_valor:=0;
                  end if;
              end if;
           
              
              if Pn_valor>0 then
                  if Pn_valor>=round(c.moracal) then
                    LN_MORA:=round(LN_MORA + c.moracal,2);
                    Pn_valor:=Pn_valor - c.moracal;
                  else
                    LN_MORA:=round(LN_MORA +  Pn_valor,2);
                    Pn_valor:=0;
                  end if;
              end if;
               ---
              if Pn_valor>0 then
                  if Pn_valor>=round(c.interes_1,2) then
                    LN_INTERES_1:=round(LN_INTERES_1 + c.interes_1,2);
                    Pn_valor:=Pn_valor-c.interes_1;
                  else
                    LN_INTERES_1:=round(LN_INTERES_1 + Pn_valor,2);
                    Pn_valor:=0;
                  end if;
              end if;
              ---
              if Pn_valor>0 then
                  if Pn_valor>=round(c.interescal) then
                    LN_INTERES:=round(LN_INTERES + c.interescal,2);
                    Pn_valor:=Pn_valor-c.interescal;
                  else
                    LN_INTERES:=round(LN_INTERES + Pn_valor,2);
                    Pn_valor:=0;
                  end if;
              end if;
              if Pn_valor>0 then
                  if Pn_valor>=round(c.capitalcal) then
                    LN_CAPITAL:=round(LN_CAPITAL + c.capitalcal,2);
                    Pn_valor:=Pn_valor-c.capitalcal;
                  else
                    LN_CAPITAL:=round(LN_CAPITAL + Pn_valor,2);
                    Pn_valor:=0;
                  end if;
              end if;
              Pn_valor:=0;
              N:=N+1;
            END IF;
          END IF;
      END LOOP;
      
      Pn_Cuotas:=N;

      SELECT Pn_Cuotas,
             LN_CAPITAL+LN_INTERES+LN_INTERES_1+LN_MORA+LN_RUBROS+LN_NOTIFICACIONES+LN_COSTO_JUDICIAL+LN_GESTION_COBRO
      into Pn_NumeroCuotas, Pn_TotalCuotasPaga
      from dual;

      if Pn_valor>0 then
        Pn_Valor_Restante:=nvl(Pn_Valor_Cancela,0) - nvl(Pn_TotalCuotasPaga,0);
        Pv_Error:='El Valor es mayor al monto a cancelarse...';
        return;
      else
        Pn_Valor_Restante:=nvl(Pn_Valor_Cancela,0) - nvl(Pn_TotalCuotasPaga,0);
      end if;
      
    EXCEPTION WHEN OTHERS THEN
      Pv_Error:=sqlerrm;
      return;
    END P_VALOR_CUOTAS_A_PAGAR;

  --=======================================
  --=======================================  

  PROCEDURE P_NOTIF_CRED_VENCIDO_DEPCHEQ(Pn_CodigoEmpresa  in number,
                                         Pn_CodigoSocio    in number,
                                         Pn_CodigoUsuario  in number,
                                         Pv_Error          out varchar2 )
  IS
    Ld_Fecha_Compromiso DATE:=null;
    Ln_numero_credito number:=0;
    Ln_judicial varchar2(1):=null;
    LV_ORDNOTIFICA number:=0;
    LV_NUMERO_NOTIFICACION number:=0;
  BEGIN
      select F_DIAS_HABILES(TRUNC(SYSDATE)) INTO Ld_Fecha_Compromiso from dual;

      for c in (select numero_credito,judicial,suma_capital,suma_mora,diasmora 
                from (
                      select a.numero_credito,min(fecfincal) fecfincal,min(a.Judicial) judicial, round(sum(capitalcal),2) suma_capital,round(sum(moracal),2) suma_mora,sum(diasmoracal) diasmora
                      from Cred_Creditos a,Cred_Tabla_Amortiza_Variable b
                      where a.Numero_Credito=b.Numero_Credito
                      and a.Codigo_Empresa=b.Codigo_Empresa
                      and estado_cred='L'
                      and codigo_socio=Pn_codigoSocio
                      and a.codigo_empresa=Pn_CodigoEmpresa
                      and trunc(fecfincal)<=trunc(sysdate)
                      and estadocal='P'
                      group by a.numero_credito
                      )
                order by fecfincal)
      loop
          --Se notifica cuando el credito aun no esta en estado de judicial
          if c.Judicial in ('N') then
              SELECT nvl(MAX(ordnotifica),0)+1
              INTO LV_ORDNOTIFICA
              FROM CRED_NOTIFICACIONES_CREDITO
              WHERE NUMERO_CREDITO=c.Numero_Credito;

              SELECT nvl(max(NUMERO_NOTIFICACION),0) + 1
              INTO LV_NUMERO_NOTIFICACION
              FROM CRED_NOTIFICACIONES_CREDITO;

              begin
                INSERT INTO CRED_NOTIFICACIONES_CREDITO
                VALUES( c.Numero_Credito,
                        Pn_CodigoEmpresa,
                        LV_NUMERO_NOTIFICACION,
                        TRUNC(SYSDATE),
                        0,--PN_VALOR
                        0,--LV_ABONO
                        LV_ORDNOTIFICA,
                        'Automatica en Deposito en cheque',--PN_OBSERVACIONES_E,
                        'Automatica en Deposito en cheque',--PN_OBSERVACIONES_R,
                        Pn_CodigoUsuario,--PN_CODIGO_USUARIO_E,
                        Pn_CodigoUsuario,--PN_CODIGO_USUARIO_R,
                        c.Suma_Capital,
                        c.Suma_Mora,
                        c.Diasmora,
                        'R',
                        'P',--PRESENCIAL--'E',--TIPO DE NOTIFICACION (NOT. ESCRITA='E')
                        Ld_Fecha_Compromiso,
                        11);--TIPO DE NOTIFICACION (NOT. ESCRITA)
              exception when others then
                Pv_Error:='Error al Notificar.. '||sqlerrm;          
              end;  
          end if;  
      end loop;
          
  END P_NOTIF_CRED_VENCIDO_DEPCHEQ;  

  --======================================================  
  --======================================================  

  PROCEDURE P_PARA_REVERSAR_TRANSAC(Pn_CodigoEmpresa       in number,
                                    Pn_CodigoTrx           in number,
                                    Pv_Observacion_Reversa in varchar2,
                                    Pv_Error               out varchar2 )
  IS
  BEGIN    
    UPDATE capta_transac_num_ot_transac 
    SET PARA_REVERSAR='S', 
    Observacion_Reversa=Pv_Observacion_Reversa
    WHERE CODIGO_MOVIMIENTO_OT=Pn_CodigoTrx
    AND CODIGO_EMPRESA=Pn_CodigoEmpresa;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error al actualizar la tabla capta_transac_num_ot_transac..';  
  END P_PARA_REVERSAR_TRANSAC;  

  --======================================================  
  --======================================================  

  PROCEDURE P_LISTADO_PARA_REVERSAR ( pn_codigo_empresa in number,
                                      pn_codigo_sucursal in number,
                                      C_TRANSAC_PARA_REVERSAR OUT ref_cursor)
  IS
  BEGIN
      OPEN C_TRANSAC_PARA_REVERSAR FOR
        SELECT (select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema 
                where codigo_usuario=a.codigo_usuario) nombres_cajero,
               (select descripcion from CONF_CODIGO_CONCEPTOS_TRAN_OT
                where codigo_concepto_ot=a.codigo_concepto_ot
                and codigo_ot_transaccion=a.codigo_ot_transaccion
                and codigo_empresa=a.codigo_empresa) descripcion, 
                movi_total_transa, movi_fecha_transa, a.observacion_reversa, a.codigo_movimiento_ot 
        FROM CAPTA_TRANSAC_NUM_OT_TRANSAC a
        WHERE PARA_REVERSAR='S'
        and codigo_sucursal=pn_codigo_sucursal
        and codigo_empresa=pn_codigo_empresa
        OrDER BY codigo_movimiento_ot;
  END P_LISTADO_PARA_REVERSAR;

  --======================================================  
  --======================================================  

  PROCEDURE P_APROBACION_REVERSO(Pn_CodigoEmpresa       in number,
                                 Pn_CodigoTrx           in number,
                                 Pv_Estado              in varchar2,
                                 pn_codigo_usuario      in number,
                                 Pv_Maquina             in varchar2,
                                 Pv_Error               out varchar2 )
  IS
    ln_codigo_sucrusa_ot        number:=0;
    ln_codigo_agencia_ot        number:=0;
    ln_movi_total_efec_ot       number(16,2):=0;
    ln_codigo_usuario_ot        number:=0;
    ln_codigo_transa_ot         number:=0;
    ln_codigo_concepto_ot       number:=0;
    ln_codigo_sucursal_destino  number:=0;
    lv_usu_cedula               varchar2(13); 
    lv_nombre_usuario           varchar2(100);
    ln_codigo_ot_transaccion_rev number:=0; 
    ln_codigo_concepto_ot_rev    number:=0;
    lv_error                     varchar2(5000);
    ld_fecha_transaccion         date;
    ln_numero_transa_ot          number:=0;
    ln_numero_transac            number:=0;
  BEGIN
    if Pv_Estado = 'A' then--Cuando se aprueba el reverso se realiza la transaccion
      begin--Obtenemos la informacion de la transaccion original
        select ot.codigo_sucursal, ot.codigo_agencia, ot.movi_total_efec, ot.codigo_usuario, 
               ot.codigo_ot_transaccion, ot.codigo_concepto_ot, ot.codigo_sucursal_destino, ot.numero_transac   
        into ln_codigo_sucrusa_ot, ln_codigo_agencia_ot, ln_movi_total_efec_ot, ln_codigo_usuario_ot, 
             ln_codigo_transa_ot, ln_codigo_concepto_ot, ln_codigo_sucursal_destino, ln_numero_transac
        from capta_transacciones_ot ot
        where codigo_movimiento_ot = Pn_CodigoTrx; 
      exception when others then
        Pv_Error:='Error al momento de obtener la informacionde la transaccion. Nro. movimiento: ' || Pn_CodigoTrx || ' ' || sqlerrm;
        return; 
      end;
      
      begin--Obtenemos el concepto y transaccion para realizar el reverso
        select codigo_ot_transaccion_rev,codigo_concepto_ot_rev 
        into ln_codigo_ot_transaccion_rev,ln_codigo_concepto_ot_rev
        from capta_param_transac_numtrac
        where codigo_ot_transaccion=ln_codigo_transa_ot
        and codigo_concepto_ot=ln_codigo_concepto_ot
        and codigo_empresa=Pn_CodigoEmpresa; 
      exception when others then
        Pv_Error:='Error al momento de obtener la informacionde la transaccion. Nro. movimiento: ' || Pn_CodigoTrx || ' ' || sqlerrm;
        return; 
      end;
      
      begin--obtenemos los datos del usuario 
        select us.usu_cedula, f_nombre_usuario(us.codigo_usuario) nombre_usuario 
        into lv_usu_cedula, lv_nombre_usuario
        from sifv_usuarios_sistema us
        where codigo_usuario = pn_codigo_usuario;
      exception when others then
        Pv_Error:='Error al obtener los datos del usuario: ' || pn_codigo_usuario || sqlerrm;
        return;
      end;
      
      begin
        PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT ( Pn_CodigoEmpresa,--          IN     NUMBER,
                                                  1,--Pn_Codigo_moneda           IN     NUMBER,
                                                  ln_codigo_sucrusa_ot,--Pn_codigo_sucursal         IN     NUMBER,
                                                  ln_codigo_agencia_ot,--Pn_codigo_Agencia          IN     NUMBER,
                                                  ln_codigo_ot_transaccion_rev,--Pn_Codigo_Ot_Transaccion   IN     NUMBER,
                                                  ln_codigo_concepto_ot_rev,--Pn_Codigo_Concepto_ot      IN     NUMBER,
                                                  '',--Pv_Cuenta_Bancos           IN     VARCHAR2,
                                                  'REV-' || Pn_CodigoTrx,--Pv_Numero_Comprobante      IN     VARCHAR2,
                                                  ln_movi_total_efec_ot,--Pn_ValorEfectivo           IN     NUMBER,
                                                  0,--Pn_ValorCheque             IN     NUMBER,
                                                  'Reverso de transaccion: Cod. movi. original: ' || Pn_CodigoTrx || ' Usuario reversa: ' || pn_codigo_usuario,--Pv_Observaciones           IN     VARCHAR2,
                                                  Pv_Maquina,--                 IN     VARCHAR2,
                                                  ln_codigo_usuario_ot,--Pn_Codigo_Usuario          IN     NUMBER,
                                                  ln_codigo_sucursal_destino,--Pn_sucursal_destino        IN     NUMBER,
                                                  lv_usu_cedula,--Pv_ced_realiza_transa      IN     VARCHAR2,
                                                  lv_nombre_usuario,--Pv_nomb_realiza_transa     IN     VARCHAR2,
                                                  ld_fecha_transaccion,--       OUT    date,
                                                  ln_numero_transa_ot,--               OUT NUMBER,
                                                  lv_error,--                   OUT VARCHAR2,
                                                  ln_numero_transac--Pn_NumeroTransac           in number default 0
                                                  );
          if lv_error is null then
            begin
              P_ACTUALIZA_REVERSO_OT(Pn_CodigoEmpresa,--     in number,
                                     Pn_CodigoTrx,--Pn_NumeroTrx_ant     in Number,
                                     pn_codigo_usuario,--     in number,
                                     ln_numero_transa_ot--Pn_NumeroTrx         in number
                                     );
            exception when others then
              Pv_Error:= 'Exception: Actualizar reverso OT: ' || sqlerrm;
              return;
            end;                       
          else
            Pv_Error:= 'Error realizar reverso' || lv_error;
            return;
          end if;                                        
      exception when others then
        Pv_Error:= 'Exception: Realizar el reverso: ' || sqlerrm;
        return;
      end;
    else
      begin  
        UPDATE capta_transac_num_ot_transac 
        SET PARA_REVERSAR=Pv_Estado
        WHERE CODIGO_MOVIMIENTO_OT=Pn_CodigoTrx
        AND CODIGO_EMPRESA=Pn_CodigoEmpresa;
      exception when others then
        Pv_Error:= 'Exception: Realizar el reverso: ' || sqlerrm;
        return;
      end;
    end if;    
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error al actualizar la tabla capta_transac_num_ot_transac..';  
  END P_APROBACION_REVERSO;  

  --======================================================  
  --======================================================  

  PROCEDURE P_MUESTRA_CAMPOS(Pn_CodigoEmpresa     in number,
                             Pn_NumeroTrx         in Number,        
                             Pn_CodigoTrx         in number,
                             Pn_CodigoConceptoTrx in number,
                             C_mostrar_campos     out ref_cursor)
  IS
    Lv_MostrarCampos varchar2(1):='N';
    Lv_CodOtTranRev number:=0;
    Lv_CodOtConcepRev number:=0;
    Lv_EstadoTransac varchar2(50):=null;
    lv_observaciones  varchar2(200):=null;
  BEGIN
    BEGIN    
      select 'S' muestra,codigo_ot_transaccion_rev,codigo_concepto_ot_rev 
      into Lv_MostrarCAmpos,Lv_CodOtTranRev,Lv_CodOtConcepRev
      from capta_param_transac_numtrac 
      where codigo_ot_transaccion=Pn_CodigoTrx
      and codigo_concepto_ot=Pn_CodigoConceptoTrx
      and codigo_empresa=Pn_CodigoEmpresa;    
    EXCEPTION WHEN NO_DATA_FOUND THEN
      Lv_MostrarCampos:='N';  
    END;  

    BEGIN    
      SELECT DECODE(PARA_REVERSAR,'P','SIN PROCESO',
                                  'N', 'REVERSO NEGADO',
                                  'S','POR APROBAR REVERSO', 
                                  'A','APROBADO', 
                                  'R', 'SE ENCUENTRA REVERSADO'), observacion_reversa 
      into Lv_EstadoTransac,lv_observaciones
      FROM CAPTA_TRANSAC_NUM_OT_TRANSAC a
      WHERE CODIGO_MOVIMIENTO_OT=Pn_NumeroTrx
      AND CODIGO_OT_TRANSACCION=Pn_CodigoTrx
      AND CODIGO_CONCEPTO_OT=Pn_CodigoConceptoTrx
      AND CODIGO_EMPRESA=Pn_CodigoEmpresa;
    EXCEPTION WHEN NO_DATA_FOUND THEN
      Lv_EstadoTransac:='SIN PROCESO';  
    END;  

    open C_mostrar_campos for 
      select Lv_MostrarCAmpos muestra_campo,Lv_CodOtTranRev CodTransaRev,Lv_CodOtConcepRev CodConcepRev,Lv_EstadoTransac Desc_Estado, lv_observaciones observacion_reversa from dual;

  END P_MUESTRA_CAMPOS;  

  --======================================================  
  --======================================================  

  PROCEDURE P_ACTUALIZA_REVERSO_OT(Pn_CodigoEmpresa     in number,
                                   Pn_NumeroTrx_ant     in Number,
                                   Pn_codigoUsuario     in number,
                                   Pn_NumeroTrx         in number)
  IS                                 
  BEGIN
    UPDATE capta_transac_num_ot_transac SET PARA_REVERSAR='R', 
                                            codigo_usuario_reversa=Pn_codigoUsuario,
                                            codigo_movimiento_ot_reverso=Pn_NumeroTrx
    WHERE CODIGO_MOVIMIENTO_OT=Pn_NumeroTrx_ant
    AND CODIGO_EMPRESA=Pn_CodigoEmpresa;
  END P_ACTUALIZA_REVERSO_OT;  

  --21/12/2021
  --=======================================
  --=======================================  
  PROCEDURE P_TRANSACCION ( Pn_CodigoEmpresa       in Number,
                            Pn_ActividadFinanciera in Number,
                            Pn_TipoCliente         in Number,
                            Pn_Producto            in Number,
                            Pn_Moneda              in Number,
                            Pn_CodigoConcepto      in Number,
                            Pv_Cuenta              in Varchar2,
                            Pv_Cedula              in Varchar2,
                            Pn_CodigoTrx           in Number,
                            Pv_NumeroCmpte         in Varchar2,
                            Pn_ValorEfectivo       in Number,
                            Pn_ValorCheque         in Number,
                            Pv_Observaciones       in Varchar2,
                            Pn_CodigoSucursal      in Number,
                            Pn_CodigoAgencia       in Number, 
                            Pv_Maquina             in Varchar2,
                            Pn_CodigoUsuario       in Number,
                            Pn_SucursalSocio       in Number,  
                            Pv_cuenta_contable     in Varchar2,                          
                            Pn_NumeroTrx           out Number,
                            Pv_licitud             out varchar2,
                            Pn_socio_origen        IN out number,
                            Pv_CodigoError         in out Varchar2)
  IS
    Lv_DebitoCredito Varchar2(1);
    Lv_DebitoCreditoR Varchar2(1);
    Lv_AfectaCaja    Varchar2(1);
    Lv_AfectaCajaR   Varchar2(1);
    Lv_Contabiliza   Varchar2(1);
    Lv_ContabilizaR  Varchar2(1);
    Ln_SaldoActual   Number;
    Lv_EstadoCuenta  Varchar2(1);
    Ln_NumeroTrx     Number := 0;
    Lv_Abreviado     Varchar2(15);
    Lv_AbreviadoR    Varchar2(15);
    Ln_Signo         Number;
    Ln_SignoR        Number;
    Ln_Total         Number := Pn_ValorEfectivo + Pn_ValorCheque;
    Ln_ValorRubro    Number := 0;
    Ln_TipoDoc       Number(10);
    Lv_ComConcepto   Varchar2(200);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number(4); 
    Ln_CodigoRubro   Number(3);
    Ln_SaldoTotal    Number;
    Ln_SaldoDisp     Number; 
    Lv_CodigoError   Varchar2(300);
    LV_DESCRIPCION_BLOQUEO   Varchar2(200);
    Ln_CodigoBloqueo Number;
    ln_codigo_proc_contable NUMBER:=0;
    Ln_IdTransa      Number:=0;
    Lv_CuentaContableBanco varchar2(30):=null;
    LN_FORZAR_CONTABILIZACION  number:=0;
    ln_transa_inactiva         number:=0;
    Ln_codigoSocio number:=0;
    Lv_Contabiliza_en_Linea VARCHAR2(1):='N';
    ln_sucursal_Contabiliza number:=100;
    ln_sucursal_socio       number:=100;
    Ln_codigo_socio            number:=0;
    PN_NPAGO number;
    ln_saldo_dispTc number;
    pv_id_numero_tarjeta varchar2(40);
    Ln_EjecutaProcesos NUMBER :=0;
    LN_VALOR_PAGO NUMBER :=0;
    
    --==#region BLOQUEO ACREDITACIONES
    lv_bloqueo      varchar2(1):=null;
    --==#endregion BLOQUEO ACREDITACIONES
  BEGIN
	/*Temporal pra capturar tiempos*/  
    INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, 'ENTRA:' || Pv_NumeroCmpte ||'codTrx:' || Pn_CodigoTrx||'tot:'||Ln_Total,  'PK_GENERA_MOVIMIENTOS.P_TRANSACCION');

	  
    Lv_CuentaContableBanco := Pv_CodigoError;

    -- Llamar a Validacion de montos de transacciones 27/04/2018 mv.
    begin
        P_VALIDA_CONDICIONES_TN(
        Pn_CodigoEmpresa,
        Pn_moneda,
        Pn_Producto,
        Pn_TipoCliente,
        Pn_ActividadFinanciera, 
        Pn_CodigoTrx,
        Pn_CodigoConcepto,
        Pv_Cuenta,
        nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0),
        Lv_CodigoError);
        
        if Lv_CodigoError is not null then 
           Pv_CodigoError:= 'VALIDA CONDICIONES: ' || Lv_CodigoError;
           return;
        end if;
    exception when others then 
        Pv_CodigoError:='-PK_GENERA_MOVIMIENTOS.P_TRANSACCION- Error al validar las condiciones.. ' || sqlerrm;
        return;
    end;  
    --fin nuevo 27/04/2018 

    --==============================================          
    --==============================================          
    --verifica si es q existe la transaccion para generar la contabilidad en los temporales o directos en el modulo contable
    begin
       select 'S' 
       INTO Lv_Contabiliza_en_Linea 
       from CONF_TRANSA_CONTA_EN_LINEA
       where codigo_producto=Pn_Producto
       and codigo_transaccion=Pn_CodigoTrx
       and codigo_concepto=Pn_CodigoConcepto;
    exception when no_data_found then
      Lv_Contabiliza_en_Linea:='N';
    end;  

    --para sacar la sucursal de las ventanillas
    if Lv_Contabiliza_en_Linea='S' then
      begin
        SELECT codigo_sucursal 
        into ln_sucursal_Contabiliza
        FROM sifv_ventanillas_sucursales
        where codigo_ventanilla=Pn_CodigoSucursal
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when others then
        ln_sucursal_Contabiliza:=Pn_CodigoSucursal;
      end;
      
      --obtiene la sucursal donde pertenece el socio.
      begin
        SELECT codigo_sucursal 
        into ln_sucursal_socio
        FROM sifv_ventanillas_sucursales
        where codigo_ventanilla=Pn_SucursalSocio
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when others then
        ln_sucursal_socio:=Pn_SucursalSocio;
      end;      
      
    end if;      

    if Lv_Contabiliza_en_Linea='N' then
      ln_sucursal_Contabiliza:=Pn_CodigoSucursal;
      ln_sucursal_socio:=Pn_SucursalSocio;
    end if;    

    --==============================================          
    --==============================================  
           
    -- activa cuenta mod. por M.V. 13/02/2022
    -- verifica si no est? en esta tabla la transaccion y el concepto significa que tiene que activar la cuenta.
    select count(*) 
    into ln_transa_inactiva
    FROM CAPTA_TRANSA_INACTIVAS
    where codigo_act_financiera=Pn_ActividadFinanciera
    and codigo_producto=Pn_Producto
    and codigo_transaccion=Pn_CodigoTrx
    and codigo_concepto=Pn_CodigoConcepto;
    
    if ln_transa_inactiva=0 then 
        p_cambia_estado_cta(Pn_CodigoUsuario, --  pn_codigo_usuario,
                            Pn_ActividadFinanciera, --pn_codigo_act_financiera
                            Pn_CodigoEmpresa, --pn_codigo_empresa
                            Pn_TipoCliente, --pn_codigo_tipo_cli
                            pn_producto, --pn_codigo_producto
                            1, --pn_codigo_moneda 
                            0, --pn_codigo_socio
                            Pv_Cuenta, --pn_cuen_numero_cuenta
                            0, --pn_estado_ant
                            1, --1=ACTIVA pn_estado_cambia
                            'SERVER', --pv_codigo_maquina
                            Pv_CodigoError); --pv_error
        if pv_codigoerror is not null then
           Pv_CodigoError:='Error activar cuenta Nro: ' || pv_cuenta || ' Prod: ' || pn_producto || ' Err: ' || Pv_CodigoError;
           return; 
        end if;
    end if;
    --fin activacion cuenta.
    
    Pv_CodigoError := null;
    Ln_NumeroTrx   := 0;

    SELECT secuencia3.nextval
    INTO   Ln_NumeroTrx
    FROM   sys.dual;
    if Ln_NumeroTrx = 0 then
       Pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
       return;
    end if;
    --dbms_output.put_line('secuencia ok');
    Pn_NumeroTrx := Ln_NumeroTrx;
    begin
      SELECT deb_cre, decode(deb_cre, 'C', 1, -1)
      INTO   Lv_DebitoCredito, Ln_Signo
      FROM   CONF_TRANSACCIONES_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx;
    exception when no_data_found then
      Pv_CodigoError := 'Atencion. No existe el Tipo de Transaccion ...';
      return;      
    end;
    --dbms_output.put_line('con trx ok');
    begin
      SELECT abreviado, afecta_caja, contabiliza
      INTO   Lv_Abreviado, Lv_AfectaCaja, Lv_Contabiliza
      FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx
      AND    codigo_concepto       = Pn_CodigoConcepto;
    exception when no_data_found then
      Pv_CodigoError := 'Atencion. No existe el Concepto ...';
      return;      
    end;
    --dbms_output.put_line('conceptos trx ok');
    --dbms_output.put_line('va actualizar #cta: ' || pv_cuenta || ' Prod: ' || Pn_producto);
    begin
      SELECT cuen_saldo_total, cuen_saldo_disp, codigo_socio
      INTO   Ln_SaldoTotal, Ln_SaldoDisp, Ln_codigoSocio
      FROM   CAPTA_CUENTAS_SOCIOS
      WHERE  cuen_numero_cuenta    = Pv_Cuenta
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_estado         IN (1,3)
      AND    codigo_producto       = Pn_Producto
      AND    codigo_empresa        = Pn_CodigoEmpresa;   
    exception when no_data_found then
      Pv_CodigoError := 'No existe cuenta #cta: ' || pv_cuenta || ' Prod: ' || Pn_producto || ' Con estado = 1';
      return;
    end;
    
    if Ln_SaldoDisp < 0 then
       Pv_CodigoError := 'Atencion.. Saldo no Disponible ...' || pv_cuenta || '  ' || Pn_producto || ' ' || to_char(Ln_SaldoDisp) ;
       return;
    end if;
    
    --dbms_output.put_line('cuenta ok');                                    
    INSERT INTO CAPTA_TRANSACCIONES_TN VALUES ( Ln_NumeroTrx,
                                     Pv_Cuenta,
                                     Pv_NumeroCmpte,
                                     sysdate,
                                     sysdate,
                                     Pn_CodigoUsuario,
                                     Lv_Abreviado,
                                     Lv_DebitoCredito,
                                     'N',
                                     Pn_CodigoTrx,
                                     nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0),
                                     nvl(Pn_ValorEfectivo,0),
                                     nvl(Pn_ValorCheque,0),
                                     Pn_Producto,
                                     Pn_CodigoAgencia,
                                     0,   -- cuando se imprima libreta
                                     '.', -- cuando se imprima libreta
                                     nvl(Pv_Observaciones,'.'),
                                     Pn_Moneda,
                                     Pn_CodigoEmpresa,
                                     Pn_CodigoSucursal,
                                     Pn_TipoCliente,
                                     Pn_ActividadFinanciera,
                                     Pn_CodigoConcepto,
                                     Pv_Maquina,
                                     Lv_AfectaCaja,
                                     Ln_SaldoTotal );
    
    -- mod. 15/11/2018
    if nvl(Pv_cuenta_contable,'Sin Cuenta')<>'Sin Cuenta' then
       insert into capta_transac_tn_cta_contable values 
       (Ln_NumeroTrx, Pv_cuenta_contable, 0);
    end if;
    -- fin mod 15/11/2018
    
    --==#region BLOQUEO ACREDITACIONES
    P_VERIFICA_RESTRICCION_TRANSA_SOCIOS(Pv_Cuenta,--pn_cuen_numero_cuenta     in number,
                                         Pn_Producto,--pn_codigo_producto        in number,
                                         Pn_CodigoTrx,--pn_codigo_transaccion     in number,
                                         Pn_CodigoConcepto,--pn_codigo_concepto        in number,
                                         lv_bloqueo,--                out varchar2,
                                         Pv_CodigoError --pv_error                  out varchar2
                                         );
    if Pv_CodigoError is null then
      if lv_bloqueo = 'B' then
        Pv_CodigoError:= 'El socio no puede realizar esta transaccion debido a que se encuentra RESTRINGIDO.';
        return;
      end if;
    else
      Pv_CodigoError:= 'ERROR BD: RESTRIC.TRANSA SOCIOS: '|| Pv_CodigoError;
      return;     
    end if;                                     
    --==#endregion BLOQUEO ACREDITACIONES 

    
    --Si el valor del cheque es mayor a 0 agrego en cuentas bloqueadas el motivo  
    --Antes de crear primero verificar que si existe el codigo de bloqueo 1 y si existe sumar el total de cheques en valor.  
    if ( Pn_ValorCheque * Ln_Signo ) > 0 then
         SELECT DESCRIPCION 
         INTO   LV_DESCRIPCION_BLOQUEO 
         FROM   CAPTA_CONCEPTOS_BLOQUEOS 
         WHERE  CODIGO_BLOQUEO=1;      
         UPDATE CAPTA_CUENTAS_BLOQUEADAS SET valor_bloqueo = nvl(valor_bloqueo,0) + ( Pn_ValorCheque * Ln_Signo )
         WHERE  cuen_numero_cuenta    = Pv_Cuenta
         AND    codigo_bloqueo        = 1
         AND    codigo_moneda         = Pn_Moneda
         AND    codigo_producto       = Pn_Producto
         AND    codigo_act_financiera = Pn_ActividadFinanciera
         AND    codigo_empresa        = Pn_CodigoEmpresa
         AND    codigo_tipo_cli       = Pn_TipoCliente;
         if sql%notfound then
            INSERT INTO CAPTA_CUENTAS_BLOQUEADAS VALUES ( Pn_Producto,
                                                    Pn_Moneda,
                                                    Pn_CodigoEmpresa,
                                                    Pn_ActividadFinanciera,
                                                    Pv_Cuenta,
                                                    sysdate,
                                                    null,
                                                    sysdate,
                                                    1,
                                                    LV_DESCRIPCION_BLOQUEO,
                                                    Pn_ValorCheque * Ln_Signo,
                                                    Pn_TipoCliente );
         end if;

         --===================================================
         --AGREGO UNA NOTIFICACION DE CREDITO VENCIDO CUANDO ES DEPOSITO CON CHEQUE CON COMPROMISO DE 48 HORAS 
         --DESPUES SIN CONSIDERAR LOS FINES DE SEMANA Y FERIADOS
         
         P_NOTIF_CRED_VENCIDO_DEPCHEQ( Pn_CodigoEmpresa,
                                       Ln_codigoSocio,
                                       Pn_CodigoUsuario,
                                       Lv_CodigoError);         
         if Lv_CodigoError is not null then
             Pv_CodigoError := Lv_CodigoError;
             return;
         end if;                                                     
         
         --===================================================
         
    end if;
    for r in ( SELECT codigo_regla, val_porc_rubro, Valor_Rubro, codigo_transaccion_rubro, codigo_concepto_transa_rubro,
                      mod_valor_rubro, cli_cont_rubro, tipo_ingegr_rubro
               FROM   CONF_RUBROS_TRANSAC_CAPTA
               WHERE  codigo_transaccion    = Pn_CodigoTrx
               AND    codigo_empresa        = Pn_CodigoEmpresa
               AND    codigo_producto       = Pn_Producto
               AND    codigo_act_financiera = Pn_ActividadFinanciera
               AND    codigo_moneda         = Pn_Moneda
               AND    codigo_concepto       = Pn_CodigoConcepto
               --AND    codigo_tipo_cli       = Pn_TipoCliente 
               ) loop
               for rd in ( SELECT * 
                          FROM   CONF_DETALLE_REGLAS_CALC_RUB
                          WHERE  codigo_regla   = r.codigo_regla
                          AND    codigo_empresa = Pn_CodigoEmpresa ) loop
                   null;
               end loop;
    --           dbms_output.put_line('bucle ok');
               if r.val_porc_rubro = 'V' then
                   Ln_ValorRubro := r.valor_rubro;
               end if;
               if r.val_porc_rubro = 'P' then
                   Ln_ValorRubro := Ln_Total * r.val_porc_rubro / 100;
               end if;
--               if r.mod_valor_rubro = 'S' then
--                   Ln_ValorRubro := Pn_ValorRubroDigitado;
--               end if;
               if r.cli_cont_rubro = 'C' then
                     Ln_ValorRubro := 0;   -- Pendiente segun documento
               end if;
               if r.cli_cont_rubro = 'S' then
                  begin
                    SELECT deb_cre, decode(deb_cre, 'C', 1, -1)
                    INTO   Lv_DebitoCreditoR, Ln_SignoR
                    FROM   CONF_TRANSACCIONES_TN
                    WHERE  codigo_empresa        = Pn_CodigoEmpresa
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_tipo_cli       = Pn_TipoCliente
                    AND    codigo_transaccion    = r.codigo_transaccion_rubro;
                  exception when no_data_found then
                    Pv_CodigoError := 'Atencion. No existe el Tipo de Transaccion ...';
                    return;      
                  end;
                  
                  begin
                    SELECT abreviado, afecta_caja, contabiliza
                    INTO   Lv_AbreviadoR, Lv_AfectaCajaR, Lv_ContabilizaR
                    FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
                    WHERE  codigo_empresa        = Pn_CodigoEmpresa
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_tipo_cli       = Pn_TipoCliente
                    AND    codigo_transaccion    = r.codigo_transaccion_rubro
                    AND    codigo_concepto       = r.codigo_concepto_transa_rubro;
                  exception when no_data_found then
                    Pv_CodigoError := 'Atencion. No tiene definido contabilizacion para rubro ...';
                    Pv_CodigoError:=null;
                    --return;      
                  end;

                  BEGIN
                    SELECT cuen_saldo_total
                    INTO   Ln_SaldoTotal
                    FROM   CAPTA_CUENTAS_SOCIOS
                    WHERE  cuen_numero_cuenta    = Pv_Cuenta
                    AND    codigo_act_financiera = Pn_ActividadFinanciera
                    AND    codigo_moneda         = Pn_Moneda
                    AND    codigo_estado         = 1
                    AND    codigo_producto       = Pn_Producto
                    AND    codigo_empresa        = Pn_CodigoEmpresa;     
                  EXCEPTION WHEN NO_DATA_FOUND THEN
                    dbms_output.put_line('No existe cuenta '||Pv_Cuenta||' '||Pn_Producto);
                  END;
                  
                  begin
                  INSERT INTO CAPTA_TRANSACCIONES_TN VALUES ( Ln_NumeroTrx,
                                                   Pv_Cuenta,
                                                   Pv_NumeroCmpte,
                                                   sysdate,
                                                   sysdate,
                                                   Pn_CodigoUsuario,
                                                   Lv_AbreviadoR,
                                                   Lv_DebitoCreditoR,
                                                   'N',
                                                   r.codigo_transaccion_rubro,
                                                   Ln_ValorRubro,
                                                   Ln_ValorRubro,
                                                   0,
                                                   Pn_Producto,
                                                   Pn_CodigoAgencia,
                                                   0,   -- cuando se imprima libreta
                                                   '.', -- cuando se imprima libreta
                                                   nvl(Pv_Observaciones,'.'),
                                                   Pn_Moneda,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoSucursal,
                                                   Pn_TipoCliente,
                                                   Pn_ActividadFinanciera,
                                                   r. codigo_concepto_transa_rubro,
                                                   Pv_Maquina,
                                                   Lv_AfectaCajaR,
                                                   Ln_SaldoTotal );
                 exception when others then
                   Pv_CodigoError:='ERRO TRANSACCION: AG: ' || Pn_CodigoAgencia || ' -- ' || sqlerrm;
                   return; 
                 end;                                  
      --         dbms_output.put_line('movimientos 2 ok');                                                   
              -- Contabiliza rubro 
                   if Lv_ContabilizaR = 'S' then
                      --contabiliza en tabla temporales
                      IF Lv_Contabiliza_en_Linea='N' THEN
                        PK_GENERA_MOVIMIENTOS.P_CONTABILIZA (r.codigo_transaccion_rubro,
                                                             Pn_ActividadFinanciera,
                                                             Pn_Producto,
                                                             Pn_Moneda,
                                                             Pn_TipoCliente,
                                                             r.codigo_concepto_transa_rubro,
                                                             Pn_CodigoSucursal,
                                                             Pn_CodigoEmpresa,
                                                             Pn_CodigoUsuario,
                                                             Ln_NumeroTrx,
                                                             Ln_ValorRubro,
                                                             Lv_CodigoError );
                        if Lv_CodigoError is not null then
                          Pv_CodigoError := 'CONT 11: ' ||  Lv_CodigoError;
                          return;
                        end if;                                                     
                      ELSE
                        --contabiliza en el modulo contable
                        PK_GENERA_MOVIMIENTOS.P_CONTA_EN_LINEA (r.codigo_transaccion_rubro,
                                                                Pn_ActividadFinanciera,
                                                                Pn_Producto,
                                                                Pn_Moneda,
                                                                Pn_TipoCliente,
                                                                r.codigo_concepto_transa_rubro,
                                                                ln_sucursal_Contabiliza,
                                                                Pn_CodigoEmpresa,
                                                                Ln_NumeroTrx,
                                                                Ln_ValorRubro,
                                                                'CONTA EN LINEA',
                                                                Lv_CodigoError );
                         if Lv_CodigoError is not null then
                             Pv_CodigoError := 'CONT 12: ' || Lv_CodigoError;
                             return;
                         end if;                                                                             
                      END IF;   
                                                                    
                  end if;
               end if;
    end loop;
    
          
    begin 
      select id_transa into Ln_IdTransa from conf_codigo_conceptos_tran_tn
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_producto       = Pn_Producto
      AND    codigo_transaccion    = Pn_CodigoTrx
      AND    codigo_concepto       = Pn_CodigoConcepto
      AND    codigo_tipo_cli       = Pn_TipoCliente;
    exception when no_data_found then
      Ln_IdTransa := 0;
    end;
    if Ln_IdTransa = 14 then --solo para transacciones con cuentas bancarias 
      begin                                      
        INSERT INTO CAPTA_TRANSACCIONES_BANCOS VALUES ( Pn_NumeroTrx,
                                                      Pn_CodigoEmpresa,
                                                      Lv_CuentaContableBanco,--se utiliza pra recibir la cuenta contable del banco
                                                      'Banco'
                                                      );                                      
      EXCEPTION WHEN OTHERS THEN
        Pv_CodigoError := sqlerrm;
      END;                                      
    end if;
    
    -- Contabilizacion
    if Lv_Contabiliza = 'S' then
       if ln_sucursal_Contabiliza <> ln_sucursal_socio  then
          IF Lv_Contabiliza_en_Linea='N' THEN
          --contabiliza en temporales                      

               for pc in ( SELECT * FROM CONF_PROCESOS_CONTABLES_TN
                           WHERE  codigo_empresa        = Pn_CodigoEmpresa
                           AND    codigo_moneda         = Pn_Moneda
                           AND    codigo_act_financiera = Pn_ActividadFinanciera
                           AND    codigo_producto       = Pn_Producto
                           AND    codigo_transaccion    = Pn_CodigoTrx
                           AND    codigo_concepto       = Pn_CodigoConcepto
                           AND    codigo_tipo_cli       = Pn_TipoCliente ) loop
                    if pc.tipo = 1 then
                        -- Efectua asiento contable de la oficina que utiliza la transaccion
                        PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                              Pn_ActividadFinanciera,
                                                              Pn_Producto,
                                                              Pn_Moneda,
                                                              Pn_TipoCliente,
                                                              Pn_CodigoConcepto,
                                                              Pn_CodigoSucursal,
                                                              Pn_CodigoEmpresa,
                                                              Pn_CodigoUsuario,
                                                              Ln_NumeroTrx,
                                                              Ln_Total,
                                                              pc.codigo_proc_contable,
                                                              Lv_CodigoError  );
                      if Lv_CodigoError is not null then
                          Pv_CodigoError := 'CONT 13: ' || Lv_CodigoError;
                          return;
                      end if;                           
                    end if;         
                    if pc.tipo = 2 then
                        -- Efectua asiento contable de la oficina donde corresponde el socio
                        PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                              Pn_ActividadFinanciera,
                                                              Pn_Producto,
                                                              Pn_Moneda,
                                                              Pn_TipoCliente,
                                                              Pn_CodigoConcepto,
                                                              Pn_SucursalSocio,
                                                              Pn_CodigoEmpresa,
                                                              Pn_CodigoUsuario,
                                                              Ln_NumeroTrx,
                                                              Ln_Total,
                                                              pc.codigo_proc_contable,
                                                              Lv_CodigoError  );
                      if Lv_CodigoError is not null then
                          Pv_CodigoError := 'CONT 14: ' || Lv_CodigoError;
                          return;
                      end if;                           
                    end if;                             



                        if pc.tipo = 3 then --OFICINA ADMINISTRACION
      
                          PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA_ADMIN ( Pn_CodigoTrx,
                                                                              Pn_ActividadFinanciera,
                                                                              Pn_Producto,
                                                                              Pn_Moneda,
                                                                              Pn_TipoCliente,
                                                                              Pn_CodigoConcepto,
                                                                              Pn_CodigoSucursal,
                                                                              Pn_CodigoEmpresa,
                                                                              Pn_CodigoUsuario,
                                                                              Ln_NumeroTrx,
                                                                              Ln_Total,
                                                                              pc.codigo_proc_contable,
                                                                              Pn_SucursalSocio,
                                                                              Lv_CodigoError  );
                          if Lv_CodigoError is not null then
                              Pv_CodigoError := 'CONT 15: ' || Lv_CodigoError||' tip3 ';
                              return;
                          end if;                           
                        end if;                             

                        if pc.tipo = 4 then --OFICINA ADMINISTRACION
                          --dbms_output.put_line('hace asiento contable');
                          p_revconta_administracion(Pn_CodigoTrx,
                                                      Pn_ActividadFinanciera,
                                                      Pn_Producto,
                                                      Pn_Moneda,
                                                      Pn_TipoCliente,
                                                      Pn_CodigoConcepto,
                                                      Pn_CodigoSucursal,--Donde se origina la transaccion                                                  
                                                      Pn_CodigoEmpresa,
                                                      Pn_CodigoUsuario,                             
                                                      Ln_NumeroTrx,                                                  
                                                      pc.codigo_proc_contable,                                                  
                                                      Ln_NumeroTrx,--trx.codigo_movimiento
                                                      sysdate,
                                                      Ln_Total,
                                                      Lv_CodigoError,
                                                      Pn_SucursalSocio --Donde es le socio
                                                      );



                          if Lv_CodigoError is not null then
                              Pv_CodigoError := Lv_CodigoError||' tip4 ';
                              return;
                          end if;                           
                        end if;                             

              end loop;
          else
          --contabiliza en linea, pasa los asientos directos al modulo de conta

               for pc in ( SELECT * FROM CONF_PROCESOS_CONTABLES_TN
                           WHERE  codigo_empresa        = Pn_CodigoEmpresa
                           AND    codigo_moneda         = Pn_Moneda
                           AND    codigo_act_financiera = Pn_ActividadFinanciera
                           AND    codigo_producto       = Pn_Producto
                           AND    codigo_transaccion    = Pn_CodigoTrx
                           AND    codigo_concepto       = Pn_CodigoConcepto
                           AND    codigo_tipo_cli       = Pn_TipoCliente ) loop
                    if pc.tipo = 1 then
                        -- Efectua asiento contable de la oficina que utiliza la transaccion
                        PK_GENERA_MOVIMIENTOS.P_CONTA_PROCCON_EN_LINEA ( Pn_CodigoTrx,
                                                                        Pn_ActividadFinanciera,
                                                                        Pn_Producto,
                                                                        Pn_Moneda,
                                                                        Pn_TipoCliente,
                                                                        Pn_CodigoConcepto,
                                                                        ln_sucursal_Contabiliza,
                                                                        Pn_CodigoEmpresa,
                                                                        Ln_NumeroTrx,
                                                                        Ln_Total,
                                                                        pc.codigo_proc_contable,
                                                                        'CONTA EN LINEA',
                                                                        Lv_CodigoError  );
                      if Lv_CodigoError is not null then
                          Pv_CodigoError := 'CONT 16: ' ||Lv_CodigoError;
                          return;
                      end if;                           
                    end if;         
                    if pc.tipo = 2 then
                        -- Efectua asiento contable de la oficina donde corresponde el socio
                        PK_GENERA_MOVIMIENTOS.P_CONTA_PROCCON_EN_LINEA ( Pn_CodigoTrx,
                                                                        Pn_ActividadFinanciera,
                                                                        Pn_Producto,
                                                                        Pn_Moneda,
                                                                        Pn_TipoCliente,
                                                                        Pn_CodigoConcepto,
                                                                        ln_sucursal_socio,
                                                                        Pn_CodigoEmpresa,
                                                                        Ln_NumeroTrx,
                                                                        Ln_Total,
                                                                        pc.codigo_proc_contable,
                                                                        'CONTA EN LINEA',
                                                                        Lv_CodigoError  );
                      if Lv_CodigoError is not null then
                          Pv_CodigoError := 'CONT 17: ' || Lv_CodigoError;
                          return;
                      end if;                           
                    end if;                             

                    if pc.tipo = 3 then --OFICINA ADMINISTRACION
                        PK_GENERA_MOVIMIENTOS.P_CONTA_PROCCON_ADMIN_EN_LINEA (Pn_CodigoTrx,
                                                                              Pn_ActividadFinanciera,
                                                                              Pn_Producto,
                                                                              Pn_Moneda,
                                                                              Pn_TipoCliente,
                                                                              Pn_CodigoConcepto,
                                                                              ln_sucursal_Contabiliza,
                                                                              Pn_CodigoEmpresa,
                                                                              Ln_NumeroTrx,
                                                                              Ln_Total,
                                                                              pc.codigo_proc_contable,
                                                                              ln_sucursal_socio,
                                                                              'CONTA EN LINEA',
                                                                              Lv_CodigoError  );
                        if Lv_CodigoError is not null then
                            Pv_CodigoError := 'CONT 18: ' || Lv_CodigoError||' tip3 ';
                            return;
                        end if;                           
                    end if;                             

                    if pc.tipo = 4 then --OFICINA ADMINISTRACION
                          --dbms_output.put_line('hace asiento contable');
                          p_revconta_administracion(Pn_CodigoTrx,
                                                      Pn_ActividadFinanciera,
                                                      Pn_Producto,
                                                      Pn_Moneda,
                                                      Pn_TipoCliente,
                                                      Pn_CodigoConcepto,
                                                      ln_sucursal_Contabiliza,--Donde se origina la transaccion                                                  
                                                      Pn_CodigoEmpresa,
                                                      Pn_CodigoUsuario,
                                                      Ln_NumeroTrx,                                                  
                                                      pc.codigo_proc_contable,                                                  
                                                      Ln_NumeroTrx,--trx.codigo_movimiento
                                                      sysdate,
                                                      Ln_Total,
                                                      Lv_CodigoError,
                                                      ln_sucursal_socio --Donde es le socio
                                                      );



                          if Lv_CodigoError is not null then
                              Pv_CodigoError := Lv_CodigoError||' tip4 ';
                              return;
                          end if;                           
                    end if;                             

              end loop;
          end if;  
       else 
          BEGIN 
            select COUNT(FORZAR_CONTABILIZACION) 
            INTO LN_FORZAR_CONTABILIZACION 
            FROM CONF_PROCESOS_CONTABLES_TN
            WHERE  codigo_empresa        = Pn_CodigoEmpresa
            AND    codigo_moneda         = Pn_Moneda
            AND    codigo_act_financiera = Pn_ActividadFinanciera
            AND    codigo_producto       = Pn_Producto
            AND    codigo_transaccion    = Pn_CodigoTrx
            AND    codigo_concepto       = Pn_CodigoConcepto
            AND    codigo_tipo_cli       = Pn_TipoCliente
            AND    FORZAR_CONTABILIZACION = 'S';
          exception when no_data_found then
            LN_FORZAR_CONTABILIZACION:=0;
          end;  
          if LN_FORZAR_CONTABILIZACION = 0 THEN
              IF Lv_Contabiliza_en_Linea='N' THEN
              --contabiliza en temporales                      
                PK_GENERA_MOVIMIENTOS.P_CONTABILIZA ( Pn_CodigoTrx,
                                                     Pn_ActividadFinanciera,
                                                     Pn_Producto,
                                                     Pn_Moneda,
                                                     Pn_TipoCliente,
                                                     Pn_CodigoConcepto,
                                                     Pn_CodigoSucursal,
                                                     Pn_CodigoEmpresa,
                                                     Pn_CodigoUsuario,
                                                     Ln_NumeroTrx,
                                                     Ln_Total,
                                                     Lv_CodigoError );
                if Lv_CodigoError is not null then
                    Pv_CodigoError := 'CONT 19: ' || Lv_CodigoError;
                    return;
                end if;           
              else                      
              --contabiliza en el modulo contable
                PK_GENERA_MOVIMIENTOS.P_CONTA_EN_LINEA (Pn_CodigoTrx,
                                                        Pn_ActividadFinanciera,
                                                        Pn_Producto,
                                                        Pn_Moneda,
                                                        Pn_TipoCliente,
                                                        Pn_CodigoConcepto,
                                                        ln_sucursal_Contabiliza,
                                                        Pn_CodigoEmpresa,
                                                        Ln_NumeroTrx,
                                                        Ln_Total,
                                                        'CONTA EN LINEA',
                                                        Lv_CodigoError );
                 if Lv_CodigoError is not null then
                     Pv_CodigoError := Lv_CodigoError;
                     return;
                 end if;                                                                             
               end if;  
          else
  --====================================================================
             for pc in ( SELECT * FROM CONF_PROCESOS_CONTABLES_TN
                         WHERE  codigo_empresa        = Pn_CodigoEmpresa
                         AND    codigo_moneda         = Pn_Moneda
                         AND    codigo_act_financiera = Pn_ActividadFinanciera
                         AND    codigo_producto       = Pn_Producto
                         AND    codigo_transaccion    = Pn_CodigoTrx
                         AND    codigo_concepto       = Pn_CodigoConcepto
                         AND    codigo_tipo_cli       = Pn_TipoCliente ) 
             loop
                  
                    IF Lv_Contabiliza_en_Linea='N' THEN
                    --contabiliza en temporales                      
                        if pc.tipo = 1 then
                            -- Efectua asiento contable de la oficina que utiliza la transaccion
                            PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                                  Pn_ActividadFinanciera,
                                                                  Pn_Producto,
                                                                  Pn_Moneda,
                                                                  Pn_TipoCliente,
                                                                  Pn_CodigoConcepto,
                                                                  Pn_CodigoSucursal,
                                                                  Pn_CodigoEmpresa,
                                                                  Pn_CodigoUsuario,
                                                                  Ln_NumeroTrx,
                                                                  Ln_Total,
                                                                  pc.codigo_proc_contable,
                                                                  Lv_CodigoError  );
                            if Lv_CodigoError is not null then
                              Pv_CodigoError := 'CONT 20: ' || Lv_CodigoError;
                              return;
                            end if;                           
                        end if;         
                        if pc.tipo = 2 then
                            -- Efectua asiento contable de la oficina donde corresponde el socio
                            PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( Pn_CodigoTrx,
                                                                  Pn_ActividadFinanciera,
                                                                  Pn_Producto,
                                                                  Pn_Moneda,
                                                                  Pn_TipoCliente,
                                                                  Pn_CodigoConcepto,
                                                                  Pn_SucursalSocio,
                                                                  Pn_CodigoEmpresa,
                                                                  Pn_CodigoUsuario,
                                                                  Ln_NumeroTrx,
                                                                  Ln_Total,
                                                                  pc.codigo_proc_contable,
                                                                  Lv_CodigoError  );
                          if Lv_CodigoError is not null then
                              Pv_CodigoError := Lv_CodigoError;
                              return;
                          end if;                           
                        end if;                             

                        if pc.tipo = 3 then --OFICINA ADMINISTRACION
            
                          PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA_ADMIN ( Pn_CodigoTrx,
                                                                              Pn_ActividadFinanciera,
                                                                              Pn_Producto,
                                                                              Pn_Moneda,
                                                                              Pn_TipoCliente,
                                                                              Pn_CodigoConcepto,
                                                                              Pn_CodigoSucursal,
                                                                              Pn_CodigoEmpresa,
                                                                              Pn_CodigoUsuario,
                                                                              Ln_NumeroTrx,
                                                                              Ln_Total,
                                                                              pc.codigo_proc_contable,
                                                                              Pn_SucursalSocio,
                                                                              Lv_CodigoError  );
                          if Lv_CodigoError is not null then
                              Pv_CodigoError := 'CONT 21: ' || Lv_CodigoError||' tip3 ';
                              return;
                          end if;                           
                        end if;                             
                    else
                      --CONTABILIZA DIRECTAMENTE EN EL MODULO CONTABLE  
                        if pc.tipo = 1 then
                            -- Efectua asiento contable de la oficina que utiliza la transaccion
                            PK_GENERA_MOVIMIENTOS.P_CONTA_PROCCON_EN_LINEA (Pn_CodigoTrx,
                                                                            Pn_ActividadFinanciera,
                                                                            Pn_Producto,
                                                                            Pn_Moneda,
                                                                            Pn_TipoCliente,
                                                                            Pn_CodigoConcepto,
                                                                            ln_sucursal_Contabiliza,
                                                                            Pn_CodigoEmpresa,
                                                                            Ln_NumeroTrx,
                                                                            Ln_Total,
                                                                            pc.codigo_proc_contable,
                                                                            'CONTA EN LINEA',
                                                                            Lv_CodigoError  );
                            if Lv_CodigoError is not null then
                              Pv_CodigoError := 'CONT -22-: ' || Lv_CodigoError;
                              return;
                            end if;                           
                        end if;         
                        if pc.tipo = 2 then
                            -- Efectua asiento contable de la oficina donde corresponde el socio
                            PK_GENERA_MOVIMIENTOS.P_CONTA_PROCCON_EN_LINEA (Pn_CodigoTrx,
                                                                            Pn_ActividadFinanciera,
                                                                            Pn_Producto,
                                                                            Pn_Moneda,
                                                                            Pn_TipoCliente,
                                                                            Pn_CodigoConcepto,
                                                                            ln_sucursal_socio,
                                                                            Pn_CodigoEmpresa,
                                                                            Ln_NumeroTrx,
                                                                            Ln_Total,
                                                                            pc.codigo_proc_contable,
                                                                            'CONTA EN LINEA',
                                                                            Lv_CodigoError  );
                          if Lv_CodigoError is not null then
                              Pv_CodigoError := 'CONT 22: ' || Lv_CodigoError;
                              return;
                          end if;                           
                        end if;                             

                        if pc.tipo = 3 then --OFICINA ADMINISTRACION
            
                          PK_GENERA_MOVIMIENTOS.P_CONTA_PROCCON_ADMIN_EN_LINEA (Pn_CodigoTrx,
                                                                                Pn_ActividadFinanciera,
                                                                                Pn_Producto,
                                                                                Pn_Moneda,
                                                                                Pn_TipoCliente,
                                                                                Pn_CodigoConcepto,
                                                                                ln_sucursal_Contabiliza,
                                                                                Pn_CodigoEmpresa,
                                                                                Ln_NumeroTrx,
                                                                                Ln_Total,
                                                                                pc.codigo_proc_contable,
                                                                                ln_sucursal_socio,
                                                                                'CONTA EN LINEA',
                                                                                Lv_CodigoError  );
                          if Lv_CodigoError is not null then
                              Pv_CodigoError := 'CONT 23: ' || Lv_CodigoError||' tip3 ';
                              return;
                          end if;                           
                        end if;                             
                    end if; 
            end loop;
          end if;  
        end if;
    end if;

   /*Temporal pra capturar tiempos*/  
    INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, '2 Ingresa Licitud:' || Pv_NumeroCmpte,  'PK_GENERA_MOVIMIENTOS.P_TRANSACCION');
   
    --llama licitud. 21/12/2021
    begin
      -- Call the procedure
      begin 
          select codigo_socio
          into Ln_codigo_socio
          from capta_cuentas_socios 
          where cuen_numero_cuenta=pv_cuenta
          and codigo_producto=Pn_Producto;
      exception when others then
          Pv_CodigoError:='No se puede localizar socio para la licitud...' || sqlerrm;
          return; 
      end;    

      
      --30/09/2021 genera licitud.  
      pk_admin_licitud.p_genera_licitud('TRANSACCIONES',
                                        Ln_codigo_socio, -- pn_codigo_socio,
                                        pn_producto,
                                        Pn_CodigoTrx, 
                                        pn_codigoconcepto,
                                        Pn_Moneda,
                                        Ln_NumeroTrx,
                                        Pn_CodigoEmpresa,
                                        Pn_CodigoUsuario,
                                        Pn_CodigoSucursal,
                                        Pn_socio_origen, --para transf.
                                        Pv_licitud,
                                        Pv_CodigoError
                                        ); 

       if Pv_CodigoError is not null then
          Pv_CodigoError:='Error al generar licitud.. ' || Pv_CodigoError; 
          return;     
       end if;
    exception when others then
      Pv_CodigoError:='No sepuede generar licitud.... ' || sqlerrm;
      return;
    end;
    
    /*Temporal pra capturar tiempos*/  
    INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, '3 Termina Licitud:' || Pv_NumeroCmpte,  'PK_GENERA_MOVIMIENTOS.P_TRANSACCION'); 
   
   /*Temporal pra capturar tiempos*/  
    INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, 'SALIDA:' || Pv_NumeroCmpte ||'codTrx:' || Pn_CodigoTrx||'tot:'||Ln_Total,  'PK_GENERA_MOVIMIENTOS.P_TRANSACCION'); 

  EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError:='Exception BD: TRANSACCIONES: ' ||  sqlerrm;
  END P_TRANSACCION;
END PK_GENERA_MOVIMIENTOS;
/
