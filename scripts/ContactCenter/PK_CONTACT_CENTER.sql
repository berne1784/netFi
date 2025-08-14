--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 01-MAYO-2023
-- Descripcion: Procedimiento para las acciones del contact dentro del esquema COOPCREA
--------------------------------------------------------------------------------------

--/////////////////////////////////////////////////////////////////////////////////////////////////
--===========================================================================
--BODY DEL PAQUETE PK_CONTACT_CENTER
--=========================================================================== 
--/////////////////////////////////////////////////////////////////////////////////////////////////

CREATE OR REPLACE PACKAGE COOPCREA.PK_CONTACT_CENTER
AS

TYPE ref_cursor IS REF CURSOR;
-- Package header
/*
PROCEDURE P_RESPUESTA_SOCIO(pn_codigoSocio		IN NUMBER,
        					c_datos  			OUT ref_cursor,
        					pv_error 			OUT VARCHAR2);                                   
         */                    	

--===========================================================================
--Descripcion: Consulta para obtener preguntas de seguridad
--=========================================================================== 

PROCEDURE P_GUARDAR_RESPUESTA(pv_respuesta			VARCHAR2,
							    pv_ingresoresp		VARCHAR2,
							    pn_codigoSocio		NUMBER,
							    pn_Idpregunta		NUMBER,
							    pn_correcto			NUMBER,
							    pn_incorrecto		NUMBER,
							    pn_codigoUsuario    NUMBER,
	        					pv_error 			OUT VARCHAR2);				
	        				
	        				
--===========================================================================
--Descripcion: Consulta para obtener preguntas de seguridad
--=========================================================================== 
 
    PROCEDURE p_listar_preguntas (pn_tipo_persona			IN NUMBER,
    							c_datos  			OUT ref_cursor,
        						  pv_error 			OUT VARCHAR2);    
        						 
        						 
--===========================================================================
--Descripcion: Consulta para obtener codigo de socio y tipo de persona
--=========================================================================== 
 
    PROCEDURE p_info_socio_p (pn_id_socio			IN VARCHAR2,
    							c_datos  			OUT ref_cursor,
        						  pv_error 			OUT VARCHAR2);         						 
                             		        				
--===========================================================================
--Descripcion: Guarda el socio que esta restringido.
--=========================================================================== 
PROCEDURE P_GUARDAR_RESTRINGIDO(
							    pn_codigoSocio		NUMBER,
							    pn_codigoUsuario    NUMBER,
	        					pv_error 			OUT VARCHAR2);		  
	        				
--===========================================================================
--Descripcion: Verificar dias de bloqueo
--=========================================================================== 

PROCEDURE p_contarDias_Restringido ( pn_codigoSocio			IN NUMBER,
    								pv_mensaje  			OUT VARCHAR2,
        							pv_error 			OUT VARCHAR2); 	 
        						
--===========================================================================
--Descripcion: Lista historial de respuestas de los ultimos 3 meses
--=========================================================================== 

    PROCEDURE p_historial_respuestas ( pn_codigoSocio	IN NUMBER,
    								c_datos  			OUT ref_cursor,
        							pv_error 			OUT VARCHAR2);     
        						
--===========================================================================
--Descripcion: Guardar historial de llamadas
--=========================================================================== 
PROCEDURE P_GUARDAR_HISTORIAL(
							    pn_codigoSocio		NUMBER,
							    pv_tipoRespuesta		VARCHAR2,
							    pv_respuesta			VARCHAR2,
							    pn_codigoUsuario    NUMBER,
	        					pv_error 			OUT VARCHAR2);        						
END PK_CONTACT_CENTER;


--/////////////////////////////////////////////////////////////////////////////////////////////////
--===========================================================================
--CUERPO DEL PAQUETE PK_CONTACT_CENTER
--=========================================================================== 
--/////////////////////////////////////////////////////////////////////////////////////////////////


CREATE OR REPLACE PACKAGE BODY COOPCREA.PK_CONTACT_CENTER
AS
-- Package body
 
--===========================================================================
--Descripcion: Guardar respuestas de seguridad personales
--=========================================================================== 
PROCEDURE P_GUARDAR_RESPUESTA(pv_respuesta			VARCHAR2,
							    pv_ingresoresp		VARCHAR2,
							    pn_codigoSocio		NUMBER,
							    pn_Idpregunta		NUMBER,
							    pn_correcto			NUMBER,
							    pn_incorrecto		NUMBER,
							    pn_codigoUsuario    NUMBER,
	        					pv_error 			OUT VARCHAR2)
IS

BEGIN
	INSERT INTO COOPCREA.CONTACT_RESPUESTAS_SEGURIDAD(RESPUESTA_INGRESEDA, RESPUESTA_CORRECTA, CODIGO_SOCIO, 
	ID_PREGUNTA, CORRECTO, FECHA_RESPUESTA, CODIGO_EMPRESA, CODIGO_USUARIO, INCORRECTO)
		values(pv_respuesta,
		pv_ingresoresp,
		pn_codigoSocio,
		pn_Idpregunta,
		pn_correcto,
		sysdate,
		1,
	    pn_codigoUsuario,
	    pn_incorrecto);
	   
	 exception when others then
        pv_error:='Error al momento de guardar la informacion del contrato(CONTACT_RESPUESTAS_SEGURIDAD )' || sqlerrm;
        return;    	 
     
END P_GUARDAR_RESPUESTA;

 
--===========================================================================
--Descripcion: Lista las preguntas de seguridad
--=========================================================================== 

    PROCEDURE p_listar_preguntas ( pn_tipo_persona			IN NUMBER,
    								c_datos  			OUT ref_cursor,
        							pv_error 			OUT VARCHAR2
    ) 
    IS
    BEGIN
        OPEN c_datos FOR 
        SELECT * 
        FROM CONTACTCENTER_PREGUNTAS_SEGURIDAD cps
       WHERE SING_TIPOPERSONA = pn_tipo_persona; 

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de preguntas de seguridad. ' || sqlerrm;
    END p_listar_preguntas;
   
   
--===========================================================================
--Descripcion: Consulta para obtener codigo de socio y tipo de persona
--=========================================================================== 
 
    PROCEDURE p_info_socio_p ( pn_id_socio			IN VARCHAR2,
    							c_datos  			OUT ref_cursor,
        						  pv_error 			OUT VARCHAR2)        						
IS
    BEGIN
        OPEN c_datos FOR 
        SELECT s.CODIGO_SOCIO, s.SING_TIPOPERSONA  
        FROM SOCIOS s
       WHERE 
      	MCLI_NUMERO_ID = pn_id_socio; 

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener codigo socio y tipo persona. ' || sqlerrm;
    END p_info_socio_p;        						 
	
--===========================================================================    
--Descripcion: Guarda el socio que esta restringido.
--=========================================================================== 
PROCEDURE P_GUARDAR_RESTRINGIDO(
							    pn_codigoSocio		NUMBER,
							    pn_codigoUsuario    NUMBER,
	        					pv_error 			OUT VARCHAR2)   
IS
BEGIN
	         
	BEGIN
	INSERT INTO COOPCREA.CONTACT_USUARIO_RESTRINGIDO(CODIGO_SOCIO, FDESDE, CODIGO_USUARIO, CODIGO_EMPRESA, FHASTA)
		values(pn_codigoSocio,
		sysdate,
		pn_codigoUsuario,
		1,
	    TO_TIMESTAMP('2999-12-31 00:00:00', 'YYYY-MM-DD HH24:MI:SS'));
	EXCEPTION WHEN OTHERS THEN 
			 	PV_ERROR:='Error al insertar usuario restringido: ' || pn_codigoSocio || 'Err: ' || sqlerrm;
			    return;        
			 END;
	   
	   
	   
	 exception when others then
        pv_error:='Error al momento de guardar el codigo del socio restringido' || sqlerrm;
        return; 
END P_GUARDAR_RESTRINGIDO;

--===========================================================================
--Descripcion: Verificar dias de bloqueo, si pasa de los 5 se desbloquea 
--=========================================================================== 

    PROCEDURE p_contarDias_Restringido ( pn_codigoSocio			IN NUMBER,
    								pv_mensaje  			OUT VARCHAR2,
        							pv_error 			OUT VARCHAR2
    ) 
    IS
    ln_totalDias NUMBER:=0;
    ln_existeUsuario Number := 0;
   
   BEGIN
	   
	  SELECT count(*) INTO ln_existeUsuario
	FROM CONTACT_USUARIO_RESTRINGIDO cur 
	WHERE CODIGO_SOCIO = pn_codigoSocio
    AND trunc(FHASTA) = to_date('31/12/2999','dd/mm/yyyy');

IF ln_existeUsuario > 0 THEN

       SELECT (SYSDATE - trunc(FDESDE)) 
       INTO ln_totalDias
      	FROM COOPCREA.CONTACT_USUARIO_RESTRINGIDO cur 
     	WHERE CODIGO_SOCIO = pn_codigoSocio
    	AND trunc(FHASTA) = to_date('31/12/2999','dd/mm/yyyy');
   
    IF ln_totalDias < 3 THEN
		 	pv_mensaje:= 'Usuario Restringido';
		ELSE
		  update COOPCREA.CONTACT_USUARIO_RESTRINGIDO
			set FHASTA = SYSDATE
          WHERE
	          CODIGO_SOCIO = pn_codigoSocio
	          AND TRUNC(fhasta) = TO_TIMESTAMP('2999-12-31 00:00:00', 'YYYY-MM-DD HH24:MI:SS');
	END IF; 
	
END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el total de dias. ' || sqlerrm;
    END p_contarDias_Restringido;
   
--===========================================================================
--Descripcion: Lista historial de respuestas de los ultimos 3 meses
--=========================================================================== 

    PROCEDURE p_historial_respuestas ( pn_codigoSocio	IN NUMBER,
    								c_datos  			OUT ref_cursor,
        							pv_error 			OUT VARCHAR2
    ) 
    IS
    BEGIN
        OPEN c_datos FOR 
        SELECT 
			(SELECT cps.PREGUNTA  FROM COOPCREA.CONTACTCENTER_PREGUNTAS_SEGURIDAD cps 
			WHERE crs.ID_PREGUNTA = cps.ID_PREGUNTA) PREGUNTA,
			(case when CRS.CORRECTO = 0 then 'RESPUESTA CORRECTA'
			      ELSE 'RESPUESTA INCORRECTA' end) RESPUESTA,
			crs.FECHA_RESPUESTA,
			(SELECT us.USU_NOMBRES ||'  '|| us.USU_APELLIDOS 
			FROM COOPCREA.SIFV_USUARIOS_SISTEMA us 
			WHERE us.CODIGO_USUARIO = crs.CODIGO_USUARIO ) USUARIO_SISTEMA,
			crs.CODIGO_USUARIO 
			FROM 
			COOPCREA.CONTACT_RESPUESTAS_SEGURIDAD crs
			WHERE crs.CODIGO_SOCIO = pn_codigoSocio
			AND crs.FECHA_RESPUESTA BETWEEN SYSDATE - 90 AND SYSDATE 
			ORDER BY crs.FECHA_RESPUESTA desc; 

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el historial de respuestas. ' || sqlerrm;
    END p_historial_respuestas;
   
--===========================================================================
--Descripcion: Guardar historial de llamadas
--=========================================================================== 
PROCEDURE P_GUARDAR_HISTORIAL(
							    pn_codigoSocio		NUMBER,
							    pv_tipoRespuesta		VARCHAR2,
							    pv_respuesta			VARCHAR2,
							    pn_codigoUsuario    NUMBER,
	        					pv_error 			OUT VARCHAR2)
IS
ln_intentosLlamadas Number := 0;
BEGIN
	INSERT INTO COOPCREA.CONTACT_HISTORIAL_LLAMADAS(PREGUNTAS, CODIGO_SOCIO, 
	RESPUESTA, FECHA_RESPUESTA, CODIGO_EMPRESA, CODIGO_USUARIO)
		values(pv_tipoRespuesta,
		pn_codigoSocio,
		pv_respuesta,	
		sysdate,
		1,
	    pn_codigoUsuario);
	   
	   
	   
SELECT count(*) INTO ln_intentosLlamadas
	  FROM COOPCREA.CONTACT_HISTORIAL_LLAMADAS ch 
	 WHERE trunc(ch.Fecha_respuesta) = trunc(SYSDATE) 
	AND codigo_socio = pn_codigoSocio
	AND ch.RESPUESTA = 'I'; 

IF ln_intentosLlamadas >2 THEN
	P_GUARDAR_RESTRINGIDO(pn_codigoSocio,pn_codigoUsuario,pv_error);
END IF;	   
	   
	   
	 exception when others then
        pv_error:='Error al momento de guardar historial' || sqlerrm;
        return;    	 
     
END P_GUARDAR_HISTORIAL;
   
END PK_CONTACT_CENTER;