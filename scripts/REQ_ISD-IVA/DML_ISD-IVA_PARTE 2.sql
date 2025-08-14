/**
 * Parametrizacion para periodos 2025-2026-2027
 * Ajustes a las tablas
 * Parametrizacion del sistema con parametros iniciales para ejecucion del BATCH ISD
 * Fecha: 27-02-2025
 * /
/*------------------------------------------------------------------------------------------------------------------------
                                     PARAMETRIZACION PARA PERIODOS 2025-2026-2027
*------------------------------------------------------------------------------------------------------------------------*/
---Base imponible por periodo fiscal
INSERT INTO coopcrea.isd_conf_base_imponible (
    bimp_periodo,
    bimp_monto,
    bimp_fecha_sistema
) VALUES (
    2025,
    5188.26,
    systimestamp
);

INSERT INTO coopcrea.isd_conf_base_imponible (
    bimp_periodo,
    bimp_monto,
    bimp_fecha_sistema
) VALUES (
    2026,
    5188.26,
    systimestamp
);

INSERT INTO coopcrea.isd_conf_base_imponible (
    bimp_periodo,
    bimp_monto,
    bimp_fecha_sistema
) VALUES (
    2027,
    5188.26,
    systimestamp
);


-----Valor porcentaje retencion
INSERT INTO coopcrea.isd_conf_base_imponible_porcentaje_retencion (
    pret_id,
    pret_periodo,
    pret_periodo_fiscal_desde,
    pret_periodo_fiscal_hasta,
    pret_valor_retencion
) VALUES (
    5,
    2025,
    TO_DATE('01/01/2025', 'dd/mm/yyyy'),
    TO_DATE('31/12/2025', 'dd/mm/yyyy'),
    2.50
);

INSERT INTO coopcrea.isd_conf_base_imponible_porcentaje_retencion (
    pret_id,
    pret_periodo,
    pret_periodo_fiscal_desde,
    pret_periodo_fiscal_hasta,
    pret_valor_retencion
) VALUES (
    6,
    2026,
    TO_DATE('01/01/2026', 'dd/mm/yyyy'),
    TO_DATE('31/12/2026', 'dd/mm/yyyy'),
    2.50
);

INSERT INTO coopcrea.isd_conf_base_imponible_porcentaje_retencion (
    pret_id,
    pret_periodo,
    pret_periodo_fiscal_desde,
    pret_periodo_fiscal_hasta,
    pret_valor_retencion
) VALUES (
    7,
    2027,
    TO_DATE('01/01/2027', 'dd/mm/yyyy'),
    TO_DATE('31/12/2027', 'dd/mm/yyyy'),
    2.50
);

/*------------------------------------------------------------------------------------------------------------------------
                                     PARAMETRIZACION DEL BATCH ISD-IVA
*------------------------------------------------------------------------------------------------------------------------*/

---Se registro BATCH_ID
INSERT INTO COOPCREA.BATCH_ID(CODIGO_BATCH_ID, DESCRIPCION) VALUES (3, 'BATCH CALCULO DE ISD-IVA');

--Se registra producto
INSERT INTO coopcrea.conf_productos (
    codigo_producto,
    descripcion,
    codigo_act_financiera,
    codigo_grupo,
    codigo_moneda,
    codigo_empresa,
    estado,
    codigo_equifax,
    color
) VALUES (
    117,
    'TARJETAS DEBITO Y CREDITO PARA CALCULO ISD-IVA',
    2,
    5,
    1,
    1,
    'A',
    NULL,
    NULL
);

---INSERT DE CABECERA BATCH
INSERT INTO coopcrea.conf_batch_cabecera (
    codigo_batch_cabecera,
    codigo_batch_id,
    codigo_empresa,
    codigo_moneda,
    codigo_act_financiera,
    codigo_producto,
    diames,
    mes,
    diasemana,
    anio,
    fecha_sistema,
    codigo_usuario,
    descripcion
) VALUES (
    3,
    3,
    1,
    1,
    2,
    117,
    'L',
    '*',
    '?',
    '*',
    SYSTIMESTAMP,
    3,
    'CONFIGURACION PARA EL BATCH DE ISD-IVA QUE SE EJECUTA CADA FIN DE MES'
);

---INSERT DETALLE BATCH
INSERT INTO coopcrea.conf_batch_detalle ( codigo_batch_cabecera, hora, minutos, segundos) VALUES ( 3, '13', '00', '00');

---INSERT CRON
INSERT INTO COOPCREA.CONF_CRON_BATCH (CODIGO_BATCH_ID, CRON, CODIGO_USUARIO) VALUES(3, '00 00 13 L * ? *', 3);


/*------------------------------------------------------------------------------------------------------------------------
                                     PARAMETRIZACION SISTEMA PARA ISD-IVA
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.conf_parametrizaciones_sistema (
    codigo_parametrizacion_sistema,
    fdesde,
    id_parametro_sistema,
    tipo,
    vtexto,
    vnumero,
    vfecha,
    fhasta,
    descripcion,
    codigo_canal,
    codigo_producto,
    codigo_empresa,
    codigo_moneda,
    codigo_act_financiera
) VALUES (
    101,
    systimestamp,
    'PARAMETROS_IDS_IVA',
    'T',
    'FINICIO=01/01/2024||FFINAL=31/12/2024||GENERAMOVIMIENTO=0||EJECUTABATCH=true',
    NULL,
    NULL,
    TO_DATE('31-12-2999', 'DD-MM-YYYY'),
    'Parametrizacion para ejecutar el batch de Calculo de ISD-IVA. Ambiente controlado',
    5,
    117,
    1,
    1,
    2
);

/*------------------------------------------------------------------------------------------------------------------------
                                     Alter tablas Historico ISD y Errores para guardar VALOR REAL CALCULO ISD
*------------------------------------------------------------------------------------------------------------------------*/
ALTER TABLE coopcrea.isd_capta_socios_historico ADD isoc_monto_base_calculo NUMBER(16, 2) DEFAULT 0;
ALTER TABLE coopcrea.isd_capta_socios_historico_error ADD monto_base_calculo NUMBER(16, 2) DEFAULT 0;

---Comentarios
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_monto_base_calculo IS 'Indica que es la base para aplicar el calculo del ISD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_valor IS 'Valor del consumo en el extranjero';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.monto_base_calculo IS 'Indica que es la base para aplicar el calculo del ISD';