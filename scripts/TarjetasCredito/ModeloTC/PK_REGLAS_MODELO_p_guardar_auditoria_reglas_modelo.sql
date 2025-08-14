 --===========================================================================
  --===========================================================================
    PROCEDURE p_guardar_auditoria_reglas_modelo (
        pn_codigo_socio         IN NUMBER,
        pn_codigo_empresa       IN NUMBER,
        pn_codigo_producto      IN NUMBER,
        pn_codigo_requisito     IN NUMBER,
        pv_parametros           IN VARCHAR2,--Parametros de entrada para validar la regla
        pv_descripcion_regla    IN VARCHAR2,
        pv_cumple_regla         IN VARCHAR2,
        pv_respuesta_regla      IN CLOB,
        pn_codigo_canal         IN NUMBER,
        pv_error                OUT VARCHAR2,
        pn_id_consulta          IN NUMBER,
        pv_identificacion_socio IN VARCHAR2 DEFAULT NULL,
        pv_codigo_referencia    IN VARCHAR2 DEFAULT NULL,
        pn_cumple_requisitos    IN NUMBER DEFAULT 0,
        pn_codigo_suc_usuario   IN NUMBER DEFAULT 0,
        pv_modulo               IN VARCHAR DEFAULT NULL,
        pn_contador             IN NUMBER DEFAULT 0
    ) IS
        ln_existe_sol_modelo NUMBER := 0;
    BEGIN
        INSERT INTO coopcrea.analisis_auditoria_reglas_modelo (
            codigo_socio,
            id_consulta,
            identificacion_socio,
            codigo_referencia,
            codigo_empresa,
            codigo_producto,
            fecha_hora,
            codigo_requisito,
            parametros,
            descripcion_regla,
            cumple_regla,
            respuesta_regla,
            codigo_canal
        ) VALUES (
            pn_codigo_socio,
            pn_id_consulta,
            pv_identificacion_socio,
            pv_codigo_referencia,
            pn_codigo_empresa,
            pn_codigo_producto,
            sysdate,
            pn_codigo_requisito,
            pv_parametros,
            pv_descripcion_regla,
            pv_cumple_regla,
            pv_respuesta_regla,
            pn_codigo_canal
        );
       
       	---0=No cumple, 1=Si cumple
        IF
            pn_cumple_requisitos = 0
            AND pv_modulo = 'R'
        THEN
            IF pn_contador = 1 THEN
                INSERT INTO coopcrea.tc_solicitud_modelo (
                    tsolm_codigo_socio,
                    tsolm_codigo_empresa,
                    tsolm_estado,
                    tsolm_fecha_solicitud,
                    tsolm_codigo_canal,
                    tsolm_id_sucursal,
                    tsolm_estado_solicitud,
                    tsolm_tipo_solicitud
                ) VALUES (
                    pn_codigo_socio,
                    pn_codigo_empresa,
                    'NM',
                    sysdate,
                    pn_codigo_canal,
                    pn_codigo_suc_usuario,
                    'X',
                    'M'
                );

            END IF;

        END IF;
	   
	   --Valida Politicas
        IF
            pn_cumple_requisitos = 0
            AND pv_modulo = 'P'
        THEN
            BEGIN
                SELECT
                    COUNT(*)
                INTO ln_existe_sol_modelo
                FROM
                    coopcrea.tc_solicitud_modelo
                WHERE
                        tsolm_codigo_socio = pn_codigo_socio
                    AND tsolm_estado = 'NM'
                    AND tsolm_estado_solicitud = 'X'
                    AND trunc(tsolm_fecha_solicitud) = trunc(sysdate);

            EXCEPTION
                WHEN OTHERS THEN
                    ln_existe_sol_modelo := 0;
            END;

            IF ln_existe_sol_modelo = 0 THEN
                IF pn_contador = 1 THEN
                    INSERT INTO coopcrea.tc_solicitud_modelo (
                        tsolm_codigo_socio,
                        tsolm_codigo_empresa,
                        tsolm_estado,
                        tsolm_fecha_solicitud,
                        tsolm_codigo_canal,
                        tsolm_id_sucursal,
                        tsolm_estado_solicitud,
                        tsolm_tipo_solicitud
                    ) VALUES (
                        pn_codigo_socio,
                        pn_codigo_empresa,
                        'NM',
                        sysdate,
                        pn_codigo_canal,
                        pn_codigo_suc_usuario,
                        'X',
                        'M'
                    );

                END IF;

            END IF;

        END IF;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'ERROR GENERAL - GUARDAR AUDITORIA REGLAS DE NEGOCIO.. ' || sqlerrm;
    END p_guardar_auditoria_reglas_modelo;