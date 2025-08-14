 
 --------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 20-DICIEMBRE-2023
-- Descripcion: Prodecimiento nuevo para el pago en efectivo y modificacion para la impresión de comprobantes
--------------------------------------------------------------------------------------


 --AGREGAR NUEVO PROCEDURE 
 
 --===============================================================
 --Descipción: Procedimiento para el pago con efectivo
  --===============================================================
  PROCEDURE P_GRABA_PAGOS_TARCRED_EFEC (Pn_codigo_empresa    in number,
                                  Pn_codigo_sucursal   in number,
                                  Pn_codigo_usuario    in number,
                                  Pv_Id_numero_tarjeta in varchar2,
                                  Pn_ValorPagoTar      in number,
                                  Pv_Error             out varchar2,
                                  pn_Sec_NumPago	   OUT number,
                                  pn_codigo_canal      IN number default 4,
    						  	  pv_motivo_pago       IN varchar2 DEFAULT 'OK'
)
  IS
    Ln_Sec_NumPago number:=0;
    Ln_NumeroTrx   number:=0;
    Lv_Error       varchar2(700):=null;
  BEGIN
    /*
     Pv_Error:='Proceso inactivo temporal por ejecucion de debitos automatico';
     return;
     */
    select seq_pagos_tarjeta_credito.nextval into Ln_Sec_NumPago from dual;
   
    pn_Sec_NumPago := Ln_Sec_NumPago;

    for c in (select a.codigo_socio, codigo_cliente, nombre_plastico, bin, 
    id_numero_tarjeta, cuen_numero_cuenta,mcli_numero_id,
                     case when sing_tipopersona = 1 
                     then b.mcli_apellido_pat||' '||b.mcli_apellido_mat||' '||mcli_nombres 
                     else mcli_razon_social end nombres,
                     b.codigo_sucursal sucursal_socio
              from tc_tarjetas_activas a,socios b
              where a.codigo_socio = b.codigo_socio
              and a.codigo_empresa = b.codigo_empresa
              and id_numero_tarjeta = Pv_Id_numero_tarjeta
              and a.codigo_empresa = Pn_codigo_empresa)
    loop
          begin
            insert into tc_pagos_tarjeta 
            (CODIGO_EMPRESA, 
            CODIGO_SUCURSAL, 
            CODIGO_USUARIO, 
            FECHA_SISTEMA, 
            CODIGO_SOCIO, 
            CODIGO_CLIENTE, 
            NOMBRE_PLASTICO, 
            BIN, 
            NUMERO_TARJETA,
            CUEN_NUMERO_CUENTA_DEBITA, 
            FECHA_PAGO,
			VALOR, 
			NUMERO_PAGO, 
			ORIGEN_TRANSACCION, 
			OBSERVACION, 
			CODIGO_CANAL)            
            values (Pn_codigo_empresa,
                                                 Pn_codigo_sucursal,
                                                 Pn_codigo_usuario,
                                                 sysdate,
                                                 c.codigo_socio ,
                                                 c.codigo_cliente,
                                                 c.nombre_plastico,
                                                 c.bin,
                                                 c.id_numero_tarjeta,
                                                 c.cuen_numero_cuenta,
                                                 sysdate,
                                                 Pn_ValorPagoTar,
                                                 Ln_Sec_NumPago,
                                                 'TITULAR',
                                                 'PAGO TARJETA EFECTIVO TITULAR'||' - '||pv_motivo_pago,
                                                pn_codigo_canal
                                               );
          exception when others then
             Pv_Error:='Error al guardar el pago de la Tarjeta en efectivo. '||sqlerrm;
             return;
          end;
    end loop;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar el Pago de Tarjeta con efectivo. '||sqlerrm;
    return;
  END P_GRABA_PAGOS_TARCRED_EFEC;
 
  --===============================================================
  --===============================================================
  
  
  
  
  
  
  
  
  
  
  --REMPLAZAR ESTE PROCEDURE POR EL ACTUAL
  
  
  
  
  
  
  
  --===============================================================
  --===============================================================
  PROCEDURE P_DATOS_PAGOS_TARJETAS (pv_tipo_busqueda      in varchar2,
                                    pn_codigo_socio       in number,
                                    pn_codigo_usuario     in number,
                                    pv_numero_tarjeta     in varchar2,
                                    pd_fecha_inicial      in date,
                                    pd_fecha_final        in date,
                                    c_datos               out ref_cursor,
                                    Pv_CodigoError        out varchar2)
  IS
  BEGIN
    --==Busqueda por fechas
    if pv_tipo_busqueda = 'FE' then
      OPEN c_datos FOR
        select pt.numero_pago,
               pt.codigo_socio,
               (f_nombre_socio(pt.codigo_socio)) nombre_socio,
               pt.cuen_numero_cuenta_debita,
               pt.numero_tarjeta, 
               pt.fecha_pago,
               pt.valor,
               pt.observacion,
               pt.codigo_usuario
        from tc_pagos_tarjeta pt
        where pt.codigo_socio = pn_codigo_socio
        and trunc(pt.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
        --and pt.codigo_usuario = pn_codigo_usuario
        order by pt.numero_pago;
    end if;
    
    --==Busqueda por codigo de socio
    if pv_tipo_busqueda = 'SO' then
      OPEN c_datos FOR
        select pt.numero_pago,
               pt.codigo_socio,
               (f_nombre_socio(pt.codigo_socio)) nombre_socio,
               pt.cuen_numero_cuenta_debita,
               pt.numero_tarjeta,  
               pt.fecha_pago,
               pt.valor,
               pt.observacion,
               pt.codigo_usuario
        from tc_pagos_tarjeta pt
        where pt.codigo_socio = pn_codigo_socio
        --and pt.codigo_usuario = pn_codigo_usuario
        order by pt.numero_pago;
    end if;
    
    --==Busqueda por numero de tarjeta
    if pv_tipo_busqueda = 'NT' then
      OPEN c_datos FOR
        select pt.numero_pago,
               pt.codigo_socio,
               (f_nombre_socio(pt.codigo_socio)) nombre_socio,
               pt.cuen_numero_cuenta_debita,
               pt.numero_tarjeta, 
               pt.fecha_pago,
               pt.valor,
               pt.observacion,
               pt.codigo_usuario
        from tc_pagos_tarjeta pt
        where pt.numero_tarjeta = pv_numero_tarjeta
        --and pt.codigo_usuario = pn_codigo_usuario
        order by pt.numero_pago;
    end if;  
    
    --==Busqueda por codigo del Pago
    if pv_tipo_busqueda = 'CP' then
      OPEN c_datos FOR
        select pt.numero_pago,
               pt.fecha_pago,
               pt.codigo_sucursal,
               (f_nombre_sucursal(pt.codigo_sucursal)) descripcion_sucursal,
               pt.codigo_usuario,
               (f_nombre_usuario(pt.codigo_usuario)) nombre_usuario,
              decode((select count(*) from COOPCREA.tc_pagos_tarjeta t, COOPCREA.CAPTA_TRANSACCIONES_OT ot WHERE 
				t.NUMERO_PAGO = ot.MOVI_NUMERO_COMPROB and ot.CODIGO_CONCEPTO_OT = 102 AND CODIGO_OT_TRANSACCION = 2
				AND t.NUMERO_PAGO = pn_codigo_socio), 0 ,'DEBITO DE LA CUENTA', 1, 'EFECTIVO') forma_pago,
               pt.cuen_numero_cuenta_debita,
               pt.numero_tarjeta,
               pt.codigo_socio,
               (f_nombre_socio(pt.codigo_socio)) nombre_socio,
               pt.observacion,
               'MASTERCARD ESTANDAR' tipo_tarjeta,
               pt.valor
        from tc_pagos_tarjeta pt,
             tc_tarjetas_activas ta
        where pt.numero_pago = pn_codigo_socio
        and pt.numero_tarjeta = ta.id_numero_tarjeta;
    end if;  

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Error '||sqlerrm;
  END P_DATOS_PAGOS_TARJETAS;