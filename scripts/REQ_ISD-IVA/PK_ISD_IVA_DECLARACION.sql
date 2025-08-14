CREATE OR REPLACE PACKAGE coopcrea.pk_isd_iva AS
  -- Author  : ADRIAN CARCHIPULLA
  -- Created : 06-12-2023
    TYPE ref_cursor IS REF CURSOR;

  --=====================================================================================
  --=====================================================================================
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
    );

END pk_isd_iva;