
--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi, Ing David Espinoza, Ing Bernardo Cuzco
-- Fecha creacion: 15-NOVIEMBRE-2023
-- Descripcion: Procedimiento para el proceso de solicitud de TC por MODELO
--------------------------------------------------------------------------------------


CREATE OR REPLACE PACKAGE COOPCREA.PK_TARJETAS_CREDITO_MODELO
AS
-- Package header

 TYPE ref_cursor IS REF CURSOR;   

  --===========================================================================
   -- Descripción: Guarda las solicitudes que son negadas o rechazadas por el modelo
  --===========================================================================
    PROCEDURE p_soli_negadas_rechazadas_modelo (
        pn_codigo_socio         IN NUMBER,
        pn_codigo_empresa       IN NUMBER,
        pv_estado		        IN varchar2,
        pn_codigo_canal		    IN NUMBER,
        pn_codigo_sucursal      IN NUMBER,
        pn_tipo_solicitud      IN varchar2,
        pn_estado_solicitud		IN varchar2,
        pv_error				OUT varchar2
    );
   
--===================================================================
 --Descripcion: lista cuentas para modelo de TC
--===================================================================
  PROCEDURE P_DATOS_SOCIO_MODELO(Pn_codigoEmpresa   in number,
                                Pn_Codigo_socio    in number,
                                C_DATOS_SOCIO      out ref_cursor,
                                C_CUENTAS          out ref_cursor,
                                C_DIRECCION_ENTREGA  out ref_cursor
                               );                                 
--===================================================================
 --Descripcion: guarda solicitudes en estado NM negadas por el modelo
--===================================================================                              
 PROCEDURE P_SOLICITUD_TC_MASIVO_NEGADA(Pn_codigo_empresa            in number,
                                  Pn_codigo_socio              in number,
                                  Pn_codigo_usuario_ejecutivo  in number, 
                                  Pn_bin                       in number, 
                                  Pv_lugar_direccion           in varchar2,
                                  Pv_direccion                 in varchar2,
                                  Pv_estado_tc                 in varchar2,
                                  Pv_obs                       in varchar2,
                                  Pn_codigo_sucursal           in number,
                                  Pn_codigo_agencia            in number,
                                  Pv_email                     in varchar2,
                                  Pv_codigo_terminal           in varchar2,
                                  Pn_codigo_usuario            in number,
                                  pn_codigo_canal              IN NUMBER,
                                  pv_tipo_solicitud            IN VARCHAR2,
                                  pv_error                     out varchar2                                  
								  );                              
   --====================================================================
   -- DESCRIPCION: se obtiene la auditorio de las condiciones y politicas
  --=====================================================================
  PROCEDURE P_AnalisisAuditoria_SEL(pn_codigo          in number,
								    pn_paso          in number,
                                   C_DATOS            out ref_cursor,
                                   pv_error           out varchar2);   

                                  
   --====================================================================
   -- DESCRIPCION: se lista los estados para las tarjetas
  --===================================================================== 
 
    PROCEDURE P_ESTADOS_TC (C_ESTADOS               OUT ref_cursor);  

   --====================================================================
   -- DESCRIPCION: Obtiene lista de tc preaprobadas
  --===================================================================== 
    
    PROCEDURE p_tc_preaprobadas (c_datos            out ref_cursor,
                                 pv_error           out varchar2);
                                 
 
   --====================================================================
   -- DESCRIPCION: Obtiene lista de tc preaprobadas
  --===================================================================== 

    PROCEDURE p_estado_tc_preaprobadas (c_datos            out ref_cursor,
                                        pv_error           out varchar2);
                                        
  --===========================================================================
   -- Descripción: Registra los motivos de rechazo. 
  --===========================================================================
  
    PROCEDURE p_ingresa_motivo_rechazo_tc(  pn_codigo_socio         in number,
                                            pn_codigo_empresa       in number,
                                            pv_solicitud_estado     in varchar2,
                                            pn_codigo_canal         in number,
                                            pn_id_sucursal          in number,
                                            pv_tipo_solicitud       in varchar2,
                                            pv_estado_solicitud     in varchar2,
                                            pv_observacion          in varchar2,
                                            pv_prem_id              in number,
                                            pv_estd_solic_modelo    in varchar2,
                                            pv_error                out varchar2);
                                           
--===============================================================
   --Descripcion: Actualizar de la tabla TC_SOLICITUD_MODELO
--===============================================================
  PROCEDURE P_ACTUALIZA_SOLICITUD_MOD(pn_codigoSocio        in number,
                                pv_esta_soli          in varchar2,
                                pv_error              out varchar2);     
                               
                               
--===============================================================
   --Descripcion: Lista bandeja de analista
--=============================================================== 
 
PROCEDURE P_LISTA_BUSQ_SOLICITUD_TC_MODELO (C_LISTA_SOL_TC       out ref_cursor);

   --====================================================================
   -- DESCRIPCION: Obtiene nro de ultima imagen de solcitud masiva
  --===================================================================== 

    PROCEDURE p_obtiene_maxima_linea_pdf (  pv_codigo_grupo         in number,
                                            pv_codigo_documento     in number,
                                            pv_numero_operacion     in number,
                                            c_datos                 out ref_cursor,
                                            pv_error                out varchar2);

END PK_TARJETAS_CREDITO_MODELO;