--------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 27-MAYO-2022
-- Descripcion: Auditoria para notificaciones MARI
---------------------------------------

spool DDL_MariAuditoriaCanales.log

/*--------------------------------------------------------------------------------------------------------------------------
                                    SE CREA LA TABLA coopcrea.conf_canal
*--------------------------------------------------------------------------------------------------------------------------*/

----TABLE DE ALMACENA LOS CANALES
CREATE TABLE coopcrea.conf_canal (
    codigo_canal      NUMBER NOT NULL,
    siglas_canal      VARCHAR2(5) NOT NULL,
    descripcion_canal VARCHAR2(20) NOT NULL
);

---PK TABLA COOPCREA.CONF_CANAL
ALTER TABLE coopcrea.conf_canal ADD CONSTRAINT pk_conf_canal PRIMARY KEY ( codigo_canal );

---COMENTARIOS COLUMNAS COOPCREA.CONF_CANAL
COMMENT ON COLUMN coopcrea.conf_canal.codigo_canal IS 'Codigo del canal';
COMMENT ON COLUMN coopcrea.conf_canal.siglas_canal IS 'Nombre corto del canal';
COMMENT ON COLUMN coopcrea.conf_canal.descripcion_canal IS 'Nombre completo del canal';


/*--------------------------------------------------------------------------------------------------------------------------
                                    SE CREA LA TABLA coopcrea.audi_mari_canales
*--------------------------------------------------------------------------------------------------------------------------*/

----Tabla de Auditoria para notificaciones con MARI
CREATE TABLE coopcrea.audi_mari_canales (
    codigo_mari_auditoria NUMBER NOT NULL,
    fecha_sistema         TIMESTAMP NOT NULL,
    codigo_canal          NUMBER NOT NULL,
    codigo_socio          NUMBER NOT NULL,
    numero_celular        VARCHAR2(10),
    codigo_empresa        NUMBER NOT NULL,
    solicitud             VARCHAR2(3000),
    respuesta             VARCHAR2(3000),
    plantilla             VARCHAR2(100),
    origen                VARCHAR2(100),
    estado                varchar2(2)
);

---PK TABLA COOPCREA.mari_auditoria_canales
ALTER TABLE coopcrea.audi_mari_canales ADD CONSTRAINT pk_mari_auditoria PRIMARY KEY ( codigo_mari_auditoria );

---FK TABLA COOPCREA.SOCIOS
ALTER TABLE coopcrea.audi_mari_canales ADD CONSTRAINT fk_mariauditoria_socios FOREIGN KEY ( codigo_socio, codigo_empresa )REFERENCES coopcrea.socios ( codigo_socio, codigo_empresa );

---Constraint para estados
ALTER TABLE coopcrea.audi_mari_canales  ADD CONSTRAINT CK_ESTADO_MARI CHECK (estado IN ('EN','NE','SD','DE'));

--Comentarios Columnas
COMMENT ON COLUMN coopcrea.audi_mari_canales.codigo_mari_auditoria IS 'Codigo unico de registro de la auditoria para notificaciones con Mari';
COMMENT ON COLUMN coopcrea.audi_mari_canales.fecha_sistema IS 'Fecha de registro';
COMMENT ON COLUMN coopcrea.audi_mari_canales.codigo_canal IS 'Codigo de canal desde donde se envio la notificacion';
COMMENT ON COLUMN coopcrea.audi_mari_canales.codigo_socio IS 'Codigo del socio';
COMMENT ON COLUMN coopcrea.audi_mari_canales.numero_celular IS 'Numero de celular del socio';
COMMENT ON COLUMN coopcrea.audi_mari_canales.codigo_empresa IS 'Codigo de empresa';
COMMENT ON COLUMN coopcrea.audi_mari_canales.solicitud IS 'JSON de solicitud para enviar la notificacion';
COMMENT ON COLUMN coopcrea.audi_mari_canales.respuesta IS 'JSON de respuesta luego de enviar la notificacion';
COMMENT ON COLUMN coopcrea.audi_mari_canales.plantilla IS 'Nombre de la plantilla que se utiliza para enviar la notificacion';
COMMENT ON COLUMN coopcrea.audi_mari_canales.origen IS 'Nombre del proceso desde donde se ejecuto el envio de la notificacion';
COMMENT ON COLUMN coopcrea.audi_mari_canales.estado IS 'Estados que tiene la auditoria. EN=Enviado, NE=No enviado, SD=Sin datos, DE=Datos erroneos';

COMMIT;
prompt Done. 
spool off