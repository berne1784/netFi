/*------------------------------------------------------------------------------------------------------------------------
                                     CABECERA PROYECTO ISD-IVA
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.isd_conf_base_imponible (
    bimp_periodo       NUMBER(4) NOT NULL,
    bimp_monto         NUMBER(8, 2) NOT NULL,
    bimp_fecha_sistema TIMESTAMP NOT NULL
);

ALTER TABLE coopcrea.isd_conf_base_imponible ADD CONSTRAINT pk_base_imponible PRIMARY KEY ( bimp_periodo );

/*------------------------------------------------------------------------------------------------------------------------
                                      TASAS DE RETENCION ISD
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.isd_conf_base_imponible_porcentaje_retencion (
    pret_id                   NUMBER NOT NULL,
    pret_periodo              NUMBER(4) NOT NULL,
    pret_periodo_fiscal_desde DATE NOT NULL,
    pret_periodo_fiscal_hasta DATE NOT NULL,
    pret_valor_retencion      NUMBER(4, 2) NOT NULL
);

--Constraints
ALTER TABLE coopcrea.isd_conf_base_imponible_porcentaje_retencion ADD CONSTRAINT pk_porcentaje_retenciones PRIMARY KEY ( pret_id, pret_periodo, pret_valor_retencion );

ALTER TABLE coopcrea.isd_conf_base_imponible_porcentaje_retencion ADD CONSTRAINT fk_porcentaje_retenciones_base_imponible FOREIGN KEY ( pret_periodo ) REFERENCES coopcrea.isd_conf_base_imponible ( bimp_periodo );

/*------------------------------------------------------------------------------------------------------------------------
                                        HISTORICO CALCULO ISD POR SOCIO
*------------------------------------------------------------------------------------------------------------------------*/
---Secuencia
CREATE SEQUENCE coopcrea.seq_isd_capta_socios_historico INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

CREATE TABLE coopcrea.isd_capta_socios_historico (
    isoc_id_isd_capta          NUMBER DEFAULT coopcrea.seq_isd_capta_socios_historico.nextval NOT NULL,
    isoc_periodo               NUMBER(4) NOT NULL,
    isoc_mes                   NUMBER(2) NOT NULL,
    isoc_codigo_socio          NUMBER NOT NULL,
    isoc_codigo_empresa        NUMBER NOT NULL,
    isoc_id_transaccion        VARCHAR2(50) NOT NULL,
    isoc_numero_identificacion VARCHAR2(13) NOT NULL,
    isoc_tarjeta               VARCHAR2(25) NOT NULL,
    isoc_comercio              VARCHAR2(300),
    isoc_cuenta                VARCHAR2(50),
    isoc_fecha_corte           DATE NOT NULL,
    isoc_monto_actual          NUMBER(16, 2) NOT NULL,
    isoc_valor                 NUMBER(16, 2) NOT NULL,
    isoc_rubro_pagar           NUMBER(16, 2) NOT NULL,
    isoc_fecha_sistema         TIMESTAMP DEFAULT systimestamp NOT NULL,
    isoc_fecha_transaccion     DATE NOT NULL,
    isoc_tipo_producto         VARCHAR2(4) NOT NULL,
    isoc_numero_movimiento     NUMBER(16, 2) NOT NULL
);
--Comentarios
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_id_isd_capta IS 'Identificador historico capta isd socios';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_periodo IS 'Indica el perido fiscal';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_mes IS 'Mes del periodo en el que se realiza el calculo del ISD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_codigo_socio IS 'Codigo del socio';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_codigo_empresa IS 'Codigo de empresa';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_id_transaccion IS 'Identificador de la transaccion en TC y TD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_numero_identificacion IS 'Numero de cedula del socio';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_tarjeta IS 'Identificador de la tarjeta';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_comercio IS 'Nombre del comercio donde se efectuo la compra';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_cuenta IS 'Numero de cuenta del socio atado a la tarjeta';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_fecha_corte IS 'Fecha, ultimo dia del mes en el que se ejecuta el Batch';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_monto_actual IS 'Monto total hasta la fecha que se realiza el calculo del ISD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_valor IS 'Valor por el cual se realizar el calculo del ISD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_rubro_pagar IS 'Rubro a pagar del ISD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_fecha_transaccion IS 'Fecha en la que realizo la transaccion de la tarjeta';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_tipo_producto IS 'Indica si el rubro del ISD pertenece a la Tarjeta de Credito o Debito';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico.isoc_numero_movimiento IS 'Numero de movimiento generado en la COOPERATIVA';

--Constraints
ALTER TABLE coopcrea.isd_capta_socios_historico ADD CONSTRAINT pk_isd_socios PRIMARY KEY ( isoc_id_isd_capta, isoc_id_transaccion );
ALTER TABLE coopcrea.isd_capta_socios_historico ADD CONSTRAINT ck_isoc_mes CHECK ( isoc_mes IN ( 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 ) );
ALTER TABLE coopcrea.isd_capta_socios_historico ADD CONSTRAINT ck_tipo_producto CHECK ( isoc_tipo_producto IN ( 'TC', 'TD' ) );
--ALTER TABLE coopcrea.isd_capta_socios_historico ADD CONSTRAINT fk_isd_socios FOREIGN KEY ( isoc_codigo_socio, isoc_codigo_empresa ) REFERENCES coopcrea.socios ( codigo_socio, codigo_empresa );

/*------------------------------------------------------------------------------------------------------------------------
                                        HISTORICO CALCULO ISD POR SOCIO (ERROR)
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.isd_capta_socios_historico_error (
    id_isd_capta_error    NUMBER
        GENERATED ALWAYS AS IDENTITY
    NOT NULL,
    periodo               NUMBER(4) NOT NULL,
    mes                   NUMBER(2) NOT NULL,
    codigo_socio          NUMBER NOT NULL,
    id_transaccion        VARCHAR2(50) NOT NULL,
    numero_identificacion VARCHAR2(13) NOT NULL,
    tarjeta               VARCHAR2(25) NOT NULL,
    comercio              VARCHAR2(300),
    cuenta                VARCHAR2(50),
    fecha_corte           DATE NOT NULL,
    monto_actual          NUMBER(16, 2) NOT NULL,
    valor                 NUMBER(16, 2) NOT NULL,
    rubro_pagar           NUMBER(16, 2) NOT NULL,
    fecha_sistema         TIMESTAMP DEFAULT systimestamp NOT NULL,
    fecha_transaccion     DATE NOT NULL,
    tipo_tarjeta          VARCHAR2(4) NOT NULL,
    descripcion_error     CLOB NOT NULL
);

--Comentarios
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.id_isd_capta_error IS 'Identificador de los rubros que no se pudieron cobrar';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.periodo IS 'Indica el perido fiscal';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.mes IS 'Mes del periodo en el que se realiza el calculo del ISD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.codigo_socio IS 'Codigo del socio';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.id_transaccion IS 'Identificador de la transaccion en TC y TD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.numero_identificacion IS 'Numero de cedula del socio';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.tarjeta IS 'Identificador de la tarjeta';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.comercio IS 'Nombre del comercio donde se efectuo la compra';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.cuenta IS 'Numero de cuenta del socio atado a la tarjeta';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.fecha_corte IS 'Fecha, ultimo dia del mes en el que se ejecuta el Batch';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.monto_actual IS 'Monto total hasta la fecha que se realiza el calculo del ISD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.valor IS 'Valor por el cual se realizar el calculo del ISD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.rubro_pagar IS 'Rubro a pagar del ISD';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.fecha_transaccion IS 'Fecha en la que realizo la transaccion de la tarjeta';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.tipo_tarjeta IS 'Indica si el rubro del ISD pertenece a la Tarjeta de Credito o Debito';
COMMENT ON COLUMN coopcrea.isd_capta_socios_historico_error.descripcion_error IS 'Descripcion del error del porque no se pudo debitar el rubro del ISD';

--Constraints
ALTER TABLE coopcrea.isd_capta_socios_historico_error ADD CONSTRAINT pk_isd_historico_error PRIMARY KEY ( id_isd_capta_error, id_transaccion );
ALTER TABLE coopcrea.isd_capta_socios_historico_error ADD CONSTRAINT ck_mes CHECK ( mes IN ( 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 ) );
ALTER TABLE coopcrea.isd_capta_socios_historico_error ADD CONSTRAINT ck_tipo_tarjeta CHECK ( tipo_tarjeta IN ( 'TC', 'TD' ) );

/*------------------------------------------------------------------------------------------------------------------------
                                        AUDITORIA BATCH ISD
*------------------------------------------------------------------------------------------------------------------------*/
---Secuencia
CREATE SEQUENCE coopcrea.seq_isd_auditoria_batch INCREMENT BY 1 START WITH 1 MINVALUE 1 MAXVALUE 99999999999999 NOCYCLE CACHE 20 NOORDER;

---Tabla
CREATE TABLE coopcrea.isd_auditoria_batch (
    abat_id                    NUMBER DEFAULT coopcrea.seq_isd_auditoria_batch.nextval NOT NULL,
    abat_periodo               NUMBER(4) NOT NULL,
    abat_mes                   NUMBER(2) NOT NULL,
    abat_codigo_socio          NUMBER NOT NULL,
    abat_codigo_empresa        NUMBER NOT NULL,
    abat_numero_identificacion VARCHAR2(13) NOT NULL,
    abat_tarjeta               VARCHAR2(25),
    abat_mensaje               VARCHAR2(3000),
    abat_fecha_sistema         TIMESTAMP DEFAULT systimestamp NOT NULL,
    abat_tipo_producto         VARCHAR2(4) NOT NULL,
    abat_total_tc              NUMBER(16, 2),
    abat_total_td              NUMBER(16, 2),
    abat_fecha_inicio          DATE NOT NULL
);

--Comentarios
COMMENT ON COLUMN coopcrea.isd_auditoria_batch.abat_id IS 'Identificador auditoria batch ISD';
COMMENT ON COLUMN coopcrea.isd_auditoria_batch.abat_periodo IS 'Indica el perido fiscal';
COMMENT ON COLUMN coopcrea.isd_auditoria_batch.abat_mes IS 'Mes del periodo en el que se realiza el calculo del ISD';
COMMENT ON COLUMN coopcrea.isd_auditoria_batch.abat_mensaje IS 'Mensaje informativo cuando se ejecuta el batch';
COMMENT ON COLUMN coopcrea.isd_auditoria_batch.abat_tipo_producto IS 'Indica si el rubro del ISD pertenece a la Tarjeta de Credito o Debito';
COMMENT ON COLUMN coopcrea.isd_auditoria_batch.abat_fecha_inicio IS 'Fecha que indica el inicio de la ejecucion del Batch';

--Constraints
ALTER TABLE coopcrea.isd_auditoria_batch ADD CONSTRAINT pk_isd_auditoria_batch PRIMARY KEY ( abat_id );
ALTER TABLE coopcrea.isd_auditoria_batch ADD CONSTRAINT ck_abat_mes CHECK ( abat_mes IN ( 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 ) );
ALTER TABLE coopcrea.isd_auditoria_batch ADD CONSTRAINT ck_abat_tipo_producto CHECK ( abat_tipo_producto IN ( 'TC', 'TD', 'ND' ) );
