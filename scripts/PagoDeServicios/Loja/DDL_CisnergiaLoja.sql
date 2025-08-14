--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 11-AGOSTO-2022
-- Descripcion: Se crea tablas para el pago de Cisnergia Loja
--------------------------------------------------------------------------------

--===============================================================================================================================================
--
-- se edita la tabla agregando codigos para hacer las conciliaciones, cierres y anulaciones
--
--===============================================================================================================================================

ALTER TABLE MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR ADD CODIGO_CONCILIACION VARCHAR2(10) NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR.CODIGO_CONCILIACION IS 'Codigo que se utiliza en le extreme mediator para realizar la conciliacion';

ALTER TABLE MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR ADD TIPO_SERVICIO_CONCILIACION VARCHAR2(10) NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR.TIPO_SERVICIO_CONCILIACION IS 'Tipo de servicio que se utiliza en le extreme mediator para realizar la conciliacion';

ALTER TABLE MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR ADD CODIGO_CIERRE VARCHAR2(10) NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR.CODIGO_CIERRE IS 'Codigo que se utiliza en le extreme mediator para realizar el cierre de caja';

ALTER TABLE MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR ADD TIPO_SERVICIO_CIERRE VARCHAR2(10) NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR.TIPO_SERVICIO_CIERRE IS 'Tipo de servicio que se utiliza en le extreme mediator para realizar el cierre de caja';

ALTER TABLE MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR ADD CODIGO_ANULACION_CAJA VARCHAR2(10) NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR.CODIGO_ANULACION_CAJA IS 'Codigo que se utiliza en le extreme mediator para realizar la anulacion de caja';

ALTER TABLE MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR ADD TIPO_SERVICIO_ANULACION_CAJA VARCHAR2(10) NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR.TIPO_SERVICIO_ANULACION_CAJA IS 'Tipo de servicio que se utiliza en le extreme mediator para realizar la anulacion de caja';

ALTER TABLE MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR ADD PROCEDURE_CIERRE VARCHAR2(100) NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_CODIGOS_MEDIATOR.PROCEDURE_CIERRE IS 'Nombre del procedimiento para el cierre de caja';


--===============================================================================================================================================
--
-- se edita la tabla agregando 0 o 1 para saber si se hace o no un cierre de caja o anulacion de caja
--
--===============================================================================================================================================

ALTER TABLE MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD ADD ANULACION_CAJA VARCHAR2(1) DEFAULT 0 NOT NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD.ANULACION_CAJA IS 'Campo para verificar si hay o no anulacion de caja';

ALTER TABLE MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD ADD CIERRE_CAJA_M VARCHAR2(10) DEFAULT 0 NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD.CIERRE_CAJA_M IS 'Campo para saber si se hace el cierre de caja manual';

--===============================================================================================================================================
--
-- se edita una nueva columna para la resolucion solicitud pedida por el area de operaciones
--
--===============================================================================================================================================


ALTER TABLE MDT_PAGOSERVICIOS.MDT_SRP_RUBROS ADD RESOLUCION_JPRM VARCHAR2(1) DEFAULT 0 NOT NULL;
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SRP_RUBROS.RESOLUCION_JPRM IS 'Normativa para no cobrar x rubros cuando el valor sea mayor a $76';

--===============================================================================================================================================
--
-- se edita columnas para conciliaciones y cierres de caja cisnergia. 
--
--===============================================================================================================================================

alter table mdt_pagoservicios.mdt_conciliacion_recaudacion modify tipo_registro varchar2(4);
alter table mdt_pagoservicios.mdt_conciliacion_recaudacion modify tipo_proceso varchar2(4);
alter table mdt_pagoservicios.mdt_conciliacion_recaudacion add oficina_interna varchar2(5);
alter table mdt_pagoservicios.mdt_conciliacion_recaudacion add caja_interna varchar2(5);
alter table mdt_pagoservicios.mdt_conciliacion_det modify OBLIGACION_CLIENTE varchar2(40);
alter table mdt_pagoservicios.mdt_conciliacion_det add codigo_ip number;

--===============================================================================================================================================
--
-- Se crea tabla para insertar el totolizado del día considerando las fechas de feriados y fines de semana
--
--===============================================================================================================================================

CREATE TABLE "MDT_PAGOSERVICIOS"."MDT_RECAUDACION_FINSEMANA_FERIADO" 
   (	"TOTAL_RUBROS" NUMBER(16,2), 
	"CODIGO_IP" NUMBER, 
	"DIAHORA" VARCHAR2(30)
   ) ;
   
--===============================================================================================================================================
--
-- Se crea secuencia de pagos para cisnergia loja
--
--===============================================================================================================================================
   
   CREATE SEQUENCE  "MDT_PAGOSERVICIOS"."SEQ_MDT_PAGO_CISNERGIA_LOJA"  MINVALUE 1 MAXVALUE 9999999999 INCREMENT BY 1 START WITH 1 CACHE 20 NOORDER  NOCYCLE  NOKEEP  NOSCALE  GLOBAL ;