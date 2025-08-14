create or replace package PK_TARJETAS_CREDITO is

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
                              pv_proceso                in varchar2,
                              pn_valor_reposicion       in number,
                              pv_observaciones          in varchar2,
                              pn_codigo_agencia         in number,
                              pv_tipo_tarjeta           in varchar2,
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
 --Descipcion: Procedimiento para el pago con efectivo
  --===============================================================
  PROCEDURE P_GRABA_PAGOS_TARCRED_EFEC (Pn_codigo_empresa    in number,
                                  Pn_codigo_sucursal   in number,
                                  Pn_codigo_usuario    in number,
                                  Pv_Id_numero_tarjeta in varchar2,
                                  Pn_ValorPagoTar      in number,
                                  Pv_Error             out varchar2,
                                  pn_Sec_NumPago     OUT number,
                                  pn_codigo_canal      IN number default 4,
                      pv_motivo_pago       IN varchar2 DEFAULT 'OK'
);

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
								  pv_motivo_pago       IN varchar2 DEFAULT 'OK',
								  pv_num_tarjeta_enmascarada IN VARCHAR2 DEFAULT ''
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
  PROCEDURE P_BUSCAR_SOCIO_PAGOS( pv_criterio       in varchar2,
                                  pv_busca          in varchar2,
                                  pn_codigo_socio   in number,
                                  C_DATOS           out ref_cursor,
                                  pv_error          out varchar2);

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
                                      pv_num_tarjeta_enmascarada  in varchar2,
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
                                  C_DATOS_SOCIO        out ref_cursor,
                                  C_CUENTAS             out ref_cursor,
                                  C_ING_EGR_TC_I        out ref_cursor,
                                  C_ING_EGR_TC_E        out ref_cursor,
                                  C_ACT_PAS_TC_A        out ref_cursor,
                                  C_ACT_PAS_TC_P        out ref_cursor,
                                  C_DIRECCION_ENTREGA   out ref_cursor,
                                  C_INFTEC_5C           out ref_cursor,
                                  C_CALIFICA_EQUIFAX    out ref_cursor,
                                  C_GARANTE             out ref_cursor,
                                  C_REF_PERSONALES      out ref_cursor
                                  );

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
                                                pv_tarjetareal_mask          in varchar2,
                                                pv_seguro                    in varchar2,                    
                                                pv_fchactivacion_seguro      in varchar2,
                                                pv_fchcancela_seguro         in varchar2,
                                                pn_saldo_insoluto            in number,
                                                pv_tipotarjeta               in varchar2,
                                                pv_diasprom                  in varchar2,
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

  --==RECOMPENSAS==--
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_RECOMPENSAS(pv_accion               in varchar2,
                                 pn_codigo_persona       in number,
                                 pv_id_numero_tarjeta    in varchar2,
                                 pv_tipo_tarjeta         in varchar2,
                                 pn_valor_plan           in number,
                                 pd_fecha_vigencia       in date,
                                 pn_codigo_empresa       in number,
                                 pn_codigo_agencia       in number,
                                 pn_codigo_sucursal      in number,
                                 pn_codigo_usuario       in number,
                                 pv_nombre_maquina       in varchar2,
                                 pv_estado               in varchar2,
                                 pn_codigo_canal         in number,
                                 pn_codigo_recompensa    in out number,
                                 pv_error                out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_RECOMPENSAS(pv_tipo_busqueda   in varchar2,
                                pn_param_number    in number,
                                pv_param_varchar   in varchar2,
                                pd_fecha_inicial   in date,
                                pd_fecha_final     in date,
                                C_RECOMPENSAS      out ref_cursor,
                                pv_error           out varchar2);
                                 
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_IMP_RECOMPENSAS(pn_codigo_recompensa    in number,
                                    pn_codigo_empresa       in number,
                                    C_DATOS_IMP_RECOM       out ref_cursor,
                                    pv_error                out varchar2);
  --===============================================================
  --===============================================================
  PROCEDURE P_ELIMINA_TABLA_AMORTIZACION_REVERSO_AVANCE(pv_numero_autorizacion  in varchar2,
					                                    pv_id_tarjeta       in varchar2,
					                                    pv_motivo_reverso   in varchar2,
					                                    pn_canal            IN NUMBER,
					                                    pv_error            out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_HISTORIAL_TARJETAS_SOCIO(pn_codigo_socio        in number,
                                       C_HISTORIAL            out ref_cursor,
                                       pv_Error               out varchar2);

  --==REFERENCIAS PERSONALES
  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_PARENTESCO(pv_codigo_opcion  in varchar2,      
                               C_LISTA           out ref_cursor,
                               pv_error          out varchar2);
                               
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_REF_PERSONALES(pn_numero_solicitud       in number,
                                    pv_nombres                in varchar2,
                                    pv_identificacion         in varchar2,
                                    pv_direccion              in varchar2,
                                    pv_telefono               in varchar2,
                                    pn_codigo_parentesco      in number,
                                    pn_codigo_empresa         in number,
                                    pn_codigo_sucursal        in number,
                                    pn_codigo_agencia         in number,
                                    pn_codigo_usuario         in number,
                                    pv_nombre_maquina         in varchar2,
                                    pv_error                  out varchar2);
                                    
  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_REF_PERSONALES(pn_numero_solicitud    in number,
                                   C_LISTA                out ref_cursor,
                                   pv_error               out varchar2);
                                   
  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_SOLICITUDES_PROB(pv_tipo_busqueda       in varchar2,
                                      pn_numero_solicitud    in number,
                                      pd_fecha_inicial       in date,
                                      pd_fecha_final         in date,
                                      C_LISTA                out ref_cursor,
                                      pv_error               out varchar2);
                                      
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_ACTAS_SOLI_CAB(pv_accion             in varchar2,
                                    pv_observaciones      in varchar2,
                                    pd_fecha_acta         in date,
                                    pn_codigo_empresa     in number,
                                    pn_codigo_agencia     in number,
                                    pn_codigo_sucursal    in number,
                                    pn_codigo_usuario     in number,
                                    pv_nombre_maquina     in varchar2,
                                    pv_estado             in varchar2,
                                    pn_numero_acta        in out number,
                                    pv_error              out varchar2);                                      

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_ACTAS_SOLI_DET(pn_numero_acta        in number,
                                    pn_numero_solicitud   in number,
                                    pn_num_reg            in number,
                                    pv_error              out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSQUEDA_ACTAS_SOLICITUD(pv_tipo_busqueda      in varchar2,
                                       pd_fecha_inicial      in date,
                                       pd_fecha_final        in date,
                                       pn_numero_acta        in number,
                                       C_ACTAS               out ref_cursor,
                                       pv_error              out varchar2);
                                       
  --===============================================================
  --===============================================================
  PROCEDURE P_BUSQUEDA_SUCURSALES_SOLI(C_SUCURSALES          out ref_cursor,
                                       pv_error              out varchar2);
                                       
  --==AMPLIACION DE CUPO
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_SOCIOS_AMPLIACION_CUPO(pn_codigo_socio       in number,
                                           C_DATOS_SOCIO         out ref_cursor,
                                           pv_error              out varchar2);
                                           
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_EST_AMP_CUPO_TAR_ADI(pn_numero_ampliacion     in number,
                                           pv_estado_ampliacion     in varchar2,
                                           pn_codigo_agencia        in number,
                                           pn_codigo_sucursal       in number,
                                           pn_codigo_usuario        in number,
                                           pv_nombre_maquina        in varchar2,
                                           pn_codigo_canal          in number,
                                           pv_proceso               in varchar2,
                                           pv_observaciones         in varchar2,
                                           pv_error                 out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_AMPLIACION_CUPO(pn_numero_solicitud        in number,
                                      pn_codigo_socio            in number,
                                      pn_cupo_actual             in number,
                                      pn_cupo_solicitado         in number,
                                      pv_estado_solicitud_amp    in varchar2,
                                      pn_codigo_empresa          in number,
                                      pn_codigo_agencia          in number,
                                      pn_codigo_sucursal         in number,
                                      pn_codigo_usuario          in number,
                                      pv_nombre_maquina          in varchar2,
                                      pn_codigo_canal            in number,
                                      pv_observaciones           in varchar2,
                                      pv_tipo_solicitud          in varchar2,
                                      pv_id_numero_tarjeta       in varchar2,
                                      pn_numero_ampliacion       in out number,
                                      pv_error                   out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_AMPLIACION_CUPO(pv_tipo_busqueda     in varchar2,
                                    pd_fecha_inicial     in date,
                                    pd_fecha_final       in date,
                                    pv_param_varchar     in varchar2,
                                    pn_param_number      in number,
                                    C_DATOS_AMP_CUPO     out ref_cursor,
                                    pv_error             out varchar2);
                                           
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_AMPLIACION_CUPO(pn_numero_ampliacion     in number,
                                    C_DATOS_SOLI_AMP_CUPO    out ref_cursor,
                                    C_DATOS_SOLICITUD        out ref_cursor,
                                    C_ING_EGR_TC_I           out ref_cursor,
                                    C_ING_EGR_TC_E           out ref_cursor,
                                    C_ACT_PAS_TC_A           out ref_cursor,
                                    C_ACT_PAS_TC_P           out ref_cursor,
                                    pv_error                 out varchar2);
                                       
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_OBS_REVISION_AMP_CUPO(pn_numero_ampliacion     in number,
                                            pv_estado_solicitud_amp  in varchar2,
                                            pv_observaciones         in varchar2,
                                            pn_codigo_agencia        in number,
                                            pn_codigo_sucursal       in number,
                                            pn_codigo_usuario        in number,
                                            pv_nombre_maquina        in varchar2,
                                            pn_codigo_canal          in number,
                                            pv_error                 out varchar2);
                                       
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_PRE_APROB_AMP_CUPO(pn_numero_ampliacion     in number,
                                         pv_estado_solicitud_amp  in varchar2,
                                         pn_cupo_aprobado         in number,
                                         pv_observaciones_aprob   in varchar2,
                                         pn_codigo_empresa        in number,
                                         pn_codigo_agencia        in number,
                                         pn_codigo_sucursal       in number,
                                         pn_codigo_usuario        in number,
                                         pv_nombre_maquina        in varchar2,
                                         pn_codigo_canal          in number,
                                         pv_error                 out varchar2);
                                    
  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_SOLICITUDES_APROB_AMP_CUPO(pv_tipo_busqueda    in varchar2,
                                               pd_fecha_ini        in date,
                                               pd_fecha_fin        in date,
                                               pn_param_number     in number,
                                               pv_param_varchar    in varchar2,
                                               C_LISTA_SOLI        OUT ref_cursor,
                                               pv_error            out varchar2);
                                               
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_APROB_AMP_CUPO(pn_numero_ampliacion     in number,
                                     pv_estado_solicitud_amp  in varchar2,
                                     pn_codigo_empresa        in number,
                                     pn_codigo_agencia        in number,
                                     pn_codigo_sucursal       in number,
                                     pn_codigo_usuario        in number,
                                     pv_nombre_maquina        in varchar2,
                                     pn_codigo_canal          in number,
                                     pv_observaciones         in varchar2,
                                     pv_error                 out varchar2);

  --==REPOSICION TARJETA
  --===============================================================
  --===============================================================
  PROCEDURE P_VALIDA_TARJETA_SOCIO(pn_codigo_socio     in number,
                                   C_DATOS_TARJETA      out ref_cursor,
                                   pv_error             out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_IMP_REPOSICION(pn_codigo_socio        in number,
                                   pv_id_numero_tarjeta   in varchar2,
                                   C_DATOS_TARJETA        out ref_cursor,
                                   pv_error               out varchar2);
                                   
  --===TARJETA ADICIONAL
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_SOLI_TARJETA_ADICIONAL(pn_numero_solicitud         in number,
                                             pn_codigo_socio             in number,
                                             pn_codigo_socio_benef       in number,
                                             pn_codigo_parentesco        in number,
                                             pv_nombre_plastico          in varchar2,
                                             pn_cupo_soli_tar_adi        in number,
                                             pn_porce_cupo_soli          in number,
                                             pv_email_benef              in varchar2,
                                             pv_estado_soli_tar_adi      in varchar2,
                                             pv_observaciones            in varchar2,
                                             pn_codigo_empresa           in number,
                                             pn_codigo_agencia           in number,
                                             pn_codigo_sucursal          in number,
                                             pn_codigo_usuario           in number,
                                             pv_nombre_maquina           in varchar2,
                                             pn_codigo_canal             in number,
                                             pv_tipo_solicitud           in varchar2,
                                             pn_numero_soli_tar_adi      in out number,
                                             pv_error                    out varchar2);
                                   
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_SOLICITUD_TAR_ADI(pn_numero_soli_tar_adi   in number,
                                      C_DATOS_AMP_CUPO         out ref_cursor, 
                                      C_DATOS_SOLICITUD        out ref_cursor, 
                                      pv_error                 out varchar2);
                                      
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_BENEFICIARIO(pn_codigo_socio     in number,
                                 C_DATOS_BENEF       out ref_cursor,  
                                 pv_error            out varchar2);
                                      
  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_TARJETA_ADICIONAL(pv_tipo_busqueda     in varchar2,
                                      pd_fecha_inicial     in date,
                                      pd_fecha_final       in date,
                                      pv_param_varchar     in varchar2,
                                      pn_param_number      in number,
                                      C_DATOS_AMP_CUPO     out ref_cursor,
                                      pv_error             out varchar2);

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_SOCIOS_TC_ADICIONAL(pv_accion                    in varchar2,
                                         pn_codigo_socio              in number,
                                         pv_tipo_identificacion       in varchar2,
                                         pv_numero_identificacion     in varchar2,
                                         pv_pais_nacimiento           in varchar2,
                                         pv_provincia_nacimiento      in varchar2,
                                         pv_ciudad_nacimiento         in varchar2,
                                         pv_primer_apellido           in varchar2,
                                         pv_segundo_apellido          in varchar2,
                                         pv_primer_nombre             in varchar2,
                                         pv_segundo_nombre            in varchar2,
                                         pv_genero                    in varchar2,
                                         pd_fecha_nacimiento          in varchar2,
                                         pv_pais_nacimiento_1         in varchar2,
                                         pv_provincia_nacimiento_1    in varchar2,
                                         pv_ciudad_nacimiento_1       in varchar2,
                                         pv_nacionalidad              in varchar2,
                                         pv_estado_civil              in varchar2,
                                         pv_profesion                 in varchar2,
                                         pv_nivel_academico           in varchar2,
                                         pv_situacion_actual          in varchar2,
                                         pv_actividad_economica       in varchar2,
                                         pv_correo_electronico        in varchar2,
                                         pn_codigo_cliente_captec     in varchar2,
                                         pv_id_numero_tarjeta         in varchar2,
                                         pn_codigo_empresa            in number,
                                         pn_codigo_agencia            in number,
                                         pn_codigo_sucursal           in number,
                                         pn_codigo_usuario            in number,
                                         pv_nombre_maquina            in varchar2,
                                         pv_error                     out varchar2);                                   
                                               
  --===============================================================
  --===============================================================
  PROCEDURE P_ACTUALIZA_SOCIOS_TC_ADICIONAL(pn_codigo_cliente_captec     in varchar2,
                                            pn_codigo_socio              in number,
                                            pv_id_numero_tarjeta         in varchar2,
                                            pv_error                     out varchar2);
                                            
  --===============================================================
  --===============================================================
  PROCEDURE P_ACTUALIZA_NUM_TARJETA_ADI(Pn_codigo_empresa             in number,
                                        Pn_Sec_creacion_TarjCoop      in number,
                                        Pv_Id_numero_tarjeta          in varchar2,
                                        pv_numero_real_tarjeta_adi    in varchar2,   
                                        pv_estado_act_tarjeta_adi     in varchar2,
                                        pv_nombre_tarjeta_adi         in varchar2,
                                        Pv_Error                      out varchar2);

                                        
  --===============================================================
  --===============================================================
  PROCEDURE P_ACTUALIZA_SOLI_TAR_ADI(pn_numero_soli_tar_adi   in number,
                                     pv_estado_soli_tar_adi   in varchar2,
                                     pn_cupo_aprobado         in number,
                                     pv_observaciones         in varchar2,
                                     pn_codigo_empresa        in number,
                                     pn_codigo_agencia        in number,
                                     pn_codigo_sucursal       in number,
                                     pn_codigo_usuario        in number,
                                     pv_nombre_maquina        in varchar2,
                                     pn_codigo_canal          in number,
                                     pv_id_num_tarjeta_prin   in varchar2,
                                     pn_codigo_cliente        in number,
                                     pv_id_num_tarjeta_adi    in varchar2,
                                     pn_Sec_creacion_TarjCoop out number, 
                                     pv_error                 out varchar2);

end PK_TARJETAS_CREDITO;
/
create or replace package body PK_TARJETAS_CREDITO is

--===============================================================
  --=============================================================
  PROCEDURE P_OBTENER_CREDENCIALES(pn_codigo          in number,
                                   C_DATOS            out ref_cursor,
                                   pv_error           out varchar2)
  is
  BEGIN
      OPEN C_DATOS FOR
        select * from TC_CREDENCIALES
        where codigo = pn_codigo;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales: ' || sqlerrm;
  END P_OBTENER_CREDENCIALES;

  --===============================================================
  --===============================================================
  PROCEDURE P_GRABAR_TRANSA_AVANCES(pv_accion                     in varchar2,
                                    Pv_Id_numero_tarjeta          in varchar2,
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
                                    pn_codigo_canal       IN number default 4)
  IS
    ln_id      number:=0;
    Ln_NumeroTrx number:=0;
    Lv_Error     varchar2(800):=null;
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
      select nvl(max(id),0) + 1
      into ln_id
      from TC_TRANSA_AVANCES;
      exception when others then
        pv_error:= 'Error al momento de generar la secuencia: ' || sqlerrm;
        return;
      end;
     begin
      insert into TC_TRANSA_AVANCES
      values( Pv_Id_numero_tarjeta,--            VARCHAR2(15),
              pn_valor,--                     NUMBER(15,2),
              pv_numero_autorizacion,--       VARCHAR2(20),
              pn_codigo_empresa,--            NUMBER(4),
              pn_codigo_sucursal,--           NUMBER(4),
              pn_codigo_agencia,--            NUMBER(4),
              pn_codigo_usuario,--            NUMBER(5),
              pv_codigo_maquina,--            VARCHAR2(200),
              sysdate,-- fecha_registro            DATE,              
              pv_estado,--estado                    VARCHAR2(1),
              null,--codigo_suc_anula          NUMBER(4),
              null,--codigo_agen_anula         NUMBER(4),
              null,--codigo_usu_anula          NUMBER(5),
              null,--codigo_maquina_anula      VARCHAR2(200),
              null,--observaciones_anula       VARCHAR2(700),
              null,--fecha_anula               DATE,
              null, --numero_autorizacion_anula VARCHAR2(20)
              ln_id,
              pv_forma_pago,--                   VARCHAR2(20),
              pn_plazo, --                        NUMBER
              pn_codigo_canal,
              pn_tasa_nominal--                     NUMBER--
              );

              pn_id:=ln_id;
    exception when others then
      Pv_Error:='El socio no mantiene una tarjeta activa... '||pv_numero_autorizacion||'. '||sqlerrm;
      return;
    end;
   else--REVERSO O TRANSACCION DE ACREDITACION
     
     --SOLO SI ES ESTADO T=TRANSACCION GENERO LA NC POR EL VALOR DEL AVANCE A LA CUENTA DEL SOCIO
     --y cuando es R=reverso solo actualiza el estado     
     if pv_estado='T' then
       if pv_numero_autorizacion = '-1' then
         Pv_Error:='Numero de autorizacion no valido: ' || pv_numero_autorizacion || ' verifique la informacion.';
         return;
       end if;
        /*for c in (select a.codigo_socio, codigo_cliente, nombre_plastico, bin, a.id_numero_tarjeta, cuen_numero_cuenta,mcli_numero_id,
                         case when sing_tipopersona = 1 then b.mcli_apellido_pat||' '||b.mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end nombres,
                         b.codigo_sucursal sucursal_socio, c.valor, c.codigo_sucursal
                  from tc_tarjetas_activas a,socios b, tc_transa_avances c
                  where a.id_numero_tarjeta = c.id_numero_tarjeta
                  and a.codigo_empresa = c.codigo_empresa
                  and c.estado='P'
                  and a.codigo_socio = b.codigo_socio
                  and a.codigo_empresa = b.codigo_empresa
                  and numero_autorizacion = pv_numero_autorizacion
                  and a.codigo_empresa = Pn_codigo_empresa)*/
        for c in ( select a.codigo_socio, 
                          a.codigo_cliente, 
                          a.nombre_plastico, 
                          bin, 
                          a.id_numero_tarjeta, 
                          cuen_numero_cuenta, 
                          p.numero_identificacion as mcli_numero_id,
                            
                          case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
                          else pnn.razon_social 
                          end as nombres,
                            
                         ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as sucursal_socio, 
                          c.valor, 
                          c.codigo_sucursal
                            
                   from tc_tarjetas_activas a
                        inner join VIMACOOP.pers_personas p on a.codigo_socio = p.codigo_persona
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = a.codigo_socio
                        left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = a.codigo_socio
                        left  join tc_transa_avances c on c.id_numero_tarjeta = a.id_numero_tarjeta
                   where c.estado          = 'P'
                   and numero_autorizacion = pv_numero_autorizacion )                   
        loop
              --Crear la transaccion para el debito de la cuenta cuando es Pago de Tarjeta propia
              PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_codigo_empresa,
                                                   1,
                                                   1,--CODIGO_TIPO_CLI,
                                                   1,--PRODUCTO AhV,
                                                   1,--CODIGO_MONEDA,
                                                   131,--CODCONCEPTO,
                                                   c.cuen_numero_cuenta,
                                                   c.mcli_numero_id, --cedula
                                                   3,--CODTRANSACCION,
                                                   pv_numero_autorizacion,
                                                   round(c.valor,2),
                                                   0,
                                                   'Avance de Efectivo de Tarj.Cred.#:'||c.id_numero_tarjeta||' Numpag:'||pv_numero_autorizacion,
                                                   Pn_codigo_sucursal,
                                                   1,--CODIGO_AGENCIA,
                                                   'SERVER',
                                                   Pn_codigo_usuario,
                                                   c.sucursal_socio,--sucursal del socio
                                                   null, --cuenta contable que mod. en transa
                                                   Ln_NumeroTrx,
                                                   Lv_Error);
              if LV_ERROR is not null then
                PV_ERROR:='Error Debito de Ahorros a la Vista: ' || LV_ERROR;
                return;
              end if;
        end loop;
     end if;  
     
     --actualizo el estado ya sea de la transaccion de avance o del reverso
     begin
       update TC_TRANSA_AVANCES
       set estado = pv_estado,
           codigo_suc_modifica = pn_codigo_sucursal,
           codigo_agen_modifica = pn_codigo_agencia,
           codigo_usu_modifica  = pn_codigo_usuario,
           codigo_maquina_modifica = pv_codigo_maquina,
           observaciones_modifica = pv_observaciones_modifica,
           fecha_modifica = sysdate,
           numero_autorizacion_modifica = pv_num_auto_modifica
       where numero_autorizacion = pv_numero_autorizacion;
     exception when others then
      Pv_Error:='Error al reversar el avance. '||pv_numero_autorizacion||'. '||sqlerrm;
      return;
     end;

   end if;--GRABAR

   /*if LV_ERROR is null then
     commit;
   else
     rollback;
     return;
   end if;*/         
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion. '||pv_numero_autorizacion||'. '||sqlerrm;
    return;
  END P_GRABAR_TRANSA_AVANCES;

  --===============================================================
  --===============================================================
  PROCEDURE P_ACTUALIZA_AVANCES(pv_accion                     in varchar2,
                                pn_id                         in number,
                                pv_numero_autorizacion        in varchar2,
                                pv_num_auto_modifica          in varchar2,
                                pv_error                      out varchar2)
  IS
  BEGIN
    if pv_accion = 'GRABAR' then
     begin
       update TC_TRANSA_AVANCES
       set numero_autorizacion = pv_numero_autorizacion
       where id = pn_id;
     exception when others then
      Pv_Error:='Error al actualizar la informacion. Aut.# '||pv_numero_autorizacion||' '||sqlerrm;
      return;
     end;
     
     begin
       update TC_TABLA_AMORTIZACION
       set numero_autorizacion = pv_numero_autorizacion
       where numero_autorizacion = pn_id;
     exception when others then
      Pv_Error:='Error al actualizar tabla amortizacion Aut.# '||pv_numero_autorizacion||' ID: '|| pn_id || sqlerrm;
      return;
     end;
   else--REVERO O AUTORIZACION
     begin
       update TC_TRANSA_AVANCES
       set numero_autorizacion_modifica = pv_num_auto_modifica
       where numero_autorizacion = pv_numero_autorizacion;
     exception when others then
      Pv_Error:='Error al actualizar la informacion. Aut.# '||pv_numero_autorizacion||' '||sqlerrm;
      return;
     end;
   end if;--GRABAR
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al actualizar la informacion.  Aut.# '||pv_numero_autorizacion||' '||sqlerrm;
    return;
  END P_ACTUALIZA_AVANCES;

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_TRANSA_AVANCES(pn_codigo_usuario  in number,
                                   C_DATOS            out ref_cursor,
                                   pv_error           out varchar2)
  is
  BEGIN
      OPEN C_DATOS FOR
        select id_numero_tarjeta numero_tarjeta, valor, numero_autorizacion, codigo_empresa,
               codigo_sucursal, codigo_agencia, codigo_usuario, codigo_maquina, fecha_registro,
               estado, codigo_suc_modifica, codigo_agen_modifica, codigo_usu_modifica,
               codigo_maquina_modifica, observaciones_modifica, fecha_modifica, numero_autorizacion_modifica,
               id
        from TC_TRANSA_AVANCES
        where estado = 'P'
        and trunc(fecha_registro) = trunc(sysdate)
        and codigo_usuario = pn_codigo_usuario
        order by fecha_registro;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales: ' || sqlerrm;
  END P_LISTA_TRANSA_AVANCES;


  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_SOCIO(pn_codigo_socio     in number,
                          pn_codigo_empresa   in number,
                          C_DATOS             out ref_cursor,
                          pv_error            out varchar2)
  is
   ln_existe_socio    number:=0;
  BEGIN
    begin
      select count(*)
      into ln_existe_socio
      from TC_SOLICITUD_MASIVO_TC
      where codigo_socio = pn_codigo_socio
      and estado = 'P';
    exception when others then
      pv_error:='Error verificar socio: ' || sqlerrm;
      return;
    end;
      
      OPEN C_DATOS FOR
       /*select CODIGO_IDENTIFICACION,MCLI_NUMERO_ID,
       MCLI_APELLIDO_MAT,MCLI_APELLIDO_PAT,F_SEPARA_NOMBRES(TRIM(MCLI_NOMBRES),1) NOMBRE1, F_SEPARA_NOMBRES(TRIM(MCLI_NOMBRES),2) NOMBRE2,
       MCLI_FECNACI,email,
       decode(CODIGO_ESTADO_CIVIL,1,'C',2,'S',4,'V',3,'D',5,'UL') estado_civil,
       a.codigo_profesion, a.mcli_sexo,
       (select sum(valor) from socios_ingresos_egresos_cred where codigo_socio=a.codigo_socio and tipo='I') total_ingresos,
       '001' nacionalidad,'02' ingresos, '04' actividad_economica, '0101' ciudad, '01' codtelefono, '000000000' numtelefono,
       ln_existe_socio existe_socio
       from  SOCIOS a
       where codigo_socio   = pn_codigo_socio
       and   codigo_empresa = pn_codigo_empresa;*/
        SELECT  p.codigo_tipo_identificacion   as codigo_identificacion,
                
                (select abreviado
                 from vimacoop.sifv_tipos_identificaciones
                 where codigo_tipo_identificacion = p.codigo_tipo_identificacion
                 and estado = 1) id_abreviado,
                  
                p.numero_identificacion        as mcli_numero_id,
                pn.apellido_materno            as mcli_apellido_mat, 
                pn.apellido_paterno            as mcli_apellido_pat, 
                f_separa_nombres(pn.nombres,1) as nombre1, 
                f_separa_nombres(pn.nombres,2) as nombre2,
                pn.fecha_nacimiento            as mcli_fecnaci,
                
                218 pais,
                '01' provincia, 
                
              ( select correo_electronico from VIMACOOP.pers_correos_electronicos
                where codigo_persona = pn.codigo_persona
                and   principal      = 1
                and   estado         = 1) as email,
                                         
                case when pn.codigo_estado_civil = 1 then 'C'
                     when pn.codigo_estado_civil = 2 then 'S'
                     when pn.codigo_estado_civil = 3 then 'D'
                     when pn.codigo_estado_civil = 4 then 'V'
                     when pn.codigo_estado_civil = 5 then 'UL'
                else 'no_definido' 
                end as estado_civil,                                 
                
                pn.codigo_profesion, 
                pn.codigo_genero as mcli_sexo,
                
                (select codigo_alterno 
                from vimacoop.sifv_generos
                where codigo_genero = pn.codigo_genero
                and estado = 1) genero,
                
              ( select sum(valor) 
                from socios_ingresos_egresos_cred 
                where codigo_socio = pn.codigo_persona and tipo='I'
              ) as total_ingresos,
              
                '001'           as nacionalidad,
                '02'            as ingresos, 
                '04'            as actividad_economica, 
                '0101'          as ciudad, 
                '01'            as codtelefono, 
                '000000000'     as numtelefono,
                ln_existe_socio as existe_socio,
                p.codigo_persona codigo_socio,
                case when pn.codigo_nivel_instruccion = 1 then '01'
                     when pn.codigo_nivel_instruccion = 2 then '01'
                     when pn.codigo_nivel_instruccion = 3 then '02'
                     when pn.codigo_nivel_instruccion = 4 then '07'
                     when pn.codigo_nivel_instruccion = 5 then '08'
                     when pn.codigo_nivel_instruccion = 6 then '05'      
                     when pn.codigo_nivel_instruccion = 7 then '00'
                     when pn.codigo_nivel_instruccion = 8 then '05'
                     when pn.codigo_nivel_instruccion = 9 then '05'
                       else '01' end codigo_nivel_instruccion,
               '03' situacion_actual--03 socio civil
                
        FROM  VIMACOOP.pers_personas p
            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.codigo_persona   = pn_codigo_socio;       
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener los datos del socio: ' || sqlerrm;
  END P_DATOS_SOCIO;

  --===================================================================================
  --===================================================================================
  PROCEDURE P_OBTIENE_CUENTAS(Pn_CodigoSocio   in number,
                              C_CUENTAS        out REF_CURSOR,
                              pv_error         out varchar2)
  IS
  BEGIN

      open C_CUENTAS for
        SELECT cuen_numero_cuenta,cuen_nombre,cuen_nombre_bene,cuen_saldo_disp saldo
        FROM   CAPTA_CUENTAS_SOCIOS
        WHERE  codigo_socio          = Pn_CodigoSocio
        AND     codigo_estado       <> 2 -- cuenta cerrada
        AND    codigo_producto       = 1  --saca solo ahorros a la vista
        AND    codigo_act_financiera = 1
        AND (cod_menor_edad = 0 or cod_menor_edad is null)
        AND    codigo_tipo_cli       = 1;

  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las cuentas del socio: ' || sqlerrm;
  END P_OBTIENE_CUENTAS;

  --===================================================================================
  --===================================================================================
  PROCEDURE P_OBTIENE_CREDENCIALES_FTP(C_CREDENCIALES  out REF_CURSOR,
                                      pv_error         out varchar2)
  IS
  BEGIN

      open C_CREDENCIALES for
        select * from TC_CREDENCIALES_FTP;

  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales.: ' || sqlerrm;
  END P_OBTIENE_CREDENCIALES_FTP;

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
                                   pv_error                        out varchar2)
  IS
  BEGIN
    if pv_accion = 'GRABAR' then
     begin
      insert into TC_CONTA_NEW_CAB
      values( pv_tipo_contable,--                VARCHAR2(100),
              pv_secuencial_asiento_contable,--  VARCHAR2(100),
              pv_codigo_empresa,--               VARCHAR2(100),
              pv_fecproc_asiento_contable,--     VARCHAR2(100),
              pv_codigo_oficina_destino,--       VARCHAR2(100),
              pv_codigo_area_destino,--          VARCHAR2(100),
              pv_fecha_actual,--                 VARCHAR2(100),
              pv_codigo_usuario,--               VARCHAR2(100),
              pv_descrip_asiento_contable,-- VARCHAR2(100),
              pv_campo_libre,--                  VARCHAR2(100),
              pv_numreg_asiento_contable,--      VARCHAR2(100),
              pn_total_debito,--                 NUMBER(16,2),
              pn_total_credito,--                NUMBER(16,2),
              pv_campo_libre1,--                 VARCHAR2(100),
              pv_campo_libre2,--                 VARCHAR2(100),
              pv_campo_libre3,--                 VARCHAR2(100),
              pv_tipo_documento,--               VARCHAR2(100),
              pv_campo_libre4,--                 VARCHAR2(100),
              sysdate, -- fecha_sistema                DATE
              'N',
              null
              );
      exception when others then
        Pv_Error:='Error al guardar la informacion cab. '||sqlerrm;
        return;
      end;
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion cab. '||sqlerrm;
    return;
  END P_GRABAR_CONTA_NEW_CAB;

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
                                   pv_error                          out varchar2)
  IS
  BEGIN
     begin
      insert into TC_CONTA_NEW_DET
      values( pv_ipo_contable,--               VARCHAR2(100),
              pv_fecproc_asiento_contable,--    VARCHAR2(100),
              pv_secuencial_asiento_contable,-- VARCHAR2(100),
              pv_codigo_empresa,--              VARCHAR2(100),
              pv_secuencial_registro,--         VARCHAR2(100),
              pv_cuenta_contable,--             VARCHAR2(100),
              pv_codigo_oficina_destino,--      VARCHAR2(100),
              pv_codigo_area_destino,--         VARCHAR2(100),
              pv_credito,--                     VARCHAR2(100),
              pv_debito,--                      VARCHAR2(100),
              pv_descripcion_cuenta,--          VARCHAR2(100),
              pv_campo_libre,--                 VARCHAR2(100),
              pv_campo_libre1,--                VARCHAR2(100),
              pv_campo_libre2,--                VARCHAR2(100),
              pv_tipo_documento,--              VARCHAR2(100),
              pv_campo_libre3,--                VARCHAR2(100),
              pv_campo_libre4,--                VARCHAR2(100),
              pv_campo_libre5,--                VARCHAR2(100),
              pv_fecproc_asientocontab,--       VARCHAR2(100),
              pv_campo_libre6,--                VARCHAR2(100),
              sysdate, -- fecha_sistema               DATE
              null
              );
      exception when others then
        Pv_Error:='Error al guardar la informacion det. '||sqlerrm;
        return;
      end;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion det. '||sqlerrm;
    return;
  END P_GRABAR_CONTA_NEW_DET;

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
                                  pv_error                  out varchar2)
  IS
  BEGIN
    if pv_tipo_archivo = 'DEB' then
     begin
      insert into TC_COOP_DEBITOS_TC
      values( pv_tipo,--                VARCHAR2(100),
              pv_tipo_identificacion,-- VARCHAR2(100),
              pv_identificacion,--      VARCHAR2(100),
              pv_nombre,--              VARCHAR2(100),
              pv_tipo_cuenta,--         VARCHAR2(100),
              pv_numero_cuenta,--       VARCHAR2(100),
              pn_valor_debitar,--       NUMBER(16,2),
              pv_id_tarjeta_syscard,--  VARCHAR2(100),
              pv_fecha_proceso,--       VARCHAR2(100),
              pn_core_valor_debitado,-- NUMBER(16,2),
              pv_core_fecha_debito,--   VARCHAR2(100),
              pv_core_referencia,--     VARCHAR2(100),
              pv_core_mensaje,--        VARCHAR2(100),
              pv_estado,--              VARCHAR2(100),
              sysdate,-- fecha_sistema       DATE,
              pv_estado_archivo, --      VARCHAR2(1)
              null
              );
      exception when others then
        Pv_Error:='Error al guardar la informacion DEBITOS. '||sqlerrm;
        return;
      end;
    end if;

    if pv_tipo_archivo = 'DEBVEN' then
     begin
      insert into TC_COOP_DEBITOS_VENCIDO_TC
      values( pv_tipo,--                VARCHAR2(100),
              pv_tipo_identificacion,-- VARCHAR2(100),
              pv_identificacion,--      VARCHAR2(100),
              pv_nombre,--              VARCHAR2(100),
              pv_tipo_cuenta,--         VARCHAR2(100),
              pv_numero_cuenta,--       VARCHAR2(100),
              pn_valor_debitar,--       NUMBER(16,2),
              pv_id_tarjeta_syscard,--  VARCHAR2(100),
              pv_fecha_proceso,--       VARCHAR2(100),
              pn_core_valor_debitado,-- NUMBER(16,2),
              pv_core_fecha_debito,--   VARCHAR2(100),
              pv_core_referencia,--     VARCHAR2(100),
              pv_core_mensaje,--        VARCHAR2(100),
              pv_estado,--              VARCHAR2(100),
              sysdate,-- fecha_sistema       DATE,
              pv_estado_archivo, --      VARCHAR2(1)
              null
              );
      exception when others then
        Pv_Error:='Error al guardar la informacion DEBITOS VENCIDOS. '||sqlerrm;
        return;
      end;
    end if;

  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion DEBITOS. '||sqlerrm;
    return;
  END P_GRABAR_COOP_DEBITOS;

  --===============================================================
  --===============================================================
  PROCEDURE P_TRAMAS_CAPTEC_ENTRADA(Pn_codigo_empresa             in number,
                                    Pn_codigo_usuario             in number,
                                    Pv_Maquina                    in varchar2,
                                    Pv_Identificacion             in varchar2,
                                    Pv_Metodo_Cadena              in varchar2,
                                    Pv_cadena                     in varchar2,
                                    Pv_Error                      out varchar2)
  IS
  BEGIN
    begin
      insert into tc_tramas_captec
      values
        (Pn_codigo_empresa, Pn_codigo_usuario, Pv_Maquina, sysdate, Pv_Identificacion, Pv_Metodo_Cadena, Pv_cadena, 'I',null);
    exception when others then
       Pv_Error:='Error al guardar la trama de Entrada. '||sqlerrm;
       return;
    end;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la trama de Entrada. '||sqlerrm;
    return;
  END P_TRAMAS_CAPTEC_ENTRADA;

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
                                    pn_codigo_cliente_captec      in number default 0)
  IS
  BEGIN
    begin
      insert into tc_tramas_captec
      values
        (Pn_codigo_empresa, Pn_codigo_usuario, Pv_Maquina, sysdate, Pv_Identificacion, Pv_Metodo_Cadena, Pv_cadena, 'O', Pv_MensajeError);
    exception when others then
       Pv_Error:='Error al guardar la trama de Salida. '||sqlerrm;
       return;
    end;
    
    if Pv_Metodo_Cadena = 'SOLICITUD' then
      begin
        update tc_solicitud
        set  codigo_cliente_captec = pn_codigo_cliente_captec
        where codigo_socio = pn_codigo_socio;
      exception when others then
        Pv_Error:='Error actualizar codigo cliente: '||sqlerrm;
         return;
      end;
    end if;
    
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la trama de Salida. '||sqlerrm;
    return;
  END P_TRAMAS_CAPTEC_SALIDA;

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
                                Pv_Error                      out varchar2)
  IS
    Ln_codigoSocio number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        /*select codigo_socio into Ln_codigoSocio 
        from socios
        where mcli_numero_id=Pv_numero_identificacion
        and codigo_empresa=Pn_codigo_empresa;*/
        SELECT p.codigo_persona 
        INTO   Ln_codigoSocio 
        FROM  VIMACOOP.pers_personas p
            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.numero_identificacion = Pv_numero_identificacion;          
      exception when others then
        Pv_Error:='No existe la identificacion en el sistema... '||sqlerrm;
        return;
      end;

      begin
        insert into TC_SOLICITUD values ( Pn_codigo_empresa,
                                          Pn_codigo_sucursal,
                                          Pn_codigo_usuario,
                                          sysdate,
                                          Pv_tipo_identificacion,
                                          Pv_numero_identificacion,
                                          Pv_primer_nombre,
                                          Pv_segundo_nombre,
                                          Pv_primer_apellido,
                                          Pv_segundo_apellido,
                                          Pv_CODIGO_GENERO,
                                          Pd_fecha_nacimiento,
                                          Pv_codigo_estado_civil,
                                          Pv_cod_nacionalidad,
                                          Pv_cod_actividad_economica,
                                          Pv_cod_tabla_ingreso,
                                          Pv_codigo_oficina,
                                          Pv_cod_ciudad,
                                          Pv_cod_entrega_tarjeta,
                                          Pv_cod_entrega_estado_cuenta,
                                          Pv_cod_direccion_1,
                                          Pv_direccion_1,
                                          Pv_cod_telefono_1,
                                          Pv_numero_telefono_1,
                                          Pv_cod_direccion_2,
                                          Pv_direccion_2,
                                          Pv_cod_telefono_2,
                                          Pv_numero_telefono_2,
                                          Pv_email,
                                          Pn_total_ingresos,
                                          Pn_numero_cuenta,
                                          Ln_codigoSocio,
                                          0 --Por Defult 0 : Codigo Cliente
                                          );
      exception when others then
        Pv_Error:='Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;

    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion solicitud. '||sqlerrm;
    return;
  END P_GRABAR_SOLICITUD;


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
                              pv_proceso                in varchar2,
                              pn_valor_reposicion       in number,
                              pv_observaciones          in varchar2,
                              pn_codigo_agencia         in number,
                              pv_tipo_tarjeta           in varchar2,
                              Pn_Sec_creacion_TarjCoop  out number,
                              Pv_Error                  out varchar2,
                              Pv_FormaPago              in varchar2 DEFAULT 'D')
  IS
    ln_existe          number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      return;
     begin
       select count(*) 
       into ln_existe
       from  tc_tarjetas_activas
       where codigo_socio = Pn_codigo_socio
       and estado_tarjeta = 0;
     exception when others then
       ln_existe:=0;
     end;
     
     if ln_existe > 0 then
       Pv_Error:='El socio ya mantiene una tarjeta activa';
       return;
     end if;  
       
      select SEQ_CREACION_TARJETA_COOP.Nextval into Pn_Sec_creacion_TarjCoop from dual;
      begin
        insert into tc_tarjetas_activas values (Pn_codigo_empresa,
                                                Pn_codigo_sucursal,
                                                Pn_codigo_usuario,
                                                sysdate,
                                                Pn_codigo_socio,
                                                Pn_codigo_cliente,
                                                Pv_codigo_oficina,
                                                Pv_codigo_vendedor,
                                                Pv_nombre_plastico,
                                                Pn_bin,
                                                Pv_codigo_afinidad,
                                                Pn_cupo,
                                                Pv_codigo_modo_debito,
                                                Pv_Id_numero_tarjeta,
                                                Pn_Cuen_numero_Cuenta,
                                                0,
                                                null,
                                                null,
                                                Pn_Sec_creacion_TarjCoop,
                                                Pv_FormaPago,
                                                pv_proceso,
                                                pv_tipo_tarjeta);
      exception when others then
         Pv_Error:='1. Error al generacion Tarjeta - Plastico o ya existe la misma. "'||Pv_Id_numero_tarjeta||'" ID: ' || Pn_Sec_creacion_TarjCoop || ' ' || sqlerrm;
         return;
      end;
      
      if pv_proceso = 'RT' then--RT = REPOSICION DE TARJETA 
        begin
          insert into TC_REPOSICION_TARJETAS
          values(pn_codigo_socio,--           NUMBER not null,
                 pv_id_numero_tarjeta,--      VARCHAR2(100) not null,
                 Pn_Sec_creacion_TarjCoop,--secuencia_tarjeta_coop NUMBER,
                 pn_valor_reposicion,--       NUMBER(16,2),
                 pv_observaciones,--          VARCHAR2(500),
                 pn_codigo_empresa,--         NUMBER(4),
                 pn_codigo_sucursal,--        NUMBER(4),
                 pn_codigo_agencia,--         NUMBER(4),
                 pn_codigo_usuario,--         NUMBER(5),
                 pv_nombre_maquina,--         VARCHAR2(200),
                 sysdate --fecha_sistema          DATE
                );
        exception when others then 
          Pv_Error:='Exception : Guardar reposicion tarjeta' ||sqlerrm;
          return;
        end;
      end if;

      --Auditoria
      begin
        insert into tc_auditoria_cambia_estado_tar
        values (Pn_codigo_empresa,
                Pn_codigo_sucursal,
                Pn_codigo_usuario,
                sysdate,
                Pn_codigo_socio,
                Pn_codigo_cliente,
                Pv_Id_numero_tarjeta,
                0,
                Pv_nombre_maquina,
                Pn_Sec_creacion_TarjCoop);

      exception when others then
         Pv_Error:='Error al guardar Auditoria. '||sqlerrm;
         return;
      end;

    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='2. Error al generacion Tarjeta - Plastico o ya existe la misma. "'||Pv_Id_numero_tarjeta||'" '||sqlerrm;
    return;
  END P_GENERA_PLASTICO;


  --===============================================================
  --===============================================================
  PROCEDURE P_ACTUALIZA_NUMTARJETA( Pn_codigo_empresa        in number,
                                    Pn_Sec_creacion_TarjCoop in number,
                                    Pv_Id_numero_tarjeta     in varchar2,
                                    Pv_Error                 out varchar2)
  IS
  BEGIN
      begin
        update tc_tarjetas_activas
           set id_numero_tarjeta = Pv_Id_numero_tarjeta
         where codigo_empresa = Pn_codigo_empresa
           and secuencia_tarjeta_coop = Pn_Sec_creacion_TarjCoop;

        update tc_auditoria_cambia_estado_tar
        set Id_numero_tarjeta=Pv_Id_numero_tarjeta
        where secuencia_tarjeta_coop = Pn_Sec_creacion_TarjCoop;
      exception when others then
         Pv_Error:='3. Error al generacion Tarjeta - Plastico o ya existe la misma. "'||Pv_Id_numero_tarjeta||'" '||sqlerrm;
         return;
      end;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='4. Error al generacion Tarjeta - Plastico o ya existe la misma. "'||Pv_Id_numero_tarjeta||'" '||sqlerrm;
    return;
  END P_ACTUALIZA_NUMTARJETA;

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
                                          Pv_Error              out varchar2)
  IS
  BEGIN
      begin
        update tc_tarjetas_activas
           set estado_tarjeta = Pn_estado_tarjeta,
               codigo_usuario_modifica = Pn_codigo_usuario,
               fecha_sistema_modifica = SYSDATE
         where codigo_socio = Pn_codigo_socio
         and codigo_cliente = Pn_codigo_cliente
         and id_numero_tarjeta = Pv_Id_numero_tarjeta
         and codigo_empresa=Pn_codigo_empresa;
      exception when others then
         Pv_Error:='Error al bloquear o desbloquear Tarjeta. '||sqlerrm;
         return;
      end;

      --Auditoria
      begin
        insert into tc_auditoria_cambia_estado_tar
        values (Pn_codigo_empresa,
                Pn_codigo_sucursal,
                Pn_codigo_usuario,
                sysdate,
                Pn_codigo_socio,
                Pn_codigo_cliente,
                Pv_Id_numero_tarjeta,
                Pn_estado_tarjeta,
                Pv_nombre_maquina,
                null);

      exception when others then
         Pv_Error:='Error al guardar Auditoria. '||sqlerrm;
         return;
      end;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al bloquear o desbloquear Tarjeta. '||sqlerrm;
    return;
  END P_BLOQUEO_DESBLOQUEO_TARJETA;

  --===============================================================
 --Descipcion: Procedimiento para el pago con efectivo
  --===============================================================
  PROCEDURE P_GRABA_PAGOS_TARCRED_EFEC (Pn_codigo_empresa    in number,
                                  Pn_codigo_sucursal   in number,
                                  Pn_codigo_usuario    in number,
                                  Pv_Id_numero_tarjeta in varchar2,
                                  Pn_ValorPagoTar      in number,
                                  Pv_Error             out varchar2,
                                  pn_Sec_NumPago     OUT number,
                                  pn_codigo_canal      IN number default 4,
                      pv_motivo_pago       IN varchar2 DEFAULT 'OK'
)
  IS
    Ln_Sec_NumPago number:=0;
    Ln_NumeroTrx   number:=0;
    Lv_Error       varchar2(700):=null;
  BEGIN
    /*
     Pv_Error:='Proceso inactivo temporal por ejecucion de debitos automatico';
     return;
    */ 
    select seq_pagos_tarjeta_credito.nextval into Ln_Sec_NumPago from dual;
   
    pn_Sec_NumPago := Ln_Sec_NumPago;

    for c in (
      select            
              t.codigo_socio, t.codigo_cliente, t.nombre_plastico, t.bin, 
              t.id_numero_tarjeta, t.cuen_numero_cuenta, p.numero_identificacion mcli_numero_id,
             (SELECT p1.NOMBRE FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(P.CODIGO_PERSONA)) p1)nombres,
             (SELECT p1.codigo_agencia FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(P.CODIGO_PERSONA)) p1)sucursal_socio
              from tc_tarjetas_activas t
              inner join vimacoop.pers_personas p on t.codigo_socio = p.codigo_persona
              left join vimacoop.pers_personas_naturales pn on p.codigo_persona = pn.codigo_persona                             
              where id_numero_tarjeta = Pv_Id_numero_tarjeta
              and t.codigo_empresa = Pn_codigo_empresa
      
      /*select a.codigo_socio, codigo_cliente, nombre_plastico, bin, 
    id_numero_tarjeta, cuen_numero_cuenta,mcli_numero_id,
                     case when sing_tipopersona = 1 
                     then b.mcli_apellido_pat||' '||b.mcli_apellido_mat||' '||mcli_nombres 
                     else mcli_razon_social end nombres,
                     b.codigo_sucursal sucursal_socio
              from tc_tarjetas_activas a,socios b
              where a.codigo_socio = b.codigo_socio
              and a.codigo_empresa = b.codigo_empresa
              and id_numero_tarjeta = Pv_Id_numero_tarjeta
              and a.codigo_empresa = Pn_codigo_empresa*/)
    loop
          begin
            insert into tc_pagos_tarjeta 
            (CODIGO_EMPRESA, 
            CODIGO_SUCURSAL, 
            CODIGO_USUARIO, 
            FECHA_SISTEMA, 
            CODIGO_SOCIO, 
            CODIGO_CLIENTE, 
            NOMBRE_PLASTICO, 
            BIN, 
            NUMERO_TARJETA,
            CUEN_NUMERO_CUENTA_DEBITA, 
            FECHA_PAGO,
      VALOR, 
      NUMERO_PAGO, 
      ORIGEN_TRANSACCION, 
      OBSERVACION, 
      CODIGO_CANAL)            
            values (Pn_codigo_empresa,
                                                 Pn_codigo_sucursal,
                                                 Pn_codigo_usuario,
                                                 sysdate,
                                                 c.codigo_socio ,
                                                 c.codigo_cliente,
                                                 c.nombre_plastico,
                                                 c.bin,
                                                 c.id_numero_tarjeta,
                                                 c.cuen_numero_cuenta,
                                                 sysdate,
                                                 Pn_ValorPagoTar,
                                                 Ln_Sec_NumPago,
                                                 'TITULAR',
                                                 'PAGO TARJETA EFECTIVO TITULAR'||' - '||pv_motivo_pago,
                                                pn_codigo_canal
                                               );
          exception when others then
             Pv_Error:='Error al guardar el pago de la Tarjeta en efectivo. '||sqlerrm;
             return;
          end;
    end loop;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar el Pago de Tarjeta con efectivo. '||sqlerrm;
    return;
  END P_GRABA_PAGOS_TARCRED_EFEC;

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
                                  pv_motivo_pago       IN varchar2 DEFAULT 'OK',
                                  pv_num_tarjeta_enmascarada IN VARCHAR2 DEFAULT ''
)
  IS
    Ln_Sec_NumPago number:=0;
    Ln_NumeroTrx   number:=0;
    Lv_Error       varchar2(700):=null;
    lv_identificacion_pago varchar2(50) := '';
  BEGIN
    /*
     Pv_Error:='Proceso inactivo temporal por ejecucion de debitos automatico';
     return;
     */
    select seq_pagos_tarjeta_credito.nextval into Ln_Sec_NumPago from dual;
    /*for c in (select a.codigo_socio, codigo_cliente, nombre_plastico, bin, id_numero_tarjeta, cuen_numero_cuenta,mcli_numero_id,
                     case when sing_tipopersona = 1 then b.mcli_apellido_pat||' '||b.mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end nombres,
                     b.codigo_sucursal sucursal_socio
              from tc_tarjetas_activas a,socios b
              where a.codigo_socio = b.codigo_socio
              and a.codigo_empresa = b.codigo_empresa
              and id_numero_tarjeta = Pv_Id_numero_tarjeta
              and a.codigo_empresa = Pn_codigo_empresa)*/
     for c in ( select a.codigo_socio, a.codigo_cliente, a.nombre_plastico, bin, id_numero_tarjeta, cuen_numero_cuenta, 
                       p.numero_identificacion as mcli_numero_id,
                       case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
                       else pnn.razon_social end nombres,
                      ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as sucursal_socio
                from tc_tarjetas_activas a
                     inner join VIMACOOP.pers_personas p on a.codigo_socio = p.codigo_persona
                     left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = a.codigo_socio
                     left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = a.codigo_socio
                where id_numero_tarjeta = Pv_Id_numero_tarjeta )               
     loop
          begin
            insert into tc_pagos_tarjeta values (Pn_codigo_empresa,
                                                 Pn_codigo_sucursal,
                                                 Pn_codigo_usuario,
                                                 sysdate,
                                                 c.codigo_socio ,
                                                 c.codigo_cliente,
                                                 c.nombre_plastico,
                                                 c.bin,
                                                 c.id_numero_tarjeta,
                                                 c.cuen_numero_cuenta,
                                                 sysdate,
                                                 Pn_ValorPagoTar,
                                                 Ln_Sec_NumPago,
                                                 'TITULAR',
                                                 'PAGO TARJETA TITULAR'||' - '||pv_motivo_pago,
                                                pn_codigo_canal
                                               );
          exception when others then
             Pv_Error:='Error al guardar la generacion Tarjeta. '||sqlerrm;
             return;
          end;
         
         IF pv_num_tarjeta_enmascarada IS NULL THEN
          lv_identificacion_pago := c.id_numero_tarjeta;
         ELSE 
          lv_identificacion_pago := pv_num_tarjeta_enmascarada;
         END IF;

          --Crear la transaccion para el debito de la cuenta cuando es Pago de Tarjeta propia
          PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_codigo_empresa,
                                               1,
                                               1,--CODIGO_TIPO_CLI,
                                               1,--PRODUCTO AhV,
                                               1,--CODIGO_MONEDA,
                                               190,--CODCONCEPTO,
                                               c.cuen_numero_cuenta,
                                               c.mcli_numero_id, --cedula
                                               4,--CODTRANSACCION,
                                               Ln_Sec_NumPago,
                                               round(Pn_ValorPagoTar,2),
                                               0,
                                               'Pago de Tarj.Cred.#:'||lv_identificacion_pago||' Numpag:'||Ln_Sec_NumPago,
                                               Pn_codigo_sucursal,
                                               1,--CODIGO_AGENCIA,
                                               Pv_Maquina,
                                               Pn_codigo_usuario,
                                               c.sucursal_socio,--sucursal del socio
                                               null, --cuenta contable que mod. en transa
                                               Ln_NumeroTrx,
                                               Lv_Error);
          if LV_ERROR is not null then
            PV_ERROR:='Error Debito de Ahorros a la Vista: ' || LV_ERROR;
            return;
          end if;
    end loop;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar el Pago de Tarjeta. '||sqlerrm;
    return;
  END P_GRABA_PAGOS_TARCRED;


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
                                            pn_codigo_canal       IN number default 4)
  IS
    Ln_Sec_NumPago     number:=0;
    Ln_NumeroTrx       number:=0;
    Lv_Error           varchar2(700):=null;
    Lv_NombresDebita   varchar2(100):=null;
    Lv_CedulaDebita    varchar2(100):=null;
    ln_existe_tarjeta  number:=0;
  BEGIN
  /*
  Pv_Error:='Proceso inactivo temporalmente por ejecucion de debitos automatico';
  return;
   */  
   begin
     select count(*)
     into ln_existe_tarjeta
     from tc_tarjetas_activas
     where id_numero_tarjeta=Pv_Id_numero_tarjeta;

     if  ln_existe_tarjeta = 0 then
       Pv_Error:='La tarjeta ingresada no se encuentra registrada.';
       return;
     end if;
   exception when others then
     Pv_Error:='Error al momento de verificar la tarjeta: '||sqlerrm;
     return;
   end;

    select seq_pagos_tarjeta_credito.nextval into Ln_Sec_NumPago from dual;

    /*for c in (select a.codigo_socio, codigo_cliente, nombre_plastico, bin, id_numero_tarjeta, cuen_numero_cuenta,mcli_numero_id,
                     case when sing_tipopersona = 1 then b.mcli_apellido_pat||' '||b.mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end nombres,
                     b.codigo_sucursal sucursal_socio
              from tc_tarjetas_activas a,socios b
              where a.codigo_socio = b.codigo_socio
              and a.codigo_empresa = b.codigo_empresa
              and id_numero_tarjeta = Pv_Id_numero_tarjeta
              and a.codigo_empresa = Pn_codigo_empresa)*/
    for c in ( select a.codigo_socio, a.codigo_cliente, a.nombre_plastico, bin, id_numero_tarjeta, cuen_numero_cuenta, 
                      p.numero_identificacion as mcli_numero_id,
                      case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
                      else pnn.razon_social end nombres,
                     ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as sucursal_socio
               from tc_tarjetas_activas a
                  inner join VIMACOOP.pers_personas p on a.codigo_socio = p.codigo_persona
                  left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = a.codigo_socio
                  left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = a.codigo_socio
               where id_numero_tarjeta = Pv_Id_numero_tarjeta )                 
    loop

          begin
            /*select mcli_numero_id,
                   case when sing_tipopersona = 1 then b.mcli_apellido_pat||' '||b.mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end nombres
            into Lv_CedulaDebita,Lv_NombresDebita
            from capta_cuentas_socios a,socios b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.codigo_producto=1
            and a.cuen_numero_cuenta=Pn_cuen_numero_cuenta_terc
            and a.codigo_estado in 1
            and a.codigo_empresa=Pn_codigo_empresa;*/
                SELECT p.numero_identificacion,
                       case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
                       else pnn.razon_social end nombres
                INTO Lv_CedulaDebita, Lv_NombresDebita
                FROM capta_cuentas_socios a
                   inner join VIMACOOP.pers_personas p on a.codigo_socio = p.codigo_persona
                   left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = a.codigo_socio
                   left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = a.codigo_socio
                WHERE a.codigo_producto  = 1
                AND a.cuen_numero_cuenta = Pn_cuen_numero_cuenta_terc
                AND a.codigo_estado in 1;              
          exception when no_data_found then
             Pv_Error:='No existe la cuenta de debito Nro. '||Pn_cuen_numero_cuenta_terc||' para el pago de la tarjeta nro. '||Pv_Id_numero_tarjeta ||'. '||sqlerrm;
             return;
          end;

          begin
            insert into tc_pagos_tarjeta values (Pn_codigo_empresa,
                                                 Pn_codigo_sucursal,
                                                 Pn_codigo_usuario,
                                                 sysdate,
                                                 c.codigo_socio ,
                                                 c.codigo_cliente,
                                                 c.nombre_plastico,
                                                 c.bin,
                                                 c.id_numero_tarjeta,
                                                 Pn_cuen_numero_cuenta_terc,
                                                 sysdate,
                                                 Pn_ValorPagoTar,
                                                 Ln_Sec_NumPago,
                                                 'TERCERO',
                                                 'PAGO GENERADO Y DEBITADO DE LA CUENTA DE UN TERCERO Nro. '||Pn_cuen_numero_cuenta_terc||'. Nombres Due?o Cta: '||Lv_NombresDebita ||', C.I.Due?o Cta:'||Lv_CedulaDebita,
                                                 pn_codigo_canal
                                                    );
          exception when others then
             Pv_Error:='Error al guardar la generacion Tarjeta. '||sqlerrm;
             return;
          end;

          --Crear la transaccion para el debito de la cuenta cuando es Pago de Tarjeta propia
          PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_codigo_empresa,
                                               1,
                                               1,--CODIGO_TIPO_CLI,
                                               1,--PRODUCTO AhV,
                                               1,--CODIGO_MONEDA,
                                               190,--CODCONCEPTO,
                                               Pn_cuen_numero_cuenta_terc,
                                               Lv_CedulaDebita, --cedula
                                               4,--CODTRANSACCION,
                                               Ln_Sec_NumPago,
                                               round(Pn_ValorPagoTar,2),
                                               0,
                                               'Pago de Tarj.Cred.#:'||c.id_numero_tarjeta||' Numpag:'||Ln_Sec_NumPago||' Nombre Tarjeta'||c.nombres,
                                               Pn_codigo_sucursal,
                                               1,--CODIGO_AGENCIA,
                                               Pv_Maquina,
                                               Pn_codigo_usuario,
                                               c.sucursal_socio,--sucursal del socio
                                               null, --cuenta contable que mod. en transa
                                               Ln_NumeroTrx,
                                               Lv_Error);
          if LV_ERROR is not null then
            PV_ERROR:='Error Debito de Ahorros a la Vista: ' || LV_ERROR;
            return;
          end if;
    end loop;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar el Pago de Tarjeta. '||sqlerrm;
    return;
  END P_GRABA_PAGOS_TERCEROS_TARCRED;

  --===============================================================
  --===============================================================

  PROCEDURE P_SUBECONTA_ARCHIVOS( Pn_CodigoEmpresa           in Number,
                                  Pv_CodigoError             out Varchar2 )
  IS
      Ln_TipoDoc       Number(10);
      Lv_ComConcepto   Varchar2(200);
      Lv_ComEstado     Varchar2(1);
      Ln_PerCodigo     Number(4);
      LV_NUMERO_COMPROBANTE VARCHAR2(50);
      PARTE_INICIAL VARCHAR2(50);
      LV_CONCEPTO_COM VARCHAR2(500);
      LV_NUM_CHEQUE   varchar2(20):='.';
      LV_BENEFICIARIO                 varchar2(200);
      FECHA_COMPROBANTES DATE;--Fecha que se contabilizara en la cabecera del comprobante
  BEGIN
      Pv_CodigoError := NULL;
      FECHA_COMPROBANTES := sysdate-1;

      for c in (select * from tc_conta_new_cab
                where trunc(fecha_sistema)=trunc(sysdate)
                and com_numero='N')
      loop
          C.CODIGO_OFICINA_DESTINO:=0;
          
          Ln_TipoDoc:=32; 
          Lv_ComEstado:='M'; 
          Ln_PerCodigo:=to_char(sysdate,'yyyy');

          Lv_ComConcepto:='Comprobante de Tarjetas de Credito';

          lv_beneficiario:='TARJETAS DE CREDITO';

          SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
          INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
          FROM CON_TIPODOCUMENTOS
          WHERE TIP_DOC_CODIGO=Ln_TipoDoc
          AND CODIGO_SUCURSAL=TRUNC(C.CODIGO_OFICINA_DESTINO)
          AND PER_CODIGO=to_char(sysdate,'yyyy')
          and codigo_empresa=Pn_CodigoEmpresa;

          LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,9,'0');

          UPDATE CON_TIPODOCUMENTOS
          SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
          WHERE TIP_DOC_CODIGO=Ln_TipoDoc
          AND CODIGO_SUCURSAL=TRUNC(C.CODIGO_OFICINA_DESTINO)
          AND PER_CODIGO=to_char(sysdate,'yyyy')
          and codigo_empresa=Pn_CodigoEmpresa;

          LV_CONCEPTO_COM:=Lv_ComConcepto;

          begin
            insert into con_cabecera_comprobantes values (Ln_TipoDoc,
                                                          1,--Pn_Moneda,
                                                          LV_NUMERO_COMPROBANTE,
                                                          LV_CONCEPTO_COM,
                                                          LV_NUMERO_COMPROBANTE,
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
                                                          TRUNC(C.CODIGO_OFICINA_DESTINO));
          exception when others then
             Pv_CodigoError := 'Atencion. Error '||sqlerrm;
             return;
          end;

          for d in (select trunc(cuenta_contable) cue_codigo,trunc(codigo_oficina_destino) sucursal,
                            case when credito>0 then 'C' else 'D' end debcre,
                            case when credito>0 then credito else debito end valor,
                            trim(DESCRIPCION_ASIENTO_CONTABLE) desc_cta,
                            trunc(fecha_sistema) fecha,
                            SECUENCIAL_REGISTRO
                    from tc_conta_new_det
                    where secuencial_asiento_contable=c.secuencial_asiento_contable
                    ORDER BY to_number(SECUENCIAL_REGISTRO))
          loop
               d.sucursal:=0;      
               begin
                 INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                             1,--codigo de moneda
                                                             0,
                                                             3,
                                                             d.cue_codigo,
                                                             d.desc_cta,
                                                             d.debcre,
                                                             d.valor,
                                                             0,
                                                             0,
                                                             0,
                                                             1,
                                                             to_char(sysdate,'yyyy'),
                                                             1,
                                                             1,
                                                             d.sucursal);
            exception when others then
              Pv_CodigoError := 'Atencion. Error '||sqlerrm||'Registro Nro.:' || d.SECUENCIAL_REGISTRO;
              rollback;
              return;
            end;
          end loop;
          
          update tc_conta_new_cab set com_numero=LV_NUMERO_COMPROBANTE
          where secuencial_asiento_contable=c.secuencial_asiento_contable
          and com_numero='N';

      END LOOP;
      
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error General al procesar la contabilidad de Tarjetas. ' || LV_NUMERO_COMPROBANTE || ' ' ||sqlerrm;
    rollback;
    return;
  END P_SUBECONTA_ARCHIVOS;

  --===============================================================
  --===============================================================

  FUNCTION F_SOAP_TARJETAS_CREDITO(pd_fecha_genera   in date)
  return varchar2 is
    req        UTL_HTTP.req := NULL;
    resp       UTL_HTTP.resp := NULL;
    LV_mensajesalida    VARCHAR2(32000);
    reqXML     VARCHAR2(32760);
  BEGIN
    reqXML := '<?xml version="1.0" encoding="utf-8"?>
                <soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
                  <soap:Body>
                    <ProcesarArchivos xmlns="http://tempuri.org/">
                      <sFechaGenera>'||pd_fecha_genera||'</sFechaGenera>
                    </ProcesarArchivos>
                  </soap:Body>
                </soap:Envelope>';

    --req := UTL_HTTP.begin_request('http://192.168.0.31/WSTarjetasCredito/WSTarjetasCredito.asmx',
    req := UTL_HTTP.begin_request('http://10.1.128.31/WSTarjetasCredito/WSTarjetasCredito.asmx',
                                  'POST',
                                  'HTTP/1.1');
    /*El contenido que enviamos es XML: */
        UTL_HTTP.set_header(req, 'Content-Type', 'text/xml');

    /*Indicamos en el header el tamano del mensaje enviado: */
        UTL_HTTP.set_header(req, 'Content-Length', Length(reqXML));

    /*Establecemos el SOAPAction a invocar: */
        UTL_HTTP.set_header(req, 'SOAPAction', 'http://tempuri.org/ProcesarArchivos');

    /*Escribimos el body del request */
        UTL_HTTP.write_text(req, reqXML);

    /*Obtenemos la respuesta */
        resp := UTL_HTTP.get_response(req);

    /*Cargamos en la variable LV_mensajesalida la devolucion del servidor */
        UTL_HTTP.read_text(resp, LV_mensajesalida);

    /*Finalizamos la conexion HTTP */
        UTL_HTTP.end_response(resp);

        RETURN LV_mensajesalida;

  EXCEPTION
      WHEN UTL_HTTP.end_of_body THEN
        UTL_HTTP.end_response(resp);
  end F_SOAP_TARJETAS_CREDITO;
 

  --===============================================================
  --===============================================================

  PROCEDURE P_GENERA_PAGOS_AUTO_TC( Pn_codigo_empresa    in number,
                                    Pn_codigo_usuario    in number,
                                    Pv_Maquina           in varchar2,
                                    Pv_Error             out varchar2,
                                    pn_codigo_canal       IN number default 4)
  IS
    Ln_Sec_NumPago     number:=0;
    Ln_NumeroTrx       number:=0;
    Lv_Error           varchar2(700):=null;
    Ln_SaldoDisponible number(16,2):=0;
    Ln_Valor_Pago      number(16,2):=0;
    Ln_CuenNumeroCuenta NUMBER:=0;
  BEGIN
    
    for pag in (SELECT a.*,'DEB' TABLA FROM TC_COOP_DEBITOS_TC A
                where TRIM(estado_archivo) in ('N')
                and trunc(fecha_sistema)=trunc(sysdate)
                UNION ALL
                SELECT b.*,'DEBVC' TABLA FROM TC_COOP_DEBITOS_VENCIDO_TC B
                where TRIM(estado_archivo) in ('N')
                and trunc(fecha_sistema)=trunc(sysdate)
                )
    loop
          select seq_pagos_tarjeta_credito.nextval into Ln_Sec_NumPago from dual;

          Ln_SaldoDisponible:=0;
          Ln_Valor_Pago:=0;
          Ln_CuenNumeroCuenta:=0;
                     
         /*for c in (select a.codigo_socio, codigo_cliente, nombre_plastico, bin, id_numero_tarjeta, cuen_numero_cuenta,mcli_numero_id,
                           case when sing_tipopersona = 1 then b.mcli_apellido_pat||' '||b.mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end nombres,
                           b.codigo_sucursal sucursal_socio
                    from tc_tarjetas_activas a,socios b
                    where a.codigo_socio = b.codigo_socio
                    and a.codigo_empresa = b.codigo_empresa
                    and id_numero_tarjeta = pag.id_tarjeta_syscard
                    and a.codigo_empresa = Pn_codigo_empresa)*/
          for c in ( select  a.codigo_socio, a.codigo_cliente, a.nombre_plastico, bin, id_numero_tarjeta, cuen_numero_cuenta, 
                             p.numero_identificacion as mcli_numero_id,
                             case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
                             else pnn.razon_social end nombres,
                            ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as sucursal_socio
                     from tc_tarjetas_activas a
                         inner join VIMACOOP.pers_personas p on a.codigo_socio = p.codigo_persona
                         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = a.codigo_socio
                         left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = a.codigo_socio
                     where id_numero_tarjeta = pag.id_tarjeta_syscard )                     
          loop

                
                begin
                  select cuen_numero_cuenta into Ln_CuenNumeroCuenta
                  from capta_cuentas_socios 
                  where codigo_socio=c.codigo_socio
                  and cuen_numero_cuenta=c.cuen_numero_cuenta
                  and codigo_producto=1
                  and codigo_empresa=1;
                exception when no_data_found then
                  Ln_CuenNumeroCuenta:=0;
                end;  
                
                --verifico que el socio tenga una cuenta para generar el debito
                if Ln_CuenNumeroCuenta>0 then
                  
                  begin
                    select cuen_saldo_disp into Ln_SaldoDisponible 
                    from capta_cuentas_socios 
                    where codigo_socio=c.codigo_socio
                    and cuen_numero_cuenta=c.cuen_numero_cuenta
                    and codigo_producto=1
                    and codigo_empresa=1;
                  exception when no_data_found then
                    Ln_SaldoDisponible:=0;
                  end;  
                  
                  if Ln_SaldoDisponible >= pag.valor_debitar then
                    Ln_Valor_Pago:=pag.valor_debitar;
                  else
                    Ln_Valor_Pago:=Ln_SaldoDisponible;
                  end if;  
                  
                  begin
                    insert into tc_pagos_tarjeta values (Pn_codigo_empresa,
                                                         c.sucursal_socio,
                                                         Pn_codigo_usuario,
                                                         sysdate,
                                                         c.codigo_socio ,
                                                         c.codigo_cliente,
                                                         c.nombre_plastico,
                                                         c.bin,
                                                         c.id_numero_tarjeta,
                                                         c.cuen_numero_cuenta,
                                                         sysdate,
                                                         round(Ln_Valor_Pago,2),
                                                         Ln_Sec_NumPago,
                                                         'TITULAR',
                                                         'PAGO TARJETA TITULAR',
                                                         pn_codigo_canal);
                  exception when others then
                     Pv_Error:='Error al guardar la generacion Tarjeta. '||sqlerrm;
                     return;
                  end;
                  
                  if Ln_Valor_Pago>0 then
                      --GENERA EL DEBITO Y ACTUALIZA LA TABLA PARA ENVIAR A CAPTEC
                      if pag.tabla = 'DEB' then
                        begin 
                          update TC_COOP_DEBITOS_TC set core_valor_debitado=Ln_Valor_Pago,
                                                        core_fecha_debito=sysdate,
                                                        core_referencia=Ln_Sec_NumPago,
                                                        core_mensaje='OK',
                                                        estado_archivo='S'
                          where id_tarjeta_syscard=pag.id_tarjeta_syscard
                          and identificacion=pag.identificacion
                          and trunc(fecha_sistema)=trunc(sysdate);
                        exception when others then 
                          PV_ERROR:='Error al actualizar TC_COOP_DEBITOS_TC. '||sqlerrm;
                          return;
                        end; 
                      end if;                      

                      if pag.tabla = 'DEBVC' then
                        begin 
                          update TC_COOP_DEBITOS_VENCIDO_TC set core_valor_debitado=Ln_Valor_Pago,
                                                        core_fecha_debito=sysdate,
                                                        core_referencia=Ln_Sec_NumPago,
                                                        core_mensaje='OK',
                                                        estado_archivo='S'
                          where id_tarjeta_syscard=pag.id_tarjeta_syscard
                          and identificacion=pag.identificacion
                          and trunc(fecha_sistema)=trunc(sysdate);
                        exception when others then 
                          PV_ERROR:='Error al actualizar TC_COOP_DEBITOS_TC. '||sqlerrm;
                          return;
                        end; 
                      end if;                      
                      --Pn_codigo_sucursal:=c.sucursal_socio;
                      --Crear la transaccion para el debito de la cuenta cuando es Pago de Tarjeta propia
                      PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_codigo_empresa,
                                                           1,
                                                           1,--CODIGO_TIPO_CLI,
                                                           1,--PRODUCTO AhV,
                                                           1,--CODIGO_MONEDA,
                                                           190,--CODCONCEPTO,
                                                           c.cuen_numero_cuenta,
                                                           c.mcli_numero_id, --cedula
                                                           4,--CODTRANSACCION,
                                                           Ln_Sec_NumPago,
                                                           round(Ln_Valor_Pago,2),
                                                           0,
                                                           'Pago de Tarj.Cred.#:'||c.id_numero_tarjeta||' Numpag:'||Ln_Sec_NumPago,
                                                           c.sucursal_socio,
                                                           1,--CODIGO_AGENCIA,
                                                           Pv_Maquina,
                                                           Pn_codigo_usuario,
                                                           c.sucursal_socio,--sucursal del socio
                                                           null, --cuenta contable que mod. en transa
                                                           Ln_NumeroTrx,
                                                           Lv_Error);
                      if LV_ERROR is not null then
                        PV_ERROR:='Error Debito de Ahorros a la Vista: ' || LV_ERROR;
                        return;
                      end if;
                  else    
                      --NO GENERA EL DEBITO PERO SI ACTUALIZA LA TABLA PARA ENVIAR A CAPTEC
                      if pag.tabla = 'DEB' then
                        begin 
                          update TC_COOP_DEBITOS_TC set core_valor_debitado=0,
                                                        core_fecha_debito=sysdate,
                                                        core_referencia=0,
                                                        core_mensaje='NO SE REALIZA DEBITO',
                                                        estado_archivo='S'
                          where id_tarjeta_syscard=pag.id_tarjeta_syscard
                          and identificacion=pag.identificacion
                          and trunc(fecha_sistema)=trunc(sysdate);
                        exception when others then 
                          PV_ERROR:='Error al actualizar TC_COOP_DEBITOS_TC. '||sqlerrm;
                          return;
                        end; 
                      end if;                      

                      if pag.tabla = 'DEBVC' then
                        begin 
                          update TC_COOP_DEBITOS_VENCIDO_TC set core_valor_debitado=0,
                                                        core_fecha_debito=sysdate,
                                                        core_referencia=0,
                                                        core_mensaje='NO SE REALIZA DEBITO',
                                                        estado_archivo='S'
                          where id_tarjeta_syscard=pag.id_tarjeta_syscard
                          and identificacion=pag.identificacion
                          and trunc(fecha_sistema)=trunc(sysdate);
                        exception when others then 
                          PV_ERROR:='Error al actualizar TC_COOP_DEBITOS_TC. '||sqlerrm;
                          return;
                        end; 
                      end if;                      
                  end if;
                else
                  --NO ENCUENTRA LA CUENTA PARA EL DEBITO
                  if pag.tabla = 'DEB' then
                    begin 
                      update TC_COOP_DEBITOS_TC set core_valor_debitado=0,
                                                    core_fecha_debito=sysdate,
                                                    core_referencia=0,
                                                    core_mensaje='NO SE REALIZA DEBITO POR CUENTA INVALIDA',
                                                    estado_archivo='S'
                      where id_tarjeta_syscard=pag.id_tarjeta_syscard
                      and identificacion=pag.identificacion
                      and trunc(fecha_sistema)=trunc(sysdate);
                    exception when others then 
                      PV_ERROR:='Error al actualizar TC_COOP_DEBITOS_TC. '||sqlerrm;
                      return;
                    end; 
                  end if;                      

                  if pag.tabla = 'DEBVC' then
                    begin 
                      update TC_COOP_DEBITOS_VENCIDO_TC set core_valor_debitado=0,
                                                    core_fecha_debito=sysdate,
                                                    core_referencia=0,
                                                    core_mensaje='NO SE REALIZA DEBITO POR CUENTA INVALIDA',
                                                    estado_archivo='S'
                      where id_tarjeta_syscard=pag.id_tarjeta_syscard
                      and identificacion=pag.identificacion
                      and trunc(fecha_sistema)=trunc(sysdate);
                    exception when others then 
                      PV_ERROR:='Error al actualizar TC_COOP_DEBITOS_TC. '||sqlerrm;
                      return;
                    end; 
                  end if;                      
                end if;
          end loop;
      end loop;
                
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar el Pago de Tarjeta. '||sqlerrm;
    return;
  END P_GENERA_PAGOS_AUTO_TC;

  PROCEDURE P_REVERSA_GENERA_PAGOS_AUTO_TC( Pn_codigo_empresa    in number,
                                            Pn_codigo_usuario    in number,
                                            Pv_Maquina           in varchar2,
                                            Pv_Error             out varchar2)
  IS
    Ln_NumeroTrx       number:=0;
    Lv_Error           varchar2(700):=null;
    Ln_Valor_Pago      number(16,2):=0;
    Ln_codigo_socio    number:=0;
    Lv_mcli_numero_id  varchar2(30):=null;
    ln_codigo_sucursal_soc number:=0;
  BEGIN
    
    for pag in (select a.*,substr(movi_observac,17,100) obs from CAPTA_TRANSACCIONES_TN a
                WHERE CODIGO_PRODUCTO=1 
                AND MOVI_NUMERO_COMPROB IN (select TO_CHAR(NUMERO_PAGO) from tc_pagos_tarjeta where trunc(fecha_sistema)=trunc(sysdate) AND CODIGO_CANAL IS NULL AND VALOR<>0)
                AND trunc(MOVI_FECHA_TRANSA)=trunc(sysdate) 
                AND CODIGO_TRANSACCION=4 AND CODIGO_CONCEPTO=190
                --and codigo_movimiento>24604644
                )
    loop
          Ln_Valor_Pago:=0;
          Ln_codigo_socio:=0;
          Lv_mcli_numero_id:=null; 
                     
                 begin
                  /*select a.codigo_socio, mcli_numero_id, codigo_sucursal 
                  into Ln_codigo_socio,Lv_mcli_numero_id, ln_codigo_sucursal_soc 
                  from capta_cuentas_socios a,socios b
                  where a.codigo_socio=b.codigo_socio
                  and a.codigo_empresa=b.codigo_empresa
                  and cuen_numero_cuenta=pag.cuen_numero_cuenta
                  and codigo_producto=1
                  and a.codigo_empresa=1;  */      
                      SELECT a.codigo_socio, p.numero_identificacion,( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
                      INTO Ln_codigo_socio, Lv_mcli_numero_id, ln_codigo_sucursal_soc 
                      FROM capta_cuentas_socios a
                         inner join VIMACOOP.pers_personas p on a.codigo_socio = p.codigo_persona
                         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = a.codigo_socio
                         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = a.codigo_socio
                      WHERE cuen_numero_cuenta = pag.cuen_numero_cuenta
                      AND codigo_producto      = 1;                             
                 exception when no_data_found then
                  Ln_codigo_socio:=0;
                  return;
                 end;  
                
                
                    PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_codigo_empresa,
                                                         1,
                                                         1,--CODIGO_TIPO_CLI,
                                                         1,--PRODUCTO AhV,
                                                         1,--CODIGO_MONEDA,
                                                         146,--CODCONCEPTO,
                                                         pag.cuen_numero_cuenta,
                                                         lv_mcli_numero_id, --cedula
                                                         3,--CODTRANSACCION,
                                                         pag.movi_numero_comprob,
                                                         round(pag.movi_total_efec,2),
                                                         0,
                                                         'Reverso pago de Tarj.Cred.#:'||pag.obs||' Numpag:'||pag.movi_numero_comprob,
                                                         ln_codigo_sucursal_soc,
                                                         1,--CODIGO_AGENCIA,
                                                         Pv_Maquina,
                                                         Pn_codigo_usuario,
                                                         ln_codigo_sucursal_soc,--sucursal del socio
                                                         null, --cuenta contable que mod. en transa
                                                         Ln_NumeroTrx,
                                                         Lv_Error);
                    if LV_ERROR is not null then
                      PV_ERROR:='Error Debito de Ahorros a la Vista: ' || LV_ERROR;
                      return;
                    end if;
    end loop;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar el Pago de Tarjeta. '||sqlerrm;
    return;
  END P_REVERSA_GENERA_PAGOS_AUTO_TC;
  --===============================================================
  PROCEDURE P_BUSCAR_SOCIO( pv_criterio  in varchar2,
                            pv_busca     in varchar2,
                            C_DATOS      out ref_cursor,
                            pv_error     out varchar2)
  is
    Ln_codigo_Socio number:=0;
  BEGIN
    if (trim(pv_criterio)='CODIGO') then
      begin
        select codigo_socio into Ln_codigo_Socio from TC_TARJETAS_ACTIVAS 
        WHERE codigo_socio = TO_NUMBER(trim(pv_busca))
        and estado_tarjeta = 0;--normal
      exception when no_data_found then
        pv_error:='El socio seleccionado no mantiene Tarjeta de Credito o se encuentra Bloqueado..';     
        return;     
      end;        

      OPEN C_DATOS FOR
        /*select * from SOCIOS
        where Codigo_socio = TO_NUMBER(trim(pv_busca));*/
        SELECT * FROM v_datos_socios
        WHERE codigo_socio = to_number(trim(pv_busca));        
      end if;

         ---Para consultas y pagos de tarjetas 
    if (trim(pv_criterio)='PAGOS') then
      begin
        select codigo_socio 
        into Ln_codigo_Socio 
        from TC_TARJETAS_ACTIVAS 
        WHERE codigo_socio = TO_NUMBER(trim(pv_busca))
        --and secuencia_tarjeta_coop = (select max(secuencia_tarjeta_coop) from coopcrea.tc_tarjetas_activas where codigo_socio = TO_NUMBER(trim(:pv_busca)))
        and estado_tarjeta NOT IN (1,2,3)--Se omite(CANCELADA POR CLIENTE, CANCELADA POR EMISOR, CLIENTE NO DESEA LA TARJETA)
        and rownum = 1;
      exception when no_data_found then
        pv_error:='El socio seleccionado no mantiene Tarjeta de Credito o fue Cancelada.';     
        return;     
      end;

      OPEN C_DATOS FOR
        /*select * from SOCIOS
        where Codigo_socio = TO_NUMBER(trim(pv_busca));*/
        SELECT * FROM v_datos_socios
        WHERE codigo_socio = to_number(trim(pv_busca));         
    end if; 

    if (trim(pv_criterio)='BLOQ') then
      OPEN C_DATOS FOR
        /*select * from SOCIOS
        where Codigo_socio = TO_NUMBER(trim(pv_busca));*/
        SELECT * FROM v_datos_socios
        WHERE codigo_socio = to_number(trim(pv_busca));         
    end if;      
      
      
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales: ' || sqlerrm;
  END P_BUSCAR_SOCIO;

  --===============================================================
  PROCEDURE P_BUSCAR_SOCIO_PAGOS( pv_criterio       in varchar2,
                                  pv_busca          in varchar2,
                                  pn_codigo_socio   in number,
                                  C_DATOS           out ref_cursor,
                                  pv_error          out varchar2)
  is
    Ln_codigo_Socio number:=0;
  BEGIN
    OPEN C_DATOS FOR
       select pp.numero_identificacion MCLI_NUMERO_ID, 
              ppn.apellido_paterno mcli_apellido_pat,
              ppn.apellido_materno mcli_apellido_mat,
              ppn.nombres mcli_nombres
       from vimacoop.pers_personas pp
       left join vimacoop.pers_personas_naturales ppn on pp.codigo_persona = ppn.codigo_persona
       where pp.codigo_persona = pn_codigo_socio;
       
        /*SELECT * FROM v_datos_socios
        WHERE codigo_socio = TO_NUMBER(trim(pv_busca));*/
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales: ' || sqlerrm;
  END P_BUSCAR_SOCIO_PAGOS;

  --===============================================================
  PROCEDURE P_DATOS_INVESTIGACION_SOCIO(Pn_CodigoSocio        in varchar2,
                                        C_INVESTIGACION_SOCIO out ref_cursor,
                                        C_CINCO_C             out ref_cursor,
                                        C_CUPOS_TC            out ref_cursor,
                                        pv_error              out varchar2)
  is
  BEGIN
    OPEN C_INVESTIGACION_SOCIO FOR 
      /*select cod_act_econ,
             (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3 and  codigo=cod_act_econ) act_econ, 
             ingreso_socio,score,capacidad_pago from (
            select (SELECT codigo_industria_nivel1 from socios_trabajo_principal where codigo_socio=s.codigo_socio and codigo_empresa=s.codigo_empresa ) cod_act_econ,
                 SUELDO_PROMEDIO_MENSUAL ingreso_socio,
                 nvl((select scoretitular from cred_equifax_consultas where codigo_socio=s.codigo_socio and trunc(fechaconsulta)=(select max(trunc(fechaconsulta)) from cred_equifax_consultas where codigo_socio=s.codigo_socio) and rownum=1),0) score,
                 nvl((select capacidadpago from cred_equifax_consultas where codigo_socio=s.codigo_socio and trunc(fechaconsulta)=(select max(trunc(fechaconsulta)) from cred_equifax_consultas where codigo_socio=s.codigo_socio) and rownum=1),0) capacidad_pago
      from SOCIOS s
      WHERE CODIGO_SOCIO=Pn_CodigoSocio);*/
      SELECT  ( select codigo_actividad
                from VIMACOOP.pers_fuentes_ingreso
                where codigo_persona = p.codigo_persona
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = p.codigo_persona) and principal = 1
                and rownum=1 
              ) as cod_act_econ,
              
              ( select (select aec.descripcion  from vimacoop.sifv_actividades_economicas aec
                        where aec.codigo= t.codigo_actividad )
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = p.codigo_persona
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = p.codigo_persona) and principal=1
                and rownum = 1
              ) as act_econ,
                
              ( select ingresos_mensuales
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = p.codigo_persona
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = p.codigo_persona) and principal=1
                and rownum = 1
              ) as ingreso_socio,
              
                nvl((select scoretitular 
                     from cred_equifax_consultas 
                     where codigo_socio = p.codigo_persona 
                     and trunc(fechaconsulta)=(select max(trunc(fechaconsulta)) 
                                               from cred_equifax_consultas 
                                               where codigo_socio=p.codigo_persona) and rownum=1),0) as score,
                nvl((select capacidadpago 
                     from cred_equifax_consultas 
                     where codigo_socio = p.codigo_persona 
                     and trunc(fechaconsulta)=(select max(trunc(fechaconsulta)) 
                                               from cred_equifax_consultas 
                                               where codigo_socio=p.codigo_persona) and rownum=1),0) as capacidad_pago
      FROM VIMACOOP.pers_personas p
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
      WHERE p.codigo_persona = Pn_CodigoSocio;
      
    OPEN C_CINCO_C FOR       
        SELECT OBSERVACIONES FROM TC_ANALISIS_5C
        WHERE CODIGO_SOCIO=Pn_CodigoSocio
        ORDER BY CODIGO_CINCO_CS;
            
    OPEN C_CUPOS_TC FOR       
        SELECT * FROM tc_cupos_bin_aprobacion
        WHERE CODIGO_SOCIO=Pn_CodigoSocio;
            
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales: ' || sqlerrm;
  END P_DATOS_INVESTIGACION_SOCIO;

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
                              Pv_CodigoError         out varchar2)
  IS
  BEGIN
    delete from tc_cupos_bin_aprobacion where codigo_socio=Pn_Codigo_Socio and codigo_empresa=1;

    insert into tc_cupos_bin_aprobacion
    values
      (Pn_codigo_empresa, Pn_codigo_sucursal, Pn_codigo_usuario, sysdate, 
       Pn_codigo_socio, pv_bin_solicitado, Pv_bin_recomendado, Pv_bin_aprobado, 
       Pn_cupoNac_solicitado, Pn_cupoNac_recomendado, Pn_cupoNac_aprobado, 
       Pn_cupoExt_solicitado, Pn_cupoExt_recomendado, Pn_cupoExt_aprobado,
       Pv_observaciones);

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_GRABA_CUPO_TC;

 
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_PAGOS_TARJETAS (pv_tipo_busqueda      in varchar2,
                                    pn_codigo_socio       in number,
                                    pn_codigo_usuario     in number,
                                    pv_numero_tarjeta     in varchar2,
                                    pd_fecha_inicial      in date,
                                    pd_fecha_final        in date,
                                    c_datos               out ref_cursor,
                                    Pv_CodigoError        out varchar2)
  IS
  BEGIN
    --==Busqueda por fechas
    if pv_tipo_busqueda = 'FE' then
      OPEN c_datos FOR
        select pt.numero_pago,
               pt.codigo_socio,
               (f_nombre_socio(pt.codigo_socio)) nombre_socio,
               pt.cuen_numero_cuenta_debita,
               pt.numero_tarjeta, 
               pt.fecha_pago,
               pt.valor,
               pt.observacion,
               pt.codigo_usuario
        from tc_pagos_tarjeta pt
        where pt.codigo_socio = pn_codigo_socio
        and trunc(pt.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
        --and pt.codigo_usuario = pn_codigo_usuario
        order by pt.numero_pago;
    end if;
    
    --==Busqueda por codigo de socio
    if pv_tipo_busqueda = 'SO' then
      OPEN c_datos FOR
        select pt.numero_pago,
               pt.codigo_socio,
               (f_nombre_socio(pt.codigo_socio)) nombre_socio,
               pt.cuen_numero_cuenta_debita,
               pt.numero_tarjeta,  
               pt.fecha_pago,
               pt.valor,
               pt.observacion,
               pt.codigo_usuario
        from tc_pagos_tarjeta pt
        where pt.codigo_socio = pn_codigo_socio
        --and pt.codigo_usuario = pn_codigo_usuario
        order by pt.numero_pago;
    end if;
    
    --==Busqueda por numero de tarjeta
    if pv_tipo_busqueda = 'NT' then
      OPEN c_datos FOR
        select pt.numero_pago,
               pt.codigo_socio,
               (f_nombre_socio(pt.codigo_socio)) nombre_socio,
               pt.cuen_numero_cuenta_debita,
               pt.numero_tarjeta, 
               pt.fecha_pago,
               pt.valor,
               pt.observacion,
               pt.codigo_usuario
        from tc_pagos_tarjeta pt
        where pt.numero_tarjeta = pv_numero_tarjeta
        --and pt.codigo_usuario = pn_codigo_usuario
        order by pt.numero_pago;
    end if;  
    
    --==Busqueda por codigo del Pago
    if pv_tipo_busqueda = 'CP' then
      OPEN c_datos FOR
        select pt.numero_pago,
               pt.fecha_pago,
               pt.codigo_sucursal,
               (f_nombre_sucursal(pt.codigo_sucursal)) descripcion_sucursal,
               pt.codigo_usuario,
               (f_nombre_usuario(pt.codigo_usuario)) nombre_usuario,
               --decode(ta.forma_pago,'D','DEBITO DE LA CUENTA', 'E', 'EFECTIVO') forma_pago,
               'DEBITO A LA CUENTA' forma_pago,
               pt.cuen_numero_cuenta_debita,
               pt.numero_tarjeta,
               pt.codigo_socio,
               (f_nombre_socio(pt.codigo_socio)) nombre_socio,
               pt.observacion,
               'MASTERCARD ESTANDAR' tipo_tarjeta,
               pt.valor
        from tc_pagos_tarjeta pt,
             tc_tarjetas_activas ta
        where pt.numero_pago = pn_codigo_socio
        and pt.numero_tarjeta = ta.id_numero_tarjeta;
    end if;  

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_DATOS_PAGOS_TARJETAS;

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_AVANCES_TARJETAS (pv_tipo_busqueda      in varchar2,
                                      pn_codigo_socio       in number,
                                      pn_codigo_usuario     in number,
                                      pv_numero_tarjeta     in varchar2,
                                      pd_fecha_inicial      in date,
                                      pd_fecha_final        in date,
                                      c_datos               out ref_cursor,
                                      Pv_CodigoError        out varchar2)
  IS
  BEGIN
    --==Busqueda por fechas
    if pv_tipo_busqueda = 'FE' then
      OPEN c_datos FOR
        select av.numero_autorizacion,
               av.fecha_registro,
               av.id_numero_tarjeta,
               av.forma_pago,
               av.plazo,
               av.valor,
               av.id,
               f_nombre_usuario(av.codigo_usuario) nombre_usuario,
               c.descripcion_canal
        from TC_TRANSA_AVANCES av,
             tc_tarjetas_activas ta,
             conf_canal c
        where trunc(av.fecha_registro) between pd_fecha_inicial and pd_fecha_final
        and ta.codigo_socio = pn_codigo_socio
        and av.id_numero_tarjeta = ta.id_numero_tarjeta
        and av.estado = 'T'
        AND av.codigo_canal = c.codigo_canal
        --and av.codigo_usuario = pn_codigo_usuario
        order by av.numero_autorizacion;
    end if;
    
    --==Busqueda por codigo de socio
    if pv_tipo_busqueda = 'SO' then
      OPEN c_datos FOR
        select av.numero_autorizacion,
               av.fecha_registro,
               av.id_numero_tarjeta,
               av.forma_pago,
               av.plazo,
               av.valor,
               av.id,
               f_nombre_usuario(av.codigo_usuario) nombre_usuario
        from TC_TRANSA_AVANCES av,
             tc_tarjetas_activas ta
        where ta.codigo_socio = pn_codigo_socio
        and av.id_numero_tarjeta = ta.id_numero_tarjeta
        and av.estado = 'T'
        --and av.codigo_usuario = pn_codigo_usuario
        order by av.numero_autorizacion;
    end if;
    
    --==Busqueda por numero de tarjeta
    if pv_tipo_busqueda = 'NT' then
      OPEN c_datos FOR
        select av.numero_autorizacion,
               av.fecha_registro,
               av.id_numero_tarjeta,
               av.forma_pago,
               av.plazo,
               av.valor,
               av.id,
               f_nombre_usuario(av.codigo_usuario) nombre_usuario
        from TC_TRANSA_AVANCES av
        where av.id_numero_tarjeta = pv_numero_tarjeta
        and av.estado = 'T'
        order by av.numero_autorizacion;
    end if;  
    --==Busqueda por numero de Autorizacion
    --==Para esta busqueda utilizamos pv_numero_tarjeta
    --==para la busqueda y no agregar otro parametro
    if pv_tipo_busqueda = 'NA' then
      OPEN c_datos FOR
        /*SELECT
            *
        FROM
            (
                SELECT
                    av.fecha_registro,
                    av.id_numero_tarjeta,
                    'PRINCIPAL'                                                        tipo_tarjeta,
                    'MASTERCARD'                                                       modelo,
                    s.mcli_numero_id,
                    ( f_nombre_socio(s.codigo_socio) )                                 nombre_socio,
                    ta.cuen_numero_cuenta,
                    av.plazo,
                    av.valor,
                    decode(ta.forma_pago, 'D', 'DEBITO DE LA CUENTA', 'E', 'EFECTIVO') forma_cobro,
                    av.numero_autorizacion,
                    ( f_nombre_sucursal(av.codigo_sucursal) )                          descripcion_sucursal,
                    av.forma_pago,
                    ( f_nombre_usuario(av.codigo_usuario) )                            nombre_usuario,
                    tta.valor_cuota,
                    tta.total_interes,
                    tta.valor_solca,
                    av.tasa_nominal,
                    (
                        SELECT
                            costo
                        FROM
                            coopcrea.tc_costos_avances_tarjetas
                        WHERE
                                av.valor >= valor_minimo
                            AND av.valor <= valor_maximo
                            AND ROWNUM = 1
                    )                                                                  costo_avance
                FROM
                         tc_transa_avances av
                    INNER JOIN coopcrea.tc_tarjetas_activas   ta ON ta.id_numero_tarjeta = av.id_numero_tarjeta
                    INNER JOIN coopcrea.socios                s ON s.codigo_socio = ta.codigo_socio
                                                    AND s.codigo_empresa = 1
                    LEFT JOIN coopcrea.tc_tabla_amortizacion tta ON tta.id_numero_tarjeta = ta.id_numero_tarjeta
                                                                    AND tta.numero_autorizacion = av.numero_autorizacion
                                                                    AND ROWNUM = 1
                WHERE
                    av.numero_autorizacion = pv_numero_tarjeta
            )
        WHERE
            ROWNUM = 1;*/
      SELECT
        *
      FROM (
              SELECT  av.fecha_registro,
                      av.id_numero_tarjeta,
                      'PRINCIPAL'                       as tipo_tarjeta,
                      'MASTERCARD'                      as modelo,
                      p.numero_identificacion           as mcli_numero_id,
                    ( f_nombre_socio(p.codigo_persona)) as nombre_socio,
                      ta.cuen_numero_cuenta,
                      av.plazo,
                      av.valor,
                      decode(ta.forma_pago,'D','DEBITO DE LA CUENTA', 'E', 'EFECTIVO') as forma_cobro,
                      av.numero_autorizacion,
                    ( f_nombre_sucursal(av.codigo_sucursal))                           as descripcion_sucursal,
                      av.forma_pago,
                    ( f_nombre_usuario(av.codigo_usuario))                             as nombre_usuario,

                      tta.valor_cuota,
                      tta.total_interes,
                      tta.valor_solca,
                      av.tasa_nominal,

                    ( SELECT costo
                      FROM  coopcrea.tc_costos_avances_tarjetas
                      WHERE av.valor >= valor_minimo
                      AND av.valor   <= valor_maximo
                      AND ROWNUM     = 1
                    ) as costo_avance
                    
              FROM tc_tarjetas_activas ta
                   inner join VIMACOOP.pers_personas p on ta.codigo_socio = p.codigo_persona
                   left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = ta.codigo_socio
                   left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = ta.codigo_socio
                   inner join tc_transa_avances av on av.id_numero_tarjeta = ta.id_numero_tarjeta
                   left join tc_tabla_amortizacion tta on tta.id_numero_tarjeta = ta.id_numero_tarjeta
                                                and tta.numero_autorizacion = av.numero_autorizacion
                                                and rownum = 1
              WHERE av.numero_autorizacion = pv_numero_tarjeta 
           )
      WHERE ROWNUM = 1;            
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_LISTA_AVANCES_TARJETAS;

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
                                        pn_codigo_canal          IN number default 4)
  IS
    ln_secuencia_diferido    number:=0;
  BEGIN
    select nvl(max(secuencia_diferido) ,0)+1
    into ln_secuencia_diferido
    from TC_TRANSA_DIFERIDOS;
    
    insert into TC_TRANSA_DIFERIDOS
    values( ln_secuencia_diferido,-- NUMBER not null,
            pv_id_numero_tarjeta,--  VARCHAR2(15),
            pn_valor_minimo,--       NUMBER(16,2),
            pn_valor_total,--        NUMBER(16,2),
            pn_valor_diferido,--     NUMBER(16,2),
            pv_forma_pago,--         VARCHAR2(20),
            pn_plazo,--              NUMBER,
            pn_codigo_empresa,--     NUMBER(4) not null,
            pn_codigo_sucursal,--    NUMBER(4),
            pn_codigo_agencia,--     NUMBER(4),
            pn_codigo_usuario,--     NUMBER(5),
            pv_codigo_maquina,--     VARCHAR2(200),
            sysdate,--fecha_registro     DATE,
            'N', --estado             VARCHAR2(1)
            pn_codigo_canal,
            pn_tasa_nominal
          );
          
     pn_secuencia_diferido:=ln_secuencia_diferido;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GRABAR DIFERIDOS: ' || sqlerrm;
  END P_GRABAR_TRANSA_DIFERIDOS;

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_DIFERIDOS_TARJETAS (pv_tipo_busqueda      in varchar2,
                                        pn_codigo_socio       in number,
                                        pn_codigo_usuario     in number,
                                        pv_numero_tarjeta     in varchar2,
                                        pd_fecha_inicial      in date,
                                        pd_fecha_final        in date,
                                        c_datos               out ref_cursor,
                                        Pv_CodigoError        out varchar2)
  IS
  BEGIN
    --==Busqueda por fechas
    if pv_tipo_busqueda = 'FE' then
      OPEN c_datos FOR
        select td.secuencia_diferido,
               td.id_numero_tarjeta,
               ta.codigo_socio,
               (f_nombre_socio(ta.codigo_socio)) nombre_socio,
               td.valor_diferido,
               td.forma_pago,
               td.plazo,
               td.fecha_registro,
               td.estado,
               c.descripcion_canal
        from TC_TRANSA_DIFERIDOS td,
             TC_TARJETAS_ACTIVAS ta,
             conf_canal c
        where td.id_numero_tarjeta = ta.id_numero_tarjeta
        and trunc(td.fecha_registro) between pd_fecha_inicial and pd_fecha_final
        and ta.codigo_socio = pn_codigo_socio
        --and td.codigo_usuario = pn_codigo_usuario
        and td.estado = 'N'
        and c.codigo_canal = td.codigo_canal
        order by td.fecha_registro;
    end if;
    
    --==Busqueda por codigo de socio
    if pv_tipo_busqueda = 'SO' then
      OPEN c_datos FOR
        select td.secuencia_diferido,
               td.id_numero_tarjeta,
               ta.codigo_socio,
               (f_nombre_socio(ta.codigo_socio)) nombre_socio,
               td.valor_diferido,
               td.forma_pago,
               td.plazo,
               td.fecha_registro,
               td.estado
        from TC_TRANSA_DIFERIDOS td,
             TC_TARJETAS_ACTIVAS ta
        where td.id_numero_tarjeta = ta.id_numero_tarjeta
        and ta.codigo_socio = pn_codigo_socio
        --and td.codigo_usuario = pn_codigo_usuario
        and td.estado = 'N'
        order by td.fecha_registro;
    end if;
    
    --==Busqueda por numero de tarjeta
    if pv_tipo_busqueda = 'NT' then
      OPEN c_datos FOR
        select td.secuencia_diferido,
               td.id_numero_tarjeta,
               ta.codigo_socio,
               (f_nombre_socio(ta.codigo_socio)) nombre_socio,
               td.valor_diferido,
               td.forma_pago,
               td.plazo,
               td.fecha_registro,
               td.estado
        from TC_TRANSA_DIFERIDOS td,
             TC_TARJETAS_ACTIVAS ta
        where td.id_numero_tarjeta = ta.id_numero_tarjeta
        and td.id_numero_tarjeta = pv_numero_tarjeta
        --and td.codigo_usuario = pn_codigo_usuario
        and td.estado = 'N'
        order by td.fecha_registro;
    end if;  
    --==Busqueda por numero de Autorizacion
    --==Para esta busqueda utilizamos pn_codigo_socio
    --==para la busqueda y no agregar otro parametro
    if pv_tipo_busqueda = 'NS' then
      OPEN c_datos FOR
        /*select  av.fecha_registro,
                av.id_numero_tarjeta,
                'PRINCIPAL' tipo_tarjeta,
                'MASTERCARD' modelo,
                s.mcli_numero_id,
                (f_nombre_socio(s.codigo_socio))nombre_socio,
                av.secuencia_diferido,
                'Consumo Normal' tipo_diferido,
                av.plazo,
                av.valor_diferido,
                decode(ta.forma_pago,'D','DEBITO DE LA CUENTA', 'E', 'EFECTIVO') forma_cobro,
                (f_nombre_sucursal(av.codigo_sucursal)) descripcion_sucursal,
                av.forma_pago,
                (f_nombre_usuario(av.codigo_usuario)) nombre_usuario,
                 av.tasa_nominal
        from TC_TRANSA_DIFERIDOS av,
             tc_tarjetas_activas ta,
             socios s
        where av.secuencia_diferido = pn_codigo_socio
        and av.id_numero_tarjeta = ta.id_numero_tarjeta
        and ta.codigo_socio = s.codigo_socio; */
        SELECT  
                av.fecha_registro,
                av.id_numero_tarjeta,
                'PRINCIPAL'                       as tipo_tarjeta,
                'MASTERCARD'                      as modelo,
                p.numero_identificacion           as mcli_numero_id,
              ( f_nombre_socio(p.codigo_persona)) as nombre_socio,
                av.secuencia_diferido,
                'Consumo Normal'                  as tipo_diferido,
                av.plazo,
                av.valor_diferido,
                decode(ta.forma_pago,'D','DEBITO DE LA CUENTA', 'E', 'EFECTIVO') as forma_cobro,
              ( f_nombre_sucursal(av.codigo_sucursal))                           as descripcion_sucursal,
                av.forma_pago,
              ( f_nombre_usuario(av.codigo_usuario))                             as nombre_usuario,
                av.tasa_nominal
        FROM tc_tarjetas_activas ta
             inner join VIMACOOP.pers_personas p on ta.codigo_socio = p.codigo_persona
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = ta.codigo_socio
             left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = ta.codigo_socio
             left join tc_transa_diferidos av on av.id_numero_tarjeta = ta.id_numero_tarjeta
        WHERE av.secuencia_diferido = pn_codigo_socio;         
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_LISTA_DIFERIDOS_TARJETAS;

  --===============================================================
  --===============================================================
  PROCEDURE P_MOVIMIENTOS_TARJETAS (pv_tipo_busqueda      in varchar2,
                                    pv_numero_tarjeta     in varchar2,
                                    pd_fecha_inicial      in date,
                                    pd_fecha_final        in date,
                                    c_datos               out ref_cursor,
                                    Pv_CodigoError        out varchar2)
  IS
  BEGIN
    --==Busqueda por fechas
    if pv_tipo_busqueda = 'FE' then
      OPEN c_datos FOR
        select (case when ta.estado = 'P' then 
                   ta.fecha_registro
                else
                  ta.fecha_modifica
                end)fecha,
                
               ta.id_numero_tarjeta,
               ta.numero_autorizacion,
               ta.valor,
               (case when ta.estado = 'P' then 
                   ta.codigo_usuario
                else
                  ta.codigo_usu_modifica
                end)codigo_usuario,
                
                (case when ta.estado = 'P' then 
                   f_nombre_usuario(ta.codigo_usuario)
                else
                  f_nombre_usuario(ta.codigo_usu_modifica)
                end)nombre_usuario,
                
                (case when ta.estado = 'P' then 
                   ta.codigo_sucursal
                else
                  ta.codigo_suc_modifica
                end)codigo_sucursal,
                
                (case when ta.estado = 'P' then 
                   f_nombre_sucursal(ta.codigo_sucursal)
                else
                  f_nombre_sucursal(ta.codigo_suc_modifica)
                end)nombre_sucursal,
                
               ta.estado,
               
               (case when ta.estado = 'P' then 'PENDIENTE'
                     when ta.estado = 'R' then 'REVERSADO'
                     when ta.estado = 'T' then 'PROCESADO'
                else 'NO DEFINIDO'       
                end)descripcion_estado,
                ta.observaciones_modifica
        from TC_TRANSA_AVANCES ta
        where trunc(ta.fecha_registro) between pd_fecha_inicial and pd_fecha_final
        and ta.id_numero_tarjeta= pv_numero_tarjeta
        order by ta.fecha_registro;
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_MOVIMIENTOS_TARJETAS;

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
                                pv_error                 out varchar2)
  IS
    ln_secuencia_pin    number:=0;
  BEGIN
    select nvl(max(secuencia_pin) ,0)+1
    into ln_secuencia_pin
    from TC_REGISTRO_PIN;
    
    insert into TC_REGISTRO_PIN
    values( ln_secuencia_pin,--     NUMBER not null,
            pv_id_numero_tarjeta,-- VARCHAR2(100) not null,
            pn_pin_actual,--        NUMBER,
            pn_pin_nuevo,--         NUMBER,
            pv_proceso,--           VARCHAR2(2),
            pv_observaciones,--     VARCHAR2(500),
            pn_codigo_empresa,--    NUMBER(4),
            pn_codigo_sucursal,--   NUMBER(4),
            pn_codigo_agencia,--    NUMBER(4),
            pn_codigo_usuario,--    NUMBER(5),
            pv_nombre_maquina,--    VARCHAR2(200),
            sysdate -- fecha_sistema     DATE
          );
          
     pn_secuencia_pin:=ln_secuencia_pin;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GRABAR CAMBIO PIN: ' || sqlerrm;
  END P_GRABAR_CAMBIO_PIN;

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_CAMBIO_PIN(pv_tipo_busqueda     in varchar2,
                              pn_codigo_socio       in number,
                              pn_secuencia_pin      in number,
                              pv_numero_tarjeta     in varchar2,
                              pd_fecha_inicial      in date,
                              pd_fecha_final        in date,
                              c_datos               out ref_cursor,
                              Pv_CodigoError        out varchar2)
  IS
  BEGIN
    --==Busqueda por fechas
    if pv_tipo_busqueda = 'FE' then
      OPEN c_datos FOR
        select rp.secuencia_pin,
             rp.id_numero_tarjeta,
             rp.pin_actual,
             rp.pin_nuevo,
             ta.codigo_socio,
             (f_nombre_socio(ta.codigo_socio)) nombre_socio,
             decode(rp.proceso,'CP','CAMBIO PIN','RP','RESETEO PIN') proceso,
             rp.observaciones,
             rp.codigo_sucursal,
             (f_nombre_sucursal(rp.codigo_sucursal)) descripcion_sucursal,
             rp.codigo_usuario,
             (f_nombre_usuario(rp.codigo_usuario)) nombre_usuario,
             rp.fecha_sistema 
        from TC_REGISTRO_PIN rp,
             TC_TARJETAS_ACTIVAS ta
        where rp.id_numero_tarjeta = ta.id_numero_tarjeta
        and trunc(rp.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
        order by rp.fecha_sistema;
    end if;
    
    --==Busqueda por codigo de socio
    if pv_tipo_busqueda = 'SO' then
      OPEN c_datos FOR
        select rp.secuencia_pin,
             rp.id_numero_tarjeta,
             rp.pin_actual,
             rp.pin_nuevo,
             ta.codigo_socio,
             (f_nombre_socio(ta.codigo_socio)) nombre_socio,
             decode(rp.proceso,'CP','CAMBIO PIN','RP','RESETEO PIN') proceso,
             rp.observaciones,
             rp.codigo_sucursal,
             (f_nombre_sucursal(rp.codigo_sucursal)) descripcion_sucursal,
             rp.codigo_usuario,
             (f_nombre_usuario(rp.codigo_usuario)) nombre_usuario,
             rp.fecha_sistema 
        from TC_REGISTRO_PIN rp,
             TC_TARJETAS_ACTIVAS ta
        where rp.id_numero_tarjeta = ta.id_numero_tarjeta
        and ta.codigo_socio = pn_codigo_socio
        order by rp.fecha_sistema;
    end if;
    
    --==Busqueda por numero de tarjeta
    if pv_tipo_busqueda = 'NT' then
      OPEN c_datos FOR
        select rp.secuencia_pin,
             rp.id_numero_tarjeta,
             rp.pin_actual,
             rp.pin_nuevo,
             ta.codigo_socio,
             (f_nombre_socio(ta.codigo_socio)) nombre_socio,
             decode(rp.proceso,'CP','CAMBIO PIN','RP','RESETEO PIN') proceso,
             rp.observaciones,
             rp.codigo_sucursal,
             (f_nombre_sucursal(rp.codigo_sucursal)) descripcion_sucursal,
             rp.codigo_usuario,
             (f_nombre_usuario(rp.codigo_usuario)) nombre_usuario,
             rp.fecha_sistema 
        from TC_REGISTRO_PIN rp,
             TC_TARJETAS_ACTIVAS ta
        where rp.id_numero_tarjeta = ta.id_numero_tarjeta
        and rp.id_numero_tarjeta = pv_numero_tarjeta
        order by rp.fecha_sistema;
    end if;  
    --==Busqueda por numero de secuencia
    if pv_tipo_busqueda = 'NS' then
      OPEN c_datos FOR
        /*select rp.secuencia_pin,
               rp.fecha_sistema,
               rp.id_numero_tarjeta,
               'PRINCIPAL' tipo_tarjeta,
               'MASTERCARD' modelo,
               s.mcli_numero_id,
               (f_nombre_socio(ta.codigo_socio)) nombre_socio,
               rp.codigo_sucursal,
               (f_nombre_sucursal(rp.codigo_sucursal)) descripcion_sucursal,
               rp.codigo_usuario,
               (f_nombre_usuario(rp.codigo_usuario)) nombre_usuario,
               rp.observaciones
        from TC_REGISTRO_PIN rp,
             TC_TARJETAS_ACTIVAS ta,
             socios s
        where rp.id_numero_tarjeta = ta.id_numero_tarjeta
        and ta.codigo_socio = s.codigo_socio
        and rp.secuencia_pin = pn_secuencia_pin;*/
        SELECT 
               rp.secuencia_pin,
               rp.fecha_sistema,
               rp.id_numero_tarjeta,
               'PRINCIPAL'                            as tipo_tarjeta,
               'MASTERCARD'                           as modelo,
               p.numero_identificacion                as mcli_numero_id,
             ( f_nombre_socio(ta.codigo_socio))       as nombre_socio,
               rp.codigo_sucursal,
             ( f_nombre_sucursal(rp.codigo_sucursal)) as descripcion_sucursal,
               rp.codigo_usuario,
             ( f_nombre_usuario(rp.codigo_usuario))   as nombre_usuario,
               rp.observaciones
        FROM tc_registro_pin rp
             inner join tc_tarjetas_activas ta on rp.id_numero_tarjeta = ta.id_numero_tarjeta 
             inner join VIMACOOP.pers_personas p on ta.codigo_socio = p.codigo_persona
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = ta.codigo_socio
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = ta.codigo_socio
        WHERE rp.secuencia_pin = pn_secuencia_pin;
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_LISTA_CAMBIO_PIN;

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
                                      pv_num_tarjeta_enmascarada  in varchar2,
                                      --pv_canal                 in varchar2,
                                      --pv_dispositivo           in varchar2,
                                      pn_secuencia_bloqueo     out number,
                                      pv_error                 out varchar2)
  IS
    ln_secuencia_bloqueo    number:=0;
    ln_codigo_socio         number:=0; 
    ln_codigo_cliente       number:=0;
    lv_Error                varchar2(4000);
    ln_existe_bloqueo       number:=0;
  BEGIN

    /*select count(*)
    into ln_existe_bloqueo 
    from tc_tarjetas_activas
    where id_numero_tarjeta = pv_id_numero_tarjeta
    and estado_tarjeta = 0;
    
    if ln_existe_bloqueo > 0 then
      pv_error:='La tarjeta ' || pv_id_numero_tarjeta || ' ya se encuentra desbloqueada.';
      return;
    end if;*/

    select nvl(max(secuencia_bloqueo) ,0)+1
    into ln_secuencia_bloqueo
    from TC_TARJETAS_BLOQUEOS;
    
    insert into TC_TARJETAS_BLOQUEOS
    values( ln_secuencia_bloqueo,-- NUMBER not null,
            pv_id_numero_tarjeta,-- VARCHAR2(100) not null,
            pn_codigo_bloqueo,--    NUMBER,
            pv_observaciones,--     VARCHAR2(500),
            pv_proceso,--           VARCHAR2(2),
            pn_codigo_empresa,--    NUMBER not null,
            pn_codigo_sucursal,--   NUMBER,
            pn_codigo_usuario,--    NUMBER,
            pv_nombre_maquina,--    VARCHAR2(200),
            sysdate, --fecha_sistema     DATE
            null,
            null,
            pv_num_tarjeta_enmascarada
          );
          
     pn_secuencia_bloqueo:=ln_secuencia_bloqueo;
     
     begin
       select codigo_socio, codigo_cliente 
       into ln_codigo_socio, ln_codigo_cliente 
       from tc_tarjetas_activas
       where id_numero_tarjeta = Pv_Id_numero_tarjeta;
     exception when others then
       pv_error:='Exception BUSCAR DATOS TARJETA: ' || sqlerrm;
     end;
     
     P_BLOQUEO_DESBLOQUEO_TARJETA(Pn_codigo_empresa,--     in number,
                                  Pn_codigo_sucursal,--    in number,
                                  Pn_codigo_usuario,--     in number,
                                  ln_codigo_socio,--       in number,
                                  ln_codigo_cliente,--     in number,
                                  Pv_Id_numero_tarjeta,--  in varchar2,
                                  pn_codigo_bloqueo,--     in number,
                                  Pv_nombre_maquina,--     in varchar2,
                                  lv_Error --              out varchar2
                                  );
     if lv_Error is not null then
       pv_error:= 'Error bloqueo debloqueo: ' || lv_Error;
     end if;                                 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GRABAR BLOQUEO: ' || sqlerrm;
  END P_GRABAR_BLOQUEO_TARJETAS;

  --===============================================================
  --===============================================================
    PROCEDURE P_DATOS_IMPRESION_BLOQUEO(pn_secuencia_bloqueo       in number,
                                      c_datos                    out ref_cursor,
                                      Pv_CodigoError             out varchar2)
  IS
  BEGIN
    OPEN c_datos FOR
      /*select tb.secuencia_bloqueo,
             tb.fecha_sistema,
             tb.id_numero_tarjeta,
             decode(tb.proceso,'BT','BLOQUEO DE TARJETA',
                               'DT','DESBLOQUEO DE TARJETA',
                               'CT','CANCELACION DE TARJETA') proceso,
             'PRINCIPAL' tipo_tarjeta,
             'MASTERCARD' modelo,
             s.mcli_numero_id,
             (f_nombre_socio(ta.codigo_socio)) nombre_socio,
             tb.codigo_sucursal,
             (f_nombre_sucursal(tb.codigo_sucursal)) descripcion_sucursal,
             tb.codigo_usuario,
             (f_nombre_usuario(tb.codigo_usuario)) nombre_usuario,
             tb.observaciones
      from TC_TARJETAS_BLOQUEOS tb,
           TC_TARJETAS_ACTIVAS ta,
           socios s
      where tb.id_numero_tarjeta = ta.id_numero_tarjeta
      and ta.codigo_socio = s.codigo_socio
      and tb.secuencia_bloqueo = pn_secuencia_bloqueo;*/
      SELECT tb.secuencia_bloqueo,
             tb.fecha_sistema,
             tb.id_numero_tarjeta,
             decode(tb.proceso,'BT','BLOQUEO DE TARJETA',
                               'DT','DESBLOQUEO DE TARJETA',
                               'CT','CANCELACION DE TARJETA') as proceso,
             'PRINCIPAL'                            as tipo_tarjeta,
             'MASTERCARD'                           as modelo,
             p.numero_identificacion                as mcli_numero_id,
           ( f_nombre_socio(ta.codigo_socio))       as nombre_socio,
             tb.codigo_sucursal,
           ( f_nombre_sucursal(tb.codigo_sucursal)) as descripcion_sucursal,
             tb.codigo_usuario,
           ( f_nombre_usuario(tb.codigo_usuario))   as nombre_usuario,
             tb.observaciones,
             ta.cuen_numero_cuenta,
             tb.num_tarjeta_enmascarada
      FROM tc_tarjetas_bloqueos tb
           inner join tc_tarjetas_activas ta on ta.id_numero_tarjeta = tb.id_numero_tarjeta
           inner join VIMACOOP.pers_personas p on ta.codigo_socio = p.codigo_persona
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = ta.codigo_socio
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = ta.codigo_socio
      where tb.secuencia_bloqueo = pn_secuencia_bloqueo;      
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_DATOS_IMPRESION_BLOQUEO;
  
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
                            pv_tipo_solicitud            IN VARCHAR2 DEFAULT 'V')
  IS
    Lv_Estado_TC        varchar2(1);
    ln_existe           number:=0;
    ln_canal            number:=0;
    ORDEN VARCHAR2(1000);
  BEGIN
       begin
          select ESTADO_CRED 
          into Lv_Estado_TC
          from tc_solicitud_tc 
          where numero_solicitud=Pn_numero_solicitud
          and codigo_empresa=PN_CODIGO_EMPRESA;
      exception when others then
          Lv_Estado_TC:='P';
      end;
      
      if(Lv_Estado_TC <> 'D') then
        if Lv_Estado_TC <> PV_ESTADO_TC then
          PV_ERROR:='El estado de la tarjeta se ha modificado ' || 
          case when Lv_Estado_TC='T' then 'a: Aprobacion Tecnica'
          when Lv_Estado_TC='P' then 'a: Pendiente'
          when Lv_Estado_TC='R' then 'a: Revision'
          when Lv_Estado_TC='A' then 'a: Aprobado'
          when Lv_Estado_TC='E' then 'a: Entregada'
          when Lv_Estado_TC='D' then 'a: Devolucion'
          else '..' end 
          || ' para grabar la Solicitud de Tarjeta de Credito debe recuperarlo nuevamente...';
          return;
        end if;
      end if;
      
     
      if Pv_direccion = 'Domicilio Agencia' then
        PV_ERROR:='Tiene que seleccionar una de las sucursales.: ' || Pv_direccion;
        return;
      end if;
      
      if Pv_direccion = '--seleccionar--' then
        PV_ERROR:='No se ha seleccionado ninguna direccion, por favor seleccionar un de las direcciones de entrega: ' || Pv_direccion;
        return;
      end if; 
      
      
      if PV_ESTADO_TC NOT IN('E') AND Pn_numero_solicitud = 'NEW' then
         ln_canal:=pn_codigo_canal;
      
         begin
          select count(*) 
          into ln_existe
          from tc_solicitud_tc 
          where codigo_socio=Pn_codigo_socio
          and codigo_empresa=PN_CODIGO_EMPRESA
          and estado_cred <> 'N';
        exception when others then
          ln_existe:=0;
        end;
        
        /*if ln_existe > 0 then --PRUEBAS AC
          pv_error:='El socio con el codigo ' || Pn_codigo_socio || ' ya tiene una solicitud';
          return;
        end if;*/ 
        
        --==Verificamos si el socio tiene una tarjeta activa.
        ln_existe:=0;
        begin
          select count(*)
          into ln_existe
          from tc_tarjetas_activas
          where codigo_socio = Pn_codigo_socio
          and estado_tarjeta = 0; 
        exception when others then
          pv_error:='Error al momento de verificar la informacion de la tarjeta: ' || sqlerrm;
          return;
        end;
        
        /*if ln_existe > 0 then ----PRUEBAS AC
          pv_error:='El socio con el codigo ' || Pn_codigo_socio || ' ya tiene una tarjeta activa.';
          return;
        end if;*/
        --===
      
        SELECT SECUENCIA INTO Pn_numero_solicitud FROM CONF_SECUENCIAS_SISTEMA WHERE CODIGO_SECUENCIA=21;
        UPDATE CONF_SECUENCIAS_SISTEMA SET SECUENCIA=SECUENCIA+1 WHERE CODIGO_SECUENCIA=21;
        delete from tc_solicitud_tc where numero_solicitud = Pn_numero_solicitud;
        delete from tc_ingresos_egresos where numero_solicitud = Pn_numero_solicitud;
        delete from tc_activos_pasivos where numero_solicitud = Pn_numero_solicitud;
        delete from tc_analisis_5c where numero_solicitud = Pn_numero_solicitud;
        delete from tc_info_financiera where numero_solicitud = Pn_numero_solicitud;
        delete from tc_calificacion_equifax where numero_solicitud = Pn_numero_solicitud;
        delete from SOCIOS_INGRESOS_EGRESOS_CRED where codigo_socio=Pn_codigo_socio;
        delete from SOCIOS_ACTIVOS_PASIVOS_CREDITO where codigo_socio=Pn_codigo_socio;
        delete from TC_GARANTES where numero_solicitud = Pn_numero_solicitud;
      else
        begin
          select codigo_canal 
          into ln_canal
          from tc_solicitud_tc
          where numero_solicitud=Pn_numero_solicitud
          and codigo_empresa=PN_CODIGO_EMPRESA;
        exception when others then
          ln_canal:=0;
        end;
        
        delete from tc_solicitud_tc where numero_solicitud = Pn_numero_solicitud;
        delete from tc_ingresos_egresos where numero_solicitud = Pn_numero_solicitud;
        delete from tc_activos_pasivos where numero_solicitud = Pn_numero_solicitud;
        
        if Pv_estado_tc = 'R' then
           delete from tc_analisis_5c where numero_solicitud = Pn_numero_solicitud;
           delete from tc_calificacion_equifax where numero_solicitud = Pn_numero_solicitud;
        end if;
                
        delete from tc_info_financiera where numero_solicitud = Pn_numero_solicitud;
        delete from SOCIOS_INGRESOS_EGRESOS_CRED where codigo_socio=Pn_codigo_socio;
        delete from SOCIOS_ACTIVOS_PASIVOS_CREDITO where codigo_socio=Pn_codigo_socio;
        delete from TC_GARANTES where numero_solicitud = Pn_numero_solicitud;
      end if;  
        
      ORDEN :=CASE WHEN PV_ESTADO_TC NOT IN('E') AND Pn_numero_solicitud='NEW' THEN 'P' ELSE PV_ESTADO_TC END;
      
      if ln_canal = 0 then
        Pv_Error:='Error al verificar la informacion del canal.';
        return;
      end if;
      
      begin
        insert into tc_solicitud_tc values (Pn_codigo_empresa, 
                                            Pn_numero_solicitud, 
                                            Pn_codigo_socio, 
                                            Pd_fecha_solicitud, 
                                            Pn_codigo_usuario_ejecutivo, 
                                            Pn_cuen_numero_cuenta, 
                                            Pv_tipo_cobro, 
                                            Pn_cupo_solicitado, 
                                            Pn_bin, 
                                            Pv_tipo_pago, 
                                            Pv_nombre_plastico, 
                                            Pv_lugar_direccion, 
                                            Pv_direccion, 
                                            Pv_tiene_garante, 
                                            ORDEN, 
                                            Pv_obs, 
                                            Pn_codigo_sucursal, 
                                            Pn_codigo_agencia, 
                                            Pv_email, 
                                            Pv_vinculado, 
                                            0,
                                            null,
                                            Pv_codigo_terminal, 
                                            Pn_codigo_usuario, 
                                            sysdate,
                                            0,
                                            ln_canal,
                                            pv_tipo_solicitud);
      exception when others then
        Pv_Error:='Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;
 IF Pv_estado_tc <> 'D' THEN 
      begin
        insert into tc_estados_solicitud_tc values
          (Pn_codigo_empresa, Pn_codigo_socio, Pn_numero_solicitud, orden, 
           Pv_obs, Pn_codigo_usuario, sysdate,'SO');
      exception when others then
        Pv_Error:='Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;
END IF;    
      begin
        /*update socios set email=Pv_email 
        where codigo_socio=Pn_codigo_socio 
        and codigo_empresa=Pn_codigo_empresa;*/
        null;
      exception when others then
        Pv_Error:='Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;

  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion solicitud. '||sqlerrm;
    return;
  END P_SOLICITUD_TC;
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
                                        Pv_Error                        out varchar2)
  IS
  BEGIN
    INSERT INTO TC_INFO_FINANCIERA
      VALUES( Pn_Numero_Solicitud,Pn_Codigo_Empresa,
              Pn_Codigo_Socio,'S',
              Pn_Monto_Endeudamiento,Pn_Cuota_Paga,
              Pv_CodActNegocio,Pv_Tamano_Negocio,
              Pn_Codigo_Tipo_Negocio,Pn_Ingresos_Ventas_Contado,
              Pn_Recuperacion_Ctas_Cobrar,Pn_Compras_Costos_ventas,
              Pn_Mano_Obra_directa,Pn_Gastos_Empresa,
              Pn_Deuda_Financiera_Negocio,Pv_Tipo_Nivel);
                    
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:=(sqlerrm);
  END P_GRABA_INF_FINANCIERA_TC;

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_INGRESOS_TC ( Pn_Codigo_Empresa    in number,
                                  Pn_Numero_Solicitud  in number,
                                  Pn_Codigo_Socio      in number,
                                  Pv_Cue_Codigo        in varchar2,
                                  Pv_Cue_Descripcion   in varchar2,
                                  Pn_Valor             in number,
                                  Pv_Observacion       in varchar2)
  IS
  BEGIN
    INSERT INTO TC_INGRESOS_EGRESOS
    VALUES( Pn_Numero_Solicitud,Pn_Codigo_Empresa,
            Pn_Codigo_Socio,Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'I',
            Pv_Observacion);

    INSERT INTO SOCIOS_INGRESOS_EGRESOS_CRED
    VALUES( Pn_Codigo_Empresa,1,
            Pn_Codigo_Socio,Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'I',
            Pv_Observacion);

  END P_GRABA_INGRESOS_TC;
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_EGRESOS_TC (Pn_Codigo_Empresa    in number,
                                Pn_Numero_Solicitud  in number,
                                Pn_Codigo_Socio      in number,
                                Pv_Cue_Codigo        in varchar2,
                                Pv_Cue_Descripcion   in varchar2,
                                Pn_Valor             in number,
                                Pv_Observacion       in varchar2)
  IS
  BEGIN
    INSERT INTO TC_INGRESOS_EGRESOS
    VALUES( Pn_Numero_Solicitud,Pn_Codigo_Empresa,
            Pn_Codigo_Socio,Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'E',
            Pv_Observacion);

   INSERT INTO SOCIOS_INGRESOS_EGRESOS_CRED
    VALUES( Pn_Codigo_Empresa,1,
            Pn_Codigo_Socio,Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'E',
            Pv_Observacion);
  END P_GRABA_EGRESOS_TC;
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
                                Pv_Observacion       in varchar2)
  IS
  BEGIN
      INSERT INTO TC_ACTIVOS_PASIVOS
      VALUES(Pn_Numero_Solicitud,Pn_Codigo_Empresa,
      Pn_Codigo_Socio,Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'A',
      Pv_Observacion);

      INSERT INTO SOCIOS_ACTIVOS_PASIVOS_CREDITO
      VALUES(Pn_Codigo_Empresa,1,
      Pn_Codigo_Socio,Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'A',
      Pv_Observacion);

  END P_GRABA_ACTIVOS_TC;
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_PASIVOS_TC (Pn_Codigo_Empresa    in number,
                                Pn_Numero_Solicitud  in number,
                                Pn_Codigo_Socio      in number,
                                Pv_Cue_Codigo        in varchar2,
                                Pv_Cue_Descripcion   in varchar2,
                                Pn_Valor             in number,
                                Pv_Observacion       in varchar2)
  IS
  BEGIN
      INSERT INTO TC_ACTIVOS_PASIVOS
      VALUES(Pn_Numero_Solicitud,Pn_Codigo_Empresa,
      Pn_Codigo_Socio,Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'P',
      Pv_Observacion);

      INSERT INTO SOCIOS_ACTIVOS_PASIVOS_CREDITO
      VALUES(Pn_Codigo_Empresa,1,
      Pn_Codigo_Socio,Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'P',
      Pv_Observacion);

  END P_GRABA_PASIVOS_TC;


  --===================================================================
  --===================================================================
  PROCEDURE P_INF_FINAN_FLUJO_CAJA (Pn_Codigo_Empresa      in number,
                                    Pn_Codigo_Socio        in number,
                                    C_ING_EGR_TC_I       OUT ref_cursor,
                                    C_ING_EGR_TC_E       OUT ref_cursor,
                                    C_ACT_PAS_TC_A       OUT ref_cursor,
                                    C_ACT_PAS_TC_P       OUT ref_cursor)
  IS
  BEGIN
      OPEN C_ING_EGR_TC_I FOR
        select   CODIGO,DESCRIPCION,VALOR,OBSERVACION,TIPO
        from SOCIOS_INGRESOS_EGRESOS_CRED
        where codigo_socio=Pn_Codigo_Socio
        and codigo_moneda =1
        and tipo='I'
        and CODIGO_EMPRESA =Pn_Codigo_Empresa;

      OPEN C_ING_EGR_TC_E FOR
        select  CODIGO,DESCRIPCION,VALOR,OBSERVACION,TIPO
        from SOCIOS_INGRESOS_EGRESOS_CRED
        where codigo_socio=Pn_Codigo_Socio
        and codigo_moneda =1
        and tipo='E'
        and CODIGO_EMPRESA =Pn_Codigo_Empresa;

      OPEN C_ACT_PAS_TC_A FOR
        select distinct CUE_CODIGO,DESCRIPCION,VALOR,OBSERVACION,TIPO
        from socios_activos_pasivos_credito
        where codigo_socio=Pn_Codigo_Socio
        and codigo_moneda =1
        and tipo='A'
        and CODIGO_EMPRESA =Pn_Codigo_Empresa;

      OPEN C_ACT_PAS_TC_P FOR
        select distinct CUE_CODIGO,DESCRIPCION,VALOR,OBSERVACION,TIPO
        from socios_activos_pasivos_credito
        where codigo_socio=Pn_Codigo_Socio
        and codigo_moneda =1
        and tipo='P'
        and CODIGO_EMPRESA =Pn_Codigo_Empresa;

  END;

  --===================================================================
  --===================================================================
  PROCEDURE P_REC_INF_FINAN_FLUJO_CAJA (Pn_Codigo_Empresa      in number,
                                        Pn_Codigo_Socio        in number,
                                        Pn_numero_solicitud    in number,
                                        C_ING_EGR_TC_I       OUT ref_cursor,
                                        C_ING_EGR_TC_E       OUT ref_cursor,
                                        C_ACT_PAS_TC_A       OUT ref_cursor,
                                        C_ACT_PAS_TC_P       OUT ref_cursor)
  IS
  BEGIN
      OPEN C_ING_EGR_TC_I FOR
        select   CODIGO,DESCRIPCION,VALOR,OBSERVACION,TIPO
        from TC_INGRESOS_EGRESOS
        where codigo_socio=Pn_Codigo_Socio
        and numero_solicitud=Pn_numero_solicitud
        and tipo='I'
        and CODIGO_EMPRESA =Pn_Codigo_Empresa;

      OPEN C_ING_EGR_TC_E FOR
        select  CODIGO,DESCRIPCION,VALOR,OBSERVACION,TIPO
        from TC_INGRESOS_EGRESOS
        where codigo_socio=Pn_Codigo_Socio
        and numero_solicitud=Pn_numero_solicitud
        and tipo='E'
        and CODIGO_EMPRESA =Pn_Codigo_Empresa;

      OPEN C_ACT_PAS_TC_A FOR
        select distinct CUE_CODIGO,DESCRIPCION,VALOR,OBSERVACION,TIPO
        from TC_ACTIVOS_PASIVOS
        where codigo_socio=Pn_Codigo_Socio
        and numero_solicitud=Pn_numero_solicitud
        and tipo='A'
        and CODIGO_EMPRESA =Pn_Codigo_Empresa;

      OPEN C_ACT_PAS_TC_P FOR
        select distinct CUE_CODIGO,DESCRIPCION,VALOR,OBSERVACION,TIPO
        from TC_ACTIVOS_PASIVOS
        where codigo_socio=Pn_Codigo_Socio
        and numero_solicitud=Pn_numero_solicitud
        and tipo='P'
        and CODIGO_EMPRESA =Pn_Codigo_Empresa;

  END P_REC_INF_FINAN_FLUJO_CAJA;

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

                                C_DIRECCION_ENTREGA  out ref_cursor)

  is

    ln_vinculado            number:=0;

    lv_mensaje              varchar2(500):=null;

    lv_estado_cred          varchar2(1):=null;

    ln_codigo_canal         number:=0;

    lv_descripcion_canal    varchar2(30):=null;

    ln_numero_solicitud     number:=0;

    lv_obs_negado           varchar2(500):=null;

    ln_codigo_usuario       number:=0;

    lv_tipo_solicitud       varchar2(1):=NULL;

    ln_anterior            number:=0;

  BEGIN

    select count(*)

    into ln_vinculado

    from CONF_USUARIOS_VINCULA_RIESGOS

    where codigo_socio = Pn_Codigo_socio;

   

    if ln_vinculado <= 0 then

      /*SELECT count(*)

      into ln_vinculado

      FROM  CRED_FAMILIA_EMPLEADOS cf,

      SOCIOS_PARENTESCO b,

      Conf_Usuarios_Vincula_Riesgos c

      where cf.codigo_parentesco=b.codigo_parentesco

      and cf.ced_familiar_empl = (select mcli_numero_id from socios where codigo_socio = Pn_Codigo_socio)

      and c.mcli_numero_id = cf.cedula_empleado

      and cf.estado = 'N';*/
      SELECT count(*)
      INTO  ln_vinculado
      FROM  cred_familia_empleados cf
            inner join VIMACOOP.sifv_parentescos b on b.codigo_parentesco = cf.codigo_parentesco
            inner join conf_usuarios_vincula_riesgos c on c.mcli_numero_id = cf.cedula_empleado
      WHERE cf.ced_familiar_empl = (select p.numero_identificacion
                                    from VIMACOOP.pers_personas p
                                         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                         inner join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                    where p.codigo_persona = Pn_Codigo_socio )
      AND cf.estado = 'N';      

    end if;

   

    begin

      select numero_solicitud,estado_cred, codigo_canal, tipo_solicitud

      into ln_numero_solicitud,lv_estado_cred, ln_codigo_canal, lv_tipo_solicitud

      from tc_solicitud_tc

      where codigo_socio = pn_codigo_socio

      and numero_solicitud = (select max(numero_solicitud)

      from tc_solicitud_tc

      where codigo_socio = pn_codigo_socio);

    exception when others then

      lv_estado_cred:='';

    end;

   

    if lv_estado_cred = 'N' then

      select descripcion_canal

      into lv_descripcion_canal 

      from conf_canal

      where codigo_canal =ln_codigo_canal;

     

      begin

        select observaciones, codigo_usuario_modifica 

        into lv_obs_negado, ln_codigo_usuario

        from tc_estados_solicitud_tc

        where numero_solicitud = ln_numero_solicitud

        and estado_cred = 'N'

        and rownum = 1;

      exception when others then

        lv_obs_negado:='SIN OBSERVACIONES'; 

        ln_codigo_usuario:=3;

      end;

      lv_mensaje:='Solicitud de tarjeta numero '|| ln_numero_solicitud ||' tramitada mediante ' || lv_descripcion_canal || ' ' ||

                  'la cual fue NEGADO por, ' || lv_obs_negado || ' revisado por el usuario ' || f_nombre_usuario(ln_codigo_usuario);

    end if;

   

   SELECT COUNT(*) INTO ln_anterior

   FROM coopcrea.TC_SOLICITUD_MODELO sm 

   WHERE TSOLM_CODIGO_SOCIO = pn_codigo_socio;

   

   IF ln_anterior = 0 AND lv_tipo_solicitud = 'V'  then 

    OPEN C_DATOS_SOCIO FOR

      /*SELECT trim(EMAIL) EMAIL,232027 BIN,

     (MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL) NOMBRES,

     mcli_numero_id,

     (case when ln_vinculado > 0 then 'S' else 'N' end) es_vinculado,

    \*(select case when count(*) = 0 then 'N' else 'S' end

      from CONF_USUARIOS_VINCULA_RIESGOS

      where codigo_socio=a.codigo_socio) es_vinculado,*\

      b.segmentacion segmentacion_modelo, b.scoredeudor score_equifax, b.tipodeproducto tipo_producto,

      b.cupoaprobado cupo_asignado,

      MCLI_APELLIDO_PAT,

      MCLI_APELLIDO_MAT,

      (select F_SEPARA_NOMBRES((select s.mcli_nombres from socios s where codigo_socio = Pn_Codigo_socio),1) from dual) primer_nombre,

      (select F_SEPARA_NOMBRES((select s.mcli_nombres from socios s where codigo_socio = Pn_Codigo_socio),2) from dual) segundo_nombre,

      lv_mensaje mensaje_informativo,

      ds.mcli_lat, ds.mcli_long, ds.mcli_calle_prin, ds.mcli_calle_secu, ds.mcli_numerocasa,

      TRIM(MCLI_NOMBRES) solo_nombres --Agregado por Adrian Carchipulla

      FROM SOCIOS a,EQ360_RESULTADO_SEGMENTACION b, SOCIOS_DIRECCIONES ds

      WHERE A.MCLI_NUMERO_ID = B.NUMERO_ID_CONSULTADA

      AND a.CODIGO_SOCIO=Pn_Codigo_socio

      AND a.CODIGO_EMPRESA=Pn_codigoEmpresa

      AND ds.codigo_socio = a.codigo_socio

      AND ds.codigo_empresa =Pn_codigoEmpresa

      order by b.id_codigo_consulta desc;*/
      SELECT 
            ( select correo_electronico from VIMACOOP.pers_correos_electronicos
              where codigo_persona = pn.codigo_persona
              and   principal      = 1
              and   estado         = 1
            ) as email,
            
              232027 as BIN,
              case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
              else pnn.razon_social 
              end as nombres, 
              
              p.numero_identificacion as mcli_numero_id,
            ( case when ln_vinculado > 0 then 'S' 
              else 'N' end
            ) as es_vinculado,
            
              b.segmentacion      as segmentacion_modelo, 
              b.scoredeudor       as score_equifax, 
              b.tipodeproducto    as tipo_producto,
              b.cupoaprobado      as cupo_asignado,
              pn.apellido_paterno as mcli_apellido_pat,
              pn.apellido_materno as mcli_apellido_mat,
              
            ( select nvl(F_SEPARA_NOMBRES(pn.nombres,1),'no existe') from dual)  as primer_nombre,
            ( select nvl(F_SEPARA_NOMBRES(pn.nombres,2),'no existe') from dual)  as segundo_nombre,
              
              lv_mensaje as mensaje_informativo,
              
            ( select latitud
              from VIMACOOP.Pers_Direcciones
              where codigo_persona = p.codigo_persona
              and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones
                                      where codigo_persona = p.codigo_persona)
              and rownum=1
            ) as mcli_lat,
            
            ( select longitud
              from VIMACOOP.Pers_Direcciones
              where codigo_persona = p.codigo_persona
              and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones
                                      where codigo_persona = p.codigo_persona)
              and rownum=1
            ) as mcli_long,

            ( select es_marginal
              from VIMACOOP.Pers_Direcciones
              where codigo_persona = p.codigo_persona
              and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones
                                      where codigo_persona = p.codigo_persona)
              and rownum=1
            ) as marginal_dir,

            ( select d.calle_principal
              from VIMACOOP.PERS_DIRECCIONES d
              where codigo_persona = p.codigo_persona
              and numero_registro = (select max(numero_registro) from VIMACOOP.PERS_DIRECCIONES
                                                       where codigo_persona =p.codigo_persona ) and rownum=1
            ) as mcli_calle_prin,

            ( select d.calle_secundaria
              from VIMACOOP.PERS_DIRECCIONES d
              where codigo_persona = p.codigo_persona
              and numero_registro = (select max(numero_registro) from VIMACOOP.PERS_DIRECCIONES
                                     where codigo_persona =p.codigo_persona) and rownum=1
            ) as mcli_calle_secu,

            ( select d.numero_casa
              from VIMACOOP.PERS_DIRECCIONES d
              where codigo_persona = p.codigo_persona
              and numero_registro = (select max(numero_registro) from VIMACOOP.PERS_DIRECCIONES
                                     where codigo_persona =p.codigo_persona) and rownum=1
            ) as mcli_numerocasa,
              
              TRIM(pn.nombres) as solo_nombres
              
      FROM VIMACOOP.pers_personas p
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
           left  join eq360_resultado_segmentacion b on p.numero_identificacion = b.numero_id_consultada
      WHERE p.codigo_persona  = pn_codigo_socio
      ORDER BY b.id_codigo_consulta desc;      

   ELSE

    OPEN C_DATOS_SOCIO FOR
     /*SELECT

   TRIM(email)            email,

   232027                 bin,

   ( mcli_apellido_pat

     || ' '

     || mcli_apellido_mat

     || ' '

     || mcli_nombres

     || ' '

     || mcli_razon_social ) nombres,

   mcli_numero_id,

   (case when ln_vinculado > 0 then 'S' else 'N' end) es_vinculado,

   \*(select case when count(*) = 0 then 'N' else 'S' end

     from CONF_USUARIOS_VINCULA_RIESGOS

     where codigo_socio=a.codigo_socio) es_vinculado,*\

   mcli_apellido_pat,

   mcli_apellido_mat,

   (

       SELECT

           f_separa_nombres((

               SELECT

                   s.mcli_nombres

               FROM

                   socios s

               WHERE

                   codigo_socio = pn_codigo_socio

           ), 1)

       FROM

           dual

   )                      primer_nombre,

   (

       SELECT

           f_separa_nombres((

               SELECT

                   s.mcli_nombres

               FROM

                   socios s

               WHERE

                   codigo_socio = pn_codigo_socio

           ), 2)

       FROM

           dual

   )                      segundo_nombre,

   lv_mensaje mensaje_informativo,

   ds.mcli_lat,

   ds.mcli_long,

   ds.mcli_calle_prin,

   ds.mcli_calle_secu,

   ds.mcli_numerocasa,

   TRIM(mcli_nombres)     solo_nombres, --Agregado por Adrian Carchipulla

   rm.score               score_modelo,

   decode(rm.rating_code, 0, 'RECHAZADO', 1, 'ANALISTA',

          2, 'A', 3, 'AA', 4,

          'AAA', 5, 'ANALISTA SIN INFORMACION')          segmentacion_modelo,

   'TARJETA STANDARD'     tipo_producto,

   sc.s410_score          score_equifax,

   rm.cupo_asignado,

   a.codigo_sucursal sucursal_socio

FROM

        socios a

   INNER JOIN socios_direcciones                        ds ON ds.codigo_socio = a.codigo_socio

                                       AND ds.codigo_empresa = pn_codigoempresa

   INNER JOIN coopcrea.tc_resultado_modelo              rm ON rm.codigo_socio = a.codigo_socio

                                                 AND rm.codigo_empresa = a.codigo_empresa

                                                 AND rm.fecha_registro = (

       SELECT

           MAX(fecha_registro)

       FROM

           coopcrea.tc_resultado_modelo

       WHERE

               codigo_socio = a.codigo_socio

           AND codigo_empresa = a.codigo_empresa

   )

   INNER JOIN datacred.datamodel_cab_consulta           cab ON cab.ccon_codigosocio = a.codigo_socio

                                                     AND cab.ccon_codigoempresa = a.codigo_empresa

   INNER JOIN datacred.datamodel_cab_consulta_trama_xml det ON det.txml_id_consulta = cab.ccon_id_consulta

   INNER JOIN datacred.datamodel_trama_xml_score_v4_v10 sc ON sc.s410_id_tramaxml = det.txml_id_tramaxml

                                                              AND sc.s410_numero_identificacion = cab.ccon_numero_identificacion

WHERE

       a.codigo_socio = pn_codigo_socio

   AND a.codigo_empresa = pn_codigoempresa

   AND cab.ccon_codigo_equifax = (

       SELECT

           MAX(ccon_codigo_equifax)

       FROM

           datacred.datamodel_cab_consulta

       WHERE

               ccon_numero_identificacion = cab.ccon_numero_identificacion

           AND ccon_codigosocio = cab.ccon_codigosocio

   )

   AND cab.ccon_codigosocio = pn_codigo_socio

   AND cab.ccon_codigoempresa = pn_codigoempresa

   AND det.txml_metodo = 'ObtenerReporte360';*/
    SELECT
           ( select correo_electronico from VIMACOOP.pers_correos_electronicos
             where codigo_persona    = p.codigo_persona
             and   principal      = 1
             and   estado         = 1 
           ) as email,

             232027    as bin,
           ( pn.apellido_paterno||' '||
             pn.apellido_materno||' '||
             pn.nombres|| ' '|| pnn.razon_social 
           ) as nombres,
               
             p.numero_identificacion as mcli_numero_id,
                 
           ( case when 2 > 0 then 'S' else 'N' end) es_vinculado,

             pn.apellido_paterno as mcli_apellido_pat,
             pn.apellido_materno as mcli_apellido_mat,
               
           ( select f_separa_nombres((pn.nombres), 1)
             from dual
           ) as primer_nombre,
               
           ( select f_separa_nombres((pn.nombres), 2)
             from dual
           ) as segundo_nombre,
               
           lv_mensaje           as mensaje_informativo,
           pd.latitud           as mcli_lat,
           pd.longitud          as mcli_long,
           pd.calle_principal   as mcli_calle_prin,
           pd.calle_secundaria  as mcli_calle_secu,
           pd.numero_casa       as mcli_numerocasa,
               
           trim(pn.nombres)     as solo_nombres, --agregado por adrian carchipulla
           rm.score             as score_modelo,
           decode(rm.rating_code, 0, 'RECHAZADO', 1, 'ANALISTA', 2, 'A', 3, 'AA', 4,'AAA', 5, 'ANALISTA SIN INFORMACION') as segmentacion_modelo,
           'TARJETA STANDARD'   as tipo_producto,
           sc.s410_score        as score_equifax,
           rm.cupo_asignado,
          ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)      as sucursal_socio

    FROM VIMACOOP.pers_personas p
         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
         inner join VIMACOOP.pers_direcciones pd on pd.codigo_persona = p.codigo_persona
                    and pd.numero_registro  = ( select max(numero_registro) from VIMACOOP.pers_direcciones
                                                where  codigo_persona = p.codigo_persona )       
         inner join coopcrea.tc_resultado_modelo rm on rm.codigo_socio = p.codigo_persona 
                    and rm.fecha_registro = ( select max(fecha_registro) from coopcrea.tc_resultado_modelo
                                              where  codigo_socio = p.codigo_persona )
         inner join datacred.datamodel_cab_consulta cab on cab.ccon_codigosocio = p.codigo_persona
         inner join datacred.datamodel_cab_consulta_trama_xml det on det.txml_id_consulta = cab.ccon_id_consulta
         inner join datacred.datamodel_trama_xml_score_v4_v10 sc on sc.s410_id_tramaxml = det.txml_id_tramaxml
                    and sc.s410_numero_identificacion = cab.ccon_numero_identificacion

    WHERE p.codigo_persona        = pn_codigo_socio
    AND   cab.ccon_codigo_equifax = ( select max(ccon_codigo_equifax)
                                      from datacred.datamodel_cab_consulta
                                      where ccon_numero_identificacion = cab.ccon_numero_identificacion
                                      and ccon_codigosocio             = cab.ccon_codigosocio )
    AND cab.ccon_codigosocio   = pn_codigo_socio
    AND cab.ccon_codigoempresa = pn_codigoempresa
    AND det.txml_metodo        = 'ObtenerReporte360';
    
   END IF;

   

    /*PK_SOLICITUD_CREDITO.P_CUENTAS_SOCIO(Pn_Codigo_Socio,

                                         Pn_CodigoEmpresa,

                                         c_cuentas);*/

    OPEN c_cuentas FOR

      select

      P.CODIGO_PRODUCTO,

      P.DESCRIPCION,

      C.CUEN_NUMERO_CUENTA,

      C.CUEN_SALDO_TOTAL,

      C.CUEN_SALDO_DISP,0 CK_CALCULA_SP,0 VALOR_SALDO_PROMEDIO,0 ORDEN_PIGNORA,0 VALOR_PIGNORA,0 ACREDITA

      from CAPTA_CUENTAS_SOCIOS C,

      CONF_PRODUCTOS P

      where C.codigo_socio= Pn_Codigo_Socio

      AND (cod_menor_edad = 0 or cod_menor_edad is null)

      and C.codigo_empresa= Pn_codigoEmpresa

      and c.codigo_estado = 1

      and C.CODIGO_ACT_FINANCIERA=1

      and C.CODIGO_PRODUCTO=P.CODIGO_PRODUCTO

      and C.CODIGO_MONEDA=P.CODIGO_MONEDA

      and C.CODIGO_ACT_FINANCIERA=P.CODIGO_ACT_FINANCIERA

      and C.CODIGO_EMPRESA=P.CODIGO_EMPRESA   

      and p.codigo_producto in 

      (  

      SELECT CODIGO_PRODUCTO 

      FROM CRED_PRODUCTOS_CAPTA_SOLICRE 

      WHERE CODIGO_ACT_FINANCIERA=1

      AND CODIGO_MONEDA=1 

      AND CODIGO_EMPRESA=Pn_codigoEmpresa 

      )

      ORDER BY C.CODIGO_PRODUCTO,C.CUEN_NUMERO_CUENTA;

     

    PK_TARJETAS_CREDITO.P_INF_FINAN_FLUJO_CAJA (Pn_codigoEmpresa,

                                                Pn_Codigo_Socio,

                                                C_ING_EGR_TC_I,

                                                C_ING_EGR_TC_E,

                                                C_ACT_PAS_TC_A,

                                                C_ACT_PAS_TC_P);



      OPEN C_DIRECCION_ENTREGA FOR--Mod. 18/01/2022 A.C. Se agrega Domicilio y Agencia.  

       /* SELECT 'TRABAJO' LUGAR_ENTREGA, direccion, '0' codigo FROM socios_trabajo_principal t

		WHERE CODIGO_SOCIO=Pn_Codigo_socio
		
		AND FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) FROM socios_trabajo_principal where codigo_socio=t.codigo_socio)
		
		AND CODIGO_EMPRESA=Pn_codigoEmpresa
		
		union all
		
		SELECT 'DOMICILIO' lugar_entrega, mcli_calle_prin||' '||mcli_numerocasa||' '||mcli_calle_secu direccion , mcli_lugar_dir codigo FROM SOCIOS_DIRECCIONES D
		
		WHERE CODIGO_SOCIO=Pn_Codigo_socio
		
		AND FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) FROM SOCIOS_DIRECCIONES where codigo_socio=d.codigo_socio)
		
		AND CODIGO_EMPRESA=Pn_codigoEmpresa
		
		union all
		
		SELECT 'AGENCIA' lugar_entrega, 'Domicilio Agencia', '0' codigo FROM dual;*/

        SELECT 'TRABAJO' as lugar_entrega, 
               nvl(calle_principal,'S/D')||' '||NVL(numero,'S/N')||' '||NVL(calle_secundaria,'S/D') as direccion,
               '0' as codigo
        FROM VIMACOOP.pers_fuentes_ingreso t
        WHERE codigo_persona = pn_codigo_socio
        AND numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                 where codigo_persona = pn_codigo_socio) and principal=1 and rownum = 1
        UNION ALL
        
        SELECT 'DOMICILIO' as lugar_entrega, 
               d.calle_principal|| ' ' ||d.numero_casa|| ' ' ||d.calle_secundaria as direccion,
               codigo_pais||codigo_provincia||codigo_ciudad||codigo_parroquia as codigo
        FROM VIMACOOP.pers_direcciones d
        WHERE codigo_persona = pn_codigo_socio
        AND numero_registro  = (select max(numero_registro) from VIMACOOP.pers_direcciones
                                where codigo_persona = pn_codigo_socio ) and rownum=1
        UNION ALL
        
        SELECT 'AGENCIA' as lugar_entrega, 'Domicilio Agencia', '0' as codigo from dual;

END P_DATOS_SOCIO_SOLI; 
 

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_INFTEC_5C ( Pn_Codigo_Empresa     in number,
                                Pn_Codigo_Socio       in number,
                                Pn_Numero_Solicitud   in number,
                                Pv_CODIGO_5C          in varchar2,
                                PV_OBSERVACIONES      in varchar2,
                                Pv_CodigoError        out varchar2)
  IS
  BEGIN
    delete from TC_ANALISIS_5C 
    where codigo_socio=Pn_Codigo_Socio 
    and CODIGO_CINCO_CS=Pv_CODIGO_5C 
    and numero_solicitud=Pn_Numero_Solicitud;
    
    INSERT INTO TC_ANALISIS_5C 
    VALUES(Pn_Codigo_Socio,
           Pv_CODIGO_5C,
           PV_OBSERVACIONES,
           Pn_Codigo_Empresa,
           Pn_Numero_Solicitud
           );      
    
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_GRABA_INFTEC_5C;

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
                                          Pv_CodigoError            out varchar2)
  IS
    ln_existe_socio     number:=0;  
  BEGIN
    delete from TC_CALIFICACION_EQUIFAX 
    where codigo_socio=Pn_Codigo_Socio 
    and numero_solicitud=Pn_Numero_Solicitud
    and codigo_empresa=Pn_Codigo_Empresa;

    insert into tc_calificacion_equifax
    values(Pn_numero_solicitud, 
           Pn_codigo_empresa, 
           Pn_codigo_socio, 
           Pv_resultado_evaluacion, 
           Pv_modelo, 
           Pv_segmentacion, 
           Pv_ingresos, 
           Pv_resta_gasto_financiero, 
           Pv_capacidad_pago, 
           Pv_modelo_tarjeta, 
           Pv_cupo_sugerido, 
           Pn_score_deudor
           );
    
    UPDATE TC_SOLICITUD_TC 
    set Observacion=PV_OBS_GENERAL, 
        estado_cred='R'--T
    WHERE numero_solicitud=Pn_Numero_Solicitud
    and codigo_socio=Pn_Codigo_Socio
    and estado_cred='P'
    and codigo_empresa=Pn_Codigo_Empresa;

    begin
      insert into tc_estados_solicitud_tc 
      values(Pn_codigo_empresa, 
             Pn_codigo_socio, 
             Pn_numero_solicitud, 
             'R',--'T', 
             PV_OBS_GENERAL, 
             Pn_codigo_usuario, 
             sysdate,
             'SO'
             );
    exception when others then
      Pv_CodigoError:='Error al guardar la informacion solicitud. '||sqlerrm;
      return;
    end;
    
    begin
      select count(*)
      into ln_existe_socio
      from TC_SOLICITUD_MASIVO_TC
      where codigo_socio = pn_codigo_socio
      and numero_carga = 1;
    exception when others then
      Pv_CodigoError:='Error verificar socio: ' || sqlerrm;
      return;
    end;
      
    begin
      if ln_existe_socio = 1 then
        UPDATE TC_SOLICITUD_MASIVO_TC 
        SET estado = 'T',
            numero_solicitud = Pn_Numero_Solicitud
        where codigo_socio = pn_codigo_socio
        and numero_carga = 1;
      end if;
    exception when others then
      null;
    end; 
    
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_GRABA_CALIFICACION_EQUIFAX;

  --===================================================================
  --===================================================================
    PROCEDURE P_RECUPERA_SOLICITUD (Pn_Codigo_Empresa     in number,
                                  Pn_Codigo_Socio       in number,
                                  Pn_Numero_Solicitud   in number,
                                  C_DATOS_SOCIO        out ref_cursor,
                                  C_CUENTAS             out ref_cursor,
                                  C_ING_EGR_TC_I        out ref_cursor,
                                  C_ING_EGR_TC_E        out ref_cursor,
                                  C_ACT_PAS_TC_A        out ref_cursor,
                                  C_ACT_PAS_TC_P        out ref_cursor,
                                  C_DIRECCION_ENTREGA   out ref_cursor,
                                  C_INFTEC_5C           out ref_cursor,
                                  C_CALIFICA_EQUIFAX    out ref_cursor,
                                  C_GARANTE             out ref_cursor,
                                  C_REF_PERSONALES      out ref_cursor
                                  )
  IS
  ln_codigo_sucursal_socio NUMBER :=0;
  lv_lugar_direccion varchar2(100):='';
 
  BEGIN
        --Se saca el codigo de sucursal donde se crea la cta, si el lugar de entrega es DOMICILIO o TRABAJO
        BEGIN
              select upper(lugar_direccion) INTO lv_lugar_direccion
              from tc_solicitud_tc
              where numero_solicitud=Pn_Numero_Solicitud and codigo_socio=Pn_Codigo_Socio;
              exception when no_data_found then
              lv_lugar_direccion:=null;
        END;
 
       /*IF lv_lugar_direccion IS NOT NULL THEN
             IF trim(lv_lugar_direccion) IN ('DOMICILIO','TRABAJO') THEN
                  select codigo_sucursal INTO ln_codigo_sucursal_socio
                  from socios
                  where codigo_socio = Pn_Codigo_Socio
                and codigo_empresa = Pn_Codigo_Empresa;
             ELSE
                  select s.codigo_sucursal INTO ln_codigo_sucursal_socio
                  from tc_solicitud_tc ts
                  inner join sifv_sucursales s on
                  trim(s.descripcion)=trim(ts.direccion)
                  and rownum=1
                  where ts.numero_solicitud=Pn_Numero_Solicitud
                  and codigo_socio=Pn_Codigo_Socio;
             END IF;
        END IF;*/
       
        IF lv_lugar_direccion IS NOT NULL THEN
             IF trim(lv_lugar_direccion) IN ('DOMICILIO','TRABAJO') THEN --
                 /*select codigo_sucursal INTO ln_codigo_sucursal_socio
                 from socios
                 where codigo_socio = Pn_Codigo_Socio
                 and codigo_empresa = Pn_Codigo_Empresa;*/
             
                 --Se obtiene el codigo sucursal del Usuario Ejecutivo para obtener el Jefe de Agencia
                 select  b.codigo_sucursal INTO ln_codigo_sucursal_socio
                         from TC_SOLICITUD_TC a
                         inner join coopcrea.sifv_usuarios_sistema b on
                         b.codigo_usuario = a.codigo_usuario_ejecutivo
                         where a.numero_solicitud = Pn_Numero_Solicitud
                         AND a.codigo_empresa = Pn_Codigo_Empresa;
                        
                 ---Si el codigo sucursal es Administracion General = 0
                  IF ln_codigo_sucursal_socio = 0 THEN
                        select  b.codigo_sucursal INTO ln_codigo_sucursal_socio
                         from TC_SOLICITUD_TC a
                         inner join coopcrea.SIFV_USUARIOS_ROLES b on
                         b.codigo_usuario = a.codigo_usuario_ejecutivo
                         where a.numero_solicitud = Pn_Numero_Solicitud
                         AND b.CODIGO_SUCURSAL <> 0
                         AND a.codigo_empresa = Pn_Codigo_Empresa;
                  END IF;
             ELSE
                  select s.codigo_sucursal INTO ln_codigo_sucursal_socio
                  from tc_solicitud_tc ts
                  inner join sifv_sucursales s on
                  trim(s.descripcion)=trim(ts.direccion)
                  and rownum=1
                  where ts.numero_solicitud=Pn_Numero_Solicitud
                  and codigo_socio=Pn_Codigo_Socio;
                  /*SELECT ag.codigo_agencia 
                  INTO ln_codigo_sucursal_socio
                  FROM tc_solicitud_tc ts
                       inner join VIMACOOP.Sifv_Agencias ag on trim(ag.nombre_agencia)= trim(ts.direccion)
                                                            and rownum=1
                  WHERE ts.numero_solicitud = Pn_Numero_Solicitud
                  AND codigo_socio          = Pn_Codigo_Socio; */                 
             END IF;
        END IF;
 
    OPEN C_DATOS_SOCIO FOR    
      /*select tc.*,
             decode(TC.Tipo_Pago,1,'Pago Minimo',2,'Saldo a Pagar') tipo_pago_descripcion,
             decode(TC.Tipo_Cobro,'E','Pago en efectivo','D','Debito automatico de la cuenta') tipo_cobro_descripcion,
             (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL
              from socios
              where codigo_socio=TC.CODIGO_SOCIO) NOMBRES,
             (select mcli_numero_id
              from socios
              where codigo_socio=TC.CODIGO_SOCIO) mcli_numero_id,
              tc.codigo_usuario_ejecutivo,
              (select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=TC.codigo_usuario_ejecutivo) nombre_usuario_ejecutivo,
              0 calificacion_CRT, 0 Num_cred_Otorgados, 0 Prom_Atrasos_crea, 0 Cuota_mayor_Mora,
              observacion,
              cc.descripcion_canal AS canal,  --PARA MOSTRAR EL NOMBRE DEL CANAL
              (select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = tc.numero_solicitud
                and estado_cred = 'E'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud = tc.numero_solicitud)
                and rownum = 1) fecha_entrega,
               
                (select observaciones from tc_estados_solicitud_tc
                where codigo_socio = tc.codigo_socio
                and numero_solicitud = tc.numero_solicitud
                and estado_cred = tc.estado_cred
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                                     where codigo_socio = tc.codigo_socio
                                     and numero_solicitud = tc.numero_solicitud
                                     and estado_cred = tc.estado_cred)
                                     and rownum=1) observaciones_solicitud,
               \*(select codigo_sucursal
                from sifv_sucursales
                where trim(descripcion)=trim(TC.direccion)
                and rownum=1) as codigo_suc_direcc,*\
                ln_codigo_sucursal_socio AS codigo_suc_direcc,                
               (select count(*)
                from tc_solicitud_masivo_tc
                where numero_solicitud = tc.numero_solicitud) as carga_masiva,
                ds.mcli_lat, ds.mcli_long, ds.mcli_calle_prin, ds.mcli_calle_secu, ds.mcli_numerocasa
               
      from TC_SOLICITUD_TC tc
      INNER JOIN conf_canal cc ON
      cc.codigo_canal = tc.codigo_canal
      INNER JOIN COOPCREA.SOCIOS_DIRECCIONES ds on
      ds.codigo_socio = tc.codigo_socio
      and ds.codigo_empresa = Pn_codigo_empresa
      where tc.numero_solicitud = Pn_Numero_Solicitud
      and tc.codigo_socio=Pn_Codigo_Socio
      and tc.codigo_empresa=Pn_codigo_empresa;*/
      
      SELECT tc.*, 
             decode(tc.tipo_pago,1,'Pago Minimo',2,'Saldo a Pagar') as tipo_pago_descripcion,
             decode(tc.tipo_cobro,'E','Pago en efectivo','D','Debito automatico de la cuenta') as tipo_cobro_descripcion,
             case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
             else pnn.razon_social end nombres, 
             p.numero_identificacion as mcli_numero_id,
           
           ( select usu_apellidos||' '||usu_nombres 
             from sifv_usuarios_sistema 
             where codigo_usuario = tc.codigo_usuario_ejecutivo ) as nombre_usuario_ejecutivo,
             0 as calificacion_crt, 
             0 as num_cred_otorgados, 
             0 as prom_atrasos_crea, 
             0 as cuota_mayor_mora,
             observacion,
             cc.descripcion_canal as canal,  --para mostrar el nombre del canal
           
           ( select fecha_sistema from tc_estados_solicitud_tc
             where numero_solicitud = tc.numero_solicitud
             and estado_cred = 'E'
             and fecha_sistema = ( select max(fecha_sistema) 
                                   from tc_estados_solicitud_tc
                                   where numero_solicitud = tc.numero_solicitud )
             and rownum = 1
           ) as fecha_entrega,
                  
           ( select observaciones from tc_estados_solicitud_tc
             where codigo_socio   = tc.codigo_socio
             and numero_solicitud = tc.numero_solicitud
             and estado_cred      = tc.estado_cred
             and fecha_sistema    = ( select max(fecha_sistema) from tc_estados_solicitud_tc
                                      where codigo_socio   = tc.codigo_socio
                                      and numero_solicitud = tc.numero_solicitud
                                      and estado_cred      = tc.estado_cred)
                                      and rownum=1 
           ) as observaciones_solicitud,
           
           /*( select codigo_sucursal
             from sifv_sucursales
             where trim(descripcion) = trim(TC.direccion)
             and   rownum            = 1
           ) as codigo_suc_direcc,*/
             
           ( select count(*)
             from tc_solicitud_masivo_tc
             where numero_solicitud = tc.numero_solicitud 
           ) as carga_masiva,

           ( select latitud
             from VIMACOOP.Pers_Direcciones
             where codigo_persona = p.codigo_persona
             and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones
                                     where codigo_persona = p.codigo_persona)
             and rownum=1
           ) as mcli_lat,
             
           ( select longitud
             from VIMACOOP.Pers_Direcciones
             where codigo_persona = p.codigo_persona
             and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones
                                     where codigo_persona = p.codigo_persona)
             and rownum=1) as mcli_long,

           ( select es_marginal
             from VIMACOOP.Pers_Direcciones
             where codigo_persona = p.codigo_persona
             and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Direcciones
                                     where codigo_persona = p.codigo_persona)
             and rownum=1) marginal_dir,

           ( select d.calle_principal
             from VIMACOOP.PERS_DIRECCIONES d
             where codigo_persona = p.codigo_persona
             and numero_registro = (select max(numero_registro) from VIMACOOP.PERS_DIRECCIONES
                                    where codigo_persona =p.codigo_persona ) and rownum=1
           ) as mcli_calle_prin,

           ( select d.calle_secundaria
             from VIMACOOP.PERS_DIRECCIONES d
             where codigo_persona = p.codigo_persona
             and numero_registro = (select max(numero_registro) from VIMACOOP.PERS_DIRECCIONES
                                    where codigo_persona =p.codigo_persona) and rownum=1
           ) as mcli_calle_secu,

           ( select d.numero_casa
             from VIMACOOP.PERS_DIRECCIONES d
             where codigo_persona = p.codigo_persona
             and numero_registro = (select max(numero_registro) from VIMACOOP.PERS_DIRECCIONES
                                    where codigo_persona =p.codigo_persona) and rownum=1
           ) as mcli_numerocasa,
           ln_codigo_sucursal_socio AS codigo_suc_direcc,
           
           (select cupo_solicitado 
           from TC_AMPLIACION_CUPO
           where numero_solicitud = tc.numero_solicitud
           and numero_ampliacion = (select max(numero_ampliacion) 
                                    from TC_AMPLIACION_CUPO
                                    where numero_solicitud = tc.numero_solicitud)) cupo_soli_actual,
           
           tc.nombre_plastico                         
                         
      FROM tc_solicitud_tc tc
           inner join conf_canal cc on cc.codigo_canal = tc.codigo_canal
           inner join VIMACOOP.pers_personas p on tc.codigo_socio = p.codigo_persona
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = tc.codigo_socio
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = tc.codigo_socio
      WHERE tc.numero_solicitud = pn_numero_solicitud
      AND tc.codigo_socio       = pn_codigo_socio
      AND tc.codigo_empresa     = pn_codigo_empresa;      


    OPEN C_CUENTAS FOR    
      select cuen_numero_cuenta, 1 codigo_producto,'ahorro a la vista' descripcion, 0 cuen_saldo_total,0 cuen_saldo_disp, 0 valor_saldo_promedio, 1 orden_pignora,0 valor_pignora, 1 acredita
      from TC_SOLICITUD_TC
      where numero_solicitud = Pn_Numero_Solicitud
      and codigo_socio=Pn_Codigo_Socio
      and codigo_empresa=Pn_codigo_empresa;
       
    OPEN C_DIRECCION_ENTREGA FOR
      select lugar_direccion lugar_entrega,direccion
      from TC_SOLICITUD_TC
      where numero_solicitud = Pn_Numero_Solicitud
      and codigo_socio=Pn_Codigo_Socio
      and codigo_empresa=Pn_codigo_empresa;

    PK_TARJETAS_CREDITO.P_REC_INF_FINAN_FLUJO_CAJA (Pn_Codigo_Empresa,
                                                    Pn_Codigo_Socio,
                                                    Pn_Numero_Solicitud,
                                                    C_ING_EGR_TC_I,
                                                    C_ING_EGR_TC_E,
                                                    C_ACT_PAS_TC_A,
                                                    C_ACT_PAS_TC_P);


    OPEN C_INFTEC_5C FOR
      select *
      from TC_ANALISIS_5C
      where numero_solicitud = Pn_Numero_Solicitud
      and codigo_socio=Pn_Codigo_Socio
      and codigo_empresa=Pn_codigo_empresa;

    OPEN C_CALIFICA_EQUIFAX FOR
      select *
      from TC_CALIFICACION_EQUIFAX
      where numero_solicitud = Pn_Numero_Solicitud
      and codigo_socio=Pn_Codigo_Socio
      and codigo_empresa=Pn_codigo_empresa;

   
    OPEN C_GARANTE FOR
      select tg.codigo_socio_gar,
       f_nombre_socio(tg.codigo_socio_gar) nombre_garante
       from TC_GARANTES tg
       where numero_solicitud = Pn_Numero_Solicitud;
    
    OPEN C_REF_PERSONALES FOR
      select rp.numero_solicitud,
             rp.nombres,
             rp.identificacion,
             rp.direccion,
             rp.telefono,
             rp.codigo_parentesco,
             (select nombre 
              from vimacoop.sifv_parentescos
              where codigo_parentesco = rp.codigo_parentesco) descripcion_parentesco,
             rp.fecha_registro,
             rp.num_registro
      from TC_REFERENCIAS_PERSONALES rp
      where rp.numero_solicitud  = Pn_Numero_Solicitud  
      order by fecha_registro;
   
   
  END P_RECUPERA_SOLICITUD;

  --===================================================================
  --===================================================================

  PROCEDURE P_LISTA_BUSQ_IMPACT_TC ( Pn_Codigo_Empresa    in number,
                                     C_LISTA_IMPACT_TC    out ref_cursor)
  IS
  BEGIN
      OPEN C_LISTA_IMPACT_TC FOR
        /*select a.numero_solicitud,a.estado_cred,a.cupo_solicitado,trunc(sysdate) - trunc(fecha_solicitud) dias_tramite, 
               a.codigo_sucursal, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               fecha_solicitud,a.bin,(select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
               codigo_socio, (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               a.codigo_usuario_ejecutivo,(select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=a.codigo_usuario_ejecutivo) nombre_ejecutivo,
               a.observacion
        from tc_solicitud_tc a
        where a.estado_cred='T'
        and codigo_empresa=Pn_Codigo_Empresa;*/
        SELECT  a.numero_solicitud,
                a.estado_cred,
                a.cupo_solicitado,
                trunc(sysdate) - trunc(fecha_solicitud) as dias_tramite, 
                a.codigo_sucursal, 
                
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal = a.codigo_sucursal
              ) as descripcion_sucursal,
                
                fecha_solicitud,
                a.bin,
                
              ( select modelo_tarjeta 
                from  tc_calificacion_equifax 
                where codigo_socio     = a.codigo_socio 
                and   numero_solicitud = a.numero_solicitud
              ) as marca,
                
                codigo_socio, 
              ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                       else pnn.razon_social end
                from VIMACOOP.Pers_Personas p 
                     left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = a.codigo_socio 
              ) as nombres,
                
                a.codigo_usuario_ejecutivo,
              ( select usu_apellidos||' '||usu_nombres 
                from sifv_usuarios_sistema 
                where codigo_usuario = a.codigo_usuario_ejecutivo
              ) as nombre_ejecutivo,
                
                a.observacion
        FROM  tc_solicitud_tc a
        WHERE a.estado_cred  = 'T'
        AND   codigo_empresa = Pn_Codigo_Empresa;       
       
  END P_LISTA_BUSQ_IMPACT_TC;  

  --===================================================================
  --===================================================================
  --PROCEDIMIENTO PARA ENVIAR A REVISION TECNICA LA TARJETA 
  
  PROCEDURE P_GRABA_IMPACT_TC ( Pn_Codigo_Empresa     in number,
                                Pn_Codigo_Socio       in number,
                                Pn_Numero_Solicitud   in number,
                                Pn_codigo_usuario_mod in number,
                                Pv_CodigoError        out varchar2)
  IS

  BEGIN
    update tc_solicitud_tc set estado_cred='R'
    where codigo_socio=Pn_Codigo_Socio 
    and numero_solicitud=Pn_Numero_Solicitud
    and estado_cred='T'
    and codigo_empresa=Pn_Codigo_Empresa;
    

    insert into tc_estados_solicitud_tc values
      (Pn_codigo_empresa, Pn_codigo_socio, Pn_numero_solicitud, 'R', 
       'REVISION', Pn_codigo_usuario_mod, sysdate,'SO');

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_GRABA_IMPACT_TC;


  --===================================================================
  --===================================================================

  PROCEDURE P_LISTA_BUSQ_SOLICITUD_TC ( Pn_Codigo_Empresa    in number,
                                        Pv_tipo_consulta     in varchar2, --A=Analista, C=Comite, V=Vinculado, T=TOdos o consolidado
                                        Pv_tipo_solicitud     in varchar2,
                                        C_LISTA_SOL_TC       out ref_cursor)
  IS
  BEGIN
    IF Pv_tipo_consulta='A' then --analista
      OPEN C_LISTA_SOL_TC FOR
        /*select a.numero_solicitud,a.estado_cred,a.cupo_solicitado,trunc(sysdate) - trunc(fecha_solicitud) dias_tramite, 
               a.codigo_sucursal, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               fecha_solicitud,
               
                (select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred = 'R'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud)
                and rownum = 1) fecha_revision,
               
               a.bin,(select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
               codigo_socio, (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               a.codigo_usuario_ejecutivo,(select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=a.codigo_usuario_ejecutivo) nombre_ejecutivo,
               a.observacion,
               CASE WHEN a.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc a
        where a.estado_cred='R'
        and cupo_solicitado between 500 and 10000
        and codigo_empresa=Pn_Codigo_Empresa
        AND a.TIPO_SOLICITUD = Pv_tipo_solicitud
        order by a.fecha_solicitud;*/
         select * from(
         SELECT   1 codigo_tipo_solicitud,
                  case when (select count(*) from tc_estados_solicitud_tc where estado_cred = 'D' and numero_solicitud = a.numero_solicitud) = 0 then
                   'NUEVA' 
                  else
                   'DEVOLUCION' end clase_solicitud,
                  a.numero_solicitud, 
                  a.estado_cred, 
                  a.cupo_solicitado, 
                  trunc(sysdate) - trunc(fecha_solicitud) as dias_tramite, 
                  a.codigo_sucursal, 
                  
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal = a.codigo_sucursal
              ) as descripcion_sucursal,
                
                  fecha_solicitud,
                ( select fecha_sistema 
                  from tc_estados_solicitud_tc
                  where numero_solicitud = a.numero_solicitud
                  and estado_cred        = 'R'
                  and fecha_sistema      = ( select max(fecha_sistema) 
                                             from tc_estados_solicitud_tc
                                             where numero_solicitud = a.numero_solicitud)
                  and rownum = 1 
                ) as fecha_revision,
                
                  a.bin,
                ( select modelo_tarjeta 
                  from tc_calificacion_equifax 
                  where codigo_socio   = a.codigo_socio 
                  and numero_solicitud = a.numero_solicitud
                ) as marca,
                
                  codigo_socio, 
                ( select   pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                  from VIMACOOP.pers_personas p
                       left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                       left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                  where p.codigo_persona = a.codigo_socio 
                ) as nombres,
                
                  a.codigo_usuario_ejecutivo,
                ( select usu_apellidos||' '||usu_nombres 
                  from sifv_usuarios_sistema 
                  where codigo_usuario = a.codigo_usuario_ejecutivo 
                ) as nombre_ejecutivo,
                  
                  a.observacion,
                  CASE WHEN a.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
                    
         FROM  tc_solicitud_tc a
         WHERE a.estado_cred   = 'R'
         AND   cupo_solicitado between 500 and 10000
         AND   codigo_empresa  = Pn_Codigo_Empresa
         AND a.TIPO_SOLICITUD = Pv_tipo_solicitud
         --ORDER BY a.fecha_solicitud;
         union

        select 2 codigo_tipo_solicitud,
               'AMPLIACION CUPO' clase_solicitud,
               ac.numero_ampliacion,
               ac.estado_solicitud_amp,
               ac.cupo_solicitado,
               trunc(sysdate) - trunc(ac.fecha_solicitud_amp) dias_tramite,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) descripcion_sucursal,
               ac.fecha_solicitud_amp,
               (select fecha_sistema 
               from TC_ESTADOS_AMP_CUPO_TAR_ADI
               where numero_ampliacion = ac.numero_ampliacion
               and estado_ampliacion = 'R'
               and num_reg = (select max(num_reg) 
                              from TC_ESTADOS_AMP_CUPO_TAR_ADI
                              where numero_ampliacion = ac.numero_ampliacion
                              and proceso = 'AC')
               and proceso = 'AC') fecha_revision,
               
               tc.bin,
               (select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio=tc.codigo_socio 
                and numero_solicitud=tc.numero_solicitud) marca,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombres,
               to_char(ac.codigo_usuario) codigo_usuario_ejecutivo,
               f_nombre_usuario(ac.codigo_usuario) nombre_ejecutivo,
               ac.observaciones,
               CASE WHEN ac.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc tc,
             tc_ampliacion_cupo ac
        where tc.numero_solicitud = ac.numero_solicitud
        and ac.estado_solicitud_amp = 'R'
        and ac.codigo_empresa = Pn_Codigo_Empresa
        AND ac.TIPO_SOLICITUD = Pv_tipo_solicitud
        
        union
        
        select 3 codigo_tipo_solicitud,
               'TARJETA ADICIONAL' clase_solicitud,
               ac.numero_soli_tar_adi,
               ac.estado_soli_tar_adi,
               ac.cupo_soli_tar_adi,
               trunc(sysdate) - trunc(ac.fecha_soli_tar_adi) dias_tramite,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) descripcion_sucursal,
               ac.fecha_soli_tar_adi,
               ac.fecha_soli_tar_adi fecha_revision,
               tc.bin,
               (select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio=tc.codigo_socio 
                and numero_solicitud=tc.numero_solicitud) marca,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombres,
               to_char(ac.codigo_usuario) codigo_usuario_ejecutivo,
               f_nombre_usuario(ac.codigo_usuario) nombre_ejecutivo,
               ac.observaciones,
               CASE WHEN ac.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc tc,
           TC_SOLICITUD_TARJETAS_ADICIONAL ac
        where tc.numero_solicitud = ac.numero_solicitud
        and ac.estado_soli_tar_adi = 'P'
        and ac.codigo_empresa = Pn_Codigo_Empresa
        AND ac.TIPO_SOLICITUD = Pv_tipo_solicitud)
        tab 
        order by fecha_solicitud;
    end if; 
       
    IF Pv_tipo_consulta='C' then --comite
      OPEN C_LISTA_SOL_TC FOR
        /*select a.numero_solicitud,a.estado_cred,a.cupo_solicitado,trunc(sysdate) - trunc(fecha_solicitud) dias_tramite, 
               a.codigo_sucursal, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               fecha_solicitud,
               
                (select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred = 'R'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud)
                and rownum = 1) fecha_revision,
               
               a.bin,(select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
               codigo_socio, (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               a.codigo_usuario_ejecutivo,(select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=a.codigo_usuario_ejecutivo) nombre_ejecutivo,
               a.observacion,
               CASE WHEN a.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc a
        where a.estado_cred='R'
        and cupo_solicitado between 10001 and 15000
        and codigo_empresa=Pn_Codigo_Empresa
        AND a.TIPO_SOLICITUD = Pv_tipo_solicitud
        order by a.fecha_solicitud;*/
        select * from(
        SELECT  1 codigo_tipo_solicitud, 
              
              case when (select count(*) from tc_estados_solicitud_tc where estado_cred = 'D' and numero_solicitud = a.numero_solicitud) = 0 then
               'NUEVA' 
              else
               'DEVOLUCION' end clase_solicitud,
                a.numero_solicitud, 
                a.estado_cred, 
                a.cupo_solicitado, 
                trunc(sysdate) - trunc(fecha_solicitud) as dias_tramite,
                a.codigo_sucursal, 
                
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal = a.codigo_sucursal
              ) as descripcion_sucursal,
              
                fecha_solicitud,
              ( select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred        = 'R'
                and fecha_sistema      = ( select max(fecha_sistema) 
                                           from tc_estados_solicitud_tc
                                           where numero_solicitud = a.numero_solicitud )
                and rownum = 1 
              ) as fecha_revision,
              
                a.bin,
              ( select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio   = a.codigo_socio 
                and numero_solicitud = a.numero_solicitud 
              ) as marca,
              
                codigo_socio, 
              ( select   pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                from VIMACOOP.pers_personas p
                     left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = a.codigo_socio 
              ) as nombres,
              
                a.codigo_usuario_ejecutivo, 
              ( select usu_apellidos||' '||usu_nombres 
                from sifv_usuarios_sistema 
                where codigo_usuario = a.codigo_usuario_ejecutivo
              ) as nombre_ejecutivo,
                
                a.observacion,
                CASE WHEN a.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        FROM tc_solicitud_tc a
        WHERE a.estado_cred = 'R'
        AND cupo_solicitado between 10001 and 15000
        AND codigo_empresa  = pn_codigo_empresa
        AND a.TIPO_SOLICITUD = Pv_tipo_solicitud
        --ORDER BY a.fecha_solicitud; 
        
        union

        select 2 codigo_tipo_solicitud,
               'AMPLIACION CUPO' clase_solicitud,
               ac.numero_ampliacion,
               ac.estado_solicitud_amp,
               ac.cupo_solicitado,
               trunc(sysdate) - trunc(ac.fecha_solicitud_amp) dias_tramite,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) descripcion_sucursal,
               ac.fecha_solicitud_amp,
               (select fecha_sistema 
               from TC_ESTADOS_AMP_CUPO_TAR_ADI
               where numero_ampliacion = ac.numero_ampliacion
               and estado_ampliacion = 'R'
               and num_reg = (select max(num_reg) 
                              from TC_ESTADOS_AMP_CUPO_TAR_ADI
                              where numero_ampliacion = ac.numero_ampliacion
                              and proceso = 'AC')
               and proceso = 'AC') fecha_revision,
               tc.bin,
               (select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio=tc.codigo_socio 
                and numero_solicitud=tc.numero_solicitud) marca,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombres,
               to_char(ac.codigo_usuario) codigo_usuario_ejecutivo,
               f_nombre_usuario(ac.codigo_usuario) nombre_ejecutivo,
               ac.observaciones,
               CASE WHEN ac.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc tc,
             tc_ampliacion_cupo ac
        where tc.numero_solicitud = ac.numero_solicitud
        and ac.cupo_solicitado between 10001 and 15000
        and ac.estado_solicitud_amp = 'R'
        and ac.codigo_empresa = Pn_Codigo_Empresa
        AND ac.TIPO_SOLICITUD = Pv_tipo_solicitud
        
        union
        
        select 3 codigo_tipo_solicitud,
               'TARJETA ADICIONAL' clase_solicitud,
               ac.numero_soli_tar_adi,
               ac.estado_soli_tar_adi,
               ac.cupo_soli_tar_adi,
               trunc(sysdate) - trunc(ac.fecha_soli_tar_adi) dias_tramite,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) descripcion_sucursal,
               ac.fecha_soli_tar_adi,
               ac.fecha_soli_tar_adi fecha_revision,
               tc.bin,
               (select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio=tc.codigo_socio 
                and numero_solicitud=tc.numero_solicitud) marca,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombres,
               to_char(ac.codigo_usuario) codigo_usuario_ejecutivo,
               f_nombre_usuario(ac.codigo_usuario) nombre_ejecutivo,
               ac.observaciones,
               CASE WHEN ac.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc tc,
           TC_SOLICITUD_TARJETAS_ADICIONAL ac
        where tc.numero_solicitud = ac.numero_solicitud
        and ac.cupo_soli_tar_adi between 10001 and 15000
        and ac.estado_soli_tar_adi = 'P'
        and ac.codigo_empresa = Pn_Codigo_Empresa
        AND ac.TIPO_SOLICITUD = Pv_tipo_solicitud)
        tab 
        order by fecha_solicitud;
                
    end if; 

    IF Pv_tipo_consulta='V' then  --vinculado
      OPEN C_LISTA_SOL_TC FOR
        /*select a.numero_solicitud,a.estado_cred,a.cupo_solicitado,trunc(sysdate) - trunc(fecha_solicitud) dias_tramite, 
               a.codigo_sucursal, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               fecha_solicitud,
               
                (select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred = 'R'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud)
                and rownum = 1) fecha_revision,
               
               a.bin,(select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
               codigo_socio, (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               a.codigo_usuario_ejecutivo,(select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=a.codigo_usuario_ejecutivo) nombre_ejecutivo,
               a.observacion,
               CASE WHEN a.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc a
        where a.estado_cred='R'
        and a.vinculado = 'S'
        and codigo_empresa=Pn_Codigo_Empresa
        AND a.TIPO_SOLICITUD = Pv_tipo_solicitud
        order by a.fecha_solicitud;*/
        select * from(
        select 1 codigo_tipo_solicitud, 
              
              case when (select count(*) from tc_estados_solicitud_tc where estado_cred = 'D' and numero_solicitud = a.numero_solicitud) = 0 then
               'NUEVA' 
              else
               'DEVOLUCION' end clase_solicitud,  
               a.numero_solicitud, 
                a.estado_cred, 
                a.cupo_solicitado, 
                trunc(sysdate) - trunc(fecha_solicitud) as dias_tramite,
                a.codigo_sucursal, 
              
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal = a.codigo_sucursal
              ) as descripcion_sucursal,
              
                fecha_solicitud,
              ( select fecha_sistema 
                from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred        = 'R'
                and fecha_sistema      = ( select max(fecha_sistema) 
                                           from tc_estados_solicitud_tc
                                           where numero_solicitud = a.numero_solicitud)
                and rownum = 1 
              ) as fecha_revision,
              
                a.bin,
              ( select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio   = a.codigo_socio 
                and numero_solicitud = a.numero_solicitud
              ) as marca,
              
                codigo_socio, 
              ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                from VIMACOOP.pers_personas p
                     left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = a.codigo_socio 
              ) as nombres,
              
                a.codigo_usuario_ejecutivo,
              ( select usu_apellidos||' '||usu_nombres 
                from  sifv_usuarios_sistema 
                where codigo_usuario = a.codigo_usuario_ejecutivo
              ) as nombre_ejecutivo,

                a.observacion,
                CASE WHEN a.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
                  
        FROM  tc_solicitud_tc a
        WHERE a.estado_cred   = 'R'
        AND   a.vinculado     = 'S'
        AND   codigo_empresa  = Pn_Codigo_Empresa
        AND a.TIPO_SOLICITUD = Pv_tipo_solicitud
        --ORDER BY a.fecha_solicitud;
        
        union
        
        select 2 codigo_tipo_solicitud,
               'AMPLIACION CUPO' clase_solicitud,
               ac.numero_ampliacion,
               ac.estado_solicitud_amp,
               ac.cupo_solicitado,
               trunc(sysdate) - trunc(ac.fecha_solicitud_amp) dias_tramite,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) descripcion_sucursal,
               ac.fecha_solicitud_amp,
               (select fecha_sistema 
               from TC_ESTADOS_AMP_CUPO_TAR_ADI
               where numero_ampliacion = ac.numero_ampliacion
               and estado_ampliacion = 'R'
               and num_reg = (select max(num_reg) 
                              from TC_ESTADOS_AMP_CUPO_TAR_ADI
                              where numero_ampliacion = ac.numero_ampliacion
                              and proceso = 'AC')
               and proceso = 'AC') fecha_revision,
               tc.bin,
               (select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio=tc.codigo_socio 
                and numero_solicitud=tc.numero_solicitud) marca,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombres,
               to_char(ac.codigo_usuario) codigo_usuario_ejecutivo,
               f_nombre_usuario(ac.codigo_usuario) nombre_ejecutivo,
               ac.observaciones,
               CASE WHEN ac.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc tc,
             tc_ampliacion_cupo ac
        where tc.numero_solicitud = ac.numero_solicitud
        and tc.vinculado = 'S'
        and ac.estado_solicitud_amp = 'R'
        and ac.codigo_empresa = Pn_Codigo_Empresa
        AND ac.TIPO_SOLICITUD = Pv_tipo_solicitud
        
        union
        
        select 3 codigo_tipo_solicitud,
               'TARJETA ADICIONAL' clase_solicitud,
               ac.numero_soli_tar_adi,
               ac.estado_soli_tar_adi,
               ac.cupo_soli_tar_adi,
               trunc(sysdate) - trunc(ac.fecha_soli_tar_adi) dias_tramite,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) descripcion_sucursal,
               ac.fecha_soli_tar_adi,
               ac.fecha_soli_tar_adi fecha_revision,
               tc.bin,
               (select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio=tc.codigo_socio 
                and numero_solicitud=tc.numero_solicitud) marca,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombres,
               to_char(ac.codigo_usuario) codigo_usuario_ejecutivo,
               f_nombre_usuario(ac.codigo_usuario) nombre_ejecutivo,
               ac.observaciones,
               CASE WHEN ac.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc tc,
           TC_SOLICITUD_TARJETAS_ADICIONAL ac
        where tc.numero_solicitud = ac.numero_solicitud
        and tc.vinculado = 'S'
        and ac.estado_soli_tar_adi = 'P'
        and ac.codigo_empresa = Pn_Codigo_Empresa
        AND ac.TIPO_SOLICITUD = Pv_tipo_solicitud)
        tab 
        order by fecha_solicitud;
                
    end if; 

    IF Pv_tipo_consulta='T' then  --todos
      OPEN C_LISTA_SOL_TC FOR
        /*select a.numero_solicitud,a.estado_cred,a.cupo_solicitado,trunc(sysdate) - trunc(fecha_solicitud) dias_tramite, 
               a.codigo_sucursal, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               fecha_solicitud,
               
                (select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred = 'R'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud)
                and rownum = 1) fecha_revision,
               
               a.bin,(select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
               codigo_socio, (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               a.codigo_usuario_ejecutivo,(select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=a.codigo_usuario_ejecutivo) nombre_ejecutivo,
               a.observacion
        from tc_solicitud_tc a
        where a.estado_cred='R'
        and codigo_empresa=Pn_Codigo_Empresa
        AND a.TIPO_SOLICITUD = Pv_tipo_solicitud
        order by a.fecha_solicitud;*/
        select * from(
        select 1 codigo_tipo_solicitud, 
              
              case when (select count(*) from tc_estados_solicitud_tc where estado_cred = 'D' and numero_solicitud = a.numero_solicitud) = 0 then
               'NUEVA' 
              else
               'DEVOLUCION' end clase_solicitud,  
               a.numero_solicitud, 
                a.estado_cred, 
                a.cupo_solicitado, 
                trunc(sysdate) - trunc(fecha_solicitud) as dias_tramite,
                a.codigo_sucursal, 
              
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal = a.codigo_sucursal
              ) as descripcion_sucursal,
              
                fecha_solicitud,
              ( select fecha_sistema 
                from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred        = 'R'
                and fecha_sistema      = ( select max(fecha_sistema) 
                                           from tc_estados_solicitud_tc
                                           where numero_solicitud = a.numero_solicitud )
                and rownum = 1
              ) as fecha_revision,
              
                a.bin,
              ( select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio   = a.codigo_socio 
                and numero_solicitud = a.numero_solicitud 
              ) as marca,
              
                codigo_socio, 
              ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                from VIMACOOP.pers_personas p
                     left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = a.codigo_socio 
              ) as nombres,
              
                a.codigo_usuario_ejecutivo,
              ( select usu_apellidos||' '||usu_nombres 
                from sifv_usuarios_sistema 
                where codigo_usuario = a.codigo_usuario_ejecutivo
              ) as nombre_ejecutivo,
              
                a.observacion,
                CASE WHEN a.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
                  
        FROM  tc_solicitud_tc a
        WHERE a.estado_cred   = 'R'
        AND   codigo_empresa  = Pn_Codigo_Empresa
        AND a.TIPO_SOLICITUD = Pv_tipo_solicitud
        --ORDER BY a.fecha_solicitud;          
        
        union

        select 2 codigo_tipo_solicitud,
               'AMPLIACION CUPO' clase_solicitud,
               ac.numero_ampliacion,
               ac.estado_solicitud_amp,
               ac.cupo_solicitado,
               trunc(sysdate) - trunc(ac.fecha_solicitud_amp) dias_tramite,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) descripcion_sucursal,
               ac.fecha_solicitud_amp,
               (select fecha_sistema 
               from TC_ESTADOS_AMP_CUPO_TAR_ADI
               where numero_ampliacion = ac.numero_ampliacion
               and estado_ampliacion = 'R'
               and num_reg = (select max(num_reg) 
                              from TC_ESTADOS_AMP_CUPO_TAR_ADI
                              where numero_ampliacion = ac.numero_ampliacion
                              and proceso = 'AC')
               and proceso = 'AC') fecha_revision,
               tc.bin,
               (select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio=tc.codigo_socio 
                and numero_solicitud=tc.numero_solicitud) marca,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombres,
               to_char(ac.codigo_usuario) codigo_usuario_ejecutivo,
               f_nombre_usuario(ac.codigo_usuario) nombre_ejecutivo,
               ac.observaciones,
               CASE WHEN ac.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc tc,
             tc_ampliacion_cupo ac
        where tc.numero_solicitud = ac.numero_solicitud
        and ac.estado_solicitud_amp = 'R'
        and ac.codigo_empresa = Pn_Codigo_Empresa
        AND ac.TIPO_SOLICITUD = Pv_tipo_solicitud
        
        union
        
        select 3 codigo_tipo_solicitud,
               'TARJETA ADICIONAL' clase_solicitud,
               ac.numero_soli_tar_adi,
               ac.estado_soli_tar_adi,
               ac.cupo_soli_tar_adi,
               trunc(sysdate) - trunc(ac.fecha_soli_tar_adi) dias_tramite,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) descripcion_sucursal,
               ac.fecha_soli_tar_adi,
               ac.fecha_soli_tar_adi fecha_revision,
               tc.bin,
               (select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio=tc.codigo_socio 
                and numero_solicitud=tc.numero_solicitud) marca,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombres,
               to_char(ac.codigo_usuario) codigo_usuario_ejecutivo,
               f_nombre_usuario(ac.codigo_usuario) nombre_ejecutivo,
               ac.observaciones,
               CASE WHEN ac.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud
        from tc_solicitud_tc tc,
           TC_SOLICITUD_TARJETAS_ADICIONAL ac
        where tc.numero_solicitud = ac.numero_solicitud
        and ac.estado_soli_tar_adi = 'P'
        and ac.codigo_empresa = Pn_Codigo_Empresa
        AND ac.TIPO_SOLICITUD = Pv_tipo_solicitud)
        tab 
        order by fecha_solicitud;
    end if; 

  END P_LISTA_BUSQ_SOLICITUD_TC;  

  --===================================================================
  --===================================================================
  --PROCEDIMIENTO PARA APROBAR LA TARJETA Y REALIZAR LA CREACION DE LA TC
  --PARA CAMBIAR LOS ESTADOS DE LA SOLICITUD DE TC AL ESTADO DE APROBADO O NEGADO
  
  PROCEDURE P_GRABA_APROBACION_TC ( Pn_Codigo_Empresa     in number,
                                    Pn_Codigo_Socio       in number,
                                    Pn_Numero_Solicitud   in number,
                                    Pv_estado_cred        in varchar2,
                                    Pv_Observaciones      in varchar2,
                                    Pn_Cupo_Aprobado      in number,
                                    Pn_codigo_usuario_mod in number,
                                    pv_modulo             in varchar2,
                                    Pv_CodigoError        out varchar2)
  IS
   lv_estado              varchar2(1):=null;
  BEGIN
    begin
      select estado_cred
      into lv_estado
      from tc_solicitud_tc
      where numero_solicitud=Pn_Numero_Solicitud;
    exception when others then
      Pv_CodigoError:='Error al momento de obtener el estado de la solictud. ' || sqlerrm;
      return;
    end;
    
    if lv_estado in ('A') then
      Pv_CodigoError:='No se puede actualizar la informacion de una tarjeta APROBADA.';
      return;
    end if;
    
    update tc_solicitud_tc set estado_cred=Pv_estado_cred,
                               codigo_usuario_cupo_aprobado=Pn_codigo_usuario_mod,
                               cupo_aprobado=Pn_Cupo_Aprobado
    where codigo_socio=Pn_Codigo_Socio 
    and numero_solicitud=Pn_Numero_Solicitud
    and estado_cred= lv_estado--'R'
    and codigo_empresa=Pn_Codigo_Empresa;
    

    insert into tc_estados_solicitud_tc values
      (Pn_codigo_empresa, Pn_codigo_socio, Pn_numero_solicitud, Pv_estado_cred, 
       Pv_observaciones, Pn_codigo_usuario_mod, sysdate, pv_modulo);

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_GRABA_APROBACION_TC;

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
                                  C_LISTA_SOL_TC       out ref_cursor)
  IS
    lv_codigo_rol          varchar2(40):=null;
  BEGIN
    select codigo_rol
    into lv_codigo_rol
    from sifv_usuarios_roles
    where codigo_usuario = pn_codigo_usuario
    and codigo_sucursal = pn_codigo_sucursal;
   
    IF Pv_tipo_consulta='F' then --rango de fechas  
      OPEN C_LISTA_SOL_TC FOR
        /*select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTION'
                    else ''
                    end
                    ) seguimiento_tc,
                    a.tipo_solicitud
              from tc_solicitud_tc a
              INNER JOIN conf_canal cc ON
              cc.codigo_canal = a.codigo_canal
              where trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
              and codigo_empresa=Pn_Codigo_Empresa
       UNION all
             (select NULL AS numero_solicitud, m.Tsolm_codigo_socio, 
        (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=m.Tsolm_codigo_socio ) NOMBRES,
        te.TCES_DESCRIPCION, NULL AS cupo_solicitado, NULL AS cupo_aprobado, m.Tsolm_Fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=m.Tsolm_ID_SUCURSAL) descripcion_sucursal,
        cc.descripcion_canal canal, (SELECT DECODE(RATING_CODE,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
        FROM coopcrea.TC_RESULTADO_MODELO
        WHERE (CODIGO_SOCIO , FECHA_REGISTRO) IN (
            SELECT CODIGO_SOCIO , MAX(FECHA_REGISTRO)
            FROM coopcrea.TC_RESULTADO_MODELO
            WHERE CODIGO_SOCIO = m.Tsolm_codigo_socio 
            GROUP BY CODIGO_SOCIO 
        )),
        DECODE(m.TSOLM_ESTADO_SOLICITUD, 'X', 'POR GESTIONAR') seguimiento_tc,
        m.TSOLM_TIPO_SOLICITUD
        from coopcrea.TC_SOLICITUD_MODELO m
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = m.Tsolm_CODIGO_CANAL
        INNER JOIN COOPCREA.TC_ESTADO te ON m.TSOLM_ESTADO = te.TCES_ESTADO
        WHERE 
        TRUNC(m.Tsolm_Fecha_solicitud) between pd_fecini and Pd_fecFin
        AND m.TSOLM_ESTADO_SOLICITUD = 'X')
        order by  fecha_solicitud desc ; */
        SELECT  a.numero_solicitud,
                codigo_socio,
              ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                from VIMACOOP.pers_personas p
                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = a.codigo_socio
              ) as nombres,    

                decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion','V', 'VINCULADO') as estado,
                a.cupo_solicitado,
                a.cupo_aprobado,
                fecha_solicitud, 
                    
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal = a.codigo_sucursal
              ) as descripcion_sucursal,
                  
                cc.descripcion_canal canal,
              ( select segmentacion 
                from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio       = a.codigo_socio
              ) as segmentacion,

              ( case when ( select count(orden_comentario) from tc_comentarios_gestion_tc 
                            where numero_solicitud = a.numero_solicitud and rownum < 2 ) > 0 then 'EN GESTION'
                else '' end
              ) as seguimiento_tc,
                a.tipo_solicitud,
                
                --===FLUJO TARJETAS
                (select fecha_comentario
                from tc_comentarios_gestion_tc
                where numero_solicitud = a.numero_solicitud
                and orden_comentario = (select max(orden_comentario) 
                                        from tc_comentarios_gestion_tc
                                        where numero_solicitud = a.numero_solicitud)) fecha_gestion,
                                        
                (select cg.comentario
                from tc_comentarios_gestion_tc cg
                where cg.numero_solicitud = a.numero_solicitud
                and cg.orden_comentario = (select max(orden_comentario) 
                                        from tc_comentarios_gestion_tc
                                        where numero_solicitud = a.numero_solicitud)) observaciones_gestion
                --===FIN FLUJO TARJETAS
      FROM tc_solicitud_tc a
           inner join conf_canal cc on cc.codigo_canal = a.codigo_canal
      WHERE trunc(a.fecha_solicitud) between pd_fecini and pd_fecfin
      AND   codigo_empresa = pn_codigo_empresa

      UNION ALL

      ( select null as numero_solicitud, 
               m.tsolm_codigo_socio, 
              ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                from VIMACOOP.pers_personas p
                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = m.tsolm_codigo_socio
              ) as nombres,    
                 
               te.tces_descripcion, 
               null as cupo_solicitado, 
               null as cupo_aprobado, 
               m.tsolm_fecha_solicitud, 
                 
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal =  m.tsolm_id_sucursal
              ) as descripcion_sucursal,
                               
               cc.descripcion_canal as canal, 
             ( select decode(rating_code,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') as segmetacion
               from coopcrea.tc_resultado_modelo
               where (codigo_socio , fecha_registro ) in ( select codigo_socio , max(fecha_registro)
                                                           from coopcrea.tc_resultado_modelo
                                                           where codigo_socio = m.tsolm_codigo_socio 
                                                           group by codigo_socio)
            ),
              decode(m.tsolm_estado_solicitud, 'X', 'POR GESTIONAR') as seguimiento_tc,
               m.tsolm_tipo_solicitud,
            --===FLUJO TARJETAS
            null fecha_gestion,
                                        
            '' observaciones_gestion
            --===FIN FLUJO TARJETAS
                   
      FROM coopcrea.tc_solicitud_modelo m
           inner join conf_canal cc on cc.codigo_canal = m.tsolm_codigo_canal
           inner join coopcrea.tc_estado te on m.tsolm_estado = te.tces_estado
      WHERE trunc(m.tsolm_fecha_solicitud) between pd_fecini and pd_fecfin
      AND   m.tsolm_estado_solicitud = 'X')
      ORDER BY  fecha_solicitud desc ; 
                
    end if; 
       
    IF Pv_tipo_consulta='C' then --codigo_socio
      OPEN C_LISTA_SOL_TC FOR
        /*select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion','ND','No Desea','PG','Por Gestionar') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTION'
                    else ''
                    end
                    ) seguimiento_tc,
                    a.tipo_solicitud
        from tc_solicitud_tc a
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = a.codigo_canal
        where codigo_socio = pn_codigo_socio
        and codigo_empresa=Pn_Codigo_Empresa
        UNION all
             (select NULL AS numero_solicitud, m.Tsolm_codigo_socio, 
        (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=m.Tsolm_codigo_socio ) NOMBRES,
        te.TCES_DESCRIPCION, NULL AS cupo_solicitado, NULL AS cupo_aprobado, m.Tsolm_Fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=m.Tsolm_ID_SUCURSAL) descripcion_sucursal,
        cc.descripcion_canal canal, (SELECT DECODE(RATING_CODE,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
        FROM coopcrea.TC_RESULTADO_MODELO
        WHERE (CODIGO_SOCIO , FECHA_REGISTRO) IN (
            SELECT CODIGO_SOCIO , MAX(FECHA_REGISTRO)
            FROM coopcrea.TC_RESULTADO_MODELO
            WHERE CODIGO_SOCIO = m.Tsolm_codigo_socio 
            GROUP BY CODIGO_SOCIO 
        )),
        DECODE(m.TSOLM_ESTADO_SOLICITUD, 'X', 'POR GESTIONAR') seguimiento_tc,
        m.TSOLM_TIPO_SOLICITUD
        from coopcrea.TC_SOLICITUD_MODELO m
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = m.Tsolm_CODIGO_CANAL
        INNER JOIN COOPCREA.TC_ESTADO te ON m.TSOLM_ESTADO = te.TCES_ESTADO
        where m.TSOLM_CODIGO_SOCIO = pn_codigo_socio
        AND m.TSOLM_ESTADO_SOLICITUD = 'X')
        order by  fecha_solicitud desc ;*/
      SELECT  a.numero_solicitud,
              codigo_socio,
            ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
              from VIMACOOP.pers_personas p
                   left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
              where p.codigo_persona = a.codigo_socio 
            ) as nombres,
             
              decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion','ND','No Desea','PG','Por Gestionar','V', 'VINCULADO') as estado,
              a.cupo_solicitado,
              a.cupo_aprobado,
              fecha_solicitud, 
            
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal = a.codigo_sucursal
              ) as descripcion_sucursal,
              
              cc.descripcion_canal canal,
            ( select segmentacion 
              from tc_calificacion_equifax
              where numero_solicitud = a.numero_solicitud
              and codigo_socio       = a.codigo_socio
            ) as segmentacion,
            
            ( case when ( select count(orden_comentario) from tc_comentarios_gestion_tc 
                          where numero_solicitud = a.numero_solicitud 
                          and rownum < 2 ) > 0 then 'EN GESTION'
              else '' end
            ) as seguimiento_tc,
             a.tipo_solicitud,
             
             --===FLUJO TARJETAS
            (select fecha_comentario
            from tc_comentarios_gestion_tc
            where numero_solicitud = a.numero_solicitud
            and orden_comentario = (select max(orden_comentario) 
                                    from tc_comentarios_gestion_tc
                                    where numero_solicitud = a.numero_solicitud)) fecha_gestion,
                                        
            (select cg.comentario
            from tc_comentarios_gestion_tc cg
            where cg.numero_solicitud = a.numero_solicitud
            and cg.orden_comentario = (select max(orden_comentario) 
                                    from tc_comentarios_gestion_tc
                                    where numero_solicitud = a.numero_solicitud)) observaciones_gestion
            --===FIN FLUJO TARJETAS
      from tc_solicitud_tc a
           inner join conf_canal cc on cc.codigo_canal = a.codigo_canal
      where codigo_socio   = pn_codigo_socio
      and   codigo_empresa = pn_codigo_empresa
      UNION ALL
      ( select  
                null as numero_solicitud, 
                m.tsolm_codigo_socio, 
              ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                from VIMACOOP.pers_personas p
                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = m.tsolm_codigo_socio 
              ) as nombres,

                te.tces_descripcion, 
                null as cupo_solicitado, 
                null as cupo_aprobado, 
                m.tsolm_fecha_solicitud, 

              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal =  m.tsolm_id_sucursal
              ) as descripcion_sucursal,

                
                cc.descripcion_canal as canal, 
              ( select decode(rating_code,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') as segmetacion
                from  coopcrea.tc_resultado_modelo
                where (codigo_socio , fecha_registro) in ( select codigo_socio , max(fecha_registro)
                                                           from coopcrea.tc_resultado_modelo
                                                           where codigo_socio = m.tsolm_codigo_socio 
                                                           group by codigo_socio )
              ) ,
                decode(m.tsolm_estado_solicitud, 'X', 'POR GESTIONAR') as seguimiento_tc,
                m.tsolm_tipo_solicitud,
                
                --===FLUJO TARJETAS
                null fecha_gestion,
                                            
                '' observaciones_gestion
                --===FIN FLUJO TARJETAS
      from coopcrea.tc_solicitud_modelo m
           inner join conf_canal cc on cc.codigo_canal = m.tsolm_codigo_canal
           inner join coopcrea.tc_estado te on m.tsolm_estado = te.tces_estado
      where m.tsolm_codigo_socio     = pn_codigo_socio
      and   m.tsolm_estado_solicitud = 'X' 
      )
      ORDER BY fecha_solicitud DESC;
        
     /*   UNION all
         (select NULL AS numero_solicitud, m.Tsolm_codigo_socio, 
  (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=m.Tsolm_codigo_socio ) NOMBRES,
  m.Tsolm_ESTADO, NULL AS cupo_solicitado, NULL AS cupo_aprobado, m.Tsolm_Fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=m.Tsolm_ID_SUCURSAL) descripcion_sucursal,
  cc.descripcion_canal canal, (SELECT DECODE(RATING_CODE,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
  FROM coopcrea.TC_RESULTADO_MODELO
  WHERE (CODIGO_SOCIO , FECHA_REGISTRO) IN (
      SELECT CODIGO_SOCIO , MAX(FECHA_REGISTRO)
      FROM coopcrea.TC_RESULTADO_MODELO
      WHERE CODIGO_SOCIO = m.Tsolm_codigo_socio 
      GROUP BY CODIGO_SOCIO 
  )), 
  DECODE(m.TSOLM_ESTADO_SOLICITUD, 'X', 'POR GESTIONAR') seguimiento_tc,
  m.TSOLM_TIPO_SOLICITUD
  from coopcrea.TC_SOLICITUD_MODELO m
  INNER JOIN conf_canal cc ON
  cc.codigo_canal = m.Tsolm_CODIGO_CANAL
  where m.TSOLM_CODIGO_SOCIO = pn_codigo_socio  
  AND m.TSOLM_ESTADO_SOLICITUD = 'X')
  order by  fecha_solicitud desc ;*/
   


end if; 

    IF Pv_tipo_consulta='N' then  --numero_solicitud
      OPEN C_LISTA_SOL_TC FOR
        /*select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTION'
                    else ''
                    end
                    ) seguimiento_tc,
                a.tipo_solicitud
        from tc_solicitud_tc a
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = a.codigo_canal
        where numero_solicitud=pn_numero_solicitud
        and codigo_empresa=Pn_Codigo_Empresa
        order by  a.fecha_solicitud desc;*/
        SELECT  
                a.numero_solicitud, 
                codigo_socio,
              
              ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                from VIMACOOP.pers_personas p
                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = a.codigo_socio 
              ) as nombres,    
              
                decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion','V', 'VINCULADO') as estado,
                a.cupo_solicitado,
                a.cupo_aprobado,
                fecha_solicitud, 
              
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal = a.codigo_sucursal
              ) as descripcion_sucursal,
               
                cc.descripcion_canal as canal,
              ( select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio
              ) as segmentacion,
              
              ( case when ( select count(orden_comentario) 
                            from tc_comentarios_gestion_tc 
                            where numero_solicitud = a.numero_solicitud and rownum < 2 ) > 0 then 'EN GESTION' 
                     else ''
                end
               ) as seguimiento_tc,
                 a.tipo_solicitud,
                 
              --===FLUJO TARJETAS
              (select fecha_comentario
              from tc_comentarios_gestion_tc
              where numero_solicitud = a.numero_solicitud
              and orden_comentario = (select max(orden_comentario) 
                                      from tc_comentarios_gestion_tc
                                      where numero_solicitud = a.numero_solicitud)) fecha_gestion,
                                        
              (select cg.comentario
              from tc_comentarios_gestion_tc cg
              where cg.numero_solicitud = a.numero_solicitud
              and cg.orden_comentario = (select max(orden_comentario) 
                                      from tc_comentarios_gestion_tc
                                      where numero_solicitud = a.numero_solicitud)) observaciones_gestion
              --===FIN FLUJO TARJETAS   
               
        FROM tc_solicitud_tc a
             inner join conf_canal cc on cc.codigo_canal = a.codigo_canal
        WHERE numero_solicitud = pn_numero_solicitud
        AND codigo_empresa     = pn_codigo_empresa;        
        
    end if; 

    IF Pv_tipo_consulta='E' then  --Estados de la TC
     IF  pv_estado_cred = 'ALL' THEN
      IF lv_codigo_rol in('JEF_AGEN') THEN --JEFE DE AGENCIA
              OPEN C_LISTA_SOL_TC FOR
            /*select a.numero_solicitud,codigo_socio,
                   (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                   decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                   a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                   (select segmentacion from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio = a.codigo_socio) segmentacion,
                    (
                        case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                        then 'EN GESTION'
                        else ''
                        end
                    ) seguimiento_tcm,
                    a.tipo_solicitud
            from tc_solicitud_tc a
            INNER JOIN conf_canal cc ON
            cc.codigo_canal = a.codigo_canal
            where estado_cred IN ('P','D','R','N','A','E')
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and codigo_sucursal = pn_codigo_sucursal
            and a.codigo_canal = pn_codigo_canal--4--Solo ventanilla
            and codigo_empresa=Pn_Codigo_Empresa
            UNION all
             (select NULL AS numero_solicitud, m.Tsolm_codigo_socio, 
        (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=m.Tsolm_codigo_socio ) NOMBRES,
        te.TCES_DESCRIPCION, NULL AS cupo_solicitado, NULL AS cupo_aprobado, m.Tsolm_Fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=m.Tsolm_ID_SUCURSAL) descripcion_sucursal,
        cc.descripcion_canal canal, (SELECT DECODE(RATING_CODE,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
        FROM coopcrea.TC_RESULTADO_MODELO
        WHERE (CODIGO_SOCIO , FECHA_REGISTRO) IN (
            SELECT CODIGO_SOCIO , MAX(FECHA_REGISTRO)
            FROM coopcrea.TC_RESULTADO_MODELO
            WHERE CODIGO_SOCIO = m.Tsolm_codigo_socio 
            GROUP BY CODIGO_SOCIO 
        )), DECODE(m.TSOLM_ESTADO_SOLICITUD, 'X', 'POR GESTIONAR') seguimiento_tc,
        m.TSOLM_TIPO_SOLICITUD
        from coopcrea.TC_SOLICITUD_MODELO m
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = m.Tsolm_CODIGO_CANAL
        INNER JOIN COOPCREA.TC_ESTADO te ON m.TSOLM_ESTADO = te.TCES_ESTADO
        WHERE TRUNC(m.Tsolm_Fecha_solicitud) between pd_fecini and Pd_fecFin
        AND m.TSOLM_ESTADO_SOLICITUD = 'X'
        and m.TSOLM_CODIGO_CANAL = pn_codigo_canal
        and m.TSOLM_ID_SUCURSAL = pn_codigo_sucursal)
        order by  fecha_solicitud desc;*/ 
              select  
                      a.numero_solicitud, 
                      codigo_socio,
                                
                    ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                      from VIMACOOP.pers_personas p
                          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                          left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                      where p.codigo_persona = a.codigo_socio 
                    ) as nombres,
                                
                      decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion','V', 'VINCULADO') estado,
                      a.cupo_solicitado,
                      a.cupo_aprobado,
                      fecha_solicitud, 
                                
                    ( select descripcion 
                      from sifv_sucursales 
                      where codigo_sucursal = a.codigo_sucursal
                    ) as descripcion_sucursal,
                                
                      cc.descripcion_canal as canal,
                    ( select segmentacion 
                      from tc_calificacion_equifax
                      where numero_solicitud = a.numero_solicitud
                      and codigo_socio       = a.codigo_socio 
                    ) as segmentacion,
                              
                    ( case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                      then 'EN GESTION'
                      else ''
                      end
                    ) as seguimiento_tc,
                      a.tipo_solicitud,
                      
                    --===FLUJO TARJETAS
                    (select fecha_comentario
                    from tc_comentarios_gestion_tc
                    where numero_solicitud = a.numero_solicitud
                    and orden_comentario = (select max(orden_comentario) 
                                            from tc_comentarios_gestion_tc
                                            where numero_solicitud = a.numero_solicitud)) fecha_gestion,
                                            
                    (select cg.comentario
                    from tc_comentarios_gestion_tc cg
                    where cg.numero_solicitud = a.numero_solicitud
                    and cg.orden_comentario = (select max(orden_comentario) 
                                            from tc_comentarios_gestion_tc
                                            where numero_solicitud = a.numero_solicitud)) observaciones_gestion
                    --===FIN FLUJO TARJETAS  
                              
              from tc_solicitud_tc a
                   inner join conf_canal cc on cc.codigo_canal = a.codigo_canal
              where estado_cred IN ('P','D','R','N','A','E')
              and   trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
              and   codigo_sucursal = pn_codigo_sucursal
              and   a.codigo_canal  = pn_codigo_canal --4--solo ventanilla      
                   
              UNION ALL
              
              (select null as numero_solicitud, 
                      m.tsolm_codigo_socio, 
                    ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                      from VIMACOOP.pers_personas p
                          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                          left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                      where p.codigo_persona = m.tsolm_codigo_socio 
                    ) as nombres,
              
                      te.tces_descripcion, 
                      null as cupo_solicitado, 
                      null as cupo_aprobado, 
                      m.tsolm_fecha_solicitud, 
                           
                    ( select descripcion 
                      from sifv_sucursales 
                      where codigo_sucursal =  m.tsolm_id_sucursal
                    ) as descripcion_sucursal,

                    
                      cc.descripcion_canal as canal, 
                    ( select decode(rating_code,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
                      from coopcrea.tc_resultado_modelo
                      where (codigo_socio , fecha_registro) in ( select codigo_socio , max(fecha_registro)
                                                                 from coopcrea.tc_resultado_modelo
                                                                 where codigo_socio = m.tsolm_codigo_socio 
                                                                 group by codigo_socio )
                    ) , 
                      decode(m.tsolm_estado_solicitud, 'X', 'POR GESTIONAR') as seguimiento_tc,
                      m.tsolm_tipo_solicitud,
                      
                      --===FLUJO TARJETAS
                      null fecha_gestion,
                                                  
                      '' observaciones_gestion
                      --===FIN FLUJO TARJETAS
               from coopcrea.tc_solicitud_modelo m
                    inner join conf_canal cc on cc.codigo_canal = m.tsolm_codigo_canal
                    inner join coopcrea.tc_estado te on m.tsolm_estado = te.tces_estado
               where trunc(m.tsolm_fecha_solicitud) between pd_fecini and pd_fecfin
               and   m.tsolm_estado_solicitud = 'X'
               and   m.tsolm_codigo_canal     = pn_codigo_canal
               and   m.tsolm_id_sucursal      = pn_codigo_sucursal
              )
              order by fecha_solicitud desc;        
      ELSE 
              OPEN C_LISTA_SOL_TC FOR
          /*select a.numero_solicitud,codigo_socio,
                 (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                 decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                 a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                 (select segmentacion from tc_calificacion_equifax
                  where numero_solicitud = a.numero_solicitud
                  and codigo_socio = a.codigo_socio) segmentacion,
                  (
                      case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                      then 'EN GESTION'
                      else ''
                      end
                      ) seguimiento_tc,
                  a.tipo_solicitud
          from tc_solicitud_tc a
          INNER JOIN conf_canal cc ON
          cc.codigo_canal = a.codigo_canal
          where estado_cred IN ('P','D','R','N','A','E') 
          and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
          and a.codigo_canal = pn_codigo_canal
          and codigo_empresa=Pn_Codigo_Empresa
          UNION all
             (select NULL AS numero_solicitud, m.Tsolm_codigo_socio, 
        (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=m.Tsolm_codigo_socio ) NOMBRES,
        te.TCES_DESCRIPCION, NULL AS cupo_solicitado, NULL AS cupo_aprobado, m.Tsolm_Fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=m.Tsolm_ID_SUCURSAL) descripcion_sucursal,
        cc.descripcion_canal canal, (SELECT DECODE(RATING_CODE,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
        FROM coopcrea.TC_RESULTADO_MODELO
        WHERE (CODIGO_SOCIO , FECHA_REGISTRO) IN (
            SELECT CODIGO_SOCIO , MAX(FECHA_REGISTRO)
            FROM coopcrea.TC_RESULTADO_MODELO
            WHERE CODIGO_SOCIO = m.Tsolm_codigo_socio 
            GROUP BY CODIGO_SOCIO 
        )), DECODE(m.TSOLM_ESTADO_SOLICITUD, 'X', 'POR GESTIONAR') seguimiento_tc,
        m.TSOLM_TIPO_SOLICITUD      
        from coopcrea.TC_SOLICITUD_MODELO m
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = m.Tsolm_CODIGO_CANAL
        INNER JOIN COOPCREA.TC_ESTADO te ON m.TSOLM_ESTADO = te.TCES_ESTADO
        WHERE TRUNC(m.Tsolm_Fecha_solicitud) between pd_fecini and Pd_fecFin
        AND m.TSOLM_ESTADO_SOLICITUD = 'X'
        and m.TSOLM_CODIGO_CANAL = pn_codigo_canal)
        order by  fecha_solicitud desc ;*/ 
            SELECT  
                    a.numero_solicitud, 
                    codigo_socio,

                  ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                    from VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    where p.codigo_persona = a.codigo_socio 
                  ) as nombres,    
                  
                    decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion','V', 'VINCULADO') as estado,
                    a.cupo_solicitado,
                    a.cupo_aprobado,
                    fecha_solicitud, 
                  
                  ( select descripcion 
                    from sifv_sucursales 
                    where codigo_sucursal = a.codigo_sucursal
                  ) as descripcion_sucursal,
                  
                    cc.descripcion_canal as canal,
                  ( select segmentacion 
                    from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio       = a.codigo_socio 
                  ) as segmentacion,
                  
                  ( case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTION'
                    else ''
                    end
                  ) as seguimiento_tc,
                    a.tipo_solicitud,
                    
                    --===FLUJO TARJETAS
                    (select fecha_comentario
                    from tc_comentarios_gestion_tc
                    where numero_solicitud = a.numero_solicitud
                    and orden_comentario = (select max(orden_comentario) 
                                            from tc_comentarios_gestion_tc
                                            where numero_solicitud = a.numero_solicitud)) fecha_gestion,
                                            
                    (select cg.comentario
                    from tc_comentarios_gestion_tc cg
                    where cg.numero_solicitud = a.numero_solicitud
                    and cg.orden_comentario = (select max(orden_comentario) 
                                            from tc_comentarios_gestion_tc
                                            where numero_solicitud = a.numero_solicitud)) observaciones_gestion
                    --===FIN FLUJO TARJETAS  
            from tc_solicitud_tc a
                 inner join conf_canal cc on cc.codigo_canal = a.codigo_canal
            where estado_cred IN ('P','D','R','N','A','E')
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and codigo_sucursal = pn_codigo_sucursal
            and a.codigo_canal = pn_codigo_canal
           
            UNION ALL
           
            (select   null as numero_solicitud, 
                      m.tsolm_codigo_socio, 
                    
                    ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                      from VIMACOOP.pers_personas p
                          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                          left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                      where p.codigo_persona = m.tsolm_codigo_socio 
                    ) as nombres,
                    
                      te.tces_descripcion, 
                      null as cupo_solicitado, 
                      null as cupo_aprobado, 
                      m.tsolm_fecha_solicitud, 
                    
                    ( select descripcion 
                      from sifv_sucursales 
                      where codigo_sucursal =  m.tsolm_id_sucursal
                    ) as descripcion_sucursal,

                    
                      cc.descripcion_canal as canal, 
                    ( select decode(rating_code,'-1', 'no definido', '0', 'rechazado', '1', 'analista', '2', 'a', '3', 'aa', '4', 'aaa' ) as segmetacion
                      from coopcrea.tc_resultado_modelo
                      where (codigo_socio , fecha_registro) in ( select codigo_socio , max(fecha_registro)
                                                                 from coopcrea.tc_resultado_modelo
                                                                 where codigo_socio = m.tsolm_codigo_socio 
                                                                 group by codigo_socio )
                    ) , 
                      decode(m.tsolm_estado_solicitud, 'x', 'por gestionar') as seguimiento_tc,
                      m.tsolm_tipo_solicitud,
                      
                      --===FLUJO TARJETAS
                      null fecha_gestion,
                                                  
                      '' observaciones_gestion
                      --===FIN FLUJO TARJETAS      
            from coopcrea.tc_solicitud_modelo m
                 inner join conf_canal cc on cc.codigo_canal = m.tsolm_codigo_canal
                 inner join coopcrea.tc_estado te on m.tsolm_estado = te.tces_estado
            where trunc(m.tsolm_fecha_solicitud) between pd_fecini and pd_fecfin
            and   m.tsolm_estado_solicitud = 'x'
            and   m.tsolm_codigo_canal     = pn_codigo_canal
            )
            ORDER BY fecha_solicitud DESC;                     
        
      END IF;
     ELSE
        IF lv_codigo_rol in('JEF_AGEN') THEN --JEFE DE AGENCIA
            OPEN C_LISTA_SOL_TC FOR
            /*select a.numero_solicitud,codigo_socio,
                   (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                   decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                   a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                   (select segmentacion from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio = a.codigo_socio) segmentacion,
                    (
                        case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                        then 'EN GESTION'
                        else ''
                        end
                    ) seguimiento_tc,
                    a.tipo_solicitud
            from tc_solicitud_tc a
            INNER JOIN conf_canal cc ON
            cc.codigo_canal = a.codigo_canal
            where estado_cred = pv_estado_cred
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and codigo_sucursal = pn_codigo_sucursal
            and a.codigo_canal = pn_codigo_canal--4--Solo ventanilla
            and codigo_empresa=Pn_Codigo_Empresa
             UNION all
             (select NULL AS numero_solicitud, m.Tsolm_codigo_socio, 
        (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=m.Tsolm_codigo_socio ) NOMBRES,
        te.TCES_DESCRIPCION, NULL AS cupo_solicitado, NULL AS cupo_aprobado, m.Tsolm_Fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=m.Tsolm_ID_SUCURSAL) descripcion_sucursal,
        cc.descripcion_canal canal, (SELECT DECODE(RATING_CODE,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
        FROM coopcrea.TC_RESULTADO_MODELO
        WHERE (CODIGO_SOCIO , FECHA_REGISTRO) IN (
            SELECT CODIGO_SOCIO , MAX(FECHA_REGISTRO)
            FROM coopcrea.TC_RESULTADO_MODELO
            WHERE CODIGO_SOCIO = m.Tsolm_codigo_socio 
            GROUP BY CODIGO_SOCIO 
        )), 
        DECODE(m.TSOLM_ESTADO_SOLICITUD, 'X', 'POR GESTIONAR') seguimiento_tc,
        m.TSOLM_TIPO_SOLICITUD
        from coopcrea.TC_SOLICITUD_MODELO m
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = m.Tsolm_CODIGO_CANAL
        INNER JOIN COOPCREA.TC_ESTADO te ON m.TSOLM_ESTADO = te.TCES_ESTADO
        WHERE TRUNC(m.Tsolm_Fecha_solicitud) between pd_fecini and Pd_fecFin
        AND m.TSOLM_ESTADO_SOLICITUD = 'X'
        and m.TSOLM_CODIGO_CANAL = pn_codigo_canal
        AND m.TSOLM_ESTADO = pv_estado_cred
        and m.TSOLM_ID_SUCURSAL = pn_codigo_sucursal)
        order by  fecha_solicitud desc ;*/ 
            SELECT  
                    a.numero_solicitud,
                    codigo_socio,
                    
                  ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                    from VIMACOOP.pers_personas p
                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    where p.codigo_persona = a.codigo_socio 
                  ) as nombres,    
                  
                    decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion','V', 'VINCULADO') estado,
                    a.cupo_solicitado,
                    a.cupo_aprobado,
                    fecha_solicitud, 
                    
                  ( select descripcion 
                    from sifv_sucursales 
                    where codigo_sucursal = a.codigo_sucursal
                  ) as descripcion_sucursal,
                  
                    cc.descripcion_canal as canal,
                  ( select segmentacion 
                    from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio       = a.codigo_socio 
                  ) as segmentacion,
                  
                  ( case when ( select count(orden_comentario) 
                                from tc_comentarios_gestion_tc 
                                where numero_solicitud = a.numero_solicitud and rownum < 2 ) > 0 then 'EN GESTION'
                         else '' end
                  ) as seguimiento_tc,
                    a.tipo_solicitud,
                  
                  --===FLUJO TARJETAS
                    (select fecha_comentario
                    from tc_comentarios_gestion_tc
                    where numero_solicitud = a.numero_solicitud
                    and orden_comentario = (select max(orden_comentario) 
                                            from tc_comentarios_gestion_tc
                                            where numero_solicitud = a.numero_solicitud)) fecha_gestion,
                                            
                    (select cg.comentario
                    from tc_comentarios_gestion_tc cg
                    where cg.numero_solicitud = a.numero_solicitud
                    and cg.orden_comentario = (select max(orden_comentario) 
                                            from tc_comentarios_gestion_tc
                                            where numero_solicitud = a.numero_solicitud)) observaciones_gestion
                    --===FIN FLUJO TARJETAS  
            FROM tc_solicitud_tc a
                 inner join conf_canal cc on cc.codigo_canal = a.codigo_canal
            WHERE estado_cred   = pv_estado_cred
            AND trunc(a.fecha_solicitud) between pd_fecini and pd_fecfin
            AND codigo_sucursal = pn_codigo_sucursal
            AND a.codigo_canal  = pn_codigo_canal--4--solo ventanilla
            AND codigo_empresa  = pn_codigo_empresa
            
            UNION ALL
            
            (select  null as numero_solicitud, 
                     m.tsolm_codigo_socio, 
                   ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                     from VIMACOOP.pers_personas p
                          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                          left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                     where p.codigo_persona = m.tsolm_codigo_socio 
                   ) as nombres,
                   
                     te.tces_descripcion, 
                     null as cupo_solicitado, 
                     null as cupo_aprobado, 
                     m.tsolm_fecha_solicitud, 
                   
                  ( select descripcion 
                    from sifv_sucursales 
                    where codigo_sucursal =  m.tsolm_id_sucursal
                  ) as descripcion_sucursal,
                     
                     cc.descripcion_canal as canal, 
                   ( select decode(rating_code,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
                     from coopcrea.tc_resultado_modelo
                     where (codigo_socio , fecha_registro) in ( select codigo_socio , max(fecha_registro)
                                                                from coopcrea.tc_resultado_modelo
                                                                where codigo_socio = m.tsolm_codigo_socio 
                                                                group by codigo_socio )
                   ) , 
                     decode(m.tsolm_estado_solicitud, 'X', 'POR GESTIONAR') seguimiento_tc,
                     m.tsolm_tipo_solicitud,
                     
                     --===FLUJO TARJETAS
                    null fecha_gestion,
                                                
                    '' observaciones_gestion
                    --===FIN FLUJO TARJETAS
            from coopcrea.tc_solicitud_modelo m
                 inner join conf_canal cc on cc.codigo_canal = m.tsolm_codigo_canal
                 inner join coopcrea.tc_estado te on m.tsolm_estado = te.tces_estado
            where trunc(m.tsolm_fecha_solicitud) between pd_fecini and pd_fecfin
            and   m.tsolm_estado_solicitud = 'X'
            and   m.tsolm_codigo_canal     = pn_codigo_canal
            and   m.tsolm_estado           = pv_estado_cred
            and   m.tsolm_id_sucursal      = pn_codigo_sucursal
            )
            ORDER BY fecha_solicitud DESC;
            
      ELSE 
            OPEN C_LISTA_SOL_TC FOR
          /*select a.numero_solicitud,codigo_socio,
                 (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                 decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                 a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                 (select segmentacion from tc_calificacion_equifax
                  where numero_solicitud = a.numero_solicitud
                  and codigo_socio = a.codigo_socio) segmentacion,
                  (
                      case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                      then 'EN GESTION'
                      else ''
                      end
                      ) seguimiento_tc,
                  a.tipo_solicitud
          from tc_solicitud_tc a
          INNER JOIN conf_canal cc ON
          cc.codigo_canal = a.codigo_canal
          where estado_cred = pv_estado_cred 
          and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
          and a.codigo_canal = pn_codigo_canal
          and codigo_empresa=Pn_Codigo_Empresa
           UNION all
             (select NULL AS numero_solicitud, m.Tsolm_codigo_socio, 
        (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=m.Tsolm_codigo_socio ) NOMBRES,
        te.TCES_DESCRIPCION, NULL AS cupo_solicitado, NULL AS cupo_aprobado, m.Tsolm_Fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=m.Tsolm_ID_SUCURSAL) descripcion_sucursal,
        cc.descripcion_canal canal, (SELECT DECODE(RATING_CODE,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
        FROM coopcrea.TC_RESULTADO_MODELO
        WHERE (CODIGO_SOCIO , FECHA_REGISTRO) IN (
            SELECT CODIGO_SOCIO , MAX(FECHA_REGISTRO)
            FROM coopcrea.TC_RESULTADO_MODELO
            WHERE CODIGO_SOCIO = m.Tsolm_codigo_socio 
            GROUP BY CODIGO_SOCIO 
        )), DECODE(m.TSOLM_ESTADO_SOLICITUD, 'X', 'POR GESTIONAR') seguimiento_tc,
        m.TSOLM_TIPO_SOLICITUD
        from coopcrea.TC_SOLICITUD_MODELO m
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = m.Tsolm_CODIGO_CANAL
        INNER JOIN COOPCREA.TC_ESTADO te ON m.TSOLM_ESTADO = te.TCES_ESTADO
        WHERE TRUNC(m.Tsolm_Fecha_solicitud) between pd_fecini and Pd_fecFin
        AND m.TSOLM_ESTADO_SOLICITUD = 'X'
        AND m.TSOLM_ESTADO = pv_estado_cred
        and m.TSOLM_CODIGO_CANAL = pn_codigo_canal)
        order by  fecha_solicitud desc; */
            SELECT  
                    a.numero_solicitud, 
                    codigo_socio,
                    
                  ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                    from VIMACOOP.pers_personas p
                         left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    where p.codigo_persona = a.codigo_socio 
                  ) as nombres,    
                  
                    decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion','V', 'VINCULADO') estado,
                    a.cupo_solicitado,
                    a.cupo_aprobado,
                    fecha_solicitud, 
                    
                  ( select descripcion 
                    from sifv_sucursales 
                    where codigo_sucursal = a.codigo_sucursal
                  ) as descripcion_sucursal,
                  
                    cc.descripcion_canal as canal,
                  ( select segmentacion 
                    from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio       = a.codigo_socio 
                  ) as segmentacion,
                  
                  (                 
                      case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                      then 'EN GESTION'
                      else ''
                      end
                  ) as seguimiento_tc,
                    a.tipo_solicitud,
                  
                  --===FLUJO TARJETAS
                  (select fecha_comentario
                  from tc_comentarios_gestion_tc
                  where numero_solicitud = a.numero_solicitud
                  and orden_comentario = (select max(orden_comentario) 
                                          from tc_comentarios_gestion_tc
                                          where numero_solicitud = a.numero_solicitud)) fecha_gestion,
                                          
                  (select cg.comentario
                  from tc_comentarios_gestion_tc cg
                  where cg.numero_solicitud = a.numero_solicitud
                  and cg.orden_comentario = (select max(orden_comentario) 
                                          from tc_comentarios_gestion_tc
                                          where numero_solicitud = a.numero_solicitud)) observaciones_gestion
                  --===FIN FLUJO TARJETAS
                  
            FROM tc_solicitud_tc a
                 inner join conf_canal cc on cc.codigo_canal = a.codigo_canal
            WHERE estado_cred  = pv_estado_cred 
            AND trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            AND a.codigo_canal = pn_codigo_canal
            AND codigo_empresa = Pn_Codigo_Empresa   
                  
            UNION all
            
            (select  null as numero_solicitud, 
                     m.tsolm_codigo_socio, 
                   ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                     from VIMACOOP.pers_personas p
                          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                          left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                     where p.codigo_persona = m.tsolm_codigo_socio 
                   ) as nombres,
                     
                     te.tces_descripcion, 
                     null as cupo_solicitado, 
                     null as cupo_aprobado, 
                     m.tsolm_fecha_solicitud, 
                   
                   ( select descripcion 
                     from sifv_sucursales 
                     where codigo_sucursal =  m.tsolm_id_sucursal
                   ) as descripcion_sucursal,

                     cc.descripcion_canal as canal, 
                   ( select decode(rating_code,'-1', 'NO DEFINIDO', '0', 'RECHAZADO', '1', 'ANALISTA', '2', 'A', '3', 'AA', '4', 'AAA') segmetacion
                     from coopcrea.tc_resultado_modelo
                     where (codigo_socio , fecha_registro) in ( select codigo_socio , max(fecha_registro)
                                                                from coopcrea.tc_resultado_modelo
                                                                where codigo_socio = m.tsolm_codigo_socio 
                                                                group by codigo_socio ) 
                   ) , 
                     decode(m.tsolm_estado_solicitud, 'X', 'POR GESTIONAR') as seguimiento_tc,
                     m.tsolm_tipo_solicitud,

				    --===FLUJO TARJETAS
                    null fecha_gestion,
                                                
                    '' observaciones_gestion
                    --===FIN FLUJO TARJETAS
            from coopcrea.tc_solicitud_modelo m
                 inner join conf_canal cc on cc.codigo_canal = m.tsolm_codigo_canal
                 inner join coopcrea.tc_estado te on m.tsolm_estado = te.tces_estado
            where trunc(m.tsolm_fecha_solicitud) between pd_fecini and pd_fecfin
            and   m.tsolm_estado_solicitud = 'X'
            and   m.tsolm_estado           = pv_estado_cred
            and   m.tsolm_codigo_canal     = pn_codigo_canal
            )
            ORDER BY fecha_solicitud DESC;
      END IF;
     END IF;
    END IF; --Fin Busqueda por Estado

    --sirve solo para la entrega de la tarjeta
    IF Pv_tipo_consulta='ETC' then  --entrega de la TC
      OPEN C_LISTA_SOL_TC FOR
        /*select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTION'
                    else ''
                    end
                    ) seguimiento_tc,
                a.tipo_solicitud
        from tc_solicitud_tc a
        where estado_cred='A'
        and codigo_empresa=Pn_Codigo_Empresa
        order by  a.fecha_solicitud desc;*/
        SELECT  
                a.numero_solicitud,
                codigo_socio,
                
              ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres||' '||pnn.razon_social
                from VIMACOOP.pers_personas p
                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                where p.codigo_persona = a.codigo_socio 
              ) as nombres,    
              
                decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion','V', 'VINCULADO') estado,
                a.cupo_solicitado, 
                a.cupo_aprobado, 
                fecha_solicitud, 
                
              ( select descripcion 
                from sifv_sucursales 
                where codigo_sucursal = a.codigo_sucursal
              ) as descripcion_sucursal,
              
              ( select segmentacion 
                from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio       = a.codigo_socio
              ) as segmentacion,
              
              ( case when ( select count(orden_comentario) 
                            from tc_comentarios_gestion_tc 
                            where numero_solicitud = a.numero_solicitud 
                            and rownum < 2) > 0 then 'EN GESTION'
                     else '' end
              ) as seguimiento_tc,
                a.tipo_solicitud
        FROM tc_solicitud_tc a
        WHERE estado_cred  = 'A'
        AND codigo_empresa = pn_codigo_empresa
        ORDER BY a.fecha_solicitud DESC;         
        
    end if; 

  END P_BUSCA_SOLICTUD_TC;
  --===================================================================
  --===================================================================

  PROCEDURE P_DATOS_APROB_CAPTEC (Pn_Codigo_Empresa    in number,
                                  Pn_codigo_socio      in number,
                                  Pn_Numero_Solicitud  in number,
                                  Pv_Estado_cred       in varchar2,
                                  C_DAT_APROB_CAPTEC   out ref_cursor)
  IS
  BEGIN
    OPEN C_DAT_APROB_CAPTEC FOR
      /*select bin, cupo_solicitado, cupo_aprobado, tipo_cobro forma_pago,
                  tipo_pago modo_debito,2 VENDEDOR,'00' afinidad,
                  cuen_numero_cuenta,
                  (SELECT codigo_cliente_captec
		FROM (
		 SELECT codigo_cliente_captec,
		        ROW_NUMBER() OVER (PARTITION BY CODIGO_SOCIO ORDER BY FECHA_SISTEMA DESC) AS rn
		 FROM tc_solicitud
		 WHERE CODIGO_SOCIO = Pn_codigo_socio
		)
		
		WHERE rn = 1) codigo_cliente_captec,
                  (select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
                  nombre_plastico,
                  (select mcli_numero_id from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) identificacion,
                  a.codigo_usuario_ejecutivo,
                  (select trim(usu_telefono) from sifv_usuarios_sistema where codigo_usuario = a.codigo_usuario_ejecutivo) usu_celular,
                  a.tipo_solicitud
      from tc_solicitud_tc a
      where codigo_socio=Pn_codigo_socio
      and numero_solicitud=Pn_Numero_Solicitud
      and estado_cred=Pv_Estado_cred
      and codigo_empresa=Pn_Codigo_Empresa;*/
      SELECT bin, 
             cupo_solicitado, 
             cupo_aprobado, 
             tipo_cobro as forma_pago,
             tipo_pago  as modo_debito,
             2          as vendedor,
             '00'       as afinidad,
             cuen_numero_cuenta,
           ( select codigo_cliente_captec
             from ( select codigo_cliente_captec,
                           row_number() over (partition by codigo_socio order by fecha_sistema desc) as rn
                    from tc_solicitud
                    where codigo_socio = pn_codigo_socio )
             where rn = 1
           ) as codigo_cliente_captec,
           
           ( select modelo_tarjeta 
             from tc_calificacion_equifax 
             where codigo_socio     = a.codigo_socio 
             and   numero_solicitud = a.numero_solicitud
           ) as marca,
             
             nombre_plastico,
           ( select p.numero_identificacion
             from VIMACOOP.pers_personas p
                  left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
             where p.codigo_persona = a.codigo_socio 
           ) as identificacion,
             
             a.codigo_usuario_ejecutivo,
           ( select trim(usu_telefono) 
             from sifv_usuarios_sistema 
             where codigo_usuario = a.codigo_usuario_ejecutivo
           ) as usu_celular,
             a.tipo_solicitud
             
      FROM  tc_solicitud_tc a
      WHERE codigo_socio     = pn_codigo_socio
      AND   numero_solicitud = pn_numero_solicitud
      AND   estado_cred      = pv_estado_cred
      AND   codigo_empresa   = pn_codigo_empresa;      

  END P_DATOS_APROB_CAPTEC;   

  --===================================================================
  --===================================================================

  PROCEDURE P_LISTA_TC_ENTREGA (Pn_Codigo_Empresa   in number,
                                Pn_codigo_socio     in number,
                                Pv_Nombres          in varchar2,
                                Pv_Identificacion   in varchar2,
                                Pn_Codigo_Sucursal  in number,
                                Pv_tipo_consulta    in varchar2, --N=nombres, C=Codigo_socio, I=identificacion, S=sucursal, T=todos
                                C_LISTA_TC_ENTREGA  out ref_cursor)
  IS
  BEGIN
    IF Pv_tipo_consulta = 'NO' THEN --nombres
      OPEN C_LISTA_TC_ENTREGA FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta, b.email
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            and b.estado_cred = 'A'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        where upper(nombres) like '(%'||UPPER(Pv_Nombres)||'%)';*/
        SELECT * FROM (
                       select  id_numero_tarjeta, 
                               b.codigo_socio, 
                               b.numero_solicitud,
                               
                             ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
                                      else pnn.razon_social end 
                               from VIMACOOP.pers_personas p
                                   left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                   left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                               where p.codigo_persona = a.codigo_socio 
                             ) as nombres,
                             
                               b.codigo_sucursal,
                             
                             ( select descripcion 
                               from sifv_sucursales 
                               where codigo_sucursal = b.codigo_sucursal
                             ) as descripcion_sucursal,                             
                               b.cupo_aprobado, 
                               b.lugar_direccion,
                               b.direccion,
                               decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico,
                               b.cuen_numero_cuenta, 
                               b.email
                               
                        from tc_tarjetas_activas a, tc_solicitud_tc b
                        where a.codigo_socio = b.codigo_socio
                        and a.codigo_empresa = b.codigo_empresa
                        and a.estado_tarjeta = 0
                        and b.estado_cred    = 'A'
                        and a.codigo_empresa = Pn_Codigo_Empresa
                      )
        WHERE upper(nombres) LIKE UPPER('%'||Pv_Nombres||'%');       
        
    END IF;

    IF Pv_tipo_consulta = 'CO' THEN --codigo_socio
      OPEN C_LISTA_TC_ENTREGA FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta, b.email
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            and b.estado_cred = 'A'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        where codigo_socio=Pn_codigo_socio;*/
        SELECT * FROM (
                         select   id_numero_tarjeta, 
                                  b.codigo_socio, 
                                  b.numero_solicitud,
                                
                                ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
                                         else pnn.razon_social end 
                                  from VIMACOOP.pers_personas p
                                      left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                      left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                  where p.codigo_persona = a.codigo_socio 
                                ) as nombres,
                                
                                  b.codigo_sucursal,

                                ( select descripcion 
                                  from sifv_sucursales 
                                  where codigo_sucursal = b.codigo_sucursal
                                ) as descripcion_sucursal,                                
                                 b.cupo_aprobado, 
                                 b.lugar_direccion,
                                 b.direccion, 
                                 decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico, 
                                 b.cuen_numero_cuenta, 
                                 b.email
                                 
                         from tc_tarjetas_activas a,tc_solicitud_tc b
                         where a.codigo_socio = b.codigo_socio
                         and a.codigo_empresa = b.codigo_empresa
                         and a.estado_tarjeta = 0
                         and b.estado_cred = 'A'
                         and a.codigo_empresa=Pn_Codigo_Empresa
                      )
        WHERE codigo_socio = Pn_codigo_socio;         
        
    END IF;

    IF Pv_tipo_consulta = 'CE' THEN  --identificacion
      OPEN C_LISTA_TC_ENTREGA FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta, b.email,
                   (select mcli_numero_id from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) identificacion
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            and b.estado_cred = 'A'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        where identificacion=Pv_Identificacion;*/
        SELECT * FROM (
                        select  
                                  id_numero_tarjeta, 
                                  b.codigo_socio, 
                                  b.numero_solicitud,
                                
                                ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                         else pnn.razon_social end 
                                  from VIMACOOP.pers_personas p
                                       left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                       left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                  where p.codigo_persona = a.codigo_socio 
                                ) as nombres,
                                
                                  b.codigo_sucursal,

                                ( select descripcion 
                                  from sifv_sucursales 
                                  where codigo_sucursal = b.codigo_sucursal
                                ) as descripcion_sucursal,                               
                                  b.cupo_aprobado, 
                                  b.lugar_direccion,
                                  b.direccion,
                                  decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico,
                                  b.cuen_numero_cuenta, 
                                  b.email,
                                 
                                 ( select p.numero_identificacion
                                   from VIMACOOP.pers_personas p
                                       left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                       left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                   where p.codigo_persona = a.codigo_socio ) as identificacion

                        from  tc_tarjetas_activas a,tc_solicitud_tc b
                        where a.codigo_socio   = b.codigo_socio
                        and   a.codigo_empresa = b.codigo_empresa
                        and   a.estado_tarjeta = 0
                        and   b.estado_cred    = 'A'
                        and   a.codigo_empresa = Pn_Codigo_Empresa
                      )
        WHERE identificacion = Pv_Identificacion;         
    END IF;

    IF Pv_tipo_consulta = 'SU' THEN  --sucursal
      OPEN C_LISTA_TC_ENTREGA FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta, b.email
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            and b.estado_cred = 'A'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        where codigo_sucursal=Pn_Codigo_Sucursal
        order by nombres;*/
        SELECT * FROM (
                        select  
                                id_numero_tarjeta, 
                                b.codigo_socio, 
                                b.numero_solicitud,
                              
                              ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                       else pnn.razon_social end 
                                from VIMACOOP.pers_personas p
                                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                where p.codigo_persona = a.codigo_socio 
                              ) as nombres,
                              
                                b.codigo_sucursal,

                              ( select descripcion 
                                from sifv_sucursales 
                                where codigo_sucursal = b.codigo_sucursal
                              ) as descripcion_sucursal,                              
                                b.cupo_aprobado, 
                                b.lugar_direccion,
                                b.direccion,
                                decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico,
                                b.cuen_numero_cuenta, 
                                b.email
                        from tc_tarjetas_activas a,tc_solicitud_tc b
                        where a.codigo_socio = b.codigo_socio
                        and a.codigo_empresa = b.codigo_empresa
                        and a.estado_tarjeta = 0
                        and b.estado_cred    = 'A'
                        and a.codigo_empresa = Pn_Codigo_Empresa
                      )
        WHERE codigo_sucursal = Pn_Codigo_Sucursal
        ORDER BY nombres;        
        
    END IF;

    IF Pv_tipo_consulta = 'TO' THEN  --todos
      OPEN C_LISTA_TC_ENTREGA FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta, b.email
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            and b.estado_cred = 'A'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        order by codigo_sucursal,nombres;*/
        SELECT * FROM (
                        select  
                                id_numero_tarjeta, 
                                b.codigo_socio, 
                                b.numero_solicitud,
                              
                              ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                       else pnn.razon_social end 
                                from VIMACOOP.pers_personas p
                                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                where p.codigo_persona = a.codigo_socio 
                              ) as nombres,
                              
                                b.codigo_sucursal,

                              ( select descripcion 
                                from sifv_sucursales 
                                where codigo_sucursal = b.codigo_sucursal
                              ) as descripcion_sucursal,                              
                                b.cupo_aprobado, 
                                b.lugar_direccion,
                                b.direccion,
                                decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico,
                                b.cuen_numero_cuenta, 
                                b.email
                                
                        from  tc_tarjetas_activas a,tc_solicitud_tc b
                        where a.codigo_socio   = b.codigo_socio
                        and   a.codigo_empresa = b.codigo_empresa
                        and   a.estado_tarjeta = 0
                        and   b.estado_cred    = 'A'
                        and   a.codigo_empresa = Pn_Codigo_Empresa
                     )
        ORDER BY codigo_sucursal, nombres;          
        
    END IF;

  END P_LISTA_TC_ENTREGA;  

  --===================================================================
  --===================================================================
  --PROCEDIMIENTO PARA ENTREGA DE TARJETA Y PONER ESTADO DE TARJETA ACTIVA
  
  PROCEDURE P_GRABA_ENTREGA_TC ( Pn_Codigo_Empresa     in number,
                                    Pn_Codigo_Socio       in number,
                                    Pn_Numero_Solicitud   in number,
                                    Pn_codigo_usuario_mod in number,
                                    Pv_CodigoError        out varchar2)
  IS
       ln_existe_docusoli        number:=0;
       ln_existe_docucont        number:=0;
  BEGIN
    begin
      select count(*)
      into ln_existe_docusoli
      from imagenes.DOCU_IMAGENES
      where codigo_socio=Pn_Codigo_Socio
      and codigo_documento=174
      and codigo_opcion='TAR_SOLI_TARJETA'
      and fecha_carga=(
      select max(fecha_carga)
      from imagenes.DOCU_IMAGENES 
      where codigo_socio=Pn_Codigo_Socio
      and codigo_documento=174
      and codigo_opcion='TAR_SOLI_TARJETA');
    exception when others then
      Pv_CodigoError:='Error al momento de verificar el documento de solicitud: ' || sqlerrm;
      return;
    end;
    
    /*if ln_existe_documento = 0 then
      Pv_CodigoError:='Tiene que digitalizar la solicitud de tarjeta de credito.';
      return;
    end if;*/
    
    --ln_existe_documento:=0;
    /*begin
      select count(*)
      into ln_existe_docucont
      from imagenes.DOCU_IMAGENES
      where codigo_socio=Pn_Codigo_Socio
      and codigo_documento=175
      and codigo_opcion='TAR_SOLI_TARJETA'
      and fecha_carga=(
      select max(fecha_carga)
      from imagenes.DOCU_IMAGENES 
      where codigo_socio=Pn_Codigo_Socio
      and codigo_documento=175
      and codigo_opcion='TAR_SOLI_TARJETA');
    exception when others then
      Pv_CodigoError:='Error al momento de verificar el documento de contrato: ' || sqlerrm;
      return;
    end;*/
    --ln_existe_docucont = 0
    if ln_existe_docusoli = 0 then
      Pv_CodigoError:='Tiene que digitalizar la solicitud de la tarjeta de credito';
      return;
    end if;
    
    
    update tc_solicitud_tc set estado_cred='E'
    where codigo_socio=Pn_Codigo_Socio 
    and numero_solicitud=Pn_Numero_Solicitud
    and estado_cred='A'
    and codigo_empresa=Pn_Codigo_Empresa;
    

    insert into tc_estados_solicitud_tc values
      (Pn_codigo_empresa, Pn_codigo_socio, Pn_numero_solicitud, 'E', 
       'TARJETA ENTREGADA', Pn_codigo_usuario_mod, sysdate,'EN');

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_GRABA_ENTREGA_TC;

  --===================================================================
  --===================================================================
  
  PROCEDURE P_NOMBRE_ARCHIVOS_FTP ( pn_codigo_archivo     in  number,
                                    c_archivos            out ref_cursor,
                                    Pv_CodigoError        out varchar2)
  IS

  BEGIN
    OPEN c_archivos FOR
      select * 
      from TC_NOMBRE_ARCHIVOS_FTP
      where codigo_archivo = pn_codigo_archivo;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_NOMBRE_ARCHIVOS_FTP;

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
                                          Pv_CodigoError            out varchar2)
  IS

  BEGIN
    insert into TC_TRANSA_REGISTRA_TC
    values( pn_num_registro,--        NUMBER not null,
            pd_fecha_proceso,--       DATE not null,
            pv_id_tarjeta,--          VARCHAR2(100) not null,
            pv_nombres,--             VARCHAR2(100) not null,
            pv_identificacion,--      VARCHAR2(20) not null,
            pv_tipo_identificacion,-- VARCHAR2(3) not null,
            pv_e_mail,--              VARCHAR2(50) not null,
            pv_direccion,--           VARCHAR2(100) not null,
            pv_telefono,--            VARCHAR2(20) not null,
            pn_codigo_transaccion,--  NUMBER(15) not null,
            pv_desc_transaccion,--    VARCHAR2(100) not null,
            pn_total_transaccion,--   NUMBER(16,2) not null,
            pn_base_impuesto,--       NUMBER(16,2) not null,
            pn_iva,--                 NUMBER(16,2) not null,
            pv_estado,--              VARCHAR2(1) not null
            sysdate, --fecha_sistema       DATE
            null
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception GUARDAR INFORMACION: '||sqlerrm;
  END P_GRABA_TC_FACTURACION_ELEC;

  --===================================================================
  --===================================================================

  PROCEDURE P_LISTA_SUCURSALES (Pn_codigo_Empresa    in number,
                                c_sucursal           out ref_cursor)
  IS
  BEGIN
      OPEN c_sucursal FOR
        select * from (
        select codigo_sucursal, descripcion 
        from sifv_sucursales
        where codigo_sucursal not in(15, 16, 17,0)
        and codigo_empresa = Pn_codigo_Empresa
        --order by codigo_sucursal
        union all
        select 0 codigo_sucursal, '--seleccionar--' descripcion from dual)
        order by codigo_sucursal;
               
       
  END P_LISTA_SUCURSALES;  

  --===================================================================
  --===================================================================
  
  PROCEDURE P_SECUENCIA_ARCHIVOS (C_SECUENCIA               out ref_cursor, 
                                  Pv_CodigoError            out varchar2)
  IS

  BEGIN
    OPEN C_SECUENCIA FOR
      select SEQ_ARCHIVOS_TC.Nextval SECUENCIA
      from dual;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception SECUENCIA ARCHIVOS: '||sqlerrm;
  END P_SECUENCIA_ARCHIVOS;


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
                                Pv_CodigoError          out varchar2)
  IS
  BEGIN
    insert into TC_TCR1005_REP_DIARIO_DATOS
    values( pv_empresa,--           VARCHAR2(50),
            pv_tipo_bin,--          VARCHAR2(20),
            pv_moneda,--            VARCHAR2(20),
            pn_bin,--               NUMBER,
            pn_transcode,--         NUMBER,
            pv_descrip_transcode,-- VARCHAR2(50),
            pv_descripcion,--       VARCHAR2(50),
            pv_usuario,--           VARCAHR2(50)
            pn_lote,--              NUMBER,
            pv_comercio,--          VARCHAR2(20),
            pv_descr_comercio,--    VARCHAR2(50),
            pn_oficina,--           NUMBER,
            pv_desc_oficina,--      VARCHAR2(20),
            pn_secuencia,--         NUMBER,
            pv_tarjeta,--           VARCHAR2(50),
            pv_fecha_transaccion,-- DATE,
            pn_tipo_trx,--          NUMBER,
            pn_razon_trx,--         NUMBER,
            pv_descr_razon,--       VARCHAR2(50),
            pv_referencia,--        VARCHAR2(20),
            pn_subtotal,--          NUMBER(16,2),
            pn_impuesto,--          NUMBER(16,2),
            pn_propina,--           NUMBER(16,2),
            pn_total,--             NUMBER(16,2),
            pn_comision,--          NUMBER(16,2),
            pn_neto,--              NUMBER(16,2),
            pv_autorizacion,--      VARCHAR2(20),
            pn_tipodiferido,--      NUMBER,
            pn_meses_diferido,--    NUMBER,
            pv_incoming,--          VARCHAR2(10),
            pv_cajeroatm,--         VARCHAR2(20),
            pv_hora,--              VARCHAR2(20),
            pv_categoria,--         VARCHAR2(100),
            sysdate,--fecha_sistema     DATE,
            pn_secuencia_carga, --   NUMBER
            NULL,
            NULL, NULL, NULL
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception GUARDAR INFORMACION TC_TCR1005: '||sqlerrm;
  END P_GRABA_TC_TCR1005;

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
                                Pv_CodigoError              out varchar2)
  IS
  BEGIN
    insert into TC_TCR1049_TABULAR
    values( pn_dias,--                  number,
            pn_marca,--                 number,
            pn_moneda,--                number,
            pn_bin,--                   number,
            pn_oficina,--               number,
            pv_tarjeta,--               varchar2(20),
            pn_xvencer_1_a_30_s,--    number(16,2),
            pn_xvencer_1_a_30_i,--    number(16,2),
            pn_xvencer_1_a_30_c,--    number(16,2),
            pn_xvencer_1_a_30_k,--    number(16,2),
            pn_xvencer_31_a_90_s,--   number(16,2),
            pn_xvencer_31_a_90_i,--   number(16,2),
            pn_xvencer_31_a_90_c,--   number(16,2),
            pn_xvencer_31_a_90_k,--   number(16,2),
            pn_xvencer_91_a_180_s,--  number(16,2),
            pn_xvencer_91_a_180_i,--  number(16,2),
            pn_xvencer_91_a_180_c,--  number(16,2),
            pn_xvencer_91_a_180_k,--  number(16,2),
            pn_xvencer_181_a_360_s,-- number(16,2),
            pn_xvencer_181_a_360_i,-- number(16,2),
            pn_xvencer_181_a_360_c,-- number(16,2),
            pn_xvencer_181_a_360_k,-- number(16,2),
            pn_xvencer_mas_360_s,--   number(16,2),
            pn_xvencer_mas_360_i,--   number(16,2),
            pn_xvencer_mas_360_c,--   number(16,2),
            pn_xvencer_mas_360_k,--   number(16,2),
            pn_vencida_1_a_30_s,--    number(16,2),
            pn_vencida_1_a_30_i,--    number(16,2),
            pn_vencida_1_a_30_c,--    number(16,2),
            pn_vencida_1_a_30_k,--    number(16,2),
            pn_vencida_31_a_90_s,--   number(16,2),
            pn_vencida_31_a_90_i,--   number(16,2),
            pn_vencida_31_a_90_c,--   number(16,2),
            pn_vencida_31_a_90_k,--   number(16,2),
            pn_vencida_91_a_180_s,--  number(16,2),
            pn_vencida_91_a_180_i,--  number(16,2),
            pn_vencida_91_a_180_c,--  number(16,2),
            pn_vencida_91_a_180_k,--  number(16,2),
            pn_vencida_181_a_270_s,-- number(16,2),
            pn_vencida_181_a_270_i,-- number(16,2),
            pn_vencida_181_a_270_c,-- number(16,2),
            pn_vencida_181_a_270_k,-- number(16,2),
            pn_vencida_mas_270_s,--   number(16,2),
            pn_vencida_mas_270_i,--   number(16,2),
            pn_vencida_mas_270_c,--   number(16,2),
            pn_vencida_mas_270_k,--   number(16,2),
            pn_no_geni_1_a_30_s,--    number(16,2),
            pn_no_gei_1_a_30_i,--     number(16,2),
            pn_no_gei_1_a_30_c,--     number(16,2),
            pn_no_gei_1_a_30_k,--     number(16,2),
            pn_no_gei_31_a_90_s,--    number(16,2),
            pn_no_gei_31_a_90_i,--    number(16,2),
            pn_no_gei_31_a_90_c,--    number(16,2),
            pn_no_gei_31_a_90_k,--    number(16,2),
            pn_no_gei_91_a_180_s,--   number(16,2),
            pn_no_gei_91_a_180_i,--   number(16,2),
            pn_no_gei_91_a_180_c,--   number(16,2),
            pn_no_gei_91_a_180_k,--   number(16,2),
            pn_no_gei_181_a_360_s,--  number(16,2),
            pn_no_gei_181_a_360_i,--  number(16,2),
            pn_no_gei_181_a_360_c,--  number(16,2),
            pn_no_gei_181_a_360_k,--  number(16,2),
            pn_no_gei_mas_360_s,--    number(16,2),
            pn_no_gei_mas_360_i,--    number(16,2),
            pn_no_gei_mas_360_c,--    number(16,2),
            pn_no_gei_mas_360_k,--    number(16,2),
            sysdate,-- fecha_sistema         date,
            pn_secuencia_carga, --       number
            pd_fecha_genera,
            null
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception GUARDAR INFORMACION TC_TCR1049: '||sqlerrm;
  END P_GRABA_TC_TCR1049;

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
                                              Pv_CodigoError          out varchar2)
  IS
  BEGIN
    insert into TC_MAESTRO_DIARIO_TRANSAC
     values(pv_tarjeta,--           VARCHAR2(20),
            pv_codigocomercio,--    VARCHAR2(20),
            pv_descripcion,--       VARCHAR2(100),
            pv_fechtrans,--         VARCHAR2(15),
            pn_montototaltrx,--     NUMBER(16,2),
            pv_tipotrx,--           VARCHAR2(20),
            pv_trxrazon,--          VARCHAR2(20),
            pv_trxrazonnumdoc,--    VARCHAR2(100),
            pv_abreviatura,--       VARCHAR2(10) not null,
            pv_numautoriza,--       VARCHAR2(20),
            pv_numcuotaspactadas,-- VARCHAR2(20),
            pn_saldodiferido,--     NUMBER(16,2),
            pv_numcuotascargadas,-- VARCHAR2(10),
            pv_bincapturador,--     VARCHAR2(10),
            pv_tipodiferido,--      VARCHAR2(100),
            pv_monedadestino,--     VARCHAR2(10),
            pv_monedaorigen,--      VARCHAR2(10),
            pv_girocomercio,--      VARCHAR2(100),
            pn_pais,--              NUMBER,
            pv_paisdescripcion,--   VARCHAR2(20),
            pv_ciudaddescripcion,-- VARCHAR2(20),
            pv_posentrymode,--      VARCHAR2(50),
            pn_comisionemisor,--    NUMBER(16,2),
            sysdate,--fecha_sistema     DATE,
            pn_secuencia_carga,--   NUMBER,
            pn_num_registro, --      NUMBER
            null
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception GUARDAR INFORMACION MAESTRO_DIARIO_TRANSAC: '||sqlerrm;
  END P_GRABA_TC_MAESTRO_DIARIO_TRANSAC;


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
                                                pv_tarjetareal_mask          in varchar2,
                                                pv_seguro                    in varchar2,                    
                                                pv_fchactivacion_seguro      in varchar2,
                                                pv_fchcancela_seguro         in varchar2,
                                                pn_saldo_insoluto            in number,
                                                pv_tipotarjeta               in varchar2,
                                                pv_diasprom                  in varchar2,
                                                Pv_CodigoError               out varchar2)
  IS
  BEGIN
    insert into TC_MAESTRO_TARJETAS_CREDITO
    values( pv_fechaproceso,--             VARCHAR2(10),
            pv_afinidad_desc,--            VARCHAR2(20),
            pn_ta_bin,--                   NUMBER,
            pn_ta_cuenta,--                NUMBER,
            pv_ta_tarjeta,--               VARCHAR2(20),
            pv_ta_plnombre1,--             VARCHAR2(50),
            pv_cl_nombrelargo,--           VARCHAR2(50),
            pv_cl_identifica,--            VARCHAR2(13),
            pv_tipoident_desc,--           VARCHAR2(20),
            pv_sexo_desc,--                VARCHAR2(10),
            pv_profesion_desc,--           VARCHAR2(50),
            pv_estadocivil_desc,--         VARCHAR2(10),
            pv_estadostar_desc,--          VARCHAR2(20),
            pv_estadoscta_desc,--          VARCHAR2(20),
            pv_direcciondom,--             VARCHAR2(50),
            pv_direcciontra,--             VARCHAR2(50),
            pv_direccionentec,--           VARCHAR2(50),
            pv_direccionentpl,--           VARCHAR2(50),
            pv_telefonodom,--              VARCHAR2(15),
            pv_telefonotra,--              VARCHAR2(15),
            pv_telefonocel,--              VARCHAR2(10),
            pv_cl_email,--                 VARCHAR2(30),
            pv_ciudaddom,--                VARCHAR2(20),
            pv_ciudadtra,--                VARCHAR2(20),
            pv_ciudadentec,--              VARCHAR2(20),
            pv_ciudadentpl,--              VARCHAR2(20),
            pv_ejecutivocta,--             VARCHAR2(20),
            pv_vendedorcta,--              VARCHAR2(30),
            pv_oficinadesc,--              VARCHAR2(20),
            pv_cuentabancaria,--           VARCHAR2(20),
            pv_formacobro_desc,--          VARCHAR2(20),
            pv_calpagominimo_desc,--       VARCHAR2(20),
            pv_garantenombre,--            VARCHAR2(50),
            pv_garanteidentifica,--        VARCHAR2(13),
            pv_fchactivacion,--            VARCHAR2(10),
            pv_fchnacimie,--               VARCHAR2(10),
            pv_fchprocesocambiobin,--      VARCHAR2(10),
            pv_fchapertura_ta,--           VARCHAR2(10),
            pv_fapertura_ma,--             VARCHAR2(10),
            pv_fechaexpira,--              VARCHAR2(10),
            pv_fchcambioestado_canc,--     VARCHAR2(10),
            pv_fchbloqueo,--               VARCHAR2(10),
            pv_fchcorteactual,--           VARCHAR2(10),
            pv_fchprxpago,--               VARCHAR2(10),
            pn_pagosultfch,--              NUMBER(16,2),
            pv_categoria,--                VARCHAR2(10),
            pv_canalventa,--               VARCHAR2(10),
            pv_ta_nuevatarjeta,--          VARCHAR2(20),
            pn_ms_cuporotativo,--          NUMBER(16,2),
            pn_ms_cupodiferido,--          NUMBER(16,2),
            pn_ms_saldoanterior,--         NUMBER(16,2),
            pn_ms_saldoactual,--           NUMBER(16,2),
            pn_ms_diferidos,--             NUMBER(16,2),
            pn_ms_montosxconfirmar,--      NUMBER(16,2),
            pn_tn_creditodiferido,--       NUMBER(16,2),
            pn_ms_interes,--               NUMBER(16,2),
            pn_ms_pagominimo,--            NUMBER(16,2),
            pn_ms_pagominimotope,--        NUMBER(16,2),
            pn_ms_numpagosvenci,--         NUMBER(16,2),
            pn_ms_monpagosvenci,--         NUMBER(16,2),
            pn_ms_diasvencidos,--          NUMBER(16,2),
            pn_ms_creditos,--              NUMBER(16,2),
            pn_ms_pagos,--                 NUMBER(16,2),
            pn_ms_debitos,--               NUMBER(16,2),
            pn_th_compras_anual,--         NUMBER(16,2),
            pn_th_creditos_anual,--        NUMBER(16,2),
            pn_th_avancesatm_anual,--      NUMBER(16,2),
            pn_th_avances_anual,--         NUMBER(16,2),
            pn_th_debitos_anual,--         NUMBER(16,2),
            pn_ms_compras,--               NUMBER(16,2),
            pn_ms_devoluciones,--          NUMBER(16,2),
            pn_ms_avancesatm,--            NUMBER(16,2),
            pn_ms_avances,--               NUMBER(16,2),
            pn_ms_debitos_tot,--           NUMBER(16,2),
            pn_th_pagos_anual,--           NUMBER(16,2),
            pn_sh_numrefinancia_anual,--   NUMBER(16,2),
            pn_sh_monrefinancia_anual,--   NUMBER(16,2),
            pn_tn_compras_extciclo,--      NUMBER(16,2),
            pn_tn_avances_extciclo,--      NUMBER(16,2),
            pn_tn_avancesatm_extciclo,--   NUMBER(16,2),
            pn_tn_compras_locciclo,--      NUMBER(16,2),
            pn_tn_avancesatm_locciclo,--   NUMBER(16,2),
            pn_ms_autorizaciones,--        NUMBER(16,2),
            pv_ta_princiadicio,--          VARCHAR2(10),
            pv_nacionalidad,--             VARCHAR2(20),
            pv_direcciondom_garante,--     VARCHAR2(50),
            pv_telefonodom_garante,--      VARCHAR2(15),
            pv_telefonotra_garante,--      VARCHAR2(15),
            pv_ciudaddom_garante,--        VARCHAR2(50),
            pv_indicadorvehicular,--       VARCHAR2(5),
            pv_indicadorcasa,--            VARCHAR2(5),
            pv_indicadorterreno,--         VARCHAR2(5),
            pn_ms_diassobregiro,--         NUMBER(16,2),
            pn_ms_sobregiro,--             NUMBER(16,2),
            pn_ms_diasvencidos_premora,--  NUMBER(16,2),
            pn_ms_monpagosvenci_premora,-- NUMBER(16,2),
            pv_fechacambiocupo,--          VARCHAR2(10),
            pv_fchcambioestado,--          VARCHAR2(10),
            pv_fchcambioestado_cta,--      VARCHAR2(10),
            pv_estado_tarjeta,--           VARCHAR2(50),
            pv_estado_cuenta,--            VARCHAR2(50),
            sysdate, --fecha_sistema            DATE,
            pn_secuencia_carga,--          NUMBER,
            pn_num_registro, --             NUMBER
            null,
            pv_tarjetareal_mask,--         VARCHAR2(50),
            pv_seguro,--                   VARCHAR2(20),
            pv_fchactivacion_seguro,--     VARCHAR2(20),
            pv_fchcancela_seguro,-- --        VARCHAR2(20)
            pn_saldo_insoluto,--           NUMBER(16,2),
            pv_tipotarjeta, --              VARCHAR2(20)
            pv_diasprom
          );

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception GUARDAR INFORMACION MAESTRO_TARJETAS_CREDITO: '||sqlerrm;
  END P_GRABA_TC_MAESTRO_TARJETAS_CREDITO;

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
                                             Pv_CodigoError          out varchar2)
  IS
  BEGIN
    if pn_num_registro = 1 then
      delete from TEMP_BC_TARJETAS_CREDITO
      where trunc(fecha_carga) = pd_fecha_carga;
    end if;
  
    insert into TEMP_BC_TARJETAS_CREDITO
    values(pn_cod_segmento,--       NUMBER,
           pn_cuenta_contable,--    NUMBER,
           pv_codigo_operacion,--   VARCHAR2(10),
           pv_fecha_credito,--      VARCHAR2(10),
           pn_cod_moneda,--         NUMBER,
           pn_num_plazo,--          NUMBER,
           pv_tir,--                VARCHAR2(20),
           pv_tea,--                VARCHAR2(20),
           pn_num_operaciones,--    NUMBER,
           pv_num_frec_pago,--      VARCHAR2(40),
           pn_num_reajuste,--       NUMBER,
           pv_valor_principal,--    VARCHAR2(13),
           pv_total_ingresos,--     VARCHAR2(13),
           pv_estado_operacion,--   VARCHAR2(1),
           pv_nivel_estudios,--     VARCHAR2(1),
           pv_cod_cicn,--           VARCHAR2(12),
           pv_dest_finan,--         VARCHAR2(10),
           pn_dest_cred_hipot,--    NUMBER,
           pv_tipo_consumo,--       VARCHAR2(2),
           pv_tipo_garantias,--     VARCHAR2(3),
           pv_valor_vivienda,--     VARCHAR2(13),
           pv_val_cuad_vivien,--    VARCHAR2(13),
           pv_instr_atrav,--        VARCHAR2(2),
           pv_identific,--          VARCHAR2(13),
           pv_tipo_identif,--       VARCHAR2(1),
           pv_clase_presta,--       VARCHAR2(3),
           pv_tasa_referencial,--   CHAR(1),
           pv_cupo_tarj,--          VARCHAR2(13),
           pv_parroquia,--          VARCHAR2(6),
           pv_oficina_concesion,--  VARCHAR2(20),
           pv_destino_geografico,-- VARCHAR2(2),
           pv_encaje,--             VARCHAR2(13),
           pv_genero,--             VARCHAR2(1),
           pv_fecha_nacimiento,--   VARCHAR2(10),
           pv_valor_asociado,--     VARCHAR2(20),
           pv_valor_adicional,--    VARCHAR2(20),
           pd_fecha_carga, --        DATE
           sysdate,--fecha_sistema      DATE,
           pn_secuencia_carga,--    NUMBER,
           pn_num_registro --       NUMBER
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception GUARDAR INFORMACION BC_TARJETAS_CREDITO: '||sqlerrm;
  END P_GRABA_TEMP_BC_TARJETAS_CREDITO;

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
                                              Pv_CodigoError                 out varchar2)
  IS
  BEGIN
    if pn_num_registro = 1 then
      delete from TEMP_C05_TARJETAS_CREDITO
      where trunc(fecha_carga) = pd_fecha_carga;
    end if;  
  
    insert into TEMP_C05_TARJETAS_CREDITO
    values( pv_tipoidentificacionsujeto,-- VARCHAR2(2),
            pv_identificacionsujeto,--     VARCHAR2(15),
            pv_numerotarjeta,--            VARCHAR2(22),
            pv_marcatarjeta,--             VARCHAR2(4),
            pv_clasetarjeta,--             VARCHAR2(4),
            pd_fechaemision,--             DATE,
            pd_fechavencimiento,--         DATE,
            pn_numtarjetasadicionales,--   NUMBER,
            pn_oficinaconcesion,--         INTEGER,
            pv_tipocredito,--              VARCHAR2(2),
            pv_estadoregistro,--           VARCHAR2(2),
            pn_totalingresossujeto,--      NUMBER(16,2),
            pn_totalegresossujeto,--       NUMBER(16,2),
            pd_fecha_carga,--              DATE,
            sysdate,--fecha_sistema            DATE,
            pn_secuencia_carga,--          NUMBER,
            pn_num_registro, --             NUMBER
            null
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception GUARDAR INFORMACION C05_TARJETAS_CREDITO: '||sqlerrm;
  END P_GRABA_TEMP_C05_TARJETAS_CREDITO;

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
                                               Pv_CodigoError                    out varchar2)
  IS
  BEGIN
    if pn_num_registro = 1 then
      delete from TEMP_C06_TARJETAS_CREDITO
      where trunc(fecha_carga) = pd_fecha_carga;
    end if;  
  
    insert into TEMP_C06_TARJETAS_CREDITO
    values(pv_tipoidentificacionsujeto,--   VARCHAR2(1),
           pv_identificacionsujeto,--       VARCHAR2(15),
           pv_numerotarjeta,--              VARCHAR2(30),
           pn_cupotarjeta,--                NUMBER,
           pn_capitalconsumo,--             NUMBER,
           pn_tasaefectivaanual,--          NUMBER,
           pv_estadooperacion,--            VARCHAR2(3),
           pv_formapago,--                  VARCHAR2(8),
           pn_capitalvencer1_30,--          NUMBER,
           pn_capitalvencer31_90,--         NUMBER,
           pn_capitalvencer91_180,--        NUMBER,
           pn_capitalvencer181_360,--       NUMBER,
           pn_capitalvencermas360,--        NUMBER,
           pn_costooperativovencer,--       NUMBER,
           pn_valornodevintereses1_30,--    NUMBER,
           pn_valornodevintereses31_90,--   NUMBER,
           pn_valornodevintereses91_180,--  NUMBER,
           pn_valornodevintereses181_360,-- NUMBER,
           pn_valornodevinteresesmas360,--  NUMBER,
           pn_capitalvencido1_30,--         NUMBER,
           pn_capitalvencido31_90,--        NUMBER,
           pn_capitalvencido91_180,--       NUMBER,
           pn_capitalvencido181_360,--      NUMBER,
           pn_capitalvencidomas360,--       NUMBER,
           pn_capitalvencido181_270,--      NUMBER,
           pn_capitalvencidomas270,--       NUMBER,
           pn_saldototal,--                 NUMBER,
           pv_formacancelacion,--           VARCHAR2(2),
           pn_interesvencido1_30,--         NUMBER,
           pn_interesvencido31_60,--        NUMBER,
           pn_interesvencido61_90,--        NUMBER,
           pn_interesvencido91_180,--       NUMBER,
           pn_interesvencido181_270,--      NUMBER,
           pn_interesvencidomas270,--       NUMBER,
           pn_totalcostoopervencidos,--     NUMBER,
           pn_interessobremora,--           NUMBER,
           pn_valordemandajudicial,--       NUMBER,
           pn_carteracastigada,--           NUMBER,
           pv_objetofideicomiso,--          VARCHAR2,
           pv_origenoperacion,--            VARCHAR2(2),
           pv_tipooperacion,--              VARCHAR2(8),
           pd_fecha_carga,--                DATE,
           sysdate,--fecha_sistema              DATE,
           pn_secuencia_carga,--            NUMBER,
           pn_num_registro, --               NUMBER
           null
        );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception GUARDAR INFORMACION C06_TARJETAS_CREDITO: '||sqlerrm;
  END P_GRABA_TEMP_C06_TARJETAS_CREDITO;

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
                                              Pv_CodigoError                 out varchar2)
  IS
  BEGIN
    if pn_num_registro = 1 then
      delete from TEMP_C07_TARJETAS_CREDITO
      where trunc(fecha_carga) = pd_fecha_carga;
    end if;  
  
    insert into TEMP_C07_TARJETAS_CREDITO
    values( pv_tipoidentificacionsujeto,-- VARCHAR2(2),
            pv_identificacionsujeto,--     VARCHAR2(15),
            pv_numerotarjeta,--            VARCHAR2(40),
            pn_diasmorosidad,--            NUMBER,
            pv_calificacion,--             VARCHAR2(4),
            pv_calificacionhomologada,--   VARCHAR2(4),
            pn_provisionespecifica,--      NUMBER,
            pn_provisionconstituida,--     NUMBER,
            pn_valorminimopagar,--         NUMBER,
            pn_valorpagado,--              NUMBER,
            pd_fecha_carga,--              DATE,
            sysdate,
            pn_secuencia_carga,--          NUMBER,
            pn_num_registro, --             NUMBER
            null
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception GUARDAR INFORMACION C07_TARJETAS_CREDITO: '||sqlerrm;
  END P_GRABA_TEMP_C07_TARJETAS_CREDITO;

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
                                 Pv_CodigoError              out varchar2)
  IS
  BEGIN
  insert into TC_TRX_SOLCA
  values(pd_fecha_recaudacion,--     DATE,
         pv_numero_tarjeta_cred,--   VARCHAR2(20),
         pv_numero_identificacion,-- VARCHAR2(13),
         pv_razon_social,--          VARCHAR2(200),
         pv_tipo_credito,--          VARCHAR2(50),
         pn_base_imponible,--        NUMBER(16,2),
         pn_valor_recaudado,--       NUMBER(16,2),
         pn_plazo,--                 NUMBER,
         sysdate,--fecha_sistema         DATE,
         pn_secuencia_carga, --       NUMBER
         pn_num_registro, --          NUMBER
         null
         );

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD GUARDAR TRX SOLCA: '||sqlerrm;
  END P_GRABA_TC_TRX_SOLCA;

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
                                      Pv_CodigoError             out varchar2)
  IS
  BEGIN
  insert into TC_MADURACION_DETALLE
  values( pn_moneda,--               NUMBER,
          pv_oficina,--              VARCHAR2(50),
          pv_tarjeta,--              VARCHAR2(30),
          pv_fecha_trx,--            VARCHAR2(30),
          pn_xvencer_60_a_30,--      NUMBER(16,2),
          pn_xvencer_120_a_90,--     NUMBER(16,2),
          pn_xvencer_210_a_180,--    NUMBER(16,2),
          pn_xvencer_360m_a_360,--   NUMBER(16,2),
          pn_no_genint_60_a_30,--    NUMBER(16,2),
          pn_no_genint_120_a_90,--   NUMBER(16,2),
          pn_no_genint_210_a_180,--  NUMBER(16,2),
          pn_no_genint_360m_a_360,-- NUMBER(16,2),
          sysdate,--fecha_sistema        DATE,
          pn_secuencia_carga,--      NUMBER,
          pn_num_registro, --         NUMBER
          null
        );

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD GUARDAR MADURACION DETALLE: '||sqlerrm;
  END P_GRABA_TC_MADURACION_DET;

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
                                          Pv_CodigoError           out varchar2)
  IS
  BEGIN
  insert into TC_PRECANCELACION_DETALLE
  values( pn_moneda,--              NUMBER,
          pv_oficina,--             VARCHAR2(50),
          pv_tarjeta,--             VARCHAR2(30),
          pv_fecha_trx,--           VARCHAR2(30),
          pn_xvencer_1_a_30_s,--    NUMBER(16,2),
          pn_xvencer_31_a_90_s,--   NUMBER(16,2),
          pn_xvencer_91_a_180_s,--  NUMBER(16,2),
          pn_xvencer_181_a_360_s,-- NUMBER(16,2),
          pn_xvencer_mas_360m_s,--  NUMBER(16,2),
          pn_nogenin_1_a_30_s,--    NUMBER(16,2),
          pn_nogenin_31_a_90_s,--   NUMBER(16,2),
          pn_nogenin_91_a_180_s,--  NUMBER(16,2),
          pn_nogenin_181_a_360_s,-- NUMBER(16,2),
          pn_nogenin_mas_360m_s,--  NUMBER(16,2),
          pn_saldo_cancela,--       NUMBER(16,2),
          sysdate, --fecha_sistema       DATE,
          pn_secuencia_carga,--     NUMBER,
          pn_num_registro, --        NUMBER
          null
        );

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD GUARDAR PRECANCELACION DETALLE: '||sqlerrm;
  END P_GRABA_TC_PRECANCELACION_DET;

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
                                        Pv_CodigoError           out varchar2)
  IS
  BEGIN
    insert into TC_TCR1059_TABULAR
    values( pv_em_descripcion,--     VARCHAR2(50),
            pv_tipo_cuenta,--        VARCHAR2(30),
            pv_resumen,--            VARCHAR2(100),
            pv_tipobin,--            VARCHAR2(50),
            pv_grupo,--              VARCHAR2(100),
            pv_origentransacc,--     VARCHAR2(100),
            pv_transcode,--          VARCHAR2(100),
            pn_bin,--                NUMBER,
            pv_reanscode,--          VARCHAR2(30),
            pv_accountnum,--         VARCHAR2(40),
            pv_floorlimitind,--      VARCHAR2(50),
            pv_pcasindicator,--      VARCHAR2(50),
            pv_referencenum,--       VARCHAR2(50),
            pv_purchasedate,--       VARCHAR2(30),
            pn_destinatamount,--     NUMBER(16,2),
            pn_destinatcorrcod,--    NUMBER(16,2),
            pn_sourceamount,--       NUMBER(16,2),
            pn_sourcecurrcod,--      NUMBER(16,2),
            pv_merchname,--          VARCHAR2(200),
            pv_merchcity,--          VARCHAR2(100),
            pv_merchcntrycod,
            pv_merchcategcod,--      VARCHAR2(50),
            pv_merchzipcod,--        VARCHAR2(50),
            pv_merchstatecod,--      VARCHAR2(50),
            pv_usagecode,--          NUMBER,
            pn_settlementflag,--     NUMBER,
            pv_xauthorization,--     VARCHAR2(50),
            pv_reimbursement,--      VARCHAR2(100),
            pv_tipomensaje,--        VARCHAR2(50),
            pv_codfuncion,--         VARCHAR2(50),
            pv_ytranscode,--         VARCHAR2(150),
            pv_ydestinatamount,--    VARCHAR2(150),
            pv_yauthorization,--     VARCHAR2(150),
            pv_ydestinatcurrcod,--   VARCHAR2(150),
            pv_ycodfuncion,--        VARCHAR2(150),
            pv_ytipomensaje,--       VARCHAR2(200),
            pv_iso_de_3,--           VARCHAR2(50),
            pv_yreasoncode,--        VARCHAR2(150),
            pv_ymessagetext,--       VARCHAR2(200),
            pv_reimbursefee,--       VARCHAR2(50),
            pv_portranscodedesc,--   VARCHAR2(150),
            pv_portranscodenum,--    VARCHAR2(50),
            pv_portranscodetot,--    VARCHAR2(50),
            pv_portranscodenumisa,-- VARCHAR2(50),
            pv_portranscodetotisa,-- VARCHAR2(50),
            pv_montoisa,--           VARCHAR2(50),
            pv_pds158,--             VARCHAR2(150),
            pn_montolocal,--         NUMBER(16,2),
            pn_comisionlocal,--      NUMBER(16,2),
            pn_montoextranj,--       NUMBER(16,2),
            pn_comisionextranj,--    NUMBER(16,2),
            sysdate,--fecha_sistema      DATE,
            pn_secuencia_carga,--    NUMBER,
            pn_num_registro, --       NUMBER,
            null
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD GUARDAR TCR1059_TABULAR: '||sqlerrm;
  END P_GRABA_TC_TCR1059_TABULAR;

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
                                            Pv_CodigoError           out varchar2)
  IS
  BEGIN
    insert into TC_AUTORIZACIONES_LOGS
    values(pv_fecha,--               VARCHAR2(20),
           pv_hora,--                VARCHAR2(20),
           pv_tarjeta,--             VARCHAR2(40),
           pv_pais,--                VARCHAR2(100),
           pv_ciudad,--              VARCHAR2(10),
           pv_tipo_trx,--            VARCHAR2(20),
           pv_tipomsg,--             VARCHAR2(20),
           pv_tipomensaje,--         VARCHAR2(20),
           pv_autoriza,--            VARCHAR2(20),
           pv_idprod,--              VARCHAR2(10),
           pv_producto,--            VARCHAR2(50),
           pn_monto,--               NUMBER(16,2),
           pv_lugar,--               VARCHAR2(300),
           pv_cod_resp,--            VARCHAR2(20),
           pv_respuesta,--           VARCHAR2(100),
           pv_cod_respint,--         VARCHAR2(20),
           pv_resp_interna,--        VARCHAR2(100),
           pv_cedula,--              VARCHAR2(20),
           pv_nombre,--              VARCHAR2(150),
           pv_codcaptura,--          VARCHAR2(20),
           pv_posentrymode,--        VARCHAR2(100),
           pv_codgiro,--             VARCHAR2(20),
           pv_giroestablecimiento,-- VARCHAR2(200),
           sysdate,--fecha_sistema       DATE,
           pn_secuencia_carga, --     NUMBER
           pn_num_registro,
           null       
           );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD GUARDAR AUTORIZACIONES LOGS: '||sqlerrm;
  END P_GRABA_TC_AUTORIZACIONES_LOGS;

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_GARANTES(pn_codigo_empresa           in number,
                             pn_numero_solicitud         in number,
                             pn_codigo_socio_gar         in number,
                             pn_num_registro             in number,
                             Pv_CodigoError              out varchar2)
  IS
  BEGIN
  insert into TC_GARANTES
  values(pn_codigo_empresa,--   NUMBER not null,
         pn_numero_solicitud,-- NUMBER not null,
         pn_codigo_socio_gar,-- NUMBER(15),
         sysdate,--fecha_registro   DATE,
         pn_num_registro --     NUMBER
         );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD GUARDAR GARANTES: '||sqlerrm;
  END P_GRABA_GARANTES;

  --===================================================================
  --===================================================================

  PROCEDURE P_LISTA_SOLICITUDES_ENTREGADAS (Pn_Codigo_Empresa   in number,
                                            Pn_codigo_socio     in number,
                                            Pv_Nombres          in varchar2,
                                            Pv_Identificacion   in varchar2,
                                            Pn_Codigo_Sucursal  in number,
                                            Pv_tipo_consulta    in varchar2, --N=nombres, C=Codigo_socio, I=identificacion, S=sucursal, T=todos
                                            C_LISTA_SOLI_ENT    out ref_cursor)
  IS
  BEGIN
    IF Pv_tipo_consulta = 'NO' THEN --nombres
      OPEN C_LISTA_SOLI_ENT FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud, b.estado_cred,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            --and b.estado_cred = 'E'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        where upper(nombres) like upper('%'||Pv_Nombres||'%');*/
        SELECT * FROM (
                        select  id_numero_tarjeta, 
                                b.codigo_socio, 
                                b.numero_solicitud, 
                                b.estado_cred,
                              
                              ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                       else pnn.razon_social end 
                                from VIMACOOP.pers_personas p
                                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                where p.codigo_persona = a.codigo_socio 
                              ) as nombres,
                              
                                b.codigo_sucursal,
                            
                              ( select descripcion 
                                from sifv_sucursales 
                                where codigo_sucursal = b.codigo_sucursal
                              ) as descripcion_sucursal,                              
                                b.cupo_aprobado, 
                                b.lugar_direccion,
                                b.direccion,
                                decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico, 
                                b.cuen_numero_cuenta
                                
                        from  tc_tarjetas_activas a, tc_solicitud_tc b
                        where a.codigo_socio   = b.codigo_socio
                        and   a.codigo_empresa = b.codigo_empresa
                        and   a.estado_tarjeta = 0
                        and   a.codigo_empresa = Pn_Codigo_Empresa)
        WHERE upper(nombres) like upper('%'||Pv_Nombres||'%');         
        
    END IF;

    IF Pv_tipo_consulta = 'CO' THEN --codigo_socio
      OPEN C_LISTA_SOLI_ENT FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud, b.estado_cred,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            --and b.estado_cred = 'E'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        where codigo_socio=Pn_codigo_socio;*/
        SELECT * FROM (
                        select  id_numero_tarjeta, 
                                b.codigo_socio, 
                                b.numero_solicitud, 
                                b.estado_cred,
                              
                              ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                       else pnn.razon_social end 
                                from VIMACOOP.pers_personas p
                                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                where p.codigo_persona = a.codigo_socio 
                              ) as nombres,
                              
                                b.codigo_sucursal,

                              ( select descripcion 
                                from sifv_sucursales 
                                where codigo_sucursal = b.codigo_sucursal
                              ) as descripcion_sucursal,                              
                                b.cupo_aprobado, 
                                b.lugar_direccion,
                                b.direccion,
                                decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico, 
                                b.cuen_numero_cuenta
                                
                        from  tc_tarjetas_activas a, tc_solicitud_tc b
                        where a.codigo_socio   = b.codigo_socio
                        and   a.codigo_empresa = b.codigo_empresa
                        and   a.estado_tarjeta = 0
                        and   a.codigo_empresa = Pn_Codigo_Empresa
                      )
        WHERE codigo_socio = Pn_codigo_socio;        
        
    END IF;

    IF Pv_tipo_consulta = 'CE' THEN  --identificacion
      OPEN C_LISTA_SOLI_ENT FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud, b.estado_cred,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta,
                   (select mcli_numero_id from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) identificacion
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            --and b.estado_cred = 'E'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        where identificacion=Pv_Identificacion;*/
        SELECT * FROM (
                        select  id_numero_tarjeta, 
                                b.codigo_socio, 
                                b.numero_solicitud, 
                                b.estado_cred,
                              
                              ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                       else pnn.razon_social end 
                                from VIMACOOP.pers_personas p
                                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                where p.codigo_persona = a.codigo_socio 
                              ) as nombres,
                              
                                b.codigo_sucursal,
                             
                              ( select descripcion 
                                from sifv_sucursales 
                                where codigo_sucursal = b.codigo_sucursal
                              ) as descripcion_sucursal,                              
                                b.cupo_aprobado, 
                                b.lugar_direccion,
                                b.direccion,
                                decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico, 
                                b.cuen_numero_cuenta,
                              
                              ( select p.numero_identificacion
                                from VIMACOOP.pers_personas p
                                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                where p.codigo_persona = a.codigo_socio 
                              ) as identificacion

                        from  tc_tarjetas_activas a, tc_solicitud_tc b
                        where a.codigo_socio   = b.codigo_socio
                        and   a.codigo_empresa = b.codigo_empresa
                        and   a.estado_tarjeta = 0
                        and   a.codigo_empresa = Pn_Codigo_Empresa
                      )
        WHERE identificacion = Pv_Identificacion;        
        
    END IF;

    IF Pv_tipo_consulta = 'SU' THEN  --sucursal
      OPEN C_LISTA_SOLI_ENT FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud, b.estado_cred,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            --and b.estado_cred = 'E'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        where codigo_sucursal=Pn_Codigo_Sucursal
        order by nombres;*/
        SELECT * FROM (
                        select  id_numero_tarjeta, 
                                b.codigo_socio, 
                                b.numero_solicitud, 
                                b.estado_cred,
                              
                              ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                       else pnn.razon_social end 
                                from VIMACOOP.pers_personas p
                                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                where p.codigo_persona = a.codigo_socio 
                              ) as nombres,
                              
                                b.codigo_sucursal,
                              ( select descripcion 
                                from sifv_sucursales 
                                where codigo_sucursal = b.codigo_sucursal
                              ) as descripcion_sucursal, 
                              
                                b.cupo_aprobado, 
                                b.lugar_direccion,
                                b.direccion,
                                decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico, 
                                b.cuen_numero_cuenta
                        from  tc_tarjetas_activas a, tc_solicitud_tc b
                        where a.codigo_socio   = b.codigo_socio
                        and   a.codigo_empresa = b.codigo_empresa
                        and   a.estado_tarjeta = 0
                        and   a.codigo_empresa = Pn_Codigo_Empresa
                      )
        WHERE codigo_sucursal = Pn_Codigo_Sucursal;         
        
    END IF;

    IF Pv_tipo_consulta = 'TO' THEN  --todos
      OPEN C_LISTA_SOLI_ENT FOR
        /*select * from (
            select id_numero_tarjeta, b.codigo_socio, b.numero_solicitud, b.estado_cred,
                   (select case when sing_tipopersona = 1 then mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end from socios where codigo_socio=a.codigo_socio and codigo_empresa=a.codigo_empresa) nombres,
                   b.codigo_sucursal,(select descripcion from sifv_sucursales where codigo_sucursal=b.codigo_sucursal) descripcion_sucursal,
                   b.cupo_aprobado, b.lugar_direccion,
                   b.direccion,decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') estado_plastico, 
                   b.cuen_numero_cuenta
            from tc_tarjetas_activas a,tc_solicitud_tc b
            where a.codigo_socio = b.codigo_socio
            and a.codigo_empresa = b.codigo_empresa
            and a.estado_tarjeta = 0
            --and b.estado_cred = 'E'
            and a.codigo_empresa=Pn_Codigo_Empresa)
        order by codigo_sucursal,nombres;*/
        SELECT * FROM (
                        select  id_numero_tarjeta, 
                                b.codigo_socio, 
                                b.numero_solicitud, 
                                b.estado_cred,
                              
                              ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                                       else pnn.razon_social end 
                                from VIMACOOP.pers_personas p
                                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                where p.codigo_persona = a.codigo_socio 
                              ) as nombres,
                              
                                b.codigo_sucursal,
                              ( select descripcion 
                                from sifv_sucursales 
                                where codigo_sucursal = b.codigo_sucursal
                              ) as descripcion_sucursal, 
                              
                                b.cupo_aprobado, 
                                b.lugar_direccion,
                                b.direccion,
                                decode(a.estado_tarjeta,'0','Normal',1,'Bloqueado Temporal',2,'Bloqueo Extraviado',3,'Bloqueo Robado') as estado_plastico, 
                                b.cuen_numero_cuenta
                        from  tc_tarjetas_activas a, tc_solicitud_tc b
                        where a.codigo_socio   = b.codigo_socio
                        and   a.codigo_empresa = b.codigo_empresa
                        and   a.estado_tarjeta = 0
                        and   a.codigo_empresa = Pn_Codigo_Empresa
                      )
        ORDER BY codigo_sucursal,nombres;        
        
    END IF;

  END P_LISTA_SOLICITUDES_ENTREGADAS;  

  --===================================================================
  --===================================================================
  --PROCEDIMIENTO PARA ACTUALIZAR DE NEGADO A PENDIENTE LA TARJETA 
  --SOLO LAS NEGADAS  
  
  PROCEDURE P_REGRESA_PENDIENTE_TC ( Pn_Codigo_Empresa     in number,
                                    Pn_Codigo_Socio       in number,
                                    Pn_Numero_Solicitud   in number,
                                    Pv_estado_cred        in varchar2,
                                    Pn_codigo_usuario_mod in number,
                                    Pv_CodigoError        out varchar2)
  IS
  BEGIN
    if Pv_estado_cred in ('N') then
      --==Regresa a tecnico para modificar la informacion de la solicitud y guardar.
      update tc_solicitud_tc set estado_cred='R',
                                 codigo_usuario=Pn_codigo_usuario_mod,
                                 fecha_solicitud=sysdate
      where codigo_socio=Pn_Codigo_Socio 
      and numero_solicitud=Pn_Numero_Solicitud
      and estado_cred='N'
      and codigo_empresa=Pn_Codigo_Empresa;
      

      insert into tc_estados_solicitud_tc values
        (Pn_codigo_empresa, Pn_codigo_socio, Pn_numero_solicitud, Pv_estado_cred, 
         'TARJETA NEGADA, REGRESA A APROBACION TECNICA PARA VALIDACION DE INFORMACION', Pn_codigo_usuario_mod, sysdate,'SO');
    else     
      Pv_CodigoError:='No se puede actualizar la informacion..';
      return;
    end if;

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_REGRESA_PENDIENTE_TC;

  --==CARGA MASIVA
  --===================================================================
  --===================================================================
  PROCEDURE P_SECUENCIA_CARGA_MASIVA(C_SECUENCIA         out ref_cursor,
                                      Pv_CodigoError      out varchar2)
  IS
  BEGIN
    OPEN C_SECUENCIA FOR
      select SEQ_CARGA_MASIVA.Nextval SECUENCIA from dual;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD SECUENCIA CARGA MASIVA: '||sqlerrm;
  END P_SECUENCIA_CARGA_MASIVA;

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
                                      Pv_CodigoError                 out varchar2)
  IS
     ln_existe_solicitud      number:=0;
     ln_existe_pendiente      number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      --==Verificamos si tiene una solicitud generada
      begin
        select count(*)
        into ln_existe_solicitud 
        from tc_solicitud_tc
        where codigo_socio = pn_codigo_socio;
      exception when others then
        Pv_CodigoError:='Error al momento de verificar la solicitud del socio: ' || sqlerrm;
        return;
      end;
        
      if ln_existe_solicitud > 0 then
        Pv_CodigoError:='El socio ' || pn_codigo_socio || ' ya tiene registrado una solicitud.';
        return;
      end if;
      --===
        
      --===Verificamos si tiene una solicitud en las cargas masivas
      ln_existe_solicitud:=0;
      begin
        select count(*)
        into ln_existe_solicitud 
        from TC_SOLICITUD_MASIVO_TC
        where codigo_socio = pn_codigo_socio;
      exception when others then
        Pv_CodigoError:='Error al momento de verificar la solicitud del socio: ' || sqlerrm;
        return;
      end;
        
      if ln_existe_solicitud > 0 then
        Pv_CodigoError:='El socio ' || pn_codigo_socio || ' ya tiene registrado una solicitud en la carga masiva.';
        return;
      end if;
      --===
        
      insert into TC_SOLICITUD_MASIVO_TC
      values( pn_codigo_socio,--             NUMBER not null,
              pv_codigo_usuario_ejecutivo,-- VARCHAR2(6) not null,
              pn_cuen_numero_cuenta,--       NUMBER not null,
              pv_tipo_cobro,--               VARCHAR2(2) not null,
              pn_cupo_solicitado,--          NUMBER(16,2) not null,
              pn_bin,--                      NUMBER not null,
              pv_tipo_pago,--                VARCHAR2(2) not null,
              pv_nombre_plastico,--          VARCHAR2(20) not null,
              pv_lugar_direccion,--          VARCHAR2(10) not null,
              pv_direccion,--                VARCHAR2(100) not null,
              pv_observacion,--              VARCHAR2(100),
              pv_email,--                    VARCHAR2(100),
              pv_vinculado,--                VARCHAR2(4),
              pn_codigo_empresa,--           NUMBER(4),
              pn_codigo_sucursal,--          NUMBER(4),
              pn_codigo_agencia,--           NUMBER(4),
              pn_codigo_usuario,--           NUMBER(5),
              pv_nombre_maquina,--           VARCHAR2(100),
              sysdate,--fecha_sistema            DATE,
              pn_numero_carga,--             NUMBER not null,
              'P',--estado                   VARCHAR2(1),
              pn_num_registro, --             NUMBER
              0,
              null,--fecha_ejecuta            DATE,
              null,--codigo_suc_ejecuta       NUMBER(4),
              null,--codigo_agen_ejecuta      NUMBER(4),
              null,--codigo_usu_ejecuta       NUMBER(5),
              null --nombre_maquina_ejecuta   VARCHAR2(100)
              );
    else--ELIMINAR
      if pn_codigo_socio = -1 then--Eliminamos toda la carga 
        begin
          select count(*)
          into ln_existe_pendiente
          from TC_SOLICITUD_MASIVO_TC
          where numero_carga = pn_numero_carga
          and estado = 'T';
          
          if ln_existe_pendiente > 0 then
            Pv_CodigoError:='No se puede eliminar la carga por que existen solicitudes tramitadas.';
            return;
          end if;
          
          delete TC_SOLICITUD_MASIVO_TC
          where numero_carga = pn_numero_carga;
        exception when others then
          Pv_CodigoError:='Exception BD: ELIMINAR CARGA MASIVA: ' || sqlerrm;
          return;
        end;
      else
        begin--Eliminamos solo un registro de la carga
          select count(*)
          into ln_existe_pendiente
          from TC_SOLICITUD_MASIVO_TC
          where numero_carga = pn_numero_carga
          and codigo_socio = Pn_codigo_socio
          and estado = 'T';
          
          if ln_existe_pendiente > 0 then
            Pv_CodigoError:='No se puede eliminar la solicitud porque se encuentra tramitada.';
            return;
          end if;
          
          delete TC_SOLICITUD_MASIVO_TC
          where codigo_socio = Pn_codigo_socio
          and numero_carga = pn_numero_carga;
        exception when others then
          Pv_CodigoError:='Exception BD: ELIMINA SOCIO CARGA MASIVA: ' || sqlerrm;
          return;
        end;
      end if;--==-1
    end if;--GRABAR     
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD GUARDAR CARGA MASIVA: '||sqlerrm;
  END P_GUARDA_SOLICITUD_MASIVO;

  --===================================================================
  --===================================================================
  PROCEDURE P_BUSCA_CARGAS_MASIVAS(pv_tipo_busqueda    in varchar2,
                                   pd_fecha_inicial    in date,
                                   pd_fecha_final      in date,
                                   pn_numero_carga     in number,
                                   pv_estado           in varchar2,
                                   C_DATOS             out ref_cursor,
                                   Pv_CodigoError      out varchar2)
  IS
  BEGIN
    if pv_tipo_busqueda = 'FE' then
      OPEN C_DATOS FOR
        select sm.numero_carga, 
               sm.codigo_usuario,
               f_nombre_usuario(sm.codigo_usuario) nombre_usuario, 
               trunc(sm.fecha_sistema) fecha_carga, estado 
        from TC_SOLICITUD_MASIVO_TC sm
        where trunc(sm.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
        and estado = pv_estado
        group by codigo_usuario, trunc(fecha_sistema), numero_carga, estado;
    end if;
    
    if pv_tipo_busqueda = 'NC' then
      OPEN C_DATOS FOR
        select sm.numero_carga, 
               sm.codigo_usuario,
               f_nombre_usuario(sm.codigo_usuario) nombre_usuario, 
               trunc(sm.fecha_sistema) fecha_carga, estado
        from TC_SOLICITUD_MASIVO_TC sm
        where sm.numero_carga = pn_numero_carga
        and estado = 'P'
        group by codigo_usuario, trunc(fecha_sistema), numero_carga, estado;
    end if;
    
    if pv_tipo_busqueda = 'ES' then
      OPEN C_DATOS FOR
        select sm.numero_carga, 
               sm.codigo_usuario,
               f_nombre_usuario(sm.codigo_usuario) nombre_usuario, 
               trunc(sm.fecha_sistema) fecha_carga, estado
        from TC_SOLICITUD_MASIVO_TC sm
        where estado = pv_estado
        group by codigo_usuario, trunc(fecha_sistema), numero_carga, estado;
    end if;
    
    if pv_tipo_busqueda = 'DE' then
      OPEN C_DATOS FOR
        select sm.numero_carga,
               sm.codigo_socio,
               f_nombre_socio(sm.codigo_socio) nombre_socio,
               sm.codigo_usuario_ejecutivo,
               f_nombre_usuario(sm.codigo_usuario_ejecutivo) nombre_ejecutivo,
               sm.cuen_numero_cuenta,
               sm.tipo_cobro,
               DECODE('D', 'DEBITO AUTOMATIVO','E','EFECTIVO') descripcion_cobro,
               sm.cupo_solicitado,
               sm.bin,
               sm.tipo_pago,
               DECODE('1', 'PAGO MINIMO','2','PAGO TOTAL') descripcion_pago,
               sm.nombre_plastico,
               sm.lugar_direccion,
               sm.direccion,
               sm.observacion,
               sm.email,
               sm.vinculado,
               sm.fecha_sistema,
               sm.estado,
               sm.num_registro,
               sm.numero_solicitud 
        from TC_SOLICITUD_MASIVO_TC sm
        where sm.numero_carga = pn_numero_carga
        --and sm.estado = 'P'
        order by sm.num_registro;
    end if;

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD: BUSCA CARGA MASIVA: '||sqlerrm;
  END P_BUSCA_CARGAS_MASIVAS;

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
                                  pv_tipo_solicitud            IN VARCHAR2 DEFAULT 'V')
  IS
    Lv_Estado_TC          varchar2(1);
    ln_existe             number:=0;
    ln_existe_score_equi  number:=0;
    lv_mcli_numero_id     varchar2(13);
    ln_id_codigo_consulta  number:=0; 
    ln_codigo_sucursal     number:=0;
    lv_descripcion_suc     varchar2(40):=null; 
    ln_numero_solicitud    number:=0;  
    ORDEN VARCHAR2(1000);
  BEGIN
       begin
          select ESTADO_CRED 
          into Lv_Estado_TC
          from tc_solicitud_tc 
          where numero_solicitud=Pn_numero_solicitud
          and codigo_empresa=PN_CODIGO_EMPRESA;
      exception when others then
          Lv_Estado_TC:='P';
      end;
      
      begin
        if Lv_Estado_TC <> PV_ESTADO_TC then
          PV_ERROR:='El estado de la tarjeta se ha modificado ' || 
          case when Lv_Estado_TC='T' then 'a: Aprobacion Tecnica'
          when Lv_Estado_TC='P' then 'a: Pendiente'
          when Lv_Estado_TC='R' then 'a: Revision'
          when Lv_Estado_TC='A' then 'a: Aprobado'
          when Lv_Estado_TC='E' then 'a: Entregada'
          else '..' end 
          || ' para grabar la Solicitud de Tarjeta de Credito debe recuperarlo nuevamente...';
          return;
        end if;
      exception when others then
         pv_error:='Error al momento de verifica el estado: ' || Lv_Estado_TC || ' ' || sqlerrm;
        return;
      end;
      
      begin
        select count(*) 
        into ln_existe
        from tc_solicitud_tc 
        where codigo_socio=Pn_codigo_socio
        and codigo_empresa=PN_CODIGO_EMPRESA;
      exception when others then
        ln_existe:=0;
      end;
        
      if ln_existe > 0 then
        pv_error:='El socio con el codigo ' || Pn_codigo_socio || ' ya tiene una solicitud';
        return;
      end if;
      
      begin
        /*select mcli_numero_id,codigo_sucursal 
        into lv_mcli_numero_id, ln_codigo_sucursal
        from socios
        where codigo_socio = pn_codigo_socio;*/
        SELECT p.numero_identificacion,( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
        INTO   lv_mcli_numero_id, ln_codigo_sucursal
        from VIMACOOP.pers_personas p
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.codigo_persona = pn_codigo_socio;        
        
      exception when others then
        pv_error:='Error al obtener la informacion del socio: ' || pn_codigo_socio || ' ' || sqlerrm;
        return;
      end;
      
      begin
        select count(*)
        into ln_existe_score_equi 
        from EQ360_CABECERA_CONSULTAS sc
        where sc.numero_id_consultada=lv_mcli_numero_id
        and sc.fecha_consulta = (select max(fecha_consulta) from EQ360_CABECERA_CONSULTAS
        where numero_id_consultada =lv_mcli_numero_id);
      exception when others then
        pv_error:='Error al obtener la informacion del score del socio: ' || pn_codigo_socio || ' ' || sqlerrm;
        return;
      end;
      
      if ln_existe_score_equi <=0 then
        pv_error:='Para generar la solicitud tiene que realizar la consulta en equifax. Socio: ' || pn_codigo_socio;
        return;
      end if;
      
      begin
        SELECT SECUENCIA 
        INTO ln_numero_solicitud 
        FROM CONF_SECUENCIAS_SISTEMA 
        WHERE CODIGO_SECUENCIA=21;
          
        UPDATE CONF_SECUENCIAS_SISTEMA 
        SET SECUENCIA=SECUENCIA + 1 
        WHERE CODIGO_SECUENCIA=21;
          
        ORDEN :='P';--CASE WHEN PV_ESTADO_TC NOT IN('E') AND Pn_numero_solicitud='NEW' THEN 'P' ELSE PV_ESTADO_TC END;
      exception when others then
        pv_error:='Error al momento de verificar la secuencia de la solictud: ' || sqlerrm;
        return;
      end;
      
      begin
        /*select descripcion
        into lv_descripcion_suc 
        from sifv_sucursales
        where codigo_sucursal = ln_codigo_sucursal;*/
        SELECT ag.nombre_agencia 
        INTO lv_descripcion_suc 
        FROM VIMACOOP.sifv_agencias ag
        WHERE ag.codigo_agencia = ln_codigo_sucursal;        
        
      exception when others then
        Pv_Error:='Error buscar nombre sucursal. '||sqlerrm;
        return;
      end;
      
      begin
        --Pn_numero_solicitud:=ln_numero_solicitud;
        insert into tc_solicitud_tc values (Pn_codigo_empresa, 
                                            ln_numero_solicitud,--Pn_numero_solicitud, 
                                            Pn_codigo_socio, 
                                            Pd_fecha_solicitud, 
                                            Pn_codigo_usuario_ejecutivo, 
                                            Pn_cuen_numero_cuenta, 
                                            Pv_tipo_cobro, 
                                            Pn_cupo_solicitado, 
                                            Pn_bin, 
                                            Pv_tipo_pago, 
                                            Pv_nombre_plastico, 
                                            Pv_lugar_direccion, 
                                            trim(lv_descripcion_suc),--Pv_direccion, 
                                            Pv_tiene_garante, 
                                            ORDEN, 
                                            Pv_obs, 
                                            Pn_codigo_sucursal, 
                                            Pn_codigo_agencia, 
                                            Pv_email, 
                                            Pv_vinculado, 
                                            0,
                                            null,
                                            Pv_codigo_terminal, 
                                            Pn_codigo_usuario, 
                                            sysdate,
                                            0,
                                            pn_codigo_canal,
                                            pv_tipo_solicitud);
      exception when others then
        Pv_Error:='Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;

      begin
        insert into tc_estados_solicitud_tc values
          (Pn_codigo_empresa, Pn_codigo_socio, ln_numero_solicitud, orden, 
           Pv_obs, Pn_codigo_usuario, sysdate,'SM');
      exception when others then
        Pv_Error:='Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;
      
      begin
        /*update socios set email=Pv_email 
        where codigo_socio=Pn_codigo_socio 
        and codigo_empresa=Pn_codigo_empresa;*/
        update VIMACOOP.pers_correos_electronicos set correo_electronico = Pv_email 
        where codigo_persona = Pn_codigo_socio;        
      exception when others then
        Pv_Error:='Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;
      
      begin
        insert into TC_ACTIVOS_PASIVOS
        select ln_numero_solicitud numero_solicitud,
               pc.codigo_empresa,
               pc.codigo_socio,
               pc.cue_codigo,
               pc.descripcion,
               pc.valor,
               pc.tipo,
               pc.observacion 
        from SOCIOS_ACTIVOS_PASIVOS_CREDITO pc
        where codigo_socio = pn_codigo_socio;
      exception when others then
        Pv_Error:='Exception DB : GUARDAR ACTIVOS PASIVOS MASIVOS: NS: ' || ln_numero_solicitud || ' ' ||sqlerrm;
        return;
      end;
      
      begin
        insert into TC_INGRESOS_EGRESOS
        select ln_numero_solicitud numero_solicitud,
               ec.codigo_empresa,
               ec.codigo_socio,
               ec.codigo,
               ec.descripcion,
               ec.valor,
               ec.tipo,
               ec.observacion from SOCIOS_INGRESOS_EGRESOS_CRED ec
        where codigo_socio = pn_codigo_socio
        and codigo not in (4.02);--Omitimos el sueldo del conyuge
      exception when others then
        Pv_Error:='Exception DB : GUARDAR INGRESOS EGRESOS MASIVOS: NS: ' || ln_numero_solicitud || ' -- ' ||sqlerrm;
        return;
      end;
      
      begin
        update TC_SOLICITUD_MASIVO_TC
        set numero_solicitud = ln_numero_solicitud,
            estado = 'T',
            fecha_ejecuta = sysdate,--            DATE,
            codigo_suc_ejecuta = Pn_codigo_sucursal,--       NUMBER(4),
            codigo_agen_ejecuta = Pn_codigo_agencia,--     NUMBER(4),
            codigo_usu_ejecuta = Pn_codigo_usuario,--       NUMBER(5),
            nombre_maquina_ejecuta = Pv_codigo_terminal --  VARCHAR2(100)
        where codigo_socio = Pn_codigo_socio;
      exception when others then
        Pv_Error:='Error al momento de actualizar el estado carga masiva: '||sqlerrm;
        return;
      end;
      
      
      begin
        select id_codigo_consulta 
        into ln_id_codigo_consulta
        from EQ360_CABECERA_CONSULTAS sc
        where sc.numero_id_consultada=lv_mcli_numero_id
        and sc.fecha_consulta = (select max(fecha_consulta) from EQ360_CABECERA_CONSULTAS
        where numero_id_consultada = lv_mcli_numero_id);
      exception when others then
        ln_id_codigo_consulta:=0;
      end;
      
      begin
        insert into tc_calificacion_equifax
        select ln_numero_solicitud numero_solicitud, 
               1 codigo_empresa, 
               pn_codigo_socio codigo_socio, 
               resultadoevaluacion, 
               eq.modelo,eq.segmentacion, 
               eq.ingresos, 
               eq.restagastofinanciero, 
               eq.capacidaddepago,
               eq.tipodeproducto, 
               eq.cupoaprobado,  
               case when eq.scoredeudor = 'SIN SCORE' then '0' else eq.scoredeudor end
        from EQ360_RESULTADO_SEGMENTACION eq
        where eq.id_codigo_consulta=ln_id_codigo_consulta
        order by eq.num_reg;
      exception when others then
        Pv_Error:='Error al guardar la informacion de equifax:  '||sqlerrm;
        return;
      end;
      
      begin
        for c in (select * from TC_ANALISIS_5C
                   where codigo_socio = 257866)
        loop
          insert into TC_ANALISIS_5C
          values(pn_codigo_socio,--     NUMBER(10),
                 c.codigo_cinco_cs,--  VARCHAR2(10),
                 c.observaciones,--    VARCHAR2(300),
                 pn_codigo_empresa,--   NUMBER,
                 ln_numero_solicitud  --NUMBER
              );
        end loop;           
      exception when others then
        Pv_Error:='Error al guardar la informacion de 5C:  '||sqlerrm;
        return;
      end;
      
      begin
        insert into tc_estados_solicitud_tc 
        values(Pn_codigo_empresa, 
               Pn_codigo_socio, 
               ln_numero_solicitud, 
               'R',--'T', 
               'Solicitud generada mediante proceso masivo', 
               Pn_codigo_usuario, 
               sysdate,
               'SM');
      exception when others then
        Pv_Error:='R:Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;
      
      begin
        insert into tc_estados_solicitud_tc 
        values(Pn_codigo_empresa, 
               Pn_codigo_socio, 
               ln_numero_solicitud, 
               'A',--'T', 
               'Solicitud generada mediante proceso masivo', 
               Pn_codigo_usuario, 
               sysdate,
               'SM');
      exception when others then
        Pv_Error:='A:Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;
      
      begin
        insert into tc_estados_solicitud_tc 
        values(Pn_codigo_empresa, 
               Pn_codigo_socio, 
               ln_numero_solicitud, 
               'E',--'T', 
               'Solicitud generada mediante proceso masivo', 
               Pn_codigo_usuario, 
               sysdate,
               'SM');
      exception when others then
        Pv_Error:='E:Error al guardar la informacion solicitud. '||sqlerrm;
        return;
      end;
      
      begin
        update tc_solicitud_tc
        set estado_cred = 'E'
        where numero_solicitud = ln_numero_solicitud;
      exception when others then
        Pv_Error:='Error al actualizar el estado de la solicitud '||sqlerrm;
        return;
      end;
      
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion solicitud masivo. '||sqlerrm;
    return;
  END P_SOLICITUD_TC_MASIVO;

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
                                     Pv_CodigoError             out varchar2)
  IS
  BEGIN
    insert into TC_TABLA_AMORTIZACION
    values( pv_numero_autorizacion,-- VARCHAR2(20),
            pv_id_numero_tarjeta,--   VARCHAR2(15),
            pn_num_cuota,--           NUMBER,
            pn_valor_cuota,--         NUMBER(16,2),
            pn_interes,--             NUMBER(16,2),
            pn_capital,--             NUMBER(16,2),
            pn_saldo,--               NUMBER(16,2),
            pn_num_registro,--        NUMBER,
            pn_codigo_empresa,--      NUMBER(4),
            pn_codigo_sucursal,--     NUMBER(4),
            pn_codigo_agencia,--      NUMBER(4),
            pn_codigo_usuario,--      NUMBER(5),
            pv_nombre_maquina,--      VARCHAR2(100),
            sysdate,-- fecha_registro      DATE,
            pv_modulo,-- --              VARCHAR2(5)
            pn_total,
            pn_total_interes,
            pn_valor_solca,
            pd_fecha_pago
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD TABLA AMORTIZACION: '||sqlerrm;
  END P_GUARDA_TC_TAB_AMORTIZA;

  --===================================================================
  --===================================================================
  PROCEDURE P_BUSCA_TC_TAB_AMORTIZACION(pv_numero_autorizacion    in varchar2,
                                        pv_id_numero_tarjeta      in varchar2,
                                        pv_modulo                 in varchar2,
                                        C_TABLA                   out ref_cursor,
                                        Pv_CodigoError            out varchar2)
  IS
  BEGIN
    OPEN C_TABLA FOR
      select ta.numero_autorizacion,
              ta.id_numero_tarjeta,
              ta.num_cuota,
              ta.valor_cuota,
              ta.interes,
              ta.capital,
              ta.saldo,
              ta.num_registro,
              ta.codigo_empresa,
              ta.codigo_sucursal,
              ta.codigo_agencia,
              ta.codigo_usuario,
              ta.nombre_maquina,
              ta.fecha_registro,
              ta.modulo,
              ta.total
      from TC_TABLA_AMORTIZACION ta
      where numero_autorizacion = pv_numero_autorizacion
      and id_numero_tarjeta = pv_id_numero_tarjeta
      and modulo = pv_modulo
      order by num_cuota;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD: RECUPERAR TABLA DE AMORTIZACION: '||sqlerrm;
  END P_BUSCA_TC_TAB_AMORTIZACION;

  --===================================================================
  --===================================================================
  PROCEDURE P_TIPOS_CANAL(pn_codigo_usuario         in number,
                          pn_codigo_sucursal        in number,
                          C_CANAL                   out ref_cursor,
                          Pv_CodigoError            out varchar2)
  IS
    lv_codigo_rol         varchar2(50):=null;
  BEGIN
    select codigo_rol
    into lv_codigo_rol
    from sifv_usuarios_roles
    where codigo_usuario = pn_codigo_usuario
    and codigo_sucursal = pn_codigo_sucursal;
    
    if lv_codigo_rol = 'JEF_AGEN' then
      OPEN C_CANAL FOR
        select codigo_canal, descripcion_canal 
        from conf_canal
        where codigo_canal in(4)
        order by codigo_canal;
        return;
    end if;
    
    if pn_codigo_usuario = 866 then
      OPEN C_CANAL FOR
        select codigo_canal, descripcion_canal 
        from conf_canal
        where codigo_canal in(1,3)
        order by codigo_canal;
        return;
    else
      OPEN C_CANAL FOR
        select codigo_canal, descripcion_canal 
        from conf_canal
        order by codigo_canal;
        return;
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD: RECUPERA EL TIPO DE CANAL: '||sqlerrm;
  END P_TIPOS_CANAL;
 
   --===================================================================
  --===================================================================
  PROCEDURE P_GRABAR_COMENTARIOS_GESTION(pn_codigo_usuario         in number,
                                         pn_codigo_empresa         in number,
                                         pn_numero_solicitud       in number,
                                         pv_comentario             in varchar2,
                                         Pv_CodigoError            out varchar2)
  is
  ln_secuencia number :=0;
  begin 
  
    select max(orden_comentario) into ln_secuencia from coopcrea.tc_comentarios_gestion_tc;
    
    if ln_secuencia is null or  ln_secuencia = 0 then
        ln_secuencia := 1;
    else 
        ln_secuencia := ln_secuencia + 1;
    end if;
    
    insert into coopcrea.tc_comentarios_gestion_tc (codigo_empresa,orden_comentario,numero_solicitud,fecha_comentario,comentario,codigo_usuario) 
    values (1,ln_secuencia,pn_numero_solicitud,systimestamp,pv_comentario,pn_codigo_usuario);
    
      EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD: GUARDAR COMENTARIOS GESTION TC: '||sqlerrm;
    
  end P_GRABAR_COMENTARIOS_GESTION;
 
--===================================================================
  --===================================================================
  PROCEDURE P_BUSCA_GESTIONTC_SOLICITUD(pn_numero_solicitud    in number,
                                        pn_codigo_empresa      in number,
                                        C_DATOS                out ref_cursor,
                                        Pv_CodigoError         out varchar2)
  IS
  BEGIN
  OPEN C_DATOS FOR 
    select a.*,
    (select upper(usu_nombres||' '||usu_apellidos) from coopcrea.sifv_usuarios_sistema where codigo_usuario= a.codigo_usuario )as nombre_usuario
    from tc_comentarios_gestion_tc a
    where a.numero_solicitud=pn_numero_solicitud
    and a.codigo_empresa=pn_codigo_empresa;
    
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD: LISTAR COMENTARIOS GESTION TC: '||sqlerrm;
  END P_BUSCA_GESTIONTC_SOLICITUD;
 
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
                                     Pv_CodigoError                out varchar2)
  IS
  BEGIN
    if pv_num_registro = 1 then
      delete from TC_ESTADOSDECUENTA
      where trunc(fecha_sistema) = trunc(sysdate);
    end if;
    
    insert into TC_ESTADOSDECUENTA
    values( pv_nombrecliente,--           VARCHAR2(200),
            pv_identifica,--              VARCHAR2(13),
            pv_tarjetaclientemask,--      VARCHAR2(20),
            pv_direccion,--               VARCHAR2(200),
            pv_ciudad,--                  VARCHAR2(50),
            pv_telefono1,--               VARCHAR2(20),
            pv_telefono2,--               VARCHAR2(20),
            pv_cupolocal,--               varchar2(16,2),
            pv_utilizadolocal,--          varchar2(16,2),
            pv_saldodiferido,--           varchar2(16,2),
            pv_disponiblelocal,--         varchar2(16,2),
            pv_cuotadelmeslocal,--        varchar2(16,2),
            pv_debitoslocal,--            varchar2(16,2),
            pv_diferidocuotalocaltotal,-- varchar2(16,2),
            pv_pagominimolocal,--         varchar2(16,2),
            pv_fechaemision,--            VARCHAR2(20),
            pv_fechacorteanterior,--      VARCHAR2(20),
            pv_fechacorte,--              VARCHAR2(20),
            pv_numpagosvencidoslocal,--   varchar2(16,2),
            pv_fechapago,--               VARCHAR2(20),
            pv_pagosvencidoslocal,--      varchar2(16,2),
            pv_saldoactuallocal,--        varchar2(16,2),
            pv_saldoanteriorlocal,--      varchar2(16,2),
            pv_CreditosLocal,--           varchar2(16,2),
            pv_DebitosLocalTot,--         varchar2(16,2),
            pv_SaldoCapitalAnterior,--    varchar2(16,2),
            pv_DiasCorte,--               varchar2,
            pv_TasaIntRotativo,--         varchar2(16,2),
            pv_CapitalVencido,--          varchar2(16,2),
            pv_DiasMora,--                varchar2(16,2),
            pv_FechaIniVencido,--         VARCHAR2(20),
            pv_TasaDeMora,--              varchar2(16,2),
            pv_TasaEfectiva,--            varchar2(16,2),
            pv_Factor02,--                varchar2(16,2),
            pv_Factor03,--                varchar2(16,2),
            pv_Factor06,--                varchar2(16,2),
            pv_Factor09,--                varchar2(16,2),
            pv_Factor12,--                varchar2(16,2),
            pv_Factor18,--                varchar2(16,2),
            pv_Factor24,--                varchar2(16,2),
            pv_Factor36,--                varchar2(16,2),
            pv_Factor48,--                varchar2(16,2),
            pv_CostoDesc01,--             VARCHAR2(300),
            pv_CostoVal01,--              varchar2(16,2),
            pv_CostoDesc02,--             VARCHAR2(300),
            pv_CostoVal02,--              varchar2(16,2),
            pv_CostoDesc03,--             VARCHAR2(300),
            pv_CostoVal03,--              varchar2(16,2),
            pv_CostoDesc04,--             VARCHAR2(300),
            pv_CostoVal04,--              varchar2(16,2),
            pv_CostoDesc05,--             VARCHAR2(300),
            pv_CostoVal05,--              varchar2(16,2),
            pv_CostoDesc06,--             VARCHAR2(300),
            pv_CostoVal06,--              varchar2(16,2),
            pv_CostoDesc07,--             VARCHAR2(300),
            pv_CostoVal07,--              varchar2(16,2),
            pv_CostoDesc08,--             VARCHAR2(300),
            pv_CostoVal08,--              varchar2(16,2),
            pv_CostoDesc09,--             VARCHAR2(300),
            pv_CostoVal09,--              varchar2(16,2),
            pv_CostoDesc10,--             VARCHAR2(300),
            pv_CostoVal10,--              varchar2(16,2),
            pv_CostoDesc11,--             VARCHAR2(300),
            pv_CostoVal11,--              varchar2(16,2),
            pv_CostoDesc12,--             VARCHAR2(300),
            pv_CostoVal12,--              varchar2(16,2),
            pv_TarjetaTrx,--              VARCHAR2(30),
            pv_NombreTarjeta,--           VARCHAR2(100),
            pv_FchTrx,--                  VARCHAR2(20),
            pv_Referencia,--              VARCHAR2(20),
            pv_descripcion,--             VARCHAR2(500),
            pv_DiferidoNumCuota,--        varchar2,
            pv_DiferidoPlazo,--           varchar2,
            pv_TransCodeAbr,--            VARCHAR2(30),
            pv_Valor,--                   varchar2(16,2),
            pv_SourceAmount,--            varchar2(16,2),
            pv_TasaCambio,--              varchar2(16,2),
            pv_DiferidoSaldoLocal,--      varchar2(16,2),
            pv_DebitoCredito,--           VARCHAR2(10),
            pv_DebitosTot,--              varchar2(16,2),
            pv_CreditosTot,--             varchar2(16,2),
            pv_CodCuentaCab,--            varchar2,
            pv_CodCliente,--              varchar2,
            pv_FchTrxF3,--                VARCHAR2(30),
            pv_CicloFacturacion,--        varchar2,
            pv_aamm,--                    varchar2,
            pv_TarjetaCliente,--          VARCHAR2(30),
            pv_Procentaje_01,--           varchar2(16,2),
            pv_Procentaje_02,--           varchar2(16,2),
            pv_Procentaje_03,--           varchar2(16,2),
            pv_PgoInicial_10,--           varchar2(16,2),
            pv_PgoInicial_30,--           varchar2(16,2),
            pv_PgoInicial_50,--           varchar2(16,2),
            pv_PgoMensualxAnio_10,--      varchar2(16,2),
            pv_PgoMensualxAnio_30,--      varchar2(16,2),
            pv_PgoMensualxAnio_50,--      varchar2(16,2),
            pv_FinPagoAnio_10,--          varchar2(16,2), 
            pv_FinPagoAnio_30,--          varchar2(16,2),
            pv_FinPagoAnio_50,--          varchar2(16,2),
            pv_Ahorro_10,--               varchar2(16,2),
            pv_Ahorro_30,--               varchar2(16,2),
            pv_Ahorro_50,--               varchar2(16,2),
            pv_Npera_anio,--              varchar2(16,2),
            pv_Nper_mes,--                varchar2(16,2),
            pv_Pgoproyectado,--           varchar2(16,2),
            pd_fecha_archivo,--           date,
            sysdate,--fecha_sistema           date,
            pv_num_registro --            varchar2
          );
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD GUARDAR TC ESTADO DE CUENTA: '||sqlerrm;
  END P_GRABA_TC_ESTADO_CUENTA;

  --==RECOMPENSAS==--
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_RECOMPENSAS(pv_accion               in varchar2,
                                 pn_codigo_persona       in number,
                                 pv_id_numero_tarjeta    in varchar2,
                                 pv_tipo_tarjeta         in varchar2,
                                 pn_valor_plan           in number,
                                 pd_fecha_vigencia       in date,
                                 pn_codigo_empresa       in number,
                                 pn_codigo_agencia       in number,
                                 pn_codigo_sucursal      in number,
                                 pn_codigo_usuario       in number,
                                 pv_nombre_maquina       in varchar2,
                                 pv_estado               in varchar2,
                                 pn_codigo_canal         in number,
                                 pn_codigo_recompensa    in out number,
                                 pv_error                out varchar2)
  is
    ln_codigo_recompensa    number:=0;
    ln_existe               number:=0;
  BEGIN
    
    /*pv_error:='USUARIO NO AUTORIZADO PARA REALIZAR ESTE PROCESO.';
    return;*/
    
    if pv_accion = 'GRABAR' then
      select count(*) 
      into ln_existe
      from TC_SOCIOS_RECOMPENSAS
      where codigo_persona = pn_codigo_persona;
      
      if ln_existe >0 then
        pv_error:='El socio ' || pn_codigo_persona || ' ya se encuentra registrado.';
        return;
      end if;
      
      select nvl(max(codigo_recompensa),0) + 1
      into ln_codigo_recompensa 
      from TC_SOCIOS_RECOMPENSAS;

      insert into TC_SOCIOS_RECOMPENSAS
      values(ln_codigo_recompensa,-- NUMBER not null,
             pn_codigo_persona,--      NUMBER(13),
             pv_id_numero_tarjeta,-- VARCHAR2(100) not null,
             pv_tipo_tarjeta,--      VARCHAR2(2),
             pn_valor_plan,--        NUMBER(16,2),
             pd_fecha_vigencia,--    DATE,
             pn_codigo_empresa,--    NUMBER(4),
             pn_codigo_agencia,--    NUMBER(4),
             pn_codigo_sucursal,--   NUMBER(4),
             pn_codigo_usuario,--    NUMBER(5),
             pv_nombre_maquina,--    VARCHAR2(200),
             sysdate,--fecha_sistema     DATE,
             pv_estado, --            VARCHAR2(1)
             pn_codigo_canal
            );
            
      pn_codigo_recompensa:=ln_codigo_recompensa;
      
      begin
        PK_INCENTIVOS.P_GENERA_PUNTOS_TC_RECOMPENSAS (pn_codigo_persona,--pn_codigo_socio      in number,
                                                      pn_codigo_recompensa,-- in number,
                                                      sysdate,-- pd_fecha_final       in date,
                                                      20,--pn_total_puntos      in number,
                                                      'POR AFILIACION PLAN RECOMPENSAS',-- pv_observaciones     in varchar2,      
                                                      pn_codigo_empresa,--    in number,
                                                      pn_codigo_sucursal,--   in number,   
                                                      pn_codigo_usuario,--    in number,
                                                      PV_ERROR --             OUT VARCHAR2
                                                      );
        if PV_ERROR is not null then
          PV_ERROR:='Error genera puntos: ' || PV_ERROR;
          return;
        end if;
      exception when others then
        pv_error:='Exception PK. GENERA PUNTOS:' || sqlerrm;
        return;
      end;   
    end if;      
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDAR RECOMPENSAS' || sqlerrm;
  END P_GUARDA_RECOMPENSAS; 

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_RECOMPENSAS(pv_tipo_busqueda   in varchar2,
                                pn_param_number    in number,
                                pv_param_varchar   in varchar2,
                                pd_fecha_inicial   in date,
                                pd_fecha_final     in date,
                                C_RECOMPENSAS      out ref_cursor,
                                pv_error           out varchar2)
  is
  BEGIN
    if pv_tipo_busqueda = 'CS' then
      OPEN C_RECOMPENSAS FOR
        select tr.codigo_recompensa,
               tr.codigo_persona codigo_socio,
               f_nombre_socio(tr.codigo_persona) nombre_socio,
               tr.id_numero_tarjeta,
               tr.tipo_tarjeta,
               tr.valor_plan,
               tr.fecha_vigencia,
               tr.codigo_sucursal,
               f_nombre_sucursal(tr.codigo_sucursal) descripcion_sucursal,
               tr.codigo_usuario,
               f_nombre_usuario(tr.codigo_usuario) nombre_usuario,
               tr.fecha_sistema,
               tr.estado
        from TC_SOCIOS_RECOMPENSAS tr
        where codigo_persona = pn_param_number;
    end if;

    if pv_tipo_busqueda = 'NO' then
      OPEN C_RECOMPENSAS FOR
        select * from(
        select tr.codigo_recompensa,
               tr.codigo_persona,
               f_nombre_socio(tr.codigo_persona) nombre_socio,
               tr.id_numero_tarjeta,
               tr.tipo_tarjeta,
               tr.valor_plan,
               tr.fecha_vigencia,
               tr.codigo_sucursal,
               f_nombre_sucursal(tr.codigo_sucursal) descripcion_sucursal,
               tr.codigo_usuario,
               f_nombre_usuario(tr.codigo_usuario) nombre_usuario,
               tr.fecha_sistema,
               tr.estado
        from TC_SOCIOS_RECOMPENSAS tr) tab 
        where upper(tab.nombre_socio) like upper('%'||pv_param_varchar||'%');
    end if;

    
    if pv_tipo_busqueda = 'FE' then
      OPEN C_RECOMPENSAS FOR
        select tr.codigo_recompensa,
               tr.codigo_persona,
               f_nombre_socio(tr.codigo_persona) nombre_socio,
               tr.id_numero_tarjeta,
               tr.tipo_tarjeta,
               tr.valor_plan,
               tr.fecha_vigencia,
               tr.codigo_sucursal,
               f_nombre_sucursal(tr.codigo_sucursal) descripcion_sucursal,
               tr.codigo_usuario,
               f_nombre_usuario(tr.codigo_usuario) nombre_usuario,
               tr.fecha_sistema,
               tr.estado
        from TC_SOCIOS_RECOMPENSAS tr
        where trunc(fecha_sistema) between pd_fecha_inicial and pd_fecha_final
        order by fecha_sistema;
    end if;

  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las datos socio web: ' || sqlerrm;
  END P_BUSCA_RECOMPENSAS; 

  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_IMP_RECOMPENSAS(pn_codigo_recompensa    in number,
                                    pn_codigo_empresa       in number,
                                    C_DATOS_IMP_RECOM       out ref_cursor,
                                    pv_error                out varchar2)
  is
  BEGIN
    OPEN C_DATOS_IMP_RECOM FOR
      select sr.fecha_sistema,
             sr.id_numero_tarjeta,
             'MASTERCARD'tarjeta,
             'STANDAR'categoria,
             sr.codigo_recompensa,
             sr.codigo_sucursal,
             f_nombre_sucursal(sr.codigo_sucursal) nombre_sucursal,
             sr.codigo_persona,
             s.numero_identificacion mcli_numero_id,
             f_nombre_socio(s.codigo_persona) nombre_socio,
             ta.cuen_numero_cuenta,
             sr.valor_plan,
             sr.fecha_vigencia,
             'Cargo tarjeta de crédito' forma_cobro,
             sr.codigo_usuario,
             f_nombre_usuario(sr.codigo_usuario) nombre_usuario
      from TC_SOCIOS_RECOMPENSAS sr,
           vimacoop.pers_personas s,
           tc_tarjetas_activas ta
      where sr.codigo_persona = s.codigo_persona
      and sr.id_numero_tarjeta = ta.id_numero_tarjeta
      and s.codigo_persona = ta.codigo_socio
      and sr.codigo_recompensa = pn_codigo_recompensa
      and sr.codigo_empresa = pn_codigo_empresa;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las datos impresion recompensas: ' || sqlerrm;
  END P_DATOS_IMP_RECOMPENSAS; 
--===============================================================
  --===============================================================
  PROCEDURE P_ELIMINA_TABLA_AMORTIZACION_REVERSO_AVANCE (pv_numero_autorizacion  in varchar2,
					                                    pv_id_tarjeta       in varchar2,
					                                    pv_motivo_reverso   in varchar2,
					                                    pn_canal            IN NUMBER,
					                                    pv_error            out varchar2)
  IS
  BEGIN
	 --Insertamos en la tabla de auditoria
	INSERT INTO coopcrea.tc_tabla_amortizacion_auditoria (
	    numero_autorizacion,
	    id_numero_tarjeta,
	    num_cuota,
	    valor_cuota,
	    interes,
	    capital,
	    saldo,
	    num_registro,
	    codigo_empresa,
	    codigo_sucursal,
	    codigo_agencia,
	    codigo_usuario,
	    nombre_maquina,
	    fecha_registro,
	    modulo,
	    total,
	    total_interes,
	    valor_solca,
	    fecha_pago,
	    auditoria_descripcion,
	    canal
	)
	    SELECT
	        numero_autorizacion,
	        id_numero_tarjeta,
	        num_cuota,
	        valor_cuota,
	        interes,
	        capital,
	        saldo,
	        num_registro,
	        codigo_empresa,
	        codigo_sucursal,
	        codigo_agencia,
	        codigo_usuario,
	        nombre_maquina,
	        fecha_registro,
	        modulo,
	        total,
	        total_interes,
	        valor_solca,
	        fecha_pago,
	        pv_motivo_reverso,
	        pn_canal
	    FROM
	        coopcrea.tc_tabla_amortizacion
	    WHERE
	            numero_autorizacion = pv_numero_autorizacion
	        AND id_numero_tarjeta = pv_id_tarjeta;
	 
	 --Eliminamos tabla de amoritzacion
	 DELETE FROM coopcrea.tc_tabla_amortizacion
	 WHERE
	        numero_autorizacion = pv_numero_autorizacion
	    AND id_numero_tarjeta = pv_id_tarjeta;
	 
 EXCEPTION WHEN OTHERS THEN
 	pv_error:='Error al eliminar tabla de amortizacion por reverso: ' || sqlerrm;
 END P_ELIMINA_TABLA_AMORTIZACION_REVERSO_AVANCE;

  --===============================================================
  --===============================================================
  PROCEDURE P_HISTORIAL_TARJETAS_SOCIO(pn_codigo_socio        in number,
                                       C_HISTORIAL            out ref_cursor,
                                       pv_Error               out varchar2)
  IS
  BEGIN
    OPEN C_HISTORIAL FOR
      select mt.ta_tarjeta,
             mt.estadoscta_desc,
             mt.estadostar_desc,
             mt.cuentabancaria,
             mt.tarjetareal_mask
      from TC_MAESTRO_TARJETAS_CREDITO mt
      where cl_identifica = (select numero_identificacion 
                             from vimacoop.pers_personas
                             where codigo_persona = pn_codigo_socio)
      and secuencia_carga = (select max(secuencia_carga)
                             from TC_MAESTRO_TARJETAS_CREDITO mt
                             where cl_identifica = (select numero_identificacion 
                             from vimacoop.pers_personas
                             where codigo_persona = pn_codigo_socio))
     and mt.ta_tarjeta not in(select id_numero_tarjeta
                              from tc_tarjetas_activas
                              where codigo_socio = pn_codigo_socio
                              and estado_tarjeta= 0);                                               
  EXCEPTION WHEN OTHERS THEN
    pv_Error:='Exception GENERAL HISTORICO TARJETAS '||sqlerrm;
    return;
  END P_HISTORIAL_TARJETAS_SOCIO;

  --==REFERENCIAS PERSONALES
  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_PARENTESCO(pv_codigo_opcion  in varchar2,      
                               C_LISTA           out ref_cursor,
                               pv_error          out varchar2)
  is
  BEGIN
    if pv_codigo_opcion = 'TAR_SOLI_TARJETA' then--Solicitud de tarjetas de credito
      OPEN C_LISTA FOR
        select codigo_parentesco, nombre 
        from vimacoop.sifv_parentescos
        where estado = '1'
        order by orden;
    else
      OPEN C_LISTA FOR
        select codigo_parentesco, nombre 
        from vimacoop.sifv_parentescos
        where estado = '1'
        and grado_consanguinidad = 2
        order by orden;
    end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception: LISTA PARENTESCO: ' || sqlerrm;
  END P_LISTA_PARENTESCO; 

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_REF_PERSONALES(pn_numero_solicitud       in number,
                                    pv_nombres                in varchar2,
                                    pv_identificacion         in varchar2,
                                    pv_direccion              in varchar2,
                                    pv_telefono               in varchar2,
                                    pn_codigo_parentesco      in number,
                                    pn_codigo_empresa         in number,
                                    pn_codigo_sucursal        in number,
                                    pn_codigo_agencia         in number,
                                    pn_codigo_usuario         in number,
                                    pv_nombre_maquina         in varchar2,
                                    pv_error                  out varchar2)
  is
    ln_num_registro     number:=0;
  BEGIN
    select nvl(max(num_registro),0)+1 
    into ln_num_registro
    from TC_REFERENCIAS_PERSONALES
    where numero_solicitud = pn_numero_solicitud;
    
    insert into TC_REFERENCIAS_PERSONALES
    values( pn_numero_solicitud,--  NUMBER not null,
            pv_nombres,--           VARCHAR2(100),
            pv_identificacion,
            pv_direccion,--         VARCHAR2(200),
            pv_telefono,--          VARCHAR2(10),
            pn_codigo_parentesco,-- NUMBER(4),
            sysdate,--fecha_registro    DATE,
            ln_num_registro,--      NUMBER not null,
            pn_codigo_empresa,--    NUMBER(4),
            pn_codigo_sucursal,--   NUMBER(4),
            pn_codigo_agencia,--    NUMBER(4),
            pn_codigo_usuario,--    NUMBER(5),
            pv_nombre_maquina --    VARCHAR2(200)
          );
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception: GUARDAR REF. PERSONALES: ' || sqlerrm;
  END P_GUARDA_REF_PERSONALES; 

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_REF_PERSONALES(pn_numero_solicitud    in number,
                                   C_LISTA                out ref_cursor,
                                   pv_error               out varchar2)
  is
  BEGIN
    OPEN C_LISTA FOR
      select rp.numero_solicitud,
             rp.nombres,
             rp.identificacion,
             rp.direccion,
             rp.telefono,
             rp.codigo_parentesco,
             (select nombre 
              from vimacoop.sifv_parentescos
              where codigo_parentesco = rp.codigo_parentesco) descripcion_parentesco,
             rp.fecha_registro,
             rp.num_registro
      from TC_REFERENCIAS_PERSONALES rp
      where rp.numero_solicitud =pn_numero_solicitud
      order by num_registro;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception: LISTA REF.PERSONALES: ' || sqlerrm;
  END P_LISTA_REF_PERSONALES; 

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_SOLICITUDES_PROB(pv_tipo_busqueda       in varchar2,
                                      pn_numero_solicitud    in number,
                                      pd_fecha_inicial       in date,
                                      pd_fecha_final         in date,
                                      C_LISTA                out ref_cursor,
                                      pv_error               out varchar2)
  is
  BEGIN
    if pv_tipo_busqueda = 'NS' then--Numero de Solicitud
      OPEN C_LISTA FOR
        select * from(
          select (select fecha_sistema 
                  from tc_estados_solicitud_tc
                  where numero_solicitud =tc.numero_solicitud
                  and estado_cred = 'A'
                  and modulo = 'AP'
                  and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                  where numero_solicitud =tc.numero_solicitud
                  and estado_cred = 'A'
                  and modulo = 'AP')) fecha_aprobacion,
                 tc.numero_solicitud,
                 s.numero_identificacion mcli_numero_id,
                 tc.codigo_socio,
                 f_nombre_socio(tc.codigo_socio) nombre_socio,
                 decode(tc.estado_cred,'A','APROBADO') estado_cred,
                 tc.cupo_aprobado,
                 tc.codigo_canal,
                 cc.descripcion_canal,
                 (select observaciones
                  from tc_estados_solicitud_tc
                  where numero_solicitud = tc.numero_solicitud
                  and estado_cred = 'A'
                  and fecha_sistema = (select max(fecha_sistema)
                                       from tc_estados_solicitud_tc
                                       where numero_solicitud = tc.numero_solicitud
                                       and estado_cred = 'A')) observacion
                 --tc.observacion
          from tc_solicitud_tc tc,
               vimacoop.pers_personas s,
               conf_canal cc
          where tc.codigo_socio = s.codigo_persona
          and tc.codigo_canal = cc.codigo_canal
          and tc.estado_cred = 'A') tab
        where tab.numero_solicitud = pn_numero_solicitud
        and numero_solicitud not in (select numero_solicitud 
                                     from TC_ACTAS_SOLICITUD_DET);
    end if;
    
    if pv_tipo_busqueda = 'FE' then--por fechas
      OPEN C_LISTA FOR
        select * from(
          select (select fecha_sistema 
                  from tc_estados_solicitud_tc
                  where numero_solicitud =tc.numero_solicitud
                  and estado_cred = 'A'
                  and modulo = 'AP'
                  and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                  where numero_solicitud =tc.numero_solicitud
                  and estado_cred = 'A'
                  and modulo = 'AP')) fecha_aprobacion,
                 tc.numero_solicitud,
                 s.numero_identificacion mcli_numero_id,
                 tc.codigo_socio,
                 f_nombre_socio(tc.codigo_socio) nombre_socio,
                 decode(tc.estado_cred,'A','APROBADO') estado_cred,
                 tc.cupo_aprobado,
                 tc.codigo_canal,
                 cc.descripcion_canal,
                 (select observaciones
                  from tc_estados_solicitud_tc
                  where numero_solicitud = tc.numero_solicitud
                  and estado_cred = 'A'
                  and fecha_sistema = (select max(fecha_sistema)
                                       from tc_estados_solicitud_tc
                                       where numero_solicitud = tc.numero_solicitud
                                       and estado_cred = 'A')) observacion,
                 --tc.observacion
                 tc.codigo_sucursal,
                 f_nombre_sucursal(tc.codigo_sucursal) nombre_sucursal
          from tc_solicitud_tc tc,
               vimacoop.pers_personas s,
               conf_canal cc
          where tc.codigo_socio = s.codigo_persona
          and tc.codigo_canal = cc.codigo_canal
          and tc.estado_cred = 'A') tab
        where trunc(tab.fecha_aprobacion) between pd_fecha_inicial and pd_fecha_final
        and numero_solicitud not in (select numero_solicitud 
                                     from TC_ACTAS_SOLICITUD_DET)
        order by fecha_aprobacion;
    end if;

    if pv_tipo_busqueda = 'FEC' then--por fechas para la opcion de ensobrado
      OPEN C_LISTA FOR
        select * from(
          select (select fecha_sistema 
                  from tc_estados_solicitud_tc
                  where numero_solicitud =tc.numero_solicitud
                  and estado_cred = 'A'
                  and modulo = 'AP'
                  and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                  where numero_solicitud =tc.numero_solicitud
                  and estado_cred = 'A'
                  and modulo = 'AP')) fecha_aprobacion,
                 tc.numero_solicitud,
                 s.numero_identificacion mcli_numero_id,
                 tc.codigo_socio,
                 f_nombre_socio(tc.codigo_socio) nombre_socio,
                 decode(tc.estado_cred,'A','APROBADO') estado_cred,
                 tc.cupo_aprobado,
                 tc.codigo_canal,
                 cc.descripcion_canal,
                 (select observaciones
                  from tc_estados_solicitud_tc
                  where numero_solicitud = tc.numero_solicitud
                  and estado_cred = 'A'
                  and fecha_sistema = (select max(fecha_sistema)
                                       from tc_estados_solicitud_tc
                                       where numero_solicitud = tc.numero_solicitud
                                       and estado_cred = 'A')) observacion,
                 --tc.observacion
                 tc.codigo_sucursal,
                 f_nombre_sucursal(tc.codigo_sucursal) nombre_sucursal
          from tc_solicitud_tc tc,
               vimacoop.pers_personas s,
               conf_canal cc
          where tc.codigo_socio = s.codigo_persona
          and tc.codigo_canal = cc.codigo_canal
          and tc.estado_cred = 'A') tab
        where trunc(tab.fecha_aprobacion) between pd_fecha_inicial and pd_fecha_final
        order by fecha_aprobacion;
    end if;
      
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception: LISTA SOLICITUDES APROB.: ' || sqlerrm;
  END P_LISTA_SOLICITUDES_PROB; 

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_ACTAS_SOLI_CAB(pv_accion             in varchar2,
                                    pv_observaciones      in varchar2,
                                    pd_fecha_acta         in date,
                                    pn_codigo_empresa     in number,
                                    pn_codigo_agencia     in number,
                                    pn_codigo_sucursal    in number,
                                    pn_codigo_usuario     in number,
                                    pv_nombre_maquina     in varchar2,
                                    pv_estado             in varchar2,
                                    pn_numero_acta        in out number,
                                    pv_error              out varchar2)
  is
    ln_numero_acta    number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      select nvl(max(numero_acta),0) +1 
      into ln_numero_acta
      from TC_ACTAS_SOLICITUD_CAB;
      
      insert into TC_ACTAS_SOLICITUD_CAB
      values(ln_numero_acta,--     NUMBER not null,
             pv_observaciones,--   VARCHAR2(500),
             pd_fecha_acta,--      DATE,
             pn_codigo_empresa,--  NUMBER(4),
             pn_codigo_agencia,--  NUMBER(4),
             pn_codigo_sucursal,-- NUMBER(4),
             pn_codigo_usuario,--  NUMBER(5),
             pv_nombre_maquina,--  VARCHAR2(200),
             sysdate,-- fecha_sistema   DATE,
             pv_estado --          VARCHAR2(1)
            );
            
      pn_numero_acta:=ln_numero_acta;     
    end if;      
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDA ACTAS CAB: ' || sqlerrm;
  END P_GUARDA_ACTAS_SOLI_CAB; 

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_ACTAS_SOLI_DET(pn_numero_acta        in number,
                                    pn_numero_solicitud   in number,
                                    pn_num_reg            in number,
                                    pv_error              out varchar2)
  is
    ln_numero_acta    number:=0;
  BEGIN
    insert into TC_ACTAS_SOLICITUD_DET
    values(pn_numero_acta,--      NUMBER not null,
           pn_numero_solicitud,-- NUMBER not null,
           pn_num_reg--          NUMBER
           );      
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDA ACTAS DET: ' || sqlerrm;
  END P_GUARDA_ACTAS_SOLI_DET; 

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSQUEDA_ACTAS_SOLICITUD(pv_tipo_busqueda      in varchar2,
                                       pd_fecha_inicial      in date,
                                       pd_fecha_final        in date,
                                       pn_numero_acta        in number,
                                       C_ACTAS               out ref_cursor,
                                       pv_error              out varchar2)
  is
  BEGIN
    if pv_tipo_busqueda = 'FE' then--Fechas
      OPEN C_ACTAS FOR
        select sc.numero_acta,
               sc.fecha_acta,
               sc.codigo_sucursal,
               f_nombre_sucursal(sc.codigo_sucursal) nombre_sucursal,
               sc.codigo_usuario,
               f_nombre_usuario(sc.codigo_usuario) nombre_usuario,
               sc.fecha_sistema,
               sc.estado 
        from TC_ACTAS_SOLICITUD_CAB SC
        where sc.fecha_acta between pd_fecha_inicial and pd_fecha_final
        order by sc.fecha_sistema;
    end if; 

    if pv_tipo_busqueda = 'NA' then--Numero de acta
      OPEN C_ACTAS FOR
        select sc.numero_acta,
               sc.fecha_acta,
               sc.codigo_sucursal,
               f_nombre_sucursal(sc.codigo_sucursal) nombre_sucursal,
               sc.codigo_usuario,
               f_nombre_usuario(sc.codigo_usuario) nombre_usuario,
               sc.fecha_sistema,
               sc.estado 
        from TC_ACTAS_SOLICITUD_CAB SC
        where sc.numero_acta = pn_numero_acta;
    end if; 

    
    if pv_tipo_busqueda = 'DE' then--Detalle 
      OPEN C_ACTAS FOR
        select (select fecha_sistema 
                from tc_estados_solicitud_tc
                where numero_solicitud =tc.numero_solicitud
                and estado_cred = 'A'
                and modulo = 'AP'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud =tc.numero_solicitud
                and estado_cred = 'A'
                and modulo = 'AP')) fecha_aprobacion,
               tc.numero_solicitud,
               s.numero_identificacion mcli_numero_id,
               tc.codigo_socio,
               f_nombre_socio(tc.codigo_socio) nombre_socio,
               decode(tc.estado_cred,'A','APROBADO') estado_cred,
               tc.cupo_aprobado,
               tc.codigo_canal,
               cc.descripcion_canal,
               --sc.observaciones observacion,
               (select observaciones
                  from tc_estados_solicitud_tc
                  where numero_solicitud = tc.numero_solicitud
                  and estado_cred = 'A'
                  and fecha_sistema = (select max(fecha_sistema)
                                       from tc_estados_solicitud_tc
                                       where numero_solicitud = tc.numero_solicitud
                                       and estado_cred = 'A')) observacion,
               
               sd.num_reg,
               sc.fecha_acta,
               'Eco. Juan Pablo Torres O.' firma_gerente,
               'Ing. Magally Marquez' firma_direc_serv_elec,
               'Ing. Tania Zaruma' firma_analista_serv_elec
        from tc_solicitud_tc tc,
             vimacoop.pers_personas s,
             conf_canal cc,
             TC_ACTAS_SOLICITUD_CAB sc,
             TC_ACTAS_SOLICITUD_DET sd
        where tc.codigo_socio = s.codigo_persona
        and tc.codigo_canal = cc.codigo_canal
        and tc.numero_solicitud = sd.numero_solicitud
        and sc.numero_acta = sd.numero_acta
        and sd.numero_acta = pn_numero_acta
        and tc.estado_cred = 'A'
        order by sd.num_reg;
    end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: BUSQUEDA ACTAS: ' || sqlerrm;
  END P_BUSQUEDA_ACTAS_SOLICITUD; 

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSQUEDA_SUCURSALES_SOLI(C_SUCURSALES          out ref_cursor,
                                       pv_error              out varchar2)
   is
  BEGIN
    OPEN C_SUCURSALES FOR
      select tab.*,
      F_NOMBRE_JEFE_AGEN_SUP_VEN(tab.codigo_sucursal) nombre_jefe_agencia,
      'Ing. Magally Marquez' direc_serv_elec
      from(select tc.codigo_sucursal,
                           f_nombre_sucursal(tc.codigo_sucursal) nombre_sucursal
                    from tc_solicitud_tc tc,
                         vimacoop.pers_personas s,
                         conf_canal cc
                    where tc.codigo_socio = s.codigo_persona
                    and tc.codigo_canal = cc.codigo_canal
                    and tc.estado_cred = 'A') 
      tab group by tab.codigo_sucursal, tab.nombre_sucursal
      order by tab.codigo_sucursal;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: BUSQUEDA SUCURSALES: ' || sqlerrm;
  END P_BUSQUEDA_SUCURSALES_SOLI; 

  --==AMPLIACION DE CUPO
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_SOCIOS_AMPLIACION_CUPO(pn_codigo_socio       in number,
                                           C_DATOS_SOCIO         out ref_cursor,
                                           pv_error              out varchar2)
  is
    ln_existe    number:=0;
  BEGIN
    select count(*)
    into ln_existe
    from tc_tarjetas_activas
    where codigo_socio = pn_codigo_socio
    and estado_tarjeta = 0
    and id_numero_tarjeta = (select max(id_numero_tarjeta) from tc_tarjetas_activas
                             where codigo_socio = pn_codigo_socio
                             and estado_tarjeta = 0);
                         
    if ln_existe = 0 then
      pv_error:='El socio ' || pn_codigo_socio || ' no tiene niguna tarjeta activa';
      return;
    end if;
    
    OPEN C_DATOS_SOCIO FOR
      select tc.fecha_solicitud,
             tc.numero_solicitud,
             tc.codigo_socio,
             f_nombre_socio(tc.codigo_socio) nombre_socio,
             s.numero_identificacion  mcli_numero_id,
             tc.cupo_solicitado,
             tc.cupo_aprobado,
             tc.nombre_plastico,
             tc.lugar_direccion,
             tc.direccion,
             tc.estado_cred,
             tc.codigo_canal,
             (select descripcion_canal 
              from conf_canal
              where codigo_canal = tc.codigo_canal) descripcion_canal,
              (select id_numero_tarjeta 
              from tc_tarjetas_activas
              where codigo_socio = tc.codigo_socio
              and estado_tarjeta = 0
              and id_numero_tarjeta = (select max(id_numero_tarjeta) from tc_tarjetas_activas
                                       where codigo_socio = tc.codigo_socio
                                       and estado_tarjeta = 0)) id_numero_tarjeta
      from tc_solicitud_tc tc,
           vimacoop.pers_personas s
      where tc.codigo_socio = pn_codigo_socio
      and tc.codigo_socio = s.codigo_persona
      and tc.estado_cred = 'E';
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: BUSQUEDA SOLICITUDES: ' || sqlerrm;
  END P_DATOS_SOCIOS_AMPLIACION_CUPO; 

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_EST_AMP_CUPO_TAR_ADI(pn_numero_ampliacion     in number,
                                           pv_estado_ampliacion     in varchar2,
                                           pn_codigo_agencia        in number,
                                           pn_codigo_sucursal       in number,
                                           pn_codigo_usuario        in number,
                                           pv_nombre_maquina        in varchar2,
                                           pn_codigo_canal          in number,
                                           pv_proceso               in varchar2,
                                           pv_observaciones         in varchar2,
                                           pv_error                 out varchar2)
  is
    ln_num_reg       number:=0;
  BEGIN
    select nvl(max(num_reg),0) + 1
    into ln_num_reg
    from TC_ESTADOS_AMP_CUPO_TAR_ADI;
        
    insert into TC_ESTADOS_AMP_CUPO_TAR_ADI
    values( pn_numero_ampliacion,-- NUMBER,
            pv_estado_ampliacion,-- VARCHAR2(1),
            pn_codigo_agencia,--    NUMBER(4),
            pn_codigo_sucursal,--   NUMBER(4),
            pn_codigo_usuario,--    NUMBER(5),
            pv_nombre_maquina,--    VARCHAR2(200),
            sysdate,-- fecha_sistema     DATE,
            pn_codigo_canal,
            ln_num_reg, --           NUMBER
            pv_proceso,
            pv_observaciones
           );
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDAR ESTADOS AMPLIACION TARJETA ADICIONAL: ' || sqlerrm;
  END P_GUARDAR_EST_AMP_CUPO_TAR_ADI; 

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_AMPLIACION_CUPO(pn_numero_solicitud        in number,
                                      pn_codigo_socio            in number,
                                      pn_cupo_actual             in number,
                                      pn_cupo_solicitado         in number,
                                      pv_estado_solicitud_amp    in varchar2,
                                      pn_codigo_empresa          in number,
                                      pn_codigo_agencia          in number,
                                      pn_codigo_sucursal         in number,
                                      pn_codigo_usuario          in number,
                                      pv_nombre_maquina          in varchar2,
                                      pn_codigo_canal            in number,
                                      pv_observaciones           in varchar2,
                                      pv_tipo_solicitud          in varchar2,
                                      pv_id_numero_tarjeta       in varchar2,
                                      pn_numero_ampliacion       in out number,
                                      pv_error                   out varchar2)
   is
     ln_numero_ampliacion     number:=0;
     lv_estado_solic_amp      varchar2(1):=null;
     ln_existe_solicitud      number:=0;
  BEGIN
    select count(*)
    into ln_existe_solicitud 
    from TC_AMPLIACION_CUPO
    where numero_ampliacion = pn_numero_ampliacion;

    if ln_existe_solicitud = 0 then
      begin
        select nvl(max(numero_ampliacion),0) + 1
        into ln_numero_ampliacion
        from TC_AMPLIACION_CUPO;
        
        insert into TC_AMPLIACION_CUPO
        values( ln_numero_ampliacion,--    NUMBER not null,
                pn_numero_solicitud,--     NUMBER not null,
                pn_codigo_socio,
                pn_cupo_actual,--          NUMBER(16,2),
                pn_cupo_solicitado,--      NUMBER(16,2),
                'P',--pv_estado_solicitud_amp,-- VARCHAR2(1),
                pn_codigo_empresa,--       NUMBER(4),
                pn_codigo_agencia,--       NUMBER(4),
                pn_codigo_sucursal,--      NUMBER(4),
                pn_codigo_usuario,--       NUMBER(5),
                pv_nombre_maquina,--       VARCHAR2(200),
                sysdate,--fecha_solicitud_amp  DATE,
                null, --observaciones        VARCHAR2(500)
                pn_codigo_canal,
                null,--cupo_aprobado        NUMBER(16,2),
                null,--observaciones_aprob  VARCHAR2(500),
                null,--codigo_suc_aprob     NUMBER(4),
                null,--codigo_usu_aprob     NUMBER(5),
                null,--nombre_maquina_aprob VARCHAR2(200),
                null,--fecha_aprobacion     DATE
                pv_tipo_solicitud,
                pv_id_numero_tarjeta,
                null,
                null,
                null,
                null,
                null
              );
        pn_numero_ampliacion:=ln_numero_ampliacion;
      exception when others then
        pv_error:= 'Exception GUARDAR AMPLIACION: ' || sqlerrm;
        return;
      end;
      
      --==Guardamos el estado de la solicitud.
      begin
        P_GUARDAR_EST_AMP_CUPO_TAR_ADI(pn_numero_ampliacion,--     in number,
                                       'P',--pv_estado_solicitud_amp,--     in varchar2,
                                       pn_codigo_agencia,--        in number,
                                       pn_codigo_sucursal,--       in number,
                                       pn_codigo_usuario,--        in number,
                                       pv_nombre_maquina,--        in varchar2,
                                       pn_codigo_canal,
                                       'AC',
                                       'SOLICITUD AMPLIACION DE CUPO',
                                       pv_error --                 out varchar2
                                       );
        if pv_error is not null then
          pv_error:='Error GUARDAR ESTADOS AMP.CUPO' || pv_error;
        end if;                             
      exception when others then
        pv_error:='Exception GUARDAR ESTADOS AMP.CUPO: ' || sqlerrm;
        return;
      end;
    else
      begin
        select estado_solicitud_amp
        into lv_estado_solic_amp
        from TC_AMPLIACION_CUPO
        where numero_ampliacion = pn_numero_ampliacion;
      exception when others then
        pv_error:= 'Exception Obtener estado solicitud ampliacion: ' || sqlerrm;
        return;
      end;
      
      --P = PENDIENTE
      --R = REVISION
      --D = DEVOLUCION
      if lv_estado_solic_amp not in ('P','R','D') then
        pv_error:='Solo se puede actualizar cuando la solicitud esta en PENDIENTE o REVISION.';
        return;
      end if;
      
      begin
        update TC_AMPLIACION_CUPO
        set cupo_solicitado = pn_cupo_solicitado,
            estado_solicitud_amp = pv_estado_solicitud_amp,
            observaciones = case when lv_estado_solic_amp <> 'P' then pv_observaciones else '' end
        where numero_ampliacion = pn_numero_ampliacion;
      exception when others then
        pv_error:= 'Exception ACTUALIZAR AMPLIACION: ' || sqlerrm;
        return;
      end;
      
      --==Guardamos el estado de la solicitud.
      begin
        P_GUARDAR_EST_AMP_CUPO_TAR_ADI(pn_numero_ampliacion,--     in number,
                                       'P',--pv_estado_solicitud_amp,--     in varchar2,
                                       pn_codigo_agencia,--        in number,
                                       pn_codigo_sucursal,--       in number,
                                       pn_codigo_usuario,--        in number,
                                       pv_nombre_maquina,--        in varchar2,
                                       pn_codigo_canal,
                                       'AC',
                                       case when lv_estado_solic_amp <> 'P' then pv_observaciones else 'ACTUALIZACION PENDIENTE SOLICITUD AMPLIACION DE CUPO' end,
                                       pv_error --                 out varchar2
                                       );
        if pv_error is not null then
          pv_error:='Error GUARDAR ESTADOS AMP.CUPO' || pv_error;
        end if;                             
      exception when others then
        pv_error:='Exception GUARDAR ESTADOS AMP.CUPO: ' || sqlerrm;
        return;
      end;
    end if;      
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: BUSQUEDA SOLICITUDES: ' || sqlerrm;
  END P_GUARDAR_AMPLIACION_CUPO; 

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_AMPLIACION_CUPO(pv_tipo_busqueda     in varchar2,
                                    pd_fecha_inicial     in date,
                                    pd_fecha_final       in date,
                                    pv_param_varchar     in varchar2,
                                    pn_param_number      in number,
                                    C_DATOS_AMP_CUPO     out ref_cursor,
                                    pv_error             out varchar2)
  is
  BEGIN
    if pv_tipo_busqueda = 'FE' then--por fechas
      OPEN C_DATOS_AMP_CUPO FOR
        select ac.numero_ampliacion,
               ac.numero_solicitud,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombre_socio,
               ac.cupo_actual,
               ac.cupo_solicitado,
               case when ac.estado_solicitud_amp = 'A' then 'PRE-APROBADO'
                    when ac.estado_solicitud_amp = 'P' then 'PENDIENTE'
                    when ac.estado_solicitud_amp = 'R' then 'REVISION'
                    when ac.estado_solicitud_amp = 'N' then 'NEGADO'
                    when ac.estado_solicitud_amp = 'D' then 'DEVOLUCION'
                    when ac.estado_solicitud_amp = 'E' then 'ENTREGADO'
                      else 'NO DEFINIDO' end estado_solicitud_amp,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) nombre_sucursal,
               ac.codigo_usuario,
               f_nombre_usuario(ac.codigo_usuario) nombre_usuario,
               ac.fecha_solicitud_amp,
               ac.codigo_canal,
               cc.descripcion_canal
        from TC_AMPLIACION_CUPO ac,
             conf_canal cc
        where ac.codigo_canal = cc.codigo_canal
        and trunc(ac.fecha_solicitud_amp) between pd_fecha_inicial and pd_fecha_final
        order by ac.fecha_solicitud_amp;
    end if;
    
    if pv_tipo_busqueda = 'ES' then--por estados
      OPEN C_DATOS_AMP_CUPO FOR
        select ac.numero_ampliacion,
               ac.numero_solicitud,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombre_socio,
               ac.cupo_actual,
               ac.cupo_solicitado,
               case when ac.estado_solicitud_amp = 'A' then 'PRE-APROBADO'
                    when ac.estado_solicitud_amp = 'P' then 'PENDIENTE'
                    when ac.estado_solicitud_amp = 'R' then 'REVISION'
                    when ac.estado_solicitud_amp = 'N' then 'NEGADO'
                    when ac.estado_solicitud_amp = 'D' then 'DEVOLUCION'
                    when ac.estado_solicitud_amp = 'E' then 'ENTREGADO'
                      else 'NO DEFINIDO' end estado_solicitud_amp,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) nombre_sucursal,
               ac.codigo_usuario,
               f_nombre_usuario(ac.codigo_usuario) nombre_usuario,
               ac.fecha_solicitud_amp,
               ac.codigo_canal,
               cc.descripcion_canal
        from TC_AMPLIACION_CUPO ac,
             conf_canal cc
        where ac.codigo_canal = cc.codigo_canal
        and ac.estado_solicitud_amp = pv_param_varchar
        and trunc(ac.fecha_solicitud_amp) between pd_fecha_inicial and pd_fecha_final
        order by ac.fecha_solicitud_amp;
    end if;
    
    if pv_tipo_busqueda = 'NA' then--por numero de ampliacion
      OPEN C_DATOS_AMP_CUPO FOR
        select ac.numero_ampliacion,
               ac.numero_solicitud,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombre_socio,
               ac.cupo_actual,
               ac.cupo_solicitado,
               case when ac.estado_solicitud_amp = 'A' then 'PRE-APROBADO'
                    when ac.estado_solicitud_amp = 'P' then 'PENDIENTE'
                    when ac.estado_solicitud_amp = 'R' then 'REVISION'
                    when ac.estado_solicitud_amp = 'N' then 'NEGADO'
                    when ac.estado_solicitud_amp = 'D' then 'DEVOLUCION'
                    when ac.estado_solicitud_amp = 'E' then 'ENTREGADO'
                      else 'NO DEFINIDO' end estado_solicitud_amp,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) nombre_sucursal,
               ac.codigo_usuario,
               f_nombre_usuario(ac.codigo_usuario) nombre_usuario,
               ac.fecha_solicitud_amp,
               ac.codigo_canal,
               cc.descripcion_canal
        from TC_AMPLIACION_CUPO ac,
             conf_canal cc
        where ac.codigo_canal = cc.codigo_canal
        and ac.numero_ampliacion = pn_param_number
        order by ac.fecha_solicitud_amp;
    end if;
    
    if pv_tipo_busqueda = 'CS' then--por codigo socio
      OPEN C_DATOS_AMP_CUPO FOR
        select ac.numero_ampliacion,
               ac.numero_solicitud,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombre_socio,
               ac.cupo_actual,
               ac.cupo_solicitado,
               case when ac.estado_solicitud_amp = 'A' then 'PRE-APROBADO'
                    when ac.estado_solicitud_amp = 'P' then 'PENDIENTE'
                    when ac.estado_solicitud_amp = 'R' then 'REVISION'
                    when ac.estado_solicitud_amp = 'N' then 'NEGADO'
                    when ac.estado_solicitud_amp = 'D' then 'DEVOLUCION'
                    when ac.estado_solicitud_amp = 'E' then 'ENTREGADO'
                      else 'NO DEFINIDO' end estado_solicitud_amp,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) nombre_sucursal,
               ac.codigo_usuario,
               f_nombre_usuario(ac.codigo_usuario) nombre_usuario,
               ac.fecha_solicitud_amp,
               ac.codigo_canal,
               cc.descripcion_canal
        from TC_AMPLIACION_CUPO ac,
             conf_canal cc
        where ac.codigo_canal = cc.codigo_canal
        and ac.codigo_socio = pn_param_number
        order by ac.fecha_solicitud_amp;
    end if;    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: BUSCA AMPLIACION: ' || sqlerrm;
  END P_BUSCA_AMPLIACION_CUPO; 

  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_AMPLIACION_CUPO(pn_numero_ampliacion     in number,
                                    C_DATOS_SOLI_AMP_CUPO    out ref_cursor,
                                    C_DATOS_SOLICITUD        out ref_cursor,
                                    C_ING_EGR_TC_I           out ref_cursor,
                                    C_ING_EGR_TC_E           out ref_cursor,
                                    C_ACT_PAS_TC_A           out ref_cursor,
                                    C_ACT_PAS_TC_P           out ref_cursor,
                                    pv_error                 out varchar2)
  is
  ln_codigo_socio     number:=0;
  ln_numero_solicitud number:=0;
  BEGIN
    begin
      select ac.numero_solicitud, ac.codigo_socio
      into ln_numero_solicitud, ln_codigo_socio 
      from TC_AMPLIACION_CUPO ac
      where ac.numero_ampliacion = pn_numero_ampliacion;
    exception when others then 
      pv_error:='Exception: Obtener datos de la solicitud' || sqlerrm;
      return;
    end; 
    
    OPEN C_DATOS_SOLI_AMP_CUPO FOR 
      select ac.numero_ampliacion,
             ac.numero_solicitud,
             ac.codigo_socio,
             f_nombre_socio(ac.codigo_socio) nombre_socio,
             s.numero_identificacion mcli_numero_id,
             ac.cupo_actual,
             ac.cupo_solicitado,
             ac.estado_solicitud_amp,
             ac.fecha_solicitud_amp,
             ac.observaciones,
             ac.id_numero_tarjeta,
             ac.codigo_canal,
             cc.descripcion_canal
      from TC_AMPLIACION_CUPO ac,
           conf_canal cc,
           vimacoop.pers_personas s
      where ac.numero_ampliacion = pn_numero_ampliacion
      and ac.codigo_canal = cc.codigo_canal
      and ac.codigo_socio = s.codigo_persona;
      
      OPEN C_DATOS_SOLICITUD FOR
        select tc.fecha_solicitud,
               tc.numero_solicitud,
               tc.vinculado,
               tc.bin,
               tc.email,
               tc.tipo_cobro,
               tc.tipo_pago,
               tc.codigo_socio,
               f_nombre_socio(tc.codigo_socio) nombre_socio,
               s.numero_identificacion  mcli_numero_id,
               tc.cupo_solicitado,
               tc.cupo_aprobado,
               tc.nombre_plastico,
               tc.lugar_direccion,
               tc.direccion,
               tc.estado_cred,
               tc.codigo_canal,
               (select descripcion_canal 
                from conf_canal
                where codigo_canal = tc.codigo_canal) descripcion_canal,
               (select id_numero_tarjeta 
              from tc_tarjetas_activas
              where codigo_socio = tc.codigo_socio
              and estado_tarjeta = 0
              and id_numero_tarjeta = (select max(id_numero_tarjeta) from tc_tarjetas_activas
                                       where codigo_socio = tc.codigo_socio
                                       and estado_tarjeta = 0)) id_numero_tarjeta,
              tc.nombre_plastico,
              tc.cuen_numero_cuenta                          
        from tc_solicitud_tc tc,
             vimacoop.pers_personas s
        where tc.numero_solicitud = ln_numero_solicitud
        and tc.codigo_socio = s.codigo_persona
        and tc.estado_cred = 'E';
        
        PK_TARJETAS_CREDITO.P_REC_INF_FINAN_FLUJO_CAJA (1,
                                                        ln_codigo_socio,
                                                        ln_numero_solicitud,
                                                        C_ING_EGR_TC_I,
                                                        C_ING_EGR_TC_E,
                                                        C_ACT_PAS_TC_A,
                                                        C_ACT_PAS_TC_P);
        
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: BUSCA AMPLIACION CUPO: ' || sqlerrm;
  END P_DATOS_AMPLIACION_CUPO; 

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_OBS_REVISION_AMP_CUPO(pn_numero_ampliacion     in number,
                                            pv_estado_solicitud_amp  in varchar2,
                                            pv_observaciones         in varchar2,
                                            pn_codigo_agencia        in number,
                                            pn_codigo_sucursal       in number,
                                            pn_codigo_usuario        in number,
                                            pv_nombre_maquina        in varchar2,
                                            pn_codigo_canal          in number,
                                            pv_error                 out varchar2)
  is
    ln_num_reg       number:=0;
  BEGIN
    begin
      update TC_AMPLIACION_CUPO
      set observaciones = pv_observaciones,
          estado_solicitud_amp = pv_estado_solicitud_amp
      where numero_ampliacion = pn_numero_ampliacion;
    exception when others then
      pv_error:= 'Exception ACTUALIZAR AMPLIACION OBS: ' || sqlerrm;
      return;
    end;
    
    --==Guardamos el estado de la solicitud.
    begin
      P_GUARDAR_EST_AMP_CUPO_TAR_ADI(pn_numero_ampliacion,--     in number,
                                     pv_estado_solicitud_amp,--     in varchar2,
                                     pn_codigo_agencia,--        in number,
                                     pn_codigo_sucursal,--       in number,
                                     pn_codigo_usuario,--        in number,
                                     pv_nombre_maquina,--        in varchar2,
                                     pn_codigo_canal,
                                     'AC',
                                     pv_observaciones,
                                     pv_error --                 out varchar2
                                     );
      if pv_error is not null then
        pv_error:='Error GUARDAR ESTADOS AMP.CUPO OBS: ' || pv_error;
      end if;                             
    exception when others then
      pv_error:='Exception GUARDAR ESTADOS AMP.CUPO OBS: ' || sqlerrm;
      return;
    end;
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDAR ESTADOS AMPLIACION OBS: ' || sqlerrm;
  END P_GUARDAR_OBS_REVISION_AMP_CUPO; 

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_PRE_APROB_AMP_CUPO(pn_numero_ampliacion     in number,
                                         pv_estado_solicitud_amp  in varchar2,
                                         pn_cupo_aprobado         in number,
                                         pv_observaciones_aprob   in varchar2,
                                         pn_codigo_empresa        in number,
                                         pn_codigo_agencia        in number,
                                         pn_codigo_sucursal       in number,
                                         pn_codigo_usuario        in number,
                                         pv_nombre_maquina        in varchar2,
                                         pn_codigo_canal          in number,
                                         pv_error                 out varchar2)
  is
    ln_num_reg       number:=0;
  BEGIN
    begin
      update TC_AMPLIACION_CUPO
      set estado_solicitud_amp = pv_estado_solicitud_amp,
          cupo_aprobado = pn_cupo_aprobado,--        NUMBER(16,2),
          observaciones_aprob_neg_dev = pv_observaciones_aprob,-- VARCHAR2(500),
          codigo_suc_aprob_neg_dev = pn_codigo_sucursal,--    NUMBER(4),
          codigo_usu_aprob_neg_dev = pn_codigo_usuario,--   NUMBER(5),
          nombre_maquina_aprob_neg_dev = pv_nombre_maquina,-- VARCHAR2(200),
          fecha_aprob_neg_dev = sysdate --    DATE
      where numero_ampliacion = pn_numero_ampliacion
      and codigo_empresa = pn_codigo_empresa;   
    exception when others then
      pv_error:= 'Exception ACTUALIZAR AMPLIACION PREAPROBACION: ' || sqlerrm;
      return;
    end;
    
    --==Guardamos el estado de la solicitud.
    begin
      P_GUARDAR_EST_AMP_CUPO_TAR_ADI(pn_numero_ampliacion,--     in number,
                                     pv_estado_solicitud_amp,--     in varchar2,
                                     pn_codigo_agencia,--        in number,
                                     pn_codigo_sucursal,--       in number,
                                     pn_codigo_usuario,--        in number,
                                     pv_nombre_maquina,--        in varchar2,
                                     pn_codigo_canal,
                                     'AC',
                                     pv_observaciones_aprob,
                                     pv_error --                 out varchar2
                                     );
      if pv_error is not null then
        pv_error:='Error GUARDAR ESTADOS AMP.CUPO PREAPROBACION: ' || pv_error;
      end if;                             
    exception when others then
      pv_error:='Exception GUARDAR ESTADOS AMP.CUPO PREAPROBACION: ' || sqlerrm;
      return;
    end;
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDAR ESTADOS PREAPROBACION OBS: ' || sqlerrm;
  END P_GUARDAR_PRE_APROB_AMP_CUPO; 

  --===============================================================
  --===============================================================
  PROCEDURE P_LISTA_SOLICITUDES_APROB_AMP_CUPO(pv_tipo_busqueda    in varchar2,
                                               pd_fecha_ini        in date,
                                               pd_fecha_fin        in date,
                                               pn_param_number     in number,
                                               pv_param_varchar    in varchar2,
                                               C_LISTA_SOLI        OUT ref_cursor,
                                               pv_error            out varchar2)
  is
    ln_num_reg       number:=0;
  BEGIN
    if pv_tipo_busqueda = 'TO' then
      OPEN C_LISTA_SOLI FOR
        select ac.numero_ampliacion,
               ac.numero_solicitud,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombre_socio,
               ac.cupo_solicitado,
               ac.cupo_aprobado,
               ac.estado_solicitud_amp,
               case when ac.estado_solicitud_amp = 'P' then 'PROBADO'
                    when ac.estado_solicitud_amp = 'N' then 'NEGADO'
                    when ac.estado_solicitud_amp = 'D' then 'DEVOLUCION'
                    when ac.estado_solicitud_amp = 'A' then 'APROBADO' 
                      else 'NO DEFINIDO' end descripcion_estado, 
               ac.observaciones_aprob_neg_dev,
               ac.codigo_suc_aprob_neg_dev,
               f_nombre_sucursal(ac.codigo_suc_aprob_neg_dev) descripcion_suc_aprob,
               ac.codigo_usu_aprob_neg_dev,
               f_nombre_usuario(ac.codigo_usu_aprob_neg_dev) nombre_usuario_aprob,
               ac.fecha_aprob_neg_dev,
               tc.bin,
               (select modelo_tarjeta 
                from tc_calificacion_equifax 
                where codigo_socio=tc.codigo_socio 
                and numero_solicitud=tc.numero_solicitud) marca,
                ac.id_numero_tarjeta,
                (select numero_identificacion 
                from vimacoop.pers_personas
                where codigo_persona = tc.codigo_socio) numero_identificacion
        from TC_AMPLIACION_CUPO ac,
             tc_solicitud_tc tc
        where estado_solicitud_amp = 'A'
        and ac.numero_solicitud = tc.numero_solicitud
        order by ac.numero_ampliacion;
      end if;
      
      if pv_tipo_busqueda = 'FE' then
        OPEN C_LISTA_SOLI FOR
          select ac.numero_ampliacion,
                 ac.numero_solicitud,
                 ac.codigo_socio,
                 f_nombre_socio(ac.codigo_socio) nombre_socio,
                 ac.cupo_solicitado,
                 ac.cupo_aprobado,
                 ac.estado_solicitud_amp,
                 case when ac.estado_solicitud_amp = 'P' then 'PROBADO'
                      when ac.estado_solicitud_amp = 'N' then 'NEGADO'
                      when ac.estado_solicitud_amp = 'D' then 'DEVOLUCION'
                      when ac.estado_solicitud_amp = 'A' then 'APROBADO' 
                        else 'NO DEFINIDO' end descripcion_estado, 
                 ac.observaciones_aprob_neg_dev,
                 ac.codigo_suc_aprob_neg_dev,
                 f_nombre_sucursal(ac.codigo_suc_aprob_neg_dev) descripcion_suc_aprob,
                 ac.codigo_usu_aprob_neg_dev,
                 f_nombre_usuario(ac.codigo_usu_aprob_neg_dev) nombre_usuario_aprob,
                 ac.fecha_aprob_neg_dev,
                 tc.bin,
                 (select modelo_tarjeta 
                  from tc_calificacion_equifax 
                  where codigo_socio=tc.codigo_socio 
                  and numero_solicitud=tc.numero_solicitud) marca,
                  ac.id_numero_tarjeta,
                (select numero_identificacion 
                from vimacoop.pers_personas
                where codigo_persona = tc.codigo_socio) numero_identificacion
          from TC_AMPLIACION_CUPO ac,
               tc_solicitud_tc tc
          where estado_solicitud_amp = 'A'
          and ac.numero_solicitud = tc.numero_solicitud
          and trunc(ac.fecha_aprob_neg_dev) between pd_fecha_ini and pd_fecha_fin
          order by ac.numero_ampliacion;
      end if;
      
      if pv_tipo_busqueda = 'NA' then
        OPEN C_LISTA_SOLI FOR
          select ac.numero_ampliacion,
                 ac.numero_solicitud,
                 ac.codigo_socio,
                 f_nombre_socio(ac.codigo_socio) nombre_socio,
                 ac.cupo_solicitado,
                 ac.cupo_aprobado,
                 ac.estado_solicitud_amp,
                 case when ac.estado_solicitud_amp = 'P' then 'PROBADO'
                      when ac.estado_solicitud_amp = 'N' then 'NEGADO'
                      when ac.estado_solicitud_amp = 'D' then 'DEVOLUCION'
                      when ac.estado_solicitud_amp = 'A' then 'APROBADO' 
                        else 'NO DEFINIDO' end descripcion_estado, 
                 ac.observaciones_aprob_neg_dev,
                 ac.codigo_suc_aprob_neg_dev,
                 f_nombre_sucursal(ac.codigo_suc_aprob_neg_dev) descripcion_suc_aprob,
                 ac.codigo_usu_aprob_neg_dev,
                 f_nombre_usuario(ac.codigo_usu_aprob_neg_dev) nombre_usuario_aprob,
                 ac.fecha_aprob_neg_dev,
                 tc.bin,
                 (select modelo_tarjeta 
                  from tc_calificacion_equifax 
                  where codigo_socio=tc.codigo_socio 
                  and numero_solicitud=tc.numero_solicitud) marca,
                  ac.id_numero_tarjeta,
                (select numero_identificacion 
                from vimacoop.pers_personas
                where codigo_persona = tc.codigo_socio) numero_identificacion
          from TC_AMPLIACION_CUPO ac,
               tc_solicitud_tc tc
          where estado_solicitud_amp = 'A'
          and ac.numero_solicitud = tc.numero_solicitud
          and ac.numero_ampliacion = pn_param_number
          order by ac.numero_ampliacion;
      end if;

      if pv_tipo_busqueda = 'SO' then
        OPEN C_LISTA_SOLI FOR
          select * from (
          select ac.numero_ampliacion,
                 ac.numero_solicitud,
                 ac.codigo_socio,
                 f_nombre_socio(ac.codigo_socio) nombre_socio,
                 ac.cupo_solicitado,
                 ac.cupo_aprobado,
                 ac.estado_solicitud_amp,
                 case when ac.estado_solicitud_amp = 'P' then 'PROBADO'
                      when ac.estado_solicitud_amp = 'N' then 'NEGADO'
                      when ac.estado_solicitud_amp = 'D' then 'DEVOLUCION'
                      when ac.estado_solicitud_amp = 'A' then 'APROBADO' 
                        else 'NO DEFINIDO' end descripcion_estado, 
                 ac.observaciones_aprob_neg_dev,
                 ac.codigo_suc_aprob_neg_dev,
                 f_nombre_sucursal(ac.codigo_suc_aprob_neg_dev) descripcion_suc_aprob,
                 ac.codigo_usu_aprob_neg_dev,
                 f_nombre_usuario(ac.codigo_usu_aprob_neg_dev) nombre_usuario_aprob,
                 ac.fecha_aprob_neg_dev,
                 tc.bin,
                 (select modelo_tarjeta 
                  from tc_calificacion_equifax 
                  where codigo_socio=tc.codigo_socio 
                  and numero_solicitud=tc.numero_solicitud) marca,
                  ac.id_numero_tarjeta,
                (select numero_identificacion 
                from vimacoop.pers_personas
                where codigo_persona = tc.codigo_socio) numero_identificacion
          from TC_AMPLIACION_CUPO ac,
               tc_solicitud_tc tc
          where estado_solicitud_amp = 'A'
          and ac.numero_solicitud = tc.numero_solicitud
          )tab where upper(tab.nombre_socio) like '%'||pv_param_varchar||'%'
          order by tab.numero_ampliacion;
      end if;

  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDAR ESTADOS AMPLIACION OBS: ' || sqlerrm;
  END P_LISTA_SOLICITUDES_APROB_AMP_CUPO; 

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_APROB_AMP_CUPO(pn_numero_ampliacion     in number,
                                     pv_estado_solicitud_amp  in varchar2,
                                     pn_codigo_empresa        in number,
                                     pn_codigo_agencia        in number,
                                     pn_codigo_sucursal       in number,
                                     pn_codigo_usuario        in number,
                                     pv_nombre_maquina        in varchar2,
                                     pn_codigo_canal          in number,
                                     pv_observaciones         in varchar2,
                                     pv_error                 out varchar2)
  is
    ln_num_reg       number:=0;
  BEGIN
    begin
      update TC_AMPLIACION_CUPO
      set estado_solicitud_amp = pv_estado_solicitud_amp,
          observaciones_aprobacion = pv_observaciones,
          codigo_suc_aprobacion = pn_codigo_sucursal,
          codigo_usu_aprobacion = pn_codigo_usuario,
          nombre_maquina_aprobacion = pv_nombre_maquina,
          fecha_aprobacion = sysdate
      where numero_ampliacion = pn_numero_ampliacion
      and codigo_empresa = pn_codigo_empresa;   
    exception when others then
      pv_error:= 'Exception ACTUALIZAR AMPLIACION APROBACION: ' || sqlerrm;
      return;
    end;
    
    --==Guardamos el estado de la solicitud.
    begin
      P_GUARDAR_EST_AMP_CUPO_TAR_ADI(pn_numero_ampliacion,--     in number,
                                     pv_estado_solicitud_amp,--     in varchar2,
                                     pn_codigo_agencia,--        in number,
                                     pn_codigo_sucursal,--       in number,
                                     pn_codigo_usuario,--        in number,
                                     pv_nombre_maquina,--        in varchar2,
                                     pn_codigo_canal,
                                     'AC',
                                     pv_observaciones,
                                     pv_error --                 out varchar2
                                     );
      if pv_error is not null then
        pv_error:='Error GUARDAR ESTADOS AMP.CUPO APROBACION: ' || pv_error;
      end if;                             
    exception when others then
      pv_error:='Exception GUARDAR ESTADOS AMP.CUPO APROBACION: ' || sqlerrm;
      return;
    end;
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDAR ESTADOS AMPLIACION OBS: ' || sqlerrm;
  END P_GUARDAR_APROB_AMP_CUPO; 

  --==REPOSICION TARJETA
  --===============================================================
  --===============================================================
  PROCEDURE P_VALIDA_TARJETA_SOCIO(pn_codigo_socio     in number,
                                   C_DATOS_TARJETA      out ref_cursor,
                                   pv_error             out varchar2)
  is
    ln_existe_tarjeta     number:=0;
  BEGIN
    select count(*)
    into ln_existe_tarjeta
    from tc_tarjetas_activas
    where codigo_socio = pn_codigo_socio
    and estado_tarjeta = 0;
    
    if ln_existe_tarjeta > 0 then
      pv_error:='El socio tiene una tarjeta activa, no se puede generar la reposicion.';
      return;
    end if;
    
    OPEN C_DATOS_TARJETA FOR
      select ta.codigo_empresa,
             ta.codigo_sucursal,
             ta.codigo_usuario,
             ta.fecha_sistema,
             ta.codigo_socio,
             ta.codigo_cliente,
             ta.codigo_oficina,
             2 codigo_vendedor,
             ta.nombre_plastico,
             ta.bin,
             '00' codigo_afinidad,
             ta.cupo,
             codigo_modo_debito,
             ta.id_numero_tarjeta,
             ta.cuen_numero_cuenta,
             ta.estado_tarjeta,
             ta.codigo_usuario_modifica,
             ta.fecha_sistema_modifica,
             ta.secuencia_tarjeta_coop,
             ta.forma_pago,
             ta.proceso,
             ta.tipo_tarjeta, s.numero_identificacion
      from tc_tarjetas_activas ta,
           vimacoop.pers_personas s
      where ta.codigo_socio = pn_codigo_socio
      and ta.codigo_socio = s.codigo_persona
      and ta.id_numero_tarjeta = (select max(id_numero_tarjeta)
                                  from tc_tarjetas_activas
                                  where codigo_socio = pn_codigo_socio);
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception: VALIDA TARJETA REPOSICION: ' || sqlerrm;
  END P_VALIDA_TARJETA_SOCIO; 

  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_IMP_REPOSICION(pn_codigo_socio        in number,
                                   pv_id_numero_tarjeta   in varchar2,
                                   C_DATOS_TARJETA        out ref_cursor,
                                   pv_error               out varchar2)
  is
    ln_existe_tarjeta     number:=0;
  BEGIN
    OPEN C_DATOS_TARJETA FOR
      select ta.fecha_sistema,
             ta.id_numero_tarjeta,
             s.numero_identificacion mcli_numero_id,
             'PRINCIPAL' tarjeta,
             f_nombre_socio(s.codigo_persona) nombre_socio,
             'MASTERCARD' categoria,
             ta.cuen_numero_cuenta,
             ta.codigo_sucursal,
             f_nombre_sucursal(ta.codigo_sucursal) nombre_sucursal,
             (select valor_reposicion 
             from TC_REPOSICION_TARJETAS
             where codigo_socio = ta.codigo_socio
             and id_numero_tarjeta = ta.id_numero_tarjeta
             and secuencia_tarjeta_coop = ta.secuencia_tarjeta_coop) valor_reposicion,
             ta.codigo_usuario,
             f_nombre_usuario(ta.codigo_usuario) nombre_usuario
      from tc_tarjetas_activas ta,
           vimacoop.pers_personas s
      where ta.codigo_socio =  pn_codigo_socio
      and ta.id_numero_tarjeta = pv_id_numero_tarjeta
      and ta.estado_tarjeta = 0
      and ta.codigo_socio = s.codigo_persona;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception: DATOS IMP. TARJETA REPOSICION: ' || sqlerrm;
  END P_DATOS_IMP_REPOSICION; 

  --===TARJETA ADICIONAL
  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDAR_SOLI_TARJETA_ADICIONAL(pn_numero_solicitud         in number,
                                             pn_codigo_socio             in number,
                                             pn_codigo_socio_benef       in number,
                                             pn_codigo_parentesco        in number,
                                             pv_nombre_plastico          in varchar2,
                                             pn_cupo_soli_tar_adi        in number,
                                             pn_porce_cupo_soli          in number,
                                             pv_email_benef              in varchar2,
                                             pv_estado_soli_tar_adi      in varchar2,
                                             pv_observaciones            in varchar2,
                                             pn_codigo_empresa           in number,
                                             pn_codigo_agencia           in number,
                                             pn_codigo_sucursal          in number,
                                             pn_codigo_usuario           in number,
                                             pv_nombre_maquina           in varchar2,
                                             pn_codigo_canal             in number,
                                             pv_tipo_solicitud           in varchar2,
                                             pn_numero_soli_tar_adi      in out number,
                                             pv_error                    out varchar2)
  is
    ln_numero_soli_tar_adi       number:=0;
    ln_existe                    number:=0;
    lv_estado                    varchar2(1):=null;
    ln_existe_soli               number:=0;
  BEGIN
    select count(*)
    into ln_existe 
    from TC_SOLICITUD_TARJETAS_ADICIONAL
    where numero_soli_tar_adi = pn_numero_soli_tar_adi;
    
    if ln_existe = 0 then
      begin
        select count(*)
        into ln_existe_soli
        from TC_SOLICITUD_TARJETAS_ADICIONAL
        where numero_solicitud = pn_numero_solicitud
        and codigo_socio = pn_codigo_socio;
        
        if ln_existe_soli > 0 then
          pv_error:= 'No se puede ingresar la informacion debido a que el socio: ' || pn_codigo_socio || ' ya cuenta con una solicitud.' ;
          return;
        end if;

        select nvl(max(numero_soli_tar_adi),0) + 1
        into ln_numero_soli_tar_adi
        from TC_SOLICITUD_TARJETAS_ADICIONAL;
            
        insert into TC_SOLICITUD_TARJETAS_ADICIONAL
        values(ln_numero_soli_tar_adi,--          NUMBER not null,
               pn_numero_solicitud,--             NUMBER,
               pn_codigo_socio,--                 NUMBER,
               pn_codigo_socio_benef,--           NUMBER,
               pn_codigo_parentesco,--            NUMBER(4),
               pv_nombre_plastico,--              VARCHAR2(50),
               pn_cupo_soli_tar_adi,--            NUMBER(16,2),
               pn_porce_cupo_soli,--              NUMBER(16,2),
               pv_email_benef,--                  VARCHAR2(200),
               pv_estado_soli_tar_adi,--          VARCHAR2(1),
               pv_observaciones,--                VARCHAR2(500),
               sysdate,--fecha_soli_tar_adi           DATE,
               pn_codigo_empresa,--               NUMBER(4),
               pn_codigo_agencia,--               NUMBER(4),
               pn_codigo_sucursal,--              NUMBER(4),
               pn_codigo_usuario,--               NUMBER(5),
               pv_nombre_maquina,--               VARCHAR2(200),
               pn_codigo_canal,--                        NUMBER,
               null,--cupo_aprobado                NUMBER(16,2),
               null,--observaciones_aprob_neg_dev  VARCHAR2(500),
               null,--codigo_suc_aprob_neg_dev     NUMBER(4),
               null,--codigo_usu_aprob_neg_dev     NUMBER(5),
               null,--nombre_maquina_aprob_neg_dev VARCHAR2(200),
               null, --fecha_aprob_neg_dev          DATE
               pv_tipo_solicitud
               );
               
        pn_numero_soli_tar_adi:=ln_numero_soli_tar_adi;
      exception when others then
        pv_error:= 'Exception BD: INSERT Solicitud tarjeta adicional: ' || sqlerrm;
        return;
      end;
      
      --==Guardamos el estado de la solicitud.
      begin
        P_GUARDAR_EST_AMP_CUPO_TAR_ADI(pn_numero_soli_tar_adi,--     in number,
                                       pv_estado_soli_tar_adi,--     in varchar2,
                                       pn_codigo_agencia,--        in number,
                                       pn_codigo_sucursal,--       in number,
                                       pn_codigo_usuario,--        in number,
                                       pv_nombre_maquina,--        in varchar2,
                                       pn_codigo_canal,
                                       'TA',
                                       pv_observaciones,
                                       pv_error --                 out varchar2
                                       );
        if pv_error is not null then
          pv_error:='Error GUARDAR ESTADOS SOLI.TAR.ADI: ' || pv_error;
        end if;                             
      exception when others then
        pv_error:='Exception GUARDAR ESTADOS SOLI.TAR.ADI: ' || sqlerrm;
        return;
      end;       
    else
      begin
        select estado_soli_tar_adi
        into lv_estado 
        from  TC_SOLICITUD_TARJETAS_ADICIONAL
        where numero_soli_tar_adi = pn_numero_soli_tar_adi;
      exception when others then
        pv_error:= 'Exception BD: OBTENER Datos solicitud tarjeta adicional: ' || sqlerrm;
        return;
      end;
      
      if lv_estado not in('P') then
        pv_error:= 'La actualizacion solo se puede realizar cuando la solicitud esta en estado PENDIENTE.';
        return;
      end if;
      
      begin
        update TC_SOLICITUD_TARJETAS_ADICIONAL
        set codigo_socio_benef = pn_codigo_socio_benef,
            codigo_parentesco = pn_codigo_parentesco,
            nombre_plastico = pv_nombre_plastico,
            cupo_soli_tar_adi = pn_cupo_soli_tar_adi,
            porce_cupo_soli = pn_porce_cupo_soli,
            email_benef = pv_email_benef,
            observaciones = pv_observaciones
        where numero_soli_tar_adi = pn_numero_soli_tar_adi;
      exception when others then
        pv_error:= 'Exception BD: UPDATE Solicitud tarjeta adicional: ' || sqlerrm;
        return;
      end;
    end if;       
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDAR ESTADOS AMPLIACION: ' || sqlerrm;
  END P_GUARDAR_SOLI_TARJETA_ADICIONAL; 

  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_SOLICITUD_TAR_ADI(pn_numero_soli_tar_adi   in number,
                                      C_DATOS_AMP_CUPO         out ref_cursor, 
                                      C_DATOS_SOLICITUD        out ref_cursor, 
                                      pv_error                 out varchar2)
  is
    ln_numero_solicitud       number:=0;
    
    lv_primer_nombre_benef    varchar2(100):=null;
    lv_segundo_nombre_benef   varchar2(100):=null;
    lv_primer_apellido_benef  varchar2(100):=null;
    lv_segundo_apellido_benef varchar2(100):=null;
  BEGIN
    begin
      select ac.numero_solicitud
      into ln_numero_solicitud
      from TC_SOLICITUD_TARJETAS_ADICIONAL ac
      where ac.numero_soli_tar_adi = pn_numero_soli_tar_adi;
    exception when others then 
      pv_error:='Exception: Obtener datos de la solicitud' || sqlerrm;
      return;
    end;
    
    begin
      select so.apellido_paterno mcli_apellido_pat,so.apellido_materno mcli_apellido_mat,
             (select F_SEPARA_NOMBRES(so.nombres,1) from dual) primer_nombre,
             (select F_SEPARA_NOMBRES(so.nombres,2) from dual) segundo_nombre
      into lv_primer_apellido_benef, lv_segundo_apellido_benef, lv_primer_nombre_benef, lv_segundo_nombre_benef
      from vimacoop.pers_personas_naturales so
      where so.codigo_persona = (select codigo_socio_benef 
                             from TC_SOLICITUD_TARJETAS_ADICIONAL
                             where numero_soli_tar_adi = pn_numero_soli_tar_adi);
    exception when others then 
      pv_error:='Exception: OBTENER DATOS BENEFICIARIO: ' || sqlerrm;
      return;
    end;
    
    OPEN C_DATOS_AMP_CUPO FOR
      select ta.numero_soli_tar_adi,
             ta.numero_solicitud,
             ta.codigo_socio,
             f_nombre_socio(ta.codigo_socio) nombre_socio,
             s.numero_identificacion mcli_numero_id,
             ta.codigo_socio_benef,
             f_nombre_socio(ta.codigo_socio_benef) nombre_beneficiario,
             ta.codigo_parentesco,
             sp.nombre descipcion_parentesco,
             ta.nombre_plastico,
             ta.cupo_soli_tar_adi,
             ta.porce_cupo_soli,
             ta.email_benef,
             ta.estado_soli_tar_adi,
             ta.observaciones,
             ta.fecha_soli_tar_adi,
             ta.codigo_canal,
             (select id_numero_tarjeta 
              from tc_tarjetas_activas
              where codigo_socio = ta.codigo_socio
              and estado_tarjeta = 0)id_numero_tarjeta,
             cc.descripcion_canal,
             lv_primer_apellido_benef primer_apellido_benef, 
             lv_segundo_apellido_benef segundo_apellido_benef, 
             lv_primer_nombre_benef primer_nombre_benef, 
             lv_segundo_nombre_benef segundo_nombre_benef,
             (select numero_identificacion 
             from vimacoop.pers_personas
             where codigo_persona = ta.codigo_socio_benef) numero_id_benef
      from TC_SOLICITUD_TARJETAS_ADICIONAL ta,
           vimacoop.sifv_parentescos sp,
           conf_canal cc,
           vimacoop.pers_personas s
      where ta.codigo_parentesco = sp.codigo_parentesco
      and cc.codigo_canal = ta.codigo_canal
      and s.codigo_persona = ta.codigo_socio
      and ta.numero_soli_tar_adi = pn_numero_soli_tar_adi;
      
      OPEN C_DATOS_SOLICITUD FOR
        select tc.fecha_solicitud,
               tc.numero_solicitud,
               tc.vinculado,
               tc.bin,
               tc.email,
               tc.tipo_cobro,
               tc.tipo_pago,
               tc.codigo_socio,
               f_nombre_socio(tc.codigo_socio) nombre_socio,
               s.numero_identificacion mcli_numero_id,
               tc.cupo_solicitado,
               tc.cupo_aprobado,
               tc.nombre_plastico,
               tc.lugar_direccion,
               tc.direccion,
               tc.estado_cred,
               tc.codigo_canal,
               (select descripcion_canal 
                from conf_canal
                where codigo_canal = tc.codigo_canal) descripcion_canal 
        from tc_solicitud_tc tc,
             vimacoop.pers_personas s
        where tc.numero_solicitud = ln_numero_solicitud
        and tc.codigo_socio = s.codigo_persona
        and tc.estado_cred = 'E';

  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: DATOS TARJETA ADICIONAL: ' || sqlerrm;
  END P_DATOS_SOLICITUD_TAR_ADI; 

  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_BENEFICIARIO(pn_codigo_socio     in number,
                                 C_DATOS_BENEF       out ref_cursor,  
                                 pv_error            out varchar2)
  is
  BEGIN
    OPEN C_DATOS_BENEF FOR
      select s.codigo_persona codigo_socio, 
             f_nombre_socio(s.codigo_persona) nombre_socio,
              s.apellido_paterno mcli_apellido_pat,
             s.apellido_materno mcli_apellido_mat,
             (select F_SEPARA_NOMBRES(s.nombres,1) from dual) primer_nombre,
             (select F_SEPARA_NOMBRES(s.nombres,2) from dual) segundo_nombre,
             (select correo_electronico
              from vimacoop.pers_correos_electronicos
              where codigo_persona = s.codigo_persona
              and principal =1
              and estado = 1) email 
      from vimacoop.pers_personas_naturales s
      where s.codigo_persona = pn_codigo_socio;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: DATOS BENEFICIARIO: ' || sqlerrm;
  END P_DATOS_BENEFICIARIO;

  --===============================================================
  --===============================================================
  PROCEDURE P_BUSCA_TARJETA_ADICIONAL(pv_tipo_busqueda     in varchar2,
                                      pd_fecha_inicial     in date,
                                      pd_fecha_final       in date,
                                      pv_param_varchar     in varchar2,
                                      pn_param_number      in number,
                                      C_DATOS_AMP_CUPO     out ref_cursor,
                                      pv_error             out varchar2)
  is
  BEGIN
    if pv_tipo_busqueda = 'FE' then--por fechas
      OPEN C_DATOS_AMP_CUPO FOR
        select ac.numero_soli_tar_adi,
               ac.numero_solicitud,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombre_socio,
               ac.cupo_soli_tar_adi,
               ac.porce_cupo_soli,
               ac.estado_soli_tar_adi,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) nombre_sucursal,
               ac.codigo_usuario,
               f_nombre_usuario(ac.codigo_usuario) nombre_usuario,
               ac.fecha_soli_tar_adi,
               ac.codigo_canal,
               cc.descripcion_canal
        from TC_SOLICITUD_TARJETAS_ADICIONAL ac,
             conf_canal cc
        where ac.codigo_canal = cc.codigo_canal
        and trunc(ac.fecha_soli_tar_adi) between pd_fecha_inicial and pd_fecha_final
        order by ac.fecha_soli_tar_adi;      
    end if;
    
    if pv_tipo_busqueda = 'ES' then--por estados
      OPEN C_DATOS_AMP_CUPO FOR
        select ac.numero_soli_tar_adi,
               ac.numero_solicitud,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombre_socio,
               ac.cupo_soli_tar_adi,
               ac.porce_cupo_soli,
               ac.estado_soli_tar_adi,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) nombre_sucursal,
               ac.codigo_usuario,
               f_nombre_usuario(ac.codigo_usuario) nombre_usuario,
               ac.fecha_soli_tar_adi,
               ac.codigo_canal,
               cc.descripcion_canal
        from TC_SOLICITUD_TARJETAS_ADICIONAL ac,
             conf_canal cc
        where ac.codigo_canal = cc.codigo_canal
        and ac.estado_soli_tar_adi = pv_param_varchar
        and trunc(ac.fecha_soli_tar_adi) between pd_fecha_inicial and pd_fecha_final
        order by ac.fecha_soli_tar_adi;
    end if;
    
    if pv_tipo_busqueda = 'NA' then--por numero de ampliacion
      OPEN C_DATOS_AMP_CUPO FOR
        select ac.numero_soli_tar_adi,
               ac.numero_solicitud,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombre_socio,
               ac.cupo_soli_tar_adi,
               ac.porce_cupo_soli,
               ac.estado_soli_tar_adi,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) nombre_sucursal,
               ac.codigo_usuario,
               f_nombre_usuario(ac.codigo_usuario) nombre_usuario,
               ac.fecha_soli_tar_adi,
               ac.codigo_canal,
               cc.descripcion_canal
        from TC_SOLICITUD_TARJETAS_ADICIONAL ac,
             conf_canal cc
        where ac.codigo_canal = cc.codigo_canal
        and ac.numero_soli_tar_adi = pn_param_number
        order by ac.fecha_soli_tar_adi;
    end if;
    
    if pv_tipo_busqueda = 'CS' then--por codigo socio
      OPEN C_DATOS_AMP_CUPO FOR
        select ac.numero_soli_tar_adi,
               ac.numero_solicitud,
               ac.codigo_socio,
               f_nombre_socio(ac.codigo_socio) nombre_socio,
               ac.cupo_soli_tar_adi,
               ac.porce_cupo_soli,
               ac.estado_soli_tar_adi,
               ac.codigo_sucursal,
               f_nombre_sucursal(ac.codigo_sucursal) nombre_sucursal,
               ac.codigo_usuario,
               f_nombre_usuario(ac.codigo_usuario) nombre_usuario,
               ac.fecha_soli_tar_adi,
               ac.codigo_canal,
               cc.descripcion_canal
        from TC_SOLICITUD_TARJETAS_ADICIONAL ac,
             conf_canal cc
        where ac.codigo_canal = cc.codigo_canal
        and ac.codigo_socio = pn_param_number
        order by ac.fecha_soli_tar_adi;
    end if;    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: BUSCA AMPLIACION: ' || sqlerrm;
  END P_BUSCA_TARJETA_ADICIONAL; 

  --===============================================================
  --===============================================================
  PROCEDURE P_GUARDA_SOCIOS_TC_ADICIONAL(pv_accion                    in varchar2,
                                         pn_codigo_socio              in number,
                                         pv_tipo_identificacion       in varchar2,
                                         pv_numero_identificacion     in varchar2,
                                         pv_pais_nacimiento           in varchar2,
                                         pv_provincia_nacimiento      in varchar2,
                                         pv_ciudad_nacimiento         in varchar2,
                                         pv_primer_apellido           in varchar2,
                                         pv_segundo_apellido          in varchar2,
                                         pv_primer_nombre             in varchar2,
                                         pv_segundo_nombre            in varchar2,
                                         pv_genero                    in varchar2,
                                         pd_fecha_nacimiento          in varchar2,
                                         pv_pais_nacimiento_1         in varchar2,
                                         pv_provincia_nacimiento_1    in varchar2,
                                         pv_ciudad_nacimiento_1       in varchar2,
                                         pv_nacionalidad              in varchar2,
                                         pv_estado_civil              in varchar2,
                                         pv_profesion                 in varchar2,
                                         pv_nivel_academico           in varchar2,
                                         pv_situacion_actual          in varchar2,
                                         pv_actividad_economica       in varchar2,
                                         pv_correo_electronico        in varchar2,
                                         pn_codigo_cliente_captec     in varchar2,
                                         pv_id_numero_tarjeta         in varchar2,
                                         pn_codigo_empresa            in number,
                                         pn_codigo_agencia            in number,
                                         pn_codigo_sucursal           in number,
                                         pn_codigo_usuario            in number,
                                         pv_nombre_maquina            in varchar2,
                                         pv_error                     out varchar2)
  is
    ln_existe          number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      select count(*) 
      into ln_existe
      from TC_SOCIOS_TARJETAS_ADICIONALES
      where codigo_socio = pn_codigo_socio
      and id_numero_tarjeta = pv_id_numero_tarjeta;
      
      if ln_existe = 0 then
        begin
          insert into TC_SOCIOS_TARJETAS_ADICIONALES
          values(pn_codigo_socio,--           NUMBER(13) not null,
                 pv_tipo_identificacion,--    VARCHAR2(1),
                 pv_numero_identificacion,--  VARCHAR2(13),
                 pv_pais_nacimiento,--        VARCHAR2(10),
                 pv_provincia_nacimiento,--   VARCHAR2(10),
                 pv_ciudad_nacimiento,--      VARCHAR2(10),
                 pv_primer_apellido,--        VARCHAR2(50),
                 pv_segundo_apellido,--       VARCHAR2(50),
                 pv_primer_nombre,--          VARCHAR2(50),
                 pv_segundo_nombre,--         VARCHAR2(50),
                 pv_genero,--                 VARCHAR2(1),
                 pd_fecha_nacimiento,--       DATE,
                 pv_pais_nacimiento_1,--      VARCHAR2(10),
                 pv_provincia_nacimiento_1,-- VARCHAR2(10),
                 pv_ciudad_nacimiento_1,--    VARCHAR2(10),
                 pv_nacionalidad,--           VARCHAR2(20),
                 pv_estado_civil,--           VARCHAR2(1),
                 pv_profesion,--              VARCHAR2(20),
                 pv_nivel_academico,--        VARCHAR2(20),
                 pv_situacion_actual,--       VARCHAR2(5),
                 pv_actividad_economica,--    VARCHAR2(5),
                 pv_correo_electronico,--     VARCHAR2(50),
                 pn_codigo_cliente_captec,--  NUMBER not null,
                 pv_id_numero_tarjeta,--      VARCHAR2(100),
                 sysdate,--fecha_registro         DATE,
                 pn_codigo_empresa,--         NUMBER(4),
                 pn_codigo_agencia,--         NUMBER(4),
                 pn_codigo_sucursal,--        NUMBER(4),
                 pn_codigo_usuario,--         NUMBER(5),
                 pv_nombre_maquina --         VARCHAR2(200)
                );
        exception when others then
          pv_error:= 'Exception: GUARDA SOCIOS TC ADICIONAL INSERT : ' || sqlerrm;
          return;
        end;      
      else
        begin
          update TC_SOCIOS_TARJETAS_ADICIONALES
          set codigo_cliente_captec = pn_codigo_cliente_captec
          where codigo_socio = pn_codigo_socio
          and id_numero_tarjeta = pv_id_numero_tarjeta;
        exception when others then
          pv_error:= 'Exception: GUARDA SOCIOS TC ADICIONAL UPDATE : ' || sqlerrm;
          return;
        end;
      end if;      
    end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDA SOCIOS TC ADICIONAL: ' || sqlerrm;
  END P_GUARDA_SOCIOS_TC_ADICIONAL; 

  --===============================================================
  --===============================================================
  PROCEDURE P_ACTUALIZA_SOCIOS_TC_ADICIONAL(pn_codigo_cliente_captec     in varchar2,
                                            pn_codigo_socio              in number,
                                            pv_id_numero_tarjeta         in varchar2,
                                            pv_error                     out varchar2)
  is
  BEGIN
    update TC_SOCIOS_TARJETAS_ADICIONALES
    set codigo_cliente_captec = pn_codigo_cliente_captec
    where codigo_socio = pn_codigo_socio
    and id_numero_tarjeta = pv_id_numero_tarjeta;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: GUARDA SOCIOS TC ADICIONAL ACTUALIZAR: ' || sqlerrm;
  END P_ACTUALIZA_SOCIOS_TC_ADICIONAL; 

  --===============================================================
  --===============================================================
  PROCEDURE P_ACTUALIZA_NUM_TARJETA_ADI(Pn_codigo_empresa             in number,
                                        Pn_Sec_creacion_TarjCoop      in number,
                                        Pv_Id_numero_tarjeta          in varchar2,
                                        pv_numero_real_tarjeta_adi    in varchar2,   
                                        pv_estado_act_tarjeta_adi     in varchar2,
                                        pv_nombre_tarjeta_adi         in varchar2,
                                        Pv_Error                      out varchar2)
  IS
  BEGIN
    begin
      /*update tc_tarjetas_activas
      set id_numero_tarjeta = Pv_Id_numero_tarjeta
      where codigo_empresa = Pn_codigo_empresa
      and secuencia_tarjeta_coop = Pn_Sec_creacion_TarjCoop;

      update tc_auditoria_cambia_estado_tar
      set Id_numero_tarjeta=Pv_Id_numero_tarjeta
      where secuencia_tarjeta_coop = Pn_Sec_creacion_TarjCoop;*/
      
      update TC_TARJETAS_ADICIONALES ta
      set ta.id_numero_tarjeta_adi = Pv_Id_numero_tarjeta,
          ta.numero_real_tarjeta_adi = pv_numero_real_tarjeta_adi,--     VARCHAR2(20),
          ta.estado_act_tarjeta_adi = pv_estado_act_tarjeta_adi,--    VARCHAR2(50),
          ta.nombre_tarjeta_adi = pv_nombre_tarjeta_adi --         VARCHAR2(50)
      where secuencia_tarjeta_coop_adi = Pn_Sec_creacion_TarjCoop;
    exception when others then
       Pv_Error:='Exception TARJETA ADICIONAL:  al generacion Tarjeta - Plastico o ya existe la misma. "'||Pv_Id_numero_tarjeta||'" '||sqlerrm;
       return;
    end;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Exception GENERAL al generacion Tarjeta - Plastico o ya existe la misma. "'||Pv_Id_numero_tarjeta||'" '||sqlerrm;
    return;
  END P_ACTUALIZA_NUM_TARJETA_ADI;

  --===============================================================
  --===============================================================
  PROCEDURE P_ACTUALIZA_SOLI_TAR_ADI(pn_numero_soli_tar_adi   in number,
                                     pv_estado_soli_tar_adi   in varchar2,
                                     pn_cupo_aprobado         in number,
                                     pv_observaciones         in varchar2,
                                     pn_codigo_empresa        in number,
                                     pn_codigo_agencia        in number,
                                     pn_codigo_sucursal       in number,
                                     pn_codigo_usuario        in number,
                                     pv_nombre_maquina        in varchar2,
                                     pn_codigo_canal          in number,
                                     pv_id_num_tarjeta_prin   in varchar2,
                                     pn_codigo_cliente        in number,
                                     pv_id_num_tarjeta_adi    in varchar2,
                                     pn_Sec_creacion_TarjCoop out number, 
                                     pv_error                 out varchar2)
  is
    lv_estado_soli_tar_adi   varchar2(1):=null;
    ln_codigo_socio_benef    number:=0;
    lv_nombre_plastico       varchar2(200):=null;
    ln_Sec_creacion_TarjCoop number:=0;
  BEGIN
    begin
      select estado_soli_tar_adi, ta.codigo_socio_benef, ta.nombre_plastico
      into lv_estado_soli_tar_adi, ln_codigo_socio_benef, lv_nombre_plastico 
      from TC_SOLICITUD_TARJETAS_ADICIONAL ta
      where numero_soli_tar_adi = pn_numero_soli_tar_adi;
    exception when others then
      pv_error:='Exception: informacion de la solicitud: ' || sqlerrm;
      return;
    end;
    
    if lv_estado_soli_tar_adi not in ('P') then
      pv_error:='No se puede actualizar una solicitud procesada. ESTADO: ' || lv_estado_soli_tar_adi || ' por favor revise la informacion.';
      return;
    end if;
    
    begin
      update TC_SOLICITUD_TARJETAS_ADICIONAL ta
      set ta.estado_soli_tar_adi = pv_estado_soli_tar_adi,
          ta.observaciones_aprob_neg_dev = pv_observaciones,
          ta.codigo_suc_aprob_neg_dev = pn_codigo_sucursal,
          ta.codigo_usu_aprob_neg_dev = pn_codigo_usuario,
          ta.nombre_maquina_aprob_neg_dev = pv_nombre_maquina,
          ta.cupo_aprobado = pn_cupo_aprobado,
          ta.fecha_aprob_neg_dev = sysdate 
      where numero_soli_tar_adi = pn_numero_soli_tar_adi;
    exception when others then
      pv_error:='Exception: Actualizar datos solicitud: ' || sqlerrm;
      return;
    end;
    
    if pv_estado_soli_tar_adi = 'A' then
      /*for tar in(select * 
                from tc_tarjetas_activas
                where id_numero_tarjeta = pv_id_num_tarjeta_prin)
      loop
        begin
          P_GENERA_PLASTICO('GRABAR',--Pv_Accion                 in varchar2,
                            pn_codigo_empresa,--Pn_codigo_empresa         in number,
                            Pn_codigo_sucursal,--        in number,
                            Pn_codigo_usuario,--         in number,
                            ln_codigo_socio_benef,--Pn_codigo_socio           in number,
                            Pn_codigo_cliente,--         in number,
                            tar.codigo_oficina,-- Pv_codigo_oficina         in varchar2,
                            tar.codigo_vendedor,-- Pv_codigo_vendedor        in varchar2,
                            lv_nombre_plastico,--Pv_nombre_plastico        in varchar2,
                            tar.bin,-- Pn_bin                    in number,
                            tar.codigo_afinidad,-- Pv_codigo_afinidad        in varchar2,
                            pn_cupo_aprobado,-- Pn_cupo                   in number,
                            tar.codigo_modo_debito,-- Pv_codigo_modo_debito     in varchar2,
                            pv_id_num_tarjeta_adi,-- Pv_Id_numero_tarjeta      in varchar2,
                            tar.cuen_numero_cuenta,-- Pn_Cuen_numero_Cuenta     in varchar2,
                            Pv_nombre_maquina,--         in varchar2,
                            'CT',-- pv_proceso                in varchar2,
                            0,-- pn_valor_reposicion       in number,
                            '',-- pv_observaciones          in varchar2,
                            pn_codigo_agencia,--         in number,
                            'AD',-- pv_tipo_tarjeta           in varchar2,
                            ln_Sec_creacion_TarjCoop,--  out number,
                            Pv_Error,--                  out varchar2,
                            'D'--Pv_FormaPago              in varchar2 DEFAULT 'D'
                            );
            pn_Sec_creacion_TarjCoop:=ln_Sec_creacion_TarjCoop;
          if Pv_Error is not null then
            Pv_Error:= 'ERROR : GENERAR TARJETA ADICIONAL ' || Pv_Error;
            return;
          end if;                 
        exception when others then
          Pv_Error:='Exception:  GENERAR TARJETA ADICIONAL: ' || sqlerrm;
          return;
        end;                  
      end loop;*/
      
      begin
        select SEQ_TARJETA_AD.Nextval
        into ln_Sec_creacion_TarjCoop 
        from dual;

        insert into TC_TARJETAS_ADICIONALES
        values(ln_codigo_socio_benef,--codigo_socio           NUMBER(13) not null,
               pv_id_num_tarjeta_prin,--id_numero_tarjeta      VARCHAR2(50) not null,
               pv_id_num_tarjeta_adi,--id_numero_tarjeta_adi  VARCHAR2(50) not null,
               ln_Sec_creacion_TarjCoop,--secuencia_tarjeta_coop NUMBER,
               pn_codigo_empresa,--         NUMBER(4),
               pn_codigo_agencia,--         NUMBER(4) not null,
               pn_codigo_sucursal,--        NUMBER(4),
               pn_codigo_usuario,--         NUMBER(5),
               Pv_nombre_maquina,--         VARCHAR2(200),
               sysdate,-- fecha_registro         DATE,
               'N', --estado                 VARCHAR2(1)
               '',
               '',
               ''
               );
        pn_Sec_creacion_TarjCoop:= ln_Sec_creacion_TarjCoop;      
      exception when others then
        Pv_Error:='Exception:  GUARDAR DATOS TARJETA ADICIONAL: ' || sqlerrm;
        return;
      end;
    end if;
    
    --==Guardamos el estado de la solicitud.
    begin
      P_GUARDAR_EST_AMP_CUPO_TAR_ADI(pn_numero_soli_tar_adi,--     in number,
                                     pv_estado_soli_tar_adi,--     in varchar2,
                                     pn_codigo_agencia,--        in number,
                                     pn_codigo_sucursal,--       in number,
                                     pn_codigo_usuario,--        in number,
                                     pv_nombre_maquina,--        in varchar2,
                                     pn_codigo_canal,
                                     'TA',
                                     pv_observaciones,
                                     pv_error --                 out varchar2
                                     );
      if pv_error is not null then
        pv_error:='Error GUARDAR ESTADOS ACT.SOLI.TAR.ADI: ' || pv_error;
      end if;                             
    exception when others then
      pv_error:='Exception GUARDAR ESTADOS ACT.SOLI.TAR.ADI: ' || sqlerrm;
      return;
    end;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception GENERAL: ACTUALIZAR DATOS TARJETA ADICIONAL: ' || sqlerrm;
  END P_ACTUALIZA_SOLI_TAR_ADI; 

end PK_TARJETAS_CREDITO;
/
