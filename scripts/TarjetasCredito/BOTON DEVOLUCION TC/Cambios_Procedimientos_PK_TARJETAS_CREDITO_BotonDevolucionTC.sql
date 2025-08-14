----------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 09-ENERO-2023
-- Descripcion: BOTON DEVOLUTIVA TARJETAS DE CREDITO Y TIPO DE PAGO 
----------------------------------------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
                                    ACTUALIZACION BODY: PK_TARJETAS_CREDITO.P_BUSCA_SOLICTUD_TC
*--------------------------------------------------------------------------------------------------------------------------*/
PROCEDURE P_BUSCA_SOLICTUD_TC ( Pn_Codigo_Empresa    in number,
                                  Pd_fecIni            in date,
                                  Pd_fecFin            in date,
                                  Pn_codigo_socio      in number,
                                  Pn_Numero_Solicitud  in number,
                                  Pv_Estado_cred       in varchar2,
                                  Pv_tipo_consulta     in varchar2, --F=fechas, C=Codigo_socio, E=Estado, N=Numero Solcitud
                                  pn_codigo_usuario    in number,
                                  pn_codigo_sucursal   in number,
                                  pn_codigo_canal      in number,
                                  C_LISTA_SOL_TC       out ref_cursor)
  IS
    lv_codigo_rol          varchar2(40):=null;
  BEGIN
    select codigo_rol
    into lv_codigo_rol
    from sifv_usuarios_roles
    where codigo_usuario = pn_codigo_usuario
    and codigo_sucursal = pn_codigo_sucursal;
   
    IF Pv_tipo_consulta='F' then --rango de fechas  
      OPEN C_LISTA_SOL_TC FOR
        select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTIÓN'
                    else ''
                    end
                    ) seguimiento_tc
        from tc_solicitud_tc a
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = a.codigo_canal
        where trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
        and codigo_empresa=Pn_Codigo_Empresa;
    end if; 
       
    IF Pv_tipo_consulta='C' then --codigo_socio
      OPEN C_LISTA_SOL_TC FOR
        select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTIÓN'
                    else ''
                    end
                    ) seguimiento_tc
        from tc_solicitud_tc a
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = a.codigo_canal
        where codigo_socio = pn_codigo_socio
        and codigo_empresa=Pn_Codigo_Empresa;
    end if; 

    IF Pv_tipo_consulta='N' then  --numero_solicitud
      OPEN C_LISTA_SOL_TC FOR
        select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTIÓN'
                    else ''
                    end
                    ) seguimiento_tc
        from tc_solicitud_tc a
        INNER JOIN conf_canal cc ON
        cc.codigo_canal = a.codigo_canal
        where numero_solicitud=pn_numero_solicitud
        and codigo_empresa=Pn_Codigo_Empresa;
    end if; 

    IF Pv_tipo_consulta='E' then  --Estados de la TC
     IF  pv_estado_cred = 'ALL' THEN
     	IF lv_codigo_rol in('JEF_AGEN') THEN --JEFE DE AGENCIA
     		OPEN C_LISTA_SOL_TC FOR
            select a.numero_solicitud,codigo_socio,
                   (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                   decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                   a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                   (select segmentacion from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio = a.codigo_socio) segmentacion,
                    (
                        case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                        then 'EN GESTIÓN'
                        else ''
                        end
                    ) seguimiento_tc
            from tc_solicitud_tc a
            INNER JOIN conf_canal cc ON
            cc.codigo_canal = a.codigo_canal
            where estado_cred IN ('P','D','R','N','A','E')
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and codigo_sucursal = pn_codigo_sucursal
            and a.codigo_canal = pn_codigo_canal--4--Solo ventanilla
            and codigo_empresa=Pn_Codigo_Empresa;
     	ELSE 
     		OPEN C_LISTA_SOL_TC FOR
	        select a.numero_solicitud,codigo_socio,
	               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
	               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
	               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
	               (select segmentacion from tc_calificacion_equifax
	                where numero_solicitud = a.numero_solicitud
	                and codigo_socio = a.codigo_socio) segmentacion,
	                (
	                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
	                    then 'EN GESTIÓN'
	                    else ''
	                    end
	                    ) seguimiento_tc
	        from tc_solicitud_tc a
	        INNER JOIN conf_canal cc ON
	        cc.codigo_canal = a.codigo_canal
	        where estado_cred IN ('P','D','R','N','A','E') 
	        and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
	        and a.codigo_canal = pn_codigo_canal
	        and codigo_empresa=Pn_Codigo_Empresa;
     	END IF;
     ELSE
     	  IF lv_codigo_rol in('JEF_AGEN') THEN --JEFE DE AGENCIA
     		OPEN C_LISTA_SOL_TC FOR
            select a.numero_solicitud,codigo_socio,
                   (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
                   decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
                   a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
                   (select segmentacion from tc_calificacion_equifax
                    where numero_solicitud = a.numero_solicitud
                    and codigo_socio = a.codigo_socio) segmentacion,
                    (
                        case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                        then 'EN GESTIÓN'
                        else ''
                        end
                    ) seguimiento_tc
            from tc_solicitud_tc a
            INNER JOIN conf_canal cc ON
            cc.codigo_canal = a.codigo_canal
            where estado_cred = pv_estado_cred
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and codigo_sucursal = pn_codigo_sucursal
            and a.codigo_canal = pn_codigo_canal--4--Solo ventanilla
            and codigo_empresa=Pn_Codigo_Empresa;
     	ELSE 
     		OPEN C_LISTA_SOL_TC FOR
	        select a.numero_solicitud,codigo_socio,
	               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
	               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
	               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal, cc.descripcion_canal canal,
	               (select segmentacion from tc_calificacion_equifax
	                where numero_solicitud = a.numero_solicitud
	                and codigo_socio = a.codigo_socio) segmentacion,
	                (
	                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
	                    then 'EN GESTIÓN'
	                    else ''
	                    end
	                    ) seguimiento_tc
	        from tc_solicitud_tc a
	        INNER JOIN conf_canal cc ON
	        cc.codigo_canal = a.codigo_canal
	        where estado_cred = pv_estado_cred 
	        and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
	        and a.codigo_canal = pn_codigo_canal
	        and codigo_empresa=Pn_Codigo_Empresa;
     	END IF;
     END IF;
    END IF; --Fin Busqueda por Estado

    --sirve solo para la entrega de la tarjeta
    IF Pv_tipo_consulta='ETC' then  --entrega de la TC
      OPEN C_LISTA_SOL_TC FOR
        select a.numero_solicitud,codigo_socio,
               (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               decode(a.estado_cred,'P','Pendiente','T','Aprobacion Tecnica','R','Revision','N','Negada','A','Aprobada','E','Entregada','D','Devolucion') estado,
               a.cupo_solicitado,a.cupo_aprobado,fecha_solicitud, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               (select segmentacion from tc_calificacion_equifax
                where numero_solicitud = a.numero_solicitud
                and codigo_socio = a.codigo_socio) segmentacion,
                (
                    case when (select count(orden_comentario) from tc_comentarios_gestion_tc where numero_solicitud = a.numero_solicitud and rownum < 2) > 0
                    then 'EN GESTIÓN'
                    else ''
                    end
                    ) seguimiento_tc
        from tc_solicitud_tc a
        where estado_cred='A'
        and codigo_empresa=Pn_Codigo_Empresa;
    end if; 

  END P_BUSCA_SOLICTUD_TC;

/*--------------------------------------------------------------------------------------------------------------------------
                    ACTUALIZACION BODY: PK_TARJETAS_CREDITO.P_LISTA_BUSQ_SOLICITUD_TC: Pv_tipo_consulta='A'
*--------------------------------------------------------------------------------------------------------------------------*/
--En el IF Pv_tipo_consulta='A' then --analista, se agrega el siguiente select al cursor (C_LISTA_SOL_TC)
/*
select 
    *
from (
    --Solicitudes en Revision
    select *
    from (
        select a.numero_solicitud,a.estado_cred,a.cupo_solicitado,trunc(sysdate) - trunc(fecha_solicitud) dias_tramite, 
               a.codigo_sucursal, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               fecha_solicitud,
               
                (select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred = 'R'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud)
                and rownum = 1) fecha_revision,
               
               a.bin,(select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
               codigo_socio, (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               a.codigo_usuario_ejecutivo,(select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=a.codigo_usuario_ejecutivo) nombre_ejecutivo,
               a.observacion,
               (select count (estado_cred) from tc_estados_solicitud_tc where estado_cred = 'D' and numero_solicitud = a.numero_solicitud) devueltos,
               a.env_bandeja_analista
        from tc_solicitud_tc a
        where a.estado_cred= 'R'
        and cupo_solicitado between 500 and 10000
        and codigo_empresa=Pn_Codigo_Empresa
        ) x
    where x.devueltos = 0
    union all 
     --Solicitudes en Revision pero que ya tuvieron al menos una devolucion
    select *
    from (
        select a.numero_solicitud,a.estado_cred,a.cupo_solicitado,trunc(sysdate) - trunc(fecha_solicitud) dias_tramite, 
               a.codigo_sucursal, (select descripcion from sifv_sucursales where codigo_sucursal=a.codigo_sucursal) descripcion_sucursal,
               fecha_solicitud,
               
                (select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud
                and estado_cred = 'R'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud = a.numero_solicitud)
                and rownum = 1) fecha_revision,
               
               a.bin,(select modelo_tarjeta from tc_calificacion_equifax where codigo_socio=a.codigo_socio and numero_solicitud=a.numero_solicitud) marca,
               codigo_socio, (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL from socios where codigo_socio=a.codigo_socio ) NOMBRES,
               a.codigo_usuario_ejecutivo,(select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=a.codigo_usuario_ejecutivo) nombre_ejecutivo,
               a.observacion,
               (select count (estado_cred) from tc_estados_solicitud_tc where estado_cred = 'D' and numero_solicitud = a.numero_solicitud) devueltos,
               a.env_bandeja_analista
        from tc_solicitud_tc a
        where a.estado_cred= 'R'
        and a.env_bandeja_analista = 1
        and cupo_solicitado between 500 and 10000
        and codigo_empresa=Pn_Codigo_Empresa
        ) x
    --where x.devueltos > 0
    ) z
order by z.fecha_solicitud;
*/


/*--------------------------------------------------------------------------------------------------------------------------
                                    ACTUALIZACION DE PROCEDIMIENTOS DEL PK_SERVICIOS_WEB2
*--------------------------------------------------------------------------------------------------------------------------*/
--Se agrega parametro: Pn_codigo_usuario   IN NUMBER DEFAULT 3, al procedimiento P_MANT_HISTORICO_TIPO_PAGOTC_SOCIO, aplica a la Declaracion y Body.

--En el insert del P_MANT_HISTORICO_TIPO_PAGOTC_SOCIO.
            --Ingresa un nuevo historico
        INSERT
        INTO coopcrea.tc_historico_tipo_pago_socio (
            id_historico,
            codigo_socio,
            fdesde,
            tipo_pago,
            codigo_terminal,
            codigo_canal,
            modifica_tipo_pago,
            fhasta,
            CODIGO_USUARIO
        ) VALUES ( 
            (select nvl(max(id_historico),0) + 1 from coopcrea.tc_historico_tipo_pago_socio),
            pn_codigo_socio,
            systimestamp,
            pv_tipo_pago,
            pv_terminal,
            pn_codigo_canal,
            pn_modifica_tipo_pago,
            to_date('31/12/2999','dd/mm/yyyy'),
            Pn_codigo_usuario
        );   

/*--------------------------------------------------------------------------------------------------------------------------
                        ACTUALIZACION PK_TARJETA_CREDITO.P_DATOS_SOCIO_SOLI, CURSOR C_DIRECCION_ENTREGA
*--------------------------------------------------------------------------------------------------------------------------*/
----OLD
      OPEN C_DIRECCION_ENTREGA FOR--Mod. 24/08/2022 W.A. Solo se van hacer las entregas en agencia.  
        SELECT 'AGENCIA' lugar_entrega, 'Domicilio Agencia' direccion FROM dual;  
        /*SELECT 'TRABAJO' LUGAR_ENTREGA, direccion FROM socios_trabajo_principal t
        WHERE CODIGO_SOCIO=Pn_Codigo_socio
        AND FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) FROM socios_trabajo_principal where codigo_socio=t.codigo_socio)
        AND CODIGO_EMPRESA=Pn_codigoEmpresa
        union all
        SELECT 'DOMICILIO' lugar_entrega, mcli_calle_prin||' '||mcli_numerocasa||' '||mcli_calle_secu direccion FROM SOCIOS_DIRECCIONES D
        WHERE CODIGO_SOCIO=Pn_Codigo_socio
        AND FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) FROM SOCIOS_DIRECCIONES where codigo_socio=d.codigo_socio)
        AND CODIGO_EMPRESA=Pn_codigoEmpresa
        union all
        SELECT 'AGENCIA' lugar_entrega, 'Domicilio Agencia' FROM dual;*/

--NEW
      OPEN C_DIRECCION_ENTREGA FOR--Mod. 18/01/2022 A.C. Se agrega Domicilio y Agencia.   
        SELECT 'TRABAJO' LUGAR_ENTREGA, direccion FROM socios_trabajo_principal t
        WHERE CODIGO_SOCIO=Pn_Codigo_socio
        AND FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) FROM socios_trabajo_principal where codigo_socio=t.codigo_socio)
        AND CODIGO_EMPRESA=Pn_codigoEmpresa
        union all
        SELECT 'DOMICILIO' lugar_entrega, mcli_calle_prin||' '||mcli_numerocasa||' '||mcli_calle_secu direccion FROM SOCIOS_DIRECCIONES D
        WHERE CODIGO_SOCIO=Pn_Codigo_socio
        AND FECHA_INGRESO IN (SELECT MAX(FECHA_INGRESO) FROM SOCIOS_DIRECCIONES where codigo_socio=d.codigo_socio)
        AND CODIGO_EMPRESA=Pn_codigoEmpresa
        union all
        SELECT 'AGENCIA' lugar_entrega, 'Domicilio Agencia' FROM dual;


/*--------------------------------------------------------------------------------------------------------------------------
                        ACTUALIZACION PK_TARJETA_CREDITO.P_RECUPERA_SOLICITUD, CURSOR C_DATOS_SOCIO
*--------------------------------------------------------------------------------------------------------------------------*/
---Se agrega el codigo de usuario del ejecutivo
---Despues de: where codigo_socio=TC.CODIGO_SOCIO) mcli_numero_id,
tc.codigo_usuario_ejecutivo,