CREATE OR REPLACE PACKAGE PK_TRANSACCIONES
IS
   TYPE ref_cursor IS REF CURSOR;


   PROCEDURE P_MONEDA (Pn_Codigo_Empresa   IN     VARCHAR2,
                       c_MONEDA               OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_PRODUCTOS (Pn_Codigo_Usuario   IN     NUMBER,
                          Pn_Codigo_moneda    IN     NUMBER,
                          Pn_Tipo_cliente     IN     NUMBER,
                          Pn_Codigo_Empresa   IN     NUMBER,
                          C_PRODUCTOS            OUT ref_cursor);

   --===============================================================
   --===============================================================
   PROCEDURE P_PRODUCTOS_ESTCUE ( Pn_Codigo_Usuario   IN     NUMBER,
                                  Pn_Codigo_moneda    IN     NUMBER,
                                  Pn_Tipo_cliente     IN     NUMBER,
                                  Pn_Codigo_Empresa   IN     NUMBER,
                                  C_PRODUCTOS            OUT ref_cursor);
   --===============================================================
   --===============================================================

   PROCEDURE P_TRANSACCIONES (Pn_Codigo_Usuario    IN     NUMBER,
                              Pn_Codigo_producto   IN     NUMBER,
                              Pn_Codigo_moneda     IN     NUMBER,
                              Pn_Tipo_cliente      IN     NUMBER,
                              Pn_Codigo_Empresa    IN     NUMBER,
                              C_TRANSACCIONES_TN      OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_CONCEPTOS_TRANSACCION (
      Pn_Codigo_Usuario       IN     NUMBER,
      Pn_Codigo_producto      IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_Tipo_cliente         IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      Pn_Codigo_Empresa       IN     NUMBER,
      c_conceptos                OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_TIPO_PERSONA (Pn_Codigo_Empresa   IN     VARCHAR2,
                             C_TIPO_PERSONA         OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_CUENTAS_SOCIOS (Pn_Codigo_producto          IN     NUMBER,
                               Pn_Codigo_moneda            IN     NUMBER,
                               Pn_Tipo_cliente             IN     NUMBER,
                               Pn_Codigo_Empresa           IN     NUMBER,
                               Pv_Filtro                   IN     VARCHAR2,
                               Pv_Filtro_Cedula            IN     VARCHAR2,
                               C_SOCIOS_CLIENTES_CUENTAS      OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_OBTIENE_CUENTA (Pn_NumeroCuenta      IN     NUMBER,
                               Pn_Codigo_producto   IN     NUMBER,
                               Pn_Codigo_moneda     IN     NUMBER,
                               Pn_Tipo_cliente      IN     NUMBER,
                               Pn_Codigo_Empresa    IN     NUMBER,
                               C_CUENTAS            OUT ref_cursor,
                               C_FIRMANTES          OUT ref_cursor,
                               Pv_Mensajeria        OUT VARCHAR2,
                                Pv_Error               out varchar2);

   --===============================================================
   --===============================================================

   PROCEDURE P_DESGLOSE_EFECTIVO (Pn_Codigo_Empresa     IN     NUMBER,
                                  Pn_Codigo_moneda      IN     NUMBER,
                                  C_DESGLOSE_EFECTIVO      OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_VALIDA_APERTURA_CAJA (Pn_Codigo_Empresa       IN     NUMBER,
                                     Pn_Codigo_Sucursal      IN     NUMBER,
                                     Pn_Codigo_Agencia       IN     NUMBER,
                                     Pn_Codigo_moneda        IN     NUMBER,
                                     Pn_Tipo_cliente         IN     NUMBER,
                                     Pn_Codigo_Producto      IN     NUMBER,
                                     Pn_Codigo_Transaccion   IN     NUMBER,
                                     Pn_Codigo_Concepto      IN     NUMBER,
                                     Pn_Codigo_Usuario       IN     NUMBER,
                                     Pv_Error                   OUT VARCHAR2);

   --===============================================================
   --===============================================================

   PROCEDURE P_CONFIGURA_TRANSACCION (
      Pn_Codigo_Empresa         IN     NUMBER,
      Pn_Codigo_moneda          IN     NUMBER,
      Pn_Tipo_cliente           IN     NUMBER,
      Pn_Codigo_Producto        IN     NUMBER,
      Pn_Codigo_Transaccion     IN     NUMBER,
      Pn_Codigo_Concepto        IN     NUMBER,
      C_CONFIGURA_TRANSACCION      OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_COMPLETA_DESGLOSE_EFECTIVO (
      Pn_Codigo_Empresa       IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_codigo_Desglose      IN     NUMBER,
      Pn_Cantidad             IN     NUMBER,
      Pn_Tipo_cliente         IN     NUMBER,
      Pn_Codigo_Producto      IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      Pn_Codigo_Concepto      IN     NUMBER,
      Pn_NumeroTrx            IN     NUMBER,
      Pv_Error                   OUT VARCHAR2);

   --===============================================================
   --===============================================================

   PROCEDURE P_COMPLETA_DESGLOSE_CHEQUES (
      Pn_Codigo_Empresa         IN     NUMBER,
      Pn_Codigo_moneda          IN     NUMBER,
      Pn_codigo_sucursal        IN     NUMBER,
      Pn_codigo_Agencia         IN     NUMBER,
      Pn_Codigo_Producto        IN     NUMBER,
      Pn_Codigo_Transaccion     IN     NUMBER,
      Pn_Codigo_Concepto        IN     NUMBER,
      Pn_Codigo_Banco           IN     NUMBER,
      Pn_Codigo_Efectiviza      IN     NUMBER,
      Pv_Numero_Cheque          IN     VARCHAR2,
      Pv_Numero_Cuenta_Cheque   IN     VARCHAR2,
      Pn_ValorCheque            IN     NUMBER,
      Pn_NumeroTrx              IN     NUMBER,
      Pv_Error                     OUT VARCHAR2);

   --===============================================================
   --===============================================================

   PROCEDURE P_SELECCION_CHEQUES (Pn_Codigo_Empresa   IN     NUMBER,
                                  C_PER_EFEC             OUT ref_cursor,
                                  C_BANCOS               OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_CUENTAS_BANCOS (Pn_Codigo_Empresa   IN     NUMBER,
                               C_CUENTAS_BANCOS       OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_GRABA_TRANSACCION_TN (Pn_Codigo_Empresa       IN     NUMBER,
                                     Pn_Codigo_moneda        IN     NUMBER,
                                     Pn_Tipo_cliente         IN     NUMBER,
                                     Pn_codigo_sucursal      IN     NUMBER,
                                     Pn_codigo_Agencia       IN     NUMBER,
                                     Pn_Codigo_Producto      IN     NUMBER,
                                     Pn_Codigo_Transaccion   IN     NUMBER,
                                     Pn_Codigo_Concepto      IN     NUMBER,
                                     Pv_Cuenta_Bancos        IN     VARCHAR2,
                                     Pn_Cuen_Numero_Cuenta   IN     NUMBER,
                                     Pv_Identificacion       IN     VARCHAR2,
                                     Pv_Numero_Comprobante   IN     VARCHAR2,
                                     Pn_ValorEfectivo        IN     NUMBER,
                                     Pn_ValorCheque          IN     NUMBER,
                                     Pv_Observaciones        IN     VARCHAR2,
                                     Pv_Maquina              IN     VARCHAR2,
                                     Pn_Codigo_Usuario       IN     NUMBER,
                                     Pv_ced_realiza_transa   IN     VARCHAR2,
                                     Pv_nomb_realiza_transa  IN     VARCHAR2, 
                                     Pv_cuenta_contable      IN     VARCHAR2,
                                     Pv_fecha_transaccion    OUT    varchar2,
                                     Pv_Consep               OUT    varchar2,
                                     Pn_NumeroTrx            OUT    NUMBER,
                                     Pv_Error                OUT    VARCHAR2,
                                     pv_id_pers_realiza_transa  in varchar2 default 'C');

                                  
   --===============================================================
   --===============================================================

 PROCEDURE P_DATOS_LICITUD_FONDOS (Pn_Cuen_Numero_Cuenta   IN     NUMBER,
                                   Pn_Codigo_Producto      IN     NUMBER,    
                                   Pn_Codigo_Moneda        IN     NUMBER,
                                   Pn_Codigo_Empresa       IN     NUMBER,
                                   Pn_secuencia            IN     NUMBER,
                                   C_LICITUD               OUT ref_cursor,
                                   pv_error                out varchar2);
 

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_TRANSACCIONES_TN( Pn_Codigo_Empresa        in number,
                                      Pn_Codigo_Moneda         in number,
                                      Pn_Codigo_Producto       in number,
                                      Pn_Cuen_Numero_cuenta    in number,
                                      Pd_fecha_Inicial         in date,
                                      Pd_fecha_Final           in date,
                                      C_LISTA_TRANSACCIONES_TN out ref_cursor);

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_TRANSACCIONES_TN (Pn_Codigo_empresa        in number,
                                      Pn_Codigo_Moneda         in number,
                                      Pn_Codigo_Producto       in number,
                                      Pn_Cuen_Numero_cuenta    in number,
                                      Pn_NumeroTrx             in number,
                                      C_TRANSACCION_TN         out ref_cursor,
                                      C_BILLETES_100           out ref_cursor,
                                      C_DATOS_ADIC             out ref_cursor,
                                      C_DESGLOSE_MONEDA        out ref_cursor,
                                      C_DESGLOSE_CHEQUES       out ref_cursor
                                      );

  --===============================================================
  --===============================================================

   PROCEDURE P_TRANSACCIONES_OT (Pn_Codigo_Usuario    IN     NUMBER,
                                 Pn_Codigo_moneda     IN     NUMBER,
                                 Pn_Codigo_Empresa    IN     NUMBER,
                                 C_TRANSACCIONES_OT      OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_CONCEPTOS_TRANSACCION_OT (
      Pn_Codigo_Usuario          IN     NUMBER,
      Pn_Codigo_moneda           IN     NUMBER,
      Pn_codigo_ot_transaccion   IN     NUMBER,
      Pn_Codigo_Empresa          IN     NUMBER,
      c_conceptos_ot                OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_LISTA_CONCEPTOS_OT (Pn_Codigo_moneda           IN     NUMBER,
                                   Pn_codigo_ot_transaccion   IN     NUMBER,
                                   Pn_Codigo_Empresa          IN     NUMBER,
                                   c_conceptos_ot             OUT ref_cursor);

   --===============================================================
   --===============================================================
   PROCEDURE P_VALIDA_APERTURA_CAJA_OT (Pn_Codigo_Empresa    IN     NUMBER,
                                        Pn_Codigo_Sucursal   IN     NUMBER,
                                        Pn_Codigo_Agencia    IN     NUMBER,
                                        Pn_Codigo_moneda     IN     NUMBER,
                                        Pn_Codigo_Usuario    IN     NUMBER,
                                        Pv_Error                OUT VARCHAR2);

   --===============================================================
   --===============================================================
   PROCEDURE P_CONFIGURA_TRANSACCION_OT (
      Pn_Codigo_Empresa            IN     NUMBER,
      Pn_Codigo_moneda             IN     NUMBER,
      Pn_codigo_ot_transaccion     IN     NUMBER,
      Pn_Codigo_Concepto_ot        IN     NUMBER,
      C_CONFIGURA_TRANSACCION_OT      OUT ref_cursor);

   --===============================================================
   --===============================================================

   PROCEDURE P_COMPLETA_DESGLOSE_EFECT_OT (
      Pn_Codigo_Empresa    IN     NUMBER,
      Pn_Codigo_moneda     IN     NUMBER,
      Pn_codigo_Desglose   IN     NUMBER,
      Pn_Cantidad          IN     NUMBER,
      Pn_NumeroTrx         IN     NUMBER,
      Pv_Error                OUT VARCHAR2);

   --===============================================================
   --===============================================================

   PROCEDURE P_COMPLETA_DESGLOSE_CHEQUES_OT (
      Pn_Codigo_Empresa         IN     NUMBER,
      Pn_Codigo_moneda          IN     NUMBER,
      Pn_codigo_sucursal        IN     NUMBER,
      Pn_codigo_Agencia         IN     NUMBER,
      Pn_Codigo_Banco           IN     NUMBER,
      Pn_Codigo_Efectiviza      IN     NUMBER,
      Pv_Numero_Cheque          IN     VARCHAR2,
      Pv_Numero_Cuenta_Cheque   IN     VARCHAR2,
      Pn_ValorCheque            IN     NUMBER,
      Pn_NumeroTrx              IN     NUMBER,
      Pv_Error                     OUT VARCHAR2);

   --===============================================================
   --===============================================================
   PROCEDURE P_SUCURSALES (Pn_Codigo_Empresa   IN     NUMBER,
                           C_SUCURSALES           OUT ref_cursor);

   --===============================================================
   --===============================================================
   PROCEDURE P_GRABA_TRANSACCION_OT ( Pn_Codigo_Empresa          IN     NUMBER,
                                      Pn_Codigo_moneda           IN     NUMBER,
                                      Pn_codigo_sucursal         IN     NUMBER,
                                      Pn_codigo_Agencia          IN     NUMBER,
                                      Pn_Codigo_Ot_Transaccion   IN     NUMBER,
                                      Pn_Codigo_Concepto_ot      IN     NUMBER,
                                      Pv_Cuenta_Bancos           IN     VARCHAR2,
                                      Pv_Numero_Comprobante      IN     VARCHAR2,
                                      Pn_ValorEfectivo           IN     NUMBER,
                                      Pn_ValorCheque             IN     NUMBER,
                                      Pv_Observaciones           IN     VARCHAR2,
                                      Pv_Maquina                 IN     VARCHAR2,
                                      Pn_Codigo_Usuario          IN     NUMBER,
                                      Pn_sucursal_destino        IN     NUMBER,
                                      Pv_ced_realiza_transa      IN     VARCHAR2,
                                      Pv_nomb_realiza_transa     IN     VARCHAR2,
                                      Pd_fecha_transaccion       OUT    date,
                                      Pn_NumeroTrx               OUT    NUMBER,
                                      Pv_Error                   OUT    VARCHAR2,
                                      Pn_NumeroTransac           in number default 0);

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_TRANSACCIONES_OT( Pn_Codigo_Empresa        in number,
                                      Pn_Codigo_Moneda         in number,
                                      Pd_fecha_Inicial         in date,
                                      Pd_fecha_Final           in date,
                                      Pn_codigo_sucursal       IN NUMBER,
                                      Pn_codigo_usuario        in number,
                                      C_LISTA_TRANSACCIONES_OT out ref_cursor);

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_TRANSACCIONES_OT (Pn_Codigo_empresa        in number,
                                      Pn_Codigo_Moneda         in number,
                                      Pn_NumeroTrx             in number,
                                      C_TRANSACCION_OT         out ref_cursor,
                                      C_BILLETES_100           out ref_cursor,
                                      C_DATOS_ADIC             out ref_cursor,
                                      C_DESGLOSE_MONEDA        out ref_cursor,
                                      C_DESGLOSE_CHEQUES       out ref_cursor);

   --===============================================================
   --===============================================================
   --             TRANSFERENCIAS ENTRE CUENTAS
   --===============================================================

   PROCEDURE P_PRODUCTOS_ORIGEN (Pn_Codigo_moneda     IN     NUMBER,
                                 Pn_Tipo_cliente      IN     NUMBER,
                                 Pn_Codigo_Empresa    IN     NUMBER,
                                 C_PRODUCTOS_ORIGEN      OUT ref_cursor);

   --===============================================================
   --===============================================================
   PROCEDURE P_PRODUCTOS_DESTINO (Pn_Codigo_moneda      IN     NUMBER,
                                  Pn_Tipo_cliente       IN     NUMBER,
                                  Pn_Codigo_Empresa     IN     NUMBER,
                                  C_PRODUCTOS_DESTINO      OUT ref_cursor);

   --===============================================================
   --===============================================================
   PROCEDURE P_TRANSACCIONES_ORIGEN (
      Pn_Codigo_Empresa        IN     NUMBER,
      Pn_Codigo_moneda         IN     NUMBER,
      Pn_Tipo_cliente          IN     NUMBER,
      Pn_Codigo_producto       IN     NUMBER,
      C_TRANSACCIONES_ORIGEN      OUT ref_cursor);

   --===============================================================
   --===============================================================
   PROCEDURE P_TRANSACCIONES_DESTINO (
      Pn_Codigo_Empresa         IN     NUMBER,
      Pn_Codigo_moneda          IN     NUMBER,
      Pn_Tipo_cliente           IN     NUMBER,
      Pn_Codigo_producto        IN     NUMBER,
      C_TRANSACCIONES_DESTINO      OUT ref_cursor);

   --===============================================================
   --===============================================================
   PROCEDURE P_CONCEPTOS_TRANSACCION_ORIGEN (
      Pn_Codigo_Empresa       IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_Tipo_cliente         IN     NUMBER,
      Pn_Codigo_producto      IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      C_CONCEPTOS_ORIGEN         OUT ref_cursor);

   --===============================================================
   --===============================================================
   PROCEDURE P_CONCEPTOS_TRANSACCION_DEST (
      Pn_Codigo_Empresa       IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_Tipo_cliente         IN     NUMBER,
      Pn_Codigo_producto      IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      C_CONCEPTOS_DESTINO        OUT ref_cursor);

   --===============================================================
   --===============================================================
   PROCEDURE P_GRABAR_TRANSFERENCIA (
      Pn_Codigo_Empresa               IN     NUMBER,
      Pn_Codigo_moneda                IN     NUMBER,
      Pn_Tipo_cliente                 IN     NUMBER,
      Pn_codigo_sucursal              IN     NUMBER,
      Pn_codigo_Agencia               IN     NUMBER,
      Pn_Codigo_Producto_Origen       IN     NUMBER,
      Pn_Codigo_Transaccion_Origen    IN     NUMBER,
      Pn_Codigo_Concepto_Origen       IN     NUMBER,
      Pn_Cuen_Numero_Cuenta_Origen    IN     NUMBER,
      Pn_Cuen_Numero_Libreta_Origen   IN     VARCHAR2,
      Pn_Codigo_Producto_Dest         IN     NUMBER,
      Pn_Codigo_Transaccion_Dest      IN     NUMBER,
      Pn_Codigo_Concepto_Dest         IN     NUMBER,
      Pn_Cuen_Numero_Cuenta_Dest      IN     NUMBER,
      Pn_Cuen_Numero_Libreta_Dest     IN     VARCHAR2,
      Pv_Identificacion_Origen        IN     VARCHAR2,
      Pv_Identificacion_dest          IN     VARCHAR2,
      Pv_Numero_Comprobante           IN     VARCHAR2,
      Pn_Valor_Transferido            IN     NUMBER,
      Pv_Observaciones                IN     VARCHAR2,
      Pv_Host                         IN     VARCHAR2,
      Pn_Codigo_Usuario               IN     NUMBER,
      Pn_NumeroTrx_Origen             OUT NUMBER,
      Pn_NumeroTrx_Destino            OUT NUMBER,
      Pn_Numero_Transferencia         OUT NUMBER,
      Pv_Error                        OUT VARCHAR2,
      Pv_licitud                      OUT    VARCHAR2);
      
  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_TRANSFER( Pn_Codigo_Empresa     in number,
                              Pn_Cuen_Numero_cuenta in number,
                              C_LISTA_TRANSFER      out ref_cursor);

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_TRANSFER (Pn_Codigo_empresa  in number,
                              Pn_Numero_Transfer in number,
                              C_BUSCA_TRANSFER   out ref_cursor,
                              C_CUENTAS_ORIGEN   out ref_cursor,
                              C_CUENTAS_DESTINO  out ref_cursor);
  --================
  PROCEDURE P_CONS_BLOQ_DESBLOQ (Pn_NumeroCuenta      IN     NUMBER,
                               Pn_Codigo_producto     IN     NUMBER,
                               Pn_Codigo_moneda       IN     NUMBER,
                               Pn_Tipo_cliente        IN     NUMBER,
                               Pn_Codigo_Empresa      IN     NUMBER,
                               Pn_CodigoUsuario       IN     NUMBER,
                               C_DATOS_SOCIO_CUENTA   OUT ref_cursor,
                               C_CUENTAS_BLOQ         OUT ref_cursor,
                               C_TIPOS_BLOQUEOS       OUT ref_cursor);

  PROCEDURE P_GRABA_BLOQ_DESBLOQ (Pv_Bloqueo_Desbloq    IN     varchar2,
                                 Pn_Valor_Bloq_Desbloq  IN     NUMBER,
                                 Pn_Codigo_Bloq_Desbloq IN     number,
                                 Pn_NumeroCuenta        IN     NUMBER,
                                 Pn_Codigo_producto     IN     NUMBER,
                                 Pn_Codigo_moneda       IN     NUMBER,
                                 Pn_Tipo_cliente        IN     NUMBER,
                                 Pn_Codigo_Empresa      IN     NUMBER,
                                 Pn_CodigoUsuario       IN     NUMBER,
                                 pv_codigo_error        out    varchar2);

----==================================================================================
----================================ Reimpresion de Licitudes ========================

PROCEDURE P_DAT_REIM_LICITUD   ( Pn_Cuen_Numero_Cuenta   IN     NUMBER,
                                 Pn_Codigo_Producto      IN     NUMBER,    
                                 Pn_Codigo_Moneda        IN     NUMBER,
                                 Pn_Codigo_Empresa       IN     NUMBER,
                                 Pn_secuencia            IN     NUMBER,
                                 C_LICITUD               OUT ref_cursor );
                                 
PROCEDURE P_REIMPRIME_LICITUD  ( Pn_codigo_socio         IN     VARCHAR2,
                                 Pd_fecha_ini            IN     DATE,
                                 Pd_fecha_fin            IN     DATE,
                                 Pv_opcion               IN     VARCHAR2,
                                 Pv_Error                OUT    VARCHAR2,
                                 C_LICITUD               OUT ref_cursor);

  --===============================================================
  --=============================================================== 
   --agregado el 24/01/2018
   PROCEDURE P_GRABA_SERIES_BILLETES (
      Pn_Codigo_Empresa       IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_codigo_Desglose      IN     NUMBER,
      Pn_Codigo_Producto      IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      Pn_Codigo_Concepto      IN     NUMBER,
      Pn_NumeroTrx            IN     NUMBER,
      pv_serie_billete        IN     varchar2,
      Pn_val_transa_cod_desg  IN     NUMBER,
      Pv_Error                OUT    VARCHAR2);

  --===============================================================
  --=============================================================== 
   PROCEDURE P_GRABA_SERIES_BILL_OT (
              Pn_Codigo_Empresa       IN     NUMBER,
              Pn_Codigo_moneda        IN     NUMBER,
              Pn_codigo_Desglose      IN     NUMBER,
              Pn_Codigo_Producto      IN     NUMBER,
              Pn_Codigo_Transaccion   IN     NUMBER,
              Pn_Codigo_Concepto      IN     NUMBER,
              Pn_NumeroTrx            IN     NUMBER,
              pv_serie_billete        IN     varchar2,
              Pn_val_transa_cod_desg  IN     NUMBER,
              Pv_Error                OUT    VARCHAR2);     
              
  --===============================================================
  --=============================================================== 
   PROCEDURE P_VERIFICA_REG_SERIES_BILL (Pn_Codigo_Empresa       IN     NUMBER,
                                         Pn_Codigo_moneda        IN     NUMBER,
                                         Pn_Codigo_Producto      IN     NUMBER,
                                         Pn_Codigo_Transaccion   IN     NUMBER,
                                         Pn_Codigo_Concepto      IN     NUMBER,
                                         pv_omite_registro       OUT    VARCHAR2,
                                         Pv_Error                OUT    VARCHAR2);

   --===============================================================
   --===============================================================
   PROCEDURE P_VERIFICA_ASIENTO_CONTA_TN (Pn_Codigo_Usuario       IN  NUMBER,
                                          Pn_Codigo_Moneda        IN  NUMBER,
                                          Pn_Codigo_Producto      IN  NUMBER,
                                          Pn_Codigo_Transaccion   IN  NUMBER,
                                          Pn_Codigo_Concepto      IN  NUMBER,
                                          Pn_Codigo_Empresa       IN  NUMBER,
                                          Pv_elige_cta_contable   OUT VARCHAR2,
                                          Pv_error                out VARCHAR2);   
                                          
   --===============================================================
   --===============================================================
   PROCEDURE P_OBTIENE_TRANSACCION (Pn_Codigo_empresa        in number,
                                    Pn_Codigo_Moneda         in number,
                                    Pn_Codigo_Producto       in number,
                                    Pn_Cuen_Numero_cuenta    in number,
                                    Pn_NumeroTrx             in number,
                                    Pd_fecha_transa          in date,
                                    C_TRANSACCION_TN         out ref_cursor,
                                    pv_error                 out varchar2
                                    );
                                    
       --Resumen transacciones diarias
   --===============================================================
   --===============================================================
   PROCEDURE P_LISTA_USUARIOS_TRANSA (pv_tipo_busqueda         in varchar2,
                                      pv_filtro                in varchar2,
                                      pn_codigo_sucursal       in number,
                                      pv_codigo_rol            in varchar2,
                                      C_USUARIOS_TRANSA        out ref_cursor,
                                      pv_error                 out varchar2);
                                      
   --===============================================================
   --===============================================================
   PROCEDURE P_OBTIENE_TRANSA_USUARIOS (pn_codigo_usuario       in number,
                                        pn_codigo_producto      in number,
                                        pn_codigo_empresa       in number,
                                        C_TRANSACCION_TN        out ref_cursor,
                                        pv_error                out varchar2);
                                        
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_TRANSA_REVERSOS (pn_codigo_movimiento   in number,
                                       pn_codigo_movi_rev     in number,
                                       pn_codigo_movi_rev_des in number,
                                       pn_codigo_empresa      in number,
                                       pn_codigo_agencia      in number,
                                       pn_codigo_sucursal     in number,
                                       pn_codigo_usuario      in number,
                                       pv_nombre_maquina      in varchar2,
                                       pv_observaciones       in varchar2,
                                       pv_error               out varchar2);
                                       
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_REV_TRANS_INTERNAS (Pn_Codigo_Empresa               IN NUMBER,
                                          Pn_Codigo_moneda                IN NUMBER,
                                          Pn_Tipo_cliente                 IN NUMBER,
                                          Pn_codigo_sucursal              IN NUMBER,
                                          Pn_codigo_Agencia               IN NUMBER,
                                          Pn_Codigo_Producto_Origen       IN NUMBER,
                                          Pn_Codigo_Transaccion_Origen    IN NUMBER,
                                          Pn_Codigo_Concepto_Origen       IN NUMBER,
                                          Pn_Cuen_Numero_Cuenta_Origen    IN NUMBER,
                                          Pn_Codigo_Producto_Dest         IN NUMBER,
                                          Pn_Codigo_Transaccion_Dest      IN NUMBER,
                                          Pn_Codigo_Concepto_Dest         IN NUMBER,
                                          Pn_Cuen_Numero_Cuenta_Dest      IN NUMBER,
                                          Pv_Identificacion_Origen        IN VARCHAR2,
                                          Pv_Identificacion_dest          IN VARCHAR2,
                                          Pv_Numero_Comprobante           IN VARCHAR2,
                                          Pn_Valor_Transferido            IN NUMBER,
                                          Pv_Observaciones                IN VARCHAR2,
                                          Pv_Host                         IN VARCHAR2,
                                          Pn_Codigo_Usuario               IN NUMBER,
                                          Pn_NumeroTrx_Origen             OUT NUMBER,
                                          Pn_NumeroTrx_Destino            OUT NUMBER,
                                          Pv_Error                        OUT VARCHAR2);
                                          
                                          
  --REGISTOR DE BILLETES                                          
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_BILLETES_CAB (pv_accion                 in varchar2,
                                    pn_codigo_servicio        in number,
                                    pv_tipo_identificacion    in varchar2,
                                    pv_numero_identificacion  in varchar2,
                                    pv_nombre_cliente         in varchar2,
                                    pv_apellidos_cliente      in varchar2,
                                    pn_denominacion_50        in number,
                                    pn_denominacion_100       in number,
                                    pn_monto_total            in number,
                                    pv_observaciones          in varchar2,
                                    pn_codigo_empresa         in number,
                                    pn_codigo_sucursal        in number,--
                                    pn_codigo_agencia         in number,--
                                    pn_codigo_usuario         in number,
                                    pv_nombre_maquina         in varchar2,
                                    pn_secuencia              out number,                                       
                                    pv_error                  out varchar2);
                                    
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_BILLETES_DET (pn_secuencia              in number,     
                                    pn_codigo_desglose        in number,
                                    pv_numero_serie_billetes  in varchar2,
                                    pn_valor                  in number,
                                    pv_denominacion           in varchar2,                                       
                                    pv_error                  out varchar2);


   --===============================================================
   --===============================================================
   PROCEDURE P_TIPO_SERVICIO_REG_BILLETES (pn_codigo_tabla   in number,
                                           C_TIPO            OUT ref_cursor,
                                           pv_error          out varchar2);


   --===============================================================
   --===============================================================
   PROCEDURE P_BUSCA_REGISTRO_BILLETES (pv_tipo_busqueda    IN varchar2,
                                        pn_secuencia        IN NUMBER,
                                        pd_fecha_ini        in date,
                                        pd_fecha_fin        in date,
                                        pn_codigo_usuario   in number,
                                        pn_codigo_sucursal  in number,
                                        C_CABECERA          OUT ref_cursor,
                                        C_DETALLE           OUT ref_cursor,
                                        pv_error             out varchar2);
  --FIN REGISTOR DE BILLETES                                     

  --Guarda informacion de cuentas de socios del sindicato cuando realizan una transaccion
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_DATOS_SOCIO_SINDICATO (pn_codigo_movimiento     in number,     
                                             pv_identificacion        in varchar2,
                                             pv_nombres               in varchar2,
                                             pv_apellidos             in varchar2,
                                             pn_numero_cuenta         in number,
                                             pv_observaciones         in varchar2,
                                             pn_codigo_empresa        in number,
                                             pn_codigo_sucursal       in number,
                                             pn_codigo_agencia        in number,
                                             pn_codigo_usuario        in number,
                                             pv_nombre_maquina        in varchar2,
                                             pv_error                  out varchar2);    
                                             
  --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_ESPECIE_MONETARIA ( pv_accion                 in varchar2,
                                          pv_tipo                   in varchar2,
                                          pv_serie                  in varchar2,
                                          pn_denominacion           in number,
                                          pv_observaciones          in varchar2,
                                          pn_codigo_empresa         in number,
                                          pn_codigo_agencia         in number,
                                          pn_codigo_sucursal        in number,
                                          pn_codigo_usuario         in number,
                                          pv_codigo_cargo           in varchar2,
                                          pv_error                  out varchar2);
                                          
   --===============================================================
   --===============================================================
   PROCEDURE P_LISTA_ESPECIE_MONETARIA (pn_codigo_usuario         in number,
                                        pv_error                  out varchar2,
                                        C_DATOS                   OUT REF_CURSOR);
                                       
                                       
                                       
   --===============================================================
   --=======================================================================
  PROCEDURE P_GUARDA_CONTROL_BILLETES_AD(pv_accion                       in varchar2,
                                         pn_codigo_persona_tit           in number,
                                         pn_codigo_movimiento            in number,
                                         pv_origen_denominacion          in varchar2,
                                         pn_codigo_destino_fondos        in number,
                                         pv_destino_fondos_descripcion   in varchar2,
                                         pn_codigo_empresa               in number,
                                         pn_codigo_agencia               in number,
                                         pn_codigo_sucursal              in number,
                                         pn_codigo_usuario               in number,
                                         pv_nombre_maquina               in varchar2,
                                         pn_codigo_reg_bill_ad           in out number,
                                         pv_error                        OUT VARCHAR2);
                                        
   --=======================================================================
  PROCEDURE P_GUARDA_CONTROL_BILL_AD_APO(pn_codigo_reg_bill_ad       in varchar2,
                                         pn_codigo_persona_repres    in number,
                                         pn_num_registro             in number,
                                         pv_error                    OUT VARCHAR2);

   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_TRANSA_REVERSOS_BILLELECT (pn_codigo_movimiento   in number,
                                       pn_codigo_movi_rev     in number,
                                       pn_codigo_movi_rev_des in number,
                                       pn_codigo_empresa      in number,
                                       pn_codigo_agencia      in number,
                                       pn_codigo_sucursal     in number,
                                       pn_codigo_usuario      in number,
                                       pv_nombre_maquina      in varchar2,
                                       pv_observaciones       in varchar2,
                                       pv_error               out varchar2);                                       

   --===============================================================
   --===============================================================
   PROCEDURE P_LISTA_DESTINO_FONDOS(pn_codigo_tabla         in number,
                                    pv_error                  out varchar2,
                                    C_DATOS                   OUT REF_CURSOR);

   --===============================================================
   --===============================================================
   PROCEDURE P_DATOS_BILLETES_AD(pn_codigo_movimiento  in number,
                                 pn_codigo_persona     in number,
                                 pn_codigo_reg_bill_ad in number,
                                 pv_error              out varchar2,
                                 C_DATOS_TIT           OUT REF_CURSOR,
                                 C_DATOS_ADI           OUT REF_CURSOR,
                                 C_DATOS_REP           OUT REF_CURSOR,
                                 C_DATOS_SER           OUT REF_CURSOR);

   --===============================================================
   --===============================================================
   PROCEDURE P_BUSCA_REG_BILL_AD(pv_tipo_busqueda    in varchar2,
                                 pd_fecha_inicial    in date,
                                 pd_fecha_final      in date,
                                 pn_codigo_persona   in number,
                                 pv_error            out varchar2,
                                 C_DATOS             OUT REF_CURSOR);

   --===============================================================
   --===============================================================
   PROCEDURE P_VALIDA_TRANSA_DEPO_INICIAL(pn_codigo_producto         in number,
                                          pn_codigo_transa           in number,
                                          pn_codigo_concepto         in number,
                                          pn_cuen_numero_cuenta      in number,
                                          pv_error                  out varchar2);
                                         
   --===============================================================
   --===============================================================                                      
                                         
  PROCEDURE P_GUARDA_TRANSA_SPI_SPL    (PN_CODIGO_MOVIMIENTO                   in number,
                                        PN_TIPO_INSTITUCION_FINANCIERA         in number,
                                        PN_CODIGO_INSTITUCION_FINANCIERA       in number,
                                        PV_NOMBRE_BENEFICIARIO_ORDENANTE       in VARCHAR2,
                                        PV_CTA_BENEFICIARIO_ORDENANTE          in VARCHAR2,
                                        pv_error                               OUT VARCHAR2);
										
  --======================================================================================
  --======================================================================================
  PROCEDURE P_BUSCA_PERSONA_REALIZA_TRANSA(pn_codigo_socio                 in number,
                                           pn_codigo_producto              in number,
                                           pn_cuen_numero_cuenta           in number,
                                           pv_numero_identificacion        in varchar2,
                                           pv_tipo_persona                 out varchar2,
                                           C_DATOS                         out ref_cursor,
                                           pv_error                        OUT VARCHAR2);
                                                                                                                                                               
END PK_TRANSACCIONES;
/
create or replace package body PK_TRANSACCIONES
IS
   PROCEDURE P_MONEDA (Pn_Codigo_Empresa   IN     VARCHAR2,
                       C_MONEDA               OUT ref_cursor) 
   IS
   BEGIN
      OPEN C_MONEDA FOR
         SELECT descripcion_moneda, codigo_moneda
           FROM CONF_MONEDAS
          WHERE codigo_empresa = Pn_Codigo_Empresa
          OrDER BY codigo_moneda;
   END P_MONEDA;

   --===============================================================
   --===============================================================

   PROCEDURE P_PRODUCTOS (Pn_Codigo_Usuario   IN     NUMBER,
                          Pn_Codigo_moneda    IN     NUMBER,
                          Pn_Tipo_cliente     IN     NUMBER,
                          Pn_Codigo_Empresa   IN     NUMBER,
                          C_PRODUCTOS            OUT ref_cursor)
   IS
   BEGIN
      OPEN C_PRODUCTOS FOR
         SELECT descripcion, codigo_producto
           FROM CONF_PRODUCTOS
          WHERE     codigo_act_financiera = 1
                AND codigo_moneda = Pn_Codigo_moneda
                AND codigo_producto IN
                       (SELECT codigo_producto
                          FROM CONF_PRODUCTOS_TIPO_CLIENTE
                         WHERE     codigo_act_financiera = 1
                               AND codigo_tipo_cli = Pn_Tipo_cliente
                               AND codigo_moneda = Pn_Codigo_moneda
                               AND codigo_empresa = Pn_Codigo_Empresa)
                AND codigo_producto IN
                       (SELECT codigo_producto
                          FROM ca_usuarios_transa_conceptos
                         WHERE     codigo_usuario = Pn_Codigo_Usuario
                               AND codigo_act_financiera = 1
                               AND codigo_empresa = Pn_Codigo_Empresa)
                AND codigo_empresa = Pn_Codigo_Empresa
                order by codigo_producto;
   END P_PRODUCTOS;

   --===============================================================
   --===============================================================
   PROCEDURE P_PRODUCTOS_ESTCUE (Pn_Codigo_Usuario   IN     NUMBER,
                                 Pn_Codigo_moneda    IN     NUMBER,
                                 Pn_Tipo_cliente     IN     NUMBER,
                                 Pn_Codigo_Empresa   IN     NUMBER,
                                 C_PRODUCTOS            OUT ref_cursor)
   IS
      Ln_codigo_usuario   NUMBER;
      Ln_Tipo_cliente     NUMBER;
   BEGIN
      OPEN C_PRODUCTOS FOR
           SELECT descripcion, codigo_producto
             FROM CONF_PRODUCTOS a
            WHERE     codigo_act_financiera = 1
                  AND codigo_moneda = Pn_Codigo_moneda
                  AND codigo_empresa = Pn_Codigo_Empresa
         ORDER BY codigo_producto;

      Ln_codigo_usuario := Pn_Codigo_Usuario;
      Ln_Tipo_cliente := Pn_Tipo_cliente;
      DBMS_OUTPUT.put_line (Ln_codigo_usuario || Ln_Tipo_cliente);
   END P_PRODUCTOS_ESTCUE;

   --================================================================
   --===============================================================

   PROCEDURE P_TRANSACCIONES (Pn_Codigo_Usuario    IN     NUMBER,
                              Pn_Codigo_producto   IN     NUMBER,
                              Pn_Codigo_moneda     IN     NUMBER,
                              Pn_Tipo_cliente      IN     NUMBER,
                              Pn_Codigo_Empresa    IN     NUMBER,
                              C_TRANSACCIONES_TN      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_TRANSACCIONES_TN FOR
         SELECT descripcion, codigo_transaccion
           FROM CONF_TRANSACCIONES_TN
          WHERE     codigo_producto = Pn_Codigo_producto
                AND codigo_moneda = Pn_Codigo_moneda
                AND codigo_tipo_cli = Pn_Tipo_cliente
                AND codigo_act_financiera = 1
                AND codigo_transaccion IN
                       (SELECT codigo_transaccion
                          FROM ca_usuarios_transa_conceptos
                         WHERE     codigo_usuario = Pn_Codigo_Usuario
                               AND codigo_producto = Pn_Codigo_producto
                               AND codigo_act_financiera = 1
                               AND codigo_empresa = Pn_Codigo_Empresa)
          order by codigo_transaccion;
   END P_TRANSACCIONES;

   --===============================================================
   --===============================================================

   PROCEDURE P_CONCEPTOS_TRANSACCION (
      Pn_Codigo_Usuario       IN     NUMBER,
      Pn_Codigo_producto      IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_Tipo_cliente         IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      Pn_Codigo_Empresa       IN     NUMBER,
      c_conceptos             OUT ref_cursor)
   IS
   BEGIN
      OPEN c_conceptos FOR
      SELECT descripcion, codigo_concepto, id_transa
      FROM CONF_CODIGO_CONCEPTOS_TRAN_TN
      WHERE     codigo_producto = Pn_Codigo_producto
      AND codigo_moneda = Pn_Codigo_moneda
      AND codigo_tipo_cli = Pn_Tipo_cliente
      AND codigo_act_financiera = 1
      AND codigo_transaccion = Pn_Codigo_Transaccion
      AND codigo_empresa = Pn_Codigo_Empresa
      AND visualiza = 'S'
      AND codigo_concepto IN
      (SELECT codigo_concepto
      FROM ca_usuarios_transa_conceptos
      WHERE     codigo_usuario = Pn_Codigo_Usuario
      AND codigo_producto = Pn_Codigo_producto
      and codigo_transaccion=Pn_Codigo_Transaccion
      AND codigo_act_financiera = 1
      AND codigo_empresa = Pn_Codigo_Empresa)
      order by codigo_concepto ;
   END P_CONCEPTOS_TRANSACCION;

   --===============================================================
   --===============================================================

   PROCEDURE P_TIPO_PERSONA (Pn_Codigo_Empresa   IN     VARCHAR2,
                             C_TIPO_PERSONA         OUT ref_cursor)
   IS
   BEGIN
      OPEN C_TIPO_PERSONA FOR
         SELECT codigo_tipo_cli, descripcion
           FROM SOCIOS_TIPOS_SOCIOS
          WHERE codigo_empresa = Pn_Codigo_Empresa;
   END P_TIPO_PERSONA;

   PROCEDURE P_CUENTAS_SOCIOS (Pn_Codigo_producto          IN     NUMBER,
                               Pn_Codigo_moneda            IN     NUMBER,
                               Pn_Tipo_cliente             IN     NUMBER,
                               Pn_Codigo_Empresa           IN     NUMBER,
                               Pv_Filtro                   IN     VARCHAR2,
                               Pv_Filtro_Cedula            IN     VARCHAR2,
                               C_SOCIOS_CLIENTES_CUENTAS      OUT ref_cursor)
   IS
   BEGIN
     if Pv_Filtro is not null then
         OPEN C_SOCIOS_CLIENTES_CUENTAS FOR
           /*SELECT CUEN_NUMERO_CUENTA, NOMBRES, CODIGO_SOCIO
             FROM SOCIOS_CLIENTES_CUENTAS
            WHERE codigo_producto = Pn_Codigo_producto
                  and codigo_moneda = Pn_Codigo_moneda
                  and codigo_empresa = Pn_Codigo_Empresa
                  and codigo_act_financiera = 1
                  and codigo_estado = 1
                  and codigo_tipo_cliente = Pn_Tipo_cliente
                  and UPPER (nombres)like upper(('%'||replace(trim(Pv_Filtro), ' ', '%')||'%'));*/
            SELECT  ct.cuen_numero_cuenta, 
                    case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                    else pnn.razon_social end  as nombres,
                     ct.codigo_socio
            FROM  capta_cuentas_socios ct
                  inner join VIMACOOP.pers_personas p on p.codigo_persona = ct.codigo_socio
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona  
            WHERE ct.codigo_producto = Pn_Codigo_producto
            AND   ct.codigo_moneda   = Pn_Codigo_moneda
            AND   ct.codigo_empresa  = Pn_Codigo_Empresa
            AND   ct.codigo_act_financiera = 1
            AND   ct.codigo_estado         = 1
            AND UPPER (pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres)like upper(('%'||replace(trim(Pv_Filtro), ' ', '%')||'%'));
        end if;

     if Pv_Filtro_Cedula is not null then
        OPEN C_SOCIOS_CLIENTES_CUENTAS FOR
           /*SELECT CUEN_NUMERO_CUENTA, NOMBRES, CODIGO_SOCIO
             FROM SOCIOS_CLIENTES_CUENTAS
            WHERE trim(mcli_numero_id) LIKE (Pv_Filtro_Cedula || '%')
                  AND codigo_act_financiera = 1
                  and codigo_estado = 1
                  AND codigo_tipo_cliente = Pn_Tipo_cliente
                  AND codigo_producto = Pn_Codigo_producto
                  AND codigo_moneda = Pn_Codigo_moneda
                  AND codigo_empresa = Pn_Codigo_Empresa;*/
            SELECT  ct.cuen_numero_cuenta, 
                    case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                    else pnn.razon_social end  as nombres,
                     ct.codigo_socio
            FROM  capta_cuentas_socios ct
                  inner join VIMACOOP.pers_personas p on p.codigo_persona = ct.codigo_socio
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona  
            WHERE ct.codigo_producto = Pn_Codigo_producto
            AND   ct.codigo_moneda   = Pn_Codigo_moneda
            AND   ct.codigo_empresa  = Pn_Codigo_Empresa
            AND   ct.codigo_act_financiera = 1
            AND   ct.codigo_estado         = 1
            AND   trim(p.numero_identificacion) LIKE (Pv_Filtro_Cedula || '%');
     end if;                
   END P_CUENTAS_SOCIOS;

   
   --===============================================================
   --===============================================================

   PROCEDURE P_OBTIENE_CUENTA (Pn_NumeroCuenta      IN     NUMBER,
                               Pn_Codigo_producto   IN     NUMBER,
                               Pn_Codigo_moneda     IN     NUMBER,
                               Pn_Tipo_cliente      IN     NUMBER,
                               Pn_Codigo_Empresa    IN     NUMBER,
                               C_CUENTAS            OUT ref_cursor,
                               C_FIRMANTES          OUT ref_cursor,
                               Pv_Mensajeria        OUT VARCHAR2,
                               Pv_Error             out varchar2)
   IS
   Ln_Codigo_Socio             NUMBER:=0;
   LN_HABILITADO               NUMBER:=0;
   lv_Mensajeria               varchar2(2000):=NULL;   
   lv_Mensajeria1               varchar2(2000):=NULL;   
   LV_ERROR                    VARCHAR2(250):=NULL; 
   LV_ESTADO_CUENTA            VARCHAR2(20):=NULL;
   Ln_Codigo_Estado            number:=0;
   lv_continua                 varchar2(1):=null;
   BEGIN
   
      OPEN C_CUENTAS FOR
         /*SELECT A.*,
                MCLI_NUMERO_ID,
                CASE
                   WHEN SING_TIPOPERSONA = 1
                   THEN
                         B.MCLI_NOMBRES
                      || ' '
                      || B.MCLI_APELLIDO_PAT
                      || ' '
                      || B.MCLI_APELLIDO_MAT
                   ELSE
                      B.MCLI_RAZON_SOCIAL
                END
                   NOMBRES_SOCIO,
                (SELECT TIPO_FIRM_DESCRIPCION
                   FROM CRED_TIPOS_FIRMANTES
                  WHERE TIPO_FIRM_CODIGO = A.TIPO_FIRM_CODIGO)
                   TIPO_FIRMANTE,
                   (select firma from SOCIOS_CONSULTA_REG_CIVIL
                    where numero_cedula=b.mcli_numero_id
                    and fecha_consulta=(select max(fecha_consulta) 
                    from socios_consulta_reg_civil where numero_cedula=b.mcli_numero_id)
                    and rownum = 1) foto_firma,
                    
                    (select fotografia from SOCIOS_CONSULTA_REG_CIVIL
                    where numero_cedula=b.mcli_numero_id
                    and fecha_consulta=(select max(fecha_consulta) 
                    from socios_consulta_reg_civil where numero_cedula=b.mcli_numero_id)
                    and rownum = 1) foto_socio,
                    
                    (SELECT SING_NOMBRES_REPRESENTANTE 
                    FROM SOCIOS_SOLISOC_PERS_NATURAL
                    WHERE CODIGO_SOCIO=B.CODIGO_SOCIO) NOMBRES_REPRESENTANTE, 

                    (SELECT SING_APELLIDO_PATERNO_REPRES ||' ' || 
                            SING_APELLIDO_MATERNO_REPRES
                    FROM SOCIOS_SOLISOC_PERS_NATURAL
                    WHERE CODIGO_SOCIO=B.CODIGO_SOCIO) APELLIDOS_REPRESENTANTE,
                    b.tiene_vulnerabilidad,
                    case when a.codigo_producto=2 then 
                        case when b.tiene_vulnerabilidad='S' or NVL(a.observaciones,'.') LIKE 'RECAUDA%' --13/01/2021 para las aperturas de cuentas de app
                        then 2 else 0 end 
                    else
                      0
                    end valor_transa,
                    a.canal, decode(a.canal,'T','TRADICIONAL', 'E', 'ELECTRONICA') descripcion_canal,
                    b.email,
                    (select trim(numero) from socios_numeros_cel where codigo_socio = b.codigo_socio and num_reg = 1) numero_celular,

                    (select fotografia from socios_consulta_reg_civil
                     where numero_cedula in (select pn.sing_cedula_representante 
                                             from socios_solisoc_pers_natural pn 
                                             where codigo_socio = b.codigo_socio )
                     and fecha_consulta = (select max(fecha_consulta) 
                                           from socios_consulta_reg_civil 
                                           where numero_cedula in (select pn.sing_cedula_representante 
                                                                   from socios_solisoc_pers_natural pn 
                                                                   where codigo_socio = b.codigo_socio ))
                     and rownum = 1) as foto_socio_rep,
                     
                    (select firma from socios_consulta_reg_civil
                     where numero_cedula in (select pn.sing_cedula_representante 
                                             from socios_solisoc_pers_natural pn 
                                             where codigo_socio = b.codigo_socio )
                     and fecha_consulta = (select max(fecha_consulta) 
                                           from socios_consulta_reg_civil 
                                           where numero_cedula in (select pn.sing_cedula_representante 
                                                                   from socios_solisoc_pers_natural pn 
                                                                   where codigo_socio = b.codigo_socio ))
                     and rownum = 1) as firma_socio_rep

  
           FROM CAPTA_CUENTAS_SOCIOS A, SOCIOS B
          WHERE     A.CODIGO_SOCIO = B.CODIGO_SOCIO
                AND A.CODIGO_EMPRESA = B.CODIGO_EMPRESA
                AND cuen_numero_cuenta = Pn_NumeroCuenta
                AND codigo_producto = Pn_Codigo_producto
                AND codigo_moneda = Pn_Codigo_moneda
                AND codigo_act_financiera = 1
                AND codigo_estado        IN ( 1,3) --Lili modificado 14-02-2020 
                AND A.codigo_empresa = Pn_Codigo_Empresa;*/
      SELECT   
               tab.*,
               mcli_numero_id, 
               nombres_socio,
             
             ( select tipo_firm_descripcion from cred_tipos_firmantes
               where tipo_firm_codigo = tab.tipo_firm_codigo 
             ) as tipo_firmante,

             /*( select firma from socios_consulta_reg_civil
               where numero_cedula = tab.mcli_numero_id
               and fecha_consulta  = ( select max(fecha_consulta) 
                                       from socios_consulta_reg_civil 
                                       where numero_cedula=tab.mcli_numero_id )
               and rownum          = 1
             )*/vimacoop.F_NOMBRE_ARCHIVOS_DOCU(codigo_persona,'B11_F_PAR11_CLI',3,174) as foto_firma,
                    
             /*( select fotografia from socios_consulta_reg_civil
               where numero_cedula = tab.mcli_numero_id
               and fecha_consulta  = ( select max(fecha_consulta) 
                                       from socios_consulta_reg_civil 
                                       where numero_cedula = tab.mcli_numero_id )
               and rownum          = 1
             ) */vimacoop.F_NOMBRE_ARCHIVOS_DOCU(codigo_persona,'B11_F_PAR11_CLI',3,3) as foto_socio,

               nombres_representante,  
               apellidos_representante, 
               tiene_vulnerabilidad,
               valor_transa,
               canal,
               descripcion_canal, 
               email, 
               numero_celular,

               codigo_persona as codigo_socio,
             /*( select fotografia  
               from socios_consulta_reg_civil
               where numero_cedula in ( select vs.rep1ced from v_datos_socios vs
                                        where vs.codigo_socio = tab.codigo_socio )     
               and fecha_consulta   = ( select max(fecha_consulta) 
                                        from socios_consulta_reg_civil 
                                        where numero_cedula in ( select vs.rep1ced from v_datos_socios vs
                                                                 where vs.codigo_socio = tab.codigo_socio))
               and rownum           = 1 
             )*/ vimacoop.F_NOMBRE_ARCHIVOS_DOCU((select codigo_persona 
                                  from vimacoop.pers_personas pp
                                  where pp.numero_identificacion = (select vs.rep1ced 
                                                                    from v_datos_socios vs 
                                                                    where codigo_socio = tab.codigo_socio)),'B11_F_PAR11_CLI',3,3) as foto_socio_rep,
                     
             /*( select firma 
               from socios_consulta_reg_civil
               where numero_cedula in ( select vs.rep1ced from v_datos_socios vs
                                        where vs.codigo_socio = tab.codigo_socio )
               and fecha_consulta   = ( select max(fecha_consulta) 
                                        from socios_consulta_reg_civil 
                                        where numero_cedula in ( select vs.rep1ced from v_datos_socios vs
                                                                 where vs.codigo_socio = tab.codigo_socio))
               and rownum           = 1
             )*/ vimacoop.F_NOMBRE_ARCHIVOS_DOCU((select codigo_persona 
                                  from vimacoop.pers_personas pp
                                  where pp.numero_identificacion = (select vs.rep1ced 
                                                                    from v_datos_socios vs 
                                                                    where codigo_socio = tab.codigo_socio)),'B11_F_PAR11_CLI',3,174) as firma_socio_rep                                                                
             
      FROM (
             select  a.*, 
                     p.numero_identificacion as mcli_numero_id, 
                     case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                     else op.razon_social end nombres_socio,
                     
                   ( select vs.mcli_nombre_repres1  from v_datos_socios vs
                     where vs.codigo_socio=p.codigo_persona ) nombres_representante,                 

                   ( select vs.mcli_apellido_repres1  from v_datos_socios vs
                     where vs.codigo_socio=p.codigo_persona ) apellidos_representante,

                     case when pn.vulnerable = '0' then 'S' else 'N' end tiene_vulnerabilidad,
                     case when a.codigo_producto = 2 then 
                          case when pn.vulnerable = '1' or NVL(a.observaciones,'.') LIKE 'RECAUDA%' --13/01/2021 para las aperturas de cuentas de app
                          then 2 else 0 end 
                     else 0 end valor_transa,

                     decode(a.canal,'T','TRADICIONAL', 'E', 'ELECTRONICA') as descripcion_canal,
                     
                   ( select correo_electronico from VIMACOOP.Pers_Correos_Electronicos
                     where codigo_persona = pn.codigo_persona
                     and   principal      = 1
                     and   estado         = 1
                                             ) email, 
                   /*( select nvl(numero,null) from  VIMACOOP.Pers_Telefonos_Movil cel 
                     where codigo_persona = pn.codigo_persona
                     and cel.numero_registro = (select max(numero_registro) 
                                                from VIMACOOP.Pers_Telefonos_Movil where codigo_persona = pn.codigo_persona)
                     and rownum = 1) numero_celular,*/
                     
                     (select nvl(numero,null) 
                     from  VIMACOOP.Pers_Telefonos_Movil cel 
                     where codigo_persona = pn.codigo_persona
                     and cel.principal = 1
                     and cel.estado = 1
                     and rownum = 1) numero_celular, 
                     
                     p.codigo_persona
                     
             from capta_cuentas_socios a 
                 inner join VIMACOOP.Pers_Personas p on p.codigo_persona =  a.codigo_socio
                 left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                 left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona 
           ) tab 
      WHERE tab.cuen_numero_cuenta  = Pn_NumeroCuenta
      AND tab.codigo_producto       = Pn_Codigo_producto
      AND tab.codigo_moneda         = Pn_Codigo_moneda
      AND tab.codigo_act_financiera = 1
      AND tab.codigo_estado in (1,3);


      OPEN C_FIRMANTES FOR
           SELECT FIRM_NUMERO_ID Num_Id,
                     FIRM_APELLIDO_PAT
                  || ' '
                  || FIRM_APELLIDO_MAT
                  || ' '
                  || FIRM_NOMBRES
                     Nombres_Firmante
             FROM CAPTA_FIRMANTES
            WHERE     CUEN_NUMERO_CUENTA = Pn_NumeroCuenta
                  AND CODIGO_PRODUCTO = Pn_Codigo_producto
                  AND CODIGO_TIPO_CLI = Pn_Tipo_cliente
                  AND CODIGO_MONEDA = Pn_Codigo_moneda
                  AND CODIGO_ACT_FINANCIERA = 1
                  AND CODIGO_EMPRESA = Pn_Codigo_Empresa
         ORDER BY FIRM_PRINCIPAL DESC;

      begin
          SELECT CODIGO_SOCIO INTO Ln_Codigo_Socio FROM CAPTA_CUENTAS_SOCIOS 
          WHERE CUEN_NUMERO_CUENTA=Pn_NumeroCuenta
          AND CODIGO_PRODUCTO=Pn_Codigo_producto
          AND codigo_moneda = Pn_Codigo_moneda;
       exception when no_data_found then
          Ln_Codigo_Socio:=0;
       end;
      
      


 /*     
      -- VALIDA EL ESTADO DE LA CUENTA (ACTIVA, INACTIVA)
      SELECT F_GET_CUENTA_ACTIVA(Pn_NumeroCuenta,Pn_Codigo_producto,SYSDATE) 
      INTO LV_ESTADO_CUENTA
      FROM DUAL;
      if LV_ESTADO_CUENTA='INACTIVA' THEN
         Pv_Mensajeria:='LA CUENTA SE ENCUENTRA EN ESTADO INACTIVA..';
      else
         Pv_Mensajeria:=null;
      END IF;
*/
      --nuevo el 14/09/2016
 
     if Ln_Codigo_Estado=3 then
         pv_error:='La Cuenta se encuentra en estado INACTIVA no se puede realizar transacciones..';
         return;
      end if;

      if Ln_Codigo_Estado=2 then
         pv_error:='La Cuenta se encuentra CERRADA no se puede realizar transacciones..';
         return;
      end if;
      --fin 14/09/2016
      
      --Muestra mensajes 22/12/2016 mv.
      P_MUESTRA_MENSAJES(Pn_Codigo_Empresa,ln_codigo_socio,Pv_Mensajeria, Pv_Mensajeria ,lv_continua, lv_error);
      if lv_continua='N' then 
         pv_error:=Pv_Mensajeria || '<br> No se puede continuar con la Transaccion....';
         return;
      end if;
      --
    

                        
   END P_OBTIENE_CUENTA;

   --===============================================================
   --===============================================================

   PROCEDURE P_DESGLOSE_EFECTIVO (Pn_Codigo_Empresa     IN     NUMBER,
                                  Pn_Codigo_moneda      IN     NUMBER,
                                  C_DESGLOSE_EFECTIVO      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_DESGLOSE_EFECTIVO FOR
           SELECT CODIGO_DESGLOSE, DENOMINACION, VALOR
             FROM CONF_TIPOS_MONEDAS
            WHERE     CODIGO_MONEDA = Pn_Codigo_moneda
                  AND CODIGO_EMPRESA = Pn_Codigo_Empresa
         ORDER BY ORDEN;
   END P_DESGLOSE_EFECTIVO;

   --===============================================================
   --===============================================================

   PROCEDURE P_VALIDA_APERTURA_CAJA (Pn_Codigo_Empresa       IN     NUMBER,
                                     Pn_Codigo_Sucursal      IN     NUMBER,
                                     Pn_Codigo_Agencia       IN     NUMBER,
                                     Pn_Codigo_moneda        IN     NUMBER,
                                     Pn_Tipo_cliente         IN     NUMBER,
                                     Pn_Codigo_Producto      IN     NUMBER,
                                     Pn_Codigo_Transaccion   IN     NUMBER,
                                     Pn_Codigo_Concepto      IN     NUMBER,
                                     Pn_Codigo_Usuario       IN     NUMBER,
                                     Pv_Error                   OUT VARCHAR2)
   IS
      Lv_Estado                VARCHAR2 (1);
      Lv_Transac_Afecta_caja   VARCHAR2 (2) := NULL;
      Ln_Cantidad              NUMBER := 0;
   BEGIN
      BEGIN
         SELECT AFECTA_CAJA
           INTO Lv_Transac_Afecta_caja
           FROM CONF_CODIGO_CONCEPTOS_TRAN_TN
          WHERE     CODIGO_EMPRESA = Pn_Codigo_Empresa
                AND CODIGO_MONEDA = Pn_Codigo_moneda
                AND CODIGO_PRODUCTO = Pn_Codigo_Producto
                AND CODIGO_ACT_FINANCIERA = 1
                AND CODIGO_TIPO_CLI = Pn_Tipo_cliente
                AND CODIGO_TRANSACCION = Pn_Codigo_Transaccion
                AND CODIGO_CONCEPTO = Pn_Codigo_Concepto;
      EXCEPTION
         WHEN NO_DATA_FOUND
         THEN
            Pv_Error := ('No existe el Concepto ...');
            RETURN;
      END;

      IF Lv_Transac_Afecta_caja = 'S'
      THEN --sirve para identificar si es una transaccion q afecta caja valida la apertura
         BEGIN
            SELECT estado
              INTO Lv_Estado
              FROM CAJA_APERTURA_CAJA
             WHERE     codigo_usuario = Pn_Codigo_Usuario
                   AND fecha = TRUNC (SYSDATE)
                   AND codigo_moneda = Pn_Codigo_moneda
                   AND codigo_empresa = Pn_Codigo_Empresa
                   AND codigo_sucursal = Pn_codigo_sucursal
                   AND codigo_agencia = Pn_codigo_agencia
                   AND estado = 'A';
         EXCEPTION
            WHEN NO_DATA_FOUND
            THEN
               Pv_Error := 'Atencion. Caja no aperturada ...';
               RETURN;
         END;
      END IF;

      SELECT NVL (COUNT (*), 0)
        INTO Ln_Cantidad
        FROM ca_usuarios_transa_conceptos
       WHERE     codigo_usuario = Pn_Codigo_Usuario
             AND codigo_act_financiera = 1                      -- Captaciones
             AND codigo_empresa = Pn_Codigo_Empresa;

      IF Ln_Cantidad = 0
      THEN
         Pv_Error :=
            'Atencion. Usuario no tiene permisos para esta opcion ...';
         RETURN;
      END IF;

      Pv_Error := NULL;
   END P_VALIDA_APERTURA_CAJA;

   --===============================================================
   --===============================================================

   PROCEDURE P_CONFIGURA_TRANSACCION (
      Pn_Codigo_Empresa         IN     NUMBER,
      Pn_Codigo_moneda          IN     NUMBER,
      Pn_Tipo_cliente           IN     NUMBER,
      Pn_Codigo_Producto        IN     NUMBER,
      Pn_Codigo_Transaccion     IN     NUMBER,
      Pn_Codigo_Concepto        IN     NUMBER,
      C_CONFIGURA_TRANSACCION      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_CONFIGURA_TRANSACCION FOR
         SELECT CODIGO_CAMPO,
                NOMBRE_CAMPO,
                DESGLOCE DESGLOSE,
                ID_TRANSA, VALOR_TRANSA
           FROM CONF_CAMPOS_PANTALLA_TN A, CONF_CODIGO_CONCEPTOS_TRAN_TN B
          WHERE     A.CODIGO_EMPRESA = B.CODIGO_EMPRESA
                AND A.CODIGO_MONEDA = B.CODIGO_MONEDA
                AND A.CODIGO_ACT_FINANCIERA = B.CODIGO_ACT_FINANCIERA
                AND A.CODIGO_TIPO_CLI = B.CODIGO_TIPO_CLI
                AND A.CODIGO_PRODUCTO = B.CODIGO_PRODUCTO
                AND A.CODIGO_TRANSACCION = B.CODIGO_TRANSACCION
                AND A.CODIGO_CONCEPTO = B.CODIGO_CONCEPTO
                AND A.CODIGO_CONCEPTO = Pn_Codigo_Concepto
                AND A.CODIGO_TRANSACCION = Pn_Codigo_Transaccion
                AND A.CODIGO_PRODUCTO = Pn_Codigo_Producto
                AND A.CODIGO_ACT_FINANCIERA = 1
                AND A.CODIGO_TIPO_CLI = Pn_Tipo_cliente
                AND A.CODIGO_MONEDA = Pn_Codigo_moneda
                AND A.CODIGO_EMPRESA = Pn_Codigo_Empresa;
   END P_CONFIGURA_TRANSACCION;

   --===============================================================
   --===============================================================

   PROCEDURE P_COMPLETA_DESGLOSE_EFECTIVO (
      Pn_Codigo_Empresa       IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_codigo_Desglose      IN     NUMBER,
      Pn_Cantidad             IN     NUMBER,
      Pn_Tipo_cliente         IN     NUMBER,
      Pn_Codigo_Producto      IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      Pn_Codigo_Concepto      IN     NUMBER,
      Pn_NumeroTrx            IN     NUMBER,
      Pv_Error                   OUT VARCHAR2)
   IS
   BEGIN
      Pv_Error := NULL;

      BEGIN
         INSERT INTO CAPTA_TRANSA_DESGLOSE_EFEC_TN
              VALUES (Pn_Codigo_moneda,
                      Pn_codigo_Desglose,
                      NVL (Pn_Cantidad, 0),
                      Pn_Codigo_Producto,
                      Pn_Codigo_Empresa,
                      1,                                --actividad_financiera
                      Pn_Tipo_cliente,
                      Pn_Codigo_Transaccion,
                      Pn_Codigo_Concepto,
                      Pn_NumeroTrx);
      EXCEPTION
         WHEN OTHERS
         THEN
            Pv_Error :=
               'Error al insertar el desglose de Efectivo.. ' || (SQLERRM);
      END;
   END P_COMPLETA_DESGLOSE_EFECTIVO;

   --===============================================================
   --===============================================================

   PROCEDURE P_COMPLETA_DESGLOSE_CHEQUES (
      Pn_Codigo_Empresa         IN     NUMBER,
      Pn_Codigo_moneda          IN     NUMBER,
      Pn_codigo_sucursal        IN     NUMBER,
      Pn_codigo_Agencia         IN     NUMBER,
      Pn_Codigo_Producto        IN     NUMBER,
      Pn_Codigo_Transaccion     IN     NUMBER,
      Pn_Codigo_Concepto        IN     NUMBER,
      Pn_Codigo_Banco           IN     NUMBER,
      Pn_Codigo_Efectiviza      IN     NUMBER,
      Pv_Numero_Cheque          IN     VARCHAR2,
      Pv_Numero_Cuenta_Cheque   IN     VARCHAR2,
      Pn_ValorCheque            IN     NUMBER,
      Pn_NumeroTrx              IN     NUMBER,
      Pv_Error                     OUT VARCHAR2)
   IS
      ln_numero_cheques   NUMBER := 0;
      Ln_MaxCheque        NUMBER := 0;
   BEGIN
      Pv_Error := NULL;

      SELECT COUNT (numero_cuenta)
        INTO ln_numero_cheques
        FROM CAPTA_TRANSA_DESGLOSE_CH_TN
       WHERE     tipo_tran = 'T'
             AND codigo_banco = Pn_Codigo_Banco
             AND numero_cuenta = Pv_Numero_Cuenta_Cheque
             AND numero_cheque = Pv_Numero_Cheque;

      IF NVL (ln_numero_cheques, 0) = 0
      THEN
         -- Saca el el numero que corresponde de secuencia de cheques.
         BEGIN
            SELECT s_cheques.NEXTVAL INTO Ln_MaxCheque FROM sys.DUAL;
         EXCEPTION
            WHEN OTHERS
            THEN
               Pv_Error := 'Error en la secuencia de Cheques.. ' || (SQLERRM);
         END;

         BEGIN
            INSERT INTO CAPTA_TRANSA_DESGLOSE_CH_TN
                 VALUES (Pn_Codigo_moneda,
                         Pn_NumeroTrx,
                         Pn_Codigo_Banco,
                         Pv_Numero_Cuenta_Cheque,
                         Pv_Numero_Cheque,
                         Pn_ValorCheque,
                         'P',
                         Pn_Codigo_Efectiviza,
                         Pn_Codigo_Empresa,
                         Pn_codigo_sucursal,
                         Pn_codigo_Agencia,
                         1,                            --actividad_financiera,
                         Pn_Codigo_Producto,
                         'T',
                         'N',
                         'N',
                         NULL,
                         NULL,
                         Ln_MaxCheque,
                         Pn_Codigo_Transaccion,
                         Pn_Codigo_Concepto);
         EXCEPTION
            WHEN OTHERS
            THEN
               Pv_Error :=
                     'Error al insertar en el desglose de Cheques.. '
                  || (SQLERRM);
         END;
      ELSE                                             -- numero de cheques >0
         Pv_Error :=
            (   'Ya existe el cheque grabado.. Cta. #: '
             || Pv_Numero_Cuenta_Cheque
             || ' Cheque #: '
             || Pv_Numero_Cheque);
      END IF;                                         -- numero de cheques > 0
   END P_COMPLETA_DESGLOSE_CHEQUES;

   --===============================================================
   --===============================================================

   PROCEDURE P_SELECCION_CHEQUES (Pn_Codigo_Empresa   IN     NUMBER,
                                  C_PER_EFEC             OUT ref_cursor,
                                  C_BANCOS               OUT ref_cursor)
   IS
   BEGIN
      OPEN C_PER_EFEC FOR
           SELECT pech_codigo,
                  pech_descripcion || ' - ' || pech_dias || ' Dias' descripcion
             FROM CAPTA_DIAS_EFECTIVIZA_CHEQUES
         ORDER BY pech_codigo;

      OPEN C_BANCOS FOR
           SELECT nombre, codigo_banco
             FROM ca_bancos
            WHERE codigo_empresa = Pn_Codigo_Empresa
         ORDER BY CODIGO_BANCO;
   END P_SELECCION_CHEQUES;

   --===============================================================
   --===============================================================

   PROCEDURE P_CUENTAS_BANCOS (Pn_Codigo_Empresa   IN     NUMBER,
                               C_CUENTAS_BANCOS       OUT ref_cursor)
   IS
   BEGIN
      OPEN C_CUENTAS_BANCOS FOR
        SELECT ban_codigo,CUE_CODIGO || ' - ' || CUE_DESCRIPCION DESCRIPCION,CUE_CODIGO,CUE_NUMERO 
        FROM CON_PLAN 
        WHERE CODIGO_SUCURSAL=0 
        and per_codigo=TO_CHAR(SYSDATE,'YYYY')
        AND CUE_CODIGO LIKE (SELECT PAR_TEXTO||'%' FROM CON_PARAMETROS WHERE PAR_MODULO ='PGE' 
                            AND PAR_CODIGO='MBAN' 
                            AND PER_CODIGO=TO_CHAR(SYSDATE,'YYYY') AND CODIGO_SUCURSAL=0
                            AND CODIGO_EMPRESA=Pn_Codigo_Empresa)
        AND LENGTH(TRIM(CUE_CODIGO)) > (SELECT LENGTH(TRIM(PAR_TEXTO)) FROM CON_PARAMETROS WHERE PAR_MODULO ='PGE' 
                            AND PAR_CODIGO='MBAN' 
                            AND PER_CODIGO=TO_CHAR(SYSDATE,'YYYY') AND CODIGO_SUCURSAL=0
                            AND CODIGO_EMPRESA=Pn_Codigo_Empresa)
                            AND CUE_GRUP_MOV=1
        ORDER BY CUE_CODIGO;
   END P_CUENTAS_BANCOS;

   --===============================================================
   --===============================================================

   PROCEDURE P_GRABA_TRANSACCION_TN (Pn_Codigo_Empresa       IN     NUMBER,
                                     Pn_Codigo_moneda        IN     NUMBER,
                                     Pn_Tipo_cliente         IN     NUMBER,
                                     Pn_codigo_sucursal      IN     NUMBER,
                                     Pn_codigo_Agencia       IN     NUMBER,
                                     Pn_Codigo_Producto      IN     NUMBER,
                                     Pn_Codigo_Transaccion   IN     NUMBER,
                                     Pn_Codigo_Concepto      IN     NUMBER,
                                     Pv_Cuenta_Bancos        IN     VARCHAR2,
                                     Pn_Cuen_Numero_Cuenta   IN     NUMBER,
                                     Pv_Identificacion       IN     VARCHAR2,
                                     Pv_Numero_Comprobante   IN     VARCHAR2,
                                     Pn_ValorEfectivo        IN     NUMBER,
                                     Pn_ValorCheque          IN     NUMBER,
                                     Pv_Observaciones        IN     VARCHAR2,
                                     Pv_Maquina              IN     VARCHAR2,
                                     Pn_Codigo_Usuario       IN     NUMBER,
                                     Pv_ced_realiza_transa   IN     VARCHAR2,
                                     Pv_nomb_realiza_transa  IN     VARCHAR2, 
                                     Pv_cuenta_contable      IN     VARCHAR2,
                                     Pv_fecha_transaccion    OUT    varchar2,
                                     Pv_Consep               OUT    varchar2,
                                     Pn_NumeroTrx            OUT    NUMBER,
                                     Pv_Error                OUT    VARCHAR2,
                                     pv_id_pers_realiza_transa  in varchar2 default 'C')
   IS
      Lv_CodigoError             VARCHAR2 (3000) := NULL;
      Ln_NumeroTrx               NUMBER;
      Pn_codigo_sucursal_socio   NUMBER := 0;
      Ln_codigo_socio            NUMBER := 0;  
      lv_cedula_usuario          varchar2(13)  :=null;
      Ln_estado_cuenta           NUMBER := 0;
      Ln_act_financiera          NUMBER := 0;
      Lv_IS_EE_MOV               VARCHAR2(1);
      lv_socio_destino           number:=0;
      
      --==#region LICITUD DE FONDOS MODIFICADOS
      lv_realiza_licitud     varchar2(20):=null;
      --==#endregion LICITUD DE FONDOS MODIFICADOS
   BEGIN
	   
    
        SELECT F_VALIDA_IS_EE(Pn_Codigo_Producto,Pn_Codigo_Transaccion,Pn_Codigo_Concepto,Pv_Cuenta_Bancos,Pn_Cuen_Numero_Cuenta,Pv_Identificacion,Pv_Observaciones,Pv_Maquina,Pn_Codigo_Usuario) INTO Lv_IS_EE_MOV FROM DUAL; 
        /**/
        IF Lv_IS_EE_MOV = '1' THEN
            INSERT INTO DI_MOVI_EE_BITACORA VALUES(Pn_Codigo_Producto,Pn_Codigo_Transaccion,Pn_Codigo_Concepto,Pv_Cuenta_Bancos,Pn_Cuen_Numero_Cuenta, Pv_Identificacion ,Pv_Observaciones, Pv_Maquina, Pn_Codigo_Usuario,SYSDATE);
        ELSE
            INSERT INTO DI_MOVI_EE_BITACORA VALUES(Pn_Codigo_Producto,Pn_Codigo_Transaccion,Pn_Codigo_Concepto,Pv_Cuenta_Bancos,Pn_Cuen_Numero_Cuenta, Pv_Identificacion ,'NO ES EE', Pv_Maquina, Pn_Codigo_Usuario,SYSDATE);
        END IF;
        /**/
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'C2_F_CAJ02_TN', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
      
    ---verifica el estado de la cuenta Lili 14-02-2020
      
      select cp.codigo_estado,codigo_act_financiera,codigo_socio  
            into Ln_estado_cuenta,Ln_act_financiera,Ln_codigo_socio
      from capta_cuentas_socios cp
      where cp.cuen_numero_cuenta=Pn_Cuen_Numero_Cuenta
      and cp.codigo_producto=Pn_Codigo_Producto;
      /*
      if Ln_estado_cuenta=3 then 
        P_CAMBIA_ESTADO_CTA (Pn_Codigo_Usuario  ,
                             Ln_act_financiera,
                             Pn_Codigo_Empresa,
                             Pn_Tipo_cliente       ,
                             Pn_Codigo_Producto       ,
                             Pn_Codigo_Moneda        ,
                             Ln_codigo_socio         ,
                             Pn_cuen_numero_cuenta    ,
                             3            ,
                             1         ,
                             Pv_Maquina        ,
                             Pv_Error );
           commit;
       end if;
       */
       --fin de cambios Lili 14-02-2020
      IF Pn_Cuen_Numero_Cuenta IS NULL
      THEN
         Pv_Error := 'Por favor ingrese la cuenta del socio...';
         RETURN;
      END IF;

      IF Pv_Numero_Comprobante IS NULL
      THEN
         Pv_Error := 'Por favor ingrese el numero de papeleta...';
         RETURN;
      END IF;

      IF NVL (Pn_ValorEfectivo, 0) + NVL (Pn_ValorCheque, 0) <= 0
      THEN
         Pv_Error :=
            'Por favor ingrese un valor valido para efectuar la transaccion...';
         RETURN;
      END IF;

      -- VALIDA QUE NO PUEDA REALIZAR EL USUARIO TRANSACCIONES DE SU CUENTA
      SELECT TRIM(USU_CEDULA) 
      into
      Lv_cedula_usuario
      FROM SIFV_USUARIOS_SISTEMA
      where codigo_usuario=Pn_Codigo_Usuario;
      
      if trim(lv_cedula_usuario)=trim(Pv_Identificacion) then
         Pv_Error:='Ud. no puede realizar transacciones en sus cuentas personales....';
         return;
      end if;

     /* SELECT (SELECT CODIGO_SUCURSAL
                FROM SOCIOS
               WHERE     CODIGO_SOCIO = C.CODIGO_SOCIO
                     AND CODIGO_EMPRESA = C.CODIGO_EMPRESA),c.codigo_socio
        INTO Pn_codigo_sucursal_socio,Ln_codigo_socio
        FROM CAPTA_CUENTAS_SOCIOS C
       WHERE     CUEN_NUMERO_CUENTA = Pn_Cuen_Numero_Cuenta
             AND CODIGO_PRODUCTO = Pn_Codigo_Producto
             AND CODIGO_EMPRESA = Pn_Codigo_Empresa;*/
        SELECT 
              (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(c.codigo_socio)) ss) codigo_sucursal,
              c.codigo_socio
        INTO pn_codigo_sucursal_socio, ln_codigo_socio
        FROM capta_cuentas_socios c
        WHERE cuen_numero_cuenta = pn_cuen_numero_cuenta
        AND   codigo_producto    = pn_codigo_producto
        AND   codigo_empresa     = pn_codigo_empresa;

     --==#region VALIDA TRANSACCION
        begin
          P_VALIDA_TRANSA_DEPO_INICIAL(pn_codigo_producto,--         in number,
                                       Pn_Codigo_Transaccion,--pn_codigo_transa           in number,
                                       pn_codigo_concepto,--         in number,
                                       pn_cuen_numero_cuenta,--      in number,
                                       pv_error --                  out varchar2
                                       );
          if pv_error is not null then
            pv_error:= 'VALIDA TRANSACCION INCIAL: ' || pv_error;
            return;
          end if;
        exception when others then
          pv_error:= 'Exception: VALIDA TRANSACCION INCIAL: ' || sqlerrm;
          return;
        end;
        --==#endregion VALIDA TRANSACCION 
        
      Lv_CodigoError := Pv_Cuenta_Bancos;
       
      PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                           1,          --actividad_Financiera,
                                           Pn_Tipo_cliente,
                                           Pn_Codigo_Producto,
                                           Pn_Codigo_moneda,
                                           Pn_Codigo_Concepto,
                                           Pn_Cuen_Numero_Cuenta,
                                           Pv_Identificacion,
                                           Pn_Codigo_Transaccion,
                                           Pv_Numero_Comprobante,
                                           Pn_ValorEfectivo,
                                           Pn_ValorCheque,
                                           Pv_Observaciones,
                                           Pn_codigo_sucursal,
                                           Pn_codigo_Agencia,
                                           Pv_Maquina,
                                           Pn_Codigo_Usuario,
                                           Pn_codigo_sucursal_socio,
                                           Pv_cuenta_contable,
                                           Ln_NumeroTrx,
                                           Pv_Consep,
                                           lv_socio_destino,                                           
                                           Lv_CodigoError);

      IF Lv_CodigoError IS NOT NULL THEN
         if instr(Lv_CodigoError, 'ORA-20999')>0 then  --el triger devuelve este codigo de error.
            Pv_Error:='Numero de comprobante' || Pv_Numero_Comprobante || ' ya está registrado en otra transacción..';
         else 
            Pv_Error := Lv_CodigoError;
         end if;
         RETURN;
      END IF;
      --
      --mod. 24 de enero del 2018 por mv.
      --graba los datos adicionales de la transaccion.
      begin 
            INSERT INTO CAPTA_TRANSA_DATOS_ADIC VALUES
            (
            Ln_NumeroTrx, --CODIGO_MOVIMIENTO     NUMBER(15) not null,
            Pn_Codigo_Transaccion, --    NUMBER(4) not null,
            Pn_Codigo_Concepto, --CODIGO_CONCEPTO       NUMBER(4) not null,
            Pn_Codigo_Producto, --CODIGO_PRODUCTO       NUMBER(4) not null,
            Pn_Codigo_Empresa, --CODIGO_EMPRESA        NUMBER(4) not null,
            Pv_ced_realiza_transa, -- CEDULA_REALIZA_TRANSA VARCHAR2(13) not null,
            Pv_nomb_realiza_transa, -- NOMBRE_REALIZA_TRANSA VARCHAR2(60)
            pv_id_pers_realiza_transa
            );
      exception when others then 
            Pv_Error:='-P_GRABA_TRANSACCION_TN.P_GRABA_TRANSACCION_TN- Error al tratar de guardar datos en CAPTA_TRANSA_DATOS_ADIC. ' 
            || sqlerrm;
            return;
      end;
      --fin act. 24/01/2018 mv.
      
      --==#region LICITUD DE FONDOS MODIFICADOS
      begin
        if substr(Pv_Consep,0,1) = 'S' then
          PK_ADMIN_LICITUD.P_VERIFICA_PERSONA_REALIZA_TRANSA(Ln_NumeroTrx,--    in number,
                                            lv_realiza_licitud,--      out varchar2,
                                            Pv_Error --                OUT VARCHAR2
                                            );
          if Pv_Error is null then
            if lv_realiza_licitud = 'N' then
              Pv_Error:= 'LICITUD DE FONDOS: No se puede realizar la transaccion por que la persona es menor de edad.';
              return;
            end if;
          else
            Pv_Error:= 'Valida Persona Realiza Transa: ' || Pv_Error;
            return;
          end if;
        end if;
      exception when others then
        Pv_Error:= 'Exception BD: Persona Realiza Transa: ' || sqlerrm;
        return;
      end;
      --==#endregion LICITUD DE FONDOS MODIFICADOS

      --valida si es transaccion de deposito para aperturar cuentas en web o app
      --creado el 27/07/2020
      P_APERTURA_SOCIO_WEB_APP(Pn_Codigo_Producto,
                               Pn_Codigo_Transaccion,
                               Pn_Codigo_Concepto,
                               Pn_Cuen_Numero_Cuenta,
                               Pn_ValorEfectivo,
                               Pn_codigo_sucursal,
                               Pn_codigo_usuario,
                               Ln_NumeroTrx,
                               Lv_CodigoError);

                                                                                    
      if Lv_CodigoError is not null then 
         /*
         Pv_Error:='Error en apertura web.. PROD: ' ||Pn_Codigo_Producto  
         || ' TRAN: ' || Pn_Codigo_Transaccion 
         || ' CONC: ' || Pn_Codigo_Concepto
         || ' CTA: ' || Pn_Cuen_Numero_Cuenta;
         return;
         */ 
         Pv_Error:=Lv_CodigoError;
         return;
         --
      end if;
      --fin creado el 27/07/2020

              
      --Pd_fecha_transaccion:=sysdate;
      Pv_fecha_transaccion:=to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss');
      Pn_NumeroTrx := Ln_NumeroTrx;
      /*
      Pv_Consep:='N';
      
      P_LICITUD_FONDOS_ACUMULADA (Ln_Codigo_Socio,
                                    Pn_CODIGO_PRODUCTO,
                                    Pn_CODIGO_MONEDA,
                                    Pn_Cuen_Numero_Cuenta,
                                    Pn_Codigo_Empresa,
                                    Pn_Codigo_Usuario,
                                    Pn_Codigo_Sucursal,
                                    Pn_Codigo_Agencia,
                                    to_char(trunc(sysdate),'mm'),
                                    to_char(trunc(sysdate),'yyyy'), 
                                    'TRANSACCIONES',
                                    Pv_Consep,Lv_CodigoError);

     
      */
      
      
   EXCEPTION WHEN OTHERS THEN
     Pv_Error:='TRANSACCIONES: ' || SQLERRM;
   END P_GRABA_TRANSACCION_TN;
   
   
   --===============================================================
   --===============================================================

 PROCEDURE P_DATOS_LICITUD_FONDOS (Pn_Cuen_Numero_Cuenta   IN     NUMBER,
                                   Pn_Codigo_Producto      IN     NUMBER,    
                                   Pn_Codigo_Moneda        IN     NUMBER,
                                   Pn_Codigo_Empresa       IN     NUMBER,
                                   Pn_secuencia            IN     NUMBER,
                                   C_LICITUD               OUT ref_cursor,
                                   pv_error                out varchar2)
   IS
    ln_codigo_grupo number;
    Ln_cod_soc_repr number:=0;
    ln_codigo_documento number;
    
    ln_codigo_socio                number:=0;
    ln_codigo_movimiento           number:=0;
    lv_cedula_realiza_transa       varchar2(20):=null;
    lv_tipo_persona                varchar2(20):=null;
    C_DATOS                        ref_cursor;

   BEGIN
     select codigo_socio, codigo_movimiento 
     into ln_codigo_socio, ln_codigo_movimiento 
     from capta_transa_licitud_acumulado
     where secuencia = Pn_secuencia;

     begin
      select cedula_realiza_transa
      into lv_cedula_realiza_transa
      from CAPTA_TRANSA_DATOS_ADIC
      where codigo_movimiento = ln_codigo_movimiento;
    exception when others then
      Pv_Error:= 'ERROR DATOS ADIC. LICITUD: ' || ln_codigo_movimiento || '---' ||  sqlerrm;
      lv_cedula_realiza_transa:=null;
      return;
    end;
    
     P_BUSCA_PERSONA_REALIZA_TRANSA(ln_codigo_socio,--                 in number,
                                    pn_codigo_producto,--              in number,
                                    pn_cuen_numero_cuenta,--           in number,
                                    lv_cedula_realiza_transa,--        in varchar2,
                                    lv_tipo_persona,
                                    C_DATOS,--                         out ref_cursor,
                                    pv_error --                        OUT VARCHAR2
                                    );
     if pv_error is not null then
       Pv_Error:= 'ERROR PERSONA_REALIZA_TRANSA LICITUD: ' || ln_codigo_movimiento || '---' ||  sqlerrm;
       return;
     end if;                                
 
                               
      OPEN C_LICITUD FOR
/*SELECT 
              PRODUCTO,  
              NRO_CUENTA,  
              CEDULA, 
              CODIGO_IDENTIFICACION_TITULAR,
              NOMBRE,              
              APODERADO_NOMBRE,
              APODERADO_IDENTIFICACION, 
              APODERADO_TIPO_IDENTIFICACION,
              MONTO, 
              TIPO,  
              PROFESION, 
              DIRECCION, 
              TELEFONO,  
              CIUDAD,  
              EMPRESA,               
              CIUDAD_SUCURSAL, 
              CODIGO_OCUPACION_PRINCIPAL,  
              CODIGO_PROFESION,  
              SECUENCIA, 
              DIRECC_EMPRESA,  
              ACTIVIDAD_EMPRESA, 
              NOMBRE_INSTITUCION,  
              MOVI_FECHA_IMPRESION,  
              sucursal_imprime,
              codigo_user_imprime,
              f_nombre_usuario (codigo_user_imprime)nombre_user_imprime,
              CHECK_TRANSA, 
              CODIGO_SOCIO_ORIG_TRANSF ,                
              (SELECT MCLI_NUMERO_ID FROM SOCIOS S
               WHERE S.CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF
              )NUMERO_ID_ORIG_TRANSF,
              
              (SELECT case when s.sing_tipopersona = 1 then 
                      s.mcli_apellido_pat|| ' '|| s.mcli_apellido_mat || ' '|| s.mcli_nombres 
                      else s.mcli_razon_social end nombres
               FROM SOCIOS S
               WHERE S.CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF
              )NOMBRES_ORIG_TRANSF,
               (SELECT                 
                case when S.SING_TIPOPERSONA=1 then
                 (select descripcion 
                  from  CONF_ACTIV_ECO_SOCIO 
                  where nivel =3 and substr(codigo,1,9)=
                     (select min(substr(T.CODIGO_INDUSTRIA_NIVEL1,1,9)) 
                       from SOCIOS_TRABAJO_PRINCIPAL T
                       where T.CODIGO_EMPRESA = 1
                       and T.CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF
                       and T.NUM_REGISTRO = 1 
                     )
                  )
               --  else(select descripcion from socios_ocupaciones where codigo_ocupacion=codigo_profesion)
                end  
                FROM SOCIOS S 
                WHERE S.CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF
              ) profesion_ORIG_TRANSF,
              
            (select ' Calle Principal :    ' || mcli_calle_prin || '    No:    ' ||mcli_numerocasa || '        Calle Secundaria:   '|| mcli_calle_secu ||' - '|| mcli_sector 
            from socios_direcciones
            where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF
            and fecha_ingreso = (select max(fecha_ingreso) 
                                 from socios_direcciones where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF
                                 ) 
            and rownum=1
            ) direccion_ORIG_TRANSF,

            (select  mcli_telefonos 
            from socios_direcciones
            where codigo_socio= CODIGO_SOCIO_ORIG_TRANSF
            and fecha_ingreso=(select max(fecha_ingreso) from socios_direcciones 
                               where codigo_socio=CODIGO_SOCIO_ORIG_TRANSF)
             and rownum=1
             ) telefono_ORIG_TRANSF,
                               
            (select trim(descripcion) from socios_direcciones,
            socios_lugares 
            where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF 
            and fecha_ingreso = (select max(fecha_ingreso) 
                                 from socios_direcciones where codigo_socio= CODIGO_SOCIO_ORIG_TRANSF
                                 )            
            and trim(codigo)=trim(substr(mcli_lugar_dir,1,6))  and rownum=1
            ) as ciudad_ORIG_TRANSF,
   
            (select case when SO.SING_TIPOPERSONA in(1) then
              (select codigo_ocupacion_principal 
                from SOCIOS_SOLISOC_PERS_NATURAL 
                where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF
               )
              else
              (select codigo_ocupacion_principal 
                from socios_solisoc_pers_juridica 
                where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF
              ) 
              end 
            from socios so
            where so.codigo_socio = CODIGO_SOCIO_ORIG_TRANSF 
            ) as codigo_ocup_prinp_ORIG_TRANSF,
            
            ( select codigo_profesion 
               from SOCIOS_SOLISOC_PERS_NATURAL 
               where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF  
             ) as codigo_prof_ORIG_TRANSF,
            
              (SELECT max(razon_social)--max (observaciones )
               FROM   socios_trabajo_principal
               WHERE  CODIGO_SOCIO     = CODIGO_SOCIO_ORIG_TRANSF
               AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal
                                        WHERE CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF )) as Nombre_Institucion_ORIG_TRANSF,
              (SELECT max(direccion)
              FROM   socios_trabajo_principal
              WHERE  CODIGO_SOCIO    = CODIGO_SOCIO_ORIG_TRANSF
              AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal
                                        WHERE CODIGO_SOCIO =CODIGO_SOCIO_ORIG_TRANSF )) as Direcc_empresa_ORIG_TRANSF,
              
             (SELECT max(razon_social)
              FROM   socios_trabajo_principal
              WHERE  CODIGO_SOCIO     = CODIGO_SOCIO_ORIG_TRANSF
              AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal
                                        WHERE CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF )) as Actividad_empresa_ORIG_TRANSF,
              MOVI_FECHA_SISTEMA,
              COD_FONDOS_DESTINO,
              COD_FONDS_PROVE,
              OTROS_ORIGEN,
              OTROS_DESTINO ,
              tipo_iden_realtransac, nombre_realtransac , ci_ruc_realtransac,
              codigo_producto ,abrevi_transa,valor_transaccion   ,
              upper((select descripcion from sifv_sucursales s where s.codigo_sucursal=  codigo_sucursal_rea  ))desc_sucursal_rea,           
              upper((select descripcion from sifv_sucursales s where s.codigo_sucursal=  codigo_sucursal_socio  ))desc_sucursal_socio,
              (select descripcion from CONF_CODIGO_CONCEPTOS_TRAN_TN conf
              where conf.codigo_producto= tab.codigo_producto 
              and conf.codigo_transaccion= tab.codigo_Transaccion 
              and conf.codigo_concepto = tab.codigo_concepto
              and codigo_tipo_cli=1
              and codigo_act_financiera=1 and rownum =1) descripcion_Transaccion, 
              vvplaca, vvmarca, vvmodelo , vvanio , vitipo , vidireccion ,viduenio,
              gremesadora , gpais_proc, gnombre_remi, llugar_Trabajo, ltiempo_aho,
              lubicacion_aho , hantecesor , potorgante, ddeudor, comprador, parentesco,motivo, numero_Transaccion,
              sucursal_imprime,
              codigo_user_imprime ,nvl(tipo_licitud,'A') tipo_licitud
                             
               
               
        FROM--principal 
         (     
           select 
           (select descripcion  from conf_productos where codigo_producto=may.codigo_producto and codigo_empresa=may.codigo_empresa  and codigo_act_financiera=1) as producto,
            may.cuen_numero_cuenta as nro_cuenta,  
            cs.mcli_numero_id as cedula,cs.codigo_identificacion codigo_identificacion_titular,              
            case when cs.sing_tipopersona = 1 and  CS.APODERADO =1 then
                      CS.APONOM    
                  when cs.sing_tipopersona = 2 then  
                    (select sing_apellido_repres1 || ' ' || sing_nombre_repres1 from socios_solisoc_pers_juridica
                    where codigo_socio =  cs.codigo_socio)
                  else ''   
            end APODERADO_NOMBRE,
              
                ---
                case when cs.sing_tipopersona = 1 and  CS.APODERADO =1 then
                        CS.APONUMID   
                    when cs.sing_tipopersona = 2 then  
                      (select sing_cedula_rep1 from socios_solisoc_pers_juridica
                      where codigo_socio =  cs.codigo_socio)
                    else ''   
              end APODERADO_IDENTIFICACION,
              CASE 
              WHEN LENGTH(
              case when cs.sing_tipopersona = 1 and  CS.APODERADO =1 then
                        CS.APONUMID   
                    when cs.sing_tipopersona = 2 then  
                      (select sing_cedula_rep1 from socios_solisoc_pers_juridica
                      where codigo_socio =  cs.codigo_socio) END
                     ) = 10 THEN 'C'
              WHEN  LENGTH(
              case when  cs.sing_tipopersona = 1 and  CS.APODERADO =1 then
                        CS.APONUMID   
                    when cs.sing_tipopersona = 2 then  
                      (select sing_cedula_rep1 from socios_solisoc_pers_juridica
                      where codigo_socio =  cs.codigo_socio) END
                      )>10 THEN 'R'
           WHEN  LENGTH(
            case when  cs.sing_tipopersona = 1 and  CS.APODERADO =1 then
                      CS.APONUMID   
                  when cs.sing_tipopersona = 2 then  
                    (select sing_cedula_rep1 from socios_solisoc_pers_juridica
                    where codigo_socio =  cs.codigo_socio) END
                    )<10 THEN 'P'      
            end APODERADO_TIPO_IDENTIFICACION,
              ---
          case when cs.SING_TIPOPERSONA=1
            then cs.MCLI_APELLIDO_PAT||' '||cs.MCLI_APELLIDO_MAT||' '||cs.MCLI_NOMBRES
            else cs.mcli_razon_social
           end as nombre,
           may.saldo_transa as monto, ' ' as tipo,
           case when   cs.SING_TIPOPERSONA IN(1,2) then
             (select descripcion 
                from  CONF_ACTIV_ECO_SOCIO 
                where nivel =3 and substr(codigo,1,9)=(select min(substr(T.CODIGO_INDUSTRIA_NIVEL1,1,9)) 
                  from SOCIOS_TRABAJO_PRINCIPAL T
                  where T.CODIGO_EMPRESA = CS.CODIGO_EMPRESA    
                  and T.CODIGO_SOCIO = CS.CODIGO_SOCIO
                  and T.NUM_REGISTRO = 1 )
                )
             else(select descripcion from socios_ocupaciones where codigo_ocupacion=codigo_profesion)
            end as profesion,
           
            (select ' Calle Principal :    ' || mcli_calle_prin || '    No:    ' ||mcli_numerocasa || '        Calle Secundaria:   '|| mcli_calle_secu ||' - '|| mcli_sector 
            from socios_direcciones
            where codigo_socio=cs.codigo_socio
            and fecha_ingreso=(select max(fecha_ingreso) 
            from socios_direcciones where codigo_socio=cs.codigo_socio) and rownum=1) direccion,

            (select  mcli_telefonos 
            from socios_direcciones
            where codigo_socio=cs.codigo_socio
            and fecha_ingreso=(select max(fecha_ingreso) 
            from socios_direcciones where codigo_socio=cs.codigo_socio) and rownum=1) telefono,
           
            (select trim(descripcion) from socios_direcciones,
            socios_lugares 
            where codigo_socio=cs.codigo_socio 
            and fecha_ingreso=
            (select max(fecha_ingreso) 
            from socios_direcciones where codigo_socio=cs.codigo_socio)            
            and trim(codigo)=trim(substr(mcli_lugar_dir,1,6))  and rownum=1) as ciudad,

            (select nombre from sifv_empresas  where codigo_empresa=may.codigo_empresa and codigo_empresa=cs.codigo_empresa )as empresa,
           
            (select ciudad from sifv_sucursales
             where codigo_empresa=cs.codigo_sucursal
             and codigo_sucursal=1 and rownum=1) as ciudad_sucursal,

            case when   cs.SING_TIPOPERSONA in(1) then
                            (select codigo_ocupacion_principal 
                            from SOCIOS_SOLISOC_PERS_NATURAL 
                            where codigo_socio=cs.codigo_socio  and rownum=1)
              else(select codigo_ocupacion_principal 
                            from socios_solisoc_pers_juridica 
                            where codigo_socio=cs.codigo_socio  and rownum=1)end as codigo_ocupacion_principal,
                          
             (select codigo_profesion 
              from SOCIOS_SOLISOC_PERS_NATURAL 
              where codigo_socio=cs.codigo_socio  
              ) as codigo_profesion,
              
              secuencia,
            
            (SELECT max(direccion)
              FROM   socios_trabajo_principal
              WHERE  CODIGO_SOCIO    = cs.codigo_socio
              AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal
                                        WHERE CODIGO_SOCIO =cs.codigo_socio )) as Direcc_empresa,
              
             (SELECT max(razon_social)
              FROM   socios_trabajo_principal
              WHERE  CODIGO_SOCIO     = cs.codigo_socio
              AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal
                                        WHERE CODIGO_SOCIO = cs.codigo_socio )) as Nombre_Institucion,
              
              (SELECT max (observaciones )
               FROM   socios_trabajo_principal
               WHERE  CODIGO_SOCIO     = cs.codigo_socio
               AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal
                                        WHERE CODIGO_SOCIO = cs.codigo_socio )) as Actividad_empresa,
              fecha_impresion movi_fecha_impresion,
              
              NVL((select (case when sum(t.movi_total_efec) > 0 then 'X' 
                    when sum(t.movi_total_cheq) > 0 then 'Y' 
                    when sum(t.movi_total_efec) > 0 and 
                         sum(t.movi_total_cheq) > 0 
                         then 'Z'
              end 
              ) 
              from capta_transacciones_tn t
              where t.cuen_numero_cuenta = may.cuen_numero_cuenta
              and t.codigo_producto =MAY.codigo_producto
              and trunc(t.movi_fecha_transa)=trunc(fecha_impresion)
              and t.movi_fecha_sistema<=fecha_impresion
              group by t.cuen_numero_cuenta,t.codigo_producto
              ),'X')check_transa,             
              
              nvl((case when substr(abrevi_transa,1,27)='TRANSFERENCIA ENTRE CUENTAS' then
              (select  s.codigo_socio 
               from capta_transf_entre_cuen f,capta_cuentas_socios ct, socios s
               WHERE f.num_cuenta_ori = ct.cuen_numero_cuenta
               and f.codigo_producto = ct.codigo_producto
               and s.codigo_socio  = ct.codigo_socio
               and NUMERO_TRANSFER =  substr(abrevi_transa,33,length(abrevi_transa))
              )
              end),may.codigo_socio) CODIGO_SOCIO_ORIG_TRANSF,MOVI_FECHA_SISTEMA,
              
              (select COD_FONDOS_DESTINO from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1) COD_FONDOS_DESTINO,
              (select COD_FONDS_PROVE from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1) COD_FONDS_PROVE,
              (select OTROS_ORIGEN from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1) OTROS_ORIGEN,
              (
              case when (tipo_licitud ='C' 
              AND (select COUNT(OTROS_DESTINO) from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1 ) >0 )
              THEN 
              (select OTROS_DESTINO from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1
              )
              ELSE                
                (select cc.obs_descre from capta_transacciones_tn TN , CRED_CREDITOS CC
                    where tn.codigo_movimiento = CODIGO_MOVIMIENTO_LICITUD
                    and to_char(cc.numero_credito) = (movi_numero_comprob)
                    and tn.codigo_producto = 1
                    and tn.codigo_transaccion = 3 
                    and tn.codigo_concepto = 8
                )
                end
                )OTROS_DESTINO,
              (select tipo_iden_realtransac from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1) tipo_iden_realtransac,
              (select nombre_realtransac from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1) nombre_realtransac,
              (select ci_ruc_realtransac from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1) ci_ruc_realtransac,
              codigo_producto , may.abrevi_transa, may.valor_transaccion , may.codigo_sucursal  codigo_sucursal_rea,
              cs.codigo_sucursal codigo_sucursal_socio  , may.codigo_Transaccion, may.codigo_concepto,
              (select vvplaca from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)vvplaca,
              (select vvmarca from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)vvmarca,
              (select vvmodelo from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)vvmodelo,
              (select vvanio from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)vvanio,
              (select vitipo from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)vitipo,
              (select vidireccion from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)vidireccion,              
              (select viduenio from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)viduenio, 
              (select gremesadora from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)gremesadora,              
              (select gpais_proc from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)gpais_proc,   
              (select gnombre_remi from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)gnombre_remi,              
              (select llugar_Trabajo from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)llugar_Trabajo, 
              (select ltiempo_aho from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)ltiempo_aho, 
              (select lubicacion_aho from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)lubicacion_aho, 
              (select hantecesor from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)hantecesor, 
              (select potorgante from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)potorgante, 
              (select ddeudor from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)ddeudor, 
              (select comprador from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)comprador, 
              (select parentesco from CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)parentesco, 
              (select motivo from  CAPTA_LICITUD_DATOS_ORIGEN where secuencia = may.secuencia and rownum = 1)motivo ,
              numero_Transaccion ,  sucursal_imprime,
              codigo_user_imprime, tipo_licitud
              
          from (
             select
                dat.*
             from (
              select 
                   CDET.CODIGO_PRODUCTO,
                   CDET.CUEN_NUMERO_CUENTA,
                   CDET.CODIGO_MONEDA,
                   CDET.CODIGO_EMPRESA,
                   CDET.CODIGO_SOCIO,
                   saldo_transa,
                   max(CDET.MOVI_FECHA_IMPRESION) fecha_impresion,
                   max(cdet.codigo_user_imprime )codigo_user_imprime,
                   max(cdet.sucursal_imprime )sucursal_imprime,
                   secuencia,
                   cdet.abrevi_transa,
                   max(trunc(MOVI_FECHA_SISTEMA))MOVI_FECHA_SISTEMA,
                   max(CODIGO_MOVIMIENTO) CODIGO_MOVIMIENTO_LICITUD,
                   max(nvl(valor_transaccion,0))valor_transaccion ,
                   max(cdet.codigo_sucursal) codigo_sucursal,
                   cdet.codigo_transaccion,
                   cdet.codigo_concepto ,
                   cdet.tipo_licitud,
                  case when cdet.tipo_licitud ='C'
                    then 'Cr¿dito No. ' || (select max(movi_numero_comprob) from capta_transacciones_tn
                    where codigo_movimiento = (cdet.codigo_movimiento)) || ' otorgado por la Cooperativa CREA'
                    when cdet.tipo_licitud ='B'
                    then (select max(movi_numero_comprob) from capta_transacciones_tn
                    where codigo_movimiento = (cdet.codigo_movimiento))
                    when cdet.tipo_licitud ='D'
                    then 'Mi cuenta de ahorros No. ' || (select max(cuen_numero_cuenta) from capta_transacciones_tn
                    where codigo_movimiento = (cdet.codigo_movimiento)) || ' en la Cooperativa CREA'
                    else
                     to_char( cdet.cuen_numero_cuenta) end numero_Transaccion
                      
               from capta_transa_licitud_acumulado cdet   
               where cdet.secuencia = Pn_secuencia
                
              group by            
                   CDET.CODIGO_PRODUCTO,
                   CDET.CUEN_NUMERO_CUENTA,
                   CDET.CODIGO_MONEDA,
                   CDET.CODIGO_EMPRESA,
                   CDET.CODIGO_SOCIO,
                   CDET.saldo_transa,
                   CDET.secuencia,
                   cdet.abrevi_transa ,
                   cdet.codigo_transaccion,
                   cdet.codigo_concepto,
                   cdet.codigo_movimiento,
                   cdet.tipo_licitud
                ) dat
             order by
                  dat.fecha_impresion desc -- En esta subquery se obtienen la maxima fecha de ipresion.
             ) may,socios cs
          where may.codigo_socio=cs.codigo_socio

          and may.codigo_empresa=cs.codigo_empresa  
          and rownum = 1   )tab; */   
      SELECT 
                lv_tipo_persona tipo_persona,
                producto, 
                nro_cuenta, 
                cedula, 
                codigo_identificacion_titular, 
                nombre, 
                /*apoderado_nombre, 
                apoderado_identificacion,
                apoderado_tipo_identificacion, */
                monto, 
                tipo, 
                profesion, 
                direccion, 
                telefono, 
                ciudad, 
                empresa, 
                ciudad_sucursal,
                codigo_ocupacion_principal,
                codigo_profesion, 
                secuencia, 
                direcc_empresa, 
                actividad_empresa,
                nombre_institucion, 
                movi_fecha_impresion, 
                sucursal_imprime, 
                codigo_user_imprime,
                f_nombre_usuario (codigo_user_imprime) as nombre_user_imprime,
                check_transa,
                codigo_socio_orig_transf,                
                            
              ( select p.numero_identificacion
                from VIMACOOP.pers_personas p
                    left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as numero_id_orig_transf,
                        
              ( select  case when p.codigo_tipo_persona = 1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres
                        else pnn.razon_social end
                from VIMACOOP.pers_personas p
                    left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as nombres_orig_transf,
                          
              ( select ( select nombre 
                         from VIMACOOP.sifv_profesiones 
                         where codigo_profesion = pn.codigo_profesion)
                from VIMACOOP.pers_personas p
                    left  join VIMACOOP.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn ON pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as profesion_orig_transf,
                                    
              ( select ' Calle Principal :    ' ||d.calle_principal|| '    No:    ' ||d.numero_casa|| '        Calle Secundaria:   '||d.calle_secundaria
                from VIMACOOP.pers_direcciones d
                where codigo_persona = codigo_socio_orig_transf
                and numero_registro  = ( select max(numero_registro) from VIMACOOP.pers_direcciones
                                         where codigo_persona = codigo_socio_orig_transf ) and rownum=1
              ) as direccion_orig_transf,
                                                         
              ( select numero from  VIMACOOP.pers_telefonos_fijo tf
                where tf.codigo_persona = codigo_socio_orig_transf
                and tf.numero_registro = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo 
                                          where codigo_persona = codigo_socio_orig_transf) and rownum=1
              ) as telefono_orig_transf,
                        
              ( select vl.ciudad
                from VIMACOOP.PERS_DIRECCIONES d, VIMACOOP.VISTA_LUGARES  vl
                where codigo_persona = codigo_socio_orig_transf
                and vl.codigo_pais||vl.codigo_provincia||vl.codigo_ciudad||vl.codigo_parroquia = d.codigo_pais||d.codigo_provincia||d.codigo_ciudad||d.codigo_parroquia
                and numero_registro = ( select max(numero_registro) from VIMACOOP.pers_direcciones
                                        where codigo_persona = codigo_socio_orig_transf ) and rownum=1
              ) as ciudad_orig_transf,
                                               
              ( select  case when p.codigo_tipo_persona = 1 then ( select pt.codigo_actividad
                                                                   from VIMACOOP.pers_fuentes_ingreso pt
                                                                   where codigo_persona = p.codigo_persona
                                                                  /* and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                                                            where codigo_persona = p.codigo_persona) */
                                                                   and principal = 1 
                                                                   and rownum=1 )
                        else 
                             pnn.codigo_actividad
                        end
                from VIMACOOP.pers_personas p
                   left  join VIMACOOP.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales pnn ON pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as codigo_ocup_prinp_orig_transf,                                     

              ( select pn.codigo_profesion 
                from VIMACOOP.pers_personas p
                   left  join VIMACOOP.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales pnn ON pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as codigo_prof_orig_transf, 
                                     
              ( select t.razon_social
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = codigo_socio_orig_transf
                and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                         where codigo_persona = codigo_socio_orig_transf) 
                and principal = 1
                and rownum    = 1 
              ) as nombre_institucion_orig_transf,   

              ( select calle_principal||' '||numero||' '||calle_secundaria
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = codigo_socio_orig_transf
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = codigo_socio_orig_transf) 
                and principal = 1
                and rownum    = 1 
              ) as direcc_empresa_orig_transf,  
                                                  
              ( select (select ac.descripcion from VIMACOOP.sifv_actividades_economicas ac
                        where ac.codigo = t.codigo_actividad)
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = codigo_socio_orig_transf
                /*and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                         where codigo_persona = codigo_socio_orig_transf) */
                and principal = 1
                and rownum    = 1
              ) as actividad_empresa_orig_transf,
                
                movi_fecha_sistema, 
                cod_fondos_destino,
                cod_fonds_prove, 
                otros_origen, 
                otros_destino,
                --tipo_iden_realtransac,
                --==
                NVL(tipo_iden_realtransac,CODIGO_IDENTIFICACION_TITULAR)tipo_iden_realtransac, 
                --== 
                nombre_realtransac, 
                ci_ruc_realtransac,
                
                --==#region LICITUD DE FONDOS MODIFICADOS
                cedula_realiza_transa,
                nombre_realiza_transa,
                --==#endregion LICITUD DE FONDOS MODIFICADOS
                
                codigo_producto, 
                abrevi_transa, 
                valor_transaccion,

        upper(( select ag.nombre_agencia
                from VIMACOOP.sifv_agencias ag
                where ag.codigo_agencia = codigo_sucursal_rea)
              ) as desc_sucursal_rea,           
              
        upper(( select ag.nombre_agencia
                from VIMACOOP.sifv_agencias ag
                where ag.codigo_agencia = codigo_sucursal_socio)
              ) as desc_sucursal_socio,
              
              ( select descripcion 
                from conf_codigo_conceptos_tran_tn conf
                where conf.codigo_producto   = tab.codigo_producto 
                and conf.codigo_transaccion  = tab.codigo_transaccion 
                and conf.codigo_concepto     = tab.codigo_concepto
                and codigo_tipo_cli          = 1
                and codigo_act_financiera    = 1 and rownum = 1 
              ) as descripcion_transaccion, 
              
                vvplaca, 
                vvmarca, 
                vvmodelo, 
                vvanio, 
                vitipo, 
                vidireccion,
                viduenio,
                gremesadora, 
                gpais_proc, 
                gnombre_remi, 
                llugar_trabajo, 
                ltiempo_aho,
                lubicacion_aho, 
                hantecesor, 
                potorgante, 
                ddeudor, 
                comprador, 
                parentesco,
                motivo, 
                
                --==#region LICITUD DE FONDOS MODIFICADOS
                actividad_eco_nego,-- VARCHAR2(200),
                lugar_negocio,--      VARCHAR2(200),
                periodo_venta,--      VARCHAR2(200),
                ins_mant_inversion,-- VARCHAR2(200),
                nombre_prestamista,
                
                inv_prod_servicio,
                adq_equipo_maquinaria,
                pago_publicidad,
                sueldo,
                bonificaciones,
                decimo_xiii,
                decimo_xiv,
                --==#endregion LICITUD DE FONDOS MODIFICADOS
                
                numero_transaccion,
                sucursal_imprime,
                codigo_user_imprime,
                nvl(tipo_licitud,'A') tipo_licitud,
                codigo_tipo_persona,
                codigo_persona,
                
                case when TAB.codigo_tipo_persona = 1 then ( select rpn.apellido_paterno||' '||rpn.apellido_materno||' '||rpn.nombres 
                                                              from  vimacoop.pers_representantes pr 
                                                              left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=pr.codigo_persona_repres
                                                              where pr.codigo_persona =  TAB.CODIGO_PERSONA
                                                              and codigo_tipo_representante = 1 and estado = 1)   

                               when TAB.codigo_tipo_persona = 2 then ( select rpn.apellido_paterno||' '||rpn.apellido_materno||' '||rpn.nombres 
                                                              from  vimacoop.pers_representantes pr 
                                                              left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=pr.codigo_persona_repres
                                                              where pr.codigo_persona =  TAB.CODIGO_PERSONA
                                                              and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 )
                               else ''   
                          end as apoderado_nombre,
                          
                          case when TAB.codigo_tipo_persona = 1 then ( select pr.numero_identificacion from vimacoop.pers_representantes s 
                                                                        inner join vimacoop.pers_personas pr on pr.codigo_persona=s.codigo_persona_repres
                                                                        where s.codigo_persona = TAB.CODIGO_PERSONA
                                                                        and codigo_tipo_representante = 1 and estado = 1)  
                               when TAB.codigo_tipo_persona = 2 then ( select pr.numero_identificacion from vimacoop.pers_representantes s 
                                                                        inner join vimacoop.pers_personas pr on pr.codigo_persona=s.codigo_persona_repres
                                                                        where s.codigo_persona = TAB.CODIGO_PERSONA
                                                                        and codigo_tipo_representante = 1 and estado = 1 and rownum = 1)
                          else ''   
                          end as apoderado_identificacion,
                          
                          case when codigo_tipo_persona = 1 then ( select (select abreviado from vimacoop.sifv_tipos_identificaciones tid
                                                                             where tid.codigo_tipo_identificacion = pr.codigo_tipo_identificacion)
                                                                             from vimacoop.pers_representantes s 
                                                                            inner join vimacoop.pers_personas pr on pr.codigo_persona=s.codigo_persona_repres
                                                                            where s.codigo_persona =  TAB.CODIGO_PERSONA
                                                                            and codigo_tipo_representante = 1 and estado = 1)   
                               when codigo_tipo_persona = 2 then ( select (select abreviado from vimacoop.sifv_tipos_identificaciones tid
                                                                             where tid.codigo_tipo_identificacion = pr.codigo_tipo_identificacion)
                                                                             from vimacoop.pers_representantes s 
                                                                            inner join vimacoop.pers_personas pr on pr.codigo_persona=s.codigo_persona_repres
                                                                            where s.codigo_persona =  TAB.CODIGO_PERSONA
                                                                            and codigo_tipo_representante = 2 and estado = 1 and rownum = 1)
                               else ''   
                          end as apoderado_tipo_identificacion,
                          
                          
                          --===
                          (case when (select  cod_fondos_destino from CAPTA_LICITUD_DATOS D WHERE D.CODIGO_SOCIO = tab.codigo_socio AND SECUENCIA IN (Pn_secuencia)) = 18 then
                                   
                                   (select d.otros_destino 
                                    from CAPTA_LICITUD_DATOS D
                                    WHERE D.CODIGO_SOCIO = tab.codigo_socio AND SECUENCIA 
                                    IN (Pn_secuencia)) 
                          else    
                            (select d.utlizacion_fondos 
                          from CAPTA_LICITUD_DATOS D
                          WHERE D.CODIGO_SOCIO = tab.codigo_socio AND SECUENCIA 
                          IN (Pn_secuencia)) end) utlizacion_fondos,
                          
                          (select  cod_fondos_destino 
                          from CAPTA_LICITUD_DATOS D
                          WHERE D.CODIGO_SOCIO = tab.codigo_socio AND SECUENCIA 
                          IN (Pn_secuencia)) cod_fondos_destino,
                          
                          (select  mismo_ingreso
                          from CAPTA_LICITUD_DATOS D
                          WHERE D.CODIGO_SOCIO = tab.codigo_socio AND SECUENCIA 
                          IN (Pn_secuencia)) mismo_ingreso,
                          
                          (select  descripcion_nuevo_ingreso  
                          from CAPTA_LICITUD_DATOS D
                          WHERE D.CODIGO_SOCIO = tab.codigo_socio AND SECUENCIA 
                          IN (Pn_secuencia)) descripcion_nuevo_ingreso 
                          --===
           
      FROM  --principal 
           (     
                select 
                         p.codigo_tipo_persona,p.codigo_persona,( select descripcion from conf_productos 
                          where codigo_producto = may.codigo_producto 
                          and codigo_empresa    = may.codigo_empresa  
                          and codigo_act_financiera = 1 ) as producto,
                        
                        ( select abreviado 
                          from vimacoop.sifv_tipos_identificaciones tid
                          where tid.codigo_tipo_identificacion = p.codigo_tipo_identificacion 
                        ) as codigo_identificacion_titular, 
                        
                          may.cuen_numero_cuenta  as nro_cuenta,  
                          p.numero_identificacion as cedula,
                          
                          case when p.codigo_tipo_persona = 1
                              then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                          else pnn.razon_social
                          end as nombre,
                        
                         /* case when p.codigo_tipo_persona = 1 then ( select rpn.apellido_paterno||' '||rpn.apellido_materno||' '||rpn.nombres 
                                                                     from vimacoop.pers_personas rp
                                                                         inner join vimacoop.pers_representantes pr on pr.codigo_persona=rp.codigo_persona
                                                                         left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=rp.codigo_persona
                                                                     where rp.codigo_persona       = p.codigo_persona 
                                                                     and codigo_tipo_representante = 3 and estado = 1)   

                               when p.codigo_tipo_persona = 2 then ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                                                     from VIMACOOP.pers_personas_naturales pn
                                                                        inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona
                                                                        left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona
                                                                     where pr.codigo_persona          = p.codigo_persona
                                                                     and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 )
                               else ''   
                          end as apoderado_nombre,                  
                          
                          case when p.codigo_tipo_persona = 1 then ( select rp.numero_identificacion
                                                                     from vimacoop.pers_personas rp
                                                                         inner join vimacoop.pers_representantes pr on pr.codigo_persona=rp.codigo_persona
                                                                         left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=rp.codigo_persona
                                                                     where  rp.codigo_persona = p.codigo_persona and codigo_tipo_representante = 3 and estado = 1)  
                               when p.codigo_tipo_persona = 2 then ( select p.numero_identificacion
                                                                     from VIMACOOP.pers_personas_naturales pn
                                                                        inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona
                                                                        left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona
                                                                     where pr.codigo_persona          = p.codigo_persona
                                                                     and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 )
                          else ''   
                          end as apoderado_identificacion,
                     
                          case when p.codigo_tipo_persona = 1 then ( select (select abreviado from vimacoop.sifv_tipos_identificaciones tid
                                                                             where tid.codigo_tipo_identificacion = rp.codigo_tipo_identificacion)
                                                                     from vimacoop.pers_personas rp
                                                                         inner join vimacoop.pers_representantes pr on pr.codigo_persona=rp.codigo_persona
                                                                         left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=rp.codigo_persona
                                                                     where rp.codigo_persona = p.codigo_persona and codigo_tipo_representante = 3 and estado = 1)   
                               when p.codigo_tipo_persona = 2 then ( select (select abreviado from vimacoop.sifv_tipos_identificaciones tid
                                                                             where tid.codigo_tipo_identificacion = p.codigo_tipo_identificacion)
                                                                     from VIMACOOP.pers_personas_naturales pn
                                                                        inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona
                                                                        left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona
                                                                     where pr.codigo_persona          = p.codigo_persona
                                                                     and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 )
                               else ''   
                          end as apoderado_tipo_identificacion,*/

                          may.saldo_transa as monto, ' ' as tipo,
                               
                          case when  p.codigo_tipo_persona in (1,2) then
                                 (select nombre from vimacoop.sifv_profesiones
                                  where codigo_profesion = pn.codigo_profesion)
                          end profesion,
                       
                        ( select ' Calle Principal :    ' ||d.calle_principal|| '    No:    ' ||d.numero_casa|| '        Calle Secundaria:   '||d.calle_secundaria
                          from VIMACOOP.pers_direcciones d
                          where codigo_persona = p.codigo_persona
                          and numero_registro  = (select max(numero_registro) from VIMACOOP.pers_direcciones
                                                  where codigo_persona = p.codigo_persona) and rownum=1
                        ) as direccion,

                        ( select numero from  VIMACOOP.pers_telefonos_fijo tf
                          where tf.codigo_persona = p.codigo_persona
                          and tf.numero_registro  = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo 
                                                     where codigo_persona = p.codigo_persona) and rownum=1
                        ) as telefono,
                       
                        ( select vl.ciudad
                          from VIMACOOP.pers_direcciones d, VIMACOOP.vista_lugares  vl
                          where codigo_persona = p.codigo_persona
                          and vl.codigo_pais||vl.codigo_provincia||vl.codigo_ciudad||vl.codigo_parroquia = d.codigo_pais||d.codigo_provincia||d.codigo_ciudad||d.codigo_parroquia
                          and numero_registro = ( select max(numero_registro) from VIMACOOP.pers_direcciones
                                                  where codigo_persona = p.codigo_persona ) and rownum=1
                        ) as ciudad,

                        ( select nombre from sifv_empresas  
                          where codigo_empresa = may.codigo_empresa 
                          and codigo_empresa   = 1 
                        ) as empresa,
                        
                        ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                          from VIMACOOP.pers_personas_naturales pn
                              inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona
                              left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona
                          where pr.codigo_persona = p.codigo_persona
                          and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 
                        ) as representante,
                       
                        ( select vl.ciudad
                          from VIMACOOP.PERS_DIRECCIONES d, VIMACOOP.VISTA_LUGARES  vl
                          where codigo_persona = p.codigo_persona
                          and vl.codigo_pais||vl.codigo_provincia||vl.codigo_ciudad||vl.codigo_parroquia = d.codigo_pais||d.codigo_provincia||d.codigo_ciudad||d.codigo_parroquia
                          and numero_registro  = ( select max(numero_registro) from VIMACOOP.pers_direcciones
                                                   where codigo_persona = p.codigo_persona ) 
                          and rownum = 1
                        ) as ciudad_sucursal,

                          case when p.codigo_tipo_persona in(1) then ( select pt.codigo_actividad
                                                                       from VIMACOOP.pers_fuentes_ingreso pt
                                                                       where codigo_persona = p.codigo_persona 
                                                                       and estado = 1
                                                                       and ingresos_mensuales = (select max(ingresos_mensuales)
                                                                                                  from VIMACOOP.pers_fuentes_ingreso pt
                                                                                                  where codigo_persona = p.codigo_persona
                                                                                                  and estado = 1) 
                                                                       --and rownum = 1 
                                                                       )                            
                          else
                              ( select codigo_actividad 
                                from VIMACOOP.pers_personas_no_naturales where codigo_persona = p.codigo_persona)
                          end as codigo_ocupacion_principal,
                          
                          pn.codigo_profesion, secuencia,
                        ( select calle_principal||' '||numero||' '||calle_secundaria
                          from VIMACOOP.pers_fuentes_ingreso t
                          where codigo_persona = p.codigo_persona
                          and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                  where codigo_persona = p.codigo_persona) and principal=1
                          and rownum = 1 
                        ) as Direcc_empresa,
                          
                        ( select t.razon_social
                          from VIMACOOP.pers_fuentes_ingreso t
                          where codigo_persona = p.codigo_persona
                          and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                   where codigo_persona = p.codigo_persona) 
                          and principal = 1
                          and rownum    = 1
                        ) as Nombre_Institucion,
                          
                        ( select ( select ac.descripcion from VIMACOOP.sifv_actividades_economicas ac
                                   where ac.codigo = t.codigo_actividad)
                          from VIMACOOP.pers_fuentes_ingreso t
                          where codigo_persona = p.codigo_persona
                          /*and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                   where codigo_persona = p.codigo_persona) */
                          and principal = 1
                          and rownum    = 1
                        ) as Actividad_empresa,
                          
                          fecha_impresion movi_fecha_impresion,
                    NVL(( select (case when sum(t.movi_total_efec) > 0 then 'X' 
                                       when sum(t.movi_total_cheq) > 0 then 'Y' 
                                       when sum(t.movi_total_efec) > 0 and sum(t.movi_total_cheq) > 0 then 'Z'
                                  end )
                          from capta_transacciones_tn t
                          where t.cuen_numero_cuenta     = may.cuen_numero_cuenta
                          and t.codigo_producto          = may.codigo_producto
                          and trunc(t.movi_fecha_transa) = trunc(fecha_impresion)
                          and t.movi_fecha_sistema       <= fecha_impresion
                          group by t.cuen_numero_cuenta, t.codigo_producto
                        ) ,'X' 
                        ) as check_transa,             
                          
                    nvl(( case when substr(abrevi_transa,1,27)='TRANSFERENCIA ENTRE CUENTAS' then
                                     (  select  p.codigo_persona 
                                        from capta_cuentas_socios ct
                                             inner join capta_transf_entre_cuen f on f.num_cuenta_ori = ct.cuen_numero_cuenta
                                                   and f.codigo_producto = ct.codigo_producto
                                             inner join VIMACOOP.pers_personas p on p.codigo_persona = ct.codigo_socio
                                             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = ct.codigo_socio
                                             left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = ct.codigo_socio
                                        where numero_transfer  = substr(abrevi_transa,33,length(abrevi_transa)) 
                                     )
                           end 
                        ) ,may.codigo_socio 
                        ) as codigo_socio_orig_transf,
                          
                          movi_fecha_sistema,
                        ( select cod_fondos_destino from capta_licitud_datos dl where secuencia = may.secuencia and   rownum    = 1) as cod_fondos_destino,
                        ( select cod_fonds_prove from capta_licitud_datos dl where secuencia = may.secuencia and   rownum    = 1) as cod_fonds_prove,
                        ( select otros_origen from capta_licitud_datos dl where secuencia = may.secuencia and   rownum    = 1) as otros_origen,                     
                        ( case when (tipo_licitud ='C' and ( select count(otros_destino) from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1 ) >0 )
                                     then  ( select otros_destino from capta_licitud_datos dl where secuencia = may.secuencia and rownum = 1)
                          else                
                               ( select cc.obs_descre from capta_transacciones_tn tn , cred_creditos cc
                                 where tn.codigo_movimiento     = codigo_movimiento_licitud
                                 and to_char(cc.numero_credito) = (movi_numero_comprob)
                                 and tn.codigo_producto         = 1
                                 and tn.codigo_transaccion      = 3 
                                 and tn.codigo_concepto         = 8
                               )
                          end
                        ) as otros_destino,
                          
                        ( select tipo_iden_realtransac 
                          from capta_licitud_datos dl 
                          where secuencia = may.secuencia 
                          and rownum      = 1
                        ) as tipo_iden_realtransac,
                                  
                        ( select nombre_realtransac 
                          from capta_licitud_datos dl 
                          where secuencia = may.secuencia 
                          and   rownum    = 1
                        ) as nombre_realtransac,
                                  
                        ( select ci_ruc_realtransac 
                          from capta_licitud_datos dl 
                          where secuencia =  may.secuencia 
                          and   rownum    = 1
                        ) as ci_ruc_realtransac,
                        
                        --==#region LICITUD DE FONDOS MODIFICADOS
                        (select cedula_realiza_transa
                         from CAPTA_TRANSA_DATOS_ADIC
                         where codigo_movimiento = may.codigo_movimiento_licitud
                         ) cedula_realiza_transa,
                          
                         (select nombre_realiza_transa
                          from CAPTA_TRANSA_DATOS_ADIC
                          where codigo_movimiento = may.codigo_movimiento_licitud
                         ) nombre_realiza_transa,
                          --==#endregion LICITUD DE FONDOS MODIFICADOS
                          
                          codigo_producto, 
                          may.abrevi_transa, 
                          may.valor_transaccion, 
                          may.codigo_sucursal as codigo_sucursal_rea,
                          ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)    as codigo_sucursal_socio, 
                          may.codigo_transaccion, 
                          may.codigo_concepto,

                        ( select vvplaca        from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vvplaca,
                        ( select vvmarca        from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vvmarca,
                        ( select vvmodelo       from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vvmodelo,
                        ( select vvanio         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vvanio,
                        ( select vitipo         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vitipo,
                        ( select vidireccion    from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vidireccion,    
                        ( select viduenio       from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as viduenio, 
                        ( select gremesadora    from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as gremesadora,              
                        ( select gpais_proc     from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as gpais_proc,   
                        ( select gnombre_remi   from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as gnombre_remi,              
                        ( select llugar_trabajo from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as llugar_trabajo, 
                        ( select ltiempo_aho    from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as ltiempo_aho, 
                        ( select lubicacion_aho from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as lubicacion_aho, 
                        ( select hantecesor     from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as hantecesor, 
                        ( select potorgante     from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as potorgante, 
                        ( select ddeudor        from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as ddeudor, 
                        ( select comprador      from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as comprador, 
                        ( select parentesco     from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as parentesco, 
                        ( select motivo         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as motivo,
                        
                        --==#region LICITUD DE FONDOS MODIFICADOS
                        ( select actividad_eco_nego         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as actividad_eco_nego,
                        ( select lugar_negocio         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as lugar_negocio,
                        ( select periodo_venta         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as periodo_venta,
                        ( select ins_mant_inversion         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as ins_mant_inversion,
                        ( select nombre_prestamista         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as nombre_prestamista,
                         

                        (select des.inv_prod_servicio from CAPTA_LICITUD_DATOS_DESTINO des where des.secuencia = may.secuencia and rownum = 1) as inv_prod_servicio,
                        (select des.adq_equipo_maquinaria from CAPTA_LICITUD_DATOS_DESTINO des where des.secuencia = may.secuencia and rownum = 1) as adq_equipo_maquinaria,
                        (select des.pago_publicidad from CAPTA_LICITUD_DATOS_DESTINO des where des.secuencia = may.secuencia and rownum = 1) as pago_publicidad,
                        (select des.sueldo from CAPTA_LICITUD_DATOS_DESTINO des where des.secuencia = may.secuencia and rownum = 1) as sueldo,
                        (select des.bonificaciones from CAPTA_LICITUD_DATOS_DESTINO des where des.secuencia = may.secuencia and rownum = 1) as bonificaciones,
                        (select des.decimo_xiii from CAPTA_LICITUD_DATOS_DESTINO des where des.secuencia = may.secuencia and rownum = 1) as decimo_xiii,
                        (select des.decimo_xiv from CAPTA_LICITUD_DATOS_DESTINO des where des.secuencia = may.secuencia and rownum = 1) as decimo_xiv,
                       
                       --==#endregion LICITUD DE FONDOS MODIFICADOS
                       
                          numero_transaccion,  
                          sucursal_imprime,
                          codigo_user_imprime, 
                          tipo_licitud,
                          codigo_socio
                from (
                       select
                              dat.*
                       from (
                              select 
                                     cdet.codigo_producto,
                                     cdet.cuen_numero_cuenta,
                                     cdet.codigo_moneda,
                                     cdet.codigo_empresa,
                                     cdet.codigo_socio,
                                     saldo_transa,
                                 max(cdet.movi_fecha_impresion) as fecha_impresion,
                                 max(cdet.codigo_user_imprime ) as codigo_user_imprime,
                                 max(cdet.sucursal_imprime )    as sucursal_imprime,
                                     secuencia,
                                     cdet.abrevi_transa,
                                 max(trunc(movi_fecha_sistema)) as movi_fecha_sistema,
                                 max(codigo_movimiento)         as codigo_movimiento_licitud,
                                 max(nvl(valor_transaccion,0))  as valor_transaccion ,
                                 max(cdet.codigo_sucursal)      as codigo_sucursal,
                                         
                                     cdet.codigo_transaccion,
                                     cdet.codigo_concepto,
                                     cdet.tipo_licitud,
                                     
                                     case when cdet.tipo_licitud = 'C' 
                                               then 'Cr¿dito No. ' || ( select max(movi_numero_comprob) 
                                                                        from capta_transacciones_tn
                                                                        where codigo_movimiento = (cdet.codigo_movimiento)) || ' otorgado por la Cooperativa CREA'
                                          when cdet.tipo_licitud = 'B'
                                               then ( select max(movi_numero_comprob) from capta_transacciones_tn
                                                      where codigo_movimiento = (cdet.codigo_movimiento) )
                                          when cdet.tipo_licitud = 'D'
                                               then 'Mi cuenta de ahorros No. ' ||( select max(cuen_numero_cuenta) 
                                                                                    from capta_transacciones_tn
                                                                                    where codigo_movimiento = (cdet.codigo_movimiento)) || ' en la Cooperativa CREA'
                                     else to_char( cdet.cuen_numero_cuenta) 
                                     end as numero_transaccion
                                        
                              from  capta_transa_licitud_acumulado cdet   
                              where cdet.secuencia = pn_secuencia
                              group by cdet.codigo_producto, cdet.cuen_numero_cuenta, cdet.codigo_moneda,
                                       cdet.codigo_empresa, cdet.codigo_socio, cdet.saldo_transa, cdet.secuencia,
                                       cdet.abrevi_transa, cdet.codigo_transaccion, cdet.codigo_concepto, 
                                       cdet.codigo_movimiento, cdet.tipo_licitud
                            ) dat
                       order by dat.fecha_impresion desc -- En esta subquery se obtienen la maxima fecha de ipresion.
                     ) may, 
                       VIMACOOP.pers_personas p
                            left  join VIMACOOP.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                            left join VIMACOOP.pers_personas_no_naturales pnn ON pnn.codigo_persona = p.codigo_persona
                where may.codigo_socio = p.codigo_persona
                and rownum = 1
           )  tab;                        
   END P_DATOS_LICITUD_FONDOS;

   --===============================================================
   --===============================================================

  PROCEDURE P_LISTA_TRANSACCIONES_TN( Pn_Codigo_Empresa        in number,
                                      Pn_Codigo_Moneda         in number,
                                      Pn_Codigo_Producto       in number,
                                      Pn_Cuen_Numero_cuenta    in number,
                                      Pd_fecha_Inicial         in date,
                                      Pd_fecha_Final           in date,
                                      C_LISTA_TRANSACCIONES_TN out ref_cursor)
  IS
  BEGIN
    OPEN C_LISTA_TRANSACCIONES_TN FOR
      SELECT CODIGO_MOVIMIENTO,MOVI_NUMERO_COMPROB,
            (SELECT DESCRIPCION FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
             WHERE CODIGO_EMPRESA=A.CODIGO_EMPRESA AND CODIGO_MONEDA=A.CODIGO_MONEDA AND CODIGO_ACT_FINANCIERA=A.CODIGO_ACT_FINANCIERA AND CODIGO_TIPO_CLI=A.CODIGO_TIPO_CLI 
             AND CODIGO_PRODUCTO=A.CODIGO_PRODUCTO AND CODIGO_TRANSACCION=A.CODIGO_TRANSACCION AND CODIGO_CONCEPTO=A.CODIGO_CONCEPTO ) NOMBRE_CONCEPTO,
             MOVI_TOTAL_TRANSA,MOVI_FECHA_SISTEMA FROM CAPTA_TRANSACCIONES_TN A
      WHERE CODIGO_PRODUCTO=Pn_Codigo_Producto
      AND CUEN_NUMERO_CUENTA=Pn_Cuen_Numero_cuenta
      AND TRUNC(MOVI_FECHA_TRANSA)>=TRUNC(Pd_fecha_Inicial)
      AND TRUNC(MOVI_FECHA_TRANSA)<=TRUNC(Pd_fecha_Final)
      AND CODIGO_ACT_FINANCIERA=1
      AND CODIGO_TIPO_CLI=1
      AND CODIGO_MONEDA=Pn_Codigo_Moneda
      AND CODIGO_EMPRESA=Pn_Codigo_Empresa
      ORDER BY CODIGO_MOVIMIENTO;
    
  END P_LISTA_TRANSACCIONES_TN;

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_TRANSACCIONES_TN (Pn_Codigo_empresa        in number,
                                      Pn_Codigo_Moneda         in number,
                                      Pn_Codigo_Producto       in number,
                                      Pn_Cuen_Numero_cuenta    in number,
                                      Pn_NumeroTrx             in number,
                                      C_TRANSACCION_TN         out ref_cursor,
                                      C_BILLETES_100           out ref_cursor,
                                      C_DATOS_ADIC             out ref_cursor,
                                      C_DESGLOSE_MONEDA        out ref_cursor,
                                      C_DESGLOSE_CHEQUES       out ref_cursor
                                      )

  IS
  BEGIN
    OPEN C_TRANSACCION_TN FOR
      /*SELECT A.CODIGO_MOVIMIENTO,A.CODIGO_MONEDA,A.CODIGO_TIPO_CLI,A.CODIGO_PRODUCTO,A.CODIGO_TRANSACCION,A.CODIGO_CONCEPTO,
         (SELECT descripcion
           FROM CONF_CODIGO_CONCEPTOS_TRAN_TN
           WHERE     codigo_producto = A.CODIGO_PRODUCTO
                AND codigo_moneda = A.CODIGO_MONEDA
                AND codigo_tipo_cli = 1
                AND codigo_act_financiera = 1
                AND codigo_transaccion = A.CODIGO_TRANSACCION
                AND codigo_concepto=A.CODIGO_CONCEPTO
                AND codigo_empresa = A.CODIGO_EMPRESA) DESC_CONCEPTO_TN,
             A.CUEN_NUMERO_CUENTA,
             C.CUEN_NOMBRE,CASE WHEN SING_TIPOPERSONA = 1 THEN B.MCLI_NOMBRES|| ' '||B.MCLI_APELLIDO_PAT|| ' '||B.MCLI_APELLIDO_MAT 
             ELSE B.MCLI_RAZON_SOCIAL END NOMBRES_SOCIO,C.CUEN_SALDO_DISP,C.CUEN_SALDO_TOTAL,B.CODIGO_SOCIO,B.MCLI_NUMERO_ID,
             A.CUEN_NUMERO_LIBRETA,A.MOVI_NUMERO_COMPROB,A.MOVI_TOTAL_EFEC,A.MOVI_TOTAL_CHEQ,A.MOVI_OBSERVAC,A.MOVI_TOTAL_TRANSA,
             (select cue_codigo from CAPTA_TRANSACCIONES_BANCOS where codigo_movimiento = a.codigo_movimiento and codigo_empresa = a.codigo_empresa) cue_codigo_banco,
             A.MOVI_FECHA_TRANSA,A.CODIGO_USUARIO,
             (SELECT count(*) FROM SUM_ASIGNACION_SOCIOS_CAB
              where codigo_movimiento=Pn_NumeroTrx) existe_semilla
      FROM CAPTA_TRANSACCIONES_TN A,SOCIOS B, CAPTA_CUENTAS_SOCIOS C
      WHERE B.CODIGO_EMPRESA = C.CODIGO_EMPRESA
      AND B.CODIGO_SOCIO = C.CODIGO_SOCIO
      AND A.CODIGO_EMPRESA = C.CODIGO_EMPRESA
      AND A.CODIGO_TIPO_CLI = C.CODIGO_TIPO_CLI
      AND A.CODIGO_ACT_FINANCIERA = C.CODIGO_ACT_FINANCIERA
      AND A.CODIGO_MONEDA = C.CODIGO_MONEDA
      AND A.CODIGO_PRODUCTO = C.CODIGO_PRODUCTO
      AND A.CUEN_NUMERO_CUENTA = C.CUEN_NUMERO_CUENTA
      AND A.CODIGO_PRODUCTO=Pn_Codigo_Producto
      AND A.CUEN_NUMERO_CUENTA=Pn_Cuen_Numero_cuenta
      AND A.CODIGO_MOVIMIENTO=Pn_NumeroTrx
      AND A.CODIGO_ACT_FINANCIERA=1
      AND A.CODIGO_TIPO_CLI=1
      AND A.CODIGO_MONEDA=Pn_Codigo_Moneda
      AND A.CODIGO_EMPRESA=Pn_Codigo_Empresa;*/
      SELECT a.codigo_movimiento, 
             a.codigo_moneda, 
             a.codigo_tipo_cli, 
             a.codigo_producto, 
             a.codigo_transaccion, 
             a.codigo_concepto,
           
           ( select descripcion
             from conf_codigo_conceptos_tran_tn
             where codigo_producto     = a.codigo_producto
             and codigo_moneda         = a.codigo_moneda
             and codigo_tipo_cli       = 1
             and codigo_act_financiera = 1
             and codigo_transaccion    = a.codigo_transaccion
             and codigo_concepto       = a.codigo_concepto
             and codigo_empresa        = a.codigo_empresa
           ) as desc_concepto_tn,
           
             a.cuen_numero_cuenta,
             c.cuen_nombre,
             case when p.codigo_tipo_persona = 1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
             else op.razon_social 
             end nombres_socio, 
             
             c.cuen_saldo_disp, 
             c.cuen_saldo_total,
             p.codigo_persona        as codigo_socio,
             p.numero_identificacion as mcli_numero_id,
             a.cuen_numero_libreta, 
             a.movi_numero_comprob, 
             a.movi_total_efec, 
             a.movi_total_cheq, 
             a.movi_observac, 
             a.movi_total_transa,
           
           ( select cue_codigo 
             from capta_transacciones_bancos 
             where codigo_movimiento = a.codigo_movimiento 
             and codigo_empresa = a.codigo_empresa
           ) as cue_codigo_banco,
             
             a.movi_fecha_transa, 
             a.codigo_usuario,
             
           ( select count(*) 
             from sum_asignacion_socios_cab
             where codigo_movimiento = pn_numerotrx 
           ) as existe_semilla,
           
           (select codigo_reg_bill_ad 
           from CAPTA_REGISTRO_BILLETES_AD
           where codigo_movimiento = a.codigo_movimiento) codigo_reg_bill_ad,
           
          spi.codigo_institucion_financiera ,
          spi.cta_beneficiario_ordenante,
          spi.nombre_beneficiario_ordenante,
          spi.tipo_institucion_financiera
      
      FROM  capta_cuentas_socios c 
            inner join VIMACOOP.pers_personas p on c.codigo_socio = p.codigo_persona 
            left join capta_transacciones_tn a on c.cuen_numero_cuenta = a.cuen_numero_cuenta
            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio
            left join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona = c.codigo_socio 
            left join CAPTA_TRANSA_SPI_SPL spi on spi.codigo_movimiento = a.codigo_movimiento
      WHERE a.codigo_tipo_cli     = c.codigo_tipo_cli
      AND a.codigo_producto       = pn_codigo_producto
      AND a.cuen_numero_cuenta    = pn_cuen_numero_cuenta
      AND a.codigo_movimiento     = pn_numerotrx
      AND a.codigo_act_financiera = 1
      AND a.codigo_tipo_cli       = 1
      AND a.codigo_moneda         = pn_codigo_moneda
      AND a.codigo_empresa        = pn_codigo_empresa;    
      
      ----OBTIENE LAS SERIES DE LOS BILLETES DE 100------------------------------------
      OPEN C_BILLETES_100 FOR
      select * 
      from CAPTA_TRANSA_SERIES_BILLETES
      where codigo_movimiento=Pn_NumeroTrx;

      ----OBTIENE EL DESGLOSE DE MONEDA------------------------------------
      OPEN C_DESGLOSE_MONEDA FOR
      SELECT * 
      FROM CAPTA_TRANSA_DESGLOSE_EFEC_TN
      where codigo_movimiento=Pn_NumeroTrx;

      ----OBTIENE EL DESGLOSE DE MONEDA------------------------------------
      OPEN C_DATOS_ADIC FOR
      SELECT * 
      FROM CAPTA_TRANSA_DATOS_ADIC
      where codigo_movimiento=Pn_NumeroTrx;


      ----OBTIENE LOS CHEQUES -----------------------------------
      OPEN C_DESGLOSE_CHEQUES FOR
      SELECT * 
      FROM CAPTA_TRANSA_DESGLOSE_CH_TN
      WHERE CODIGO_MOVIMIENTO=Pn_NumeroTrx;
                
  END P_BUSCA_TRANSACCIONES_TN;
  --===============================================================
  --===============================================================

   PROCEDURE P_TRANSACCIONES_OT (Pn_Codigo_Usuario    IN     NUMBER,
                                 Pn_Codigo_moneda     IN     NUMBER,
                                 Pn_Codigo_Empresa    IN     NUMBER,
                                 C_TRANSACCIONES_OT      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_TRANSACCIONES_OT FOR
         SELECT descripcion, CODIGO_OT_TRANSACCION
           FROM CONF_TRANSACCIONES_OT
          WHERE     codigo_moneda = Pn_Codigo_moneda
                AND codigo_ot_transaccion IN
                       (SELECT codigo_ot_transaccion
                          FROM ca_usu_transa_conceptos_ot
                         WHERE     codigo_usuario = Pn_Codigo_Usuario
                               AND codigo_moneda = Pn_Codigo_moneda
                               AND codigo_empresa = Pn_Codigo_Empresa);
   END P_TRANSACCIONES_OT;

   --===============================================================
   --===============================================================

   PROCEDURE P_CONCEPTOS_TRANSACCION_OT (
      Pn_Codigo_Usuario          IN     NUMBER,
      Pn_Codigo_moneda           IN     NUMBER,
      Pn_codigo_ot_transaccion   IN     NUMBER,
      Pn_Codigo_Empresa          IN     NUMBER,
      c_conceptos_ot                OUT ref_cursor)
   IS
   BEGIN
      OPEN c_conceptos_ot FOR
         SELECT descripcion, codigo_concepto_ot
           FROM CONF_CODIGO_CONCEPTOS_TRAN_OT
          WHERE     codigo_moneda = Pn_Codigo_moneda
                AND codigo_ot_transaccion = Pn_codigo_ot_transaccion
                AND codigo_empresa = Pn_Codigo_Empresa
                AND visualiza = 'S'
                AND codigo_concepto_ot IN
                       (SELECT codigo_concepto_ot
                          FROM ca_usu_transa_conceptos_ot
                         WHERE     codigo_ot_transaccion =
                                      Pn_codigo_ot_transaccion
                               AND codigo_usuario = Pn_Codigo_Usuario
                               AND codigo_empresa = Pn_Codigo_Empresa);
   END P_CONCEPTOS_TRANSACCION_OT;

   --===============================================================
   --===============================================================

   PROCEDURE P_LISTA_CONCEPTOS_OT (Pn_Codigo_moneda           IN     NUMBER,
                                   Pn_codigo_ot_transaccion   IN     NUMBER,
                                   Pn_Codigo_Empresa          IN     NUMBER,
                                   c_conceptos_ot             OUT ref_cursor)
   IS
   BEGIN
      OPEN c_conceptos_ot FOR
         SELECT descripcion, codigo_concepto_ot
           FROM CONF_CODIGO_CONCEPTOS_TRAN_OT
          WHERE     codigo_moneda = Pn_Codigo_moneda
                AND codigo_ot_transaccion = Pn_codigo_ot_transaccion
                AND codigo_empresa = Pn_Codigo_Empresa
                AND visualiza = 'S';
   END P_LISTA_CONCEPTOS_OT;


   --===============================================================
   --===============================================================

   PROCEDURE P_VALIDA_APERTURA_CAJA_OT (Pn_Codigo_Empresa    IN     NUMBER,
                                        Pn_Codigo_Sucursal   IN     NUMBER,
                                        Pn_Codigo_Agencia    IN     NUMBER,
                                        Pn_Codigo_moneda     IN     NUMBER,
                                        Pn_Codigo_Usuario    IN     NUMBER,
                                        Pv_Error                OUT VARCHAR2)
   IS
      Lv_Estado   VARCHAR2 (1);
   BEGIN
      BEGIN
         SELECT estado
           INTO Lv_Estado
           FROM CAJA_APERTURA_CAJA
          WHERE     codigo_usuario = Pn_Codigo_Usuario
                AND fecha = TRUNC (SYSDATE)
                AND codigo_moneda = Pn_Codigo_moneda
                AND codigo_empresa = Pn_Codigo_Empresa
                AND codigo_sucursal = Pn_codigo_sucursal
                AND codigo_agencia = Pn_codigo_agencia
                AND estado = 'A';
      EXCEPTION
         WHEN NO_DATA_FOUND
         THEN
            Pv_Error := 'Atencion. Caja no aperturada ...';
            RETURN;
      END;

      Pv_Error := NULL;
   END P_VALIDA_APERTURA_CAJA_OT;

   --===============================================================
   --===============================================================

   PROCEDURE P_CONFIGURA_TRANSACCION_OT (
      Pn_Codigo_Empresa            IN     NUMBER,
      Pn_Codigo_moneda             IN     NUMBER,
      Pn_codigo_ot_transaccion     IN     NUMBER,
      Pn_Codigo_Concepto_ot        IN     NUMBER,
      C_CONFIGURA_TRANSACCION_OT      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_CONFIGURA_TRANSACCION_OT FOR
         SELECT CODIGO_CAMPO,
                NOMBRE_CAMPO,
                TIENE_DESGLOSE DESGLOSE,
                ID_TRANSA
           FROM CONF_CAMPOS_PANTALLA_OT A, CONF_CODIGO_CONCEPTOS_TRAN_OT B
          WHERE     A.CODIGO_EMPRESA = B.CODIGO_EMPRESA
                AND A.CODIGO_MONEDA = B.CODIGO_MONEDA
                AND A.CODIGO_OT_TRANSACCION = B.CODIGO_OT_TRANSACCION
                AND A.CODIGO_CONCEPTO_OT = B.CODIGO_CONCEPTO_OT
                AND A.CODIGO_OT_TRANSACCION = Pn_codigo_ot_transaccion
                AND A.CODIGO_CONCEPTO_OT = Pn_Codigo_Concepto_ot
                AND A.CODIGO_MONEDA = Pn_Codigo_moneda
                AND A.CODIGO_EMPRESA = Pn_Codigo_Empresa;
   END P_CONFIGURA_TRANSACCION_OT;

   --===============================================================
   --===============================================================

   PROCEDURE P_COMPLETA_DESGLOSE_EFECT_OT (
      Pn_Codigo_Empresa    IN     NUMBER,
      Pn_Codigo_moneda     IN     NUMBER,
      Pn_codigo_Desglose   IN     NUMBER,
      Pn_Cantidad          IN     NUMBER,
      Pn_NumeroTrx         IN     NUMBER,
      Pv_Error                OUT VARCHAR2)
   IS
   BEGIN
      Pv_Error := NULL;

      BEGIN
         INSERT INTO CAPTA_TRANSA_DESGLOSE_EFEC_OT
              VALUES (Pn_Codigo_moneda,
                      Pn_NumeroTrx,
                      Pn_codigo_Desglose,
                      NVL (Pn_Cantidad, 0),
                      Pn_Codigo_Empresa);
      EXCEPTION
         WHEN OTHERS
         THEN
            Pv_Error :=
               'Error al insertar el desglose de Efectivo.. ' || (SQLERRM);
      END;
   END P_COMPLETA_DESGLOSE_EFECT_OT;

   --===============================================================
   --===============================================================

   PROCEDURE P_COMPLETA_DESGLOSE_CHEQUES_OT (
      Pn_Codigo_Empresa         IN     NUMBER,
      Pn_Codigo_moneda          IN     NUMBER,
      Pn_codigo_sucursal        IN     NUMBER,
      Pn_codigo_Agencia         IN     NUMBER,
      Pn_Codigo_Banco           IN     NUMBER,
      Pn_Codigo_Efectiviza      IN     NUMBER,
      Pv_Numero_Cheque          IN     VARCHAR2,
      Pv_Numero_Cuenta_Cheque   IN     VARCHAR2,
      Pn_ValorCheque            IN     NUMBER,
      Pn_NumeroTrx              IN     NUMBER,
      Pv_Error                     OUT VARCHAR2)
   IS
      ln_numero_cheques   NUMBER := 0;
      Ln_MaxCheque        NUMBER := 0;
   BEGIN
      Pv_Error := NULL;

      SELECT COUNT (numero_cuenta)
        INTO ln_numero_cheques
        FROM CAPTA_TRANSA_DESGLOSE_CH_OT
       WHERE     tipo_tran = 'T'
             AND codigo_banco = Pn_Codigo_Banco
             AND numero_cuenta = Pv_Numero_Cuenta_Cheque
             AND numero_cheque = Pv_Numero_Cheque;

      IF NVL (ln_numero_cheques, 0) = 0
      THEN
         -- Saca el el numero que corresponde de secuencia de cheques.
         BEGIN
            SELECT s_nro_cheque_ot.NEXTVAL INTO Ln_MaxCheque FROM sys.DUAL;
         EXCEPTION
            WHEN OTHERS
            THEN
               Pv_Error := 'Error en la secuencia de Cheques.. ' || (SQLERRM);
         END;

         BEGIN
            INSERT INTO CAPTA_TRANSA_DESGLOSE_CH_OT
                 VALUES (Pn_Codigo_moneda,
                         Pn_NumeroTrx,
                         Pn_Codigo_Banco,
                         Pv_Numero_Cuenta_Cheque,
                         Pv_Numero_Cheque,
                         Pn_ValorCheque,
                         'P',
                         Pn_Codigo_Efectiviza,
                         Pn_Codigo_Empresa,
                         Pn_codigo_sucursal,
                         Pn_codigo_Agencia,
                         'T',
                         'N',
                         'N',
                         NULL,
                         NULL,
                         Ln_MaxCheque);
         EXCEPTION
            WHEN OTHERS
            THEN
               Pv_Error :=
                     'Error al insertar en el desglose de Cheques.. '
                  || (SQLERRM);
         END;
      ELSE                                             -- numero de cheques >0
         Pv_Error :=
            (   'Ya existe el cheque grabado.. Cta. #: '
             || Pv_Numero_Cuenta_Cheque
             || ' Cheque #: '
             || Pv_Numero_Cheque);
      END IF;                                         -- numero de cheques > 0
   END P_COMPLETA_DESGLOSE_CHEQUES_OT;

   --===============================================================
   --===============================================================

   PROCEDURE P_SUCURSALES (Pn_Codigo_Empresa   IN     NUMBER,
                           C_SUCURSALES           OUT ref_cursor)
   IS
   BEGIN
      OPEN C_SUCURSALES FOR
           SELECT CODIGO_SUCURSAL, CODIGO_SUCURSAL || ' - ' || DESCRIPCION
             FROM SIFV_SUCURSALES
            WHERE CODIGO_EMPRESA = Pn_Codigo_Empresa
         ORDER BY CODIGO_SUCURSAL;
   END P_SUCURSALES;

   --===============================================================
   --===============================================================
   PROCEDURE P_GRABA_TRANSACCION_OT ( Pn_Codigo_Empresa          IN     NUMBER,
                                      Pn_Codigo_moneda           IN     NUMBER,
                                      Pn_codigo_sucursal         IN     NUMBER,
                                      Pn_codigo_Agencia          IN     NUMBER,
                                      Pn_Codigo_Ot_Transaccion   IN     NUMBER,
                                      Pn_Codigo_Concepto_ot      IN     NUMBER,
                                      Pv_Cuenta_Bancos           IN     VARCHAR2,
                                      Pv_Numero_Comprobante      IN     VARCHAR2,
                                      Pn_ValorEfectivo           IN     NUMBER,
                                      Pn_ValorCheque             IN     NUMBER,
                                      Pv_Observaciones           IN     VARCHAR2,
                                      Pv_Maquina                 IN     VARCHAR2,
                                      Pn_Codigo_Usuario          IN     NUMBER,
                                      Pn_sucursal_destino        IN     NUMBER,
                                      Pv_ced_realiza_transa      IN     VARCHAR2,
                                      Pv_nomb_realiza_transa     IN     VARCHAR2,
                                      Pd_fecha_transaccion       OUT    date,
                                      Pn_NumeroTrx               OUT NUMBER,
                                      Pv_Error                   OUT VARCHAR2,
                                      Pn_NumeroTransac           in number default 0)
   IS
      Lv_CodigoError   VARCHAR2 (200) := NULL;
      Ln_NumeroTrx     NUMBER;
   BEGIN
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'C3_F_CAJ03_OT', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
          
      IF Pv_Numero_Comprobante IS NULL or Pv_Numero_Comprobante=' ' 
      THEN
         Pv_Error := 'Por favor ingrese el numero de comprobante...';
         RETURN;
      END IF;
      
      IF nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0) <= 0 
      THEN
         Pv_Error := 'El valor ingresado tiene que ser mayor a cero';
         RETURN;
      END IF;

      Lv_CodigoError := Pv_Cuenta_Bancos;
      PK_GENERA_MOVIMIENTOS.P_TRANSACCION_OT (Pn_Codigo_Empresa,
                                              Pn_Codigo_moneda,
                                              Pn_Codigo_Concepto_ot,
                                              Pn_Codigo_Ot_Transaccion,
                                              Pv_Numero_Comprobante,
                                              SYSDATE,
                                              Pn_ValorEfectivo,
                                              Pn_ValorCheque,
                                              Pv_Observaciones,
                                              NULL,
                                              NULL,
                                              Pn_codigo_sucursal,
                                              Pn_codigo_Agencia,
                                              Pv_Maquina,
                                              Pn_Codigo_Usuario,
                                              Pn_sucursal_destino,
                                              Ln_NumeroTrx,
                                              Lv_CodigoError,
                                              Pn_NumeroTransac);

      IF Lv_CodigoError IS NOT NULL
      THEN
         Pv_Error := Lv_CodigoError;
         RETURN;
      END IF;
      
      begin 
            INSERT INTO CAPTA_TRANSA_DATOS_ADIC_OT VALUES
            (
            Ln_NumeroTrx, --CODIGO_MOVIMIENTO     NUMBER(15) not null,
            Pn_Codigo_Ot_Transaccion, --    NUMBER(4) not null,
            Pn_Codigo_Concepto_ot, --CODIGO_CONCEPTO       NUMBER(4) not null,
            0, --CODIGO_PRODUCTO       NUMBER(4) not null,
            Pn_Codigo_Empresa, --CODIGO_EMPRESA        NUMBER(4) not null,
            Pv_ced_realiza_transa, -- CEDULA_REALIZA_TRANSA VARCHAR2(13) not null,
            Pv_nomb_realiza_transa -- NOMBRE_REALIZA_TRANSA VARCHAR2(60)
            
            );
      exception when others then 
            Pv_Error:='-P_GRABA_TRANSACCION_TN.P_GRABA_TRANSACCION_TN- Error al tratar de guardar datos en CAPTA_TRANSA_DATOS_ADIC_OT. ' 
            || sqlerrm;
            return;
      end;
      
      
      
      Pd_fecha_transaccion:=sysdate;
      Pn_NumeroTrx := Ln_NumeroTrx;
   END P_GRABA_TRANSACCION_OT;

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_TRANSACCIONES_OT( Pn_Codigo_Empresa        in number,
                                      Pn_Codigo_Moneda         in number,
                                      Pd_fecha_Inicial         in date,
                                      Pd_fecha_Final           in date,
                                      Pn_codigo_sucursal       IN NUMBER,
                                      Pn_codigo_usuario        in number,
                                      C_LISTA_TRANSACCIONES_OT out ref_cursor)
  IS
  BEGIN
    OPEN C_LISTA_TRANSACCIONES_OT FOR
      SELECT CODIGO_MOVIMIENTO_OT,MOVI_NUMERO_COMPROB,
            (SELECT DESCRIPCION FROM CONF_CODIGO_CONCEPTOS_TRAN_OT 
             WHERE CODIGO_EMPRESA=A.CODIGO_EMPRESA AND CODIGO_MONEDA=A.CODIGO_MONEDA AND CODIGO_OT_TRANSACCION=A.CODIGO_OT_TRANSACCION AND CODIGO_CONCEPTO_OT=A.CODIGO_CONCEPTO_OT ) NOMBRE_CONCEPTO,
             MOVI_TOTAL_TRANSA,MOVI_FECHA_SISTEMA FROM CAPTA_TRANSACCIONES_OT A
      WHERE TRUNC(MOVI_FECHA_TRANSA)>=TRUNC(Pd_fecha_Inicial)
      AND TRUNC(MOVI_FECHA_TRANSA)<=TRUNC(Pd_fecha_Final)
      AND CODIGO_MONEDA=Pn_Codigo_Moneda
      AND CODIGO_EMPRESA=Pn_Codigo_Empresa
      and CODIGO_SUCURSAL= Pn_codigo_sucursal
      and codigo_usuario = Pn_codigo_usuario
      ORDER BY CODIGO_MOVIMIENTO_OT;
  END P_LISTA_TRANSACCIONES_OT;                                      

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_TRANSACCIONES_OT (Pn_Codigo_empresa        in number,
                                      Pn_Codigo_Moneda         in number,
                                      Pn_NumeroTrx             in number,
                                      C_TRANSACCION_OT         out ref_cursor,
                                      C_BILLETES_100           out ref_cursor,
                                      C_DATOS_ADIC             out ref_cursor,
                                      C_DESGLOSE_MONEDA        out ref_cursor,
                                      C_DESGLOSE_CHEQUES       out ref_cursor)

  IS
  BEGIN
    OPEN C_TRANSACCION_OT FOR
      SELECT A.MOVI_FECHA_SISTEMA,A.CODIGO_MOVIMIENTO_OT,A.MOVI_NUMERO_COMPROB,A.CODIGO_MONEDA,A.CODIGO_OT_TRANSACCION,A.CODIGO_CONCEPTO_OT,
      A.MOVI_TOTAL_EFEC,A.MOVI_TOTAL_CHEQ,A.MOVI_OBSERVAC,A.MOVI_TOTAL_TRANSA,A.CODIGO_SUCURSAL_DESTINO,
      (select cue_codigo from CAPTA_TRANSACCIONES_BANCOS where codigo_movimiento = a.codigo_movimiento_ot and codigo_empresa = a.codigo_empresa) cue_codigo_banco,
      NUMERO_TRANSAC,
      (SELECT TIENE_DESGLOSE
      FROM CONF_CAMPOS_PANTALLA_OT OT, 
          CONF_CODIGO_CONCEPTOS_TRAN_OT B
      WHERE OT.CODIGO_EMPRESA = B.CODIGO_EMPRESA
      AND OT.CODIGO_MONEDA = B.CODIGO_MONEDA
      AND OT.CODIGO_OT_TRANSACCION = B.CODIGO_OT_TRANSACCION
      AND OT.CODIGO_CONCEPTO_OT = B.CODIGO_CONCEPTO_OT
      AND OT.CODIGO_OT_TRANSACCION = A.CODIGO_OT_TRANSACCION
      AND OT.CODIGO_CONCEPTO_OT = A.CODIGO_CONCEPTO_OT
      AND OT.CODIGO_MONEDA = 1
      AND OT.CODIGO_EMPRESA = 1
      AND OT.CODIGO_CAMPO = 4) TIENE_DESGLOSE
      FROM CAPTA_TRANSACCIONES_OT A
      WHERE A.CODIGO_MOVIMIENTO_OT=Pn_NumeroTrx
      AND A.CODIGO_MONEDA=Pn_Codigo_Moneda
      AND A.CODIGO_EMPRESA=Pn_Codigo_empresa;
      ----OBTIENE LAS SERIES DE LOS BILLETES DE 100------------------------------------
      OPEN C_BILLETES_100 FOR
      select * 
      from CAPTA_TRANSA_SERIES_BILL_OT
      where CODIGO_MOVIMIENTO_OT=Pn_NumeroTrx;

      ----OBTIENE EL DESGLOSE DE MONEDA------------------------------------
      OPEN C_DESGLOSE_MONEDA FOR
      SELECT * 
      FROM CAPTA_TRANSA_DESGLOSE_EFEC_OT
      where CODIGO_MOVIMIENTO_OT=Pn_NumeroTrx;

      ----OBTIENE EL DESGLOSE DE MONEDA------------------------------------
      OPEN C_DATOS_ADIC FOR
      SELECT * 
      FROM CAPTA_TRANSA_DATOS_ADIC_OT
      where CODIGO_MOVIMIENTO_OT=Pn_NumeroTrx;


      ----OBTIENE LOS CHEQUES -----------------------------------
      OPEN C_DESGLOSE_CHEQUES FOR
      SELECT * 
      FROM CAPTA_TRANSA_DESGLOSE_CH_OT
      WHERE CODIGO_MOVIMIENTO_OT=Pn_NumeroTrx;
      
  END P_BUSCA_TRANSACCIONES_OT;

   --===============================================================
   --===============================================================
   --TRANSFERENCIAS ENTRE CUENTAS
   --===============================================================

   PROCEDURE P_PRODUCTOS_ORIGEN (Pn_Codigo_moneda     IN     NUMBER,
                                 Pn_Tipo_cliente      IN     NUMBER,
                                 Pn_Codigo_Empresa    IN     NUMBER,
                                 C_PRODUCTOS_ORIGEN      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_PRODUCTOS_ORIGEN FOR
           SELECT descripcion, codigo_producto
             FROM CONF_PRODUCTOS
            WHERE     codigo_empresa = Pn_Codigo_Empresa
                  AND codigo_moneda = Pn_Codigo_moneda
                  AND codigo_act_financiera = 1
                  AND codigo_producto IN
                         (SELECT CODIGO_PRODUCTO
                            FROM CONF_PARAM_TRANSFER
                           WHERE     cpt_tipo = 'E'
                                 AND codigo_empresa = Pn_Codigo_Empresa
                                 AND codigo_moneda = Pn_Codigo_moneda
                                 AND codigo_act_financiera = 1
                                 AND codigo_tipo_cli = Pn_Tipo_cliente)
         ORDER BY codigo_producto;
   END P_PRODUCTOS_ORIGEN;

   --===============================================================
   --===============================================================
   PROCEDURE P_PRODUCTOS_DESTINO (Pn_Codigo_moneda      IN     NUMBER,
                                  Pn_Tipo_cliente       IN     NUMBER,
                                  Pn_Codigo_Empresa     IN     NUMBER,
                                  C_PRODUCTOS_DESTINO      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_PRODUCTOS_DESTINO FOR
           SELECT descripcion, codigo_producto
             FROM CONF_PRODUCTOS
            WHERE     codigo_empresa = Pn_Codigo_Empresa
                  AND codigo_moneda = Pn_Codigo_moneda
                  AND codigo_act_financiera = 1
                  AND codigo_producto IN
                         (SELECT CODIGO_PRODUCTO
                            FROM CONF_PARAM_TRANSFER
                           WHERE     cpt_tipo = 'I'
                                 AND codigo_empresa = Pn_Codigo_Empresa
                                 AND codigo_moneda = Pn_Codigo_moneda
                                 AND codigo_act_financiera = 1
                                 AND codigo_tipo_cli = Pn_Tipo_cliente)
         ORDER BY codigo_producto;
   END P_PRODUCTOS_DESTINO;

   --===============================================================
   --===============================================================
   PROCEDURE P_TRANSACCIONES_ORIGEN (
      Pn_Codigo_Empresa        IN     NUMBER,
      Pn_Codigo_moneda         IN     NUMBER,
      Pn_Tipo_cliente          IN     NUMBER,
      Pn_Codigo_producto       IN     NUMBER,
      C_TRANSACCIONES_ORIGEN      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_TRANSACCIONES_ORIGEN FOR
           SELECT descripcion, codigo_transaccion
             FROM CONF_TRANSACCIONES_TN
            WHERE     codigo_producto = Pn_Codigo_producto
                  AND codigo_moneda = Pn_Codigo_moneda
                  AND codigo_tipo_cli = Pn_Tipo_cliente
                  AND codigo_act_financiera = 1
                  AND codigo_empresa = Pn_Codigo_Empresa
                  AND codigo_transaccion IN
                         (SELECT CODIGO_TRANSACCION
                            FROM CONF_PARAM_TRANSFER
                           WHERE     cpt_tipo = 'E'
                                 AND codigo_empresa = Pn_Codigo_Empresa
                                 AND codigo_moneda = Pn_Codigo_moneda
                                 AND codigo_act_financiera = 1
                                 AND codigo_tipo_cli = Pn_Tipo_cliente
                                 AND codigo_producto = Pn_Codigo_producto)
         ORDER BY codigo_transaccion;
   END P_TRANSACCIONES_ORIGEN;

   --===============================================================
   --===============================================================
   PROCEDURE P_TRANSACCIONES_DESTINO (
      Pn_Codigo_Empresa         IN     NUMBER,
      Pn_Codigo_moneda          IN     NUMBER,
      Pn_Tipo_cliente           IN     NUMBER,
      Pn_Codigo_producto        IN     NUMBER,
      C_TRANSACCIONES_DESTINO      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_TRANSACCIONES_DESTINO FOR
           SELECT descripcion, codigo_transaccion
             FROM CONF_TRANSACCIONES_TN
            WHERE     codigo_producto = Pn_Codigo_producto
                  AND codigo_moneda = Pn_Codigo_moneda
                  AND codigo_tipo_cli = Pn_Tipo_cliente
                  AND codigo_act_financiera = 1
                  AND codigo_empresa = Pn_Codigo_Empresa
                  AND codigo_transaccion IN
                         (SELECT CODIGO_TRANSACCION
                            FROM CONF_PARAM_TRANSFER
                           WHERE     cpt_tipo = 'I'
                                 AND codigo_empresa = Pn_Codigo_Empresa
                                 AND codigo_moneda = Pn_Codigo_moneda
                                 AND codigo_act_financiera = 1
                                 AND codigo_tipo_cli = Pn_Tipo_cliente
                                 AND codigo_producto = Pn_Codigo_producto)
         ORDER BY codigo_transaccion;
   END P_TRANSACCIONES_DESTINO;

   --===============================================================
   --===============================================================
   PROCEDURE P_CONCEPTOS_TRANSACCION_ORIGEN (
      Pn_Codigo_Empresa       IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_Tipo_cliente         IN     NUMBER,
      Pn_Codigo_producto      IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      C_CONCEPTOS_ORIGEN         OUT ref_cursor)
   IS
   BEGIN
      OPEN C_CONCEPTOS_ORIGEN FOR
           SELECT descripcion, codigo_concepto
             FROM CONF_CODIGO_CONCEPTOS_TRAN_TN
            WHERE     codigo_empresa = Pn_Codigo_Empresa
                  AND codigo_moneda = Pn_Codigo_moneda
                  AND codigo_tipo_cli = Pn_Tipo_cliente
                  AND codigo_act_financiera = 1
                  AND codigo_producto = Pn_Codigo_producto
                  AND codigo_transaccion = Pn_Codigo_Transaccion
                  AND codigo_concepto IN
                         (SELECT CODIGO_CONCEPTO
                            FROM CONF_PARAM_TRANSFER
                           WHERE     cpt_tipo = 'E'
                                 AND codigo_empresa = Pn_Codigo_Empresa
                                 AND codigo_moneda = Pn_Codigo_moneda
                                 AND codigo_act_financiera = 1
                                 AND codigo_tipo_cli = Pn_Tipo_cliente
                                 AND codigo_producto = Pn_Codigo_producto
                                 AND codigo_transaccion = Pn_Codigo_Transaccion)
         ORDER BY CODIGO_CONCEPTO;
   END P_CONCEPTOS_TRANSACCION_ORIGEN;

   --===============================================================
   --===============================================================
   PROCEDURE P_CONCEPTOS_TRANSACCION_DEST (
      Pn_Codigo_Empresa       IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_Tipo_cliente         IN     NUMBER,
      Pn_Codigo_producto      IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      C_CONCEPTOS_DESTINO        OUT ref_cursor)
   IS
   BEGIN
      OPEN C_CONCEPTOS_DESTINO FOR
           SELECT descripcion, codigo_concepto
             FROM CONF_CODIGO_CONCEPTOS_TRAN_TN
            WHERE     codigo_empresa = Pn_Codigo_Empresa
                  AND codigo_moneda = Pn_Codigo_moneda
                  AND codigo_tipo_cli = Pn_Tipo_cliente
                  AND codigo_act_financiera = 1
                  AND codigo_producto = Pn_Codigo_producto
                  AND codigo_transaccion = Pn_Codigo_Transaccion
                  AND codigo_concepto IN
                         (SELECT CODIGO_CONCEPTO
                            FROM CONF_PARAM_TRANSFER
                           WHERE     cpt_tipo = 'I'
                                 AND codigo_empresa = Pn_Codigo_Empresa
                                 AND codigo_moneda = Pn_Codigo_moneda
                                 AND codigo_act_financiera = 1
                                 AND codigo_tipo_cli = Pn_Tipo_cliente
                                 AND codigo_producto = Pn_Codigo_producto
                                 AND codigo_transaccion = Pn_Codigo_Transaccion)
         ORDER BY CODIGO_CONCEPTO;
   END P_CONCEPTOS_TRANSACCION_DEST;

   --===============================================================
   --===============================================================
   PROCEDURE P_GRABAR_TRANSFERENCIA ( Pn_Codigo_Empresa               IN     NUMBER,
                                      Pn_Codigo_moneda                IN     NUMBER,
                                      Pn_Tipo_cliente                 IN     NUMBER,
                                      Pn_codigo_sucursal              IN     NUMBER,
                                      Pn_codigo_Agencia               IN     NUMBER,
                                      Pn_Codigo_Producto_Origen       IN     NUMBER,
                                      Pn_Codigo_Transaccion_Origen    IN     NUMBER,
                                      Pn_Codigo_Concepto_Origen       IN     NUMBER,
                                      Pn_Cuen_Numero_Cuenta_Origen    IN     NUMBER,
                                      Pn_Cuen_Numero_Libreta_Origen   IN     VARCHAR2,
                                      Pn_Codigo_Producto_Dest         IN     NUMBER,
                                      Pn_Codigo_Transaccion_Dest      IN     NUMBER,
                                      Pn_Codigo_Concepto_Dest         IN     NUMBER,
                                      Pn_Cuen_Numero_Cuenta_Dest      IN     NUMBER,
                                      Pn_Cuen_Numero_Libreta_Dest     IN     VARCHAR2,
                                      Pv_Identificacion_Origen        IN     VARCHAR2,
                                      Pv_Identificacion_dest          IN     VARCHAR2,
                                      Pv_Numero_Comprobante           IN     VARCHAR2,
                                      Pn_Valor_Transferido            IN     NUMBER,
                                      Pv_Observaciones                IN     VARCHAR2,
                                      Pv_Host                         IN     VARCHAR2,
                                      Pn_Codigo_Usuario               IN     NUMBER,
                                      Pn_NumeroTrx_Origen             OUT NUMBER,
                                      Pn_NumeroTrx_Destino            OUT NUMBER,
                                      Pn_Numero_Transferencia         OUT NUMBER,
                                      Pv_Error                        OUT VARCHAR2,
                                      Pv_licitud                      OUT    VARCHAR2)
   IS
      Ln_cod_suc_socio_Origen   NUMBER := 0;
      Ln_cod_suc_socio_Dest     NUMBER := 0;
      Lv_CodigoError            VARCHAR2 (32000);
      lv_cedula_usuario        varchar2(13):=null;
      Ln_cod_socio_Origen      NUMBER := 0;
      Ln_cod_socio_Destino     NUMBER := 0;
      
   BEGIN
     --Valida permisos
     p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                'C26_TRANF_ENTRE_CUENTAS', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;
     --fin validacion permisos
          
     IF Pn_Cuen_Numero_Cuenta_Origen IS NULL
     THEN
        Pv_Error := 'Por favor ingrese la cuenta del socio Origen...';
       RETURN;
     END IF;

      IF Pn_Cuen_Numero_Cuenta_Dest IS NULL
      THEN
         Pv_Error := 'Por favor ingrese la cuenta del socio Destino...';
         RETURN;
      END IF;

      IF Pv_Numero_Comprobante IS NULL
      THEN
         Pv_Error :=
            'Por favor ingrese el numero de comprobante o de la papeleta...';
         RETURN;
      END IF;

      IF NVL (Pn_Valor_Transferido, 0) <= 0
      THEN
         Pv_Error :=
            'Por favor ingrese un valor valido para efectuar la transaccion...';
         RETURN;
      END IF;

      -- VALIDA QUE NO PUEDA REALIZAR EL USUARIO TRANSACCIONES DE SU CUENTA
      SELECT TRIM(USU_CEDULA) 
      into
      Lv_cedula_usuario
      FROM SIFV_USUARIOS_SISTEMA
      where codigo_usuario=Pn_Codigo_Usuario;
      
      if trim(lv_cedula_usuario)=trim(Pv_Identificacion_dest) then
         Pv_Error:='Ud. no puede realizar transacciones en sus cuentas personales....';
         return;
      end if;

      if trim(lv_cedula_usuario)=trim(Pv_Identificacion_Origen) then
         Pv_Error:='Ud. no puede realizar transacciones en sus cuentas personales....';
         return;
      end if;
 
    BEGIN
        /*SELECT S.codigo_socio ,S.CODIGO_SUCURSAL 
         INTO Ln_cod_socio_Origen, Ln_cod_suc_socio_Origen
        FROM CAPTA_CUENTAS_SOCIOS C, SOCIOS S
        WHERE  S.CODIGO_SOCIO = C.CODIGO_SOCIO
          AND C.CUEN_NUMERO_CUENTA = Pn_Cuen_Numero_Cuenta_Origen
          AND C.CODIGO_PRODUCTO = Pn_Codigo_Producto_Origen
          AND C.codigo_estado         IN (1,3)
          AND C.CODIGO_EMPRESA = Pn_Codigo_Empresa;*/
            SELECT p.codigo_persona, ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)
            INTO Ln_cod_socio_Origen, Ln_cod_suc_socio_Origen
            FROM capta_cuentas_socios c
                inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio
                left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio
                left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = c.codigo_socio
            WHERE c.cuen_numero_cuenta  = Pn_Cuen_Numero_Cuenta_Origen
            AND c.codigo_producto       = Pn_Codigo_Producto_Origen
            AND c.codigo_estado IN (1,3);            
     exception when no_data_found then
      Pv_Error := 'No existe cuenta #cta Origen: ' || Pn_Cuen_Numero_Cuenta_Origen || ' Prod: ' || Pn_Codigo_Producto_Origen || ' Con estado = 1';
      return;
     end;
            
     BEGIN
        /*SELECT S.codigo_socio ,S.CODIGO_SUCURSAL 
         INTO Ln_cod_socio_Destino,Ln_cod_suc_socio_Dest
        FROM CAPTA_CUENTAS_SOCIOS C, SOCIOS S
        WHERE  S.CODIGO_SOCIO = C.CODIGO_SOCIO
         AND C.CUEN_NUMERO_CUENTA = Pn_Cuen_Numero_Cuenta_Dest
         AND C.CODIGO_PRODUCTO = Pn_Codigo_Producto_Dest
         AND C.codigo_estado         IN (1,3)
         AND C.CODIGO_EMPRESA = Pn_Codigo_Empresa;*/
            SELECT p.codigo_persona, ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)
            INTO Ln_cod_socio_Destino, Ln_cod_suc_socio_Dest
            FROM capta_cuentas_socios c
                inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio
                left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio
                left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = c.codigo_socio
            WHERE c.cuen_numero_cuenta  = Pn_Cuen_Numero_Cuenta_Dest
            AND c.codigo_producto       = Pn_Codigo_Producto_Dest
            AND c.codigo_estado IN (1,3);           
     exception when no_data_found then
      Pv_Error := 'No existe cuenta #cta Dest: ' || Pn_Cuen_Numero_Cuenta_Dest || ' Prod: ' || Pn_Codigo_Producto_Dest || ' Con estado = 1';
      return;
     end;

      PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                           1,
                                           Pn_Tipo_cliente,
                                           Pn_Codigo_Producto_Origen,
                                           Pn_Codigo_moneda,
                                           Pn_Codigo_Concepto_Origen,
                                           Pn_Cuen_Numero_Cuenta_Origen,
                                           Pv_Identificacion_Origen,
                                           Pn_Codigo_Transaccion_Origen,
                                           Pv_Numero_Comprobante,
                                           Pn_Valor_Transferido,
                                           0,               -- Pn_ValorCheque,
                                           'Transf.a la cta.:'|| Pn_Cuen_Numero_Cuenta_Dest||' - '||Pn_Codigo_Producto_Dest||' del socio:'||Ln_cod_socio_Destino||'-'||Pv_Observaciones,
                                           Pn_codigo_sucursal,
                                           Pn_codigo_Agencia,
                                           Pv_Host,
                                           Pn_Codigo_Usuario,
                                           Ln_cod_suc_socio_Origen,
                                           null, --cuenta_contable
                                           Pn_NumeroTrx_Origen,
                                           Lv_CodigoError);

      IF Lv_CodigoError IS NOT NULL
      THEN
         pv_Error := '-PK_TRANSACCIONES.P_GRABAR_TRANSFERENCIA- Error al grabar la Transferencia.. ' || lv_codigoerror;
         RETURN;
      END IF;


      PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                           1,
                                           Pn_Tipo_cliente,
                                           Pn_Codigo_Producto_Dest,
                                           Pn_Codigo_moneda,
                                           Pn_Codigo_Concepto_Dest,
                                           Pn_Cuen_Numero_Cuenta_Dest,
                                           Pv_Identificacion_dest,
                                           Pn_Codigo_Transaccion_Dest,
                                           Pv_Numero_Comprobante,
                                           Pn_Valor_Transferido,
                                           0,               -- Pn_ValorCheque,
                                           'Transf.de la cta.:'|| Pn_Cuen_Numero_Cuenta_Origen||' - '||Pn_Codigo_Producto_Origen||' del socio:'||Ln_cod_socio_Origen||'-'||Pv_Observaciones,
                                           Pn_codigo_sucursal,
                                           Pn_codigo_Agencia,
                                           Pv_Host,
                                           Pn_Codigo_Usuario,
                                           Ln_cod_suc_socio_Dest,
                                           null, --cuenta_contable
                                           Pn_NumeroTrx_Destino,
                                           Pv_licitud,
                                           Ln_cod_socio_Origen,
                                           Lv_CodigoError);

      IF Lv_CodigoError IS NOT NULL
      THEN
         pv_Error := '-PK_TRANSACCIONES.P_GRABAR_TRANSFERENCIA- Error al grabar la Transferencia 2.. ' || lv_codigoerror;
         RETURN;
      END IF;

      PK_TRANSFER_ENTRE_CUENTAS.P_TRANSFER_CUEN ( Pn_Codigo_Empresa,
                                                  Pn_codigo_Agencia,
                                                  Pn_codigo_sucursal,
                                                  Pn_Codigo_Usuario,
                                                  Pn_Codigo_moneda,
                                                  Pn_Tipo_cliente,
                                                  Pn_Codigo_Producto_Origen,
                                                  1,                                        --PN_CODIGO_ACT_FINANCIERA,
                                                  Pn_Codigo_Transaccion_Origen,
                                                  Pn_Codigo_Concepto_Origen,
                                                  Pn_Cuen_Numero_Cuenta_Origen,
                                                  Pn_Cuen_Numero_Libreta_Origen,
                                                  Pn_NumeroTrx_Origen,
                                                  Pn_Codigo_moneda,
                                                  Pn_Tipo_cliente,
                                                  Pn_Codigo_Producto_Dest,
                                                  Pn_Codigo_Transaccion_Dest,
                                                  Pn_Codigo_Concepto_Dest,
                                                  Pn_Cuen_Numero_Cuenta_Dest,
                                                  Pn_Cuen_Numero_Libreta_Dest,
                                                  Pn_NumeroTrx_Destino,
                                                  Pv_Numero_Comprobante,
                                                  Pn_Valor_Transferido,
                                                  Pv_Observaciones,
                                                  Pn_Valor_Transferido,
                                                  SYSDATE,                                                  --PV_FECHA,
                                                  Lv_CodigoError,
                                                  Pn_Numero_Transferencia);

      IF Lv_CodigoError IS NOT NULL
      THEN
         pv_Error := '-PK_TRANSACCIONES.P_GRABAR_TRANSFERENCIA- Error al grabar la Transferencia 3.. ' || lv_codigoerror;         
         RETURN;
         
      END IF;

   END P_GRABAR_TRANSFERENCIA;

   --===============================================================
   --===============================================================
   PROCEDURE P_LISTA_TRANSFER (Pn_Codigo_Empresa       IN     NUMBER,
                               Pn_Cuen_Numero_cuenta   IN     NUMBER,
                               C_LISTA_TRANSFER           OUT ref_cursor)
   IS
   BEGIN
      OPEN C_LISTA_TRANSFER FOR
         /*SELECT numero_transfer, fecha, valor_transf,
                b.codigo_moneda codigo_moneda_o,
                b.codigo_tipo_cli codigo_tipo_cli_o,
                b.codigo_producto codigo_producto_o,
                b.codigo_transaccion codigo_transaccion_o,
                b.codigo_concepto codigo_concepto_o,
                b.codigo_movimiento_ori secuencia_ori,
                b.codigo_moneda_d,
                b.codigo_tipo_cli_d,
                b.codigo_producto_d,
                b.codigo_transaccion_d,
                b.codigo_concepto_d,
                b.codigo_movimiento_d,
                b.num_comprobante,
                b.observaciones,
                b.total_transaccion,
                
                --==DESTINO
                b.num_cuenta_d,
                b.codigo_producto_d,
                (select cuen_nombre
                from capta_cuentas_socios
                where codigo_producto = b.codigo_producto_d
                and cuen_numero_cuenta = b.num_cuenta_d) cuen_nombre_d,
                
                (select cuen_numero_libreta
                from capta_cuentas_socios
                where codigo_producto = b.codigo_producto_d
                and cuen_numero_cuenta = b.num_cuenta_d) cuen_numero_libreta_d,
                
                coopcrea.f_nombre_socio((select codigo_socio
                                        from capta_cuentas_socios
                                        where codigo_producto = b.codigo_producto_d
                                        and cuen_numero_cuenta = b.num_cuenta_d)) nombres_socio_d,
               
              (select mcli_numero_id 
              from socios
              where codigo_socio = (select codigo_socio
                                      from capta_cuentas_socios
                                      where codigo_producto = b.codigo_producto_d
                                      and cuen_numero_cuenta = b.num_cuenta_d)) mcli_numero_id_d,
              
              (select cuen_saldo_disp
                from capta_cuentas_socios
                where codigo_producto = b.codigo_producto_d
                and cuen_numero_cuenta = b.num_cuenta_d) cuen_saldo_disp_d,
                
                (select cuen_saldo_total
                from capta_cuentas_socios
                where codigo_producto = b.codigo_producto_d
                and cuen_numero_cuenta = b.num_cuenta_d) cuen_saldo_total_d
                --==
                
           FROM socios_clientes_cuentas a, capta_transf_entre_cuen b
          WHERE     a.codigo_empresa = b.codigo_empresa
                AND a.codigo_act_financiera = b.codigo_act_financiera
                AND a.codigo_tipo_cliente = b.codigo_tipo_cli
                AND a.codigo_moneda = b.codigo_moneda
                AND a.codigo_producto = b.codigo_producto
                AND a.cuen_numero_cuenta = b.num_cuenta_ori
                AND a.cuen_numero_cuenta = Pn_Cuen_Numero_cuenta
                AND a.codigo_empresa = Pn_Codigo_Empresa
                --AND ROWNUM = 1
                ;*/
      SELECT  numero_transfer, 
              fecha, 
              valor_transf,
              b.codigo_moneda         as codigo_moneda_o,
              b.codigo_tipo_cli       as codigo_tipo_cli_o,
              b.codigo_producto       as codigo_producto_o,
              b.codigo_transaccion    as codigo_transaccion_o,
              b.codigo_concepto       as codigo_concepto_o,
              b.codigo_movimiento_ori as secuencia_ori,
              b.codigo_moneda_d,
              b.codigo_tipo_cli_d,
              b.codigo_producto_d,
              b.codigo_transaccion_d,
              b.codigo_concepto_d,
              b.codigo_movimiento_d,
              b.num_comprobante,
              b.observaciones,
              b.total_transaccion,
              --==DESTINO
              b.num_cuenta_d,
              b.codigo_producto_d,
            ( select cuen_nombre
              from capta_cuentas_socios
              where codigo_producto  = b.codigo_producto_d
              and cuen_numero_cuenta = b.num_cuenta_d
            ) as cuen_nombre_d,
                            
            ( select cuen_numero_libreta
              from capta_cuentas_socios
              where codigo_producto  = b.codigo_producto_d
              and cuen_numero_cuenta = b.num_cuenta_d
            ) as cuen_numero_libreta_d,
                            
              COOPCREA.f_nombre_socio(( select codigo_socio
                                        from capta_cuentas_socios
                                        where codigo_producto  = b.codigo_producto_d
                                        and cuen_numero_cuenta = b.num_cuenta_d)
            ) as nombres_socio_d,
                           
            ( select p.numero_identificacion
              from VIMACOOP.pers_personas p
                   left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona =p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
              where p.codigo_persona = ( select codigo_socio from capta_cuentas_socios
                                         where codigo_producto  = b.codigo_producto_d
                                         and cuen_numero_cuenta = b.num_cuenta_d)
            ) as mcli_numero_id_d,
                        
            ( select cuen_saldo_disp
              from capta_cuentas_socios
              where codigo_producto  = b.codigo_producto_d
              and cuen_numero_cuenta = b.num_cuenta_d
            ) as cuen_saldo_disp_d,
                          
            ( select cuen_saldo_total
              from capta_cuentas_socios
              where codigo_producto  = b.codigo_producto_d
              and cuen_numero_cuenta = b.num_cuenta_d
            ) as cuen_saldo_total_d
            --==
      FROM socios_clientes_cuentas a
           inner join capta_transf_entre_cuen b on b.codigo_empresa = a.codigo_empresa
                      and b.codigo_act_financiera = a.codigo_act_financiera
                      and b.codigo_tipo_cli       = a.codigo_tipo_cliente
                      and b.codigo_moneda         = a.codigo_moneda 
                      and b.codigo_producto       = a.codigo_producto  
                      and b.num_cuenta_ori        = a.cuen_numero_cuenta 
      WHERE a.cuen_numero_cuenta = Pn_Cuen_Numero_cuenta
      AND a.codigo_empresa       = Pn_Codigo_Empresa;                
   END P_LISTA_TRANSFER;

   --===============================================================
   --===============================================================
   PROCEDURE P_BUSCA_TRANSFER (Pn_Codigo_empresa    IN     NUMBER,
                               Pn_Numero_Transfer   IN     NUMBER,
                               C_BUSCA_TRANSFER        OUT ref_cursor,
                               C_CUENTAS_ORIGEN        OUT ref_cursor,
                               C_CUENTAS_DESTINO       OUT ref_cursor)
   IS
    C_FIRMANTES   ref_cursor;
    Pv_Mensajeria  VARCHAR2(32000);
    Pv_Error         VARCHAR2(250);
   BEGIN
      OPEN C_BUSCA_TRANSFER FOR
         SELECT numero_transfer,
                fecha,
                codigo_moneda codigo_moneda_o,
                codigo_tipo_cli codigo_tipo_cli_o,
                codigo_producto codigo_producto_o,
                codigo_transaccion codigo_transaccion_o,
                codigo_concepto codigo_concepto_o,
                codigo_movimiento_ori secuencia_ori,
                codigo_moneda_d,
                codigo_tipo_cli_d,
                codigo_producto_d,
                codigo_transaccion_d,
                codigo_concepto_d,
                codigo_movimiento_d secuencia_dest,
                num_comprobante,
                valor_transf,
                observaciones,
                total_transaccion
           FROM capta_transf_entre_cuen
          WHERE     CODIGO_EMPRESA = Pn_Codigo_empresa
                AND NUMERO_TRANSFER = Pn_Numero_Transfer;

      FOR c
         IN (SELECT a.num_cuenta_ori,
                    codigo_moneda codigo_moneda_o,
                    codigo_tipo_cli codigo_tipo_cli_o,
                    codigo_producto codigo_producto_o,
                    a.num_cuenta_d,
                    codigo_moneda_d,
                    codigo_tipo_cli_d,
                    codigo_producto_d
               FROM capta_transf_entre_cuen a
              WHERE     CODIGO_EMPRESA = Pn_Codigo_empresa
                    AND NUMERO_TRANSFER = Pn_Numero_Transfer)
      LOOP
         PK_TRANSACCIONES.P_OBTIENE_CUENTA (c.num_cuenta_ori,
                                            c.codigo_producto_o,
                                            c.codigo_moneda_o,
                                            c.codigo_tipo_cli_o,
                                            Pn_Codigo_empresa,
                                            C_CUENTAS_ORIGEN,
                                            C_FIRMANTES,
                                            Pv_Mensajeria,
                                           Pv_Error
                                            );

         PK_TRANSACCIONES.P_OBTIENE_CUENTA (c.num_cuenta_d,
                                            c.codigo_producto_d,
                                            c.codigo_moneda_d,
                                            c.codigo_tipo_cli_d,
                                            Pn_Codigo_empresa,
                                            C_CUENTAS_DESTINO,
                                            C_FIRMANTES,
                                            Pv_Mensajeria,
                                            Pv_Error);
      END LOOP;
   END P_BUSCA_TRANSFER;
   --==========CONSULTA CUENTAS BLOQUEADAS
   PROCEDURE P_CONS_BLOQ_DESBLOQ (Pn_NumeroCuenta      IN     NUMBER,
                               Pn_Codigo_producto      IN     NUMBER,
                               Pn_Codigo_moneda        IN     NUMBER,
                               Pn_Tipo_cliente         IN     NUMBER,
                               Pn_Codigo_Empresa       IN     NUMBER,
                               Pn_CodigoUsuario        IN     NUMBER,
                               C_DATOS_SOCIO_CUENTA    OUT ref_cursor,
                               C_CUENTAS_BLOQ          OUT ref_cursor,
                               C_TIPOS_BLOQUEOS        OUT ref_cursor)
   IS
   BEGIN
        OPEN C_DATOS_SOCIO_CUENTA FOR
          /*select cs.codigo_socio, 
          case when SING_TIPOPERSONA = 1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres else mcli_razon_social end nombre_socio,
          mcli_numero_id,cuen_nombre,cuen_nombre_bene,cuen_cedula_bene,cuen_numero_libreta,codigo_estado,
          case when codigo_estado=1 then 'Normal' else 'Cerrada' end nombre_estado,
          (select descripcion from conf_productos where codigo_producto=cs.codigo_producto and codigo_moneda=cs.codigo_moneda and codigo_act_financiera=cs.codigo_act_financiera and codigo_empresa=cs.codigo_empresa) descripcion_producto,
          (select descripcion_moneda from  conf_monedas where codigo_moneda=cs.codigo_moneda and codigo_empresa=cs.codigo_empresa) descrip_moneda,
          s.codigo_sucursal codigo_sucursal,
          (select descripcion from sifv_sucursales where codigo_sucursal=s.codigo_sucursal and codigo_empresa=cs.codigo_empresa) nombre_sucursal,
          cuen_saldo_disp saldo_disponible
          from capta_cuentas_socios cs,socios s
          where cs.cuen_numero_cuenta=Pn_NumeroCuenta 
          and cs.codigo_producto=Pn_Codigo_producto
          and cs.codigo_moneda=Pn_Codigo_moneda
          and cs.codigo_tipo_cli=Pn_Tipo_cliente
          and cs.codigo_empresa=Pn_Codigo_Empresa
          and cs.codigo_act_financiera=1
          and cs.codigo_socio=s.codigo_socio;*/
         SELECT  p.codigo_persona as codigo_socio, 
                 case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                 else op.razon_social 
                 end nombre_socio,
                 
                 p.numero_identificacion as mcli_numero_id, 
                 cuen_nombre, 
                 cuen_nombre_bene, 
                 cuen_cedula_bene, 
                 c.cuen_numero_libreta, 
                 codigo_estado,
                 
                 case 
                   when codigo_estado = 1 then 'Activa' 
                   when codigo_estado = 2 then 'Cerrada' 
                   when codigo_estado = 3 then 'Inactiva' 
                   else 'ND' 
                 end nombre_estado,
              
               ( select descripcion 
                 from conf_productos 
                 where codigo_producto     = c.codigo_producto and codigo_moneda = c.codigo_moneda 
                 and codigo_act_financiera = c.codigo_act_financiera 
                 and codigo_empresa        = c.codigo_empresa 
               ) as descripcion_producto,
               
               ( select descripcion_moneda 
                 from conf_monedas 
                 where codigo_moneda = c.codigo_moneda 
                 and codigo_empresa  = c.codigo_empresa 
               ) as descrip_moneda,
               
                 ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) as codigo_sucursal,
               ( select ag.nombre_agencia from VIMACOOP.sifv_agencias ag
                 where ag.codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)
               ) as nombre_sucursal,
               
                 cuen_saldo_disp as saldo_disponible
         FROM  capta_cuentas_socios c 
               inner join VIMACOOP.pers_personas p on c.codigo_socio = p.codigo_persona 
               left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio
               left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona = c.codigo_socio 
         WHERE c.cuen_numero_cuenta  = Pn_NumeroCuenta 
         AND c.codigo_producto       = Pn_Codigo_producto
         AND c.codigo_moneda         = Pn_Codigo_moneda
         AND c.codigo_tipo_cli       = Pn_Tipo_cliente
         AND c.codigo_empresa        = Pn_Codigo_Empresa
         AND c.codigo_act_financiera = 1;
         
        OPEN C_CUENTAS_BLOQ FOR
          Select codigo_bloqueo,descripcion_bloqueo,valor_bloqueo
          from capta_cuentas_bloqueadas
          where cuen_numero_cuenta=Pn_NumeroCuenta 
          and codigo_producto=Pn_Codigo_producto
          and codigo_moneda=Pn_Codigo_moneda
          and codigo_tipo_cli=Pn_Tipo_cliente
          and codigo_act_financiera=1
          and codigo_empresa=Pn_Codigo_Empresa
          and valor_bloqueo<>0
          order by codigo_bloqueo;

        OPEN C_TIPOS_BLOQUEOS FOR
          select * from capta_conceptos_bloqueos ORDER BY codigo_bloqueo;          
   END;
   
   --=== GRABA BLOQUEO Y DESBLOQUEOS
   PROCEDURE P_GRABA_BLOQ_DESBLOQ (Pv_Bloqueo_Desbloq    IN     varchar2, --B=BLOQUEO, D=DESBLOQUEO
                                  Pn_Valor_Bloq_Desbloq  IN     NUMBER,
                                  Pn_Codigo_Bloq_Desbloq IN     number,
                                  Pn_NumeroCuenta        IN     NUMBER,
                                  Pn_Codigo_producto     IN     NUMBER,
                                  Pn_Codigo_moneda       IN     NUMBER,
                                  Pn_Tipo_cliente        IN     NUMBER,
                                  Pn_Codigo_Empresa      IN     NUMBER,
                                  Pn_CodigoUsuario       IN     NUMBER,
                                  pv_codigo_error        out    varchar2)
   IS
    ln_valor_bloq           NUMBER:=0;
    ln_bandera              NUMBER:=0;
    Ln_saldo_desbloqueo     NUMBER:=0;
    Ln_valor_desbloquear    NUMBER:=0;
    lb_bandera              boolean:=false;
    Ln_bloquear             NUMBER:=0;
    LN_VALOR_BLOQUEADO      NUMBER:=0;
    Lv_Concepto_Bloqueo     VARCHAR2(150);
    lv_todos_permisos       VARCHAR2(1):='N';
    ln_codigo_a_desbloquear NUMBER:=0;
    Ln_Cantidad             NUMBER:=0;
    ln_codigo_socio         number:=0; 
    ln_sucursal_socio       number:=0;
    ln_cuenta_certificados  number:=0; 
    lv_cuen_num_lib_dest    varchar2(20):=null;
    lv_cuen_num_lib_ori     varchar2(20):=null;
    lv_numero_id            varchar2(20):=null;
    Ln_numtrans_ori         number:=0;
    ln_numtrans_dest        number:=0; 
    ln_numero_transf        number:=0; 
    lv_licitud              varchar2(1):='N';

   BEGIN

       --Valida permisos
       p_valida_permisos_opciones(Pn_CodigoUsuario, --pn_codigo_usuario
                                  'B15_F_PAR_BLOQ_DESBLOQ_CTAS', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_codigo_error);
       if pv_codigo_error is not null then 
          return;
       end if;
       --fin validacion permisos
          
          IF Pn_Codigo_Bloq_Desbloq=11 then 
                      
            SELECT NVL (COUNT (*), 0)
            INTO Ln_Cantidad
            FROM conf_usu_bloqueos_especial
            WHERE     codigo_usuario = Pn_CodigoUsuario
            and codigo_bloqueo=Pn_Codigo_Bloq_Desbloq;
            IF Ln_Cantidad = 0  THEN
            pv_codigo_error :=  'Atencion. Usuario no tiene permisos para desbloquear codigo bloqueo 11 ...';
            RETURN;
            END IF;
                  
          END IF;

          
         if Pv_Bloqueo_Desbloq='D' then --D significa que se trata de un desbloqueo
            If Pn_Codigo_Bloq_Desbloq=1 Then
               pv_codigo_error:='No se puede realizar el desbloqueo por cheques...';
               rollback;
               return;
            end if;

            IF Pn_Codigo_Bloq_Desbloq=14 then --desbloqueo para certificados de aportaci?n
                SELECT NVL (COUNT (*), 0)
                INTO Ln_Cantidad
                FROM conf_usu_bloqueos_especial
                WHERE     codigo_usuario = Pn_CodigoUsuario
                and codigo_bloqueo=Pn_Codigo_Bloq_Desbloq;
                IF Ln_Cantidad = 0  THEN
                  pv_codigo_error :=  'Atencion. Usuario no tiene permisos para desbloquear codigo bloqueo  ...'||Pn_Codigo_Bloq_Desbloq;
                  RETURN;
                END IF;
            END IF;           

            -- permisos desbloqueo
            lv_todos_permisos:='N';
            BEGIN 
                SELECT CODIGO_BLOQUEO 
                into ln_codigo_a_desbloquear 
                FROM CONF_PERMISOS_USU_BLOQUEOS WHERE CODIGO_USUARIO=Pn_CodigoUsuario
                and codigo_bloqueo=999;
                lv_todos_permisos  := 'S';
            exception
                 WHEN NO_DATA_FOUND THEN
                lv_todos_permisos  := 'N';
            end;
            
            if lv_todos_permisos='N' then
                  BEGIN 
                      SELECT CODIGO_BLOQUEO 
                      into ln_codigo_a_desbloquear 
                      FROM CONF_PERMISOS_USU_BLOQUEOS 
                      WHERE CODIGO_USUARIO=Pn_CodigoUsuario
                      and codigo_bloqueo=Pn_Codigo_Bloq_Desbloq;
                  exception
                       WHEN NO_DATA_FOUND THEN
                       ln_codigo_a_desbloquear  := 0;
                  end;
                  if ln_codigo_a_desbloquear=0 then
                      pv_codigo_Error:='Ud. no tiene permisos para desbloquear bloqueo #: '||Pn_Codigo_Bloq_Desbloq;
                      rollback;
                      return;
                 end if;
            end if;
            -- fin permisos desbloqueo

            begin
                SELECT CL.VALOR_BLOQUEO
                INTO ln_valor_bloq
                FROM CAPTA_CUENTAS_BLOQUEADAS CL
                WHERE CL.CODIGO_PRODUCTO=Pn_codigo_producto
                AND   CL.CUEN_NUMERO_CUENTA=Pn_NumeroCuenta
                AND   CL.CODIGO_BLOQUEO=Pn_Codigo_Bloq_Desbloq;

                ln_bandera:= 1;
            exception
                 WHEN NO_DATA_FOUND THEN
                 ln_bandera  := 0;
            end;

            if ln_bandera = 1 THEN
               if ln_valor_bloq>=Pn_Valor_Bloq_Desbloq then
                    if Pn_Codigo_Bloq_Desbloq<>0 then
                        BEGIN
                            UPDATE CAPTA_CUENTAS_BLOQUEADAS CL
                            SET CL.FECHA_FIN_BLOQUEO=sysdate,
                                CL.VALOR_BLOQUEO=round(CL.VALOR_BLOQUEO-Pn_Valor_Bloq_Desbloq,2)
                            WHERE CL.CODIGO_PRODUCTO=Pn_codigo_producto
                            AND   CL.CUEN_NUMERO_CUENTA=Pn_NumeroCuenta
                            AND   CL.CODIGO_BLOQUEO=Pn_Codigo_Bloq_Desbloq;
                         EXCEPTION
                         WHEN OTHERS THEN
                              pv_codigo_Error:='No se pudo desbloquear la cuenta '||sqlerrm;
                              rollback;
                              return;
                         END;
                         
                         --Procede con la transferencia de encaje a certificados 11/02/2021
                         IF Pn_Codigo_Bloq_Desbloq=14 then --desbloqueo para certificados de aportaci?n                         
                            --obtiene el codigo de sucursal
                            if Pn_Codigo_producto=4 
                              AND pn_numerocuenta NOT IN (6002392,6003340,6003207,6005065,6002086,6001671,6004299,6001393,6003170,6002296,6002933,50107,6001391,6002757,6002504)

                              then 
                                begin
                                  /*SELECT c.codigo_socio, s.codigo_sucursal, c.cuen_numero_libreta, s.mcli_numero_id
                                  into ln_codigo_socio, ln_sucursal_socio, lv_cuen_num_lib_ori, lv_numero_id
                                  FROM capta_cuentas_socios c, socios s
                                  WHERE c.cuen_numero_cuenta=pn_numerocuenta
                                  and c.CODIGO_PRODUCTO=Pn_codigo_producto
                                  and c.codigo_socio=s.codigo_socio
                                  and c.codigo_estado not in (2);*/
                                  SELECT c.codigo_socio, ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag), c.cuen_numero_libreta, p.numero_identificacion
                                  INTO ln_codigo_socio, ln_sucursal_socio, lv_cuen_num_lib_ori, lv_numero_id
                                  FROM capta_cuentas_socios c
                                       inner join VIMACOOP.Pers_Personas p on p.codigo_persona = c.codigo_socio
                                       left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio
                                       left  join VIMACOOP.Pers_Personas_no_naturales pnn on pnn.codigo_persona = c.codigo_socio
                                  WHERE c.cuen_numero_cuenta = pn_numerocuenta
                                  AND c.codigo_producto      = pn_codigo_producto
                                  AND c.codigo_estado not in (2);
                                exception when others then
                                  pv_codigo_error:='No se puede obtener el codigo del socio..' || sqlerrm;
                                  return;
                                end;     
                                
                                --obtiene los datos de certificados
                                begin
                                  SELECT c.cuen_numero_cuenta, c.cuen_numero_libreta
                                  into ln_cuenta_certificados, lv_cuen_num_lib_dest
                                  FROM capta_cuentas_socios c
                                  WHERE c.codigo_socio=ln_codigo_socio
                                  and c.CODIGO_PRODUCTO=2
                                  and codigo_estado not in (2);
                                exception when others then
                                  pv_codigo_error:='No se puede obtener la cuenta de certificados..' || sqlerrm;
                                  return;
                                end; 
                                                                                                           
                                P_GRABAR_TRANSFERENCIA (1,-- Pn_Codigo_Empresa               IN     NUMBER,
                                                        1, --Pn_Codigo_moneda                IN     NUMBER,
                                                        1, --Pn_Tipo_cliente                 IN     NUMBER,
                                                        ln_sucursal_socio, -- Pn_codigo_sucursal              IN     NUMBER,
                                                        1, --Pn_codigo_Agencia               IN     NUMBER,
                                                        4, --Pn_Codigo_producto-- Pn_Codigo_Producto_Origen       IN     NUMBER,
                                                        4, --Pn_Codigo_Transaccion_Origen    IN     NUMBER,
                                                        7, --Pn_Codigo_Concepto_Origen       IN     NUMBER,
                                                        pn_numerocuenta, -- Pn_Cuen_Numero_Cuenta_Origen    IN     NUMBER,
                                                        lv_cuen_num_lib_ori, --Pn_Cuen_Numero_Libreta_Origen   IN     VARCHAR2,
                                                        2, --Pn_Codigo_Producto_Dest         IN     NUMBER,
                                                        2, --Pn_Codigo_Transaccion_Dest      IN     NUMBER,
                                                        9, --Pn_Codigo_Concepto_Dest         IN     NUMBER,
                                                        ln_cuenta_certificados, --Pn_Cuen_Numero_Cuenta_Dest      IN     NUMBER,
                                                        lv_cuen_num_lib_dest, --Pn_Cuen_Numero_Libreta_Dest     IN     VARCHAR2,
                                                        lv_numero_id, -- Pv_Identificacion_Origen        IN     VARCHAR2,
                                                        lv_numero_id, -- Pv_Identificacion_dest          IN     VARCHAR2,
                                                        'automatico', --Pv_Numero_Comprobante           IN     VARCHAR2,
                                                        Pn_Valor_Bloq_Desbloq, --Pn_Valor_Transferido            IN     NUMBER,
                                                        'Transf. autom?tica de encaje a certificados' , --Pv_Observaciones                IN     VARCHAR2,
                                                        'SERVER',--Pv_Host                         IN     VARCHAR2,
                                                        Pn_CodigoUsuario, --Pn_Codigo_Usuario               IN     NUMBER,
                                                        Ln_numtrans_ori, --- Pn_NumeroTrx_Origen             OUT NUMBER,
                                                        ln_numtrans_dest, --Pn_NumeroTrx_Destino            OUT NUMBER,
                                                        ln_numero_transf, --Pn_Numero_Transferencia         OUT NUMBER,
                                                        pv_codigo_error,
                                                        lv_licitud);
                                if pv_codigo_error is not null then
                                   pv_codigo_error:='Error en transf. ' || pv_codigo_error;
                                   return; 
                                end if;                         
                            end if; --Pn_Codigo_producto=4 encaje
                         END IF; --FIN 11/02/2021
                         
                     end if;
                     --la actualizacion del saldo de la cuenta la hace el triger. hist_bloqueos
               end if; 
            END if;
            commit;
         end if;-- fin desbloqueo
         
         if Pv_Bloqueo_Desbloq='B' then --B significa que se trata de un bloqueo

            If Pn_Codigo_Bloq_Desbloq=1 Then
               pv_codigo_error:='No se puede realizar bloqueo por cheques en esta opcion...';
               rollback;
               return;
            end if;

             if Pn_Valor_Bloq_Desbloq>0 then
                  if Pn_Codigo_Bloq_Desbloq<>0 then
                       BEGIN
                            SELECT DESCRIPCION
                            INTO Lv_Concepto_Bloqueo
                            FROM CAPTA_CONCEPTOS_BLOQUEOS
                            WHERE CODIGO_BLOQUEO=Pn_Codigo_Bloq_Desbloq;
                       EXCEPTION WHEN NO_DATA_FOUND THEN
                            pv_codigo_error:='No existe codigo de bloqueo: '||sqlerrm;
                            ROLLBACK;
                       END;

                       BEGIN
                            SELECT VALOR_BLOQUEO
                            INTO LN_VALOR_BLOQUEADO
                            FROM CAPTA_CUENTAS_BLOQUEADAS
                            WHERE CUEN_NUMERO_CUENTA=Pn_NumeroCuenta
                            AND CODIGO_BLOQUEO=Pn_Codigo_Bloq_Desbloq
                            AND CODIGO_PRODUCTO=Pn_codigo_producto;

                            lb_bandera:=TRUE;
                       EXCEPTION
                       WHEN NO_DATA_FOUND THEN
                            ln_valor_bloqueado:=0;
                            lb_bandera:=FALSE;
                       WHEN OTHERS THEN
                            pv_codigo_error:='Ha ocurrido un error: '||sqlerrm;
                            ROLLBACK;
                            return;
                       END;

                       IF Lb_bandera=true THEN
                          BEGIN
                              ln_bloquear:=Pn_Valor_Bloq_Desbloq;

                              UPDATE CAPTA_CUENTAS_BLOQUEADAS
                              SET    VALOR_BLOQUEO=VALOR_BLOQUEO+ln_bloquear
                              WHERE  CUEN_NUMERO_CUENTA=Pn_NumeroCuenta
                              AND    CODIGO_BLOQUEO=Pn_Codigo_Bloq_Desbloq
                              AND    CODIGO_PRODUCTO=Pn_codigo_producto;
                         EXCEPTION
                         WHEN OTHERS THEN
                            PV_CODIGO_ERROR:='Ha ocurrido un error slct 2'||sqlerrm;
                            ROLLBACK;
                            return;
                         END;
                       ELSE
                         BEGIN
                              ln_bloquear:=Pn_Valor_Bloq_Desbloq;
                              INSERT INTO CAPTA_CUENTAS_BLOQUEADAS VALUES (Pn_codigo_producto,
                              Pn_codigo_moneda, --codigo de moneda
                              Pn_Codigo_Empresa, --codigo de empresa
                              1, --codigo actividad financiera
                              Pn_NumeroCuenta,
                              SYSDATE,
                              NULL,
                              SYSDATE,
                              Pn_Codigo_Bloq_Desbloq,
                              Lv_Concepto_Bloqueo,
                              ln_bloquear,
                              1);

                         EXCEPTION
                         WHEN OTHERS THEN
                            PV_CODIGO_ERROR:='Ha ocurrido un error slct 3'||sqlerrm;
                            ROLLBACK;
                            return;
                         END;
                       END IF;
                 end if;
             end if;
             commit;
         end if;
         ----inserta datos en auditoria
         BEGIN 
             INSERT INTO CAPTA_AUDITORIA_BLOQ_DESBLOQ
             VALUES (
             Pn_CodigoUsuario,
             CASE WHEN Pv_Bloqueo_Desbloq='D' THEN 'DESBLOQUEDO' ELSE 'BLOQUEO' END, 
             Pn_Valor_Bloq_Desbloq,
             Pn_Codigo_producto,
             Pn_Codigo_moneda, 
             Pn_Codigo_Empresa, 
             Pn_NumeroCuenta,
             SYSDATE,
             Pn_Codigo_Bloq_Desbloq,
             Pn_Tipo_cliente);
         EXCEPTION WHEN OTHERS THEN
              pv_codigo_Error:='-PK_TRANSACCIONES.P_GRABA_BLOQ_DESBLOQ- Error al guardar datos en auditoria ..'||sqlerrm;
              rollback;
              return;
         END;         
   END;        
   
----==================================================================================
----================================ Reimpresion de Licitudes ========================

PROCEDURE P_DAT_REIM_LICITUD (Pn_Cuen_Numero_Cuenta   IN     NUMBER,
                               Pn_Codigo_Producto      IN     NUMBER,    
                               Pn_Codigo_Moneda        IN     NUMBER,
                               Pn_Codigo_Empresa       IN     NUMBER,
                               Pn_secuencia            IN     NUMBER,
                               C_LICITUD               OUT ref_cursor)
   IS
   BEGIN
                               
    OPEN C_LICITUD FOR
        /*SELECT 
              PRODUCTO,  
              NRO_CUENTA,  
              CEDULA,  
              NOMBRE,  
              MONTO, 
              TIPO,  
              PROFESION, 
              DIRECCION, 
              TELEFONO,  
              CIUDAD,  
              EMPRESA, 
              REPRESENTANTE, 
              CIUDAD_SUCURSAL, 
              CODIGO_OCUPACION_PRINCIPAL,  
              CODIGO_PROFESION,  
              SECUENCIA, 
              DIRECC_EMPRESA,  
              ACTIVIDAD_EMPRESA, 
              NOMBRE_INSTITUCION,  
              MOVI_FECHA_IMPRESION,  
              CHECK_TRANSA, 
              CODIGO_SOCIO_ORIG_TRANSF ,    
              
              NVL((SELECT D.CI_RUC_REALTRANSAC FROM CAPTA_LICITUD_DATOS D 
              WHERE SECUENCIA = PN_SECUENCIA), (SELECT MCLI_NUMERO_ID FROM socios1 S
              WHERE S.CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF
              ) ) NUMERO_ID_ORIG_TRANSF,
              
              NVL((SELECT D.NOMBRE_REALTRANSAC FROM CAPTA_LICITUD_DATOS D 
              WHERE SECUENCIA = PN_SECUENCIA),
              (SELECT case when s.sing_tipopersona = 1 then 
                      s.mcli_apellido_pat|| ' '|| s.mcli_apellido_mat || ' '|| s.mcli_nombres 
                      else s.mcli_razon_social end nombres
               FROM socios1 S
               WHERE S.CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF
              ))NOMBRES_ORIG_TRANSF,
              
               (SELECT                 
                case when S.SING_TIPOPERSONA=1 then
                 (select descripcion 
                    from  CONF_ACTIV_ECO_SOCIO 
                     where nivel =3 and substr(codigo,1,9)=
                     (select min(substr(T.CODIGO_INDUSTRIA_NIVEL1,1,9)) 
                       from SOCIOS_TRABAJO_PRINCIPAL1 T
                       where T.CODIGO_EMPRESA = 1
                       and T.CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF
                       and T.NUM_REGISTRO = 1 
                     )
                  )
               --  else(select descripcion from socios_ocupaciones where codigo_ocupacion=codigo_profesion)
                end  
                FROM socios1 S 
                WHERE S.CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF
              ) profesion_ORIG_TRANSF,
           
            NVL((SELECT DIRECC_REALTRANSAC FROM CAPTA_LICITUD_DATOS  
            WHERE SECUENCIA = PN_SECUENCIA),(select ' Calle Principal :    ' || mcli_calle_prin || '    No:    ' ||mcli_numerocasa || '        Calle Secundaria:   '|| mcli_calle_secu ||' - '|| mcli_sector 
            from socios_direcciones1
            where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF
            and fecha_ingreso = (select max(fecha_ingreso) 
                                 from socios_direcciones1 where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF
                                 ) 
            and rownum=1
            )) direccion_ORIG_TRANSF,

            NVL((SELECT TELEF_REALTRANSAC FROM CAPTA_LICITUD_DATOS  
            WHERE SECUENCIA = PN_SECUENCIA),(select  mcli_telefonos 
            from socios_direcciones1
            where codigo_socio= CODIGO_SOCIO_ORIG_TRANSF
            and fecha_ingreso=(select max(fecha_ingreso) from socios_direcciones1 
                               where codigo_socio=CODIGO_SOCIO_ORIG_TRANSF)
             and rownum=1
             )) telefono_ORIG_TRANSF,
             
            NVL((SELECT CIUDAD_REALTRANSAC FROM CAPTA_LICITUD_DATOS  
            WHERE SECUENCIA = PN_SECUENCIA),
            (select trim(descripcion) from socios_direcciones1, socios_lugares 
             where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF 
             and fecha_ingreso = (select max(fecha_ingreso) 
                                 from socios_direcciones1 where codigo_socio= CODIGO_SOCIO_ORIG_TRANSF
                                 )            
            and trim(codigo)=trim(substr(mcli_lugar_dir,1,6))  and rownum=1
            )) as ciudad_ORIG_TRANSF,
            
            NVL((SELECT COD_OCUP_PRIN_REALTRANSAC FROM CAPTA_LICITUD_DATOS  
             WHERE SECUENCIA = PN_SECUENCIA),(select codigo_ocupacion_principal 
               from SOCIOS_SOLISOC_PERS_NATURAL1 
               where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF 
             )) as codigo_ocup_prinp_ORIG_TRANSF,
              
             NVL((SELECT COD_PROF_REALTRANSAC FROM CAPTA_LICITUD_DATOS  
             WHERE SECUENCIA = PN_SECUENCIA),(select codigo_profesion 
               from SOCIOS_SOLISOC_PERS_NATURAL1 
               where codigo_socio = CODIGO_SOCIO_ORIG_TRANSF  
             )) as codigo_prof_ORIG_TRANSF,
           
            NVL((SELECT lug_trab_realtransac FROM CAPTA_LICITUD_DATOS  
                 WHERE SECUENCIA = PN_SECUENCIA),
                (SELECT max (observaciones )
                 FROM   socios_trabajo_principal1
                 WHERE  CODIGO_SOCIO     = CODIGO_SOCIO_ORIG_TRANSF
                 AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal1
                                        WHERE CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF ))
               ) as Nombre_Institucion_ORIG_TRANSF,
         
             --------------------
              NVL((SELECT D.DIREC_TRAB_REALTRANSAC FROM CAPTA_LICITUD_DATOS D 
              WHERE D.SECUENCIA = Pn_secuencia),(SELECT max(direccion)
              FROM   socios_trabajo_principal1
              WHERE  CODIGO_SOCIO    = CODIGO_SOCIO_ORIG_TRANSF
              AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal1
                                        WHERE CODIGO_SOCIO =CODIGO_SOCIO_ORIG_TRANSF )
                                        )
              ) as Direcc_empresa_ORIG_TRANSF,
              
             (SELECT max(razon_social)
              FROM   socios_trabajo_principal1
              WHERE  CODIGO_SOCIO     = CODIGO_SOCIO_ORIG_TRANSF
              AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal1
                                        WHERE CODIGO_SOCIO = CODIGO_SOCIO_ORIG_TRANSF )) as Actividad_empresa_ORIG_TRANSF,
          
            (SELECT D.ORIGEN_FONDOS FROM CAPTA_LICITUD_DATOS D
             WHERE D.SECUENCIA = Pn_secuencia
            ) ORIGEN_FONDOS,
            
            (SELECT D.UTLIZACION_FONDOS FROM CAPTA_LICITUD_DATOS D
             WHERE D.SECUENCIA = Pn_secuencia
            )UTLIZACION_FONDOS,
            
            (SELECT D.OTROS_ORIGEN FROM CAPTA_LICITUD_DATOS D
             WHERE D.SECUENCIA = Pn_secuencia
            )OTROS_ORIGEN,
            
            (SELECT D.OTROS_DESTINO FROM CAPTA_LICITUD_DATOS D
             WHERE D.SECUENCIA = Pn_secuencia
            )OTROS_DESTINO,CODIGO_SOCIO_ORIG_TRANSF,movi_fecha_sistema
             
            FROM--principal 
             (     
             select 
             (select descripcion  from conf_productos where codigo_producto=may.codigo_producto and codigo_empresa=may.codigo_empresa  and codigo_act_financiera=1) as producto,
              may.cuen_numero_cuenta as nro_cuenta,  
              cs.mcli_numero_id as cedula,
              case when cs.SING_TIPOPERSONA=1
                then cs.MCLI_APELLIDO_PAT||' '||cs.MCLI_APELLIDO_MAT||' '||cs.MCLI_NOMBRES
                else cs.mcli_razon_social
               end as nombre,
               may.saldo_transa as monto, ' ' as tipo,
               case when   cs.SING_TIPOPERSONA=1 then
                 (select descripcion 
                    from  CONF_ACTIV_ECO_SOCIO 
                    where nivel =3 and substr(codigo,1,9)=(select min(substr(T.CODIGO_INDUSTRIA_NIVEL1,1,9)) 
                      from SOCIOS_TRABAJO_PRINCIPAL1 T
                      where T.CODIGO_EMPRESA = CS.CODIGO_EMPRESA    
                      and T.CODIGO_SOCIO = CS.CODIGO_SOCIO
                      and T.NUM_REGISTRO = 1 )
                    )
                 else(select descripcion from socios_ocupaciones where codigo_ocupacion=codigo_profesion)
                end as profesion,
           
            (select ' Calle Principal :    ' || mcli_calle_prin || '    No:    ' ||mcli_numerocasa || '        Calle Secundaria:   '|| mcli_calle_secu ||' - '|| mcli_sector 
            from socios_direcciones1
            where codigo_socio=cs.codigo_socio
            and fecha_ingreso=(select max(fecha_ingreso) 
            from socios_direcciones1 where codigo_socio=cs.codigo_socio) and rownum=1) direccion,

            (select  mcli_telefonos 
            from socios_direcciones1
            where codigo_socio=cs.codigo_socio
            and fecha_ingreso=(select max(fecha_ingreso) 
            from socios_direcciones1 where codigo_socio=cs.codigo_socio) and rownum=1) telefono,
           
            (select trim(descripcion) from socios_direcciones1,
            socios_lugares 
            where codigo_socio=cs.codigo_socio 
            and fecha_ingreso=
            (select max(fecha_ingreso) 
            from socios_direcciones1 where codigo_socio=cs.codigo_socio)            
            and trim(codigo)=trim(substr(mcli_lugar_dir,1,6))  and rownum=1) as ciudad,

            (select nombre from sifv_empresas  where codigo_empresa=may.codigo_empresa and codigo_empresa=cs.codigo_empresa )as empresa,
            mcli_apellido_repres1||' '||mcli_nombre_repres1  as representante,
            (select ciudad from sifv_sucursales
             where codigo_empresa=cs.codigo_sucursal
             and codigo_sucursal=1 and rownum=1) as ciudad_sucursal,

             (select codigo_ocupacion_principal 
              from SOCIOS_SOLISOC_PERS_NATURAL1
              where codigo_socio=cs.codigo_socio 
              ) as codigo_ocupacion_principal,
              
             (select codigo_profesion 
              from SOCIOS_SOLISOC_PERS_NATURAL1 
              where codigo_socio=cs.codigo_socio  
              ) as codigo_profesion,
              
              secuencia,
            
            (SELECT max(direccion)
              FROM   socios_trabajo_principal1
              WHERE  CODIGO_SOCIO    = cs.codigo_socio
              AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal1
                                        WHERE CODIGO_SOCIO =cs.codigo_socio )) as Direcc_empresa,
              
             (SELECT max(razon_social)
              FROM   socios_trabajo_principal1
              WHERE  CODIGO_SOCIO     = cs.codigo_socio
              AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal1
                                        WHERE CODIGO_SOCIO = cs.codigo_socio )) as Actividad_empresa,
              
              (SELECT max (observaciones )
               FROM   socios_trabajo_principal1
               WHERE  CODIGO_SOCIO     = cs.codigo_socio
               AND    FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) 
                                        FROM socios_trabajo_principal1
                                        WHERE CODIGO_SOCIO = cs.codigo_socio )) as Nombre_Institucion,
              fecha_impresion movi_fecha_impresion,
              
              NVL((select (case when sum(t.movi_total_efec) > 0 then 'X' 
                    when sum(t.movi_total_cheq) > 0 then 'Y' 
                    when sum(t.movi_total_efec) > 0 and 
                         sum(t.movi_total_cheq) > 0 
                         then 'Z'
              end 
              ) 
              from capta_transacciones_tn t
              where t.cuen_numero_cuenta = may.cuen_numero_cuenta
              and t.codigo_producto =MAY.codigo_producto
              and trunc(t.movi_fecha_transa)=trunc(fecha_impresion)
              and t.movi_fecha_sistema<=fecha_impresion
              group by t.cuen_numero_cuenta,t.codigo_producto
              ),'X')check_transa,             
              
               nvl((case when substr(abrevi_transa,1,27)='TRANSFERENCIA ENTRE CUENTAS' then
              (select  s.codigo_socio 
               from capta_transf_entre_cuen f,capta_cuentas_socios ct, socios1 s
               WHERE f.num_cuenta_ori = ct.cuen_numero_cuenta
               and f.codigo_producto = ct.codigo_producto
               and s.codigo_socio  = ct.codigo_socio
               and NUMERO_TRANSFER =  substr(abrevi_transa,33,length(abrevi_transa))
               and rownum = 1 
              )
              end),may.codigo_socio) CODIGO_SOCIO_ORIG_TRANSF,movi_fecha_sistema
              
          from (
             select
                dat.*
             from (
                select 
                   CDET.CODIGO_PRODUCTO,
                   CDET.CUEN_NUMERO_CUENTA,
                   CDET.CODIGO_MONEDA,
                   CDET.CODIGO_EMPRESA,
                   CDET.CODIGO_SOCIO,
                   saldo_transa,
                   max(CDET.MOVI_FECHA_IMPRESION) fecha_impresion,
                   secuencia,
                   cdet.abrevi_transa,
                   max(trunc(cdet.movi_fecha_sistema))movi_fecha_sistema  
               from capta_transa_licitud_acumulado cdet
               where 
                  cdet.cuen_numero_cuenta        =  Pn_Cuen_Numero_Cuenta
                 and cdet.codigo_producto        =   Pn_Codigo_Producto
                 and cdet.codigo_moneda          =  Pn_Codigo_Moneda
                 and cdet.codigo_empresa         =  Pn_Codigo_Empresa
                 and cdet.secuencia              =  Pn_secuencia
              group by            
                   CDET.CODIGO_PRODUCTO,
                   CDET.CUEN_NUMERO_CUENTA,
                   CDET.CODIGO_MONEDA,
                   CDET.CODIGO_EMPRESA,
                   CDET.CODIGO_SOCIO,
                   CDET.saldo_transa,
                   CDET.secuencia,
                   cdet.abrevi_transa,
                   cdet.codigo_socio 
                ) dat
             order by
                  dat.fecha_impresion desc -- En esta subquery se obtienen la maxima fecha de ipresion.
             ) may,socios1 cs
          where may.codigo_socio=cs.codigo_socio

          and may.codigo_empresa=cs.codigo_empresa  
          and rownum = 1
        );*/    
  SELECT 
                producto, 
                nro_cuenta, 
                cedula, 
                codigo_identificacion_titular, 
                nombre, 
                /*apoderado_nombre, 
                apoderado_identificacion,
                apoderado_tipo_identificacion, */
                monto, 
                tipo, 
                profesion, 
                direccion, 
                telefono, 
                ciudad, 
                empresa, 
                ciudad_sucursal,
                codigo_ocupacion_principal,
                codigo_profesion, 
                secuencia, 
                direcc_empresa, 
                actividad_empresa,
                nombre_institucion, 
                movi_fecha_impresion, 
                sucursal_imprime, 
                codigo_user_imprime,
                f_nombre_usuario (codigo_user_imprime) as nombre_user_imprime,
                check_transa,
                codigo_socio_orig_transf,                
                            
              ( select p.numero_identificacion
                from VIMACOOP.pers_personas p
                    left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as numero_id_orig_transf,
                        
              ( select  case when p.codigo_tipo_persona = 1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres
                        else pnn.razon_social end
                from VIMACOOP.pers_personas p
                    left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as nombres_orig_transf,
                          
              ( select ( select nombre 
                         from VIMACOOP.sifv_profesiones 
                         where codigo_profesion = pn.codigo_profesion)
                from VIMACOOP.pers_personas p
                    left  join VIMACOOP.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn ON pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as profesion_orig_transf,
                                    
              ( select ' Calle Principal :    ' ||d.calle_principal|| '    No:    ' ||d.numero_casa|| '        Calle Secundaria:   '||d.calle_secundaria
                from VIMACOOP.pers_direcciones d
                where codigo_persona = codigo_socio_orig_transf
                and numero_registro  = ( select max(numero_registro) from VIMACOOP.pers_direcciones
                                         where codigo_persona = codigo_socio_orig_transf ) and rownum=1
              ) as direccion_orig_transf,
                                                         
              ( select numero from  VIMACOOP.pers_telefonos_fijo tf
                where tf.codigo_persona = codigo_socio_orig_transf
                and tf.numero_registro = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo 
                                          where codigo_persona = codigo_socio_orig_transf) and rownum=1
              ) as telefono_orig_transf,
                        
              ( select vl.ciudad
                from VIMACOOP.PERS_DIRECCIONES d, VIMACOOP.VISTA_LUGARES  vl
                where codigo_persona = codigo_socio_orig_transf
                and vl.codigo_pais||vl.codigo_provincia||vl.codigo_ciudad||vl.codigo_parroquia = d.codigo_pais||d.codigo_provincia||d.codigo_ciudad||d.codigo_parroquia
                and numero_registro = ( select max(numero_registro) from VIMACOOP.pers_direcciones
                                        where codigo_persona = codigo_socio_orig_transf ) and rownum=1
              ) as ciudad_orig_transf,
                                               
              ( select  case when p.codigo_tipo_persona = 1 then ( select pt.codigo_actividad
                                                                   from VIMACOOP.pers_fuentes_ingreso pt
                                                                   where codigo_persona = p.codigo_persona
                                                                   /*and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                                                            where codigo_persona = p.codigo_persona) */
                                                                   and principal = 1 and rownum=1 )
                        else 
                            ( select pt.codigo_actividad
                              from VIMACOOP.pers_fuentes_ingreso pt
                              where codigo_persona = pnn.codigo_persona
                              /*and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                       where codigo_persona = pnn.codigo_persona )*/ 
                              and principal = 1 and rownum=1)
                        end
                from VIMACOOP.pers_personas p
                   left  join VIMACOOP.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales pnn ON pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as codigo_ocup_prinp_orig_transf,                                     

              ( select pn.codigo_profesion 
                from VIMACOOP.pers_personas p
                   left  join VIMACOOP.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales pnn ON pnn.codigo_persona = p.codigo_persona 
                where p.codigo_persona = codigo_socio_orig_transf 
              ) as codigo_prof_orig_transf, 
                                     
              ( select t.razon_social
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = codigo_socio_orig_transf
                and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                         where codigo_persona = codigo_socio_orig_transf) 
                and principal = 1
                and rownum    = 1 
              ) as nombre_institucion_orig_transf,   

              ( select calle_principal||' '||numero||' '||calle_secundaria
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = codigo_socio_orig_transf
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = codigo_socio_orig_transf) 
                and principal = 1
                and rownum    = 1 
              ) as direcc_empresa_orig_transf,  
                                                  
              ( select (select ac.descripcion from VIMACOOP.sifv_actividades_economicas ac
                        where ac.codigo = t.codigo_actividad)
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = codigo_socio_orig_transf
                /*and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                         where codigo_persona = codigo_socio_orig_transf) */
                and principal = 1
                and rownum    = 1
              ) as actividad_empresa_orig_transf,
                
                movi_fecha_sistema, 
                cod_fondos_destino,
                cod_fonds_prove, 
                otros_origen, 
                otros_destino,
                tipo_iden_realtransac, 
                nombre_realtransac, 
                ci_ruc_realtransac,
                codigo_producto, 
                abrevi_transa, 
                valor_transaccion,

        upper(( select ag.nombre_agencia
                from VIMACOOP.sifv_agencias ag
                where ag.codigo_agencia = codigo_sucursal_rea)
              ) as desc_sucursal_rea,           
              
        upper(( select ag.nombre_agencia
                from VIMACOOP.sifv_agencias ag
                where ag.codigo_agencia = codigo_sucursal_socio)
              ) as desc_sucursal_socio,
              
              ( select descripcion 
                from conf_codigo_conceptos_tran_tn conf
                where conf.codigo_producto   = tab.codigo_producto 
                and conf.codigo_transaccion  = tab.codigo_transaccion 
                and conf.codigo_concepto     = tab.codigo_concepto
                and codigo_tipo_cli          = 1
                and codigo_act_financiera    = 1 and rownum = 1 
              ) as descripcion_transaccion, 
              
                vvplaca, 
                vvmarca, 
                vvmodelo, 
                vvanio, 
                vitipo, 
                vidireccion,
                viduenio,
                gremesadora, 
                gpais_proc, 
                gnombre_remi, 
                llugar_trabajo, 
                ltiempo_aho,
                lubicacion_aho, 
                hantecesor, 
                potorgante, 
                ddeudor, 
                comprador, 
                parentesco,
                motivo, 
                numero_transaccion,
                sucursal_imprime,
                codigo_user_imprime,
                nvl(tipo_licitud,'A') tipo_licitud,
                codigo_tipo_persona,
                codigo_persona,
                
               case when TAB.codigo_tipo_persona = 1 then ( select rpn.apellido_paterno||' '||rpn.apellido_materno||' '||rpn.nombres 
                                                              from  vimacoop.pers_representantes pr 
                                                              left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=pr.codigo_persona_repres
                                                              where pr.codigo_persona =  TAB.CODIGO_PERSONA
                                                              and codigo_tipo_representante = 2 and estado = 1)   

                               when TAB.codigo_tipo_persona = 2 then ( select rpn.apellido_paterno||' '||rpn.apellido_materno||' '||rpn.nombres 
                                                              from  vimacoop.pers_representantes pr 
                                                              left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=pr.codigo_persona_repres
                                                              where pr.codigo_persona =  TAB.CODIGO_PERSONA
                                                                     and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 )
                               else ''   
                          end as apoderado_nombre,
                          
                          case when TAB.codigo_tipo_persona = 1 then ( select pr.numero_identificacion from vimacoop.pers_representantes s 
                                                                        inner join vimacoop.pers_personas pr on pr.codigo_persona=s.codigo_persona_repres
                                                                        where s.codigo_persona = TAB.CODIGO_PERSONA
                                                                        and codigo_tipo_representante = 2 and estado = 1)  
                               when TAB.codigo_tipo_persona = 2 then ( select pr.numero_identificacion from vimacoop.pers_representantes s 
                                                                        inner join vimacoop.pers_personas pr on pr.codigo_persona=s.codigo_persona_repres
                                                                        where s.codigo_persona = TAB.CODIGO_PERSONA
                                                                        and codigo_tipo_representante = 1 and estado = 1)
                          else ''   
                          end as apoderado_identificacion,
                          
                          case when codigo_tipo_persona = 1 then ( select (select abreviado from vimacoop.sifv_tipos_identificaciones tid
                                                                             where tid.codigo_tipo_identificacion = pr.codigo_tipo_identificacion)
                                                                             from vimacoop.pers_representantes s 
                                                                            inner join vimacoop.pers_personas pr on pr.codigo_persona=s.codigo_persona_repres
                                                                            where s.codigo_persona =  TAB.CODIGO_PERSONA
                                                                            and codigo_tipo_representante = 2 and estado = 1)   
                               when codigo_tipo_persona = 2 then ( select (select abreviado from vimacoop.sifv_tipos_identificaciones tid
                                                                             where tid.codigo_tipo_identificacion = pr.codigo_tipo_identificacion)
                                                                             from vimacoop.pers_representantes s 
                                                                            inner join vimacoop.pers_personas pr on pr.codigo_persona=s.codigo_persona_repres
                                                                            where s.codigo_persona =  TAB.CODIGO_PERSONA
                                                                            and codigo_tipo_representante = 2 and estado = 1)
                               else ''   
                          end as apoderado_tipo_identificacion
           
      FROM  --principal 
           (     
                select 
                         p.codigo_tipo_persona,p.codigo_persona,( select descripcion from conf_productos 
                          where codigo_producto = may.codigo_producto 
                          and codigo_empresa    = may.codigo_empresa  
                          and codigo_act_financiera = 1 ) as producto,
                        
                        ( select abreviado 
                          from vimacoop.sifv_tipos_identificaciones tid
                          where tid.codigo_tipo_identificacion = p.codigo_tipo_identificacion 
                        ) as codigo_identificacion_titular, 
                        
                          may.cuen_numero_cuenta  as nro_cuenta,  
                          p.numero_identificacion as cedula,
                          
                          case when p.codigo_tipo_persona = 1
                              then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                          else pnn.razon_social
                          end as nombre,
                        
                         /* case when p.codigo_tipo_persona = 1 then ( select rpn.apellido_paterno||' '||rpn.apellido_materno||' '||rpn.nombres 
                                                                     from vimacoop.pers_personas rp
                                                                         inner join vimacoop.pers_representantes pr on pr.codigo_persona=rp.codigo_persona
                                                                         left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=rp.codigo_persona
                                                                     where rp.codigo_persona       = p.codigo_persona 
                                                                     and codigo_tipo_representante = 3 and estado = 1)   

                               when p.codigo_tipo_persona = 2 then ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                                                     from VIMACOOP.pers_personas_naturales pn
                                                                        inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona
                                                                        left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona
                                                                     where pr.codigo_persona          = p.codigo_persona
                                                                     and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 )
                               else ''   
                          end as apoderado_nombre,                  
                          
                          case when p.codigo_tipo_persona = 1 then ( select rp.numero_identificacion
                                                                     from vimacoop.pers_personas rp
                                                                         inner join vimacoop.pers_representantes pr on pr.codigo_persona=rp.codigo_persona
                                                                         left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=rp.codigo_persona
                                                                     where  rp.codigo_persona = p.codigo_persona and codigo_tipo_representante = 3 and estado = 1)  
                               when p.codigo_tipo_persona = 2 then ( select p.numero_identificacion
                                                                     from VIMACOOP.pers_personas_naturales pn
                                                                        inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona
                                                                        left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona
                                                                     where pr.codigo_persona          = p.codigo_persona
                                                                     and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 )
                          else ''   
                          end as apoderado_identificacion,
                     
                          case when p.codigo_tipo_persona = 1 then ( select (select abreviado from vimacoop.sifv_tipos_identificaciones tid
                                                                             where tid.codigo_tipo_identificacion = rp.codigo_tipo_identificacion)
                                                                     from vimacoop.pers_personas rp
                                                                         inner join vimacoop.pers_representantes pr on pr.codigo_persona=rp.codigo_persona
                                                                         left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=rp.codigo_persona
                                                                     where rp.codigo_persona = p.codigo_persona and codigo_tipo_representante = 3 and estado = 1)   
                               when p.codigo_tipo_persona = 2 then ( select (select abreviado from vimacoop.sifv_tipos_identificaciones tid
                                                                             where tid.codigo_tipo_identificacion = p.codigo_tipo_identificacion)
                                                                     from VIMACOOP.pers_personas_naturales pn
                                                                        inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona
                                                                        left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona
                                                                     where pr.codigo_persona          = p.codigo_persona
                                                                     and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 )
                               else ''   
                          end as apoderado_tipo_identificacion,*/

                          may.saldo_transa as monto, ' ' as tipo,
                               
                          case when  p.codigo_tipo_persona in (1,2) then
                                 (select nombre from vimacoop.sifv_profesiones
                                  where codigo_profesion = pn.codigo_profesion)
                          end profesion,
                       
                        ( select ' Calle Principal :    ' ||d.calle_principal|| '    No:    ' ||d.numero_casa|| '        Calle Secundaria:   '||d.calle_secundaria
                          from VIMACOOP.pers_direcciones d
                          where codigo_persona = p.codigo_persona
                          and numero_registro  = (select max(numero_registro) from VIMACOOP.pers_direcciones
                                                  where codigo_persona = p.codigo_persona) and rownum=1
                        ) as direccion,

                        ( select numero from  VIMACOOP.pers_telefonos_fijo tf
                          where tf.codigo_persona = p.codigo_persona
                          and tf.numero_registro  = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo 
                                                     where codigo_persona = p.codigo_persona) and rownum=1
                        ) as telefono,
                       
                        ( select vl.ciudad
                          from VIMACOOP.pers_direcciones d, VIMACOOP.vista_lugares  vl
                          where codigo_persona = p.codigo_persona
                          and vl.codigo_pais||vl.codigo_provincia||vl.codigo_ciudad||vl.codigo_parroquia = d.codigo_pais||d.codigo_provincia||d.codigo_ciudad||d.codigo_parroquia
                          and numero_registro = ( select max(numero_registro) from VIMACOOP.pers_direcciones
                                                  where codigo_persona = p.codigo_persona ) and rownum=1
                        ) as ciudad,

                        ( select nombre from sifv_empresas  
                          where codigo_empresa = may.codigo_empresa 
                          and codigo_empresa   = 1 
                        ) as empresa,
                        
                        ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                          from VIMACOOP.pers_personas_naturales pn
                              inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona
                              left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona
                          where pr.codigo_persona = p.codigo_persona
                          and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 
                        ) as representante,
                       
                        ( select vl.ciudad
                          from VIMACOOP.PERS_DIRECCIONES d, VIMACOOP.VISTA_LUGARES  vl
                          where codigo_persona = p.codigo_persona
                          and vl.codigo_pais||vl.codigo_provincia||vl.codigo_ciudad||vl.codigo_parroquia = d.codigo_pais||d.codigo_provincia||d.codigo_ciudad||d.codigo_parroquia
                          and numero_registro  = ( select max(numero_registro) from VIMACOOP.pers_direcciones
                                                   where codigo_persona = p.codigo_persona ) 
                          and rownum = 1
                        ) as ciudad_sucursal,

                          case when p.codigo_tipo_persona in(1) then ( select pt.codigo_actividad
                                                                       from VIMACOOP.pers_fuentes_ingreso pt
                                                                       where codigo_persona = p.codigo_persona
                                                                       /*and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                                                               where codigo_persona = p.codigo_persona) */
                                                                       and principal = 1 and rownum = 1 )                            
                          else
                               ( select pt.codigo_actividad
                                 from VIMACOOP.pers_fuentes_ingreso pt
                                 where codigo_persona = pnn.codigo_persona
                                 /*and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                         where codigo_persona = pnn.codigo_persona)*/ 
                                 and principal = 1 and rownum=1 )
                          end as codigo_ocupacion_principal,
                          
                          pn.codigo_profesion, secuencia,
                        ( select calle_principal||' '||numero||' '||calle_secundaria
                          from VIMACOOP.pers_fuentes_ingreso t
                          where codigo_persona = p.codigo_persona
                          and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                  where codigo_persona = p.codigo_persona) and principal=1
                          and rownum = 1 
                        ) as Direcc_empresa,
                          
                        ( select t.razon_social
                          from VIMACOOP.pers_fuentes_ingreso t
                          where codigo_persona = p.codigo_persona
                          and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                   where codigo_persona = p.codigo_persona) 
                          and principal = 1
                          and rownum    = 1
                        ) as Nombre_Institucion,
                          
                        ( select ( select ac.descripcion from VIMACOOP.sifv_actividades_economicas ac
                                   where ac.codigo = t.codigo_actividad)
                          from VIMACOOP.pers_fuentes_ingreso t
                          where codigo_persona = p.codigo_persona
                          /*and numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                                   where codigo_persona = p.codigo_persona) */
                          and principal = 1
                          and rownum    = 1
                        ) as Actividad_empresa,
                          
                          fecha_impresion movi_fecha_impresion,
                    NVL(( select (case when sum(t.movi_total_efec) > 0 then 'X' 
                                       when sum(t.movi_total_cheq) > 0 then 'Y' 
                                       when sum(t.movi_total_efec) > 0 and sum(t.movi_total_cheq) > 0 then 'Z'
                                  end )
                          from capta_transacciones_tn t
                          where t.cuen_numero_cuenta     = may.cuen_numero_cuenta
                          and t.codigo_producto          = may.codigo_producto
                          and trunc(t.movi_fecha_transa) = trunc(fecha_impresion)
                          and t.movi_fecha_sistema       <= fecha_impresion
                          group by t.cuen_numero_cuenta, t.codigo_producto
                        ) ,'X' 
                        ) as check_transa,             
                          
                    nvl(( case when substr(abrevi_transa,1,27)='TRANSFERENCIA ENTRE CUENTAS' then
                                     (  select  p.codigo_persona 
                                        from capta_cuentas_socios ct
                                             inner join capta_transf_entre_cuen f on f.num_cuenta_ori = ct.cuen_numero_cuenta
                                                   and f.codigo_producto = ct.codigo_producto
                                             inner join VIMACOOP.pers_personas p on p.codigo_persona = ct.codigo_socio
                                             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = ct.codigo_socio
                                             left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = ct.codigo_socio
                                        where numero_transfer  = substr(abrevi_transa,33,length(abrevi_transa)) 
                                     )
                           end 
                        ) ,may.codigo_socio 
                        ) as codigo_socio_orig_transf,
                          
                          movi_fecha_sistema,
                        ( select cod_fondos_destino from capta_licitud_datos dl where secuencia = may.secuencia and   rownum    = 1) as cod_fondos_destino,
                        ( select cod_fonds_prove from capta_licitud_datos dl where secuencia = may.secuencia and   rownum    = 1) as cod_fonds_prove,
                        ( select otros_origen from capta_licitud_datos dl where secuencia = may.secuencia and   rownum    = 1) as otros_origen,                     
                        ( case when (tipo_licitud ='C' and ( select count(otros_destino) from capta_licitud_datos dl where secuencia=may.secuencia and rownum = 1 ) >0 )
                                     then  ( select otros_destino from capta_licitud_datos dl where secuencia = may.secuencia and rownum = 1)
                          else                
                               ( select cc.obs_descre from capta_transacciones_tn tn , cred_creditos cc
                                 where tn.codigo_movimiento     = codigo_movimiento_licitud
                                 and to_char(cc.numero_credito) = (movi_numero_comprob)
                                 and tn.codigo_producto         = 1
                                 and tn.codigo_transaccion      = 3 
                                 and tn.codigo_concepto         = 8
                               )
                          end
                        ) as otros_destino,
                          
                        ( select tipo_iden_realtransac 
                          from capta_licitud_datos dl 
                          where secuencia = may.secuencia 
                          and rownum      = 1
                        ) as tipo_iden_realtransac,
                                  
                        ( select nombre_realtransac 
                          from capta_licitud_datos dl 
                          where secuencia = may.secuencia 
                          and   rownum    = 1
                        ) as nombre_realtransac,
                                  
                        ( select ci_ruc_realtransac 
                          from capta_licitud_datos dl 
                          where secuencia =  may.secuencia 
                          and   rownum    = 1
                        ) as ci_ruc_realtransac,

                          codigo_producto, 
                          may.abrevi_transa, 
                          may.valor_transaccion, 
                          may.codigo_sucursal as codigo_sucursal_rea,
                          ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)    as codigo_sucursal_socio, 
                          may.codigo_transaccion, 
                          may.codigo_concepto,

                        ( select vvplaca        from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vvplaca,
                        ( select vvmarca        from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vvmarca,
                        ( select vvmodelo       from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vvmodelo,
                        ( select vvanio         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vvanio,
                        ( select vitipo         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vitipo,
                        ( select vidireccion    from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as vidireccion,    
                        ( select viduenio       from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as viduenio, 
                        ( select gremesadora    from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as gremesadora,              
                        ( select gpais_proc     from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as gpais_proc,   
                        ( select gnombre_remi   from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as gnombre_remi,              
                        ( select llugar_trabajo from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as llugar_trabajo, 
                        ( select ltiempo_aho    from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as ltiempo_aho, 
                        ( select lubicacion_aho from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as lubicacion_aho, 
                        ( select hantecesor     from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as hantecesor, 
                        ( select potorgante     from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as potorgante, 
                        ( select ddeudor        from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as ddeudor, 
                        ( select comprador      from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as comprador, 
                        ( select parentesco     from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as parentesco, 
                        ( select motivo         from capta_licitud_datos_origen where secuencia = may.secuencia and rownum = 1) as motivo,
                  
                          numero_transaccion,  
                          sucursal_imprime,
                          codigo_user_imprime, 
                          tipo_licitud
                from (
                       select
                              dat.*
                       from (
                              select 
                                     cdet.codigo_producto,
                                     cdet.cuen_numero_cuenta,
                                     cdet.codigo_moneda,
                                     cdet.codigo_empresa,
                                     cdet.codigo_socio,
                                     saldo_transa,
                                 max(cdet.movi_fecha_impresion) as fecha_impresion,
                                 max(cdet.codigo_user_imprime ) as codigo_user_imprime,
                                 max(cdet.sucursal_imprime )    as sucursal_imprime,
                                     secuencia,
                                     cdet.abrevi_transa,
                                 max(trunc(movi_fecha_sistema)) as movi_fecha_sistema,
                                 max(codigo_movimiento)         as codigo_movimiento_licitud,
                                 max(nvl(valor_transaccion,0))  as valor_transaccion ,
                                 max(cdet.codigo_sucursal)      as codigo_sucursal,
                                         
                                     cdet.codigo_transaccion,
                                     cdet.codigo_concepto,
                                     cdet.tipo_licitud,
                                     
                                     case when cdet.tipo_licitud = 'C' 
                                               then 'Cr¿dito No. ' || ( select max(movi_numero_comprob) 
                                                                        from capta_transacciones_tn
                                                                        where codigo_movimiento = (cdet.codigo_movimiento)) || ' otorgado por la Cooperativa CREA'
                                          when cdet.tipo_licitud = 'B'
                                               then ( select max(movi_numero_comprob) from capta_transacciones_tn
                                                      where codigo_movimiento = (cdet.codigo_movimiento) )
                                          when cdet.tipo_licitud = 'D'
                                               then 'Mi cuenta de ahorros No. ' ||( select max(cuen_numero_cuenta) 
                                                                                    from capta_transacciones_tn
                                                                                    where codigo_movimiento = (cdet.codigo_movimiento)) || ' en la Cooperativa CREA'
                                     else to_char( cdet.cuen_numero_cuenta) 
                                     end as numero_transaccion
                                        
                              from  capta_transa_licitud_acumulado cdet   
                              where cdet.secuencia = pn_secuencia
                              group by cdet.codigo_producto, cdet.cuen_numero_cuenta, cdet.codigo_moneda,
                                       cdet.codigo_empresa, cdet.codigo_socio, cdet.saldo_transa, cdet.secuencia,
                                       cdet.abrevi_transa, cdet.codigo_transaccion, cdet.codigo_concepto, 
                                       cdet.codigo_movimiento, cdet.tipo_licitud
                            ) dat
                       order by dat.fecha_impresion desc -- En esta subquery se obtienen la maxima fecha de ipresion.
                     ) may, 
                       VIMACOOP.pers_personas p
                            left  join VIMACOOP.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                            left join VIMACOOP.pers_personas_no_naturales pnn ON pnn.codigo_persona = p.codigo_persona
                where may.codigo_socio = p.codigo_persona
                and rownum = 1
           )  tab; 
           
   END P_DAT_REIM_LICITUD;     
   
   
PROCEDURE P_REIMPRIME_LICITUD (Pn_codigo_socio         IN     VARCHAR2,
                               Pd_fecha_ini            IN     DATE,
                               Pd_fecha_fin            IN     DATE,
                               Pv_opcion               IN     VARCHAR2,
                               Pv_Error                OUT    VARCHAR2,
                               C_LICITUD               OUT ref_cursor)
IS
   BEGIN
            IF Pv_opcion='F' THEN
                OPEN C_LICITUD FOR
                    /* select sc.codigo_socio,
                            cuen_numero_cuenta,
                            codigo_producto,
                            case when sc.codigo_identificacion = 'R' 
                            then sc.mcli_razon_social 
                            else sc.MCLI_APELLIDO_PAT||' '||sc.MCLI_APELLIDO_MAT||' '||sc.MCLI_NOMBRES
                            end socio, 
                            saldo_transa,
                            movi_fecha_impresion,
                            (select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema
                            where codigo_usuario= la.codigo_usuario ) usuario, 
                            secuencia, 
                            ''
                     from capta_transa_licitud_acumulado la, socios1 sc
                     where la.codigo_socio=sc.codigo_socio 
                     and trunc(movi_fecha_impresion) >= Pd_fecha_ini 
                     and trunc(movi_fecha_impresion) <= Pd_fecha_fin
                     ORDER BY SOCIO;*/ 
                     /*--------------------------------------------------*/
                     
                     select s.codigo_persona,
                            la.cuen_numero_cuenta,
                            la.codigo_producto,
                            case when s.codigo_tipo_persona = 1 
                            then s.nombres
                            else s.razon_social end AS socio,
                            la.saldo_transa,
                            la.movi_fecha_impresion,
                            (select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema
                            where codigo_usuario= la.codigo_usuario ) usuario, 
                            la.secuencia, 
                            ''
                     from capta_transa_licitud_acumulado la 
                     inner join ( 
                             select p.*,
                                    pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                                    pnn.razon_social
                            from VIMACOOP.pers_personas p
                            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                            left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                     )s on s.CODIGO_PERSONA = la.codigo_socio
                     where trunc(movi_fecha_impresion) >= Pd_fecha_ini 
                     and trunc(movi_fecha_impresion) <= Pd_fecha_fin
                     ORDER BY SOCIO;
                      
                     /*--------------------------------------------------*/
                     
                   ELSE
                     OPEN C_LICITUD FOR
                     /*select sc.codigo_socio, 
                            cuen_numero_cuenta,
                            codigo_producto,
                            case when sc.codigo_identificacion = 'R' 
                            then sc.mcli_razon_social 
                            else sc.MCLI_APELLIDO_PAT||' '||sc.MCLI_APELLIDO_MAT||' '||sc.MCLI_NOMBRES
                            end socio, 
                            saldo_transa,
                            movi_fecha_impresion,
                            (select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema
                             where codigo_usuario= la.codigo_usuario ) usuario, 
                             secuencia,
                             ''
                      from capta_transa_licitud_acumulado la, socios1 sc
                      where la.codigo_socio=sc.codigo_socio and la.codigo_socio=Pn_codigo_socio
                      ORDER BY SOCIO;*/ 
                      
                      /*-------------------------------------------------*/ 
                      
                      select s.codigo_persona, 
                             la.cuen_numero_cuenta,
                             la.codigo_producto,
                             case when s.codigo_tipo_persona = 1 
                             then s.nombres
                             else s.razon_social end AS socio,
                             la.saldo_transa,
                             la.movi_fecha_impresion,
                             (select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema
                              where codigo_usuario= la.codigo_usuario ) usuario, 
                              secuencia,
                             ''
                      from capta_transa_licitud_acumulado la
                      inner join ( 
                             select p.*,
                                    pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                                    pnn.razon_social
                            from VIMACOOP.pers_personas p
                            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                            left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                      )s on s.CODIGO_PERSONA = la.codigo_socio
                      
                      where la.codigo_socio=Pn_codigo_socio
                      ORDER BY SOCIO;
                      
                      /*-------------------------------------------------*/
                      
             END IF;          
   EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;
 END P_REIMPRIME_LICITUD;

   --agregado el 24/01/2018
   PROCEDURE P_GRABA_SERIES_BILLETES (
      Pn_Codigo_Empresa       IN     NUMBER,
      Pn_Codigo_moneda        IN     NUMBER,
      Pn_codigo_Desglose      IN     NUMBER,
      Pn_Codigo_Producto      IN     NUMBER,
      Pn_Codigo_Transaccion   IN     NUMBER,
      Pn_Codigo_Concepto      IN     NUMBER,
      Pn_NumeroTrx            IN     NUMBER,
      pv_serie_billete        IN     varchar2,
      Pn_val_transa_cod_desg  IN     NUMBER,
      Pv_Error                OUT    VARCHAR2)
   IS
    Ln_NUM  NUMBER:=0;
   begin
      Pv_Error := NULL;
     

      
         SELECT COUNT(*)
               INTO Ln_NUM
               FROM CAPTA_TRANSA_SERIES_BILLETES
               WHERE CODIGO_MOVIMIENTO=Pn_NumeroTrx
               AND CODIGO_DESGLOSE=Pn_codigo_Desglose
               AND NUMERO_SERIE_BILLETES=pv_serie_billete;
               
              IF Ln_NUM=0 THEN
               BEGIN
               INSERT INTO CAPTA_TRANSA_SERIES_BILLETES
               VALUES (
               sysdate, 
               Pn_Codigo_moneda,
               Pn_codigo_Desglose,
               Pn_NumeroTrx, --CODIGO_MOVIMIENTO
               pv_serie_billete, 
               Pn_val_transa_cod_desg,
               Pn_Codigo_Transaccion,
               Pn_Codigo_Concepto,
               Pn_Codigo_Producto,
               Pn_Codigo_Empresa
               );
               EXCEPTION WHEN OTHERS THEN
               PV_ERROR:='Error al Guardar Series de Billetes ' || sqlerrm;
               return;
                end;
       else
       PV_ERROR:='Ya existe serie de billete ' || pv_serie_billete;
       return;
       END if;
              

 


   END P_GRABA_SERIES_BILLETES;

  --===============================================================
  --=============================================================== 
   PROCEDURE P_GRABA_SERIES_BILL_OT (
              Pn_Codigo_Empresa       IN     NUMBER,
              Pn_Codigo_moneda        IN     NUMBER,
              Pn_codigo_Desglose      IN     NUMBER,
              Pn_Codigo_Producto      IN     NUMBER,
              Pn_Codigo_Transaccion   IN     NUMBER,
              Pn_Codigo_Concepto      IN     NUMBER,
              Pn_NumeroTrx            IN     NUMBER,
              pv_serie_billete        IN     varchar2,
              Pn_val_transa_cod_desg  IN     NUMBER,
              Pv_Error                OUT    VARCHAR2)
   IS
    Ln_NUM  NUMBER:=0;
   BEGIN
      Pv_Error := NULL;
      
       SELECT COUNT(*)
       INTO Ln_NUM
       FROM CAPTA_TRANSA_SERIES_BILL_OT
       WHERE CODIGO_MOVIMIENTO_OT=Pn_NumeroTrx
       AND CODIGO_DESGLOSE=Pn_codigo_Desglose
       AND NUMERO_SERIE_BILLETES=pv_serie_billete;

       IF Ln_NUM=0 THEN
         BEGIN
         INSERT INTO CAPTA_TRANSA_SERIES_BILL_OT
         VALUES (
         sysdate, 
         Pn_Codigo_moneda,
         Pn_codigo_Desglose,
         Pn_NumeroTrx, --CODIGO_MOVIMIENTO
         pv_serie_billete, 
         Pn_val_transa_cod_desg,
         Pn_Codigo_Transaccion,
         Pn_Codigo_Concepto,
         Pn_Codigo_Producto,
         Pn_Codigo_Empresa
          );
         EXCEPTION WHEN OTHERS THEN
         PV_ERROR:='Error al Guardar Series de Billetes Ot transacciones' || sqlerrm;
         return;
         end;

       else
       PV_ERROR:='Ya existe serie de billete Ot transacciones' || pv_serie_billete ||';' || sqlerrm;
       return;
       END if;
 
   END P_GRABA_SERIES_BILL_OT;

   --------------------------------------------------------------------------------------                            
   ---verifica si la transaccion omite el registro de la serie de billetes
   PROCEDURE P_VERIFICA_REG_SERIES_BILL (Pn_Codigo_Empresa       IN     NUMBER,
                                         Pn_Codigo_moneda        IN     NUMBER,
                                         Pn_Codigo_Producto      IN     NUMBER,
                                         Pn_Codigo_Transaccion   IN     NUMBER,
                                         Pn_Codigo_Concepto      IN     NUMBER,
                                         pv_omite_registro       OUT    VARCHAR2,
                                         Pv_Error                OUT    VARCHAR2)
   IS
      ln_contador                        number:=0;
   BEGIN
      Pv_Error := NULL;

      select count(*) 
      INTO ln_contador
      from capta_transa_omite_reg_bill
      where codigo_concepto=Pn_Codigo_Concepto
      and codigo_transaccion=Pn_Codigo_Transaccion
      and codigo_producto=Pn_Codigo_Producto
      and codigo_act_financiera=1
      and codigo_moneda=Pn_Codigo_moneda 
      and codigo_empresa=Pn_Codigo_Empresa;
      
      if ln_contador>0 then
         pv_omite_registro:='S';
      else
         pv_omite_registro:='N';
      end if;
      
   EXCEPTION WHEN OTHERS THEN
      Pv_Error :='-PK_TRANSACCIONES.P_VERIFICA_REG_SERIES_BILL- Error general.. ' || (SQLERRM);
      return;
   END P_VERIFICA_REG_SERIES_BILL;

   --===============================================================
   --===============================================================

   PROCEDURE P_VERIFICA_ASIENTO_CONTA_TN (Pn_Codigo_Usuario       IN  NUMBER,
                                          Pn_Codigo_Moneda        IN  NUMBER,
                                          Pn_Codigo_Producto      IN  NUMBER,
                                          Pn_Codigo_Transaccion   IN  NUMBER,
                                          Pn_Codigo_Concepto      IN  NUMBER,
                                          Pn_Codigo_Empresa       IN  NUMBER,
                                          Pv_elige_cta_contable   OUT VARCHAR2,
                                          Pv_error                out VARCHAR2)
   IS
        Ln_codigo_proc_contable        number:=0;
        ln_cambia_cuenta               number:=0;
   BEGIN
        begin
            SELECT CODIGO_PROC_CONTABLE
            into Ln_codigo_proc_contable
            FROM CONF_PROCESOS_CONTABLES_TN
            WHERE  codigo_empresa        = Pn_Codigo_Empresa
            AND    codigo_moneda         = Pn_Codigo_Moneda
            AND    codigo_act_financiera = 1 --Pn_ActividadFinanciera
            AND    codigo_producto       = Pn_Codigo_Producto
            AND    codigo_transaccion    = Pn_Codigo_Transaccion
            AND    codigo_concepto       = Pn_Codigo_Concepto
            AND    codigo_tipo_cli       = 1 --Pn_TipoCliente 
            AND    TIPO=2; --2=OFIC. PERTENECE EL SOCIO
        exception when no_data_found then 
            ln_codigo_proc_contable:=0; 
        when others then 
            pv_error:='-PK_TRANSACCIONES.P_VERIFICA_CONTA_TN- Error al tratar de obtener proceso contable...' || sqlerrm;
            return;
        end;        
        
        if ln_codigo_proc_contable>0 then 
             --significa que existe proceso contable configurado
            select count(*)
            into ln_cambia_cuenta
            from conf_detalle_procesos_conta
            where codigo_proc_contable=ln_codigo_proc_contable
            and codigo_campo=5;  --Codigo 5=Elige cuenta contable
            
            if ln_cambia_cuenta>1 then 
               pv_error:='No puede exister mas de una cuenta contable para elegir.. Error en configuracion Proc. Contable Nro: ' || ln_codigo_proc_contable;
               return;
            end if;
            
            if ln_cambia_cuenta=1 then 
               Pv_elige_cta_contable:='S';
            ELSE
               Pv_elige_cta_contable:='N';
            end if;
        else
             --no existe procesos contables y busca directamente transaccion.
             SELECT count(*)
             into ln_cambia_cuenta
             FROM CONF_DETALLE_CONTABILIZA_TN 
             WHERE codigo_concepto=Pn_Codigo_Concepto
             and codigo_transaccion = Pn_Codigo_Transaccion
             and codigo_producto=Pn_Codigo_Producto
             AND codigo_act_financiera = 1
             AND codigo_moneda=Pn_Codigo_Moneda
             AND codigo_tipo_cli=1
             and codigo_campo=5; --Codigo 5=Elige cuenta contable

            if ln_cambia_cuenta>1 then 
               pv_error:='No puede exister mas de una cuenta contable para elegir.. Error en configuracion de Transccion Contable.';
               return;
            end if;
            
            if ln_cambia_cuenta=1 then 
               Pv_elige_cta_contable:='S';
            ELSE
               Pv_elige_cta_contable:='N';
            end if;             
        end if;
   END P_VERIFICA_ASIENTO_CONTA_TN;

   --creado el 30/11/2020
   --===============================================================
   --===============================================================
  

PROCEDURE P_OBTIENE_TRANSACCION (Pn_Codigo_empresa        in number,
                                   Pn_Codigo_Moneda         in number,
                                   Pn_Codigo_Producto       in number,
                                   Pn_Cuen_Numero_cuenta    in number,
                                   Pn_NumeroTrx             in number,
                                   Pd_fecha_transa          in date,
                                   C_TRANSACCION_TN         out ref_cursor,
                                   pv_error                 out varchar2
                                   )

   IS
     ln_codigo_socio     number:=0; 
     lv_cuenta_ahorros   varchar2(100); 
     ld_fecha_apertura   date;
   BEGIN
     begin--==Datos Certificados para socios cuenta activa.
       /*select codigo_socio, cuenta_ahorros, case when length(trim(fecha_certificados))>0 then fecha_certificados else fecha_apertura_ahorros end FECHA_APERTURA_CERTIFICADOS
        into ln_codigo_socio, lv_cuenta_ahorros, ld_fecha_apertura
              from (
                    SELECT CT.CODIGO_SOCIO,
                    Lpad(s.codigo_sucursal,3,'0') || '-' || Lpad(ct.codigo_producto,3,'0') || '-' || Lpad(ct.cuen_numero_cuenta,8,'0') CUENTA_AHORROS,
                    --'0000' || cuen_numero_cuenta CUENTA_AHORROS, 
                    CUEN_FECHA_APERTURA FECHA_APERTURA_AHORROS,
                    (select MAX(cuen_fecha_apertura) from CAPTA_CUENTAS_SOCIOS where codigo_socio=ct.codigo_socio and codigo_producto=2 and codigo_estado=1) fecha_certificados
                    FROM CAPTA_CUENTAS_SOCIOS CT, SOCIOS S 
                    WHERE ct.cuen_numero_cuenta = Pn_Cuen_Numero_cuenta
                    and CT.CODIGO_SOCIO=S.CODIGO_SOCIO
                    AND CT.CODIGO_EMPRESA=1 
                    and codigo_estado=1
                    AND codigo_producto=Pn_Codigo_Producto --ahorros
              ) tab;*/
          SELECT codigo_socio, 
                 cuenta_ahorros, 
                 case when length(trim(fecha_certificados))>0 then fecha_certificados 
                 else fecha_apertura_ahorros end as fecha_apertura_certificados
          INTO ln_codigo_socio, lv_cuenta_ahorros, ld_fecha_apertura
          FROM (
                select ct.codigo_socio,
                       lpad(( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag),3,'0') || '-' || lpad(ct.codigo_producto,3,'0') || '-' || lpad(ct.cuen_numero_cuenta,8,'0') as cuenta_ahorros,
                       --'0000' || cuen_numero_cuenta as cuenta_ahorros, 
                       cuen_fecha_apertura as fecha_apertura_ahorros,
                     ( select max(cuen_fecha_apertura) 
                       from capta_cuentas_socios 
                       where codigo_socio  = ct.codigo_socio 
                       and codigo_producto = 2 
                       and codigo_estado   = 1 
                     ) as fecha_certificados
                     
                from capta_cuentas_socios ct
                     inner join VIMACOOP.pers_personas p on p.codigo_persona = ct.codigo_socio
                     left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where ct.cuen_numero_cuenta = pn_cuen_numero_cuenta
                and   ct.codigo_empresa     = 1 
                and   codigo_estado         = 1
                and   codigo_producto       = pn_codigo_producto --ahorros
              ) tab;              
     exception when others then
       ln_codigo_socio:=0; 
       lv_cuenta_ahorros:=null; 
       ld_fecha_apertura:=null; 
     end;       
      
      OPEN C_TRANSACCION_TN FOR
      /*SELECT A.CODIGO_MOVIMIENTO,A.CODIGO_MONEDA,A.CODIGO_TIPO_CLI,A.CODIGO_PRODUCTO,A.CODIGO_TRANSACCION,A.CODIGO_CONCEPTO,
         (SELECT descripcion
           FROM CONF_CODIGO_CONCEPTOS_TRAN_TN
           WHERE     codigo_producto = A.CODIGO_PRODUCTO
                AND codigo_moneda = A.CODIGO_MONEDA
                AND codigo_tipo_cli = 1
                AND codigo_act_financiera = 1
                AND codigo_transaccion = A.CODIGO_TRANSACCION
                AND codigo_concepto=A.CODIGO_CONCEPTO
                AND codigo_empresa = A.CODIGO_EMPRESA) DESC_CONCEPTO_TN,
             A.CUEN_NUMERO_CUENTA,
             C.CUEN_NOMBRE,CASE WHEN SING_TIPOPERSONA = 1 THEN B.MCLI_NOMBRES|| ' '||B.MCLI_APELLIDO_PAT|| ' '||B.MCLI_APELLIDO_MAT 
             ELSE B.MCLI_RAZON_SOCIAL END NOMBRES_SOCIO,C.CUEN_SALDO_DISP,C.CUEN_SALDO_TOTAL,B.CODIGO_SOCIO,B.MCLI_NUMERO_ID,
             A.CUEN_NUMERO_LIBRETA,A.MOVI_NUMERO_COMPROB,A.MOVI_TOTAL_EFEC,A.MOVI_TOTAL_CHEQ,A.MOVI_OBSERVAC,A.MOVI_TOTAL_TRANSA,
             (select cue_codigo from CAPTA_TRANSACCIONES_BANCOS where codigo_movimiento = a.codigo_movimiento and codigo_empresa = a.codigo_empresa) cue_codigo_banco,
             A.MOVI_FECHA_TRANSA,A.CODIGO_USUARIO, f_nombre_usuario(A.CODIGO_USUARIO) NOMBRE_USUARIO,
             (Select D.CEDULA_REALIZA_TRANSA from CAPTA_TRANSA_DATOS_ADIC D WHERE D.CODIGO_MOVIMIENTO = A.CODIGO_MOVIMIENTO ) CEDULA_REALIZA_TRANSA,
             (Select D.NOMBRE_REALIZA_TRANSA from CAPTA_TRANSA_DATOS_ADIC D WHERE D.CODIGO_MOVIMIENTO = A.CODIGO_MOVIMIENTO ) NOMBRE_REALIZA_TRANSA,
             lv_cuenta_ahorros cuenta_ahorros, ld_fecha_apertura fecha_apertura_cuenta
             --, D.CEDULA_REALIZA_TRANSA, D.NOMBRE_REALIZA_TRANSA
      FROM CAPTA_TRANSACCIONES_TN A,SOCIOS B, CAPTA_CUENTAS_SOCIOS C
      --, CAPTA_TRANSA_DATOS_ADIC D
      WHERE trunc(movi_fecha_transa)=trunc(Pd_fecha_transa)
      AND A.CODIGO_MOVIMIENTO=Pn_NumeroTrx
      AND A.CUEN_NUMERO_CUENTA=Pn_Cuen_Numero_cuenta    
      AND A.CODIGO_PRODUCTO=Pn_Codigo_Producto    
      AND A.CODIGO_MONEDA=Pn_Codigo_Moneda
      AND A.CODIGO_EMPRESA=Pn_Codigo_Empresa   
      AND A.CODIGO_ACT_FINANCIERA=1
      AND A.CODIGO_TIPO_CLI=1
      AND B.CODIGO_EMPRESA = C.CODIGO_EMPRESA
      AND B.CODIGO_SOCIO = C.CODIGO_SOCIO
      AND A.CODIGO_EMPRESA = C.CODIGO_EMPRESA
      AND A.CODIGO_TIPO_CLI = C.CODIGO_TIPO_CLI
      AND A.CODIGO_ACT_FINANCIERA = C.CODIGO_ACT_FINANCIERA
      AND A.CODIGO_MONEDA = C.CODIGO_MONEDA
      AND A.CODIGO_PRODUCTO = C.CODIGO_PRODUCTO
      AND A.CUEN_NUMERO_CUENTA = C.CUEN_NUMERO_CUENTA;
      --AND A.CODIGO_MOVIMIENTO = D.CODIGO_MOVIMIENTO;*/
      SELECT a.codigo_movimiento, a.codigo_moneda, a.codigo_tipo_cli, 
             a.codigo_producto, a.codigo_transaccion, a.codigo_concepto,
           
           ( select descripcion
             from conf_codigo_conceptos_tran_tn
             where codigo_producto     = a.codigo_producto
             and codigo_moneda         = a.codigo_moneda
             and codigo_tipo_cli       = 1
             and codigo_act_financiera = 1
             and codigo_transaccion    = a.codigo_transaccion
             and codigo_concepto       = a.codigo_concepto
             and codigo_empresa        = a.codigo_empresa
           ) as desc_concepto_tn,
           
             a.cuen_numero_cuenta,
             c.cuen_nombre,
             case when p.codigo_tipo_persona = 1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
             else op.razon_social 
             end as nombres_socio, 
             
             c.cuen_saldo_disp, 
             c.cuen_saldo_total,
             p.codigo_persona        as codigo_socio,
             p.numero_identificacion as mcli_numero_id,
             a.cuen_numero_libreta, 
             a.movi_numero_comprob, 
             a.movi_total_efec, 
             a.movi_total_cheq, 
             a.movi_observac, 
             a.movi_total_transa,
           
           ( select cue_codigo 
             from capta_transacciones_bancos 
             where codigo_movimiento = a.codigo_movimiento 
             and codigo_empresa      = a.codigo_empresa
           ) as cue_codigo_banco,
             
             a.movi_fecha_transa, 
             a.codigo_usuario,
             f_nombre_usuario(a.codigo_usuario) nombre_usuario,
           ( select d.cedula_realiza_transa 
             from capta_transa_datos_adic d 
             where d.codigo_movimiento = a.codigo_movimiento 
           ) as cedula_realiza_transa,
           
           ( select d.nombre_realiza_transa 
             from capta_transa_datos_adic d 
             where d.codigo_movimiento = a.codigo_movimiento 
           ) as nombre_realiza_transa,
           lv_cuenta_ahorros cuenta_ahorros,
           ld_fecha_apertura fecha_apertura_cuenta,
          spi.codigo_institucion_financiera ,
          spi.cta_beneficiario_ordenante,
          spi.nombre_beneficiario_ordenante,
          spi.tipo_institucion_financiera

    FROM  capta_cuentas_socios c 
          inner join VIMACOOP.pers_personas p on c.codigo_socio = p.codigo_persona 
          left join capta_transacciones_tn a on c.cuen_numero_cuenta = a.cuen_numero_cuenta
                    and a.codigo_producto = c.codigo_producto
          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = c.codigo_socio
          left join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona = c.codigo_socio 
          left join CAPTA_TRANSA_SPI_SPL spi on spi.codigo_movimiento = a.codigo_movimiento
    WHERE a.codigo_tipo_cli     = c.codigo_tipo_cli
    AND a.codigo_producto       = pn_codigo_producto
    AND a.cuen_numero_cuenta    = pn_cuen_numero_cuenta
    AND a.codigo_movimiento     = pn_numerotrx
    AND a.codigo_act_financiera = 1
    AND a.codigo_tipo_cli       = 1
    AND a.codigo_moneda         = pn_codigo_moneda
    AND a.codigo_empresa        = pn_codigo_empresa;
        
   EXCEPTION WHEN OTHERS THEN
     pv_error:='Error al tratar de obtener la transaccion...' || sqlerrm;
   END P_OBTIENE_TRANSACCION;

   --Resumen transacciones diarias
   --===============================================================
   --===============================================================
   PROCEDURE P_LISTA_USUARIOS_TRANSA (pv_tipo_busqueda         in varchar2,
                                      pv_filtro                in varchar2,
                                      pn_codigo_sucursal       in number,
                                      pv_codigo_rol            in varchar2,
                                      C_USUARIOS_TRANSA        out ref_cursor,
                                      pv_error                 out varchar2)

   IS
   BEGIN
     if pv_codigo_rol = 'SUP_OPERA' then
       if pv_tipo_busqueda = 'NOM' then
         OPEN C_USUARIOS_TRANSA FOR
          select ap.codigo_sucursal,suc.descripcion descripcion_sucursal, 
                 ap.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombres_usuarios, 
                 ur.codigo_rol,ur.descripcion descripcion_rol,ap.fecha_sistema 
          from caja_apertura_caja ap,
               sifv_sucursales suc,
               sifv_usuarios_sistema us,
               sifv_usuarios_roles ur
          where trunc(ap.fecha_sistema) = trunc(sysdate)
          and ap.codigo_sucursal = pn_codigo_sucursal
          and ap.codigo_sucursal = suc.codigo_sucursal
          and ap.codigo_usuario = us.codigo_usuario
          and ap.codigo_usuario = ur.codigo_usuario
          and ap.codigo_sucursal = ur.codigo_sucursal
          and upper(us.usu_apellidos || us.usu_nombres) like '%' || upper(pv_filtro) || '%'
          and ap.estado = 'A'
          order by nombres_usuarios;
             
       end if;
       
       if pv_tipo_busqueda = 'CED' then
         OPEN C_USUARIOS_TRANSA FOR
          select ap.codigo_sucursal,suc.descripcion descripcion_sucursal, 
                 ap.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombres_usuarios, 
                 ur.codigo_rol,ur.descripcion descripcion_rol,ap.fecha_sistema 
          from caja_apertura_caja ap,
               sifv_sucursales suc,
               sifv_usuarios_sistema us,
               sifv_usuarios_roles ur
          where trunc(ap.fecha_sistema) = trunc(sysdate)
          and ap.codigo_sucursal = pn_codigo_sucursal
          and ap.codigo_sucursal = suc.codigo_sucursal
          and ap.codigo_usuario = us.codigo_usuario
          and ap.codigo_usuario = ur.codigo_usuario
          and ap.codigo_sucursal = ur.codigo_sucursal
          and trim(us.usu_cedula) = pv_filtro
          and ap.estado = 'A'
          order by nombres_usuarios;
            
       end if;    
     end if;
     
     if pv_codigo_rol = 'ASIS_OPE' then
       if pv_tipo_busqueda = 'NOM' then
         OPEN C_USUARIOS_TRANSA FOR
           select ap.codigo_sucursal,suc.descripcion descripcion_sucursal, 
                     ap.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombres_usuarios, 
                     ur.codigo_rol,ur.descripcion descripcion_rol,ap.fecha_sistema 
              from caja_apertura_caja ap,
                   sifv_sucursales suc,
                   sifv_usuarios_sistema us,
                   sifv_usuarios_roles ur
              where trunc(ap.fecha_sistema) = trunc(sysdate)
              and ap.codigo_sucursal = suc.codigo_sucursal
              and ap.codigo_usuario = us.codigo_usuario
              and ap.codigo_usuario = ur.codigo_usuario
              and ap.codigo_sucursal = ur.codigo_sucursal
              and upper(us.usu_apellidos || us.usu_nombres) like '%' || pv_filtro || '%'
              and ap.estado = 'A'
              order by nombres_usuarios;
              
       end if;
       
       if pv_tipo_busqueda = 'CED' then
         OPEN C_USUARIOS_TRANSA FOR
           select ap.codigo_sucursal,suc.descripcion descripcion_sucursal, 
                     ap.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombres_usuarios, 
                     ur.codigo_rol,ur.descripcion descripcion_rol,ap.fecha_sistema 
              from caja_apertura_caja ap,
                   sifv_sucursales suc,
                   sifv_usuarios_sistema us,
                   sifv_usuarios_roles ur
              where trunc(ap.fecha_sistema) = trunc(sysdate)
              and ap.codigo_sucursal = suc.codigo_sucursal
              and ap.codigo_usuario = us.codigo_usuario
              and ap.codigo_usuario = ur.codigo_usuario
              and ap.codigo_sucursal = ur.codigo_sucursal
              and trim(us.usu_cedula) = pv_filtro
              and ap.estado = 'A'
              order by nombres_usuarios;            
       end if;
     end if;
     if pv_codigo_rol in ('JEF_AGEN', 'JEF_AGENT') then
       if pv_tipo_busqueda = 'NOM' then
         OPEN C_USUARIOS_TRANSA FOR
           select ap.codigo_sucursal,suc.descripcion descripcion_sucursal, 
                     ap.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombres_usuarios, 
                     ur.codigo_rol,ur.descripcion descripcion_rol,ap.fecha_sistema 
              from caja_apertura_caja ap,
                   sifv_sucursales suc,
                   sifv_usuarios_sistema us,
                   sifv_usuarios_roles ur
              where trunc(ap.fecha_sistema) = trunc(sysdate)
              and ap.codigo_sucursal = suc.codigo_sucursal
              and ap.codigo_usuario = us.codigo_usuario
              and ap.codigo_usuario = ur.codigo_usuario
              and ap.codigo_sucursal = ur.codigo_sucursal
              and upper(us.usu_apellidos || us.usu_nombres) like '%' || pv_filtro || '%'
              and ap.estado = 'A'
              order by nombres_usuarios;
           
       end if;
       
       if pv_tipo_busqueda = 'CED' then
         OPEN C_USUARIOS_TRANSA FOR
           select ap.codigo_sucursal,suc.descripcion descripcion_sucursal, 
                     ap.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombres_usuarios, 
                     ur.codigo_rol,ur.descripcion descripcion_rol,ap.fecha_sistema 
              from caja_apertura_caja ap,
                   sifv_sucursales suc,
                   sifv_usuarios_sistema us,
                   sifv_usuarios_roles ur
              where trunc(ap.fecha_sistema) = trunc(sysdate)
              and ap.codigo_sucursal = suc.codigo_sucursal
              and ap.codigo_usuario = us.codigo_usuario
              and ap.codigo_usuario = ur.codigo_usuario
              and ap.codigo_sucursal = ur.codigo_sucursal
              and trim(us.usu_cedula) = pv_filtro
              and ap.estado = 'A'
              order by nombres_usuarios;
            
       end if;
     end if;
     if pv_codigo_rol = 'SUP_VENT' then
       if pv_tipo_busqueda = 'NOM' then
         OPEN C_USUARIOS_TRANSA FOR
           select ap.codigo_sucursal,suc.descripcion descripcion_sucursal, 
                     ap.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombres_usuarios, 
                     ur.codigo_rol,ur.descripcion descripcion_rol,ap.fecha_sistema 
              from caja_apertura_caja ap,
                   sifv_sucursales suc,
                   sifv_usuarios_sistema us,
                   sifv_usuarios_roles ur
              where trunc(ap.fecha_sistema) = trunc(sysdate)
              and ap.codigo_sucursal = suc.codigo_sucursal
              and ap.codigo_usuario = us.codigo_usuario
              and ap.codigo_usuario = ur.codigo_usuario
              and ap.codigo_sucursal = ur.codigo_sucursal
              and upper(us.usu_apellidos || us.usu_nombres) like '%' || pv_filtro || '%'
              and ap.estado = 'A'
              order by nombres_usuarios;
           
       end if;
       
       if pv_tipo_busqueda = 'CED' then
         OPEN C_USUARIOS_TRANSA FOR
           select ap.codigo_sucursal,suc.descripcion descripcion_sucursal, 
                     ap.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombres_usuarios, 
                     ur.codigo_rol,ur.descripcion descripcion_rol,ap.fecha_sistema 
              from caja_apertura_caja ap,
                   sifv_sucursales suc,
                   sifv_usuarios_sistema us,
                   sifv_usuarios_roles ur
              where trunc(ap.fecha_sistema) = trunc(sysdate)
              and ap.codigo_sucursal = suc.codigo_sucursal
              and ap.codigo_usuario = us.codigo_usuario
              and ap.codigo_usuario = ur.codigo_usuario
              and ap.codigo_sucursal = ur.codigo_sucursal
              and trim(us.usu_cedula) = pv_filtro
              and ap.estado = 'A'
              order by nombres_usuarios;
              
 
       end if;
     end if;
     
   EXCEPTION WHEN OTHERS THEN
     pv_error:='Error al tratar de obtener la transaccion...' || sqlerrm;
   END P_LISTA_USUARIOS_TRANSA;

   --===============================================================
   --===============================================================
   PROCEDURE P_OBTIENE_TRANSA_USUARIOS (pn_codigo_usuario       in number,
                                        pn_codigo_producto      in number,
                                        pn_codigo_empresa       in number,
                                        C_TRANSACCION_TN        out ref_cursor,
                                        pv_error                out varchar2)

   IS
   BEGIN
      OPEN C_TRANSACCION_TN FOR
      select tn.codigo_movimiento, 
             tn.codigo_usuario,
             us.usu_apellidos || ' ' || us.usu_nombres nombre_usuario,
             trim(us.usu_cedula) usu_cedula,
             tn.abreviado,
             tn.codigo_concepto,
              (select descripcion 
              from CONF_CODIGO_CONCEPTOS_TRAN_TN cct
              where cct.codigo_producto = tn.codigo_producto
              and cct.codigo_act_financiera = tn.codigo_act_financiera
              and cct.codigo_transaccion = tn.codigo_transaccion
              and cct.codigo_concepto = tn.codigo_concepto
              and cct.codigo_tipo_cli = tn.codigo_tipo_cli) descripcion_concepto,
                  
             tn.cuen_numero_cuenta, 
             (f_nombre_socio(
              (select ccs.codigo_socio from capta_cuentas_socios ccs
              where ccs.cuen_numero_cuenta = tn.cuen_numero_cuenta
              and ccs.codigo_producto = tn.codigo_producto
              and ccs.codigo_tipo_cli = tn.codigo_tipo_cli))) nombre_socio,
              
              /*(select trim(mcli_numero_id) from socios1
               where codigo_socio =(select ccs.codigo_socio from capta_cuentas_socios ccs
              where ccs.cuen_numero_cuenta = tn.cuen_numero_cuenta
              and ccs.codigo_producto = tn.codigo_producto
              and ccs.codigo_tipo_cli = tn.codigo_tipo_cli)) numero_id_socio,*/
            ( select trim(p.numero_identificacion) 
              from VIMACOOP.Pers_Personas p
              where p.codigo_persona = ( select ccs.codigo_socio from capta_cuentas_socios ccs
                                         where ccs.cuen_numero_cuenta = tn.cuen_numero_cuenta
                                         and ccs.codigo_producto = tn.codigo_producto
                                         and ccs.codigo_tipo_cli = tn.codigo_tipo_cli)
             ) numero_id_socio,
                 
              tn.movi_total_efec, tn.movi_total_cheq, tn.movi_total_transa,
              tn.movi_fecha_sistema,  
                 
             tn.codigo_producto,
             (select cp.descripcion 
              from conf_productos cp
              where cp.codigo_producto = tn.codigo_producto
              and cp.codigo_act_financiera = tn.codigo_act_financiera
              and cp.estado = 'A') descripcion_producto,
                  
             tn.codigo_transaccion,
             (select ct.descripcion from CONF_TRANSACCIONES_TN ct
              where tn.codigo_producto = ct.codigo_producto
              and tn.codigo_tipo_cli = ct.codigo_tipo_cli
              and tn.codigo_act_financiera = ct.codigo_act_financiera
              and tn.codigo_transaccion = ct.codigo_transaccion) descripcion_trasaccion,
              
              nvl((select te.num_cuenta_d 
              from CAPTA_TRANSF_ENTRE_CUEN te
              where te.codigo_movimiento_ori = tn.codigo_movimiento),0) num_cuenta_d,
              
              (f_nombre_socio((select ccs.codigo_socio from capta_cuentas_socios ccs
              where ccs.cuen_numero_cuenta = (select te.num_cuenta_d 
              from CAPTA_TRANSF_ENTRE_CUEN te
              where te.codigo_movimiento_ori = tn.codigo_movimiento)
              and ccs.codigo_producto = (select te.codigo_producto_d 
              from CAPTA_TRANSF_ENTRE_CUEN te
              where te.codigo_movimiento_ori = tn.codigo_movimiento)
              and ccs.codigo_tipo_cli = 1))) nombre_socio_destino,
              
              /*(select trim(mcli_numero_id) from socios1
               where codigo_socio =(select ccs.codigo_socio from capta_cuentas_socios ccs
              where ccs.cuen_numero_cuenta = (select te.num_cuenta_d 
              from CAPTA_TRANSF_ENTRE_CUEN te
              where te.codigo_movimiento_ori = tn.codigo_movimiento)
              and ccs.codigo_producto = (select te.codigo_producto_d 
              from CAPTA_TRANSF_ENTRE_CUEN te
              where te.codigo_movimiento_ori = tn.codigo_movimiento)
              and ccs.codigo_tipo_cli = 1)) numero_id_socio_destino,*/
            ( select trim(p.numero_identificacion) 
              from VIMACOOP.Pers_Personas p
              where p.codigo_persona = (select ccs.codigo_socio from capta_cuentas_socios ccs
                                        where ccs.cuen_numero_cuenta = (select te.num_cuenta_d 
                                        from CAPTA_TRANSF_ENTRE_CUEN te
                                        where te.codigo_movimiento_ori = tn.codigo_movimiento)
                                        and ccs.codigo_producto        = (select te.codigo_producto_d 
                                                                          from CAPTA_TRANSF_ENTRE_CUEN te
                                                                          where te.codigo_movimiento_ori = tn.codigo_movimiento)
                                        and ccs.codigo_tipo_cli        = 1)
             ) numero_id_socio_destino,
              
              (select count(*) from CAPTA_TRANSF_ENTRE_CUEN
              where codigo_movimiento_ori = tn.codigo_movimiento) trasferencia,
             
              tn.codigo_sucursal, tn.codigo_agencia
      from capta_transacciones_tn tn,
           sifv_usuarios_sistema us
      where trunc(tn.movi_fecha_sistema) = trunc(sysdate)
      and tn.codigo_usuario = pn_codigo_usuario
      and tn.codigo_producto = pn_codigo_producto
      and tn.codigo_empresa = pn_codigo_empresa
      and tn.codigo_transaccion in (1,2,4)--1 Deposito 2 retiros 4 Notas de debito(Transferencias)
      and tn.codigo_concepto in (1,2) --1 Deposito con libreta, Retiro con libreta 2 Deposito sin libreta, retiro sin libreta,ND TRANSF. OTRAS CUENTAS
      and tn.codigo_act_financiera = 1
      and tn.codigo_tipo_cli = 1
      and tn.movi_total_cheq = 0--No consideramos los depositos con cheques
      and tn.codigo_usuario = us.codigo_usuario
      and tn.codigo_movimiento not in (select codigo_movimiento from CAPTA_TRANSA_REVERSOS_TN)
      order by tn.movi_fecha_sistema;

    
   EXCEPTION WHEN OTHERS THEN
     pv_error:='Error al tratar de obtener la transaccion...' || sqlerrm;
   END P_OBTIENE_TRANSA_USUARIOS;


   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_TRANSA_REVERSOS (pn_codigo_movimiento   in number,
                                       pn_codigo_movi_rev     in number,
                                       pn_codigo_movi_rev_des in number,
                                       pn_codigo_empresa      in number,
                                       pn_codigo_agencia      in number,
                                       pn_codigo_sucursal     in number,
                                       pn_codigo_usuario      in number,
                                       pv_nombre_maquina      in varchar2,
                                       pv_observaciones       in varchar2,
                                       pv_error               out varchar2)

   IS
     ln_id                    number:=0;
     ln_existe                number:=0;
     
     ln_codigo_usuario_o      number:=0; 
     ln_codigo_agencia_o      number:=0; 
     ln_codigo_sucursal_o     number:=0;
     
     ln_codigo_usuario_r      number:=0; 
     ln_codigo_agencia_r      number:=0; 
     ln_codigo_sucursal_r     number:=0;
     
     ld_fecha_transaccion     date;
     ld_fecha_cierre          date;
     
     ln_movi_total_transa_o   number(16,2):=0;
     ln_movi_total_transa_r   number(16,2):=0;
     
     lx_existe_cierre_caja    number:=0;
     lx_existe_apertuira_caja number:=0;
     
   BEGIN
     --Valida permisos
     p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                'C26_TRANF_ENTRE_CUENTAS', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;
     --fin validacion permisos
     
     select count(*)
     into ln_existe
     from CAPTA_TRANSA_REVERSOS_TN
     where codigo_movimiento= pn_codigo_movimiento;
     
     if ln_existe > 0 then
       pv_error:='La transacci&oacute;n: ' || pn_codigo_movimiento || ' ya se encuentra reversada.';
       return;
     end if;
     
     --==Obtenemos los datos del usuario de la transaccion
     begin
       select tn.codigo_usuario, tn.codigo_agencia, tn.codigo_sucursal, tn.movi_total_transa 
       into ln_codigo_usuario_o, ln_codigo_agencia_o, ln_codigo_sucursal_o, ln_movi_total_transa_o
       from capta_transacciones_tn tn
       where tn.codigo_movimiento = pn_codigo_movimiento;
     exception when others then
       pv_error:='Error al momento de obtener los datos de la transacci&oacute;n: ' || sqlerrm;
       return;
     end;
     
     --==Obtenemos los datos del usuario del reverso
     begin
       select tn.codigo_usuario, tn.codigo_agencia, tn.codigo_sucursal, tn.movi_total_transa 
       into ln_codigo_usuario_r, ln_codigo_agencia_r, ln_codigo_sucursal_r, ln_movi_total_transa_r
       from capta_transacciones_tn tn
       where tn.codigo_movimiento = pn_codigo_movi_rev;
     exception when others then
       pv_error:='Error al momento de obtener los datos del reverso: ' || sqlerrm;
       return;
     end;
     
     --==VALIDAMOS APERTURA DE CAJA
     begin
       select count(*)
       into lx_existe_apertuira_caja 
       from caja_apertura_caja
       where codigo_usuario = ln_codigo_usuario_o
       and trunc(fecha_sistema) = trunc(sysdate)
       and codigo_sucursal = ln_codigo_sucursal_o
       and estado = 'A';
     exception when others then
       pv_error:='Error al verificar la apertura de caja: ' || sqlerrm;
       return;
     end;  
     
     if lx_existe_apertuira_caja = 0 then
       --==VALIDAMOS EL CIERRE DE CAJA
        begin
         select count(*) 
         into lx_existe_cierre_caja
         from caja_cierre_caja
         where trunc(fecha) = trunc(sysdate)
         and codigo_usuario = ln_codigo_usuario_o
         and codigo_sucursal = ln_codigo_sucursal_o;
       exception when others then
         pv_error:='Error al verificar el cierre de caja: ' || sqlerrm;
         return;
       end;
       
       if lx_existe_cierre_caja > 0 then
         pv_error:='No se puede realizar el reverso de la transacci&oacute;n debido a que se realizo el cierre de caja.';
         return;
       end if;
       --===
     end if;
     
     --==Vamidamos que sea la misma informacion del usuario
     if ln_codigo_usuario_o || ln_codigo_agencia_o || ln_codigo_sucursal_o <>
        ln_codigo_usuario_r || ln_codigo_agencia_r || ln_codigo_sucursal_r then
        pv_error:='No se puede realizar el reverso debido a que los datos del usuario no son los correctos.<br>' || 
                  ln_codigo_usuario_o || ln_codigo_agencia_o || ln_codigo_sucursal_o || '<br>' ||
                  ln_codigo_usuario_r || ln_codigo_agencia_r || ln_codigo_sucursal_r || '<br>' ||
                  pn_codigo_movimiento;
        return;
     end if;
     
     if ln_movi_total_transa_o <> ln_movi_total_transa_r then
       pv_error:='El valor del reverso es diferente al valor de transaccion original.<br>' ||
                 'Valor orginal:' || ln_movi_total_transa_o || '<br>' ||
                 'Valor reverso:' || ln_movi_total_transa_r;
       return;
     end if;
     
     
     --===VALIDAMOS LA FECHA DE LAS TRANSACCIONES CON EL ULTIMO CIERRE DE CAJA
     begin
       select max(fecha_sistema)
       into ld_fecha_cierre 
       from caja_cierre_caja
       where trunc(fecha_sistema) = trunc(sysdate)
       and codigo_usuario = ln_codigo_usuario_r
       and codigo_sucursal = ln_codigo_agencia_r
       order by fecha_sistema;
     exception when others then
       pv_error:='Error al obtener la fecha del ultimo cierre de caja: ' || sqlerrm;
       return;
     end;
     
     begin
       select tn.movi_fecha_sistema
       into ld_fecha_transaccion
       from capta_transacciones_tn tn
       where tn.codigo_movimiento = pn_codigo_movimiento;
     exception when others then
       pv_error:='Error al obtener la fecha de la tansaccion: ' || sqlerrm;
       return;
     end;
     
     if ld_fecha_transaccion < ld_fecha_cierre then
       pv_error:='No se puede realizar el reverso de una transacci&oacute;n que consta en el cierre de caja anterior.';
       return;
     end if;
     --=====
     
     
     select nvl(max(id),0)+1
     into ln_id 
     from CAPTA_TRANSA_REVERSOS_TN;
     
     begin
       insert into CAPTA_TRANSA_REVERSOS_TN
       values(pn_codigo_movimiento,-- NUMBER(15) not null,
              pn_codigo_movi_rev,--   NUMBER(15),
              pn_codigo_movi_rev_des,--   NUMBER(15),
              pn_codigo_empresa,--    NUMBER(4),
              pn_codigo_agencia,--    NUMBER(4),
              pn_codigo_sucursal,--   NUMBER(4),
              pn_codigo_usuario,--    NUMBER(5),
              pv_nombre_maquina,--    VARCHAR2(100),
              sysdate,--fecha_registro    DATE,
              pv_observaciones,--     VARCHAR2(500),
              ln_id --                NUMBER
              );
     exception when others then
       pv_error:='Error al momento de guardar la informacion del reverso. Nro Transaccion: ' || pn_codigo_movimiento || ' ' || sqlerrm;
     end;
   EXCEPTION WHEN OTHERS THEN
     pv_error:='ERROR GENERAL REVERSO TRANSACCIONES: ' || sqlerrm;
   END P_GUARDA_TRANSA_REVERSOS;

   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_REV_TRANS_INTERNAS (Pn_Codigo_Empresa               IN NUMBER,
                                          Pn_Codigo_moneda                IN NUMBER,
                                          Pn_Tipo_cliente                 IN NUMBER,
                                          Pn_codigo_sucursal              IN NUMBER,
                                          Pn_codigo_Agencia               IN NUMBER,
                                          Pn_Codigo_Producto_Origen       IN NUMBER,
                                          Pn_Codigo_Transaccion_Origen    IN NUMBER,
                                          Pn_Codigo_Concepto_Origen       IN NUMBER,
                                          Pn_Cuen_Numero_Cuenta_Origen    IN NUMBER,
                                          Pn_Codigo_Producto_Dest         IN NUMBER,
                                          Pn_Codigo_Transaccion_Dest      IN NUMBER,
                                          Pn_Codigo_Concepto_Dest         IN NUMBER,
                                          Pn_Cuen_Numero_Cuenta_Dest      IN NUMBER,
                                          Pv_Identificacion_Origen        IN VARCHAR2,
                                          Pv_Identificacion_dest          IN VARCHAR2,
                                          Pv_Numero_Comprobante           IN VARCHAR2,
                                          Pn_Valor_Transferido            IN NUMBER,
                                          Pv_Observaciones                IN VARCHAR2,
                                          Pv_Host                         IN VARCHAR2,
                                          Pn_Codigo_Usuario               IN NUMBER,
                                          Pn_NumeroTrx_Origen             OUT NUMBER,
                                          Pn_NumeroTrx_Destino            OUT NUMBER,
                                          Pv_Error                        OUT VARCHAR2)
   IS
      Ln_cod_suc_socio_Origen   NUMBER := 0;
      Ln_cod_suc_socio_Dest     NUMBER := 0;
      Lv_CodigoError            VARCHAR2 (200);
      lv_cedula_usuario        varchar2(13):=null;
      Ln_cod_socio_Origen      NUMBER := 0;
      Ln_cod_socio_Destino     NUMBER := 0;
      
   BEGIN  
     IF Pn_Cuen_Numero_Cuenta_Origen IS NULL
     THEN
        Pv_Error := 'Por favor ingrese la cuenta del socio Origen...';
       RETURN;
     END IF;

      IF Pn_Cuen_Numero_Cuenta_Dest IS NULL
      THEN
         Pv_Error := 'Por favor ingrese la cuenta del socio Destino...';
         RETURN;
      END IF;

      IF Pv_Numero_Comprobante IS NULL
      THEN
         Pv_Error :=
            'Por favor ingrese el numero de comprobante o de la papeleta...';
         RETURN;
      END IF;

      IF NVL (Pn_Valor_Transferido, 0) <= 0
      THEN
         Pv_Error :=
            'Por favor ingrese un valor valido para efectuar la transaccion...';
         RETURN;
      END IF;

      -- VALIDA QUE NO PUEDA REALIZAR EL USUARIO TRANSACCIONES DE SU CUENTA
      begin
        SELECT TRIM(USU_CEDULA) 
        into
        Lv_cedula_usuario
        FROM SIFV_USUARIOS_SISTEMA
        where codigo_usuario=Pn_Codigo_Usuario;
      exception when others then
        pv_error:='Erro al obtener la identificaci&oacute;n del usuario:' || sqlerrm;
        return;
      end;
      
      if trim(lv_cedula_usuario)=trim(Pv_Identificacion_dest) then
         Pv_Error:='Ud. no puede realizar transacciones en sus cuentas personales.';
         return;
      end if;

      if trim(lv_cedula_usuario)=trim(Pv_Identificacion_Origen) then
         Pv_Error:='Ud. no puede realizar transacciones en sus cuentas personales.';
         return;
      end if;
 
    BEGIN
        /*select s.codigo_socio ,s.codigo_sucursal 
         into ln_cod_socio_origen, ln_cod_suc_socio_origen
        from capta_cuentas_socios c, socios s
        where  s.codigo_socio = c.codigo_socio
          and c.cuen_numero_cuenta = pn_cuen_numero_cuenta_origen
          and c.codigo_producto = pn_codigo_producto_origen
          and c.codigo_estado         in (1,3)
          and c.codigo_empresa = pn_codigo_empresa;*/
        SELECT p.codigo_persona, ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)
        INTO ln_cod_socio_origen, ln_cod_suc_socio_origen
        FROM capta_cuentas_socios c
            inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE c.cuen_numero_cuenta = pn_cuen_numero_cuenta_origen
        AND c.codigo_producto      = pn_codigo_producto_origen
        AND c.codigo_estado       in (1,3)
        AND c.codigo_empresa       = pn_codigo_empresa;          
     exception when no_data_found then
      Pv_Error := 'No existe cuenta #cta Origen: ' || Pn_Cuen_Numero_Cuenta_Origen || ' Prod: ' || Pn_Codigo_Producto_Origen || ' Con estado = 1';
      return;
     end;
            
     BEGIN
        /*SELECT S.codigo_socio ,S.CODIGO_SUCURSAL 
         INTO Ln_cod_socio_Destino,Ln_cod_suc_socio_Dest
        FROM CAPTA_CUENTAS_SOCIOS C, SOCIOS S
        WHERE  S.CODIGO_SOCIO = C.CODIGO_SOCIO
         AND C.CUEN_NUMERO_CUENTA = Pn_Cuen_Numero_Cuenta_Dest
         AND C.CODIGO_PRODUCTO = Pn_Codigo_Producto_Dest
         AND C.codigo_estado         IN (1,3)
         AND C.CODIGO_EMPRESA = Pn_Codigo_Empresa;*/
          SELECT p.codigo_persona, ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)
          INTO Ln_cod_socio_Destino, Ln_cod_suc_socio_Dest
          FROM capta_cuentas_socios c
              inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio
              left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
              left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
          WHERE c.cuen_numero_cuenta = Pn_Cuen_Numero_Cuenta_Dest
          AND c.codigo_producto      = Pn_Codigo_Producto_Dest
          AND c.codigo_estado       in (1,3)
          AND c.codigo_empresa       = pn_codigo_empresa;           
     exception when no_data_found then
      Pv_Error := 'No existe cuenta #cta Dest: ' || Pn_Cuen_Numero_Cuenta_Dest || ' Prod: ' || Pn_Codigo_Producto_Dest || ' Con estado = 1';
      return;
     end;
     
      --==NOTA DE CREDITO A LA CUENTA ORIGEN
      PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                           1,
                                           Pn_Tipo_cliente,
                                           Pn_Codigo_Producto_Origen,
                                           Pn_Codigo_moneda,
                                           Pn_Codigo_Concepto_Origen,
                                           Pn_Cuen_Numero_Cuenta_Origen,
                                           Pv_Identificacion_Origen,
                                           Pn_Codigo_Transaccion_Origen,
                                           Pv_Numero_Comprobante,
                                           Pn_Valor_Transferido,
                                           0,               -- Pn_ValorCheque,
                                           'N/C por error de acreditacion a la cuenta :'|| Pn_Cuen_Numero_Cuenta_Dest||' - '||Pn_Codigo_Producto_Dest||' del socio:'||Ln_cod_socio_Destino||'-'||Pv_Observaciones,
                                           Pn_codigo_sucursal,
                                           Pn_codigo_Agencia,
                                           Pv_Host,
                                           Pn_Codigo_Usuario,
                                           Ln_cod_suc_socio_Origen,
                                           null, --cuenta_contable
                                           Pn_NumeroTrx_Origen,
                                           Lv_CodigoError);

      IF Lv_CodigoError IS NOT NULL
      THEN
         pv_Error := 'Error al realizar la nota de credito: ' || lv_codigoerror;
         RETURN;
      END IF;

      --==NOTA DE DEBITO A LA CUENTA DESTINO
      PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                           1,
                                           Pn_Tipo_cliente,
                                           Pn_Codigo_Producto_Dest,
                                           Pn_Codigo_moneda,
                                           Pn_Codigo_Concepto_Dest,
                                           Pn_Cuen_Numero_Cuenta_Dest,
                                           Pv_Identificacion_dest,
                                           Pn_Codigo_Transaccion_Dest,
                                           Pv_Numero_Comprobante,
                                           Pn_Valor_Transferido,
                                           0,               -- Pn_ValorCheque,
                                           'N/D por error de acreditacion de la cuenta:'|| Pn_Cuen_Numero_Cuenta_Origen||' - '||Pn_Codigo_Producto_Origen||' del socio:'||Ln_cod_socio_Origen||'-'||Pv_Observaciones,
                                           Pn_codigo_sucursal,
                                           Pn_codigo_Agencia,
                                           Pv_Host,
                                           Pn_Codigo_Usuario,
                                           Ln_cod_suc_socio_Dest,
                                           null, --cuenta_contable
                                           Pn_NumeroTrx_Destino,
                                           Lv_CodigoError);

      IF Lv_CodigoError IS NOT NULL
      THEN
         pv_Error := 'Error al realizar la nota de debito: ' || lv_codigoerror;
         RETURN;
      END IF;
   END P_GUARDA_REV_TRANS_INTERNAS;

--REGISTOR DE BILLETES   
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_BILLETES_CAB (pv_accion                 in varchar2,
                                    pn_codigo_servicio        in number,
                                    pv_tipo_identificacion    in varchar2,
                                    pv_numero_identificacion  in varchar2,
                                    pv_nombre_cliente         in varchar2,
                                    pv_apellidos_cliente      in varchar2,
                                    pn_denominacion_50        in number,
                                    pn_denominacion_100       in number,
                                    pn_monto_total            in number,
                                    pv_observaciones          in varchar2,
                                    pn_codigo_empresa         in number,
                                    pn_codigo_sucursal        in number,--
                                    pn_codigo_agencia         in number,--
                                    pn_codigo_usuario         in number,
                                    pv_nombre_maquina         in varchar2,
                                    pn_secuencia              out number,                                       
                                    pv_error                  out varchar2)

   IS
     ln_existe                number:=0;
     ln_secuencia             number:=0;
     
   BEGIN
     --Valida permisos
     p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                'C26_TRANF_ENTRE_CUENTAS', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;
     --fin validacion permisos
     
     if pv_accion = 'GRABAR' then
       select count(*)
       into ln_existe
       from CAPTA_REGISTRO_BILLETES_CAB
       where secuencia= pn_secuencia;
       
       if ln_existe = 0 then
         select nvl(max(secuencia),0)+1
         into ln_secuencia 
         from CAPTA_REGISTRO_BILLETES_CAB;
         
         begin
           insert into CAPTA_REGISTRO_BILLETES_CAB
           values (ln_secuencia,--             NUMBER,
                   pn_codigo_servicio,
                   pv_tipo_identificacion,--   VARCHAR2(1),
                   pv_numero_identificacion,-- VARCHAR2(13),
                   pv_nombre_cliente,--        VARCHAR2(100),
                   pv_apellidos_cliente,--     VARCHAR2(100),
                   pn_denominacion_50,--       NUMBER,
                   pn_denominacion_100,--      NUMBER,
                   pn_monto_total,--           NUMBER(16,2),
                   pv_observaciones,--         VARCHAR2(500),
                   pn_codigo_empresa,--        NUMBER(4),
                   pn_codigo_sucursal,--       NUMBER(4),
                   pn_codigo_agencia,--        NUMBER(4),
                   pn_codigo_usuario,--        NUMBER(5),
                   pv_nombre_maquina,--        VARCHAR2(100),
                   sysdate, --fecha_registro        DATE
                   'N',
                   null,--cod_suc_elimina       NUMBER(4),
                   null,--cod_age_elimina       NUMBER(4),
                   null,--cod_usu_elimina       NUMBER(5),
                   null,--nom_maq_elimina       VARCHAR2(100),
                   null,--obs_elimina           VARCHAR2(500),
                   null --fecha_elimina         DATE
                );
                
                pn_secuencia:=ln_secuencia;
         exception when others then
           pv_error:='Error al momento de guardar la informacion: ' || sqlerrm;
         end;
       else
         begin
           update CAPTA_REGISTRO_BILLETES_CAB
           set codigo_servicio = pn_codigo_servicio,
               tipo_identificacion = pv_tipo_identificacion,--   VARCHAR2(1),
               numero_identificacion = pv_numero_identificacion,-- VARCHAR2(13),
               nombre_cliente = pv_nombre_cliente,--        VARCHAR2(100),
               apellidos_cliente = pv_apellidos_cliente,--     VARCHAR2(100),
               denominacion_50 = pn_denominacion_50,--       NUMBER,
               denominacion_100 = pn_denominacion_100,--      NUMBER,
               monto_total = pn_monto_total,--           NUMBER(16,2),
               observaciones = pv_observaciones--         VARCHAR2(500),
           where secuencia = pn_secuencia;    
         exception when others then
           pv_error:='Error al momento de actualizar la informacion: ' || sqlerrm;
         end;  
       end if;
     else--ELIMINAR
         begin
           update CAPTA_REGISTRO_BILLETES_CAB
           set estado = 'E',--'N',
               cod_suc_elimina = pn_codigo_sucursal,--       NUMBER(4),
               cod_age_elimina = pn_codigo_agencia,--       NUMBER(4),
               cod_usu_elimina = pn_codigo_usuario,--       NUMBER(5),
               nom_maq_elimina = pv_nombre_maquina,--       VARCHAR2(100),
               obs_elimina = pv_observaciones,--           VARCHAR2(500),
               fecha_elimina = sysdate --         DATE
           where secuencia = pn_secuencia;
         exception when others then
           pv_error:='Error al momento de eliminar la informacion: ' || sqlerrm;
         end;   
     end if;--GRABAR
   EXCEPTION WHEN OTHERS THEN
     pv_error:='ERROR GENERAL AL REGISTRAR LA CABECERA: ' || sqlerrm;
   END P_GUARDA_BILLETES_CAB;

   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_BILLETES_DET (pn_secuencia              in number,     
                                    pn_codigo_desglose        in number,
                                    pv_numero_serie_billetes  in varchar2,
                                    pn_valor                  in number,
                                    pv_denominacion           in varchar2,                                       
                                    pv_error                  out varchar2)

   IS
   BEGIN
    insert into CAPTA_REGISTRO_BILLETES_DET
    values (pn_secuencia,--             number,
            pn_codigo_desglose,--       NUMBER(2),
            pv_numero_serie_billetes,-- VARCHAR2(30)
            pn_valor,
            pv_denominacion
            );
        
   EXCEPTION WHEN OTHERS THEN
     pv_error:='ERROR GENERAL REGISTRO DETALLE BILLETES: ' || sqlerrm;
   END P_GUARDA_BILLETES_DET;

   --===============================================================
   --===============================================================
   PROCEDURE P_TIPO_SERVICIO_REG_BILLETES (pn_codigo_tabla   in number,
                                           C_TIPO            OUT ref_cursor,
                                           pv_error          out varchar2)
   IS
   
   BEGIN
    OPEN C_TIPO FOR
      select codigo_campo, descripcion_campo 
      from nom_tablas_comunes
      where codigo_tabla = pn_codigo_tabla
      order by orden;
     
   END P_TIPO_SERVICIO_REG_BILLETES;

 
   --===============================================================
   --===============================================================
   PROCEDURE P_BUSCA_REGISTRO_BILLETES (pv_tipo_busqueda    IN varchar2,
                                        pn_secuencia        IN NUMBER,
                                        pd_fecha_ini        in date,
                                        pd_fecha_fin        in date,
                                        pn_codigo_usuario   in number,
                                        pn_codigo_sucursal  in number,
                                        C_CABECERA          OUT ref_cursor,
                                        C_DETALLE           OUT ref_cursor,
                                        pv_error             out varchar2)
   IS
   
   BEGIN
     if pv_tipo_busqueda = 'COD' then
      OPEN C_CABECERA FOR
       select bc.*, tc.descripcion_campo descripcion_servicio 
       from CAPTA_REGISTRO_BILLETES_CAB bc,
             nom_tablas_comunes tc 
        where bc.secuencia = pn_secuencia
        and bc.codigo_sucursal = pn_codigo_sucursal
        and bc.codigo_usuario = pn_codigo_usuario
        and bc.codigo_servicio = tc.codigo_campo
        and tc.codigo_tabla = 26;
     end if;
     
     if pv_tipo_busqueda = 'FEC' then
      OPEN C_CABECERA FOR
        select bc.*, tc.descripcion_campo descripcion_servicio 
        from CAPTA_REGISTRO_BILLETES_CAB bc,
             nom_tablas_comunes tc 
        where trunc(bc.fecha_registro) between pd_fecha_ini and pd_fecha_fin
        and bc.codigo_sucursal = pn_codigo_sucursal
        and bc.codigo_usuario = pn_codigo_usuario
        and bc.codigo_servicio = tc.codigo_campo
        and tc.codigo_tabla = 26
        order by bc.secuencia;
     end if;
     
     if pv_tipo_busqueda = 'CD' then
       OPEN C_CABECERA FOR
         select bc.*, tc.descripcion_campo descripcion_servicio, us.usu_apellidos || ' ' || us.usu_nombres nombre_usuario  
         from CAPTA_REGISTRO_BILLETES_CAB bc,
              nom_tablas_comunes tc,
              sifv_usuarios_sistema us 
         where bc.secuencia = pn_secuencia
         and bc.codigo_sucursal = pn_codigo_sucursal
         and bc.codigo_usuario = pn_codigo_usuario
         and bc.codigo_servicio = tc.codigo_campo
         and tc.codigo_tabla = 26
         and bc.codigo_usuario = us.codigo_usuario;
         
       OPEN C_DETALLE FOR
         select * from CAPTA_REGISTRO_BILLETES_DET
         where secuencia = pn_secuencia;
          
     end if;    
   END P_BUSCA_REGISTRO_BILLETES;
--FIN REGISTOR DE BILLETES      

  --Guarda informacion de cuentas de socios del sindicato cuando realizan una transaccion
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_DATOS_SOCIO_SINDICATO (pn_codigo_movimiento     in number,     
                                             pv_identificacion        in varchar2,
                                             pv_nombres               in varchar2,
                                             pv_apellidos             in varchar2,
                                             pn_numero_cuenta         in number,
                                             pv_observaciones         in varchar2,
                                             pn_codigo_empresa        in number,
                                             pn_codigo_sucursal       in number,
                                             pn_codigo_agencia        in number,
                                             pn_codigo_usuario        in number,
                                             pv_nombre_maquina        in varchar2,
                                             pv_error                  out varchar2)

   IS
   BEGIN
    insert into CAPTA_DATOS_SOCIOS_SINDICATO
    values( pn_codigo_movimiento,-- NUMBER(13) not null,
            pv_identificacion,--    VARCHAR2(13) not null,
            pv_nombres,--           VARCHAR2(100),
            pv_apellidos,--         VARCHAR2(100),
            pn_numero_cuenta,--     NUMBER(13),
            pv_observaciones,--     VARCHAR2(500),
            sysdate,--fecha_sistema     DATE,
            pn_codigo_empresa,--    NUMBER(4),
            pn_codigo_sucursal,--   NUMBER(4),
            pn_codigo_agencia,--    NUMBER(4),
            pn_codigo_usuario,--    NUMBER(5),
            pv_nombre_maquina --    VARCHAR2(100)
          );
   EXCEPTION WHEN OTHERS THEN
     pv_error:='ERROR AL GUARDA LA INFORMACION DE SOCIOS SINDICATO: ' || sqlerrm;
   END P_GUARDA_DATOS_SOCIO_SINDICATO;

  --
   --===============================================================
   --===============================================================
   PROCEDURE P_GUARDA_ESPECIE_MONETARIA ( pv_accion                 in varchar2,
                                          pv_tipo                   in varchar2,
                                          pv_serie                  in varchar2,
                                          pn_denominacion           in number,
                                          pv_observaciones          in varchar2,
                                          pn_codigo_empresa         in number,
                                          pn_codigo_agencia         in number,
                                          pn_codigo_sucursal        in number,
                                          pn_codigo_usuario         in number,
                                          pv_codigo_cargo           in varchar2,
                                          pv_error                  out varchar2)

   IS
   LN_ID  NUMBER :=0;
   BEGIN
     if pv_accion = 'GRABAR' then      
       select NVL(MAX(ID),0)+1
       INTO LN_ID 
       from CAPTA_CONTROL_ESPECIE_MONETARIA t;
       
       INSERT INTO CAPTA_CONTROL_ESPECIE_MONETARIA
       VALUES( LN_ID,--              NUMBER,
              pv_tipo,--             NVARCHAR2(1),
              pv_serie,--            NVARCHAR2(20),
              pn_denominacion,--     NUMBER,
              pv_observaciones,--    NVARCHAR2(500),
              pn_codigo_empresa,--   NUMBER(4),
              pn_codigo_agencia,--   NUMBER(4),
              pn_codigo_sucursal,--  NUMBER(4),
              pn_codigo_usuario,--   NUMBER(5),
              sysdate,--    DATE,
              pv_codigo_cargo--     NVARCHAR2(20)
            );
     end if;       
   EXCEPTION WHEN OTHERS THEN
     pv_error:='ERROR AL GUARDA LA INFORMACION: ' || sqlerrm;
   END P_GUARDA_ESPECIE_MONETARIA;

   --===============================================================
   --===============================================================
   PROCEDURE P_LISTA_ESPECIE_MONETARIA (pn_codigo_usuario         in number,
                                        pv_error                  out varchar2,
                                        C_DATOS                   OUT REF_CURSOR)

   IS
   LN_ID  NUMBER :=0;
   BEGIN
     OPEN C_DATOS FOR
      /*select * from CAPTA_CONTROL_ESPECIE_MONETARIA
      where codigo_usuario = pn_codigo_usuario
      and trunc(fecha_sistema) = trunc(sysdate);*/
      
      select EM.ID, CASE WHEN EM.TIPO = 1 THEN 'BILLETE' WHEN EM.TIPO = 2 THEN 'MONEDA' ELSE 'ERROR' END TIPO, EM.SERIE, 
      EM.DENOMINACION, EM.OBSERVACIONES, EM.CODIGO_EMPRESA, EM.CODIGO_AGENCIA, EM.CODIGO_SUCURSAL, EM.CODIGO_USUARIO, 
      EM.FECHA_SISTEMA, EM.CODIGO_CARGO, US.USU_APELLIDOS||' '||US.USU_NOMBRES NOMBRE_USUARIO, US.USU_CARGO, SUC.DESCRIPCION AGENCIA
      from CAPTA_CONTROL_ESPECIE_MONETARIA EM, SIFV_USUARIOS_SISTEMA US, SIFV_USUARIOS_ROLES UR, SIFV_SUCURSALES SUC
      where EM.codigo_usuario = US.CODIGO_USUARIO
      AND US.CODIGO_USUARIO = UR.CODIGO_USUARIO
      AND EM.CODIGO_SUCURSAL = US.CODIGO_SUCURSAL
      AND EM.CODIGO_SUCURSAL = UR.CODIGO_SUCURSAL
      AND UR.CODIGO_SUCURSAL = SUC.CODIGO_SUCURSAL
      AND EM.CODIGO_USUARIO = pn_codigo_usuario
      and trunc(fecha_sistema) = trunc(sysdate) order by fecha_sistema desc;
           
   EXCEPTION WHEN OTHERS THEN
     pv_error:='ERROR AL LISTAR LA INFORMACION: ' || sqlerrm;
   END P_LISTA_ESPECIE_MONETARIA;

    --=======================================================================
  PROCEDURE P_GUARDA_CONTROL_BILLETES_AD(pv_accion                       in varchar2,
                                         pn_codigo_persona_tit           in number,
                                         pn_codigo_movimiento            in number,
                                         pv_origen_denominacion          in varchar2,
                                         pn_codigo_destino_fondos        in number,
                                         pv_destino_fondos_descripcion   in varchar2,
                                         pn_codigo_empresa               in number,
                                         pn_codigo_agencia               in number,
                                         pn_codigo_sucursal              in number,
                                         pn_codigo_usuario               in number,
                                         pv_nombre_maquina               in varchar2,
                                         pn_codigo_reg_bill_ad           in out number,
                                         pv_error                        OUT VARCHAR2)
  IS
    ln_codigo_reg_bill_ad     number:=0;
  begin
    if pv_accion = 'GRABAR' then
      begin
        select nvl(max(codigo_reg_bill_ad), 0) + 1
        into ln_codigo_reg_bill_ad
        from CAPTA_REGISTRO_BILLETES_AD;
        
        insert into CAPTA_REGISTRO_BILLETES_AD
        values( ln_codigo_reg_bill_ad,--         NUMBER not null,
                pn_codigo_persona_tit,
                pv_origen_denominacion,--        VARCHAR2(100),
                pn_codigo_destino_fondos,--      NUMBER,
                pv_destino_fondos_descripcion,-- VARCHAR2(100),
                pn_codigo_movimiento,--          NUMBER(15),
                'N',--                     VARCHAR2(1),
                pn_codigo_empresa,--             NUMBER(4),
                pn_codigo_agencia,--             NUMBER(4),
                pn_codigo_sucursal,--            NUMBER(4),
                pn_codigo_usuario,--             NUMBER(5),
                pv_nombre_maquina,--             VARCHAR2(200),
                sysdate, -- fecha_sistema              DATE
                null,--codigo_suc_actualiza       NUMBER(4),
                null,--codigo_agen_actualiza      NUMBER(4),
                null,--codigo_usu_actualiza       NUMBER(5),
                null,--nombre_maquina_act         VARCHAR2(200),
                null --fecha_actualiza            DATE
              );
        pn_codigo_reg_bill_ad:=ln_codigo_reg_bill_ad;
      exception when others then
        pv_error:='Exception BD: INSERT REGISTRO BILLETES AD.:' || sqlerrm;
        return;
      end;      
    else
      begin
        update CAPTA_REGISTRO_BILLETES_AD
        set origen_denominacion = pv_origen_denominacion,
            codigo_suc_actualiza = pn_codigo_sucursal,--      NUMBER(4),
            codigo_agen_actualiza = pn_codigo_agencia,--      NUMBER(4),
            codigo_usu_actualiza = pn_codigo_usuario,--       NUMBER(5),
            nombre_maquina_act = pv_nombre_maquina,--         VARCHAR2(200),
            fecha_actualiza = sysdate
        where codigo_reg_bill_ad = pn_codigo_reg_bill_ad;
      exception when others then
        pv_error:='Exception BD: UPDATE REGISTRO BILLETES AD.:' || sqlerrm;
        return;
      end;  
    end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: GUARDAR CONTROL BILLETES AD: ' || sqlerrm;
  END P_GUARDA_CONTROL_BILLETES_AD;

  --=======================================================================
 
   --=======================================================================
  PROCEDURE P_GUARDA_CONTROL_BILL_AD_APO(pn_codigo_reg_bill_ad       in varchar2,
                                         pn_codigo_persona_repres    in number,
                                         pn_num_registro             in number,
                                         pv_error                    OUT VARCHAR2)
  IS
  begin
    insert into CAPTA_REGISTRO_BILLETES_REPRES_APO
    values(pn_codigo_reg_bill_ad,--    NUMBER not null,
           pn_codigo_persona_repres,-- NUMBER not null,
           'A', --estado                VARCHAR2(1)
           pn_num_registro
           );
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: GUARDAR CONTROL BILLETES AD APO: ' || sqlerrm;
  END P_GUARDA_CONTROL_BILL_AD_APO;

   --===============================================================
 
  
  PROCEDURE P_GUARDA_TRANSA_REVERSOS_BILLELECT (pn_codigo_movimiento   in number,
                                       pn_codigo_movi_rev     in number,
                                       pn_codigo_movi_rev_des in number,
                                       pn_codigo_empresa      in number,
                                       pn_codigo_agencia      in number,
                                       pn_codigo_sucursal     in number,
                                       pn_codigo_usuario      in number,
                                       pv_nombre_maquina      in varchar2,
                                       pv_observaciones       in varchar2,
                                       pv_error               out varchar2)                              
   IS
     ln_id                    number:=0;
     ln_existe                number:=0;
     
     ln_codigo_usuario_o      number:=0; 
     ln_codigo_agencia_o      number:=0; 
     ln_codigo_sucursal_o     number:=0;
     
     ln_codigo_usuario_r      number:=0; 
     ln_codigo_agencia_r      number:=0; 
     ln_codigo_sucursal_r     number:=0;
     
     ln_movi_total_transa_o   number(16,2):=0;
     ln_movi_total_transa_r   number(16,2):=0;
        
   BEGIN
     --Valida permisos
     /*p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                'C26_TRANF_ENTRE_CUENTAS', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;*/
     --fin validacion permisos
     
     select count(*)
     into ln_existe
     from CAPTA_TRANSA_REVERSOS_TN
     where codigo_movimiento= pn_codigo_movimiento;
     
     if ln_existe > 0 then
       pv_error:='La transacci&oacute;n: ' || pn_codigo_movimiento || ' ya se encuentra reversada.';
       return;
     end if;
     
     --==Obtenemos los datos del usuario de la transaccion
     begin
       select tn.codigo_usuario, tn.codigo_agencia, tn.codigo_sucursal, tn.movi_total_transa 
       into ln_codigo_usuario_o, ln_codigo_agencia_o, ln_codigo_sucursal_o, ln_movi_total_transa_o
       from capta_transacciones_tn tn
       where tn.codigo_movimiento = pn_codigo_movimiento;
     exception when others then
       pv_error:='Error al momento de obtener los datos de la transacci&oacute;n: ' || sqlerrm;
       return;
     end;
     
     --==Obtenemos los datos del usuario del reverso
     begin
       select tn.codigo_usuario, tn.codigo_agencia, tn.codigo_sucursal, tn.movi_total_transa 
       into ln_codigo_usuario_r, ln_codigo_agencia_r, ln_codigo_sucursal_r, ln_movi_total_transa_r
       from capta_transacciones_tn tn
       where tn.codigo_movimiento = pn_codigo_movi_rev;
     exception when others then
       pv_error:='Error al momento de obtener los datos del reverso: ' || sqlerrm;
       return;
     end;
     
     --==Vamidamos que sea la misma informacion del usuario
     if ln_codigo_usuario_o || ln_codigo_agencia_o || ln_codigo_sucursal_o <>
        ln_codigo_usuario_r || ln_codigo_agencia_r || ln_codigo_sucursal_r then
        pv_error:='No se puede realizar el reverso debido a que los datos del usuario no son los correctos.<br>' || 
                  ln_codigo_usuario_o || ln_codigo_agencia_o || ln_codigo_sucursal_o || '<br>' ||
                  ln_codigo_usuario_r || ln_codigo_agencia_r || ln_codigo_sucursal_r || '<br>' ||
                  pn_codigo_movimiento;
        return;
     end if;
     
     if ln_movi_total_transa_o <> ln_movi_total_transa_r then
       pv_error:='El valor del reverso es diferente al valor de transaccion original.<br>' ||
                 'Valor orginal:' || ln_movi_total_transa_o || '<br>' ||
                 'Valor reverso:' || ln_movi_total_transa_r;
       return;
     end if;
           
     select nvl(max(id),0)+1
     into ln_id 
     from CAPTA_TRANSA_REVERSOS_TN;
     
     begin
       insert into CAPTA_TRANSA_REVERSOS_TN
       values(pn_codigo_movimiento,-- NUMBER(15) not null,
              pn_codigo_movi_rev,--   NUMBER(15),
              pn_codigo_movi_rev_des,--   NUMBER(15),
              pn_codigo_empresa,--    NUMBER(4),
              pn_codigo_agencia,--    NUMBER(4),
              pn_codigo_sucursal,--   NUMBER(4),
              pn_codigo_usuario,--    NUMBER(5),
              pv_nombre_maquina,--    VARCHAR2(100),
              sysdate,--fecha_registro    DATE,
              pv_observaciones,--     VARCHAR2(500),
              ln_id --                NUMBER
              );
     exception when others then
       pv_error:='Error al momento de guardar la informacion del reverso. Nro Transaccion: ' || pn_codigo_movimiento || ' ' || sqlerrm;
     END;
    
   EXCEPTION WHEN OTHERS THEN
     pv_error:='ERROR GENERAL REVERSO TRANSACCIONES: ' || sqlerrm;
   END P_GUARDA_TRANSA_REVERSOS_BILLELECT;
   --===============================================================
   --===============================================================
   PROCEDURE P_LISTA_DESTINO_FONDOS(pn_codigo_tabla         in number,
                                    pv_error                  out varchar2,
                                    C_DATOS                   OUT REF_CURSOR)

   IS
   BEGIN
     OPEN C_DATOS FOR
       select codigo_campo, descripcion_campo
       from nom_tablas_comunes
       where codigo_tabla = pn_codigo_tabla
       order by orden; 
   EXCEPTION WHEN OTHERS THEN
     pv_error:='Exception BD Lista destino de fondos: ' || sqlerrm;
   END P_LISTA_DESTINO_FONDOS;

   --===============================================================
   --===============================================================
   PROCEDURE P_DATOS_BILLETES_AD(pn_codigo_movimiento  in number,
                                 pn_codigo_persona     in number,
                                 pn_codigo_reg_bill_ad in number,
                                 pv_error              out varchar2,
                                 C_DATOS_TIT           OUT REF_CURSOR,
                                 C_DATOS_ADI           OUT REF_CURSOR,
                                 C_DATOS_REP           OUT REF_CURSOR,
                                 C_DATOS_SER           OUT REF_CURSOR)

   IS
   BEGIN
     OPEN C_DATOS_TIT FOR
       select ad.codigo_reg_bill_ad,
              ad.codigo_destino_fondos,
             (SELECT nombre
              FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(p.codigo_persona)) p1) nombre,
            (SELECT numero_identificacion 
            FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(p.codigo_persona)) p1) numero_identificacion,
            ti.descripcion,
            ri.codigo_agencia_registra,
            f_nombre_sucursal(ri.codigo_agencia_registra) agencia_apertura,
            ad.fecha_sistema fecha_transaccion,
            f_nombre_sucursal(ad.codigo_sucursal) agencia_transaccion,
            sysdate fecha_impresion,
            ad.origen_denominacion,
            ad.destino_fondos_descripcion,
            (select movi_total_transa 
              from capta_transacciones_tn
              where codigo_movimiento = ad.codigo_movimiento) movi_total_transa,
              f_nombre_usuario(ad.codigo_usuario) nombre_usuario,
            ( case when p.codigo_tipo_persona = 1 then
            (select descripcion 
              from VIMACOOP.sifv_actividades_economicas 
              where trim(codigo) = (select pt.codigo_actividad
                                    from VIMACOOP.pers_fuentes_ingreso pt
                                    where codigo_persona = p.codigo_persona
                                    and principal = 1 
                                    and rownum=1))
            else
              (select(select descripcion 
                        from VIMACOOP.Sifv_Actividades_Economicas aec
                        where aec.codigo = substr(pnn.codigo_actividad,1,5)
                        ) as descripcion_pricipal
                from VIMACOOP.Pers_Personas_No_Naturales pnn 
                where pnn.codigo_persona = p.codigo_persona) end) actividad_economica_tit  
      from vimacoop.pers_personas p
      inner join CAPTA_REGISTRO_BILLETES_AD ad on ad.codigo_persona_tit = p.codigo_persona
      inner join vimacoop.sifv_tipos_identificaciones ti on ti.codigo_tipo_identificacion = p.codigo_tipo_identificacion
      inner join vimacoop.pers_personas_relacion_institucion ri on ri.codigo_persona = p.codigo_persona
      where ad.codigo_reg_bill_ad = pn_codigo_reg_bill_ad;
      
     OPEN C_DATOS_ADI FOR
       select cedula_realiza_transa, 
              nombre_realiza_transa,
              id_pers_realiza_transa,
              (select descripcion 
              from vimacoop.sifv_tipos_identificaciones ti
              where abreviado = id_pers_realiza_transa) descripcion_id
       from CAPTA_TRANSA_DATOS_ADIC
       where codigo_movimiento = pn_codigo_movimiento;
       
     OPEN C_DATOS_REP FOR
       select pr.codigo_persona_repres, 
             (SELECT nombre
              FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(pr.codigo_persona_repres)) p1) nombre,
              (SELECT numero_identificacion 
              FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(pr.codigo_persona_repres)) p1) numero_identificacion,
              ti.descripcion,
              (select descripcion 
              from VIMACOOP.sifv_actividades_economicas 
              where trim(codigo) = (select pt.codigo_actividad
                                    from VIMACOOP.pers_fuentes_ingreso pt
                                    where codigo_persona = pr.codigo_persona_repres
                                    and principal = 1 
                                    and rownum=1)) actividad_economica
      from VIMACOOP.Pers_Representantes pr
      inner join vimacoop.pers_personas p on p.codigo_persona = pr.codigo_persona_repres
      inner join vimacoop.sifv_tipos_identificaciones ti on ti.codigo_tipo_identificacion = p.codigo_tipo_identificacion
      where pr.codigo_persona = pn_codigo_persona
      and pr.estado = 1;
     
     OPEN C_DATOS_SER FOR
       select sb.codigo_movimiento, sb.codigo_desglose, sb.numero_serie_billetes
       from CAPTA_TRANSA_SERIES_BILLETES sb
       inner join CAPTA_REGISTRO_BILLETES_AD da on da.codigo_movimiento = sb.codigo_movimiento
       where da.codigo_reg_bill_ad = pn_codigo_reg_bill_ad
       order by codigo_desglose;
   EXCEPTION WHEN OTHERS THEN
     pv_error:='Exception BD Datos billetes AD: ' || sqlerrm;
   END P_DATOS_BILLETES_AD;

   --===============================================================
   --===============================================================
   PROCEDURE P_BUSCA_REG_BILL_AD(pv_tipo_busqueda    in varchar2,
                                 pd_fecha_inicial    in date,
                                 pd_fecha_final      in date,
                                 pn_codigo_persona   in number,
                                 pv_error            out varchar2,
                                 C_DATOS             OUT REF_CURSOR)

   IS
   BEGIN
     if pv_tipo_busqueda = 'FE' then
       OPEN C_DATOS FOR
         select ad.codigo_reg_bill_ad,
                ad.codigo_destino_fondos,
                ad.codigo_movimiento,
                ad.codigo_persona_tit,
               (SELECT nombre
                FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(p.codigo_persona)) p1) nombre,
                (SELECT numero_identificacion 
                FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(p.codigo_persona)) p1) numero_identificacion,
                ti.descripcion,
                ri.codigo_agencia_registra,
                f_nombre_sucursal(ri.codigo_agencia_registra) agencia_apertura,
                ad.fecha_sistema fecha_transaccion,
                f_nombre_sucursal(ad.codigo_sucursal) agencia_transaccion,
                ad.origen_denominacion,
                ad.destino_fondos_descripcion,
              (select movi_total_transa 
                from capta_transacciones_tn
                where codigo_movimiento = ad.codigo_movimiento) movi_total_transa,
                f_nombre_usuario(ad.codigo_usuario) nombre_usuario
          from vimacoop.pers_personas p
          inner join CAPTA_REGISTRO_BILLETES_AD ad on ad.codigo_persona_tit = p.codigo_persona
          inner join vimacoop.sifv_tipos_identificaciones ti on ti.codigo_tipo_identificacion = p.codigo_tipo_identificacion
          inner join vimacoop.pers_personas_relacion_institucion ri on ri.codigo_persona = p.codigo_persona and ri.codigo_relacion =1
          where trunc(ad.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
          order by ad.fecha_sistema;
     end if;
     
     if pv_tipo_busqueda = 'SO' then
       OPEN C_DATOS FOR
         select ad.codigo_reg_bill_ad,
                ad.codigo_destino_fondos,
                ad.codigo_movimiento,
                ad.codigo_persona_tit,
               (SELECT nombre
                FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(p.codigo_persona)) p1) nombre,
                (SELECT numero_identificacion 
                FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(p.codigo_persona)) p1) numero_identificacion,
                ti.descripcion,
                ri.codigo_agencia_registra,
                f_nombre_sucursal(ri.codigo_agencia_registra) agencia_apertura,
                ad.fecha_sistema fecha_transaccion,
                f_nombre_sucursal(ad.codigo_sucursal) agencia_transaccion,
                ad.origen_denominacion,
                ad.destino_fondos_descripcion,
              (select movi_total_transa 
                from capta_transacciones_tn
                where codigo_movimiento = ad.codigo_movimiento) movi_total_transa,
                f_nombre_usuario(ad.codigo_usuario) nombre_usuario
          from vimacoop.pers_personas p
          inner join CAPTA_REGISTRO_BILLETES_AD ad on ad.codigo_persona_tit = p.codigo_persona
          inner join vimacoop.sifv_tipos_identificaciones ti on ti.codigo_tipo_identificacion = p.codigo_tipo_identificacion
          inner join vimacoop.pers_personas_relacion_institucion ri on ri.codigo_persona = p.codigo_persona and ri.codigo_relacion =1
          where trunc(ad.codigo_persona_tit) = pn_codigo_persona
          and trunc(ad.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
          order by ad.fecha_sistema;
     end if;
     
     if pv_tipo_busqueda = 'US' then
       OPEN C_DATOS FOR
         select ad.codigo_reg_bill_ad,
                ad.codigo_destino_fondos,
                ad.codigo_movimiento,
                ad.codigo_persona_tit,
               (SELECT nombre
                FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(p.codigo_persona)) p1) nombre,
                (SELECT numero_identificacion 
                FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(p.codigo_persona)) p1) numero_identificacion,
                ti.descripcion,
                ri.codigo_agencia_registra,
                f_nombre_sucursal(ri.codigo_agencia_registra) agencia_apertura,
                ad.fecha_sistema fecha_transaccion,
                f_nombre_sucursal(ad.codigo_sucursal) agencia_transaccion,
                ad.origen_denominacion,
                ad.destino_fondos_descripcion,
              (select movi_total_transa 
                from capta_transacciones_tn
                where codigo_movimiento = ad.codigo_movimiento) movi_total_transa,
                f_nombre_usuario(ad.codigo_usuario) nombre_usuario
          from vimacoop.pers_personas p
          inner join CAPTA_REGISTRO_BILLETES_AD ad on ad.codigo_persona_tit = p.codigo_persona
          inner join vimacoop.sifv_tipos_identificaciones ti on ti.codigo_tipo_identificacion = p.codigo_tipo_identificacion
          inner join vimacoop.pers_personas_relacion_institucion ri on ri.codigo_persona = p.codigo_persona and ri.codigo_relacion =1
          where trunc(ad.codigo_usuario) = pn_codigo_persona
          and trunc(ad.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
          order by ad.fecha_sistema;
     end if;

   EXCEPTION WHEN OTHERS THEN
     pv_error:='Exception BD Lista REG.BIL.AD: ' || sqlerrm;
   END P_BUSCA_REG_BILL_AD;

   --===============================================================
   --===============================================================
   PROCEDURE P_VALIDA_TRANSA_DEPO_INICIAL(pn_codigo_producto         in number,
                                          pn_codigo_transa           in number,
                                          pn_codigo_concepto         in number,
                                          pn_cuen_numero_cuenta      in number,
                                          pv_error                  out varchar2)

   IS
      ln_existe_transa      number:=0;
      ln_existe_transa_dep  number:=0;
   BEGIN
     if pn_codigo_producto = 2 then
       select count(*)
       into ln_existe_transa 
       from capta_transacciones_tn tn
       where codigo_producto = pn_codigo_producto
       and cuen_numero_cuenta = pn_cuen_numero_cuenta;
       --and tn.codigo_transaccion = pn_codigo_transa
       --and tn.codigo_concepto in(1, 6, 7);
         
       if ln_existe_transa = 0 then
         --==1 = Deposito.
         if pn_codigo_transa = '1' then
           --==1 = Apertura de cuenta.
           --==6 = Apertura grupo vulnerable y regularizacion.
           --==7 = Apertura cuenta donacion.
           if pn_codigo_concepto not in (1,6,7) then
             pv_error:='El concepto seleccionado no es correcto para la primera transaccion.';
           end if;
         else
           pv_error:='La transaccion seleccionado no es correcto para la primera transaccion.';
         end if;  
       else
         if pn_codigo_transa = '1' then
           if pn_codigo_concepto in (1,6,7) then
             pv_error:='No se puede realizar la transaccion debido a que ya existe un deposito de apertura de cuenta.';
             return;
           end if;
         end if;
       end if;
     end if;
   EXCEPTION WHEN OTHERS THEN
     pv_error:='Exception: VALIDA DEPOSITO INICIAL: ' || sqlerrm;
   END P_VALIDA_TRANSA_DEPO_INICIAL;   
  
     --===============================================================
   --===============================================================
  
  PROCEDURE P_GUARDA_TRANSA_SPI_SPL    (PN_CODIGO_MOVIMIENTO                   in number,
                                        PN_TIPO_INSTITUCION_FINANCIERA         in number,
                                        PN_CODIGO_INSTITUCION_FINANCIERA       in number,
                                        PV_NOMBRE_BENEFICIARIO_ORDENANTE       in VARCHAR2,
                                        PV_CTA_BENEFICIARIO_ORDENANTE          in VARCHAR2,
                                        pv_error                               OUT VARCHAR2)
  IS
  begin
    insert into CAPTA_TRANSA_SPI_SPL
    values(PN_CODIGO_MOVIMIENTO,--    NUMBER not null,
           PN_TIPO_INSTITUCION_FINANCIERA,-- NUMBER not null,
           PN_CODIGO_INSTITUCION_FINANCIERA,
           PV_NOMBRE_BENEFICIARIO_ORDENANTE,
           PV_CTA_BENEFICIARIO_ORDENANTE           
           );
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: GUARDAR TRANSACCION SPI/SPL: ' || sqlerrm;
  END P_GUARDA_TRANSA_SPI_SPL;


  --======================================================================================
  --======================================================================================
  PROCEDURE P_BUSCA_PERSONA_REALIZA_TRANSA(pn_codigo_socio                 in number,
                                           pn_codigo_producto              in number,
                                           pn_cuen_numero_cuenta           in number,
                                           pv_numero_identificacion        in varchar2,
                                           pv_tipo_persona                 out varchar2,
                                           C_DATOS                         out ref_cursor,
                                           pv_error                        OUT VARCHAR2)
  IS
     ln_codigo_persona     number:=0;
     ln_cta_propia         number:=0;
     ln_tipo_persona       number:=0;
     ld_fecha_naci         date;
     ln_edad               number:=0;
     ln_existe_repres      number:=0;
     ln_llena_licitud      varchar2(1):='N';
     lv_tipo_persona       varchar2(10):=null;
     ln_licitud_pendiente  number:=0;
     ld_fecha              date;
     lv_mensaje_licitud    varchar2(500):=null;
  BEGIN      
    begin
      select codigo_persona
      into ln_codigo_persona
      from vimacoop.pers_personas
      where numero_identificacion = pv_numero_identificacion;
    exception when no_data_found then
      ln_codigo_persona:=0;
      when others then
       pv_error:= 'Exception Obtener informacion del socio: ' || sqlerrm;
       return; 
    end;
    
    if ln_codigo_persona <> 0 then
      select COUNT(*), min (movi_fecha_sistema)
      into ln_licitud_pendiente, ld_fecha
      from capta_transa_licitud_acumulado la
      where codigo_socio=pn_codigo_socio
      and trunc(movi_fecha_sistema) >= to_date('01/01/2022','dd/mm/yyyy')
      and estado = 'N';
    
      if ln_licitud_pendiente>0 then
        lv_mensaje_licitud:='Estimado socio Ud. tiene '|| ln_licitud_pendiente || ' licitudes pendientes por firmar desde ' || ld_fecha;
      end if;
    
      begin
        select codigo_tipo_persona
        into ln_tipo_persona
        from vimacoop.pers_personas
        where codigo_persona = pn_codigo_socio;
      exception when no_data_found then
         pv_error:= 'Exception Obtener informacion del socio titular: ' || sqlerrm;
         return; 
      end;
      
      if ln_tipo_persona=1 then
        select fecha_nacimiento
        into ld_fecha_naci 
        from VIMACOOP.pers_personas_naturales pn
        where pn.codigo_persona = pn_codigo_socio;--codigo de socio titular de la cuenta 
        
        select F_EDAD_SOCIO(ld_fecha_naci,trunc(sysdate)) 
        into ln_edad 
        FROM dual;
        
        if nvl(ln_edad,0) < 18 then
          select count(*)
          into ln_existe_repres 
          from vimacoop.pers_representantes
          where codigo_persona = pn_codigo_socio
          and codigo_persona_repres = ln_codigo_persona
          and codigo_tipo_representante = 1--1 REPRESENTANTE LEGAL
          and estado = 1;
          
          if ln_existe_repres > 0 then
            ln_llena_licitud:= 'S';
            lv_tipo_persona:='RM';
            pv_tipo_persona:=lv_tipo_persona;
          else
            ln_llena_licitud:= 'N';
          end if;
        else
          ln_existe_repres:=0;
          
          select count(*)--Verificamos si es apoderado de la cuenta.
          into ln_existe_repres 
          from vimacoop.pers_representantes
          where codigo_persona = pn_codigo_socio
          and codigo_persona_repres = ln_codigo_persona
          and codigo_tipo_representante = 3--3 APODERADO
          and estado = 1;
          
          if ln_existe_repres > 0 then
            ln_llena_licitud:= 'S';
            lv_tipo_persona:='AP';
            pv_tipo_persona:=lv_tipo_persona;
          else
           select count(*)--Verificamos si es la cuenta propia
            into ln_cta_propia 
            from capta_cuentas_socios ccs
            where ccs.codigo_socio = ln_codigo_persona
            and ccs.cuen_numero_cuenta = pn_cuen_numero_cuenta
            and ccs.codigo_producto = pn_codigo_producto;
            
            if ln_cta_propia > 0 then
              ln_llena_licitud:= 'S';
              lv_tipo_persona:='PR';
              pv_tipo_persona:=lv_tipo_persona;
            else
              ln_llena_licitud:= 'N';
            end if; 
          end if;
        end if;
      else
        ln_existe_repres:=0;
        
        select count(*)
        into ln_existe_repres 
        from vimacoop.pers_representantes
        where codigo_persona = pn_codigo_socio
        and codigo_persona_repres = ln_codigo_persona
        and codigo_tipo_representante = 1--1 REPRESENTANTE LEGAL
        and estado = 1;
        
        if ln_existe_repres > 0 then
          ln_llena_licitud:= 'S';
          lv_tipo_persona:='RP';
          pv_tipo_persona:=lv_tipo_persona;
        else
          ln_llena_licitud:= 'N';
        end if;
      end if;
    
      OPEN C_DATOS FOR
        select f_nombre_socio(ln_codigo_persona) nombre_socio , 
              ln_llena_licitud realiza_licitud, lv_tipo_persona tipo_persona, 
              ln_licitud_pendiente licitud_pendiente, lv_mensaje_licitud mensaje_licitud,
              ld_fecha fecha_licitud
        from dual;
    else
      OPEN C_DATOS FOR
        select nombres nombre_socio, ln_llena_licitud realiza_licitud, 'ND' tipo_persona, 
        ln_licitud_pendiente licitud_pendiente, lv_mensaje_licitud mensaje_licitud,
        ld_fecha fecha_licitud
        from cg_personas_rc2
        where cedula = pv_numero_identificacion;
    end if;

  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: DATOS PERSONA REALIZA TRANSA: ' || sqlerrm;
  END P_BUSCA_PERSONA_REALIZA_TRANSA;
                                    
END PK_TRANSACCIONES;
/
