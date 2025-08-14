-----------------------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 05/08/2024
-- Descripcion: Creación de tablas para el requerimiento 3665 OLVIDO DE USUARIO Y CONTRASENA
-----------------------------------------------------------------------------------------------
/*------------------------------------------------------------------------------------------------------------------------
                            CREACION TABLA PARA REGISTRAR CLAVE TEMPORAL PJ
*------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.historial_clave_usuario_empresa (
    codigo_historial     NUMBER
        GENERATED ALWAYS AS IDENTITY,
    codigo_socio         NUMBER(13),
    codigo_socio_titular NUMBER(13),
    numero_id            VARCHAR2(13) NOT NULL,
    tipo_usuario         VARCHAR2(1),
    usuario              VARCHAR2(50) NOT NULL,
    clave                VARCHAR2(50) NOT NULL,
    es_temporal          NUMBER(1) NOT NULL,
    fdesde               TIMESTAMP DEFAULT systimestamp NOT NULL,
    fhasta               TIMESTAMP DEFAULT TO_DATE('31/12/2999', 'dd/mm/yyyy')
);

--------Comentarios
COMMENT ON COLUMN coopcrea.historial_clave_usuario_empresa.es_temporal IS 'Estatus de la clave. 1: Vigente, 0: Clave actualizada';

--------CONSTRAINTS
ALTER TABLE coopcrea.historial_clave_usuario_empresa ADD CONSTRAINT pk_historial_clave_usuario_empresa PRIMARY KEY ( codigo_historial, es_temporal, fhasta );
ALTER TABLE coopcrea.historial_clave_usuario_empresa ADD CONSTRAINT ck_es_temporal CHECK ( es_temporal IN ( 0, 1 ) );
