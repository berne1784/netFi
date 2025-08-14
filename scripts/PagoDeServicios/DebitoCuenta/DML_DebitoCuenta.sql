--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 15-SEPTIEMBRE-2022
-- Descripcion: Se crea insert para el pago de BanRed
--------------------------------------------------------------------------------

UPDATE MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION
SET TIPO_PAGO ='E'
WHERE CANAL ='2';

UPDATE MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION
SET TIPO_PAGO ='D'
WHERE CANAL IN ('4','5');

UPDATE MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION 
SET CODIGO_USUARIO_DEBITO = CODIGO_USUARIO;
