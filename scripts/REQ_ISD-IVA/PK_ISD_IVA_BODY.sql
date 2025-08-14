CREATE OR REPLACE PACKAGE BODY coopcrea.pk_isd_iva AS
  -- Author  : ADRIAN CARCHIPULLA
  -- Paquete que contiene los procedimientos referente al ISD e IVA
  -- Created : 06-12-2023
  
  --=====================================================================================
  --=====================================================================================
  /*******************************************************************/
  /*              GRABA LA TRANSACCION Y GENERA EL MOVIMIENTO        */
  /*******************************************************************/
    PROCEDURE p_genera_trx_isd (
        pn_codigoempresa       IN NUMBER,
        pn_actividadfinanciera IN NUMBER,
        pn_tipocliente         IN NUMBER,
        pn_producto            IN NUMBER,
        pn_moneda              IN NUMBER,
        pn_codigoconcepto      IN NUMBER,
        pv_cuenta              IN VARCHAR2,
        pv_cedula              IN VARCHAR2,
        pn_codigotrx           IN NUMBER,
        pv_numerocmpte         IN VARCHAR2,
        pn_valorefectivo       IN NUMBER,
        pn_valorcheque         IN NUMBER,
        pv_observaciones       IN VARCHAR2,
        pn_codigosucursal      IN NUMBER,
        pn_codigoagencia       IN NUMBER,
        pv_maquina             IN VARCHAR2,
        pn_codigousuario       IN NUMBER,
        pn_numerotrx           OUT NUMBER,
        pv_codigoerror         OUT VARCHAR2,
        pn_sucursalsocio       IN NUMBER,
        pn_gennum              IN NUMBER--0 genera cualquier otro no
    ) IS

        ln_numerotrx     NUMBER := 0;
        lv_debitocredito VARCHAR2(1);
        ln_signo         NUMBER;
        lv_abreviado     VARCHAR2(15);
        lv_afectacaja    VARCHAR2(1);
        lv_contabiliza   VARCHAR2(1);
        lv_error         VARCHAR2(500);
    BEGIN
        IF pn_gennum = 0 THEN
            ln_numerotrx := coopcrea.secuencia3.nextval;
            IF ln_numerotrx = 0 THEN
                pv_codigoerror := 'Atencion. No existe registro de secuencias ...';
                RETURN;
            END IF;
        ELSE
            ln_numerotrx := pn_gennum;
        END IF;

        pn_numerotrx := ln_numerotrx;
        dbms_output.put_line('secuencia ok');
        BEGIN
            SELECT
                deb_cre,
                decode(deb_cre, 'C', 1, - 1)
            INTO
                lv_debitocredito,
                ln_signo
            FROM
                coopcrea.conf_transacciones_tn
            WHERE
                    codigo_empresa = pn_codigoempresa
                AND codigo_moneda = pn_moneda
                AND codigo_producto = pn_producto
                AND codigo_act_financiera = pn_actividadfinanciera
                AND codigo_tipo_cli = pn_tipocliente
                AND codigo_transaccion = pn_codigotrx;

        EXCEPTION
            WHEN no_data_found THEN
                pv_codigoerror := 'Atencion. No existe el Tipo de Transaccion ...';
                RETURN;
        END;

        dbms_output.put_line('con trx ok');
        BEGIN
            SELECT
                abreviado,
                afecta_caja,
                contabiliza
            INTO
                lv_abreviado,
                lv_afectacaja,
                lv_contabiliza
            FROM
                coopcrea.conf_codigo_conceptos_tran_tn
            WHERE
                    codigo_empresa = pn_codigoempresa
                AND codigo_moneda = pn_moneda
                AND codigo_producto = pn_producto
                AND codigo_act_financiera = pn_actividadfinanciera
                AND codigo_tipo_cli = pn_tipocliente
                AND codigo_transaccion = pn_codigotrx
                AND codigo_concepto = pn_codigoconcepto;

        EXCEPTION
            WHEN no_data_found THEN
                pv_codigoerror := 'Atencion. No existe el Concepto ...';
                RETURN;
        END;

        dbms_output.put_line('conceptos trx ok');
        coopcrea.pk_genera_movimientos.p_transaccion(pn_codigoempresa, 
                                                    pn_actividadfinanciera, 
                                                    pn_tipocliente, 
                                                    pn_producto, 
                                                    pn_moneda,
                                                    pn_codigoconcepto,--:bl_caja.codigo_concepto
                                                    pv_cuenta, 
                                                    pv_cedula, 
                                                    pn_codigotrx,--:bl_caja.codigo_transaccion
                                                    pv_numerocmpte,
                                                    pn_valorefectivo,--Efectivo
                                                    pn_valorcheque,--Cheque
                                                    pv_observaciones, 
                                                    pn_codigosucursal, 
                                                    pn_codigoagencia,
                                                    pv_maquina, 
                                                    pn_codigousuario,
                                                    pn_sucursalsocio,-- REVISAR :global.codigo_sucursal_socio,
                                                    NULL, --cuenta contable
                                                    pn_numerotrx,
                                                    lv_error);

        IF lv_error IS NOT NULL THEN
            pv_codigoerror := 'Error al generar el movimiento desde pk_isd_iva.p_genera_trx_isd. ' || lv_error;
            RETURN;
        END IF;

    END p_genera_trx_isd;

END pk_isd_iva;