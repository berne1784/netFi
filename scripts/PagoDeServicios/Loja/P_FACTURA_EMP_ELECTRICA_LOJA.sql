create or replace PROCEDURE P_FACTURA_EMP_ELECTRICA_LOJA(PV_CODIGO_ERROR    out varchar2)
is
       ln_ambiente               number:=0;
       lv_establecimiento        varchar2(3);
       lv_direccion_estab        varchar2(100);
       lv_puntoemision           varchar2(3);
       lv_secuencial             varchar2(9);
       lv_ruc_empresa            varchar2(13);
       lv_razon_social           varchar2(100);
       lv_nombre_comercial       varchar2(100);
       lv_direccion_matriz        varchar2(100);
       lv_resol_contrib_especial varchar2(15);
       lv_obligado_llevar_conta  varchar2(2);
       lv_doc_electronico        varchar2(2);
       lv_email                  varchar2(100);
       lv_direccion_socio        varchar2(134);
       lv_telefono_socio         varchar2(30);

       ln_codigoporcentajeiva    number:=0;
       ln_codigoSecundario       number:=0;
       ln_tarifaiva              number:=0;
       lv_codigo                 varchar2(2):='';
       lv_forma_pago             varchar2(100);
       Ln_base_imponible         number(16,2):=0;
       Ln_Valor_Iva              number(16,2):=0;
       Ln_PorcIva                number(16,2):=0;
begin

      SELECT  codigo_secundario,valor into ln_codigoSecundario,Ln_PorcIva
      FROM FACT_PARAM_GENERALES
      WHERE valor_defecto=1
      and codigo_parametro=1;

       for S IN (
            select secuencia_pago, id_contribuyente,--fecha,
            (select movi_fecha_transa from capta_transacciones_tn  tn
            where tn.codigo_movimiento=a.codigo_movimiento) fecha,
            comision, codigo_sucursal,
            codigo_movi_reverso,
            NVL(id_contribuyente,'9999999999999') id_beneficiario,
            NVL(telefono,'.') telefono_beneficiario,
            NVL(nombre_contribuyente,'CONSUMIDOR FINAL') nombres_beneficiario,
            nvl(codigo_socio,0) codigo_socio,

            CASE WHEN es_socio='S' AND comision<=0.50 THEN 0
            ELSE comision - ROUND(comision/(ROUND(Ln_PorcIva/100,2)+1),2) END VALOR_DEVOLUCION_IVA_SOCIO,
            CASE WHEN es_socio='S' AND comision<=0.50 THEN comision
            ELSE ROUND(comision/(ROUND(Ln_PorcIva/100,2)+1),2) END VALOR_FACT_SOCIO_TARIFA0,
            NVL(CASE WHEN es_socio='N' THEN
            ROUND(comision/(ROUND(Ln_PorcIva/100,2)+1),2) END,0) VALORNETO_FACT_NOSOCIO,
            NVL(CASE WHEN es_socio='N' THEN
            comision - ROUND(comision/(ROUND(Ln_PorcIva/100,2)+1),2) END,0) VALOR_IVA_NOSOCIO,
            codigo_movimiento_ot,es_socio,
            case when substr(NVL(id_contribuyente,'9999999999999'),1,3)='999' then '07' --cosumidor final
            else
            case when length(trim(id_contribuyente))=13 then '04'  --ruc
            when length(trim(id_contribuyente))=10 then '05' --ced
            else '06' end
            end TIPO_IDENTIFICACION,
            nvl(nvl(e_mail,
            (select EMAIL from socios where codigo_socio=a.codigo_socio))
            ,'.') Email,
            'COMISION EMP_ELECTRICA_LOJA' DESCRIPCION_FACTURA,'C26' CODIGO_PROD_FACT
            FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION a
            where trim(estado)='N'
            AND id_entidad = 102
            --and TRUNC(a.fecha_registro) >= to_date('07/05/2021','dd/MM/yyyy')
            --and TRUNC(a.fecha_registro) <= to_date('14/05/2021','dd/MM/yyyy')
            --and a.codigo_sucursal not in (20)
            --and referencia in ('PJC0411')
            order by a.Fecha_Registro asc

          )
             LOOP
                  Ln_base_imponible:=0;
                  Ln_Valor_Iva:=0;

                  if trim(s.es_socio) = 'S' then
                    --Ln_base_imponible:=s.VALOR_FACT_SOCIO_TARIFA0;
                    Ln_base_imponible:=S.Comision;
                    Ln_Valor_Iva:=0;
                    ln_tarifaiva:=0;
                    ln_codigoporcentajeiva:=0;
                  else
                    Ln_base_imponible:=s.VALORNETO_FACT_NOSOCIO;
                    Ln_Valor_Iva:=s.VALOR_IVA_NOSOCIO;
                    ln_tarifaiva:=Ln_PorcIva;
                    ln_codigoporcentajeiva:=ln_codigoSecundario;

                    --Ln_base_imponible:=S.Valor_Comision;
                    --Ln_Valor_Iva:=0;
                    --ln_tarifaiva:=0;
                    --ln_codigoporcentajeiva:=0;
                  end if;

                  -- otenemos la direccion y el telefono del socio
                  begin
                    select trim(MCLI_CALLE_PRIN) || ' ' || trim(MCLI_NUMEROCASA) || ' Y ' || trim(MCLI_CALLE_SECU),
                    nvl(mcli_telefonos,'9999999')
                    into lv_direccion_socio,lv_telefono_socio
                    from socios_direcciones
                    where codigo_socio=s.codigo_socio
                    and fecha_ingreso=(SELECT MAX(FECHA_INGRESO) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s.codigo_socio);
                  EXCEPTION when others then
                    lv_direccion_socio:='Sin direccion';
                    lv_telefono_socio:='9999999';
                  end;

                  ----para obtener la forma de pago
                  select codigo, forma_pago
                  into lv_codigo, lv_forma_pago
                  from cc_elec_forma_pago
                  where codigo=20;

                  --obtenemos el codigo 1 0 2 para ver si el ambiente es de pruebas o produccion
                  select nvl(min(par_valor),0)
                  into ln_ambiente
                  from con_parametros
                  WHERE PAR_MODULO='ELECT' AND PAR_CODIGO='F.E.'
                  and per_codigo=to_char(sysdate,'yyyy') ;

                  if ln_ambiente=0 then
                     PV_CODIGO_ERROR:='No existe definido ambiente de produccion o pruebas ....';
                     return;
                  end if;

                  --aqui toma la secuencia segun la sucursal que pertenece la factura
                  begin
                    
                        select NUM_ESTABLECIMIENTO,PUNTO_EMITE,SECUENCIA
                        into lv_establecimiento,lv_puntoemision,lv_secuencial
                        from comp_documentos_autorizacion
                        WHERE CODIGO_EMPRESA = 1
                        AND CODIGO_SUCURSAL  = s.codigo_sucursal
                        AND PUNTO_EMITE <> 4
                        AND TIPO_DOCUMENTO   = 'F';
              
                  Exception when others then
                      PV_CODIGO_ERROR:='No existe creado el establecimiento en la sucursal ' || s.codigo_sucursal || ' Para la secuencia de la Factura.' || sqlerrm;
                      return;
                  end;

                  --tomamos los datos de la empresa.
                  select nvl(ruc,'0'), 'COOPERATIVA DE AHORRO Y CREDITO CREA LTDA.' as nombre,nvl(nombre1,''),direccion,resol_contrib_especial,obligado_llevar_conta
                  into lv_ruc_empresa,lv_razon_social, lv_nombre_comercial,lv_direccion_matriz,
                  lv_resol_contrib_especial,lv_obligado_llevar_conta
                  from sifv_empresas
                  where rownum=1;

                  if lv_ruc_empresa='0' then
                     PV_CODIGO_ERROR:='No existe creado empresa para facturacion en Tabla: CONF_EMPRESAS ....';
                     return;
                  end if;


                  If length(lv_nombre_comercial)=0 Then
                      lv_nombre_comercial := lv_razon_social;
                  End If;


                  --tomamos la direccion del establecimiento que emite la factura

                  select nvl(direccion,' ')
                  into lv_direccion_estab
                  from  sifv_sucursales
                  where codigo_sucursal=S.codigo_sucursal
                  and codigo_empresa=1;

                  If length(lv_direccion_estab)=0 Then
                      lv_direccion_estab := lv_direccion_matriz;
                  End If;

                  lv_doc_electronico:='01'; --FACTURA

                  IF LENGTH(S.Email)<=6 then
                     lv_email:=null;
                  else
                     lv_email:=S.email;
                  END IF;
                  lv_secuencial:=lpad(trim(lv_secuencial),9,'0');
                  -- INSERTA DATOS EN LA CABECERA DE LA FACT.
             BEGIN
               insert into cc_elec_cabeceran values  (lv_ruc_empresa,
                                                         ln_ambiente,
                                                         lv_doc_electronico,
                                                         lv_establecimiento,
                                                         lv_puntoemision,
                                                         lpad(trim(lv_secuencial),9,'0'),
                                                         lv_razon_social,
                                                         lv_nombre_comercial,
                                                         lv_direccion_matriz ,
                                                         trunc(s.Fecha), --ld_fechaemision ,
                                                         lv_direccion_estab ,
                                                         lv_resol_contrib_especial ,
                                                         lv_obligado_llevar_conta ,
                                                         s.tipo_identificacion ,
                                                         s.Nombres_Beneficiario,
                                                         s.Id_Beneficiario,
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
                                                         lv_email,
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
                      PV_CODIGO_ERROR:='Error al insertar el detalle de la fact. codigo de referencia: '|| s.Id_Contribuyente || ' Err:'|| lv_establecimiento||' '||lv_secuencial|| sqlerrm;
                      return;
                  end;

                insert into CC_ELEC_PAGOS values      (lv_ruc_empresa,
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
                    insert into CC_ELEC_DETALLE values (lv_ruc_empresa,
                                                        ln_ambiente,
                                                        lv_doc_electronico,
                                                        lv_establecimiento,
                                                        lv_puntoemision,
                                                        lpad(trim(lv_secuencial),9,'0'),
                                                        S.CODIGO_PROD_FACT, --lv_codigoprincipal,
                                                        s.descripcion_factura,-- lv_descripcion,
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
                      PV_CODIGO_ERROR:='Error al insertar el detalle de la fact. codigo referencia: '|| s.id_contribuyente || ' Err:' || sqlerrm;
                      return;
                  end;

                  --actualizo la secuncia del numero de factura
                  update comp_documentos_autorizacion 
                  set SECUENCIA =secuencia+1
                  WHERE CODIGO_EMPRESA = 1
                  AND CODIGO_SUCURSAL  = s.codigo_sucursal
                  AND PUNTO_EMITE <> 4
                  AND TIPO_DOCUMENTO   = 'F';
                 
                  --actualizo el estado de N=normal a G=Generado
                  update MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION 
                  set estado='G'
                  where trim(secuencia_pago)=trim(s.secuencia_pago)
                  and trim(codigo_movimiento_ot)=trim(s.codigo_movimiento_ot)
                  and trim(estado)='N';

       END LOOP;

EXCEPTION
WHEN OTHERS THEN
     PV_CODIGO_ERROR:=SQLERRM ;
     RETURN;
END P_FACTURA_EMP_ELECTRICA_LOJA;