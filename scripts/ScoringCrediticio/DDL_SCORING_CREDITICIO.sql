------------------------------------------------------------------------------------------
-- Autor: Ing. Adrian Carchipulla
-- Fecha creacion: 16/08/2024
-- Descripcion: Parametrizacion de URL para consumir el API Scoring Crediticio
------------------------------------------------------------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
                                    CREACION TABLA CRED_EQUIFAX360_CONSULTA
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.cred_equifax360_consulta (
    codigo_consulta NUMBER
        GENERATED ALWAYS AS IDENTITY,
    fecha_genera    TIMESTAMP DEFAULT systimestamp NOT NULL,
    numero_credito  NUMBER(10) NOT NULL,
    codigo_empresa  NUMBER(2),
    tipo_garante    VARCHAR2(5),
    codigo_oficial  NUMBER(5),
    identificacion  VARCHAR2(13),
    codigo_equifax  NUMBER NOT NULL,
    codigo_terminal VARCHAR2(150) NOT NULL,
    descripcion     VARCHAR2(150)
);

--Constraints
ALTER TABLE coopcrea.cred_equifax360_consulta ADD CONSTRAINT pk_cred_equifax360_consulta PRIMARY KEY ( codigo_consulta );
ALTER TABLE coopcrea.cred_equifax360_consulta ADD CONSTRAINT ck_tipo_garante CHECK ( tipo_garante IN ( 'TIT', 'DEU', 'CON', 'GAR' ) );

--Comentarios
COMMENT ON COLUMN coopcrea.cred_equifax360_consulta.codigo_oficial IS 'Codigo oficial que realiza la consulta';
COMMENT ON COLUMN coopcrea.cred_equifax360_consulta.tipo_garante IS 'Identifica la relacion que tiene con la operacion. TIT=Titular, DEU=Deudor, CON=Conyuge, GAR=Garante';
COMMENT ON COLUMN coopcrea.cred_equifax360_consulta.descripcion IS 'Descripcion del resultado de consulta a Equifax 360';

/*--------------------------------------------------------------------------------------------------------------------------
                                    CREACION TABLA CRED_SCORING_CREDITICIO_CONSULTA
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.cred_scoring_consulta (
    id_scoring      NUMBER
        GENERATED ALWAYS AS IDENTITY,
    fecha_genera    TIMESTAMP DEFAULT systimestamp NOT NULL,
    numero_credito  NUMBER(10),
    codigo_empresa  NUMBER(2),
    codigo_socio    NUMBER(10),
    identificacion  VARCHAR2(13),
    codigo_oficial  NUMBER(5),
    codigo_equifax  NUMBER NOT NULL,
    codigo_scoring  VARCHAR2(100),
    json_entrada    CLOB,
    json_salida     CLOB,
    codigo_terminal VARCHAR2(150) NOT NULL
);

--Constraints
ALTER TABLE coopcrea.cred_scoring_consulta ADD CONSTRAINT pk_cred_scoring_consulta PRIMARY KEY ( codigo_scoring );

--Comentarios
COMMENT ON COLUMN coopcrea.cred_scoring_consulta.codigo_oficial IS 'Codigo oficial que realiza la consulta';
COMMENT ON COLUMN coopcrea.cred_scoring_consulta.codigo_equifax IS 'Codigo de consulta de Equifax, ver tabla datacred.datamodel_cab_consulta';
COMMENT ON COLUMN coopcrea.cred_scoring_consulta.codigo_scoring IS 'Codigo de consulta al Api del Scoring Crediticio';
COMMENT ON COLUMN coopcrea.cred_scoring_consulta.json_entrada IS 'JSON de entrada que realiza la consulta al API Scoring Crediticio';
COMMENT ON COLUMN coopcrea.cred_scoring_consulta.json_salida IS 'JSON de salida que realiza la consulta al API Scoring Crediticio';

/*--------------------------------------------------------------------------------------------------------------------------
                                    CREACION TABLA CRED_SCORING_CREDITICIO
*--------------------------------------------------------------------------------------------------------------------------*/
CREATE TABLE coopcrea.cred_scoring_resultado (
    codigo_scoring       VARCHAR2(100) NOT NULL,
    fecha_sistema        TIMESTAMP DEFAULT systimestamp NOT NULL,
    calificacion_equifax NUMBER(5),
    identificacion       VARCHAR2(13),
    calificacion_scoring NUMBER(5),
    rating_scoring       VARCHAR2(60),
    rating_code_scoring  NUMBER(3)
);

--Constraints
ALTER TABLE coopcrea.cred_scoring_resultado ADD CONSTRAINT pk_cred_scoring_resultado PRIMARY KEY ( codigo_scoring );
ALTER TABLE coopcrea.cred_scoring_resultado ADD CONSTRAINT fk_scoring_consulta_scoring_resultado FOREIGN KEY ( codigo_scoring )REFERENCES coopcrea.cred_scoring_consulta ( codigo_scoring );
