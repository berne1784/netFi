create or replace PACKAGE BODY                                                       PK_MDT_PAGO_AGIL AS

  PROCEDURE P_OBTENER_SERVICIOS_EMPRESA(
        pv_grupo            IN VARCHAR2,
        pv_servicio_empresa IN VARCHAR2,        
        pv_tipo_pago        IN VARCHAR2,
        pv_codige_ref2      IN VARCHAR2,
        c_datos             OUT ref_cursor,
        pv_error            OUT VARCHAR2) IS
    BEGIN
        if pv_tipo_pago='a' then
            OPEN c_datos
            FOR select pa.codigo_servicio_pago_agil as codigo_servicio, pa.descripcion_servicio as descripcion_servicio, 
                csp.titulo_referencia as titulo_referencia, csp.placeholder_referencia as placeholder_referencia
                from mdt_pagoservicios.mdt_servicios_pago_agil pa 
                inner join mdt_pagoservicios.categorias_servicios_pagos csp
                on pa.id_grupo_categoria = csp.codigo_servicio
                where pa.id_servicio_empresa = pv_servicio_empresa 
                and pa.id_grupo_categoria = pv_grupo
                and pa.estado=1;
                
        elsif pv_tipo_pago='f' then
            OPEN c_datos
            FOR select id_producto as codigo_servicio, nombre_producto as descripcion_servicio, '' as titulo_referencia, '' as placeholder_referencia
                from coopcrea.serv_productos 
                where codigo_servicio2=pv_codige_ref2
                and estado_producto='A'
                order by nombre_producto;
        end if;
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios Empresa Pago Agil. ' || sqlerrm;
    END P_OBTENER_SERVICIOS_EMPRESA;
    
  --===========================================================================
  --===========================================================================  
  
    PROCEDURE P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO (
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR 
        SELECT  case when lp.id_grupo = 3 then lp.nombre||'-'||sc.descripcion
        else lp.nombre
        end as nombre, 
        lp.tipo_pago, lp.codigo_ref1, lp.codigo_ref2, 
        lp.nombre_referencia, lp.id_entidad, lp.id as id,  
        lp.id||':'||lp.tipo_pago as idServicioEmpresa
        FROM mdt_pagoservicios.lista_servicios_pagos lp 
        INNER JOIN coopcrea.sifv_ciudades sc 
        ON lp.id_ciudad = sc.codigo_ciudad
        INNER JOIN mdt_pagoservicios.categorias_servicios_pagos csp
        ON csp.codigo_servicio=lp.id_grupo
        AND lp.id_pais = sc.codigo_pais
        AND lp.id_provincia = sc.codigo_provincia
        WHERE csp.codigo_servicio= pv_grupo AND lp.estado = 1
        ORDER BY sc.descripcion, lp.nombre ASC;       
        

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios Pagos. ' || sqlerrm;        
    END P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO;

  --===========================================================================
  --Descripcion: Obtiene codigo transaccion y concepto por web, por codigo de entidad.
 --===========================================================================
 PROCEDURE P_PA_INFO_CONTA_WEB(pn_codigo_ip  in number,    
                                C_DATOS       out ref_cursor,
                                pv_error      out  varchar2)
  IS
  BEGIN
      OPEN C_DATOS FOR
          SELECT msc.CODIGO_PRODUCTO, msc.CODIGO_TRANSACCION, msc.CODIGO_CONCEPTO, 
         msc.COD_CONFIGURACION, mconf.DESCRIPCION 
         FROM MDT_PAGOSERVICIOS.MDT_SRP_PARTE_CONTABLE msc,
         MDT_PAGOSERVICIOS.MDT_SRP_CONFIGURACIONES mconf
			WHERE msc.COD_CONFIGURACION = mconf.COD_CONFIGURACION 
			AND msc.COD_CONFIGURACION IN (17,22,6,8)
			AND mconf.ID_CANAL = 4
			AND msc.ID_ENTIDAD = pn_codigo_ip;
        
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener las credenciales.' || sqlerrm;
  END P_PA_INFO_CONTA_WEB;
 
  --=============================================================================
 -- Descripcion: Obtiene datos importantes para hacer la impresion del comprobante paga ingresos de efectivo, pago agil
 --=============================================================================
 
  PROCEDURE P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO(pv_secuencia_pago    in varchar2,
                                       C_CABECERA           out ref_cursor,
                                       C_DETALLE            out ref_cursor,
                                       pv_error             out  varchar2)
  IS
  ln_tipo_pago     varchar2(1):='';
  BEGIN

        select tr.tipo_pago into ln_tipo_pago 
        from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION tr where tr.secuencia_pago=pv_secuencia_pago;        
      if (ln_tipo_pago='E') then  
        OPEN C_CABECERA FOR   
        
        select (select suc.descripcion from coopcrea.sifv_sucursales suc where suc.codigo_sucursal = ot.codigo_sucursal ) as nombre_sucursal,
        ot.codigo_movimiento_ot as nro_transaccion,
        rp.referencia as referencia,
        tr.nombre_propietario as nombre_propietario,
        tr.id_propietario as identificacion,
        tr.fecha_registro as fecha_pago,
        case when tr.tipo_pago='E' then 'EFECTIVO' ELSE 'DEBITO A LA CUENTA' END as forma_pago,
        tr.total_rubros as valor_cancelar,
        tr.comision as comision,
        tr.total_pagar as total_pagar,
        tr.total_rubros,        
        rp.solicitud_id as tipo_servicio,
        us.usu_apellidos ||' '||us.usu_nombres as nombre_usuario,
        tr.codigo_socio, tr.es_socio, tr.telefono, tr.e_mail,
        da.cedula_realiza_transa,da.nombre_realiza_transa,
        tr.id_contribuyente, tr.nombre_contribuyente, rp.descripcion, tr.secuencia_pago, '' as cuenta_debito
        from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION tr
        inner join COOPCREA.CAPTA_TRANSACCIONES_OT ot
        on tr.codigo_movimiento_ot = ot.codigo_movimiento_ot
        inner join COOPCREA.CAPTA_TRANSA_DATOS_ADIC_OT da
        on ot.codigo_movimiento_ot=da.codigo_movimiento_ot
        inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
        on tr.secuencia_pago=rp.secuencia_pago
        inner join COOPCREA.sifv_usuarios_sistema us
        on us.codigo_usuario = tr.codigo_usuario
        where tr.secuencia_pago=pv_secuencia_pago;
      else
      OPEN C_CABECERA FOR   
       select (select suc.descripcion from coopcrea.sifv_sucursales suc where suc.codigo_sucursal = tn.codigo_sucursal ) as nombre_sucursal,
        tn.codigo_movimiento as nro_transaccion,
        rp.referencia as referencia,
        tr.nombre_propietario as nombre_propietario,
        tr.id_propietario as identificacion,
        tr.fecha_registro as fecha_pago,
        case when tr.tipo_pago='E' then 'EFECTIVO' ELSE 'DEBITO A LA CUENTA' END as forma_pago,
        tr.total_rubros as valor_cancelar,
        tr.comision as comision,
        tr.total_pagar as total_pagar,
        tr.total_pagar,        
        rp.solicitud_id as tipo_servicio,
        us.usu_apellidos ||' '||us.usu_nombres as nombre_usuario,
        tr.codigo_socio, tr.es_socio, tr.telefono, tr.e_mail,
        da.cedula_realiza_transa,da.nombre_realiza_transa,
        tr.id_contribuyente, tr.nombre_contribuyente, rp.descripcion, tr.secuencia_pago, tr.cuenta_debito as cuenta_debito
        from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION tr
        inner join COOPCREA.CAPTA_TRANSACCIONES_TN tn
        on tr.codigo_movimiento = tn.codigo_movimiento
        inner join COOPCREA.CAPTA_TRANSA_DATOS_ADIC da
        on tn.codigo_movimiento=da.codigo_movimiento
        inner join MDT_PAGOSERVICIOS.mdt_rubro_pagado rp
        on tr.secuencia_pago=rp.secuencia_pago
        inner join COOPCREA.sifv_usuarios_sistema us
        on us.codigo_usuario = tr.codigo_usuario
        where tr.secuencia_pago=pv_secuencia_pago;
        end if;
        
      OPEN C_DETALLE FOR
        select rp.*
        from MDT_PAGOSERVICIOS.MDT_RUBRO_PAGADO rp
        where rp.secuencia_pago=pv_secuencia_pago
        order by rp.num_registro; 
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener los datos de la impresion: ' || sqlerrm;
  END P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO;
  
  PROCEDURE P_USUARIO_ROL_CAJERO(   pv_codigo_sucursal in varchar2,
                                    C_USUARIO           out ref_cursor,
                                    pv_error             out  varchar2)
  IS
  BEGIN
    OPEN C_USUARIO FOR
    select us.codigo_usuario, (select suc.descripcion 
                            from coopcrea.sifv_sucursales suc 
                            where suc.codigo_sucursal=ur.codigo_sucursal
                            ) ||':'|| us.usu_apellidos||' '||us.usu_nombres as nombre_usuario 
                            from COOPCREA.CA_USUARIOS_SISTEMA us 
    inner join COOPCREA.CA_USUARIOS_ROLES ur
    on us.codigo_usuario=ur.codigo_usuario
    where us.estado='A' and ur.codigo_rol in ('CAJ_FIN','PRG') and us.codigo_sucursal=pv_codigo_sucursal and codigo_cargo='20'  
    order by ur.codigo_sucursal;
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener los datos de usuarios: ' || sqlerrm;
  END P_USUARIO_ROL_CAJERO;
  
  PROCEDURE P_OBTIENE_PAGOS(pv_usuario      in varchar2,
                            pv_referencia   in varchar2,
                            C_DATOS         out ref_cursor,
                            pv_error        out varchar2)
    IS
    BEGIN
        OPEN C_DATOS FOR
            select to_char(tr.fecha_registro,'dd-MM-yyyy HH24:mi:ss') as fecha_registro,
            tr.nombre_propietario, rp.referencia, 
            case when rp.descripcion is null 
                then
                    (select srub.descripcion from mdt_pagoservicios.mdt_srp_rubros srub where srub.codigo_concepto=rp.codigorubro)
                else rp.descripcion 
            end as descripcion_servicio,
            tr.total_pagar as total_rubros,--case when tr.id_entidad = 105 then tr.comision else tr.total_rubros end as total_rubros, 
            tr.id_entidad, tr.secuencia_pago, tr.id_propietario
            from mdt_pagoservicios.mdt_transa_recaudacion tr
            inner join mdt_pagoservicios.mdt_rubro_pagado rp
            on tr.secuencia_pago=rp.secuencia_pago
            inner join coopcrea.capta_transacciones_ot ot
            on ot.codigo_movimiento_ot=tr.codigo_movimiento_ot
            where tr.codigo_usuario=pv_usuario
            and rp.referencia = pv_referencia
            and tr.estado != 'R'
            and ot.codigo_ot_transaccion = 2 and ot.codigo_concepto_ot=50
            and trunc(tr.fecha_registro) >= trunc(sysdate-1)
            order by tr.secuencia_pago desc;
    
    EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al obtener los datos de pagos: ' || sqlerrm;
    END P_OBTIENE_PAGOS;
    
    
    
 --=============================================================================
 -- Descripcion: Obtiene datos importantes para hacer la impresion del comprobante
 --=============================================================================
 
  PROCEDURE P_CONSULTA_PAGOS_IMPRESION_PAGO_AGIL(   pn_codigo_empresa       in number,
                                                    pn_secuencia_pago       in number,
                                                    c_datos                 out ref_cursor,
                                                    c_datos_empresa         out ref_cursor,
                                                    pv_error                out  varchar2)
  IS
  BEGIN

      OPEN c_datos FOR
       select rp.solicitud_id, rp.referencia, tr.nombre_propietario, tr.tipo_pago,
        (select ct.cuen_numero_cuenta from coopcrea.capta_transacciones_tn ct where ct.codigo_movimiento=tr.codigo_movimiento) as numero_cuenta,
        regexp_substr(rp.descripcion,':',2) as tipo_deuda,  tr.comision, tr.total_pagar,
        tr.fecha_registro, tr.id_entidad as entidad_pago
        from mdt_pagoservicios.mdt_transa_recaudacion tr
        inner join mdt_pagoservicios.mdt_rubro_pagado rp
        on tr.secuencia_pago=rp.secuencia_pago
        where rp.secuencia_pago = pn_secuencia_pago;
   
      
      OPEN c_datos_empresa for
          select * from coopcrea.sifv_empresas WHERE codigo_empresa = pn_codigo_empresa;
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener los datos de la impresi&oacute;n' || sqlerrm;
  END P_CONSULTA_PAGOS_IMPRESION_PAGO_AGIL;
  
--===========================================================================
 --Descripcion: Obtiene datos para la impresion de comprobantes
--=========================================================================== 
   
    PROCEDURE P_DATOS_IMPRESION(pn_codigo_empresa       in number,
                                pn_secuencia_pago       in number,
                                c_datos                 out ref_cursor,
                                c_datos_empresa         out ref_cursor)
    IS
    BEGIN
        OPEN c_datos FOR
            
            select rp.solicitud_id, rp.referencia, tr.nombre_propietario, tr.tipo_pago,
            (select ct.cuen_numero_cuenta from coopcrea.capta_transacciones_tn ct where ct.codigo_movimiento=tr.codigo_movimiento) as numero_cuenta,
            regexp_substr(rp.descripcion,':',2) as descripcion,  tr.comision, tr.total_pagar,
            tr.fecha_registro, tr.id_entidad as entidad_pago
            from mdt_pagoservicios.mdt_transa_recaudacion tr
            inner join mdt_pagoservicios.mdt_rubro_pagado rp
            on tr.secuencia_pago=rp.secuencia_pago
            where rp.secuencia_pago = pn_secuencia_pago;
          
        OPEN c_datos_empresa for
          select * from coopcrea.sifv_empresas WHERE codigo_empresa = pn_codigo_empresa;  
          
    END P_DATOS_IMPRESION;
    
    PROCEDURE P_OBTIENE_PAGOS_FECHA(pv_socio      in varchar2,
                                    pv_fecha_ini  in varchar2,
                                    pv_fecha_fin  in varchar2,
                                    C_DATOS         out ref_cursor,
                                    pv_error        out varchar2)
    IS
    BEGIN
        OPEN C_DATOS FOR
            /*select to_char(tr.fecha_registro,'dd-MM-yyyy HH24:mi:ss') as fecha_registro,
            tr.nombre_propietario, rp.referencia, 
            case when rp.descripcion is null 
                then
                    (select srub.descripcion from mdt_pagoservicios.mdt_srp_rubros srub where srub.codigo_concepto=rp.codigorubro)
                else rp.descripcion 
            end as descripcion_servicio,
            case when tr.id_entidad = 105 then tr.comision else tr.total_rubros end as total_rubros, 
            tr.id_entidad, tr.secuencia_pago, tr.id_propietario
            from mdt_pagoservicios.mdt_transa_recaudacion tr
            inner join mdt_pagoservicios.mdt_rubro_pagado rp
            on tr.secuencia_pago=rp.secuencia_pago
            where tr.codigo_usuario=pv_usuario
            and rp.referencia = pv_referencia
            order by tr.secuencia_pago desc;*/
            
            select to_char(tr.fecha_registro,'dd-MM-yyyy HH24:mi:ss') as fecha_registro,
            tr.nombre_propietario, rp.referencia, 
            case when rp.descripcion is null 
                then
                    (select srub.descripcion from mdt_pagoservicios.mdt_srp_rubros srub where srub.codigo_concepto=rp.codigorubro)
                else rp.descripcion 
            end as descripcion_servicio,
            case when tr.id_entidad = 105 then tr.comision else tr.total_rubros end as total_rubros, 
            tr.id_entidad, tr.secuencia_pago, tr.id_propietario
            from mdt_pagoservicios.mdt_transa_recaudacion tr
            inner join mdt_pagoservicios.mdt_rubro_pagado rp
            on tr.secuencia_pago=rp.secuencia_pago
            where tr.codigo_socio=pv_socio
            and trunc(tr.fecha_registro) >= to_date(pv_fecha_ini,'dd-MM-yyyy') and trunc(tr.fecha_registro) <= to_date(pv_fecha_fin,'dd-MM-yyyy')
            order by tr.secuencia_pago desc;
    
    EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al obtener los datos de pagos: ' || sqlerrm;
    END P_OBTIENE_PAGOS_FECHA;
   
   PROCEDURE P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO_APP (
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR 
        SELECT  
            case when lp.id_grupo = 3 then lp.nombre||'-'||sc.descripcion else lp.nombre end as nombre, 
            lp.tipo_pago, 
            sc.descripcion, 
            lp.codigo_ref1, 
            lp.codigo_ref2, 
            lp.nombre_referencia, 
            lp.id_entidad,
            lp.id,
            case when lp.tipo_pago='a' then 
                    (select distinct(ag.codigo_servicio_pago_agil) from MDT_PAGOSERVICIOS.mdt_servicios_pago_agil ag where ag.id_servicio_empresa=lp.id) 
                else 0 end  as pago_agil
            FROM mdt_pagoservicios.lista_servicios_pagos lp 
            INNER JOIN coopcrea.sifv_ciudades sc ON lp.id_ciudad = sc.codigo_ciudad
            AND lp.id_pais = sc.codigo_pais
            AND lp.id_provincia = sc.codigo_provincia
            WHERE lp.id_grupo = pv_grupo AND lp.estado = 1
            ORDER BY sc.descripcion, lp.nombre ASC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios Pagos para APP Crea Movil. ' || sqlerrm;        
    END P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO_APP;
    
    
     --===========================================================================
  --===========================================================================  
  
    PROCEDURE P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO_MEJORADO (
        pv_grupo     IN VARCHAR2,
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR 
        SELECT  case when lp.id_grupo = 3 then lp.nombre||'-'||sc.descripcion
        else lp.nombre
        end as nombre, 
        lp.tipo_pago, sc.descripcion, lp.codigo_ref1, lp.codigo_ref2, 
        lp.nombre_referencia, lp.id_entidad, lp.id as id,  lp.codigo_ref1,
        lp.id||':'||lp.tipo_pago as idServicioEmpresa
        FROM mdt_pagoservicios.lista_servicios_pagos lp 
        INNER JOIN coopcrea.sifv_ciudades sc 
        ON lp.id_ciudad = sc.codigo_ciudad
        INNER JOIN mdt_pagoservicios.categorias_servicios_pagos csp
        ON csp.codigo_servicio=lp.id_grupo
        AND lp.id_pais = sc.codigo_pais
        AND lp.id_provincia = sc.codigo_provincia
        WHERE csp.codigo_servicio= pv_grupo AND lp.estado = 1
        ORDER BY sc.descripcion, lp.nombre ASC;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios Pagos. ' || sqlerrm;        
    END P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO_MEJORADO;
    
    PROCEDURE P_OBTENER_SERVICIOS_EMPRESA_IDSERVICIO(    
    pv_servicio_empresa IN VARCHAR2,
    pv_codigo_servicio  IN VARCHAR2,  
    c_datos             OUT ref_cursor,
    pv_error            OUT VARCHAR2) IS
    BEGIN        
            OPEN c_datos FOR
            select pa.CODIGO_SERVICIO_PAGO_AGIL, pa.descripcion_servicio, csp.titulo_referencia, csp.placeholder_referencia
                from mdt_pagoservicios.mdt_servicios_pago_agil pa 
                inner join mdt_pagoservicios.categorias_servicios_pagos csp
                on pa.id_grupo_categoria = csp.codigo_servicio
                where pa.id_servicio_empresa = pv_servicio_empresa
                and csp.codigo_servicio = pv_codigo_servicio
                and pa.estado=0;
        
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios Empresa Pago Agil. ' || sqlerrm;
    END P_OBTENER_SERVICIOS_EMPRESA_IDSERVICIO;
   
 --===========================================================================
 -- Descripción: Listado de los servicios activados de pago agil
 --===========================================================================  
  
    PROCEDURE P_LISTADO_SERVICIOS_HABILITADOS (
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR 
	        SELECT * 
	        FROM
			MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL mspa 
			WHERE 
			ESTADO = 1
			AND PAGO_DIRECTO = 0;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios de Pago Agil. ' || sqlerrm;        
    END P_LISTADO_SERVICIOS_HABILITADOS;   
   
   
 --===========================================================================
 -- Descripción: Listado para el menu de recargas de Pago Agil
 --===========================================================================  
  
    PROCEDURE P_LISTADO_RECARGAS (
        c_datos      OUT ref_cursor,
        pv_error     OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR 
	      SELECT DISTINCT mspa.SERVICIO_NOMBRE, mct.ID_SERVICIO_PAGO_AGIL, mspa.CODIGO_SERVICIO_PAGO_AGIL, mct.tipo_servicio FROM
			MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA mct, 
			MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL mspa 
			WHERE mct.ID_SERVICIO_PAGO_AGIL = mspa.ID_SERVICIO;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios de Pago Agil. ' || sqlerrm;       
    END P_LISTADO_RECARGAS;     
   
   
 --===========================================================================
 -- Descripción: Listado de combos para el submenu de recargas de Pago Agil
 --===========================================================================  
  
    PROCEDURE P_LISTADO_RECARGAS_COMBOS ( pv_codigoEntidad		IN 	varchar2,
									        c_datos      OUT ref_cursor,
									        pv_error     OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR 
	      SELECT * FROM MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA mct
			WHERE ID_SERVICIO_PAGO_AGIL = pv_codigoEntidad;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener el listado de Servicios de Pago Agil. ' || sqlerrm;       
    END P_LISTADO_RECARGAS_COMBOS;
    
      --===========================================================================
    --Descripcion: Obtiene lista de busqueda para reimpresion de comprobantes
  --===========================================================================
   
    PROCEDURE P_TIPO_BUSQUEDA_ENTIDAD(pn_codigo_entidad       in number,
                                        pv_error                out varchar2,
                                        c_datos                 out ref_cursor)
    IS
    BEGIN
        OPEN c_datos FOR
            SELECT * FROM mdt_pagoservicios.mdt_productos_entidad where id_entidad=pn_codigo_entidad AND estado_producto = 'A'; 
        EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al obtener los productos de la entidad.' || sqlerrm;
          
    END P_TIPO_BUSQUEDA_ENTIDAD;
    

END PK_MDT_PAGO_AGIL;