CREATE OR REPLACE TRIGGER "TR_AUDI_SOCIOS_RESTRIC_ACREDITACIONES" BEFORE INSERT OR UPDATE OR DELETE ON RI_SOCIOS_RESTRICCION_ACREDITACIONES
REFERENCING NEW AS NEW OLD AS OLD FOR EACH ROW
DECLARE
BEGIN
  IF INSERTING THEN
    insert into RI_AUDI_SOCIOS_RESTRICCION_ACREDITACIONES
    values(:NEW.codigo_restric_acred,-- NUMBER not null,
           :NEW.codigo_persona,--       NUMBER(13),
           :NEW.acta_numero,--          VARCHAR2(20) not null,
           :NEW.fecha_acta,--           DATE,
           :NEW.resolucion,--           VARCHAR2(300),
           :NEW.monto,--                NUMBER(16,2),
           :NEW.tipo_cupo,--            VARCHAR2(2),
           :NEW.estado,--               VARCHAR2(1),
           :NEW.fecha_registro,--       DATE,
           :NEW.codigo_empresa,--       NUMBER(4),
           :NEW.codigo_agencia,--       NUMBER(4),
           :NEW.codigo_sucursal,--      NUMBER(4),
           :NEW.codigo_usuario,--       NUMBER(5),
           :NEW.nombre_maquina,--       VARCHAR2(200),
           sysdate,--      DATE,
           user,--user_oracle          VARCHAR2(50),
           SYS_CONTEXT('USERENV', 'HOST'),--nombre_equipo        VARCHAR2(50),
           SYS_CONTEXT('USERENV', 'TERMINAL'),--terminal             VARCHAR2(50),
           'I' --proceso              VARCHAR2(5)
           );
  END IF;

  IF UPDATING THEN
    if :NEW.estado <> 'E'then
      insert into RI_AUDI_SOCIOS_RESTRICCION_ACREDITACIONES
      values(:OLD.codigo_restric_acred,-- NUMBER not null,
             :OLD.codigo_persona,--       NUMBER(13),
             :NEW.acta_numero,--          VARCHAR2(20) not null,
             :NEW.fecha_acta,--           DATE,
             :NEW.resolucion,--           VARCHAR2(300),
             :NEW.monto,--                NUMBER(16,2),
             :NEW.tipo_cupo,--            VARCHAR2(2),
             :NEW.estado,--               VARCHAR2(1),
             :NEW.fecha_registro,--       DATE,
             :NEW.codigo_empresa,--       NUMBER(4),
             :NEW.codigo_agencia,--       NUMBER(4),
             :NEW.codigo_sucursal,--      NUMBER(4),
             :NEW.codigo_usuario,--       NUMBER(5),
             :NEW.nombre_maquina,--       VARCHAR2(200),
             sysdate,--      DATE,
             user,--user_oracle          VARCHAR2(50),
             SYS_CONTEXT('USERENV', 'HOST'),--nombre_equipo        VARCHAR2(50),
             SYS_CONTEXT('USERENV', 'TERMINAL'),--terminal             VARCHAR2(50),
             'A' --proceso              VARCHAR2(5)
             );
    else
      insert into RI_AUDI_SOCIOS_RESTRICCION_ACREDITACIONES
      values(:OLD.codigo_restric_acred,-- NUMBER not null,
             :OLD.codigo_persona,--       NUMBER(13),
             :OLD.acta_numero,--          VARCHAR2(20) not null,
             :OLD.fecha_acta,--           DATE,
             :OLD.resolucion,--           VARCHAR2(300),
             :OLD.monto,--                NUMBER(16,2),
             :OLD.tipo_cupo,--            VARCHAR2(2),
             :NEW.estado,--               VARCHAR2(1),
             :NEW.fecha_registro,--       DATE,
             :NEW.codigo_empresa,--       NUMBER(4),
             :NEW.codigo_agencia,--       NUMBER(4),
             :NEW.codigo_sucursal,--      NUMBER(4),
             :NEW.codigo_usuario,--       NUMBER(5),
             :NEW.nombre_maquina,--       VARCHAR2(200),
             sysdate,--      DATE,
             user,--user_oracle          VARCHAR2(50),
             SYS_CONTEXT('USERENV', 'HOST'),--nombre_equipo        VARCHAR2(50),
             SYS_CONTEXT('USERENV', 'TERMINAL'),--terminal             VARCHAR2(50),
             'E' --proceso              VARCHAR2(5)
             );
    end if;
  END IF;
END;
/
