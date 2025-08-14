
--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi, Ing David Espinoza, Ing Bernardo Cuzco
-- Fecha creacion: 15-NOVIEMBRE-2023
-- Descripcion: Procedimiento para el proceso de solicitud de TC por MODELO
--------------------------------------------------------------------------------------



 CREATE OR REPLACE PACKAGE BODY COOPCREA.PK_TARJETAS_CREDITO_MODELO
AS
-- Package body

  --===========================================================================
   -- Descripción: Guarda las solicitudes que son negadas o rechazadas por el modelo
  --===========================================================================
    PROCEDURE p_soli_negadas_rechazadas_modelo (
        pn_codigo_socio         IN NUMBER,
        pn_codigo_empresa       IN NUMBER,
        pv_estado		        IN varchar2,
        pn_codigo_canal		    IN NUMBER,
        pn_codigo_sucursal      IN NUMBER,
        pn_tipo_solicitud      IN varchar2,
        pn_estado_solicitud		IN varchar2,
        pv_error				OUT varchar2
    ) IS
    BEGIN
        INSERT INTO coopcrea.TC_SOLICITUD_MODELO (
            Tsolm_codigo_socio,
            Tsolm_codigo_empresa,
            Tsolm_ESTADO,
            Tsolm_Fecha_solicitud,
            Tsolm_CODIGO_CANAL,
            Tsolm_ID_SUCURSAL,
            Tsolm_Estado_Solicitud,
            TSOLM_TIPO_SOLICITUD
        ) VALUES (
            pn_codigo_socio,
            pn_codigo_empresa,
            pv_estado,           
            sysdate,
            pn_codigo_canal,
            pn_codigo_sucursal,
            pn_estado_solicitud,
            pn_tipo_solicitud
        );

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - GUARDAR TC NEGADAS POR MODELO.. ' || sqlerrm;
    END p_soli_negadas_rechazadas_modelo;
      

 --===================================================================
 --Descripcion: lista cuentas para modelo de TC
--===================================================================
 PROCEDURE P_DATOS_SOCIO_MODELO( Pn_codigoEmpresa   in number,
                                Pn_Codigo_socio    in number,
                                C_DATOS_SOCIO      out ref_cursor,
                                C_CUENTAS          out ref_cursor,
                                C_DIRECCION_ENTREGA  out ref_cursor)
  is
    ln_vinculado            number:=0;
    lv_mensaje              varchar2(500):=null;
    lv_estado_cred          varchar2(1):=null;
    ln_codigo_canal         number:=0;
    lv_descripcion_canal    varchar2(30):=null;
    ln_numero_solicitud     number:=0;
    lv_obs_negado           varchar2(500):=null;
    ln_codigo_usuario       number:=0;
  BEGIN
    select count(*)
    into ln_vinculado
    from CONF_USUARIOS_VINCULA_RIESGOS
    where codigo_socio = Pn_Codigo_socio;
    
    if ln_vinculado <= 0 then
      SELECT count(*)
      into ln_vinculado
      FROM  CRED_FAMILIA_EMPLEADOS cf,
      SOCIOS_PARENTESCO b, 
      Conf_Usuarios_Vincula_Riesgos c
      where cf.codigo_parentesco=b.codigo_parentesco
      and cf.ced_familiar_empl = (select mcli_numero_id from socios where codigo_socio = Pn_Codigo_socio)
      and c.mcli_numero_id = cf.cedula_empleado
      and cf.estado = 'N';
    end if;
    
    begin
      select numero_solicitud,estado_cred, codigo_canal
      into ln_numero_solicitud,lv_estado_cred, ln_codigo_canal 
      from tc_solicitud_tc
      where codigo_socio = pn_codigo_socio
      and numero_solicitud = (select max(numero_solicitud) 
      from tc_solicitud_tc
      where codigo_socio = pn_codigo_socio);
    exception when others then
      lv_estado_cred:='';
    end;
    
    if lv_estado_cred = 'N' then
      select descripcion_canal
      into lv_descripcion_canal 
      from conf_canal
      where codigo_canal =ln_codigo_canal;
      
      begin
        select observaciones, codigo_usuario_modifica 
        into lv_obs_negado, ln_codigo_usuario
        from tc_estados_solicitud_tc
        where numero_solicitud = ln_numero_solicitud
        and estado_cred = 'N'
        and rownum = 1;
      exception when others then
        lv_obs_negado:='SIN OBSERVACIONES'; 
        ln_codigo_usuario:=3;
      end;
      lv_mensaje:='Solicitud de tarjeta numero '|| ln_numero_solicitud ||' tramitada mediante ' || lv_descripcion_canal || ' ' ||
                  'la cual fue NEGADO por, ' || lv_obs_negado || ' revisado por el usuario ' || f_nombre_usuario(ln_codigo_usuario);
    end if;
    
    OPEN C_DATOS_SOCIO FOR
      SELECT trim(EMAIL) EMAIL,232027 BIN,
             (MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ||' '||MCLI_RAZON_SOCIAL) NOMBRES, 
             mcli_numero_id,
             (case when ln_vinculado > 0 then 'S' else 'N' end) es_vinculado,       
              b.*,
              MCLI_APELLIDO_PAT,
              MCLI_APELLIDO_MAT,
              (select F_SEPARA_NOMBRES((select s.mcli_nombres from socios s where codigo_socio = Pn_Codigo_socio),1) from dual) primer_nombre,
              (select F_SEPARA_NOMBRES((select s.mcli_nombres from socios s where codigo_socio = Pn_Codigo_socio),2) from dual) segundo_nombre,
              lv_mensaje mensaje_informativo,
              ds.mcli_lat, ds.mcli_long, ds.mcli_calle_prin, ds.mcli_calle_secu, ds.mcli_numerocasa,
              TRIM(MCLI_NOMBRES) solo_nombres --Agregado por Adrian Carchipulla
      FROM SOCIOS a,EQ360_RESULTADO_SEGMENTACION b, SOCIOS_DIRECCIONES ds
      WHERE a.CODIGO_SOCIO=Pn_Codigo_socio
      and  B.NUMERO_ID_CONSULTADA = '0104269121'
      AND a.CODIGO_EMPRESA=Pn_codigoEmpresa
      AND ds.codigo_socio = a.codigo_socio
      AND ds.codigo_empresa =Pn_codigoEmpresa
      order by b.id_codigo_consulta desc;

    OPEN c_cuentas FOR
      select
      P.CODIGO_PRODUCTO,
      P.DESCRIPCION,
      C.CUEN_NUMERO_CUENTA,
      C.CUEN_SALDO_TOTAL,
      C.CUEN_SALDO_DISP,0 CK_CALCULA_SP,0 VALOR_SALDO_PROMEDIO,0 ORDEN_PIGNORA,0 VALOR_PIGNORA,0 ACREDITA
      from CAPTA_CUENTAS_SOCIOS C,
      CONF_PRODUCTOS P
      where C.codigo_socio= Pn_Codigo_Socio
      AND (cod_menor_edad = 0 or cod_menor_edad is null)
      and C.codigo_empresa= Pn_codigoEmpresa
      and c.codigo_estado = 1
      and C.CODIGO_ACT_FINANCIERA=1
      and C.CODIGO_PRODUCTO=P.CODIGO_PRODUCTO
      and C.CODIGO_MONEDA=P.CODIGO_MONEDA
      and C.CODIGO_ACT_FINANCIERA=P.CODIGO_ACT_FINANCIERA
      and C.CODIGO_EMPRESA=P.CODIGO_EMPRESA    
      and p.codigo_producto in 
      (  
      SELECT CODIGO_PRODUCTO 
      FROM CRED_PRODUCTOS_CAPTA_SOLICRE 
      WHERE CODIGO_ACT_FINANCIERA=1
      AND CODIGO_MONEDA=1 
      AND CODIGO_EMPRESA=Pn_codigoEmpresa 
      )
      ORDER BY C.CODIGO_PRODUCTO,C.CUEN_NUMERO_CUENTA;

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
       
  END P_DATOS_SOCIO_MODELO;
 
 --===================================================================
 --Descripcion: guarda solicitudes en estado NM negadas por el modelo
--=================================================================== 
  
 PROCEDURE P_SOLICITUD_TC_MASIVO_NEGADA(Pn_codigo_empresa            in number,
                                  Pn_codigo_socio              in number,
                                  Pn_codigo_usuario_ejecutivo  in number, 
                                  Pn_bin                       in number, 
                                  Pv_lugar_direccion           in varchar2,
                                  Pv_direccion                 in varchar2,
                                  Pv_estado_tc                 in varchar2,
                                  Pv_obs                       in varchar2,
                                  Pn_codigo_sucursal           in number,
                                  Pn_codigo_agencia            in number,
                                  Pv_email                     in varchar2,
                                  Pv_codigo_terminal           in varchar2,
                                  Pn_codigo_usuario            in number,
                                  pn_codigo_canal              IN NUMBER,
                                  pv_tipo_solicitud            IN VARCHAR2 ,
                                  pv_error                     out varchar2                                  
								  )
IS								  
	 Lv_Estado_TC          varchar2(1);
    ln_existe             number:=0;
    ln_existe_score_equi  number:=0;
    lv_mcli_numero_id     varchar2(13);
    ln_id_codigo_consulta  number:=0; 
    ln_codigo_sucursal     number:=0;
    lv_descripcion_suc     varchar2(40):=null; 
    ln_numero_solicitud    number:=0;  
    ORDEN VARCHAR2(1000);
BEGIN  
		BEGIN
        SELECT SECUENCIA 
        INTO ln_numero_solicitud 
        FROM CONF_SECUENCIAS_SISTEMA 
        WHERE CODIGO_SECUENCIA=21;
          
        UPDATE CONF_SECUENCIAS_SISTEMA 
        SET SECUENCIA=SECUENCIA + 1 
        WHERE CODIGO_SECUENCIA=21;
          
        ORDEN :='P';--CASE WHEN PV_ESTADO_TC NOT IN('E') AND Pn_numero_solicitud='NEW' THEN 'P' ELSE PV_ESTADO_TC END;
      exception when others then
        pv_error:='Error al momento de verificar la secuencia de la solictud: ' || sqlerrm;
        return;
      end;
      
      begin
        select descripcion
        into lv_descripcion_suc 
        from sifv_sucursales
        where codigo_sucursal = ln_codigo_sucursal;
      exception when others then
        Pv_Error:='Error buscar nombre sucursal. '||sqlerrm;
        return;
      end;
     
      begin
        --Pn_numero_solicitud:=ln_numero_solicitud;
        insert into tc_solicitud_tc 
			        (CODIGO_EMPRESA, 
			        NUMERO_SOLICITUD, 
			        CODIGO_SOCIO, 
			        FECHA_SOLICITUD, 
			        CODIGO_USUARIO_EJECUTIVO, 
			        CUEN_NUMERO_CUENTA, 
			        TIPO_COBRO, 
			        CUPO_SOLICITADO, 
			        BIN, 
			        TIPO_PAGO, 
			        NOMBRE_PLASTICO,
			        LUGAR_DIRECCION, 
			        DIRECCION, 
			        TIENE_GARANTE, 
			        ESTADO_CRED, 
			        OBSERVACION, 
			        CODIGO_SUCURSAL,
			        CODIGO_AGENCIA, 
			        EMAIL, 
			        VINCULADO,
			        CUPO_APROBADO, 
			        CODIGO_USUARIO_CUPO_APROBADO,
					CODIGO_TERMINAL,
					CODIGO_USUARIO, 
					FECHA_SISTEMA, 
					CODIGO_CLIENTE_CAPTEC, 
					CODIGO_CANAL, 
					TIPO_SOLICITUD)               
        		values (Pn_codigo_empresa, 
               			ln_numero_solicitud, 
                 		Pn_codigo_socio, 
                     	sysdate, 
                       	Pn_codigo_usuario_ejecutivo, 
                        '0', 
                      	'', 
                     	0, 
                       	Pn_bin, 
                      	'', 
                       	'', 
                       	Pv_lugar_direccion, 
                       	trim(lv_descripcion_suc),--Pv_direccion, 
                       	'', 
                      	ORDEN, 
                       	Pv_obs, 
                       	Pn_codigo_sucursal, 
                       	Pn_codigo_agencia, 
                      	Pv_email, 
                       	'', 
                       	0,
                       	null,
                       	Pv_codigo_terminal, 
                     	Pn_codigo_usuario, 
                      	sysdate,
                       	0,
                       	pn_codigo_canal,
                       	pv_tipo_solicitud
                       	);
      exception when others then
        Pv_Error:='Error al guardar la informacion solicitud negada por modelo. '||sqlerrm;
        return;
      end;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General al guardar la informacion solicitud negada por modelo. '||sqlerrm;
    return;
  END P_SOLICITUD_TC_MASIVO_NEGADA;	  
 
   --====================================================================
   -- DESCRIPCION: se obtiene la auditorio de las condiciones y politicas
  --=====================================================================
  PROCEDURE P_AnalisisAuditoria_SEL(pn_codigo          in number,
								    pn_paso          in number,
                                   C_DATOS            out ref_cursor,
                                   pv_error           out varchar2)
  is
  BEGIN
      OPEN C_DATOS FOR
        SELECT
		    distinct(a.codigo_requisito),
		    a.codigo_socio,
		    a.codigo_empresa,
		    a.codigo_producto,
		    a.parametros,
		    a.descripcion_regla,
		    a.cumple_regla, 
		   -- a.respuesta_regla,
		    a.codigo_canal,
		    --a.*,
		    b.paso
		FROM
		    coopcrea.analisis_auditoria_reglas_modelo     a
		    LEFT JOIN coopcrea.analisis_reglas_requisitos_productos b ON a.codigo_requisito = b.codigo_requisito
		WHERE
		        a.codigo_socio = pn_codigo
		    AND a.codigo_producto = b.codigo_producto
		    AND b.paso = pn_paso
		    AND trunc(fecha_hora) = (
		        SELECT
		             trunc(max(fecha_hora))
		        FROM
		            coopcrea.analisis_auditoria_reglas_modelo
		        WHERE
		            codigo_socio = a.codigo_socio
		        GROUP BY
		            codigo_socio
		    );
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener datos de auditoria: ' || sqlerrm;
  END P_AnalisisAuditoria_SEL;
 
 
   --====================================================================
   -- DESCRIPCION: se lista los estados para las tarjetas
  --===================================================================== 
 
    PROCEDURE P_ESTADOS_TC (C_ESTADOS               OUT ref_cursor)
   IS
   BEGIN
      OPEN C_ESTADOS FOR
        	SELECT * FROM COOPCREA.TC_ESTADO te WHERE TE.TCES_ACTIVO = 1; 
   END P_ESTADOS_TC;
   
   --===========================================================================
   -- Descripción: Obtiene las tarjetas de credito preaprobadas. 
  --===========================================================================
    PROCEDURE p_tc_preaprobadas (c_datos            out ref_cursor,
                                 pv_error           out varchar2) 
    IS
    BEGIN
        OPEN c_datos FOR
       select pm.*, s.EMAIL, coopcrea.f_nombre_sucursal(s.codigo_sucursal) agencia 
		from coopcrea.tc_preaprobadas_modelo pm
		inner join coopcrea.socios s on
		s.codigo_socio = pm.tprem_codigo_socio
		where pm.tprem_estado_solicitud = 'T' and  
	pm.TPREM_CODIGO_SOCIO not in (select tc.CODIGO_SOCIO from tc_solicitud_tc tc) ;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - OBTENER TC PREAPBOADAS.. ' || sqlerrm;
    END p_tc_preaprobadas;
    
   --===========================================================================
   -- Descripción: Obtiene las estados de tarjetas de credito preaprobadas. 
  --===========================================================================
    PROCEDURE p_estado_tc_preaprobadas (c_datos            out ref_cursor,
                                        pv_error           out varchar2) 
    IS
    BEGIN
        OPEN c_datos FOR
       select tces_estado, tces_descripcion from tc_estado 
      where tces_estado in ('ND','G') and TCES_ACTIVO = 1 ;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - OBTENER TC PREAPBOADAS.. ' || sqlerrm;
    END p_estado_tc_preaprobadas;
    
  --===========================================================================
   -- Descripción: Registra los motivos de rechazo. 
  --===========================================================================
  
    PROCEDURE p_ingresa_motivo_rechazo_tc(  pn_codigo_socio         in number,
                                            pn_codigo_empresa       in number,
                                            pv_solicitud_estado     in varchar2,
                                            pn_codigo_canal         in number,
                                            pn_id_sucursal          in number,
                                            pv_tipo_solicitud       in varchar2,
                                            pv_estado_solicitud     in varchar2,
                                            pv_observacion          in varchar2,
                                            pv_prem_id              in number,
                                            pv_estd_solic_modelo    in varchar2,
                                            pv_error                out varchar2)
    is
    begin
        insert into tc_solicitud_modelo(TSOLM_CODIGO_SOCIO, TSOLM_CODIGO_EMPRESA, TSOLM_ESTADO, TSOLM_FECHA_SOLICITUD, 
                                        TSOLM_CODIGO_CANAL, TSOLM_ID_SUCURSAL, TSOLM_TIPO_SOLICITUD, TSOLM_ESTADO_SOLICITUD, TSOLM_OBSERVACION) 
        values (pn_codigo_socio, pn_codigo_empresa, pv_solicitud_estado, sysdate, 
        pn_codigo_canal, pn_id_sucursal, pv_tipo_solicitud, pv_estado_solicitud, pv_observacion  );
        
        update coopcrea.tc_preaprobadas_modelo set TPREM_FECHA_ESTADO = sysdate,  TPREM_ESTADO_SOLICITUD=pv_estd_solic_modelo where TPREM_ID = pv_prem_id;
         
    exception
        when others then
            pv_error := 'ERROR EN REGISTRAR MOTIVO DE RECHAZO TC.. ' || sqlerrm;
    end p_ingresa_motivo_rechazo_tc;
    
    
--===============================================================
   --Descripcion: Actualizar de la tabla TC_SOLICITUD_MODELO
--===============================================================
  PROCEDURE P_ACTUALIZA_SOLICITUD_MOD(pn_codigoSocio        in number,
                                pv_esta_soli          in varchar2,
                                pv_error              out varchar2)
  IS 
BEGIN   
     begin
       update coopcrea.TC_SOLICITUD_MODELO sm 
       set sm.TSOLM_ESTADO_SOLICITUD = pv_esta_soli
       where sm.TSOLM_CODIGO_SOCIO = pn_codigoSocio;
     exception when others then
      Pv_Error:='Error al actualizar estado de solicitud de la tabla TC_SOLICITUD_MODELO # '||pn_codigoSocio || sqlerrm;
      return;
     end;     
    
  EXCEPTION WHEN OTHERS THEN
   Pv_Error:='Error al actualizar estado de solicitud de la tabla TC_SOLICITUD_MODELO # '||pn_codigoSocio || sqlerrm;
    return;
   
  END P_ACTUALIZA_SOLICITUD_MOD;
 
--===============================================================
   --Descripcion: Lista bandeja de analista
--=============================================================== 
 
PROCEDURE P_LISTA_BUSQ_SOLICITUD_TC_MODELO (C_LISTA_SOL_TC       out ref_cursor)
IS
  BEGIN
  OPEN C_LISTA_SOL_TC FOR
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
               (select MCLI_NUMERO_ID from socios where codigo_socio=a.codigo_socio ) CEDULA,
               a.codigo_usuario_ejecutivo,(select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema where codigo_usuario=a.codigo_usuario_ejecutivo) nombre_ejecutivo,
               a.observacion,
               CASE WHEN a.tipo_solicitud = 'V' THEN 'Ventanilla' ELSE 'Modelo TC' END tipo_solicitud,
               CC.DESCRIPCION_CANAL 
        from tc_solicitud_tc a
        INNER JOIN conf_canal cc ON
		cc.codigo_canal = a.codigo_canal
        where a.estado_cred='R'
        and codigo_empresa=1
        AND a.TIPO_SOLICITUD = 'M'
        order by a.fecha_solicitud;     
       
       
  END P_LISTA_BUSQ_SOLICITUD_TC_MODELO;
  
       --===========================================================================
   -- Descripción: Obtiene las tarjetas de credito preaprobadas. 
  --===========================================================================
    PROCEDURE p_obtiene_maxima_linea_pdf ( pv_codigo_grupo          in number,
                                            pv_codigo_documento     in number,
                                            pv_numero_operacion     in number,
                                            c_datos                 out ref_cursor,
                                            pv_error                out varchar2) 
    IS
    lv_linea          varchar2(1);
    BEGIN
        OPEN c_datos FOR
       select max(numero_imagen), numero_operacion 
       from imagenes.DOCU_IMAGENES 
       where CODIGO_GRUPO = pv_codigo_grupo and CODIGO_DOCUMENTO=pv_codigo_documento and nombre_archivo like 'SolMasivo_%' and numero_operacion = pv_numero_operacion 
       group by numero_operacion;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - OBTENER MAX DE TARJETAS MODELO.. ' || sqlerrm;
    END p_obtiene_maxima_linea_pdf;

END PK_TARJETAS_CREDITO_MODELO;