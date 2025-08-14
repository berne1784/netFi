create or replace PACKAGE                                                       PK_MDT_PAGO_AGIL AS 

TYPE ref_cursor IS REF CURSOR;

    PROCEDURE P_OBTENER_SERVICIOS_EMPRESA(
        pv_grupo     IN VARCHAR2,
        pv_servicio_empresa IN VARCHAR2,
        pv_tipo_pago IN VARCHAR2,
        pv_codige_ref2 IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2);

  --===========================================================================
  --===========================================================================  
  
    PROCEDURE P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO(
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    );

  --===========================================================================
  --===========================================================================        

    PROCEDURE P_PA_INFO_CONTA_WEB(pn_codigo_ip  in NUMBER,
                                C_DATOS      out ref_cursor,
                                pv_error      out  varchar2);  

  --===========================================================================
  --===========================================================================        
                                
    PROCEDURE P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO(pv_secuencia_pago    in varchar2,
                                C_CABECERA           out ref_cursor,
                                C_DETALLE            out ref_cursor,
                                pv_error             out  varchar2);
          
  --===========================================================================
  --===========================================================================        
                                
    PROCEDURE P_USUARIO_ROL_CAJERO( pv_codigo_sucursal  in varchar2,
                                    C_USUARIO           out ref_cursor,
                                    pv_error             out  varchar2);
                                    
  --===========================================================================
  --=========================================================================== 
                                    
  PROCEDURE P_OBTIENE_PAGOS(  pv_usuario      in varchar2,
                            pv_referencia   in varchar2,
                            C_DATOS         out ref_cursor,
                            pv_error        out varchar2);

  --===========================================================================
  --=========================================================================== 
  
  PROCEDURE P_CONSULTA_PAGOS_IMPRESION_PAGO_AGIL(   pn_codigo_empresa       in number,
                                                    pn_secuencia_pago       in number,
                                                    c_datos                 out ref_cursor,
                                                    c_datos_empresa         out ref_cursor,
                                                    pv_error                out  varchar2);
  
  --===========================================================================
  --===========================================================================                                                     
  
  PROCEDURE P_DATOS_IMPRESION(pn_codigo_empresa       in number,
                                pn_secuencia_pago    in number,
                                c_datos                 out ref_cursor,
                                c_datos_empresa         out ref_cursor);
  
    --===========================================================================
  --=========================================================================== 
  
  PROCEDURE P_OBTIENE_PAGOS_FECHA(  pv_socio      in varchar2,
                                    pv_fecha_ini  in varchar2,
                                    pv_fecha_fin  in varchar2,
                                    C_DATOS         out ref_cursor,
                                    pv_error        out varchar2);
                                   
	--===========================================================================
  --===========================================================================  
  
    PROCEDURE P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO_APP(
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    );
    
  --===========================================================================
  --===========================================================================  
  
    PROCEDURE P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO_MEJORADO(
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    );

  --===========================================================================
  --===========================================================================  
  
    PROCEDURE P_OBTENER_SERVICIOS_EMPRESA_IDSERVICIO(    
    pv_servicio_empresa IN VARCHAR2,
    pv_codigo_servicio  IN VARCHAR2,  
    c_datos             OUT ref_cursor,
    pv_error            OUT VARCHAR2);

   
 --===========================================================================
 -- Descripción: Listado de los servicios activados de pago agil
 --===========================================================================  
  
    PROCEDURE P_LISTADO_SERVICIOS_HABILITADOS (
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    );   

 --===========================================================================
 -- Descripción: Listado para el menu de recargas de Pago Agil
 --===========================================================================  
  
    PROCEDURE P_LISTADO_RECARGAS (
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    );   
   
 --===========================================================================
 -- Descripción: Listado de combos para el submenu de recargas de Pago Agil
 --===========================================================================  
  
    PROCEDURE P_LISTADO_RECARGAS_COMBOS ( pv_codigoEntidad		IN 	varchar2,
									        c_datos      OUT ref_cursor,
									        pv_error     OUT VARCHAR2
    );
 
  --===========================================================================
 -- Descripción:  Obtiene lista de busqueda para reimpresion de comprobantes
 --===========================================================================  
 
    PROCEDURE P_TIPO_BUSQUEDA_ENTIDAD(  pn_codigo_entidad       in number,
                                        pv_error                out varchar2,
                                        c_datos                 out ref_cursor);
                                
END PK_MDT_PAGO_AGIL;