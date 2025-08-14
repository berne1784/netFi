 -------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 08-febrero-2023
-- Cambios: Se agrega nuevos procedimientos para la parametrizacion del token
-------------------------------------------------------------------------------

/*---------------------------------------------------------------------------------
*                         COOPCREA.PK_SERVICIOS_WEB2
*									DECLARACION				
*---------------------------------------------------------------------------------*/		
    --=============================================================
    --===============================================================

    PROCEDURE P_REGISTRO_CANAL_TOKEN_SOCIO (
        pn_codigo_socio         IN NUMBER,
        pv_codigo_canal         IN VARCHAR2,
        pv_observacion          IN VARCHAR2, 
        pv_usuario              IN VARCHAR2,
        pv_error                OUT VARCHAR2
    );

    --===============================================================
    --===============================================================
   
PROCEDURE P_REGISTRO_CANAL_TOKEN_JURIDICAS (
        pn_codigo_socio_titular IN NUMBER,
        pv_codigo_canal         IN VARCHAR2,
        pv_usuario              IN VARCHAR2,
        pv_observacion          IN VARCHAR2,
        pv_error                OUT VARCHAR2
    );   
	
    --==========================================================
    --===============================================================	
	
	
	
	/*---------------------------------------------------------------------------------
*                         COOPCREA.PK_SERVICIOS_WEB2
*									CUERPO				
*---------------------------------------------------------------------------------*/		

   --===================================================
   --===================================================

    PROCEDURE P_REGISTRO_CANAL_TOKEN_SOCIO (
        pn_codigo_socio         IN NUMBER,
        pv_codigo_canal         IN VARCHAR2,
        pv_observacion          IN VARCHAR2,
        pv_usuario              IN VARCHAR2,
        pv_error                OUT VARCHAR2
    ) IS
        ln_codigo_token         NUMBER(13);
        ln_cantidad				NUMBER(1);
    BEGIN

        begin--obtenemos la secuencia
            SELECT SEQ_CONF_TOKEN_SOCIO.NEXTVAL SECUENCIA
            into ln_codigo_token
		    FROM DUAL;
        exception when others then
        		pv_error:='-PK_SERVICIOS_WEB2.P_REGISTRO_CANAL_TOKEN_SOCIO- Error al tratar de obtener la secuencia... ' || sqlerrm;
        return;
		end;
	 
	 
            SELECT count(*)
            into ln_cantidad
		    FROM CONF_TOKEN_SOCIO
		    WHERE CODIGO_SOCIO  = pn_codigo_socio;

    IF ln_cantidad > 0
	THEN    
	UPDATE CONF_TOKEN_SOCIO
        SET CONF_TOKEN_SOCIO.ESTADO = 'D',
            CONF_TOKEN_SOCIO.FECHA_HASTA = TRUNC(SYSDATE)
        WHERE CODIGO_SOCIO = pn_codigo_socio
          AND ESTADO = 'A';
   END IF;

        INSERT into COOPCREA.CONF_TOKEN_SOCIO (
        	CODIGO_CONF_TOKEN,
        	CODIGO_SOCIO,
            CODIGO_SOCIO_TITULAR,
            FECHA_HORA,
            CANAL_ENVIO,
            ESTADO,
            FECHA_HASTA,
            USUARIO,
            OBSERVACIONES
        ) VALUES (
            ln_codigo_token,
            pn_codigo_socio,
            '',
            sysdate,
            pv_codigo_canal,
            'A',
            TO_DATE('31-12-2999', 'dd-mm-yyyy'),
            pv_usuario,
            pv_observacion
            );

    EXCEPTION
          WHEN OTHERS THEN
              pv_error := 'ERROR GENERAL.. ' || sqlerrm;
    END P_REGISTRO_CANAL_TOKEN_SOCIO;

    --===================================================
    --===================================================


     PROCEDURE P_REGISTRO_CANAL_TOKEN_JURIDICAS (
        pn_codigo_socio_titular IN NUMBER,
        pv_codigo_canal         IN VARCHAR2,
        pv_usuario              IN VARCHAR2,
        pv_observacion          IN VARCHAR2,
        pv_error                OUT VARCHAR2
    ) IS
        ln_codigo_token         NUMBER(13);
        ln_cantidad				NUMBER(1);
        ln_codigo_socio			NUMBER(20);
    BEGIN

        begin--obtenemos la secuencia
            SELECT SEQ_CONF_TOKEN_SOCIO.NEXTVAL SECUENCIA
            into ln_codigo_token
		    FROM DUAL;
        exception when others then
        		pv_error:='-PK_SERVICIOS_WEB2.P_REGISTRO_CANAL_TOKEN_JURIDICAS- Error al tratar de obtener secuencial... ' || sqlerrm;
        return;
        
       END; 
            SELECT count(*)
            into ln_cantidad
		    FROM CONF_TOKEN_SOCIO
		    WHERE CODIGO_SOCIO_TITULAR = pn_codigo_socio_titular;
		   
		    select CODIGO_SOCIO 
		    INTO ln_codigo_socio 
		   from CAPTA_CUENTAS_TRANSA_APP_WEB 
		  where CODIGO_SOCIO_TITULAR =  pn_codigo_socio_titular
		 AND TIPO_USUARIO = 'A';
	 
	IF ln_cantidad > 0
	THEN
        UPDATE CONF_TOKEN_SOCIO
        SET CONF_TOKEN_SOCIO.ESTADO = 'D',
            CONF_TOKEN_SOCIO.FECHA_HASTA = TRUNC(SYSDATE)
        WHERE CODIGO_SOCIO = ln_codigo_socio
          AND ESTADO = 'A'
          AND CODIGO_SOCIO_TITULAR = pn_codigo_socio_titular;
	END IF;

        INSERT into COOPCREA.CONF_TOKEN_SOCIO (
        	CODIGO_CONF_TOKEN,
        	CODIGO_SOCIO,
            CODIGO_SOCIO_TITULAR,
            FECHA_HORA,
            CANAL_ENVIO,
            ESTADO,
            FECHA_HASTA,
            USUARIO,
            OBSERVACIONES
        ) VALUES (
            ln_codigo_token,
            ln_codigo_socio,
            pn_codigo_socio_titular,
            sysdate,
            pv_codigo_canal,
            'A',
            TO_DATE('31-12-2999', 'dd-mm-yyyy'),
            pv_usuario,
            pv_observacion
            );


    
EXCEPTION
          WHEN OTHERS THEN
              pv_error := 'ERROR GENERAL.. ' || sqlerrm;
    END P_REGISTRO_CANAL_TOKEN_JURIDICAS;


    --===================================================
    --===================================================