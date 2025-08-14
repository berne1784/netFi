-----------------------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 05/08/2024
-- Descripcion: Actualización PAQUETES requerimiento 3665 OLVIDO DE USUARIO Y CONTRASENA
-----------------------------------------------------------------------------------------------

/*------------------------------------------------------------------------------------------------------------------------
/ ****NOTA IMPORTANTE: Realizar el respaldo del PK_PAGINA_WEB
/-------------------------------------------------------------------------------------------------------------------------/


/*------------------------------------------------------------------------------------------------------------------------
                            ACTUALIZAR PK_PAGINA_WEB.LOGINWEB_USUARIO
*------------------------------------------------------------------------------------------------------------------------*/
---Agregar variables
    Lv_actualiza_clave_PJ              varchar2(5):='N';
    ln_usuariojuridico_clave_temporal  NUMBER:=0;

---DESPUES DE LINEA 923, Agrega el siguiente bloque de codigo
       --INICIO: Se valida si tiene clave temporal para obligar a que se actualice (PJ)
        select count(*) 
        INTO ln_usuariojuridico_clave_temporal
        from  coopcrea.historial_clave_usuario_empresa 
		where trim(f_encripta_usuario(2,clave))=trim(Lv_Clave)
		and es_temporal = 1
		and fhasta = to_date('31/12/2999','dd/mm/yyyy');

		IF ln_usuariojuridico_clave_temporal > 0 THEN
			Lv_actualiza_clave_PJ := 'NCPJ';
		END IF;
	   ---FIN: Se valida si tiene clave temporal para obligar a que se actualice (PJ)
       
/*------------------------------------------------------------------------------------------------------------------------
                        AGREGAR NUEVO PROCEDIMIENTO  P_ACTUALIZA_USUARIO_PJ_WEB EN PK_PAGINA_WEB
*------------------------------------------------------------------------------------------------------------------------*/
---DECLARACION
  --===================================================
  --===================================================

  PROCEDURE P_ACTUALIZA_USUARIO_PJ_WEB( Pn_CodigoEmpresa     in number,
                                     Pn_CodigoSocio       in number,
                                     Pv_Clave             in varchar2,
                                     Pn_CodigoImagen      in number,
                                     Pv_Usuario_Web       in varchar2,
                                     Pv_Error             out varchar2);
                                     
---BODY
  --===================================================
  --===================================================
  PROCEDURE P_ACTUALIZA_USUARIO_PJ_WEB( Pn_CodigoEmpresa     in number,
                                     Pn_CodigoSocio       in number,
                                     Pv_Clave             in varchar2,
                                     Pn_CodigoImagen      in number,
                                     Pv_Usuario_Web       in varchar2,
                                     Pv_Error             out varchar2)
  IS
    Lv_Numero_Id       VARCHAR2(15);
    ln_existe_usuario  number:=0;   
    lv_clave_actual         varchar2(50) :=NULL;
    ln_update               NUMBER :=0;
    
  BEGIN
    Pv_Error:=null;
              
    if Pv_Clave is null or Pv_Clave='' then
        Pv_Error:='Debe ingresar su contrase?a personalizada..';
        return;
    end if;       
   
   if Pv_Usuario_Web=pv_clave then 
    	 pv_error:='La clave no puede ser igual al Usuario...';
     	return;
   end if;
             
    begin
      select count(a.usuario) into ln_existe_usuario 
      from coopcrea.CAPTA_CUENTAS_TRANSA_APP_WEB a
      where f_encripta_usuario(2,a.usuario) = trim(Pv_Usuario_Web)
      and codigo_socio_titular=Pn_CodigoSocio;
    exception when no_data_found then
      ln_existe_usuario:=0;
    end;
   
    if ln_existe_usuario>0 then --actualiza contrasena
    	--Se obtiene la clave actual
    	select f_encripta_usuario(2,a.clave) into lv_clave_actual 
	      from coopcrea.CAPTA_CUENTAS_TRANSA_APP_WEB a
	      where f_encripta_usuario(2,a.usuario) = trim(Pv_Usuario_Web)
	      and a.codigo_socio_titular=Pn_CodigoSocio;
    	
        begin
          -- Call the function for to creation password
          Pv_Error :=  pk_servicios_web.f_password_num_let(pv_pass_web => Pv_Clave);
          if Pv_Error is not null then
            return;
          end if;  
        end;

        begin
          SELECT p.numero_identificacion
          INTO Lv_Numero_Id
          FROM VIMACOOP.pers_personas p
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
          WHERE p.codigo_persona = Pn_CodigoSocio;            
        exception when no_data_found then
          Pv_Error:='Los datos ingresados no corresponde a ningun usuario. Gracias.';
        end;
          
       --Verifica que la nueva clave no sea a una anterior
       if trim(lv_clave_actual)=trim(Pv_Clave) then
       		Pv_Error:='La clave a modificar no debe ser igual a la anterior..';
          	return;
     	end if;
     
       BEGIN
	       UPDATE CAPTA_CUENTAS_TRANSA_APP_WEB SET clave = f_encripta_usuario(1,Pv_Clave)
	       WHERE f_encripta_usuario(2,usuario) = trim(Pv_Usuario_Web)
	       and codigo_socio_titular=Pn_CodigoSocio;
	       ln_update := SQL%rowcount;
	       
	       IF ln_update = 1 THEN
	       	UPDATE coopcrea.historial_clave_usuario_empresa SET es_temporal = 0, fhasta = SYSTIMESTAMP
	       	WHERE codigo_socio_titular = Pn_CodigoSocio
	       	AND es_temporal = 1
			AND fhasta = to_date('31/12/2999','dd/mm/yyyy')
		    --AND f_encripta_usuario(2,usuario) = trim(Pv_Usuario_Web);
		    AND usuario = trim(Pv_Usuario_Web);
	       END IF;
	   exception when others then
        Pv_Error := 'Error al actualizar la contraseña';
        RETURN;
	   END;       
       commit;        
    end if;
  END P_ACTUALIZA_USUARIO_PJ_WEB;  