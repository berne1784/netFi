create or replace package PK_ACTIVOSFIJOS is

  -- Author  : PATRICIO VILLALTA
  -- Created : 7/9/2016 10:07:50
  -- Purpose : MODULO DE ACTIVOS FIJOS
  TYPE ref_cursor IS REF CURSOR;

  --============================================================

  PROCEDURE P_DEPARTAMENTOS(Pn_CodigoEmpresa in number,
                            C_DEPARTAMENTOS  out ref_cursor);

  --============================================================

PROCEDURE P_MANT_DEPARTAMENTOS(  Pn_CodigoEmpresa  in number,
                                  Pn_codigo_usuario in number,                                  
                                  Pv_Descripcion    in varchar2,
                                  Pv_Solicitud      in varchar2,
                                  Pv_Dep_Codigo     in out varchar,
                                  Pv_Error          out varchar2);


  --============================================================

  PROCEDURE P_CARGOS(Pn_CodigoEmpresa in number,
                     C_CARGOS         out ref_cursor);

  --============================================================

  PROCEDURE P_MANT_CARGOS(Pn_CodigoEmpresa  in number,
                          Pn_codigo_usuario in number,
                          Pn_Codigo         in out number,
                          Pv_Descripcion    in varchar2,
                          Pv_Solicitud      in varchar2,
                          Pn_Remuneracion   in number,
                          Pv_CargoVinculado in varchar2,
                          Pv_TipoCargo      in varchar2,
                          Pv_Error          out varchar2);
                          
  --============================================================

  PROCEDURE P_BODEGUEROS(Pn_CodigoEmpresa in number,
                         C_BODEGUEROS     out ref_cursor);

  --============================================================

  PROCEDURE P_MANT_BODEGUEROS(Pn_CodigoEmpresa  in number,
                              Pn_usuario_sesion in number,
                              Pn_Usu_Codigo     in number,
                              Pd_FechaIni       in date,
                              Pd_FechaFin       in date,
                              Pn_CodigoSucursal in number,
                              Pv_Solicitud      in varchar2,
                              pv_bdg_principal  in varchar2,
                              pv_bdg_tipo       in varchar2,
                              Pv_Error          out varchar2);

  --============================================================

  PROCEDURE P_GRUPOS_BIENES(Pn_CodigoEmpresa     in number,
                            pn_tipo_documento    in number,                 
                            C_GRUPOSBIE          out ref_cursor);

  --============================================================

  PROCEDURE P_MANT_GRUPOSBIE(Pn_CodigoEmpresa  in number,
                             Pn_codigo_usuario in number, 
                             Pv_GB_Codigo     in varchar2,
                             Pv_Descripcion   in varchar2,
                             Pv_CueCodigo     in varchar2,
                             Pn_VidaUtil      in number,
                             Pv_Solicitud     in varchar2,
                             PV_TIPO_VIDA_UTIL   IN VARCHAR2,
                             Pv_Error         out varchar2);

  --============================================================

  PROCEDURE P_LISTADO_BIENES_X_ASIGNAR(Pn_CodigoEmpresa     in number,
                                       pn_usu_codigo        in number,
                                       C_LISTABIE_X_ASIGNAR out ref_cursor);

  --=====================================================

  PROCEDURE P_LISTADO_BIENES_DEVOLUCION(pv_tipo_filtro        in varchar2,
                                        pv_bie_codigo         in varchar2,
                                        Pn_CodigoEmpresa      in number,
                                        Pn_usu_codigo         in number,--enviar el usuario de la pantalla(empleado)
                                        pv_bie_as             in varchar2,
                                        C_LISTABIE_DEVOLUCION out ref_cursor);

  --============================================================

  PROCEDURE P_GRABAR_CABASIGBIENES( Pn_CodigoEmpresa    in number,
                                    Pn_Usuario_sesion   in number, 
                                    Pv_SecuenciaDoc     out varchar2,
                                    Pd_ab_fecha         in date,
                                    Pn_usu_codigo       in number,
                                    Pn_CodigoSucursal   in number, --SUCURSAL SELECCIONADA
                                    Pv_ab_observaciones in varchar2,
                                    Pn_es_devolucion    in number,--0 es asignacion, 1 es devolucion
                                    Pv_dep_codigo       in varchar2,
                                    pn_numero_solicitud in number,
                                    pn_id               in number,
                                    pn_codigo_usu_devolucion  in number,
                                    pv_nombre_maquina         in varchar2,
                                    Pv_Error            out varchar2);

  --============================================================

  PROCEDURE P_GRABAR_DETASIGBIENES( Pn_CodigoEmpresa    in number,
                                    pn_usu_codigo       in number,
                                    Pn_CodigoSucursal   in number,
                                    Pv_SecuenciaDoc     in varchar2,
                                    Pv_Bie_Codigo       in varchar2,
                                    Pv_ab_observaciones in varchar2,
                                    Pn_Valor            in number,
                                    Pv_dep_codigo       in varchar2,
                                    Pv_CI_Documento     in varchar2,--Documento de Ingreso a Bodega
                                    Pn_es_devolucion    in number,--0 es asignacion, 1 es devolucion
                                    pn_ubic_codigo      in number,
                                    pn_confidencialidad in number,
                                    pn_integridad       in number,
                                    pn_disponibilidad   in number,
                                    pn_numero_solicitud in number,
                                    pn_id               in number,
                                    pn_id_asignacion    in number,
                                    pn_codigo_usu_bodeguero   in number,
                                    Pv_Error            out varchar2);

  --============================================================

  PROCEDURE P_OBTENER_SUCURSAL(Pn_codigo_Empresa in number,
                               c_sucursal out ref_cursor);

  --=====================================================

  PROCEDURE P_DOCUMENTOS_BIENES(Pn_CodigoEmpresa     in number,
                                Pv_SecuenciaDoc      in varchar2,
                                C_DOCUMENTO_CABECERA out ref_cursor,
                                C_DOCUMENTO_DETALLE  out ref_cursor);

  --=====================================================

 PROCEDURE P_DOCUMENTOS_BIENES_USU(pv_tipo_busqueda         in varchar2,
                                    Pn_CodigoEmpresa         in number,
                                    Pn_CodigoUsuario         in varchar2,
                                    pn_ab_devolucion         in number,
                                    pd_fecha_inicial         in date,
                                    pd_fecha_final           in date,
                                    C_DOCUMENTO_CABECERA_usu out ref_cursor);

  --=====================================================

  PROCEDURE P_GRABAR_CABBAJABIENES( Pn_CodigoEmpresa    in number,
                                    Pn_usuario_sesion   in number, 
                                    Pv_SecuenciaDoc     out varchar2,
                                    Pd_bb_fecha         in date,
                                    Pn_usu_codigo       in number,
                                    Pn_CodigoSucursal   in number, --SUCURSAL SELECCIONADA
                                    Pv_ab_observaciones in varchar2,
                                    Pv_Error            out varchar2);

  --=====================================================

  PROCEDURE P_GRABAR_DETBAJABIENES( Pn_CodigoEmpresa       in number,
                                    Pv_SecuenciaDoc        in varchar2,
                                    Pv_Bie_Codigo          in varchar2,
                                    Pv_bb_Motivo           in varchar2,
                                    Pn_Valor               in number,
                                    pn_codigo_motivo_baja  in number,
                                    Pv_Error               out varchar2);

  --=====================================================
  PROCEDURE P_CONSULTA_BIENES(PV_CODIGO                 IN VARCHAR2,
                              PV_DESCRIPCION            IN VARCHAR2,
                              PV_ERROR                  OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                              C_CONSULTA                OUT ref_cursor);

   --=====================================================
    PROCEDURE P_ACTUALIZA_SERIAL(PV_CODIGO         IN VARCHAR2,
                                 PN_CODIGO_USUARIO IN NUMBER, 
                                 PV_SERIE          IN VARCHAR2,
                                 PV_MENSAJE        OUT VARCHAR2,
                                 PV_ERROR          OUT VARCHAR2);
  --=======================================================

  PROCEDURE P_CONSULTA_BAJAS  (Pn_CodigoEmpresa         IN NUMBER,
                               PV_CODIGO                IN VARCHAR2,
                               PV_ERROR                 OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                               C_CAB_BAJAS              OUT ref_cursor,
                               C_DET_BAJAS              OUT ref_cursor);

  --=======================================================

  PROCEDURE P_CONSULTA_ASIG_REING_BIE  ( Pn_CodigoEmpresa         IN NUMBER,
                                         PV_CODIGO                IN VARCHAR2,
                                         PV_ERROR                 OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                                         C_CAB_ASIG_REINGRESO     OUT ref_cursor,
                                         C_DET_ASIG_REINGRESO     OUT ref_cursor);

   --==========================================================
     PROCEDURE P_LISTA_USUARIOS_ACT(PV_ERROR                  OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                                    C_CONSULTA                OUT ref_cursor);

   --==========================================================
    PROCEDURE P_GRABAR_USUARIO_ACT( pv_accion                in varchar2,
                                    pn_codigo_usuario        in number,
                                    pn_codigo_empresa        in number,
                                    pn_codigo_sucursal       in number,
                                    pn_codigo_agencia        in number,
                                    pn_codigo_usuario_asigna in number,
                                    pv_terminal              in varchar2,
                                    Pv_Error                 out varchar2);
                                    
    --==========================================================
    PROCEDURE P_LISTA_USU_DEP(Pn_CodigoEmpresa in number,
                              Pv_dep_codigo    in varchar2, 
                              C_LISTAUSUARIOS  out ref_cursor);

  --==========================================================
  --==========================================================
  PROCEDURE P_OBTIENE_TIPO_DOCUMENTOS(Pn_codigo_empresa     in NUMBER,                               
                                      Pv_tipo_doc_modulo    in VARCHAR2, --SOLICOMPRA
                                      C_OBTIENE_TIPO_DOC    out ref_cursor);
                                      
  --==========================================================
  --==========================================================
  PROCEDURE P_GRABA_CAB_SOLI_COMPRA(Pv_Accion                   in varchar2,
                                    Pn_Codigo_Empresa           in number,
                                    Pn_codigo_sucursal          in NUMBER,
                                    Pn_codigo_usuario           in number,
                                    Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                    Pv_motivo                   in varchar2,
                                    Pn_usuario_destino          in varchar2,
                                    Pv_estado                   in varchar2,
                                    Pn_numero_solicitud         in out number, --cuando es nuevo manda 0
                                    Pv_CodigoError              out varchar2);        

  --==========================================================
  --==========================================================
  PROCEDURE P_GRABA_CAB_SOLI_DETALLE(Pn_Codigo_Empresa           in number,
                                     Pn_codigo_sucursal          in NUMBER,
                                     Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                     Pn_numero_solicitud         in number,
                                     Pv_Dep_Codigo               in varchar2,
                                     Pn_usuario_destino          in varchar2,
                                     Pv_gb_codigo                in varchar2,
                                     Pv_descripcion              in varchar2,
                                     Pn_cantidad                 in number,
                                     Pv_prioridad                in varchar2,
                                     pn_codigo_categoria         in number,
                                     pn_codigo_software          in number,
                                     pv_amortizacion             in varchar2, 
                                     Pv_CodigoError              out varchar2);

     --================================================================================
  --================================================================================
    PROCEDURE P_CONSULTA_SOLI_BANDEJA(Pn_CodigoEmpresa            IN NUMBER,
                                      pn_codigo_sucursal          in NUMBER,
                                      pn_codigo_usuario           in number,
                                      Pv_tipo_busqueda            in varchar2,                               
                                      Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                      Pn_numero_solicitud         in number,
                                      pd_fecha_inicial            in date,
                                      pd_fecha_final              in date,
                                      C_CABECERA                  OUT ref_cursor,
                                      C_DETALLE                   OUT ref_cursor,
                                      PV_ERROR                    OUT VARCHAR2); -- ERROR QUE DEVUELVE EL PAQUETE
  
  --==========================================================
  --==========================================================

  PROCEDURE P_CONSULTA_SOLICITUD(Pn_CodigoEmpresa            IN NUMBER,
                                 pn_codigo_sucursal          in NUMBER,
                                 pn_codigo_usuario           in number,
                                 Pv_tipo_busqueda            in varchar2,                               
                                 Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                 Pn_numero_solicitud         in number,
                                 pd_fecha_inicial            in date,
                                 pd_fecha_final              in date,
                                 C_CABECERA                  OUT ref_cursor,
                                 C_DETALLE                   OUT ref_cursor,
                                 PV_ERROR                    OUT VARCHAR2); -- ERROR QUE DEVUELVE EL PAQUETE
                                 
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_USUARIOS_SISTEMA(pn_codigo_empresa    in number,
                                     C_USUARIOS    out ref_cursor);
                                     
  --==========================================================
  --==========================================================
  PROCEDURE P_USUARIOS_AUTORIZADOS(pn_codigo_empresa    in number,
                                   pn_codigo_usuario    in number,
                                   pv_autorizado        out varchar,
                                   Pv_Error             out varchar);
  
  --==========================================================
  --==========================================================
   PROCEDURE P_ACT_SOLI_DETALLE(Pn_Codigo_Empresa           in number,
                               Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                               Pn_numero_solicitud         in number,
                               pv_estado                   in varchar2,
                               pn_usu_act_estado           in number,
                               pn_id                       in number,
                               pv_observacion_act          in varchar2,
                               pv_estado_proceso           in varchar2,
                               pv_dep_cod_realiza_comp     in varchar2,
                               pn_codigo_usu_realiza_comp  in number,
                               pn_cantidad_entrega         in number,
                               pn_cantidad_realiza_compra  in number,
                               pv_estado_realiza_compra    in varchar2,
                               Pv_CodigoError              out varchar2);
 
  --==========================================================
  --==========================================================
  PROCEDURE P_ACT_SOLI_CABECERA(Pn_Codigo_Empresa           in number,
                                Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                Pn_numero_solicitud         in number,
                                Pv_CodigoError              out varchar2); 
    --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACT_SOLI_ENTREGA(pv_estado           in varchar2,
                                     pv_estado_proceso   in varchar2,
                                     pn_usuario_destino  in number,
                                     pv_tipo_doc_codigo  in varchar2,              
                                     C_ACT_SOLI          out ref_cursor);
   
  --==========================================================
  --==========================================================
  PROCEDURE P_GRABA_TRAMITE_COMPRA_CAB(pv_accion                     in varchar2,
                                       pv_prov_codigo                in varchar,
                                       pn_valor                      in number,
                                       pv_observaciones              in varchar,
                                       pn_codigo_usuario             in number,
                                       pn_codigo_empresa             in number,
                                       pn_codigo_sucursal            in number,
                                       pv_codigo_maquina             in varchar2,
                                       pv_estado                     in varchar2,
                                       pv_descripcion_trami_compra   in varchar2,
                                       pv_primera_vez                in varchar2,
                                       pn_act_codigo_tramite_comp    in out number,
                                       pv_codigo_error               out varchar2);
  --==========================================================
  --==========================================================                                       
   PROCEDURE P_GRABA_TRAMITE_COMPRA_DET(pv_accion                     in varchar2,
                                        pn_act_codigo_tramite_comp    in number,
                                        pn_numero_solicitud           in number,
                                        pn_id                         in number,
                                        pn_codigo_empresa             in number,
                                        pv_gb_codigo                  in varchar2,
                                        pn_cantidad_realiza_compra    in number,                                 
                                        pv_codigo_error               out varchar2);
  --==========================================================
  --==========================================================
  PROCEDURE P_ELIMINA_REG_DET_SOLI_COMP(pn_act_codigo_tramite_comp    in number,
                                        pn_numero_solicitud           in number,
                                        pn_id                         in number,
                                        pv_codigo_error               out varchar2);                                       
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_TRAMITE_COMPRA(pv_tipo_busqueda              in varchar2,
                                   pn_act_codigo_tramite_comp    in number,
                                   pd_fecha_inicial              in date, 
                                   pd_fecha_final                in date,                         
                                   c_cabecera                    out ref_cursor,
                                   c_detalle                     out ref_cursor,
                                   pv_codigo_error               out varchar2);

  --==========================================================
  --==========================================================
  PROCEDURE P_BUSCA_TRAMITE_COMPRA(pv_tipo_busqueda              in varchar2,
                                   pn_act_codigo_tramite_comp    in number,
                                   pd_fecha_inicial              in date, 
                                   pd_fecha_final                in date,
                                   pv_estado_tramite_comp        in varchar2,
                                   c_datos                       out ref_cursor,
                                   pv_codigo_error               out varchar2);
                                   
  --==========================================================
  --==========================================================
  PROCEDURE P_ACTUALIZA_TRAMITE_COMPRA(pn_act_codigo_tramite_comp   in number,
                                       pv_observaciones_actualiza   in varchar2,
                                       pn_codigo_usu_actualiza      in number,
                                       pn_codigo_suc_actualiza      in number,
                                       pv_codigo_maq_actualiza      in varchar2,
                                       pv_estado                    in varchar2,
                                       pv_prov_codigo               in varchar2,
                                       pv_codigo_error              out varchar2);
                                       
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACT_COMP_ADJU(pn_codigo_usuario      in number,
                                  pv_tipo_doc_codigo     in varchar2,                                     
                                  pv_codigo_error        out varchar2,              
                                  C_ACT_COMP_ADJU        out ref_cursor);
                                  
  --==========================================================
  --==========================================================
  PROCEDURE P_ACTUALIZA_AUTO_COMPRA(pn_act_codigo_tramite_comp   in number,
                                    pn_codigo_usu_autoriza       in number,
                                    pn_codigo_suc_autoriza       in number,
                                    pv_codigo_maq_autotriza      in varchar2,
                                    pv_observaciones_autoriza    in varchar2,
                                    pv_estado                    in varchar2,
                                    pv_prov_codigo               in varchar2,
                                    pn_codigo_autoriza_obs       in number,
                                    pv_codigo_error              out varchar2);
  --==========================================================
  --==========================================================
    PROCEDURE P_LISTA_COMPRAS_AUTORIZADAS(pv_tipo_busqueda              in varchar2,
                                        pn_codigo_usuario             in number,
                                        pn_act_codigo_tramite_comp    in number,
                                        pd_fecha_auto_inicial         in date,
                                        pd_fecha_auto_final           in date,
                                        pv_prov_codigo                in varchar2,
                                        pv_tipo_doc_codigo            in varchar2,                                     
                                        pv_codigo_error               out varchar2,              
                                        C_COMP_AUTO                   out ref_cursor);
                                          
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACTIVOS_ENTREGA(pv_tipo_busqueda           in varchar2,
                                    pn_numero_solicitud        in decimal,
                                    pd_fecha_inicial           in date,              
                                    pd_fecha_final             in date,
                                    pn_codigo_usuario          in decimal,
                                    pv_error                   out varchar2,
                                    C_ACT_SOLI                 out ref_cursor);
                                                                        
  --==========================================================
  --==========================================================
  PROCEDURE P_INGRESO_ASIGNACION_BIENES(pn_numero_solicitud          in number,
                                        pn_id                        in number,
                                        pn_cantidad                  in number,
                                        pv_observaciones             in varchar2,
                                        pv_estado                    in varchar2,
                                        pv_bi_codigo                 in varchar2,
                                        pn_codigo_empresa            in number,
                                        pn_codigo_sucursal           in number,
                                        pn_codigo_usuario            in number,
                                        pv_codigo_maquina            in varchar2,
                                        pn_id_asignacion             in number,
                                        pn_codigo_usuario_asigna     in number,
                                        pv_tipo_proceso              in varchar2,
                                        pv_codigo_error              out varchar2);
  
  --==========================================================
  --==========================================================
  PROCEDURE P_SECUENCIA_ASIGNACION(pv_error              out varchar2,
                                   C_SECUENCIA           out ref_cursor);

  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACTIVOS_DISP(pv_tipo_busqueda        in varchar2,
                                 pn_codigo_empresa         in decimal,
                                 pn_codigo_usuario         in decimal,
                                 pv_codigo_grupo_bien      in varchar2,
                                 pv_estado_bien            in varchar2,
                                 pv_error                  out varchar2,
                                 C_LST_ACTIVOS             out ref_cursor);
   
  --==========================================================
  --==========================================================
  PROCEDURE P_BUSCA_ACTIVOS_ASIGNADOS(pn_codigo_usuario_asignado   in decimal,
                                      pv_tipo_proceso              in varchar2,
                                      pv_error                     out varchar2,
                                      C_LST_ACTIVOS                out ref_cursor);
  --==========================================================
  --==========================================================
  PROCEDURE P_ACTUALIZA_ASIG_ESTADO_BIENES(pn_asig_devolu               in number,
                                           pn_id_asignacion             in number,
                                           pv_estado                    in varchar2,
                                           pv_bi_codigo                 in varchar2,
                                           pn_codigo_usu_rechaza        in number,
                                           pv_observaciones_rechazo     in varchar2,
                                           pv_ab_documento              in varchar2,
                                           pv_codigo_error              out varchar2);
                                      
  --==========================================================
  --==========================================================
  PROCEDURE P_LST_CAB_BIENES_ASIG_USU(pn_codigo_usuario    in number,
                                    pv_error           out varchar2,
                                    C_LST_ASIGNADO      out ref_cursor);
  
  --==========================================================
  --==========================================================
  PROCEDURE P_LST_DET_BIENES_ASIG_USU(pn_codigo_empresa    in number,
                                      pn_codigo_usuario    in number,
                                      pv_ab_documento      in varchar2,
                                      pv_error             out varchar2,
                                      C_LST_DET_ASIGNADO   out ref_cursor);
                                                                                   
                                   
  --==========================================================
  --==========================================================
  PROCEDURE P_DETALLE_ACIVOS_COMPRAS(pv_ccom_num_fac_establ     in varchar2,
                                     pv_ccom_num_fac_puntoemite in varchar2,
                                     pv_ccom_num_fac_secuencia  in varchar2,
                                     pv_prov_codigo             in varchar2,
                                     pv_tipo_doc_codigo         in varchar2,
                                     pv_error                   out varchar2,
                                     C_DATOS_SOLI_COMP          out ref_cursor,
                                     C_DETALLE_SOLICITUD        OUT ref_cursor);
                                     
  --==========================================================
  --==========================================================
  PROCEDURE P_ACTUALIZA_DET_SOLI_COMPRA(pv_numero_compra   in varchar,
                                        pv_codigo_error    out varchar2);
                                     
  --==========================================================
  --==========================================================
  PROCEDURE P_USUARIOS_BODEGA(pn_codigo_usuario     in number,
                              pv_error              out varchar2,
                              C_DATOS                out ref_cursor);
  
  --==========================================================
  --==========================================================
  PROCEDURE P_INGRESO_ACT_COMPONENTES(pn_codigo_componente       in number,
                                      pv_bie_codigo              in varchar2,
                                      pv_decripcion_componente   in varchar2,
                                      pn_valor_componente        in number,
                                      pn_codigo_usuario          in number,
                                      pn_codigo_empresa          in number,
                                      pn_codigo_sucursal         in number,
                                      pn_codigo_agencia          in number,
                                      pv_codigo_maquina          in varchar2,
                                      pv_es_activo               in varchar2,
                                      pv_codigo_activo           in varchar2,              
                                      pv_codigo_error            out varchar2);
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_COMPONENTES(pv_bie_codigo         in varchar2,
                                pn_codigo_usuario     in number,
                                pv_error              out varchar2,
                                C_DATOS               out ref_cursor);
                                      
   --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_BODEGUEROS(pv_error              out varchar2,
                               C_BODEGUEROS          out ref_cursor);
                               
  --==========================================================
  --==========================================================
  PROCEDURE P_GUARDA_DEP_UBICACION(pv_dep_codigo             in varchar2,
                                      pv_ubic_descripcion    in varchar2,
                                      pn_codigo_empresa      in number,              
                                      pv_codigo_error        out varchar2);
                                      
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_UBICACIONES(pv_dep_codigo       in varchar2,
                                pv_error            out varchar2,
                                C_UBICACION         out ref_cursor);
                                
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACT_SOFT_LICEN(pv_error        out varchar2,
                                   C_LISTA         out ref_cursor);
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_GRUPOS_ACTIVOS(pv_error            out varchar2,
                                   C_LISTA         out ref_cursor);
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACTIVOS_DEVOLUCION(pv_tipo_busqueda    in varchar2,
                                       pn_codigo_usuario   in number,
                                       pv_ab_documento     in varchar2,
                                       pv_tipo_proceso     in varchar2,
                                       pv_error            out varchar2,
                                       C_LISTA             out ref_cursor);
                                       
  --==========================================================
  --==========================================================
  PROCEDURE P_GUARDA_AUDI_COMPONENTE(pv_bie_codigo_act            in varchar2,
                                     pv_bie_codigo_ant            in varchar2,
                                     pn_codigo_componente         in number,
                                     pv_descripcion_componente    in varchar2,
                                     pn_valor_componente          in number,
                                     pv_es_activo                 in varchar2,
                                     pv_codigo_activo             in varchar2,
                                     pv_observaciones             in varchar2,
                                     pn_codigo_usuario            in number,
                                     pn_codigo_empresa            in number,
                                     pn_codigo_sucursal           in number,
                                     pn_codigo_agencia            in number,
                                     pv_codigo_maquina            in varchar2,
                                     pv_tipo                      in varchar2,              
                                     pv_codigo_error              out varchar2);
                                     
  --==========================================================
  --==========================================================                       
  PROCEDURE P_REASIGNACION_COMPONENTES(pv_bie_codigo_act            in varchar2,
                                       pv_bie_codigo_ant            in varchar2,
                                       pn_codigo_componente         in number,
                                       pn_codigo_usuario            in number,
                                       pn_codigo_empresa            in number,
                                       pn_codigo_sucursal           in number,
                                       pn_codigo_agencia            in number,
                                       pv_codigo_maquina            in varchar2,
                                       pv_codigo_error              out varchar2);
 --==========================================================
  --==========================================================
  PROCEDURE P_GUADAR_ACT_BIENES_CONTROL(pv_accion             in varchar2,                     
                                        pv_bie_descripcion    in varchar2,
                                        pv_bie_serie          in varchar2,
                                        pv_bie_as             in varchar2,
                                        pv_di_codigo          in varchar2,
                                        pn_bie_valor          in number,
                                        pv_bie_baja           in varchar2,
                                        pv_dep_codigo         in varchar2,
                                        pv_ci_documento       in varchar2,
                                        pv_programa           in varchar2,
                                        pv_version            in varchar2,
                                        pv_nombre_version     in varchar2,
                                        pv_licencia           in varchar2,
                                        pv_es_software        in varchar2,
                                        pn_codigo_usuario     in number,
                                        pn_codigo_empresa     in number,
                                        pn_codigo_sucursal    in number,
                                        pn_codigo_agencia     in number,
                                        pv_codigo_maquina     in varchar2,
                                        pv_ccom_documento     in varchar2,
                                        pn_vida_util          in number,
                                        pv_tipo_vida_util     in varchar2,
                                        pd_fecha_compra       in date,                     
                                        pd_fecha_vencimiento  in date,             
                                        pv_bie_codigo         in out varchar2,
                                        pv_codigo_error       out varchar2);
                                        
  --=====================================================
  --=====================================================
  PROCEDURE P_CONSULTA_ACTIVOS_BIENES(PV_TIPO_BUSQUEDA          IN VARCHAR2,    
                                      PV_FILTRO                 IN VARCHAR2,
                                      PV_ERROR                  OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                                      C_CONSULTA                OUT ref_cursor);
                                      
   --=====================================================
  PROCEDURE P_LISTADO_CUENTAS_ACTIVOS(pv_tipo_filtro           in varchar2,
                                      pv_cue_codio_descrip     in varchar2,
                                      Pv_Error                 out varchar2,
                                      C_LISTA_CUENTAS          out ref_cursor);

  
  --=====================================================
  PROCEDURE P_CONSULTA_BIENES_IMPRESION(PV_TIPO_BUSQUEDA          IN VARCHAR2,
                                        PV_CODIGO                 IN VARCHAR2,
                                        PV_DESCRIPCION            IN VARCHAR2,
                                        PN_CODIGO_SUCURSAL        IN NUMBER,
                                        PV_ERROR                  OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                                        C_CONSULTA                OUT ref_cursor);
        --Bienes de Control--18/02/2020
  --=====================================================
  PROCEDURE P_LISTA_BIENES_CONTROL(Pv_Error       out varchar2,
                                   C_CONSULTA     OUT ref_cursor); 
                                   
  --=====================================================
  PROCEDURE P_LISTA_DET_ACTIVOS_FIJOS(pn_act_codigo_tramite_comp    in number,
                                      Pv_Error                      out varchar2,
                                      C_CONSULTA                    OUT ref_cursor);

  --=============================================================================== 
  PROCEDURE P_ELIMINA_SOLI_COMP_ACT_SUMI(pn_cod_tramite_compra      in number,
                                         pv_prov_codigo             in varchar2,
                                         pv_observaciones           in varchar2,
                                         pv_activos_suministros     in varchar2,
                                         pn_codigo_empresa          in number,
                                         pn_codigo_sucursal         in number,
                                         pn_codigo_agencia          in number,
                                         pn_codigo_usuario          in number,
                                         pv_codigo_maquina          in varchar2,
                                         pv_error                   out varchar2);
                                      
    --=====================================================
  PROCEDURE P_LST_ACT_SUBCLASIFICACION(pv_cue_codigo in number,
                                       C_LISTA       out ref_cursor,
                                       pv_error      out varchar2);
                                         
  --=============================================================================== 
  PROCEDURE P_GUARDAR_SUBCLASIFICACION_ACT(pv_accion                  in varchar2,
                                           pn_codigo_subcla_activos   in out number,
                                           pv_descripcion             in varchar2,
                                           pv_estado                  in varchar2,
                                           pv_error                   out varchar2);
                                                                              
  --=====================================================
  PROCEDURE P_LST_SUBCLASIFICACION(pv_tipo_busqueda     in varchar2,
                                   pv_estado            in varchar2,
                                   C_LISTA              out ref_cursor,
                                   pv_error             out varchar2);
                                   
  --=============================================================================== 
  PROCEDURE P_GUARDAR_SUBCLA_ACT_CUENTAS(pv_accion                  in varchar2,
                                         pn_codigo_subcla_activos   in number,
                                         pv_cue_codigo              in varchar2,
                                         pn_orden                   in number,
                                         pv_error                   out varchar2);
                                           
  --=====================================================
  PROCEDURE P_LST_SUBCLA_CUENTAS(pv_cue_codigo       in varchar2,
                                 pn_per_codigo       in number,
                                 pn_codigo_sucursal  in number,                     
                                 C_LISTA             out ref_cursor,
                                 pv_error            out varchar2);
                                 
  --=====================================================
  PROCEDURE P_CATEGORIAS_SOFTWARE(C_LISTA             out ref_cursor,
                                  pv_error            out varchar2);
                                  
  --=====================================================
  PROCEDURE P_LISTA_SOFTWARE(pn_codigo_categoria in number,
                             C_LISTA             out ref_cursor,
                             pv_error            out varchar2);
                                  
  --=====================================================
  PROCEDURE P_ANULA_ORDEN_COMPRA(pn_numero_solicitud in number,
                                 pn_id               in number,
                                 pv_error            out varchar2);

  --=============================================================================== 
  --=============================================================================== 
  PROCEDURE P_VERIFICA_ACTI_BIENES_CTRL_USU(pn_codigo_usuario   in number,
                                         pv_mensaje          out varchar2,
                                         pv_error             out varchar2);

  --=============================================================================
  --=============================================================================
  PROCEDURE P_GRABAR_CAB_SOLI_DEV(pv_accion                 in varchar2,
                                  pd_ab_fecha               in date,
                                  pn_usu_codigo             in number,
                                  pn_codigo_sucursal        in number,
                                  pv_ab_observaciones       in varchar2,
                                  pn_codigo_empresa         in number,
                                  pn_ab_devolucion          in number,
                                  pv_dep_codigo             in varchar2,
                                  pn_numero_solicitud       in number,
                                  pn_id                     in number,
                                  pn_codigo_usu_devuelve    in number,
                                  pn_usuario_sesion         in number,
                                  pv_nombre_maquina         in varchar2,
                                  pv_estado                 in varchar2,
                                  pn_codigo_devolucion      in out number,
                                  Pv_Error                  out varchar2);

  --=============================================================================
  --=============================================================================
  PROCEDURE P_GRABAR_DET_SOLI_DEV(pn_codigo_devolucion       in number,
                                  pn_codigo_empresa          in number,
                                  pv_bie_codigo              in varchar2,
                                  pv_ab_observaciones        in varchar2,
                                  pn_ab_valor                in number,
                                  pv_ci_documento            in varchar2,
                                  pn_ubic_codigo             in number,
                                  pn_confidencialidad        in number,
                                  pn_integridad              in number,
                                  pn_disponibilidad          in number,
                                  pn_numero_solicitud        in number,
                                  pn_id                      in number,
                                  pn_id_asignacion           in number,
                                  pn_codigo_usu_bodeguero    in number,
                                  pn_num_reg                 in number,
                                  Pv_Error                   out varchar2);

  --=============================================================================
  --=============================================================================
  PROCEDURE P_DOCUMENTOS_SOLI_DEV(pv_tipo_busqueda         in varchar2,
                                    Pn_CodigoEmpresa         in number,
                                    Pn_CodigoUsuario         in varchar2,
                                    pn_ab_devolucion         in number,
                                    pd_fecha_inicial         in date,
                                    pd_fecha_final           in date,
                                    C_DOCUMENTO_CABECERA_usu out ref_cursor);

  --=============================================================================
  --=============================================================================
  PROCEDURE P_DOCUMENTOS_CAB_DET_SOLI_DEV(Pn_CodigoEmpresa       in number,
                                          pn_codigo_devolucion   in varchar2,
                                          C_DOCUMENTO_CABECERA   out ref_cursor,
                                          C_DOCUMENTO_DETALLE    out ref_cursor);

  --=============================================================================
  --=============================================================================
  PROCEDURE P_BANDEJA_SOLI_DEV(pv_tipo_busqueda         in varchar2,
                               Pn_CodigoEmpresa         in number,
                               pn_ab_devolucion         in number,
                               pd_fecha_inicial         in date,
                               pd_fecha_final           in date,
                               C_DOCUMENTO_CABECERA_usu out ref_cursor);

  --=============================================================================
  --=============================================================================
  PROCEDURE P_GRABAR_RECEPCION_SOLI_DEV(pn_codigo_devolucion      in number,
                                        pv_estado                 in varchar2,
                                        pv_ab_observaciones       in varchar2,
                                        pn_codigo_empresa         in number,
                                        pv_nombre_maquina         in varchar2,
                                        pn_codigo_usuario         in number,
                                        pn_codigo_sucursal        in number,
                                        Pv_Error                  out varchar2);

  --=============================================================================
  --=============================================================================
  PROCEDURE P_DATOS_USUARIO_ACTIVOS(pn_codigo_usuario    in number,
                                    C_DATOS_USU          out ref_cursor,
                                    pv_error             out varchar2);

  --=============================================================================
  --=============================================================================
  PROCEDURE P_USUARIOS_ACTIVOS(C_USUARIOS          out ref_cursor,
                               pv_error            out varchar2);

  --=====================================================
  --=====================================================
  PROCEDURE P_LISTADO_ACTIVOS_BIENES_BAJA(Pn_CodigoEmpresa     in number,
                                          pv_bie_as            in varchar2,
                                          C_LISTA_ACTIVOS      out ref_cursor,
                                          pv_error             out varchar2);
                                 
end PK_ACTIVOSFIJOS;
/
create or replace package body PK_ACTIVOSFIJOS is

  -- Author  : PATRICIO VILLALTA
  -- Created : 7/9/2016 10:07:50
  -- Purpose : MODULO DE ACTIVOS FIJOS

  --=====================================================

  PROCEDURE P_DEPARTAMENTOS(Pn_CodigoEmpresa in number,
                            C_DEPARTAMENTOS  out ref_cursor)
  IS
  BEGIN
    OPEN C_DEPARTAMENTOS FOR
      SELECT * FROM ACT_DEPARTAMENTOS
      WHERE CODIGO_EMPRESA=Pn_CodigoEmpresa
      ORDER BY DEP_CODIGO;
      
  END P_DEPARTAMENTOS;

  --=====================================================

PROCEDURE P_MANT_DEPARTAMENTOS(   Pn_CodigoEmpresa  in number,
                                  Pn_codigo_usuario in number,                                  
                                  Pv_Descripcion    in varchar2,
                                  Pv_Solicitud      in varchar2,
                                  Pv_Dep_Codigo     in out varchar,
                                  Pv_Error          out varchar2)
  IS
    Ln_Existe number:=0;
  BEGIN

    if Pv_Solicitud = 'GRABAR' then
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'ACTFIJO_MAN_DEP', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
           
      begin
        select nvl(count(*),0) into Ln_Existe from act_departamentos
        where dep_codigo=Pv_Dep_Codigo;
      exception when no_data_found then
        Ln_Existe:=0;
      end;
      if Ln_Existe=0 then
        begin
          delete from act_departamento_ubicacion
          where dep_codigo=Pv_Dep_Codigo;
        exception when others then
          Pv_Error:='Insert..Error al momento de eliminar la ubicacion del departamento...' || sqlerrm;
          return;
        end;  
      
       select  nvl(max(to_number(dep_codigo)),0)+1 into Pv_Dep_Codigo from act_departamentos;
        begin
          insert into act_departamentos 
          values (Pv_Dep_Codigo,
                  Pv_Descripcion,
                  Pn_CodigoEmpresa,
                  'N',
                  null
                  );
        exception when others then
          Pv_Error:='Error al insertar en la tabla. '||sqlerrm;
        end;
      else
        begin
          delete from act_departamento_ubicacion
          where dep_codigo=Pv_Dep_Codigo;
        exception when others then
          Pv_Error:='Update..Error al momento de eliminar la ubicacion del departamento...' || sqlerrm;
          return;
        end;  
        begin
          update act_departamentos set dep_descripcion=Pv_Descripcion
          where dep_codigo=Pv_Dep_Codigo
          and codigo_empresa=Pn_CodigoEmpresa;
          select nvl(max(dep_codigo),0) into Pv_Dep_Codigo from act_departamentos
          where dep_codigo=Pv_Dep_Codigo;
        exception when others then
          Pv_Error:='Error al actualizar en la tabla. '||sqlerrm;
        end;
      end if;
    else if Pv_Solicitud = 'ELIMINAR' then
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'ACTFIJO_MAN_DEP', --pv_codigo_opcion
                                  'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
      begin
        delete from act_departamentos
        where dep_codigo=Pv_Dep_Codigo
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when others then
        Pv_Error:='Error al eliminar en la tabla. '||sqlerrm;
      end;
    end if;
    end if;

  END P_MANT_DEPARTAMENTOS;

  --=====================================================

  PROCEDURE P_CARGOS(Pn_CodigoEmpresa in number,
                     C_CARGOS         out ref_cursor)
  IS
  BEGIN

    OPEN C_CARGOS FOR
      SELECT * FROM ACT_CARGOS
      WHERE CODIGO_EMPRESA=Pn_CodigoEmpresa
      ORDER BY CODIGO_CARGO;

  END P_CARGOS;

  --=====================================================

    PROCEDURE P_MANT_CARGOS(Pn_CodigoEmpresa  in number,
                          Pn_codigo_usuario in number,
                          Pn_Codigo         in out number,
                          Pv_Descripcion    in varchar2,
                          Pv_Solicitud      in varchar2,
                          Pn_Remuneracion   in number,
                          Pv_CargoVinculado in varchar2,
                          Pv_TipoCargo      in varchar2,
                          Pv_Error          out varchar2)
  IS
    Ln_Existe number:=0;
    lv_vinculado   varchar2(1):='N';
    lv_accion      varchar2(20):=null;
  BEGIN

    if Pv_Solicitud = 'GRABAR' then
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'ACTFIJO_MAN_CARGO', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
           
      begin
        select nvl(count(*),0) into Ln_Existe from act_cargos
        where codigo_cargo=Pn_Codigo;
      exception when no_data_found then
        Ln_Existe:=0;
      end;
      if Ln_Existe=0 then
        select nvl(max(codigo_cargo),0)+1 into Pn_Codigo from act_cargos;
        begin
          insert into act_cargos values (Pn_CodigoEmpresa,Pn_Codigo,Pv_Descripcion,Pn_Remuneracion,Pv_CargoVinculado,Pv_TipoCargo);
        exception when others then
          Pv_Error:='Error al insertar en la tabla. '||sqlerrm;
        end;
      else
        begin 
          select cargo_vinculado 
          into lv_vinculado
          from act_cargos
          where codigo_cargo=Pn_Codigo;
        exception when no_data_found then
          Pv_error:='PROCEDIMIENTO : MANT. CARGOS <br>' || sqlerrm;
          return;
        end;
                 
        if lv_vinculado ='S' and Pv_CargoVinculado = 'N' then
          lv_accion:='ELIMINAR';
        end if;
        
        if lv_vinculado ='N' and Pv_CargoVinculado = 'S' then
          lv_accion:='GRABAR';
        end if;
        
        if lv_accion in('ELIMINAR','GRABAR') then
          for vin in (select ne.codigo_socio, ne.numero_identificacion
                      from nom_empleados ne
                      where ne.codigo_cargo  = Pn_Codigo)
          loop         
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI (lv_accion,
                                                       pn_codigo_usuario,
                                                       vin.codigo_socio,
                                                       vin.numero_identificacion,
                                                       pn_codigo_usuario,
                                                       1,--empleado
                                                       'S',
                                                       0,
                                                       pv_error);
            if pv_error is not null then
              if trim(pv_error) = 'S' then
                pv_error:=null;
              else
                return;
              end if;  
            end if;
          end loop;
        end if;
                
        begin
          update act_cargos 
          set descripcion=Pv_Descripcion,
              remuneracion=Pn_Remuneracion, 
              CARGO_VINCULADO=Pv_CargoVinculado,
              Tipo_cargo=Pv_TipoCargo
          where codigo_cargo=Pn_Codigo
          and codigo_empresa=Pn_CodigoEmpresa;
          select nvl(max(codigo_cargo),0) into Pn_Codigo from act_cargos
          where codigo_cargo=Pn_Codigo;
        exception when others then
          Pv_Error:='Error al actualizar en la tabla. '||sqlerrm;
        end;
      end if;
    else if Pv_Solicitud = 'ELIMINAR' then
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'ACTFIJO_MAN_CARGO', --pv_codigo_opcion
                                  'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
           
      begin
        delete from act_cargos
        where codigo_cargo=Pn_Codigo
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when others then
        Pv_Error:='Error al eliminar en la tabla. '||sqlerrm;
      end;
    end if;
    end if;

  END P_MANT_CARGOS;

  --=====================================================

  PROCEDURE P_BODEGUEROS(Pn_CodigoEmpresa in number,
                         C_BODEGUEROS     out ref_cursor)
  IS
  BEGIN

    OPEN C_BODEGUEROS FOR
      SELECT u.codigo_empresa, u.codigo_usuario, u.usu_apellidos || ' ' || u.usu_nombres nombres, b.bdg_fechaini, b.bdg_fechafin, b.codigo_sucursal, b.bdg_principal,
             b.bdg_tipo,decode(b.bdg_tipo,'N','NO DEFINIDO', 'A','ACTIVOS', 'S','SOFTWARE') BDG_DESCRIPCION_TIPO
      FROM ACT_BODEGUEROS b, sifv_usuarios_sistema u
      WHERE b.codigo_usuario=u.codigo_usuario
      and b.CODIGO_EMPRESA=Pn_CodigoEmpresa
      ORDER BY b.CODIGO_SUCURSAL,BDG_FECHAINI,CODIGO_USUARIO;

  END P_BODEGUEROS;

  --=====================================================

  PROCEDURE P_MANT_BODEGUEROS(Pn_CodigoEmpresa  in number,
                              Pn_usuario_sesion in number,
                              Pn_Usu_Codigo     in number,
                              Pd_FechaIni       in date,
                              Pd_FechaFin       in date,
                              Pn_CodigoSucursal in number,
                              Pv_Solicitud      in varchar2,
                              pv_bdg_principal  in varchar2,
                              pv_bdg_tipo       in varchar2,
                              Pv_Error          out varchar2)
  IS
    Ln_Existe number:=0;
    Ln_Existe_bdg_prin number:=0;
  BEGIN

    if Pv_Solicitud = 'GRABAR' then
       --Valida permisos
       p_valida_permisos_opciones(Pn_usuario_sesion, --pn_codigo_usuario
                                  'ACTFIJO_MAN_BODEGUEROS', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
           
      begin
        select nvl(count(*),0) into Ln_Existe from act_bodegueros
        where codigo_usuario=Pn_Usu_Codigo;
      exception when no_data_found then
        Ln_Existe:=0;
      end;
      
      begin
        if pv_bdg_principal = 'S' and pv_bdg_tipo = 'A' then
          select count(*) 
          into Ln_Existe_bdg_prin 
          from act_bodegueros
          where bdg_principal=pv_bdg_principal
          and bdg_tipo = 'A';
        end if;
      exception when others then
        pv_error:='Error al momento de buscar el bodeguero principal: ' || sqlerrm;
        return;
      end;
      
      if Ln_Existe_bdg_prin > 0 then
        pv_error:='No se puede ingresar mas de un bodeguero principal..';
        return;
      end if; 
      
      begin
        if pv_bdg_principal = 'S' and pv_bdg_tipo = 'S' then
          select count(*) 
          into Ln_Existe_bdg_prin 
          from act_bodegueros
          where bdg_principal=pv_bdg_principal
          and bdg_tipo = 'S';
        end if;
      exception when others then
        pv_error:='Error al momento de buscar el bodeguero principal: ' || sqlerrm;
        return;
      end;
      
      if Ln_Existe_bdg_prin > 0 then
        pv_error:='No se puede ingresar mas de un bodeguero principal...';
        return;
      end if; 
      
      if Ln_Existe=0 then
        begin
          insert into act_bodegueros 
          values (Pd_FechaIni,
                  Pd_FechaFin,
                  Pn_Usu_Codigo,
                  Pn_CodigoSucursal,
                  Pn_CodigoEmpresa,
                  pv_bdg_principal,
                  pv_bdg_tipo
                  );
        exception when others then
          Pv_Error:='Error al insertar en la tabla. '||sqlerrm;
        end;
      else
        begin
          update act_bodegueros
             set bdg_fechaini = Pd_FechaIni,
                 bdg_fechafin = Pd_FechaFin,
                 codigo_usuario = Pn_Usu_Codigo,
                 codigo_sucursal = Pn_CodigoSucursal,
                 codigo_empresa = Pn_CodigoEmpresa,
                 bdg_principal = pv_bdg_principal,
                 bdg_tipo = pv_bdg_tipo
           where codigo_usuario=Pn_Usu_Codigo;
        exception when others then
          Pv_Error:='Error al actualizar en la tabla. '||sqlerrm;
        end;
      end if;
    else if Pv_Solicitud = 'ELIMINAR' then
       --Valida permisos
       p_valida_permisos_opciones(Pn_usuario_sesion, --pn_codigo_usuario
                                  'ACTFIJO_MAN_BODEGUEROS', --pv_codigo_opcion
                                  'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
           
      begin
        delete from ACT_BODEGUEROS
        where codigo_usuario=Pn_Usu_Codigo
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when others then
        Pv_Error:='Error al eliminar en la tabla. '||sqlerrm;
      end;
    end if;
    end if;

  END P_MANT_BODEGUEROS;

  --=====================================================

  --=====================================================
  PROCEDURE P_GRUPOS_BIENES(Pn_CodigoEmpresa     in number,
                            pn_tipo_documento    in number,                 
                            C_GRUPOSBIE          out ref_cursor)
  IS
  BEGIN
    if pn_tipo_documento = 0 then
      OPEN C_GRUPOSBIE FOR
        SELECT * FROM ACT_GRUPOSBIE
        WHERE CODIGO_EMPRESA=Pn_CodigoEmpresa
        ORDER BY gb_codigo;
    end if;
    
    if pn_tipo_documento = 30 then
      OPEN C_GRUPOSBIE FOR
        SELECT * FROM ACT_GRUPOSBIE
        WHERE CODIGO_EMPRESA=Pn_CodigoEmpresa
        AND GB_CODIGO NOT IN('19052005','19052006')
        ORDER BY gb_codigo;
    end if;
    
     if pn_tipo_documento = 31 then
      OPEN C_GRUPOSBIE FOR
        SELECT * FROM ACT_GRUPOSBIE
        WHERE CODIGO_EMPRESA=Pn_CodigoEmpresa
        AND GB_CODIGO IN('19052005','19052006')
        ORDER BY gb_codigo;
    end if;
    
    
  END P_GRUPOS_BIENES;

  --=====================================================

  PROCEDURE P_MANT_GRUPOSBIE(Pn_CodigoEmpresa  in number,
                             Pn_codigo_usuario in number, 
                             Pv_GB_Codigo     in varchar2,
                             Pv_Descripcion   in varchar2,
                             Pv_CueCodigo     in varchar2,
                             Pn_VidaUtil      in number,
                             Pv_Solicitud     in varchar2,
                             PV_TIPO_VIDA_UTIL   IN VARCHAR2,
                             Pv_Error         out varchar2)
  IS
    Ln_Existe number:=0;
  BEGIN

    if Pv_Solicitud = 'GRABAR' then
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'ACTFIJO_MAN_GRUPO_BIENES', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
           
      begin
        select nvl(count(*),0) into Ln_Existe from act_gruposbie
        where gb_codigo=Pv_GB_Codigo;
      exception when no_data_found then
        Ln_Existe:=0;
      end;
      if Ln_Existe=0 then
        begin
          insert into act_gruposbie values (Pv_GB_Codigo,Pv_Descripcion,Pn_CodigoEmpresa,null,null,Pv_CueCodigo,Pn_VidaUtil, NULL, PV_TIPO_VIDA_UTIL);
        exception when others then
          Pv_Error:='Error al insertar en la tabla. '||sqlerrm;
        end;
      else
        begin
          update act_gruposbie
             set gb_codigo = Pv_GB_Codigo,
                 gb_descripcion = Pv_Descripcion,
                 cue_codigo = Pv_CueCodigo,
                 vida_util = Pn_VidaUtil,
                 TIPO_VIDA_UTIL = PV_TIPO_VIDA_UTIL
          where gb_codigo = Pv_GB_Codigo
          and codigo_empresa = Pn_CodigoEmpresa;
        exception when others then
          Pv_Error:='Error al actualizar en la tabla. '||sqlerrm;
        end;
      end if;
    else if Pv_Solicitud = 'ELIMINAR' then
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'ACTFIJO_MAN_GRUPO_BIENES', --pv_codigo_opcion
                                  'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
           
      begin
        delete from act_gruposbie
        where gb_codigo = Pv_GB_Codigo
        and codigo_empresa = Pn_CodigoEmpresa;
      exception when others then
        Pv_Error:='Error al eliminar en la tabla. '||sqlerrm;
      end;
    end if;
    end if;

  END P_MANT_GRUPOSBIE;

  --=====================================================

  PROCEDURE P_LISTADO_BIENES_X_ASIGNAR(Pn_CodigoEmpresa     in number,
                                       pn_usu_codigo        in number,
                                       C_LISTABIE_X_ASIGNAR out ref_cursor)
  IS
  BEGIN
/*    OPEN C_LISTABIE_X_ASIGNAR FOR
      select bie_codigo||' - '||bie_descripcion BIE_DESCRIPCION from (
        SELECT DISTINCT BIE_DESCRIPCION, bie_codigo
        FROM ACT_BIENES
        WHERE AB_DOCUMENTO IS NULL OR SUBSTR(AB_DOCUMENTO,1,2) <>'AB'
        AND NVL(BIE_BAJA,'N') <> 'S'
        AND CODIGO_EMPRESA=1
        ORDER BY BIE_DESCRIPCION ASC);
*/
    OPEN C_LISTABIE_X_ASIGNAR FOR
      select bie_descripcion,BIE_CODIGO,BIE_SERIE,BIE_VALOR,
             CI_DOCUMENTO from (
      SELECT bie_descripcion||' - '||bie_codigo BIE_DESCRIPCION,BIE_CODIGO,BIE_SERIE,BIE_VALOR,
             CI_DOCUMENTO
      FROM ACT_BIENES
      WHERE AB_DOCUMENTO IS NULL OR SUBSTR(AB_DOCUMENTO,1,2) <>'AB'
      AND NVL(BIE_BAJA,'N') <> 'S'
      --AND USU_CODIGO=pn_usu_codigo
      AND CODIGO_EMPRESA=Pn_CodigoEmpresa
      ORDER BY bie_descripcion);

  END P_LISTADO_BIENES_X_ASIGNAR;

  --=====================================================

  PROCEDURE P_LISTADO_BIENES_DEVOLUCION(pv_tipo_filtro        in varchar2,
                                        pv_bie_codigo         in varchar2,
                                        Pn_CodigoEmpresa      in number,
                                        Pn_usu_codigo         in number,--enviar el usuario de la pantalla(empleado)
                                        pv_bie_as             in varchar2,
                                        C_LISTABIE_DEVOLUCION out ref_cursor)
  IS
  BEGIN
    if pv_tipo_filtro = 'USU' then
        OPEN C_LISTABIE_DEVOLUCION FOR
            SELECT BIE_DESCRIPCION,BIE_CODIGO,BIE_SERIE,BIE_VALOR,
                   CI_DOCUMENTO,
                   (select NUMERO_SOLICITUD  
                   from act_cabeceraasignacion
                   where AB_DOCUMENTO=ab.ab_documento) NUMERO_SOLICITUD,
                   (select ID  
                   from act_cabeceraasignacion
                   where AB_DOCUMENTO=ab.ab_documento) ID
            FROM ACT_BIENES ab
            WHERE (USU_CODIGO=Pn_usu_codigo)
            AND BIE_AS = pv_bie_as
            AND AB_DOCUMENTO IS NOT NULL 
            AND SUBSTR(AB_DOCUMENTO,1,2) ='AB'
            AND NVL(BIE_BAJA,'N') <> 'S'
            AND ESTADO_BIEN='A'
            AND CODIGO_EMPRESA=Pn_CodigoEmpresa
            ORDER BY BIE_CODIGO;
    end if;
    
    if pv_tipo_filtro='COD' then
      OPEN C_LISTABIE_DEVOLUCION FOR
            SELECT BIE_DESCRIPCION,BIE_CODIGO,BIE_SERIE,BIE_VALOR,
                   CI_DOCUMENTO,
                   (select NUMERO_SOLICITUD  
                   from act_cabeceraasignacion
                   where AB_DOCUMENTO=ab.ab_documento) NUMERO_SOLICITUD,
                   (select ID  
                   from act_cabeceraasignacion
                   where AB_DOCUMENTO=ab.ab_documento) ID
            FROM ACT_BIENES ab
            WHERE (USU_CODIGO=Pn_usu_codigo)
            AND BIE_AS = pv_bie_as
            AND BIE_CODIGO = pv_bie_codigo
            AND AB_DOCUMENTO IS NOT NULL 
            AND SUBSTR(AB_DOCUMENTO,1,2) ='AB'
            AND NVL(BIE_BAJA,'N') <> 'S'
            AND ESTADO_BIEN='A'
            AND CODIGO_EMPRESA=Pn_CodigoEmpresa
            ORDER BY BIE_CODIGO;
    end if;
  END P_LISTADO_BIENES_DEVOLUCION;

  --=====================================================

  PROCEDURE P_GRABAR_CABASIGBIENES( Pn_CodigoEmpresa          in number,
                                    Pn_Usuario_sesion         in number, 
                                    Pv_SecuenciaDoc           out varchar2,
                                    Pd_ab_fecha               in date,
                                    Pn_usu_codigo             in number,
                                    Pn_CodigoSucursal         in number, --SUCURSAL SELECCIONADA
                                    Pv_ab_observaciones       in varchar2,
                                    Pn_es_devolucion          in number,--0 es asignacion, 1 es devolucion
                                    Pv_dep_codigo             in varchar2,
                                    pn_numero_solicitud       in number,
                                    pn_id                     in number,
                                    pn_codigo_usu_devolucion  in number,
                                    pv_nombre_maquina         in varchar2,
                                    Pv_Error                  out varchar2)
  IS
    LV_MAYOR                VARCHAR2(50);
    Ln_largo                NUMBER;
    LN_ACTUAL               VARCHAR2(50);
    LN_USU_CODIGO2          NUMBER;
    LN_COD_USU_DEVOLUCION   NUMBER;
    ln_existe               number:=0;
    ln_codigo_sucursal      number:=0;
  BEGIN
     --Valida permisos
     p_valida_permisos_opciones(Pn_Usuario_sesion, --pn_codigo_usuario
                                'ACTFIJO_ASIGNACION_BIENES', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;
     --fin validacion permisos
       
    if Pn_es_devolucion in (0,1) then
      select nvl(max(AB_DOCUMENTO),'00000000')
      INTO LV_MAYOR
      from act_cabeceraasignacion
      WHERE AB_DEVOLUCION=Pn_es_devolucion
      AND CODIGO_EMPRESA=Pn_CodigoEmpresa;

      LN_ACTUAL:= TO_NUMBER(SUBSTR(LV_MAYOR,3)) + 1;

      BEGIN
        SELECT codigo_usuario INTO LN_USU_CODIGO2
        FROM ACT_BODEGUEROS
        WHERE CODIGO_EMPRESA = Pn_CodigoEmpresa
        AND CODIGO_SUCURSAL = Pn_CodigoSucursal
        AND BDG_TIPO='A';
      EXCEPTION WHEN OTHERS THEN
        --Pv_Error := 'NO EXISTE BODEGUERO';
        LN_USU_CODIGO2:= 1;
      END;

      SELECT PAR_VALOR INTO Ln_largo FROM ACT_PARAMETROS
      WHERE PAR_MODULO='GEN' AND PAR_CODIGO='LC'
      AND CODIGO_EMPRESA=Pn_CodigoEmpresa;

      IF Pn_es_devolucion=0 THEN
        Pv_SecuenciaDoc:='AB' || lpad(TO_CHAR(LN_ACTUAL),Ln_largo-2,'0');
        LN_COD_USU_DEVOLUCION:=null;
      ELSE
        Pv_SecuenciaDoc:='RB' || lpad(TO_CHAR(LN_ACTUAL),Ln_largo-2,'0');
        LN_COD_USU_DEVOLUCION:=pn_codigo_usu_devolucion;
        LN_USU_CODIGO2:=Pn_usu_codigo;
      END IF;
      
      if Pn_es_devolucion=0 then
        begin
          select codigo_sucursal_labora
          into ln_codigo_sucursal 
          from coopcrea.nom_empleados 
          where numero_identificacion = (select usu_cedula from coopcrea.sifv_usuarios_sistema 
                                         where codigo_usuario=Pn_usu_codigo)
          AND FECHA_SALIDA IS NULL  ;
          
          /*select codigo_sucursal
          into ln_codigo_sucursal 
          from sifv_usuarios_sistema
          where codigo_usuario=Pn_usu_codigo;*/
          --vaidamos la sucursal del usuario
          if ln_codigo_sucursal<>Pn_CodigoSucursal then
            Pv_Error:='El codigo de la sucursal es diferente a la sucursal que pertenece...' ||
                      'Cod.Suc.Pertenece:' || ln_codigo_sucursal ||
                      'Cod.Suc.Actual:' || Pn_CodigoSucursal  || 'Usu.Log:'   ||  Pn_usu_codigo;
            return;
          end if;
          
        exception when others then
          Pv_Error:='Error al momento de validar la sucursal:<br>' || ln_codigo_sucursal ||'-'|| 'Cod_Usu:'|| Pn_usu_codigo||sqlerrm;
          return;
        end;
      end if;
      
     begin
        insert into act_cabeceraasignacion 
        values (Pv_SecuenciaDoc,
                Pd_ab_fecha,
                Pn_usu_codigo,
                LN_USU_CODIGO2,
                Pn_CodigoSucursal,
                Pv_ab_observaciones,
                Pn_CodigoEmpresa,
                Pn_es_devolucion,
                Pv_dep_codigo,
                pn_numero_solicitud,-- NUMBER(10),
                pn_id,--               NUMBER
                LN_COD_USU_DEVOLUCION,
                Pn_Usuario_sesion,--   NUMBER(5),
                pv_nombre_maquina --      VARCHAR2(200)
                );
      exception when others then
        Pv_Error:='Error al insertar en la tabla. '||sqlerrm;
      end;
    end if;

  END P_GRABAR_CABASIGBIENES;


  --=====================================================

  PROCEDURE P_GRABAR_DETASIGBIENES( Pn_CodigoEmpresa    in number,
                                    pn_usu_codigo       in number,
                                    Pn_CodigoSucursal   in number, --SUCURSAL DE INGRESO AL SISTEMA
                                    Pv_SecuenciaDoc     in varchar2,
                                    Pv_Bie_Codigo       in varchar2,
                                    Pv_ab_observaciones in varchar2,
                                    Pn_Valor            in number,
                                    Pv_dep_codigo       in varchar2,
                                    Pv_CI_Documento     in varchar2,--Documento de Ingreso a Bodega
                                    Pn_es_devolucion    in number,--0 es asignacion, 1 es devolucion
                                    pn_ubic_codigo      in number,
                                    pn_confidencialidad in number,
                                    pn_integridad       in number,
                                    pn_disponibilidad   in number,
                                    pn_numero_solicitud in number,
                                    pn_id               in number,
                                    pn_id_asignacion    in number,
                                    pn_codigo_usu_bodeguero   in number,
                                    Pv_Error            out varchar2)
  IS
  lv_estado_bien        varchar2(1);
  BEGIN
   
    IF nvl(Pn_es_devolucion,0)=0 THEN
      begin
        update ACT_BIENES
        set AB_DOCUMENTO = Pv_SecuenciaDoc,
            dep_codigo=Pv_dep_codigo,
            usu_codigo = pn_usu_codigo
        WHERE NVL(BIE_BAJA,'N') <> 'S'
        AND CODIGO_EMPRESA=Pn_CodigoEmpresa
        and bie_codigo= Pv_Bie_Codigo;
        --AND AB_DOCUMENTO IS NULL OR SUBSTR(AB_DOCUMENTO,1,2) <>'AB';
      exception when others then
        Pv_Error:='Error al actualizar en la tabla. ACT_BIENES 0'||sqlerrm;
      end;
      
      begin--Verificamos el estado del bien
        select estado_bien
        into lv_estado_bien 
        from ACT_BIENES
        where bie_codigo=Pv_Bie_Codigo;
        
        if lv_estado_bien = 'A' then
          Pv_Error:='No se puede asignar el activo : '|| Pv_Bie_Codigo || ' debido a que se encuentra asignado a otro usuario...';
          return;
        end if;
      exception when others then
        Pv_Error:='no se puede encontrar el activo...<br> Error : '|| sqlerrm;
        return;
      end;
    ELSE
      begin
        update ACT_BIENES
        set AB_DOCUMENTO = Pv_SecuenciaDoc,
            dep_codigo=Pv_dep_codigo,
            usu_codigo = pn_usu_codigo
        WHERE NVL(BIE_BAJA,'N') <> 'S'
        AND CODIGO_EMPRESA=Pn_CodigoEmpresa
        and bie_codigo= Pv_Bie_Codigo;
        --AND (AB_DOCUMENTO IS NULL OR SUBSTR(AB_DOCUMENTO,1,2) = 'AB');
      exception when others then
        Pv_Error:='Error al actualizar en la tabla. ACT_BIENES 1'||sqlerrm;
      end;
    END IF;

    begin
      insert into act_detalleasignacion 
      values (Pv_SecuenciaDoc,
              Pn_CodigoEmpresa,
              Pv_Bie_Codigo,
              Pv_ab_observaciones,
              Pn_Valor,
              Pv_CI_Documento,
              case when pn_ubic_codigo = -1 then null else pn_ubic_codigo end,--      NUMBER(5),
              case when pn_confidencialidad = -1 then null else pn_confidencialidad end,-- NUMBER(5),
              case when pn_integridad = -1 then null else pn_integridad end,--       NUMBER(5),
              case when pn_disponibilidad = -1 then null else pn_disponibilidad end,--   NUMBER(5)
              pn_numero_solicitud,-- NUMBER(10),
              pn_id,--               NUMBER,
              pn_id_asignacion, --    NUMBER
              pn_codigo_usu_bodeguero
              );
    exception when others then
      Pv_Error:='Error al insertar en la tabla. act_detalleasignacion'||sqlerrm;
    end;

  END P_GRABAR_DETASIGBIENES;


  PROCEDURE P_OBTENER_SUCURSAL(Pn_codigo_Empresa in number,c_sucursal out ref_cursor)
    is
    BEGIN
        OPEN c_sucursal FOR
          SELECT CODIGO_SUCURSAL,DESCRIPCION
          FROM SIFV_SUCURSALES
          WHERE CODIGO_EMPRESA=Pn_codigo_Empresa;
          
          
  END P_OBTENER_SUCURSAL;


  --=====================================================

  PROCEDURE P_DOCUMENTOS_BIENES(Pn_CodigoEmpresa     in number,
                                Pv_SecuenciaDoc      in varchar2,
                                C_DOCUMENTO_CABECERA out ref_cursor,
                                C_DOCUMENTO_DETALLE  out ref_cursor)
  IS
  BEGIN
    OPEN C_DOCUMENTO_CABECERA FOR
      SELECT *
      FROM act_cabeceraasignacion
      WHERE AB_DOCUMENTO = Pv_SecuenciaDoc
      AND CODIGO_EMPRESA=Pn_CodigoEmpresa;

    OPEN C_DOCUMENTO_DETALLE FOR

      SELECT dtact.*, 
             (select bie_descripcion from act_bienes where bie_codigo=dtact.bie_codigo) bie_descripcion,
             'A' estado, 'Aceptado' descripcion_estado,
             (select ubic_descripcion 
             from act_departamento_ubicacion
             where ubic_codigo = dtact.Ubic_Codigo
             and dep_codigo=(SELECT dep_codigo
            FROM act_cabeceraasignacion
            where ab_documento=dtact.ab_documento)) ubic_descripcion
             /*bie_codigo   as pv_bie_codigo,
             ab_valor     as pn_valor,
             ci_documento as pv_ci_documento,

            (select bie_serie from act_bienes
             where bie_codigo = dtact.bie_codigo
             and ci_documento = dtact.ci_documento) as Pv_ab_serie,

             ab_observaciones as pv_ab_observaciones*/

      FROM act_detalleasignacion dtact
      WHERE AB_DOCUMENTO    = Pv_SecuenciaDoc
      AND CODIGO_EMPRESA    = Pn_CodigoEmpresa;

  END P_DOCUMENTOS_BIENES;


  --=====================================================

  PROCEDURE P_DOCUMENTOS_BIENES_USU(pv_tipo_busqueda         in varchar2,
                                    Pn_CodigoEmpresa         in number,
                                    Pn_CodigoUsuario         in varchar2,
                                    pn_ab_devolucion         in number,
                                    pd_fecha_inicial         in date,
                                    pd_fecha_final           in date,
                                    C_DOCUMENTO_CABECERA_usu out ref_cursor)
  IS
  BEGIN
    if pv_tipo_busqueda = 'T' then
      if pn_ab_devolucion = 0 then
        OPEN C_DOCUMENTO_CABECERA_usu FOR
          SELECT *
          FROM act_cabeceraasignacion
          WHERE usu_codigo = Pn_CodigoUsuario
          and ab_devolucion=pn_ab_devolucion
          AND CODIGO_EMPRESA=Pn_CodigoEmpresa
          order by ab_documento;
      else
        OPEN C_DOCUMENTO_CABECERA_usu FOR
        SELECT *
          FROM act_cabeceraasignacion
          WHERE codigo_usu_devuelve = Pn_CodigoUsuario
          and ab_devolucion=pn_ab_devolucion
          AND CODIGO_EMPRESA=Pn_CodigoEmpresa
          order by ab_documento;
      end if;
    end if;
    
    if pv_tipo_busqueda = 'F' then
      if pn_ab_devolucion = 0 then
        OPEN C_DOCUMENTO_CABECERA_usu FOR
          SELECT *
          FROM act_cabeceraasignacion
          WHERE usu_codigo = Pn_CodigoUsuario
          and ab_devolucion=pn_ab_devolucion
          AND CODIGO_EMPRESA=Pn_CodigoEmpresa
          and trunc(ab_fecha) between pd_fecha_inicial and pd_fecha_final
          order by ab_documento;
      else
        OPEN C_DOCUMENTO_CABECERA_usu FOR
        SELECT *
          FROM act_cabeceraasignacion
          WHERE codigo_usu_devuelve = Pn_CodigoUsuario
          and ab_devolucion=pn_ab_devolucion
          AND CODIGO_EMPRESA=Pn_CodigoEmpresa
          and trunc(ab_fecha) between pd_fecha_inicial and pd_fecha_final
          order by ab_documento;
      end if;    
    end if;
   

  END P_DOCUMENTOS_BIENES_USU;

  --=====================================================

  PROCEDURE P_GRABAR_CABBAJABIENES( Pn_CodigoEmpresa    in number,
                                    Pn_usuario_sesion   in number, 
                                    Pv_SecuenciaDoc     out varchar2,
                                    Pd_bb_fecha         in date,
                                    Pn_usu_codigo       in number,
                                    Pn_CodigoSucursal   in number, --SUCURSAL SELECCIONADA
                                    Pv_ab_observaciones in varchar2,
                                    Pv_Error            out varchar2)
  IS
    LV_MAYOR       VARCHAR2(50);
    Ln_largo       NUMBER;
    LN_ACTUAL      VARCHAR2(50);
  BEGIN
     --Valida permisos
     p_valida_permisos_opciones(Pn_usuario_sesion, --pn_codigo_usuario
                                'ACTFIJO_BAJA_BIENES', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;
     --fin validacion permisos
       
    select nvl(max(BB_DOCUMENTO),'00000000')
    INTO LV_MAYOR
    from ACT_CABECERABAJAS
    WHERE CODIGO_EMPRESA=PN_CODIGOEMPRESA;

    LN_ACTUAL:= TO_NUMBER(SUBSTR(LV_MAYOR,3)) + 1;

    SELECT PAR_VALOR INTO Ln_largo FROM ACT_PARAMETROS
    WHERE PAR_MODULO='GEN' AND PAR_CODIGO='LC'
    AND CODIGO_EMPRESA=Pn_CodigoEmpresa;

    Pv_SecuenciaDoc:='BB' || lpad(TO_CHAR(LN_ACTUAL),Ln_largo-2,'0');

    begin
      insert into act_cabecerabajas
      values(Pv_SecuenciaDoc, 
             Pd_bb_fecha, 
             Pn_usu_codigo, 
             Pn_usu_codigo, 
             Pn_usu_codigo, 
             Pn_CodigoSucursal, 
             Pv_ab_observaciones, 
             Pn_codigoEmpresa
             );
    exception when others then
      Pv_Error:='Error al insertar en la tabla. '||sqlerrm;
    end;

  END P_GRABAR_CABBAJABIENES;


  --=====================================================

  PROCEDURE P_GRABAR_DETBAJABIENES( Pn_CodigoEmpresa       in number,
                                    Pv_SecuenciaDoc        in varchar2,
                                    Pv_Bie_Codigo          in varchar2,
                                    Pv_bb_Motivo           in varchar2,
                                    Pn_Valor               in number,
                                    pn_codigo_motivo_baja  in number,
                                    Pv_Error               out varchar2)
  IS
  BEGIN
    begin
      update ACT_BIENES
      set AB_DOCUMENTO = Pv_SecuenciaDoc,
          BIE_BAJA='S'
      WHERE CODIGO_EMPRESA=Pn_CodigoEmpresa
      and bie_codigo= Pv_Bie_Codigo;
    exception when others then
      Pv_Error:='Error al actualizar en la tabla. ACT_BIENES '||sqlerrm;
      return;
    end;

    begin
      insert into Act_Detallebajas 
      values (Pv_SecuenciaDoc,
              Pn_CodigoEmpresa,
              Pv_Bie_Codigo,
              Pv_bb_Motivo,
              Pn_Valor,
              pn_codigo_motivo_baja
              );
    exception when others then
      Pv_Error:='Error al insertar en la tabla. Act_Detallebajas'||sqlerrm;
      return;
    end;
  END P_GRABAR_DETBAJABIENES;

--=====================================================

  PROCEDURE P_CONSULTA_BIENES(PV_CODIGO                 IN VARCHAR2,
                              PV_DESCRIPCION            IN VARCHAR2,
                              PV_ERROR                  OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                              C_CONSULTA                OUT ref_cursor)
    IS
    BEGIN

IF LENGTH(PV_CODIGO)>0 THEN
    OPEN C_CONSULTA for
        SELECT * FROM ACT_BIENES WHERE BIE_CODIGO = PV_CODIGO
        ORDER BY BIE_DESCRIPCION;
     ELSE
      IF LENGTH(PV_DESCRIPCION)>0 THEN

           OPEN C_CONSULTA for
                SELECT * FROM ACT_BIENES WHERE upper(BIE_DESCRIPCION) LIKE '%' || upper(PV_DESCRIPCION) || '%'
                ORDER BY BIE_DESCRIPCION;
         ELSE

            OPEN C_CONSULTA for

                 SELECT * FROM ACT_BIENES 
                 ORDER BY BIE_DESCRIPCION;
        END IF;
    END IF;
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;
    END P_CONSULTA_BIENES;

   --=====================================================
    PROCEDURE P_ACTUALIZA_SERIAL(PV_CODIGO         IN VARCHAR2,
                                 PN_CODIGO_USUARIO IN NUMBER, 
                                 PV_SERIE          IN VARCHAR2,
                                 PV_MENSAJE        OUT VARCHAR2,
                                 PV_ERROR          OUT VARCHAR2)
    IS
    BEGIN
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'ACTFIJO_INGRE_SERIAL_BIEN', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
       
       UPDATE ACT_BIENES
       SET BIE_SERIE = PV_SERIE
       WHERE BIE_CODIGO = PV_CODIGO;

       Pv_Mensaje:='Registro Actualizado Satisfactoriamente...';

    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;

    END P_ACTUALIZA_SERIAL;


   --=====================================================

   PROCEDURE P_CONSULTA_BAJAS ( Pn_CodigoEmpresa         IN NUMBER,
                                PV_CODIGO                IN VARCHAR2,
                                PV_ERROR                 OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                                C_CAB_BAJAS              OUT ref_cursor,
                                C_DET_BAJAS              OUT ref_cursor)
 IS
    BEGIN
    OPEN C_CAB_BAJAS for
          SELECT
          C.BB_DOCUMENTO,
          C.BB_FECHA,
          C.USU_CODIGO,
          C.USU_CODIGO2,
          C.USU_CODIGO3,
          C.CODIGO_SUCURSAL,
          C.AB_OBSERVACIONES,
          (select usu_apellidos || ' ' || usu_nombres  from sifv_usuarios_sistema where codigo_usuario=C.USU_CODIGO) BODEGUERO,
          (select usu_apellidos || ' ' || usu_nombres  from sifv_usuarios_sistema where codigo_usuario=C.USU_CODIGO2) ADMINISTRACION,
          (select usu_apellidos || ' ' || usu_nombres  from sifv_usuarios_sistema where codigo_usuario=C.USU_CODIGO3) CONTABILIDAD,
          S.DESCRIPCION
          FROM ACT_CABECERABAJAS C,CA_SUCURSALES S
          WHERE C.CODIGO_SUCURSAL = S.CODIGO_SUCURSAL
          AND C.BB_DOCUMENTO      = PV_CODIGO
          AND C.CODIGO_EMPRESA    = Pn_CodigoEmpresa;


    OPEN C_DET_BAJAS for
          SELECT D.BB_DOCUMENTO,
          D.BIE_CODIGO,
          D.AB_VALOR,
          B.BIE_DESCRIPCION,
          B.BIE_SERIE
          FROM ACT_DETALLEBAJAS D,ACT_BIENES B
          WHERE B.BIE_CODIGO     = D.BIE_CODIGO
          AND D.BB_DOCUMENTO     = PV_CODIGO
          AND D.CODIGO_EMPRESA   = Pn_CodigoEmpresa;


    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;

    END P_CONSULTA_BAJAS;

    --=====================================================

    PROCEDURE P_CONSULTA_ASIG_REING_BIE  ( Pn_CodigoEmpresa         IN NUMBER,
                                           PV_CODIGO                IN VARCHAR2,
                                           PV_ERROR                 OUT VARCHAR2,
                                           C_CAB_ASIG_REINGRESO     OUT ref_cursor,
                                           C_DET_ASIG_REINGRESO     OUT ref_cursor)
    IS
    BEGIN
    OPEN C_CAB_ASIG_REINGRESO for
        /*SELECT
        C.DEP_CODIGO,
        (select dep_descripcion from act_departamentos
          where dep_codigo=c.dep_codigo) dep_descripcion,
        C.AB_DOCUMENTO,
        C.AB_FECHA,
        C.USU_CODIGO,
        (select usu_apellidos || ' ' || usu_nombres 
          from sifv_usuarios_sistema
          where codigo_usuario=C.USU_CODIGO) usuario_cargo,
        C.USU_CODIGO2,
        C.CODIGO_SUCURSAL,
        (select descripcion from sifv_sucursales
         where codigo_sucursal=c.codigo_sucursal) descripcion_sucursal,
        C.AB_OBSERVACIONES,
        C.AB_DEVOLUCION,
        S.DESCRIPCION,
        (SELECT usu_apellidos || ' ' || usu_nombres USU_NOMBRE FROM sifv_usuarios_sistema WHERE codigo_usuario=C.USU_CODIGO2) USUARIO_DESTINO,
        C.CODIGO_USU_DEVUELVE,
        (select usu_apellidos || ' ' || usu_nombres USU_NOMBRE  from sifv_usuarios_sistema where codigo_usuario=C.codigo_usu_devuelve) nombre_usu_devuelve,
        UPPER((SELECT USU_APELLIDOS || ' ' || USU_NOMBRES  FROM SIFV_USUARIOS_SISTEMA 
         WHERE CODIGO_USUARIO=(SELECT CODIGO_USUARIO FROM ACT_BODEGUEROS WHERE BDG_PRINCIPAL='S' and BDG_TIPO='A'))) BODEGUERO
        FROM ACT_CABECERAASIGNACION C,CA_SUCURSALES S
        WHERE C.CODIGO_SUCURSAL  = S.CODIGO_SUCURSAL
        AND C.AB_DOCUMENTO       = PV_CODIGO
        AND C.CODIGO_EMPRESA     = Pn_CodigoEmpresa;*/
        SELECT
                  c.dep_codigo,
                ( select dep_descripcion 
                  from act_departamentos
                  where dep_codigo = c.dep_codigo
                ) as dep_descripcion,
                  
                  c.ab_documento,
                  c.ab_fecha,
                  c.usu_codigo,
                ( select usu_apellidos || ' ' || usu_nombres 
                  from sifv_usuarios_sistema
                  where codigo_usuario = c.usu_codigo
                ) as usuario_cargo,
                  
                  c.usu_codigo2,
                  c.codigo_sucursal,
                ( select descripcion 
                  from sifv_sucursales
                  where codigo_sucursal = c.codigo_sucursal
                ) as descripcion_sucursal,
                  
                  c.ab_observaciones,
                  c.ab_devolucion,
                  s.descripcion,
                  
                ( select usu_apellidos || ' ' || usu_nombres usu_nombre 
                  from sifv_usuarios_sistema 
                  where codigo_usuario = c.usu_codigo2
                ) as usuario_destino,
                  
                  c.codigo_usu_devuelve,
                ( select usu_apellidos || ' ' || usu_nombres usu_nombre  
                  from sifv_usuarios_sistema 
                  where codigo_usuario = c.codigo_usu_devuelve
                ) as nombre_usu_devuelve,
                
          upper(( select usu_apellidos || ' ' || usu_nombres  
                  from sifv_usuarios_sistema 
                  where codigo_usuario = ( select codigo_usuario 
                                           from act_bodegueros 
                                           where bdg_principal = 'S' 
                                           and bdg_tipo        = 'A'))
                ) as bodeguero
               
        FROM act_cabeceraasignacion c,ca_sucursales s
        WHERE c.codigo_sucursal  = s.codigo_sucursal
        AND c.ab_documento       = pv_codigo
        AND c.codigo_empresa     = pn_codigoempresa;        


    OPEN C_DET_ASIG_REINGRESO for
        SELECT D.AB_DOCUMENTO,
        D.BIE_CODIGO,
        D.AB_VALOR,
        B.BIE_DESCRIPCION,
        B.BIE_SERIE,
        D.CI_DOCUMENTO
        FROM ACT_DETALLEASIGNACION D,ACT_BIENES B
        WHERE B.BIE_CODIGO       = D.BIE_CODIGO
        AND D.AB_DOCUMENTO       = PV_CODIGO
        AND D.CODIGO_EMPRESA     = Pn_CodigoEmpresa;


    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;

    END P_CONSULTA_ASIG_REING_BIE;

   --==========================================================
   --==========================================================
    PROCEDURE P_LISTA_USUARIOS_ACT(PV_ERROR                  OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                                   C_CONSULTA                OUT ref_cursor)
    IS
    BEGIN
        OPEN C_CONSULTA for
            select au.codigo_usuario,
            (select usu_apellidos || ' ' || usu_nombres 
                   from sifv_usuarios_sistema
                   where codigo_usuario=au.codigo_usuario) usu_nombres  
            from ACT_USU_SOLI_COMPRA au
            order by codigo_usuario;

    EXCEPTION WHEN OTHERS THEN
        Pv_Error:='Error al momento de obtener el listado de los usuarios... ' || sqlerrm;
    END P_LISTA_USUARIOS_ACT;

    --==========================================================
    --==========================================================

    PROCEDURE P_GRABAR_USUARIO_ACT( pv_accion                in varchar2,
                                    pn_codigo_usuario        in number,
                                    pn_codigo_empresa        in number,
                                    pn_codigo_sucursal       in number,
                                    pn_codigo_agencia        in number,
                                    pn_codigo_usuario_asigna in number,
                                    pv_terminal              in varchar2,
                                    Pv_Error                 out varchar2)
  IS
  BEGIN
    
    if pv_accion = 'GRABAR' then
       --Valida permisos
         p_valida_permisos_opciones(pn_codigo_usuario_asigna, --pn_codigo_usuario
                                    'ASIG_USU_SOLI_COMPRA', --pv_codigo_opcion
                                    'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                     Pv_Error);
         if Pv_Error is not null then 
            return;
         end if;
         --fin validacion permisos
        
        begin
          insert into ACT_USU_SOLI_COMPRA 
          values(pn_codigo_usuario,--        NUMBER(5),
                 pn_codigo_empresa,--        NUMBER(5),
                 pn_codigo_sucursal,--       NUMBER(5),
                 pn_codigo_agencia,--        NUMBER(5),
                 pn_codigo_usuario_asigna,-- NUMBER(5),
                 sysdate,-- fecha_sistema         DATE,
                 pv_terminal--              VARCHAR2(100)
                 );
        exception when others then
          Pv_Error:='Error al insertar en la tabla. ACT_USU_SOLI_COMPRA '||sqlerrm;
        end;
    else
      --Valida permisos
         p_valida_permisos_opciones(pn_codigo_usuario_asigna, --pn_codigo_usuario
                                    'ASIG_USU_SOLI_COMPRA', --pv_codigo_opcion
                                    'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                     Pv_Error);
         if Pv_Error is not null then 
            return;
         end if;
         --fin validacion permisos
      begin
        delete from ACT_USU_SOLI_COMPRA
        where codigo_usuario=pn_codigo_usuario;  
        exception when others then
          Pv_Error:='Error al eliminar en la tabla. ACT_USU_SOLI_COMPRA '||sqlerrm;
        end;
    end if;
  END P_GRABAR_USUARIO_ACT;
  
  --==========================================================
  --==========================================================
  
  PROCEDURE P_LISTA_USU_DEP(Pn_CodigoEmpresa in number,
                            Pv_dep_codigo    in varchar2, 
                            C_LISTAUSUARIOS  out ref_cursor)
  IS
  BEGIN
    OPEN C_LISTAUSUARIOS FOR
      select us.codigo_usuario, usu_apellidos || ' ' || us.usu_nombres  usu_nombres,
      nvl((select bdg_tipo 
        from ACT_BODEGUEROS
        where codigo_usuario = us.codigo_usuario),'N') bdg_tipo 
      from sifv_usuarios_sistema us
      where us.codigo_empresa=Pn_CodigoEmpresa
      and us.tipo_usuario='F'
      and us.estado='A'
      and us.dep_codigo=Pv_dep_codigo
      order by usu_apellidos,codigo_usuario;
  END P_LISTA_USU_DEP;

  --==========================================================
  --==========================================================
  PROCEDURE P_OBTIENE_TIPO_DOCUMENTOS(Pn_codigo_empresa     in NUMBER,                               
                                      Pv_tipo_doc_modulo    in VARCHAR2, --SOLICOMPRA
                                      C_OBTIENE_TIPO_DOC    out ref_cursor)
  IS
  BEGIN     
          OPEN C_OBTIENE_TIPO_DOC FOR
            SELECT * 
            from COMP_TIPO_DOCUMENTOS 
            where TIPO_DOC_MODULO=Pv_tipo_doc_modulo
            AND CODIGO_EMPRESA=Pn_codigo_empresa
            order by tipo_doc_codigo;        
      
  END P_OBTIENE_TIPO_DOCUMENTOS;

  --==========================================================
  --==========================================================
  PROCEDURE P_GRABA_CAB_SOLI_COMPRA(Pv_Accion                   in varchar2,
                                    Pn_Codigo_Empresa           in number,
                                    Pn_codigo_sucursal          in NUMBER,
                                    Pn_codigo_usuario           in number,
                                    Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                    Pv_motivo                   in varchar2,
                                    Pn_usuario_destino          in varchar2,
                                    Pv_estado                   in varchar2,
                                    Pn_numero_solicitud         in out number,
                                    Pv_CodigoError              out varchar2)
  IS 
    Ln_Existe                       varchar2(1):='N';
    Ln_Secuencia                    number;
    lv_tipo_doc_descrip             varchar2(10):=null; 
    ln_tipo_doc_numera              number:=0;
    ln_estado_soli                  varchar(1):=null;
  BEGIN
        
    begin
       select estado 
       into ln_estado_soli
       from ACT_CABECERA_SOLI_COMPRA
       where numero_solicitud=Pn_numero_solicitud
       and codigo_empresa=Pn_Codigo_Empresa;
    exception when no_data_found then
       ln_estado_soli:='N';
    end;
            
    if ln_estado_soli <> 'N' then
      Pv_CodigoError:='No se puede procesar la Solicitid debido a que se encuentra Eliminada o Tramitada...';
      return;
    end if;  
  
  
    if pv_accion = 'GRABAR' then
       --Valida permisos
         p_valida_permisos_opciones(Pn_codigo_usuario, --pn_codigo_usuario
                                    'SOLI_COMPRAS', --pv_codigo_opcion
                                    'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                     Pv_CodigoError);
         if Pv_CodigoError is not null then 
            return;
         end if;
         --fin validacion permisos

                
        if pn_numero_solicitud<>0 then
         begin
           delete from ACT_DETALLE_SOLI_COMPRA
           where tipo_doc_codigo=Pv_tipo_doc_codigo
           and numero_solicitud=Pn_numero_solicitud;
         exception when others then
            Pv_CodigoError:= 'PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_COMPRA<br> Error al momento de ELIMINAR el detalle...' || sqlerrm;
            RETURN;
         end;   
         
          begin
            update ACT_CABECERA_SOLI_COMPRA
            set   CODIGO_EMPRESA=Pn_Codigo_Empresa,
            CODIGO_SUCURSAL=Pn_codigo_sucursal,
            CODIGO_USUARIO=Pn_codigo_usuario,
            TIPO_DOC_CODIGO=Pv_tipo_doc_codigo,
            FECHA=sysdate,
            MOTIVO=Pv_motivo,
            USUARIO_DESTINO=Pn_usuario_destino,
            ESTADO=Pv_estado
            where tipo_doc_codigo=Pv_tipo_doc_codigo
            and NUMERO_SOLICITUD=Pn_numero_solicitud
            and codigo_empresa=Pn_Codigo_Empresa;
                      
          exception when others then
            Pv_CodigoError:= 'PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_COMPRA<br> Error al ACTUALIZAR la Informacion..' || sqlerrm;
            RETURN;
          end;  
          
        else --nuevo registro
            begin          
                SELECT tipo_doc_abreviado, nvl(tipo_doc_numera,0)+1
                INTO lv_tipo_doc_descrip, ln_tipo_doc_numera 
                from COMP_TIPO_DOCUMENTOS 
                where tipo_doc_codigo = Pv_tipo_doc_codigo
                and TIPO_DOC_MODULO='SOLICOMPRA';
            exception when others then
                Pv_CodigoError:='-PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_COMPRA- No existe configurado el tipo de documento para la solicitud de compra... ' 
                || sqlerrm;
                return;
            end;      
              
            begin
                update COMP_TIPO_DOCUMENTOS
                set tipo_doc_numera=ln_tipo_doc_numera
                where tipo_doc_codigo = Pv_tipo_doc_codigo
                and TIPO_DOC_MODULO='SOLICOMPRA';
            exception when others then
                Pv_CodigoError:='-PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_COMPRA- Error al actualizar la secuencia... ' 
                || sqlerrm;
                return;
            end;      
            Pn_numero_solicitud:=ln_tipo_doc_numera;
            begin
                  insert into ACT_CABECERA_SOLI_COMPRA
                  values (Pn_Codigo_Empresa,
                          Pn_codigo_sucursal,
                          Pn_codigo_usuario,
                          Pv_tipo_doc_codigo,
                          Pn_numero_solicitud,
                          SYSDATE,
                          Pv_motivo,
                          Pn_usuario_destino,
                          Pv_estado
                          );
            exception when others then
                  Pv_CodigoError:= 'PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_COMPRA<br> Error al GUARDAR la Informacion en la tabla --ACT_CABECERA_SOLI_COMPRA-- : ' || sqlerrm;
            end;  
          
        end if;
    else---FIN GRABAR
        
        --Valida permisos
         p_valida_permisos_opciones(Pn_codigo_usuario, --pn_codigo_usuario
                                    'SOLI_COMPRAS', --pv_codigo_opcion
                                    'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                     Pv_CodigoError);
         if Pv_CodigoError is not null then 
            return;
         end if;
         --fin validacion permisos
         
        BEGIN
          UPDATE ACT_CABECERA_SOLI_COMPRA
          SET ESTADO='E' --ELIMINADO
          where numero_solicitud=Pn_numero_solicitud
          and codigo_empresa=Pn_Codigo_Empresa;

        EXCEPTION
        WHEN no_data_found THEN
          Pv_CodigoError:='PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_COMPRA<br> Error al ELIMINAR la Solicitud. ' || sqlerrm;
          RETURN;
        END; 
        
        begin
          update ACT_DETALLE_SOLI_COMPRA
          set estado='E'
          where numero_solicitud=Pn_numero_solicitud
          and codigo_empresa=Pn_Codigo_Empresa;
        EXCEPTION
        WHEN no_data_found THEN
          Pv_CodigoError:='PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_COMPRA<br> Error al ELIMINAR el detalle de la Solicitud. ' || sqlerrm;
          RETURN;
        END;
    end if;
  END P_GRABA_CAB_SOLI_COMPRA;

  --==========================================================
  --==========================================================
  PROCEDURE P_GRABA_CAB_SOLI_DETALLE(Pn_Codigo_Empresa           in number,
                                     Pn_codigo_sucursal          in NUMBER,
                                     Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                     Pn_numero_solicitud         in number,
                                     Pv_Dep_Codigo               in varchar2,
                                     Pn_usuario_destino          in varchar2,
                                     Pv_gb_codigo                in varchar2,
                                     Pv_descripcion              in varchar2,
                                     Pn_cantidad                 in number,
                                     Pv_prioridad                in varchar2,
                                     pn_codigo_categoria         in number,
                                     pn_codigo_software          in number,
                                     pv_amortizacion             in varchar2, 
                                     Pv_CodigoError              out varchar2)
  IS 
    Ln_Existe                       varchar2(1):='N';
    Ln_Secuencia                    number;
    lv_tipo_doc_descrip             varchar2(10):=null; 
    ln_tipo_doc_numera              number:=0;
    ln_Id_Detalle                   number:=0;                                                
  BEGIN
        if pn_numero_solicitud<>0 then
          select SEC_SOLI_COMP_DETALLE.Nextval secuencia 
          into ln_Id_Detalle
          from dual; 
        
          begin
                insert into ACT_DETALLE_SOLI_COMPRA
                values (Pn_Codigo_Empresa,
                        Pn_codigo_sucursal,
                        Pv_tipo_doc_codigo,
                        Pn_numero_solicitud,
                        sysdate,
                        Pv_Dep_Codigo,
                        Pn_usuario_destino,
                        Pv_gb_codigo,
                        Pv_descripcion,
                        Pn_cantidad,
                        Pv_prioridad,
                        'P',
                        0,
                        NULL,
                        ln_Id_Detalle,
                        NULL,
                        NULL,
                        NULL,
                        NULL,
                        NULL,
                        NULL,
                        NULL,
                        pn_codigo_categoria,--         NUMBER,
                        pn_codigo_software, --        
                        pv_amortizacion
                        );
          exception when others then
                Pv_CodigoError:= 'PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_CAB_SOLI_COMPRA<br> Error al GUARDAR la Informacion en la tabla --ACT_CABECERA_SOLI_COMPRA-- DETALLE: ' || sqlerrm;
          end;
        else
             Pv_CodigoError:='No se puede grabar detalle de la solicitud de compra sin numero de solicitud..' || sqlerrm;
             return;  
        end if;
  END P_GRABA_CAB_SOLI_DETALLE;

   --================================================================================
  --================================================================================
    PROCEDURE P_CONSULTA_SOLI_BANDEJA(Pn_CodigoEmpresa            IN NUMBER,
                                      pn_codigo_sucursal          in NUMBER,
                                      pn_codigo_usuario           in number,
                                      Pv_tipo_busqueda            in varchar2,                               
                                      Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                      Pn_numero_solicitud         in number,
                                      pd_fecha_inicial            in date,
                                      pd_fecha_final              in date,
                                      C_CABECERA                  OUT ref_cursor,
                                      C_DETALLE                   OUT ref_cursor,
                                      PV_ERROR                    OUT VARCHAR2) -- ERROR QUE DEVUELVE EL PAQUETE

  IS
    BEGIN
        --Esta Busqueda es para la Bandeja de la Solicitud de Compras
        if Pv_tipo_busqueda = 'T' then
          OPEN C_CABECERA for
            SELECT sc.*,
            (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
             from sifv_usuarios_sistema
             where codigo_usuario=sc.codigo_usuario) nombre_usuario_elabora,
            (case when sc.estado = 'N' then 'NORMAL'
                   when sc.estado = 'E' then 'ELIMINADO'
                   when sc.estado = 'T' then 'TRAMITADO'
              else 'NO DEFINIDO' end) descripcion_estado
            FROM ACT_CABECERA_SOLI_COMPRA sc
            WHERE TRUNC(FECHA) between pd_fecha_inicial and pd_fecha_final
            and estado='N'
            order by fecha;
        end if; 
        
        --Esta Busqueda es para la Bandeja de la Solicitud de Compras
        if Pv_tipo_busqueda = 'S' then
          OPEN C_CABECERA for
            SELECT sc.*,
            (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
             from sifv_usuarios_sistema
             where codigo_usuario=sc.codigo_usuario) nombre_usuario_elabora,
            (case when sc.estado = 'N' then 'NORMAL'
                   when sc.estado = 'E' then 'ELIMINADO'
                   when sc.estado = 'T' then 'TRAMITADO'
              else 'NO DEFINIDO' end) descripcion_estado
            FROM ACT_CABECERA_SOLI_COMPRA sc
            WHERE TRUNC(FECHA) between pd_fecha_inicial and pd_fecha_final
            AND CODIGO_SUCURSAL = pn_codigo_sucursal
            and estado='N'
            order by fecha;
        end if; 
        
        --Esta busqueda es para la Solicitud de Activo
       if Pv_tipo_busqueda = 'CD' then
            OPEN C_CABECERA for
             SELECT sc.*,( SELECT tipo_doc_descrip from COMP_TIPO_DOCUMENTOS
             where tipo_doc_codigo=sc.tipo_doc_codigo 
             ) tipo_doc_descrip,
             (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
             from sifv_usuarios_sistema
             where codigo_usuario=sc.codigo_usuario) nombre_usuario_elabora,
             (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
             from sifv_usuarios_sistema
             where codigo_usuario=sc.usuario_destino) usu_nombre_destino,
             (case when sc.estado = 'N' then 'NORMAL'
                   when sc.estado = 'E' then 'ELIMINADO'
                   when sc.estado = 'T' then 'TRAMITADO'
              else 'NO DEFINIDO' end) descripcion_estado
             FROM ACT_CABECERA_SOLI_COMPRA sc
             WHERE TIPO_DOC_CODIGO=Pv_tipo_doc_codigo
             AND NUMERO_SOLICITUD=Pn_numero_solicitud
             AND CODIGO_EMPRESA=Pn_CodigoEmpresa
             AND CODIGO_SUCURSAL = pn_codigo_sucursal
             and codigo_usuario=pn_codigo_usuario;
            
            OPEN C_DETALLE for
             SELECT dsc.*,(
              select DEP_DESCRIPCION 
              from act_departamentos
              where dep_codigo = dsc.dep_codigo
             )DEP_DESCRIPCION,
             (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
             from sifv_usuarios_sistema
             where codigo_usuario=dsc.usuario_destino
             )usu_nombres,
             ( select gb_descripcion from act_gruposbie
             where gb_codigo = dsc.gb_codigo) gb_descripcion,
             (SELECT descripcion_campo FROM NOM_TABLAS_COMUNES
            where codigo_tabla = 6
            and codigo_campo1=dsc.prioridad) descripcion_prioridad
             FROM ACT_DETALLE_SOLI_COMPRA dsc
             WHERE TIPO_DOC_CODIGO=Pv_tipo_doc_codigo
             AND NUMERO_SOLICITUD=Pn_numero_solicitud
             AND CODIGO_SUCURSAL = pn_codigo_sucursal;
       end if; 
       
       --Este detalle es para la Bandeja de Solicitud de Compra
       if Pv_tipo_busqueda = 'DET' then
         OPEN C_DETALLE for
             SELECT dsc.*,(
              select DEP_DESCRIPCION 
              from act_departamentos
              where dep_codigo = dsc.dep_codigo
             )DEP_DESCRIPCION,
             (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
             from sifv_usuarios_sistema
             where codigo_usuario=dsc.usuario_destino
             )usu_nombres,
             ( select gb_descripcion from act_gruposbie
             where gb_codigo = dsc.gb_codigo) gb_descripcion,
             (SELECT descripcion_campo FROM NOM_TABLAS_COMUNES
            where codigo_tabla = 6
            and codigo_campo1=dsc.prioridad) descripcion_prioridad,
            (SELECT codigo_campo FROM NOM_TABLAS_COMUNES
            where codigo_tabla = 6
            and codigo_campo1=dsc.prioridad) tiempo_prioridad
             FROM ACT_DETALLE_SOLI_COMPRA dsc
             WHERE TIPO_DOC_CODIGO=Pv_tipo_doc_codigo
             AND NUMERO_SOLICITUD=Pn_numero_solicitud
             --AND CODIGO_SUCURSAL = pn_codigo_sucursal
             AND ESTADO='P';
       end if;
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;
  END P_CONSULTA_SOLI_BANDEJA;
 
 
  --================================================================================
  --================================================================================
    PROCEDURE P_CONSULTA_SOLICITUD(Pn_CodigoEmpresa            IN NUMBER,
                                 pn_codigo_sucursal          in NUMBER,
                                 pn_codigo_usuario           in number,
                                 Pv_tipo_busqueda            in varchar2,                               
                                 Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                 Pn_numero_solicitud         in number,
                                 pd_fecha_inicial            in date,
                                 pd_fecha_final              in date,
                                 C_CABECERA                  OUT ref_cursor,
                                 C_DETALLE                   OUT ref_cursor,
                                 PV_ERROR                    OUT VARCHAR2) -- ERROR QUE DEVUELVE EL PAQUETE

  IS
    BEGIN
      --Esta busqueda es para la Solicitud de Activo
        if Pv_tipo_busqueda = 'C' then
          OPEN C_CABECERA for
            SELECT TIPO_DOC_CODIGO,NUMERO_SOLICITUD, FECHA, MOTIVO, (case when estado = 'N' then 'NORMAL'
                                                          when estado = 'E' then 'ELIMINADO'
                                                          when estado = 'T' then 'TRAMITADO'
                                                      else 'NO DEFINIDO' end) ESTADO 
            FROM ACT_CABECERA_SOLI_COMPRA
            WHERE NUMERO_SOLICITUD=Pn_numero_solicitud
            AND CODIGO_SUCURSAL = pn_codigo_sucursal
            and codigo_usuario=pn_codigo_usuario;
        end if; 
        
        --Esta busqueda es para la Solicitud de Activo
        if Pv_tipo_busqueda = 'F' then
          OPEN C_CABECERA for
            SELECT TIPO_DOC_CODIGO,NUMERO_SOLICITUD, FECHA, MOTIVO, (case when estado = 'N' then 'NORMAL'
                                                                 when estado = 'E' then 'ELIMINADO'
                                                                 when estado = 'T' then 'TRAMITADO'
                                                             else 'NO DEFINIDO' end) ESTADO 
            FROM ACT_CABECERA_SOLI_COMPRA
            WHERE TRUNC(FECHA) between pd_fecha_inicial and pd_fecha_final
            AND CODIGO_SUCURSAL = pn_codigo_sucursal
            and codigo_usuario=pn_codigo_usuario
            order by fecha;
        end if; 
        
        --Esta busqueda es para la Solicitud de Activo
       if Pv_tipo_busqueda = 'CD' then
            OPEN C_CABECERA for
             SELECT sc.*,( SELECT tipo_doc_descrip from COMP_TIPO_DOCUMENTOS
             where tipo_doc_codigo=sc.tipo_doc_codigo 
             ) tipo_doc_descrip,
             (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
             from sifv_usuarios_sistema
             where codigo_usuario=sc.codigo_usuario) nombre_usuario_elabora,
             (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
             from sifv_usuarios_sistema
             where codigo_usuario=sc.usuario_destino) usu_nombre_destino,
             (case when sc.estado = 'N' then 'NORMAL'
                   when sc.estado = 'E' then 'ELIMINADO'
                   when sc.estado = 'T' then 'TRAMITADO'
              else 'NO DEFINIDO' end) descripcion_estado
             FROM ACT_CABECERA_SOLI_COMPRA sc
             WHERE TIPO_DOC_CODIGO=Pv_tipo_doc_codigo
             AND NUMERO_SOLICITUD=Pn_numero_solicitud
             AND CODIGO_EMPRESA=Pn_CodigoEmpresa
             AND CODIGO_SUCURSAL = pn_codigo_sucursal
             and codigo_usuario=pn_codigo_usuario;
            
            OPEN C_DETALLE for
             SELECT dsc.*,(
              select DEP_DESCRIPCION 
              from act_departamentos
              where dep_codigo = dsc.dep_codigo
             )DEP_DESCRIPCION,
             (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
             from sifv_usuarios_sistema
             where codigo_usuario=dsc.usuario_destino
             )usu_nombres,
             ( select gb_descripcion from act_gruposbie
             where gb_codigo = dsc.gb_codigo) gb_descripcion,
             (SELECT descripcion_campo FROM NOM_TABLAS_COMUNES
              where codigo_tabla = 6
              and codigo_campo1=dsc.prioridad) descripcion_prioridad,
              (select descripcion_categoria 
              from act_categorias_software
              where codigo_categoria = dsc.codigo_categoria) descripcion_categoria,
              (select descripcion_software 
              from act_software
              where codigo_categoria = dsc.codigo_categoria
              and codigo_software = dsc.codigo_software) descripcion_software,
              decode(amortizacion,'ME', 'Mesual', 'AN','Anual', 'PE','Perpetuo') descripcion_amortizacion
             FROM ACT_DETALLE_SOLI_COMPRA dsc
             WHERE TIPO_DOC_CODIGO=Pv_tipo_doc_codigo
             AND NUMERO_SOLICITUD=Pn_numero_solicitud
             AND CODIGO_SUCURSAL = pn_codigo_sucursal;
       end if; 
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;

  END P_CONSULTA_SOLICITUD;

  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_USUARIOS_SISTEMA(pn_codigo_empresa    in number,
                                     C_USUARIOS    out ref_cursor)
  IS
  BEGIN     
          OPEN C_USUARIOS FOR
           select codigo_usuario,dep_codigo || ':'|| usu_apellidos || ' ' ||usu_nombres nombre_usuario 
           from sifv_usuarios_sistema
           where tipo_usuario='F'
           and estado='A'
           and codigo_empresa = pn_codigo_empresa
           order by usu_apellidos;
      
  END P_LISTA_USUARIOS_SISTEMA;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_USUARIOS_AUTORIZADOS(pn_codigo_empresa    in number,
                                   pn_codigo_usuario    in number,
                                   pv_autorizado        out varchar,
                                   Pv_Error             out varchar)
  IS
     ln_existe       number;
  BEGIN     
      select count(*)
      into ln_existe
      from ACT_USU_SOLI_COMPRA
      where codigo_usuario=pn_codigo_usuario;
      
      if ln_existe <> 0 then
        pv_autorizado:='S';
      else
        pv_autorizado:='N';
      end if;
      
   EXCEPTION WHEN OTHERS THEN
        Pv_Error:= 'P_USUARIOS_AUTORIZADOS.P_USUARIOS_AUTORIZADOS<br>Error al validar al usuario ' || sqlerrm;
  END P_USUARIOS_AUTORIZADOS;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_ACT_SOLI_DETALLE(Pn_Codigo_Empresa           in number,
                               Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                               Pn_numero_solicitud         in number,
                               pv_estado                   in varchar2,
                               pn_usu_act_estado           in number,
                               pn_id                       in number,
                               pv_observacion_act          in varchar2,
                               pv_estado_proceso           in varchar2,
                               pv_dep_cod_realiza_comp     in varchar2,
                               pn_codigo_usu_realiza_comp  in number,
                               pn_cantidad_entrega         in number,
                               pn_cantidad_realiza_compra  in number,
                               pv_estado_realiza_compra    in varchar2,
                               Pv_CodigoError              out varchar2)
  IS 
  BEGIN
        
     --Valida permisos
     p_valida_permisos_opciones(pn_usu_act_estado, --pn_codigo_usuario
                                'BAND_SOLI_COMPRA', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 Pv_CodigoError);
     if Pv_CodigoError is not null then 
        return;
     end if;
     --fin validacion permisos
     
        begin
          update ACT_DETALLE_SOLI_COMPRA
          set estado=pv_estado,
              usu_act_estado=pn_usu_act_estado,
              fecha_act_estado=sysdate,
              observacion_act=pv_observacion_act,
              estado_proceso=pv_estado_proceso,
              dep_cod_realiza_comp=pv_dep_cod_realiza_comp,--    VARCHAR2(30),
              codigo_usu_realiza_comp=pn_codigo_usu_realiza_comp,-- NUMBER(5),
              cantidad_entrega=pn_cantidad_entrega,--        NUMBER(16),
              cantidad_realiza_compra=pn_cantidad_realiza_compra,-- NUMBER(16
              estado_realiza_compra = pv_estado_realiza_compra
          where tipo_doc_codigo=pv_tipo_doc_codigo
          and numero_solicitud=pn_numero_solicitud
          and codigo_empresa=Pn_Codigo_Empresa
          and id=pn_id;
                        
        exception when others then
              Pv_CodigoError:= 'PAQUETE : PK_ACTIVOSFIJOS.P_ACT_SOLI_DETALLE<br> Error al actualizar la informacion...' || sqlerrm;
        end;
  END P_ACT_SOLI_DETALLE;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_ACT_SOLI_CABECERA(Pn_Codigo_Empresa           in number,
                                Pv_tipo_doc_codigo          in varchar2, --codigo de documento
                                Pn_numero_solicitud         in number,
                                Pv_CodigoError              out varchar2)
  IS
    ln_existe         number:=0; 
  BEGIN
    begin
      select count(*) 
      into ln_existe
      from ACT_DETALLE_SOLI_COMPRA
      where tipo_doc_codigo=pv_tipo_doc_codigo
      and numero_solicitud=Pn_numero_solicitud
      and codigo_empresa=Pn_Codigo_Empresa
      and estado='P';
    exception when others then
      Pv_CodigoError:= 'PAQUETE : PK_ACTIVOSFIJOS.P_ACT_SOLI_CABECERA<br> Error al momento de buscar el detalle...' || sqlerrm;
      return;
    end;  
  
    begin
      if ln_existe = 0 then
        update ACT_CABECERA_SOLI_COMPRA
        set estado='T'
        where tipo_doc_codigo=pv_tipo_doc_codigo
        and numero_solicitud=Pn_numero_solicitud
        and codigo_empresa=Pn_Codigo_Empresa;
      end if;              
    exception when others then
      Pv_CodigoError:= 'PAQUETE : PK_ACTIVOSFIJOS.P_ACT_SOLI_CABECERA<br> Error al actualizar la informacion de la Cabecera...' || sqlerrm;
      return;
    end;
  END P_ACT_SOLI_CABECERA;

    --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACT_SOLI_ENTREGA(pv_estado           in varchar2,
                                     pv_estado_proceso   in varchar2,
                                     pn_usuario_destino  in number,
                                     pv_tipo_doc_codigo  in varchar2,              
                                     C_ACT_SOLI          out ref_cursor)
  IS
  BEGIN
    if  pv_estado_proceso = 'E' then--entrega    
      OPEN C_ACT_SOLI FOR
        select * from (
        SELECT dsc.NUMERO_SOLICITUD,dsc.ID,dsc.descripcion,dsc.DEP_CODIGO,dsc.USUARIO_DESTINO,dsc.GB_CODIGO,dsc.CANTIDAD_ENTREGA,dsc.PRIORIDAD,(
        select DEP_DESCRIPCION 
        from act_departamentos
        where dep_codigo = dsc.dep_codigo
        )DEP_DESCRIPCION,
        (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
        from sifv_usuarios_sistema
        where codigo_usuario=dsc.usuario_destino
        )usu_nombres,
        ( select gb_descripcion from act_gruposbie
        where gb_codigo = dsc.gb_codigo) gb_descripcion,
        (SELECT descripcion_campo FROM NOM_TABLAS_COMUNES
        where codigo_tabla = 6
        and codigo_campo1=dsc.prioridad) descripcion_prioridad
        from ACT_DETALLE_SOLI_COMPRA dsc
        where estado=pv_estado
        and estado_proceso='E'--E saco todos los que se van hacer la entrega
        --or estado_realiza_compra='S'
        and cantidad_entrega > 0
        --and usuario_destino = pn_usuario_destino
        
        union
        
        select tcd.numero_solicitud, tcd.id,dsc.descripcion,dsc.dep_codigo, dsc.usuario_destino, dsc.gb_codigo,tcd.cantidad_realiza_compra CANTIDAD_ENTREGA, dsc.prioridad,
       (select DEP_DESCRIPCION 
        from act_departamentos
        where dep_codigo = dsc.dep_codigo
        ) DEP_DESCRIPCION ,
        (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
        from sifv_usuarios_sistema
        where codigo_usuario=dsc.usuario_destino
        )usu_nombres,
        ( select gb_descripcion from act_gruposbie
        where gb_codigo = dsc.gb_codigo) gb_descripcion,
        (SELECT descripcion_campo FROM NOM_TABLAS_COMUNES
        where codigo_tabla = 6
        and codigo_campo1=dsc.prioridad) descripcion_prioridad  
        from ACT_DETALLE_SOLI_COMPRA dsc, 
                      ACT_TRAMITE_COMPRA_DET tcd       
        where dsc.numero_solicitud = tcd.numero_solicitud
        and dsc.id = tcd.id
        and tcd.estado_trami_comp_det='C'
       )order by numero_solicitud;

    end if;

    if  pv_estado_proceso = 'C' then--realiza compra    
      OPEN C_ACT_SOLI FOR
        SELECT dsc.*,(
        select DEP_DESCRIPCION 
        from act_departamentos
        where dep_codigo = dsc.dep_codigo
        )DEP_DESCRIPCION,
        (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
        from sifv_usuarios_sistema
        where codigo_usuario=dsc.usuario_destino
        )usu_nombres,
        ( select gb_descripcion from act_gruposbie
        where gb_codigo = dsc.gb_codigo) gb_descripcion,
        (SELECT descripcion_campo FROM NOM_TABLAS_COMUNES
        where codigo_tabla = 6
        and codigo_campo1=dsc.prioridad) descripcion_prioridad
        from ACT_DETALLE_SOLI_COMPRA dsc
        where tipo_doc_codigo = pv_tipo_doc_codigo
        and estado=pv_estado
        and estado='A'--Estado del Detalle
        and estado_realiza_compra='C'--C significa que se realizara una compra
        and cantidad_realiza_compra > 0
        order by numero_solicitud;
    end if;
  END P_LISTA_ACT_SOLI_ENTREGA;

  --==========================================================
  --==========================================================
  PROCEDURE P_GRABA_TRAMITE_COMPRA_CAB(pv_accion                     in varchar2,
                                       pv_prov_codigo                in varchar,
                                       pn_valor                      in number,
                                       pv_observaciones              in varchar,
                                       pn_codigo_usuario             in number,
                                       pn_codigo_empresa             in number,
                                       pn_codigo_sucursal            in number,
                                       pv_codigo_maquina             in varchar2,
                                       pv_estado                     in varchar2,
                                       pv_descripcion_trami_compra   in varchar2,
                                       pv_primera_vez                in varchar2,
                                       pn_act_codigo_tramite_comp    in out number,
                                       pv_codigo_error               out varchar2)
  IS
      ln_act_codigo_tramite_comp    number:=0;                                            
  BEGIN
    if pv_accion = 'GRABAR' then
      --Valida permisos
       p_valida_permisos_opciones(pn_codigo_usuario, --pn_codigo_usuario
                                  'TRAMI_COMP_ACT_FIJOS', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_codigo_error);
       if pv_codigo_error is not null then 
          return;
       end if;
       --fin validacion permisos
      
      if pv_primera_vez = 'S' then
        if pn_act_codigo_tramite_comp = -1 then
          begin
            select nvl(max(act_codigo_tramite_comp),0) + 1
            into ln_act_codigo_tramite_comp
            from act_tramite_compra;
            
            pn_act_codigo_tramite_comp:=ln_act_codigo_tramite_comp;
            
          exception when others then
            pv_codigo_error:='PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_TRAMITE_COMPRA_CAB<br>Error al momento de generar el codigo...<br>' || sqlerrm;
            return;
          end;  
        end if;
          begin
            delete from ACT_TRAMITE_COMPRA
            where act_codigo_tramite_comp = pn_act_codigo_tramite_comp;
          exception when others then
            pv_codigo_error:='PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_TRAMITE_COMPRA_CAB<br>Error al momento de eliminar el registro...<br>' || sqlerrm;
            return;
          end;
          
          begin
            delete from ACT_TRAMITE_COMPRA_DET--Eliminamos el detalle
            where act_codigo_tramite_comp = pn_act_codigo_tramite_comp;
          exception when others then
            pv_codigo_error:='PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_TRAMITE_COMPRA_CAB<br>Error al momento de eliminar el detalle...<br>' || sqlerrm;
            return;
          end;
      end if; 
       
      begin
            insert into ACT_TRAMITE_COMPRA
            values (pn_act_codigo_tramite_comp,--        NUMBER(10),
                    pv_prov_codigo,--             VARCHAR2(10),
                    pn_valor,--                   NUMBER(16,2),
                    pv_observaciones,--           VARCHAR2(500),
                    pn_codigo_usuario,--          NUMBER(5),
                    pn_codigo_empresa,--          NUMBER(5),
                    pn_codigo_sucursal,--         NUMBER(5),
                    pv_codigo_maquina,--          VARCHAR2(100),
                    sysdate,--fecha_ingreso           DATE,
                    
                    --modificamos por que la forma de selccion de proformas se omite
                    pv_observaciones,-- VARCHAR2(200),
                    pn_codigo_usuario,--    NUMBER(5),
                    pn_codigo_sucursal,--    NUMBER(5),
                    pv_codigo_maquina,--    VARCHAR2(200),
                    sysdate,--         DATE,
                    -----
                    
                    pv_estado,--                  VARCHAR2(1)
                    null,--     NUMBER(5),
                    null,--     NUMBER(5),
                    null,--    VARCHAR2(100),
                    null,--          DATE,
                    null,--  VARCHAR2(200)
                     'T',--'P',--se modifica a T para que no seleccione la proforma y se cargue en la pantalla de autorizaciones
                    pv_descripcion_trami_compra,
                    1,
                    null
                    );
      exception when others then
        pv_codigo_error:= 'PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_TRAMITE_COMPRA_CAB<br> Error al GUARDAR la Informacion en la tabla --ACT_TRAMITE_COMPRA-- : ' || sqlerrm;
      end;
    else
      --Valida permisos
       p_valida_permisos_opciones(pn_codigo_usuario, --pn_codigo_usuario
                                  'TRAMI_COMP_ACT_FIJOS', --pv_codigo_opcion
                                  'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_codigo_error);
       if pv_codigo_error is not null then 
          return;
       end if;
       --fin validacion permisos
      begin--Anulamos las proformas
        update ACT_TRAMITE_COMPRA
        set estado_tramite_comp='E'
        where act_codigo_tramite_comp = pn_act_codigo_tramite_comp;
      exception when others then
        pv_codigo_error:='No se puede anular el tramite Numero:' || pn_act_codigo_tramite_comp || ' debido al siguente error...<br>'|| sqlerrm;
        return;  
      end;
      
      begin--Anulamos el detalle
        update ACT_TRAMITE_COMPRA_DET
        set estado_trami_comp_det='E'
        where act_codigo_tramite_comp = pn_act_codigo_tramite_comp;
      exception when others then
        pv_codigo_error:='No se puede anular el detalle del tramite debido al siguente error...<br>'|| sqlerrm;
        return;  
      end;
      
      
    end if;
  END P_GRABA_TRAMITE_COMPRA_CAB;

  --==========================================================
  --==========================================================
  PROCEDURE P_GRABA_TRAMITE_COMPRA_DET(pv_accion                     in varchar2,
                                       pn_act_codigo_tramite_comp    in number,
                                       pn_numero_solicitud           in number,
                                       pn_id                         in number,
                                       pn_codigo_empresa             in number,
                                       pv_gb_codigo                  in varchar2,
                                       pn_cantidad_realiza_compra    in number,                                 
                                       pv_codigo_error               out varchar2)
  IS
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
            insert into ACT_TRAMITE_COMPRA_DET
            values (pn_act_codigo_tramite_comp,-- NUMBER,
                    pn_numero_solicitud,--        NUMBER(10),
                    pn_id,--                      NUMBER,
                    pn_codigo_empresa,--          NUMBER(5),
                    pv_gb_codigo, --               VARCHAR2(30)
                    pn_cantidad_realiza_compra,
                    'P');
      exception when others then
        pv_codigo_error:= 'PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_TRAMITE_COMPRA_DET<br> Error al GUARDAR la Informacion en la tabla --ACT_TRAMITE_COMPRA_DET-- : ' || sqlerrm;
      end;
        
        ---dejamos actualizando el estado en el detalle de la solicitud de compra 
        begin
          update ACT_DETALLE_SOLI_COMPRA
          set estado_realiza_compra='T'
          where numero_solicitud=pn_numero_solicitud
          and id =pn_id;
        exception when others then
          pv_codigo_error:='No se puede actualizar el detalle de la solicitud de compra debido al siguente error...<br>'|| sqlerrm;
          return;  
        end;
    else
      --Cuando se elimina un tramite de compra solo cambiamos el estado del campo
      --estado_realiza_compra a 'C' de la tabla --ACT_DETALLE_SOLI_COMPRA--
      --para que se habilite para una nuevo tramite.
      begin
        update ACT_DETALLE_SOLI_COMPRA
        set estado_realiza_compra='C'
        where numero_solicitud=pn_numero_solicitud
        and id =pn_id;
      exception when others then
        pv_codigo_error:='No se puede cambiar el estado del detalle de la solicitud de la compra...<br>'|| sqlerrm;
        return;
      end;
    end if;
  END P_GRABA_TRAMITE_COMPRA_DET;

  --==========================================================
  --==========================================================
  PROCEDURE P_ELIMINA_REG_DET_SOLI_COMP(pn_act_codigo_tramite_comp    in number,
                                        pn_numero_solicitud           in number,
                                        pn_id                         in number,
                                        pv_codigo_error               out varchar2)
  IS
  BEGIN
      ---ACTUALIZA ES ESTADO A 'C' CUANDO ELMINA DEL DETALLE DEL TRAMITE DE COMPRA
      ---este procedimiento de se utiliza cuando se elimina un detalle.
      begin
        update ACT_DETALLE_SOLI_COMPRA
        set estado_realiza_compra='C'
        where numero_solicitud=pn_numero_solicitud
        and id =pn_id;
      exception when others then
        pv_codigo_error:='No se puede actualizar el detalle de la solicitud de compra...<br>'|| sqlerrm;
      return;  
    end;
    
    begin
      delete from ACT_TRAMITE_COMPRA_DET--Eliminamos el detalle
      where act_codigo_tramite_comp = pn_act_codigo_tramite_comp
      and numero_solicitud=pn_numero_solicitud
      and id =pn_id;
    exception when others then
      pv_codigo_error:='PAQUETE : PK_ACTIVOSFIJOS.P_GRABA_TRAMITE_COMPRA_CAB<br>Error al momento de eliminar el detalle...<br>' || sqlerrm;
      return;
    end;
  END P_ELIMINA_REG_DET_SOLI_COMP;

  
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_TRAMITE_COMPRA(pv_tipo_busqueda              in varchar2,
                                   pn_act_codigo_tramite_comp    in number,
                                   pd_fecha_inicial              in date, 
                                   pd_fecha_final                in date,                         
                                   c_cabecera                    out ref_cursor,
                                   c_detalle                     out ref_cursor,
                                   pv_codigo_error               out varchar2)
  IS
  BEGIN
    --  colores
       --  
       --#9FF781 verde 41 60
       --#FAAC58 naranja
       --#ec7063 rojo
    if pv_tipo_busqueda = 'FE' then
      begin
        OPEN c_cabecera FOR
          select atc.act_codigo_tramite_comp, max(atc.fecha_ingreso) fecha_ingreso, 
          decode(max(atc.estado_tramite_comp),'P','PENDIENTE','E','ELIMINADO','T','TRAMITADO') estado_tramite_comp,
          max(atc.descripcion_trami_compra) descripcion_trami_compra, 
          decode(max(atc.estado_tramite_comp),'P','#FAAC58','E','#ec7063','T','#9FF781') color
          from ACT_TRAMITE_COMPRA atc
          where trunc(atc.fecha_ingreso) between pd_fecha_inicial and pd_fecha_final
          group by atc.act_codigo_tramite_comp
          order by atc.act_codigo_tramite_comp;
      exception when others then
        pv_codigo_error:= 'PAQUETE : PK_ACTIVOSFIJOS.P_LISTA_TRAMITE_COMPRA<br> Error al recupera la informacion por fechas...' || sqlerrm;
      end;
    end if;
    
    if pv_tipo_busqueda = 'CD' then
      begin
        OPEN c_cabecera FOR
          select atc.act_codigo_tramite_comp, atc.prov_codigo,
                 (select prov_nombres_razon_soc 
                 from comp_proveedores
                 where prov_codigo = atc.prov_codigo) prov_nombres_razon_soc,
                 atc.valor, atc.observaciones, atc.estado_tramite_comp,atc.descripcion_trami_compra  
          from ACT_TRAMITE_COMPRA atc
          where atc.act_codigo_tramite_comp = pn_act_codigo_tramite_comp;
              
        OPEN c_detalle FOR      
          select tcd.act_codigo_tramite_comp, tcd.numero_solicitud,tcd.id, dsc.dep_codigo,
               (select dep_descripcion 
                from act_departamentos
                where dep_codigo = dsc.dep_codigo) dep_descripcion,
                dsc.usuario_destino,
                (select usu_apellidos || ' ' || usu_nombres 
                from sifv_usuarios_sistema
                where codigo_usuario=dsc.usuario_destino) nombres_usuario_destino,
                dsc.gb_codigo,
                (select gb_descripcion from act_gruposbie
                 where gb_codigo = dsc.gb_codigo) gb_descripcion,
                 tcd.cantidad_realiza_compra
          from ACT_DETALLE_SOLI_COMPRA dsc, 
               ACT_TRAMITE_COMPRA_DET tcd
          where tcd.act_codigo_tramite_comp=pn_act_codigo_tramite_comp
          and dsc.numero_solicitud = tcd.numero_solicitud
          and dsc.id = tcd.id              
          order by tcd.act_codigo_tramite_comp;
      exception when others then
        pv_codigo_error:= 'PAQUETE : PK_ACTIVOSFIJOS.P_LISTA_TRAMITE_COMPRA<br> Error al recupera la informacion cabecera detalle...' || sqlerrm;
      end;
    end if;
  END P_LISTA_TRAMITE_COMPRA;

  --==========================================================
  --==========================================================
  PROCEDURE P_BUSCA_TRAMITE_COMPRA(pv_tipo_busqueda              in varchar2,
                                   pn_act_codigo_tramite_comp    in number,
                                   pd_fecha_inicial              in date, 
                                   pd_fecha_final                in date,
                                   pv_estado_tramite_comp        in varchar2,
                                   c_datos                       out ref_cursor,
                                   pv_codigo_error               out varchar2)
  IS
  BEGIN
    if pv_tipo_busqueda = 'FE' then
      begin
        OPEN c_datos FOR
          select atc.act_codigo_tramite_comp, max(atc.fecha_ingreso) fecha_ingreso, 
          decode(max(atc.estado_tramite_comp),'P','PENDIENTE','E','ELIMINADO','T','TRAMITADO') estado_tramite_comp,
          max(atc.descripcion_trami_compra) descripcion_trami_compra 
          from ACT_TRAMITE_COMPRA atc
          where trunc(atc.fecha_ingreso) between pd_fecha_inicial and pd_fecha_final
          and atc.estado_tramite_comp = pv_estado_tramite_comp
          group by atc.act_codigo_tramite_comp
          order by atc.act_codigo_tramite_comp;
      exception when others then
        pv_codigo_error:= 'PAQUETE : PK_ACTIVOSFIJOS.P_BUSCA_TRAMITE_COMPRA<br> Error al recupera la informacion por fechas...' || sqlerrm;
      end;
    end if;
    
    if pv_tipo_busqueda = 'CD' then
      begin
        OPEN c_datos FOR      
          select tc.act_codigo_tramite_comp,tc.prov_codigo,
                (select prov_nombres_razon_soc 
                from comp_proveedores
                where prov_codigo = tc.prov_codigo) prov_nombres_razon_soc,
                tc.valor,tc.observaciones, tc.estado, tc.observaciones_actualiza
          from ACT_TRAMITE_COMPRA tc
          where tc.act_codigo_tramite_comp=pn_act_codigo_tramite_comp
          order by prov_nombres_razon_soc;
      exception when others then
        pv_codigo_error:= 'PAQUETE : PK_ACTIVOSFIJOS.P_BUSCA_TRAMITE_COMPRA<br> Error al recupera la informacion cabecera detalle...' || sqlerrm;
      end;
    end if;
  END P_BUSCA_TRAMITE_COMPRA;

  --==========================================================
  --==========================================================
  PROCEDURE P_ACTUALIZA_TRAMITE_COMPRA(pn_act_codigo_tramite_comp   in number,
                                       pv_observaciones_actualiza   in varchar2,
                                       pn_codigo_usu_actualiza      in number,
                                       pn_codigo_suc_actualiza      in number,
                                       pv_codigo_maq_actualiza      in varchar2,
                                       pv_estado                    in varchar2,
                                       pv_prov_codigo               in varchar2,
                                       pv_codigo_error              out varchar2)
  IS                                            
  BEGIN
      --Valida permisos
     p_valida_permisos_opciones(pn_codigo_usu_actualiza, --pn_codigo_usuario
                                'ADJU_COMPRAS_ACT_FIJOS', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_codigo_error);
     if pv_codigo_error is not null then 
        return;
     end if;
     --fin validacion permisos
     
      if pn_act_codigo_tramite_comp = 0 then
        pv_codigo_error:='No se puede actualizar el tramite de la compra debido a que no existe el numero de tramite de compra...<br>' || sqlerrm;
           return;  
      end if;
     
      begin--Actualizamos la proforma seleccionada
        update ACT_TRAMITE_COMPRA
        set observaciones_actualiza = pv_observaciones_actualiza,
            codigo_usu_actualiza = pn_codigo_usu_actualiza,--   NUMBER(5),
            codigo_suc_actualiza = pn_codigo_suc_actualiza,--    NUMBER(5),
            codigo_maq_actualiza = pv_codigo_maq_actualiza,--    VARCHAR2(200),
            fecha_actualiza = sysdate,--fecha_actualiza         DATE,
            estado = pv_estado--                  VARCHAR2(1)
        where act_codigo_tramite_comp=pn_act_codigo_tramite_comp 
        and prov_codigo=pv_prov_codigo;
      exception when others then
        pv_codigo_error:='No se puede actualizar el tramite Numero:' || pn_act_codigo_tramite_comp || ' debido al siguente error...<br>'|| sqlerrm;
        return;  
      end;
      
      begin--Actualizamos estado del tramite de compra cabecera
        update ACT_TRAMITE_COMPRA
        set estado_tramite_comp = 'T'
        where act_codigo_tramite_comp=pn_act_codigo_tramite_comp; 
      exception when others then
        pv_codigo_error:='No se puede actualizar el tramite de compra...<br>'|| sqlerrm;
        return;  
      end;
      
      begin--Actualizamos estado del tramite de compra detalle
        update ACT_TRAMITE_COMPRA_DET
        set estado_trami_comp_det = 'T'
        where act_codigo_tramite_comp=pn_act_codigo_tramite_comp; 
      exception when others then
        pv_codigo_error:='No se puede actualizar el tramite de compra detalle...<br>'|| sqlerrm;
        return;  
      end;
  END P_ACTUALIZA_TRAMITE_COMPRA;
 
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACT_COMP_ADJU(pn_codigo_usuario      in number,
                                  pv_tipo_doc_codigo     in varchar2,                                     
                                  pv_codigo_error        out varchar2,              
                                  C_ACT_COMP_ADJU        out ref_cursor)
  IS
  BEGIN
    open C_ACT_COMP_ADJU for
      select tc.act_codigo_tramite_comp, prov_codigo,
        (select prov_nombres_razon_soc from comp_proveedores
         where prov_codigo= tc.prov_codigo) prov_nombres_razon_soc,
         tc.valor, tc.observaciones,tc.codigo_usuario,
         (select usu_apellidos ||' '|| usu_nombres 
         from sifv_usuarios_sistema
         where codigo_usuario=tc.codigo_usuario) nombres_usuario_ingresa,
         tc.fecha_ingreso, tc.observaciones_actualiza,tc.codigo_usu_actualiza,
         (select usu_apellidos ||' '|| usu_nombres 
         from sifv_usuarios_sistema
         where codigo_usuario=tc.codigo_usu_actualiza) nombres_usuario_actualiza,
         tc.fecha_actualiza, tc.estado_tramite_comp 
        from ACT_TRAMITE_COMPRA tc, act_usuario_auto_monto_compra ac
        where tc.valor between ac.monto_min and ac.monto_max
        and ac.codigo_usuario = pn_codigo_usuario
        and tc.estado='A'
        and tc.estado_tramite_comp='T'
        and tc.act_codigo_tramite_comp in (select distinct(td.act_codigo_tramite_comp)
                                          from ACT_DETALLE_SOLI_COMPRA sc,
                                               ACT_TRAMITE_COMPRA_DET td
                                          where sc.numero_solicitud = td.numero_solicitud
                                          and sc.tipo_doc_codigo = pv_tipo_doc_codigo
                                          and sc.id = td.id)
        order by tc.act_codigo_tramite_comp;
  EXCEPTION WHEN OTHERS THEN
       pv_codigo_error:='Error al momento de obtener los datos...' || sqlerrm;   
  END P_LISTA_ACT_COMP_ADJU;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_ACTUALIZA_AUTO_COMPRA(pn_act_codigo_tramite_comp   in number,
                                    pn_codigo_usu_autoriza       in number,
                                    pn_codigo_suc_autoriza       in number,
                                    pv_codigo_maq_autotriza      in varchar2,
                                    pv_observaciones_autoriza    in varchar2,
                                    pv_estado                    in varchar2,
                                    pv_prov_codigo               in varchar2,
                                    pn_codigo_autoriza_obs       in number,
                                    pv_codigo_error              out varchar2)
  IS 
     lv_estado_tramite_comp     varchar2(1);                                                  
  BEGIN
     --Valida permisos
     p_valida_permisos_opciones(pn_codigo_usu_autoriza, --pn_codigo_usuario
                                'ACT_AUTO_PROF', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_codigo_error);
     if pv_codigo_error is not null then 
        return;
     end if;
     --fin validacion permisos
      if pn_act_codigo_tramite_comp = 0 then
        pv_codigo_error:='No se puede Autorizar el tramite de la compra debido a que no existe el numero de tramite de compra.';
           return;  
      end if;
     
      begin
        update ACT_TRAMITE_COMPRA
        set codigo_usu_autoriza = pn_codigo_usu_autoriza,--     NUMBER(5),
            codigo_suc_autoriza = pn_codigo_suc_autoriza,--     NUMBER(5),
            codigo_maq_autotriza = pv_codigo_maq_autotriza,--    VARCHAR2(100),
            fecha_autoriza = sysdate,--fecha_autoriza          DATE,
            observaciones_autoriza = pv_observaciones_autoriza,--  VARCHAR2(200)
            estado = pv_estado,--                  VARCHAR2(1)
            codigo_autoriza_observaciones = pn_codigo_autoriza_obs
        where act_codigo_tramite_comp = pn_act_codigo_tramite_comp
        and prov_codigo = pv_prov_codigo;
      exception when others then
        pv_codigo_error:='No se puede Autorizar el tramite Numero:' || pn_act_codigo_tramite_comp || ' debido al siguente error...<br> Error : '|| sqlerrm;
        return;  
      end;
      
      begin
        if pv_estado='C' then
          lv_estado_tramite_comp:='A';
        else
          lv_estado_tramite_comp:='N';
        end if;
        
        update ACT_TRAMITE_COMPRA
        set estado_tramite_comp = lv_estado_tramite_comp
        where act_codigo_tramite_comp = pn_act_codigo_tramite_comp;
        
        update ACT_TRAMITE_COMPRA_DET
        set estado_trami_comp_det = lv_estado_tramite_comp
        where act_codigo_tramite_comp = pn_act_codigo_tramite_comp;
        
      exception when others then
        pv_codigo_error:='No se puede Actualizar el estados del tramite Numero:' || pn_act_codigo_tramite_comp || ' debido al siguente error...<br> Error : '|| sqlerrm;
        return;  
      end;
      
  END P_ACTUALIZA_AUTO_COMPRA;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_COMPRAS_AUTORIZADAS(pv_tipo_busqueda              in varchar2,
                                        pn_codigo_usuario             in number,
                                        pn_act_codigo_tramite_comp    in number,
                                        pd_fecha_auto_inicial         in date,
                                        pd_fecha_auto_final           in date,
                                        pv_prov_codigo                in varchar2,
                                        pv_tipo_doc_codigo            in varchar2,                                     
                                        pv_codigo_error               out varchar2,              
                                        C_COMP_AUTO                   out ref_cursor)
  IS
  BEGIN
    if pv_tipo_busqueda = 'COD' then
      open C_COMP_AUTO for
        select tc.act_codigo_tramite_comp, prov_codigo,
              (select prov_nombres_razon_soc from comp_proveedores
               where prov_codigo= tc.prov_codigo) prov_nombres_razon_soc,
               tc.valor,tc.codigo_usu_autoriza,
               (select usu_apellidos ||' '|| usu_nombres 
               from sifv_usuarios_sistema
               where codigo_usuario=tc.codigo_usu_autoriza) nombres_usuario_autoriza,
               tc.fecha_autoriza,tc.observaciones_autoriza
        from ACT_TRAMITE_COMPRA tc
        where tc.estado='C'
        and tc.act_codigo_tramite_comp=pn_act_codigo_tramite_comp
        and act_codigo_tramite_comp in (select distinct(td.act_codigo_tramite_comp)
                                  from ACT_DETALLE_SOLI_COMPRA sc,
                                       ACT_TRAMITE_COMPRA_DET td
                                  where sc.numero_solicitud = td.numero_solicitud
                                  and sc.tipo_doc_codigo = pv_tipo_doc_codigo
                                  and sc.id = td.id)
        order by tc.act_codigo_tramite_comp;
    end if;
    
    if pv_tipo_busqueda = 'FEC' then
      open C_COMP_AUTO for
        select tc.act_codigo_tramite_comp, prov_codigo,
              (select prov_nombres_razon_soc from comp_proveedores
              where prov_codigo= tc.prov_codigo) prov_nombres_razon_soc,
              tc.valor,tc.codigo_usu_autoriza,
              (select usu_apellidos ||' '|| usu_nombres 
              from sifv_usuarios_sistema
              where codigo_usuario=tc.codigo_usu_autoriza) nombres_usuario_autoriza,
              tc.fecha_autoriza,tc.observaciones_autoriza
        from ACT_TRAMITE_COMPRA tc
        where tc.estado='C'
        and trunc(tc.fecha_autoriza) between pd_fecha_auto_inicial and pd_fecha_auto_final
        and act_codigo_tramite_comp in (select distinct(td.act_codigo_tramite_comp)
                                  from ACT_DETALLE_SOLI_COMPRA sc,
                                       ACT_TRAMITE_COMPRA_DET td
                                  where sc.numero_solicitud = td.numero_solicitud
                                  and sc.tipo_doc_codigo = pv_tipo_doc_codigo
                                  and sc.id = td.id)
        order by tc.act_codigo_tramite_comp;
    end if;
    
    if pv_tipo_busqueda = 'PROV' then
      open C_COMP_AUTO for
        select tc.act_codigo_tramite_comp, prov_codigo,
              (select prov_nombres_razon_soc from comp_proveedores
              where prov_codigo= tc.prov_codigo) prov_nombres_razon_soc,
              tc.valor,tc.codigo_usu_autoriza,
              (select usu_apellidos ||' '|| usu_nombres 
              from sifv_usuarios_sistema
              where codigo_usuario=tc.codigo_usu_autoriza) nombres_usuario_autoriza,
              tc.fecha_autoriza,tc.observaciones_autoriza
        from ACT_TRAMITE_COMPRA tc
        where tc.estado='C'
        and tc.prov_codigo=pv_prov_codigo
        and act_codigo_tramite_comp in (select distinct(td.act_codigo_tramite_comp)
                                  from ACT_DETALLE_SOLI_COMPRA sc,
                                       ACT_TRAMITE_COMPRA_DET td
                                  where sc.numero_solicitud = td.numero_solicitud
                                  and sc.tipo_doc_codigo = pv_tipo_doc_codigo
                                  and sc.id = td.id)
        order by tc.act_codigo_tramite_comp;
    end if;
  EXCEPTION WHEN OTHERS THEN
       pv_codigo_error:='Error al momento de obtener los datos...' || sqlerrm;   
  END P_LISTA_COMPRAS_AUTORIZADAS;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACTIVOS_ENTREGA(pv_tipo_busqueda           in varchar2,
                                    pn_numero_solicitud        in decimal,
                                    pd_fecha_inicial           in date,              
                                    pd_fecha_final             in date,
                                    pn_codigo_usuario          in decimal,
                                    pv_error                   out varchar2,
                                    C_ACT_SOLI                 out ref_cursor)
  IS
  BEGIN
    if  pv_tipo_busqueda = 'COD' then 
      OPEN C_ACT_SOLI FOR
         SELECT ab.numero_solicitud, ab.id,
          (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
          from sifv_usuarios_sistema
          where codigo_usuario=ab.codigo_usuario
          )usu_nombres_origen, ab.codigo_usuario,
          ab.fecha_ingreso, sum(ab.cantidad) cantidad,ab.id_asignacion,
          ab.codigo_usuario_asignado
          from ACT_ASIGNACION_BIENES ab
          WHERE CODIGO_USUARIO_ASIGNADO=pn_codigo_usuario
          AND ESTADO='P'
          and numero_solicitud=pn_numero_solicitud
          group by ab.numero_solicitud, ab.id, ab.codigo_usuario, 
                   ab.fecha_ingreso, ab.cantidad, ab.id_asignacion, ab.codigo_usuario_asignado
          order by ab.fecha_ingreso;
    end if;
    
    if  pv_tipo_busqueda = 'FEC' then 
      OPEN C_ACT_SOLI FOR                
         SELECT ab.numero_solicitud, ab.id,
          (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
          from sifv_usuarios_sistema
          where codigo_usuario=ab.codigo_usuario
          )usu_nombres_origen, ab.codigo_usuario,
          trunc(ab.fecha_ingreso) fecha_ingreso, sum(ab.cantidad) cantidad,ab.id_asignacion,
          ab.codigo_usuario_asignado
          from ACT_ASIGNACION_BIENES ab
          WHERE CODIGO_USUARIO_ASIGNADO=pn_codigo_usuario
          AND ESTADO='P'
          and trunc(ab.fecha_ingreso) between pd_fecha_inicial and pd_fecha_final
          group by ab.numero_solicitud, ab.id, ab.codigo_usuario, 
                   trunc(ab.fecha_ingreso), ab.cantidad, ab.id_asignacion,ab.codigo_usuario_asignado
          order by trunc(ab.fecha_ingreso);
 end if;
    
  EXCEPTION WHEN OTHERS THEN
       pv_error:='Error al momento de obtener los datos...' || sqlerrm;
  END P_LISTA_ACTIVOS_ENTREGA;

  --==========================================================
  --==========================================================
  PROCEDURE P_INGRESO_ASIGNACION_BIENES(pn_numero_solicitud          in number,
                                        pn_id                        in number,
                                        pn_cantidad                  in number,
                                        pv_observaciones             in varchar2,
                                        pv_estado                    in varchar2,
                                        pv_bi_codigo                 in varchar2,
                                        pn_codigo_empresa            in number,
                                        pn_codigo_sucursal           in number,
                                        pn_codigo_usuario            in number,
                                        pv_codigo_maquina            in varchar2,
                                        pn_id_asignacion             in number,
                                        pn_codigo_usuario_asigna     in number,
                                        pv_tipo_proceso              in varchar2,
                                        pv_codigo_error              out varchar2)
  IS
      lv_estado_realiza_compra    varchar2(1);
      ln_act_codigo_tramite_comp  number:=0;
      lv_estado_bien              varchar2(1);                                           
  BEGIN
      if pn_numero_solicitud = 0 then
        pv_codigo_error:='No existe el numero de solicitud, verificar la informacion...';
           return;  
      end if;     
  
      --Valida permisos
       p_valida_permisos_opciones(pn_codigo_usuario, --pn_codigo_usuario
                                'TRAMI_ACT_FIJOS', --pv_codigo_opcion
                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_codigo_error);
       if pv_codigo_error is not null then 
        return;
       end if;
       --fin validacion permisos
       
       begin--Verificamos el estado del bien
        select estado_bien
        into lv_estado_bien 
        from ACT_BIENES
        where bie_codigo=pv_bi_codigo;
        
        if lv_estado_bien = 'P' then
          pv_codigo_error:='No se puede asignar el activo : '|| pv_bi_codigo || ' debido a que se encuentra pendiente de aceptar...';
          return;
        end if; 
        
        if lv_estado_bien = 'A' then
          pv_codigo_error:='No se puede asignar el activo : '|| pv_bi_codigo || ' debido a que se encuentra asignado a otro usuario...';
          return;
        end if;
      exception when others then
        pv_codigo_error:='no se puede encontrar el activo...<br> Error : '|| sqlerrm;
        return;
      end;
  
      begin
        insert into ACT_ASIGNACION_BIENES
        values(pn_numero_solicitud,-- NUMBER(10) not null,
               pn_id,--               NUMBER,
               pn_cantidad,--         NUMBER,
               pv_observaciones,--    VARCHAR2(500),
               pv_estado,--           VARCHAR2(1),
               pv_bi_codigo,--        VARCHAR2(50),
               pn_codigo_empresa,--   NUMBER(5),
               pn_codigo_sucursal,--  NUMBER(5),
               pn_codigo_usuario,--   NUMBER(5),
               pv_codigo_maquina,---   VARCHAR2(100)
               sysdate,
               pn_codigo_usuario_asigna,
               null,
               null,
               pv_tipo_proceso,-- tipo_proeso           VARCHAR2(1),
               null,-- ab_documento           VARCHAR2(15),
               pn_id_asignacion
               );
      exception when others then
        pv_codigo_error:='No se puede ingresar el tramite Numero:' || pn_numero_solicitud || ' debido al siguente error...<br> Error : '|| sqlerrm;
        return;  
      end;
      
      begin
        select estado_realiza_compra
        into lv_estado_realiza_compra  
        from  ACT_DETALLE_SOLI_COMPRA
        where numero_solicitud=pn_numero_solicitud
        and id=pn_id;
      exception when others then
        lv_estado_realiza_compra:='';
      end;
      
      begin--dejamos actualizando el estado del activo P = Pendiente de Aceptar
        update ACT_BIENES
        set estado_bien='P'
        where bie_codigo=pv_bi_codigo;
      exception when others then
        pv_codigo_error:='No se puede actualizar el estado del bien debido al siguente error...<br> Error : '|| sqlerrm;
        return;
      end;
      
      if lv_estado_realiza_compra <> 'T' then--si es 'T' biene de una solicitu de compra.
          begin--dejamos actualizando el detalle con estado A = Activo Asignado al usuario
            update ACT_DETALLE_SOLI_COMPRA
            set estado_proceso='A'
            where numero_solicitud=pn_numero_solicitud
            and id=pn_id;
          exception when others then
            pv_codigo_error:='No se puede actualizar el detalle de la solicitud de conpra debido al siguente error...<br> Error : '|| sqlerrm;
            return;
          end;
      else
          begin--dejamos actualizando el campo estado_realiza_compra con estado A = Bienes asignados
            update ACT_DETALLE_SOLI_COMPRA
            set estado_realiza_compra='A',
                estado_proceso='A'
            where numero_solicitud=pn_numero_solicitud
            and id=pn_id;
          exception when others then
            pv_codigo_error:='-001 No se puede actualizar el detalle de la solicitud de conpra debido al siguente error...<br> Error : '|| sqlerrm;
            return;
          end;
          
          begin
            update ACT_TRAMITE_COMPRA_DET
            set ESTADO_TRAMI_COMP_DET='S'
            where numero_solicitud=pn_numero_solicitud
            and id=pn_id;
          exception when others then
            pv_codigo_error:='-002 No se puede actualizar el detalle de la solicitud de compra debido al siguente error...<br> Error : '|| sqlerrm;
            return;
          end;
      end if;
     
  END P_INGRESO_ASIGNACION_BIENES;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_SECUENCIA_ASIGNACION(pv_error              out varchar2,
                                   C_SECUENCIA           out ref_cursor)
  IS
  BEGIN
      OPEN C_SECUENCIA FOR
        select SEC_ACT_ASIG_BIENES.Nextval secuencia
        from dual;
  EXCEPTION WHEN OTHERS THEN
      pv_error:='Error al momento de generar la secuencia de la asignacion...' || sqlerrm;
  END P_SECUENCIA_ASIGNACION;

  
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACTIVOS_DISP(pv_tipo_busqueda        in varchar2,
                                 pn_codigo_empresa       in decimal,
                                 pn_codigo_usuario       in decimal,
                                 pv_codigo_grupo_bien    in varchar2,
                                 pv_estado_bien          in varchar2,
                                 pv_error                out varchar2,
                                 C_LST_ACTIVOS           out ref_cursor)
  IS
  BEGIN
      if pv_tipo_busqueda = 'G' then --POR GRUPO BIEN
        OPEN C_LST_ACTIVOS FOR
          select * from ACT_BIENES
          where di_codigo=pv_codigo_grupo_bien
          and bie_as = 'A'
          AND NVL(BIE_BAJA,'N') <> 'S'
          --AND AB_DOCUMENTO IS NULL
          and usu_codigo = pn_codigo_usuario
           and estado_bien in ('N')
         -- and estado_bien in ('N','D')
          AND CODIGO_EMPRESA=pn_codigo_empresa
          ORDER BY bie_descripcion;
      else
        OPEN C_LST_ACTIVOS FOR
          select * from act_bienes
          where bie_as='A'
          and usu_codigo=pn_codigo_usuario
          and  NVL(BIE_BAJA,'N') <> 'S'
          --and estado_bien in ('N','D')
          and estado_bien in ('D')
          and codigo_empresa=pn_codigo_empresa
          order by bie_descripcion;
      end if;  
  EXCEPTION WHEN OTHERS THEN
       pv_error:='Error al momento de obtener los datos...' || sqlerrm;
  END P_LISTA_ACTIVOS_DISP;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_BUSCA_ACTIVOS_ASIGNADOS(pn_codigo_usuario_asignado   in decimal,
                                      pv_tipo_proceso              in varchar2,
                                      pv_error                     out varchar2,
                                      C_LST_ACTIVOS                out ref_cursor)
  IS
  BEGIN
      OPEN C_LST_ACTIVOS FOR
        select ab.numero_solicitud,ab.id,ab.id_asignacion,
        ab.codigo_usuario codigo_usu_bodeguero,
       (select bie_descripcion 
        from ACT_BIENES
        where bie_codigo = ab.bie_codigo) bie_descripcion,
        ab.bie_codigo,
        (select bie_valor 
        from ACT_BIENES
        where bie_codigo = ab.bie_codigo) bie_valor,
        (select ci_documento 
        from ACT_BIENES
        where bie_codigo = ab.bie_codigo) ci_documento,
        (select bie_serie 
        from ACT_BIENES
        where bie_codigo = ab.bie_codigo) bie_serie,
        (select di_codigo 
        from ACT_BIENES
        where bie_codigo = ab.bie_codigo) di_codigo,
        
        nvl((select ad.ab_observaciones
        from act_detalleasignacion ad
        where ad.ab_documento = (select  max(ab_documento) from ACT_ASIGNACION_BIENES
        where bie_codigo=ab.bie_codigo
        and estado='A')
        and bie_codigo=ab.bie_codigo),'') ab_observaciones,
        
        nvl((select ad.confidencialidad
        from act_detalleasignacion ad
        where ad.ab_documento = (select  max(ab_documento) from ACT_ASIGNACION_BIENES
        where bie_codigo=ab.bie_codigo
        and estado='A')
        and bie_codigo=ab.bie_codigo),-1) confidencialidad,
        
       nvl((select ad.integridad
        from act_detalleasignacion ad
        where ad.ab_documento = (select  max(ab_documento) from ACT_ASIGNACION_BIENES
        where bie_codigo=ab.bie_codigo
        and estado='A')
        and bie_codigo=ab.bie_codigo),-1) integridad ,
        
        nvl((select ad.disponibilidad
        from act_detalleasignacion ad
        where ad.ab_documento = (select  max(ab_documento) from ACT_ASIGNACION_BIENES
        where bie_codigo=ab.bie_codigo
        and estado='A')
        and bie_codigo=ab.bie_codigo),-1) disponibilidad
          
        from  ACT_ASIGNACION_BIENES ab,
              ACT_BIENES cb
        where codigo_usuario_asignado=pn_codigo_usuario_asignado
        and ab.bie_codigo = cb.bie_codigo
        and estado='P'
        and tipo_proceso=pv_tipo_proceso --A = Asignacion de Activos B = Asignacion de Bienes de control
        order by ab.numero_solicitud,ab.id;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='Error al momento de obtener los datos...' || sqlerrm;
  END P_BUSCA_ACTIVOS_ASIGNADOS;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_ACTUALIZA_ASIG_ESTADO_BIENES(pn_asig_devolu               in number,       
                                           pn_id_asignacion             in number,
                                           pv_estado                    in varchar2,
                                           pv_bi_codigo                 in varchar2,
                                           pn_codigo_usu_rechaza        in number,
                                           pv_observaciones_rechazo     in varchar2,
                                           pv_ab_documento              in varchar2,
                                           pv_codigo_error              out varchar2)
  IS                                            
  BEGIN
      begin--dejamos actualizando el estado del activo P = Pendiente A = Aceptado D=Devolucion
        update ACT_BIENES
        set estado_bien=pv_estado
        where bie_codigo=pv_bi_codigo;
      exception when others then
        pv_codigo_error:='No se puede actualizar el estado del bien debido al siguente error...<br> Error : '|| sqlerrm;
        return;
      end;

      if pv_estado <> 'P' and pn_asig_devolu = 0 then
          begin--dejamos actualizando el la tabla de bienes asignados al usuario P = Pendiente A = Aceptado D=Devolucion
            update ACT_ASIGNACION_BIENES
            set estado=pv_estado,
                CODIGO_USUARIO_ASIGNADO = pn_codigo_usu_rechaza,--    NUMBER(5),
                obs_rechazo_autoriza = pv_observaciones_rechazo,-- VARCHAR2(200),
                fecha_rechazo = sysdate,--         DATE
                AB_DOCUMENTO = case when pv_estado = 'A' then pv_ab_documento else '' end
           where bie_codigo=pv_bi_codigo
            and id_asignacion = pn_id_asignacion;
          exception when others then
            pv_codigo_error:='No se puede actualizar el detalle de la solicitud de conpra debido al siguente error...<br> Error : '|| sqlerrm;
            return;
          end;
      end if;
  END P_ACTUALIZA_ASIG_ESTADO_BIENES;
  
  --===TRANSFERECIAS
  --==========================================================
  --==========================================================
  PROCEDURE P_LST_CAB_BIENES_ASIG_USU(pn_codigo_usuario    in number,
                                      pv_error           out varchar2,
                                      C_LST_ASIGNADO      out ref_cursor)
  IS
  BEGIN
      OPEN C_LST_ASIGNADO FOR
        select ca.*,
        (select descripcion 
         from sifv_sucursales
         where codigo_sucursal = ca.codigo_sucursal) descripcion_sucursal,
         (select dep_descripcion 
         from act_departamentos
         where dep_codigo = ca.dep_codigo) dep_descripcion
         from act_cabeceraasignacion ca
        where ca.usu_codigo=pn_codigo_usuario
        and ca.ab_devolucion=0--1 SI ES DEVOLUCION 0 SI ES ASIGNACION
        order by ab_fecha; 
      
        
  EXCEPTION WHEN OTHERS THEN
       pv_error:='Error al momento de obtener los datos...' || sqlerrm;
  END P_LST_CAB_BIENES_ASIG_USU;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_LST_DET_BIENES_ASIG_USU(pn_codigo_empresa    in number,
                                      pn_codigo_usuario    in number,
                                      pv_ab_documento      in varchar2,
                                      pv_error             out varchar2,
                                      C_LST_DET_ASIGNADO   out ref_cursor)
  IS
  BEGIN
      OPEN C_LST_DET_ASIGNADO FOR
        SELECT ab.*,
        (select ab_observaciones 
        from act_detalleasignacion
        where ab_documento=ab.ab_documento
        and bie_codigo=ab.bie_codigo) ab_observaciones,
        (select ab_valor 
        from act_detalleasignacion
        where ab_documento=ab.ab_documento
        and bie_codigo=ab.bie_codigo) ab_valor
        FROM ACT_BIENES ab
        WHERE USU_CODIGO = pn_codigo_usuario
        AND AB_DOCUMENTO = pv_ab_documento
        AND NVL(BIE_BAJA,'N') <> 'S'
        AND CODIGO_EMPRESA=pn_codigo_empresa
        ORDER BY BIE_CODIGO;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='Error al momento de obtener los datos...' || sqlerrm;
  END P_LST_DET_BIENES_ASIG_USU;
    
  --==========================================================
  --==========================================================
  PROCEDURE P_DETALLE_ACIVOS_COMPRAS(pv_ccom_num_fac_establ     in varchar2,
                                     pv_ccom_num_fac_puntoemite in varchar2,
                                     pv_ccom_num_fac_secuencia  in varchar2,
                                     pv_prov_codigo             in varchar2,
                                     pv_tipo_doc_codigo         in varchar2,
                                     pv_error                   out varchar2,
                                     C_DATOS_SOLI_COMP          out ref_cursor,
                                     C_DETALLE_SOLICITUD        OUT ref_cursor)
  IS
      ln_numero_solicitud              number:=-1;
  BEGIN
    begin
      select numero_solicitud
      into ln_numero_solicitud
      from recfact_recepcion_facturas
      where numero_compra=(select ccom_documento from comp_cabecera_compras
      where ccom_num_fac_establ = pv_ccom_num_fac_establ
      and ccom_num_fac_puntoemite = pv_ccom_num_fac_puntoemite
      and ccom_num_fac_secuencia = pv_ccom_num_fac_secuencia
      and prov_codigo=pv_prov_codigo
      and com_numero is null
      and ccom_estado<>'A');
    exception when others then
      ln_numero_solicitud:=-1;
    end;
    
    begin
      open C_DATOS_SOLI_COMP for
        select tcd.*,(select gb_descripcion from act_gruposbie
        where gb_codigo = tcd.gb_codigo) gb_descripcion
        from ACT_TRAMITE_COMPRA_DET tcd
        where tcd.act_codigo_tramite_comp=ln_numero_solicitud;
    exception when others then
      pv_error:='Error al momento de obteber los datos de la solicitud de compra: ' || sqlerrm;
      return;
    end;
    
    begin
      open C_DETALLE_SOLICITUD for  
        SELECT dsc.*,(
                select DEP_DESCRIPCION 
                from act_departamentos
                where dep_codigo = dsc.dep_codigo
               )DEP_DESCRIPCION,
               (select usu_apellidos || ' ' || usu_nombres  usu_nombres 
               from sifv_usuarios_sistema
               where codigo_usuario=dsc.usuario_destino
               )usu_nombres,
               ( select gb_descripcion from act_gruposbie
               where gb_codigo = dsc.gb_codigo) gb_descripcion,
               (SELECT descripcion_campo FROM NOM_TABLAS_COMUNES
                where codigo_tabla = 6
                and codigo_campo1=dsc.prioridad) descripcion_prioridad,
                (select descripcion_categoria 
                from act_categorias_software
                where codigo_categoria = dsc.codigo_categoria) descripcion_categoria,
                (select descripcion_software 
                from act_software
                where codigo_categoria = dsc.codigo_categoria
                and codigo_software = dsc.codigo_software) descripcion_software,
                decode(amortizacion,'ME', 'Mesual', 'AN','Anual', 'PE','Perpetuo') descripcion_amortizacion
               FROM ACT_DETALLE_SOLI_COMPRA dsc
               WHERE TIPO_DOC_CODIGO=pv_tipo_doc_codigo
               AND NUMERO_SOLICITUD=(select max(numero_solicitud) 
                                     from ACT_TRAMITE_COMPRA_DET
                                     where act_codigo_tramite_comp = ln_numero_solicitud); 

    exception when others then
      pv_error:='PK_ACTIVOS.P_DETALLE_ACIVOS_COMPRAS<br>Error obtener el detalle de solicitud: ' || sqlerrm;
    end;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='PK_ACTIVOS.P_DETALLE_ACIVOS_COMPRAS<br>Error General: ' || sqlerrm;
  END P_DETALLE_ACIVOS_COMPRAS;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_ACTUALIZA_DET_SOLI_COMPRA(pv_numero_compra   in varchar,
                                        pv_codigo_error    out varchar2)
  IS
      ln_numero_solicitud              number:=-1;
      lv_prov_codigo                   varchar2(30);
  BEGIN
    
    begin
      select prov_codigo, numero_solicitud 
      into lv_prov_codigo ,ln_numero_solicitud
      from recfact_recepcion_facturas
      where numero_compra=pv_numero_compra;
    exception when others then
      ln_numero_solicitud:=-1;
    end;
    
      begin
        if ln_numero_solicitud <> -1 then
          --Actualizamos el estado de la proforma
          update ACT_TRAMITE_COMPRA
          set estado = 'V'
          where act_codigo_tramite_comp = ln_numero_solicitud
          and prov_codigo = lv_prov_codigo; 
        
        --Actualizamos el estado de la compra
          update ACT_TRAMITE_COMPRA
          set estado_tramite_comp = 'C'
          where act_codigo_tramite_comp = ln_numero_solicitud;
          
          --Actualizamos el estado del detalle
          update ACT_TRAMITE_COMPRA_DET
          set estado_trami_comp_det = 'C'
          where act_codigo_tramite_comp = ln_numero_solicitud;
        end if;     
      exception when others then
        pv_codigo_error:='No se puede Actualizar el detalle de la solicitud de compra debido al siguiente error...<br> Error : '|| sqlerrm;
        return;  
      end;
  END P_ACTUALIZA_DET_SOLI_COMPRA;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_USUARIOS_BODEGA(pn_codigo_usuario     in number,
                              pv_error              out varchar2,
                              C_DATOS                out ref_cursor)
  IS
  BEGIN
     open C_DATOS for
      select * from ACT_BODEGUEROS
      where codigo_usuario=pn_codigo_usuario;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='PK_ACTIVOS.P_USUARIOS_BODEGA<br>Error General: ' || sqlerrm;
  END P_USUARIOS_BODEGA;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_INGRESO_ACT_COMPONENTES(pn_codigo_componente       in number,
                                      pv_bie_codigo              in varchar2,
                                      pv_decripcion_componente   in varchar2,
                                      pn_valor_componente        in number,
                                      pn_codigo_usuario          in number,
                                      pn_codigo_empresa          in number,
                                      pn_codigo_sucursal         in number,
                                      pn_codigo_agencia          in number,
                                      pv_codigo_maquina          in varchar2,
                                      pv_es_activo               in varchar2,
                                      pv_codigo_activo           in varchar2,              
                                      pv_codigo_error            out varchar2)
  IS
    ln_existe                number:=0;
    ln_codigo_componente     number:=0;
  BEGIN
    
    --Valida permisos
       p_valida_permisos_opciones(pn_codigo_usuario, --pn_codigo_usuario
                                  'ACTFIJO_INGRE_SERIAL_BIEN', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_codigo_error);
    if pv_codigo_error is not null then 
          return;
       end if;
    --fin validacion permisos
        
    begin
      select count(*)
      into ln_existe 
      from act_componentes
      where codigo_componente=pn_codigo_componente;
    exception when others then
      ln_existe:=0;
    end;
     
    if ln_existe = 0 then--ingresa por primera vez el componente
      begin
        select nvl(max(codigo_componente),0) + 1
        into ln_codigo_componente
        from act_componentes;
      exception when others then
        pv_codigo_error:='Error al momento de obtener el codigo del componente...' || sqlerrm;
        return;
      end;
    
        begin
          insert 
          into act_componentes
          values(
            pv_bie_codigo,--            VARCHAR2(50) not null,
            ln_codigo_componente,--     NUMBER not null,
            pv_decripcion_componente,-- VARCHAR2(200),
            pn_valor_componente,--      NUMBER(16,2),
            pn_codigo_usuario,--        NUMBER(5),
            pn_codigo_empresa,--        NUMBER(5) not null,
            pn_codigo_sucursal,--       NUMBER(5),
            pv_codigo_maquina,--        VARCHAR2(200),
            sysdate,--fecha_ingreso         DATE
            pv_es_activo,--             VARCHAR2(1),
            pv_codigo_activo,--         VARCHAR2(50)
            null,--        VARCHAR2(50),
            null,
            null,--    NUMBER(5),
            null--   NUMBER(5),
          );    
        exception when others then
          pv_codigo_error:='Error al momento de ingresar los componentes...'|| sqlerrm;
          return;  
        end;
        
        begin
          P_GUARDA_AUDI_COMPONENTE(pv_bie_codigo,--pv_bie_codigo_act            in varchar2,
                                   '',--  pv_bie_codigo_ant            in varchar2,
                                   ln_codigo_componente,--  pn_codigo_componente         in number,
                                   pv_decripcion_componente,--  pv_descripcion_componente    in varchar2,
                                   pn_valor_componente,--  pn_valor_componente          in number,
                                   pv_es_activo,--  pv_es_activo                 in varchar2,
                                   pv_codigo_activo,--  pv_codigo_activo             in varchar2,
                                   'INGRESO DE COMPONENTE',--  pv_observaciones             in varchar2,
                                   pn_codigo_usuario,--            in number,
                                   pn_codigo_empresa,--            in number,
                                   pn_codigo_sucursal,--           in number,
                                   pn_codigo_agencia,--            in number,
                                   pv_codigo_maquina,--            in varchar2,
                                   'I',--pv_tipo                      in varchar2,              
                                   pv_codigo_error
                                   );
          if pv_codigo_error is not null then
            return;
          end if;                         
        exception when others then
          pv_codigo_error:='COMPONENTE INGRESO--Error guardar auditoria...'|| sqlerrm;
          return;  
        end;  
    else--si existe actualizamos el componente
      begin
      update act_componentes 
        set decripcion_componente = pv_decripcion_componente,-- VARCHAR2(200),
            valor_componente = pn_valor_componente,--      NUMBER(16,2),
            es_activo = pv_es_activo,--             VARCHAR2(1),
            codigo_activo =pv_codigo_activo,
            codigo_usuario_act = pn_codigo_usuario,--        NUMBER(5),
            codigo_sucursal_act = pn_codigo_sucursal,--       NUMBER(5),
            codigo_maquina_act = pv_codigo_maquina,--        VARCHAR2(200),
            fecha_actualiza = sysdate--fecha_ingreso         DATE
         where codigo_componente = pn_codigo_componente;
       exception when others then
        pv_codigo_error:='Error al momento de actualizar los componentes...'|| sqlerrm;
        return;  
      end;
      
      begin
          P_GUARDA_AUDI_COMPONENTE(pv_bie_codigo,--pv_bie_codigo_act            in varchar2,
                                   '',--  pv_bie_codigo_ant            in varchar2,
                                   pn_codigo_componente,--  pn_codigo_componente         in number,
                                   pv_decripcion_componente,--  pv_descripcion_componente    in varchar2,
                                   pn_valor_componente,--  pn_valor_componente          in number,
                                   pv_es_activo,--  pv_es_activo                 in varchar2,
                                   pv_codigo_activo,--  pv_codigo_activo             in varchar2,
                                   'ACTUALIZACION DE COMPONENTE',--  pv_observaciones             in varchar2,
                                   pn_codigo_usuario,--            in number,
                                   pn_codigo_empresa,--            in number,
                                   pn_codigo_sucursal,--           in number,
                                   pn_codigo_agencia,--            in number,
                                   pv_codigo_maquina,--            in varchar2,
                                   'M',--pv_tipo                      in varchar2,              
                                   pv_codigo_error
                                   );
          if pv_codigo_error is not null then
            return;
          end if;                         
        exception when others then
          pv_codigo_error:='COMPONENTE ACTUALIZA--Error guardar auditoria...'|| sqlerrm;
          return;  
        end;    
    end if;
  END P_INGRESO_ACT_COMPONENTES;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_COMPONENTES(pv_bie_codigo         in varchar2,
                                pn_codigo_usuario     in number,
                                pv_error              out varchar2,
                                C_DATOS               out ref_cursor)
  IS
  BEGIN
     open C_DATOS for
      select ac.*,
      (select bie_descripcion 
      from act_bienes
      where bie_codigo=ac.codigo_activo) DESCRIPCION_ACTIVO
      from act_componentes ac
      where ac.bie_codigo = pv_bie_codigo
      order by ac.codigo_componente;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='PK_ACTIVOS.P_LISTA_COMPONENTES<br>Error General: ' || sqlerrm;
  END P_LISTA_COMPONENTES;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_BODEGUEROS(pv_error              out varchar2,
                               C_BODEGUEROS          out ref_cursor)
  IS
  BEGIN
     open C_BODEGUEROS for
      select ab.codigo_usuario,
      (select usu_apellidos || ' ' || usu_nombres 
       from sifv_usuarios_sistema
       where codigo_usuario = ab.codigo_usuario) usu_nombres 
      from act_bodegueros ab
      order by ab.codigo_usuario;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='PK_ACTIVOS.P_LISTA_BODEGUEROS<br>Error General: ' || sqlerrm;
  END P_LISTA_BODEGUEROS;
  
    --==========================================================
  --==========================================================
  PROCEDURE P_GUARDA_DEP_UBICACION(pv_dep_codigo             in varchar2,
                                   pv_ubic_descripcion    in varchar2,
                                   pn_codigo_empresa      in number,              
                                   pv_codigo_error        out varchar2)
  IS
      ln_codigo_ubicacion              number:=0;
  BEGIN
    begin
      select nvl(max(ubic_codigo),0) + 1
      into ln_codigo_ubicacion
      from act_departamento_ubicacion
      where dep_codigo = pv_dep_codigo;
    exception when others then
      pv_codigo_error:='Error al momento de obtener el codigo de la ubicacion...' || sqlerrm;
      return;
    end;

      begin
        insert 
        into ACT_DEPARTAMENTO_UBICACION
        values(
                pv_dep_codigo,--       VARCHAR2(30) not null,
                ln_codigo_ubicacion,--      NUMBER(5) not null,
                pv_ubic_descripcion,-- VARCHAR2(200),
                pn_codigo_empresa --   NUMBER(5)
               );    
      exception when others then
        pv_codigo_error:='Error al momento de ingresar la ubicacion...'|| sqlerrm;
        return;  
      end;
  END P_GUARDA_DEP_UBICACION;

  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_UBICACIONES(pv_dep_codigo       in varchar2,
                                pv_error            out varchar2,
                                C_UBICACION         out ref_cursor)
  IS
  BEGIN
     open C_UBICACION for
      select ubic_codigo, ubic_descripcion
      from act_departamento_ubicacion
      where dep_codigo=pv_dep_codigo
      order by ubic_codigo;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='PK_ACTIVOS.P_LISTA_UBICACIONES<br>Error General: ' || sqlerrm;
  END P_LISTA_UBICACIONES;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACT_SOFT_LICEN(pv_error            out varchar2,
                                   C_LISTA         out ref_cursor)
  IS
  BEGIN
     open C_LISTA for
      select * from act_bienes ab
      where estado_bien='A' --di_codigo in('19052005','19052006')
      --and estado_bien='A'
      and nvl(bie_baja,'N')<>'S'
      and bie_codigo not in (select codigo_activo from act_componentes
                             where codigo_activo = ab.bie_codigo)
      order by bie_descripcion;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='PK_ACTIVOS.P_LISTA_ACT_SOFT_LICEN<br>Error General: ' || sqlerrm;
  END P_LISTA_ACT_SOFT_LICEN;

  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_GRUPOS_ACTIVOS(pv_error            out varchar2,
                                   C_LISTA         out ref_cursor)
  IS
  BEGIN
     open C_LISTA for
      select * from act_grupos_activos
      where estado='A'
      order by codigo_grupo;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='PK_ACTIVOS.P_LISTA_GRUPOS_ACTIVOS<br>Error General: ' || sqlerrm;
  END P_LISTA_GRUPOS_ACTIVOS;

  --==========================================================
  --==========================================================
  PROCEDURE P_LISTA_ACTIVOS_DEVOLUCION(pv_tipo_busqueda    in varchar2,
                                       pn_codigo_usuario   in number,
                                       pv_ab_documento     in varchar2,
                                       pv_tipo_proceso     in varchar2,
                                       pv_error            out varchar2,
                                       C_LISTA             out ref_cursor)
  IS
  BEGIN
    if pv_tipo_busqueda = 'C' then-- C = CABECERA D = DETALLE
      if pv_tipo_proceso = 'A' then-- A = ACTIVOS B = BIENES DE CONTROL
         open C_LISTA for
          select ac.ab_documento,ac.ab_fecha, ac.usu_codigo2,
                 ac.ab_observaciones,ac.codigo_usu_devuelve,
                 (select usu_apellidos || ' ' || usu_nombres  
                  from sifv_usuarios_sistema
                  where codigo_usuario=ac.codigo_usu_devuelve) nombre_usu_devuelve
          from act_cabeceraasignacion ac 
          where usu_codigo2=pn_codigo_usuario
          and ab_devolucion=1
          and ac.ab_documento = (select max(ab_documento)
                                 from act_bienes ab
                                 where ab.ab_documento = ac.ab_documento)
          and (select  count(ada.bie_codigo)
                from act_detalleasignacion ada,
                     act_bienes ab
                where ada.ab_documento=ac.ab_documento
                and ada.bie_codigo = ab.bie_codigo
                and ab.estado_bien='D'
                and SUBSTR(ada.bie_codigo,1,2) <> 'BC') >0
          order by ac.ab_documento;
      else --BIENES DE CONTROL
         open C_LISTA for
          select ac.ab_documento,ac.ab_fecha, ac.usu_codigo2,
                 ac.ab_observaciones,ac.codigo_usu_devuelve,
                 (select usu_apellidos || ' ' || usu_nombres  
                  from sifv_usuarios_sistema
                  where codigo_usuario=ac.codigo_usu_devuelve) nombre_usu_devuelve
          from act_cabeceraasignacion ac 
          where usu_codigo2=pn_codigo_usuario
          and ab_devolucion=1
          and ac.ab_documento = (select max(ab_documento)
                                 from act_bienes ab
                                 where ab.ab_documento = ac.ab_documento)
          and (select  count(ada.bie_codigo)
                from act_detalleasignacion ada,
                     act_bienes ab
                where ada.ab_documento=ac.ab_documento
                and ada.bie_codigo = ab.bie_codigo
                and ab.estado_bien='D'
                and SUBSTR(ada.bie_codigo,1,2) = 'BC') >0
          order by ac.ab_documento;   
      end if;
    end if;
    
    if pv_tipo_busqueda = 'D' then
     open C_LISTA for
     select ada.ab_documento, ada.bie_codigo, ab.bie_descripcion,
       ada.ab_observaciones,ab.bie_valor
		from act_detalleasignacion ada,
		     act_bienes ab
		where ada.ab_documento=pv_ab_documento
		and ada.bie_codigo = ab.bie_codigo
		and ada.ab_documento = ab.ab_documento
		and ab.estado_bien='D'
		and nvl(bie_baja,'N') <> 'S';
    end if;
  EXCEPTION WHEN OTHERS THEN
       pv_error:='PK_ACTIVOS.P_LISTA_ACTIVOS_DEVOLUCION<br>Error General: ' || sqlerrm;
  END P_LISTA_ACTIVOS_DEVOLUCION;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_GUARDA_AUDI_COMPONENTE(pv_bie_codigo_act            in varchar2,
                                     pv_bie_codigo_ant            in varchar2,
                                     pn_codigo_componente         in number,
                                     pv_descripcion_componente    in varchar2,
                                     pn_valor_componente          in number,
                                     pv_es_activo                 in varchar2,
                                     pv_codigo_activo             in varchar2,
                                     pv_observaciones             in varchar2,
                                     pn_codigo_usuario            in number,
                                     pn_codigo_empresa            in number,
                                     pn_codigo_sucursal           in number,
                                     pn_codigo_agencia            in number,
                                     pv_codigo_maquina            in varchar2,
                                     pv_tipo                      in varchar2,              
                                     pv_codigo_error              out varchar2)
  IS
    ln_id      number:=0;
  BEGIN
      begin
        select nvl(max(id),0)+1
        into ln_id 
        from ACT_COMPONENTES_AUDITORIA;
        
        insert 
        into ACT_COMPONENTES_AUDITORIA
        values(
          ln_id,--                     NUMBER,
          pv_bie_codigo_act,--         VARCHAR2(50),
          pv_bie_codigo_ant,--         VARCHAR2(50),
          pn_codigo_componente,--      NUMBER not null,
          pv_descripcion_componente,-- VARCHAR2(200),
          pn_valor_componente,--       NUMBER(16,2),
          pv_es_activo,--              VARCHAR2(1),
          pv_codigo_activo,--          VARCHAR2(50),
          pv_observaciones,--          VARCHAR2(200),
          pn_codigo_usuario,--         NUMBER(5),
          pn_codigo_empresa,--         NUMBER(5),
          pn_codigo_sucursal,--         NUMBER(5),
          pn_codigo_agencia,--         NUMBER(5),
          pv_codigo_maquina,--         VARCHAR2(200),
          sysdate,--fecha_sistema          DATE,
          pv_tipo--                   VARCHAR2(1) 
          ); 
      exception when others then
        pv_codigo_error:='Error al momento de ingresar la auditoria de componentes...'|| sqlerrm;
        return;  
      end;
  END P_GUARDA_AUDI_COMPONENTE;

  --==========================================================
  --==========================================================
  PROCEDURE P_REASIGNACION_COMPONENTES(pv_bie_codigo_act            in varchar2,
                                       pv_bie_codigo_ant            in varchar2,
                                       pn_codigo_componente         in number,
                                       pn_codigo_usuario            in number,
                                       pn_codigo_empresa            in number,
                                       pn_codigo_sucursal           in number,
                                       pn_codigo_agencia            in number,
                                       pv_codigo_maquina            in varchar2,
                                       pv_codigo_error              out varchar2)
  IS
  lv_descripcion_componente     varchar2(200);
  ln_valor_componente           number:=0;
  lv_es_activo                  varchar(1);
  lv_codigo_activo              varchar2(50);
  BEGIN
      begin
        update act_componentes
        set bie_codigo = pv_bie_codigo_act
        where codigo_componente = pn_codigo_componente;
      exception when others then
        pv_codigo_error:='Error al momento de resignar el componente'|| sqlerrm;
        return;  
      end;
      
      begin
        select ac.decripcion_componente, ac.valor_componente, ac.es_activo, ac.codigo_activo
        into lv_descripcion_componente, ln_valor_componente, lv_es_activo, lv_codigo_activo
        from act_componentes ac
        where codigo_componente = pn_codigo_componente;
      exception when others then
        pv_codigo_error:='Error al momento obtener los datos de componentes.'|| sqlerrm;
        return;  
      end;
      
      begin
          P_GUARDA_AUDI_COMPONENTE(pv_bie_codigo_act,--            in varchar2,
                                   pv_bie_codigo_ant,--            in varchar2,
                                   pn_codigo_componente,--         in number,
                                   lv_descripcion_componente,--    in varchar2,
                                   ln_valor_componente,--          in number,
                                   lv_es_activo,--                 in varchar2,
                                   lv_codigo_activo,--             in varchar2,
                                   'REASIGNACION DE COMPONEN',--             in varchar2,
                                   pn_codigo_usuario,--            in number,
                                   pn_codigo_empresa,--            in number,
                                   pn_codigo_sucursal,--           in number,
                                   pn_codigo_agencia,--            in number,
                                   pv_codigo_maquina,--            in varchar2,
                                   'R',--                      in varchar2,              
                                   pv_codigo_error--              out varchar2
                                   );
          if pv_codigo_error is not null then
            return;
          end if;                         
        exception when others then
          pv_codigo_error:='COMPONENTE REASIGNACION--Error guardar auditoria...'|| sqlerrm;
          return;  
        end;  
  END P_REASIGNACION_COMPONENTES;
  
  --==========================================================
  --==========================================================
  PROCEDURE P_GUADAR_ACT_BIENES_CONTROL(pv_accion             in varchar2,                     
                                        pv_bie_descripcion    in varchar2,
                                        pv_bie_serie          in varchar2,
                                        pv_bie_as             in varchar2,
                                        pv_di_codigo          in varchar2,
                                        pn_bie_valor          in number,
                                        pv_bie_baja           in varchar2,
                                        pv_dep_codigo         in varchar2,
                                        pv_ci_documento       in varchar2,
                                        pv_programa           in varchar2,
                                        pv_version            in varchar2,
                                        pv_nombre_version     in varchar2,
                                        pv_licencia           in varchar2,
                                        pv_es_software        in varchar2,
                                        pn_codigo_usuario     in number,
                                        pn_codigo_empresa     in number,
                                        pn_codigo_sucursal    in number,
                                        pn_codigo_agencia     in number,
                                        pv_codigo_maquina     in varchar2,
                                        pv_ccom_documento     in varchar2,
                                        pn_vida_util          in number,
                                        pv_tipo_vida_util     in varchar2,
                                        pd_fecha_compra       in date,                     
                                        pd_fecha_vencimiento  in date,             
                                        pv_bie_codigo         in out varchar2,
                                        pv_codigo_error       out varchar2)
  IS
      ln_longitud_identificador   NUMBER;                                  
      ln_existe                   number:=0;
      lv_ult_cod                  varchar2(30):=0;
      lv_bie_codigo               varchar2(50):=0;
      --ln_vida_util                number;
      ln_codigo_usuario           number;                                                                                      
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        select count(*) 
        into ln_existe
        from act_bienes
        where bie_codigo = pv_bie_codigo;
      exception when others then
        pv_codigo_error:='Error al momento de buscar los bienes de control... '|| sqlerrm;
        return;  
      end;
      
      if ln_existe = 0 then
        if pv_bie_as = 'A' then--pv_bie_as = A ACTIVO B = BIEN DE CONTROL 
          BEGIN
            SELECT PAR_VALOR 
            INTO ln_longitud_identificador 
            FROM ACT_PARAMETROS
            WHERE PAR_MODULO='BIE' AND PAR_CODIGO='LONID' 
            AND CODIGO_EMPRESA=PN_CODIGO_EMPRESA;  
          EXCEPTION WHEN NO_DATA_FOUND THEN
            pv_codigo_error:='No esta configurado la longitud del codig del activo..';
            return;
          END;
          
          begin
            SELECT nvl(SUBSTR(MAX(BIE_CODIGO) ,9,ln_longitud_identificador),0) + 1 
            into lv_ult_cod
            FROM ACT_BIENES 
            WHERE SUBSTR(BIE_CODIGO,1,8)= pv_di_codigo;
            
            lv_bie_codigo:=pv_di_codigo || LPAD(TO_CHAR(lv_ult_cod),ln_longitud_identificador,'0');
            pv_bie_codigo := lv_bie_codigo;
          EXCEPTION WHEN OTHERS THEN
            pv_codigo_error:='Error al momento de obtener el ultimo codigo...' || sqlerrm;
            return;
          END;
        elsif pv_bie_as = 'S' then--SOFTWARE
            begin
            SELECT PAR_VALOR 
            INTO ln_longitud_identificador 
            FROM ACT_PARAMETROS
            WHERE PAR_MODULO='ACT' AND PAR_CODIGO='LONBIE'
            AND CODIGO_EMPRESA=pn_codigo_empresa;
          exception when others then
            pv_codigo_error:='Error al momento de obtner la configuracion del codigo del bien de control: <br>' || sqlerrm;
            return;
          end;
            
          begin
           select nvl(max(bie_codigo) ,'0000000000')
           into lv_bie_codigo
           from act_bienes
           where bie_as='S';--di_codigo = pv_di_codigo;
           
           lv_bie_codigo:= TO_NUMBER(SUBSTR(lv_bie_codigo,3)) + 1;
           lv_bie_codigo:='SW' || lpad(lv_bie_codigo,ln_longitud_identificador-2,0);
           pv_bie_codigo := lv_bie_codigo;
          exception when others then
            pv_codigo_error:='Error al momento de obtener el codigo: <br>' || sqlerrm;
            return;
          end;
        else--BIEN DE CONTROL
          begin
            SELECT PAR_VALOR 
            INTO ln_longitud_identificador 
            FROM ACT_PARAMETROS
            WHERE PAR_MODULO='ACT' AND PAR_CODIGO='LONBIE'
            AND CODIGO_EMPRESA=pn_codigo_empresa;
          exception when others then
            pv_codigo_error:='Error al momento de obtner la configuracion del codigo del bien de control: <br>' || sqlerrm;
            return;
          end;
            
          begin
           select nvl(max(bie_codigo) ,'0000000000')
           into lv_bie_codigo
           from act_bienes
           where bie_as='B';--di_codigo = pv_di_codigo;
           
           lv_bie_codigo:= TO_NUMBER(SUBSTR(lv_bie_codigo,3)) + 1;
           lv_bie_codigo:='BC' || lpad(lv_bie_codigo,ln_longitud_identificador-2,0);
           pv_bie_codigo := lv_bie_codigo;
          exception when others then
            pv_codigo_error:='Error al momento de obtener el codigo: <br>' || sqlerrm;
            return;
          end;    
        end if;--pv_bie_as
        
        /*begin
          select vida_util
          into ln_vida_util
          from act_gruposbie
          where gb_codigo=pv_di_codigo;
        exception when others then
          pv_codigo_error:='Error al momento de obtener la vida util del grupo' || sqlerrm;
          return;
        end;*/
        
        begin
          select codigo_usuario
          into ln_codigo_usuario
          from act_bodegueros
          where bdg_principal='S'
          AND BDG_TIPO='A'; 
        exception when no_data_found then
          pv_codigo_error:='Error.. '||'No esta ingresado el bodeguero principal...';
          return;
        end;
        
        begin
          insert into act_bienes
          values(pv_bie_codigo,--         VARCHAR2(50) not null,
                 pv_bie_descripcion,--    VARCHAR2(250),
                 pv_bie_serie,--          VARCHAR2(30),
                 pv_bie_as,--             VARCHAR2(1),
                 pn_vida_util,--       NUMBER(16,2),
                 pn_codigo_empresa,--     NUMBER(4) not null,
                 pv_di_codigo,--          VARCHAR2(30),
                 ln_codigo_usuario,--         VARCHAR2(20),
                 pn_bie_valor,--          NUMBER(16,2),
                 pv_bie_baja,--           VARCHAR2(1),
                 sysdate,-- bie_fecha          DATE,
                 null,-- ab_documento       VARCHAR2(15),
                 pn_codigo_sucursal,--    NUMBER(4),
                 pv_dep_codigo,--         VARCHAR2(30),
                 pv_ci_documento,--       VARCHAR2(15),
                 null,-- NUMBER,
                 'N', -- estado_bien        VARCHAR2(1)
                  pv_tipo_vida_util--TIPO_VIDA_UTIL
                  ,null
                  );
        exception when others then
          pv_codigo_error:='Error al momento de guardar la informacion del activo...' || sqlerrm;
          return;
        end;
        
        begin
          insert 
          into ACT_DATOS_BIENES_CONTROL
          values( pv_bie_codigo,--      VARCHAR2(50) not null,
                  pv_programa,--        VARCHAR2(200),
                  pv_version,--         VARCHAR2(200),
                  pv_nombre_version,--  VARCHAR2(200),
                  pv_licencia,--        VARCHAR2(200),
                  pn_codigo_usuario,--  NUMBER(5),
                  pn_codigo_empresa,--  NUMBER(5),
                  pn_codigo_sucursal,-- NUMBER(5),
                  pn_codigo_agencia,--  NUMBER(5),
                  pv_codigo_maquina,--  VARCHAR2(200),
                  sysdate,--fecha_ingreso   DATE
                  pv_ccom_documento,
                  pv_es_software,
                  case when pd_fecha_compra = '01/01/1900' then '' else to_char(pd_fecha_compra,'dd/MM/yyyy') end,--      DATE,
                  case when pd_fecha_vencimiento = '01/01/1900' then '' else to_char(pd_fecha_vencimiento,'dd/MM/yyyy') end -- DATE
                 );    
        exception when others then
          pv_codigo_error:='Error al momento de ingresar los bienes de control... '|| sqlerrm;
          return;  
        end;
      else
        begin
          update act_bienes
          set bie_descripcion = pv_bie_descripcion,
              bie_serie = pv_bie_serie,
              bie_as = pv_bie_as,
              di_codigo = pv_di_codigo,
              bie_valor = pn_bie_valor
              --usu_codigo = pn_codigo_usuario,
              --bie_fecha = sysdate,
              --codigo_sucursal = pn_codigo_sucursal
          where bie_codigo = pv_bie_codigo;
        exception when others then
          pv_codigo_error:='Error al momento de actualizar en la tabla de activos... '|| sqlerrm;
          return;  
        end; 
         
        begin
          update ACT_DATOS_BIENES_CONTROL
          set programa = pv_programa,--        VARCHAR2(200),
              version = pv_version,--         VARCHAR2(200),
              nombre_version = pv_nombre_version,--  VARCHAR2(200),
              licencia = pv_licencia,--        VARCHAR2(200),
              codigo_usuario = pn_codigo_usuario,--  NUMBER(5),
              codigo_empresa = pn_codigo_empresa,--  NUMBER(5),
              codigo_sucursal = pn_codigo_sucursal,-- NUMBER(5),
              codigo_agencia = pn_codigo_agencia,--  NUMBER(5),
              codigo_maquina = pv_codigo_maquina,--  VARCHAR2(200),
              fecha_ingreso = sysdate--fecha_ingreso   DATE
          where bie_codigo = pv_bie_codigo;
        exception when others then
          pv_codigo_error:='Error al momento de actualizar los bienes de control... '|| sqlerrm;
          return;  
        end;
      end if;--ln_existe
    end if;--pv_accion
  EXCEPTION WHEN OTHERS THEN
    pv_codigo_error:='Error General ingreso de bienes de control... '|| sqlerrm;
    return;
  END P_GUADAR_ACT_BIENES_CONTROL;
  
  --=====================================================
  --=====================================================
  PROCEDURE P_CONSULTA_ACTIVOS_BIENES(PV_TIPO_BUSQUEDA          IN VARCHAR2,    
                                      PV_FILTRO                 IN VARCHAR2,
                                      PV_ERROR                  OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                                      C_CONSULTA                OUT ref_cursor)
    IS
    BEGIN

    IF PV_TIPO_BUSQUEDA = 'C' THEN
      OPEN C_CONSULTA for
          SELECT ab.*,
                 (select programa 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) programa,
                  (select version 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) version,
                  (select nombre_version 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) nombre_version,
                  (select licencia 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) licencia,
                  (select ccom_documento 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) ccom_documento,
                  (select es_software 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) es_software,
                  (select fecha_compra 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) fecha_compra,
                  (select fecha_vencimiento 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) fecha_vencimiento 
          FROM ACT_BIENES ab 
          WHERE ab.BIE_CODIGO = PV_FILTRO
          ORDER BY ab.BIE_DESCRIPCION;
     END IF;
     
     IF PV_TIPO_BUSQUEDA = 'D' THEN
       OPEN C_CONSULTA for
          SELECT ab.*,
                 (select programa 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) programa,
                  (select version 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) version,
                  (select nombre_version 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) nombre_version,
                  (select licencia 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) licencia,
                  (select ccom_documento 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) ccom_documento,
                  (select es_software 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) es_software,
                  (select fecha_compra 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) fecha_compra,
                  (select fecha_vencimiento 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) fecha_vencimiento 
          FROM ACT_BIENES ab
          WHERE BIE_DESCRIPCION LIKE '%' || PV_FILTRO || '%'
          ORDER BY BIE_DESCRIPCION;
     END IF; 
     
     IF PV_TIPO_BUSQUEDA = 'T' THEN
       OPEN C_CONSULTA for
           SELECT ab.*,
                  (select programa 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) programa,
                  (select version 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) version,
                  (select nombre_version 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) nombre_version,
                  (select licencia 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) licencia,
                  (select ccom_documento 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) ccom_documento,
                  (select es_software 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) es_software,
                  (select fecha_compra 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) fecha_compra,
                  (select fecha_vencimiento 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) fecha_vencimiento  
           FROM ACT_BIENES ab
           ORDER BY BIE_DESCRIPCION;
     END IF;
     
     IF PV_TIPO_BUSQUEDA = 'AE' THEN--Activos ingresados
       OPEN C_CONSULTA for
           SELECT ab.*,
                  (select programa 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) programa,
                  (select version 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) version,
                  (select nombre_version 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) nombre_version,
                  (select licencia 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) licencia,
                  (select ccom_documento 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) ccom_documento,
                  (select es_software 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) es_software,
                  (select fecha_compra 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) fecha_compra,
                  (select fecha_vencimiento 
                  from act_datos_bienes_control
                  where bie_codigo=ab.bie_codigo) fecha_vencimiento  
           FROM ACT_BIENES ab
           where ab.bie_descripcion || ab.bie_vidautil || ab.di_codigo like '%'|| PV_FILTRO ||'%'
           --and trunc(ab.bie_fecha) = trunc(sysdate)
           ORDER BY BIE_DESCRIPCION;
     END IF;   

    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;
    END P_CONSULTA_ACTIVOS_BIENES;
 
 --=====================================================
  PROCEDURE P_LISTADO_CUENTAS_ACTIVOS(pv_tipo_filtro           in varchar2,
                                      pv_cue_codio_descrip     in varchar2,
                                      Pv_Error                 out varchar2,
                                      C_LISTA_CUENTAS          out ref_cursor)
  IS
  BEGIN
    if pv_tipo_filtro = 'COD' then
        OPEN C_LISTA_CUENTAS FOR
            SELECT * FROM ACT_GRUPOSBIE 
            WHERE CUE_CODIGO like pv_cue_codio_descrip || '%'
            order by GB_CODIGO;
    end if;
    
    if pv_tipo_filtro='DES' then
      OPEN C_LISTA_CUENTAS FOR
            SELECT * FROM ACT_GRUPOSBIE 
            WHERE upper(GB_DESCRIPCION) like upper('%'||pv_cue_codio_descrip||'%')
            order by GB_CODIGO;
    end if;
  EXCEPTION WHEN OTHERS THEN
        Pv_Error:='Error al momento de obtener las cuentas contables. ' || sqlerrm;
  END P_LISTADO_CUENTAS_ACTIVOS;
    
  --=====================================================
  PROCEDURE P_CONSULTA_BIENES_IMPRESION(PV_TIPO_BUSQUEDA          IN VARCHAR2,
                                        PV_CODIGO                 IN VARCHAR2,
                                        PV_DESCRIPCION            IN VARCHAR2,
                                        PN_CODIGO_SUCURSAL        IN NUMBER,
                                        PV_ERROR                  OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                                        C_CONSULTA                OUT ref_cursor)
    IS
    BEGIN

    IF PV_TIPO_BUSQUEDA = 'COD' THEN
        OPEN C_CONSULTA for
            SELECT * FROM ACT_BIENES WHERE BIE_CODIGO = PV_CODIGO
            ORDER BY BIE_DESCRIPCION;
    END IF;

    IF PV_TIPO_BUSQUEDA = 'DES' THEN
         OPEN C_CONSULTA for
              SELECT * FROM ACT_BIENES WHERE BIE_DESCRIPCION LIKE '%' || PV_DESCRIPCION || '%'
              ORDER BY BIE_DESCRIPCION;
    END IF;
    
    IF PV_TIPO_BUSQUEDA = 'SUC' THEN
        OPEN C_CONSULTA for
             select * from act_bienes ab, 
              act_cabeceraasignacion ac
              where ab.ab_documento = ac.ab_documento
              and ac.codigo_sucursal =pn_codigo_sucursal
              order by bie_descripcion;
     END IF;
     
     IF PV_TIPO_BUSQUEDA = 'T' THEN
         OPEN C_CONSULTA for
              SELECT * FROM ACT_BIENES
              ORDER BY BIE_DESCRIPCION;
    END IF;
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;
    END P_CONSULTA_BIENES_IMPRESION;
    
      --Bienes de Control--18/02/2020
  --=====================================================
  PROCEDURE P_LISTA_BIENES_CONTROL(Pv_Error       out varchar2,
                                   C_CONSULTA     OUT ref_cursor)
    IS
    BEGIN
       OPEN C_CONSULTA for
          select * from act_bienes
          where bie_as<>'A'
          and estado_bien='N';
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:='Error al momento de obtener el listado de bienes de control : ' || sqlerrm;
    END P_LISTA_BIENES_CONTROL;
  
  --=====================================================
  PROCEDURE P_LISTA_DET_ACTIVOS_FIJOS(pn_act_codigo_tramite_comp    in number,
                                      Pv_Error                      out varchar2,
                                      C_CONSULTA                    OUT ref_cursor)
    IS
    BEGIN
       OPEN C_CONSULTA for
          select tcd.*,(select gb_descripcion from act_gruposbie
          where gb_codigo = tcd.gb_codigo) gb_descripcion
          from ACT_TRAMITE_COMPRA_DET tcd
          where tcd.act_codigo_tramite_comp=pn_act_codigo_tramite_comp;
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:='Error al momento de obtener el detalle de los activos : ' || sqlerrm;
    END P_LISTA_DET_ACTIVOS_FIJOS;
  
  --=============================================================================== 
  PROCEDURE P_ELIMINA_SOLI_COMP_ACT_SUMI(pn_cod_tramite_compra      in number,
                                         pv_prov_codigo             in varchar2,
                                         pv_observaciones           in varchar2,
                                         pv_activos_suministros     in varchar2,
                                         pn_codigo_empresa          in number,
                                         pn_codigo_sucursal         in number,
                                         pn_codigo_agencia          in number,
                                         pn_codigo_usuario          in number,
                                         pv_codigo_maquina          in varchar2,
                                         pv_error                   out varchar2)
  IS
  BEGIN
    if pv_activos_suministros = 'A' then--Elimina la Solicitud de Activos
      begin
        update act_tramite_compra
        set estado = 'E'
        where act_codigo_tramite_comp = pn_cod_tramite_compra
        and prov_codigo = pv_prov_codigo;
      exception when others then
        pv_error:='Error al momento de elimiar el tramite de compra de activos fijos: <br>' || sqlerrm;
        return;
      end;
    end if;
    
    if pv_activos_suministros = 'S' then--Elimina la Solicitud de Suministros
      begin
        update SUM_TRAMITE_COMPRA
        set estado = 'E'
        where sum_cod_tramite_comp=pn_cod_tramite_compra
        and prov_codigo=pv_prov_codigo;
      exception when others then
        pv_error:='Error al momento de elimiar el tramite de compra de Suministros: <br>' || sqlerrm;
        return;
      end;
    end if;
    
    begin
      insert into AUDI_ELIMINA_ACT_SUMI
      values(pn_cod_tramite_compra,--  NUMBER,
             pv_prov_codigo,--         varchar(15),
             pv_observaciones,--       VARCHAR(500),
             pv_activos_suministros,-- VARCHAR2(1),
             pn_codigo_empresa,--      NUMBER(5),
             pn_codigo_sucursal,--     NUMBER(5),
             pn_codigo_agencia,--      NUMBER(5),
             pn_codigo_usuario,--      NUMBER(5),
             pv_codigo_maquina,--      VARCHAR2(100),
             sysdate --fecha_elimina       DATE
             );
    exception when others then
      pv_error:='Error al momento de guardar la informacion de la eliminacion: <br>' || sqlerrm;
      return;
    end;
  EXCEPTION WHEN OTHERS THEN
     pv_error:='Error general al momento de realziar la eliminacion.<br>' || sqlerrm;
  END P_ELIMINA_SOLI_COMP_ACT_SUMI;

  --=====================================================

  PROCEDURE P_LST_ACT_SUBCLASIFICACION(pv_cue_codigo in number,
                                       C_LISTA       out ref_cursor,
                                       pv_error      out varchar2)
  IS
  BEGIN

    OPEN C_LISTA FOR
      select sa.Codigo_Subcla_Activos, sa.descripcion 
      from ACT_SUBCLASIFICACION_ACTIVOS sa,
           ACT_SUBCLASIFICACION_CUENTAS sc 
      where sa.codigo_subcla_activos = sc.codigo_subcla_activos
      and sc.cue_codigo =pv_cue_codigo
      and sa.estado = 'A'
      order by orden;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener el listado'|| sqlerrm;
  END P_LST_ACT_SUBCLASIFICACION;

  --=============================================================================== 
  PROCEDURE P_GUARDAR_SUBCLASIFICACION_ACT(pv_accion                  in varchar2,
                                           pn_codigo_subcla_activos   in out number,
                                           pv_descripcion             in varchar2,
                                           pv_estado                  in varchar2,
                                           pv_error                   out varchar2)
  IS
    ln_codigo_subcla_activos     number:=0;
    ln_existe                    number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        select count(*)
        into ln_existe
        from ACT_SUBCLASIFICACION_ACTIVOS
        where codigo_subcla_activos = pn_codigo_subcla_activos;
      exception when others then
        pv_error:='Error al momento de verificar la informacion' || sqlerrm;
        return;
      end; 
      
      if ln_existe = 0 then--GUARDAR INFORMACION
        begin
          select max(nvl(codigo_subcla_activos,0)) + 1 
          into ln_codigo_subcla_activos
          from ACT_SUBCLASIFICACION_ACTIVOS;
        exception when others then
          pv_error:='Error al momento de obtener el codigo' || sqlerrm;
          return;
        end; 
         
        begin
          insert into ACT_SUBCLASIFICACION_ACTIVOS
          values( ln_codigo_subcla_activos,-- NUMBER not null,
                  pv_descripcion,--           VARCHAR2(30),
                  pv_estado --                VARCHAR2(1)
                 );
                 
          pn_codigo_subcla_activos:=ln_codigo_subcla_activos;
        exception when others then
          pv_error:='Error al momento de guardar la informacion: <br>' || sqlerrm;
          return;
        end;
      else--ACTUALIZAR INFORMACION
        begin
        update ACT_SUBCLASIFICACION_ACTIVOS
        set descripcion = pv_descripcion,
            estado = pv_estado
        where codigo_subcla_activos = pn_codigo_subcla_activos;
      exception when others then
        pv_error:='Error al momento de actualizar la informacion: <br>' || sqlerrm;
        return;
      end;
      end if;
    else
      begin
        delete from ACT_SUBCLASIFICACION_ACTIVOS
        where codigo_subcla_activos = pn_codigo_subcla_activos;
      exception when others then
        pv_error:='Error al momento de eliminar la informacion: <br>' || sqlerrm;
        return;
      end;
    end if;
  EXCEPTION WHEN OTHERS THEN
     pv_error:='Error general al procesar la informacion.<br>' || sqlerrm;
  END P_GUARDAR_SUBCLASIFICACION_ACT;
  
  --=====================================================
  PROCEDURE P_LST_SUBCLASIFICACION(pv_tipo_busqueda     in varchar2,
                                   pv_estado            in varchar2,
                                   C_LISTA              out ref_cursor,
                                   pv_error             out varchar2)
  IS
  BEGIN
    if pv_tipo_busqueda = 'T' then--TODOS
      OPEN C_LISTA FOR
        select * from ACT_SUBCLASIFICACION_ACTIVOS
        order by codigo_subcla_activos;
    end if;
    
    if pv_tipo_busqueda = 'E' then-- ESTADOS
      OPEN C_LISTA FOR
        select * from ACT_SUBCLASIFICACION_ACTIVOS
        where estado = pv_estado
        order by codigo_subcla_activos;
    end if;
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener el listado'|| sqlerrm;
  END P_LST_SUBCLASIFICACION;
  
  --=============================================================================== 
  PROCEDURE P_GUARDAR_SUBCLA_ACT_CUENTAS(pv_accion                  in varchar2,
                                         pn_codigo_subcla_activos   in number,
                                         pv_cue_codigo              in varchar2,
                                         pn_orden                   in number,
                                         pv_error                   out varchar2)
  IS
    ln_orden     number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
          select max(nvl(orden,0)) + 1 
          into ln_orden
          from ACT_SUBCLASIFICACION_CUENTAS
          where cue_codigo =pv_cue_codigo;
        exception when others then
          pv_error:='Error al momento de obtener el codigo' || sqlerrm;
          return;
        end; 
        
      begin
        insert into ACT_SUBCLASIFICACION_CUENTAS
        values( pn_codigo_subcla_activos,-- NUMBER not null,
                pv_cue_codigo,--            VARCHAR2(30) not null,
                ln_orden --                 NUMBER
               );
      exception when others then
        pv_error:='Error al momento de guardar la informacion: <br>' || sqlerrm;
        return;
      end;
    else
      begin
        delete from ACT_SUBCLASIFICACION_CUENTAS
        where codigo_subcla_activos = pn_codigo_subcla_activos
        and cue_codigo = pv_cue_codigo;
      exception when others then
        pv_error:='Error al momento de eliminar la informacion: <br>' || sqlerrm;
        return;
      end;
    end if;
  EXCEPTION WHEN OTHERS THEN
     pv_error:='Error general al procesar la informacion.<br>' || sqlerrm;
  END P_GUARDAR_SUBCLA_ACT_CUENTAS;
  
  --=====================================================
  PROCEDURE P_LST_SUBCLA_CUENTAS(pv_cue_codigo       in varchar2,
                                 pn_per_codigo       in number,
                                 pn_codigo_sucursal  in number,                     
                                 C_LISTA             out ref_cursor,
                                 pv_error            out varchar2)
  IS
  BEGIN
    OPEN C_LISTA FOR
      select sc.*, sa.descripcion,cp.cue_descripcion 
      from ACT_SUBCLASIFICACION_CUENTAS sc,
           con_plan cp,
           ACT_SUBCLASIFICACION_ACTIVOS sa
      where sc.cue_codigo = pv_cue_codigo
      and sc.cue_codigo = cp.cue_codigo
      and cp.per_codigo = pn_per_codigo
      and cp.codigo_sucursal=pn_codigo_sucursal
      and sc.codigo_subcla_activos = sa.codigo_subcla_activos
      order by sc.codigo_subcla_activos;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener el listado'|| sqlerrm;
  END P_LST_SUBCLA_CUENTAS;

  --=====================================================
  PROCEDURE P_CATEGORIAS_SOFTWARE(C_LISTA             out ref_cursor,
                                  pv_error            out varchar2)
  IS
  BEGIN
    OPEN C_LISTA FOR
      select * 
      from ACT_CATEGORIAS_SOFTWARE
      where estado = 'A'
      order by orden;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener el listado de categorias: '|| sqlerrm;
  END P_CATEGORIAS_SOFTWARE;

  --=====================================================
  PROCEDURE P_LISTA_SOFTWARE(pn_codigo_categoria in number,
                             C_LISTA             out ref_cursor,
                             pv_error            out varchar2)
  IS
  BEGIN
    OPEN C_LISTA FOR
      select * 
      from ACT_SOFTWARE
      where codigo_categoria = pn_codigo_categoria
      and estado = 'A'
      order by orden;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener el listado de software: '|| sqlerrm;
  END P_LISTA_SOFTWARE;

  --=====================================================
  PROCEDURE P_ANULA_ORDEN_COMPRA(pn_numero_solicitud in number,
                                 pn_id               in number,
                                 pv_error            out varchar2)
  IS
  BEGIN
    update ACT_DETALLE_SOLI_COMPRA
    set estado_realiza_compra='E'
    where numero_solicitud=pn_numero_solicitud
    and id =pn_id;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de anular la orden de compra: '|| sqlerrm;
  END P_ANULA_ORDEN_COMPRA;

  --=============================================================================== 
  --=============================================================================== 
  PROCEDURE P_VERIFICA_ACTI_BIENES_CTRL_USU(pn_codigo_usuario   in number,
                                         pv_mensaje          out varchar2,
                                         pv_error             out varchar2)
  IS
  ln_activos_pendientes          number:=0;
  ln_bienes_control              number:=0;
  lv_nombre_usuario              varchar2(100):=null;
  ln_codigo_sucursal_lab         number:=-1;
  lv_descripcion_sucursal        varchar2(100):=null;
  ln_existe_suministro           number:=0;
  BEGIN
    begin
      select f_nombre_usuario(pn_codigo_usuario)
      into lv_nombre_usuario
      from dual;
    exception when others then
      lv_nombre_usuario:=null;
    end;
    
    begin
      select codigo_sucursal_labora
      into ln_codigo_sucursal_lab
      from nom_empleados 
      where fecha_ingreso in (select max(fecha_ingreso) from nom_empleados
                              where numero_identificacion = (select usu_cedula  
                                                             from sifv_usuarios_sistema 
                                                             where codigo_usuario=pn_codigo_usuario))
      and numero_identificacion = (select usu_cedula  
                                   from sifv_usuarios_sistema 
                                   where codigo_usuario=pn_codigo_usuario);
    exception when others then
      ln_codigo_sucursal_lab:=-1;
    end;
    
    begin
      select f_nombre_sucursal(ln_codigo_sucursal_lab)
      into lv_descripcion_sucursal
      from dual;
    exception when others then
      lv_descripcion_sucursal:=null;
    end;
    
    select COUNT(*)--Verificamos los activos pendientes de recibir. 
    into ln_activos_pendientes
    from  ACT_ASIGNACION_BIENES ab
    where codigo_usuario_asignado=pn_codigo_usuario
    and estado='P'
    and tipo_proceso='A' --A = Asignacion de Activos B = Asignacion de Bienes de control
    order by ab.numero_solicitud,ab.id;

    select COUNT(*)--Verificamos los bienes de control pendientes de recibir. 
    into ln_bienes_control
    from  ACT_ASIGNACION_BIENES ab
    where codigo_usuario_asignado=pn_codigo_usuario
    and estado='P'
    and tipo_proceso='B' --A = Asignacion de Activos B = Asignacion de Bienes de control
    order by ab.numero_solicitud,ab.id;
    
    
    select count(*)--Verificamos los suministro por recibir.
    into ln_existe_suministro 
    from SUM_SOLICITUD_DET
    where sum_codigo_solicitud in(select sum_codigo_solicitud
                                  from sum_solicitud_cab
                                  where codigo_usu_solicitante  = pn_codigo_usuario
                                  and estado = 'T')
    and estado = 'T'
    and estado_entrega = 'P';
    
    if ln_activos_pendientes > 0 or ln_bienes_control > 0 then
      pv_mensaje:= 'Estimado usuario: ' || lv_nombre_usuario || '\n' || 
                 'Agencia: ' || lv_descripcion_sucursal || '\n\n' ||
                 'Tiene activos fijos o bienes de control asignados pendientes de recepcion, favor de realizar este proceso con el caracter de urgente.';
    end if;
    
    if ln_existe_suministro > 0 then
      pv_mensaje:= pv_mensaje || '\n\n Estimado usuario ' || lv_nombre_usuario || ' se ha generado su solicitud de recepción de suministros, esperando confirmación.';
    end if;
    
  EXCEPTION WHEN OTHERS THEN
     pv_error:='Error: al verificar la informacion de activos y bienes de control.' || sqlerrm;  
  END P_VERIFICA_ACTI_BIENES_CTRL_USU;

  --=============================================================================
  --=============================================================================
  PROCEDURE P_GRABAR_CAB_SOLI_DEV(pv_accion                 in varchar2,
                                  pd_ab_fecha               in date,
                                  pn_usu_codigo             in number,
                                  pn_codigo_sucursal        in number,
                                  pv_ab_observaciones       in varchar2,
                                  pn_codigo_empresa         in number,
                                  pn_ab_devolucion          in number,
                                  pv_dep_codigo             in varchar2,
                                  pn_numero_solicitud       in number,
                                  pn_id                     in number,
                                  pn_codigo_usu_devuelve    in number,
                                  pn_usuario_sesion         in number,
                                  pv_nombre_maquina         in varchar2,
                                  pv_estado                 in varchar2,
                                  pn_codigo_devolucion      in out number,
                                  Pv_Error                  out varchar2)
  IS
  ln_codigo_devolucion        number:=0;
  lv_SecuenciaDoc             varchar2(50):=null;
  lv_dep_codigo               varchar2(50):=null;
  ln_usu_codigo2              number:=0;
  ln_existe                   number:=0;
  BEGIN  
    if pv_accion = 'GRABAR' then
      begin
        
	    select count(*)
        into ln_existe
        from ACT_CAB_SOLICITUD_DEV
        where codigo_devolucion = pn_codigo_devolucion;
       
        if ln_existe > 0 then
          Pv_Error:= 'La solicitud: ' || pn_codigo_devolucion || ' ya se encuentra guardada.' || sqlerrm;
          return;
        end if;
	      
	      
	    select nvl(max(codigo_devolucion),0) + 1
        into ln_codigo_devolucion
        from ACT_CAB_SOLICITUD_DEV;

        insert into ACT_CAB_SOLICITUD_DEV 
        values (ln_codigo_devolucion,--   NUMBER not null,
                pd_ab_fecha,--            DATE not null,
                pn_usu_codigo,--          NUMBER(4) not null,
                pn_usu_codigo,--         NUMBER(4) not null,
                pn_codigo_sucursal,--     NUMBER(4) not null,
                pv_ab_observaciones,--    VARCHAR2(150),
                pn_codigo_empresa,--      NUMBER(4) not null,
                pn_ab_devolucion,--       NUMBER(4) not null,
                pv_dep_codigo,--          VARCHAR2(30),
                pn_numero_solicitud,--    NUMBER(10),
                pn_id,--                  NUMBER,
                pn_codigo_usu_devuelve,-- NUMBER(5),
                pn_usuario_sesion,--      NUMBER(5),
                pv_nombre_maquina,--      VARCHAR2(200),
                sysdate,--fecha_sistema       DATE,
                pv_estado,--              VARCHAR2(1)
                null,--ab_documento        VARCHAR2(15) not null,
                null,--observaciones_act   VARCHAR2(500),
                null,--codigo_sucursal_act NUMBER(4),
                null,--codigo_usuario_act  NUMBER(4),
                null,--nombre_maquina_act  VARCHAR2(200),
                null --fecha_actualiza     DATE
                );
        pn_codigo_devolucion:=ln_codigo_devolucion;
      exception when others then
        Pv_Error:='Exception BD: GUARDAR CABECERA SOLICITUD: '||sqlerrm;
      end;
    else
      --==Si aprueba generamos la devolucion.
      if pv_estado = 'A' then
        --==Guardamos la cabecera del la devolucion==--
        for cabDev in (select sd.Usu_Codigo,
                              sd.Ab_Devolucion,
                              sd.Codigo_Sucursal,
                              sd.Dep_Codigo,
                              sd.Numero_Solicitud,
                              sd.Id,
                              sd.Codigo_Usu_Devuelve
                       from ACT_CAB_SOLICITUD_DEV sd
                       where sd.codigo_devolucion = pn_codigo_devolucion)
        loop
          lv_dep_codigo:=cabDev.Dep_Codigo;
          P_GRABAR_CABASIGBIENES(pn_codigo_empresa,--          in number,
                                 pn_usuario_sesion,--         in number, 
                                 lv_SecuenciaDoc,--           out varchar2,
                                 pd_ab_fecha,--               in date,
                                 cabDev.Usu_Codigo,-- Pn_usu_codigo             in number,
                                 cabDev.Codigo_Sucursal,-- Pn_CodigoSucursal         in number, --SUCURSAL SELECCIONADA
                                 Pv_ab_observaciones,--       in varchar2,
                                 cabDev.Ab_Devolucion,-- Pn_es_devolucion          in number,--0 es asignacion, 1 es devolucion
                                 cabDev.Dep_Codigo,-- Pv_dep_codigo             in varchar2,
                                 cabDev.Numero_Solicitud,-- pn_numero_solicitud       in number,
                                 cabDev.Id,-- pn_id                     in number,
                                 cabDev.Codigo_Usu_Devuelve,-- pn_codigo_usu_devolucion  in number,
                                 pv_nombre_maquina,--         in varchar2,
                                 Pv_Error --                  out varchar2
                                 );
          if Pv_Error is not null then
            Pv_Error:= 'ERROR: Guardar cabecera devolucion: ' || Pv_Error;
            return;
          end if;
        end loop;
        --======
        
        --==Guardamos el detalle de la devolucion==--
        for detDev in(select sd.bie_codigo,
                             sd.Ab_Valor, 
                             sd.Ci_Documento,
                             sd.Ubic_Codigo,
                             sd.Confidencialidad,
                             sd.Integridad,
                             sd.Disponibilidad,
                             sd.Numero_Solicitud,
                             sd.Id,
                             sd.Id_Asignacion 
                      from ACT_DET_SOLICITUD_DEV SD
                      where sd.codigo_devolucion = pn_codigo_devolucion)
        loop
          begin
            P_GRABAR_DETASIGBIENES(pn_codigo_empresa,--    in number,
                                   pn_usu_codigo,--pn_usu_codigo       in number,
                                   pn_codigo_sucursal,--Pn_CodigoSucursal   in number, --SUCURSAL DE INGRESO AL SISTEMA
                                   lv_SecuenciaDoc,--Pv_SecuenciaDoc     in varchar2,
                                   detDev.Bie_Codigo,--Pv_Bie_Codigo       in varchar2,
                                   Pv_ab_observaciones,-- in varchar2,
                                   detDev.Ab_Valor,-- Pn_Valor            in number,
                                   lv_dep_codigo,-- Pv_dep_codigo       in varchar2,
                                   detDev.Ci_Documento,-- Pv_CI_Documento     in varchar2,--Documento de Ingreso a Bodega
                                   pn_ab_devolucion,--Pn_es_devolucion    in number,--0 es asignacion, 1 es devolucion
                                   detDev.Ubic_Codigo,-- pn_ubic_codigo      in number,
                                   detDev.Confidencialidad,-- pn_confidencialidad in number,
                                   detDev.Integridad,-- pn_integridad       in number,
                                   detDev.Disponibilidad,-- pn_disponibilidad   in number,
                                   detDev.Numero_Solicitud,-- pn_numero_solicitud in number,
                                   detDev.Id,-- pn_id               in number,
                                   detDev.Id_Asignacion,-- pn_id_asignacion    in number,
                                   0,--pn_codigo_usu_bodeguero   in number,
                                   Pv_Error --            out varchar2
                                   );
            if Pv_Error is not null then
              Pv_Error:= 'ERROR: Guardar Detalle devolucion: BIE_CODIGO: ' || detDev.Bie_Codigo || Pv_Error;
              return;
            end if;
          exception when others then
            Pv_Error:= 'Exception: Guardar Detalle devolucion: BIE_CODIGO: ' || detDev.Bie_Codigo || Pv_Error;
            return;
          end;
          --====
          
          --==Actualizamos el estado de los activos==--
          begin
            P_ACTUALIZA_ASIG_ESTADO_BIENES(0,--pn_asig_devolu               in number,       
                                           -1,--pn_id_asignacion             in number,
                                           'D',--pv_estado                    in varchar2,
                                           detDev.Bie_Codigo,--pv_bi_codigo                 in varchar2,
                                           pn_codigo_usu_devuelve,--pn_codigo_usu_rechaza        in number,
                                           Pv_ab_observaciones,--pv_observaciones_rechazo     in varchar2,
                                           lv_SecuenciaDoc,--pv_ab_documento              in varchar2,
                                           Pv_Error --pv_codigo_error              out varchar2
                                           );
            if Pv_Error is not null then
              Pv_Error:= 'ERROR: Guardar Asignacion Estados: BIE_CODIGO: ' || detDev.Bie_Codigo || Pv_Error;
              return;
            end if;
          exception when others then
            Pv_Error:= 'Exception: Guardar Asignacion Estados: BIE_CODIGO: ' || detDev.Bie_Codigo || Pv_Error;
            return;
          end;                               
        end loop;        
        --====
        
        --==Generamos la contabilizacion==--
        begin
          PK_contabiliza_compras.conta_devolucion_bienes(lv_SecuenciaDoc,--PV_NUMERO_DEVOLUCION       IN VARCHAR2,    
                                                         Pv_Error --             OUT VARCHAR2
                                                         );
          if Pv_Error is not null then
            Pv_Error:= 'ERROR: CONTABILIZA DEVOLUCION: AB_CODIGO: ' || lv_SecuenciaDoc || Pv_Error;
            return;
          end if;
        exception when others then
          Pv_Error:= 'Exception BD: CONTABILIZA DEVOLUCION: AB_CODIGO: ' || lv_SecuenciaDoc || Pv_Error;
            return;
        end;
        --======
        
        begin
          update ACT_CAB_SOLICITUD_DEV sd
          set sd.estado = pv_estado,
              ab_documento = lv_SecuenciaDoc,--        VARCHAR2(15) not null,
              observaciones_act = Pv_ab_observaciones,--   VARCHAR2(500),
              codigo_sucursal_act = pn_codigo_sucursal,-- NUMBER(4),
              codigo_usuario_act = pn_codigo_usu_devuelve,--  NUMBER(4),
              nombre_maquina_act = pv_nombre_maquina,--  VARCHAR2(200),
              fecha_actualiza = sysdate --    DATE
          where codigo_devolucion = pn_codigo_devolucion;
        exception when others then
          Pv_Error:='Exception BD: APROBAR CABECERA SOLICITUD: '||sqlerrm;
        end;
      else
        begin
          update ACT_CAB_SOLICITUD_DEV sd
          set sd.estado = pv_estado,
              ab_documento = '-1',--        VARCHAR2(15) not null,
              observaciones_act = Pv_ab_observaciones,--   VARCHAR2(500),
              codigo_sucursal_act = pn_codigo_sucursal,-- NUMBER(4),
              codigo_usuario_act = pn_codigo_usu_devuelve,--  NUMBER(4),
              nombre_maquina_act = pv_nombre_maquina,--  VARCHAR2(200),
              fecha_actualiza = sysdate --    DATE
          where codigo_devolucion = pn_codigo_devolucion;
        exception when others then
          Pv_Error:='Exception BD: NEGADO CABECERA SOLICITUD: '||sqlerrm;
        end;
      end if;
    end if;
  END P_GRABAR_CAB_SOLI_DEV;    

  --=============================================================================
  --=============================================================================
  PROCEDURE P_GRABAR_DET_SOLI_DEV(pn_codigo_devolucion       in number,
                                  pn_codigo_empresa          in number,
                                  pv_bie_codigo              in varchar2,
                                  pv_ab_observaciones        in varchar2,
                                  pn_ab_valor                in number,
                                  pv_ci_documento            in varchar2,
                                  pn_ubic_codigo             in number,
                                  pn_confidencialidad        in number,
                                  pn_integridad              in number,
                                  pn_disponibilidad          in number,
                                  pn_numero_solicitud        in number,
                                  pn_id                      in number,
                                  pn_id_asignacion           in number,
                                  pn_codigo_usu_bodeguero    in number,
                                  pn_num_reg                 in number,
                                  Pv_Error                   out varchar2)
  IS
  ln_codigo_devolucion        number:=0;
  BEGIN
    begin
      insert into ACT_DET_SOLICITUD_DEV 
      values (pn_codigo_devolucion,--    NUMBER not null,
              pn_codigo_empresa,--       NUMBER(4) not null,
              pv_bie_codigo,--           VARCHAR2(50) not null,
              pv_ab_observaciones,--     VARCHAR2(200),
              pn_ab_valor,--             NUMBER(16,2) not null,
              pv_ci_documento,--         VARCHAR2(15),
              pn_ubic_codigo,--          NUMBER(5),
              pn_confidencialidad,--     NUMBER(5),
              pn_integridad,--           NUMBER(5),
              pn_disponibilidad,--       NUMBER(5),
              pn_numero_solicitud,--     NUMBER(10),
              pn_id,--                   NUMBER,
              pn_id_asignacion,--        NUMBER,
              pn_codigo_usu_bodeguero,-- NUMBER(5),
              pn_num_reg --              NUMBER
              );
    exception when others then
      Pv_Error:='Exception BD: GUARDAR DETALLE SOLICITUD DEV.: '||sqlerrm;
    end;
  END P_GRABAR_DET_SOLI_DEV;    

  --=============================================================================
  --=============================================================================
  PROCEDURE P_DOCUMENTOS_SOLI_DEV(pv_tipo_busqueda         in varchar2,
                                    Pn_CodigoEmpresa         in number,
                                    Pn_CodigoUsuario         in varchar2,
                                    pn_ab_devolucion         in number,
                                    pd_fecha_inicial         in date,
                                    pd_fecha_final           in date,
                                    C_DOCUMENTO_CABECERA_usu out ref_cursor)
  IS
  BEGIN
    if pv_tipo_busqueda = 'T' then
      OPEN C_DOCUMENTO_CABECERA_usu FOR
        SELECT *
          FROM ACT_CAB_SOLICITUD_DEV
          WHERE codigo_usu_devuelve = Pn_CodigoUsuario
          and ab_devolucion=pn_ab_devolucion
          AND CODIGO_EMPRESA=Pn_CodigoEmpresa
          order by ab_documento;
    end if;
    
    if pv_tipo_busqueda = 'F' then
      OPEN C_DOCUMENTO_CABECERA_usu FOR
        SELECT *
          FROM ACT_CAB_SOLICITUD_DEV
          WHERE codigo_usu_devuelve = Pn_CodigoUsuario
          and ab_devolucion=pn_ab_devolucion
          AND CODIGO_EMPRESA=Pn_CodigoEmpresa
          and trunc(ab_fecha) between pd_fecha_inicial and pd_fecha_final
          order by ab_documento;
    end if;
  END P_DOCUMENTOS_SOLI_DEV;
  
  --=====================================================
  --=====================================================
  PROCEDURE P_DOCUMENTOS_CAB_DET_SOLI_DEV(Pn_CodigoEmpresa       in number,
                                          pn_codigo_devolucion   in varchar2,
                                          C_DOCUMENTO_CABECERA   out ref_cursor,
                                          C_DOCUMENTO_DETALLE    out ref_cursor)
  IS
  BEGIN
    OPEN C_DOCUMENTO_CABECERA FOR
      select c.codigo_devolucion,
              C.DEP_CODIGO,
              (select dep_descripcion from act_departamentos
                where dep_codigo=c.dep_codigo) dep_descripcion,
              C.AB_DOCUMENTO,
              C.AB_FECHA,
              C.USU_CODIGO,
              (select usu_apellidos || ' ' || usu_nombres 
                from sifv_usuarios_sistema
                where codigo_usuario=C.USU_CODIGO) usuario_cargo,
              C.USU_CODIGO2,
              C.CODIGO_SUCURSAL,
              (select descripcion from sifv_sucursales
               where codigo_sucursal=c.codigo_sucursal) descripcion_sucursal,
              C.AB_OBSERVACIONES,
              C.AB_DEVOLUCION,
              S.DESCRIPCION,
              (SELECT usu_apellidos || ' ' || usu_nombres USU_NOMBRE FROM sifv_usuarios_sistema WHERE codigo_usuario=C.USU_CODIGO2) USUARIO_DESTINO,
              C.CODIGO_USU_DEVUELVE,
              (select usu_apellidos || ' ' || usu_nombres USU_NOMBRE  from sifv_usuarios_sistema where codigo_usuario=C.codigo_usu_devuelve) nombre_usu_devuelve,
              UPPER((SELECT USU_APELLIDOS || ' ' || USU_NOMBRES  FROM SIFV_USUARIOS_SISTEMA 
               WHERE CODIGO_USUARIO=(SELECT CODIGO_USUARIO FROM ACT_BODEGUEROS WHERE BDG_PRINCIPAL='S' and BDG_TIPO='A'))) BODEGUERO 
      from ACT_CAB_SOLICITUD_DEV c,
           CA_SUCURSALES S
      where c.codigo_devolucion = pn_codigo_devolucion
      and C.CODIGO_SUCURSAL  = S.CODIGO_SUCURSAL;
      /*select * from ACT_CAB_SOLICITUD_DEV
      where codigo_devolucion = pn_codigo_devolucion;*/

    OPEN C_DOCUMENTO_DETALLE FOR
      SELECT dtact.*, 
             (select bie_descripcion from act_bienes where bie_codigo=dtact.bie_codigo) bie_descripcion,
             B.BIE_SERIE,
             'A' estado, 'Aceptado' descripcion_estado,
             (select ubic_descripcion 
             from act_departamento_ubicacion
             where ubic_codigo = dtact.Ubic_Codigo
             and dep_codigo=(SELECT dep_codigo
                             FROM ACT_CAB_SOLICITUD_DEV
                             where codigo_devolucion=dtact.codigo_devolucion)) ubic_descripcion
        FROM ACT_DET_SOLICITUD_DEV dtact, 
             ACT_BIENES B
        WHERE codigo_devolucion = pn_codigo_devolucion
        AND b.CODIGO_EMPRESA = Pn_CodigoEmpresa
        and dtact.bie_codigo = b.bie_codigo;
  END P_DOCUMENTOS_CAB_DET_SOLI_DEV;

  --=============================================================================
  --=============================================================================
  PROCEDURE P_BANDEJA_SOLI_DEV(pv_tipo_busqueda         in varchar2,
                               Pn_CodigoEmpresa         in number,
                               pn_ab_devolucion         in number,
                               pd_fecha_inicial         in date,
                               pd_fecha_final           in date,
                               C_DOCUMENTO_CABECERA_usu out ref_cursor)
  IS
  BEGIN
    if pv_tipo_busqueda = 'T' then
      OPEN C_DOCUMENTO_CABECERA_usu FOR
        SELECT sd.*, f_nombre_usuario(sd.codigo_usu_devuelve) nombre_usuario,
               (select dep_descripcion 
                from act_departamentos
                where dep_codigo = sd.dep_codigo) dep_descripcion
          FROM ACT_CAB_SOLICITUD_DEV sd
          WHERE sd.ab_devolucion=pn_ab_devolucion
          AND sd.CODIGO_EMPRESA=Pn_CodigoEmpresa
          and sd.estado = 'P'
          order by sd.ab_documento;
    end if;
    
    if pv_tipo_busqueda = 'F' then
      OPEN C_DOCUMENTO_CABECERA_usu FOR
        SELECT sd.*, f_nombre_usuario(sd.codigo_usu_devuelve) nombre_usuario,
               (select dep_descripcion 
                from act_departamentos
                where dep_codigo = sd.dep_codigo) dep_descripcion
          FROM ACT_CAB_SOLICITUD_DEV sd
          WHERE sd.ab_devolucion=pn_ab_devolucion
          AND sd.CODIGO_EMPRESA=Pn_CodigoEmpresa
          and sd.estado = 'P'
          and trunc(sd.ab_fecha) between pd_fecha_inicial and pd_fecha_final
          order by sd.ab_documento;
    end if;
  END P_BANDEJA_SOLI_DEV;

  --=============================================================================
  --=============================================================================
  PROCEDURE P_GRABAR_RECEPCION_SOLI_DEV(pn_codigo_devolucion      in number,
                                        pv_estado                 in varchar2,
                                        pv_ab_observaciones       in varchar2,
                                        pn_codigo_empresa         in number,
                                        pv_nombre_maquina         in varchar2,
                                        pn_codigo_usuario         in number,
                                        pn_codigo_sucursal        in number,
                                        Pv_Error                  out varchar2)
  IS
  lv_SecuenciaDoc             varchar2(50):=null;
  lv_dep_codigo               varchar2(50):=null;
  ln_usuario_dev              number:=0;
  lv_tipo_activo              varchar2(50):=null;
  BEGIN
    --==Si aprueba generamos la devolucion.
    if pv_estado = 'A' then
        --==Guardamos la cabecera del la devolucion==--
        for cabDev in (select sd.Usu_Codigo,
                              sd.Ab_Devolucion,
                              sd.ab_fecha,
                              sd.Codigo_Sucursal,
                              sd.Dep_Codigo,
                              sd.Numero_Solicitud,
                              sd.Id,
                              sd.Codigo_Usu_Devuelve
                       from ACT_CAB_SOLICITUD_DEV sd
                       where sd.codigo_devolucion = pn_codigo_devolucion)
        loop
          lv_dep_codigo:=cabDev.Dep_Codigo;
          ln_usuario_dev:=cabDev.Codigo_Usu_Devuelve;
          P_GRABAR_CABASIGBIENES(pn_codigo_empresa,--          in number,
                                 cabDev.Codigo_Usu_Devuelve,--         in number, 
                                 lv_SecuenciaDoc,--           out varchar2,
                                 cabDev.ab_fecha,--               in date,
                                 cabDev.Usu_Codigo,-- Pn_usu_codigo             in number,
                                 cabDev.Codigo_Sucursal,-- Pn_CodigoSucursal         in number, --SUCURSAL SELECCIONADA
                                 Pv_ab_observaciones,--       in varchar2,
                                 cabDev.Ab_Devolucion,-- Pn_es_devolucion          in number,--0 es asignacion, 1 es devolucion
                                 cabDev.Dep_Codigo,-- Pv_dep_codigo             in varchar2,
                                 cabDev.Numero_Solicitud,-- pn_numero_solicitud       in number,
                                 cabDev.Id,-- pn_id                     in number,
                                 cabDev.Codigo_Usu_Devuelve,-- pn_codigo_usu_devolucion  in number,
                                 pv_nombre_maquina,--         in varchar2,
                                 Pv_Error --                  out varchar2
                                 );
          if Pv_Error is not null then
            Pv_Error:= 'ERROR: Guardar cabecera devolucion: ' || Pv_Error;
            return;
          end if;
        end loop;
        --======
        
        --==Guardamos el detalle de la devolucion==--
        for detDev in(select sd.bie_codigo,
                             sd.Ab_Valor, 
                             sd.Ci_Documento,
                             sd.Ubic_Codigo,
                             sd.Confidencialidad,
                             sd.Integridad,
                             sd.Disponibilidad,
                             sd.Numero_Solicitud,
                             sd.Id,
                             sd.Id_Asignacion 
                      from ACT_DET_SOLICITUD_DEV SD
                      where sd.codigo_devolucion = pn_codigo_devolucion)
        loop
          begin
            P_GRABAR_DETASIGBIENES(pn_codigo_empresa,--    in number,
                                   ln_usuario_dev,--pn_usu_codigo       in number,
                                   -1,--Pn_CodigoSucursal   in number, --SUCURSAL DE INGRESO AL SISTEMA
                                   lv_SecuenciaDoc,--Pv_SecuenciaDoc     in varchar2,
                                   detDev.Bie_Codigo,--Pv_Bie_Codigo       in varchar2,
                                   Pv_ab_observaciones,-- in varchar2,
                                   detDev.Ab_Valor,-- Pn_Valor            in number,
                                   lv_dep_codigo,-- Pv_dep_codigo       in varchar2,
                                   detDev.Ci_Documento,-- Pv_CI_Documento     in varchar2,--Documento de Ingreso a Bodega
                                   1,--Pn_es_devolucion    in number,--0 es asignacion, 1 es devolucion
                                   detDev.Ubic_Codigo,-- pn_ubic_codigo      in number,
                                   detDev.Confidencialidad,-- pn_confidencialidad in number,
                                   detDev.Integridad,-- pn_integridad       in number,
                                   detDev.Disponibilidad,-- pn_disponibilidad   in number,
                                   detDev.Numero_Solicitud,-- pn_numero_solicitud in number,
                                   detDev.Id,-- pn_id               in number,
                                   detDev.Id_Asignacion,-- pn_id_asignacion    in number,
                                   0,--pn_codigo_usu_bodeguero   in number,
                                   Pv_Error --            out varchar2
                                   );
            if Pv_Error is not null then
              Pv_Error:= 'ERROR: Guardar Detalle devolucion: BIE_CODIGO: ' || detDev.Bie_Codigo || Pv_Error;
              return;
            end if;
          exception when others then
            Pv_Error:= 'Exception: Guardar Detalle devolucion: BIE_CODIGO: ' || detDev.Bie_Codigo || Pv_Error;
            return;
          end;
          --====
          
          --==Actualizamos el estado de los activos==--
          begin
            P_ACTUALIZA_ASIG_ESTADO_BIENES(0,--pn_asig_devolu               in number,       
                                           -1,--pn_id_asignacion             in number,
                                           'D',--pv_estado                    in varchar2,
                                           detDev.Bie_Codigo,--pv_bi_codigo                 in varchar2,
                                           ln_usuario_dev,--pn_codigo_usu_rechaza        in number,
                                           Pv_ab_observaciones,--pv_observaciones_rechazo     in varchar2,
                                           lv_SecuenciaDoc,--pv_ab_documento              in varchar2,
                                           Pv_Error --pv_codigo_error              out varchar2
                                           );
            if Pv_Error is not null then
              Pv_Error:= 'ERROR: Guardar Asignacion Estados: BIE_CODIGO: ' || detDev.Bie_Codigo || Pv_Error;
              return;
            end if;
          exception when others then
            Pv_Error:= 'Exception: Guardar Asignacion Estados: BIE_CODIGO: ' || detDev.Bie_Codigo || Pv_Error;
            return;
          end;                               
        end loop;        
        --====
        
        --==Generamos la contabilizacion==--
        begin
          select substr(bie_codigo,1,2)
          into lv_tipo_activo
          from COOPCREA.ACT_DET_SOLICITUD_DEV SD
          where sd.codigo_devolucion = pn_codigo_devolucion
          and rownum = 1;
        exception when others then
          Pv_Error:='Exception: VERIFICA TIPO ACTIVO: ' || sqlerrm;
          return;
        end;
        
        --BC= Biendes de control no se contabiliza
        if lv_tipo_activo <> 'BC' then
          begin
            PK_contabiliza_compras.conta_devolucion_bienes(lv_SecuenciaDoc,--PV_NUMERO_DEVOLUCION       IN VARCHAR2,    
                                                           Pv_Error --             OUT VARCHAR2
                                                           );
            if Pv_Error is not null then
              Pv_Error:= 'ERROR: CONTABILIZA DEVOLUCION: AB_CODIGO: ' || lv_SecuenciaDoc || Pv_Error;
              return;
            end if;
          exception when others then
            Pv_Error:= 'Exception BD: CONTABILIZA DEVOLUCION: AB_CODIGO: ' || lv_SecuenciaDoc || Pv_Error;
              return;
          end;
        end if;
        --======
        
        --======
        begin
          update ACT_CAB_SOLICITUD_DEV sd
          set sd.estado = pv_estado,
              ab_documento = lv_SecuenciaDoc,--        VARCHAR2(15) not null,
              observaciones_act = Pv_ab_observaciones,--   VARCHAR2(500),
              codigo_sucursal_act = pn_codigo_sucursal,-- NUMBER(4),
              codigo_usuario_act = pn_codigo_usuario,--  NUMBER(4),
              nombre_maquina_act = pv_nombre_maquina,--  VARCHAR2(200),
              fecha_actualiza = sysdate --    DATE
          where codigo_devolucion = pn_codigo_devolucion;
        exception when others then
          Pv_Error:='Exception BD: APROBAR CABECERA SOLICITUD: '||sqlerrm;
        end;
      else
        begin
          update ACT_CAB_SOLICITUD_DEV sd
          set sd.estado = pv_estado,
              ab_documento = '-1',--        VARCHAR2(15) not null,
              observaciones_act = Pv_ab_observaciones,--   VARCHAR2(500),
              codigo_sucursal_act = pn_codigo_sucursal,-- NUMBER(4),
              codigo_usuario_act = pn_codigo_usuario,--  NUMBER(4),
              nombre_maquina_act = pv_nombre_maquina,--  VARCHAR2(200),
              fecha_actualiza = sysdate --    DATE
          where codigo_devolucion = pn_codigo_devolucion;
        exception when others then
          Pv_Error:='Exception BD: NEGADO CABECERA SOLICITUD: '||sqlerrm;
        end;
      end if;
  END P_GRABAR_RECEPCION_SOLI_DEV;    

  --=============================================================================
  --=============================================================================
  PROCEDURE P_DATOS_USUARIO_ACTIVOS(pn_codigo_usuario    in number,
                                    C_DATOS_USU          out ref_cursor,
                                    pv_error             out varchar2)
  IS
    lv_dep_codigo               varchar2(20):=null;
    ln_codigo_sucursal_labora   number:=0;
  BEGIN
    begin
      select dep_codigo
      into lv_dep_codigo
      from sifv_usuarios_sistema 
      where codigo_usuario=pn_codigo_usuario;
    exception when others then
      lv_dep_codigo:='001';
    end;
    
    begin
      select codigo_sucursal_labora
      into ln_codigo_sucursal_labora
      from nom_empleados 
      where fecha_ingreso in (select max(fecha_ingreso) from nom_empleados
                              where numero_identificacion = (select usu_cedula  
                                                             from sifv_usuarios_sistema 
                                                             where codigo_usuario=pn_codigo_usuario))
      and numero_identificacion = (select usu_cedula  
                                   from sifv_usuarios_sistema 
                                   where codigo_usuario=pn_codigo_usuario);
    exception when others then
      ln_codigo_sucursal_labora:=0;
    end;                              
                             
    OPEN C_DATOS_USU FOR
      select lv_dep_codigo dep_codigo, ln_codigo_sucursal_labora codigo_sucursal_labora
      from dual;
 
 EXCEPTION WHEN OTHERS THEN
   pv_error:='Exception BD: DATOS USUARIO ACTIVOS: ' || sqlerrm;
 END P_DATOS_USUARIO_ACTIVOS;
 
  --=============================================================================
  --=============================================================================
  PROCEDURE P_USUARIOS_ACTIVOS(C_USUARIOS          out ref_cursor,
                               pv_error            out varchar2)
  IS
  BEGIN
    OPEN C_USUARIOS FOR
      SELECT S.*, USU_APELLIDOS || ' ' || USU_NOMBRES NOMBRE_USUARIO
      FROM SIFV_USUARIOS_SISTEMA S
      WHERE CODIGO_EMPRESA=1
      and estado = 'A'
      and tipo_usuario = 'F'
      order by USU_APELLIDOS;
 
 EXCEPTION WHEN OTHERS THEN
   pv_error:='Exception BD: USUARIO ACTIVOS: ' || sqlerrm;
 END P_USUARIOS_ACTIVOS;

  --=====================================================
  --=====================================================
  PROCEDURE P_LISTADO_ACTIVOS_BIENES_BAJA(Pn_CodigoEmpresa     in number,
                                          pv_bie_as            in varchar2,
                                          C_LISTA_ACTIVOS      out ref_cursor,
                                          pv_error             out varchar2)
  IS
  BEGIN
    OPEN C_LISTA_ACTIVOS FOR
      select bie_descripcion,BIE_CODIGO,BIE_SERIE,BIE_VALOR,
             CI_DOCUMENTO, bie_as 
      from (SELECT bie_descripcion||' - '||bie_codigo BIE_DESCRIPCION,BIE_CODIGO,BIE_SERIE,BIE_VALOR,
                   CI_DOCUMENTO, bie_as
            FROM ACT_BIENES
            WHERE AB_DOCUMENTO IS NULL OR SUBSTR(AB_DOCUMENTO,1,2) <>'AB'
            AND NVL(BIE_BAJA,'N') <> 'S'
            AND CODIGO_EMPRESA=Pn_CodigoEmpresa
            ORDER BY bie_descripcion)
      WHERE bie_as = pv_bie_as;

  EXCEPTION WHEN OTHERS THEN
    pv_error:='Exception BD: Lista activos bienes baja: ' || sqlerrm;
  END P_LISTADO_ACTIVOS_BIENES_BAJA;


end PK_ACTIVOSFIJOS;
/
