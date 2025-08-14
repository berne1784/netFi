CREATE OR REPLACE TRIGGER "TG_CABPRE" AFTER INSERT OR UPDATE ON CRED_CREDITOS REFERENCING NEW AS NEW OLD AS OLD FOR EACH ROW
declare
       LN_SUCSOC                 number;
       lv_codigo_identifica      varchar2(2);
       lv_valor_parametro        varchar2(1);
       lv_error                  varchar2(4000);
       Lv_estado_cred_actual     varchar2(1);
       lv_inserta_auditoria      varchar2(1);
       LV_ESTADO_CRED            varchar2(1);
       LN_CODIGO_OFICIAL         number:=0;
       ln_verificar              number:=0;
       ln_existe_socio           number:=0;
BEGIN
   
   IF length(:NEW.destino_geografico)<8  THEN
    raise_application_error(-20024, 'Verificar el destino geografio del credito debe contener minimo 8 codigos');
    return;    
   END IF;
   
   IF INSERTING /*OR UPDATING*/ THEN
   
   IF  (:NEW.destino_geografico IN ('01090151','01170187')) THEN---estos codigos ya no existen en el catalogo de parroquias de la seps 19092023
    raise_application_error(-20024, 'Debe elegir otro destino geografico el actual ya no se encuentra activo...');
    return;    
   END IF;
    
   
    --valida si se puede realizar solicitud de credito en calquier oficina
    PK_SOLICITUD_CREDITO.P_VALIDA_PARAM_CREDITO (1,                     --codigo_parametro         in number,
                                                :NEW.CODIGO_SUCURSAL,  --codigo_sucursal          in number,
                                                lv_valor_parametro,
                                                lv_error);
    if lv_error is not null then
      raise_application_error(-20019, 'Error al validar parametro de credito....!!!' || lv_error);
      RETURN;
    end if;

    if lv_valor_parametro='N' then
       /*SELECT CODIGO_SUCURSAL
       INTO LN_SUCSOC
       FROM SOCIOS
       WHERE CODIGO_SOCIO=:NEW.CODIGO_SOCIO;*/
       SELECT ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)
       INTO ln_sucsoc
       FROM VIMACOOP.pers_personas p
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona        
       WHERE p.codigo_persona = :NEW.CODIGO_SOCIO;
       
       IF LN_SUCSOC<>:NEW.CODIGO_SUCURSAL THEN
          raise_application_error(-20020, 'No se puede grabar credito con sucursal diferente a la que pertenece el socio....!!!');
          RETURN;
       END IF;
    end if;


   --validacion del destino de credito
/*
  if :NEW.CODIGO_GRUPO=1 and  :NEW.CODIGO_DESTINO_FINANCIERO not in ('CT','AT','AI','RP') THEN
      raise_application_error(-20601, 'Codigo de Destino Financiero no corresponde a Cartera Comercial. ' || :NEW.CODIGO_DESTINO_FINANCIERO);
      RETURN;
  end if;
  if :NEW.CODIGO_GRUPO=2 and  :NEW.CODIGO_DESTINO_FINANCIERO not in ('OT') THEN
      raise_application_error(-20601, 'Codigo de Destino Financiero no corresponde a Cartera de Consumo. ' || :NEW.CODIGO_DESTINO_FINANCIERO);
      RETURN;
  end if;
  if :NEW.CODIGO_GRUPO=3 and  :NEW.CODIGO_DESTINO_FINANCIERO not in ('MV','OT') THEN
      raise_application_error(-20601, 'Codigo de Destino Financiero no corresponde a Cartera de Vivienda.' || :NEW.CODIGO_DESTINO_FINANCIERO);
      RETURN;
  end if;
  if :NEW.CODIGO_GRUPO=4 and  :NEW.CODIGO_DESTINO_FINANCIERO not in ('CT','AI','AT','RP','MC') THEN
      raise_application_error(-20601, 'Codigo de Destino Financiero no corresponde a Cartera de Micro.' || :NEW.CODIGO_DESTINO_FINANCIERO);
      RETURN;
  end if;
*/
   -- valida que si el socio se indentifica con ruc no se puede generar estos tipos de credito:
  /*select codigo_identificacion
  into lv_codigo_identifica
  from socios
  where codigo_socio=:NEW.CODIGO_SOCIO;*/
  begin
   SELECT 
         ( select abreviado 
           from vimacoop.sifv_tipos_identificaciones tid
           where tid.codigo_tipo_identificacion = p.codigo_tipo_identificacion )
   INTO lv_codigo_identifica
   FROM VIMACOOP.pers_personas p
       left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
       left join VIMACOOP.Pers_Personas_Relacion_Institucion pr on pr.codigo_persona=pn.codigo_persona and codigo_relacion=1 and estado=1       
   WHERE p.codigo_persona = :NEW.CODIGO_SOCIO;  
  exception when others then
     raise_application_error(-20021, 'No se puede encontrar socio en pers_personas!!!');
     RETURN;
  end;

---Lili 29-04-2020 se comenta esta parte por resolucion aprobada el 28-04-2020 para las empresas
  if lv_codigo_identifica='R' then--ruc
     --1 8 comercial
     --4 micro
     if :NEW.CODIGO_GRUPO NOT IN (1,8,4,44,24,41,21) then
        raise_application_error(-20021, 'Socio con RUC no puede tener este tipo de credito.. puede ser unicamente Comercial o Miro ....!!!');
        RETURN;
     end if;
  end if;
 END IF;


 IF INSERTING THEN

    --ASIGNA OFICIAL DE CONTACT CENTER 31/08/2021
    if :NEW.ESTADO_CRED='L' then
        PK_BANDEJA_COBRANZAS.P_ASIGNA_CONTACT_X_CRED(:NEW.NUMERO_CREDITO,:NEW.CODIGO_SUCURSAL,:NEW.CANT_SOLI, lv_error);
        if lv_error is not null then
            raise_application_error(-20608,'No se puede asignar oficial de contact center..');
        end if;
    end if;
    --

    --ASIGNA OFICIAL DE COBRANZAS 8/07/2021
    /*if :NEW.ESTADO_CRED='L' then
      --30 Ambato
      --31 Latacunga
      --32 Plataforma Financiera
      --33 El Ejido
      --34 Cumbaya
      if :NEW.CODIGO_SUCURSAL IN(30, 31,  32, 33, 34) then
        PK_BANDEJA_COBRANZAS.P_ASIGNA_OFI_COB_X_CRED(:NEW.NUMERO_CREDITO,:NEW.CODIGO_SOCIO, :NEW.CODIGO_SUCURSAL,:NEW.CANT_SOLI,:NEW.CODIGO_PRODUCTO, lv_error);
        if lv_error is not null then
            raise_application_error(-20608,'No se puede asignar oficial de cobranzas.. Cred Nro: '||
            :NEW.NUMERO_CREDITO || 
            ' Socio: ' || :NEW.CODIGO_SOCIO ||
            ' Sucursal: ' || :new.codigo_sucursal ||
            ' Cantidad: ' || :new.cant_soli ||
            ' Cod. Prod: ' || :NEW.CODIGO_PRODUCTO ||
            ' Err: ' || lv_error);
        end if;
      end if;
    end if;*/
    --

    --M.V. 15/11/2018 Nuevo para que grabe el estado aprobado una sola vez, no cuando modifica el oficial la tabla de amortizacion
    begin
        SELECT max(ESTADO_CRED)
        into Lv_estado_cred_actual
        FROM CRED_AUDITORIA_ESTADOS_CREDITO
        WHERE NUMERO_CREDITO=:NEW.NUMERO_CREDITO AND FECHA=
        (SELECT MAX(FECHA) FROM CRED_AUDITORIA_ESTADOS_CREDITO
        WHERE NUMERO_CREDITO=:NEW.NUMERO_CREDITO
        AND ESTADO_CRED NOT IN ('M'));
    exception when no_data_found then
        Lv_estado_cred_actual:='P';
    when others then
        raise_application_error(-20603, 'Error al tratar de obtener el estado del credito....!!!' || sqlerrm);
        RETURN;
    end;
    --

    if :new.estado_cred='A' then
        if Lv_estado_cred_actual not in ('A') then
            INSERT INTO CRED_AUDITORIA_ESTADOS_CREDITO VALUES(:NEW.NUMERO_CREDITO,
            :NEW.CODIGO_EMPRESA,SYSDATE,:NEW.ESTADO_CRED,:NEW.CODIGO_USUARIO,:NEW.CODIGO_TERMINAL,:NEW.CANT_SOLI);
        else --registra el usuario que modifica la tabla en estado aprobado.
            INSERT INTO CRED_AUDITORIA_ESTADOS_CREDITO VALUES(:NEW.NUMERO_CREDITO,
            :NEW.CODIGO_EMPRESA,SYSDATE,'M',:NEW.CODIGO_USUARIO,:NEW.CODIGO_TERMINAL,:NEW.CANT_SOLI);
        end if;
    else --los otros estados
        INSERT INTO CRED_AUDITORIA_ESTADOS_CREDITO VALUES(:NEW.NUMERO_CREDITO,
        :NEW.CODIGO_EMPRESA,SYSDATE,:NEW.ESTADO_CRED,:NEW.CODIGO_USUARIO,:NEW.CODIGO_TERMINAL,:NEW.CANT_SOLI);
    end if;

    --mod. 4/09/2017 GRABA LA BASE DE CALCULO DEL INTERES
    IF :NEW.ESTADO_CRED='L' THEN
       insert into cred_base_calculo values (:new.numero_credito,case when :NEW.mismodia='S' then 360 else 360 end);
    END IF;
    -- fin mod 4/09/2017

    --15/02/2018 --mensajeria celular
    IF Lv_estado_cred_actual NOT IN ('A') THEN --esto es para que no envie el mensaje cuando el credito esta aprobado porque el aprobado le manda el mensaje desde la bandeja de creditos.
        p_mensajes_credito(:new.numero_credito,
                           :new.codigo_socio,
                           :new.oficre,
                           :new.estado_cred,
                           :new.codigo_sucursal,
                           'N', --NO ES DESDE LA BANDEJA DE CRED.
                           lv_error);
       if lv_error is not null then
          --raise_application_error(-20601, 'Error al tratar de obetner el estado del credito....!!!');
          --return;
          null;
       end if;
    END IF;
   --fin mensajeria
     --creado el 22/01/2024 por M.V.
     select count(codigo_socio)
     into ln_existe_socio 
     from cred_rela_personas
     where codigo_socio=:new.codigo_socio;
     
     if ln_existe_socio<=0 then
        insert into cred_rela_personas values (:new.codigo_socio, 1); 
     end if;

 END IF;


 IF UPDATING THEN
    --HISTORICO DE CAMBIO DE TASA
    IF :NEW.TASA_INTERES<>:OLD.TASA_INTERES THEN
        INSERT INTO CRED_CAMBIO_TASA VALUES
        (
          SYSDATE,
          :NEW.NUMERO_CREDITO,
          :OLD.TASA_INTERES,
          :NEW.TASA_INTERES
        );
    END IF;

   --GEENRA historico actualizaciones.
   INSERT INTO CRED_AUDITORIA_CRED_CREDITOS VALUES
   (
    SYSDATE,
    :OLD.NUMERO_CREDITO,
    :OLD.CODIGO_PRODUCTO,
    :OLD.CODIGO_SOCIO,
    :OLD.FECHA_CREDITO,
    :OLD.CODIGO_PERIOC,
    :OLD.CODIGO_ORIREC,
    :OLD.DEB_AUT,
    :OLD.CANT_SOLI,
    :OLD.NUM_CUOTAS,
    :OLD.TASA_INTERES,
    :OLD.MORA,
    :OLD.ESTADO_CRED,
    :OLD.ESTADO,
    :OLD.PER_GRACIA,
    :OLD.CAPITAL_PORPAG,
    :OLD.MISMODIA,
    :OLD.NUMDIAS,
    :OLD.OFICRE,
    :OLD.OBS,
    :OLD.CODIGO_SUCURSAL,
    :OLD.CODIGO_AGENCIA,
    :OLD.INTERES_FIJO,
    :OLD.FECINI,
    :OLD.FECFIN,
    :OLD.JUDICIAL,
    :OLD.CODIGO_GRUPO,
    :OLD.CODIGO_DESTINO_FINANCIERO,
    :OLD.CODIGO_SECTOR,
    :OLD.CODIGO_SUBSECTOR,
    :OLD.COSTO_JUDICIAL,
    :OLD.NOTIFICACIONES,
    :OLD.GESTION_COBRO,
    :OLD.FECHA_GESTION_COBRO,
    :OLD.MONTO_REAL,
    :OLD.SALDO_CAPITAL,
    :OLD.CODIGO_USUARIO,
    :OLD.OBS_DESCRE,
    :OLD.CODIGO_INDUSTRIA_NIVEL1,
    :OLD.NUMERO_CREDITO_ANTERIOR,
    :OLD.CREDITO_REESTRUCTURADO,
    :OLD.CODIGO_INDUSTRIA_NIVEL2,
    :OLD.CODIGO_CLASIFICACION_CREDITO,
    :OLD.CANT_SOLI_SOCIO,
    :OLD.CODIGO_SECTOR_ECONOMICO,
    :OLD.CANTIDAD_APROBADA,
    :OLD.NUM_DESEMBOLSOS,
    :OLD.CODIGO_SUBGRUPO,
    :OLD.DESTINO_GEOGRAFICO,
    :OLD.NIVEL_ESTUDIOS_ESPERADO,
    :OLD.CAUSAL_VINCULACION
  );

   IF :OLD.ESTADO_CRED=:NEW.ESTADO_CRED THEN
      if :NEW.ESTADO_CRED IN ('P','T') THEN
           lv_inserta_auditoria:='S';
      else
        if :NEW.ESTADO_CRED='L' then
              lv_inserta_auditoria:='N';
           /*else

            raise_application_error(-20601,'El credito Nro: ' || :NEW.NUMERO_CREDITO || ' Ya se encuentra en estado: ' || :NEW.ESTADO_CRED);*/
           end if;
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

              if nvl(ln_codigo_oficial,0)=0 then
                 raise_application_error(-20022,'El usuario: ' || :new.codigo_usuario ||  ' no tiene permisos para cambiar el credito al Estado: ' || LV_ESTADO_CRED || ' Monto credito: ' || :NEW.CANT_SOLI);
              end if;

              --raise_application_error(-20601, 'encuentra:' || ln_codigo_oficial || ' Estado: ' || LV_ESTADO_CRED || ' Monto credito: ' || ln_cantidad_solicita || ' usuario: ' || :new.codigo_usuario);
            EXCEPTION WHEN NO_DATA_FOUND THEN
              raise_application_error(-20023, 'Usuario: ' || :NEW.CODIGO_USUARIO || ' no tiene permisos para actualizar el credito Nro: ' || :new.numero_credito
              || ' con estado: ' || LV_ESTADO_CRED);
            END;
        end if; --LV_ESTADO_CRED='C'
--
        begin
          INSERT INTO CRED_AUDITORIA_ESTADOS_CREDITO VALUES(:OLD.NUMERO_CREDITO,
          :OLD.CODIGO_EMPRESA,SYSDATE,:NEW.ESTADO_CRED,:NEW.CODIGO_USUARIO,:NEW.CODIGO_TERMINAL,:NEW.CANT_SOLI);
        exception when others then
          raise_application_error(-20024, 'No se permite grabar nuevamente en estado ya existente.. ' || :NEW.ESTADO_CRED
          || ' error: ' || sqlerrm);
          return;
        end;
        if :new.estado_cred IN ('T','L','R') then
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

   --creado el 19/05/2021 para asignar creditos a los usuarios de las bandejas.
   P_ASIGNA_USER_BANDEJA (:NEW.ESTADO_CRED,
                          :NEW.NUMERO_CREDITO,
                          :NEW.CANT_SOLI,
                          :NEW.CODIGO_EMPRESA,
                          lv_error
                          );
   if lv_error is not null then
      raise_application_error(-20025, lv_error);
   end if;
   --fin creado el 19/05/2021

 END IF; -- UPDATING

/*   BEGIN  --mod 14102020 XA.--identificar en que momento se cambia de estado de credito
    select count(numero_credito)
    into ln_verificar
    From CRED_AUDITORIA_ESTADOS_CREDITO
    where numero_Credito = :new.numero_credito
    AND TRUNC(FECHA)=TRUNC(SYSDATE)
    group by numero_credito,fecha
    having count(*) > 2;

  exception when others then
   ln_verificar:=0;
  END;

  IF ln_verificar  > 1 THEN
         raise_application_error(-20601, 'si o si No se puede Grabar el credito consulte a sistemas ' || :NEW.ESTADO_CRED
          || ' error: ' || sqlerrm);
          return;

  END IF;*/

END;
/
