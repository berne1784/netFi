CREATE OR REPLACE package COOPCREA.PK_TARJETAS_CREDITO is

  -- Author  : PATRICIO VILLALTA
  -- Created : 22/2/2021 16:40:34
  -- Purpose : 
  TYPE ref_cursor IS REF CURSOR;   
  --===============================================================
  --===============================================================
  PROCEDURE P_OBTENER_CREDENCIALES(pn_codigo          in number,
                                   C_DATOS            out ref_cursor,
                                   pv_error           out varchar2);
                                   
  --===============================================================
  --===============================================================
  PROCEDURE P_GRABAR_TRANSA_AVANCES(pv_accion                     in varchar2,
                                    pv_Id_numero_tarjeta          in varchar2,
                                    pn_valor                      in number,
                                    pv_numero_autorizacion        in varchar2,
                                    pn_codigo_empresa             in number,
                                    pn_codigo_sucursal            in number,
                                    pn_codigo_agencia             in number,
                                    pn_codigo_usuario             in number,
                                    pv_codigo_maquina             in varchar2,
                                    pv_estado                     in varchar2,
                                    pv_observaciones_modifica     in varchar2,
                                    pv_num_auto_modifica          in varchar2,
                                    pv_forma_pago                 in varchar2,
                                    pn_plazo                      in number,
                                    pn_id                         out number,
                                    pv_error                      out varchar2,
                                    pn_tasa_nominal               IN NUMBER,
                                    pn_codigo_canal       IN number default 4);
  
  --===============================================================
  --===============================================================
  PROCEDURE P_ACTUALIZA_AVANCES(pv_accion                     in varchar2,
                                pn_id                         in number,                              
                                pv_numero_autorizacion        in varchar2,
                                pv_num_auto_modifica          in varchar2,
                                pv_error                      out varchar2);
                                    
                                    
  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_TRANSA_AVANCES(pn_codigo_usuario  in number,
                                   C_DATOS            out ref_cursor,
                                   pv_error           out varchar2);
                                    
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_SOCIO(pn_codigo_socio     in number,
                          pn_codigo_empresa   in number,
                          C_DATOS             out ref_cursor,
                          pv_error            out varchar2);

  --===============================================================
  --===============================================================                                   
  PROCEDURE P_OBTIENE_CUENTAS(Pn_CodigoSocio   in number,
                              C_CUENTAS     out REF_CURSOR,
                              pv_error         out varchar2);
                              
  --===============================================================
  --===============================================================                                   
  PROCEDURE P_OBTIENE_CREDENCIALES_FTP(C_CREDENCIALES  out REF_CURSOR,
                                      pv_error         out varchar2);
                                      
  --===============================================================
  --===============================================================
  PROCEDURE P_GRABAR_CONTA_NEW_CAB(pv_accion                       in varchar2,
                                   pv_tipo_contable                in varchar2,
                                   pv_secuencial_asiento_contable  in varchar2,
                                   pv_codigo_empresa               in varchar2,
                                   pv_fecproc_asiento_contable     in varchar2,
                                   pv_codigo_oficina_destino       in varchar2,
                                   pv_codigo_area_destino          in varchar2,
                                   pv_fecha_actual                 in varchar2,
                                   pv_codigo_usuario               in varchar2,
                                   pv_descrip_asiento_contable     in varchar2,
                                   pv_campo_libre                  in varchar2,
                                   pv_numreg_asiento_contable      in varchar2,
                                   pn_total_debito                 in number,
                                   pn_total_credito                in number,
                                   pv_campo_libre1                 in varchar2,
                                   pv_campo_libre2                 in varchar2,
                                   pv_campo_libre3                 in varchar2,
                                   pv_tipo_documento               in varchar2,
                                   pv_campo_libre4                 in varchar2,
                                   pv_error                        out varchar2);
                                   
  --===============================================================
  --===============================================================
  PROCEDURE P_GRABAR_CONTA_NEW_DET(pv_ipo_contable                   in varchar2,
                                   pv_fecproc_asiento_contable       in varchar2,
                                   pv_secuencial_asiento_contable    in varchar2,
                                   pv_codigo_empresa                 in varchar2,
                                   pv_secuencial_registro            in varchar2,
                                   pv_cuenta_contable                in varchar2,
                                   pv_codigo_oficina_destino         in varchar2,
                                   pv_codigo_area_destino            in varchar2,
                                   pv_credito                        in varchar2,
                                   pv_debito                         in varchar2,
                                   pv_descripcion_cuenta             in varchar2,
                                   pv_campo_libre                    in varchar2,
                                   pv_campo_libre1                   in varchar2,
                                   pv_campo_libre2                   in varchar2,
                                   pv_tipo_documento                 in varchar2,
                                   pv_campo_libre3                   in varchar2,
                                   pv_campo_libre4                   in varchar2,
                                   pv_campo_libre5                   in varchar2,
                                   pv_fecproc_asientocontab          in varchar2,
                                   pv_campo_libre6                   in varchar2,
                                   pv_error                          out varchar2);
                                   
  --===============================================================
  --===============================================================
  PROCEDURE P_GRABAR_COOP_DEBITOS(pv_tipo_archivo           in varchar2,         
                                  pv_tipo                   in varchar2,
                                  pv_tipo_identificacion    in varchar2,
                                  pv_identificacion         in varchar2,
                                  pv_nombre                 in varchar2,
                                  pv_tipo_cuenta            in varchar2,
                                  pv_numero_cuenta          in varchar2,
                                  pn_valor_debitar          in number,
                                  pv_id_tarjeta_syscard     in varchar2,
                                  pv_fecha_proceso          in varchar2,
                                  pn_core_valor_debitado    in number,
                                  pv_core_fecha_debito      in varchar2,
                                  pv_core_referencia        in varchar2,
                                  pv_core_mensaje           in varchar2,
                                  pv_estado                 in varchar2,
                                  pv_estado_archivo         in varchar2,
                                  pv_error                  out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_TRAMAS_CAPTEC_ENTRADA(Pn_codigo_empresa             in number, 
                                    Pn_codigo_usuario             in number, 
                                    Pv_Maquina                    in varchar2,
                                    Pv_Identificacion             in varchar2,
                                    Pv_Metodo_Cadena              in varchar2,
                                    Pv_cadena                     in varchar2,
                                    Pv_Error                      out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_TRAMAS_CAPTEC_SALIDA( Pn_codigo_empresa             in number, 
                                    Pn_codigo_usuario             in number, 
                                    Pv_Maquina                    in varchar2,
                                    Pv_Identificacion             in varchar2,
                                    Pv_Metodo_Cadena              in varchar2,
                                    Pv_cadena                     in varchar2,
                                    Pv_MensajeError               in varchar2,
                                    Pv_Error                      out varchar2,
                                    pn_codigo_socio               in number default 0,
                                    pn_codigo_cliente_captec      in number default 0); 
                                                               
  --===============================================================
  --===============================================================
  PROCEDURE P_GRABAR_SOLICITUD( Pv_Accion                     in varchar2,
                                Pn_codigo_empresa             in number, 
                                Pn_codigo_sucursal            in number, 
                                Pn_codigo_usuario             in number, 
                                Pv_tipo_identificacion        in varchar2,
                                Pv_numero_identificacion      in varchar2, 
                                Pv_primer_nombre              in varchar2, 
                                Pv_segundo_nombre             in varchar2, 
                                Pv_primer_apellido            in varchar2, 
                                Pv_segundo_apellido           in varchar2, 
                                Pv_CODIGO_GENERO              in varchar2, 
                                Pd_fecha_nacimiento           in date,
                                Pv_codigo_estado_civil        in varchar2, 
                                Pv_cod_nacionalidad           in varchar2, 
                                Pv_cod_actividad_economica    in varchar2, 
                                Pv_cod_tabla_ingreso          in varchar2, 
                                Pv_codigo_oficina             in varchar2, 
                                Pv_cod_ciudad                 in varchar2, 
                                Pv_cod_entrega_tarjeta        in varchar2, 
                                Pv_cod_entrega_estado_cuenta  in varchar2, 
                                Pv_cod_direccion_1            in varchar2, 
                                Pv_direccion_1                in varchar2, 
                                Pv_cod_telefono_1             in varchar2, 
                                Pv_numero_telefono_1          in varchar2, 
                                Pv_cod_direccion_2            in varchar2, 
                                Pv_direccion_2                in varchar2, 
                                Pv_cod_telefono_2             in varchar2, 
                                Pv_numero_telefono_2          in varchar2, 
                                Pv_email                      in varchar2, 
                                Pn_total_ingresos             in number, 
                                Pn_numero_cuenta              in number,
                                Pv_Error                      out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_GENERA_PLASTICO(Pv_Accion                 in varchar2,
                              Pn_codigo_empresa         in number, 
                              Pn_codigo_sucursal        in number, 
                              Pn_codigo_usuario         in number, 
                              Pn_codigo_socio           in number,      
                              Pn_codigo_cliente         in number, 
                              Pv_codigo_oficina         in varchar2, 
                              Pv_codigo_vendedor        in varchar2, 
                              Pv_nombre_plastico        in varchar2, 
                              Pn_bin                    in number, 
                              Pv_codigo_afinidad        in varchar2, 
                              Pn_cupo                   in number, 
                              Pv_codigo_modo_debito     in varchar2, 
                              Pv_Id_numero_tarjeta      in varchar2, 
                              Pn_Cuen_numero_Cuenta     in varchar2, 
                              Pv_nombre_maquina         in varchar2,
                              Pn_Sec_creacion_TarjCoop  out number,
                              Pv_Error                  out varchar2,
                              Pv_FormaPago              in varchar2 DEFAULT 'D');                              
  --===============================================================
  --===============================================================

  PROCEDURE P_ACTUALIZA_NUMTARJETA( Pn_codigo_empresa        in number,      
                                    Pn_Sec_creacion_TarjCoop in number,
                                    Pv_Id_numero_tarjeta     in varchar2,
                                    Pv_Error                 out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_BLOQUEO_DESBLOQUEO_TARJETA( Pn_codigo_empresa     in number, 
                                          Pn_codigo_sucursal    in number, 
                                          Pn_codigo_usuario     in number, 
                                          Pn_codigo_socio       in number,      
                                          Pn_codigo_cliente     in number, 
                                          Pv_Id_numero_tarjeta  in varchar2, 
                                          Pn_estado_tarjeta     in number,
                                          Pv_nombre_maquina     in varchar2,
                                          Pv_Error              out varchar2);                                                              

  --===============================================================
  --===============================================================
  PROCEDURE P_GRABA_PAGOS_TARCRED(Pn_codigo_empresa    in number, 
                                  Pn_codigo_sucursal   in number, 
                                  Pn_codigo_usuario    in number, 
                                  Pv_Id_numero_tarjeta in varchar2, 
                                  Pn_ValorPagoTar      in number,
                                  Pv_Maquina           in varchar2, 
                                  Pv_Error             out varchar2,
                                  pn_codigo_canal       IN number default 4,
								  pv_motivo_pago       IN varchar2 DEFAULT 'OK'
); 

  --===============================================================
  --===============================================================
  PROCEDURE P_GRABA_PAGOS_TERCEROS_TARCRED( Pn_codigo_empresa          in number, 
                                            Pn_codigo_sucursal         in number, 
                                            Pn_codigo_usuario          in number, 
                                            Pn_cuen_numero_cuenta_terc in varchar2, 
                                            Pv_Id_numero_tarjeta       in varchar2, 
                                            Pn_ValorPagoTar            in number,
                                            Pv_Maquina                 in varchar2, 
                                            Pv_Error                   out varchar2,
                                            pn_codigo_canal       IN number default 4); 
                                                                                                            
  --===============================================================
  --===============================================================
  PROCEDURE P_SUBECONTA_ARCHIVOS( Pn_CodigoEmpresa           in Number,
                                  Pv_CodigoError             out Varchar2 ); 

  --===============================================================
  --===============================================================


  FUNCTION F_SOAP_TARJETAS_CREDITO(pd_fecha_genera   in date)
  return varchar2;

  --===============================================================
  --===============================================================

  PROCEDURE P_GENERA_PAGOS_AUTO_TC( Pn_codigo_empresa    in number,
                                    Pn_codigo_usuario    in number,
                                    Pv_Maquina           in varchar2,
                                    Pv_Error             out varchar2,
                                   pn_codigo_canal       IN number default 4);
  --===============================================================

  PROCEDURE P_REVERSA_GENERA_PAGOS_AUTO_TC( Pn_codigo_empresa    in number,
                                            Pn_codigo_usuario    in number,
                                            Pv_Maquina           in varchar2,
                                            Pv_Error             out varchar2);

  PROCEDURE P_BUSCAR_SOCIO( pv_criterio  in varchar2,
                            pv_busca     in varchar2,
                            C_DATOS      out ref_cursor,
                            pv_error     out varchar2);

  --===============================================================
  PROCEDURE P_DATOS_INVESTIGACION_SOCIO(Pn_CodigoSocio        in varchar2,
                                        C_INVESTIGACION_SOCIO out ref_cursor,
                                        C_CINCO_C             out ref_cursor,
                                        C_CUPOS_TC            out ref_cursor,
                                        pv_error              out varchar2);

  --===============================================================
  PROCEDURE P_GRABA_CUPO_TC ( Pn_Codigo_Empresa      in number,
                              Pn_codigo_Sucursal     in number,
                              Pn_codigo_Usuario      in number,
                              Pn_codigo_socio        in number,
                              Pv_Bin_Solicitado      in varchar2,
                              Pv_Bin_Recomendado     in varchar2,
                              Pv_Bin_Aprobado        in varchar2,
                              Pn_CupoNac_Solicitado  in number,
                              Pn_CupoNac_Recomendado in number,
                              Pn_CupoNac_Aprobado    in number,
                              Pn_CupoExt_Solicitado  in number,
                              Pn_CupoExt_Recomendado in number,
                              Pn_CupoExt_Aprobado    in number,
                              PV_OBSERVACIONES       in varchar2,
                              Pv_CodigoError         out varchar2);
                              
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_PAGOS_TARJETAS (pv_tipo_busqueda      in varchar2,
                                    pn_codigo_socio       in number,
                                    pn_codigo_usuario     in number,
                                    pv_numero_tarjeta     in varchar2,
                                    pd_fecha_inicial      in date,
                                    pd_fecha_final        in date,
                                    c_datos               out ref_cursor,
                                    Pv_CodigoError        out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_AVANCES_TARJETAS (pv_tipo_busqueda      in varchar2,
                                      pn_codigo_socio       in number,
                                      pn_codigo_usuario     in number,
                                      pv_numero_tarjeta     in varchar2,
                                      pd_fecha_inicial      in date,
                                      pd_fecha_final        in date,
                                      c_datos               out ref_cursor,
                                      Pv_CodigoError        out varchar2);
                                    
  --==DIFERIDOS
  --===============================================================
  PROCEDURE P_GRABAR_TRANSA_DIFERIDOS ( pv_id_numero_tarjeta     in varchar2,
                                        pn_valor_minimo          in number,
                                        pn_valor_total           in number,
                                        pn_valor_diferido        in number,
                                        pv_forma_pago            in varchar2,
                                        pn_plazo                 in number,
                                        pn_codigo_empresa        in number,
                                        pn_codigo_sucursal       in number,
                                        pn_codigo_agencia        in number,
                                        pn_codigo_usuario        in number,
                                        pv_codigo_maquina        in varchar2,
                                        pn_secuencia_diferido    out number,
                                        pv_error                 out varchar2,
                                        pn_tasa_nominal          IN NUMBER,   
                                        pn_codigo_canal          IN number default 4);
                                        
  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_DIFERIDOS_TARJETAS (pv_tipo_busqueda      in varchar2,
                                        pn_codigo_socio       in number,
                                        pn_codigo_usuario     in number,
                                        pv_numero_tarjeta     in varchar2,
                                        pd_fecha_inicial      in date,
                                        pd_fecha_final        in date,
                                        c_datos               out ref_cursor,
                                        Pv_CodigoError        out varchar2);
                                        
  --===============================================================
  --===============================================================
  PROCEDURE P_MOVIMIENTOS_TARJETAS (pv_tipo_busqueda      in varchar2,
                                    pv_numero_tarjeta     in varchar2,
                                    pd_fecha_inicial      in date,
                                    pd_fecha_final        in date,
                                    c_datos               out ref_cursor,
                                    Pv_CodigoError        out varchar2);
                                        
  --===============================================================
  --===============================================================
  PROCEDURE P_GRABAR_CAMBIO_PIN(pv_id_numero_tarjeta     in varchar2,
                                pn_pin_actual            in number,
                                pn_pin_nuevo             in number,
                                pv_proceso               in varchar2,
                                pv_observaciones         in varchar2,
                                pn_codigo_empresa        in number,
                                pn_codigo_sucursal       in number,
                                pn_codigo_agencia        in number,
                                pn_codigo_usuario        in number,
                                pv_nombre_maquina        in varchar2,
                                pn_secuencia_pin         out number,
                                pv_error                 out varchar2);
                                
  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_CAMBIO_PIN(pv_tipo_busqueda     in varchar2,
                              pn_codigo_socio       in number,
                              pn_secuencia_pin      in number,
                              pv_numero_tarjeta     in varchar2,
                              pd_fecha_inicial      in date,
                              pd_fecha_final        in date,
                              c_datos               out ref_cursor,
                              Pv_CodigoError        out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_GRABAR_BLOQUEO_TARJETAS(pn_codigo_bloqueo        in number,
                                      pv_id_numero_tarjeta     in varchar2,
                                      pv_observaciones         in varchar2,
                                      pv_proceso               in varchar2,
                                      pn_codigo_empresa        in number,
                                      pn_codigo_sucursal       in number,
                                      pn_codigo_usuario        in number,
                                      pv_nombre_maquina        in varchar2,
                                      --pv_canal                 in varchar2,
                                      --pv_dispositivo           in varchar2,
                                      pn_secuencia_bloqueo     out number,
                                      pv_error                 out varchar2);
                                      
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_IMPRESION_BLOQUEO(pn_secuencia_bloqueo       in number,
                                      c_datos                    out ref_cursor,
                                      Pv_CodigoError             out varchar2);

  --===============================================================
  --===============================================================
  
  PROCEDURE P_SOLICITUD_TC( Pn_codigo_empresa            in number,
                            Pn_numero_solicitud          in out varchar2, 
                            Pn_codigo_socio              in number,
                            Pd_fecha_solicitud           in date,
                            Pn_codigo_usuario_ejecutivo  in number, 
                            Pn_cuen_numero_cuenta        in number,
                            Pv_tipo_cobro                in varchar2,
                            Pn_cupo_solicitado           in number,
                            Pn_bin                       in number, 
                            Pv_tipo_pago                 in varchar2,
                            Pv_nombre_plastico           in varchar2,
                            Pv_lugar_direccion           in varchar2,
                            Pv_direccion                 in varchar2,
                            Pv_tiene_garante             in varchar2,
                            Pv_estado_tc                 in varchar2,
                            Pv_obs                       in varchar2,
                            Pn_codigo_sucursal           in number,
                            Pn_codigo_agencia            in number,
                            Pv_email                     in varchar2,
                            Pv_vinculado                 in varchar2,
                            Pv_codigo_terminal           in varchar2,
                            Pn_codigo_usuario            in number,
                            pv_error                     out varchar2,
                            pn_codigo_canal              IN NUMBER DEFAULT 4,
                            pv_tipo_solicitud            IN VARCHAR2 DEFAULT 'V');

  --===================================================================
  --===================================================================
  --GRABA FLUJO CAJA
  --===================================================================
  PROCEDURE P_GRABA_INF_FINANCIERA_TC ( Pn_Codigo_Empresa               in number,
                                        Pn_Numero_Solicitud             in number,
                                        Pn_Codigo_Socio                 in number,
                                        Pn_Monto_Endeudamiento          in number,
                                        Pn_Cuota_Paga                   in number,
                                        Pv_CodActNegocio                in varchar2,
                                        Pv_Tamano_Negocio               in varchar2,
                                        Pn_Codigo_Tipo_Negocio          in number,
                                        Pn_Ingresos_Ventas_Contado      in number,
                                        Pn_Recuperacion_Ctas_Cobrar     in number,
                                        Pn_Compras_Costos_ventas        in number,
                                        Pn_Mano_Obra_directa            in number,
                                        Pn_Gastos_Empresa               in number,
                                        Pn_Deuda_Financiera_Negocio     in number,
                                        Pv_Tipo_Nivel                   in varchar2,
                                        Pv_Error out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_INGRESOS_TC ( Pn_Codigo_Empresa    in number,
                                  Pn_Numero_Solicitud  in number,
                                  Pn_Codigo_Socio      in number,
                                  Pv_Cue_Codigo        in varchar2,
                                  Pv_Cue_Descripcion   in varchar2,
                                  Pn_Valor             in number,
                                  Pv_Observacion       in varchar2);
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_EGRESOS_TC (Pn_Codigo_Empresa    in number,
                                Pn_Numero_Solicitud  in number,
                                Pn_Codigo_Socio      in number,
                                Pv_Cue_Codigo        in varchar2,
                                Pv_Cue_Descripcion   in varchar2,
                                Pn_Valor             in number,
                                Pv_Observacion       in varchar2);

  --===================================================================
  --===================================================================
  --GRABA INFORMACION FINANCIERA
  --===================================================================
  PROCEDURE P_GRABA_ACTIVOS_TC (Pn_Codigo_Empresa    in number,
                                Pn_Numero_Solicitud  in number,
                                Pn_Codigo_Socio      in number,
                                Pv_Cue_Codigo        in varchar2,
                                Pv_Cue_Descripcion   in varchar2,
                                Pn_Valor             in number,
                                Pv_Observacion       in varchar2);
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_PASIVOS_TC (Pn_Codigo_Empresa    in number,
                                Pn_Numero_Solicitud  in number,
                                Pn_Codigo_Socio      in number,
                                Pv_Cue_Codigo        in varchar2,
                                Pv_Cue_Descripcion   in varchar2,
                                Pn_Valor             in number,
                                Pv_Observacion       in varchar2);
  --===================================================================
  --===================================================================
  PROCEDURE P_INF_FINAN_FLUJO_CAJA (Pn_Codigo_Empresa      in number,
                                    Pn_Codigo_Socio        in number,
                                    C_ING_EGR_TC_I       OUT ref_cursor,
                                    C_ING_EGR_TC_E       OUT ref_cursor,
                                    C_ACT_PAS_TC_A       OUT ref_cursor,
                                    C_ACT_PAS_TC_P       OUT ref_cursor);

  --===================================================================
  --===================================================================
  PROCEDURE P_REC_INF_FINAN_FLUJO_CAJA (Pn_Codigo_Empresa      in number,
                                        Pn_Codigo_Socio        in number,
                                        Pn_numero_solicitud    in number,
                                        C_ING_EGR_TC_I       OUT ref_cursor,
                                        C_ING_EGR_TC_E       OUT ref_cursor,
                                        C_ACT_PAS_TC_A       OUT ref_cursor,
                                        C_ACT_PAS_TC_P       OUT ref_cursor);
                                        
  --===================================================================
  --===================================================================
  PROCEDURE P_DATOS_SOCIO_SOLI( Pn_codigoEmpresa   in number,
                                Pn_Codigo_socio    in number,
                                C_DATOS_SOCIO      out ref_cursor,
                                C_CUENTAS          out ref_cursor,
                                C_ING_EGR_TC_I     out ref_cursor,
                                C_ING_EGR_TC_E     out ref_cursor,
                                C_ACT_PAS_TC_A     out ref_cursor,
                                C_ACT_PAS_TC_P     out ref_cursor,
                                C_DIRECCION_ENTREGA  out ref_cursor);

  --===================================================================
  --===================================================================

  PROCEDURE P_GRABA_INFTEC_5C ( Pn_Codigo_Empresa     in number,
                                Pn_Codigo_Socio       in number,
                                Pn_Numero_Solicitud   in number,
                                Pv_CODIGO_5C          in varchar2,
                                PV_OBSERVACIONES      in varchar2,
                                Pv_CodigoError        out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_CALIFICACION_EQUIFAX (Pn_Codigo_Empresa         in number,
                                          Pn_Codigo_Socio           in number,
                                          Pn_Numero_Solicitud       in number,
                                          Pv_resultado_evaluacion   in varchar2, 
                                          Pv_modelo                 in varchar2,
                                          Pv_segmentacion           in varchar2,
                                          Pv_ingresos               in varchar2,
                                          Pv_resta_gasto_financiero in varchar2,
                                          Pv_capacidad_pago         in varchar2,
                                          Pv_modelo_tarjeta         in varchar2,
                                          Pv_cupo_sugerido          in varchar2,
                                          Pn_score_deudor           in number,
                                          PV_OBS_GENERAL            in varchar2,
                                          Pn_Codigo_Usuario         in number,
                                          Pv_CodigoError            out varchar2);
  --===================================================================
  --===================================================================
  PROCEDURE P_RECUPERA_SOLICITUD (Pn_Codigo_Empresa     in number,
                                  Pn_Codigo_Socio       in number,
                                  Pn_Numero_Solicitud   in number,
                                  C_DATOS_SOCIO         out ref_cursor,
                                  C_CUENTAS             out ref_cursor,
                                  C_ING_EGR_TC_I        out ref_cursor,
                                  C_ING_EGR_TC_E        out ref_cursor,
                                  C_ACT_PAS_TC_A        out ref_cursor,
                                  C_ACT_PAS_TC_P        out ref_cursor,
                                  C_DIRECCION_ENTREGA   out ref_cursor,
                                  C_INFTEC_5C           out ref_cursor,
                                  C_CALIFICA_EQUIFAX    out ref_cursor,
                                  C_GARANTE             out ref_cursor);

  --===================================================================
  --===================================================================

  PROCEDURE P_LISTA_BUSQ_IMPACT_TC ( Pn_Codigo_Empresa    in number,
                                     C_LISTA_IMPACT_TC    out ref_cursor);

  --===================================================================
  --===================================================================
  --PROCEDIMIENTO PARA ENVIAR A REVISION TECNICA LA TARJETA 
  
  PROCEDURE P_GRABA_IMPACT_TC ( Pn_Codigo_Empresa     in number,
                                Pn_Codigo_Socio       in number,
                                Pn_Numero_Solicitud   in number,
                                Pn_codigo_usuario_mod in number,
                                Pv_CodigoError        out varchar2);
                                
  --===================================================================
  --===================================================================
  PROCEDURE P_LISTA_BUSQ_SOLICITUD_TC ( Pn_Codigo_Empresa    in number,
                                        Pv_tipo_consulta     in varchar2, --A=Analista, C=Comite, V=Vinculado, T=TOdos o consolidado
                                        Pv_tipo_solicitud     in varchar2,
                                        C_LISTA_SOL_TC       out ref_cursor);
  --===================================================================
  --===================================================================
  
  PROCEDURE P_GRABA_APROBACION_TC ( Pn_Codigo_Empresa     in number,
                                    Pn_Codigo_Socio       in number,
                                    Pn_Numero_Solicitud   in number,
                                    Pv_estado_cred        in varchar2,
                                    Pv_Observaciones      in varchar2,
                                    Pn_Cupo_Aprobado      in number,
                                    Pn_codigo_usuario_mod in number,
                                    pv_modulo             in varchar2,
                                    Pv_CodigoError        out varchar2);

  --===================================================================
  --===================================================================

  PROCEDURE P_BUSCA_SOLICTUD_TC ( Pn_Codigo_Empresa    in number,
                                  Pd_fecIni            in date,
                                  Pd_fecFin            in date,
                                  Pn_codigo_socio      in number,
                                  Pn_Numero_Solicitud  in number,
                                  Pv_Estado_cred       in varchar2,
                                  Pv_tipo_consulta     in varchar2, --F=fechas, C=Codigo_socio, E=Estado, N=Numero Solcitud
                                  pn_codigo_usuario    in number,
                                  pn_codigo_sucursal   in number,
                                  pn_codigo_canal      in number,
                                  C_LISTA_SOL_TC       out ref_cursor);
                                  
  --===================================================================
  --===================================================================

  PROCEDURE P_DATOS_APROB_CAPTEC (Pn_Codigo_Empresa    in number,
                                  Pn_codigo_socio      in number,
                                  Pn_Numero_Solicitud  in number,
                                  Pv_Estado_cred       in varchar2,
                                  C_DAT_APROB_CAPTEC   out ref_cursor);

  --===================================================================
  --===================================================================

  PROCEDURE P_LISTA_TC_ENTREGA (Pn_Codigo_Empresa   in number,
                                Pn_codigo_socio     in number,
                                Pv_Nombres          in varchar2,
                                Pv_Identificacion   in varchar2,
                                Pn_Codigo_Sucursal  in number,
                                Pv_tipo_consulta    in varchar2, --N=nombres, C=Codigo_socio, I=identificacion, S=sucursal, T=todos
                                C_LISTA_TC_ENTREGA  out ref_cursor);

  --===================================================================
  --===================================================================

  PROCEDURE P_GRABA_ENTREGA_TC (Pn_Codigo_Empresa     in number,
                                Pn_Codigo_Socio       in number,
                                Pn_Numero_Solicitud   in number,
                                Pn_codigo_usuario_mod in number,
                                Pv_CodigoError        out varchar2);
                                
  --===================================================================
  --===================================================================
  
  PROCEDURE P_NOMBRE_ARCHIVOS_FTP ( pn_codigo_archivo     in  number,
                                    c_archivos            out ref_cursor,
                                    Pv_CodigoError        out varchar2);
                                
  --===================================================================
  --===================================================================
  --PROCEDIMIENTO PARA LA CARGA DE DATOS PARA LA FACTURACION ELECTRONICA
  
  PROCEDURE P_GRABA_TC_FACTURACION_ELEC ( pn_num_registro           in number,
                                          pd_fecha_proceso          in date,
                                          pv_id_tarjeta             in varchar2,
                                          pv_nombres                in varchar2,
                                          pv_identificacion         in varchar2,
                                          pv_tipo_identificacion    in varchar2,
                                          pv_e_mail                 in varchar2,
                                          pv_direccion              in varchar2,
                                          pv_telefono               in varchar2,
                                          pn_codigo_transaccion     in number,
                                          pv_desc_transaccion       in varchar2,
                                          pn_total_transaccion      in number,
                                          pn_base_impuesto          in number,
                                          pn_iva                    in number,
                                          pv_estado                 in varchar2,
                                          Pv_CodigoError            out varchar2);

  --===================================================================
  --===================================================================

  PROCEDURE P_LISTA_SUCURSALES (Pn_codigo_Empresa    in number,
                                c_sucursal           out ref_cursor);

  --===================================================================
  --===================================================================
  
  PROCEDURE P_SECUENCIA_ARCHIVOS (C_SECUENCIA               out ref_cursor, 
                                  Pv_CodigoError            out varchar2);

  --===================================================================
  --===================================================================
  
  PROCEDURE P_GRABA_TC_TCR1005( pv_empresa              in varchar2,
                                pv_tipo_bin             in varchar2,
                                pv_moneda               in varchar2,
                                pn_bin                  in number,
                                pn_transcode            in number,
                                pv_descrip_transcode    in varchar2,
                                pv_descripcion          in varchar2,
                                pv_usuario              in varchar2,
                                pn_lote                 in number,
                                pv_comercio             in varchar2,
                                pv_descr_comercio       in varchar2,
                                pn_oficina              in number,
                                pv_desc_oficina         in varchar2,
                                pn_secuencia            in number,
                                pv_tarjeta              in varchar2,
                                pv_fecha_transaccion    in varchar2,
                                pn_tipo_trx             in number,
                                pn_razon_trx            in number,
                                pv_descr_razon          in varchar2,
                                pv_referencia           in varchar2,
                                pn_subtotal             in number,
                                pn_impuesto             in number,
                                pn_propina              in number,
                                pn_total                in number,
                                pn_comision             in number,
                                pn_neto                 in number,
                                pv_autorizacion         in varchar2,
                                pn_tipodiferido         in number,
                                pn_meses_diferido       in number,
                                pv_incoming             in varchar2,
                                pv_cajeroatm            in varchar2,
                                pv_hora                 in varchar2,
                                pv_categoria            in varchar2,
                                pn_secuencia_carga      in number,
                                Pv_CodigoError          out varchar2);

  --===================================================================
  --===================================================================
  
  PROCEDURE P_GRABA_TC_TCR1049( pn_dias                     in number,
                                pn_marca                    in number,
                                pn_moneda                   in number,
                                pn_bin                      in number,
                                pn_oficina                  in number,
                                pv_tarjeta                  in varchar2,
                                pn_xvencer_1_a_30_s         in number,
                                pn_xvencer_1_a_30_i         in number,
                                pn_xvencer_1_a_30_c         in number,
                                pn_xvencer_1_a_30_k         in number,
                                pn_xvencer_31_a_90_s        in number,
                                pn_xvencer_31_a_90_i        in number,
                                pn_xvencer_31_a_90_c        in number,
                                pn_xvencer_31_a_90_k        in number,
                                pn_xvencer_91_a_180_s       in number,
                                pn_xvencer_91_a_180_i       in number,
                                pn_xvencer_91_a_180_c       in number,
                                pn_xvencer_91_a_180_k       in number,
                                pn_xvencer_181_a_360_s      in number,
                                pn_xvencer_181_a_360_i      in number,
                                pn_xvencer_181_a_360_c      in number,
                                pn_xvencer_181_a_360_k      in number,
                                pn_xvencer_mas_360_s        in number,
                                pn_xvencer_mas_360_i        in number,
                                pn_xvencer_mas_360_c        in number,
                                pn_xvencer_mas_360_k        in number,
                                pn_vencida_1_a_30_s         in number,
                                pn_vencida_1_a_30_i         in number,
                                pn_vencida_1_a_30_c         in number,
                                pn_vencida_1_a_30_k         in number,
                                pn_vencida_31_a_90_s        in number,
                                pn_vencida_31_a_90_i        in number,
                                pn_vencida_31_a_90_c        in number,
                                pn_vencida_31_a_90_k        in number,
                                pn_vencida_91_a_180_s       in number,
                                pn_vencida_91_a_180_i       in number,
                                pn_vencida_91_a_180_c       in number,
                                pn_vencida_91_a_180_k       in number,
                                pn_vencida_181_a_270_s      in number,
                                pn_vencida_181_a_270_i      in number,
                                pn_vencida_181_a_270_c      in number,
                                pn_vencida_181_a_270_k      in number,
                                pn_vencida_mas_270_s        in number,
                                pn_vencida_mas_270_i        in number,
                                pn_vencida_mas_270_c        in number,
                                pn_vencida_mas_270_k        in number,
                                pn_no_geni_1_a_30_s         in number,
                                pn_no_gei_1_a_30_i          in number,
                                pn_no_gei_1_a_30_c          in number,
                                pn_no_gei_1_a_30_k          in number,
                                pn_no_gei_31_a_90_s         in number,
                                pn_no_gei_31_a_90_i         in number,
                                pn_no_gei_31_a_90_c         in number,
                                pn_no_gei_31_a_90_k         in number,
                                pn_no_gei_91_a_180_s        in number,
                                pn_no_gei_91_a_180_i        in number,
                                pn_no_gei_91_a_180_c        in number,
                                pn_no_gei_91_a_180_k        in number,
                                pn_no_gei_181_a_360_s       in number,
                                pn_no_gei_181_a_360_i       in number,
                                pn_no_gei_181_a_360_c       in number,
                                pn_no_gei_181_a_360_k       in number,
                                pn_no_gei_mas_360_s         in number,
                                pn_no_gei_mas_360_i         in number,
                                pn_no_gei_mas_360_c         in number,
                                pn_no_gei_mas_360_k         in number,
                                pn_secuencia_carga          in number,
                                pd_fecha_genera             in date,
                                Pv_CodigoError              out varchar2);
                                
  --===================================================================
  --===================================================================
  
  PROCEDURE P_GRABA_TC_MAESTRO_DIARIO_TRANSAC(pv_tarjeta              in varchar2,
                                              pv_codigocomercio       in varchar2,
                                              pv_descripcion          in varchar2,
                                              pv_fechtrans            in varchar2,
                                              pn_montototaltrx        in number,
                                              pv_tipotrx              in varchar2,
                                              pv_trxrazon             in varchar2,
                                              pv_trxrazonnumdoc       in varchar2,
                                              pv_abreviatura          in varchar2,
                                              pv_numautoriza          in varchar2,
                                              pv_numcuotaspactadas    in varchar2,
                                              pn_saldodiferido        in number,
                                              pv_numcuotascargadas    in varchar2,
                                              pv_bincapturador        in varchar2,
                                              pv_tipodiferido         in varchar2,
                                              pv_monedadestino        in varchar2,
                                              pv_monedaorigen         in varchar2,
                                              pv_girocomercio         in varchar2,
                                              pn_pais                 in number,
                                              pv_paisdescripcion      in varchar2,
                                              pv_ciudaddescripcion    in varchar2,
                                              pv_posentrymode         in varchar2,
                                              pn_comisionemisor       in number,
                                              pn_secuencia_carga      in number,
                                              pn_num_registro         in number,
                                              Pv_CodigoError          out varchar2);
                                              
  --===================================================================
  --===================================================================
  
  PROCEDURE P_GRABA_TC_MAESTRO_TARJETAS_CREDITO(pv_fechaproceso              in varchar2,
                                                pv_afinidad_desc             in varchar2,
                                                pn_ta_bin                    in number,
                                                pn_ta_cuenta                 in number,
                                                pv_ta_tarjeta                in varchar2,
                                                pv_ta_plnombre1              in varchar2,
                                                pv_cl_nombrelargo            in varchar2,
                                                pv_cl_identifica             in varchar2,
                                                pv_tipoident_desc            in varchar2,
                                                pv_sexo_desc                 in varchar2,
                                                pv_profesion_desc            in varchar2,
                                                pv_estadocivil_desc          in varchar2,
                                                pv_estadostar_desc           in varchar2,
                                                pv_estadoscta_desc           in varchar2,
                                                pv_direcciondom              in varchar2,
                                                pv_direcciontra              in varchar2,
                                                pv_direccionentec            in varchar2,
                                                pv_direccionentpl            in varchar2,
                                                pv_telefonodom               in varchar2,
                                                pv_telefonotra               in varchar2,
                                                pv_telefonocel               in varchar2,
                                                pv_cl_email                  in varchar2,
                                                pv_ciudaddom                 in varchar2,
                                                pv_ciudadtra                 in varchar2,
                                                pv_ciudadentec               in varchar2,               
                                                pv_ciudadentpl               in varchar2,
                                                pv_ejecutivocta              in varchar2,
                                                pv_vendedorcta               in varchar2,
                                                pv_oficinadesc               in varchar2,
                                                pv_cuentabancaria            in varchar2,
                                                pv_formacobro_desc           in varchar2,
                                                pv_calpagominimo_desc        in varchar2,
                                                pv_garantenombre             in varchar2,
                                                pv_garanteidentifica         in varchar2,
                                                pv_fchactivacion             in varchar2,
                                                pv_fchnacimie                in varchar2,
                                                pv_fchprocesocambiobin       in varchar2,
                                                pv_fchapertura_ta            in varchar2,
                                                pv_fapertura_ma              in varchar2,
                                                pv_fechaexpira               in varchar2,
                                                pv_fchcambioestado_canc      in varchar2,
                                                pv_fchbloqueo                in varchar2,
                                                pv_fchcorteactual            in varchar2,
                                                pv_fchprxpago                in varchar2,
                                                pn_pagosultfch               in number,
                                                pv_categoria                 in varchar2,
                                                pv_canalventa                in varchar2,
                                                pv_ta_nuevatarjeta           in varchar2,
                                                pn_ms_cuporotativo           in number,
                                                pn_ms_cupodiferido           in number,
                                                pn_ms_saldoanterior          in number,
                                                pn_ms_saldoactual            in number,
                                                pn_ms_diferidos              in number,
                                                pn_ms_montosxconfirmar       in number,
                                                pn_tn_creditodiferido        in number,
                                                pn_ms_interes                in number,
                                                pn_ms_pagominimo             in number,
                                                pn_ms_pagominimotope         in number,
                                                pn_ms_numpagosvenci          in number,
                                                pn_ms_monpagosvenci          in number,
                                                pn_ms_diasvencidos           in number,
                                                pn_ms_creditos               in number,
                                                pn_ms_pagos                  in number,
                                                pn_ms_debitos                in number,
                                                pn_th_compras_anual          in number,
                                                pn_th_creditos_anual         in number,
                                                pn_th_avancesatm_anual       in number,
                                                pn_th_avances_anual          in number,
                                                pn_th_debitos_anual          in number,
                                                pn_ms_compras                in number,
                                                pn_ms_devoluciones           in number,
                                                pn_ms_avancesatm             in number,
                                                pn_ms_avances                in number,
                                                pn_ms_debitos_tot            in number,
                                                pn_th_pagos_anual            in number,
                                                pn_sh_numrefinancia_anual    in number,
                                                pn_sh_monrefinancia_anual    in number,
                                                pn_tn_compras_extciclo       in number,
                                                pn_tn_avances_extciclo       in number,
                                                pn_tn_avancesatm_extciclo    in number,
                                                pn_tn_compras_locciclo       in number,
                                                pn_tn_avancesatm_locciclo    in number,
                                                pn_ms_autorizaciones         in number,
                                                pv_ta_princiadicio           in varchar2,
                                                pv_nacionalidad              in varchar2,
                                                pv_direcciondom_garante      in varchar2,
                                                pv_telefonodom_garante       in varchar2,
                                                pv_telefonotra_garante       in varchar2,
                                                pv_ciudaddom_garante         in varchar2,
                                                pv_indicadorvehicular        in varchar2,
                                                pv_indicadorcasa             in varchar2,
                                                pv_indicadorterreno          in varchar2,
                                                pn_ms_diassobregiro          in number,
                                                pn_ms_sobregiro              in number,
                                                pn_ms_diasvencidos_premora   in number,
                                                pn_ms_monpagosvenci_premora  in number,
                                                pv_fechacambiocupo           in varchar2,
                                                pv_fchcambioestado           in varchar2,
                                                pv_fchcambioestado_cta       in varchar2,
                                                pv_estado_tarjeta            in varchar2,
                                                pv_estado_cuenta             in varchar2,
                                                pn_secuencia_carga           in number,
                                                pn_num_registro              in number,
                                                Pv_CodigoError               out varchar2);
                                                
  --===================================================================
  --===================================================================
  
  PROCEDURE P_GRABA_TEMP_BC_TARJETAS_CREDITO(pn_cod_segmento          in number,
                                             pn_cuenta_contable       in number,
                                             pv_codigo_operacion      in varchar2,
                                             pv_fecha_credito         in varchar2,
                                             pn_cod_moneda            in number,
                                             pn_num_plazo             in number,
                                             pv_tir                   in varchar2,
                                             pv_tea                   in varchar2,
                                             pn_num_operaciones       in number,
                                             pv_num_frec_pago         in varchar2,
                                             pn_num_reajuste          in number,
                                             pv_valor_principal       in varchar2,
                                             pv_total_ingresos        in varchar2,
                                             pv_estado_operacion      in varchar2,
                                             pv_nivel_estudios        in varchar2,
                                             pv_cod_cicn              in varchar2,
                                             pv_dest_finan            in varchar2,
                                             pn_dest_cred_hipot       in number,
                                             pv_tipo_consumo          in varchar2,
                                             pv_tipo_garantias        in varchar2,
                                             pv_valor_vivienda        in varchar2,
                                             pv_val_cuad_vivien       in varchar2,
                                             pv_instr_atrav           in varchar2,
                                             pv_identific             in varchar2,
                                             pv_tipo_identif          in varchar2,
                                             pv_clase_presta          in varchar2,
                                             pv_tasa_referencial      in varchar2,
                                             pv_cupo_tarj             in varchar2,
                                             pv_parroquia             in varchar2,
                                             pv_oficina_concesion     in varchar2,
                                             pv_destino_geografico    in varchar2,
                                             pv_encaje                in varchar2,
                                             pv_genero                in varchar2,
                                             pv_fecha_nacimiento      in varchar2,
                                             pv_valor_asociado        in varchar2,
                                             pv_valor_adicional       in varchar2,
                                             pd_fecha_carga           in date,
                                             pn_secuencia_carga       in number,
                                             pn_num_registro          in number,
                                             Pv_CodigoError          out varchar2);
                                             
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_TEMP_C05_TARJETAS_CREDITO(pv_tipoidentificacionsujeto    in varchar2,
                                              pv_identificacionsujeto        in varchar2,
                                              pv_numerotarjeta               in varchar2,
                                              pv_marcatarjeta                in varchar2,
                                              pv_clasetarjeta                in varchar2,
                                              pd_fechaemision                in date,
                                              pd_fechavencimiento            in date,
                                              pn_numtarjetasadicionales      in number,
                                              pn_oficinaconcesion            in number,
                                              pv_tipocredito                 in varchar2,
                                              pv_estadoregistro              in varchar2,
                                              pn_totalingresossujeto         in number,
                                              pn_totalegresossujeto          in number,
                                              pd_fecha_carga                 in date,
                                              pn_secuencia_carga             in number,
                                              pn_num_registro                in number,
                                              Pv_CodigoError                 out varchar2);
                                              
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_TEMP_C06_TARJETAS_CREDITO( pv_tipoidentificacionsujeto       in varchar2,
                                               pv_identificacionsujeto           in varchar2,
                                               pv_numerotarjeta                  in varchar2,
                                               pn_cupotarjeta                    in number,
                                               pn_capitalconsumo                 in number,
                                               pn_tasaefectivaanual              in number,
                                               pv_estadooperacion                in varchar2,
                                               pv_formapago                      in varchar2,
                                               pn_capitalvencer1_30              in number,
                                               pn_capitalvencer31_90             in number,
                                               pn_capitalvencer91_180            in number,
                                               pn_capitalvencer181_360           in number,
                                               pn_capitalvencermas360            in number,
                                               pn_costooperativovencer           in number,
                                               pn_valornodevintereses1_30        in number,
                                               pn_valornodevintereses31_90       in number,
                                               pn_valornodevintereses91_180      in number,
                                               pn_valornodevintereses181_360     in number,
                                               pn_valornodevinteresesmas360      in number,
                                               pn_capitalvencido1_30             in number,
                                               pn_capitalvencido31_90            in number,
                                               pn_capitalvencido91_180           in number,
                                               pn_capitalvencido181_360          in number,
                                               pn_capitalvencidomas360           in number,
                                               pn_capitalvencido181_270          in number,
                                               pn_capitalvencidomas270           in number,
                                               pn_saldototal                     in number,
                                               pv_formacancelacion               in varchar2,
                                               pn_interesvencido1_30             in number,
                                               pn_interesvencido31_60            in number,
                                               pn_interesvencido61_90            in number,
                                               pn_interesvencido91_180           in number,
                                               pn_interesvencido181_270          in number,
                                               pn_interesvencidomas270           in number,
                                               pn_totalcostoopervencidos         in number,
                                               pn_interessobremora               in number,
                                               pn_valordemandajudicial           in number,
                                               pn_carteracastigada               in number,
                                               pv_objetofideicomiso              in varchar2,
                                               pv_origenoperacion                in varchar2,
                                               pv_tipooperacion                  in varchar2,
                                               pd_fecha_carga                    in date,
                                               pn_secuencia_carga                in number,
                                               pn_num_registro                   in number,
                                               Pv_CodigoError                    out varchar2);
                                              

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_TEMP_C07_TARJETAS_CREDITO(pv_tipoidentificacionsujeto    in varchar2,
                                              pv_identificacionsujeto        in varchar2,
                                              pv_numerotarjeta               in varchar2,
                                              pn_diasmorosidad               in number,
                                              pv_calificacion                in varchar2,
                                              pv_calificacionhomologada      in varchar2,
                                              pn_provisionespecifica         in number,
                                              pn_provisionconstituida        in number,
                                              pn_valorminimopagar            in number,
                                              pn_valorpagado                 in number,
                                              pd_fecha_carga                 in date,
                                              pn_secuencia_carga             in number,
                                              pn_num_registro                in number,
                                              Pv_CodigoError                 out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_TC_TRX_SOLCA(pd_fecha_recaudacion        in date,
                                 pv_numero_tarjeta_cred      in varchar2,
                                 pv_numero_identificacion    in varchar2,
                                 pv_razon_social             in varchar2,
                                 pv_tipo_credito             in varchar2,
                                 pn_base_imponible           in number,
                                 pn_valor_recaudado          in number,
                                 pn_plazo                    in number,
                                 pn_secuencia_carga          in number,
                                 pn_num_registro             in number,
                                 Pv_CodigoError              out varchar2);

 --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_TC_MADURACION_DET(pn_moneda                  in number,
                                      pv_oficina                 in varchar2,
                                      pv_tarjeta                 in varchar2,
                                      pv_fecha_trx               in varchar2,
                                      pn_xvencer_60_a_30         in number,
                                      pn_xvencer_120_a_90        in number,
                                      pn_xvencer_210_a_180       in number,
                                      pn_xvencer_360m_a_360      in number,
                                      pn_no_genint_60_a_30       in number,
                                      pn_no_genint_120_a_90      in number,
                                      pn_no_genint_210_a_180     in number,
                                      pn_no_genint_360m_a_360    in number,
                                      pn_secuencia_carga         in number,
                                      pn_num_registro            in number,
                                      Pv_CodigoError             out varchar2);

 --===================================================================
 --===================================================================
  PROCEDURE P_GRABA_TC_PRECANCELACION_DET(pn_moneda                in number,
                                          pv_oficina               in varchar2,
                                          pv_tarjeta               in varchar2,
                                          pv_fecha_trx             in varchar2,
                                          pn_xvencer_1_a_30_s      in number,
                                          pn_xvencer_31_a_90_s     in number,
                                          pn_xvencer_91_a_180_s    in number,
                                          pn_xvencer_181_a_360_s   in number,
                                          pn_xvencer_mas_360m_s    in number,
                                          pn_nogenin_1_a_30_s      in number,
                                          pn_nogenin_31_a_90_s     in number,
                                          pn_nogenin_91_a_180_s    in number,
                                          pn_nogenin_181_a_360_s   in number,
                                          pn_nogenin_mas_360m_s    in number,
                                          pn_saldo_cancela         in number,
                                          pn_secuencia_carga       in number,
                                          pn_num_registro          in number,
                                          Pv_CodigoError           out varchar2);

 --===================================================================
 --===================================================================
  PROCEDURE P_GRABA_TC_TCR1059_TABULAR( pv_em_descripcion        in varchar2,
                                        pv_tipo_cuenta           in varchar2,
                                        pv_resumen               in varchar2,
                                        pv_tipobin               in varchar2,
                                        pv_grupo                 in varchar2,
                                        pv_origentransacc        in varchar2,
                                        pv_transcode             in varchar2,
                                        pn_bin                   in number,
                                        pv_reanscode             in varchar2,
                                        pv_accountnum            in varchar2,
                                        pv_floorlimitind         in varchar2,
                                        pv_pcasindicator         in varchar2,
                                        pv_referencenum          in varchar2,
                                        pv_purchasedate          in varchar2,
                                        pn_destinatamount        in number,
                                        pn_destinatcorrcod       in number,
                                        pn_sourceamount          in number,
                                        pn_sourcecurrcod         in number,
                                        pv_merchname             in varchar2,
                                        pv_merchcity             in varchar2,
                                        pv_merchcntrycod         in varchar2,
                                        pv_merchcategcod         in varchar2,
                                        pv_merchzipcod           in varchar2,
                                        pv_merchstatecod         in varchar2,
                                        pv_usagecode             in varchar2,
                                        pn_settlementflag        in number,
                                        pv_xauthorization        in varchar2,
                                        pv_reimbursement         in varchar2,
                                        pv_tipomensaje           in varchar2,
                                        pv_codfuncion            in varchar2,
                                        pv_ytranscode            in varchar2,
                                        pv_ydestinatamount       in varchar2,
                                        pv_yauthorization        in varchar2,
                                        pv_ydestinatcurrcod      in varchar2,
                                        pv_ycodfuncion           in varchar2,
                                        pv_ytipomensaje          in varchar2,
                                        pv_iso_de_3              in varchar2,
                                        pv_yreasoncode           in varchar2,
                                        pv_ymessagetext          in varchar2,
                                        pv_reimbursefee          in varchar2,
                                        pv_portranscodedesc      in varchar2,
                                        pv_portranscodenum       in varchar2,
                                        pv_portranscodetot       in varchar2,
                                        pv_portranscodenumisa    in varchar2,
                                        pv_portranscodetotisa    in varchar2,
                                        pv_montoisa              in varchar2,
                                        pv_pds158                in varchar2,
                                        pn_montolocal            in number,
                                        pn_comisionlocal         in number,
                                        pn_montoextranj          in number,
                                        pn_comisionextranj       in number,
                                        pn_secuencia_carga       in number,
                                        pn_num_registro          in number,
                                        Pv_CodigoError           out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_TC_AUTORIZACIONES_LOGS( pv_fecha               in varchar2,
                                            pv_hora                in varchar2,
                                            pv_tarjeta             in varchar2,
                                            pv_pais                in varchar2,
                                            pv_ciudad              in varchar2,
                                            pv_tipo_trx            in varchar2,
                                            pv_tipomsg             in varchar2,
                                            pv_tipomensaje         in varchar2,
                                            pv_autoriza            in varchar2,
                                            pv_idprod              in varchar2,
                                            pv_producto            in varchar2,
                                            pn_monto               in number,
                                            pv_lugar               in varchar2,
                                            pv_cod_resp            in varchar2,
                                            pv_respuesta           in varchar2,
                                            pv_cod_respint         in varchar2,
                                            pv_resp_interna        in varchar2,
                                            pv_cedula              in varchar2,
                                            pv_nombre              in varchar2,
                                            pv_codcaptura          in varchar2,
                                            pv_posentrymode        in varchar2,
                                            pv_codgiro             in varchar2,
                                            pv_giroestablecimiento in varchar2,
                                            pn_secuencia_carga     in number,
                                            pn_num_registro        in number,
                                            Pv_CodigoError           out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_GARANTES(pn_codigo_empresa           in number,
                             pn_numero_solicitud         in number,
                             pn_codigo_socio_gar         in number,
                             pn_num_registro             in number,
                             Pv_CodigoError              out varchar2);
                             
  --===================================================================
  --===================================================================

  PROCEDURE P_LISTA_SOLICITUDES_ENTREGADAS (Pn_Codigo_Empresa   in number,
                                            Pn_codigo_socio     in number,
                                            Pv_Nombres          in varchar2,
                                            Pv_Identificacion   in varchar2,
                                            Pn_Codigo_Sucursal  in number,
                                            Pv_tipo_consulta    in varchar2, --N=nombres, C=Codigo_socio, I=identificacion, S=sucursal, T=todos
                                            C_LISTA_SOLI_ENT    out ref_cursor);                             

  --===================================================================
  --===================================================================
  --PROCEDIMIENTO PARA ACTUALIZAR DE NEGADO A PENDIENTE LA TARJETA 
  --SOLO LAS NEGADAS  
  
  PROCEDURE P_REGRESA_PENDIENTE_TC ( Pn_Codigo_Empresa     in number,
                                    Pn_Codigo_Socio       in number,
                                    Pn_Numero_Solicitud   in number,
                                    Pv_estado_cred        in varchar2,
                                    Pn_codigo_usuario_mod in number,
                                    Pv_CodigoError        out varchar2);
  --==CARGA MASIVA
  --===================================================================
  --===================================================================
  PROCEDURE P_SECUENCIA_CARGA_MASIVA(C_SECUENCIA         out ref_cursor,
                                      Pv_CodigoError      out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_GUARDA_SOLICITUD_MASIVO(pv_accion                      in varchar,
                                      pn_codigo_socio                in number,
                                      pv_codigo_usuario_ejecutivo    in varchar,
                                      pn_cuen_numero_cuenta          in number,
                                      pv_tipo_cobro                  in varchar2,
                                      pn_cupo_solicitado             in number,
                                      pn_bin                         in number,
                                      pv_tipo_pago                   in varchar2,
                                      pv_nombre_plastico             in varchar2,
                                      pv_lugar_direccion             in varchar2,
                                      pv_direccion                   in varchar2,
                                      pv_observacion                 in varchar2,
                                      pv_email                       in varchar2,
                                      pv_vinculado                   in varchar2,
                                      pn_codigo_empresa              in number,
                                      pn_codigo_sucursal             in number,
                                      pn_codigo_agencia              in number,
                                      pn_codigo_usuario              in number,
                                      pv_nombre_maquina              in varchar2,
                                      pn_numero_carga                in number,
                                      pn_num_registro                in number,
                                      Pv_CodigoError                 out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_BUSCA_CARGAS_MASIVAS(pv_tipo_busqueda    in varchar2,
                                   pd_fecha_inicial    in date,
                                   pd_fecha_final      in date,
                                   pn_numero_carga     in number,
                                   pv_estado           in varchar2,
                                   C_DATOS             out ref_cursor,
                                   Pv_CodigoError      out varchar2);

  --===============================================================
  --===============================================================
  
  PROCEDURE P_SOLICITUD_TC_MASIVO(Pn_codigo_empresa            in number,
                                  Pn_numero_solicitud          in out varchar2, 
                                  Pn_codigo_socio              in number,
                                  Pd_fecha_solicitud           in date,
                                  Pn_codigo_usuario_ejecutivo  in number, 
                                  Pn_cuen_numero_cuenta        in number,
                                  Pv_tipo_cobro                in varchar2,
                                  Pn_cupo_solicitado           in number,
                                  Pn_bin                       in number, 
                                  Pv_tipo_pago                 in varchar2,
                                  Pv_nombre_plastico           in varchar2,
                                  Pv_lugar_direccion           in varchar2,
                                  Pv_direccion                 in varchar2,
                                  Pv_tiene_garante             in varchar2,
                                  Pv_estado_tc                 in varchar2,
                                  Pv_obs                       in varchar2,
                                  Pn_codigo_sucursal           in number,
                                  Pn_codigo_agencia            in number,
                                  Pv_email                     in varchar2,
                                  Pv_vinculado                 in varchar2,
                                  Pv_codigo_terminal           in varchar2,
                                  Pn_codigo_usuario            in number,
                                  pv_error                     out varchar2,
                                  pn_codigo_canal              IN NUMBER DEFAULT 4,
                                  pv_tipo_solicitud            IN VARCHAR2 DEFAULT 'V');
                                  
  --===================================================================
  --===================================================================
  PROCEDURE P_GUARDA_TC_TAB_AMORTIZA(pv_numero_autorizacion     in varchar2,
                                     pv_id_numero_tarjeta       in varchar2,
                                     pn_num_cuota               in number,
                                     pn_valor_cuota             in number,
                                     pn_interes                 in number,
                                     pn_capital                 in number,
                                     pn_saldo                   in number,
                                     pn_num_registro            in number,
                                     pn_codigo_empresa          in number,
                                     pn_codigo_sucursal         in number,
                                     pn_codigo_agencia          in number,
                                     pn_codigo_usuario          in number,
                                     pv_nombre_maquina          in varchar2,
                                     pv_modulo                  in varchar2,
                                     pn_total                   in number,
                                     pn_total_interes           IN NUMBER,
                                     pn_valor_solca             IN NUMBER,
                                     pd_fecha_pago              IN DATE,                                     
                                     Pv_CodigoError             out varchar2);
                                     
  --===================================================================
  --===================================================================
  PROCEDURE P_BUSCA_TC_TAB_AMORTIZACION(pv_numero_autorizacion    in varchar2,
                                        pv_id_numero_tarjeta      in varchar2,
                                        pv_modulo                 in varchar2,
                                        C_TABLA                   out ref_cursor,
                                        Pv_CodigoError            out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_TIPOS_CANAL(pn_codigo_usuario         in number,
                          pn_codigo_sucursal        in number,
                          C_CANAL                   out ref_cursor,
                          Pv_CodigoError            out varchar2);
                         
                         
--===================================================================
  --===================================================================
  PROCEDURE P_GRABAR_COMENTARIOS_GESTION(pn_codigo_usuario         in number,
                                         pn_codigo_empresa         in number,
                                         pn_numero_solicitud       in number,
                                         pv_comentario             in varchar2,
                                         Pv_CodigoError            out varchar2);
                                        
--===================================================================
  --===================================================================
  PROCEDURE P_BUSCA_GESTIONTC_SOLICITUD(pn_numero_solicitud    in number,
                                        pn_codigo_empresa      in number,
                                        C_DATOS                out ref_cursor,
                                        Pv_CodigoError         out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_TC_ESTADO_CUENTA(pv_nombrecliente              in varchar2,
                                     pv_identifica                 in varchar2,
                                     pv_tarjetaclientemask         in varchar2,
                                     pv_direccion                  in varchar2,
                                     pv_ciudad                     in varchar2,
                                     pv_telefono1                  in varchar2,
                                     pv_telefono2                  in varchar2,
                                     pv_cupolocal                  in varchar2,
                                     pv_utilizadolocal             in varchar2,
                                     pv_saldodiferido              in varchar2,
                                     pv_disponiblelocal            in varchar2,
                                     pv_cuotadelmeslocal           in varchar2,
                                     pv_debitoslocal               in varchar2,
                                     pv_diferidocuotalocaltotal    in varchar2,
                                     pv_pagominimolocal            in varchar2,
                                     pv_fechaemision               in varchar2,
                                     pv_fechacorteanterior         in varchar2,
                                     pv_fechacorte                 in varchar2,
                                     pv_numpagosvencidoslocal      in varchar2,
                                     pv_fechapago                  in varchar2,
                                     pv_pagosvencidoslocal         in varchar2,
                                     pv_saldoactuallocal           in varchar2,
                                     pv_saldoanteriorlocal         in varchar2,
                                     pv_CreditosLocal              in varchar2,
                                     pv_DebitosLocalTot            in varchar2,
                                     pv_SaldoCapitalAnterior       in varchar2,
                                     pv_DiasCorte                  in varchar2,
                                     pv_TasaIntRotativo            in varchar2,
                                     pv_CapitalVencido             in varchar2,
                                     pv_DiasMora                   in varchar2,
                                     pv_FechaIniVencido            in varchar2,
                                     pv_TasaDeMora                 in varchar2,
                                     pv_TasaEfectiva               in varchar2,
                                     pv_Factor02                   in varchar2,
                                     pv_Factor03                   in varchar2,
                                     pv_Factor06                   in varchar2,
                                     pv_Factor09                   in varchar2,
                                     pv_Factor12                   in varchar2,
                                     pv_Factor18                   in varchar2,
                                     pv_Factor24                   in varchar2,
                                     pv_Factor36                   in varchar2,
                                     pv_Factor48                   in varchar2,
                                     pv_CostoDesc01                in varchar2,
                                     pv_CostoVal01                 in varchar2,
                                     pv_CostoDesc02                in varchar2,
                                     pv_CostoVal02                 in varchar2,
                                     pv_CostoDesc03                in varchar2,
                                     pv_CostoVal03                 in varchar2,
                                     pv_CostoDesc04                in varchar2,
                                     pv_CostoVal04                 in varchar2,
                                     pv_CostoDesc05                in varchar2,
                                     pv_CostoVal05                 in varchar2,
                                     pv_CostoDesc06                in varchar2,
                                     pv_CostoVal06                 in varchar2,
                                     pv_CostoDesc07                in varchar2,
                                     pv_CostoVal07                 in varchar2,
                                     pv_CostoDesc08                in varchar2,
                                     pv_CostoVal08                 in varchar2,
                                     pv_CostoDesc09                in varchar2,
                                     pv_CostoVal09                 in varchar2,
                                     pv_CostoDesc10                in varchar2,
                                     pv_CostoVal10                 in varchar2,
                                     pv_CostoDesc11                in varchar2,
                                     pv_CostoVal11                 in varchar2,
                                     pv_CostoDesc12                in varchar2,
                                     pv_CostoVal12                 in varchar2,
                                     pv_TarjetaTrx                 in varchar2,
                                     pv_NombreTarjeta              in varchar2,
                                     pv_FchTrx                     in varchar2,
                                     pv_Referencia                 in varchar2,
                                     pv_descripcion                in varchar2,
                                     pv_DiferidoNumCuota           in varchar2,
                                     pv_DiferidoPlazo              in varchar2,
                                     pv_TransCodeAbr               in varchar2,
                                     pv_Valor                      in varchar2,
                                     pv_SourceAmount               in varchar2,
                                     pv_TasaCambio                 in varchar2,
                                     pv_DiferidoSaldoLocal         in varchar2,
                                     pv_DebitoCredito              in varchar2,
                                     pv_DebitosTot                 in varchar2,
                                     pv_CreditosTot                in varchar2,
                                     pv_CodCuentaCab               in varchar2,
                                     pv_CodCliente                 in varchar2,
                                     pv_FchTrxF3                   in varchar2,
                                     pv_CicloFacturacion           in varchar2,
                                     pv_aamm                       in varchar2,
                                     pv_TarjetaCliente             in varchar2,
                                     pv_Procentaje_01              in varchar2,
                                     pv_Procentaje_02              in varchar2,
                                     pv_Procentaje_03              in varchar2,
                                     pv_PgoInicial_10              in varchar2,
                                     pv_PgoInicial_30              in varchar2,
                                     pv_PgoInicial_50              in varchar2,
                                     pv_PgoMensualxAnio_10         in varchar2,
                                     pv_PgoMensualxAnio_30         in varchar2,
                                     pv_PgoMensualxAnio_50         in varchar2,
                                     pv_FinPagoAnio_10             in varchar2,
                                     pv_FinPagoAnio_30             in varchar2,
                                     pv_FinPagoAnio_50             in varchar2,
                                     pv_Ahorro_10                  in varchar2,
                                     pv_Ahorro_30                  in varchar2,
                                     pv_Ahorro_50                  in varchar2,
                                     pv_Npera_anio                 in varchar2,
                                     pv_Nper_mes                   in varchar2,
                                     pv_Pgoproyectado              in varchar2,
                                     pd_fecha_archivo              in date,
                                     pv_num_registro               in number,
                                     Pv_CodigoError                out varchar2);

end PK_TARJETAS_CREDITO;