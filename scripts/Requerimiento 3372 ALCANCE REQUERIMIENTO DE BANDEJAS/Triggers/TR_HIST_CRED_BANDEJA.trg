create or replace trigger TR_HIST_CRED_BANDEJA after insert or update or delete on cred_creditos_bandejas for each row
declare
  -- local variables here
begin

IF DELETING  THEN    
           INSERT INTO CRED_HITORIAL_CRED_BANDEJAS
           VALUES (:OLD.COD_CRED_BANDEJA ,
                   :OLD.NUMERO_CREDITO,
                   :OLD.CODIGO_BANDEJA,
                   :OLD.ESTADO_CRED_BANDEJA,
                   :OLD.OBSERVACIONES,
                   :OLD.CODIGO_EMPRESA,
                   :OLD.CODIGO_AGENCIA,
                   :OLD.CODIGO_SUCURSAL,
                   :OLD.CODIGO_USUARIO,
                   :OLD.NOMBRE_MAQUINA,
                   CURRENT_DATE,
                   USER,
                   SYS_CONTEXT('USERENV', 'TERMINAL'),--terminal            VARCHAR2(50),
                   SYS_CONTEXT('USERENV', 'HOST'), --:OLD.NOMBRE_MAQUINA,
                   'DELETE');  
END IF;

IF INSERTING  THEN    
           INSERT INTO CRED_HITORIAL_CRED_BANDEJAS
           VALUES (:NEW.COD_CRED_BANDEJA ,
                   :NEW.NUMERO_CREDITO,
                   :NEW.CODIGO_BANDEJA,
                   :NEW.ESTADO_CRED_BANDEJA,
                   :NEW.OBSERVACIONES,
                   :NEW.CODIGO_EMPRESA,
                   :NEW.CODIGO_AGENCIA,
                   :NEW.CODIGO_SUCURSAL,
                   :NEW.CODIGO_USUARIO,
                   :NEW.NOMBRE_MAQUINA,
                   CURRENT_DATE,
                   USER,
                   SYS_CONTEXT('USERENV', 'TERMINAL'),--terminal            VARCHAR2(50),
                   SYS_CONTEXT('USERENV', 'HOST'), --:OLD.NOMBRE_MAQUINA,
                   'INSERT'); 
END IF;

IF UPDATING  THEN    
           INSERT INTO CRED_HITORIAL_CRED_BANDEJAS
           VALUES (:OLD.COD_CRED_BANDEJA ,
                   :OLD.NUMERO_CREDITO,
                   :NEW.CODIGO_BANDEJA,
                   :NEW.ESTADO_CRED_BANDEJA,
                   :NEW.OBSERVACIONES,
                   :OLD.CODIGO_EMPRESA,
                   :NEW.CODIGO_AGENCIA,
                   :NEW.CODIGO_SUCURSAL,
                   :NEW.CODIGO_USUARIO,
                   :NEW.NOMBRE_MAQUINA,
                   CURRENT_DATE,
                   USER,
                   SYS_CONTEXT('USERENV', 'TERMINAL'),--terminal            VARCHAR2(50),
                   SYS_CONTEXT('USERENV', 'HOST'), --:OLD.NOMBRE_MAQUINA,
                   'UPDATE');  --:OLD.FECHA_REGISTRO);
END IF;
  
end TR_HIST_CRED_BANDEJA;
/
