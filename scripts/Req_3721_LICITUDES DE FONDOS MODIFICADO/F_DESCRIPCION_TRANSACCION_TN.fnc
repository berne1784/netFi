create or replace function F_DESCRIPCION_TRANSACCION_TN(pv_tipo_busqueda      in varchar2,
                                                        pn_codigo_producto    in number,
                                                        pn_codigo_transaccion in number,
                                                        pn_codigo_concepto    in number,
                                                        pn_codigo_movimiento  in number) 
return varchar2
is
  lv_descripcion      varchar2(200):=null;
begin
  if pv_tipo_busqueda = 'TRX' then
    select descripcion
    into lv_descripcion
    from CONF_CODIGO_CONCEPTOS_TRAN_TN
    where codigo_producto = pn_codigo_producto
    and codigo_transaccion = pn_codigo_transaccion
    and codigo_concepto = pn_codigo_concepto
    and rownum = 1;
  end if;
  
  if pv_tipo_busqueda = 'CODMOVI' then
    select ctn.descripcion 
    into lv_descripcion
    from capta_transacciones_tn tn
    inner join CONF_CODIGO_CONCEPTOS_TRAN_TN ctn on ctn.codigo_producto = tn.codigo_producto 
                                                 and ctn.codigo_transaccion = tn.codigo_transaccion
                                                 and ctn.codigo_concepto = tn.codigo_concepto
    where tn.codigo_movimiento = pn_codigo_movimiento
    and rownum = 1;
  end if;
  
  return(lv_descripcion);
end F_DESCRIPCION_TRANSACCION_TN;
/
