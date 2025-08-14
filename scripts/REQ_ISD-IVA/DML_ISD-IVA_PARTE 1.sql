/*------------------------------------------------------------------------------------------------------------------------
                                     INSERT CABECERA PROYECTO ISD-IVA
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.isd_conf_base_imponible (
    bimp_periodo,
    bimp_monto,
    bimp_fecha_sistema
) VALUES (
    2023,
    5109.79,
    systimestamp
);

INSERT INTO coopcrea.isd_conf_base_imponible (
    bimp_periodo,
    bimp_monto,
    bimp_fecha_sistema
) VALUES (
    2024,
    5109.79,
    systimestamp
);


/*------------------------------------------------------------------------------------------------------------------------
                                     INSERT TASAS DE RETENCION ISD
*------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.isd_conf_base_imponible_porcentaje_retencion (
    pret_id,
    pret_periodo,
    pret_periodo_fiscal_desde,
    pret_periodo_fiscal_hasta,
    pret_valor_retencion
) VALUES (
    1,
    2023,
    TO_DATE('01/01/2023', 'dd/mm/yyyy'),
    TO_DATE('31/01/2023', 'dd/mm/yyyy'),
    4
);

INSERT INTO coopcrea.isd_conf_base_imponible_porcentaje_retencion (
    pret_id,
    pret_periodo,
    pret_periodo_fiscal_desde,
    pret_periodo_fiscal_hasta,
    pret_valor_retencion
) VALUES (
    2,
    2023,
    TO_DATE('01/02/2023', 'dd/mm/yyyy'),
    TO_DATE('30/06/2023', 'dd/mm/yyyy'),
    3.75
);

INSERT INTO coopcrea.isd_conf_base_imponible_porcentaje_retencion (
    pret_id,
    pret_periodo,
    pret_periodo_fiscal_desde,
    pret_periodo_fiscal_hasta,
    pret_valor_retencion
) VALUES (
    3,
    2023,
    TO_DATE('01/07/2023', 'dd/mm/yyyy'),
    TO_DATE('31/12/2023', 'dd/mm/yyyy'),
    3.50
);

INSERT INTO coopcrea.isd_conf_base_imponible_porcentaje_retencion (
    pret_id,
    pret_periodo,
    pret_periodo_fiscal_desde,
    pret_periodo_fiscal_hasta,
    pret_valor_retencion
) VALUES (
    4,
    2024,
    TO_DATE('01/01/2024', 'dd/mm/yyyy'),
    TO_DATE('31/12/2024', 'dd/mm/yyyy'),
    3.50
);