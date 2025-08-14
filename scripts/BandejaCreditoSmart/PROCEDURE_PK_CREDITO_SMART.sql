
	
-- Dentro del paquete PK_CREDITO_SMART (DECLARACION) agregar al ultimo el siguiente procedimiento.	
	
	
--===========================================================================
--Descripcion: Consulta solicitudes negadas en la precalificacion de credito smart
--=========================================================================== 

    PROCEDURE p_precalificacion_credito (Pd_fecha_inicial	in date, 
                                  		Pd_fecha_final		in date,
        								c_datos  			OUT ref_cursor,
        								pv_error 			OUT VARCHAR2);                                   
                             	
								

-- Dentro del paquete PK_CREDITO_SMART (BODY) agregar al ultimo el siguiente procedimiento.

--===========================================================================
--Descripcion: Consulta solicitudes negadas en la precalificacion de credito smart
--=========================================================================== 

    PROCEDURE p_precalificacion_credito (Pd_fecha_inicial	in date, 
                                  		Pd_fecha_final		in date,
        								c_datos  			OUT ref_cursor,
        								pv_error 			OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR 
        SELECT * 
        FROM AUDITORIA_CREDITOS_SMART_EN_REVISION 
		WHERE FECHA_CONSULTA  
		between 
		Pd_fecha_inicial and Pd_fecha_final;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de solicitudes negadas en la precalificacion de credito. ' || sqlerrm;
    END p_precalificacion_credito;
	
									