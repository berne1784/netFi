-------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 22-JUNIO-2022
-- Cambios: Remplazar el cuerpo del procedimiento P_DATOS_CONSULTA_SOCIO dentro del paquete MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS
-------------------------------------------------------------------------------


/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS
*									CUERPO									
*---------------------------------------------------------------------------------*/

      
  --===========================================================================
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
      
  --===========================================================================
 --===========================================================================  