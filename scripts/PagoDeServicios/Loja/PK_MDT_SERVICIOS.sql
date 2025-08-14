--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 12-agosto-2022
-- Descripcion: Se debe remplazar todo el paquete por el siguiente
--------------------------------------------------------------------------------


--=========================================================================================================================================================================================================================================================
--
-- DECLARACION MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS
--
--=========================================================================================================================================================================================================================================================

CREATE OR REPLACE PACKAGE MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS
AS

TYPE ref_cursor IS REF CURSOR;

PROCEDURE P_INFO_CUENTAS(pn_canal IN NUMBER,
                            pn_codigo_ip  in number,    
                                C_DATOS_CUENTA       out ref_cursor,
                                pv_error      out  varchar2);
 --===========================================================================
 --=========================================================================== 
                               
PROCEDURE P_INFO_CONTA_VEN(pn_codigo_ip  in number,    
                           C_DATOS       out ref_cursor,
                                pv_error      out  varchar2);
 --===========================================================================
 --===========================================================================                
  PROCEDURE P_INFO_CONTA_APP(pn_codigo_ip  in number,    
                                C_DATOS       out ref_cursor,
                                pv_error      out  varchar2);
 --===========================================================================
 --===========================================================================
 PROCEDURE P_INFO_CONTA_WEB(pn_codigo_ip  in NUMBER,
                                C_DATOS      out ref_cursor,
                                pv_error      out  varchar2);                               
 --===========================================================================
 --===========================================================================                                                                   
  PROCEDURE P_DATOS_CONSULTA_SOCIO(pv_mcli_numero_id      in varchar2,
                             c_sdtdatos             out ref_cursor,
                             pv_error               out  varchar2);
 --===========================================================================
 --===========================================================================                             
                         
  PROCEDURE P_SEQ_PAGO_POR_ENTIDADES(pn_entidad       in number,
                                   C_SEC_PAGO      out ref_cursor,
                                   pv_error         out  varchar2);
 --===========================================================================
 --===========================================================================           
  PROCEDURE P_SEQ_PAGO_TRANSA_RECAUDACION(C_SECUENCIA out ref_cursor,
                                        pv_error  out  varchar2);
 --===========================================================================
 --===========================================================================                                  
PROCEDURE P_GRABAR_TRANSA_RECAUDACION(  pv_acccion  in varchar2,
                                            pv_secuencia_pago           in varchar2,
                                            pv_tipo_id                  in varchar2,
                                            pv_id_contribuyente         in varchar2,
                                            pv_nombre_contribuyente     in varchar2,
                                            pv_es_socio                 in varchar2,
                                            pn_codigo_socio             in number,
                                            pn_porcentaje_iva           in number,
                                            pn_total_rubros             in number,
                                            pn_comision                 in number,
                                            pn_total_pagar              in number,
                                            pn_codigo_movimiento        in number,
                                            pn_codigo_movimiento_ot     in number,                                            
                                            pv_autorizacion             in varchar2,
                                            pn_codigo_empresa           in number,
                                            pn_codigo_sucursal          in number,
                                            pn_codigo_agencia           in number,
                                            pn_codigo_usuario           in number,       
                                            pv_nombre_maquina           in varchar2,
                                            pv_plataforma               in varchar2,
                                            pv_telefono                 in varchar2,
                                            pv_e_mail                   in varchar2,
                                            pv_observaciones_anula      in varchar2,
                                            pv_secuencia                in varchar2,
                                            pn_codigo_ip                in number,
                                            pn_entidad                  in number,
                                            pn_canal                    in varchar2,
                                            pn_forma_pago               in varchar2,
                                            pn_codigo_movimiento_cre    in number,
                                            pn_secuencial_entidad    in varchar2,
                                            pn_id_propietario           in varchar2,
                                            pn_nombre_propietario       in varchar2,
                                            pv_error                    out varchar2); 
 --===========================================================================
 --===========================================================================                                            
  PROCEDURE P_GRABAR_RUBROS_PAGADOS(pn_id_consulta            in number,
                                    pv_id_contribuyente       in varchar2,
                                    pn_num_registro           in number,
                                    pn_anio                   in varchar2,
                                    pv_referencia             in varchar2,         
                                    pv_codinstalmedidor       in varchar2,
                                    pv_codigorubro            in varchar2,
                                    pv_secuencia_pago         in varchar2,
                                    pv_valor_adeudado         in number,
                                    pv_descripcion            in varchar2,
                                    pv_descuento              in number,
                                    pv_multa                  in number,
                                    pv_iva                    in number,
                                    pv_mora                   in varchar2,
                                    pn_codigo_movimiento      in number,
                                    pn_total_rubros           in number,
                                    pn_comision               in number,
                                    pn_entidad                in number,
                                    pn_solicitud_id           in varchar2,
                                    pn_direccion              in varchar2,
                                    pn_secuencial_entidad     in varchar2,
                                    pv_error                  out varchar2);
                                    
 --===========================================================================
  --=========================================================================== 
                            
 PROCEDURE P_INFO_PAGO_SECUENCIA(pv_secuencia_pago  in varchar2,
							C_DATOS_PAGO       out ref_cursor,
                            pv_error      	  out  varchar2);

--===========================================================================
 --===========================================================================
  PROCEDURE P_DATOS_IVA(PV_ERROR           OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                        C_CONSULTA         OUT ref_cursor);
                                                                      

  --=============================================================================
  --=============================================================================  
                         
                               
PROCEDURE P_CONSULTA_PAGOS_REGISTRADOS(pn_codigo_empresa    in number,
                                         pn_codigo_usuario    in number,
                                         pn_codigo_ip         in number,                      
                                         C_TRANSACCIONES      out ref_cursor,
                                         C_TOTAL              out ref_cursor,
                                         pv_error             out  varchar2);
                                         
 --=============================================================================
 --=============================================================================
                               
PROCEDURE P_CONSULTA_PAGOS_IMPRESION(pv_secuencia_pago    in varchar2,
                                      C_CABECERA           out ref_cursor,
                                      C_DETALLE            out ref_cursor,
                                      pv_error             out  varchar2);
--=============================================================================
--=============================================================================
                                     
PROCEDURE P_SECUENCIA(pv_entidad		IN varchar2,
					  C_SECUENCIA      out ref_cursor,
                      pv_error         out  varchar2);
                        
 --=============================================================================
 --=============================================================================
                                                       
 PROCEDURE P_DATOS_IMPRESION(pn_codigo_empresa       in number,
                                pn_secuencia_pago    in number,
                                c_datos                 out ref_cursor,
                                c_datos_empresa         out ref_cursor);
                            
  --===========================================================================
  --===========================================================================
 PROCEDURE P_LISTA_PRODUCTOS_ENTIDAD (pn_codigo_entidad       in number,
                                      pv_error                out varchar2,
                                      c_datos                 out ref_cursor);
                                  
  --===========================================================================
  --=========================================================================== 
  PROCEDURE P_CONSULTA_FAVORITOS_PAGOS(PN_CODIGO_SOCIO      IN NUMBER,
                                      PV_CODIGO_PRODUCTO       IN VARCHAR,
                                      C_FAVORITOS              OUT ref_cursor);

  --===========================================================================
  --=========================================================================== 
  PROCEDURE P_MANT_FAVORITOS_PAGOS(PN_CODIGO_FAV_SOCIO    IN NUMBER,
                                      PN_CODIGO_SOCIO        IN NUMBER,
                                      PV_CODIGO_PRODUCTO       IN VARCHAR,
                                      PV_NUM_REFERENCIA        IN VARCHAR2,
                                      PV_DESCRIPCION           IN VARCHAR2,
                                      PV_OPCION                IN VARCHAR2,
                                      PV_ERROR             out varchar2);
                                     
   --===========================================================================
  --=========================================================================== 
                                     
 PROCEDURE P_LISTAS_CODIGOS_MEDIATOR(pn_codigo_entidad       in number,
                                     pv_error                out varchar2,
                                     c_datos                 out ref_cursor);
                              
 --=============================================================================
 --=============================================================================
 
 PROCEDURE P_TIPO_BUSQUEDA(C_DATOS      out ref_cursor,
                            pv_error     out  varchar2);     
                           
 --=============================================================================    
 --============================================================================= 
 
 PROCEDURE P_INFO_CISNERGIA_OFICINA_CAJA_EXTERNA(	pn_codigo_ip  		in number,    
											    	C_DATOS      out ref_cursor,
												    pv_error      		out  varchar2);
                                                              
 --=============================================================================    
 --=============================================================================
 
 PROCEDURE P_CAMBIO_FECHA_PAGO_CONTABLE(	pn_codigo_ip  		in number,
                                            pn_fecha            in varchar2,
                                            pv_fechaSistema      out varchar2,
											pv_error      		out  varchar2);
 
 --=============================================================================    
 --=============================================================================
 PROCEDURE P_INFO_ENTIDADES_ID(pn_codigo_entidad  	IN varchar2,
    					 	   C_DATOS_ENT       out ref_cursor,
                               pv_error      out  varchar2);                     
        
 --=============================================================================    
 --=============================================================================  	
 	                        
 PROCEDURE P_INFO_ENTIDADES(C_DATOS_ENT       out ref_cursor,
                             pv_error      out  varchar2);
                            
 --=============================================================================    
 --============================================================================= 
                            
 PROCEDURE P_LISTA_TRANSA_USUARIOS(pv_codigo_rol         in varchar2,
                                  pn_codigo_usuario     in number,
                                  pn_codigo_empresa     in number,                      
                                  pn_codigo_sucursal    in number,
                                  pn_codigo_entidad    in NUMBER,
                                  pv_tipo_busqueda      in varchar2,                      
                                  C_TRANSACCIONES       OUT ref_cursor,
                                  PV_ERROR              OUT VARCHAR2);                                   
 --=============================================================================    
 --=============================================================================     
 
 PROCEDURE P_USUARIOS_AGENCIA(pn_codigo_agencia     in number,
                             pn_codigo_sucursal    in number,    
                             pn_codigo_empresa     in number,
                             pv_codigo_rol         in varchar2,
                             C_USUARIOS            OUT ref_cursor,
                             PV_ERROR             OUT VARCHAR2);              
 --=============================================================================    
 --=============================================================================       									
END PK_MDT_SERVICIOS;
--=========================================================================================================================================================================================================================================================
--
-- CUERPO MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS
--
--=========================================================================================================================================================================================================================================================

CREATE OR REPLACE PACKAGE BODY MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS
AS
 --===========================================================================
--Descripcion: Obtener cuentas contables y valores de comision por codigo de entidad, por el id del canal.
 --===========================================================================
PROCEDURE P_INFO_CUENTAS(pn_canal IN NUMBER,
                        pn_codigo_ip  in number, 
                        C_DATOS_CUENTA       out ref_cursor,
                        pv_error      out  varchar2)
  IS 
  BEGIN		
		OPEN C_DATOS_CUENTA FOR
         SELECT msc.*, msc2.VALOR_COMISION
         FROM MDT_PAGOSERVICIOS.MDT_SRP_CUENTAS msc, MDT_PAGOSERVICIOS.MDT_SRP_COMISIONES msc2  
         WHERE msc.ID_ENTIDAD = pn_codigo_ip
        AND msc.ID_ENTIDAD = msc2.ID_ENTIDAD
        AND msc2.ID_CANAL = pn_canal;
		 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales.' || sqlerrm;
  END P_INFO_CUENTAS; 
 
 --===========================================================================
 --Descripcion: Obtiene codigo transaccion y concepto por ventanilla, por codigo de entidad.
 --===========================================================================
 
PROCEDURE P_INFO_CONTA_VEN(pn_codigo_ip  in number, 
                                C_DATOS       out ref_cursor,
                                pv_error      out  varchar2)
  IS
  BEGIN
      OPEN C_DATOS FOR
         SELECT msc.CODIGO_PRODUCTO, msc.CODIGO_TRANSACCION, msc.CODIGO_CONCEPTO, 
         msc.COD_CONFIGURACION, mconf.DESCRIPCION 
         FROM MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE msc,
         MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES mconf
			WHERE msc.COD_CONFIGURACION = mconf.COD_CONFIGURACION 
			AND msc.COD_CONFIGURACION IN (1,3,4,5,6,7,8,9)
			AND mconf.ID_CANAL = 2
			AND msc.ID_ENTIDAD = pn_codigo_ip;
		
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales.' || sqlerrm;
  END P_INFO_CONTA_VEN;

 --===========================================================================
 --Descripcion: Obtiene codigo transaccion y concepto por app, por codigo de entidad.
 --===========================================================================
 PROCEDURE P_INFO_CONTA_APP(pn_codigo_ip  in number,    
                                C_DATOS       out ref_cursor,
                                pv_error      out  varchar2) 
  IS
  BEGIN 
      OPEN C_DATOS FOR
         SELECT msc.CODIGO_PRODUCTO, msc.CODIGO_TRANSACCION, msc.CODIGO_CONCEPTO, 
         msc.COD_CONFIGURACION, mconf.DESCRIPCION 
         FROM MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE msc,
         MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES mconf
			WHERE msc.COD_CONFIGURACION = mconf.COD_CONFIGURACION 
			AND msc.COD_CONFIGURACION IN (10,11,12,13,14,15,16,24)
			AND mconf.ID_CANAL = 5
			AND msc.ID_ENTIDAD = pn_codigo_ip;	       
         
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales.' || sqlerrm;
  END P_INFO_CONTA_APP;
 --===========================================================================
 --Descripcion: Obtiene codigo transaccion y concepto por web, por codigo de entidad.
 --===========================================================================
 PROCEDURE P_INFO_CONTA_WEB(pn_codigo_ip  in number,    
                                C_DATOS       out ref_cursor,
                                pv_error      out  varchar2)
  IS
  BEGIN
      OPEN C_DATOS FOR
          SELECT msc.CODIGO_PRODUCTO, msc.CODIGO_TRANSACCION, msc.CODIGO_CONCEPTO, 
         msc.COD_CONFIGURACION, mconf.DESCRIPCION 
         FROM MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE msc,
         MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES mconf
			WHERE msc.COD_CONFIGURACION = mconf.COD_CONFIGURACION 
			AND msc.COD_CONFIGURACION IN (17,18,19,20,21,22,23,25)
			AND mconf.ID_CANAL = 4
			AND msc.ID_ENTIDAD = pn_codigo_ip;
        
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales.' || sqlerrm;
  END P_INFO_CONTA_WEB;
 --===========================================================================
 --Descripcion: Consulta los datos del socio por numero de cedula.
 --===========================================================================

	PROCEDURE P_DATOS_CONSULTA_SOCIO(pv_mcli_numero_id      in varchar2,
		                             c_sdtdatos             out ref_cursor,
		                             pv_error               out  varchar2) IS
	    ln_existe_socio     number:=0;
	  BEGIN            
	      select count(*)
	      into ln_existe_socio
	      from coopcrea.socios s, 
	           coopcrea.capta_cuentas_socios ccs 
	      where s.mcli_numero_id=pv_mcli_numero_id
	      and s.codigo_socio = ccs.codigo_socio
	      and ccs.codigo_producto=1
	      and ccs.codigo_estado in(1,3);     
	     
	   
	     
	      if ln_existe_socio > 0 THEN	      	
	        OPEN c_sdtdatos FOR
	              SELECT 0 COOP, s.codigo_socio,
	                     decode(s.codigo_identificacion, 'C', 'CED', 'R', 'RUC', 'P', 'PAS', 'CFI' ,'REFUGIADOS', '-1') tipo_identificacion,
	                     s.mcli_numero_id,
		                 (case when s.codigo_identificacion in ('C','P') then
		                     s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat
		                   else
		                     s.mcli_apellido_repres1
		                   END) apellidos,
	                     (case when s.codigo_identificacion in ('C','P') then
	                           s.mcli_nombres 
		                   else
		                       s.mcli_razon_social
		                   END) nombres,
      	                   s.email,
		                  
      	                   (select nc.numero celular 
		                   from coopcrea.socios_numeros_cel nc
		                   where nc.codigo_socio = s.codigo_socio 
		                   and nc.num_reg=1) celular ,
	                   
		                   (select so.mcli_telefonos telefono 
		                    from COOPCREA.socios_direcciones so
		                    where so.codigo_socio = s.codigo_socio
		                    and so.fecha_ingreso =(select max(fecha_ingreso) 
				                                   from COOPCREA.SOCIOS_DIRECCIONES 
				                                   where codigo_socio=so.codigo_socio) 
		                    and so.num_registro = (select max(num_registro) 
				                                   from COOPCREA.SOCIOS_DIRECCIONES 
				                                   where codigo_socio=so.codigo_socio)) telefono,
	                   
		                   (select so.mcli_calle_prin || ' ' || so.mcli_calle_secu || ' ' || so.mcli_numerocasa direccion 
		                    from COOPCREA.socios_direcciones so
		                    where so.codigo_socio = s.codigo_socio
		                    and so.fecha_ingreso =(select max(fecha_ingreso) 
		                                           from COOPCREA.SOCIOS_DIRECCIONES 
		                                           where codigo_socio=so.codigo_socio)
		                    and so.num_registro = (select max(num_registro) 
				                                   from COOPCREA.SOCIOS_DIRECCIONES 
				                                   where codigo_socio=so.codigo_socio))direccion,
	                        'S' socio
	            from coopcrea.socios s
	            where s.mcli_numero_id=pv_mcli_numero_id;
	
	      else
	        OPEN c_sdtdatos FOR
	         select 0 COOP, 0 codigo_socio,
	                '-1' tipo_identificacion, 
	                '' mcli_numero_id,
	                '' apellidos, 
	                '' nombres,
	                '' email,
	                '' celular,
	                '' telefono,
	                '' direccion,
	                'N' socio
	          from dual;
	      end if;
	     
	     
	     if pv_mcli_numero_id = '0190158977001' THEN	      	
	        OPEN c_sdtdatos FOR
	              SELECT 1 COOP, s.codigo_socio,
	                     decode(s.codigo_identificacion, 'C', 'CED', 'R', 'RUC', 'P', 'PAS', 'CFI' ,'REFUGIADOS', '-1') tipo_identificacion,
	                     s.mcli_numero_id,
		                 (case when s.codigo_identificacion in ('C','P') then
		                     s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat
		                   else
		                     s.mcli_apellido_repres1
		                   END) apellidos,
	                     (case when s.codigo_identificacion in ('C','P') then
	                           s.mcli_nombres 
		                   else
		                       s.mcli_razon_social
		                   END) nombres,
      	                   s.email,
		                  
      	                   (select nc.numero celular 
		                   from coopcrea.socios_numeros_cel nc
		                   where nc.codigo_socio = s.codigo_socio 
		                   and nc.num_reg=1) celular ,
	                   
		                   (select so.mcli_telefonos telefono 
		                    from COOPCREA.socios_direcciones so
		                    where so.codigo_socio = s.codigo_socio
		                    and so.fecha_ingreso =(select max(fecha_ingreso) 
				                                   from COOPCREA.SOCIOS_DIRECCIONES 
				                                   where codigo_socio=so.codigo_socio) 
		                    and so.num_registro = (select max(num_registro) 
				                                   from COOPCREA.SOCIOS_DIRECCIONES 
				                                   where codigo_socio=so.codigo_socio)) telefono,
	                  
		                   (select so.mcli_calle_prin || ' ' || so.mcli_calle_secu || ' ' || so.mcli_numerocasa direccion 
		                    from COOPCREA.socios_direcciones so
		                    where so.codigo_socio = s.codigo_socio
		                    and so.fecha_ingreso =(select max(fecha_ingreso) 
		                                           from COOPCREA.SOCIOS_DIRECCIONES 
		                                           where codigo_socio=so.codigo_socio)
		                    and so.num_registro = (select max(num_registro) 
				                                   from COOPCREA.SOCIOS_DIRECCIONES 
				                                   where codigo_socio=so.codigo_socio))direccion,
	                        'S' socio
	            from coopcrea.socios s
	            where s.mcli_numero_id='0190158977001';	
	      end if;
	     
	  EXCEPTION WHEN OTHERS THEN
	    pv_error:='Error al obtener la informacion de la consulta.' || sqlerrm;
	  END P_DATOS_CONSULTA_SOCIO;
      
      /*Procedimiento de secuencias en general*/
--===========================================================================
--Descripcion: Obtiene un secuencial para registrar en la tabla general donde estan todos los pagos
--===========================================================================     
       PROCEDURE P_SEQ_PAGO_TRANSA_RECAUDACION( C_SECUENCIA      out ref_cursor,
                                            pv_error         out  varchar2)
      IS
      BEGIN
    
        OPEN C_SECUENCIA FOR
          SELECT mdt_pagoservicios.SEQ_MDT_TRANSA_RECAUDACION.nextval SECUENCIA FROM DUAL;
      EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al generar la secuencia.' || sqlerrm;
    END P_SEQ_PAGO_TRANSA_RECAUDACION;
 --===========================================================================
 --Descripcion: Obtiene secuencial para cada entidad, este se guardar en la tabla general.
 --===========================================================================	    
    PROCEDURE P_SEQ_PAGO_POR_ENTIDADES(pn_entidad       in number,
                                       C_SEC_PAGO      out ref_cursor,
                                       pv_error         out  varchar2)
      IS
      BEGIN
       case 
	   WHEN pn_entidad='100' THEN
            OPEN C_SEC_PAGO FOR
                SELECT (select prefijo from mdt_pagoservicios.mdt_srp_entidad se where se.id_entidad = pn_entidad) || lpad(mdt_pagoservicios.seq_mdt_pago_macas.nextval,12,'0') seq_pago FROM DUAL;
	   WHEN pn_entidad='101' THEN
            OPEN C_SEC_PAGO FOR
                SELECT (select prefijo from mdt_pagoservicios.mdt_srp_entidad se where se.id_entidad = pn_entidad) || lpad(mdt_pagoservicios.seq_mdt_pago_etapa.nextval,12,'0') seq_pago FROM DUAL;
       WHEN pn_entidad='102' THEN
            OPEN C_SEC_PAGO FOR
                SELECT (select prefijo from mdt_pagoservicios.mdt_srp_entidad se where se.id_entidad = pn_entidad) || lpad(mdt_pagoservicios.seq_mdt_pago_cisnergia_loja.nextval,10,'0') seq_pago FROM DUAL;
	
	END CASE;
      EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al generar la secuencia.' || sqlerrm;
    END P_SEQ_PAGO_POR_ENTIDADES; 
  --===========================================================================
   --Descripcion: Se guarda el pago en la tabla MDT_TRANSA_RECAUDACION que es la tabla general.
 --===========================================================================     
      PROCEDURE P_GRABAR_TRANSA_RECAUDACION(pv_acccion                  in varchar2,
                                        pv_secuencia_pago           in varchar2,
                                        pv_tipo_id                  in varchar2,
                                        pv_id_contribuyente         in varchar2,
                                        pv_nombre_contribuyente     in varchar2,
                                        pv_es_socio                 in varchar2,
                                        pn_codigo_socio             in number,
                                        pn_porcentaje_iva           in number,
                                        pn_total_rubros             in number,
                                        pn_comision                 in number,
                                        pn_total_pagar              in number,
                                        pn_codigo_movimiento        in number,
                                        pn_codigo_movimiento_ot     in number,
                                        pv_autorizacion             in varchar2,
                                        pn_codigo_empresa           in number, 
                                        pn_codigo_sucursal          in number,
                                        pn_codigo_agencia           in number,
                                        pn_codigo_usuario           in number,       
                                        pv_nombre_maquina           in varchar2,
                                        pv_plataforma               in varchar2,
                                        pv_telefono                 in varchar2,
                                        pv_e_mail                   in varchar2,
                                        pv_observaciones_anula      in varchar2,
                                        pv_secuencia                in varchar2,
                                        pn_codigo_ip                in number,
                                        pn_entidad                  in number,
                                        pn_canal                    in varchar2,
                                        pn_forma_pago               in varchar2,                                        
                                        pn_codigo_movimiento_cre    in number,
                                        pn_secuencial_entidad       in varchar2,
                                        pn_id_propietario           in varchar2,
                                        pn_nombre_propietario       in varchar2,
                                        pv_error                    out varchar2)
                                   
  IS
    ln_codigo_movimiento            number; 
    lv_estado                       varchar2(1);
    ln_cierre_caja            number; 
    Ld_fechaTransaccion        date:=null;
  BEGIN
    if pv_acccion = 'GRABAR' then
      
    	BEGIN
          select estado
          into lv_estado 
          from coopcrea.CAPTA_CIERRE_RECAUDACION_IP
          where trunc(fecha_sistema_cierre) = trunc(sysdate) 
          and estado = 'C'
          and codigo_ip = pn_codigo_ip;
        exception when no_data_found then
          lv_estado:='';
        end;    
       
       BEGIN
          select CIERRE_CAJA
          into ln_cierre_caja 
          from MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD 
          where id_entidad = pn_codigo_ip;
        exception when no_data_found then
          ln_cierre_caja:='';
        end;
       
       IF ln_cierre_caja = 1 THEN 
       	if lv_estado = 'C' then
          pv_error := 'No se puede realizar la recaudacion debido a que se realizo el cierre.';
          return;
        end if;
       END IF; 
      
      if lv_estado IN ('C','G') then
        Ld_fechaTransaccion:=trunc(sysdate+1);
      else
        Ld_fechaTransaccion:= sysdate;
      end if;
      
      begin 
        insert into MDT_TRANSA_RECAUDACION 
               values (pv_secuencia_pago,--       VARCHAR2(10) not null,
                       pv_tipo_id,--              VARCHAR2(1),
                       pv_id_contribuyente,--     VARCHAR2(13),
                       pv_nombre_contribuyente,-- VARCHAR2(70),
                       pv_es_socio,--             VARCHAR2(1),
                       pn_codigo_socio,--         NUMBER(13),
                       pn_porcentaje_iva,--       NUMBER(16,2),
                       pn_total_rubros,--         NUMBER(16,2),
                       pn_comision,--             NUMBER(16,2),
                       pn_total_pagar,--          NUMBER(16,2),10
                       pn_codigo_movimiento,--    NUMBER(15) not null,
                       pn_codigo_movimiento_ot,-- NUMBER(15),                      
                       pv_autorizacion,--         VARCHAR2(50),
                       pn_codigo_empresa,--       NUMBER(4),
                       pn_codigo_sucursal,--      NUMBER(4),
                       pn_codigo_agencia,--       NUMBER(4),
                       pn_codigo_usuario,--       NUMBER(5),
                       pv_nombre_maquina,--       VARCHAR2(100),
                       pv_plataforma,--           VARCHAR2(1),
                       sysdate,-- fecha_registro       DATE,20
                       pv_telefono,--             VARCHAR2(15),
                       pv_e_mail, --               VARCHAR2(20)
                       null,--codigo_movi_reverso  NUMBER(15),
                       null,--codigo_suc_anula,--     NUMBER(4),
                       null,--codigo_usu_anula,--     NUMBER(5),
                       null,--autorizacion_anula --  VARCHAR2(50)
                       null,--pv_secuencia,--secuencia_anula      VARCHAR2(10),
                       null, --observaciones_anula 28
                       'N',
                       null,
                       pn_entidad,
                       pn_canal,
                       pn_forma_pago,
                       pn_codigo_movimiento_cre,
                       pn_secuencial_entidad,
                       pn_id_propietario,
                       pn_nombre_propietario,
                       Ld_fechaTransaccion);
      exception when others then
        pv_error:='Error al momento de guardar la informacion del pago(TRANSACCIONES)' || sqlerrm;
        return;
      end;
      
    else--REVERSO
      begin--Actualizamos los datos del reverso
        update MDT_TRANSA_RECAUDACION
        set codigo_movi_reverso = pn_codigo_movimiento,--  NUMBER(15),
            codigo_suc_anula = pn_codigo_sucursal,--     NUMBER(4),
            codigo_usu_anula = pn_codigo_usuario,--     NUMBER(5),
            secuencia_anula = pv_secuencia_pago,
            observaciones_anula = pv_observaciones_anula,
            estado = 'R',
            fecha_anula = sysdate
        where secuencia_pago = pv_secuencia;
      exception when others then
        pv_error:='Error al momento de actualizar la informacion del pago(TRANSACCIONES)' || sqlerrm;
        return;
      end;
      
      begin--recuperamos el codigo del movimiento para eliminar le registro del SRP 
        select codigo_movimiento
        into ln_codigo_movimiento 
        from MDT_TRANSA_RECAUDACION
        where secuencia_pago = pv_secuencia;
      exception when others then
        pv_error:='Error al momento de obtener el codigo para la anulacion del pago' || sqlerrm;
        return;
      end;
      
      if ln_codigo_movimiento is null then
        pv_error:='No existe el codigo de movimiento para anular el pago.';
        return;
      end if;
      
      begin
        delete from coopcrea.CAPTA_SRP_TRANSACCIONES
        where codigo_movimiento = ln_codigo_movimiento
        and codigo_ip = pn_codigo_ip;
      exception when others then
        pv_error:='Error al momento de eliminar el registro SRP' || sqlerrm;
        return;
      end;                         
    end if;--GRABAR
            
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error generar al Guardar la informacion del pago(TRANSACCIONES)' || sqlerrm;
  END P_GRABAR_TRANSA_RECAUDACION; 
 
  --===========================================================================
 --Descripcion: Se guarda el pago en la tabla MDT_RUBRO_PAGADO que es la tabla general.
 --===========================================================================
 
  PROCEDURE P_GRABAR_RUBROS_PAGADOS(pn_id_consulta            in number,
                                    pv_id_contribuyente       in varchar2,
                                    pn_num_registro           in number,
                                    pn_anio                   in varchar2,
                                    pv_referencia             in varchar2,         
                                    pv_codinstalmedidor       in varchar2,
                                    pv_codigorubro            in varchar2,
                                    pv_secuencia_pago         in varchar2,
                                    pv_valor_adeudado         in number,
                                    pv_descripcion            in varchar2,
                                    pv_descuento              in number,
                                    pv_multa                  in number,
                                    pv_iva                    in number,
                                    pv_mora                   in varchar2,
                                    pn_codigo_movimiento      in number,
                                    pn_total_rubros           in number,
                                    pn_comision               in number,
                                    pn_entidad                in number,
                                    pn_solicitud_id           in varchar2,
                                    pn_direccion              in varchar2,
                                    pn_secuencial_entidad     in varchar2,
                                    pv_error                  out varchar2)
                                   
  IS
    ln_cuen_numero_cuenta           number;
    ln_codigo_concepto_ingreso      number;
    ln_codigo_ip                    number:=pn_entidad;
    lv_nombre_rubro                 varchar2(100);
    Ld_fechaTransaccion        date:=null;
   	lv_estado                  varchar2(1);
    
  BEGIN	  
	  
	  BEGIN
        select estado
        into lv_estado 
        from coopcrea.CAPTA_CIERRE_RECAUDACION_IP
        where trunc(fecha_sistema_cierre) = trunc(sysdate)
        and estado in('C','G')
        and codigo_ip = pn_entidad;
      exception when no_data_found then
        lv_estado:='';
      end;  
        
      /*if lv_estado IN ('C','G') then
        pv_error := 'No se puede realizar la recaudacion debido a que se realizo el cierre.';
        return;
      end if;*/
      
      if lv_estado IN ('C','G') then
        Ld_fechaTransaccion:=trunc(sysdate+1);
      else
        Ld_fechaTransaccion:= sysdate;
      end if;   	  
	  
    begin
      insert into mdt_pagoservicios.MDT_RUBRO_PAGADO 
             values (pn_id_consulta,--      NUMBER not null,
                     pv_id_contribuyente,-- VARCHAR2(13),
                     pn_num_registro,--     NUMBER not null,
                     pn_anio,--             NUMBER,
                     pv_referencia,--   VARCHAR2(50),
                     pv_codinstalmedidor,--           VARCHAR2(20),
                     pv_codigorubro,--      VARCHAR2(10)
                     pv_secuencia_pago,--       VARCHAR2(10) not null,
                     pv_valor_adeudado,
                     pv_descripcion,
                     pv_descuento,
                     pv_multa,
                     pv_iva,
                     pv_mora,
                     sysdate,
                     pn_solicitud_id,
                     pn_direccion,
                     pn_secuencial_entidad
                     );
     exception when others then
       pv_error:='Erro al momento de guardar el detalle del pago: ' || sqlerrm;
       return;
     end;
     
    --Obtenemos los datos de las cuentas de la institucion
      begin        
        select cta.cuen_numero_cuenta 
        into ln_cuen_numero_cuenta
        from mdt_pagoservicios.mdt_srp_entidad ent
        inner join mdt_pagoservicios.mdt_srp_cuentas cta
        on ent.id_entidad=cta.id_entidad
        where ent.id_entidad=ln_codigo_ip;

      exception when others then
        pv_error:='Error al obtener las cuentas de la institucion ' || sqlerrm;
        return;
      end;
      
      if ln_cuen_numero_cuenta is null then
        pv_error:='No existe la configuracion de cuentas de la institucion. Informar a sistema.';
        return;
      end if;

                   
     begin
        select codigo_concepto, descripcion
        into ln_codigo_concepto_ingreso, lv_nombre_rubro
        from mdt_pagoservicios.MDT_SRP_RUBROS 
      where codigo_concepto  = pv_codigorubro;
      exception when others then
        pv_error:='Error al obtener el concepto del rubro ' || sqlerrm || ' RUBROS';
        return;
      end; 
      
      if ln_codigo_concepto_ingreso is null then
        pv_error:='No existe la configuracion del rubro ' || pv_codigorubro;
        return;
      end if;
      --Guardamos las transacciones para enviar el SPR 
      begin
        insert into COOPCREA.CAPTA_SRP_TRANSACCIONES
        values(1,--                NUMBER,
               ln_codigo_ip,--pn_codigo_ip,--codigo_ip                     NUMBER,
               ln_cuen_numero_cuenta,--cta_ip                        NUMBER,
               ln_codigo_concepto_ingreso,--pv_rubro, --codigo_concepto_ingreso       NUMBER,
               pv_id_contribuyente,--referencia_numero_recaudacion VARCHAR2(30),
               lv_nombre_rubro,--referencia_texto_recaudacion  VARCHAR2(100),
               Ld_fechaTransaccion, 		--sysdate,--fecha                         DATE,
               pn_codigo_movimiento,--codigo_movimiento             NUMBER,
               pn_total_rubros,--valor_recaudacion             NUMBER(16,2),
               pn_comision --valor_comision                NUMBER(16,2)
               );
      exception when others then
        pv_error:='Error al momento de guardar la informacion del pago(SRP TRANSACCIONES)' || sqlerrm;
        return;
      end;                 
                    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de guardar la informacion de rubros' || sqlerrm;
  END P_GRABAR_RUBROS_PAGADOS;
	 
--===========================================================================
 --Descripcion:Obtiene informacion sobre el pago realizado
--=========================================================================== 

PROCEDURE P_INFO_PAGO_SECUENCIA(pv_secuencia_pago  in varchar2,
							C_DATOS_PAGO       out ref_cursor,
                            pv_error      	  out  varchar2)
  IS
  BEGIN
      OPEN C_DATOS_PAGO FOR
     SELECT * 
     FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr 
    WHERE SECUENCIA_PAGO = pv_secuencia_pago;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm;
  END P_INFO_PAGO_SECUENCIA; 
 
 --=============================================================================
 --Descripcion: Obtiene el valor del iva para hacer los calculos de comisiones
 --=============================================================================

PROCEDURE P_DATOS_IVA(PV_ERROR           OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                         C_CONSULTA         OUT ref_cursor)
    IS
    BEGIN
          OPEN C_CONSULTA FOR
             SELECT descrip_cod_secun, valor 
             FROM COOPCREA.FACT_PARAM_GENERALES 
             WHERE CODIGO_PARAMETRO=1 
             order by VALOR_DEFECTO desc;
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;
    END P_DATOS_IVA;

 --=============================================================================
 --Descripcion: Consulta los pagos que se encuentran registrafos por codigo de usuario y codigo de entidad
 --=============================================================================
 
  PROCEDURE P_CONSULTA_PAGOS_REGISTRADOS(pn_codigo_empresa    in number,
                                         pn_codigo_usuario    in number,
                                         pn_codigo_ip         in number,                                           
                                         C_TRANSACCIONES      out ref_cursor,
                                         C_TOTAL              out ref_cursor,
                                         pv_error             out  varchar2) 
  IS
    ln_total_usuario     number(16,2):=0;
    ln_total_recaudacion number(16,2):=0;
  BEGIN

      OPEN C_TRANSACCIONES FOR
        select * from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION
        where trunc(fecha_registro) = trunc(sysdate)
        and codigo_usuario=pn_codigo_usuario
        and codigo_empresa = pn_codigo_empresa
        and estado = 'N'
        AND ID_ENTIDAD = pn_codigo_ip
        order by  fecha_registro;  
   
      select nvl(sum(total_pagar),0)
      into  ln_total_usuario
      from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION
      where codigo_usuario=pn_codigo_usuario
      and trunc(fecha_registro) = trunc(sysdate)
      and estado = 'N'
      and codigo_empresa = pn_codigo_empresa;      
      
      select sum(valor_recaudacion) valor_recaudacion
      into ln_total_recaudacion 
      from COOPCREA.capta_srp_transacciones
      where codigo_ip = pn_codigo_ip
      and trunc(fecha) = trunc(sysdate);
      
      OPEN C_TOTAL FOR
        select ln_total_usuario total_usuario, ln_total_recaudacion total_recuadacion
        from dual; 
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de obtener las transacciones.' || sqlerrm;
  END P_CONSULTA_PAGOS_REGISTRADOS;

 --=============================================================================
 -- Descripcion: Obtiene datos importantes para hacer la impresion del comprobante
 --=============================================================================
 
  PROCEDURE P_CONSULTA_PAGOS_IMPRESION(pv_secuencia_pago    in varchar2,
                                       C_CABECERA           out ref_cursor,
                                       C_DETALLE            out ref_cursor,
                                       pv_error             out  varchar2)
  IS
  BEGIN

      OPEN C_CABECERA FOR
        select tr.id_contribuyente, tr.nombre_contribuyente,tr.autorizacion, tr.es_socio,tr.codigo_socio,
               tr.porcentaje_iva,tr.telefono,tr.e_mail,
               tr.total_rubros, tr.comision, tr.total_pagar, tr.fecha_registro,
               tr.codigo_usuario, usu_apellidos || ' ' || usu_nombres nombre_usuario,
               da.cedula_realiza_transa,da.nombre_realiza_transa 
        from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION tr, 
             COOPCREA.sifv_usuarios_sistema us,
             COOPCREA.CAPTA_TRANSA_DATOS_ADIC da 
        where tr.secuencia_pago = pv_secuencia_pago
        and tr.codigo_usuario = us.codigo_usuario
        and tr.codigo_movimiento = da.codigo_movimiento;
   
      
      OPEN C_DETALLE FOR
        select rp.*
        from MDT_PAGOSERVICIOS.MDT_RUBRO_PAGADO rp
        where rp.secuencia_pago=pv_secuencia_pago
        order by rp.num_registro; 
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener los datos de la impresi&oacute;n' || sqlerrm;
  END P_CONSULTA_PAGOS_IMPRESION;
 
 --=============================================================================
 --Descripcion: Obtiene secuencias dependiendo de cada entidad que se realice el pago
 --=============================================================================
 
 PROCEDURE P_SECUENCIA(pv_entidad		IN varchar2,
   								C_SECUENCIA      out ref_cursor,
                                pv_error         out  varchar2)
  IS
  BEGIN
 	if pv_entidad = 'GADMACAS' then
	    OPEN C_SECUENCIA FOR
	      SELECT MDT_PAGOSERVICIOS.SEQ_MDT_PAGO_MACAS_RUBROS.NEXTVAL SECUENCIA FROM DUAL;	  	
	--  ELSE
	--  if pv_entidad = 'GADMACAS' then
	  --  OPEN C_SECUENCIA FOR
	  --    SELECT SEQ_MCUE_CONSULTA.NEXTVAL SECUENCIA FROM DUAL;
	  --	EXCEPTION WHEN OTHERS THEN
	  --  pv_error:='Error al generar la secuencia.' || sqlerrm;
	  --	END P_SEQ_INFO_CONSULTA;
	--  END IF;
	END IF;
	EXCEPTION WHEN OTHERS THEN
	    pv_error:='Error al generar la secuencia.' || sqlerrm;	  	
  END P_SECUENCIA;
 
--===========================================================================
 --Descripcion: Obtiene datos para la impresion de comprobantes
--=========================================================================== 
   
    PROCEDURE P_DATOS_IMPRESION(pn_codigo_empresa       in number,
                                pn_secuencia_pago       in number,
                                c_datos                 out ref_cursor,
                                c_datos_empresa         out ref_cursor)
    IS
    BEGIN
        OPEN c_datos FOR
            SELECT
                re.*,
                e.nombre_entidad as entidad_pago,
                rp.referencia,
                rp.descripcion as referencia_descripcion
            FROM
                     mdt_pagoservicios.mdt_transa_recaudacion re
                INNER JOIN mdt_pagoservicios.mdt_srp_entidad  e ON e.id_entidad = re.id_entidad
                INNER JOIN mdt_pagoservicios.mdt_rubro_pagado rp ON rp.secuencia_pago = re.secuencia_pago
            WHERE
                re.secuencia_pago = pn_secuencia_pago;
          
        OPEN c_datos_empresa for
          select * from coopcrea.sifv_empresas WHERE codigo_empresa = pn_codigo_empresa;  
          
    END P_DATOS_IMPRESION;

  --===========================================================================
    --Descripcion: Obtiene lista de productos por los que se puede hacer el pago
  --===========================================================================
   
    PROCEDURE P_LISTA_PRODUCTOS_ENTIDAD(pn_codigo_entidad       in number,
                                        pv_error                out varchar2,
                                        c_datos                 out ref_cursor)
    IS
    BEGIN
        OPEN c_datos FOR
            SELECT
                tpe.*,
                entidad.nombre_entidad AS nombre_entidad
            FROM
                     mdt_pagoservicios.mdt_productos_entidad tpe
                INNER JOIN mdt_pagoservicios.mdt_srp_entidad entidad ON entidad.id_entidad = tpe.id_entidad
            WHERE
                    tpe.id_entidad = pn_codigo_entidad
                AND tpe.estado_producto = 'A'; 
        EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al obtener los productos de la entidad.' || sqlerrm;
          
    END P_LISTA_PRODUCTOS_ENTIDAD;

  --===========================================================================
   --Descripcion: Consulta los favoritos guardos por los socios
  --===========================================================================
  PROCEDURE P_CONSULTA_FAVORITOS_PAGOS(PN_CODIGO_SOCIO      IN NUMBER,
                                      PV_CODIGO_PRODUCTO    IN VARCHAR,
                                      C_FAVORITOS           OUT ref_cursor)
  IS
  BEGIN
  
    OPEN C_FAVORITOS FOR
        SELECT
        *
        FROM
            mdt_pagoservicios.mdt_pagos_favoritos_socios
        WHERE
                id_producto = pv_codigo_producto
            AND codigo_socio = pn_codigo_socio
            AND fhasta = to_date('31/12/2999','dd/mm/yyyy')
            AND codigo_empresa = 1
        ORDER BY
            descripcion;
  END P_CONSULTA_FAVORITOS_PAGOS;  
  
  --===========================================================================
 --Descripcion: Mantenimiento de los favoritos guardados por los socios
  --===========================================================================
  PROCEDURE P_MANT_FAVORITOS_PAGOS(PN_CODIGO_FAV_SOCIO    IN NUMBER,
                                   PN_CODIGO_SOCIO        IN NUMBER,
                                   PV_CODIGO_PRODUCTO     IN VARCHAR,
                                   PV_NUM_REFERENCIA      IN VARCHAR2,
                                   PV_DESCRIPCION         IN VARCHAR2,
                                   PV_OPCION              IN VARCHAR2,
                                   PV_ERROR               out varchar2)
  IS
  BEGIN
    PV_ERROR:= '';  

    if PV_OPCION = 'E' then --Caducar
      begin
        UPDATE mdt_pagoservicios.mdt_pagos_favoritos_socios
        SET
            fhasta = systimestamp
        WHERE
            codigo_favorito_socio = PN_CODIGO_FAV_SOCIO
        AND codigo_socio = PN_CODIGO_SOCIO
        AND ID_PRODUCTO = PV_CODIGO_PRODUCTO
        AND FHASTA = TO_DATE('31/12/2999', 'DD/MM/YYYY');
      exception when others then
        PV_ERROR:='Error al caducar los favoritos ' || SQLERRM;
        return;
      end;   
    end if; 

    if PV_OPCION = 'I' then --Insertar
      begin
        INSERT INTO mdt_pagoservicios.mdt_pagos_favoritos_socios (
            codigo_favorito_socio,
            codigo_socio,
            codigo_empresa,
            fdesde,
            id_producto,
            numero_referencia,
            descripcion,
            fhasta
        ) VALUES (
            mdt_pagoservicios.seq_mdt_pagos_favoritos_socios.nextval,
            pn_codigo_socio,
            1,
            systimestamp, 
            pv_codigo_producto,
            pv_num_referencia,
            pv_descripcion,
            TO_DATE('31/12/2999', 'DD/MM/YYYY')
        );
      exception when others then
        PV_ERROR:='Error al tratar de guardar favoritos ' || SQLERRM;
        return;
      end;   
    end if;

    if PV_OPCION = 'U' then --Caducar
      begin
        UPDATE mdt_pagoservicios.mdt_pagos_favoritos_socios
        SET
            numero_referencia = PV_NUM_REFERENCIA,
            descripcion = PV_DESCRIPCION
        WHERE
            codigo_favorito_socio = PN_CODIGO_FAV_SOCIO
        AND codigo_socio = PN_CODIGO_SOCIO
        AND ID_PRODUCTO = PV_CODIGO_PRODUCTO
        AND FHASTA = TO_DATE('31/12/2999', 'DD/MM/YYYY');
      exception when others then
        PV_ERROR:='Error al actualizar los favoritos ' || SQLERRM;
        return;
      end;  
    END IF;

    
  END P_MANT_FAVORITOS_PAGOS; 
 
    --===========================================================================
 --Descripcion: Lista codigos del mediator para realizar pago consulta o conciliaciones
  --=========================================================================== 
  
  PROCEDURE P_LISTAS_CODIGOS_MEDIATOR(pn_codigo_entidad       in number,
                                        pv_error                out varchar2,
                                        c_datos                 out ref_cursor)
    IS
    BEGIN
        OPEN c_datos FOR
            SELECT
                *
            FROM
                mdt_pagoservicios.MDT_CODIGOS_MEDIATOR mcm
            WHERE
                    mcm.id_entidad = pn_codigo_entidad;
        EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al obtener los codigos de la entidad.' || sqlerrm;
          
    END P_LISTAS_CODIGOS_MEDIATOR;
    
    --=============================================================================
   --Descripcion: Lista los tipos de identificacion para el contribuyente
 --=============================================================================

  PROCEDURE P_TIPO_BUSQUEDA(C_DATOS      out ref_cursor,
                            pv_error     out  varchar2)
  IS
  BEGIN

    OPEN C_DATOS FOR
      select codigo, descripcion 
      from MDT_PAGOSERVICIOS.MDT_TIPO_BUSQUEDAS mtb
      where estado=1
      ORDER BY ORDEN;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error de obtener el tipo de busqueda.' || sqlerrm;
  END P_TIPO_BUSQUEDA;
  
 --===========================================================================
 --Descripcion: Caja Externa para cisnergia y hacer el pago
 --===========================================================================

	PROCEDURE P_INFO_CISNERGIA_OFICINA_CAJA_EXTERNA(pn_codigo_ip  		in number,    
											    	C_DATOS      out ref_cursor,
												    pv_error      		out  varchar2)    
	IS
	BEGIN
		OPEN C_DATOS FOR
	    select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso as cajaExterna,
        codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria as oficinaExterna,        
        oficina_interna||''||codigo_archivo as grupoExterna 
		from mdt_pagoservicios.mdt_conciliacion_recaudacion
		where id_entidad=pn_codigo_ip;
  	EXCEPTION WHEN OTHERS THEN
    pv_error:='Error de obtener el tipo de busqueda.' || sqlerrm;
	END P_INFO_CISNERGIA_OFICINA_CAJA_EXTERNA;

--===========================================================================
--Descripcion: Entidades que van por la normativa de que no sea mayor a $76
--===========================================================================    
 
PROCEDURE P_INFO_ENTIDADES_NORMATIVA( C_DATOS_NOR       out ref_cursor,
                                			pv_error      out  varchar2)
  IS 
  BEGIN
      OPEN C_DATOS_NOR FOR
      SELECT * FROM MDT_PAGOSERVICIOS.MDT_SRP_RUBROS msr WHERE RESOLUCION_JPRM = 1;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener rubros de normativa.' || sqlerrm;
  END P_INFO_ENTIDADES_NORMATIVA;
 
 --=============================================================================
 --Descripcion: Hacer el cambio de fecha cuando se haga el cierre de caja de alguna entidad
 --=============================================================================  
 
   PROCEDURE P_CAMBIO_FECHA_PAGO_CONTABLE(	pn_codigo_ip  		in number,
                                            pn_fecha            in varchar2,
                                            pv_fechaSistema      out varchar2,
											pv_error      		out  varchar2)
    IS
        ln_verifica_cierre      number:=0;
        ln_reg_fecha_laboral    varchar2(30):=null;
        ln_existe_feriado       number:=0;
        ln_contador             number:=0;
        ln_cont_fec_siguiente   number:=0; 
        ln_verifica_cierre_auditoria number:=0; 
    BEGIN
        select count(*)
        into ln_verifica_cierre 
        from COOPCREA.CAPTA_CIERRE_RECAUDACION_IP
        where trunc(fecha_sistema_cierre) = trunc(sysdate)--Fecha de cierre de un dia anterior.  
        and estado = 'C'
        and codigo_ip = pn_codigo_ip;
          
        if ln_verifica_cierre = 1 then
            --      Consulta el dia siguiente, dentro de las tabla de fines de semana y feriados  -----------------------------
            begin
                select count(*)
                into ln_cont_fec_siguiente
                from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
                where fecha =  to_date(pn_fecha,'dd-MM-yyyy')+1 or fecha_laboral = to_date(pn_fecha,'dd-MM-yyyy')+1                 
                and rownum <=1;
            exception when others then
            pv_error:='Error al momento obtener fecha de especial' || sqlerrm;
            return;
          end;    
          ------------------------------------------------------------------------------------------------------------------
          if ln_cont_fec_siguiente=0 then
            pv_fechaSistema := to_char(to_date(pn_fecha,'dd-MM-yyyy')+1,'yyyy-MM-dd');--No existe cierre en el mismo día.
            return;
            
            else if ln_cont_fec_siguiente=1 then
                select count(*), to_char(fecha_laboral,'yyyy-MM-dd') 
                into ln_contador, ln_reg_fecha_laboral
                from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
                where fecha =  to_date(pn_fecha,'dd-MM-yyyy')+1 or fecha_laboral = to_date(pn_fecha,'dd-MM-yyyy')+1 and rownum <=1                
                group by fecha_laboral;
                
                pv_fechaSistema := ln_reg_fecha_laboral;
            return;
            end if;
            
          end if;
       
        else --No hay cierre y es antes de la hora de cierre.
           
                select count(*)
                into ln_verifica_cierre_auditoria 
                from COOPCREA.AUDITORIA_SISTEMA_FINANCIERO
                where nombre_forma = 'P_GENERA_CIERRE_CISNERGIA_LOJA' 
                AND trunc(FECHA) = to_date(pn_fecha,'dd-MM-yyyy');
               
            	if ln_verifica_cierre_auditoria >=1 then --Cuando existe registros de error al realiza el cierre de caja               
                    begin
                        select count(*)
                        into ln_cont_fec_siguiente
                        from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
                        where fecha =  to_date(pn_fecha,'dd-MM-yyyy')+1 or fecha_laboral = to_date(pn_fecha,'dd-MM-yyyy')+1 and rownum <=1;
                    exception when others then
                    pv_error:='Error al momento obtener fecha de especial' || sqlerrm;
                    return;
                  end;
                  
                  if ln_cont_fec_siguiente=0 then
                    pv_fechaSistema := to_char(to_date(pn_fecha,'dd-MM-yyyy')+1,'yyyy-MM-dd');--No existe cierre en el mismo día.
                    return;
                    
                    else if ln_cont_fec_siguiente=1 then
                        select count(*), to_char(fecha_laboral,'yyyy-MM-dd') 
                        into ln_contador, ln_reg_fecha_laboral
                        from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
                        where fecha =  to_date(pn_fecha,'dd-MM-yyyy')+1 or fecha_laboral = to_date(pn_fecha,'dd-MM-yyyy')+1 and rownum <=1                
                        group by fecha_laboral;
                        pv_fechaSistema := ln_reg_fecha_laboral;
                        return;
                    end if;                    
                  end if;
                                    
                end if;    
                if ln_verifica_cierre_auditoria =0 then
                    pv_fechaSistema := to_char(to_date(pn_fecha,'dd-MM-yyyy'),'yyyy-MM-dd');--No existe cierre en el mismo día.
                    return;
                end if;
        
        end if;
                
    EXCEPTION WHEN OTHERS THEN
    pv_error:='Error de obtener el tipo de busqueda.' || sqlerrm;    
    END P_CAMBIO_FECHA_PAGO_CONTABLE;---
    
    
 --=============================================================================
 --Descripcion: Obtiene informacion de las entidades por codigo de entidad
 --=============================================================================
    PROCEDURE P_INFO_ENTIDADES_ID(pn_codigo_entidad  	IN varchar2,
    							C_DATOS_ENT       out ref_cursor,
                                pv_error      out  varchar2)
  IS
  BEGIN
      OPEN C_DATOS_ENT FOR
      SELECT *
        FROM MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD 
      WHERE ID_ENTIDAD  = pn_codigo_entidad;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm;
  END P_INFO_ENTIDADES_ID;
 
  --=============================================================================
 --Descripcion: Obtiene informacion de las entidades que se vayan hacer reversos
 --=============================================================================
 
   PROCEDURE P_INFO_ENTIDADES(  C_DATOS_ENT       out ref_cursor,
                                pv_error      out  varchar2)
  IS
  BEGIN
      OPEN C_DATOS_ENT FOR
      SELECT *
        FROM MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD 
      WHERE REVERSO = 1;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm;
  END P_INFO_ENTIDADES;
 
										 
--===========================================================================
--Descripcion: Lista para conciliaciones 
--===========================================================================
    
   PROCEDURE P_LISTA_TRANSA_USUARIOS(pv_codigo_rol         in varchar2,
                                      pn_codigo_usuario     in number,
                                      pn_codigo_empresa     in number,                      
                                      pn_codigo_sucursal    in number,
                                      pn_codigo_entidad    in NUMBER,
                                      pv_tipo_busqueda      in varchar2,                      
                                      C_TRANSACCIONES       OUT ref_cursor,
                                      PV_ERROR              OUT VARCHAR2)
    IS
    BEGIN
      if pv_codigo_rol = 'ASIS_OPE' then--Asistente Operativo puede visualizar todas las transaciones realizadas
        if pv_tipo_busqueda = 'T' then --TODOS
          OPEN C_TRANSACCIONES FOR
            select tr.secuencia_pago,tr.tipo_id, tr.id_contribuyente,tr.nombre_contribuyente,
                   decode(tr.es_socio, 'S','SI', 'N','NO') es_socio,  tr.codigo_socio,
                   tr.total_rubros, tr.comision, tr.total_pagar, tr.autorizacion,
                   tr.codigo_sucursal, su.descripcion,
                   tr.codigo_agencia,
                   tr.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombre_usuario,
                   tr.codigo_movimiento_ot,
                   tr.codigo_agencia,
                   sa.descripcion descripcin_agencia
             from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION tr,
                 COOPCREA.sifv_sucursales su,
                 COOPCREA.sifv_usuarios_sistema us,
                 COOPCREA.SIFV_AGENCIAS SA
             where tr.codigo_sucursal = su.codigo_sucursal
             and tr.codigo_usuario = us.codigo_usuario
             and tr.estado in ('N','G')
             and tr.codigo_empresa = pn_codigo_empresa
             and sa.codigo_sucursal = su.codigo_sucursal
             and trunc(tr.fecha_registro) = trunc(sysdate)
             and tr.codigo_sucursal = su.codigo_sucursal
             AND tr.ID_ENTIDAD = pn_codigo_entidad
             AND tr.CANAL = '1'
             order by tr.fecha_registro;
         end if;
         
         if pv_tipo_busqueda = 'S' then-- Por sucursal
           OPEN C_TRANSACCIONES FOR
             select tr.secuencia_pago,tr.tipo_id, tr.id_contribuyente,tr.nombre_contribuyente,
                   decode(tr.es_socio, 'S','SI', 'N','NO') es_socio,  tr.codigo_socio,
                   tr.total_rubros, tr.comision, tr.total_pagar, tr.autorizacion,
                   tr.codigo_sucursal, su.descripcion,
                   tr.codigo_agencia,
                   tr.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombre_usuario,
                   tr.codigo_movimiento_ot,
                   tr.codigo_agencia,
                   sa.descripcion descripcin_agencia
             from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION tr,
                 COOPCREA.sifv_sucursales su,
                 COOPCREA.sifv_usuarios_sistema us,
                 COOPCREA.SIFV_AGENCIAS SA
             where tr.codigo_sucursal = su.codigo_sucursal
             and tr.codigo_usuario = us.codigo_usuario
             and tr.estado in ('N','G')
             and tr.codigo_usuario = pn_codigo_usuario
             and tr.codigo_empresa = pn_codigo_empresa
             and sa.codigo_sucursal = su.codigo_sucursal
             AND tr.ID_ENTIDAD = pn_codigo_entidad
             AND tr.CANAL = '1'
             and trunc(tr.fecha_registro) = trunc(sysdate)
             and tr.codigo_sucursal in (select codigo_ventanilla codigo_sucursal 
                                        from COOPCREA.sifv_ventanillas_sucursales
                                        where codigo_sucursal = pn_codigo_sucursal
                                        union 
                                        select pn_codigo_sucursal codigo_sucursal from dual)
             order by tr.fecha_registro;         
         end if;
         
         if pv_tipo_busqueda = 'U' then--Por usuario y sucursal
           OPEN C_TRANSACCIONES FOR
             select tr.secuencia_pago,tr.tipo_id, tr.id_contribuyente,tr.nombre_contribuyente,
                   decode(tr.es_socio, 'S','SI', 'N','NO') es_socio,  tr.codigo_socio,
                   tr.total_rubros, tr.comision, tr.total_pagar, tr.autorizacion,
                   tr.codigo_sucursal, su.descripcion,
                   tr.codigo_agencia,
                   tr.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombre_usuario,
                   tr.codigo_movimiento_ot,
                   tr.codigo_agencia,
                   sa.descripcion descripcin_agencia
             from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION tr,
                 COOPCREA.sifv_sucursales su,
                 COOPCREA.sifv_usuarios_sistema us,
                 COOPCREA.SIFV_AGENCIAS SA
             where tr.codigo_sucursal = su.codigo_sucursal
             and tr.codigo_usuario = us.codigo_usuario
             and tr.estado in ('N','G')
             and tr.codigo_usuario = pn_codigo_usuario
             and tr.codigo_empresa = pn_codigo_empresa
             and trunc(tr.fecha_registro) = trunc(sysdate)
             and tr.codigo_usuario = pn_codigo_usuario
             and sa.codigo_sucursal = su.codigo_sucursal
             AND tr.ID_ENTIDAD = pn_codigo_entidad
             AND tr.CANAL = '1'
             and tr.codigo_sucursal in (select codigo_ventanilla codigo_sucursal 
                                        from COOPCREA.sifv_ventanillas_sucursales
                                        where codigo_sucursal = pn_codigo_sucursal
                                        union 
                                        select pn_codigo_sucursal codigo_sucursal from dual)
             order by tr.fecha_registro;       
         end if;
      else
        OPEN C_TRANSACCIONES FOR
         select tr.secuencia_pago,tr.tipo_id, tr.id_contribuyente,tr.nombre_contribuyente,
               decode(tr.es_socio, 'S','SI', 'N','NO') es_socio,  tr.codigo_socio,
               tr.total_rubros, tr.comision, tr.total_pagar, tr.autorizacion,
               tr.codigo_sucursal, su.descripcion,
               tr.codigo_agencia,
               tr.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres nombre_usuario,
               tr.codigo_movimiento_ot,
               tr.codigo_agencia,
               sa.descripcion descripcin_agencia
         from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION tr,
             COOPCREA.sifv_sucursales su,
             COOPCREA.sifv_usuarios_sistema us,
             COOPCREA.SIFV_AGENCIAS SA
         where tr.codigo_sucursal = su.codigo_sucursal
         and tr.codigo_usuario = us.codigo_usuario
         and tr.estado in ('N','G')
         and tr.codigo_usuario = pn_codigo_usuario
         and tr.codigo_empresa = pn_codigo_empresa
         and sa.codigo_sucursal = su.codigo_sucursal
         AND tr.ID_ENTIDAD = pn_codigo_entidad
         AND tr.CANAL = '1'
         and trunc(tr.fecha_registro) = trunc(sysdate)
         and tr.codigo_sucursal in (select codigo_ventanilla codigo_sucursal 
                                    from COOPCREA.sifv_ventanillas_sucursales
                                    where codigo_sucursal = pn_codigo_sucursal
                                    union 
                                    select pn_codigo_sucursal codigo_sucursal from dual)
         order by tr.fecha_registro;
      end if; 
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;
    END P_LISTA_TRANSA_USUARIOS;
     
--=============================================================================
 --Descripcion: Lista usuarios que tienen permisos de asistente operativos.
 --=============================================================================
 
    PROCEDURE P_USUARIOS_AGENCIA(pn_codigo_agencia     in number,
                                 pn_codigo_sucursal    in number,    
                                 pn_codigo_empresa     in number,
                                 pv_codigo_rol         in varchar2,
                                 C_USUARIOS            OUT ref_cursor,
                                 PV_ERROR             OUT VARCHAR2)
    IS
    BEGIN      
      if pv_codigo_rol = 'ASIS_OPE' then
        OPEN C_USUARIOS FOR
          select codigo_usuario,nombres  from (select us.codigo_usuario, us.usu_nombres || ' ' || us.usu_apellidos  nombres 
          from COOPCREA.sifv_usuarios_sistema us,
               COOPCREA.CA_USUARIOS_ROLES ur
          where NVL(us.TIPO_USUARIO,'F')= 'F'
          and us.estado='A'
          and us.codigo_usuario = ur.codigo_usuario
          and ur.codigo_rol in ('SUP_OPERA','CAJ_FIN')
          order by ltrim(rtrim(us.usu_nombres))||' '||ltrim(rtrim(us.usu_apellidos))) tab
          group by codigo_usuario, nombres;
          /*select codigo_usuario, usu_nombres || ' ' || usu_apellidos  nombres 
          from sifv_usuarios_sistema
          where NVL(TIPO_USUARIO,'F')= 'F'
          and estado='A'
          order by ltrim(rtrim(usu_nombres))||' '||ltrim(rtrim(usu_apellidos));*/
      else
       OPEN C_USUARIOS FOR
          select distinct codigo_usuario, nombres from (
          SELECT CA_USUARIOS_SISTEMA.codigo_usuario codigo_usuario,ltrim(rtrim(usu_nombres))||' '||ltrim(rtrim(usu_apellidos)) As nombres
          FROM COOPCREA.CA_USUARIOS_SISTEMA,
               COOPCREA.CA_USUARIOS_DEL_SISTEMA,
               COOPCREA.CA_USUARIOS_ROLES,
               COOPCREA.CA_ROLES_DE_USUARIO
          WHERE CA_USUARIOS_ROLES.CODIGO_AGENCIA =pn_codigo_agencia
          AND CA_USUARIOS_ROLES.CODIGO_SUCURSAL in(select codigo_ventanilla codigo_sucursal 
                                                    from COOPCREA.sifv_ventanillas_sucursales
                                                    where codigo_sucursal = pn_codigo_sucursal
                                                    union 
                                                    select pn_codigo_sucursal codigo_sucursal from dual)
          AND CA_USUARIOS_ROLES.CODIGO_EMPRESA = pn_codigo_empresa
          AND CA_USUARIOS_DEL_SISTEMA.CODIGO_USUARIO = CA_USUARIOS_SISTEMA.CODIGO_USUARIO_BD
          AND CA_USUARIOS_SISTEMA.CODIGO_USUARIO = CA_USUARIOS_ROLES.CODIGO_USUARIO
          AND CA_USUARIOS_ROLES.CODIGO_ROL = CA_ROLES_DE_USUARIO.CODIGO_ROL
          AND CA_USUARIOS_ROLES.CODIGO_EMPRESA = CA_ROLES_DE_USUARIO.CODIGO_EMPRESA
          AND CA_ROLES_DE_USUARIO.CODIGO_MODULO in (1,2)
          AND CA_USUARIOS_SISTEMA.CODIGO_EMPRESA=1
          AND NVL(TIPO_USUARIO,'F')= 'F'
          and estado='A'
          and CA_USUARIOS_ROLES.CODIGO_ROL in ('SUP_OPERA','CAJ_FIN')
          order by ltrim(rtrim(usu_nombres))||' '||ltrim(rtrim(usu_apellidos)));
      end if;

    EXCEPTION WHEN OTHERS THEN
        Pv_Error:='Error al obtener los usuarios: ' || sqlerrm;
    END P_USUARIOS_AGENCIA;    

  --===========================================================================
  --=========================================================================== 

        
END PK_MDT_SERVICIOS;