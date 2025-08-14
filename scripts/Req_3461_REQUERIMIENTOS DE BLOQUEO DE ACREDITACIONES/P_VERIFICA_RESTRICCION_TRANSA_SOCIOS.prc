create or replace procedure P_VERIFICA_RESTRICCION_TRANSA_SOCIOS(pn_cuen_numero_cuenta     in number,
                                                                 pn_codigo_producto        in number,
                                                                 pn_codigo_transaccion     in number,
                                                                 pn_codigo_concepto        in number,
                                                                 pv_bloqueo                out varchar2,
                                                                 pv_error                  out varchar2) 
is
   ln_movi_total_transa     number(16,2):=0;
   ln_existe                number:=0;
   ln_codigo_socio          number:=0;
   ln_existe_persona_ri     number:=0;
   lv_tipo_cupo             varchar2(5):=null;
   ln_monto                 number(16,2):=0;
begin
   begin
     select ccs.codigo_socio
     into ln_codigo_socio 
     from capta_cuentas_socios ccs
     where ccs.cuen_numero_cuenta = pn_cuen_numero_cuenta
     and ccs.codigo_producto = pn_codigo_producto
     and ccs.codigo_estado <> 2;
   exception when others then
     pv_error:= 'Exception BD RESTRICCION TRANSA.: Obtiene info. Socio ' || sqlerrm;
     return;
   end;
   
   select count(*)
   into ln_existe_persona_ri 
   from RI_SOCIOS_RESTRICCION_ACREDITACIONES ri
   where ri.codigo_persona = ln_codigo_socio
   and ri.estado = 'N';
   
   pv_bloqueo:='N';
   
   if ln_existe_persona_ri > 0 then
     select count(*)
     into ln_existe 
     from RI_CONF_TRANSA_RESTRICCION_SOCIOS rs
     where rs.codigo_producto = pn_codigo_producto
     and rs.codigo_transaccion = pn_codigo_transaccion
     and rs.codigo_concepto = pn_codigo_concepto
     and rs.estado = 'A';
    
    
     if ln_existe > 0 then
       select ri.tipo_cupo, ri.monto
       into lv_tipo_cupo, ln_monto
       from RI_SOCIOS_RESTRICCION_ACREDITACIONES ri
       where ri.codigo_persona = ln_codigo_socio;
       
       if lv_tipo_cupo = 'ME' then
         select nvl(round(sum(tn.movi_total_transa),2),0)
         into ln_movi_total_transa
         from capta_transacciones_tn tn
         inner join RI_CONF_TRANSA_RESTRICCION_SOCIOS rs on rs.codigo_producto = tn.codigo_producto 
                                                        and rs.codigo_transaccion = tn.codigo_transaccion
                                                        and rs.codigo_concepto = tn.codigo_concepto
         where trunc(tn.movi_fecha_transa) between TRUNC(SYSDATE, 'MM') and trunc(sysdate)
         and tn.cuen_numero_cuenta in (select cuen_numero_cuenta
                                       from capta_cuentas_socios ccs
                                       where ccs.codigo_socio = ln_codigo_socio
                                       and ccs.codigo_producto = 1
                                       and ccs.codigo_estado <> 2)
         and tn.codigo_movimiento not in(select codigo_movi_rev 
                                  from CAPTA_TRANSA_REVERSOS_TN)
         and tn.deb_cre = 'C'
         order by movi_fecha_transa;
         
         if ln_movi_total_transa > ln_monto then
           pv_bloqueo:= 'B';
           return;
         else
           pv_bloqueo:= 'N';
           return;
         end if;
       end if;
       
       ln_movi_total_transa:=0;
       if lv_tipo_cupo = 'AN' then
         select nvl(round(sum(tn.movi_total_transa),2),0)
         into ln_movi_total_transa
         from capta_transacciones_tn tn
         inner join RI_CONF_TRANSA_RESTRICCION_SOCIOS rs on rs.codigo_producto = tn.codigo_producto 
                                                        and rs.codigo_transaccion = tn.codigo_transaccion
                                                        and rs.codigo_concepto = tn.codigo_concepto
         where trunc(tn.movi_fecha_transa) between TRUNC(SYSDATE, 'YYYY') and trunc(sysdate)
         and tn.cuen_numero_cuenta in (select cuen_numero_cuenta
                                       from capta_cuentas_socios ccs
                                       where ccs.codigo_socio = ln_codigo_socio
                                       and ccs.codigo_producto = 1
                                       and ccs.codigo_estado <> 2)
         and tn.codigo_movimiento not in(select codigo_movi_rev 
                                  from CAPTA_TRANSA_REVERSOS_TN)
         and tn.deb_cre = 'C'
         order by movi_fecha_transa;
         
         if ln_movi_total_transa > ln_monto then
           pv_bloqueo:= 'B';
           return;
         else
           pv_bloqueo:= 'N';
           return;
         end if;
       end if;
     end if;
   end if;

EXCEPTION WHEN OTHERS THEN
  pv_error:= 'Exception BD: VERIFICA TRANSACCICONES RESTRICCIONES SOCIOS: ' || sqlerrm;
end P_VERIFICA_RESTRICCION_TRANSA_SOCIOS;
/
