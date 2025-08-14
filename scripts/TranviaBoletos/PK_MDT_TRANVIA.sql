
-------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 31-OCTUBRE-2022
-- Cambios: Se modifica el select para los datos del tranvia
-------------------------------------------------------------------------------
								
/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_TRANVIA
*									DECLARACION									
*---------------------------------------------------------------------------------*/
/*
* REMPLAZAR TODA LA DECLARACION
*/
	

CREATE OR REPLACE PACKAGE MDT_PAGOSERVICIOS.PK_MDT_TRANVIA
AS
-- Package header
 TYPE ref_cursor IS REF CURSOR;

  --===================================================================================================
 --Descripcion: Grabar en tabla de TRANVIA
 --===================================================================================================

  PROCEDURE P_TRANVIA_PAGOS_ERROR_LOGS(
							   PV_CODIGO_SECUENCIA                 IN NUMBER,
                               PV_TIPO_SERVICIO                    IN VARCHAR2,
                               PV_CODIGO_SERVICIO                  IN VARCHAR2,
                               PV_TRAMA	                  		   IN VARCHAR2,
                               PV_ERROR_LOG                        IN VARCHAR2,
                               PV_PROCEDIMIENTO                    IN VARCHAR2,
                               PV_ERROR                            out varchar2);
  --===================================================================================================
 --Descripcion: Grabar en tabla de TRANVIA
 --===================================================================================================
 PROCEDURE P_GUARDA_BOLETO_TRANVIA( 
							   CODIGO_TRANVIA_MUNICIPIO 	    IN VARCHAR2,
							   CODIGO_TRANVIA_IFI 				IN VARCHAR2,
 							   PN_NUMERO_TICKET					IN NUMBER,
 							   PN_TOTAL							IN NUMBER,
 							   PB_ESTADO 						IN VARCHAR2,
 							   PV_DATA 							IN VARCHAR2,
 							   TRAMA_TICKETS 					IN VARCHAR2,
 							   PD_FECHA_HORA_REGISTRO         	IN VARCHAR2,
                               PD_FECHA_HORA_INICIO_VIGENCIA  	IN VARCHAR2,                               
                               PD_FECHA_HORA_FIN_VIGENCIA       IN VARCHAR2,
                               PV_TRAMA_QR					    IN VARCHAR2,
                               PV_MENSAJE 						IN VARCHAR2,
                               PN_CODIGO_SOCIO   				IN NUMBER,                               
                               PN_NUMERO_TRANSCACCION			IN NUMBER, 
                               PV_CODIGO_TRANVIA_MUNICIPIO_TICKET IN VARCHAR2,
                               PV_ERROR             			out varchar2,
                               PN_ID                             out NUMBER); 

 --===================================================================================================
 --Descripcion: Conciliacion Tranvia
 --=================================================================================================== 
 
   PROCEDURE P_CONSULTA_PAGOS_TRANVIA(pd_fecha    in varchar2,                                           
                                      C_CABECERA  out ref_cursor,
                                      C_DETALLE   out ref_cursor,
                                      pv_error    out  varchar2);
                                    
  --===================================================================================================
 --Descripcion: Grabar consulta realizada al tranvia
 --===================================================================================================
 
 PROCEDURE P_GUARDA_DET_BOLETO_TRANVIA(
 							   PN_ID_TARIFA 	        IN NUMBER,
							   PN_VALOR_UNITARIO 	    IN NUMBER,
 							   PN_VALOR_TOTAL	        IN NUMBER,
 							   PN_CANTIDAD	            IN NUMBER,
                               PN_DESCRIPCION	        IN VARCHAR2,
                               PN_ID_COMPRA_BOLETOS	    IN NUMBER,
                               PV_ERROR                 out varchar2);
                                                
--=================================================================================================== 
 --Descripcion: lista tramas del tranvia
--=================================================================================================== 

PROCEDURE P_LISTAR_TRANVIA(                             
                               PN_CODIGO_SOCIO      IN NUMBER,
                               PN_FLAG      		IN NUMBER,
                               Respuesta_cursor 	out ref_cursor,
                               Pv_error             out varchar2
                          );      

--=================================================================================================== 
 --Descripcion: Verificar fecha de conciiacion 
--=================================================================================================== 

PROCEDURE P_VERIFICAR_FECHA( pn_fechaConci      IN varchar2,
                            Pn_NumeroDias         out number,
                            Pv_error             out varchar2
                          );                          
END PK_MDT_TRANVIA;


	
/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_TRANVIA
*									CUERPO									
*---------------------------------------------------------------------------------*/
/*
* REMPLAZAR TODA EL CUERPO
*/


CREATE OR REPLACE PACKAGE BODY MDT_PAGOSERVICIOS.PK_MDT_TRANVIA
AS
	-- Package body


--=============================================================================

--Descripcion: Tabla de Logs
--=============================================================================

  PROCEDURE P_TRANVIA_PAGOS_ERROR_LOGS(
							   PV_CODIGO_SECUENCIA                 IN NUMBER,
                               PV_TIPO_SERVICIO                    IN VARCHAR2,
                               PV_CODIGO_SERVICIO                  IN VARCHAR2,
                               PV_TRAMA	                  		   IN VARCHAR2,
                               PV_ERROR_LOG                        IN VARCHAR2,
                               PV_PROCEDIMIENTO                    IN VARCHAR2,
                               PV_ERROR                            out VARCHAR2)
  IS
  BEGIN
         INSERT INTO MDT_PAGOSERVICIOS.MDT_PAGOS_ERROR_LOGS
		(CODIGO_SECUENCIA ,TRAMA,TIPO_SERVICIO, CODIGO_SERVICIO, ERROR_LOG, FECHA_SISTEMA, PROCEDIMIENTO)
		VALUES(PV_CODIGO_SECUENCIA,PV_TRAMA,PV_TIPO_SERVICIO, PV_CODIGO_SERVICIO, PV_ERROR_LOG, TO_CHAR(sysdate ,'yyyy-mm-dd HH24:MI:SS') , PV_PROCEDIMIENTO);  
	
		UPDATE MDT_PAGOSERVICIOS.MDT_TRANVIA_COMPRA_BOLETOS 
		SET ESTADO_SONDA='0'
		WHERE CODIGO_MOVIMIENTO = PV_CODIGO_SECUENCIA;
	
  		EXCEPTION WHEN OTHERS THEN
     	 pv_error:='-PK_TRANVIA.P_GUARDA_ERROR_LOGS_TRANVIA- Error al tratar de guardardatos para tranvia. ' || sqlerrm;
END P_TRANVIA_PAGOS_ERROR_LOGS;

--=============================================================================

--Descripcion: Grabar en tabla de Tranvia
--=============================================================================

  PROCEDURE P_GUARDA_BOLETO_TRANVIA(
                               CODIGO_TRANVIA_MUNICIPIO         IN VARCHAR2,
                               CODIGO_TRANVIA_IFI               IN VARCHAR2,
                               PN_NUMERO_TICKET                 IN NUMBER,
                               PN_TOTAL                         IN NUMBER,
                               PB_ESTADO                        IN VARCHAR2,
                               PV_DATA                          IN VARCHAR2,
                               TRAMA_TICKETS                    IN VARCHAR2,
                               PD_FECHA_HORA_REGISTRO           IN VARCHAR2,
                               PD_FECHA_HORA_INICIO_VIGENCIA    IN VARCHAR2,
                               PD_FECHA_HORA_FIN_VIGENCIA       IN VARCHAR2,
                               PV_TRAMA_QR                      IN VARCHAR2,
                               PV_MENSAJE                       IN VARCHAR2,
                               PN_CODIGO_SOCIO                  IN NUMBER,
                               PN_NUMERO_TRANSCACCION           IN NUMBER,
                               PV_CODIGO_TRANVIA_MUNICIPIO_TICKET IN VARCHAR2,
                               PV_ERROR                          out varchar2,
                               PN_ID                             out NUMBER)
  IS
  BEGIN
          INSERT INTO MDT_PAGOSERVICIOS.MDT_TRANVIA_COMPRA_BOLETOS
          ( 
          CODIGO_TRANVIA_MUNICIPIO_TICKET,
          TRAMA_TICKETS,
          CODIGO_TRANVIA_MUNICIPIO,
          CODIGO_TRANVIA_IFI,
          CODIGO_SOCIO,
          ESTADO_SONDA,
          ESTADO,
          CODIGO_MOVIMIENTO,
          FECHA_SISTEMA,
          TRAMA,
          TOTAL_BOLETOS,
          TOTAL_PAGO,
          FECHA_HORA_REGISTRO_TRANVIA,
          FECHA_HORA_INICIO_VIGENCIA_TRANVIA,
          FECHA_HORA_FIN_VIGENCIA_TRANVIA,
          TRAMA_QR,
          MENSAJE)
          VALUES(PV_CODIGO_TRANVIA_MUNICIPIO_TICKET,
          TRAMA_TICKETS,
          CODIGO_TRANVIA_MUNICIPIO,
          CODIGO_TRANVIA_IFI,
          PN_CODIGO_SOCIO, PB_ESTADO ,
          '1',
          PN_NUMERO_TRANSCACCION,
          sysdate ,
          PV_DATA, PN_NUMERO_TICKET,
          PN_TOTAL,
          TO_DATE(PD_FECHA_HORA_REGISTRO,'yyyy-mm-dd HH24:MI:SS'),
          TO_DATE(PD_FECHA_HORA_INICIO_VIGENCIA,'yyyy-mm-dd HH24:MI:SS'),
          TO_DATE(PD_FECHA_HORA_FIN_VIGENCIA,'yyyy-mm-dd HH24:MI:SS'),
          PV_TRAMA_QR,PV_MENSAJE )
          returning ID_COMPRA into PN_ID;
  		EXCEPTION WHEN OTHERS THEN
  		  PN_ID := 0;
     	 pv_error:='-PK_TRANVIA.P_GUARDA_BOLETO_TRANVIA- Error al tratar de guardardatos para tranvia. ' || sqlerrm;
      	return;
END P_GUARDA_BOLETO_TRANVIA;

--Descripcion: Grabar consulta realizada al tranvia conciliacion detalle
--=============================================================================

PROCEDURE P_GUARDA_DET_BOLETO_TRANVIA(
							   PN_ID_TARIFA                 IN NUMBER,
							   PN_VALOR_UNITARIO        IN NUMBER,
                               PN_VALOR_TOTAL               IN NUMBER,
                               PN_CANTIDAD              IN NUMBER,
                               PN_DESCRIPCION           IN VARCHAR2,
                               PN_ID_COMPRA_BOLETOS         IN NUMBER,
                               PV_ERROR                 out varchar2)
  IS
  BEGIN
          INSERT INTO MDT_PAGOSERVICIOS.MDT_TRANVIA_DET_COMPRA_BOLETOS
          ( ID_TARIFA,
      VALOR_UNITARIO,
      VALOR_TOTAL,
          CANTIDAD,
      DESCRIPCION,
          ID_COMPRA_BOLETOS)
          VALUES(PN_ID_TARIFA,
      PN_VALOR_UNITARIO,
      PN_VALOR_TOTAL,
          PN_CANTIDAD,
      PN_DESCRIPCION,
          PN_ID_COMPRA_BOLETOS);

  EXCEPTION WHEN OTHERS THEN
      pv_error:='-PK_TRANVIA.P_GUARDA_DET_BOLETO_TRANVIA- Error al tratar de guardar datos para tranvia. ' || sqlerrm;
      return;
  END P_GUARDA_DET_BOLETO_TRANVIA;

 --Descripcion: LIstar consulta realizada al tranvia MOVIL
--=============================================================================
  PROCEDURE P_LISTAR_TRANVIA(
                               PN_CODIGO_SOCIO      IN NUMBER,
                               PN_FLAG                  IN NUMBER ,
                               Respuesta_cursor         out ref_cursor,
                               Pv_error             out varchar2)
  IS
  BEGIN

          IF PN_FLAG = 1 then
                  OPEN Respuesta_cursor for
                   SELECT ESTADO_SONDA,ESTADO ,CODIGO_MOVIMIENTO,CODIGO_TRANVIA_MUNICIPIO_TICKET ,TRAMA,TOTAL_BOLETOS,TOTAL_PAGO,FECHA_HORA_REGISTRO_TRANVIA ,FECHA_HORA_INICIO_VIGENCIA_TRANVIA ,FECHA_HORA_FIN_VIGENCIA_TRANVIA,TRAMA_QR,MENSAJE, TRAMA_TICKETS
                           FROM MDT_PAGOSERVICIOS.MDT_TRANVIA_COMPRA_BOLETOS
                           WHERE
                           CODIGO_SOCIO = PN_CODIGO_SOCIO  AND
                           ESTADO  = 1 AND
                           TO_DATE(FECHA_HORA_FIN_VIGENCIA_TRANVIA ,'dd-mm-yyyy HH24:MI')  > TO_DATE(sysdate,'dd-mm-yyyy HH24:MI')
                           OR
                           TO_CHAR(sysdate,'dd-mm-yyyy HH24:MI:SS')
                           BETWEEN TO_CHAR(TRUNC(FECHA_SISTEMA),'dd-mm-yyyy HH24:MI') AND TO_CHAR(FECHA_HORA_FIN_VIGENCIA_TRANVIA ,'dd-mm-yyyy HH24:MI') 
                           ORDER BY FECHA_HORA_INICIO_VIGENCIA_TRANVIA ASC;

                 RETURN;
          END IF;

         IF PN_FLAG = 2 then
                  OPEN Respuesta_cursor for
                    SELECT ESTADO_SONDA,ESTADO ,CODIGO_MOVIMIENTO,CODIGO_TRANVIA_MUNICIPIO_TICKET ,TRAMA,TOTAL_BOLETOS,TOTAL_PAGO,FECHA_HORA_REGISTRO_TRANVIA ,FECHA_HORA_INICIO_VIGENCIA_TRANVIA ,FECHA_HORA_FIN_VIGENCIA_TRANVIA,TRAMA_QR,MENSAJE , TRAMA_TICKETS
                                FROM MDT_PAGOSERVICIOS.MDT_TRANVIA_COMPRA_BOLETOS
                                WHERE
                                CODIGO_SOCIO = PN_CODIGO_SOCIO  AND
                                ESTADO  = 1  AND
                                TO_CHAR(sysdate,'dd-mm-yyyy HH24:MI:SS') > TO_CHAR(FECHA_HORA_FIN_VIGENCIA_TRANVIA ,'dd-mm-yyyy HH24:MI:SS') 
                                ORDER BY FECHA_HORA_INICIO_VIGENCIA_TRANVIA DESC ;

                 RETURN;
          END IF;

  EXCEPTION WHEN OTHERS THEN
      pv_error:='-PK_TRANVIA.P_GUARDA_BOLETO_TRANVIA- Error al tratar de guardardatos para tranvia. ' || sqlerrm;
      return;
 END P_LISTAR_TRANVIA;

--=============================================================================
--Descripcion: Conciliacion Tranvia
--=============================================================================

    PROCEDURE P_CONSULTA_PAGOS_TRANVIA(pd_fecha         in varchar2,
                                       C_CABECERA       out ref_cursor,
                                       C_DETALLE        out ref_cursor,
                                       pv_error         out  varchar2)
  IS
  	fechaingreso number := 0;
	fechainicio varchar2(15) := '';
	fechafin varchar2(15) := '';
  BEGIN
	  
	  select count(fsf.fecha_laboral) INTO fechaingreso from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fsf 
                where trunc(fsf.fecha_laboral) = pd_fecha;

IF fechaingreso = 0 then               
      OPEN C_CABECERA FOR
       select b.ID_COMPRA, b.CODIGO_TRANVIA_MUNICIPIO, a.FECHA_REGISTRO, c.MCLI_NOMBRES, c.mcli_apellido_pat || ' ' || c.mcli_apellido_mat apellido,c.MCLI_NUMERO_ID, c.EMAIL,
		(select nc.numero celular
		                                   from coopcrea.socios_numeros_cel nc
		                                   where nc.codigo_socio = c.codigo_socio
		                                   and nc.num_reg=1) celular ,
		        (select so.mcli_telefonos telefono
		         from COOPCREA.socios_direcciones so
		         where so.codigo_socio = c.codigo_socio
		        and so.fecha_ingreso =(select max(fecha_ingreso)
		         from COOPCREA.SOCIOS_DIRECCIONES
		        where codigo_socio=so.codigo_socio)
		         and so.num_registro = (select max(num_registro)
		         from COOPCREA.SOCIOS_DIRECCIONES
		        where codigo_socio=so.codigo_socio)) telefono,
		        (select so.mcli_calle_prin || ' ' || so.mcli_calle_secu || ' ' || so.mcli_numerocasa direccion
		                                    from COOPCREA.socios_direcciones so
		                                    where so.codigo_socio = c.codigo_socio
		                                    and so.fecha_ingreso =(select max(fecha_ingreso)
		                                                           from COOPCREA.SOCIOS_DIRECCIONES
		                                                           where codigo_socio=so.codigo_socio)
		                                    and so.num_registro = (select max(num_registro)
		                                                           from COOPCREA.SOCIOS_DIRECCIONES
			 where codigo_socio=so.codigo_socio))direccion,
			 		a.ESTADO, a.TOTAL_PAGAR, a.CUENTA_DEBITO, d.CUEN_NOMBRE  
		from mdt_pagoservicios.MDT_TRANSA_RECAUDACION a
		left join mdt_pagoservicios.mdt_tranvia_compra_boletos b on a.SECUENCIA_ENTIDAD = b.codigo_tranvia_ifi
		left join COOPCREA.SOCIOS c on a.CODIGO_SOCIO  = c.CODIGO_SOCIO 
		left join COOPCREA.CAPTA_CUENTAS_SOCIOS d on a.CUENTA_DEBITO = d.CUEN_NUMERO_CUENTA AND d.CODIGO_PRODUCTO = 1
		where a.ID_ENTIDAD = 104
		AND trunc(a.FECHA_REGISTRO) = TO_DATE(pd_fecha, 'dd/mm/yyyy') ;

      OPEN C_DETALLE FOR
        SELECT tc.CODIGO_TRANVIA_MUNICIPIO, mtdcb.*
        FROM MDT_PAGOSERVICIOS.MDT_TRANVIA_COMPRA_BOLETOS tc, MDT_PAGOSERVICIOS.MDT_TRANVIA_DET_COMPRA_BOLETOS mtdcb
        WHERE tc.ID_COMPRA = mtdcb.ID_COMPRA_BOLETOS
        AND TRUNC(tc.FECHA_SISTEMA) = TRUNC(to_date(pd_fecha,'dd/mm/yyyy'));

  ELSE
       	select to_char(min(fsf.fecha),'dd/mm/yyyy'), to_char(max(fsf.FECHA),'dd/mm/yyyy') INTO fechainicio, fechafin from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fsf 
                where trunc(fsf.fecha_laboral) =to_date(pd_fecha, 'dd/mm/yyyy');
                
    OPEN C_CABECERA FOR
        select b.ID_COMPRA, b.CODIGO_TRANVIA_MUNICIPIO, a.FECHA_REGISTRO, c.MCLI_NOMBRES, c.mcli_apellido_pat || ' ' || c.mcli_apellido_mat apellido,c.MCLI_NUMERO_ID, c.EMAIL,
		(select nc.numero celular
		                                   from coopcrea.socios_numeros_cel nc
		                                   where nc.codigo_socio = c.codigo_socio
		                                   and nc.num_reg=1) celular ,
		        (select so.mcli_telefonos telefono
		         from COOPCREA.socios_direcciones so
		         where so.codigo_socio = c.codigo_socio
		        and so.fecha_ingreso =(select max(fecha_ingreso)
		         from COOPCREA.SOCIOS_DIRECCIONES
		        where codigo_socio=so.codigo_socio)
		         and so.num_registro = (select max(num_registro)
		         from COOPCREA.SOCIOS_DIRECCIONES
		        where codigo_socio=so.codigo_socio)) telefono,
		        (select so.mcli_calle_prin || ' ' || so.mcli_calle_secu || ' ' || so.mcli_numerocasa direccion
		                                    from COOPCREA.socios_direcciones so
		                                    where so.codigo_socio = c.codigo_socio
		                                    and so.fecha_ingreso =(select max(fecha_ingreso)
		                                                           from COOPCREA.SOCIOS_DIRECCIONES
		                                                           where codigo_socio=so.codigo_socio)
		                                    and so.num_registro = (select max(num_registro)
		                                                           from COOPCREA.SOCIOS_DIRECCIONES
			 where codigo_socio=so.codigo_socio))direccion,
			 		a.ESTADO, a.TOTAL_PAGAR, a.CUENTA_DEBITO, d.CUEN_NOMBRE  
		from mdt_pagoservicios.MDT_TRANSA_RECAUDACION a
		left join mdt_pagoservicios.mdt_tranvia_compra_boletos b on a.SECUENCIA_ENTIDAD = b.codigo_tranvia_ifi
		left join COOPCREA.SOCIOS c on a.CODIGO_SOCIO  = c.CODIGO_SOCIO 
		left join COOPCREA.CAPTA_CUENTAS_SOCIOS d on a.CUENTA_DEBITO = d.CUEN_NUMERO_CUENTA AND d.CODIGO_PRODUCTO = 1
		where a.ID_ENTIDAD = 104
		AND trunc(a.FECHA_REGISTRO) BETWEEN trunc(to_date(fechainicio,'dd/mm/yyyy')) AND trunc(to_date(pd_fecha,'dd/mm/yyyy')) ;

      OPEN C_DETALLE FOR
        SELECT tc.CODIGO_TRANVIA_MUNICIPIO, mtdcb.*
        FROM MDT_PAGOSERVICIOS.MDT_TRANVIA_COMPRA_BOLETOS tc, MDT_PAGOSERVICIOS.MDT_TRANVIA_DET_COMPRA_BOLETOS mtdcb
        WHERE tc.ID_COMPRA = mtdcb.ID_COMPRA_BOLETOS
        AND TRUNC(tc.FECHA_SISTEMA) BETWEEN trunc(to_date(fechainicio,'dd/mm/yyyy')) AND trunc(to_date(pd_fecha,'dd/mm/yyyy')) ;
       
   END IF;
       
       
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error en P_CONSULTA_PAGOS_TRANVIA al momento de obtener las transacciones.' || sqlerrm;

  END P_CONSULTA_PAGOS_TRANVIA;

--=================================================================================================== 
 --Descripcion: Verificar fecha de conciiacion 
--=================================================================================================== 

PROCEDURE P_VERIFICAR_FECHA( pn_fechaConci      IN varchar2,
                             Pn_NumeroDias         out number,
                             Pv_error             out varchar2
                          )
 IS
 BEGIN
  select count(*) INTO Pn_NumeroDias
 from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fsf 
                where trunc(fsf.fecha) = pn_fechaConci;
 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error en P_CONSULTA_PAGOS_TRANVIA al momento de obtener las transacciones.' || sqlerrm;

  END P_VERIFICAR_FECHA;
  
  
END PK_MDT_TRANVIA;