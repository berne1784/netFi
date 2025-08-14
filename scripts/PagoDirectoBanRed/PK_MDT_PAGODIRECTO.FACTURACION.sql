
--------------------------------------------------------------------------------
-- Creado por: Ing. Juan Solano
-- Fecha creacion: 17-AGOSTO-2022
-- Descripcion: Se crea un paquete nuevo para las conciliaciones de BanRed y Empresas Externas (Etapa, Loja)
--------------------------------------------------------------------------------


PREREQUISITO:
-- GRANT DESDE EL ESQUEMA COOPCREA PARA MDT_PAGOSERVICIOS
GRANT SELECT ON comp_documentos_autorizacion TO MDT_PAGOSERVICIOS;
GRANT SELECT ON sifv_sucursales TO MDT_PAGOSERVICIOS;
GRANT SELECT ON sifv_empresas TO MDT_PAGOSERVICIOS;
GRANT SELECT ON comp_documentos_autorizacion TO MDT_PAGOSERVICIOS;
GRANT SELECT ON cc_elec_forma_pago TO MDT_PAGOSERVICIOS;
GRANT SELECT ON con_parametros TO MDT_PAGOSERVICIOS;
GRANT SELECT ON SOCIOS_DIRECCIONES TO MDT_PAGOSERVICIOS;
GRANT SELECT ON socios TO MDT_PAGOSERVICIOS;
GRANT SELECT ON SOCIOS_NUMEROS_CEL TO MDT_PAGOSERVICIOS;
GRANT SELECT ON FACT_PARAM_GENERALES TO MDT_PAGOSERVICIOS;
GRANT INSERT ON CC_ELEC_DETALLE TO MDT_PAGOSERVICIOS;
GRANT INSERT ON CC_ELEC_PAGOS TO MDT_PAGOSERVICIOS;
GRANT INSERT ON cc_elec_cabeceran TO MDT_PAGOSERVICIOS;




--=========================================================================================================================================================================================================================================================
--
-- DECLARACION MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO
-- Añadir las siguientes lineas en la declaracion 
--
--=========================================================================================================================================================================================================================================================
  

  PROCEDURE P_FACTURA_BR( pn_entidad  IN varchar2 DEFAULT '103',
 			pd_fecha	IN DATE DEFAULT sysdate,
                        pv_error    out  varchar2);                               		




--=========================================================================================================================================================================================================================================================
--
-- CUERPO de paquete MDT_PAGOSERVICIOS.PK_MDT_PAGODIRECTO
-- Añadir las siguientes lineas
--=========================================================================================================================================================================================================================================================

 
 PROCEDURE P_FACTURA_BR( pn_entidad IN varchar2 DEFAULT '103',
 						 pd_fecha	IN DATE DEFAULT sysdate,
                         pv_error   out  varchar2) 
 IS
    ln_secuencia_transa_rec   NUMBER;
    ln_codigoSecundario       number:=0;
    lv_doc_electronico        varchar2(2);
    
    lv_nombre_contribuyente   varchar2(100);
    lv_celular_contribuyente  varchar2(100);
    lv_email_contribuyente    varchar2(100);
    lv_direccion_socio        varchar2(134);
    lv_telefono_socio         varchar2(30);
   
    Ln_base_imponible         number(16,2):=0;
    Ln_Valor_Iva              number(16,2):=0;
    Ln_PorcIva                number(16,2):=0;
    ln_tarifaiva              NUMBER;
    ln_codigoporcentajeiva    NUMBER;
   
    lv_codigo                 varchar2(2):='';
    lv_forma_pago             varchar2(100);
    ln_ambiente               number:=0;
    lv_establecimiento        varchar2(3);
    lv_puntoemision           varchar2(3);
    lv_secuencial             varchar2(9);
    lv_direccion_estab        varchar2(100);
   
    lv_ruc_empresa            varchar2(13);
    lv_razon_social           varchar2(100);
    lv_nombre_comercial       varchar2(100);
    lv_direccion_matriz       varchar2(100);
    lv_resol_contrib_especial varchar2(15);
    lv_obligado_llevar_conta  varchar2(2);
   
 	CURSOR C_FACT IS
 		SELECT
		      (select CODIGO_IDENTIFICACION from coopcrea.socios where codigo_socio=a.CLICODIGOCORE) tipoID,
		      a.CLIIDENTIFICACIONORIGEN idContribuyente,
		      (case when substr(NVL(a.CLIIDENTIFICACIONORIGEN,'9999999999999'),1,3)='999' then '07' --cosumidor final
			        when length(trim(a.CLIIDENTIFICACIONORIGEN))=13 then '04'  --ruc
			        when length(trim(a.CLIIDENTIFICACIONORIGEN))=10 then '05' --ced
			    	else '06' 
			    END) TIPO_IDENTIFICACION,
		      a.CLICODIGOCORE cod_socio,
		      A.TRANVALOR totalRubros,
		      (select mdtco.valor_comision
		       from mdt_pagoservicios.MDT_SRP_CANAL mdtc
		       join MDT_PAGOSERVICIOS.MDT_SRP_COMISIONES mdtco on mdtco.id_canal = mdtc.id_canal
		            and mdtco.id_entidad = pn_entidad
		       where mdtc.DESCRIPCION_CANAL = a.TRANPLATAFORMA) comision,
		      a.TRANNUMEROMOVIMIENTO cod_movimiento,
		      A.CUENUMEROCUENTAORIGEN 	CUENTA_SOCIO,
		      C.CODIGO_EMPRESA,
		      B.CODIGO_AGENCIA,
       		  B.CODIGO_SUCURSAL,
       		  B.CODIGO_USUARIO,
       		  a.TRANDISPOSITIVO,
       		  (select mdtc.id_canal
		        from mdt_pagoservicios.MDT_SRP_CANAL mdtc
		        where mdtc.DESCRIPCION_CANAL = a.TRANPLATAFORMA) id_canal,
     	      a.TRANPLATAFORMA canal,
		      c.MOVI_NUMERO_COMPROB,
		      'COMISION PD.BANRED' DESCRIPCION_FACTURA,'C27' CODIGO_PROD_FACT
		from COOPCREA.CAPTA_TRAMAS_TRANSFER_IN_OUT a 
		join MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSF b on a.codigo_movimiento = b.codigo_movimiento
		     and b.fecha_dep = trunc(a.TRANFECHA) 
		     AND trunc(b.FECHA_CONTABLE) = trunc(pd_fecha) 
		join coopcrea.CAPTA_TRANSACCIONES_TN c ON a.codigo_movimiento = c.codigo_movimiento
		     and trunc(a.TRANFECHA) = trunc(c.MOVI_FECHA_TRANSA) 
		     and c.codigo_empresa = 1     
		where a.tipo_transferencia like 'TransferenciaPD%'
		and instr(a.TRANOBSERVACIONES, '(ORD)') > 0
		and not exists (select 1
		                from coopcrea.CAPTA_TRAMAS_TRANSFER_IN_OUT c
		                join coopcrea.CAPTA_TRANSACCIONES_TN d on c.TRANNUMEROMOVIMIENTO = d.codigo_movimiento 
		                     and c.CUENUMEROCUENTAORIGEN = d.CUEN_NUMERO_CUENTA 
		                     and c.TRANVALOR = d.MOVI_TOTAL_TRANSA
		                where c.tipo_transferencia like 'TransferenciaPD%'
		                and trunc(c.TRANFECHA) = trunc(a.TRANFECHA)
		                and instr(c.TRANOBSERVACIONES, '(ORD) Reverso') > 0 
		                and c.CODIGOINSFINANCIERA = a.CODIGOINSFINANCIERA
		                and d.MOVI_NUMERO_COMPROB = c.MOVI_NUMERO_COMPROB);
 BEGIN
	 FOR REG IN C_FACT LOOP
		  SELECT  codigo_secundario,valor into ln_codigoSecundario,Ln_PorcIva
	      FROM COOPCREA.FACT_PARAM_GENERALES
	      WHERE valor_defecto=1
	      and codigo_parametro=1;
   
	      /*Datos del Socio*/
	      select (case when sing_tipopersona=1 then mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
		                   else mcli_razon_social 
		         END) nombre_socio,
		         (select NUMERO from coopcrea.SOCIOS_NUMEROS_CEL c WHERE c.codigo_socio = s.codigo_socio AND c.num_reg = 1),
		         s.EMAIL
		         INTO lv_nombre_contribuyente, lv_celular_contribuyente, lv_email_contribuyente
		  from coopcrea.socios s
		  where s.codigo_socio = reg.cod_socio;
		 
		  -- otenemos la direccion y el telefono del socio
          begin
	            select trim(MCLI_CALLE_PRIN) || ' ' || trim(MCLI_NUMEROCASA) || ' Y ' || trim(MCLI_CALLE_SECU),
	            		nvl(mcli_telefonos,'9999999')
	            		into lv_direccion_socio, lv_telefono_socio
	            from coopcrea.socios_direcciones d
	            where d.codigo_socio = reg.cod_socio
	            and fecha_ingreso=(SELECT MAX(FECHA_INGRESO) FROM coopcrea.SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=reg.cod_socio);
          EXCEPTION when others then
	            lv_direccion_socio:='Sin direccion';
	            lv_telefono_socio:='9999999';
          end;      
		  		 
	  	  Ln_base_imponible:=REG.Comision;
          Ln_Valor_Iva:=0;
          ln_tarifaiva:=0;
          ln_codigoporcentajeiva:=0;
         
          ----para obtener la forma de pago
          select codigo, forma_pago
          into lv_codigo, lv_forma_pago
          from coopcrea.cc_elec_forma_pago
          where codigo=20;

          --obtenemos el codigo 1 0 2 para ver si el ambiente es de pruebas o produccion
          select nvl(min(par_valor),0)
          into ln_ambiente
          from coopcrea.con_parametros
          WHERE PAR_MODULO='ELECT' AND PAR_CODIGO='F.E.'
          and per_codigo=to_char(sysdate,'yyyy') ;

          if ln_ambiente=0 then
             pv_error:='No existe definido ambiente de produccion o pruebas ....';
             return;
          end if;
	 	  
          --aqui toma la secuencia segun la sucursal que pertenece la factura
          begin            
             select NUM_ESTABLECIMIENTO,PUNTO_EMITE,SECUENCIA
             into lv_establecimiento, lv_puntoemision, lv_secuencial
             from coopcrea.comp_documentos_autorizacion
             WHERE CODIGO_EMPRESA = 1
             AND CODIGO_SUCURSAL  = reg.codigo_sucursal
             AND PUNTO_EMITE <> 4
             AND TIPO_DOCUMENTO   = 'F';      
          Exception when others then
              pv_error:='No existe creado el establecimiento en la sucursal ' || reg.codigo_sucursal || ' Para la secuencia de la Factura.' || sqlerrm;
              return;
          end;

          --tomamos los datos de la empresa.
          select nvl(ruc,'0'), 'COOPERATIVA DE AHORRO Y CREDITO CREA LTDA.' as nombre,nvl(nombre1,''),direccion,resol_contrib_especial,obligado_llevar_conta
          into lv_ruc_empresa,lv_razon_social, lv_nombre_comercial,lv_direccion_matriz,
          lv_resol_contrib_especial,lv_obligado_llevar_conta
          from coopcrea.sifv_empresas
          where rownum=1;

          if lv_ruc_empresa='0' then
             pv_error:='No existe creado empresa para facturacion en Tabla: CONF_EMPRESAS ....';
             return;
          end if;


          If length(lv_nombre_comercial)=0 Then
              lv_nombre_comercial := lv_razon_social;
          End If;


          --tomamos la direccion del establecimiento que emite la factura
          select nvl(direccion,' ')
          into lv_direccion_estab
          from  coopcrea.sifv_sucursales
          where codigo_sucursal = reg.codigo_sucursal
          and codigo_empresa=1;

          If length(lv_direccion_estab)=0 Then
              lv_direccion_estab := lv_direccion_matriz;
          End If;

          lv_doc_electronico:='01'; --FACTURA

          /*IF LENGTH(S.Email)<=6 then
             lv_email:=null;
          else
             lv_email:=S.email;
          END IF;*/
          
          lv_secuencial:=lpad(trim(lv_secuencial),9,'0');
         
          -- INSERTA DATOS EN LA CABECERA DE LA FACT.
          BEGIN
               insert into coopcrea.cc_elec_cabeceran values  (lv_ruc_empresa,
                                                         ln_ambiente,
                                                         lv_doc_electronico,
                                                         lv_establecimiento,
                                                         lv_puntoemision,
                                                         lpad(trim(lv_secuencial),9,'0'),
                                                         lv_razon_social,
                                                         lv_nombre_comercial,
                                                         lv_direccion_matriz ,
                                                         trunc(pd_fecha), --ld_fechaemision ,
                                                         lv_direccion_estab ,
                                                         lv_resol_contrib_especial ,
                                                         lv_obligado_llevar_conta ,
                                                         reg.tipo_identificacion ,
                                                         lv_nombre_contribuyente,
                                                         reg.idContribuyente,
                                                         Ln_base_imponible , --TOTAL_SIN_IMPUETOS
                                                         0, --ln_totaldescuentos,
                                                         0, --ln_descuentoadicional,
                                                         0, --ln_propina,
                                                         round(Ln_base_imponible+Ln_Valor_Iva,2), --importe total
                                                         'DOLAR', --lv_moneda,
                                                         null, --lv_guiaremision,
                                                         null, --lv_coddocmodificado,
                                                         null, --lv_numero_modificado,
                                                         null, --ld_fecha_modificado,
                                                         null, --lv_motivo,
                                                         lv_direccion_socio,
                                                         lv_telefono_socio,
                                                         lv_email_contribuyente, --lv_email,
                                                         NULL, --lv_nombre_campoadd1,
                                                         NULL, --lv_valor_campoadd1,
                                                         NULL, --lv_nombre_campoadd2,
                                                         NULL, --lv_valor_campoadd2,
                                                         NULL, --lv_clave_acceso,
                                                         NULL, --lv_numero_autorizacion,
                                                         NULL, --lv_mensaje_error,
                                                         0, --lv_enviado_sri,
                                                         NULL, -- ld_fecha_autorizacion,
                                                         NULL,
                                                         NULL,'');

          Exception when others then
              PV_ERROR:='Error al insertar el detalle de la fact. codigo de referencia: '|| reg.IdContribuyente || ' Err:'|| lv_establecimiento||' '||lv_secuencial|| sqlerrm;
              return;
          end;

          insert into coopcrea.CC_ELEC_PAGOS values (lv_ruc_empresa,
                                                     ln_ambiente,
                                                     lv_doc_electronico,
                                                     lv_establecimiento,
                                                     lv_puntoemision,
                                                     lpad(trim(lv_secuencial),9,'0'),
                                                     lv_codigo,
                                                     lv_forma_pago,
                                                     round(Ln_base_imponible+Ln_valor_iva,2), --importe total
                                                     '',
                                                     '');

          begin
                insert into coopcrea.CC_ELEC_DETALLE values (lv_ruc_empresa,
                                                    ln_ambiente,
                                                    lv_doc_electronico,
                                                    lv_establecimiento,
                                                    lv_puntoemision,
                                                    lpad(trim(lv_secuencial),9,'0'),
                                                    reg.CODIGO_PROD_FACT, --lv_codigoprincipal,
                                                    reg.descripcion_factura,-- lv_descripcion,
                                                    1, --ln_cantidad,
                                                    round(Ln_base_imponible/1,2), -- ln_precio,
                                                    0, --ln_descuento,
                                                    Ln_base_imponible, -- ln_preciototalsinimpuesto,
                                                    2, --ln_codimpuestoiva,
                                                    ln_codigoporcentajeiva, --2, --CASE WHEN ln_tarifaiva=12 THEN 2 ELSE 0 END, --
                                                    ln_tarifaiva,--12, --
                                                    Ln_base_imponible, --LN_BASE_IMPONIBLE,
                                                    Ln_valor_iva,--LN_VALOR_IVA_DETALLE, --ln_valoriva
                                                    0,--ln_codimpuestoice,
                                                    0,--ln_codigoporcentajeice,
                                                    0,--ln_tarifaice,
                                                    0,--ln_baseimponibleice,
                                                    0,--ln_valorice,
                                                    null,--lv_codigoaux,
                                                    null,--lv_nombre_descadd1,
                                                    null,--lv_valor_descadd1,
                                                    null,--lv_nombre_descadd2,
                                                    null,--lv_valor_descadd2,
                                                    null,--lv_nombre_descadd3,
                                                    null); --lv_valor_descadd3

          Exception when others then
              PV_ERROR:='Error al insertar el detalle de la fact. codigo referencia: '|| reg.idcontribuyente || ' Err:' || sqlerrm;
              return;
          end;
         
          --actualizo la secuencia del numero de factura
          update coopcrea.comp_documentos_autorizacion
          set SECUENCIA =secuencia+1
          WHERE CODIGO_EMPRESA = 1
          AND CODIGO_SUCURSAL  = reg.codigo_sucursal
          AND PUNTO_EMITE <> 4
          AND TIPO_DOCUMENTO   = 'F';
         
          /* Obtiene el secuencial para el registro de la tabla de recaudaciones*/
		  SELECT mdt_pagoservicios.SEQ_MDT_TRANSA_RECAUDACION.nextval INTO ln_secuencia_transa_rec
          FROM DUAL;
         
          begin
			  INSERT INTO MDT_TRANSA_RECAUDACION (SECUENCIA_PAGO, TIPO_ID, ID_CONTRIBUYENTE, NOMBRE_CONTRIBUYENTE, ES_SOCIO, 
			              CODIGO_SOCIO, PORCENTAJE_IVA, TOTAL_RUBROS, COMISION, TOTAL_PAGAR, CODIGO_MOVIMIENTO, CODIGO_MOVIMIENTO_OT, 
			              AUTORIZACION, CODIGO_EMPRESA, CODIGO_SUCURSAL, CODIGO_AGENCIA, CODIGO_USUARIO, NOMBRE_MAQUINA, PLATAFORMA, 
			              FECHA_REGISTRO, TELEFONO, E_MAIL, CODIGO_MOVI_REVERSO, CODIGO_SUC_ANULA, CODIGO_USU_ANULA, AUTORIZACION_ANULA, 
			              SECUENCIA_ANULA, OBSERVACIONES_ANULA, ESTADO, FECHA_ANULA, ID_ENTIDAD, CANAL, FORMA_PAGO, CODIGO_MOVIMIENTO_CRE, 
			              SECUENCIA_ENTIDAD, ID_PROPIETARIO, NOMBRE_PROPIETARIO, FECHA_SRP, CODIGO_USUARIO_DEBITO, TIPO_PAGO, CUENTA_DEBITO) 
			  VALUES (ln_secuencia_transa_rec, REG.tipoID, REG.idContribuyente, lv_nombre_contribuyente, 'S', 
			          REG.cod_socio, Ln_PorcIva, REG.totalRubros, REG.Comision, REG.Comision + REG.totalRubros, REG.cod_movimiento, REG.cod_movimiento, 
			          null, REG.CODIGO_EMPRESA, REG.CODIGO_SUCURSAL, REG.CODIGO_AGENCIA, REG.CODIGO_USUARIO, reg.TRANDISPOSITIVO, upper(substr(reg.canal, 1, 1)), 
			          trunc(pd_fecha), lv_celular_contribuyente, lv_email_contribuyente, null, null, null, null, 
			          null, null, 'G', null, pn_entidad, reg.id_canal, null, null, 
			          reg.MOVI_NUMERO_COMPROB, reg.idContribuyente, lv_nombre_contribuyente, trunc(pd_fecha), REG.CODIGO_USUARIO, 'D', null);
		 EXCEPTION WHEN OTHERS THEN 
		 	PV_ERROR:='Error al insertar mdt_transa_rec Comp: ' || reg.MOVI_NUMERO_COMPROB|| 'Err: ' || sqlerrm;
		    return;        
		 END;
	 END LOOP;
	 
 EXCEPTION WHEN OTHERS THEN 
 	PV_ERROR:='Error al insertar datos de facturacion de BANRED Err:' || sqlerrm;
    return;
 END P_FACTURA_BR;