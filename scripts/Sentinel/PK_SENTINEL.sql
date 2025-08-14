
--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 09-MAYO-2023
-- Descripcion: Nuevo procedimiento para consumo de Sentinel 
--------------------------------------------------------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
                                DECLARACION DEL PAQUETE
*--------------------------------------------------------------------------------------------------------------------------*/


CREATE OR REPLACE PACKAGE COOPCREA.PK_SENTINEL
AS
-- Package header
TYPE ref_cursor IS REF CURSOR;

--===========================================================================
--Descripcion: Datos para json de sentinel
--=========================================================================== 
    PROCEDURE p_datos_sentinel(  pn_codigoSocio		IN NUMBER,
    									c_datos  			OUT ref_cursor,
        						  		pv_error 			OUT VARCHAR2);       

END PK_SENTINEL;


/*--------------------------------------------------------------------------------------------------------------------------
                                CUERPO DEL PAQUETE
*--------------------------------------------------------------------------------------------------------------------------*/


CREATE OR REPLACE PACKAGE BODY COOPCREA.PK_SENTINEL
AS
-- Package body

--===========================================================================
--Descripcion: Datos para json de sentinel
--=========================================================================== 
    PROCEDURE p_datos_sentinel (  pn_codigoSocio		IN NUMBER,
    									c_datos  			OUT ref_cursor,
        						  		pv_error 			OUT VARCHAR2) 
IS
    BEGIN
        OPEN c_datos FOR 
       select b."'INGRESOS'" total_ingreso, b."'ACTIVOS'" - b."'PASIVOS'" patrimonio,
		(select CODIGO_INDUSTRIA_NIVEL1 from 
		(select t.CODIGO_INDUSTRIA_NIVEL1 
		from coopcrea.socios_trabajo_principal t 
		where t.codigo_socio = a.codigo_socio 
		order by t.fecha_ingreso desc) where rownum = 1) cod_act_economica,
		(SELECT CODIGO_PAIS FROM SIFV_PAIS sp WHERE CODIGO_PAIS = (SELECT REPLACE(lpad(MCLI_LUGNACI,2), '0', '') from coopcrea.socios a WHERE CODIGO_SOCIO = b.CODIGO_SOCIO)) CODIGO_PAIS,
		A.SING_TIPOPERSONA TIPO_PERSONA,
		(case WHEN (select COUNT(*) 
		from coopcrea.PERS_EXPUESTAS_POLITICA 
		WHERE CEDULA_RUC = (SELECT s.MCLI_NUMERO_ID FROM COOPCREA.SOCIOS s WHERE s.CODIGO_SOCIO = b.CODIGO_SOCIO))> 0 THEN 'S' ELSE 'N' END) PEPS
		from coopcrea.socios a left join coopcrea.VW_SOCIOS_INFOECONOMICA b ON a.codigo_socio = b.CODIGO_SOCIO 
		where a.SING_TIPOPERSONA in (1,2)
		AND b.CODIGO_SOCIO = pn_codigoSocio;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener datos para json sentinel. ' || sqlerrm;
    END p_datos_sentinel;           						  		
        						  	
END PK_SENTINEL;
