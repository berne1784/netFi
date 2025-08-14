CREATE OR REPLACE TRIGGER "TR_NOCAMLIQ" BEFORE DELETE OR UPDATE OF ESTADO_CRED ON CRED_CREDITOS REFERENCING NEW AS NEW OLD AS OLD FOR EACH ROW
DECLARE
       Ln_Liquidado       number:=0;
       ln_codigo_estado   number:=0;
       --agregado 1/07/2020
       lv_inserta_auditoria      varchar2(1);
       LV_ESTADO_CRED            varchar2(1);
       LN_CODIGO_OFICIAL         number:=0;
       lv_error                  varchar2(200);
       --fin agregado 1/07/2020

BEGIN
 IF DELETING  THEN
     IF :OLD.ESTADO_CRED='L' or :OLD.ESTADO_CRED='C' then
        raise_application_error(-20603, 'El credito se encuentra en estado de liquidado.... no se puede eliminar el registro !!!');
     end if;
     
     select count(*) into Ln_Liquidado from cred_auditoria_estados_credito where numero_credito=:OLD.NUMERO_CREDITO 
     AND ESTADO_CRED='L';
     if Ln_Liquidado>0 then
        raise_application_error(-20604, 'El credito se encuentra en estado liquidado.... no se puede cambiar de estado!!! Nro cred: '|| :NEW.Numero_Credito);
     end if;
     
  END IF;

 IF UPDATING THEN
  
    IF :OLD.ESTADO_CRED='L' or :OLD.ESTADO_CRED='C' then
        if :NEW.ESTADO_CRED<>'C' THEN
           raise_application_error(-20605, 'El credito se encuentra en estado liquidado.... no se puede cambiar de estado!!!  #cred: ' || :NEW.NUMERO_CREDITO);
        end if;         
        
     END IF;
     
     select count(*) into Ln_Liquidado from cred_auditoria_estados_credito where numero_credito=:OLD.NUMERO_CREDITO 
     AND ESTADO_CRED='L';
     if Ln_Liquidado>0 then
        if :NEW.ESTADO_CRED<>'C' then 
            raise_application_error(-20606, 'El credito se encuentra en estado liquidado.... no se puede cambiar de estado!!! #cre: ' || :NEW.NUMERO_CREDITO);
        end if;        
     end if;
     --GRABA el nuevo estado de pagare =2 que es por entregar al cliente.
     if :NEW.ESTADO_CRED='C' then
           ---NUEVO
         -- toma el ultimo estado del pagare del credito
         begin
           select nvl(max(codigo_estado),0) 
           into ln_codigo_estado
           from cred_estados_pagare_cred
           where numero_credito=:OLD.NUMERO_CREDITO
           and fecha_estado=
           (select max(fecha_estado) from cred_estados_pagare_cred where numero_credito=:OLD.NUMERO_CREDITO);
         exception when no_data_found then
           ln_codigo_estado:=0;
         end;
           
           ---           
         --if ln_codigo_estado<>6 then --el codigo 6 es en demanda //16-09-2020 indican obviar esta condicion
           INSERT INTO CRED_ESTADOS_PAGARE_CRED
           VALUES (:OLD.codigo_empresa,:OLD.numero_credito,2,sysdate,:OLD.codigo_usuario);
         --end if;
     end if;
     
     --agrega M.V. en coordinacion con Juan Carlos Amay el 1/07/2020
     IF :OLD.ESTADO_CRED=:NEW.ESTADO_CRED THEN
        if :NEW.ESTADO_CRED IN ('T') THEN
           lv_inserta_auditoria:='N'; --para que se guarde una sola vez cuando el credito esta en tecnico aprobado.
        end if;
        
        if :NEW.ESTADO_CRED IN ('P') THEN
             lv_inserta_auditoria:='S';
        end if;
     ELSE
        lv_inserta_auditoria:='S';
     END IF;

     if lv_inserta_auditoria='S' then
          --VALIDA QUE EL USUARIO QUE ACTUALIZA EL ESTADO DE LA SOLICITUD TENGA LOS PERMISOS ADECUADOS.
          LV_ESTADO_CRED:=:NEW.ESTADO_CRED;

          IF :NEW.ESTADO_CRED='P' then
             LV_ESTADO_CRED:='S'; ---solicitud credito
          END IF;

          IF :NEW.ESTADO_CRED='M' then
             LV_ESTADO_CRED:='A'; ---M=modifica tabla de amortizacion en estado APROBADO
          END IF;
          
          --==B = creditos en proceso de bandejas
          if LV_ESTADO_CRED not in ('C','X','N','S','E','V', 'B') THEN --==#region REQ_3372_ALCANCE REQUERIMIENTO DE BANDEJAS
              BEGIN
                SELECT max(CODIGO_USUARIO)
                INTO LN_CODIGO_OFICIAL
                FROM SIFV_OFICIALES_MONTO_X_CREDITO
                WHERE CODIGO_USUARIO = :NEW.CODIGO_USUARIO
                AND ESTADO='A'
                AND ACCION=LV_ESTADO_CRED --LIQUIDADO
                AND CODIGO_EMPRESA =1
                AND :NEW.CANT_SOLI BETWEEN  MONTO_INICIAL AND MONTO_CREDITO;
                
                if LV_ESTADO_CRED not in ('E') then --que no valide los permisos para estado eliminado
                    if nvl(ln_codigo_oficial,0)=0 then
                          raise_application_error(-20607,'El usuario: ' || :new.codigo_usuario ||  ' no tiene permisos para cambiar el credito al Estado: ' || LV_ESTADO_CRED || ' Monto credito: ' || :NEW.CANT_SOLI);
                    end if;
                end if;

                --raise_application_error(-20601, 'encuentra:' || ln_codigo_oficial || ' Estado: ' || LV_ESTADO_CRED || ' Monto credito: ' || ln_cantidad_solicita || ' usuario: ' || :new.codigo_usuario);
              EXCEPTION WHEN NO_DATA_FOUND THEN
                raise_application_error(-20608, 'Usuario: ' || :NEW.CODIGO_USUARIO || ' no tiene permisos para actualizar el credito Nro: ' || :new.numero_credito
                || ' con estado: ' || LV_ESTADO_CRED);
              END;
          end if; --LV_ESTADO_CRED='C'
  --
          INSERT INTO CRED_AUDITORIA_ESTADOS_CREDITO VALUES(:OLD.NUMERO_CREDITO,
          :OLD.CODIGO_EMPRESA,SYSDATE,:NEW.ESTADO_CRED,:NEW.CODIGO_USUARIO,:NEW.CODIGO_TERMINAL,:NEW.CANT_SOLI);

          --raise_application_error(-20602,'ENTRA EN LA MODIFICACION QUE INSERTA DE NUEVO');

          if :new.estado_cred IN ('T','L') then
             --15/02/2018 --mensajeria celular
             p_mensajes_credito(:new.numero_credito,
                                :new.codigo_socio,
                                :new.oficre,
                                :new.estado_cred,
                                :new.codigo_sucursal,
                                'N', --NO ES DESDE LA BANDEJA DE CRED.
                                lv_error);
             if lv_error is not null then
                NULL; --REVISAR MIGUEL
                --raise_application_error(-20601, 'Error al tratar de obtener el estado del credito....!!!');
                --return;
             end if;
          end if;
          --fin mensajeria
     end if; --inserta auditoria

     -- fin agrega 1/07/2020
     
  END IF;
END;
/
