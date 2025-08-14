
--------------------------------------------------------------------------------
-- Creado por: Ing. Juan Solano
-- Descripcion: Se crea un paquete nuevo para el pago de BanRed
--------------------------------------------------------------------------------

--=========================================================================================================================================================================================================================================================
--
-- CUERPO de paquete MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO
-- Reemplazar las siguientes funciones
--=========================================================================================================================================================================================================================================================
  /*******************************************************************/
  /*   OBTIENE LA FECHA CONTABLE DE ACUERDO A LA HORA DE TRANSACCION */
  /*******************************************************************/
  FUNCTION GET_FECHA_CONTABLE (PN_ENTIDAD  in NUMBER,
                               PD_FECHA_ACTUAL DATE DEFAULT SYSDATE) RETURN DATE IS
    LN_DIFERENCIA NUMBER := 0;
    LD_FECHA_CONT DATE := TRUNC(PD_FECHA_ACTUAL);   
    LN_NUMERO_DIA NUMBER;
   
    LN_ES_FERIADO NUMBER := 1;
  BEGIN
    SELECT PD_FECHA_ACTUAL - to_date(to_char(PD_FECHA_ACTUAL, 'yyyymmdd') || TO_CHAR(HORA_CIERRE, 'hh24:mi:ss'), 'yyyymmdd hh24:mi:ss')
    INTO LN_DIFERENCIA
    FROM MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD A 
    where a.id_entidad = PN_ENTIDAD;
    
    -- Fecha de cierre 19:15
    IF (LN_DIFERENCIA > 0) THEN
      LD_FECHA_CONT := LD_FECHA_CONT + 1;
    END IF;
   
    --select TO_CHAR(LD_FECHA_CONT, 'D', 'NLS_DATE_LANGUAGE=SPANISH') INTO LN_NUMERO_DIA
    --from dual;
    select case to_char (LD_FECHA_CONT, 'FmDay', 'nls_date_language=english')
          when 'Monday' then 1
          when 'Tuesday' then 2
          when 'Wednesday' then 3
          when 'Thursday' then 4
          when 'Friday' then 5
          when 'Saturday' then 6
          when 'Sunday' then 7
       end d INTO LN_NUMERO_DIA
    from dual;
   
    -- Fin de semana
    IF LN_NUMERO_DIA = 7  THEN
       LD_FECHA_CONT := 1 + LD_FECHA_CONT;
    END IF;
    
    -- Feriados
    begin
	    while LN_ES_FERIADO > 0 loop
		    select count(*) INTO LN_ES_FERIADO 
		    from MDT_PAGOSERVICIOS.MDT_FIN_SEMANA_FERIADOS a 
		    where LD_FECHA_CONT =  a.FECHA --BETWEEN a.FECHA AND a.FECHA_LABORAL
		    and a.dia = 'FER' 
		    order by fecha;
		    
		    IF LN_ES_FERIADO > 0 THEN 
		    	/*select A.FECHA_LABORAL + 1 INTO LD_FECHA_CONT
		    	from MDT_PAGOSERVICIOS.MDT_FIN_SEMANA_FERIADOS a 
			    where LD_FECHA_CONT BETWEEN a.FECHA AND a.FECHA_LABORAL
			    and a.dia = 'FER' 
			    order by fecha;*/
		    	
		    	LD_FECHA_CONT := 1 + LD_FECHA_CONT;
		    END IF;
		end loop;
    EXCEPTION WHEN OTHERS THEN 
    	LN_ES_FERIADO := 0;
    END;
	  
    RETURN LD_FECHA_CONT;
  END GET_FECHA_CONTABLE;
 
 
  /*******************************************************************/
  /*          OBTIENE LA FECHA DE COMPENSACION PARA BARED            */
  /*******************************************************************/
  FUNCTION GET_FECHA_CONCILIACION (PD_FECHA_CONTABLE IN DATE) RETURN DATE IS
    LN_NUMERO_DIA NUMBER;
    LD_FECHA_CONT DATE;
  BEGIN       
    --select TO_CHAR(PD_FECHA_CONTABLE, 'D', 'NLS_DATE_LANGUAGE=SPANISH') INTO LN_NUMERO_DIA
    --from dual;
    
    select case to_char (PD_FECHA_CONTABLE, 'FmDay', 'nls_date_language=english')
          when 'Monday' then 1
          when 'Tuesday' then 2
          when 'Wednesday' then 3
          when 'Thursday' then 4
          when 'Friday' then 5
          when 'Saturday' then 6
          when 'Sunday' then 7
       end d INTO LN_NUMERO_DIA
    from dual;
  
   
    -- Fin de semana
    /*IF LN_NUMERO_DIA = 5 THEN
       LD_FECHA_CONT := 7 - LN_NUMERO_DIA + 1 + PD_FECHA_CONTABLE;
    ELSIF LN_NUMERO_DIA IN (6,7) THEN
       LD_FECHA_CONT := 7 - LN_NUMERO_DIA + 2 + PD_FECHA_CONTABLE;
    ELSE
       LD_FECHA_CONT := 1 + PD_FECHA_CONTABLE;
    END IF;*/
   
    IF LN_NUMERO_DIA in (5,6) THEN
       LD_FECHA_CONT := 7 - LN_NUMERO_DIA + 1 + PD_FECHA_CONTABLE;
    ELSIF LN_NUMERO_DIA IN (7) THEN
       LD_FECHA_CONT := 2 + PD_FECHA_CONTABLE;
    ELSE
       LD_FECHA_CONT := 1 + PD_FECHA_CONTABLE;
    END IF;
    
    RETURN TRUNC(LD_FECHA_CONT);
  END GET_FECHA_CONCILIACION;
 
--=========================================================================================================================================================================================================================================================
--
-- CUERPO de paquete MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO
-- Reemplazar los siguientes procedimientos
--=========================================================================================================================================================================================================================================================
/*******************************************************************/
  /*          PARA RELIZAR TRANSFERENCIAS (REC)                      */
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
     
      lv_telf_socio			   varchar2(20);
      ln_id_canal              NUMBER;
     
      ln_numero_cuenta_socio   number;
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
      
	
      /* Validación Adicional para cuentas anteriores*/
      begin
	 		SELECT (Cuen_numero_cuenta) INTO ln_numero_cuenta_socio
			FROM 
			    coopcrea.CAPTA_CUENTAS_SOCIOS CT , 
			    coopcrea.SOCIOS               S
			WHERE((ct.cuen_numero_cuenta = SUBSTR(PN_NUM_CUENTA_D,7,20) OR  
			       ct.cuen_numero_cuenta = SUBSTR(PN_NUM_CUENTA_D,6,20)) 
			    OR (ct.cuen_numero_cuenta = SUBSTR(PN_NUM_CUENTA_D,5,20)))
			AND ct.codigo_producto = 1
			AND ct.codigo_estado IN (1,3)
			AND (CT.CODIGO_SOCIO = S.CODIGO_SOCIO OR  ct.COD_MENOR_EDAD = S.CODIGO_SOCIO)
			AND (S.MCLI_NUMERO_ID = PV_CED_REC OR  S.MCLI_NUMERO_ID = SUBSTR(PV_CED_REC,1,10));     
	  exception when others then
	  		ln_numero_cuenta_socio := PN_NUM_CUENTA_D;
	  end;
	 
      MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_VALIDA_TRS_CONSULTA(PV_CED_REC, ln_numero_cuenta_socio, nombres_d, lv_telf_socio, Pv_error);
      IF Pv_error IS NOT NULL THEN 
        pv_error := '8006 ' || pv_error;
        RETURN;
      END IF; 
      
      Pv_nombre_socio :=  nombres_d; 
      /* Obtiene los datos del socio para la acreditacion de la transferencia */
      COOPCREA.PK_TRANSFERENCIA_WEB.P_SOCIOS_CLIENTES_CUENTAS(ln_numero_cuenta_socio,
                                                              PN_CODIGO_PRODUCTO,
                                                              LV_SUCU_SOCIO_D,
                                                              LV_AGEN_SOCIO_D,
                                                              lv_cuen_numero_libreta_d,
                                                              mcli_numero_id_d,
                                                              nombres_d,
                                                              Ln_CodigoSocio, 
                                                              Pv_error );
      if Pv_error is not null then
         pv_error := '8006 ' || pv_error;
         RETURN;
      end if;     
 
      --llama a proceso de activacion de cuenta.
      BEGIN
          --obtiene nombre del socio destino
          select (select case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
                              else mcli_razon_social end 
                  from coopcrea.socios where codigo_socio=cs.codigo_socio), codigo_socio
          into Lv_nombre_socio_destino, ln_codigo_socio_des
          from coopcrea.capta_cuentas_socios cs
          where cuen_numero_cuenta=ln_numero_cuenta_socio
          and codigo_producto=PN_CODIGO_PRODUCTO;
      
          -- activa cuenta destino
          coopcrea.p_cambia_estado_cta(PN_COD_USUARIO, 
                                       LN_ACT_FINANCIERA, --pn_codigo_act_financiera
                                       LN_EMPRESA, --pn_codigo_empresa
                                       LN_TIPO_CLIENTE, --pn_codigo_tipo_cli
                                       PN_CODIGO_PRODUCTO, --pn_codigo_producto
                                       PN_MONEDA, --pn_codigo_moneda 
                                       ln_codigo_socio_des, --pn_codigo_socio
                                       ln_numero_cuenta_socio, --pn_cuen_numero_cuenta
                                       0, --pn_estado_ant
                                       1, --1=ACTIVA pn_estado_cambia
                                       'TERMINAL PD', --pv_codigo_maquina
                                       Pv_error); --pv_error
          if Pv_error is not null then
               Pv_error:='8357 Error activar cuenta: ' || Pv_error;
               return; 
          end if;                                

      EXCEPTION WHEN OTHERS THEN 
         Pv_error:='8357 Error al tratar de activar al cuenta ERROR_DB:' || sqlerrm;
         return;
      END; 
     
      Ln_Observaciones_D:='(REC) Transf.PD Orig:'||Pv_NOM_ORD||' Cta Orig.'||Pv_CTA_ORD|| ' Bco:' || PV_BANCO_ORD;
      PN_NUMERO_TRANSACCION := 0;
     
      COOPCREA.PK_TRANSFERENCIA_WEB.P_TRANSACCIONES_INGRESO(PN_CODIGO_PRODUCTO,
                                                         sDescripcion_D,
                                                         ln_codigo_transaccion_D);
                                                      
      /*  OBTIENE INFORMACION DE PARA LA CONTA*/
      begin
	      select a.id_canal INTO ln_id_canal
			from mdt_pagoservicios.MDT_SRP_CANAL a
			where a.DESCRIPCION_CANAL = PV_CANAL;
	  EXCEPTION WHEN OTHERS THEN 
	  	   ln_id_canal := 4;
	  END;
      MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_INFO_CONTA(PN_ENTIDAD         => ln_entidad,
                                                        PN_CANAL           => ln_id_canal, -- web
                                                        PN_COD_PRODUCTO    => PN_CODIGO_PRODUCTO,
                                                        PN_COD_TRANSACCION => ln_codigo_transaccion_D,
                                                        C_DATOS            => C_DATOS_CONTA,
                                                        pv_error           => Pv_error);

      if Pv_error IS NOT NULL then
         Pv_error := '7516 Error al obtener info contable ERROR_DB:' || Pv_error;
         return;
      end if;

      LOOP
          FETCH  C_DATOS_CONTA INTO  ln_codigo_concepto_D, sDescripcion_D;
          exit when C_DATOS_CONTA%notfound;

          if (instr(sDescripcion_D, 'REVERSO') = 0) then
             PK_MDT_PAGODIRECTO.P_COMPLETATRANS(Pn_CodigoEmpresa       => LN_EMPRESA,
                                               Pn_ActividadFinanciera => LN_ACT_FINANCIERA,
                                               Pn_TipoCliente         => LN_TIPO_CLIENTE,
                                               Pn_Producto            => PN_CODIGO_PRODUCTO,
                                               Pn_Moneda              => PN_MONEDA,
                                               Pn_CodigoConcepto      => ln_codigo_concepto_D,
                                               Pv_Cuenta              => ln_numero_cuenta_socio,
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
                   Pv_error:= '7516 Error al completar transaccion ERROR_DB:' || Pv_error;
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
                Pv_nombre_socio, ln_numero_cuenta_socio, 'ca',  --- revisar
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
        Pv_error:= '7516 error al grabar regsitro1 ERROR_DB:' || sqlerrm || ' BNC:' ||PV_BANCO_ORD;
        return;
      end;
      
      COOPCREA.PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS(Pv_cuenumerocuentaorigen    => Pv_CTA_ORD,
                                                          Pv_cuenumerocuentadestino   => ln_numero_cuenta_socio,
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
                                                          Pv_codigoInsFinanciera      => REPLACE(PV_BANCO_ORD, 'entidad obtenida:'),
                                                          Pv_codigoTipoCuenta         => Pv_TIPO_CTA_ORD,
                                                          Pv_cliCodigoCore            => Ln_CodigoSocio,
                                                          Pn_codigoMovimiento         => PN_NUMERO_TRANSACCION,
                                                          Pv_In_Out                   => 'I',
                                                          Pv_Tipo_Transf              => 'TransferenciaPD',
                                                          Pv_error                    => Pv_error);
      if Pv_error is not null THEN
         Pv_error:= 'Error al grabar tramas ERROR_DB:' || Pv_error;
         return;
      end if;
     
    EXCEPTION WHEN OTHERS THEN
       Pv_error:='7516 ERROR_DB:' ||sqlerrm;  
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
     
      lv_telf_socio            varchar2(20);
      ln_id_canal			   NUMBER;
     
      ln_numero_cuenta_socio   number;
    BEGIN
    
      /* Validacion de Cuenta Beneficiaria*/  
      IF PN_NUM_CUENTA_D IS NULL THEN
         Pv_error := '8006 Por favor ingrese la cuenta del socio...';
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
     
      /* Validación Adicional para cuentas anteriores*/
      begin
	 		SELECT (Cuen_numero_cuenta) INTO ln_numero_cuenta_socio
			FROM 
			    coopcrea.CAPTA_CUENTAS_SOCIOS CT , 
			    coopcrea.SOCIOS               S
			WHERE((ct.cuen_numero_cuenta = SUBSTR(PN_NUM_CUENTA_D,7,20) OR  
			       ct.cuen_numero_cuenta = SUBSTR(PN_NUM_CUENTA_D,6,20)) 
			    OR (ct.cuen_numero_cuenta = SUBSTR(PN_NUM_CUENTA_D,5,20)))
			AND ct.codigo_producto = 1
			AND ct.codigo_estado IN (1,3)
			AND (CT.CODIGO_SOCIO = S.CODIGO_SOCIO OR  ct.COD_MENOR_EDAD = S.CODIGO_SOCIO)
			AND (S.MCLI_NUMERO_ID = PV_CED_REC OR  S.MCLI_NUMERO_ID = SUBSTR(PV_CED_REC,1,10));     
	  exception when others then
	  		ln_numero_cuenta_socio := PN_NUM_CUENTA_D;
	  end;
      
      MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_VALIDA_TRS_CONSULTA(PV_CED_REC, ln_numero_cuenta_socio, nombres_d, lv_telf_socio, Pv_error);
      IF Pv_error IS NOT NULL THEN 
        pv_error := '8006 ' || pv_error;
        RETURN;
      END IF; 
          
      /* Obtiene los datos del socio para la acreditacion de la transferencia */cmd
      COOPCREA.PK_TRANSFERENCIA_WEB.P_SOCIOS_CLIENTES_CUENTAS(ln_numero_cuenta_socio,
                                                              PN_CODIGO_PRODUCTO,
                                                              LV_SUCU_SOCIO_D,
                                                              LV_AGEN_SOCIO_D,
                                                              lv_cuen_numero_libreta_d,
                                                              mcli_numero_id_d,
                                                              nombres_d,
                                                              Ln_CodigoSocio, 
                                                              Pv_error );
      if Pv_error is not null THEN
          pv_error := '8006 ' || pv_error;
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
          where cuen_numero_cuenta=ln_numero_cuenta_socio
          and codigo_producto=PN_CODIGO_PRODUCTO;
      
          -- activa cuenta destino
          coopcrea.p_cambia_estado_cta(PN_COD_USUARIO, 
                                       LN_ACT_FINANCIERA, --pn_codigo_act_financiera
                                       LN_EMPRESA, --pn_codigo_empresa
                                       LN_TIPO_CLIENTE, --pn_codigo_tipo_cli
                                       PN_CODIGO_PRODUCTO, --pn_codigo_producto
                                       PN_MONEDA, --pn_codigo_moneda 
                                       ln_codigo_socio_des, --pn_codigo_socio
                                       ln_numero_cuenta_socio, --pn_cuen_numero_cuenta
                                       0, --pn_estado_ant
                                       1, --1=ACTIVA pn_estado_cambia
                                       'TERMINAL PD', --pv_codigo_maquina
                                       Pv_error); --pv_error
          if Pv_error is not null then
               Pv_error:='8357 Error activar cuenta: ' || Pv_error;
               return; 
          end if;                                

      EXCEPTION WHEN OTHERS THEN 
         Pv_error:='8357 Error al tratar de activar al cuenta ERROR_DB:' || sqlerrm;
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
      where a.cuen_numero_cuenta = ln_numero_cuenta_socio
      and a.movi_numero_comprob = PV_TxId
      and a.codigo_transaccion = ln_codigo_transaccion_D
      and a.codigo_producto = PN_CODIGO_PRODUCTO
      and a.deb_cre = 'C';
      
      if ln_existe = 0 then
        Pv_error := '8410 No se puede reversar no existe pago registrado';
        return;
      end if;


     
      COOPCREA.PK_TRANSFERENCIA_WEB.P_TRANSACCIONES_EGRESO(PN_CODIGO_PRODUCTO,
                                                           sDescripcion_D,
                                                           ln_codigo_transaccion_D);
                                                      
      /*  OBTIENE INFORMACION DE PARA LA CONTA*/
      begin
	      select a.id_canal INTO ln_id_canal
			from mdt_pagoservicios.MDT_SRP_CANAL a
			where a.DESCRIPCION_CANAL = PV_CANAL;
	  EXCEPTION WHEN OTHERS THEN
	  	ln_id_canal := 4;
	  END;
      MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO.P_INFO_CONTA(PN_ENTIDAD         => ln_entidad,
                                                        PN_CANAL           => ln_id_canal, -- web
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
      where a.cuen_numero_cuenta = ln_numero_cuenta_socio
      and a.movi_numero_comprob = PV_TxId
      and a.codigo_transaccion = ln_codigo_transaccion_D
      and a.codigo_producto = PN_CODIGO_PRODUCTO
      and a.deb_cre = 'D';
      
      if ln_existe > 0 then
        Pv_error := '8006 No se puede reversar comprobante ya reversado';
        return;
      end if;
      
      LOOP
          FETCH  C_DATOS_CONTA INTO  ln_codigo_concepto_D, sDescripcion_D;
          exit when C_DATOS_CONTA%notfound;

          if (instr(sDescripcion_D, 'REVERSO') != 0) then
             PK_MDT_PAGODIRECTO.P_COMPLETATRANS(Pn_CodigoEmpresa       => LN_EMPRESA,
                                               Pn_ActividadFinanciera => LN_ACT_FINANCIERA,
                                               Pn_TipoCliente         => LN_TIPO_CLIENTE,
                                               Pn_Producto            => PN_CODIGO_PRODUCTO,
                                               Pn_Moneda              => PN_MONEDA,
                                               Pn_CodigoConcepto      => ln_codigo_concepto_D,
                                               Pv_Cuenta              => ln_numero_cuenta_socio,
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
                   Pv_error:= '7516 Error al completar transaccion ERROR_DB:' || Pv_error;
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
                nombres_d, ln_numero_cuenta_socio, 'ca',  --- revisar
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
        Pv_error:= '7516 error al grabar regsitro1 ERROR_DB:' || sqlerrm || ' BNC:' ||PV_BANCO_ORD;
        return;
      end;
      
      COOPCREA.PK_TRANSFERENCIA_WEB.P_TRAMAS_TRANSFERENCIAS(Pv_cuenumerocuentaorigen    => Pv_CTA_ORD,
                                                          Pv_cuenumerocuentadestino   => ln_numero_cuenta_socio,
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
                                                          Pv_codigoInsFinanciera      => REPLACE(PV_BANCO_ORD, 'entidad obtenida:'),
                                                          Pv_codigoTipoCuenta         => Pv_TIPO_CTA_ORD,
                                                          Pv_cliCodigoCore            => Ln_CodigoSocio,
                                                          Pn_codigoMovimiento         => PN_NUMERO_TRANSACCION,
                                                          Pv_In_Out                   => 'E',
                                                          Pv_Tipo_Transf              => 'TransferenciaPD REV',
                                                          Pv_error                    => Pv_error);
      if Pv_error is not null THEN
         Pv_error:= 'Error al grabar tramas ERROR_DB:' || Pv_error;
         return;
      end if;
     
    EXCEPTION WHEN OTHERS THEN
       Pv_error:='ERROR.....' ||sqlerrm;  
    END P_TRANSFERENCIAS_INGRESO_REV;   
