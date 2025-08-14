--------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 12-ABRIL-2022
-- Descripcion: Ejecución de Procedimientos, Flujo entrega de Premios
---------------------------------------

spool Procedures_EntregaPremios.log

/*--------------------------------------------------------------------------------------------------------------------------
                                    MODIFICACIÓN DE PROCEDIMIENTOS EN PK_INCENTIVOS
*--------------------------------------------------------------------------------------------------------------------------*/

/*---------------------------------------------------------------------------------
*                   UPDATE <<PK_INCENTIVOS.P_MANT_TRANSA>>
*---------------------------------------------------------------------------------*/
----Agregar al final del insert into MNF_BANDEJA_PREMIOS:
	NULL, -- detalle premio
	0, --cantidad
	to_date('31-12-2999', 'dd-mm-yyyy'), --fhasta
	0, --gestion_proveedor 
	0, --envio_agencia
	empty_clob(), --foto
	NULL, -- observaciones_socio
	0, --codigo_calificacion
	0 ---recibe agencia


/*---------------------------------------------------------------------------------
*                   UPDATE <<PK_INCENTIVOS.P_ENTREGA_PREMIO>>
*---------------------------------------------------------------------------------*/
----En la declaracion del procedimiento agregar PV_ESTADO antes de PN_CODIGO_MOVIMIENTO
		PV_ESTADO  IN VARCHAR2,

----En el cuerpo del procedimiento reemplazar todo el: P_ENTREGA_PREMIO
---Entrega del premio, Estado=D
    PROCEDURE p_entrega_premio (
        pv_estado            IN VARCHAR2,
        pn_codigo_movimiento IN NUMBER,
        pn_codigo_usuario    IN NUMBER,
        pn_codigo_sucursal   IN NUMBER,
        pv_error             OUT VARCHAR2
    ) IS

        lv_codigo_documento  VARCHAR(30);
        lv_tipo_documento    VARCHAR(30);
        ln_codigo_bodega     NUMBER := 0;
        ln_codigo_socio      NUMBER := 0;
        ln_codigo_incentivo  NUMBER := 0;
        lv_numero_comprob    VARCHAR(20);
        ln_total_transaccion NUMBER := 0;
        lv_observaciones     VARCHAR(200);
        ln_codigo_obsequio   NUMBER := 0;
        ln_codigo_suc_retira NUMBER := 0;
        lv_prod_codigo       VARCHAR(30);
        lv_detalle_premio    VARCHAR(200);
        ln_cantidad          NUMBER := 0;
        ln_gestion_proveedor NUMBER := 0;
        ln_envia_agencia     NUMBER := 0;
        ln_recibe_agencia    NUMBER := 0;
    BEGIN
        --Obtiene los datos del registro vigente
        BEGIN
            SELECT
                codigo_socio,
                codigo_incentivo,
                numero_comprob,
                total_transaccion,
                observaciones,
                codigo_obsequio,
                codigo_suc_retira,
                prod_codigo,
                detalle_premio,
                cantidad,
                gestion_proveedor,
                envio_agencia,
                recibe_agencia
            INTO
                ln_codigo_socio,
                ln_codigo_incentivo,
                lv_numero_comprob,
                ln_total_transaccion,
                lv_observaciones,
                ln_codigo_obsequio,
                ln_codigo_suc_retira,
                lv_prod_codigo,
                lv_detalle_premio,
                ln_cantidad,
                ln_gestion_proveedor,
                ln_envia_agencia,
                ln_recibe_agencia
            FROM
                mnf_bandeja_premios
            WHERE
                    codigo_movimiento = pn_codigo_movimiento
                AND estado = 'R'
                AND fhasta = TO_DATE('31-12-2999', 'dd-mm-yyyy');

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento obtener los datos para el egreso...' || sqlerrm;
                RETURN;
        END;
    
        --Caduca el registro
        BEGIN
            UPDATE mnf_bandeja_premios
            SET
                fhasta = systimestamp
            WHERE
                    codigo_movimiento = pn_codigo_movimiento
                AND fhasta = TO_DATE('31-12-2999', 'dd-mm-yyyy');

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de actualizar los datos de la Bandeja...' || sqlerrm;
                RETURN;
        END;
    
        --Actualiza la tabla de PARAM_ALERTS_APP: para validar que el socio ingrese la información al recibir el premio
        BEGIN
            UPDATE param_alertas_app
            SET
                calificar_premio = pn_codigo_movimiento
            WHERE
                codigo_socio = ln_codigo_socio;

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de actualizar los datos de validacion en la app...' || sqlerrm;
                RETURN;
        END;

        IF length(lv_prod_codigo) = 0 THEN
            pv_error := 'No se puede realizar el egreso de bodega debido a que no existe el codigo del producto.<br>'
                        || 'Codigo Movimiento: '
                        || pn_codigo_movimiento;
            RETURN;
        END IF;
    
         --Insert nueva version del premio
        BEGIN
            INSERT INTO mnf_bandeja_premios (
                codigo_movimiento,
                codigo_socio,
                codigo_incentivo,
                numero_comprob,
                fecha_transa,
                total_transaccion,
                observaciones,
                codigo_obsequio,
                estado,
                usuario_entrega,
                codigo_suc_retira,
                codigo_suc_entrega,
                fecha_entrega,
                prod_codigo,
                detalle_premio,
                cantidad,
                fhasta,
                gestion_proveedor,
                envio_agencia,
                codigo_calificacion,
                recibe_agencia
            ) VALUES (
                pn_codigo_movimiento,
                ln_codigo_socio,
                ln_codigo_incentivo,
                lv_numero_comprob,
                sysdate,
                ln_total_transaccion,
                lv_observaciones,
                ln_codigo_obsequio,
                pv_estado,
                pn_codigo_usuario,
                ln_codigo_suc_retira,
                pn_codigo_sucursal,
                sysdate,
                lv_prod_codigo,
                lv_detalle_premio,
                ln_cantidad,
                TO_DATE('31-12-2999', 'dd-mm-yyyy'),
                ln_gestion_proveedor,
                ln_envia_agencia,
                0,
                ln_recibe_agencia
            );

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de insertar los datos de la Bandeja...' || sqlerrm;
                RETURN;
        END;

        BEGIN
            lv_codigo_documento := 'NEW';
            ln_codigo_bodega := 1;
            lv_tipo_documento := '08';
            pk_compras.p_ingresos_otros_ing_eng_cab(1,--PN_CODIGO_EMPRESA       IN  NUMBER,
             pn_codigo_sucursal,--      IN  NUMBER,
             1,--PN_CODIGO_AGENCIA       IN  NUMBER,
             pn_codigo_usuario,--       IN  NUMBER,
             lv_codigo_documento,-- PV_CODIGO_DOCUMENTO     IN OUT VARCHAR2,
                                                   pn_codigo_movimiento,-- PV_DESCRIPCION
                                                    lv_tipo_documento,--PV_TIPO_DOCUMENTO       IN  VARCHAR2,
                                                    trunc(sysdate),--PV_FECHA                IN  DATE,
                                                    ln_codigo_bodega,--PN_CODIGO_BODEGA        IN  NUMBER,
                                                    0,--PN_VALOR_IVA            IN  NUMBER,
                                                   0,--PN_VALOR_SIN_IVA        IN  NUMBER,
                                                    12,--PN_PORC_IVA             IN  NUMBER,
                                                    0,--PN_COSTO_IVA            IN  NUMBER,
                                                    'Se entrega el premio al socio(a) '
                                                             || ln_codigo_socio
                                                             || ' '
                                                             || f_nombre_socio(ln_codigo_socio),--PV_MOTIVO IN VARCHAR2
                                                              'N',--PV_ESTADO               IN  VARCHAR2,
                                                   0,--PN_TOTAL_INGRESO        IN  NUMBER,
                                                    'E',--PV_TIPO                 IN  VARCHAR2
                                                    pn_codigo_sucursal, 'SERVER', pv_error);

            IF pv_error IS NOT NULL THEN
                RETURN;
            END IF;
        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de guardar la cabecera del egreso...' || sqlerrm;
                RETURN;
        END;

        BEGIN
            pk_compras.p_ingresos_otros_ing_eng_det(1,--PN_CODIGO_EMPRESA    IN NUMBER,
             pn_codigo_sucursal,--   IN NUMBER,
             1,--PN_CODIGO_AGENCIA    IN NUMBER,
             pn_codigo_usuario,--    IN NUMBER,
             lv_codigo_documento,--PV_CODIGO_DOCUMENTO  IN VARCHAR2,
                                                   ln_codigo_bodega,--PN_CODIGO_BODEGA     IN NUMBER,
                                                    lv_prod_codigo,--PV_CODIGO_PRODUCTO   IN VARCHAR2,
                                                    ln_cantidad,--PN_CANTIDAD          IN NUMBER,
                                                    0,--PV_IVA               IN VARCHAR2,
                                                    0,--PN_COSTO             IN NUMBER,
                                                   lv_tipo_documento,--PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                                    1,--PN_TOTAL_REGISTRO    IN NUMBER,
                                                    '.',--PV_CUE_CODIGO        IN VARCHAR2,
                                                    trunc(sysdate),--PD_FECHA             IN DATE,
                                                    'N',--PV_ESTADO            IN VARCHAR2,
                                                   'E',--PV_TIPO              IN VARCHAR2
                                                    pv_error);

            IF pv_error IS NOT NULL THEN
                RETURN;
            END IF;
        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'Error al momento de guardar el detalle del egreso...' || sqlerrm;
                RETURN;
        END;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al actualizar bandeja...' || sqlerrm;
    END p_entrega_premio;


/*---------------------------------------------------------------------------------
*                  UPDATE <<PK_INCENTIVOS.P_BANDEJA_PREMIOS_ENTREGAR>>
*---------------------------------------------------------------------------------*/
----En la declaracion del procedimiento agregar PV_CODIGO_ROL antes de PN_CODIGO_SOCIO
		PV_CODIGO_ROL        IN VARCHAR2,

----En el cuerpo del procedimiento reemplazar todo el: P_BANDEJA_PREMIOS_ENTREGAR
PROCEDURE p_bandeja_premios_entregar (
        pv_codigo_rol      IN varchar2,
        pn_codigo_socio    IN NUMBER,
        pn_codigo_sucursal IN NUMBER,
        pd_fecha_ini       IN DATE,
        pd_fecha_fin       IN DATE,
        pv_error           OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE

        c_consulta         OUT ref_cursor
    ) IS
    BEGIN
        ---JEFE DE AGENCIA
        IF pv_codigo_rol = 'JEF_AGEN' THEN 
           --POR SOCIO
            IF pn_codigo_socio <> 0 THEN
                OPEN c_consulta FOR SELECT
                                        b.codigo_movimiento,
                                        fecha_transa,
                                        b.codigo_socio,
                                        f_nombre_socio(b.codigo_socio) socio,
                                        b.codigo_obsequio,
                                        o.descripcion,
                                        b.estado,
                                        b.codigo_suc_retira,
                                        b.prod_codigo,
                                        b.detalle_premio, b.cantidad, b.fhasta, 
                                        b.gestion_proveedor, b.envio_agencia, b.CODIGO_INCENTIVO, b.NUMERO_COMPROB,
                                        b.TOTAL_TRANSACCION, b.OBSERVACIONES, b.USUARIO_ENTREGA, b.CODIGO_SUC_ENTREGA, b.RECIBE_AGENCIA,
                                        f_nombre_sucursal(b.codigo_suc_retira) AS agencia, b.observaciones_socio, b.codigo_calificacion, b.foto
                                    FROM
                                        mnf_bandeja_premios b,
                                        mnf_obsequios       o
                                    WHERE
                                            b.codigo_socio = pn_codigo_socio
                                        AND b.codigo_obsequio = o.codigo_obsequio
                                        AND b.gestion_proveedor = 1
                                        AND b.envio_agencia = 1
                                        AND b.estado IN ('E','R')
                                        AND b.fhasta = to_date('31-12-2999','dd-mm-yyyy')
                                        AND b.cantidad > 0
                                        AND b.codigo_suc_retira = pn_codigo_sucursal
                                    ORDER BY
                                        socio,
                                        fecha_transa;
            ELSE
             --POR FECHAS.
                OPEN c_consulta FOR SELECT
                                        b.codigo_movimiento,
                                        fecha_transa,
                                        b.codigo_socio,
                                        f_nombre_socio(b.codigo_socio) socio,
                                        b.codigo_obsequio,
                                        o.descripcion,
                                        b.estado,
                                        b.codigo_suc_retira,
                                        b.prod_codigo,
                                        b.detalle_premio, b.cantidad, b.fhasta, 
                                        b.gestion_proveedor, b.envio_agencia, b.CODIGO_INCENTIVO, b.NUMERO_COMPROB,
                                        b.TOTAL_TRANSACCION, b.OBSERVACIONES, b.USUARIO_ENTREGA, b.CODIGO_SUC_ENTREGA, b.RECIBE_AGENCIA,
                                        f_nombre_sucursal(b.codigo_suc_retira) AS agencia, b.observaciones_socio, b.codigo_calificacion, b.foto
                                    FROM
                                        mnf_bandeja_premios b,
                                        mnf_obsequios       o
                                    WHERE
                                        trunc(b.fecha_transa) BETWEEN trunc(pd_fecha_ini) AND trunc(pd_fecha_fin)
                                        AND b.codigo_obsequio = o.codigo_obsequio
                                        AND b.gestion_proveedor = 1
                                        AND b.envio_agencia = 1
                                        AND b.estado IN ('E','R')
                                        AND b.fhasta = to_date('31-12-2999','dd-mm-yyyy')
                                        AND b.cantidad > 0
                                        AND b.codigo_suc_retira = pn_codigo_sucursal
                                    ORDER BY
                                        socio,
                                        fecha_transa;
    
            END IF;
        ELSE 
            ---JEFE DE MARKETING Y ADMINISTRADOR
            --POR SOCIO
            IF pn_codigo_socio <> 0 THEN
                OPEN c_consulta FOR SELECT
                                        b.codigo_movimiento,
                                        fecha_transa,
                                        b.codigo_socio,
                                        f_nombre_socio(b.codigo_socio) socio,
                                        b.codigo_obsequio,
                                        o.descripcion,
                                        b.estado,
                                        b.codigo_suc_retira,
                                        b.prod_codigo,
                                        b.detalle_premio, b.cantidad, b.fhasta, 
                                        b.gestion_proveedor, b.envio_agencia, b.CODIGO_INCENTIVO, b.NUMERO_COMPROB,
                                        b.TOTAL_TRANSACCION, b.OBSERVACIONES, b.USUARIO_ENTREGA, b.CODIGO_SUC_ENTREGA, b.RECIBE_AGENCIA,
                                        f_nombre_sucursal(b.codigo_suc_retira) AS agencia, b.observaciones_socio, b.codigo_calificacion, b.foto
                                    FROM
                                        mnf_bandeja_premios b,
                                        mnf_obsequios       o
                                    WHERE
                                            b.codigo_socio = pn_codigo_socio
                                        AND b.codigo_obsequio = o.codigo_obsequio
                                        AND b.fhasta = to_date('31-12-2999','dd-mm-yyyy')
                                        AND b.cantidad > 0
                                    ORDER BY
                                        socio,
                                        fecha_transa;
            ELSE
             --POR FECHAS.
                OPEN c_consulta FOR SELECT
                                        b.codigo_movimiento,
                                        fecha_transa,
                                        b.codigo_socio,
                                        f_nombre_socio(b.codigo_socio) socio,
                                        b.codigo_obsequio,
                                        o.descripcion,
                                        b.estado,
                                        b.codigo_suc_retira,
                                        b.prod_codigo,
                                        b.detalle_premio, b.cantidad, b.fhasta, 
                                        b.gestion_proveedor, b.envio_agencia, b.CODIGO_INCENTIVO, b.NUMERO_COMPROB,
                                        b.TOTAL_TRANSACCION, b.OBSERVACIONES, b.USUARIO_ENTREGA, b.CODIGO_SUC_ENTREGA, b.RECIBE_AGENCIA,
                                        f_nombre_sucursal(b.codigo_suc_retira) AS agencia, b.observaciones_socio, b.codigo_calificacion, b.foto
                                    FROM
                                        mnf_bandeja_premios b,
                                        mnf_obsequios       o
                                    WHERE
                                        trunc(b.fecha_transa) BETWEEN trunc(pd_fecha_ini) AND trunc(pd_fecha_fin)
                                        AND b.codigo_obsequio = o.codigo_obsequio
                                        AND b.fhasta = to_date('31-12-2999','dd-mm-yyyy')
                                        AND b.cantidad > 0
                                    ORDER BY
                                        socio,
                                        fecha_transa;
    
            END IF;
        END IF;
    EXCEPTION
        WHEN OTHERS THEN
            pv_error := sqlerrm;
    END p_bandeja_premios_entregar;

/*--------------------------------------------------------------------------------------------------------------------------
                                    CREACION DE PROCEDIMIENTOS EN PK_INCENTIVOS
*--------------------------------------------------------------------------------------------------------------------------*/

/*----- DECLARACION DEL PROCEDIMIENTO <<P_ENTREGA_PREMIO_CONTROL>>: ENCARGADO DE GENERAR EL HISTORICO DE LOS PREMIOS -----*/
PROCEDURE P_ENTREGA_PREMIO_CONTROL (PV_ESTADO           IN VARCHAR2,
                                PN_CODIGO_MOVIMIENTO    IN NUMBER,
                                PN_CODIGO_SOCIO         IN NUMBER,
                                PN_CODIGO_INCENTIVO     IN NUMBER,
                                PV_NUMERO_COMPROB       IN VARCHAR2,
                                PN_TOTAL_TRANSACCION    IN NUMBER,
                                PV_OBERVACIONES         IN VARCHAR2,
                                PN_CODIGO_OBSEQUIO      IN NUMBER,
                                PN_USUARIO_ENTREGA      IN NUMBER,
                                PN_CODIGO_SUC_RETIRA    IN NUMBER,
                                PN_CODIGO_SUC_ENTREGA   IN NUMBER,
                                PV_PROD_CODIGO          IN VARCHAR2,
                                PV_DETALLE_PREMIO       IN VARCHAR2,
                                PN_CANTIDAD             IN NUMBER,
                                PN_GESTION_PROVEEDOR    IN NUMBER,
                                PN_ENVIO_AGENCIA        IN NUMBER,
                                PN_CODIGO_SUCURSAL      IN NUMBER,  
                                PN_CODIGO_USUARIO       IN NUMBER,
                                PN_RECIBE_AGENCIA       IN NUMBER,
                                PV_ERROR                OUT VARCHAR2 -- ERROR QUE DEVUELVE EL PAQUETE
                                );


/*----- CUERPO DEL PROCEDIMIENTO <<P_ENTREGA_PREMIO_CONTROL>>: ENCARGADO DE GENERAR EL HISTORICO DE LOS PREMIOS -----*/
    ----- Agregado por: Adrian Carchipulla 29/03/2022
PROCEDURE P_ENTREGA_PREMIO_CONTROL(PV_ESTADO                IN VARCHAR2,
                                    PN_CODIGO_MOVIMIENTO    IN NUMBER,
                                    PN_CODIGO_SOCIO         IN NUMBER,
                                    PN_CODIGO_INCENTIVO     IN NUMBER,
                                    PV_NUMERO_COMPROB       IN VARCHAR2,
                                    PN_TOTAL_TRANSACCION    IN NUMBER,
                                    PV_OBERVACIONES         IN VARCHAR2,
                                    PN_CODIGO_OBSEQUIO      IN NUMBER,
                                    PN_USUARIO_ENTREGA      IN NUMBER,
                                    PN_CODIGO_SUC_RETIRA    IN NUMBER,
                                    PN_CODIGO_SUC_ENTREGA   IN NUMBER,
                                    PV_PROD_CODIGO          IN VARCHAR2,
                                    PV_DETALLE_PREMIO       IN VARCHAR2,
                                    PN_CANTIDAD             IN NUMBER,
                                    PN_GESTION_PROVEEDOR    IN NUMBER,
                                    PN_ENVIO_AGENCIA        IN NUMBER,
                                    PN_CODIGO_SUCURSAL      IN NUMBER,  
                                    PN_CODIGO_USUARIO       IN NUMBER,
                                    PN_RECIBE_AGENCIA       IN NUMBER,
                                    PV_ERROR                OUT VARCHAR2)
IS
lv_codigo_documento   varchar(30);
lv_tipo_documento     varchar(30);
ln_codigo_bodega      number:=0;

BEGIN
    BEGIN
        --Caduca el registro
        UPDATE MNF_BANDEJA_PREMIOS 
            SET FHASTA = SYSTIMESTAMP
        WHERE CODIGO_MOVIMIENTO = PN_CODIGO_MOVIMIENTO AND FHASTA = to_date('31-12-2999','dd-mm-yyyy');
        exception when others then
            PV_ERROR:='Error al momento de actualizar los datos de la Bandeja...' || sqlerrm;
        return; 
    END;

    IF PV_ESTADO IN ('G' , 'R') THEN
        BEGIN
          --Ingresa nueva version del premio
            INSERT INTO MNF_BANDEJA_PREMIOS (CODIGO_MOVIMIENTO,CODIGO_SOCIO,CODIGO_INCENTIVO,NUMERO_COMPROB,FECHA_TRANSA,TOTAL_TRANSACCION,OBSERVACIONES,CODIGO_OBSEQUIO,ESTADO,USUARIO_ENTREGA,            
                    CODIGO_SUC_RETIRA,CODIGO_SUC_ENTREGA,FECHA_ENTREGA,PROD_CODIGO,DETALLE_PREMIO,CANTIDAD,FHASTA,GESTION_PROVEEDOR,ENVIO_AGENCIA,CODIGO_CALIFICACION, RECIBE_AGENCIA)
            VALUES(PN_CODIGO_MOVIMIENTO,
                    PN_CODIGO_SOCIO,
                    PN_CODIGO_INCENTIVO,
                    PV_NUMERO_COMPROB,
                    SYSDATE,
                    PN_TOTAL_TRANSACCION,
                    PV_OBERVACIONES,
                    PN_CODIGO_OBSEQUIO,
                    PV_ESTADO, 
                    PN_USUARIO_ENTREGA,
                    PN_CODIGO_SUC_RETIRA,
                    PN_CODIGO_SUC_ENTREGA,
                    NULL,
                    PV_PROD_CODIGO,
                    PV_DETALLE_PREMIO,
                    PN_CANTIDAD,
                    to_date('31-12-2999','dd-mm-yyyy'),
                    PN_GESTION_PROVEEDOR,
                    PN_ENVIO_AGENCIA,
                    0,
                    PN_RECIBE_AGENCIA);
            exception when others then
                PV_ERROR:='Error al momento de insertar los datos de la Bandeja...' || sqlerrm;
            return;
        END;
    ELSE 
        ---Para el estado = 'E' Enviar Agencia. LLena las tablas de ingresos e egresos para Inventarios de los premios Entregados.
        BEGIN
            --Insert nueva version del premio
            INSERT INTO MNF_BANDEJA_PREMIOS (CODIGO_MOVIMIENTO,CODIGO_SOCIO,CODIGO_INCENTIVO,NUMERO_COMPROB,FECHA_TRANSA,TOTAL_TRANSACCION,OBSERVACIONES,CODIGO_OBSEQUIO,ESTADO,USUARIO_ENTREGA,            
                    CODIGO_SUC_RETIRA,CODIGO_SUC_ENTREGA,FECHA_ENTREGA,PROD_CODIGO,DETALLE_PREMIO,CANTIDAD,FHASTA,GESTION_PROVEEDOR,ENVIO_AGENCIA, CODIGO_CALIFICACION, RECIBE_AGENCIA)
            VALUES(PN_CODIGO_MOVIMIENTO,
                    PN_CODIGO_SOCIO,
                    PN_CODIGO_INCENTIVO,
                    PV_NUMERO_COMPROB,
                    SYSDATE,
                    PN_TOTAL_TRANSACCION,
                    PV_OBERVACIONES,
                    PN_CODIGO_OBSEQUIO,
                    PV_ESTADO, 
                    PN_USUARIO_ENTREGA,
                    PN_CODIGO_SUC_RETIRA,
                    PN_CODIGO_SUC_ENTREGA,
                    NULL,
                    PV_PROD_CODIGO,
                    PV_DETALLE_PREMIO,
                    PN_CANTIDAD,
                    to_date('31-12-2999','dd-mm-yyyy'),
                    PN_GESTION_PROVEEDOR,
                    PN_ENVIO_AGENCIA,
                    0,
                    PN_RECIBE_AGENCIA);
            exception when others then
                PV_ERROR:='Error al momento de insertar los datos de la Bandeja...' || sqlerrm;
            return;
        END;
    
      if length(PV_PROD_CODIGO) = 0 then
        PV_ERROR:='No se puede realizar el ingreso de bodega debido a que no existe el codigo del producto.<br>' ||
                  'Codigo Movimiento: ' || PN_CODIGO_MOVIMIENTO;
        return;
      end if;
  
      begin
        lv_codigo_documento:='NEW';
        ln_codigo_bodega:=1;
        lv_tipo_documento:='04';
       PK_COMPRAS.P_INGRESOS_OTROS_ING_ENG_CAB(1,--PN_CODIGO_EMPRESA      IN  NUMBER,
                                               PN_CODIGO_SUCURSAL,--      IN  NUMBER,
                                               1,--PN_CODIGO_AGENCIA      IN  NUMBER,
                                               PN_CODIGO_USUARIO,--       IN  NUMBER,
                                               lv_codigo_documento,-- PV_CODIGO_DOCUMENTO     IN OUT VARCHAR2,
                                               PN_CODIGO_MOVIMIENTO,-- PV_DESCRIPCION
                                               lv_tipo_documento,--PV_TIPO_DOCUMENTO      IN  VARCHAR2,
                                               trunc(sysdate),--PV_FECHA                  IN  DATE,
                                               ln_codigo_bodega,--PN_CODIGO_BODEGA        IN  NUMBER,
                                               0,--PN_VALOR_IVA            IN  NUMBER,
                                               0,--PN_VALOR_SIN_IVA        IN  NUMBER,
                                               12,--PN_PORC_IVA            IN  NUMBER,
                                               0,--PN_COSTO_IVA            IN  NUMBER,
                                               'Se registra el premio para el socio(a):' || PN_CODIGO_SOCIO||' '||f_nombre_socio(PN_CODIGO_SOCIO), --PV_MOTIVO  IN  VARCHAR2,
                                               'N',--PV_ESTADO               IN  VARCHAR2,
                                               0,--PN_TOTAL_INGRESO          IN  NUMBER,
                                               'I',--PV_TIPO                 IN  VARCHAR2
                                               PN_CODIGO_SUCURSAL,
                                               'SERVER',
                                               PV_ERROR);
      if PV_ERROR is not null then
        return;
      end if;
      
      exception when others then
        PV_ERROR:='Error al momento de guardar la cabecera del ingreso...' || sqlerrm;
        return;
      end;
      
      begin
        PK_COMPRAS.P_INGRESOS_OTROS_ING_ENG_DET(1,--PN_CODIGO_EMPRESA    IN NUMBER,
                                                PN_CODIGO_SUC_RETIRA,--  IN NUMBER,
                                                1,--PN_CODIGO_AGENCIA    IN NUMBER,
                                                PN_CODIGO_USUARIO,--     IN NUMBER,
                                                lv_codigo_documento,--PV_CODIGO_DOCUMENTO  IN VARCHAR2,
                                                ln_codigo_bodega,--PN_CODIGO_BODEGA     IN NUMBER,
                                                PV_PROD_CODIGO,--PV_CODIGO_PRODUCTO     IN VARCHAR2,
                                                PN_CANTIDAD,--PN_CANTIDAD               IN NUMBER,
                                                0,--PV_IVA               IN VARCHAR2,
                                                0,--PN_COSTO             IN NUMBER,
                                                lv_tipo_documento,--PV_TIPO_DOCUMENTO    IN VARCHAR2,
                                                1,--PN_TOTAL_REGISTRO    IN NUMBER,
                                                '.',--PV_CUE_CODIGO      IN VARCHAR2,
                                                trunc(sysdate),--PD_FECHA  IN DATE,
                                                'N',--PV_ESTADO            IN VARCHAR2,
                                                'I',--PV_TIPO              IN VARCHAR2
                                                PV_ERROR);
        if PV_ERROR is not null then
           return;
        end if;                                        
      exception when others then
        PV_ERROR:='Error al momento de guardar el detalle del ingreso...' || sqlerrm;
        return;
      end; 
    END IF;

EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Error al ejecutar el control de la bandeja...' || sqlerrm;        
END P_ENTREGA_PREMIO_CONTROL;


/*----- DECLARACION DEL PROCEDIMIENTO <<P_LST_PREMIO_FOTO>>: RECUPERA LOS DATOS DE LA ENTREGA DEL PREMIO -----*/
PROCEDURE P_LST_PREMIO_FOTO(PN_CODIGO_MOVIMIENTO   IN NUMBER,
                              PV_ERROR             OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                              C_CONSULTA           OUT ref_cursor);

/*----- CUERPO DEL PROCEDIMIENTO <<P_LST_PREMIO_FOTO>>: RECUPERA LOS DATOS DE LA ENTREGA DEL PREMIO -----*/                               
PROCEDURE P_LST_PREMIO_FOTO(PN_CODIGO_MOVIMIENTO   IN NUMBER,
                              PV_ERROR             OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                              C_CONSULTA           OUT ref_cursor)                                                              
IS  
BEGIN
     OPEN C_CONSULTA for
        SELECT mbp.*, cc.DESCRIPCION calificacion, f_nombre_socio(mbp.codigo_socio) socio 
        FROM MNF_BANDEJA_PREMIOS mbp
        INNER JOIN CONF_CALIFICACIONES cc ON 
            cc.CODIGO_CALIFICACION  = mbp.CODIGO_CALIFICACION 
        AND cc.CODIGO_PRODUCTO = 100
        WHERE mbp.CODIGO_MOVIMIENTO=PN_CODIGO_MOVIMIENTO
        AND mbp.ESTADO='D'
        AND mbp.FHASTA=to_date('31-12-2999','dd-mm-yyyy'); 
EXCEPTION WHEN OTHERS THEN
    Pv_Error:=sqlerrm;
END P_LST_PREMIO_FOTO;


prompt Done. 
spool off