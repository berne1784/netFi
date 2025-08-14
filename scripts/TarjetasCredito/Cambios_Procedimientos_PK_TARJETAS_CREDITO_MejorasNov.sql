/******************************************************************      
        ACTUALIZAR PK_TARJETAS_CREDITO.P_RECUPERA_SOLICITUD
*******************************************************************/
-----CURSOR: C_DATOS_SOCIO
      select tc.*, 
             decode(TC.Tipo_Pago,1,'Pago Mínimo',2,'Saldo a Pagar') tipo_pago_descripcion,
             decode(TC.Tipo_Cobro,'E','Pago en efectivo','D','Débito automático de la cuenta') tipo_cobro_descripcion,
             (select MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL 
              from socios 
              where codigo_socio=TC.CODIGO_SOCIO) NOMBRES, 
             (select mcli_numero_id
              from socios 
              where codigo_socio=TC.CODIGO_SOCIO) mcli_numero_id,
              (select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=TC.codigo_usuario_ejecutivo) nombre_usuario_ejecutivo,
              0 calificacion_CRT, 0 Num_cred_Otorgados, 0 Prom_Atrasos_crea, 0 Cuota_mayor_Mora,
              observacion,
              cc.descripcion_canal AS canal,  --PARA MOSTRAR EL NOMBRE DEL CANAL
              (select fecha_sistema from tc_estados_solicitud_tc
                where numero_solicitud = tc.numero_solicitud
                and estado_cred = 'E'
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                where numero_solicitud = tc.numero_solicitud)
                and rownum = 1) fecha_entrega,
                
                (select observaciones from tc_estados_solicitud_tc
                where codigo_socio = tc.codigo_socio
                and numero_solicitud = tc.numero_solicitud
                and estado_cred = tc.estado_cred
                and fecha_sistema = (select max(fecha_sistema) from tc_estados_solicitud_tc
                                     where codigo_socio = tc.codigo_socio
                                     and numero_solicitud = tc.numero_solicitud
                                     and estado_cred = tc.estado_cred)
                                     and rownum=1) observaciones_solicitud,
               (select codigo_sucursal 
                from sifv_sucursales 
                where trim(descripcion)=trim(TC.direccion) 
                and rownum=1) as codigo_suc_direcc,
               (select count(*)
                from tc_solicitud_masivo_tc
                where numero_solicitud = tc.numero_solicitud) as carga_masiva,
                ds.mcli_lat, ds.mcli_long, ds.mcli_calle_prin, ds.mcli_calle_secu, ds.mcli_numerocasa
                
      from TC_SOLICITUD_TC tc
      INNER JOIN conf_canal cc ON
      cc.codigo_canal = tc.codigo_canal
      INNER JOIN COOPCREA.SOCIOS_DIRECCIONES ds on
      ds.codigo_socio = tc.codigo_socio
      and ds.codigo_empresa = Pn_codigo_empresa
      where tc.numero_solicitud = Pn_Numero_Solicitud
      and tc.codigo_socio=Pn_Codigo_Socio
      and tc.codigo_empresa=Pn_codigo_empresa;

/******************************************************************      
            ACTUALIZAR PK_TARJETAS_CREDITO.P_DATOS_SOCIO_SOLI
*******************************************************************/
-----CURSOR: C_DATOS_SOCIO
      SELECT trim(EMAIL) EMAIL,232027 BIN,
             (MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL) NOMBRES, 
             mcli_numero_id,
             (case when ln_vinculado > 0 then 'S' else 'N' end) es_vinculado,
            /*(select case when count(*) = 0 then 'N' else 'S' end 
              from CONF_USUARIOS_VINCULA_RIESGOS
              where codigo_socio=a.codigo_socio) es_vinculado,*/
              b.*,
              MCLI_APELLIDO_PAT,
              MCLI_APELLIDO_MAT,
              (select F_SEPARA_NOMBRES((select s.mcli_nombres from socios s where codigo_socio = Pn_Codigo_socio),1) from dual) primer_nombre,
              (select F_SEPARA_NOMBRES((select s.mcli_nombres from socios s where codigo_socio = Pn_Codigo_socio),2) from dual) segundo_nombre,
              lv_mensaje mensaje_informativo,
              ds.mcli_lat, ds.mcli_long, ds.mcli_calle_prin, ds.mcli_calle_secu, ds.mcli_numerocasa
      FROM SOCIOS a,EQ360_RESULTADO_SEGMENTACION b, SOCIOS_DIRECCIONES ds
      WHERE A.MCLI_NUMERO_ID = B.NUMERO_ID_CONSULTADA
      AND a.CODIGO_SOCIO=Pn_Codigo_socio
      AND a.CODIGO_EMPRESA=Pn_codigoEmpresa
      AND ds.codigo_socio = a.codigo_socio
      AND ds.codigo_empresa =Pn_codigoEmpresa
      order by b.id_codigo_consulta desc;
      
/******************************************************************      
        REEMPLAZAR PK_TARJETAS_CREDITO.P_BUSCA_SOLICTUD_TC
*******************************************************************/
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
      if pv_estado_cred = 'P' then
        if lv_codigo_rol in('JEF_AGEN') then--JEF_AGEN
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
            where estado_cred=pv_estado_cred
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and codigo_sucursal = pn_codigo_sucursal
            and a.codigo_canal = pn_codigo_canal--4--Solo ventanilla
            and codigo_empresa=Pn_Codigo_Empresa;
            return;
        end if;
        
        if pn_codigo_usuario = 866 then--866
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
            where estado_cred=pv_estado_cred
            and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
            and a.codigo_canal <> pn_codigo_canal--4--Diferente de ventanilla
            and codigo_empresa=Pn_Codigo_Empresa;
            return;
        end if;  
      end if;
      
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
        where estado_cred=pv_estado_cred
        and trunc(a.Fecha_solicitud) between pd_fecini and Pd_fecFin
        and a.codigo_canal = pn_codigo_canal
        and codigo_empresa=Pn_Codigo_Empresa;
    end if; 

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

/******************************************************************      
            ---Creacion Tabla Gestion TC - Comentarios
*******************************************************************/
create table coopcrea.tc_comentarios_gestion_tc (
    codigo_empresa number not null,
    orden_comentario number not null,
    numero_solicitud number not null,
    fecha_comentario TIMESTAMP,
    comentario varchar2(3000),
    codigo_usuario number
);

--alter table tc_comentarios_gestion_tc;
ALTER TABLE COOPCREA.tc_comentarios_gestion_tc ADD CONSTRAINT PK_COMENTARIOS_GESTION PRIMARY KEY (codigo_empresa, orden_comentario, numero_solicitud);
ALTER TABLE COOPCREA.tc_comentarios_gestion_tc ADD CONSTRAINT FK_SOLICITUD_GESTIONTC FOREIGN KEY (numero_solicitud, codigo_empresa) REFERENCES COOPCREA.TC_SOLICITUD_TC (numero_solicitud, codigo_empresa);

/******************************************************************      
            PROCEDIMIENTO PARA GUARDAR COMENTARIOS GESTION TC
*******************************************************************/
--DECLARACION:
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABAR_COMENTARIOS_GESTION(pn_codigo_usuario         in number,
                                         pn_codigo_empresa         in number,
                                         pn_numero_solicitud       in number,
                                         pv_comentario             in varchar2,
                                         Pv_CodigoError            out varchar2);
                                         
                                         
                            
--BODY
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABAR_COMENTARIOS_GESTION(pn_codigo_usuario         in number,
                                         pn_codigo_empresa         in number,
                                         pn_numero_solicitud       in number,
                                         pv_comentario             in varchar2,
                                         Pv_CodigoError            out varchar2)
  is
  ln_secuencia number :=0;
  begin 
  
    select max(orden_comentario) into ln_secuencia from coopcrea.tc_comentarios_gestion_tc;
    
    if ln_secuencia is null or  ln_secuencia = 0 then
        ln_secuencia := 1;
    else 
        ln_secuencia := ln_secuencia + 1;
    end if;
    
    insert into coopcrea.tc_comentarios_gestion_tc (codigo_empresa,orden_comentario,numero_solicitud,fecha_comentario,comentario,codigo_usuario) 
    values (1,ln_secuencia,pn_numero_solicitud,systimestamp,pv_comentario,pn_codigo_usuario);
    
      EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD: GUARDAR COMENTARIOS GESTIÓN TC: '||sqlerrm;
    
  end P_GRABAR_COMENTARIOS_GESTION;
                            

/******************************************************************      
        PROCEDIMIENTO PARA LISTAR COMENTARIOS GESTION TC
*******************************************************************/
--Declaracion
  --===================================================================
  --===================================================================
  PROCEDURE P_BUSCA_GESTIONTC_SOLICITUD(pn_numero_solicitud    in number,
                                        pn_codigo_empresa      in number,
                                        C_DATOS                out ref_cursor,
                                        Pv_CodigoError         out varchar2);
                                        
--Body
  --===================================================================
  --===================================================================
  PROCEDURE P_BUSCA_GESTIONTC_SOLICITUD(pn_numero_solicitud    in number,
                                        pn_codigo_empresa      in number,
                                        C_DATOS                out ref_cursor,
                                        Pv_CodigoError         out varchar2)
  IS
  BEGIN
  OPEN C_DATOS FOR 
    select a.*,
    (select upper(usu_nombres||' '||usu_apellidos) from coopcrea.sifv_usuarios_sistema where codigo_usuario= a.codigo_usuario )as nombre_usuario
    from tc_comentarios_gestion_tc a
    where a.numero_solicitud=pn_numero_solicitud
    and a.codigo_empresa=pn_codigo_empresa;
    
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError:='Exception BD: LISTAR COMENTARIOS GESTIÓN TC: '||sqlerrm;
  END P_BUSCA_GESTIONTC_SOLICITUD;
                                        
                                        

/******************************************************************      
                            SELECTS
*******************************************************************/
/*select * from tc_comentarios_gestion_tc order by orden_comentario;
insert into coopcrea.tc_comentarios_gestion_tc (codigo_empresa,orden_comentario,numero_solicitud,fecha_comentario,comentario,codigo_usuario) values ();
      
select * from SOCIOS_DIRECCIONES where codigo_socio = 264043;
select * from TC_SOLICITUD_TC where codigo_socio = 264043;
describe TC_SOLICITUD_TC;*/