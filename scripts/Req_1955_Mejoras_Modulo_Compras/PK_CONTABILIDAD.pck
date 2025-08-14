CREATE OR REPLACE PACKAGE PK_CONTABILIDAD AS
/******************************************************************************
   NAME:       PK_CONTABILIDAD
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        19/04/2013      fernando       1. Created this package.
******************************************************************************/
    TYPE ref_cursor IS REF CURSOR;

    PROCEDURE P_LISTAR_PERIODOS(pn_codigo_empresa IN NUMBER,
                                pn_codigo_sucursal IN NUMBER,
                                C_LISTARPERIODOS out ref_cursor);
    
    procedure lsttipocuentas(periodop in varchar2,
                                empresap varchar2,
                                sucursalp varchar2,
                                C_TIPOCUENTAS out ref_cursor);
    
    PROCEDURE devolver_niveles (modulop IN varchar2,
                                periodop IN varchar2,
                                empresap IN varchar2,
                                sucursalp IN varchar2,
                                C_NIVELES out ref_cursor);     
    
    PROCEDURE lstplancuentas (pn_codigo_usuario   IN NUMBER,
                              periodop varchar2,
                              empresap varchar2,
                              sucursalp varchar2,
                              codigotipocuenta varchar2,
                              modulop varchar2,
                              numerocuenta varchar2,
                              modulotipoplan varchar2,
                              C_PLANCUENTAS out ref_cursor);  
    
    FUNCTION devolver_cuentapadre (periodop IN varchar2,
                                    empresap IN varchar2,
                                    sucursalp IN varchar2,
                                    codigotipocuenta IN varchar2,
                                    codigocuentap IN varchar2,
                                    modulop IN varchar2) return varchar2;   

    PROCEDURE devolver_cuentabienomal (periodop IN varchar,
                                        empresap IN varchar,
                                        sucursalp IN varchar,
                                        tipocuentap IN varchar,
                                        modulop IN varchar,
                                        cuentap IN varchar,
                                        mensaje OUT varchar);
     
    PROCEDURE lstplancuentascrear (pn_codigo_usuario in number,
                                   periodop IN varchar2,
                                   empresap IN varchar2,
                                   sucursalp IN varchar2,
                                   codigotipocuenta IN varchar2,
                                   modulotipoplan IN varchar2,
                                   mensaje OUT varchar2);
    
    PROCEDURE ingmodeliplancuentas (periodop             IN varchar2,
                                    pn_codigo_usuario    in number,
                                    empresap             IN varchar2,
                                    sucursalp            IN varchar2,
                                    tipocuentap          IN varchar2,
                                    cuentacodigop        IN varchar2,
                                    cuentacodigoantp     IN varchar2,
                                    descripcionp         IN varchar2,
                                    monedap              IN varchar2,
                                    actividadp           IN varchar2,
                                    bancop               IN varchar2,
                                    numerocuentasp       IN varchar2,
                                    movgrupop            IN varchar2,
                                    modulop              IN varchar2,
                                    tipo                 IN varchar2,
                                    mensaje              OUT varchar2,
                                    pv_error             OUT VARCHAR2);
                                      
   PROCEDURE lstplancuentasnormal (periodop IN varchar2,
                                      empresap IN varchar2,
                                      sucursalp IN varchar2,
                                      codigomoneda IN varchar2,
                                      codigotipocuenta IN varchar2,
                                      cuentanumero IN varchar2,
                                      cuentanombre IN varchar2,
                                      movimiento IN varchar2,
                                      C_PLANCUENTAS out ref_cursor);
                                      
    PROCEDURE lstbancos (periodop IN varchar2,
                          empresap IN varchar2,
                          sucursalp IN varchar2,
                          bancop IN varchar2,
                          codigop IN varchar2,
                          C_BANCOS out ref_cursor);

    PROCEDURE ingmodelibancos (periodop IN NUMERIC,
                                empresap IN NUMERIC,
                                sucursalp IN NUMERIC,
                                bancop IN varchar2,
                                codigop IN OUT varchar2,
                                tipo IN varchar2,
                                mensaje OUT varchar2);
    
    PROCEDURE lstactividad (periodop IN varchar2,
                              empresap IN varchar2,
                              sucursalp IN varchar2,
                              descripcionp IN varchar2,
                              codigop IN varchar2,
                                C_ACTIVIDADES out ref_cursor);

    PROCEDURE ingmodeliactividad (periodop IN NUMERIC,
                                empresap IN NUMERIC,
                                sucursalp IN NUMERIC,
                                actividadp IN varchar2,
                                codigop IN OUT varchar2,
                                tipo IN varchar2,
                                mensaje OUT varchar2);
                                
    PROCEDURE lstmonedas (periodop IN varchar2,
                              empresap IN varchar2,
                              sucursalp IN varchar2,
                              descripcionp IN varchar2,
                              codigop IN varchar2,
                              C_MONEDAS out ref_cursor);

    PROCEDURE ingmodelimoneda (periodop IN NUMERIC,
                                empresap IN NUMERIC,
                                sucursalp IN NUMERIC,
                                monedap IN varchar2,
                                codigop IN OUT varchar2,
                                tipo IN varchar2,
                                mensaje OUT varchar2);
                              
    PROCEDURE devolver_cierre_periodo (codigoperiodo IN numeric,
                                          codigoempresa IN numeric,
                                          codigosucursal IN numeric,
                                          C_CIERRE out ref_cursor);
    
    PROCEDURE lsttipodocumentos (codigoperiodo IN numeric,
                                  codigoempresa IN numeric,
                                  codigosucursal IN numeric,
                                  codigoagencia IN numeric,
                                  codigomoneda IN numeric,
                                  codigotipodocumento IN varchar2,
                                  descripciontipodocumento IN varchar2,
                                  C_DOCUMENTOS1 out ref_cursor,
                                  C_DOCUMENTOS2 out ref_cursor);    

    PROCEDURE ingmodeletipodocumentos (pn_codigo_usuario IN NUMBER,
                                      codigoperiodo IN numeric,
                                      codigoempresa IN numeric,
                                      codigosucursal IN numeric,
                                      codigoagencia IN numeric,
                                      codigomoneda IN numeric,
                                      codigotipodocumento IN numeric,
                                      descripciontipodocumento IN varchar2,
                                      tipodocumentoparteini in varchar2,
                                      tipodocumentonumero in numeric,
                                      tipodocumentocueparasum in varchar2,
                                      tipoconcodigo in numeric,
                                      tipodocumentocredeb in varchar2,
                                      tipodocumentocual in numeric,
                                      tipodocumentoretencion in numeric,
                                      tipodocumentocontable in numeric,
                                      tipo IN varchar2,
                                      mensaje OUT varchar2,
                                      pv_error    out varchar2);
   
    PROCEDURE lsttiporetenciones (codigoperiodo IN numeric,
                                    codigoempresa IN numeric,
                                    codigosucursal IN numeric,
                                    tipo IN varchar2,
                                    codigotipo IN varchar2,
                                    C_RETENCION out ref_cursor);
  
    PROCEDURE ingmodeletiporetenciones(codigoperiodo IN numeric,
                                        codigoempresa IN numeric,
                                        codigosucursal IN numeric,
                                        retencionclase numeric,
                                        retencionedescripcion VARCHAR2,
                                        retencionporcentaje numeric,
                                        retenciontipo VARCHAR2,
                                        codigoporcreteiva numeric,
                                        cuentacontablecredito varchar2,
                                        clasificacion VARCHAR2,
                                        tipo IN varchar2,
                                        mensaje OUT varchar2);

   PROCEDURE lstusuariosagencia (codigoempresap IN varchar2,
                                codigosucursalp IN varchar2,
                                C_USUARIOSAGENCIAS out ref_cursor,
                                C_USUARIOSAGENCIAS1 out ref_cursor);
   
   PROCEDURE lsttipocomprobantes (codigop IN varchar2,
                                    descripcionp IN varchar2,       
                                    C_TIPOCOMPROBANTES out ref_cursor);
                                    
   PROCEDURE lstcomptipocomprobantes (codigo IN varchar2,
                                        descripcionp IN varchar2,
                                        C_COMTIPOCOMPROBANTES out ref_cursor);

   PROCEDURE ingmodelicomprobantes (pn_codigo_usuario in number,
                                    codigotipodoc     IN numeric,
                                    codigomenada      IN numeric,
                                    numerocom         IN OUT varchar2,
                                    conceptocom       IN varchar2,
                                    funetecom         IN varchar2,
                                    contabilizadocom  IN numeric,
                                    revisadocom       IN numeric,
                                    benificiariocom   IN varchar2,
                                    facturacom        IN varchar2,
                                    codigobanco1      IN numeric,
                                    chequecom         IN varchar2,
                                    numerocue         IN varchar2,
                                    cliprovcom        IN varchar2,
                                    notrancom         IN varchar2,
                                    fechacom          IN date,
                                    estadocom         IN varchar2,
                                    codigoperiodo     IN numeric,
                                    codigoempresa     IN numeric,
                                    codigosucursal    IN numeric,
                                    codigoagencia     IN numeric,
                                    tipo              IN varchar2,
                                    mensaje           OUT varchar2,
                                    pv_error          out varchar2,
                                    snret             OUT numeric);
                                    
   PROCEDURE ingdetallecomprobantes(numerocom in varchar2,
                                codigomenada IN numeric,
                                codigoperiodo IN numeric,
                                codigoempresa IN numeric,
                                codigoagencia IN numeric,
                                codigosucursal IN numeric,
                                reingreso IN varchar2,
                                codigotipocue IN numeric,
                                codigocue IN varchar2,
                                conceptocomdet IN varchar2,
                                credevcom IN varchar2,
                                valorcom IN numeric,
                                compromisocom IN varchar2,
                                devengacom IN varchar2,
                                devenincom IN varchar2,
                                indice in numeric);

PROCEDURE lstcomprobantes (tipo               IN varchar2,
                              numeroinicio        IN varchar2,
                              numerofinal         IN varchar2,
                              fechainicio         IN date,
                              fechafinal          IN date,
                              estado              IN varchar,
                              codigoperiodo       IN numeric,
                              codigoempresa       IN numeric,
                              codigosucursal      IN numeric,
                              codigoagencia       IN numeric,
                              codigomenada        IN numeric,
                              numerocom           IN varchar2,
                              codigotipodoc       IN numeric,
                              pn_identificador    in numeric,
                              C_COMCOMPROBANTES   out ref_cursor,
                              C_COMCOMPROBANTES1  out ref_cursor,
                              C_COMCOMPROBOFI     OUT ref_cursor);
                                                              
    PROCEDURE lstretenciones (codigoperiodo IN numeric,
                                codigoempresa IN numeric,
                                codigosucursal IN numeric,
                                codigoagencia IN numeric,
                                codigomoneda IN numeric,
                                numerocomprobante IN varchar2,
                                numeroretencion IN varchar2,
                                C_RETENCION OUT ref_cursor,
                                C_RETENCION1 OUT ref_cursor);
                                
    PROCEDURE devolver_valores_retencion (codigoperiodo in numeric,
                                            codigoempresa in numeric,
                                            codigosucursal in numeric,
                                            C_DEVOLVER OUT ref_cursor);
                                            
    PROCEDURE lsttiporetenciones1 (codigoperiodo IN numeric,
                                    codigoempresa IN numeric,
                                    codigosucursal IN numeric,
                                    tipo IN varchar2,
                                    codigotipo IN varchar2,
                                    C_TIPORETENCION OUT ref_cursor);
                                            
   PROCEDURE INGMODELERETENCION (numerocomp                       IN varchar2,
                                 pn_codigo_usuario                IN NUMBER, 
                                 codigomoneda                     IN numeric,
                                 razonsocialret                   IN varchar2,
                                 paisret                          IN varchar2,
                                 provinciaret                     IN varchar2,
                                 ciudadret                        IN varchar2,
                                 cantonret                        IN varchar2,
                                 calleret                         IN varchar2,
                                 ncasaret                         IN varchar2,
                                 identifret                       IN varchar2,
                                 facturaret                       IN varchar2,
                                 conceptoret                      IN varchar2,
                                 telefonoret                      IN varchar2,
                                 fecharet                         IN date,
                                 tiporucpasret                    IN numeric,
                                 tipofacliqnotret                 IN numeric,
                                 estadoret                        IN varchar2,
                                 codigoperiodo                    IN numeric,
                                 codigoempresa                    IN numeric,
                                 codigosucursal                   IN numeric,
                                 codigoagencia                    IN numeric,
                                 numeroret                        IN OUT varchar2,
                                 numautocompret                   IN varchar2,
                                 numretdocret                     IN varchar2,
                                 numautoret                       IN varchar2,
                                 ccomdocret                       IN varchar2, --codigo de compra
                                 tipo                             IN varchar2,
                                 mensaje                          OUT varchar2,
                                 pv_error                         OUT varchar2);
                                    
    PROCEDURE INGDETALLERETENCION(numeroret       IN varchar2,
                                 codigomoneda     IN NUMERIC,
                                 tiporet          IN VARCHAR2,
                                 claseret         IN VARCHAR2,
                                 baseret          IN NUMERIC,
                                 porcentajeret    IN NUMERIC,
                                 codigoperiodo    IN NUMERIC,
                                 codigoempresa    IN NUMERIC,
                                 codigoagencia    IN NUMERIC,
                                 codigosucursal   IN NUMERIC, 
                                 pv_error         out varchar2); 

                                    
    PROCEDURE printperempsucageuser (codigoperiodo IN numeric,
                                    codigoempresa IN numeric,
                                    codigosucursal IN numeric,
                                    codigoagencia IN numeric,
                                    codigousuario IN numeric,
                                    C_PRINT OUT ref_cursor);

   PROCEDURE lstcomprobantesprocesos (tipo IN varchar2,
                                        numeroinicio IN varchar2,
                                        numerofinal IN varchar2,
                                        fechainicio IN date,
                                        fechafinal IN date,
                                        codigoperiodo IN numeric,
                                        codigoempresa IN numeric,
                                        codigosucursal IN numeric,
                                        codigoagencia IN numeric,
                                        codigomenada IN numeric,
                                        codigotipodoc IN numeric,
                                        C_PROCESOS OUT ref_cursor);

    PROCEDURE actestadocomprobantes (codigoperiodo IN numeric,
                                        codigoempresa IN numeric,
                                        codigosucursal IN numeric,
                                        codigoagencia IN numeric,
                                        codigomenada IN numeric,
                                        codigousuario in numeric,
                                        numerocom IN varchar2,
                                        tipo IN varchar2,
                                        mensaje OUT varchar2,
                                        estado OUT varchar2,
                                        PV_ERROR   OUT VARCHAR2);

procedure lstDevolverCTAInicioFinal(codigoperiodo IN numeric,
                                        codigoempresa IN numeric,
                                        codigosucursal IN numeric,
                                        nombreinicio out varchar2,
                                        nombrefinal out varchar2,
                                        C_VALORES out ref_cursor);
                                    
PROCEDURE P_GENERA_BALANCE(
                          Pv_mes  in varchar2,
                          Pv_Cuenta_Inicial IN VARCHAR2,
                          Pv_Cuenta_Final IN VARCHAR2,
                          Pv_FechaInicial IN VARCHAR2,
                          Pv_FechaFinal IN VARCHAR2,
                          Pn_Nivel in NUMBER, --nivel
                          Pn_Periodo IN NUMBER, --periodo
                          Pv_Empresa IN VARCHAR2, --empresa
                          Pv_CodigoSucursal IN VARCHAR2, --codigo sucursal mandar null si es consolidado
                          Pn_Usuario IN NUMBER, --usuario
                          Pv_maquina IN VARCHAR2, --equipo
                          Pb_Considera_Comp_Cierre in number,  -- si es true considera el comprobante de cierre, false no considera cierre
                          Pv_BGoER in VARCHAR2,
                          Pv_Grupo_Mov IN varchar2,
                          Pv_Ceros IN varchar2,
                          numeronivel out number,
                          C_BALANCE out ref_cursor);
                         
PROCEDURE P_CIERRE_MENSUAL(Pv_empresa         in varchar2,
                           Pn_codigo_usuario  in number,
                           Pv_codsucursal     in varchar2,
                           Pv_periodo         in number,
                           Pv_fecha_cierre    in date,
                           Pv_error           out varchar2
                           );                     

PROCEDURE P_BALANCE_COMPROB(Pv_Cuenta_Inicial IN VARCHAR2,
                                       Pv_Cuenta_Final IN VARCHAR2,
                                       Pv_FechaInicial IN VARCHAR2,
                                       Pv_FechaFinal IN VARCHAR2,
                                       Pn_Nivel in NUMBER,
                                       Pn_Periodo IN NUMBER, --periodo,
                                       Pv_Empresa IN VARCHAR2,
                                       Pv_CodigoSucursal IN VARCHAR2, --codigo sucursal mandar null si es consolidado
                                       Pn_Usuario IN NUMBER,
                                       Pv_maquina IN VARCHAR2, --equipo
                                       Pv_Grupo_Mov IN varchar2,
                                       Pv_Ceros IN varchar2,
                                       C_BALANCE out ref_cursor,
                                       C_SUMAS   out ref_cursor
                                       );                                       

PROCEDURE P_DIARIO_GENERAL(Pn_docini in number,
                           Pn_docfin in number,
                           Pn_periodo      in number,
                           Pd_fini in date,
                           Pd_ffin in date,
                           Pn_Codigo_empresa in number,
                           Pn_Codigo_sucursal in number,
                           Pv_Estado in varchar2,
                           totalgd out varchar2,
                           totalgc out varchar2,
                           C_DIARIO_GENERALC OUT ref_cursor,
                           C_DIARIO_GENERALD OUT ref_cursor);
                                                                    
  PROCEDURE P_ESTADO_CUENTA(Pn_Codigo_Empresa    IN VARCHAR2,
                            Pn_Codigo_Sucursal   IN VARCHAR2,
                            Pn_Codigo_Usuario    IN VARCHAR2,
                            Pv_Cuenta_ini        IN VARCHAR2,
                            Pv_Cuenta_fin        IN VARCHAR2,
                            Pv_Estado            IN VARCHAR2,
                            Pd_FecInicial        IN DATE,
                            Pd_FecFinal          IN DATE,
                            Pn_PerCodigo         IN NUMBER, 
                            Pv_Consolida         IN VARCHAR2,
                            C_CTA_SALDO_ANTERIOR OUT ref_cursor,
                            C_CTA_DET_CUENTA     OUT ref_cursor);
                           
  PROCEDURE P_CIERRE_ANUAL(Ln_PerCodigo                   in Number,
                           Ln_Mon_codigo                  in Number,
                           Ln_Tip_Doc_codigo              in Number,
                           Ln_NuevoPer_Tip_Doc_Codigo     in Number,
                           Ln_CodigoEmpresa               in Number,
                           Ln_CodigoSucursal              in Number,
                           Ln_CodigoAgencia               in Number,
                           Ln_CodigoUsuario               in Number,
                           Lv_CodigoMaquina               in varchar2,
                           Ln_CuentaPerdida               in Varchar2,
                           Ln_CuentaUtilidad              in Varchar2,
                           Pv_Codigo_Error                out Varchar2);                               

   PROCEDURE P_GRABA_CAB_MAN_REPORTE(PV_REP_CODIGO           IN VARCHAR2,
                                     PV_REP_DESCRIPCION      IN VARCHAR2,
                                     PV_REP_COLUMNA1         IN VARCHAR2,
                                     PV_REP_COLUMNA2         IN VARCHAR2,
                                     PV_REP_COLUMNA3         IN VARCHAR2,
                                     PV_REP_COLUMNA4         IN VARCHAR2,
                                     PV_REP_TIPO             IN VARCHAR2,
                                     PV_PER_CODIGO           IN NUMBER,
                                     PV_CODIGO_EMPRESA       IN NUMBER);

    PROCEDURE P_GRABA_DET_MAN_REPORTE(PV_REP_CODIGO        IN VARCHAR2,
                                      PV_TIP_CUE_CODIGO    IN NUMBER,
                                      PV_CUE_CODIGO        IN VARCHAR2,
                                      PV_CUE_DESCRIPCION   IN VARCHAR2,
                                      PV_MON_CODIGO        IN NUMBER,
                                      PV_REP_COLUMNA       IN NUMBER,
                                      PV_REP_CON_VAL       IN NUMBER,
                                      PV_REP_VALOR_OBTIENE IN VARCHAR2,
                                      PV_REP_IMPRIME       IN VARCHAR2,
                                      PV_REP_ACUMULA       IN VARCHAR2,
                                      PV_REP_OPERACION     IN VARCHAR2,
                                      PV_NUMERO_LINEA      IN NUMBER,
                                      PV_PER_CODIGO        IN NUMBER,
                                      PV_CODIGO_EMPRESA    IN NUMBER); 

        PROCEDURE P_LISTAR_MANT_REP(pn_codigoempresa IN NUMBER,pn_codigo_periodo IN NUMBER,pn_codigo_reporte IN VARCHAR2,
                                C_MATEREPORTECAB out ref_cursor,
                                C_MATEREPORTEDET out ref_cursor);          

       PROCEDURE P_GENERAR_REPORTE(pn_codigoempresa     IN NUMBER,
                                   pn_codigo_sucursal   in VARCHAR2,
                                   pd_fecha_inicial     in date,
                                   pd_fecha_final       in date,
                                   pn_codigo_periodo    IN NUMBER,
                                   pn_codigo_reporte    IN VARCHAR2,
                                   pn_codigo_usuario    in number,
                                   pv_maquina           in varchar2,
                                   C_RES_REPORTE out ref_cursor,
                                   C_RES_REPORTE1 out ref_cursor);
                                   
     PROCEDURE P_GRABA_CAB_CONCILIA(pn_codigo_usuario         IN NUMBER,
                                    pn_codigo_empresa          IN NUMBER,
                                    pn_codigo_sucursal        in number,
                                    pn_codigo_agencia         in number,
                                    pd_fecha_inicial          in date,
                                    pd_fecha_final            in date,
                                    PV_CUE_CODIGO             in varchar,
                                    PV_DESCRIPCION_CUENTA     in varchar,
                                    PN_SALDO_INICIAL          IN NUMBER,
                                    PN_SALDO_FIN_EST_CUE      IN NUMBER,
                                    PN_TOTCHEQ_MES_ANT_NO_COB IN NUMBER,
                                    PN_TOT_DEP_MES_ANT_NO_REG IN NUMBER,
                                    PN_DEPOSITOS_REG          IN NUMBER,
                                    PN_CHEQUES_COB            IN NUMBER,
                                    PN_DEPOSITOS_NO_REG       IN NUMBER,
                                    PN_CHEQUES_NO_COB         IN NUMBER,
                                    PN_SALDO_FIN_REG          IN NUMBER,
                                    PN_VALOR_CONCILIADO       IN NUMBER,
                                    pn_numero_conciliacion    IN OUT NUMBER,
                                    PV_ERROR                  OUT VARCHAR2);

    PROCEDURE P_GRABA_DET_CONCILIA(pn_numero_conciliacion   IN NUMBER,
                                  pv_com_numero             IN VARCHAR2,
                                  PN_mon_codigo             IN NUMBER,
                                  PD_com_fecha              IN DATE,
                                  PV_cue_codigo             IN VARCHAR2,
                                  PV_com_concepto           IN VARCHAR2,
                                  PV_che_dep                IN VARCHAR2,
                                  PN_DEBITO                 IN NUMBER,
                                  PN_CREDITO                IN NUMBER,
                                  PN_SALDO                  IN NUMBER,
                                  PV_COM_ESTADO             IN VARCHAR2,
                                  PV_REGISTRADO_BANCO       IN VARCHAR2,
                                  PV_ERROR                  OUT VARCHAR2);
                                  
    PROCEDURE P_CONSULTA_CONCILIACION(pn_numero_conciliacion    IN NUMBER,
                                      C_CABECERA_CONCILIA       OUT ref_cursor,
                                      C_DETALLE_CONCILIA        OUT ref_cursor,
                                      PV_ERROR                  OUT VARCHAR2);

    PROCEDURE P_LISTA_CONCILIACION(C_LISTA_CONCILIA          OUT ref_cursor,
                                      PV_ERROR                  OUT VARCHAR2);

    PROCEDURE P_CHEQUES_NO_REG_CONCI(pn_numero_conciliacion   IN NUMBER,
                                     C_CHEQ_NO_CONCILIA          OUT ref_cursor);

    PROCEDURE P_ACT_RETEN_EN_COMPRA (pv_codigo_compra IN varchar2,
                                    PV_numero_fact_comp in varchar2,
                                    pv_error OUT varchar2);
                                    
 --===========================================================================
--===========================================================================

    PROCEDURE P_GUARDAR_DET_COMPROB_OFI(pn_identificador   IN NUMBER,
                                        Pv_opcion              IN VARCHAR2,
                                        Pv_primera_vez         IN VARCHAR2,
                                        pv_com_numero          IN VARCHAR2,
                                        pn_mon_codigo          IN NUMBER,
                                        pv_cue_codigo          IN VARCHAR2,
                                        pv_com_concepto        IN VARCHAR2,
                                        pn_com_valor           IN NUMBER,
                                        pn_numero_linea        IN NUMBER,
                                        pn_per_codigo          IN NUMBER,
                                        pn_codigo_sucursal     IN NUMBER,
                                        pn_codigo_usuario      IN NUMBER,
                                        pv_CodigoError         out varchar2);
                                        
  --===========================================================================
  --===========================================================================
  
  PROCEDURE P_OBTIENE_NRODOCUMENTO      (Pn_codigo_empresa         in NUMBER,
                                       Pn_codigo_sucursal        in number,                                                                       
                                       C_ESTAB_PUNTO_SECUENCIAL  OUT ref_cursor);                                   

  --======================================================================
  --======================================================================
  PROCEDURE P_LISTA_RETENCIONES_PROV (pn_per_codigo         IN numeric,
                                      pn_codigo_empresa     IN numeric,
                                      pn_codigo_sucursal    IN numeric,
                                      pv_tipo_ret           IN varchar2,
                                      C_TIPORETENCION       OUT ref_cursor);
                                      
  --======================================================================
  --======================================================================
  PROCEDURE P_GUARDA_COMPROB_NO_DEDUCIBLE (pv_com_numero            in varchar2,
                                           pv_gasto_no_deducible    in varchar2,
                                           pn_codigo_empresa        in number,
                                           pn_codigo_agencia        in number,
                                           pn_codigo_sucursal       in number,
                                           pn_codigo_usuario        in number,
                                           pv_nombre_maquina        in varchar2,
                                           pn_per_codigo            in number,
                                           pv_error                 out varchar2);

END PK_CONTABILIDAD;
/
CREATE OR REPLACE PACKAGE BODY PK_CONTABILIDAD AS
/******************************************************************************
   NAME:       PK_CONTABILIDAD
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        19/04/2013      fernando       1. Created this package body.
******************************************************************************/

  PROCEDURE P_LISTAR_PERIODOS(pn_codigo_empresa IN NUMBER,
                                pn_codigo_sucursal IN NUMBER,
                                C_LISTARPERIODOS out ref_cursor) IS
  BEGIN
    OPEN C_LISTARPERIODOS FOR
         SELECT per_descripcion, per_codigo
           FROM CON_PERIODOS
          WHERE codigo_empresa = Pn_Codigo_Empresa
                and codigo_sucursal=pn_codigo_sucursal
                order by per_codigo desc;
  END;
  
  PROCEDURE lsttipocuentas(periodop in varchar2,
                           empresap in varchar2,
                           sucursalp in varchar2,
                           C_TIPOCUENTAS out ref_cursor) IS
  BEGIN
        OPEN C_TIPOCUENTAS FOR
        select P.TIP_CUE_CODIGO,P.TIP_CUE_DESCRIPCION,P.TIP_CUE_PRESUPUESTO,P.TIP_CUE_CRE_DEB,P.PARAMETRO,
                P.PER_CODIGO,P.CODIGO_EMPRESA,P.CODIGO_SUCURSAL,P.MODULOPLAN 
        from con_tipo_cuentas p
        where p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and
                p.codigo_sucursal=cast(sucursalp as NUMERIC);

  END;

  PROCEDURE devolver_niveles (modulop in varchar2,
                                periodop in varchar2,
                                empresap in varchar2,
                                sucursalp in varchar2,
                                C_NIVELES out ref_cursor) IS
   BEGIN
    OPEN C_NIVELES FOR
        select p.par_descripcion,P.PAR_VALOR
        from con_parametros p
        where p.par_modulo=modulop and p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC)
                  and p.codigo_sucursal=cast(sucursalp as NUMERIC)
          order by p.par_descripcion;
   END;                                                           

   FUNCTION devolver_cuentapadre (periodop varchar2,
                                    empresap varchar2,
                                    sucursalp varchar2,
                                    codigotipocuenta varchar2,
                                    codigocuentap varchar2,
                                    modulop varchar2) return varchar2 IS
        sdev varchar2(50);
        valor INTEGER;
   BEGIN
    select cast(p.par_valor as INTEGER) into valor
    from con_parametros p
    where p.par_modulo=modulop and p.codigo_empresa=cast(empresap as NUMERIC) and 
            p.codigo_sucursal=cast(sucursalp as NUMERIC) and p.per_codigo=cast(periodop as NUMERIC) AND 
            substr(p.par_codigo,1,2)='NI' and 
            cast(substr(p.par_codigo,3) as NUMERIC)=
                                      (select cast(substr(p.par_codigo,3) as NUMERIC)-1 from con_parametros p
                                          where substr(p.par_codigo,1,2)='NI' AND p.par_modulo=modulop and 
                                                  p.codigo_empresa=cast(empresap as NUMERIC) and 
                                                  p.codigo_sucursal=cast(sucursalp as NUMERIC) and 
                                                  p.per_codigo=cast(periodop as NUMERIC) and 
                                                  p.par_valor=length(codigocuentap)
                                      );
    if valor is null then
        sdev:='0';
    else
        sdev:=substr(codigocuentap,1,valor);
    end if;        
    return sdev;
   END;


    PROCEDURE lstplancuentas (pn_codigo_usuario IN NUMBER,
                              periodop varchar2,
                              empresap varchar2,
                              sucursalp varchar2,
                              codigotipocuenta varchar2,
                              modulop varchar2,
                              numerocuenta varchar2,
                              modulotipoplan varchar2,
                              C_PLANCUENTAS out ref_cursor) 
   IS
     snum NUMERIC;
   BEGIN
    if numerocuenta is null or length(numerocuenta)=0 then
      select count(*) into snum from con_plan p where p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
          p.codigo_sucursal=cast(sucursalp as NUMERIC) and p.tip_cue_codigo=cast(codigotipocuenta as NUMERIC);
      if snum=0 then
          insert into con_plan 
          select cast(codigotipocuenta as NUMERIC),substr(p.par_texto,0,instr(p.par_texto,' ')),
                  substr(p.par_texto,instr(p.par_texto,' ')),null,null,null,null,0,
                  cast(periodop as NUMERIC),cast(empresap as NUMERIC),cast(sucursalp as NUMERIC),pn_codigo_usuario
          from con_parametros p
          where p.par_modulo=modulotipoplan and substr(p.par_codigo,1,2)='NS' and p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and
                  p.codigo_sucursal=cast(sucursalp as NUMERIC)
          order by p.par_texto;
      end if;
      OPEN C_PLANCUENTAS FOR
          select p.cue_codigo IdentificadorNodo,p.cue_descripcion NombreNodo,
                  devolver_cuentapadre(periodop,empresap,sucursalp,codigotipocuenta,p.cue_codigo,modulop) IdentificadorPadre,
                  '' nombrepadre,
                  p.cue_grup_mov movimientogrupo
          from con_plan p 
          where p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
          p.codigo_sucursal=cast(sucursalp as NUMERIC) and p.tip_cue_codigo=cast(codigotipocuenta as NUMERIC)
          order by p.cue_codigo;
    else
      OPEN C_PLANCUENTAS FOR
          select p.*,
                  devolver_cuentapadre(periodop,empresap,sucursalp,codigotipocuenta,p.cue_codigo,modulop) IdentificadorPadre,
                  '' padre              
          from con_plan p 
          where p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
                  p.codigo_sucursal=cast(sucursalp as NUMERIC) and p.tip_cue_codigo=cast(codigotipocuenta as NUMERIC) and 
                p.cue_codigo=numerocuenta;
    end if;
   END ;    
   
   PROCEDURE devolver_cuentabienomal (periodop IN varchar,
                                        empresap IN varchar,
                                        sucursalp IN varchar,
                                        tipocuentap IN varchar,
                                        modulop IN varchar,
                                        cuentap IN varchar,
                                        mensaje OUT varchar) IS
  sdev VARCHAR2(200);
  scara VARCHAR2(2);
  scue VARCHAR2(2); 
  sform VARCHAR2(200);
  snum INTEGER;
  ban BOOLEAN;
   BEGIN
    select count(*) into snum from con_parametros p
    where SUBSTR(p.par_codigo,1,2)='NI' and p.par_modulo=modulop and p.codigo_empresa=cast(empresap as NUMERIC) and 
            p.codigo_sucursal=cast(sucursalp as NUMERIC) and p.per_codigo=cast(periodop as NUMERIC) and 
            p.par_valor=length(cuentap);
    if snum=0 then 
        sdev:='No el largo de la cuenta no es correcto';
    else
        select p.par_descripcion into sform from con_parametros p
        where SUBSTR(p.par_codigo,1,2)='NI' and p.par_modulo=modulop and p.codigo_empresa=cast(empresap as NUMERIC) and 
                p.codigo_sucursal=cast(sucursalp as NUMERIC) and p.per_codigo=cast(periodop as NUMERIC) and 
                p.par_valor=length(cuentap);
        sform:=SUBSTR(sform,instr(sform,' ')+1,length(sform)-INSTR(sform,' '));
        ban:=true;
        sdev:='';
        FOR i IN 1..length(sform) LOOP
            scara:=SUBSTR(sform,i,1);
            scue:=SUBSTR(cuentap,i,1);
            if scara='9' then
                if scue='0' or scue='1' or scue='2' or scue='3' or scue='4' or scue='5' or scue='6' or scue='7' or
                    scue='8' or scue='9' then
                    NULL;
                else
                    ban:=false;
                end if;
            else
                if scara!=scue then
                    ban:=false;
                end if;
            end if;
        END LOOP;
        if ban=true then
            select count(*) into snum from con_plan p 
            where p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
                    p.codigo_sucursal=cast(sucursalp as NUMERIC) and p.tip_cue_codigo=cast(tipocuentap as NUMERIC) and 
                    p.cue_codigo=cuentap;
            if snum=0 then
                sdev:=devolver_cuentapadre(periodop,empresap,sucursalp,tipocuentap,cuentap,modulop);
                select count(*) into snum from con_plan p 
                where p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
                        p.codigo_sucursal=cast(sucursalp as NUMERIC) and p.tip_cue_codigo=cast(tipocuentap as NUMERIC) and 
                        p.cue_codigo=sdev;
                if snum=0 then
                    sdev:='Cuenta Superior No Existe debe Crear Primero';
                else
                    sdev:='SI';
                end if;
            else
                sdev:='Cuenta ya esta creada';
            end if;
        else
            sdev:='No Conside con el Formato';
        end if;
    end if;
    mensaje:=sdev;
   END;        
   
    PROCEDURE lstplancuentascrear (pn_codigo_usuario in number,
                                   periodop IN varchar2,
                                   empresap IN varchar2,
                                   sucursalp IN varchar2,
                                   codigotipocuenta IN varchar2,
                                   modulotipoplan IN varchar2,
                                   mensaje OUT varchar2) 
    IS
        snum NUMERIC;
    BEGIN
        select count(*) into snum 
        from con_plan p 
        where p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
          p.codigo_sucursal=cast(sucursalp as NUMERIC) and p.tip_cue_codigo=cast(codigotipocuenta as NUMERIC);
        if snum=0 then
            insert into con_plan 
            select cast(codigotipocuenta as NUMERIC),SUBSTR(p.par_texto,0,instr(p.par_texto,' ')),
                  SUBSTR(p.par_texto,INSTR(p.par_texto,' ')),null,null,null,null,0,
                  cast(periodop as NUMERIC),cast(empresap as NUMERIC),cast(sucursalp as NUMERIC),pn_codigo_usuario
            from con_parametros p
            where p.par_modulo=modulotipoplan and SUBSTR(p.par_codigo,1,2)='NS' and p.per_codigo=cast(periodop as NUMERIC) and
                  p.codigo_empresa=cast(empresap as NUMERIC) and p.codigo_sucursal=cast(sucursalp as NUMERIC)
            order by p.par_texto;
        end if;
    mensaje:='';
    END;       
    procedure lstDevolverCTAInicioFinal(codigoperiodo IN numeric,
                                        codigoempresa IN numeric,
                                        codigosucursal IN numeric,
                                        nombreinicio out varchar2,
                                        nombrefinal out varchar2,
                                        C_VALORES out ref_cursor) is
    begin
        OPEN C_VALORES FOR
            select min(cue_codigo) minimo,max(cue_codigo) maximo from con_plan
            where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and tip_cue_codigo=3;

        select cue_descripcion into nombreinicio
        from con_plan 
        where cue_codigo=(select min(cue_codigo) from con_plan where per_codigo=codigoperiodo 
                                and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and tip_cue_codigo=3) 
            and per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and tip_cue_codigo=3;    

        select cue_descripcion into nombrefinal
        from con_plan 
        where cue_codigo=(select max(cue_codigo) from con_plan where per_codigo=codigoperiodo 
                                and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and tip_cue_codigo=3) 
            and per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and tip_cue_codigo=3;    
    end; 

    
    PROCEDURE ingmodeliplancuentas (periodop             IN varchar2,
                                    pn_codigo_usuario    in number,
                                    empresap             IN varchar2,
                                    sucursalp            IN varchar2,
                                    tipocuentap          IN varchar2,
                                    cuentacodigop        IN varchar2,
                                    cuentacodigoantp     IN varchar2,
                                    descripcionp         IN varchar2,
                                    monedap              IN varchar2,
                                    actividadp           IN varchar2,
                                    bancop               IN varchar2,
                                    numerocuentasp       IN varchar2,
                                    movgrupop            IN varchar2,
                                    modulop              IN varchar2,
                                    tipo                 IN varchar2,
                                    mensaje              OUT varchar2,
                                    pv_error             OUT VARCHAR2) 
   IS
    scad VARCHAR2(200);
    snum INTEGER;
    dd NUMERIC;
   BEGIN
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'P4_CFRMPLAN', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos   
    if tipo='GRABAR' then
        if cuentacodigoantp='NEW' then
            devolver_cuentabienomal(periodop,empresap,sucursalp,tipocuentap,modulop,cuentacodigop,scad);
            if scad='SI' then
                if movgrupop='G' then
                    scad:=devolver_cuentapadre(periodop,empresap,sucursalp,tipocuentap,cuentacodigop,modulop);
                    select p.cue_grup_mov into dd from con_plan p
                    where per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
                          P.CODIGO_SUCURSAL=cast(sucursalp as NUMERIC) and tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                            cue_codigo=scad;
                    if dd=0 then
                        FOR cur in (select codigo_sucursal from sifv_sucursales where codigo_empresa=cast(empresap as NUMERIC))
                        loop                            
                            insert into con_plan(tip_cue_codigo,cue_codigo,cue_descripcion,mon_codigo,act_codigo,ban_codigo,
                                                cue_numero,cue_grup_mov,per_codigo,codigo_empresa,codigo_sucursal, codigo_usuario)
                                        VALUES(cast(tipocuentap as NUMERIC),cuentacodigop,descripcionp,cast(monedap as NUMERIC),
                                                cast(actividadp as NUMERIC),cast(bancop as NUMERIC),numerocuentasp,0,
                                                cast(periodop as NUMERIC),cast(empresap as NUMERIC),cur.codigo_sucursal,pn_codigo_usuario);
                        end loop;
                        mensaje:='Ingreso la Cuenta de grupo Correctamente';
                    else
                        mensaje:='No se Ingreso la Cuenta de Grupo '||scad;
                    end if;
                else
                    scad:=devolver_cuentapadre(periodop,empresap,sucursalp,tipocuentap,cuentacodigop,modulop);
                    select p.cue_grup_mov into dd from con_plan p
                    where per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
                           P.CODIGO_SUCURSAL=cast(sucursalp as NUMERIC) and tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                            cue_codigo=scad;
                    if dd=0 then
                        FOR cur in (select codigo_sucursal from sifv_sucursales where codigo_empresa=cast(empresap as NUMERIC))
                        loop                            
                            insert into con_plan(tip_cue_codigo,cue_codigo,cue_descripcion,mon_codigo,act_codigo,ban_codigo,
                                                    cue_numero,cue_grup_mov,per_codigo,codigo_empresa,codigo_sucursal,codigo_usuario)
                                        VALUES(cast(tipocuentap as NUMERIC),cuentacodigop,descripcionp,cast(monedap as NUMERIC),
                                                cast(actividadp as NUMERIC),cast(bancop as NUMERIC),numerocuentasp,1,
                                                cast(periodop as NUMERIC),cast(empresap as NUMERIC),cur.codigo_sucursal, pn_codigo_usuario);
                        end loop;
                        mensaje:='Ingreso la Cuenta Correctamente';
                    else
                        mensaje:='No se Ingreso la Cuenta '||scad;
                    end if;
                end if;
            else
                if scad='Cuenta ya esta creada' then
                    if movgrupop='G' then
                        scad:=devolver_cuentapadre(periodop,empresap,sucursalp,tipocuentap,cuentacodigop,modulop);
                        select p.cue_grup_mov into dd from con_plan p
                        where per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
                             P.CODIGO_SUCURSAL=cast(sucursalp as NUMERIC) and tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                            cue_codigo=scad;
                        if dd=0 then
                            update con_plan set cue_descripcion=descripcionp,
                            codigo_usuario=pn_codigo_usuario
                            where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap as NUMERIC) and 
                                    tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                                    cue_codigo=cuentacodigop;
                            mensaje:='Actualizo la Cuenta de Grupo Correctamente';
                        else
                            mensaje:='No se Actualizo la Cuenta de Grupo '||scad;
                        end if;
                    else
                        scad:=devolver_cuentapadre(periodop,empresap,sucursalp,tipocuentap,cuentacodigop,modulop);
                        select p.cue_grup_mov into dd from con_plan p
                        where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap as NUMERIC) and 
                              P.CODIGO_SUCURSAL=cast(sucursalp as NUMERIC) and  tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                                cue_codigo=scad;
                        if dd=0 then
                            
                            select count(*) into snum
                            from con_plan p
                            where p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap  as NUMERIC) and 
                                    p.cue_codigo like cuentacodigop||'%' and 
                                    length(p.cue_codigo)>length(cuentacodigop);
                            if snum=0 then
                                update con_plan set cue_descripcion=descripcionp,mon_codigo=cast(monedap as NUMERIC),
                                                    act_codigo=cast(actividadp as NUMERIC),ban_codigo=cast(bancop as NUMERIC),
                                                    cue_numero=numerocuentasp,cue_grup_mov=1
                                where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap  as NUMERIC) and 
                                        tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                                    cue_codigo=cuentacodigop;
                                mensaje:='Actualizo la Cuenta Correctamente';
                            else
                                mensaje:='No Se Actualizo la Cuenta';
                            end if;
                        else 
                            mensaje:='No se Actualizo la Cuenta '||scad;
                        end if;
                    end if;
                else
                    mensaje:=scad;
                end if;
            end if;
        else
            devolver_cuentabienomal(periodop,empresap,sucursalp,tipocuentap,modulop,cuentacodigop,scad);
            if scad='SI' then
                if movgrupop='G' then
                    scad:=devolver_cuentapadre(periodop,empresap,sucursalp,tipocuentap,cuentacodigop,modulop);
                    select p.cue_grup_mov into dd from con_plan p
                    where per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
                          P.CODIGO_SUCURSAL=cast(sucursalp as NUMERIC) and  tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                            cue_codigo=scad;
                    if dd=0 then            
                        update con_plan set cue_descripcion=descripcionp
                            where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap as NUMERIC) and 
                                    tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                                cue_codigo=cuentacodigoantp;
                            mensaje:='Actualizo la Cuenta de Grupo Correctamente';
                    else
                        mensaje:='No se Actualizo la Cuenta de Grupo '||scad;
                    end if;
                else
                    scad:=devolver_cuentapadre(periodop,empresap,sucursalp,tipocuentap,cuentacodigop,modulop);
                    select p.cue_grup_mov into dd from con_plan p
                    where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap as NUMERIC) and 
                          P.CODIGO_SUCURSAL=cast(sucursalp as NUMERIC) and  tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                                cue_codigo=scad;
                    if dd=0 then
                        update con_plan set cue_descripcion=descripcionp,mon_codigo=cast(monedap as NUMERIC),
                                            act_codigo=cast(actividadp as NUMERIC),ban_codigo=cast(bancop as NUMERIC),
                                            cue_numero=numerocuentasp
                        where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap  as NUMERIC) and 
                            tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                            cue_codigo=cuentacodigoantp;
                            mensaje:='Actualizo la Cuenta Correctamente';
                    else 
                            mensaje:='No se Actualizo la Cuenta '||scad;
                    end if;                
                end if;
            else
                if scad='Cuenta ya esta creada' then
                    if movgrupop='G' then
                        scad:=devolver_cuentapadre(periodop,empresap,sucursalp,tipocuentap,cuentacodigop,modulop);
                        select p.cue_grup_mov into dd from con_plan p
                        where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap as NUMERIC) and 
                              P.CODIGO_SUCURSAL=cast(sucursalp as NUMERIC) and  tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                            cue_codigo=scad;
                        if dd=0 then            
                            update con_plan set cue_descripcion=descripcionp,
                            con_plan.cue_grup_mov=0,
                            codigo_usuario=pn_codigo_usuario
                            where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap as NUMERIC) and 
                                    tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                                    cue_codigo=cuentacodigoantp;
                            mensaje:='Actualizo la Cuenta de Grupo Correctamente';
                        else
                            mensaje:='No se Actualizo la Cuenta de Grupo '||scad;
                        end if;
                    else
                        scad:=devolver_cuentapadre(periodop,empresap,sucursalp,tipocuentap,cuentacodigop,modulop);
                        select p.cue_grup_mov into dd from con_plan p
                        where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap as NUMERIC) and 
                               P.CODIGO_SUCURSAL=cast(sucursalp as NUMERIC) and tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                                cue_codigo=scad;
                        if dd=0 then
                            update con_plan set cue_descripcion=descripcionp,mon_codigo=cast(monedap as NUMERIC),
                                            act_codigo=cast(actividadp as NUMERIC),ban_codigo=cast(bancop as NUMERIC),
                                            cue_numero=numerocuentasp,
                                            con_plan.cue_grup_mov=1,
                                            codigo_usuario=pn_codigo_usuario
                            where per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap  as NUMERIC) and 
                                    tip_cue_codigo=cast(tipocuentap as NUMERIC) and
                                    cue_codigo=cuentacodigoantp;
                            mensaje:='Actualizo la Cuenta Correctamente';
                        else 
                            mensaje:='No se Actualizo la Cuenta '||scad;
                        end if;                
                    end if;
                else
                    mensaje:=scad;
                end if;
            end if;
        end if;
    else
        if movgrupop='M' then
            SELECT count(*) into snum from con_detalle_comprobantes dc 
            where dc.cue_codigo=cuentacodigop and dc.per_codigo=cast(periodop as NUMERIC) and dc.codigo_empresa=cast(empresap as NUMERIC) and
                    dc.tip_cue_codigo=cast(tipocuentap as NUMERIC) and dc.mon_codigo=cast(monedap as NUMERIC);
            if snum=0 then
                delete from con_plan 
                where cue_codigo=cuentacodigop and per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap as NUMERIC) and
                    tip_cue_codigo=cast(tipocuentap as NUMERIC) and mon_codigo=cast(monedap as NUMERIC);
                mensaje:='Se Elimino la Cuenta Correctamente';
            else
                mensaje:='No se Elimino la Cuenta tiene Transacciones';
            end if;
        else
            select count(*) into snum from con_plan p
            where p.cue_codigo like cuentacodigop||'%' and p.per_codigo=cast(periodop as NUMERIC) and p.codigo_empresa=cast(empresap as NUMERIC) and 
                    length(p.cue_codigo)>length(cuentacodigop) and 
                    p.tip_cue_codigo=cast(tipocuentap as NUMERIC)  and p.mon_codigo=cast(monedap as NUMERIC);
            if snum=0 then
                delete from con_plan 
                where cue_codigo=cuentacodigop and per_codigo=cast(periodop as NUMERIC) and codigo_empresa=cast(empresap as NUMERIC) and
                    tip_cue_codigo=cast(tipocuentap as NUMERIC) and mon_codigo=cast(monedap as NUMERIC);
                mensaje:='Se Elimino la Cuenta Correctamente';
            else
                mensaje:='No se Elimino la Cuenta tiene Sub Cuentas';
            end if;
        end if;
    end if;
   EXCEPTION WHEN OTHERS THEN 
      PV_ERROR:='Error: ' || sqlerrm;
   END;  
   
   PROCEDURE lstplancuentasnormal (periodop IN varchar2,
                                      empresap IN varchar2,
                                      sucursalp IN varchar2,
                                      codigomoneda IN varchar2,
                                      codigotipocuenta IN varchar2,
                                      cuentanumero IN varchar2,
                                      cuentanombre IN varchar2,
                                      movimiento IN varchar2,
                                      C_PLANCUENTAS out ref_cursor) IS
    scad VARCHAR(2000);
  BEGIN
    if movimiento='C' then
        scad:='select *
                        from con_plan p 
                        where p.per_codigo=cast('||periodop||' as NUMERIC) and p.codigo_empresa=cast('||empresap||' as NUMERIC) and 
                              p.codigo_sucursal=cast('||sucursalp||' as NUMERIC) and p.tip_cue_codigo=cast('||codigotipocuenta||' as NUMERIC) and
                              p.cue_codigo = '''||cuentanumero||'''';
        scad:=scad||' order by p.cue_codigo';
    else
        if movimiento='M' then 
            scad:='select p.cue_codigo,p.cue_descripcion,case p.cue_grup_mov when 1 THEN ''Movimiento'' else ''Grupo'' end cue_grup_mov
                    from con_plan p 
                    where p.per_codigo=cast('||periodop||' as NUMERIC) and p.codigo_empresa=cast('||empresap||' as NUMERIC) and 
                              p.codigo_sucursal=cast('||sucursalp||' as NUMERIC) and p.tip_cue_codigo=cast('||codigotipocuenta||' as NUMERIC) and
                              p.cue_codigo like '''||cuentanumero||'%'' and upper(p.cue_descripcion) like '''||upper(cuentanombre)||'%'' and
                            p.cue_grup_mov=1';
            if codigomoneda is not null or length(codigomoneda)>0 then
                scad:=scad||' and p.mon_codigo='||codigomoneda;
            end if;
            scad:=scad||' order by p.cue_codigo';
        else
            if movimiento='G' then
                scad:='select p.cue_codigo,p.cue_descripcion,case p.cue_grup_mov when 1 THEN ''Movimiento'' else ''Grupo'' end cue_grup_mov
                        from con_plan p 
                        where p.per_codigo=cast('||periodop||' as NUMERIC) and p.codigo_empresa=cast('||empresap||' as NUMERIC) and 
                                  p.codigo_sucursal=cast('||sucursalp||' as NUMERIC) and p.tip_cue_codigo=cast('||codigotipocuenta||' as NUMERIC) and
                                  p.cue_codigo like '''||cuentanumero||'%'' and upper(p.cue_descripcion) like '''||upper(cuentanombre)||'%'' and
                                p.cue_grup_mov=0 order by p.cue_codigo'; 
            else
                if movimiento='T' then
                    scad:='select * from (
                            select p.cue_codigo,p.cue_descripcion,case p.cue_grup_mov when 1 THEN ''Movimiento'' else ''Grupo'' end cue_grup_mov
                            from con_plan p 
                            where p.per_codigo=cast('||periodop||' as NUMERIC) and p.codigo_empresa=cast('||empresap||' as NUMERIC) and 
                                      p.codigo_sucursal=cast('||sucursalp||' as NUMERIC) and p.tip_cue_codigo=cast('||codigotipocuenta||' as NUMERIC) and
                                      p.cue_codigo like '''||cuentanumero||'%'' and upper(p.cue_descripcion) like '''||upper(cuentanombre)||'%'' and
                                    p.cue_grup_mov=0'; 
                    scad:=scad||' union all ';
                    scad:=scad||'select p.cue_codigo,p.cue_descripcion,case p.cue_grup_mov when 1 THEN ''Movimiento'' else ''Grupo'' end cue_grup_mov
                                    from con_plan p 
                                    where p.per_codigo=cast('||periodop||' as NUMERIC) and p.codigo_empresa=cast('||empresap||' as NUMERIC) and 
                                              p.codigo_sucursal=cast('||sucursalp||' as NUMERIC) and p.tip_cue_codigo=cast('||codigotipocuenta||' as NUMERIC) and
                                              p.cue_codigo like '''||cuentanumero||'%'' and upper(p.cue_descripcion) like '''||upper(cuentanombre)||'%'' and
                                            p.cue_grup_mov=1';
                    if codigomoneda is not null or length(codigomoneda)>0 then
                        scad:=scad||' and p.mon_codigo='||codigomoneda;
                    end if;
                    scad:=scad||') a order by cue_codigo';
                end if;
            end if;
        end if;
    end if;
    OPEN C_PLANCUENTAS FOR scad;
  END;  

  PROCEDURE lstbancos (periodop IN varchar2,
                          empresap IN varchar2,
                          sucursalp IN varchar2,
                          bancop IN varchar2,
                          codigop IN varchar2,
                          C_BANCOS out ref_cursor) IS
  BEGIN
    if codigop is null or length(codigop)=0 then
        OPEN C_BANCOS FOR
            select * from con_bancos b
            where b.per_codigo=cast(periodop as NUMERIC) and b.codigo_empresa=cast(empresap as NUMERIC) and
                    b.codigo_sucursal=cast(sucursalp as NUMERIC) and upper(b.ban_descripcion) like upper(bancop) ||'%';
    else
        OPEN C_BANCOS FOR
            select * from con_bancos b
            where b.per_codigo=cast(periodop as NUMERIC) and b.codigo_empresa=cast(empresap as NUMERIC) and
                    b.codigo_sucursal=cast(sucursalp as NUMERIC) and b.ban_codigo=cast(codigop as NUMERIC);
    end if;
  END;
  
  PROCEDURE ingmodelibancos (periodop IN NUMERIC,
                             empresap IN NUMERIC,
                             sucursalp IN NUMERIC,
                             bancop IN varchar2,
                             codigop IN OUT varchar2,
                             tipo IN varchar2,
                             mensaje OUT varchar2) is
   begin
    if tipo='GRABAR' then
      if codigop='NEW' then
        select  NVL(max(ban_codigo), 0)+1 into codigop from con_bancos where PER_CODIGO=periodop and CODIGO_EMPRESA=empresap and CODIGO_SUCURSAL=sucursalp;
        FOR cur in (select codigo_sucursal from sifv_sucursales where codigo_empresa=cast(empresap as NUMERIC))
        loop                            
            insert into con_bancos values(cast(codigop as NUMERIC),bancop,periodop,empresap,cur.codigo_sucursal);
        end loop;
        mensaje:='Se Ingreso El Banco Exitosamente';
      else
        update con_bancos set BAN_DESCRIPCION=bancop where BAN_CODIGO=cast(codigop as NUMERIC) and CODIGO_EMPRESA=empresap;
        mensaje:='Se Actualizo El Banco Exitosamente';
      end if;
    else
        delete from con_bancos where BAN_CODIGO=cast(codigop as NUMERIC) and CODIGO_EMPRESA=empresap;
        mensaje:='Se Elimino El Banco Exitosamente';
    end if;
   end;
   
    PROCEDURE lstactividad (periodop IN varchar2,
                              empresap IN varchar2,
                              sucursalp IN varchar2,
                              descripcionp IN varchar2,
                              codigop IN varchar2,
                                C_ACTIVIDADES out ref_cursor) IS
    BEGIN
        if codigop is null or length(codigop)=0 then
            OPEN C_ACTIVIDADES FOR
                select * from con_actividades b
                where b.per_codigo=cast(periodop  as NUMERIC) and b.codigo_empresa=cast(empresap as NUMERIC) and
                        b.codigo_sucursal=cast(sucursalp as NUMERIC) and upper(b.act_descripcion) like upper(descripcionp) ||'%';
        else
            OPEN C_ACTIVIDADES FOR
                select * from con_actividades b
                where b.per_codigo=cast(periodop as NUMERIC) and b.codigo_empresa=cast(empresap as NUMERIC) and
                        b.codigo_sucursal=cast(sucursalp as NUMERIC) and b.act_codigo=cast(codigop as NUMERIC);
        end if;
    END;
    
    PROCEDURE ingmodeliactividad (periodop IN NUMERIC,
                                empresap IN NUMERIC,
                                sucursalp IN NUMERIC,
                                actividadp IN varchar2,
                                codigop IN OUT varchar2,
                                tipo IN varchar2,
                                mensaje OUT varchar2) is
    begin
    if tipo='GRABAR' then
      if codigop='NEW' then
        select  NVL(max(act_codigo), 0)+1 into codigop from con_actividades where PER_CODIGO=periodop and CODIGO_EMPRESA=empresap and CODIGO_SUCURSAL=sucursalp;
        FOR cur in (select codigo_sucursal from sifv_sucursales where codigo_empresa=cast(empresap as NUMERIC))
        loop                            
            insert into con_actividades values(cast(codigop as NUMERIC),actividadp,periodop,empresap,cur.codigo_sucursal);
        end loop;
        mensaje:='Se Ingreso La Actividad Exitosamente';
      else
        update con_actividades set ACT_DESCRIPCION=actividadp where ACT_CODIGO=cast(codigop as NUMERIC) and CODIGO_EMPRESA=empresap;
        mensaje:='Se Actualizo La Actividad Exitosamente';
      end if;
    else
        delete from con_actividades where ACT_CODIGO=cast(codigop as NUMERIC) and CODIGO_EMPRESA=empresap;
        mensaje:='Se Elimino La Actividad Exitosamente';
    end if;
    end;
  
    PROCEDURE lstmonedas (periodop IN varchar2,
                              empresap IN varchar2,
                              sucursalp IN varchar2,
                              descripcionp IN varchar2,
                              codigop IN varchar2,
                              C_MONEDAS out ref_cursor) IS
  BEGIN
    if codigop is null or length(codigop)=0 then
        OPEN C_MONEDAS FOR
            select * from con_monedas b
            where b.per_codigo=cast(periodop as NUMERIC) and b.codigo_empresa=cast(empresap as NUMERIC) and
                    b.codigo_sucursal=cast(sucursalp as NUMERIC) and upper(b.mon_descripcion) like upper(descripcionp) ||'%';
    else
        OPEN C_MONEDAS FOR
            select * from con_monedas b
            where b.per_codigo=cast(periodop as NUMERIC) and b.codigo_empresa=cast(empresap as NUMERIC) and
                    b.codigo_sucursal=cast(sucursalp as NUMERIC) and b.mon_codigo=cast(codigop as NUMERIC);
    end if;
  END;

    PROCEDURE ingmodelimoneda (periodop IN NUMERIC,
                                empresap IN NUMERIC,
                                sucursalp IN NUMERIC,
                                monedap IN varchar2,
                                codigop IN OUT varchar2,
                                tipo IN varchar2,
                                mensaje OUT varchar2) is
    begin
    if tipo='GRABAR' then
      if codigop='NEW' then
        select  NVL(max(mon_codigo), 0)+1 into codigop from con_monedas where PER_CODIGO=periodop and CODIGO_EMPRESA=empresap and CODIGO_SUCURSAL=sucursalp;
        FOR cur in (select codigo_sucursal from sifv_sucursales where codigo_empresa=cast(empresap as NUMERIC))
        loop 
            insert into con_monedas values(cast(codigop as NUMERIC),monedap,periodop,empresap,cur.codigo_sucursal);
        end loop;
        mensaje:='Se Ingreso La Moneda Exitosamente';
      else
        update con_monedas set MON_DESCRIPCION=monedap where MON_CODIGO=cast(codigop as NUMERIC) and CODIGO_EMPRESA=empresap;
        mensaje:='Se Actualizo La Moneda Exitosamente';
      end if;
    else
        delete from con_monedas where MON_CODIGO=cast(codigop as NUMERIC) and CODIGO_EMPRESA=empresap;
        mensaje:='Se Elimino La Moneda Exitosamente';
    end if;    
    end;

    PROCEDURE devolver_cierre_periodo (codigoperiodo IN numeric,
                                          codigoempresa IN numeric,
                                          codigosucursal IN numeric,
                                          C_CIERRE out ref_cursor) IS
    BEGIN
        OPEN C_CIERRE FOR
        SELECT p.par_texto
        FROM CON_PARAMETROS p 
        WHERE p.PER_CODIGO=codigoperiodo and p.codigo_empresa=codigoempresa AND 
                p.CODIGO_SUCURSAL=codigosucursal AND p.PAR_MODULO='CIERRE';
    END;

    PROCEDURE lsttipodocumentos (codigoperiodo IN numeric,
                                  codigoempresa IN numeric,
                                  codigosucursal IN numeric,
                                  codigoagencia IN numeric,
                                  codigomoneda IN numeric,
                                  codigotipodocumento IN varchar2,
                                  descripciontipodocumento IN varchar2,
                                  C_DOCUMENTOS1 out ref_cursor,
                                  C_DOCUMENTOS2 out ref_cursor) IS
       scue_codigo VARCHAR2(50);
     BEGIN
    if codigotipodocumento IS NULL OR length(codigotipodocumento)=0 then
         OPEN C_DOCUMENTOS1 FOR
            select td.*,'[' ||tip_doc_codigo||'] '||tip_doc_descripcion combo from con_tipodocumentos td
            where td.per_codigo=codigoperiodo and td.codigo_empresa=codigoempresa and
                    td.codigo_sucursal=codigosucursal and td.codigo_agencia=codigoagencia and
                    td.mon_codigo=codigomoneda and 
                    td.tip_doc_descripcion like descripciontipodocumento || '%'
            order by td.tip_doc_codigo;
        OPEN C_DOCUMENTOS2 FOR
            SELECT 'UNO' AA FROM DUAL;
    else
        OPEN C_DOCUMENTOS1 FOR
            select * from con_tipodocumentos td
            where td.per_codigo=codigoperiodo and td.codigo_empresa=codigoempresa and
                    td.codigo_sucursal=codigosucursal and td.codigo_agencia=codigoagencia and
                    td.mon_codigo=codigomoneda and td.tip_doc_codigo=cast(codigotipodocumento as NUMERIC);

        select td.tip_doc_cueparasum into scue_codigo
        from con_tipodocumentos td
        where td.per_codigo=codigoperiodo and td.codigo_empresa=codigoempresa and
                td.codigo_sucursal=codigosucursal and td.codigo_agencia=codigoagencia and
                td.mon_codigo=codigomoneda and td.tip_doc_codigo=cast(codigotipodocumento as NUMERIC);
        
        if scue_codigo is NULL or length(scue_codigo)>0 then
            OPEN C_DOCUMENTOS2 FOR
                select p.cue_codigo,p.cue_descripcion,p.ban_codigo,
                        (select b.ban_descripcion from con_bancos b 
                            where b.ban_codigo=p.ban_codigo and b.codigo_empresa=codigoempresa and
                                    b.codigo_sucursal=codigosucursal and b.per_codigo=codigoperiodo) banco,
                    p.cue_numero
                from con_plan p
                where p.per_codigo=codigoperiodo and p.codigo_empresa=codigoempresa and
                        p.codigo_sucursal=codigosucursal and p.cue_codigo=scue_codigo;
        ELSE
            OPEN C_DOCUMENTOS2 FOR
                SELECT 'UNO' AA FROM DUAL;        
        end if;
    end if;     
     END;
--------------------
    PROCEDURE ingmodeletipodocumentos (pn_codigo_usuario IN NUMBER,
                                      codigoperiodo IN numeric,
                                      codigoempresa IN numeric,
                                      codigosucursal IN numeric,
                                      codigoagencia IN numeric,
                                      codigomoneda IN numeric,
                                      codigotipodocumento IN numeric,
                                      descripciontipodocumento IN varchar2,
                                      tipodocumentoparteini in varchar2,
                                      tipodocumentonumero in numeric,
                                      tipodocumentocueparasum in varchar2,
                                      tipoconcodigo in numeric,
                                      tipodocumentocredeb in varchar2,
                                      tipodocumentocual in numeric,
                                      tipodocumentoretencion in numeric,
                                      tipodocumentocontable in numeric,
                                      tipo IN varchar2,
                                      mensaje OUT varchar2,
                                      pv_error    out varchar2) 
    is
      num numeric;
      tipodocumentocueparasum1 varchar2(20);
      codigoagen numeric;
    BEGIN

       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'P5_CFRM_DOCUMENTOS', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
           
       if tipo='GRABAR' then
          select count(*) into num from con_tipodocumentos td
          where td.per_codigo=codigoperiodo and td.codigo_empresa=codigoempresa and
                td.codigo_sucursal=codigosucursal and td.codigo_agencia=codigoagencia and
                td.tip_doc_codigo=codigotipodocumento;
          if tipodocumentocueparasum is null or length(tipodocumentocueparasum)=0 then
              tipodocumentocueparasum1:='.';
          else
              tipodocumentocueparasum1:=tipodocumentocueparasum;
          end if;
          
          if num=0 then
              FOR cur in (select codigo_sucursal from sifv_sucursales where codigo_empresa=codigoempresa)
              loop
                  select codigo_agencia into codigoagen from sifv_agencias where codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal; 
                  insert into con_tipodocumentos(TIP_DOC_CODIGO,TIP_DOC_DESCRIPCION,TIP_DOC_PARTE_INI,
                                                  TIP_DOC_NUMERO,TIP_DOC_CUEPARASUM,TIP_CON_CODIGO,TIP_DOC_CRE_DEB,
                                                  TIP_DOC_CUAL,TIP_DOC_RETENCION,TIP_DOC_CONTABLE,PER_CODIGO,CODIGO_EMPRESA,
                                                  CODIGO_SUCURSAL,CODIGO_AGENCIA,MON_CODIGO) 
                                         values(codigotipodocumento,descripciontipodocumento,tipodocumentoparteini,
                                                 tipodocumentonumero,tipodocumentocueparasum1,tipoconcodigo,tipodocumentocredeb,
                                                 tipodocumentocual,tipodocumentoretencion,tipodocumentocontable,codigoperiodo,codigoempresa,
                                                 cur.codigo_sucursal,codigoagen,codigomoneda);
              end loop;
              mensaje:='Se Ingreso el Tipo Documento Exitosamente';
          else
              --actualiza todos los campos menos la secuencia del documento
              update con_tipodocumentos set TIP_DOC_DESCRIPCION=descripciontipodocumento,TIP_DOC_PARTE_INI=tipodocumentoparteini,
                                            TIP_DOC_CUEPARASUM=tipodocumentocueparasum1,TIP_CON_CODIGO=tipoconcodigo,TIP_DOC_CRE_DEB=tipodocumentocredeb,
                                            TIP_DOC_CUAL=tipodocumentocual,TIP_DOC_RETENCION=TIP_DOC_RETENCION,TIP_DOC_CONTABLE=tipodocumentocontable,MON_CODIGO=codigomoneda
              where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and
                  tip_doc_codigo=codigotipodocumento;  
             --actualiza la secuencia del documento unicamente para la sucursal actual
              update con_tipodocumentos set TIP_DOC_NUMERO=tipodocumentonumero
              where tip_doc_codigo=codigotipodocumento
              and per_codigo=codigoperiodo 
              and codigo_sucursal=codigosucursal
              and codigo_agencia=codigoagencia
              and codigo_empresa=codigoempresa;

              mensaje:='Se Actualizo el Tipo Documento Exitosamente';

          end if;
        else
          delete from con_tipodocumentos
          where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and
                  tip_doc_codigo=codigotipodocumento;  
              mensaje:='Se Elimino el Tipo Documento Exitosamente';
        end if;
        commit;
    EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al guardar informacion..'||sqlerrm;
        rollback;      
    end ingmodeletipodocumentos;
  ----------------------
    PROCEDURE lsttiporetenciones (codigoperiodo IN numeric,
                                    codigoempresa IN numeric,
                                    codigosucursal IN numeric,
                                    tipo IN varchar2,
                                    codigotipo IN varchar2,
                                    C_RETENCION out ref_cursor)IS
    BEGIN
    if tipo='TIPO' then
        OPEN C_RETENCION FOR
            select ctr.ret_tipo from con_tipo_retenciones ctr
            where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal
            group by ctr.ret_tipo;
    else
        if tipo='CLASE' then
            OPEN C_RETENCION FOR
                select ctr.*,'['||ctr.ret_clase||'] '||ctr.ret_descripcion descripcion from con_tipo_retenciones ctr
                where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and
                        ret_tipo=codigotipo;
        end if;
    end if;    
    END;                               

    PROCEDURE ingmodeletiporetenciones(codigoperiodo IN numeric,
                                        codigoempresa IN numeric,
                                        codigosucursal IN numeric,
                                        retencionclase numeric,
                                        retencionedescripcion VARCHAR2,
                                        retencionporcentaje numeric,
                                        retenciontipo VARCHAR2,
                                        codigoporcreteiva numeric,
                                        cuentacontablecredito varchar2,
                                        clasificacion VARCHAR2,
                                        tipo IN varchar2,
                                        mensaje OUT varchar2) IS
    num numeric;
   BEGIN
        if tipo='GRABAR' then
            select count(*) into num from con_tipo_retenciones
            where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and
                  ret_clase=retencionclase;
            insert into con_tipo_retenciones(RET_CLASE,RET_DESCRIPCION,RET_PORCENTAJE,RET_TIPO,PER_CODIGO,CODIGO_EMPRESA,
                                            CODIGO_SUCURSAL,CODIGO_PORC_RET_IVA,CUENTA_CONTABLE_CREDITO,CLASIFICACION)
                                     values(retencionclase,retencionedescripcion,retencionporcentaje,retenciontipo,codigoperiodo,codigoempresa,
                                            codigosucursal,codigoporcreteiva,cuentacontablecredito,clasificacion);
        end if;
   END;
                                     
   PROCEDURE lstusuariosagencia (codigoempresap IN varchar2,
                                codigosucursalp IN varchar2,
                                C_USUARIOSAGENCIAS out ref_cursor,
                                C_USUARIOSAGENCIAS1 out ref_cursor) IS
   ln_codigoagencia NUMERIC;
   BEGIN
    OPEN C_USUARIOSAGENCIAS FOR
        SELECT a.codigo_agencia,a.descripcion FROM sifv_agencias a
        WHERE a.codigo_sucursal=cast(codigosucursalp as NUMERIC) AND a.codigo_empresa=cast(codigoempresap as NUMERIC);
    
    SELECT a.codigo_agencia into ln_codigoagencia FROM sifv_agencias a
    WHERE a.codigo_sucursal=cast(codigosucursalp as NUMERIC) AND a.codigo_empresa=cast(codigoempresap as NUMERIC);
    
/*    
    OPEN C_USUARIOSAGENCIAS1 FOR
        SELECT us.codigo_usuario codigo_usuario,ltrim(rtrim(us.usu_nombres))||' '||ltrim(rtrim(us.usu_apellidos)) As nombres
        FROM sifv_usuarios_sistema us,sifv_usuarios_agencias ua
        WHERE     us.codigo_usuario=ua.codigo_usuario 
                and ua.codigo_empresa=cast(codigoempresap as NUMERIC)
                and ua.codigo_sucursal= cast(codigosucursalp as NUMERIC)
                and ua.codigo_agencia = ln_codigoagencia
        order by nombres;
*/        
    OPEN C_USUARIOSAGENCIAS1 FOR
        SELECT us.codigo_usuario codigo_usuario,ltrim(rtrim(us.usu_nombres))||' '||ltrim(rtrim(us.usu_apellidos)) As nombres
        FROM sifv_usuarios_sistema us,sifv_usuarios_agencias ua
        WHERE     us.codigo_usuario=ua.codigo_usuario 
                and ua.codigo_empresa=cast(codigoempresap as NUMERIC)
        order by nombres;

   END;
   
   PROCEDURE lsttipocomprobantes (codigop IN varchar2,
                                    descripcionp IN varchar2,       
                                    C_TIPOCOMPROBANTES out ref_cursor) IS
   BEGIN
        if codigop IS NULL OR length(codigop)=0 then
                OPEN C_TIPOCOMPROBANTES FOR
                    select * from con_tipocomprobante b
                    where upper(b.tip_con_descripcion) like upper(descripcionp) ||'%';
        else
            OPEN C_TIPOCOMPROBANTES FOR
                select * from con_tipocomprobante b
                where b.tip_con_codigo=cast(codigop as NUMERIC);
    end if;
   END;
   
   PROCEDURE lstcomptipocomprobantes (codigo IN varchar2,
                                        descripcionp IN varchar2,
                                        C_COMTIPOCOMPROBANTES out ref_cursor) IS
   BEGIN
       if  codigo IS null or length(codigo)=0 then
            OPEN C_COMTIPOCOMPROBANTES FOR
                select * from comp_tipos_comprobantes where descripcion like descripcionp||'%';
        else
            OPEN C_COMTIPOCOMPROBANTES FOR
                select * from comp_tipos_comprobantes where codigo_tipo_comprobante=codigo;
        end if;
   END;
   
   PROCEDURE ingmodelicomprobantes (pn_codigo_usuario in number,
                                    codigotipodoc     IN numeric,
                                    codigomenada      IN numeric,
                                    numerocom         IN OUT varchar2,
                                    conceptocom       IN varchar2,
                                    funetecom         IN varchar2,
                                    contabilizadocom  IN numeric,
                                    revisadocom       IN numeric,
                                    benificiariocom   IN varchar2,
                                    facturacom        IN varchar2,
                                    codigobanco1      IN numeric,
                                    chequecom         IN varchar2,
                                    numerocue         IN varchar2,
                                    cliprovcom        IN varchar2,
                                    notrancom         IN varchar2,
                                    fechacom          IN date,
                                    estadocom         IN varchar2,
                                    codigoperiodo     IN numeric,
                                    codigoempresa     IN numeric,
                                    codigosucursal    IN numeric,
                                    codigoagencia     IN numeric,
                                    tipo              IN varchar2,
                                    mensaje           OUT varchar2,
                                    pv_error          out varchar2,
                                    snret             OUT numeric) 
    IS
    snum VARCHAR(50);
    snum1 NUMERIC;
    spar VARCHAR(10);
    codigobanco numeric;
    a NUMERIC;
    b NUMERIC;
    c NUMERIC;
    d NUMERIC; 
    lv_fecha_cierre     varchar2(10):=null;
    ld_fecha_comp_modifica date:=to_date('01/01/1900','dd/mm/yyyy');
    BEGIN
  if tipo='GRABAR' then
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'Q_1CFRMCOMPROBANTES', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
       
        --validamos el cierre de mes mod. el 3/08/2022
       begin 
           SELECT p.par_texto dia
           into lv_fecha_cierre
           FROM CON_PARAMETROS p 
           WHERE p.PER_CODIGO=codigoperiodo 
           and p.codigo_empresa=codigoempresa 
           AND p.CODIGO_SUCURSAL=codigosucursal 
           AND p.PAR_MODULO='CIERRE' 
           AND p.PAR_CODIGO='CM';

           if trunc(fechacom)<=to_date(lv_fecha_cierre,'dd/mm/yyyy') then
                pv_error:='No se pueden ingresar comprobantes con fecha anterior o igual a la fecha de cierre... ' || lv_fecha_cierre;
                return;
           end if;               
       exception when others then
            null;
       end;         
       --fin validacion cierre de mes
         
      if numerocom is null or numerocom='NEW' then
          select td.tip_doc_numero,tip_doc_parte_ini into snum1,spar from con_tipodocumentos td 
          where td.tip_doc_codigo=codigotipodoc and td.per_codigo=codigoperiodo and
                  td.codigo_empresa=codigoempresa and td.codigo_sucursal=codigosucursal and
                  td.codigo_agencia=codigoagencia and td.mon_codigo=codigomenada;
            snum:=spar||lpad(snum1,9,'0');
          update con_tipodocumentos set tip_doc_numero=snum1+1
          where tip_doc_codigo=codigotipodoc and per_codigo=codigoperiodo and
                  codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and
                  codigo_agencia=codigoagencia and mon_codigo=codigomenada;
      else
          --valida la fecha del comprobante que va a modificar 4/08/2022
          begin
              select com_fecha 
              into ld_fecha_comp_modifica
              from con_cabecera_comprobantes
              where com_numero=numerocom and mon_codigo=codigomenada and per_codigo=codigoperiodo and 
                      codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and codigo_agencia=codigoagencia;
              
              if trunc(ld_fecha_comp_modifica)<=to_date(lv_fecha_cierre,'dd/mm/yyyy') then
                   pv_error:='No se modificar comprobantes con fecha anterior o igual a la fecha de cierre... ' || lv_fecha_cierre;
                   return;
              end if;            
          exception when others then
              pv_error:='No se puede encontrar el comprobante a modificar...';
              return;
          end;                  
          -- fin validacion
                 
          delete from con_detalle_comprobantes 
          where com_numero=numerocom and mon_codigo=codigomenada and per_codigo=codigoperiodo and 
                  codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and codigo_agencia=codigoagencia;
      end if;
      if codigobanco1=-1 then
          codigobanco:=-1;
      else    
            codigobanco:=codigobanco1;  
      end if;
      if numerocom='NEW' then
          insert into con_cabecera_comprobantes(tip_doc_codigo,mon_codigo,com_numero,com_concepto,com_fuente,
                                              com_contabilizado,com_revisado,com_beneficiario,com_factura,ban_codigo,
                                              com_cheque,cue_numero,com_cliprov,com_notran,com_fecha,com_estado,per_codigo,
                                              codigo_empresa,codigo_agencia,codigo_sucursal)
                                      values(codigotipodoc,codigomenada,snum,conceptocom,funetecom,
                                              contabilizadocom,revisadocom,benificiariocom,facturacom,codigobanco,
                                              chequecom,numerocue,cliprovcom,notrancom,fechacom,estadocom,codigoperiodo,
                                              codigoempresa,codigoagencia,codigosucursal);
      else
          update con_cabecera_comprobantes set tip_doc_codigo=codigotipodoc,com_concepto=conceptocom,com_fuente=funetecom,
                                              com_revisado=revisadocom,com_beneficiario=benificiariocom,com_factura=facturacom,
                                              ban_codigo=codigobanco,com_cheque=chequecom,cue_numero=numerocue,com_cliprov=cliprovcom,
                                              com_notran=notrancom,com_fecha=fechacom,com_estado=estadocom
                      where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and 
                              codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=numerocom;
          snum:=numerocom;
      end if;
      
      if numerocom='NEW' then
          mensaje:='Se Ingreso Correctamente el Comprobante';
      else
          mensaje:='Se Actualizo Correctamente el Comprobante';
      end if;
      select td.tip_doc_retencion into snret from con_tipodocumentos td 
      where td.tip_doc_codigo=codigotipodoc and td.per_codigo=codigoperiodo and
              td.codigo_empresa=codigoempresa and td.codigo_sucursal=codigosucursal and
            td.codigo_agencia=codigoagencia and td.mon_codigo=codigomenada;
      numerocom:=snum;
  else
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'Q_1CFRMCOMPROBANTES', --pv_codigo_opcion
                                  'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
         
      update con_cabecera_comprobantes set com_estado='A'
    where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and 
            codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=numerocom;
      mensaje:='Se Anulo Correctamente el Comprobante';
  end if;
    Exception 
     When others then
         pv_error:= To_Char(Sqlcode)||' - '||Sqlerrm;
  END ingmodelicomprobantes;
                                      
   PROCEDURE ingdetallecomprobantes(numerocom in varchar2,
                                codigomenada IN numeric,
                                codigoperiodo IN numeric,
                                codigoempresa IN numeric,
                                codigoagencia IN numeric,
                                codigosucursal IN numeric,
                                reingreso IN varchar2,
                                codigotipocue IN numeric,
                                codigocue IN varchar2,
                                conceptocomdet IN varchar2,
                                credevcom IN varchar2,
                                valorcom IN numeric,
                                compromisocom IN varchar2,
                                devengacom IN varchar2,
                                devenincom IN varchar2,
                                indice in numeric) IS
        reingreso1 varchar2(2);
        compromisocom1 varchar2(2);
        devengacom1   varchar2(2);   
        devenincom1  varchar2(2);   
    BEGIN
              if reingreso is null or length(reingreso)=0 then
                  reingreso1:='-1';
              else
                  if reingreso='S' then
                      reingreso1:='1';
                  else
                      if reingreso='N' then
                          reingreso1:='0';
                      end if;
                  end if;
              end if;
              if compromisocom is null or length(compromisocom)=0 then
                  compromisocom1:='-1';
              else
                  if compromisocom='S' then
                      compromisocom1:='1';
                  else
                      if compromisocom='N' then
                          compromisocom1:='0';
                      end if;
                  end if;
              end if;
              if devengacom is null or length(devengacom)=0 then
                  devengacom1:='-1';
              else
                  if devengacom='S' then
                      devengacom1:='1';
                  else
                      if devengacom='N' then
                          devengacom1:='0';
                      end if;
                  end if;
              end if;
              if devenincom is null or length(devenincom)=0 then
                  devenincom1:='-1';
              else
                  if devenincom='S' then
                      devenincom1:='1';
                  else
                      if devenincom='N' then
                          devenincom1:='0';
                      end if;
                  end if;
              end if;
              insert into con_detalle_comprobantes(com_numero,mon_codigo,com_reingreso,tip_cue_codigo,cue_codigo,com_concepto,
                                                      com_cre_deb,com_valor,com_compromiso,com_deven_ga,com_deven_in,numero_linea,
                                                      per_codigo,codigo_empresa,codigo_agencia,codigo_sucursal)
                                              values(numerocom,codigomenada,cast(reingreso1 as NUMERIC),codigotipocue,codigocue,conceptocomdet,
                                                      credevcom,valorcom,cast(compromisocom1 as NUMERIC),
                                                      cast(devengacom1 as NUMERIC),cast(devenincom1 as NUMERIC),indice,
                                                                                             codigoperiodo,codigoempresa,codigoagencia,codigosucursal);
          Exception 
       When others then
        dbms_output.put_line (To_Char(Sqlcode)||' - '||Sqlerrm);
           rollback;
                   
    END ingdetallecomprobantes;                                
    
      PROCEDURE lstcomprobantes (tipo               IN varchar2,
                              numeroinicio        IN varchar2,
                              numerofinal         IN varchar2,
                              fechainicio         IN date,
                              fechafinal          IN date,
                              estado              IN varchar,
                              codigoperiodo       IN numeric,
                              codigoempresa       IN numeric,
                              codigosucursal      IN numeric,
                              codigoagencia       IN numeric,
                              codigomenada        IN numeric,
                              numerocom           IN varchar2,
                              codigotipodoc       IN numeric,
                              pn_identificador    in numeric,
                              C_COMCOMPROBANTES   out ref_cursor,
                              C_COMCOMPROBANTES1  out ref_cursor,
                              C_COMCOMPROBOFI     OUT ref_cursor) 
    IS
    scad varchar(5000);
    lv_com_numero varchar(20);
    snret NUMERIC;
    BEGIN
        if tipo='NUMERO' or tipo ='FECHA' then
        scad:='         select (select tip_doc_descripcion
                        from con_tipodocumentos
                        where tip_doc_codigo=cc.tip_doc_codigo and per_codigo='||codigoperiodo||' and
                                codigo_empresa='||codigoempresa||' and codigo_sucursal='||codigosucursal||' and
                                codigo_agencia='||codigoagencia||' and mon_codigo='||codigomenada||') documento,
                                cc.com_numero,cc.com_fecha,case when cc.com_estado=''M'' then ''MAYORIZADO''
                                                                when cc.com_estado=''P'' then ''PENDIENTE''
                                                                when cc.com_estado=''I'' then ''INCOMPLETO''
                                                                when cc.com_estado=''A'' then ''ANULADO''
                                                                end com_estado,
                    SUBSTR(cc.com_concepto,1,10) com_concepto,SUBSTR(cc.com_fuente,1,10) com_fuente,
                    
                    (select max(identificador)from con_detalle_comprob_ofi
                    where codigo_sucursal='|| codigosucursal ||'
                    and com_numero= cc.com_numero
                    and per_codigo='|| codigoperiodo ||') identificador, cc.codigo_sucursal,
                    
                    nvl((select gasto_no_deducible
                    from CON_COMPROB_GASTOS_NO_DEDUCIBLES
                    where com_numero = cc.com_numero
                    and codigo_sucursal = cc.codigo_sucursal
                    and per_codigo = cc.per_codigo),''N'') gasto_no_deducible
                    
                from con_cabecera_comprobantes cc
                where per_codigo='||codigoperiodo||' and codigo_empresa='||codigoempresa||' and
                        codigo_agencia='||codigoagencia||' and codigo_sucursal='||codigosucursal||' and
                        mon_codigo='||codigomenada;
             if tipo='NUMERO' then
                 scad:=scad||' and cast(SUBSTR(com_numero,3,length(com_numero)-2) as NUMERIC) BETWEEN cast('||numeroinicio||' as NUMERIC) and cast('||numerofinal||' as NUMERIC)';
             end if;
             if tipo ='FECHA' then
                 scad:=scad||' and cc.com_fecha BETWEEN '''||fechainicio||''' and '''||fechafinal||'''';
             end if;
            if estado<>'TODOS' then
                scad:=scad||' and com_estado='''||estado||'''';
            end if;
            if codigotipodoc<>-1 then
                scad:=scad||' and tip_doc_codigo='||codigotipodoc;
            end if;
            scad:=scad||' order by cc.com_fecha desc';
            OPEN C_COMCOMPROBANTES FOR scad;
            OPEN C_COMCOMPROBANTES1 FOR SELECT 'UNO' FROM DUAL;
    else
        if tipo='SOLO' then
          
            if numerocom is null then
              select max(com_numero)
              into lv_com_numero 
              from con_detalle_comprob_ofi
              where identificador = pn_identificador
              and codigo_sucursal= codigosucursal;
            else
                lv_com_numero:=numerocom;
            end if;  
        
                OPEN C_COMCOMPROBANTES FOR
                    select con_cabecera_comprobantes.*,(select us.usu_nombres||' '||us.usu_apellidos from sifv_usuarios_sistema us
                    where us.codigo_usuario=com_contabilizado) nomcontabilizado,
                    (select b.ban_descripcion from con_bancos b
                    where b.ban_codigo=con_cabecera_comprobantes.ban_codigo and b.per_codigo=codigoperiodo and
                           b.codigo_empresa=codigoempresa and b.codigo_sucursal=codigosucursal) nombanco,
                    (select td.tip_doc_retencion from con_tipodocumentos td
                     where td.tip_doc_codigo=con_cabecera_comprobantes.tip_doc_codigo and td.per_codigo=codigoperiodo and
                            td.codigo_empresa=codigoempresa and td.codigo_sucursal=codigosucursal and
                            td.codigo_agencia=codigoagencia and td.mon_codigo=codigomenada) retencion,
                     (select count(*) from con_cabecera_retenciones cr
                      where cr.per_codigo=codigoperiodo and cr.codigo_empresa=codigoempresa and
                             cr.codigo_sucursal=codigosucursal and cr.codigo_agencia=codigoagencia and
                             cr.mon_codigo=codigomenada and cr.com_numero=lv_com_numero) numretencion,
                    
                    nvl((select gasto_no_deducible
                    from CON_COMPROB_GASTOS_NO_DEDUCIBLES
                    where com_numero = con_cabecera_comprobantes.com_numero
                    and codigo_sucursal = con_cabecera_comprobantes.codigo_sucursal
                    and per_codigo = con_cabecera_comprobantes.per_codigo),'N') gasto_no_deducible
                           
                      from con_cabecera_comprobantes
                      where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and
                         codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=lv_com_numero;

                OPEN C_COMCOMPROBANTES1 FOR
                    select numero_linea, 
                          case when dc.com_reingreso=-1 then ''
                                 when dc.com_reingreso=0  then 'N'
                                 when dc.com_reingreso=1  then 'S' end r,
                            cast(dc.tip_cue_codigo as VARCHAR2(20)) codigotipocuenta,
                            (select tip_cue_descripcion
                            from con_tipo_cuentas
                            where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and
                                    codigo_sucursal=codigosucursal and tip_cue_codigo=dc.tip_cue_codigo) nombretipocuenta,
                            dc.cue_codigo numerocuentaplan,
                            (select cue_descripcion
                            from con_plan
                            where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and
                                    codigo_sucursal=codigosucursal and cue_codigo=dc.cue_codigo and
                                    tip_cue_codigo=dc.tip_cue_codigo) nombrecuentaplan,
                            dc.com_concepto concepto,dc.com_cre_deb dc,to_number(dc.com_valor) valor,
                            case when dc.com_compromiso=-1 then ''
                                when dc.com_compromiso=0 then 'N'
                                when dc.com_compromiso=1 then 'S' end c,
                            case when dc.com_deven_ga=-1 then ''
                                when dc.com_deven_ga=0 then 'N'
                                when dc.com_deven_ga=1 then 'S' end dg,
                            case when dc.com_deven_in=-1 then ''
                                when dc.com_deven_in=0 then 'N'
                                when dc.com_deven_in=1 then 'S' end di
                    from con_detalle_comprobantes dc
                    where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and
                            codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=lv_com_numero
                    order by dc.numero_linea,numerocuentaplan;
                    
                    
                OPEN C_COMCOMPROBOFI FOR
                   select numero_linea,
                         codigo_sucursal, 
                         (select descripcion 
                          from sifv_sucursales
                          where codigo_sucursal = co.codigo_sucursal) descripcion,
                          cue_codigo,
                          com_concepto cue_descripcion,
                          com_numero,
                          com_valor valor
                   from con_detalle_comprob_ofi co
                   where identificador = pn_identificador
                   order by numero_linea, codigo_sucursal;
        end if;
    end if;
    END;
        
    PROCEDURE lstretenciones (codigoperiodo IN numeric,
                                codigoempresa IN numeric,
                                codigosucursal IN numeric,
                                codigoagencia IN numeric,
                                codigomoneda IN numeric,
                                numerocomprobante IN varchar2,
                                numeroretencion IN varchar2,
                                C_RETENCION OUT ref_cursor,
                                C_RETENCION1 OUT ref_cursor)  IS
    BEGIN
        if numeroretencion is null or length(numeroretencion)=0 then
        OPEN C_RETENCION FOR
            select cr.ret_numero,SUBSTR(cr.ret_concepto,1,10) ret_concepto,cr.ret_fecha
            from con_cabecera_retenciones cr
            where cr.per_codigo=codigoperiodo and cr.codigo_empresa=codigoempresa and 
                    cr.codigo_sucursal=codigosucursal and cr.codigo_agencia=codigoagencia and 
                    cr.mon_codigo=codigomoneda 
                    and cr.com_numero=numerocomprobante
            order by cr.ret_fecha desc;  
        open C_RETENCION1 for select 'uno' from dual;
    else
        OPEN C_RETENCION FOR
            select *
            from con_cabecera_retenciones cr
            where cr.per_codigo=codigoperiodo and cr.codigo_empresa=codigoempresa and 
                    cr.codigo_sucursal=codigosucursal and cr.codigo_agencia=codigoagencia and 
                    cr.mon_codigo=codigomoneda and cr.com_numero=numerocomprobante and
                    cr.ret_numero=numeroretencion;   --cabio com_numero por   ret_factura       
        OPEN C_RETENCION1 FOR
            select dr.ret_tipo tipo,cast(dr.ret_clase as VARCHAR2(20)) clase,
                    (select '['||ret_clase||'] '||ret_descripcion from con_tipo_retenciones 
                        where ret_clase=dr.ret_clase and per_codigo=codigoperiodo and 
                                codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal) descripcion,
                    to_number(dr.ret_base) base,to_number(dr.ret_porcentaje) porcentaje,
                    round((dr.ret_base*dr.ret_porcentaje)/100,2) valor
            from con_detalle_retenciones dr
            where dr.per_codigo=codigoperiodo and dr.codigo_empresa=codigoempresa and 
                    dr.codigo_sucursal=codigosucursal and dr.codigo_agencia=codigoagencia and 
                    dr.mon_codigo=codigomoneda and dr.ret_numero=numeroretencion;        
    end if;
    END;     
    
    PROCEDURE devolver_valores_retencion (codigoperiodo in numeric,
                                            codigoempresa in numeric,
                                            codigosucursal in numeric,
                                            C_DEVOLVER OUT ref_cursor) is
   begin
       OPEN C_DEVOLVER FOR
        select td.tip_doc_parte_ini||lpad(cast(td.tip_doc_numero as VARCHAR2(20)),cast(td.tip_doc_cual as INTEGER),'0') numret,
            (select par_texto from con_parametros where par_modulo='RET' and per_codigo=codigoperiodo and 
                    codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and par_codigo='PAI') pais,
            (select par_texto from con_parametros where par_modulo='RET' and per_codigo=codigoperiodo and 
                    codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and par_codigo='PRO') provincia,
            (select par_texto from con_parametros where par_modulo='RET' and per_codigo=codigoperiodo and 
                    codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and par_codigo='CIU') ciudad,
            (select par_texto from con_parametros where par_modulo='RET' and per_codigo=codigoperiodo and 
                    codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and par_codigo='CAN') canton
        from con_tipodocumentos td
        where tip_doc_codigo=102;
   end;             
   
    PROCEDURE lsttiporetenciones1 (codigoperiodo IN numeric,
                                    codigoempresa IN numeric,
                                    codigosucursal IN numeric,
                                    tipo IN varchar2,
                                    codigotipo IN varchar2,
                                    C_TIPORETENCION OUT ref_cursor) IS
    BEGIN
        if tipo='TIPO' then
        OPEN C_TIPORETENCION FOR
            select ctr.ret_tipo from con_tipo_retenciones ctr
            where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal
            group by ctr.ret_tipo
            order by ctr.ret_tipo;
    else
        if tipo='CLASE' then
            OPEN C_TIPORETENCION FOR
                select ctr.*,'['||ctr.ret_clase||'] '||ctr.ret_descripcion descripcion from con_tipo_retenciones ctr
                where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal and
                        ret_tipo=codigotipo;
        end if;
    end if;
    END;

   PROCEDURE INGMODELERETENCION (numerocomp                       IN varchar2,
                                 pn_codigo_usuario                IN NUMBER, 
                                 codigomoneda                     IN numeric,
                                 razonsocialret                   IN varchar2,
                                 paisret                          IN varchar2,
                                 provinciaret                     IN varchar2,
                                 ciudadret                        IN varchar2,
                                 cantonret                        IN varchar2,
                                 calleret                         IN varchar2,
                                 ncasaret                         IN varchar2,
                                 identifret                       IN varchar2,
                                 facturaret                       IN varchar2,
                                 conceptoret                      IN varchar2,
                                 telefonoret                      IN varchar2,
                                 fecharet                         IN date,
                                 tiporucpasret                    IN numeric,
                                 tipofacliqnotret                 IN numeric,
                                 estadoret                        IN varchar2,
                                 codigoperiodo                    IN numeric,
                                 codigoempresa                    IN numeric,
                                 codigosucursal                   IN numeric,
                                 codigoagencia                    IN numeric,
                                 numeroret                        IN OUT varchar2,
                                 numautocompret                   IN varchar2,
                                 numretdocret                     IN varchar2,
                                 numautoret                       IN varchar2,
                                 ccomdocret                       IN varchar2, --codigo de compra
                                 tipo                             IN varchar2,
                                 mensaje                          OUT varchar2,
                                 pv_error                         OUT varchar2)
    IS
        snum1                    NUMERIC;
        spar                     VARCHAR2(5);
        logi                     NUMERIC;
        lv_num_comprob_conta     varchar2(20):=null;
        LV_PROV_CODIGO           varchar2(10):=null;
        LV_CODIGO_IDENTIFICA     VARCHAR2(2):=NULL;
        LN_tiporucpasret         NUMBER(1):=NULL;
        lv_establecimiento        varchar2(3);
        lv_puntoemision           varchar2(3);
        lv_secuencial             varchar2(9);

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
           
        --verifica que la compra no este contabilizada para poder grabar la retencion.
        begin
          select nvl(com_numero,'SIN CONTA'), PROV_CODIGO
          into lv_num_comprob_conta, LV_PROV_CODIGO
          from comp_cabecera_compras
          where ccom_documento=trim(ccomdocret) --ccomdocret es el codigo de compra
          and codigo_sucursal=codigosucursal
          and codigo_agencia=codigoagencia
          and codigo_empresa=codigoempresa;
        exception when others then
           pv_error:='No se puede encontrar la compra.. '||lv_num_comprob_conta;
           return;
        end;
        if lv_num_comprob_conta<>'SIN CONTA' then
           pv_error:='No se puede grabar retencion en compra que ya se encuentra contabilizada....';
           return;
        end if;

        --TOMA EL CODIGO DE IDENTIFICACION DEL PROVEEDOR PARA VERIFICAR SI ES CEDULA O RUC DEL PROVEEDOR
        BEGIN
            select CODIGO_IDENTIFICA
            into LV_CODIGO_IDENTIFICA
            from COMP_PROVEEDORES
            WHERE PROV_CODIGO=trim(LV_PROV_CODIGO)
            AND CODIGO_EMPRESA=codigoempresa;
        EXCEPTION WHEN OTHERS THEN
            pv_error:='No se econtro proveedor en tabla comp_proveedores ....';
            return;
        END;

        LN_tiporucpasret:=2; --PASAPORTE

        IF TRIM(LV_CODIGO_IDENTIFICA)='01' THEN --RUC
           LN_tiporucpasret:=1;
        END IF;

        IF TRIM(LV_CODIGO_IDENTIFICA)='02' THEN --CEDULA
           LN_tiporucpasret:=0;
        END IF;

        if tipo='GRABAR' then
            if length(trim(numretdocret))=15 then --Debe tener 15 caracteres el numero de retencion incluido estab, punto emite y secuencia
                if numeroret='NEW' then
                    select td.tip_doc_numero,tip_doc_parte_ini
                    into snum1,spar
                    from con_tipodocumentos td
                    where td.tip_doc_codigo=101 and td.per_codigo=codigoperiodo and
                    td.codigo_empresa=codigoempresa and td.codigo_sucursal=codigosucursal and
                    td.codigo_agencia=codigoagencia and td.mon_codigo=codigomoneda;

                    numeroret:=spar||lpad(snum1,9,'0');
                    --ACTUALIZA SECUENCIA DE RETENCION
                    update con_tipodocumentos set tip_doc_numero=snum1+1
                    where tip_doc_codigo=101 and per_codigo=codigoperiodo and
                          codigo_empresa=codigoempresa and codigo_sucursal=codigosucursal
                          and codigo_agencia=codigoagencia and mon_codigo=codigomoneda;
                    begin

                    --ACTUALIZA SECUENCIA DE DOCUMENTOS DE AUTORIZACION ELECTRONICA
                    lv_establecimiento:=substr(numretdocret,1,3);
                    lv_puntoemision:=substr(numretdocret,4,3);
                    lv_secuencial:=substr(numretdocret,7,9);

                    -- COMENTADO PARA QUE NO GENERE LA SECUENCIA DESDE CONTABILIZACION DE COMPRAS --
                    --actualizo la secuncia del numero de retencion
                    /*update comp_documentos_autorizacion
                    set SECUENCIA =secuencia+1
                    WHERE CODIGO_EMPRESA=1
                    AND CODIGO_SUCURSAL=codigosucursal --normalmente en la 18
                    AND TIPO_DOCUMENTO='R';*/


                    insert into con_cabecera_retenciones(com_numero,mon_codigo,ret_razsoc,ret_pais,ret_provincia,
                                                    ret_ciudad,ret_canton,ret_calle,ret_ncasa,ret_identif,ret_factura,
                                                    ret_concepto,ret_telefono,ret_iliquido,ret_iess,ret_fecha,
                                                    ret_tipcirucpas,ret_tipfacliqnot,ret_estado,per_codigo,codigo_empresa,
                                                    codigo_agencia,codigo_sucursal,ret_numero,num_autorizacion_comp,
                                                    numero_retencion_documento,num_autorizacion_retencion,ccom_documento)
                                                values(numerocomp,codigomoneda,razonsocialret,paisret,provinciaret,
                                                    ciudadret,cantonret,calleret,ncasaret,identifret,facturaret,
                                                    conceptoret,telefonoret,0,0,fecharet,
                                                    LN_tiporucpasret,tipofacliqnotret,estadoret,codigoperiodo,codigoempresa,
                                                    codigoagencia,codigosucursal,numeroret,numautocompret,
                                                    numretdocret,numautoret,ccomdocret);
                    mensaje:='Se Ingreso Correctamente la Retencion';

                  exception when others  then
                    pv_error:='No se pudo insertar cabecera de Retencion..' || numeroret || ' ' || sqlerrm;
                    return;
                  end;
                else
                    delete from con_detalle_retenciones
                    where ret_numero=numeroret and mon_codigo=codigomoneda and per_codigo=codigoperiodo and
                            codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and
                            codigo_sucursal=codigosucursal and ret_numero=numeroret;
                    update con_cabecera_retenciones set ret_razsoc=razonsocialret,ret_pais=paisret,
                                            ret_provincia=provinciaret,ret_ciudad=ciudadret,ret_canton=cantonret,
                                            ret_calle=calleret,ret_ncasa=ncasaret,ret_identif=identifret,
                                            ret_factura=facturaret,ret_concepto=conceptoret,ret_telefono=telefonoret,
                                            ret_iliquido=0,ret_iess=0,ret_fecha=fecharet,ret_tipcirucpas=LN_tiporucpasret,
                                            ret_tipfacliqnot=tipofacliqnotret,ret_estado=estadoret,
                                            num_autorizacion_comp=numautocompret,numero_retencion_documento=numretdocret,
                                            num_autorizacion_retencion=numautoret,ccom_documento=ccomdocret
                    where com_numero=numerocomp and mon_codigo=codigomoneda and per_codigo=codigoperiodo and
                            codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and
                            codigo_sucursal=codigosucursal and ret_numero=numeroret;
                            
                    mensaje:='Se Actualizo Correctamente la Retencion';
                end if;
            else
                pv_error:='El largo del Documento Retencion no es de 15 caracteres ejem. (002001000000001) el largo actual es: ' ||length(trim(numretdocret));
                return;
            end if;
        else
            --elimina primero del detalle de la retencion.
            begin 
                delete from con_detalle_retenciones
                where ret_numero=numeroret
                and codigo_sucursal=codigosucursal;
            exception when others then 
                pv_error:='-PK_CONTABILIDAD.INGMODELERETENCION- Error al tratar de eliminar el detalle de la retencion..' || sqlerrm;
                return;
            end;          
            
            --elimina la cabecera de la retencion    
            begin 
                delete from con_cabecera_retenciones 
                where ccom_documento=trim(ccomdocret)
                and ret_numero=numeroret
                and codigo_sucursal=codigosucursal;
            exception when others then 
                pv_error:='-PK_CONTABILIDAD.INGMODELERETENCION- Error al tratar de eliminar la cabecera de la retencion..' || sqlerrm;
                return;
            end;           

            mensaje:='Se Anulo Correctamente la Retencion';
        end if;
    EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='Error Cabecera Ret.: '|| SQLERRM;
    END INGMODELERETENCION;
    
    -----------------
                                        
    PROCEDURE INGDETALLERETENCION(numeroret       IN varchar2,
                                 codigomoneda     IN NUMERIC,
                                 tiporet          IN VARCHAR2,
                                 claseret         IN VARCHAR2,
                                 baseret          IN NUMERIC,
                                 porcentajeret    IN NUMERIC,
                                 codigoperiodo    IN NUMERIC,
                                 codigoempresa    IN NUMERIC,
                                 codigoagencia    IN NUMERIC,
                                 codigosucursal   IN NUMERIC,
                                 pv_error         out varchar2) 
   IS
       ln_existe_reten     number:=0;
       lv_cuenta_contable  varchar2(30):=null;
   BEGIN
            
            select nvl(count(*),0)
            into 
            ln_existe_reten
            from con_cabecera_retenciones
            where ret_numero=numeroret
            and per_codigo=codigoperiodo
            and codigo_sucursal=codigosucursal
            and codigo_empresa=codigoempresa
            and codigo_agencia=codigoagencia;
            
            if ln_existe_reten>0 then
                -- toma la cuenta contable segun el tipo de retencion.
                begin
                    select max(CUENTA_CONTABLE_CREDITO)
                    into lv_cuenta_contable
                    from con_tipo_retenciones
                    where 
                    RET_CLASE=claseret
                    and RET_TIPO=tiporet
                    and PER_CODIGO=codigoperiodo
                    and CODIGO_SUCURSAL=codigosucursal
                    and CODIGO_EMPRESA=codigoempresa;
                exception when others then
                    pv_error:=sqlerrm || 'Error en PK_CONTABILIDAD.INGDETALLERETENCION .. No existe tipo retencion clase: '||claseret || ' Tipo: ' || tiporet || ' Suc: '||codigosucursal;
                    return;
                end;
                
                insert into con_detalle_retenciones(ret_numero,mon_codigo,ret_tipo,ret_clase,ret_base,ret_porcentaje,
                                                                    per_codigo,codigo_empresa,codigo_agencia,codigo_sucursal,cue_codigo)
                                                    values(numeroret,codigomoneda,tiporet,claseret,baseret,porcentajeret,
                                                                    codigoperiodo,codigoempresa,codigoagencia,codigosucursal,lv_cuenta_contable);
            else
                pv_error:='No existe Cabecera de Retencion Numero: ' || numeroret;
                return;
            end if;                                                                
    EXCEPTION WHEN OTHERS THEN
        PV_ERROR:='Error Detalle Ret.: '|| SQLERRM;
   END INGDETALLERETENCION;                                 

             
    PROCEDURE printperempsucageuser (codigoperiodo IN numeric,
                                    codigoempresa numeric,
                                    codigosucursal numeric,
                                    codigoagencia numeric,
                                    codigousuario numeric,
                                    C_PRINT OUT ref_cursor) IS
    BEGIN
        OPEN C_PRINT FOR
        select e.nombre empresa,s.descripcion sucursal,a.descripcion agencia,
                (select us.usu_nombres||' '||us.usu_apellidos 
                from sifv_usuarios_sistema us 
                where us.codigo_usuario=codigousuario) usuario,
                (select p.per_descripcion
                from con_periodos p 
                where p.per_codigo=codigoperiodo and p.codigo_empresa=codigoempresa and 
                        p.codigo_sucursal=codigosucursal) periodo
        from sifv_empresas e,sifv_sucursales s,sifv_agencias a
        where s.codigo_empresa=e.codigo_empresa and a.codigo_empresa=e.codigo_empresa and 
                a.codigo_sucursal=s.codigo_sucursal and
                e.codigo_empresa=codigoempresa and s.codigo_sucursal=codigosucursal and a.codigo_agencia=codigoagencia;
    END;                                       

                                       

    PROCEDURE lstcomprobantesprocesos (tipo IN varchar2,
                                        numeroinicio IN varchar2,
                                        numerofinal IN varchar2,
                                        fechainicio IN date,
                                        fechafinal IN date,
                                        codigoperiodo IN numeric,
                                        codigoempresa IN numeric,
                                        codigosucursal IN numeric,
                                        codigoagencia IN numeric,
                                        codigomenada IN numeric,
                                        codigotipodoc IN numeric,
                                        C_PROCESOS OUT ref_cursor) IS
     scad varchar2(5000);                                        
    BEGIN
    if tipo='NUMERO' or tipo ='FECHA' then
        scad:='          select (select tip_doc_descripcion 
                        from con_tipodocumentos 
                        where tip_doc_codigo=cc.tip_doc_codigo and per_codigo='||codigoperiodo||' and 
                                codigo_empresa='||codigoempresa||' and codigo_sucursal='||codigosucursal||' and 
                                codigo_agencia='||codigoagencia||' and mon_codigo='||codigomenada||') documento,
                                cc.com_numero,cc.com_fecha,case when cc.com_estado=''M'' then ''MAYORIZADO''
                                                                when cc.com_estado=''P'' then ''PENDIENTE'' 
                                                                when cc.com_estado=''I'' then ''INCOMPLETO'' 
                                                                when cc.com_estado=''A'' then ''ANULADO'' 
                                                                end com_estado,
                    SUBSTR(cc.com_concepto,1,10) com_concepto,SUBSTR(cc.com_fuente,1,10) com_fuente,
                    ''1'' selecionado,'''' mensaje,
                    (select sum(com_valor)
                    from con_detalle_comprobantes
                    where per_codigo='||codigoperiodo||' and codigo_empresa='||codigoempresa||' and codigo_agencia='||codigoagencia||' and 
                            codigo_sucursal='||codigosucursal||' and mon_codigo='||codigomenada||' and com_numero=cc.com_numero and 
                            com_cre_deb=''D'') d,
                    (select sum(com_valor)
                    from con_detalle_comprobantes
                    where per_codigo='||codigoperiodo||' and codigo_empresa='||codigoempresa||' and codigo_agencia='||codigoagencia||' and 
                            codigo_sucursal='||codigosucursal||' and mon_codigo='||codigomenada||' and com_numero=cc.com_numero and 
                            com_cre_deb=''C'') c
                from con_cabecera_comprobantes cc
                where per_codigo='||codigoperiodo||' and codigo_empresa='||codigoempresa||' and 
                        codigo_agencia='||codigoagencia||' and codigo_sucursal='||codigosucursal||' and 
                        mon_codigo='||codigomenada;
             if tipo='NUMERO' then
                 scad:=scad||' and cast(SUBSTR(com_numero,3,length(com_numero)-2) as NUMERIC) BETWEEN cast('||numeroinicio||' as NUMERIC) and cast('||numerofinal||' as NUMERIC)';
             end if;
             if tipo ='FECHA' then
                 scad:=scad||' and cc.com_fecha BETWEEN '''||fechainicio||''' and '''||fechafinal||'''';
             end if;
            if codigotipodoc<>-1 then
                scad:=scad||' and tip_doc_codigo='||codigotipodoc;
            end if;
            OPEN C_PROCESOS FOR scad;
      END IF;                      
    END;                                       
   
    PROCEDURE actestadocomprobantes (codigoperiodo IN numeric,
                                        codigoempresa IN numeric,
                                        codigosucursal IN numeric,
                                        codigoagencia IN numeric,
                                        codigomenada IN numeric,
                                        codigousuario in numeric,
                                        numerocom IN varchar2,
                                        tipo IN varchar2,
                                        mensaje OUT varchar2,
                                        estado OUT varchar2,
                                        PV_ERROR   OUT VARCHAR2) 
    IS
    smen VARCHAR2(20);
    sval NUMERIC(10,3);
    a NUMERIC;
    b NUMERIC;
    c NUMERIC;
    d NUMERIC;   
    lv_fecha_cierre      varchar2(10):=null;      
    ld_fecha_comprobante date:=null;                               
    BEGIN
       --Valida permisos
       p_valida_permisos_opciones(codigousuario, --pn_codigo_usuario
                                  'Q_3CFRMPROCOM', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos

        --validamos el cierre de mes mod. el 3/08/2022
       begin 
           SELECT p.par_texto dia
           into lv_fecha_cierre
           FROM CON_PARAMETROS p 
           WHERE p.PER_CODIGO=codigoperiodo 
           and p.codigo_empresa=codigoempresa 
           AND p.CODIGO_SUCURSAL=codigosucursal 
           AND p.PAR_MODULO='CIERRE' 
           AND p.PAR_CODIGO='CM';

           select com_fecha
           into ld_fecha_comprobante
           from con_cabecera_comprobantes
           where per_codigo=codigoperiodo 
           and codigo_empresa=codigoempresa 
           and codigo_agencia=codigoagencia 
           and codigo_sucursal=codigosucursal 
           and mon_codigo=codigomenada 
           and com_numero=numerocom;

           if trunc(ld_fecha_comprobante)<=to_date(lv_fecha_cierre,'dd/mm/yyyy') then
                pv_error:='No se pueden ingresar comprobantes con fecha anterior o igual a la fecha de cierre... ' || lv_fecha_cierre;
                return;
           end if;               
       exception when others then
            null;
       end;         
       --fin validacion cierre de mes

      if tipo='M' then
          select com_estado into smen from con_cabecera_comprobantes
          where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and 
                  codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=numerocom;
          if smen='P' then
              select (select sum(com_valor)
                    from con_detalle_comprobantes cc
                    where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and 
                          codigo_agencia=codigoagencia and codigo_sucursal=codigosucursal and 
                          mon_codigo=codigomenada and com_numero=numerocom and com_cre_deb='D')
                    -
                    (select sum(com_valor)
                    from con_detalle_comprobantes cc
                    where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and 
                          codigo_agencia=codigoagencia and codigo_sucursal=codigosucursal and 
                          mon_codigo=codigomenada and com_numero=numerocom and com_cre_deb='C')
              into sval FROM DUAL;
              if sval is null or sval<> 0 then
                  mensaje:='No se puede Mayorizar el Comprobante';
                  estado:='F';
              else
                  update con_cabecera_comprobantes set com_estado='M',com_revisado=codigousuario
                  where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and 
                          codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=numerocom;
                  mensaje:='Proceso Concluido Satisfactoriamente';
                  estado:='T';
              end if;
          else
              mensaje:='No Se Mayorizo el Comprobante esta ' || case when smen='A' then 'Anulado' when smen='M' then 'Mayorizado' when smen='I' then 'Incompleto' end;        
              estado:='F';
          end if;
      else
          if tipo='P' then
              select com_estado into smen from con_cabecera_comprobantes
              where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and 
                      codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=numerocom;
              if smen='M' then
                      update con_cabecera_comprobantes set com_estado='P',com_revisado=codigousuario
                      where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and 
                              codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=numerocom;
                      mensaje:='Proceso Concluido Satisfactoriamente';
                      estado:='T';
              else
                  mensaje:='No Se puso Pendiente el Comprobante esta ' || case when smen='A' then 'Anulado' when smen='P' then 'Pendiente' when smen='I' then 'Incompleto' end;        
                  estado:='F';
              end if;
          else
              if tipo='A' then
                  select com_estado into smen from con_cabecera_comprobantes
                  where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and 
                          codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=numerocom;
                  if smen='P' or smen='I' then
                      update con_cabecera_comprobantes set com_estado='A',com_revisado=codigousuario
                      where per_codigo=codigoperiodo and codigo_empresa=codigoempresa and codigo_agencia=codigoagencia and 
                              codigo_sucursal=codigosucursal and mon_codigo=codigomenada and com_numero=numerocom;
                      mensaje:='Proceso Concluido Satisfactoriamente';
                      estado:='T';
                  else
                      mensaje:='No se Puede Anular el Comprobante por que ya esta Mayorizado';
                      estado:='F';
                  end if;          
              end if;
          end if;
      end if;

    EXCEPTION WHEN OTHERS THEN 
       pv_error:='ERROR: ' || SQLERRM;   
    END;                                           
   
   
PROCEDURE P_GENERA_BALANCE( Pv_mes  in varchar2,
                            Pv_Cuenta_Inicial IN VARCHAR2,
                            Pv_Cuenta_Final IN VARCHAR2,
                            Pv_FechaInicial IN VARCHAR2,
                            Pv_FechaFinal IN VARCHAR2,
                            Pn_Nivel in NUMBER, --nivel
                            Pn_Periodo IN NUMBER, --periodo
                            Pv_Empresa IN VARCHAR2, --empresa
                            Pv_CodigoSucursal IN VARCHAR2, --codigo sucursal mandar null si es consolidado
                            Pn_Usuario IN NUMBER, --usuario
                            Pv_maquina IN VARCHAR2, --equipo
                            Pb_Considera_Comp_Cierre in number,  -- si es true considera el comprobante de cierre, false no considera cierre
                            Pv_BGoER in VARCHAR2,
                            Pv_Grupo_Mov IN varchar2,
                            Pv_Ceros IN varchar2,
                            numeronivel out number,
                            C_BALANCE out ref_cursor)

IS
  NSACT VARCHAR2(50);
  NSPAS VARCHAR2(50);
  NSPAT VARCHAR2(50);
  NSING VARCHAR2(50);
  NSGAS VARCHAR2(50);
  NIACT VARCHAR2(50);
  NIPAS VARCHAR2(50);
  NIPAT VARCHAR2(50);
  NIING VARCHAR2(50);
  NIGAS VARCHAR2(50);

  Lv_NombreTabla VARCHAR2(50);
  ORDEN VARCHAR2(4000);
  NIVEL integer:=1;
  c_sqlstm integer;
  Ok       integer;
  PV_CODIGO_ERROR         VARCHAR2(100);
--  lv_condicion VARCHAR2(100);
BEGIN
--PROCDEMIENTO TERMINADO EL 6 DE ABRIL DEL 2013 OJO... REVISAR QUE SALGA CORRECTO LOS DATOS
--OJO CREAR LOS PRIVILEGIOS PARA CREAR TABLAS
--grant create table to SANTANITA
--RECUPERO LOS PARAMETROS CORRESPONDIENTES A LOS NIVELES SUPERIORES E INFERIORES

  delete from balance_compara where codigo_usuario=Pn_Usuario;
  
  select par_texto into NSACT
  FROM con_parametros
  WHERE par_codigo='NSACT' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  select par_texto into NIACT
  FROM con_parametros
  WHERE par_codigo='NIACT' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  select par_texto into NSPAS
  FROM con_parametros
  WHERE par_codigo='NSPAS' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  select par_texto into NIPAS
  FROM con_parametros
  WHERE par_codigo='NIPAS' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  select par_texto into NSPAT
  FROM con_parametros
  WHERE par_codigo='NSPAT' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  select par_texto into NIPAT
  FROM con_parametros
  WHERE par_codigo='NIPAT' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  select par_texto into NSING
  FROM con_parametros
  WHERE par_codigo='NSING' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  select par_texto into NIING
  FROM con_parametros
  WHERE par_codigo='NIING' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  select par_texto into NSGAS
  FROM con_parametros
  WHERE par_codigo='NSGAS' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  select par_texto into NIGAS
  FROM con_parametros
  WHERE par_codigo='NIGAS' AND par_modulo='BGE'
  AND per_codigo=Pn_Periodo
  AND CODIGO_SUCURSAL= NVL(Pv_CodigoSucursal,0)
  AND codigo_empresa=NVL(Pv_Empresa,1);

  Lv_NombreTabla:='CON_TMPBAL_' || Pv_Empresa  || '_' || Pv_CodigoSucursal || '_'||Pn_Usuario;
  --Elimino las tabla temporal
  orden := 'DROP TABLE ' || Lv_NombreTabla ;
  BEGIN
    c_sqlstm := dbms_sql.open_cursor;
    dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
    Ok := dbms_sql.execute ( c_sqlstm );
  exception when others then
    Ok:=0;
  END;
/*
  if  Pb_Considera_Comp_Cierre = false then

    lv_condicion:=  ' and C.com_numero not in (SELECT com_numero FROM CON_COMP_EXENTOS_BALANCE where per_codigo =' ||  Pn_Periodo  ||')';
  end if;
*/

  IF Pv_BGoER='BG' THEN
    ORDEN:='CREATE TABLE ' || Lv_NombreTabla || ' AS  SELECT ' ||
      ' CASE WHEN D.cue_codigo>=' || CHR(39) || NSACT || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIACT || CHR(39) ||' THEN 1 ' ||
      '      WHEN D.cue_codigo>=' || CHR(39) || NSPAS || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIPAS || CHR(39) ||' THEN 2 ' ||
      '      WHEN D.cue_codigo>=' || CHR(39) || NSPAT || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIPAT || CHR(39) ||' THEN 3 ' ||
      '      WHEN D.cue_codigo>=' || CHR(39) || NSING || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIING || CHR(39) ||' THEN 4 ' ||
      '      WHEN D.cue_codigo>=' || CHR(39) || NSGAS || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIGAS || CHR(39) ||' THEN 5 ' ||
      '      ELSE 9 ' ||
      ' END tipo,' ||
      ' D.cue_codigo codigo,' ||
      ' CASE WHEN D.com_cre_deb='|| CHR(39) || 'D' || CHR(39) ||' THEN D.com_valor ELSE 0 END debito,' ||
      ' CASE WHEN D.com_cre_deb='|| CHR(39) || 'C' || CHR(39) ||' THEN D.com_valor ELSE 0 END credito' ||
      ' From con_cabecera_comprobantes C,con_detalle_comprobantes D ' ||
      ' Where D.cue_codigo>=' || CHR(39) || Pv_Cuenta_Inicial || CHR(39) ||
      ' AND D.cue_codigo<=' || CHR(39) || Pv_Cuenta_Final || CHR(39) ||
      ' AND D.tip_cue_codigo=3' ||
      ' AND C.com_estado=' || CHR(39) || 'M' || CHR(39) ||
      --' AND trunc(C.com_fecha) >= TO_DATE('|| CHR(39) || Pv_FechaInicial || CHR(39) || ',' || CHR(39) || 'DD-MM-YYYY' || CHR(39) || ') ' ||

      ' AND trunc(C.com_fecha) <= TO_DATE('|| CHR(39) || Pv_FechaFinal || CHR(39) || ',' || CHR(39) || 'DD-MM-YYYY' || CHR(39) || ') ' ||
      ' AND D.per_codigo=' ||  Pn_Periodo  ||
      ' AND D.CODIGO_SUCURSAL=' || NVL(Pv_CodigoSucursal,'D.CODIGO_SUCURSAL') ||
      ' AND D.codigo_empresa=' || NVL(Pv_Empresa,'D.codigo_empresa') ||
      ' AND C.com_numero=D.com_numero ' ||
      ' AND C.per_codigo=D.per_codigo ' ||
      ' AND C.codigo_sucursal=D.codigo_sucursal ' ||
      ' AND C.codigo_agencia=D.codigo_agencia ' ||
      ' AND C.codigo_empresa=D.codigo_empresa ';



  else
    ORDEN:='CREATE TABLE ' || Lv_NombreTabla || ' AS  SELECT ' ||
      ' CASE WHEN D.cue_codigo>=' || CHR(39) || NSACT || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIACT || CHR(39) ||' THEN 1 ' ||
      '      WHEN D.cue_codigo>=' || CHR(39) || NSPAS || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIPAS || CHR(39) ||' THEN 2 ' ||
      '      WHEN D.cue_codigo>=' || CHR(39) || NSPAT || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIPAT || CHR(39) ||' THEN 3 ' ||
      '      WHEN D.cue_codigo>=' || CHR(39) || NSING || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIING || CHR(39) ||' THEN 4 ' ||
      '      WHEN D.cue_codigo>=' || CHR(39) || NSGAS || CHR(39) || ' AND D.cue_codigo<=' || CHR(39) || NIGAS || CHR(39) ||' THEN 5 ' ||
      '      ELSE 9 ' ||
      ' END tipo,' ||
      ' D.cue_codigo codigo,' ||
      ' CASE WHEN D.com_cre_deb='|| CHR(39) || 'D' || CHR(39) ||' THEN D.com_valor ELSE 0 END debito,' ||
      ' CASE WHEN D.com_cre_deb='|| CHR(39) || 'C' || CHR(39) ||' THEN D.com_valor ELSE 0 END credito' ||
      ' From con_cabecera_comprobantes C,con_detalle_comprobantes D ' ||
      ' Where D.cue_codigo>=' || CHR(39) || Pv_Cuenta_Inicial || CHR(39) ||
      ' AND D.cue_codigo<=' || CHR(39) || Pv_Cuenta_Final || CHR(39) ||
      ' AND D.tip_cue_codigo=3' ||
      ' AND C.com_estado=' || CHR(39) || 'M' || CHR(39) ||
      ' AND trunc(C.com_fecha) >= TO_DATE('|| CHR(39) || Pv_FechaInicial || CHR(39) || ',' || CHR(39) || 'DD-MM-YYYY' || CHR(39) || ') ' ||
      ' AND trunc(C.com_fecha) <= TO_DATE('|| CHR(39) || Pv_FechaFinal || CHR(39) || ',' || CHR(39) || 'DD-MM-YYYY' || CHR(39) || ') ' ||
      ' AND D.per_codigo=' ||  Pn_Periodo  ||
      ' AND D.CODIGO_SUCURSAL=' || NVL(Pv_CodigoSucursal,'D.CODIGO_SUCURSAL') ||
      ' AND D.codigo_empresa=' || NVL(Pv_Empresa,'D.codigo_empresa') ||
      ' AND C.com_numero=D.com_numero ' ||
      ' AND C.per_codigo=D.per_codigo ' ||
      ' AND C.codigo_sucursal=D.codigo_sucursal ' ||
      ' AND C.codigo_agencia=D.codigo_agencia ' ||
      ' AND C.codigo_empresa=D.codigo_empresa ';

  end if;


  If   Pb_Considera_Comp_Cierre = 0 then
      --ORDEN:=orden || ' and C.com_numero not in (SELECT com_numero FROM CON_COMP_EXENTOS_BALANCE where per_codigo =' ||  Pn_Periodo  ||')';
      IF Pv_CodigoSucursal is null then 
         ORDEN:=orden || ' and C.CODIGO_SUCURSAL||C.com_numero not in (SELECT CODIGO_SUCURSAL||com_numero FROM CON_COMP_EXENTOS_BALANCE where per_codigo =' ||  Pn_Periodo  ||')';
      else
          ORDEN:=orden || ' and C.com_numero not in 
          (SELECT com_numero FROM CON_COMP_EXENTOS_BALANCE where CODIGO_SUCURSAL= ' ||  Pv_CodigoSucursal  || ' AND per_codigo =' ||  Pn_Periodo  ||')';
      end if;    
--      (SELECT com_numero FROM CON_COMP_EXENTOS_BALANCE where CODIGO_SUCURSAL=NVL(Pv_CodigoSucursal,CODIGO_SUCURSAL) AND per_codigo =' ||  Pn_Periodo  ||')';

  end if;


  if 0<80 then
    ORDEN:=orden || ' AND C.codigo_sucursal<80 ';
  end if;


  if Pv_CodigoSucursal is null then --si codigo_sucursal es null significa que es consolidado
      ORDEN:=orden || ' AND substr(D.cue_codigo,1,4) not in (''1908'',''2908'') ';
      ORDEN:=orden || ' AND TRIM(D.cue_codigo) not in (''41059090'',''51909005'',''16040505'',''25019090'') ';
  end if;
    
    /*INSERT INTO CONSULTA VALUES (ORDEN);
    COMMIT;*/
    
    c_sqlstm := dbms_sql.open_cursor;
    dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
    Ok := dbms_sql.execute ( c_sqlstm );

    ORDEN := 'DELETE FROM CON_BALGEN ' ||
      ' WHERE ID ='|| CHR(39) || Pv_maquina || CHR(39) ;
    c_sqlstm := dbms_sql.open_cursor;
    dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
    Ok := dbms_sql.execute ( c_sqlstm );

    if Pn_Nivel=0 then

      ORDEN:= 'INSERT INTO CON_BALGEN ' ||
        ' SELECT  1 as nivel,' ||
        'tipo, codigo AS codigom,' ||
        'sum(debito) AS debitom,' ||
        'sum(credito) AS creditom,' ||
         CHR(39) || Pv_maquina || CHR(39) || ' ID ' ||
        ' From ' || Lv_NombreTabla  ||
        ' Group by tipo,codigo';
        c_sqlstm := dbms_sql.open_cursor;
        dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
        Ok := dbms_sql.execute ( c_sqlstm );
    else
      for c in (
        select par_valor from con_parametros
        where par_modulo='PLA3'
        and substr(par_codigo,1,2)='NI'
        and per_codigo=Pn_Periodo
        and CODIGO_SUCURSAL=NVL(Pv_CodigoSucursal,0)
        and codigo_empresa=Pv_Empresa
        order by par_valor
      )loop
        If c.par_valor <= Pn_Nivel Then
          ORDEN:= 'INSERT INTO CON_BALGEN ' ||
          ' SELECT  '|| NIVEL ||' nivel,' ||
          'tipo, substr(codigo,1,'|| c.par_valor ||') codigom,' ||
          'sum(debito) AS debitom,' ||
          'sum(credito) AS creditom,' ||
           CHR(39) || Pv_maquina || CHR(39) || ' ID ' ||
          ' From ' || Lv_NombreTabla  ||
          ' Where Length(RTrim(codigo)) >=' || c.par_valor ||
          ' Group by tipo,substr(codigo,1,'|| c.par_valor ||')';

          c_sqlstm := dbms_sql.open_cursor;
          dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
          Ok := dbms_sql.execute ( c_sqlstm );
          NIVEL:=NIVEL + 1;
        end if;
      end loop;
    end if;
    c_sqlstm := dbms_sql.open_cursor;
    dbms_sql.parse ( c_sqlstm, 'commit', 1 );
    Ok := dbms_sql.execute ( c_sqlstm );

    COMMIT;

    IF Pv_BGoER='BG' THEN
        --- inserta datos en tabla compara
        INSERT INTO BALANCE_COMPARA
        SELECT PV_MES,'' AS NIVEL ,'99' AS tipo,'9999999999'||TIPO  CODIGOM,
        case when tipo=1 then 'TOTAL ACTIVOS'
        when tipo=2 then 'TOTAL PASIVOS'
        when tipo=3 then 'TOTAL PATRIMONIO'
        when tipo=4 then 'TOTAL INGRESOS'
        when tipo=5 then 'TOTAL GASTOS' ELSE ' ' END AS CUE_DESCRIPCION,
        sum(debitom - creditom) As Valor,0,Pn_Usuario
        From CON_BALGEN WHERE ID=Pv_maquina AND nivel=1 AND (TIPO=1 OR TIPO=2 OR TIPO=3) GROUP BY tipo;
        COMMIT;

        ---'inserta resultado operativo
        INSERT INTO BALANCE_COMPARA
            SELECT  NVL(MAX(MES),'00'), '' AS NIVEL,'' AS TIPO,'999999999999' AS CODIGOM,
            'RESULTADO OPERATIVO' AS CUE_DESCRIPCION,NVL(ROUND(SUM(VALOR),2),0) AS VALOR,0,Pn_Usuario
            FROM (
                SELECT PV_MES MES,'' NIVEL ,'99' tipo,'9999999999'||TIPO CODIGOM,
                case when tipo=1 then 'TOTAL ACTIVOS'
                when tipo=2 then 'TOTAL PASIVOS'
                when tipo=3 then 'TOTAL PATRIMONIO'
                when tipo=4 then 'TOTAL INGRESOS'
                when tipo=5 then 'TOTAL GASTOS' ELSE ' ' END AS CUE_DESCRIPCION,
                sum(debitom - creditom) As Valor
                From CON_BALGEN WHERE ID=Pv_maquina AND nivel=1
                AND (TIPO=4 OR TIPO=5)
                GROUP BY tipo
            ) RESULTADO;
        COMMIT;

        ---
        --IF SALDO=0
        insert into balance_compara
            SELECT PV_MES MES,NIVEL ,tipo,CODIGOM,
                   CUE_DESCRIPCION,
            ROUND(debitom - creditom,2) As saldo,con_plan.cue_grup_mov,Pn_Usuario
            From CON_PLAN, CON_BALGEN
            WHERE ID=Pv_maquina AND con_plan.cue_codigo=CON_BALGEN.CODIGOM
            AND con_plan.tip_cue_codigo=3
            AND con_plan.per_codigo=Pn_Periodo
            AND CON_PLAN.CODIGO_SUCURSAL=0
            AND (TIPO<=3 OR TIPO=9)
            AND NIVEL<=Pn_Nivel
            ORDER BY  tipo,codigom;
    ELSE
        --BALANCE DE RESULTADOS
        --- inserta datos en tabla compara
        INSERT INTO BALANCE_COMPARA
        SELECT PV_MES,'' AS NIVEL ,'99' AS tipo,'9999999999'||TIPO  CODIGOM,
        case
        when tipo=4 then 'TOTAL INGRESOS'
        when tipo=5 then 'TOTAL GASTOS' ELSE ' ' END AS CUE_DESCRIPCION,
        sum(debitom - creditom) As Valor,0,Pn_Usuario
        From CON_BALGEN WHERE (TIPO=4 OR TIPO=5) AND ID=Pv_maquina AND nivel=1 GROUP BY tipo;
        COMMIT;

        ---'inserta resultado operativo
        INSERT INTO BALANCE_COMPARA
            SELECT  NVL(MAX(MES),'00'), '' AS NIVEL,'' AS TIPO,'999999999999' AS CODIGOM,
            'RESULTADO OPERATIVO' AS CUE_DESCRIPCION,NVL(ROUND(SUM(VALOR),2),0) AS VALOR,0,Pn_Usuario
            FROM (
                SELECT PV_MES MES,'' NIVEL ,'99' tipo,'9999999999'||TIPO CODIGOM,
                case when tipo=1 then 'TOTAL ACTIVOS'
                when tipo=2 then 'TOTAL PASIVOS'
                when tipo=3 then 'TOTAL PATRIMONIO'
                when tipo=4 then 'TOTAL INGRESOS'
                when tipo=5 then 'TOTAL GASTOS' ELSE ' ' END AS CUE_DESCRIPCION,
                sum(debitom - creditom) As Valor
                From CON_BALGEN WHERE ID=Pv_maquina AND nivel=1
                AND (TIPO=4 OR TIPO=5)
                GROUP BY tipo
            ) RESULTADO;
        COMMIT;
        ---
        --IF SALDO=0
        insert into balance_compara
            SELECT PV_MES MES,NIVEL ,tipo,CODIGOM,
                   CUE_DESCRIPCION,
            ROUND(debitom - creditom,2) As saldo,con_plan.cue_grup_mov,Pn_Usuario
            From CON_PLAN, CON_BALGEN
            WHERE ID=Pv_maquina AND con_plan.cue_codigo=CON_BALGEN.CODIGOM
            AND con_plan.tip_cue_codigo=3
            AND con_plan.per_codigo=Pn_Periodo
            AND CON_PLAN.CODIGO_SUCURSAL=0
            AND (TIPO=4 OR TIPO=5)
            AND NIVEL<=Pn_Nivel
            ORDER BY  tipo,codigom;

    END IF; --BG O RESULTADOS
    commit;

    update  balance_compara set saldo=saldo*-1 where (codigom ='99999999992' or codigom ='99999999993') AND CODIGO_USUARIO=Pn_Usuario;
    
    IF Pv_Grupo_Mov='G' THEN 
       IF Pv_Ceros='S' then
            OPEN C_BALANCE FOR
                 select * from (
                      select distinct CUE_CODIGO CODIGO_CUENTA,CUE_DESCRIPCION DESCRIPCION,CUE_GRUP_MOV,
                      null TOTAL,null  TIPO,null NIVEL
                      FROM CON_PLAN WHERE PER_CODIGO=Pn_Periodo and codigo_sucursal=0
                      and cue_codigo not in (select codigom from balance_compara where codigo_usuario=Pn_Usuario)

                      union

                      select codigom codigo_cuenta,cue_descripcion descripcion, CUE_GRUP_MOV,
                      to_char(NVL((select  case when substr(codigom,1,1) in(2,3,5) or substr(codigom,1,2) in (72,74) then saldo *-1 else saldo end  from balance_compara where mes=Pv_mes and codigom=r.codigom and codigo_usuario=Pn_Usuario),0),'999,999,999,999.99') total,
                      tipo,nivel
                      from (
                        select distinct codigom,cue_descripcion,CUE_GRUP_MOV,tipo,nivel from balance_compara bc 
                        where codigo_usuario=Pn_Usuario
                      ) r  
                  ) resultado order by codigo_cuenta;
       ELSE
            OPEN C_BALANCE FOR
            select codigom codigo_cuenta,cue_descripcion descripcion, CUE_GRUP_MOV,
            to_char(NVL((select case when substr(codigom,1,1) in(2,3,5) or substr(codigom,1,2) in (72,74) then saldo*-1 else saldo end from balance_compara where mes=Pv_mes and codigom=r.codigom and codigo_usuario=Pn_Usuario),0),'999,999,999,999.99') total,
            tipo,nivel
            from (
              select distinct codigom,cue_descripcion,CUE_GRUP_MOV,tipo,nivel from balance_compara bc 
              where codigo_usuario=Pn_Usuario
            ) r  
            order by codigom;

            select max(nvl(nivel,0)) into numeronivel from balance_compara r
            where mes=Pv_mes and codigom=r.codigom and codigo_usuario=Pn_Usuario;
       END IF;
    ELSE
      --MOVIMIENTO
       IF Pv_Ceros='S' then
            OPEN C_BALANCE FOR
                 select * from (
                      select distinct CUE_CODIGO CODIGO_CUENTA,CUE_DESCRIPCION DESCRIPCION,CUE_GRUP_MOV,
                      null TOTAL,null  TIPO,null NIVEL
                      FROM CON_PLAN WHERE PER_CODIGO=Pn_Periodo and codigo_sucursal=0 and cue_grup_mov=1 
                      and cue_codigo not in (select codigom from balance_compara where codigo_usuario=Pn_Usuario)

                      union

                      select codigom codigo_cuenta,cue_descripcion descripcion, CUE_GRUP_MOV, 
                      to_char(NVL((select case when substr(codigom,1,1) in(2,3,5) or substr(codigom,1,2) in (72,74) then saldo*-1 else saldo end from balance_compara where mes=Pv_mes and codigom=r.codigom and codigo_usuario=Pn_Usuario),0),'999,999,999,999.99') total,
                      tipo,nivel 
                      from (
                           select distinct codigom,cue_descripcion,CUE_GRUP_MOV,tipo,nivel from balance_compara bc  
                           where codigo_usuario=Pn_Usuario and cue_grup_mov=1
                      ) r
                  ) resultado order by codigo_cuenta;
       ELSE
                  OPEN C_BALANCE FOR
                  select codigom codigo_cuenta,cue_descripcion descripcion, CUE_GRUP_MOV, 
                  to_char(NVL((select case when substr(codigom,1,1) in(2,3,5) or substr(codigom,1,2) in (72,74) then saldo*-1 else saldo end from balance_compara where mes=Pv_mes and codigom=r.codigom and codigo_usuario=Pn_Usuario),0),'999,999,999,999.99') total,
                  tipo,nivel 
                  from (
                       select distinct codigom,cue_descripcion,CUE_GRUP_MOV,tipo,nivel from balance_compara bc  
                       where codigo_usuario=Pn_Usuario and cue_grup_mov=1
                  ) r  order by codigom;

       END IF;
    END IF;
    
    select max(nvl(nivel,0)) into numeronivel from balance_compara r
    where mes=Pv_mes and codigom=r.codigom and codigo_usuario=Pn_Usuario;
    
    if numeronivel is null then
       numeronivel:=10;
    end if;
    

EXCEPTION
WHEN OTHERS THEN
     PV_CODIGO_ERROR:='Ha ocurrido error '||sqlerrm;
     RETURN;
END P_GENERA_BALANCE;


PROCEDURE P_CIERRE_MENSUAL(Pv_empresa         in varchar2,
                           Pn_codigo_usuario  in number,
                           Pv_codsucursal     in varchar2,
                           Pv_periodo         in number,
                           Pv_fecha_cierre    in date,
                           Pv_error           out varchar2
                           )
                           
IS 
 lv_fecha_cierre   varchar2(10):=null;
BEGIN
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'Q_4CFRMCIERRE_MENSUAL', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
       if trunc(Pv_fecha_cierre)>=trunc(current_date) then
          Pv_error:='No se puede cerrar con fecha mayor o igual al día de hoy..';
          return;
       end if;
       
        --validamos el cierre de mes
       begin 
           SELECT p.par_texto dia
           into lv_fecha_cierre
           FROM CON_PARAMETROS p 
           WHERE p.PER_CODIGO=Pv_periodo 
           and p.codigo_empresa=Pv_empresa 
           AND p.CODIGO_SUCURSAL=Pv_codsucursal 
           AND p.PAR_MODULO='CIERRE' 
           AND p.PAR_CODIGO='CM';

           if trunc(Pv_fecha_cierre)<=to_date(lv_fecha_cierre,'dd/mm/yyyy') then
                pv_error:='El dia indicado ya se encuentra cerrado.';
                return;
           end if;               
       exception when others then
            null;
       end;   
           
        
       --fin validacion cierre de mes
       
      update con_parametros
      set par_texto       = to_char(Pv_fecha_cierre,'dd/mm/yyyy')
      where  par_modulo      = 'CIERRE'
      and    par_codigo      = 'CM'
      --and    codigo_sucursal = Pv_codsucursal
      and    codigo_empresa  = Pv_empresa
      and    per_codigo      = Pv_periodo;
      
      --commit;
EXCEPTION WHEN OTHERS THEN 
     PV_ERROR:='ERROR:' || SQLERRM;
END P_CIERRE_MENSUAL;                            
                        

PROCEDURE P_BALANCE_COMPROB (Pv_Cuenta_Inicial IN VARCHAR2,
                                       Pv_Cuenta_Final IN VARCHAR2,
                                       Pv_FechaInicial IN VARCHAR2,
                                       Pv_FechaFinal IN VARCHAR2,
                                       Pn_Nivel in NUMBER,
                                       Pn_Periodo IN NUMBER, --periodo,
                                       Pv_Empresa IN VARCHAR2,
                                       Pv_CodigoSucursal IN VARCHAR2, --codigo sucursal mandar null si es consolidado
                                       Pn_Usuario IN NUMBER,
                                       Pv_maquina IN VARCHAR2, --equipo
                                       Pv_Grupo_Mov IN varchar2,
                                       Pv_Ceros IN varchar2,
                                       C_BALANCE out ref_cursor,
                                       C_SUMAS   out ref_cursor
                                       )                                       

IS
     Lv_NombreTabla       VARCHAR2(50);
     ORDEN                VARCHAR2(2000);
     SUMAR                integer:=1;
     c_sqlstm             integer;
     Ok                   integer;
     LN_BOTON             INTEGER;
     PV_CODIGO_ERROR      VARCHAR2(2000);
     lv_Sucursal           varchar2(3):=null;
BEGIN

     if Pv_CodigoSucursal is null or length(Pv_CodigoSucursal)=0 then
        lv_Sucursal:='99';
     else
        lv_Sucursal:=Pv_CodigoSucursal;
     end if;
     Lv_NombreTabla:='CON_TMPBAL_' || Pv_Empresa  || '_' || Pv_CodigoSucursal || '_'||Pn_Usuario;
     --Elimino las tabla temporal
     orden := 'DROP TABLE ' || Lv_NombreTabla ;
     BEGIN
           c_sqlstm := dbms_sql.open_cursor;
           dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
           Ok := dbms_sql.execute ( c_sqlstm );
     exception when others then
           Ok:=0;
     END;

    ORDEN := 'CREATE TABLE '|| Lv_NombreTabla ||' AS ' ||
    'SELECT D.cue_codigo AS codigo,' ||
    'CASE WHEN D.com_cre_deb='|| CHR(39) || 'D' || CHR(39) ||
    ' AND TRUNC(C.com_fecha) < TO_DATE('|| CHR(39) || Pv_FechaInicial || CHR(39) || ',' || CHR(39) || 'DD-MM-YYYY' || CHR(39) || ') THEN D.com_valor ELSE 0 END sideud,' ||
    'CASE WHEN D.com_cre_deb='|| CHR(39) || 'C' || CHR(39) ||
    ' AND TRUNC(C.com_fecha) < TO_DATE('|| CHR(39) || Pv_FechaInicial || CHR(39) || ',' || CHR(39) || 'DD-MM-YYYY' || CHR(39) || ') THEN D.com_valor ELSE 0 END siacre,' ||
    'CASE WHEN D.com_cre_deb='|| CHR(39) || 'D' || CHR(39) ||
    ' AND TRUNC(C.com_fecha) >= TO_DATE('|| CHR(39) || Pv_FechaInicial || CHR(39) || ',' || CHR(39) || 'DD-MM-YYYY' || CHR(39) || ') THEN D.com_valor ELSE 0 END fldeud,' ||
    'CASE WHEN D.com_cre_deb='|| CHR(39) || 'C' || CHR(39) ||
    ' AND TRUNC(C.com_fecha) >= TO_DATE('|| CHR(39) || Pv_FechaInicial || CHR(39) || ',' || CHR(39) || 'DD-MM-YYYY' || CHR(39) || ') THEN D.com_valor ELSE 0 END flacre' ||
    ' From con_cabecera_comprobantes C,con_detalle_comprobantes D ' ||
    ' Where TRUNC(C.com_fecha)<=TO_DATE('|| CHR(39) || Pv_FechaFinal || CHR(39) || ',' || CHR(39) || 'DD-MM-YYYY' || CHR(39) || ')' ||
    ' AND D.cue_codigo>='|| CHR(39) || Pv_Cuenta_Inicial || CHR(39) ||
    ' AND D.cue_codigo<='|| CHR(39) || Pv_Cuenta_Final || CHR(39) ||
    ' AND D.tip_cue_codigo=3' ||
    ' AND D.per_codigo=' || Pn_Periodo ||
    ' AND D.CODIGO_SUCURSAL=' || NVL(Pv_CodigoSucursal,'D.CODIGO_SUCURSAL') ||
    ' AND D.codigo_empresa=' || NVL(Pv_Empresa,'D.codigo_empresa') ||
    ' AND C.com_estado = '|| CHR(39) || 'M' || CHR(39) ||
    ' AND C.com_numero=D.com_numero' ||
    ' AND C.per_codigo=D.per_codigo' ||
    ' AND C.codigo_sucursal=D.codigo_sucursal' ||
    ' AND C.codigo_agencia=D.codigo_agencia' ||
    ' AND C.codigo_empresa=D.codigo_empresa';

--    ' AND D.CODIGO_SUCURSAL ' || CASE WHEN Pv_CodigoSucursal<80 THEN '<80' ELSE '>=80' END ;


    c_sqlstm := dbms_sql.open_cursor;
    dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
    Ok := dbms_sql.execute ( c_sqlstm );

    ORDEN := 'DELETE FROM CON_BALCOM_REP ' ||
      ' WHERE ID ='|| CHR(39) || Pv_maquina || CHR(39) ;
    c_sqlstm := dbms_sql.open_cursor;
    dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
    Ok := dbms_sql.execute ( c_sqlstm );


    if Pn_Nivel=0 then
      ORDEN := 'INSERT INTO CON_BALCOM_REP ' ||
      'SELECT codigo AS codigom,' ||
      'sum(sideud) AS sideudm,' ||
      'sum(siacre) AS siacrem,' ||
      'sum(fldeud) AS fldeudm,' ||
      'sum(flacre) AS flacrem,' ||
       CHR(39) || Pv_maquina || CHR(39) || ' ID,' || SUMAR  || ' SUMA,'  || lv_Sucursal || ' CODIGO_SUCURAL, TO_date(' ||  CHR(39) || Pv_FechaInicial || CHR(39) || ',' || chr(39) || 'dd/mm/yyyy' || chr(39) || ') ' || ', TO_date(' || CHR(39) || Pv_FechaFinal || CHR(39) || ',' || chr(39) || 'dd/mm/yyyy' || chr(39) || ') ' ||
      ' From ' || Lv_NombreTabla  ||
      ' Group by codigo';

      c_sqlstm := dbms_sql.open_cursor;
      dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
      Ok := dbms_sql.execute ( c_sqlstm );
    else
      for c in (
        select par_valor from con_parametros
        where par_modulo='PLA3'
        and substr(par_codigo,1,2)='NI'
        and per_codigo=Pn_Periodo
        and CODIGO_SUCURSAL=nvl(Pv_CodigoSucursal,0)
        and codigo_empresa=Pv_Empresa
        order by par_valor
      )loop
        If c.par_valor <= Pn_Nivel Then
          ORDEN := 'INSERT INTO CON_BALCOM_REP ' ||
          'SELECT substr(codigo,1,'|| c.par_valor ||') AS codigom,' ||
          'sum(sideud) AS sideudm,' ||
          'sum(siacre) AS siacrem,' ||
          'sum(fldeud) AS fldeudm,' ||
          'sum(flacre) AS flacrem,' ||
--          CHR(39) || Pv_maquina || CHR(39) ||  ' ID,' || SUMAR  || ' SUMA,'  || lv_Sucursal || ' CODIGO_SUCURAL,' ||  CHR(39) || Pv_FechaInicial || CHR(39) || ',' || CHR(39) || Pv_FechaFinal || CHR(39) ||
           CHR(39) || Pv_maquina || CHR(39) ||  ' ID,' || SUMAR  || ' SUMA,'  || lv_Sucursal || ' CODIGO_SUCURAL, TO_date(' ||  CHR(39) || Pv_FechaInicial || CHR(39) || ',' || chr(39) || 'dd/mm/yyyy' || chr(39) || ') ' || ', TO_date(' || CHR(39) || Pv_FechaFinal || CHR(39) || ',' || chr(39) || 'dd/mm/yyyy' || chr(39) || ') ' ||
          ' From ' || Lv_NombreTabla  ||
          ' Where Length(RTrim(codigo))>='|| c.par_valor ||
          ' Group by substr(codigo,1,'|| c.par_valor ||')';
          c_sqlstm := dbms_sql.open_cursor;
          dbms_sql.parse ( c_sqlstm, ORDEN, 1 );
          Ok := dbms_sql.execute ( c_sqlstm );
          SUMAR:=0;
        end if;
      end loop;
    end if;
    c_sqlstm := dbms_sql.open_cursor;
    dbms_sql.parse ( c_sqlstm, 'commit', 1 );
    Ok := dbms_sql.execute ( c_sqlstm );
    --Cursor de salida
    if Pv_Grupo_Mov='G' then 
       IF Pv_Ceros='S' then
            OPEN C_BALANCE FOR
                 select * from (
                    select distinct Pv_maquina MAQUINA, Pv_FechaInicial FECHA_INICIAL, Pv_FechaFinal  FECHA_FINAL,
                    99 CODIGO_SUCURSAL,CUE_CODIGO,substr(cue_descripcion,1,30) cue_descripcion,CUE_GRUP_MOV,0.00 SID,0.00 SIA,0.00 MOV_DEBITOS,
                    0.00 MOV_CREDITOS,0.00 SALDO_DEUDOR,0.00 SALDO_ACREEDOR
                    FROM CON_PLAN WHERE PER_CODIGO=Pn_Periodo 
                    and cue_codigo not in (select codigom from con_balcom_rep where ID=Pv_maquina)
                    union
                    select ID,Pv_FechaInicial FECHA_INICIAL,Pv_FechaFinal FECHA_FINAL,
                    B.CODIGO_SUCURSAL,codigom codigo,substr(cue_descripcion,1,30) cue_descripcion,
                    cue_grup_mov GRUPO_MOV,SIDEUDM SALDO_INICIAL_DEUDOR,
                    SIACREM SALDO_INICIAL_ACREEDOR,FLDEUDM MOV_DEBITOS, FLACREM MOV_CREDITOS,
                    CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) > 0 THEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) ELSE 0 END SALDO_DEUDOR,
                    CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) < 0 THEN abs((SIDEUDM - SIACREM + FLDEUDM - FLACREM)) ELSE 0 END SALDO_ACREEDOR 
                    from con_balcom_rep b, con_plan p 
                    where codigom=cue_codigo and p.per_codigo=Pn_Periodo 
                    and p.codigo_sucursal=0 AND ID=Pv_maquina
                ) resultado order by cue_codigo;
      else --solo cuentas con saldos
            OPEN C_BALANCE FOR
                    select ID MAQUINA,Pv_FechaInicial FECHA_INICIAL,Pv_FechaFinal FECHA_FINAL,
                    B.CODIGO_SUCURSAL CODGIGO_SUCURAL,codigom  CUE_CODIGO,substr(cue_descripcion,1,30) cue_descripcion,
                    cue_grup_mov,SIDEUDM SID,
                    SIACREM SIA,FLDEUDM MOV_DEBITOS, FLACREM MOV_CREDITOS,
                    CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) > 0 THEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) ELSE 0 END SALDO_DEUDOR,
                    CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) < 0 THEN abs((SIDEUDM - SIACREM + FLDEUDM - FLACREM)) ELSE 0 END SALDO_ACREEDOR 
                    from con_balcom_rep b, con_plan p 
                    where codigom=cue_codigo and p.per_codigo=Pn_Periodo 
                    and p.codigo_sucursal=0 AND ID=Pv_maquina
                    order by codigom;
      end if;
    else --SOLO MOVIMIMIENTOS
      IF Pv_Ceros='S' then
            OPEN C_BALANCE FOR
                 select * from (
                    select distinct Pv_maquina MAQUINA, Pv_FechaInicial FECHA_INICIAL, Pv_FechaFinal  FECHA_FINAL,
                    99 CODIGO_SUCURSAL,CUE_CODIGO,substr(cue_descripcion,1,30) cue_descripcion,CUE_GRUP_MOV,0.00 SID,0.00 SIA,0.00 MOV_DEBITOS,
                    0.00 MOV_CREDITOS,0.00 SALDO_DEUDOR,0.00 SALDO_ACREEDOR
                    FROM CON_PLAN WHERE PER_CODIGO=Pn_Periodo and cue_grup_mov=1
                    and cue_codigo not in (select codigom from con_balcom_rep where ID=Pv_maquina)
                    union
                    select ID,Pv_FechaInicial FECHA_INICIAL,Pv_FechaFinal FECHA_FINAL,
                    B.CODIGO_SUCURSAL,codigom codigo,substr(cue_descripcion,1,30) cue_descripcion,
                    cue_grup_mov GRUPO_MOV,SIDEUDM SALDO_INICIAL_DEUDOR,
                    SIACREM SALDO_INICIAL_ACREEDOR,FLDEUDM MOV_DEBITOS, FLACREM MOV_CREDITOS,
                    CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) > 0 THEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) ELSE 0 END SALDO_DEUDOR,
                    CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) < 0 THEN abs((SIDEUDM - SIACREM + FLDEUDM - FLACREM)) ELSE 0 END SALDO_ACREEDOR 
                    from con_balcom_rep b, con_plan p 
                    where codigom=cue_codigo and p.per_codigo=Pn_Periodo 
                    and p.codigo_sucursal=0 AND ID=Pv_maquina
                    and p.cue_grup_mov=1
                ) resultado order by cue_codigo;
      else --solo cuentas con saldos
            OPEN C_BALANCE FOR
                    select ID MAQUINA,Pv_FechaInicial FECHA_INICIAL,Pv_FechaFinal FECHA_FINAL,
                    B.CODIGO_SUCURSAL,codigom CUE_CODIGO,substr(cue_descripcion,1,30) cue_descripcion,
                    cue_grup_mov GRUPO_MOV,SIDEUDM SID,
                    SIACREM SIA,FLDEUDM MOV_DEBITOS, FLACREM MOV_CREDITOS,
                    CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) > 0 THEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) ELSE 0 END SALDO_DEUDOR,
                    CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) < 0 THEN abs((SIDEUDM - SIACREM + FLDEUDM - FLACREM)) ELSE 0 END SALDO_ACREEDOR 
                    from con_balcom_rep b, con_plan p 
                    where codigom=cue_codigo and p.per_codigo=Pn_Periodo 
                    and p.codigo_sucursal=0 AND ID=Pv_maquina
                    and p.cue_grup_mov=1 ORDER BY codigom;
      --crea tabla con ressultado 
                   
      end if;
    end if;
    ---
    OPEN C_SUMAS FOR
    select 'TOTALES:' TOTAL, SUM(SID) TOTAL_SID,SUM(SIA) TOTAL_SIA,
             SUM(MOV_DEBITOS) TOTAL_MOV_DEBITOS,SUM(MOV_CREDITOS) TOTAL_CREDITOS,
             SUM(SALDO_DEUDOR) TOTAL_SALDO_DEUDOR,SUM(SALDO_ACREEDOR) TOTAL_SALDO_ACREEDOR
    FROM  (
                        select ID MAQUINA,
                        B.CODIGO_SUCURSAL,codigom CUE_CODIGO,cue_descripcion,
                        cue_grup_mov GRUPO_MOV,SIDEUDM SID,
                        SIACREM SIA,FLDEUDM MOV_DEBITOS, FLACREM MOV_CREDITOS,
                        CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) > 0 THEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) ELSE 0 END SALDO_DEUDOR,
                        CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) < 0 THEN abs((SIDEUDM - SIACREM + FLDEUDM - FLACREM)) ELSE 0 END SALDO_ACREEDOR 
                        from con_balcom_rep b, con_plan p 
                        where codigom=cue_codigo and p.per_codigo=Pn_Periodo
                        and p.codigo_sucursal=0 AND ID=pv_maquina
                        and p.cue_grup_mov=1 ORDER BY codigom
    );        
    
exception when others THEN
     PV_CODIGO_ERROR:='Ha ocurrido error '||sqlerrm;
    
     ROLLBACK;
     
     INSERT INTO coopcrea.tmp_errores VALUES (sysdate, PV_CODIGO_ERROR, Pv_Cuenta_Inicial || '||' ||
			                                       Pv_Cuenta_Final || '||' ||
			                                       Pv_FechaInicial || '||' ||
			                                       Pv_FechaFinal || '||' ||
			                                       Pn_Nivel || '||' ||
			                                       Pn_Periodo || '||' ||
			                                       Pv_Empresa || '||' ||
			                                       Pv_CodigoSucursal || '||' ||
			                                       Pn_Usuario || '||' ||
			                                       Pv_maquina || '||' ||
			                                       Pv_Grupo_Mov || '||' ||
			                                       Pv_Ceros);
     COMMIT;
     
     RETURN;
END P_BALANCE_COMPROB; 


PROCEDURE P_DIARIO_GENERAL(Pn_docini in number,
                           Pn_docfin in number,
                           Pn_periodo      in number,
                           Pd_fini in date,
                           Pd_ffin in date,
                           Pn_Codigo_empresa in number,
                           Pn_Codigo_sucursal in number,
                           Pv_Estado in varchar2,
                           totalgd out varchar2,
                           totalgc out varchar2,
                           C_DIARIO_GENERALC OUT ref_cursor,
                           C_DIARIO_GENERALD OUT ref_cursor)
                            is                           
                                       
begin


OPEN C_DIARIO_GENERALC FOR
      
  SELECT C.COM_NUMERO,C.COM_FECHA,
        CASE WHEN C.COM_ESTADO='M' THEN 'MAYORIZADO'
                WHEN C.COM_ESTADO='P' THEN 'PENDIENTE'
                WHEN C.COM_ESTADO='A' THEN 'ANULADO' END COM_ESTADO
      FROM con_cabecera_comprobantes C
      WHERE C.PER_CODIGO=Pn_periodo
      AND C.CODIGO_SUCURSAL=Pn_Codigo_sucursal
      AND C.CODIGO_EMPRESA=Pn_Codigo_empresa
      AND C.tip_doc_codigo>= Pn_docini
      AND C.tip_doc_codigo<= Pn_docfin
      AND trunc(C.COM_FECHA) >= trunc(Pd_fini)
      AND trunc(C.COM_FECHA) <= trunc(Pd_ffin) 
      AND COM_ESTADO = NVL(Pv_Estado,COM_ESTADO)
      AND C.per_codigo=Pn_periodo
      AND C.codigo_sucursal=Pn_Codigo_sucursal
      AND C.codigo_empresa=Pn_Codigo_empresa
      ORDER BY C.COM_NUMERO,C.COM_FECHA;


OPEN C_DIARIO_GENERALD FOR
      
  SELECT D.COM_NUMERO,D.TIP_CUE_CODIGO,D.CUE_CODIGO,P.CUE_DESCRIPCION,D.COM_CONCEPTO,
      CASE WHEN D.COM_CRE_DEB='D' THEN to_char(D.COM_VALOR,'999,999,999.99') ELSE  to_char(0,'999,999,999.99') END DEBITO,
      CASE WHEN D.COM_CRE_DEB='C' THEN to_char(D.COM_VALOR,'999,999,999.99') ELSE  to_char(0,'999,999,999.99') END CREDITO

  FROM CON_DETALLE_COMPROBANTES D,CON_PLAN P,con_cabecera_comprobantes C
  WHERE D.PER_CODIGO=Pn_periodo
      AND D.CODIGO_SUCURSAL=Pn_Codigo_sucursal
      AND D.CODIGO_EMPRESA=Pn_Codigo_empresa
      AND D.CUE_CODIGO=P.CUE_CODIGO
      AND D.TIP_CUE_CODIGO=P.TIP_CUE_CODIGO
      AND D.PER_CODIGO=P.PER_CODIGO
      AND D.CODIGO_SUCURSAL=P.CODIGO_SUCURSAL
      AND D.CODIGO_EMPRESA=P.CODIGO_EMPRESA
      AND D.COM_NUMERO=C.COM_NUMERO
      AND C.tip_doc_codigo>= Pn_docini
      AND C.tip_doc_codigo<= Pn_docfin
      AND trunc(C.COM_FECHA) >= trunc(Pd_fini)
      AND trunc(C.COM_FECHA) <= trunc(Pd_ffin) 
      AND COM_ESTADO = NVL(Pv_Estado,COM_ESTADO)
      AND C.per_codigo=Pn_periodo
      AND C.codigo_sucursal=Pn_Codigo_sucursal
      AND C.codigo_empresa=Pn_Codigo_empresa
      ORDER BY D.COM_NUMERO,D.NUMERO_LINEA, TIP_CUE_CODIGO;      

  SELECT 
       to_char(SUM(CASE WHEN D.COM_CRE_DEB='D' THEN D.COM_VALOR ELSE 0 END),'999,999,999,999.99'),
       to_char(SUM(CASE WHEN D.COM_CRE_DEB='C' THEN D.COM_VALOR ELSE 0 END),'999,999,999,999.99')
       INTO totalgd,totalgc
      
  FROM CON_DETALLE_COMPROBANTES D,CON_PLAN P,con_cabecera_comprobantes C
  WHERE D.PER_CODIGO=Pn_periodo
      AND D.CODIGO_SUCURSAL=Pn_Codigo_sucursal
      AND D.CODIGO_EMPRESA=Pn_Codigo_empresa
      AND D.CUE_CODIGO=P.CUE_CODIGO
      AND D.TIP_CUE_CODIGO=P.TIP_CUE_CODIGO
      AND D.PER_CODIGO=P.PER_CODIGO
      AND D.CODIGO_SUCURSAL=P.CODIGO_SUCURSAL
      AND D.CODIGO_EMPRESA=P.CODIGO_EMPRESA
      AND D.COM_NUMERO=C.COM_NUMERO
      AND C.tip_doc_codigo>= Pn_docini
      AND C.tip_doc_codigo<= Pn_docfin
      AND trunc(C.COM_FECHA) >= trunc(Pd_fini)
      AND trunc(C.COM_FECHA) <= trunc(Pd_ffin) 
      AND COM_ESTADO = NVL(Pv_Estado,COM_ESTADO)
      AND C.per_codigo=Pn_periodo
      AND C.codigo_sucursal=Pn_Codigo_sucursal
      AND C.codigo_empresa=Pn_Codigo_empresa;      
end;       
  
  --============================================================
  --============================================================
 PROCEDURE P_ESTADO_CUENTA(Pn_Codigo_Empresa    IN VARCHAR2,
                            Pn_Codigo_Sucursal   IN VARCHAR2,
                            Pn_Codigo_Usuario    IN VARCHAR2,
                            Pv_Cuenta_ini        IN VARCHAR2,
                            Pv_Cuenta_fin        IN VARCHAR2,
                            Pv_Estado            IN VARCHAR2,
                            Pd_FecInicial        IN DATE,
                            Pd_FecFinal          IN DATE,
                            Pn_PerCodigo         IN NUMBER, 
                            Pv_Consolida         IN VARCHAR2,
                            C_CTA_SALDO_ANTERIOR OUT ref_cursor,
                            C_CTA_DET_CUENTA     OUT ref_cursor)
  IS
    Ln_Saldo_anterior         number(16,2):=0;
    Ln_Saldo                  number(16,2):=0;
    Ln_Saldo_Cuenta                 number(16,2):=0;
    global_Saldo              number(16,2):=0;
    Ln_Cuenta_Actual          varchar2(30):=0;
    Lv_Estado                 VARCHAR2(1):=NULL;
    Ln_linea                  number;
    lv_concepto               varchar2(1000):=null;
    lv_observaciones          varchar2(500):=null;
    lv_gasto_no_deducible     varchar2(20):=null;
  begin
    if Pv_Estado = 'T' then
      Lv_Estado:=null;
    else
      Lv_Estado:=Pv_Estado;
    end if;

    delete from CON_TEMP_SALDOANT_ESTCUE
    where codigo_usuario=Pn_Codigo_Usuario
    and codigo_empresa=Pn_Codigo_Empresa;

    delete from CON_TEMP_ESTADO_CUENTA
    where codigo_usuario=Pn_Codigo_Usuario
    and codigo_empresa=Pn_Codigo_Empresa;
    commit;

    IF Pv_Consolida = 'N' THEN
       --saldos anteriores por rangos de cuentas
        Ln_Saldo_Anterior:=0;
        global_Saldo  :=0;
        for plan in (select * from con_plan
                     where per_codigo=Pn_PerCodigo
                     and cue_codigo>=Pv_Cuenta_ini
                     and cue_codigo<=Pv_Cuenta_fin
                     and cue_grup_mov=1
                     and codigo_sucursal=Pn_Codigo_Sucursal
                     and codigo_empresa=Pn_Codigo_Empresa
                     ORDER BY cue_codigo)
        loop
            Ln_Saldo_Anterior:=0;
            global_Saldo  :=0;
            for sa in ( SELECT CASE WHEN D.COM_CRE_DEB='D' THEN d.com_valor ELSE 0 END  AS DEBITO,
                               CASE WHEN D.COM_CRE_DEB='C' THEN d.com_valor ELSE 0 END  AS CREDITO
                        FROM con_cabecera_comprobantes C,con_detalle_comprobantes D
                        WHERE d.cue_codigo=plan.cue_codigo
                        AND trunc(c.com_fecha)<trunc(Pd_FecInicial)
                        AND C.PER_CODIGO=Pn_PerCodigo
                        AND c.com_estado=NVL(Lv_Estado,com_estado)
                        AND c.codigo_sucursal=plan.codigo_sucursal
                        AND c.codigo_empresa=plan.codigo_empresa
                        AND c.com_numero=d.com_numero
                        AND c.per_codigo=d.per_codigo
                        AND c.codigo_sucursal=d.codigo_sucursal
                        AND c.codigo_agencia=d.codigo_agencia
                        AND c.codigo_empresa=d.codigo_empresa
                        ORDER BY TRIM(cue_codigo),c.com_fecha,c.com_numero) 
            loop
                Ln_Saldo_Anterior:=Ln_Saldo_Anterior+ sa.debito - sa.credito;
            end loop;
              
            insert into CON_TEMP_SALDOANT_ESTCUE values(Pn_Codigo_Empresa,Pn_Codigo_Sucursal,Pn_Codigo_Usuario,
                                                        plan.cue_codigo,plan.cue_descripcion, Ln_Saldo_anterior);


            --detalle de movimeintos por rangos de cuentas
            ln_linea:=1;
            for ec in (SELECT  C.TIP_DOC_CODIGO,D.CUE_CODIGO,C.COM_FECHA,C.COM_NUMERO,
                       
                       CASE WHEN substr(C.COM_FUENTE,0,10)='Codigo Mov' THEN 
                       NVL(F_NOMBRE_SOCIO_CONTA((SUBSTR(C.COM_FUENTE,15,20))),'.')
                       ELSE C.COM_BENEFICIARIO END COM_BENEFICIARIO,           
            
                       --C.COM_BENEFICIARIO,
                      CASE WHEN trim(substr(C.COM_FUENTE,0,10))='Codigo Mov' THEN
                               NVL(F_DATOS_TRANSACCIONES('NC',SUBSTR(C.COM_FUENTE,15,20)),'.') 
                           WHEN  substr(C.COM_CONCEPTO,0,4)='PROV' THEN
                              trim((select
                              substr(C.COM_CONCEPTO,
                              INSTR(C.COM_CONCEPTO,'FACT:')+LENGTH('FACT:'),
                              INSTR(C.COM_CONCEPTO,'OBS')-(INSTR(C.COM_CONCEPTO,'FACT:')+LENGTH('FACT:')))
                              from dual))
                      ELSE C.COM_CHEQUE END COM_CHEQUE,-- C.COM_CHEQUE,
                              CASE WHEN D.COM_CRE_DEB='D' AND TIP_CUE_CODIGO=3 THEN d.com_valor ELSE 0 END DEBITO,
                              CASE WHEN D.COM_CRE_DEB='C' AND TIP_CUE_CODIGO=3 THEN d.com_valor ELSE 0 END CREDITO,
                              C.COM_ESTADO,/*REGEXP_REPLACE(D.COM_CONCEPTO, '[[:space:],[:cntrl:][:punct:]]', ' ') as COM_CONCEPTO,*/D.COM_CONCEPTO,0 R,
                              
                      --
                       CASE WHEN substr(C.COM_FUENTE,0,10)='Codigo Mov' THEN 
                        --(select (MOVI_OBSERVAC) from CAPTA_TRANSACCIONES_TN where codigo_movimiento = SUBSTR(C.COM_FUENTE,15,20))
                        NVL(F_DATOS_TRANSACCIONES('OB',SUBSTR(C.COM_FUENTE,15,20)),'.')                        
                       ELSE '.' END MOVI_OBSERVAC,
                      --
                     c.per_codigo
                                                            
                    FROM con_cabecera_comprobantes c,con_detalle_comprobantes d
                    WHERE d.cue_codigo=plan.cue_codigo
                    AND trunc(c.com_fecha)>=trunc(Pd_FecInicial)
                    AND trunc(c.com_fecha)<=trunc(Pd_FecFinal)
                    AND C.PER_CODIGO=Pn_PerCodigo
                    AND c.com_estado=NVL(Lv_Estado,com_estado)
                    AND c.codigo_sucursal=NVL(plan.codigo_sucursal,c.codigo_sucursal)
                    AND c.codigo_empresa=plan.codigo_empresa
                    AND c.com_numero=d.com_numero
                    AND c.per_codigo=d.per_codigo
                    AND c.codigo_sucursal=d.codigo_sucursal
                    AND c.codigo_agencia=d.codigo_agencia
                    AND c.codigo_empresa=d.codigo_empresa
                    ORDER BY cue_codigo,c.com_fecha,c.com_numero)
            LOOP
                
                Ln_Saldo := to_number(nvl(global_Saldo,0));
                Ln_Saldo := Ln_Saldo + NVL(EC.DEBITO,0) - NVL(EC.CREDITO,0);
                Ln_Saldo_Cuenta := Ln_Saldo + Ln_Saldo_anterior;
                global_Saldo := Ln_Saldo;
                ln_linea:=ln_linea+1;
                
                --TOMA OBSERVACIONES DE PAGOS A PROVEEDORES.
                IF ec.TIP_DOC_CODIGO=31 then --31=comprobante de pago a proveedores
                   begin
                       select observaciones 
                       into lv_observaciones
                       from COMP_PAGOS_FACTURAS 
                       where secuencia_pago=
                       (select numero_pago from COMP_ASIENTO_CONTA_PAGOS where asiento_contable=ec.COM_NUMERO);
                   exception when others then 
                       lv_observaciones:='';
                   end;
                   lv_concepto:=nvl(lv_observaciones,'') || ' - ' || EC.COM_CONCEPTO;
                else
                   lv_concepto:=EC.COM_CONCEPTO;
                end if;
                --===GASTOS NO DEDUCIBLES===--
                begin
                select case when gasto_no_deducible = 'S' then 'ND'
                            when gasto_no_deducible = 'N' then 'SD' else '' end
                into lv_gasto_no_deducible
                from CON_COMPROB_GASTOS_NO_DEDUCIBLES
                where com_numero = EC.COM_NUMERO
                and codigo_sucursal = Pn_codigo_Sucursal
                and per_codigo = ec.per_codigo;
                exception when others then
                  lv_gasto_no_deducible:='';
                end;
                --===
                INSERT INTO CON_TEMP_ESTADO_CUENTA VALUES (Pn_Codigo_Empresa,Pn_codigo_Sucursal,Pn_Codigo_Usuario,
                                                           EC.CUE_CODIGO,EC.COM_FECHA,EC.COM_NUMERO,NVL(EC.COM_BENEFICIARIO,'.'),
                                                           NVL(EC.COM_CHEQUE,'.'),EC.debito,EC.credito,Ln_Saldo_Cuenta,EC.COM_ESTADO,
                                                           lv_concepto,ln_linea,EC.MOVI_OBSERVAC,nvl(lv_gasto_no_deducible,'ND'));
                                                         

            END LOOP;
        end loop;
    END IF;

    --CONSOLIDADO
    IF Pv_Consolida = 'S' THEN
    Ln_Saldo_Anterior:=0;
        for plan in (select * from con_plan
                     where per_codigo=Pn_PerCodigo
                     and cue_codigo>=Pv_Cuenta_ini
                     and cue_codigo<=Pv_Cuenta_fin
                     and cue_grup_mov=1
                     and codigo_sucursal=Pn_Codigo_Sucursal
                     and codigo_empresa=Pn_Codigo_Empresa
                     ORDER BY cue_codigo)
        loop
            Ln_Saldo_Anterior:=0;
            global_Saldo  :=0;
            for sa in ( SELECT CASE WHEN D.COM_CRE_DEB='D' THEN d.com_valor ELSE 0 END  AS DEBITO,
                               CASE WHEN D.COM_CRE_DEB='C' THEN d.com_valor ELSE 0 END  AS CREDITO
                        FROM con_cabecera_comprobantes C,con_detalle_comprobantes D
                        WHERE d.cue_codigo=plan.cue_codigo
                        AND trunc(c.com_fecha)<trunc(Pd_FecInicial)
                        AND C.PER_CODIGO=Pn_PerCodigo
                        AND c.com_estado=NVL(Lv_Estado,com_estado)
                        AND c.codigo_empresa=plan.codigo_empresa
                        AND c.com_numero=d.com_numero
                        AND c.per_codigo=d.per_codigo
                        AND c.codigo_sucursal=d.codigo_sucursal
                        AND c.codigo_agencia=d.codigo_agencia
                        AND c.codigo_empresa=d.codigo_empresa
                        ORDER BY TRIM(cue_codigo),c.com_fecha,c.com_numero) 

            loop
                Ln_Saldo_Anterior:=Ln_Saldo_Anterior+ sa.debito - sa.credito;
            end loop;
              
            insert into CON_TEMP_SALDOANT_ESTCUE values(Pn_Codigo_Empresa,Pn_Codigo_Sucursal,Pn_Codigo_Usuario,
                                                        plan.cue_codigo,plan.cue_descripcion, Ln_Saldo_anterior);


            --detalle de movimientos por rangos de cuentas
            Ln_linea:=1;
            for ec in (SELECT  C.TIP_DOC_CODIGO,D.CUE_CODIGO,C.COM_FECHA,C.COM_NUMERO,
                       CASE WHEN substr(C.COM_FUENTE,0,10)='Codigo Mov' THEN 
                       NVL(F_NOMBRE_SOCIO_CONTA((SUBSTR(C.COM_FUENTE,15,20))),'.')
                       ELSE C.COM_BENEFICIARIO END COM_BENEFICIARIO,
                       --C.COM_BENEFICIARIO,
                       
                       CASE WHEN substr(C.COM_FUENTE,0,10)='Codigo Mov' THEN 
                              NVL(F_DATOS_TRANSACCIONES('NC',SUBSTR(C.COM_FUENTE,15,20)),'.') 
                              --NVL((SELECT MOVI_NUMERO_COMPROB FROM CAPTA_TRANSACCIONES_TN WHERE CODIGO_MOVIMIENTO=SUBSTR(C.COM_FUENTE,15,20)),'.')
                            WHEN  substr(C.COM_CONCEPTO,0,4)='PROV' THEN
                              trim((select
                              substr(C.COM_CONCEPTO,
                              INSTR(C.COM_CONCEPTO,'FACT:')+LENGTH('FACT:'),
                              INSTR(C.COM_CONCEPTO,'OBS')-(INSTR(C.COM_CONCEPTO,'FACT:')+LENGTH('FACT:')))
                              from dual))
                       ELSE C.COM_CHEQUE END COM_CHEQUE,-- C.COM_CHEQUE,
                        
                      CASE WHEN D.COM_CRE_DEB='D' AND TIP_CUE_CODIGO=3 THEN d.com_valor ELSE 0 END DEBITO,
                      CASE WHEN D.COM_CRE_DEB='C' AND TIP_CUE_CODIGO=3 THEN d.com_valor ELSE 0 END CREDITO,
                      C.COM_ESTADO,/*REGEXP_REPLACE(D.COM_CONCEPTO, '[[:space:],[:cntrl:][:punct:]]', ' ')as COM_CONCEPTO,*/D.COM_CONCEPTO,
                      d.codigo_sucursal,
                      
                      --
                       CASE WHEN substr(C.COM_FUENTE,0,10)='Codigo Mov' THEN 
                        --(select (MOVI_OBSERVAC) from CAPTA_TRANSACCIONES_TN where codigo_movimiento = SUBSTR(C.COM_FUENTE,15,20))
                        NVL(F_DATOS_TRANSACCIONES('OB',SUBSTR(C.COM_FUENTE,15,20)),'.')                        
                       ELSE '.' END MOVI_OBSERVAC,
                      --
                      c.per_codigo
                      
                    FROM con_cabecera_comprobantes c,con_detalle_comprobantes d
                    WHERE d.cue_codigo=plan.cue_codigo
                    AND trunc(c.com_fecha)>=trunc(Pd_FecInicial)
                    AND trunc(c.com_fecha)<=trunc(Pd_FecFinal)
                    AND C.PER_CODIGO=Pn_PerCodigo
                    AND c.com_estado=NVL(Lv_Estado,com_estado)
                    AND c.codigo_empresa=plan.codigo_empresa
                    AND c.com_numero=d.com_numero
                    AND c.per_codigo=d.per_codigo
                    AND c.codigo_sucursal=d.codigo_sucursal
                    AND c.codigo_agencia=d.codigo_agencia
                    AND c.codigo_empresa=d.codigo_empresa
                    ORDER BY cue_codigo,c.com_fecha,c.com_numero)
             LOOP
                
                Ln_Saldo := to_number(nvl(global_Saldo,0));
                Ln_Saldo := Ln_Saldo + NVL(EC.DEBITO,0) - NVL(EC.CREDITO,0);
                Ln_Saldo_Cuenta := Ln_Saldo + Ln_Saldo_anterior;
                global_Saldo := Ln_Saldo;

                ln_linea:=ln_linea+1;
                
                --TOMA OBSERVACIONES DE PAGOS A PROVEEDORES.
                IF ec.TIP_DOC_CODIGO=31 then --31=comprobante de pago a proveedores
                   begin
                       select observaciones 
                       into lv_observaciones
                       from COMP_PAGOS_FACTURAS 
                       where secuencia_pago=
                       (select numero_pago from COMP_ASIENTO_CONTA_PAGOS where asiento_contable=ec.COM_NUMERO);
                   exception when others then 
                       lv_observaciones:='';
                   end;
                   lv_concepto:=nvl(lv_observaciones,'') || ' - ' || EC.COM_CONCEPTO;
                else
                   lv_concepto:=EC.COM_CONCEPTO;
                end if;
                --===GASTOS NO DEDUCIBLES===--
                begin
                select case when gasto_no_deducible = 'S' then 'ND'
                            when gasto_no_deducible = 'N' then 'SD' else '' end
                into lv_gasto_no_deducible
                from CON_COMPROB_GASTOS_NO_DEDUCIBLES
                where com_numero = EC.COM_NUMERO
                and codigo_sucursal = Pn_codigo_Sucursal
                and per_codigo = ec.per_codigo;
                exception when others then
                  lv_gasto_no_deducible:='';
                end;
                --===
                                
                INSERT INTO CON_TEMP_ESTADO_CUENTA VALUES (Pn_Codigo_Empresa,ec.codigo_sucursal,Pn_Codigo_Usuario,
                                                           EC.CUE_CODIGO,EC.COM_FECHA,EC.COM_NUMERO,NVL(EC.COM_BENEFICIARIO,'.'),
                                                           NVL(EC.COM_CHEQUE,'.'),EC.debito,EC.credito,Ln_Saldo_Cuenta,EC.COM_ESTADO,
                                                           lv_concepto,Ln_Linea,EC.MOVI_OBSERVAC, lv_gasto_no_deducible);

            END LOOP;
        end loop;
    END IF;

    COMMIT;

    OPEN C_CTA_SALDO_ANTERIOR FOR
      SELECT CUE_CODIGO,DESCRIPCION,SALDO_ANTERIOR FROM CON_TEMP_SALDOANT_ESTCUE
      where codigo_usuario=Pn_Codigo_Usuario
      and codigo_empresa=Pn_Codigo_Empresa
      ORDER BY cue_codigo;
    
    OPEN C_CTA_DET_CUENTA FOR
      SELECT cue_codigo, to_char(com_fecha,'dd/mm/yyyy') com_fecha, com_numero, com_beneficiario, com_cheque, 
             TRIM(to_char(debito,'999,999,999.99')) debito, TRIM(to_char(credito,'999,999,999.99')) credito, TRIM(to_char(saldo,'999,999,999.99')) saldo, com_estado,substr(com_concepto,1,200) com_concepto,
             --debito, credito, saldo, com_estado,substr(com_concepto,1,200) com_concepto,
             codigo_sucursal,f_nombre_sucursal(codigo_sucursal) nombre_sucursal, 0 r, movi_observac, nvl(com_deducible,'ND') com_deducible
      from CON_TEMP_ESTADO_CUENTA
      where codigo_usuario=Pn_Codigo_Usuario
      and codigo_empresa=Pn_Codigo_Empresa
      ORDER BY cue_codigo,to_date(com_fecha,'dd/mm/yyyy'),NUM_LINEA;
        
   
  END P_ESTADO_CUENTA;
  
  --============================================================
  --============================================================

  PROCEDURE P_CIERRE_ANUAL(Ln_PerCodigo                   in Number,
                           Ln_Mon_codigo                  in Number,
                           Ln_Tip_Doc_codigo              in Number,
                           Ln_NuevoPer_Tip_Doc_Codigo     in Number,
                           Ln_CodigoEmpresa               in Number,
                           Ln_CodigoSucursal              in Number,
                           Ln_CodigoAgencia               in Number,
                           Ln_CodigoUsuario               in Number,
                           Lv_CodigoMaquina               in varchar2,
                           Ln_CuentaPerdida               in Varchar2,
                           Ln_CuentaUtilidad              in Varchar2,
                           Pv_Codigo_Error                out Varchar2) 
  is
    Ln_fechaCierre                 Varchar2(20):=null;
    Ln_fechaApertura               Varchar2(20):=null;
    Ln_NuevoPerCodigo              Number:=0;
    Ln_estado                      Number:=0;
    Lv_Numero_Comprobante          Varchar2(20):=null;
    Lv_NuevoPer_Numero_Comprobante varchar2(20):=null;
    Ln_num_comp_cierre             number:=0;
    lv_tipo_documento              varchar2(4);
    Ln_tiene_datos_Sucursal        number:=0;
    Lv_fecha_Inicial               varchar2(30):=null;
    Lv_fecha_Final                 varchar2(30):=null;
    Ln_numeronivel                 number:=0;
    Ln_Nivel                       number:=100;
  begin

       --Valida permisos
       p_valida_permisos_opciones(Ln_CodigoUsuario, --pn_codigo_usuario
                                  'Q_7CFRMCIERRE_ANUAL', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   Pv_Codigo_Error);
       if Pv_Codigo_Error is not null then 
          return;
       end if;
       --fin validacion permisos
       
    Ln_NuevoPerCodigo := Ln_PerCodigo + 1;
    Ln_fechaCierre   := '31/12/'||Ln_PerCodigo;
    Ln_fechaApertura := '01/01/'||Ln_NuevoPerCodigo;
    
    --para generar solo las sucursales q tienen datos
    begin
      select count(com_numero) into Ln_tiene_datos_Sucursal from con_detalle_comprobantes
      where per_codigo=Ln_PerCodigo
      and codigo_sucursal=Ln_CodigoSucursal
      and codigo_empresa=Ln_CodigoEmpresa
      and rownum<3;
    exception when no_data_found then
      Ln_tiene_datos_Sucursal := 0;
    end;  
    if Ln_tiene_datos_Sucursal > 0 then
        --saco el numero de comprobante con el q se va ha grabar el asiento de cierre
        begin
          select tip_doc_numero, tip_doc_parte_ini into Ln_num_comp_cierre, lv_tipo_documento 
          from con_tipodocumentos
          where  per_codigo      = Ln_PerCodigo
          and    tip_doc_codigo  = Ln_Tip_Doc_codigo 
          and    codigo_agencia  = Ln_CodigoAgencia
          and    codigo_sucursal = Ln_CodigoSucursal
          and    codigo_empresa  = Ln_CodigoEmpresa;
        exception when no_data_found then
           Pv_Codigo_Error := ('No puede continuar con el Cierre no existe el tipo de documento en el periodo actual...');
           RETURN;
        end;

        Lv_Numero_Comprobante := upper(lv_tipo_documento)||lpad(substr(Ln_num_comp_cierre,1,10),8,'0');
      --  Lv_NuevoPer_Numero_Comprobante := 'CD00000000';
        
        --Saco el periodo contable nuevo 
        begin
          select per_codigo into Ln_estado from con_periodos
          where  per_codigo = Ln_NuevoPerCodigo
          and    codigo_sucursal = Ln_CodigoSucursal
          and    codigo_empresa  = Ln_CodigoEmpresa;
        exception when no_data_found then
           Pv_Codigo_Error := ('No puede continuar con el Cierre porque no esta creado el Periodo.. Efectue la Apertura del Nuevo Perdiodo '||Ln_NuevoPerCodigo);
           RETURN;
        end;
        
        
        begin
          update con_tipodocumentos set tip_doc_numero = Ln_num_comp_cierre+1
          where  per_codigo      = Ln_PerCodigo
          and    tip_doc_codigo  = Ln_Tip_Doc_codigo 
          and    codigo_agencia  = Ln_CodigoAgencia
          and    codigo_sucursal = Ln_CodigoSucursal
          and    codigo_empresa  = Ln_CodigoEmpresa;
        exception when others then
           Pv_Codigo_Error := 'No puede continuar con el Cierre porque no existe la secuencia en el periodo actual..';
           rollback;
           return;
        end;
      --=====================================================================
      --=====================================================================
      --Asiento que se genera en el periodo actual
      --=====================================================================
      --=====================================================================

            begin
              INSERT INTO CON_CABECERA_COMPROBANTES
              SELECT
              Ln_Tip_Doc_codigo                   TIP_DOC_CODIGO,
              Ln_Mon_codigo                       MON_CODIGO,
              Lv_Numero_Comprobante               COM_NUMERO,
              'CIERRE DEL PERIODO'                COM_CONCEPTO,
              'CIERRE DEL PERIODO'                COM_FUENTE,
              Ln_CodigoUsuario                    COM_CONTABILIZADO,
              Ln_CodigoUsuario                    COM_REVISADO,
              '.'                                 COM_BENEFICIARIO,
              '.'                                 COM_FACTURA,
              0                                   BAN_CODIGO,
              '.'                                 COM_CHEQUE,
              '.'                                 CUE_NUMERO,
              '.'                                 COM_CLIPROV,
              'PROCESO CIERRE'                    COM_NOTRAN,
              to_date(Ln_fechaCierre,'dd/mm/yyyy') COM_FECHA,
              'M'                                 COM_ESTADO,
              Ln_PerCodigo                        PER_CODIGO,
              Ln_CodigoEmpresa                    CODIGO_EMPRESA,
              Ln_CodigoAgencia                    CODIGO_AGENCIA,
              Ln_CodigoSucursal                   CODIGO_SUCURSAL
              from dual;
            exception when others then
               Pv_Codigo_Error := 'Error... en la Cabecera.. Informe a Sistemas. Gracias.. '||sqlerrm;
               rollback;
               RETURN;
            end;  
          
          
              --coloco las cuentas inversas
              for c in (  SELECT
                          Lv_Numero_Comprobante COM_NUMERO,
                          Ln_Mon_codigo         MON_CODIGO,
                          0                     COM_REINGRESO,
                          3                     TIP_CUE_CODIGO,
                          TRIM(CODIGOM)         CUE_CODIGO,
                          'CIERRE DEL PERIODO'  COM_CONCEPTO,
                          CASE WHEN DEBITOM > CREDITOM THEN 'C' ELSE 'D' END COM_CRE_DEB,
                          ABS(DEBITOM-CREDITOM) COM_VALOR,
                          0                     COM_COMPROMISO,
                          0                     COM_DEVEN_GA,
                          0                     COM_DEVEN_IN,
                          0                     NUMERO_LINEA,
                          Ln_PerCodigo          PER_CODIGO,
                          Ln_CodigoEmpresa      CODIGO_EMPRESA,
                          Ln_CodigoAgencia      CODIGO_AGENCIA,
                          Ln_CodigoSucursal     CODIGO_SUCURSAL
                          FROM CON_BALGEN T, CON_PLAN P
                          WHERE TIPO IN(4,5)
                          AND   TRIM(T.CODIGOM) = TRIM(P.CUE_CODIGO)
                          AND   P.PER_CODIGO = Ln_PerCodigo
                          AND   P.CODIGO_SUCURSAL = Ln_CodigoSucursal
                          AND   P.CODIGO_EMPRESA  = Ln_CodigoEmpresa 
                          AND   P.CUE_GRUP_MOV    = 1
                          ORDER BY TIPO,CODIGOM )
              loop
                  BEGIN            
                        INSERT INTO CON_DETALLE_COMPROBANTES values
                        (c.COM_NUMERO,
                        c.MON_CODIGO,
                        c.COM_REINGRESO,
                        c.TIP_CUE_CODIGO,
                        TRIM(c.CUE_CODIGO),
                        c.COM_CONCEPTO,
                        c.COM_CRE_DEB,
                        nvl(c.COM_VALOR,0),
                        c.COM_COMPROMISO,
                        c.COM_DEVEN_GA,
                        c.COM_DEVEN_IN,
                        c.NUMERO_LINEA,
                        c.PER_CODIGO,
                        c.CODIGO_EMPRESA,
                        c.CODIGO_AGENCIA,
                        c.CODIGO_SUCURSAL);
                  exception when others then
                     Pv_Codigo_Error := 'Error... en la Detalle.. Informe a Sistemas. Gracias.. '||sqlerrm;
                     rollback;
                     return;
                  end;  
                        
              end loop;     
          
          --coloco la cuenta de utilidad o perdida
            begin
              INSERT INTO CON_DETALLE_COMPROBANTES
              SELECT
              Lv_Numero_Comprobante COM_NUMERO,
              Ln_Mon_codigo MON_CODIGO,
              0 COM_REINGRESO,
              3 TIP_CUE_CODIGO,
              CASE WHEN SUM(DEBITOM) > SUM(CREDITOM) THEN Ln_CuentaPerdida ELSE Ln_CuentaUtilidad END CUE_CODIGO,
              'CIERRE DEL PERIODO' COM_CONCEPTO,
              CASE WHEN SUM(DEBITOM) > SUM(CREDITOM) THEN 'D' ELSE 'C' END COM_CRE_DEB,
              nvl(ABS(SUM(DEBITOM)-SUM(CREDITOM)),0) COM_VALOR,
              0 COM_COMPROMISO,
              0 COM_DEVEN_GA,
              0 COM_DEVEN_IN,
              0 NUMERO_LINEA,
              Ln_PerCodigo PER_CODIGO,
              Ln_CodigoEmpresa CODIGO_EMPRESA,
              Ln_CodigoAgencia CODIGO_AGENCIA,
              Ln_CodigoSucursal CODIGO_SUCURSAL
              FROM CON_BALGEN T, CON_PLAN P
              WHERE TIPO IN(4,5)
              AND   TRIM(T.CODIGOM) = TRIM(P.CUE_CODIGO)
              AND   P.PER_CODIGO = Ln_PerCodigo
              AND   P.CODIGO_SUCURSAL = Ln_CodigoSucursal
              AND   P.CODIGO_EMPRESA  = Ln_CodigoEmpresa 
              AND   P.CUE_GRUP_MOV    = 1;
            exception when others then
               Pv_Codigo_Error := 'Error... en el Detalle.. Informe a Sistemas. Gracias.. '||sqlerrm;
               rollback;
               return;
            end;  
            
            insert into CON_COMP_EXENTOS_BALANCE VALUES (Lv_Numero_Comprobante,Ln_PerCodigo,'CIERRE DEL PERIODO',Ln_CodigoSucursal,Ln_CodigoEmpresa);
      --=====================================================================
      --=====================================================================
      --Asiento q se genera para el nuevo Periodo Contable
      --=====================================================================
      --=====================================================================

        Ln_num_comp_cierre :=0;
        
        begin
          select tip_doc_numero, tip_doc_parte_ini into Ln_num_comp_cierre, lv_tipo_documento 
          from con_tipodocumentos
          where  per_codigo      = Ln_NuevoPerCodigo
          and    tip_doc_codigo  = Ln_NuevoPer_Tip_Doc_Codigo 
          and    codigo_agencia  = Ln_CodigoAgencia
          and    codigo_sucursal = Ln_CodigoSucursal
          and    codigo_empresa  = Ln_CodigoEmpresa;
        exception when no_data_found then
           Pv_Codigo_Error := ('No puede continuar con el Cierre no existe el tipo de documento en el periodo nuevo...');
           RETURN;
        end;

        Lv_NuevoPer_Numero_Comprobante := upper(lv_tipo_documento)||lpad(substr(Ln_num_comp_cierre,1,10),8,'0');
        
        begin
          update con_tipodocumentos set tip_doc_numero = Ln_num_comp_cierre+1
          where  per_codigo      = Ln_NuevoPerCodigo
          and    tip_doc_codigo  = Ln_NuevoPer_Tip_Doc_Codigo 
          and    codigo_agencia  = Ln_CodigoAgencia
          and    codigo_sucursal = Ln_CodigoSucursal
          and    codigo_empresa  = Ln_CodigoEmpresa;
        exception when others then
           Pv_Codigo_Error := 'No puede continuar con el Cierre porque no existe la secuencia en el periodo actual..';
           rollback;
           return;
        end;


          begin                                                                     
            INSERT INTO CON_CABECERA_COMPROBANTES
            SELECT
            Ln_NuevoPer_Tip_Doc_Codigo         TIP_DOC_CODIGO,
            Ln_Mon_codigo                      MON_CODIGO,
            Lv_NuevoPer_Numero_Comprobante     COM_NUMERO,
            'SALDOS INICIALES'                 COM_CONCEPTO,
            'SALDOS INICIALES'                 COM_FUENTE,
            Ln_CodigoUsuario                   COM_CONTABILIZADO,
            Ln_CodigoUsuario                   COM_REVISADO,
            '.'                                COM_BENEFICIARIO,
            '.'                                COM_FACTURA,
            0                                  BAN_CODIGO,
            '.'                                COM_CHEQUE,
            '.'                                CUE_NUMERO,
            '.'                                COM_CLIPROV,
            'PROCESO SALDOS INICIALES'         COM_NOTRAN,
            to_date(Ln_fechaApertura,'dd/mm/yyyy') COM_FECHA,
            'M'                                COM_ESTADO,
            Ln_NuevoPerCodigo                  PER_CODIGO,
            Ln_CodigoEmpresa                   CODIGO_EMPRESA,
            Ln_CodigoAgencia                   CODIGO_AGENCIA,
            Ln_CodigoSucursal                  CODIGO_SUCURSAL
            from dual;
          exception when others then
             Pv_Codigo_Error := 'Error... en la Cabecera.. Informe a Sistemas. Gracias.. '||sqlerrm;
             rollback;
             return;
          end;  

          --coloco las cuentas inversas
          for d in (SELECT
                    Lv_NuevoPer_Numero_Comprobante COM_NUMERO,
                    Ln_Mon_codigo                  MON_CODIGO,
                    0                              COM_REINGRESO,
                    3                              TIP_CUE_CODIGO,
                    TRIM(CODIGOM)                  CUE_CODIGO,
                    'SALDOS INICIALES'             COM_CONCEPTO,
                    CASE WHEN DEBITOM > CREDITOM THEN 'D' ELSE 'C' END COM_CRE_DEB,
                    ABS(DEBITOM-CREDITOM)        COM_VALOR,
                    0                            COM_COMPROMISO,
                    0                            COM_DEVEN_GA,
                    0                            COM_DEVEN_IN,
                    0                            NUMERO_LINEA,
                    Ln_NuevoPerCodigo            PER_CODIGO,
                    Ln_CodigoEmpresa             CODIGO_EMPRESA,
                    Ln_CodigoAgencia             CODIGO_AGENCIA,
                    Ln_CodigoSucursal            CODIGO_SUCURSAL
                    FROM CON_BALGEN T, CON_PLAN P
                    WHERE TIPO IN(1,2,3,9)
                    AND   T.CODIGOM = P.CUE_CODIGO
                    AND   P.PER_CODIGO = Ln_PerCodigo
                    AND   P.CODIGO_SUCURSAL = Ln_CodigoSucursal
                    AND   P.CODIGO_EMPRESA  = Ln_CodigoEmpresa 
                    AND   P.CUE_GRUP_MOV    = 1
                    ORDER BY TIPO,CODIGOM )
          loop          
               begin        
                  INSERT INTO CON_DETALLE_COMPROBANTES values (d.COM_NUMERO,
                                                               d.MON_CODIGO,
                                                               d.COM_REINGRESO,
                                                               d.TIP_CUE_CODIGO,
                                                               TRIM(d.CUE_CODIGO),
                                                               d.COM_CONCEPTO,
                                                               d.COM_CRE_DEB,
                                                               nvl(d.COM_VALOR,0),
                                                               d.COM_COMPROMISO,
                                                               d.COM_DEVEN_GA,
                                                               d.COM_DEVEN_IN,
                                                               d.NUMERO_LINEA,
                                                               d.PER_CODIGO,
                                                               d.CODIGO_EMPRESA,
                                                               d.CODIGO_AGENCIA,
                                                               d.CODIGO_SUCURSAL);
              exception when others then
                 Pv_Codigo_Error := 'Error... en el Detalle.. Informe a Sistemas. Gracias.. '||sqlerrm;
                 rollback;
                 return;
              end;
          
          end loop;
                  
          --coloco la cuenta de utilidad o perdida
          begin
            INSERT INTO CON_DETALLE_COMPROBANTES
              SELECT
              Lv_NuevoPer_Numero_Comprobante  COM_NUMERO,
              Ln_Mon_codigo                   MON_CODIGO,
              0                               COM_REINGRESO,
              3                               TIP_CUE_CODIGO,
              CASE WHEN SUM(DEBITOM) > SUM(CREDITOM) THEN Ln_CuentaPerdida ELSE Ln_CuentaUtilidad END CUE_CODIGO,
              'SALDOS INICIALES'              COM_CONCEPTO,
              CASE WHEN SUM(DEBITOM) > SUM(CREDITOM) THEN 'D' ELSE 'C' END COM_CRE_DEB,
              nvl(ABS(SUM(DEBITOM)-SUM(CREDITOM)),0) COM_VALOR,
              0                               COM_COMPROMISO,
              0                               COM_DEVEN_GA,
              0                               COM_DEVEN_IN,
              0                               NUMERO_LINEA,
              Ln_NuevoPerCodigo               PER_CODIGO,
              Ln_CodigoEmpresa                CODIGO_EMPRESA,
              Ln_CodigoAgencia                CODIGO_AGENCIA,
              Ln_CodigoSucursal               CODIGO_SUCURSAL
              FROM CON_BALGEN T, CON_PLAN P
              WHERE TIPO IN(4,5)
              AND   TRIM(T.CODIGOM) = TRIM(P.CUE_CODIGO)
              AND   P.PER_CODIGO = Ln_PerCodigo
              AND   P.CODIGO_SUCURSAL = Ln_CodigoSucursal
              AND   P.CODIGO_EMPRESA  = Ln_CodigoEmpresa 
              AND   P.CUE_GRUP_MOV    = 1;
            exception when others then
               Pv_Codigo_Error := 'Error... en el detalle.. Informe a Sistemas. Gracias.. '||sqlerrm;
               rollback;
               return;
            end;  
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_Codigo_Error := Pv_Codigo_Error;
    rollback;
  end P_CIERRE_ANUAL;

  --============================================================
  --============================================================
     PROCEDURE P_GRABA_CAB_MAN_REPORTE(PV_REP_CODIGO           IN VARCHAR2,
                                       PV_REP_DESCRIPCION      IN VARCHAR2,
                                       PV_REP_COLUMNA1         IN VARCHAR2,
                                       PV_REP_COLUMNA2         IN VARCHAR2,
                                       PV_REP_COLUMNA3         IN VARCHAR2,
                                       PV_REP_COLUMNA4         IN VARCHAR2,
                                       PV_REP_TIPO             IN VARCHAR2,
                                       PV_PER_CODIGO           IN NUMBER,
                                       PV_CODIGO_EMPRESA       IN NUMBER) IS
    sNum           number;
    BEGIN
        select count(*) into sNum from CON_CABECERA_REPORTES where REP_CODIGO=PV_REP_CODIGO and PER_CODIGO=PV_PER_CODIGO and CODIGO_EMPRESA=PV_CODIGO_EMPRESA;
        if sNum=0 then
            insert into CON_CABECERA_REPORTES(REP_CODIGO,REP_DESCRIPCION,REP_COLUMNA1,REP_COLUMNA2,REP_COLUMNA3,
                                                REP_COLUMNA4,REP_TIPO,PER_CODIGO,CODIGO_EMPRESA) 
                                            values(PV_REP_CODIGO,PV_REP_DESCRIPCION,PV_REP_COLUMNA1,PV_REP_COLUMNA2,PV_REP_COLUMNA3,
                                                    PV_REP_COLUMNA4,PV_REP_TIPO,PV_PER_CODIGO,PV_CODIGO_EMPRESA);
        else
            update CON_CABECERA_REPORTES set REP_DESCRIPCION=PV_REP_DESCRIPCION,REP_COLUMNA1=PV_REP_COLUMNA1,REP_COLUMNA2=PV_REP_COLUMNA2,
                                                REP_COLUMNA3=PV_REP_COLUMNA3,REP_COLUMNA4=PV_REP_COLUMNA4,REP_TIPO=PV_REP_TIPO
            where REP_CODIGO=PV_REP_CODIGO and PER_CODIGO=PV_PER_CODIGO and CODIGO_EMPRESA=PV_CODIGO_EMPRESA;
        end if;
        delete from CON_DETALLE_REPORTES where REP_CODIGO=PV_REP_CODIGO and PER_CODIGO=PV_PER_CODIGO and CODIGO_EMPRESA=PV_CODIGO_EMPRESA;
    END;                                                     

    PROCEDURE P_GRABA_DET_MAN_REPORTE(PV_REP_CODIGO        IN VARCHAR2,
                                      PV_TIP_CUE_CODIGO    IN NUMBER,
                                      PV_CUE_CODIGO        IN VARCHAR2,
                                      PV_CUE_DESCRIPCION   IN VARCHAR2,
                                      PV_MON_CODIGO        IN NUMBER,
                                      PV_REP_COLUMNA       IN NUMBER,
                                      PV_REP_CON_VAL       IN NUMBER,
                                      PV_REP_VALOR_OBTIENE IN VARCHAR2,
                                      PV_REP_IMPRIME       IN VARCHAR2,
                                      PV_REP_ACUMULA       IN VARCHAR2,
                                      PV_REP_OPERACION     IN VARCHAR2,
                                      PV_NUMERO_LINEA      IN NUMBER,
                                      PV_PER_CODIGO        IN NUMBER,
                                      PV_CODIGO_EMPRESA    IN NUMBER) IS
    BEGIN
        insert into CON_DETALLE_REPORTES(REP_CODIGO,TIP_CUE_CODIGO,CUE_CODIGO,CUE_DESCRIPCION,MON_CODIGO,REP_COLUMNA,REP_CON_VAL,REP_VALOR_OBTIENE,
                                        REP_IMPRIME,REP_ACUMULA,REP_OPERACION,NUMERO_LINEA,PER_CODIGO,CODIGO_EMPRESA)
                                 values(PV_REP_CODIGO,PV_TIP_CUE_CODIGO,PV_CUE_CODIGO,PV_CUE_DESCRIPCION,PV_MON_CODIGO,PV_REP_COLUMNA,PV_REP_CON_VAL,
                                        PV_REP_VALOR_OBTIENE,PV_REP_IMPRIME,PV_REP_ACUMULA,PV_REP_OPERACION,PV_NUMERO_LINEA,PV_PER_CODIGO,PV_CODIGO_EMPRESA);
    END;                                       
    
   PROCEDURE P_LISTAR_MANT_REP(pn_codigoempresa in number,pn_codigo_periodo in number,pn_codigo_reporte IN VARCHAR2,
                                C_MATEREPORTECAB out ref_cursor,
                                C_MATEREPORTEDET out ref_cursor)  IS
   BEGIN
            if pn_codigo_reporte is null or length(pn_codigo_reporte)=0 then
                OPEN C_MATEREPORTECAB FOR
                select REP_CODIGO,REP_DESCRIPCION from CON_CABECERA_REPORTES where PER_CODIGO=pn_codigo_periodo and CODIGO_EMPRESA=pn_codigoempresa;
                OPEN C_MATEREPORTEDET FOR
                    select '' uno from dual;
            else
                OPEN C_MATEREPORTECAB FOR
                select * from CON_CABECERA_REPORTES where REP_CODIGO=pn_codigo_reporte and PER_CODIGO=pn_codigo_periodo and CODIGO_EMPRESA=pn_codigoempresa;
                OPEN C_MATEREPORTEDET FOR
                select cast(TIP_CUE_CODIGO as varchar2(20)) CODIGOTIPOCUENTA,
                    (select TIP_CUE_DESCRIPCION from CON_TIPO_CUENTAS 
                    where TIP_CUE_CODIGO=cd.TIP_CUE_CODIGO and PER_CODIGO=pn_codigo_periodo and 
                            CODIGO_EMPRESA=pn_codigoempresa and CODIGO_SUCURSAL=0) NOMBRETIPOCUENTA,
                    CUE_CODIGO NUMEROCUENTAPLAN,
                    (select CUE_DESCRIPCION from con_plan pl
                    where TIP_CUE_CODIGO=cd.TIP_CUE_CODIGO and MON_CODIGO=cd.MON_CODIGO and 
                        pl.CUE_CODIGO=cd.CUE_CODIGO and PER_CODIGO=pn_codigo_periodo and 
                        CODIGO_EMPRESA=pn_codigoempresa and CODIGO_SUCURSAL=0) NOMBRECUENTAPLAN,
                    CUE_DESCRIPCION CONCEPTO,cast(REP_COLUMNA as varchar2(20)) REP_COLUMNA,cast(REP_CON_VAL as varchar2(20)) REP_CON_VAL,
                    REP_VALOR_OBTIENE REP_VALOR_OBTIENE,REP_IMPRIME REP_IMPRIME,REP_ACUMULA REP_ACUMULA,
                    REP_OPERACION REP_OPERACION,cast(NUMERO_LINEA as varchar2(20)) NUMERO_LINEA 
                from CON_DETALLE_REPORTES cd 
                where REP_CODIGO=pn_codigo_reporte and PER_CODIGO=pn_codigo_periodo 
                        and CODIGO_EMPRESA=pn_codigoempresa
                order by cast(NUMERO_LINEA as number);
           end if;
            
   END;                               

   PROCEDURE P_GENERAR_REPORTE(pn_codigoempresa     IN NUMBER,
                               pn_codigo_sucursal   in VARCHAR2,
                               pd_fecha_inicial     in date,
                               pd_fecha_final       in date,
                               pn_codigo_periodo    IN NUMBER,
                               pn_codigo_reporte    IN VARCHAR2,
                               pn_codigo_usuario    in number,
                               pv_maquina           in varchar2,
                               C_RES_REPORTE out ref_cursor,
                               C_RES_REPORTE1 out ref_cursor) IS
   
   sCadena varchar2(2000);
   sTabla varchar2(2000);
   C_REPORTE ref_cursor;
   v_REP_CODIGO  varchar2(20);
   v_TIP_CUE_CODIGO number;
   v_CUE_CODIGO varchar2(30);
   v_MON_CODIGO number;
   v_PER_CODIGO number;
   v_CODIGO_EMPRESA number;
   v_Valor_optenido number(10,2);
   v_REP_VALOR_OBTIENE varchar2(3);
   v_REP_OPERACION  varchar2(20);
   v_REP_ACUMULA  varchar2(20);
   lv_Sucursal number;
   v1 varchar2(2);
   v2 varchar2(20);
   err_msg varchar2(200);
   BEGIN
      -- Call the procedure

      pk_contabilidad.p_balance_comprob('1', --CUENTA INICIAL
                                        '999999999', --CUENTA FINAL
                                        to_char(pd_fecha_inicial,'dd/mm/yyyy'),
                                        to_char(pd_fecha_final,'dd/mm/yyyy'),
                                        50, --nivel
                                        pn_codigo_periodo,
                                        pn_codigoempresa,
                                        pn_codigo_sucursal,
                                        pn_codigo_usuario,
                                        pv_maquina,
                                        'G', --grupo o movimiento
                                        'S',
                                        c_reporte,
                                        c_reporte);
                             
      delete from TMP_BALANCE_COMPROB where codigo_usuario=pn_codigo_usuario and MAQUINA=pv_maquina;
      insert into TMP_BALANCE_COMPROB                                                                                
      select * from (
              select distinct Pv_maquina MAQUINA, pn_codigo_usuario CODIGO_USUARIO,
              CUE_CODIGO,CUE_DESCRIPCION,CUE_GRUP_MOV,0.00 SID,0.00 SIA,0.00 MOV_DEBITOS,
              0.00 MOV_CREDITOS,0.00 SALDO
              FROM CON_PLAN WHERE PER_CODIGO=pn_codigo_periodo
              and cue_codigo not in (select codigom from con_balcom_rep where ID=Pv_maquina)
              union
              select ID,pn_codigo_usuario CODIGO_USUARIO,
              codigom codigo,cue_descripcion,
              cue_grup_mov GRUPO_MOV,SIDEUDM SALDO_INICIAL_DEUDOR,
              SIACREM SALDO_INICIAL_ACREEDOR,FLDEUDM MOV_DEBITOS, FLACREM MOV_CREDITOS,
              ABS(CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) > 0 THEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) ELSE 0 END -
              CASE WHEN (SIDEUDM - SIACREM + FLDEUDM - FLACREM) < 0 THEN abs((SIDEUDM - SIACREM + FLDEUDM - FLACREM)) ELSE 0 END) SALDO 
              from con_balcom_rep b, con_plan p 
              where codigom=cue_codigo and p.per_codigo=pn_codigo_periodo 
              AND ID=pv_maquina 
          ) resultado order by cue_codigo;
      COMMIT;
      
      if pn_codigo_sucursal is null or length(pn_codigo_sucursal)=0 then
        lv_Sucursal:='99';
     else
        lv_Sucursal:=pn_codigo_sucursal;
     end if;
      sTabla:= 'tmp_' || pn_codigo_usuario||'_rpt_'||pn_codigo_reporte||'_'||lv_Sucursal||'_'||pn_codigoempresa;
      sCadena:='drop table '||sTabla;
      begin
        EXECUTE IMMEDIATE sCadena;
      exception when others then
        NULL;
      end;
      BEGIN
      sCadena:='create table '||sTabla||' as '||
                'SELECT D.PER_CODIGO,D.CODIGO_EMPRESA,D.REP_CODIGO,D.NUMERO_LINEA,D.TIP_CUE_CODIGO,D.CUE_CODIGO,D.MON_CODIGO,D.CUE_DESCRIPCION,
                        D.REP_COLUMNA,D.REP_CON_VAL,D.REP_VALOR_OBTIENE,D.REP_IMPRIME,D.REP_ACUMULA,D.REP_OPERACION,0 VALOR
                 FROM CON_detalle_REPORTES d
                 WHERE D.REP_CODIGO='''||pn_codigo_reporte||''' and D.CODIGO_EMPRESA='||pn_codigoempresa||' and D.PER_CODIGO='||pn_codigo_periodo||
                'order by cast(D.NUMERO_LINEA as number)';
        -- DBMS_OUTPUT.PUT_LINE(sCadena);
        EXECUTE IMMEDIATE sCadena;      
        sCadena:='select PER_CODIGO,CODIGO_EMPRESA,REP_CODIGO,TIP_CUE_CODIGO,CUE_CODIGO,MON_CODIGO,REP_VALOR_OBTIENE,REP_OPERACION,REP_ACUMULA
                  from ' || sTabla ||' where cue_codigo<>''.'' and cue_codigo>length(trim(cue_codigo))';
        OPEN C_REPORTE FOR sCadena;
        loop
            FETCH C_REPORTE INTO v_PER_CODIGO,v_CODIGO_EMPRESA,v_REP_CODIGO,v_TIP_CUE_CODIGO,v_CUE_CODIGO,v_MON_CODIGO,v_REP_VALOR_OBTIENE,
                                    v_REP_OPERACION,v_REP_ACUMULA;
            EXIT WHEN C_REPORTE%NOTFOUND ;
                if v_REP_VALOR_OBTIENE='D' then
                    select MOV_DEBITOS into v_Valor_optenido from TMP_BALANCE_COMPROB  
                        where codigo_usuario=pn_codigo_usuario and maquina=pv_maquina and
                                cue_codigo=v_CUE_CODIGO;
                end if;
                if v_REP_VALOR_OBTIENE='C' then
                    select MOV_CREDITOS into v_Valor_optenido from TMP_BALANCE_COMPROB  
                        where codigo_usuario=pn_codigo_usuario and maquina=pv_maquina and
                                cue_codigo=v_CUE_CODIGO;
                end if;
                if v_REP_VALOR_OBTIENE='S' then
                    select saldo into v_Valor_optenido from TMP_BALANCE_COMPROB  
                        where codigo_usuario=pn_codigo_usuario and maquina=pv_maquina and
                                cue_codigo=v_CUE_CODIGO;
                end if;
                sCadena:='update '||sTabla||' set valor='||v_Valor_optenido||
                        ' where PER_CODIGO='||v_PER_CODIGO||' and CODIGO_EMPRESA='||v_CODIGO_EMPRESA||' and 
                            REP_CODIGO='''||v_REP_CODIGO||''' and TIP_CUE_CODIGO='||v_TIP_CUE_CODIGO||' and 
                            CUE_CODIGO='''||v_CUE_CODIGO||''' and MON_CODIGO='||v_MON_CODIGO;
                 --DBMS_OUTPUT.PUT_LINE(sCadena);
                EXECUTE IMMEDIATE sCadena;    
                v1:= SUBSTR(v_REP_OPERACION,1,1);
                v2:= SUBSTR(v_REP_OPERACION,2);
                if v1='+' then
                    sCadena:='update '||sTabla||' set valor=valor+'||v_Valor_optenido||
                        ' where PER_CODIGO='||v_PER_CODIGO||' and CODIGO_EMPRESA='||v_CODIGO_EMPRESA||' and 
                            REP_CODIGO='''||v_REP_CODIGO||''' and TIP_CUE_CODIGO='||v_TIP_CUE_CODIGO||' and 
                            REP_ACUMULA='''||v2||''' and MON_CODIGO='||v_MON_CODIGO;
                end if;
                if v1='-' then
                    sCadena:='update '||sTabla||' set valor=valor-'||v_Valor_optenido||
                        ' where PER_CODIGO='||v_PER_CODIGO||' and CODIGO_EMPRESA='||v_CODIGO_EMPRESA||' and 
                            REP_CODIGO='''||v_REP_CODIGO||''' and TIP_CUE_CODIGO='||v_TIP_CUE_CODIGO||' and 
                            REP_ACUMULA='''||v2||''' and MON_CODIGO='||v_MON_CODIGO;
                end if;
                if v1='*' then
                    sCadena:='update '||sTabla||' set valor=valor*'||v_Valor_optenido||
                        ' where PER_CODIGO='||v_PER_CODIGO||' and CODIGO_EMPRESA='||v_CODIGO_EMPRESA||' and 
                            REP_CODIGO='''||v_REP_CODIGO||''' and TIP_CUE_CODIGO='||v_TIP_CUE_CODIGO||' and 
                            REP_ACUMULA='''||v2||''' and MON_CODIGO='||v_MON_CODIGO;
                end if;
                if v1='/' then
                    sCadena:='update '||sTabla||' set valor=valor/'||v_Valor_optenido||
                        ' where PER_CODIGO='||v_PER_CODIGO||' and CODIGO_EMPRESA='||v_CODIGO_EMPRESA||' and 
                            REP_CODIGO='''||v_REP_CODIGO||''' and TIP_CUE_CODIGO='||v_TIP_CUE_CODIGO||' and 
                            REP_ACUMULA='''||v2||''' and MON_CODIGO='||v_MON_CODIGO;
                end if;
                    
                EXECUTE IMMEDIATE sCadena;    
                --DBMS_OUTPUT.PUT_LINE('operador '||v1||' acumula '||v2);
        end loop;
        commit;
        sCadena:='select PER_CODIGO,CODIGO_EMPRESA,REP_CODIGO,TIP_CUE_CODIGO,CUE_CODIGO,MON_CODIGO,valor,REP_OPERACION,REP_ACUMULA
                  from ' || sTabla ||' where cue_codigo=''.'' or length(trim(cue_codigo))=0';
       --DBMS_OUTPUT.PUT_LINE(
       
        OPEN C_REPORTE FOR sCadena;
        loop
            FETCH C_REPORTE INTO v_PER_CODIGO,v_CODIGO_EMPRESA,v_REP_CODIGO,v_TIP_CUE_CODIGO,v_CUE_CODIGO,v_MON_CODIGO,v_Valor_optenido,
                                    v_REP_OPERACION,v_REP_ACUMULA;
            EXIT WHEN C_REPORTE%NOTFOUND ;
            
                v1:= SUBSTR(v_REP_OPERACION,1,1);
                v2:= SUBSTR(v_REP_OPERACION,2);
                sCadena:=null;
                if v1='+' then
                    sCadena:='update '||sTabla||' set valor=valor+'||v_Valor_optenido||
                        ' where PER_CODIGO='||v_PER_CODIGO||' and CODIGO_EMPRESA='||v_CODIGO_EMPRESA||' and 
                            REP_CODIGO='''||v_REP_CODIGO||''' and TIP_CUE_CODIGO='||v_TIP_CUE_CODIGO||' and 
                            REP_ACUMULA='''||v2||''' and MON_CODIGO='||v_MON_CODIGO;
                end if;
                if v1='-' then
                    sCadena:='update '||sTabla||' set valor=valor-'||v_Valor_optenido||
                        ' where PER_CODIGO='||v_PER_CODIGO||' and CODIGO_EMPRESA='||v_CODIGO_EMPRESA||' and 
                            REP_CODIGO='''||v_REP_CODIGO||''' and TIP_CUE_CODIGO='||v_TIP_CUE_CODIGO||' and 
                            REP_ACUMULA='''||v2||''' and MON_CODIGO='||v_MON_CODIGO;
                end if;
                if v1='*' then
                    sCadena:='update '||sTabla||' set valor=valor*'||v_Valor_optenido||
                        ' where PER_CODIGO='||v_PER_CODIGO||' and CODIGO_EMPRESA='||v_CODIGO_EMPRESA||' and 
                            REP_CODIGO='''||v_REP_CODIGO||''' and TIP_CUE_CODIGO='||v_TIP_CUE_CODIGO||' and 
                            REP_ACUMULA='''||v2||''' and MON_CODIGO='||v_MON_CODIGO;
                end if;
                if v1='/' then
                    sCadena:='update '||sTabla||' set valor=valor/'||v_Valor_optenido||
                        ' where PER_CODIGO='||v_PER_CODIGO||' and CODIGO_EMPRESA='||v_CODIGO_EMPRESA||' and 
                            REP_CODIGO='''||v_REP_CODIGO||''' and TIP_CUE_CODIGO='||v_TIP_CUE_CODIGO||' and 
                            REP_ACUMULA='''||v2||''' and MON_CODIGO='||v_MON_CODIGO;
                end if;
                if sCadena is not null then
                    EXECUTE IMMEDIATE sCadena;    
                    DBMS_OUTPUT.PUT_LINE('operador '||v1||' acumula '||v2|| ' sql '||sCadena);
                end if;
                
        end loop;

        commit;
        
      --sCadena:='select TIP_CUE_CODIGO,CUE_CODIGO,CUE_DESCRIPCION,rep_columna,rep_imprime,valor from ' || sTabla;
      sCadena:='select TIP_CUE_CODIGO,CUE_CODIGO,CUE_DESCRIPCION,rep_columna,valor from ' || sTabla ||
                ' where rep_imprime=''S''';
      OPEN C_RES_REPORTE FOR sCadena;
      sCadena:='select REP_DESCRIPCION from CON_CABECERA_REPORTES where REP_CODIGO='''||pn_codigo_reporte||'''' ;
      OPEN C_RES_REPORTE1 FOR sCadena;
     EXCEPTION
        WHEN OTHERS THEN
        err_msg := substr(SQLERRM, 1, 200);
        OPEN C_RES_REPORTE FOR select err_msg from dual;
        OPEN C_RES_REPORTE1 FOR select sCadena from dual;
     END;
     
   END;      

   --- GRABA LA CONCILIACION BANCARIA   
   PROCEDURE P_GRABA_CAB_CONCILIA(pn_codigo_usuario         IN NUMBER,
                                  pn_codigo_empresa          IN NUMBER,
                                  pn_codigo_sucursal        in number,
                                  pn_codigo_agencia         in number,
                                  pd_fecha_inicial          in date,
                                  pd_fecha_final            in date,
                                  PV_CUE_CODIGO             in varchar,
                                  PV_DESCRIPCION_CUENTA     in varchar,
                                  PN_SALDO_INICIAL          IN NUMBER,
                                  PN_SALDO_FIN_EST_CUE      IN NUMBER,
                                  PN_TOTCHEQ_MES_ANT_NO_COB IN NUMBER,
                                  PN_TOT_DEP_MES_ANT_NO_REG IN NUMBER,
                                  PN_DEPOSITOS_REG          IN NUMBER,
                                  PN_CHEQUES_COB            IN NUMBER,
                                  PN_DEPOSITOS_NO_REG       IN NUMBER,
                                  PN_CHEQUES_NO_COB         IN NUMBER,
                                  PN_SALDO_FIN_REG          IN NUMBER,
                                  PN_VALOR_CONCILIADO       IN NUMBER,
                                  pn_numero_conciliacion    IN OUT NUMBER,
                                  PV_ERROR                  OUT VARCHAR2)
    IS 
         ln_numero_conciliacion number:=0;
    BEGIN
          pv_error:=null;           
          -- tomamos la secuencia de la conciliacion.
          IF pn_numero_conciliacion=0 THEN 
              select nvl(max(numero_conciliacion),0)+1
              into ln_numero_conciliacion
              from con_cabecera_conciliacion;
          else
              ln_numero_conciliacion:=pn_numero_conciliacion;
              delete from con_detalle_conciliacion where numero_conciliacion=ln_numero_conciliacion;
              delete from con_cabecera_conciliacion where numero_conciliacion=ln_numero_conciliacion;
          END IF;
                    
          -- graba la cabecera de la conciliacion
          insert into con_cabecera_conciliacion
            (codigo_empresa, codigo_agencia, codigo_sucursal, numero_conciliacion, fecha_inicial, fecha_final, cue_codigo, descripcion_cuenta, saldo_inicial, saldo_fin_est_cue, totcheq_mes_ant_no_cob, tot_dep_mes_ant_no_reg, depositos_reg, 
             cheques_cob, depositos_no_reg, cheques_no_cob, saldo_fin_reg, valor_conciliado, codigo_usuario, fecha_hora_sistema)
          values
            (PN_codigo_empresa, PN_codigo_agencia, PN_codigo_sucursal, ln_numero_conciliacion, pd_fecha_inicial, pd_fecha_final, pv_cue_codigo, 
            PV_descripcion_cuenta, PN_saldo_inicial, PN_saldo_fin_est_cue, PN_totcheq_mes_ant_no_cob, PN_tot_dep_mes_ant_no_reg, 
            PN_depositos_reg, PN_cheques_cob, PN_depositos_no_reg, PN_cheques_no_cob, PN_saldo_fin_reg, PN_valor_conciliado, PN_codigo_usuario, SYSDATE);
            pn_numero_conciliacion:=ln_numero_conciliacion;
     EXCEPTION
     WHEN OTHERS THEN
        PV_ERROR:='Ha ocurrido un error '||sqlerrm;
        ROLLBACK;
        return;
     END;

    ---
    PROCEDURE P_GRABA_DET_CONCILIA(pn_numero_conciliacion   IN NUMBER,
                                  pv_com_numero             IN VARCHAR2,
                                  PN_mon_codigo             IN NUMBER,
                                  PD_com_fecha              IN DATE,
                                  PV_cue_codigo             IN VARCHAR2,
                                  PV_com_concepto           IN VARCHAR2,
                                  PV_che_dep                IN VARCHAR2,
                                  PN_DEBITO                 IN NUMBER,
                                  PN_CREDITO                IN NUMBER,
                                  PN_SALDO                  IN NUMBER,
                                  PV_COM_ESTADO             IN VARCHAR2,
                                  PV_REGISTRADO_BANCO       IN VARCHAR2,
                                  PV_ERROR                  OUT VARCHAR2
                                  )
     IS 
     BEGIN
          pv_error:=null;
          
          insert into con_detalle_conciliacion
            (numero_conciliacion, com_numero, mon_codigo, com_fecha, cue_codigo, 
            com_concepto, che_dep, debito, credito, saldo, com_estado, registrado_banco)
          values
            (pn_numero_conciliacion, PV_com_numero, PN_mon_codigo, PD_com_fecha, Pv_cue_codigo, 
            PV_com_concepto, Pv_che_dep, PN_debito, PN_credito, PN_saldo, PV_com_estado, PV_registrado_banco);
     EXCEPTION
     WHEN OTHERS THEN
        PV_ERROR:='Ha ocurrido un error '||sqlerrm;
        ROLLBACK;
        return;
     END;
    PROCEDURE P_CONSULTA_CONCILIACION(pn_numero_conciliacion    IN NUMBER,
                                      C_CABECERA_CONCILIA       OUT ref_cursor,
                                      C_DETALLE_CONCILIA        OUT ref_cursor,
                                      PV_ERROR                  OUT VARCHAR2)
    IS
    BEGIN
      OPEN C_CABECERA_CONCILIA FOR
        select codigo_empresa, codigo_agencia, codigo_sucursal, numero_conciliacion, fecha_inicial, fecha_final, 
        cue_codigo, descripcion_cuenta, saldo_inicial, saldo_fin_est_cue, totcheq_mes_ant_no_cob, tot_dep_mes_ant_no_reg, 
        depositos_reg, cheques_cob, depositos_no_reg, cheques_no_cob, saldo_fin_reg, valor_conciliado, codigo_usuario, 
        fecha_hora_sistema 
        from con_cabecera_conciliacion
        where numero_conciliacion=pn_numero_conciliacion;        
      
      OPEN C_DETALLE_CONCILIA FOR
        SELECT cue_codigo, com_fecha, com_numero, 
               che_dep com_cheque, 
               debito, credito, saldo, com_estado,com_concepto com_concepto,
               registrado_banco r,numero_conciliacion,mon_codigo
               from con_detalle_conciliacion
               where numero_conciliacion=pn_numero_conciliacion;
  
     EXCEPTION
     WHEN OTHERS THEN
        PV_ERROR:='Ha ocurrido un error '||sqlerrm;
        ROLLBACK;
        return;
    END;                                      

    PROCEDURE P_LISTA_CONCILIACION(C_LISTA_CONCILIA          OUT ref_cursor,
                                      PV_ERROR                  OUT VARCHAR2)
    IS
    BEGIN
      OPEN C_LISTA_CONCILIA FOR
      select  numero_conciliacion,fecha_hora_sistema, fecha_inicial, fecha_final,codigo_usuario ,
      (select usu_apellidos || ' ' usu_nombres  from sifv_usuarios_sistema u 
        where u.CODIGO_USUARIO=c.CODIGO_USUARIO and U.CODIGO_EMPRESA=c.CODIGO_EMPRESA and U.CODIGO_SUCURSAL=C.CODIGO_SUCURSAL and 
                U.CODIGO_AGENCIA=C.CODIGO_AGENCIA) usuario_elabora
      from con_cabecera_conciliacion c
      order by numero_conciliacion;

    EXCEPTION
    WHEN OTHERS THEN
        PV_ERROR:='Ha ocurrido un error '||sqlerrm;
        ROLLBACK;
        return;
    END;                                      

    PROCEDURE P_CHEQUES_NO_REG_CONCI(pn_numero_conciliacion   IN NUMBER,
                                     C_CHEQ_NO_CONCILIA          OUT ref_cursor)
    IS
    BEGIN
        OPEN C_CHEQ_NO_CONCILIA FOR
             select dc.com_fecha,dc.com_numero,dc.com_concepto,dc.che_dep,dc.credito valor,com_beneficiario
             from con_detalle_conciliacion  dc,con_cabecera_comprobantes  cc  
             where dc.numero_conciliacion=pn_numero_conciliacion and dc.com_numero=cc.com_numero and 
                   cc.COM_estado<>'A' AND CREDITO<>0 AND REGISTRADO_BANCO=0
             ORDER BY DC.COM_FECHA ;    
    END;

    PROCEDURE P_ACT_RETEN_EN_COMPRA (pv_codigo_compra IN varchar2,
                                    PV_numero_fact_comp in varchar2,
                                    pv_error OUT varchar2)
    IS
        ln_numero_ret               VARCHAR2(20):=NULL;
        ln_ret_periodo              number:=0;
        ln_codigoempresa            number:=0;
        ln_codigosucursal           number:=0;
        ln_codigoagencia            number:=0;
        LN_valor_RI                 NUMBER:=0;
        LN_valor_RF                 NUMBER:=0;
    BEGIN

      BEGIN
        SELECT ret_numero, PER_CODIGO, codigo_empresa,codigo_sucursal,codigo_agencia
        into ln_numero_ret, ln_ret_periodo, ln_codigoempresa, ln_codigosucursal,ln_codigoagencia
        FROM CON_CABECERA_RETENCIONES
        WHERE COM_NUMERO=PV_numero_fact_comp --'001001453535354'
        AND CCOM_DOCUMENTO=pv_codigo_compra;
      EXCEPTION
      WHEN NO_DATA_FOUND THEN
          ln_valor_rf:=0;
          LN_valor_RI:=0;
      WHEN OTHERS THEN 
          PV_ERROR:='No se actualizo los valores de retencion en la compra...' || pv_codigo_compra ||' ' || PV_numero_fact_comp || sqlerrm;
          return;
      END;

      SELECT NVL(SUM(round(ret_base*(ret_porcentaje/100),2)),0)
      INTO LN_valor_RF
      FROM CON_DETALLE_RETENCIONES
      where ret_numero=ln_numero_ret
      and CODIGO_SUCURSAL=ln_codigosucursal
      and CODIGO_AGENCIA=ln_codigoagencia
      and PER_CODIGO=ln_ret_periodo
      and CODIGO_EMPRESA=ln_codigoempresa
      AND RET_TIPO='RF';

      SELECT NVL(SUM(round(ret_base*(ret_porcentaje/100),2)),0)
      INTO LN_valor_RI
      FROM CON_DETALLE_RETENCIONES
      where ret_numero=ln_numero_ret
      and CODIGO_SUCURSAL=ln_codigosucursal
      and CODIGO_AGENCIA=ln_codigoagencia
      and PER_CODIGO=ln_ret_periodo
      and CODIGO_EMPRESA=ln_codigoempresa
      and RET_TIPO='RI';

      UPDATE Comp_Cabecera_Compras
      SET ccom_retiva=nvl(LN_valor_RI,0),
      ret_valor_iva=nvl(LN_valor_RI,0),
      ccom_retfue=nvl(LN_valor_RF,0),
      ret_valor_fuente=nvl(LN_valor_RF,0)
      WHERE CCOM_DOCUMENTO=pv_codigo_compra;
 
      --ACTUALIZA EL SALDO DE LA COMPRA
      UPDATE COMP_CABECERA_COMPRAS
      SET CCOM_SALDO_COMPRA=CCOM_TOTAL-(ret_valor_iva+ret_valor_fuente)
      WHERE CCOM_DOCUMENTO=pv_codigo_compra;

    EXCEPTION
    WHEN OTHERS THEN
        PV_ERROR:='Err. Actualiza retencion en compra: '||sqlerrm;
        return;
    END P_ACT_RETEN_EN_COMPRA;
 --===========================================================================
--===========================================================================

    PROCEDURE P_GUARDAR_DET_COMPROB_OFI(pn_identificador   IN NUMBER,
                                        Pv_opcion              IN VARCHAR2,
                                        Pv_primera_vez         IN VARCHAR2,
                                        pv_com_numero          IN VARCHAR2,
                                        pn_mon_codigo          IN NUMBER,
                                        pv_cue_codigo          IN VARCHAR2,
                                        pv_com_concepto        IN VARCHAR2,
                                        pn_com_valor           IN NUMBER,
                                        pn_numero_linea        IN NUMBER,
                                        pn_per_codigo          IN NUMBER,
                                        pn_codigo_sucursal     IN NUMBER,
                                        pn_codigo_usuario      IN NUMBER,
                                        pv_CodigoError         out varchar2)
    IS 
      ln_identificador    number;                              
    BEGIN
      if Pv_opcion<>'N' then --N=nuevo sino modifica
         if pv_primera_vez='S' Then
            delete 
            from con_detalle_comprob_ofi 
            where identificador=pn_identificador
            and com_numero=pv_com_numero
            and codigo_sucursal=pn_codigo_sucursal;
         end if;
      end if;
      
      begin
        insert into CON_DETALLE_COMPROB_OFI 
        values(pn_identificador,--   NUMBER not null,
              pv_com_numero,--      VARCHAR2(15) not null,
              pn_mon_codigo,--      NUMBER(2) not null,
              pv_cue_codigo,--      VARCHAR2(30) not null,
              pv_com_concepto,--    VARCHAR2(200) not null,
              pn_com_valor,--       NUMBER(12,2) not null,
              pn_numero_linea,--    NUMBER(10) not null,
              pn_per_codigo,--      NUMBER(4) not null,
              pn_codigo_sucursal,
              sysdate,
              pn_codigo_usuario
              );-- NUMBER(4) not null);
      exception when others then
        pv_CodigoError:='PK_CONTABILIDAD.P_GUARDAR_DET_COMPROB_OFI<br>Error al tratar de insertar datos  en la Tabla: --CON_DETALLE_COMPROB_OFI--' || sqlerrm;
        return;
      end;  
      
    EXCEPTION WHEN OTHERS THEN 
      Pv_CodigoError:='PK_CONTABILIDAD.P_GUARDAR_DET_COMPROB_OFI<br>Error general. ' || sqlerrm;
      return;       
    END P_GUARDAR_DET_COMPROB_OFI;
 
--===============================================================================
--===============================================================================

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

  --======================================================================
  --======================================================================
  PROCEDURE P_LISTA_RETENCIONES_PROV (pn_per_codigo         IN numeric,
                                      pn_codigo_empresa     IN numeric,
                                      pn_codigo_sucursal    IN numeric,
                                      pv_tipo_ret           IN varchar2,
                                      C_TIPORETENCION       OUT ref_cursor) 
  IS
  BEGIN
    OPEN C_TIPORETENCION FOR
      select ctr.*, ctr.ret_clase||' - '||ctr.ret_descripcion descripcion from con_tipo_retenciones ctr
      where per_codigo=pn_per_codigo 
      and codigo_empresa=pn_codigo_empresa 
      and codigo_sucursal=pn_codigo_sucursal 
      and ret_tipo=pv_tipo_ret;
  END;                            

  --======================================================================
  --======================================================================
  PROCEDURE P_GUARDA_COMPROB_NO_DEDUCIBLE (pv_com_numero            in varchar2,
                                           pv_gasto_no_deducible    in varchar2,
                                           pn_codigo_empresa        in number,
                                           pn_codigo_agencia        in number,
                                           pn_codigo_sucursal       in number,
                                           pn_codigo_usuario        in number,
                                           pv_nombre_maquina        in varchar2,
                                           pn_per_codigo            in number,
                                           pv_error                 out varchar2) 
  IS
     ln_existe          number:=0;
     ln_cod_comp_gnd    number:=0;
  BEGIN
    select count(*)
    into ln_existe
    from CON_COMPROB_GASTOS_NO_DEDUCIBLES
    where com_numero = pv_com_numero
    and codigo_sucursal = pn_codigo_sucursal
    and per_codigo = pn_per_codigo;
    
    if ln_existe = 0 then
      begin
        select nvl(max(cod_comp_gnd),0)+1
        into ln_cod_comp_gnd
        from CON_COMPROB_GASTOS_NO_DEDUCIBLES;
        
        insert into CON_COMPROB_GASTOS_NO_DEDUCIBLES
        values(pv_com_numero,--         VARCHAR2(15) not null,
               pv_gasto_no_deducible,-- VARCHAR2(1),
               pn_codigo_empresa,--     NUMBER(4),
               pn_codigo_agencia,--     NUMBER(4),
               pn_codigo_sucursal,--    NUMBER(4),
               pn_codigo_usuario,--     NUMBER(5),
               pv_nombre_maquina,--     VARCHAR2(200),
               sysdate,-- fecha_sistema      DATE
               pn_per_codigo,
               ln_cod_comp_gnd
               );
      exception when others then
        pv_error:='Exception BD INSERT Gastos no Deducibles: ' || sqlerrm;
        return;
      end;
    else
      begin
        update CON_COMPROB_GASTOS_NO_DEDUCIBLES
        set gasto_no_deducible = pv_gasto_no_deducible
        where com_numero = pv_com_numero
        and codigo_sucursal = pn_codigo_sucursal
        and per_codigo = pn_per_codigo;
      exception when others then
        pv_error:='Exception BD UPDATE Gastos no Deducibles: ' || sqlerrm;
        return;
      end;
    end if;      
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD GENERAL GUARDAR COMPROB GASTOS NO DEDUCIBLES: ' || sqlerrm;
  END P_GUARDA_COMPROB_NO_DEDUCIBLE;                            
    
END PK_CONTABILIDAD;
/
