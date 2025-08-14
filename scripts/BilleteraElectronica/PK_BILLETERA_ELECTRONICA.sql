  --======================================================================================
  -- En la declaracion del paquete PK_BILLETERA_ELECTRONICA reemplazar los siguientes procedimientos
  --======================================================================================
  
  --==============================================================
  --==============================================================

  PROCEDURE P_GUARDA_INS_BILLETERA(pv_solicitud                IN VARCHAR2, --GRABAR, ELIMINAR, CONSULTAR
                                  pn_codigo_usuario            IN NUMBER,
                                  pn_codigo_institucion       IN  OUT NUMBER,
                                  pv_nombre_institucion       IN VARCHAR2,
                                  pv_clave_institucion        IN VARCHAR2,
                                  pv_estado                   IN VARCHAR2,
                                  pd_fecha_vigincia_incial    IN DATE,
                                  pb_fecha_vigencia_final     IN DATE,
                                  pv_resonsable_insituticion  IN VARCHAR2,
                                  pv_cedula_ruc_responsable   IN VARCHAR2,
                                  pv_observaciones            IN VARCHAR2,
                                  pn_cuen_numero_cuenta       IN NUMBER,
                                  pn_codigo_producto          IN NUMBER,
                                  pn_codigo_socio             IN NUMBER,
                                  pv_nombre_establecimiento   IN VARCHAR2,
                                  /*Parametros Adicionales */
                                  pv_direccion_inst			  IN varchar2,
                                  pv_correo_inst			  IN varchar2,
                                  pv_nro_comercio			  IN varchar2,
                                  pv_telf_inst				  IN varchar2,
                                  pv_id_categoria			  IN varchar2,
                                  pv_beneficios_inst 		  IN varchar2,
                                  pv_id_provincia			  IN varchar2,
                                  pv_id_ciudad				  IN varchar2,
                                  pv_link_url				  IN varchar2,
                                  pv_redes					  IN varchar2,
                                  
                                  pv_tipo_sucursal 			  IN varchar2 DEFAULT 'P',
                                  
                                  pv_mensaje                  OUT VARCHAR,
                                  pv_error                    OUT VARCHAR2);
  
  
  --==============================================================================
  --==============================================================================
  PROCEDURE P_GUARDA_SUC_BILLETERA(pn_codigo_institucion   	  IN VARCHAR2,
 								  pv_tipo_sucursal 	    	  IN varchar2 DEFAULT 'P',
 								  pv_codigo_sucursal          IN varchar2 DEFAULT '-1',
 								  pv_estado                   IN VARCHAR2,
 								  pv_nombre_institucion 	  IN VARCHAR2,
								  pv_direccion_inst	    	  IN varchar2,
								  pv_correo_inst    		  IN varchar2,
								  pv_telf_inst				  IN varchar2,
								  pv_resonsable_institucion   IN VARCHAR2,
								  pd_fecha_vigencia_incial    IN DATE,
                                  pb_fecha_vigencia_final     IN DATE,
                                  pv_cbs_numero               IN varchar2,
                                  pv_codigo_sucursal_out      OUT varchar2,
								  pv_error                    OUT VARCHAR2);   
								  
								  
  --==============================================================
  --==============================================================
  PROCEDURE P_SAVE_QR(Pn_CodigoInstitucion    in number,
  					  pn_cbs_codigo           IN NUMBER,
                      Pv_codigoqr64           in clob,
                      Pv_Error                out varchar2);
                     
                     
  --==============================================================
  --==============================================================                   
  PROCEDURE P_GET_CATEGORIA_SERVICIOS(C_CAT OUT ref_cursor);  
 
 
  --======================================================================
  --====================================================================== 
  PROCEDURE P_BUSCA_SUC_BILLETERA(pv_codigo_inst   IN varchar2,
                                  Pv_Error         OUT VARCHAR2,
                                  C_CURSOR         OUT ref_cursor);
  
 --========================================================================== 
 --===========================================================================
  PROCEDURE P_REPORTE_COMERCIOS (C_CAB       out ref_cursor,
 	                             C_DET       out ref_cursor,
	                             pv_error    out varchar2); 

								  
	
  --======================================================================================								  
  --======================================================================================
  -- En el body del paquete PK_BILLETERA_ELECTRONICA reemplazar los siguientes procedimientos
  --======================================================================================
  --======================================================================================
    
  PROCEDURE P_GUARDA_INS_BILLETERA(pv_solicitud                IN VARCHAR2, --GRABAR, ELIMINAR, CONSULTAR
                                  pn_codigo_usuario            IN NUMBER,
                                  pn_codigo_institucion       IN  OUT NUMBER,
                                  pv_nombre_institucion       IN VARCHAR2,
                                  pv_clave_institucion        IN VARCHAR2,
                                  pv_estado                   IN VARCHAR2,
                                  pd_fecha_vigincia_incial    IN DATE,
                                  pb_fecha_vigencia_final     IN DATE,
                                  pv_resonsable_insituticion  IN VARCHAR2,
                                  pv_cedula_ruc_responsable   IN VARCHAR2,
                                  pv_observaciones            IN VARCHAR2,
                                  pn_cuen_numero_cuenta       IN NUMBER,
                                  pn_codigo_producto          IN NUMBER,
                                  pn_codigo_socio             IN NUMBER,
                                  pv_nombre_establecimiento   IN VARCHAR2,                                  
                                  /*Parametros Adicionales*/
                                  pv_direccion_inst			  IN varchar2,
                                  pv_correo_inst			  IN varchar2,
                                  pv_nro_comercio			  IN varchar2,
                                  pv_telf_inst				  IN varchar2,
                                  pv_id_categoria			  IN varchar2,
                                  pv_beneficios_inst 		  IN varchar2,
                                  pv_id_provincia			  IN varchar2,
                                  pv_id_ciudad				  IN varchar2,
                                  pv_link_url				  IN varchar2,
                                  pv_redes					  IN varchar2,
                                  
                                  pv_tipo_sucursal 			  IN varchar2 DEFAULT 'P', 
                            
                                  pv_mensaje                  OUT VARCHAR,
                                  pv_error                    OUT VARCHAR2)
  IS
      LN_EXISTE                NUMBER(4):=0;
      lv_cbs_numero            varchar2(100);
      ln_codigo_institucion    NUMBER(5) :=0;      
      Pv_Resultado             varchar2(10):=null;
      Lv_error                 varchar2(100):=null;
      lv_clave_institucion     varchar2(100) := pv_clave_institucion;
      ln_secuencia_clave       NUMBER := 0;
      ln_codigo_sucursal 	   varchar2(100) := '-1';
     
      lv_correo_cuerpo         varchar2(500);
      CURSOR correos_notificacion IS
        select * 
        from coopcrea.CAPTA_BILLELECT_CORREOS a
        WHERE a.activo = 'S';
  BEGIN
      IF pv_solicitud = 'GRABAR' THEN
          --Valida permisos
          p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                      'MANT_COMERCIOS', --pv_codigo_opcion
                                      'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                       pv_error);
          if pv_error is not null then 
              return;
          end if;
          --fin validacion permisos
             
          BEGIN
              SELECT NVL(count(*),0)
              into ln_existe
              FROM capta_billelect_institucion
              WHERE codigo_institucion = pn_codigo_institucion;
          EXCEPTION WHEN others THEN
             pv_error:='PAQUETE : PK_BILLETERA_ELECTRONICA.P_GUARDA_INS_BILLETERA<br> Error al Buscar el Registro: ' || sqlerrm;
             RETURN;
          END;

	      IF ln_existe=0 then
	         BEGIN---INGRESAMOS LA INFORMACION
	
		        BEGIN
			        select count(1) INTO ln_existe
					from COOPCREA.CAPTA_BILLELECT_INSTITUCION a
					where a.cedula_ruc_responsable = pv_cedula_ruc_responsable
					and a.cuen_numero_cuenta = pn_cuen_numero_cuenta
					and a.codigo_producto = pn_codigo_producto
					and a.codigo_socio = pn_codigo_socio;
				EXCEPTION WHEN OTHERS THEN
					ln_existe := 0;
				END;
			
			    IF ln_existe > 0 THEN
			    	pv_error:='Comercio ya registrado con la misma cuenta.';
             		RETURN;
			    END IF;
			        
	            select nvl(max(codigo_institucion),0) + 1
	            into ln_codigo_institucion
	            from capta_billelect_institucion;
	           
	            select max(to_number(substr(Pk_Billetera_Electronica.F_CLAVE_DESENCRIPTADA(a.Codigo_Institucion),3))) + 1
				INTO ln_secuencia_clave
	            from capta_billelect_institucion a
				where a.codigo_institucion not in (1, 26)
				order by a.codigo_institucion;
				
			    lv_clave_institucion := 'C-' || lpad(ln_secuencia_clave, 4, '0');
			    
	            select substr(max(nvl(nro_comercio,'001-000')),5) + 1 INTO lv_cbs_numero 
 	            from capta_billelect_institucion;
 	           
 	            lv_cbs_numero := '001-' || lv_cbs_numero;
	
	            INSERT INTO capta_billelect_institucion (CODIGO_INSTITUCION, NOMBRE_INSTITUCION, CLAVE_INSTITUCION, ESTADO, FECHA_VIGINCIA_INCIAL, 
	                        FECHA_VIGENCIA_FINAL, RESONSABLE_INSITUTICION, CEDULA_RUC_RESPONSABLE, OBSERVACIONES, CUEN_NUMERO_CUENTA, CODIGO_PRODUCTO, 
	                        CONTADOR_INTENTOS, FECHA_INTENTOS, CODIGO_SOCIO, NOMBRE_ESTABLECIMIENTO,
	                        ID_CATEGORIA_SERV, BENEFICIOS, ID_PROVINCIA, ID_CIUDAD, LINK_URL, REDES, nro_comercio) 
	            VALUES( ln_codigo_institucion,--      NUMBER,
	                    pv_nombre_institucion,--      VARCHAR2(100),
	                    lv_clave_institucion,--       VARCHAR2(150),
	                    pv_estado,--                  VARCHAR2(1),
	                    pd_fecha_vigincia_incial,--   DATE,
	                    pb_fecha_vigencia_final,--    DATE,
	                    pv_resonsable_insituticion,-- VARCHAR2(100),
	                    pv_cedula_ruc_responsable,--  VARCHAR2(13),
	                    pv_observaciones,--           VARCHAR2(500),
	                    pn_cuen_numero_cuenta,--      NUMBER,
	                    pn_codigo_producto, --         NUMBER
	                    0,
	                    NULL,
	                    pn_codigo_socio,
	                    --NULL,
	                    pv_nombre_establecimiento, -- VARCHAR2(100)
	                    
	                    pv_id_categoria,
	                    pv_beneficios_inst,
	                    pv_id_provincia, 
			            pv_id_ciudad,
			            pv_link_url, 
			            pv_redes,
  			            lv_cbs_numero);
	
  			     /* Para el envio de notificaciones cuando se crea un nuevo convenio electronico */
  			     BEGIN
	  			     FOR reg_correo IN correos_notificacion LOOP
		  			     lv_correo_cuerpo := '<center><big><b>NOTIFICACI&Oacute;N - COMERCIO ELECTR&Oacute;NICO</b></big></center>
											<p></p>
											<center>CREACI&Oacute;N DE COMERCIO ELECTR&Oacute;NICO.</center>
											<p><br />Estimado compa&ntilde;er@, le informamos que se ha grabado un nuevo registro de comercio electr&oacute;nico, con el siguiente detalle <br />
											ID: '|| ln_codigo_institucion ||'<br />
											Cod. Socio: '|| pn_codigo_socio ||'<br />
											Nombre: '|| pv_nombre_institucion ||' <br />
											Establecimiento: '|| pv_nombre_establecimiento ||' <br />
											Tel&eacute;fono : '|| pv_telf_inst ||'<br />';
	  			     	 p_send_mail(reg_correo.correo,
						              'Notificacion - Creacion Comercio Electronico',
						              'Notificacion - Creacion Comercio Electronico',
						              lv_correo_cuerpo, --pv_cuerpo,
						              0 --pn_codigo
						              );
	  			     end LOOP;
	  			     
	  			 EXCEPTION WHEN OTHERS THEN 
	  			 	NULL;
		         END;
		        
	             pn_codigo_institucion:=ln_codigo_institucion;
	          EXCEPTION WHEN no_data_found THEN
	              pv_error:='PAQUETE : PK_BILLETERA_ELECTRONICA.P_GUARDA_INS_BILLETERA<br> Error al INGRESAR la Informaci?n en la tabla --capta_billelect_institucion-- : ' || sqlerrm;
	              RETURN;
	          END;
	      else
	          BEGIN
	              UPDATE capta_billelect_institucion 
	              SET nombre_institucion = pv_nombre_institucion,--      VARCHAR2(100),
	                  --clave_institucion = pv_clave_institucion,--       VARCHAR2(150),
	                  estado = pv_estado,--                  VARCHAR2(1),
	                  fecha_vigincia_incial = pd_fecha_vigincia_incial,--   DATE,
	                  fecha_vigencia_final = pb_fecha_vigencia_final,--    DATE,
	                  resonsable_insituticion = pv_resonsable_insituticion,-- VARCHAR2(100),
	                  cedula_ruc_responsable = pv_cedula_ruc_responsable,--  VARCHAR2(13),
	                  observaciones = pv_observaciones,--           VARCHAR2(500),
	                  cuen_numero_cuenta = pn_cuen_numero_cuenta,--      NUMBER,
	                  codigo_producto = pn_codigo_producto, --         NUMBER
	                  codigo_socio = pn_codigo_socio,
	                  nombre_establecimiento = pv_nombre_establecimiento,
	                  
	                  ID_CATEGORIA_SERV = pv_id_categoria, 
	                  BENEFICIOS = pv_beneficios_inst, 
	                  ID_PROVINCIA = pv_id_provincia, 
	                  ID_CIUDAD = pv_id_ciudad, 
	                  LINK_URL = pv_link_url, 
	                  REDES = pv_redes
	              WHERE codigo_institucion = pn_codigo_institucion;	              
	          EXCEPTION
	          WHEN no_data_found THEN
	            pv_error:='PAQUETE : PK_BILLETERA_ELECTRONICA.P_GUARDA_INS_BILLETERA<br> Error al ACTUALIZAR la Informaci?n en la tabla --capta_billelect_institucion-- : ' || sqlerrm;
	            RETURN;
	          END;
	      end if;
	     
	      PK_BILLETERA_ELECTRONICA.P_GUARDA_SUC_BILLETERA(pn_codigo_institucion   	  => pn_codigo_institucion,
														  pv_tipo_sucursal 	    	  => pv_tipo_sucursal,
														  pv_codigo_sucursal		  => ln_codigo_sucursal,
														  pv_estado                   => pv_estado,
														  pv_nombre_institucion 	  => pv_nombre_establecimiento,
														  pv_direccion_inst	    	  => pv_direccion_inst,
														  pv_correo_inst    		  => pv_correo_inst,
														  pv_telf_inst				  => pv_telf_inst,
														  pv_resonsable_institucion  => pv_resonsable_insituticion,
														  pd_fecha_vigencia_incial    => pd_fecha_vigincia_incial,
							                              pb_fecha_vigencia_final     => pb_fecha_vigencia_final,
							                              pv_cbs_numero               => lv_cbs_numero,
							                              pv_codigo_sucursal_out      => ln_codigo_sucursal,
														  pv_error                    => pv_error);
		  if pv_error is not null then 
	        return;
	      end if;
	  ELSE
	     --Valida permisos
	     p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
	                                'MANT_COMERCIOS', --pv_codigo_opcion
	                                'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
	                                 pv_error);
	     if pv_error is not null then 
	        return;
	     end if;
	     --fin validacion permisos
	         
	     BEGIN
	          DELETE FROM capta_billelect_institucion
	          WHERE codigo_institucion = pn_codigo_institucion;          
	     EXCEPTION WHEN no_data_found THEN
            pv_error:='PAQUETE : PK_BILLETERA_ELECTRONICA.P_GUARDA_INS_BILLETERA<br> Error al ELIMINAR la Informaci?n en la tabla --capta_billelect_institucion-- : ' || sqlerrm;
            RETURN;
         END;
	  END IF;
	
	  IF ln_existe = 0 then
		  PK_BILLETERA_ELECTRONICA.P_ENCRIPTA_DESENCRIPTA(pn_codigo_institucion,
		                                                  1,--Pn_EncriptaDesencripta, va 2 porq solo se valida la clave
		                                                  lv_clave_institucion,
		                                                  Pv_Resultado,
		                                                  Lv_error);
		  if Pv_Resultado<>'0' and Lv_error is not null then
		    pv_error:=Pv_Resultado||': '||Lv_error||'; '|| lv_clave_institucion;
		    return;
		  end if;
		  pv_mensaje := 'La Información se Grabó Exitosamente...';
      ELSE
      	pv_mensaje := 'La Información se Actualizo Exitosamente...';
	  END IF;

  EXCEPTION WHEN OTHERS THEN
      Pv_Error:='PAQUETE : PK_BILLETERA_ELECTRONICA.P_GUARDA_INS_BILLETERA<br> ERROR GENERAL: ' || sqlerrm;
  END P_GUARDA_INS_BILLETERA;
  
   
 
 
 --==============================================================================
 --==============================================================================
  PROCEDURE P_BUSCA_INS_BILLETERA(pv_tipo_filtro   IN VARCHAR2,
                                  pv_filtro        IN VARCHAR2,
                                  Pv_Error         OUT VARCHAR2,
                                  C_CURSOR         OUT ref_cursor)
  IS
  BEGIN
      if pv_tipo_filtro = 'COD' then
        OPEN C_CURSOR for
          select a.*,
                 (select Pk_Billetera_Electronica.F_CLAVE_DESENCRIPTADA(a.Codigo_Institucion) from dual) Resultado_passw,
                 b.*
          from capta_billelect_institucion a
          LEFT JOIN CAPTA_BILLELECT_SUCURSAL b ON a.codigo_institucion = b.codigo_institucion and b.tipo_suc = 'P'
          where a.codigo_institucion=pv_filtro;
      --end if;

      elsif pv_tipo_filtro = 'NOM' then
        OPEN C_CURSOR for
          select a.*,
                 (select Pk_Billetera_Electronica.F_CLAVE_DESENCRIPTADA(a.Codigo_Institucion) from dual) Resultado_passw,
                 b.*
          from capta_billelect_institucion a
          LEFT JOIN CAPTA_BILLELECT_SUCURSAL b ON a.codigo_institucion = b.codigo_institucion and b.tipo_suc = 'P'
          where a.nombre_institucion like upper('%' || pv_filtro ||'%')
          order by a.codigo_institucion;
      --end if;

      elsif pv_tipo_filtro = 'T' then
        OPEN C_CURSOR for
          select a.*,
                 (select Pk_Billetera_Electronica.F_CLAVE_DESENCRIPTADA(a.Codigo_Institucion) from dual) Resultado_passw,
                 b.*
          from capta_billelect_institucion a
          LEFT JOIN CAPTA_BILLELECT_SUCURSAL b ON a.codigo_institucion = b.codigo_institucion and b.tipo_suc = 'P'
          order by a.codigo_institucion;
      --end if;
      
      elsif pv_tipo_filtro = 'ESTAB' then
        OPEN C_CURSOR for
          select a.*,
                 (select Pk_Billetera_Electronica.F_CLAVE_DESENCRIPTADA(a.Codigo_Institucion) from dual) Resultado_passw,
                 b.*
          from capta_billelect_institucion a
          LEFT JOIN CAPTA_BILLELECT_SUCURSAL b ON a.codigo_institucion = b.codigo_institucion and b.tipo_suc = 'P'
          where a.nombre_establecimiento like upper('%' || pv_filtro ||'%')
          order by a.codigo_institucion;
      --end if;
      
      elsif pv_tipo_filtro = 'APP' then
        OPEN C_CURSOR for
          select a.*,
                 (select Pk_Billetera_Electronica.F_CLAVE_DESENCRIPTADA(a.Codigo_Institucion) from dual) Resultado_passw,
                 b.*
          from capta_billelect_institucion a
          LEFT JOIN CAPTA_BILLELECT_SUCURSAL b ON a.codigo_institucion = b.codigo_institucion and b.tipo_suc = 'P'
          WHERE a.codigo_socio||a.CUEN_NUMERO_CUENTA = pv_filtro
          order by a.codigo_institucion;
      end if;

  EXCEPTION WHEN OTHERS THEN
      Pv_Error:= sqlerrm;
  END P_BUSCA_INS_BILLETERA;
  
  
  --==============================================================
  -- En el body del paquete PK_BILLETERA_ELECTRONICA agregar los siguientes procedimientos
  --==============================================================
  
  --==============================================================================
 --==============================================================================
 PROCEDURE P_GUARDA_SUC_BILLETERA(pn_codigo_institucion   	  IN VARCHAR2,
 								  pv_tipo_sucursal 	    	  IN varchar2 DEFAULT 'P',
 								  pv_codigo_sucursal          IN varchar2 DEFAULT '-1',
 								  pv_estado                   IN VARCHAR2,
 								  pv_nombre_institucion 	  IN VARCHAR2,
								  pv_direccion_inst	    	  IN varchar2,
								  pv_correo_inst    		  IN varchar2,
								  pv_telf_inst				  IN varchar2,
								  pv_resonsable_institucion   IN VARCHAR2,
								  pd_fecha_vigencia_incial    IN DATE,
                                  pb_fecha_vigencia_final     IN DATE,
                                  pv_cbs_numero               IN varchar2,
                                  pv_codigo_sucursal_out      OUT varchar2,
								  pv_error                    OUT VARCHAR2)
 IS 
	ln_codigo_sucursal NUMBER(5) :=0;
	lv_codigo_qr 	   varchar2(100);
    lv_cbs_numero      varchar2(100) := pv_cbs_numero;
    lv_cbs_mensaje     varchar2(100) := 'Gracias por su pago';
    LN_EXISTE_SUC      NUMBER(4):=0;
 BEGIN
	  /* Actualizacion para ingresar una sucursal por defecto como principal al crear una institucion */
      
     
      IF pv_codigo_sucursal IS NULL OR pv_codigo_sucursal = '-1' THEN
            BEGIN
		          SELECT NVL(count(*),0)
		          into LN_EXISTE_SUC
		          FROM CAPTA_BILLELECT_SUCURSAL
		          WHERE codigo_institucion = pn_codigo_institucion
		          AND tipo_suc = pv_tipo_sucursal;
		    EXCEPTION WHEN others THEN
		         pv_error:='PAQUETE : PK_BILLETERA_ELECTRONICA.P_GUARDA_SUC_BILLETERA<br> Error al Buscar el Registro De Sucursal: ' || sqlerrm;
		         RETURN;
		    END;
     
		    IF ln_existe_suc = 0 OR pv_tipo_sucursal = 'S' then
	      		select nvl(max(cbs_codigo),0) + 1
	            into ln_codigo_sucursal
	            from CAPTA_BILLELECT_SUCURSAL;
	           
	            lv_codigo_qr := lv_cbs_numero || '-' || ln_codigo_sucursal;
	           
	            INSERT INTO CAPTA_BILLELECT_SUCURSAL (CBS_CODIGO, CBS_NOMBRE, CBS_DIRECCION, CBS_NUMERO, CBS_CORREOS, 
	                   CBS_MENSAJE, CBS_ESTADO, CBS_IDENTIFICADOR_QR, CODIGO_INSTITUCION, TIPO_SUC, CBS_TELEFONO, 
	                   CBS_CONTACTO, FECHA_VIGINCIA_INCIAL, FECHA_VIGENCIA_FINAL) 
	            VALUES (ln_codigo_sucursal, pv_nombre_institucion, pv_direccion_inst, lv_cbs_numero, pv_correo_inst, 
	                   lv_cbs_mensaje, pv_estado, lv_codigo_qr, pn_codigo_institucion, pv_tipo_sucursal, pv_telf_inst, 
	                   pv_resonsable_institucion,  pd_fecha_vigencia_incial, pb_fecha_vigencia_final);
	        ELSE
	        	pv_error:='Ya existe Sucursal con los datos ingresados, no se puede insertar ';
		        RETURN;
	        END IF;
      ELSE
      		UPDATE CAPTA_BILLELECT_SUCURSAL 
      		SET CBS_NOMBRE = pv_nombre_institucion, 
      		    CBS_DIRECCION = pv_direccion_inst, 
      		    --CBS_NUMERO = lv_cbs_numero, 
      		    CBS_CORREOS = pv_correo_inst, 
                CBS_MENSAJE = lv_cbs_mensaje, 
                CBS_ESTADO = pv_estado, 
                --CBS_IDENTIFICADOR_QR = lv_codigo_qr,
                CBS_TELEFONO = pv_telf_inst, 
                CBS_CONTACTO = pv_resonsable_institucion, 
                FECHA_VIGINCIA_INCIAL = pd_fecha_vigencia_incial, 
                FECHA_VIGENCIA_FINAL = pb_fecha_vigencia_final
            WHERE codigo_institucion = pn_codigo_institucion
            AND tipo_suc = pv_tipo_sucursal
            AND cbs_codigo = pv_codigo_sucursal;
            --Pv_Error:='Entra update: ' || pn_codigo_institucion || ' /' || pv_tipo_sucursal || ' /' || pv_codigo_sucursal;
      END IF;
      pv_codigo_sucursal_out := ln_codigo_sucursal;
 EXCEPTION WHEN OTHERS THEN
      Pv_Error:='PAQUETE : PK_BILLETERA_ELECTRONICA.P_GUARDA_SUC_BILLETERA<br> ERROR GENERAL: ' || sqlerrm;
 END P_GUARDA_SUC_BILLETERA;
 
 
  --==============================================================
  --==============================================================     
 
  PROCEDURE P_SAVE_QR(Pn_CodigoInstitucion    in number,
                      pn_cbs_codigo           IN NUMBER,
                      Pv_codigoqr64           in clob,
                      Pv_Error                out varchar2)
  IS 
  BEGIN
    UPDATE COOPCREA.CAPTA_BILLELECT_SUCURSAL A
    SET A.CODIGO_QR = Pv_codigoqr64
    WHERE A.CODIGO_INSTITUCION = Pn_CodigoInstitucion
    AND a.cbs_codigo = pn_cbs_codigo;
	
    /*IF SQL%NOTFOUND THEN
    	INSERT INTO COOPCREA.CAPTA_BILLELECT_INSTITUCION_DET (CODIGO_INSTITUCION, CODIGO_QR) 
    	VALUES (Pn_CodigoInstitucion, Pv_codigoqr64);
    END IF;*/

  EXCEPTION WHEN OTHERS THEN
      Pv_Error:=sqlerrm;
  END P_SAVE_QR;
 
 
  --==============================================================
  --==============================================================                   
  PROCEDURE P_GET_CATEGORIA_SERVICIOS(C_CAT OUT ref_cursor)
  IS
  BEGIN
	  OPEN C_CAT FOR
         select * from COOPCREA.capta_billelect_categoria;
  END P_GET_CATEGORIA_SERVICIOS;
 
 
  --======================================================================
  --====================================================================== 
  PROCEDURE P_BUSCA_SUC_BILLETERA(pv_codigo_inst   IN varchar2,
                                  Pv_Error         OUT VARCHAR2,
                                  C_CURSOR         OUT ref_cursor)
  IS
  BEGIN
    OPEN C_CURSOR for
      select a.*,
             b.NOMBRE_INSTITUCION
      from COOPCREA.CAPTA_BILLELECT_SUCURSAL a
      JOIN COOPCREA.CAPTA_BILLELECT_INSTITUCION b ON a.CODIGO_INSTITUCION = b.CODIGO_INSTITUCION
      WHERE a.codigo_institucion = pv_codigo_inst
      ORDER BY a.CBS_CODIGO;    

  EXCEPTION WHEN OTHERS THEN
      Pv_Error:=sqlerrm;
  END P_BUSCA_SUC_BILLETERA;

 
 --===========================================================================
 --===========================================================================
  PROCEDURE P_REPORTE_COMERCIOS (C_CAB       out ref_cursor,
 	                             C_DET       out ref_cursor,
	                             pv_error    out varchar2)
  IS    
  BEGIN
	  open C_CAB FOR
	    SELECT 'CODIGO_INSTITUCION' CODIGO_INSTITUCION,
				'NOMBRE_INSTITUCION' NOMBRE_INSTITUCION,
				'NOMBRE_ESTABLECIMIENTO' NOMBRE_ESTABLECIMIENTO,
				'CLAVE' CLAVE,
				'NRO_COMERCIO' NRO_COMERCIO,
				'ESTADO' ESTADO,
				'FEC_INI' FEC_INI,
				'FEC_FIN' FEC_FIN,
				'CODIGO_SOCIO' CODIGO_SOCIO,
				'CEDULA_RUC_RESPONSABLE' CEDULA_RUC_RESPONSABLE,
				'CUENTA' CUENTA,
				'ID_CATEGORIA_SERV' ID_CATEGORIA_SERV,
				'CATEGORIA' CATEGORIA,
				'OBSERVACIONES' OBSERVACIONES,
				'BENEFICIOS' BENEFICIOS,
				'LINK_URL' LINK_URL,
				'REDES' REDES,
				'TIPO_SUC' TIPO_SUC,
				'CBS_ESTADO' CBS_ESTADO,
				'CBS_CORREOS' CBS_CORREOS,
				'CBS_CONTACTO' CBS_CONTACTO,
				'CBS_TELEFONO' CBS_TELEFONO,
				'FEC_INI_SUC' FEC_INI_SUC,
				'FEC_FIN_SC' FEC_FIN_SC
				FROM DUAL;
	  
	  OPEN C_DET FOR
	  	select a.CODIGO_INSTITUCION,
		       a.NOMBRE_INSTITUCION,
		       a.NOMBRE_ESTABLECIMIENTO,
		       (select Pk_Billetera_Electronica.F_CLAVE_DESENCRIPTADA(a.Codigo_Institucion) from dual) clave,
		       NVL(a.NRO_COMERCIO, CBS_NUMERO) NRO_COMERCIO,
		       a.estado,
		       a.FECHA_VIGINCIA_INCIAL FEC_INI,
		       a.FECHA_VIGENCIA_FINAL FEC_FIN,
		       a.CODIGO_SOCIO,
		       a.CEDULA_RUC_RESPONSABLE,
		       a.CUEN_NUMERO_CUENTA cuenta,
		       a.ID_CATEGORIA_SERV,
		       (select DESCRIPCION from COOPCREA.CAPTA_BILLELECT_CATEGORIA b where b.CODIGO_CAT = a.ID_CATEGORIA_SERV) categoria,
		       REPLACE(REPLACE(a.OBSERVACIONES, chr(10)), chr(09)) OBSERVACIONES,
		       a.BENEFICIOS,
		       a.LINK_URL,
		       a.REDES,       
		       decode(b.TIPO_SUC, 'P', 'Principal', 'Secundaria') tipo_suc,
		       B.CBS_ESTADO,
		       b.CBS_CORREOS,
		       b.cbs_contacto,
		       B.CBS_TELEFONO,
		       b.FECHA_VIGINCIA_INCIAL FEC_INI_SUC,
		       b.FECHA_VIGENCIA_FINAL FEC_FIN_SC       
		from capta_billelect_institucion a
		LEFT JOIN CAPTA_BILLELECT_SUCURSAL b ON a.codigo_institucion = b.codigo_institucion
		order by a.codigo_institucion;  
	
  EXCEPTION WHEN OTHERS THEN
      pv_error:=sqlerrm;  
  END P_REPORTE_COMERCIOS;