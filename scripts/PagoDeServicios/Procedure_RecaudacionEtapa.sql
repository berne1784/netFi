-----PROCEDIMIENTO PARA EL PAGO DE ETAPA
---DENTRO DEL PAQUETE MDT_PAGOSERVICIOS.PK_MDT_TRANSA_RECAUDACION SE AGREGA MODIFICA Y AGREGA PROCEDIMIENTOS

--CUERPO

--Remplazar el siguiente procedimiento con el actual unicamente el cuerpo

--===========================================================================
 --===========================================================================     
      PROCEDURE P_GRABAR_TRANSA_RECAUDACION(pv_acccion                  in varchar2,
                                        pv_secuencia_pago           in varchar2,
                                        pv_tipo_id                  in varchar2,
                                        pv_id_contribuyente         in varchar2,
                                        pv_nombre_contribuyente     in varchar2,
                                        pv_es_socio                 in varchar2,
                                        pn_codigo_socio             in number,
                                        pn_porcentaje_iva           in number,
                                        pn_total_rubros             in number,
                                        pn_comision                 in number,
                                        pn_total_pagar              in number,
                                        pn_codigo_movimiento        in number,
                                        pn_codigo_movimiento_ot     in number,
                                        pv_autorizacion             in varchar2,
                                        pn_codigo_empresa           in number, 
                                        pn_codigo_sucursal          in number,
                                        pn_codigo_agencia           in number,
                                        pn_codigo_usuario           in number,       
                                        pv_nombre_maquina           in varchar2,
                                        pv_plataforma               in varchar2,
                                        pv_telefono                 in varchar2,
                                        pv_e_mail                   in varchar2,
                                        pv_observaciones_anula      in varchar2,
                                        pv_secuencia                in varchar2,
                                        pn_codigo_ip                in number,
                                        pn_entidad                  in number,
                                        pn_canal                    in varchar2,
                                        pn_forma_pago               in varchar2,                                        
                                        pn_codigo_movimiento_cre    in number,
                                        pn_secuencial_entidad       in varchar2,
                                        pn_id_propietario           in varchar2,
                                        pn_nombre_propietario       in varchar2,
                                        pv_error                    out varchar2)
                                   
  IS
    ln_codigo_movimiento            number; 
    lv_estado                       varchar2(1);
    ln_cierre_caja            number; 
    Ld_fechaTransaccion        date:=null;
  BEGIN
    if pv_acccion = 'GRABAR' then
      
    	BEGIN
          select estado
          into lv_estado 
          from coopcrea.CAPTA_CIERRE_RECAUDACION_IP
          where trunc(fecha_sistema_cierre) = trunc(sysdate) 
          and estado = 'C'
          and codigo_ip = pn_codigo_ip;
        exception when no_data_found then
          lv_estado:='';
        end;    
       
       BEGIN
          select CIERRE_CAJA
          into ln_cierre_caja 
          from MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD 
          where id_entidad = pn_codigo_ip;
        exception when no_data_found then
          ln_cierre_caja:='';
        end;
       
       IF ln_cierre_caja = 0 THEN 
       	if lv_estado = 'C' then
          pv_error := 'No se puede realizar la recaudacion debido a que se realizo el cierre.';
          return;
        end if;
       END IF; 
      
      if lv_estado IN ('C','G') then
        Ld_fechaTransaccion:=trunc(sysdate+1);
      else
        Ld_fechaTransaccion:= sysdate;
      end if;
      
      begin 
        insert into MDT_TRANSA_RECAUDACION 
               values (pv_secuencia_pago,--       VARCHAR2(10) not null,
                       pv_tipo_id,--              VARCHAR2(1),
                       pv_id_contribuyente,--     VARCHAR2(13),
                       pv_nombre_contribuyente,-- VARCHAR2(70),
                       pv_es_socio,--             VARCHAR2(1),
                       pn_codigo_socio,--         NUMBER(13),
                       pn_porcentaje_iva,--       NUMBER(16,2),
                       pn_total_rubros,--         NUMBER(16,2),
                       pn_comision,--             NUMBER(16,2),
                       pn_total_pagar,--          NUMBER(16,2),10
                       pn_codigo_movimiento,--    NUMBER(15) not null,
                       pn_codigo_movimiento_ot,-- NUMBER(15),                      
                       pv_autorizacion,--         VARCHAR2(50),
                       pn_codigo_empresa,--       NUMBER(4),
                       pn_codigo_sucursal,--      NUMBER(4),
                       pn_codigo_agencia,--       NUMBER(4),
                       pn_codigo_usuario,--       NUMBER(5),
                       pv_nombre_maquina,--       VARCHAR2(100),
                       pv_plataforma,--           VARCHAR2(1),
                       sysdate,-- fecha_registro       DATE,20
                       pv_telefono,--             VARCHAR2(15),
                       pv_e_mail, --               VARCHAR2(20)
                       null,--codigo_movi_reverso  NUMBER(15),
                       null,--codigo_suc_anula,--     NUMBER(4),
                       null,--codigo_usu_anula,--     NUMBER(5),
                       null,--autorizacion_anula --  VARCHAR2(50)
                       null,--pv_secuencia,--secuencia_anula      VARCHAR2(10),
                       null, --observaciones_anula 28
                       'N',
                       null,
                       pn_entidad,
                       pn_canal,
                       pn_forma_pago,
                       pn_codigo_movimiento_cre,
                       pn_secuencial_entidad,
                       pn_id_propietario,
                       pn_nombre_propietario,
                       Ld_fechaTransaccion);
      exception when others then
        pv_error:='Error al momento de guardar la informacion del pago(TRANSACCIONES)' || sqlerrm;
        return;
      end;
      
    else--REVERSO
      begin--Actualizamos los datos del reverso
        update MDT_TRANSA_RECAUDACION
        set codigo_movi_reverso = pn_codigo_movimiento,--  NUMBER(15),
            codigo_suc_anula = pn_codigo_sucursal,--     NUMBER(4),
            codigo_usu_anula = pn_codigo_usuario,--     NUMBER(5),
            secuencia_anula = pv_secuencia_pago,
            observaciones_anula = pv_observaciones_anula,
            estado = 'R',
            fecha_anula = sysdate
        where secuencia_pago = pv_secuencia;
      exception when others then
        pv_error:='Error al momento de actualizar la informacion del pago(TRANSACCIONES)' || sqlerrm;
        return;
      end;
      
      begin--recuperamos el codigo del movimiento para eliminar le registro del SRP 
        select codigo_movimiento
        into ln_codigo_movimiento 
        from MDT_TRANSA_RECAUDACION
        where secuencia_pago = pv_secuencia;
      exception when others then
        pv_error:='Error al momento de obtener el codigo para la anulacion del pago' || sqlerrm;
        return;
      end;
      
      if ln_codigo_movimiento is null then
        pv_error:='No existe el codigo de movimiento para anular el pago.';
        return;
      end if;
      
      begin
        delete from coopcrea.CAPTA_SRP_TRANSACCIONES
        where codigo_movimiento = ln_codigo_movimiento
        and codigo_ip = pn_codigo_ip;
      exception when others then
        pv_error:='Error al momento de eliminar el registro SRP' || sqlerrm;
        return;
      end;                         
    end if;--GRABAR
            
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error generar al Guardar la informacion del pago(TRANSACCIONES)' || sqlerrm;
  END P_GRABAR_TRANSA_RECAUDACION; 
 
  --===========================================================================
 --===========================================================================
 
 
 --Remplazar el siguiente procedimiento con el actual unicamente el cuerpo
 
  --===========================================================================
 --===========================================================================
 
  PROCEDURE P_GRABAR_RUBROS_PAGADOS(pn_id_consulta            in number,
                                    pv_id_contribuyente       in varchar2,
                                    pn_num_registro           in number,
                                    pn_anio                   in varchar2,
                                    pv_referencia             in varchar2,         
                                    pv_codinstalmedidor       in varchar2,
                                    pv_codigorubro            in varchar2,
                                    pv_secuencia_pago         in varchar2,
                                    pv_valor_adeudado         in number,
                                    pv_descripcion            in varchar2,
                                    pv_descuento              in number,
                                    pv_multa                  in number,
                                    pv_iva                    in number,
                                    pv_mora                   in varchar2,
                                    pn_codigo_movimiento      in number,
                                    pn_total_rubros           in number,
                                    pn_comision               in number,
                                    pn_entidad                in number,
                                    pn_solicitud_id           in varchar2,
                                    pn_direccion              in varchar2,
                                    pn_secuencial_entidad     in varchar2,
                                    pv_error                  out varchar2)
                                   
  IS
    ln_cuen_numero_cuenta           number;
    ln_codigo_concepto_ingreso      number;
    ln_codigo_ip                    number:=pn_entidad;
    lv_nombre_rubro                 varchar2(100);
    Ld_fechaTransaccion        date:=null;
   	lv_estado                  varchar2(1);
    
  BEGIN	  
	  
	  BEGIN
        select estado
        into lv_estado 
        from coopcrea.CAPTA_CIERRE_RECAUDACION_IP
        where trunc(fecha_sistema_cierre) = trunc(sysdate)
        and estado in('C','G')
        and codigo_ip = pn_entidad;
      exception when no_data_found then
        lv_estado:='';
      end;          
      
      if lv_estado IN ('C','G') then
        Ld_fechaTransaccion:=trunc(sysdate+1);
      else
        Ld_fechaTransaccion:= sysdate;
      end if;   	  
	  
    begin
      insert into mdt_pagoservicios.MDT_RUBRO_PAGADO 
             values (pn_id_consulta,--      NUMBER not null,
                     pv_id_contribuyente,-- VARCHAR2(13),
                     pn_num_registro,--     NUMBER not null,
                     pn_anio,--             NUMBER,
                     pv_referencia,--   VARCHAR2(50),
                     pv_codinstalmedidor,--           VARCHAR2(20),
                     pv_codigorubro,--      VARCHAR2(10)
                     pv_secuencia_pago,--       VARCHAR2(10) not null,
                     pv_valor_adeudado,
                     pv_descripcion,
                     pv_descuento,
                     pv_multa,
                     pv_iva,
                     pv_mora,
                     sysdate,
                     pn_solicitud_id,
                     pn_direccion,
                     pn_secuencial_entidad
                     );
     exception when others then
       pv_error:='Erro al momento de guardar el detalle del pago: ' || sqlerrm;
       return;
     end;
     
    --Obtenemos los datos de las cuentas de la institucion
      begin        
        select cta.cuen_numero_cuenta 
        into ln_cuen_numero_cuenta
        from mdt_pagoservicios.mdt_srp_entidad ent
        inner join mdt_pagoservicios.mdt_srp_cuentas cta
        on ent.id_entidad=cta.id_entidad
        where ent.id_entidad=ln_codigo_ip;

      exception when others then
        pv_error:='Error al obtener las cuentas de la institucion ' || sqlerrm;
        return;
      end;
      
      if ln_cuen_numero_cuenta is null then
        pv_error:='No existe la configuracion de cuentas de la institucion. Informar a sistema.';
        return;
      end if;

                   
     begin
        select codigo_concepto, descripcion
        into ln_codigo_concepto_ingreso, lv_nombre_rubro
        from mdt_pagoservicios.MDT_SRP_RUBROS 
      where codigo_concepto  = pv_codigorubro;
      exception when others then
        pv_error:='Error al obtener el concepto del rubro ' || sqlerrm || ' RUBROS';
        return;
      end; 
      
      if ln_codigo_concepto_ingreso is null then
        pv_error:='No existe la configuracion del rubro ' || pv_codigorubro;
        return;
      end if;
      --Guardamos las transacciones para enviar el SPR 
      begin
        insert into COOPCREA.CAPTA_SRP_TRANSACCIONES
        values(1,--                NUMBER,
               ln_codigo_ip,--pn_codigo_ip,--codigo_ip                     NUMBER,
               ln_cuen_numero_cuenta,--cta_ip                        NUMBER,
               ln_codigo_concepto_ingreso,--pv_rubro, --codigo_concepto_ingreso       NUMBER,
               pv_id_contribuyente,--referencia_numero_recaudacion VARCHAR2(30),
               lv_nombre_rubro,--referencia_texto_recaudacion  VARCHAR2(100),
               Ld_fechaTransaccion, 		--sysdate,--fecha                         DATE,
               pn_codigo_movimiento,--codigo_movimiento             NUMBER,
               pn_total_rubros,--valor_recaudacion             NUMBER(16,2),
               pn_comision --valor_comision                NUMBER(16,2)
               );
      exception when others then
        pv_error:='Error al momento de guardar la informacion del pago(SRP TRANSACCIONES)' || sqlerrm;
        return;
      end;                 
                    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de guardar la informacion de rubros' || sqlerrm;
  END P_GRABAR_RUBROS_PAGADOS;
	 
--===========================================================================
--=========================================================================== 



--Agregar la siguiente condicion a todos los selects que estan en el procedimiento llamado P_LISTA_TRANSA_USUARIOS

 AND tr.CANAL = '1'
 
 --===========================================================================
--=========================================================================== 
 
 --Agregar nuevos procedimientos al final de todos los procedimientos actuales:
 
    --=============================================================================
 --=============================================================================
 
   PROCEDURE P_INFO_ENTIDADES_CONCILIACION( C_DATOS_ENT       out ref_cursor,
                                			pv_error      out  varchar2)
  IS
  BEGIN
      OPEN C_DATOS_ENT FOR
      SELECT *
        FROM MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD 
      WHERE CONCILIACION = 1;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm;
  END P_INFO_ENTIDADES_CONCILIACION;
 
  --=============================================================================
 --=============================================================================
 
 PROCEDURE P_INSERT_FECHA_ESPECIAL_CONCILIACION(pn_Fecha_Especial 	in date,
                                                pn_Fecha_Laboral 	in date,
                                                pn_Estado           in varchar2,
                                                pn_Dia				in varchar2,
                                                pn_usuario_ing      in varchar2,
                                                pn_usuario_mod      in varchar2,
                                                pv_error      out  varchar2)
IS
    Ln_secuencia number:=0;
    
  BEGIN
      insert into mdt_pagoservicios.MDT_FIN_SEMANA_FERIADOS values(pn_Fecha_Especial, pn_Fecha_Laboral, pn_Estado, pn_usuario_ing, sysdate, pn_usuario_mod, sysdate, pn_Dia);     
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm;
  END P_INSERT_FECHA_ESPECIAL_CONCILIACION;
 
   --=============================================================================
 --=============================================================================
  
 PROCEDURE P_SECUENCIAS_PAGO_PARA_CONCILIACION(pn_entidad       in varchar2,
                                               pn_fecha        	in varchar2,
                                               lista_sec_pago   out ref_cursor,
                                               pv_error         out varchar2                                                
                                               )  
IS	
    fechaingreso date := to_date(pn_fecha,'dd/MM/yyyy');
 	secuencia varchar2(9):='';
    lv_estado varchar2(5);
    fechaEspecial varchar2(50):= '';
    ln_verifica_fecha       number:=0;
    ln_reg_fecha_laboral    number:=0;
    
  BEGIN
       
	   BEGIN
          select count(*)
          into ln_verifica_fecha
          from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
         WHERE FECHA  = to_date(pn_fecha,'dd/MM/yyyy');
        exception when others then
          pv_error := 'Error al momento de verificar fecha.' || sqlerrm;
          return;
        end;    
        if ln_verifica_fecha <> 0 then
          pv_error := ('El día seleccionado no se puede generar datos para conciliación. Verificar la siguiente fecha laborable');
          return;
       end if;  
       
        delete FROM MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET; 
        
        BEGIN
          select nvl(count(*),0)
          into ln_reg_fecha_laboral
          from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
         WHERE FECHA_LABORAL  = to_date(pn_fecha,'dd/MM/yyyy');
        exception when others then
          pv_error := 'Error al momento de verificar fecha laboral.' || sqlerrm;
          return;
        end;    
        if ln_reg_fecha_laboral = 0  then
        --Para el caso de fechas normales que no se encuentren contemplados en la tabla de de fechas especiales. 
            DBMS_OUTPUT.PUT_LINE('----fechaingreso----');
            FOR rant IN (
                select trant.SECUENCIA_PAGO as secu, trant.fecha_registro fechaRegistro,
                (select cr.tipo_registro || cr.tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02') AS regDetalle,
                nvl(rpad(rp.REFERENCIA,15,' '),'               ') obligacion,
                nvl(rpad(trant.NOMBRE_PROPIETARIO,40,' '),'                                    ') propietario,
                nvl(rpad(rp.codinstalmedidor,15,' '),'               ') referencia,
                nvl(lpad(trant.TOTAL_RUBROS*100,10,'0'),'0000000000') totalRubro,
                trim(substr(to_char(trant.fecha_registro,'YYYYMMDD HH24:MI:SS'),0,8)) fechaRecaudo,
                trim(substr(to_char(trant.fecha_registro,'YYYYMMDD HH24MISS'),9,15))  horaRecaudo,
                trim(substr(to_char(trant.fecha_registro,'YYYYMMDD HH24:MI:SS'),0,8)) fechaContable,
                nvl(rpad(case when trant.canal = '5' then 'BCEL'
                                     when trant.canal = '5' then 'BVIR'
                                     ELSE 'VENT' END ,4,' '),'    ') canal,
                nvl(rpad(case when trant.forma_pago = '1' then 'EFE'
                                     when trant.forma_pago = '4' or trant.forma_pago='5' then 'DCA'
                                     END,4,' '),'    ') AS formaPago,
                rp.secuencia_pago as secuenciaCrea  --nvl(lpad(rp.secuencia_pago,10,'0'),'0000000000') as secuenciaCrea
                from MDT_PAGOSERVICIOS.mdt_transa_recaudacion trant
                inner join mdt_pagoservicios.mdt_rubro_pagado rp
                on trant.secuencia_pago=rp.secuencia_pago
                where trant.ID_ENTIDAD=101 and  rp.secuencia_entidad not like '0' and trant.estado not like 'R' and id_entidad=pn_entidad and
                trunc(trant.fecha_registro) = fechaingreso
                and to_char(trant.fecha_registro,'HH24:MI') <= (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02')
                union
                select trant.SECUENCIA_PAGO as secu, trant.fecha_registro fechaRegistro,
                (select cr.tipo_registro || cr.tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02') AS regDetalle,
                nvl(rpad(rp.REFERENCIA,15,' '),'               ') obligacion,
                nvl(rpad(trant.NOMBRE_PROPIETARIO,40,' '),'                                    ') propietario,
                nvl(rpad(rp.codinstalmedidor,15,' '),'               ') referencia,
                nvl(lpad(trant.TOTAL_RUBROS*100,10,'0'),'0000000000') totalRubro,
                trim(substr(to_char(trant.fecha_registro,'YYYYMMDD HH24:MI:SS'),0,8)) fechaRecaudo,
                trim(substr(to_char(trant.fecha_registro,'YYYYMMDD HH24MISS'),9,15))  horaRecaudo,
                trim(substr(to_char(trant.fecha_registro,'YYYYMMDD HH24:MI:SS'),0,8)) fechaContable,
                nvl(rpad(case when trant.canal = '5' then 'BCEL'
                                     when trant.canal = '5' then 'BVIR'
                                     ELSE 'VENT' END ,4,' '),'    ') canal,
                nvl(rpad(case when trant.forma_pago = '1' then 'EFE'
                                     when trant.forma_pago = '4' or trant.forma_pago='5' then 'DCA'
                                     END,4,' '),'    ') AS formaPago,
                rp.secuencia_pago as secuenciaCrea  
                from MDT_PAGOSERVICIOS.mdt_transa_recaudacion trant
                inner join mdt_pagoservicios.mdt_rubro_pagado rp
                on trant.secuencia_pago=rp.secuencia_pago
                where trant.ID_ENTIDAD=pn_entidad and  rp.secuencia_entidad not like '0' and trant.estado not like 'R'  and --id_entidad=pn_entidad and 
                trunc(trant.fecha_registro) = fechaingreso-1
                and to_char(trant.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02')
                )
                LOOP 
                    INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                    values (rant.regDetalle, rant.obligacion, rant.propietario, rant.referencia, rant.totalRubro, rant.fechaRecaudo,
                            rant.horaRecaudo, rant.fechaContable, rant.canal, rant.formaPago, rant.secuenciaCrea, rant.secuenciaCrea);
                            
                END LOOP;
                commit;
                OPEN lista_sec_pago FOR
                      SELECT d.secuencia_pago
                      FROM MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET D;
                return;
       ELSE 
    
         --Realiza la busqueda de las fechas especiales, tanto como feriados como sabados y domingos.    
          FOR FEC IN (
                select fsf.fecha AS fecha, fsf.fecha_laboral as laboral from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fsf 
                where trunc(fsf.fecha_laboral) = fechaingreso
                
          )
          LOOP
            DBMS_OUTPUT.PUT_LINE(FEC.FECHA||'-----'||FEC.laboral);
           --Recorre los dias especiales fecha, que integran la fecha contable o laboral.
            FOR reg IN (      
                 select tr.SECUENCIA_PAGO as secu, tr.fecha_registro fechaRegistro,
                (select cr.tipo_registro || cr.tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02') AS regDetalle,
                nvl(rpad(rp.REFERENCIA,15,' '),'               ') obligacion,
                nvl(rpad(tr.NOMBRE_PROPIETARIO,40,' '),'                                    ') propietario,
                nvl(rpad(rp.codinstalmedidor,15,' '),'               ') referencia,
                nvl(lpad(tr.TOTAL_RUBROS*100,10,'0'),'0000000000') totalRubro,
                trim(substr(to_char(tr.fecha_registro,'YYYYMMDD HH24:MI:SS'),0,8)) fechaRecaudo,
                trim(substr(to_char(tr.fecha_registro,'YYYYMMDD HH24MISS'),9,15))  horaRecaudo,
                trim(substr(to_char(FEC.laboral,'YYYYMMDD HH24:MI:SS'),0,8)) fechaContable,
                nvl(rpad(case when tr.canal = '5' then 'BCEL'
                                     when tr.canal = '5' then 'BVIR'
                                     ELSE 'VENT' END ,4,' '),'    ') canal,
                nvl(rpad(case when tr.forma_pago = '1' then 'EFE'
                                     when tr.forma_pago = '4' or tr.forma_pago='5' then 'DCA'
                                     END,4,' '),'    ') AS formaPago,
                rp.secuencia_pago as secuenciaCrea  --nvl(lpad(rp.secuencia_pago,10,'0'),'0000000000') as secuenciaCrea
                from MDT_PAGOSERVICIOS.mdt_transa_recaudacion tr
                inner join mdt_pagoservicios.mdt_rubro_pagado rp
                on tr.secuencia_pago=rp.secuencia_pago
                where tr.ID_ENTIDAD=pn_entidad and  rp.secuencia_entidad not like '0' and tr.estado not like 'R'  and --id_entidad=pn_entidad and 
                trunc(tr.fecha_registro) = FEC.fecha
                )
                LOOP 
                DBMS_OUTPUT.PUT_LINE(reg.secu||'----'||reg.fechaRegistro);
                     INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                    values (reg.regDetalle, reg.obligacion, reg.propietario, reg.referencia, reg.totalRubro, reg.fechaRecaudo,
                            reg.horaRecaudo, reg.fechaContable, reg.canal, reg.formaPago, reg.secuenciaCrea, reg.secuenciaCrea);
                END LOOP;
                
                 DBMS_OUTPUT.PUT_LINE('----');                 
        END LOOP;
        
        --Recorre los comprobantes que  integran la fecha contable o laboral
         FOR FECLAB IN (
                select fsf.fecha_laboral as laboral from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fsf 
                where trunc(fsf.fecha_laboral) = fechaingreso and rownum <=1
                
          )LOOP
                 FOR reglab IN (
                 select tr.SECUENCIA_PAGO as secu, tr.fecha_registro fechaRegistro,
                (select cr.tipo_registro || cr.tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02') AS regDetalle,
                nvl(rpad(rp.REFERENCIA,15,' '),'               ') obligacion,
                nvl(rpad(tr.NOMBRE_PROPIETARIO,40,' '),'                                    ') propietario,
                nvl(rpad(rp.codinstalmedidor,15,' '),'               ') referencia,
                nvl(lpad(tr.TOTAL_RUBROS*100,10,'0'),'0000000000') totalRubro,
                trim(substr(to_char(tr.fecha_registro,'YYYYMMDD HH24:MI:SS'),0,8)) fechaRecaudo,
                trim(substr(to_char(tr.fecha_registro,'YYYYMMDD HH24MISS'),9,15))  horaRecaudo,
                trim(substr(to_char(FECLAB.laboral,'YYYYMMDD HH24:MI:SS'),0,8)) fechaContable,
                nvl(rpad(case when tr.canal = '5' then 'BCEL'
                                     when tr.canal = '5' then 'BVIR'
                                     ELSE 'VENT' END ,4,' '),'    ') canal,
                nvl(rpad(case when tr.forma_pago = '1' then 'EFE'
                                     when tr.forma_pago = '4' or tr.forma_pago='5' then 'DCA'
                                     END,4,' '),'    ') AS formaPago,
                rp.secuencia_pago as secuenciaCrea 
                from MDT_PAGOSERVICIOS.mdt_transa_recaudacion tr
                inner join mdt_pagoservicios.mdt_rubro_pagado rp
                on tr.secuencia_pago=rp.secuencia_pago
                where tr.ID_ENTIDAD=pn_entidad and  rp.secuencia_entidad not like '0' and tr.estado not like 'R'  and 
                trunc(tr.fecha_registro) = FECLAB.laboral
                and to_char(tr.fecha_registro,'HH24:MI') <= (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02')
                )
                LOOP 
                DBMS_OUTPUT.PUT_LINE(reglab.secu||'----'||reglab.fechaRegistro);
                     INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                    values (reglab.regDetalle, reglab.obligacion, reglab.propietario, reglab.referencia, reglab.totalRubro, reglab.fechaRecaudo,
                            reglab.horaRecaudo, reglab.fechaContable, reglab.canal, reglab.formaPago, reglab.secuenciaCrea, reglab.secuenciaCrea);
                END LOOP;        
            END LOOP;
          
        
        --Recorre el dia anterior del primer dia especial, para pagos posteriores a la hora del cierre de corte
        FOR ant01 IN (
                select min(fant.fecha-1) AS fecha from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fant 
                where trunc(fant.fecha_laboral) = fechaingreso
                
            )
            loop
            DBMS_OUTPUT.PUT_LINE('DiaAnterior: '||'----'||ant01.fecha);
            FOR rant IN (
                select trant.SECUENCIA_PAGO as secu, trant.fecha_registro fechaRegistro,
                (select cr.tipo_registro || cr.tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02') AS regDetalle,
                nvl(rpad(rp.REFERENCIA,15,' '),'               ') obligacion,
                nvl(rpad(trant.NOMBRE_PROPIETARIO,40,' '),'                                    ') propietario,
                nvl(rpad(rp.codinstalmedidor,15,' '),'               ') referencia,
                nvl(lpad(trant.TOTAL_RUBROS*100,10,'0'),'0000000000') totalRubro,
                trim(substr(to_char(trant.fecha_registro,'YYYYMMDD HH24:MI:SS'),0,8)) fechaRecaudo,
                trim(substr(to_char(trant.fecha_registro,'YYYYMMDD HH24MISS'),9,15))  horaRecaudo,
                trim(substr(to_char(fechaingreso,'YYYYMMDD HH24:MI:SS'),0,8)) fechaContable,
                nvl(rpad(case when trant.canal = '5' then 'BCEL'
                                     when trant.canal = '5' then 'BVIR'
                                     ELSE 'VENT' END ,4,' '),'    ') canal,
                nvl(rpad(case when trant.forma_pago = '1' then 'EFE'
                                     when trant.forma_pago = '4' or trant.forma_pago='5' then 'DCA'
                                     END,4,' '),'    ') AS formaPago,
                rp.secuencia_pago as secuenciaCrea 
                from MDT_PAGOSERVICIOS.mdt_transa_recaudacion trant
                inner join mdt_pagoservicios.mdt_rubro_pagado rp
                on trant.secuencia_pago=rp.secuencia_pago
                where trant.ID_ENTIDAD=pn_entidad and  rp.secuencia_entidad not like '0' and trant.estado not like 'R'  and --id_entidad=pn_entidad and 
                trunc(trant.fecha_registro) = ant01.fecha
                and to_char(trant.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02')			
                )
                LOOP 
                DBMS_OUTPUT.PUT_LINE('DIAANTERIOR: '||rant.secu||'----'||rant.fechaRegistro);
                    INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                    values (rant.regDetalle, rant.obligacion, rant.propietario, rant.referencia, rant.totalRubro, rant.fechaRecaudo,
                            rant.horaRecaudo, rant.fechaContable, rant.canal, rant.formaPago, rant.secuenciaCrea, rant.secuenciaCrea);
                            
                END LOOP;
                
            end loop;
            COMMIT;   
          OPEN lista_sec_pago FOR
                  SELECT d.secuencia_pago
                  FROM MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET D;
                  
        end if;
        --else 
       
    
    EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm; 
    
    
  END P_SECUENCIAS_PAGO_PARA_CONCILIACION;
   
 
 --=============================================================================
 --=============================================================================
 
 PROCEDURE P_CONCILIACION( C_CAB_CONCILIACION       out ref_cursor,
                            C_DET_CONCILIACION       out ref_cursor,
                            pv_error                 out varchar2)
  IS
    
    
  BEGIN
 
    open c_cab_conciliacion for
    select * from (   
        select (select cr.tipo_registro || cr.tipo_proceso || cr.codigo_entidad || cr.cuenta_bancaria || cr.codigo_archivo from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='01')
        || (select min(cab.fecha_recaudacion) from  MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET cab) || cab.fecha_contable || (nvl(lpad((select count(*) from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET),8,'0'),'00000000')) 
        || nvl(lpad((select sum(cab.valor_pagado) from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET  ),15,'0'),'0000000000')
        || (select rpad(' ',68,' ') from dual) as DATOS_CABECERA,
        (select 'RES_REM_'|| (trim(substr(to_char(to_date(cab.fecha_contable,'yyyy/MM/dd'),'YYYYMMDD'),0,8))) 
                || (select cr.cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='01') from dual) || '.TXT' as NOMBRE_ARCHIVO
        from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET cab
         order by cab.fecha_contable desc
        ) where rownum<=1;
        
    open C_DET_CONCILIACION for 
        select (tr.DATOS_DETALLE || tr.OBLIGACION_CLIENTE || tr.NOMBRE_CLIENTE  || tr.REFERENCIA || tr.VALOR_PAGADO || tr.FECHA_RECAUDACION || tr.HORA_RECAUDACION || 
        tr.FECHA_CONTABLE || tr.CANAL_PAGO || tr.FORMA_PAGO) as DATOS_DETALLE, tr.SECUENCIA_PAGO        
        from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET tr;
    
     
   EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las consultas de conciliacion ETAPA.' || sqlerrm;
    
  END P_CONCILIACION;

  --=============================================================================
 --=============================================================================
 
 
 
 --DECLARACION
 --declaracion de los nuevos procedimientos 
 
 
  --=============================================================================
 --=============================================================================
                     
 PROCEDURE P_INFO_ENTIDADES_CONCILIACION(C_DATOS_ENT       out ref_cursor,
                                		 pv_error      out  varchar2);
                               
 --=============================================================================    
 --=============================================================================    
 
 PROCEDURE P_INSERT_FECHA_ESPECIAL_CONCILIACION(pn_Fecha_Especial 	in date,
                                                pn_Fecha_Laboral 	in date,
                                                pn_Estado           in varchar2,
                                                pn_Dia				in varchar2,
                                                pn_usuario_ing      in varchar2,
                                                pn_usuario_mod      in varchar2,
                                                pv_error            out  varchar2);
                               
 --=============================================================================    
 --=============================================================================    
 
 PROCEDURE P_SECUENCIAS_PAGO_PARA_CONCILIACION( pn_entidad      in varchar2,
                                                pn_fecha        in varchar2,
                                                lista_sec_pago  out ref_cursor,
                                                pv_error        out varchar2                                              
                                                );  
 
 --=============================================================================    
 --=============================================================================    
 
  PROCEDURE P_CONCILIACION( C_CAB_CONCILIACION       out ref_cursor,
                            C_DET_CONCILIACION       out ref_cursor,
                            pv_error                 out varchar2);
                            
                             
 --=============================================================================    
 --=============================================================================    
 