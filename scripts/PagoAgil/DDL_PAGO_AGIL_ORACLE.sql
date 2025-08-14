
/************	Crear tabla de servicios de pago agil		**************/
create table mdt_pagoservicios.mdt_servicios_pago_agil(
    id_servicio number primary key,
    codigo_concepto number,
    descripcion_servicio varchar2(200),
    id_grupo_categoria number,
    id_servicio_empresa number,
    codigo_servicio_pago_agil number,
	estado number,
	SERVICIO_NOMBRE VARCHAR2(100), 
	PAGO_DIRECTO NUMBER(38,0) DEFAULT 0 NOT NULL ENABLE, 
    foreign key(id_servicio_empresa) references mdt_pagoservicios.lista_servicios_pagos(id));

CREATE SEQUENCE  "MDT_PAGOSERVICIOS"."SEQ_MDT_PAGO_AGIL"  MINVALUE 1 MAXVALUE 9999999999 INCREMENT BY 1 START WITH 1 CACHE 20 NOORDER  NOCYCLE  NOKEEP  NOSCALE  GLOBAL;

COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL.id_servicio IS 'Secuencia unico de la tabla y primary key';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL.codigo_concepto IS 'Codigo de rubro en caso que se realice por srp';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL.descripcion_servicio IS 'Descripcion servicio';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL.id_grupo_categoria IS 'Grupo a que pertenece el servicio, segun el grupo servicio';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL.id_servicio_empresa IS 'codigo de servicio a una empresa';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL.codigo_servicio_pago_agil IS 'codigo de servicio que pertenece en produccion';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL.estado IS 'Estado de servicio, 0 -deshabilitado, 1-habilitado';
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL.SERVICIO_NOMBRE IS 'Descripcion servicio para canal de ventanilla';              
COMMENT ON COLUMN MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL.PAGO_DIRECTO IS 'Si se tiene pago directo ya sea por Extreme o WS. 1(si) 0 (no)';


CREATE TABLE MDT_PAGOSERVICIOS.MDT_COMBO_TELEFONIA (	
	ID_COMBO NUMBER NOT NULL primary key,  
	VALOR NUMBER NOT NULL,
	PAQUETE VARCHAR2(100), 
	CODIGO VARCHAR2(20), 
	ESTADO NUMBER(1), 
	ID_SERVICIO_PAGO_AGIL NUMBER, 
	TIPO_SERVICIO VARCHAR2(1),
	 FOREIGN KEY (ID_SERVICIO_PAGO_AGIL)
	  REFERENCES MDT_PAGOSERVICIOS.MDT_SERVICIOS_PAGO_AGIL (ID_SERVICIO) ENABLE
   );