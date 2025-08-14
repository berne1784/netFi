--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 19-agosto-2022
-- Descripcion: Se debe crear el siguiente paquete para las conciliaciones
--------------------------------------------------------------------------------


--=========================================================================================================================================================================================================================================================
--
-- DECLARACION MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES
--
--=========================================================================================================================================================================================================================================================

CREATE OR REPLACE PACKAGE MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES AS 

   TYPE ref_cursor IS REF CURSOR;

   PROCEDURE P_SECUENCIAS_PAGO_PARA_CONCILIACION( pn_entidad      in varchar2,
                                                pn_fecha        in varchar2,
                                                lista_sec_pago  out ref_cursor,
                                                pv_error        out varchar2                                              
                                                );  
 
 --=============================================================================    
 --=============================================================================    
 
  PROCEDURE P_CONCILIACION( pn_entidad               in varchar2,
                            C_CAB_CONCILIACION       out ref_cursor,
                            C_DET_CONCILIACION       out ref_cursor,
                            pv_error                 out varchar2);
                           
 --=============================================================================    
 --=============================================================================                              
                      
 PROCEDURE P_INFO_ENTIDADES_CONCILIACION(C_DATOS_ENT       out ref_cursor,
                                		 pv_error      out  varchar2);
                               
 --=============================================================================    
 --============================================================================= 
 
END PK_MDT_CONCILIACIONES;

--=========================================================================================================================================================================================================================================================
--
-- CUERPO MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES
--
--=========================================================================================================================================================================================================================================================
CREATE OR REPLACE PACKAGE BODY MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES AS

 --===========================================================================
--Descripcion: Obtiene secuencias para conciliacion antes del cierre de caja por codigo de entidad
 --===========================================================================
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
    ln_aux_entidad          varchar2(5):='';
    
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
       
       ------------------------------------------------------------------------------------------------------------------------------------------------------
       ------------------------------CONCILIACION PARA CISNERGIA LOJA    ------------------------------------------------------------------------------------
       ------------------------------------------------------------------------------------------------------------------------------------------------------
       
       if pn_entidad = '102' then
            delete FROM MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET where CODIGO_IP=pn_entidad;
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
                    select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                    (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                    (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                            to_char(total_rubros) as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, rp.referencia as contrato,
                            nvl(rpad(case when tr.canal = '5' then 'BCEL'
                                                         when tr.canal = '4' then 'BVIR'
                                                         ELSE 'VENT' END ,4,' '),'    ') as canal,
                            tr.secuencia_pago as secuenciaPago
                    from mdt_pagoservicios.mdt_transa_recaudacion tr 
                    inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                    on tr.secuencia_pago=rp.secuencia_pago
                    where tr.estado in ('N') and tr.id_entidad=pn_entidad 
                    and trunc(tr.fecha_registro) = fechaingreso
                    and to_char(tr.fecha_registro,'HH24:MI') <= (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad)
                    union --MAS Pagos de cisnergia dia anterior luego de la hora de cierre. 
                    select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                    (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                    (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                            to_char(total_rubros) as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, rp.referencia as contrato,
                            nvl(rpad(case when tr.canal = '5' then 'BCEL'
                                                         when tr.canal = '4' then 'BVIR'
                                                         ELSE 'VENT' END ,4,' '),'    ') as canal,
                            tr.secuencia_pago as secuenciaPago
                    from mdt_pagoservicios.mdt_transa_recaudacion tr 
                    inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                    on tr.secuencia_pago=rp.secuencia_pago
                    where tr.estado in ('N') and tr.id_entidad=pn_entidad 
                    and trunc(tr.fecha_registro) = fechaingreso-1
                    and to_char(tr.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad)
                    --Reversos de cisnergia dia actual antes de la hora del cierrre 
                    union
                    select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                    (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                    (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                            '' as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, '' as contrato,'' as canal,
                            tr.secuencia_pago as secuenciaPago
                    from mdt_pagoservicios.mdt_transa_recaudacion tr 
                    inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                    on tr.secuencia_pago=rp.secuencia_pago
                    where tr.estado in ('R') and tr.id_entidad=pn_entidad 
                    and trunc(tr.fecha_registro) = fechaingreso
                    and to_char(tr.fecha_registro,'HH24:MI') <= (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad)
                    union --MAS Reversos de cisnergia del dia anterior luego de la hora de cierre. 
                    select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                    (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                    (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                            '' as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, '' as contrato,'' as canal,
                            tr.secuencia_pago as secuenciaPago
                    from mdt_pagoservicios.mdt_transa_recaudacion tr 
                    inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                    on tr.secuencia_pago=rp.secuencia_pago
                    where tr.estado in ('R') and tr.id_entidad=pn_entidad 
                    and trunc(tr.fecha_registro) = fechaingreso-1
                    and to_char(tr.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad)
                    )
                    LOOP 
                    --DBMS_OUTPUT.PUT_LINE('DIAANTERIOR: '||rant.secu||'----'||rant.fechaRegistro);
                        INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                        values (pn_entidad, rant.oficinaExterna, rant.cajaExterna, rant.contrato, rant.totalRubros, rant.fecha,
                                '','', rant.canal, rant.tipoMovimiento, rant.secuenciaPago, '', pn_entidad);
                                 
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
                    select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                    (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                    (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                            to_char(total_rubros) as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, rp.referencia as contrato,
                            nvl(rpad(case when tr.canal = '5' then 'BCEL'
                                                         when tr.canal = '4' then 'BVIR'
                                                         ELSE 'VENT' END ,4,' '),'    ') as canal,
                            tr.secuencia_pago as secuenciaPago
                    from mdt_pagoservicios.mdt_transa_recaudacion tr 
                    inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                    on tr.secuencia_pago=rp.secuencia_pago
                    where tr.ID_ENTIDAD=pn_entidad and tr.estado in ('N')
                    and trunc(tr.fecha_registro) = FEC.fecha                                
                    union   --Reversos de cisnergia dia actual antes de la hora del cierrre 
                    select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                    (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                    (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                            '' as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, '' as contrato,'' as canal,
                            tr.secuencia_pago as secuenciaPago
                    from mdt_pagoservicios.mdt_transa_recaudacion tr 
                    inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                    on tr.secuencia_pago=rp.secuencia_pago
                    where tr.ID_ENTIDAD=pn_entidad and tr.estado in ('R')
                    and trunc(tr.fecha_registro) = FEC.fecha
                    )
                    LOOP 
                    --DBMS_OUTPUT.PUT_LINE(reg.secu||'----'||reg.fechaRegistro);
                         INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                        values (pn_entidad, reg.oficinaExterna, reg.cajaExterna, reg.contrato, reg.totalRubros, reg.fecha,
                                '','', reg.canal, reg.tipoMovimiento, reg.secuenciaPago, '', pn_entidad);
                    END LOOP;
                    
                     DBMS_OUTPUT.PUT_LINE('----');                 
            END LOOP;
            
            --Recorre los comprobantes que  integran la fecha contable o laboral
             FOR FECLAB IN (
                    select fsf.fecha_laboral as laboral from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fsf 
                    where trunc(fsf.fecha_laboral) = fechaingreso and rownum <=1
                    
              )LOOP
                     FOR reglab IN (
                        select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                        (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                        (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                                to_char(total_rubros) as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, rp.referencia as contrato,
                                nvl(rpad(case when tr.canal = '5' then 'BCEL'
                                                             when tr.canal = '4' then 'BVIR'
                                                             ELSE 'VENT' END ,4,' '),'    ') as canal,
                                tr.secuencia_pago as secuenciaPago
                        from mdt_pagoservicios.mdt_transa_recaudacion tr 
                        inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                        on tr.secuencia_pago=rp.secuencia_pago
                        where tr.ID_ENTIDAD=pn_entidad and tr.estado in ('N')
                        and trunc(tr.fecha_registro) = FECLAB.laboral
                        and to_char(tr.fecha_registro,'HH24:MI') <= (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad)
                        union   --Reversos de cisnergia dia actual antes de la hora del cierrre 
                        select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                        (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                        (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                                '' as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, '' as contrato,'' as canal,
                                tr.secuencia_pago as secuenciaPago
                        from mdt_pagoservicios.mdt_transa_recaudacion tr 
                        inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                        on tr.secuencia_pago=rp.secuencia_pago
                        where tr.ID_ENTIDAD=pn_entidad and tr.estado in ('R')
                        and trunc(tr.fecha_registro) = FECLAB.laboral
                        and to_char(tr.fecha_registro,'HH24:MI') <= (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad)
                    )
                    LOOP 
                    --DBMS_OUTPUT.PUT_LINE(reglab.secu||'----'||reglab.fechaRegistro);
                         INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                        values (pn_entidad, reglab.oficinaExterna, reglab.cajaExterna, reglab.contrato, reglab.totalRubros, reglab.fecha,
                                '','', reglab.canal, reglab.tipoMovimiento, reglab.secuenciaPago, '', pn_entidad);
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
                    select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                        (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                        (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                                to_char(total_rubros) as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, rp.referencia as contrato,
                                nvl(rpad(case when tr.canal = '5' then 'BCEL'
                                                             when tr.canal = '4' then 'BVIR'
                                                             ELSE 'VENT' END ,4,' '),'    ') as canal,
                                tr.secuencia_pago as secuenciaPago
                        from mdt_pagoservicios.mdt_transa_recaudacion tr 
                        inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                        on tr.secuencia_pago=rp.secuencia_pago
                        where tr.ID_ENTIDAD=pn_entidad and tr.estado in ('N')
                        and trunc(tr.fecha_registro) = ant01.fecha
                        and to_char(tr.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad)
                        union   --Reversos de cisnergia dia actual antes de la hora del cierrre 
                        select (case when tr.estado='N' then 'P' else 'R' end) as  tipoMovimiento,
                        (select codigo_entidad||'-'||oficina_interna||'-'||tipo_proceso||'-'||cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as oficinaExterna,  
                        (select codigo_entidad_externa||'-'||oficina_interna||'-'||codigo_archivo||'-'||tipo_proceso from mdt_pagoservicios.mdt_conciliacion_recaudacion where id_entidad=pn_entidad ) as cajaExterna, 
                                '' as totalRubros, to_char(tr.fecha_registro,'yyyy-MM-dd') as fecha, '' as contrato,'' as canal,
                                tr.secuencia_pago as secuenciaPago
                        from mdt_pagoservicios.mdt_transa_recaudacion tr 
                        inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
                        on tr.secuencia_pago=rp.secuencia_pago
                        where tr.ID_ENTIDAD=pn_entidad and tr.estado in ('R')
                        and trunc(tr.fecha_registro) = ant01.fecha
                        and to_char(tr.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where cr.id_entidad=pn_entidad)
                    
                    )
                    LOOP 
                    --DBMS_OUTPUT.PUT_LINE('DIAANTERIOR: '||rant.secu||'----'||rant.fechaRegistro);
                        INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                        values (pn_entidad, rant.oficinaExterna, rant.cajaExterna, rant.contrato, rant.totalRubros, rant.fecha,
                                '','', rant.canal, rant.tipoMovimiento, rant.secuenciaPago, '', pn_entidad);
                                
                    END LOOP;
                    
                end loop;
                COMMIT;   
              OPEN lista_sec_pago FOR
                      SELECT d.secuencia_pago
                      FROM MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET D;
                      
            end if;
            --else 
       
       ------------------------------------------------------------------------------------------------------------------------------------------------------
       ------------------------------CONCILIACION PARA ETAPA    --------------------------------------------------------------------------------------------
       ------------------------------------------------------------------------------------------------------------------------------------------------------
       else 
       
        delete FROM MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET where CODIGO_IP=pn_entidad;

        
        BEGIN
          select nvl(count(*),0)
          into ln_reg_fecha_laboral
          from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados 
         WHERE FECHA_LABORAL  = to_date(pn_fecha,'dd/MM/yyyy');
        exception when others then
          pv_error := 'Error al momento de verificar fecha laboral.' || sqlerrm;
          return;
        end;    
        --if ln_reg_fecha_laboral <> 0 then
        --  pv_error := ('El día seleccionado no se puede generar datos para conciliación. Verificar la siguiente fecha laborable');
        --  return;
       --end if;  
       
       -- if lv_estado = 'ERROR' then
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
                                     when trant.canal = '4' then 'BVIR'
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
                                     when trant.canal = '4' then 'BVIR'
                                     ELSE 'VENT' END ,4,' '),'    ') canal,
                nvl(rpad(case when trant.forma_pago = '1' then 'EFE'
                                     when trant.forma_pago = '4' or trant.forma_pago='5' then 'DCA'
                                     END,4,' '),'    ') AS formaPago,
                rp.secuencia_pago as secuenciaCrea  --nvl(lpad(rp.secuencia_pago,10,'0'),'0000000000') as secuenciaCrea
                from MDT_PAGOSERVICIOS.mdt_transa_recaudacion trant
                inner join mdt_pagoservicios.mdt_rubro_pagado rp
                on trant.secuencia_pago=rp.secuencia_pago
                where trant.ID_ENTIDAD=pn_entidad and  rp.secuencia_entidad not like '0' and trant.estado not like 'R'  and --id_entidad=pn_entidad and 
                trunc(trant.fecha_registro) = fechaingreso-1
                and to_char(trant.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02')
                )
                LOOP 
                --DBMS_OUTPUT.PUT_LINE('DIAANTERIOR: '||rant.secu||'----'||rant.fechaRegistro);
                    INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                    values (rant.regDetalle, rant.obligacion, rant.propietario, rant.referencia, rant.totalRubro, rant.fechaRecaudo,
                            rant.horaRecaudo, rant.fechaContable, rant.canal, rant.formaPago, rant.secuenciaCrea, rant.secuenciaCrea, pn_entidad);
                            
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
                --select tr.secuencia_pago as secu from MDT_PAGOSERVICIOS.mdt_transa_recaudacion tr where to_date(tr.fecha_registro,'dd/MM/yyyy') = FEC.FECHA           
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
                                     when tr.canal = '4' then 'BVIR'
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
                            reg.horaRecaudo, reg.fechaContable, reg.canal, reg.formaPago, reg.secuenciaCrea, reg.secuenciaCrea, pn_entidad);
                END LOOP;
                
                 DBMS_OUTPUT.PUT_LINE('----');                 
        END LOOP;
        
        --Recorre los comprobantes que  integran la fecha contable o laboral
         FOR FECLAB IN (
                select fsf.fecha_laboral as laboral from MDT_PAGOSERVICIOS.mdt_fin_semana_feriados fsf 
                where trunc(fsf.fecha_laboral) = fechaingreso and rownum <=1
                
          )LOOP
                 FOR reglab IN (
                --select tr.secuencia_pago as secu from MDT_PAGOSERVICIOS.mdt_transa_recaudacion tr where to_date(tr.fecha_registro,'dd/MM/yyyy') = FEC.FECHA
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
                                     when tr.canal = '4' then 'BVIR'
                                     ELSE 'VENT' END ,4,' '),'    ') canal,
                nvl(rpad(case when tr.forma_pago = '1' then 'EFE'
                                     when tr.forma_pago = '4' or tr.forma_pago='5' then 'DCA'
                                     END,4,' '),'    ') AS formaPago,
                rp.secuencia_pago as secuenciaCrea  --nvl(lpad(rp.secuencia_pago,10,'0'),'0000000000') as secuenciaCrea
                from MDT_PAGOSERVICIOS.mdt_transa_recaudacion tr
                inner join mdt_pagoservicios.mdt_rubro_pagado rp
                on tr.secuencia_pago=rp.secuencia_pago
                where tr.ID_ENTIDAD=pn_entidad and  rp.secuencia_entidad not like '0' and tr.estado not like 'R'  and --id_entidad=pn_entidad and 
                trunc(tr.fecha_registro) = FECLAB.laboral
                and to_char(tr.fecha_registro,'HH24:MI') <= (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02')
                --and to_char(tr.fecha_registro,'HH24:MI') > (select cr.hora_cierre from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='02')
                )
                LOOP 
                DBMS_OUTPUT.PUT_LINE(reglab.secu||'----'||reglab.fechaRegistro);
                     INSERT INTO MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET 
                    values (reglab.regDetalle, reglab.obligacion, reglab.propietario, reglab.referencia, reglab.totalRubro, reglab.fechaRecaudo,
                            reglab.horaRecaudo, reglab.fechaContable, reglab.canal, reglab.formaPago, reglab.secuenciaCrea, reglab.secuenciaCrea, pn_entidad);
                END LOOP;
                --COMMIT;                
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
                                     when trant.canal = '4' then 'BVIR'
                                     ELSE 'VENT' END ,4,' '),'    ') canal,
                nvl(rpad(case when trant.forma_pago = '1' then 'EFE'
                                     when trant.forma_pago = '4' or trant.forma_pago='5' then 'DCA'
                                     END,4,' '),'    ') AS formaPago,
                rp.secuencia_pago as secuenciaCrea  --nvl(lpad(rp.secuencia_pago,10,'0'),'0000000000') as secuenciaCrea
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
                            rant.horaRecaudo, rant.fechaContable, rant.canal, rant.formaPago, rant.secuenciaCrea, rant.secuenciaCrea, pn_entidad);
                            
                END LOOP;
                
            end loop;
            COMMIT;
        end if;
       
       end if;
       
       OPEN lista_sec_pago FOR
          SELECT d.secuencia_pago
          FROM MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET D
          WHERE D.codigo_ip=pn_entidad;
    
    EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las entidades.' || sqlerrm; 
    
    
  END P_SECUENCIAS_PAGO_PARA_CONCILIACION;
   
 
 --===========================================================================
--Descripcion: Obtiene datos para armar archivo de conciliacion por entidad
 --===========================================================================
 
 PROCEDURE P_CONCILIACION(  pn_entidad               in varchar2,
                            C_CAB_CONCILIACION       out ref_cursor,
                            C_DET_CONCILIACION       out ref_cursor,
                            pv_error                 out varchar2)
  IS    
    
  BEGIN
    
    if pn_entidad = '102' then
        open C_CAB_CONCILIACION for
        select '' as DATOS_CABECERA,''as NOMBRE_ARCHIVO
            from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET cab
            where codigo_ip=pn_entidad and rownum<1;
            
        open C_DET_CONCILIACION for
            select tr.forma_pago, tr.nombre_cliente, tr.obligacion_cliente, tr.valor_pagado, tr.fecha_recaudacion, tr.canal_pago, tr.referencia, TR.SECUENCIA_PAGO
            from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET tr
            where tr.codigo_ip=pn_entidad;

    else		
        open c_cab_conciliacion for
        select * from (   
            select (select cr.tipo_registro || cr.tipo_proceso || cr.codigo_entidad || cr.cuenta_bancaria || cr.codigo_archivo from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='01')
            || (select min(det.fecha_recaudacion) from  MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET det where det.codigo_ip=cab.codigo_ip) || cab.fecha_contable || (nvl(lpad((select count(*) from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET det where det.codigo_ip=cab.codigo_ip ),8,'0'),'00000000')) 
            || nvl(lpad((select sum(det.valor_pagado) from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET det where det.codigo_ip=cab.codigo_ip),15,'0'),'0000000000')
            || (select rpad(' ',68,' ') from dual) as DATOS_CABECERA,
            (select 'RES_REM_'|| (trim(substr(to_char(to_date(cab.fecha_contable,'yyyy/MM/dd'),'YYYYMMDD'),0,8))) 
                    || (select cr.cuenta_bancaria from mdt_pagoservicios.mdt_conciliacion_recaudacion cr where  cr.tipo_registro='01') from dual) || '.TXT' as NOMBRE_ARCHIVO
            from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET cab
            where cab.codigo_ip=pn_entidad
             order by cab.fecha_contable desc
            ) where rownum<=1;
            
        open C_DET_CONCILIACION for 
            select (tr.DATOS_DETALLE || tr.OBLIGACION_CLIENTE || tr.NOMBRE_CLIENTE  || tr.REFERENCIA || tr.VALOR_PAGADO || tr.FECHA_RECAUDACION || tr.HORA_RECAUDACION || 
            tr.FECHA_CONTABLE || tr.CANAL_PAGO || tr.FORMA_PAGO) as DATOS_DETALLE, tr.SECUENCIA_PAGO        
            from MDT_PAGOSERVICIOS.MDT_CONCILIACION_DET tr
             where tr.codigo_ip=pn_entidad;
    end if;
    
    
     
   EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las consultas de conciliacion ETAPA.' || sqlerrm;
    
  END P_CONCILIACION;
 
--===========================================================================
--Descripcion: Obtiene entidades que se hagan conciliaciones
--===========================================================================
 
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
--===========================================================================
--Descripcion: Obtiene reporte de pago directo
--===========================================================================
 PROCEDURE P_COMPENSACION_BR(pn_entidad               in number,
                             pv_fecha                 in varchar2,
	                         C_CAB_CONCILIACION       out ref_cursor,
	                         C_DET_CONCILIACION       out ref_cursor,
	                         pv_error                 out varchar2)
  IS    
    fechaingreso date := to_date(pv_fecha,'dd/MM/yyyy');
  BEGIN
    
        open C_CAB_CONCILIACION for
	        select 'ORD/REC' IN_OUT,
					'CUENTA_ORDENANTE' CUENTA_ORDENANTE,
					'CUENTA_RECEPTORA' CUENTA_RECEPTORA,
					'CANAL' CANAL,
					'SEC_TRX' SEC_TRX,
					'COD_RECEP' COD_RECEP,
					'NOM_RECEP' NOM_RECEP,
					'FECHA_TRANSA' FECHA_TRANSA,
					'CTA_ORDENATE' CTA_ORDENATE,
					'CTA_RECEPTORA' CTA_RECEPTORA,
					'MONTO_TRX' MONTO_TRX,
					'TRANOBSERVACIONES' TRANOBSERVACIONES,
					'FECHA_SISTEMA' FECHA_SISTEMA,
					'FECHA_CONCILIACION' FECHA_CONCILIACION,
					'FECHA_CONTABLE' FECHA_CONTABLE
			from dual;
            
        open C_DET_CONCILIACION for
            select (CASE WHEN cttio.in_out = 'I' AND mpctt2.ESTADO_VALOR = 'C' THEN 'RECEPTOR'
			             WHEN cttio.in_out = 'I' AND mpctt2.ESTADO_VALOR = 'D' THEN 'RECEPTOR - REVERSO'
			             WHEN cttio.in_out = 'E' AND mpctt2.ESTADO_VALOR = 'D' THEN 'ORDENANTE'
			             WHEN cttio.in_out = 'E' AND mpctt2.ESTADO_VALOR = 'C' THEN 'ORDENANTE - REVERSO'
			       END) in_out,
			       cttio.CUENUMEROCUENTAORIGEN cuenta_ordenante,
			       cttio.CUENUMEROCUENTADESTINO cuenta_receptora,
			       cttio.TRANPLATAFORMA canal,
			       ctt.movi_numero_comprob sec_trx,
			       cttio.CODIGOINSFINANCIERA cod_recep,
			       (select nombre from MDT_PAGOSERVICIOS.MDT_PD_ENTIDAD a where a.ent = cttio.CODIGOINSFINANCIERA) nom_recep,
			       TO_CHAR(cttio.TRANFECHA, 'YYYY/MM/DD') fecha_trX,
			       decode(cttio.in_out, 'E', 'cc', CODIGOTIPOCUENTA) cta_ordenate,
			       decode(cttio.in_out, 'I', 'cc', CODIGOTIPOCUENTA) cta_receptora,
			       cttio.tranvalor monto_trx,
			       
			       cttio.TRANOBSERVACIONES,
			       
			       mpctt2.fecha_sistema,
			       TO_CHAR(mpctt2.FECHA_CONCILIACION, 'YYYY/MM/DD') FECHA_CONCILIACION,
			       TO_CHAR(mpctt2.FECHA_CONTABLE, 'YYYY/MM/DD') FECHA_CONTABLE
			from COOPCREA.CAPTA_TRAMAS_TRANSFER_IN_OUT cttio 
			join MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSF mpctt2 on CTTIO.codigo_movimiento = MPCTT2.codigo_movimiento
			     and mpctt2.fecha_dep = trunc(cttio.TRANFECHA) AND trunc(mpctt2.FECHA_CONTABLE) = fechaingreso 
			join coopcrea.CAPTA_TRANSACCIONES_TN ctt ON CTTIO.codigo_movimiento = CTT.codigo_movimiento
			     and trunc(cttio.TRANFECHA) = trunc(ctt.MOVI_FECHA_TRANSA) and ctt.codigo_empresa = 1     
			where cttio.tipo_transferencia = 'TransferenciaPD'
			--and cttio.in_out = 'I'
			order by in_out, cttio.CODIGOINSFINANCIERA, cttio.fecha_sistema;  
    
     
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener datos de compensacion de BANRED: ' || sqlerrm;    
  END P_COMPENSACION_BR;
 
 --===========================================================================
 --===========================================================================  
   
END PK_MDT_CONCILIACIONES;