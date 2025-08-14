
--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 19-AGOSTO-2022
-- Descripcion: Se crea un paquete nuevo para el pago de BanRed
--------------------------------------------------------------------------------

--PREREQUISITO:
-- GRANT DESDE EL ESQUEMA COOPCREA PARA MDT_PAGOSERVICIOS
GRANT SELECT ON secuencia3 TO MDT_PAGOSERVICIOS;
GRANT SELECT ON CONF_TRANSACCIONES_TN TO MDT_PAGOSERVICIOS;
GRANT SELECT ON CONF_CODIGO_CONCEPTOS_TRAN_TN TO MDT_PAGOSERVICIOS;
GRANT SELECT ON CAPTA_TRAMAS_TRANSFER_IN_OUT TO MDT_PAGOSERVICIOS;
GRANT SELECT ON conf_productos TO MDT_PAGOSERVICIOS;
GRANT SELECT ON SOCIOS_SERVICIOS_CONTRATADOS TO MDT_PAGOSERVICIOS;
GRANT SELECT ON SOCIOS_DET_SERV_CONTRATADOS TO MDT_PAGOSERVICIOS;
GRANT SELECT ON capta_cuentas_socios TO MDT_PAGOSERVICIOS;
GRANT SELECT ON CAPTA_TRANSACCIONES_TN TO MDT_PAGOSERVICIOS;
GRANT SELECT ON socios TO MDT_PAGOSERVICIOS;
GRANT SELECT ON con_bancos_sec TO MDT_PAGOSERVICIOS;

GRANT EXECUTE ON PK_GENERA_MOVIMIENTOS.P_TRANSACCION TO MDT_PAGOSERVICIOS;
GRANT EXECUTE ON PK_TRANSFERENCIA_WEB TO MDT_PAGOSERVICIOS;

GRANT EXECUTE ON P_VALIDA_ERENCIA_WEB.P_SOCIOS_CLIENTES_CUENTAS TO MDT_PAGOSERVICIOS;
GRANT EXECUTE ON P_VALIDA_CEDULA_RUC TO MDT_PAGOSERVICIOS;
GRANT EXECUTE ON p_cambia_estado_cta TO MDT_PAGOSERVICIOS;
GRANT EXECUTE ON f_valida_email TO MDT_PAGOSERVICIOS;

--=========================================================================================================================================================================================================================================================
--
-- DECLARACION MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO
--
--=========================================================================================================================================================================================================================================================

CREATE OR REPLACE PACKAGE MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO
IS
TYPE ref_cursor IS REF CURSOR;
--===========================================================================
--===========================================================================     
    FUNCTION GET_FECHA_CONTABLE (PN_ENTIDAD  in NUMBER,
                                 PD_FECHA_ACTUAL DATE DEFAULT SYSDATE) RETURN DATE;
--===========================================================================
--===========================================================================                                 
    FUNCTION GET_FECHA_CONCILIACION (PD_FECHA_CONTABLE IN DATE) RETURN DATE;
   
--===========================================================================
--===========================================================================       
    PROCEDURE P_INFO_CONTA(PN_ENTIDAD         in number, 
                             PN_CANAL           IN NUMBER,
                             PN_COD_PRODUCTO    IN NUMBER,
                             PN_COD_TRANSACCION IN NUMBER,
                             C_DATOS            out ref_cursor,
                             pv_error           out  varchar2);
--===========================================================================
--===========================================================================                              
    PROCEDURE P_COMPLETATRANS ( Pn_CodigoEmpresa       in Number,
                                Pn_ActividadFinanciera in Number,
                                Pn_TipoCliente         in Number,
                                Pn_Producto            in Number,
                                Pn_Moneda              in Number,
                                Pn_CodigoConcepto      in Number,
                                Pv_Cuenta              in Varchar2,
                                Pv_Cedula              in Varchar2,
                                Pn_CodigoTrx           in Number,
                                Pv_NumeroCmpte         in Varchar2,
                                Pn_ValorEfectivo       in Number,
                                Pn_ValorCheque         in Number,
                                Pv_Observaciones       in Varchar2,
                                Pn_CodigoSucursal      in Number,
                                Pn_CodigoAgencia       in Number,
                                Pv_Maquina             in Varchar2,
                                Pn_CodigoUsuario       in Number,
                                Pn_NumeroTrx           out Number,
                                Pv_CodigoError         out Varchar2,
                                Pn_SucursalSocio       in Number,
                                pn_gennum              in number--0 genera cualquier otro no
                            );

--===========================================================================
--=========================================================================== 
                           
    PROCEDURE P_VALIDA_CUPO_PD (PN_CODIGO_SOCIO          IN NUMBER,
	                              PN_CODIGO_PRODUCTO       IN NUMBER,
	                              PN_NUMERO_CUENTA         IN NUMBER,
	                              PN_MONEDA                IN  NUMBER,
	                              PN_VALOR_TRANSF          IN NUMBER,
	                              Pv_CodigoError           out Varchar2);
--===========================================================================
--=========================================================================== 	                            
	PROCEDURE P_VALIDA_TRS_CONSULTA (Pv_Numero_Identificacion in varchar2,
									                   Pv_Numero_Cuenta in varchar2,
                                     Pv_nombre_socio out varchar2,
                                     Pv_error out varchar2);
--===========================================================================
--===========================================================================     
    PROCEDURE P_TRANSFERENCIAS_INGRESO (PV_CED_REC IN varchar2,
                                      PN_CODIGO_PRODUCTO       IN NUMBER,
                                      PN_NUM_CUENTA_D          IN varchar2,
                                      PN_VALOR_TRANSF          IN NUMBER,
                                      
                                      PN_COD_USUARIO           in NUMBER default 3,
                                      PN_MONEDA                IN NUMBER default 1,
                                      
                                      PV_CED_ORD               in varchar2,
                                      Pv_CTA_ORD               in Varchar2,
                                      Pv_NOM_ORD               in Varchar2,
                                      PV_BANCO_ORD             in Varchar2,
                                      Pv_TIPO_CTA_ORD          in Varchar2,
                                      
                                      PV_CANAL                 IN VARCHAR2,
                                      
                                      PV_FECHA_CONTABLE        IN VARCHAR2,
                                      PV_TxId                  IN VARCHAR2 default '.',
                                      Pv_nombre_socio          out varchar2,
                                      PN_NUMERO_TRANSACCION    out varchar2,
                                      Pv_error                 out varchar2);
--===========================================================================
--===========================================================================                                       
                                      
    PROCEDURE P_TRANSFERENCIAS_INGRESO_REV (PV_CED_REC               IN varchar2,
                                            PN_CODIGO_PRODUCTO       IN NUMBER,
                                            PN_NUM_CUENTA_D          IN varchar2,
                                            PN_VALOR_TRANSF          IN NUMBER,
                                          
                                            PN_COD_USUARIO           in NUMBER default 3,
                                            PN_MONEDA                IN NUMBER default 1,
                                          
                                            PV_CED_ORD               in varchar2,
                                            Pv_CTA_ORD               in Varchar2,
                                            Pv_NOM_ORD               in Varchar2,
                                            PV_BANCO_ORD             in Varchar2,
                                            Pv_TIPO_CTA_ORD          in Varchar2,
                                          
                                            PV_CANAL                 IN VARCHAR2,
                                            
                                            PV_FECHA_CONTABLE        IN VARCHAR2,
                                            PV_TxId                  IN VARCHAR2 default '.',
                                            PN_NUMERO_TRANSACCION    out varchar2,
                                            Pv_error                 out varchar2);                                     
--===========================================================================
--===========================================================================                                         
    PROCEDURE P_TRANSFERENCIAS_EGRESO(PV_NUM_IDENTIFICACION IN varchar2,
                                    PN_CODIGO_PRODUCTO    IN NUMBER,
                                    PN_MONEDA             IN NUMBER,
                                    PN_NUM_CUENTA_O       IN varchar2,
                                    PN_VALOR_TRANSF       IN NUMBER,
                                    PV_OBSERVACION        in Varchar2,
                                    
                                    pv_ceduladestino      in varchar2,
                                    Pv_transcuenta        in Varchar2,
                                    Pv_transduenio        in Varchar2,
                                    Pn_transbanco         in Varchar2,
                                    Pv_transtipcue        in Varchar2,
                                    
                                    PN_COD_USUARIO        in NUMBER default 3,
                                    PV_TxId               IN VARCHAR2 default '.',
                                    PV_CANAL              IN VARCHAR2,   
                                    PV_IP_ORD             IN VARCHAR2,
                                    
                                    PN_NUMERO_TRANSACCION out varchar2,
                                    PV_FECHA_CONT         OUT VARCHAR2,
                                    Pv_error out varchar2);    
--===========================================================================
--===========================================================================                                     
    PROCEDURE P_TRANSFERENCIAS_EGRESO_REV(PV_NUM_IDENTIFICACION IN varchar2,
                                          PN_CODIGO_PRODUCTO    IN NUMBER,
                                          PN_MONEDA             IN NUMBER,
                                          PN_NUM_CUENTA_O       IN varchar2,
                                          PN_VALOR_TRANSF       IN NUMBER,
                                          PV_OBSERVACION        in Varchar2,
                                    
                                          pv_ceduladestino      in varchar2,
                                          Pv_transcuenta        in Varchar2,
                                          Pv_transduenio        in Varchar2,
                                          Pn_transbanco         in Varchar2,
                                          Pv_transtipcue        in Varchar2,
                                    
                                          PN_COD_USUARIO        in NUMBER default 3,
                                          PV_TxId               IN VARCHAR2 default '.',
                                          PV_CANAL              IN VARCHAR2,
                                          PV_COD_BR			    IN VARCHAR2,
                                    
                                          PN_NUMERO_TRANSACCION out varchar2,
                                          PV_FECHA_CONT         OUT VARCHAR2,
                                          Pv_error out varchar2);
                                                                               
--===========================================================================
--===========================================================================     
    PROCEDURE P_PD_OBTENER_INSTI(C_INSTI      out ref_cursor,
                               pv_error         out  varchar2);    
                              
--===========================================================================
--===========================================================================   
  PROCEDURE P_TIPOS_CUENTAS_FINANCIERAS(C_TIPOSCUENTASFINAN  OUT ref_cursor,
                                        PV_ERROR             OUT VARCHAR2);    
--===========================================================================
--===========================================================================      
  PROCEDURE P_BUSCA_INST_FINANCIERAS(Pv_nombre_insitucion  in varchar2,
                                     C_INSTFINAN           OUT ref_cursor,
                                     PV_ERROR              OUT VARCHAR2);
--===========================================================================
--===========================================================================
  PROCEDURE P_BUSCA_TRANSACCION_PD(Pn_CodigoEmpresa  in number,
                                    Pn_CodigoUsuario  in number,   
                                    C_TRANSAC_USUARIO OUT ref_cursor);        
--===========================================================================
--===========================================================================
  PROCEDURE P_CARGA_TRANSAC_BUSQ_PD(Pn_CodigoEmpresa     in number,
                                     Pn_CodigoMovimiento  in number,   
                                     Pv_moviNumeroComprob in varchar2,
                                     C_TRANSAC_BUSQ_SPI   OUT ref_cursor);      
--===========================================================================
--===========================================================================      
	PROCEDURE P_SEQ_PAGODIRECTO(C_SECUENCIA      out ref_cursor,
                               pv_error         out  varchar2); 
--===========================================================================
--===========================================================================          
 /* PROCEDURE P_GRABA_CUENTA_DEST_TR_PD(PV_OPCION                    IN VARCHAR2,
                                       PN_CODIGO_SOCIO_ORIGEN       IN NUMBER, 
                                       PV_TIPO                      IN VARCHAR2, 
                                       PV_ALIAS_CUENTA_DESTINO      IN VARCHAR2, 
                                       PV_NOMBRE_INSTFINAN_DESTINO  IN VARCHAR2, 
                                       PV_NOMBRE_BENEF_DESTINO      IN VARCHAR2, 
                                       PV_TIPOID_BENEF_DESTINO      IN VARCHAR2, 
                                       PV_NUMEROID_BENEF_DESTINO    IN VARCHAR2, 
                                       PV_TIPOCTA_BENEF_DESTINO     IN VARCHAR2, 
                                       PV_NUMEROCTA_BENEF_DESTINO   IN VARCHAR2, 
                                       PV_E_MAIL                    IN VARCHAR2,
                                       Pn_numero_id                 in number,
                                       Pn_COD_INST                  in VARCHAR2,
                                       Pn_TELE_DESTINO				in VARCHAR2,
                                       PV_ERROR                     out varchar2);    
--===========================================================================
--===========================================================================         

PROCEDURE P_CONS_CUENTAS_TRANSF_PD(PN_CODIGO_EMPRESA        IN NUMBER,
                                      PN_CODIGO_SOCIO          IN NUMBER,
                                      PV_TIPO                  IN VARCHAR2, --C=CUENTA, T=TARJETA DE CREDITO
                                      C_CONSULTAS              out ref_cursor,
                                      PV_ERROR                 out varchar2);               
                                     
--===========================================================================
--===========================================================================    
   
PROCEDURE P_DATOS_CUENTA_DESTINO_PD(pn_codigo_socio             IN NUMBER,
                                    pv_tipo                     IN VARCHAR2,
                                    pv_numerocta_benef_destino  IN VARCHAR2,
                                    C_CONSULTAS                 out ref_cursor,
                                    PV_ERROR                    out varchar2);
                                   */
--===========================================================================
--===========================================================================                      

PROCEDURE P_INFO_COMISION(pn_canal IN NUMBER,
                        pn_codigo_ip  in number, 
                        C_DATOS_CUENTA       out ref_cursor,
                        pv_error      out  varchar2);
                       
--===========================================================================
--===========================================================================                

PROCEDURE P_TIPOS_CUENTAS_FINANCIERAS_APPWEB(C_TIPOSCUENTASFINAN  OUT ref_cursor,
                                      PV_ERROR             OUT VARCHAR2);                 
                                      
--===========================================================================
--===========================================================================    
/*
PROCEDURE P_DATOS_IMPRIME_PD(pv_tipo              IN VARCHAR2,
                              pn_codigo_movimiento IN NUMBER,
                              C_CONSULTAS          out ref_cursor,
                              PV_ERROR             out varchar2);   
*/                               
--===========================================================================
--===========================================================================            

PROCEDURE P_PAGODIRECTO(pn_codigo 		IN varchar2,                        	
                        PV_PAGODIRECTO   out varchar2,
                        pv_error      	out  varchar2);                             
                                     
--===========================================================================
--===========================================================================               

PROCEDURE P_TIPOCUENTA(pn_codigo 			 IN varchar2,                        	
						PV_TIPOINSTITUCION   out varchar2,
                        pv_error      		 out  varchar2);     
--===========================================================================
--===========================================================================         
 PROCEDURE P_TIPOCUENTADES(pn_codigo 			 IN varchar2,                        	
                        PV_TIPOINSTITUCION   out varchar2,
                        pv_error      		 out  varchar2);
--===========================================================================
--===========================================================================             
 PROCEDURE P_TIPOERROREM(pn_codigo 			 IN varchar2,                        	
                        PV_DESERROR	         out varchar2,
                        pv_error      		 out  varchar2);
--===========================================================================
--===========================================================================            
PROCEDURE P_TIPOERRORWEBAPP(pn_codigo 	IN varchar2,                        	
                        C_ERRORES   		out ref_cursor,
                        pv_error      	    out  varchar2);                       
--===========================================================================
--===========================================================================                        
END PK_MDT_PAGODIRECTO;


--=========================================================================================================================================================================================================================================================
--
-- CUERPO de paquete MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO
--
--=========================================================================================================================================================================================================================================================
CREATE OR REPLACE PACKAGE BODY MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO
IS
 --
  /*******************************************************************/
  /*          BUSCA LA INFORMACION DE COD-CONCEPTO PARA LA CONTA     */
  /*******************************************************************/
  FUNCTION GET_FECHA_CONTABLE (PN_ENTIDAD  in NUMBER,
                               PD_FECHA_ACTUAL DATE DEFAULT SYSDATE) RETURN DATE IS
    LN_DIFERENCIA NUMBER := 0;
    LD_FECHA_CONT DATE := TRUNC(PD_FECHA_ACTUAL);   
    LN_NUMERO_DIA NUMBER;
   
    LN_ES_FERIADO NUMBER := 0;
  BEGIN
    SELECT PD_FECHA_ACTUAL - to_date(to_char(PD_FECHA_ACTUAL, 'yyyymmdd') || TO_CHAR(HORA_CIERRE, 'hh24:mi:ss'), 'yyyymmdd hh24:mi:ss')
    INTO LN_DIFERENCIA
    FROM MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD A 
    where a.id_entidad = PN_ENTIDAD;
    
    -- Fecha de cierre 19:15
    IF (LN_DIFERENCIA > 0) THEN
      LD_FECHA_CONT := LD_FECHA_CONT + 1;
    END IF;
   
    select TO_CHAR(LD_FECHA_CONT, 'D', 'NLS_DATE_LANGUAGE=SPANISH') INTO LN_NUMERO_DIA
    from dual;
   
    -- Fin de semana
    IF LN_NUMERO_DIA = 7  THEN
       LD_FECHA_CONT := 1 + LD_FECHA_CONT;
    END IF;
    
    -- Feriados
    begin
	    select count(*) INTO LN_ES_FERIADO 
	    from MDT_PAGOSERVICIOS.MDT_FIN_SEMANA_FERIADOS a 
	    where LD_FECHA_CONT BETWEEN a.FECHA AND a.FECHA_LABORAL
	    and a.dia = 'FER' 
	    order by fecha;
	    
	    IF LN_ES_FERIADO > 0 THEN 
	    	select A.FECHA_LABORAL + 1 INTO LD_FECHA_CONT
	    	from MDT_PAGOSERVICIOS.MDT_FIN_SEMANA_FERIADOS a 
		    where LD_FECHA_CONT BETWEEN a.FECHA AND a.FECHA_LABORAL
		    and a.dia = 'FER' 
		    order by fecha;
	    END IF;
    EXCEPTION WHEN OTHERS THEN 
    	LN_ES_FERIADO := 0;
    END;
	  
    RETURN LD_FECHA_CONT;
  END GET_FECHA_CONTABLE;
 
 
  FUNCTION GET_FECHA_CONCILIACION (PD_FECHA_CONTABLE IN DATE) RETURN DATE IS
    LN_NUMERO_DIA NUMBER;
    LD_FECHA_CONT DATE;
  BEGIN       
    select TO_CHAR(PD_FECHA_CONTABLE, 'D', 'NLS_DATE_LANGUAGE=SPANISH') INTO LN_NUMERO_DIA
    from dual;
   
    -- Fin de semana
    IF LN_NUMERO_DIA = 5 THEN
       LD_FECHA_CONT := 7 - LN_NUMERO_DIA + 1 + PD_FECHA_CONTABLE;
    ELSIF LN_NUMERO_DIA IN (6,7) THEN
       LD_FECHA_CONT := 7 - LN_NUMERO_DIA + 2 + PD_FECHA_CONTABLE;
    ELSE
       LD_FECHA_CONT := 1 + PD_FECHA_CONTABLE;
    END IF;
    
    RETURN TRUNC(LD_FECHA_CONT);
  END GET_FECHA_CONCILIACION;
 
 
  
  /*******************************************************************/
  /*          BUSCA LA INFORMACION DE COD-CONCEPTO PARA LA CONTA     */
  /*******************************************************************/
  PROCEDURE P_INFO_CONTA(PN_ENTIDAD         in number,
                         PN_CANAL           IN NUMBER,
                         PN_COD_PRODUCTO    IN NUMBER,
                         PN_COD_TRANSACCION IN NUMBER,
                         C_DATOS            out ref_cursor,
                         pv_error           out  varchar2)
  IS
  BEGIN
        OPEN C_DATOS FOR
          SELECT --msc.CODIGO_PRODUCTO, msc.CODIGO_TRANSACCION,
                 msc.CODIGO_CONCEPTO,
                 --msc.COD_CONFIGURACION,
                 mconf.DESCRIPCION
          FROM MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE msc,
               MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES mconf
          WHERE msc.COD_CONFIGURACION = mconf.COD_CONFIGURACION
          AND (case when msc.COD_CONFIGURACION IN (1,3,6,8) and mconf.ID_CANAL = 2 then 1
                    when msc.COD_CONFIGURACION IN (17,18,20,22) and mconf.ID_CANAL = 4 then 1
                    when msc.COD_CONFIGURACION IN (10,11,12,15) and mconf.ID_CANAL = 5 then 1
               end) = 1
          AND mconf.ID_CANAL = PN_CANAL
          AND msc.ID_ENTIDAD = PN_ENTIDAD
          and msc.CODIGO_PRODUCTO = PN_COD_PRODUCTO
          and msc.CODIGO_TRANSACCION = PN_COD_TRANSACCION;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales.' || sqlerrm;
  END P_INFO_CONTA;

  
  /*******************************************************************/
  /*              GRABA LA TRANSACCION Y GENERA EL MOVIMIENTO        */
  /*******************************************************************/
  PROCEDURE P_COMPLETATRANS ( Pn_CodigoEmpresa       in Number,
                            Pn_ActividadFinanciera in Number,
                            Pn_TipoCliente         in Number,
                            Pn_Producto            in Number,
                            Pn_Moneda              in Number,
                            Pn_CodigoConcepto      in Number,
                            Pv_Cuenta              in Varchar2,
                            Pv_Cedula              in Varchar2,
                            Pn_CodigoTrx           in Number,
                            Pv_NumeroCmpte         in Varchar2,
                            Pn_ValorEfectivo       in Number,
                            Pn_ValorCheque         in Number,
                            Pv_Observaciones       in Varchar2,
                            Pn_CodigoSucursal      in Number,
                            Pn_CodigoAgencia       in Number,
                            Pv_Maquina             in Varchar2,
                            Pn_CodigoUsuario       in Number,
                            Pn_NumeroTrx           out Number,
                            Pv_CodigoError         out Varchar2,
                            Pn_SucursalSocio       in Number,
                            pn_gennum              in number--0 genera cualquier otro no
                            )
  IS
      Ln_NumeroTrx     Number := 0;

      Lv_DebitoCredito Varchar2(1); 
      Ln_Signo         Number;
      Lv_Abreviado     Varchar2(15);
      Lv_AfectaCaja    Varchar2(1);
      Lv_Contabiliza   Varchar2(1);
      lv_Error varchar2(500);
  BEGIN
    
    if pn_gennum=0 then
      Ln_NumeroTrx := COOPCREA.secuencia3.nextval;
      if Ln_NumeroTrx = 0 then
        Pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
        return;
      end if;
    else
        Ln_NumeroTrx:=pn_gennum;
    end if;
    
    Pn_NumeroTrx := Ln_NumeroTrx;
    dbms_output.put_line('secuencia ok');

    begin
      SELECT deb_cre, decode(deb_cre, 'C', 1, -1)
      INTO   Lv_DebitoCredito, Ln_Signo
      FROM   COOPCREA.CONF_TRANSACCIONES_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx;
    exception when no_data_found then
       Pv_CodigoError := 'Atencion. No existe el Tipo de Transaccion ...';
       return;      
    end;
    dbms_output.put_line('con trx ok');
            
    begin
      SELECT abreviado, afecta_caja, contabiliza
      INTO   Lv_Abreviado, Lv_AfectaCaja, Lv_Contabiliza
      FROM   COOPCREA.CONF_CODIGO_CONCEPTOS_TRAN_TN
      WHERE  codigo_empresa        = Pn_CodigoEmpresa
      AND    codigo_moneda         = Pn_Moneda
      AND    codigo_producto       = Pn_Producto
      AND    codigo_act_financiera = Pn_ActividadFinanciera
      AND    codigo_tipo_cli       = Pn_TipoCliente
      AND    codigo_transaccion    = Pn_CodigoTrx
      AND    codigo_concepto       = Pn_CodigoConcepto;
    exception when no_data_found then
       Pv_CodigoError := 'Atencion. No existe el Concepto ...';
       return;      
    end;
    dbms_output.put_line('conceptos trx ok');
         
    COOPCREA.PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_CodigoEmpresa,
                                             Pn_ActividadFinanciera,
                                             Pn_TipoCliente,
                                             Pn_Producto,
                                             Pn_Moneda,
                                             Pn_CodigoConcepto,--:bl_caja.codigo_concepto
                                             Pv_Cuenta,
                                             Pv_Cedula,
                                             Pn_CodigoTrx,--:bl_caja.codigo_transaccion
                                             Pv_NumeroCmpte,
                                             Pn_ValorEfectivo,--Efectivo
                                             Pn_ValorCheque,--Cheque
                                             Pv_Observaciones,
                                             Pn_CodigoSucursal,
                                             Pn_CodigoAgencia,
                                             Pv_Maquina,
                                             Pn_CodigoUsuario,
                                             Pn_SucursalSocio,-- REVISAR :global.codigo_sucursal_socio,
                                             NULL, --cuenta contable
                                             Pn_NumeroTrx,
                                             lv_Error  );
    if lv_Error is not null then
      Pv_CodigoError:='Error al insertar en P_COMPLETATRANS. '||lv_Error;
      return;
    end if;
  END P_COMPLETATRANS;
  
  
  /*******************************************************************/
  /*              VALIDA EL CUPO DE TRANSFERECIAS DE PD              */
  /*******************************************************************/
  PROCEDURE P_VALIDA_CUPO_PD (PN_CODIGO_SOCIO          IN NUMBER,
                              PN_CODIGO_PRODUCTO       IN NUMBER,
                              PN_NUMERO_CUENTA         IN NUMBER,
                              PN_MONEDA                IN  NUMBER,
                              PN_VALOR_TRANSF          IN NUMBER,
                              Pv_CodigoError           out Varchar2)  
    IS
       Ln_CupoMaximo           number(16,2):=0;
       ln_LimiteTransferencia  number(16,2):=0;
       ln_total_Transf         number(16,2):=0;
       Ln_Existe_ctas          number(10):=0;
    BEGIN
        --VALIDA EL CUPO DE TRANSFERENCIAS POR DIA
        SELECT cupo_maximo
        INTO Ln_CupoMaximo
        FROM COOPCREA.SOCIOS_SERVICIOS_CONTRATADOS
        WHERE CODIGO_SOCIO=PN_CODIGO_SOCIO
        AND CODIGO_SERVICIO=4 --codigo fijo para tranf. externas.
        and ESTADO='A' -- A=Activo
        AND CODIGO_EMPRESA=1;

        --verifica si existe configurado el cupo por cuenta
        begin
          SELECT COUNT(*)
          INTO Ln_Existe_ctas
          FROM COOPCREA.SOCIOS_DET_SERV_CONTRATADOS
          WHERE CODIGO_SOCIO=PN_CODIGO_SOCIO
          AND CODIGO_SERVICIO=4 --codigo fijo para tranf. entre socio de la coop.
          AND CODIGO_EMPRESA=1;
        exception when no_data_found then
            Ln_Existe_ctas:=0;
        end;

        if Ln_Existe_ctas<>0 then
            --significa que los cupos los tiene asignado por cuenta y producto.
            begin
              SELECT nvl(cupo_maximo,0)
              INTO Ln_CupoMaximo
              FROM COOPCREA.SOCIOS_DET_SERV_CONTRATADOS
              WHERE CUEN_NUMERO_CUENTA=PN_NUMERO_CUENTA
              and CODIGO_PRODUCTO=PN_CODIGO_PRODUCTO
              and CODIGO_SOCIO=PN_CODIGO_SOCIO
              and CODIGO_MONEDA=PN_MONEDA
              AND CODIGO_SERVICIO=4; --codigo fijo para tranf. entre socio de la coop.
            exception when no_data_found then
                Ln_CupoMaximo:=0;
            end;
        end if;

      --totaliza el valor diario de transferencias.
      if Ln_CupoMaximo>0 then
          begin
                select nvl(sum(movi_total_efec),0)
                into ln_total_Transf
                from MDT_PD_CAPTA_TRANSACCIONES_TRANSFP
                where trunc(movi_fecha_transa)=trunc(sysdate)
                and cuen_numero_cuenta=PN_NUMERO_CUENTA
                and codigo_producto=PN_CODIGO_PRODUCTO
                and codigo_usuario=3;
          exception when no_data_found then
                ln_total_Transf:=0;
          end;
      end if;
  
      ln_LimiteTransferencia:=round(nvl(Ln_CupoMaximo,0)-nvl(ln_total_Transf,0),2);

      if PN_VALOR_TRANSF>ln_LimiteTransferencia then
         Pv_CodigoError:='El cupo de transferencia supera el limite permitido... Valor:' || PN_VALOR_TRANSF || ' Cta:' || PN_NUMERO_CUENTA;
         return;
      end if;
    exception when no_data_found then
      Pv_CodigoError:= sqlerrm || 'No tiene contratado el servicio de Transferencias de pago Directo';
      return;
    END P_VALIDA_CUPO_PD;
  
   
  /*******************************************************************/
  /*              VALIDA QUE LA CONSULTA SEA EXITOSA                 */
  /*******************************************************************/
  PROCEDURE P_VALIDA_TRS_CONSULTA (Pv_Numero_Identificacion in varchar2,
                                   Pv_Numero_Cuenta in varchar2,
                                   Pv_nombre_socio out varchar2,
                                   Pv_error out varchar2)
    IS
      Lv_Habilitado Varchar2(2);
      Lv_CodigoError Varchar2(200) := NULL;
      CADENA VARCHAR2(15);
     
      Ln_existe             number:=0;
      Lv_Cedula             varchar2(30):=Pv_Numero_Identificacion;
    BEGIN
    /* Validacion Cedula Beneficiaria*/  
      CADENA:= LENGTH(Pv_Numero_Identificacion);
      IF CADENA = 13 or CADENA = 10 then
        COOPCREA.P_VALIDA_CEDULA_RUC ( Pv_Numero_Identificacion, Lv_Habilitado,  Lv_CodigoError );
        if Lv_CodigoError is null then
           if Lv_Habilitado <> 'S' and CADENA = 13 then
               Pv_error:='8036 Ruc incorrecto...';
           elsif Lv_Habilitado <> 'S' AND CADENA = 10 then
               Pv_error:='8036 Cedula Incorrecta...';
               RETURN;
           end if;
        else
           Pv_error:='8036 Error en Validar Identificacion... '||Lv_CodigoError;
           RETURN;
        end if;
      ELSE
        Pv_error:='8036 Error en Validar Identificacion (longitud)... ';
        RETURN;
      END IF;
     
      if cadena = 13 then
        lv_cedula := Pv_Numero_Identificacion;
      else
        lv_cedula := LPAD(Pv_Numero_Identificacion,10,'0');
      end if;
      
      /* VALIDA QUE EXISTA LA CUENTA DEL SOCIO*/
      select count(*) into ln_existe
      from COOPCREA.capta_cuentas_socios cap
      INNER JOIN COOPCREA.SOCIOS s ON s.CODIGO_SOCIO = cap.CODIGO_SOCIO
      where s.MCLI_NUMERO_ID LIKE lv_cedula
      and cap.codigo_producto = 1--PN_CODIGO_PRODUCTO
      AND cap.CUEN_NUMERO_CUENTA = Pv_Numero_Cuenta
      and cap.codigo_estado not in (2);
     
      IF (ln_existe < 1) THEN 
        Pv_error:='8036 Error en Validar Cuenta del Socio... ';
        RETURN;
      END IF; 
      
      begin
        select (select case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
                            else mcli_razon_social end 
                from coopcrea.socios where codigo_socio=cs.codigo_socio)--, codigo_socio
        into Pv_nombre_socio--, ln_codigo_socio_des
        from coopcrea.capta_cuentas_socios cs
        where cuen_numero_cuenta=Pv_Numero_Cuenta
        and codigo_producto=1;--PN_CODIGO_PRODUCTO;  
      exception when others then
        Pv_error:='8036 Error en Validar Cuenta del Socio... '||sqlerrm;
      end;
      
    END P_VALIDA_TRS_CONSULTA;
   
   
   
  /*******************************************************************/
  /*          PARA RELIZAR tRANSFERENCIAS (REC)                      */
  /*******************************************************************/  
  PROCEDURE P_TRANSFERENCIAS_INGRESO (PV_CED_REC               IN varchar2,                                      
                                      PN_CODIGO_PRODUCTO       IN NUMBER,
                                      PN_NUM_CUENTA_D          IN varchar2,
                                      PN_VALOR_TRANSF          IN NUMBER,
                                      
                                      PN_COD_USUARIO           in NUMBER default 3,
                                      PN_MONEDA                IN NUMBER default 1,
                                      
                                      PV_CED_ORD               in varchar2,
                                      Pv_CTA_ORD               in Varchar2,
                                      Pv_NOM_ORD               in Varchar2,
                                      PV_BANCO_ORD             in Varchar2,
                                      Pv_TIPO_CTA_ORD          in Varchar2,
                                      
                                      PV_CANAL                 IN VARCHAR2,
                                      
                                      PV_FECHA_CONTABLE        IN VARCHAR2,
                                      PV_TxId                  IN VARCHAR2 default '.',
                                      Pv_nombre_socio          out varchar2,
                                      PN_NUMERO_TRANSACCION    out varchar2,
                                      Pv_error                 out varchar2)
    IS
      LN_EMPRESA               NUMBER := 1;
      LN_ACT_FINANCIERA        NUMBER := 1;
      LN_TIPO_CLIENTE          NUMBER := 1;
      
      LV_SUCU_SOCIO_D          varchar2(10):=null;
      LV_AGEN_SOCIO_D          varchar2(10):=null;
      lv_cuen_numero_libreta_d varchar2(10):=null;
      mcli_numero_id_d         varchar2(17):=null;
      nombres_d                varchar2(100):=null;
      Ln_CodigoSocio           number:=0;
          
      Lv_nombre_socio_destino  varchar2(200):=null;
      ln_codigo_socio_des      number:=0;
     
      ln_codigo_transaccion_D  Number(4);
      ln_codigo_concepto_D     Number(4);
      sDescripcion_D           varchar2(200):=null;
     
      Ln_Observaciones_D       varchar2(200):=null;
      ln_entidad               number:=103;
      C_DATOS_CONTA   MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.ref_cursor;
      LD_FECHA_CONT            DATE;
      LD_FECHA_CONCILIACION    DATE;
    BEGIN
    
      /* Validacion de Cuenta Beneficiaria*/  
      IF PN_NUM_CUENTA_D IS NULL THEN
         Pv_error := '8036 Por favor ingrese la cuenta del socio...';
         RETURN;
      END IF;

      IF( NVL (PN_VALOR_TRANSF, 0) < 1) THEN
          Pv_error := '8006 Por favor ingrese un valor valido para efectuar la transaccion...';
         RETURN;
      END IF;
      
      IF( NVL (PN_VALOR_TRANSF, 0) > 15000 ) THEN
          Pv_error := '8006 Por favor ingrese un valor valido para efectuar la transaccion...';
         RETURN;
      END IF;
      
      MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_VALIDA_TRS_CONSULTA(PV_CED_REC, PN_NUM_CUENTA_D, nombres_d, Pv_error);
      IF Pv_error IS NOT NULL THEN 
        RETURN;
      END IF; 
      
      Pv_nombre_socio :=  nombres_d; 
      /* Obtiene los datos del socio para la acreditacion de la transferencia */
      COOPCREA.PK_TRANSFERENCIA_WEB.P_SOCIOS_CLIENTES_CUENTAS(PN_NUM_CUENTA_D,
                                                              PN_CODIGO_PRODUCTO,
                                                              LV_SUCU_SOCIO_D,
                                                              LV_AGEN_SOCIO_D,
                                                              lv_cuen_numero_libreta_d,
                                                              mcli_numero_id_d,
                                                              nombres_d,
                                                              Ln_CodigoSocio, 
                                                              Pv_error );
      if Pv_error is not null then
          return;
      end if;     
 
      --llama a proceso de activacion de cuenta.
      BEGIN
          --obtiene nombre del socio destino
          select (select case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
                              else mcli_razon_social end 
                  from coopcrea.socios where codigo_socio=cs.codigo_socio), codigo_socio
          into Lv_nombre_socio_destino, ln_codigo_socio_des
          from coopcrea.capta_cuentas_socios cs
          where cuen_numero_cuenta=PN_NUM_CUENTA_D
          and codigo_producto=PN_CODIGO_PRODUCTO;
      
          -- activa cuenta destino
          coopcrea.p_cambia_estado_cta(PN_COD_USUARIO, 
                                       LN_ACT_FINANCIERA, --pn_codigo_act_financiera
                                       LN_EMPRESA, --pn_codigo_empresa
                                       LN_TIPO_CLIENTE, --pn_codigo_tipo_cli
                                       PN_CODIGO_PRODUCTO, --pn_codigo_producto
                                       PN_MONEDA, --pn_codigo_moneda 
                                       ln_codigo_socio_des, --pn_codigo_socio
                                       PN_NUM_CUENTA_D, --pn_cuen_numero_cuenta
                                       0, --pn_estado_ant
                                       1, --1=ACTIVA pn_estado_cambia
                                       'TERMINAL PD', --pv_codigo_maquina
                                       Pv_error); --pv_error
          if Pv_error is not null then
               Pv_error:='Error activar cuenta: ' || Pv_error;
               return; 
          end if;                                

      EXCEPTION WHEN OTHERS THEN 
         Pv_error:='8357 PK_MDT_PD.P_TRANSFERENCIAS_INGRESO- Error al tratar de activar al cuenta..' || sqlerrm;
         return;
      END; 
     
      Ln_Observaciones_D:='(REC) Transf.PD Orig:'||Pv_NOM_ORD||' Cta Orig.'||Pv_CTA_ORD|| ' Bco:' || PV_BANCO_ORD;
      PN_NUMERO_TRANSACCION := 0;
     
      COOPCREA.PK_TRANSFERENCIA_WEB.P_TRANSACCIONES_INGRESO(PN_CODIGO_PRODUCTO,
                                                         sDescripcion_D,
                                                         ln_codigo_transaccion_D);
                                                      
      /*  OBTIENE INFORMACION DE PARA LA CONTA*/
      MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_INFO_CONTA(PN_ENTIDAD         => ln_entidad,
                                                        PN_CANAL           => 4, -- web
                                                        PN_COD_PRODUCTO    => PN_CODIGO_PRODUCTO,
                                                        PN_COD_TRANSACCION => ln_codigo_transaccion_D,
                                                        C_DATOS            => C_DATOS_CONTA,
                                                        pv_error           => Pv_error);

      if Pv_error IS NOT NULL then
         Pv_error := '7516 Error al obtener info contable: ' || Pv_error;
         return;
      end if;

      LOOP
          FETCH  C_DATOS_CONTA INTO  ln_codigo_concepto_D, sDescripcion_D;
          exit when C_DATOS_CONTA%notfound;

          if (instr(sDescripcion_D, 'COMISION') = 0) then
             PK_MDT_PAGODIRECTO.P_COMPLETATRANS(Pn_CodigoEmpresa       => LN_EMPRESA,
                                               Pn_ActividadFinanciera => LN_ACT_FINANCIERA,
                                               Pn_TipoCliente         => LN_TIPO_CLIENTE,
                                               Pn_Producto            => PN_CODIGO_PRODUCTO,
                                               Pn_Moneda              => PN_MONEDA,
                                               Pn_CodigoConcepto      => ln_codigo_concepto_D,
                                               Pv_Cuenta              => PN_NUM_CUENTA_D,
                                               Pv_Cedula              => PV_CED_REC,
                                               Pn_CodigoTrx           => ln_codigo_transaccion_D,
                                               Pv_NumeroCmpte         => PV_TxId, --REVISAR
                                               Pn_ValorEfectivo       => PN_VALOR_TRANSF,
                                               Pn_ValorCheque         => 0,
                                               Pv_Observaciones       => Ln_Observaciones_D,
                                               Pn_CodigoSucursal      => LV_SUCU_SOCIO_D,
                                               Pn_CodigoAgencia       => LV_AGEN_SOCIO_D,
                                               Pv_Maquina             => 'TERMINAL PD',
                                               Pn_CodigoUsuario       => PN_COD_USUARIO,
                                               Pn_NumeroTrx           => PN_NUMERO_TRANSACCION,
                                               Pv_CodigoError         => Pv_error,
                                               Pn_SucursalSocio       => LV_SUCU_SOCIO_D,
                                               pn_gennum              => 0);
              if Pv_error is not null then
                   Pv_error:= '7516 Error al llamar P_TRANSACCION.. ' || Pv_error;
                   return;
              end if;
              exit;
          end if;
      end loop;                                       

      BEGIN
	    LD_FECHA_CONT := to_date(PV_FECHA_CONTABLE, 'yyyymmdd');
        LD_FECHA_CONCILIACION := PK_MDT_PAGODIRECTO.GET_FECHA_CONCILIACION(LD_FECHA_CONT);
        INSERT INTO MDT_PD_CAPTA_TRANSACCIONES_TRANSF (CODIGO_EMPRESA, CODIGO_MOVIMIENTO, FECHA_DEP, CODIGO_BANCO, 
                    DUENIO_DEP, CUENTA_DEP, TIPCUE_DEP, CODIGO_SUCURSAL, CODIGO_AGENCIA, CONTABILIZADO, REVERSADO, 
                    REVERSADODC, CONCEPTOREV, CODIGO_TRANSACCION, CODIGO_CONCEPTO, FECHA_CONTABLE, FECHA_CONCILIACION, 
                    ESTADO_VALOR, FECHA_SISTEMA, CEDULA_DESTINO, TIPO_INSTITUCION_FINANCIERA, ORIGEN_ORDEN_PAGO, 
                    CONCEPTO_ORDEN_PAGO, SECUENCIA, CODIGO_USUARIO) 
        VALUES (LN_EMPRESA, PN_NUMERO_TRANSACCION, trunc(SYSDATE),'CCR',
                Pv_nombre_socio, PN_NUM_CUENTA_D, 'ca',  --- revisar
                LV_sucu_socio_D,
                LV_agen_socio_D,'SC','SR','SD','.',ln_codigo_transaccion_D, ln_codigo_concepto_D,--null,
                LD_FECHA_CONT, LD_FECHA_CONCILIACION, --ld_fechavalor,
                'C',--lv_estadotran,
                SYSDATE,--ld_fechasis,
                PV_CED_REC,
                1,--pv_tipo_IntFinan,
                '02',--pv_OrigenOrdenPago,
                '01',--pv_ConceptoOrdenPago,
                0,
                PN_COD_USUARIO
                );
        dbms_output.put_line('movimientotransf ok');
      exception when others then
        Pv_error:= '7516 INSERT TRANSF: ' || sqlerrm || ' BNC:' ||PV_BANCO_ORD;
        return;
      end;
      
      COOPCREA.PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS(Pv_cuenumerocuentaorigen    => Pv_CTA_ORD,
                                                          Pv_cuenumerocuentadestino   => PN_NUM_CUENTA_D,
                                                          Pv_tranplataforma           => PV_CANAL, -- EB
                                                          Pd_tranfecha                => SYSDATE,
                                                          Pv_trandispositivo          => 'TERMINAL PD',
                                                          Pv_tranreferencia           => 'TERMINAL PD',
                                                          Pv_tranobservaciones        => Ln_Observaciones_D,
                                                          Pv_transubtipo              => '(REC) TRANSFERENCIA_PD',
                                                          Pv_serid                    => NULL,
                                                          Pv_sernombre                => NULL,
                                                          Pn_tranvalor                => PN_VALOR_TRANSF,
                                                          Pv_estadotransaccion        => NULL,
                                                          Pn_trannumeromovimiento     => PN_NUMERO_TRANSACCION,
                                                          Pv_tranmensaje              => NULL,
                                                          Pn_errorcodigo              => 0,
                                                          Pv_errortipo                => NULL,
                                                          Pv_errordescripcion         => NULL,
                                                          Pv_cliIdentificacionOrigen  => PV_CED_ORD,
                                                          Pv_cliIdentificacionDestino => PV_CED_REC,
                                                          Pv_cliNombreCompletoDestino => Lv_nombre_socio_destino,
                                                          Pv_codigoInsFinanciera      => PV_BANCO_ORD,
                                                          Pv_codigoTipoCuenta         => Pv_TIPO_CTA_ORD,
                                                          Pv_cliCodigoCore            => Ln_CodigoSocio,
                                                          Pn_codigoMovimiento         => PN_NUMERO_TRANSACCION,
                                                          Pv_In_Out                   => 'I',
                                                          Pv_Tipo_Transf              => 'TransferenciaPD',
                                                          Pv_error                    => Pv_error);
      if Pv_error is not null then
         return;
      end if;
     
    EXCEPTION WHEN OTHERS THEN
       Pv_error:='7516 ERROR.....' ||sqlerrm;  
    END P_TRANSFERENCIAS_INGRESO;   

  
  
  /*******************************************************************/
  /*         PARA RELIZAR tRANSFERENCIAS REVERSO (REC)               */
  /*******************************************************************/  
  PROCEDURE P_TRANSFERENCIAS_INGRESO_REV (PV_CED_REC               IN varchar2,
                                          PN_CODIGO_PRODUCTO       IN NUMBER,
                                          PN_NUM_CUENTA_D          IN varchar2,
                                          PN_VALOR_TRANSF          IN NUMBER,
                                          
                                          PN_COD_USUARIO           in NUMBER default 3,
                                          PN_MONEDA                IN NUMBER default 1,
                                          
                                          PV_CED_ORD               in varchar2,
                                          Pv_CTA_ORD               in Varchar2,
                                          Pv_NOM_ORD               in Varchar2,
                                          PV_BANCO_ORD             in Varchar2,
                                          Pv_TIPO_CTA_ORD          in Varchar2,
                                          
                                          PV_CANAL                 IN VARCHAR2,
                                          
                                          PV_FECHA_CONTABLE        IN VARCHAR2,
                                          PV_TxId                  IN VARCHAR2 default '.',
                                          PN_NUMERO_TRANSACCION    out varchar2,
                                          Pv_error                 out varchar2)
    IS
      LN_EMPRESA               NUMBER := 1;
      LN_ACT_FINANCIERA        NUMBER := 1;
      LN_TIPO_CLIENTE          NUMBER := 1;
      
      LV_SUCU_SOCIO_D          varchar2(10):=null;
      LV_AGEN_SOCIO_D          varchar2(10):=null;
      lv_cuen_numero_libreta_d varchar2(10):=null;
      mcli_numero_id_d         varchar2(17):=null;
      nombres_d                varchar2(100):=null;
      Ln_CodigoSocio           number:=0;
          
      Lv_nombre_socio_destino  varchar2(200):=null;
      ln_codigo_socio_des      number:=0;
     
      ln_codigo_transaccion_D  Number(4);
      ln_codigo_concepto_D     Number(4);
      sDescripcion_D           varchar2(200):=null;
     
      Ln_Observaciones_D       varchar2(200):=null;
      ln_entidad               number:=103;
      
      ln_existe                number := 0;
      C_DATOS_CONTA   MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.ref_cursor;
      LD_FECHA_CONT            DATE;
      LD_FECHA_CONCILIACION    DATE;
    BEGIN
    
      /* Validacion de Cuenta Beneficiaria*/  
      IF PN_NUM_CUENTA_D IS NULL THEN
         Pv_error := 'Por favor ingrese la cuenta del socio...';
         RETURN;
      END IF;

      IF( NVL (PN_VALOR_TRANSF, 0) < 1 ) THEN
          Pv_error := '8006 Monto Invalido menor a 1';
         RETURN;
      END IF;
      
      IF( NVL (PN_VALOR_TRANSF, 0) > 15000 ) THEN
          Pv_error := '8006 Monto Invalido mayor a 15000';
         RETURN;
      END IF;
      
      MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_VALIDA_TRS_CONSULTA(PV_CED_REC, PN_NUM_CUENTA_D, nombres_d, Pv_error);
      IF Pv_error IS NOT NULL THEN 
        RETURN;
      END IF; 
          
      /* Obtiene los datos del socio para la acreditacion de la transferencia */
      COOPCREA.PK_TRANSFERENCIA_WEB.P_SOCIOS_CLIENTES_CUENTAS(PN_NUM_CUENTA_D,
                                                              PN_CODIGO_PRODUCTO,
                                                              LV_SUCU_SOCIO_D,
                                                              LV_AGEN_SOCIO_D,
                                                              lv_cuen_numero_libreta_d,
                                                              mcli_numero_id_d,
                                                              nombres_d,
                                                              Ln_CodigoSocio, 
                                                              Pv_error );
      if Pv_error is not null then
          return;
      end if;     
 
      --llama a proceso de activacion de cuenta.
      BEGIN
          --obtiene nombre del socio destino
          select (select case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
                              else mcli_razon_social end 
                  from coopcrea.socios where codigo_socio=cs.codigo_socio), codigo_socio
          into Lv_nombre_socio_destino, ln_codigo_socio_des
          from coopcrea.capta_cuentas_socios cs
          where cuen_numero_cuenta=PN_NUM_CUENTA_D
          and codigo_producto=PN_CODIGO_PRODUCTO;
      
          -- activa cuenta destino
          coopcrea.p_cambia_estado_cta(PN_COD_USUARIO, 
                                       LN_ACT_FINANCIERA, --pn_codigo_act_financiera
                                       LN_EMPRESA, --pn_codigo_empresa
                                       LN_TIPO_CLIENTE, --pn_codigo_tipo_cli
                                       PN_CODIGO_PRODUCTO, --pn_codigo_producto
                                       PN_MONEDA, --pn_codigo_moneda 
                                       ln_codigo_socio_des, --pn_codigo_socio
                                       PN_NUM_CUENTA_D, --pn_cuen_numero_cuenta
                                       0, --pn_estado_ant
                                       1, --1=ACTIVA pn_estado_cambia
                                       'TERMINAL PD', --pv_codigo_maquina
                                       Pv_error); --pv_error
          if Pv_error is not null then
               Pv_error:='Error activar cuenta: ' || Pv_error;
               return; 
          end if;                                

      EXCEPTION WHEN OTHERS THEN 
         Pv_error:='7516 PK_MDT_PD.P_TRANSFERENCIAS_INGRESO- Error al tratar de activar al cuenta..' || sqlerrm;
         return;
      END; 
     
      Ln_Observaciones_D:='(REC) Reverso Transf.PD Orig:'||Pv_NOM_ORD||' Cta Orig.'||Pv_CTA_ORD|| ' Bco:' || PV_BANCO_ORD;
      PN_NUMERO_TRANSACCION := 0;

      /* Para validar que exista la transferencia antes de hacer el reverso */
      COOPCREA.PK_TRANSFERENCIA_WEB.P_TRANSACCIONES_INGRESO(PN_CODIGO_PRODUCTO,
                                                            sDescripcion_D,
                                                            ln_codigo_transaccion_D);
                                                      
      select count (*) into ln_existe
      from coopcrea.CAPTA_TRANSACCIONES_TN a
      where a.cuen_numero_cuenta = PN_NUM_CUENTA_D
      and a.movi_numero_comprob = PV_TxId
      and a.codigo_transaccion = ln_codigo_transaccion_D
      and a.codigo_producto = PN_CODIGO_PRODUCTO
      and a.deb_cre = 'C';
      
      if ln_existe = 0 then
        Pv_error := 'No se puede reversar no existe pago registrado';
        return;
      end if;


     
      COOPCREA.PK_TRANSFERENCIA_WEB.P_TRANSACCIONES_EGRESO(PN_CODIGO_PRODUCTO,
                                                           sDescripcion_D,
                                                           ln_codigo_transaccion_D);
                                                      
      /*  OBTIENE INFORMACION DE PARA LA CONTA*/
      MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_INFO_CONTA(PN_ENTIDAD         => ln_entidad,
                                                        PN_CANAL           => 4, -- web
                                                        PN_COD_PRODUCTO    => PN_CODIGO_PRODUCTO,
                                                        PN_COD_TRANSACCION => ln_codigo_transaccion_D,
                                                        C_DATOS            => C_DATOS_CONTA,
                                                        pv_error           => Pv_error);

      if Pv_error IS NOT NULL then
         Pv_error := '7516 Error al obtener info contable: ' || Pv_error;
         return;
      end if;

      /*Valida que no se haya generado el reverso de un comprobante ya reversado*/
      select count (*) into ln_existe
      from coopcrea.CAPTA_TRANSACCIONES_TN a
      where a.cuen_numero_cuenta = PN_NUM_CUENTA_D
      and a.movi_numero_comprob = PV_TxId
      and a.codigo_transaccion = ln_codigo_transaccion_D
      and a.codigo_producto = PN_CODIGO_PRODUCTO
      and a.deb_cre = 'D';
      
      if ln_existe > 0 then
        Pv_error := 'No se puede reversar comprobante ya reversado';
        return;
      end if;
      
      LOOP
          FETCH  C_DATOS_CONTA INTO  ln_codigo_concepto_D, sDescripcion_D;
          exit when C_DATOS_CONTA%notfound;

          if (instr(sDescripcion_D, 'COMISION') = 0) then
             PK_MDT_PAGODIRECTO.P_COMPLETATRANS(Pn_CodigoEmpresa       => LN_EMPRESA,
                                               Pn_ActividadFinanciera => LN_ACT_FINANCIERA,
                                               Pn_TipoCliente         => LN_TIPO_CLIENTE,
                                               Pn_Producto            => PN_CODIGO_PRODUCTO,
                                               Pn_Moneda              => PN_MONEDA,
                                               Pn_CodigoConcepto      => ln_codigo_concepto_D,
                                               Pv_Cuenta              => PN_NUM_CUENTA_D,
                                               Pv_Cedula              => PV_CED_REC,
                                               Pn_CodigoTrx           => ln_codigo_transaccion_D,
                                               Pv_NumeroCmpte         => PV_TxId, --REVISAR
                                               Pn_ValorEfectivo       => PN_VALOR_TRANSF,
                                               Pn_ValorCheque         => 0,
                                               Pv_Observaciones       => Ln_Observaciones_D,
                                               Pn_CodigoSucursal      => LV_SUCU_SOCIO_D,
                                               Pn_CodigoAgencia       => LV_AGEN_SOCIO_D,
                                               Pv_Maquina             => 'TERMINAL PD',
                                               Pn_CodigoUsuario       => PN_COD_USUARIO,
                                               Pn_NumeroTrx           => PN_NUMERO_TRANSACCION,
                                               Pv_CodigoError         => Pv_error,
                                               Pn_SucursalSocio       => LV_SUCU_SOCIO_D,
                                               pn_gennum              => 0);
              if Pv_error is not null then
                   Pv_error:= '7516 Error al llamar P_TRANSACCION.. ' || Pv_error;
                   return;
              end if;
              exit;
          end if;
      end loop;                                       

      BEGIN
	    LD_FECHA_CONT := to_date(PV_FECHA_CONTABLE, 'yyyymmdd');
        LD_FECHA_CONCILIACION := PK_MDT_PAGODIRECTO.GET_FECHA_CONCILIACION(LD_FECHA_CONT);
        INSERT INTO MDT_PD_CAPTA_TRANSACCIONES_TRANSF (CODIGO_EMPRESA, CODIGO_MOVIMIENTO, FECHA_DEP, CODIGO_BANCO, 
                    DUENIO_DEP, CUENTA_DEP, TIPCUE_DEP, CODIGO_SUCURSAL, CODIGO_AGENCIA, CONTABILIZADO, REVERSADO, 
                    REVERSADODC, CONCEPTOREV, CODIGO_TRANSACCION, CODIGO_CONCEPTO, FECHA_CONTABLE, FECHA_CONCILIACION, 
                    ESTADO_VALOR, FECHA_SISTEMA, CEDULA_DESTINO, TIPO_INSTITUCION_FINANCIERA, ORIGEN_ORDEN_PAGO, 
                    CONCEPTO_ORDEN_PAGO, SECUENCIA, CODIGO_USUARIO) 
        VALUES (LN_EMPRESA, PN_NUMERO_TRANSACCION, trunc(SYSDATE),'CCR',
                nombres_d, PN_NUM_CUENTA_D, 'ca',  --- revisar
                LV_sucu_socio_D,
                LV_agen_socio_D,'SC','SR','SD','.',ln_codigo_transaccion_D, ln_codigo_concepto_D,--null,
                LD_FECHA_CONT, LD_FECHA_CONCILIACION, --ld_fechavalor,
                'D',--lv_estadotran,
                SYSDATE,--ld_fechasis,
                PV_CED_REC,
                1,--pv_tipo_IntFinan,
                '02',--pv_OrigenOrdenPago,
                '01',--pv_ConceptoOrdenPago,
                0,
                PN_COD_USUARIO
                );
        dbms_output.put_line('movimientotransf ok');
      exception when others then
        Pv_error:= '7516 INSERT TRANSF: ' || sqlerrm || ' BNC:' ||PV_BANCO_ORD;
        return;
      end;
      
      COOPCREA.PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS(Pv_cuenumerocuentaorigen    => Pv_CTA_ORD,
                                                          Pv_cuenumerocuentadestino   => PN_NUM_CUENTA_D,
                                                          Pv_tranplataforma           => PV_CANAL, -- EB
                                                          Pd_tranfecha                => SYSDATE,
                                                          Pv_trandispositivo          => 'TERMINAL PD',
                                                          Pv_tranreferencia           => 'TERMINAL PD',
                                                          Pv_tranobservaciones        => Ln_Observaciones_D,
                                                          Pv_transubtipo              => '(REC) (REV) TRANSFERENCIA_PD',
                                                          Pv_serid                    => NULL,
                                                          Pv_sernombre                => NULL,
                                                          Pn_tranvalor                => PN_VALOR_TRANSF,
                                                          Pv_estadotransaccion        => NULL,
                                                          Pn_trannumeromovimiento     => PN_NUMERO_TRANSACCION,
                                                          Pv_tranmensaje              => NULL,
                                                          Pn_errorcodigo              => 0,
                                                          Pv_errortipo                => NULL,
                                                          Pv_errordescripcion         => NULL,
                                                          Pv_cliIdentificacionOrigen  => PV_CED_ORD,
                                                          Pv_cliIdentificacionDestino => PV_CED_REC,
                                                          Pv_cliNombreCompletoDestino => Lv_nombre_socio_destino,
                                                          Pv_codigoInsFinanciera      => PV_BANCO_ORD,
                                                          Pv_codigoTipoCuenta         => Pv_TIPO_CTA_ORD,
                                                          Pv_cliCodigoCore            => Ln_CodigoSocio,
                                                          Pn_codigoMovimiento         => PN_NUMERO_TRANSACCION,
                                                          Pv_In_Out                   => 'E',
                                                          Pv_Tipo_Transf              => 'TransferenciaPD REV',
                                                          Pv_error                    => Pv_error);
      if Pv_error is not null then
         return;
      end if;
     
    EXCEPTION WHEN OTHERS THEN
       Pv_error:='ERROR.....' ||sqlerrm;  
    END P_TRANSFERENCIAS_INGRESO_REV;   



  /*******************************************************************/
  /*          PARA RELIZAR TRANSFERENCIAS EXTERNAS                   */
  /*******************************************************************/  
  PROCEDURE P_TRANSFERENCIAS_EGRESO(PV_NUM_IDENTIFICACION IN varchar2,
                                    PN_CODIGO_PRODUCTO    IN NUMBER,
                                    PN_MONEDA             IN NUMBER,
                                    PN_NUM_CUENTA_O       IN varchar2,
                                    PN_VALOR_TRANSF       IN NUMBER,
                                    PV_OBSERVACION        in Varchar2,
                                    
                                    pv_ceduladestino      in varchar2,
                                    Pv_transcuenta        in Varchar2,
                                    Pv_transduenio        in Varchar2,
                                    Pn_transbanco         in Varchar2,
                                    Pv_transtipcue        in Varchar2,
                                    
                                    PN_COD_USUARIO        in NUMBER default 3,
                                    PV_TxId               IN VARCHAR2 default '.',
                                    PV_CANAL              IN VARCHAR2,
                                    PV_IP_ORD             IN VARCHAR2,
                                    
                                    PN_NUMERO_TRANSACCION out varchar2,
                                    PV_FECHA_CONT         OUT varchar2,
                                    Pv_error out varchar2)
  IS
      LN_EMPRESA               NUMBER := 1;
      LN_ACT_FINANCIERA        NUMBER := 1;
      LN_TIPO_CLIENTE          NUMBER := 1;
      
      LV_sucu_socio_o          varchar2(10):=null;
      LV_agen_socio_o          varchar2(10):=null;
      LV_cuen_numero_libreta_o varchar2(10):=null;
      LV_mcli_numero_id_o      varchar2(17):=null;
      LV_nombres_o             varchar2(100):=null;
      Ln_CodigoSocio           number:=0;
      
      Ln_SaldoDisp             Number;
      LN_pag_tran              number(10,2):=0;
      
      ln_codigo_transaccion_O  Number(4);
      ln_codigo_concepto_O     Number(4);
      LV_Descripcion_O         varchar2(200):=null;
      
      ln_codigo_canal          number;
      ln_entidad               number:=103;

      C_DATOS_CONTA   MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.ref_cursor;
      ln_valor_tmp             number;
      ln_num_trf_tmp           number;
      
      ln_existe                number := 0;
      ln_cod_concepto_tmp      number;
      LD_FECHA_CONT            DATE;
      LD_FECHA_CONCILIACION    DATE;
      lv_ip_ordenante 		   varchar2(50) := PV_IP_ORD;
  BEGIN 
    /* VALIDACION DEL NUMERO DE CEDULA*/  
    MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_VALIDA_TRS_CONSULTA(PV_NUM_IDENTIFICACION, PN_NUM_CUENTA_O, LV_nombres_o, Pv_error);
    IF Pv_error IS NOT NULL THEN 
      RETURN;
    END IF; 
    
    /* OBTIENE LOS DATOS DEL SOCIO */                                                    
    COOPCREA.PK_TRANSFERENCIA_WEB.P_SOCIOS_CLIENTES_CUENTAS(sNumCuenta     => PN_NUM_CUENTA_O,
                                                            sCodProducto   => PN_CODIGO_PRODUCTO,
                                                            sCodSucursal   => LV_sucu_socio_o,
                                                            sCodAgencia    => LV_agen_socio_o,
                                                            sNumeroLibreta => LV_cuen_numero_libreta_o,
                                                            sNumeroId      => LV_mcli_numero_id_o,
                                                            sNombres       => LV_nombres_o,
                                                            Pn_CodigoSocio => Ln_CodigoSocio,
                                                            Pv_Error       => Pv_error);  
    IF Pv_error IS NOT NULL THEN 
      RETURN;
    END IF;
                                                                                                                 
    /*VALIDA EL CUPO PARA TRANSFERENCIA*/
    P_VALIDA_CUPO_PD(PN_CODIGO_SOCIO    => Ln_CodigoSocio,
                     PN_CODIGO_PRODUCTO => PN_CODIGO_PRODUCTO,
                     PN_NUMERO_CUENTA   => PN_NUM_CUENTA_O,
                     PN_MONEDA          => PN_MONEDA,
                     PN_VALOR_TRANSF    => PN_VALOR_TRANSF,
                     Pv_CodigoError     => Pv_error);
    IF Pv_error IS NOT NULL THEN 
      RETURN;
    END IF;                     
    
    --Verifico que el exita valor disponible 
    SELECT  cuen_saldo_disp INTO Ln_SaldoDisp
    FROM   COOPCREA.CAPTA_CUENTAS_SOCIOS
    WHERE  cuen_numero_cuenta    = PN_NUM_CUENTA_O
    AND    codigo_act_financiera = LN_ACT_FINANCIERA
    AND    codigo_moneda         = PN_MONEDA
    AND    codigo_estado         in (1,3)
    AND    codigo_producto       = PN_CODIGO_PRODUCTO
    AND    codigo_empresa        = LN_EMPRESA; 
     
    if PN_VALOR_TRANSF > Ln_SaldoDisp then
       Pv_error := 'Atencion. Saldo no Disponible ...' || PN_NUM_CUENTA_O || ' ' || PN_CODIGO_PRODUCTO;
       return;
    end if;
    
    /*Valida que no se haya generado el reverso de un comprobante ya reversado*/
    select count (*) into ln_existe
    from coopcrea.CAPTA_TRANSACCIONES_TN a
    where a.cuen_numero_cuenta = PN_NUM_CUENTA_O
    and a.movi_numero_comprob = PV_TxId
    and a.codigo_transaccion = ln_codigo_transaccion_O
    and a.codigo_producto = PN_CODIGO_PRODUCTO
    and a.deb_cre = 'D';
    
    if ln_existe > 0 then
      Pv_error := 'No se puede reversar comprobante ya reversado';
      return;
    end if; 
    
    /* PARA OBTENER EL VALOR DE LA COMISON DEPENDIENDO DEL CANAL */
    BEGIN
      SELECT A.ID_CANAL INTO ln_codigo_canal
      FROM MDT_SRP_CANAL A
      WHERE A.DESCRIPCION_CANAL = PV_CANAL;
    EXCEPTION WHEN OTHERS THEN
      Pv_error := 'El canal seleccionado no esta Disponible ...' ;
      return;
    END;

    BEGIN
      SELECT A.VALOR_COMISION INTO LN_pag_tran
      FROM MDT_PAGOSERVICIOS.MDT_SRP_COMISIONES A
      WHERE A.ID_CANAL = ln_codigo_canal
      AND A.ID_ENTIDAD = LN_ENTIDAD;
    EXCEPTION WHEN OTHERS THEN
      Pv_error := 'Error al obtener el valor de comision - canal' ;
      return;
    END;
    
    COOPCREA.PK_TRANSFERENCIA_WEB.P_TRANSACCIONES_EGRESO(sCodPrd      => PN_CODIGO_PRODUCTO,
                                                         sDescripcion => LV_Descripcion_O,
                                                         sCodTra      => ln_codigo_transaccion_O);                                                       
    
    
    /* PARA DEBITAR DE LA CUENTA DEL SOCIO */
    MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_INFO_CONTA(PN_ENTIDAD         => ln_entidad,
                                                      PN_CANAL           => ln_codigo_canal,
                                                      PN_COD_PRODUCTO    => PN_CODIGO_PRODUCTO,
                                                      PN_COD_TRANSACCION => ln_codigo_transaccion_O,
                                                      C_DATOS            => C_DATOS_CONTA,
                                                      pv_error           => Pv_error);

    if Pv_error IS NOT NULL then
       Pv_error := 'Error al obtener info contable: ' || Pv_error;
       return;
    end if;

    ln_num_trf_tmp := 0;
    LOOP
        FETCH  C_DATOS_CONTA INTO  ln_codigo_concepto_O, LV_Descripcion_O;
        exit when C_DATOS_CONTA%notfound;

        if substr(LV_Descripcion_O, 0, 3) in ('COM', 'REV') then
          ln_valor_tmp := LN_pag_tran;
        else
          ln_valor_tmp := PN_VALOR_TRANSF;
          ln_cod_concepto_tmp := ln_codigo_concepto_O;
        end if;
        PK_MDT_PAGODIRECTO.P_COMPLETATRANS(Pn_CodigoEmpresa       => LN_EMPRESA,
                                           Pn_ActividadFinanciera => LN_ACT_FINANCIERA,
                                           Pn_TipoCliente         => LN_TIPO_CLIENTE,
                                           Pn_Producto            => PN_CODIGO_PRODUCTO,
                                           Pn_Moneda              => PN_MONEDA,
                                           Pn_CodigoConcepto      => ln_codigo_concepto_O,
                                           Pv_Cuenta              => PN_NUM_CUENTA_O,
                                           Pv_Cedula              => PV_NUM_IDENTIFICACION,
                                           Pn_CodigoTrx           => ln_codigo_transaccion_O,
                                           Pv_NumeroCmpte         => PV_TxId, --REVISAR
                                           Pn_ValorEfectivo       => ln_valor_tmp,
                                           Pn_ValorCheque         => 0,
                                           Pv_Observaciones       => PV_OBSERVACION,
                                           Pn_CodigoSucursal      => LV_sucu_socio_o,
                                           Pn_CodigoAgencia       => LV_AGEN_socio_o,
                                           Pv_Maquina             => 'TERMINAL PD',
                                           Pn_CodigoUsuario       => PN_COD_USUARIO,
                                           Pn_NumeroTrx           => PN_NUMERO_TRANSACCION,
                                           Pv_CodigoError         => Pv_error,
                                           Pn_SucursalSocio       => LV_sucu_socio_o,
                                           pn_gennum              => ln_num_trf_tmp);
        if Pv_error is not null then
             return;
        end if;
        ln_num_trf_tmp := PN_NUMERO_TRANSACCION;
    end loop;    
    
        
    begin
         INSERT INTO MDT_PD_CAPTA_TRANSACCIONES_TRANSFP (CODIGO_MOVIMIENTO, CUEN_NUMERO_CUENTA, MOVI_NUMERO_COMPROB, 
                     MOVI_FECHA_TRANSA, MOVI_FECHA_SISTEMA, CODIGO_USUARIO, ABREVIADO, DEB_CRE, MOVI_ESTADO, 
                     CODIGO_TRANSACCION, MOVI_TOTAL_TRANSA, MOVI_TOTAL_EFEC, MOVI_TOTAL_CHEQ, CODIGO_PRODUCTO, 
                     CODIGO_AGENCIA, MOVI_NUM_LINEA, CUEN_NUMERO_LIBRETA, MOVI_OBSERVAC, CODIGO_MONEDA, CODIGO_EMPRESA, 
                     CODIGO_SUCURSAL, CODIGO_TIPO_CLI, CODIGO_ACT_FINANCIERA, CODIGO_CONCEPTO, CODIGO_MAQUINA, 
                     AFECTA_CAJA, SALDO_TRANSA) 
         VALUES (PN_NUMERO_TRANSACCION,
                 PN_NUM_CUENTA_O,
                 PV_TxId, 
                 sysdate,
                 sysdate,
                 PN_COD_USUARIO,
                 null,--Lv_Abreviado
                 null,--Lv_DebitoCredito
                 'N',
                 ln_codigo_transaccion_O,--Pn_CodigoTrx,
                 null,--nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0)
                 PN_VALOR_TRANSF, --nvl(Pn_ValorEfectivo,0),
                 0, --nvl(Pn_ValorCheque,0),
                 PN_CODIGO_PRODUCTO,
                 LV_agen_socio_o,
                 null,   -- 0 cuando se imprima libreta
                 null, -- '.' cuando se imprima libreta
                 nvl(Pv_ObservacioN,'.'),
                 Pn_Moneda,
                 LN_EMPRESA,
                 LV_sucu_socio_o, --Pn_CodigoSucursal,
                 LN_TIPO_CLIENTE,--Pn_TipoCliente,
                 LN_ACT_FINANCIERA, --Pn_ActividadFinanciera,
                 ln_codigo_concepto_O,--Pn_CodigoConcepto,
                 'PD TERMINAL', --Pv_Maquina,
                 null,--Lv_AfectaCaja
                 null );--Ln_SaldoTotal
      dbms_output.put_line('movimiento pendientes ok');
    exception when others then
      Pv_error:= 'Error insert MDT_PD_CAPTA_TRANSACCIONES_TRANSFP: ' || sqlerrm;
      return;
    end;    
    
    begin
      LD_FECHA_CONT := PK_MDT_PAGODIRECTO.GET_FECHA_CONTABLE(103);
      LD_FECHA_CONCILIACION := PK_MDT_PAGODIRECTO.GET_FECHA_CONCILIACION(LD_FECHA_CONT);
      
      INSERT INTO MDT_PD_CAPTA_TRANSACCIONES_TRANSF (CODIGO_EMPRESA, CODIGO_MOVIMIENTO, FECHA_DEP, CODIGO_BANCO, 
                  DUENIO_DEP, CUENTA_DEP, TIPCUE_DEP, CODIGO_SUCURSAL, CODIGO_AGENCIA, CONTABILIZADO, REVERSADO, 
                  REVERSADODC, CONCEPTOREV, CODIGO_TRANSACCION, CODIGO_CONCEPTO, FECHA_CONTABLE, FECHA_CONCILIACION, 
                  ESTADO_VALOR, FECHA_SISTEMA, CEDULA_DESTINO, TIPO_INSTITUCION_FINANCIERA, ORIGEN_ORDEN_PAGO, 
                  CONCEPTO_ORDEN_PAGO, SECUENCIA, CODIGO_USUARIO) 
      VALUES (LN_EMPRESA,
              PN_NUMERO_TRANSACCION,
              trunc(SYSDATE),
              Pn_transbanco,
              REGEXP_REPLACE(Pv_transduenio,'[^A-Za-z0-9AEIOUaeiou ]', ''),
              REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(replace
              (trim(replace(replace(upper(Pv_transcuenta),'-',''),'.','')), CHR(11)),CHR(10) 
              ),CHR(13) ),CHR(27) ),CHR(32) ),CHR(39)),
              Pv_transtipcue,
              LV_sucu_socio_o,
              LV_agen_socio_o,'SC','SR','SD','.',ln_codigo_transaccion_O,ln_cod_concepto_tmp,--null,
              LD_FECHA_CONT, LD_FECHA_CONCILIACION,
              'D',--lv_estadotran,
              SYSDATE,--ld_fechasis,
              pv_ceduladestino,
              1,--pv_tipo_IntFinan,
              '02',--pv_OrigenOrdenPago,
              '01',--pv_ConceptoOrdenPago,
              0,
              PN_COD_USUARIO
              );
      PV_FECHA_CONT := TO_CHAR(LD_FECHA_CONT, 'YYYYMMDD');
      dbms_output.put_line('movimientotransf ok');
    exception when others then
      Pv_error:= 'INSERT 2: ' || sqlerrm || ' BNC:' ||Pn_transbanco;
      return;
    end;   
                                                  
    IF (PV_IP_ORD = '' OR PV_IP_ORD IS NULL) THEN
    	lv_ip_ordenante := 'TERMINAL PD';
    END IF;
    COOPCREA.PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS(Pv_cuenumerocuentaorigen    => PN_NUM_CUENTA_O,
                                                          Pv_cuenumerocuentadestino   => Pv_transcuenta,
                                                          Pv_tranplataforma           => PV_CANAL,
                                                          Pd_tranfecha                => SYSDATE,
                                                          Pv_trandispositivo          => lv_ip_ordenante,
                                                          Pv_tranreferencia           => 'TERMINAL PD',
                                                          Pv_tranobservaciones        => PV_OBSERVACION,
                                                          Pv_transubtipo              => '(ORD) TRANSFERENCIA_PD',
                                                          Pv_serid                    => NULL,
                                                          Pv_sernombre                => NULL,
                                                          Pn_tranvalor                => PN_VALOR_TRANSF,
                                                          Pv_estadotransaccion        => NULL,
                                                          Pn_trannumeromovimiento     => PN_NUMERO_TRANSACCION,
                                                          Pv_tranmensaje              => NULL,
                                                          Pn_errorcodigo              => 0,
                                                          Pv_errortipo                => NULL,
                                                          Pv_errordescripcion         => NULL,
                                                          Pv_cliIdentificacionOrigen  => PV_NUM_IDENTIFICACION,
                                                          Pv_cliIdentificacionDestino => pv_ceduladestino,
                                                          Pv_cliNombreCompletoDestino => Pv_transduenio,
                                                          Pv_codigoInsFinanciera      => Pn_transbanco,
                                                          Pv_codigoTipoCuenta         => Pv_transtipcue,
                                                          Pv_cliCodigoCore            => Ln_CodigoSocio,
                                                          Pn_codigoMovimiento         => PN_NUMERO_TRANSACCION,
                                                          Pv_In_Out                   => 'E',
                                                          Pv_Tipo_Transf              => 'TransferenciaPD',
                                                          Pv_error                    => Pv_error);

    if Pv_error is not null then
         return;
    end if;                                                          
  END P_TRANSFERENCIAS_EGRESO;
 

  /*******************************************************************/
  /*       PARA RELIZAR TRANSFERENCIAS EXTERNAS REVERSO              */
  /*******************************************************************/  
  PROCEDURE P_TRANSFERENCIAS_EGRESO_REV(PV_NUM_IDENTIFICACION IN varchar2,
                                        PN_CODIGO_PRODUCTO    IN NUMBER,
                                        PN_MONEDA             IN NUMBER,
                                        PN_NUM_CUENTA_O       IN varchar2,
                                        PN_VALOR_TRANSF       IN NUMBER,
                                        PV_OBSERVACION        in Varchar2,
                                    
                                        pv_ceduladestino      in varchar2,
                                        Pv_transcuenta        in Varchar2,
                                        Pv_transduenio        in Varchar2,
                                        Pn_transbanco         in Varchar2,
                                        Pv_transtipcue        in Varchar2,
                                    
                                        PN_COD_USUARIO        in NUMBER default 3,
                                        PV_TxId               IN VARCHAR2 default '.',
                                        PV_CANAL              IN VARCHAR2,
                                        PV_COD_BR			  IN VARCHAR2,	
                                    
                                        PN_NUMERO_TRANSACCION out varchar2,
                                        PV_FECHA_CONT         OUT VARCHAR2,
                                        Pv_error out varchar2)
  IS
      LN_EMPRESA               NUMBER := 1;
      LN_ACT_FINANCIERA        NUMBER := 1;
      LN_TIPO_CLIENTE          NUMBER := 1;
      
      LV_sucu_socio_o          varchar2(10):=null;
      LV_agen_socio_o          varchar2(10):=null;
      LV_cuen_numero_libreta_o varchar2(10):=null;
      LV_mcli_numero_id_o      varchar2(17):=null;
      LV_nombres_o             varchar2(100):=null;
      Ln_CodigoSocio           number:=0;

      LN_pag_tran              number(10,2):=0;
      
      ln_codigo_transaccion_O  Number(4);
      ln_codigo_concepto_O     Number(4);
      LV_Descripcion_O         varchar2(200):=null;
      
      ln_codigo_canal          number;
      ln_entidad               number:=103;

      C_DATOS_CONTA   MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.ref_cursor;
      ln_valor_tmp             number;
      ln_num_trf_tmp           number;
      
      ln_existe                number := 0; 
      ln_cod_concepto_tmp      number;  
      LD_FECHA_CONT            DATE;  
      LD_FECHA_CONCILIACION    DATE;
     
      ln_reversa_comision      NUMBER := 0;
  BEGIN 
    /* CALIDACION DEL NUMERO DE CEDULA*/  
    MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_VALIDA_TRS_CONSULTA(PV_NUM_IDENTIFICACION, PN_NUM_CUENTA_O, LV_nombres_o, Pv_error);
    IF Pv_error IS NOT NULL THEN 
      RETURN;
    END IF; 
    
    /* OBTIENE LOS DATOS DEL SOCIO */                                                    
    COOPCREA.PK_TRANSFERENCIA_WEB.P_SOCIOS_CLIENTES_CUENTAS(sNumCuenta     => PN_NUM_CUENTA_O,
                                                            sCodProducto   => PN_CODIGO_PRODUCTO,
                                                            sCodSucursal   => LV_sucu_socio_o,
                                                            sCodAgencia    => LV_agen_socio_o,
                                                            sNumeroLibreta => LV_cuen_numero_libreta_o,
                                                            sNumeroId      => LV_mcli_numero_id_o,
                                                            sNombres       => LV_nombres_o,
                                                            Pn_CodigoSocio => Ln_CodigoSocio,
                                                            Pv_Error       => Pv_error);  
    IF Pv_error IS NOT NULL THEN 
      RETURN;
    END IF;
                                                                                                                 
    /* PARA OBTENER EL VALOR DE LA COMISON DEPENDIENDO DEL CANAL */
    BEGIN
      SELECT A.ID_CANAL INTO ln_codigo_canal
      FROM MDT_SRP_CANAL A
      WHERE A.DESCRIPCION_CANAL = PV_CANAL;
    EXCEPTION WHEN OTHERS THEN
      Pv_error := 'El canal seleccionado no esta Disponible ...' ;
      return;
    END;

    BEGIN
      SELECT A.VALOR_COMISION INTO LN_pag_tran
      FROM MDT_PAGOSERVICIOS.MDT_SRP_COMISIONES A
      WHERE A.ID_CANAL = ln_codigo_canal
      AND A.ID_ENTIDAD = LN_ENTIDAD;
    EXCEPTION WHEN OTHERS THEN
      Pv_error := 'Error al obtener el valor de comision - canal' ;
      return;
    END;
    
    COOPCREA.PK_TRANSFERENCIA_WEB.P_TRANSACCIONES_INGRESO(sCodPrd      => PN_CODIGO_PRODUCTO,
                                                         sDescripcion => LV_Descripcion_O,
                                                         sCodTra      => ln_codigo_transaccion_O);
                                                         
    MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_INFO_CONTA(PN_ENTIDAD         => ln_entidad,
                                                      PN_CANAL           => ln_codigo_canal,
                                                      PN_COD_PRODUCTO    => PN_CODIGO_PRODUCTO,
                                                      PN_COD_TRANSACCION => ln_codigo_transaccion_O,
                                                      C_DATOS            => C_DATOS_CONTA,
                                                      pv_error           => Pv_error);

    if Pv_error IS NOT NULL then
       Pv_error := 'Error al obtener info contable: ' || Pv_error;
       return;
    end if;

    /*Valida que no se haya generado el reverso de un comprobante ya reversado*/
    select count (*) into ln_existe
    from coopcrea.CAPTA_TRANSACCIONES_TN a
    where a.cuen_numero_cuenta = PN_NUM_CUENTA_O
    and a.movi_numero_comprob = PV_TxId
    and a.codigo_transaccion = ln_codigo_transaccion_O
    and a.codigo_producto = PN_CODIGO_PRODUCTO
    and a.deb_cre = 'C';
      
    if ln_existe > 0 then
      Pv_error := 'No se puede reversar comprobante ya reversado';
      return;
    end if;
    
   
    /* Reversos de las comisiones*/
    begin
	    SELECT count(*) INTO ln_reversa_comision    
	    FROM MDT_PAGOSERVICIOS.MDT_PD_RESP_TRANS   
	    WHERE CODIGO  = PV_COD_BR 
	    AND REVERSA_COMISION = 1;	
	EXCEPTION WHEN OTHERS THEN
		ln_reversa_comision := 1;
	END;
   
    ln_num_trf_tmp := 0;
    LOOP
        FETCH  C_DATOS_CONTA INTO  ln_codigo_concepto_O, LV_Descripcion_O;
        exit when C_DATOS_CONTA%notfound;

        if (instr(LV_Descripcion_O, 'COMISION') > 0) then
          ln_valor_tmp := LN_pag_tran;
          IF ln_reversa_comision = 0 THEN 
          	ln_valor_tmp := 0;
          END IF;
        else
          ln_valor_tmp := PN_VALOR_TRANSF;
          ln_cod_concepto_tmp := ln_codigo_concepto_O;
        end if;
       
        IF ln_valor_tmp > 0 then
	        PK_MDT_PAGODIRECTO.P_COMPLETATRANS(Pn_CodigoEmpresa       => LN_EMPRESA,
	                                           Pn_ActividadFinanciera => LN_ACT_FINANCIERA,
	                                           Pn_TipoCliente         => LN_TIPO_CLIENTE,
	                                           Pn_Producto            => PN_CODIGO_PRODUCTO,
	                                           Pn_Moneda              => PN_MONEDA,
	                                           Pn_CodigoConcepto      => ln_codigo_concepto_O,
	                                           Pv_Cuenta              => PN_NUM_CUENTA_O,
	                                           Pv_Cedula              => PV_NUM_IDENTIFICACION,
	                                           Pn_CodigoTrx           => ln_codigo_transaccion_O,
	                                           Pv_NumeroCmpte         => PV_TxId, --REVISAR
	                                           Pn_ValorEfectivo       => ln_valor_tmp,
	                                           Pn_ValorCheque         => 0,
	                                           Pv_Observaciones       => PV_OBSERVACION,
	                                           Pn_CodigoSucursal      => LV_sucu_socio_o,
	                                           Pn_CodigoAgencia       => LV_AGEN_socio_o,
	                                           Pv_Maquina             => 'TERMINAL PD',
	                                           Pn_CodigoUsuario       => PN_COD_USUARIO,
	                                           Pn_NumeroTrx           => PN_NUMERO_TRANSACCION,
	                                           Pv_CodigoError         => Pv_error,
	                                           Pn_SucursalSocio       => LV_sucu_socio_o,
	                                           pn_gennum              => ln_num_trf_tmp);
	      END IF;
        if Pv_error is not null then
             Pv_error:= 'Error 1020: ' || Pv_error;
             return;
        end if;
        ln_num_trf_tmp := PN_NUMERO_TRANSACCION;
    end loop;
        
    begin
         INSERT INTO MDT_PD_CAPTA_TRANSACCIONES_TRANSFP VALUES ( PN_NUMERO_TRANSACCION,
                                                          PN_NUM_CUENTA_O,
                                                          PV_TxId,
                                                          sysdate,
                                                          sysdate,
                                                          PN_COD_USUARIO,
                                                          null,--Lv_Abreviado
                                                          null,--Lv_DebitoCredito
                                                          'N',
                                                          ln_codigo_transaccion_O,--Pn_CodigoTrx,
                                                          null,--nvl(Pn_ValorEfectivo,0)+nvl(Pn_ValorCheque,0)
                                                          PN_VALOR_TRANSF, --nvl(Pn_ValorEfectivo,0),
                                                          0, --nvl(Pn_ValorCheque,0),
                                                          PN_CODIGO_PRODUCTO,
                                                          LV_agen_socio_o,
                                                          null,   -- 0 cuando se imprima libreta
                                                          null, -- '.' cuando se imprima libreta
                                                          nvl(Pv_ObservacioN,'.'),
                                                          Pn_Moneda,
                                                          LN_EMPRESA,
                                                          LV_sucu_socio_o, --Pn_CodigoSucursal,
                                                          LN_TIPO_CLIENTE,--Pn_TipoCliente,
                                                          LN_ACT_FINANCIERA, --Pn_ActividadFinanciera,
                                                          ln_codigo_concepto_O,--Pn_CodigoConcepto,
                                                          'PD TERMINAL', --Pv_Maquina,
                                                          null,--Lv_AfectaCaja
                                                          null );--Ln_SaldoTotal
      dbms_output.put_line('movimiento pendientes ok');
    exception when others then
      Pv_error:= 'INSERT 1' || sqlerrm;
      return;
    end;    
    
    begin
      LD_FECHA_CONT := PK_MDT_PAGODIRECTO.GET_FECHA_CONTABLE(103);
      LD_FECHA_CONCILIACION := PK_MDT_PAGODIRECTO.GET_FECHA_CONCILIACION(LD_FECHA_CONT);
     
      INSERT INTO MDT_PD_CAPTA_TRANSACCIONES_TRANSF (CODIGO_EMPRESA, CODIGO_MOVIMIENTO, FECHA_DEP, CODIGO_BANCO, 
                  DUENIO_DEP, CUENTA_DEP, TIPCUE_DEP, CODIGO_SUCURSAL, CODIGO_AGENCIA, CONTABILIZADO, REVERSADO, 
                  REVERSADODC, CONCEPTOREV, CODIGO_TRANSACCION, CODIGO_CONCEPTO, FECHA_CONTABLE, FECHA_CONCILIACION, 
                  ESTADO_VALOR, FECHA_SISTEMA, CEDULA_DESTINO, TIPO_INSTITUCION_FINANCIERA, ORIGEN_ORDEN_PAGO, 
                  CONCEPTO_ORDEN_PAGO, SECUENCIA, CODIGO_USUARIO) 
      VALUES(LN_EMPRESA,
              PN_NUMERO_TRANSACCION,
              TRUNC(SYSDATE),
              Pn_transbanco,
              REGEXP_REPLACE(Pv_transduenio,'[^A-Za-z0-9AEIOUaeiou ]', ''),
              REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(replace
              (trim(replace(replace(upper(Pv_transcuenta),'-',''),'.','')), CHR(11)),CHR(10) 
              ),CHR(13) ),CHR(27) ),CHR(32) ),CHR(39)),
              Pv_transtipcue,
              LV_sucu_socio_o,
              LV_agen_socio_o,'SC','SR','SD','.',ln_codigo_transaccion_O,ln_cod_concepto_tmp,--null,
              LD_FECHA_CONT, LD_FECHA_CONCILIACION,--ld_fechavalor,
              'D',--lv_estadotran,
              SYSDATE,--ld_fechasis,
              pv_ceduladestino,
              1,--pv_tipo_IntFinan,
              '02',--pv_OrigenOrdenPago,
              '01',--pv_ConceptoOrdenPago,
              0,
              PN_COD_USUARIO
              );
      PV_FECHA_CONT := TO_CHAR(LD_FECHA_CONT, 'YYYYMMDD');
      dbms_output.put_line('movimientotransf ok');
    exception when others then
      Pv_error:= 'INSERT 2: MDT_PD_CAPTA_TRANSACCIONES_TRANSF: ' || sqlerrm;
      /*Pv_error:= 'INSERT 2 datos: ' || LN_EMPRESA || ' ' ||
              PN_NUMERO_TRANSACCION || ' ' ||
              TRUNC(SYSDATE) || ' ' ||
              Pn_transbanco || ' ' ||
              REGEXP_REPLACE(Pv_transduenio,'[^A-Za-z0-9AEIOUaeiou ]', '') || ' ' ||
              REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(replace
              (trim(replace(replace(upper(Pv_transcuenta),'-',''),'.','')), CHR(11)),CHR(10) 
              ),CHR(13) ),CHR(27) ),CHR(32) ),CHR(39)) || ' ' ||
              Pv_transtipcue || ' ' ||
              LV_sucu_socio_o || ' ' ||
              LV_agen_socio_o || ' ' ||
              --'SC','SR','SD','.'
              ln_codigo_transaccion_O || ' ' ||
              ln_cod_concepto_tmp || ' ' ||
              LD_FECHA_CONT || ' ' ||
              SYSDATE || ' ' ||
              pv_ceduladestino || ' ' ||
              PN_COD_USUARIO;*/
      return;
    end;
    
                                                      
                                                             
    COOPCREA.PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS(Pv_cuenumerocuentaorigen    => PN_NUM_CUENTA_O,
                                                          Pv_cuenumerocuentadestino   => Pv_transcuenta,
                                                          Pv_tranplataforma           => PV_CANAL,
                                                          Pd_tranfecha                => SYSDATE,
                                                          Pv_trandispositivo          => 'TERMINAL PD',
                                                          Pv_tranreferencia           => 'TERMINAL PD',
                                                          Pv_tranobservaciones        => PV_OBSERVACION,
                                                          Pv_transubtipo              => '(ORD) TRANSFERENCIA_PD',
                                                          Pv_serid                    => NULL,
                                                          Pv_sernombre                => NULL,
                                                          Pn_tranvalor                => PN_VALOR_TRANSF,
                                                          Pv_estadotransaccion        => NULL,
                                                          Pn_trannumeromovimiento     => PN_NUMERO_TRANSACCION,
                                                          Pv_tranmensaje              => NULL,
                                                          Pn_errorcodigo              => 0,
                                                          Pv_errortipo                => NULL,
                                                          Pv_errordescripcion         => NULL,
                                                          Pv_cliIdentificacionOrigen  => PV_NUM_IDENTIFICACION,
                                                          Pv_cliIdentificacionDestino => pv_ceduladestino,
                                                          Pv_cliNombreCompletoDestino => Pv_transduenio,
                                                          Pv_codigoInsFinanciera      => Pn_transbanco,
                                                          Pv_codigoTipoCuenta         => Pv_transtipcue,
                                                          Pv_cliCodigoCore            => Ln_CodigoSocio,
                                                          Pn_codigoMovimiento         => PN_NUMERO_TRANSACCION,
                                                          Pv_In_Out                   => 'I',
                                                          Pv_Tipo_Transf              => 'TransferenciaPD REV',
                                                          Pv_error                    => Pv_error);

    if Pv_error is not null then
         return;
    end if;                                                          
  END P_TRANSFERENCIAS_EGRESO_REV;


 --===========================================================================
 --Descripcion: Obtiene las entidades que estan asociadas para pago directo
 --===========================================================================     
    PROCEDURE P_PD_OBTENER_INSTI(C_INSTI      out ref_cursor,
                               pv_error         out  varchar2)
      IS
      BEGIN
    
        OPEN C_INSTI FOR
          SELECT * FROM MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD
         WHERE ACTIVO = 'S';
      EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al generar la secuencia.' || sqlerrm;
    END P_PD_OBTENER_INSTI;
  --===========================================================================
   --Descripcion: Obtiene tipo de cuentas que son necesarias para armar la trama
 --===========================================================================  

  PROCEDURE P_TIPOS_CUENTAS_FINANCIERAS(C_TIPOSCUENTASFINAN  OUT ref_cursor,
                                        PV_ERROR             OUT VARCHAR2)
  IS
  BEGIN    
    begin
        OPEN C_TIPOSCUENTASFINAN FOR
          SELECT "DESC", NOMBRE FROM MDT_PAGOSERVICIOS.MDT_PD_TIPOCUENTA 
          ORDER BY CODIGO;
    exception when no_data_found then
      PV_ERROR := 'Atencion. No existen Instituciones con ese tipo de Institucion...';
    end;
  END P_TIPOS_CUENTAS_FINANCIERAS;

  --=============================================================================
 --Descripcion: Buscar institucion asociada a pago directo por nombre
  --==============================================================================
 

  PROCEDURE P_BUSCA_INST_FINANCIERAS(Pv_nombre_insitucion  in varchar2,
                                     C_INSTFINAN           OUT ref_cursor,
                                     PV_ERROR              OUT VARCHAR2)
  IS
  BEGIN    
    begin
        OPEN C_INSTFINAN FOR
        
          SELECT NOMBRE, ENT FROM MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD 
           WHERE NOMBRE LIKE UPPER('%' || Pv_nombre_insitucion || '%')
         --  AND TIPO=Pn_CodigoInstFinan
		 and ACTIVO = 'S'
           ORDER BY NOMBRE;
            
    exception when no_data_found then
      PV_ERROR := 'Atencion. No existen Instituciones...';
    end;
  END P_BUSCA_INST_FINANCIERAS;
  
  --==============================================================================
 --Descripcion: Obtiene informacion de una transaccion por codigo de usuario 
  --==============================================================================

  PROCEDURE P_BUSCA_TRANSACCION_PD(Pn_CodigoEmpresa  in number,
                                    Pn_CodigoUsuario  in number,   
                                    C_TRANSAC_USUARIO OUT ref_cursor)
  IS
  BEGIN
    OPEN C_TRANSAC_USUARIO FOR        
      SELECT CODIGO_MOVIMIENTO,MOVI_NUMERO_COMPROB,CUEN_NUMERO_CUENTA,MOVI_TOTAL_EFEC,MOVI_FECHA_TRANSA 
      FROM MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSFP
      WHERE CODIGO_USUARIO=Pn_CodigoUsuario
      AND CODIGO_EMPRESA=Pn_CodigoEmpresa
      ORDER BY MOVI_FECHA_TRANSA DESC;
  END P_BUSCA_TRANSACCION_PD;

  --==================================================
  --==================================================
   --==================================================
  --==================================================

  PROCEDURE P_CARGA_TRANSAC_BUSQ_PD(Pn_CodigoEmpresa     in number,
                                     Pn_CodigoMovimiento  in number,   
                                     Pv_moviNumeroComprob in varchar2,
                                     C_TRANSAC_BUSQ_SPI   OUT ref_cursor)
  IS
  BEGIN
    OPEN C_TRANSAC_BUSQ_SPI FOR
      SELECT  B.*,
      C.FECHA_DEP,C.TIPO_INSTITUCION_FINANCIERA,C.CUENTA_DEP,C.DUENIO_DEP,C.CODIGO_BANCO,C.TIPCUE_DEP,C.CODIGO_SUCURSAL,
        C.CODIGO_AGENCIA,c.fecha_dep as FECHA_VALOR,C.CEDULA_DESTINO,C.ORIGEN_ORDEN_PAGO,C.CONCEPTO_ORDEN_PAGO
      FROM MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSFP B, MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSF C
      WHERE  B.CODIGO_MOVIMIENTO=C.CODIGO_MOVIMIENTO
      AND b.codigo_movimiento = Pn_CodigoMovimiento
      AND    b.movi_numero_comprob = Pv_moviNumeroComprob
      AND    b.codigo_empresa = Pn_CodigoEmpresa;
  exception when no_data_found then
    null;
    --PV_ERROR := 'Atencion. No existen datos...';
  END P_CARGA_TRANSAC_BUSQ_PD;  


  --==================================================================================
 --Descripcion: Obtiene secuencia de las transacciones realizadas por pago directo
  --==================================================================================
 
     PROCEDURE P_SEQ_PAGODIRECTO(C_SECUENCIA      out ref_cursor,
                               pv_error         out  varchar2)
      IS
      BEGIN
    
        OPEN C_SECUENCIA FOR
          SELECT LPAD(mdt_pagoservicios.SEQ_MDT_PAGODIRECTO.nextval,6, '0') SECUENCIA FROM DUAL;
      EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al generar la secuencia.' || sqlerrm;
    END P_SEQ_PAGODIRECTO;
 --======================================================================================
   --Descripcion: Guarda favoritos para las transacciones.
 --======================================================================================
   /*
 PROCEDURE P_GRABA_CUENTA_DEST_TR_PD(PV_OPCION                    IN VARCHAR2,
                                       PN_CODIGO_SOCIO_ORIGEN       IN NUMBER, --CODIGO DEL SOCIO QUE TRANSFIERE
                                       PV_TIPO                      IN VARCHAR2, --C=CUENTA, T=TARJETA DE CREDITO
                                       PV_ALIAS_CUENTA_DESTINO      IN VARCHAR2, --NOMBRE LA CUENTA DESTINO DE LA TRANSF
                                       PV_NOMBRE_INSTFINAN_DESTINO  IN VARCHAR2, 
                                       PV_NOMBRE_BENEF_DESTINO      IN VARCHAR2, 
                                       PV_TIPOID_BENEF_DESTINO      IN VARCHAR2, 
                                       PV_NUMEROID_BENEF_DESTINO    IN VARCHAR2, 
                                       PV_TIPOCTA_BENEF_DESTINO     IN VARCHAR2, 
                                       PV_NUMEROCTA_BENEF_DESTINO   IN VARCHAR2, 
                                       PV_E_MAIL                    IN VARCHAR2,
                                       Pn_numero_id                 in number,
                                       Pn_COD_INST                  in VARCHAR2,
                                       Pn_TELE_DESTINO				in VARCHAR2,
                                       PV_ERROR                     out varchar2)
  IS
      ln_existe_cuenta     number:=0;
      ln_numero_id         number:=0;
      ln_valida_mail       number:=0;
      Lv_habilitado        varchar2(1):='N';
  BEGIN   

      --Valida mail
      ln_valida_mail:=COOPCREA.f_valida_email(PV_E_MAIL);
      if ln_valida_mail=0 then
         pv_error:='El formato del E-MAIL es incorrecto....!!! ';
         return;
      end if;
      --valida documento de identificacion
      if PV_TIPOID_BENEF_DESTINO in ('C','R') then 
          begin
              COOPCREA.p_valida_cedula_ruc(PV_NUMEROID_BENEF_DESTINO,
                                  Lv_habilitado,
                                  pv_error);
              
              IF PV_ERROR IS NOT NULL THEN 
                 pv_error:='Error al validar el numero de identificacion.. revice la informacion.';
                 RETURN;
              END IF;
              
              if lv_habilitado='N' then 
                 pv_error:='Numero de Identificacion del Beneficiario esta incorrecto...';
                 return;
              end if;
          end;      
      end if;        
          
      IF PV_OPCION='N' then 
          --verfica que aun no exista creada la cuenta indicada.
          select count(*)
          into ln_existe_cuenta
          from MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD
          where codigo_socio_Origen=Pn_codigo_socio_origen
          and NUMEROCTA_BENEF_DESTINO=PV_NUMEROCTA_BENEF_DESTINO
          and tipocta_benef_destino=PV_TIPOCTA_BENEF_DESTINO;      

          if ln_existe_cuenta>0 then 
             pv_error:='La cuenta ingresada ya se encuentra registrada.. ';
             return;
          end if;
          
          --genera el nuevo numero de id para la cuenta.
          select nvl(MAX(ID),0)+1
          into ln_numero_id 
          from MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD
          where codigo_socio_origen=Pn_codigo_socio_origen;
          begin                          
              insert into MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD values (Pn_codigo_socio_origen, 
                                                               PV_TIPO, 
                                                               Pv_alias_cuenta_destino, 
                                                               Pv_nombre_instfinan_destino, 
                                                               Pv_nombre_benef_destino, 
                                                               Pv_tipoid_benef_destino, 
                                                               Pv_numeroid_benef_destino, 
                                                               Pv_tipocta_benef_destino, 
                                                               Pv_numerocta_benef_destino, 
                                                               Pv_e_mail,
                                                               ln_numero_id,
                                                               sysdate,
                                                               Pn_COD_INST, 
                                                               Pn_TELE_DESTINO); 
insert into MDT_CAUDI_CAPTA_CUEN_TRANS_WEB_EXT_PD values (Pn_codigo_socio_origen, 
                                                               PV_TIPO,
                                                               Pv_alias_cuenta_destino, 
                                                               Pv_nombre_instfinan_destino, 
                                                               Pv_nombre_benef_destino, 
                                                               Pv_tipoid_benef_destino, 
                                                               Pv_numeroid_benef_destino, 
                                                               Pv_tipocta_benef_destino, 
                                                               Pv_numerocta_benef_destino, 
                                                               Pv_e_mail,
                                                               ln_numero_id,
                                                               sysdate,
                                                               'I',
                                                               Pn_COD_INST,
                                                               Pn_TELE_DESTINO);                                                               
           exception when others then 
               if SQLCODE=-1 then --error primary key
                 PV_ERROR:='Ya existe registrada una cuenta destino con el nombre: ' || Pv_alias_cuenta_destino; 
               else
                 PV_ERROR:='-PK_PAGINA_WEB.P_GRABA_CUENTA_DEST_Tr_Ext- Error al guardar cuenta destino para transf. interna ' || sqlerrm;
               end if;
           end;
      END IF; 

      --modifica cuentas
      IF PV_OPCION='M' then 
          --primero elimina la cuenta existente
          delete from MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD
          where codigo_socio_Origen=Pn_codigo_socio_origen
          and id=Pn_numero_id;
          
          --verfica que aun no exista creada la cuenta indicada.
          select count(*)
          into ln_existe_cuenta
          from MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD
          where codigo_socio_Origen=Pn_codigo_socio_origen
          and NUMEROCTA_BENEF_DESTINO=PV_NUMEROCTA_BENEF_DESTINO
          and tipocta_benef_destino=PV_TIPOCTA_BENEF_DESTINO;      

          if ln_existe_cuenta>0 then 
             pv_error:='La cuenta ingresada ya se encuentra registrada.. ';
             return;
          end if;
          
          begin                          
              insert into MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD values (Pn_codigo_socio_origen, 
                                                               PV_TIPO,
                                                               Pv_alias_cuenta_destino, 
                                                               Pv_nombre_instfinan_destino, 
                                                               Pv_nombre_benef_destino, 
                                                               Pv_tipoid_benef_destino, 
                                                               Pv_numeroid_benef_destino, 
                                                               Pv_tipocta_benef_destino, 
                                                               Pv_numerocta_benef_destino, 
                                                               Pv_e_mail,
                                                               Pn_numero_id,
                                                               sysdate,
                                                               Pn_COD_INST,
                                                               Pn_TELE_DESTINO);
   insert into MDT_CAUDI_CAPTA_CUEN_TRANS_WEB_EXT_PD values (Pn_codigo_socio_origen, 
                                                               PV_TIPO,
                                                               Pv_alias_cuenta_destino, 
                                                               Pv_nombre_instfinan_destino, 
                                                               Pv_nombre_benef_destino, 
                                                               Pv_tipoid_benef_destino, 
                                                               Pv_numeroid_benef_destino, 
                                                               Pv_tipocta_benef_destino, 
                                                               Pv_numerocta_benef_destino, 
                                                               Pv_e_mail,
                                                               ln_numero_id,
                                                               sysdate,
                                                               'M',
	                                                           Pn_COD_INST,
	                                                           Pn_TELE_DESTINO);
           exception when others then 
               if SQLCODE=-1 then --error primary key
                 PV_ERROR:='Ya existe registrada una cuenta destino con el nombre: ' || Pv_alias_cuenta_destino; 
               else
                 PV_ERROR:='-PK_PAGINA_WEB.P_GRABA_CUENTA_DEST_Tr_Ext- Error al guardar cuenta destino para transf. interna ' || sqlerrm;
               end if;
           end;
      END IF; 

      --Elimina cuenta
      IF PV_OPCION='E' then 
          --primero elimina la cuenta existente
          begin
           
          insert into MDT_CAUDI_CAPTA_CUEN_TRANS_WEB_EXT_PD 
            select vv.codigo_socio_origen,
           vv.tipo,
           vv.alias_cuenta_destino,
           vv.nombre_instfinan_destino,
           vv.nombre_benef_destino,
           vv.tipoid_benef_destino,
           vv.numeroid_benef_destino,
           vv.tipocta_benef_destino,
           vv.numerocta_benef_destino,
           vv.e_mail,
           vv.id,
           vv.fecha_sistema,'E', 
           vv.CODIGO_INSTITUCION,
           vv.TELEFONO_DESTINO
        from MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD vv
                    where codigo_socio_Origen=Pn_codigo_socio_origen
                    and id=Pn_numero_id;
                    
          delete from MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD
            where codigo_socio_Origen=Pn_codigo_socio_origen
            and id=Pn_numero_id;
          exception when others then 
            pv_error:='No se puede eliminar cuenta indicada.. ' || sqlerrm;
            return;
          end;
      END IF;
      
  EXCEPTION WHEN OTHERS THEN
      PV_ERROR:='-PK_PAGINA_WEB.P_GRABA_CUENTA_DEST_TR_EXT- Error general.. ' || sqlerrm; 
  END P_GRABA_CUENTA_DEST_TR_PD;
 
 --======================================================================================
 --Descripcion: Obtiene favoritos guardados
 --======================================================================================
 
PROCEDURE P_CONS_CUENTAS_TRANSF_PD(PN_CODIGO_EMPRESA        IN NUMBER,
                                      PN_CODIGO_SOCIO          IN NUMBER,
                                      PV_TIPO                  IN VARCHAR2, --C=CUENTA, T=TARJETA DE CREDITO
                                      C_CONSULTAS              out ref_cursor,
                                      PV_ERROR                 out varchar2)
                                
  IS
    Lv_Cedula                    varchar2(30):=null;
    lv_Mensajeria                varchar2(1000):=NULL;
    lv_Mensajeria1               varchar2(1000):=NULL;
    ln_num_cred_vigentes         number:=0;
    ln_num_polizas               number:=0;
    lv_error                     varchar2(200):=null;
    lv_continua                  varchar2(1):=null;
  BEGIN     
      OPEN C_CONSULTAS FOR
       SELECT C.*, (SELECT NOMBRE FROM MDT_PD_TIPOCUENTA WHERE CODIGO=TIPOCTA_BENEF_DESTINO) DESC_TIP_CTA
	   FROM MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD C
      WHERE CODIGO_SOCIO_ORIGEN=PN_CODIGO_SOCIO
      AND TIPO=PV_TIPO 
      order by ALIAS_CUENTA_DESTINO;
  EXCEPTION WHEN OTHERS THEN
      PV_ERROR:='Error al obtener las cuentas destino del socio. ' || sqlerrm;
  END P_CONS_CUENTAS_TRANSF_PD;
 
 --======================================================================================
 --Descripcion: Obtiene datos para la impresion de comprobante
 --====================================================================================== 
 
   PROCEDURE P_DATOS_CUENTA_DESTINO_PD(pn_codigo_socio             IN NUMBER,
                                       pv_tipo                     IN VARCHAR2,
                                       pv_numerocta_benef_destino  IN VARCHAR2,
                                       C_CONSULTAS                 out ref_cursor,
                                       PV_ERROR                    out varchar2)
                                
  IS
  BEGIN     
      OPEN C_CONSULTAS FOR
          select alias_cuenta_destino, 
          nombre_instfinan_destino,
          c.tipocta_benef_destino,
          (select "DESC" 
          from MDT_PD_TIPOCUENTA
          where codigo=c.tipocta_benef_destino) tipo_cuenta,
          (select NOMBRE 
          from MDT_PD_TIPOCUENTA
          where codigo=c.tipocta_benef_destino) descripcion_tipo_cuenta,
          numerocta_benef_destino, telefono_destino,
          nombre_benef_destino,tipoid_benef_destino,
          numeroid_benef_destino, e_mail, codigo_institucion          
          from MDT_CAPTA_CUENTAS_TRANSF_FAVORITOS_PD C          
          WHERE CODIGO_SOCIO_ORIGEN=pn_codigo_socio
          AND TIPO=pv_tipo
          and numerocta_benef_destino=pv_numerocta_benef_destino;
  EXCEPTION WHEN OTHERS THEN
      PV_ERROR:='Error al obtener los dato de la cuenta... ' || sqlerrm;
  END P_DATOS_CUENTA_DESTINO_PD;
 */
 --======================================================================================
 --Descripcion: Obtiene valor de las comisiones para los diferentes canales
 --======================================================================================  

PROCEDURE P_INFO_COMISION(pn_canal IN NUMBER,
                        pn_codigo_ip  in number, 
                        C_DATOS_CUENTA       out ref_cursor,
                        pv_error      out  varchar2)
  IS 
  BEGIN		
		OPEN C_DATOS_CUENTA FOR
         SELECT msc2.VALOR_COMISION
         FROM MDT_PAGOSERVICIOS.MDT_SRP_COMISIONES msc2  
         WHERE msc2.ID_ENTIDAD = pn_codigo_ip
        AND msc2.ID_CANAL = pn_canal;	
		 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales.' || sqlerrm;
  END P_INFO_COMISION; 

 --===========================================================================
 --Descripcion: Obtiene tipo de cuentas que existan para hacer una transferencia por pago directo
 --===========================================================================
 
  PROCEDURE P_TIPOS_CUENTAS_FINANCIERAS_APPWEB(C_TIPOSCUENTASFINAN  OUT ref_cursor,
                                        PV_ERROR             OUT VARCHAR2)
  IS
  BEGIN    
    begin
        OPEN C_TIPOSCUENTASFINAN FOR
          SELECT CODIGO, NOMBRE FROM MDT_PAGOSERVICIOS.MDT_PD_TIPOCUENTA 
          ORDER BY CODIGO;
    exception when no_data_found then
      PV_ERROR := 'Atencion. No existen Instituciones con ese tipo de Institucion...';
    end;
  END P_TIPOS_CUENTAS_FINANCIERAS_APPWEB;
/*
  --=============================================================================
  --Descripcion: Obtiene datos para la impresion de comprobante
  --==============================================================================  
 
   PROCEDURE P_DATOS_IMPRIME_PD(pv_tipo              IN VARCHAR2,
                                pn_codigo_movimiento IN NUMBER,
                                C_CONSULTAS          out ref_cursor,
                                PV_ERROR             out varchar2)
                                
  IS
  BEGIN     
      OPEN C_CONSULTAS FOR
          select           
          (select descripcion  from COOPCREA.conf_productos
          where codigo_producto= ctp.codigo_producto
          and codigo_act_financiera=1) cuen_nombre,          
          ccs.cuen_saldo_disp,
          ctp.cuen_numero_cuenta,          
          s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat ||' '|| s.mcli_nombres  nombre_socio,
          s.mcli_numero_id,                    
          catt.cuenta_dep,          
          (SELECT (SELECT NOMBRE FROM MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD mpe WHERE mpe.ENT = ctt.CODIGOINSFINANCIERA)
          FROM COOPCREA.CAPTA_TRAMAS_TRANSFER_IN_OUT ctt WHERE ctt.CODIGO_MOVIMIENTO = pn_codigo_movimiento) nombre_ins_financiera,          
          catt.tipcue_dep,       
          (select nombre from mdt_pd_tipocuenta tc
          where tc."DESC" = catt.tipcue_dep) descripcion_tipo_cuenta,          
          catt.codigo_banco,catt.duenio_dep,catt.cedula_destino,            
          (select alias_cuenta_destino from mdt_capta_cuentas_transf_favoritos_pd
          where codigo_socio_origen=s.codigo_socio 
          and tipo=pv_tipo
          and numeroid_benef_destino=catt.cedula_destino
          and codigo_institucion=catt.codigo_banco
          AND NUMEROCTA_BENEF_DESTINO = catt.CUENTA_DEP 
          and tipocta_benef_destino = (SELECT mpt.codigo FROM MDT_PD_TIPOCUENTA 
          mpt WHERE mpt."DESC" = catt.tipcue_dep)) alias_cuenta_destino,   
          (select e_mail from mdt_capta_cuentas_transf_favoritos_pd
          where codigo_socio_origen=s.codigo_socio 
          and tipo=pv_tipo
          and numeroid_benef_destino=catt.cedula_destino
          and codigo_institucion=catt.codigo_banco
          AND NUMEROCTA_BENEF_DESTINO = catt.CUENTA_DEP 
          and tipocta_benef_destino = (SELECT mpt.codigo FROM MDT_PD_TIPOCUENTA 
          mpt WHERE mpt."DESC" = catt.tipcue_dep)) e_mail,       --
          (select tranobservaciones from COOPCREA.capta_tramas_transfer_in_out
           where trannumeromovimiento=catt.codigo_movimiento) observaciones,
           ctp.movi_total_efec,                  
           (select ban_deb_costo_transf
          from COOPCREA.con_bancos_sec
          where ban_codigo=1) costo_transferencia,          
          (select nvl((select ban_deb_costo_transf
          from COOPCREA.con_bancos_sec
          where ban_codigo=1),0) + nvl(ctp.movi_total_efec,0) from dual) total_debita
          from MDT_PD_CAPTA_TRANSACCIONES_TRANSF catt,
               MDT_PD_CAPTA_TRANSACCIONES_TRANSFP ctp, 
               COOPCREA.capta_cuentas_socios ccs,
               COOPCREA.socios s
          where catt.codigo_movimiento=pn_codigo_movimiento
          and catt.codigo_movimiento = ctp.codigo_movimiento
          and ctp.cuen_numero_cuenta = ccs.cuen_numero_cuenta
          and ctp.codigo_producto=ccs.codigo_producto
          and s.codigo_socio = ccs.codigo_socio;
  EXCEPTION WHEN OTHERS THEN
      PV_ERROR:='Error al obtener los datos para la impresion... ' || sqlerrm;
  END P_DATOS_IMPRIME_PD;
 */
 --=============================================================================
  --Descripcion: Verifica si la cuenta seleccionada es por PD o por SPI
 --=============================================================================
PROCEDURE P_PAGODIRECTO(pn_codigo 		IN varchar2,                        	
                        PV_PAGODIRECTO   out varchar2,
                        pv_error      	out  varchar2)
  IS 
  BEGIN				
         SELECT COUNT(*)
         INTO PV_PAGODIRECTO
         FROM MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD 
        WHERE CUENTA_CORRIENTE = pn_codigo 
       AND ACTIVO = 'S';		 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener cuenta de pago directo.' || sqlerrm;
  END P_PAGODIRECTO; 

 --===========================================================================
  --Descripcion: Obtiene ent de cuenta seleccionada
 --=========================================================================== 
 
 PROCEDURE P_TIPOCUENTA(pn_codigo 			 IN varchar2,                        	
                        PV_TIPOINSTITUCION   out varchar2,
                        pv_error      		 out  varchar2)
  IS 
  BEGIN				        
         SELECT ENT
         INTO PV_TIPOINSTITUCION
         FROM MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD 
        WHERE CUENTA_CORRIENTE = pn_codigo ;		 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener tipo de cuenta.' || sqlerrm;
  END P_TIPOCUENTA; 

 --===========================================================================
  --Descripcion: Obtiene descripcion de cuenta seleccionada
 --=========================================================================== 
 
 PROCEDURE P_TIPOCUENTADES(pn_codigo 			 IN varchar2,                        	
                        PV_TIPOINSTITUCION   out varchar2,
                        pv_error      		 out  varchar2)
  IS 
  BEGIN				        
         SELECT "DESC"
         INTO PV_TIPOINSTITUCION
         FROM MDT_PAGOSERVICIOS.MDT_PD_TIPOCUENTA 
        WHERE CODIGO_SPI = pn_codigo ;		 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener tipo de cuenta.' || sqlerrm;
  END P_TIPOCUENTADES; 

 --===========================================================================
  --Descripcion: Obtiene descripcion del codigo de error retornado en la respuesta
 --=========================================================================== 
 
  PROCEDURE P_TIPOERROREM(pn_codigo 			 IN varchar2,                        	
                        PV_DESERROR   out varchar2,
                        pv_error      		 out  varchar2)
  IS 
  BEGIN				        
         SELECT DESCRIPCION
         INTO PV_DESERROR
         FROM MDT_PAGOSERVICIOS.MDT_PD_RESP_TRANS   
        WHERE CODIGO  = pn_codigo 
       	AND ROWNUM <=1;		 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener error de banred.' || sqlerrm;
  END P_TIPOERROREM; 

 --===========================================================================
   --Descripcion: Tipo de errores que exite en la app o web
 --=========================================================================== 
 
   PROCEDURE P_TIPOERRORWEBAPP(pn_codigo 	IN varchar2,                        	
                        C_ERRORES   		out ref_cursor,
                        pv_error      	    out  varchar2)
  IS 
  BEGIN		
	  OPEN C_ERRORES FOR
         SELECT *      
         FROM MDT_PAGOSERVICIOS.MDT_PD_RESP_TRANS   
        WHERE CODIGO  = pn_codigo 
       	AND ROWNUM <=1;		 
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener error de banred.' || sqlerrm;
  END P_TIPOERRORWEBAPP; 

 --===========================================================================
 --=========================================================================== 
 
END PK_MDT_PAGODIRECTO;