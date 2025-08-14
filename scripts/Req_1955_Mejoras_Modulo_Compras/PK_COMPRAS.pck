CREATE OR REPLACE PACKAGE PK_COMPRAS is

TYPE ref_cursor IS REF CURSOR;

procedure p_pais(C_OBTIENE_PAIS out ref_cursor);

PROCEDURE P_OBTIENE_TIPO_DOCUMENTOS(  Pn_codigo_empresa in NUMBER,
                    Pn_codigo_agencia in NUMBER,
                    Pn_codigo_sucursal in NUMBER,                                
                    C_OBTIENE_TIPO_DOC out ref_cursor);  

PROCEDURE P_OBTIENE_PROVEEDORES(Pn_codigo_empresa in NUMBER,                
                                 C_OBTIENE_PROVEEDOR out ref_cursor);

PROCEDURE P_OBTIENE_PROVEEDORESCODNOM(Pn_codigo_empresa in NUMBER,pn_codigo in VARCHAR2,pn_razonsocia in VARCHAR2,
                                                 C_OBTIENE_PROVEEDOR out ref_cursor);
                                                                 
PROCEDURE P_OBTIENE_COMPROBANTES(C_OBTIENE_COMPROBANTES out ref_cursor);

PROCEDURE P_OBTIENE_SUSTENTO_TRIBUTARIO(C_OBTIENE_SUSTENTO_TRIBUTARIO out ref_cursor);

 PROCEDURE P_OBTIENE_BODEGAS(Pn_codigo_empresa in NUMBER,
                               Pn_codigo_agencia in NUMBER,
                              Pn_codigo_sucursal in NUMBER,
                              C_OBTIENE_BODEGAS out ref_cursor);
                              
PROCEDURE P_OBTIENE_PARAMETRO(Pn_codigo_empresa in NUMBER,
                                 P_Par_Codigo in VARCHAR2,
                                 C_OBTIENE_PARAMETRO out ref_cursor);
                                
 
  --===============================================================================
  --===============================================================================
  PROCEDURE P_INGRESO_COMPRAS_CABECERA(PN_CODIGO_EMPRESA     in NUMBER,
                                        PN_CODIGO_AGENCIA                 in NUMBER,
                                        PN_CODIGO_SUCURSAL                in NUMBER,
                                        PN_CODIGO_USUARIO                 in NUMBER,                  
                                        PN_BOD_CODIGO                     in NUMBER,
                                        P_PROV_CODIGO                     in VARCHAR2,
                                        P_AUTORIZACION_SRI                IN VARCHAR2,
                                        P_CCOM_NUM_FAC_ESTABL             in VARCHAR2,
                                        P_CCOM_NUM_FAC_PUNTOEMIT          in VARCHAR2,
                                        P_CCOM_NUM_FAC_SECUENCIA          in VARCHAR2,
                                        P_TIPO_DOC_CODIGO                 in VARCHAR2,
                                        P_CODIGO_SUSTENTO                 in VARCHAR2,
                                        PN_CCOM_AFECTA_INVENTARIO         in NUMBER,
                                        PN_CCOM_SUBTOT_IVA                in NUMBER,
                                        PN_CCOM_SUBTOT_SIN_IVA            in NUMBER,
                                        PN_CCOM_PORC_IVA                  in NUMBER,
                                        PN_CCOM_VALOR_IVA                 in NUMBER,
                                        PN_CCOM_PORC_TRANS                in NUMBER,
                                        PN_CCOM_VALOR_TRANS               in NUMBER,
                                        PN_CCOM_DESCGEN_IVA_POR           in NUMBER,
                                        PN_CCOM_DESCGEN_IVA_VAL           in NUMBER,
                                        PN_CCOM_DESCGEN_S_IVA_POR         in NUMBER,
                                        PN_CCOM_DESCGEN_S_IVA_VAL         in NUMBER,
                                        PN_CCOM_TOTAL                     in NUMBER,
                                        PN_CCOM_RETIVA                    in NUMBER,
                                        PN_CCOM_RETFUE                    in NUMBER,
                                        P_CCOM_FECHA_EMISION              in DATE,
                                        P_CCOM_FECHA_REGISTRO             in DATE,
                                        PN_CCOM_TRANS_IVA                 in NUMBER,
                                        P_CCOM_NUM_AUTORI_SRI_FACT        in VARCHAR2,
                                        P_CCOM_FECHACADUCAFACTURA         in VARCHAR2,
                                        PN_CCOM_BASEIMPONIBLEICE          in NUMBER,
                                        PN_COD_PORCENTAJE_ICE             in NUMBER,
                                        PN_CCOM_PORCENTAJEICE             in NUMBER,
                                        PN_CCOM_VALORICE                  in NUMBER,
                                        P_CODIGO_TIPO_COMPROB             in VARCHAR2,
                                        PN_CCOM_SALDO_COMPRA              in NUMBER,
                                        PV_CCOM_PAGOLOCEXT                in VARCHAR2,
                                        PV_CCOM_PAISEFECPAGO              in VARCHAR2,
                                        PV_CCOM_APLICCONVDOBTRIB          in VARCHAR2,
                                        PV_CCOM_PAGEXTSUJRETNORLEG        in VARCHAR2,
                                        P_CCOM_DOCUMENTO                  in out VARCHAR2,
                                        PV_CODIGO_FORMA_PAGO              in varchar2,
                                        PV_CCOM_DOCUMENTO_NOTA_CRED       IN VARCHAR2,
                                        PN_CCOM_SUBTOT_EXCENTO_IVA        in NUMBER,
                                        PV_ERROR                          out VARCHAR2);
          
  --=============================================================================
  --=============================================================================
  PROCEDURE P_INGRESO_COMPRAS_DETALLE(PN_CODIGO_EMPRESA              in NUMBER,
                                      PN_CODIGO_AGENCIA                 in NUMBER,
                                      PN_CODIGO_SUCURSAL                in NUMBER,
                                      PN_CCOM_DOCUMENTO                 in NUMBER,
                                      PN_BOD_CODIGO                     in NUMBER,
                                      PN_DCOM_IVA                       in NUMBER,
                                      PN_DCOM_COSTO_UNI                 in NUMBER,
                                      PV_TIPO_ITEM                      in VARCHAR2,
                                      PV_DCOM_RET                       in VARCHAR2,
                                      PN_NUM_LINEA                      in NUMBER,
                                      PN_DCOM_INC_IVA_GAS_COMP          in NUMBER,
                                      PV_DCOM_GAS_ACT                   in VARCHAR2,
                                      PV_EXCENTO_IVA                    in VARCHAR2,
                                      PN_VALOR_EXCENTO_IVA              in NUMBER,
                                      PV_CODIGO_TIPO_IVA                in VARCHAR2,
                                      PV_ERROR                          out VARCHAR2);
  
  
PROCEDURE P_OBTIENE_CON_PARAMETROS(Pn_codigo_empresa in NUMBER,                  
                  Pn_codigo_sucursal in NUMBER,
                  P_per_codigo in VARCHAR2,
                  P_par_modulo in VARCHAR2,
                  C_OBTIENE_CON_PARAMETROS out ref_cursor);                            
                 
  --===================================================================================
  --===================================================================================
  PROCEDURE P_LISTADO_COMPRAS(PN_CODIGO_EMPRESA     in NUMBER,
                              PN_CODIGO_AGENCIA                 in NUMBER,
                              PN_CODIGO_SUCURSAL                in NUMBER,
                              PV_CODIGO_PROVEDOR                IN NUMBER,
                              PV_FECHA_INICIO                   IN DATE,
                              PV_FECHA_FINAL                    IN DATE,
                              PV_NUMERO_COM                     IN VARCHAR2,
                              PV_OPCION                         IN VARCHAR2,
                              C_FACTURAS_CABECERA               out ref_cursor,
                              C_FACTURAS_DETALLE               out ref_cursor);
                  
  PROCEDURE P_LISTADO_GASTOS(PN_CODIGO_EMPRESA     in NUMBER,
                             PV_CODIGO_PROVEDOR    IN VARCHAR2,
                             NUM_FACTURA           IN VARCHAR2,
                             PN_NUM_LINEA_COMP     IN NUMBER,
                             TIPO                  IN VARCHAR2,
                             PV_CCOM_DOCUMENTO     IN VARCHAR2,
                             C_GASTOS              out ref_cursor);
                             
                  
  PROCEDURE P_INGRESO_GASTOS(PN_CODIGO_EMPRESA   IN NUMBER,
                              PN_CODIGO_AGENCIA  IN  NUMBER,
                              PN_CODIGO_SUCURSAL IN  NUMBER,
                              PV_CCOM_DOCUMENTO  IN  VARCHAR2,
                              PN_BOD_CODIGO      IN  NUMBER,
                              PV_TIPO_ITEM       IN  VARCHAR2,
                              PV_CI_FACTURA      IN  VARCHAR2,
                              PV_PRO_CODIGO      IN  VARCHAR2,
                              PV_CUE_CODIGO      IN  VARCHAR2,
                              PN_VALORUNI        IN  NUMBER,
                              PN_NUM_LINEA       IN  NUMBER,
                              PN_NUM_LINEA_COMP  IN  NUMBER,
                              PV_DI_IVA          IN VARCHAR2);
                              
  PROCEDURE P_LISTADO_ACTIVOS(PN_CODIGO_EMPRESA     in NUMBER,
                              PV_CODIGO_PROVEDOR    IN VARCHAR2,
                              NUM_FACTURA           IN VARCHAR2,
                              PN_NUM_LINEA_COMP     IN NUMBER,
                              TIPO                  IN VARCHAR2,
                              PV_CCOM_DOCUMENTO     IN VARCHAR2,
                              C_ACTIVOS             out ref_cursor);
                  
  PROCEDURE P_INGRESO_ACTIVOS(PN_CODIGO_EMPRESA     IN NUMBER,
                                PN_CODIGO_AGENCIA   IN NUMBER,
                                PN_CODIGO_SUCURSAL  IN NUMBER,
                                PV_CCOM_DOCUMENTO   IN VARCHAR2,
                                PN_BOD_CODIGO       IN NUMBER,
                                PV_PROD_CODIGO      IN VARCHAR2,
                                PV_CI_TIPO          IN VARCHAR2,
                                PV_CI_FACTURA       IN VARCHAR2,
                                PV_PRO_CODIGO       IN VARCHAR2,
                                PV_DI_CODIGO        IN VARCHAR2,
                                PV_CI_DESCRIPCION   IN VARCHAR2,
                                PN_DI_CANTIDAD      IN NUMBER,
                                PN_DI_VALUNI        IN NUMBER,
                                PN_DI_VIDAUTIL      IN NUMBER,
                                PN_NUM_LINEA        IN  NUMBER,
                                PN_NUM_LINEA_COMP   IN NUMBER,
                                PN_DI_IVA           IN NUMBER,
                                PV_CUE_CODIGO       IN VARCHAR2,
                                PN_CODIGO_GRUPO     IN NUMBER,
                                PV_TIPO_VIDA_UTIL   IN VARCHAR2,
                                PN_CODIGO_SUBCLA_ACTIVOS    IN VARCHAR2,
                                PV_ERROR            OUT VARCHAR2);
  
 PROCEDURE P_LISTADO_SUBMINISTROS(PN_CODIGO_EMPRESA      in NUMBER,
                                     NUM_FACTURA            IN VARCHAR2,
                                     PN_NUM_LINEA_COMP      IN NUMBER,
                                     PV_CCOM_DOCUMENTO      IN VARCHAR2,
                                     C_SUBMINISTROS         out ref_cursor,
                                     C_SUBMINISTROS1        out ref_cursor);
  
  PROCEDURE P_INGRESO_SUBMINISTROS(PN_CODIGO_EMPRESA     IN NUMBER,
                                    PN_CODIGO_SUCURSAL   IN NUMBER,
                                    PN_CODIGO_AGENCIA    IN NUMBER,
                                    PN_CODIGO_USUARIO    IN NUMBER,
                                    PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                    PV_DESCRIPCION       IN VARCHAR2,
                                    PV_FECHA             IN DATE,
                                    PN_CODIGO_BODEGA     IN NUMBER,
                                    PN_VALOR_IVA         IN NUMBER,
                                    PN_VALOR_SIN_IVA     IN NUMBER,
                                    PN_PORC_IVA          IN NUMBER,
                                    PN_COSTO_IVA         IN NUMBER,
                                    PN_MOTIVO            IN VARCHAR2,
                                    PV_ESTADO            IN VARCHAR2,
                                    PN_TOTAL_INGRESO     IN NUMBER,
                                    PV_CCOM_DOCUMENTO    IN VARCHAR2,
                                    PV_CI_FACTURA        IN VARCHAR2,
                                    PN_NUM_LINEA         IN NUMBER,
                                    PV_CODIGO_DOCUMENTO    IN OUT VARCHAR2);
        
   PROCEDURE P_INGRESO_SUBMINISTROS_DETALLE(PN_CODIGO_EMPRESA    IN NUMBER,
                                            PN_CODIGO_SUCURSAL   IN NUMBER,
                                            PN_CODIGO_AGENCIA    IN NUMBER,
                                            PN_CODIGO_USUARIO    IN NUMBER,
                                            PV_CODIGO_DOCUMENTO  IN VARCHAR2,
                                            PN_CODIGO_BODEGA     IN NUMBER,
                                            PV_CODIGO_PRODUCTO   IN VARCHAR2,
                                            PN_CANTIDAD          IN NUMBER,
                                            PV_IVA               IN VARCHAR2,
                                            PN_COSTO             IN NUMBER,
                                            PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                            PN_TOTAL_REGISTRO    IN NUMBER,
                                            PD_FECHA             IN DATE,
                                            PV_TIPO_ITEM         IN VARCHAR2);
                                                                                                                
  PROCEDURE P_GRABA_PAGO (PN_CODIGO_EMPRESA   IN NUMBER,
                          PN_CODIGO_SUCURSAL  IN NUMBER,
                          PN_CODIGO_AGENCIA   IN NUMBER,
                          PN_CODIGO_USUARIO   IN NUMBER,
                          PV_PROV_CODIGO      IN VARCHAR2,
                          PV_CCOM_DOCUMENTO   IN VARCHAR2,
                          Pv_Error            OUT VARCHAR2);
                          
  PROCEDURE P_GENERA_SERIES(PN_CODIGO_EMPRESA     IN NUMBER,
                            PN_CODIGO_SUCURSAL    IN NUMBER,
                            PV_FACTURA            IN VARCHAR2,
                            PV_PROV_CODIGO        IN VARCHAR2,
                            PD_CCOM_FECHA_EMISION IN DATE,
                            PV_ERROR              OUT VARCHAR2); 

  PROCEDURE P_CONTA_COMPRAS(PN_CODIGO_EMPRESA   IN NUMBER,
                            PN_CODIGO_SUCURSAL  IN NUMBER,
                            PN_CODIGO_USUARIO   IN NUMBER,
                            PV_PROV_CODIGO      IN VARCHAR2,
                            PV_CCOM_DOCUMENTO   IN VARCHAR2,
                            PV_ERROR            IN OUT VARCHAR2);
  
    PROCEDURE P_INGRESOS_OTROS_ING_ENG_CAB(
                            PN_CODIGO_EMPRESA       IN  NUMBER,
                            PN_CODIGO_SUCURSAL      IN  NUMBER,
                            PN_CODIGO_AGENCIA       IN  NUMBER,
                            PN_CODIGO_USUARIO       IN  NUMBER,
                            PV_CODIGO_DOCUMENTO     IN OUT VARCHAR2,
                            PV_DESCRIPCION          IN  VARCHAR2,
                            PV_TIPO_DOCUMENTO       IN  VARCHAR2,
                            PV_FECHA                IN  DATE,
                            PN_CODIGO_BODEGA        IN  NUMBER,
                            PN_VALOR_IVA            IN  NUMBER,
                            PN_VALOR_SIN_IVA        IN  NUMBER,
                            PN_PORC_IVA             IN  NUMBER,
                            PN_COSTO_IVA            IN  NUMBER,
                            PV_MOTIVO               IN  VARCHAR2,
                            PV_ESTADO               IN  VARCHAR2,
                            PN_TOTAL_INGRESO        IN  NUMBER,
                            PV_TIPO                 IN  VARCHAR2,
                            PN_CODIGO_SUC_LOGEO     IN NUMBER,
                            PV_CODIGO_MAQUINA       IN VARCHAR2,
                            PV_ERROR                OUT VARCHAR2);  

  PROCEDURE P_INGRESOS_OTROS_ING_ENG_DET(
                                        PN_CODIGO_EMPRESA    IN NUMBER,
                                        PN_CODIGO_SUCURSAL   IN NUMBER,
                                        PN_CODIGO_AGENCIA    IN NUMBER,
                                        PN_CODIGO_USUARIO    IN NUMBER,
                                        PV_CODIGO_DOCUMENTO  IN VARCHAR2,
                                        PN_CODIGO_BODEGA     IN NUMBER,
                                        PV_CODIGO_PRODUCTO   IN VARCHAR2,
                                        PN_CANTIDAD          IN NUMBER,
                                        PV_IVA               IN VARCHAR2,
                                        PN_COSTO             IN NUMBER,
                                        PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                        PN_TOTAL_REGISTRO    IN NUMBER,
                                        PV_CUE_CODIGO        IN VARCHAR2,
                                        PD_FECHA             IN DATE,
                                        PV_ESTADO            IN VARCHAR2,
                                        PV_TIPO              IN  VARCHAR2,
                                        PV_ERROR             OUT VARCHAR2
                                        );
                                                                  
  PROCEDURE P_INGRESO_TRANSACCION(  PN_CODIGO_EMPRESA              IN NUMBER,
                                    PN_CODIGO_AGENCIA              IN NUMBER,
                                    PN_CODIGO_SUCURSAL             IN NUMBER,
                                    PV_TRAN_DOCUMENTO              IN VARCHAR2,
                                    PN_BOD_CODIGO                  IN NUMBER,
                                    PV_PROD_CODIGO                 IN VARCHAR2,
                                    PV_TIPO_DOC_CODIGO             IN VARCHAR2,
                                    PN_TRAN_CANTIDAD               IN NUMBER,
                                    PN_TRAN_COSTO_TOT              IN NUMBER,
                                    PN_TRAN_COSTO_PROM             IN NUMBER,
                                    PD_TRAN_FECHA                  IN DATE,
                                    PV_TRAN_ESTADO                 IN VARCHAR2,
                                    PV_LOTE                        IN VARCHAR2 DEFAULT NULL                                    
                                 );
                                 
   PROCEDURE P_KARDEX (PN_CODIGO_EMPRESA                IN NUMBER,
                        PN_CODIGO_AGENCIA               IN NUMBER,
                        PN_CODIGO_SUCURSAL              IN NUMBER,
                        PN_CODIGO_BEDEGA                IN NUMBER,
                        PN_CDIGO_PRODUCTO               IN VARCHAR2,
                        PD_FECHA_INICIO                 IN DATE,
                        PD_FECHA_FINAL                  IN DATE
                      );
                            
  PROCEDURE P_GENERA_ATS( PN_CODIGO_EMPRESA   IN NUMBER,
                          PD_FECHAGENERA_INI  IN DATE,
                          PD_FECHAGENERA_FIN  IN DATE,
                          PN_CODIGO_USUARIO   IN NUMBER,
                          C_ATS               OUT REF_CURSOR,
                          PV_ERROR            OUT VARCHAR2);

    PROCEDURE P_FACTURAS_PEND_PROVEEDOR ( PN_CODIGO_EMPRESA   IN NUMBER,
                                          PN_CODIGO_SUCURSAL  IN NUMBER,
                                          PN_CODIGO_PROVEEDOR IN NUMBER,
                                          C_FACT_PENDIENTES   OUT REF_CURSOR);

    PROCEDURE P_FORMAS_PAGO_PROVEEEDOR(PN_CODIGO_EMPRESA IN NUMBER,
                                       C_FORMAS_PAGO OUT REF_CURSOR);

    PROCEDURE P_BANCOS_PAGO_PROVEEEDOR(PN_CODIGO_EMPRESA IN NUMBER,
                                       C_BANCOS          OUT REF_CURSOR);
                                       
    PROCEDURE P_CUENTAS_SOCIOS_PROVEEEDOR(PN_CODIGO_EMPRESA     IN NUMBER,
                                          PN_CUEN_NUMERO_CUENTA IN NUMBER,
                                          PN_NOMBRE             IN VARCHAR2,
                                          C_CUENTAS_SOCIOS      OUT REF_CURSOR);


    --=============================================
    --=============================================
    PROCEDURE P_GRABA_PAGO_FACT_PROV( Pn_CodigoEmpresa            in number,
                                      Pn_CodigoSucursal           in number,
                                      Pn_CodigoAgencia            in number,
                                      Pn_CodigoUsuario            in number,
                                      Pv_Codigo_Proveedor         in varchar2,
                                      Pv_Ccom_Documento           in varchar2,
                                      Pv_Num_factura_Cancela      in varchar2,
                                      Pn_ValorOriginalFactura     in number, --valor Total de la factura(valor original)
                                      Pn_ValorSaldoFactura        in number, --El saldo por pagar de la factura
                                      Pn_ValorCancelaFactura      in number, --TOTAL DEL PAGO --El valor Total q va a cancelar por las facturas
                                      Pv_Forma_Pago               in varchar2,
                                      Pv_Cuenta_Contable_Banco    in varchar2,
                                      Pv_Numero_cheque            in varchar2,
                                      Pv_Cuenta_Cheque            in varchar2,
                                      Pv_banco                    in varchar2,
                                      Pv_Num_Cta_banco            in varchar2,
                                      Pv_Observaciones            in varchar2,
                                      Pn_Cuen_Numero_Cuenta       in number,
                                      Pv_Beneficiario_Cheque      in varchar2,
                                      Pn_Saldo                    in out number,
                                      Pn_Secuencia                in out number,
                                      pn_sucursal_pago            in number,
                                      pv_cuenta_plan              in varchar2,
                                      pd_fecha_contable           in date,
                                      Pv_IdentificacionOri        in varchar2,
                                      Pv_ClienteCtaInstFin        in varchar2,
                                      Pv_ClienteNombres           in varchar2,
                                      Pv_CodigoCtaInstBan         in varchar2,
                                      Pv_CodTipCtaInstFin         in varchar2,
                                      Pv_IdentificacionDestino    in varchar2,
                                      Pv_CodOrigenOrdenPago       in varchar2,
                                      Pv_CodConceptoOrdenPago     in varchar2,
                                      Pn_CodTipInstFinanciera     in number,
                                      Pv_Error                    out varchar2);
                                      
                                  
    PROCEDURE P_LISTADO_OTROS_INGRESOS(PN_CODIGO_EMPRESA         IN NUMBER,
                                       PN_CODIGO_AGENCIA         IN NUMBER,
                                       PN_CODIGO_SUCURSAL        IN NUMBER,
                                       PV_TIPO_DOCUMENTO         IN VARCHAR2,
                                       PV_CODIGO_DOCUMENTO       IN VARCHAR2,
                                       C_OT_INGRE_CABECERA       out ref_cursor,
                                       C_OT_INGRE_DETALLE        out ref_cursor);  
    
    PROCEDURE P_LISTADO_OTROS_EGRESOS (PN_CODIGO_EMPRESA         IN NUMBER,
                                       PN_CODIGO_AGENCIA         IN NUMBER,
                                       PN_CODIGO_SUCURSAL        IN NUMBER,
                                       PV_TIPO_DOCUMENTO         IN VARCHAR2,
                                       PV_CODIGO_DOCUMENTO       IN VARCHAR2,
                                       C_OT_EGRE_CABECERA       out ref_cursor,
                                       C_OT_EGRE_DETALLE        out ref_cursor);  

    PROCEDURE P_OBTIENE_DOCS_OTROS_ING(Pv_Filtro_Codigo_doc     in varchar2,
                                       C_DOCS_OTROS_ING         out ref_cursor);

    PROCEDURE P_OBTIENE_DOCS_OTROS_EGR(Pv_Filtro_Codigo_doc     in varchar2,
                                       C_DOCS_OTROS_EGR         out ref_cursor);
                                       
PROCEDURE P_ELIMINA_COMPRA (PN_CCOM_DOCUMENTO                  in number,
                            PN_CODIGO_USUARIO                  IN NUMBER,
                            PN_CODIGO_SUCURSAL                 in number,
                            PN_CODIGO_AGENCIA                  in number,
                            PN_CODIGO_EMPRESA                  in number,                   
                            Pv_Error                           out varchar2);

    PROCEDURE P_OBTIENE_NRODOCUMENTO      (Pn_codigo_empresa         in NUMBER,
                                         Pn_codigo_sucursal        in number,                                                                       
                                         C_ESTAB_PUNTO_SECUENCIAL  OUT ref_cursor);

    PROCEDURE P_RECUPERA_RET_COMPRA(PN_codigoperiodo                 IN numeric,
                                     PN_codigoempresa                IN numeric,
                                     PN_codigosucursal               IN numeric,
                                     PN_codigoagencia                IN numeric,
                                     PN_codigomoneda                 IN numeric,
                                     PV_NUMERO_COMPRA                IN varchar2,
                                     C_RETENCION                     OUT ref_cursor,
                                     C_RETENCION1                    OUT ref_cursor,
                                     PV_ERROR                      OUT VARCHAR2);

    PROCEDURE P_LISTA_COMPROB_CONTA (PN_PERIODO                      IN numeric,
                                     PN_codigoempresa                IN numeric,
                                     PV_COD_PROVEEDOR                IN VARCHAR2,
                                     PV_NUMERO_COMPRA                IN varchar2,
                                     C_COMPROBANTES                  OUT ref_cursor,
                                     PV_ERROR                        OUT VARCHAR2);

    PROCEDURE P_LISTA_FORMAS_PAGO (C_FORMAS_PAGO                   OUT ref_cursor,
                                     PV_ERROR                        OUT VARCHAR2);
                                     
    PROCEDURE P_ROTEF(Pd_FechaIni date ,
                      Pd_FechaFin date);
    ------------------------------------------------------------------------------------------
    ------------------------------------------------------------------------------------------                 
    PROCEDURE P_ELIMINAR_DETALLE_COMPRA(pn_codigo_empresa     IN VARCHAR2,
                                     pn_codigo_sucursal     IN NUMBER,
                                     pv_ccom_documento      IN VARCHAR2,
                                     pv_tipo_item           IN VARCHAR2,
                                     pn_numero_linea        IN NUMBER, 
                                     pv_mensaje             OUT VARCHAR,
                                     pv_error               OUT VARCHAR2);
    
    --======================================================================
    --======================================================================
    PROCEDURE P_CONSULTA_PAGO(pn_codigo_empresa     IN VARCHAR2,
                              PV_FILTRO             IN VARCHAR2, --'C','F','P'
                              PV_PROV_CODIGO        IN VARCHAR2,
                              PN_NUMERO_COMPRA      IN NUMBER, 
                              PD_FECHA_INICIAL      IN DATE, 
                              PD_FECHA_FINAL        IN DATE,
                              pn_numero_pago        IN NUMBER,
                              C_PAGOS_FACTURAS      out ref_cursor,
                              pv_error              OUT VARCHAR2);
                              
    ------------------------------------------------------------------------------------
    ------------------------------------------------------------------------------------
    PROCEDURE P_LISTA_ASIENTOS_CONTABLES (pn_numero_pago            in number,
                                          C_LISTA                   OUT ref_cursor,
                                          PV_ERROR                  OUT VARCHAR2);
    ------------------------------------------------------------------------------------
    PROCEDURE P_RECUPERA_DATOS_PAGOS (pn_numero_pago            in number,
                                      C_FACTURAS_PAGA           OUT ref_cursor,
                                      C_ASIENTOS_CONTA          OUT ref_cursor,
                                      C_FORMA_PAGOS             OUT ref_cursor, 
                                      PV_ERROR                  OUT VARCHAR2);
    ------------------------------------------------------------------------------------                                  
    PROCEDURE P_ANULA_PAGOS (pn_numero_pago            in number,
                             pn_codigo_usuario         in number,
                             PV_ERROR                  OUT VARCHAR2);
    ------------------------------------------------------------------------------------                         
    PROCEDURE P_KARDEX_PROVEEDOR (PV_PROV_CODIGO        IN VARCHAR2,
                                  PD_FECHA_INICIAL      IN DATE,
                                  PD_FECHA_FINAL        IN DATE,
                                  PN_CODIGO_USUARIO     IN NUMBER,     
                                  PN_CODIGO_EMPRESA     IN NUMBER,   
                                  PV_PENDIENTES         IN VARCHAR, --S/N                                  
                                  C_KARDEX_CAB          OUT ref_cursor,
                                  C_KARDEX_DET          OUT ref_cursor,
                                  PV_ERROR              OUT VARCHAR2);      

    PROCEDURE P_LISTA_CUENTAS (PV_NUMERO_ID         IN VARCHAR2,
                               C_CUENTAS            OUT ref_cursor,
                               PV_ERROR             OUT VARCHAR2);  
                              
                              
   --===========================================================================
  	--=========================================================================== 
	PROCEDURE P_INGRESOS_OTROS_ING_ENG_CAB_PREMIOS (PN_CODIGO_EMPRESA IN  NUMBER,
                                        PN_CODIGO_SUCURSAL      IN  NUMBER,
                                        PN_CODIGO_AGENCIA       IN  NUMBER,
                                        PN_CODIGO_USUARIO       IN  NUMBER,
                                        PV_CODIGO_DOCUMENTO     IN OUT VARCHAR2,
                                        PV_DESCRIPCION          IN  VARCHAR2,
                                        PV_TIPO_DOCUMENTO       IN  VARCHAR2,
                                        PV_FECHA                IN  DATE,
                                        PN_CODIGO_BODEGA        IN  NUMBER,
                                        PN_VALOR_IVA            IN  NUMBER,
                                        PN_VALOR_SIN_IVA        IN  NUMBER,
                                        PN_PORC_IVA             IN  NUMBER,
                                        PN_COSTO_IVA            IN  NUMBER,
                                        PV_MOTIVO               IN  VARCHAR2,
                                        PV_ESTADO               IN  VARCHAR2,
                                        PN_TOTAL_INGRESO        IN  NUMBER,
                                        PV_CCOM_DOCUMENTO       IN VARCHAR2,
                                        PV_TIPO                 IN  VARCHAR2,
                                        PN_CODIGO_SUC_LOGEO     IN NUMBER,
                                        PV_CODIGO_MAQUINA       IN VARCHAR2,
                                        PV_ERROR                OUT VARCHAR2);
                                       
--=========================================================================== 
--===========================================================================                                     
     PROCEDURE P_INGRESOS_OTROS_ING_ENG_DET_PREMIOS (
                                        PN_CODIGO_EMPRESA    IN NUMBER,
                                        PN_CODIGO_SUCURSAL   IN NUMBER,
                                        PN_CODIGO_AGENCIA    IN NUMBER,
                                        PN_CODIGO_USUARIO    IN NUMBER,
                                        PV_CODIGO_DOCUMENTO  IN VARCHAR2,
                                        PN_CODIGO_BODEGA     IN NUMBER,
                                        PV_CODIGO_PRODUCTO   IN VARCHAR2,
                                        PN_CANTIDAD          IN NUMBER,
                                        PV_IVA               IN VARCHAR2,
                                        PN_COSTO             IN NUMBER,
                                        PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                        PN_TOTAL_REGISTRO    IN NUMBER,
                                        PV_CUE_CODIGO        IN VARCHAR2,
                                        PD_FECHA             IN DATE,
                                        PV_ESTADO            IN VARCHAR2,
                                        PV_TIPO              IN  VARCHAR2,
                                        PV_ERROR             OUT VARCHAR2
                                        );

  --=================================================================
  --=================================================================
  PROCEDURE P_LISTA_TIPO_IVA (C_DATOS            OUT ref_cursor,
                              PV_ERROR             OUT VARCHAR2);
                              
end PK_COMPRAS;
/
create or replace package body PK_COMPRAS IS

--JCH
procedure p_pais(C_OBTIENE_PAIS out ref_cursor)
  IS
  BEGIN     
          OPEN C_OBTIENE_PAIS FOR
            SELECT * from COMP_PAISES;        
  END p_pais;


PROCEDURE P_OBTIENE_TIPO_DOCUMENTOS(  Pn_codigo_empresa in NUMBER,
                    Pn_codigo_agencia in NUMBER,
                    Pn_codigo_sucursal in NUMBER,                                
                    C_OBTIENE_TIPO_DOC out ref_cursor)
  IS
  BEGIN     
          OPEN C_OBTIENE_TIPO_DOC FOR
            SELECT * from COMP_TIPO_DOCUMENTOS where (Pn_codigo_agencia=codigo_agencia
            and Pn_codigo_empresa=codigo_empresa and Pn_codigo_sucursal=codigo_sucursal);        
    
  END P_OBTIENE_TIPO_DOCUMENTOS;
  
  --===================================================================================
  
PROCEDURE P_OBTIENE_PROVEEDORES(Pn_codigo_empresa in NUMBER,                
                                 C_OBTIENE_PROVEEDOR out ref_cursor)
  IS
  BEGIN     
          OPEN C_OBTIENE_PROVEEDOR FOR
                select codigo_empresa, codigo_agencia, codigo_sucursal, codigo_usuario, prov_codigo, 
               -- PROV_NOMBRES_RAZON_SOC || ' (' || PROV_CODIGO || ')' PROV_NOMBRES_RAZON_SOC,
                PROV_NOMBRES_RAZON_SOC PROV_NOMBRES_RAZON_SOC,
                prov_representante, 
                prov_codigo_direccion, prov_calle_principal, prov_telefonos, codigo_identifica, prov_numero_identifica, prov_mail, prov_dirweb, 
                prov_fecha_ingreso, prov_cont_esp, prov_numero_casa, prov_calle_secundaria, prov_retiene_iva, prov_tiene_rise, num_autoriza_fac
                from comp_proveedores
                order by prov_nombres_razon_soc;
  END P_OBTIENE_PROVEEDORES;

PROCEDURE P_OBTIENE_PROVEEDORESCODNOM(Pn_codigo_empresa in NUMBER,pn_codigo in VARCHAR2,pn_razonsocia in VARCHAR2,
                                                 C_OBTIENE_PROVEEDOR out ref_cursor)
  IS
  BEGIN     
        IF LENGTH(pn_codigo)=0 THEN
          OPEN C_OBTIENE_PROVEEDOR FOR
            SELECT * from COMP_PROVEEDORES WHERE (Pn_codigo_empresa=codigo_empresa and prov_codigo=pn_codigo);   
        else
          OPEN C_OBTIENE_PROVEEDOR FOR
            SELECT * from COMP_PROVEEDORES WHERE (Pn_codigo_empresa=codigo_empresa and PROV_NOMBRES_RAZON_SOC like pn_razonsocia||'%');           
        end if;     
            
    
  END P_OBTIENE_PROVEEDORESCODNOM;
  
  --===================================================================================
  
  PROCEDURE P_OBTIENE_COMPROBANTES(C_OBTIENE_COMPROBANTES out ref_cursor)
  IS
  BEGIN     
          OPEN C_OBTIENE_COMPROBANTES FOR
            SELECT * from COMP_TIPOS_COMPROBANTES;            
    
  END P_OBTIENE_COMPROBANTES;
  
   --===================================================================================
  
  PROCEDURE P_OBTIENE_SUSTENTO_TRIBUTARIO(C_OBTIENE_SUSTENTO_TRIBUTARIO out ref_cursor)
  IS
  BEGIN     
          OPEN C_OBTIENE_SUSTENTO_TRIBUTARIO FOR
            SELECT * from comp_sustento_tribut;            
    
  END P_OBTIENE_SUSTENTO_TRIBUTARIO;
  
   --===================================================================================
  
  PROCEDURE P_OBTIENE_BODEGAS(Pn_codigo_empresa in NUMBER,
                               Pn_codigo_agencia in NUMBER,
                              Pn_codigo_sucursal in NUMBER,
                              C_OBTIENE_BODEGAS out ref_cursor)
  IS
  BEGIN     
          OPEN C_OBTIENE_BODEGAS FOR
            SELECT * from comp_bodegas WHERE (Pn_codigo_agencia=codigo_agencia
            and Pn_codigo_empresa=codigo_empresa and Pn_codigo_sucursal=codigo_sucursal);            
    
  END P_OBTIENE_BODEGAS;
  
  --===================================================================================
  
  PROCEDURE P_OBTIENE_PARAMETRO(Pn_codigo_empresa in NUMBER,
                                 P_Par_Codigo in VARCHAR2,
                                 C_OBTIENE_PARAMETRO out ref_cursor)
  IS
  BEGIN     
          OPEN C_OBTIENE_PARAMETRO FOR
            SELECT * from comp_parametros WHERE Pn_codigo_empresa = codigo_empresa 
        AND P_Par_Codigo LIKE Par_Codigo;            
    
  END P_OBTIENE_PARAMETRO;
  
  --===============================================================================
  --===============================================================================
  PROCEDURE P_INGRESO_COMPRAS_CABECERA(PN_CODIGO_EMPRESA     in NUMBER,
                                        PN_CODIGO_AGENCIA                 in NUMBER,
                                        PN_CODIGO_SUCURSAL                in NUMBER,
                                        PN_CODIGO_USUARIO                 in NUMBER,                  
                                        PN_BOD_CODIGO                     in NUMBER,
                                        P_PROV_CODIGO                     in VARCHAR2,
                                        P_AUTORIZACION_SRI                IN VARCHAR2,
                                        P_CCOM_NUM_FAC_ESTABL             in VARCHAR2,
                                        P_CCOM_NUM_FAC_PUNTOEMIT          in VARCHAR2,
                                        P_CCOM_NUM_FAC_SECUENCIA          in VARCHAR2,
                                        P_TIPO_DOC_CODIGO                 in VARCHAR2,
                                        P_CODIGO_SUSTENTO                 in VARCHAR2,
                                        PN_CCOM_AFECTA_INVENTARIO         in NUMBER,
                                        PN_CCOM_SUBTOT_IVA                in NUMBER,
                                        PN_CCOM_SUBTOT_SIN_IVA            in NUMBER,
                                        PN_CCOM_PORC_IVA                  in NUMBER,
                                        PN_CCOM_VALOR_IVA                 in NUMBER,
                                        PN_CCOM_PORC_TRANS                in NUMBER,
                                        PN_CCOM_VALOR_TRANS               in NUMBER,
                                        PN_CCOM_DESCGEN_IVA_POR           in NUMBER,
                                        PN_CCOM_DESCGEN_IVA_VAL           in NUMBER,
                                        PN_CCOM_DESCGEN_S_IVA_POR         in NUMBER,
                                        PN_CCOM_DESCGEN_S_IVA_VAL         in NUMBER,
                                        PN_CCOM_TOTAL                     in NUMBER,
                                        PN_CCOM_RETIVA                    in NUMBER,
                                        PN_CCOM_RETFUE                    in NUMBER,
                                        P_CCOM_FECHA_EMISION              in DATE,
                                        P_CCOM_FECHA_REGISTRO             in DATE,
                                        PN_CCOM_TRANS_IVA                 in NUMBER,
                                        P_CCOM_NUM_AUTORI_SRI_FACT        in VARCHAR2,
                                        P_CCOM_FECHACADUCAFACTURA         in VARCHAR2,
                                        PN_CCOM_BASEIMPONIBLEICE          in NUMBER,
                                        PN_COD_PORCENTAJE_ICE             in NUMBER,
                                        PN_CCOM_PORCENTAJEICE             in NUMBER,
                                        PN_CCOM_VALORICE                  in NUMBER,
                                        P_CODIGO_TIPO_COMPROB             in VARCHAR2,
                                        PN_CCOM_SALDO_COMPRA              in NUMBER,
                                        PV_CCOM_PAGOLOCEXT                in VARCHAR2,
                                        PV_CCOM_PAISEFECPAGO              in VARCHAR2,
                                        PV_CCOM_APLICCONVDOBTRIB          in VARCHAR2,
                                        PV_CCOM_PAGEXTSUJRETNORLEG        in VARCHAR2,
                                        P_CCOM_DOCUMENTO                  in out VARCHAR2,
                                        PV_CODIGO_FORMA_PAGO              in varchar2,
                                        PV_CCOM_DOCUMENTO_NOTA_CRED       IN VARCHAR2,
                                        PN_CCOM_SUBTOT_EXCENTO_IVA        in NUMBER,
                                        PV_ERROR                          out VARCHAR2)
  
IS
            c_c                    number:=0;
            lv_numero_pago         varchar2(20):=null;
            lv_factura_compra      varchar2(40):=null;
            ln_conta               number:=0;
            ln_retiva               number:=0;
            ln_retfte               number:=0;
            ln_exite_compra        number:=0;
            ln_ccom_documento      number:=0;

BEGIN
     --Valida permisos
     p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                'M2_ING_PRODU', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;
     --fin validacion permisos
       
     --Verificamos que la compra no se encuentre contabilizada
     select count(*)
     into ln_conta 
     from con_cabecera_comprobantes
     where com_notran= P_CCOM_DOCUMENTO;
     
     if ln_conta > 0 then
       PV_ERROR:='No se puede guardar la compra por que se encuentra contabilizada.';
       return;
     end if;
     --
     
    if length(trim(P_CCOM_DOCUMENTO))=0 or P_CCOM_DOCUMENTO is null then -- si es compra nueva
          --==Validamos si existe la compra
          select count(*)
          into ln_exite_compra 
          from comp_cabecera_compras
          where  PROV_CODIGO = P_PROV_CODIGO
          and CODIGO_EMPRESA = PN_CODIGO_EMPRESA 
          and CCOM_NUM_FAC_ESTABL = P_CCOM_NUM_FAC_ESTABL 
          and CCOM_NUM_FAC_PUNTOEMITE = P_CCOM_NUM_FAC_PUNTOEMIT 
          and CCOM_NUM_FAC_SECUENCIA = P_CCOM_NUM_FAC_SECUENCIA
          and CCOM_ESTADO = 'I' 
          and CODIGO_USUARIO = PN_CODIGO_USUARIO;
          
          if ln_exite_compra > 0 then
            PV_ERROR:='La compra que desea ingrear ya se encuentra registrada.';
            return;
          end if;
          --==fin validacion
          
          
          SELECT NVL(max(to_number(CCOM_DOCUMENTO)),0)+1 
          into c_c FROM COMP_CABECERA_COMPRAS 
          where CODIGO_EMPRESA=PN_CODIGO_EMPRESA;
          
          P_CCOM_DOCUMENTO:=to_char(c_c); 
          
          IF P_CODIGO_TIPO_COMPROB<>'4' THEN  --4 es el tipo nota de credito.
                Begin
                  SELECT TIPO_DOC_ABREVIADO||tipo_doc_numera
                  into lv_numero_pago
                  FROM COMP_TIPO_DOCUMENTOS 
                  WHERE TIPO_DOC_CODIGO=15
                  AND CODIGO_EMPRESA=1; 
                exception when others then
                  PV_ERROR:='No existe codigo 15 en tabla comp_tipo_documentos para generar el pago a proveedores..';
                  return;
                end;

                --actualiza la secuencia del pago
                Begin
                  UPDATE COMP_TIPO_DOCUMENTOS
                  SET tipo_doc_numera=NVL(tipo_doc_numera,0)+1
                  WHERE TIPO_DOC_CODIGO=15
                  AND CODIGO_EMPRESA=1; 
                exception when others then
                  PV_ERROR:='No Se puede actualizar la secuencia de COMP_TIPO_DOCUMENTOS con codigo 15 ..' || sqlerrm;
                  return;
                end;
          END IF; --P_CODIGO_TIPO_COMPROB<>'4'
          
    else --modifica
            --Actualiza el numero de factura en caso que se haya modificado.   
            lv_factura_compra:=P_CCOM_NUM_FAC_ESTABL || '-' || P_CCOM_NUM_FAC_PUNTOEMIT || '-' || P_CCOM_NUM_FAC_SECUENCIA;
 
            UPDATE COMP_ACTIVOS_PRODUCTOS 
            SET CI_FACTURA=lv_factura_compra,
            pro_codigo=P_PROV_CODIGO
            where ccom_documento=P_CCOM_DOCUMENTO;
            
            UPDATE COMP_DETALLE_GASTOS 
            SET CI_FACTURA=lv_factura_compra,
            pro_codigo=P_PROV_CODIGO
            where ccom_documento=P_CCOM_DOCUMENTO;            
            
            UPDATE COMP_CABECERA_OTROS_INGRESOS 
            SET CI_FACTURA=lv_factura_compra
            where ccom_documento=P_CCOM_DOCUMENTO;                         

            BEGIN
              DELETE COMP_DETALLE_COMPRAS where
              ccom_documento=P_CCOM_DOCUMENTO
              and CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL
              and CODIGO_AGENCIA=PN_CODIGO_AGENCIA
              and CODIGO_EMPRESA=PN_CODIGO_EMPRESA;
            EXCEPTION WHEN OTHERS THEN
              PV_ERROR:= 'Error al momento de eliminar detalle de COMPRAS ' || sqlerrm;  
              return;
            END;

            delete from COMP_CABECERA_COMPRAS
            where ccom_documento=P_CCOM_DOCUMENTO;
            
            c_c:=P_CCOM_DOCUMENTO;

            IF P_CODIGO_TIPO_COMPROB<>'4' THEN  --4 es el tipo nota de credito.
                select PCOM_DOCUMENTO 
                INTO lv_numero_pago
                from comp_cabecera_pagos_compras
                where ccom_documento=P_CCOM_DOCUMENTO
                and CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL
                and CODIGO_AGENCIA=PN_CODIGO_AGENCIA
                and CODIGO_EMPRESA=PN_CODIGO_EMPRESA;

                --borramos el registo 
                delete from 
                comp_cabecera_pagos_compras
                where  
                ccom_documento=P_CCOM_DOCUMENTO
                and CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL
                and CODIGO_AGENCIA=PN_CODIGO_AGENCIA
                and CODIGO_EMPRESA=PN_CODIGO_EMPRESA;

                FOR C IN (                    
                        select NVL( ( round((dr.ret_base*dr.ret_porcentaje)/100,2)) ,0) retfte
                        from con_detalle_retenciones dr , con_cabecera_retenciones cr
                        where dr.ret_numero =  cr.ret_numero and cr.ccom_documento = P_CCOM_DOCUMENTO
                        AND cr.ret_estado<>'A'  and dr.ret_tipo = 'RF' and dr.per_codigo = cr.per_codigo                  
                         )
                 LOOP
                   ln_retfte := c.retfte + ln_retfte;
                 END LOOP;
                 
                 FOR C IN (                    
                        select NVL( ( round((dr.ret_base*dr.ret_porcentaje)/100,2)) ,0) retiva
                        from con_detalle_retenciones dr , con_cabecera_retenciones cr
                        where dr.ret_numero =  cr.ret_numero and cr.ccom_documento = P_CCOM_DOCUMENTO
                        AND cr.ret_estado<>'A'  and dr.ret_tipo = 'RI' and dr.per_codigo = cr.per_codigo                 
                         )
                 LOOP
                   ln_retiva := c.retiva + ln_retiva;
                 END LOOP;
            END IF; --4 es el tipo nota de credito.
    end if;      
    
    INSERT INTO COMP_CABECERA_COMPRAS (
           CODIGO_EMPRESA,CODIGO_AGENCIA,CODIGO_SUCURSAL,CODIGO_USUARIO,CCOM_DOCUMENTO,BOD_CODIGO,PROV_CODIGO,CCOM_NUM_FAC_ESTABL,
           CCOM_NUM_FAC_PUNTOEMITE,CCOM_NUM_FAC_SECUENCIA,TIPO_DOC_CODIGO,CODIGO_SUSTENTO,CCOM_AFECTA_INVENTARIO,CCOM_SUBTOT_IVA,
           CCOM_SUBTOT_SIN_IVA,CCOM_PORC_IVA,CCOM_VALOR_IVA,CCOM_PORC_TRANS,CCOM_VALOR_TRANS,CCOM_DESCGEN_IVA_POR,CCOM_DESCGEN_IVA_VAL,
           CCOM_DESCGEN_SIN_IVA_POR,CCOM_DESCGEN_SIN_IVA_VAL,CCOM_TOTAL,CCOM_RETIVA,CCOM_RETFUE,CCOM_FECHA_EMISION,CCOM_FECHA_REGISTRO,
           CCOM_FECHA_SISTEMA,CCOM_TRANS_IVA,CCOM_ESTADO,CCOM_DESGLOSA_IVA,CCOM_NUM_AUTORIZA_SRI_FACT,CCOM_FECHACADUCAFACTURA,
           CCOM_BASEIMPONIBLEICE,COD_PORCENTAJE_ICE,CCOM_PORCENTAJEICE,CCOM_VALORICE,CODIGO_TIPO_COMPROBANTE,CCOM_DERECHO_DEVOL_IVA,
           CONT_NUMERO,CCOM_TIPO_RETENCION_IVA,CCOM_FORMAPAGO,CCOM_SALDO_COMPRA,COM_NUMERO,CCOM_VALOR_SERVICIOS,CCOM_PORC_SERVICIOS,
           CCOM_VALORBIENES,CCOM_VALORSERVICIOS,CCOM_VALORACTIVOSFIJOS,CCOM_VALORREEMBOLSO,CCOM_VALORCOMPRASDOC,CCOM_VALORBIENES_SIN_IVA,
           CCOM_VALORSERVICIOS_SIN_IVA,CCOM_VALORACTIVOSFIJOS_SIN_IVA,CCOM_VALORREEMBOLSO_SIN_IVA,CCOM_VALORCOMPRASDOC_SIN_IVA,
           RET_VALOR_IVA,RET_VALOR_FUENTE,CCOM_RISE,CCOM_PAGOLOCEXT,CCOM_PAISEFECPAGO,CCOM_APLICCONVDOBTRIB,CCOM_PAGEXTSUJRETNORLEG, CCOM_SUBTOT_EXCENTO_IVA
    )
          
    VALUES(
          PN_CODIGO_EMPRESA,PN_CODIGO_AGENCIA,PN_CODIGO_SUCURSAL,PN_CODIGO_USUARIO,to_char(c_c),PN_BOD_CODIGO,P_PROV_CODIGO,P_CCOM_NUM_FAC_ESTABL,
          P_CCOM_NUM_FAC_PUNTOEMIT,P_CCOM_NUM_FAC_SECUENCIA,P_TIPO_DOC_CODIGO,P_CODIGO_SUSTENTO,PN_CCOM_AFECTA_INVENTARIO,PN_CCOM_SUBTOT_IVA,
          PN_CCOM_SUBTOT_SIN_IVA,PN_CCOM_PORC_IVA,PN_CCOM_VALOR_IVA,PN_CCOM_PORC_TRANS,PN_CCOM_VALOR_TRANS,PN_CCOM_DESCGEN_IVA_POR,PN_CCOM_DESCGEN_IVA_VAL,
          PN_CCOM_DESCGEN_S_IVA_POR,PN_CCOM_DESCGEN_S_IVA_VAL,PN_CCOM_TOTAL,
          ln_retiva,ln_retfte,P_CCOM_FECHA_EMISION,P_CCOM_FECHA_REGISTRO,
          current_date,PN_CCOM_TRANS_IVA,'I',
          0,P_CCOM_NUM_AUTORI_SRI_FACT,P_CCOM_FECHACADUCAFACTURA,
          PN_CCOM_BASEIMPONIBLEICE,PN_COD_PORCENTAJE_ICE,PN_CCOM_PORCENTAJEICE,PN_CCOM_VALORICE,P_CODIGO_TIPO_COMPROB,'N',
          '.','S','',PN_CCOM_SALDO_COMPRA,'',0,0,
          0,0,0,0,0,0,
          0,0,0,0,
          ln_retiva,ln_retfte,'N',PV_CCOM_PAGOLOCEXT,PV_CCOM_PAISEFECPAGO,PV_CCOM_APLICCONVDOBTRIB,PV_CCOM_PAGEXTSUJRETNORLEG, PN_CCOM_SUBTOT_EXCENTO_IVA);
                  
                           
          IF P_CODIGO_TIPO_COMPROB<>'4' THEN  --4 es el tipo nota de credito.
                begin            
                  INSERT INTO comp_cabecera_pagos_compras VALUES ( PN_CODIGO_EMPRESA,
                               PN_CODIGO_AGENCIA,
                               PN_CODIGO_SUCURSAL,
                               P_TIPO_DOC_CODIGO,  --codigo del documento de compra
                               to_char(c_c), --numero de documento de compra
                               15, --codigo del tipo de documento de pagos
                               lv_numero_pago, --numero de pago
                               PN_CCOM_TOTAL, --VALOR TOTAL DEL PAGO
                               0,--VALOR EN EFECTIVO
                               PN_CCOM_TOTAL, --VALOR EN CHEQUE
                               0,--VALOR DEL PAGO CON TARJETA
                               0);--VALOR DEL CREDITO PERSONAL
                exception when others then
                  PV_ERROR:='No se puede grabar en comp_cabecera_pagos..compra Nro:' || to_char(c_c) || ' Err:'||SQLERRM;
                  return;
                end;

                --EN CASO DE QUE EL VALOR DE LA COMPRA SEA MAYOR A 1000
                if round(PN_CCOM_SUBTOT_IVA+PN_CCOM_SUBTOT_SIN_IVA,2)>1000 then
                  INSERT INTO COMP_FORMAS_PAGO_COMPRAS VALUES
                  (PN_CODIGO_EMPRESA,
                  to_char(c_c), --numero de documento de compra
                  PV_CODIGO_FORMA_PAGO); 
                end if;          
          ELSE
                --NOTA DE CREDITO
                NULL;
                --P_GRABA_REVERSO_NOTA_CREDITO;
          END IF;   

          UPDATE COMP_PROVEEDORES SET NUM_AUTORIZA_FAC=P_AUTORIZACION_SRI 
          WHERE CODIGO_EMPRESA=PN_CODIGO_EMPRESA AND PROV_CODIGO=P_PROV_CODIGO;

  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:=sqlerrm;
  END P_INGRESO_COMPRAS_CABECERA;

  --=============================================================================
  --=============================================================================
  PROCEDURE P_INGRESO_COMPRAS_DETALLE(PN_CODIGO_EMPRESA              in NUMBER,
                                      PN_CODIGO_AGENCIA                 in NUMBER,
                                      PN_CODIGO_SUCURSAL                in NUMBER,
                                      PN_CCOM_DOCUMENTO                 in NUMBER,
                                      PN_BOD_CODIGO                     in NUMBER,
                                      PN_DCOM_IVA                       in NUMBER,
                                      PN_DCOM_COSTO_UNI                 in NUMBER,
                                      PV_TIPO_ITEM                      in VARCHAR2,
                                      PV_DCOM_RET                       in VARCHAR2,
                                      PN_NUM_LINEA                      in NUMBER,
                                      PN_DCOM_INC_IVA_GAS_COMP          in NUMBER,
                                      PV_DCOM_GAS_ACT                   in VARCHAR2,
                                      PV_EXCENTO_IVA                    in VARCHAR2,
                                      PN_VALOR_EXCENTO_IVA              in NUMBER,
                                      PV_CODIGO_TIPO_IVA                in VARCHAR2,
                                      PV_ERROR                          out VARCHAR2)
  is
  begin
    insert into COMP_DETALLE_COMPRAS
    (CODIGO_EMPRESA,
     CODIGO_AGENCIA,
     CODIGO_SUCURSAL,
     CCOM_DOCUMENTO,
     BOD_CODIGO,
     DCOM_IVA,DCOM_COSTO_UNI,
     TIPO_ITEM,
     DCOM_RET,
     NUM_LINEA,
     DCOM_INC_IVA_GAS_COMP,
     DCOM_GAS_ACT,
     EXCENTO_IVA,
     VALOR_EXCENTO_IVA,
     CODIGO_TIPO_IVA)
     values(PN_CODIGO_EMPRESA,
            PN_CODIGO_AGENCIA,
            PN_CODIGO_SUCURSAL,
            PN_CCOM_DOCUMENTO,
            PN_BOD_CODIGO,
            PN_DCOM_IVA,
            PN_DCOM_COSTO_UNI,
            PV_TIPO_ITEM,
            PV_DCOM_RET,
            PN_NUM_LINEA,
            PN_DCOM_INC_IVA_GAS_COMP,
            PV_DCOM_GAS_ACT,
            PV_EXCENTO_IVA,
            PN_VALOR_EXCENTO_IVA,
            PV_CODIGO_TIPO_IVA
            );
    PV_ERROR:='';
EXCEPTION WHEN OTHERS THEN
        PV_ERROR:= 'Error en el detalle de la compra: ' || sqlerrm;                                    
  end;
--==========================================================================

PROCEDURE P_OBTIENE_CON_PARAMETROS(Pn_codigo_empresa in NUMBER,                  
                  Pn_codigo_sucursal in NUMBER,
                  P_per_codigo in VARCHAR2,
                  P_par_modulo in VARCHAR2,
                  C_OBTIENE_CON_PARAMETROS out ref_cursor)
  IS
  BEGIN     
          OPEN C_OBTIENE_CON_PARAMETROS FOR
            SELECT * from CON_PARAMETROS WHERE (Pn_codigo_empresa=codigo_empresa 
      and Pn_codigo_sucursal=codigo_sucursal and P_per_codigo like per_codigo and P_par_modulo like par_modulo);        
    
  END P_OBTIENE_CON_PARAMETROS;
  
  --===================================================================================
  --===================================================================================
  PROCEDURE P_LISTADO_COMPRAS(PN_CODIGO_EMPRESA     in NUMBER,
                              PN_CODIGO_AGENCIA                 in NUMBER,
                              PN_CODIGO_SUCURSAL                in NUMBER,
                              PV_CODIGO_PROVEDOR                IN NUMBER,
                              PV_FECHA_INICIO                   IN DATE,
                              PV_FECHA_FINAL                    IN DATE,
                              PV_NUMERO_COM                     IN VARCHAR2,
                              PV_OPCION                         IN VARCHAR2,
                              C_FACTURAS_CABECERA               out ref_cursor,
                              C_FACTURAS_DETALLE               out ref_cursor)
   is
     lv_tipo_factura    varchar2(1):=null;
   begin
        IF PV_NUMERO_COM is null or LENGTH(trim(PV_NUMERO_COM))=0 THEN
            IF PV_OPCION='P' THEN
                OPEN C_FACTURAS_CABECERA FOR
                    select CC.CCOM_DOCUMENTO,cc.CCOM_NUM_FAC_ESTABL||' '||cc.CCOM_NUM_FAC_PUNTOEMITE||' '||cc.CCOM_NUM_FAC_SECUENCIA factura,
                    CC.CCOM_FECHA_REGISTRO,CC.CCOM_TOTAL
                    from COMP_CABECERA_COMPRAS cc
                    where CC.CODIGO_EMPRESA=PN_CODIGO_EMPRESA and CC.CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL and 
                    CC.CODIGO_AGENCIA=PN_CODIGO_AGENCIA AND CC.PROV_CODIGO=PV_CODIGO_PROVEDOR 
                    --AND CCOM_FECHA_REGISTRO BETWEEN PV_FECHA_INICIO AND PV_FECHA_FINAL
                    ORDER BY CCOM_FECHA_REGISTRO,CCOM_DOCUMENTO;
            ELSE
                OPEN C_FACTURAS_CABECERA FOR
                    select CC.CCOM_DOCUMENTO,cc.CCOM_NUM_FAC_ESTABL||' '||cc.CCOM_NUM_FAC_PUNTOEMITE||' '||cc.CCOM_NUM_FAC_SECUENCIA factura,
                    CC.CCOM_FECHA_REGISTRO,CC.CCOM_TOTAL
                    from COMP_CABECERA_COMPRAS cc
                    where CC.CODIGO_EMPRESA=PN_CODIGO_EMPRESA and CC.CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL and 
                    CC.CODIGO_AGENCIA=PN_CODIGO_AGENCIA AND CCOM_FECHA_REGISTRO BETWEEN PV_FECHA_INICIO AND PV_FECHA_FINAL
                    ORDER BY CCOM_FECHA_REGISTRO,CCOM_DOCUMENTO;
            END IF;            
            OPEN C_FACTURAS_DETALLE FOR SELECT 'A' AA FROM DUAL;
         ELSE
           begin
            select tipo_factura
            into lv_tipo_factura
            from recfact_recepcion_facturas
            where numero_compra=PV_NUMERO_COM;
          exception when others then
            lv_tipo_factura:='E';
          end;
            OPEN C_FACTURAS_CABECERA FOR
              select cc.*, lv_tipo_factura tipo_factura
              from COMP_CABECERA_COMPRAS cc
              where CC.CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
              and CC.CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL 
              and CC.CODIGO_AGENCIA=PN_CODIGO_AGENCIA 
              AND CC.CCOM_DOCUMENTO=PV_NUMERO_COM
              ORDER BY CCOM_FECHA_REGISTRO;
            OPEN C_FACTURAS_DETALLE FOR 
                select NUM_LINEA numero,TIPO_ITEM tipoitem,
                            case TIPO_ITEM 
                                when '1' then 'Activos'
                                when '2' then 'Suministros'
                                when '3' then 'Gastos'
                                when '4' then 'Otros'
                                when '5' then 'Inventario'
                                when '6' then 'Software'
                            end nombreitem,
                            case DCOM_IVA 
                                when 1 then 'S'
                                when 0 then 'N'
                            end iva,
                            case to_number(DCOM_RET) 
                                when 1 then 'S'
                                when 0 then 'N'
                            end ret,DCOM_COSTO_UNI costototal,
                            case DCOM_INC_IVA_GAS_COMP 
                                when 1 then 'S'
                                when 0 then 'N'
                            end ivagasto,
                            DCOM_GAS_ACT detalle,
                            cc.excento_iva,
                            cc.valor_excento_iva
                from COMP_DETALLE_COMPRAS cc 
                where CC.CODIGO_EMPRESA=PN_CODIGO_EMPRESA and CC.CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL and 
                CC.CODIGO_AGENCIA=PN_CODIGO_AGENCIA AND CC.CCOM_DOCUMENTO=PV_NUMERO_COM
                ORDER BY NUM_LINEA;
                
         END IF;
    end;
    
  PROCEDURE P_LISTADO_GASTOS(PN_CODIGO_EMPRESA     in NUMBER,
                             PV_CODIGO_PROVEDOR    IN VARCHAR2,
                             NUM_FACTURA           IN VARCHAR2,
                             PN_NUM_LINEA_COMP     IN NUMBER,
                             TIPO                  IN VARCHAR2,
                             PV_CCOM_DOCUMENTO     IN VARCHAR2,
                             C_GASTOS              out ref_cursor)
  is
  begin
    OPEN C_GASTOS FOR
        SELECT TO_CHAR(CODIGO_SUCURSAL) codigosucursal,
              (SELECT S.DESCRIPCION 
               FROM SIFV_SUCURSALES S 
               WHERE S.CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
               AND S.CODIGO_SUCURSAL=G.CODIGO_SUCURSAL) sucursal,
               CUE_CODIGO codigocuenta,
              (SELECT CUE_DESCRIPCION 
               FROM CON_PLAN P 
               WHERE P.CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
               AND P.CODIGO_SUCURSAL=G.CODIGO_SUCURSAL 
               AND P.TIP_CUE_CODIGO=3 
               AND P.CUE_CODIGO=G.CUE_CODIGO 
               and per_codigo=to_char(current_date,'yyyy')) cuenta,
               VALORUNI valor,TO_CHAR(NUM_LINEA) linea
        FROM COMP_DETALLE_GASTOS G
        WHERE CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
        AND CI_FACTURA=NUM_FACTURA 
        AND PRO_CODIGO=PV_CODIGO_PROVEDOR 
        AND NUM_LINEA_COMP=PN_NUM_LINEA_COMP
        AND CCOM_DOCUMENTO = PV_CCOM_DOCUMENTO
        AND TIPO_ITEM=TIPO;
  end;                                      
  
  PROCEDURE P_INGRESO_GASTOS(PN_CODIGO_EMPRESA   IN NUMBER,
                              PN_CODIGO_AGENCIA  IN  NUMBER,
                              PN_CODIGO_SUCURSAL IN  NUMBER,
                              PV_CCOM_DOCUMENTO  IN  VARCHAR2,
                              PN_BOD_CODIGO      IN  NUMBER,
                              PV_TIPO_ITEM       IN  VARCHAR2,
                              PV_CI_FACTURA      IN  VARCHAR2,
                              PV_PRO_CODIGO      IN  VARCHAR2,
                              PV_CUE_CODIGO      IN  VARCHAR2,
                              PN_VALORUNI        IN  NUMBER,
                              PN_NUM_LINEA       IN  NUMBER,
                              PN_NUM_LINEA_COMP  IN  NUMBER,
                              PV_DI_IVA          IN VARCHAR2)
    IS
  BEGIN
    IF PN_NUM_LINEA=1 THEN
       DELETE
        FROM COMP_DETALLE_GASTOS
        WHERE CODIGO_EMPRESA=PN_CODIGO_EMPRESA AND CI_FACTURA=PV_CI_FACTURA AND PRO_CODIGO=PV_PRO_CODIGO AND
               NUM_LINEA_COMP=PN_NUM_LINEA_COMP AND TIPO_ITEM=PV_TIPO_ITEM;
    END IF;
    INSERT INTO COMP_DETALLE_GASTOS VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_AGENCIA,PN_CODIGO_SUCURSAL,PV_CCOM_DOCUMENTO,PN_BOD_CODIGO,
                                    PV_TIPO_ITEM,PV_CI_FACTURA,PV_PRO_CODIGO,PV_CUE_CODIGO,PN_VALORUNI,PN_NUM_LINEA,
                                    PN_NUM_LINEA_COMP,PV_DI_IVA);
      update COMP_DETALLE_COMPRAS set DCOM_GAS_ACT='S' 
        where CODIGO_EMPRESA=PN_CODIGO_EMPRESA AND CCOM_DOCUMENTO=PV_CCOM_DOCUMENTO and 
                    NUM_LINEA=PN_NUM_LINEA_COMP;
  END;                              
  
  PROCEDURE P_LISTADO_ACTIVOS(PN_CODIGO_EMPRESA     in NUMBER,
                              PV_CODIGO_PROVEDOR    IN VARCHAR2,
                              NUM_FACTURA           IN VARCHAR2,
                              PN_NUM_LINEA_COMP     IN NUMBER,
                              TIPO                  IN VARCHAR2,
                              PV_CCOM_DOCUMENTO     IN VARCHAR2,
                              C_ACTIVOS             out ref_cursor)
  is
  begin
    OPEN C_ACTIVOS FOR
        SELECT (select ci_documento from act_cabeceraingreso
        where ci_observaciones=g.ccom_documento) num_ing_bod,
        CUE_CODIGO codigocuenta,
        (SELECT CUE_DESCRIPCION FROM CON_PLAN P WHERE P.CODIGO_EMPRESA=g.CODIGO_EMPRESA AND P.CODIGO_SUCURSAL=G.CODIGO_SUCURSAL AND 
        P.TIP_CUE_CODIGO=3 AND P.CUE_CODIGO=G.CUE_CODIGO and per_codigo=to_char(current_date,'yyyy')) cuenta,
        DI_CODIGO SECUENCIAL,CI_DESCRIPCION DESCRIPCION,DI_CANTIDAD CANTIDAD,DI_VALUNI VALOR,'1' E,
        codigo_grupo,
        (select descripcion_grupo 
        from act_grupos_activos
        where codigo_grupo = g.codigo_grupo) descripcion_grupo,g.di_vidautil,g.tipo_vida_util
        FROM COMP_ACTIVOS_PRODUCTOS G
        WHERE CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
        AND CI_FACTURA=NUM_FACTURA 
        AND PRO_CODIGO=PV_CODIGO_PROVEDOR 
        AND NUM_LINEA_COMP=PN_NUM_LINEA_COMP 
        AND CI_TIPO=TIPO
        AND CCOM_DOCUMENTO = PV_CCOM_DOCUMENTO;
  end;                                                 
  
  PROCEDURE P_INGRESO_ACTIVOS(PN_CODIGO_EMPRESA     IN NUMBER,
                                PN_CODIGO_AGENCIA   IN NUMBER,
                                PN_CODIGO_SUCURSAL  IN NUMBER,
                                PV_CCOM_DOCUMENTO   IN VARCHAR2,
                                PN_BOD_CODIGO       IN NUMBER,
                                PV_PROD_CODIGO      IN VARCHAR2,
                                PV_CI_TIPO          IN VARCHAR2,
                                PV_CI_FACTURA       IN VARCHAR2,
                                PV_PRO_CODIGO       IN VARCHAR2,
                                PV_DI_CODIGO        IN VARCHAR2,
                                PV_CI_DESCRIPCION   IN VARCHAR2,
                                PN_DI_CANTIDAD      IN NUMBER,
                                PN_DI_VALUNI        IN NUMBER,
                                PN_DI_VIDAUTIL      IN NUMBER,
                                PN_NUM_LINEA        IN  NUMBER,
                                PN_NUM_LINEA_COMP   IN NUMBER,
                                PN_DI_IVA           IN NUMBER,
                                PV_CUE_CODIGO       IN VARCHAR2,
                                PN_CODIGO_GRUPO     IN NUMBER,
                                PV_TIPO_VIDA_UTIL   IN VARCHAR2,
                                PN_CODIGO_SUBCLA_ACTIVOS    IN VARCHAR2,
                                PV_ERROR            OUT VARCHAR2)
    IS
    PV_COD VARCHAR2(200);
  BEGIN

    IF PN_NUM_LINEA=1 THEN
      begin
       DELETE
       FROM COMP_ACTIVOS_PRODUCTOS
       WHERE CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
       AND CI_FACTURA=PV_CI_FACTURA 
       AND PRO_CODIGO=PV_PRO_CODIGO 
       AND NUM_LINEA_COMP=PN_NUM_LINEA_COMP
       AND CI_TIPO=PV_CI_TIPO
       AND CCOM_DOCUMENTO = PV_CCOM_DOCUMENTO;
      exception when others then
        PV_ERROR:='Error al momento de eliminar el registro...' || sqlerrm;
        return;
      end;
    END IF;

    IF LENGTH(PV_DI_CODIGO)=0 OR PV_DI_CODIGO IS NULL THEN
      begin   
      -- PV_DI_CODIGO GENERAR EL CODIGO LOS TRES ULTIMOS AUTO GENERADO
        SELECT LPAD(MAX(TO_NUMBER(SUBSTR(DI_CODIGO,LENGTH(DI_CODIGO)-2,4)))+1,3,'0') 
        INTO PV_COD
        FROM COMP_ACTIVOS_PRODUCTOS G
        WHERE CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
        AND CI_FACTURA=PV_CI_FACTURA 
        AND PRO_CODIGO=PV_PRO_CODIGO 
        AND NUM_LINEA_COMP=PN_NUM_LINEA_COMP
        AND CCOM_DOCUMENTO = PV_CCOM_DOCUMENTO
        AND CI_TIPO=PV_CI_TIPO;
        
        IF PV_COD IS NULL THEN
            PV_COD:='001';
        END IF;
        
        PV_COD:=PV_CUE_CODIGO||PV_COD;
      exception when others then
        PV_ERROR:='Error al momento de generar le codigo...' || sqlerrm;
        return;
      end;
      
      
      begin
        INSERT INTO COMP_ACTIVOS_PRODUCTOS 
        VALUES(PN_CODIGO_EMPRESA,
               PN_CODIGO_AGENCIA,
               PN_CODIGO_SUCURSAL,
               PV_CCOM_DOCUMENTO,
               PN_BOD_CODIGO,
               PV_PROD_CODIGO,
               PV_CI_TIPO,
               PV_CI_FACTURA,
               PV_PRO_CODIGO,
               PV_CUE_CODIGO,
               PV_COD,
               PV_CI_DESCRIPCION
               ,PN_DI_CANTIDAD,
               PN_DI_VALUNI,
               PN_DI_VIDAUTIL,
               PN_NUM_LINEA_COMP,
               PN_DI_IVA,
               PV_CUE_CODIGO,
               PN_CODIGO_GRUPO,
               PV_TIPO_VIDA_UTIL,
               PN_CODIGO_SUBCLA_ACTIVOS
               );
      exception when others then
        PV_ERROR:='Error al momento de guardar los activos...' || sqlerrm;
        return;
      end;
       
      begin 
        update COMP_DETALLE_COMPRAS 
        set DCOM_GAS_ACT='S' 
        where CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
        AND CCOM_DOCUMENTO=PV_CCOM_DOCUMENTO 
        and NUM_LINEA=PN_NUM_LINEA_COMP;
      exception when others then
        PV_ERROR:='Error al momento de actualizar el detalle de la compra...' || sqlerrm;
        return;
      end;
      
    END IF;
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:= 'Error general al momento de guardar los activos...' || sqlerrm;
  END P_INGRESO_ACTIVOS; 
  
    PROCEDURE P_LISTADO_SUBMINISTROS(PN_CODIGO_EMPRESA      in NUMBER,
                                     NUM_FACTURA            IN VARCHAR2,
                                     PN_NUM_LINEA_COMP      IN NUMBER,
                                     PV_CCOM_DOCUMENTO      IN VARCHAR2,
                                     C_SUBMINISTROS         out ref_cursor,
                                     C_SUBMINISTROS1        out ref_cursor)
  IS
    NUMERO NUMBER;
    lv_tipo_documento      varchar2(2);
  BEGIN
    begin
        SELECT SC.Codigo_Documento,SC.TIPO_DOCUMENTO
        INTO NUMERO, lv_tipo_documento
        FROM COMP_CABECERA_OTROS_INGRESOS SC
        WHERE SC.CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
        AND SC.CI_FACTURA=NUM_FACTURA 
        AND SC.NUM_LINEA=PN_NUM_LINEA_COMP
        AND SC.CCOM_DOCUMENTO = PV_CCOM_DOCUMENTO;
    EXCEPTION WHEN NO_DATA_FOUND THEN
        NUMERO:=-45;
    end;
    OPEN C_SUBMINISTROS FOR
    SELECT * FROM COMP_CABECERA_OTROS_INGRESOS SC
    WHERE SC.CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
    AND SC.CI_FACTURA=NUM_FACTURA 
    AND SC.NUM_LINEA=PN_NUM_LINEA_COMP
    AND SC.CCOM_DOCUMENTO = PV_CCOM_DOCUMENTO;
    
    OPEN C_SUBMINISTROS1 FOR
    SELECT SD.CODIGO_PRODUCTO CODIGOPROD,
    (select PROD_DESCRIPCION from comp_productos
     where prod_codigo = sd.CODIGO_PRODUCTO) DESCRIPCIONPROD,
    to_number(SD.CANTIDAD) CANTIDAD,SD.COSTO COSTOUNI,SD.TOTAL_REGISTRO TOTALREG
    FROM COMP_DETALLE_OTROS_INGRESOS SD
    WHERE SD.CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
    AND SD.CODIGO_DOCUMENTO = NUMERO
    AND SD.TIPO_DOCUMENTO=lv_tipo_documento;
  END;  
  
  PROCEDURE P_INGRESO_SUBMINISTROS(PN_CODIGO_EMPRESA     IN NUMBER,
                                    PN_CODIGO_SUCURSAL   IN NUMBER,
                                    PN_CODIGO_AGENCIA    IN NUMBER,
                                    PN_CODIGO_USUARIO    IN NUMBER,
                                    PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                    PV_DESCRIPCION       IN VARCHAR2,
                                    PV_FECHA             IN DATE,
                                    PN_CODIGO_BODEGA     IN NUMBER,
                                    PN_VALOR_IVA         IN NUMBER,
                                    PN_VALOR_SIN_IVA     IN NUMBER,
                                    PN_PORC_IVA          IN NUMBER,
                                    PN_COSTO_IVA         IN NUMBER,
                                    PN_MOTIVO            IN VARCHAR2,
                                    PV_ESTADO            IN VARCHAR2,
                                    PN_TOTAL_INGRESO     IN NUMBER,
                                    PV_CCOM_DOCUMENTO    IN VARCHAR2,
                                    PV_CI_FACTURA        IN VARCHAR2,
                                    PN_NUM_LINEA         IN NUMBER,
                                    PV_CODIGO_DOCUMENTO    IN OUT VARCHAR2)
   IS
       numero number;
   BEGIN
        
    if PV_CODIGO_DOCUMENTO='NEW' then
        select TIPO_DOC_NUMERA+1 into numero 
        from COMP_TIPO_DOCUMENTOS 
        where CODIGO_EMPRESA=PN_CODIGO_EMPRESA AND TIPO_DOC_CODIGO='02';
            
        if numero is null then
            numero:=1;
        end if;
   
        INSERT INTO COMP_CABECERA_OTROS_INGRESOS(CODIGO_EMPRESA,CODIGO_SUCURSAL,CODIGO_AGENCIA,CODIGO_USUARIO,
                                                CODIGO_DOCUMENTO,DESCRIPCION,TIPO_DOCUMENTO,FECHA,CODIGO_BODEGA,
                                                VALOR_IVA,VALOR_SIN_IVA,PORC_IVA,COSTO_IVA,MOTIVO,ESTADO,TOTAL_INGRESO,
                                                CCOM_DOCUMENTO,CI_FACTURA,NUM_LINEA)
                                          VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_SUCURSAL,PN_CODIGO_AGENCIA,PN_CODIGO_USUARIO,
                                                numero,PV_DESCRIPCION,PV_TIPO_DOCUMENTO,PV_FECHA,PN_CODIGO_BODEGA,
                                                PN_VALOR_IVA,PN_VALOR_SIN_IVA,PN_PORC_IVA,PN_COSTO_IVA,PN_MOTIVO,PV_ESTADO,PN_TOTAL_INGRESO,
                                                PV_CCOM_DOCUMENTO,PV_CI_FACTURA,PN_NUM_LINEA);
       PV_CODIGO_DOCUMENTO:=NUMERO;
       
       update COMP_TIPO_DOCUMENTOS set TIPO_DOC_NUMERA=TIPO_DOC_NUMERA+1 
           where CODIGO_EMPRESA=PN_CODIGO_EMPRESA AND TIPO_DOC_CODIGO='02';
        update COMP_DETALLE_COMPRAS set DCOM_GAS_ACT='S' 
        where CODIGO_EMPRESA=PN_CODIGO_EMPRESA AND CCOM_DOCUMENTO=PV_CCOM_DOCUMENTO and 
                    NUM_LINEA=PN_NUM_LINEA;
                    
     end if;
   END;
   
   PROCEDURE P_INGRESO_SUBMINISTROS_DETALLE(PN_CODIGO_EMPRESA    IN NUMBER,
                                            PN_CODIGO_SUCURSAL   IN NUMBER,
                                            PN_CODIGO_AGENCIA    IN NUMBER,
                                            PN_CODIGO_USUARIO    IN NUMBER,
                                            PV_CODIGO_DOCUMENTO  IN VARCHAR2,
                                            PN_CODIGO_BODEGA     IN NUMBER,
                                            PV_CODIGO_PRODUCTO   IN VARCHAR2,
                                            PN_CANTIDAD          IN NUMBER,
                                            PV_IVA               IN VARCHAR2,
                                            PN_COSTO             IN NUMBER,
                                            PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                            PN_TOTAL_REGISTRO    IN NUMBER,
                                            PD_FECHA             IN DATE,
                                            PV_TIPO_ITEM         IN VARCHAR2)
   IS
   BEGIN
    INSERT INTO COMP_DETALLE_OTROS_INGRESOS(CODIGO_EMPRESA,CODIGO_SUCURSAL,CODIGO_AGENCIA,CODIGO_USUARIO,
                                            CODIGO_DOCUMENTO,CODIGO_BODEGA,CODIGO_PRODUCTO,CANTIDAD,IVA,
                                            COSTO,TIPO_DOCUMENTO,TOTAL_REGISTRO)
                                     VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_SUCURSAL,PN_CODIGO_AGENCIA,PN_CODIGO_USUARIO,
                                            PV_CODIGO_DOCUMENTO,PN_CODIGO_BODEGA,PV_CODIGO_PRODUCTO,PN_CANTIDAD,PV_IVA,
                                            PN_COSTO,PV_TIPO_DOCUMENTO,PN_TOTAL_REGISTRO);
                                            
    
    P_INGRESO_TRANSACCION(PN_CODIGO_EMPRESA, PN_CODIGO_AGENCIA, PN_CODIGO_SUCURSAL, PV_CODIGO_DOCUMENTO , PN_CODIGO_BODEGA,
                            PV_CODIGO_PRODUCTO,PV_TIPO_DOCUMENTO  , PN_CANTIDAD, PN_TOTAL_REGISTRO, PN_COSTO, PD_FECHA, 
                            PV_TIPO_ITEM);
                                            
   END;
   
  PROCEDURE P_GRABA_PAGO (PN_CODIGO_EMPRESA   IN NUMBER,
                          PN_CODIGO_SUCURSAL  IN NUMBER,
                          PN_CODIGO_AGENCIA   IN NUMBER,
                          PN_CODIGO_USUARIO   IN NUMBER,
                          PV_PROV_CODIGO      IN VARCHAR2,
                          PV_CCOM_DOCUMENTO   IN VARCHAR2,
                          Pv_Error            OUT VARCHAR2)
  IS
    LV_TIENE_PAGO VARCHAR2(30);
  BEGIN
    BEGIN
      select credito_pago 
      into LV_TIENE_PAGO
      from comp_pagos_credito
      where ccom_documento = PV_CCOM_DOCUMENTO
      and codigo_empresa = PN_CODIGO_EMPRESA
      and codigo_sucursal = PN_CODIGO_SUCURSAL
      and codigo_agencia = PN_CODIGO_AGENCIA
      and rownum = 1;
    EXCEPTION WHEN OTHERS THEN
      LV_TIENE_PAGO := NULL;
    END;  

    if LV_TIENE_PAGO IS NULL THEN
      FOR C IN (SELECT * FROM COMP_CABECERA_COMPRAS
                WHERE CCOM_DOCUMENTO=PV_CCOM_DOCUMENTO
                AND PROV_CODIGO=PV_PROV_CODIGO
                AND CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL
                AND CODIGO_EMPRESA=PN_CODIGO_EMPRESA)
      LOOP
        begin
          INSERT INTO COMP_PAGOS_CREDITO
            SELECT
            C.CCOM_DOCUMENTO,
            c.codigo_EMPRESA,
            C.CODIGO_AGENCIA,
            c.Codigo_sucursal,
            PN_CODIGO_USUARIO,
            11,
            C.CCOM_SUBTOT_IVA,
            C.CCOM_SUBTOT_SIN_IVA,
            C.CCOM_TOTAL,
            C.CCOM_VALOR_IVA,
            NVL(C.RET_VALOR_IVA,0)+NVL(C.RET_VALOR_FUENTE,0),
            NVL(C.CCOM_TOTAL,0)-NVL(NVL(C.RET_VALOR_IVA,0)+NVL(C.RET_VALOR_FUENTE,0),0),
            C.CCOM_NUM_FAC_ESTABL||'-'||C.CCOM_NUM_FAC_PUNTOEMITE||'-'||C.CCOM_NUM_FAC_SECUENCIA,
            null,--Pv_ComNumero,
            1,
            NVL(C.CCOM_TOTAL,0)-NVL(NVL(C.RET_VALOR_IVA,0)+NVL(C.RET_VALOR_FUENTE,0),0),
            C.PROV_CODIGO,
            'P'--Estado de Pendiente, siempre va por primera vez como pendiente.
            from dual;
        exception when others then
          Pv_Error := 'ERROR EN LA TABLA COMP_PAGOS_CREDITO.. No puede realizar el insert.. '||sqlerrm;
          RETURN;
        end;
      END LOOP;
    END IF;
  EXCEPTION WHEN OTHERS THEN
      Pv_Error := 'ERROR: ' || SQLERRM;
  END P_GRABA_PAGO;

  /*PROCEDURE P_GENERA_SERIES(PN_CODIGO_EMPRESA     IN NUMBER,
                            PN_CODIGO_SUCURSAL    IN NUMBER,
                            PV_FACTURA            IN VARCHAR2,
                            PV_PROV_CODIGO        IN VARCHAR2,
                            PD_CCOM_FECHA_EMISION IN DATE,
                            PV_ERROR              OUT VARCHAR2) 
  IS
    LONGITUD_INDENTIFICADOR NUMBER;
    sequencia varchar2(30):=0;
    sequen  varchar2(30):=0;
    LV_IB_DOCUMENTO varchar2(30):=NULL;
    ult_cod varchar2(30):=0;
  BEGIN
    BEGIN
      SELECT PAR_VALOR INTO LONGITUD_INDENTIFICADOR FROM ACT_PARAMETROS
      WHERE PAR_MODULO='BIE' AND PAR_CODIGO='LONID' 
      AND CODIGO_EMPRESA=PN_CODIGO_EMPRESA;  
    EXCEPTION WHEN NO_DATA_FOUND THEN
      pv_error:='No esta configurado la longitud del activo..';
      return;
    END;

    BEGIN
      select Act_Cabeceraingreso.Ci_Documento INTO LV_IB_DOCUMENTO
      from act_cabeceraingreso ,act_detalleingreso 
      WHERE  act_cabeceraingreso.ci_documento= act_detalleingreso.ci_documento
      AND act_cabeceraingreso.CODIGO_EMPRESA = PN_CODIGO_EMPRESA
      AND act_cabeceraingreso.CI_FACTURA = PV_FACTURA
      AND act_cabeceraingreso.PRO_CODIGO = PV_PROV_CODIGO
      AND ROWNUM =1;
    EXCEPTION WHEN NO_DATA_FOUND THEN
      LV_IB_DOCUMENTO:=NULL;
    END;
              
    IF LV_IB_DOCUMENTO IS NOT NULL THEN
      DELETE FROM ACT_BIENES
      WHERE CI_DOCUMENTO = LV_IB_DOCUMENTO
      AND CODIGO_SUCURSAL =PN_CODIGO_SUCURSAL
      AND CODIGO_EMPRESA =PN_CODIGO_EMPRESA;
      commit;
    END IF;    

    FOR C IN (select  B.ci_documento,B.gb_codigo,B.di_cantidad, 
                      B.di_valuni,B.di_vidautil,
                      B.di_as, B.di_descripcion, 
                      B.di_codigo, B.di_iva ,A.ci_fecha, A.usu_codigo, A.codigo_sucursal, 
                      A.pro_codigo, A.ci_observaciones, A.codigo_empresa, A.ci_proforma, 
                      A.ci_factura, A.ci_tipo, A.ci_estado, A.ci_iva
              from act_cabeceraingreso A, act_detalleingreso B
              WHERE  A.ci_documento= B.ci_documento
              AND A.CI_FACTURA = PV_FACTURA
              AND A.PRO_CODIGO = PV_PROV_CODIGO
              and A.codigo_empresa = PN_CODIGO_EMPRESA)
    LOOP
        ult_cod:=0;
        begin
          SELECT nvl(SUBSTR(MAX(BIE_CODIGO) ,9,LONGITUD_INDENTIFICADOR),0) 
          into ult_cod
          FROM ACT_BIENES 
          WHERE SUBSTR(BIE_CODIGO,1,8)= c.gb_codigo;
        EXCEPTION WHEN OTHERS THEN
          ult_cod:=0;
        END;

        FOR R IN 1 .. C.DI_CANTIDAD LOOP
          sequen:= r+ult_cod;
          sequencia:=LPAD(TO_CHAR(sequen),LONGITUD_INDENTIFICADOR,'0');
              PK_ACTIVOS_INGRESO.PK_GEN_SERIES_ACT_BIENES(C.GB_CODIGO || LPAD(TO_CHAR(sequen),LONGITUD_INDENTIFICADOR,'0'),
                                                          C.DI_DESCRIPCION,
                                                          NULL,
                                                          C.DI_AS,
                                                          C.DI_VIDAUTIL,
                                                          C.CODIGO_EMPRESA,
                                                          C.GB_CODIGO,
                                                          C.usu_codigo,
                                                          C.DI_VALUNI/C.DI_CANTIDAD,
                                                          NULL,
                                                          PD_CCOM_FECHA_EMISION,
                                                          NULL,
                                                          PN_CODIGO_SUCURSAL,
                                                          NULL,
                                                          C.CI_DOCUMENTO,
                                                          pv_error);
              if pv_error is null then
                commit;
              else 
                PV_ERROR:='ERR0R AL MOMENTO DE CREAR EN ACTIVOS';
                rollback;
              end if;  
        END LOOP;
    END LOOP;
    commit;
  END P_GENERA_SERIES;*/
  
  PROCEDURE P_GENERA_SERIES(PN_CODIGO_EMPRESA     IN NUMBER,
                            PN_CODIGO_SUCURSAL    IN NUMBER,
                            PV_FACTURA            IN VARCHAR2,
                            PV_PROV_CODIGO        IN VARCHAR2,
                            PD_CCOM_FECHA_EMISION IN DATE,
                            PV_ERROR              OUT VARCHAR2) 
  IS
    LONGITUD_INDENTIFICADOR NUMBER;
    sequencia varchar2(30):=0;
    sequen  varchar2(30):=0;
    LV_IB_DOCUMENTO varchar2(30):=NULL;
    ult_cod varchar2(30):=0;
  BEGIN
    BEGIN
      SELECT PAR_VALOR INTO LONGITUD_INDENTIFICADOR FROM ACT_PARAMETROS
      WHERE PAR_MODULO='BIE' AND PAR_CODIGO='LONID' 
      AND CODIGO_EMPRESA=PN_CODIGO_EMPRESA;  
    EXCEPTION WHEN NO_DATA_FOUND THEN
      pv_error:='No esta configurado la longitud del activo..';
      return;
    END;

    BEGIN
      select Act_Cabeceraingreso.Ci_Documento INTO LV_IB_DOCUMENTO
      from act_cabeceraingreso ,act_detalleingreso 
      WHERE  act_cabeceraingreso.ci_documento= act_detalleingreso.ci_documento
      AND act_cabeceraingreso.CODIGO_EMPRESA = PN_CODIGO_EMPRESA
      AND act_cabeceraingreso.CI_FACTURA = PV_FACTURA
      AND act_cabeceraingreso.PRO_CODIGO = PV_PROV_CODIGO
      AND ROWNUM =1;
    EXCEPTION WHEN NO_DATA_FOUND THEN
      LV_IB_DOCUMENTO:=NULL;
    END;
              
    IF LV_IB_DOCUMENTO IS NOT NULL THEN
      DELETE FROM ACT_BIENES
      WHERE CI_DOCUMENTO = LV_IB_DOCUMENTO
      AND CODIGO_SUCURSAL =PN_CODIGO_SUCURSAL
      AND CODIGO_EMPRESA =PN_CODIGO_EMPRESA;
    END IF;    

    FOR C IN (select  B.ci_documento,B.gb_codigo,B.di_cantidad, 
                      B.di_valuni,B.di_vidautil,
                      B.di_as, B.di_descripcion, 
                      B.di_codigo, B.di_iva ,A.ci_fecha, A.usu_codigo, A.codigo_sucursal, 
                      A.pro_codigo, A.ci_observaciones, A.codigo_empresa, A.ci_proforma, 
                      A.ci_factura, A.ci_tipo, A.ci_estado, A.ci_iva,B.Tipo_Vida_Util
              from act_cabeceraingreso A, act_detalleingreso B
              WHERE  A.ci_documento= B.ci_documento
              AND A.CI_FACTURA = PV_FACTURA
              AND A.PRO_CODIGO = PV_PROV_CODIGO
              and A.codigo_empresa = PN_CODIGO_EMPRESA)
    LOOP
        ult_cod:=0;
        begin
          SELECT nvl(SUBSTR(MAX(BIE_CODIGO) ,9,LONGITUD_INDENTIFICADOR),0) 
          into ult_cod
          FROM ACT_BIENES 
          WHERE SUBSTR(BIE_CODIGO,1,8)= c.gb_codigo;
        EXCEPTION WHEN OTHERS THEN
          ult_cod:=0;
        END;

        FOR R IN 1 .. C.DI_CANTIDAD LOOP
          sequen:= r+ult_cod;
          sequencia:=LPAD(TO_CHAR(sequen),LONGITUD_INDENTIFICADOR,'0');
              PK_ACTIVOS_INGRESO.PK_GEN_SERIES_ACT_BIENES(C.GB_CODIGO || LPAD(TO_CHAR(sequen),LONGITUD_INDENTIFICADOR,'0'),
                                                          C.DI_DESCRIPCION,
                                                          NULL,
                                                          C.DI_AS,
                                                          C.DI_VIDAUTIL,
                                                          C.CODIGO_EMPRESA,
                                                          C.GB_CODIGO,
                                                          C.usu_codigo,
                                                          C.DI_VALUNI,--C.DI_VALUNI/C.DI_CANTIDAD,
                                                          NULL,
                                                          PD_CCOM_FECHA_EMISION,
                                                          NULL,
                                                          PN_CODIGO_SUCURSAL,
                                                          NULL,
                                                          C.CI_DOCUMENTO,
                                                          C.TIPO_VIDA_UTIL,
                                                          pv_error);
              if pv_error is not null then
                PV_ERROR:='ERR0R AL MOMENTO DE CREAR EN ACTIVOS';
                rollback;
              end if;  
        END LOOP;
    END LOOP;
  END P_GENERA_SERIES;

  PROCEDURE P_CONTA_COMPRAS(PN_CODIGO_EMPRESA   IN NUMBER,
                                              PN_CODIGO_SUCURSAL  IN NUMBER,
                                              PN_CODIGO_USUARIO   IN NUMBER,
                                              PV_PROV_CODIGO      IN VARCHAR2,
                                              PV_CCOM_DOCUMENTO   IN VARCHAR2,
                                              PV_ERROR            IN OUT VARCHAR2) 
  is
    Ln_tiene_activos        number(16,2):=0;
    Pv_Existe_NumIngBodAct  Varchar2(100):=null;
    Pv_NumeroIngBodAct      Varchar2(100):=null;
    LV_COM_NUMERO           Varchar2(30);  
    Lv_cod_bodeguero        Varchar2(20);
    ln_existe               number(3):=0;
    
    lv_establecimiento      varchar2(3);
    lv_punto_emision        varchar2(3);
    lv_secuencia            varchar2(9);
    ln_suma_ret             number(16,2):=0;
    ln_Existe_ret           NUMBER;
    ln_num_item             NUMBER;
    
    lv_descripcion          varchar2(100):=null;
  begin
     --Valida permisos
     p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                'M2_ING_PRODU', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;
     --fin validacion permisos
           
    FOR C IN (SELECT * FROM COMP_CABECERA_COMPRAS
              WHERE CCOM_DOCUMENTO=PV_CCOM_DOCUMENTO
              AND PROV_CODIGO=PV_PROV_CODIGO
              AND CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL
              AND CODIGO_EMPRESA=PN_CODIGO_EMPRESA)
    LOOP
      --==#region MEJORA MODULO COMPRAS
      for val in(select tipo_item, dcom_gas_act 
                 from comp_detalle_compras
                 where ccom_documento = PV_CCOM_DOCUMENTO
                 )
      loop
        if val.tipo_item = 1 then
          lv_descripcion:= 'ACTIVOS';
        end if;
        
        if val.tipo_item = 2 then
          lv_descripcion:= 'SUMINISTROS';
        end if;
        
        if val.tipo_item = 3 then
          lv_descripcion:= 'GASTOS';
        end if;
        
        if val.tipo_item = 4 then
          lv_descripcion:= 'OTROS';
        end if;
        
        if val.tipo_item = 5 then
          lv_descripcion:= 'INVENTARIO';
        end if;
        
        if val.tipo_item = 6 then
          lv_descripcion:= 'SOFTWARE';
        end if;
        
        
        if val.dcom_gas_act = 'N' then
          pv_error:='La informacion esta incompletad. Por favor ingresar el detalle de ' || lv_descripcion;
          return;
        end if;
      end loop;
      --==#endregion MEJORA MODULO COMPRAS
      
          --valida que existan ingresados los detalles de cada uno de los tipos de compras.
          for d in (
              select * 
              from comp_detalle_compras 
              where ccom_documento=PV_CCOM_DOCUMENTO
              order by tipo_item
          ) loop
              if d.tipo_item='1' then --Activos
                  select count(*)
                  into ln_existe 
                  from COMP_ACTIVOS_PRODUCTOS
                  where ccom_documento=PV_CCOM_DOCUMENTO;
                  if ln_existe=0 then 
                     pv_error:='-PK_COMPRAS.P_CONTA_COMPRAS- Debe Ingresar el Detalle de los Activos Fijos..';
                     return;
                  end if;
              end if;

              if d.tipo_item='2' then --Suministros
                  select count(*)
                  into ln_existe 
                  from COMP_CABECERA_OTROS_INGRESOS
                  where ccom_documento=PV_CCOM_DOCUMENTO
                  and num_linea=d.num_linea;  --es el numero de liena del detalle de la compra
                  
                  if ln_existe=0 then 
                     pv_error:='-PK_COMPRAS.P_CONTA_COMPRAS- Debe Ingresar el Detalle de los Suministros..';
                     return;
                  end if;              
              end if;

              if d.tipo_item='3' then --Gastos
                  select count(*)
                  into ln_existe
                  from COMP_DETALLE_GASTOS 
                  where CCOM_DOCUMENTO=PV_CCOM_DOCUMENTO 
                  and TIPO_ITEM='G';                  

                  if ln_existe=0 then 
                     pv_error:='-PK_COMPRAS.P_CONTA_COMPRAS- Debe Ingresar el Detalle de los Gastos..';
                     return;
                  end if;
              end if;

              if d.tipo_item='4' then --Otros
                  select count(*)
                  into ln_existe
                  from COMP_DETALLE_GASTOS 
                  where CCOM_DOCUMENTO=PV_CCOM_DOCUMENTO 
                  and TIPO_ITEM='O';
                   
                  if ln_existe=0 then 
                     pv_error:='-PK_COMPRAS.P_CONTA_COMPRAS- Debe Ingresar el Detalle de Otros..';
                     return;
                  end if;
              end if;

              if d.tipo_item='5' then --Inventarios
                  select count(*)
                  into ln_existe 
                  from COMP_CABECERA_OTROS_INGRESOS
                  where ccom_documento=PV_CCOM_DOCUMENTO
                  and num_linea=d.num_linea;  --es el numero de liena del detalle de la compra

                  if ln_existe=0 then 
                     pv_error:='-PK_COMPRAS.P_CONTA_COMPRAS- Debe Ingresar el Detalle de Inventarios..';
                     return;
                  end if;              
              end if;
              
              --Se guarda en la misma tabla de activos fijos
              if d.tipo_item='6' then --Software
                  select count(*)
                  into ln_existe 
                  from COMP_ACTIVOS_PRODUCTOS
                  where ccom_documento=PV_CCOM_DOCUMENTO;
                  if ln_existe=0 then 
                     pv_error:='-PK_COMPRAS.P_CONTA_COMPRAS- Debe Ingresar el Detalle de Software..';
                     return;
                  end if;
              end if;
              
          end loop;
          --
          IF C.COM_NUMERO IS NULL or C.COM_NUMERO='0' THEN
            --IF (C.RET_VALOR_IVA is null OR C.RET_VALOR_IVA=0) and (C.RET_VALOR_FUENTE is null OR C.RET_VALOR_FUENTE=0) then
                begin
                  select nvl(sum(di_valuni),0) into Ln_tiene_activos
                  from COMP_ACTIVOS_PRODUCTOS
                  where ccom_documento =C.CCOM_DOCUMENTO
                  and   pro_codigo = C.PROV_CODIGO
                  and   ci_factura =C.CCOM_NUM_FAC_ESTABL||'-'||C.CCOM_NUM_FAC_PUNTOEMITE||'-'||C.CCOM_NUM_FAC_SECUENCIA;
                exception when no_data_found then
                  Ln_tiene_activos := 0;
                end;
                              
                IF Ln_tiene_activos <>0 then
                        begin
                          SELECT codigo_usuario into Lv_cod_bodeguero
                          FROM ACT_BODEGUEROS 
                          where codigo_empresa =c.codigo_empresa
                          --and codigo_sucursal = c.codigo_sucursal
                          and bdg_principal='S' 
                          and rownum = 1;
                        exception when no_data_found then
                          Lv_cod_bodeguero := 1;
                        end;
                                        
                        begin      
                          SELECT CI_DOCUMENTO INTO Pv_Existe_NumIngBodAct
                          FROM ACT_CABECERAINGRESO
                          WHERE CI_OBSERVACIONES = C.CCOM_DOCUMENTO
                          AND CI_FACTURA = C.CCOM_NUM_FAC_ESTABL||'-'||C.CCOM_NUM_FAC_PUNTOEMITE||'-'||C.CCOM_NUM_FAC_SECUENCIA
                          AND ROWNUM =1;
                        exception when no_data_found then
                          Pv_Existe_NumIngBodAct := null;
                        end;

                        PK_ACTIVOS_INGRESO.PK_INGRESO_BODEGA( Pv_Existe_NumIngBodAct,
                                                              C.CCOM_FECHA_REGISTRO,
                                                              Lv_cod_bodeguero,--'00001',--:global.codigo_usuario,
                                                              C.CODIGO_SUCURSAL,
                                                              C.PROV_CODIGO,
                                                              C.CCOM_DOCUMENTO,
                                                              C.CODIGO_EMPRESA,
                                                              C.CCOM_NUM_FAC_ESTABL||'-'||C.CCOM_NUM_FAC_PUNTOEMITE||'-'||C.CCOM_NUM_FAC_SECUENCIA,
                                                              C.CCOM_NUM_FAC_ESTABL||'-'||C.CCOM_NUM_FAC_PUNTOEMITE||'-'||C.CCOM_NUM_FAC_SECUENCIA,
                                                              'F',--TIPO_DOC_CODIGO
                                                              'N',
                                                              12,
                                                              Pv_NumeroIngBodAct,
                                                              PV_ERROR);
                        IF (Pv_Error IS NOT NULL) THEN
                          Pv_Error:=Pv_Error;
                          rollback;
                          Return;
                        END IF;  
                        
                        BEGIN
                          FOR A IN (SELECT * FROM COMP_ACTIVOS_PRODUCTOS 
                                    WHERE CCOM_DOCUMENTO = C.CCOM_DOCUMENTO
                                    AND CI_TIPO IN ('A','S')
                                    AND CI_FACTURA = C.CCOM_NUM_FAC_ESTABL||'-'||C.CCOM_NUM_FAC_PUNTOEMITE||'-'||C.CCOM_NUM_FAC_SECUENCIA
                                    AND PRO_CODIGO = C.PROV_CODIGO
                                    AND CODIGO_AGENCIA = C.CODIGO_AGENCIA
                                    AND CODIGO_SUCURSAL = C.CODIGO_SUCURSAL
                                    AND CODIGO_EMPRESA = C.CODIGO_EMPRESA)
                          LOOP
                              PK_ACTIVOS_INGRESO.PK_DET_INGRESO_BOD(Pv_NumeroIngBodAct,
                                                                    A.GB_CODIGO,
                                                                    A.DI_CANTIDAD,
                                                                    round(A.DI_VALUNI/A.DI_CANTIDAD,2),
                                                                    A.DI_VIDAUTIL,--DI_VIDAUTIL
                                                                    A.CI_TIPO,--DI_AS
                                                                    C.CODIGO_EMPRESA,
                                                                    A.CI_DESCRIPCION,
                                                                    A.DI_CODIGO,
                                                                    A.DI_IVA,
                                                                    A.TIPO_VIDA_UTIL,
                                                                    Pv_Error);
                              IF (Pv_Error IS NOT NULL) THEN
                                Pv_Error:=Pv_Error;
                                rollback;
                                Return;
                              END IF;  
                          END LOOP;
                        EXCEPTION WHEN OTHERS THEN
                          Pv_Error:='ERROR AL GRABAR EL DETALLE DE ACTIVOS...';
                          rollback;
                          return;
                        END;
                        
                        PK_COMPRAS.P_GRABA_PAGO ( C.CODIGO_EMPRESA,
                                                  C.CODIGO_SUCURSAL,
                                                  C.CODIGO_AGENCIA,
                                                  PN_CODIGO_USUARIO,
                                                  C.PROV_CODIGO,
                                                  C.CCOM_DOCUMENTO,
                                                  Pv_Error);
                        IF PV_ERROR IS NOT NULL THEN
                          Pv_Error:='ERROR EN PK_COMPRAS.P_GRABA_PAGO...'||PV_ERROR;
                          rollback;
                          return;
                        END IF;

                        PK_CONTABILIZA_COMPRAS.CONTABILIZA_ACTIVOS(C.CCOM_DOCUMENTO,
                                                                   LV_COM_NUMERO,
                                                                   TO_CHAR(current_date,'YYYY'),
                                                                   PN_CODIGO_USUARIO,
                                                                   Pv_Error);
                        if Pv_Error is null then
                            PK_COMPRAS.P_GENERA_SERIES(C.CODIGO_EMPRESA,
                                                      C.CODIGO_SUCURSAL,
                                                      C.CCOM_NUM_FAC_ESTABL||'-'||C.CCOM_NUM_FAC_PUNTOEMITE||'-'||C.CCOM_NUM_FAC_SECUENCIA,
                                                      C.PROV_CODIGO,
                                                      C.CCOM_FECHA_EMISION,
                                                      PV_ERROR); 
                            IF PV_ERROR IS NOT NULL THEN
                              Pv_Error:='ERROR EN PK_COMPRAS.P_GENERA_SERIES...'||PV_ERROR;
                              rollback;
                              return;
                            END IF;
                        end if;
                        
                ELSE  --TIENE ACTIVOS
                
                        PK_COMPRAS.P_GRABA_PAGO ( C.CODIGO_EMPRESA,
                                                  C.CODIGO_SUCURSAL,
                                                  C.CODIGO_AGENCIA,
                                                  PN_CODIGO_USUARIO,
                                                  C.PROV_CODIGO,
                                                  C.CCOM_DOCUMENTO,
                                                  Pv_Error);
                        IF PV_ERROR IS NOT NULL THEN
                          Pv_Error:='ERROR EN PK_COMPRAS.P_GRABA_PAGO...'||PV_ERROR;
                          rollback;
                          return;
                        END IF;
                        
                        PK_CONTABILIZA_COMPRAS.CONTABILIZA_ACTIVOS( C.CCOM_DOCUMENTO,
                                                                    LV_COM_NUMERO,
                                                                    TO_CHAR(current_date,'YYYY'),
                                                                    PN_CODIGO_USUARIO,
                                                                    PV_ERROR);
                        if PV_ERROR is not null then
                          Pv_Error:= pv_error|| sqlerrm;
                          rollback;        
                          return;
                        end if;
                       
                END IF; --TIENE ACTIVOS
                
                -- fc 19-04-2022 se comenta en ret con codigo 332 que estas no tiene valor pero deben realizarse          
                select count(RET_NUMERO) into ln_Existe_ret
                from con_cabecera_retenciones cr
                where ccom_documento =  C.CCOM_DOCUMENTO
                and codigo_empresa   =  C.CODIGO_EMPRESA
                and ret_estado       <> 'A';
                
                    -- GENERA EL CAMBIO
                    -- Generamos el Secuencial de la Retencion
                If ln_Existe_ret > 0 Then -- Si es mayor a cero generamo el secuencial.
                      Begin
                            SELECT num_establecimiento, punto_emite, secuencia
                            INTO   lv_establecimiento,  lv_punto_emision, lv_secuencia
                            FROM COMP_DOCUMENTOS_AUTORIZACION
                            WHERE codigo_empresa    = 1
                            AND   codigo_sucursal   = 0
                            AND   punto_emite       = 003
                            AND   tipo_documento    = 'R';
                              
                      Exception When Others Then
                            Pv_Error:= 'Error al obtener el secuencial : ' || sqlerrm;
                            Return;
                      End;
                        
                      Begin
                            Update comp_documentos_autorizacion
                            Set SECUENCIA = secuencia + 1
                            WHERE CODIGO_EMPRESA = 1
                            AND CODIGO_SUCURSAL  = 0 -- sucursal 0
                            AND PUNTO_EMITE      = 003 
                            AND TIPO_DOCUMENTO   = 'R';
                      Exception When Others Then
                            Pv_Error:='Error al actualizar el secuencial: ' || sqlerrm;
                            Return;
                      End; 
                       --insert into comp_audi_sec_reten
                       --(com_numero, codigo_sucursal, codigo_usuario, secuencia, fecha)
                       --values (C.CCOM_DOCUMENTO , C.CODIGO_SUCURSAL,PN_CODIGO_USUARIO, lv_establecimiento|| lv_punto_emision|| lv_secuencia, current_date);
                      
                        -- ACTUALIZA EL SECUENCIAL 
                      Begin
                            UPDATE con_cabecera_retenciones 
                            SET NUMERO_RETENCION_DOCUMENTO = lv_establecimiento || lv_punto_emision || lpad(lv_secuencia,9,0)
                            WHERE CCOM_DOCUMENTO  = C.CCOM_DOCUMENTO
                            AND CODIGO_SUCURSAL   = C.CODIGO_SUCURSAL
                            AND CODIGO_AGENCIA    = C.CODIGO_AGENCIA
                            AND CODIGO_EMPRESA    = C.CODIGO_EMPRESA;
                      Exception When Others Then
                            Pv_Error:=sqlerrm || ' No se puede actualizar el numero de retencion. Gracias.';
                            Return;
                      End;
                End If; -- Suma retenciones
                
                --ACTUALIZA LA RETENCION CON COMPROBANTE CONTABLE 
                Begin
                  UPDATE con_cabecera_retenciones SET COM_NUMERO = LV_COM_NUMERO
                  WHERE CCOM_DOCUMENTO = C.CCOM_DOCUMENTO
                  AND CODIGO_SUCURSAL  = C.CODIGO_SUCURSAL
                  AND CODIGO_AGENCIA   = C.CODIGO_AGENCIA
                  AND CODIGO_EMPRESA   = C.CODIGO_EMPRESA;
                Exception When Others Then
                  Rollback;
                  Pv_Error:=sqlerrm || ' No se puede actualizar la retencion. No existe en la tabla de con_cabecera_retenciones... Gracias.';
                  Return;
                End;

               --ACTUALIZA LA CABECERA DE COMPRAS CON COMPROBANTE CONTABLE
                begin
                  update COMP_CABECERA_COMPRAS SET CCOM_ESTADO = 'P',
                  COM_NUMERO =LV_COM_NUMERO
                  WHERE CCOM_DOCUMENTO = C.CCOM_DOCUMENTO
                  AND CODIGO_SUCURSAL = C.CODIGO_SUCURSAL
                  AND CODIGO_AGENCIA = C.CODIGO_AGENCIA
                  AND CODIGO_EMPRESA = C.CODIGO_EMPRESA;
                exception when others then
                  rollback;
                  Pv_Error:=sqlerrm || ' No se puede actualizar la compra. No existe en la tabla de COMP_cabecera_compras... Gracias.';
                  return;
                end;

                ---14/01/2021
                --- REALIZA LA LIQUIDACION DE COMPRA ELECTRONICA
                /*IF C.CODIGO_TIPO_COMPROBANTE ='3' THEN
                    P_LIQUIDACION_COMPRA(C.CCOM_DOCUMENTO,
                                         PV_ERROR);

                    if PV_ERROR is not null then
                      Pv_Error:= pv_error|| sqlerrm;
                      rollback;        
                      return;
                    end if;
                END IF;*/
          ELSE
            Pv_Error:='Ya existe contabilizada la compra con el numero: '||c.COM_NUMERO;
            RETURN;
          END IF;
    END LOOP;
  end P_CONTA_COMPRAS;

  
  PROCEDURE P_INGRESOS_OTROS_ING_ENG_CAB(PN_CODIGO_EMPRESA       IN  NUMBER,
                                        PN_CODIGO_SUCURSAL      IN  NUMBER,
                                        PN_CODIGO_AGENCIA       IN  NUMBER,
                                        PN_CODIGO_USUARIO       IN  NUMBER,
                                        PV_CODIGO_DOCUMENTO     IN OUT VARCHAR2,
                                        PV_DESCRIPCION          IN  VARCHAR2,
                                        PV_TIPO_DOCUMENTO       IN  VARCHAR2,
                                        PV_FECHA                IN  DATE,
                                        PN_CODIGO_BODEGA        IN  NUMBER,
                                        PN_VALOR_IVA            IN  NUMBER,
                                        PN_VALOR_SIN_IVA        IN  NUMBER,
                                        PN_PORC_IVA             IN  NUMBER,
                                        PN_COSTO_IVA            IN  NUMBER,
                                        PV_MOTIVO               IN  VARCHAR2,
                                        PV_ESTADO               IN  VARCHAR2,
                                        PN_TOTAL_INGRESO        IN  NUMBER,
                                        PV_TIPO                 IN  VARCHAR2,
                                        PN_CODIGO_SUC_LOGEO     IN NUMBER,
                                        PV_CODIGO_MAQUINA       IN VARCHAR2,
                                        PV_ERROR                OUT VARCHAR2)
    IS
    numero number;
    BEGIN
      if PV_CODIGO_DOCUMENTO='NEW' then
          begin
            select TIPO_DOC_NUMERA+1 
            into numero 
            from COMP_TIPO_DOCUMENTOS 
            where CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
            AND TIPO_DOC_CODIGO=PV_TIPO_DOCUMENTO;
          exception when others then
            PV_ERROR:='Error al generar el codigo del ergreso:<br>' || sqlerrm;
            return;
          end; 
           
          if numero is null then
             numero:=1;
          end if;
          
          IF PV_TIPO='I' THEN
            begin
              INSERT INTO COMP_CABECERA_OTROS_INGRESOS(CODIGO_EMPRESA, CODIGO_SUCURSAL, CODIGO_AGENCIA,
                                                       CODIGO_USUARIO, CODIGO_DOCUMENTO, DESCRIPCION,
                                                       TIPO_DOCUMENTO, FECHA, CODIGO_BODEGA, VALOR_IVA,
                                                       VALOR_SIN_IVA, PORC_IVA, COSTO_IVA,
                                                       MOTIVO, ESTADO, TOTAL_INGRESO,CCOM_DOCUMENTO,
                                                       CI_FACTURA, NUM_LINEA)
                                            VALUES(PN_CODIGO_EMPRESA, PN_CODIGO_SUCURSAL, PN_CODIGO_AGENCIA,
                                                   PN_CODIGO_USUARIO, numero, PV_DESCRIPCION,
                                                   PV_TIPO_DOCUMENTO, PV_FECHA, PN_CODIGO_BODEGA, 
                                                   PN_VALOR_IVA, PN_VALOR_SIN_IVA, PN_PORC_IVA,
                                                   PN_COSTO_IVA, PV_MOTIVO, PV_ESTADO,
                                                   PN_TOTAL_INGRESO, '.','.',0);
            exception when others then
              PV_ERROR:='Error al momento de guardar la cabecera de otros ingresos:<br>' || sqlerrm;
              return;
            end;
         ELSE
           begin
              INSERT INTO COMP_CABECERA_OTROS_EGRESOS(CODIGO_EMPRESA,CODIGO_SUCURSAL,CODIGO_AGENCIA,CODIGO_USUARIO,
                                                      CODIGO_DOCUMENTO,DESCRIPCION,TIPO_DOCUMENTO,FECHA,CODIGO_BODEGA,
                                                      VALOR_IVA,VALOR_SIN_IVA,PORC_IVA,COSTO_IVA,MOTIVO,ESTADO,
                                                      TOTAL_EGRESO,DEP_CODIGO,COM_NUMERO,INVENTARIO,CODIGO_SUC_LOGEO, CODIGO_MAQUINA, FECHA_SISTEMA)
                                            VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_SUCURSAL,PN_CODIGO_AGENCIA,PN_CODIGO_USUARIO,
                                                  numero,PV_DESCRIPCION,PV_TIPO_DOCUMENTO,PV_FECHA,PN_CODIGO_BODEGA,
                                                  PN_VALOR_IVA,PN_VALOR_SIN_IVA,PN_PORC_IVA,PN_COSTO_IVA,PV_MOTIVO,PV_ESTADO,
                                                  PN_TOTAL_INGRESO,0,'Sin Conta','.',PN_CODIGO_SUC_LOGEO, PV_CODIGO_MAQUINA, current_date);
           exception when others then
              PV_ERROR:='Error al momento de guardar la cabecera de otros egresos:<br>' || sqlerrm;
              return;
           end;
         END IF;
         
         begin
           update COMP_TIPO_DOCUMENTOS 
           set TIPO_DOC_NUMERA=TIPO_DOC_NUMERA+1 
           where CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
           AND TIPO_DOC_CODIGO=PV_TIPO_DOCUMENTO;
           PV_CODIGO_DOCUMENTO:=NUMERO;
         exception when others then
            PV_ERROR:='Error al momento de actualizar la secuencia del documento:<br>' || sqlerrm;
            return;
         end;                        
       end if;
    END;  

  PROCEDURE P_INGRESOS_OTROS_ING_ENG_DET(PN_CODIGO_EMPRESA    IN NUMBER,
                                        PN_CODIGO_SUCURSAL   IN NUMBER,
                                        PN_CODIGO_AGENCIA    IN NUMBER,
                                        PN_CODIGO_USUARIO    IN NUMBER,
                                        PV_CODIGO_DOCUMENTO  IN VARCHAR2,
                                        PN_CODIGO_BODEGA     IN NUMBER,
                                        PV_CODIGO_PRODUCTO   IN VARCHAR2,
                                        PN_CANTIDAD          IN NUMBER,
                                        PV_IVA               IN VARCHAR2,
                                        PN_COSTO             IN NUMBER,
                                        PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                        PN_TOTAL_REGISTRO    IN NUMBER,
                                        PV_CUE_CODIGO        IN VARCHAR2,
                                        PD_FECHA             IN DATE,
                                        PV_ESTADO            IN VARCHAR2,
                                        PV_TIPO              IN VARCHAR2,
                                        PV_ERROR             OUT VARCHAR2
                                        )
  IS
      ln_existencia             number:=0;
      lv_descripcion_suc        varchar(50);
      ln_saldo_cant_entrega     number:=0;
      ln_cant_egreso            number:=0;
      lv_lote                   varchar2(20):=null;
  BEGIN

    IF PV_TIPO='I' THEN
      begin
        INSERT INTO COMP_DETALLE_OTROS_INGRESOS(CODIGO_EMPRESA,CODIGO_SUCURSAL,CODIGO_AGENCIA,CODIGO_USUARIO,
                                                CODIGO_DOCUMENTO,CODIGO_BODEGA,CODIGO_PRODUCTO,CANTIDAD,IVA,
                                                COSTO,TIPO_DOCUMENTO,TOTAL_REGISTRO)
                                         VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_SUCURSAL,PN_CODIGO_AGENCIA,PN_CODIGO_USUARIO,
                                                PV_CODIGO_DOCUMENTO,PN_CODIGO_BODEGA,PV_CODIGO_PRODUCTO,PN_CANTIDAD,PV_IVA,
                                                PN_COSTO,PV_TIPO_DOCUMENTO,PN_TOTAL_REGISTRO);
      exception when others then
        PV_ERROR:='Error al momento de guardar el detalle de otros ingresos:<br>' || sqlerrm;
        return;
      end;  
      
      if PV_TIPO_DOCUMENTO='04' then --agregado el 28//12/2022 ingreso por devolucion 
         --saca el lote
         begin
            select lote
            into lv_lote
            from comp_transaccion 
            where prod_codigo=PV_CODIGO_PRODUCTO
            and tran_documento=
            (
                select codigo_doc_egreso from sum_recepcion_cab 
                where sum_codigo_recepcion=
                (select sum_codigo_recepcion 
                from SUM_DEVOLUCION_CAB 
                where codigo_doc_ingreso=PV_CODIGO_DOCUMENTO
                )
            );
         exception when others then
            lv_lote:=PV_CODIGO_DOCUMENTO;
         end;
      end if;
      --
            
      begin
        P_INGRESO_TRANSACCION(PN_CODIGO_EMPRESA, 
                              PN_CODIGO_AGENCIA, 
                              PN_CODIGO_SUCURSAL, 
                              PV_CODIGO_DOCUMENTO, 
                              PN_CODIGO_BODEGA,
                              PV_CODIGO_PRODUCTO, 
                              PV_TIPO_DOCUMENTO, 
                              PN_CANTIDAD, 
                              PN_TOTAL_REGISTRO, 
                              PN_COSTO, 
                              PD_FECHA, 
                              PV_ESTADO,
                              lv_lote);
      exception when others then
        PV_ERROR:='Error al momento de generar las transacciones de los productos:<br>' || sqlerrm;
        return;
      end;  
                                                         
    ELSE --egresos
      begin--Verificamos existencias
        select nvl(F_EXISTENCIA_POR_PRODUCTO(PN_CODIGO_SUCURSAL,'I',PV_CODIGO_PRODUCTO),0)
        into ln_existencia
        from  dual;
        
        if ln_existencia > 0 then
          if PN_CANTIDAD > ln_existencia then
            PV_ERROR:='No se puede realizar el egreso del suministro: ' || PV_CODIGO_PRODUCTO ||' debido a que no tiene stock' || '<br>' ||
                      'Cantidad en stock: ' || ln_existencia || '<br>' ||
                      'Cantidad requerida:' || PN_CANTIDAD;
            return;
          end if;
        else
          begin
            select descripcion
            into lv_descripcion_suc 
            from sifv_sucursales
            where codigo_sucursal = PN_CODIGO_SUCURSAL;
          exception when others then
            PV_ERROR:='Error al momento de obtener la descripcion de la sucursal codigo sucursal:' || PN_CODIGO_SUCURSAL || '<br>' || sqlerrm;
            return;
          end;
      
          PV_ERROR:='No se puede realizar el egreso del suministro: ' || PV_CODIGO_PRODUCTO ||' de la sucursal '|| PN_CODIGO_SUCURSAL ||' '|| lv_descripcion_suc || ' debido a que no tiene stock';
          return;
        end if;
      exception when others then
        PV_ERROR:='Error al momento de verificar el stock del producto: ' || PV_CODIGO_PRODUCTO ||'<br>' || sqlerrm;
        return;
      end;
      
      --HACER EGRESO POR LOTES
      ln_saldo_cant_entrega:=PN_CANTIDAD;
      for l in (
          select * 
          from comp_productos_lotes 
          where prod_codigo=PV_CODIGO_PRODUCTO
          and saldo>0
          order by fecha_creacion
      ) loop

          if ln_saldo_cant_entrega>0 then 
              if l.saldo>=ln_saldo_cant_entrega then
                 ln_cant_egreso:=ln_saldo_cant_entrega;
                 ln_saldo_cant_entrega:=0;
              else
                 ln_saldo_cant_entrega:=ln_saldo_cant_entrega-l.saldo;
                 ln_cant_egreso:=l.saldo;
              end if;
            
              begin
                INSERT INTO COMP_DETALLE_OTROS_EGRESOS(CODIGO_EMPRESA,CODIGO_SUCURSAL,CODIGO_AGENCIA,CODIGO_USUARIO,
                                                        CODIGO_DOCUMENTO,CODIGO_BODEGA,CODIGO_PRODUCTO,CANTIDAD,IVA,
                                                        COSTO,TIPO_DOCUMENTO,CUE_CODIGO)
                                                VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_SUCURSAL,PN_CODIGO_AGENCIA,PN_CODIGO_USUARIO,
                                                        PV_CODIGO_DOCUMENTO,PN_CODIGO_BODEGA,PV_CODIGO_PRODUCTO,ln_cant_egreso,PV_IVA,
                                                        PN_COSTO,PV_TIPO_DOCUMENTO,PV_CUE_CODIGO);
              exception when others then
                  PV_ERROR:='Error al momento de guardar el detalle de otros egresos:<br>' || sqlerrm;
                  return;
              end;
             
              --genera la transaccion.
              begin
                P_INGRESO_TRANSACCION(PN_CODIGO_EMPRESA, 
                                      PN_CODIGO_AGENCIA, 
                                      PN_CODIGO_SUCURSAL, 
                                      PV_CODIGO_DOCUMENTO, 
                                      PN_CODIGO_BODEGA,
                                      PV_CODIGO_PRODUCTO, 
                                      PV_TIPO_DOCUMENTO, 
                                      ln_cant_egreso, 
                                      PN_TOTAL_REGISTRO, 
                                      PN_COSTO, 
                                      PD_FECHA, 
                                      PV_ESTADO);
              exception when others then
                PV_ERROR:='Error al momento de generar las transacciones de los productos:<br>' || sqlerrm;
                return;
              end;    
                
          end if; --ln_saldo_cant_entrega
      end loop; 
      --FIN LOTES                                         
    END IF;
    
                      
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Error General guardar detalle:<br>' || sqlerrm;
    return;
  END;
  
  PROCEDURE P_INGRESO_TRANSACCION(  PN_CODIGO_EMPRESA              IN NUMBER,
                                    PN_CODIGO_AGENCIA              IN NUMBER,
                                    PN_CODIGO_SUCURSAL             IN NUMBER,
                                    PV_TRAN_DOCUMENTO              IN VARCHAR2,
                                    PN_BOD_CODIGO                  IN NUMBER,
                                    PV_PROD_CODIGO                 IN VARCHAR2,
                                    PV_TIPO_DOC_CODIGO             IN VARCHAR2,
                                    PN_TRAN_CANTIDAD               IN NUMBER,
                                    PN_TRAN_COSTO_TOT              IN NUMBER,
                                    PN_TRAN_COSTO_PROM             IN NUMBER,
                                    PD_TRAN_FECHA                  IN DATE,
                                    PV_TRAN_ESTADO                 IN VARCHAR2,
                                    PV_LOTE                        IN VARCHAR2 DEFAULT NULL
                                 )  IS
        pn_tran_num number;
        pn_cat_prom number;
        pn_cost_total number;
        pn_cat_prom1 number;
        pn_cost_total1 number;
        tipo_doc_tipo1 varchar2(20);
        lv_error       varchar2(200):=null;
   begin
        select max(TRAN_NUM_TRAN) into pn_tran_num 
        from COMP_TRANSACCION 
        where CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
        and CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL;
        
        if pn_tran_num is null then
            pn_tran_num:=1;
        else
            pn_tran_num:=pn_tran_num+1;
        end if;
        
        begin
        
            select TRAN_CANT_TOTAL_PROM,TRAN_COSTO_TOTAL_PROM 
            INTO pn_cat_prom1,pn_cost_total1 
            from COMP_TRANSACCION 
            where CODIGO_EMPRESA=PN_CODIGO_EMPRESA and CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL and PROD_CODIGO=PV_PROD_CODIGO and 
            TRAN_NUM_TRAN=(select max(TRAN_NUM_TRAN) from COMP_TRANSACCION 
                           where CODIGO_EMPRESA=PN_CODIGO_EMPRESA and CODIGO_SUCURSAL=PN_CODIGO_SUCURSAL and PROD_CODIGO=PV_PROD_CODIGO);
          
            pn_cat_prom:=pn_cat_prom1+PN_TRAN_CANTIDAD;
            pn_cost_total:=pn_cost_total1+PN_TRAN_COSTO_TOT;
        exception when no_data_found then
            pn_cat_prom:=PN_TRAN_CANTIDAD;
            pn_cost_total:=PN_TRAN_COSTO_TOT;
        end;
        
        select TIPO_DOC_TIPO_INV 
        into tipo_doc_tipo1 
        from COMP_TIPO_DOCUMENTOS
        where CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
        and TIPO_DOC_CODIGO=PV_TIPO_DOC_CODIGO;
        
        insert into COMP_TRANSACCION(CODIGO_EMPRESA,CODIGO_AGENCIA,CODIGO_SUCURSAL,TRAN_NUM_TRAN,
                                        TRAN_DOCUMENTO,BOD_CODIGO,PROD_CODIGO,TIPO_DOC_CODIGO,
                                        TRAN_CANTIDAD,TRAN_COSTO_TOT,TRAN_COSTO_PROM,TRAN_FECHA,
                                        TIPO_DOC_TIPO,TRAN_ESTADO,TRAN_ESTADO_COSTO,TRAN_FECHA_GEN_COSTO,
                                        TRAN_CANT_TOTAL_PROM,TRAN_COSTO_TOTAL_PROM,TIPO_ITEM,LOTE)
                             VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_AGENCIA,PN_CODIGO_SUCURSAL,pn_tran_num,
                                        PV_TRAN_DOCUMENTO,PN_BOD_CODIGO,PV_PROD_CODIGO,PV_TIPO_DOC_CODIGO,
                                        PN_TRAN_CANTIDAD,PN_TRAN_COSTO_TOT,PN_TRAN_COSTO_PROM,PD_TRAN_FECHA,
                                        tipo_doc_tipo1,PV_TRAN_ESTADO,'G',current_date,    
                                        pn_cat_prom,pn_cost_total,'O',pv_lote);
        
        --llama a proceso para que tome el costo de compra en egresos 01/11/2022
        P_ACTUALIZA_COSTO_PROD_TRANSA_LOTE(PV_PROD_CODIGO,pn_tran_num,lv_error);
        
   end;

   --=============================================
   --=============================================
   PROCEDURE P_KARDEX (PN_CODIGO_EMPRESA                IN NUMBER,
                        PN_CODIGO_AGENCIA               IN NUMBER,
                        PN_CODIGO_SUCURSAL              IN NUMBER,
                        PN_CODIGO_BEDEGA                IN NUMBER,
                        PN_CDIGO_PRODUCTO               IN VARCHAR2,
                        PD_FECHA_INICIO                 IN DATE,
                        PD_FECHA_FINAL                  IN DATE
                      ) IS
    BEGIN
        NULL;
        /*
        CREATE GLOBAL TEMPORARY TABLE temp_listado 
         (
         nombre VARCHAR2(40),
         fecha_nacimiento DATE
         )
         ON COMMIT DELETE ROWS 
         -- ON COMMIT PRESERVE ROWS

        
        SELECT * 
        FROM COMP_TRANSACCION CT
        WHERE CT.CODIGO_EMPRESA=1 AND CT.CODIGO_SUCURSAL=18 AND 
                CT.CODIGO_AGENCIA=1 AND CT.BOD_CODIGO=1 AND CT.PROD_CODIGO='01.109' AND
                CT.TRAN_FECHA_GEN_COSTO BETWEEN '01/10/2013' AND '30/10/2013'
        */
    END P_KARDEX;

    --=============================================
    --=============================================
   PROCEDURE P_GENERA_ATS( PN_CODIGO_EMPRESA   IN NUMBER,
                            PD_FECHAGENERA_INI  IN DATE,
                            PD_FECHAGENERA_FIN  IN DATE,
                            PN_CODIGO_USUARIO   IN NUMBER,
                            C_ATS               OUT REF_CURSOR,
                            PV_ERROR            OUT VARCHAR2)
    IS                             
      Lv_Nombre_Maquina              varchar2(200):='SERVER';
      numero_reg                     number:=0;
      tiene_rf                    number:=0;
      cab1                           varchar2(150):=null;
      cab3                           varchar2(150):=null;
      Tipo_Ident                     varchar2(150):=null;
      numero_ruc                     varchar2(150):=null;
      razon_social                   varchar2(150):=null;
      tpIdeRepre                     varchar2(150):=null;
      anio                           varchar2(150):=null;
      mes                            varchar2(150):=null;
      numEstabRuc                     varchar2(150):=null;
      TotalVentas                    varchar2(150):=null;
      Codigo_Oper                    varchar2(150):=null;
      cab4                           varchar2(150):=null;
      cab4det                        varchar2(150):=null;
      cab_det                        varchar2(150):=null;
      cab_det1                       varchar2(150):=null;
          
      codSustento                    varchar2(150):=null;
      tpIdProv                       varchar2(150):=null;
      idProv                         varchar2(150):=null;
      tipoComprobante                varchar2(150):=null;
      tipoEmision                    varchar2(150):=null;
      parteRel                       varchar2(150):=null;
      fechaRegistro                  varchar2(150):=null;
      establecimiento                varchar2(150):=null;
      puntoEmision                   varchar2(150):=null;
      secuencial                     varchar2(150):=null;
      fechaEmision                   varchar2(150):=null;
      autorizacion                   varchar2(150):=null;
      baseNoGraIva                   varchar2(150):=null;
      baseImponible                  varchar2(150):=null;
      baseImpGrav                    varchar2(150):=null;
      baseImpExe                     varchar2(150):=null;
      montoIva                       varchar2(150):=null;
      montoIce                       varchar2(150):=null;
          
      valorRetServicios20            varchar2(150):=null;
      valorRetBienes10               varchar2(150):=null;
      valorRetBienes30               varchar2(150):=null;
      montoIvaServicios              varchar2(150):=null;
      valorRetServicios70            varchar2(150):=null;
      valorRetServicios100           varchar2(150):=null;
      montoIvaBienes                 varchar2(150):=null;
      valorRetBienes                 varchar2(150):=null;
      valRetBien10                   varchar2(150):=null;
      valRetServ20                   varchar2(150):=null;
      valorRetServicios              varchar2(150):=null;
      valRetServ100                  varchar2(150):=null;
      totbasesImpReemb               varchar2(150):=null;
          
      PAGOLOCEXT                     varchar2(150):=null;
      PAGEXTSUJRETNORLEG             varchar2(150):=null;
      PAISEFECPAGO                   varchar2(150):=null;
      APLICCONVDOBTRIB               varchar2(150):=null;
      formaPago                      varchar2(150):=null;
      pagoRegFis                     varchar2(150):=null;

      air_c                          varchar2(150):=null;
      detalleAir_c                   varchar2(150):=null;
      codRetAir                      varchar2(150):=null;
      baseImpAir                     varchar2(150):=0;
      porcentajeAir                  varchar2(150):=null;
      valRetAir                      varchar2(150):=null;
      detalleAir_d                   varchar2(150):=null;
      air_d                          varchar2(150):=null;

      retencionesF                   varchar2(150):=null;
      detRetF                        varchar2(150):=null;
          
      estabRetencion1                varchar2(150):=null;
      ptoEmiRetencion1               varchar2(150):=null;
      secRetencion1                  varchar2(150):=null;
      autRetencion1                  varchar2(150):=null;
      fechaEmiRet1                   varchar2(150):=null;
      fechaEmiRet                    varchar2(150):=null;
      detalle                        varchar2(150):=null;
      ano                            varchar2(150):=null;
      tpIdeRepredesc                 varchar2(150):=null;
      j                              number :=0;
      tiene_iva                      number :=0;
      nl                             NUMBER:=1;
      ld_horaimp                     date:=current_date;
      rendFinancieros                VARCHAR2(150);
      detalleRendFinancieros         VARCHAR2(150);
      detalleAirRen                  VARCHAR2(150);    
      deposito                       VARCHAR2(150);                
      estabRetencion                 VARCHAR2(150);
      ptoEmiRetencion                VARCHAR2(150);
      secRetencion                   VARCHAR2(150);
      autRetencion                   VARCHAR2(150);    
      airRend                        VARCHAR2(150);
      LV_RETENIDO                    VARCHAR2(150);
      LV_HABILITADO                  VARCHAR2(150);
      LV_CODIGO_ERROR                VARCHAR2(150);
      LN_EDAD                        NUMBER;
      LV_CEDULA                      varchar2(150):=null;
      LV_CODIGO_IDENTIFICACION       varchar2(150):=null;
      LN_CODIGO_SOCIO                NUMBER:=0;
      lv_codigo_forma_pago           VARCHAR2(150):=0;
      numEstabVentas                 varchar2(3):='000';
      Ln_TotalVentas                 NUMBER(16,2):=0;
      Ln_TotalVentas_NC              NUMBER(16,2):=0;

      Lv_docModificado_dat           varchar2(150):=null;
      Lv_estabModificado_dat         varchar2(150):=null;
      Lv_ptoEmiModificado_dat        varchar2(150):=null;
      Lv_secModificado_dat           varchar2(150):=null;
      Lv_autModificado_dat           varchar2(150):=null;
      Lv_docModificado               varchar2(150):=null;
      Lv_estabModificado             varchar2(150):=null;
      Lv_ptoEmiModificado            varchar2(150):=null;
      Lv_secModificado               varchar2(150):=null;
      Lv_autModificado               varchar2(150):=null;
      Ln_tiene_retencion_rend_323E   number:=0;
      Ln_tiene_retencion_rend_323B1   number:=0;

      Ld_Ret_fecha                   DATE:=null;  
      Lv_Ret_fecha                   varchar2(150):=null; 
      ln_no_tiene_retencion          number:=0;
      Lv_num_autorizacion_Ret        varchar2(150):=null;
      lv_nombres                     varchar2(100):=null;
      Ln_TotventasEstabNC            NUMBER(16,2):=0;
      Ln_formapago            NUMBER(16,2):=0;
      
      lv_ccom_documento              varchar2(150):=null;
    BEGIN

      pk_compras_activos.p_genera_captaciones(trunc(PD_FECHAGENERA_INI),
                                              trunc(PD_FECHAGENERA_FIN));

     
      delete from COMP_IMPRESIONES_XML;  
      commit;
      
      select to_char(PD_FECHAGENERA_FIN,'yyyy') into ano from dual;
        
      cab1:='<?xml version="1.0" encoding="ISO-8859-1" standalone="yes" ?>';
      cab3:='<iva>';

      begin
        select ruc,razon_social,codigo_identifica
        into numero_ruc,razon_social,tpIdeRepre
        from comp_identifica_contribuyente;
      exception when no_data_found then
        PV_ERROR:=('No existen datos del Contribuyente..');
        return;
      end;
      
      begin
        select codigo_identifica into tpIdeRepredesc from comp_tipo_identifica
        where codigo_identifica=tpIdeRepre;
      exception when no_data_found then
        PV_ERROR:=('No existen datos del Contribuyente..');
        return;
      end;

      numEstabVentas:=0;
      begin
        select LPAD(nvl(count(distinct(c.establecimiento)),0),3,'0') into numEstabVentas
        from cc_elec_cabeceran c, cc_elec_detalle d
        where c.ruc_empresa=d.ruc_empresa
        and c.ambiente=d.ambiente
        and c.documento=d.documento
        and c.establecimiento=d.establecimiento
        and c.puntoemision=d.puntoemision
        and c.secuencial=d.secuencial
        and trunc(c.fechaemision) between trunc(PD_FECHAGENERA_INI) and trunc(PD_FECHAGENERA_FIN)
        and c.ambiente=2;
      exception when no_data_found then
        numEstabVentas:='000';
      end;

      Ln_TotalVentas:=0;
      begin
        select nvl(SUM(d.baseimponibleiva),0) into Ln_TotalVentas
        from cc_elec_cabeceran c, cc_elec_detalle d
        where c.ruc_empresa=d.ruc_empresa
        and c.ambiente=d.ambiente
        and c.documento=d.documento
        and c.establecimiento=d.establecimiento
        and c.puntoemision=d.puntoemision
        and c.secuencial=d.secuencial
        and trunc(c.fechaemision) between trunc(PD_FECHAGENERA_INI) and trunc(PD_FECHAGENERA_FIN)
        and to_number(c.documento) NOT IN (4)
        and c.ambiente=2;
      exception when no_data_found then
        Ln_TotalVentas:=0;
      end;

      begin
        select nvl(SUM(d.baseimponibleiva),0) into Ln_TotalVentas_NC
        from cc_elec_cabeceran c, cc_elec_detalle d
        where c.ruc_empresa=d.ruc_empresa
        and c.ambiente=d.ambiente
        and c.documento=d.documento
        and c.establecimiento=d.establecimiento
        and c.puntoemision=d.puntoemision
        and c.secuencial=d.secuencial
        and trunc(c.fechaemision) between trunc(PD_FECHAGENERA_INI) and trunc(PD_FECHAGENERA_FIN)
        and to_number(c.documento)=4
        and c.ambiente=2;
      exception when no_data_found then
        Ln_TotalVentas_NC:=0;
      end;

      Tipo_Ident   := '<TipoIDInformante>R</TipoIDInformante>';
      numero_ruc   := '<IdInformante>'||numero_ruc||'</IdInformante>';
      razon_social := '<razonSocial>'||razon_social||'</razonSocial>';
      anio         := '<Anio>'||to_char(PD_FECHAGENERA_FIN,'yyyy')||'</Anio>';
      mes          := '<Mes>'||to_char(PD_FECHAGENERA_FIN,'mm')||'</Mes>';
      numEstabRuc  := '<numEstabRuc>'||numEstabVentas||'</numEstabRuc>';
      TotalVentas  := '<totalVentas>'||TRIM(to_char(Ln_TotalVentas-Ln_TotalVentas_NC,'9999990.00'))||'</totalVentas>';
      Codigo_Oper   := '<codigoOperativo>IVA</codigoOperativo>';
      cab4         := '<compras>';
      cab4det      := '</compras>';
      cab_det      := '<detalleCompras>';
      cab_det1     := '</iva>';
      detalle      := '</detalleCompras>';
      
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,cab1,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,cab3,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,Tipo_Ident,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,numero_ruc,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,razon_social,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,anio,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,mes,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      --solo si es q tiene ventas imprime estas lineas
      if Ln_TotalVentas > 0 then
        insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,numEstabRuc,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      end if;   
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,TotalVentas,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,Codigo_Oper,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,cab4,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;

      j:=0; --contador de numero de registros procesados
      
      --SELECCIONA COMPRAS
      BEGIN
        for c_compras in (  select a.ccom_documento,codigo_sustento,ccom_derecho_devol_iva,codigo_identifica,prov_numero_identifica,codigo_tipo_comprobante,
                            ccom_fecha_registro,ccom_num_fac_establ,ccom_num_fac_puntoemite,ccom_num_fac_secuencia,ccom_fecha_emision,ccom_num_autoriza_sri_fact,
                            ccom_valorcomprasdoc_sin_iva,ccom_subtot_sin_iva,ccom_subtot_iva,2 AS cod_porcentaje_iva,ccom_valor_iva,ccom_baseimponibleice,cod_porcentaje_ice,
                            ccom_valorice,com_numero,a.codigo_empresa,a.codigo_agencia,a.codigo_sucursal, b.prov_codigo,
                            ccom_valorbienes,ccom_valoractivosfijos,ccom_valorservicios,ccom_valorreembolso,CCOM_PAGOLOCEXT,CCOM_PAISEFECPAGO,CCOM_APLICCONVDOBTRIB,CCOM_PAGEXTSUJRETNORLEG,ccom_total,
                            ccom_tipo_retencion_iva,ccom_documento_rev_nc
                            from comp_cabecera_compras a, comp_proveedores b
                            where  a.prov_codigo=b.prov_codigo
                            and    trunc(a.ccom_fecha_registro) >= trunc(PD_FECHAGENERA_INI)
                            and    trunc(a.ccom_fecha_registro) <= trunc(PD_FECHAGENERA_FIN)
                            and    ccom_estado <> 'A'
                           -- AND    a.CCOM_DOCUMENTO IN ('66159','66160','66161')
                            --AND    a.CCOM_DOCUMENTO='471'
                            ORDER BY A.CCOM_FECHA_REGISTRO, a.CCOM_DOCUMENTO)
        loop
          numero_reg  := 0;
          j := j+1;
                
          begin  
            select count(*)
            into numero_reg
            from con_cabecera_retenciones 
            where substr(ret_factura,1,3)= c_compras.ccom_num_fac_establ
            and substr(ret_factura,5,3)= c_compras.ccom_num_fac_puntoemite
            and substr(ret_factura,-9,10)= c_compras.ccom_num_fac_secuencia
            and com_numero = c_compras.com_numero
            and codigo_sucursal=c_compras.codigo_sucursal
            and codigo_agencia=c_compras.codigo_agencia
            and codigo_empresa=PN_CODIGO_EMPRESA
            and per_codigo=ano
            and  ret_estado='N'; ---****
          exception when others then
            estabRetencion1         := '0';
            ptoEmiRetencion1        := '0';
            secRetencion1           := '0';
            autRetencion1           := '0000000000';
            fechaEmiRet1            := '00/00/0000';
          end;

          if numero_reg = 1 or numero_reg = 0 then
            begin
              begin
              codSustento     :=  '<codSustento>'||c_compras.codigo_Sustento||'</codSustento>';
              tpIdProv        :=  '<tpIdProv>'||c_compras.codigo_identifica||'</tpIdProv>';
              idProv          :=  '<idProv>'||c_compras.prov_numero_identifica||'</idProv>';
              tipoComprobante :=  '<tipoComprobante>'||TRIM(TO_CHAR(c_compras.codigo_tipo_comprobante,'00'))||'</tipoComprobante>';
              parteRel        :=  '<parteRel>NO</parteRel>';
              fechaRegistro    :=  '<fechaRegistro>'||TRIM(to_char(c_compras.ccom_fecha_registro,'dd/mm/yyyy'))||'</fechaRegistro>';
              establecimiento  :=  '<establecimiento>'||c_compras.ccom_num_fac_establ||'</establecimiento>';
              puntoEmision    :=  '<puntoEmision>'||c_compras.ccom_num_fac_puntoemite||'</puntoEmision>';
              secuencial      :=  '<secuencial>'||c_compras.ccom_num_fac_secuencia||'</secuencial>';
              fechaEmision    :=  '<fechaEmision>'||to_char(c_compras.ccom_fecha_emision,'dd/mm/yyyy')||'</fechaEmision>';
              autorizacion    :=  '<autorizacion>'||c_compras.ccom_num_autoriza_sri_fact||'</autorizacion>';
              baseNoGraIva  :=  '<baseNoGraIva>'||TRIM(to_char(c_compras.ccom_valorcomprasdoc_sin_iva,'9999990.00'))||'</baseNoGraIva>';
              baseImponible   :=  '<baseImponible>'||TRIM(to_char(c_compras.ccom_subtot_sin_iva,'9999990.00'))||'</baseImponible>';
              baseImpGrav     :=  '<baseImpGrav>'||TRIM(to_char(c_compras.ccom_subtot_iva,'9999990.00'))||'</baseImpGrav>';
              baseImpExe     :=   '<baseImpExe>0.00</baseImpExe>';
              montoIce        :=  '<montoIce>'||TRIM(to_char(c_compras.ccom_valorice,'9999990.00'))||'</montoIce>';
              montoIva        :=  '<montoIva>'||TRIM(to_char(c_compras.ccom_valor_iva,'9999990.00'))||'</montoIva>';
            exception when others then
             PV_ERROR:= 'Exception DB 2.1 compra :' || c_compras.ccom_documento || ' ' || sqlerrm;
             rollback;
             return;
            end;

              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,cab_det,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,codSustento,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,tpIdProv,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,idProv,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,tipoComprobante,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,parteRel,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,fechaRegistro,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,establecimiento,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,puntoEmision,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,secuencial,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,fechaEmision,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,autorizacion,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,baseNoGraIva,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,baseImponible,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,baseImpGrav,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,baseImpExe,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,montoIce,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,montoIva,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;

              --- saca los datos de la retencion relacionados por el numero de factura.
              -- aqui hay que hacer un for y ver si ret_clase='801' Or ret_clase = '803' Or ret_clase = '805' Or ret_clase = '813' entonces corresponde a servicios
              -- caso contrario corresponde a bienes
              montoIvaServicios:=0;
              montoIvaBienes:=0;
              --valorRetBienes:=0;
              tiene_iva:=0;
              
              valorRetServicios20:=0;
              valorRetServicios70:=0;
              valorRetServicios100:=0;
              valorRetBienes10:=0;
              valorRetBienes30:=0;
            exception when others then
             PV_ERROR:= 'Exception DB 1.1 ' || sqlerrm;
             rollback;
             return;
            end;
            
            
            begin
            for c_reten_iva in (select ret_tipo,ret_clase,ret_base,ret_porcentaje,(round((ret_base*ret_porcentaje)/100,2)) as valor_retenido
                                from con_cabecera_retenciones a, con_detalle_retenciones b
                                where ret_tipo='RI'
                                AND substr(ret_factura,1,3)=c_compras.ccom_num_fac_establ
                                and substr(ret_factura,5,3)=c_compras.ccom_num_fac_puntoemite
                                and substr(ret_factura,-9,10)=c_compras.ccom_num_fac_secuencia
                                and a.com_numero=c_compras.com_numero
                                and a.codigo_sucursal=c_compras.codigo_sucursal
                                and a.codigo_agencia=c_compras.codigo_empresa
                                and a.codigo_empresa=PN_CODIGO_EMPRESA
                                and a.per_codigo = b.per_codigo
                                and a.per_codigo=ano
                                and a.ret_numero=b.ret_numero
                                and a.codigo_sucursal=b.codigo_sucursal
                                and a.codigo_agencia=b.codigo_agencia
                                and a.codigo_empresa=b.codigo_empresa
                                and  a.RET_estado='N') ---***)
            loop
                --SERVICIOS            
                if c_reten_iva.ret_clase='10' OR c_reten_iva.ret_clase='801' Or c_reten_iva.ret_clase='805' or c_reten_iva.ret_clase = '803' Or c_reten_iva.ret_clase = '813' then -- servicios
                    tiene_iva:=1;
                    montoIvaServicios:=c_reten_iva.ret_base;
                    if c_reten_iva.ret_porcentaje = 20 then
                      valorRetServicios20:=nvl(c_reten_iva.valor_retenido,'0');
                    end if;
                    if c_reten_iva.ret_porcentaje = 70 then
                      valorRetServicios70:=nvl(c_reten_iva.valor_retenido,'0');
                    end if;
                    if c_reten_iva.ret_porcentaje = 100 then
                      valorRetServicios100:=nvl(c_reten_iva.valor_retenido,'0');
                    end if;
                else -- BIENES
                    tiene_iva:=1;
                    montoIvaBienes:=c_reten_iva.ret_base;
                    if c_reten_iva.ret_porcentaje = 10 then
                      valorRetBienes10:=nvl(c_reten_iva.valor_retenido,'0');
                    end if;
                    if c_reten_iva.ret_porcentaje = 30 then
                      valorRetBienes30:=nvl(c_reten_iva.valor_retenido,'0');
                    end if;
                end if;
            end loop;
            exception when others then
             PV_ERROR:= 'Exception DB 1.2 ' || sqlerrm;
             rollback;
             return;
            end;
            
            -- cuando no tiene retencion del IVA.
            if tiene_iva=0 then
              montoIvaBienes:=round((c_compras.ccom_valorbienes+c_compras.ccom_valoractivosfijos)*12/100,2);
              montoIvaServicios:=round((c_compras.ccom_valorservicios+c_compras.ccom_valorreembolso)*12/100,2);
            end if;
              
            valRetBien10    := '<valRetBien10>'||TRIM(to_char(nvl(valorRetBienes10,'0'),'9999990.00'))||'</valRetBien10>';
            valRetServ20 := '<valRetServ20>'||TRIM(to_char(nvl(valorRetServicios20,'0'),'9999990.00'))||'</valRetServ20>';
            valorRetBienes    := '<valorRetBienes>'||TRIM(to_char(nvl(valorRetBienes30,'0'),'9999990.00'))||'</valorRetBienes>';
            valorRetServicios := '<valorRetServicios>'||TRIM(to_char(nvl(valorRetServicios70,'0'),'9999990.00'))||'</valorRetServicios>';
            valRetServ100 := '<valRetServ100>'||TRIM(to_char(nvl(valorRetServicios100,'0'),'9999990.00'))||'</valRetServ100>';
            totbasesImpReemb:='<totbasesImpReemb>0.00</totbasesImpReemb>';

              
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,valRetBien10,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,valRetServ20,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,valorRetBienes,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<valRetServ50>0.00</valRetServ50>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,valorRetServicios,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,valRetServ100,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,totbasesImpReemb,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;

            --Informacion del Pago
            pagoLocExt    := '<pagoLocExt>'||nvl(c_compras.ccom_pagoLocExt,'01')||'</pagoLocExt>';
            paisEfecPago    := '<paisEfecPago>'||nvl(c_compras.ccom_paisEfecPago,'NA')||'</paisEfecPago>';
            aplicConvDobTrib := '<aplicConvDobTrib>'||nvl(c_compras.ccom_aplicConvDobTrib,'NA')||'</aplicConvDobTrib>';
            pagExtSujRetNorLeg := '<pagExtSujRetNorLeg>'||nvl(c_compras.ccom_pagExtSujRetNorLeg,'NA')||'</pagExtSujRetNorLeg>';
            --pagoRegFis := '<pagoRegFis>NA</pagoRegFis>';

            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<pagoExterior>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,pagoLocExt,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,paisEfecPago,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,aplicConvDobTrib,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,pagExtSujRetNorLeg,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            --insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,pagoRegFis,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'</pagoExterior>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              
            Lv_docModificado_dat    :=null;
            Lv_estabModificado_dat  :=null;
            Lv_ptoEmiModificado_dat :=null;
            Lv_secModificado_dat    :=null;
            Lv_autModificado_dat    :=null;
            Lv_docModificado    :=null;
            Lv_estabModificado  :=null;
            Lv_ptoEmiModificado :=null;
            Lv_secModificado    :=null;
            Lv_autModificado    :=null;         
    
            --Datos de la compra reversada
            --solamente cuando es reversion (nota de credito)
            if TRIM(TO_CHAR(c_compras.codigo_tipo_comprobante,'00'))='04' then 
                  begin
                    SELECT TRIM(TO_CHAR(codigo_tipo_comprobante,'00')),ccom_num_fac_establ,ccom_num_fac_puntoemite,ccom_num_fac_secuencia,ccom_num_autoriza_sri_fact 
                    into Lv_docModificado_dat,Lv_estabModificado_dat,Lv_ptoEmiModificado_dat,Lv_secModificado_dat,Lv_autModificado_dat
                    FROM COMP_CABECERA_COMPRAS a
                    WHERE CCOM_DOCUMENTO=c_compras.ccom_documento_rev_nc
                    and codigo_empresa=PN_CODIGO_EMPRESA;
                  exception when no_data_found then 
                    Lv_docModificado_dat    :=null;
                    Lv_estabModificado_dat  :=null;
                    Lv_ptoEmiModificado_dat :=null;
                    Lv_secModificado_dat    :=null;
                    Lv_autModificado_dat    :=null;         
                  end;  
                  
                  Lv_docModificado:='<docModificado>'||Lv_docModificado_dat||'</docModificado>';
                  Lv_estabModificado:='<estabModificado>'||Lv_estabModificado_dat||'</estabModificado>';
                  Lv_ptoEmiModificado:='<ptoEmiModificado>'||Lv_ptoEmiModificado_dat||'</ptoEmiModificado>'; 
                  Lv_secModificado:='<secModificado>'||Lv_secModificado_dat||'</secModificado>';
                  Lv_autModificado:='<autModificado>'||Lv_autModificado_dat||'</autModificado>';
        
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,Lv_docModificado,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,Lv_estabModificado,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,Lv_ptoEmiModificado,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,Lv_secModificado,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,Lv_autModificado,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            end if;       
            
            --formas de pago
            if TRIM(TO_CHAR(c_compras.codigo_tipo_comprobante,'00')) NOT IN ('04') then 
                if nvl(c_compras.ccom_total,0)>=1000 then
                  select COUNT(codigo_forma_pago) INTO Ln_formapago from COMP_FORMAS_PAGO_COMPRAS
                                        where ccom_documento=c_compras.ccom_documento
                                        and codigo_empresa=PN_CODIGO_EMPRESA;
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<formasDePago>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  IF Ln_formapago > 0 THEN
                    for c_formasPago in ( select codigo_forma_pago from COMP_FORMAS_PAGO_COMPRAS
                                          where ccom_documento=c_compras.ccom_documento
                                          and codigo_empresa=PN_CODIGO_EMPRESA
                                          order by codigo_forma_pago)
                    loop
                      Lv_codigo_forma_pago:=null;
                      if length(c_formasPago.codigo_forma_pago)=1 then
                        Lv_codigo_forma_pago:='0'||c_formasPago.codigo_forma_pago;
                      else  
                        Lv_codigo_forma_pago:=c_formasPago.codigo_forma_pago;
                      end if; 
                      formaPago := '<formaPago>'||Lv_codigo_forma_pago||'</formaPago>';
                      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,formaPago,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    end loop;
                  ELSE
                      formaPago := '<formaPago>'||'20'||'</formaPago>';
                      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,formaPago,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  END IF;    
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'</formasDePago>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                end if;

                -- saca las retenciones en la fuente        
                tiene_rf:=0;
                
                --REALIZO ESTE FOR PARA IDENTIFICAR SI LA COMPRA TIENE O NO RETENCION
                
                estabRetencion1:=null;
                ptoEmiRetencion1:=null; 
                secRetencion1:=null;
                autRetencion1:=null;
                fechaEmiRet1:=null;

                air_c         := '<air>';
                insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,air_c,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;

                for detalle_compras in (
               /* select distinct(a.ccom_documento) as ccom_documento,
                                               case when b.dcom_ret = 1 then sum(b.dcom_costo_uni)
                                                    when b.dcom_ret = 0 then sum(b.dcom_costo_uni) 
                                                    else 0 end dcom_costo_uni,
                                                    -- b.dcom_ret
                                               case when a.ccom_documento in ( select comp.ccom_documento
                                                                               from coopcrea.comp_cabecera_compras comp
                                                                               where trunc(comp.ccom_fecha_emision) >= trunc(PD_FECHAGENERA_INI)
                                                                               and trunc(comp.ccom_fecha_emision) <= trunc(PD_FECHAGENERA_FIN)
                                                                               and comp.ccom_documento in (select ccom_documento from coopcrea.comp_detalle_compras
                                                                                                           where dcom_ret='1')
                                                                               and comp.ccom_documento not in (select rt.ccom_documento from coopcrea.con_cabecera_retenciones rt)
                                                                             ) 
                                                then 0
                                                else to_number(b.dcom_ret) end dcom_ret 
                                                                                            
                                        from comp_cabecera_compras a, comp_detalle_compras b
                                        where  a.codigo_empresa = b.codigo_empresa
                                        and a.codigo_agencia = b.codigo_agencia
                                        and a.codigo_sucursal = b.codigo_sucursal
                                        and a.ccom_documento = b.ccom_documento
                                        and a.bod_codigo = b.bod_codigo
                                        and    trunc(a.ccom_fecha_registro) >= trunc(PD_FECHAGENERA_INI)
                                        and    trunc(a.ccom_fecha_registro) <= trunc(PD_FECHAGENERA_FIN)
                                        and    ccom_estado <> 'A'
                                        AND    a.CCOM_DOCUMENTO=c_compras.CCOM_DOCUMENTO
                                        
                                        group by a.ccom_documento, b.dcom_ret*/
                			select case when b.dcom_ret = 1 then sum(b.dcom_costo_uni)
                                               when b.dcom_ret = 0 then sum(b.dcom_costo_uni)
                                               else 0 end dcom_costo_uni,b.dcom_ret
							from comp_cabecera_compras a, comp_detalle_compras b
							where  a.codigo_empresa = b.codigo_empresa
							and a.codigo_agencia = b.codigo_agencia
							and a.codigo_sucursal = b.codigo_sucursal
							and a.ccom_documento = b.ccom_documento
							and a.bod_codigo = b.bod_codigo
							and    trunc(a.ccom_fecha_registro) >= trunc(PD_FECHAGENERA_INI)
							and    trunc(a.ccom_fecha_registro) <= trunc(PD_FECHAGENERA_FIN)
							and    ccom_estado <> 'A'
							AND    a.CCOM_DOCUMENTO=c_compras.CCOM_DOCUMENTO
							group by b.dcom_ret
                )
                                        
                loop
                   --  lv_ccom_documento := detalle_compras.ccom_documento;
                                        
                    if  detalle_compras.dcom_ret=1 then
                         
                          
                          for c_reten_fuente in (select ret_tipo,ret_clase,ret_base,ret_porcentaje,(round((ret_base*ret_porcentaje)/100,2)) as valor_retenido
                                                from con_cabecera_retenciones a, con_detalle_retenciones b
                                                where ret_tipo='RF'
                                                AND substr(ret_factura,1,3)=c_compras.ccom_num_fac_establ
                                                and substr(ret_factura,5,3)=c_compras.ccom_num_fac_puntoemite
                                                and substr(ret_factura,-9,10)=c_compras.ccom_num_fac_secuencia
                                                and a.com_numero=c_compras.com_numero
                                                and a.codigo_sucursal=c_compras.codigo_sucursal
                                                and a.codigo_agencia=c_compras.codigo_agencia
                                                and a.codigo_empresa=PN_CODIGO_EMPRESA
                                                and a.per_codigo = b.per_codigo
                                                and a.per_codigo=ano
                                                and a.ret_numero=b.ret_numero
                                                and a.codigo_sucursal=b.codigo_sucursal
                                                and a.codigo_agencia=b.codigo_agencia
                                                and a.codigo_empresa=b.codigo_empresa
                                                AND A.RET_ESTADO='N') ---***)
                          loop
                              tiene_rf:=1;
                              detalleAir_c  := '<detalleAir>';
                              codRetAir     := '<codRetAir>'||c_reten_fuente.ret_clase||'</codRetAir>';
                              baseImpAir    := '<baseImpAir>'||TRIM(to_char(c_reten_fuente.ret_base,'9999990.00'))||'</baseImpAir>';
                              porcentajeAir := '<porcentajeAir>'||TRIM(to_char(c_reten_fuente.ret_porcentaje,'9999990.00'))||'</porcentajeAir>';
                              valRetAir     := '<valRetAir>'||TRIM(to_char(c_reten_fuente.valor_retenido,'9999990.00'))||'</valRetAir>';
                              detalleAir_d  := '</detalleAir>';
                                        
                              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalleAir_c,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,codRetAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,baseImpAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,porcentajeAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,valRetAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalleAir_d,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                          end loop;
                    else  --CUANDO SON COMPRAS QUE NO TIENEN RETENCION0
                        /*  if  ( detalle_compras.ccom_documento <> lv_ccom_documento ) then*/
                                detalleAir_c  := '<detalleAir>';
                                codRetAir     := '<codRetAir>'||332||'</codRetAir>';--CUANDO NO TIENE RETENCION
                                baseImpAir    := '<baseImpAir>'||TRIM(to_char(round(detalle_compras.dcom_costo_uni,2),'9999990.00'))||'</baseImpAir>';
                                porcentajeAir := '<porcentajeAir>0.00</porcentajeAir>';
                                valRetAir     := '<valRetAir>0.00</valRetAir>';
                                detalleAir_d  := '</detalleAir>';
                                    
                                insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalleAir_c,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                                insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,codRetAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                                insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,baseImpAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                                insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,porcentajeAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                                insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,valRetAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                                insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalleAir_d,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                        /*  end if;         */               
                    end if;   
                end loop;
                
                air_d         := '</air>';
                insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,air_d,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                
                if tiene_rf=1 then
                  --DATOS DEL ESTABLECIMIENTO
                  estabRetencion1:=null;
                  ptoEmiRetencion1:=null; 
                  secRetencion1:=null;
                  autRetencion1:=null;
                  fechaEmiRet1:=null;
                  Lv_num_autorizacion_Ret:=null;
                  Ld_Ret_fecha:=null;
                                
                  begin
                    select nvl(num_autorizacion_retencion,'0000000000'),ret_fecha,
                          substr(a.numero_retencion_documento ,1,3),
                          substr(a.numero_retencion_documento, 4,3),
                          substr(a.numero_retencion_documento, 7,10) 
                    into  Lv_num_autorizacion_Ret,Ld_Ret_fecha,estabRetencion,ptoEmiRetencion,secRetencion
                    from con_cabecera_retenciones a
                    where substr(ret_factura,1,3)=c_compras.ccom_num_fac_establ
                    and substr(ret_factura,5,3)=c_compras.ccom_num_fac_puntoemite
                    and substr(ret_factura,-9,10)=c_compras.ccom_num_fac_secuencia
                    and a.com_numero=c_compras.com_numero
                    and a.codigo_sucursal=c_compras.codigo_sucursal
                    and a.codigo_agencia=c_compras.codigo_agencia
                    and a.codigo_empresa=PN_CODIGO_EMPRESA
                    and a.per_codigo=ano
                    AND A.RET_ESTADO='N';
                    ln_no_tiene_retencion:=1;
                    Lv_Ret_fecha:=to_char(Ld_Ret_fecha,'dd/mm/yyyy');
                  exception when no_data_found then
                    ln_no_tiene_retencion:=0;
                  end;

                  estabRetencion1:='<estabRetencion1>'||estabRetencion||'</estabRetencion1>';
                  ptoEmiRetencion1:='<ptoEmiRetencion1>'||ptoEmiRetencion||'</ptoEmiRetencion1>'; 
                  secRetencion1:='<secRetencion1>'||secRetencion||'</secRetencion1>';
                  autRetencion1:='<autRetencion1>'||Lv_num_autorizacion_Ret||'</autRetencion1>';
                  fechaEmiRet1:='<fechaEmiRet1>'||Lv_Ret_fecha||'</fechaEmiRet1>';
                                
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,estabRetencion1,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,ptoEmiRetencion1,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,secRetencion1,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,autRetencion1,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                  insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,fechaEmiRet1,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                end if;
            end if;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalle,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          ELSE
            PV_ERROR:=('Error: Existe elaborado mas de una Retencion en la Factura..  #DOC.COMPRA.'||c_compras.CCOM_DOCUMENTO||'FECHA_COMPRA.'||c_compras.CCOM_FECHA_REGISTRO||' Comprobante: '||c_compras.com_numero||'    '||'Proveedor: '||c_compras.prov_codigo||'    '||'# Factura: '||c_compras.ccom_documento||'    '||'Sucursal: '||c_compras.codigo_sucursal);
          END IF;
        end loop;
        insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,cab4det,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      exception when others then
        PV_ERROR:= 'Exception BD 1 : ' || sqlerrm;
        rollback;
        return;
      end;  

      --=====================================================================================
      --ventas
      --=====================================================================================
      
      IF Ln_TotalVentas > 0 THEN
        insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<ventas>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      
        FOR VENTAS IN ( SELECT SUM(IVA) baseImpGrav,SUM(IVA0) baseNoGraIva,
                        max(documento)documento,tipoidentificacioncomprador tpIdCliente,identificacioncomprador idCliente,'NO' parteRelVtas, 
                        MAX(razonsocialcomprador) denoCli, MAX(tipoComprobante)tipoComprobante,COUNT(numeroComprobantes)numeroComprobantes, 
                        MAX(baseImponible)baseImponible,SUM(valoriva) montoIva,SUM(valorice) montoIce,
                        SUM(valorRetIva)valorRetIva,SUM(valorRetRenta)valorRetRenta
                        FROM
                        (
                            select 
                            CASE WHEN TARIFAIVA>0 THEN D.baseimponibleiva ELSE 0 END IVA,
                            CASE WHEN TARIFAIVA=0 THEN D.baseimponibleiva ELSE 0 END IVA0,
                            c.documento ,c.tipoidentificacioncomprador,c.identificacioncomprador,'NO' parteRelVtas, 
                            c.razonsocialcomprador , decode(c.documento,'01','18','04') tipoComprobante,0 numeroComprobantes, 
                            0 baseNoGraIva,0 baseImponible,d.baseimponibleiva ,d.valoriva,d.valorice ,
                            0 valorRetIva,0 valorRetRenta
                            from cc_elec_cabeceran c, cc_elec_detalle d
                            where c.ruc_empresa=d.ruc_empresa
                            and c.ambiente=d.ambiente
                            and c.documento=d.documento
                            and c.establecimiento=d.establecimiento
                            and c.puntoemision=d.puntoemision
                            and c.secuencial=d.secuencial
                            and trunc(c.fechaemision) BETWEEN trunc(PD_FECHAGENERA_INI) AND TRUNC(PD_FECHAGENERA_FIN)
                            and c.ambiente=2
                            --AND C.identificacioncomprador='0103346946'
                            --AND 1=2
                            ) TAB
                        GROUP BY documento,tipoidentificacioncomprador,identificacioncomprador)
        LOOP    
            BEGIN
              SELECT nvl(count(documento),0) into ventas.numeroComprobantes FROM CC_ELEC_CABECERAN
              where trunc(fechaemision) between trunc(PD_FECHAGENERA_INI) and trunc(PD_FECHAGENERA_FIN)
              and tipoidentificacioncomprador=ventas.tpIdCliente
              and identificacioncomprador=ventas.idCliente
              and ambiente=2;
            EXCEPTION WHEN NO_DATA_FOUND THEN
              ventas.numeroComprobantes:=0;
            END;
                        
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<detalleVentas>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<tpIdCliente>'||ventas.tpIdCliente ||'</tpIdCliente>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<idCliente>'||ventas.idCliente||'</idCliente>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            if ventas.tpIdCliente not in ('07') and ventas.idCliente not in ('9999999999999') then
               insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<parteRelVtas>'||ventas.parteRelVtas||'</parteRelVtas>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            end if;
            if ventas.tpIdCliente='06' then
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<tipoCliente>01</tipoCliente>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<denoCli>'||ventas.denoCli||'</denoCli>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            end if;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<tipoComprobante>'||ventas.tipoComprobante||'</tipoComprobante>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<tipoEmision>F</tipoEmision>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<numeroComprobantes>'||ventas.numeroComprobantes||'</numeroComprobantes>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<baseNoGraIva>0.00</baseNoGraIva>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<baseImponible>'||TRIM(to_char(ventas.baseNoGraIva,'9999990.00'))||'</baseImponible>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            --insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<baseNoGraIva>'||TRIM(to_char(ventas.baseNoGraIva,'9999990.00'))||'</baseNoGraIva>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            --insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<baseImponible>'||TRIM(to_char(ventas.baseImponible,'9999990.00'))||'</baseImponible>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<baseImpGrav>'||TRIM(to_char(ventas.baseImpGrav,'9999990.00'))||'</baseImpGrav>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<montoIva>'||TRIM(to_char(ventas.montoIva,'9999990.00'))||'</montoIva>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<montoIce>'||TRIM(to_char(ventas.montoIce,'9999990.00'))||'</montoIce>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<valorRetIva>'||TRIM(to_char(ventas.valorRetIva,'9999990.00'))||'</valorRetIva>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<valorRetRenta>'||TRIM(to_char(ventas.valorRetRenta,'9999990.00'))||'</valorRetRenta>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            if ventas.tipoComprobante=18 then
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<formasDePago>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||chr(9)||'<formaPago>20</formaPago>' ,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'</formasDePago>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            end if;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'</detalleVentas>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
        END LOOP;
        insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'</ventas>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
        
        insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'<ventasEstablecimiento>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
        
        for totalventasEstab in ( select c.establecimiento codEstab, SUM(d.baseimponibleiva) ventasEstab
                                  from cc_elec_cabeceran c, cc_elec_detalle d
                                  where c.ruc_empresa=d.ruc_empresa
                                  and c.ambiente=d.ambiente
                                  and c.documento=d.documento
                                  and c.establecimiento=d.establecimiento
                                  and c.puntoemision=d.puntoemision
                                  and c.secuencial=d.secuencial
                                  and trunc(c.fechaemision) between trunc(PD_FECHAGENERA_INI) and trunc(PD_FECHAGENERA_FIN)
                                  and c.ambiente=2
                                  and to_number(c.documento) NOT IN (4)
                                  group by c.establecimiento
                                  order by c.establecimiento)
        loop
            Ln_TotventasEstabNC:=0;
            select nvl(SUM(d.baseimponibleiva),0) into Ln_TotventasEstabNC
            from cc_elec_cabeceran c, cc_elec_detalle d
            where c.ruc_empresa=d.ruc_empresa
            and c.ambiente=d.ambiente
            and c.documento=d.documento
            and c.establecimiento=d.establecimiento
            and c.puntoemision=d.puntoemision
            and c.secuencial=d.secuencial
            and trunc(c.fechaemision) between trunc(PD_FECHAGENERA_INI) and trunc(PD_FECHAGENERA_FIN)
            and c.ambiente=2
            and c.establecimiento=totalventasEstab.codEstab
            and to_number(c.documento)=4;

            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<ventaEst>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<codEstab>'||totalventasEstab.codEstab||'</codEstab>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<ventasEstab>'||TRIM(to_char(totalventasEstab.ventasEstab-Ln_TotventasEstabNC,'9999990.00'))||'</ventasEstab>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||chr(9)||'<ivaComp>0.00</ivaComp>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'</ventaEst>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      
        end loop;   
        insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'</ventasEstablecimiento>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      END IF;   
      --=====================================================================================
      --rendimientos financieros PLAZOS FIJOS, AHORROS A LA VISTA
      --=====================================================================================
      
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'<rendFinancieros>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;  

      FOR consulta IN (select cedula ced,max(codigo_socio)codigo_socio,max(CODIGO_IDENTIFICACION)CODIGO_IDENTIFICACION,sum(saldo_cuenta) saldo_cuenta,sum(provision_cuenta)provision_cuenta 
                       from  COMP_CAPTACIONES_TEMP 
                       --where cedula='1600064834345234523'
                       group by cedula
                       --having count(cedula)=1
                       having count(cedula)>=1
                       order by cedula)
      LOOP    
          LV_CEDULA:=consulta.ced;
          LV_CODIGO_IDENTIFICACION:=consulta.codigo_identificacion;
          LN_CODIGO_SOCIO:=consulta.codigo_socio;
          
          IF (CONSULTA.CODIGO_IDENTIFICACION IN ('C','O')) THEN
            LV_RETENIDO:=13;
          ELSIF (CONSULTA.CODIGO_IDENTIFICACION in('P','F')  )THEN
            LV_RETENIDO:=14;
          ELSIF (CONSULTA.CODIGO_IDENTIFICACION='R') THEN
            LV_RETENIDO:=12;
          END IF;       
          begin
           /* select mcli_nombres||' '||mcli_apellido_pat||' '||mcli_apellido_mat into lv_nombres from socios
            where codigo_socio=consulta.codigo_socio;*/
            SELECT case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                   else pnn.razon_social end
            INTO lv_nombres 
            FROM VIMACOOP.pers_personas p 
                 left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                 left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
            WHERE p.codigo_persona = consulta.codigo_socio;
            lv_nombres := trim(replace( (lv_nombres),upper(CHR(241)),'N')) ;
          exception when no_data_found then
            lv_nombres:=null;
          end;
                                
          IF (LV_CODIGO_IDENTIFICACION IN ('C','O')) THEN
            LV_RETENIDO:=13;
            IF (LV_CODIGO_IDENTIFICACION='C') THEN
              P_VALIDA_CEDULA_RUC(LV_CEDULA,LV_HABILITADO,LV_CODIGO_eRROR);                                   
              IF (LV_HABILITADO='N') THEN
                --LN_BOTON:=F_MOSTRAR_ALERTA(LV_CEDULA||'. Codigo_Socio:'||LN_CODIGO_SOCIO);                    
                begin 
                  /*SELECT to_number(TRUNC(current_date)-SING_FECNACI)/365
                  INTO LN_EDAD
                  FROM SOCIOS_SOLISOC_PERS_NATURAL
                  WHERE CODIGO_SOCIO=LN_CODIGO_SOCIO;*/
                  SELECT to_number(trunc(current_date)- pn.fecha_nacimiento)/365
                  INTO ln_edad
                  FROM VIMACOOP.pers_personas p
                       left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                       left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                  WHERE p.codigo_persona = ln_codigo_socio;                  
                exception when others then
                  null;
                  --PV_ERROR:='El socio no es persona natural,  consta como persona juridica.. Actualice la informacion de la identificacion por el RUC. Codigo_socio: '||LN_CODIGO_SOCIO;
                  --return;
                end;                      
    
                IF (LN_EDAD<18) THEN
                  BEGIN
                    /*SELECT SING_CEDULA_REPRESENTANTE
                    INTO LV_CEDULA
                    FROM SOCIOS_SOLISOC_PERS_NATURAL
                    WHERE CODIGO_SOCIO=LN_CODIGO_SOCIO; */  
                    SELECT 
                          ( select prp.numero_identificacion
                            from VIMACOOP.pers_personas prp 
                            where prp.codigo_persona  = rp.codigo_persona
                            and rownum = 1)
                    INTO lv_cedula
                    FROM VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona       = p.codigo_persona
                        left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                        left join VIMACOOP.Pers_Representantes rp on rp.codigo_persona_repres   = p.codigo_persona
                             and rp.codigo_tipo_representante = 1 and rp.estado = 1 
                    WHERE p.codigo_persona = ln_codigo_socio;
                                                                          
                  exception when others then
                    PV_ERROR:='Socio es menor de edad y no cuenta con la cedula del representante. Actualice la informacion del representante en el campo de la identificacion. Codigo_socio: '||LN_CODIGO_SOCIO;
                    return;
                  END;
                END IF;
              END IF;
            ELSIF(LV_CODIGO_IDENTIFICACION='O') THEN
              begin
                /*SELECT SING_CEDULA_REP1
                INTO  LV_CEDULA
                FROM SOCIOS_SOLISOC_PERS_INFORMALES
                WHERE CODIGO_SOCIO=LN_CODIGO_SOCIO;*/
                SELECT 
                      ( select prp.numero_identificacion
                        from VIMACOOP.pers_personas prp 
                        where prp.codigo_persona  = rp.codigo_persona
                        and rownum = 1)
                INTO lv_cedula
                FROM VIMACOOP.pers_personas p
                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona       = p.codigo_persona
                    left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    left join VIMACOOP.Pers_Representantes rp on rp.codigo_persona_repres   = p.codigo_persona
                         and rp.codigo_tipo_representante = 1 and rp.estado = 1 
                WHERE p.codigo_persona = ln_codigo_socio;    

              exception when others then
                --PV_ERROR:='No existe la cedula del representante 1. Codigo_socio: '||LN_CODIGO_SOCIO;
                --return;
                null;
              END;
            END IF;
          ELSIF (LV_CODIGO_IDENTIFICACION IN ('P','F')) THEN
            LV_RETENIDO:=14;
          ELSIF (LV_CODIGO_IDENTIFICACION='R') THEN
            LV_RETENIDO:=12;
          END IF;           
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'<detalleRendFinancieros>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<retenido>'||LV_RETENIDO||'</retenido>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,CHR(9)||CHR(9)||'<idRetenido>'||lv_cedula||'</idRetenido>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<parteRelFid>NO</parteRelFid>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          if LV_RETENIDO='14' then
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<tipoRete>01</tipoRete>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<denoBenefi>'||lv_nombres||'</denoBenefi>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          end if;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'<ahorroPN>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<totalDep>'||TRIM(to_char(consulta.saldo_cuenta,'9999990.00'))||'</totalDep>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<rendGen>'||TRIM(to_char(consulta.provision_cuenta,'9999990.00'))||'</rendGen>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'</ahorroPN>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
    
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'<ctaExenta>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<totalDep>0.00</totalDep>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||chr(9)||'<rendGen>0.00</rendGen>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'</ctaExenta>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          
          --verifico si es q existe retencion 323E
          begin
    /*        SELECT count(nvl(RE.CODIGO_PLAZO,0)) into Ln_tiene_retencion_rend_323E
            FROM CAJA_REGISTRA_PAGO_INTERES RE,CAPTA_CERTIFICADOS_DEPOSITO PL,SOCIOS CL
            WHERE PL.CODIGO_PLAZO=RE.CODIGO_PLAZO
            AND PL.CODIGO_PRODUCTO=2
            AND cl.codigo_socio=pl.codigo_socio
            AND RE.RETENCION_IMP_RENTA>0
            and re.total>0
            and nro_comprobante is not null
            and nro_autorizacion_sri is not null
            --AND TR.NUM_IDENTIFICACION='0104395884'
            AND TRUNC(RE.FECHA_PAGO) BETWEEN TRUNC(PD_FECHAGENERA_INI) AND TRUNC(PD_FECHAGENERA_FIN)
            AND trim(cl.Mcli_Numero_Id)=trim(CONSULTA.CED);*/
            -----------------
            /*SELECT count(nvl(RE.CODIGO_PLAZO,0)) into Ln_tiene_retencion_rend_323E   
              FROM CAJA_REGISTRA_PAGO_INTERES RE,CAPTA_CERTIFICADOS_DEPOSITO PL,SOCIOS CL,CAPTA_TRANSFERENCIA_CERTDEP tr
              WHERE PL.CODIGO_PLAZO=RE.CODIGO_PLAZO
              AND PL.CODIGO_PRODUCTO=2
              AND tr.codigo_plazo(+)=pl.codigo_plazo
              AND cl.codigo_socio=pl.codigo_socio
              AND RE.RETENCION_IMP_RENTA>0
              and re.total>0
              and nro_comprobante is not null
              and nro_autorizacion_sri is not null
              AND TRUNC(RE.FECHA_PAGO) BETWEEN TRUNC(PD_FECHAGENERA_INI) AND TRUNC(PD_FECHAGENERA_FIN)
              AND NVL(tr.num_identificacion,cl.Mcli_Numero_Id) =trim(CONSULTA.CED);*/
              SELECT count(nvl(re.codigo_plazo,0)) 
              INTO ln_tiene_retencion_rend_323e   
              FROM caja_registra_pago_interes re
                   left join capta_certificados_deposito pl on pl.codigo_plazo = re.codigo_plazo
                   left join VIMACOOP.pers_personas p on p.codigo_persona = pl.codigo_socio
                   left join capta_transferencia_certdep tr on tr.codigo_plazo = pl.codigo_plazo
              WHERE pl.codigo_producto    = 2
              AND re.retencion_imp_renta  > 0
              AND re.total                > 0
              AND nro_comprobante      is not null
              AND nro_autorizacion_sri is not null
              AND trunc(re.fecha_pago) between trunc(pd_fechagenera_ini) and trunc(pd_fechagenera_fin)
              AND nvl(tr.num_identificacion, p.numero_identificacion) = trim(consulta.ced);                            
            ---------------------
            
          exception when no_data_found then
            Ln_tiene_retencion_rend_323E:=0;
          end;

          --verifico si es q existe retencion 323B1
          begin
            /*SELECT DISTINCT count(nvl(RE.Codigo_Movimiento,0)) into Ln_tiene_retencion_rend_323B1
            FROM Capta_Registra_Pago_Interes RE, SOCIOS CL
            WHERE RE.Codigo_Socio=CL.Codigo_Socio
            and sing_tipopersona=2
            AND RE.RETENCION_IMP_RENTA>0
            and re.total>0
            and estado='G'
            AND TRUNC(RE.FECHA_PAGO) BETWEEN TRUNC(PD_FECHAGENERA_INI) AND TRUNC(PD_FECHAGENERA_FIN)
            AND trim(cl.Mcli_Numero_Id)=trim(CONSULTA.CED);*/    
            SELECT distinct count(nvl(re.codigo_movimiento,0)) 
            INTO ln_tiene_retencion_rend_323b1
            FROM capta_registra_pago_interes re
                 inner join VIMACOOP.pers_personas p on p.codigo_persona = re.codigo_socio
            WHERE p.codigo_tipo_persona = 2
            AND re.retencion_imp_renta  > 0
            AND re.total                > 0
            AND estado                  = 'G'
            AND trunc(re.fecha_pago) between trunc(pd_fechagenera_ini) and trunc(pd_fechagenera_fin)
            AND trim(p.numero_identificacion) = trim(consulta.ced);                
          exception when no_data_found then
            Ln_tiene_retencion_rend_323B1:=0;
          end;
             
          if Ln_tiene_retencion_rend_323E > 0 OR Ln_tiene_retencion_rend_323B1 > 0 then
	            insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'<retenciones>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            
              if Ln_tiene_retencion_rend_323E>0 then
        
                --================================
                --retenciones 323E ==============
                /*FOR impuesto_renta IN (SELECT DISTINCT RE.CODIGO_PLAZO,
                                      RE.RETENCION_IMP_RENTA, RE.interes_acreditado, TRUNC(RE.FECHA_PAGO) FECHA_PAGO,
                                      PL.CAPITAL ,NVL(NVL(tr.num_identificacion,cl.Mcli_Numero_Id),SI.SING_CEDULA_REP1) cedula
                                      ,pl.codigo_sucursal,cl.codigo_identificacion,
                                      PL.CODIGO_SOCIO,RE.NRO_COMPROBANTE,RE.NRO_AUTORIZACION_SRI,PL.ESTADO
                                        ,(select codigo_retencion from cc_elec_detalle_reten where establecimiento|| puntoemision|| secuencial = NRO_COMPROBANTE ) CODIGO_RETENCION,
                                        (select porcen_reten from cc_elec_detalle_reten where establecimiento|| puntoemision|| secuencial = NRO_COMPROBANTE ) porcen_reten
                                        FROM CAJA_REGISTRA_PAGO_INTERES RE,CAPTA_CERTIFICADOS_DEPOSITO PL,CAPTA_TRANSFERENCIA_CERTDEP tr,
                                        SOCIOS CL,SOCIOS_SOLISOC_PERS_INFORMALES SI
                                        WHERE PL.CODIGO_PLAZO=RE.CODIGO_PLAZO
                                        AND PL.CODIGO_PRODUCTO=2
                                        AND tr.codigo_plazo(+)=pl.codigo_plazo
                                        AND cl.codigo_socio=pl.codigo_socio
                                        AND SI.CODIGO_SOCIO(+)=PL.CODIGO_SOCIO
                                        AND RE.RETENCION_IMP_RENTA>0
                                        and re.total>0
                                        and nro_comprobante is not null
                                        and nro_autorizacion_sri is not null
                                        --AND TR.NUM_IDENTIFICACION='0104395884'
                                        AND TRUNC(RE.FECHA_PAGO) BETWEEN TRUNC(PD_FECHAGENERA_INI) AND TRUNC(PD_FECHAGENERA_FIN)
                                        AND NVL(NVL(tr.num_identificacion,cl.Mcli_Numero_Id),SI.SING_CEDULA_REP1)=CONSULTA.CED)*/
                FOR impuesto_renta IN ( SELECT   distinct re.codigo_plazo,
                                                 re.retencion_imp_renta, 
                                                 re.interes_acreditado, 
                                          trunc( re.fecha_pago) as fecha_pago,
                                                 pl.capital,
                                            nvl( tr.num_identificacion, p.numero_identificacion) as cedula,
                                                 pl.codigo_sucursal,
                                               ( select tid.abreviado from vimacoop.sifv_tipos_identificaciones tid
                                                 where tid.codigo_tipo_identificacion= p.codigo_tipo_identificacion
                                               ) as codigo_identificacion,
                                                 pl.codigo_socio,
                                                 re.nro_comprobante,
                                                 re.nro_autorizacion_sri,
                                                 pl.estado,
                                               ( select codigo_retencion 
                                                 from  cc_elec_detalle_reten 
                                                 where establecimiento|| puntoemision|| secuencial = nro_comprobante 
                                               ) as codigo_retencion,
                                               ( select porcen_reten 
                                                 from  cc_elec_detalle_reten 
                                                 where establecimiento|| puntoemision|| secuencial = nro_comprobante 
                                               ) as porcen_reten
                                               
                                        FROM caja_registra_pago_interes re
                                             left join capta_certificados_deposito pl on pl.codigo_plazo = re.codigo_plazo
                                             left join capta_transferencia_certdep tr on tr.codigo_plazo = re.codigo_plazo
                                             left join VIMACOOP.pers_personas p on p.codigo_persona = pl.codigo_socio
                                             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = pl.codigo_socio
                                             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = pl.codigo_socio                                        WHERE pl.codigo_producto   = 2
                                        AND re.retencion_imp_renta > 0
                                        AND re.total               > 0
                                        AND nro_comprobante is not null
                                        AND nro_autorizacion_sri is not null
                                        AND trunc(re.fecha_pago) between trunc(pd_fechagenera_ini) and trunc(pd_fechagenera_fin)
                                        AND nvl(tr.num_identificacion, p.numero_identificacion)= consulta.ced 
                                    )                                         
                LOOP
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'<detRet>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                      
                    --Informacion del Pago de rendimientos financieros
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<pagoExterior>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<pagoLocExt>01</pagoLocExt>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<paisEfecPago>NA</paisEfecPago>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<aplicConvDobTrib>NA</aplicConvDobTrib>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<pagExtSujRetNorLeg>NA</pagExtSujRetNorLeg>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    --insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<pagoRegFis>NA</pagoRegFis>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'</pagoExterior>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                      
                    --INFORMACION DEL ESTABLECIMIENTO DE RETENCION
                    estabRetencion:=chr(9)||CHR(9)||'<estabRetencion>'||substr(impuesto_renta.NRO_COMPROBANTE,1,3)||'</estabRetencion>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,estabRetencion,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    ptoEmiRetencion:=chr(9)||CHR(9)||'<ptoEmiRetencion>'||substr(impuesto_renta.NRO_COMPROBANTE,4,3)||'</ptoEmiRetencion>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,ptoEmiRetencion,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    secRetencion:=CHR(9)||CHR(9)||'<secRetencion>'||substr(impuesto_renta.NRO_COMPROBANTE,7,9)||'</secRetencion>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,secRetencion,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    autRetencion:=CHR(9)||CHR(9)||'<autRetencion>'||impuesto_renta.NRO_AUTORIZACION_SRI||'</autRetencion>';     
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,autRetencion,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    fechaEmiRet:=CHR(9)||CHR(9)||'<fechaEmiRet>'||TO_CHAR(IMPUESTO_RENTA.FECHA_PAGO,'DD/MM/YYYY')||'</fechaEmiRet>';      
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,fechaEmiRet,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            
                    airRend:=chr(9)||chr(9)||'<airRend>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,airRend,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    detalleAirRen:=CHR(9)||CHR(9)||chr(9)||'<detalleAirRen>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalleAirRen,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                   --codRetAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<codRetAir>323E</codRetAir>';
                    codRetAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<codRetAir>'||trim(impuesto_renta.CODIGO_RETENCION)||'</codRetAir>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,codRetAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    deposito:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<deposito>'||trim(to_char(impuesto_renta.capital,'9999990.00'))||'</deposito>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,deposito,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    baseImpAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<baseImpAir>'||nvl(trim(to_char(impuesto_renta.interes_acreditado,'9999990.00')),'0.00')||'</baseImpAir>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,baseImpAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    --porcentajeAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<porcentajeAir>2.00</porcentajeAir>'; 
                    porcentajeAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<porcentajeAir>'||trim(impuesto_renta.porcen_reten)||'</porcentajeAir>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,porcentajeAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    valRetAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<valRetAir>'||trim(to_char(impuesto_renta.RETENCION_IMP_RENTA,'9999990.00'))||'</valRetAir>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,valRetAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    detalleAirRen:=CHR(9)||CHR(9)||CHR(9)||'</detalleAirRen>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalleAirRen,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    airRend:=CHR(9)||CHR(9)||'</airRend>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,airRend,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            
                    detRetF:=chr(9)||'</detRet>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detRetF,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
            
                END LOOP;             
              end if;    
              --================================
	            --retenciones 323B1 ==============
              if Ln_tiene_retencion_rend_323B1 > 0 then
                
                /*FOR impuesto_renta_j IN (SELECT DISTINCT RE.Codigo_Movimiento,
                                            RE.RETENCION_IMP_RENTA,RE.interes_acreditado,TRUNC(RE.FECHA_PAGO) FECHA_PAGO,
                                            round((interes_acreditado*100)/RE.Porcentaje_Ret,2) capital, cl.Mcli_Numero_Id cedula,
                                            cl.codigo_sucursal,cl.codigo_identificacion,
                                            CL.CODIGO_SOCIO,
--                                            substr(RE.NRO_COMPROBANTE,3,4)||'00'||substr(RE.NRO_COMPROBANTE,1,2)||substr(RE.NRO_COMPROBANTE,7,10) NRO_COMPROBANTE,
                                            replace (re.NRO_COMPROBANTE,'-', NULL)NRO_COMPROBANTE,
                                            (select numero_autorizacion from Cc_Elec_Cabecera_Reten
                                             where trim(identificacion_retenido)=trim(cl.Mcli_Numero_Id) and sis_pf_codigo_plazo=re.Codigo_Movimiento) NRO_AUTORIZACION_SRI
                                        FROM Capta_Registra_Pago_Interes RE, SOCIOS CL
                                        WHERE RE.Codigo_Socio=CL.Codigo_Socio
                                        and sing_tipopersona=2
                                        AND RE.RETENCION_IMP_RENTA>0
                                        and re.total>0
                                        and estado='G'
                                        AND TRUNC(RE.FECHA_PAGO) BETWEEN TRUNC(PD_FECHAGENERA_INI) AND TRUNC(PD_FECHAGENERA_FIN)
                                        AND trim(cl.Mcli_Numero_Id)=trim(CONSULTA.CED))*/
               FOR impuesto_renta_j IN ( SELECT   distinct re.codigo_movimiento,
                                                  re.retencion_imp_renta,
                                                  re.interes_acreditado,
                                                  trunc(re.fecha_pago)    as fecha_pago,
                                          round(( interes_acreditado*100)/re.porcentaje_ret,2) as capital, 
                                                  p.numero_identificacion as cedula,
                                                   ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)         as codigo_sucursal,
                                                  p.codigo_tipo_identificacion as codigo_identificacion,
                                                  p.codigo_persona        as codigo_socio,
                                         replace( re.nro_comprobante,'-', null ) as nro_comprobante,
                                                ( select numero_autorizacion 
                                                  from cc_elec_cabecera_reten
                                                  where trim(identificacion_retenido) = trim(p.numero_identificacion) 
                                                  and sis_pf_codigo_plazo             = re.codigo_movimiento
                                                ) as nro_autorizacion_sri
                                         FROM capta_registra_pago_interes re
                                              inner join VIMACOOP.pers_personas p on p.codigo_persona = re.codigo_socio
                                              left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = re.codigo_socio
                                         WHERE p.codigo_tipo_persona = 2
                                         AND re.retencion_imp_renta  > 0
                                         AND re.total                > 0
                                         AND estado                  = 'G'
                                         AND trunc(re.fecha_pago) between trunc(pd_fechagenera_ini) and trunc(pd_fechagenera_fin)
                                         AND trim(p.numero_identificacion) = trim(consulta.ced)
                                       )                                         
                LOOP
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,chr(9)||'<detRet>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    
                    --Informacion del Pago de rendimientos financieros
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<pagoExterior>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<pagoLocExt>01</pagoLocExt>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<paisEfecPago>NA</paisEfecPago>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<aplicConvDobTrib>NA</aplicConvDobTrib>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<pagExtSujRetNorLeg>NA</pagExtSujRetNorLeg>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    --insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'<pagoRegFis>NA</pagoRegFis>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,'</pagoExterior>',PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    
                    --INFORMACION DEL ESTABLECIMIENTO DE RETENCION
                    estabRetencion:=chr(9)||CHR(9)||'<estabRetencion>'||substr(impuesto_renta_j.NRO_COMPROBANTE,1,3)||'</estabRetencion>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,estabRetencion,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    ptoEmiRetencion:=chr(9)||CHR(9)||'<ptoEmiRetencion>'||substr(impuesto_renta_j.NRO_COMPROBANTE,4,3)||'</ptoEmiRetencion>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,ptoEmiRetencion,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    secRetencion:=CHR(9)||CHR(9)||'<secRetencion>'||substr(impuesto_renta_j.NRO_COMPROBANTE,7,9)||'</secRetencion>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,secRetencion,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    autRetencion:=CHR(9)||CHR(9)||'<autRetencion>'||impuesto_renta_j.NRO_AUTORIZACION_SRI||'</autRetencion>';     
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,autRetencion,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    fechaEmiRet:=CHR(9)||CHR(9)||'<fechaEmiRet>'||TO_CHAR(impuesto_renta_j.FECHA_PAGO,'DD/MM/YYYY')||'</fechaEmiRet>';      
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,fechaEmiRet,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          
                    airRend:=chr(9)||chr(9)||'<airRend>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,airRend,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    detalleAirRen:=CHR(9)||CHR(9)||chr(9)||'<detalleAirRen>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalleAirRen,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    codRetAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<codRetAir>323B1</codRetAir>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,codRetAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    deposito:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<deposito>'||trim(to_char(impuesto_renta_j.capital,'9999990.00'))||'</deposito>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,deposito,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    baseImpAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<baseImpAir>'||nvl(trim(to_char(impuesto_renta_j.interes_acreditado,'9999990.00')),'0.00')||'</baseImpAir>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,baseImpAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    porcentajeAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<porcentajeAir>2.00</porcentajeAir>'; 
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,porcentajeAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    valRetAir:=CHR(9)||CHR(9)||CHR(9)||CHR(9)||'<valRetAir>'||trim(to_char(impuesto_renta_j.RETENCION_IMP_RENTA,'9999990.00'))||'</valRetAir>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,valRetAir,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    detalleAirRen:=CHR(9)||CHR(9)||CHR(9)||'</detalleAirRen>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalleAirRen,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
                    airRend:=CHR(9)||CHR(9)||'</airRend>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,airRend,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          
                    detRetF:=chr(9)||'</detRet>';
                    insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detRetF,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
          
                END LOOP;
              end if;
              
              retencionesF:=chr(9)||'</retenciones>';
              insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,retencionesF,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;

              --================================  
	          end if;
          detalleRendFinancieros:=chr(9)||'</detalleRendFinancieros>';
          insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,detalleRendFinancieros,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      END LOOP;
    
      rendFinancieros:=chr(9)||'</rendFinancieros>';  
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,rendFinancieros,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      insert into COMP_IMPRESIONES_XML values(PN_CODIGO_EMPRESA,ld_horaimp,'XML',nl,cab_det1,PN_CODIGO_USUARIO,LV_NOMBRE_MAQUINA,0); nl:=nl+1;
      
      UPDATE COMP_IMPRESIONES_XML SET LINEA=replace(linea,'.',' ') where linea like ('%<denoCli>%');
      UPDATE COMP_IMPRESIONES_XML SET LINEA=replace(linea,'.',' ') where linea like ('%<denoBenefi>%');
      UPDATE COMP_IMPRESIONES_XML SET LINEA=replace(linea,'?','N') where linea like ('%<denoCli>%');
      UPDATE COMP_IMPRESIONES_XML SET LINEA=replace(linea,'?','N') where linea like ('%<denoBenefi>%');
      UPDATE COMP_IMPRESIONES_XML SET LINEA=replace(linea,'?','n') where linea like ('%<denoCli>%');
      UPDATE COMP_IMPRESIONES_XML SET LINEA=replace(linea,'?','n') where linea like ('%<denoBenefi>%');
    
      IF PV_ERROR IS NULL THEN
        OPEN C_ATS FOR
        SELECT LINEA FROM COMP_IMPRESIONES_XML ORDER BY NO_LINEA;
        commit;
      ELSE
        ROLLBACK;
      END IF;
    end P_GENERA_ATS;
    --=============================================
    --=============================================
    
    PROCEDURE P_FACTURAS_PEND_PROVEEDOR ( PN_CODIGO_EMPRESA   IN NUMBER,
                                          PN_CODIGO_SUCURSAL  IN NUMBER,
                                          PN_CODIGO_PROVEEDOR IN NUMBER,
                                          C_FACT_PENDIENTES   OUT REF_CURSOR)
    IS
      Ln_valorCancela number(16,2):=0;
    BEGIN

      OPEN C_FACT_PENDIENTES FOR
        SELECT a.CCOM_DOCUMENTO,SUBTOTAL_IVA,SUBTOTAL_SIN_IVA,VALOR_IVA,
               TOTAL_FACTURA,VALOR_TOTAL_RETENCION,VALOR_A_PAGAR,FACTURA,SALDO_A_PAGAR,
               0 Ln_valorCancela
        FROM COMP_PAGOS_CREDITO A,COMP_CABECERA_COMPRAS B
        WHERE A.CCOM_DOCUMENTO = B.CCOM_DOCUMENTO
        AND A.CODIGO_EMPRESA = B.CODIGO_EMPRESA
        AND A.PROV_CODIGO = B.PROV_CODIGO
        AND A.FACTURA=B.CCOM_NUM_FAC_ESTABL||'-'||B.CCOM_NUM_FAC_PUNTOEMITE||'-'||B.CCOM_NUM_FAC_SECUENCIA
        AND B.CCOM_ESTADO NOT IN ('A','C')
        AND A.ESTADO = 'P' --SACO SOLO LOS PENDIENTES
        AND A.CODIGO_EMPRESA = PN_CODIGO_EMPRESA
        AND A.CODIGO_SUCURSAL = PN_CODIGO_SUCURSAL
        AND A.PROV_CODIGO = PN_CODIGO_PROVEEDOR
        ORDER BY A.CCOM_DOCUMENTO;
  
    END P_FACTURAS_PEND_PROVEEDOR;

    --=============================================
    --=============================================

    PROCEDURE P_FORMAS_PAGO_PROVEEEDOR(PN_CODIGO_EMPRESA IN NUMBER,
                                       C_FORMAS_PAGO OUT REF_CURSOR) 
    IS
    BEGIN
      OPEN C_FORMAS_PAGO FOR
      SELECT TIPO_DOC_CODIGO,DESCRIPCION FROM COMP_TIPO_DOC_PAGO
        WHERE CODIGO_EMPRESA = PN_CODIGO_EMPRESA;
    END P_FORMAS_PAGO_PROVEEEDOR;

    --=============================================
    --=============================================

    PROCEDURE P_BANCOS_PAGO_PROVEEEDOR(PN_CODIGO_EMPRESA IN NUMBER,
                                       C_BANCOS          OUT REF_CURSOR) 
    IS
    BEGIN
      OPEN C_BANCOS FOR
        SELECT BAN_CODIGO, CUE_DESCRIPCION,CUE_NUMERO, CUE_CODIGO  
        FROM CON_PLAN
        WHERE (CUE_CODIGO LIKE '1103%'
        OR CUE_CODIGO LIKE '1103%')
        AND PER_CODIGO = TO_CHAR(current_date,'YYYY')
        AND CODIGO_SUCURSAL = 1
        AND CUE_GRUP_MOV = 1
        AND CODIGO_EMPRESA=PN_CODIGO_EMPRESA;
    END P_BANCOS_PAGO_PROVEEEDOR;
    --=============================================
    --=============================================

    PROCEDURE P_CUENTAS_SOCIOS_PROVEEEDOR(PN_CODIGO_EMPRESA     IN NUMBER,
                                          PN_CUEN_NUMERO_CUENTA IN NUMBER,
                                          PN_NOMBRE             IN VARCHAR2,
                                          C_CUENTAS_SOCIOS      OUT REF_CURSOR)
    IS
    BEGIN  
      /*IF LENGTH(PN_CUEN_NUMERO_CUENTA)=0 OR PN_CUEN_NUMERO_CUENTA IS NULL THEN
         OPEN C_CUENTAS_SOCIOS FOR
            SELECT * FROM
            (SELECT A.CODIGO_SOCIO,CASE WHEN A.SING_TIPOPERSONA=1 THEN A.MCLI_APELLIDO_PAT||' '||A.MCLI_APELLIDO_MAT||' '||A.MCLI_NOMBRES ELSE A.MCLI_RAZON_SOCIAL END NOMBRES,B.CUEN_NUMERO_CUENTA
            from SOCIOS A,CAPTA_CUENTAS_SOCIOS B
            WHERE A.codigo_empresa = PN_CODIGO_EMPRESA
            AND A.CODIGO_SOCIO=B.CODIGO_SOCIO
            AND B.CODIGO_PRODUCTO=1)
            WHERE UPPER(nombres) like UPPER((PN_NOMBRE||'%'));
      ELSE
         OPEN C_CUENTAS_SOCIOS FOR
                 SELECT CODIGO_SOCIO,NOMBRES,  CUEN_NUMERO_CUENTA  
                 FROM socios_clientes_cuentas
                 WHERE CODIGO_PRODUCTO = 1
                       AND CODIGO_ESTADO=1                 
                       AND CUEN_NUMERO_CUENTA= PN_CUEN_NUMERO_CUENTA
                       AND CODIGO_EMPRESA=PN_CODIGO_EMPRESA;
      END IF;*/
      IF length(pn_cuen_numero_cuenta)= 0 or pn_cuen_numero_cuenta IS NULL THEN
            
            OPEN C_CUENTAS_SOCIOS FOR
            SELECT * 
            FROM
                 ( select p.codigo_persona as codigo_socio,
                          case when p.codigo_tipo_persona =1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                          else pnn.razon_social 
                          end as nombres,
                          b.cuen_numero_cuenta
                   from capta_cuentas_socios b
                        inner join VIMACOOP.pers_personas p on p.codigo_persona = b.codigo_socio
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = b.codigo_socio
                        left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = b.codigo_socio
                   where b.codigo_producto=1 )
            WHERE upper(nombres) like upper((pn_nombre||'%'));
            
      ELSE
            
            OPEN C_CUENTAS_SOCIOS FOR
            SELECT  ct.codigo_socio, 
                  ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                           else pnn.razon_social end
                    from VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    where p.codigo_persona = ct.codigo_socio
                  ) as nombres,  
                    ct.cuen_numero_cuenta
            FROM  capta_cuentas_socios ct
            WHERE ct.codigo_producto  = 1
            AND ct.codigo_estado      = 1                 
            AND ct.cuen_numero_cuenta = pn_cuen_numero_cuenta
            AND ct.codigo_empresa     = pn_codigo_empresa;
            
      END IF;      
    END P_CUENTAS_SOCIOS_PROVEEEDOR;

    --=============================================
    --=============================================
    -- PROCESO PARA EL PAGO DE LAS FACTURAS DE COMPRA
    --=============================================
    --=============================================

    --=============================================
    --=============================================

    PROCEDURE P_GRABA_PAGO_FACT_PROV( Pn_CodigoEmpresa            in number,
                                      Pn_CodigoSucursal           in number,
                                      Pn_CodigoAgencia            in number,
                                      Pn_CodigoUsuario            in number,
                                      Pv_Codigo_Proveedor         in varchar2,
                                      Pv_Ccom_Documento           in varchar2,
                                      Pv_Num_factura_Cancela      in varchar2,
                                      Pn_ValorOriginalFactura     in number, --valor Total de la factura(valor original)
                                      Pn_ValorSaldoFactura        in number, --El saldo por pagar de la factura
                                      Pn_ValorCancelaFactura      in number, --TOTAL DEL PAGO --El valor Total q va a cancelar por las facturas
                                      Pv_Forma_Pago               in varchar2,
                                      Pv_Cuenta_Contable_Banco    in varchar2,
                                      Pv_Numero_cheque            in varchar2,
                                      Pv_Cuenta_Cheque            in varchar2,
                                      Pv_banco                    in varchar2,
                                      Pv_Num_Cta_banco            in varchar2,
                                      Pv_Observaciones            in varchar2,
                                      Pn_Cuen_Numero_Cuenta       in number,
                                      Pv_Beneficiario_Cheque      in varchar2,
                                      Pn_Saldo                    in out number,
                                      Pn_Secuencia                in out number,
                                      pn_sucursal_pago            in number,
                                      pv_cuenta_plan              in varchar2,
                                      pd_fecha_contable           in date,
                                      Pv_IdentificacionOri        in varchar2,
                                      Pv_ClienteCtaInstFin        in varchar2,
                                      Pv_ClienteNombres           in varchar2,
                                      Pv_CodigoCtaInstBan         in varchar2,
                                      Pv_CodTipCtaInstFin         in varchar2,
                                      Pv_IdentificacionDestino    in varchar2,
                                      Pv_CodOrigenOrdenPago       in varchar2,
                                      Pv_CodConceptoOrdenPago     in varchar2,
                                      Pn_CodTipInstFinanciera     in number,
                                      Pv_Error                    out varchar2)
    is
      Ln_para_pagos           number(16,2):=0;
      Ln_Saldo                number(16,2):=0;
      Ln_valor_cancela        number(16,2):=0;
      Ln_saldo_anticipo       number(16,2):=0;
      Ln_Sucursal_Socio       number:=0;
      Ln_Codigo_socio         number:=0;
      Lv_mcli_numero_id       varchar2(13);
      Ln_NumeroTrx            number:=0;
      ln_valor_pago           number:=0;
      lv_estado               varchar2(1):=null;
      lv_licitud              varchar2(50):=null;
    BEGIN
       --Valida permisos
       p_valida_permisos_opciones(Pn_CodigoUsuario, --pn_codigo_usuario
                                  'M2_PAG_PROV', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
           
        --Ln_para_pagos := NVL(Pn_ValorCancelaFactura,0)+ Ln_saldo_anticipo;
        Ln_para_pagos:=Pn_Saldo;

        if Ln_para_pagos > 0 then --
          --MOD. 18/01/2018 mv.
          if Pn_Secuencia = -1 then 
              begin
                SELECT tipo_doc_numera+1 
                into Pn_Secuencia 
                FROM comp_tipo_documentos
                where tipo_doc_codigo=15
                and codigo_empresa=Pn_CodigoEmpresa;
              exception when no_data_found then
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- No existe la Secuencia del documento de los pagos de proveedores...';
              end;

              begin
                update comp_tipo_documentos 
                set tipo_doc_numera=Pn_Secuencia
                where tipo_doc_codigo=15
                and codigo_empresa=Pn_CodigoEmpresa;
              exception when others then
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al actualizar la Secuencia del documento de los pagos de proveedores...';
                return;
              end;
          end if; --Pn_Secuencia=0
          --FIN MOD 18/01/2018
          

          
            --nuevo saldo
            IF Ln_para_pagos>=Pn_ValorSaldoFactura THEN 
               ln_valor_pago := Pn_ValorSaldoFactura;
               Ln_Saldo:=0;
               lv_estado:='C';
            ELSE
               ln_valor_pago := Ln_para_pagos;
               Ln_Saldo:=Pn_ValorSaldoFactura-ln_valor_pago;
               Lv_estado:='P';
            END IF;            
            --
            begin
              INSERT INTO COMP_PAGOS_FACTURAS ( CCOM_DOCUMENTO,
                                                CODIGO_EMPRESA,
                                                CODIGO_AGENCIA,
                                                CODIGO_SUCURSAL,
                                                CODIGO_USUARIO,
                                                VALOR_A_PAGAR,
                                                FACTURA,
                                                SALDO_A_PAGAR,
                                                PROV_CODIGO,
                                                VALOR_PAGADO,
                                                FECHA_PAGO,
                                                secuencia_pago,
                                                TIPO_DOC_CODIGO, 
                                                ESTADO,
                                                FECHA_CONTABLE,
                                                OBSERVACIONES)
              VALUES
                                                (Pv_Ccom_Documento,
                                                Pn_CodigoEmpresa,
                                                Pn_codigoAgencia,
                                                Pn_codigoSucursal,
                                                Pn_codigoUsuario,
                                                Pn_ValorOriginalFactura,
                                                Pv_Num_Factura_Cancela,
                                                Ln_Saldo,
                                                Pv_Codigo_Proveedor,
                                                ln_valor_pago,
                                                current_date,
                                                Pn_Secuencia,
                                                Pv_Forma_Pago,
                                                'N',
                                                pd_fecha_contable,
                                                Pv_Observaciones); --normal
            exception when others then
              Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al Insertar en comp_pagos_facturas...' || sqlerrm;
              return;
            end;

            begin
              update comp_pagos_credito set saldo_a_pagar = round(saldo_a_pagar-ln_valor_pago,2), 
              estado = lv_estado
              where CCOM_DOCUMENTO =  Pv_Ccom_Documento
              and factura = Pv_Num_Factura_Cancela
              and codigo_empresa = Pn_CodigoEmpresa
              and codigo_sucursal = Pn_codigoSucursal;
            exception when others then
              Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al actualizar el saldo pagos de proveedores...' || sqlerrm;
              return;
            end;

            begin
              update comp_cabecera_compras set ccom_estado = lv_estado
              where CCOM_DOCUMENTO =  Pv_Ccom_Documento
              and codigo_empresa = Pn_CodigoEmpresa
              and codigo_sucursal = Pn_codigoSucursal;
            exception when others then
              Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al actualizar el estado a cancelado comp_cabecera_compras...' 
              ||sqlerrm;
              return;
            end;

            --ESTO SIRVE CUANDO SE HACE EL PAGO DE UNA SOLA O VARIAS FACTURAS PERO EN SU TOTALIDAD            if Pv_Forma_Pago in (1) then
            if Pv_Forma_Pago in ('01') then
              begin
                INSERT INTO COMP_PAG_FACT_CHEQUES
                SELECT Pn_CodigoEmpresa,Pn_codigoSucursal,Pn_codigoAgencia,Pn_Secuencia,
                       Pv_Cuenta_Contable_Banco,Pv_Numero_cheque,Pv_Cuenta_Cheque,
                       ln_valor_pago,current_date,'.' Pv_NumComprobante,Pv_Forma_Pago,Pv_Observaciones
                FROM DUAL;
              exception when others then
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al insertar en la tabla COMP_PAG_FACT_CHEQUES.. Informe a Sistemas. Gracias.. '||sqlerrm;
                return;
              end;
            end if;

            -- TIPO DE DOCUMENTO PAGO CON TRANSFERENCIA BANCARIA
            if Pv_Forma_Pago in ('02') then
              begin
                INSERT INTO COMP_PAG_FACT_TRANSF_BANCO
                SELECT Pn_CodigoEmpresa,Pn_codigoSucursal,Pn_codigoAgencia,Pn_Secuencia,
                       Pv_Cuenta_Contable_Banco,Pv_banco,Pv_Num_Cta_banco,ln_valor_pago,
                       current_date,'.' Pv_NumComprobante,Pv_Forma_Pago
                FROM DUAL;
              exception when others then
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al insertar en la tabla COMP_PAG_FACT_TRANSF_BANCO.. Informe a Sistemas. Gracias.. '||sqlerrm;
                return;

              end;
            end if;
            -- TIPO DE DOCUMENTO PAGO EN EFECTIVO O CAJA CHICA
            if Pv_Forma_Pago in ('03') then
              begin
                INSERT INTO COMP_PAG_FACT_CONTADO
                SELECT Pn_CodigoEmpresa,Pn_codigoSucursal,Pn_codigoAgencia,Pn_Secuencia,
                ln_valor_pago,current_date,'.' Pv_NumComprobante,Pv_Forma_Pago,Pv_Observaciones,
                pn_sucursal_pago
                FROM DUAL;
              exception when others then
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al insertar en la tabla COMP_PAG_FACT_CONTADO.. Informe a Sistemas. Gracias.. '||sqlerrm;
                return;

              end;
            end if;
            -- TIPO DE DOCUMENTO PAGO CON NOTA DE CREDITO EN CUENTA DE AHORROS
            if Pv_Forma_Pago in ('04') then
              SELECT codigo_socio 
              INTO Ln_Codigo_Socio
              FROM capta_cuentas_socios
              WHERE cuen_numero_cuenta = Pn_Cuen_Numero_Cuenta
              and codigo_producto=1
              AND CODIGO_EMPRESA = Pn_CodigoEmpresa
              AND ROWNUM=1;


              /*SELECT codigo_sucursal,mcli_numero_id 
              INTO Ln_Sucursal_Socio, Lv_mcli_numero_id
              FROM socios
              WHERE codigo_socio=Ln_Codigo_Socio
              AND CODIGO_EMPRESA = Pn_CodigoEmpresa
              AND ROWNUM=1;*/
              SELECT  ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
                      , p.numero_identificacion
              INTO Ln_Sucursal_Socio, Lv_mcli_numero_id
              FROM VIMACOOP.pers_personas p 
              WHERE p.codigo_persona = Ln_Codigo_Socio
              AND rownum             = 1;              

              PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_CodigoEmpresa,
                                           1,--CODIGO_ACT_FINANCIERA,
                                           1,--CODIGO_TIPO_CLI,
                                           1,--CODIGO_PRODUCTO,
                                           1,--CODIGO_MONEDA,
                                           47,--CODIGO_CONCEPTO,
                                           Pn_Cuen_Numero_Cuenta,--CUENTA_AHORROS,
                                           Lv_mcli_numero_id ,--IDENTIFICACION
                                           3,--CODIGO_TRANSACCION,
                                           Pv_Num_Factura_Cancela,
                                           ln_valor_pago,
                                           '0',
                                           'PAGO DE LA(S) FACTURA(S)'||' '||Pv_Num_Factura_Cancela||'-'||Pv_Beneficiario_Cheque||'- Obs.'||Pv_Observaciones,
                                           Pn_codigoSucursal,
                                           Pn_codigoAgencia,
                                           'APLICACIONES',
                                           Pn_codigoUsuario,
                                           Ln_Sucursal_Socio,--SUCURSAL_SOCIO
                                           null, --cuenta contable que mod. en transa
                                           Ln_NumeroTrx,
                                           Pv_Error);
              if Pv_Error is null then
                BEGIN

                  INSERT INTO COMP_PAG_FACT_ACREDITA_CTA
                  SELECT Pn_CodigoEmpresa,Pn_codigoSucursal,Pn_codigoAgencia,Pn_Secuencia,
                         Ln_Codigo_socio,Pn_Cuen_Numero_Cuenta,ln_valor_pago,current_date,
                         Ln_NumeroTrx,Pv_Forma_Pago,Pv_Observaciones
                  FROM DUAL;
                exception when others then
                  Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al insertar en la tabla COMP_PAG_FACT_ACREDITA_CTA.. Informe a Sistemas. Gracias.. '||sqlerrm;
                  return;
                end;
              else
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- No se puede efectuar el pago..  '
                || Pv_Error; --Error al contabilizar la compra. Vuelva a intentar. Gracias.';
                return;
              end if;
            end if;

            --FORMA DE PAGO DE COMPENSACION
            if Pv_Forma_Pago in ('05') then
              BEGIN
                INSERT INTO COMP_PAG_FACT_COMPENSACION
                SELECT Pn_CodigoEmpresa,Pn_codigoSucursal,Pn_codigoAgencia,Pn_Secuencia,
                ln_valor_pago,current_date,'.' Pv_NumComprobante,Pv_Forma_Pago,Pv_Observaciones, 
                pn_sucursal_pago, pv_cuenta_plan
                FROM DUAL;
              exception when others then
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al insertar en la tabla COMP_PAG_FACT_COMPENSACION.. Informe a Sistemas. Gracias.. '||sqlerrm;
                return;
              end;
            END IF;
            
           -- TIPO DE DOCUMENTO PAGO CON SPI
            if Pv_Forma_Pago in ('06') then
              begin
                SELECT codigo_socio 
                INTO Ln_Codigo_Socio
                FROM capta_cuentas_socios
                WHERE cuen_numero_cuenta = Pn_Cuen_Numero_Cuenta
                and codigo_producto=1
                AND CODIGO_EMPRESA = Pn_CodigoEmpresa
                AND ROWNUM=1;
                
              exception when no_data_found then
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- No existe la cuenta de ahorros Nro: '|| Pn_Cuen_Numero_Cuenta;
              when others then 
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al tratar de obtener el codigo del socio. ' || sqlerrm;
                return;
              end;

              PK_TRANSFERENCIAS_BCO_CENTRAL.P_GRABAR_SPI1_INGRESO 
                                            (Pn_CodigoEmpresa,--Pn_CodigoEmpresa         in number,
                                             Pn_CodigoSucursal,--Pn_CodigoSucursal        in number,
                                             Pn_CodigoAgencia,--Pn_CodigoAgencia         in number,
                                             1,--Pn_Codigo_Moneda         in number,
                                             Pn_CodigoUsuario,--Pn_CodigoUsuario         in number,
                                             Pn_Cuen_Numero_Cuenta,--Pn_CuenNumerocuenta      in number,
                                             1,--Pn_CodigoProducto        in number,
                                             4,--Pn_CodigoTransaccion     in number,
                                             2,--Pn_CodigoConcepto        in number,
                                             Pv_IdentificacionOri,--        in varchar2,
                                             Pn_Secuencia,--Pv_NumeroComprobante     in varchar2,
                                             ln_valor_pago,--Pn_ValorEfectivo         in number,
                                             'PAGO DE LA(S) FACTURA(S)'||' '||Pv_Num_Factura_Cancela||'-'||Pv_Beneficiario_Cheque||'- Obs.'||Pv_Observaciones,--Pv_Observaciones,--         in varchar2,
                                             Pv_ClienteCtaInstFin,--     in varchar2,
                                             Pv_ClienteNombres,--        in varchar2,
                                             Pv_CodigoCtaInstBan,--      in varchar2,
                                             Pv_CodTipCtaInstFin,--      in varchar2,
                                             Pv_IdentificacionDestino,-- in varchar2,
                                             Pv_CodOrigenOrdenPago,--    in varchar2,
                                             Pv_CodConceptoOrdenPago,--  in varchar2,
                                             Pn_CodTipInstFinanciera,--  in number,
                                             Pv_Error,--                 out varchar2,
                                             ln_NumeroTrx,--             out number
                                             lv_licitud); 
              if Pv_Error is null then
                BEGIN
                  INSERT INTO COMP_PAG_FACT_ACREDITA_CTA
                  SELECT Pn_CodigoEmpresa,Pn_codigoSucursal,Pn_codigoAgencia,Pn_Secuencia,
                         Ln_Codigo_socio,Pn_Cuen_Numero_Cuenta,ln_valor_pago,current_date,
                         Ln_NumeroTrx,Pv_Forma_Pago,'SPI ' || Pv_Observaciones
                  FROM DUAL;
                exception when others then
                  Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al insertar en la tabla COMP_PAG_FACT_ACREDITA_CTA.. Informe a Sistemas. Gracias.. '||sqlerrm;
                  return;
                end;
              else
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- No se puede efectuar el pago..  '
                || Pv_Error; --Error al contabilizar la compra. Vuelva a intentar. Gracias.';
                return;
              end if;
            end if;
            
            
            -- TIPO DE DOCUMENTO PAGO CON NOTA DE CREDITO A DIRECTIVOS
            if Pv_Forma_Pago in ('08') then
              SELECT codigo_socio 
              INTO Ln_Codigo_Socio
              FROM capta_cuentas_socios
              WHERE cuen_numero_cuenta = Pn_Cuen_Numero_Cuenta
              and codigo_producto=1
              AND CODIGO_EMPRESA = Pn_CodigoEmpresa
              AND ROWNUM=1;


              /*SELECT codigo_sucursal,mcli_numero_id INTO Ln_Sucursal_Socio, Lv_mcli_numero_id
              FROM socios
              WHERE codigo_socio=Ln_Codigo_Socio
              AND CODIGO_EMPRESA = Pn_CodigoEmpresa
              AND ROWNUM=1;*/
              SELECT  ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
                      , p.numero_identificacion
              INTO Ln_Sucursal_Socio, Lv_mcli_numero_id
              FROM VIMACOOP.pers_personas p 
              WHERE p.codigo_persona = Ln_Codigo_Socio
              AND rownum             = 1;                  

              PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_CodigoEmpresa,
                                           1,--CODIGO_ACT_FINANCIERA,
                                           1,--CODIGO_TIPO_CLI,
                                           1,--CODIGO_PRODUCTO,
                                           1,--CODIGO_MONEDA,
                                           88,--CODIGO_CONCEPTO,
                                           Pn_Cuen_Numero_Cuenta,--CUENTA_AHORROS,
                                           Lv_mcli_numero_id ,--IDENTIFICACION
                                           3,--CODIGO_TRANSACCION,
                                           Pv_Num_Factura_Cancela,
                                           ln_valor_pago,
                                           '0',
                                           'PAGO DE LA(S) FACTURA(S)'||' '||Pv_Num_Factura_Cancela||'-'||Pv_Beneficiario_Cheque||'- Obs.'||Pv_Observaciones,
                                           Pn_codigoSucursal,
                                           Pn_codigoAgencia,
                                           'APLICACIONES',
                                           Pn_codigoUsuario,
                                           Ln_Sucursal_Socio,--SUCURSAL_SOCIO
                                           null, --cuenta contable que mod. en transa
                                           Ln_NumeroTrx,
                                           Pv_Error);
              if Pv_Error is null then
                BEGIN

                  INSERT INTO COMP_PAG_FACT_ACREDITA_CTA
                  SELECT Pn_CodigoEmpresa,Pn_codigoSucursal,Pn_codigoAgencia,Pn_Secuencia,
                         Ln_Codigo_socio,Pn_Cuen_Numero_Cuenta,ln_valor_pago,current_date,
                         Ln_NumeroTrx,Pv_Forma_Pago,Pv_Observaciones
                  FROM DUAL;
                exception when others then
                  Pv_Error := '-pk_compras.p_graba_pago_fact_prov- Error al insertar en la tabla COMP_PAG_FACT_ACREDITA_CTA.. Informe a Sistemas. Gracias.. '||sqlerrm;
                  return;
                end;
              else
                Pv_Error := '-pk_compras.p_graba_pago_fact_prov- No se puede efectuar el pago..  '
                || Pv_Error; --Error al contabilizar la compra. Vuelva a intentar. Gracias.';
                return;
              end if;
            end if;
            
            
            --calcula nuevo saldo
            IF Ln_para_pagos>=Pn_ValorSaldoFactura THEN 
               Pn_Saldo := Ln_para_pagos - Pn_ValorSaldoFactura;
            ELSE
               Pn_Saldo := 0;
            END IF;            
        end if; --pn_saldo>0
      ---
    exception when others then
        pv_error:='-PK_COMPRAS.P_GRABA_PAGO_FACT_PROV- Error general..' || sqlerrm;
        pn_saldo:=0;
        return;
    END P_GRABA_PAGO_FACT_PROV;

    --=============================================
    --=============================================

   PROCEDURE P_LISTADO_OTROS_INGRESOS(PN_CODIGO_EMPRESA         IN NUMBER,
                                       PN_CODIGO_AGENCIA        IN NUMBER,
                                       PN_CODIGO_SUCURSAL       IN NUMBER,
                                       PV_TIPO_DOCUMENTO        IN VARCHAR2,
                                       PV_CODIGO_DOCUMENTO      IN VARCHAR2,
                                       C_OT_INGRE_CABECERA      OUT ref_cursor,
                                       C_OT_INGRE_DETALLE       OUT ref_cursor)
   IS
   BEGIN
   
   OPEN C_OT_INGRE_CABECERA FOR
 --  select PV_TIPO_DOCUMENTO from dual;
   
     SELECT  OI.CODIGO_DOCUMENTO, OI.TIPO_DOCUMENTO, OI.DESCRIPCION,
          OI.MOTIVO, OI.FECHA, OI.CODIGO_BODEGA,
          CASE WHEN  OI.ESTADO = 'P' THEN 'PENDIENTE'
               WHEN  OI.ESTADO = 'A' THEN 'ANULADO'
               WHEN  OI.ESTADO = 'N' THEN 'NO'
          END AS ESTADO,
          OI.COSTO_IVA, OI.VALOR_SIN_IVA, OI.PORC_IVA, OI.VALOR_IVA, 
          OI.TOTAL_INGRESO
      FROM COMP_CABECERA_OTROS_INGRESOS OI
      WHERE TIPO_DOCUMENTO  = PV_TIPO_DOCUMENTO
      AND CODIGO_DOCUMENTO  = PV_CODIGO_DOCUMENTO
      AND CODIGO_EMPRESA    = PN_CODIGO_EMPRESA
      AND CODIGO_SUCURSAL   = PN_CODIGO_SUCURSAL      
      AND CODIGO_AGENCIA    = PN_CODIGO_AGENCIA;
   
   OPEN C_OT_INGRE_DETALLE FOR
     SELECT DOI.CODIGO_PRODUCTO as CODIGOPRODUCTO, 
            (SELECT PROD_DESCRIPCION FROM COMP_PRODUCTOS CP
             WHERE CP.PROD_CODIGO=DOI.CODIGO_PRODUCTO)AS PRODUCTO,
             to_char(DOI.CANTIDAD) AS CANTIDAD, DOI.IVA AS IVA, to_char(DOI.COSTO,'999990.99') AS PRECIOUNITARIO, to_char(DOI.TOTAL_REGISTRO,'999990.99') AS TOTALUNITARIO
    FROM COMP_DETALLE_OTROS_INGRESOS DOI
    WHERE TIPO_DOCUMENTO   = PV_TIPO_DOCUMENTO
    AND CODIGO_DOCUMENTO   = PV_CODIGO_DOCUMENTO
    AND CODIGO_EMPRESA     = PN_CODIGO_EMPRESA
    AND CODIGO_SUCURSAL    = PN_CODIGO_SUCURSAL
    AND CODIGO_AGENCIA     = PN_CODIGO_AGENCIA;
   
   END P_LISTADO_OTROS_INGRESOS;                                        

    --=============================================
    --=============================================

    PROCEDURE P_LISTADO_OTROS_EGRESOS (PN_CODIGO_EMPRESA         IN NUMBER,
                                       PN_CODIGO_AGENCIA         IN NUMBER,
                                       PN_CODIGO_SUCURSAL        IN NUMBER,
                                       PV_TIPO_DOCUMENTO         IN VARCHAR2,
                                       PV_CODIGO_DOCUMENTO       IN VARCHAR2,
                                       C_OT_EGRE_CABECERA       out ref_cursor,
                                       C_OT_EGRE_DETALLE        out ref_cursor)  
 IS
   BEGIN
   
   OPEN C_OT_EGRE_CABECERA FOR
 --  select PV_TIPO_DOCUMENTO from dual;
   
     SELECT  OI.CODIGO_DOCUMENTO, OI.TIPO_DOCUMENTO, OI.DESCRIPCION,
          OI.MOTIVO, OI.FECHA, OI.CODIGO_BODEGA,
          CASE WHEN  OI.ESTADO = 'P' THEN 'PENDIENTE'
               WHEN  OI.ESTADO = 'A' THEN 'ANULADO'
               WHEN  OI.ESTADO = 'N' THEN 'NO'
          END AS ESTADO,
          OI.COSTO_IVA, OI.VALOR_SIN_IVA, OI.PORC_IVA, OI.VALOR_IVA, 
          OI.TOTAL_EGRESO
      FROM COMP_CABECERA_OTROS_EGRESOS OI
      WHERE TIPO_DOCUMENTO  = PV_TIPO_DOCUMENTO
      AND CODIGO_DOCUMENTO  = PV_CODIGO_DOCUMENTO
      AND CODIGO_EMPRESA    = PN_CODIGO_EMPRESA
      AND CODIGO_SUCURSAL   = PN_CODIGO_SUCURSAL      
      AND CODIGO_AGENCIA    = PN_CODIGO_AGENCIA;
   
   OPEN C_OT_EGRE_DETALLE FOR
     SELECT DOI.CODIGO_PRODUCTO as CODIGOPRODUCTO, 
            (SELECT PROD_DESCRIPCION FROM COMP_PRODUCTOS CP
             WHERE CP.PROD_CODIGO=DOI.CODIGO_PRODUCTO)AS PRODUCTO,
             to_char(DOI.CANTIDAD) CANTIDAD, DOI.IVA, to_char(DOI.COSTO,'999990.99') AS PRECIOUNITARIO,  TO_CHAR(DOI.CANTIDAD * DOI.COSTO,'9999990.00')AS TOTALUNITARIO
    FROM COMP_DETALLE_OTROS_EGRESOS DOI
    WHERE TIPO_DOCUMENTO   = PV_TIPO_DOCUMENTO
    AND CODIGO_DOCUMENTO   = PV_CODIGO_DOCUMENTO
    AND CODIGO_EMPRESA     = PN_CODIGO_EMPRESA
    AND CODIGO_SUCURSAL    = PN_CODIGO_SUCURSAL
    AND CODIGO_AGENCIA     = PN_CODIGO_AGENCIA;
   
   END P_LISTADO_OTROS_EGRESOS;                                        

    --=============================================
    --=============================================

PROCEDURE P_OBTIENE_DOCS_OTROS_ING(Pv_Filtro_Codigo_Doc  in varchar2,
                                    C_DOCS_OTROS_ING      out ref_cursor)
IS
BEGIN                                       
      --busqueda por codigo_documento
      if Pv_Filtro_Codigo_Doc is not null then
          OPEN C_DOCS_OTROS_ING FOR
            SELECT * from COMP_CABECERA_OTROS_INGRESOS COI
            WHERE  COI.CODIGO_DOCUMENTO like UPPER((Pv_Filtro_Codigo_Doc||'%'))
            and codigo_empresa=1 and codigo_agencia=1 and codigo_sucursal=1;  
      else
            OPEN C_DOCS_OTROS_ING FOR
            SELECT * from COMP_CABECERA_OTROS_INGRESOS COI;
      end if;

END P_OBTIENE_DOCS_OTROS_ING;                                        

    --=============================================
    --=============================================
    
PROCEDURE P_OBTIENE_DOCS_OTROS_EGR(Pv_Filtro_Codigo_Doc  in varchar2,
                                    C_DOCS_OTROS_EGR     out ref_cursor)
IS
BEGIN                                       
      --busqueda por codigo_documento
      if Pv_Filtro_Codigo_Doc is not null then
          OPEN C_DOCS_OTROS_EGR FOR
            SELECT * from COMP_CABECERA_OTROS_EGRESOS COI
            WHERE  COI.CODIGO_DOCUMENTO like UPPER((Pv_Filtro_Codigo_Doc||'%'))
            and codigo_empresa=1 and codigo_agencia=1 and codigo_sucursal=1;  
      else
            OPEN C_DOCS_OTROS_EGR FOR
            SELECT * from COMP_CABECERA_OTROS_EGRESOS COI;
      end if;

END P_OBTIENE_DOCS_OTROS_EGR;                                        



    --=============================================
    --=============================================
PROCEDURE P_ELIMINA_COMPRA (PN_CCOM_DOCUMENTO                  in number,
                            PN_CODIGO_USUARIO                  IN NUMBER,
                            PN_CODIGO_SUCURSAL                 in number,
                            PN_CODIGO_AGENCIA                  in number,
                            PN_CODIGO_EMPRESA                  in number,                   
                            Pv_Error                           out varchar2)
IS
  LV_ASIENTO_CONTABLE       varchar2(20);
  LV_TIPO_TRANSAC            varchar2(2):=null;
  LN_CODIGO_DOCUMENTO        NUMBER:=0;
  PV_TIENE_PAGOS            varchar2(100):=null;
  LV_TIPO_DOCUMENTO          varchar2(30):=null;
  LD_CCOM_FECHA_REGISTRO    DATE;
  LV_CODIGO_PROVEEDOR       VARCHAR2(10):=NULL;
  LV_CCOM_NUM_FAC_ESTABL    VARCHAR2(20):=NULL;
  LV_CCOM_NUM_FAC_PUNTOEMITE VARCHAR2(20):=NULL;
  LV_CCOM_NUM_FAC_SECUENCIA  VARCHAR2(20):=NULL;
BEGIN
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'M2_ING_PRODU', --pv_codigo_opcion
                                  'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
       
       --VERIFICA SI EXISTE LA COMPRA A ANULAR
       BEGIN
         SELECT b.com_numero, B.CCOM_FECHA_REGISTRO,B.PROV_CODIGO,
         b.CCOM_NUM_FAC_ESTABL,b.CCOM_NUM_FAC_PUNTOEMITE,b.CCOM_NUM_FAC_SECUENCIA
         INTO lv_asiento_contable, LD_CCOM_FECHA_REGISTRO,LV_CODIGO_PROVEEDOR,
         LV_CCOM_NUM_FAC_ESTABL,LV_CCOM_NUM_FAC_PUNTOEMITE,LV_CCOM_NUM_FAC_SECUENCIA
         FROM COMP_CABECERA_COMPRAS B
         WHERE 
         B.CCOM_DOCUMENTO = PN_CCOM_DOCUMENTO
         and b.codigo_agencia = PN_CODIGO_AGENCIA
         and b.codigo_sucursal=PN_CODIGO_SUCURSAL
         AND B.CODIGO_EMPRESA = PN_CODIGO_EMPRESA; 
       EXCEPTION WHEN NO_DATA_FOUND THEN
          PV_ERROR := 'No existe documento indicado para anular...';
         return;
       END;   

       -- REVISA SI LA COMPRA TIENE PAGOS REALIZADOS
       BEGIN
         SELECT A.CCOM_DOCUMENTO, b.com_numero, B.CCOM_FECHA_REGISTRO,B.PROV_CODIGO,
         b.CCOM_NUM_FAC_ESTABL,b.CCOM_NUM_FAC_PUNTOEMITE,b.CCOM_NUM_FAC_SECUENCIA
         INTO PV_TIENE_PAGOS, lv_asiento_contable, LD_CCOM_FECHA_REGISTRO,LV_CODIGO_PROVEEDOR,
         LV_CCOM_NUM_FAC_ESTABL,LV_CCOM_NUM_FAC_PUNTOEMITE,LV_CCOM_NUM_FAC_SECUENCIA
         FROM COMP_PAGOS_FACTURAS A, COMP_CABECERA_COMPRAS B
         WHERE A.CODIGO_EMPRESA = B.CODIGO_EMPRESA
         AND SUBSTR(A.CCOM_DOCUMENTO,3,20) = B.CCOM_DOCUMENTO
         AND B.CCOM_DOCUMENTO = PN_CCOM_DOCUMENTO
         and b.codigo_agencia = PN_CODIGO_AGENCIA
         and b.codigo_sucursal=PN_CODIGO_SUCURSAL
         AND B.CODIGO_EMPRESA = PN_CODIGO_EMPRESA; 
       EXCEPTION WHEN NO_DATA_FOUND THEN
          PV_TIENE_PAGOS := 'N';
       END;   
       
       IF PV_TIENE_PAGOS = 'N' THEN
              begin
                update COMP_CABECERA_COMPRAS SET CCOM_ESTADO = 'A'
                WHERE CCOM_DOCUMENTO = PN_CCOM_DOCUMENTO
                and codigo_agencia = PN_CODIGO_AGENCIA
                and codigo_sucursal= PN_CODIGO_SUCURSAL
                AND CODIGO_EMPRESA = PN_CODIGO_EMPRESA; 
              exception when others then
                pv_error := 'No se puede eliminar ese documento. No existe en la tabla de COMP_CABECERA_COMPRAS... Gracias.';
                return;
              end;

              IF lv_asiento_contable IS NOT NULL THEN
                 --NO SE REALIZA CON LA SUCURSAL PORQ SE BORRA TODOS LOS COMPROBANTES GENERADOS POR LA COMPRA
                 begin
                    update con_cabecera_comprobantes
                    set com_estado='A'
                    where COM_NOTRAN=TRIM(PN_CCOM_DOCUMENTO)
                    and per_codigo=TO_NUMBER(TO_CHAR(LD_CCOM_FECHA_REGISTRO,'YYYY'))
                    and codigo_empresa=PN_CODIGO_EMPRESA;
                 exception when others then
                     pv_error  := 'No se puede eliminar ese documento. No existe el Comprobante Contable #' ||lv_asiento_contable|| '... Gracias.';
                    return;
                 end;  
                 
                 begin    
                    update con_cabecera_retenciones
                    set ret_estado='A'
                    where com_numero=lv_asiento_contable
                    and per_codigo=TO_NUMBER(TO_CHAR(LD_CCOM_FECHA_REGISTRO,'YYYY'))
                    and codigo_sucursal=pn_codigo_sucursal
                    and codigo_empresa=PN_CODIGO_EMPRESA;
                 exception when others then
                     NULL;
                 end;  

                 begin
                    update COMP_PAGOS_CREDITO
                    set estado='A'
                    WHERE TRIM(CCOM_DOCUMENTO) = TRIM(PN_CCOM_DOCUMENTO)
                    AND CODIGO_EMPRESA = PN_CODIGO_EMPRESA;
                 exception when others then
                     NULL;
                 end;  

                 begin    
                    UPDATE ACT_CABECERAINGRESO SET CI_ESTADO='A'
                    WHERE CI_OBSERVACIONES=PN_CCOM_DOCUMENTO
                    AND PRO_CODIGO=LV_CODIGO_PROVEEDOR
                    AND CI_FACTURA=LV_CCOM_NUM_FAC_ESTABL||'-'||LV_CCOM_NUM_FAC_PUNTOEMITE||'-'||LV_CCOM_NUM_FAC_SECUENCIA
                    AND CODIGO_EMPRESA=PN_CODIGO_EMPRESA;
                 exception when others then
                     NULL;
                 end;  
                  
                 --HAGO ESTE SELECT PARA ANULAR LA TRANSACCION DEL INVENTARIO  
                 begin    
                    SELECT CODIGO_DOCUMENTO,TIPO_DOCUMENTO INTO LN_CODIGO_DOCUMENTO,LV_TIPO_DOCUMENTO FROM COMP_CABECERA_OTROS_INGRESOS
                    WHERE CCOM_DOCUMENTO=to_char(PN_CCOM_DOCUMENTO)
                    AND CI_FACTURA=LV_CCOM_NUM_FAC_ESTABL||LV_CCOM_NUM_FAC_PUNTOEMITE||LV_CCOM_NUM_FAC_SECUENCIA
                    and codigo_sucursal=pn_codigo_sucursal
                    and codigo_empresa=pn_codigo_empresa;
                 exception when NO_DATA_FOUND then
                     LN_CODIGO_DOCUMENTO:=0;
                     LV_TIPO_DOCUMENTO:=0;
                 end;  

                 begin    
                    update COMP_TRANSACCION SET TRAN_ESTADO = 'A'
                    WHERE TRAN_DOCUMENTO = LN_CODIGO_DOCUMENTO
                    and tipo_doc_codigo=Lv_tipo_documento
                    and codigo_sucursal=pn_codigo_sucursal
                    and codigo_empresa=pn_codigo_empresa;
                 exception when others then
                      pv_error  := 'No se puede eliminar ese documento. No existe en la tabla de COMP_TRANSACCION... Gracias.';
                      return;
                 end;  

                 begin    
                    UPDATE COMP_CABECERA_OTROS_INGRESOS SET ESTADO='A'
                    WHERE CCOM_DOCUMENTO=PN_CCOM_DOCUMENTO
                    AND CI_FACTURA=LV_CCOM_NUM_FAC_ESTABL||LV_CCOM_NUM_FAC_PUNTOEMITE||LV_CCOM_NUM_FAC_SECUENCIA
                    and codigo_sucursal=pn_codigo_sucursal
                    and codigo_empresa=pn_codigo_empresa;
                 exception when others then
                     NULL;
                 end;  
                 
                 begin--Anulamos los activos relacionados a la compra
                   update act_bienes
                   set estado_bien='E'
                   where ci_documento=(select ci_documento from act_cabeceraingreso
                   where ci_observaciones = to_char(PN_CCOM_DOCUMENTO));  
                 exception when others then
                   Pv_Error:=''|| sqlerrm;
                   return;
                 end;
              ELSE
                 begin    
                    update con_cabecera_retenciones
                    set ret_estado='A',com_numero= 'IC'||PN_CCOM_DOCUMENTO||'-A'
                    where com_numero=NVL(lv_asiento_contable,'IC'||PN_CCOM_DOCUMENTO)
                    and per_codigo=TO_NUMBER(TO_CHAR(LD_CCOM_FECHA_REGISTRO,'YYYY'))
                    and codigo_sucursal=pn_codigo_sucursal
                    and codigo_empresa=pn_codigo_empresa;
                 exception when others then
                    NULL;
                 end;                                   

                 begin    
                    UPDATE ACT_CABECERAINGRESO SET CI_ESTADO='A'
                    WHERE CI_OBSERVACIONES=PN_CCOM_DOCUMENTO
                    AND PRO_CODIGO=LV_CODIGO_PROVEEDOR
                    AND CI_FACTURA=LV_CCOM_NUM_FAC_ESTABL||LV_CCOM_NUM_FAC_PUNTOEMITE||LV_CCOM_NUM_FAC_SECUENCIA
                    AND CODIGO_EMPRESA=pn_codigo_empresa;
                 exception when others then
                     NULL;
                 end;  

                 --HAGO ESTE SELECT PARA ANULAR LA TRANSACCION DEL INVENTARIO  
                 begin    
                    SELECT CODIGO_DOCUMENTO,TIPO_DOCUMENTO INTO LN_CODIGO_DOCUMENTO,LV_TIPO_DOCUMENTO FROM COMP_CABECERA_OTROS_INGRESOS 
                    WHERE CCOM_DOCUMENTO =  to_char(PN_CCOM_DOCUMENTO)
                    AND CI_FACTURA=LV_CCOM_NUM_FAC_ESTABL||LV_CCOM_NUM_FAC_PUNTOEMITE||LV_CCOM_NUM_FAC_SECUENCIA
                    and codigo_sucursal=pn_codigo_sucursal
                    and codigo_empresa=pn_codigo_empresa;
                 exception when NO_DATA_FOUND then
                     LN_CODIGO_DOCUMENTO:=0;
                     LV_TIPO_DOCUMENTO:=0;
                 end;  

                 begin    
                    update COMP_TRANSACCION SET TRAN_ESTADO = 'A'
                    WHERE TRAN_DOCUMENTO = LN_CODIGO_DOCUMENTO
                    and tipo_doc_codigo=Lv_tipo_documento
                    and codigo_sucursal=pn_codigo_sucursal
                    and codigo_empresa=pn_codigo_empresa;
                 exception when others then
                      pv_error  := 'No se puede eliminar ese documento. No existe en la tabla de COMP_TRANSACCION... Gracias.';
                      return;
                 end;  

                 begin    
                    UPDATE COMP_CABECERA_OTROS_INGRESOS SET ESTADO='A'
                    WHERE CCOM_DOCUMENTO=PN_CCOM_DOCUMENTO
                    AND CI_FACTURA=LV_CCOM_NUM_FAC_ESTABL||LV_CCOM_NUM_FAC_PUNTOEMITE||LV_CCOM_NUM_FAC_SECUENCIA
                    and codigo_sucursal=pn_codigo_sucursal
                    and codigo_empresa=pn_codigo_empresa;
                 exception when others then
                     NULL;
                 end;
                 
                 begin--Anulamos los activos relacionados a la compra
                   update act_bienes
                   set estado_bien='E'
                   where ci_documento=(select ci_documento 
                                       from act_cabeceraingreso
                                       where ci_observaciones = to_char(PN_CCOM_DOCUMENTO));  
                 exception when others then
                     NULL;
                 end;    

              END IF;             
      ELSE
        pv_error :='No puede ser eliminado el documento porque existen pagos realizados. Gracias...';        
      END IF;

NULL;
END P_ELIMINA_COMPRA;

  PROCEDURE P_OBTIENE_NRODOCUMENTO      (Pn_codigo_empresa         in NUMBER,
                                         Pn_codigo_sucursal        in number,                                                                       
                                         C_ESTAB_PUNTO_SECUENCIAL  OUT ref_cursor)
  IS
  BEGIN

          OPEN C_ESTAB_PUNTO_SECUENCIAL FOR
                SELECT 
                num_establecimiento AS establecimiento,
                punto_emite         AS punto_emision,
                LPAD(secuencia,9,0) AS secuencial
                FROM COMP_DOCUMENTOS_AUTORIZACION
                WHERE codigo_empresa    = Pn_codigo_empresa
                and   codigo_sucursal  = Pn_codigo_sucursal
                AND tipo_documento      = 'R';
          
 END P_OBTIENE_NRODOCUMENTO;

 ----
     PROCEDURE P_RECUPERA_RET_COMPRA(PN_codigoperiodo                 IN numeric,
                                     PN_codigoempresa                 IN numeric,
                                     PN_codigosucursal                IN numeric,
                                     PN_codigoagencia                 IN numeric,
                                     PN_codigomoneda                  IN numeric,
                                     PV_NUMERO_COMPRA                 IN varchar2,
                                     C_RETENCION                   OUT ref_cursor,
                                     C_RETENCION1                  OUT ref_cursor,
                                     PV_ERROR                      OUT VARCHAR2)
     IS
          lv_ret_numero      varchar2(20):=null;
     BEGIN
          -- toma el numero de retencion.
          begin
            select NVL(MAX(ret_numero),'00000') 
            into lv_ret_numero
            from con_cabecera_retenciones cr
            where ccom_documento=trim(PV_NUMERO_COMPRA);
          exception when others then
            lv_ret_numero:='00000';    
          end;
                    
          OPEN C_RETENCION FOR
              select *
              from con_cabecera_retenciones cr
              where cr.per_codigo=PN_codigoperiodo 
              and cr.codigo_empresa=PN_codigoempresa 
              and cr.codigo_sucursal=PN_codigosucursal 
              and cr.codigo_agencia=PN_codigoagencia 
              and cr.mon_codigo=PN_codigomoneda 
              and cr.ccom_documento=PV_NUMERO_COMPRA
              AND cr.ret_numero=lv_ret_numero;
              
          OPEN C_RETENCION1 FOR
              select dr.ret_tipo tipo,cast(dr.ret_clase as VARCHAR2(20)) clase,
                      (select '['||ret_clase||'] '||ret_descripcion from con_tipo_retenciones 
                          where ret_clase=dr.ret_clase 
                          and per_codigo=pn_codigoperiodo 
                          and codigo_empresa=pn_codigoempresa 
                          and codigo_sucursal=pn_codigosucursal) descripcion,
                      to_number(dr.ret_base) base,to_number(dr.ret_porcentaje) porcentaje,
                      round((dr.ret_base*dr.ret_porcentaje)/100,2) valor
              from con_detalle_retenciones dr
              where dr.per_codigo=pn_codigoperiodo 
              and dr.codigo_empresa=pn_codigoempresa 
              and dr.codigo_sucursal=pn_codigosucursal 
              and dr.codigo_agencia=pn_codigoagencia 
              and dr.mon_codigo=pn_codigomoneda 
              and dr.ret_numero=lv_ret_numero;        
    EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='Error al Recuperar Retencion: '|| SQLERRM;
    END P_RECUPERA_RET_COMPRA;     

    PROCEDURE P_LISTA_COMPROB_CONTA (PN_PERIODO                      IN numeric,
                                     PN_codigoempresa                IN numeric,
                                     PV_COD_PROVEEDOR                IN VARCHAR2,
                                     PV_NUMERO_COMPRA                IN varchar2,
                                     C_COMPROBANTES                  OUT ref_cursor,
                                     PV_ERROR                        OUT VARCHAR2)
    IS

    BEGIN
         OPEN C_COMPROBANTES FOR
             SELECT CODIGO_SUCURSAL,COM_NUMERO,COM_CONCEPTO,COM_FECHA,COM_ESTADO 
             FROM con_cabecera_comprobantes where trim(com_notran)=trim(PV_NUMERO_COMPRA)
             AND PER_CODIGO=pn_periodo;

    EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='Error al Recuperar Comprobantes contables: '|| SQLERRM;
    END;

    PROCEDURE P_LISTA_FORMAS_PAGO (C_FORMAS_PAGO                   OUT ref_cursor,
                                     PV_ERROR                        OUT VARCHAR2)
    IS
    BEGIN
        OPEN C_FORMAS_PAGO FOR
        SELECT CODIGO_FORMA_PAGO, DESCRIPCION FROM COMP_PARAM_FORMAS_PAGO
        ORDER BY CODIGO_FORMA_PAGO;
    EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='Error al Recuperar formas de Pago en compras locales: '|| SQLERRM;
    END;
    ------------------------
    /*PROCEDURE P_ROTEF(Pd_FechaIni date,
                      Pd_FechaFin date) 
    IS
    BEGIN
      DELETE FROM  TEMP_ROTEF_TEMPORAL;
      DELETE FROM  TEMP_ROTEF;
      COMMIT;

      FOR C IN (SELECT TR.*
                FROM ( SELECT CS.CODIGO_SOCIO,SUM(TN.MOVI_TOTAL_TRANSA) AS SUMA_TRANSA
                       FROM CAPTA_TRANSACCIONES_TN TN, CAPTA_CUENTAS_SOCIOS CS, SOCIOS S,
                            CONF_CODIGO_TRANSA_ROTEF FIU
                            WHERE TN.CODIGO_ACT_FINANCIERA = 1
                            AND CS.CODIGO_ACT_FINANCIERA = 1
                            AND TN.CODIGO_PRODUCTO = CS.CODIGO_PRODUCTO
                            AND TN.CUEN_NUMERO_CUENTA = CS.CUEN_NUMERO_CUENTA
                            AND TN.CODIGO_MONEDA = CS.CODIGO_MONEDA
                            AND TN.CODIGO_EMPRESA = CS.CODIGO_EMPRESA
                            AND CS.CODIGO_SOCIO = S.CODIGO_SOCIO
                            AND TRUNC(TN.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                            AND FIU.CODIGO_ACT_FINANCIERA = TN.CODIGO_ACT_FINANCIERA
                            AND FIU.CODIGO_PRODUCTO = TN.CODIGO_PRODUCTO
                            AND FIU.CODIGO_TRANSACCION = TN.CODIGO_TRANSACCION
                            AND FIU.CODIGO_CONCEPTO = TN.CODIGO_CONCEPTO
                            AND FIU.CODIGO_TIPO_CLI = TN.CODIGO_TIPO_CLI
                            AND FIU.CODIGO_MONEDA = TN.CODIGO_MONEDA
                            AND FIU.CODIGO_EMPRESA = TN.CODIGO_EMPRESA
                            AND ((TN.CODIGO_PRODUCTO <> 2 AND TN.CODIGO_TRANSACCION IN(1,3,4))
                            OR (TN.CODIGO_PRODUCTO = 2 AND TN.CODIGO_TRANSACCION IN(1,2)))
                            --   and CS.CODIGO_PRODUCTO in( select distinct codigo_producto from CONF_CODIGO_UIF_TRAN_TN)
                            --  and s.mcli_numero_id not in ('0703527366')
                            -- and s.mcli_numero_id  in ('0101673002')
                            GROUP BY CS.CODIGO_SOCIO )TR
                WHERE TR.SUMA_TRANSA >= 5000) 
      LOOP

                  --SACA NC INVERSIONES CANCELADAS
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )CANTON,
                     'INV' TIPO_OPERACION,
                     lpad(I1.CODIGO_PLAZO,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     round(I1.TOTAL,2)  AS VAL_CREDITO,
                     0  AS VAL_EFECTIVO,
                     0  AS VAL_CHEQUE,
                     round(I1.TOTAL,2)  AS VAL_TOTAL,
                     '12' TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     CASE WHEN S1.CODIGO_IDENTIFICACION = 'R' THEN S1.MCLI_RAZON_SOCIAL ELSE S1.MCLI_APELLIDO_PAT ||' '||S1.MCLI_APELLIDO_MAT||' '||S1.MCLI_NOMBRES END AS NOM_ORDEN_BENE_GARAN,
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   FROM CAPTA_CERTIFICADOS_DEPOSITO I1, SOCIOS S1
                   WHERE I1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                   AND I1.CODIGO_PLAZO NOT IN (SELECT PRC.CODIGO_PLAZO
                                               FROM CAPTA_CERTDEP_PRECANCELA PRC
                                               where PRC.CODIGO_SOCIO=C.CODIGO_SOCIO)
                   AND I1.ESTADO = 'C'
                   AND I1.CODIGO_SOCIO = C.CODIGO_SOCIO
                   AND TRUNC(I1.FECHA_VENCIMIENTO) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin);
                  COMMIT;
                  --------------- INVERSIONES CEDIDAS
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )CANTON,
                     'INV' TIPO_OPERACION,                 
                     lpad(I1.CODIGO_PLAZO,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     (SELECT round(CP.TOTAL,2) FROM CAPTA_CERTIFICADOS_DEPOSITO CP WHERE CP.CODIGO_PLAZO= I1.CODIGO_PLAZO)AS VAL_TOTAL,
                     0  AS VAL_EFECTIVO,
                     0  AS VAL_CHEQUE,
                     (SELECT round(CP.TOTAL,2) FROM CAPTA_CERTIFICADOS_DEPOSITO CP WHERE CP.CODIGO_PLAZO= I1.CODIGO_PLAZO)AS VAL_TOTAL,
                     '12' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     CASE WHEN S1.CODIGO_IDENTIFICACION = 'R' THEN S1.MCLI_RAZON_SOCIAL
                     ELSE
                     S1.MCLI_APELLIDO_PAT ||' '||S1.MCLI_APELLIDO_MAT||' '||S1.MCLI_NOMBRES
                     END  AS NOM_ORDEN_BENE_GARAN,
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   FROM CAPTA_TRANSFERENCIA_CERTDEP I1, SOCIOS S1
                   WHERE I1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                     AND I1.CODIGO_PLAZO NOT IN (SELECT PRC.CODIGO_PLAZO
                         FROM CAPTA_CERTDEP_PRECANCELA PRC
                         where PRC.CODIGO_SOCIO=C.CODIGO_SOCIO)
                     AND I1.CODIGO_SOCIO = C.CODIGO_SOCIO
                     AND  I1.CODIGO_PLAZO IN
                     ( SELECT CODIGO_PLAZO FROM CAPTA_CERTIFICADOS_DEPOSITO I2
                       WHERE  TRUNC(I2.FECHA_VENCIMIENTO) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                       AND I2.ESTADO = 'C');
                  COMMIT;
                  --------------------------------------------
                  --SACA NC INVERSIONES PRE-CANCELADAS
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )CANTON,
                     'INV' TIPO_OPERACION,                 
                     lpad(I1.CODIGO_PLAZO,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     round(I1.TOTAL,2)  AS VAL_CREDITO,
                     0  AS VAL_EFECTIVO,
                     0  AS VAL_CHEQUE,
                     round(I1.TOTAL,2)  AS VAL_TOTAL,
                     '12' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     CASE WHEN S1.CODIGO_IDENTIFICACION = 'R' THEN S1.MCLI_RAZON_SOCIAL
                     ELSE
                     S1.MCLI_APELLIDO_PAT ||' '||S1.MCLI_APELLIDO_MAT||' '||S1.MCLI_NOMBRES
                     END  AS NOM_ORDEN_BENE_GARAN,
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   FROM CAPTA_CERTIFICADOS_DEPOSITO I1, SOCIOS S1,CAPTA_CERTDEP_PRECANCELA PRC
                   WHERE I1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                     AND I1.CODIGO_PLAZO  = PRC.CODIGO_PLAZO
                     AND I1.CODIGO_SOCIO = PRC.CODIGO_SOCIO
                     AND PRC.CODIGO_SOCIO = S1.CODIGO_SOCIO
                     AND I1.ESTADO = 'C'
                     AND PRC.CODIGO_SOCIO = C.CODIGO_SOCIO
                     AND TRUNC(PRC.FECHA_VENCIMIENTO_ULTIMA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin);
                  COMMIT;


                  --SACA ND INVERSIONES
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )CANTON,
                     'AHO' TIPO_OPERACION,                 
                     lpad(I1.CODIGO_PLAZO,20,'0') AS NUM_CUENTA,
                     round(I1.CAPITAL,2) AS VAL_DEBITO,
                     0  AS VAL_CREDITO,
                     0  AS VAL_EFECTIVO,
                     0  AS VAL_CHEQUE,
                     round(I1.CAPITAL,2) AS VAL_TOTAL,
                     '06' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     CASE WHEN S1.CODIGO_IDENTIFICACION = 'R' THEN S1.MCLI_RAZON_SOCIAL
                     ELSE
                     S1.MCLI_APELLIDO_PAT ||' '||S1.MCLI_APELLIDO_MAT||' '||S1.MCLI_NOMBRES
                     END  AS NOM_ORDEN_BENE_GARAN,
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   FROM CAPTA_CERTIFICADOS_DEPOSITO I1, SOCIOS S1
                   WHERE TRUNC(FECHA_CAPTACION) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_SOCIO= I1.CODIGO_SOCIO
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO
                    AND I1.ESTADO<>'A';
                  COMMIT;

                  --SACA DEPOSITOS EN TODOS PRODUCTOS
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )CANTON,
                     UIF.TIPO_OPERACION,
                     lpad(T1.CUEN_NUMERO_CUENTA,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     0 AS VAL_CREDITO,
                     T1.MOVI_TOTAL_EFEC  AS VAL_EFECTIVO,
                     T1.MOVI_TOTAL_CHEQ   VAL_CHEQUE,
                     T1.MOVI_TOTAL_TRANSA AS VAL_TOTAL,
                     uif.tipo_transaccion AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     'NA' AS NOM_ORDEN_BENE_GARAN,
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   FROM CAPTA_TRANSACCIONES_TN T1, CAPTA_CUENTAS_SOCIOS C1, SOCIOS S1,CONF_CODIGO_TRANSA_ROTEF UIF
                  WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND C1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('03')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO;
                  COMMIT;

                  --SACA N/D y N/C DE TRANSACCIONES NORMALES DESDE CONTA (SPI)
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )CANTON,
                     UIF.TIPO_OPERACION,
                     lpad(T1.CUEN_NUMERO_CUENTA,20,'0') AS NUM_CUENTA,
                     CASE WHEN UIF.TIPO_TRANSACCION = '04' THEN
                        round(T1.MOVI_TOTAL_EFEC,2)
                     ELSE 0 END AS VAL_DEBITO,
                     CASE WHEN UIF.TIPO_TRANSACCION = '05' THEN
                        round(T1.Movi_Total_Efec,2)
                     ELSE 0 END AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0 AS  VAL_CHEQUE,
                     T1.MOVI_TOTAL_TRANSA AS VAL_TOTAL,
                     uif.Tipo_Transaccion AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PAIS_DESTINO,
                     f_obtener_datos_spi(T1.CODIGO_MOVIMIENTO,'S','N','N') --nombre persona
                     NOM_ORDEN_BENE_GARAN,
                     f_obtener_datos_spi(T1.CODIGO_MOVIMIENTO,'N','N','S')
                    AS INST_ORIG_DEST,
                     f_obtener_datos_spi(T1.CODIGO_MOVIMIENTO,'N','S','N') --#CUENTA ORIGEN
                     NUM_CTA_ODENBENE,
                     1 num_operaciones
                   FROM CAPTA_TRANSACCIONES_TN T1, CAPTA_CUENTAS_SOCIOS C1,SOCIOS S1,CONF_CODIGO_TRANSA_ROTEF UIF
                  WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND C1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('05')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO;
                  COMMIT;
                    
                  ---------------------------------------
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )CANTON,
                     UIF.TIPO_OPERACION,
                     lpad(T1.CUEN_NUMERO_CUENTA,20,'0') AS NUM_CUENTA,
                     CASE WHEN UIF.TIPO_TRANSACCION = '04' THEN
                        T1.MOVI_TOTAL_EFEC
                     ELSE 0 END AS VAL_DEBITO,
                     CASE WHEN UIF.TIPO_TRANSACCION = '05' THEN
                        T1.Movi_Total_Efec
                     ELSE 0 END AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0 AS  VAL_CHEQUE,
                     T1.MOVI_TOTAL_TRANSA AS VAL_TOTAL,
                     uif.Tipo_Transaccion AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL) PAIS_DESTINO,
                    F_OBT_DATOS_SPI_ENV (t1.codigo_transaccion,t1.Codigo_Concepto,t1.movi_numero_comprob,
                                        t1.movi_total_transa,c1.cuen_numero_cuenta,c1.codigo_producto,
                                        t1.movi_observac,
                                        'S','N','N') NOM_ORDEN_BENE_GARAN,
                    F_OBT_DATOS_SPI_ENV (t1.codigo_transaccion,t1.Codigo_Concepto,t1.movi_numero_comprob,
                                        t1.movi_total_transa,c1.cuen_numero_cuenta,c1.codigo_producto,
                                        t1.movi_observac,
                                        'N','N','S') INST_ORIG_DEST,
                  F_OBT_DATOS_SPI_ENV (t1.codigo_transaccion,t1.Codigo_Concepto,t1.movi_numero_comprob,
                                        t1.movi_total_transa,c1.cuen_numero_cuenta,c1.codigo_producto,
                                        t1.movi_observac,
                                        'N','S','N') NUM_CTA_ODENBENE,
                  1 num_operaciones
                 FROM CAPTA_TRANSACCIONES_TN T1, CAPTA_CUENTAS_SOCIOS C1,SOCIOS S1,CONF_CODIGO_TRANSA_ROTEF UIF
                  WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND C1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('04')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO;
                  ----------------------
                  ---------------------------------------

     --SACA ND DE PAGOS CREDITO
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,
                     'PRE' TIPO_OPERACION,
                     lpad(P1.NUMERO_CREDITO,20,'0') AS NUM_CUENTA,
                     round(P1.VALOR,2) AS VAL_DEBITO,
                     0 AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0  VAL_CHEQUE,
                     round(P1.VALOR,2) AS VAL_TOTAL,
                     '13' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     nvl((select max(nombres||' '||apellidos) from socios_garantias_fiduciarias where numero_credito=cc1.numero_credito),S1.MCLI_NUMERO_ID) AS NOM_ORDEN_BENE_GARAN,
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   FROM CRED_CABECERA_PAGOS_CREDITO P1, SOCIOS S1, CRED_CREDITOS CC1
                  WHERE TRUNC(P1.FECHA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO
                    AND S1.CODIGO_SOCIO = CC1.CODIGO_SOCIO
                    AND P1.NUMERO_CREDITO = CC1.NUMERO_CREDITO
                    AND P1.VALOR >=0.99
                    AND P1.NUMERO_CREDITO NOT IN
                           (select CC1.numero_credito \*PRE CANCELACI?N DE CR?DITO antes de la fecha de vencimiento*\
                           from
                            (select numero_credito, max(fecfincal) fecfincal from cred_tabla_amortiza_variable group by numero_credito) CA,
                            (select numero_credito, max(FECHA) FECHA from CRED_CABECERA_PAGOS_CREDITO group by numero_credito)PE,
                            SOCIOS S1, CRED_CREDITOS CC1
                          WHERE TRUNC(PE.FECHA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                          AND TRUNC(P1.FECHA) < TRUNC(CA.fecfincal)
                          AND PE.Numero_Credito=CC1.NUMERO_CREDITO
                          AND CA.Numero_Credito=PE.NUMERO_CREDITO
                          AND CC1.ESTADO_CRED='C'
                          AND S1.CODIGO_SOCIO=CC1.CODIGO_SOCIO
                          AND S1.CODIGO_SOCIO=C.CODIGO_SOCIO
                          );
                  COMMIT;
                    
                  --PRECANCELACI?N DE CR?DITO
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,
                     'PRE' TIPO_OPERACION,
                     lpad(P1.NUMERO_CREDITO,20,'0') AS NUM_CUENTA,
                     round(P1.VALOR,2) AS VAL_DEBITO,
                     0 AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0  VAL_CHEQUE,
                     round(P1.VALOR,2) AS VAL_TOTAL,
                     '23' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     nvl((select max(nombres||' '||apellidos) from socios_garantias_fiduciarias where numero_credito=cc1.numero_credito),S1.MCLI_NUMERO_ID) AS NOM_ORDEN_BENE_GARAN,
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   FROM CRED_CABECERA_PAGOS_CREDITO P1, SOCIOS S1, CRED_CREDITOS CC1
                  WHERE TRUNC(P1.FECHA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO
                    AND S1.CODIGO_SOCIO = CC1.CODIGO_SOCIO
                    AND P1.NUMERO_CREDITO = CC1.NUMERO_CREDITO
                    AND P1.VALOR >=0.99
                    AND P1.NUMERO_CREDITO IN (select  CC1.numero_credito \*PRECANCELACI?N DE CR?DITO antes de la fecha de vencimiento*\
                                               from
                                                (select numero_credito, max(fecfincal) fecfincal from cred_tabla_amortiza_variable group by numero_credito) CA,
                                                (select numero_credito, max(FECHA) FECHA from CRED_CABECERA_PAGOS_CREDITO group by numero_credito)PE,
                                                SOCIOS S1, CRED_CREDITOS CC1
                                              WHERE TRUNC(PE.FECHA)BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                                              AND TRUNC(P1.FECHA) < TRUNC(CA.fecfincal)
                                              AND PE.Numero_Credito=CC1.NUMERO_CREDITO
                                              AND CA.Numero_Credito=PE.NUMERO_CREDITO
                                              AND CC1.ESTADO_CRED='C'
                                              AND S1.CODIGO_SOCIO=CC1.CODIGO_SOCIO
                                              AND S1.CODIGO_SOCIO=C.CODIGO_SOCIO);

                  COMMIT;

                  --======================================
                  --SACA NC DE CREDITO LIQUIDADOS
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,
                     'PRE' TIPO_OPERACION,
                     lpad(CC1.NUMERO_CREDITO,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     round(CC1.MONTO_REAL,2) AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0  VAL_CHEQUE,
                     round(CC1.MONTO_REAL,2) AS VAL_TOTAL,
                     '11' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     nvl((select max(nombres||' '||apellidos) from socios_garantias_fiduciarias where numero_credito=cc1.numero_credito),S1.MCLI_NUMERO_ID) AS NOM_ORDEN_BENE_GARAN,
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   FROM SOCIOS S1, CRED_CREDITOS CC1
                  WHERE TRUNC(CC1.FECHA_CREDITO) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO
                    AND CC1.ESTADO_CRED IN('L','C')
                    AND S1.CODIGO_SOCIO = CC1.CODIGO_SOCIO;
                  COMMIT;

                  --======================================
                  -- SACA TRANSFERENCIAS ND
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                  SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,
                     UIF.TIPO_OPERACION,
                     lpad(TR1.NUM_CUENTA_ORI,20,'0') AS NUM_CUENTA,
                     CASE WHEN UIF.TIPO_TRANSACCION = '21' THEN
                        round(TR1.VALOR_TRANSF,2)
                     ELSE 0 END AS VAL_DEBITO,
                     CASE WHEN UIF.TIPO_TRANSACCION = '22' THEN
                        round(TR1.VALOR_TRANSF,2)
                     ELSE 0 END AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0 AS  VAL_CHEQUE,
                     round(TR1.VALOR_TRANSF,2) AS VAL_TOTAL,
                     UIF.TIPO_TRANSACCION AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     (select x1.mcli_numero_id
                       from socios x1 , capta_cuentas_socios x2
                       where x1.codigo_socio = x2.codigo_socio
                         and tr1.codigo_producto_d = x2.codigo_producto
                         and tr1.num_cuenta_d = x2.cuen_numero_cuenta
                     ) AS NOM_ORDEN_BENE_GARAN,
                     (select substr(e.nombre,1,9) from sifv_empresas e
                       where e.codigo_empresa = s1.codigo_empresa
                     ) AS INST_ORIG_DEST,
                     TR1.NUM_CUENTA_D AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                    FROM Capta_Transf_Entre_Cuen  TR1,  CONF_CODIGO_TRANSA_ROTEF UIF,CAPTA_CUENTAS_SOCIOS CS1, SOCIOS S1
                    WHERE TR1.CODIGO_ACT_FINANCIERA = UIF.CODIGO_ACT_FINANCIERA
                      AND TR1.CODIGO_PRODUCTO = UIF.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TRANSACCION = UIF.CODIGO_TRANSACCION
                      AND TR1.CODIGO_CONCEPTO = UIF.CODIGO_CONCEPTO
                      AND TR1.CODIGO_TIPO_CLI = UIF.CODIGO_TIPO_CLI
                      AND TR1.CODIGO_ACT_FINANCIERA = CS1.CODIGO_ACT_FINANCIERA
                      AND TR1.CODIGO_PRODUCTO = CS1.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TIPO_CLI = CS1.CODIGO_TIPO_CLI
                      AND TR1.NUM_CUENTA_ORI = CS1.CUEN_NUMERO_CUENTA
                      and s1.codigo_socio = cs1.codigo_socio
                      and trunc(tr1.fecha) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                      and S1.CODIGO_SOCIO = C.CODIGO_SOCIO;
                  COMMIT;

                  --====================================
                  -- SACA TRANSFERENCIAS NC
                  insert into TEMP_ROTEF_TEMPORAL
                    (tipoidcliente, idcliente, razonsocial, paisnacionalidad, dir, dirprov, dircanton, 
                    tipoproducto, numproducto, valdebito, valcredito, valefectivo, valcheque, valtotal, 
                    tipooperacion, codmoneda, paistrx, razonsocialtrx, ifitrx, numproductotrx, numoperaciones)
                   SELECT
                     case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,
                     S1.MCLI_NUMERO_ID AS IDENTIFICACION,
                     (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,
                    (SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,
                     UIF.TIPO_OPERACION,
                     lpad(TR1.NUM_CUENTA_D,20,'0') AS NUM_CUENTA,
                     CASE WHEN UIF.TIPO_TRANSACCION = '21' THEN
                        round(TR1.VALOR_TRANSF,2)
                     ELSE 0 END AS VAL_DEBITO,
                     CASE WHEN UIF.TIPO_TRANSACCION = '22' THEN
                        round(TR1.VALOR_TRANSF,2)
                     ELSE 0 END AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0 AS  VAL_CHEQUE,
                     round(TR1.VALOR_TRANSF,2) AS VAL_TOTAL,
                     UIF.TIPO_TRANSACCION AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     (select x1.mcli_numero_id
                        from socios x1 , capta_cuentas_socios x2
                       where x1.codigo_socio = x2.codigo_socio
                         and tr1.codigo_producto = x2.codigo_producto
                         and tr1.num_cuenta_ori = x2.cuen_numero_cuenta
                     ) AS NOM_ORDEN_BENE_GARAN,
                     (select substr(e.nombre,1,9) from sifv_empresas e
                       where e.codigo_empresa = s1.codigo_empresa
                     ) AS INST_ORIG_DEST,
                     TR1.Num_Cuenta_Ori AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                    FROM Capta_Transf_Entre_Cuen  TR1,  CONF_CODIGO_TRANSA_ROTEF UIF,CAPTA_CUENTAS_SOCIOS CS1, SOCIOS S1
                    WHERE TR1.Codigo_Producto_d = UIF.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TRANSACCION_d = UIF.CODIGO_TRANSACCION
                      AND TR1.CODIGO_CONCEPTO_d = UIF.CODIGO_CONCEPTO
                      AND TR1.CODIGO_TIPO_CLI_d = UIF.CODIGO_TIPO_CLI
                      AND TR1.CODIGO_PRODUCTO_d = CS1.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TIPO_CLI_d = CS1.CODIGO_TIPO_CLI
                      AND TR1.NUM_CUENTA_D = CS1.CUEN_NUMERO_CUENTA
                      and s1.codigo_socio = cs1.codigo_socio
                      and trunc(tr1.fecha) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                      and S1.CODIGO_SOCIO = C.CODIGO_SOCIO;
                  COMMIT;
      END LOOP;

      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(DIR,'\','');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(DIR,'/','');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(DIR,'(','');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(DIR,')','');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(DIR,'.','');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','A');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','E');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','I');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','O');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','U');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(upper(DIR),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(upper(DIR),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(upper(DIR),'#','');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(upper(DIR),'?','');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIAL=replace(upper(RAZONSOCIAL),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIAL=replace(upper(RAZONSOCIAL),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIAL=replace(upper(RAZONSOCIAL),'.','');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR='DIRECCION'
      WHERE (LENGTH(DIR)<=8 OR DIR IS NULL);

      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=RAZONSOCIAL
      WHERE SUBSTR(RAZONSOCIALTRX,1,1) NOT IN ('0','1','2','3','4','5','6','7','8','9')
      and tipoproducto not in ('PRE'); 

      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX='NA'
      WHERE (LENGTH(RAZONSOCIALTRX)<=4 OR RAZONSOCIALTRX IS NULL)
      and tipoproducto not in ('PRE'); 

      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX='NA'
      WHERE (LENGTH(RAZONSOCIALTRX)<=4 OR RAZONSOCIALTRX IS NULL)
      AND TIPOOPERACION NOT IN ('04','05')
      and tipoproducto not in ('PRE'); 
  
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(RAZONSOCIALTRX,'\','');
      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX='NA'      
      WHERE TIPOOPERACION NOT IN ('04','05');
      --WHERE (LENGTH(IFITRX)<=2 OR IFITRX IS NULL);
      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX=replace(upper(IFITRX),'.','');
      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX=replace(upper(IFITRX),'-','');
      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX=replace(upper(IFITRX),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX=replace(upper(IFITRX),'''','');

      UPDATE TEMP_ROTEF_TEMPORAL SET NUMPRODUCTOTRX=replace(upper(NUMPRODUCTOTRX),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET NUMPRODUCTOTRX=replace(upper(NUMPRODUCTOTRX),'''','');
      UPDATE TEMP_ROTEF_TEMPORAL SET NUMPRODUCTOTRX='NA' 
      WHERE (LENGTH(NUMPRODUCTOTRX)<=2 OR NUMPRODUCTOTRX IS NULL)
      AND TIPOOPERACION NOT IN ('04','05');
      
      
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(RAZONSOCIALTRX,'"','');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(upper(RAZONSOCIALTRX),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(upper(RAZONSOCIALTRX),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(upper(RAZONSOCIALTRX),'.','');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(upper(RAZONSOCIALTRX),'-','');
      COMMIT;
      
      INSERT INTO TEMP_ROTEF
      select max(tipoidcliente), max(idcliente), max(razonsocial), max(paisnacionalidad), max(dir), max(dirprov), max(dircanton), 
      max(tipoproducto), max(numproducto), 
      sum(valdebito), sum(valcredito), sum(valefectivo), sum(valcheque), 
      CASE WHEN sum(valcredito) >0 OR sum(valefectivo) >0 OR sum(valcheque) >0 THEN 
        sum(valcredito)+sum(valefectivo)+sum(valcheque) 
      ELSE sum(valdebito) END valtotal, 
      max(tipooperacion), max(codmoneda), max(paistrx), max(razonsocialtrx), max(ifitrx), max(numproductotrx), count(numoperaciones) 
      from TEMP_ROTEF_TEMPORAL
      --select * from temp_rotef
      --where idcliente='0704632983'
      group by TIPOOPERACION,idcliente
      ORDER BY idcliente;

      UPDATE TEMP_ROTEF SET RAZONSOCIALTRX='NA'
      WHERE TIPOOPERACION IN('01','02','03','24','25');

      UPDATE TEMP_ROTEF SET RAZONSOCIALTRX='MAS DE UN ORDENANTE O BENEFICIARIO'
      WHERE TIPOOPERACION IN('04','05');

      UPDATE TEMP_ROTEF SET IFITRX='SININFO'
      WHERE (LENGTH(IFITRX)<=2 OR IFITRX IS NULL OR IFITRX ='NO ENCUENTRA INSTI_FINANCIERA');

      UPDATE TEMP_ROTEF SET NUMPRODUCTOTRX='NA',IFITRX='NA'
      WHERE TIPOOPERACION NOT IN('04','05');

      UPDATE TEMP_ROTEF SET NUMPRODUCTOTRX=idcliente
      WHERE TIPOOPERACION IN('04','05')
      AND (NUMPRODUCTOTRX='NA' OR NUMPRODUCTOTRX IS NULL OR NUMPRODUCTOTRX='ERROR EN OBTENER REFERENCIA');
      
      UPDATE TEMP_ROTEF SET IFITRX=SUBSTR(IFITRX,15,100)
      WHERE IFITRX LIKE ('%COOP DE A Y C%')
      and TIPOOPERACION IN ('04','05');
      COMMIT;  
    END P_ROTEF;*/
    
    PROCEDURE P_ROTEF(Pd_FechaIni date,
                      Pd_FechaFin date) 
    IS
    BEGIN
      DELETE FROM  TEMP_ROTEF_TEMPORAL;
      DELETE FROM  TEMP_ROTEF;
      COMMIT;

      FOR C IN (SELECT TR.*
                FROM ( /*SELECT CS.CODIGO_SOCIO,SUM(TN.MOVI_TOTAL_TRANSA) AS SUMA_TRANSA
                       FROM CAPTA_TRANSACCIONES_TN TN, CAPTA_CUENTAS_SOCIOS CS, SOCIOS S,
                            CONF_CODIGO_TRANSA_ROTEF FIU
                            WHERE TN.CODIGO_ACT_FINANCIERA = 1
                            AND CS.CODIGO_ACT_FINANCIERA = 1
                            AND TN.CODIGO_PRODUCTO = CS.CODIGO_PRODUCTO
                            AND TN.CUEN_NUMERO_CUENTA = CS.CUEN_NUMERO_CUENTA
                            AND TN.CODIGO_MONEDA = CS.CODIGO_MONEDA
                            AND TN.CODIGO_EMPRESA = CS.CODIGO_EMPRESA
                            AND CS.CODIGO_SOCIO = S.CODIGO_SOCIO
                            AND TRUNC(TN.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                            AND FIU.CODIGO_ACT_FINANCIERA = TN.CODIGO_ACT_FINANCIERA
                            AND FIU.CODIGO_PRODUCTO = TN.CODIGO_PRODUCTO
                            AND FIU.CODIGO_TRANSACCION = TN.CODIGO_TRANSACCION
                            AND FIU.CODIGO_CONCEPTO = TN.CODIGO_CONCEPTO
                            AND FIU.CODIGO_TIPO_CLI = TN.CODIGO_TIPO_CLI
                            AND FIU.CODIGO_MONEDA = TN.CODIGO_MONEDA
                            AND FIU.CODIGO_EMPRESA = TN.CODIGO_EMPRESA
                            AND ((TN.CODIGO_PRODUCTO <> 2 AND TN.CODIGO_TRANSACCION IN(1,3,4))
                            OR (TN.CODIGO_PRODUCTO = 2 AND TN.CODIGO_TRANSACCION IN(1,2)))
                            GROUP BY CS.CODIGO_SOCIO}*/ 
                            
                            /*----------------------------------------------------------*/
                            SELECT CS.CODIGO_SOCIO,SUM(TN.MOVI_TOTAL_TRANSA) AS SUMA_TRANSA
                            FROM CAPTA_TRANSACCIONES_TN TN,
                                 CONF_CODIGO_TRANSA_ROTEF FIU,
                                 CAPTA_CUENTAS_SOCIOS CS 
                                  inner join ( 
                                  select p.*
                                  from VIMACOOP.pers_personas p
                                  left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                  left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                  )S on  CS.CODIGO_SOCIO = S.CODIGO_PERSONA 
                                                          
                            WHERE TN.CODIGO_ACT_FINANCIERA = 1
                            AND CS.CODIGO_ACT_FINANCIERA = 1
                            AND TN.CODIGO_PRODUCTO = CS.CODIGO_PRODUCTO
                            AND TN.CUEN_NUMERO_CUENTA = CS.CUEN_NUMERO_CUENTA
                            AND TN.CODIGO_MONEDA = CS.CODIGO_MONEDA
                            AND TN.CODIGO_EMPRESA = CS.CODIGO_EMPRESA
                            AND TRUNC(TN.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                            AND FIU.CODIGO_ACT_FINANCIERA = TN.CODIGO_ACT_FINANCIERA
                            AND FIU.CODIGO_PRODUCTO = TN.CODIGO_PRODUCTO
                            AND FIU.CODIGO_TRANSACCION = TN.CODIGO_TRANSACCION
                            AND FIU.CODIGO_CONCEPTO = TN.CODIGO_CONCEPTO
                            AND FIU.CODIGO_TIPO_CLI = TN.CODIGO_TIPO_CLI
                            AND FIU.CODIGO_MONEDA = TN.CODIGO_MONEDA
                            AND FIU.CODIGO_EMPRESA = TN.CODIGO_EMPRESA
                            AND ((TN.CODIGO_PRODUCTO <> 2 AND TN.CODIGO_TRANSACCION IN(1,3,4))
                            OR (TN.CODIGO_PRODUCTO = 2 AND TN.CODIGO_TRANSACCION IN(1,2)))
                            GROUP BY CS.CODIGO_SOCIO 
                            /*----------------------------------------------------------*/
                            )TR
                            
                WHERE TR.SUMA_TRANSA >= 5000) 
      LOOP

                  --SACA NC INVERSIONES CANCELADAS
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*-----------------------------------------*/ 
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                     
                     /*-----------------------------------------*/         
                           
                           
                           
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*---------------------------------------*/
                     
                     S1.numero_identificacion as IDENTIFICACION,
                      
                     /*---------------------------------------*/
                     
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*--------------------------------------*/
                      (case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end)  AS NOMBRES,
                     /*--------------------------------------*/
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PAIS,
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,
                                               
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )CANTON,
                     'INV' TIPO_OPERACION,
                     lpad(I1.CODIGO_PLAZO,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     round(I1.TOTAL,2)  AS VAL_CREDITO,
                     0  AS VAL_EFECTIVO,
                     0  AS VAL_CHEQUE,
                     round(I1.TOTAL,2)  AS VAL_TOTAL,
                     '12' TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /*CASE WHEN S1.CODIGO_IDENTIFICACION = 'R' THEN S1.MCLI_RAZON_SOCIAL ELSE S1.MCLI_APELLIDO_PAT ||' '||S1.MCLI_APELLIDO_MAT||' '||S1.MCLI_NOMBRES END AS NOM_ORDEN_BENE_GARAN,*/ 
                     /*----------------------------------------*/
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOM_ORDEN_BENE_GARAN,
                      
                     /*----------------------------------------*/
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   /*FROM CAPTA_CERTIFICADOS_DEPOSITO I1, SOCIOS S1
                   WHERE I1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                   AND I1.CODIGO_PLAZO NOT IN (SELECT PRC.CODIGO_PLAZO
                                               FROM CAPTA_CERTDEP_PRECANCELA PRC
                                               where PRC.CODIGO_SOCIO=C.CODIGO_SOCIO)
                   AND I1.ESTADO = 'C'
                   AND I1.CODIGO_SOCIO = C.CODIGO_SOCIO
                   AND TRUNC(I1.FECHA_VENCIMIENTO) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin);*/ 
                   
                   /*------------------------------------------------------------*/ 
                   FROM CAPTA_CERTIFICADOS_DEPOSITO I1 
                   inner join ( 
                        select p.*, 
                               pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                               pnn.razon_social
                        from VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                        )S1 on  I1.CODIGO_SOCIO = S1.CODIGO_PERSONA 
                   
                   WHERE I1.CODIGO_PLAZO NOT IN (SELECT PRC.CODIGO_PLAZO
                                               FROM CAPTA_CERTDEP_PRECANCELA PRC
                                               where PRC.CODIGO_SOCIO=C.CODIGO_SOCIO)
                                               
                   AND I1.ESTADO = 'C'
                   AND I1.CODIGO_SOCIO = C.CODIGO_SOCIO
                   AND TRUNC(I1.FECHA_VENCIMIENTO) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin);   
                   
                   /*------------------------------------------------------------*/
                  COMMIT;

       
           --------------- INVERSIONES CEDIDAS
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*--------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                     
                     /*--------------------------------------*/        
                           
                     
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*--------------------------------------------*/
                     
                      S1.numero_identificacion as IDENTIFICACION,
                     
                     /*--------------------------------------------*/
                     
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*------------------------------------------*/ 
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                     
                     /*------------------------------------------*/ 
                     
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PAIS,
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/
                    /*---------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,

                    
                    /*---------------------------------*/
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )CANTON,
                     'INV' TIPO_OPERACION,                 
                     lpad(I1.CODIGO_PLAZO,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     (SELECT round(CP.TOTAL,2) FROM CAPTA_CERTIFICADOS_DEPOSITO CP WHERE CP.CODIGO_PLAZO= I1.CODIGO_PLAZO)AS VAL_TOTAL,
                     0  AS VAL_EFECTIVO,
                     0  AS VAL_CHEQUE,
                     (SELECT round(CP.TOTAL,2) FROM CAPTA_CERTIFICADOS_DEPOSITO CP WHERE CP.CODIGO_PLAZO= I1.CODIGO_PLAZO)AS VAL_TOTAL,
                     '12' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /*CASE WHEN S1.CODIGO_IDENTIFICACION = 'R' THEN S1.MCLI_RAZON_SOCIAL
                     ELSE
                     S1.MCLI_APELLIDO_PAT ||' '||S1.MCLI_APELLIDO_MAT||' '||S1.MCLI_NOMBRES
                     END  AS NOM_ORDEN_BENE_GARAN,*/ 
                     /*---------------------------------------------------*/
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social 
                     END  AS NOM_ORDEN_BENE_GARAN,
                     /*---------------------------------------------------*/
                     
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   /*FROM CAPTA_TRANSFERENCIA_CERTDEP I1, SOCIOS S1
                   WHERE I1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                     AND I1.CODIGO_PLAZO NOT IN (SELECT PRC.CODIGO_PLAZO
                         FROM CAPTA_CERTDEP_PRECANCELA PRC
                         where PRC.CODIGO_SOCIO=C.CODIGO_SOCIO)
                     AND I1.CODIGO_SOCIO = C.CODIGO_SOCIO
                     AND  I1.CODIGO_PLAZO IN
                     ( SELECT CODIGO_PLAZO FROM CAPTA_CERTIFICADOS_DEPOSITO I2
                       WHERE  TRUNC(I2.FECHA_VENCIMIENTO) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                       AND I2.ESTADO = 'C')*;*/
                       
                   /*-----------------------------------------------*/
                   
                  FROM CAPTA_TRANSFERENCIA_CERTDEP I1
                  inner join ( 
                          select p.*, 
                         pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                         pnn.razon_social
                  from VIMACOOP.pers_personas p
                  left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                  )S1 on  I1.CODIGO_SOCIO = S1.CODIGO_PERSONA          
                  WHERE I1.CODIGO_PLAZO NOT IN (SELECT PRC.CODIGO_PLAZO
                                                FROM CAPTA_CERTDEP_PRECANCELA PRC
                                                where PRC.CODIGO_SOCIO=C.CODIGO_SOCIO)
                  AND I1.CODIGO_SOCIO = C.CODIGO_SOCIO
                  AND  I1.CODIGO_PLAZO IN ( SELECT CODIGO_PLAZO FROM CAPTA_CERTIFICADOS_DEPOSITO I2
                                            WHERE  TRUNC(I2.FECHA_VENCIMIENTO) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                                            AND I2.ESTADO = 'C');
                   
                    
                   /*-----------------------------------------------*/
                  COMMIT;
                    --------------------------------------------
                  --SACA NC INVERSIONES PRE-CANCELADAS
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                      /*-------------------------------------------*/
                      
                      case when length(S1.numero_identificacion)=13 then 'R' 
                      when length(S1.numero_identificacion)=10 then 'C' 
                      else 'P' end AS TIPO_ID,
                       
                      /*-------------------------------------------*/       
                           
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*----------------------------------------------*/
                     
                     S1.numero_identificacion as IDENTIFICACION,
                      
                     /*----------------------------------------------*/
                     
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*---------------------------------------------*/
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                      
                     /*---------------------------------------------*/
                     
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PAIS,
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    /*----------------------------------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,

                     
                    /*----------------------------------------------------------*/
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )CANTON,
                     'INV' TIPO_OPERACION,                 
                     lpad(I1.CODIGO_PLAZO,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     round(I1.TOTAL,2)  AS VAL_CREDITO,
                     0  AS VAL_EFECTIVO,
                     0  AS VAL_CHEQUE,
                     round(I1.TOTAL,2)  AS VAL_TOTAL,
                     '12' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /*CASE WHEN S1.CODIGO_IDENTIFICACION = 'R' THEN S1.MCLI_RAZON_SOCIAL
                     ELSE
                     S1.MCLI_APELLIDO_PAT ||' '||S1.MCLI_APELLIDO_MAT||' '||S1.MCLI_NOMBRES
                     END  AS NOM_ORDEN_BENE_GARAN,*/ 
                     /*-----------------------------------------------------------*/
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOM_ORDEN_BENE_GARAN,
                      
                     /*-----------------------------------------------------------*/
                     
                     
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   /*FROM CAPTA_CERTIFICADOS_DEPOSITO I1, SOCIOS S1,CAPTA_CERTDEP_PRECANCELA PRC
                     WHERE I1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                     AND I1.CODIGO_PLAZO  = PRC.CODIGO_PLAZO
                     AND I1.CODIGO_SOCIO = PRC.CODIGO_SOCIO
                     AND PRC.CODIGO_SOCIO = S1.CODIGO_SOCIO
                     AND I1.ESTADO = 'C'
                     AND PRC.CODIGO_SOCIO = C.CODIGO_SOCIO
                     AND TRUNC(PRC.FECHA_VENCIMIENTO_ULTIMA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin);*/ 
                    /*--------------------------------------------------------------------------------*/ 
                    
                    FROM CAPTA_CERTDEP_PRECANCELA PRC , 
                         CAPTA_CERTIFICADOS_DEPOSITO I1
                    inner join ( 
                          select p.*,
                                 pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                                 pnn.razon_social
                          from VIMACOOP.pers_personas p
                          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                          left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    )S1 on  I1.CODIGO_SOCIO = S1.CODIGO_PERSONA 

                    WHERE I1.CODIGO_PLAZO  = PRC.CODIGO_PLAZO
                    AND I1.CODIGO_SOCIO = PRC.CODIGO_SOCIO
                    AND PRC.CODIGO_SOCIO = S1.CODIGO_PERSONA 
                    AND I1.ESTADO = 'C'
                    AND PRC.CODIGO_SOCIO = C.CODIGO_SOCIO
                    AND TRUNC(PRC.FECHA_VENCIMIENTO_ULTIMA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin);
                    
                    /*--------------------------------------------------------------------------------*/ 
                     
                  COMMIT;
 
                  --SACA ND INVERSIONES
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*-----------------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*-----------------------------------------------*/
                     
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*------------------------------------------*/
                     
                     S1.numero_identificacion as IDENTIFICACION,
                      
                     /*------------------------------------------*/
                     
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/
                     /*---------------------------------------*/
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                      
                     /*---------------------------------------*/
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PAIS,
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/
                    /*----------------------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,

                     
                    /*----------------------------------------------*/ 
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=I1.CODIGO_SUCURSAL
                     )CANTON,
                     'AHO' TIPO_OPERACION,                 
                     lpad(I1.CODIGO_PLAZO,20,'0') AS NUM_CUENTA,
                     round(I1.CAPITAL,2) AS VAL_DEBITO,
                     0  AS VAL_CREDITO,
                     0  AS VAL_EFECTIVO,
                     0  AS VAL_CHEQUE,
                     round(I1.CAPITAL,2) AS VAL_TOTAL,
                     '06' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /*CASE WHEN S1.CODIGO_IDENTIFICACION = 'R' THEN S1.MCLI_RAZON_SOCIAL
                     ELSE
                     S1.MCLI_APELLIDO_PAT ||' '||S1.MCLI_APELLIDO_MAT||' '||S1.MCLI_NOMBRES
                     END  AS NOM_ORDEN_BENE_GARAN,*/ 
                     /*--------------------------------------------*/
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOM_ORDEN_BENE_GARAN,
                      
                     /*--------------------------------------------*/
                     
                     
                     'NA' AS INST_ORIG_DEST,
                     
                    (SELECT lpad(CP.CUEN_NUMERO_CUENTA,20,'0') FROM CAPTA_CUENTAS_CERT_DEPOSITO CP
                     WHERE CP.CODIGO_PLAZO= I1.CODIGO_PLAZO
                     AND   cp.ACREDITA=1)                      
                     AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   /*FROM CAPTA_CERTIFICADOS_DEPOSITO I1, SOCIOS S1
                   WHERE TRUNC(FECHA_CAPTACION) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_SOCIO= I1.CODIGO_SOCIO
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO
                    AND I1.ESTADO NOT IN('A','D');*/ 
                   /*-------------------------------------------------*/
                   
                    FROM CAPTA_CERTIFICADOS_DEPOSITO I1
                    inner join ( 
                        select p.*,
                               pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                               pnn.razon_social
                        from VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    )S1 on  I1.CODIGO_SOCIO = S1.CODIGO_PERSONA 

                    WHERE TRUNC(FECHA_CAPTACION) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_PERSONA = C.CODIGO_SOCIO
                    AND I1.ESTADO NOT IN('A','D');
                   
                   /*-------------------------------------------------*/ 
                    
                    
                  COMMIT;
                   --SACA DEPOSITOS EN TODOS PRODUCTOS
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/
                     /*------------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*------------------------------------------*/         
                       
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*---------------------------------------*/
                     
                     S1.numero_identificacion as IDENTIFICACION,
                      
                     /*---------------------------------------*/
                     
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     
                     /*-----------------------------------*/ 
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                     
                     /*-----------------------------------*/
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PAIS,
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    /*--------------------------------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,

                     
                    /*--------------------------------------------------------*/
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )CANTON,
                     UIF.TIPO_OPERACION,
                     lpad(T1.CUEN_NUMERO_CUENTA,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     0 AS VAL_CREDITO,
                     T1.MOVI_TOTAL_EFEC  AS VAL_EFECTIVO,
                     T1.MOVI_TOTAL_CHEQ   VAL_CHEQUE,
                     T1.MOVI_TOTAL_TRANSA AS VAL_TOTAL,
                     uif.tipo_transaccion AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOM_ORDEN_BENE_GARAN,*/ 
                     /*---------------------------------------*/
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOM_ORDEN_BENE_GARAN,
                      
                     /*---------------------------------------*/
                     
                     'NA' AS INST_ORIG_DEST,
                     lpad(T1.CUEN_NUMERO_CUENTA,20,'0')  AS NUM_CTA_ODENBENE,
                      1 num_operaciones
                   /*FROM CAPTA_TRANSACCIONES_TN T1, CAPTA_CUENTAS_SOCIOS C1, SOCIOS S1,CONF_CODIGO_TRANSA_ROTEF UIF
                    WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND C1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('03')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO;*/ 
                    /*-------------------------------------------------------*/
                    
                    FROM CAPTA_TRANSACCIONES_TN T1,
                         CONF_CODIGO_TRANSA_ROTEF UIF,
                         CAPTA_CUENTAS_SOCIOS C1
                    inner join ( 
                        select p.*,
                               pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                               pnn.razon_social
                        from VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    )S1 on  C1.CODIGO_SOCIO = S1.CODIGO_PERSONA  
                    WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('03')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_PERSONA = C.CODIGO_SOCIO;
                     
                    /*-------------------------------------------------------*/                    
                    
                  COMMIT;
 ----- RETIROS  
  
                 insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*-----------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*-----------------------------------------*/        
                           
                           
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*-------------------------------------*/ 
                     
                     S1.numero_identificacion as IDENTIFICACION,
                     
                     /*-------------------------------------*/
                     
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*----------------------------------------------------*/
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                      
                     /*----------------------------------------------------*/
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PAIS,
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    /*--------------------------------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,
                     
                    /*--------------------------------------------------------*/
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )CANTON,
                     UIF.TIPO_OPERACION,
                    lpad(T1.CUEN_NUMERO_CUENTA,20,'0') AS NUM_CUENTA,
                    0 AS VAL_DEBITO,
                     0 AS VAL_CREDITO,
                     T1.MOVI_TOTAL_EFEC  AS VAL_EFECTIVO,
                     0   VAL_CHEQUE,
                     T1.MOVI_TOTAL_TRANSA AS VAL_TOTAL,
                     uif.tipo_transaccion AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOM_ORDEN_BENE_GARAN,*/ 
                     /*----------------------------------------------*/
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOM_ORDEN_BENE_GARAN,
                     
                     /*----------------------------------------------*/
                     
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   /*FROM CAPTA_TRANSACCIONES_TN T1, CAPTA_CUENTAS_SOCIOS C1, SOCIOS S1,CONF_CODIGO_TRANSA_ROTEF UIF
                  WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND C1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('71')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO;*/
                   /*-----------------------------------------------------*/
                   
                   FROM CAPTA_TRANSACCIONES_TN T1, 
                         CONF_CODIGO_TRANSA_ROTEF UIF,
                         CAPTA_CUENTAS_SOCIOS C1
                    inner join ( 
                        select p.*,
                               pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                               pnn.razon_social
                        from VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    )S1 on S1.CODIGO_PERSONA = C1.CODIGO_SOCIO
                    WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('71')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_PERSONA = C.CODIGO_SOCIO;
                    
                   /*-----------------------------------------------------*/ 
                   
                  COMMIT;
       
                  --SACA N/D y N/C DE TRANSACCIONES NORMALES DESDE CONTA (SPI)
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/
                     /*----------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*----------------------------------------*/
                     
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*------------------------------------*/
                     
                      S1.numero_identificacion as IDENTIFICACION,
                      
                     /*------------------------------------*/
                     
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*--------------------------------------------------*/ 
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                     
                     /*--------------------------------------------------*/
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PAIS,
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    /*-----------------------------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,
                    
                    /*-----------------------------------------------------*/
                    
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )CANTON,
                     UIF.TIPO_OPERACION,
                     lpad(T1.CUEN_NUMERO_CUENTA,20,'0') AS NUM_CUENTA,
                     CASE WHEN UIF.TIPO_TRANSACCION = '04' THEN
                        round(T1.MOVI_TOTAL_EFEC,2)
                     ELSE 0 END AS VAL_DEBITO,
                     CASE WHEN UIF.TIPO_TRANSACCION = '05' THEN
                        round(T1.Movi_Total_Efec,2)
                     ELSE 0 END AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0 AS  VAL_CHEQUE,
                     T1.MOVI_TOTAL_TRANSA AS VAL_TOTAL,
                     uif.Tipo_Transaccion AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PAIS_DESTINO,
                     f_obtener_datos_spi(T1.CODIGO_MOVIMIENTO,'S','N','N') --nombre persona
                     NOM_ORDEN_BENE_GARAN,
                     substr(f_obtener_datos_spi(T1.CODIGO_MOVIMIENTO,'N','N','S'),1,70)
                    AS INST_ORIG_DEST,
                     f_obtener_datos_spi(T1.CODIGO_MOVIMIENTO,'N','S','N') --#CUENTA ORIGEN
                     NUM_CTA_ODENBENE,
                     1 num_operaciones
                   /*FROM CAPTA_TRANSACCIONES_TN T1, CAPTA_CUENTAS_SOCIOS C1,SOCIOS S1,CONF_CODIGO_TRANSA_ROTEF UIF
                  WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND C1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('05')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO;*/ 
                    /*---------------------------------------------------*/
                    
                    FROM CAPTA_TRANSACCIONES_TN T1,
                         CONF_CODIGO_TRANSA_ROTEF UIF,
                         CAPTA_CUENTAS_SOCIOS C1
                    inner join ( 
                      select p.*,
                             pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                             pnn.razon_social
                      from VIMACOOP.pers_personas p
                      left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                      left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    )S1 on S1.CODIGO_PERSONA = C1.CODIGO_SOCIO 
                    WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('05')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_PERSONA = C.CODIGO_SOCIO;
                     
                    /*---------------------------------------------------*/
                    
                    
                  COMMIT;
                   ---------------------------------------
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*--------------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*--------------------------------------------*/        
                           
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*------------------------------------------*/
                     
                     S1.numero_identificacion as IDENTIFICACION,
                      
                     /*------------------------------------------*/
                     
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*--------------------------------*/ 
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                     
                     /*--------------------------------*/ 
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PAIS,
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    /*--------------------------------------------------------*/
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION, 
                    /*--------------------------------------------------------*/
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )PROVINCIA,
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL
                     )CANTON,
                     UIF.TIPO_OPERACION,
                     lpad(T1.CUEN_NUMERO_CUENTA,20,'0') AS NUM_CUENTA,
                     CASE WHEN UIF.TIPO_TRANSACCION = '04' THEN
                        T1.MOVI_TOTAL_EFEC
                     ELSE 0 END AS VAL_DEBITO,
                     CASE WHEN UIF.TIPO_TRANSACCION = '05' THEN
                        T1.Movi_Total_Efec
                     ELSE 0 END AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0 AS  VAL_CHEQUE,
                     T1.MOVI_TOTAL_TRANSA AS VAL_TOTAL,
                     uif.Tipo_Transaccion AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=T1.CODIGO_SUCURSAL) PAIS_DESTINO,
                     
                     CASE WHEN t1.codigo_transaccion=4 AND t1.Codigo_Concepto =89 THEN
                      f_obtener_datos_csi(T1.CODIGO_MOVIMIENTO,'S','N','N') --CSI
                     ELSE
                     F_OBT_DATOS_SPI_ENV (t1.codigo_transaccion,t1.Codigo_Concepto,t1.movi_numero_comprob,
                                         t1.movi_total_transa,c1.cuen_numero_cuenta,c1.codigo_producto,
                                         t1.movi_observac,'S','N','N')
                     END NOM_ORDEN_BENE_GARAN,
                     
                     CASE WHEN t1.codigo_transaccion=4 AND t1.Codigo_Concepto =89 THEN
                       substr(f_obtener_datos_csi(T1.CODIGO_MOVIMIENTO,'N','N','S'),1,70)--CSI
                
                     ELSE
                      substr(F_OBT_DATOS_SPI_ENV (t1.codigo_transaccion,t1.Codigo_Concepto,t1.movi_numero_comprob,
                                        t1.movi_total_transa,c1.cuen_numero_cuenta,c1.codigo_producto,
                                        t1.movi_observac,
                                        'N','N','S'),1,70)
                     END INST_ORIG_DEST,
                     
                     CASE WHEN t1.codigo_transaccion=4 AND t1.Codigo_Concepto =89 THEN
                       f_obtener_datos_csi(T1.CODIGO_MOVIMIENTO,'N','S','N') --CSI
                  
                     ELSE
                      F_OBT_DATOS_SPI_ENV (t1.codigo_transaccion,t1.Codigo_Concepto,t1.movi_numero_comprob,
                                        t1.movi_total_transa,c1.cuen_numero_cuenta,c1.codigo_producto,
                                        t1.movi_observac,
                                        'N','S','N')
                     END NUM_CTA_ODENBENE,
                  1 num_operaciones
                 /*FROM CAPTA_TRANSACCIONES_TN T1, CAPTA_CUENTAS_SOCIOS C1,SOCIOS S1,CONF_CODIGO_TRANSA_ROTEF UIF
                  WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND C1.CODIGO_SOCIO = S1.CODIGO_SOCIO
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('04')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO;*/ 
                   /*------------------------------------------------------------------*/
                   
                    FROM CAPTA_TRANSACCIONES_TN T1, 
                         CONF_CODIGO_TRANSA_ROTEF UIF,
                         CAPTA_CUENTAS_SOCIOS C1
                    inner join ( 
                        select p.*,
                               pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                               pnn.razon_social
                        from VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    )S1 on S1.CODIGO_PERSONA = C1.CODIGO_SOCIO
                    WHERE T1.CODIGO_ACT_FINANCIERA = 1
                    AND C1.CODIGO_ACT_FINANCIERA = 1
                    AND T1.CODIGO_PRODUCTO = C1.CODIGO_PRODUCTO
                    AND T1.CUEN_NUMERO_CUENTA = C1.CUEN_NUMERO_CUENTA
                    AND T1.CODIGO_MONEDA = C1.CODIGO_MONEDA
                    AND T1.CODIGO_EMPRESA = C1.CODIGO_EMPRESA
                    AND TRUNC(T1.MOVI_FECHA_TRANSA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND UIF.CODIGO_ACT_FINANCIERA = T1.CODIGO_ACT_FINANCIERA
                    AND UIF.CODIGO_PRODUCTO = T1.CODIGO_PRODUCTO
                    AND UIF.CODIGO_TRANSACCION = T1.CODIGO_TRANSACCION
                    AND UIF.CODIGO_CONCEPTO = T1.CODIGO_CONCEPTO
                    AND UIF.CODIGO_TIPO_CLI = T1.CODIGO_TIPO_CLI
                    AND UIF.CODIGO_MONEDA = T1.CODIGO_MONEDA
                    AND UIF.CODIGO_EMPRESA = T1.CODIGO_EMPRESA
                    AND UIF.TIPO_TRANSACCION IN('04')
                    AND T1.MOVI_TOTAL_TRANSA <> 0
                    AND S1.CODIGO_PERSONA= C.CODIGO_SOCIO;
                    
                   /*------------------------------------------------------------------*/
                  ----------------------
                  ---------------------------------------

     --SACA ND DE PAGOS CREDITO
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*-------------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*-------------------------------------------*/        
                       
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*----------------------------------------*/
                     
                     S1.numero_identificacion as IDENTIFICACION,
                      
                     /*----------------------------------------*/
                     
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*-----------------------------------------*/
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                      
                     /*-----------------------------------------*/
                     
                     /*(select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,*/ 
                     /*-----------------------------------*/
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL = (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PAIS,
                      
                     /*-----------------------------------*/
                     
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    /*-----------------------------------------*/ 
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,
                    
                    /*-----------------------------------------*/ 
                    
                     /*(select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,*/ 
                     
                     /*--------------------------------------*/ 
                     
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL = (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PROVINCIA,
                     
                     /*--------------------------------------*/ 
                     
                     /*(select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,*/ 
                     /*-------------------------------------------*/ 
                     
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=(SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)

                     )CANTON,
                     
                     /*-------------------------------------------*/ 
                     
                     
                     'PRE' TIPO_OPERACION,
                     lpad(P1.NUMERO_CREDITO,20,'0') AS NUM_CUENTA,
                     round(P1.VALOR,2) AS VAL_DEBITO,
                     0 AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0  VAL_CHEQUE,
                     round(P1.VALOR,2) AS VAL_TOTAL,
                     '13' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /*nvl((select (select max(gara_nombres || ' ' || gara_apellidos)
                     from socios_garantes_datos_general 
                     where codigo_numero_id=numero_id and codigo_socio=s1.codigo_socio
                     ) apellidos
                     from cred_garantias_fiduciarias gf
                     where  gf.numero_credito=cc1.numero_credito
                     and rownum=1),CC1.NUMERO_CREDITO) NOM_ORDEN_BENE_GARAN,*/ 
                     /*----------------------------------------------------------*/
                     nvl((select (select max(gara_nombres || ' ' || gara_apellidos)
                     from socios_garantes_datos_general 
                     where codigo_numero_id=numero_id and codigo_socio=s1.codigo_persona

                     ) apellidos
                     from cred_garantias_fiduciarias gf
                     where  gf.numero_credito=cc1.numero_credito
                     and rownum=1),CC1.NUMERO_CREDITO) NOM_ORDEN_BENE_GARAN,
                      
                     /*----------------------------------------------------------*/
                    
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   /*FROM CRED_CABECERA_PAGOS_CREDITO P1, SOCIOS S1, CRED_CREDITOS CC1
                  WHERE TRUNC(P1.FECHA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO
                    AND S1.CODIGO_SOCIO = CC1.CODIGO_SOCIO
                    AND P1.NUMERO_CREDITO = CC1.NUMERO_CREDITO
                    AND P1.VALOR >=0.99
                    AND P1.NUMERO_CREDITO NOT IN
                    (SELECT ch1.numero_credito
                     FROM (select v.numero_credito, max(v.fecfincal) fecfincal from cred_tabla_amortiza_variable v  group by v.numero_credito) CA,
                          (select numero_credito, max(FECHA) FECHA_CANCELACION from CRED_CABECERA_PAGOS_CREDITO group by numero_credito)PE,
                           CRED_HISTORIAL_CREDITOS CH1
                      WHERE TRUNC(CH1.FECHA_GENERA) = Pd_FechaFin + 1
                      AND  CH1.NUMERO_CREDITO  = CC1.Numero_Credito
                      AND  PE.NUMERO_CREDITO  = CH1.Numero_Credito
                       AND CA.Numero_Credito=PE.NUMERO_CREDITO
                      AND TRUNC(PE.FECHA_CANCELACION) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                      AND TRUNC(PE.FECHA_CANCELACION) < TRUNC(CA.fecfincal)
                      AND CH1.ESTADO_CRED='C'
                      AND CH1.CODIGO_SOCIO=C.CODIGO_SOCIO
                    );*/ 
                    /*---------------------------------------------------------*/
                    
                    FROM CRED_CABECERA_PAGOS_CREDITO P1, 
                         CRED_CREDITOS CC1
                    inner join ( 
                    select p.*,
                           pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                           pnn.razon_social
                    from VIMACOOP.pers_personas p
                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    )S1 on S1.CODIGO_PERSONA = CC1.CODIGO_SOCIO
                    WHERE TRUNC(P1.FECHA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_PERSONA = C.CODIGO_SOCIO
                    AND P1.NUMERO_CREDITO = CC1.NUMERO_CREDITO
                    AND P1.VALOR >=0.99
                    AND P1.NUMERO_CREDITO NOT IN
                    (SELECT ch1.numero_credito
                    FROM (select v.numero_credito, max(v.fecfincal) fecfincal from cred_tabla_amortiza_variable v  group by v.numero_credito) CA,
                    (select numero_credito, max(FECHA) FECHA_CANCELACION from CRED_CABECERA_PAGOS_CREDITO group by numero_credito)PE,
                     CRED_HISTORIAL_CREDITOS CH1
                    WHERE TRUNC(CH1.FECHA_GENERA) = Pd_FechaFin + 1
                    AND  CH1.NUMERO_CREDITO  = CC1.Numero_Credito
                    AND  PE.NUMERO_CREDITO  = CH1.Numero_Credito
                    AND CA.Numero_Credito=PE.NUMERO_CREDITO
                    AND TRUNC(PE.FECHA_CANCELACION) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND TRUNC(PE.FECHA_CANCELACION) < TRUNC(CA.fecfincal)
                    AND CH1.ESTADO_CRED='C'
                    AND CH1.CODIGO_SOCIO=C.CODIGO_SOCIO
                    );
                    /*---------------------------------------------------------*/
                    
                  COMMIT;
             
                  --PRECANCELACI?N DE CR?DITO
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*-------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*-------------------------------------*/        
                           
                           
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*-------------------------------------------*/ 
                     
                     S1.numero_identificacion as IDENTIFICACION,
                     
                     /*-------------------------------------------*/
                     
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*----------------------------------------------*/
                     
                     (case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end) AS NOMBRES,
                      
                     /*----------------------------------------------*/
                     
                     /*(select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,*/ 
                     /*---------------------------------------*/
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL in (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PAIS,
                      
                     /*---------------------------------------*/
                     
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    /*---------------------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,
                     
                    /*---------------------------------------------*/
                    
                     /*(select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,*/ 
                     /*--------------------------------------*/
                     
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL = (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PROVINCIA,
                      
                     /*--------------------------------------*/
                     /*(select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,*/ 
                     /*------------------------------------------*/
                     
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=(SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)

                     )CANTON,
                      
                     /*------------------------------------------*/
                     
                     'PRE' TIPO_OPERACION,
                     lpad(P1.NUMERO_CREDITO,20,'0') AS NUM_CUENTA,
                     round(P1.VALOR,2) AS VAL_DEBITO,
                     0 AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0  VAL_CHEQUE,
                     round(P1.VALOR,2) AS VAL_TOTAL,
                     '23' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /*nvl((select (select max(gara_nombres || ' ' || gara_apellidos)
                     from socios_garantes_datos_general 
                     where codigo_numero_id=numero_id and codigo_socio=s1.codigo_socio
                     ) apellidos
                     from cred_garantias_fiduciarias gf
                     where  gf.numero_credito=cc1.numero_credito
                     and rownum=1),CC1.NUMERO_CREDITO) NOM_ORDEN_BENE_GARAN,*/  
                     
                     /*--------------------------------------*/
                     
                     nvl((select (select max(gara_nombres || ' ' || gara_apellidos)
                     from socios_garantes_datos_general 
                     where codigo_numero_id=numero_id and codigo_socio=s1.codigo_persona

                     ) apellidos
                     from cred_garantias_fiduciarias gf
                     where  gf.numero_credito=cc1.numero_credito
                     and rownum=1),CC1.NUMERO_CREDITO) NOM_ORDEN_BENE_GARAN,
                     
                      
                     /*--------------------------------------*/
                      
                    'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                   /*FROM CRED_CABECERA_PAGOS_CREDITO P1, SOCIOS S1, CRED_CREDITOS CC1
                  WHERE TRUNC(P1.FECHA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO
                    AND S1.CODIGO_SOCIO = CC1.CODIGO_SOCIO
                    AND P1.NUMERO_CREDITO = CC1.NUMERO_CREDITO
                    AND P1.VALOR >=0.99
                    AND P1.NUMERO_CREDITO IN
                    (SELECT ch1.numero_credito
                     FROM (select v.numero_credito, max(v.fecfincal) fecfincal from cred_tabla_amortiza_variable v  group by v.numero_credito) CA,
                          (select numero_credito, max(FECHA) FECHA_CANCELACION from CRED_CABECERA_PAGOS_CREDITO group by numero_credito)PE,
                           CRED_HISTORIAL_CREDITOS CH1
                      WHERE TRUNC(CH1.FECHA_GENERA) = Pd_FechaFin + 1
                      AND  CH1.NUMERO_CREDITO  = CC1.Numero_Credito
                      AND  PE.NUMERO_CREDITO  = CH1.Numero_Credito
                       AND CA.Numero_Credito=PE.NUMERO_CREDITO
                      AND TRUNC(PE.FECHA_CANCELACION) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                      AND TRUNC(PE.FECHA_CANCELACION) < TRUNC(CA.fecfincal)
                      AND CH1.ESTADO_CRED='C'
                      AND CH1.CODIGO_SOCIO=C.CODIGO_SOCIO
                    );*/
                    
                    /*-------------------------------------------------------------*/ 
                    
                    FROM CRED_CABECERA_PAGOS_CREDITO P1, 
                    CRED_CREDITOS CC1
                    inner join ( 
                        select p.*,
                               pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                               pnn.razon_social
                        from VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    )S1 on S1.CODIGO_PERSONA = CC1.CODIGO_SOCIO

                    WHERE TRUNC(P1.FECHA) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_PERSONA = C.CODIGO_SOCIO
                    AND P1.NUMERO_CREDITO = CC1.NUMERO_CREDITO
                    AND P1.VALOR >=0.99
                    AND P1.NUMERO_CREDITO IN
                    (SELECT ch1.numero_credito
                     FROM (select v.numero_credito, max(v.fecfincal) fecfincal from cred_tabla_amortiza_variable v  group by v.numero_credito) CA,
                          (select numero_credito, max(FECHA) FECHA_CANCELACION from CRED_CABECERA_PAGOS_CREDITO group by numero_credito)PE,
                           CRED_HISTORIAL_CREDITOS CH1
                      WHERE TRUNC(CH1.FECHA_GENERA) = Pd_FechaFin + 1
                      AND  CH1.NUMERO_CREDITO  = CC1.Numero_Credito
                      AND  PE.NUMERO_CREDITO  = CH1.Numero_Credito
                       AND CA.Numero_Credito=PE.NUMERO_CREDITO
                      AND TRUNC(PE.FECHA_CANCELACION) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                      AND TRUNC(PE.FECHA_CANCELACION) < TRUNC(CA.fecfincal)
                      AND CH1.ESTADO_CRED='C'
                      AND CH1.CODIGO_SOCIO=C.CODIGO_SOCIO
                    );
                    
                    /*-------------------------------------------------------------*/

                  COMMIT;

                  --======================================
                  --SACA NC DE CREDITO LIQUIDADOS
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*---------------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*---------------------------------------------*/         
                           
                           
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     S1.numero_identificacion as IDENTIFICACION,

                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*---------------------------------------------*/ 
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                     
                     /*---------------------------------------------*/ 
                     
                     /*(select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,*/ 
                     /*-------------------------------------------------*/
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL in (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PAIS,
                      
                     /*-------------------------------------------------*/
                     
                     
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    /*-------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,
                     
                    /*-------------------------------*/
                    
                    /* (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,*/ 
                     /*---------------------------------------------*/
                     
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL = (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PROVINCIA,
                      
                     /*---------------------------------------------*/
                     
                     
                     /*(select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,*/ 
                     
                     /*-------------------------------*/
                     
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=(SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)

                     )CANTON,
                      
                     /*-------------------------------*/
                     'PRE' TIPO_OPERACION,
                     lpad(CC1.NUMERO_CREDITO,20,'0') AS NUM_CUENTA,
                     0 AS VAL_DEBITO,
                     round(CC1.MONTO_REAL,2) AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0  VAL_CHEQUE,
                     round(CC1.MONTO_REAL,2) AS VAL_TOTAL,
                     '11' AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                      /*nvl((select (select max(gara_nombres || ' ' || gara_apellidos)
                     from socios_garantes_datos_general 
                     where codigo_numero_id=numero_id and codigo_socio=s1.codigo_socio
                     ) apellidos
                     from cred_garantias_fiduciarias gf
                     where  gf.numero_credito=cc1.numero_credito
                     and rownum=1),CC1.NUMERO_CREDITO) NOM_ORDEN_BENE_GARAN,*/
                     
                     /*------------------------------*/
                     
                     nvl((select (select max(gara_nombres || ' ' || gara_apellidos)
                     from socios_garantes_datos_general 
                     where codigo_numero_id=numero_id and codigo_socio=s1.codigo_persona

                     ) apellidos
                     from cred_garantias_fiduciarias gf
                     where  gf.numero_credito=cc1.numero_credito
                     and rownum=1),CC1.NUMERO_CREDITO) NOM_ORDEN_BENE_GARAN,
                     
                     /*------------------------------*/                         
                     
                     
                    
                     'NA' AS INST_ORIG_DEST,
                     'NA' AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                  /* FROM SOCIOS S1, CRED_CREDITOS CC1
                  WHERE TRUNC(CC1.FECHA_CREDITO) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                    AND S1.CODIGO_SOCIO = C.CODIGO_SOCIO
                    AND CC1.ESTADO_CRED IN('L','C')
                    AND S1.CODIGO_SOCIO = CC1.CODIGO_SOCIO
                    and CC1.MONTO_REAL >0;*/ 
                  /*--------------------------*/ 
                  
                  FROM CRED_CREDITOS CC1
                  inner join ( 
                      select p.*,
                             pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                             pnn.razon_social
                      from VIMACOOP.pers_personas p
                      left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                      left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                  )S1 on S1.CODIGO_PERSONA = CC1.CODIGO_SOCIO
                  WHERE TRUNC(CC1.FECHA_CREDITO) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                  AND S1.CODIGO_PERSONA = C.CODIGO_SOCIO
                  AND CC1.ESTADO_CRED IN('L','C')
                  and CC1.MONTO_REAL >0;
                  
                  /*--------------------------*/  
                    
                    
                  COMMIT;
 
                  --======================================
                  -- SACA TRANSFERENCIAS ND
                  insert into TEMP_ROTEF_TEMPORAL
                  SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*-----------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*-----------------------------------------*/        
                           
                           
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*-------------------------------------*/
                     
                     S1.numero_identificacion as IDENTIFICACION,

                      
                     /*-------------------------------------*/
                     /*(CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     /*---------------------------------*/
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                      
                     
                     /*---------------------------------*/
                     
                     
                     /*(select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,*/ 
                     /*-------------------------------------*/
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL in (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PAIS,
                      
                     /*-------------------------------------*/
                     
                     
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/ 
                    /*------------------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,

                     
                    /*------------------------------------------*/
                     /*(select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,*/ 
                     /*------------------------------------------*/
                     
                     (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL = (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PROVINCIA,
                      
                     /*------------------------------------------*/
                     
                     /*(select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,*/ 
                     /*-------------------------------------------*/
                     
                     (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=(SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)

                     )CANTON,
                                           
                     /*-------------------------------------------*/
                     
                     UIF.TIPO_OPERACION,
                     lpad(TR1.NUM_CUENTA_ORI,20,'0') AS NUM_CUENTA,
                     CASE WHEN UIF.TIPO_TRANSACCION = '21' THEN
                        round(TR1.VALOR_TRANSF,2)
                     ELSE 0 END AS VAL_DEBITO,
                     CASE WHEN UIF.TIPO_TRANSACCION = '22' THEN
                        round(TR1.VALOR_TRANSF,2)
                     ELSE 0 END AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0 AS  VAL_CHEQUE,
                     round(TR1.VALOR_TRANSF,2) AS VAL_TOTAL,
                     UIF.TIPO_TRANSACCION AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /*(select  x1.mcli_numero_id ||'-'||
                     (CASE WHEN x1.SING_TIPOPERSONA = 1 THEN
                         x1.MCLI_APELLIDO_PAT ||' '|| x1.MCLI_APELLIDO_MAT  ||' '|| x1.MCLI_NOMBRES
                       ELSE x1.MCLI_RAZON_SOCIAL END
                     ) 
                       from socios x1 , capta_cuentas_socios x2
                       where x1.codigo_socio = x2.codigo_socio
                         and tr1.codigo_producto_d = x2.codigo_producto
                         and tr1.num_cuenta_d = x2.cuen_numero_cuenta
                     )NOM_ORDEN_BENE_GARAN,*/ 
                     /*----------------------------------------*/
                     
                     (select  x1.numero_identificacion ||'-'||
                             (CASE WHEN x1.codigo_tipo_persona = 1 
                              THEN x1.nombres
                               ELSE x1.razon_social END
                             ) 
                       from capta_cuentas_socios x2
                       inner join ( 
                            select p.*,
                                   pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                                   pnn.razon_social
                            from VIMACOOP.pers_personas p
                            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                            left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                       )x1 on x1.CODIGO_PERSONA = x2.CODIGO_SOCIO
                       where tr1.codigo_producto_d = x2.codigo_producto
                        and tr1.num_cuenta_d = x2.cuen_numero_cuenta
                     )NOM_ORDEN_BENE_GARAN,
                      
                     /*----------------------------------------*/
                     
                     
                     /*(select e.nombre from sifv_empresas e
                       where e.codigo_empresa = s1.codigo_empresa
                     ) AS INST_ORIG_DEST,*/ 
                     
                     /*-------------------------------------*/
                     
                     (select e.nombre from sifv_empresas e
                       where e.codigo_empresa = 1
                     ) AS INST_ORIG_DEST,
                      
                     /*-------------------------------------*/
                     
                     
                     lpad(TR1.NUM_CUENTA_D,20,'0') AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                    /*FROM Capta_Transf_Entre_Cuen  TR1,  CONF_CODIGO_TRANSA_ROTEF UIF,CAPTA_CUENTAS_SOCIOS CS1, SOCIOS S1
                      WHERE TR1.CODIGO_ACT_FINANCIERA = UIF.CODIGO_ACT_FINANCIERA
                      AND TR1.CODIGO_PRODUCTO = UIF.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TRANSACCION = UIF.CODIGO_TRANSACCION
                      AND TR1.CODIGO_CONCEPTO = UIF.CODIGO_CONCEPTO
                      AND TR1.CODIGO_TIPO_CLI = UIF.CODIGO_TIPO_CLI
                      AND TR1.CODIGO_ACT_FINANCIERA = CS1.CODIGO_ACT_FINANCIERA
                      AND TR1.CODIGO_PRODUCTO = CS1.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TIPO_CLI = CS1.CODIGO_TIPO_CLI
                      AND TR1.NUM_CUENTA_ORI = CS1.CUEN_NUMERO_CUENTA
                      and s1.codigo_socio = cs1.codigo_socio
                      and trunc(tr1.fecha) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                      and S1.CODIGO_SOCIO = C.CODIGO_SOCIO;*/ 
                      /*---------------------------------------------------------*/
                      FROM Capta_Transf_Entre_Cuen  TR1,  
                           CONF_CODIGO_TRANSA_ROTEF UIF,
                           CAPTA_CUENTAS_SOCIOS CS1
                      inner join ( 
                          select p.*,
                                 pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                                 pnn.razon_social
                          from VIMACOOP.pers_personas p
                          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                          left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                      )S1 on S1.CODIGO_PERSONA = cs1.CODIGO_SOCIO
                      WHERE TR1.CODIGO_ACT_FINANCIERA = UIF.CODIGO_ACT_FINANCIERA
                      AND TR1.CODIGO_PRODUCTO = UIF.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TRANSACCION = UIF.CODIGO_TRANSACCION
                      AND TR1.CODIGO_CONCEPTO = UIF.CODIGO_CONCEPTO
                      AND TR1.CODIGO_TIPO_CLI = UIF.CODIGO_TIPO_CLI
                      AND TR1.CODIGO_ACT_FINANCIERA = CS1.CODIGO_ACT_FINANCIERA
                      AND TR1.CODIGO_PRODUCTO = CS1.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TIPO_CLI = CS1.CODIGO_TIPO_CLI
                      AND TR1.NUM_CUENTA_ORI = CS1.CUEN_NUMERO_CUENTA
                      and trunc(tr1.fecha) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                      and S1.CODIGO_PERSONA = C.CODIGO_SOCIO;
                       
                      /*---------------------------------------------------------*/
                  COMMIT;
 
                  --====================================
                  -- SACA TRANSFERENCIAS NC
                  insert into TEMP_ROTEF_TEMPORAL
                   SELECT
                     /*case when length(S1.MCLI_NUMERO_ID)=13 then 'R' 
                           when length(S1.MCLI_NUMERO_ID)=10 then 'C' 
                           else 'P' end AS TIPO_ID,*/ 
                     /*---------------------------------------------*/
                     
                     case when length(S1.numero_identificacion)=13 then 'R' 
                     when length(S1.numero_identificacion)=10 then 'C' 
                     else 'P' end AS TIPO_ID,
                      
                     /*---------------------------------------------*/        
                         
                     /*S1.MCLI_NUMERO_ID AS IDENTIFICACION,*/ 
                     /*------------------------------------------*/
                     
                     S1.numero_identificacion as IDENTIFICACION,
                      
                     /*------------------------------------------*/
                     
                     /* (CASE WHEN SING_TIPOPERSONA = 1 THEN
                         MCLI_APELLIDO_PAT ||' '|| MCLI_APELLIDO_MAT  ||' '|| MCLI_NOMBRES
                       ELSE S1.MCLI_RAZON_SOCIAL END
                     )  AS NOMBRES,*/ 
                     
                     /*------------------------------------------*/ 
                     
                     case when S1.codigo_tipo_persona = 1 
                     then S1.nombres
                     else S1.razon_social end AS NOMBRES,
                     
                     /*------------------------------------------*/ 
                     /*(select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PAIS,*/ 
                     /*----------------------------------------------*/ 
                     
                     (select CODIGO_PAIS from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL in (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PAIS,
                     
                     /*----------------------------------------------*/
                    /*(SELECT max(substr(mcli_calle_prin||' '||mcli_numerocasa||' Y '||mcli_calle_secu,1,150)) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s1.codigo_socio and codigo_empresa=s1.codigo_empresa) DIRECCION,*/
                    /*-------------------------------------------------*/
                    
                    (select pd.calle_principal||' '||pd.numero_casa||' '||pd.calle_secundaria from VIMACOOP.Pers_Direcciones pd where S1.codigo_persona = pd.codigo_persona 
                     and pd.numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones 
                                               where codigo_persona = S1.codigo_persona and rownum = 1)) DIRECCION,

                     
                    /*-------------------------------------------------*/
                    /* (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )PROVINCIA,*/ 
                    /*-----------------------------------------------*/
                    
                    (select CODIGO_PROVINCIA from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL = (SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)
                     )PROVINCIA,
                     
                    /*-----------------------------------------------*/ 
                    
                    /* (select CODIGO_CANTON from COMP_ROTEF_DIRECCIONES 
                     WHERE CODIGO_SUCURSAL=s1.CODIGO_SUCURSAL
                     )CANTON,*/ 
                     
                     /*------------------------------------------*/
                     
                     (select CODIGO_CANTON 
                      from COMP_ROTEF_DIRECCIONES 
                      WHERE CODIGO_SUCURSAL=(SELECT ss.CODIGO_AGENCIA 
                                               FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(S1.codigo_persona)) ss)

                     )CANTON,
                      
                     /*------------------------------------------*/
                     
                     UIF.TIPO_OPERACION,
                     lpad(TR1.NUM_CUENTA_D,20,'0') AS NUM_CUENTA,
                     CASE WHEN UIF.TIPO_TRANSACCION = '21' THEN
                        round(TR1.VALOR_TRANSF,2)
                     ELSE 0 END AS VAL_DEBITO,
                     CASE WHEN UIF.TIPO_TRANSACCION = '22' THEN
                        round(TR1.VALOR_TRANSF,2)
                     ELSE 0 END AS VAL_CREDITO,
                     0 AS VAL_EFECTIVO,
                     0 AS  VAL_CHEQUE,
                     round(TR1.VALOR_TRANSF,2) AS VAL_TOTAL,
                     UIF.TIPO_TRANSACCION AS TIPO_TRANSAC,
                     'USD' AS MONEDA,
                     593 AS PAIS_DESTINO,
                     /* (select x1.mcli_numero_id ||'-'||
                     (CASE WHEN x1.SING_TIPOPERSONA = 1 THEN
                         x1.MCLI_APELLIDO_PAT ||' '|| x1.MCLI_APELLIDO_MAT  ||' '|| x1.MCLI_NOMBRES
                       ELSE x1.MCLI_RAZON_SOCIAL END
                     ) 
                      from socios x1 , capta_cuentas_socios x2
                       where x1.codigo_socio = x2.codigo_socio
                         and tr1.codigo_producto = x2.codigo_producto
                         and tr1.num_cuenta_ori = x2.cuen_numero_cuenta
                     ) AS NOM_ORDEN_BENE_GARAN, */
                     /*-----------------------------------------*/
                     
                    (select  x1.numero_identificacion ||'-'||
                             (CASE WHEN x1.codigo_tipo_persona = 1 
                              THEN x1.nombres
                               ELSE x1.razon_social END
                             ) 
                       from capta_cuentas_socios x2
                       inner join ( 
                            select p.*,
                                   pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                                   pnn.razon_social
                            from VIMACOOP.pers_personas p
                            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                            left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                       )x1 on x1.CODIGO_PERSONA = x2.CODIGO_SOCIO
                       where tr1.codigo_producto_d = x2.codigo_producto
                        and tr1.num_cuenta_d = x2.cuen_numero_cuenta
                     )NOM_ORDEN_BENE_GARAN,
                     
                     /*-----------------------------------------*/
                     
                     /*(select e.nombre from sifv_empresas e
                       where e.codigo_empresa = s1.codigo_empresa
                     ) AS INST_ORIG_DEST,*/ 
                     /*--------------------------------------*/
                     
                     (select e.nombre from sifv_empresas e
                       where e.codigo_empresa = 1

                     ) AS INST_ORIG_DEST,
                      
                     /*--------------------------------------*/
                     
                      lpad(TR1.Num_Cuenta_Ori,20,'0') AS NUM_CTA_ODENBENE,
                     1 num_operaciones
                    /*FROM Capta_Transf_Entre_Cuen  TR1,  CONF_CODIGO_TRANSA_ROTEF UIF,CAPTA_CUENTAS_SOCIOS CS1, SOCIOS S1
                    WHERE TR1.Codigo_Producto_d = UIF.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TRANSACCION_d = UIF.CODIGO_TRANSACCION
                      AND TR1.CODIGO_CONCEPTO_d = UIF.CODIGO_CONCEPTO
                      AND TR1.CODIGO_TIPO_CLI_d = UIF.CODIGO_TIPO_CLI
                      AND TR1.CODIGO_PRODUCTO_d = CS1.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TIPO_CLI_d = CS1.CODIGO_TIPO_CLI
                      AND TR1.NUM_CUENTA_D = CS1.CUEN_NUMERO_CUENTA
                      and s1.codigo_socio = cs1.codigo_socio
                      and trunc(tr1.fecha) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                      and S1.CODIGO_SOCIO = C.CODIGO_SOCIO;*/ 
                     /*---------------------------------------------*/ 
                     
                      FROM Capta_Transf_Entre_Cuen  TR1,  
                      CONF_CODIGO_TRANSA_ROTEF UIF,
                      CAPTA_CUENTAS_SOCIOS CS1
                      inner join ( 
                          select p.*,
                                 pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno as nombres,
                                 pnn.razon_social
                          from VIMACOOP.pers_personas p
                          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                          left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                      )S1 on S1.CODIGO_PERSONA = CS1.CODIGO_SOCIO
                      WHERE TR1.Codigo_Producto_d = UIF.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TRANSACCION_d = UIF.CODIGO_TRANSACCION
                      AND TR1.CODIGO_CONCEPTO_d = UIF.CODIGO_CONCEPTO
                      AND TR1.CODIGO_TIPO_CLI_d = UIF.CODIGO_TIPO_CLI
                      AND TR1.CODIGO_PRODUCTO_d = CS1.CODIGO_PRODUCTO
                      AND TR1.CODIGO_TIPO_CLI_d = CS1.CODIGO_TIPO_CLI
                      AND TR1.NUM_CUENTA_D = CS1.CUEN_NUMERO_CUENTA
                      and trunc(tr1.fecha) BETWEEN  TRUNC(Pd_FechaIni) AND TRUNC(Pd_FechaFin)
                      and S1.CODIGO_PERSONA = C.CODIGO_SOCIO;
                     
                     /*---------------------------------------------*/ 
                  COMMIT;
      END LOOP;
 
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(DIR,'/','');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(DIR,'.','');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','A');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','E');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','I');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','O');
      UPDATE TEMP_ROTEF_TEMPORAL SET dir=replace(upper(dir),'?','U');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(upper(DIR),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(upper(DIR),'#','');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR=replace(upper(DIR),'?','');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIAL=replace(upper(RAZONSOCIAL),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIAL=replace(upper(RAZONSOCIAL),'.','');
      UPDATE TEMP_ROTEF_TEMPORAL SET DIR='DIRECCION'
      WHERE (LENGTH(DIR)<=8 OR DIR IS NULL);

      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=RAZONSOCIAL
      WHERE SUBSTR(RAZONSOCIALTRX,1,1) NOT IN ('0','1','2','3','4','5','6','7','8','9')
      and tipoproducto not in ('PRE','AHO'); 

      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX='NA'
      WHERE (LENGTH(RAZONSOCIALTRX)<=4 OR RAZONSOCIALTRX IS NULL)
      and tipoproducto not in ('PRE'); 

      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX='NA'
      WHERE (LENGTH(RAZONSOCIALTRX)<=4 OR RAZONSOCIALTRX IS NULL)
      AND TIPOOPERACION NOT IN ('04','05')
      and tipoproducto not in ('PRE'); 

      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX='NA'      
      WHERE TIPOOPERACION NOT IN ('04','05','21','22');
      --WHERE (LENGTH(IFITRX)<=2 OR IFITRX IS NULL);
      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX=replace(upper(IFITRX),'.','');
      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX=replace(upper(IFITRX),'-','');
      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX=replace(upper(IFITRX),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET IFITRX=replace(upper(IFITRX),'''','');

      UPDATE TEMP_ROTEF_TEMPORAL SET NUMPRODUCTOTRX=replace(upper(NUMPRODUCTOTRX),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET NUMPRODUCTOTRX=replace(upper(NUMPRODUCTOTRX),'''','');
     
      UPDATE TEMP_ROTEF_TEMPORAL SET NUMPRODUCTOTRX='NA' 
      WHERE (LENGTH(NUMPRODUCTOTRX)<=2 OR NUMPRODUCTOTRX IS NULL)
      AND TIPOOPERACION NOT IN ('04','05','06','21','22');
       
      
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(RAZONSOCIALTRX,'"','');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(upper(RAZONSOCIALTRX),'?','N');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(upper(RAZONSOCIALTRX),'.','');
      UPDATE TEMP_ROTEF_TEMPORAL SET RAZONSOCIALTRX=replace(upper(RAZONSOCIALTRX),'-','');
      COMMIT;
      
      INSERT INTO TEMP_ROTEF
      select max(tipoidcliente), max(idcliente), max(razonsocial), max(paisnacionalidad), max(dir), max(dirprov), max(dircanton), 
      max(tipoproducto), max(numproducto), 
      sum(valdebito), sum(valcredito), sum(valefectivo), sum(valcheque), 
      CASE WHEN sum(valcredito) >0 OR sum(valefectivo) >0 OR sum(valcheque) >0 THEN 
        sum(valcredito)+sum(valefectivo)+sum(valcheque) 
      ELSE sum(valdebito) END valtotal, 
      max(tipooperacion), max(codmoneda), max(paistrx), max(razonsocialtrx), max(ifitrx),max(numproductotrx), count(numoperaciones) 
      from TEMP_ROTEF_TEMPORAL
      --select * from temp_rotef
      --where idcliente='0704632983'
      group by TIPOOPERACION,idcliente
      ORDER BY idcliente;

      UPDATE TEMP_ROTEF SET RAZONSOCIALTRX='NA'
      WHERE TIPOOPERACION IN('01','02','24','25');

      UPDATE TEMP_ROTEF SET RAZONSOCIALTRX='MAS DE UN ORDENANTE O BENEFICIARIO'
      WHERE TIPOOPERACION IN('04','05');

      UPDATE TEMP_ROTEF SET IFITRX='SININFO'
      WHERE (LENGTH(IFITRX)<=2 OR IFITRX IS NULL OR IFITRX ='NO ENCUENTRA INSTI_FINANCIERA');

      UPDATE TEMP_ROTEF SET NUMPRODUCTOTRX='NA'
      WHERE TIPOOPERACION NOT IN('03','04','05','06','21','22');
      
       UPDATE TEMP_ROTEF SET IFITRX='NA'
      WHERE TIPOOPERACION NOT IN('04','05','21','22');

      UPDATE TEMP_ROTEF SET NUMPRODUCTOTRX=idcliente
      WHERE TIPOOPERACION IN('04','05')
      AND (NUMPRODUCTOTRX='NA' OR NUMPRODUCTOTRX IS NULL OR NUMPRODUCTOTRX='ERROR EN OBTENER REFERENCIA');
      
      UPDATE TEMP_ROTEF SET IFITRX=SUBSTR(IFITRX,15,100)
      WHERE IFITRX LIKE ('%COOP DE A Y C%')
      and TIPOOPERACION IN ('04','05');
      
      UPDATE TEMP_ROTEF SET dir=TRANSLATE(dir,'aeiouaeiou??aeiooaeioucAEIOUAEIOU??AEIOUAEIOUC??-\()"|',
                                      'aeiouaeiouaoaeiooaeioucAEIOUAEIOUAOAEIOOAEIOUCNN '),
                                RAZONSOCIALTRX=TRANSLATE(RAZONSOCIALTRX,'aeiouaeiou??aeiooaeioucAEIOUAEIOU??AEIOUAEIOUC/?-\()"|',
                                        'aeiouaeiouaoaeiooaeioucAEIOUAEIOUAOAEIOOAEIOUC '),
                                IFITRX=TRANSLATE(IFITRX,'aeiouaeiou??aeiooaeioucAEIOUAEIOU??AEIOUAEIOUC/?-\()"|',
                                        'aeiouaeiouaoaeiooaeioucAEIOUAEIOUAOAEIOOAEIOUC '),
                                RAZONSOCIAL=TRANSLATE(RAZONSOCIAL,'aeiouaeiou??aeiooaeioucAEIOUAEIOU??AEIOUAEIOUC?-\()"|',
                                    'aeiouaeiouaoaeiooaeioucAEIOUAEIOUAOAEIOOAEIOUCN ');
    
     UPDATE TEMP_ROTEF SET dir = upper(replace( upper(dir),upper(CHR(241)),'N')),--codigo asci de la ?
                         RAZONSOCIALTRX = upper(replace( upper(RAZONSOCIALTRX),upper(CHR(241)),'N')),
                         IFITRX = upper(replace( upper(IFITRX),upper(CHR(241)),'N')),
                         RAZONSOCIAL    = upper(replace( upper(razonsocial),upper(CHR(241)),'N'));
 
      UPDATE TEMP_ROTEF SET dir = upper(replace(upper(dir),upper(CHR(225)),'A')),
                          RAZONSOCIALTRX = upper(replace(upper(RAZONSOCIALTRX),upper(CHR(225)),'A')),    
                          IFITRX = upper(replace( upper(IFITRX),upper(CHR(225)),'A')),
                          RAZONSOCIAL    =  upper(replace(upper(RAZONSOCIAL),upper(CHR(225)),'A')); 

      UPDATE TEMP_ROTEF SET dir = upper(replace(upper(dir),upper(CHR(237)),'I')),
                          RAZONSOCIALTRX = upper(replace(upper(RAZONSOCIALTRX),upper(CHR(237)),'I')) ,    
                          IFITRX = upper(replace(upper(IFITRX),upper(CHR(237)),'I')),
                          RAZONSOCIAL    =  upper(replace(upper(RAZONSOCIAL),upper(CHR(237)),'I'));
                               
      UPDATE TEMP_ROTEF SET dir = upper(replace(upper(dir),upper(CHR(243)),'O')),
                          RAZONSOCIALTRX = upper(replace(upper(RAZONSOCIALTRX),upper(CHR(243)),'O')) ,    
                          IFITRX = upper(replace(upper(IFITRX),upper(CHR(243)),'O')),
                          RAZONSOCIAL    =  upper(replace(upper(RAZONSOCIAL),upper(CHR(243)),'O')); 

      UPDATE TEMP_ROTEF SET dir = upper(replace(upper(dir),upper(CHR(250)),'U')),
                          RAZONSOCIALTRX = upper(replace(upper(RAZONSOCIALTRX),upper(CHR(250)),'U')) ,    
                          IFITRX = upper(replace(upper(IFITRX),upper(CHR(250)),'U')),
                          RAZONSOCIAL = upper(replace(upper(RAZONSOCIAL),upper(CHR(250)),'U')); 
       
      UPDATE TEMP_ROTEF SET dir = upper(replace(upper(dir),upper(CHR(233)),'E')),
                          RAZONSOCIALTRX = upper(replace(upper(RAZONSOCIALTRX),upper(CHR(233)),'E')) ,    
                          IFITRX = upper(replace(upper(IFITRX),upper(CHR(233)),'E')),
                          RAZONSOCIAL= upper(replace(upper(RAZONSOCIAL),upper(CHR(233)),'E')); 
         
      UPDATE TEMP_ROTEF SET dir = upper(replace(upper(dir),upper(CHR(39)),'')),
                          RAZONSOCIALTRX = upper(replace(upper(RAZONSOCIALTRX),upper(CHR(39)),'')) ,    
                          IFITRX = upper(replace(upper(IFITRX),upper(CHR(39)),'')),
                          RAZONSOCIAL= upper(replace(upper(RAZONSOCIAL),upper(CHR(39)),'')); 
     
      UPDATE TEMP_ROTEF SET dir = TRIM(dir),
                          RAZONSOCIALTRX =TRIM(RAZONSOCIALTRX) ,    
                          IFITRX =TRIM(IFITRX),
                          RAZONSOCIAL= TRIM(RAZONSOCIAL); 
        
   COMMIT;  
  END P_ROTEF;
---------------------------------------------------------
---------------------------------------------------------
    PROCEDURE P_ELIMINAR_DETALLE_COMPRA(pn_codigo_empresa     IN VARCHAR2,
                                     pn_codigo_sucursal     IN NUMBER,
                                     pv_ccom_documento      IN VARCHAR2,
                                     pv_tipo_item           IN VARCHAR2,
                                     pn_numero_linea        IN NUMBER, 
                                     pv_mensaje             OUT VARCHAR,
                                     pv_error               OUT VARCHAR2)
    IS
        LN_EXISTE   NUMBER(4):=0;
        lv_estado   varchar(4);
        lv_tipo_item varchar(4); 
        lv_com_numero varchar(20);
        lv_lote       varchar(20);
        
    BEGIN
        --mod. por Fabiola 4/03/2020
        begin
          select com_numero 
          into lv_com_numero
          from comp_cabecera_compras 
          where ccom_documento=pv_ccom_documento;
          
          if length(  lv_com_numero)>0 then
            pv_error:='No se puede eliminar el detalle de la compra, estado Contabilizado';
            return;
          end if;
        
        EXCEPTION WHEN OTHERS THEN
          pv_error:='Error al momento de eliminar detalle compra' || sqlerrm;
          RETURN;
        END;
        --fin mod.
            
        IF pv_ccom_documento IS NULL THEN
         pv_error := 'No existe el Numero de Compra...';
         RETURN;
        END IF;
        
        IF pv_tipo_item IS NULL THEN
         pv_error := 'No existe el Codigo de Item...';
         RETURN;
        END IF;  
    
        BEGIN
            select com_numero , ccom_estado
            into LN_EXISTE,lv_estado
            from comp_cabecera_compras
            where codigo_empresa=pn_codigo_empresa
            and codigo_sucursal=pn_codigo_sucursal
            and ccom_documento=pv_ccom_documento;
              
            if lv_estado='A' then
               pv_error:='PAQUETE : PK_COMPRAS.ELIMINAR_DETALLE_COMPRA<br> 
                          No se puede eliminar el Detalle porque la Compra se encuentra ANULADA...';
               RETURN;
            end if;
            
            if length(LN_EXISTE)>0 then
               pv_error:='PAQUETE : PK_COMPRAS.ELIMINAR_DETALLE_COMPRA<br> 
                          No se puede eliminar el Detalle de la Compra porque se encuentra contabilizado<br>
                          Nro. Comprobante: ' || LN_EXISTE;
               RETURN;
            end if;
              
         EXCEPTION
          WHEN others THEN
           pv_error:='PAQUETE : PK_COMPRAS.ELIMINAR_DETALLE_COMPRA<br> Error al Buscar el Registro en la Tablas: comp_cabecera_compras  ' || sqlerrm;
           RETURN;
         END;  

         if pv_tipo_item = '1' then---Activos
           BEGIN
              delete from comp_activos_productos
              where codigo_empresa=pn_codigo_empresa
              and codigo_sucursal=pn_codigo_sucursal
              and ccom_documento=pv_ccom_documento; 
                
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PAQUETE : PK_COMPRAS.ELIMINAR_DETALLE_COMPRA<br> Error al ELIMINAR la Informaci?n en la tabla --comp_activos_productos-- : ' || sqlerrm;
              RETURN;
           END;   
         end if;
         
         if pv_tipo_item = '2' or pv_tipo_item = '5'  then -- 2 Suministros  5 Inventarios
           BEGIN
             select lote
             into lv_lote  
             from COMP_TRANSACCION CT
             where tran_documento=(select codigo_documento
                                  FROM COMP_CABECERA_OTROS_INGRESOS SC        
                                  where CCOM_DOCUMENTO=pv_ccom_documento
                                  AND SC.NUM_LINEA=pn_numero_linea
                                  and codigo_empresa=pn_codigo_empresa)
             AND CT.CODIGO_EMPRESA=pn_codigo_empresa
             and tipo_doc_tipo = 'I'
             and tipo_doc_codigo = '02'
             and tran_estado = 'P'
             and rownum = 1;
             
             delete 
             from COOPCREA.COMP_PRODUCTOS_LOTES
             where lote = lv_lote;
             
             /*delete
             from COMP_TRANSACCION CT
             where tran_documento=(select tipo_documento
             FROM COMP_CABECERA_OTROS_INGRESOS SC        
             where CCOM_DOCUMENTO=pv_ccom_documento
             AND SC.NUM_LINEA=pn_numero_linea
             and codigo_empresa=pn_codigo_empresa)
             AND CT.CODIGO_EMPRESA=pn_codigo_empresa;*/
                
             delete from COMP_TRANSACCION CT
             where tran_documento=(select codigo_documento
                                  FROM COMP_CABECERA_OTROS_INGRESOS SC        
                                  where CCOM_DOCUMENTO=pv_ccom_documento
                                  AND SC.NUM_LINEA=pn_numero_linea
                                  and codigo_empresa=pn_codigo_empresa)
             AND CT.CODIGO_EMPRESA=pn_codigo_empresa
             and tipo_doc_tipo = 'I'
             and tipo_doc_codigo = '02'
             and tran_estado = 'P';
                
                --elimina el detalle
                delete
                FROM COMP_DETALLE_OTROS_INGRESOS SD
                WHERE SD.CODIGO_DOCUMENTO=(select CODIGO_DOCUMENTO
                                         FROM COMP_CABECERA_OTROS_INGRESOS SC        
                                         where CCOM_DOCUMENTO=pv_ccom_documento
                                         AND SC.NUM_LINEA=pn_numero_linea
                                         and codigo_empresa=pn_codigo_empresa)
                AND SD.CODIGO_EMPRESA=pn_codigo_empresa
                AND SD.TIPO_DOCUMENTO = '02';

                --elimina la cabecera
                delete
                FROM COMP_CABECERA_OTROS_INGRESOS SC        
                where CCOM_DOCUMENTO=pv_ccom_documento
                AND SC.NUM_LINEA=pn_numero_linea
                and codigo_empresa=pn_codigo_empresa;
                
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PAQUETE : PK_COMPRAS.ELIMINAR_DETALLE_COMPRA<br> Error al ELIMINAR la Informaci?n en la tabla --comp_cabecera_otros_ingresos-- : ' || sqlerrm;
              RETURN;
           END;   
         end if;
         
         
         if pv_tipo_item = '3' or pv_tipo_item = '4'  then --3 Gastos  4 Otros
           BEGIN
              if  pv_tipo_item = '3' then
                  lv_tipo_item := 'G';
              else
                 if  pv_tipo_item = '4' then
                     lv_tipo_item := 'O';
                 else
                      lv_tipo_item := 'E'; 
                 end if;
              end if;
              
              if lv_tipo_item='E' then
                 pv_error:='PAQUETE : PK_COMPRAS.ELIMINAR_DETALLE_COMPRA<br> No exite el tipo de Item para eliminar en la Tabla: --comp_detalle_gastos--';
                 RETURN;
              end if;
              
              delete from comp_detalle_gastos
              where codigo_empresa=pn_codigo_empresa
              and codigo_sucursal=pn_codigo_sucursal
              and ccom_documento=pv_ccom_documento
              and tipo_item = lv_tipo_item; 
                
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PAQUETE : PK_COMPRAS.ELIMINAR_DETALLE_COMPRA<br> Error al ELIMINAR la Informaci?n en la tabla --comp_cabecera_otros_ingresos-- : ' || sqlerrm;
              RETURN;
           END;   
         end if;
          
    	BEGIN---ELIMINA EL DETALLE DE LA COMPRA
          delete from comp_detalle_compras
          where codigo_empresa=pn_codigo_empresa
          and codigo_sucursal=pn_codigo_sucursal
          and ccom_documento=pv_ccom_documento
          and tipo_item = pv_tipo_item; 
            
          pv_mensaje := 'La Informaci?n se Elimino Exitosamente...';
       EXCEPTION
        WHEN no_data_found THEN
          pv_error:='PAQUETE : PK_COMPRAS.ELIMINAR_DETALLE_COMPRA<br> Error al ELIMINAR la Informaci?n en la tabla --comp_detalle_compras-- : ' || sqlerrm;
          RETURN;
       END;   

    EXCEPTION WHEN OTHERS THEN
        Pv_Error:='PAQUETE : PK_COMPRAS.ELIMINAR_DETALLE_COMPRA<br> ERROR GENERAL: ' || sqlerrm;
    END P_ELIMINAR_DETALLE_COMPRA;

--======================================================================
--======================================================================
PROCEDURE P_CONSULTA_PAGO(pn_codigo_empresa     IN VARCHAR2,
                              PV_FILTRO             IN VARCHAR2, --'C','F','P'
                              PV_PROV_CODIGO        IN VARCHAR2,
                              PN_NUMERO_COMPRA      IN NUMBER, 
                              PD_FECHA_INICIAL      IN DATE, 
                              PD_FECHA_FINAL        IN DATE,
                              pn_numero_pago        IN NUMBER,
                              C_PAGOS_FACTURAS      out ref_cursor,
                              pv_error              OUT VARCHAR2)
                           
    IS
        LN_EXISTE   NUMBER(4):=0;
        lv_estado   varchar(4);
        lv_tipo_item varchar(4); 
    BEGIN
        IF PV_FILTRO='P' then --por proveedor
            OPEN C_PAGOS_FACTURAS FOR
            select prov_codigo, 
            max((select prov_nombres_razon_soc from comp_proveedores where prov_codigo=pf.prov_codigo)) proveedor,
            max(fecha_pago) fecha_pago,secuencia_pago numero_pago,sum(valor_pagado) valor_pagado,max(estado) estado
            from COMP_PAGOS_FACTURAS PF
            where pf.prov_codigo=PV_PROV_CODIGO
            --and estado not in ('A')
            group by prov_codigo, secuencia_pago 
            order by numero_pago;
                        
        END IF;

        IF PV_FILTRO='C' then --por numero de compra
            OPEN C_PAGOS_FACTURAS FOR
            select 
            prov_codigo, 
            (select prov_nombres_razon_soc from comp_proveedores where prov_codigo=pf.prov_codigo) proveedor,
            fecha_pago,secuencia_pago numero_pago, valor_pagado,estado
            from COMP_PAGOS_FACTURAS PF
            where pf.ccom_documento=PN_NUMERO_COMPRA
            --and estado not in ('A')
            order by ccom_documento,fecha_pago;     
         
        END IF;

        IF PV_FILTRO='F' then --por fecha de pago
            OPEN C_PAGOS_FACTURAS FOR
            select prov_codigo, 
            max((select prov_nombres_razon_soc from comp_proveedores where prov_codigo=pf.prov_codigo)) proveedor,
            max(fecha_pago) fecha_pago,secuencia_pago numero_pago,sum(valor_pagado) valor_pagado, max(estado) estado
            from COMP_PAGOS_FACTURAS PF
            where TRUNC(pf.fecha_pago) BETWEEN PD_FECHA_INICIAL AND PD_FECHA_FINAL
            --and estado not in ('A')
            group by prov_codigo, secuencia_pago 
            order by fecha_pago;
                        
        END IF;                        
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:='PAQUETE : PK_COMPRAS.P_CONSULTA_PAGO<br> ERROR GENERAL: ' || sqlerrm;
    END P_CONSULTA_PAGO;

    ------------------------------------------------------------------------------------
    ------------------------------------------------------------------------------------
    PROCEDURE P_LISTA_ASIENTOS_CONTABLES (pn_numero_pago            in number,
                                          C_LISTA                   OUT ref_cursor,
                                          PV_ERROR                  OUT VARCHAR2)
    IS
    BEGIN
        OPEN C_LISTA FOR
            select cp.*,
                   (select descripcion 
                   from sifv_sucursales
                   where codigo_sucursal = cp.codigo_sucursal) descripcion_sucursal,
                  (select per_codigo 
                   from con_cabecera_comprobantes
                   where com_numero=cp.asiento_contable
                   and codigo_sucursal=cp.codigo_sucursal) per_codigo
            from COMP_ASIENTO_CONTA_PAGOS cp
            where cp.numero_pago=pn_numero_pago
            order by cp.codigo_sucursal;
    EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='Error al Recuperar los Asientos Contables : '|| SQLERRM;
    END P_LISTA_ASIENTOS_CONTABLES;

    ------------------------------------------------------------------------------------
    PROCEDURE P_RECUPERA_DATOS_PAGOS (pn_numero_pago            in number,
                                      C_FACTURAS_PAGA           OUT ref_cursor,
                                      C_ASIENTOS_CONTA          OUT ref_cursor,
                                      C_FORMA_PAGOS             OUT ref_cursor, 
                                      PV_ERROR                  OUT VARCHAR2)
    IS
        lv_forma_pago             varchar(2);
    BEGIN     
    
        begin
             select max(tipo_doc_codigo)
             into lv_forma_pago
             from comp_pagos_facturas 
             where secuencia_pago=pn_numero_pago;
             
        exception when others then
             PV_ERROR:='-PK_COMPRAS.PRECUPERA_DATOS_PAGOS- Error al Recuperar el pago: '|| SQLERRM;
             return;
        end;
        
        OPEN C_FACTURAS_PAGA FOR 
        select estado,tipo_doc_codigo forma_pago,prov_codigo, 
        (select prov_nombres_razon_soc  from comp_proveedores where prov_codigo=cf.prov_codigo) proveedor,
        ccom_documento,codigo_sucursal,fecha_pago,secuencia_pago,factura, valor_pagado,
        tipo_doc_codigo,codigo_usuario codigo_usuario,
        (select usu_apellidos || ' ' || usu_nombres  from sifv_usuarios_sistema where codigo_usuario=cf.codigo_usuario) nombre_usuario    
        from comp_pagos_facturas cf
        where secuencia_pago=pn_numero_pago;
        
        
        OPEN C_FORMA_PAGOS FOR
        --CHQEQUE-TRANSFER
        SELECT 
        (select max(ban_codigo) from con_plan 
        where cue_codigo=TRIM(CUENTA_CONTABLE)
        and per_codigo=to_char(fecha_pago,'yyyy')
        and codigo_sucursal=1) ban_codigo,
        (select max(cue_descripcion) from con_plan 
        where cue_codigo=TRIM(CUENTA_CONTABLE)
        and per_codigo=to_char(fecha_pago,'yyyy')
        and codigo_sucursal=tab.codigo_sucursal) ban_descripcion,
        fecha_pago, codigo_sucursal, cuenta_contable, numero_cheque, cuenta_cheque, VALOR_PAGO,
        observaciones,'0' cuenta_acredita, '0' codigo_socio, 'nombre socio' nombre_socio, 
        codigo_sucursal sucursal_pago
        from (
            SELECT max(fecha_sistema) fecha_pago,max(codigo_sucursal) codigo_sucursal,
            MAX(CUENTA_CONTABLE) CUENTA_CONTABLE, 
            MAX(NUMERO_CHEQUE) NUMERO_CHEQUE, 
            MAX(CUENTA_CHEQUE) CUENTA_CHEQUE, SUM(VALOR_CHEQUE) VALOR_PAGO ,
            MAX(OBSERVACIONES) OBSERVACIONES
            FROM COMP_PAG_FACT_CHEQUES 
            WHERE SECUENCIA=pn_numero_pago      
        ) tab
            
        UNION
            
        --CAJA CHICA EFECTIVO
        SELECT 0 BAN_CODIGO, 'PAGO EFECITIVO-CAJA CHICA' BAN_DESCRIPCION ,
        FECHA_SISTEMA FECHA_PAGO, CODIGO_SUCURSAL, 'sin_cuenta' cuenta_contable, '.' numero_cheque, '.' cuenta_cheque, 
        valor_contado valor_pago, observaciones,'0' cuenta_acredita, '0' codigo_socio, 'nombre socio' nombre_socio,
        sucursal_pago
        FROM  COMP_PAG_FACT_CONTADO
        WHERE SECUENCIA=pn_numero_pago
            
        UNION     

        /*SELECT  0 BAN_CODIGO, 'ACREDITACION A CUENTA' BAN_DESCRIPCION ,
        FECHA_SISTEMA FECHA_PAGO, CODIGO_SUCURSAL, 'sin_cuenta' cuenta_contable, '.' numero_cheque, '.' cuenta_cheque, 
        valor_acreditacion valor_pago, observaciones, cuen_numero_cuenta cuenta_acredita, codigo_socio,
        (select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres FROM socios where codigo_socio=a.codigo_socio) nombre_socio,
        codigo_sucursal sucursal_pago
        FROM COMP_PAG_FACT_ACREDITA_CTA a
        WHERE SECUENCIA=pn_numero_pago */      
        SELECT  0                       as ban_codigo,             
                'ACREDITACION A CUENTA' as ban_descripcion ,
                fecha_sistema           AS fecha_pago, 
                codigo_sucursal, 
                'sin_cuenta'            as cuenta_contable, 
                '.'                     as numero_cheque, 
                '.'                     as cuenta_cheque, 
                valor_acreditacion      as valor_pago, 
                observaciones, 
                cuen_numero_cuenta      as cuenta_acredita, 
                codigo_socio,
              
              ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                       else pnn.razon_social end
                from VIMACOOP.pers_personas p 
                     left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = a.codigo_socio
              ) as nombre_socio,
              
                codigo_sucursal         as sucursal_pago
        FROM  comp_pag_fact_acredita_cta a
        WHERE secuencia = pn_numero_pago  
                    
        UNION 
                  
        select 0 BAN_CODIGO, 'COMPENSACION' BAN_DESCRIPCION ,
        FECHA_SISTEMA FECHA_PAGO, CODIGO_SUCURSAL, cuenta_contable, '.' numero_cheque, '.' cuenta_cheque, 
        valor valor_pago, observaciones, '0' cuenta_acredita, '0' codigo_socio, 'nombre socio' nombre_socio,
        sucursal_pago
        from COMP_PAG_FACT_COMPENSACION
        WHERE SECUENCIA=pn_numero_pago;   
             
        -------------------------------
        OPEN C_ASIENTOS_CONTA FOR
        select cp.*,
        (select descripcion 
        from sifv_sucursales
        where codigo_sucursal = cp.codigo_sucursal) descripcion_sucursal,
        TO_NUMBER(TO_CHAR(FECHA_COMPROBATE,'yyyy')) per_codigo
        from COMP_ASIENTO_CONTA_PAGOS cp
        where cp.numero_pago=pn_numero_pago
        order by cp.codigo_sucursal;   
             
    EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_COMPRAS.PRECUPERA_DATOS_PAGOS- Error al Recuperar los Asientos Contables : '|| SQLERRM;
    END P_RECUPERA_DATOS_PAGOS;

   ---------------------------------------------------------------------------------------------
    ----------------------------------------------------------------------------------------------
    PROCEDURE P_ANULA_PAGOS (pn_numero_pago            in number,
                             pn_codigo_usuario         in number,
                             PV_ERROR                  OUT VARCHAR2)
                                                                                                     
     IS
        lv_forma_pago             varchar(2);
    BEGIN     
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'M2_PAG_PROV', --pv_codigo_opcion
                                  'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
       
        FOR P IN (
          select estado, tipo_doc_codigo forma_pago,prov_codigo, 
          (select prov_nombres_razon_soc  from comp_proveedores where prov_codigo=cf.prov_codigo) proveedor,
          ccom_documento,codigo_sucursal,fecha_pago,secuencia_pago,factura, valor_pagado,
          tipo_doc_codigo,codigo_usuario codigo_usuario,
          (select usu_apellidos || ' ' || usu_nombres  from sifv_usuarios_sistema where codigo_usuario=cf.codigo_usuario) nombre_usuario    
          from comp_pagos_facturas cf
          where secuencia_pago=pn_numero_pago
        ) LOOP
            
            if p.estado='A' then
              Pv_Error := '-pk_compras.P_ANULA_PAGOS- Pago ya se encuentra anulado...' || sqlerrm;
              return;            
            end if;
            
            --actualiza el nuevo saldo
            begin
              update comp_pagos_credito set saldo_a_pagar = round(saldo_a_pagar+p.valor_pagado,2), 
              estado = 'P'
              where CCOM_DOCUMENTO = p.ccom_documento
              and factura = P.FACTURA
              and codigo_sucursal = P.CODIGO_SUCURSAL;
            exception when others then
              Pv_Error := '-pk_compras.P_ANULA_PAGOS- Error al actualizar el saldo pagos de proveedores...' || sqlerrm;
              return;
            end;

            --actualiza el estado de la compra 
            begin
                update comp_cabecera_compras set ccom_estado = 'P'
                where CCOM_DOCUMENTO = p.ccom_documento
                and codigo_empresa = 1
                and codigo_sucursal = P.CODIGO_SUCURSAL;
            exception when others then
                Pv_Error := '-pk_compras.P_ANULA_PAGOS- Error al actualizar el estado a Pendiete en tabla  -comp_cabecera_compras-...' 
                ||sqlerrm;
                return;
            end;          
                              
        END LOOP;
        
        begin
          update comp_pagos_facturas
          set estado='A'
          where secuencia_pago=pn_numero_pago;
        exception when others then
          Pv_Error := '-pk_compras.P_ANULA_PAGOS- Error al anular en tabla -comp_pagos_facturas- ...' || sqlerrm;
          return;        
        end;        
        
        --Anula el comprobante contable
        FOR CONTA IN (
            select cp.*,
            (select descripcion 
            from sifv_sucursales
            where codigo_sucursal = cp.codigo_sucursal) descripcion_sucursal,
            (select per_codigo 
            from con_cabecera_comprobantes
            where com_numero=cp.asiento_contable
            and codigo_sucursal=cp.codigo_sucursal) per_codigo
            from COMP_ASIENTO_CONTA_PAGOS cp
            where cp.numero_pago=pn_numero_pago
            order by cp.codigo_sucursal        
       ) LOOP
            begin
                Update con_cabecera_comprobantes
                set com_estado='A'
                where com_numero=conta.asiento_contable
                and codigo_sucursal=conta.codigo_sucursal
                and per_codigo=conta.per_codigo;
            exception when others then
              Pv_Error := '-pk_compras.P_ANULA_PAGOS- Error al anular asientos contables ...' || sqlerrm;
              return;        
            end;        
            
       END LOOP;

    EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_COMPRAS.P_ANULA_PAGOS- Error al eliminar pago : '|| SQLERRM;
    END P_ANULA_PAGOS;
    
    --------------------------------------------------------------------------------------------
    PROCEDURE P_KARDEX_PROVEEDOR (PV_PROV_CODIGO        IN VARCHAR2,
                                  PD_FECHA_INICIAL      IN DATE,
                                  PD_FECHA_FINAL        IN DATE,
                                  PN_CODIGO_USUARIO     IN NUMBER,
                                  PN_CODIGO_EMPRESA     IN NUMBER, 
                                  PV_PENDIENTES         IN VARCHAR, --S/N
                                  C_KARDEX_CAB          OUT ref_cursor,
                                  C_KARDEX_DET          OUT ref_cursor,
                                  PV_ERROR              OUT VARCHAR2)
    IS
        ln_tot_facturas          number(16,2); 
        ln_total_comp_ant        number(16,2); 
        ln_retencion_iva         number(16,2); 
        ln_retencion_fuente      number(16,2);
        ln_total_pag_ant         number(16,2);
        ln_saldo_fact_anterior   number(16,2);
        ln_saldo_fact            number(16,2);
        ln_secuencia             number(16,2);
        lv_estado                varchar2(20);
        lv_factura_sri           varchar2(30);
        lv_motivo                varchar2(150);
        ln_debito                number(16,2);
        ln_credito               number(16,2);
        ln_saldo_proveedor       number(16,2):=0;
    BEGIN
        DELETE FROM COMP_KARDEX_PROV_CAB 
        WHERE CODIGO_USUARIO=PN_CODIGO_USUARIO;
        
        DELETE FROM COMP_KARDEX_PROV_DET 
        WHERE CODIGO_USUARIO=PN_CODIGO_USUARIO;
        COMMIT;
        --total de facturas a la fecha anterior
        begin
              select count(*), NVL(sum(ccom_total),0), 
              sum(ret_valor_iva) as retencion_iva, sum(ret_valor_fuente) 
              into ln_tot_facturas, ln_total_comp_ant, ln_retencion_iva, ln_retencion_fuente
              from comp_cabecera_compras
              where prov_codigo=pv_prov_codigo
              and ccom_fecha_registro<pd_fecha_inicial --to_date('24/01/2017','dd/mm/yyyy')
              and ccom_estado<>'A';
        exception when others then
            pv_error:='Error al obtener la suma de facturas del saldo anterior.. ' || sqlerrm;
            return;        
        end;	
        
        --suma total de pagos a la fecha anterior
        begin
            select nvl(sum(valor_pagado),0) 
            into ln_total_pag_ant
            from COMP_PAGOS_FACTURAS
            where fecha_pago <pd_fecha_inicial
            and PROV_CODIGO=pv_prov_codigo
            and estado NOT in ('A')
            and codigo_empresa=pn_codigo_empresa;
        exception when others then
            pv_error:='Error al obtener la suma de pagos del saldo anterior.. ' || sqlerrm;
            return;
        end;	

        --inserta datos en el cursor de los saldos anteriores 
        begin 
            ln_saldo_fact_anterior:=round(ln_total_comp_ant-(nvl(ln_retencion_iva,0)+nvl(ln_retencion_fuente,0)+nvl(ln_total_pag_ant,0)),2);
            insert into COMP_KARDEX_PROV_CAB values (
            1, --secuencia
            PN_CODIGO_USUARIO,
            pv_prov_codigo, 
            ln_saldo_fact_anterior, -- saldo_anterior
            ln_tot_facturas, --numero de facturas.
            0
            );
        exception when others then
            pv_error:='Error al insertar datos en la cabecera del kardex.. ' || sqlerrm;
            return;
        end;	

        ------ SACA EL DETALLE DEL KARDEX ------------------
        ln_secuencia:=0;
        ln_saldo_fact:=0; --ln_saldo_fact_anterior;
        for k1 in (
            select * from (
                select cc.*, 
                ccom_total - (ret_valor_fuente+ret_valor_iva)  as saldo_x_pagar,
                ccom_num_fac_establ || '-' || ccom_num_fac_puntoemite || '-' || ccom_num_fac_secuencia num_fact_sri
                from  comp_cabecera_compras cc
                where cc.prov_codigo=pv_prov_codigo
                and trunc(ccom_fecha_registro) between pd_fecha_inicial 
                and trunc(pd_fecha_final)
                and cc.codigo_empresa=pn_codigo_empresa
                and cc.ccom_estado NOT IN ('A') --='P' --pendiente
            ) tab --where saldo_x_pagar<>0
            order by ccom_fecha_registro, ccom_documento
        ) loop

            ln_secuencia:=ln_secuencia+1;
              
            if k1.ccom_estado='A' then
                lv_estado:=' (ANULADA)';
                ln_saldo_fact:=0;
            else
                lv_estado:='';
                ln_saldo_fact:=ln_saldo_fact + k1.ccom_total;
            end if;   
                   

            lv_factura_sri := k1.ccom_num_fac_establ || '-' || k1.ccom_num_fac_puntoemite || '-' || k1.ccom_num_fac_secuencia;
              
            --inserta la factura.
            insert into COMP_KARDEX_PROV_DET values (
            ln_secuencia, --secuencia
            pn_codigo_usuario,
            lv_factura_sri, --factura
            k1.ccom_fecha_registro, --fecha factura
            nvl(k1.com_numero,'Sin Conta'),
            'Emision doc. Compra. ', --|| ' Doc.Conta: '||COALESCE(k1.com_numero,'Sin Conta') , --motivo
            0, --tipo_doc_tipo codigo de transaccion de ventas
            k1.ccom_documento, --doc_interno
            k1.ccom_total, --debito
            0, --credito
            ln_saldo_fact, --saldo          
            k1.codigo_sucursal
            );
            ---inserta retenciones para considerar como pago
            ln_secuencia:=ln_secuencia+1;
            ln_saldo_fact:=case when ln_saldo_fact >0 then round(ln_saldo_fact-k1.ret_valor_iva,2) else 0 end;
                  
            if k1.ret_valor_iva>0 then 
                        
                    insert into COMP_KARDEX_PROV_DET values (
                    ln_secuencia, --secuencia
                    pn_codigo_usuario,
                    lv_factura_sri, --factura
                    k1.ccom_fecha_registro, --fecha factura
                    NVL(k1.com_numero,'Sin Conta'),
                    'Retencion del IVA.', --motivo
                    9, --codigo del documento
                    k1.ccom_documento, --doc_interno
                    0, --debito
                    k1.ret_valor_iva, --credito
                    ln_saldo_fact, --saldo          
                    k1.codigo_sucursal
                    );
            end if;
                 
            ---inserta retenciones para considerar como pago
            ln_secuencia:=ln_secuencia+1;

            ln_saldo_fact:=case when ln_saldo_fact >0 then round(ln_saldo_fact-k1.ret_valor_fuente,2) else 0 end;
            if k1.ret_valor_fuente>0 then 
                    insert into COMP_KARDEX_PROV_DET values (
                    ln_secuencia, --secuencia
                    pn_codigo_usuario,
                    lv_factura_sri, --factura
                    k1.ccom_fecha_registro, --fecha factura
                    COALESCE(k1.com_numero,'Sin Conta'),
                    'Retencion RENTA', --motivo
                    9, --codigo del documento
                    k1.ccom_documento, --doc_interno
                    0, --debito
                    k1.ret_valor_fuente, --credito
                    ln_saldo_fact, --saldo          
                    k1.codigo_sucursal
                    );
            end if;
                                     
            for pag in (        
                select fp.*,
                'R' movimiento
                FROM COMP_PAGOS_FACTURAS fp
                where ccom_documento=k1.ccom_documento 
                and fp.codigo_empresa=k1.codigo_empresa 
                --and fecha_pago between pd_fecha_inicial and pd_fecha_final
                and fp.estado not in ('A') --diferente de anulado
                order by fp.secuencia_pago,fecha_pago      
            ) 
            loop
                --forma de pago
                if pag.tipo_doc_codigo IN ('01') then 
                   lv_motivo:='CHEQUE/TRANSF.';
                end if;
                if pag.tipo_doc_codigo IN ('03') then 
                   lv_motivo:='CAJA CHICA';
                end if;
                if pag.tipo_doc_codigo IN ('04') then 
                   lv_motivo:='N/C AHORROS';
                end if;
                if pag.tipo_doc_codigo IN ('05') then 
                   lv_motivo:='COMPENSACION';
                end if;
                
                lv_motivo:='FORMA PAGO ' || nvl(lv_motivo,'');
                                  

                if pag.movimiento='S' then 
                   ln_debito:=pag.valor_pagado;
                   ln_credito:=0;
                end if;

                if pag.movimiento='R' then
                   ln_debito:=0;
                   ln_credito:=pag.valor_pagado;
                end if;

                      
                ln_secuencia:=ln_secuencia+1;
                ln_saldo_fact:=ln_saldo_fact + ln_debito - ln_credito;
                                
                --inserta la factura.
                insert into COMP_KARDEX_PROV_DET values (
                ln_secuencia, --secuencia
                pn_codigo_usuario,
                lv_factura_sri, --factura
                pag.fecha_pago, --fecha factura
                'CONTABILIZADO', --ASIENTO CONTABLE
                lv_motivo, --motivo
                pag.tipo_doc_codigo, --codigo del documento
                pag.secuencia_pago, --doc_interno
                ln_debito, --debito
                ln_credito, --credito
                ln_saldo_fact, --saldo          
                pag.codigo_sucursal 
                );
                              
            end loop;  --pag

            ln_saldo_fact:=0;
        end loop; --for k1 in 
        commit;
         
        --calcula el saldo total de la deuda
        select sum(saldo) 
        into ln_saldo_proveedor
        from (
              SELECT 
              (select max(saldo) from COMP_KARDEX_PROV_DET where factura=d.factura and secuencia=(
              select max(secuencia) 
              from COMP_KARDEX_PROV_DET a
              where codigo_usuario=pn_codigo_usuario
              and factura=d.factura)
              ) saldo
              --into ln_saldo_proveedor
              FROM COMP_KARDEX_PROV_DET d
              where codigo_usuario=pn_codigo_usuario
              group by factura    
         ) tab;
        
        ln_saldo_proveedor:=nvl(ln_saldo_proveedor,0)+nvl(ln_saldo_fact_anterior,0);          
        --ACTUALIZA EL SALDO TOTAL QUE DEBE EL PROVEEDOR
        UPDATE COMP_KARDEX_PROV_CAB
        SET SALDO_DEUDA=ln_saldo_proveedor
        where codigo_usuario=pn_codigo_usuario;
        
        if PV_PENDIENTES='S' then  
             open c_kardex_cab for
             select * 
             from COMP_KARDEX_PROV_CAB 
             where codigo_usuario=pn_codigo_usuario
             order by secuencia;

             open c_kardex_det for
             select * from COMP_KARDEX_PROV_DET
             where codigo_usuario=pn_codigo_usuario
             and factura not in (
             SELECT factura FROM COMP_KARDEX_PROV_DET WHERE SALDO=0 
             ) order by factura, secuencia;        
        else
              --saca todas las facturas
              open c_kardex_cab for
              select * 
              from COMP_KARDEX_PROV_CAB 
              where codigo_usuario=pn_codigo_usuario
              order by secuencia;
          
              open c_kardex_det for
              select * 
              from COMP_KARDEX_PROV_DET 
              where codigo_usuario=pn_codigo_usuario
              order by factura, secuencia;
        end if;
        commit;
                             
    EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='-PK_COMPRAS.P_KARDEX_PROVEEDOR- Error al generar el kardex: '|| SQLERRM;
    END P_KARDEX_PROVEEDOR;

    ----------------------------------------
    PROCEDURE P_LISTA_CUENTAS (PV_NUMERO_ID         IN VARCHAR2,
                               C_CUENTAS            OUT ref_cursor,
                               PV_ERROR             OUT VARCHAR2)
    IS
    BEGIN
        OPEN C_CUENTAS FOR
        /*SELECT CODIGO_PRODUCTO,CUEN_NUMERO_CUENTA,CUEN_NUMERO_CUENTA || NVL(C.CUEN_NOMBRE,' ') CUEN_NOMBRE
        FROM CAPTA_CUENTAS_SOCIOS C, SOCIOS S
        WHERE S.MCLI_NUMERO_ID=PV_NUMERO_ID
        AND C.CODIGO_SOCIO=S.CODIGO_SOCIO
        AND CODIGO_PRODUCTO=1 
        AND CODIGO_ESTADO<>2;*/
        SELECT ct.codigo_producto,
               ct.cuen_numero_cuenta,
               ct.cuen_numero_cuenta || nvl(ct.cuen_nombre,' ') as cuen_nombre
        FROM capta_cuentas_socios ct
             inner join VIMACOOP.pers_personas p on p.codigo_persona = ct.codigo_socio
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE ct.codigo_producto = 1 
        AND   ct.codigo_estado  <> 2;        
    EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='-PK_COMPRAS.P_LISTA_CUENTAS- Error al Recuperar las cuentas del proveedor '|| SQLERRM;
    END;
   
   
    --===========================================================================
  --=========================================================================== 
	PROCEDURE P_INGRESOS_OTROS_ING_ENG_CAB_PREMIOS (PN_CODIGO_EMPRESA       IN  NUMBER,
                                        PN_CODIGO_SUCURSAL      IN  NUMBER,
                                        PN_CODIGO_AGENCIA       IN  NUMBER,
                                        PN_CODIGO_USUARIO       IN  NUMBER,
                                        PV_CODIGO_DOCUMENTO     IN OUT VARCHAR2,
                                        PV_DESCRIPCION          IN  VARCHAR2,
                                        PV_TIPO_DOCUMENTO       IN  VARCHAR2,
                                        PV_FECHA                IN  DATE,
                                        PN_CODIGO_BODEGA        IN  NUMBER,
                                        PN_VALOR_IVA            IN  NUMBER,
                                        PN_VALOR_SIN_IVA        IN  NUMBER,
                                        PN_PORC_IVA             IN  NUMBER,
                                        PN_COSTO_IVA            IN  NUMBER,
                                        PV_MOTIVO               IN  VARCHAR2,
                                        PV_ESTADO               IN  VARCHAR2,
                                        PN_TOTAL_INGRESO        IN  NUMBER,
                                        PV_CCOM_DOCUMENTO       IN VARCHAR2,
                                        PV_TIPO                 IN  VARCHAR2,
                                        PN_CODIGO_SUC_LOGEO     IN NUMBER,
                                        PV_CODIGO_MAQUINA       IN VARCHAR2,
                                        PV_ERROR                OUT VARCHAR2)
    IS
    numero number;
    BEGIN
      if PV_CODIGO_DOCUMENTO='NEW' then
          begin
            select TIPO_DOC_NUMERA+1 
            into numero 
            from COMP_TIPO_DOCUMENTOS 
            where CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
            AND TIPO_DOC_CODIGO=PV_TIPO_DOCUMENTO;
          exception when others then
            PV_ERROR:='Error al generar el codigo del ergreso:<br>' || sqlerrm;
            return;
          end; 
           
          if numero is null then
             numero:=1;
          end if;
          
          IF PV_TIPO='I' THEN--
            begin
              INSERT INTO COMP_CABECERA_OTROS_INGRESOS(CODIGO_EMPRESA, CODIGO_SUCURSAL, CODIGO_AGENCIA,
                                                       CODIGO_USUARIO, CODIGO_DOCUMENTO, DESCRIPCION,
                                                       TIPO_DOCUMENTO, FECHA, CODIGO_BODEGA, VALOR_IVA,
                                                       VALOR_SIN_IVA, PORC_IVA, COSTO_IVA,
                                                       MOTIVO, ESTADO, TOTAL_INGRESO,CCOM_DOCUMENTO,
                                                       CI_FACTURA, NUM_LINEA)
                                            VALUES(PN_CODIGO_EMPRESA, PN_CODIGO_SUCURSAL, PN_CODIGO_AGENCIA,
                                                   PN_CODIGO_USUARIO, numero, PV_DESCRIPCION,
                                                   PV_TIPO_DOCUMENTO, PV_FECHA, PN_CODIGO_BODEGA, 
                                                   PN_VALOR_IVA, PN_VALOR_SIN_IVA, PN_PORC_IVA,
                                                   PN_COSTO_IVA, PV_MOTIVO, PV_ESTADO,
                                                   PN_TOTAL_INGRESO, PV_CCOM_DOCUMENTO,'.',0);
            exception when others then
              PV_ERROR:='Error al momento de guardar la cabecera de otros ingresos......:<br>' || sqlerrm;
              return;
            end;
         ELSE
           begin
              INSERT INTO COMP_CABECERA_OTROS_EGRESOS(CODIGO_EMPRESA,CODIGO_SUCURSAL,CODIGO_AGENCIA,CODIGO_USUARIO,
                                                      CODIGO_DOCUMENTO,DESCRIPCION,TIPO_DOCUMENTO,FECHA,CODIGO_BODEGA,
                                                      VALOR_IVA,VALOR_SIN_IVA,PORC_IVA,COSTO_IVA,MOTIVO,ESTADO,
                                                      TOTAL_EGRESO,DEP_CODIGO,COM_NUMERO,INVENTARIO,CODIGO_SUC_LOGEO, CODIGO_MAQUINA, FECHA_SISTEMA)
                                            VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_SUCURSAL,PN_CODIGO_AGENCIA,PN_CODIGO_USUARIO,
                                                  numero,PV_DESCRIPCION,PV_TIPO_DOCUMENTO,PV_FECHA,PN_CODIGO_BODEGA,
                                                  PN_VALOR_IVA,PN_VALOR_SIN_IVA,PN_PORC_IVA,PN_COSTO_IVA,PV_MOTIVO,PV_ESTADO,
                                                  PN_TOTAL_INGRESO,0,'Sin Conta','.',PN_CODIGO_SUC_LOGEO, PV_CODIGO_MAQUINA, current_date);
           exception when others then
              PV_ERROR:='Error al momento de guardar la cabecera de otros egresos:<br>' || sqlerrm;
              return;
           end;
         END IF;
         
         begin
           update COMP_TIPO_DOCUMENTOS 
           set TIPO_DOC_NUMERA=TIPO_DOC_NUMERA+1 
           where CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
           AND TIPO_DOC_CODIGO=PV_TIPO_DOCUMENTO;
           PV_CODIGO_DOCUMENTO:=NUMERO;
         exception when others then
            PV_ERROR:='Error al momento de actualizar la secuencia del documento:<br>' || sqlerrm;
            return;
         end;                        
       end if;
    END P_INGRESOS_OTROS_ING_ENG_CAB_PREMIOS;  
   
     --===========================================================================
  --=========================================================================== 
     PROCEDURE P_INGRESOS_OTROS_ING_ENG_DET_PREMIOS (PN_CODIGO_EMPRESA    IN NUMBER, 
                                        PN_CODIGO_SUCURSAL   IN NUMBER,
                                        PN_CODIGO_AGENCIA    IN NUMBER,
                                        PN_CODIGO_USUARIO    IN NUMBER,
                                        PV_CODIGO_DOCUMENTO  IN VARCHAR2,
                                        PN_CODIGO_BODEGA     IN NUMBER,
                                        PV_CODIGO_PRODUCTO   IN VARCHAR2,
                                        PN_CANTIDAD          IN NUMBER,
                                        PV_IVA               IN VARCHAR2,
                                        PN_COSTO             IN NUMBER,
                                        PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                        PN_TOTAL_REGISTRO    IN NUMBER,
                                        PV_CUE_CODIGO        IN VARCHAR2,
                                        PD_FECHA             IN DATE,
                                        PV_ESTADO            IN VARCHAR2,
                                        PV_TIPO              IN VARCHAR2,
                                        PV_ERROR             OUT VARCHAR2
                                        )
  IS
      ln_existencia        number:=0;
      lv_descripcion_suc   varchar(50);
  BEGIN
    IF PV_TIPO='I' THEN
      begin
        INSERT INTO COMP_DETALLE_OTROS_INGRESOS(CODIGO_EMPRESA,CODIGO_SUCURSAL,CODIGO_AGENCIA,CODIGO_USUARIO,
                                                CODIGO_DOCUMENTO,CODIGO_BODEGA,CODIGO_PRODUCTO,CANTIDAD,IVA,
                                                COSTO,TIPO_DOCUMENTO,TOTAL_REGISTRO)
                                         VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_SUCURSAL,PN_CODIGO_AGENCIA,PN_CODIGO_USUARIO,
                                                PV_CODIGO_DOCUMENTO,PN_CODIGO_BODEGA,PV_CODIGO_PRODUCTO,PN_CANTIDAD,PV_IVA,
                                                PN_COSTO,PV_TIPO_DOCUMENTO,PN_TOTAL_REGISTRO);
      exception when others then
        PV_ERROR:='Error al momento de guardar el detalle de otros ingresos:<br>' || sqlerrm;
        return;
      end;                                                
    ELSE        
      begin
        INSERT INTO COMP_DETALLE_OTROS_EGRESOS(CODIGO_EMPRESA,CODIGO_SUCURSAL,CODIGO_AGENCIA,CODIGO_USUARIO,
                                                CODIGO_DOCUMENTO,CODIGO_BODEGA,CODIGO_PRODUCTO,CANTIDAD,IVA,
                                                COSTO,TIPO_DOCUMENTO,CUE_CODIGO)
                                        VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_SUCURSAL,PN_CODIGO_AGENCIA,PN_CODIGO_USUARIO,
                                                PV_CODIGO_DOCUMENTO,PN_CODIGO_BODEGA,PV_CODIGO_PRODUCTO,PN_CANTIDAD,PV_IVA,
                                                PN_COSTO,PV_TIPO_DOCUMENTO,PV_CUE_CODIGO);
      exception when others then
        PV_ERROR:='Error al momento de guardar el detalle de otros egresos:<br>' || sqlerrm;
        return;
      end;                                          
    END IF;
    
    begin
      P_INGRESO_TRANSACCION(PN_CODIGO_EMPRESA, 
                            PN_CODIGO_AGENCIA, 
                            PN_CODIGO_SUCURSAL, 
                            PV_CODIGO_DOCUMENTO, 
                            PN_CODIGO_BODEGA,
                            PV_CODIGO_PRODUCTO, 
                            PV_TIPO_DOCUMENTO, 
                            PN_CANTIDAD, 
                            PN_TOTAL_REGISTRO, 
                            PN_COSTO, 
                            PD_FECHA, 
                            PV_ESTADO);
    exception when others then
      PV_ERROR:='Error al momento de generar las transacciones de los productos:<br>' || sqlerrm;
      return;
    end;                       
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Error General guardar detalle:<br>' || sqlerrm;
    return;
  END P_INGRESOS_OTROS_ING_ENG_DET_PREMIOS;

  --=================================================================
  --=================================================================
  PROCEDURE P_LISTA_TIPO_IVA (C_DATOS            OUT ref_cursor,
                              PV_ERROR             OUT VARCHAR2)
    IS
    BEGIN
      OPEN C_DATOS FOR
        select * 
        from comp_tipo_iva
        order by orden;
  EXCEPTION WHEN OTHERS THEN 
    PV_ERROR:='Exception: Listar tipo IVA: '|| SQLERRM;
  END;
    
   
    
end PK_COMPRAS;
/
