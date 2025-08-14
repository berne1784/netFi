
--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 19-SEPTIEMBRE-2022
-- Descripcion: Se modifica dos campos para grabar informacion de los pagos con debito a la cuenta
--------------------------------------------------------------------------------


ALTER TABLE MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION ADD CODIGO_USUARIO_DEBITO NUMBER NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION.CODIGO_USUARIO_DEBITO IS 'Codigo de usuario que hace el debito a la cuenta desde ventanilla';
ALTER TABLE MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION ADD TIPO_PAGO VARCHAR2(1) NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION.TIPO_PAGO IS 'Tipo de pago (D) por debito a la cuenta (E) efectivo';
ALTER TABLE MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION ADD CUENTA_DEBITO NUMBER NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION.CUENTA_DEBITO IS 'Cuenta donde se realiza el debito del socio';