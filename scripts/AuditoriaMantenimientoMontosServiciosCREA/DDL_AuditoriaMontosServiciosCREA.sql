-----------------------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 20-FEBRERO-2025
-- Descripcion: Auditoria para cambios en los montos de servicios contratados CREA
-----------------------------------------------------------------------------------------------

spool DDL_AuditoriaMontosServiciosCREA.log

/*--------------------------------------------------------------------------------------------------------------------------
                                    SE CREA LA TABLA coopcrea.audi_socios_servicios_contratados
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.audi_socios_servicios_contratados (
    codigo_auditoria   NUMBER
        GENERATED ALWAYS AS IDENTITY,
    fecha_solicitud    TIMESTAMP,
    codigo_socio       NUMBER,
    identificacion     VARCHAR2(13),
    agencia_solicitud  NUMBER(4),
    usuario_solicitud  VARCHAR2(4),
    codigo_servicio    NUMBER(4),
    usuario_aprobacion VARCHAR2(4),
    monto_anterior     NUMBER(16, 2),
    monto_solicitado   NUMBER(16, 2),
    accion             VARCHAR2(1),
    cabecera_detalle   VARCHAR2(20)
);
--Comentarios de la tabla
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.codigo_auditoria IS 'Codigo ID de la auditoria';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.fecha_solicitud IS 'Fecha y hora de la actualizacion del monto';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.codigo_socio IS 'Codigo del socio';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.identificacion IS 'Identificacion del socio';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.agencia_solicitud IS 'Codigo de agencia donde se realiza la actualizacion del monto';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.usuario_solicitud IS 'Codigo de usuario que realiza la solicitud del cambio de monto';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.codigo_servicio IS 'Codigo PK de la tabla coopcrea.conf_servicios_externos para FK';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.usuario_aprobacion IS 'Codigo usuario que realiza la aprobacion del cambio';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.monto_anterior IS 'Monto anterior';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.monto_solicitado IS 'Nuevo monto que solicita el socio';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.accion IS 'Accion del cambio. C=CREATE, R=READ, U=UPDATE, D=DELETE';
COMMENT ON COLUMN coopcrea.audi_socios_servicios_contratados.cabecera_detalle IS 'Indica si el valor fue cambiado en la tabla CABECERA o DETALLE';

--Add constraints
ALTER TABLE coopcrea.audi_socios_servicios_contratados ADD CONSTRAINT PK_audi_socios_servicios_contratados PRIMARY KEY (codigo_auditoria);

ALTER TABLE coopcrea.audi_socios_servicios_contratados ADD CONSTRAINT FK_audi_socios_servicios_CONF_SERVICIOS FOREIGN KEY ( codigo_servicio )REFERENCES coopcrea.CONF_SERVICIOS_EXTERNOS ( codigo_servicio );

ALTER TABLE coopcrea.audi_socios_servicios_contratados ADD CONSTRAINT chk_accion_valido CHECK (accion IN ('C', 'R', 'U', 'D'));

ALTER TABLE coopcrea.audi_socios_servicios_contratados ADD CONSTRAINT chk_cabecera_detalle CHECK (cabecera_detalle IN ('CABECERA', 'DETALLE'));


/*--------------------------------------------------------------------------------------------------------------------------
                                         Parametrizacion Reporte
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO COOPCREA.CONF_CONSULTAS_REPORTEADOR
(NOMBRE_REPORTE, CONSULTA_SQL, TITULO_REPORTE, CODIGO_GRUPO, ORDEN)
VALUES('REPORTE MANTENIMIENTO SERVICIOS COOPERATIVA', 
    'SELECT
            fecha_solicitud,
            codigo_socio,
            identificacion,
            coopcrea.f_nombre_socio(codigo_socio)                AS socio,
            upper(coopcrea.f_nombre_sucursal(agencia_solicitud)) AS agencia_solicitud,
            upper(coopcrea.f_nombre_usuario(usuario_solicitud))  AS usuario_solicitud,
            b.descripcion                                        AS cambio_solicitado,
            upper(coopcrea.f_nombre_usuario(usuario_aprobacion)) AS usuario_aprobacion,
            monto_anterior,
            monto_solicitado,
            a.cabecera_detalle,
            decode(a.accion, 'C', 'Nuevo', 'R','Select', 'U','Actualización','D','Eliminado') as accion
        FROM
                 coopcrea.audi_socios_servicios_contratados a
            INNER JOIN coopcrea.conf_servicios_externos b ON b.codigo_servicio = a.codigo_servicio
        WHERE
                trunc(fecha_solicitud) BETWEEN &fecha_ini& AND &fecha_fin&
        AND     agencia_solicitud >= &CodigoSucursal_Ini&
        AND     agencia_solicitud <= &CodigoSucursal_Fin&
        ORDER BY fecha_solicitud', 'REPORTE MANTENIMIENTO SERVICIOS COOPERATIVA'
    , '997', 4);

--Permisos de usuarios al nuevo reporte
INSERT INTO COOPCREA.CONF_PERMISOS_REPORTES (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES ('997', 4, 778);
INSERT INTO COOPCREA.CONF_PERMISOS_REPORTES (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES ('997', 4, 807);
INSERT INTO COOPCREA.CONF_PERMISOS_REPORTES (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES ('997', 4, 737);
INSERT INTO COOPCREA.CONF_PERMISOS_REPORTES (CODIGO_GRUPO, ORDEN, CODIGO_USUARIO) VALUES ('997', 4, 979);


COMMIT;
prompt Done. 
spool off