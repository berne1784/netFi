--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 01-MAYO-2023
-- Descripcion: Procedimiento para las preguntas aleatorias dentro del esquema COOPCREA
--------------------------------------------------------------------------------------

--/////////////////////////////////////////////////////////////////////////////////////////////////
--===========================================================================
--BODY DEL PAQUETE PK_CONTACT_CENTER_ALEATORIAS
--=========================================================================== 
--/////////////////////////////////////////////////////////////////////////////////////////////////


CREATE OR REPLACE PACKAGE COOPCREA.PK_CONTACT_CENTER_ALEATORIAS
AS
-- Package header
TYPE ref_cursor IS REF CURSOR;
--===========================================================================
--Descripcion: Verificar dias de bloqueo, si pasa de los 5 se desbloquea 
--=========================================================================== 
    PROCEDURE P_RESPUESTA_PREGUNTAS ( pn_id_pregunta     IN NUMBER,
								    pn_codigo_Socio		IN VARCHAR2,
    							pv_respuesta 		OUT VARCHAR2,
        						  pv_error 			OUT VARCHAR2);
        						 
--===========================================================================
--Descripcion: Respuesta de transferencias enviadas cualquier tipo
--=========================================================================== 
    PROCEDURE P_RESPUESTA_ENVIADAS ( pn_id_pregunta     IN NUMBER,
    							pn_codigo_Socio		IN VARCHAR2,
    							pv_respuesta 		OUT VARCHAR2,
        						  pv_error 			OUT VARCHAR2);          
        						 
--===========================================================================
--Descripcion: Respuesta de transferencias recibidas cualquier tipo
--=========================================================================== 
    PROCEDURE P_RESPUESTA_RECIBIDAS ( pn_id_pregunta     IN NUMBER,
    							pn_codigo_Socio		IN VARCHAR2,
    							pv_respuesta 		OUT VARCHAR2,
        						  pv_error 			OUT VARCHAR2);          		

--===========================================================================
--Descripcion: Respuesta de si tiene adelantos de un credito
--=========================================================================== 
    PROCEDURE P_ADELANTO_CREDITO ( pn_id_pregunta     IN NUMBER,
    							pn_codigo_Socio		IN VARCHAR2,
    							pv_respuesta 		OUT VARCHAR2,
        						  pv_error 			OUT VARCHAR2);         						 
			 		 
--===========================================================================
--Descripcion: Preguntas aleatorias para mostrar en el front
--=========================================================================== 
    PROCEDURE p_preguntas_aleatorias (
    									c_datos  			OUT ref_cursor,
        						  		pv_error 			OUT VARCHAR2);          						 
        						 
--===========================================================================
--Descripcion: Guardar respuestas de seguridad
--=========================================================================== 
PROCEDURE P_GUARDAR_RESPUESTASINO(pn_Idpregunta		NUMBER,
							    pn_codigoSocio		NUMBER,							    
								pv_respuestaI			VARCHAR2,
							    pv_respuestaG		VARCHAR2,
							    pn_codigoUsuario    NUMBER,
	        					pv_error 			OUT VARCHAR2);        						  	
      						 
END PK_CONTACT_CENTER_ALEATORIAS;

--/////////////////////////////////////////////////////////////////////////////////////////////////
--===========================================================================
--===========================================================================

--CUERPO DEL PAQUETE PK_CONTACT_CENTER_ALEATORIAS

--=========================================================================== 
--===========================================================================
--/////////////////////////////////////////////////////////////////////////////////////////////////

CREATE OR REPLACE PACKAGE BODY COOPCREA.PK_CONTACT_CENTER_ALEATORIAS
AS
-- Package body
--===========================================================================
--Descripcion: Respuesta de pregunta aleatoria 
--=========================================================================== 
    PROCEDURE P_RESPUESTA_PREGUNTAS ( pn_id_pregunta     IN NUMBER,
    							pn_codigo_Socio		IN VARCHAR2,
    							pv_respuesta 		OUT VARCHAR2,
        						  pv_error 			OUT VARCHAR2)        						
IS
 ln_count NUMBER:=0;
 ln_existe NUMBER:=0;
ln_codigoProducto NUMBER:=null;
ln_codigoTransaccion NUMBER:=null;
ln_codigoConcepto NUMBER:=null;

    BEGIN
	    
	    SELECT
			CODIGO_PRODUCTO, CODIGO_TRANSACCION, CODIGO_CONCEPTO INTO
			ln_codigoProducto, ln_codigoTransaccion, ln_codigoConcepto
		FROM
			COOPCREA.CONTACT_PREGUNTAS_SINO
		WHERE 
			ID_PREGUNTASINO = pn_id_pregunta;
			
       FOR C IN (
        SELECT * 
       FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs 
      WHERE CODIGO_SOCIO  = pn_codigo_Socio 
     and CODIGO_PRODUCTO  = '1' 
    AND CUEN_FECHA_CIERRE IS NULL
       ) LOOP
	       
			begin
		       SELECT count(*) INTO ln_count
		       FROM COOPCREA.CAPTA_TRANSACCIONES_TN 
		       WHERE CUEN_NUMERO_CUENTA = C.CUEN_NUMERO_CUENTA 
		       AND CODIGO_CONCEPTO = ln_codigoConcepto
		       AND CODIGO_PRODUCTO = ln_codigoProducto
		       AND CODIGO_TRANSACCION = ln_codigoTransaccion
				AND MOVI_FECHA_TRANSA BETWEEN SYSDATE - 30 AND SYSDATE 
				ORDER BY MOVI_FECHA_TRANSA desc;
			exception when OTHERS then
               pv_error:='Error al obtener respuesta de una de las preguntas aleatorias';
			end;
	       
			IF ln_count > 0 THEN 
				ln_existe:= ln_existe + 1;
			END IF;
		END LOOP;
       
		IF ln_existe > 0 THEN
			pv_respuesta:='SI';
		ELSE
			pv_respuesta:='NO';
		END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener respuesta de una de las preguntas aleatorias. ' || sqlerrm;
    END P_RESPUESTA_PREGUNTAS;   
   
--===========================================================================
--Descripcion: Respuesta de transferencias enviadas cualquier tipo
--=========================================================================== 
    PROCEDURE P_RESPUESTA_ENVIADAS ( pn_id_pregunta     IN NUMBER,
    							pn_codigo_Socio		IN VARCHAR2,
    							pv_respuesta 		OUT VARCHAR2,
        						  pv_error 			OUT VARCHAR2)        						
IS
 ln_count NUMBER:=0;
 ln_existe NUMBER:=0;

    BEGIN    	   
			
       FOR C IN (
        SELECT * 
       FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs 
      WHERE CODIGO_SOCIO  = pn_codigo_Socio 
     and CODIGO_PRODUCTO  = '1' 
    AND CUEN_FECHA_CIERRE IS NULL
       ) LOOP	       
			begin
		          SELECT COUNT(*) INTO ln_count FROM
				    ((SELECT * FROM COOPCREA.CAPTA_TRANSACCIONES_TN 
						       WHERE CODIGO_PRODUCTO = 1
						       AND CODIGO_TRANSACCION = 4 AND CODIGO_CONCEPTO = 2
						       AND CUEN_NUMERO_CUENTA = C.CUEN_NUMERO_CUENTA
						       AND MOVI_FECHA_TRANSA BETWEEN SYSDATE - 30 AND SYSDATE 
							)
				UNION all	
				 (SELECT * FROM COOPCREA.CAPTA_TRANSACCIONES_TN 
						       WHERE CODIGO_PRODUCTO = 1
						       AND CODIGO_TRANSACCION = 4 AND CODIGO_CONCEPTO = 177
						       AND CUEN_NUMERO_CUENTA = C.CUEN_NUMERO_CUENTA
						       AND MOVI_FECHA_TRANSA BETWEEN SYSDATE - 30 AND SYSDATE 
								)
				UNION ALL			
				 (SELECT * FROM COOPCREA.CAPTA_TRANSACCIONES_TN 
						       WHERE CODIGO_PRODUCTO = 1
						       AND CODIGO_TRANSACCION = 4 AND CODIGO_CONCEPTO = 4
						       AND CUEN_NUMERO_CUENTA = C.CUEN_NUMERO_CUENTA
						       AND MOVI_FECHA_TRANSA BETWEEN SYSDATE - 30 AND SYSDATE)); 
			exception when OTHERS then
               pv_error:='Error al obtener respuesta de una de las preguntas aleatorias';
			end;
	       
			IF ln_count > 0 THEN 
				ln_existe:= ln_existe + 1;
			END IF;
		END LOOP;
       
		IF ln_existe > 0 THEN
			pv_respuesta:='SI';
		ELSE
			pv_respuesta:='NO';
		END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener respuesta de una de las preguntas aleatorias. ' || sqlerrm;
    END P_RESPUESTA_ENVIADAS;    
   
--===========================================================================
--Descripcion: Respuesta de transferencias recibidas cualquier tipo
--=========================================================================== 
    PROCEDURE P_RESPUESTA_RECIBIDAS ( pn_id_pregunta     IN NUMBER,
    							pn_codigo_Socio		IN VARCHAR2,
    							pv_respuesta 		OUT VARCHAR2,
        						  pv_error 			OUT VARCHAR2)        						
IS
 ln_count NUMBER:=0;
 ln_existe NUMBER:=0;

    BEGIN    	   
			
       FOR C IN (
        SELECT * 
       FROM COOPCREA.CAPTA_CUENTAS_SOCIOS ccs 
      WHERE CODIGO_SOCIO  = pn_codigo_Socio 
     and CODIGO_PRODUCTO  = '1' 
    AND CUEN_FECHA_CIERRE IS NULL
       ) LOOP	       
			begin
		          SELECT COUNT(*) INTO ln_count FROM
				    ((SELECT * FROM COOPCREA.CAPTA_TRANSACCIONES_TN -- recibidas internas
						       WHERE CODIGO_PRODUCTO = 1
						       AND CODIGO_TRANSACCION = 3 AND CODIGO_CONCEPTO = 5
						       AND CUEN_NUMERO_CUENTA = C.CUEN_NUMERO_CUENTA
						       AND MOVI_FECHA_TRANSA BETWEEN SYSDATE - 30 AND SYSDATE
							)
					UNION all	
					 (SELECT * FROM COOPCREA.CAPTA_TRANSACCIONES_TN -- recibidas de banred
							       WHERE CODIGO_PRODUCTO = 1
							       AND CODIGO_TRANSACCION = 3 AND CODIGO_CONCEPTO = 147
							       AND CUEN_NUMERO_CUENTA = C.CUEN_NUMERO_CUENTA
							       AND MOVI_FECHA_TRANSA BETWEEN SYSDATE - 30 AND SYSDATE
									)
					UNION ALL			
					 (SELECT * FROM COOPCREA.CAPTA_TRANSACCIONES_TN  --recibidas spi
							       WHERE CODIGO_PRODUCTO = 1
							       AND CODIGO_TRANSACCION = 3 AND CODIGO_CONCEPTO = 27
							       AND CUEN_NUMERO_CUENTA = C.CUEN_NUMERO_CUENTA
							       AND MOVI_FECHA_TRANSA BETWEEN SYSDATE - 30 AND SYSDATE));  
			exception when OTHERS then
               pv_error:='Error al obtener respuesta de una de las preguntas aleatorias';
			end;
	       
			IF ln_count > 0 THEN 
				ln_existe:= ln_existe + 1;
			END IF;
		END LOOP;
       
		IF ln_existe > 0 THEN
			pv_respuesta:='SI';
		ELSE
			pv_respuesta:='NO';
		END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener respuesta de una de las preguntas aleatorias. ' || sqlerrm;
    END P_RESPUESTA_RECIBIDAS;    
   
--===========================================================================
--Descripcion: Respuesta de si tiene adelantos de un credito
--=========================================================================== 
    PROCEDURE P_ADELANTO_CREDITO ( pn_id_pregunta     IN NUMBER,
    							pn_codigo_Socio		IN VARCHAR2,
    							pv_respuesta 		OUT VARCHAR2,
        						  pv_error 			OUT VARCHAR2)       
IS
 ln_count NUMBER:=0;
 ln_existe NUMBER:=0;
 ln_existec NUMBER:=0;
 ln_numCredito NUMBER:=0;
 ln_valorPago NUMBER:=0;
Ln_CuotaPendiente        number:=0;
Ln_CuotasTotalPendientes number:=0;
Ld_FechaCuotaPendiente   date:=null;
Ld_FechaCuotas   NUMBER:=null;   
   
    BEGIN    	
	    
	    SELECT count(*) INTO ln_existec FROM COOPCREA.CRED_CREDITOS WHERE ESTADO_CRED = 'L' AND CODIGO_SOCIO = pn_codigo_Socio;
	   	
	   IF ln_existec > 0 THEN
	    
	   FOR D IN (
	        SELECT NUMERO_CREDITO 
	       FROM COOPCREA.CRED_CREDITOS WHERE 
	       CODIGO_SOCIO = pn_codigo_Socio
	       ) LOOP
		              
				BEGIN					
					
					SELECT nvl(MIN(ORDENCAL),0),nvl(MAX(ORDENCAL),0),nvl(MIN(FECFINCAL),NULL),
					(to_char(nvl(MIN(FECFINCAL),NULL), 'yyyymm')- to_char(SYSDATE, 'yyyymm'))
					into Ln_CuotaPendiente,Ln_CuotasTotalPendientes,Ld_FechaCuotaPendiente, Ld_FechaCuotas
				    FROM (
				        SELECT T.NUMERO_CREDITO,CODIGO_EMPRESA,ORDENCAL,
				        FECINICAL,FECFINCAL,SALDOCAL,CAPITALCAL,INTERESCAL,
				        INTERES_1,DIASINTCAL,FECHAINTCAL,MORACAL, 
				        DIASMORACAL,FECHAMORACAL,      
				        TOTALCAL, ESTADOCAL, ESTADO,GESTION_COBRO
				        from CRED_TABLA_AMORTIZA_VARIABLE T
				        WHERE NUMERO_CREDITO=D.NUMERO_CREDITO
				        AND ESTADOCAL='P'
				        AND CODIGO_EMPRESA=1
				    );
				   
				   IF Ln_CuotasTotalPendientes > 1 THEN
				   	IF Ld_FechaCuotas > 0 THEN
				   		ln_existe:= ln_existe + 1;
				   	END IF;
				   END IF;
				   
	           exception when OTHERS then
               pv_error:='Error al obtener adelantos de cuotas del credito';              
			end;	           
 	
			
			END LOOP;
		
		IF ln_existe > 0 THEN
			pv_respuesta:='SI';
		ELSE
			pv_respuesta:='NO';
		END IF;
		
	ELSE
			pv_respuesta:='NO';
		END IF;
       
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener adelantos de cuotas del credito. ' || sqlerrm;
    END P_ADELANTO_CREDITO;     

--===========================================================================
--Descripcion: Preguntas aleatorias para mostrar en el front
--=========================================================================== 
    PROCEDURE p_preguntas_aleatorias (c_datos  			OUT ref_cursor,
        						  		pv_error 			OUT VARCHAR2)        						
IS
    BEGIN
        OPEN c_datos FOR 
       SELECT *
		FROM (
		  SELECT *
		  FROM COOPCREA.CONTACT_PREGUNTAS_SINO
		  ORDER BY dbms_random.value()
		)
		WHERE rownum <= 5;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener preguntas aleatorias SI NO. ' || sqlerrm;
    END p_preguntas_aleatorias;   
   
--===========================================================================
--Descripcion: Guardar respuestas de seguridad
--=========================================================================== 
PROCEDURE P_GUARDAR_RESPUESTASINO(pn_Idpregunta		NUMBER,
							    pn_codigoSocio		NUMBER,							    
								pv_respuestaI			VARCHAR2,
							    pv_respuestaG		VARCHAR2,
							    pn_codigoUsuario    NUMBER,
	        					pv_error 			OUT VARCHAR2)
IS
BEGIN
	INSERT INTO COOPCREA.CONTACT_RESPUESTAS_SINO crs (ID_PREGUNTASINO,CODIGO_SOCIO, 
	RESPUESTA_INGRESEDA, RESPUESTA_GENERADA, FECHA_RESPUESTA, CODIGO_EMPRESA, CODIGO_USUARIO)
		values(pn_Idpregunta,
		pn_codigoSocio,
		pv_respuestaI,
		pv_respuestaG,
		sysdate,
		1,
	    pn_codigoUsuario);
	 exception when others then
        pv_error:='Error al momento de guardar respuesta de seguridad (CONTACT_RESPUESTAS_SINO )' || sqlerrm;
        return;    	 
     
END P_GUARDAR_RESPUESTASINO;   
   
END PK_CONTACT_CENTER_ALEATORIAS;