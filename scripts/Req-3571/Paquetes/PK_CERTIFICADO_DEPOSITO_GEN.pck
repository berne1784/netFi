create or replace package PK_CERTIFICADO_DEPOSITO_GEN is

  -- Author  : PATRICIO VILLALTA
  -- Created : 07/11/2012 10:29:14 a.m.
  -- Purpose : DATOS GENERALES PARA REALIZAR UN CERTIFICADO DE DEPOSITO EN EL SISTEMA WEB

  TYPE ref_cursor IS REF CURSOR;

  PROCEDURE P_ACTIVIDAD_PRODUCTO(Pn_Codigo_Empresa    in number,
                                 Pn_Codigo_moneda     in number,
                                 C_ACTIVIDAD_PRODUCTO out ref_cursor,
                                 C_PERIODICIDAD       out ref_cursor);

  PROCEDURE P_OBTIENE_SOCIO( Pn_Codigo_Empresa    in number,
                             Pv_Filtro            in varchar2,
                             Pv_Filtro_Cedula     IN VARCHAR2,
                             Pv_filtro_codigo     IN VARCHAR2,
                             C_OBTIENE_SOCIO      out ref_cursor);

  PROCEDURE P_OBTIENE_CUENTAS(Pn_Codigo_Empresa in number,
                              Pn_Codigo_moneda  in  number,
                              Pn_CodigoSocio    in number,
                              Pn_codigo_usuario in number,
                              Pv_Error          out varchar2,
                              C_CUENTAS         out ref_cursor,
                              C_INFO_SOCIO      out ref_cursor);
                              

  PROCEDURE P_CARGA_PARAMETROS( Pn_Codigo_moneda           in number,
                                Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Codigo_Usuario          in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_Codigo_socio            in number,
                                pv_clase_poliza            in varchar2,
                                C_PARAMETROS               out ref_cursor,
                                Pn_Permiso_Cambia_Int      out number,
                                Pv_Tiene_Retencion         out varchar2,
                                Pn_Tasa_Interes            out number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number,
                                Pd_fecha_Vencimiento       out date,
                                Pv_dia_vencimiento         out varchar2,
                                Pn_Cert_Aportacion         out number,
                                pv_error                   out varchar2
                                );

  PROCEDURE P_CAMBIA_RETENCION( Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pn_Tasa_Interes            in number,
                                Pv_Tiene_Retencion         in varchar2,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_codigo_socio            in number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number);

  PROCEDURE P_DOCUMENTOS(Pn_codigo_Empresa  in number,
                         Pn_Codigo_Sucursal in number,
                         C_DOCUMENTOS       out ref_cursor);

  PROCEDURE P_REASIGNA_DOCUMENTO( Pn_NumeroCertificado    in number,
                                  Pn_NumeroDocumentoNuevo in number,
                                  Pn_Codigo_Sucursal      in number,
                                  Pn_Codigo_Usuario       in number,
                                  Pv_Error                out varchar2);

  PROCEDURE P_GRABAR( Pn_Codigo_Empresa          in number,
                      Pn_Codigo_Sucursal         in number,
                      Pn_Codigo_Agencia          in number,
                      Pn_Codigo_Moneda           in number,
                      Pn_Codigo_act_financiera   in number,
                      Pn_Codigo_Prod_Certificado in number,
                      Pn_Codigo_Tipo_cli         in number,
                      Pn_Codigo_Socio            in number,
                      Pn_Codigo_Producto         in number,
                      Pn_Cuen_numero_Cuenta      in number,
                      Pn_Codigo_Usuario          in number,
                      Pn_Capital                 in number,
                      Pn_Diasplazo               in number,
                      Pn_Tasa_Interes            in number,
                      Pn_tasa_int_parametro      in number,
                      Pv_Tiene_Retencion         in varchar2,
                      Pv_renovacion              in varchar2,
                      Pv_Forma_pago_Interes      in varchar2,
                      Pv_Host                    in varchar2,
                      Pn_usuario_asesor          in number,
                      Pn_Porcentaje_Imp_Renta    in number,
                      Pv_tipo_beneficiario       in varchar2,
                      Pn_codigo_excepcion        in number,
                      Pv_observaciones_excepcion in varchar2,
                      Pn_tipo_poliza             in number, --nueva, renovada, etc.
                      pn_poliza_renovada         in number,
                      pv_clase_poliza            in varchar2, --==N POLIZA NORMAL, D = POLIZA DESMATERIAZADO
                       pv_renovacion_automatica   in varchar2, 
                      pv_ren_automatica_desc     in varchar2,
                      Pn_Codigo_Plazo            in out number,
                      Pn_numero_certificado      in out number,
                      PV_LICITUD                 OUT VARCHAR2,
                      Pv_Error                   out varchar2);
                      
  PROCEDURE P_GRABA_BENEFICIARIOS(Pn_Codigo_Empresa in number,
                                  Pn_Codigo_Plazo   in number,
                                  Pv_nombres        in varchar2,
                                  Pv_Cedula         in varchar2,
                                  Pv_Parentesco     in varchar2,
                                  Pn_Cod_Parentesco in number,
                                  pv_clase_poliza   in varchar2,
                                  Pv_Error          out varchar2);

    PROCEDURE P_LISTA_CERTIFICADOS( Pn_Codigo_Empresa    in number,
                                  Pn_Codigo_Socio      in number,
                                  pv_clase_poliza      in varchar2,
                                  C_LISTA_CERTIFICADOS out ref_cursor);


  PROCEDURE P_BUSCA_CERTIFICADO(Pn_Codigo_Empresa    in number,
                                Pn_Codigo_Plazo      in number,
                                pv_clase_poliza      in varchar2,
                                C_BUSCA_CERTIFICADO  out ref_cursor,
                                C_BUSCA_CUENTA       out ref_cursor,
                                C_BUSCA_BENEFICIARIO out ref_cursor,
                                C_PARAMETROS         out ref_cursor,
                                C_EXCEPCIONES        out ref_cursor);
                                

  PROCEDURE P_CESION_CERTIFICADO( Pn_Codigo_Empresa     in number,
                                  Pn_codigo_Sucursal    in number,
                                  Pn_Codigo_Agencia     in number,
                                  Pn_Codigo_Plazo       in number,
                                  Pv_TipoComprador      in varchar2,
                                  Pn_Codigo_socio       in number,
                                  Pv_nombres            in varchar2,
                                  Pv_identificacion     in varchar2,
                                  Pn_cuen_numero_cuenta in number,
                                  Pn_Codigo_Usuario     in number,
                                  Pv_Direccion          in varchar2,
                                  Pv_Telefono           in varchar2,
                                  Pd_FechaVenta         in date,
                                  Pv_Error              out varchar2);

  PROCEDURE P_BUSCA_CESION_CERTIFICADO( Pn_Codigo_Empresa       in number,
                                        Pn_Codigo_Plazo         in number,
                                        C_BUSCA_CTA_CESION_CERT out ref_cursor,
                                        C_BUSCA_CESION_CERT     out ref_cursor);

  PROCEDURE P_PORCENTAJE_IMP_RENTA( Pn_Codigo_Empresa       in number,
                                    pv_clase_poliza          in varchar2,
                                    C_PORCENTAJE_IMP_RENTA  out ref_cursor);

  -------- procedimiento que devuelve la tasa de interes, cuando se tiene permiso de cambio-----                                    
  PROCEDURE P_CARGA_PARAM_CAMBIA_TASA_INT(  Pn_Codigo_moneda           in number,
                                          Pn_Codigo_act_financiera   in number,
                                          Pn_Codigo_Empresa          in number,
                                          Pn_Codigo_Prod_Certificado in number,
                                          Pn_Codigo_Tipo_cli         in number,
                                          Pn_Codigo_Usuario          in number,
                                          Pn_Capital                 in number,
                                          Pn_Diasplazo               in number,
                                          Pv_Forma_pago_Interes      in varchar2,
                                          Pn_Porcentaje_Imp_Renta    in number,
                                          Pv_Tasa_Interes            in  number,
                                          Pn_Codigo_socio            in  number,
                                          pv_clase_poliza            in varchar2,
                                          Pv_Tiene_Retencion         out varchar2,
                                          Pn_Interes                 out number,
                                          Pn_Interes_Mensual         out number,
                                          Pn_ret_impuestos           out number,
                                          Pn_total                   out number,
                                          Pd_fecha_Vencimiento       out date,
                                          pn_cert_aportacion         out number);
                                      
  --==================================
  PROCEDURE P_TABLA_PAGOS_INTERES ( Pn_Codigo_Empresa        in number,
                                  Pn_Codigo_Usuario        in number,
                                  Pn_Codigo_Plazo          in number,
                                  pv_clase_poliza          in varchar2,
                                  Pv_error                 out varchar2);


  --==================================
  --==================================
  PROCEDURE P_TABLA_PAGOS_INTERES_TEMP (Pn_Codigo_Empresa        in number,
                                        Pn_Codigo_Usuario        in number,
                                        Pv_Codigo_Periodicidad   in varchar2,
                                        Pn_DiasPlazo             in number,
                                        Pn_valor_Interes_Total   in number,
                                        Pn_Dias_Primer_pago      in number,
                                        Pn_Tasa_Interes          in number,
                                        Pd_fecha_inicial         in date,
                                        Pd_FecFinalPlzfjo        in date,
                                        Pn_capital               in number,
                                        Pv_Tiene_Retencion       in varchar2,
                                        Pn_Porcentaje_Imp_Renta  in number,
                                        pv_clase_poliza          in varchar2,--==N = POLIZA NORMAL, D = POLIZA DESMATERIALZIADA
                                        C_TABLA                  out ref_cursor,
                                        Pv_error                 out varchar2);

  --==================================
  --==================================
  PROCEDURE P_BANDEJA_EXCEPCION_PF(Pn_Codigo_Empresa             in number,
                                   Pn_codigo_usuario             in number,
                                   C_CONS_EXCEPCION              OUT ref_cursor,
                                   pv_error                      out varchar2
                                  );

  --==================================
  --==================================
  PROCEDURE P_ACTUALIZA_EXCEPCION_PF(Pn_Codigo_Empresa             in number,
                                     Pn_codigo_usu_autoriza        in number,
                                     Pv_estado_autoriza            in varchar2,
                                     Pn_codigo_plazo               in number,
                                     Pv_plataforma                 in varchar2,
                                     Pv_observac_autoriza          in varchar2,
                                     pv_error                      out varchar2
                                    );   

  --===========================
  --===========================
  PROCEDURE P_LISTA_TIPO_EXCEPCION(C_TIPO_EXCEPCION     out ref_cursor);                                                                   

  --===========================
  --===========================
  PROCEDURE P_LISTA_TIPO_POLIZA(C_TIPO_POLIZA     out ref_cursor);       

  --===========================
  --===========================
  PROCEDURE P_LISTA_POLIZAS_CANCELADAS(Pn_Codigo_Empresa    in number,
                                       Pn_Codigo_Socio      in number,
                                       C_LISTA_CERTIFICADOS out ref_cursor);

  --===========================
  --===========================
  PROCEDURE P_LISTA_ASESORES(Pn_Codigo_Empresa    in number,
                             Pn_codigo_sucursal   in number,
                             Pv_error             out varchar2,
                             C_LISTA_ASESORES     out ref_cursor);

  --===========================
  --===========================
  PROCEDURE P_LISTA_POLIZAS(Pn_Codigo_Empresa    in number,
                            Pn_codigo_sucursal   in number,
                            Pd_fecha_ini         in date,
                            Pd_fecha_fin         in date,
                            Pv_error             out varchar2,
                            C_NUEVAS             out ref_cursor,
                            C_RENOVADAS          out ref_cursor,
                            C_INCREMENTO         out ref_cursor,
                            C_DECREMENTO         out ref_cursor
                            );

  --===========================
  --===========================  
  PROCEDURE P_POLIZA_EXCEPCION(Pn_Codigo_Empresa    in number,
                               Pn_codigo_sucursal   in number,
                               Pn_codigo_plazo      in number,
                               Pv_error             out varchar2,
                               C_POLIZA_EXCEPCION   out ref_cursor
                              );
                              
  --===========================
  --===========================
  PROCEDURE P_GRABA_POLIZAS_RENOVA(PN_CODIGO_PLAZO           in number,
                                   PN_POLIZA_RENOVADA        in number,
                                   PN_CAPITAL_POLIZA_RENOVA  in varchar2,
                                   PN_TIPO_RENOVACION        in number,
                                   PV_CLASE_POLIZA           in varchar2,
                                   Pv_Error                  out varchar2);      

  --===========================
  --===========================  
  PROCEDURE P_LISTA_PF_RENOVADOS(Pn_Codigo_Empresa    in number,
                                 PN_CODIGO_PLAZO      in number,
                                 C_CONSULTA           out ref_cursor,
                                 pv_error             out varchar2
                                 );    
  --===========================
  --===========================  
                                                                                                                                                                                     
  FUNCTION F_OBT_EXCLUSION_RETENCION (Pn_Codigo_socio   in number,
                                      Pn_Codigo_Empresa in number
                                      )RETURN VARCHAR2;
  --===========================
  --===========================  
  PROCEDURE P_BUSCA_MOVIMIENTO_PF       ( PN_CODIGO_EMPRESA      in number,
                                          PN_CODIGO_PLAZO        in number,
                                          C_BUSCA_MOVIMIENTO_PF  out ref_cursor);                        

  --===========================
  --===========================                         
  PROCEDURE P_CARGA_PARAMETROS_SIMULADOR( Pn_Codigo_moneda           in number,
                                Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Codigo_Usuario          in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_Codigo_socio            in number,
                                C_PARAMETROS               out ref_cursor,
                                Pn_Permiso_Cambia_Int      out number,
                                Pv_Tiene_Retencion         out varchar2,
                                Pn_Tasa_Interes            out number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number,
                                Pd_fecha_Vencimiento       out date,
                                Pv_dia_vencimiento         out varchar2,
                                Pn_Cert_Aportacion         out number
                                );      
                               
--===========================                         
  PROCEDURE P_CARGA_PARAMETROS_SIMULADORT( Pn_Codigo_moneda           in number,
                                Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Codigo_Usuario          in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_Codigo_socio            in number,
                                Pn_Tipo_persona            in number,
                                C_PARAMETROS               out ref_cursor,
                                Pn_Permiso_Cambia_Int      out number,
                                Pv_Tiene_Retencion         out varchar2,
                                Pn_Tasa_Interes            out number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number,
                                Pd_fecha_Vencimiento       out date,
                                Pv_dia_vencimiento         out varchar2,
                                Pn_Cert_Aportacion         out NUMBER                                
                                );    
  --========================== 
  
    --=======================================================================
  --=======================================================================
  PROCEDURE P_GRABAR_DPF_TEMP_DESM(Pn_Codigo_Empresa          in number,
                              Pn_Codigo_Sucursal         in number,
                              Pn_Codigo_Agencia          in number,
                              Pn_Codigo_Moneda           in number,
                              Pn_Codigo_act_financiera   in number,
                              Pn_Codigo_Prod_Certificado in number,
                              Pn_Codigo_Tipo_cli         in number,
                              Pn_Codigo_Socio            in number,
                              Pn_Codigo_Producto         in number,
                              Pn_Cuen_numero_Cuenta      in number,
                              Pn_Codigo_Usuario          in number,
                              Pn_Capital                 in number,
                              Pn_Diasplazo               in number,
                              Pn_Tasa_Interes            in number,
                              Pn_tasa_int_parametro      in number,
                              Pv_Tiene_Retencion         in varchar2,
                              Pv_renovacion              in varchar2,
                              Pv_Forma_pago_Interes      in varchar2,
                              Pv_Host                    in varchar2,
                              Pn_usuario_asesor          in number,
                              Pn_Porcentaje_Imp_Renta    in number,
                              Pv_tipo_beneficiario       in varchar2,
                              Pn_codigo_excepcion        in number,
                              Pv_observaciones_excepcion in varchar2,
                              Pn_tipo_poliza             in number, --nueva, renovada, etc.
                              pn_poliza_renovada         in number,
                              pv_clase_poliza            in varchar2, --==N POLIZA NORMAL, D = POLIZA DESMATERIAZADO
                              Pn_Codigo_Plazo            in out number,
                              Pn_numero_certificado      in out number,
                              Pv_Error                   out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_LISTA_DPF_DESMATERIALIZADO( Pn_Codigo_Empresa    in number,
                                          pv_tipo_busqueda     in varchar2,
                                          pv_param_varchar     in varchar2,
                                          pn_param_numeric     in number,
                                          pd_fecha_inicial     in date,
                                          pd_fecha_final       in date,
                                          pv_estado            in varchar2,
                                          C_LISTA              out ref_cursor,
                                          pv_error             out varchar2);

  --===================================================================
  --===================================================================
  PROCEDURE P_CONFIRMAR_NEGAR_DPF_DESMA(pn_codigo_plazo      in number,
                                        pv_observaciones     in varchar2,
                                        pn_codigo_sucursal   in number,
                                        pn_codigo_agencia    in number,
                                        pn_codigo_empresa    in number,
                                        pv_codigo_maquina    in varchar2,
                                        pn_codigo_usuario    in number,
                                        pv_estado            in varchar2,
                                        pv_error             out varchar2);

 --===========================
 --===========================
  PROCEDURE P_DATOS_IMPRESION_DFP_DESMA(pn_codigo_socio       in number,
                                        pn_codigo_empresa     in number,
                                        pn_codigo_plazo       in number,
                                        pn_codigo_usu_firma   in number,
                                        C_DATOS_SOCIO         out ref_cursor,
                                        C_DATOS_COOP          out ref_cursor,
                                        pv_error              out varchar2);
  --===========================
  --===========================
  PROCEDURE P_GENERA_REP_DFP_DESMA(pv_tipo_reporte       in varchar2,
                                   pn_codigo_empresa     in number,
                                   pd_fecha_inicial      in date,
                                   pd_fecha_final        in date,
                                   C_DATOS               out ref_cursor,
                                   pv_error              out varchar2);
                                        
  --===========================
  PROCEDURE P_LISTA_USUARIOS_FIRMAS(pv_tipo_busqueda    in varchar2,
                                    pn_codigo_usuario   in number,
                                    pv_codigo_opcion    in varchar2,
                                    C_LISTA             out ref_cursor,
                                    pv_error            out varchar2);
                                    
  --===========================
  --===========================
  PROCEDURE P_GUARDA_DOC_FIRMADOS_DPF(pn_codigo_plazo         in number,
                                      pv_clase_poliza         in varchar2,
                                      pc_documento            in clob,
                                      pn_usu_firma            in number,
                                      pn_codigo_empresa       in number,
                                      pn_codigo_sucursal      in number,
                                      pn_codigo_agencia       in number,
                                      pn_codigo_usuario       in number,
                                      pv_nombre_maquina       in varchar2,
                                      pv_observaciones        in varchar2,
                                      pv_error                out varchar2);
                                    
  --===========================
  --===========================
  PROCEDURE P_RECUPERA_DPF_FIRMADOS(pn_codigo_plazo    in varchar2,
                                    pv_clase_poliza    in varchar2,
                                    C_DOCUMENTO        out ref_cursor,
                                    pv_error           out varchar2);
                                    
  --===========================
  --===========================
  PROCEDURE P_GUARDA_REP_CAB_FIRMADOS_DPF(pv_accion                 in varchar2,
                                      pv_codigo_reporte         in varchar2,
                                      pv_descripcion_reporte    in varchar2,
                                      pn_usu_firma              in number,
                                      pv_observaciones          in varchar2,
                                      pn_codigo_empresa         in number,
                                      pn_codigo_sucursal        in number,
                                      pn_codigo_agencia         in number,
                                      pn_codigo_usuario         in number,
                                      pv_nombre_maquina         in varchar2,
                                      pv_estado                 in varchar2,
                                      pc_documento              in clob,
                                      pn_secuencia_rep          in out number,
                                      pv_error                  out varchar2);

  --===========================
  --===========================
  PROCEDURE P_GUARDA_REP_DET_FIRMADOS_DPF(pn_secuencia_rep     in number,
                                          pn_codigo_plazo      in number,
                                          pv_clase_poliza      in varchar2,
                                          pv_error             out varchar2);

  --===========================
  --===========================
  PROCEDURE P_LISTA_REP_FIRMADOS_DPF(pv_tipo_busqueda      in varchar2,
                                     pn_secuencia_rep      in number,
                                     pd_fehca_inicial      in date,
                                     pd_fecha_final        in date,
                                     C_LISTA               out ref_cursor,
                                     pv_error              out varchar2);
                                    

  --===========================
  --===========================
  PROCEDURE P_OBTIENE_CUENTAS_ID_CODIGO(Pn_Codigo_Empresa in number,
                              Pn_Codigo_moneda  in  number,
                              Pv_CodigoOrIDSocio    in varchar2,
                              Pn_codigo_usuario in number,
                              Pv_Error          out varchar2,
                              C_CUENTAS         out ref_cursor,
                              C_INFO_SOCIO      out ref_cursor);   
                             
                             
  
  --===========================
  --===========================                             
  PROCEDURE P_SOLICITUD_CESION_CERTIFICADO( Pn_Codigo_Empresa     in number,
                                  Pn_codigo_Sucursal    in number,
                                  Pn_Codigo_Agencia     in number,
                                  Pn_Codigo_Plazo       in number,
                                  Pv_TipoComprador      in varchar2,
                                  Pn_Codigo_socio       in number,
                                  Pv_nombres            in varchar2,
                                  Pv_identificacion     in varchar2,
                                  Pn_cuen_numero_cuenta in number,
                                  Pn_Codigo_Usuario_cesante     in number,
                                  Pv_Direccion          in varchar2,
                                  Pv_Telefono           in varchar2,
                                  Pv_plataforma         in varchar2,
                                  Pv_id_dispositivo     in varchar2,
                                  Pv_Error              out varchar2);
                                 
--===========================
  --===========================                                 
 PROCEDURE P_OBTIENE_SOLICITUDES_CESION(Pn_Codigo_Empresa in number,
                              Pn_codigo_socio in number,
                              Pv_estado     in varchar2,
                              Pv_Error          out varchar2,
                              C_SOLICITUDES         out ref_cursor);
                             
                             
---------------------------------------------------------------------------------
 ---------------------------------------------------------------------------------  
 PROCEDURE P_AUTORIZA_CESION_CERTIFICADO( Pn_Codigo_Solicitud in number,
                                  Pn_Codigo_Socio    in number,
                                  Pv_plataforma         in varchar2,
                                  Pv_id_dispositivo     in varchar2,
                                  Pv_Error              out varchar2);
                                 
                                 
---------------------------------------------------------------------------------
 ---------------------------------------------------------------------------------  
 PROCEDURE P_OBTIENE_CESION_IMPRESION( Pn_Codigo_Empresa     in number,
                                  Pn_Codigo_Plazo       in number,                       
                                  Pv_Error              out varchar2,
                                  C_SOLICITUDES         out ref_cursor);   
                                 
                                 
---------------------------------------------------------------------------------
 ---------------------------------------------------------------------------------                                  
PROCEDURE P_CARGA_PARAMETROS_SIMULADOR_SMART( Pn_Codigo_moneda in number,
												Pn_Codigo_act_financiera in number,
												Pn_Codigo_Empresa in number,
												Pn_Codigo_Prod_Certificado in number,
												Pn_Codigo_Tipo_cli in number,
												Pn_Codigo_Usuario in number,
												Pn_Capital in number,
												Pn_Diasplazo in number,
												Pv_Forma_pago_Interes in varchar2,
												Pn_Porcentaje_Imp_Renta in number,
												Pn_Codigo_socio in number,
												C_PARAMETROS out ref_cursor,
												Pn_Permiso_Cambia_Int out number,
												Pv_Tiene_Retencion out varchar2,
												Pn_Tasa_Interes out number,
												Pn_Interes out number,
												Pn_Interes_Mensual out number,
												Pn_ret_impuestos out number,
												Pn_total out number,
												Pd_fecha_Vencimiento out date,
												Pv_dia_vencimiento out varchar2,
												Pn_Cert_Aportacion out number
												); 
PROCEDURE P_VERIFICA_CESION_CERTIFICADO_USUARIO(pn_codigo_usuario  in number, 
                                                  pn_codigo_socio    in number,
                                                  pn_codigo_empresa  in number,
                                                  pn_codigo_sucursal in number, 
                                                  pv_error          out varchar2,
                                                  pv_mensaje         out varchar2); 
                                                  
 PROCEDURE P_OBTENER_INFORMACION_TASA_POLIZAS (C_PARAMETROS out ref_cursor);
 
 
 PROCEDURE P_ACTUALIZACION_TASA_POLIZAS (pn_rango_incial        in number, 
                                          pn_rango_final         in number, 
                                          pn_tasa                in number,
                                          pn_dias_inicio         in number, 
                                          pn_dias_fin            in number,
                                          pn_rango_incial_ant    in number, 
                                          pn_rango_final_ant     in number, 
                                          pn_tasa_ant            in number,
                                          pn_dias_inicio_anterior in number, 
                                          pn_dias_fin_anterior    in number,
                                          pn_tipo_persona        in number, 
                                          pn_usuario             in number,
                                          pv_error               out varchar2);                            
                         
end PK_CERTIFICADO_DEPOSITO_GEN;
/
create or replace package body PK_CERTIFICADO_DEPOSITO_GEN is
  -- Private type declarations
  PROCEDURE P_ACTIVIDAD_PRODUCTO(Pn_Codigo_Empresa    in number,
                                 Pn_Codigo_moneda     in number,
                                 C_ACTIVIDAD_PRODUCTO out ref_cursor,
                                 C_PERIODICIDAD       out ref_cursor)
  is
  BEGIN
    OPEN C_ACTIVIDAD_PRODUCTO  FOR
      SELECT A.CODIGO_ACT_FINANCIERA, A.DESCRIPCION,B.CODIGO_PRODUCTO,B.DESCRIPCION DESCRIPCION_PRODUCTO
      FROM CONF_PRODUCTOS_FINANCIEROS A, CONF_PRODUCTOS B
      WHERE A.CODIGO_ACT_FINANCIERA=B.CODIGO_ACT_FINANCIERA
      AND A.CODIGO_EMPRESA=B.CODIGO_EMPRESA
      AND B.CODIGO_MONEDA=Pn_Codigo_moneda
      AND A.CODIGO_ACT_FINANCIERA IN (3)
      AND B.CODIGO_PRODUCTO=2
      AND A.CODIGO_EMPRESA = Pn_Codigo_Empresa;


    OPEN C_PERIODICIDAD FOR
        SELECT ALL CRED_PERIODICIDAD.CODIGO, CRED_PERIODICIDAD.DESCRIPCION
        FROM CRED_PERIODICIDAD
        WHERE CODIGO IN ('ME','VC','IA')
        and   CODIGO_EMPRESA = Pn_Codigo_Empresa
        order by codigo desc;

  END P_ACTIVIDAD_PRODUCTO;

  PROCEDURE P_OBTIENE_SOCIO( Pn_Codigo_Empresa    in number,
                             Pv_Filtro            in varchar2,
                             Pv_Filtro_Cedula     IN VARCHAR2,
                             Pv_filtro_codigo     IN VARCHAR2,
                             C_OBTIENE_SOCIO      out ref_cursor)
  IS
  BEGIN
      if Pv_Filtro is not null then
          OPEN C_OBTIENE_SOCIO FOR
            /*SELECT CASE WHEN A.SING_TIPOPERSONA=1 THEN A.MCLI_APELLIDO_PAT||' '||A.MCLI_APELLIDO_MAT||' '||A.MCLI_NOMBRES ELSE A.MCLI_RAZON_SOCIAL END NOMBRES,CODIGO_SOCIO,A.MCLI_NUMERO_ID, a.sing_tipopersona from SOCIOS A
            WHERE UPPER(CASE WHEN A.SING_TIPOPERSONA=1 THEN A.MCLI_APELLIDO_PAT||' '||A.MCLI_APELLIDO_MAT||' '||A.MCLI_NOMBRES
            ELSE A.MCLI_RAZON_SOCIAL END) like UPPER((Pv_Filtro||'%'))
            and codigo_empresa = Pn_Codigo_Empresa;*/
            SELECT  tab.nombres, 
                    tab.codigo_persona        as codigo_socio, 
                    tab.numero_identificacion as mcli_numero_id, 
                    tab.codigo_tipo_persona   as sing_tipopersona  
            FROM (
                    select p.codigo_persona, p.codigo_tipo_persona, p.numero_identificacion, 
                           case when p.codigo_tipo_persona = 1 then pn.apellido_paterno|| ' ' ||pn.apellido_materno|| ' ' ||pn.nombres
                           else pnn.razon_social end nombres
                    from VIMACOOP.pers_personas p
                        left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                        left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona 
                 ) tab 
            WHERE UPPER(nombres) like UPPER((Pv_Filtro||'%'));            
            
      end if;
      --busqueda por cedula
      if Pv_Filtro_Cedula is not null then
          OPEN C_OBTIENE_SOCIO FOR
            /*SELECT CASE WHEN A.SING_TIPOPERSONA=1 THEN A.MCLI_APELLIDO_PAT||' '||A.MCLI_APELLIDO_MAT||' '||A.MCLI_NOMBRES ELSE A.MCLI_RAZON_SOCIAL END NOMBRES,CODIGO_SOCIO,A.MCLI_NUMERO_ID from SOCIOS A
            WHERE trim(mcli_numero_id) LIKE (Pv_Filtro_Cedula || '%');*/
            SELECT  nombres, 
                    codigo_persona        as codigo_socio, 
                    numero_identificacion as mcli_numero_id, 
                    codigo_tipo_persona   as sing_tipopersona  
            FROM (
                    select p.codigo_persona, p.codigo_tipo_persona, p.numero_identificacion, 
                           case when p.codigo_tipo_persona = 1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                           else op.razon_social end nombres
                    from VIMACOOP.pers_personas p
                        left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                        left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona 
                 ) tab 
            WHERE TRIM(numero_identificacion) = Pv_Filtro_Cedula;            
      end if;
      
      --busqueda por codigo socio
      if Pv_filtro_codigo is not null then
          OPEN C_OBTIENE_SOCIO FOR
            /*SELECT CASE WHEN A.SING_TIPOPERSONA=1 THEN A.MCLI_APELLIDO_PAT||' '||A.MCLI_APELLIDO_MAT||' '||A.MCLI_NOMBRES ELSE A.MCLI_RAZON_SOCIAL END NOMBRES,CODIGO_SOCIO,A.MCLI_NUMERO_ID from SOCIOS A
            WHERE  trim(codigo_socio)= Pv_filtro_codigo;*/
            SELECT  case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                    else op.razon_social end nombres,
                    p.codigo_persona        as codigo_socio, 
                    p.numero_identificacion as mcli_numero_id, 
                    p.codigo_tipo_persona   as sing_tipopersona  
            FROM VIMACOOP.pers_personas p
                 left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                 left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona = p.codigo_persona 
            WHERE trim(p.codigo_persona) = Pv_filtro_codigo;      
      end if;
      
  END P_OBTIENE_SOCIO;

  PROCEDURE P_OBTIENE_CUENTAS(Pn_Codigo_Empresa in number,
                              Pn_Codigo_moneda  in  number,
                              Pn_CodigoSocio    in number,
                              Pn_codigo_usuario in number,
                              Pv_Error          out varchar2,
                              C_CUENTAS         out ref_cursor,
                              C_INFO_SOCIO      out ref_cursor)
  IS
       ln_existe_cuentas      number:=0;
       ln_existe_polizas_ant  number:=0;
       lv_Identificacion      varchar2(20);
       ln_tipo_poliza         number:=0;
       ln_usuario_asesor      number:=0;
  BEGIN
    IF Pn_CodigoSocio IS NULL or Pn_CodigoSocio <= 0 THEN
       Pv_Error:=('Atencion. Debe ingresar primeramente el socio..');
       return;
    END IF;

    ---Valida que existan cuentas del socio
    begin
      SELECT count(*)
      into ln_existe_cuentas
      FROM   CAPTA_CUENTAS_SOCIOS
      WHERE  codigo_socio          = Pn_CodigoSocio
      AND     codigo_estado        <> 2 --cerrada
      AND    codigo_producto       = 1  --saca solo ahorros a la vista
      AND    codigo_act_financiera = 1
      AND    codigo_tipo_cli       = 1
      AND    codigo_moneda         = Pn_Codigo_moneda
      AND    codigo_empresa        = Pn_Codigo_Empresa;
    exception when others then
      pv_error:='Error al momento de verificar las cuentas del socio: ' || sqlerrm;
      return;
    end;  
    
    if ln_existe_cuentas=0 then 
       Pv_Error:=('No existen cuentas asignadas al socio o sus Cuentas estan en estado Inactivas..');
       return;
    end if;
          
    OPEN C_CUENTAS FOR
      /*SELECT codigo_producto,cuen_numero_cuenta,cuen_nombre,cuen_nombre_bene,cuen_saldo_disp,
      (SELECT sing_tipopersona FROM socios WHERE codigo_socio=Pn_CodigoSocio) AS sing_tipopersona
      FROM   CAPTA_CUENTAS_SOCIOS
      WHERE  codigo_socio          = Pn_CodigoSocio
      AND     codigo_estado       <> 2 -- cuenta cerrada
      AND    codigo_producto       = 1  --saca solo ahorros a la vista
      AND    codigo_act_financiera = 1
      AND    codigo_tipo_cli       = 1
      AND    codigo_moneda         = Pn_Codigo_moneda
      AND    codigo_empresa        = Pn_Codigo_Empresa;*/
      SELECT  codigo_producto,
              cuen_numero_cuenta,
              cuen_nombre,
              cuen_nombre_bene,
              cuen_saldo_disp,
            ( select p.codigo_tipo_persona 
              from VIMACOOP.pers_personas p 
              where p.codigo_persona=pn_codigosocio
            ) as sing_tipopersona
      FROM   CAPTA_CUENTAS_SOCIOS
      WHERE  codigo_socio          = Pn_CodigoSocio
      AND    codigo_estado        <> 2  -- cuenta cerrada
      AND    codigo_producto       = 1  -- saca solo ahorros a la vista
      AND    codigo_act_financiera = 1
      AND    codigo_tipo_cli       = 1
      AND    codigo_moneda         = Pn_Codigo_moneda
      AND    codigo_empresa        = Pn_Codigo_Empresa;  
      
       --valida si es renovacion o poliza nueva.
    begin 
      select count(*) 
      into ln_existe_polizas_ant
      from capta_transacciones_tn where 
      trunc(movi_fecha_transa) between trunc(sysdate-90) and trunc(sysdate)
      and codigo_producto||codigo_transaccion||codigo_concepto in (
      SELECT codigo_producto||codigo_transaccion||codigo_concepto
      FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
      WHERE ID_TRANSA IN (13)
      and codigo_producto=1
      ) and cuen_numero_cuenta in  
      (select cuen_numero_cuenta from capta_cuentas_socios where codigo_socio=Pn_CodigoSocio and codigo_producto=1)
      and codigo_producto=1
      AND trim(movi_numero_comprob) NOT IN (select POLIZA_RENOVADA from CAPTA_POLIZAS_RENOVADAS);     
    exception when others then
      Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_OBTIENE_CENTAS- Error al tratara de obtener el estado de poliza..' || SQLERRM;
      RETURN;
    end;
    
      if ln_existe_polizas_ant=0 then
       ln_tipo_poliza:=1; --NUEVA
       --verifica si tiene asesor de la poliza desde el pre ingreso de socios.
       begin

         /*select max(gps.codigo_usuario)
         into ln_usuario_asesor
         from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
         where sna.num_identificacion=lv_Identificacion
         and sna.num_identificacion = gps.num_identificacion
         and gps.tipo_operacion='INVERSION';    */         
         /*select max(ps.codigo_usuario)
         into ln_usuario_asesor
         from socios_personas_no_aceptados sna
            inner join socios_gestion_posibles_soc ps on ps.num_identificacion = sna.num_identificacion
            left join socios s on s.mcli_numero_id = ps.num_identificacion
         where s.codigo_socio  =  Pn_CodigoSocio
         and ps.tipo_operacion = 'INVERSION'
         order by num_gestion desc;*/
         SELECT max(ps.codigo_usuario)
         INTO ln_usuario_asesor
         FROM socios_personas_no_aceptados sna
            inner join socios_gestion_posibles_soc ps on ps.num_identificacion = sna.num_identificacion
            left join VIMACOOP.pers_personas p on p.numero_identificacion = sna.num_identificacion
            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         WHERE p.codigo_persona  = Pn_CodigoSocio
         AND ps.tipo_operacion   = 'INVERSION'
         ORDER BY num_gestion desc;

         
         if ln_usuario_asesor is null then 
            ln_usuario_asesor:=Pn_codigo_usuario;
         end if;
       exception when others then 
         ln_usuario_asesor:=Pn_codigo_usuario;
       end;
    else
       ln_tipo_poliza:=2;  --RENOVADA
       ln_usuario_asesor:=Pn_codigo_usuario;
    end if;
      
      
    OPEN C_INFO_SOCIO FOR
      /*SELECT CASE WHEN SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ELSE MCLI_RAZON_SOCIAL END NOMBRES,MCLI_NUMERO_ID,
      NVL(ES_FINANCIERA,'N') ES_FINANCIERA,email, ln_tipo_poliza tipo_poliza, ln_usuario_asesor usuario_asesor,
       nvl((select case when to_char(mcli_fecnaci-90,'dd/mm')='29/02' then mcli_fecnaci-91 
                   else mcli_fecnaci-90 end + interval '18' YEAR from dual   ),'01/01/1900') as fecha_tope_edad, mcli_fecnaci      
      from SOCIOS
      WHERE   codigo_empresa = Pn_Codigo_Empresa
      AND CODIGO_SOCIO=Pn_CodigoSocio;*/
      SELECT nombres, 
             mcli_numero_id, 
             es_financiera, 
             email, 
             ln_tipo_poliza    as tipo_poliza, 
             ln_usuario_asesor as usuario_asesor,
             fecha_tope_edad,
             mcli_fecnaci
      FROM (
              select  p.numero_identificacion as mcli_numero_id, 
                      case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres
                      else op.razon_social end nombres, 
                      case when op.tipo_sociedad = 4 then 'S'
                      else 'N' end es_financiera,
                    
                    ( select correo_electronico from VIMACOOP.pers_correos_electronicos
                      where codigo_persona = p.codigo_persona
                      and   Principal      = 1
                      and   Estado         = 1 
                      and   codigo_tipo_correo = 1 
                    ) as email, 
                      
                      p.codigo_persona,
                nvl(( select case when to_char(pn.fecha_nacimiento-90,'dd/mm')='29/02' then pn.fecha_nacimiento-91 
                      else pn.fecha_nacimiento-90 end + interval '18' YEAR from dual   ),'01/01/1900'
                    ) as fecha_tope_edad, 
                      pn.fecha_nacimiento as mcli_fecnaci
                      
              from VIMACOOP.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                  left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona 
           ) tab 
      WHERE codigo_persona = Pn_CodigoSocio; 
      
/*SELECT MCLI_NUMERO_ID
      INTO lv_Identificacion
      from SOCIOS
      WHERE   codigo_empresa = Pn_Codigo_Empresa
      AND CODIGO_SOCIO=Pn_CodigoSocio;*/
      SELECT p.numero_identificacion
      INTO lv_Identificacion
      FROM VIMACOOP.pers_personas p
          left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
          left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
      WHERE p.codigo_persona = Pn_CodigoSocio;
   

  END P_OBTIENE_CUENTAS;


  PROCEDURE P_CARGA_PARAMETROS( Pn_Codigo_moneda           in number,
                                Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Codigo_Usuario          in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_Codigo_socio            in number,
                                pv_clase_poliza            in varchar2,
                                C_PARAMETROS               out ref_cursor,
                                Pn_Permiso_Cambia_Int      out number,
                                Pv_Tiene_Retencion         out varchar2,
                                Pn_Tasa_Interes            out number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number,
                                Pd_fecha_Vencimiento       out date,
                                Pv_dia_vencimiento         out varchar2,
                                Pn_Cert_Aportacion         out number,
                                pv_error                   out varchar2
                                )
  IS
    Ln_valor_ImpRenta   number:=0;
    ln_base_calculo     number:=0;
    Ln_aplica_retencion varchar2(2):=null;
    ln_tasa_capitaliza  number:=0;
    ln_tipo_persona     number:=0;
    ln_dia_vencimiento  number:=0;
    ln_dias_plazo_r     number:=0;
    ln_existe           number:=0;
    
  BEGIN

    --mod el 8 de agosto del 2018 por mv. para sacar la base de calculo.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado la base de calculo de interes de plazo fijo...' || sqlerrm;
      ln_base_calculo:=0;
      return;
    end;  
    if ln_base_calculo<360 then 
       --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- La configuracion de la base de calculo de interes de plazo fijo es incorrecta: ' || ln_base_calculo;
       return;
    end if;
    
    begin
      select max(par_valor)
      into ln_tasa_capitaliza
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_2'; 
    exception when others then 
      ln_tasa_capitaliza:=0;
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado el % para capitalizaci?n..' || sqlerrm;
      return;
    end;     
    ----mod 01/01/2022 aplica a 180 dias 
    begin
    select par_valor into ln_dias_plazo_r  from con_parametros 
    where par_modulo='PLZO_F' and par_codigo ='PLZO_3' and per_codigo = TO_CHAR(SYSDATE,'YYYY');
     exception when others then 
      pv_error:=('No existe parametrizado dias que se aplica retencion...');
      return;
    end;
 
--por pedido de Maria Eugenia. 7/10/2021
      begin 
          select count(*)
          into ln_existe
          from socios_excluye_capitaliza
          where trunc(sysdate)<=trunc(fecha_vigencia)
          and codigo_socio=Pn_Codigo_socio;
      exception when others then
          ln_existe:=0;                  
      end;
      
      if ln_existe>0 then 
         ln_tasa_capitaliza:=0;
      end if;
      --        
    --verifica que tenga permisos para cambiar la tasa de interes
    begin
      SELECT CODIGO_USUARIO 
      INTO Pn_Permiso_Cambia_Int 
      FROM CAPTA_CERTDEP_PERM_CAMBIA_INT
      WHERE CODIGO_USUARIO = Pn_Codigo_Usuario
      AND CODIGO_EMPRESA = Pn_Codigo_Empresa;
    exception when no_data_found then
      Pn_Permiso_Cambia_Int:=0;
    end;

    --si es MENOR o igual a 360 dias O forma de pago de interes es mensual debe tener retencion
    IF Pv_Forma_pago_Interes IN('ME','VC') and Pn_Diasplazo < ln_dias_plazo_r THEN
      Pv_Tiene_Retencion := 'S';
      BEGIN      
          /*select 'N' INTO Pv_Tiene_Retencion
          From socios s
          where codigo_socio = Pn_Codigo_socio
          and tiene_finalidad_lucro='N'
          and sing_tipopersona=2
          and codigo_empresa = Pn_Codigo_Empresa;*/
          SELECT 'N' 
          INTO Pv_Tiene_Retencion
          FROM VIMACOOP.pers_personas p
              left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
          WHERE p.codigo_persona    = Pn_Codigo_socio
          AND p.codigo_tipo_persona = 2
          AND pnn.finalidad_lucro   = 0;      
          
      EXCEPTION WHEN NO_DATA_FOUND THEN
        Pv_Tiene_Retencion := 'S';
      END;  
    ELSE 
      IF Pv_Forma_pago_Interes  IN ('ME','VC')  and Pn_Diasplazo >= ln_dias_plazo_r THEN
        ---OBTIENE EXLCUION DE RETENCION-----
        Ln_aplica_retencion := F_OBT_EXCLUSION_RETENCION(Pn_Codigo_socio,Pn_Codigo_Empresa); 
        IF Ln_aplica_retencion = 'S' THEN--SI APLICA RETENCION--
          Pv_Tiene_Retencion := 'S';
        ELSE 
          Pv_Tiene_Retencion := 'N';
        END IF;
      END IF;
    END IF;

    
    --- para obtener el valor de Certificados de Aportacion 
    if pv_clase_poliza = 'N' then--==N = POLIZA NORMAL
      begin
        select round(nvl((Pn_Capital*(ln_tasa_capitaliza/100/ln_base_calculo)*Pn_Diasplazo),0),2)
        into Pn_Cert_Aportacion
        from dual; 
      exception when others then 
        Pn_Cert_Aportacion:=0;
        return;
      end; 
    else--==D POLIZA DESMATERIALIZADA
      Pn_Cert_Aportacion:=0;
    end if;
     --Valida si es persona juridica. --agregado 2l 22/02/2021
    if pn_codigo_socio <> 0 then
            
      /*select sing_tipopersona
      into ln_tipo_persona
      From socios s
      where codigo_socio = Pn_Codigo_socio
      and codigo_empresa = Pn_Codigo_Empresa; */   
      SELECT p.codigo_tipo_persona as sing_tipopersona
      INTO ln_tipo_persona
      FROM VIMACOOP.pers_personas p
         left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
      WHERE p.codigo_persona = pn_codigo_socio;      
      if ln_tipo_persona=2 then
          Pn_Cert_Aportacion:=0;
      end if;
      
      --por pedido de Maria Eugenia. 7/10/2021
      begin 
          select count(*)
          into ln_existe
          from socios_excluye_capitaliza
          where trunc(sysdate)<=trunc(fecha_vigencia)
          and codigo_socio=Pn_Codigo_socio;
      exception when others then
          ln_existe:=0;                  
      end;
      
      if ln_existe>0 then 
         Pn_Cert_Aportacion:=0;
      end if;
    end if;
    
    OPEN C_PARAMETROS FOR
       SELECT b.codigo_capta_vista,a.descripcion,
             (select c.tasa from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = ln_tipo_persona 
             AND C.CLASE_POLIZA = pv_clase_poliza
             AND ROWNUM <= 1) tasa,
             (select c.periodicidad from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = ln_tipo_persona
             AND C.CLASE_POLIZA = pv_clase_poliza
             AND ROWNUM <= 1) periodicidad
       FROM   CONF_TIPOS_RUBROS_CAPTACIONES a, CONF_TIPOS_PRODUCTOS_CAPTA b
       WHERE  b.codigo_capta_vista = a.codigo_capta_vista
       AND    b.codigo_act_financiera = a.codigo_act_financiera
       AND    b.codigo_empresa = a.codigo_empresa
       AND    b.codigo_act_financiera= Pn_Codigo_act_financiera
       AND    b.codigo_tipo_cli = Pn_Codigo_Tipo_cli
       AND    b.codigo_producto = Pn_Codigo_Prod_Certificado
       AND    b.codigo_moneda = Pn_Codigo_moneda
       AND    b.codigo_empresa= Pn_Codigo_Empresa
       ORDER BY 1;

    --saco la tasa de interes de la configuracion
    begin
      select c.tasa 
      into Pn_Tasa_Interes 
      from CONF_INVERSION_RANGO_CALC_INT c
      where (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
      AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
      AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
      AND    c.codigo_capta_vista = 1
      AND    c.codigo_producto = Pn_Codigo_Prod_Certificado
      AND    c.codigo_act_financiera = Pn_Codigo_act_financiera
      AND    c.codigo_moneda = Pn_Codigo_moneda
      AND    c.codigo_empresa = Pn_Codigo_Empresa
      AND    C.SING_TIPO_PERSONA = ln_tipo_persona
      AND    C.CLASE_POLIZA = pv_clase_poliza;
    exception when others then
      Pn_Tasa_Interes:=0;
    end; 
    
    --saco el procentaje o valor del impuesto a la renta
    /*begin
      select valor 
      into Ln_valor_ImpRenta 
      from CONF_INVERSIONES_OTROS_CARGOS
      where codigo_empresa = Pn_Codigo_Empresa
      and   codigo_producto = Pn_Codigo_Prod_Certificado
      and   codigo_tipo_cli = Pn_Codigo_Tipo_cli
      and   codigo_act_financiera = Pn_Codigo_act_financiera
      and   codigo_capta_vista    = 7;
    exception when others then
      Ln_valor_ImpRenta:=0;
    end;*/
    
   
    --
    --varios calculos del certificado de deposito

    --CUANDO ES MAS o igual a 360 dias NO SE REALIZA LA RETENCION DEL 2% DEL IMP RENTA
    if pv_clase_poliza = 'N' then--N = POLIZA NORMAL
      IF Pv_Tiene_Retencion='N' THEN
        Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
        Pv_Tiene_Retencion := 'N';
        Pn_ret_impuestos := 0;
        Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0)- Pn_Cert_Aportacion,2);
      ELSE
        Pv_Tiene_Retencion := 'S';
        Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
        Pn_ret_impuestos := ROUND(NVL(Pn_Interes,0) * NVL(Pn_Porcentaje_Imp_Renta,0) / 100,2);
        Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0) - NVL(Pn_ret_impuestos,0)- Pn_Cert_Aportacion,2);
      END IF;

      IF Pv_Forma_pago_Interes = 'ME' THEN
         Pn_Interes_Mensual:=ROUND((NVL(Pn_Interes,0)-NVL(Pn_ret_impuestos,0))/(NVL(Pn_Diasplazo,0)/30),2);
      ELSE 
         Pn_Interes_Mensual := 0;
      END IF;
    else--D = CUANDO SE TRATA DE POLIZA DESMATERIALIZADA NO TIENE RETENCION
      Pv_Tiene_Retencion:='N';

      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pv_Tiene_Retencion := 'N';
      Pn_ret_impuestos := 0;
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0)- Pn_Cert_Aportacion,2);
      
      IF Pv_Forma_pago_Interes = 'ME' THEN
         Pn_Interes_Mensual:=ROUND((NVL(Pn_Interes,0)-NVL(Pn_ret_impuestos,0))/(NVL(Pn_Diasplazo,0)/30),2);
      ELSE 
         Pn_Interes_Mensual := 0;
      END IF;
    end if;

    Pd_fecha_Vencimiento := Pn_Diasplazo + trunc(sysdate);
    
    --Nueva validacion Verificamos el dia
    begin 
      select RTRIM(LTRIM(to_char(Pd_fecha_Vencimiento, 'dd')))
      into ln_dia_vencimiento
      from dual;
    exception when others then
      pv_error:='Error al obtener la fecha de vecimiento: ' || sqlerrm;
      return;
    end;
    
    if Pn_Capital >= 1000 then
      if ln_dia_vencimiento in(27,28,29,30,31) then
        pv_error:='Estimado usuario no puede realizar DPF con fecha de vencimiento: ' || Pd_fecha_Vencimiento ||'<br>' ||
                  'Por favor incremente o disminuya los D&iacute;as Plazo.';
        return;
       end if;
    end if;
    --fin validacion

    select RTRIM(LTRIM(to_char(Pd_fecha_Vencimiento, 'DAY','NLS_DATE_LANGUAGE=SPANISH')))
    into Pv_dia_vencimiento
    from dual;


  END P_CARGA_PARAMETROS;

  PROCEDURE P_CAMBIA_RETENCION( Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pn_Tasa_Interes            in number,
                                Pv_Tiene_Retencion         in varchar2,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_codigo_socio            in number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number)
  IS
    Ln_valor_ImpRenta number:=0;
    ln_base_calculo   number:=0;
    ln_tasa_capitaliza number:=0;
    ln_Cert_Aportacion number:=0;
    ln_tipo_persona number:=0;
  BEGIN

 
      
    --mod el 8 de agosto del 2018 por mv.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      return;
    end;  
    if ln_base_calculo<360 then 
       return;
    end if;
    
    --saco el procentaje o valor del impuesto a la renta
    select valor into Ln_valor_ImpRenta from CONF_INVERSIONES_OTROS_CARGOS
    where codigo_empresa = Pn_Codigo_Empresa
    and   codigo_producto = Pn_Codigo_Prod_Certificado
    and   codigo_tipo_cli = Pn_Codigo_Tipo_cli
    and   codigo_act_financiera = Pn_Codigo_act_financiera
    and   codigo_capta_vista    = 7;

  -- % tasa capitaliza para certificados de aportacion
     begin
      select max(par_valor)
      into ln_tasa_capitaliza
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_2'; 
    exception when others then 
      ln_tasa_capitaliza:=0;
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado el % para capitalizaci?n..' || sqlerrm;
      return;
    end;          
    
    --- para obtener el valor de Certificados de Aportacion
    begin
      select round(nvl((Pn_Capital*(ln_tasa_capitaliza/100/ln_base_calculo)*Pn_Diasplazo),0),2)
      into ln_Cert_Aportacion
      from dual; 
    exception when others then 
      ln_Cert_Aportacion:=0;
      return;
    end; 

    /*select sing_tipopersona
    into ln_tipo_persona
    From socios s
    where codigo_socio = Pn_Codigo_socio
    and codigo_empresa = Pn_Codigo_Empresa;*/
    select p.codigo_tipo_persona
    into ln_tipo_persona
    From VIMACOOP.pers_personas p
         left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
    where p.codigo_persona = Pn_Codigo_socio;    
      
    if ln_tipo_persona=2 then
        ln_Cert_Aportacion:=0;
    end if;
      
    --varios calculos del certificado de deposito

    --CUANDO ES MAS o igual a 360 dias NO SE REALIZA LA RETENCION DEL 2% DEL IMP RENTA
    IF Pv_Tiene_Retencion='N' THEN
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pn_ret_impuestos := 0;
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0)- ln_Cert_Aportacion,2);
    ELSE
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pn_ret_impuestos := ROUND(NVL(Pn_Interes,0) * NVL(Pn_Porcentaje_Imp_Renta,0) / 100,2);
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0) - NVL(Pn_ret_impuestos,0) - ln_Cert_Aportacion,2);
    END IF;
    IF Pv_Forma_pago_Interes = 'ME' THEN
       Pn_Interes_Mensual:=ROUND((NVL(Pn_Interes,0)-NVL(Pn_ret_impuestos,0))/(NVL(Pn_Diasplazo,0)/30),2);
    ELSE
       Pn_Interes_Mensual := 0;
    END IF;
  end P_CAMBIA_RETENCION;

  PROCEDURE P_DOCUMENTOS(Pn_codigo_Empresa  in number,
                         Pn_Codigo_Sucursal in number,
                         C_DOCUMENTOS       out ref_cursor)
  IS

  BEGIN
    OPEN C_DOCUMENTOS FOR
      select NUMERO_CERTIFICADO
      FROM CAPTA_DET_CONTROLDOC_CERTDEP
      WHERE ESTADO='P'
      AND CODIGO_EMPRESA=Pn_codigo_Empresa
      AND CODIGO_SUCURSAL_DEST=Pn_Codigo_Sucursal
      ORDER BY NUMERO_CERTIFICADO;
  END P_DOCUMENTOS;


  PROCEDURE P_REASIGNA_DOCUMENTO( Pn_NumeroCertificado    in number,
                                  Pn_NumeroDocumentoNuevo in number,
                                  Pn_Codigo_Sucursal      in number,
                                  Pn_Codigo_Usuario       in number,
                                  Pv_Error                out varchar2)
  IS
    lv_codigo_error  varchar2(200):=null;
  BEGIN
    PK_CERTIFICADO_DEPOSITO.P_ACTUALIZA_ESTADO_DOCUMENTO(Pn_NumeroCertificado,
                                                         Pn_NumeroDocumentoNuevo,
                                                         Pn_Codigo_Sucursal,
                                                         Pn_Codigo_Usuario,
                                                         lv_codigo_error);
    IF (lv_codigo_error IS NOT NULL) THEN
      Pv_Error:='Atencion: '||lv_codigo_error;
    END IF;
  END P_REASIGNA_DOCUMENTO;

  PROCEDURE P_GRABAR( Pn_Codigo_Empresa          in number,
                      Pn_Codigo_Sucursal         in number,
                      Pn_Codigo_Agencia          in number,
                      Pn_Codigo_Moneda           in number,
                      Pn_Codigo_act_financiera   in number,
                      Pn_Codigo_Prod_Certificado in number,
                      Pn_Codigo_Tipo_cli         in number,
                      Pn_Codigo_Socio            in number,
                      Pn_Codigo_Producto         in number,
                      Pn_Cuen_numero_Cuenta      in number,
                      Pn_Codigo_Usuario          in number,
                      Pn_Capital                 in number,
                      Pn_Diasplazo               in number,
                      Pn_Tasa_Interes            in number,
                      Pn_tasa_int_parametro      in number,
                      Pv_Tiene_Retencion         in varchar2,
                      Pv_renovacion              in varchar2,
                      Pv_Forma_pago_Interes      in varchar2,
                      Pv_Host                    in varchar2,
                      Pn_usuario_asesor          in number,
                      Pn_Porcentaje_Imp_Renta    in number,
                      Pv_tipo_beneficiario       in varchar2,
                      Pn_codigo_excepcion        in number,
                      Pv_observaciones_excepcion in varchar2,
                      Pn_tipo_poliza             in number, --nueva, renovada, etc.
                      pn_poliza_renovada         in number,
                      pv_clase_poliza            in varchar2, --==N POLIZA NORMAL, D = POLIZA DESMATERIAZADO
                      pv_renovacion_automatica   in varchar2, 
                      pv_ren_automatica_desc     in varchar2,
                      Pn_Codigo_Plazo            in out number,
                      Pn_numero_certificado      in out number,
                      PV_LICITUD                 OUT VARCHAR2,
                      Pv_Error                   out varchar2)
  IS
    --Ln_valor_ImpRenta            number:=0;
    Ln_Interes_Mensual           number:=0;
    Ln_Interes                   number:=0;
    Ln_retencion_imp_renta       number:=0;
    Ln_total                     number:=0;
    Ld_fecha_Vencimiento         date:=null;
    Ln_cuen_saldo_disp           number:=0;
    Ln_SucursalSocio             number:=0;
    Lv_Identificacion            varchar2(20):=null;
    Ln_NumeroTrx                 number:=0;
    Lv_CodigoError               varchar2(500):=null;
    Lv_Cuenta_Contable_Cre       varchar2(30):=null;
    ln_nro_pago                  number:=0;
    ln_base_calculo              number:=0;
    ln_tran_capital              number:=0;
    ln_concep_capital            number:=0;
    ln_tran_interes              number:=0;
    ln_concep_interes            number:=0;
    ln_tran_ret_int_1            number; 
    ln_concep_ret_int_1          number;   
    ln_tran_ret_int_2            number; 
    ln_concep_ret_int_2          number;   
    lv_necesita_autorizacion     varchar2(1):=null;
    lv_estado_pf                 varchar2(1):='P';
    lv_observac_autoriza         varchar2(200);
    lv_estado_autoriza           varchar2(1);
    --lv_poliza_nueva              varchar2(1):='N';
    lv_mensaje                   varchar2(500):=null;
    lv_nombre_empresa            varchar2(500):=null;
    ln_tasa_capitaliza_plz2      number:=0;
    ln_tipo_persona              number:=0;
    lv_es_financiera             varchar2(1):=null;
    ln_existe_dpf_firma          number:=0;
    LN_EXISTE_CERTIFICADO        number:=0;
    ln_existe_cert               number:=0;
  -- Procedimiento que permite actualizar la secuencia de los plazos s
    -- de la tabla secuencias identificado con el codigo 8
    --Ln_codigo_plazo        number:=0;
    CURSOR c_secuencia_plazo IS
      SELECT secuencia FROM CONF_SECUENCIAS_SISTEMA
      WHERE  codigo_secuencia = case when pv_clase_poliza = 'N' then 8 else 20 end --secuencia de los plazos fijos
      AND    codigo_empresa = Pn_Codigo_Empresa
      FOR UPDATE OF secuencia;
    Ln_codigo_socio  number:=0;
    ln_existe        number:=0;
    Pv_cumple_edad   varchar2(20):=null;
    Pn_dias          varchar2(20):=null;
    ln_sig_tipo_persona number :=0;
    ln_sing_tipo_edad number :=0;
    ln_proceso_contable      number:=0;
    Lv_mensajeria1        varchar2(1000):=null;
    lv_numero_id          varchar2(30):=null;
    ln_mensaje            varchar2(100):=null;
  BEGIN
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'C5_F_CAJ04_CD', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       
        P_VER_LISTAS_CONTROL(PN_CODIGO_SOCIO,null,null,null,'FINANCIERO',Lv_mensajeria1,Pv_error);
        if pv_error is null then
           if lv_Mensajeria1 is not null then
             PV_ERROR :=lv_Mensajeria1;
             return;
          end if;
        end if;  
        
         --verifica si el socio esta sentenciado
      P_VER_SOCIOS_SENTENCIADOS( PN_CODIGO_SOCIO,
                                 null,---,pv_cedula,
                                 NULL,--APELLIDO
                                 NULL,--NOMBRES
                                 lv_Mensajeria1,
                                 PV_ERROR);

     if pv_error is null then
          if lv_Mensajeria1 is not null then
             PV_ERROR :=lv_Mensajeria1;
             return;
          end if;
     end if;
       
      PK_PLAZO_FIJO_SMART.P_VERIFICA_EDAD_PLAZO_SOCIO(Pn_Cuen_numero_Cuenta,Pn_Codigo_Producto,Pn_Diasplazo,Pn_dias,Pv_cumple_edad,Pv_Error);
      if Pv_cumple_edad ='NO' then
        return;
      end if;  
         --fin validacion permisos
         
       -- fc 08_09_2023 sol. retirar
 /*     --valida licitud de fondos
      select mcli_numero_id into lv_numero_id
      from socios where codigo_socio =PN_CODIGO_SOCIO;         
           
      P_MENSAJES_LICITUDES(PN_CODIGO_EMPRESA, PN_CODIGO_SOCIO ,lv_numero_id, ln_mensaje , pv_error);
      if length( ln_mensaje) >0 then
      PV_ERROR := ln_mensaje;
      return;
      end if;      
      -- fin*/
       
         
    if Pn_tasa_int_parametro=0 then 
       pv_error:='No se puede realizar poliza con tasa de interes 0 en parametros..';
       return;
    end if;
    
    --valida que el socioi tenga cuenta de certificados
    select count(*)
    into ln_existe_cert 
    from capta_cuentas_socios 
    where codigo_socio = Pn_Codigo_Socio
    and codigo_producto=2
    and codigo_estado not in (2);
    
    /*select s.sing_tipopersona into ln_sig_tipo_persona from socios s
    where s.codigo_Socio = Pn_Codigo_Socio;*/
    SELECT P.CODIGO_TIPO_PERSONA
    INTO ln_sig_tipo_persona 
    FROM VIMACOOP.pers_personas p
        left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
        left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
    WHERE p.codigo_persona = Pn_Codigo_Socio; 
        
    if ln_sig_tipo_persona= 1 then
     /*select sing_tipo_edad_socio into ln_sing_tipo_edad from socios_solisoc_pers_natural nat
     where codigo_socio = Pn_Codigo_Socio;*/
        SELECT CASE WHEN (f_calcula_edad(pn.codigo_persona)) >= 18 THEN 1 ELSE 2 END  --f_calcula_edad(pn.codigo_persona)
        INTO ln_sing_tipo_edad 
        FROM VIMACOOP.pers_personas p
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
            left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
        WHERE p.codigo_persona = Pn_Codigo_Socio;     
    end if;
    
    
    if ln_existe_cert<=0  and ln_sing_tipo_edad =1 then
       Pv_Error:='No se puede generar poliza.. el socio no dispone de una cuenta de certificados... ';
       return; 
    end if;   
    
    --verifica que plazo fijo tenga excepcion y el estado de la autorizacion
    begin
      select estado_autoriza, observac_autoriza
      into lv_estado_autoriza, lv_observac_autoriza
      from CAPTA_EXCEPCIONES_CERTIFICADOS
      where codigo_plazo=Pn_Codigo_Plazo;
      /* mof 5/11
      if lv_estado_autoriza is null then 
         pv_error:='Plazo Fijo aun no dispone de autorizacion de la excepcion....';
         return;
      end if; 

      if lv_estado_autoriza='N' then 
         pv_error:='Negada la autorizacion de este documento.. Observac: ' || nvl(lv_observac_autoriza,' ');
         return;
      end if;
      */
    exception when no_data_found then 
      null;
    when others then
      Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- Error al verificar si PF esta con excepciones..' || sqlerrm;
      return;
    end;
  
    --mod. 31/10/2018
    
    lv_estado_pf:='P';
    lv_necesita_autorizacion:='N';
    
    --mod. el 23 de octubre MV.
   --solictado por Fredy arias 28-02-2024
    IF Pn_Tasa_Interes > 11 then 
       pv_error:='No se puede superar el 11% de la tasa de interes...';
       return;
    end if;
    --
    --
    /*
    if Pn_Tasa_Interes>Pn_tasa_int_parametro then
       --verifica que exista en al bandeja la autorizacion.
       lv_necesita_autorizacion:='S';
       lv_estado_pf:='X';
       --en caso que este autorizado 
       if lv_estado_autoriza='V' Then --V=AUTORIZADO
         lv_necesita_autorizacion:='N';
         lv_estado_pf:='P';
       end if;
    else
       lv_necesita_autorizacion:='N';
       lv_estado_pf:='P';
    end if;
    */
    
    --mod el 8 de agosto del 2018 por mv.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado la base de calculo de interes de plazo fijo...' || sqlerrm;
      return;
    end;  
    if ln_base_calculo<360 then 
       Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- La configuracion de la base de calculo de interes de plazo fijo es incorrecta: ' || ln_base_calculo;
       return;
    end if;
    --===========================
    --lv_poliza_nueva:='N';
    
    if pv_clase_poliza = 'D' then
      select count(*)
      into ln_existe_dpf_firma 
      from CAPTA_DOCUMENTOS_FIRMADAS_DPF
      where codigo_plazo = pn_codigo_plazo
      and clase_poliza = pv_clase_poliza;
      
      if ln_existe_dpf_firma <=0 then
        Pv_Error:='No se puede confirmar el DPF: ' || pn_codigo_plazo || ' debido a que no se encuetra firmado el documento.';
        return; 
      end if;
    end if;
    
    if nvl(Pn_Codigo_Plazo,0)=0 then 
      --lv_poliza_nueva:='S';
      OPEN c_secuencia_plazo;
        
      FETCH c_secuencia_plazo 
      INTO Pn_Codigo_Plazo;
        
      UPDATE CONF_SECUENCIAS_SISTEMA SET secuencia = nvl(secuencia,0) + 1
      WHERE  codigo_secuencia = case when pv_clase_poliza = 'N' then 8 else 20 end --secuencia de los plazos fijos
      AND    codigo_empresa = Pn_Codigo_Empresa;
        
      CLOSE c_secuencia_plazo;

      --===========================
      --===========================
      begin
        select nvl(min(numero_certificado),0)
        into  Pn_numero_certificado
        from  CAPTA_DET_CONTROLDOC_CERTDEP
        where codigo_sucursal_dest = Pn_Codigo_Sucursal
        and   codigo_empresa       = Pn_Codigo_Empresa
        and   estado               = 'P';
      exception when no_data_found then
        Pv_Error:=('No tiene asigando documentos de Certificado de Deposito.. Consulte a Contabilidad. Gracias.');
        return;
      end;
      if Pn_numero_certificado = 0 then
        Pv_Error:=('No tiene asigando documentos de Certificado de Deposito.. Consulte a Contabilidad. Gracias.');
        return;
      end if;

      begin
        update CAPTA_DET_CONTROLDOC_CERTDEP
        set codigo_socio = Pn_Codigo_Socio,
            cuen_numero_cuenta = Pn_Cuen_numero_Cuenta,
            valor = Pn_Capital,
            estado = 'C',
            codigo_usuario_entrega = Pn_Codigo_Usuario,
            codigo_certificado = Pn_Codigo_Plazo,
            fecha_entrega = sysdate
        where numero_certificado=Pn_numero_certificado
        and   codigo_sucursal_dest = Pn_Codigo_Sucursal
        and codigo_empresa=Pn_Codigo_Empresa
        and estado ='P';
      exception when others then
        Pv_Error:=('No se puede grabar porque no tiene papeleria de Certificados...');
        return;
      end;
    else
      delete from CAPTA_CUENTAS_CERT_DEPOSITO
      where codigo_plazo=Pn_Codigo_Plazo
      and clase_poliza = pv_clase_poliza;
        
      delete from CAPTA_CERTDEP_OT_BENEFICIARIOS
      where codigo_plazo=Pn_Codigo_Plazo
      and clase_poliza = pv_clase_poliza;

      delete from capta_tabla_plazofijo 
      where codigo_plazo=Pn_Codigo_Plazo
      and clase_poliza = pv_clase_poliza;
        
      delete from capta_certificados_deposito
      where codigo_plazo=Pn_Codigo_Plazo
      and clase_poliza = pv_clase_poliza;
        
      if pv_clase_poliza = 'D' then
        delete from CAPTA_POLIZAS_RENOVADAS
        where codigo_plazo=Pn_Codigo_Plazo
        and clase_poliza = pv_clase_poliza;
        
        delete from capta_cuentas_cert_deposito
        where codigo_plazo=Pn_Codigo_Plazo
        and clase_poliza = pv_clase_poliza;
      end if;
    end if;
    
    if pv_clase_poliza = 'D' then
      begin
        update CAPTA_DET_CONTROLDOC_CERTDEP
        set codigo_socio = Pn_Codigo_Socio,
            cuen_numero_cuenta = Pn_Cuen_numero_Cuenta,
            valor = Pn_Capital,
            estado = 'C',
            codigo_usuario_entrega = Pn_Codigo_Usuario,
            codigo_certificado = Pn_Codigo_Plazo,
            fecha_entrega = sysdate
        where numero_certificado=Pn_numero_certificado
        and   codigo_sucursal_dest = Pn_Codigo_Sucursal
        and codigo_empresa=Pn_Codigo_Empresa;
      exception when others then
        Pv_Error:=('No se puede grabar porque no tiene papeleria de Certificados...');
        return;
      end;
      --==Desbloqueamos el saldo
      begin
        P_DESBLOQUEA_CTA(pn_cuen_numero_cuenta,
                         pn_codigo_producto,
                         Pn_Capital, --valor desbloqueo
                         15, --   in number, --si viene 0 desbloquea todos los motivos
                         pv_error);
      exception when others then
        pv_error:= pv_error || 'Error al momento de desbloquear el saldo: ' || sqlerrm;
        return;
      end;                 
    end if;


    --===========================
    --saco el procentaje o valor del impuesto a la renta
    /*select valor 
    into Ln_valor_ImpRenta 
    from CONF_INVERSIONES_OTROS_CARGOS
    where codigo_empresa = Pn_Codigo_Empresa
    and   codigo_producto = Pn_Codigo_Prod_Certificado
    and   codigo_tipo_cli = Pn_Codigo_Tipo_cli
    and   codigo_act_financiera = Pn_Codigo_act_financiera
    and   codigo_capta_vista    = 7;*/

    --varios calculos del certificado de deposito

    --CUANDO ES MAS o igual a 360 dias NO SE REALIZA LA RETENCION DEL 2% DEL IMP RENTA
    if pv_clase_poliza = 'N' then--==
      IF Pv_Tiene_Retencion='N' THEN
        Ln_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
        Ln_retencion_imp_renta := 0;
        Ln_total := ROUND(NVL(Pn_Capital,0) + NVL(Ln_Interes,0),2);
      ELSE
        Ln_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
        Ln_retencion_imp_renta := ROUND(NVL(Ln_Interes,0) * NVL(Pn_Porcentaje_Imp_Renta,0) / 100,2);
        Ln_total := ROUND(NVL(Pn_Capital,0) + NVL(Ln_Interes,0) - NVL(Ln_retencion_imp_renta,0),2);
      END IF;
      IF Pv_Forma_pago_Interes = 'ME' THEN
         Ln_Interes_Mensual:=ROUND((NVL(Ln_Interes,0)-NVL(Ln_retencion_imp_renta,0))/(NVL(Pn_Diasplazo,0)/30),2);
      ELSE
         Ln_Interes_Mensual := 0;
      END IF;
    else
      Ln_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Ln_retencion_imp_renta := 0;
      Ln_total := ROUND(NVL(Pn_Capital,0) + NVL(Ln_Interes,0),2);
      
      IF Pv_Forma_pago_Interes = 'ME' THEN
         Ln_Interes_Mensual:=ROUND((NVL(Ln_Interes,0)-NVL(Ln_retencion_imp_renta,0))/(NVL(Pn_Diasplazo,0)/30),2);
      ELSE
         Ln_Interes_Mensual := 0;
      END IF;
    end if;
    --===========================
    Ld_fecha_Vencimiento := Pn_Diasplazo + trunc(sysdate);

    begin
      if pv_clase_poliza = 'N' then
        select max(par_valor)
        into ln_tasa_capitaliza_plz2
        from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_2'; 
      
        --Valida si es persona juridica. --agregado 2l 22/02/2021
        /*select sing_tipopersona
        into ln_tipo_persona
        From socios s
        where codigo_socio = Pn_Codigo_socio
        and codigo_empresa = Pn_Codigo_Empresa;*/    
        SELECT p.Codigo_Tipo_Persona
        INTO ln_tipo_persona
        FROM VIMACOOP.pers_personas p
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
            left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
        WHERE p.codigo_persona = Pn_Codigo_Socio;          
        
        if ln_tipo_persona=2 then
            ln_tasa_capitaliza_plz2:=0;
        end if;
      else
        ln_tasa_capitaliza_plz2:=0;
      end if;
      
      
     --por pedido de Maria Eugenia. 7/10/2021
      begin 
          select count(*)
          into ln_existe
          from socios_excluye_capitaliza
          where trunc(sysdate)<=trunc(fecha_vigencia)
          and codigo_socio=Pn_Codigo_socio;
      exception when others then
          ln_existe:=0;                  
      end;
          
      if ln_existe>0 then 
         ln_tasa_capitaliza_plz2:=0;
      end if;
          --
          --
      
      ---VALIDAMOS EL PORCENTAJE IMPUESTO A AL RENTA--
      if pv_clase_poliza = 'N' then
        if ln_tipo_persona=2 then--VALIDAMOS QUE SEA UNA PERSONA JURIDICA
          begin
          /*select es_financiera
          into lv_es_financiera 
          from socios
          where codigo_socio = Pn_Codigo_socio;*/
          /*SELECT count(*)
          INTO lv_es_financiera 
          FROM VIMACOOP.pers_personas p
              left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
              left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
          WHERE pnn.codigo_persona   = Pn_Codigo_Socio;*/
          
          select  
            CASE WHEN P.CODIGO_TIPO_PERSONA = '1' THEN 'N' ELSE
            case when pnn.tipo_sociedad = 4 then 'S' else 'N' end 
              END es_financiera
              into lv_es_financiera 
            from VIMACOOP.pers_personas p
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        where p.codigo_persona =Pn_Codigo_Socio;
        
          --AND trim(codigo_actividad) = 'K641902';          
          exception when others then
            Pv_Error:='No se puede verificar si es un institucion financiera. Por favor actualzar la informacion del socio.' ||sqlerrm;
            return;
          end;
          
          if lv_es_financiera = 'S' then--Cuando es una institucion financiera el procentaje es el 1%
            if Pn_Porcentaje_Imp_Renta <> 1 then
              Pv_Error:='El socio: ' || Pn_Codigo_socio || ' es un institucion financiera, el impuesto tiene que ser 1%, por favor verificar la informacion. Impuesto parametro: ' || Pn_Porcentaje_Imp_Renta;
              return;
            end if;
          else
            if Pn_Porcentaje_Imp_Renta <> 2 then
              Pv_Error:='El socio: ' || Pn_Codigo_socio || ' es una persona juridica, el impuesto tiene que ser 2%, por favor verificar la informacion. Impuesto parametro: ' || Pn_Porcentaje_Imp_Renta;
              return;
            end if;
          end if;
        else--Validacion para la persona natural
          if Pn_Porcentaje_Imp_Renta <> 2 then
            Pv_Error:='El socio: ' || Pn_Codigo_socio || ' es una persona natural, el impuesto tiene que ser 2%, por favor verificar la informacion. Impuesto parametro: ' || Pn_Porcentaje_Imp_Renta;
            return;
          end if;
        end if;
      end if;
      --FINA VALIDACION IMPUESTO A AL RENTA
      
      insert into capta_certificados_deposito
      (codigo_plazo, codigo_sucursal, codigo_agencia, codigo_empresa,codigo_act_financiera,  codigo_producto, codigo_moneda, codigo_usuario,codigo_maquina, codigo_socio, codigo_tipo_cli, fecha_sis_liquida, capital,       
      tasa_interes, diasplazo, interes, total, fecha_captacion, fecha_vencimiento, fecha_sistema, forma_liquidacion, 
      codigo_transa_acred, concepto_transa_acred, estado, retencion_imp_renta, interes_mensual,forma_pago_interes, 
      bloqueado,numero_certificado,renovacion,tiene_retencion, codigo_usuario_asesor, porcentaje_impuesto_renta, codigo_movimiento,base_calculo,
      tipo_poliza, poliza_renovada, tipo_beneficiario,plataforma,tasa_capitaliza,valor_capitaliza,clase_poliza,renovacion_automatica,renovacion_capital_interes)
      VALUES (Pn_Codigo_Plazo, Pn_codigo_sucursal, Pn_codigo_agencia, Pn_codigo_empresa,
              Pn_codigo_act_financiera, Pn_Codigo_Prod_Certificado, Pn_codigo_moneda, Pn_codigo_usuario,
              Pv_Host, Pn_codigo_socio, Pn_codigo_tipo_cli, sysdate, Pn_capital,
              Pn_tasa_interes, Pn_diasplazo, Ln_interes, Ln_total, sysdate, Ld_fecha_Vencimiento, sysdate, null, null, null, lv_estado_pf,
              Ln_retencion_imp_renta,
              Ln_interes_mensual,
              Pv_forma_pago_interes,
              'N',
              Pn_numero_certificado,
              Pv_renovacion,Pv_tiene_retencion,Pn_usuario_asesor,
              Pn_Porcentaje_Imp_Renta,
              0, --codigo movimiento debito de ahorros 
              ln_base_calculo,
              Pn_tipo_poliza,
              pn_poliza_renovada,
              Pv_tipo_beneficiario,
              'VENTANILLA', nvl(ln_tasa_capitaliza_plz2,0), 
              round((Pn_capital*(ln_tasa_capitaliza_plz2/100/ln_base_calculo)*Pn_diasplazo),2),
              pv_clase_poliza,
              pv_renovacion_automatica, 
              pv_ren_automatica_desc);
    exception when others then
      Pv_Error := 'Error al guardar capta_certificados_deposito. '||sqlerrm;
      return;
    end;
    
    --mod. 31/10/2018 Agrega en tabla para autorizacion de cambio de tasas
    if Pn_Tasa_Interes>Pn_tasa_int_parametro then
    
        INSERT INTO CAPTA_EXCEPCIONES_CERTIFICADOS VALUES (
        Pn_Codigo_Plazo, --CODIGO_PLAZO
        Pn_capital, --CAPITAL
        Pn_diasplazo, --DIASPLAZO
        Pn_tasa_int_parametro, --TASA_INT_PARAMETROS
        Pn_Tasa_Interes, --TASA_INT_PROPUESTA
        Pn_codigo_usuario, --CODIGO_USUARIO_SOLI
        0, --CODIGO_USUARIO_AUTORIZA
        NULL, --FECHA_AUTORIZACION
        NULL, --PLATAFORMA
        Pv_observaciones_excepcion, -- observaciones de la excepcion
        null, -- observaciones de autorizacion
        null,
        Pn_codigo_excepcion,
        pv_clase_poliza
        );    
    end if;
    --
    if Pn_Tasa_Interes<Pn_tasa_int_parametro then --crea mensaje de felicitacion por buena gestion.
        SELECT nombre 
        into lv_nombre_empresa
        FROM SIFV_EMPRESAS 
        where codigo_empresa=Pn_Codigo_Empresa; 
       
        begin
          -- Call the procedure
          lv_mensaje:='La Cooperativa ' || trim(lv_nombre_empresa) || ', felicita!! a Ud. por su buena gestion en la captacion de la Poliza Nro: ' || Pn_numero_certificado;
          pk_mensajes_operativos.p_envia_mensaje(Pn_Codigo_Empresa,
                                                 3, -- :pn_codigo_usuario_envia,
                                                 Pn_codigo_usuario,--Pn_usuario_asesor fc07-05-2021(soporte), --pn_codigo_usuario_destino 
                                                 lv_mensaje,
                                                 'server', --pv_terminal => :pv_terminal,
                                                 Pv_error);
        exception when others then 
          Pv_error:='-PK_CERTIFICADO_DEPOSITO.P_GRABAR- Error al trata de enviar el mensaje. ' || sqlerrm;
          return;
        end;     
    end if;
    --
            
    select nvl(cuen_saldo_disp,0) 
    into Ln_cuen_saldo_disp 
    from capta_cuentas_socios
    where codigo_producto=Pn_Codigo_Producto
    and cuen_numero_cuenta=Pn_Cuen_numero_Cuenta
    and codigo_empresa=Pn_Codigo_Empresa;

    begin
      insert into capta_cuentas_cert_deposito
      values (Pn_codigo_empresa, 1, Pn_codigo_tipo_cli, Pn_codigo_moneda,
              Pn_Codigo_Producto, Pn_codigo_plazo, Pn_cuen_numero_cuenta,
              Ln_cuen_saldo_disp, 1, 0, null,pv_clase_poliza);
    exception when others then
      Pv_Error := 'Error al grabar cuentas del certificado de deposito #: ' || Pn_Codigo_Plazo || ' Error: ' || sqlerrm;
      return;
    end;

    --============================================================
    -- Procedimiento para realizar la Nota de Debito de la cuenta del socio
    if lv_necesita_autorizacion='N' then 
        BEGIN
          /*SELECT codigo_sucursal, mcli_numero_id
          INTO Ln_SucursalSocio,Lv_Identificacion
          FROM SOCIOS
          WHERE CODIGO_SOCIO   = Pn_Codigo_Socio
          and   codigo_empresa = Pn_codigo_Empresa;*/
          SELECT ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) , p.numero_identificacion
          INTO ln_sucursalsocio, lv_identificacion
          FROM VIMACOOP.pers_personas p
              left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
              left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
          WHERE p.codigo_persona = Pn_Codigo_Socio;  
        EXCEPTION WHEN NO_DATA_FOUND THEN
          Pv_Error := 'Error. No existe la sucursal del socio..No puede proseguir con la Grabacion.';
          return;
        END;

        --mod. el 8/08/2018 mv.
        begin 
          SELECT codigo_transaccion, codigo_concepto 
          into ln_tran_capital, ln_concep_capital
          FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
          where codigo_producto=Pn_Codigo_Producto --ln_codigo_prod_vence_poliza
          and id_transa=18; --18=N/D para pasar a plazo fijo
                      
        exception when others then
          Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configrado el tipo de transaccion para debito de ahorros a Plazo Fijo.. '||' - '|| Pn_Codigo_Producto|| ' - '|| sqlerrm;
          return;
        end;
  
      SELECT count(*) INTO LN_EXISTE_CERTIFICADO 
      FROM CAPTA_TRANSACCIONES_TN TN
      WHERE TN.CUEN_NUMERO_CUENTA = Pn_Cuen_numero_Cuenta
      AND TN.CODIGO_PRODUCTO = Pn_Codigo_Producto
      AND TN.CODIGO_TRANSACCION = ln_tran_capital
      AND TN.CODIGO_CONCEPTO = ln_concep_capital
      AND TRUNC(MOVI_FECHA_SISTEMA)=trunc(sysdate)
      AND MOVI_NUMERO_COMPROB = 'Cert.Deposito#:'||Pn_Codigo_Plazo;


       if LN_EXISTE_CERTIFICADO > 0 then 
        Pv_Error:= 'El certificado de Plazo fijo Nro.'|| Pn_Codigo_Plazo ||' ya sido efectuado...';
        return;
      end if;  
                       
        PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                             1,--actividad_Financiera,
                                             Pn_Codigo_Tipo_cli,
                                             Pn_Codigo_Producto,--producto,
                                             Pn_Codigo_Moneda,
                                             ln_concep_capital,--codigo_concepto,
                                             Pn_Cuen_numero_Cuenta,
                                             Lv_Identificacion,
                                             ln_tran_capital,--codigo_transaccion,
                                             'Cert.Deposito#:'||Pn_Codigo_Plazo,--num_comprobante,
                                             Pn_Capital,
                                             0,--Valor_Cheque,
                                             'NOTA DE DEBITO CERTIFICADO DE DEPOSITO # '||Pn_Codigo_Plazo,--.Observaciones,
                                             Pn_Codigo_Sucursal,
                                             Pn_Codigo_Agencia,
                                             Pv_Host,
                                             Pn_Codigo_Usuario,
                                             Ln_SucursalSocio,
                                             null, --cuenta contable que mod. en transa
                                             Ln_NumeroTrx,
                                             PV_LICITUD,
                                             Ln_codigo_socio,
                                             Lv_CodigoError  );
         if Lv_CodigoError is not null then
            Pv_Error := (Lv_CodigoError);
            return;
         end if;
         
         --05/01/2017 Actualiza el certificado de deposito con el numero de transaccion con que se realiza del debito de la cuenta de ahorros.
         update capta_certificados_deposito
         set codigo_movimiento=Ln_NumeroTrx
         where codigo_plazo=Pn_Codigo_Plazo;
         --fin 
    end if; -- lv_necesita_autorizacion='N' 
    --============================================================
    --procedimientos para efectuar la contabilizacion
    if lv_necesita_autorizacion='N' then 
      
        if pv_clase_poliza='N' then
           ln_proceso_contable:=96; --plazo fijo normal
        else
           ln_proceso_contable:=1021; --plazo fijo desmaterializado 
        end if;
              
        for c in (  SELECT cue_codigo FROM CONF_DETALLE_PROCESOS_CONTA
                    WHERE  CODIGO_PROC_CONTABLE  = ln_proceso_contable --proceso_contable
                    AND    codigo_EMPRESA        = Pn_Codigo_Empresa
                    AND    codigo_moneda         = Pn_Codigo_Moneda 
                    and    Pn_Diasplazo between rango_dias_ini AND rango_dias_fin )
        loop
          Lv_Cuenta_Contable_Cre := c.cue_codigo;
        END LOOP;

        IF Ln_SucursalSocio = Pn_Codigo_Sucursal THEN
          --Oficina donde pertenece el socio
          PK_CERTIFICADO_DEPOSITO.P_PROC_CONTAB_CAPTACION_CD (96,
                                                              Pn_Codigo_act_financiera,
                                                              Pn_Codigo_Prod_Certificado,
                                                              Pn_Codigo_Moneda,
                                                              Pn_Codigo_Tipo_cli,
                                                              1, -- 1 AL OTORGAMIENTO,
                                                              Ln_SucursalSocio,
                                                              Pn_Codigo_Empresa,
                                                              Pn_Codigo_Usuario,
                                                              Ln_NumeroTrx,
                                                              Pn_Capital,
                                                              ln_proceso_contable, --codigo_proc_contable,
                                                              sysdate,
                                                              Lv_Cuenta_Contable_Cre,
                                                              Lv_CodigoError  );
          IF Lv_CodigoError IS not NULL THEN
            Pv_Error:=('Fallo Cantabilizacion: ' || Lv_CodigoError);
            return;
          END IF;
           ELSE --- SOCIO NO PERTECES A LA MISMA OFICINA
    
    
          --Oficina donde se capta el certificado
          PK_CERTIFICADO_DEPOSITO.P_PROC_CONTAB_CAPTACION_CD (1,
                                                              Pn_Codigo_act_financiera,
                                                              Pn_Codigo_Prod_Certificado,
                                                              Pn_Codigo_Moneda,
                                                              Pn_Codigo_Tipo_cli,
                                                              1, -- 1 AL OTORGAMIENTO,
                                                              Pn_Codigo_Sucursal,----Ln_SucursalSocio,
                                                              Pn_Codigo_Empresa,
                                                              Pn_Codigo_Usuario,
                                                              Ln_NumeroTrx,
                                                              Pn_Capital,
                                                              case when pv_clase_poliza='N' then
                                                               3090 else 3093 end ,
                                                              sysdate,
                                                              Lv_Cuenta_Contable_Cre,
                                                              Lv_CodigoError  );
          IF Lv_CodigoError IS not NULL THEN
            Pv_Error:=('Fallo Cantabilizacion: ' || Lv_CodigoError);
            return;
          END IF;
          
           PK_CERTIFICADO_DEPOSITO.P_PROC_CONTAB_CAPTACION_OPS (96,
                                                              Pn_Codigo_act_financiera,
                                                              Pn_Codigo_Prod_Certificado,
                                                              Pn_Codigo_Moneda,
                                                              Pn_Codigo_Tipo_cli,
                                                              1, -- 1 AL OTORGAMIENTO,
                                                              Ln_SucursalSocio,
                                                              Pn_Codigo_Empresa,
                                                              Pn_Codigo_Usuario,
                                                              Ln_NumeroTrx,
                                                              Pn_Capital,
                                                              case when pv_clase_poliza='N' then
                                                               3091 else 3094 end ,
                                                               sysdate,
                                                              Lv_Cuenta_Contable_Cre,
                                                              Lv_CodigoError  );
          IF Lv_CodigoError IS not NULL THEN
            Pv_Error:=('Fallo Cantabilizacion: ' || Lv_CodigoError);
            return;
          END IF;
      
          PK_CERTIFICADO_DEPOSITO.P_CONTAB_CD_ADMIN( PN_CODIGO_EMPRESA,-- => :PN_CODIGO_EMPRESA,
                                                     PN_CODIGO_USUARIO,-- => :PN_CODIGO_USUARIO,
                                                     case when pv_clase_poliza='N' then
                                                     3092 else 3095 end ,
                                                     pn_codigo_plazo,-- => :pn_codigo_plazo,
                                                     Ln_NumeroTrx,-- => :Pn_NumeroTrx,
                                                     pv_error-- => :pv_error
                                                    );
                                                                                        
                                                
          IF Lv_CodigoError IS not NULL THEN
            Pv_Error:=('Fallo Cantabilizacion: ' || Lv_CodigoError);
            return;
          END IF;
        END IF;
    end if; -- lv_necesita_autorizacion='N' 


    -- PROGRAMACION NUEVA CUANDO SE TRATA DE VENCIMIENTO DE INTERES ANCTIPADO
    if lv_necesita_autorizacion='N' then
        IF Pv_Forma_pago_Interes = 'IA' THEN
           --GENERA LA NOTA DE CREDITO DE INTERESES
           
           --mod. el 8/08/2018 mv.
           begin 
             SELECT codigo_transaccion, codigo_concepto 
             into ln_tran_interes, ln_concep_interes
             FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
             where codigo_producto=Pn_Codigo_Producto --ln_codigo_prod_vence_poliza
             and id_transa=15; --15=N/C PAGO INTERES
                         
           exception when others then
             Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configrado el tipo de transaccion para debito de ahorros a Plazo Fijo.. ' || sqlerrm;
             return;
           end;
           
           BEGIN
               PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                            1,--actividad_Financiera,
                                            Pn_Codigo_Tipo_cli,
                                            Pn_Codigo_Producto,--producto,
                                            Pn_Codigo_Moneda,
                                            ln_concep_interes, --codigo concepto
                                            Pn_Cuen_numero_Cuenta,
                                            Lv_Identificacion,
                                            ln_tran_interes, --codigo de transaccion
                                            Pn_Codigo_Plazo,
                                            ln_interes,
                                            0, --valor cheque
                                            'Vencimiento de Certificado de Deposito (Interes) #: '||Pn_Codigo_Plazo,
                                            Pn_Codigo_Sucursal,
                                            Pn_Codigo_Agencia,
                                            Pv_Host,
                                            Pn_Codigo_Usuario,
                                            Ln_SucursalSocio,
                                            null, --cuenta contable que mod. en transa
                                            Ln_NumeroTrx,
                                            Lv_CodigoError  );
            EXCEPTION
            WHEN OTHERS THEN
                Pv_Error:=('Fallo proceso de acreditacion de interes: ' || Lv_CodigoError);
                return;
            END;

            -- genera la transaccion de debito de la retencion en la fuente
            BEGIN
            --nuevo
               if Ln_retencion_imp_renta > 0 then        
                   if Pn_Porcentaje_Imp_Renta = 1 then
                       --mod. el 8/08/2018 mv.
                       begin --obtiene transaccion de vencimiento de intereses
                          SELECT codigo_transaccion, codigo_concepto 
                          into ln_tran_ret_int_1, ln_concep_ret_int_1
                          FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                          where codigo_producto=Pn_Codigo_Producto
                          and id_transa=16; --16=Retencion int. 1%
                                    
                       exception when others then
                          Pv_Error:='-PK_PROCESOS_AUTOMATICOS.PK_CERTIFICADO_DEPOSITO_GEN- No existe configrado el tipo de transaccion para retencio Interes 1%.. ' || sqlerrm;
                          return;
                       end;            

                       PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                1,--actividad_Financiera,
                                                Pn_Codigo_Tipo_cli,
                                                Pn_Codigo_Producto,--producto,
                                                Pn_Codigo_Moneda,
                                                ln_concep_ret_int_1, --codigo de concepto
                                                Pn_Cuen_numero_Cuenta,
                                                Lv_Identificacion,
                                                ln_tran_ret_int_1,  --codigo transaccion
                                                Pn_Codigo_Plazo,
                                                Ln_retencion_imp_renta,
                                                0, --valor cheque
                                                'Retencion Impuesto a la Renta. CD #: '||Pn_Codigo_Plazo,
                                                Pn_Codigo_Sucursal,
                                                Pn_Codigo_Agencia,
                                                Pv_Host,
                                                Pn_Codigo_Usuario,
                                                Ln_SucursalSocio,
                                                null, --cuenta contable que mod. en transa
                                                Ln_NumeroTrx,
                                                Lv_CodigoError);
                                                                                      
                   end if;

                   if Pn_Porcentaje_Imp_Renta = 2 then

                       --mod. el 8/08/2018 mv.
                       begin --obtiene transaccion de vencimiento de intereses
                          SELECT codigo_transaccion, codigo_concepto 
                          into ln_tran_ret_int_2, ln_concep_ret_int_2
                          FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                          where codigo_producto=Pn_Codigo_Producto
                          and id_transa=17; --17=Retencion int. 2%
                                    
                       exception when others then
                          Pv_Error:='-PK_PROCESOS_AUTOMATICOS.PK_CERTIFICADO_DEPOSITO_GEN- No existe configrado el tipo de transaccion para retencio Interes 1%.. ' || sqlerrm;
                          return;
                       end; 
                                                          
                       PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                1,--actividad_Financiera,
                                                Pn_Codigo_Tipo_cli,
                                                Pn_Codigo_Producto,--producto,
                                                Pn_Codigo_Moneda,
                                                ln_concep_ret_int_2, --codigo de concepto
                                                Pn_Cuen_numero_Cuenta,
                                                Lv_Identificacion,
                                                ln_tran_ret_int_2,  --codigo transaccion
                                                Pn_Codigo_Plazo,
                                                Ln_retencion_imp_renta,
                                                0, --valor cheque
                                                'Retencion Impuesto a la Renta. CD #: '||Pn_Codigo_Plazo,
                                                Pn_Codigo_Sucursal,
                                                Pn_Codigo_Agencia,
                                                Pv_Host,
                                                Pn_Codigo_Usuario,
                                                Ln_SucursalSocio,
                                                null, --cuenta contable que mod. en transa
                                                Ln_NumeroTrx,
                                                Lv_CodigoError);
                   end if;
               end if; --retencion>0
            --nuevo

            EXCEPTION
            WHEN OTHERS THEN
                Pv_Error:=('Fallo proceso de nota de debito del impuesto a la renta' || Lv_CodigoError);
                return;
            END;
            
            -- graba el registro de pago de los intereses
            BEGIN
                 SELECT NVL(MAX(RG.NRO_PAGO),0)+1
                 INTO ln_nro_pago
                 FROM CAJA_REGISTRA_PAGO_INTERES RG,CAPTA_CERTIFICADOS_DEPOSITO PL
                 WHERE PL.CODIGO_PLAZO=Pn_Codigo_Plazo
                 AND   RG.CODIGO_PLAZO(+)=PL.CODIGO_PLAZO;

                 ln_total:=ln_interes-Ln_retencion_imp_renta;

                 INSERT INTO CAJA_REGISTRA_PAGO_INTERES 
                 VALUES(ln_nro_pago,
                        1,
                        pn_codigo_plazo,
                        sysdate,
                        ln_interes,
                        Ln_retencion_imp_renta,
                        ln_total,
                        NULL,
                        NULL,
                        NULL,
                        NULL,
                        'N',
                        0,
                        pv_clase_poliza
                        );

            EXCEPTION WHEN OTHERS THEN
                Pv_Error:=('Fallo proceso de registro del pago de intereses CD #:'|| Pn_Codigo_Plazo || 'ERROR: ' ||sqlerrm);
                return;
            END;

        END IF; -- Pv_Forma_pago_Interes = 'IA'
    end if; -- lv_necesita_autorizacion='N' 

  END P_GRABAR;

  --===========================

  PROCEDURE P_GRABA_BENEFICIARIOS(Pn_Codigo_Empresa in number,
                                  Pn_Codigo_Plazo   in number,
                                  Pv_nombres        in varchar2,
                                  Pv_Cedula         in varchar2,
                                  Pv_Parentesco     in varchar2,
                                  Pn_Cod_Parentesco in number,
                                  pv_clase_poliza   in varchar2,
                                  Pv_Error          out varchar2)
  IS
  BEGIN
    INSERT INTO CAPTA_CERTDEP_OT_BENEFICIARIOS
    VALUES(Pn_codigo_empresa, 
           Pn_codigo_plazo, 
           Pv_nombres, 
           Pv_cedula, 
           Pv_parentesco, 
           Pn_Cod_Parentesco,
           pv_clase_poliza);
  exception when others then
    Pv_Error := 'Error al insertar el registro.. '||sqlerrm;
  END P_GRABA_BENEFICIARIOS;
  --===========================
  PROCEDURE P_LISTA_CERTIFICADOS( Pn_Codigo_Empresa    in number,
                                  Pn_Codigo_Socio      in number,
                                  pv_clase_poliza      in varchar2,
                                  C_LISTA_CERTIFICADOS out ref_cursor)
  IS
  BEGIN
    open c_lista_certificados for
      SELECT codigo_plazo,
      trunc(fecha_captacion) fecha_captacion,trunc(fecha_vencimiento) fecha_vencimiento,CAPITAL,
      decode(estado,'P','PENDIENTE','C','CANCELADO','A','ANULADO','T','CEDIDO','X','EXCEPCION','V','AUTORIZADO','N','NEGADO') ESTADO,
      nvl((select max(observac_excepcion) from CAPTA_EXCEPCIONES_CERTIFICADOS where codigo_plazo=a.codigo_plazo),'.') observac_excepcion,
      nvl((select max(observac_autoriza) from CAPTA_EXCEPCIONES_CERTIFICADOS where codigo_plazo=a.codigo_plazo),'.') observac_autoriza,
      nvl((select max(estado_autoriza) from CAPTA_EXCEPCIONES_CERTIFICADOS where codigo_plazo=a.codigo_plazo),'.') estado_autoriza
      FROM CAPTA_CERTIFICADOS_DEPOSITO a
      WHERE CODIGO_SOCIO=Pn_Codigo_Socio
      AND ESTADO NOT IN ('A','D')
      AND CODIGO_EMPRESA=Pn_Codigo_Empresa
      AND CLASE_POLIZA = pv_clase_poliza
      and a.codigo_plazo not in(  select d.codigo_plazo from CAPTA_TRANSFERENCIA_CERTDEP d 
                               )

      --order by codigo_plazo
      UNION ALL --POLIZAS CEDIDAS
    SELECT 
        a.codigo_plazo,
        trunc(a.fecha_captacion) AS fecha_captacion,
        trunc(a.fecha_vencimiento) AS fecha_vencimiento,
        a.CAPITAL,
        decode(a.estado, 'P', 'PENDIENTE', 'C', 'CANCELADO', 'A', 'ANULADO', 'T', 'CEDIDO', 'X', 'EXCEPCION', 'V', 'AUTORIZADO', 'N', 'NEGADO') AS ESTADO,
        nvl((SELECT max(observac_excepcion) FROM CAPTA_EXCEPCIONES_CERTIFICADOS WHERE codigo_plazo = a.codigo_plazo), '.') AS observac_excepcion,
        nvl((SELECT max(observac_autoriza) FROM CAPTA_EXCEPCIONES_CERTIFICADOS WHERE codigo_plazo = a.codigo_plazo), '.') AS observac_autoriza,
        nvl((SELECT max(estado_autoriza) FROM CAPTA_EXCEPCIONES_CERTIFICADOS WHERE codigo_plazo = a.codigo_plazo), '.') AS estado_autoriza
    FROM CAPTA_CERTIFICADOS_DEPOSITO a
    JOIN coopcrea.CAPTA_TRANSFERENCIA_CERTDEP tr ON tr.codigo_plazo = a.codigo_plazo
    and tr.numero_cesiones in (select max(f.numero_cesiones) from CAPTA_TRANSFERENCIA_CERTDEP f  
                               where f.codigo_plazo =tr.codigo_plazo)
    WHERE tr.codigo_plazo IN (SELECT tr2.codigo_plazo FROM CAPTA_TRANSFERENCIA_CERTDEP tr2 WHERE tr2.CODIGO_SOCIO = Pn_Codigo_Socio and tr2.estado = 'V')
      AND a.ESTADO in ('T','C')
      AND a.CODIGO_EMPRESA = Pn_Codigo_Empresa
      AND a.CLASE_POLIZA = pv_clase_poliza
      AND tr.estado = 'V'
	ORDER BY codigo_plazo;
  END P_LISTA_CERTIFICADOS;

   --===========================

   PROCEDURE P_BUSCA_CERTIFICADO(Pn_Codigo_Empresa    in number,
                                Pn_Codigo_Plazo      in number,
                                pv_clase_poliza      in varchar2,
                                C_BUSCA_CERTIFICADO  out ref_cursor,
                                C_BUSCA_CUENTA       out ref_cursor,
                                C_BUSCA_BENEFICIARIO out ref_cursor,
                                C_PARAMETROS         out ref_cursor,
                                C_EXCEPCIONES        out ref_cursor)
  IS
    lv_estado   VARCHAR2(1);
  BEGIN
  -- Paso 1: Obtener el valor de ESTADO
    SELECT a.ESTADO 
    INTO lv_estado
    FROM CAPTA_CERTIFICADOS_DEPOSITO a
    WHERE a.codigo_plazo = Pn_Codigo_Plazo
      AND a.CODIGO_EMPRESA = Pn_Codigo_Empresa
      AND a.CLASE_POLIZA = pv_clase_poliza;
    
    IF lv_estado = 'T' THEN
        OPEN C_BUSCA_CERTIFICADO FOR 
            select tr.codigo_plazo, 
             numero_certificado, 
             codigo_moneda, 
             tr.codigo_socio,
           tr.nombres nombres,
           tr.NUM_IDENTIFICACION identificacion,
             capital,
             diasplazo,
             tasa_interes,
             forma_pago_interes,
             tiene_retencion,
             renovacion,
             interes,
             retencion_imp_renta,
             total,
             interes_mensual,
             trunc(fecha_captacion)   as fecha_captacion,
             trunc(fecha_vencimiento) as fecha_vencimiento,
             decode(a.estado,'P','PENDIENTE','C','CANCELADO','A','ANULADO','T','CEDIDO','X','EXCEPCION','V','AUTORIZADO','N','NEGADO') estado,
             codigo_usuario_asesor, 
             porcentaje_impuesto_renta, 
             tipo_beneficiario, 
             nvl(valor_capitaliza,0) as valor_capitaliza, 
             clase_poliza,
             TIPO_POLIZA,
             poliza_renovada,
             renovacion_automatica, 
             renovacion_capital_interes             
      FROM CAPTA_CERTIFICADOS_DEPOSITO a
        JOIN coopcrea.CAPTA_TRANSFERENCIA_CERTDEP tr ON tr.codigo_plazo = a.codigo_plazo
           and tr.numero_cesiones in (select max(f.numero_cesiones) from CAPTA_TRANSFERENCIA_CERTDEP f  
                                      where f.codigo_plazo =tr.codigo_plazo)
             
        WHERE tr.codigo_plazo = pn_codigo_plazo
            and   a.codigo_empresa = pn_codigo_empresa
            and   a.clase_poliza   = pv_clase_poliza
            and tr.estado = 'V';
            
    else
        open C_BUSCA_CERTIFICADO for
          /*SELECT CODIGO_PLAZO,NUMERO_CERTIFICADO,CODIGO_MONEDA,codigo_socio,
          (select case when sing_tipopersona=1 then
          mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres else mcli_razon_social end
          from socios where codigo_empresa=a.codigo_empresa and codigo_socio=a.codigo_socio) nombres,
          (select MCLI_NUMERO_ID
          from socios where codigo_empresa=a.codigo_empresa and codigo_socio=a.codigo_socio) IDENTIFICACION,
          CAPITAL,DIASPLAZO,TASA_INTERES,FORMA_PAGO_INTERES,TIENE_RETENCION,RENOVACION,INTERES,RETENCION_IMP_RENTA,
          TOTAL,INTERES_MENSUAL,
          trunc(fecha_captacion) fecha_captacion,trunc(fecha_vencimiento) fecha_vencimiento,
          decode(estado,'P','PENDIENTE','C','CANCELADO','A','ANULADO','T','CEDIDO','X','EXCEPCION','V','AUTORIZADO','N','NEGADO') ESTADO,
          CODIGO_USUARIO_ASESOR, PORCENTAJE_IMPUESTO_RENTA, tipo_beneficiario, nvl(valor_capitaliza,0) valor_capitaliza, clase_poliza
          FROM CAPTA_CERTIFICADOS_DEPOSITO a
          WHERE CODIGO_PLAZO = Pn_Codigo_Plazo
          AND CODIGO_EMPRESA=Pn_Codigo_Empresa
          AND CLASE_POLIZA = pv_clase_poliza;*/
          select codigo_plazo, 
                 numero_certificado, 
                 codigo_moneda, 
                 codigo_socio,
               ( select case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                 else pnn.razon_social end
                 from VIMACOOP.pers_personas p
                     left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                 where p.codigo_persona = a.codigo_socio
               ) as nombres,
               ( select p.numero_identificacion
                 from VIMACOOP.pers_personas p
                     left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                     left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                 where p.codigo_persona = a.codigo_socio
               ) as identificacion,
                 
                 capital,
                 diasplazo,
                 tasa_interes,
                 forma_pago_interes,
                 tiene_retencion,
                 renovacion,
                 interes,
                 retencion_imp_renta,
                 total,
                 interes_mensual,
                 trunc(fecha_captacion)   as fecha_captacion,
                 trunc(fecha_vencimiento) as fecha_vencimiento,
                 decode(estado,'P','PENDIENTE','C','CANCELADO','A','ANULADO','T','CEDIDO','X','EXCEPCION','V','AUTORIZADO','N','NEGADO') estado,
                 codigo_usuario_asesor, 
                 porcentaje_impuesto_renta, 
                 tipo_beneficiario, 
                 nvl(valor_capitaliza,0) as valor_capitaliza, 
                 clase_poliza,
                 TIPO_POLIZA,
                 poliza_renovada,
                 renovacion_automatica, 
                 renovacion_capital_interes                 
          from capta_certificados_deposito a
          where codigo_plazo   = pn_codigo_plazo
          and   codigo_empresa = pn_codigo_empresa
          and   clase_poliza   = pv_clase_poliza  ;
              
    END IF;
    
    open C_BUSCA_CUENTA for
      SELECT codigo_producto,cuen_numero_cuenta,cuen_nombre,cuen_nombre_bene,
      (SELECT cuen_saldo_disp FROM CAPTA_CUENTAS_CERT_DEPOSITO WHERE codigo_plazo=Pn_Codigo_Plazo and codigo_empresa=1) cuen_saldo_disp
      FROM   CAPTA_CUENTAS_SOCIOS
      WHERE  codigo_moneda||codigo_producto||cuen_numero_cuenta in ( SELECT codigo_moneda||codigo_producto||cuen_numero_cuenta
                                        FROM CAPTA_CUENTAS_CERT_DEPOSITO
                                        WHERE codigo_plazo=Pn_Codigo_Plazo
                                        and codigo_empresa=Pn_Codigo_Empresa)
      AND     codigo_estado        <> 2
      AND    codigo_act_financiera = 1
      AND    codigo_tipo_cli       = 1
      AND    codigo_empresa        = Pn_Codigo_Empresa;

    open C_BUSCA_BENEFICIARIO for
      SELECT * from CAPTA_CERTDEP_OT_BENEFICIARIOS
      WHERE CODIGO_PLAZO = Pn_Codigo_Plazo
      AND CODIGO_EMPRESA=Pn_Codigo_Empresa
      AND CLASE_POLIZA = pv_clase_poliza;

   OPEN C_PARAMETROS FOR
        /*SELECT b.codigo_capta_vista,a.descripcion,
             (select c.tasa from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= cd.capital AND c.rango_final >= cd.capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (cd.diasplazo >= c.dias_int_ini AND cd.diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = S.SING_TIPOPERSONA
             AND C.CLASE_POLIZA = pv_clase_poliza) tasa,
             (select c.periodicidad from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= cd.capital AND c.rango_final >= cd.capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (cd.diasplazo >= c.dias_int_ini AND cd.diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = S.SING_TIPOPERSONA
             AND C.CLASE_POLIZA = pv_clase_poliza) periodicidad 
       FROM   
        CONF_TIPOS_RUBROS_CAPTACIONES a, 
        CONF_TIPOS_PRODUCTOS_CAPTA b, 
        CAPTA_CERTIFICADOS_DEPOSITO cd,
        SOCIOS S
       WHERE  CD.CODIGO_PLAZO=Pn_Codigo_Plazo
       AND CD.CLASE_POLIZA = pv_clase_poliza
       AND S.CODIGO_SOCIO = CD.CODIGO_SOCIO
       AND b.codigo_capta_vista = a.codigo_capta_vista
       AND    b.codigo_act_financiera = a.codigo_act_financiera
       AND    b.codigo_empresa = a.codigo_empresa
       AND    b.codigo_act_financiera= cd.codigo_act_financiera--Pn_Codigo_act_financiera
       AND    b.codigo_tipo_cli = cd.codigo_tipo_cli--Pn_Codigo_Tipo_cli
       AND    b.codigo_producto = cd.codigo_producto--Pn_Codigo_Prod_Certificado
       AND    b.codigo_moneda = cd.codigo_moneda--Pn_Codigo_moneda
       AND    b.codigo_empresa= cd.codigo_empresa--Pn_Codigo_Empresa
       ORDER BY 1;*/
        SELECT b.codigo_capta_vista, a.descripcion,
             (select c.tasa from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= cd.capital AND c.rango_final >= cd.capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (cd.diasplazo >= c.dias_int_ini AND cd.diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = p.codigo_tipo_persona
             AND C.CLASE_POLIZA = pv_clase_poliza) tasa,
             (select c.periodicidad from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= cd.capital AND c.rango_final >= cd.capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (cd.diasplazo >= c.dias_int_ini AND cd.diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = p.codigo_tipo_persona
             AND C.CLASE_POLIZA = pv_clase_poliza) periodicidad 
        FROM CONF_TIPOS_RUBROS_CAPTACIONES a
             INNER JOIN CONF_TIPOS_PRODUCTOS_CAPTA b ON b.codigo_capta_vista = a.codigo_capta_vista
                        AND  b.codigo_act_financiera = a.codigo_act_financiera
                        AND  b.codigo_empresa = a.codigo_empresa
             INNER JOIN CAPTA_CERTIFICADOS_DEPOSITO cd ON cd.codigo_act_financiera = b.codigo_act_financiera--Pn_Codigo_act_financiera
                        AND cd.codigo_tipo_cli = b.codigo_tipo_cli--Pn_Codigo_Tipo_cli
                        AND cd.codigo_producto = b.codigo_producto--Pn_Codigo_Prod_Certificado
                        AND cd.codigo_moneda   = b.codigo_moneda --Pn_Codigo_moneda
                        AND cd.codigo_empresa  = b.codigo_empresa--Pn_Codigo_Empresa
              INNER JOIN VIMACOOP.pers_personas p on p.codigo_persona = CD.CODIGO_SOCIO
              left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = P.CODIGO_PERSONA
              LEFT  JOIN VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona= P.CODIGO_PERSONA
        WHERE  CD.CODIGO_PLAZO = Pn_Codigo_Plazo
        AND    CD.CLASE_POLIZA = pv_clase_poliza
        ORDER BY 1;       
   
   OPEN C_EXCEPCIONES FOR     
   SELECT *
   FROM CAPTA_EXCEPCIONES_CERTIFICADOS
   WHERE CODIGO_PLAZO=Pn_Codigo_Plazo
   AND CLASE_POLIZA = pv_clase_poliza;

  END P_BUSCA_CERTIFICADO;
 
  --===========================

  PROCEDURE P_CESION_CERTIFICADO( Pn_Codigo_Empresa     in number,
                                  Pn_codigo_Sucursal    in number,
                                  Pn_Codigo_Agencia     in number,
                                  Pn_Codigo_Plazo       in number,
                                  Pv_TipoComprador      in varchar2,
                                  Pn_Codigo_socio       in number,
                                  Pv_nombres            in varchar2,
                                  Pv_identificacion     in varchar2,
                                  Pn_cuen_numero_cuenta in number,
                                  Pn_Codigo_Usuario     in number,
                                  Pv_Direccion          in varchar2,
                                  Pv_Telefono           in varchar2,
                                  Pd_FechaVenta         in date,
                                  Pv_Error              out varchar2)
  IS
    ln_estado number:=0;
    ln_nuevo_valor_ret number:=0;
    ln_dias_plazo_r number:=0;
    ln_garantia     number:=0;
    lv_estado_cred     varchar2(2):=null;
    LN_EXISTE number:=0;
  BEGIN
    for nc in(select numero_credito
              from cred_garantias_polizas g
              where g.codigo_plazo =  Pn_Codigo_Plazo
              and nvl(g.num_formaliza,0) > 0)
    loop
      select estado_cred 
      into lv_estado_cred
      from cred_creditos
      where numero_credito = nc.numero_credito;
      
      if lv_estado_cred not in('C','E') then
        pv_error:=('No se puede continuar con la Cesion de poliza ya que la misma  es garantia del credito: ' || nc.numero_credito);
        return;
      end if;
    end loop;  
    
        
    /*select count(*) into  ln_garantia
    from cred_garantias_polizas g
    where g.codigo_plazo =  Pn_Codigo_Plazo
    and nvl(g.num_formaliza,0) > 0 ;
    
    if ln_garantia > 0 then
      pv_error:=('No se puede continuar con la Cesion de poliza ya que la misma  es garantia de credito... ');
      return;
    end if;*/
    
    SELECT COUNT(*) INTO LN_EXISTE FROM CAPTA_TRANSFERENCIA_CERTDEP
    WHERE CODIGO_PLAZO = Pn_Codigo_Plazo;
    
    IF (LN_EXISTE +1) > 2 THEN 
        pv_error:=('No se puede realizar mas de dos Cesiones... ' );
        return;
    END IF;

    
                
    begin
      select codigo_socio into ln_estado
      from CAPTA_TRANSFERENCIA_CERTDEP
      where codigo_plazo   = Pn_Codigo_Plazo
      and   codigo_empresa = Pn_Codigo_Empresa
      and estado = 'V';
    exception when no_data_found then
      ln_estado := 0;
    end;
    
    ----mod 01/01/2022 aplica a 180 dias 
    begin
    select par_valor into ln_dias_plazo_r  from con_parametros 
    where par_modulo='PLZO_F' and par_codigo ='PLZO_3' and per_codigo = TO_CHAR(SYSDATE,'YYYY');
     exception when others then 
      pv_error:=('No existe parametrizado dias que se aplica retencion...');
      return;
    end; 
    
    if ln_estado = 0 then
      IF Pv_TipoComprador = 'S' THEN 
        BEGIN
          insert into CAPTA_TRANSFERENCIA_CERTDEP values(Pn_Codigo_Plazo,
                                                          Pv_TipoComprador,
                                                          Pn_Codigo_socio,
                                                          Pv_nombres,
                                                          Pv_identificacion,
                                                          Pd_FechaVenta,
                                                          Pn_cuen_numero_cuenta,
                                                          Pn_Codigo_Empresa,
                                                          Pn_codigo_Sucursal,
                                                          Pn_Codigo_Agencia,
                                                          Pn_Codigo_Usuario,
                                                          SYSDATE,
                                                          Pv_Direccion,
                                                          Pv_Telefono,
                                                          'V', 
                                                          nvl((select max(e.numero_cesiones) from CAPTA_TRANSFERENCIA_CERTDEP e
                                                          where e.codigo_plazo = Pn_Codigo_Plazo),
                                                          0 ) +1 
                                                          );
        EXCEPTION WHEN OTHERS THEN
          Pv_Error:='Error al insertar el registro.. '||sqlerrm;
        END;

        -- actualiza la cuenta del acredita =1 si es socio

        begin
            update CAPTA_CUENTAS_CERT_DEPOSITO
            set cuen_numero_cuenta = Pn_cuen_numero_cuenta
            where codigo_plazo   = Pn_Codigo_Plazo
            and   acredita       = 1
            and   codigo_empresa = Pn_Codigo_Empresa;
        exception when others then
          Pv_Error:=('No se pudo actualizar las cuentas');
          return;
        end;
      END IF;

      IF Pv_TipoComprador = 'N' THEN
        begin
          insert into CAPTA_TRANSFERENCIA_CERTDEP values(Pn_Codigo_Plazo,
                                                          Pv_TipoComprador,
                                                          NULL,
                                                          Pv_nombres,
                                                          Pv_identificacion,
                                                          Pd_FechaVenta,
                                                          NULL,
                                                          Pn_Codigo_Empresa,
                                                          Pn_codigo_Sucursal,
                                                          Pn_Codigo_Agencia,
                                                          Pn_Codigo_Usuario,
                                                          SYSDATE,
                                                          Pv_Direccion,
                                                          Pv_Telefono,
                                                          'V', 
                                                          nvl((select max(e.numero_cesiones) from CAPTA_TRANSFERENCIA_CERTDEP e
                                                          where e.codigo_plazo = Pn_Codigo_Plazo),
                                                          0 ) +1 
                                                          );
        EXCEPTION WHEN OTHERS THEN
          Pv_Error:='Error al insertar el registro.. '||sqlerrm;
        END;

        -- actualiza el acredita=0 si no es socio
        begin
            update CAPTA_CUENTAS_CERT_DEPOSITO
            set acredita = 0
            where codigo_plazo   = Pn_Codigo_Plazo
            and   acredita       = 1
            and   codigo_empresa = Pn_codigo_empresa;
        exception when others then
          pv_error:=('No se pudo actualizar las cuentas');
          return;
        end;
      END IF;
    ELSE
      IF Pv_TipoComprador = 'S' THEN
        UPDATE coopcrea.capta_transferencia_certdep
            SET estado = 'T'
            WHERE codigo_plazo = pn_codigo_plazo
            AND codigo_empresa = pn_codigo_empresa
            AND estado = 'V';
            
        update CAPTA_CUENTAS_CERT_DEPOSITO
            set cuen_numero_cuenta = Pn_cuen_numero_cuenta
            where codigo_plazo   = Pn_Codigo_Plazo
            and   acredita       = 1
            and   codigo_empresa = Pn_Codigo_Empresa;

        -- Insertamos la nueva transferencia con estado 'V'
        INSERT INTO coopcrea.capta_transferencia_certdep (
            CODIGO_PLAZO, ES_SOCIO, CODIGO_SOCIO, NOMBRES, NUM_IDENTIFICACION,
            FECHA_VENTA, CUENTA_A_ACREDITAR, CODIGO_EMPRESA, CODIGO_SUCURSAL,
            CODIGO_AGENCIA, CODIGO_USUARIO, FECHA_SISTEMA, ESTADO, NUMERO_CESIONES
        )
        VALUES (
            pn_codigo_plazo, pv_tipocomprador, pn_codigo_socio, pv_nombres, pv_identificacion,
            pd_fechaventa, pn_cuen_numero_cuenta, pn_codigo_empresa, pn_codigo_sucursal,
            pn_codigo_agencia, pn_codigo_usuario, SYSDATE, 'V',
            nvl((select max(e.numero_cesiones) from CAPTA_TRANSFERENCIA_CERTDEP e
                                                          where e.codigo_plazo = Pn_Codigo_Plazo),
                                                          0 ) +1 
        );
      END IF;

      IF Pv_TipoComprador = 'N' THEN
        update CAPTA_TRANSFERENCIA_CERTDEP
        set ES_SOCIO            = Pv_TipoComprador,
            codigo_socio        = null,
            NOMBRES             = Pv_nombres,
            NUM_IDENTIFICACION  = Pv_identificacion,
            FECHA_VENTA         = Pd_FechaVenta,
            CUENTA_A_ACREDITAR  = NULL,
            CODIGO_EMPRESA      = Pn_Codigo_Empresa,
            CODIGO_SUCURSAL     = Pn_codigo_Sucursal,
            CODIGO_AGENCIA      = Pn_Codigo_Agencia,
            CODIGO_USUARIO      = Pn_Codigo_Usuario,
            FECHA_SISTEMA       = SYSDATE
         where codigo_plazo   = Pn_Codigo_Plazo
         and   codigo_empresa = Pn_codigo_empresa;
      END IF;
    END IF;
----

           /*FOR C IN (select d.*, nvl(s.es_financiera,'N')es_financiera
                    from capta_certificados_deposito d,socios s
                    where d.codigo_socio = s.codigo_socio
                    and d.codigo_plazo=pn_codigo_plazo*/
           FOR C IN ( select d.*, 
                             case when pnn.tipo_sociedad = 4 then 'S' else 'N' end es_financiera
                      from capta_certificados_deposito d
                           inner join VIMACOOP.Pers_Personas p on p.codigo_persona = d.codigo_socio
                           left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                           left  join VIMACOOP.Pers_Personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                      where d.codigo_plazo = pn_codigo_plazo                
                     ) 
          LOOP
            if c.tiene_retencion = 'N' and c.diasplazo >= ln_dias_plazo_r and c.forma_pago_interes = 'ME'  then
               if c.es_financiera = 'S' then
                 c.porcentaje_impuesto_renta := 1;
                else  
                 c.porcentaje_impuesto_renta := 2;
                 end if;
                c.tiene_retencion := 'S';
              end if;
                
               ln_nuevo_valor_ret:=round(c.interes*(c.porcentaje_impuesto_renta/100),2);
               
               begin
                   UPDATE CAPTA_CERTIFICADOS_DEPOSITO
                   SET estado = 'T',
                   total=(capital + interes )-ln_nuevo_valor_ret,
                   retencion_imp_renta=ln_nuevo_valor_ret, 
                   porcentaje_impuesto_renta = c.porcentaje_impuesto_renta,
                   tiene_retencion = c.tiene_retencion
                   WHERE CODIGO_PLAZO = pn_codigo_plazo
                   AND CODIGO_EMPRESA = pn_codigo_empresa;
               exception when others then 
                   pv_error:='--PK_CERTIFICADO_DEPOSITO_GEN.P_CESION_CERTIFICADO-- Error al guardar la Cesion.. ' || sqlerrm;
                   return;       
               end;
             
              UPDATE CAPTA_TABLA_PLAZOFIJO T 
              SET T.VALOR_RETIMPRET = T.VALOR_INTERES *
                        NVL(ROUND((SELECT PORCENTAJE_IMPUESTO_RENTA /100
                        FROM CAPTA_CERTIFICADOS_DEPOSITO D
                        WHERE D.CODIGO_PLAZO = T.CODIGO_PLAZO),2),0),
                                            
              T.TOTAL = T.VALOR_INTERES - (T.VALOR_INTERES * NVL(ROUND((SELECT PORCENTAJE_IMPUESTO_RENTA /100
                        FROM CAPTA_CERTIFICADOS_DEPOSITO D
                        WHERE D.CODIGO_PLAZO = T.CODIGO_PLAZO),2),0) 
                        )                 
                                           
              WHERE CODIGO_PLAZO = pn_codigo_plazo
              AND (CODIGO_PLAZO,T.ORDEN_CUOTA) NOT IN(
              SELECT P.CODIGO_PLAZO,NRO_PAGO FROM CAJA_REGISTRA_PAGO_INTERES P
              WHERE P.CODIGO_PLAZO = T.CODIGO_PLAZO );

           
          END LOOP; 
      
  END P_CESION_CERTIFICADO;
  
  PROCEDURE P_BUSCA_CESION_CERTIFICADO( Pn_Codigo_Empresa       in number,
                                        Pn_Codigo_Plazo         in number,
                                        C_BUSCA_CTA_CESION_CERT out ref_cursor,
                                        C_BUSCA_CESION_CERT     out ref_cursor)
  IS
  BEGIN
    OPEN C_BUSCA_CESION_CERT FOR
      select ES_SOCIO TIPO_COMPRADOR,CODIGO_SOCIO,NOMBRES,NUM_IDENTIFICACION,FECHA_VENTA,DIRECCION,TELEFONO
      from CAPTA_TRANSFERENCIA_CERTDEP TR
      WHERE CODIGO_PLAZO=Pn_Codigo_Plazo
      AND CODIGO_EMPRESA=Pn_Codigo_Empresa
     and  numero_cesiones in (select max(f.numero_cesiones) from CAPTA_TRANSFERENCIA_CERTDEP f  
                               where f.codigo_plazo =tr.codigo_plazo)
                               ;

    open C_BUSCA_CTA_CESION_CERT for
      SELECT codigo_producto,cuen_numero_cuenta,cuen_nombre,cuen_nombre_bene,cuen_saldo_disp
      FROM   CAPTA_CUENTAS_SOCIOS
      WHERE  cuen_numero_cuenta in (SELECT cuenta_a_acreditar
                                    FROM CAPTA_TRANSFERENCIA_CERTDEP TR
                                    WHERE codigo_plazo=Pn_Codigo_Plazo
                                    and codigo_empresa=Pn_Codigo_Empresa
                                     and tr.numero_cesiones in (select max(f.numero_cesiones) from CAPTA_TRANSFERENCIA_CERTDEP f  
                                     where f.codigo_plazo =tr.codigo_plazo)
                                )
      AND    codigo_producto       = 1
      AND    codigo_empresa        = 1
      AND    codigo_estado         = 1
      AND    codigo_act_financiera = 1
      AND    codigo_tipo_cli       = 1
      AND    codigo_empresa        = Pn_Codigo_Empresa;

  END P_BUSCA_CESION_CERTIFICADO;


  PROCEDURE P_PORCENTAJE_IMP_RENTA( Pn_Codigo_Empresa       in number,
                                    pv_clase_poliza          in varchar2,
                                    C_PORCENTAJE_IMP_RENTA  out ref_cursor)
  IS
  BEGIN
    OPEN C_PORCENTAJE_IMP_RENTA FOR
      select porcentaje,descripcion 
      from conf_impuesto_renta
      where clase_poliza = pv_clase_poliza
      order by codigo;
  END P_PORCENTAJE_IMP_RENTA;

-------- procedimiento que devuelve la tasa de interes, cuando se tiene permiso de cambio-----

PROCEDURE P_CARGA_PARAM_CAMBIA_TASA_INT(  Pn_Codigo_moneda           in number,
                                          Pn_Codigo_act_financiera   in number,
                                          Pn_Codigo_Empresa          in number,
                                          Pn_Codigo_Prod_Certificado in number,
                                          Pn_Codigo_Tipo_cli         in number,
                                          Pn_Codigo_Usuario          in number,
                                          Pn_Capital                 in number,
                                          Pn_Diasplazo               in number,
                                          Pv_Forma_pago_Interes      in varchar2,
                                          Pn_Porcentaje_Imp_Renta    in number,
                                          Pv_Tasa_Interes            in  number,
                                          Pn_Codigo_socio            in  number,
                                          pv_clase_poliza            in varchar2,
                                          Pv_Tiene_Retencion         out varchar2,
                                          Pn_Interes                 out number,
                                          Pn_Interes_Mensual         out number,
                                          Pn_ret_impuestos           out number,
                                          Pn_total                   out number,
                                          Pd_fecha_Vencimiento       out date,
                                          pn_cert_aportacion         out number)
  IS
    ln_base_calculo      number:=0;
    Ln_aplica_retencion varchar2(2):=null;
    ln_tasa_capitaliza  number:=0;
    ln_Cert_Aportacion  number:=0;
    ln_tipo_persona number:=0;
    ln_dias_plazo_r number:=0;
    ln_existe       number:=0;
  BEGIN
      ----mod 01/01/2022 aplica a 180 dias 
    begin
    select par_valor into ln_dias_plazo_r  from con_parametros 
    where par_modulo='PLZO_F' and par_codigo ='PLZO_3' and per_codigo = TO_CHAR(SYSDATE,'YYYY');
     exception when others then 
      --pv_error:=('No existe parametrizado dias que se aplica retencion...');
      return;
    end; 
  
     --si es MENOR o igual a 360 dias O forma de pago de interes es mensual debe tener retencion

    IF Pv_Forma_pago_Interes IN('ME','VC') and Pn_Diasplazo < ln_dias_plazo_r THEN
      Pv_Tiene_Retencion := 'S';
      BEGIN      
          /*select 'N' INTO Pv_Tiene_Retencion
          From socios s
          where codigo_socio = Pn_Codigo_socio
          and tiene_finalidad_lucro='N'
          and sing_tipopersona=2
          and codigo_empresa = Pn_Codigo_Empresa;*/
          SELECT 'N' 
          INTO Pv_Tiene_Retencion
          FROM VIMACOOP.pers_personas p
              left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
          WHERE p.codigo_persona    = Pn_Codigo_socio
          AND p.codigo_tipo_persona = 2
          AND pnn.finalidad_lucro   = 0;      
      EXCEPTION WHEN NO_DATA_FOUND THEN
        Pv_Tiene_Retencion := 'S';
      END;  
    ELSE 
      IF Pv_Forma_pago_Interes IN('ME','VC') AND  Pn_Diasplazo >= ln_dias_plazo_r THEN
        ---OBTIENE EXLCUION DE RETENCION-----
        Ln_aplica_retencion := F_OBT_EXCLUSION_RETENCION(Pn_Codigo_socio,Pn_Codigo_Empresa); 
        IF Ln_aplica_retencion = 'S' THEN--SI APLICA RETENCION--
          Pv_Tiene_Retencion := 'S';
        ELSE 
          Pv_Tiene_Retencion := 'N';
        END IF;
      END IF;
    END IF;
    
    --mod el 8 de agosto del 2018 por mv.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      return;
    end;  
    if ln_base_calculo<360 then 
       return;
    end if;


          
    -- % tasa capitaliza para certificados de aportacion
     begin
      select max(par_valor)
      into ln_tasa_capitaliza
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_2'; 
    exception when others then 
      ln_tasa_capitaliza:=0;
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado el % para capitalizaci?n..' || sqlerrm;
      return;
    end; 
  
--por pedido de Maria Eugenia. 7/10/2021
      begin 
          select count(*)
          into ln_existe
          from socios_excluye_capitaliza
          where trunc(sysdate)<=trunc(fecha_vigencia)
          and codigo_socio=Pn_Codigo_socio;
      exception when others then
          ln_existe:=0;                  
      end;
      
      if ln_existe>0 then 
         ln_tasa_capitaliza:=0;
      end if;
    --- para obtener el valor de Certificados de Aportacion
    if pv_clase_poliza = 'N' then--==N POLIZA NORMAL
      begin
        select round(nvl((Pn_Capital*(ln_tasa_capitaliza/100/ln_base_calculo)*Pn_Diasplazo),0),2)
        into ln_Cert_Aportacion
        from dual; 
      exception when others then 
        ln_Cert_Aportacion:=0;
        return;
      end;     
    else--==D POLIZA DESMATERIALIZADA
      ln_Cert_Aportacion:=0;
    end if;
    
      /*select sing_tipopersona
      into ln_tipo_persona
      From socios s
      where codigo_socio = Pn_Codigo_socio
      and codigo_empresa = Pn_Codigo_Empresa; */   
      SELECT p.codigo_tipo_persona as sing_tipopersona
      INTO ln_tipo_persona
      FROM VIMACOOP.pers_personas p
         left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
      WHERE p.codigo_persona = pn_codigo_socio;
      
      if ln_tipo_persona=2 then
          ln_Cert_Aportacion:=0;
      end if;
      
      --por pedido de Maria Eugenia. 7/10/2021
      --por pedido de Maria Eugenia. 7/10/2021
      begin 
          select count(*)
          into ln_existe
          from socios_excluye_capitaliza
          where trunc(sysdate)<=trunc(fecha_vigencia)
          and codigo_socio=Pn_Codigo_socio;
      exception when others then
          ln_existe:=0;                  
      end;
      
      if ln_existe>0 then 
         ln_Cert_Aportacion:=0;
      end if;
      --
    --varios calculos del certificado de deposito

    --CUANDO ES MAS o igual a 360 dias NO SE REALIZA LA RETENCION DEL 2% DEL IMP RENTA
    if pv_clase_poliza = 'N' then--==N = POLIZA NORMAL
      IF Pv_Tiene_Retencion='N' THEN
        Pn_Interes := ROUND((Pn_Capital*(Pv_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
        Pv_Tiene_Retencion := 'N';
        Pn_ret_impuestos := 0;
        Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0) - ln_Cert_Aportacion,2);
      ELSE
        Pv_Tiene_Retencion := 'S';
        Pn_Interes := ROUND((Pn_Capital*(Pv_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
        Pn_ret_impuestos := ROUND(NVL(Pn_Interes,0) * NVL(Pn_Porcentaje_Imp_Renta,0) / 100,2);
        Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0) - NVL(Pn_ret_impuestos,0)- ln_Cert_Aportacion,2);
      END IF;

      IF Pv_Forma_pago_Interes = 'ME' THEN
         Pn_Interes_Mensual:=ROUND((NVL(Pn_Interes,0)-NVL(Pn_ret_impuestos,0))/(NVL(Pn_Diasplazo,0)/30),2);
      ELSE
         Pn_Interes_Mensual := 0;
      END IF;
    else--== D POLIZA DESMATERIALIZADA
      Pn_Interes := ROUND((Pn_Capital*(Pv_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pv_Tiene_Retencion := 'N';
      Pn_ret_impuestos := 0;
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0) - ln_Cert_Aportacion,2);
      
      IF Pv_Forma_pago_Interes = 'ME' THEN
         Pn_Interes_Mensual:=ROUND((NVL(Pn_Interes,0)-NVL(Pn_ret_impuestos,0))/(NVL(Pn_Diasplazo,0)/30),2);
      ELSE
         Pn_Interes_Mensual := 0;
      END IF;
    end if;

    Pd_fecha_Vencimiento := Pn_Diasplazo + trunc(sysdate);
    pn_cert_aportacion := nvl(ln_Cert_Aportacion,0);
  END P_CARGA_PARAM_CAMBIA_TASA_INT;

  --===============================================
  --===============================================

PROCEDURE P_TABLA_PAGOS_INTERES ( Pn_Codigo_Empresa        in number,
                                  Pn_Codigo_Usuario        in number,
                                  Pn_Codigo_Plazo          in number,
                                  pv_clase_poliza          in varchar2,
                                  Pv_error                 out varchar2)
  IS                                  
    Ld_fecha_nueva     date:=null;
    Ld_fecha_inicial   date:=null;
    Ld_fecha_vence     date:=null;
    Ln_dias            number(10,2):=0;
    Lv_dia             varchar2(2):=null; 
    Ld_fecha_ultima    date:=null;
    Lv_ultimo_dia      varchar2(2):=null;
    Lv_cadena          varchar2(20):=null;
    Ln_meses           number(10,2):=0;
    ld_anterior        date:=null;
    ln_diascal         number(16,2):=0;
    Ln_Total           number(16,2):=0;
    Ln_Interes         number(16,2):=0;
    Ln_Orden_Cuota     number(16,2):=0;
    Lv_Estado          varchar2(1):=null;

    Lv_Codigo_Periodicidad   varchar2(2):=null;
    Ln_DiasPlazo             number(16,2):=0;
    Ln_valor_Interes_Total   number(16,2):=0;
    Ln_Dias_Primer_pago      number(16,2):=0;
    Ln_Tasa_Interes          number(16,2):=0;
    Ln_Numero_Cuotas         number:=0;
    Ld_FecFinalPlzfjo        date:=null;
    Ln_cuotasCalculadas      number(16,2):=0;
    Ln_capital               number(16,2):=0;
    Ln_retencion_imp_renta   number(16,2):=0;
    Ln_Interes_Mensual       number(16,2):=0;
    Lv_Tiene_Retencion       varchar2(2):=null;
    Ln_Porcentaje_Imp_Renta  number:=0;
    ln_base_calculo          number:=0;
    ln_total_interes_calc    number:=0;
    ln_tot_ret_calc          number:=0;
    ln_dif_int               number:=0;
    ln_dif_rf                number:=0;
    ln_total_imp_renta       number:=0;
  BEGIN

    begin
      select a.Forma_Pago_Interes,a.Diasplazo,a.Interes,0,a.Tasa_Interes,A.Fecha_Captacion,a.Fecha_Vencimiento,
             a.Capital,a.Tiene_Retencion,a.Porcentaje_Impuesto_Renta,a.base_calculo,retencion_imp_renta
      into Lv_Codigo_Periodicidad,Ln_DiasPlazo,Ln_valor_Interes_Total,
          Ln_Dias_Primer_pago,Ln_Tasa_Interes,Ld_fecha_inicial,Ld_FecFinalPlzfjo,Ln_capital,
          Lv_Tiene_Retencion,Ln_Porcentaje_Imp_Renta,ln_base_calculo,ln_total_imp_renta
      from Capta_Certificados_Deposito a
      where codigo_plazo=Pn_Codigo_Plazo
      and clase_poliza = pv_clase_poliza;
    exception when no_data_found then
      return;
    end;
    
    begin
      SELECT dias INTO Ln_Dias
      FROM   CRED_PERIODICIDAD
      WHERE  codigo = Lv_Codigo_Periodicidad
      AND    codigo_empresa = Pn_Codigo_Empresa;
    exception when no_data_found then
      Ln_dias:=0;
    end;  

    if Lv_Codigo_Periodicidad='ME' then
      --sumo los primeros 30 dias a la fecha de captacion del cert. deposito al primer pago del interes
      Ld_fecha_inicial:=Ld_fecha_inicial+30;

      Ln_cuotasCalculadas:=Ln_DiasPlazo/Ln_dias;
      Ln_Numero_Cuotas:=trunc(Ln_DiasPlazo/Ln_dias);
      if Ln_cuotasCalculadas<>Ln_Numero_Cuotas then
        Ln_Numero_Cuotas:=Ln_Numero_Cuotas+1;
      end if;  
    end if;

    if Lv_Codigo_Periodicidad='VC' then
      Ln_Numero_Cuotas:=1;
    end if;
      
    FOR i IN 1..Ln_Numero_Cuotas LOOP
      Ln_Orden_Cuota := i;
      Lv_Estado:='P';
      Ln_meses := Ln_dias / 30;

      IF Ln_meses >= 1 THEN 
          IF i = 1 THEN
              Ld_fecha_vence := Ld_fecha_inicial + Ln_Dias_Primer_pago;
              Ld_fecha_nueva := Ld_fecha_vence;
              Lv_dia := to_char(Ld_fecha_nueva,'DD');
          ELSE
      
              SELECT Ld_fecha_nueva+30 INTO Ld_fecha_nueva FROM dual;
              Ld_fecha_ultima:=Ld_fecha_nueva;
              ---SELECT LAST_DAY(Ld_fecha_nueva) INTO Ld_fecha_ultima FROM dual;
              Lv_ultimo_dia := to_char(Ld_fecha_ultima,'DD');
               ---
              Lv_cadena := Lv_ultimo_dia||'-'||to_char(Ld_fecha_ultima,'MM-YYYY');
              Ld_fecha_vence := to_date(Lv_cadena,'DD-MM-YYYY');
               
          END IF;  
       ELSE
          IF i= 1 THEN
              Ld_fecha_vence := Ld_fecha_inicial + Ln_Dias_Primer_pago;
              Ld_fecha_nueva := Ld_fecha_vence;
          ELSE
              Ld_fecha_vence := Ld_fecha_nueva + Ln_dias;
              Ld_fecha_nueva := Ld_fecha_vence;  
          END IF;  
       END IF; 
       
      --calculo los valores
      IF i= 1 THEN
        if Lv_Codigo_Periodicidad = 'VC' then
            ln_diascal:=Ln_DiasPlazo;
        else
          ln_diascal:=30;
        end if;  
      else
        if i=Ln_Numero_Cuotas then
          Ld_fecha_vence:=Ld_FecFinalPlzfjo;
        end if;  
        ln_diascal:=trunc(Ld_fecha_vence)-Ld_anterior;
      end if;
      
      Ln_Interes := 0;
      Ln_retencion_imp_renta := 0;
      Ln_total := 0;
      
      --==N = POLIZA NORMAL
      --==D = POLIZA DESMATERIALIZADA
      if pv_clase_poliza = 'N' then
        IF Lv_Tiene_Retencion='N' THEN
          Ln_Interes := ROUND((Ln_Capital*(Ln_Tasa_Interes/100) * ln_diascal)/ln_base_calculo,2);
          Ln_retencion_imp_renta := 0;
          Ln_total := ROUND(NVL(Ln_Interes,0),2);
        ELSE
          Ln_Interes := ROUND((Ln_Capital*(Ln_Tasa_Interes/100) * ln_diascal)/ln_base_calculo,2);
          Ln_retencion_imp_renta := ROUND(NVL(Ln_Interes,0) * NVL(Ln_Porcentaje_Imp_Renta,0) / 100,2);
          Ln_total := round(NVL(Ln_Interes,0) - NVL(Ln_retencion_imp_renta,0),2);
        END IF;
      else
        Ln_Interes := ROUND((Ln_Capital*(Ln_Tasa_Interes/100) * ln_diascal)/ln_base_calculo,2);
         Ln_retencion_imp_renta := 0;
         Ln_total := ROUND(NVL(Ln_Interes,0),2);
      end if;
      --==
      
      IF Lv_Codigo_Periodicidad = 'ME' THEN
         Ln_Interes_Mensual:=ROUND(NVL(Ln_Interes,0),2);
      ELSE
         Ln_Interes_Mensual := Ln_valor_Interes_Total;
         Ld_fecha_vence:=Ld_FecFinalPlzfjo;
      END IF;
           
      ld_anterior := trunc(Ld_fecha_vence);    

      begin
        if Ln_Numero_Cuotas=Ln_Orden_Cuota then 
           select sum(valor_interes), sum(valor_retimpret)
           into ln_total_interes_calc, ln_tot_ret_calc
           from CAPTA_TABLA_PLAZOFIJO
           where codigo_plazo=Pn_Codigo_Plazo
           and clase_poliza = pv_clase_poliza;
           
           --cuadra datos en la ultima cuota.
           if ln_total_interes_calc<>Ln_valor_Interes_Total then 
              ln_dif_int:=round(Ln_valor_Interes_Total,2)-round(ln_total_interes_calc,2);
              ln_dif_rf:=ln_total_imp_renta-ln_tot_ret_calc;
              Ln_retencion_imp_renta:=ln_dif_rf;
              Ln_Interes_Mensual:=ln_dif_int;
              Ln_total := round(NVL(Ln_Interes_Mensual,0) - NVL(Ln_retencion_imp_renta,0),2);
           end if;
        end if;
        insert into CAPTA_TABLA_PLAZOFIJO
        values (Pn_codigo_plazo, 
                Ln_Orden_Cuota, 
                trunc(Ld_fecha_vence), 
                Ln_Interes_Mensual, 
                Ln_retencion_imp_renta, 
                Ln_total, 
                Pn_codigo_empresa, 
                Pn_codigo_usuario,
                pv_clase_poliza);
      exception when others then
        pv_error := sqlerrm;
      end;        
    END LOOP;
    --COMMIT;
    
  END P_TABLA_PAGOS_INTERES;

  --=======================================================
  --=======================================================

  PROCEDURE P_TABLA_PAGOS_INTERES_TEMP (Pn_Codigo_Empresa        in number,
                                        Pn_Codigo_Usuario        in number,
                                        Pv_Codigo_Periodicidad   in varchar2,
                                        Pn_DiasPlazo             in number,
                                        Pn_valor_Interes_Total   in number,
                                        Pn_Dias_Primer_pago      in number,
                                        Pn_Tasa_Interes          in number,
                                        Pd_fecha_inicial         in date,
                                        Pd_FecFinalPlzfjo        in date,
                                        Pn_capital               in number,
                                        Pv_Tiene_Retencion       in varchar2,
                                        Pn_Porcentaje_Imp_Renta  in number,
                                        pv_clase_poliza          in varchar2,--==N = POLIZA NORMAL, D = POLIZA DESMATERIALZIADA
                                        C_TABLA                  out ref_cursor,
                                        Pv_error                 out varchar2)
  IS                                  
    Ld_fecha_nueva     date:=null;
    Ld_fecha_vence     date:=null;
    Ln_dias            number(10,2):=0;
    Lv_dia             varchar2(2):=null; 
    Ld_fecha_ultima    date:=null;
    Lv_ultimo_dia      varchar2(2):=null;
    Lv_cadena          varchar2(20):=null;
    Ln_meses           number(10,2):=0;
    ld_anterior        date:=null;
    ln_diascal         number(16,2):=0;
    Ln_Total           number(16,2):=0;
    Ln_Interes         number(16,2):=0;
    Ln_Orden_Cuota     number(16,2):=0;
    Lv_Estado          varchar2(1):=null;

    Ln_Numero_Cuotas         number:=0;
    Ln_cuotasCalculadas      number(16,2):=0;
    Ln_retencion_imp_renta   number(16,2):=0;
    Ln_Interes_Mensual       number(16,2):=0;
    ln_base_calculo          number:=0;
    Ld_fecha_inicial         date:=null;
    ln_total_interes_calc    number:=0;
    ln_tot_ret_calc          number:=0;
    ln_total_imp_renta       number:=0;
    ln_dif_int               number:=0;
    ln_dif_rf                number:=0;
  BEGIN

    --mod el 8 de agosto del 2018 por mv.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado la base de calculo de interes de plazo fijo...' || sqlerrm;
      return;
    end;  
    if ln_base_calculo<360 then 
       Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- La configuracion de la base de calculo de interes de plazo fijo es incorrecta: ' || ln_base_calculo;
       return;
    end if;
    
    DELETE FROM CAPTA_TABLA_PLAZOFIJO_TEMP
    WHERE CODIGO_USUARIO=Pn_Codigo_Usuario;

    Ld_fecha_inicial := Pd_fecha_inicial;

    begin
      SELECT dias INTO Ln_Dias
      FROM   CRED_PERIODICIDAD
      WHERE  codigo = Pv_Codigo_Periodicidad
      AND    codigo_empresa = Pn_Codigo_Empresa;
    exception when no_data_found then
      Ln_dias:=0;
    end;  

    if Pv_Codigo_Periodicidad='ME' then
      --sumo los primeros 30 dias a la fecha de captacion del cert. deposito al primer pago del interes
      Ld_fecha_inicial:=Ld_fecha_inicial+30;

      Ln_cuotasCalculadas:=Pn_DiasPlazo/Ln_dias;
      Ln_Numero_Cuotas:=trunc(Pn_DiasPlazo/Ln_dias);
      if Ln_cuotasCalculadas<>Ln_Numero_Cuotas then
        Ln_Numero_Cuotas:=Ln_Numero_Cuotas+1;
      end if;  
    end if;

    if Pv_Codigo_Periodicidad='VC' then
      Ln_Numero_Cuotas:=1;
    end if;
      
    FOR i IN 1..Ln_Numero_Cuotas LOOP
      Ln_Orden_Cuota := i;
      Lv_Estado:='P';
      Ln_meses := Ln_dias / 30;

      IF Ln_meses >= 1 THEN 
          IF i = 1 THEN
              Ld_fecha_vence := Ld_fecha_inicial + Pn_Dias_Primer_pago;
              Ld_fecha_nueva := Ld_fecha_vence;
              Lv_dia := to_char(Ld_fecha_nueva,'DD');
          ELSE
              SELECT Ld_fecha_nueva+30 INTO Ld_fecha_nueva FROM dual;
              Ld_fecha_ultima:=Ld_fecha_nueva;
              ---SELECT LAST_DAY(Ld_fecha_nueva) INTO Ld_fecha_ultima FROM dual;
              Lv_ultimo_dia := to_char(Ld_fecha_ultima,'DD');
               ---
               Lv_cadena := Lv_ultimo_dia||'-'||to_char(Ld_fecha_ultima,'MM-YYYY');
               Ld_fecha_vence := to_date(Lv_cadena,'DD-MM-YYYY');
               --
         /*     IF Lv_ultimo_dia >= Lv_dia THEN
                Lv_cadena := Lv_dia||'-'||to_char(Ld_fecha_ultima,'MM-YYYY');
                Ld_fecha_vence := to_date(Lv_cadena,'DD-MM-YYYY');
              ELSE
                Lv_cadena := Lv_ultimo_dia||'-'||to_char(Ld_fecha_ultima,'MM-YYYY');
                Ld_fecha_vence := to_date(Lv_cadena,'DD-MM-YYYY');
              END IF; */ 
          END IF;  
       ELSE
          IF i= 1 THEN
              Ld_fecha_vence := Ld_fecha_inicial + Pn_Dias_Primer_pago;
              Ld_fecha_nueva := Ld_fecha_vence;
          ELSE
              Ld_fecha_vence := Ld_fecha_nueva + Ln_dias;
              Ld_fecha_nueva := Ld_fecha_vence;  
          END IF;  
       END IF; 
       
      --calculo los valores
      IF i= 1 THEN
        if Pv_Codigo_Periodicidad = 'VC' then
            ln_diascal:=Pn_DiasPlazo;
        else
          ln_diascal:=30;
        end if;  
      else
        if i=Ln_Numero_Cuotas then
          Ld_fecha_vence:=Pd_FecFinalPlzfjo;
        end if;  
        ln_diascal:=trunc(Ld_fecha_vence)-Ld_anterior;
      end if;
      
      Ln_Interes := 0;
      Ln_retencion_imp_renta := 0;
      Ln_total := 0;
      
      --====
      if pv_clase_poliza = 'N' then
        IF Pv_Tiene_Retencion='N' THEN
          Ln_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * ln_diascal)/ln_base_calculo,2);
          Ln_retencion_imp_renta := 0;
          Ln_total := ROUND(NVL(Ln_Interes,0),2);
        ELSE
          Ln_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * ln_diascal)/ln_base_calculo,2);
          Ln_retencion_imp_renta := ROUND(NVL(Ln_Interes,0) * NVL(Pn_Porcentaje_Imp_Renta,0) / 100,2);
          Ln_total := round(NVL(Ln_Interes,0) - NVL(Ln_retencion_imp_renta,0),2);
        END IF;
        
        IF Pv_Codigo_Periodicidad = 'ME' THEN
           Ln_Interes_Mensual:=ROUND(NVL(Ln_Interes,0),2);
        ELSE
           Ln_Interes_Mensual := Pn_valor_Interes_Total;
           Ld_fecha_vence:=Pd_FecFinalPlzfjo;
        END IF;
      else
        Ln_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * ln_diascal)/ln_base_calculo,2);
        Ln_retencion_imp_renta := 0;
        Ln_total := ROUND(NVL(Ln_Interes,0),2);
          
        IF Pv_Codigo_Periodicidad = 'ME' THEN
          Ln_Interes_Mensual:=ROUND(NVL(Ln_Interes,0),2);
        ELSE
          Ln_Interes_Mensual := Pn_valor_Interes_Total;
          Ld_fecha_vence:=Pd_FecFinalPlzfjo;
        END IF;
      end if;
      --===
      
      ld_anterior := trunc(Ld_fecha_vence);    

      begin
        insert into CAPTA_TABLA_PLAZOFIJO_TEMP
        values        (Ln_Orden_Cuota, trunc(Ld_fecha_vence), Ln_Interes_Mensual, Ln_retencion_imp_renta, Ln_total, Pn_codigo_empresa, Pn_codigo_usuario);
      exception when others then
        pv_error := sqlerrm;
      end;        
    END LOOP;
    COMMIT;
    
    OPEN C_TABLA FOR 
      SELECT * FROM CAPTA_TABLA_PLAZOFIJO_TEMP
      WHERE CODIGO_USUARIO=Pn_Codigo_Usuario;
      
  END P_TABLA_PAGOS_INTERES_TEMP;

  --==================================
  --==================================
  PROCEDURE P_BANDEJA_EXCEPCION_PF(Pn_Codigo_Empresa             in number,
                                   Pn_codigo_usuario             in number,
                                   C_CONS_EXCEPCION              OUT ref_cursor,
                                   pv_error                      out varchar2
                                  )


  IS
     ln_monto_inicial             number:=0;
     ln_monto_final               number:=0;
     Ln_existe                    number:=0;
     ln_dif_tasa_inicial          number:=0;
     ln_dif_tasa_final            number:=0;
  BEGIN

      --obtiene los parametros de montos que administra cada usuario.
      begin
          select max(monto_inicial), max(monto_final), max(dif_tasa_inicial), max(dif_tasa_final)
          into ln_monto_inicial, ln_monto_final, ln_dif_tasa_inicial, ln_dif_tasa_final
          from CONF_USU_AUTORIZA_POLIZAS
          where cod_usuario_destino=pn_codigo_usuario --pn_codigo_usuario
          and proceso='POLIZAS';

      exception when others then 
          ln_monto_inicial:=0;
          ln_monto_final:=0;    
          ln_dif_tasa_inicial:=0;
          ln_dif_tasa_final:=0;          
      end;
      ---
      
      select count(*)
      into ln_existe
      from CAPTA_EXCEPCIONES_CERTIFICADOS ec,
      capta_certificados_deposito cd
      where ec.codigo_plazo=cd.codigo_plazo
      and  nvl(ec.ESTADO_AUTORIZA,'S') NOT IN ('V','N');
      
      --
      if ln_existe>0 then 
          OPEN C_CONS_EXCEPCION FOR               
          select 
          (select codigo_socio from capta_certificados_deposito
           where codigo_plazo=ec.codigo_plazo) codigo_socio,
          f_nombre_socio(cd.codigo_socio) socio, ec.codigo_plazo,ec.capital,ec.diasplazo,ec.tasa_int_parametros,ec.tasa_int_propuesta,
          ec.codigo_usuario_soli,
          (select usu_apellidos || usu_nombres from sifv_usuarios_sistema where codigo_usuario=ec.codigo_usuario_soli) usuario_solicita,
          ec.observac_excepcion,
          cd.codigo_sucursal,
          (select descripcion from sifv_sucursales where codigo_sucursal=cd.codigo_sucursal) sucursal,
          cd.fecha_captacion,
          (select descripcion from CAPTA_TIPO_POLIZA where codigo=cd.tipo_poliza) tipo_poliza
          from CAPTA_EXCEPCIONES_CERTIFICADOS ec,
          capta_certificados_deposito cd
          where ec.codigo_plazo=cd.codigo_plazo
          and ec.capital between ln_monto_inicial and ln_monto_final
          and tasa_int_propuesta-tasa_int_parametros between ln_dif_tasa_inicial and ln_dif_tasa_final
          and  nvl(ec.ESTADO_AUTORIZA,'S') NOT IN ('V','N')
          order by cd.fecha_captacion;
      else
          OPEN C_CONS_EXCEPCION FOR
          select 'NO EXISTEN EXCEPCIONES PENDIENTES' SOCIO, 0 CODIGO_PLAZO, 0 CAPITAL, 0 DIASPLAZO, 0 TASA_INT_PARAMETROS,
          0 TASA_INT_PROPUESTA, 0 CODIGO_USUARIO_SOLI, ' ' USUARIO_SOLICITA, 'SIN EXCEPCIONES' OBSERVAC_EXCEPCION, 
          0 CODIGO_SUCURSAL, '.' SUCURSAL, sysdate fecha_captacion, 'NUEVA' tipo_poliza
          FROM DUAL;                 
      end if;      
  EXCEPTION WHEN OTHERS THEN 
      pv_error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_BANDEJA_EXCEPCION_PF- Error general ... ' || sqlerrm;
      return;    
  END P_BANDEJA_EXCEPCION_PF;

  --==================================
  --==================================
  PROCEDURE P_ACTUALIZA_EXCEPCION_PF(Pn_Codigo_Empresa             in number,
                                     Pn_codigo_usu_autoriza        in number,
                                     Pv_estado_autoriza            in varchar2,
                                     Pn_codigo_plazo               in number,
                                     Pv_plataforma                 in varchar2,
                                     Pv_observac_autoriza          in varchar2,
                                     pv_error                      out varchar2
                                    )
  IS
  BEGIN
     --Valida permisos
       p_valida_permisos_opciones(Pn_codigo_usu_autoriza, --pn_codigo_usuario
                                  'EXCEPCIONES_PLAZO_FIJO', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
      /*
      UPDATE CAPTA_CERTIFICADOS_DEPOSITO
      SET ESTADO=Pv_estado_autoriza
      where codigo_plazo=pn_codigo_plazo
      and codigo_empresa=Pn_Codigo_Empresa;
      */
              
      UPDATE CAPTA_EXCEPCIONES_CERTIFICADOS
      SET codigo_usuario_autoriza=Pn_codigo_usu_autoriza,
      fecha_autorizacion=sysdate,
      plataforma=pv_plataforma,
      observac_autoriza=pv_observac_autoriza,
      estado_autoriza=pv_estado_autoriza
      where codigo_plazo=pn_codigo_plazo;
  
  EXCEPTION WHEN OTHERS THEN 
      pv_error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_ACTUALIZA_EXCEPCION_PF- Error general ... ' || sqlerrm;
      return;    
  END P_ACTUALIZA_EXCEPCION_PF;  

  --===========================
  PROCEDURE P_LISTA_TIPO_EXCEPCION(C_TIPO_EXCEPCION     out ref_cursor)
  IS
  BEGIN
    open C_TIPO_EXCEPCION for
    select * 
    from capta_tipo_excepciones 
    order by codigo_excepcion;

  END P_LISTA_TIPO_EXCEPCION;
  
  --===========================
  PROCEDURE P_LISTA_TIPO_POLIZA(C_TIPO_POLIZA     out ref_cursor)
  IS
  BEGIN
    
    open C_TIPO_POLIZA for
    select * 
    from CAPTA_TIPO_POLIZA 
    order by codigo;

  END P_LISTA_TIPO_POLIZA;

  --===========================
  PROCEDURE P_LISTA_POLIZAS_CANCELADAS(Pn_Codigo_Empresa    in number,
                                       Pn_Codigo_Socio      in number,
                                       C_LISTA_CERTIFICADOS out ref_cursor)
  IS
  BEGIN
    open c_lista_certificados for
    SELECT codigo_plazo,
    trunc(fecha_captacion) fecha_captacion,
    trunc(fecha_vencimiento) fecha_vencimiento,CAPITAL,TASA_INTERES,
    decode(estado,'P','PENDIENTE','C','CANCELADO','A','ANULADO','T','CEDIDO','X','EXCEPCION','V','AUTORIZADO','N','NEGADO') ESTADO,
    codigo_usuario_asesor
    FROM CAPTA_CERTIFICADOS_DEPOSITO a
    WHERE CODIGO_SOCIO=Pn_Codigo_Socio
    AND ESTADO IN ('C')
    AND TRUNC(FECHA_VENCIMIENTO) BETWEEN TRUNC(SYSDATE-90) AND TRUNC(SYSDATE)
    AND CODIGO_EMPRESA=Pn_Codigo_Empresa
    AND CODIGO_PLAZO NOT IN (select POLIZA_RENOVADA from CAPTA_POLIZAS_RENOVADAS)
    order by codigo_plazo;
  END P_LISTA_POLIZAS_CANCELADAS;    

  --===========================
  PROCEDURE P_LISTA_ASESORES(Pn_Codigo_Empresa    in number,
                             Pn_codigo_sucursal   in number,
                             Pv_error             out varchar2,
                             C_LISTA_ASESORES     out ref_cursor)
  IS
  BEGIN
    open C_LISTA_ASESORES for
        select codigo_usuario, ltrim(rtrim(usu_nombres))||' '||ltrim(rtrim(usu_apellidos)) As nombres
        from sifv_usuarios_sistema 
        where NVL(TIPO_USUARIO,'F')= 'F'
        order by ltrim(rtrim(usu_nombres))||' '||ltrim(rtrim(usu_apellidos));  
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error: ' || sqlerrm;
  END P_LISTA_ASESORES;    

  --===========================
  PROCEDURE P_LISTA_POLIZAS(Pn_Codigo_Empresa    in number,
                            Pn_codigo_sucursal   in number,
                            Pd_fecha_ini         in date,
                            Pd_fecha_fin         in date,
                            Pv_error             out varchar2,
                            C_NUEVAS             out ref_cursor,
                            C_RENOVADAS          out ref_cursor,
                            C_INCREMENTO         out ref_cursor,
                            C_DECREMENTO         out ref_cursor
                            )
  IS
  BEGIN
    open C_NUEVAS for
    select codigo_plazo, codigo_socio, f_nombre_socio(cd.codigo_socio) socio,
    fecha_captacion, capital,diasplazo,tasa_interes,
    codigo_sucursal, 
    (select descripcion from sifv_sucursales where codigo_sucursal=cd.codigo_sucursal) sucursal,
    codigo_usuario_asesor, 
    (select usu_apellidos || ' ' || usu_nombres from sifv_usuarios_sistema where codigo_usuario=cd.codigo_usuario_asesor) usuario_asesor,
    (select count(*) from capta_excepciones_certificados where codigo_plazo=cd.codigo_plazo) excepcion
    from capta_certificados_deposito cd
    where trunc(fecha_captacion) 
    between trunc(pd_fecha_ini) and trunc(pd_fecha_fin)
    and nvl(tipo_poliza,1)=1 --nuevas
    and codigo_sucursal=case when Pn_codigo_sucursal=0 then codigo_sucursal else Pn_codigo_sucursal end 
    order by fecha_captacion,codigo_sucursal;

    ------
    open C_RENOVADAS for
    select codigo_plazo, codigo_socio, f_nombre_socio(cd.codigo_socio) socio,
    fecha_captacion, capital,diasplazo,tasa_interes,
    codigo_sucursal, 
    (select descripcion from sifv_sucursales where codigo_sucursal=cd.codigo_sucursal) sucursal,
    codigo_usuario_asesor, 
    (select usu_apellidos ||  ' ' || usu_nombres from sifv_usuarios_sistema where codigo_usuario=cd.codigo_usuario_asesor) usuario_asesor,
     nvl((select sum(capital_poliza_renova) from CAPTA_POLIZAS_RENOVADAS where codigo_plazo=cd.codigo_plazo),0) valor_poliza_renovada,
    poliza_renovada,
    (select count(*) from capta_excepciones_certificados where codigo_plazo=cd.codigo_plazo) excepcion
    from capta_certificados_deposito cd
    where trunc(fecha_captacion) 
    between trunc(pd_fecha_ini) and trunc(pd_fecha_fin)
    and nvl(tipo_poliza,1)=2 --renovadas
    and codigo_sucursal=case when Pn_codigo_sucursal=0 then codigo_sucursal else Pn_codigo_sucursal end 
    order by fecha_captacion,codigo_sucursal;    
    
     ------
    open C_INCREMENTO for
    select codigo_plazo, codigo_socio, f_nombre_socio(cd.codigo_socio) socio,
    fecha_captacion, capital,diasplazo,tasa_interes,
    codigo_sucursal, 
    (select descripcion from sifv_sucursales where codigo_sucursal=cd.codigo_sucursal) sucursal,
    codigo_usuario_asesor, 
    (select usu_apellidos ||  ' ' || usu_nombres from sifv_usuarios_sistema where codigo_usuario=cd.codigo_usuario_asesor) usuario_asesor,
    cd.capital-nvl((select sum(capital_poliza_renova) from CAPTA_POLIZAS_RENOVADAS where codigo_plazo=cd.codigo_plazo),0) incremento, 
    nvl((select sum(capital_poliza_renova) from CAPTA_POLIZAS_RENOVADAS where codigo_plazo=cd.codigo_plazo),0) valor_poliza_renovada,
    poliza_renovada,
    (select count(*) from capta_excepciones_certificados where codigo_plazo=cd.codigo_plazo) excepcion
    from capta_certificados_deposito cd
    where trunc(fecha_captacion) 
    between trunc(pd_fecha_ini) and trunc(pd_fecha_fin)
    and nvl(tipo_poliza,1)=3 --incremento
    and codigo_sucursal=case when Pn_codigo_sucursal=0 then codigo_sucursal else Pn_codigo_sucursal end 
    order by fecha_captacion,codigo_sucursal;     

     ------
    open C_DECREMENTO for
    select codigo_plazo, codigo_socio, f_nombre_socio(cd.codigo_socio) socio,
    fecha_captacion, capital,diasplazo,tasa_interes,
    codigo_sucursal, 
    (select descripcion from sifv_sucursales where codigo_sucursal=cd.codigo_sucursal) sucursal,
    codigo_usuario_asesor, 
    (select usu_apellidos ||  ' ' || usu_nombres from sifv_usuarios_sistema where codigo_usuario=cd.codigo_usuario_asesor) usuario_asesor,
    nvl((select sum(capital_poliza_renova) from CAPTA_POLIZAS_RENOVADAS where codigo_plazo=cd.codigo_plazo),0)-cd.capital decremento, 
    nvl((select sum(capital_poliza_renova) from CAPTA_POLIZAS_RENOVADAS where codigo_plazo=cd.codigo_plazo),0) valor_poliza_renovada,
    poliza_renovada,
    (select count(*) from capta_excepciones_certificados where codigo_plazo=cd.codigo_plazo) excepcion
    from capta_certificados_deposito cd
    where trunc(fecha_captacion) 
    between trunc(pd_fecha_ini) and trunc(pd_fecha_fin)
    and nvl(tipo_poliza,1)=4 --decremento
    and codigo_sucursal=case when Pn_codigo_sucursal=0 then codigo_sucursal else Pn_codigo_sucursal end 
    order by fecha_captacion,codigo_sucursal;     
           
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error: ' || sqlerrm;
  END P_LISTA_POLIZAS;    

  --===========================
  PROCEDURE P_POLIZA_EXCEPCION(Pn_Codigo_Empresa    in number,
                               Pn_codigo_sucursal   in number,
                               Pn_codigo_plazo      in number,
                               Pv_error             out varchar2,
                               C_POLIZA_EXCEPCION   out ref_cursor
                              )
--
  IS
  BEGIN
    open C_POLIZA_EXCEPCION for
        select 
        (select codigo_socio from capta_certificados_deposito
         where codigo_plazo=ec.codigo_plazo) codigo_socio,
        f_nombre_socio(cd.codigo_socio) socio, ec.codigo_plazo,ec.capital,ec.diasplazo,ec.tasa_int_parametros,ec.tasa_int_propuesta,
        ec.codigo_usuario_soli,
        (select usu_apellidos || usu_nombres from sifv_usuarios_sistema where codigo_usuario=ec.codigo_usuario_soli) usuario_solicita,
        ec.observac_excepcion,
        cd.codigo_sucursal,
        (select descripcion from sifv_sucursales where codigo_sucursal=cd.codigo_sucursal) sucursal
        from CAPTA_EXCEPCIONES_CERTIFICADOS ec,
        capta_certificados_deposito cd
        where cd.codigo_plazo=PN_CODIGO_PLAZO
        and ec.codigo_plazo=cd.codigo_plazo;
          
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error: ' || sqlerrm;
  END P_POLIZA_EXCEPCION;          

  --===========================
  PROCEDURE P_GRABA_POLIZAS_RENOVA(PN_CODIGO_PLAZO           in number,
                                   PN_POLIZA_RENOVADA        in number,
                                   PN_CAPITAL_POLIZA_RENOVA  in varchar2,
                                   PN_TIPO_RENOVACION        in number,
                                   PV_CLASE_POLIZA           in varchar2,
                                   Pv_Error                  out varchar2)
  IS
  BEGIN
    INSERT INTO CAPTA_POLIZAS_RENOVADAS
    VALUES(PN_CODIGO_PLAZO, 
           PN_POLIZA_RENOVADA, 
           PN_CAPITAL_POLIZA_RENOVA, 
           PN_TIPO_RENOVACION,
           PV_CLASE_POLIZA);
  exception when others then
    Pv_Error := 'Error al insertar el registro de polizas renovadas.. '||sqlerrm;
  END P_GRABA_POLIZAS_RENOVA;

  --===========================
  PROCEDURE P_LISTA_PF_RENOVADOS(Pn_Codigo_Empresa    in number,
                                 PN_CODIGO_PLAZO      in number,
                                 C_CONSULTA           out ref_cursor,
                                 pv_error             out varchar2
                                 )
  IS
  BEGIN
    open C_CONSULTA for
    select *
    from CAPTA_POLIZAS_RENOVADAS
    WHERE codigo_plazo=PN_CODIGO_PLAZO
    order by codigo_plazo;    
    
           
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error: ' || sqlerrm;
  END P_LISTA_PF_RENOVADOS;    
 
  --===========================
 
  FUNCTION F_OBT_EXCLUSION_RETENCION (Pn_Codigo_socio   in number,
                                      Pn_Codigo_Empresa in number
                                      )
  RETURN VARCHAR2
  IS
  pn_existe number :=0;
  pn_existe_rentencion varchar2(2);
  BEGIN
    
 /*   if Pn_Codigo_socio in(33195,19132) then
       pn_existe_rentencion :='N';
   
      return(pn_existe_rentencion);
    end if;*/

      select count(*) 
      into pn_existe
      from (
          select cc.codigo_socio
          from cred_creditos cc,
          cred_tabla_amortiza_variable tv
          where codigo_socio = Pn_Codigo_socio
          and estado_cred='L'
          and cc.numero_credito = tv.numero_credito
          and tv.estadocal='P'
          group by cc.codigo_socio, cc.numero_credito
          
          union all
          
          /*select cg.codigo_socio 
          From cred_garantias_creditos cg, cred_creditos c, socios s
          where cg.numero_credito = c.numero_credito
          and s.codigo_socio = Pn_Codigo_socio
          and s.mcli_numero_id = cg.cedula_cony_socio
          and c.estado_Cred='L'
          and cg.firma_cony_socio = 'S'*/
          select cg.codigo_socio 
          From cred_garantias_creditos cg
               inner join cred_creditos c on cg.numero_credito = c.numero_credito
               inner join VIMACOOP.pers_personas p on p.numero_identificacion = cg.cedula_cony_socio
               left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
               left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
          where p.codigo_persona = Pn_Codigo_socio
          and c.estado_Cred='L'
          and cg.firma_cony_socio = 'S'          
          /*union all
          
          --07/09/2020 por pedido de Mayra Alvear (Patricio Villalta)
          select codigo_socio
          From socios s
          where codigo_socio = Pn_Codigo_socio
          and tiene_finalidad_lucro='S'
          and sing_tipopersona=2
          and codigo_empresa = Pn_Codigo_Empresa      */
 
               
      );  
      
     if(pn_existe >0) then
      pn_existe_rentencion :='S';
     else 
      pn_existe_rentencion :='N';
     end if;
     
     return(pn_existe_rentencion);
     
      /*select *
      into pn_existe
      from (select
              (select count(*)  from cred_garantias_fiduciarias f, cred_creditos c
               where  numero_id=s.mcli_numero_id
               and f.numero_credito=c.numero_credito
               and c.estado_cred in ('L'))
      from socios s
      where codigo_socio=pn_codigo_socio
      );*/
      select *
      into pn_existe
      from (select
              (select count(*) from cred_garantias_fiduciarias f, cred_creditos c
               where  numero_id     = p.numero_identificacion
               and f.numero_credito = c.numero_credito
               and c.estado_cred in ('L'))
      from vimacoop.pers_personas p
           left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
           left  join VIMACOOP.Pers_Personas_no_Naturales pnn on pnn.codigo_persona = p.codigo_persona
      where p.codigo_persona = pn_codigo_socio
      );      
     
     if(pn_existe >0) then
      pn_existe_rentencion :='S';
     else 
      pn_existe_rentencion :='N';
     end if;
     return(pn_existe_rentencion);
  END;

--===========================

  PROCEDURE P_BUSCA_MOVIMIENTO_PF     ( PN_CODIGO_EMPRESA       in number,
                                        PN_CODIGO_PLAZO         in number,
                                        C_BUSCA_MOVIMIENTO_PF   out ref_cursor)
  IS
  BEGIN
    OPEN C_BUSCA_MOVIMIENTO_PF FOR
    SELECT * from CAPTA_TRANSACCIONES_TN
    WHERE movi_numero_comprob like '%Cert.Deposito#:%'
    AND SUBSTR(trim(movi_numero_comprob),16) = PN_CODIGO_PLAZO
    AND CODIGO_EMPRESA                       = PN_CODIGO_EMPRESA;

  END P_BUSCA_MOVIMIENTO_PF;
                              
--===============================
 --cambio realizado por VC mail from JCS
 --02 06 2022
 PROCEDURE P_CARGA_PARAMETROS_SIMULADOR( Pn_Codigo_moneda           in number, 
                                Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Codigo_Usuario          in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_Codigo_socio            in number,
                                C_PARAMETROS               out ref_cursor,
                                Pn_Permiso_Cambia_Int      out number,
                                Pv_Tiene_Retencion         out varchar2,
                                Pn_Tasa_Interes            out number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number,
                                Pd_fecha_Vencimiento       out date,
                                Pv_dia_vencimiento         out varchar2,
                                Pn_Cert_Aportacion         out number
                                )
  IS
    Ln_valor_ImpRenta   number:=0;
    ln_base_calculo     number:=0;
    Ln_aplica_retencion varchar2(2):=null;
    ln_tasa_capitaliza  number:=0;
    ln_tipo_persona     number:=1;
    ln_dias_plazo_r     number:=0;
  BEGIN

    --mod el 8 de agosto del 2018 por mv. para sacar la base de calculo.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado la base de calculo de interes de plazo fijo...' || sqlerrm;
      ln_base_calculo:=0;
      return;
    end;  
    if ln_base_calculo<360 then 
       --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- La configuracion de la base de calculo de interes de plazo fijo es incorrecta: ' || ln_base_calculo;
       return;
    end if;
    
    begin
      select max(par_valor)
      into ln_tasa_capitaliza
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_2'; 
    exception when others then 
      ln_tasa_capitaliza:=0;
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado el % para capitalizaci?n..' || sqlerrm;
      return;
    end;
    
        ----mod 01/01/2022 aplica a 180 dias 
    begin
    select par_valor into ln_dias_plazo_r  from con_parametros 
    where par_modulo='PLZO_F' and par_codigo ='PLZO_3' and per_codigo = TO_CHAR(SYSDATE,'YYYY');
     exception when others then 
      --pv_error:=('No existe parametrizado dias que se aplica retencion...');
      return;
    end; 
         
    --verifica que tenga permisos para cambiar la tasa de interes
    begin
      SELECT CODIGO_USUARIO 
      INTO Pn_Permiso_Cambia_Int 
      FROM CAPTA_CERTDEP_PERM_CAMBIA_INT
      WHERE CODIGO_USUARIO = Pn_Codigo_Usuario
      AND CODIGO_EMPRESA = Pn_Codigo_Empresa;
    exception when no_data_found then
      Pn_Permiso_Cambia_Int:=0;
    end;

    --si es MENOR o igual a 360 dias O forma de pago de interes es mensual debe tener retencion
    IF Pv_Forma_pago_Interes IN('ME','VC') and Pn_Diasplazo < ln_dias_plazo_r THEN
      Pv_Tiene_Retencion := 'S';
      BEGIN      
          /*select 'N' INTO Pv_Tiene_Retencion
          From socios s
          where codigo_socio = Pn_Codigo_socio
          and tiene_finalidad_lucro='N'
          and sing_tipopersona=2
          and codigo_empresa = Pn_Codigo_Empresa;*/
          SELECT 'N' 
          INTO Pv_Tiene_Retencion
          FROM VIMACOOP.pers_personas p
              left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
          WHERE p.codigo_persona    = Pn_Codigo_socio
          AND p.codigo_tipo_persona = 2
          AND pnn.finalidad_lucro   = 0;            
      EXCEPTION WHEN NO_DATA_FOUND THEN
        Pv_Tiene_Retencion := 'S';
      END;  
    ELSE 
      IF Pn_Diasplazo >= ln_dias_plazo_r AND Pv_Forma_pago_Interes = 'ME' THEN
      ---OBTIENE EXLCUION DE RETENCION-----
      Ln_aplica_retencion := F_OBT_EXCLUSION_RETENCION(Pn_Codigo_socio,Pn_Codigo_Empresa); 
      IF Ln_aplica_retencion = 'S' THEN--SI APLICA RETENCION--
        Pv_Tiene_Retencion := 'S';
      ELSE 
        Pv_Tiene_Retencion := 'N';
     END IF;
    ELSE ---  
      IF Pn_Diasplazo >= ln_dias_plazo_r AND Pv_Forma_pago_Interes = 'VC' THEN
      Pv_Tiene_Retencion := 'N';
    END IF;
    END IF;
    END IF;

     --- para obtener el valor de Certificados de Aportacion
    begin
      select round(nvl((Pn_Capital*(ln_tasa_capitaliza/100/ln_base_calculo)*Pn_Diasplazo),0),2)
      into Pn_Cert_Aportacion
      from dual; 
    exception when others then 
      Pn_Cert_Aportacion:=0;
      return;
    end; 
    
    --Valida si es persona juridica. --agregado 2l 22/02/2021
    if pn_codigo_socio <> 0 then      
      /*select sing_tipopersona
      into ln_tipo_persona
      From socios s
      where codigo_socio = Pn_Codigo_socio
      and codigo_empresa = Pn_Codigo_Empresa;*/    
      SELECT p.codigo_tipo_persona as sing_tipopersona
      INTO ln_tipo_persona
      FROM VIMACOOP.pers_personas p
         left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
      WHERE p.codigo_persona = pn_codigo_socio;
            
      if ln_tipo_persona=2 then
          Pn_Cert_Aportacion:=0;
      end if;
    end if;
    --
    --saco los parametros configurados para el certificado
    OPEN C_PARAMETROS FOR
       SELECT b.codigo_capta_vista,a.descripcion,
             (select c.tasa --mod. 4/08/2021
             from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = ln_tipo_persona
             and c.clase_poliza = 'N'
             GROUP BY c.tasa
             ) tasa,
             (select c.periodicidad from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = ln_tipo_persona
             and c.clase_poliza = 'N'
             GROUP BY c.periodicidad) periodicidad
       FROM   CONF_TIPOS_RUBROS_CAPTACIONES a, CONF_TIPOS_PRODUCTOS_CAPTA b
       WHERE  b.codigo_capta_vista = a.codigo_capta_vista
       AND    b.codigo_act_financiera = a.codigo_act_financiera
       AND    b.codigo_empresa = a.codigo_empresa
       AND    b.codigo_act_financiera= Pn_Codigo_act_financiera
       AND    b.codigo_tipo_cli = Pn_Codigo_Tipo_cli
       AND    b.codigo_producto = Pn_Codigo_Prod_Certificado
       AND    b.codigo_moneda = Pn_Codigo_moneda
       AND    b.codigo_empresa= Pn_Codigo_Empresa
       ORDER BY 1;

    --saco la tasa de interes de la configuracion
    begin
      select c.tasa-- +.10 --c.tasa-.5 mod. el 4/08/2021
      into Pn_Tasa_Interes 
      from CONF_INVERSION_RANGO_CALC_INT c
      where (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
      AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
      AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
      AND    c.codigo_capta_vista = 1
      AND    c.codigo_producto = Pn_Codigo_Prod_Certificado
      AND    c.codigo_act_financiera = Pn_Codigo_act_financiera
      AND    c.codigo_moneda = Pn_Codigo_moneda
      AND    c.codigo_empresa = Pn_Codigo_Empresa
      AND C.SING_TIPO_PERSONA  = ln_tipo_persona
      and c.clase_poliza = 'N'
      GROUP BY c.tasa;
    exception when others then
      Pn_Tasa_Interes:=0;
    end; 
    
    --saco el procentaje o valor del impuesto a la renta
    begin
      select valor 
      into Ln_valor_ImpRenta 
      from CONF_INVERSIONES_OTROS_CARGOS
      where codigo_empresa = Pn_Codigo_Empresa
      and   codigo_producto = Pn_Codigo_Prod_Certificado
      and   codigo_tipo_cli = Pn_Codigo_Tipo_cli
      and   codigo_act_financiera = Pn_Codigo_act_financiera
      and   codigo_capta_vista    = 7;
    exception when others then
      Ln_valor_ImpRenta:=0;
    end;
  
    --varios calculos del certificado de deposito

    --CUANDO ES MAS o igual a 360 dias NO SE REALIZA LA RETENCION DEL 2% DEL IMP RENTA
    IF Pv_Tiene_Retencion='N' THEN
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pv_Tiene_Retencion := 'N';
      Pn_ret_impuestos := 0;
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0)- Pn_Cert_Aportacion,2);
    ELSE
      Pv_Tiene_Retencion := 'S';
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pn_ret_impuestos := ROUND(NVL(Pn_Interes,0) * NVL(Pn_Porcentaje_Imp_Renta,0) / 100,2);
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0) - NVL(Pn_ret_impuestos,0)- Pn_Cert_Aportacion,2);
    END IF;

    IF Pv_Forma_pago_Interes = 'ME' THEN
       Pn_Interes_Mensual:=ROUND((NVL(Pn_Interes,0)-NVL(Pn_ret_impuestos,0))/(NVL(Pn_Diasplazo,0)/30),2);
    ELSE
       Pn_Interes_Mensual := 0;
    END IF;


    Pd_fecha_Vencimiento := Pn_Diasplazo + trunc(sysdate);

    select RTRIM(LTRIM(to_char(Pd_fecha_Vencimiento, 'DAY','NLS_DATE_LANGUAGE=SPANISH')))
    into Pv_dia_vencimiento
    from dual;


  END P_CARGA_PARAMETROS_SIMULADOR;

 
 
 /* PROCEDURE P_CARGA_PARAMETROS_SIMULADOR( Pn_Codigo_moneda           in number,
                                Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Codigo_Usuario          in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_Codigo_socio            in number,
                                C_PARAMETROS               out ref_cursor,
                                Pn_Permiso_Cambia_Int      out number,
                                Pv_Tiene_Retencion         out varchar2,
                                Pn_Tasa_Interes            out number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number,
                                Pd_fecha_Vencimiento       out date,
                                Pv_dia_vencimiento         out varchar2,
                                Pn_Cert_Aportacion         out number
                                )
  IS
    Ln_valor_ImpRenta   number:=0;
    ln_base_calculo     number:=0;
    Ln_aplica_retencion varchar2(2):=null;
    ln_tasa_capitaliza  number:=0;
    ln_tipo_persona     number:=1;
    ln_dias_plazo_r     number:=0;
  BEGIN

    --mod el 8 de agosto del 2018 por mv. para sacar la base de calculo.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado la base de calculo de interes de plazo fijo...' || sqlerrm;
      ln_base_calculo:=0;
      return;
    end;  
    if ln_base_calculo<360 then 
       --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- La configuracion de la base de calculo de interes de plazo fijo es incorrecta: ' || ln_base_calculo;
       return;
    end if;
    
    begin
      select max(par_valor)
      into ln_tasa_capitaliza
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_2'; 
    exception when others then 
      ln_tasa_capitaliza:=0;
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado el % para capitalizaci?n..' || sqlerrm;
      return;
    end;
    
        ----mod 01/01/2022 aplica a 180 dias 
    begin
    select par_valor into ln_dias_plazo_r  from con_parametros 
    where par_modulo='PLZO_F' and par_codigo ='PLZO_3' and per_codigo = TO_CHAR(SYSDATE,'YYYY');
     exception when others then 
      --pv_error:=('No existe parametrizado dias que se aplica retencion...');
      return;
    end; 
         
    --verifica que tenga permisos para cambiar la tasa de interes
    begin
      SELECT CODIGO_USUARIO 
      INTO Pn_Permiso_Cambia_Int 
      FROM CAPTA_CERTDEP_PERM_CAMBIA_INT
      WHERE CODIGO_USUARIO = Pn_Codigo_Usuario
      AND CODIGO_EMPRESA = Pn_Codigo_Empresa;
    exception when no_data_found then
      Pn_Permiso_Cambia_Int:=0;
    end;

    --si es MENOR o igual a 360 dias O forma de pago de interes es mensual debe tener retencion
    IF Pv_Forma_pago_Interes IN('ME','VC') and Pn_Diasplazo < ln_dias_plazo_r THEN
      Pv_Tiene_Retencion := 'S';
      BEGIN      
          select 'N' INTO Pv_Tiene_Retencion
          From socios s
          where codigo_socio = Pn_Codigo_socio
          and tiene_finalidad_lucro='N'
          and sing_tipopersona=2
          and codigo_empresa = Pn_Codigo_Empresa;
      EXCEPTION WHEN NO_DATA_FOUND THEN
        Pv_Tiene_Retencion := 'S';
      END;  
    ELSE 
      IF Pn_Diasplazo >= ln_dias_plazo_r AND Pv_Forma_pago_Interes = 'ME' THEN
      ---OBTIENE EXLCUION DE RETENCION-----
      Ln_aplica_retencion := F_OBT_EXCLUSION_RETENCION(Pn_Codigo_socio,Pn_Codigo_Empresa); 
      IF Ln_aplica_retencion = 'S' THEN--SI APLICA RETENCION--
        Pv_Tiene_Retencion := 'S';
      ELSE 
        Pv_Tiene_Retencion := 'N';
     END IF;
    ELSE ---  
      IF Pn_Diasplazo >= ln_dias_plazo_r AND Pv_Forma_pago_Interes = 'VC' THEN
      Pv_Tiene_Retencion := 'N';
    END IF;
    END IF;
    END IF;

     --- para obtener el valor de Certificados de Aportacion
    begin
      select round(nvl((Pn_Capital*(ln_tasa_capitaliza/100/ln_base_calculo)*Pn_Diasplazo),0),2)
      into Pn_Cert_Aportacion
      from dual; 
    exception when others then 
      Pn_Cert_Aportacion:=0;
      return;
    end; 
    
    --Valida si es persona juridica. --agregado 2l 22/02/2021
    if pn_codigo_socio <> 0 then      
      select sing_tipopersona
      into ln_tipo_persona
      From socios s
      where codigo_socio = Pn_Codigo_socio
      and codigo_empresa = Pn_Codigo_Empresa;    
      
      if ln_tipo_persona=2 then
          Pn_Cert_Aportacion:=0;
      end if;
    end if;
    --
    --saco los parametros configurados para el certificado
    OPEN C_PARAMETROS FOR
       SELECT b.codigo_capta_vista,a.descripcion,
             (select c.tasa+.15 --mod. 4/08/2021
             from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = ln_tipo_persona
             GROUP BY c.tasa
             ) tasa,
             (select c.periodicidad from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = ln_tipo_persona
             GROUP BY c.periodicidad) periodicidad
       FROM   CONF_TIPOS_RUBROS_CAPTACIONES a, CONF_TIPOS_PRODUCTOS_CAPTA b
       WHERE  b.codigo_capta_vista = a.codigo_capta_vista
       AND    b.codigo_act_financiera = a.codigo_act_financiera
       AND    b.codigo_empresa = a.codigo_empresa
       AND    b.codigo_act_financiera= Pn_Codigo_act_financiera
       AND    b.codigo_tipo_cli = Pn_Codigo_Tipo_cli
       AND    b.codigo_producto = Pn_Codigo_Prod_Certificado
       AND    b.codigo_moneda = Pn_Codigo_moneda
       AND    b.codigo_empresa= Pn_Codigo_Empresa
       ORDER BY 1;

    --saco la tasa de interes de la configuracion
    begin
      select c.tasa+.15 --c.tasa-.5 mod. el 4/08/2021
      into Pn_Tasa_Interes 
      from CONF_INVERSION_RANGO_CALC_INT c
      where (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
      AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
      AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
      AND    c.codigo_capta_vista = 1
      AND    c.codigo_producto = Pn_Codigo_Prod_Certificado
      AND    c.codigo_act_financiera = Pn_Codigo_act_financiera
      AND    c.codigo_moneda = Pn_Codigo_moneda
      AND    c.codigo_empresa = Pn_Codigo_Empresa
      AND C.SING_TIPO_PERSONA  = ln_tipo_persona
      GROUP BY c.tasa;
    exception when others then
      Pn_Tasa_Interes:=0;
    end; 
    
    --saco el procentaje o valor del impuesto a la renta
    begin
      select valor 
      into Ln_valor_ImpRenta 
      from CONF_INVERSIONES_OTROS_CARGOS
      where codigo_empresa = Pn_Codigo_Empresa
      and   codigo_producto = Pn_Codigo_Prod_Certificado
      and   codigo_tipo_cli = Pn_Codigo_Tipo_cli
      and   codigo_act_financiera = Pn_Codigo_act_financiera
      and   codigo_capta_vista    = 7;
    exception when others then
      Ln_valor_ImpRenta:=0;
    end;
  
    --varios calculos del certificado de deposito

    --CUANDO ES MAS o igual a 360 dias NO SE REALIZA LA RETENCION DEL 2% DEL IMP RENTA
    IF Pv_Tiene_Retencion='N' THEN
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pv_Tiene_Retencion := 'N';
      Pn_ret_impuestos := 0;
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0)- Pn_Cert_Aportacion,2);
    ELSE
      Pv_Tiene_Retencion := 'S';
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pn_ret_impuestos := ROUND(NVL(Pn_Interes,0) * NVL(Pn_Porcentaje_Imp_Renta,0) / 100,2);
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0) - NVL(Pn_ret_impuestos,0)- Pn_Cert_Aportacion,2);
    END IF;

    IF Pv_Forma_pago_Interes = 'ME' THEN
       Pn_Interes_Mensual:=ROUND((NVL(Pn_Interes,0)-NVL(Pn_ret_impuestos,0))/(NVL(Pn_Diasplazo,0)/30),2);
    ELSE
       Pn_Interes_Mensual := 0;
    END IF;


    Pd_fecha_Vencimiento := Pn_Diasplazo + trunc(sysdate);

    select RTRIM(LTRIM(to_char(Pd_fecha_Vencimiento, 'DAY','NLS_DATE_LANGUAGE=SPANISH')))
    into Pv_dia_vencimiento
    from dual;


  END P_CARGA_PARAMETROS_SIMULADOR;
 */
 
 --===============================
 PROCEDURE P_CARGA_PARAMETROS_SIMULADORT( Pn_Codigo_moneda           in number,
                                Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Codigo_Usuario          in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_Codigo_socio            in number,
                                Pn_Tipo_persona            in number,
                                C_PARAMETROS               out ref_cursor,
                                Pn_Permiso_Cambia_Int      out number,
                                Pv_Tiene_Retencion         out varchar2,
                                Pn_Tasa_Interes            out number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number,
                                Pd_fecha_Vencimiento       out date,
                                Pv_dia_vencimiento         out varchar2,
                                Pn_Cert_Aportacion         out number
                                )
  IS
    Ln_valor_ImpRenta   number:=0;
    ln_base_calculo     number:=0;
    Ln_aplica_retencion varchar2(2):=null;
    ln_tasa_capitaliza  number:=0;
    ln_tipo_persona     number:=0;
    ln_dias_plazo_r number:=0;
  BEGIN

    --mod el 8 de agosto del 2018 por mv. para sacar la base de calculo.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado la base de calculo de interes de plazo fijo...' || sqlerrm;
      ln_base_calculo:=0;
      return;
    end;  
    if ln_base_calculo<360 then 
       --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- La configuracion de la base de calculo de interes de plazo fijo es incorrecta: ' || ln_base_calculo;
       return;
    end if;
        ----mod 01/01/2022 aplica a 180 dias 
    begin
    select par_valor into ln_dias_plazo_r  from con_parametros 
    where par_modulo='PLZO_F' and par_codigo ='PLZO_3' and per_codigo = TO_CHAR(SYSDATE,'YYYY');
     exception when others then 
    --  pv_error:=('No existe parametrizado dias que se aplica retencion...');
      return;
    end; 
    
    begin
      select max(par_valor)
      into ln_tasa_capitaliza
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_2'; 
    exception when others then 
      ln_tasa_capitaliza:=0;
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado el % para capitalizaci?n..' || sqlerrm;
      return;
    end;      
    
        ----mod 01/01/2022 aplica a 180 dias 
    begin
    select par_valor into ln_dias_plazo_r  from con_parametros 
    where par_modulo='PLZO_F' and par_codigo ='PLZO_3' and per_codigo = TO_CHAR(SYSDATE,'YYYY');
     exception when others then 
   --   pv_error:=('No existe parametrizado dias que se aplica retencion...');
      return;
    end; 
    
    --verifica que tenga permisos para cambiar la tasa de interes
    begin
      SELECT CODIGO_USUARIO 
      INTO Pn_Permiso_Cambia_Int 
      FROM CAPTA_CERTDEP_PERM_CAMBIA_INT
      WHERE CODIGO_USUARIO = Pn_Codigo_Usuario
      AND CODIGO_EMPRESA = Pn_Codigo_Empresa;
    exception when no_data_found then
      Pn_Permiso_Cambia_Int:=0;
    end;

    --si es MENOR o igual a 360 dias O forma de pago de interes es mensual debe tener retencion
    IF Pv_Forma_pago_Interes IN('ME','VC') and Pn_Diasplazo < ln_dias_plazo_r THEN
      Pv_Tiene_Retencion := 'S';
      BEGIN      
          /*select 'N' INTO Pv_Tiene_Retencion
          From socios s
          where codigo_socio = Pn_Codigo_socio
          and tiene_finalidad_lucro='N'
          and sing_tipopersona=2
          and codigo_empresa = Pn_Codigo_Empresa;*/
          SELECT 'N' 
          INTO Pv_Tiene_Retencion
          FROM VIMACOOP.pers_personas p 
              left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
          WHERE p.codigo_persona    = Pn_Codigo_socio
          AND p.codigo_tipo_persona = 2
          AND pnn.finalidad_lucro   = 0;  
      EXCEPTION WHEN NO_DATA_FOUND THEN
        Pv_Tiene_Retencion := 'S';
      END;  
    ELSE 
      IF Pv_Forma_pago_Interes IN('ME','VC') AND Pn_Diasplazo >= ln_dias_plazo_r THEN
        ---OBTIENE EXLCUION DE RETENCION-----
        Ln_aplica_retencion := F_OBT_EXCLUSION_RETENCION(Pn_Codigo_socio,Pn_Codigo_Empresa); 
        IF Ln_aplica_retencion = 'S' THEN--SI APLICA RETENCION--
          Pv_Tiene_Retencion := 'S';
        ELSE 
          Pv_Tiene_Retencion := 'N';
        END IF;
      END IF;
    END IF;

     --- para obtener el valor de Certificados de Aportacion
    begin
      select round(nvl((Pn_Capital*(ln_tasa_capitaliza/100/ln_base_calculo)*Pn_Diasplazo),0),2)
      into Pn_Cert_Aportacion
      from dual; 
    exception when others then 
      Pn_Cert_Aportacion:=0;
      return;
    end; 
    
    --Valida si es persona juridica. --agregado 2l 22/02/2021
    if pn_codigo_socio <> 0 then      
      /*select sing_tipopersona
      into ln_tipo_persona
      From socios s
      where codigo_socio = Pn_Codigo_socio
      and codigo_empresa = Pn_Codigo_Empresa;*/    
      SELECT p.codigo_tipo_persona as sing_tipopersona
      INTO ln_tipo_persona
      FROM VIMACOOP.pers_personas p
         left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
      WHERE p.codigo_persona = pn_codigo_socio; 
      if ln_tipo_persona=2 then
          Pn_Cert_Aportacion:=0;
      end if;
    end if;
   
   IF Pn_Tipo_persona IS NULL THEN
       NULL;
     ELSE
       ln_tipo_persona := Pn_Tipo_persona;
     END IF;
    --
    --saco los parametros configurados para el certificado
    OPEN C_PARAMETROS FOR
       SELECT b.codigo_capta_vista,a.descripcion,
             (select c.tasa from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = ln_tipo_persona AND c.clase_poliza = 'N'
             ) tasa,
             (select c.periodicidad from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
              AND C.SING_TIPO_PERSONA  = ln_tipo_persona AND c.clase_poliza = 'N') periodicidad
       FROM   CONF_TIPOS_RUBROS_CAPTACIONES a, CONF_TIPOS_PRODUCTOS_CAPTA b
       WHERE  b.codigo_capta_vista = a.codigo_capta_vista
       AND    b.codigo_act_financiera = a.codigo_act_financiera
       AND    b.codigo_empresa = a.codigo_empresa
       AND    b.codigo_act_financiera= Pn_Codigo_act_financiera
       AND    b.codigo_tipo_cli = Pn_Codigo_Tipo_cli
       AND    b.codigo_producto = Pn_Codigo_Prod_Certificado
       AND    b.codigo_moneda = Pn_Codigo_moneda
       AND    b.codigo_empresa= Pn_Codigo_Empresa
       ORDER BY 1;

    --saco la tasa de interes de la configuracion
    begin
      select c.tasa-.5
      into Pn_Tasa_Interes 
      from CONF_INVERSION_RANGO_CALC_INT c
      where (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
      AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
      AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
      AND    c.codigo_capta_vista = 1
      AND    c.codigo_producto = Pn_Codigo_Prod_Certificado
      AND    c.codigo_act_financiera = Pn_Codigo_act_financiera
      AND    c.codigo_moneda = Pn_Codigo_moneda
      AND    c.codigo_empresa = Pn_Codigo_Empresa
      AND C.SING_TIPO_PERSONA  = ln_tipo_persona
      AND c.clase_poliza = 'N';
    exception when others then
      Pn_Tasa_Interes:=0;
    end; 
    
    --saco el procentaje o valor del impuesto a la renta
    begin
      select valor 
      into Ln_valor_ImpRenta 
      from CONF_INVERSIONES_OTROS_CARGOS
      where codigo_empresa = Pn_Codigo_Empresa
      and   codigo_producto = Pn_Codigo_Prod_Certificado
      and   codigo_tipo_cli = Pn_Codigo_Tipo_cli
      and   codigo_act_financiera = Pn_Codigo_act_financiera
      and   codigo_capta_vista    = 7;
    exception when others then
      Ln_valor_ImpRenta:=0;
    end;
  
    --varios calculos del certificado de deposito

    --CUANDO ES MAS o igual a 360 dias NO SE REALIZA LA RETENCION DEL 2% DEL IMP RENTA
    IF Pv_Tiene_Retencion='N' THEN
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pv_Tiene_Retencion := 'N';
      Pn_ret_impuestos := 0;
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0)- Pn_Cert_Aportacion,2);
    ELSE
      Pv_Tiene_Retencion := 'S';
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pn_ret_impuestos := ROUND(NVL(Pn_Interes,0) * NVL(Pn_Porcentaje_Imp_Renta,0) / 100,2);
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0) - NVL(Pn_ret_impuestos,0)- Pn_Cert_Aportacion,2);
    END IF;

    IF Pv_Forma_pago_Interes = 'ME' THEN
       Pn_Interes_Mensual:=ROUND((NVL(Pn_Interes,0)-NVL(Pn_ret_impuestos,0))/(NVL(Pn_Diasplazo,0)/30),2);
    ELSE
       Pn_Interes_Mensual := 0;
    END IF;


    Pd_fecha_Vencimiento := Pn_Diasplazo + trunc(sysdate);

    select RTRIM(LTRIM(to_char(Pd_fecha_Vencimiento, 'DAY','NLS_DATE_LANGUAGE=SPANISH')))
    into Pv_dia_vencimiento
    from dual;
  END P_CARGA_PARAMETROS_SIMULADORT;
  

  --=======================================================================
  --=======================================================================
  PROCEDURE P_GRABAR_DPF_TEMP_DESM(Pn_Codigo_Empresa          in number,
                                  Pn_Codigo_Sucursal         in number,
                                  Pn_Codigo_Agencia          in number,
                                  Pn_Codigo_Moneda           in number,
                                  Pn_Codigo_act_financiera   in number,
                                  Pn_Codigo_Prod_Certificado in number,
                                  Pn_Codigo_Tipo_cli         in number,
                                  Pn_Codigo_Socio            in number,
                                  Pn_Codigo_Producto         in number,
                                  Pn_Cuen_numero_Cuenta      in number,
                                  Pn_Codigo_Usuario          in number,
                                  Pn_Capital                 in number,
                                  Pn_Diasplazo               in number,
                                  Pn_Tasa_Interes            in number,
                                  Pn_tasa_int_parametro      in number,
                                  Pv_Tiene_Retencion         in varchar2,
                                  Pv_renovacion              in varchar2,
                                  Pv_Forma_pago_Interes      in varchar2,
                                  Pv_Host                    in varchar2,
                                  Pn_usuario_asesor          in number,
                                  Pn_Porcentaje_Imp_Renta    in number,
                                  Pv_tipo_beneficiario       in varchar2,
                                  Pn_codigo_excepcion        in number,
                                  Pv_observaciones_excepcion in varchar2,
                                  Pn_tipo_poliza             in number, --nueva, renovada, etc.
                                  pn_poliza_renovada         in number,
                                  pv_clase_poliza            in varchar2, --==N POLIZA NORMAL, D = POLIZA DESMATERIAZADO
                                  Pn_Codigo_Plazo            in out number,
                                  Pn_numero_certificado      in out number,
                                  Pv_Error                   out varchar2)
  IS
    Ln_valor_ImpRenta            number:=0;
    Ln_Interes_Mensual           number:=0;
    Ln_Interes                   number:=0;
    Ln_retencion_imp_renta       number:=0;
    Ln_total                     number:=0;
    Ld_fecha_Vencimiento         date:=null;
    ln_base_calculo              number:=0;
    lv_estado_pf                 varchar2(1):='D';
    lv_observac_autoriza         varchar2(200);
    lv_estado_autoriza           varchar2(1);
    ln_tipo_persona              number:=0;
    lv_es_financiera             varchar2(1):=null;
    Ln_codigo_sucursal           number:=pn_codigo_sucursal;
    Ln_cuen_saldo_disp           number:=0;
    -- Procedimiento que permite actualizar la secuencia de los plazos s
    -- de la tabla secuencias identificado con el codigo 8
    --Ln_codigo_plazo        number:=0;
  CURSOR c_secuencia_plazo IS
    SELECT secuencia FROM CONF_SECUENCIAS_SISTEMA
    WHERE  codigo_secuencia = 20 --secuencia de los plazos fijos desmaterializado
    AND    codigo_empresa = Pn_Codigo_Empresa
    FOR UPDATE OF secuencia;
    Ln_codigo_socio              number:=0;
  BEGIN
    
    if ln_codigo_sucursal is null then
      /*select codigo_sucursal 
      into Ln_codigo_sucursal
      from socios
      where codigo_socio=Pn_Codigo_Socio;*/
      SELECT ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
      INTO Ln_codigo_sucursal
      FROM VIMACOOP.pers_personas p
           left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
      WHERE p.codigo_persona = pn_codigo_socio;      
    end if;
  
     --Valida permisos
     p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                'C5_F_CAJ04_CD', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;
     --fin validacion permisos
         
    if Pn_tasa_int_parametro=0 then 
       pv_error:='No se puede realizar poliza con tasa de interes 0 en parametros..';
       return;
    end if;
    
    --verifica que plazo fijo tenga excepcion y el estado de la autorizacion
    begin
      select estado_autoriza, observac_autoriza
      into lv_estado_autoriza, lv_observac_autoriza
      from CAPTA_EXCEPCIONES_CERTIFICADOS
      where codigo_plazo=Pn_Codigo_Plazo;
    exception when no_data_found then 
      null;
    when others then
      Pv_Error:='Error al verificar si PF esta con excepciones.' || sqlerrm;
      return;
    end;
    
    --verifica que plazo fijo tenga excepcion y el estado de la autorizacion
    begin
      select estado_autoriza, observac_autoriza
      into lv_estado_autoriza, lv_observac_autoriza
      from CAPTA_EXCEPCIONES_CERTIFICADOS
      where codigo_plazo=Pn_Codigo_Plazo;
     
    exception when no_data_found then 
      null;
    when others then
      Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- Error al verificar si PF esta con excepciones..' || sqlerrm;
      return;
    end;
  
    --mod. 31/10/2018
    lv_estado_pf:='R';--==Se guarda en estado R = revision porque necesita la confirmacion del Bnaco central   
    
    --mod. el 23 de octubre MV.
   --solictado por Fredy arias 28-02-2024
    IF Pn_Tasa_Interes > 11 then 
       pv_error:='No se puede superar el 11% de la tasa de interes...';
       return;
    end if;
    
    --mod. el 23 de octubre MV.
   --solictado por Fredy arias 28-02-2024
    IF Pn_Tasa_Interes > 11 then 
      pv_error:='No se puede superar el 11% de la tasa de interes...'||Pn_Tasa_Interes;
      return;
    end if;
    --
    
    --mod el 8 de agosto del 2018 por mv.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado la base de calculo de interes de plazo fijo...' || sqlerrm;
      return;
    end;  
    if ln_base_calculo<360 then 
       Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- La configuracion de la base de calculo de interes de plazo fijo es incorrecta: ' || ln_base_calculo;
       return;
    end if;
    --===========================
    
    if nvl(Pn_Codigo_Plazo,0)=0 then 
        OPEN c_secuencia_plazo;
        
        FETCH c_secuencia_plazo 
        INTO Pn_Codigo_Plazo;
        
        UPDATE CONF_SECUENCIAS_SISTEMA SET secuencia = nvl(secuencia,0) + 1
        WHERE  codigo_secuencia = 20 --secuencia de los plazos fijos desmaterializado
        AND    codigo_empresa = Pn_Codigo_Empresa;
        
        CLOSE c_secuencia_plazo;

        --===========================
        --===========================
        --secuencia del numero de certificado solamente para cuando se realiza por app o web transaccional.
        --10/05/2022 Se pasa el mismo codigo del plazo porque no se van a imprimir.
        Pn_numero_certificado:=Pn_Codigo_Plazo;
        /*begin
          select nvl(min(numero_certificado),0)
          into  Pn_numero_certificado
          from  CAPTA_DET_CONTROLDOC_CERTDEP
          where codigo_sucursal_dest = Pn_Codigo_Sucursal
          and   codigo_empresa       = Pn_Codigo_Empresa
          and   estado               = 'P';
        exception when no_data_found then
          Pv_Error:=('No tiene asigando documentos de Certificado de Deposito.. Consulte a Contabilidad. Gracias.');
          return;
        end;
        if Pn_numero_certificado = 0 then
          Pv_Error:=('No tiene asigando documentos de Certificado de Deposito.. Consulte a Contabilidad. Gracias.');
          return;
        end if;*/
    else
        delete from CAPTA_CUENTAS_CERT_DEPOSITO
        where codigo_plazo=Pn_Codigo_Plazo
        and clase_poliza = 'D';
        
        delete from CAPTA_CERTDEP_OT_BENEFICIARIOS
        where codigo_plazo=Pn_Codigo_Plazo
        and clase_poliza = 'D';

        delete from capta_tabla_plazofijo 
        where codigo_plazo=Pn_Codigo_Plazo
        and clase_poliza = 'D';
        
        delete from capta_certificados_deposito
        where codigo_plazo=Pn_Codigo_Plazo
        and clase_poliza = 'D';

    end if;


    --===========================
    --saco el procentaje o valor del impuesto a la renta
    /*select valor 
    into Ln_valor_ImpRenta 
    from CONF_INVERSIONES_OTROS_CARGOS
    where codigo_empresa = Pn_Codigo_Empresa
    and   codigo_producto = Pn_Codigo_Prod_Certificado
    and   codigo_tipo_cli = Pn_Codigo_Tipo_cli
    and   codigo_act_financiera = Pn_Codigo_act_financiera
    and   codigo_capta_vista    = 7;*/

    --varios calculos del certificado de deposito

    --CUANDO ES MAS o igual a 360 dias NO SE REALIZA LA RETENCION DEL 2% DEL IMP RENTA

    Ln_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
    Ln_retencion_imp_renta := 0;
    Ln_total := ROUND(NVL(Pn_Capital,0) + NVL(Ln_Interes,0),2);
      
    IF Pv_Forma_pago_Interes = 'ME' THEN
       Ln_Interes_Mensual:=ROUND((NVL(Ln_Interes,0)-NVL(Ln_retencion_imp_renta,0))/(NVL(Pn_Diasplazo,0)/30),2);
    ELSE
       Ln_Interes_Mensual := 0;
    END IF;
    --===========================
    Ld_fecha_Vencimiento := Pn_Diasplazo + trunc(sysdate);

    begin
      insert into capta_certificados_deposito
      (codigo_plazo, codigo_sucursal, codigo_agencia, codigo_empresa,codigo_act_financiera,  codigo_producto, codigo_moneda, codigo_usuario,codigo_maquina, codigo_socio, codigo_tipo_cli, fecha_sis_liquida, capital,       
      tasa_interes, diasplazo, interes, total, fecha_captacion, fecha_vencimiento, fecha_sistema, forma_liquidacion, 
      codigo_transa_acred, concepto_transa_acred, estado, retencion_imp_renta, interes_mensual,forma_pago_interes, 
      bloqueado,numero_certificado,renovacion,tiene_retencion, codigo_usuario_asesor, porcentaje_impuesto_renta, codigo_movimiento,base_calculo,
      tipo_poliza, poliza_renovada, tipo_beneficiario,plataforma,tasa_capitaliza,valor_capitaliza,clase_poliza)
      VALUES (Pn_Codigo_Plazo, Pn_codigo_sucursal, Pn_codigo_agencia, Pn_codigo_empresa,
              Pn_codigo_act_financiera, Pn_Codigo_Prod_Certificado, Pn_codigo_moneda, Pn_codigo_usuario,
              Pv_Host, Pn_codigo_socio, Pn_codigo_tipo_cli, sysdate, Pn_capital,
              Pn_tasa_interes, Pn_diasplazo, Ln_interes, Ln_total, sysdate, Ld_fecha_Vencimiento, sysdate, null, null, null, lv_estado_pf,
              Ln_retencion_imp_renta,
              Ln_interes_mensual,
              Pv_forma_pago_interes,
              'N',
              Pn_numero_certificado,
              Pv_renovacion,Pv_tiene_retencion,Pn_usuario_asesor,
              Pn_Porcentaje_Imp_Renta,
              0, --codigo movimiento debito de ahorros 
              ln_base_calculo,
              Pn_tipo_poliza,
              pn_poliza_renovada,
              Pv_tipo_beneficiario,
              'VENTANILLA', nvl(0,0), 
              round((Pn_capital*(0/100/ln_base_calculo)*Pn_diasplazo),2),
              pv_clase_poliza);
    exception when others then
      Pv_Error := 'Error al guardar capta_certificados_deposito. '||sqlerrm;
      return;
    end;
    
    select nvl(cuen_saldo_disp,0) 
    into Ln_cuen_saldo_disp 
    from capta_cuentas_socios
    where codigo_producto=Pn_Codigo_Producto
    and cuen_numero_cuenta=Pn_Cuen_numero_Cuenta
    and codigo_empresa=Pn_Codigo_Empresa;

    begin
      insert into capta_cuentas_cert_deposito
      values (Pn_codigo_empresa, 1, Pn_codigo_tipo_cli, Pn_codigo_moneda,
              Pn_Codigo_Producto, Pn_codigo_plazo, Pn_cuen_numero_cuenta,
              Ln_cuen_saldo_disp, 1, 0, null,pv_clase_poliza);
    exception when others then
      Pv_Error := 'Error al grabar cuentas del certificado de deposito #: ' || Pn_Codigo_Plazo || ' Error: ' || sqlerrm;
      return;
    end;
    
    --bloquea el saldo de la cuenta.
    begin
      p_bloquea_valor_cuentas(pn_cuen_numero_cuenta,
                              1, --codigo_moneda,
                              pn_codigo_producto,
                              15, -- codigo de bloqueo
                              Pn_Capital,
                              pv_error);
    exception when others then 
      Pv_error:= Pv_error || '-Error al intentar bloquear la cuenta..' || sqlerrm;
      return; 
    end;
  END P_GRABAR_DPF_TEMP_DESM;
  
  --===================================================================
  --===================================================================
  PROCEDURE P_LISTA_DPF_DESMATERIALIZADO( Pn_Codigo_Empresa    in number,
                                          pv_tipo_busqueda     in varchar2,
                                          pv_param_varchar     in varchar2,
                                          pn_param_numeric     in number,
                                          pd_fecha_inicial     in date,
                                          pd_fecha_final       in date,
                                          pv_estado            in varchar2,            
                                          C_LISTA              out ref_cursor,
                                          pv_error             out varchar2)
  IS
  BEGIN
    if pv_tipo_busqueda = 'FE' then--Por fechas
      open C_LISTA for
       /*select cp.codigo_plazo, s.codigo_socio,s.codigo_identificacion, f_nombre_socio(s.codigo_socio) nombre_socio,
         cp.capital,cp.diasplazo, cp.tasa_interes, cp.interes, cp.total,
         cp.fecha_captacion, cp.fecha_vencimiento, cp.fecha_sistema,
         cp.codigo_act_financiera, cp.codigo_producto codigo_producto_cer, cp.numero_certificado,
         cd.codigo_producto codigo_producto_cuen, cd.cuen_numero_cuenta, cp.tiene_retencion, 
         cp.renovacion, cp.forma_pago_interes, cp.codigo_usuario_asesor, cp.porcentaje_impuesto_renta,
         cp.tipo_poliza, cp.poliza_renovada,
         (select case when count(*) = 1 then 'S' else 'N' end from CAPTA_DOCUMENTOS_FIRMADAS_DPF
          where codigo_plazo = cp.codigo_plazo
          and clase_poliza = cp.clase_poliza) firma_digital
       from capta_certificados_deposito cp,
            capta_cuentas_cert_deposito cd,
             socios s
       where cp.estado = pv_estado
       and cp.clase_poliza = 'D'
       and cp.codigo_plazo = cd.codigo_plazo
       and cp.codigo_empresa = Pn_Codigo_Empresa 
       and cp.codigo_socio = s.codigo_socio
       and trunc(cp.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
       order by cp.fecha_sistema;*/
        SELECT cp.codigo_plazo, 
               p.codigo_persona                 as codigo_socio, 
               p.codigo_tipo_identificacion     as codigo_identificacion, 
               f_nombre_socio(p.codigo_persona) as nombre_socio, 
               cp.capital, 
               cp.diasplazo, 
               cp.tasa_interes, 
               cp.interes, 
               cp.total, 
               cp.fecha_captacion, 
               cp.fecha_vencimiento, 
               cp.fecha_sistema,
               cp.codigo_act_financiera, 
               cp.codigo_producto as codigo_producto_cer, 
               cp.numero_certificado,
               cd.codigo_producto as codigo_producto_cuen, 
               cd.cuen_numero_cuenta, 
               cp.tiene_retencion, 
               cp.renovacion, 
               cp.forma_pago_interes, 
               cp.codigo_usuario_asesor, 
               cp.porcentaje_impuesto_renta,
               cp.tipo_poliza, 
               cp.poliza_renovada,
             
             ( select case when count(*) = 1 then 'S' else 'N' end 
               from capta_documentos_firmadas_dpf
               where codigo_plazo = cp.codigo_plazo
               and clase_poliza   = cp.clase_poliza 
             ) as firma_digital
                 
        FROM capta_certificados_deposito cp
            inner join capta_cuentas_cert_deposito cd on  cd.codigo_plazo = cp.codigo_plazo
            inner join VIMACOOP.pers_personas p on p.codigo_persona = cp.codigo_socio
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE cp.estado     = pv_estado
        AND cp.clase_poliza = 'D'
        AND trunc(cp.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
        ORDER BY cp.fecha_sistema;       
    end if;
    
    if pv_tipo_busqueda = 'SN' then -- Por el nombre del socio
      open C_LISTA for
       /*select * from (
       select cp.codigo_plazo, s.codigo_socio,s.codigo_identificacion, f_nombre_socio(s.codigo_socio) nombre_socio,
         cp.capital,cp.diasplazo, cp.tasa_interes, cp.interes, cp.total,
         cp.fecha_captacion, cp.fecha_vencimiento, cp.fecha_sistema,
         cp.codigo_act_financiera, cp.codigo_producto codigo_producto_cer, cp.numero_certificado,
         cd.codigo_producto codigo_producto_cuen, cd.cuen_numero_cuenta, cp.tiene_retencion, 
         cp.renovacion, cp.forma_pago_interes, cp.codigo_usuario_asesor, cp.porcentaje_impuesto_renta,
         cp.tipo_poliza, cp.poliza_renovada,
         (select case when count(*) = 1 then 'S' else 'N' end from CAPTA_DOCUMENTOS_FIRMADAS_DPF
          where codigo_plazo = cp.codigo_plazo
          and clase_poliza = cp.clase_poliza) firma_digital
       from capta_certificados_deposito cp,
            capta_cuentas_cert_deposito cd,
             socios s
       where cp.estado = pv_estado
       and cp.clase_poliza = 'D'
       and cp.codigo_plazo = cd.codigo_plazo
       and cp.codigo_empresa = Pn_Codigo_Empresa 
       and cp.codigo_socio = s.codigo_socio
       order by cp.fecha_sistema) tab where  upper(nombre_socio) like '%'||upper(pv_param_varchar)||'%';*/
       SELECT * 
       FROM 
           ( select cp.codigo_plazo, p.codigo_persona as codigo_socio, p.codigo_tipo_identificacion as codigo_identificacion, 
                    f_nombre_socio(p.codigo_persona) as nombre_socio, cp.capital, cp.diasplazo, cp.tasa_interes, 
                    cp.interes, cp.total, cp.fecha_captacion, cp.fecha_vencimiento, cp.fecha_sistema,
                    cp.codigo_act_financiera, cp.codigo_producto as codigo_producto_cer, cp.numero_certificado,
                    cd.codigo_producto as codigo_producto_cuen, cd.cuen_numero_cuenta, cp.tiene_retencion, 
                    cp.renovacion, cp.forma_pago_interes, cp.codigo_usuario_asesor, cp.porcentaje_impuesto_renta,
                    cp.tipo_poliza, cp.poliza_renovada,
                    ( select case when count(*) = 1 then 'S' 
                             else 'N' end 
                      from capta_documentos_firmadas_dpf
                      where codigo_plazo = cp.codigo_plazo
                      and clase_poliza   = cp.clase_poliza ) as firma_digital
             from capta_certificados_deposito cp
                inner join capta_cuentas_cert_deposito cd on  cd.codigo_plazo = cp.codigo_plazo
                inner join VIMACOOP.pers_personas p on p.codigo_persona = cp.codigo_socio
                left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
             where cp.estado = pv_estado
             and cp.clase_poliza = 'D'
             order by cp.fecha_sistema
           ) TAB 
       WHERE UPPER(nombre_socio) LIKE '%'||UPPER(pv_param_varchar)||'%';          
    end if;
    
    if pv_tipo_busqueda = 'SC' then -- Por el codigo del socio
      open C_LISTA for
       /*select * from (
       select cp.codigo_plazo, s.codigo_socio,s.codigo_identificacion, f_nombre_socio(s.codigo_socio) nombre_socio,
         cp.capital,cp.diasplazo, cp.tasa_interes, cp.interes, cp.total,
         cp.fecha_captacion, cp.fecha_vencimiento, cp.fecha_sistema,
         cp.codigo_act_financiera, cp.codigo_producto codigo_producto_cer, cp.numero_certificado,
         cd.codigo_producto codigo_producto_cuen, cd.cuen_numero_cuenta, cp.tiene_retencion, 
         cp.renovacion, cp.forma_pago_interes, cp.codigo_usuario_asesor, cp.porcentaje_impuesto_renta,
         cp.tipo_poliza, cp.poliza_renovada,
         (select case when count(*) = 1 then 'S' else 'N' end from CAPTA_DOCUMENTOS_FIRMADAS_DPF
          where codigo_plazo = cp.codigo_plazo
          and clase_poliza = cp.clase_poliza) firma_digital
       from capta_certificados_deposito cp,
            capta_cuentas_cert_deposito cd,
             socios s
       where cp.estado = pv_estado
       and cp.clase_poliza = 'D'
       and cp.codigo_plazo = cd.codigo_plazo
       and cp.codigo_empresa = Pn_Codigo_Empresa 
       and cp.codigo_socio = s.codigo_socio
       order by cp.fecha_sistema) tab where  codigo_socio = pn_param_numeric;*/
       SELECT * 
       FROM 
           ( select cp.codigo_plazo, p.codigo_persona as codigo_socio, p.codigo_tipo_identificacion as codigo_identificacion, 
                    f_nombre_socio(p.codigo_persona) as nombre_socio, cp.capital, cp.diasplazo, cp.tasa_interes, 
                    cp.interes, cp.total, cp.fecha_captacion, cp.fecha_vencimiento, cp.fecha_sistema,
                    cp.codigo_act_financiera, cp.codigo_producto as codigo_producto_cer, cp.numero_certificado,
                    cd.codigo_producto as codigo_producto_cuen, cd.cuen_numero_cuenta, cp.tiene_retencion, 
                    cp.renovacion, cp.forma_pago_interes, cp.codigo_usuario_asesor, cp.porcentaje_impuesto_renta,
                    cp.tipo_poliza, cp.poliza_renovada,
                    ( select case when count(*) = 1 then 'S' 
                             else 'N' end 
                      from capta_documentos_firmadas_dpf
                      where codigo_plazo = cp.codigo_plazo
                      and clase_poliza   = cp.clase_poliza ) as firma_digital
             from capta_certificados_deposito cp
                inner join capta_cuentas_cert_deposito cd on  cd.codigo_plazo = cp.codigo_plazo
                inner join VIMACOOP.pers_personas p on p.codigo_persona = cp.codigo_socio 
                left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
             where cp.estado = pv_estado
             and cp.clase_poliza = 'D'
             order by cp.fecha_sistema
           ) TAB 
       WHERE codigo_socio = pn_param_numeric;       
    end if;
    
    if pv_tipo_busqueda = 'SI' then -- Por cedula del socio
      open C_LISTA for
       /*select * from (
       select cp.codigo_plazo, s.codigo_socio,s.codigo_identificacion,s.mcli_numero_id, f_nombre_socio(s.codigo_socio) nombre_socio,
         cp.capital,cp.diasplazo, cp.tasa_interes, cp.interes, cp.total,
         cp.fecha_captacion, cp.fecha_vencimiento, cp.fecha_sistema,
         cp.codigo_act_financiera, cp.codigo_producto codigo_producto_cer, cp.numero_certificado,
         cd.codigo_producto codigo_producto_cuen, cd.cuen_numero_cuenta, cp.tiene_retencion, 
         cp.renovacion, cp.forma_pago_interes, cp.codigo_usuario_asesor, cp.porcentaje_impuesto_renta,
         cp.tipo_poliza, cp.poliza_renovada,
         (select case when count(*) = 1 then 'S' else 'N' end from CAPTA_DOCUMENTOS_FIRMADAS_DPF
          where codigo_plazo = cp.codigo_plazo
          and clase_poliza = cp.clase_poliza) firma_digital
       from capta_certificados_deposito cp,
            capta_cuentas_cert_deposito cd,
             socios s
       where cp.estado = pv_estado
       and cp.clase_poliza = 'D'
       and cp.codigo_plazo = cd.codigo_plazo
       and cp.codigo_empresa = Pn_Codigo_Empresa 
       and cp.codigo_socio = s.codigo_socio
       order by cp.fecha_sistema) tab where  mcli_numero_id = pv_param_varchar;*/
       SELECT * 
       FROM 
           ( select cp.codigo_plazo, p.codigo_persona as codigo_socio, p.codigo_tipo_identificacion as codigo_identificacion, 
                    p.numero_identificacion as mcli_numero_id, f_nombre_socio(p.codigo_persona) as nombre_socio, cp.capital, cp.diasplazo, cp.tasa_interes, 
                    cp.interes, cp.total, cp.fecha_captacion, cp.fecha_vencimiento, cp.fecha_sistema,
                    cp.codigo_act_financiera, cp.codigo_producto as codigo_producto_cer, cp.numero_certificado,
                    cd.codigo_producto as codigo_producto_cuen, cd.cuen_numero_cuenta, cp.tiene_retencion, 
                    cp.renovacion, cp.forma_pago_interes, cp.codigo_usuario_asesor, cp.porcentaje_impuesto_renta,
                    cp.tipo_poliza, cp.poliza_renovada,
                    ( select case when count(*) = 1 then 'S' 
                             else 'N' end 
                      from capta_documentos_firmadas_dpf
                      where codigo_plazo = cp.codigo_plazo
                      and clase_poliza   = cp.clase_poliza ) as firma_digital
             from capta_certificados_deposito cp
                inner join capta_cuentas_cert_deposito cd on  cd.codigo_plazo = cp.codigo_plazo
                inner join VIMACOOP.pers_personas p on p.codigo_persona = cp.codigo_socio
                left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
             where cp.estado = pv_estado
             and cp.clase_poliza = 'D'
             order by cp.fecha_sistema
           ) TAB 
       WHERE mcli_numero_id = pv_param_varchar;        
    end if;
    
    if pv_tipo_busqueda = 'CP' then -- Por el codigo de Plazo
      open C_LISTA for
       /*select cp.codigo_plazo, s.codigo_socio,s.codigo_identificacion, f_nombre_socio(s.codigo_socio) nombre_socio,
         cp.capital,cp.diasplazo, cp.tasa_interes, cp.interes, cp.total,
         cp.fecha_captacion, cp.fecha_vencimiento, cp.fecha_sistema,
         cp.codigo_act_financiera, cp.codigo_producto codigo_producto_cer, cp.numero_certificado,
         cd.codigo_producto codigo_producto_cuen, cd.cuen_numero_cuenta, cp.tiene_retencion, 
         cp.renovacion, cp.forma_pago_interes, cp.codigo_usuario_asesor, cp.porcentaje_impuesto_renta,
         cp.tipo_poliza, cp.poliza_renovada,
         (select case when count(*) = 1 then 'S' else 'N' end from CAPTA_DOCUMENTOS_FIRMADAS_DPF
          where codigo_plazo = cp.codigo_plazo
          and clase_poliza = cp.clase_poliza) firma_digital
       from capta_certificados_deposito cp,
            capta_cuentas_cert_deposito cd,
             socios s
       where cp.estado = pv_estado
       and cp.clase_poliza = 'D'
       and cp.codigo_plazo = cd.codigo_plazo
       and cp.codigo_empresa = Pn_Codigo_Empresa 
       and cp.codigo_socio = s.codigo_socio
       and cp.codigo_plazo = pn_param_numeric
       order by cp.fecha_sistema;*/
       SELECT cp.codigo_plazo, p.codigo_persona as codigo_socio, p.codigo_tipo_identificacion as codigo_identificacion, 
              f_nombre_socio(p.codigo_persona) as nombre_socio, cp.capital, cp.diasplazo, cp.tasa_interes, 
              cp.interes, cp.total, cp.fecha_captacion, cp.fecha_vencimiento, cp.fecha_sistema,
              cp.codigo_act_financiera, cp.codigo_producto as codigo_producto_cer, cp.numero_certificado,
              cd.codigo_producto as codigo_producto_cuen, cd.cuen_numero_cuenta, cp.tiene_retencion, 
              cp.renovacion, cp.forma_pago_interes, cp.codigo_usuario_asesor, cp.porcentaje_impuesto_renta,
              cp.tipo_poliza, cp.poliza_renovada,
              ( select case when count(*) = 1 then 'S' 
                       else 'N' end 
                from capta_documentos_firmadas_dpf
                where codigo_plazo = cp.codigo_plazo
                and clase_poliza   = cp.clase_poliza ) as firma_digital
       FROM capta_certificados_deposito cp
          inner join capta_cuentas_cert_deposito cd on  cd.codigo_plazo = cp.codigo_plazo
          inner join VIMACOOP.pers_personas p on p.codigo_persona = cp.codigo_socio
          left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
          left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
       WHERE cp.estado = pv_estado
       AND cp.clase_poliza = 'D'
       AND cp.codigo_plazo = pn_param_numeric       
       ORDER BY cp.fecha_sistema;       
       
    end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de obtener la informacion: ' || sqlerrm;
  END P_LISTA_DPF_DESMATERIALIZADO;

  --===================================================================
  --===================================================================
  PROCEDURE P_CONFIRMAR_NEGAR_DPF_DESMA(pn_codigo_plazo      in number,
                                        pv_observaciones     in varchar2,
                                        pn_codigo_sucursal   in number,
                                        pn_codigo_agencia    in number,
                                        pn_codigo_empresa    in number,
                                        pv_codigo_maquina    in varchar2,
                                        pn_codigo_usuario    in number,
                                        pv_estado            in varchar2,
                                        pv_error             out varchar2)
  IS
    --lv_estado     varchar2(1);
    ln_cuen_numero_cuenta   number:=0; 
    ln_codigo_producto      number:=0; 
    ln_capital              number(16,2):=0;
  BEGIN
    if pv_estado = 'N' then--==DPF Negado
      begin 
        select codigo_producto, cuen_numero_cuenta
        into  ln_codigo_producto, ln_cuen_numero_cuenta
        from capta_cuentas_cert_deposito cd
        where cd.codigo_plazo = pn_codigo_plazo
        and cd.clase_poliza = 'D';
      exception when others then
        pv_error:='Error al momento de obtener la cuenta del DPF: ' || sqlerrm;
        return;
      end;
        
      begin
        select capital
        into ln_capital
        from capta_certificados_deposito cd
        where cd.codigo_plazo = pn_codigo_plazo
        and cd.clase_poliza = 'D';
      exception when others then
        pv_error:='Error al momento de obtener los datos del DPF: ' || sqlerrm;
        return;
      end;
      
      begin
        update capta_certificados_deposito cd
        set cd.estado = pv_estado
        where cd.codigo_plazo = pn_codigo_plazo
        and cd.clase_poliza = 'D';
      exception when others then
        pv_error:='Error al momento de actualizar el estado DPF Dematerializado: ' || sqlerrm;
        return;
      end;
      
      --==Desbloqueamos el saldo
      begin
        /*P_DESBLOQUEA_CTA(ln_cuen_numero_cuenta,
                         ln_codigo_producto,
                         ln_Capital, --valor desbloqueo
                         12, --   in number, --si viene 0 desbloquea todos los motivos
                         pv_error);*/
                         
        PK_TRANSACCIONES.P_GRABA_BLOQ_DESBLOQ ( 'D',--Pv_Bloqueo_Desbloq    IN     varchar2, --B=BLOQUEO, D=DESBLOQUEO
                                                ln_Capital,--Pn_Valor_Bloq_Desbloq  IN     NUMBER,
                                                12,--Pn_Codigo_Bloq_Desbloq IN     number,
                                                ln_cuen_numero_cuenta,--Pn_NumeroCuenta        IN     NUMBER,
                                                ln_codigo_producto,--Pn_Codigo_producto     IN     NUMBER,
                                                1,--Pn_Codigo_moneda       IN     NUMBER,
                                                1,--Pn_Tipo_cliente        IN     NUMBER,
                                                1,--Pn_Codigo_Empresa      IN     NUMBER,
                                                pn_codigo_usuario,--Pn_CodigoUsuario       IN     NUMBER,
                                                pv_error        --out    varchar2
                                                );                 
      exception when others then
        pv_error:='Negado: '|| pv_error || 'Error al momento de desbloquear el saldo: ' || sqlerrm;
        return;
      end;      
    end if;
    
    /*if pv_estado = 'P' then
      lv_estado:='A';--==Aprobado
    else
      lv_estado:=pv_estado;
    end if;*/
    
    begin
      insert into CAPTA_AUDI_DPF_DEMATERIALZADO
      values(pn_codigo_plazo,--    NUMBER(15) not null,
            pv_observaciones,--   VARCHAR2(500),
            pn_codigo_sucursal,-- NUMBER(4) not null,
            pn_codigo_agencia,--  NUMBER(4) not null,
            pn_codigo_empresa,--  NUMBER(4) not null,
            pv_codigo_maquina,--  VARCHAR2(200),
            pn_codigo_usuario,--  NUMBER(5) not null,
            pv_estado,--         VARCHAR2(1),
            sysdate --fecha_sistema   DATE
            );
    exception when others then
      pv_error:='Error al momento de guardar la informacion DPF Dematerializado: ' || sqlerrm;
      return;
    end;
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de guardar la informacion: ' || sqlerrm;
  END P_CONFIRMAR_NEGAR_DPF_DESMA;

 --===========================
 --===========================
  PROCEDURE P_DATOS_IMPRESION_DFP_DESMA(pn_codigo_socio       in number,
                                        pn_codigo_empresa     in number,
                                        pn_codigo_plazo       in number,
                                        pn_codigo_usu_firma   in number,
                                        C_DATOS_SOCIO         out ref_cursor,
                                        C_DATOS_COOP          out ref_cursor,
                                        pv_error              out varchar2)
  IS
    ln_codigo_socio_gerente    number:=91;
    ln_codigo_socio_autoriza   number:=0;--1718
    ln_cuen_numero_cuenta      number:=0;
    lv_ciudad                  varchar2(50):=null;
  BEGIN
    if pn_codigo_usu_firma <> -1 then
      begin
        /*select codigo_socio
        into ln_codigo_socio_autoriza 
        from socios
        where mcli_numero_id =( 
        select trim(usu_cedula) from sifv_usuarios_sistema
        where codigo_usuario = pn_codigo_usu_firma);*/
        select p.codigo_persona
        into ln_codigo_socio_autoriza 
        from VIMACOOP.pers_personas p
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        where p.numero_identificacion =( 
        select trim(usu_cedula) from sifv_usuarios_sistema
        where codigo_usuario = pn_codigo_usu_firma);        
      exception when others then
        ln_codigo_socio_autoriza:=0;
      end;
      
      if ln_codigo_socio_autoriza = 0 then
        pv_error:='No existe la informacion de la persona que autoriza.';
        return;
      end if;
    end if;
       
    begin
      select cuen_numero_cuenta
      into ln_cuen_numero_cuenta
      from CAPTA_CUENTAS_CERT_DEPOSITO
      where codigo_plazo = pn_codigo_plazo
      and clase_poliza = 'D';
    exception when others then
      ln_cuen_numero_cuenta:=0;
    end;
    
    begin
      select su.ciudad
      into lv_ciudad 
      from CAPTA_CERTIFICADOS_DEPOSITO cd,
           sifv_sucursales su
      where cd.codigo_plazo = pn_codigo_plazo
      and cd.clase_poliza = 'D'
      and cd.codigo_sucursal = su.codigo_sucursal;
   
    exception when others then
      lv_ciudad:=null;
    end;
    
    OPEN C_DATOS_SOCIO FOR
      /*SELECT s.codigo_identificacion, s.mcli_numero_id,f_nombre_socio(s.codigo_socio) nombre_socio,
      codigo_estado_civil, (F_DESCRIPCION_ESTADO_CIVIL(s.codigo_socio))estado_civil, F_CODIGO_DACTILAR(s.mcli_numero_id) codigo_dactilar,
      (select mcli_apellidos || ' ' || mcli_nombres nombres_conyuge 
       from socios_datos_conyuges
       where codigo_socio = s.codigo_socio) nombres_conyuge,
       ln_cuen_numero_cuenta cuen_numero_cuenta,
      s.email,nc.numero numero_celular,so.mcli_telefonos,MCLI_LUGAR_DIR, so.mcli_calle_prin || ' ' || so.mcli_calle_secu || ' ' || so.mcli_numerocasa direccion_socio,
      (select descripcion from sifv_pais where codigo_pais=to_number(substr(MCLI_LUGAR_DIR,1,2))) pais,
      (select descripcion from sifv_provincia where codigo_pais=to_number(substr(MCLI_LUGAR_DIR,1,2)) and codigo_provincia=to_number(substr(MCLI_LUGAR_DIR,3,2))) provincia,
      (select descripcion from sifv_ciudades where codigo_pais=to_number(substr(MCLI_LUGAR_DIR,1,2)) and codigo_provincia=to_number(substr(MCLI_LUGAR_DIR,3,2))
      and codigo_ciudad=to_number(substr(MCLI_LUGAR_DIR,5,2))) ciudad, so.mcli_calle_prin, so.mcli_calle_secu, so.mcli_numerocasa,
      
       Case when s.sing_tipopersona = 1 then
        case when  (select substr(nat.sing_lugnaci,1,2) 
                    from  socios_solisoc_pers_natural nat
                    where nat.codigo_socio =s.codigo_socio
                    ) = '01' 
             then 'ECU' 
        else 
          (select nacionalidad from sifv_pais where codigo_pais = 
            (select nat.sing_lugnaci 
              from  socios_solisoc_pers_natural nat
              where nat.codigo_socio =s.codigo_socio
             )
            )
        end
        else null 
        end nacionalidad,
      
      s.codigo_profesion,(select descripcion from socios_profesiones where codigo_profesion = s.codigo_profesion) descripcion_profesion
      
      from socios_direcciones so, 
           socios s, 
           socios_numeros_cel nc 
      where so.codigo_socio=pn_codigo_socio
      and so.codigo_socio = s.codigo_socio
      and nc.codigo_socio = so.codigo_socio
      and nc.num_reg=1
      and fecha_ingreso =
      (select max(fecha_ingreso) from SOCIOS_DIRECCIONES where codigo_socio=so.codigo_socio) and num_registro=1;*/
          SELECT vs.codigo_identificacion, 
                 vs.mcli_numero_id,
                 f_nombre_socio(vs.codigo_socio) nombre_socio,
                 vs.codigo_estado_civil, 
                 vs.estado_civil, 
                 F_CODIGO_DACTILAR(vs.mcli_numero_id)        as codigo_dactilar,
                 vs.apellidos_cony|| ' ' ||vs.nombre_cony    as nombres_conyuge,
                 ln_cuen_numero_cuenta as cuen_numero_cuenta,
                 vs.email,
                 vs.NUMERO_CELULAR_SOCIO as numero_celular,
                 vs.mcli_telef_dir       as mcli_telefonos,
                 vs.codigo_lugar_dir     as MCLI_LUGAR_DIR, 
                 vs.mcli_calle_prin|| ' ' ||vs.mcli_calle_secu|| ' ' ||vs.mcli_numerocasa as direccion_socio,
                 
               ( select vsd.pais      from vsociosdirecciones vsd where vsd.codigo_socio = vs.CODIGO_SOCIO) as pais,
               ( select vsd.provincia from vsociosdirecciones vsd where vsd.codigo_socio = vs.CODIGO_SOCIO) as provincia,
               ( select vsd.ciudad    from vsociosdirecciones vsd where vsd.codigo_socio = vs.CODIGO_SOCIO) as ciudad,

                 vs.mcli_calle_prin    as mcli_calle_prin,
                 vs.mcli_calle_secu    as mcli_calle_secu, 
                 vs.mcli_numerocasa    as mcli_numerocasa,
                 vs.nacionalidad_socio as nacionalidad,
                 vs.codigo_profesion,
                 vs.nombre_profesion   as descripcion_profesion
                
          from v_datos_socios vs
          where vs.codigo_socio = pn_codigo_socio;
      
        OPEN C_DATOS_COOP FOR 
      /*select 'COOPERATIVA DE AHORRO Y  CREDITO ' || se.nombre nombre_cooperativa,se.ruc, f_nombre_socio(ln_codigo_socio_gerente) nombre_representante,
             (select s.mcli_numero_id from socios s where s.codigo_socio = ln_codigo_socio_gerente) mcli_numero_id,
             se.direccion, 
             (select sc.descripcion from sifv_ciudades sc  
             where sc.codigo_pais = se.codigo_pais 
             and sc.codigo_provincia = se.codigo_provincia 
             and sc.codigo_ciudad = se.codigo_ciudad) ciudad,
             se.telefono,
             (select nc.numero from socios_numeros_cel nc 
              where nc.codigo_socio = ln_codigo_socio_gerente
              and nc.num_reg=1) numero_celular, 
            (select s.email from socios s where s.codigo_socio = ln_codigo_socio_gerente) email,
            (select nc.numero from socios_numeros_cel nc where nc.codigo_socio = ln_codigo_socio_autoriza and nc.num_reg=1)numero_cel_autoriza,
            (select so.mcli_telefonos from socios_direcciones so where fecha_ingreso =(select max(fecha_ingreso) from SOCIOS_DIRECCIONES where codigo_socio=ln_codigo_socio_autoriza) 
                                                                                       and codigo_socio = ln_codigo_socio_autoriza
                                                                                       and num_registro=1)numero_tel_autoriza,
            f_nombre_socio(ln_codigo_socio_autoriza) persona_autoriza,
            (select email from socios where codigo_socio= ln_codigo_socio_autoriza)email_autoriza,
            lv_ciudad ciudad_realiza_dpf
      from sifv_empresas  se
      where codigo_empresa = pn_codigo_empresa;*/
        select 'COOPERATIVA DE AHORRO Y  CREDITO ' || se.nombre nombre_cooperativa,
               se.ruc, 
               f_nombre_socio(ln_codigo_socio_gerente) as nombre_representante,
             ( select p.numero_identificacion
               from VIMACOOP.pers_personas p
                   left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona 
               where p.codigo_persona = ln_codigo_socio_gerente
             ) as mcli_numero_id,
               se.direccion, 
             ( select vsd.ciudad 
               from vsociosdirecciones vsd 
               where vsd.codigo_socio = ln_codigo_socio_gerente
             ) as ciudad,
               se.telefono,
             ( select vs.NUMERO_CELULAR_SOCIO from v_datos_socios vs
               where vs.codigo_socio = ln_codigo_socio_gerente
             ) as numero_celular, 
             ( select vs.EMAIL from v_datos_socios vs
               where vs.codigo_socio = ln_codigo_socio_gerente
             ) as email,
             ( select vs.NUMERO_CELULAR_SOCIO from v_datos_socios vs
               where vs.codigo_socio = ln_codigo_socio_autoriza 
             ) as numero_cel_autoriza,
             ( select vs.mcli_telef_dir from v_datos_socios vs
               where vs.codigo_socio = ln_codigo_socio_autoriza
             ) as numero_tel_autoriza,
               f_nombre_socio(ln_codigo_socio_autoriza) as persona_autoriza,
             ( select vs.EMAIL from v_datos_socios vs
               where vs.codigo_socio = ln_codigo_socio_autoriza
             ) as email_autoriza,
               lv_ciudad as ciudad_realiza_dpf
        from sifv_empresas se
        where codigo_empresa = pn_codigo_empresa;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de obtener los datos para la impresion: ' || sqlerrm;
  END P_DATOS_IMPRESION_DFP_DESMA;

 --===========================
 --===========================
  PROCEDURE P_GENERA_REP_DFP_DESMA(pv_tipo_reporte       in varchar2,
                                   pn_codigo_empresa     in number,
                                   pd_fecha_inicial      in date,
                                   pd_fecha_final        in date,
                                   C_DATOS         out ref_cursor,
                                   pv_error              out varchar2)
  IS
    ln_codigo_socio_gerente    number:=91;
  BEGIN
    if pv_tipo_reporte = 'R1' then --FORMULARIO REGISTRO DE NEGOCIACIONES PARA EMISORES
      OPEN C_DATOS FOR
       /*select se.nombre casa_valores,'CERTIFICA DE DEPOSITO' tipo_valor,cd.capital monto_negociado, 
               cd.diasplazo plazo_dias,cd.tasa_interes,cd.fecha_vencimiento,''num_liq_bolsa,
               f_nombre_socio(s.codigo_socio) beneficiario_final, cd.interes valor_interes,
               cd.codigo_plazo, cd.clase_poliza 
        from capta_certificados_deposito cd,
             sifv_empresas se,
             socios s
        where trunc(cd.fecha_captacion) between pd_fecha_inicial and pd_fecha_final
        and cd.estado = 'R'        
        and cd.clase_poliza = 'D'
        and cd.codigo_empresa = se.codigo_empresa
        and cd.codigo_socio = s.codigo_socio
        and cd.codigo_plazo not in(select codigo_plazo from CAPTA_REPORTES_DET_FIMA_DPF)
        order by cd.fecha_captacion;*/
        select se.nombre casa_valores,'CERTIFICA DE DEPOSITO' tipo_valor,cd.capital monto_negociado, 
               cd.diasplazo plazo_dias,cd.tasa_interes,cd.fecha_vencimiento,''num_liq_bolsa,
               f_nombre_socio(p.codigo_persona) as beneficiario_final, cd.interes valor_interes,
               cd.codigo_plazo, cd.clase_poliza 
        from capta_certificados_deposito cd
             inner join sifv_empresas se on se.codigo_empresa = cd.codigo_empresa
             inner join VIMACOOP.Pers_Personas p on p.codigo_persona = cd.codigo_socio
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.Pers_Personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        where trunc(cd.fecha_captacion) between pd_fecha_inicial and pd_fecha_final
        and cd.estado = 'R'        
        and cd.clase_poliza = 'D'
        and cd.codigo_plazo not in(select codigo_plazo from CAPTA_REPORTES_DET_FIMA_DPF)
        order by cd.fecha_captacion;        
    end if;
    
    if pv_tipo_reporte = 'R2' then--ARCHIVO PARA CARGA MASIVA DE SUBCUENTAS DE VALOR
      OPEN C_DATOS FOR 
        /*select s.email,
             (select numero
            from socios_numeros_cel
            where codigo_socio=s.codigo_socio
            and codigo_empresa=1
            and rownum=1) celular,
            decode(s.codigo_identificacion ,'C','CEDULA', 'R','RUC', 'P', 'PASAPORTE') tipo_id,
            
            (select substr(s.nacionalidad,0,2) 
            from sifv_pais s
            where codigo_pais=to_number(substr((select MCLI_LUGAR_DIR from socios_direcciones where codigo_socio = s.codigo_socio and rownum =1),1,2))) pais,
            
            
            (s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat) apellidos,
            
            (select descripcion 
            from sifv_ciudades where codigo_pais=to_number(substr((select MCLI_LUGAR_DIR from socios_direcciones where codigo_socio = s.codigo_socio and rownum =1),1,2)) 
            and codigo_provincia=to_number(substr((select MCLI_LUGAR_DIR from socios_direcciones where codigo_socio = s.codigo_socio and rownum =1),3,2))
            and codigo_ciudad=to_number(substr((select MCLI_LUGAR_DIR from socios_direcciones where codigo_socio = s.codigo_socio and rownum =1),5,2)))ciudad,
            
            (select sd.mcli_calle_prin || ' ' || sd.mcli_calle_secu || ' ' || sd.mcli_numerocasa from socios_direcciones sd where codigo_socio = s.codigo_socio and rownum=1) direccion, 
            
            (case when s.codigo_estado_civil=1 then 'CASADO(A)' 
              when s.codigo_estado_civil=2 then 'SOLTERO(A)'
              when s.codigo_estado_civil=3 then 'DIVORCIADO(A)'
              when s.codigo_estado_civil=4 then 'VIUDO(A)'
              when s.codigo_estado_civil=5 then 'UNION LIBRE' ELSE 'NO DEFINIDO' END) estado_civil,
            
            s.mcli_numero_id numero_identificacion, 
            
            s.mcli_nombres nombres,
            
            --f_nombre_socio(s.codigo_socio) nombres,
            
            (select d.mcli_telefonos 
            from SOCIOS_DIRECCIONES d
            where codigo_socio=s.codigo_socio
            and  codigo_empresa=1
            and rownum=1) telefono,
            
            (case when s.codigo_estado_civil=1 then (select dc.mcli_apellidos || ' ' || dc.mcli_nombres from socios_datos_conyuges dc where dc.codigo_socio = s.codigo_socio)
              when s.codigo_estado_civil=5 then (select dc.mcli_apellidos || ' ' || dc.mcli_nombres from socios_datos_conyuges dc where dc.codigo_socio = s.codigo_socio) ELSE '' END) conyuge,
            'AHORROS' tipo_cuenta_capital,
            (select cuen_numero_cuenta 
              from CAPTA_CUENTAS_CERT_DEPOSITO
              where codigo_plazo = cd.codigo_plazo
              and clase_poliza = 'D') numero_cuenta_bancaria_capital,--cuenta seleccionada en el dpf
            '366' codigo_casa_valores,
            '257' codigo_institucion_financiera,
            '101' codigo_tipo_sub_cuenta,
            (select cuen_numero_cuenta 
              from CAPTA_CUENTAS_CERT_DEPOSITO
              where codigo_plazo = cd.codigo_plazo
              and clase_poliza = 'D') numero_cuenta_bancaria_interes,--cuenta seleccionada en el dpf
            'AHORROS' tipo_cuenta_interes
      from capta_certificados_deposito cd,
           socios s
      where trunc(cd.fecha_captacion) between pd_fecha_inicial and pd_fecha_final
      and cd.estado = 'R'
      and cd.clase_poliza = 'D'
      and cd.codigo_empresa = pn_codigo_empresa
      and cd.codigo_socio = s.codigo_socio
      order by cd.fecha_captacion;*/
      select vs.email,
             vs.NUMERO_CELULAR_SOCIO as celular,
             decode(vs.codigo_identificacion ,'C','CEDULA', 'R','RUC', 'P', 'PASAPORTE') tipo_id,
            ( select vsd.pais      
              from vsociosdirecciones vsd 
              where vsd.codigo_socio = vs.CODIGO_SOCIO) as pais,    
              vs.apellidos,

            ( select vsd.ciudad      
              from vsociosdirecciones vsd 
              where vsd.codigo_socio = vs.CODIGO_SOCIO) as ciudad, 

              vs.mcli_calle_prin|| ' ' ||vs.mcli_calle_secu|| ' ' ||vs.mcli_numerocasa as direccion, 
              vs.ESTADO_CIVIL,   
              vs.MCLI_NUMERO_ID as numero_identificacion, 
              vs.nombres,
      --f_nombre_socio(s.codigo_socio) nombres,
              vs.mcli_telef_dir as telefono,
              vs.apellidos_cony||' '||vs.nombre_cony as conyuge,
              'AHORROS' tipo_cuenta_capital,
            (select cuen_numero_cuenta 
            from CAPTA_CUENTAS_CERT_DEPOSITO
            where codigo_plazo = cd.codigo_plazo
            and clase_poliza = 'D') numero_cuenta_bancaria_capital,--cuenta seleccionada en el dpf
            '366' codigo_casa_valores,
            '257' codigo_institucion_financiera,
            '101' codigo_tipo_sub_cuenta,
            (select cuen_numero_cuenta 
            from CAPTA_CUENTAS_CERT_DEPOSITO
            where codigo_plazo = cd.codigo_plazo
            and clase_poliza = 'D') numero_cuenta_bancaria_interes,--cuenta seleccionada en el dpf
            'AHORROS' tipo_cuenta_interes
      from capta_certificados_deposito cd,
           v_datos_socios vs --socios s
      where trunc(cd.fecha_captacion) between pd_fecha_inicial and pd_fecha_final
      and cd.estado         = 'R'
      and cd.clase_poliza   = 'D'
      and cd.codigo_empresa = pn_codigo_empresa
      and cd.codigo_socio   = vs.codigo_socio
      order by cd.fecha_captacion;      
    end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de obtener los datos para el reporte: ' || sqlerrm;
  END P_GENERA_REP_DFP_DESMA;

  --===========================
  PROCEDURE P_LISTA_USUARIOS_FIRMAS(pv_tipo_busqueda    in varchar2,
                                    pn_codigo_usuario   in number,
                                    pv_codigo_opcion    in varchar2,
                                    C_LISTA             out ref_cursor,
                                    pv_error            out varchar2)
  IS
  BEGIN
    if pv_tipo_busqueda = 'US' then--Lista los usuarios
      open C_LISTA for
        select fd.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombre_usuario
        from cred_firmas_acta fd,
             SIFV_USUARIOS_SISTEMA us
        where fd.codigo_usuario = us.codigo_usuario
        and fd.codigo_usuario in (70,11,208,753,13, 621)
        and fd.estado = 'A'
        order by fd.codigo_usuario;
    end if;
    
    if pv_tipo_busqueda = 'FI' then--Obtenemos la firma 
      open C_LISTA for
         select * from cred_firmas_acta
         where codigo_usuario = pn_codigo_usuario
         and estado = 'A';
    end if;
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error: Usuarios Firmas: ' || sqlerrm;
  END P_LISTA_USUARIOS_FIRMAS;    

  --===========================
  --===========================
  PROCEDURE P_GUARDA_DOC_FIRMADOS_DPF(pn_codigo_plazo         in number,
                                      pv_clase_poliza         in varchar2,
                                      pc_documento            in clob,
                                      pn_usu_firma            in number,
                                      pn_codigo_empresa       in number,
                                      pn_codigo_sucursal      in number,
                                      pn_codigo_agencia       in number,
                                      pn_codigo_usuario       in number,
                                      pv_nombre_maquina       in varchar2,
                                      pv_observaciones        in varchar2,
                                      pv_error                out varchar2)
  IS
    ln_id        number:=0;
  BEGIN
    select nvl(max(id),0)+1 
    into ln_id
    from CAPTA_DOCUMENTOS_FIRMADAS_DPF;
    
    insert into CAPTA_DOCUMENTOS_FIRMADAS_DPF
    values(pn_codigo_plazo,--    NUMBER(15) not null,
           pv_clase_poliza,--    VARCHAR2(1) not null,
           pc_documento,--       CLOB,
           pn_usu_firma,--       NUMBER(5),
           pn_codigo_empresa,--  NUMBER(4),
           pn_codigo_sucursal,-- NUMBER(4),
           pn_codigo_agencia,--  NUMBER(4),
           pn_codigo_usuario,--  NUMBER(5) not null,
           pv_nombre_maquina,--  VARCHAR2(100),
           sysdate,--fecha_sistema   DATE,
           pv_observaciones,--   VARCHAR2(500),
           ln_id --              NUMBER not null
           );
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error al momento de guardar los documentos firmados: ' || sqlerrm;
  END P_GUARDA_DOC_FIRMADOS_DPF;    

  --===========================
  --===========================
  PROCEDURE P_RECUPERA_DPF_FIRMADOS(pn_codigo_plazo    in varchar2,
                                    pv_clase_poliza    in varchar2,
                                    C_DOCUMENTO        out ref_cursor,
                                    pv_error           out varchar2)
  IS
  BEGIN
    OPEN C_DOCUMENTO FOR 
      select * from CAPTA_DOCUMENTOS_FIRMADAS_DPF
      where codigo_plazo = pn_codigo_plazo
      and clase_poliza = pv_clase_poliza;
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error: Documento firmados: ' || sqlerrm;
  END P_RECUPERA_DPF_FIRMADOS;    

  --===========================
  --===========================
  PROCEDURE P_GUARDA_REP_CAB_FIRMADOS_DPF(pv_accion                 in varchar2,
                                      pv_codigo_reporte         in varchar2,
                                      pv_descripcion_reporte    in varchar2,
                                      pn_usu_firma              in number,
                                      pv_observaciones          in varchar2,
                                      pn_codigo_empresa         in number,
                                      pn_codigo_sucursal        in number,
                                      pn_codigo_agencia         in number,
                                      pn_codigo_usuario         in number,
                                      pv_nombre_maquina         in varchar2,
                                      pv_estado                 in varchar2,
                                      pc_documento              in clob,
                                      pn_secuencia_rep          in out number,
                                      pv_error                  out varchar2)
  IS
    ln_secuencia_rep      number:=0;
  BEGIN
    
    if pv_accion = 'GRABAR' then
      select nvl(max(secuencia_rep),0) + 1
      into ln_secuencia_rep 
      from CAPTA_REPORTES_CAB_FIMA_DPF;
      
      begin
        insert into CAPTA_REPORTES_CAB_FIMA_DPF
        values( ln_secuencia_rep,--       NUMBER not null,
                pv_codigo_reporte,--      VARCHAR2(2),
                pv_descripcion_reporte,-- VARCHAR2(100),
                pn_usu_firma,--           NUMBER(5),
                pv_observaciones,--       VARCHAR2(500),
                sysdate,--fecha_sistema       DATE,
                pn_codigo_empresa,--      NUMBER(4),
                pn_codigo_sucursal,--     NUMBER(4),
                pn_codigo_agencia,--      NUMBER(4),
                pn_codigo_usuario,--      NUMBER(5),
                pv_nombre_maquina,--      VARCHAR2(100),
                pv_estado,--              VARCHAR2(1),
                pc_documento --           CLOB
              );
              
        pn_secuencia_rep:=ln_secuencia_rep;
      exception when others then
        pv_error:='Error al momento de guardar la cabecera del reporte: ' || sqlerrm;
        return;
      end;
    end if;
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error General: guardar la cabecera del reporte: ' || sqlerrm;
  END P_GUARDA_REP_CAB_FIRMADOS_DPF;    

  --===========================
  --===========================
  PROCEDURE P_GUARDA_REP_DET_FIRMADOS_DPF(pn_secuencia_rep     in number,
                                          pn_codigo_plazo      in number,
                                          pv_clase_poliza      in varchar2,
                                          pv_error             out varchar2)
  IS
  BEGIN
    insert into CAPTA_REPORTES_DET_FIMA_DPF
    values( pn_secuencia_rep,-- NUMBER,
            pn_codigo_plazo,--  NUMBER(15),
            pv_clase_poliza --  VARCHAR2(1)
          );
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error General DETALLE: guardar la cabecera del reporte: ' || sqlerrm;
  END P_GUARDA_REP_DET_FIRMADOS_DPF;    

  --===========================
  --===========================
  PROCEDURE P_LISTA_REP_FIRMADOS_DPF(pv_tipo_busqueda      in varchar2,
                                     pn_secuencia_rep      in number,
                                     pd_fehca_inicial      in date,
                                     pd_fecha_final        in date,
                                     C_LISTA               out ref_cursor,
                                     pv_error              out varchar2)
  IS
  BEGIN
    if pv_tipo_busqueda = 'CAB' then
      OPEN C_LISTA FOR
        select dpf.secuencia_rep, dpf.codigo_reporte, dpf.descripcion_reporte,
               dpf.usu_firma, f_nombre_usuario(dpf.usu_firma) nombre_usu_firma,
               dpf.fecha_sistema, dpf.codigo_usuario, f_nombre_usuario(dpf.codigo_usuario) nombre_usuario,
               dpf.codigo_sucursal,f_nombre_sucursal(dpf.codigo_sucursal) nombre_sucursal,
               dpf.documento 
        from CAPTA_REPORTES_CAB_FIMA_DPF dpf
        where trunc(fecha_sistema) between pd_fehca_inicial and pd_fecha_final
        order by fecha_sistema;
    end if;
    
    if pv_tipo_busqueda = 'DET' then
      OPEN C_LISTA FOR
        /*select se.nombre casa_valores,'CERTIFICA DE DEPOSITO' tipo_valor,cd.capital monto_negociado, 
                 cd.diasplazo plazo_dias,cd.tasa_interes,cd.fecha_vencimiento,''num_liq_bolsa,
                 f_nombre_socio(s.codigo_socio) beneficiario_final, cd.interes valor_interes,
                 cd.codigo_plazo, cd.clase_poliza 
          from capta_certificados_deposito cd,
               sifv_empresas se,
               socios s,
               CAPTA_REPORTES_DET_FIMA_DPF det
          where cd.codigo_plazo = det.codigo_plazo
          and det.secuencia_rep = pn_secuencia_rep
          and cd.clase_poliza = 'D'
          and cd.codigo_empresa = se.codigo_empresa
          and cd.codigo_socio = s.codigo_socio
          order by cd.fecha_captacion;*/
          select se.nombre casa_valores,'CERTIFICA DE DEPOSITO' tipo_valor, cd.capital monto_negociado, 
                 cd.diasplazo plazo_dias,cd.tasa_interes,cd.fecha_vencimiento,''num_liq_bolsa,
                 f_nombre_socio(p.codigo_persona) beneficiario_final, cd.interes valor_interes,
                 cd.codigo_plazo, cd.clase_poliza 
          from capta_certificados_deposito cd
               inner join sifv_empresas se on se.codigo_empresa = cd.codigo_empresa
               inner join sifv_empresas se on se.codigo_empresa = cd.codigo_empresa 
               inner join capta_reportes_det_fima_dpf det on det.codigo_plazo =cd.codigo_plazo
               inner join VIMACOOP.pers_personas p on p.codigo_persona = cd.codigo_socio
               left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
               left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
          where det.secuencia_rep = pn_secuencia_rep
          and   cd.clase_poliza   = 'D'
          order by cd.fecha_captacion;          
    end if;
    
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error General DETALLE: guardar la cabecera del reporte: ' || sqlerrm;
  END P_LISTA_REP_FIRMADOS_DPF;    
 
 
 
 -----------------------------------------------------------------------
 -----------------------------------------------------------------------
 PROCEDURE P_OBTIENE_CUENTAS_ID_CODIGO(Pn_Codigo_Empresa in number,
                              Pn_Codigo_moneda  in  number,
                              Pv_CodigoOrIDSocio    in varchar2,
                              Pn_codigo_usuario in number,
                              Pv_Error          out varchar2,
                              C_CUENTAS         out ref_cursor,
                              C_INFO_SOCIO      out ref_cursor)
  IS
       ln_existe_cuentas      number:=0;
       ln_existe_polizas_ant  number:=0;
       lv_Identificacion      varchar2(20);
       ln_tipo_poliza         number:=0;
       ln_usuario_asesor      number:=0;
       ln_CodigoSocio         number:=0;
  BEGIN
      begin
         /*select codigo_socio into ln_CodigoSocio
        from socios 
        where codigo_socio=To_number(Pv_CodigoOrIDSocio,'9999999999') or mcli_numero_id = Pv_CodigoOrIDSocio;*/
        SELECT p.codigo_persona
        INTO  ln_CodigoSocio
        FROM VIMACOOP.pers_personas p
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.codigo_persona = To_number(Pv_CodigoOrIDSocio,'9999999999') or p.numero_identificacion = Pv_CodigoOrIDSocio;

      exception when others then
        pv_error:='Verifique que la información ingresada sea correcta y corresponda a una persona natural.';
        return;
      end; 
      
      if ln_CodigoSocio=Pn_codigo_usuario then
        pv_error:='Error no se puede cesionar a si mismo...';
        return;
      end if; 
  
      ---Valida que existan cuentas del socio
      begin
        SELECT count(*)
        into ln_existe_cuentas
        FROM   CAPTA_CUENTAS_SOCIOS
        WHERE  codigo_socio          = ln_CodigoSocio
        AND     codigo_estado        <> 2 --cerrada
        AND    codigo_producto       = 1  --saca solo ahorros a la vista
        AND    codigo_act_financiera = 1
        AND    codigo_tipo_cli       = 1
        AND    codigo_moneda         = Pn_Codigo_moneda
        AND    codigo_empresa        = Pn_Codigo_Empresa;
      exception when others then
        pv_error:='Error al momento de verificar las cuentas del socio: ' || sqlerrm;
        return;
      end;  
      
      if ln_existe_cuentas=0 then 
         Pv_Error:=('No existen cuentas asignadas al socio o sus Cuentas estan en estado Inactivas..');
         return;
      end if;
            
      OPEN C_CUENTAS FOR
        /*SELECT c.codigo_producto,c.cuen_numero_cuenta,c.cuen_nombre,c.cuen_nombre_bene,c.cuen_saldo_disp,
        (SELECT sing_tipopersona FROM socios WHERE codigo_socio=ln_CodigoSocio) AS sing_tipopersona,
        p.descripcion as nombre_producto
        FROM   CAPTA_CUENTAS_SOCIOS c, conf_productos p
        WHERE  c.codigo_socio          = ln_CodigoSocio
        AND    c.codigo_estado       <> 2 -- cuenta cerrada
        AND    c.codigo_producto       = 1  --saca solo ahorros a la vista
        AND    c.codigo_act_financiera = 1
        AND    c.codigo_tipo_cli       = 1
        AND    c.codigo_moneda         = Pn_Codigo_moneda
        AND    c.codigo_empresa        = Pn_Codigo_Empresa
        and p.codigo_producto=c.codigo_producto
        and p.codigo_act_financiera=c.codigo_act_financiera
        and p.estado='A';*/
        
        SELECT c.codigo_producto,
               c.cuen_numero_cuenta,
               c.cuen_nombre,
               c.cuen_nombre_bene,
               c.cuen_saldo_disp,
             ( select vs.sing_tipopersona
               from v_datos_socios vs
               where vs.codigo_socio = ln_codigosocio 
             ) as sing_tipopersona,
               p.descripcion as nombre_producto
        FROM   capta_cuentas_socios c, conf_productos p
        WHERE  c.codigo_socio          = ln_CodigoSocio
        AND    c.codigo_estado        <> 2 -- cuenta cerrada
        AND    c.codigo_producto       = 1 --saca solo ahorros a la vista
        AND    c.codigo_act_financiera = 1
        AND    c.codigo_tipo_cli       = 1
        AND    c.codigo_moneda         = Pn_Codigo_moneda
        AND    c.codigo_empresa        = Pn_Codigo_Empresa
        and    p.codigo_producto       = c.codigo_producto
        and    p.codigo_act_financiera = c.codigo_act_financiera
        and    p.estado='A';        
        
         --valida si es renovacion o poliza nueva.
      begin 
        select count(*) 
        into ln_existe_polizas_ant
        from capta_transacciones_tn where 
        trunc(movi_fecha_transa) between trunc(sysdate-90) and trunc(sysdate)
        and codigo_producto||codigo_transaccion||codigo_concepto in (
        SELECT codigo_producto||codigo_transaccion||codigo_concepto
        FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
        WHERE ID_TRANSA IN (13)
        and codigo_producto=1
        ) and cuen_numero_cuenta in  
        (select cuen_numero_cuenta from capta_cuentas_socios where codigo_socio=ln_CodigoSocio and codigo_producto=1)
        and codigo_producto=1
        AND trim(movi_numero_comprob) NOT IN (select POLIZA_RENOVADA from CAPTA_POLIZAS_RENOVADAS);     
      exception when others then
        Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_OBTIENE_CENTAS- Error al tratara de obtener el estado de poliza..' || SQLERRM;
        RETURN;
      end;
      
        if ln_existe_polizas_ant=0 then
         ln_tipo_poliza:=1; --NUEVA
         --verifica si tiene asesor de la poliza desde el pre ingreso de socios.
         begin
           /*select max(codigo_usuario)
           into pn_usuario_asesor
           from SOCIOS_PERSONAS_NO_ACEPTADOS
           where num_identificacion=Pv_Identificacion
           and tipo_operacion='INVERSION';*/
           select max(gps.codigo_usuario)
           into ln_usuario_asesor
           from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
           where sna.num_identificacion=lv_Identificacion
           and sna.num_identificacion = gps.num_identificacion
           and gps.tipo_operacion='INVERSION';             
             
           if ln_usuario_asesor is null then 
              ln_usuario_asesor:=Pn_codigo_usuario;
           end if;
         exception when others then 
           ln_usuario_asesor:=Pn_codigo_usuario;
         end;
      else
         ln_tipo_poliza:=2;  --RENOVADA
         ln_usuario_asesor:=Pn_codigo_usuario;
      end if;
        
        
      OPEN C_INFO_SOCIO FOR
        /*SELECT ln_CodigoSocio codigo_socio, CASE WHEN SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ELSE MCLI_RAZON_SOCIAL END NOMBRES,MCLI_NUMERO_ID,
        NVL(ES_FINANCIERA,'N') ES_FINANCIERA,email, ln_tipo_poliza tipo_poliza, ln_usuario_asesor usuario_asesor
        from SOCIOS
        WHERE   codigo_empresa = Pn_Codigo_Empresa
        AND CODIGO_SOCIO=ln_CodigoSocio;*/
        select ln_codigosocio as codigo_socio, 
               case when p.codigo_tipo_persona= 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
               else pnn.razon_social 
               end nombres,

               p.numero_identificacion as mcli_numero_id,
               case when pnn.tipo_sociedad = 4 then 'S' else 'N' end es_financiera,

             ( select correo_electronico from VIMACOOP.Pers_Correos_Electronicos
               where codigo_persona = p.codigo_persona
               and   Principal      = 1
               and   Estado         = 1
             ) as email, 
               ln_tipo_poliza    as tipo_poliza, 
               ln_usuario_asesor as usuario_asesor
        from VIMACOOP.pers_personas p
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        where p.codigo_persona = ln_codigosocio;  

  /*SELECT MCLI_NUMERO_ID
        INTO lv_Identificacion
        from SOCIOS
        WHERE   codigo_empresa = Pn_Codigo_Empresa
        AND CODIGO_SOCIO=ln_CodigoSocio;*/
        SELECT p.numero_identificacion
        INTO lv_Identificacion
        FROM VIMACOOP.pers_personas p
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.codigo_persona = ln_CodigoSocio;
           
  END P_OBTIENE_CUENTAS_ID_CODIGO;




----------------------------------------------------------------------------------
----------------------------------------------------------------------------------
PROCEDURE P_SOLICITUD_CESION_CERTIFICADO( Pn_Codigo_Empresa     in number,
                                  Pn_codigo_Sucursal    in number,
                                  Pn_Codigo_Agencia     in number,
                                  Pn_Codigo_Plazo       in number,
                                  Pv_TipoComprador      in varchar2,
                                  Pn_Codigo_socio       in number,
                                  Pv_nombres            in varchar2,
                                  Pv_identificacion     in varchar2,
                                  Pn_cuen_numero_cuenta in number,
                                  Pn_Codigo_Usuario_cesante     in number,
                                  Pv_Direccion          in varchar2,
                                  Pv_Telefono           in varchar2,
                                  Pv_plataforma         in varchar2,
                                  Pv_id_dispositivo     in varchar2,
                                  Pv_Error              out varchar2)
   IS
   ln_codigo_solicitud number:=0;
   ln_verifica_existencia number:=0;
   BEGIN
     
     select count (*)  into ln_verifica_existencia
     from CAPTA_DEPCERT_SOLICITUD_CESION 
     where Codigo_Empresa=Pn_Codigo_Empresa 
     and Codigo_Plazo=Pn_Codigo_Plazo
     and Codigo_Usuario_cesante=Pn_Codigo_Usuario_cesante
        and trunc(fechaventa)=to_char(cast(sysdate as date),'DD-MM-YYYY')
     and estado='N';
     
     if ln_verifica_existencia>0 then
         Pv_Error:='Ya existe una solicitud de cesion pendiente de aprobacion... ';
         return;
      end if;
     
     select NVL(max(codigo_solicitud_cesion),0)+1 into ln_codigo_solicitud
      from CAPTA_DEPCERT_SOLICITUD_CESION;
      
     BEGIN
          insert into CAPTA_DEPCERT_SOLICITUD_CESION 
          values(ln_codigo_solicitud,
                 Pn_Codigo_Empresa,
                 Pn_codigo_Sucursal,
                 Pn_Codigo_Agencia,
                 Pn_Codigo_Plazo,
                 Pv_TipoComprador,
                 Pn_Codigo_socio,
                 Pv_nombres,
                 Pv_identificacion,
                 Pn_cuen_numero_cuenta,
                 Pn_Codigo_Usuario_cesante,
                 Pv_Direccion,
                 Pv_Telefono,
                 SYSDATE,
                 Pv_plataforma,
                 Pv_id_dispositivo,
                 'N',
                 null);
        EXCEPTION WHEN OTHERS THEN
          Pv_Error:='Error al insertar el registro.. '||sqlerrm;
        END;
     END P_SOLICITUD_CESION_CERTIFICADO;  

    
 
 ---------------------------------------------------------------------------------
 ---------------------------------------------------------------------------------   
 PROCEDURE P_OBTIENE_SOLICITUDES_CESION(Pn_Codigo_Empresa in number,
                              Pn_codigo_socio in number,
                              Pv_estado     in varchar2,
                              Pv_Error          out varchar2,
                              C_SOLICITUDES         out ref_cursor)
  IS
  BEGIN
       
    OPEN C_SOLICITUDES FOR
      /*select s.codigo_solicitud_cesion, CASE WHEN socio.SING_TIPOPERSONA=1 THEN socio.MCLI_APELLIDO_PAT||' '||socio.MCLI_APELLIDO_MAT||' '||socio.MCLI_NOMBRES ELSE socio.MCLI_RAZON_SOCIAL END cesante_nombre,
    socio.MCLI_NUMERO_ID cesante_id,
    CASE WHEN scesionario.SING_TIPOPERSONA=1 THEN scesionario.MCLI_APELLIDO_PAT||' '||scesionario.MCLI_APELLIDO_MAT||' '||scesionario.MCLI_NOMBRES ELSE scesionario.MCLI_RAZON_SOCIAL END cesionario_nombre,
    scesionario.MCLI_NUMERO_ID cesionario_id,
    
    dpf.total-(select nvl(sum(interes_acreditado),0) from caja_registra_pago_interes where codigo_plazo=s.codigo_plazo) total,
    dpf.fecha_vencimiento as fechaventa,
    --s.fechaventa,
     s.cuen_numero_cuenta, s.codigo_plazo

    from capta_depcert_solicitud_cesion s
    inner join socios socio on s.codigo_usuario_cesante=socio.codigo_socio
    inner join socios scesionario on s.codigo_socio=scesionario.codigo_socio
    inner join CAPTA_CERTIFICADOS_DEPOSITO dpf on dpf.codigo_plazo=s.codigo_plazo 
    

    where s.codigo_empresa=Pn_Codigo_Empresa
    and s.estado=Pv_estado
    and trunc(fechaventa)=to_char(cast(sysdate as date),'DD-MM-YYYY')
    and s.codigo_socio=Pn_codigo_socio;*/
    select s.codigo_solicitud_cesion, 
           case when p.codigo_tipo_persona=1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
           else pnn.razon_social
           end as cesante_nombre,
           
           p.numero_identificacion as cesante_id,
           case when pses.codigo_tipo_persona =1 then pnses.apellido_paterno||' '||pnses.apellido_materno||' '||pnses.nombres
           else pnnses.razon_social
           end as cesionario_nombre,
           
           pses.numero_identificacion as cesionario_id,
        
           dpf.total-(select nvl(sum(interes_acreditado),0) 
                      from caja_registra_pago_interes 
                      where codigo_plazo = s.codigo_plazo ) as total,
           dpf.fecha_vencimiento as fechaventa,
           s.cuen_numero_cuenta, 
           s.codigo_plazo

    FROM capta_depcert_solicitud_cesion s
        inner join VIMACOOP.pers_personas p on p.codigo_persona = s.codigo_usuario_cesante
        left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
        left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        inner join VIMACOOP.pers_personas pses on pses.codigo_persona = s.codigo_socio
        left  join VIMACOOP.pers_personas_naturales pnses on pnses.codigo_persona = pses.codigo_persona
        left  join VIMACOOP.pers_personas_no_naturales pnnses on pnnses.codigo_persona = pses.codigo_persona
        left join capta_certificados_deposito dpf on dpf.codigo_plazo = s.codigo_plazo 
    WHERE s.codigo_empresa   = pn_codigo_empresa
    AND   s.estado           = pv_estado
    AND   trunc(fechaventa)  = to_char(cast(sysdate as date),'DD-MM-YYYY')
    AND   s.codigo_socio     = pn_codigo_socio;    
  
  END P_OBTIENE_SOLICITUDES_CESION;  
 
 
 
 ---------------------------------------------------------------------------------
 ---------------------------------------------------------------------------------  
 PROCEDURE P_AUTORIZA_CESION_CERTIFICADO( Pn_Codigo_Solicitud in number,
                                  Pn_Codigo_Socio    in number,
                                  Pv_plataforma         in varchar2,
                                  Pv_id_dispositivo     in varchar2,
                                  Pv_Error              out varchar2)
   IS
   ln_verifica_estado varchar2(2):='';
   BEGIN
     
     select estado into ln_verifica_estado
     from CAPTA_DEPCERT_SOLICITUD_CESION 
     where codigo_solicitud_cesion=Pn_Codigo_Solicitud;
     
     if ln_verifica_estado!='N' then
         Pv_Error:='Solicitud no encontrada.';
         return;
      end if;
  
      
     BEGIN
       Pv_Error:='No se genero cesion...';
       for c in (  SELECT * FROM CAPTA_DEPCERT_SOLICITUD_CESION
                    where codigo_solicitud_cesion=Pn_Codigo_Solicitud
                    and codigo_socio= Pn_Codigo_Socio
                    and estado = 'N')
        loop
               
         P_CESION_CERTIFICADO( c.codigo_empresa,
                                  c.codigo_sucursal,
                                  c.codigo_agencia,
                                  c.codigo_plazo,
                                  c.tipocomprador,
                                  c.codigo_socio,
                                  c.nombres,
                                  c.identificacion,
                                  c.cuen_numero_cuenta,
                                  3,
                                  c.direccion,
                                  c.telefono,
                                  c.fechaventa,
                                  Pv_Error);
          if Pv_Error = '' or Pv_Error is null then
            update CAPTA_DEPCERT_SOLICITUD_CESION set estado='A', fechaaprobacion=SYSDATE
            where codigo_solicitud_cesion=Pn_Codigo_Solicitud
                    and codigo_socio= Pn_Codigo_Socio
                    and estado = 'N';
          end if;
        END LOOP;

      EXCEPTION WHEN OTHERS THEN
        Pv_Error:='Error al autorizar cesion... '||sqlerrm;
      END;
  END P_AUTORIZA_CESION_CERTIFICADO;  
 
 
 
 ---------------------------------------------------------------------------------
 ---------------------------------------------------------------------------------  
 PROCEDURE P_OBTIENE_CESION_IMPRESION( Pn_Codigo_Empresa     in number,
                                  Pn_Codigo_Plazo       in number,                       
                                  Pv_Error              out varchar2,
                                  C_SOLICITUDES         out ref_cursor)

  IS
  BEGIN
     
   OPEN C_SOLICITUDES FOR
      /*select t.codigo_plazo,t.codigo_socio cesionariocodigo,t.num_identificacion cesionarioid, s.codigo_socio cesantecodigo, s.mcli_numero_id cesanteid, t.fecha_sistema
      from CAPTA_TRANSFERENCIA_CERTDEP t, CAPTA_CERTIFICADOS_DEPOSITO c 
      left join socios s on s.codigo_socio=c.codigo_socio
      where t.codigo_plazo=c.codigo_plazo
      and t.codigo_plazo=Pn_Codigo_Plazo
      and t.codigo_empresa=Pn_Codigo_Empresa;*/
      SELECT t.codigo_plazo,
             t.codigo_socio          as cesionariocodigo,
             t.num_identificacion    as cesionarioid, 
             p.codigo_persona        as cesantecodigo, 
             p.numero_identificacion as cesanteid, 
             t.fecha_sistema
      FROM capta_transferencia_certdep t
           inner join capta_certificados_deposito c on c.codigo_plazo = t.codigo_plazo
           inner join VIMACOOP.pers_personas p on p.codigo_persona = c.codigo_socio
           left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
      WHERE t.codigo_plazo   = pn_codigo_plazo
      AND   t.codigo_empresa = Pn_Codigo_Empresa;        
  END P_OBTIENE_CESION_IMPRESION;  

 
 
 ---------------------------------------------------------------------------------
 ---------------------------------------------------------------------------------  
   PROCEDURE P_CARGA_PARAMETROS_SIMULADOR_SMART( Pn_Codigo_moneda           in number, 
                                Pn_Codigo_act_financiera   in number,
                                Pn_Codigo_Empresa          in number,
                                Pn_Codigo_Prod_Certificado in number,
                                Pn_Codigo_Tipo_cli         in number,
                                Pn_Codigo_Usuario          in number,
                                Pn_Capital                 in number,
                                Pn_Diasplazo               in number,
                                Pv_Forma_pago_Interes      in varchar2,
                                Pn_Porcentaje_Imp_Renta    in number,
                                Pn_Codigo_socio            in number,
                                C_PARAMETROS               out ref_cursor,
                                Pn_Permiso_Cambia_Int      out number,
                                Pv_Tiene_Retencion         out varchar2,
                                Pn_Tasa_Interes            out number,
                                Pn_Interes                 out number,
                                Pn_Interes_Mensual         out number,
                                Pn_ret_impuestos           out number,
                                Pn_total                   out number,
                                Pd_fecha_Vencimiento       out date,
                                Pv_dia_vencimiento         out varchar2,
                                Pn_Cert_Aportacion         out number
                                )
  IS
    Ln_valor_ImpRenta   number:=0;
    ln_base_calculo     number:=0;
    Ln_aplica_retencion varchar2(2):=null;
    ln_tasa_capitaliza  number:=0;
    ln_tipo_persona     number:=1;
    ln_dias_plazo_r     number:=0;
  BEGIN

    --mod el 8 de agosto del 2018 por mv. para sacar la base de calculo.
    begin
      select max(par_valor)
      into ln_base_calculo
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_1'; 
    exception when others then 
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado la base de calculo de interes de plazo fijo...' || sqlerrm;
      ln_base_calculo:=0;
      return;
    end;  
    if ln_base_calculo<360 then 
       --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- La configuracion de la base de calculo de interes de plazo fijo es incorrecta: ' || ln_base_calculo;
       return;
    end if;
    
    begin
      select max(par_valor)
      into ln_tasa_capitaliza
      from con_parametros where par_modulo='PLZO_F' AND PAR_CODIGO='PLZO_2'; 
    exception when others then 
      ln_tasa_capitaliza:=0;
      --Pv_Error:='-PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR- No existe configurado el % para capitalizaci?n..' || sqlerrm;
      return;
    end;
    
        ----mod 01/01/2022 aplica a 180 dias 
    begin
    select par_valor into ln_dias_plazo_r  from con_parametros 
    where par_modulo='PLZO_F' and par_codigo ='PLZO_3' and per_codigo = TO_CHAR(SYSDATE,'YYYY');
     exception when others then 
      --pv_error:=('No existe parametrizado dias que se aplica retencion...');
      return;
    end; 
         
    --verifica que tenga permisos para cambiar la tasa de interes
    begin
      SELECT CODIGO_USUARIO 
      INTO Pn_Permiso_Cambia_Int 
      FROM CAPTA_CERTDEP_PERM_CAMBIA_INT
      WHERE CODIGO_USUARIO = Pn_Codigo_Usuario
      AND CODIGO_EMPRESA = Pn_Codigo_Empresa;
    exception when no_data_found then
      Pn_Permiso_Cambia_Int:=0;
    end;

    --si es MENOR o igual a 360 dias O forma de pago de interes es mensual debe tener retencion
    IF Pv_Forma_pago_Interes IN('ME','VC') and Pn_Diasplazo < ln_dias_plazo_r THEN
      Pv_Tiene_Retencion := 'S';
      BEGIN      
          /*select 'N' INTO Pv_Tiene_Retencion
          From socios s
          where codigo_socio = Pn_Codigo_socio
          and tiene_finalidad_lucro='N'
          and sing_tipopersona=2
          and codigo_empresa = Pn_Codigo_Empresa;*/
          SELECT 'N' 
          INTO Pv_Tiene_Retencion
          FROM VIMACOOP.pers_personas p
              left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
          WHERE p.codigo_persona    = Pn_Codigo_socio
          AND p.codigo_tipo_persona = 2
          AND pnn.finalidad_lucro   = 0;           
      EXCEPTION WHEN NO_DATA_FOUND THEN
        Pv_Tiene_Retencion := 'S';
      END;  
    ELSE 
      IF Pn_Diasplazo >= ln_dias_plazo_r AND Pv_Forma_pago_Interes = 'ME' THEN
      ---OBTIENE EXLCUION DE RETENCION-----
      Ln_aplica_retencion := F_OBT_EXCLUSION_RETENCION(Pn_Codigo_socio,Pn_Codigo_Empresa); 
      IF Ln_aplica_retencion = 'S' THEN--SI APLICA RETENCION--
        Pv_Tiene_Retencion := 'S';
      ELSE 
        Pv_Tiene_Retencion := 'N';
     END IF;
    ELSE ---  
      IF Pn_Diasplazo >= ln_dias_plazo_r AND Pv_Forma_pago_Interes = 'VC' THEN
      Pv_Tiene_Retencion := 'N';
    END IF;
    END IF;
    END IF;

     --- para obtener el valor de Certificados de Aportacion
    begin
      select round(nvl((Pn_Capital*(ln_tasa_capitaliza/100/ln_base_calculo)*Pn_Diasplazo),0),2)
      into Pn_Cert_Aportacion
      from dual; 
    exception when others then 
      Pn_Cert_Aportacion:=0;
      return;
    end; 
    
    --Valida si es persona juridica. --agregado 2l 22/02/2021
    if pn_codigo_socio <> 0 then      
      /*select sing_tipopersona
      into ln_tipo_persona
      From socios s
      where codigo_socio = Pn_Codigo_socio
      and codigo_empresa = Pn_Codigo_Empresa; */   
      SELECT p.codigo_tipo_persona as sing_tipopersona
      INTO ln_tipo_persona
      FROM VIMACOOP.pers_personas p
         left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
      WHERE p.codigo_persona = pn_codigo_socio;      
      if ln_tipo_persona=2 then
          Pn_Cert_Aportacion:=0;
      end if;
    end if;
    --
    --saco los parametros configurados para el certificado
    OPEN C_PARAMETROS FOR
       SELECT b.codigo_capta_vista,a.descripcion,
             (select c.tasa --mod. 4/08/2021
             from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = ln_tipo_persona
             and c.clase_poliza = 'N'
             GROUP BY c.tasa
             ) tasa,
             (select c.periodicidad from CONF_INVERSION_RANGO_CALC_INT c
             where    c.codigo_producto = b.codigo_producto
             AND    c.codigo_act_financiera = b.codigo_act_financiera
             AND    c.codigo_moneda = b.codigo_moneda
             AND    c.codigo_empresa = b.codigo_empresa
             AND   (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
             AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
             AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
             AND    c.codigo_capta_vista = b.codigo_capta_vista
             AND C.SING_TIPO_PERSONA  = ln_tipo_persona
             and c.clase_poliza = 'N'
             GROUP BY c.periodicidad) periodicidad
       FROM   CONF_TIPOS_RUBROS_CAPTACIONES a, CONF_TIPOS_PRODUCTOS_CAPTA b
       WHERE  b.codigo_capta_vista = a.codigo_capta_vista
       AND    b.codigo_act_financiera = a.codigo_act_financiera
       AND    b.codigo_empresa = a.codigo_empresa
       AND    b.codigo_act_financiera= Pn_Codigo_act_financiera
       AND    b.codigo_tipo_cli = Pn_Codigo_Tipo_cli
       AND    b.codigo_producto = Pn_Codigo_Prod_Certificado
       AND    b.codigo_moneda = Pn_Codigo_moneda
       AND    b.codigo_empresa= Pn_Codigo_Empresa
       ORDER BY 1;

    --saco la tasa de interes de la configuracion
    begin
      select c.tasa --c.tasa-.5 mod. el 4/08/2021
      into Pn_Tasa_Interes 
      from CONF_INVERSION_RANGO_CALC_INT c
      where (c.rango_inicial <= Pn_Capital AND c.rango_final >= Pn_Capital) --capital
      AND   (c.fecha_vigencia_inicial <= sysdate  AND c.fecha_vigencia_final >= sysdate)
      AND   (Pn_Diasplazo >= c.dias_int_ini AND Pn_Diasplazo <= c.dias_int_fin) --dias plazo
      AND    c.codigo_capta_vista = 1
      AND    c.codigo_producto = Pn_Codigo_Prod_Certificado
      AND    c.codigo_act_financiera = Pn_Codigo_act_financiera
      AND    c.codigo_moneda = Pn_Codigo_moneda
      AND    c.codigo_empresa = Pn_Codigo_Empresa
      AND C.SING_TIPO_PERSONA  = ln_tipo_persona
      and c.clase_poliza = 'N'
      GROUP BY c.tasa;
    exception when others then
      Pn_Tasa_Interes:=0;
    end; 
    
    --saco el procentaje o valor del impuesto a la renta
    begin
      select valor 
      into Ln_valor_ImpRenta 
      from CONF_INVERSIONES_OTROS_CARGOS
      where codigo_empresa = Pn_Codigo_Empresa
      and   codigo_producto = Pn_Codigo_Prod_Certificado
      and   codigo_tipo_cli = Pn_Codigo_Tipo_cli
      and   codigo_act_financiera = Pn_Codigo_act_financiera
      and   codigo_capta_vista    = 7;
    exception when others then
      Ln_valor_ImpRenta:=0;
    end;
  
    --varios calculos del certificado de deposito

    --CUANDO ES MAS o igual a 360 dias NO SE REALIZA LA RETENCION DEL 2% DEL IMP RENTA
    IF Pv_Tiene_Retencion='N' THEN
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pv_Tiene_Retencion := 'N';
      Pn_ret_impuestos := 0;
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0)- Pn_Cert_Aportacion,2);
    ELSE
      Pv_Tiene_Retencion := 'S';
      Pn_Interes := ROUND((Pn_Capital*(Pn_Tasa_Interes/100) * Pn_Diasplazo)/ln_base_calculo,2);
      Pn_ret_impuestos := ROUND(NVL(Pn_Interes,0) * NVL(Pn_Porcentaje_Imp_Renta,0) / 100,2);
      Pn_total := ROUND(NVL(Pn_Capital,0) + NVL(Pn_Interes,0) - NVL(Pn_ret_impuestos,0)- Pn_Cert_Aportacion,2);
    END IF;

    IF Pv_Forma_pago_Interes = 'ME' THEN
       Pn_Interes_Mensual:=ROUND((NVL(Pn_Interes,0)-NVL(Pn_ret_impuestos,0))/(NVL(Pn_Diasplazo,0)/30),2);
    ELSE
       Pn_Interes_Mensual := 0;
    END IF;


    Pd_fecha_Vencimiento := Pn_Diasplazo + trunc(sysdate);

    select RTRIM(LTRIM(to_char(Pd_fecha_Vencimiento, 'DAY','NLS_DATE_LANGUAGE=SPANISH')))
    into Pv_dia_vencimiento
    from dual;


  END P_CARGA_PARAMETROS_SIMULADOR_SMART;
  
  PROCEDURE P_VERIFICA_CESION_CERTIFICADO_USUARIO(pn_codigo_usuario  in number, 
                                                  pn_codigo_socio    in number,
                                                  pn_codigo_empresa  in number,
                                                  pn_codigo_sucursal in number, 
                                                  pv_error           out varchar2,
                                                  pv_mensaje         out varchar2)
  IS 
   lv_identificacion_usuario_rol varchar2(20);
   ln_validacion_rol_socio  number:=0;
   ln_validacion_rol_socio_familiar number:=0;
   lv_mensaje varchar2(500);
  BEGIN 
      
      begin 
        select sus.usu_cedula into lv_identificacion_usuario_rol  
        from sifv_usuarios_sistema sus  
        inner join SIFV_USUARIOS_ROLES sur on 
        sur.codigo_usuario = sus.codigo_usuario
        and sur.codigo_empresa = pn_codigo_empresa
        and sur.codigo_sucursal = pn_codigo_sucursal
        and sur.codigo_rol in (SELECT CRS.CODIGO_ROL 
                               FROM capta_rol_cesion CRS)
        where sus.codigo_usuario = pn_codigo_usuario;
      exception when no_data_found then 
        lv_identificacion_usuario_rol:= '';
      end;
      
      if length(lv_identificacion_usuario_rol) > 0 then
        begin
          select count(*) into  ln_validacion_rol_socio
          FROM VIMACOOP.pers_personas pe
          left  join VIMACOOP.pers_personas_naturales psn on psn.codigo_persona=pe.codigo_persona
          left  join VIMACOOP.pers_personas_no_naturales opn on opn.codigo_persona=pe.codigo_persona 
          where pe.codigo_persona = pn_codigo_socio
          and pe.numero_identificacion = lv_identificacion_usuario_rol;
        exception when no_data_found then 
          ln_validacion_rol_socio:=0;
        end;
        
        if ln_validacion_rol_socio > 0 then 
          pv_mensaje:='No puede guardar la cesion ya que esta realizando la cesion a usted mismo pero pertenece al rol de jefatura de agencias';
          return;
        end if;
        
        begin
          SELECT COUNT(*) into ln_validacion_rol_socio_familiar
          from  CRED_FAMILIA_EMPLEADOS CFE 
          WHERE CFE.CEDULA_EMPLEADO = lv_identificacion_usuario_rol
          and CFE.CED_FAMILIAR_EMPL =  ( select pe.numero_identificacion 
                                         FROM VIMACOOP.pers_personas pe
                                         where pe.codigo_persona = pn_codigo_socio);
        exception when no_data_found then 
          ln_validacion_rol_socio_familiar:=0;
        end;
        
        if ln_validacion_rol_socio_familiar > 0 then 
          pv_mensaje:='No puede guardar la cesion ya que esta realizando la cesion a uno de sus familiares pero usted pertenece al rol de jefatura de agencias';
          return;
        end if;
      end if;
      
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error al verificar sesion usuario: '||sqlerrm;
  END P_VERIFICA_CESION_CERTIFICADO_USUARIO;
 
  PROCEDURE P_OBTENER_INFORMACION_TASA_POLIZAS (C_PARAMETROS out ref_cursor)
  IS 
  BEGIN
    OPEN C_PARAMETROS FOR 
       SELECT CIRCI.RANGO_INICIAL,
             CIRCI.RANGO_FINAL,
             CIRCI.TIPO,
             CIRCI.PERIODICIDAD,
             CIRCI.FECHA_VIGENCIA_INICIAL,
             CIRCI.BASE_CALCULO1,
             CIRCI.BASE_CALCULO2,
             CIRCI.CODIGO_EMPRESA,
             CIRCI.CODIGO_PRODUCTO,
             CIRCI.CODIGO_CAPTA_VISTA,
             CIRCI.CODIGO_RANGO,
             CIRCI.CODIGO_ACT_FINANCIERA,
             CIRCI.CODIGO_MONEDA,
             CIRCI.FECHA_VIGENCIA_FINAL,
             CIRCI.DIAS_INT_INI,
             CIRCI.DIAS_INT_FIN,
             CIRCI.TASA,
             CIRCI.SING_TIPO_PERSONA,
             CIRCI.CLASE_POLIZA
      FROM COOPCREA.CONF_INVERSION_RANGO_CALC_INT CIRCI
      WHERE EXTRACT(YEAR FROM CIRCI.FECHA_VIGENCIA_FINAL) = 
      (
      SELECT MAX(EXTRACT(YEAR FROM FECHA_VIGENCIA_FINAL))
      FROM COOPCREA.CONF_INVERSION_RANGO_CALC_INT 
      )
      ORDER BY  CIRCI.SING_TIPO_PERSONA, CIRCI.RANGO_INICIAL ASC;
  END P_OBTENER_INFORMACION_TASA_POLIZAS;
  
  PROCEDURE P_ACTUALIZACION_TASA_POLIZAS (pn_rango_incial        in number, 
                                          pn_rango_final         in number, 
                                          pn_tasa                in number,
                                          pn_dias_inicio         in number, 
                                          pn_dias_fin            in number,
                                          pn_rango_incial_ant    in number, 
                                          pn_rango_final_ant     in number, 
                                          pn_tasa_ant            in number,
                                          pn_dias_inicio_anterior in number, 
                                          pn_dias_fin_anterior    in number,
                                          pn_tipo_persona        in number, 
                                          pn_usuario             in number,
                                          pv_error               out varchar2)
  IS 
  BEGIN
    
  
     
     INSERT INTO COOPCREA.CONF_INVERSION_RANGO_CALC_INT_AUDI 
     SELECT CIRCI.RANGO_INICIAL,
           CIRCI.RANGO_FINAL,
           CIRCI.TIPO,
           CIRCI.PERIODICIDAD,
           CIRCI.FECHA_VIGENCIA_INICIAL,
           CIRCI.BASE_CALCULO1,
           CIRCI.BASE_CALCULO2,
           CIRCI.CODIGO_EMPRESA,
           CIRCI.CODIGO_PRODUCTO,
           CIRCI.CODIGO_CAPTA_VISTA,
           CIRCI.CODIGO_RANGO,
           CIRCI.CODIGO_ACT_FINANCIERA,
           CIRCI.CODIGO_MONEDA,
           CIRCI.FECHA_VIGENCIA_FINAL,
           CIRCI.DIAS_INT_INI,
           CIRCI.DIAS_INT_FIN,
           CIRCI.TASA,
           CIRCI.SING_TIPO_PERSONA,
           CIRCI.CLASE_POLIZA,
           pn_usuario,
           SYSDATE
    FROM COOPCREA.CONF_INVERSION_RANGO_CALC_INT CIRCI
    WHERE EXTRACT(YEAR FROM CIRCI.FECHA_VIGENCIA_FINAL) = 
    (
    SELECT MAX(EXTRACT(YEAR FROM FECHA_VIGENCIA_FINAL))
    FROM COOPCREA.CONF_INVERSION_RANGO_CALC_INT 
    )
    AND  CIRCI.RANGO_INICIAL = pn_rango_incial_ant 
    AND   CIRCI.RANGO_FINAL = pn_rango_final_ant
    AND   CIRCI.TASA =  pn_tasa_ant
    AND   CIRCI.DIAS_INT_INI = pn_dias_inicio_anterior 
    AND   CIRCI.DIAS_INT_FIN = pn_dias_fin_anterior
    AND   CIRCI.SING_TIPO_PERSONA = pn_tipo_persona;
  
    
    update COOPCREA.CONF_INVERSION_RANGO_CALC_INT CIRCI set CIRCI.RANGO_INICIAL = pn_rango_incial, 
                                                           CIRCI.RANGO_FINAL = pn_rango_final, 
                                                           CIRCI.TASA =  pn_tasa, 
                                                           CIRCI.DIAS_INT_INI = pn_dias_inicio, 
                                                           CIRCI.DIAS_INT_FIN = pn_dias_fin
   WHERE CIRCI.RANGO_INICIAL = pn_rango_incial_ant 
   AND   CIRCI.RANGO_FINAL = pn_rango_final_ant
   AND   CIRCI.TASA =  pn_tasa_ant
   AND   CIRCI.DIAS_INT_INI = pn_dias_inicio_anterior 
   AND   CIRCI.DIAS_INT_FIN = pn_dias_fin_anterior
   AND   CIRCI.SING_TIPO_PERSONA = pn_tipo_persona
   AND EXTRACT(YEAR FROM CIRCI.FECHA_VIGENCIA_FINAL) = 
    (
    SELECT MAX(EXTRACT(YEAR FROM FECHA_VIGENCIA_FINAL))
    FROM COOPCREA.CONF_INVERSION_RANGO_CALC_INT 
    );
      
       
  EXCEPTION WHEN OTHERS THEN 
    pv_error:='Error al actualizar tasa interes '||sqlerrm;
  END P_ACTUALIZACION_TASA_POLIZAS;
 
END PK_CERTIFICADO_DEPOSITO_GEN;
/
