create or replace package PK_PROCESOS_AUTOMATICOS is

  -- Author  : PATRICIO VILLALTA
  -- Created : 19/06/2009 12:14:15
  -- Purpose :
  TYPE ref_cursor IS REF CURSOR;
  
  PROCEDURE P_BLOQUEA_CTA_AH_VISTA(PV_CODIGO_ERROR  OUT NUMBER);

  --===================================================================================================
  --===================================================================================================
  --PAGOS AUTOMATICOS
  PROCEDURE P_PAGCREAUT(PV_ERROR OUT VARCHAR2);

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_PAGCREAUT_CREDSOL(PV_ERROR OUT VARCHAR2);
  --===================================================================================================
  --===================================================================================================
    
  PROCEDURE P_RESACP(fecha  in date, PV_ERR out VARCHAR2);

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_HISTORIAL_PRESTAMOS (fecha in date, LV_ERROR OUT VARCHAR2,TEMPORAL BOOLEAN);

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_HISMOVSUCSOCIO ( Pd_FechaSistema in Date, Pv_CodigoError out Varchar2);
  
  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CREDIREPORT(pd_fecha in date,pv_err out varchar2);


  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_ACTUALIZA_CUENTAS (FECHA_CORTE IN DATE,Pv_CodigoError out Varchar2 );

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_SUBECONT(FECHA_INICIAL IN DATE,FECHA_FINAL IN DATE,Pv_CodigoError out Varchar2);

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_RECAR(LV_FECHA IN DATE,PV_ERR out VARCHAR2);

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_PROVISION_INTERES_CUENTAS_ANT ( Pn_CodigoEmpresa   in Number,
                                          Pd_FechaCalcula    in Date,
                                          Pn_CodigoCtasProvI in number,
                                          Pn_CodigoCtasProvF in number,
                                          Pv_CodigoError     out Varchar2 );

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CALCULA_INTERES_CREDITOS ( Pn_CodigoEmpresa in  Number,
                                         Pd_FechaSistema  in  Date,
                                         Pv_Codigoerror   out Varchar2 );

  --===================================================================================================
  --===================================================================================================

  PROCEDURE P_CALCULA_SEGURO_DESGRAVAMEN (Pn_CodigoEmpresa in     Number,
                                          Pd_FechaSistema  in     Date,
                                          Pv_Codigoerror   out Varchar2);
  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CALCULA_SEGURO_DESGRAV_ANT (Pn_CodigoEmpresa in     Number,
                                          Pd_FechaSistema  in     Date,
                                          Pv_Codigoerror   out Varchar2 );
  --===================================================================================================
  --===================================================================================================
  
  PROCEDURE P_CALCULA_AHORRO_PROGRAMADO (Pn_CodigoEmpresa in     Number,
                                         Pd_FechaSistema  in     Date,
                                         Pv_Codigoerror      out Varchar2 );

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_TRANSF_AHO_PROG_A_AHO_VISTA (Pn_CodigoEmpresa in     Number,
                                           Pv_Codigoerror      out Varchar2 );
                                         
  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_INTPIG(Pv_CodigoError in out VARCHAR2); 

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CONTAB_PROV_PRES (pd_fecha in date,Pv_CodigoError out varchar2);

  --===================================================================================================
  --===================================================================================================

  PROCEDURE P_CONTAB_PROV_MORA (pd_fecha       in date,
                                Pv_CodigoError out varchar2);
  --===================================================================================================
  --===================================================================================================
   PROCEDURE P_REGISTRA_PROVISION_CERTDEP (PN_CODIGO_EMPRESA IN NUMBER,
                                          LV_FECHA IN DATE,
                                          PV_CODIGO_ERROR   OUT VARCHAR2);

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_ACREDITA_INT_MENSUAL_CERTDEP(PN_CODIGO_EMPRESA IN NUMBER,
                                           LV_FECHA IN DATE,
                                           PV_CODIGO_ERROR OUT VARCHAR2);

  --===================================================================================================
  --===================================================================================================
   PROCEDURE P_VENCIMIENTO_CERTIFICADOS(PN_CODIGO_EMPRESA IN NUMBER,
                                        LV_FECHA IN DATE,
                                        PV_CODIGO_ERROR OUT VARCHAR2); 

  --===================================================================================================
  --===================================================================================================
   PROCEDURE P_CONT_PROV_CERT_DEPOSITO(PD_FECHA IN DATE,PV_CODIGO_ERROR OUT VARCHAR2);

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CONT_PROV_INT_CAPTACIONES  (Pd_FechaSistema  in  Date,
                                          Pv_Codigoerror   out Varchar2 );

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CONT_PROV_INT_CERTDEP (Pd_FechaSistema  in  Date,
                                          Pv_Codigoerror   out Varchar2 );

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CONT_VENC_CERTDEP (Pd_FechaSistema1  in  Date,
                                      Pv_Codigoerror   out Varchar2 );

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_RECLASIFICA_CERTIFICADOS(LV_FECHA IN DATE,PV_CODIGO_ERROR OUT VARCHAR2);

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_RECAR_WOCCU( PD_FECHA IN DATE, PV_ERR OUT VARCHAR2);
  
  --===================================================================================================
  --===================================================================================================
  procedure P_NOTCEVEN(Pv_Error out Varchar2);

  --===================================================================================================
  --===================================================================================================
  PROCEDURE PTES_INFORME(Pd_fecCorte in date,Pv_CodigoError out Varchar2);
  
  --=========================================================================================
  --=============================================================================================
  procedure P_CUADRE_SALDOS_CRED(PV_ERROR  OUT VARCHAR2);
  --=========================================================================================
  --=============================================================================================
      
  PROCEDURE P_EJECUTA_PROCESOS;

  --=========================================================================================
  --=============================================================================================  
  PROCEDURE P_ENVIA_MENSAJES(pv_mensaje  in varchar2);

  --=========================================================================================
  --=============================================================================================
  PROCEDURE P_ELIMINA_SOLICITUD_CRED(pv_error  out varchar2);  
  --=========================================================================================
  --=============================================================================================
  PROCEDURE P_CONTAB_CTAS_ORDEN_POLI_CRED(Pd_fecha_sistema        in date, 
                                          pv_error                out varchar2);
  --=========================================================================================
  --=============================================================================================
  PROCEDURE P_CALCULA_SEGURO_DESGRAV_NUE (Pn_CodigoEmpresa in     Number,
                                          Pd_FechaSistema  in     Date,
                                          Pv_Codigoerror   out Varchar2 );  
                                                                              
  --=========================================================================================
  --=============================================================================================
  PROCEDURE P_RECLASIFICA_CARTERA(PD_FECHA IN DATE,PV_ERR out VARCHAR2);

  --=========================================================================================
  --=============================================================================================
  PROCEDURE P_RECLA_CARTERA_COMPRADA(PD_FECHA              IN DATE,
                                     Pn_proceso_relacion   IN NUMBER,
                                     PV_ERR                out VARCHAR2);

  --=========================================================================================
  --=============================================================================================
  PROCEDURE P_CONTABILIZA_RECLA (PD_FECHA              DATE,
                                 Pn_numero_credito     NUMBER,             
                                 PV_ERROR              OUT VARCHAR2);

  --=========================================================================================
  --=============================================================================================
  PROCEDURE P_CONTABILIZA_REVERSION (PD_FECHA              DATE,
                                     PV_ERROR              OUT VARCHAR2);
    
  --=========================================================================================
  --=============================================================================================
  
  PROCEDURE P_RECLA_CARTERA_CALIF_B1(PD_FECHA              IN DATE,
                                    PV_ERR                out VARCHAR2); 
 
 --=========================================================================================
  --=============================================================================================
  
  PROCEDURE P_RECLA_CARTERA_MANT_VENCIDO(PN_CODIGO_GRUPO NUMBER, 
                                        PV_ERR  out VARCHAR2);
 
 --=========================================================================================
  --=============================================================================================
  
  PROCEDURE P_RECLA_CARTERA_CAPITAL_CERO(PV_ERR  out VARCHAR2); 
  
  --=========================================================================================
  --=============================================================================================
  
  PROCEDURE P_CREACION_CTA_MAYOR_EDAD(pv_error  out VARCHAR2);

 --=============================================================================================
 PROCEDURE P_PROVISION_INTERES_CUENTAS (Pn_CodigoEmpresa   in Number,
                                        Pd_FechaCalcula    in Date,
                                        Pn_CodigoCtasProvI in number,
                                        Pn_CodigoCtasProvF in number,
                                        Pv_CodigoError     out Varchar2);  
 --=============================================================================================
  PROCEDURE P_CALCULA_SEGURO_DES_CUMULO (Pn_CodigoEmpresa in     Number,
                                          Pd_FechaSistema  in     Date,
                                          Pv_Codigoerror   out Varchar2 );
                                                 
END PK_PROCESOS_AUTOMATICOS;
/
create or replace package body PK_PROCESOS_AUTOMATICOS is

    --bloquea_cta.sh
---
    
    procedure P_BLOQUEA_CTA_AH_VISTA(PV_CODIGO_ERROR  OUT NUMBER) is
      ln_valor_bloqueado NUMBER;
      lb_bandera         BOOLEAN;
      ln_valor_bloquear  NUMBER;
      ln_bloquear        NUMBER;
    begin
         FOR C IN ( SELECT CUEN_NUMERO_CUENTA,CUEN_SALDO_TOTAL,CUEN_SALDO_DISP,CUEN_SALDO_BLOQUEADO,
                    CU.CUEN_FECHA_APERTURA,
                    (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(cu.codigo_socio)) ss) codigo_sucursal
                    FROM CAPTA_CUENTAS_SOCIOS CU
                    WHERE CUEN_NUMERO_CUENTA NOT IN (SELECT CUEN_NUMERO_CUENTA FROM CAPTA_CUENTAS_BLOQUEADAS WHERE CODIGO_BLOQUEO=11 AND VALOR_BLOQUEO>=5 AND CODIGO_PRODUCTO=1)
                    AND CODIGO_PRODUCTO=1
                    AND CODIGO_ESTADO=1
                    AND CUEN_SALDO_DISP>0
                    ORDER BY CU.CUEN_NUMERO_CUENTA
                   )
         LOOP
             lb_bandera:=TRUE;
             BEGIN
                  SELECT VALOR_BLOQUEO
                  INTO LN_VALOR_BLOQUEADO
                  FROM CAPTA_CUENTAS_BLOQUEADAS
                  WHERE CUEN_NUMERO_CUENTA=C.CUEN_NUMERO_CUENTA
                  AND CODIGO_BLOQUEO=11
                  AND CODIGO_PRODUCTO=1;
                  lb_bandera:=TRUE;
             EXCEPTION
             WHEN NO_DATA_FOUND THEN
                  ln_valor_bloqueado:=0;
                  lb_bandera:=FALSE;
             WHEN OTHERS THEN
                  rollback;
                  PV_CODIGO_ERROR:='Ha ocurrido un error slct 1'||sqlerrm;
                  INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_BLOQUEA_CTA_AH_VISTA','ERROR EN PROCESO AUTOMATICO',Pv_codigo_error||' '||C.CUEN_NUMERO_CUENTA,SYSDATE);
                  COMMIT;
                  return;
             END;
             IF (Lb_BANDERA) THEN
                BEGIN
                    --5 ES EL VALOR FIJO Q DEBEN TENER BLOQUEADO
                    ln_valor_bloquear:=5-ln_valor_bloqueado;
                    IF (C.CUEN_SALDO_DISP<=ln_valor_bloquear) THEN
                        ln_bloquear:=c.cuen_saldo_disp;
                    ELSE
                        ln_bloquear:=ln_valor_bloquear;                   
                    END IF;

                    UPDATE CAPTA_CUENTAS_SOCIOS
                    SET CUEN_SALDO_DISP=C.CUEN_SALDO_DISP-ln_bloquear,
                        CUEN_SALDO_BLOQUEADO=C.CUEN_SALDO_BLOQUEADO+ln_bloquear,
                        CUEN_SALDO_TOTAL=CUEN_SALDO_DISP+CUEN_SALDO_BLOQUEADO
                    WHERE CUEN_NUMERO_CUENTA=C.CUEN_NUMERO_CUENTA
                    AND   CODIGO_PRODUCTO=1;

                    UPDATE CAPTA_CUENTAS_BLOQUEADAS
                    SET    VALOR_BLOQUEO=ln_valor_bloqueado+ln_bloquear,FECHA_FIN_BLOQUEO = NULL
                    WHERE  CUEN_NUMERO_CUENTA=C.CUEN_NUMERO_CUENTA
                    AND    CODIGO_BLOQUEO=11
                    AND    CODIGO_PRODUCTO=1;
               EXCEPTION
               WHEN OTHERS THEN
                  ROLLBACK;
                  PV_CODIGO_ERROR:='Ha ocurrido un error slct 2'||sqlerrm;
                  INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_BLOQUEA_CTA_AH_VISTA','Error en proceso automatico',Pv_codigo_error||' '||C.CUEN_NUMERO_CUENTA,SYSDATE);
                  COMMIT;
                  return;
               END;
             ELSE
               BEGIN
                    IF (c.cuen_saldo_disp<5) THEN
                       ln_bloquear:=c.cuen_saldo_disp;
                    ELSIF (c.cuen_saldo_disp>=5) THEN
                        ln_bloquear:=5;
                    END IF;
                    INSERT INTO CAPTA_CUENTAS_BLOQUEADAS VALUES ( 1,--CODIGO_PRODUCTO
                                                            1,
                                                            1,
                                                            1,
                                                            C.CUEN_NUMERO_CUENTA,
                                                            SYSDATE,
                                                            NULL,
                                                            SYSDATE,
                                                            11,
                                                            'Bloqueo por Minimo en Ahorros',
                                                            ln_bloquear,
                                                            1);
                    UPDATE CAPTA_CUENTAS_SOCIOS
                    SET CUEN_SALDO_DISP=C.CUEN_SALDO_DISP-ln_bloquear,
                        CUEN_SALDO_BLOQUEADO=C.CUEN_SALDO_BLOQUEADO+ln_bloquear,
                        CUEN_SALDO_TOTAL=CUEN_SALDO_DISP+CUEN_SALDO_BLOQUEADO
                    WHERE CUEN_NUMERO_CUENTA=C.CUEN_NUMERO_CUENTA
                    AND   CODIGO_PRODUCTO=1;
               EXCEPTION
               WHEN OTHERS THEN
                  ROLLBACK;
                  PV_CODIGO_ERROR:='Ha ocurrido un error slct 3'||sqlerrm;
                  INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_BLOQUEA_CTA_AH_VISTA','Error en proceso automatico',Pv_codigo_error||' '||C.CUEN_NUMERO_CUENTA,SYSDATE);
                  COMMIT;
                  return;
               END;
             END IF;
         END LOOP;
         
         INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_BLOQUEA_CTA_AH_VISTA','Proceso Concluido Satisfactoriamente',SYSDATE);
         
    EXCEPTION     
    WHEN OTHERS THEN
         ROLLBACK;
         PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
         INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_BLOQUEA_CTA_AH_VISTA','Error en proceso automatico',Pv_codigo_error,SYSDATE);
         COMMIT;
         return;     
    end P_BLOQUEA_CTA_AH_VISTA;
    
    /*
    set serveroutput on;
    declare 
    lv_e varchar2(500);
    begin
    PK_PROCESOS_AUTOMATICOS.P_BLOQUEA_CTA_AH_VISTA(lv_e);
    dbms_output.put_line(nvl(lv_e,'OK'));
    end;
    */

  --===================================================================================================  
  --===================================================================================================  
  
  PROCEDURE P_PAGCREAUT(PV_ERROR OUT VARCHAR2)
  IS
    LN_SALDO_CUENTA NUMBER(16,2):=0;
    LN_VALOR_APAGAR NUMBER(16,2):=0;
    LV_E VARCHAR2(500):=NULL;
    LN_NP number:=0;
    LV_CREDITO VARCHAR2(1000):=NULL;
    Ln_ValidaInicioDia          number(3):=0;
    c_sqlstm                    integer;
    Ok                          integer;
    PN_NPAGO number;
   BEGIN
    --VALIDO SI CORRIO LOS PROCESOS EL DIA DE EJECUCION
    /* SE COMENTA ESTE CONTROL EN VISTA QUE EL PROCEDIMIENTO PK_CREDITO.PAGCREGENERA YA VALIDA LOS PROCESOS QUE SE REQUIEREN QUE ESTEN EJECUTADOS.
    BEGIN
      SELECT PRAU_CODIGO into Ln_ValidaInicioDia FROM sifv_control_procesos_auto
      where PRAU_CODIGO=99 
      AND TRUNC(FECHA_PROCESO) = TRUNC(SYSDATE);

      
    EXCEPTION WHEN NO_DATA_FOUND THEN
      Ln_ValidaInicioDia := 0;      
    END;  
    if Ln_ValidaInicioDia <> 99 then
        insert into sifv_control_procesos_auto values (0, --no corrio los procesos del dia anterior
                                                       'No se ejecutaron los pagos automaticos del dia '||SYSDATE,
                                                       '00:00:00',
                                                       '00:00:00',
                                                       sysdate,
                                                       'N',
                                                       sysdate);
        c_sqlstm := dbms_sql.open_cursor;
        dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
        Ok := dbms_sql.execute ( c_sqlstm );

        return;
    end if;       
    */

  
  -- PRIMERO ACTUALIZO LOS SALDOS DE LAS CUENTAS ---
  --comentado acutalizacion de saldos 20-01-2023 - ahorro smart
 -- P_ACTUALIZA_SALDOS_CUEN(trunc(sysdate),lv_e);
  LV_E:=NULL;

  ---PAGO ATADO A POLIZA ---
  p_pagcre_poliza(3,PV_ERROR);
  
  IF PV_ERROR IS NULL THEN
        COMMIT;
  ELSE
    ROLLBACK;
    insert into procesos_diarios_errores values ('PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT POLIZA','Proceso automatico de cobros de creditos.',substr(LV_E,1,1500),sysdate);
    commit;
   --   PV_ERROR:='PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT..p_pagcre_poliza ' || PV_ERROR; 
   -- RETURN;
 END IF;

-----------------
  
  --
  
    PV_ERROR:=NULL;
    EXECUTE IMMEDIATE 'TRUNCATE TABLE PROCESOS_DIARIOS_LOGCREDITO';
    DBMS_OUTPUT.put_line('CREDITOS VENCIDOS' || TO_CHAR(SYSDATE,'DDMMYYYY HH24MISS'));
    insert into PROCESOS_DIARIOS_LOGCREDITO values(0,'CREDITOS VENCIDOS' || TO_CHAR(SYSDATE,'DDMMYYYY HH24MISS'));
    EXECUTE IMMEDIATE 'TRUNCATE TABLE CRED_PAGOSCRE_AUTOMAT_TEMPORAL';
    INSERT INTO CRED_PAGOSCRE_AUTOMAT_TEMPORAL    
    SELECT * FROM (
       SELECT 
      P.NUMERO_CREDITO,
      COUNT(*) CUOTAS,
      MAX(P.CODIGO_SOCIO) SOCIO,
      MAX(P.CODIGO_SUCURSAL) SUCURSAL,
      SUM(ROUND(NVL(A.CAPITALCAL,    0),2)) CAPITAL,
      SUM(ROUND(NVL(A.INTERESCAL,    0),2)) INTERES,
      SUM(ROUND(NVL(A.MORACAL   ,    0),2)) MORA,
      SUM(ROUND(NVL(A.RUBROSCAL ,    0),2)) RUBROS,
      MAX(ROUND(NVL(P.COSTO_JUDICIAL,0),2)) COSJUD,
      SUM(ROUND(NVL(A.GESTION_COBRO, 0),2)) GESCOB,
      MAX(ROUND(NVL(P.NOTIFICACIONES,0),2)) NOTIFICA,
      (SELECT NCUENTA FROM CRED_RELACION_CUENTAS_CAPTA
      WHERE NUMERO_CREDITO=P.NUMERO_CREDITO
      AND CODIGO_PRODUCTO=1  AND ACREDITA='S'
      AND ROWNUM=1) AS CUENTAA,
      SUM(ROUND(NVL(A.INTERES_1,    0),2))  INTERES_1, --AGREGADO EL 11/05/2020
      max(a.diasmoracal)dias_vencido
      FROM CRED_TABLA_AMORTIZA_VARIABLE A,CRED_CREDITOS P
      WHERE A.NUMERO_CREDITO=P.NUMERO_CREDITO  
      AND A.CODIGO_EMPRESA=P.CODIGO_EMPRESA
      AND A.ESTADOCAL='P' AND NVL(A.ESTADO,'I')='E'
      AND TRUNC(A.FECFINCAL)<=TRUNC(SYSDATE)
      AND P.ESTADO_CRED = 'L'
      AND P.DEB_AUT ='S'
      --
      AND P.CODIGO_SOCIO NOT IN(
      select cred.codigo_socio
      from cred_creditos cred
      inner join conf_productos cf on cf.codigo_producto = cred.codigo_producto
      where cf.codigo_act_financiera = 2 
      and cred.codigo_socio = p.codigo_socio
      and cred.estado_cred not in ('L','E','C','N')
      and cred.codigo_producto = cf.codigo_producto
      and (cred.codigo_producto in (110,111,112,113,114,115,116)--credito x novacion
         or cred.credito_reestructurado in ('E','F'))
   
      and 1 = case when (select count(*) from capta_transacciones_tn tn, capta_cuentas_socios c
                         where  tn.cuen_numero_cuenta = c.cuen_numero_cuenta
                         and tn.codigo_producto = c.codigo_producto
                         and trunc(tn.movi_fecha_transa) = trunc(current_date)
                         and tn.codigo_producto = 1
                         and tn.deb_cre ='C'
                         and c.codigo_socio = cred.codigo_socio
                        ) > 0 then 1 else 0 end   
      )                   
      GROUP BY P.NUMERO_CREDITO
     ) ORDER BY dias_vencido desc;
      

    FOR PCE IN(
        SELECT * FROM CRED_PAGOSCRE_AUTOMAT_TEMPORAL
        ORDER BY DIAS_MORA DESC
    ) LOOP
        LN_SALDO_CUENTA :=0;
        LN_VALOR_APAGAR :=0;
        LN_NP :=0;
        LV_CREDITO :=NULL;

        LV_CREDITO:=LPAD(TO_CHAR(PCE.NUMERO_CREDITO),12,'0');
        SELECT CUEN_SALDO_DISP INTO LN_SALDO_CUENTA
        FROM CAPTA_CUENTAS_SOCIOS
        WHERE CUEN_NUMERO_CUENTA=PCE.CUENTAA AND CODIGO_PRODUCTO=1;
        LN_VALOR_APAGAR:=PCE.CAPITAL+PCE.INTERES+NVL(PCE.INTERES_1,0)+PCE.MORA+PCE.RUBROS+PCE.COSJUD+PCE.GESCOB+PCE.NOTIFICA;
        insert into PROCESOS_DIARIOS_LOGCREDITO values(0, LV_CREDITO || ' Cuenta ' || LN_SALDO_CUENTA || ' Debe Pagar ' || LN_VALOR_APAGAR);
        IF (LN_VALOR_APAGAR>0) AND (LN_SALDO_CUENTA>0 OR LN_SALDO_CUENTA>=LN_VALOR_APAGAR) THEN
          IF LN_SALDO_CUENTA<LN_VALOR_APAGAR THEN --Si el saldo de la cuenta es insuficiente solo abono el saldo de la cuenta
             LN_VALOR_APAGAR:=LN_SALDO_CUENTA;
          END IF;
          PK_CREDITO.P_PAGCREGENERA(PCE.SOCIO,PCE.NUMERO_CREDITO,PCE.CUOTAS,LN_VALOR_APAGAR,PCE.SUCURSAL,3,LN_NP,0,null,0,LV_E);
  
          IF LV_E IS NULL THEN
            PK_CREDITO.P_PAGCRECONT(LN_NP,LV_E);
            IF LV_E IS NULL THEN
              COMMIT;
            ELSE
              ROLLBACK;
              insert into PROCESOS_DIARIOS_LOGCREDITO values(0,LV_CREDITO || 'ERR CONT:' || LV_E);
              insert into procesos_diarios_errores values ('PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT','Proceso automatico de cobros de creditos.',substr(LV_E,1,1500),sysdate);
              
              commit;
            END IF;
          ELSE
            ROLLBACK;
            insert into PROCESOS_DIARIOS_LOGCREDITO values(0,LV_CREDITO || 'ERR GENPAG:' || LV_E);
            insert into procesos_diarios_errores values ('PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT','Proceso automatico de cobros de creditos.',substr(LV_E,1,1500),sysdate);
            commit;
          END IF;
        ELSE
          insert into PROCESOS_DIARIOS_LOGCREDITO values(0,LV_CREDITO || ' Valor menor a 5 dolares no se procede');
        END IF;
    END LOOP;

    DBMS_OUTPUT.put_line('CREDITOS VIGENTES' || TO_CHAR(SYSDATE,'DDMMYYYY HH24MISS'));
    insert into PROCESOS_DIARIOS_LOGCREDITO values(1,'CREDITOS VIGENTES ' || TO_CHAR(SYSDATE,'DDMMYYYY HH24MISS'));
    EXECUTE IMMEDIATE 'TRUNCATE TABLE CRED_PAGOSCRE_AUTOMAT_TEMPORAL';
    INSERT INTO CRED_PAGOSCRE_AUTOMAT_TEMPORAL  SELECT
      P.NUMERO_CREDITO,
      COUNT(*) CUOTAS,
      MAX(P.CODIGO_SOCIO) SOCIO,
      MAX(P.CODIGO_SUCURSAL) SUCURSAL,
      SUM(ROUND(NVL(A.CAPITALCAL,    0),2)) CAPITAL,
      SUM(ROUND(NVL(A.INTERESCAL,    0),2)) INTERES,
      SUM(ROUND(NVL(A.MORACAL   ,    0),2)) MORA,
      SUM(ROUND(NVL(A.RUBROSCAL ,    0),2)) RUBROS,
      MAX(ROUND(NVL(P.COSTO_JUDICIAL,0),2)) COSJUD,
      SUM(ROUND(NVL(A.GESTION_COBRO, 0),2)) GESCOB,
      MAX(ROUND(NVL(P.NOTIFICACIONES,0),2)) NOTIFICA,
      (SELECT NCUENTA FROM CRED_RELACION_CUENTAS_CAPTA
      WHERE NUMERO_CREDITO=P.NUMERO_CREDITO
      AND CODIGO_PRODUCTO=1  AND ACREDITA='S'
      AND ROWNUM=1) AS CUENTAA,
      SUM(ROUND(NVL(A.INTERES_1,    0),2))  INTERES_1, --AGREGADO EL 11/05/2020
        max(a.diasmoracal)dias_vencido
      FROM CRED_TABLA_AMORTIZA_VARIABLE A,CRED_CREDITOS P
      WHERE A.NUMERO_CREDITO=P.NUMERO_CREDITO  AND A.CODIGO_EMPRESA=P.CODIGO_EMPRESA
      AND P.DEB_AUT ='S'
      --AND A.NUMERO_CREDITO=178291  --quitar
      AND A.ESTADOCAL='P' AND NVL(A.ESTADO,'I')<>'E'
      AND TRUNC(A.FECFINCAL)<=TRUNC(SYSDATE)
      AND P.ESTADO_CRED = 'L'
       AND P.CODIGO_SOCIO NOT IN(
      select cred.codigo_socio
      from cred_creditos cred
      inner join conf_productos cf on cf.codigo_producto = cred.codigo_producto
      where cf.codigo_act_financiera = 2 
      and cred.codigo_socio = p.codigo_socio
      and cred.estado_cred not in ('L','E','C','N')
      and cred.codigo_producto = cf.codigo_producto
      and (cred.codigo_producto in (110,111,112,113,114,115,116)--credito x novacion
         or cred.credito_reestructurado in ('E','F'))
      and 1 = case when (select count(*) from capta_transacciones_tn tn, capta_cuentas_socios c
                         where  tn.cuen_numero_cuenta = c.cuen_numero_cuenta
                         and tn.codigo_producto = c.codigo_producto
                         and trunc(tn.movi_fecha_transa) = trunc(current_date)
                         and tn.codigo_producto = 1
                         and tn.deb_cre ='C'
                         and c.codigo_socio = cred.codigo_socio
                        ) > 0 then 1 else 0 end   
      )
      GROUP BY P.NUMERO_CREDITO
      ORDER BY P.NUMERO_CREDITO;

    FOR PCI IN(
        SELECT * FROM CRED_PAGOSCRE_AUTOMAT_TEMPORAL
        ORDER BY DIAS_MORA DESC
    ) LOOP
        LN_SALDO_CUENTA :=0;
        LN_VALOR_APAGAR :=0;
        LN_NP :=0;
        LV_CREDITO :=NULL;

        LV_CREDITO:=LPAD(TO_CHAR(PCI.NUMERO_CREDITO),12,'0');
        SELECT CUEN_SALDO_DISP INTO LN_SALDO_CUENTA
        FROM CAPTA_CUENTAS_SOCIOS
        WHERE CUEN_NUMERO_CUENTA=PCI.CUENTAA AND CODIGO_PRODUCTO=1;
        LN_VALOR_APAGAR:=PCI.CAPITAL+PCI.INTERES+NVL(PCI.INTERES_1,0)+PCI.MORA+PCI.RUBROS+PCI.COSJUD+PCI.GESCOB+PCI.NOTIFICA;
        insert into PROCESOS_DIARIOS_LOGCREDITO values(1, LV_CREDITO || ' Cuenta ' || LN_SALDO_CUENTA || ' Debe Pagar ' || LN_VALOR_APAGAR);
        IF (LN_VALOR_APAGAR>0) AND (LN_SALDO_CUENTA>0 OR LN_SALDO_CUENTA>=LN_VALOR_APAGAR) THEN
          IF LN_SALDO_CUENTA<LN_VALOR_APAGAR THEN --Si el saldo de la cuenta es insuficiente solo abono el saldo de la cuenta
             LN_VALOR_APAGAR:=LN_SALDO_CUENTA;
          END IF;
          PK_CREDITO.P_PAGCREGENERA(PCI.SOCIO,PCI.NUMERO_CREDITO,PCI.CUOTAS,LN_VALOR_APAGAR,PCI.SUCURSAL,3,LN_NP,0,null,0,LV_E);
          IF LV_E IS NULL THEN
            PK_CREDITO.P_PAGCRECONT(LN_NP,LV_E);
            IF LV_E IS NULL THEN
              COMMIT;
            ELSE
              ROLLBACK;
              insert into PROCESOS_DIARIOS_LOGCREDITO values(1,LV_CREDITO || 'ERR CONT:' || LV_E);
              insert into procesos_diarios_errores values ('PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT','Proceso automatico de cobros de creditos.',substr(LV_E,1,1500),sysdate);
              commit;
            END IF;
          ELSE
            ROLLBACK;
            insert into PROCESOS_DIARIOS_LOGCREDITO values(1,LV_CREDITO || 'ERR GENPAG:' || LV_E);
            insert into procesos_diarios_errores values ('PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT','Proceso automatico de cobros de creditos.',substr(LV_E,1,1500),sysdate);
            commit;
          END IF;
        ELSE
          insert into PROCESOS_DIARIOS_LOGCREDITO values(1,LV_CREDITO || ' Valor menor a 5 dolares no se procede');
        END IF;
    END LOOP;
    insert into PROCESOS_DIARIOS_LOGCREDITO values(1,'ok' || TO_CHAR(SYSDATE,'DDMMYYYY HH24MISS'));
    insert into PROCESOS_DIARIOS_EXITO values('PAGOS AUTOMATICOS','Pagos Automticos Satisfactoriamente...',sysdate);
    commit;
    DBMS_OUTPUT.put_line('OK...' || TO_CHAR(SYSDATE,'DDMMYYYY HH24MISS'));
    
    
                              
  EXCEPTION WHEN OTHERS THEN
    ROLLBACK;
    LV_CREDITO:='ERR. EN CRED. #: ' || LV_CREDITO || ' revice en PROCESOS_DIARIOS_LOGCREDITO ' || SQLERRM;
    PV_ERROR:=LV_CREDITO;
    insert into procesos_diarios_errores values ('PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT','Proceso automatico de cobros de creditos.',substr(PV_ERROR,1,1500),sysdate);
    commit;
  END P_PAGCREAUT;


/*
SET SERVEROUTPUT ON;
DECLARE
  LV_E VARCHAR2(500);
BEGIN
  PK_PROCESOS_AUTOMATICOS.PK_CREDITO.P_PAGCREAUT(LV_E);
  DBMS_OUTPUT.put_line(NVL(LV_E,'OK'));
END;
*/

 --===================================================================================================  
  --===================================================================================================  
  ---------PROCESO PAGOS DE CREDITO SOLUCION (PRECANCELACION )------ 
 
PROCEDURE P_PAGCREAUT_CREDSOL(PV_ERROR OUT VARCHAR2)
  IS
    LN_SALDO_CUENTA NUMBER(16,2):=0;
    LN_VALOR_APAGAR NUMBER(16,2):=0;
    LV_E VARCHAR2(500):=NULL;
    LN_NP number:=0;
    LV_CREDITO VARCHAR2(1000):=NULL;
    Ln_ValidaInicioDia          number(3):=0;
    c_sqlstm                    integer;
    Ok                          integer;
    
  BEGIN
    --VALIDO SI CORRIO LOS PROCESOS EL DIA DE EJECUCION
    BEGIN
      SELECT PRAU_CODIGO into Ln_ValidaInicioDia FROM sifv_control_procesos_auto
      where PRAU_CODIGO=99 
      AND TRUNC(FECHA_PROCESO) = TRUNC(SYSDATE);
    EXCEPTION WHEN NO_DATA_FOUND THEN
      Ln_ValidaInicioDia := 0;      
    END;  
    if Ln_ValidaInicioDia <> 99 then
        insert into sifv_control_procesos_auto values (0, --no corrio los procesos del dia anterior
                                                       'No se ejecutaron los pagos automaticos del dia '||SYSDATE,
                                                       '00:00:00',
                                                       '00:00:00',
                                                       sysdate,
                                                       'N',
                                                       sysdate);
        c_sqlstm := dbms_sql.open_cursor;
        dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
        Ok := dbms_sql.execute ( c_sqlstm );

        return;
    end if;       
 
   PV_ERROR:=NULL;
    EXECUTE IMMEDIATE 'TRUNCATE TABLE PROCESOS_DIARIOS_LOGCREDITO';
    DBMS_OUTPUT.put_line('CREDITOS VENCIDOS' || TO_CHAR(SYSDATE,'DDMMYYYY HH24MISS'));
    insert into PROCESOS_DIARIOS_LOGCREDITO values(0,'CREDITOS VENCIDOS' || TO_CHAR(SYSDATE,'DDMMYYYY HH24MISS'));
    EXECUTE IMMEDIATE 'TRUNCATE TABLE CRED_PAGOSCRE_AUTOMAT_TEMPORAL';
    INSERT INTO CRED_PAGOSCRE_AUTOMAT_TEMPORAL  
   SELECT
      P.NUMERO_CREDITO,
      COUNT(*) CUOTAS,
      MAX(P.CODIGO_SOCIO) SOCIO,
      MAX(P.CODIGO_SUCURSAL) SUCURSAL,
      SUM(ROUND(NVL(A.CAPITALCAL,    0),2)) CAPITAL,
      SUM(ROUND(NVL(A.INTERESCAL,    0),2)) INTERES,
      SUM(ROUND(NVL(A.MORACAL   ,    0),2)) MORA,
      SUM(ROUND(NVL(A.RUBROSCAL ,    0),2)) RUBROS,
      MAX(ROUND(NVL(P.COSTO_JUDICIAL,0),2)) COSJUD,
      SUM(ROUND(NVL(A.GESTION_COBRO, 0),2)) GESCOB,
      MAX(ROUND(NVL(P.NOTIFICACIONES,0),2)) NOTIFICA,
      (SELECT NCUENTA FROM CRED_RELACION_CUENTAS_CAPTA
      WHERE NUMERO_CREDITO=P.NUMERO_CREDITO
      AND CODIGO_PRODUCTO=1  AND ACREDITA='S'
      AND ROWNUM=1) AS CUENTAA,
      SUM(ROUND(NVL(A.INTERES_1,    0),2)) INTERES_1,
      max(a.diasmoracal)dias_vencido
      FROM CRED_TABLA_AMORTIZA_VARIABLE A,CRED_CREDITOS P
      WHERE A.NUMERO_CREDITO=P.NUMERO_CREDITO  AND A.CODIGO_EMPRESA=P.CODIGO_EMPRESA
      AND A.ESTADOCAL='P'
      AND P.ESTADO_CRED = 'L'
      AND P.DEB_AUT ='S'
      AND P.CODIGO_PRODUCTO = 15
   --   AND A.NUMERO_CREDITO=127890   --quitar000000085179
      GROUP BY P.NUMERO_CREDITO
      ORDER BY P.NUMERO_CREDITO;
      ------------------------
    FOR PCE IN(
        SELECT * FROM CRED_PAGOSCRE_AUTOMAT_TEMPORAL
         ORDER BY DIAS_MORA DESC
    ) LOOP
        LN_SALDO_CUENTA :=0;
        LN_VALOR_APAGAR :=0;
        LN_NP :=0;
        LV_CREDITO :=NULL;

        LV_CREDITO:=LPAD(TO_CHAR(PCE.NUMERO_CREDITO),12,'0');
        SELECT CUEN_SALDO_DISP INTO LN_SALDO_CUENTA
        FROM CAPTA_CUENTAS_SOCIOS
        WHERE CUEN_NUMERO_CUENTA=PCE.CUENTAA AND CODIGO_PRODUCTO=1;
        LN_VALOR_APAGAR:=PCE.CAPITAL+PCE.INTERES+PCE.INTERES_1+PCE.MORA+PCE.RUBROS+PCE.COSJUD+PCE.GESCOB+PCE.NOTIFICA;
        insert into PROCESOS_DIARIOS_LOGCREDITO values(0, LV_CREDITO || ' Cuenta ' || LN_SALDO_CUENTA || ' Debe Pagar ' || LN_VALOR_APAGAR);
        IF (LN_VALOR_APAGAR>0) AND LN_SALDO_CUENTA>0 AND LN_SALDO_CUENTA>=LN_VALOR_APAGAR THEN
          PK_CREDITO.P_PAGCREGENERA(PCE.SOCIO,PCE.NUMERO_CREDITO,PCE.CUOTAS,LN_VALOR_APAGAR,PCE.SUCURSAL,3,LN_NP,0,null,0,LV_E);
         IF LV_E IS NULL THEN
            PK_CREDITO.P_PAGCRECONT(LN_NP,LV_E);
            IF LV_E IS NULL THEN
              COMMIT;
            ELSE
              ROLLBACK;
              insert into PROCESOS_DIARIOS_LOGCREDITO values(0,LV_CREDITO || 'ERR CONT:' || LV_E);
              insert into procesos_diarios_errores values ('PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT_CREDSOL','Proceso automatico de cobros de creditos.',substr(LV_E,1,1500),sysdate);
              
              commit;
            END IF;
          ELSE
            ROLLBACK;
            insert into PROCESOS_DIARIOS_LOGCREDITO values(0,LV_CREDITO || 'ERR GENPAG:' || LV_E);
            insert into procesos_diarios_errores values ('PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT_CREDSOL','Proceso automatico de cobros de creditos.',substr(LV_E,1,1500),sysdate);
            commit;
          END IF;
        ELSE
          insert into PROCESOS_DIARIOS_LOGCREDITO values(0,LV_CREDITO || ' Valor menor a 5 dolares no se procede');
        END IF;
    END LOOP;

  EXCEPTION WHEN OTHERS THEN
    ROLLBACK;
    LV_CREDITO:='ERR. EN CRED. #: ' || LV_CREDITO || ' revice en PROCESOS_DIARIOS_LOGCREDITO ' || SQLERRM;
    PV_ERROR:=LV_CREDITO;
    insert into procesos_diarios_errores values ('PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT_CREDSOL','Proceso automatico de cobros de creditos.',substr(PV_ERROR,1,1500),sysdate);
    commit;
  END P_PAGCREAUT_CREDSOL;
  --===================================================================================================  
  --===================================================================================================  
  --ACT. ESTE PROCESO EL 28-nov-2016 MV..
  PROCEDURE P_RESACP(fecha  in date, PV_ERR out VARCHAR2) is
  begin
   
    --MOD. EL 12/05/2020 MV.  
    --RESPALDA LA TABLA DE AMORTIZACION VARIABLE INTEGRA
    INSERT INTO HISTO_TABLA_AMORTIZA_VARIABLE
    select numero_credito, codigo_empresa, ordencal, fecinical, fecfincal, saldocal, capitalcal, interescal, diasintcal, fechaintcal, moracal, diasmoracal, fechamoracal, 
    rubroscal, totalcal, estadocal, estado,fecha ,  gestion_cobro, NVL(INTERES_1,0) 
    FROM CRED_TABLA_AMORTIZA_VARIABLE TV;
    
    --MOD. EL 12/05/2020 MV.      
    insert into CRED_HISTORIAL_REC_CARTERA
    (CODIGO_SUCURSAL,NUMERO_CREDITO,ORDEN,FECINI,FECFIN,CAPITAL,CAPITALPAGSEG,ESTADO_CARSEG,
    ESTADOSEC,CODIGO_PERIOC,INTACT,FCALHAS,FGENERA,MORACT,DIAMORACT,RUBACT,CODIGO_GRUPO,DIAS_GRACIA, INTERES_1)
    select CODIGO_SUCURSAL,A.NUMERO_CREDITO,ORDENCAL,FECINICAL,FECFINCAL,CAPITALCAL,0,NVL(A.ESTADO,'I'),
    'P', CODIGO_PERIOC,INTERESCAL,fecha,fecha,MORACAL,DIASMORACAL,RUBROSCAL,p.codigo_grupo,
   (select dias_declara_vencido from cred_grupo_segmentos_credito where codigo_grupo=p.codigo_grupo) dias_gracia,
    NVL(INTERES_1,0)
    from CRED_TABLA_AMORTIZA_VARIABLE a,CRED_CREDITOS p
    where a.numero_credito=p.numero_credito
    AND A.ESTADOCAL='P';  
    
  
    
    --GENERA EL HISTORICO DE ESTADOS DE LA CARTERA VIGENTE, CASTIGADA, VENCIDA.
    INSERT INTO CRED_HIST_ESTADO_CARTERA
    SELECT TRUNC(SYSDATE)  FGENERA, NUMERO_CREDITO,CODIGO_GRUPO,JUDICIAL,CODIGO_SUCURSAL,OFICRE,
    (SELECT Z.ESTADO FROM CRED_TABLA_AMORTIZA_VARIABLE Z
    WHERE  NUMERO_CREDITO=CC.NUMERO_CREDITO AND ESTADOCAL='P' AND
    ORDENCAL=(SELECT MIN(ORDENCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE J
    WHERE NUMERO_CREDITO=CC.NUMERO_CREDITO AND ESTADOCAL='P')) ESTADO_CARTERA,
    (SELECT MIN(ORDENCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE T
    WHERE NUMERO_CREDITO=CC.NUMERO_CREDITO AND ESTADOCAL='P') PRIMERA_CUOTA_PEND,
    (SELECT SUM(CAPITALCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE
    WHERE NUMERO_CREDITO=CC.NUMERO_CREDITO AND ESTADOCAL='P') SALDO_CAPITAL,
    (SELECT SUM(INTERESCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE
    WHERE NUMERO_CREDITO=CC.NUMERO_CREDITO AND ESTADOCAL='P') SALDO_INTERES,
    (SELECT SUM(RUBROSCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE
    WHERE NUMERO_CREDITO=CC.NUMERO_CREDITO AND ESTADOCAL='P') SALDO_RUBROS,
    (SELECT SUM(NVL(INTERES_1,0)) FROM CRED_TABLA_AMORTIZA_VARIABLE
    WHERE NUMERO_CREDITO=CC.NUMERO_CREDITO AND ESTADOCAL='P') SALDO_INTERES_1
    FROM CRED_CREDITOS CC WHERE ESTADO_CRED='L';
    --FIN MOD. 12/05/2020

    --calcula los dias del estado en vencido considerando los dias de gracia  --mod. por M.V. EL 29-SEP_2016
    update CRED_HISTORIAL_REC_CARTERA
    set DIASSEG=DECODE(ESTADO_CARSEG,'E',(TRUNC(fecha)-DIAS_GRACIA) -TRUNC(FECFIN)  ,TRUNC(FECFIN)-TRUNC(fecha))
    where trunc(FGENERA)=trunc(fecha);
    

    -- considera los dias reales de mora para que pasen al segmento que corresponde
    /*
    update CRED_HISTORIAL_REC_CARTERA
    set DIASSEG=DECODE(ESTADO_CARSEG,'E',TRUNC(fecha)-TRUNC(FECFIN)  ,TRUNC(FECFIN)-TRUNC(fecha))
    where trunc(FGENERA)=trunc(fecha);
    */

    UPDATE CRED_HISTORIAL_REC_CARTERA
    SET DIASSEG=CASE WHEN DIASSEG<1 THEN 1 ELSE DIASSEG END
    where trunc(FGENERA)=trunc(fecha);

    PV_ERR:=NULL;
    INSERT INTO PROCESOS_DIARIOS_EXITO VALUES('P_RESACP','Ok. RESPALDA AMORTIZACAL PENDIENTES',SYSDATE);

  EXCEPTION WHEN OTHERS THEN
    PV_ERR:=SQLERRM;
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_RESACP','RESPALDA CRED_TABLA_AMORTIZA_VARIABLE PENDIENTES',PV_ERR,sysdate);
    commit;
  /*
  set serveroutput on;
  declare
  lv_e varchar2(500);
  begin
  PK_PROCESOS_AUTOMATICOS.P_RESACP(trunc(sysdate),lv_e);
  dbms_output.put_line(nvl(lv_e,'OK'));
  end;
  */

  end P_RESACP;

  --===================================================================================================
  --===================================================================================================

  PROCEDURE P_HISTORIAL_PRESTAMOS (fecha in date, LV_ERROR OUT VARCHAR2,TEMPORAL BOOLEAN)IS
    CAPITAL_A NUMBER;
    INTERES_A NUMBER;
    MORA_A NUMBER;
    RUBROS_A NUMBER;
    GESTIONC_A NUMBER;

    CAPITAL_P NUMBER;
    INTERES_P NUMBER;
    MORA_P NUMBER;
    RUBROS_P NUMBER;
    COSTOJUD_P NUMBER;
    NOTIFICA_P NUMBER;
    GESTIONC_P NUMBER;
    CUOTAS_PEN varchar2(2000);

    CREDITO NUMBER;
    CAPITAL_EM NUMBER(16,2);
    CAPITAL_VE NUMBER(16,2);
    CUOTAS_EM NUMBER(16,2);
    DIAS_EM NUMBER(16);
    CUOTAS_VE NUMBER(16,2);
    VAL_SOLCA NUMBER(16,2);
    VAL_RUBROS NUMBER(16,2);
    VAL_CAPITAL NUMBER(16,2);
    VAL_RESE NUMBER(16,2);
    RANGO_CARTERA NUMBER(10,2);

    FECHA_GENERA DATE:=fecha;
    LN_INTERES_A    NUMBER(16,2):=0; --MOD. 19/05/2020
    LN_INTERES_1_PAGADO NUMBER(16,2):=NULL; --MOD. 19/05/2020
    Ln_usuario_cobranzas     number:=0;
    ln_codigo_abogado        number:=0;
    Ln_usuario_contact       number:=0;
  BEGIN
    LV_ERROR:=NULL;
    IF TEMPORAL=true THEN
      delete from CRED_HISTO_CREDITOS_TEMPORAL;
    end if;
    FOR CP IN(SELECT * 
              FROM CRED_CREDITOS 
              WHERE (FECHA_CREDITO)<=TRUNC(FECHA_GENERA)
              and ESTADO_CRED in ('L','C'))
    LOOP
      --14/07/2021
      begin
        select codigo_usuario
        into Ln_usuario_cobranzas
        from cred_usuarios_cobranzas
        where numero_credito=cp.numero_credito
        and bandeja in(2,4);
      exception when others then
        Ln_usuario_cobranzas:=0;
      end;
      
      --31/08/2021
      begin
        select codigo_usuario
        into Ln_usuario_contact
        from cred_usuarios_cobranzas
        where numero_credito=cp.numero_credito
        and bandeja=1;
      exception when others then
        Ln_usuario_contact:=0;
      end;      
      --
      
      --6/08/2021 --para asignar el abogado.
      begin
        select 
        (select abo_codigo from cred_detalle_costos_judiciales where numero_credito=cj.numero_credito and cj_numero=cj.cj_numero) codigo_abogado
        into ln_codigo_abogado
        from cred_cab_costos_judiciales cj
        where cj.numero_credito=cp.numero_credito
        and cj_fecha=(
        select max(cj_fecha)
        from cred_cab_costos_judiciales cj
        where cj.numero_credito=cp.numero_credito
        ) and rownum=1;       
      exception when others then
        ln_codigo_abogado:=0;
      end; 
      --
           
      CREDITO:=CP.NUMERO_CREDITO;

      SELECT SUM(VALOR_TOT)   INTO VAL_SOLCA
      FROM CRED_IMPUESTOS_CREDITO WHERE NUMERO_CREDITO=CP.NUMERO_CREDITO
      AND CODIGO_TIPO_IMPUESTO=1;

      SELECT SUM(VALOR_TOT) INTO VAL_RUBROS
      FROM CRED_RUBROS_CREDITO WHERE NUMERO_CREDITO=CP.NUMERO_CREDITO;


      SELECT SUM(VALOR_TOT) INTO VAL_CAPITAL
      FROM CRED_RUBROS_CREDITO WHERE NUMERO_CREDITO=CP.NUMERO_CREDITO
      AND CODIGO_OT_RUB_AD=1;

      SELECT SUM(VALOR_TOT) INTO VAL_RESE
      FROM CRED_RUBROS_CREDITO WHERE NUMERO_CREDITO=CP.NUMERO_CREDITO
      AND CODIGO_OT_RUB_AD=2;

      SELECT SUM(CAPITALCAL),SUM(INTERESCAL),SUM(MORACAL),SUM(RUBROSCAL) ,SUM(GESTION_COBRO), SUM(INTERES_1)
      INTO CAPITAL_A,INTERES_A,MORA_A,RUBROS_A,GESTIONC_A, LN_INTERES_A ----MOD. 19/05/2020
      FROM CRED_TABLA_AMORTIZA_VARIABLE
      WHERE NUMERO_CREDITO=CP.NUMERO_CREDITO
      AND ESTADOCAL='P';
    
      SELECT SUM(CAPITALCAL),COUNT(*),MAX(CASE WHEN CAPITALCAL >0 THEN DIASMORACAL END) INTO CAPITAL_EM,CUOTAS_EM,DIAS_EM
      FROM CRED_TABLA_AMORTIZA_VARIABLE
      WHERE NUMERO_CREDITO=CP.NUMERO_CREDITO
      AND ESTADOCAL='P'
      AND TRUNC(FECFINCAL)<TRUNC(FECHA_GENERA);
      DIAS_EM:=NVL(DIAS_EM,0);

      RANGO_CARTERA:=CASE WHEN DIAS_EM<=7 THEN 7 ELSE
                        CASE WHEN DIAS_EM>7 AND DIAS_EM<=15 THEN 8.15 ELSE
                          CASE WHEN DIAS_EM>15 AND DIAS_EM<=30 THEN 16.30 ELSE
                            CASE WHEN DIAS_EM>30 AND DIAS_EM<=60 THEN 31.60 ELSE
                                 CASE WHEN DIAS_EM>60 AND DIAS_EM<=90 THEN 61.90 ELSE
                                      CASE WHEN DIAS_EM>90 AND DIAS_EM<=180 THEN 91.180 ELSE
                                           CASE WHEN DIAS_EM>180 AND DIAS_EM<=360 THEN 181.360 ELSE
                                                CASE WHEN DIAS_EM>360 THEN DIAS_EM  END
                                           END
                                      END
                                 END
                            END
                          END
                        END
                      END;

      SELECT SUM(CAPITALCAL),COUNT(*) INTO CAPITAL_VE,CUOTAS_VE
      FROM CRED_TABLA_AMORTIZA_VARIABLE
      WHERE NUMERO_CREDITO=CP.NUMERO_CREDITO
      AND ESTADOCAL='P'
      AND TRUNC(FECFINCAL)<TRUNC(FECHA_GENERA);

      SELECT SUM(CAPITAL),SUM(INTERES),SUM(MORA),SUM(RUBROS),SUM(COSTOS_JUDICIALES),SUM(NOTIFICACIONES),SUM(GESTION_COBRO), sum(nvl(interes_1,0))
      INTO CAPITAL_P,INTERES_P,MORA_P,RUBROS_P,COSTOJUD_P,NOTIFICA_P,GESTIONC_P, LN_INTERES_1_PAGADO --MOD. 19/05/2020
      FROM CRED_CABECERA_PAGOS_CREDITO
      WHERE NUMERO_CREDITO=CP.NUMERO_CREDITO;

      CUOTAS_PEN:='';
      FOR C IN (SELECT ORDENCAL  FROM CRED_TABLA_AMORTIZA_VARIABLE
       WHERE NUMERO_CREDITO=CP.NUMERO_CREDITO  AND ESTADOCAL='P' ORDER BY ORDENCAL)
      LOOP
        CUOTAS_PEN:=CUOTAS_PEN || TO_CHAR(C.ORDENCAL) || '-' ;
      END LOOP;
      CUOTAS_PEN:=substr(CUOTAS_PEN,1,999);
      IF TEMPORAL=FALSE THEN
        INSERT INTO CRED_HISTORIAL_CREDITOS VALUES(
          CP.NUMERO_CREDITO,CP.CODIGO_EMPRESA,CP.CODIGO_ACT_FINANCIERA,CP.CODIGO_TIPO_CLI,
          CP.CODIGO_MONEDA,CP.CODIGO_PRODUCTO,CP.CODIGO_SOCIO,CP.FECHA_CREDITO,
          CP.CODIGO_PERIOC,CP.NUM_CUOTAS,CP.TASA_INTERES,CP.MORA,CP.TOT_DIAS_MORA,
          CP.TOT_NUM_MORAS,CP.ESTADO_CRED,CP.OFICRE,CP.CODIGO_SUCURSAL,
          CP.INTERES_FIJO,CP.JUDICIAL,CP.CODIGO_GRUPO,
          CP.CANT_SOLI,CP.MONTO_REAL,CP.MONTO_ACREDITADO,
          NVL(CAPITAL_A,0),NVL(INTERES_A,0),NVL(MORA_A,0),NVL(RUBROS_A,0),
          nvl(CP.COSTO_JUDICIAL,0),nvl(CP.NOTIFICACIONES,0),nvl(GESTIONC_A,0),
          NVL(CAPITAL_P,0),NVL(INTERES_P,0),NVL(MORA_P,0),NVL(RUBROS_P,0),
          NVL(COSTOJUD_P,0),NVL(NOTIFICA_P,0),NVL(GESTIONC_P,0),
          NVL(CUOTAS_PEN,0),FECHA_GENERA,NVL(CAPITAL_EM,0),NVL(CAPITAL_VE,0),
          CP.CODIGO_USUARIO,NVL(VAL_SOLCA,0),NVL(VAL_RUBROS,0),NVL(VAL_CAPITAL,0),NVL(VAL_RESE,0),
          nvl(CUOTAS_EM,0),nvl(CUOTAS_VE,0),nvl(DIAS_EM,0),RANGO_CARTERA,
          CP.CODIGO_DESTINO_FINANCIERO,
          LN_INTERES_A, --MOD. 19/05/2020
          LN_INTERES_1_PAGADO, --MOD. 19/05/2020
          Ln_usuario_cobranzas, --usuario cobranzas
          ln_codigo_abogado, --usuario abogado
          Ln_usuario_contact --usuario contact center
        );
      ELSE
        INSERT INTO CRED_HISTO_CREDITOS_TEMPORAL VALUES(
          CP.NUMERO_CREDITO,CP.CODIGO_EMPRESA,CP.CODIGO_ACT_FINANCIERA,CP.CODIGO_TIPO_CLI,
          CP.CODIGO_MONEDA,CP.CODIGO_PRODUCTO,CP.CODIGO_SOCIO,CP.FECHA_CREDITO,
          CP.CODIGO_PERIOC,CP.NUM_CUOTAS,CP.TASA_INTERES,CP.MORA,CP.TOT_DIAS_MORA,
          CP.TOT_NUM_MORAS,CP.ESTADO_CRED,CP.OFICRE,CP.CODIGO_SUCURSAL,
          CP.INTERES_FIJO,CP.JUDICIAL,CP.CODIGO_GRUPO,
          CP.CANT_SOLI,CP.MONTO_REAL,CP.MONTO_ACREDITADO,
          NVL(CAPITAL_A,0),NVL(INTERES_A,0),NVL(MORA_A,0),NVL(RUBROS_A,0),
          nvl(CP.COSTO_JUDICIAL,0),nvl(CP.NOTIFICACIONES,0),nvl(GESTIONC_A,0),
          NVL(CAPITAL_P,0),NVL(INTERES_P,0),NVL(MORA_P,0),NVL(RUBROS_P,0),
          NVL(COSTOJUD_P,0),NVL(NOTIFICA_P,0),NVL(GESTIONC_P,0),
          NVL(CUOTAS_PEN,0),FECHA_GENERA,NVL(CAPITAL_EM,0),NVL(CAPITAL_VE,0),
          CP.CODIGO_USUARIO,NVL(VAL_SOLCA,0),NVL(VAL_RUBROS,0),NVL(VAL_CAPITAL,0),NVL(VAL_RESE,0),
          nvl(CUOTAS_EM,0),nvl(CUOTAS_VE,0),nvl(DIAS_EM,0),RANGO_CARTERA,
          CP.CODIGO_DESTINO_FINANCIERO,
          LN_INTERES_A, --MOD. 19/05/2020
          LN_INTERES_1_PAGADO, --MOD. 19/05/2020
          Ln_usuario_cobranzas, --usuario cobranzas
          ln_codigo_abogado,  --usuario abogado
          Ln_usuario_contact --usuario contact center
        );
      END IF;
    END LOOP;
    insert into PROCESOS_DIARIOS_EXITO values ('P_HISTORIAL_PRESTAMOS','Ok. Historial de Prestamos....',SYSDATE);
  EXCEPTION WHEN OTHERS THEN
        LV_ERROR:=CREDITO || ' ' || sqlerrm;
        rollback;
        insert into PROCESOS_DIARIOS_ERRORES values('P_HISTORIAL_PRESTAMOS','Historial de Prestamos..',LV_ERROR,SYSDATE);
        commit;
  /*
  set serveroutput on;
  declare
  lv_e varchar2(500);
  begin
  PK_PROCESOS_AUTOMATICOS.P_HISTORIAL_PRESTAMOS(trunc(sysdate),lv_e,false);
  dbms_output.put_line(nvl(lv_e,'OK'));
  end;
  */

  END P_HISTORIAL_PRESTAMOS;


  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_HISMOVSUCSOCIO ( Pd_FechaSistema in Date, Pv_CodigoError out Varchar2) 
  IS
      ln_codigo_sucursal_transa number(16,2);
      Lv_CodigoError       Varchar2(200);    
  BEGIN
        -- Procedimiento que genera un historial diario de todos los movimientos
        -- colocando la sucursal donde corresponde el socio.
        -- Este proceso se ejecuta todos los dias.
        
        for C in (Select CAPTA_CUENTAS_SOCIOS.codigo_socio,
                  (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(CAPTA_CUENTAS_SOCIOS.codigo_socio)) ss) codigo_sucursal,
                  movi_fecha_transa,
                  CAPTA_TRANSACCIONES_TN.cuen_numero_cuenta,abreviado,movi_total_transa,
                  CAPTA_TRANSACCIONES_TN.codigo_sucursal as sucursal_transa,
                  CAPTA_TRANSACCIONES_TN.codigo_movimiento
                  from CAPTA_TRANSACCIONES_TN,CAPTA_CUENTAS_SOCIOS
                  Where trunc(movi_fecha_transa)=TRUNC(Pd_FechaSistema)
                  --And movimientos.codigo_producto=1 
                  and CAPTA_TRANSACCIONES_TN.cuen_numero_cuenta=CAPTA_CUENTAS_SOCIOS.cuen_numero_cuenta 
                  and CAPTA_TRANSACCIONES_TN.codigo_producto=CAPTA_CUENTAS_SOCIOS.codigo_producto
  --                and movimientos.cuen_numero_cuenta='1101803'
                  ) loop 
                  
                  ln_codigo_sucursal_transa:=0;
                                  
                  begin
                    SELECT 
                      codigo_sucursal
                      into ln_codigo_sucursal_transa
                      FROM (
                      select codigo_sucursal_ultimo,fecha_cambio_sucursal,codigo_sucursal 
                      from SOCIOS_HISTO_CAMBIO_SUCURSAL 
                      where codigo_socio=c.codigo_socio
                      and not codigo_usuario_cambio is null
                      and fecha_cambio_sucursal>c.movi_fecha_transa
                      ORDER BY FECHA_CAMBIO_SUCURSAL
                    ) WHERE ROWNUM=1;
                    
                  exception when others then
                      ln_codigo_sucursal_transa:=0;
                  end;
                  
                 -- inserta datos en tabla temporal de reporte
                 if ln_codigo_sucursal_transa=0 then
                    ln_codigo_sucursal_transa:=c.codigo_sucursal;
                 end if;
                 
                 insert into SOCIOS_HISTORIAL_MOVIMIENTOS values
                  (
                    ln_codigo_sucursal_transa, -- codigo sucursal donde estaba el socio en el momento de la transaccion.
                    c.movi_total_transa,
                    c.CODIGO_SOCIO,
                    c.sucursal_transa,         -- codigo de sucursal donde se hizo la transaccion.         
                    c.movi_fecha_transa,
                    c.CODIGO_MOVIMIENTO,
                    c.abreviado
                  );
                 
                 if Lv_CodigoError is not null then
                    Pv_CodigoError := Lv_CodigoError;
                    dbms_output.put_line(lv_codigoerror ); 
                    return;
                 end if;
        end loop;
        insert into PROCESOS_DIARIOS_EXITO values('P_HISMOVSUCSOCIO','Ok. Historial de Movimientos por Sucursal del Socio.',sysdate);
  EXCEPTION WHEN OTHERS THEN
    rollback;
    Pv_CodigoError := sqlerrm;               
    insert into PROCESOS_DIARIOS_ERRORES values('P_HISMOVSUCSOCIO','Historial de Movimientos por Sucursal del Socio',Pv_CodigoError,sysdate);
    commit;
/*
sql> set serveroutput on 
declare
  e  varchar2(200);
begin
  PK_PROCESOS_AUTOMATICOS.P_HisMovSucSocio ( SYSDATE,e );
  dbms_output.put_line(e);
end;*/

  END P_HISMOVSUCSOCIO;


  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CREDIREPORT(pd_fecha in date,pv_err out varchar2) 
  is
    lv_mcli_lugar_dir varchar2(500);
    lv_direccion varchar2(500);
    lv_telefono varchar2(500);
    lv_provincia varchar2(500);
    lv_ciudad varchar2(500);
  begin
/*
    P_ERMCREDITO( pd_fecha, pv_err);
    if pv_err is not null then
        return;
    else
        commit;
    end if;
    delete from CRED_CREDIREPORT;
    insert into CRED_CREDIREPORT
    select
    to_char(e.fechacorte,'dd/mm/yy'),
    c.mcli_apellido_pat || ' ' || c.mcli_apellido_mat || ' ' || c.mcli_nombres,
    e.tipid,
    c.mcli_numero_id,
    to_char(c.mcli_fecnaci,'dd/mm/yy'),
    c.mcli_sexo,
    'direccion',
    'telefono',
    'provincia',
    'ciudad',
    p.monto_real,
    to_char(p.fecha_credito,'dd/mm/yyyy'),
    to_char(e.fecven,'dd/mm/yyyy'),
    p.numero_credito,
    'TITULAR',
    p.codigo_producto,
  --  g.descripcion_grupo,
  --  g.codigo_super,
    e.calcenrie,
    e.salvig,
    e.salndev,
    e.salven,
    p.costo_judicial,
    e.salcas,
    e.saltot,
    e.diasvencido,
    c.codigo_socio,
    p.numero_credito
    from erm_credito e,CRED_CREDITOS p,SOCIOS c,CRED_GRUPO_SEGMENTOS_CREDITO g
    where e.numoper=p.numero_credito
    and p.codigo_socio=c.codigo_socio
    and p.codigo_grupo=g.codigo_grupo;
    commit;
    for c in (
      select * from CRED_CREDIREPORT
    ) loop
      begin
        select *
        into lv_mcli_lugar_dir,lv_telefono,lv_direccion
        from
        (
          select mcli_lugar_dir,mcli_telefonos,decode(tipo_sector,'R',mcli_sector,mcli_calle_prin || ' ' || mcli_calle_secu || ' ' || MCLI_NUMEROCASA )
          from SOCIOS_DIRECCIONES
          where codigo_socio=c.codigo_socio
          order by fecha_ingreso
        )where rownum=1;
      exception when others then
        lv_mcli_lugar_dir:='000000';
        lv_telefono:='telefono';
        lv_direccion:='direccion';
      end;
        begin
          select descripcion
          into lv_provincia
          from SOCIOS_LUGARES
          where codigo=substr(lv_mcli_lugar_dir,1,4);
        exception when others then
          lv_provincia:='Provincia';
        end;
        begin
          select descripcion
          into lv_ciudad
          from SOCIOS_LUGARES
          where codigo=substr(lv_mcli_lugar_dir,1,6);
        exception when others then
          lv_ciudad:='Ciudad';
        end;
        update CRED_CREDIREPORT
        set   direccion=lv_direccion,telefono=lv_telefono,provincia=lv_provincia,CIUDADCANTON=lv_ciudad
        where codigo_socio=c.codigo_socio;
        for cd in(
          select mcli_sexo,codigo_identificacion,codigo_numero_id,mcli_apellidos || mcli_nombres nombre,MCLI_FECNACI
          from SOCIOS_DATOS_CONYUGES
          where codigo_socio=c.codigo_socio
        ) loop
          for d in(
            select * from(
              select mcli_lugar_dir,mcli_telefonos,mcli_sector || ' ' || mcli_calle_prin || ' ' || mcli_calle_secu || ' ' || MCLI_NUMEROCASA DIRECCION
               from SOCIOS_DIRECCIONES_CONYUGES
              where codigo_socio=c.codigo_socio
              order by fecha_ingreso
            ) where rownum=1
          )loop
            lv_mcli_lugar_dir:=d.mcli_lugar_dir;
            lv_telefono:=d.mcli_telefonos;
            lv_direccion:=d.DIRECCION;
            begin
              select descripcion
              into lv_provincia
              from SOCIOS_LUGARES
              where codigo=substr(lv_mcli_lugar_dir,1,4);
            exception when others then
              lv_provincia:='Provincia';
            end;
            begin
              select descripcion
              into lv_ciudad
              from SOCIOS_LUGARES
              where codigo=substr(lv_mcli_lugar_dir,1,6);
            exception when others then
              lv_ciudad:='Ciudad';
            end;
          end loop;
          insert into CRED_CREDIREPORT values(
            c.fechadecorte,
            cd.nombre,
            cd.codigo_identificacion,
            cd.codigo_numero_id,
            to_char(cd.mcli_fecnaci,'dd/mm/yy'),
            cd.mcli_sexo,
            lv_direccion,
            lv_telefono,
            lv_provincia,
            lv_ciudad,
            c.valororiginal,
            c.fechadeconcesion,
            c.fechadevencimiento,
            c.numerodeoperacion,
            'CODEUDOR',
            c.tipodecredito,
            c.califpropiasbs,
            c.totalxvencer,
            c.nodevengainteres,
            c.totalvencido,
            c.demandajudicial,
            c.carteracastigada,
            c.totaldeuda,
            c.tiempovencidodias,
            c.codigo_socio,
            c.numero_credito
          );
        end loop;
        for gd in (
          select gara_sexo,gara_fecnaci,codigo_identificacion,codigo_numero_id,gara_nombres || ' ' || gara_apellidos nombre
          from SOCIOS_GARANTES_DATOS_GENERAL
          where codigo_socio=c.codigo_socio
          and codigo_numero_id in
          (
            select numero_id from CRED_GARANTIAS_FIDUCIARIAS
            where codigo_socio=c.codigo_socio
            and numero_Credito=c.numero_credito
          )
        ) loop
            begin
              select *
              into lv_mcli_lugar_dir,lv_telefono,lv_direccion
              from(
                select gara_lugar_dir,gara_telefonos,gara_sector || ' ' || gara_calle_prin || ' ' || gara_numerocasa || ' ' || gara_calle_secu
                from SOCIOS_GARANTES_DIRECCIONES
                where codigo_socio=c.codigo_socio
                and numero_id_garante=gd.codigo_numero_id
                order by fecha_ingreso
              ) where rownum=1;
            exception when others then
              lv_mcli_lugar_dir:='000000';
              lv_telefono:='telefono';
              lv_direccion:='direccion';
            end;
            begin
              select descripcion
              into lv_provincia
              from SOCIOS_LUGARES
              where codigo=substr(lv_mcli_lugar_dir,1,4);
            exception when others then
              lv_provincia:='Provincia';
            end;
            begin
              select descripcion
              into lv_ciudad
              from SOCIOS_LUGARES
              where codigo=substr(lv_mcli_lugar_dir,1,6);
            exception when others then
              lv_ciudad:='Ciudad';
            end;
            insert into CRED_CREDIREPORT values(
              c.fechadecorte,
              gd.nombre,
              gd.codigo_identificacion,
              gd.codigo_numero_id,
              to_char(gd.gara_fecnaci,'dd/mm/yy'),
              gd.gara_sexo,
              lv_direccion,
              lv_telefono,
              lv_provincia,
              lv_ciudad,
              c.valororiginal,
              c.fechadeconcesion,
              c.fechadevencimiento,
              c.numerodeoperacion,
              'GARANTE',
              c.tipodecredito,
              c.califpropiasbs,
              c.totalxvencer,
              c.nodevengainteres,
              c.totalvencido,
              c.demandajudicial,
              c.carteracastigada,
              c.totaldeuda,
              c.tiempovencidodias,
              c.codigo_socio,
              c.numero_credito
            );
        for cd in(
          select CONY_GARA_SEXO,codigo_identificacion,codigo_numero_id,CONY_GARA_APELLIDOS || CONY_GARA_NOMBRES nombre,CONY_GARA_FECNACI
          from SOCIOS_GARANTES_DATOS_GEN_CONY
          where codigo_socio=c.codigo_socio
          and NUMERO_ID_GARANTE=gd.codigo_numero_id
        ) loop
          for d in(
            select * from(
              select CONY_GARA_LUGAR_DIR,CONY_GARA_TELEFONOS,CONY_GARA_SECTOR || ' ' || CONY_GARA_CALLE_PRIN || ' ' || CONY_GARA_CALLE_SECU || ' ' || CONY_GARA_NUMEROCASA DIRECCION
               from SOCIOS_GARANTES_DIRECCION_CONY
              where codigo_socio=c.codigo_socio
              order by fecha_ingreso
            ) where rownum=1
          )loop
            lv_mcli_lugar_dir:=d.CONY_GARA_LUGAR_DIR;
            lv_telefono:=d.CONY_GARA_TELEFONOS;
            lv_direccion:=d.DIRECCION;
            begin
              select descripcion
              into lv_provincia
              from SOCIOS_LUGARES
              where codigo=substr(lv_mcli_lugar_dir,1,4);
            exception when others then
              lv_provincia:='Provincia';
            end;
            begin
              select descripcion
              into lv_ciudad
              from SOCIOS_LUGARES
              where codigo=substr(lv_mcli_lugar_dir,1,6);
            exception when others then
              lv_ciudad:='Ciudad';
            end;
          end loop;
          insert into CRED_CREDIREPORT values(
            c.fechadecorte,
            cd.nombre,
            cd.codigo_identificacion,
            cd.codigo_numero_id,
            to_char(cd.CONY_GARA_FECNACI,'dd/mm/yy'),
            cd.CONY_GARA_SEXO,
            lv_direccion,
            lv_telefono,
            lv_provincia,
            lv_ciudad,
            c.valororiginal,
            c.fechadeconcesion,
            c.fechadevencimiento,
            c.numerodeoperacion,
            'CODEUDOR',
            c.tipodecredito,
            c.califpropiasbs,
            c.totalxvencer,
            c.nodevengainteres,
            c.totalvencido,
            c.demandajudicial,
            c.carteracastigada,
            c.totaldeuda,
            c.tiempovencidodias,
            c.codigo_socio,
            c.numero_credito
          );
        end loop;
        end loop;
      end loop;
      pv_err:=null;
  */
      NULL;
  exception when others then
    pv_err:=SQLERRM;
  /*
  set serveroutput on;
  declare 
  lv_e varchar2(500);
  begin
  PK_PROCESOS_AUTOMATICOS.P_CREDIREPORT(trunc(sysdate-1),lv_e);
  dbms_output.put_line(nvl(lv_e,'OK'));
  end;
  */
  end P_CREDIREPORT;


  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_ACTUALIZA_CUENTAS (FECHA_CORTE IN DATE,Pv_CodigoError out Varchar2 )
  is
    valor_cuenta number(16,2);
    ln_valor_bloqueado number(16,2);
    Ln_Cuenta          CAPTA_CUENTAS_SOCIOS.cuen_numero_cuenta%type;
    Ln_Disponible      number(16,2);
    Ln_Codigo_Sucursal number(4);
    Ln_EncajeCred number(16,2);
  begin
    Pv_CodigoError := Null;
   
    --30/10/2020 dbms_output.put_line(nvl(Pv_CodigoError,'Entra en proceso de consulta de cuentas..'));
    for C in (select CUEN_NUMERO_CUENTA,CODIGO_PRODUCTO,
              CODIGO_TIPO_CLI,CODIGO_ACT_FINANCIERA,
              CODIGO_MONEDA,CODIGO_EMPRESA,CODIGO_SOCIO,CODIGO_ESTADO,PROVISION,
              CANAL,TIPO_CUENTA,COD_MENOR_EDAD
              from CAPTA_CUENTAS_SOCIOS 
              ) loop

      valor_cuenta:=0;
      Ln_Cuenta := c.cuen_numero_Cuenta;
      
      --30/10/2020 dbms_output.put_line(nvl(Pv_CodigoError,'Trabajando con cuenta Nro: ' || ln_cuenta));
      
      -- saco la sucursal a cual corresponde el socio
      /*mv
      select codigo_sucursal 
      into ln_Codigo_Sucursal
      from SOCIOS 
      where codigo_socio=c.codigo_socio;
      */
      
      select 
      (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(c.codigo_socio)) ss) codigo_sucursal
      into ln_Codigo_Sucursal
      from dual;
    
      --Saca todos los movimientos de esta cuenta.

      FOR M IN(SELECT DEB_CRE,MOVI_TOTAL_TRANSA FROM CAPTA_TRANSACCIONES_TN
        WHERE TRUNC(MOVI_FECHA_TRANSA)<=TRUNC(FECHA_CORTE)
        AND CUEN_NUMERO_CUENTA=C.CUEN_NUMERO_CUENTA
        AND CODIGO_PRODUCTO=C.CODIGO_PRODUCTO
        AND CODIGO_TIPO_CLI=C.CODIGO_TIPO_CLI
        AND CODIGO_ACT_FINANCIERA=C.CODIGO_ACT_FINANCIERA
        AND CODIGO_MONEDA=C.CODIGO_MONEDA
        AND CODIGO_EMPRESA=C.CODIGO_EMPRESA
        ) LOOP
            
          IF M.DEB_CRE='C' THEN
             valor_cuenta:=NVL(valor_cuenta,0)+NVL(M.MOVI_TOTAL_TRANSA,0);
          ELSE
             valor_cuenta:=NVL(valor_cuenta,0)-NVL(M.MOVI_TOTAL_TRANSA,0);
          END IF;
      END LOOP;
      -- Saca los datos de bloqueo
      begin
          ln_valor_bloqueado:=0;
          select NVL(sum(valor_bloqueo) ,0)
          into ln_valor_bloqueado
          from CAPTA_CUENTAS_BLOQUEADAS
          where cuen_numero_cuenta=c.cuen_numero_cuenta
          and codigo_producto=c.codigo_producto
          and codigo_tipo_cli=c.codigo_tipo_cli
          and codigo_act_financiera=c.codigo_act_financiera
          and codigo_moneda=c.codigo_moneda
          and codigo_empresa=c.codigo_empresa;
      exception when no_data_found then
          ln_valor_bloqueado:=0;
      end;  
      --Actualiza el Saldo de la Cuenta.
      if valor_cuenta is null then
         valor_cuenta:=0;
      end if;        
      if ln_valor_bloqueado is null then
         ln_valor_bloqueado:=0;
      end if;        
  --        if (valor_cuenta-ln_valor_bloqueado)>0 then
         ln_Disponible:=(valor_cuenta-ln_valor_bloqueado);
  --        else
  --           ln_Disponible:=0;
  --        end if;

      -- Saca los datos de bloqueo por credito
      begin
          select NVL(sum(valor_bloqueo) ,0)
          into Ln_EncajeCred
          from CAPTA_CUENTAS_BLOQUEADAS
          where cuen_numero_cuenta=c.cuen_numero_cuenta
          and codigo_bloqueo=2
          and codigo_producto=1
          and codigo_producto=c.codigo_producto
          and codigo_tipo_cli=c.codigo_tipo_cli
          and codigo_act_financiera=c.codigo_act_financiera
          and codigo_moneda=c.codigo_moneda
          and codigo_empresa=c.codigo_empresa;
      exception when no_data_found then
          Ln_EncajeCred:=0;
      end;  

          
      --Actualiza la tabla de saldos diario
      INSERT INTO CAPTA_SALDOS_DIARIOS_CUENTAS values (C.codigo_empresa,
                                         C.CODIGO_ACT_FINANCIERA,
                                         C.CODIGO_MONEDA,
                                         C.CODIGO_TIPO_CLI,
                                         C.CODIGO_PRODUCTO,
                                         C.CUEN_NUMERO_CUENTA,
                                         ln_Disponible,
                                         ln_valor_bloqueado,
                                         valor_cuenta,
                                         'SERVIDOR',
                                         FECHA_CORTE,
                                         C.CODIGO_SOCIO,
                                         ln_Codigo_Sucursal,
                                         C.CODIGO_ESTADO,
                                         Ln_EncajeCred,
                                         C.PROVISION,C.CANAL,
                                         C.TIPO_CUENTA,
                                         C.COD_MENOR_EDAD
                                         );
   end loop;
  
    insert into PROCESOS_DIARIOS_EXITO values('P_ACTUALIZA_CUENTAS','Ok. Cierre de Cuentas Capta y Actualizacion de saldos',sysdate);
   COMMIT;         
  
 exception when others then
    rollback;
    Pv_CodigoError := 'Error Cta'||Ln_Cuenta||' '||sqlerrm;       
    insert into PROCESOS_DIARIOS_ERRORES values('P_ACTUALIZA_CUENTAS','Cierre de Cuentas Capta y Actualizacion de saldos',Pv_CodigoError,sysdate);
    commit;
  /*
  set serveroutput on;
  declare 
  lv_e varchar2(500);
  begin
  PK_PROCESOS_AUTOMATICOS.P_ACTUALIZA_CUENTAS(trunc(sysdate-1),lv_e);
  dbms_output.put_line(nvl(lv_e,'OK'));
  end;
  */
  end P_ACTUALIZA_CUENTAS;
  

  --===================================================================================================
  --===================================================================================================
  --ACT. ESTE PROCESO EL 28-nov-2016 MV..
  PROCEDURE P_SUBECONT(FECHA_INICIAL IN DATE,FECHA_FINAL IN DATE,Pv_CodigoError out Varchar2) IS
      LN_PERIODO NUMBER:=to_CHAR(FECHA_FINAL,'yyyy');
      LN_TIPO_DOCUMENTO NUMBER;
      LV_NUMERO_COMPROBANTE VARCHAR2(50);
      PARTE_INICIAL VARCHAR2(50);
      LV_CONCEPTO_COM VARCHAR2(500);
      FECHA_COMPROBANTES DATE;--Fecha que se contabilizara en la cabecera del comprobante
      LV_CONCEPTO VARCHAR2(500); --Parte final para colocar en el proceso de los comprobantes
      LV_FECHAMIG VARCHAR2(500):=' AL ' || TO_CHAR(sysdate,'DD/MM/YYYY HH24:MI');
      lv_error varchar2(500);
      lv_mensaje varchar2(500);
      ln_sucursal number;
      LV_NUM_CHEQUE                   varchar2(20);
      ln_existe_proceso               number:=0;
      LV_BENEFICIARIO                 varchar2(200);
      lv_accion                       varchar2(200);
  BEGIN
     Pv_CodigoError:=NULL;
     FECHA_COMPROBANTES:=FECHA_FINAL;
     LV_CONCEPTO:='AL ' || TO_CHAR(FECHA_FINAL,'DD/MM/YYYY');

      --coloco el codigo del banco
      --dbms_output.put_line('coloco el codigo del banco');

      
      UPDATE CAPTA_DET_CONTABILIZA_DIARIA SET COM_REINGRESO=0
      WHERE trunc(COM_FECHA)>=trunc(FECHA_INICIAL)
      AND trunc(COM_FECHA)<=trunc(FECHA_FINAL)
      and contabilizado='N';

      DELETE FROM CAPTA_DET_CONTABILIZA_DIARIA
      WHERE trunc(COM_FECHA)>=trunc(FECHA_INICIAL)
      AND trunc(COM_FECHA)<=trunc(FECHA_FINAL)
      AND (COM_VALOR=0 or COM_VALOR is null)
      and contabilizado='N';
      lv_accion:='coloca codigos de bancos en guias';
      
      --Modificado el 23 de mayo del 2016 por MV. 
      UPDATE CAPTA_DET_CONTABILIZA_DIARIA D
      SET COM_REINGRESO=(select CODIGO_SUCURSAL from CAPTA_GUIAS_DEPOSITOS_BANCOS
         WHERE codigo_movimiento=D.codigo_movimiento and rownum=1)
      where trunc(COM_FECHA)>=trunc(FECHA_INICIAL)
      AND trunc(COM_FECHA)<=trunc(FECHA_FINAL)
      AND codigo_movimiento in 
      (SELECT codigo_movimiento 
      FROM CAPTA_GUIAS_DEPOSITOS_BANCOS
      WHERE TRUNC(FECHA_DEP_BANCO)>=trunc(FECHA_INICIAL)
      AND TRUNC(FECHA_DEP_BANCO)<=trunc(FECHA_INICIAL)
      );  -- Fin. mod. 23 de mayo del 2016

      lv_accion:='coloca codigo de sucursal en guias';

      
      --contabilizo procesos
      --dbms_output.put_line('contabilizo procesos');
       FOR S IN(SELECT CODIGO_SUCURSAL,codigo_empresa 
                FROM sifv_SUCURSALES  
                where codigo_empresa=1
                order by codigo_sucursal
       ) LOOP

          begin
            SELECT codigo_sucursal 
            into ln_sucursal
            FROM sifv_ventanillas_sucursales
            where codigo_ventanilla=S.CODIGO_SUCURSAL
            and codigo_empresa=s.codigo_empresa;
          exception when others then
            ln_sucursal:=S.CODIGO_SUCURSAL;
          end;
           --******************PasO las contabilizaciones de los procesos********************************
            --mod. el 16 de marzo del 2016 por P.v. y M.v.           
           FOR P IN (select distinct com_concepto pc_descripcion ,codigo_transaccion pc_codigo, codigo_act_financiera
                     from CAPTA_DET_CONTABILIZA_DIARIA  a
                     where TRUNC(a.COM_FECHA)>=TRUNC(FECHA_INICIAL)
                     and TRUNC(a.COM_FECHA)<=TRUNC(FECHA_FINAL)
                     and codigo_transaccion not in (1,2,3,4)
                     and  a.CODIGO_SUCURSAL=s.codigo_sucursal  
                     and NVL(CONTABILIZADO,'N')='N'
                     order by codigo_transaccion  
           ) loop
                LV_CONCEPTO_COM:=p.pc_descripcion;
                
                SELECT count(*)
                into ln_existe_proceso
                FROM CAPTA_DET_CONTABILIZA_DIARIA a
                where  codigo_transaccion=P.pc_codigo
                and com_concepto=p.pc_descripcion
                AND CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
                and TRUNC(a.COM_FECHA)>=TRUNC(FECHA_INICIAL)
                and TRUNC(a.COM_FECHA)<=TRUNC(FECHA_FINAL)
                and NVL(CONTABILIZADO,'N')='N';

                LN_TIPO_DOCUMENTO:=3;

                IF P.PC_CODIGO=601 THEN --INVERSIONES INSTITUCIONES
                  LN_TIPO_DOCUMENTO:=22;
                END IF;                    

                IF P.PC_CODIGO in (2500,2501,2510,2511,2520,2521,2530,2531,2533) THEN --OBLIGACIONES FINANCIERAS
                  LN_TIPO_DOCUMENTO:=25;
                END IF;                    

              if ln_existe_proceso>0 then --Si existen movimientos para el proceso y fecha
                  SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
                  INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
                  FROM CON_TIPODOCUMENTOS 
                  WHERE TIP_DOC_CODIGO=LN_TIPO_DOCUMENTO
                  AND CODIGO_SUCURSAL=ln_sucursal 
                  AND PER_CODIGO=LN_PERIODO
                  and codigo_empresa=s.codigo_empresa;--Recupero el numero y la parte inicial
                    
                  LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');--Armo el codigo
                  UPDATE CON_TIPODOCUMENTOS
                  SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
                  WHERE TIP_DOC_CODIGO=LN_TIPO_DOCUMENTO
                  AND CODIGO_SUCURSAL=ln_sucursal 
                  AND PER_CODIGO=LN_PERIODO
                  and codigo_empresa=s.codigo_empresa;--Actualizo la secuencia

                  LV_CONCEPTO_COM:=LV_CONCEPTO_COM || LV_CONCEPTO;
                  
                  begin
                    INSERT INTO CON_CABECERA_COMPROBANTES VALUES(
                    LN_TIPO_DOCUMENTO,
                    1, --codigo de moneda
                    LV_NUMERO_COMPROBANTE,
                    LV_CONCEPTO_COM,'Codigo de Transaccion: ' || to_char(p.pc_codigo),
                    55,55,'.','.',0,
                    '.','.','.','PROCESOAUT' || LV_FECHAMIG,
                    FECHA_COMPROBANTES,
                    DECODE(SUBSTR(LV_NUMERO_COMPROBANTE,1,2),'IB','P','M'),LN_PERIODO,1,1,ln_sucursal);
                  
                  exception when others then 
                    Pv_CodigoError:='Error al insertar cabecera de conta procesos ' || LV_NUMERO_COMPROBANTE || 
                    ' Suc: ' || ln_sucursal || ' Error: ' || sqlerrm;
                    rollback;
                    return;
                  end;
                  
                  INSERT INTO PROCESOS_DIARIOS_LOGCONTAB VALUES(SLOGPRE.NEXTVAL,s.CODIGO_SUCURSAL  || ' ' || LN_TIPO_DOCUMENTO || ' ' || LV_NUMERO_COMPROBANTE || ' ' || LV_CONCEPTO_COM ,FECHA_FINAL);
                  
                  -- creado el 24 de marzo del 2016 por M.V.
                  --se actualiza la transaccion con el numero de comprobante contable que contabiliza
                  update CAPTA_DET_CONTABILIZA_DIARIA set contabilizado=LV_NUMERO_COMPROBANTE
                  where  codigo_transaccion=P.pc_codigo
                  and com_concepto=p.pc_descripcion
                  AND CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
                  and TRUNC(COM_FECHA)>=TRUNC(FECHA_INICIAL)
                  and TRUNC(COM_FECHA)<=TRUNC(FECHA_FINAL);
                  -- fin

                  FOR D IN (SELECT max(com_fecha) fecha,COM_CRE_DEB,CUE_CODIGO, com_concepto,
                    sum(DECODE(COM_CRE_DEB,'D',a.com_valor,0)) total_db,
                    sum(DECODE(a.COM_CRE_DEB,'C',a.com_valor,0)) total_cr,
                    MAX(a.COM_CONCEPTO) AS CONCEPTO
                    FROM CAPTA_DET_CONTABILIZA_DIARIA a
                    where  codigo_transaccion=P.pc_codigo
                    and com_concepto=p.pc_descripcion
                    AND CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
                    and TRUNC(a.COM_FECHA)>=TRUNC(FECHA_INICIAL)
                    and TRUNC(a.COM_FECHA)<=TRUNC(FECHA_FINAL)
                    GROUP BY a.COM_CRE_DEB,a.CUE_CODIGO, a.com_concepto
                    order by max(com_fecha)
                  )LOOP
                     INSERT INTO CON_DETALLE_COMPROBANTES VALUES(
                     LV_NUMERO_COMPROBANTE,
                     1,--codigo de moneda nuevo
                     0,3,D.CUE_CODIGO,d.com_concepto,D.COM_CRE_DEB,
                     D.TOTAL_DB+D.TOTAL_CR,
                     0,0,0,1,
                     LN_PERIODO,1,1,ln_sucursal);
                     INSERT INTO PROCESOS_DIARIOS_LOGCONTAB VALUES(SLOGPRE.NEXTVAL,D.COM_CRE_DEB || ' ' ||  D.CUE_CODIGO || ' ' || TO_CHAR(D.TOTAL_DB+D.TOTAL_CR),FECHA_FINAL );
                  END LOOP;
              else
                  INSERT INTO PROCESOS_DIARIOS_LOGCONTAB VALUES(SLOGPRE.NEXTVAL,s.codigo_sucursal || ' ' || P.pc_codigo || ' No existen Movimientos',FECHA_FINAL );
              end if;
           END LOOP;

           lv_accion:='contabilzo procesos';
           
          --******************Paso las contabilizaciones de la trasnsacciones normales y otras transacciones*******************************8
          --contabilizo transacciones
          --dbms_output.put_line('contabilizo transacciones');

          --==agregado por MV el 2 de julio del 2014
          -- revisar que el codigo de transaccion y concepto sean las configuradas en retiro en cheque.

          -- contabiliza los retiros en cheque de transacciones normales
          FOR T IN(SELECT A.COM_REINGRESO,A.codigo_act_financiera,a.CODIGO_PRODUCTO,a.CODIGO_TRANSACCION,a.CODIGO_CONCEPTO,trim(a.COM_CONCEPTO) CONC,
                          CODIGO_MOVIMIENTO,(select movi_numero_comprob from capta_transacciones_tn where codigo_movimiento=a.codigo_movimiento) num_cheque
              FROM CAPTA_DET_CONTABILIZA_DIARIA a,CONF_CODIGO_CONCEPTOS_TRAN_TN b
              WHERE a.codigo_act_financiera = b.codigo_act_financiera
              AND   a.codigo_moneda      = b.codigo_moneda
              AND   a.codigo_transaccion = b.codigo_transaccion
              AND   a.codigo_concepto    = b.codigo_concepto
              AND   a.codigo_empresa     = b.codigo_empresa
              AND   a.codigo_producto    = b.codigo_producto
              and   a.codigo_tipo_cli    = b.codigo_tipo_cli
              AND a.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
              and TRUNC(a.COM_FECHA)>=TRUNC(FECHA_INICIAL)
              and TRUNC(a.COM_FECHA)<=TRUNC(FECHA_FINAL)
              and NVL(CONTABILIZADO,'N')='N'
              --=====================================
              and a.codigo_producto in (1)     --solo ahorros a la vista
              and a.codigo_transaccion in (2)  --retiro
              and a.codigo_concepto in (4)     --retiro en cheque         
              --=====================================
              GROUP BY A.COM_REINGRESO,A.codigo_act_financiera,a.CODIGO_PRODUCTO,a.CODIGO_TRANSACCION,a.CODIGO_CONCEPTO,trim(a.COM_CONCEPTO),codigo_movimiento

          ) LOOP

              LN_TIPO_DOCUMENTO:=1; --PARA QUE GENERE COMPROBANTE DE EGRESO DE BANCOS
              LN_TIPO_DOCUMENTO:=3; --COMPROBANTE DE DIARIO
              LV_CONCEPTO_COM:=T.CONC;
              LV_NUM_CHEQUE:=trim(T.num_cheque);
              
              begin
                --select s.mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres beneficiario
                select case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                else op.razon_social end nombres
                into lv_beneficiario
                from capta_transacciones_tn tn
                inner join capta_cuentas_socios c
                on c.cuen_numero_cuenta=tn.cuen_numero_cuenta
                and c.codigo_producto=tn.codigo_producto
                inner join vimacoop.pers_personas p
                on c.codigo_socio=p.codigo_persona
                left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona
                where codigo_movimiento=t.CODIGO_MOVIMIENTO;
                 
              exception when OTHERS then
                lv_beneficiario:='No econtro beneficiario en subir conta.';      
              end;
              SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
              INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
              FROM CON_TIPODOCUMENTOS 
              WHERE TIP_DOC_CODIGO=LN_TIPO_DOCUMENTO
              AND CODIGO_SUCURSAL=ln_sucursal 
              AND PER_CODIGO=LN_PERIODO
              and codigo_empresa=s.codigo_empresa;--Recupero el numero y la parte inicial
              LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');--Armo el codigo
              UPDATE CON_TIPODOCUMENTOS
              SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
              WHERE TIP_DOC_CODIGO=LN_TIPO_DOCUMENTO
              AND CODIGO_SUCURSAL=ln_sucursal 
              AND PER_CODIGO=LN_PERIODO
              and codigo_empresa=s.codigo_empresa;--Actualizo la secuencia

              LV_CONCEPTO_COM:=LV_CONCEPTO_COM || LV_CONCEPTO;
              
              begin
                INSERT INTO CON_CABECERA_COMPROBANTES VALUES(
                LN_TIPO_DOCUMENTO,
                1, --codigo moneda
                LV_NUMERO_COMPROBANTE,
                LV_CONCEPTO_COM,'Codigo Mov. #:' || t.codigo_movimiento, --documnto fuente
                55,55,lv_beneficiario,'.',0,
                LV_NUM_CHEQUE, --num_chque
                '.','.','PROCESOAUT' || LV_FECHAMIG,
                FECHA_COMPROBANTES,
                DECODE(SUBSTR(LV_NUMERO_COMPROBANTE,1,2),'IB','M','M'),LN_PERIODO,1,1,ln_sucursal);
              exception when others then 
                Pv_CodigoError:='Error Ret.Cheques al insertar cabecera de conta procesos ' || LV_NUMERO_COMPROBANTE || 
                ' Suc: ' || ln_sucursal || ' Error: ' || sqlerrm;
                rollback;
                return;
              end;

              -- creado el 24 de marzo del 2016 por M.V.
              --se actualiza la transaccion con el numero de comprobante contable que contabiliza
              update CAPTA_DET_CONTABILIZA_DIARIA set contabilizado=LV_NUMERO_COMPROBANTE
              where codigo_concepto=t.codigo_concepto
              and codigo_transaccion=t.codigo_transaccion
              and codigo_producto=t.codigo_producto
              and codigo_movimiento=t.codigo_movimiento
              AND CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
              and TRUNC(COM_FECHA)>=TRUNC(FECHA_INICIAL)
              and TRUNC(COM_FECHA)<=TRUNC(FECHA_FINAL);
              -- fin

              INSERT INTO PROCESOS_DIARIOS_LOGCONTAB VALUES(SLOGPRE.NEXTVAL,s.CODIGO_SUCURSAL  || ' ' || LN_TIPO_DOCUMENTO || ' ' || LV_NUMERO_COMPROBANTE || ' ' || LV_CONCEPTO_COM ,FECHA_FINAL);
              

              FOR D IN (SELECT COM_CRE_DEB,CUE_CODIGO, com_concepto,
                sum(DECODE(COM_CRE_DEB,'D',a.com_valor,0)) total_db,
                sum(DECODE(a.COM_CRE_DEB,'C',a.com_valor,0)) total_cr
                FROM CAPTA_DET_CONTABILIZA_DIARIA a
                WHERE 
                CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
                and trunc(COM_FECHA)>=trunc(FECHA_INICIAL)
                and trunc(COM_FECHA)<=trunc(FECHA_FINAL)
                and codigo_act_financiera=t.codigo_act_financiera
                and CODIGO_PRODUCTO=t.CODIGO_PRODUCTO
                and CODIGO_TRANSACCION=t.CODIGO_TRANSACCION
                and CODIGO_CONCEPTO=t.CODIGO_CONCEPTO
                AND COM_REINGRESO=T.COM_REINGRESO
                AND TRIM(com_concepto)=TRIM(T.CONC)
                AND A.CODIGO_MOVIMIENTO=T.CODIGO_MOVIMIENTO
                GROUP BY a.COM_CRE_DEB,a.CUE_CODIGO, a.com_concepto
              )LOOP
                 INSERT INTO CON_DETALLE_COMPROBANTES VALUES(
                 LV_NUMERO_COMPROBANTE,
                 1,--codigo de moneda
                 0,3,D.CUE_CODIGO,
                 'Retiro cheque Sr(a). '|| LV_BENEFICIARIO, --LV_CONCEPTO_COM
                 D.COM_CRE_DEB,
                 D.TOTAL_DB+D.TOTAL_CR,
                 0,0,0,1,
                 LN_PERIODO,1,1,ln_sucursal);
                 INSERT INTO PROCESOS_DIARIOS_LOGCONTAB VALUES(SLOGPRE.NEXTVAL,D.COM_CRE_DEB || ' ' ||  D.CUE_CODIGO || ' ' || TO_CHAR(D.TOTAL_DB+D.TOTAL_CR),FECHA_FINAL );
              END LOOP;
              
          END LOOP;
          
          lv_accion:='sucursal: ' || s.codigo_sucursal || ' contabilizo transacciones en cheque';
          
          -- fin conta retiros en cheques de transa normales
          --======
          lv_accion:='sucursal: ' || s.codigo_sucursal || ' ingresa a contab. transa diferentes a cheques' ;
          --Contabilizacion de transacciones diferentes a retiros en cheques.
          
          FOR T IN(SELECT A.COM_REINGRESO,A.codigo_act_financiera,a.CODIGO_PRODUCTO,a.CODIGO_TRANSACCION,a.CODIGO_CONCEPTO,trim(a.COM_CONCEPTO) CONC
              FROM CAPTA_DET_CONTABILIZA_DIARIA a,CONF_CODIGO_CONCEPTOS_TRAN_TN b
              WHERE a.codigo_act_financiera = b.codigo_act_financiera
              AND   a.codigo_moneda      = b.codigo_moneda
              AND   a.codigo_transaccion = b.codigo_transaccion
              AND   a.codigo_concepto    = b.codigo_concepto
              AND   a.codigo_empresa     = b.codigo_empresa
              AND   a.codigo_producto    = b.codigo_producto
              and   a.codigo_tipo_cli    = b.codigo_tipo_cli
              AND a.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
              and NVL(CONTABILIZADO,'N')='N'
              and TRUNC(a.COM_FECHA)>=TRUNC(FECHA_INICIAL)
              and TRUNC(a.COM_FECHA)<=TRUNC(FECHA_FINAL)
              --=====================================  
              --QUE LAS TRANSACCIONES SEAN DIFERENTES A TRANSACCION DE RETIRO EN CHEQUES
              and (a.codigo_producto||a.codigo_transaccion||a.codigo_concepto <> 124)            
              --=====================================
              GROUP BY A.COM_REINGRESO,A.codigo_act_financiera,a.CODIGO_PRODUCTO,a.CODIGO_TRANSACCION,a.CODIGO_CONCEPTO,trim(a.COM_CONCEPTO)

              union

              SELECT A.COM_REINGRESO,A.codigo_act_financiera,a.CODIGO_PRODUCTO,a.CODIGO_TRANSACCION,a.CODIGO_CONCEPTO,trim(a.COM_CONCEPTO) CONC
              FROM CAPTA_DET_CONTABILIZA_DIARIA a, CONF_CODIGO_CONCEPTOS_TRAN_OT b
              WHERE  a.codigo_moneda      = b.codigo_moneda
              AND   a.codigo_transaccion = b.codigo_ot_transaccion
              AND   a.codigo_concepto    = b.codigo_concepto_ot
              AND   a.codigo_empresa     = b.codigo_empresa
              AND a.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
              and NVL(CONTABILIZADO,'N')='N'
              and TRUNC(a.COM_FECHA)>=TRUNC(FECHA_INICIAL)
              and TRUNC(a.COM_FECHA)<=TRUNC(FECHA_FINAL)
              and   codigo_act_financiera=0
              GROUP BY A.COM_REINGRESO,A.codigo_act_financiera,a.CODIGO_PRODUCTO,a.CODIGO_TRANSACCION,a.CODIGO_CONCEPTO,trim(a.COM_CONCEPTO)

          ) LOOP
              
              lv_accion:='empieza contabiliza transacciones cod. transa: ' || t.codigo_transaccion || ' Cod.Concepto: ' || t.codigo_concepto ;
              
              BEGIN
                  begin
                    SELECT max(TIP_DOC_CODIGO)
                    INTO LN_TIPO_DOCUMENTO
                    FROM CAPTA_CAB_CONTABILIZA_DIARIA
                    WHERE CODIGO_TRANSACCION=t.codigo_transaccion
                    AND CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
                    and trunc(COM_FECHA)>=trunc(FECHA_INICIAL)
                    and trunc(COM_FECHA)<=trunc(FECHA_FINAL)
                    and codigo_act_financiera=t.codigo_act_financiera
                    and CODIGO_PRODUCTO=t.CODIGO_PRODUCTO
                    and CODIGO_TRANSACCION=t.CODIGO_TRANSACCION
                    and CODIGO_CONCEPTO=t.CODIGO_CONCEPTO;
                  exception when others then
                    Pv_CodigoError:='Error al tomar el tipo de documento ' || sqlerrm;
                    rollback;
                    return;
                  end;
                  LV_CONCEPTO_COM:=T.CONC;
                  
                  

                  if LN_TIPO_DOCUMENTO is null or LN_TIPO_DOCUMENTO=0 then --Si existen movimientos para el proceso y fecha
                     LN_TIPO_DOCUMENTO:=3;
                  end if;
                  

                  begin 
                    SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
                    INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
                    FROM CON_TIPODOCUMENTOS 
                    WHERE TIP_DOC_CODIGO = LN_TIPO_DOCUMENTO
                    AND CODIGO_SUCURSAL=ln_sucursal 
                    AND PER_CODIGO=LN_PERIODO
                    and codigo_empresa=s.codigo_empresa;--Recupero el numero y la parte inicial
                  exception when others then
                    Pv_CodigoError:='No se puede encontrar tipo de documento..TIP_DOC_CODIGO= ' 
                    || LN_TIPO_DOCUMENTO  || ' Periodo: ' || LN_PERIODO || ' ERR: ' || sqlerrm;
                    rollback;
                    return;
                  end;
                  
                 
                                    
                  LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');--Armo el codigo
                  
                  UPDATE CON_TIPODOCUMENTOS
                  SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
                  WHERE TIP_DOC_CODIGO=LN_TIPO_DOCUMENTO
                  AND CODIGO_SUCURSAL=ln_sucursal 
                  AND PER_CODIGO=LN_PERIODO
                  and codigo_empresa=s.codigo_empresa;--Actualizo la secuencia

                  LV_CONCEPTO_COM:=LV_CONCEPTO_COM || LV_CONCEPTO;
                  
                  lv_accion:='comprob. Nro: ' ||  LV_NUMERO_COMPROBANTE || ' suc:' || ln_sucursal
                  || 'Per: ' || ln_periodo;
                  
                  begin
                      INSERT INTO CON_CABECERA_COMPROBANTES VALUES(
                      LN_TIPO_DOCUMENTO,
                      1, --codigo moneda
                      LV_NUMERO_COMPROBANTE,
                      LV_CONCEPTO_COM,LV_CONCEPTO_COM,
                      55,55,'.','.',0,
                      '.', --num_chque
                      '.','.','PROCESOAUT' || LV_FECHAMIG,
                      FECHA_COMPROBANTES,
                      DECODE(SUBSTR(LV_NUMERO_COMPROBANTE,1,2),'IB','M','M'),LN_PERIODO,1,1,ln_sucursal);
                      
                  exception when others then
                      Pv_codigoError:='Error ins. cab. ' || lv_accion || ' Err: ' || sqlerrm;
                      rollback;
                      return;
                  end;                  
                  
                  -- creado el 28 de marzo del 2016 por M.V.
                  --se actualiza la transaccion con el numero de comprobante contable que contabiliza
                  update CAPTA_DET_CONTABILIZA_DIARIA 
                  set contabilizado=LV_NUMERO_COMPROBANTE
                  where codigo_concepto=t.codigo_concepto
                  and codigo_transaccion=t.codigo_transaccion
                  and codigo_producto=t.codigo_producto
                  and codigo_act_financiera=t.codigo_act_financiera
                  and com_reingreso=t.com_reingreso
                  and trim(com_concepto)=t.CONC
                  AND CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
                  and TRUNC(COM_FECHA)>=TRUNC(FECHA_INICIAL)
                  and TRUNC(COM_FECHA)<=TRUNC(FECHA_FINAL);
              
              EXCEPTION WHEN OTHERS THEN
                   Pv_CodigoError:='Proceso Tran ' || lv_accion || ' Error: ' || SQLERRM;
                   ROLLBACK;
                   return;
              END;

              -- fin              

              INSERT INTO PROCESOS_DIARIOS_LOGCONTAB VALUES(SLOGPRE.NEXTVAL,s.CODIGO_SUCURSAL  || ' ' || LN_TIPO_DOCUMENTO || ' ' || LV_NUMERO_COMPROBANTE || ' ' || LV_CONCEPTO_COM ,FECHA_FINAL);
              

              FOR D IN (SELECT COM_CRE_DEB,CUE_CODIGO, com_concepto,
                sum(DECODE(COM_CRE_DEB,'D',a.com_valor,0)) total_db,
                sum(DECODE(a.COM_CRE_DEB,'C',a.com_valor,0)) total_cr
                FROM CAPTA_DET_CONTABILIZA_DIARIA a
                WHERE CODIGO_TRANSACCION=t.codigo_transaccion
                AND CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
                and trunc(COM_FECHA)>=trunc(FECHA_INICIAL)
                and trunc(COM_FECHA)<=trunc(FECHA_FINAL)
                and codigo_act_financiera=t.codigo_act_financiera
                and CODIGO_PRODUCTO=t.CODIGO_PRODUCTO
                and CODIGO_TRANSACCION=t.CODIGO_TRANSACCION
                and CODIGO_CONCEPTO=t.CODIGO_CONCEPTO
                AND COM_REINGRESO=T.COM_REINGRESO
                AND TRIM(com_concepto)=TRIM(T.CONC)
                GROUP BY a.COM_CRE_DEB,a.CUE_CODIGO, a.com_concepto
              )LOOP
                 INSERT INTO CON_DETALLE_COMPROBANTES VALUES(
                 LV_NUMERO_COMPROBANTE,
                 1,--codigo de moneda
                 0,3,D.CUE_CODIGO,LV_CONCEPTO_COM,D.COM_CRE_DEB,
                 D.TOTAL_DB+D.TOTAL_CR,
                 0,0,0,1,
                 LN_PERIODO,1,1,ln_sucursal);
                 INSERT INTO PROCESOS_DIARIOS_LOGCONTAB VALUES(SLOGPRE.NEXTVAL,D.COM_CRE_DEB || ' ' ||  D.CUE_CODIGO || ' ' || TO_CHAR(D.TOTAL_DB+D.TOTAL_CR),FECHA_FINAL );
              END LOOP;
              
          END LOOP;
       END LOOP;
       lv_accion:='contabilizo transacciones';
    insert into PROCESOS_DIARIOS_EXITO values ('P_SUBECONTA','Ok. Subir Asistentos Contables(p_subecont)',sysdate);
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError:='Proceso ' || lv_accion || ' Error: ' || SQLERRM;
      rollback;
      insert into PROCESOS_DIARIOS_ERRORES values('P_SUBECONT','Sube Asientos Contables..',Pv_CodigoError,sysdate);
      commit;
  /*
  set serveroutput on
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.p_subecont(trunc(sysdate-1),trunc(sysdate-1),e );
    dbms_output.put_line(nvl(e,'ok'));
  end;
  */
  END P_SUBECONT;


  --===================================================================================================
  --===================================================================================================
  --ACTULIZA ESTE PROCESO EL 18/11/2016 MV.
  PROCEDURE P_RECAR(LV_FECHA IN DATE,PV_ERR out VARCHAR2) 
  is
    LN_INTACT                NUMBER(16,2);
    LN_INTPER                NUMBER(16,2);
    LN_INTANT                NUMBER(16,2);
    ln_proceso_relacion      NUMBER(10);
    ln_codigo_transaccion    number(5):=0;
    ln_sin_cuenta            number(5):=0;
    LN_INTERES_CUOTA         number(16,2); --mod. 1/06/2020 
    LN_INTERES_DIST          number(16,2); --mod. 1/06/2020
  begin
    DBMS_OUTPUT.PUT_LINE('COMIENZA ' || TO_CHAR(LV_FECHA,'HH24:MI'));
  FOR GRUCRE IN
  (
    SELECT CODIGO_GRUPO,DESCRIPCION_GRUPO,DIAS_DECLARA_VENCIDO 
    FROM CRED_GRUPO_SEGMENTOS_CREDITO
    where CODIGO_GRUPO in
    (
      select CODIGO_GRUPO from CRED_CREDITOS
      where estado_cred='L' 
      AND CODIGO_GRUPO in (1)  
      group by CODIGO_GRUPO
    )
    order by codigo_grupo
  )LOOP

    --EXECUTE IMMEDIATE 'TRUNCATE TABLE CRED_RECLA_CARTERA_TEMPORAL';
    EXECUTE IMMEDIATE 'DELETE FROM CRED_RECLA_CARTERA_TEMPORAL';    
    --coloco los creditos con los que voy a trabajar
    INSERT INTO CRED_RECLA_CARTERA_TEMPORAL
    SELECT P.CODIGO_SUCURSAL,A.NUMERO_CREDITO,A.ORDENCAL,A.FECFINCAL,A.SALDOCAL,A.CAPITALCAL,A.INTERESCAL,A.DIASINTCAL,
    A.MORACAL,A.DIASMORACAL,A.RUBROSCAL,'D' ESTADO,0 DIAS_GRACIA,0 DIAS_ESTADO,'xxxxxxxxxxxxxxx' CC,
    NVL((SELECT SUM(VALOR) FROM CRED_INTERES_CREDITOS
      WHERE NUMERO_CREDITO=A.NUMERO_CREDITO
      AND ORDEN=A.ORDENCAL
      AND TO_CHAR(FECHA_CALCULO,'YYYY')=TO_CHAR(LV_FECHA,'YYYY')
    ),0) INTERESPER,
    NVL((SELECT SUM(VALOR) FROM CRED_INTERES_CREDITOS
      WHERE NUMERO_CREDITO=A.NUMERO_CREDITO
      AND ORDEN=A.ORDENCAL
      AND TO_CHAR(FECHA_CALCULO,'YYYY')=TO_CHAR(LV_FECHA,'YYYY')-1
    ),0) INTERES_ANIOANT,
    ROWNUM ID,
    interes_1, --agregado el 1/06/2020
    0
    FROM CRED_TABLA_AMORTIZA_VARIABLE A,CRED_CREDITOS P
    WHERE A.NUMERO_CREDITO=P.NUMERO_CREDITO
    AND A.ESTADOCAL='P'
    AND NVL(A.ESTADO,'P')<>'S'
    AND P.NUMERO_CREDITO IN
    (
      SELECT NUMERO_CREDITO FROM CRED_CREDITOS
      WHERE CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
    ) ORDER BY NUMERO_CREDITO,ORDENCAL;

    
   
    --DBMS_OUTPUT.PUT_LINE('RECUPERA DATOS ' || TO_CHAR(SYSDATE,'HH24:MI'));
    --Coloco los dias de gracia Y veo el estado de esta
      UPDATE CRED_RECLA_CARTERA_TEMPORAL
      SET DIAS_GRACIA=GRUCRE.DIAS_DECLARA_VENCIDO,
      ESTADO=CASE WHEN TRUNC(FECFINCAL + GRUCRE.DIAS_DECLARA_VENCIDO)<TRUNC(LV_FECHA) THEN 'E' ELSE 'I' END;
    
    --- MOD 30/06/2020 EN BASE ALA RESOL 574-2020 ART 6
     IF TRUNC(LV_FECHA) <= TO_DATE('30/09/2020','dd/mm/yyyy') THEN  --FECHA TOMA EN BASE RESOLUCION--
       ----reclasifique en base al maximo dia de calificacion B1
       UPDATE CRED_RECLA_CARTERA_TEMPORAL T
       SET 
       ESTADO = 'I'       
       WHERE T.NUMERO_cREDITO IN(
       (select tab1.numero_credito from (
        select tab.numero_credito,
        (select calificacion from cred_calificacion_cartera cal
        where cal.codigo_grupo = tab.codigo_grupo 
        and cal.fecha_final = to_date('30/12/2020','dd/mm/yyyy')
        and  tab.diasMora between dias_min and dias_max
        )calificacion 
        from (
        select c.numero_credito,c.codigo_grupo, max(v.diasmoracal) + 1 diasMora
        from cred_tabla_amortiza_variable v ,cred_creditos  c
        where v.numero_credito = c.numero_credito
        and c.codigo_grupo = GRUCRE.CODIGO_GRUPO --grupo
        and v.estadocal ='P'
        and c.numero_credito not in (SELECT ct.numero_credito FROM CRED_COMPRA_CARTERA ct)
        and c.numero_credito in (select r.numero_credito from cred_tabla_reprograma r
        )
        group by c.numero_credito,c.codigo_grupo
        )tab
        )tab1
        where calificacion = 'B1'
       )
       );
   
     END IF;
    

   --mod 01/09/2014 por M.V.
    --Coloco el estado a las cuotas vEncidas considerando los dias de gracia, la T es un estado provisional
    --que va ayudar a identificar la primera cuota vencida.
    UPDATE CRED_RECLA_CARTERA_TEMPORAL
    SET ESTADO='T'
    WHERE TRUNC(FECFINCAL + DIAS_GRACIA)<TRUNC(LV_FECHA);

    -- SE ACTUALIZA EL NUMERO DE DIAS DE LA PRIMERA CUOTA VENCIDA
    --CONSIDERANDO LOS DIAS DE GRACIA. LA T SIGNIFICA QUE ES LA PRIMERA CUOTA VENCIDA DE CADA CREDITO.
    UPDATE CRED_RECLA_CARTERA_TEMPORAL
    SET DIAS_ESTADO=TRUNC(LV_FECHA)-TRUNC(FECFINCAL+DIAS_GRACIA)
    where ESTADO='T';

    -- ACTUALIZO LA PRIMERA CUOTA VENCIDA CON EL ESTADO='E' QUE ES VENCIDA.
    UPDATE CRED_RECLA_CARTERA_TEMPORAL
    SET ESTADO='E'
    where ESTADO='T';


    --SE ACTUALIZA EL NUMERO DE DIAS EN EL RESTO DE CUOTAS VENCIDAS
    -- QUE NO SEA LA PRIMERA VENCIDA, CONSIDERANDO LOS DIAS DE GRACIA
    -- EN VISTA QUE SI NO LO HACEMOS ASI EN LAS TABLAS DE AMORTIZACION
    -- CON VENCIMIENTOS MENORES A MENSUALES VA OCURRIR QUE LA PRIMERA CUOA
    -- VA TENER MENOS DE DIAS DE VENCIDO QUE LA SEGUNDA CUOTA VENCIDA
    -- POR TANTO SE OPTA EN CONSIDERAR EN TODAS LAS CUOTAS VENCIDAS LOS DIAS DE GRACIA.


    UPDATE CRED_RECLA_CARTERA_TEMPORAL
    SET DIAS_ESTADO=TRUNC(LV_FECHA)-TRUNC(FECFINCAL+DIAS_GRACIA)
    where ESTADO='E';

    -- ACTUALIZA LOS DIAS EN LAS CUOTAS QUE NO SEAN VENCIDAS
    UPDATE CRED_RECLA_CARTERA_TEMPORAL
    SET DIAS_ESTADO=TRUNC(FECFINCAL)-TRUNC(LV_FECHA)
    where ESTADO<>'E';

    -- ACTUALIZAMOS CON 1 DIA DE ESTADO SI EL NUMERO DE DIAS ES NEGATIVO.
    UPDATE CRED_RECLA_CARTERA_TEMPORAL
    SET DIAS_ESTADO=CASE WHEN DIAS_ESTADO<1 THEN 1 ELSE DIAS_ESTADO END;

    -- CAMBIO EL ESTADO A DEVENGADO DE TODOS LOS CREDITOS QUE TENGAN UNA CUOTA VENCIDA
    UPDATE CRED_RECLA_CARTERA_TEMPORAL
    SET ESTADO='D'
    WHERE ESTADO<>'E' AND NUMERO_CREDITO IN
    (
      SELECT A.NUMERO_CREDITO
      FROM CRED_RECLA_CARTERA_TEMPORAL A
      WHERE A.ESTADO='E'
      GROUP BY A.NUMERO_CREDITO
    );

    -- hasta aqui las modificaciones
    -- realizadas el 01/09/2014 por M.V.


    --DBMS_OUTPUT.PUT_LINE('COLOCA ESTADOS Y DIAS ' || TO_CHAR(SYSDATE,'HH24:MI'));
    --Coloco cuentas contables
    
    -- nuevo el 8 de marzo del 2016 mod. MV.

    --selecciona el proceso contable al que corresponde la maduracion de cartera VIGENTE.

    BEGIN
      SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
      into ln_proceso_relacion,ln_codigo_transaccion
      FROM CRED_RELA_PROCESOS_CARTERA 
      where codigo_rela_padre=0 AND CODIGO_RELACION=1 --maduracion cartera vigente
      and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
    exception when OTHERS then
      ln_proceso_relacion:=0;
      PV_ERR := 'No existe cofigurado el proceso de Maduracion de Cartera VIGENTE en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0 AND AND CODIGO_RELACION=1' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
      return; 
    end;
 
    
    -------------------------- 
    --actualiza cuenta contable de maduracion de cartera vigente
    BEGIN
        IF TRUNC(LV_FECHA) = LAST_DAY(TRUNC(LV_FECHA))  THEN--TOME EL ULTIMA DIA DEL MES
           ----creditos que se acogen a lo establecido en la Resolucion No. 367-2017-F
           ----expedida el 08 de mayo de 2017, de acuerdo al Articulo Unico, numeral 7: 
            UPDATE CRED_RECLA_CARTERA_TEMPORAL T SET T.ESTADO = 'I'
            WHERE T.NUMERO_CREDITO IN(SELECT CP.NUMERO_CREDITO 
                                       FROM CRED_COMPRA_CARTERA CP
                                        WHERE CP.NUMERO_CREDITO 
                                             NOT IN
                                             (SELECT CT.NUMERO_CREDITO 
                                              FROM cred_castigo_cartera CT 
                                              WHERE CT.NUMERO_CREDITO = cp.numero_credito
                                              AND CT.ESTADO_NUEVO ='S'
                                              )
                                       );
                     
            update CRED_RECLA_CARTERA_TEMPORAL 
            set cc =
            NVL((SELECT MAX(cue_codigo)
            FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
            WHERE CP.CODIGO_PROC_CONTABLE = ln_proceso_relacion
            AND CP.CODIGO_PROC_CONTABLE = DP.CODIGO_PROC_CONTABLE
            AND CP.CODIGO_GRUPO = GRUCRE.CODIGO_GRUPO
            AND DP.COM_CRE_DEB = 'D' 
            ), 'SIN_CUENTA')
            WHERE ESTADO='I'
            AND NUMERO_CREDITO IN(SELECT CP.NUMERO_CREDITO 
                                       FROM CRED_COMPRA_CARTERA CP
                                        WHERE CP.NUMERO_CREDITO 
                                             NOT IN
                                             (SELECT CT.NUMERO_CREDITO 
                                              FROM cred_castigo_cartera CT 
                                              WHERE CT.NUMERO_CREDITO = cp.numero_credito
                                              AND CT.ESTADO_NUEVO ='S'
                                              )
                                    );
                                  
            update CRED_RECLA_CARTERA_TEMPORAL set cc=
            NVL((SELECT MAX(cue_codigo)
            FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
            WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
            AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
            AND CP.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
            AND DP.COM_CRE_DEB='D' and (DIAS_ESTADO between rango_dias_ini and rango_dias_fin)
            ), 'SIN_CUENTA')
            WHERE ESTADO='I'
            AND NUMERO_CREDITO NOT IN (SELECT CP.NUMERO_CREDITO 
                                       FROM CRED_COMPRA_CARTERA CP
                                        WHERE CP.NUMERO_CREDITO 
                                             NOT IN
                                             (SELECT CT.NUMERO_CREDITO 
                                              FROM cred_castigo_cartera CT 
                                              WHERE CT.NUMERO_CREDITO = cp.numero_credito
                                              AND CT.ESTADO_NUEVO ='S'
                                              )
                                    ) ; 
                      
      ELSE
            update CRED_RECLA_CARTERA_TEMPORAL set cc=
            NVL((SELECT MAX(cue_codigo)
            FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
            WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
            AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
            AND CP.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
            AND DP.COM_CRE_DEB='D' and (DIAS_ESTADO between rango_dias_ini and rango_dias_fin)
            ), 'SIN_CUENTA')
            WHERE ESTADO='I';      
                    
        END IF;  
         
      
          --validamos que se hayan actualizado bien las cuentas contables    
          select count(*)
          into ln_sin_cuenta
          from CRED_RECLA_CARTERA_TEMPORAL
          where estado='I'
          and cc like 'SIN_CUENTA%';
          
          if nvl(ln_sin_cuenta,0)>0 then
             pv_err:='No se actualizaron las cuentas contables en maduracion cartera VIGENTE, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
             return;
          end if;

    exception when OTHERS then
       PV_ERR := 'Error al actualizar el codigo de cuenta contable en cartera VIGENTE, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
       return;
    end;

    --selecciona el proceso contable al que corresponde la maduracion de cartera VENCIDA.

    BEGIN
      SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
      into ln_proceso_relacion,ln_codigo_transaccion
      FROM CRED_RELA_PROCESOS_CARTERA 
      where codigo_rela_padre=0 AND CODIGO_RELACION=2 --maduracion cartera vencida
      and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
    exception when OTHERS then
      ln_proceso_relacion:=0;
      PV_ERR := 'No existe cofigurado el proceso de Maduracion de Cartera VENCIDA en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0 AND AND CODIGO_RELACION=2' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
      return; 
    end;

    --actualiza cuenta contable de maduracion de cartera vencida
    BEGIN
          update CRED_RECLA_CARTERA_TEMPORAL set cc=
          NVL((SELECT MAX(cue_codigo)
          FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
          WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
          AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
          AND CP.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
          AND DP.COM_CRE_DEB='D' and (DIAS_ESTADO between rango_dias_ini and rango_dias_fin)),'SIN_CUENTA')
          WHERE ESTADO='E'; --VENCIDA

          --validamos que se hayan actualizado bien las cuentas contables    
          select count(*)
          into ln_sin_cuenta
          from CRED_RECLA_CARTERA_TEMPORAL
          where estado='E'
          and cc like 'SIN_CUENTA%';
          
          if nvl(ln_sin_cuenta,0)>0 then
             pv_err:='No se actualizaron las cuentas contables en maduracion cartera VENCIDA, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
             return;
          end if;   
           
    exception when OTHERS then
       PV_ERR := 'Error al actualizar el codigo de cuenta contable en cartera VENCIDA, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
       return;
    end;

    --selecciona el proceso contable al que corresponde la maduracion de cartera NO DEVENGA

    BEGIN
      SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
      into ln_proceso_relacion,ln_codigo_transaccion
      FROM CRED_RELA_PROCESOS_CARTERA 
      where codigo_rela_padre=0 AND CODIGO_RELACION=3 --maduracion cartera no devenga
      and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
    exception when OTHERS then
      ln_proceso_relacion:=0;
      PV_ERR := 'No existe cofigurado el proceso de Maduracion de Cartera NO DEVENGA en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0 AND AND CODIGO_RELACION=3' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
      return; 
    end;

    --actualiza cuenta contable de maduracion de cartera no devega
    BEGIN
          update CRED_RECLA_CARTERA_TEMPORAL set cc=
          NVL((SELECT MAX(cue_codigo)
          FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
          WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
          AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
          AND CP.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
          AND DP.COM_CRE_DEB='D' and (DIAS_ESTADO between rango_dias_ini and rango_dias_fin)),'SIN_CUENTA')
          WHERE ESTADO='D'; --NO DEVENGA

          --validamos que se hayan actualizado bien las cuentas contables    
          select count(*)
          into ln_sin_cuenta
          from CRED_RECLA_CARTERA_TEMPORAL
          where estado='D'
          and cc like 'SIN_CUENTA%';
          
          if nvl(ln_sin_cuenta,0)>0 then
             pv_err:='No se actualizaron las cuentas contables en maduracion cartera NO DEVENGA, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
             return;
          end if;       
    exception when OTHERS then
       PV_ERR := 'Error al actualizar el codigo de cuenta contable en cartera NO DEVENGA, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
       return;
    end;

    --fin nuevo el 8 de marzo del 2016 mod. MV.
    
    --Respaldos los estados de la cartera que se colocaron hoy
    /*
    INSERT INTO CRED_RECLA_CART_HISTO_TEMPORAL
    SELECT
    trunc(LV_FECHA) FECHA,CODIGO_SUCURSAL,NUMERO_CREDITO,ORDENCAL,FECFINCAL,SALDOCAL,CAPITALCAL,INTERESCAL,
    DIASINTCAL,MORACAL,DIASMORACAL,RUBROSCAL,ESTADO,DIAS_GRACIA,DIAS_ESTADO,CC,
    NVL(INTERESPER,0),NVL(INTERES_ANIOANT,0),GRUCRE.CODIGO_GRUPO, interes_1,0
    FROM CRED_RECLA_CARTERA_TEMPORAL;
    --Actualiza los estados en la tabla de amortizacion
    */

    /* ANTES
    UPDATE CRED_TABLA_AMORTIZA_VARIABLE A
    SET A.ESTADO=(
    SELECT T.ESTADO FROM CRED_RECLA_CARTERA_TEMPORAL T
    WHERE T.NUMERO_CREDITO=A.NUMERO_CREDITO
    AND T.ORDENCAL=A.ORDENCAL)
    WHERE A.ESTADOCAL='P'
    AND NVL(A.ESTADO,'P')<>'S'
    AND NUMERO_CREDITO IN
    (SELECT NUMERO_CREDITO FROM CRED_CREDITOS
    WHERE CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO);
    */
    
    /*
    UPDATE CRED_TABLA_AMORTIZA_VARIABLE A
    SET A.ESTADO=(
    SELECT T.ESTADO FROM CRED_RECLA_CARTERA_TEMPORAL T
    WHERE T.NUMERO_CREDITO=A.NUMERO_CREDITO
    AND T.ORDENCAL=A.ORDENCAL)
    WHERE 
    NUMERO_CREDITO IN
    (SELECT NUMERO_CREDITO FROM CRED_CREDITOS
    WHERE CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO)
    AND A.ESTADOCAL='P'
    AND NVL(A.ESTADO,'P')<>'S';

    */

  /*DESDE AQUI COMIENZA EL PROCESO DE CONTABILIZACION*/

    FOR S IN (
        SELECT DISTINCT CODIGO_SUCURSAL 
        FROM CRED_RECLA_CARTERA_TEMPORAL
        where codigo_sucursal=1
    ) LOOP
    /*
      if s.codigo_sucursal=10 then 
          PV_ERR := 'suc 4';
          return;
      end if;
     */ 
      --solo cambia las edades
      DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;

      INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
      SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
      CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
      SUM(INTERESCAL) INTERES,
      SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
      SUM(INTERES_ANIOANT) INTERES_ANIOANT,
      SUM(INTERES_1) INTERES_1, --agregado el 1/06/2020
      0
      FROM(
        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,
        NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT,T.ESTADO,
        T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,
        NVL(H.CC,T.CC) CCA, NVL(T.INTERES_1,0) INTERES_1
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (TRUNC(H.FECHA)=TRUNC(LV_FECHA-1) AND T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL)
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) WHERE ESTADO=ESTADOA
      AND CC<>CCA
      GROUP BY ESTADO,CC,ESTADOA,CCA;
      

               
        DBMS_OUTPUT.PUT_LINE('conta' || TO_CHAR(LV_FECHA,'HH24:MI'));

      --nuevo el 8 de marzo del 2016 MV.
      --selecciona la transaccion del proceso contable al que corresponde la maduracion de cartera
      BEGIN
        SELECT max(CODIGO_TRANSACCION)
        into ln_codigo_transaccion
        FROM CRED_RELA_PROCESOS_CARTERA 
        where codigo_rela_padre=0 --maduracion cartera
        and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
      exception when OTHERS then
        ln_proceso_relacion:=0;
        PV_ERR := 'No existe cofigurado el proceso de Maduracion de Cartera en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
        return; 
      end; 
          
      --Respalda los valores que contabiliza. MV. 01/10/2016
      /*
      INSERT INTO CRED_HISTO_MADURA_CARTERA
      SELECT LV_FECHA, 'MADURA CARTERA', LN_CODIGO_TRANSACCION, NUMERO_CREDITO, ORDENCAL,ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
      CC CCC,CCA CCD,CAPITALCAL VALOR,
      INTERESCAL INTERES,
      CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END INTERESP,
      INTERES_ANIOANT INTERES_ANIOANT,GRUCRE.CODIGO_GRUPO,
      FECFINCAL, DIAS_ESTADO, DIASMORACAL,
      INTERES_1 
      FROM(
        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,
        NVL(H.CC,T.CC) CCA,
        T.FECFINCAL, T.DIAS_ESTADO, T.DIASMORACAL,
        NVL(T.INTERES_1,0) INTERES_1
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(LV_FECHA-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) WHERE ESTADO=ESTADOA
      AND CC<>CCA;
      */   
      -- FIN MV. 01/10/2016
      
      --migquita PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,S.CODIGO_SUCURSAL,PV_ERR);    

      
      IF PV_ERR IS NOT NULL THEN
         --DBMS_OUTPUT.PUT_LINE('ERR RECCAR MT:' || PV_ERR );
         PV_ERR:='Error al llamar -PK_CREDITO.P_CRECONTAREC- codigo grupo: ' || GRUCRE.CODIGO_GRUPO || ' Err: ' || pv_err;
         RETURN;
      END IF;

      -- fin nuevo nuevo el 8 de marzo del 2016 MV.
      
      
      --maduracion de la cartera vigente
      --creditos que fueron liquidados el dia anterior

      --nuevo el 8 de marzo del 2016 Mv.
      --selecciona el proceso contable al que corresponde la maduracion de cartera VIGENTE.
      BEGIN
        SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
        into ln_proceso_relacion,ln_codigo_transaccion
        FROM CRED_RELA_PROCESOS_CARTERA 
        where codigo_rela_padre=0 AND CODIGO_RELACION=1 --maduracion cartera vigente
        and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
      exception when OTHERS then
        ln_proceso_relacion:=0;
        PV_ERR := 'No existe cofigurado el proceso de Maduracion de Cartera VIGENTE en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0 AND AND CODIGO_RELACION=1' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
        return; 
      end;
      
      --fin nuevo
      DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;
      return; ----migquita
      
      INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
      SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
      CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
      SUM(INTERESCAL) INTERES,
      SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
      SUM(INTERES_ANIOANT) INTERES_ANIOANT,
      SUM(INTERES_1) INTERES_1, --mod. el 1/06/2020
      0
       FROM(
        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,
        NVL(T.INTERES_1,0) INTERES_1,
        NVL(H.CC,
                (SELECT MAX(cue_codigo)
                FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
                WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
                AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
                AND CP.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
                --AND CP.ESTADO_CARTERA='I' --VIGENTE  --COMENTO EL 8 DE MARZO DEL 2016
                AND DP.COM_CRE_DEB='D' and (T.DIAS_ESTADO+1 between rango_dias_ini and rango_dias_fin))
        ) CCA
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(LV_FECHA-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        AND H.ESTADO IS NULL
        AND T.NUMERO_CREDITO IN (
            SELECT NUMERO_CREDITO FROM CRED_CREDITOS
            WHERE TRUNC(FECHA_CREDITO)=TRUNC(LV_FECHA-1)
        )
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) WHERE ESTADO=ESTADOA
      AND ESTADO='I'
      AND CC<>CCA
      GROUP BY ESTADO,CC,ESTADOA,CCA;


      --nuevo el 8 de marzo del 2016 MV.
      --selecciona el proceso contable al que corresponde la maduracion de cartera
      BEGIN
        SELECT max(CODIGO_TRANSACCION)
        into ln_codigo_transaccion
        FROM CRED_RELA_PROCESOS_CARTERA 
        where codigo_rela_padre=0 --maduracion cartera
        and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
      exception when OTHERS then
        ln_proceso_relacion:=0;
        PV_ERR := 'No existe cofigurado el proceso de Maduracion de Cartera en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
        return; 
      end;     

      --Respalda los valores que contabiliza. MV. 01/10/2016
      INSERT INTO CRED_HISTO_MADURA_CARTERA
      SELECT LV_FECHA, 'MADURACION CARTERA VIGENTE', LN_CODIGO_TRANSACCION, NUMERO_CREDITO, ORDENCAL,ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
      CC CCC,CCA CCD,CAPITALCAL VALOR,
      INTERESCAL INTERES,
      CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END INTERESP,
      INTERES_ANIOANT INTERES_ANIOANT,GRUCRE.CODIGO_GRUPO,
      FECFINCAL, DIAS_ESTADO, DIASMORACAL,
      INTERES_1
      FROM(
        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,
        NVL(T.INTERES_1,0) INTERES_1,
        NVL(H.CC,
                (SELECT MAX(cue_codigo)
                FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
                WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
                AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
                AND CP.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
                --AND CP.ESTADO_CARTERA='I' --VIGENTE  --COMENTO EL 8 DE MARZO DEL 2016
                AND DP.COM_CRE_DEB='D' and (T.DIAS_ESTADO+1 between rango_dias_ini and rango_dias_fin))
        ) CCA,
        T.FECFINCAL, T.DIAS_ESTADO, T.DIASMORACAL
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(LV_FECHA-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        AND H.ESTADO IS NULL
        AND T.NUMERO_CREDITO IN (
            SELECT NUMERO_CREDITO FROM CRED_CREDITOS
            WHERE TRUNC(FECHA_CREDITO)=TRUNC(LV_FECHA-1)
        )
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) WHERE ESTADO=ESTADOA
      AND ESTADO='I'
      AND CC<>CCA;         
      -- FIN MV. 01/10/2016

      PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,S.CODIGO_SUCURSAL,PV_ERR);    

      IF PV_ERR IS NOT NULL THEN
         --DBMS_OUTPUT.PUT_LINE('ERR RECCAR MT:' || PV_ERR );
         PV_ERR:='Error al llamar -PK_CREDITO.P_CRECONTAREC- codigo grupo: ' || GRUCRE.CODIGO_GRUPO || ' Err: ' || pv_err;
         RETURN;
      END IF;

      -- fin nuevo nuevo el 8 de marzo del 2016 MV.      


    ------------------------------------------VIGENTE A VENCIDA Y NO DEVENGA (REVERSA PROV Y CUENTAS ORDEN)
      DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;

      INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
      SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
      CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
      SUM(INTERESCAL) INTERES,
      SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
      SUM(INTERES_ANIOANT) INTERES_ANIOANT,
      SUM(INTERES_1) INTERES_1, --mod. 1/06/2020
      0
      FROM(
          SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,NVL(H.CC,T.CC) CCA,
          NVL(T.INTERES_1,0) INTERES_1
          FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
          ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(LV_FECHA-1))
          WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
          ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) WHERE ESTADOA='I' AND ESTADO IN ('E','D')
      GROUP BY ESTADO,CC,ESTADOA,CCA;
      

--NUEVO
       insert into CRED_DETALLE_CONTAB_RECLA  
       SELECT TAB.FECHA_GENERA,TAB.NUMERO_CREDITO,TAB.ORDENCAL,TAB.CAPITALCAL,TAB.INTERESCAL,TAB.INTERESPER,
       TAB.ESTADO,TAB.CC,TAB.ESTADOA,TAB.CCA,
       'VIGENTE_A_VENCIDA_NODEVENGA',GRUCRE.CODIGO_GRUPO,
       CODIGO_SUCURSAL,DIASINTCAL,MORACAL,DIASMORACAL,DIAS_GRACIA,
       DIAS_ESTADO,INTERES_ANIOANT, 
       TAB.INTERES_1
       FROM (       
        SELECT TRUNC(SYSDATE) FECHA_GENERA,T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,NVL(H.CC,T.CC) CCA
        ,nvl(T.CODIGO_SUCURSAL,1) CODIGO_SUCURSAL,nvl(T.DIASINTCAL,0) DIASINTCAL,nvl(round(T.MORACAL,2),0) MORACAL,nvl(T.DIASMORACAL,0) DIASMORACAL,nvl(T.DIAS_GRACIA,0) DIAS_GRACIA,nvl(T.DIAS_ESTADO,0) DIAS_ESTADO,nvl(round(T.INTERES_ANIOANT,2),0) INTERES_ANIOANT,
        NVL(T.INTERES_1,0) INTERES_1        
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(SYSDATE-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) TAB WHERE ESTADOA='I' AND ESTADO IN ('E','D');
--NUEVO

      --nuevo 9 de marzo del 2016 mv.
      BEGIN
        SELECT CODIGO_TRANSACCION
        into ln_codigo_transaccion
        FROM CRED_RELA_PROCESOS_CARTERA 
        where codigo_rela_padre=9 --Obtiene los codigos de transaccion para pasar de vigente a vencida y no devenga
        and CODIGO_RELACION=1
        and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
      exception when OTHERS then
        ln_proceso_relacion:=0;
        PV_ERR := 'No existe cofigurado el proceso de obtener transaccion para VIGENTE A VENCIDA Y NO DEVENGA en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=9 and CODIGO_RELACION=1' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
        return; 
      end;     

      PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,S.CODIGO_SUCURSAL,PV_ERR);    

      IF PV_ERR IS NOT NULL THEN
         PV_ERR:='Error al llamar -PK_CREDITO.P_CRECONTAREC- VIGENTE A VENCIDA Y NO DEVENGA codigo grupo: ' || GRUCRE.CODIGO_GRUPO || ' Err: ' || pv_err;

         RETURN;
      END IF;
      --fin nuevo 9 de marzo del 2016 mv.      
      

      select ROUND(saldo_interes,2),
          case when saldo_interes <= interes_periodo then round(saldo_interes,2)
               else round(interes_periodo,2) end interes_periodo,

          case when saldo_interes <= interes_periodo then 0
               else round((saldo_interes-interes_periodo),2) end interes_anio_ant,
         interes, interes_1      
         INTO LN_INTACT,LN_INTPER,LN_INTANT, LN_INTERES_CUOTA, LN_INTERES_DIST

      from (
          SELECT round(SUM(NVL(INTERES,0)),2) saldo_interes, --MOD. 8/07/2020
          round(SUM(NVL(INTERESP,0)),2) interes_periodo,
          round(SUM(NVL(INTERES_ANIOANT,0)),2) interes_anio_ant,
          round(SUM(NVL(INTERES,0)),2) interes, --agregado el 1/06/2020
          round(SUM(NVL(INTERES_1,0)),2) interes_1 --agregado el 1/06/2020
          FROM CRED_REC_CART_CONTA_TEMPORAL
          --condicion colocada el 4 de septiembre del 2015 para que tome unicamente las cuotas vencidas y no devenga
          where ESTADO_CARPRI IN ('E','D')  --mod 23-dic. 2015 por L.V. y M.V.
      );

      --agregado el 1/06/2020
      if ln_intant<0 then 
         ln_intant:=0;
      end if;
      
      if ln_intper<0 then 
         ln_intper:=0;
      end if;
      --fin 
      
      dbms_output.put_line('Grupo:' || GRUCRE.CODIGO_GRUPO ||
                                    ' Interes Act: ' || LN_INTACT ||
                                    ' Interes periodo: ' || LN_INTPER ||
                                    ' Interes Per. Anterior: ' || LN_INTANT );
                                    
      if nvl(LN_INTACT,0)+nvl(LN_INTERES_DIST,0)>0 then  --mod 8/07/2020
          --agregado el 19 de noviembre del 2015
          --mod. 8/07/2020 para el tema de reversion interes a?o anterior
          LN_INTACT:=nvl(LN_INTACT,0)+nvl(LN_INTERES_DIST,0);
          --fin mod. 8/07/2020

          insert into CRED_CONTA_RECLA_REV_INT
          values (GRUCRE.CODIGO_GRUPO, LN_INTACT,LN_INTPER,LN_INTANT, s.codigo_sucursal,sysdate,LN_INTERES_CUOTA, LN_INTERES_DIST);
          -- fin           
          PK_CREDITO.P_CONTAREVINT(10,GRUCRE.CODIGO_GRUPO,round(LN_INTACT,2),round(LN_INTPER,2),round(LN_INTANT,2),S.CODIGO_SUCURSAL,PV_ERR);--Reversa interes

          IF PV_ERR IS NOT NULL THEN
             DBMS_OUTPUT.PUT_LINE('ERR CONT I-ED_RI:' || PV_ERR);
             RETURN;
          END IF;
      end if;
      
      --registro de la cuentas de orden de intereses
      if nvl(LN_INTACT,0)>0 then
          --nuevo 9 de marzo del 2016
          begin
              SELECT codigo_proc_contable,codigo_transaccion 
              into ln_proceso_relacion,ln_codigo_transaccion
              FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=2  -- este parametro es fijo RECLASIF. DE INTERES DE VIGENTE A CUENTAS DE ORDEN (P_RECAR)
              and codigo_relacion=1 
              and codigo_grupo=GRUCRE.CODIGO_GRUPO;
          exception when others then
              ln_proceso_relacion:=0;
              PV_ERR := 'No existe cofigurado la relacion del proceso de RECLASIF. DE INTERES DE VIGENTE A VENCIDA. CUENTAS DE ORDEN en la tabla CRED_RELA_PROCESOS_CARTERA' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
              return;
          end;        
          
          PK_CREDITO.P_CRECONTAPROC (7, ln_proceso_relacion,S.CODIGO_SUCURSAL,LN_INTACT,ln_codigo_transaccion,0,PV_ERR);--Cuentas Orden 

          IF PV_ERR IS NOT NULL THEN
             PV_ERR:='ERROR EN PK_CREDITO.P_CRECONTAREC RECLA INTERES DE VIGENTE A VENCIDA Y NO DEVENGA 
             codigo grupo: ' || GRUCRE.CODIGO_GRUPO || ' Err: ' || pv_err;
             RETURN;
          END IF;
          --fin 9 de marzo del 2016
      end if;

    ------------------------------------------VENCIDA A VIGENTE
      DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;
      
      INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
      SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
      CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
      SUM(INTERESCAL) INTERES,
      SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
      SUM(INTERES_ANIOANT) INTERES_ANIOANT,
      SUM(INTERES_1) INTERES_1, --MOD. 1/06/2020   
      0
       FROM(
        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT, T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,NVL(H.CC,T.CC) CCA,
        NVL(T.INTERES_1,0) INTERES_1
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(LV_FECHA-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) WHERE ESTADOA='E' AND ESTADO ='I'
      GROUP BY ESTADO,CC,ESTADOA,CCA;
      
      --NUEVO
       insert into CRED_DETALLE_CONTAB_RECLA  
       SELECT TAB.FECHA_GENERA,TAB.NUMERO_CREDITO,TAB.ORDENCAL,TAB.CAPITALCAL,TAB.INTERESCAL,TAB.INTERESPER,
       TAB.ESTADO,TAB.CC,TAB.ESTADOA,TAB.CCA,
       'VENCIDA A VIGENTE',GRUCRE.CODIGO_GRUPO,
       CODIGO_SUCURSAL,DIASINTCAL,MORACAL,DIASMORACAL,DIAS_GRACIA,
       DIAS_ESTADO,INTERES_ANIOANT,
       TAB.INTERES_1
       FROM (       
        SELECT TRUNC(SYSDATE) FECHA_GENERA,T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,NVL(H.CC,T.CC) CCA
        ,nvl(T.CODIGO_SUCURSAL,1) CODIGO_SUCURSAL,nvl(T.DIASINTCAL,0) DIASINTCAL,nvl(round(T.MORACAL,2),0) MORACAL,nvl(T.DIASMORACAL,0) DIASMORACAL,nvl(T.DIAS_GRACIA,0) DIAS_GRACIA,nvl(T.DIAS_ESTADO,0) DIAS_ESTADO,nvl(round(T.INTERES_ANIOANT,2),0) INTERES_ANIOANT,
        NVL(T.INTERES_1,0) INTERES_1
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(SYSDATE-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) TAB WHERE ESTADOA='E' AND ESTADO IN ('I');
      --NUEVO

      --nuevo 9 de marzo del 2016 mv.
      BEGIN
        SELECT CODIGO_TRANSACCION
        into ln_codigo_transaccion
        FROM CRED_RELA_PROCESOS_CARTERA 
        where codigo_rela_padre=9 --SOLO TIENE EL CODIGO DE  TRANSACCION
        and CODIGO_RELACION=2
        and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
      exception when OTHERS then
        ln_proceso_relacion:=0;
        PV_ERR := 'No existe cofigurado el codigo de transaccion DE VENCIDA A VIGENTE en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=9 and CODIGO_RELACION=2' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
        return; 
      end;     

      PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,S.CODIGO_SUCURSAL,PV_ERR);    

      IF PV_ERR IS NOT NULL THEN
         PV_ERR:='ERROR EN PK_CREDITO.P_CRECONTAREC VENCIDA A VIGENTE '||pv_err;
         RETURN;
      END IF;
      --fin nuevo 9 de marzo del 2016 mv.        

    ------------------------------------------DEVENGA A VIGENTE (CUENTAS ORDEN)
      DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;
      INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
      SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
      CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
      SUM(INTERESCAL) INTERES,
      SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
      SUM(INTERES_ANIOANT) INTERES_ANIOANT,
      SUM(INTERES_1) INTERES_1, --MOD. 1/06/2020
      0
       FROM(
        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,NVL(H.CC,T.CC) CCA,
        NVL(T.INTERES_1,0) INTERES_1
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(LV_FECHA-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) WHERE ESTADOA='D' AND ESTADO ='I'
      GROUP BY ESTADO,CC,ESTADOA,CCA;

              --NUEVO
       insert into CRED_DETALLE_CONTAB_RECLA  
       SELECT TAB.FECHA_GENERA,TAB.NUMERO_CREDITO,TAB.ORDENCAL,TAB.CAPITALCAL,TAB.INTERESCAL,TAB.INTERESPER,
       TAB.ESTADO,TAB.CC,TAB.ESTADOA,TAB.CCA,
       'NODEVENGA_A_VIGENTE',GRUCRE.CODIGO_GRUPO,
       CODIGO_SUCURSAL,DIASINTCAL,MORACAL,DIASMORACAL,DIAS_GRACIA,
       DIAS_ESTADO,INTERES_ANIOANT,
       TAB.INTERES_1
       FROM (       
        SELECT TRUNC(SYSDATE) FECHA_GENERA,T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,NVL(H.CC,T.CC) CCA
        ,nvl(T.CODIGO_SUCURSAL,1) CODIGO_SUCURSAL,nvl(T.DIASINTCAL,0) DIASINTCAL,nvl(round(T.MORACAL,2),0) MORACAL,nvl(T.DIASMORACAL,0) DIASMORACAL,nvl(T.DIAS_GRACIA,0) DIAS_GRACIA,nvl(T.DIAS_ESTADO,0) DIAS_ESTADO,nvl(round(T.INTERES_ANIOANT,2),0) INTERES_ANIOANT,
        NVL(T.INTERES_1,0) INTERES_1
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(SYSDATE-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) TAB WHERE ESTADOA='D' AND ESTADO IN ('I');
      --NUEVO

      --nuevo 9 de marzo del 2016 mv.
      BEGIN
        SELECT CODIGO_TRANSACCION
        into ln_codigo_transaccion
        FROM CRED_RELA_PROCESOS_CARTERA 
        where codigo_rela_padre=9 --SOLO TIENE EL CODIGO DE  TRANSACCION
        and CODIGO_RELACION=3
        and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
      exception when OTHERS then
        ln_proceso_relacion:=0;
        PV_ERR := 'No existe cofigurado el codigo de transaccion PARA NO DEVENGA A VIGENTE en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=9 and CODIGO_RELACION=3' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
        return; 
      end;     

      PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,S.CODIGO_SUCURSAL,PV_ERR);    

      IF PV_ERR IS NOT NULL THEN
         PV_ERR:='ERROR EN PK_CREDITO.P_CRECONTAREC NO DEVENGA A VIGENTE '||pv_err;
         RETURN;
      END IF;
      --fin nuevo 9 de marzo del 2016 mv.             

        
        --reversion de las cuentas de orden
        SELECT SUM(INTERES) INTO LN_INTACT FROM CRED_REC_CART_CONTA_TEMPORAL;
        if nvl(LN_INTACT,0)>0 then

            begin
                SELECT codigo_proc_contable,codigo_transaccion 
                into ln_proceso_relacion, ln_codigo_transaccion
                FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=3  -- este parametro es fijo REVERSION DE CUENTAS DE ORDEN.  RECLASIF. DE INTERES DE NO DEVEGA  A VIGENTE (P_RECAR)
                and codigo_relacion=1 
                and codigo_grupo=GRUCRE.CODIGO_GRUPO;
            exception when others then
                ln_proceso_relacion:=0;
                PV_ERR := 'No existe cofigurado la relacion del proceso de REVERSION DE CUENTAS DE ORDEN.  RECLASIF. DE INTERES DE NO DEVEGA  A VIGENTE  en la tabla CRED_RELA_PROCESOS_CARTERA' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                return;
            end;        

            PK_CREDITO.P_CRECONTAPROC (7, ln_proceso_relacion,S.CODIGO_SUCURSAL,LN_INTACT,ln_codigo_transaccion,0,PV_ERR);--Cuentas Orden

            IF PV_ERR IS NOT NULL THEN
               pv_err:='ERR CONT D-I_CO. codigo_grupo ' || grucre.codigo_grupo || ' Proceso Rela: '
               || ln_proceso_relacion || ' Codigo TRansaccion: ' || ln_codigo_transaccion || ' Error: ' || PV_ERR;
               RETURN;
            END IF;

            --obtengo el proceso que corresponde a la provision de interes de cartera vigente
            begin
                SELECT codigo_proc_contable, codigo_transaccion
                into ln_proceso_relacion,ln_codigo_transaccion
                FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=1  -- este parametro es fijo y corresponde a la contabilizacion de provisiones de interes de credito
                and codigo_relacion=1 
                and codigo_grupo=GRUCRE.CODIGO_GRUPO;
            exception when others then
                ln_proceso_relacion:=0;
                PV_ERR := 'No existe cofigurado la relacion del proceso de provision de interes de cartera vigente en la tabla CRED_RELA_PROCESOS_CARTERA' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                return;
            end;    
            --Nuevo 9 de marzo del 2016    
            PK_CREDITO.P_CRECONTAPROC (7, ln_proceso_relacion,S.CODIGO_SUCURSAL,LN_INTACT,ln_codigo_transaccion,0,PV_ERR);--Cuentas Orden 

            IF PV_ERR IS NOT NULL THEN
               pv_err:='ERR CONT Interes cartera vigente. codigo_grupo ' || grucre.codigo_grupo || ' Proceso Rela: '
               || ln_proceso_relacion || ' Codigo TRansaccion: ' || ln_codigo_transaccion || ' Error: ' || PV_ERR;
               RETURN;
            END IF;
            -- fin nuevo 9 de marzo del 2016

        end if;
      ------------------------------------------DEVENGA A VENCIDA
      DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;
      INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
      SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
      CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
      SUM(INTERESCAL) INTERES,
      SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
      SUM(INTERES_ANIOANT) INTERES_ANIOANT,
      SUM(INTERES_1) INTERES_1, --MOD. 1/06/2020
      0
       FROM(
        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,NVL(H.CC,T.CC) CCA,
        NVL(T.INTERES_1,0) INTERES_1
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(LV_FECHA-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) WHERE ESTADOA='D' AND ESTADO ='E'
      GROUP BY ESTADO,CC,ESTADOA,CCA;
      
      --NUEVO
       insert into CRED_DETALLE_CONTAB_RECLA  
       SELECT TAB.FECHA_GENERA,TAB.NUMERO_CREDITO,TAB.ORDENCAL,TAB.CAPITALCAL,TAB.INTERESCAL,TAB.INTERESPER,
       TAB.ESTADO,TAB.CC,TAB.ESTADOA,TAB.CCA,
       'NODEVENGA_A_VENCIDA',GRUCRE.CODIGO_GRUPO,
       CODIGO_SUCURSAL,DIASINTCAL,MORACAL,DIASMORACAL,DIAS_GRACIA,
       DIAS_ESTADO,INTERES_ANIOANT,
       TAB.INTERES_1
       FROM (       
        SELECT TRUNC(SYSDATE) FECHA_GENERA,T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,NVL(T.INTERESPER,0) INTERESPER,T.ESTADO,T.CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,NVL(H.CC,T.CC) CCA
        ,nvl(T.CODIGO_SUCURSAL,1) CODIGO_SUCURSAL,nvl(T.DIASINTCAL,0) DIASINTCAL,nvl(round(T.MORACAL,2),0) MORACAL,nvl(T.DIASMORACAL,0) DIASMORACAL,nvl(T.DIAS_GRACIA,0) DIAS_GRACIA,nvl(T.DIAS_ESTADO,0) DIAS_ESTADO,nvl(round(T.INTERES_ANIOANT,2),0) INTERES_ANIOANT,
        NVL(T.INTERES_1,0) INTERES_1
        FROM CRED_RECLA_CARTERA_TEMPORAL T LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
        ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(SYSDATE-1))
        WHERE T.CODIGO_SUCURSAL=S.CODIGO_SUCURSAL
        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
      ) TAB WHERE ESTADOA='D' AND ESTADO IN ('E');
      --NUEVO
      
      --nuevo 9 de marzo del 2016 mv.
      BEGIN
        SELECT CODIGO_TRANSACCION
        into ln_codigo_transaccion
        FROM CRED_RELA_PROCESOS_CARTERA 
        where codigo_rela_padre=9 --SOLO TIENE EL CODIGO DE  TRANSACCION
        and CODIGO_RELACION=4
        and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
      exception when OTHERS then
        ln_proceso_relacion:=0;
        PV_ERR := 'No existe cofigurado el codigo de transaccion PARA NO DEVENGA A VENCIDA en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=9 and CODIGO_RELACION=4' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
        return; 
      end;     

      PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,S.CODIGO_SUCURSAL,PV_ERR);    

      IF PV_ERR IS NOT NULL THEN
         PV_ERR:='ERROR EN PK_CREDITO.P_CRECONTAREC NO DEVENGA A VENCIDA '||pv_err;
         RETURN;
      END IF;
      --fin nuevo 9 de marzo del 2016 mv.     
      
    END LOOP;

  END LOOP;
    INSERT INTO PROCESOS_DIARIOS_EXITO VALUES('P_RECAR','OK. RECLASIFICACION CARTERA NUEVO',LV_FECHA);
    PV_ERR:=NULL;
  EXCEPTION WHEN OTHERS THEN
    PV_ERR:=SQLERRM;
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_RECAR','RECLASIFICACION DE CARTERA ',PV_ERR,LV_FECHA);
    commit;

    /*
    set serveroutput on;
    declare 
    lv_e varchar2(500);
    begin
    PK_PROCESOS_AUTOMATICOS.P_RECAR(lv_e);
    dbms_output.put_line(nvl(lv_e,'OK'));
    end;
    */
  end P_RECAR;

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_PROVISION_INTERES_CUENTAS_ANT ( Pn_CodigoEmpresa   in Number,
                                          Pd_FechaCalcula    in Date,
                                          Pn_CodigoCtasProvI in number,
                                          Pn_CodigoCtasProvF in number,
                                          Pv_CodigoError     out Varchar2 )
  IS
    CURSOR c1 IS SELECT * 
                 FROM   CAPTA_CUENTAS_SOCIOS
                 WHERE  codigo_empresa = Pn_CodigoEmpresa
                 AND    (codigo_estado = Pn_CodigoCtasProvI or codigo_estado = Pn_CodigoCtasProvF)
                 and    CODIGO_SOCIO NOT IN (3637) --este socio corresponde a la coopertiva crea.
                ORDER BY codigo_act_financiera, codigo_tipo_cli, codigo_moneda, codigo_producto 
                FOR UPDATE OF provision;
   Ln_Bloqueo_Cheques       Number:=0;
   Ln_Interes1              Number;
   Ln_Interes2              Number;
   Ln_Interes3              Number;
   Ln_TotalInteres          Number;
   Ln_Valor                 Number;
   Lv_Periodicidad          Varchar2(10);
   Ln_NumeroTrx             Number;
   Lv_CodigoError           Varchar2(200);
   Ln_CodigoSucursal        Number;
   Ln_CodigoAgencia         Number;
   Ln_CodigoTransaccion     Number;
   Ln_CodigoConcepto        Number;
   Ln_NuevoSaldoDisp        Number;
   Ln_NuevoSaldoEncaje      Number;
   Ln_NuevoSaldoTotal       Number;
   Lv_Cadena                Varchar2(300);
   Ln_ValorCalcula          Number;
   Ld_FechaUltCapital       Date;
   Ln_Anos                  Number;
   Ln_Meses                 Number;
   Ln_Dias                  Number;
   Ln_CalculoInteres        Number;
   Lv_Cumple                Varchar2(1);
   Ln_bandera               Number;
   Pn_tiempo_Periodicidad   number(16,2):=0; --pasado a meses para el ahorro programado
   Pn_dias                  number:=0; --para el ahorro programado
   Pn_codigo_ahorro_lp      number:=0;--para el ahorro programado
   pn_codigo_periodicidad   VARCHAR2(3):=NULL;--para el ahorro programado
   Pn_NumeroCuotas          number:=0;--para el ahorro programado
   lv_tiene_finalidad_lucro varchar2(1);
   ln_tipo_persona          number:=0;
   ln_tran_ret_int          number:=0; 
   ln_concep_ret_int        number:=0;
   ln_total_interes         number:=0;
   ln_retencion             number:=0;
   ln_porcentaje_ret        number:=0;
   ln_nro_pago              number:=0;
   Ln_TasaAhorroProg        number:=0;
   ln_tasa                  number:=0;
   ln_premio_tasa           number:=0;
   ln_tasa_int1             number:=0; 
   ln_tasa_int2             number:=0; 
   ln_tasa_int3             number:=0;
   ln_tasa_fondo_smart      number:=0;
  BEGIN
    update CAPTA_CUENTAS_SOCIOS set cuen_saldo_disp=0 where cuen_saldo_disp<0;
    update CAPTA_CUENTAS_SOCIOS set cuen_saldo_total=0 where cuen_saldo_total<0;
    
    delete from CONF_PRODUCTOS_CAPITALIZADOS;
    for s in c1 loop
  --      dbms_output.put_line('cta '||s.cuen_numero_cuenta||' socio '||s.codigo_socio);
        Ln_TotalInteres    := 0;
        Ln_Interes1        := 0;
        Ln_Interes2        := 0;
        Ln_Interes3        := 0;
        Ln_Bloqueo_Cheques :=0;
        ln_tasa_int1       :=0;
        ln_tasa_int2       :=0;
        ln_tasa_int3       :=0;        
        BEGIN
          SELECT (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.codigo_persona)) ss) codigo_sucursal, 1
          INTO   Ln_CodigoSucursal, Ln_CodigoAgencia
          FROM   VIMACOOP.pers_personas p
          WHERE  codigo_persona   = s.codigo_socio;
        EXCEPTION WHEN NO_DATA_FOUND THEN
         Pv_CodigoError:=SQLERRM||' NO EXISTE EL SOCIO'|| s.codigo_socio;
        END;
  --      dbms_output.put_line('ok clientes');      
        BEGIN  
          SELECT codigo_transaccion, codigo_concepto
          INTO   Ln_CodigoTransaccion, Ln_CodigoConcepto
          FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
          WHERE  id_transa             = 7
          AND    codigo_act_financiera = s.codigo_act_financiera
          AND    codigo_tipo_cli       = s.codigo_tipo_cli
          AND    codigo_moneda         = s.codigo_moneda
          AND    codigo_producto       = s.codigo_producto
          AND    codigo_empresa        = s.codigo_empresa;
        EXCEPTION WHEN NO_DATA_FOUND THEN
         Pv_CodigoError:=SQLERRM || ' NO EXISTE LA TRANSACCION ID_TRANSA = 7 DEL PRODUCTO ' || s.codigo_producto;
        END;
  --     dbms_output.put_line('ok id_transa');
        BEGIN
          SELECT fecha_ult_capitalizacion
          INTO   Ld_FechaUltCapital
          FROM   CONF_PRODUCTOS_TIPO_CLIENTE
          WHERE  codigo_act_financiera = s.codigo_act_financiera
          AND    codigo_tipo_cli       = s.codigo_tipo_cli
          AND    codigo_moneda         = s.codigo_moneda
          AND    codigo_producto       = s.codigo_producto
          AND    codigo_empresa        = s.codigo_empresa;
        EXCEPTION WHEN NO_DATA_FOUND THEN
         Pv_CodigoError:=SQLERRM||' NO EXISTE LA FECHA DE CAPITALIZACION DEL PRODUCTO' || s.codigo_producto;
        END;  
  --      dbms_output.put_line('ok. produc x tipos cli');
        for p in ( SELECT * 
                   FROM   CONF_TIPOS_PRODUCTOS_CAPTA
                   WHERE  codigo_producto       = s.codigo_producto
                   AND    codigo_act_financiera = s.codigo_act_financiera
                   AND    codigo_tipo_cli       = s.codigo_tipo_cli
                   AND    codigo_moneda         = s.codigo_moneda
                   AND    codigo_empresa        = s.codigo_empresa
                   ORDER BY codigo_empresa,codigo_act_financiera,codigo_tipo_cli,codigo_moneda,codigo_producto,codigo_capta_vista ) loop
                     
            for i in ( SELECT * 
                       FROM   CONF_INTERES_PRODUCTOS_CAPTA
                       WHERE  codigo_producto       = p.codigo_producto
                       AND    codigo_act_financiera = p.codigo_act_financiera
                       AND    codigo_moneda         = p.codigo_moneda
                       AND    codigo_empresa        = p.codigo_empresa
                       AND    codigo_capta_vista    = p.codigo_capta_vista
                       AND    si_no                 = 'S' ) loop
                -- ojo ... considerar los rangos de saldos para el interes         
                -- se debe tomar el periodo (diario, Mensual, Anual)
                -- Anual=360 r.base_calculo1
                -- Mensual = 30
                -- diario = 1
                Ln_CalculoInteres := 0;
                Ln_bandera:=0;

                --=================================================================================
                --=================================================================================

                --SOLO PARA AHORRO PROGRAMADO
                IF I.CODIGO_PRODUCTO = 3 THEN --SOLO PARA AHORRO PROGRAMADO
                  Ln_bandera:=1;                           
                  Pn_tiempo_Periodicidad := 0; 
                  Pn_dias                := 0; 
                  Pn_codigo_ahorro_lp    := 0;
                  pn_codigo_periodicidad := NULL;
                  Pn_NumeroCuotas        := 0;
                  Ln_TasaAhorroProg      :=0;
                   
                  begin
                    select codigo_ahorro_lp 
                    into Pn_codigo_ahorro_lp 
                    from CAPTA_CUENTAS_AHORRO_PROG
                    where cuen_numero_cuenta=s.cuen_numero_cuenta
                    and tipo_transaccion = 'C'
                    AND codigo_empresa = s.codigo_empresa
                    and rownum=1;
                  exception when no_data_found then
                    Pn_codigo_ahorro_lp:=0;
                  end;  

                  begin
                    select codigo_periodicidad,numero_cuotas, tasa_interes
                    into pn_codigo_periodicidad,Pn_NumeroCuotas, Ln_TasaAhorroProg
                    from CAPTA_CAB_AHORRO_PROGRAMADO a
                    where a.codigo_ahorro_lp = Pn_codigo_ahorro_lp
                    and codigo_empresa = s.codigo_empresa
                    and rownum=1;
                  exception when no_data_found then
                    Ln_TasaAhorroProg:=0;
                  end;  

                  Ln_Interes1 := s.cuen_saldo_total * ( Ln_TasaAhorroProg / 100 ) / 360; 
                  Ln_TotalInteres := Ln_TotalInteres + nvl(Ln_Interes1,0);
                  Ln_CalculoInteres := Ln_CalculoInteres + 1;
                  ln_tasa_int1:=Ln_TasaAhorroProg;
                  ln_tasa_int2:=Ln_TasaAhorroProg;
                  ln_tasa_int3:=Ln_TasaAhorroProg;
                  

                --termina AHORRO PROGRAMADO
                --=================================================================================
                --=================================================================================
                ---PARA OTRAS CUENTAS DIFERENTES DEL AHORRO PROGRAMADO
                END IF; --AHORRO PROGRAMADO
                
                IF I.CODIGO_PRODUCTO = 14 THEN --PARA FONDO SMART
                  Ln_bandera:=1;
                  ln_tasa_fondo_smart      :=0;
                  --extrae contrato de fondo smart.
                  begin
                    select max(tasa_interes)
                    into ln_tasa_fondo_smart
                    from capta_fondo_smart 
                    WHERE CUEN_NUMERO_CUENTA_FS=S.CUEN_NUMERO_CUENTA
                    AND estado='N';
                  exception when no_data_found then
                    ln_tasa_fondo_smart:=0;
                  end;  
                  
                  ln_tasa_fondo_smart:=nvl(ln_tasa_fondo_smart,0);
                  
                  Ln_Interes1 := s.cuen_saldo_total * ( ln_tasa_fondo_smart / 100 ) / 360; 
                  Ln_TotalInteres := Ln_TotalInteres + nvl(Ln_Interes1,0);
                  Ln_CalculoInteres := Ln_CalculoInteres + 1;
                  ln_tasa_int1:=ln_tasa_fondo_smart;
                  ln_tasa_int2:=ln_tasa_fondo_smart;
                  ln_tasa_int3:=ln_tasa_fondo_smart;
                END IF; --FONDO SMART
                
                IF I.CODIGO_PRODUCTO NOT IN (3,14) THEN --PARA PRODUCTOS DIFERENTES A AHORRO PROG Y FONDO SMART.
                    --verifica si existe premio en la tasa de interes.
                    begin
                      SELECT max(valor_adicional) 
                      into ln_premio_tasa
                      from capta_premio_tasa 
                      where codigo_socio=s.codigo_socio
                      and to_char(fecha_carga,'MM')=to_char(Pd_FechaCalcula,'MM')
                      AND to_char(fecha_carga,'YYYY')=to_char(Pd_FechaCalcula,'YYYY');
                    exception when no_data_found then 
                      ln_premio_tasa:=0;
                    when others then 
                      Pv_CodigoError:='Error al tratar de obtener el premio por uso de APP. ' || sqlerrm;
                      return;
                    end; 
                    ---ln_premio_tasa:=nvl(ln_premio_tasa,0);
                    ln_premio_tasa:=0;--cambiado 23062022 por entraga en vigencia el nuevo instructivo de tasas req: TASAS MANUAL VR 44 12                   
                    for r in ( SELECT *   
                               FROM   CONF_RANGOS_CALC_INTERES_CAPTA
                               WHERE  codigo_producto            = i.codigo_producto
                               AND    codigo_act_financiera      = i.codigo_act_financiera
                               AND    codigo_moneda              = i.codigo_moneda
                               AND    codigo_tip_int_capta_vista = i.codigo_tip_int_capta_vista
                               AND    codigo_capta_vista         = i.codigo_capta_vista
                               AND    codigo_empresa             = i.codigo_empresa
                               AND    trunc(Pd_FechaCalcula)             >= trunc(fecha_vigencia_inicial)
                               AND    trunc(Pd_FechaCalcula)             <= trunc(fecha_vigencia_final)
                               AND     nvl(canal,'T') = nvl(s.canal,'T')) loop
                               
                               Ln_bandera:=1;                           
                           --se hace round de 0 solamente para poder comparar con enteros y no considerar los decimales 
                           --en la comparacion, ej sald disp=20.23 entonces este se comparara en el rango de 0  20,
                           --sald disp=20.65 se considerara en el rango 21 a 100 y asi susesivamente.
                            if round(s.cuen_saldo_disp,0) between r.rango_inicial and r.rango_final then
                                if i.codigo_tip_int_capta_vista    = 1 then
                                   --mod. el 4/2/2018 para premio tasa
                                   ln_tasa:=r.tasa;
                                   if i.codigo_producto=1 then --solo para ahorros vista
                                      ln_tasa:=r.tasa+ln_premio_tasa;
                                   end if;
                                   --fin mod.
                                   
                                   Ln_Interes1 := s.cuen_saldo_disp * ( ln_tasa / 100 ) / r.base_calculo1; 
                                   Ln_TotalInteres := Ln_TotalInteres + Ln_Interes1;
                                   Ln_CalculoInteres := Ln_CalculoInteres + 1;
                                   ln_tasa_int1:=ln_tasa;
                                   
                                end if;
                            end if;
                            
                            if round(s.cuen_saldo_bloqueado,0) between r.rango_inicial and r.rango_final then
                               if i.codigo_tip_int_capta_vista = 2 then
                                   --mod. el 4/2/2018 para premio tasa
                                   ln_tasa:=r.tasa;
                                   if i.codigo_producto=1 then --solo para ahorros vista
                                      ln_tasa:=r.tasa+ln_premio_tasa;
                                   end if;
                                   --fin mod.                               
                                  Ln_Interes2 := s.cuen_saldo_bloqueado * ( ln_tasa / 100 ) / r.base_calculo1; 
                                  Ln_TotalInteres := Ln_TotalInteres + Ln_Interes2;
                                  Ln_CalculoInteres := Ln_CalculoInteres + 1;
                                  ln_tasa_int2:=ln_tasa;
                               end if;
                            end if;
                               
                            if round(s.cuen_saldo_total,0) between r.rango_inicial and r.rango_final then
                               if i.codigo_tip_int_capta_vista = 3 then
                                   --mod. el 4/2/2018 para premio tasa
                                   ln_tasa:=r.tasa;
                                   if i.codigo_producto=1 then --solo para ahorros vista
                                      ln_tasa:=r.tasa+ln_premio_tasa;
                                   end if;
                                   --fin mod.
                                                                  
                                  -- nuevo para que considere el interes unicamente sobre el
                                  -- saldo total restando el valor de cheques.
                                  Ln_Bloqueo_Cheques:=0;
                                  SELECT nvl(sum(nvl(valor_bloqueo,0)),0) 
                                  INTO   Ln_Bloqueo_Cheques
                                  FROM CAPTA_CUENTAS_BLOQUEADAS 
                                  WHERE  codigo_bloqueo        = 1 -- el 1 significa que es por cheques
                                  AND    cuen_numero_cuenta    = s.cuen_numero_cuenta
                                  AND    codigo_producto       = s.codigo_producto
                                  AND    codigo_act_financiera = s.codigo_act_financiera
                                  AND    codigo_tipo_cli       = s.codigo_tipo_cli
                                  AND    codigo_moneda         = s.codigo_moneda
                                  AND    codigo_empresa        = s.codigo_empresa;
                                  -- fin nuevo
                                  Ln_Interes3 := (s.cuen_saldo_total-Ln_Bloqueo_Cheques) * (ln_tasa / 100 ) / r.base_calculo1; 
                                  Ln_TotalInteres := Ln_TotalInteres + Ln_Interes3;
                                  Ln_CalculoInteres := Ln_CalculoInteres + 1;
                                  ln_tasa_int3:=ln_tasa;

                                  --dbms_output.put_line('saldo calcula: ' || (s.cuen_saldo_total-Ln_Bloqueo_Cheques) || ' tasa: ' || r.tasa || ' Int: ' || Ln_Interes3 || ' Tot Int: ' || Ln_TotalInteres );                           
                               end if;
                            end if;
                    end loop;
                END IF;
                if Ln_bandera=0 then
                  Pv_CodigoError:='No existe tasa de interes de acuerdo a condiciones especificadas. Prod: '||p.codigo_producto || 'Canal: '||s.canal;
                  rollback;
                  insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                  commit;

                  return;
                end if;
                 
                if Ln_CalculoInteres = 0 then
                   null;
                  -- insert into PROCESOS_DIARIOS_EXITO values ('P_PROVISION_INTERES_CUENTAS',' No calcula interes posible error en rangos de saldos ' || 'CUENTA:' || s.cuen_numero_cuenta || '  PRODUCTO: ' || s.codigo_producto, Pd_FechaCalcula );
                end if;
            end loop;
        end loop;

        UPDATE CAPTA_CUENTAS_SOCIOS set PROVISION = nvl(PROVISION,0) + nvl(Ln_TotalInteres,0)
        WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
        AND    codigo_producto       = s.codigo_producto
        AND    codigo_act_financiera = s.codigo_act_financiera
        AND    codigo_moneda         = s.codigo_moneda
        AND    codigo_tipo_cli       = s.codigo_tipo_cli
        AND    codigo_empresa        = s.codigo_empresa;
        if sql%notfound then
           -- dbms_output.put_line('No actualizo cuenta' || s.cuen_numero_cuenta);
           insert into PROCESOS_DIARIOS_EXITO values ('P_PROVISION_INTERES_CUENTAS','No actualizo cuenta' || s.cuen_numero_cuenta|| '  PRODUCTO: ' || s.codigo_producto, Pd_FechaCalcula );
        end if;

        
        UPDATE CAPTA_PROVISION_CUENTAS SET provision_saldo_disp   = nvl(provision_saldo_disp,0)   + NVL(Ln_Interes1,0), 
                                     provision_saldo_encaje = nvl(provision_saldo_encaje,0) + nvl(Ln_Interes2,0),
                                     provision_saldo_total  = nvl(provision_saldo_total,0)  + nvl(Ln_Interes3,0)
        WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
        AND    codigo_producto       = s.codigo_producto
        AND    codigo_act_financiera = s.codigo_act_financiera
        AND    codigo_moneda         = s.codigo_moneda
        AND    codigo_tipo_cli       = s.codigo_tipo_cli
        AND    codigo_empresa        = s.codigo_empresa
        RETURNING provision_saldo_disp, provision_saldo_encaje, provision_saldo_total INTO Ln_NuevoSaldoDisp, Ln_NuevoSaldoEncaje, Ln_NuevoSaldoTotal;

        

        if sql%notfound then                                   
           Ln_NuevoSaldoDisp:=nvl(Ln_Interes1,0);
           Ln_NuevoSaldoEncaje:=nvl(Ln_Interes2,0);
           Ln_NuevoSaldoTotal:=nvl(Ln_Interes3,0);
           INSERT INTO CAPTA_PROVISION_CUENTAS VALUES ( s.codigo_empresa, s.codigo_act_financiera,s.codigo_moneda,s.codigo_tipo_cli,s.codigo_producto,s.cuen_numero_cuenta, Ln_Interes1, Ln_Interes2, Ln_Interes3);
        end if;
        INSERT INTO CAPTA_PROVISION_CUENTAS_X_FEC VALUES 
        (s.codigo_empresa, s.codigo_act_financiera, s.codigo_moneda, s.codigo_tipo_cli, s.codigo_producto, 
        s.cuen_numero_cuenta, Ln_Interes1, Ln_Interes2, Ln_Interes3, 
        nvl(userenv('terminal'),'SERVIDOR'), trunc(Pd_FechaCalcula), s.cuen_saldo_disp, 
        s.cuen_saldo_bloqueado, s.cuen_saldo_total,s.codigo_socio, ln_tasa_int1, ln_tasa_int2, ln_tasa_int3);
        
        ------------------------- Capitalizacion
        begin
          SELECT valor, periodicidad
          INTO   Ln_Valor, Lv_Periodicidad
          FROM   CONF_CAPITALIZACION_CAPTA
          WHERE  codigo_act_financiera = s.codigo_act_financiera
          AND    codigo_moneda         = s.codigo_moneda
          AND    codigo_producto       = s.codigo_producto
          AND    codigo_capta_vista    = 2
          AND    codigo_empresa        = s.codigo_empresa;
          Ln_Anos  := months_between(trunc(Pd_FechaCalcula), Ld_FechaUltCapital)/12;
          Ln_Meses := months_between(trunc(Pd_FechaCalcula), Ld_FechaUltCapital);
          Ln_Dias  := trunc(Pd_FechaCalcula) - Ld_FechaUltCapital;
          
          if Lv_Periodicidad = 'D' and Ln_Dias = Ln_Valor then
             PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( s.codigo_empresa,
                                            s.codigo_act_financiera,
                                            s.codigo_tipo_cli,
                                            s.codigo_producto,
                                            s.codigo_moneda,
                                            Ln_CodigoConcepto,
                                            s.cuen_numero_cuenta,
                                            null,  -- cedula
                                            Ln_CodigoTransaccion,
                                            'Capitaliza',
                                            Ln_TotalInteres,
                                            0,
                                            'Capitalizacion de Intereses',
                                            Ln_CodigoSucursal,   
                                            Ln_CodigoAgencia,
                                            NVL(userenv('terminal'),'SERVIDOR'),
                                            3,
                                            Ln_CodigoSucursal,
                                            null, --cuenta contable que mod. en transa
                                            Ln_NumeroTrx,
                                            Lv_CodigoError );
             --dbms_output.put_line('Ya vuelve de crear transaccion' || s.cuen_numero_cuenta);                           
             if Lv_CodigoError is not null then
                Pv_CodigoError := Lv_CodigoError;
                rollback;
                insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                commit;
                return;
             end if;
             UPDATE CAPTA_CUENTAS_SOCIOS set PROVISION = 0
             WHERE  current of c1;
             
             UPDATE CAPTA_PROVISION_CUENTAS SET provision_saldo_disp   = 0,
                                          provision_saldo_encaje = 0,
                                          provision_saldo_total  = 0
             WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
             AND    codigo_producto       = s.codigo_producto
             AND    codigo_act_financiera = s.codigo_act_financiera
             AND    codigo_moneda         = s.codigo_moneda
             AND    codigo_tipo_cli       = s.codigo_tipo_cli
             AND    codigo_empresa        = s.codigo_empresa;

             UPDATE CONF_PRODUCTOS_CAPITALIZADOS SET codigo_empresa = s.codigo_empresa
             WHERE  codigo_producto       = s.codigo_producto
             AND    codigo_act_financiera = s.codigo_act_financiera
             AND    codigo_moneda         = s.codigo_moneda
             AND    codigo_empresa        = s.codigo_empresa
             AND    codigo_tipo_cli       = s.codigo_tipo_cli;
             if sql%notfound then
                INSERT INTO CONF_PRODUCTOS_CAPITALIZADOS VALUES ( s.codigo_producto, s.codigo_act_financiera, s.codigo_moneda, s.codigo_empresa, s.codigo_tipo_cli );
             end if;
    
          elsif Lv_Periodicidad = 'M' and Ln_Meses = Ln_Valor then
             if trunc(Pd_FechaCalcula) = last_day(trunc(Pd_FechaCalcula)) 
             and s.codigo_producto<>2 then --capitaliza todos los prod. menos cert. mod. 21/09/2012
                 PK_GENERA_MOVIMIENTOS.P_TRANSACCION (s.codigo_empresa,
                                                s.codigo_act_financiera,
                                                s.codigo_tipo_cli,
                                                s.codigo_producto,
                                                s.codigo_moneda,
                                                Ln_CodigoConcepto,
                                                s.cuen_numero_cuenta,
                                                null,  -- cedula
                                                Ln_CodigoTransaccion,
                                                'Capitaliza',
                                                Ln_NuevoSaldoDisp + Ln_NuevoSaldoEncaje + Ln_NuevoSaldoTotal,
                                                0,
                                                'Capitalizacion de Intereses',
                                                Ln_CodigoSucursal,   
                                                Ln_CodigoAgencia,
                                                NVL(userenv('terminal'),'SERVIDOR'),
                                                3,
                                                Ln_CodigoSucursal,
                                                null, --cuenta contable que mod. en transa
                                                Ln_NumeroTrx,
                                                Lv_CodigoError );
                                 
                 if Lv_CodigoError is not null then
                    Pv_CodigoError := Lv_CodigoError;
                    rollback;
                    insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                    commit;
                    return;
                 end if;
                 
                 --28/12/2018 M.V. realiza la retencion si es persona juridica y si tiene fines de lucro
                 begin
                   /*
                   select tiene_finalidad_lucro, sing_tipopersona
                   into lv_tiene_finalidad_lucro, ln_tipo_persona
                   from socios 
                   where codigo_socio=s.codigo_socio;
                   */
                   
                   select case when finalidad_lucro='1' then 'S' else 'N' end, p.codigo_tipo_persona
                   into lv_tiene_finalidad_lucro, ln_tipo_persona
                   from vimacoop.pers_personas p
                   left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona     
                   where p.codigo_persona=s.codigo_socio;
                                   
                 exception when others then 
                   Pv_CodigoError:='Error al tratar de obtener si tiene finalidad de lucro el socio. ' || sqlerrm;
                   rollback;
                   insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                   commit;
                   return;
                 end;                                                                 
                 
                 if ln_tipo_persona=2 and lv_tiene_finalidad_lucro='S' and s.codigo_producto=1 then --solo si es persona juridica genera retencion 
                    --genera transaccion de debito
                    begin --obtiene transaccion de vencimiento de intereses
                        SELECT codigo_transaccion, codigo_concepto 
                        into ln_tran_ret_int, ln_concep_ret_int
                        FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                        where codigo_producto=s.codigo_producto
                        and id_transa=19; --19=Retencion int. 2% Ahorros
                                  
                    exception when others then
                        Pv_CodigoError:='-PK_PROCESOS_AUTOMATICOS.P_PROVISION_INTERES_CUENTAS- No existe configrado el tipo de transaccion para retencion Interes 2%.. ' || sqlerrm;
                        rollback;
                        insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                        commit;
                        return;
                    end; 
                    
                    --calcula el valor de la retencion
                    ln_total_interes:=Ln_NuevoSaldoDisp + Ln_NuevoSaldoEncaje + Ln_NuevoSaldoTotal;
                    ln_porcentaje_ret:=2;
                    ln_retencion:=round((ln_total_interes*round(ln_porcentaje_ret/100,2)),2);
                    if ln_retencion>0 then                               
                        PK_GENERA_MOVIMIENTOS.P_TRANSACCION(s.codigo_empresa,
                                                            s.codigo_act_financiera,
                                                            s.codigo_tipo_cli,
                                                            s.codigo_producto,
                                                            s.codigo_moneda,
                                                            ln_concep_ret_int,
                                                            s.cuen_numero_cuenta,
                                                            null, --numero cedula
                                                            ln_tran_ret_int,
                                                            'Ret.Int.',
                                                            ln_retencion,
                                                            0,
                                                            'Retencion Impuesto a la Renta',
                                                            Ln_CodigoSucursal,
                                                            1, --agencia
                                                            NVL(userenv('terminal'),'SERVIDOR'),
                                                            3,
                                                            Ln_CodigoSucursal,
                                                            null, --cuenta contable que mod. en transa
                                                            Ln_NumeroTrx,
                                                            Lv_CodigoError);  
                        if Lv_CodigoError is not null then
                           Pv_CodigoError := 'Err. Generar N/D Ret. ' || Lv_CodigoError;
                           rollback;
                           insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                           commit;
                           return;
                        end if;

                        --INSERTA DATOS DEL PAGO DE INTERES.
                        BEGIN
                           SELECT NVL(MAX(NRO_PAGO),0)+1
                           INTO ln_nro_pago
                           FROM CAPTA_REGISTRA_PAGO_INTERES                    
                           WHERE CODIGO_SOCIO=S.CODIGO_SOCIO;

                           INSERT INTO CAPTA_REGISTRA_PAGO_INTERES VALUES(ln_nro_pago,
                                                                         s.codigo_empresa,
                                                                         Ln_NumeroTrx, --codigo_movimiento
                                                                         sysdate, --fecha pago
                                                                         ln_total_interes,
                                                                         ln_retencion, --valor retencion
                                                                         round(ln_total_interes-ln_retencion,2), --interes neto
                                                                         NULL,
                                                                         NULL,
                                                                         3, --codigo usuario
                                                                         sysdate,
                                                                         'P', --P=PENDIENTE GENERAR RET, G=GENERADO RETENCION
                                                                         S.CODIGO_SOCIO,
                                                                         ln_porcentaje_ret  --porcentaje retencion.
                                                                         );
                       EXCEPTION
                       WHEN OTHERS THEN
                           Pv_CodigoError := 'Err. al tratar de guardar el pago de interes..' || sqlerrm;
                           rollback;
                           insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                           commit;
                           return;
                       END;                          
                    end if;--retencion>0 
                 end if; --solo si es persona juridica genera retencion 
                 
                 --fin realiza retencion.
                 
                 UPDATE CAPTA_CUENTAS_SOCIOS set PROVISION = 0
                 WHERE  current of c1;

                 UPDATE CAPTA_PROVISION_CUENTAS SET provision_saldo_disp   = 0,
                                              provision_saldo_encaje = 0,
                                              provision_saldo_total  = 0
                 WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
                 AND    codigo_producto       = s.codigo_producto
                 AND    codigo_act_financiera = s.codigo_act_financiera
                 AND    codigo_moneda         = s.codigo_moneda
                 AND    codigo_tipo_cli       = s.codigo_tipo_cli
                 AND    codigo_empresa        = s.codigo_empresa;

                 UPDATE CONF_PRODUCTOS_CAPITALIZADOS SET codigo_empresa = s.codigo_empresa
                 WHERE  codigo_producto       = s.codigo_producto
                 AND    codigo_act_financiera = s.codigo_act_financiera
                 AND    codigo_moneda         = s.codigo_moneda
                 AND    codigo_empresa        = s.codigo_empresa
                 AND    codigo_tipo_cli       = s.codigo_tipo_cli;
                 if sql%notfound then
                    INSERT INTO CONF_PRODUCTOS_CAPITALIZADOS VALUES ( s.codigo_producto, s.codigo_act_financiera, s.codigo_moneda, s.codigo_empresa, s.codigo_tipo_cli );
                 end if;
        
             end if;

          elsif Lv_Periodicidad = 'A' and Ln_Anos = Ln_Valor then
             if trunc(Pd_FechaCalcula) = to_date('31-12-'||to_char(Pd_FechaCalcula,'yyyy'),'dd-mm-yyyy')
             and s.codigo_producto<>2 then --capitaliza todos los prod. menos cert. mod. 21/09/2012

                 PK_GENERA_MOVIMIENTOS.P_TRANSACCION (s.codigo_empresa,
                                                s.codigo_act_financiera,
                                                s.codigo_tipo_cli,
                                                s.codigo_producto,
                                                s.codigo_moneda,
                                                Ln_CodigoConcepto,
                                                s.cuen_numero_cuenta,
                                                null,  -- cedula
                                                Ln_CodigoTransaccion,
                                                'Capitaliza',
                                                Ln_NuevoSaldoDisp + Ln_NuevoSaldoEncaje + Ln_NuevoSaldoTotal,
                                                0,
                                                'Capitalizacion de Intereses',
                                                Ln_CodigoSucursal,   
                                                Ln_CodigoAgencia,
                                                NVL(userenv('terminal'),'SERVIDOR'),
                                                3,
                                                Ln_CodigoSucursal,
                                                null, --cuenta contable que mod. en transa
                                                Ln_NumeroTrx,
                                                Lv_CodigoError );
                                 
                 if Lv_CodigoError is not null then
                    Pv_CodigoError := Lv_CodigoError;
                    rollback;
                    insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                    commit;
                    return;
                 end if;
                 UPDATE CAPTA_CUENTAS_SOCIOS set PROVISION = 0
                 WHERE  current of c1;
                 
                 UPDATE CAPTA_PROVISION_CUENTAS SET provision_saldo_disp   = 0,
                                              provision_saldo_encaje = 0,
                                              provision_saldo_total  = 0
                 WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
                 AND    codigo_producto       = s.codigo_producto
                 AND    codigo_act_financiera = s.codigo_act_financiera
                 AND    codigo_moneda         = s.codigo_moneda
                 AND    codigo_tipo_cli       = s.codigo_tipo_cli
                 AND    codigo_empresa        = s.codigo_empresa;

                 UPDATE CONF_PRODUCTOS_CAPITALIZADOS SET codigo_empresa = s.codigo_empresa
                 WHERE  codigo_producto       = s.codigo_producto
                 AND    codigo_act_financiera = s.codigo_act_financiera
                 AND    codigo_moneda         = s.codigo_moneda
                 AND    codigo_empresa        = s.codigo_empresa
                 AND    codigo_tipo_cli       = s.codigo_tipo_cli;
                 if sql%notfound then
                    INSERT INTO CONF_PRODUCTOS_CAPITALIZADOS VALUES ( s.codigo_producto, s.codigo_act_financiera, s.codigo_moneda, s.codigo_empresa, s.codigo_tipo_cli );
                 end if;
    
             end if;
          end if;
        exception when no_data_found then
          insert into PROCESOS_DIARIOS_EXITO values ('P_PROVISION_INTERES_CUENTAS',' no tiene capitalizacion ...' || ' Tipo Cliente: ' || S.CODIGO_TIPO_CLI || ' Producto ' || S.CODIGO_PRODUCTO, Pd_FechaCalcula );
          -- dbms_output.put_line(' no tiene capitalizacion ...' || ' Tipo Cliente: ' || S.CODIGO_TIPO_CLI || ' Producto ' || S.CODIGO_PRODUCTO );
        end;  --  Fin de Capitalizacion

        -- Costos de Administracion
        
        for ad in ( SELECT * 
                    FROM   CONF_COSTO_ADMINISTRAT_CAPTA
                    WHERE  codigo_producto       = s.codigo_producto
                    AND    codigo_act_financiera = s.codigo_act_financiera
                    AND    codigo_tipo_cli       = s.codigo_tipo_cli
                    AND    codigo_moneda         = s.codigo_moneda
                    AND    codigo_capta_vista    = 4
                    AND    codigo_empresa        = s.codigo_empresa ) loop
           
           Ln_ValorCalcula := 0;
           Lv_Cumple := 'S';
           for co in ( SELECT * 
                       FROM   CONF_DETALLE_CONDICIONES_TN
                       WHERE  codigo_condicion = ad.codigo_condicion
                       AND    codigo_empresa   = ad.codigo_empresa ) loop
               if co.promedio = 'S' then      
                  Lv_Cadena := 'SELECT sum('||co.campo_calcula||') FROM '||co.nombre_tabla||' '||
                               'WHERE  cuen_numero_cuenta = '||s.cuen_numero_cuenta||' '||
                               'AND    codigo_act_financiera = '||s.codigo_act_financiera||' '||
                               'AND    codigo_tipo_cli = '||s.codigo_tipo_cli||' '||
                               'AND    codigo_moneda = '||s.codigo_moneda||' ' ||
                               'AND    codigo_producto = '||s.codigo_producto||' '||
                               'AND    codigo_empresa     = '||s.codigo_empresa||' '||
                               'AND    fecha >= trunc(Pd_FechaCalcula)-'||co.dias_promedio;
               else
                  Lv_Cadena := 'SELECT '||co.campo_calcula||' FROM '||co.nombre_tabla||' '||
                               'WHERE  cuen_numero_cuenta = '||s.cuen_numero_cuenta||' '||
                               'AND    codigo_act_financiera = '||s.codigo_act_financiera||' '||
                               'AND    codigo_tipo_cli = '||s.codigo_tipo_cli||' '||
                               'AND    codigo_moneda = '||s.codigo_moneda||' ' ||
                               'AND    codigo_producto = '||s.codigo_producto||' '||
                               'AND    codigo_empresa     = '||s.codigo_empresa;
               end if;                
               --dbms_output.put_line(lv_cadena);
               
               execute immediate Lv_Cadena into Ln_ValorCalcula;             
               
               if co.promedio = 'S' then
                  Ln_ValorCalcula := Ln_ValorCalcula / co.dias_promedio;
               end if;
               if co.signo = '>' then
                  if Ln_ValorCalcula <= co.valor then
                     Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               elsif co.signo = '<' then
                   if Ln_ValorCalcula >= co.valor then
                      Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               elsif co.signo = '<=' then
                   if Ln_ValorCalcula > co.valor then
                      Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               elsif co.signo = '>=' then
                   if Ln_ValorCalcula < co.valor then
                      Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               elsif co.signo = '=' then
                   if Ln_ValorCalcula <> co.valor then
                      Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               end if;
           end loop;
           -- 
           if Lv_Cumple = 'S' then
               if ad.valor_porcent = 'V' then
                  Ln_ValorCalcula := ad.valor;
              else
                  Ln_ValorCalcula := Ln_ValorCalcula * ( ad.valor / 100 );
              end if;
            else
               Ln_ValorCalcula := 0;
           end if;
           if Ln_ValorCalcula <> 0 then
               if ad.periodicidad = 'D' then
                  PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( s.codigo_empresa,
                                                 s.codigo_act_financiera,
                                                 s.codigo_tipo_cli,
                                                 s.codigo_producto,
                                                 s.codigo_moneda,
                                                 ad.codigo_concepto,
                                                 s.cuen_numero_cuenta,
                                                 null,  -- cedula
                                                 ad.codigo_transaccion,
                                                 'Costos',
                                                 Ln_ValorCalcula,
                                                 0,
                                                 'Costos Administrativos',
                                                 Ln_CodigoSucursal,   
                                                 Ln_CodigoAgencia,
                                                 NVL(userenv('terminal'),'SERVIDOR'),
                                                 3,
                                                 Ln_CodigoSucursal,
                                                 null, --cuenta contable que mod. en transa
                                                 Ln_NumeroTrx,
                                                 Lv_CodigoError );
                 if Lv_CodigoError is not null then
                     Pv_CodigoError := Lv_CodigoError;
                    rollback;
                    insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                    commit;
                     return;
                 end if;
               elsif ad.periodicidad = 'M'  then
                   if trunc(Pd_FechaCalcula) = last_day(trunc(Pd_FechaCalcula)) then
                      PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( s.codigo_empresa,
                                                     s.codigo_act_financiera,
                                                     s.codigo_tipo_cli,
                                                     s.codigo_producto,
                                                     s.codigo_moneda,
                                                     ad.codigo_concepto,
                                                     s.cuen_numero_cuenta,
                                                     null,  -- cedula
                                                     ad.codigo_transaccion,
                                                     'Costos',
                                                     Ln_ValorCalcula,
                                                     0,
                                                     'Costos Administrativos',
                                                     Ln_CodigoSucursal,   
                                                     Ln_CodigoAgencia,
                                                     NVL(userenv('terminal'),'SERVIDOR'),
                                                     3,
                                                     Ln_CodigoSucursal,
                                                     null, --cuenta contable que mod. en transa
                                                     Ln_NumeroTrx,
                                                     Lv_CodigoError );
                     if Lv_CodigoError is not null then
                         Pv_CodigoError := Lv_CodigoError;
                        rollback;
                        insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                        commit;
                         return;
                     end if;
                   end if;
               elsif ad.periodicidad = 'A'  then
                 if trunc(Pd_FechaCalcula) = to_date('31-12-'||to_char(Pd_FechaCalcula,'yyyy'),'dd-mm-yyyy') then           
                      PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( s.codigo_empresa,
                                                     s.codigo_act_financiera,
                                                     s.codigo_tipo_cli,
                                                     s.codigo_producto,
                                                     s.codigo_moneda,
                                                     ad.codigo_concepto,
                                                     s.cuen_numero_cuenta,
                                                     null,  -- cedula
                                                     ad.codigo_transaccion,
                                                     'Costos',
                                                     Ln_ValorCalcula,
                                                     0,
                                                     'Costos Administrativos',
                                                     Ln_CodigoSucursal,   
                                                     Ln_CodigoAgencia,
                                                     NVL(userenv('terminal'),'SERVIDOR'),
                                                     3,
                                                     Ln_CodigoSucursal,
                                                     null, --cuenta contable que mod. en transa
                                                     Ln_NumeroTrx,
                                                     Lv_CodigoError );
                     if Lv_CodigoError is not null then
                         Pv_CodigoError := Lv_CodigoError;
                        rollback;
                        insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                        commit;
                         return;
                     end if;
                 end if;
               end if;
           end if;
          end loop; 
  --   dbms_output.put_line('SIGUIENTE SOCIO');   
     end loop;  
     UPDATE CONF_PRODUCTOS_TIPO_CLIENTE set fecha_ult_capitalizacion = trunc(Pd_FechaCalcula)
     WHERE  ( codigo_producto, codigo_act_financiera, codigo_moneda, codigo_empresa, codigo_tipo_cli ) 
         in ( SELECT codigo_producto, codigo_act_financiera, codigo_moneda, codigo_empresa, codigo_tipo_cli
              FROM   CONF_PRODUCTOS_CAPITALIZADOS );
     --dbms_output.put_line('Termino el Proceso Satisfactoriamente');
     insert into PROCESOS_DIARIOS_EXITO values ('P_PROVISION_INTERES_CUENTAS','Termino el Proceso Satisfactoriamente', Pd_FechaCalcula );
     Pv_CodigoError:=NULL; 
 /*
  set serveroutput on 
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.p_provision_interes_cuentas ( 1, sysdate, e );
    dbms_output.put_line(e);
  end;*/

  END P_PROVISION_INTERES_CUENTAS_ANT;


  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CALCULA_INTERES_CREDITOS ( Pn_CodigoEmpresa in     Number,
                                         Pd_FechaSistema  in     Date,
                                         Pv_Codigoerror   out Varchar2 )
  IS
    Ln_TasaInteres     Number;
    Ln_TasaMora        Number;
    Ln_BaseCalculo     Number;
    Ln_Interes         Number;
    Ln_Mora            Number;
    Ln_MoraTotal       Number;
    Ln_Dias            Number;
    Ln_DiasMora        Number;
    Ln_DiasMoraTotal   Number;
    Ln_Valor           Number;
    Ln_CodigoMora      Number;
    Ln_CapitalOriginal Number;
    Ln_NumeroAnterior  Number := -1;
    Lv_YaCobro         Varchar2(1);
    Lv_YaCobro1        Varchar2(1);
    Ln_DiasGestion     Number;
    Ln_MoraNormal      Number;
    Ln_PrimeraCuotaPen Number := 0;
    Ld_Fecha_Mora      Date;
    Ld_FechaUltPago    Date;
    Ln_NumeroCredito   Number;
    Ln_num_dias         Number;
    Lv_TipoParamMora    VARCHAR2(1);
    ln_total_dias_mora  number; --creado 28/10/2013
    ln_existe           number:=0;
  BEGIN
    /* Este procedimiento puede correr con fecha posterior a la de hoy */
     
    Pv_CodigoError := NULL;
    if trunc(Pd_FechaSistema) < trunc(sysdate) then
       Pv_CodigoError := 'Atencion. Fecha no puede ser menor a la del sistema ...';
       return;
    end if;
    for c in ( SELECT a.ordencal, a.numero_credito, a.fecinical, fecfincal, a.saldocal, a.capitalcal, a.interescal,a.diasintcal,b.tasa_interes, b.fecha_credito, b.codigo_act_financiera, 
                      b.codigo_tipo_cli, b.codigo_moneda, b.codigo_producto, b.codigo_socio, b.codigo_sucursal, b.codigo_agencia,
                      b.mora, b.interes_fijo, a.codigo_empresa, b.judicial, b.fecha_gestion_cobro, a.fechamoracal, a.fechaintcal,a.estado,
                      a.diasmoracal,b.codigo_grupo, b.mismodia, --creado campo el 28/10/2013
                      (CASE WHEN (SELECT COUNT(*) FROM CRED_TABLA_REPROGRAMA R
                      WHERE R.NUMERO_CREDITO = A.NUMERO_CREDITO
                      ) > 0 THEN
                      'SI' ELSE 'NO'
                      END )DIFERIDO,--MODF 26/08/2020
                      (SELECT MAX(R.DIASMORACAL) FROM CRED_AUD_TABLA_REPROGRAMA R
                       WHERE R.NUMERO_CREDITO = A.NUMERO_CREDITO
                       AND R.ORDENCAL = A.ORDENCAL)DIASMORADIF --MODF 26/08/2020
                         
               FROM   CRED_TABLA_AMORTIZA_VARIABLE a, CRED_CREDITOS b
               WHERE  a.numero_credito = b.numero_credito
               AND    a.codigo_empresa = b.codigo_empresa
               AND    b.estado_cred    = 'L'
               AND    a.estadocal      = 'P'
               AND    a.codigo_empresa = Pn_CodigoEmpresa
               --and    b.codigo_producto=5 
              --and codigo_socio=10
              --and    a.numero_credito = 119746 -- quitar esta condicion
               ORDER BY a.numero_credito, a.ordencal ) loop
        Ln_NumeroCredito := c.numero_credito;
              --   dbms_output.put_line('saco la tabla de amortizacion');      
        if Ln_NumeroAnterior <> c.numero_credito then
           Lv_YaCobro         := 'N';
           Lv_YaCobro1        := 'N';
           Ln_TasaInteres     := 0;
           Ln_TasaMora        := 0;
           Ln_BaseCalculo     := 0;
           Ln_Interes         := 0;
           Ln_Mora            := 0;
           Ln_MoraTotal       := 0;
           Ln_Dias            := 0;
           Ln_DiasMora        := 0;
           Ln_DiasMoraTotal   := 0;
           Ln_Valor           := 0;
           Ln_CodigoMora      := 0;
           Ln_CapitalOriginal := 0;
           Ln_DiasGestion     := 0;
           Ln_MoraNormal      := 0;
           Ln_PrimeraCuotaPen := 0;
        end if;
        Ln_PrimeraCuotaPen := Ln_PrimeraCuotaPen + 1;

        --mod. 4/09/2017
        begin 
          select base_calculo 
          into Ln_BaseCalculo
          from  cred_base_calculo
          where numero_credito=c.numero_credito;
        exception when others then
          Ln_BaseCalculo:=360;
        end;  
        --

        --ojo...
        --fecha_vigencia_desde y fecha_vigencia_hasta se utiliza en la solicitud de credito
        --fecha_aplica_inicial y fecha_aplica_final se utiliza para sacar la tasa de interes para el calculo de los intereses.

        if c.interes_fijo = 'S' then
           Ln_TasaInteres := c.tasa_interes;
        else
      --     dbms_output.put_line('saca la tasa de interes' || c.codigo_producto);     
           begin 
             SELECT tasa --, base_calculo1
             INTO   Ln_TasaInteres--, Ln_BaseCalculo
             FROM   ( SELECT tasa, base_calculo1
                      FROM   conf_interes_colocaciones
                      WHERE  codigo_act_financiera        =  c.codigo_act_financiera
                      AND    codigo_moneda                =  c.codigo_moneda
                      AND    codigo_producto              =  c.codigo_producto
                      AND    codigo_colocacion            =  1 -- tasa interes
                      AND    codigo_empresa               =  c.codigo_empresa 
                      AND    trunc(fecha_aplica_inicial)  <= trunc(sysdate)
                      AND    trunc(fecha_aplica_final)  >= trunc(sysdate)                
                      ORDER BY fecha_aplica_final desc )
             WHERE rownum = 1;          
           EXCEPTION WHEN NO_DATA_FOUND THEN
             Pv_Codigoerror:= SQLERRM || ' NO EXISTE LA TASA DE INTERES DEL PRODUCTO '||c.Codigo_Producto;
           end;           
        end if;
        Ln_Dias    := 0;
        Ln_Interes := 0;
        --dbms_output.put_line('calcula la tasa de interes del cred. ' || c.numero_credito || 'Primera cuota Pend.');      
        if ( trunc(Pd_FechaSistema) between trunc(c.fecinical) and trunc(c.fecfincal) ) or
           ( Ln_PrimeraCuotaPen = 1 and trunc(Pd_FechaSistema) < trunc(c.fecinical) ) then   -- calcula interes normal
                       -- Aqui calcula interes normal
                       -- dbms_output.put_line('cuota nro '||c.ordencal);
                       if not ( trunc(Pd_FechaSistema) between trunc(c.fecinical) and trunc(c.fecfincal) ) and ( trunc(Pd_FechaSistema) - trunc(nvl(trunc(c.fechaintcal),trunc(c.fecinical))) <= 0 ) then
                          begin
                            SELECT fecha
                            INTO   Ld_FechaUltPago
                            FROM   ( SELECT fecha   
                                     FROM   CRED_CABECERA_PAGOS_CREDITO
                                     WHERE  numero_credito = c.numero_credito
                                     AND    codigo_empresa = c.codigo_empresa
                                     ORDER BY fecha desc )
                            WHERE   rownum = 1;
                          exception when no_data_found then
                            Ld_FechaUltPago := c.fecha_credito;
                          end;
                           --dbms_output.put_line('F Ut Pago '||Ld_FechaUltPago);
                          Ln_Dias := trunc(Pd_FechaSistema) - trunc(Ld_FechaUltPago);
                       else
                          Ln_Dias := trunc(Pd_FechaSistema) - trunc(nvl(trunc(c.fechaintcal),trunc(c.fecinical)));
                       end if;
                        --dbms_output.put_line('Interes Normal dias '||Ln_Dias);
                       Ln_Interes := c.saldocal * (( Ln_TasaInteres / 100 ) / Ln_BaseCalculo * Ln_Dias ); 
                       --dbms_output.put_line('Interes '||Ln_Interes||' Base '|| Ln_Basecalculo||' Tasa '||Ln_TasaInteres||' saldo cap '||c.saldocal);
                       if Ln_Interes>0 then
                           UPDATE CRED_TABLA_AMORTIZA_VARIABLE SET interescal  = nvl(interescal,0) + Ln_Interes,
                                                            diasintcal  = nvl(diasintcal,0) + Ln_Dias,
                                                            FechaIntCal = trunc(Pd_FechaSistema)
                           WHERE  numero_credito = c.numero_credito
                           AND    ordencal       = c.ordencal
                           AND    estadocal      ='P'
                           AND    codigo_empresa = c.codigo_empresa;
                           
                           ----graba detalle de calculo de interes por credito y cuota
                           INSERT INTO CRED_INTERES_CREDITOS VALUES ( c.codigo_empresa,
                                                                      c.numero_credito,
                                                                      Ln_Interes,
                                                                      Pd_FechaSistema,
                                                                      1,
                                                                      1,
                                                                      c.ordencal,
                                                                      c.saldocal,
                                                                      Ln_TasaInteres,
                                                                      Ln_Dias,
                                                                      c.capitalcal,
                                                                      c.interescal,
                                                                      c.diasintcal,
                                                                      Ln_BaseCalculo,
                                                                      c.estado,
                                                                      c.fecfincal);
                       end if;

        ELSIF  trunc(Pd_FechaSistema) > trunc(c.fecfincal) then                      
               -- desde aqui la mora
                       --- Si hoy es mayor a la fecha de calculo de interes  va a calcular la Mora
                       Ln_Mora          := 0;
                       Ln_MoraTotal     := 0;
                       Ln_DiasMora      := 0;
                       Ln_DiasMoraTotal := 0;
                       -- Aqui selecciono los tipos de mora existentes (Mora Normal y Gestion de Cobro)
                       begin
                           select count(*)
                           into ln_existe
                           FROM   CONF_TIPOS_MORA_COLOCACIONES
                           WHERE  codigo_act_financiera = c.codigo_act_financiera
                           AND    codigo_moneda         = c.codigo_moneda
                           AND    codigo_producto       = c.codigo_producto
                           AND    codigo_empresa        = c.codigo_empresa
                           AND    codigo_colocacion     = 2 -- mora
                           AND    calcula_siempre       = 'S';
                           
                           if ln_existe<=0 then 
                              Pv_Codigoerror:='No existe configurado los parametros de mora del producto: ' || c.codigo_producto;
                              return;
                           end if;
                       exception when others then 
                           Pv_Codigoerror:='Error al tratar de obtener los parametros de mora del producto: ' || c.codigo_producto;
                           return;
                       end;                                              
                           for m in ( SELECT * 
                                      FROM   CONF_TIPOS_MORA_COLOCACIONES
                                      WHERE  codigo_act_financiera = c.codigo_act_financiera
                                      AND    codigo_moneda         = c.codigo_moneda
                                      AND    codigo_producto       = c.codigo_producto
                                      AND    codigo_empresa        = c.codigo_empresa
                                      AND    codigo_colocacion     = 2 -- mora
                                      AND    calcula_siempre       = 'S' 
                                      order by codigo_tipo_mora
                           ) loop
                                  --dbms_output.put_line('Tipo Mora '||m.codigo_tipo_mora);   
                                   -- Aqui selecciono el tipo de Mora que puede ser  (Mora Normal o Gestion de Cobro)
                                   -- Si tipo es "V" multiplica la tasa de interes por el valor para 
                                   -- obtener el porcentaje de la mora.
                                   -- Si el tipo es "P" toma la tasa del parametro de configuracion.
                                      BEGIN   
                                        SELECT tasa, base_calculo1, codigo_mora,tipo
                                        INTO   Ln_TasaMora, Ln_BaseCalculo, Ln_CodigoMora,Lv_TipoParamMora
                                        FROM   conf_mora_colocaciones
                                        WHERE  codigo_act_financiera   = c.codigo_act_financiera
                                        AND    codigo_moneda           = c.codigo_moneda
                                        AND    codigo_producto         = c.codigo_producto
                                        AND    codigo_empresa          = c.codigo_empresa
                                        AND    codigo_colocacion       = m.codigo_colocacion
                                        AND    codigo_tipo_mora        = m.codigo_tipo_mora
                                        AND    trunc(Pd_FechaSistema) >= fecha_vigencia_desde
                                        AND    trunc(Pd_FechaSistema) <= fecha_vigencia_hasta;
                                      EXCEPTION WHEN NO_DATA_FOUND THEN
                                        Pv_Codigoerror:=SQLERRM || 'NO EXISTE LA TASA DE INTERES DE MORA DEL PRODUCTO '||c.Codigo_Producto;
                                      end;                                      
                                      if Lv_TipoParamMora = 'V'  then
                                          Ln_TasaMora:=c.tasa_interes*Ln_TasaMora;
                                      END IF;                                        
                                  --dbms_output.put_line('****Tasa '||Ln_TasaMora);                       
                                  --Ln_DiasMora      := trunc(Pd_FechaSistema) - trunc(c.fecfincal);
                                  -- Aqui selecciono la cuota de capital original del credito.
                                      BEGIN
                                        SELECT capital
                                        INTO   Ln_CapitalOriginal
                                        FROM   CRED_TABLA_AMORTIZA_CONTRATADA
                                        WHERE  numero_credito = c.numero_credito
                                        AND    orden=c.ordencal
                                        AND    codigo_empresa = c.codigo_empresa;
                                     EXCEPTION WHEN NO_DATA_FOUND THEN
                                       Pv_Codigoerror:=SQLERRM || 'NO EXISTE EL CAPITAL DEL CREDITO '||c.numero_credito;
                                     end;
                                                                                              
                          -- Primera Mora 1  Mora Normal
                          if m.codigo_tipo_mora = 1 then
                              if c.judicial = 'S' and 1=2 then --pondo para que no entre a esta modalidad de calculo 28/10/2013
                                 if Lv_YaCobro = 'N' then
                                    if c.fechamoracal is null then
                                      Ld_Fecha_Mora:=c.fecfincal;
                                    else
                                      Ld_Fecha_Mora:=c.fechamoracal;
                                    end if;

                                    --modificado el 28 de octubre del 2013 segun resolucion Nro. 047-2013 del Banco Central del Ecuador                                     
                                    ln_total_dias_mora:=nvl(c.diasmoracal,0)+(trunc(Pd_FechaSistema) - trunc(Ld_Fecha_Mora));
                                    
                                    begin
                                      select c.tasa_interes+(c.tasa_interes * (recargo_mora/100)) 
                                      into Ln_TasaMora
                                      from CRED_PARAM_MORA
                                      where codigo_grupo=c.codigo_grupo
                                      and ln_total_dias_mora 
                                      between dias_mora_ini and dias_mora_fin;
                                    exception when others then
                                      Pv_CodigoError := 'No existe configurado el porcentaje de mora para el rango de dias: ' || ln_total_dias_mora || 'segmento: ' || c.codigo_grupo || 'Num. Cred: ' || c.numero_credito || ' err: '|| sqlerrm;
                                      return;
                                    end;                                    
                                    Ln_Mora    := c.saldocal * (( nvl(Ln_TasaMora,0) / 100 ) / 360);
                                    -- fin modicacion 28/10/2013
                                    
                                    INSERT INTO CRED_CALCULO_GESTION_COBRO VALUES ( c.codigo_empresa,
                                                                               c.numero_credito,
                                                                               Ln_Mora,
                                                                               Pd_FechaSistema,
                                                                               m.codigo_tipo_mora,
                                                                               Ln_CodigoMora,
                                                                               c.ordencal,
                                                                               ln_total_dias_mora,
                                                                               Ln_TasaMora,
                                                                               c.codigo_grupo); 
                                    UPDATE CRED_TABLA_AMORTIZA_VARIABLE SET moracal = nvl(moracal,0) + Ln_Mora,
                                                                               diasmoracal  = nvl(diasmoracal,0) + ( trunc(Pd_FechaSistema) - trunc(Ld_Fecha_Mora) ),
                                                                               FechamoraCal = trunc(Pd_FechaSistema)
                                    WHERE  numero_credito = c.numero_credito
                                    AND    ordencal       = c.ordencal
                                    AND    codigo_empresa = c.codigo_empresa;                               
                                     
                                    -- ACTUALIZO TODOS LOS REGISTROS CON LA ULTIMA FECHA DE CALCULO DE LA MORA
                                    UPDATE CRED_TABLA_AMORTIZA_VARIABLE SET fechamoracal=trunc(Pd_FechaSistema),
                                    DIASMORACAL=TRUNC(Pd_FechaSistema)-TRUNC(FECFINCAL)
                                    WHERE trunc(fecfincal)<trunc(Pd_FechaSistema)
                                    and estadocal='P'
                                    and numero_credito=c.numero_credito
                                    AND    codigo_empresa = c.codigo_empresa;

                                    Lv_YaCobro := 'S';
                                 end if;
                              else
                                    if c.fechamoracal is null then
                                      --Ld_Fecha_Mora:=c.fecfincal+1;
                                      Ld_Fecha_Mora:=c.fecfincal;
                                    else
                                      Ld_Fecha_Mora:=c.fechamoracal;
                                    end if;

                                    --modificado el 28 de octubre del 2013 segun resolucion Nro. 047-2013 del Banco Central del Ecuador                                     
                                     --Mod 26082020
                                    if (C.DIFERIDO = 'SI' AND NVL(C.DIASMORADIF,0) >=0 )THEN
                                      ln_total_dias_mora:=nvl(c.diasmoradif,0)+(trunc(Pd_FechaSistema) - trunc(Ld_Fecha_Mora));
                                    else 
                                      ln_total_dias_mora:=nvl(c.diasmoracal,0)+(trunc(Pd_FechaSistema) - trunc(Ld_Fecha_Mora));
                                    end if;
                                    ----     
                                    begin
                                      select c.tasa_interes+(c.tasa_interes * (recargo_mora/100)) 
                                      into Ln_TasaMora
                                      from CRED_PARAM_MORA
                                      where codigo_grupo=c.codigo_grupo
                                      and ln_total_dias_mora 
                                      between dias_mora_ini and dias_mora_fin;
                                    exception when others then
                                      Pv_CodigoError := 'No existe configurado el porcentaje de mora para el rango de dias: ' || ln_total_dias_mora || 'segmento: ' || c.codigo_grupo || 'Num. Cred: ' || c.numero_credito || ' err: '|| sqlerrm;
                                      return;
                                    end;
                                    
                                    Ln_Mora := c.capitalcal * (( Ln_TasaMora / 100 ) / 360 * ( trunc(Pd_FechaSistema) - trunc(Ld_Fecha_Mora)));
                                       
                                    INSERT INTO CRED_CALCULO_GESTION_COBRO VALUES ( c.codigo_empresa,
                                                                               c.numero_credito,
                                                                               Ln_Mora,
                                                                               Pd_FechaSistema,
                                                                               m.codigo_tipo_mora,
                                                                               Ln_CodigoMora,
                                                                               c.ordencal,
                                                                               ln_total_dias_mora,
                                                                               Ln_TasaMora,
                                                                               c.codigo_grupo); 
                                    UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                                    SET moracal = nvl(moracal,0) + Ln_Mora,
                                        diasmoracal  = nvl(diasmoracal,0) + ( trunc(Pd_FechaSistema) - trunc(Ld_Fecha_Mora) ),
                                        FechamoraCal = trunc(Pd_FechaSistema)
                                    WHERE  numero_credito = c.numero_credito
                                    AND    ordencal       = c.ordencal
                                    AND    codigo_empresa = c.codigo_empresa;
                                    
                                    ---AGREG. 26082020
                                    UPDATE CRED_AUD_TABLA_REPROGRAMA 
                                    SET  diasmoracal =  nvl(diasmoracal,0) + ( trunc(Pd_FechaSistema) - trunc(Ld_Fecha_Mora) )--
                                    WHERE  numero_credito = c.numero_credito
                                    AND    ordencal       = c.ordencal;
                                    ------------------
                                    
                              end if;
                          end if;
                          -- Fin Mora 1  Mora Normal                        

                          -- Segunda mora 2 Mora Gestion Cobro
                          -- agregado 1 = 2 --agregado el 06/03/217 por javier
                          if m.codigo_tipo_mora = 2 and 1 = 2 then
                            
                             if c.fecfincal < to_date('01012005','ddmmyyyy') then
                                Ln_DiasMora := trunc(Pd_FechaSistema) - to_date('01012005','ddmmyyyy');    
                             else
                                Ln_DiasMora := trunc(Pd_FechaSistema) - trunc(c.fecfincal);
                             end if;                                 
                             if Ln_DiasMora > 60 then -- si la mora es mas de 60 dias ya no cobra gestion por mora.
                                Lv_YaCobro1 := 'S';
                                Ln_Mora:=0;
                             end if; -- Ln_DiasMora>60
                             if Ln_DiasMora > m.dias_gracia_mora and Ln_DiasMora <= 60 and Lv_YaCobro1 = 'N' and ( c.capitalcal > ( Ln_CapitalOriginal * 0.15 ) ) then
                                if c.fechamoracal is null then
                                  Ld_Fecha_Mora:=c.fecfincal;
                                else
                                  Ld_Fecha_Mora:=c.fechamoracal;
                                end if;
                                -- verifica si el numero de dias de gracia es igual a numero de dias de mora
                                -- para cobrar por los dias de gracia tambien la gestion de cobro.
                                if (Ln_DiasMora-1) = m.dias_gracia_mora then
                                    Ln_num_dias:=Ln_DiasMora;
                                else
                                    Ln_num_dias:=1;
                                end if;
                               
                                Ln_Mora := c.saldocal * ( Ln_TasaMora / 100 ) / 360 * (Ln_num_dias);
                                --Ln_Mora := c.saldocal * ( Ln_TasaMora / 100 ) / 360 * ( trunc(Pd_FechaSistema) - trunc(Ld_Fecha_Mora) );
                                INSERT INTO CRED_CALCULO_GESTION_COBRO VALUES ( c.codigo_empresa,
                                                                           c.numero_credito,
                                                                           Ln_Mora,
                                                                           Pd_FechaSistema,
                                                                           m.codigo_tipo_mora,
                                                                           Ln_CodigoMora,
                                                                           c.ordencal,
                                                                           nvl(ln_total_dias_mora,0),
                                                                           nvl(Ln_TasaMora,0),
                                                                           c.codigo_grupo); 
                                 
                                UPDATE CRED_CREDITOS SET gestion_cobro       = nvl(gestion_cobro,0) + Ln_Mora,
                                                              fecha_gestion_cobro = trunc(Pd_FechaSistema)
                                WHERE  numero_credito = c.numero_credito
                                AND    codigo_empresa = c.codigo_empresa; 
                                Lv_YaCobro1 := 'S';
                             end if;
                          end if; 
                       end loop;

        end if;
        Ln_NumeroAnterior := c.numero_credito;
    end loop;
    insert into PROCESOS_DIARIOS_EXITO values ('P_PROVISION_CREDITOS','Concluyo provision de interes de Creditos Satisfactoriamente...',sysdate);
    Pv_Codigoerror:=NULL;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError := 'Error en el credito nro ' || Ln_NumeroCredito  || ' ' || sqlerrm;               
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_INTERES_CREDITOS','Provisiona interes de Creditos',Pv_CodigoError,Pd_FechaSistema);
    commit;
  /*
  set serveroutput on 
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.p_calcula_interes_creditos ( 1, sysdate, e );
    dbms_output.put_line(e);
  end;
  */
  END P_CALCULA_INTERES_CREDITOS;
---AQUI NUEVO

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CALCULA_SEGURO_DESGRAVAMEN (Pn_CodigoEmpresa in     Number,
                                          Pd_FechaSistema  in     Date,
                                          Pv_Codigoerror   out Varchar2 )
  IS
    ln_dias_cuota             Number;
    Ln_NumeroAnterior         Number := -1;
    Ln_PrimeraCuotaPen        Number := 0;
    Ln_NumeroCredito          Number;
    --
    ln_porc_seguro_desg       number:=0;
    ln_codigo_seg_desg        number:=0;
    Ln_seguro_desg            number:=0;
    ln_seg_desg_diario        number:=0;
    ld_fec_ini_cuota          date:=null;
    ln_dias_calcula           number:=0;
    Ln_total_seguro           number:=0;
    Ld_ult_fecha_calculo      date;
    ln_edad_socio             number:=0;
    ln_saldo_capital          number:=0;

  BEGIN
    --Colocar el codigo de seguro de desgravamen  
    ln_codigo_seg_desg:=3;
     
    Pv_CodigoError := NULL;

    if trunc(Pd_FechaSistema) < trunc(sysdate) then
       Pv_CodigoError := 'Atencion. Fecha no puede ser menor a la del sistema ...';
       return;
    end if;

    for c in ( SELECT a.ordencal, a.numero_credito, a.fecinical, fecfincal, a.saldocal, a.capitalcal, a.interescal,a.diasintcal,b.tasa_interes, b.fecha_credito, b.codigo_act_financiera, 
                      b.codigo_tipo_cli, b.codigo_moneda, b.codigo_producto, b.codigo_socio, b.codigo_sucursal, b.codigo_agencia,
                      b.mora, b.interes_fijo, a.codigo_empresa, b.judicial, b.fecha_gestion_cobro, a.fechamoracal, a.fechaintcal,a.estado,
                      a.diasmoracal,b.codigo_grupo, b.mismodia --creado campo el 28/10/2013
               FROM   CRED_TABLA_AMORTIZA_VARIABLE a, CRED_CREDITOS b
               WHERE  a.numero_credito = b.numero_credito
               AND    a.codigo_empresa = b.codigo_empresa
               AND    b.estado_cred    = 'L'
               AND    a.estadocal      = 'P'
               AND    a.codigo_empresa = Pn_CodigoEmpresa
               and    b.numero_credito not in (select numero_credito from cred_excentos_calc_seg_desg)
               --and    b.codigo_producto=5 
               --and codigo_socio=10
               --and    a.numero_credito = 132729 -- quitar esta condicion
               ORDER BY a.numero_credito, a.ordencal ) loop

        Ln_NumeroCredito := c.numero_credito;
        
       
        if Ln_NumeroAnterior <> c.numero_credito then
           Ln_seguro_desg     := 0;
           ln_dias_cuota      := 0;
           Ln_PrimeraCuotaPen := 0;
        end if;
        Ln_PrimeraCuotaPen := Ln_PrimeraCuotaPen + 1;

        ln_dias_cuota  := 0;
        Ln_seguro_desg := 0;
        
        if ( trunc(Pd_FechaSistema) between trunc(c.fecinical) and trunc(c.fecfincal)) or
           (Ln_PrimeraCuotaPen = 1 and trunc(Pd_FechaSistema) < trunc(c.fecinical)) then  --calcula la primera cuota pendiente si no esta dentro del rango de fechas la cuota
           begin 
               --
               select valor 
               into ln_porc_seguro_desg
               from cred_rubros_credito 
               where numero_credito=c.numero_credito
               and codigo_ot_rub_ad=ln_codigo_seg_desg;               
               --   
           EXCEPTION WHEN NO_DATA_FOUND THEN
               ln_porc_seguro_desg:=0;
           WHEN OTHERS THEN
               Pv_Codigoerror:= 'Error al tratar de obtener el Seguro de desgravamen del credito: ' ||c.numero_credito
               || sqlerrm;
               return;
           end;  
           
           ln_porc_seguro_desg:=nvl(ln_porc_seguro_desg,0);
           /*
           SELECT f_edad_anios(MCLI_FECNACI,Pd_FechaSistema)
           INTO LN_EDAD_SOCIO 
           FROM SOCIOS 
           WHERE CODIGO_SOCIO=C.CODIGO_SOCIO;
           */
           
           select f_edad_anios(pn.fecha_nacimiento,Pd_FechaSistema)
           INTO LN_EDAD_SOCIO
           from vimacoop.pers_personas p
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
           left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona     
           where p.codigo_persona=C.CODIGO_SOCIO;
                           
           if ln_edad_socio>=80 then 
              ln_porc_seguro_desg:=0;
           end if;
           
           if ln_porc_seguro_desg>0 then
               select min(fecinical) 
               into ld_fec_ini_cuota
               from cred_tabla_amortiza_variable 
               where numero_credito=c.numero_credito 
               and ordencal=c.ordencal;
               
               --comento el 17/06/2019 para que se calcule siempre por 30 dias. ln_dias_cuota := trunc(c.fecfincal)-trunc(ld_fec_ini_cuota); 
               
               --quito el 21/06/2019 ln_dias_cuota := 30;
               
               ln_dias_cuota := trunc(c.fecfincal)-trunc(ld_fec_ini_cuota);
               --toma el saldo de la primera cuota pendiente para el calculo del seguro. mod. el 29/03/2019
               select saldocal
               into ln_saldo_capital
               from cred_tabla_amortiza_variable t
               where numero_credito=c.numero_credito
               and ordencal=(select min(ordencal) from cred_tabla_amortiza_variable where numero_credito=t.numero_credito and estadocal='P') 
               and estadocal='P';
               
               Ln_seguro_desg := ROUND(ROUND(nvl(ln_saldo_capital,0)*NVL(ln_porc_seguro_desg,0),2)/100,2);
               --Ln_seguro_desg := ROUND(ROUND(nvl(c.saldocal,0)*NVL(ln_porc_seguro_desg,0),2)/100,2); --asi es por saldo de capital de la cuota
               --fin cambio 29/03/2019
               
               ln_seg_desg_diario:=Ln_seguro_desg/ln_dias_cuota;
               --obtiene la ultima fecha 
               begin
                 select max(FECHA_CALCULO)
                 into Ld_ult_fecha_calculo
                 from CRED_CALCULO_SEGURO_DESG
                 where numero_credito=c.numero_credito
                 and orden=c.ordencal;
               exception when no_data_found then 
                 Ld_ult_fecha_calculo:=ld_fec_ini_cuota;
               when others then
                 Pv_Codigoerror:='Error al tratar de obtener el ultimo calculo del rubro..' || sqlerrm;
                 return;
               end;    

               
               if Ld_ult_fecha_calculo is null then
                  if  trunc(Pd_FechaSistema) < ld_fec_ini_cuota then --en caso que este adelantado en el credito.
                      ln_dias_calcula:=1; 
                  else
                      /*
                      if trunc(ld_fec_ini_cuota)=trunc(Pd_FechaSistema) then 
                         ln_dias_calcula:=0; --nuevo para que no calcule el dia que inicia la cuota.
                      else
                      */
                         ln_dias_calcula:=trunc(Pd_FechaSistema)-trunc(ld_fec_ini_cuota);  --Mod. 21/06/2019
                      --end if;
                  end if;
               else
                  ln_dias_calcula:=trunc(Pd_FechaSistema) -  nvl(trunc(Ld_ult_fecha_calculo),trunc(ld_fec_ini_cuota)); --original
               end if; 
                     
               Ln_total_seguro:=Ln_seg_desg_diario*ln_dias_calcula;

               if ln_total_seguro>0 then 
                   BEGIN
                     UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                     SET rubroscal  = nvl(rubroscal,0) + Ln_total_seguro
                     WHERE  numero_credito = c.numero_credito
                     AND    ordencal       = c.ordencal
                     AND    estadocal      = 'P'
                     AND    codigo_empresa = c.codigo_empresa;
                   EXCEPTION WHEN OTHERS THEN 
                     Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                     return;
                   END;
                                  
                   ----graba detalle de calculo del seguro por cuota
                   
                   BEGIN
                     INSERT INTO CRED_CALCULO_SEGURO_DESG VALUES (c.codigo_empresa,
                                                                  c.numero_credito,
                                                                  Pd_FechaSistema,
                                                                  c.ordencal,
                                                                  ln_saldo_capital, -- c.saldocal, --cambio 29/03/2019
                                                                  ln_porc_seguro_desg,
                                                                  ln_dias_calcula, --dias calcula
                                                                  Ln_total_seguro, --valor_rubro_calcula
                                                                  ln_dias_cuota, 
                                                                  Ln_seguro_desg --valor total del seguro mensual
                                                                  );
                   EXCEPTION WHEN OTHERS THEN 
                     Pv_Codigoerror:='Error al tratar de actualizar la tabla CRED_CALCULO_SEGURO_DESG.' || sqlerrm;
                     return;
                   END; 
               end if; --ln_total_seguro>0          
           end if; --ln_porc_seguro_desg>0

        end if; --borrar
        Ln_NumeroAnterior := c.numero_credito;
    end loop;
    insert into PROCESOS_DIARIOS_EXITO values ('P_CALCULA_SEGURO_DESGRAVAMEN','Concluyo provision de seguro de desgravamende Creditos Satisfactoriamente...',sysdate);
    Pv_Codigoerror:=NULL;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError := 'Error en el credito nro ' || Ln_NumeroCredito  || ' ' || sqlerrm;               
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_SEGURO_DESGRAVAMEN','Provisiona seguro desgravamen',Pv_CodigoError,Pd_FechaSistema);
    commit;
  END P_CALCULA_SEGURO_DESGRAVAMEN;

  --===================================================================================================
  --===================================================================================================
  
  PROCEDURE P_CALCULA_SEGURO_DESGRAV_ANT (Pn_CodigoEmpresa in     Number,
                                          Pd_FechaSistema  in     Date,
                                          Pv_Codigoerror   out Varchar2 )
  IS
    ln_dias_cuota             Number;
    Ln_NumeroAnterior         Number := -1;
    Ln_PrimeraCuotaPen        Number := 0;
    Ln_NumeroCredito          Number;
    --
    ln_porc_seguro_desg       number:=0;
    ln_codigo_seg_desg        number:=0;
    Ln_seguro_desg            number:=0;
    ln_seg_desg_diario        number:=0;
    ld_fec_ini_cuota          date:=null;
    ln_dias_calcula           number:=0;
    Ln_total_seguro           number:=0;
    Ld_ult_fecha_calculo      date;
    ln_saldo_capital          number:=0;
    ln_tot_pag_rubro          number:=0;
    ln_capital_original       number:=0;
    ld_fecha_nacimiento       date;
    ld_fec_ini_mes            date;
    ld_ultimo_dia_mes_ant     date;
    lv_codigo_periodicidad    varchar2(2);
    ln_dias_plazo             number;
    ln_num_meses              number;
    ln_dias_transcurre_cuota  number;
    ld_fecha_ini_cuota        date;
    ln_valor_seg_anterior     number;
    ln_edad                   number;
    ln_meses                  number;
    ln_dias                   number;    
    ln_seguro_mensual         number;
    ln_dias_mora              number:=0;
    ln_excepcion_calculo      number:=0;
    ln_limite_mora            number:=0;
    ln_saldo_tope_calcula      number:=0;
    ln_ultima_cuota            number:=0; 
    ld_fecha_inicial           date;
    ln_total_meses             number:=0;
    ln_total_dias_mora         number:=0;
    ln_pagado_seguro           number:=0;
    ln_existe                  number:=0;
    
  BEGIN
    
    --Colocar el codigo de seguro de desgravamen segun cada cooperativa    
    ln_codigo_seg_desg:=3;
     
    Pv_CodigoError := NULL;

    if trunc(Pd_FechaSistema) < trunc(sysdate) then
       Pv_CodigoError := 'Atencion. Fecha no puede ser menor a la del sistema ...';
       return;
    end if;

    for c in ( SELECT a.ordencal, a.numero_credito, a.fecinical, fecfincal, a.saldocal, a.capitalcal, a.interescal,a.diasintcal,b.tasa_interes, b.fecha_credito, b.codigo_act_financiera, 
                      b.codigo_tipo_cli, b.codigo_moneda, b.codigo_producto, b.codigo_socio, b.codigo_sucursal, b.codigo_agencia,
                      b.mora, b.interes_fijo, a.codigo_empresa, b.judicial, b.fecha_gestion_cobro, a.fechamoracal, a.fechaintcal,a.estado,
                      a.diasmoracal,b.codigo_grupo, b.mismodia --creado campo el 28/10/2013
               FROM   CRED_TABLA_AMORTIZA_VARIABLE a, CRED_CREDITOS b, VIMACOOP.pers_personas s

               WHERE  a.numero_credito = b.numero_credito
               AND    a.codigo_empresa = b.codigo_empresa
               AND    b.codigo_socio=s.codigo_persona
               AND    b.estado_cred    = 'L'
               AND    a.estadocal      = 'P'
               AND    a.codigo_empresa = 1
               --and    s.codigo_identificacion<>'R' --No calcula el seguro a personas juridicas.
               and    s.codigo_tipo_persona=1  --calcula solo para personas naturales
               --and    b.numero_credito not in (select numero_credito from cred_excentos_calc_seg_desg)
               and    b.codigo_producto not in (15,33) --VALIDA QUE LOS PRODUCTOS CON GARANTIA CONTRA POLIZA Y CREDITO SOLUCION NO CALCULE SEGURO DESG. 
               AND a.numero_credito NOT IN (select numero_credito from cred_seguro_sin_cobertura) --mod. 3/12/2019 mv. para que calcule sesguro luego que haya caido en mora de mas de 180 dias pedido por Lil en correo del 3/12/2019.
               --and    codigo_socio=61
               --and      a.numero_credito=105395
               --and    a.numero_credito IN (select numero_credito from creditos_sin_seguro) -- quitar esta condicion CREDITO PABLO
               
               ORDER BY a.numero_credito, a.ordencal) 
    loop

        Ln_NumeroCredito := c.numero_credito;
        
       
        if Ln_NumeroAnterior <> c.numero_credito then
           Ln_seguro_desg     := 0;
           ln_dias_cuota      := 0;
           Ln_PrimeraCuotaPen := 0;

        end if;
        Ln_PrimeraCuotaPen := Ln_PrimeraCuotaPen + 1;

        ln_dias_cuota  := 0;
        Ln_seguro_desg := 0;
        
        if (trunc(Pd_FechaSistema) between trunc(c.fecinical) and trunc(c.fecfincal)) or
           (Ln_PrimeraCuotaPen = 1 and trunc(Pd_FechaSistema) < trunc(c.fecinical)) then  --calcula la primera cuota pendiente si no esta dentro del rango de fechas la cuota
           begin 
               --
               select valor 
               into ln_porc_seguro_desg
               from cred_rubros_credito 
               where numero_credito=c.numero_credito
               and codigo_ot_rub_ad=ln_codigo_seg_desg;               
               --   
           EXCEPTION WHEN NO_DATA_FOUND THEN
               ln_porc_seguro_desg:=0;
           WHEN OTHERS THEN
               Pv_Codigoerror:= 'Error al tratar de obtener el Seguro de desgravamen del credito: ' ||c.numero_credito
               || sqlerrm;
               return;
           end;  
           
           ln_porc_seguro_desg:=nvl(ln_porc_seguro_desg,0);
           

           select pn.fecha_nacimiento
           INTO ld_fecha_nacimiento 
           from vimacoop.pers_personas p
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
           left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona     
           where p.codigo_persona=C.CODIGO_SOCIO; 
           
           p_calcula_edad_completo(ld_fecha_nacimiento,
                                   Pd_FechaSistema,
                                   ln_edad,
                                   ln_meses,
                                   ln_dias);


           if ln_porc_seguro_desg>0 then

               --toma el saldo del capital de la primera cuota pendiente de pago.
               select saldocal, diasmoracal
               into ln_saldo_capital, ln_dias_mora
               from cred_tabla_amortiza_variable
               where  NUMERO_CREDITO=c.numero_credito
               and estadocal='P'
               and ordencal=(
                   select min(ordencal)
                   from cred_tabla_amortiza_variable
                   where  NUMERO_CREDITO=c.numero_credito
                   and estadocal='P'
               );
               --
                 
               Ln_seguro_desg := ROUND(ln_saldo_capital*(ln_porc_seguro_desg/100),2);
             
              
               --verfica si el plazo es mayor a 30 dias
               select codigo_perioc 
               into lv_codigo_periodicidad
               from cred_creditos 
               where numero_credito=C.NUMERO_CREDITO;
                
               select dias  
               into ln_dias_plazo
               from cred_periodicidad 
               where codigo=lv_codigo_periodicidad;
               
               ln_seguro_mensual:=0;
               if ln_dias_plazo>30 or lv_codigo_periodicidad='VC' then --esto ocurre cuando la periodicidad es mayor a un mes.
                  select min(fecinical)
                  into ld_fecha_ini_cuota
                  from cred_tabla_amortiza_variable
                  where numero_credito=c.numero_credito
                  and ordencal=c.ordencal;
                  
                  --ojo considerar que cada mes vaya sumando los valores. 
                  ln_dias_transcurre_cuota:=trunc(Pd_FechaSistema )-trunc(ld_fecha_ini_cuota);

                  ln_seguro_mensual:=Ln_seguro_desg;

                  if ln_dias_transcurre_cuota>30 then
                      SELECT SUM(VALOR_CALCULADO)
                      INTO ln_valor_seg_anterior 
                      FROM CRED_SEGURO_DESG_MENSUAL
                      WHERE NUMERO_CREDITO=c.numero_credito
                      AND ORDEN=c.ordencal;
                      
                      
                      Ln_seguro_desg:=nvl(ln_valor_seg_anterior,0)+nvl(Ln_seguro_desg,0);

                  end if;                     
                  
               end if;
               --fin calculo para dias plazo mayor a 30 dias.
                                
               --obtiene el valor pagado de seguro
               select nvl(sum(valor),0)
               into ln_tot_pag_rubro 
               from cred_pagos_rubros 
               where numero_credito=c.numero_credito
               and codigo_ot_rub_ad=ln_codigo_seg_desg
               and cuota=c.ordencal;
               
               Ln_seguro_desg:=round(nvl(Ln_seguro_desg,0)-nvl(ln_tot_pag_rubro,0),2);
               
               if ln_seguro_desg<0 then 
                  ln_seguro_desg:=0;
               end if;
               

               ld_fec_ini_mes:=trunc(pd_fechasistema,'MM');
               
               /* --comento porque al parecer no necesito este codigo, revisar en alguna caso especial.
               if trunc(pd_fechasistema)<last_day(trunc(pd_fechasistema)) then --si la fecha de hoy es menor al ultimo dia del mes no calcula todavia el valor del seguro
                  ld_ultimo_dia_mes_ant:= last_day(trunc(ADD_MONTHS(pd_fechasistema,-1)));
                  if trunc(c.fecinical)>ld_ultimo_dia_mes_ant then 
                     null;
                  else   
                     ln_seguro_desg:=0;
                  end if;
               end if;
               */
               
               /*quito momentaneamente...
               if round(c.capitalcal,2)<round(ln_capital_original,2) then --significa que si ya pago capital es porque ya cobro el valor de rubros 
                  ln_seguro_desg:=0;
               end if;
               */
               --if Ln_seguro_desg>0 then 


               --almacena en una tabla los valores del seguro al ultimo dia del mes.
               --if last_day(trunc(pd_fechasistema))=trunc(pd_fechasistema) then  --si es ultimo dia del mes guarda 

               if trunc(pd_fechasistema,'MM')=trunc(pd_fechasistema) then --esto para luego de correr la primera vez.
               
                   
                   --unicamente si es el final del mes carga el valor del seguro
                   BEGIN
                     UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                     SET rubroscal  = Ln_seguro_desg
                     WHERE  numero_credito = c.numero_credito
                     AND    ordencal       = c.ordencal
                     AND    estadocal      = 'P'
                     AND    codigo_empresa = c.codigo_empresa;
                   EXCEPTION WHEN OTHERS THEN 
                     Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                     return;
                   END;
                                  
                  INSERT INTO CRED_SEGURO_DESG_MENSUAL VALUES (
                  c.codigo_empresa,
                  c.numero_credito,                  
                  Pd_FechaSistema,
                  c.ordencal,
                  ln_saldo_capital,
                  ln_porc_seguro_desg,
                  ln_seguro_mensual,
                  ln_edad,
                  ln_tot_pag_rubro,
                  ln_tot_pag_rubro+Ln_seguro_desg ,0,
                  ln_seguro_mensual,
                  0 --valor tabla contratada
                  );
                  
               end if;
               ----
           end if; --ln_porc_seguro_desg>0

        end if; 
        Ln_NumeroAnterior := c.numero_credito;
    end loop;
                  
                  

    --elimina seguro desgravamen a creditos mayores a 90 dias de mora.
    --if trunc(pd_fechasistema,'MM')=trunc(pd_fechasistema) then 
        for cred in (
              select numero_credito, max(diasmoracal) dias_mora, min(ordencal) num_cuota 
              from cred_tabla_amortiza_variable
              where --numero_credito=105395 and 
              estadocal='P' 
              and diasmoracal>180 --mod. 26/11/2019 antes 90 
              group by numero_credito
        ) loop

               
               select saldocal, diasmoracal
               into ln_saldo_capital, ln_dias_mora
               from cred_tabla_amortiza_variable
               where  NUMERO_CREDITO=cred.numero_credito
               and estadocal='P'
               and ordencal=(
                   select min(ordencal)
                   from cred_tabla_amortiza_variable
                   where  NUMERO_CREDITO=cred.numero_credito
                   and estadocal='P'
               );
               
               --
               begin 
                   --
                   select valor 
                   into ln_porc_seguro_desg
                   from cred_rubros_credito 
                   where numero_credito=cred.numero_credito
                   and codigo_ot_rub_ad=ln_codigo_seg_desg;               
                   --   
               EXCEPTION WHEN NO_DATA_FOUND THEN
                   ln_porc_seguro_desg:=0;
               WHEN OTHERS THEN
                   Pv_Codigoerror:= 'Error al tratar de obtener el Seguro de desgravamen del credito: ' ||cred.numero_credito
                   || sqlerrm;
                   return;
               end;  
               
               ln_porc_seguro_desg:=nvl(ln_porc_seguro_desg,0);               
               --
                 
               Ln_seguro_desg := ROUND(ln_saldo_capital*(ln_porc_seguro_desg/100),2);
                       
               --Verificar si tiene atraso mayor a 180 dias no calcule seguro
               if cred.dias_mora>180 then --mod. el 26/11/2019 de 90 a 180 dias.
                  --verifica si tiene excepcion del calculo de seguro hasta los 180 dias.
                  select count(*)
                  into ln_excepcion_calculo
                  from CRED_EXCEPCION_CALCULO_SEGURO
                  where numero_credito=cred.numero_credito;
                          
                  if ln_excepcion_calculo>0 then
                     if cred.dias_mora>180 then
                        ln_limite_mora:=180;
                        Ln_seguro_desg:=0;
                     end if;  
                  else
                     ln_limite_mora:=180;
                     Ln_seguro_desg:=0;
                  end if;
  
                  --26/11/2019 aqui comprueba si es la ultima cuota pendiente para acumular los valores de seguro.
                  select count(*), min(fecinical)
                  into ln_ultima_cuota, ld_fecha_inicial
                  from cred_tabla_amortiza_variable
                  where  NUMERO_CREDITO=cred.numero_credito
                  and estadocal='P';
                  
                  if ln_ultima_cuota=1 then
                     ld_fecha_inicial:=to_date('01/'||to_char(ld_fecha_inicial,'mm/yyyy'),'dd/mm/yyyy');
                     ln_total_meses:=trunc(MONTHS_BETWEEN(trunc(sysdate),trunc(ld_fecha_inicial)));
                     ln_total_dias_mora:=ln_total_meses*30;
                     Ln_seguro_desg := ROUND(ln_saldo_capital*(ln_porc_seguro_desg/100),2);
                     if ln_limite_mora = 180 then --26/11/2019 antes 90 ahora 180 
                         if ln_total_dias_mora<180 then
                            Ln_seguro_desg:=Ln_seguro_desg*ln_total_meses;
                         else
                            Ln_seguro_desg:=Ln_seguro_desg*6; --26/11/2019 antes * 3
                         end if;
                     else
                        if ln_limite_mora=180 then 
                           if ln_total_dias_mora<180 then
                              Ln_seguro_desg:=Ln_seguro_desg*ln_total_meses;
                           else
                              Ln_seguro_desg:=Ln_seguro_desg*6;
                           end if;
                        end if;
                     end if;
                     --suma lo pagado en seguro de la cuota morosa
                     select sum(rubros)
                     into ln_pagado_seguro
                     from cred_detalle_pagos_credito
                     where numero_credito=cred.numero_credito
                     and orden=cred.num_cuota;
                     
                     Ln_seguro_desg:=Ln_seguro_desg-nvl(ln_pagado_seguro,0);
                     
                     --actualiza valor de seguro por el timpo atrasado.
                     if ln_seguro_desg>0 then 
                         BEGIN
                           UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                           SET rubroscal  = Ln_seguro_desg
                           WHERE  numero_credito = cred.numero_credito
                           AND    estadocal      = 'P'
                           and diasmoracal>0;
                         EXCEPTION WHEN OTHERS THEN 
                           Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                           return;
                         END;
                     end if;                  
                  end if;
                  --fin cambio 29/09/2019

                  ---pone en cero el resto de cuotas que no estan vencidas
                   if Ln_seguro_desg=0 then 
                       BEGIN
                         UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                         SET rubroscal  = 0
                         WHERE  numero_credito = cred.numero_credito
                         --AND trunc(Pd_FechaSistema) between trunc(fecinical) and trunc(fecfincal)
                         AND    estadocal      = 'P'
                         and diasmoracal=0;
                       EXCEPTION WHEN OTHERS THEN 
                         Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                         return;
                       END;

                       --auditoria
                       select count(*)
                       into ln_existe 
                       from cred_seguro_sin_cobertura
                       where numero_credito=cred.numero_credito;
                       
                       if nvl(ln_existe,0)=0 then 
                           INSERT INTO CRED_SEGURO_SIN_COBERTURA VALUES (
                            1,
                            cred.numero_credito,                  
                            Pd_FechaSistema,
                            0, --c.ordencal,
                            ln_saldo_capital,
                            ln_porc_seguro_desg,
                            Ln_seguro_desg,
                            ln_dias_mora,
                            0, --valor pagado
                            Ln_seguro_desg--total seguro
                            );
                       end if;
                   end if;              
               end if;
        end loop;
    --end if; -- ultimo dia del mes
    --FIN RECALCULO DE SEGURO POR MORA

    --PROCEDIMIENTO POR CUMULO DE CREDITOS.
    Ln_NumeroAnterior:=0;
    ln_saldo_tope_calcula:=25000;
    for cr in (
        select * from (
            select codigo_socio,max(mcli_fecnaci) fec_naci,  sum(capitalcal) saldo_capital from (
            SELECT s.codigo_persona codigo_socio,pn.fecha_nacimiento mcli_fecnaci,a.capitalcal,
            F_CALCULA_EDAD_ANIOS(pn.fecha_nacimiento,Pd_FechaSistema) anios,
            F_CALCULA_EDAD_MESES(pn.fecha_nacimiento,Pd_FechaSistema) meses,
            F_CALCULA_EDAD_DIAS( pn.fecha_nacimiento,Pd_FechaSistema) DIAS
            FROM CRED_TABLA_AMORTIZA_VARIABLE a 
            inner join CRED_CREDITOS b on a.numero_credito = b.numero_credito AND a.codigo_empresa = b.codigo_empresa 
            inner join VIMACOOP.pers_personas s on B.CODIGO_SOCIO=s.codigo_persona
            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=s.codigo_persona
            left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=s.codigo_persona     
            WHERE  
            b.estado_cred    = 'L'
            AND    a.estadocal      = 'P'
            AND    a.codigo_empresa = 1 --Pn_CodigoEmpresa
            and    b.codigo_producto not in (15,33) --VALIDA QUE LOS PRODUCTOS CON GARANTIA CONTRA POLIZA Y CREDITO SOLUCION NO CALCULE SEGURO DESG. 
            --and    s.codigo_identificacion<>'R'
            and    s.codigo_tipo_persona=1
            --and    s.codigo_socio IN (565)
            ORDER BY a.numero_credito, a.ordencal
            ) tab where --codigo_socio=29923 and
            anios>=70 
            group by codigo_socio
        ) tab1 --where saldo_capital>25000           

    ) loop

        --calcula la edad
        p_calcula_edad_completo(cr.fec_naci,
                                Pd_FechaSistema,
                                ln_edad,
                                ln_meses,
                                ln_dias);
        /*
        ln_edad:=69;
        ln_meses:=0;
        ln_dias:=1;
        */


        --if cr.saldo_capital>25000 then 
            ln_saldo_tope_calcula:=25000;
    
            for dc in (
                  select max(cc.fecha_credito) fecha_credito, cc.numero_credito, sum(capitalcal) saldo_capital
                  from cred_creditos cc, cred_tabla_amortiza_variable tv
                  where codigo_socio=cr.codigo_socio
                  and cc.numero_credito=tv.numero_credito 
                  and estado_cred='L'
                  and tv.estadocal='P'
                  group by cc.numero_credito 
                  order by max(cc.fecha_credito) --desc 
            ) loop

                      Ln_NumeroCredito := dc.numero_credito;
                          
                      for c in ( SELECT a.ordencal, a.numero_credito, a.fecinical, fecfincal, a.saldocal, a.capitalcal, a.interescal,a.diasintcal,b.tasa_interes, b.fecha_credito, b.codigo_act_financiera, 
                                        b.codigo_tipo_cli, b.codigo_moneda, b.codigo_producto, b.codigo_socio, b.codigo_sucursal, b.codigo_agencia,
                                        b.mora, b.interes_fijo, a.codigo_empresa, b.judicial, b.fecha_gestion_cobro, a.fechamoracal, a.fechaintcal,a.estado,
                                        a.diasmoracal,b.codigo_grupo, b.mismodia --creado campo el 28/10/2013
                                 FROM   CRED_TABLA_AMORTIZA_VARIABLE a, CRED_CREDITOS b
                                 WHERE  a.numero_credito = b.numero_credito
                                 AND    a.codigo_empresa = b.codigo_empresa
                                 AND    b.estado_cred    = 'L'
                                 AND    a.estadocal      = 'P'
                                 and    a.numero_credito=dc.numero_credito 
                                 ORDER BY a.numero_credito, a.ordencal
                      ) loop
                            if Ln_NumeroAnterior <> dc.numero_credito then
                               Ln_seguro_desg     := 0;
                               ln_dias_cuota      := 0;
                               Ln_PrimeraCuotaPen := 0;
                            end if;
                            Ln_PrimeraCuotaPen := Ln_PrimeraCuotaPen + 1;

                            ln_dias_cuota  := 0;
                            Ln_seguro_desg := 0;

                            --nuevo
                            begin 
                                --
                                select valor 
                                into ln_porc_seguro_desg
                                from cred_rubros_credito 
                                where numero_credito=dc.numero_credito
                                and codigo_ot_rub_ad=3; --ln_codigo_seg_desg;               
                                --   
                            EXCEPTION WHEN NO_DATA_FOUND THEN
                                ln_porc_seguro_desg:=0;
                            WHEN OTHERS THEN
                                Pv_Codigoerror:= 'Error al tratar de obtener el Seguro de desgravamen del credito: ' ||dc.numero_credito
                                || sqlerrm;
                                return;
                            end;  
                            --nuevo 

                            if (trunc(Pd_FechaSistema) between trunc(c.fecinical) and trunc(c.fecfincal)) or
                               (Ln_PrimeraCuotaPen = 1 and trunc(Pd_FechaSistema) < trunc(c.fecinical)) then  --calcula la primera cuota pendiente si no esta dentro del rango de fechas la cuota

                                if ln_edad>=70 then
                                   if ln_edad=70 and ln_meses=0 and ln_dias=0 then
                                      null; --no hace nada porque el proceso ejecuta si tinene 70 a?os 1 dia.
                                   else 
                                        if ln_edad = 85 and ln_meses=0 and ln_dias=0 then
                                           ln_edad:=84;
                                        else
                                           if ln_edad>=85 then 
                                              Ln_seguro_desg:=0;  --tiene mas de 85 a?os 1 dia.
                                           end if;
                                        end if;
                                                    
                                        if ln_edad < 85 then 
                                            if ln_saldo_tope_calcula>0 then 
                                                if dc.saldo_capital>ln_saldo_tope_calcula then 
                                                   Ln_seguro_desg:=round(ln_saldo_tope_calcula * (ln_porc_seguro_desg/100),2);
                                                   ln_saldo_tope_calcula:=0;
                                                else
                                                   Ln_seguro_desg:=round(dc.saldo_capital * (ln_porc_seguro_desg/100),2);
                                                   ln_saldo_tope_calcula:=ln_saldo_tope_calcula-dc.saldo_capital;
                                                end if;
                                            end if;
                                        end if;
                                        
                                        if trunc(pd_fechasistema,'MM')=trunc(pd_fechasistema) then --corre primer dia del mes
                                             --unicamente si es el final del mes carga el valor del seguro
                                             BEGIN
                                               UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                                               SET rubroscal  = Ln_seguro_desg
                                               WHERE  numero_credito = c.numero_credito
                                               AND    ordencal       = c.ordencal
                                               AND    estadocal      = 'P';
                                             EXCEPTION WHEN OTHERS THEN 
                                               Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                                               return;
                                             END;

                                             --auditoria
                                             INSERT INTO CRED_SEGURO_CUMULO_CREDITOS VALUES (
                                              c.codigo_empresa,
                                              cr.codigo_socio, 
                                              c.numero_credito,                  
                                              Pd_FechaSistema,
                                              c.ordencal,
                                              dc.saldo_capital,
                                              ln_porc_seguro_desg,
                                              Ln_seguro_desg,
                                              ln_edad,
                                              0, --valor pagado
                                              Ln_seguro_desg--total seguro
                                              );

                                        end if; --trunc(pd_fechasistema,'MM')=trunc(pd_fechasistema)
                                   end if; --ln_edad=70 and ln_meses=0 and ln_dias=0
                                end if;  --ln_edad>=70
                            end if; --fechas de calculo
                            Ln_NumeroAnterior := c.numero_credito;
                      end loop; -- tabla amortiza
            end loop;
        --end if; --saldo capital >25000
    end loop;
          
    insert into PROCESOS_DIARIOS_EXITO values ('P_CALCULA_SEGURO_DESGRAVAMEN','Concluyo provision de seguro de desgravamende Creditos Satisfactoriamente...',sysdate);
    Pv_Codigoerror:=NULL;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError := 'Error en el credito nro ' || Ln_NumeroCredito  || ' ' || sqlerrm;               
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_SEGURO_DESGRAVAMEN','Provisiona seguro desgravamen',Pv_CodigoError,Pd_FechaSistema);
    commit;
  END P_CALCULA_SEGURO_DESGRAV_ANT;
  --===================================================================================================
  --===================================================================================================

  PROCEDURE P_CALCULA_AHORRO_PROGRAMADO (Pn_CodigoEmpresa in     Number,
                                         Pd_FechaSistema  in     Date,
                                         Pv_Codigoerror      out Varchar2 )
  IS
    Pn_CodigoConcepto      Number;
    Pv_Cedula              Varchar2(13);
    Pn_CodigoTrx           Number;
    Pn_CodigoSucursal      Number;
    Pn_CodigoAgencia       Number;
    Pn_SucursalSocio       Number;
    Pn_NumeroTrx           Number;
    Pn_NumeroTrx_dest      Number;
    Ln_SaldoTotal          Number;
    Ln_SaldoDisp           Number;
    Ln_ValorRubro          Number;
    ln_VALOR_CUOTA         Number;
    ln_orden_cuota         Number;
    ld_fecha_vence         date;
    Ln_dias_periodicidad   Number;
    ln_periodicidad        Number;
    ln_valor_acumulado     Number;
    ln_valor_total         Number;
    ln_cuota               Number;
    cuota_pendiente        Number:=0;
    LN_CUENTAS_INCORRECTAS number:=0;
    Pn_Numero_Transfer     number:=0;
    Pn_ValorTotalTransfer  number(16,2):=0;
    LN_PARAM number:=0;
    lv_tipo_cuenta  Varchar2(3);

  BEGIN
          --  4 de agosto del 2012 MV.
            --cambia de estado a M=mal elaborado a los ahorros programados incompletos.
            update capta_cab_ahorro_programado ap set estado='M'
            where estado='N' and codigo_ahorro_lp not in
            (select codigo_ahorro_lp from capta_cuentas_ahorro_prog where codigo_AHORRO_LP=ap.codigo_ahorro_lp
            and tipo_transaccion in ('D','C'))
            or
            (select count(*) from capta_cuentas_ahorro_prog where codigo_AHORRO_LP=ap.codigo_ahorro_lp
            and tipo_transaccion in ('D','C'))<2;
            --

            Pv_CodigoError := NULL;
            for c in ( SELECT CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_AHORRO_LP,CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_SOCIO,CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_EMPRESA,
                       CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_ACTIVIDAD_FINANCIERA, CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_TIPO_CLI,
                       CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_MONEDA,
                       CAPTA_CAB_AHORRO_PROGRAMADO.ESTADO ECA,CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_PERIODICIDAD,
                       (SELECT CUEN_NUMERO_CUENTA
                        FROM   CAPTA_CUENTAS_AHORRO_PROG
                       WHERE  CODIGO_AHORRO_LP = CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_AHORRO_LP
                       AND    TIPO_TRANSACCION = 'D') DEBITO,
                       (SELECT CUEN_NUMERO_CUENTA
                       FROM   CAPTA_CUENTAS_AHORRO_PROG
                       WHERE  CODIGO_AHORRO_LP = CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_AHORRO_LP
                       AND    TIPO_TRANSACCION = 'C') CREDITO,
                       (SELECT CODIGO_PRODUCTO
                       FROM   CAPTA_CUENTAS_AHORRO_PROG
                       WHERE  CODIGO_AHORRO_LP = CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_AHORRO_LP
                       AND    TIPO_TRANSACCION = 'C') CODIGO_PRODUCTO_CRE,
                       CASE WHEN DIAS_ATRAZO = 0 THEN dias_atrazo + 1 ELSE
                       dias_atrazo END dias_atrazo,
                       codigo_ahorro_prog

             FROM
                    CAPTA_CAB_AHORRO_PROGRAMADO
             WHERE  CAPTA_CAB_AHORRO_PROGRAMADO.ESTADO  = 'N'
             AND    DEBITO_AUTOMATICO              = 1
             ORDER BY CAPTA_CAB_AHORRO_PROGRAMADO.CODIGO_SOCIO
            ) loop

            -- Pongo el estado de cancelado los ahorros que ya terminaron de pagar las cuotas.
                begin
                  select dias
                  into   Ln_dias_periodicidad
                  from   CRED_PERIODICIDAD
                  where  codigo         = C.CODIGO_PERIODICIDAD
                  and    codigo_empresa = pn_codigoempresa;
                exception when others then
                  insert into PROCESOS_DIARIOS_EXITO values ('P_CALCULA_AHORRO_PROGRAMADO',' No existen los dias de Periodicidad en la tabla periodicidad' ||  'codigo: '||' '||C.CODIGO_PERIODICIDAD,Pd_FechaSistema);
                  NULL;
                END;

                ln_valor_cuota:=0;
                -- Selecciona la cuota pendiente de pago.
                begin
                  SELECT VALOR_CUOTA, VALOR_ACUMULADO, orden_cuota,fecha_vence,nvl(valor_rubro,0)
                  into   ln_valor_cuota,ln_valor_acumulado, ln_cuota,ld_fecha_vence,Ln_ValorRubro
                  FROM   CAPTA_TABLA_AMORTIZA_AHOPROG
                  WHERE  CODIGO_AHORRO_LP                =  C.CODIGO_AHORRO_LP
                  AND    TRUNC(SYSDATE)                  >= TRUNC(FECHA_VENCE)
                  AND    CAPTA_TABLA_AMORTIZA_AHOPROG.ESTADO =  'P'
                  AND    ROWNUM=1
                  ORDER BY FECHA_VENCE;
                exception when no_data_found then
                  ln_valor_cuota:=0;
                  NULL;
                END;
                
                begin                          
                 select tipo_cuenta  
                 into lv_tipo_cuenta  
                 from capta_cuentas_Socios
                 where cuen_numero_cuenta =c.debito
                 and codigo_producto=1;
                exception when no_data_found then
                 lv_tipo_cuenta:= null;
                END; 
                
-- NUEVO MIGUEL
               IF nvl(lv_tipo_cuenta,'RP') <>'RP' THEN --MENOR DE EDAD
                SELECT COUNT(*)
                 INTO LN_CUENTAS_INCORRECTAS
                 FROM CAPTA_CUENTAS_AHORRO_PROG
                 WHERE CODIGO_AHORRO_LP=C.CODIGO_AHORRO_LP AND
                 (CODIGO_PRODUCTO,CUEN_NUMERO_CUENTA) NOT IN
                 (SELECT CODIGO_PRODUCTO,CUEN_NUMERO_CUENTA FROM CAPTA_CUENTAS_SOCIOS
                  WHERE CODIGO_ESTADO IN (1,3)
                  AND CODIGO_SOCIO=C.CODIGO_SOCIO);

                if LN_CUENTAS_INCORRECTAS>0 then
                   ln_valor_cuota:=0;

                  update CAPTA_CAB_AHORRO_PROGRAMADO
                  set    ESTADO  = 'M'
                  WHERE  CODIGO_AHORRO_LP  =  C.CODIGO_AHORRO_LP
                  and    CODIGO_EMPRESA    =  Pn_CodigoEmpresa;

                end if;
              END IF;  

-- FIN NUEVO

                IF ln_valor_cuota>0 then

                      -- Selecciona datos para ver si existe saldo en la cuenta de ahorros para cancelar la cuota.
                      begin
                        SELECT cuen_saldo_total, cuen_saldo_disp
                        INTO   Ln_SaldoTotal, Ln_SaldoDisp
                        FROM   CAPTA_CUENTAS_SOCIOS
                        WHERE  cuen_numero_cuenta    = c.debito
                        AND    codigo_act_financiera = c.codigo_actividad_financiera
                        AND    codigo_moneda         = c.Codigo_Moneda
                        AND    codigo_estado         = 1
                        AND    codigo_producto       = 1
                        AND    codigo_empresa        = Pn_CodigoEmpresa;
                      exception when others then
                        Ln_SaldoDisp:=0;
                        insert into PROCESOS_DIARIOS_EXITO values ('P_CALCULA_AHORRO_PROGRAMADO',' No existe la cuenta de ahorros '||c.debito  || ' Contrato#: '|| c.CODIGO_AHORRO_LP,Pd_FechaSistema);
                      END;

                      IF TRUNC(SYSDATE) > TRUNC(ld_fecha_vence+c.dias_atrazo) and  c.codigo_ahorro_prog <> 3  THEN ---No considere el producto 3 ahorro programdo smart  no realize el castigo --21/10/2021 J.a
                              --   dbms_output.put_line('ENTRA A CASTIGAR');
                              -- Aqui selecciona la ultima cuota para agregar una cuota mas en caso de que se castigue.
                              begin
                                  SELECT max(orden_cuota),max(fecha_vence),max(total)
                                  into   ln_orden_cuota,ld_fecha_vence,ln_valor_total
                                  FROM   CAPTA_TABLA_AMORTIZA_AHOPROG
                                  WHERE  CODIGO_AHORRO_LP  =  C.CODIGO_AHORRO_LP
                                  AND    CODIGO_EMPRESA    =  Pn_CodigoEmpresa
                                  ORDER BY orden_cuota;
                              exception when others then
                                  insert into PROCESOS_DIARIOS_EXITO values ('P_CALCULA_AHORRO_PROGRAMADO',' Revizar en el select de la tabla TABLA_AMORTIZA_AHORRO_LP' || 'codigo ahorro lp. '||C.CODIGO_AHORRO_LP,Pd_FechaSistema);
                                  NULL;
                              END;
                              
                              IF C.Codigo_Periodicidad IN ('SA','QU') then
                                ld_fecha_vence  := ld_fecha_vence+Ln_dias_periodicidad;
                              ELSE
                                ln_periodicidad := Ln_dias_periodicidad / 30;
                                ld_fecha_vence  := add_months(ld_fecha_vence,ln_periodicidad);
                              END IF;

                              --CASTIGO
                              insert into CAPTA_TABLA_AMORTIZA_AHOPROG values (c.codigo_ahorro_lp,
                                                                               ln_orden_cuota+1,
                                                                               ld_fecha_vence,
                                                                               ln_valor_cuota,
                                                                               ln_valor_acumulado + ln_valor_cuota,
                                                                               0,
                                                                               ln_valor_total + ln_valor_cuota,
                                                                               null,
                                                                               null,
                                                                               null,
                                                                               'P',
                                                                               pn_CodigoEmpresa,
                                                                               Ln_ValorRubro);
                                Update CAPTA_TABLA_AMORTIZA_AHOPROG set estado = 'A',
                                                                    fecha_castigo= Pd_FechaSistema
                                where  codigo_ahorro_lp = c.codigo_ahorro_lp
                                and    orden_cuota      = ln_cuota;

                      ELSE

                                -- DEBITA DE LA CUENTA DE AHORROS

                                if Ln_SaldoDisp >= ln_valor_cuota then
                                      IF c.debito is not null  then
                                         begin
                                           Select codigo_transaccion, codigo_concepto
                                           into   Pn_CodigoTrx, Pn_CodigoConcepto
                                           from   CONF_CODIGO_CONCEPTOS_TRAN_TN
                                           where  codigo_act_financiera = c.codigo_actividad_financiera
                                           and    codigo_tipo_cli       = c.codigo_tipo_cli
                                           and    codigo_producto       = 1 --producto de ahorros para debitos.
                                           and    id_transa             = 10;
                                         exception when no_data_found then
                                            Pv_CodigoError := 'No existe definida transaccion de debito ';
                                            rollback;
                                            insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Verifica vencimientos de pago de Ahorro Programado',Pv_CodigoError,sysdate);
                                            commit;
                                            return;
                                         END;

                                         Begin
                                           /*
                                           select MCLI_NUMERO_ID, CODIGO_SUCURSAL, CODIGO_AGENCIA
                                           into    Pv_Cedula,  Pn_SucursalSocio, Pn_CodigoAgencia
                                           from   SOCIOS_CLIENTES_CUENTAS
                                           where  codigo_socio   = c.codigo_socio
                                           and    codigo_empresa = c.codigo_empresa
                                           and    rownum         = 1;
                                           */
                                           select p.numero_identificacion MCLI_NUMERO_ID,
                                           (SELECT ss.CODIGO_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.codigo_persona)) ss)  CODIGO_SUCURSAL, 
                                           1 CODIGO_AGENCIA
                                           into    Pv_Cedula,  Pn_SucursalSocio, Pn_CodigoAgencia
                                           from  capta_cuentas_socios cs
                                           inner join vimacoop.pers_personas p on p.codigo_persona=cs.codigo_socio 
                                           where  codigo_socio   = c.codigo_socio
                                           and    codigo_empresa = c.codigo_empresa
                                           and    rownum         = 1;
                                                                                      
                                         exception when no_data_found then
                                            Pv_CodigoError := 'No existe el socio indicado';
                                            rollback;
                                            insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','No existe socio del ahorro programado',Pv_CodigoError,sysdate);
                                            commit;
                                            return;
                                         END;


                                         Pn_CodigoSucursal := Pn_SucursalSocio;

                                         PK_GENERA_MOVIMIENTOS.P_TRANSACCION  (Pn_CodigoEmpresa,
                                                              c.codigo_actividad_financiera,
                                                              c.codigo_tipo_cli,
                                                              1,
                                                              c.Codigo_Moneda,
                                                              Pn_CodigoConcepto,
                                                              c.debito,
                                                              Pv_Cedula,
                                                              Pn_CodigoTrx,
                                                              'N/D Cuota_'||ln_cuota ||c.codigo_ahorro_lp,
                                                              ln_valor_cuota,
                                                              0.00,
                                                              'Debito de ' ||ln_valor_cuota||' dolares para acreditar en la cuenta de Ahorro Programado',
                                                              Pn_CodigoSucursal,
                                                              Pn_CodigoAgencia,
                                                              'SERVIDOR_DATOS',
                                                              3,
                                                              Pn_SucursalSocio,
                                                              null, --cuenta contable que mod. en transa
                                                              Pn_NumeroTrx,
                                                              Pv_CodigoError);
                                          if Pv_CodigoError is not null then
                                            rollback;
                                            insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Cod. Ahorr. Prog: ' || C.CODIGO_AHORRO_LP || ' N/D de Ahorro Programado',Pv_CodigoError,sysdate);
                                            commit;
                                            return;
                                          end if;

                                      ELSE
                                            Pv_CodigoError := 'No existe Cuenta a Debitar..Ahorro LP# '||C.CODIGO_AHORRO_LP;
                                            rollback;
                                            insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Verifica vencimientos de pago de Ahorro Programado',Pv_CodigoError,sysdate);
                                            commit;
                                            return;
                                      END IF;

                                      -- ACREDITA A LA CUENTA DE AHORRO PROG.
                                      IF c.credito is not null  then
                                         BEGIN
                                           Select codigo_transaccion, codigo_concepto
                                           into   Pn_CodigoTrx, Pn_CodigoConcepto
                                           from   CONF_CODIGO_CONCEPTOS_TRAN_TN
                                           where  codigo_act_financiera = c.codigo_actividad_financiera
                                           and    codigo_tipo_cli       = c.codigo_tipo_cli
                                           and    codigo_producto       = c.codigo_producto_cre
                                           and    id_transa             = 11;
                                         exception when no_data_found then
                                            Pv_CodigoError := 'No existe Transa Credito de Ahorro Prog.' || 'prod: '||c.codigo_producto_cre || c.CODIGO_AHORRO_LP || ' Socio: ' || c.codigo_socio;
                                            rollback;
                                            insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Verifica vencimientos de pago de Ahorro Programado',Pv_CodigoError,sysdate);
                                            commit;
                                            return;
                                         END;
                                         /*
                                         select MCLI_NUMERO_ID, CODIGO_SUCURSAL, CODIGO_AGENCIA
                                         into    Pv_Cedula,  Pn_SucursalSocio, Pn_CodigoAgencia
                                         from   SOCIOS_CLIENTES_CUENTAS
                                         where  codigo_socio   = c.codigo_socio
                                         and    codigo_empresa = c.codigo_empresa
                                         and    rownum         = 1;
                                         */
                                         select p.numero_identificacion MCLI_NUMERO_ID,
                                         (SELECT ss.CODIGO_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.codigo_persona)) ss)  CODIGO_SUCURSAL, 
                                         1 CODIGO_AGENCIA
                                         into    Pv_Cedula,  Pn_SucursalSocio, Pn_CodigoAgencia
                                         from  capta_cuentas_socios cs
                                         inner join vimacoop.pers_personas p on p.codigo_persona=cs.codigo_socio 
                                         where  codigo_socio   = c.codigo_socio
                                         and    codigo_empresa = c.codigo_empresa
                                         and    rownum         = 1;
                                           
                                         Pn_CodigoSucursal := Pn_SucursalSocio;

                                         PK_GENERA_MOVIMIENTOS.P_TRANSACCION  (Pn_CodigoEmpresa,
                                                                        c.codigo_actividad_financiera,
                                                                        c.codigo_tipo_cli,
                                                                        c.codigo_producto_cre,
                                                                        c.Codigo_Moneda,
                                                                        Pn_CodigoConcepto,
                                                                        c.credito,
                                                                        Pv_Cedula,
                                                                        Pn_CodigoTrx,
                                                                        'N/C Cuota_'||ln_cuota || c.codigo_ahorro_lp,
                                                                        ln_valor_cuota,
                                                                        0.00,
                                                                        'Acredita el Valor de ' ||ln_valor_cuota||' dolares debitando de la cuenta '||c.credito,
                                                                        Pn_CodigoSucursal,
                                                                        Pn_CodigoAgencia,
                                                                        'SERVIDOR_DATOS',
                                                                        3,
                                                                        Pn_SucursalSocio,
                                                                        null, --cuenta contable que mod. en transa
                                                                        Pn_NumeroTrx,
                                                                        Pv_CodigoError);

                                          if Pv_CodigoError is not null then
                                            rollback;
                                            insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Cod. Ahorr. Prog: ' || C.CODIGO_AHORRO_LP || ' N/C de Ahorro Programado',Pv_CodigoError,sysdate);
                                            commit;
                                            return;
                                          end if;

                                          Update CAPTA_TABLA_AMORTIZA_AHOPROG set estado           = 'C',
                                                                                fecha_recaudacion=Pd_FechaSistema,
                                                                                valor_recaudado  =ln_valor_cuota
                                          where  codigo_ahorro_lp = c.codigo_ahorro_lp
                                          and    orden_cuota      = ln_cuota;
                                          if sql%notfound then
                                             Pv_CodigoError := 'No actualizo cuota como pagada en tabla amortiza_ahorro_lp #Contr. ' || c.codigo_ahorro_lp || ' cuota' || ln_cuota;
                                             rollback;
                                             insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Verifica vencimientos de pago de Ahorro Programado',Pv_CodigoError,sysdate);
                                             commit;
                                             return;
                                          end if;

                                      ELSE
                                            Pv_CodigoError := 'No existe Cuenta a Acreditar..Ahorro LP# '||C.CODIGO_AHORRO_LP;
                                            rollback;
                                            insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Ok. Verifica vencimientos de pago de Ahorro Programado',Pv_CodigoError,sysdate);
                                            commit;
                                            return;
                                      END IF;
                                END IF; -- no tiene saldo disponible
                      END IF; --reviza fecha de vencimiento de la cuota.
                END IF; -- Valor cuota >0
              END LOOP;
            insert into PROCESOS_DIARIOS_EXITO values ('P_CALCULA_AHORRO_PROGRAMADO','Verifica vencimientos de pago de Ahorro Programado',Pd_FechaSistema);
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError := 'Error '||sqlerrm;
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Verifica vencimientos de pago de Ahorro Programado',Pv_CodigoError,sysdate);
    commit;
    return;
  /*
  sql> set serveroutput on
  declare
    e  varchar2(200);
  begin
    p_calcula_ahorro_programado ( 1,sysdate,e );
    dbms_output.put_line(e);
  end;
  */
  END p_calcula_ahorro_programado;

  --===================================================================================================
  --===================================================================================================
 PROCEDURE P_TRANSF_AHO_PROG_A_AHO_VISTA (Pn_CodigoEmpresa in     Number,
                                         Pv_Codigoerror      out Varchar2 )
  IS
    Lv_Cedula              Varchar2(20);
    Pn_ValorTotalTransfer  Number;
    Ln_SucursalSocio   Number;
    Pn_NumeroTrx       Number;
    Pn_NumeroTrx_dest  Number;
    Pn_Numero_Transfer Number;
    ln_cont_prog       Number;
    Ln_provision_aho_prog number(16,2):=0;
    Lv_licitud         varchar2(30):=null;

  BEGIN
  FOR C IN
  (
  SELECT TAB.* FROM
     (select prg.codigo_ahorro_lp, prg.numero_cuotas,
      (select  count(t.codigo_ahorro_lp)  from  capta_tabla_amortiza_ahoprog t
       where t.codigo_ahorro_lp = prg.codigo_ahorro_lp
       and t.estado ='C'
       ) nro_cuotas_can,

      (select  CUEN_NUMERO_CUENTA
       from    CAPTA_CUENTAS_AHORRO_PROG
       where  CODIGO_AHORRO_LP = prg.CODIGO_AHORRO_LP
       and    TIPO_TRANSACCION = 'D'
      ) DEBITO,

      (select CUEN_NUMERO_CUENTA
       from    CAPTA_CUENTAS_AHORRO_PROG
       where  CODIGO_AHORRO_LP = prg.CODIGO_AHORRO_LP
       and    TIPO_TRANSACCION = 'C'
      ) CREDITO,

      (select CODIGO_PRODUCTO
      from   CAPTA_CUENTAS_AHORRO_PROG
      where  CODIGO_AHORRO_LP = prg.CODIGO_AHORRO_LP
      and   TIPO_TRANSACCION = 'C'
      ) CODIGO_PRODUCTO_CRE,
      PRG.CODIGO_SOCIO, PRG.CODIGO_EMPRESA, PRG.CODIGO_MONEDA, PRG.CODIGO_TIPO_CLI

      from capta_cab_ahorro_programado prg
      where estado ='N'
   )TAB, CAPTA_CUENTAS_SOCIOS CT
   WHERE TAB.DEBITO= CT.CUEN_NUMERO_CUENTA
   AND CT.CODIGO_PRODUCTO = 1
   AND CT.CODIGO_ESTADO IN(1,3)
   AND numero_cuotas = nro_cuotas_can
  ) 
  loop

        update CAPTA_CAB_AHORRO_PROGRAMADO CAB
        set CAB.ESTADO  =  'C'
        where CAB.CODIGO_AHORRO_LP = C.CODIGO_AHORRO_LP;

       select count(*)  into ln_cont_prog
       From capta_cab_ahorro_programado cb
       where cb.estado ='N'
       and cb.codigo_ahorro_lp
          in ( select ct.codigo_ahorro_lp from capta_cuentas_ahorro_prog ct
               where ct.cuen_numero_cuenta = c.credito
               and ct.codigo_producto = 3
               and ct.tipo_transaccion = 'C'
           );

       if ln_cont_prog = 0 then

        BEGIN
          select round(ct.provision,2)
                into Ln_provision_aho_prog
          from capta_cuentas_socios ct
          where ct.Cuen_Numero_Cuenta = c.credito
          and ct.codigo_producto = 3
          and ct.codigo_estado in(1,3);
        EXCEPTION
        WHEN NO_DATA_FOUND THEN
         Ln_provision_aho_prog :=0;
       END;
  
        BEGIN
          select p.numero_identificacion,(SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(c.codigo_socio)) ss) codigo_sucursal
          into Lv_Cedula, Ln_SucursalSocio
          from vimacoop.pers_personas p
          where p.codigo_persona = c.codigo_socio;


        EXCEPTION
        WHEN NO_DATA_FOUND THEN
          Lv_Cedula:=null;
          Ln_SucursalSocio:=null;
        END;


        -------generar acreditacion de interes
        if Ln_provision_aho_prog > 0 then
         PK_GENERA_MOVIMIENTOS.P_TRANSACCION (1,--Pn_Codigo_Empresa,
                                     1,--Pn_Codigo_Act_financiera,
                                     1,--Pn_Codigo_Tipo_Cli,
                                     3,--Pn_Codigo_Producto,
                                     1,--Pn_Codigo_Moneda,
                                     2,--Ln_ConceptoTransaccion,
                                     c.credito,--Cuen_Numero_Cuenta_Origen
                                     Lv_Cedula,--Lv_Cedula,
                                     3,--Ln_transaccion,
                                     'LIQ_CTA_INT',
                                     nvl(Ln_provision_aho_prog,0),
                                     '0',
                                     null,--Pv_Observaciones,
                                     1,--Pn_Codigo_Sucursal,
                                     1,--Pn_Codigo_Agencia,
                                     'SERVIDOR',--Pv_Host,
                                     3,--Pn_Codigo_Usuario,
                                     Ln_SucursalSocio,--Ln_SucursalSocio,
                                     null, --cuenta contable que mod. en transa
                                     Pn_NumeroTrx,
                                     Pv_Codigoerror);
            if Pv_CodigoError is not null then
              
              rollback;
              insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Cod. Ahorr. Prog: ' || C.CODIGO_AHORRO_LP || 'INTERES LIQUIDACION AHORR PROGRAMADO',Pv_CodigoError,sysdate);
              commit;
              Pv_Codigoerror :=NULL;
              return;
            end if;
       end if;
        --genera la transferencia de fondos del valor total del AHP de la cta de AHP a la cuenta de AHV
        Pn_ValorTotalTransfer:=0;

        BEGIN
        SELECT CUEN_SALDO_DISP
         INTO Pn_ValorTotalTransfer
        FROM CAPTA_CUENTAS_SOCIOS CP
        WHERE  CP.CUEN_NUMERO_CUENTA= C.CREDITO
        AND CP.CODIGO_PRODUCTO = C.CODIGO_PRODUCTO_CRE
        AND CP.CODIGO_ESTADO IN (1,3);

        EXCEPTION
        WHEN NO_DATA_FOUND THEN
        Pn_ValorTotalTransfer:=0;
        END;
        

       if   Pn_ValorTotalTransfer  > 0 then
        PK_TRANSACCIONES.P_GRABAR_TRANSFERENCIA(Pn_CodigoEmpresa,
                                              c.Codigo_Moneda,
                                              c.codigo_tipo_cli,
                                              ln_SucursalSocio,
                                              1,--codigo_Agencia
                                              3,--Codigo_Producto_Origen
                                              4,--Codigo_Transaccion_Origen
                                              3,--Codigo_Concepto_Origen
                                              c.credito,--Cuen_Numero_Cuenta_Origen
                                              '.',--Cuen_Numero_Libreta_Origen
                                              1,--Codigo_Producto_Dest
                                              3,--Codigo_Transaccion_Dest
                                              5,--Codigo_Concepto_Dest
                                              c.Debito,--Pn_Cuen_Numero_Cuenta_Dest
                                              '.',--Cuen_Numero_Libreta_Dest
                                              Lv_Cedula,
                                              Lv_Cedula,
                                              'Venc.AhProg.'|| c.codigo_ahorro_lp,--Numero_Comprobante
                                              Pn_ValorTotalTransfer,
                                              'Transf. por Vencimiento del Ah.Prog # ' || c.codigo_ahorro_lp||' por el valor de: $'||Pn_ValorTotalTransfer,
                                              'SERVIDOR_DATOS',--HOST
                                              3,--Codigo_Usuario
                                              Pn_NumeroTrx,
                                              Pn_NumeroTrx_dest,
                                              Pn_Numero_Transfer,
                                              Pv_Codigoerror,
                                              Lv_licitud);
          IF Pv_Codigoerror is null then
           update capta_cuentas_socios ct
           set CT.codigo_estado=2 ,CUEN_FECHA_CIERRE = SYSDATE
           where  CT.CUEN_NUMERO_CUENTA = C.CREDITO
           AND CT.CODIGO_PRODUCTO = 3
           AND CT.CUEN_SALDO_TOTAL=0;
         end if;
        end if;

        if Pv_CodigoError is not null then
          rollback;
          insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_AHORRO_PROGRAMADO','Cod. Ahorr. Prog: ' || C.CODIGO_AHORRO_LP || ' TRANSFERENCIA DEL VALOR TOTAL Ahorro Programado A LA AHV',Pv_CodigoError,sysdate);
          commit;
          Pv_Codigoerror :=NULL;
          return;
        end if;
       end if;
     END LOOP;
    insert into PROCESOS_DIARIOS_EXITO values ('P_CALCULA_AHORRO_PROGRAMADO','Verifica vencimientos de pago de Ahorro Programado',SYSDATE);

   EXCEPTION WHEN OTHERS THEN
      rollback;
      Pv_CodigoError:=SQLERRM;
      insert into PROCESOS_DIARIOS_ERRORES values('P_TRANSF_AHO_PROG_A_AHO_VISTA','ERROR GENERAL...',Pv_CodigoError,sysdate);
      commit;
   
   END P_TRANSF_AHO_PROG_A_AHO_VISTA;
  --===================================================================================================
  --===================================================================================================

  PROCEDURE P_INTPIG(Pv_CodigoError in out VARCHAR2) 
  IS
    ld_fecha date:=trunc(sysdate);--to_date('28/11/2007', 'dd/mm/yyyy');
    ln_valor number(16,2);
    ln_cuenta number;
  begin
    for t in ( SELECT *
      FROM   CONF_RANGOS_CALC_INTERES_CAPTA
      WHERE  codigo_producto            = 1
      AND    codigo_act_financiera      = 1
      AND    codigo_moneda              = 1
      AND    codigo_empresa             = 1
      AND    trunc(ld_fecha)             >= trunc(fecha_vigencia_inicial)
      AND    trunc(ld_fecha)             <= trunc(fecha_vigencia_final)
    ) loop
      for b in(
        Select sucursal_socio,
        CODIGO_PRODUCTO,
        CODIGO_MONEDA,
        CUEN_NUMERO_CUENTA,
        CODIGO_ACT_FINANCIERA,
        CODIGO_TIPO_CLI,
        saldo_encajec 
        from CAPTA_SALDOS_DIARIOS_CUENTAS
        Where trunc(fecha)=trunc(ld_fecha  - 1)
        and codigo_producto=1
        and nvl(saldo_encajec,0)>0
        Order by sucursal_socio
      )loop
        ln_valor:=(b.saldo_encajec * (t.tasa/100))/360;
        insert into CAPTA_PROV_CTAS_AH_PIG_X_FEC values(
          b.CODIGO_PRODUCTO,
          b.CODIGO_MONEDA,
          b.CUEN_NUMERO_CUENTA,
          b.CODIGO_ACT_FINANCIERA,
          b.CODIGO_TIPO_CLI,
          b.saldo_encajec,
          ln_valor,
          b.sucursal_socio,
          ld_fecha
        );
        begin
          select cuen_numero_cuenta
          into ln_cuenta 
          from CAPTA_CUENTAS_AH_PIGNORADO
          where CUEN_NUMERO_CUENTA=b.CUEN_NUMERO_CUENTA
          and CODIGO_PRODUCTO=b.CODIGO_PRODUCTO
          and CODIGO_MONEDA =b.CODIGO_MONEDA
          and CODIGO_ACT_FINANCIERA = b.CODIGO_ACT_FINANCIERA
          and CODIGO_TIPO_CLI = b.CODIGO_TIPO_CLI;
          
          update CAPTA_CUENTAS_AH_PIGNORADO
          set CUE_VALPIG=CUE_VALPIG + ln_valor
          where CUEN_NUMERO_CUENTA=b.CUEN_NUMERO_CUENTA
          and CODIGO_PRODUCTO=b.CODIGO_PRODUCTO
          and CODIGO_MONEDA =b.CODIGO_MONEDA
          and CODIGO_ACT_FINANCIERA = b.CODIGO_ACT_FINANCIERA
          and CODIGO_TIPO_CLI = b.CODIGO_TIPO_CLI;        
        exception when others then
          insert into CAPTA_CUENTAS_AH_PIGNORADO values(
            b.CODIGO_PRODUCTO,
            b.CODIGO_MONEDA,
            b.CUEN_NUMERO_CUENTA,
            b.CODIGO_ACT_FINANCIERA,
            b.CODIGO_TIPO_CLI,
            ln_valor,
            1          
          );
        end;
        
        PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( 657, --ESTO ES EL CODIGO_TRANSACCION
                                1,
                                t.codigo_producto,
                                t.codigo_moneda,
                                1,
                                1,--Este es el codigo_concepto
                                b.sucursal_socio,
                                1,--Este es el codigo_empresa
                                3,--codigo_usuario
                                b.CUEN_NUMERO_CUENTA,
                                ln_valor,
                                185,
                                Pv_CodigoError  );
        if Pv_CodigoError is not null then
          Pv_CodigoError := b.CUEN_NUMERO_CUENTA ||  Pv_CodigoError;
          rollback;
          insert into PROCESOS_DIARIOS_ERRORES values('P_INTPIG','Prov Int cuentas pignoradas',Pv_CodigoError,sysdate);
          commit;
          return;
        end if;
      end loop;
    end loop;
    Pv_CodigoError:=null;
    insert into PROCESOS_DIARIOS_EXITO values('P_INTPIG','Prov Int cuentas pignoradas Ok',sysdate);
  exception when others then
    Pv_CodigoError:=SQLERRM;
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_INTPIG','Prov Int cuentas pignoradas',Pv_CodigoError,sysdate);
    commit;
  /*
  set serveroutput on 
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.P_INTPIG ( e );
    dbms_output.put_line(e);
  end;
  */
  end P_INTPIG;
  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CONTAB_PROV_PRES (pd_fecha in date,Pv_CodigoError out varchar2)
  IS
      pn_total number(18,6);
      pn_vigente number(18,6);
      pn_no_devenga number(18,6);
      pn_castigado number(18,6);
      Lv_CodigoError varchar2(500):=null;
      ln_provnor number;
      ln_prov_no_deven number;

      --mod. el 24/08/2016 M.V.
      ln_transa_vigente     number;
      ln_transa_no_devenga  number;


  begin
  --Elimino los datos de la tabla temporal
      delete from CRED_CONTAB_PROVISION_CREDITO;
  --Coloco los interes calculados para esa fecha
      insert into CRED_CONTAB_PROVISION_CREDITO
      select i.Numero_Credito,
      i.ORDEN,
      i.Valor,
      estado_cartera,
      p.codigo_sucursal,
      fecha_cuota as fecha,
      g.dias_declara_vencido,
      p.codigo_producto,
      FECHA_CUOTA,G.CODIGO_GRUPO
      from CRED_INTERES_CREDITOS i,CRED_CREDITOS p,CRED_GRUPO_SEGMENTOS_CREDITO g
      where p.numero_credito=i.numero_credito
      and p.codigo_grupo=g.codigo_grupo
      and trunc(i.fecha_calculo)=trunc(pd_fecha);

  --Coloco 'V' el estado a la cuotas vecidas
  --    update contab_proviciones set estado='V'
  --    where numero_credito
  --   in
  --    (
  --      select numero_credito
  --      from contab_proviciones
  --      where trunc(fecha+dias_declara_vencido)<trunc(pd_fecha)
  --    );

   --  Genera tabla historica de los datos que son contabilizados de la reclasificacion de interes
       insert into CRED_RECLASIFICA_INTERES_CRED
       select numero_credito, orden, valor, estado_cartera, codigo_sucursal, fecha, dias_declara_vencido, codigo_producto, fecha_cuota,
       pd_fecha,codigo_grupo 
       from CRED_CONTAB_PROVISION_CREDITO;
  --Realizo las contabilizaciones
    for s in (select codigo_sucursal 
              from sifv_sucursales 
              where codigo_sucursal<>0 
              order by codigo_sucursal
    ) loop
      for gp in(select codigo_grupo,descripcion_grupo 
                from CRED_GRUPO_SEGMENTOS_CREDITO 
                ORDER BY CODIGO_GRUPO
      ) loop

        select
        sum(p.VALOR) TOTAL,
        sum(DECODE(p.Estado_CARTERA,'I',p.VALOR,0)) VIGENTE,
        sum(DECODE(p.Estado_CARTERA,'D',p.VALOR,0)) NO_DEVENGA,
        sum(DECODE(p.Estado_Cartera,'S',p.VALOR,0)) CATIGADO
        into pn_total,pn_vigente,pn_no_devenga,pn_castigado
        from CRED_CONTAB_PROVISION_CREDITO p,CRED_CREDITOS c
        where p.numero_credito=c.numero_credito
        and p.codigo_sucursal=s.codigo_sucursal
        and c.CODIGO_GRUPO=gp.codigo_grupo;

        if nvl(pn_total,0) >0 then
            --obtengo el proceso que corresponde a la provision de interes de cartera vigente
            begin
                SELECT codigo_proc_contable, codigo_transaccion
                into ln_provnor, ln_transa_vigente
                FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=1  -- este parametro es fijo y corresponde a la contabilizacion de provisiones de interes de credito
                and codigo_relacion=1
                and codigo_grupo=gp.codigo_grupo;
            exception when others then
                Pv_CodigoError := 'No existe cofigurado la relacion del proceso de provision de cartera vigente en la tabla CRED_RELA_PROCESOS_CARTERA' || ' Grupo Conta: '|| gp.codigo_grupo ;
                return;
            end;

            --obtengo el proceso que corresponde a la provision de interes de cartera que no devenga
            begin
                SELECT codigo_proc_contable, codigo_transaccion
                into ln_prov_no_deven, ln_transa_no_devenga
                FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=1  -- este parametro es fijo y corresponde a la contabilizacion de provisiones de interes de credito
                and codigo_relacion=2
                and codigo_grupo=gp.codigo_grupo;
            exception when others then
                Pv_CodigoError := 'No existe cofigurado la relacion del proceso de provision de cartera que no devenga en la tabla CRED_RELA_PROCESOS_CARTERA' || ' Grupo Conta: '|| gp.codigo_grupo ;
                return;
            end;




              if nvl(pn_vigente,0)>0 then --Contabilizo el valor pendiente
                      PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( ln_transa_vigente,--TRANSACCION
                                                              5,--ACTIVIDAD FIN
                                                              0,--PRODUCTO
                                                              1, --Codigo moneda
                                                              0,--TIPO CLIENTE
                                                              1,--CONCEPTO
                                                              s.codigo_sucursal,
                                                              1,--codigo empresa
                                                              3,--usuario
                                                              ln_transa_vigente,--codigo transaccion
                                                              pn_vigente,--VALOR
                                                              ln_provnor,--proceso contable
                                                              Lv_CodigoError  );
                  if Lv_CodigoError is not null then
                      Pv_CodigoError := Lv_CodigoError;
                      rollback;
                      insert into PROCESOS_DIARIOS_ERRORES values('P_CONTAB_PROV_PRES','Contabilizacion de Provision de Prestamos..',Pv_CodigoError,sysdate);
                      commit;
                      return;
                  end if;
              end if;

              if nvl(pn_no_devenga,0)>0 then --contabilizo lo vencido en el periodo actual
                      PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( ln_transa_no_devenga,--TRANSACCION
                                                              5,--ACTIVIDAD FIN
                                                              0,--PRODUCTO
                                                              1, --Codigo moneda
                                                              0,--TIPO CLIENTE
                                                              1,--CONCEPTO
                                                              s.codigo_sucursal,
                                                              1,--codigo empresa
                                                              3,--usuario
                                                              ln_transa_no_devenga,--codigo transaccion
                                                              pn_no_devenga,--VALOR
                                                              ln_prov_no_deven,--proceso contable
                                                              Lv_CodigoError  );
                  if Lv_CodigoError is not null then
                     Pv_CodigoError := Lv_CodigoError;
                     rollback;
                     insert into PROCESOS_DIARIOS_ERRORES values('P_CONTAB_PROV_PRES','Contabilizacion de Provision de Prestamos..',Pv_CodigoError,sysdate);
                     commit;
                     return;
                  end if;
              end if;

              if nvl(pn_castigado,0)>0 then
                     -- por pedido de Maria Eugenia Leon se provisiona en las mismas cuentas como
                     -- si fuera interes por no devenga
                    
                      PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA (ln_transa_no_devenga,--TRANSACCION
                                                              5,--ACTIVIDAD FIN
                                                              0,--PRODUCTO
                                                              1, --Codigo moneda
                                                              0,--TIPO CLIENTE
                                                              1,--CONCEPTO
                                                              s.codigo_sucursal,
                                                              1,--codigo empresa
                                                              3,--usuario
                                                              ln_transa_no_devenga,--transaccion
                                                              pn_castigado,--VALOR
                                                              ln_prov_no_deven,--proceso contable
                                                              Lv_CodigoError);
                                                              

                  if Lv_CodigoError is not null then
                     Pv_CodigoError := Lv_CodigoError;
                     rollback;
                     insert into PROCESOS_DIARIOS_ERRORES values('P_CONTAB_PROV_PRES','Contabilizacion de Provision de Prestamos..',Pv_CodigoError,sysdate);
                     commit;
                     return;
                  end if;

              end if;

        end if; --total provision <>0

      end loop;  -- grupos contables
    end loop;  --sucursales
    insert into PROCESOS_DIARIOS_EXITO values('p_contab_prov_pres','Contabilizacion de provicion de intereses Ok.',sysdate);
  exception when others then
    Pv_CodigoError := 'Gen ' || SQLERRM;
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_CONTAB_PROV_PRES','Contabilizacion de Provision de Prestamos..',Pv_CodigoError,sysdate);
    commit;
  /*
  set serveroutput on
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.p_contab_prov_pres ( SYSDATE,e );
    dbms_output.put_line(e);
  end;
  */
  end P_CONTAB_PROV_PRES;

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CONTAB_PROV_MORA (pd_fecha       in date,
                                Pv_CodigoError out varchar2)
  IS
      Ln_proceso_contable      number:=0;
      Ln_codigo_transaccion    number:=0;

  begin
      --
      for mora in (
          select codigo_sucursal, codigo_grupo, sum(round(valor,2)) total  from (
          select 
          (select codigo_sucursal from cred_creditos where numero_credito=gc.numero_credito) codigo_sucursal,
          gc.codigo_grupo, valor  
          from cred_calculo_gestion_cobro gc
          WHERE TRUNC(FECHA_CALCULO)=TRUNC(SYSDATE)
          ) GROUP BY codigo_sucursal, CODIGO_GRUPO    
          order by codigo_sucursal
      ) loop
        if nvl(mora.total,0) >0 then
            --obtengo el proceso que corresponde a la provision de interes de cartera con mora
            begin
                SELECT codigo_proc_contable, codigo_transaccion
                into Ln_proceso_contable, Ln_codigo_transaccion
                FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=1  -- este parametro es fijo y corresponde a la contabilizacion de provisiones de interes de credito
                and codigo_relacion=4 --MORA
                and codigo_grupo=mora.codigo_grupo;
            exception when others then
                Pv_CodigoError := 'No existe cofigurado la relacion del proceso en CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=1 y codigo_relacion=4 ' || ' Grupo Conta: '|| mora.codigo_grupo;
                rollback;
                return;
            end;

            --- contabiliza proceso
            begin
                -- Call the procedure
                p_contabiliza_proceso(1, --pn_codigo_empresa,
                                      6, --pn_codigo_act_financiera,
                                      0, --pn_codigo_producto,
                                      1, --pn_codigo_moneda,
                                      3, --pn_codigo_usuario,
                                      Ln_proceso_contable,
                                      Ln_codigo_transaccion,
                                      0, --pn_codigo_concepto,
                                      mora.codigo_sucursal, --codigo_sucursal_conta
                                      mora.codigo_sucursal, --codigo_suc_ofi_elabora
                                      mora.codigo_sucursal, --codigo_suc_ofi_pert_socio
                                      pd_fecha,
                                      mora.codigo_grupo, --pn_codigo_movimiento,
                                      Ln_proceso_contable, --pn_codigo_rubro,
                                      mora.total, --pn_valor_contabiliza,
                                      Pv_CodigoError);
                if Pv_CodigoError is not null then 
                   Pv_CodigoError:='Error.. ' || Pv_CodigoError;
                   rollback;
                   return;
                end if;
            exception when others then
                Pv_CodigoError:='-PK_PROCESOS_AUTOMATICOS.P_CONTAB_PROV_MORA- Error al contabilizar ..' || sqlerrm;
                rollback;
            end; 
        end if; --nvl(mora.total,0) >0
      end loop;
      insert into PROCESOS_DIARIOS_EXITO values('P_CONTAB_PROV_MORA','Contabilizacion de provision de Mora Ok.',sysdate);
      commit;
      
  exception when others then
      Pv_CodigoError := 'Error General ' || SQLERRM;
      rollback;
      insert into PROCESOS_DIARIOS_ERRORES values('P_CONTAB_PROV_MORA','Contabilizacion de Provision de Mora ..',Pv_CodigoError,sysdate);
      commit;
  end P_CONTAB_PROV_MORA;

  --===================================================================================================
  --===================================================================================================
   PROCEDURE P_REGISTRA_PROVISION_CERTDEP (PN_CODIGO_EMPRESA IN NUMBER,
                                           LV_FECHA IN DATE,
                                           PV_CODIGO_ERROR   OUT VARCHAR2) 
   IS
   LN_INTERES_DIARIO  NUMBER;
   LN_CODIGO_PLAZO    NUMBER:=NULL; 
   LN_PRIMER_REGISTRO NUMBER;
   LV_CEDULA          VARCHAR2(13);
   LN_SUCURSALSOCIO   NUMBER;
   LN_CODIGOAGENCIA   NUMBER;  
--   LN_CODIGO_TRANSACCION NUMBER;
 --  LN_CODIGO_CONCEPTO NUMBER;
   LN_CODIGOSUCURSAL  NUMBER;
   --LN_NUMEROTRX           Number;
   --LV_CUENTA_CREDITO  VARCHAR2(30);
--   LV_CUENTA_DEBITO   VARCHAR2(30);
   LN_DIA_INTERES     NUMBER;

   BEGIN
        FOR C IN (SELECT A.CODIGO_PLAZO, A.CODIGO_ACT_FINANCIERA, A.CODIGO_TIPO_CLI, A.CODIGO_PRODUCTO, 
                  A.CODIGO_TRANSA_ACRED, A.CONCEPTO_TRANSA_ACRED, A.CODIGO_MONEDA, A.CAPITAL,
                  A.TASA_INTERES, A.DIASPLAZO, A.INTERES, A.TOTAL, A.FECHA_CAPTACION, A.FECHA_VENCIMIENTO,
                  A.FORMA_LIQUIDACION, A.CODIGO_SOCIO, B.CUEN_NUMERO_CUENTA, B.ACREDITA, A.BASE_CALCULO
                  FROM CAPTA_CERTIFICADOS_DEPOSITO A, CAPTA_CUENTAS_CERT_DEPOSITO B
                  WHERE A.CODIGO_PLAZO = B.CODIGO_PLAZO
                  AND   A.ESTADO in ('P','T')
                  AND   A.CODIGO_ACT_FINANCIERA=3
                  AND   A.CODIGO_PRODUCTO=2
                  AND   B.ACREDITA=1
                   ORDER BY CODIGO_PLAZO) 
        LOOP
          ln_codigo_plazo:=c.codigo_plazo;
          Ln_dia_interes := 1;  
          Ln_Interes_diario := c.capital * (c.tasa_interes / 100) / c.base_calculo * Ln_dia_interes;
          BEGIN
               SELECT codigo_plazo
               INTO ln_codigo_plazo
               FROM CAPTA_PROVISION_INT_CERTDEP
               WHERE codigo_plazo=c.codigo_plazo
               AND codigo_empresa=pn_codigo_empresa;
          EXCEPTION WHEN OTHERS THEN
                LN_PRIMER_REGISTRO:=1;                          
          END;               
          BEGIN

          /*                                                       
              SELECT MCLI_NUMERO_ID, CODIGO_SUCURSAL, CODIGO_AGENCIA
              INTO    lv_Cedula,  ln_SucursalSocio, ln_CodigoAgencia
              FROM   SOCIOS_CLIENTES_CUENTAS
              WHERE  codigo_socio   = c.codigo_socio
              AND    codigo_empresa = pn_codigo_empresa
              AND    rownum         = 1;
           */
              select p.numero_identificacion MCLI_NUMERO_ID,
              (SELECT ss.CODIGO_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.codigo_persona)) ss)  CODIGO_SUCURSAL, 
              1 CODIGO_AGENCIA
              into    lv_Cedula,  ln_SucursalSocio, ln_CodigoAgencia
              from  capta_cuentas_socios cs
              inner join vimacoop.pers_personas p on p.codigo_persona=cs.codigo_socio 
              where  codigo_socio   = c.codigo_socio
              and    codigo_empresa = pn_codigo_empresa
              and    rownum         = 1;

         EXCEPTION WHEN OTHERS THEN
             ROLLBACK;
             INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_REGISTRA_PROVISION_CERTDEP',' No existen datos del socio ' ||c.codigo_socio,LV_FECHA );                     
             Pv_Codigo_Error := 'No existen datos del socio ' || c.codigo_socio;               
             COMMIT;
             RETURN;
         END;   
         Ln_CodigoSucursal := Ln_SucursalSocio;
         IF c.cuen_numero_cuenta IS NOT NULL THEN
                IF ln_primer_registro=1 THEN
                    BEGIN
                       INSERT INTO CAPTA_PROVISION_INT_CERTDEP VALUES (pn_codigo_empresa,
                                                                     c.codigo_plazo,
                                                                     Ln_Interes_diario,
                                                                     LV_FECHA);
                    EXCEPTION
                    WHEN OTHERS THEN                     
                       ROLLBACK;
                       INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_REGISTRA_PROVISION_CERTDEP','No se registro la cabecera de la provision de interes a plazo fijo ' ||c.codigo_socio,LV_FECHA );                     
                       Pv_Codigo_Error := 'No se registro la provision de interes de plazo fijo' || c.codigo_plazo || ' Err: ' || sqlerrm;               
                       COMMIT;
                       RETURN;
                    END;
                    BEGIN
                       INSERT INTO CAPTA_PROVISION_DET_CERTDEP values (pn_codigo_empresa,
                                                                         c.codigo_plazo,
                                                                         Ln_Interes_diario,
                                                                         trunc(LV_FECHA));
                    EXCEPTION
                    WHEN OTHERS THEN
                       ROLLBACK;
                       INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_REGISTRA_PROVISION_CERTDEP','No se registro el detalle de la provision de interes a plazo fijo  ' ||c.codigo_socio,LV_FECHA );                     
                       Pv_Codigo_Error := 'No existen datos del socio ' || sqlerrm;               
                       COMMIT;
                       RETURN;                
                    END;
                ELSE
                    BEGIN
                      INSERT INTO CAPTA_PROVISION_DET_CERTDEP VALUES (pn_codigo_empresa,
                                                                          c.codigo_plazo,
                                                                         Ln_Interes_diario,
                                                                         trunc(LV_FECHA));
                    EXCEPTION
                    WHEN OTHERS THEN
                       ROLLBACK;
                       INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_REGISTRA_PROVISION_CERTDEP','No se pudo registrar el detalle de la provision' ||c.codigo_socio,LV_FECHA );                     
                       Pv_Codigo_Error := 'No se pudo registrar el detalle de la provision ' || sqlerrm;               
                       COMMIT;
                       RETURN;                                      
                    END;
                    BEGIN
                        UPDATE CAPTA_PROVISION_INT_CERTDEP 
                        SET PROVISION_TOTAL=PROVISION_TOTAL+Ln_Interes_diario,FECHA_PROVISION=LV_FECHA
                        WHERE codigo_plazo=c.codigo_plazo;
                    EXCEPTION
                    WHEN OTHERS THEN
                       ROLLBACK;
                       INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_REGISTRA_PROVISION_CERTDEP','No se pudo actualizar la provision del certificado de deposito' ||c.codigo_socio,LV_FECHA );                     
                       COMMIT;
                       Pv_Codigo_Error := 'No se pudo actualizar la provision ' || sqlerrm;               
                       RETURN;                                                               
                    END;
                END IF;                                                                                                    
         ELSE
             ROLLBACK;
             Pv_Codigo_Error := ' No genero provision..No existe cuenta para Trasferencia';               
             INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_REGISTRA_PROVISION_CERTDEP',' No genero provision..No existe cuenta para Trasferencia' ,LV_FECHA);                     
             COMMIT;
             RETURN;            
         END IF;
       END LOOP;
       INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_REGISTRA_PROVISION_CERTDEP',' Conluyo satisfactoriamente provision de certificados de deposito' ,LV_FECHA);                     
  EXCEPTION 
  WHEN OTHERS THEN
       ROLLBACK;
       PV_Codigo_Error := 'Atencion. Error '||sqlerrm;               
       INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_REGISTRA_PROVISION_CERTDEP',' No genero provision de interes de certificados de deposito Nro: ' || ln_codigo_plazo ,LV_FECHA);                     
       RETURN;
  /*
  set serveroutput on
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.P_REGISTRA_PROVISION_CERTDEP ( 1,e );
    dbms_output.put_line(e);
  end;
  */  
  END P_REGISTRA_PROVISION_CERTDEP;   


  --===================================================================================================
 PROCEDURE P_ACREDITA_INT_MENSUAL_CERTDEP(PN_CODIGO_EMPRESA IN NUMBER,
                                           LV_FECHA IN DATE,
                                           PV_CODIGO_ERROR OUT VARCHAR2) 
  IS                                        
            ln_interes_mensual              NUMBER;
            ln_retencion_mensual            NUMBER;
            ln_total                        NUMBER;
            lv_cliente_cedula               VARCHAR2(13);
            ln_sucursal_socio               NUMBER;
            ln_numero_trx                   NUMBER;
            lv_error_transaccion            VARCHAR2(30);
            ln_nro_pago                     NUMBER;
            ln_tran_interes                 NUMBER; 
            ln_concep_interes               NUMBER;
            ln_tran_ret_int_1               number; 
            ln_concep_ret_int_1             number;   
            ln_tran_ret_int_2               number; 
            ln_concep_ret_int_2             number;  
            ln_num_cuotas                   number:=0; 
            ln_tasa_capitaliza              number:=0;
            ln_valor_capitaliza             number:=0;
            ln_total_capitaliza             number:=0;
            ln_tran_capitaliza              number:=0; 
            ln_concep_capitaliza            number:=0;
            ln_cuenta_certificados          number:=0;
            ln_cuenta_acredita_int          number:=0;
            ln_codigo_socio                 number:=0;
            Lv_tipo_cuenta                  varchar2(4);
            ln_codigo_repre                 number:=0;
            ln_sucursal_socio_rep           NUMBER:=0;
          


    
  BEGIN
       FOR C IN (SELECT pf.codigo_plazo,pf.capital,pf.tasa_interes,pf.interes_mensual,
                  pf.interes,--cu.cuen_numero_cuenta,
                  pf.codigo_socio,pf.fecha_captacion,pf.diasplazo,tiene_retencion,
                  (trunc(LV_FECHA)-trunc(fecha_captacion)),PORCENTAJE_IMPUESTO_RENTA, --(NVL(rg.nro_pago,0)+1) nro_pago,
                  pf.base_calculo, cu.codigo_producto,nvl(tasa_capitaliza,0) tasa_capitaliza, valor_capitaliza,
                  pf.clase_poliza
                  FROM CAPTA_CERTIFICADOS_DEPOSITO pf,CAPTA_CUENTAS_CERT_DEPOSITO cu --registra_pago_interes rg,
                  WHERE pf.codigo_empresa=pn_codigo_empresa
                  AND pf.codigo_act_financiera=3
                  AND pf.codigo_producto=2
                  AND pf.forma_pago_interes='ME'
                  AND pf.estado IN ('P','T')
                  --AND rg.codigo_plazo(+)=pf.codigo_plazo
                  AND pf.fecha_vencimiento>LV_FECHA
                  AND cu.codigo_plazo=pf.codigo_plazo
                  AND cu.acredita=1
                  --AND CU.CODIGO_PLAZO=681
                  AND mod((trunc(LV_FECHA)-trunc(fecha_captacion)),30)=0
                 )
      LOOP
        IF C.clase_poliza='N' then
          --obtiene el codigo y cuenta del socio a quien pertenece la poliza
          BEGIN
               /*antes del 4/02/2021
               SELECT mcli_numero_id,codigo_sucursal
               INTO lv_cliente_cedula,ln_Sucursal_Socio
               FROM SOCIOS
               WHERE codigo_socio=c.codigo_socio;      
               */
               SELECT s.codigo_persona,s.numero_identificacion,
               (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(s.codigo_persona)) ss) codigo_sucursal,
               cc.cuen_numero_cuenta,
               cu.COD_MENOR_EDAD
               
               INTO ln_codigo_socio, lv_cliente_cedula,ln_Sucursal_Socio, ln_cuenta_acredita_int,ln_codigo_repre
               
               FROM VIMACOOP.PERS_PERSONAS S, CAPTA_CUENTAS_CERT_DEPOSITO CC,
               capta_cuentas_socios cu
               WHERE codigo_plazo=c.codigo_plazo -- 26627-- codigo_socio=20085; 
               and s.codigo_persona=cu.codigo_socio
               and cu.cuen_numero_cuenta=cc.cuen_numero_cuenta
               and cc.codigo_producto=1 --ahorros
               and cu.codigo_producto=cc.codigo_producto
               and cu.codigo_estado not in (2);                                         
          EXCEPTION 
          WHEN OTHERS THEN
            PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
            ROLLBACK;
            INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha encontrado los datos del socio para la acreditacion del interes mensual' || c.CODIGO_PLAZO,LV_FECHA);
            COMMIT;
            return;                          
          END; 
                  
          --01/02/2021 calcula el valor de capitalizaci?n para certificados de aportaci?n.

          
          if c.tasa_capitaliza<=0 then  --si son polizas nuevas hace la capitalizacion.
              ln_total_capitaliza:=0;  
              ln_valor_capitaliza:=0;          
          else
              ln_tasa_capitaliza:=c.tasa_capitaliza;
              
              select count(orden_cuota)
              into ln_num_cuotas 
              FROM CAPTA_TABLA_PLAZOFIJO 
              where codigo_plazo=c.codigo_plazo;
              
              if ln_num_cuotas>0 then 
                 ln_total_capitaliza:=round((c.capital*(ln_tasa_capitaliza/100/c.base_calculo)*c.diasplazo),2);
                 ln_valor_capitaliza:=round(ln_total_capitaliza/ln_num_cuotas,2);
              end if;
              
              begin --obtiene transaccion de vencimiento de intereses
                  SELECT codigo_transaccion, codigo_concepto 
                  into ln_tran_capitaliza, ln_concep_capitaliza
                  FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                  where codigo_producto=2
                  and id_transa=23; 
                                  
              exception when others then
                  PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_ACREDITA_INT_MENSUAL_CERTDEP- No existe configrado el tipo de transaccion para Acreditar Interes a Cert. Aportacion.. ' || sqlerrm;
                  return;
              end;     
              
              --obtiene el n?mero de cuenta de certificados de aportaci?n
              begin
                  select cuen_numero_cuenta
                  into ln_cuenta_certificados
                  from capta_cuentas_socios
                  where codigo_socio=ln_codigo_socio
                  and codigo_producto=2
                  and codigo_estado not in (2);
              exception 
                 WHEN NO_DATA_FOUND THEN
  
                 SELECT CUEN_NUMERO_CUENTA
                 INTO ln_cuenta_certificados
                 FROM capta_cuentas_socios
                 where codigo_socio=ln_codigo_repre
                 and codigo_producto=2
                 and codigo_estado not in (2);
                 
                 SELECT 
                  (SELECT ss.codigo_agencia FROM 
                   table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(ln_codigo_repre)) ss)
                   codigo_sucursal
                   INTO ln_sucursal_socio_rep
                  FROM DUAL ;
                  
                when others then
                
                  PV_CODIGO_ERROR:='No se puede encontrar la cuenta de certificados del socio Nro: ' || ln_codigo_socio; 
                  rollback;
                  INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP',PV_CODIGO_ERROR,LV_FECHA);
                  COMMIT;                  
                  return;                  
              end;
                     
              BEGIN
                  PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                      1,
                                                      1,
                                                      2, --codigo_producto,
                                                      1,
                                                      ln_concep_capitaliza,
                                                      ln_cuenta_certificados,
                                                      lv_cliente_cedula,
                                                      ln_tran_capitaliza,
                                                      c.codigo_plazo,
                                                      ln_valor_capitaliza,
                                                      0,
                                                      'Capitalizaci?n Plazo Fijo Nro: ' || c.codigo_plazo,
                                                      case when nvl(ln_sucursal_socio_rep,0) =0 then
                                                        ln_sucursal_socio
                                                      else ln_sucursal_socio_rep end  ,
                                                      1,
                                                      'Proceso Automatico',
                                                      3,
                                                      case when nvl(ln_sucursal_socio_rep,0) =0 then
                                                        ln_sucursal_socio
                                                      else ln_sucursal_socio_rep end,
                                                      null, --cuenta contable que mod. en transa
                                                      Ln_numero_trx,
                                                      lv_error_transaccion);                                                        
              EXCEPTION WHEN OTHERS THEN
                        ROLLBACK;
                        PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
                        INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha podido registrar capitalizacion a certificados de plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                        COMMIT;
                        return;                     
              END;
          end if; --c.tasa_capitaliza<=0      
          --fin 01/02/2021
          
          ln_interes_mensual:=round((c.capital*(c.tasa_interes/100/c.base_calculo)*30),2);
          --SIEMPRE TIENE RETENCION CUANDO ES LA FORMA DE PAGO MENSUAL
          if c.tiene_retencion='S' then
             ln_retencion_mensual:=round((ln_interes_mensual*round(c.PORCENTAJE_IMPUESTO_RENTA/100,2)),2);
          else
            ln_retencion_mensual:=0;
          end if;  
          ln_total:=ln_interes_mensual-ln_retencion_mensual;  

    

          --mod. el 8/08/2018 mv.
          begin --obtiene transaccion de vencimiento de intereses
              SELECT codigo_transaccion, codigo_concepto 
              into ln_tran_interes, ln_concep_interes
              FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
              where codigo_producto=c.codigo_producto
              and id_transa=15; --1=vencimientos de interes
                              
          exception when others then
              PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_ACREDITA_INT_MENSUAL_CERTDEP- No existe configrado el tipo de transaccion para pagar Interes de Certificados.. ' || sqlerrm;
              return;
          end;   
               
          BEGIN
              ln_interes_mensual:=round(ln_interes_mensual-ln_valor_capitaliza,2);
              
              PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                  1,
                                                  1,
                                                  c.codigo_producto,
                                                  1,
                                                  ln_concep_interes,
                                                  ln_cuenta_acredita_int,
                                                  lv_cliente_cedula,
                                                  ln_tran_interes,
                                                  c.codigo_plazo,
                                                  ln_interes_mensual,
                                                  0,
                                                  'Acreditacion Interes Mensual',
                                                  ln_sucursal_socio,
                                                  1,
                                                  'Proceso Automatico',
                                                  3,
                                                  ln_sucursal_socio,
                                                  null, --cuenta contable que mod. en transa
                                                  Ln_numero_trx,
                                                  lv_error_transaccion);                                                        
         EXCEPTION
             WHEN OTHERS THEN
                    ROLLBACK;
                    PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
                    INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha podido registrar el interes mensual del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                    COMMIT;
                    return;                     
         END;

         BEGIN
              if ln_retencion_mensual>0 AND c.PORCENTAJE_IMPUESTO_RENTA=1 THEN

                    begin --obtiene transaccion de vencimiento de intereses
                      SELECT codigo_transaccion, codigo_concepto 
                      into ln_tran_ret_int_1, ln_concep_ret_int_1
                      FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                      where codigo_producto=c.codigo_producto
                      and id_transa=16; --16=Retencion int. 1%
                                  
                    exception when others then
                      PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_ACREDITA_INT_MENSUAL_CERTDEP- No existe configurado el tipo de transaccion para retencio Interes 1%.. ' || sqlerrm;
                      return;
                    end;              

                    PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                        1,
                                                        1,
                                                        c.codigo_producto,
                                                        1,
                                                        ln_concep_ret_int_1,
                                                        ln_cuenta_acredita_int,
                                                        lv_cliente_cedula,
                                                        ln_tran_ret_int_1,
                                                        c.codigo_plazo,
                                                        ln_retencion_mensual,
                                                        0,
                                                        'Retencion Impuesto a la Renta',
                                                        ln_sucursal_socio,
                                                        1,
                                                        'Proceso Automatico',
                                                        3,
                                                        ln_sucursal_socio,
                                                        null, --cuenta contable que mod. en transa
                                                        Ln_numero_trx,
                                                        lv_error_transaccion);                                                        
              end if;

              if ln_retencion_mensual>0 AND c.PORCENTAJE_IMPUESTO_RENTA=2 THEN
                   --mod. el 8/08/2018 mv.
                   begin --obtiene transaccion de vencimiento de intereses
                      SELECT codigo_transaccion, codigo_concepto 
                      into ln_tran_ret_int_2, ln_concep_ret_int_2
                      FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                      where codigo_producto=c.codigo_producto
                      and id_transa=17; --17=Retencion int. 2%
                                
                   exception when others then
                      PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_VENCIMIENTO_CERTIFICADOS- No existe configrado el tipo de transaccion para retencio Interes 2%.. ' || sqlerrm;
                      return;
                   end; 
                                                
                    PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                        1,
                                                        1,
                                                        c.codigo_producto,
                                                        1,
                                                        ln_concep_ret_int_2,
                                                        ln_cuenta_acredita_int,
                                                        lv_cliente_cedula,
                                                        ln_tran_ret_int_2,
                                                        c.codigo_plazo,
                                                        ln_retencion_mensual,
                                                        0,
                                                        'Retencion Impuesto a la Renta',
                                                        ln_sucursal_socio,
                                                        1,
                                                        'Proceso Automatico',
                                                        3,
                                                        ln_sucursal_socio,
                                                        null, --cuenta contable que mod. en transa
                                                        Ln_numero_trx,
                                                        lv_error_transaccion);                                                        
              end if;
         EXCEPTION
             WHEN OTHERS THEN
                    ROLLBACK;
                    PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
                    INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha podido registrar la retencion mensual del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                    COMMIT;
                    return;                     
         END;     

          BEGIN
             SELECT NVL(MAX(RG.NRO_PAGO),0)+1
             INTO ln_nro_pago
             FROM CAJA_REGISTRA_PAGO_INTERES RG,CAPTA_CERTIFICADOS_DEPOSITO PL                     
             WHERE PL.CODIGO_PLAZO=C.CODIGO_PLAZO
             AND   RG.CODIGO_PLAZO(+)=PL.CODIGO_PLAZO;


             INSERT INTO CAJA_REGISTRA_PAGO_INTERES VALUES(ln_nro_pago,
                                                           1,
                                                           c.codigo_plazo,
                                                           LV_FECHA,
                                                           round(ln_interes_mensual+ln_valor_capitaliza,2),  --6/04/2021 se suma el valor de la capitalizaci?n a ceratificados 
                                                           ln_retencion_mensual,
                                                           ln_total,
                                                           NULL,
                                                           NULL,
                                                           NULL,
                                                           NULL,
                                                           'N',
                                                           ln_valor_capitaliza,
                                                           c.clase_poliza);
         EXCEPTION
         WHEN OTHERS THEN
              ROLLBACK;
              PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
              INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha podido registrar el interes mensual del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
              COMMIT;
              return;                     
         END;                    
        ELSE            
          --================================================= 
          --================================================= 
          -- ACREDITA INTERES MENSUAL DESMATERIALIZADOS
          --================================================= 
          --================================================= 
          --obtiene el codigo y cuenta del socio a quien pertenece la poliza
          BEGIN
               SELECT s.codigo_persona,s.numero_identificacion,
               (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(c.codigo_socio)) ss) codigo_sucursal,
               cc.cuen_numero_cuenta,cu.COD_MENOR_EDAD
               INTO ln_codigo_socio, lv_cliente_cedula,ln_Sucursal_Socio, ln_cuenta_acredita_int,ln_codigo_repre
               FROM VIMACOOP.PERS_PERSONAS S, CAPTA_CUENTAS_CERT_DEPOSITO CC,
               capta_cuentas_socios cu
               WHERE codigo_plazo=c.codigo_plazo -- 26627-- codigo_socio=20085; 
               and s.codigo_persona=cu.codigo_socio
               and cu.cuen_numero_cuenta=cc.cuen_numero_cuenta
               and cc.codigo_producto=1 --ahorros
               and cu.codigo_producto=cc.codigo_producto
               and cu.codigo_estado not in (2);                                         
          EXCEPTION 
          WHEN OTHERS THEN
            PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
            ROLLBACK;
            INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha encontrado los datos del socio para la acreditacion del interes mensual' || c.CODIGO_PLAZO,LV_FECHA);
            COMMIT;
            return;                          
          END; 
          
          ln_interes_mensual:=round((c.capital*(c.tasa_interes/100/c.base_calculo)*30),2);

          --SIEMPRE TIENE RETENCION CUANDO ES LA FORMA DE PAGO MENSUAL
          if c.tiene_retencion='S' then
             ln_retencion_mensual:=round((ln_interes_mensual*round(c.PORCENTAJE_IMPUESTO_RENTA/100,2)),2);
          else
            ln_retencion_mensual:=0;
          end if;  
          
          ln_total:=ln_interes_mensual-ln_retencion_mensual;  

          ln_interes_mensual:=round(ln_interes_mensual-ln_valor_capitaliza,2);
              

          --CONTA DEL INTERES
          Begin
            if ln_interes_mensual <> 0 then

              SELECT secuencia3.nextval
              INTO   ln_numero_trx
              FROM   sys.dual;
              if ln_numero_trx = 0 then
                 PV_CODIGO_ERROR := 'Atencion. No existe registro de secuencias ...';
                 return;
              end if;

              --ingreso los valores pagados por interes
              insert into capta_certdep_desmat_pagint
              values
                (PN_CODIGO_EMPRESA, ln_codigo_socio, c.codigo_plazo, nvl(ln_interes_mensual,0), 1501, ln_numero_trx,sysdate);

                             
              --sucursal             
              PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA (1501, --ESTO ES EL CODIGO_TRANSACCION
                                                            1, --ActividadFinanciera,
                                                            1, --producto
                                                            1, --moneda
                                                            1,--TipoCliente,
                                                            1,--Este es el codigo_concepto
                                                            ln_Sucursal_Socio,
                                                            1,--Este es el codigo_empresa
                                                            3,--codigo_usuario
                                                            ln_numero_trx,
                                                            ln_interes_mensual,
                                                            1555,--ACREDITACION DE INTERES)
                                                            PV_CODIGO_ERROR  );
              if PV_CODIGO_ERROR is not null then
                PV_CODIGO_ERROR := PV_CODIGO_ERROR;
                return;
              end if;

              --administracion general
              PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA_ADMIN (1501, --ESTO ES EL CODIGO_TRANSACCION
                                                                  1, --ActividadFinanciera,
                                                                  1, --producto
                                                                  1, --moneda
                                                                  1,--TipoCliente,
                                                                  1,--Este es el codigo_concepto
                                                                  0,--Pn_CodigoSucursal donde se elabora,
                                                                  1,--Este es el codigo_empresa
                                                                  3,--codigo_usuario
                                                                  ln_numero_trx,
                                                                  ln_interes_mensual,
                                                                  1556,--ACREDITACION DE INTERES)
                                                                  ln_sucursal_socio,
                                                                  PV_CODIGO_ERROR);
              if PV_CODIGO_ERROR is not null then
                PV_CODIGO_ERROR := PV_CODIGO_ERROR;
                return;
              end if;

            end if;  
          EXCEPTION WHEN OTHERS THEN
            PV_CODIGO_ERROR := 'Error en Cont. acreditacion DPF desmaterializados' || sqlerrm;
            rollback;
            insert into PROCESOS_DIARIOS_ERRORES values('P_ACREDITA_INT_MENSUAL_CERTDEP','Error en Cont. acreditacion DPF desmaterializados..',PV_CODIGO_ERROR,sysdate);
            commit;
            return;
          END;

          BEGIN
             SELECT NVL(MAX(RG.NRO_PAGO),0)+1
             INTO ln_nro_pago
             FROM CAJA_REGISTRA_PAGO_INTERES RG,CAPTA_CERTIFICADOS_DEPOSITO PL                     
             WHERE PL.CODIGO_PLAZO=C.CODIGO_PLAZO
             AND   RG.CODIGO_PLAZO(+)=PL.CODIGO_PLAZO;

             INSERT INTO CAJA_REGISTRA_PAGO_INTERES VALUES(ln_nro_pago,
                                                           1,
                                                           c.codigo_plazo,
                                                           LV_FECHA,
                                                           round(ln_interes_mensual+ln_valor_capitaliza,2),  --6/04/2021 se suma el valor de la capitalizaci?n a ceratificados 
                                                           ln_retencion_mensual,
                                                           ln_total,
                                                           NULL,
                                                           NULL,
                                                           NULL,
                                                           NULL,
                                                           'N',
                                                           ln_valor_capitaliza,
                                                           c.clase_poliza);
          EXCEPTION WHEN OTHERS THEN
                ROLLBACK;
                PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
                INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha podido registrar el interes mensual del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                COMMIT;
                return;                     
          END;                    
        END IF;
      END LOOP;
      INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP',' Conluyo satisfactoriamente la acreditacion de interes mensual de certificados de deposito' ,LV_FECHA);
      COMMIT; 
  EXCEPTION
     WHEN OTHERS THEN
            ROLLBACK;
            PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
            INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','La acreditacion de intereses mensuales de certificados de deposito no se ha realizado correctamente',LV_FECHA);
            COMMIT;
            return;     
  /*
  set serveroutput on
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.P_ACREDITA_INT_MENSUAL_CERTDEP ( 1,e );
    dbms_output.put_line(e);
  end;
  */  
  END P_ACREDITA_INT_MENSUAL_CERTDEP; 


  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_VENCIMIENTO_CERTIFICADOS(PN_CODIGO_EMPRESA IN NUMBER,
                                        LV_FECHA IN DATE,
                                        PV_CODIGO_ERROR OUT VARCHAR2)
   IS
       ln_retencion_pagada             NUMBER:=0;
       ln_Sucursal_Socio               NUMBER:=0;
       Ln_numero_trx                   NUMBER:=0;
       ln_interes                      NUMBER:=0;
       ln_interes_Saldo                NUMBER:=0;
       ln_impuesto_renta               NUMBER:=0;
       lv_cliente_cedula               VARCHAR2(13);
       lv_error_transaccion            VARCHAR2(100):=NULL;
       ln_total                        NUMBER:=0;
       ln_nro_pago                     NUMBER;
       ln_interes_pagado               NUMBER:=0;
       LV_ES_SOCIO                     VARCHAR2(1);
       LV_ESTADO                       VARCHAR2(1);
       LN_CUEN_NUMERO_CUENTA           NUMBER;
       ln_tran_capital                 NUMBER; 
       ln_concep_capital               NUMBER;
       ln_tran_interes                 NUMBER; 
       ln_concep_interes               NUMBER;
       ln_codigo_prod_vence_poliza     number;
       ln_tran_ret_int_1               number; 
       ln_concep_ret_int_1             number;   
       ln_tran_ret_int_2               number; 
       ln_concep_ret_int_2             number;   
       --agregado el 3/02/2021
       ln_num_cuotas                   number:=0; 
       ln_tasa_capitaliza              number:=0;
       ln_valor_capitaliza             number:=0;
       ln_total_capitaliza             number:=0;
       ln_tran_capitaliza              number:=0; 
       ln_concep_capitaliza            number:=0;
       ln_cuenta_certificados          number:=0;
       ln_cuenta_acredita_int          number:=0;
       ln_codigo_socio                 number:=0;
       Lv_tipo_cuenta                  varchar2(4);
       ln_codigo_repre                 number:=0;
       ln_sucursal_socio_rep           number:=0;   
       LN_PRENCAN_PLAZO_FIJO           number:=0; 
       LN_TASA_INT_AHO_VISTA           number:=0;
       ln_int_acreditado_plazo_fijo    number:=0;
       ln_interes_x_acreditar          number:=0;

   BEGIN
               
      FOR C IN (SELECT A.CODIGO_PLAZO, A.CODIGO_ACT_FINANCIERA, A.CODIGO_TIPO_CLI, A.CODIGO_PRODUCTO,
                      A.CODIGO_TRANSA_ACRED, A.CONCEPTO_TRANSA_ACRED, A.CODIGO_MONEDA, A.CAPITAL,
                      A.TASA_INTERES, A.DIASPLAZO, A.INTERES, A.TOTAL, A.FECHA_CAPTACION, A.FECHA_VENCIMIENTO,
                      A.FORMA_LIQUIDACION, --A.CODIGO_SOCIO,
                      A.CODIGO_SUCURSAL,A.FORMA_PAGO_INTERES,A.INTERES_MENSUAL,
                      A.ESTADO,TIENE_RETENCION,PORCENTAJE_IMPUESTO_RENTA, A.BASE_CALCULO, --,B.CUEN_NUMERO_CUENTA, B.ACREDITA
                      nvl(A.tasa_capitaliza,0) tasa_capitaliza , A.valor_capitaliza,
                      a.clase_poliza
                      FROM CAPTA_CERTIFICADOS_DEPOSITO A--, CUENTAS_TRANSFIERE_PLAZO B
                      WHERE --A.CODIGO_PLAZO = B.CODIGO_PLAZO
                      A.ESTADO IN ('P','T')
                      AND trunc(a.fecha_vencimiento)=trunc(LV_FECHA) --quitar 
                      --and a.codigo_plazo=92661 --quitar
                      AND   A.CODIGO_ACT_FINANCIERA=3
                      AND   A.CODIGO_PRODUCTO=2
                      ORDER BY CODIGO_PLAZO ) 
      LOOP
                
                --==============================================
                --==============================================
                --COMIENZA VENCIMIENTO POLIZAS NORMALES
                --==============================================
                --==============================================
          if c.clase_poliza = 'N' then
                      
              --if c.codigo_plazo=63912 then 
              --  LV_ES_SOCIO:='S';
              --end if; 
              
              -- Actualiza el Plazo fijo como cancelado cuando este ha vencido.
              BEGIN
                 --  DBMS_OUTPUT.put_line('ESTADO '||C.ESTADO);
                   IF (C.ESTADO='T') THEN
                      SELECT TR.ES_SOCIO
                      INTO LV_ES_SOCIO
                      FROM CAPTA_TRANSFERENCIA_CERTDEP TR
                      WHERE TR.CODIGO_PLAZO=C.CODIGO_PLAZO and TR.ESTADO = 'V';
                   ELSE
                       LV_ES_SOCIO:='S';
                   END IF;
                   IF (LV_ES_SOCIO='S') THEN
                      LV_ESTADO:='C';
                   ELSE
                       LV_ESTADO:='V';
                   END IF;
                       
                   BEGIN
                       UPDATE CAPTA_CERTIFICADOS_DEPOSITO
                       SET    estado=LV_ESTADO
                       WHERE  trunc(fecha_vencimiento) <= to_date('2025-05-01','yyyy-mm-dd')--trunc(LV_FECHA)
                       AND    codigo_plazo      = c.codigo_plazo
                       --AND    codigo_socio      = ln_codigo_socio
                       AND    codigo_empresa    = Pn_Codigo_Empresa;
                   EXCEPTION
                   WHEN OTHERS THEN
                       ROLLBACK;
                       PV_Codigo_Error := 'Atencion. Error '||sqlerrm;
                       INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito','No cambio estado de certificado de deposito '||c.codigo_plazo,LV_FECHA);
                       COMMIT;
                       RETURN;
                   END;
                --   dbms_output.put_line(lv_estado);
                   IF (c.forma_pago_interes LIKE 'VC') THEN
                        SELECT NVL(SUM(re.retencion_imp_renta),0),NVL(SUM(re.interes_acreditado),0) --Calcula la retencion que ya se ha pagado mensualmente
                        INTO ln_retencion_pagada,ln_interes_pagado
                        FROM CAJA_REGISTRA_PAGO_INTERES re
                        WHERE re.codigo_plazo=c.codigo_plazo;

                        ln_interes:=c.interes;
                        ln_interes:=ln_interes-ln_interes_pagado;

                          if C.TIENE_RETENCION='N' then
                           ln_impuesto_renta:=0;
                        else
                           ln_impuesto_renta:=ROUND((c.interes*round(c.PORCENTAJE_IMPUESTO_RENTA/100,2)),2);
                           ln_impuesto_renta:=ln_impuesto_renta-ln_retencion_pagada;
                        end if;
                            
                   ELSIF (c.forma_pago_interes LIKE 'IA') THEN
                         ln_interes:=0;
                         ln_impuesto_renta:=0;
                   --MENSUAL      
                   ELSIF (c.forma_pago_interes LIKE 'ME') THEN
                      ln_retencion_pagada:=0;
                      ln_interes_pagado:=0;

                      SELECT SUM(re.retencion_imp_renta),SUM(re.interes_acreditado) --Calcula la retencion que ya se ha pagado mensualmente
                      INTO ln_retencion_pagada,ln_interes_pagado
                      FROM CAJA_REGISTRA_PAGO_INTERES re
                      WHERE re.codigo_plazo=c.codigo_plazo;
                         
                      IF (ln_retencion_pagada IS NULL) THEN
                         ln_retencion_pagada:=0;
                         ln_interes_pagado:=0;
                      END IF;
                      -------------------
                          
                      Ln_Interes := 0;
                      ln_impuesto_renta := 0;

                      Ln_Interes := ROUND((c.capital*(c.Tasa_Interes/100) * c.Diasplazo)/c.base_calculo,2);

                      --el saldo a acreditar del interes y para realizar el calculo de la retencion final
                      ln_interes_Saldo:= Ln_Interes-ln_interes_pagado;
                      ln_interes:=ln_interes_Saldo;
                          
                      -- calcula el saldo de la retencion
                      if C.TIENE_RETENCION='N' then
                          ln_impuesto_renta:=0;
                      else
                          ln_impuesto_renta := ROUND(NVL(Ln_Interes,0) * NVL(c.PORCENTAJE_IMPUESTO_RENTA,0) / 100,2);
                      end if;
                   END IF;
                 --  dbms_output.put_line('interes '||ln_interes);
              EXCEPTION WHEN OTHERS THEN
                ROLLBACK;
                PV_CODIGO_ERROR:='1 Ha ocurrido un error '||sqlerrm;
                INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito',' No se ha podido registrar el vencimiento del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                commit;
                return;
              END;

              BEGIN
              --AUMENTADO AQUI POR TRANSFERENCIAS A NO SOCIOS
              IF (C.ESTADO='P') THEN
                  null;
                  /*comento el 4/02/2021
                  SELECT mcli_numero_id,codigo_sucursal
                  INTO lv_cliente_cedula,ln_Sucursal_Socio
                  FROM SOCIOS
                  WHERE codigo_socio=c.codigo_socio;
                  */
              ELSIF (C.ESTADO='T') THEN
                   IF (LV_ES_SOCIO='S') THEN
                      begin 
                        SELECT DISTINCT p.numero_identificacion,(SELECT ss.CODIGO_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.codigo_persona)) ss)  CODIGO_SUCURSAL 
                        INTO lv_cliente_cedula,ln_Sucursal_Socio
                        FROM vimacoop.pers_personas p 
                        inner join CAPTA_TRANSFERENCIA_CERTDEP tr on tr.codigo_socio = p.codigo_persona
                        inner join capta_cuentas_socios cu on cu.codigo_socio=p.codigo_tipo_persona
                        where  tr.codigo_plazo=c.codigo_plazo
                        and cu.codigo_estado=1
                        and tr.estado = 'V';

                        
                      exception when others then
                        ROLLBACK;
                        PV_CODIGO_ERROR:='0 Ha ocurrido un error '||sqlerrm;
                        INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito',' error al localizar socio del  plazo fijo Nro.: ' || c.CODIGO_PLAZO ,LV_FECHA);
                        commit;  
                      end;
                          
                   ELSE
                      SELECT TC.NUM_IDENTIFICACION
                      INTO   LV_CLIENTE_CEDULA
                      FROM CAPTA_TRANSFERENCIA_CERTDEP tC
                      WHERE TC.CODIGO_PLAZO=C.CODIGO_PLAZO 
                      AND tC.estado = 'V';
                   END IF;
              END IF;
              -----============================
              IF (LV_ES_SOCIO='S') THEN
              BEGIN
                   /*antes 4/02/2021
                   begin
                     SELECT CUEN_NUMERO_CUENTA, CODIGO_PRODUCTO
                     INTO LN_CUEN_NUMERO_CUENTA, ln_codigo_prod_vence_poliza
                     FROM CAPTA_CUENTAS_CERT_DEPOSITO
                     WHERE CODIGO_PLAZO=C.CODIGO_PLAZO
                     AND ACREDITA=1;
                   exception when others then
                      PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_VENCIMIENTO_CERTIFICADOS- No existe la cuenta para acreditar el certificado de deposito.. ' || sqlerrm;
                      return;               
                   end;   
                   */
                   --obtiene el codigo y cuenta del socio a quien pertenece la poliza
                   --nuevo el 4/02/2021
                   BEGIN
                        SELECT s.codigo_persona,s.numero_identificacion,
                        (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(s.codigo_persona)) ss) codigo_sucursal,
                        cc.cuen_numero_cuenta, cc.codigo_producto, cu.cod_menor_edad
                        INTO ln_codigo_socio, lv_cliente_cedula,ln_Sucursal_Socio, LN_CUEN_NUMERO_CUENTA,ln_codigo_prod_vence_poliza,ln_codigo_repre
                        FROM VIMACOOP.PERS_PERSONAS S, CAPTA_CUENTAS_CERT_DEPOSITO CC,
                        capta_cuentas_socios cu
                        WHERE codigo_plazo=c.codigo_plazo -- 26627-- codigo_socio=20085; 
                        and s.codigo_persona=cu.codigo_socio
                        and cu.cuen_numero_cuenta=cc.cuen_numero_cuenta
                        and cc.codigo_producto=1 --ahorros
                        and cu.codigo_producto=cc.codigo_producto
                        and cu.codigo_estado not in (2);                                         
                   EXCEPTION 
                         
                       
                   WHEN OTHERS THEN
                     PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
                     ROLLBACK;
                     INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha encontrado los datos del socio para la acreditacion del interes mensual' || c.CODIGO_PLAZO,LV_FECHA);
                     COMMIT;
                     return;                          
                   END;                            
                   --fin nuevo 4/02/2021
                       
                   --mod. el 8/08/2018 mv.
                   begin 
                      SELECT codigo_transaccion, codigo_concepto 
                      into ln_tran_capital, ln_concep_capital
                      FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                      where codigo_producto=ln_codigo_prod_vence_poliza
                      and id_transa=13; --13=vencimientos capital certificados plazo
                          
                   exception when others then
                      PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_VENCIMIENTO_CERTIFICADOS- No existe configrado el tipo de transaccion para vencimiento de Certificados.. ' || sqlerrm;
                      return;
                   end;
                       
                             PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                          1,
                                                          1,
                                                          ln_codigo_prod_vence_poliza,
                                                          1,
                                                          ln_concep_capital, --cod concepto acred. capital
                                                          LN_CUEN_NUMERO_CUENTA,
                                                          --c.cuen_numero_cuenta,
                                                          lv_cliente_cedula,
                                                          ln_tran_capital, --transaccion de acred. de capital
                                                          c.codigo_plazo,
                                                          c.capital,
                                                          0,
                                                          'Vencimiento de Certificado de Deposito (Capital) #: '||c.codigo_plazo,
                                                          ln_sucursal_socio,
                                                          1,
                                                          'Proceso Automatico',
                                                          3, 
                                                          ln_sucursal_socio,
                                                          null, --cuenta contable que mod. en transa
                                                          Ln_numero_trx,
                                                          lv_error_transaccion);
                         EXCEPTION
                         WHEN OTHERS THEN
                              ROLLBACK;
                              PV_CODIGO_ERROR:='2 Ha ocurrido un error '||sqlerrm;
                              INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito','No se ha podido registrar la transaccion del vencimiento del plazo fijo Nro.: xx' || c.CODIGO_PLAZO,LV_FECHA);
                              COMMIT;
                              return;
                         END;
                         IF lv_error_transaccion IS NOT NULL THEN
                            ROLLBACK;
                            PV_CODIGO_ERROR:='3 Ha ocurrido un error '||sqlerrm;
                            INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito','No se ha podido registrar la transaccion del vencimiento del plazo fijo Nro.: p1' || c.CODIGO_PLAZO,LV_FECHA);
                            COMMIT;
                            return;
                         END IF;
                         BEGIN
                             --mod. el 8/08/2018 mv.
                             begin --obtiene transaccion de vencimiento de intereses
                                SELECT codigo_transaccion, codigo_concepto 
                                into ln_tran_interes, ln_concep_interes
                                FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                                where codigo_producto=ln_codigo_prod_vence_poliza
                                and id_transa=15; --1=vencimientos de interes
                                    
                             exception when others then
                                PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_VENCIMIENTO_CERTIFICADOS- No existe configrado el tipo de transaccion para pagar Interes de Certificados.. ' || sqlerrm;
                                return;
                             end;   
                                                   
                             IF ln_interes>0 then
                                 if c.tasa_capitaliza<=0 then  --si la tasa es mayor a 0 hace la capitalizacion.
                                     ln_total_capitaliza:=0;  
                                     ln_valor_capitaliza:=0;          
                                 else    
                                     --mod. 3/02/2021
                                     --01/02/2021 calcula el valor de capitalizaci?n para certificados de aportaci?n.
                                     ln_tasa_capitaliza:=c.tasa_capitaliza;
                                         
                                     select count(orden_cuota)
                                     into ln_num_cuotas 
                                     FROM CAPTA_TABLA_PLAZOFIJO 
                                     where codigo_plazo=c.codigo_plazo;
                                         
                                     if ln_num_cuotas>0 then 
                                        ln_total_capitaliza:=round((c.capital*(ln_tasa_capitaliza/100/c.base_calculo)*c.diasplazo),2);
                                        ln_valor_capitaliza:=round(ln_total_capitaliza/ln_num_cuotas,2);
                                     end if;
                                         
                                     begin --obtiene transaccion de vencimiento de intereses
                                         SELECT codigo_transaccion, codigo_concepto 
                                         into ln_tran_capitaliza, ln_concep_capitaliza
                                         FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                                         where codigo_producto=c.codigo_producto
                                         and id_transa=23; 
                                                             
                                     exception when others then
                                         PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_ACREDITA_INT_MENSUAL_CERTDEP- No existe configrado el tipo de transaccion para Acreditar Interes a Cert. Aportacion.. ' || sqlerrm;
                                         return;
                                     end;  
                                           
                                     --obtiene la cuenta de certificados del socio
                                     begin
                                       SELECT CUEN_NUMERO_CUENTA
                                       INTO ln_cuenta_certificados
                                       FROM capta_cuentas_socios
                                       where codigo_socio=ln_codigo_socio
                                       and codigo_producto=2
                                       and codigo_estado not in (2);
                                     exception WHEN NO_DATA_FOUND THEN
                                         SELECT CUEN_NUMERO_CUENTA
                                         INTO ln_cuenta_certificados
                                         FROM capta_cuentas_socios
                                         where codigo_socio=ln_codigo_repre
                                         and codigo_producto=2
                                         and codigo_estado not in (2);
                                         
                                        SELECT 
                                        (SELECT ss.codigo_agencia FROM 
                                         table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(ln_codigo_repre)) ss)
                                         codigo_sucursal
                                         INTO ln_sucursal_socio_rep
                                         FROM DUAL ; 
                                      
                                       when others then
                                        PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_VENCIMIENTO_CERTIFICADOS- No existe la cuenta para acreditar el certificado de deposito.. socio: ' || ln_codigo_socio || 'Err: ' ||  sqlerrm;
                                        return;               
                                     end;  
                                                                             
                                     BEGIN
                                         PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                                             1,
                                                                             1,
                                                                             c.codigo_producto,
                                                                             1,
                                                                             ln_concep_capitaliza,
                                                                             ln_cuenta_certificados,
                                                                             lv_cliente_cedula,
                                                                             ln_tran_capitaliza,
                                                                             c.codigo_plazo,
                                                                             ln_valor_capitaliza,
                                                                             0,
                                                                             'Capitalizaci?n Plazo Fijo Nro: ' || c.codigo_plazo,
                                                                             case when nvl(ln_sucursal_socio_rep,0) =0 then
                                                                              ln_sucursal_socio
                                                                              else ln_sucursal_socio_rep end  ,
                                                                             1,
                                                                             'Proceso Automatico',
                                                                             3,
                                                                             case when nvl(ln_sucursal_socio_rep,0) =0 then
                                                                              ln_sucursal_socio
                                                                            else ln_sucursal_socio_rep end  ,
                                                                             null, --cuenta contable que mod. en transa
                                                                             Ln_numero_trx,
                                                                             lv_error_transaccion);                                                        
                                     EXCEPTION WHEN OTHERS THEN
                                               ROLLBACK;
                                               PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
                                               INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha podido registrar capitalizacion a certificados de plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                                               COMMIT;
                                               return;                     
                                     END;          
                                     --fin 01/02/2021
                                     ln_interes:=round(ln_interes-ln_valor_capitaliza,2);
                                     --fin 3/02/2021
                                 end if; --c.tasa_capitaliza<=0
                                     
                                 PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                              1,
                                                              1,
                                                              ln_codigo_prod_vence_poliza,
                                                              1,
                                                              ln_concep_interes,
                                                              LN_CUEN_NUMERO_CUENTA,
                                                              --c.cuen_numero_cuenta,
                                                              lv_cliente_cedula,
                                                              ln_tran_interes, --transaccion de interes
                                                              c.codigo_plazo,
                                                              ln_interes,
                                                              0,
                                                              'Vencimiento de Certificado de Deposito (Interes) #: '||c.codigo_plazo,
                                                              ln_sucursal_socio,
                                                              1,
                                                              'Proceso Automatico',
                                                              3,
                                                              ln_sucursal_socio,
                                                              null, --cuenta contable que mod. en transa
                                                              Ln_numero_trx,
                                                              lv_error_transaccion);
                             end if;
                          EXCEPTION
                          WHEN OTHERS THEN
                              ROLLBACK;
                              PV_CODIGO_ERROR:='4 Ha ocurrido un error '||sqlerrm;
                              INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito','No se ha podido registrar la transaccion del vencimiento del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                              COMMIT;
                              return;
                          END;

                          BEGIN
                             IF (ln_impuesto_renta<0) THEN
                                ln_impuesto_renta:=0;
                             END IF;
                             if ln_impuesto_renta > 0 and C.PORCENTAJE_IMPUESTO_RENTA = 1 then
                                 --mod. el 8/08/2018 mv.
                                 begin --obtiene transaccion de vencimiento de intereses
                                    SELECT codigo_transaccion, codigo_concepto 
                                    into ln_tran_ret_int_1, ln_concep_ret_int_1
                                    FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                                    where codigo_producto=ln_codigo_prod_vence_poliza
                                    and id_transa=16; --16=Retencion int. 1%
                                        
                                 exception when others then
                                    PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_VENCIMIENTO_CERTIFICADOS- No existe configrado el tipo de transaccion para retencio Interes 1%.. ' || sqlerrm;
                                    return;
                                 end;                         
                                 PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                              1,
                                                              1,
                                                              ln_codigo_prod_vence_poliza,
                                                              1,
                                                              ln_concep_ret_int_1,
                                                              LN_CUEN_NUMERO_CUENTA,
                                                             -- c.cuen_numero_cuenta,
                                                              lv_cliente_cedula,
                                                              ln_tran_ret_int_1,
                                                              c.codigo_plazo,
                                                              ln_impuesto_renta,  --aqui cambie 27/04/2007
                                                              0,
                                                              'Retencion Impuesto a la Renta. CD #: '||c.codigo_plazo,
                                                              ln_sucursal_socio,
                                                              1,
                                                              'Proceso Automatico',
                                                              3,
                                                              ln_sucursal_socio,
                                                              null, --cuenta contable que mod. en transa
                                                              Ln_numero_trx,
                                                              lv_error_transaccion);
                             end if;

                             if ln_impuesto_renta > 0 and c.PORCENTAJE_IMPUESTO_RENTA = 2 then

                                 --mod. el 8/08/2018 mv.
                                 begin --obtiene transaccion de vencimiento de intereses
                                    SELECT codigo_transaccion, codigo_concepto 
                                    into ln_tran_ret_int_2, ln_concep_ret_int_2
                                    FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                                    where codigo_producto=ln_codigo_prod_vence_poliza
                                    and id_transa=17; --17=Retencion int. 2%
                                        
                                 exception when others then
                                    PV_CODIGO_ERROR:='-PK_PROCESOS_AUTOMATICOS.P_VENCIMIENTO_CERTIFICADOS- No existe configrado el tipo de transaccion para retencio Interes 1%.. ' || sqlerrm;
                                    return;
                                 end; 
                                                              
                                 PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA,
                                                              1,
                                                              1,
                                                              ln_codigo_prod_vence_poliza,
                                                              1,
                                                              ln_concep_ret_int_2,
                                                              LN_CUEN_NUMERO_CUENTA,
                                                             -- c.cuen_numero_cuenta,
                                                              lv_cliente_cedula,
                                                              ln_tran_ret_int_2,
                                                              c.codigo_plazo,
                                                              ln_impuesto_renta,  --aqui cambie 27/04/2007
                                                              0,
                                                              'Retencion Impuesto a la Renta. CD #: '||c.codigo_plazo,
                                                              ln_sucursal_socio,
                                                              1,
                                                              'Proceso Automatico',
                                                              3,
                                                              ln_sucursal_socio,
                                                              null, --cuenta contable que mod. en transa
                                                              Ln_numero_trx,
                                                              lv_error_transaccion);
                             end if;
                          EXCEPTION
                          WHEN OTHERS THEN
                              ROLLBACK;
                              PV_CODIGO_ERROR:='5 Ha ocurrido un error '||sqlerrm;
                              INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito','No se ha podido registrar la transaccion del vencimiento del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                              COMMIT;
                              return;
                          END;
                    ELSE
                    --AQUI AUMENTAR PROCESOS CONTABLES
                           INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES(3,
                                                                     'VENCIMIENTO NO SOCIO',
                                                                     'P',
                                                                     1,
                                                                     524,
                                                                     3,
                                                                     2,
                                                                     NULL,
                                                                     NULL,
                                                                     1,
                                                                     1,
                                                                     0,
                                                                     2008,
                                                                     3,
                                                                     C.CODIGO_PLAZO,
                                                                     LV_FECHA,
                                                                     C.CODIGO_SUCURSAL);
                                                                         
                  INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(0, --COM_REINGRESO,
                                                               3, --TIP_CUE_CODIGO,
                                                               '21030505', --CUE_CODIGO,
                                                               'VENCIMIENTO NO SOCIO', -- COM_CONCEPTO,
                                                               'D', -- COM_CRE_DEB,
                                                               c.codigo_sucursal, -- COM_COMPROMISO,
                                                               0, -- COM_DEVEN_GA,
                                                               0, -- COM_DEVEN_IN,
                                                               1, -- NUMERO_LINEA,
                                                               1, -- CODIGO_EMPRESA,
                                                               524, -- CODIGO_TRANSACCION,
                                                               3, -- CODIGO_ACT_FINANCIERA,
                                                               2, -- CODIGO_PRODUCTO,
                                                               NULL, -- CODIGO_RUBRO,
                                                               1, -- CODIGO_MONEDA,
                                                               0, -- CODIGO_CONCEPTO,
                                                               1, -- CODIGO_TIPO_CLI,
                                                               2008, -- PER_CODIGO,
                                                               c.codigo_plazo,
                                                               c.capital,
                                                               LV_FECHA, -- COM_FECHA,
                                                               c.codigo_sucursal, --DC.CODIGO_SUCURSAL,
                                                               'N');
                      INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(0, --COM_REINGRESO,
                                                               3, --TIP_CUE_CODIGO,
                                                               '25011505', --CUE_CODIGO,
                                                               'VENCIMIENTO NO SOCIO', -- COM_CONCEPTO,
                                                               'D', -- COM_CRE_DEB,
                                                               c.codigo_sucursal, -- COM_COMPROMISO,
                                                               0, -- COM_DEVEN_GA,
                                                               0, -- COM_DEVEN_IN,
                                                               1, -- NUMERO_LINEA,
                                                               1, -- CODIGO_EMPRESA,
                                                               524, -- CODIGO_TRANSACCION,
                                                               3, -- CODIGO_ACT_FINANCIERA,
                                                               2, -- CODIGO_PRODUCTO,
                                                               NULL, -- CODIGO_RUBRO,
                                                               1, -- CODIGO_MONEDA,
                                                               0, -- CODIGO_CONCEPTO,
                                                               1, -- CODIGO_TIPO_CLI,
                                                               2008, -- PER_CODIGO,
                                                               c.codigo_plazo,
                                                               ln_interes,
                                                               LV_FECHA, -- COM_FECHA,
                                                               c.codigo_sucursal, --DC.CODIGO_SUCURSAL,
                                                               'N');
                      INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(0, --COM_REINGRESO,
                                                               3, --TIP_CUE_CODIGO,
                                                               '25040510', --CUE_CODIGO,
                                                               'VENCIMIENTO NO SOCIO', -- COM_CONCEPTO,
                                                               'C', -- COM_CRE_DEB,
                                                               c.codigo_sucursal, -- COM_COMPROMISO,
                                                               0, -- COM_DEVEN_GA,
                                                               0, -- COM_DEVEN_IN,
                                                               1, -- NUMERO_LINEA,
                                                               1, -- CODIGO_EMPRESA,
                                                               524, -- CODIGO_TRANSACCION,
                                                               3, -- CODIGO_ACT_FINANCIERA,
                                                               2, -- CODIGO_PRODUCTO,
                                                               NULL, -- CODIGO_RUBRO,
                                                               1, -- CODIGO_MONEDA,
                                                               0, -- CODIGO_CONCEPTO,
                                                               1, -- CODIGO_TIPO_CLI,
                                                               2008, -- PER_CODIGO,
                                                               c.codigo_plazo,
                                                               ln_impuesto_renta,
                                                               LV_FECHA, -- COM_FECHA,
                                                               c.codigo_sucursal, --DC.CODIGO_SUCURSAL,
                                                               'N');
                      INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(0, --COM_REINGRESO,
                                                               3, --TIP_CUE_CODIGO,
                                                               '25909090', --CUE_CODIGO,
                                                               'VENCIMIENTO NO SOCIO', -- COM_CONCEPTO,
                                                               'C', -- COM_CRE_DEB,
                                                               c.codigo_sucursal, -- COM_COMPROMISO,
                                                               0, -- COM_DEVEN_GA,
                                                               0, -- COM_DEVEN_IN,
                                                               1, -- NUMERO_LINEA,
                                                               1, -- CODIGO_EMPRESA,
                                                               524, -- CODIGO_TRANSACCION,
                                                               3, -- CODIGO_ACT_FINANCIERA,
                                                               2, -- CODIGO_PRODUCTO,
                                                               NULL, -- CODIGO_RUBRO,
                                                               1, -- CODIGO_MONEDA,
                                                               0, -- CODIGO_CONCEPTO,
                                                               1, -- CODIGO_TIPO_CLI,
                                                               2008, -- PER_CODIGO,
                                                               c.codigo_plazo,
                                                               (c.capital+ln_interes-ln_impuesto_renta),
                                                               LV_FECHA, -- COM_FECHA,
                                                               c.codigo_sucursal, --DC.CODIGO_SUCURSAL,
                                                               'N');
                    END IF;
                    BEGIN
                    ----- SE AUMENTO AQUI PARA REGISTRAR EL VENCIMIENTO EN LA TABLA QUE REGISTRA EL INTERES MENSUAL
                         SELECT NVL(MAX(RG.NRO_PAGO),0)+1
                         INTO ln_nro_pago
                         FROM CAJA_REGISTRA_PAGO_INTERES RG,CAPTA_CERTIFICADOS_DEPOSITO PL
                         WHERE PL.CODIGO_PLAZO=C.CODIGO_PLAZO
                         AND   RG.CODIGO_PLAZO(+)=PL.CODIGO_PLAZO;
                             
                         ln_total:=ln_interes-ln_impuesto_renta;
                                                  
                         INSERT INTO CAJA_REGISTRA_PAGO_INTERES VALUES(ln_nro_pago,
                                             1,
                                             c.codigo_plazo,
                                             LV_FECHA,
                                             round(ln_interes+nvl(ln_valor_capitaliza,0),2), --ln_interes  antes solo esto mod. 6/04/2021
                                             ln_impuesto_renta,
                                             ln_total,
                                             NULL,
                                             NULL,
                                             NULL,
                                             NULL,
                                             'N',
                                             ln_valor_capitaliza,
                                             c.clase_poliza);
                    EXCEPTION
                    WHEN OTHERS THEN
                        ROLLBACK;
                        PV_CODIGO_ERROR:='Ha ocurrido un error en registro de interes '||sqlerrm;
                        INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito',' No se ha podido registrar el vencimiento del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                        commit;
                        return;
                    END;
                EXCEPTION
                   WHEN OTHERS THEN
                           ROLLBACK;
                          PV_CODIGO_ERROR:=' 6 Ha ocurrido un error '||sqlerrm;
                          INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito',' No se ha podido registrar el vencimiento del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                          commit;
                          return;
                END;
                dbms_output.put_line(c.codigo_plazo);

          ELSE
              --==============================================
              --==============================================
              --COMIENZA POLIZA DESMATERIALIZADAS
              --==============================================
              --==============================================
               BEGIN
                 UPDATE CAPTA_CERTIFICADOS_DEPOSITO
                 SET    estado='C'
                 WHERE  trunc(fecha_vencimiento) <= trunc(LV_FECHA)
                 AND    codigo_plazo      = c.codigo_plazo
                 AND    codigo_empresa    = Pn_Codigo_Empresa;
               EXCEPTION WHEN OTHERS THEN
                 ROLLBACK;
                 PV_Codigo_Error := 'Atencion. Error '||sqlerrm;
                 INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito','No cambio estado de certificado de deposito '||c.codigo_plazo,LV_FECHA);
                 COMMIT;
                 RETURN;
               END;

               IF (c.forma_pago_interes LIKE 'VC') THEN
                  SELECT NVL(SUM(re.retencion_imp_renta),0),NVL(SUM(re.interes_acreditado),0) --Calcula la retencion que ya se ha pagado mensualmente
                  INTO ln_retencion_pagada,ln_interes_pagado
                  FROM CAJA_REGISTRA_PAGO_INTERES re
                  WHERE re.codigo_plazo=c.codigo_plazo;

                  ln_interes:=c.interes;
                  ln_interes:=ln_interes-ln_interes_pagado;

                  if C.TIENE_RETENCION='N' then
                   ln_impuesto_renta:=0;
                  else
                     ln_impuesto_renta:=ROUND((c.interes*round(c.PORCENTAJE_IMPUESTO_RENTA/100,2)),2);
                     ln_impuesto_renta:=ln_impuesto_renta-ln_retencion_pagada;
                  end if;
                            
               ELSIF (c.forma_pago_interes LIKE 'IA') THEN
                     ln_interes:=0;
                     ln_impuesto_renta:=0;
               --MENSUAL      
               ELSIF (c.forma_pago_interes LIKE 'ME') THEN
                  ln_retencion_pagada:=0;
                  ln_interes_pagado:=0;

                  SELECT SUM(re.retencion_imp_renta),SUM(re.interes_acreditado) --Calcula la retencion que ya se ha pagado mensualmente
                  INTO ln_retencion_pagada,ln_interes_pagado
                  FROM CAJA_REGISTRA_PAGO_INTERES re
                  WHERE re.codigo_plazo=c.codigo_plazo;
                         
                  IF (ln_retencion_pagada IS NULL) THEN
                     ln_retencion_pagada:=0;
                     ln_interes_pagado:=0;
                  END IF;
                  -------------------
                          
                  Ln_Interes := 0;
                  ln_impuesto_renta := 0;

                  Ln_Interes := ROUND((c.capital*(c.Tasa_Interes/100) * c.Diasplazo)/c.base_calculo,2);

                  --el saldo a acreditar del interes y para realizar el calculo de la retencion final
                  ln_interes_Saldo:= Ln_Interes-ln_interes_pagado;
                  ln_interes:=ln_interes_Saldo;
                          
                  -- calcula el saldo de la retencion
                  if C.TIENE_RETENCION='N' then
                      ln_impuesto_renta:=0;
                  else
                      ln_impuesto_renta := ROUND(NVL(Ln_Interes,0) * NVL(c.PORCENTAJE_IMPUESTO_RENTA,0) / 100,2);
                  end if;
               END IF;

               BEGIN
                    SELECT s.codigo_persona,s.numero_identificacion,
                    (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(s.codigo_persona)) ss) codigo_sucursal,
                    cc.cuen_numero_cuenta, cc.codigo_producto, cu.cod_menor_edad
                    INTO ln_codigo_socio, lv_cliente_cedula,ln_Sucursal_Socio, LN_CUEN_NUMERO_CUENTA,ln_codigo_prod_vence_poliza,ln_codigo_repre
                    FROM VIMACOOP.PERS_PERSONAS S, CAPTA_CUENTAS_CERT_DEPOSITO CC,
                    capta_cuentas_socios cu
                    WHERE codigo_plazo=99921--c.codigo_plazo -- 26627-- codigo_socio=20085; 
                    and s.codigo_persona=cu.codigo_socio
                    and cu.cuen_numero_cuenta=cc.cuen_numero_cuenta
                    and cc.codigo_producto=1 --ahorros
                    and cu.codigo_producto=cc.codigo_producto
                    and cu.codigo_estado not in (2);                                         
               EXCEPTION WHEN OTHERS THEN
                 PV_CODIGO_ERROR:='Ha ocurrido un error '||sqlerrm;
                 ROLLBACK;
                 INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_ACREDITA_INT_MENSUAL_CERTDEP','No se ha encontrado los datos del socio para la acreditacion del interes mensual' || c.CODIGO_PLAZO,LV_FECHA);
                 COMMIT;
                 return;                          
               END;                            
                                                   
               --CONTA DEL capital
               Begin
                  if c.capital <> 0 then

                    SELECT secuencia3.nextval
                    INTO   ln_numero_trx
                    FROM   sys.dual;
                    if ln_numero_trx = 0 then
                       PV_CODIGO_ERROR := 'Atencion. No existe registro de secuencias ...';
                       return;
                    end if;

                    PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA (1502, --ESTO ES EL CODIGO_TRANSACCION
                                                                  1, --ActividadFinanciera,
                                                                  1, --producto
                                                                  1, --moneda
                                                                  1,--TipoCliente,
                                                                  1,--Este es el codigo_concepto
                                                                  ln_Sucursal_Socio,
                                                                  1,--Este es el codigo_empresa
                                                                  3,--codigo_usuario
                                                                  ln_numero_trx,
                                                                  c.capital,
                                                                  1553,--ACREDITACION DE INTERES)
                                                                  PV_CODIGO_ERROR  );
                    if PV_CODIGO_ERROR is not null then
                      PV_CODIGO_ERROR := PV_CODIGO_ERROR;
                      return;
                    end if;
                  end if;  
               EXCEPTION WHEN OTHERS THEN
                  PV_CODIGO_ERROR := 'Error en Cont. acreditacion DPF desmaterializados' || sqlerrm;
                  rollback;
                  insert into PROCESOS_DIARIOS_ERRORES values('P_ACREDITA_INT_MENSUAL_CERTDEP','Error en Cont. acreditacion DPF desmaterializados..',PV_CODIGO_ERROR,sysdate);
                  commit;
                  return;
               END;

               IF ln_interes>0 then
                   if c.tasa_capitaliza<=0 then  --si la tasa es mayor a 0 hace la capitalizacion.
                       ln_total_capitaliza:=0;  
                       ln_valor_capitaliza:=0;          
                   else    
                       --mod. 3/02/2021
                       --01/02/2021 calcula el valor de capitalizaci?n para certificados de aportaci?n.
                       ln_tasa_capitaliza:=c.tasa_capitaliza;
                                         
                       select count(orden_cuota)
                       into ln_num_cuotas 
                       FROM CAPTA_TABLA_PLAZOFIJO 
                       where codigo_plazo=c.codigo_plazo;
                                         
                       if ln_num_cuotas>0 then 
                          ln_total_capitaliza:=round((c.capital*(ln_tasa_capitaliza/100/c.base_calculo)*c.diasplazo),2);
                          ln_valor_capitaliza:=round(ln_total_capitaliza/ln_num_cuotas,2);
                       end if;
                                         
                       --fin 01/02/2021
                       ln_interes:=round(ln_interes-ln_valor_capitaliza,2);
                       --fin 3/02/2021
                   end if; --c.tasa_capitaliza<=0
                                     
               end if;

               --CONTA DEL INTERES
               Begin
                  if ln_interes <> 0 then

                    SELECT secuencia3.nextval
                    INTO   ln_numero_trx
                    FROM   sys.dual;
                    if ln_numero_trx = 0 then
                       PV_CODIGO_ERROR := 'Atencion. No existe registro de secuencias ...';
                       return;
                    end if;

                    PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA (1501, --ESTO ES EL CODIGO_TRANSACCION
                                                                  1, --ActividadFinanciera,
                                                                  1, --producto
                                                                  1, --moneda
                                                                  1,--TipoCliente,
                                                                  1,--Este es el codigo_concepto
                                                                  ln_Sucursal_Socio,
                                                                  1,--Este es el codigo_empresa
                                                                  3,--codigo_usuario
                                                                  ln_numero_trx,
                                                                  ln_interes,
                                                                  1555,--ACREDITACION DE INTERES)
                                                                  PV_CODIGO_ERROR  );
                    if PV_CODIGO_ERROR is not null then
                      PV_CODIGO_ERROR := PV_CODIGO_ERROR;
                      return;
                    end if;
                  end if;  
               EXCEPTION WHEN OTHERS THEN
                  PV_CODIGO_ERROR := 'Error en Cont. acreditacion DPF desmaterializados' || sqlerrm;
                  rollback;
                  insert into PROCESOS_DIARIOS_ERRORES values('P_ACREDITA_INT_MENSUAL_CERTDEP','Error en Cont. acreditacion DPF desmaterializados..',PV_CODIGO_ERROR,sysdate);
                  commit;
                  return;
               END;

               ----- SE AUMENTO AQUI PARA REGISTRAR EL VENCIMIENTO EN LA TABLA QUE REGISTRA EL INTERES MENSUAL
               SELECT NVL(MAX(RG.NRO_PAGO),0)+1
               INTO ln_nro_pago
               FROM CAJA_REGISTRA_PAGO_INTERES RG,CAPTA_CERTIFICADOS_DEPOSITO PL
               WHERE PL.CODIGO_PLAZO=C.CODIGO_PLAZO
               AND   RG.CODIGO_PLAZO(+)=PL.CODIGO_PLAZO;
                             
               ln_total:=ln_interes-ln_impuesto_renta;
                                                  
               begin
                   INSERT INTO CAJA_REGISTRA_PAGO_INTERES VALUES(ln_nro_pago,
                                                                 1,
                                                                 c.codigo_plazo,
                                                                 LV_FECHA,
                                                                 round(ln_interes+nvl(ln_valor_capitaliza,0),2), --ln_interes  antes solo esto mod. 6/04/2021
                                                                 ln_impuesto_renta,
                                                                 ln_total,
                                                                 NULL,
                                                                 NULL,
                                                                 NULL,
                                                                 NULL,
                                                                 'N',
                                                                 ln_valor_capitaliza,
                                                                 c.clase_poliza);
              EXCEPTION
              WHEN OTHERS THEN
                  ROLLBACK;
                  PV_CODIGO_ERROR:='Ha ocurrido un error en registro de interes '||sqlerrm;
                  INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito',' No se ha podido registrar el vencimiento del plazo fijo Nro.: ' || c.CODIGO_PLAZO,LV_FECHA);
                  commit;
                  return;
              END;
          END IF;--terminacion del if de clase de poliza.
          
          --- castigo de interes por precancelacion de plazos fijos---
        
        ------------me---
        SELECT COUNT(*) INTO LN_PRENCAN_PLAZO_FIJO FROM CAPTA_CERTDEP_PRECANCELA
        WHERE CODIGO_PLAZO = C.CODIGO_PLAZO;

        IF  NVL(LN_PRENCAN_PLAZO_FIJO,0) > 0 THEN
          
            SELECT MAX(TASA)  INTO LN_TASA_INT_AHO_VISTA
            FROM   CONF_RANGOS_CALC_INTERES_CAPTA
            WHERE  codigo_producto            = 1
            AND    trunc(sysdate)             >= trunc(fecha_vigencia_inicial)
            AND    trunc(sysdate)             <= trunc(fecha_vigencia_final)
            AND    CANAL ='T'
            AND    C.CAPITAL BETWEEN RANGO_INICIAL AND RANGO_FINAL;
            
            select sum(pag.interes_acreditado) into  ln_int_acreditado_plazo_fijo
            from caja_registra_pago_interes pag
            where codigo_plazo = C.CODIGO_PLAZO;
            
            ln_interes_x_acreditar := ln_int_acreditado_plazo_fijo - (C.CAPITAL * LN_TASA_INT_AHO_VISTA/100 * (trunc(current_Date+3)-TRUNC(C.FECHA_CAPTACION)) /C.BASE_CALCULO);
            
            
            if NVL(ln_interes_x_acreditar,0) >0 then
            
              PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                                 1,--actividad_Financiera,
                                                 1,--Pn_Codigo_Tipo_cli,
                                                 1,--Pn_Codigo_Producto,--producto,
                                                 1,--Pn_Codigo_Moneda,
                                                 23,--ln_concep_capital,--codigo_concepto,
                                                 LN_CUEN_NUMERO_CUENTA,
                                                 lv_cliente_cedula,
                                                 4,-- ln_tran_capital,--codigo_transaccion,
                                                 'Cert.Deposito#:'||C.CODIGO_PLAZO,--num_comprobante,
                                                 ln_interes_x_acreditar,
                                                 0,--Valor_Cheque,
                                                 'PENALIZACION DE INTERES POR PRENCANCELACION DE PLAZO FIJO # '||C.CODIGO_PLAZO,--.Observaciones,
                                                 ln_sucursal_socio,
                                                 1,
                                                 'SERVER',
                                                 3,--Pn_Codigo_Usuario,
                                                 ln_sucursal_socio,
                                                 null, --cuenta contable que mod. en transa
                                                 Ln_numero_trx,
                                                 lv_error_transaccion );
             if lv_error_transaccion is not null then
                lv_error_transaccion := (lv_error_transaccion);
                return;
             end if;
          
            end if;
       END IF;     
        ---------------
      END LOOP;


      INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_VENCIMIENTO_CERTIFICADOS',' Conluyo satisfactoriamente vencimiento de certificados de deposito' ,LV_FECHA);
   EXCEPTION WHEN OTHERS THEN
       ROLLBACK;
       PV_Codigo_Error := 'Atencion. Error '||sqlerrm;
       INSERT INTO PROCESOS_DIARIOS_ERRORES VALUES ('P_VENCIMIENTO_CERTIFICADOS','Vence Certificados de Deposito',' Ha ocurrido un error' ,LV_FECHA);
       RETURN;
    /*
    set serveroutput on
    declare
    e  varchar2(200);
    begin
    PK_PROCESOS_AUTOMATICOS.P_VENCIMIENTO_CERTIFICADOS ( 1,e );
    dbms_output.put_line(e);
    end;
    */
   END P_VENCIMIENTO_CERTIFICADOS;
   
   
 
   
  --===================================================================================================
   PROCEDURE P_CONT_PROV_CERT_DEPOSITO(PD_FECHA IN DATE,PV_CODIGO_ERROR OUT VARCHAR2) 
   IS
   ln_total NUMBER;
   BEGIN
   -- CERTIFICADOS DE DEPOSITO NORMALES
   FOR SUC in (SELECT DISTINCT CODIGO_SUCURSAL
               FROM (
                  SELECT 
                    CASE WHEN TRUNC(PL.FECHA_CAPTACION) >= to_date('01/03/2024','dd/mm/yyyy') THEN
                     PL.CODIGO_SUCURSAL
                    ELSE (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(cL.codigo_persona)) ss) 
                    END as  codigo_sucursal
                  FROM VIMACOOP.PERS_PERSONAS CL,CAPTA_CERTIFICADOS_DEPOSITO PL
                  WHERE PL.CODIGO_ACT_FINANCIERA=3 
                  AND PL.CODIGO_PRODUCTO=2 
                  AND PL.ESTADO IN ('P','T')
                  AND PL.CLASE_POLIZA='N'
                  AND CL.CODIGO_PERSONA=PL.CODIGO_SOCIO
               ) TAB
          ) 
    loop
          Begin
              select round(sum(provision_diario),2) 
              into   Ln_Total
              from (
              
                  select provision_diario, 
                    CASE WHEN TRUNC(B.FECHA_CAPTACION) >= to_date('01/03/2024','dd/mm/yyyy') THEN
                     B.CODIGO_SUCURSAL
                    ELSE (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(c.codigo_persona)) ss) 
                    END as  codigo_sucursal
                  from   CAPTA_PROVISION_DET_CERTDEP a, 
                  CAPTA_CERTIFICADOS_DEPOSITO b, VIMACOOP.PERS_PERSONAS c
                  where  b.codigo_producto=2
                  AND    a.codigo_plazo        = b.codigo_plazo 
                  and    b.codigo_socio        = c.codigo_persona
                  and trunc(a.fecha_provision) = trunc(PD_FECHA)
                  AND b.CLASE_POLIZA='N'
              ) tab 
              where codigo_sucursal = suc.codigo_sucursal;
                            
            --  dbms_output.put_line('total provision ' || ln_total);      
          EXCEPTION WHEN OTHERS THEN
            --dbms_output.put_line(sqlerrm);
             Pv_Codigo_Error := sqlerrm;
             rollback;
             insert into PROCESOS_DIARIOS_EXITO values ('P_CONT_PROV_CERT_DEPOSITO',Pv_Codigo_Error,sysdate);                     
             commit;
             return;
          END;                   
          BEGIN  
                 BEGIN
                    INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES(3, -- TIP_DOC_CODIGO,
                                                                   'PROVISION CERTIFICADOS DE DEPOSITOS', -- COM_CONCEPTO,
                                                                   'P', -- COM_ESTADO,
                                                                    1, -- CODIGO_EMPRESA,
                                                                    525, -- CODIGO_TRANSACCION,
                                                                    3, -- CODIGO_ACT_FINANCIERA,
                                                                    2, -- CODIGO_PRODUCTO,
                                                                    NULL, -- RUBRO_O_TRANSACCION,
                                                                    NULL, -- CODIGO_RUBRO,
                                                                    1, -- CODIGO_MONEDA,
                                                                    1, -- CODIGO_TIPO_CLI,
                                                                    0, -- CODIGO_CONCEPTO,
                                                                    2008, -- PER_CODIGO,
                                                                    3, -- CODIGO_USUARIO,
                                                                    TO_NUMBER(TO_CHAR(SYSDATE, 'DDMMYY')), -- CODIGO_MOVIMIENTO,
                                                                    SYSDATE, -- COM_FECHA,
                                                                    suc.codigo_sucursal -- CODIGO_SUCURSAL
                                                                    );
                    EXCEPTION       
                    WHEN OTHERS THEN 
                         ROLLBACK;
                         dbms_output.put_line(sqlerrm);
                         Pv_Codigo_Error := 'Ha ocurrido un error en la insercion de la cabecera del asiento contable '||sqlerrm;
                         INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_CONT_PROV_CERT_DEPOSITO','Ha ocurrido un error en la insercion de la cabecera del asiento contable de la provision de certificados de deposito '||suc.codigo_sucursal,SYSDATE);
                         COMMIT;
                         return;
                    END;  
                  --  dbms_output.put_line('cabecera');             
                   BEGIN 
                         INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                                             3, --TIP_CUE_CODIGO,
                                                             '25011505', --CUE_CODIGO,
                                                             'PROVISION CERTIFICADOS DE DEPOSITOS', -- COM_CONCEPTO,
                                                             'C', -- COM_CRE_DEB,
                                                             SUC.codigo_sucursal, -- COM_COMPROMISO,
                                                             0, -- COM_DEVEN_GA,
                                                             0, -- COM_DEVEN_IN,
                                                             0, -- NUMERO_LINEA,
                                                             1, -- CODIGO_EMPRESA,
                                                             525, -- CODIGO_TRANSACCION,
                                                             3, -- CODIGO_ACT_FINANCIERA,
                                                             2, -- CODIGO_PRODUCTO,
                                                             NULL, -- CODIGO_RUBRO,
                                                             1, -- CODIGO_MONEDA,
                                                             0, -- CODIGO_CONCEPTO,
                                                             1, -- CODIGO_TIPO_CLI,
                                                             2008, -- PER_CODIGO,
                                                             TO_NUMBER(TO_CHAR(SYSDATE, 'DDMMYY')), 
                                                             Ln_Total,
                                                             SYSDATE, -- COM_FECHA,
                                                             suc.codigo_sucursal, --DC.CODIGO_SUCURSAL,
                                                             'N'); -- CONTABILIZADO); 
                  EXCEPTION 
                  WHEN OTHERS THEN 
                         rollback;
                         dbms_output.put_line(sqlerrm); 
                         Pv_Codigo_Error := 'Ha ocurrido un error en la insercion del detalle de credito del asiento contable ' ||sqlerrm; 
                         INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_CONT_PROV_CERT_DEPOSITO','Ha ocurrido un error en la insercion del detalle del asiento contable provision de certificados de deposito '||suc.codigo_sucursal,SYSDATE); 
                         COMMIT;
                         return; 
                  END; 
               --   dbms_output.put_line('detalle c');
                  BEGIN 
                      INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                                               3, --TIP_CUE_CODIGO,
                                                               '41013005', --CUE_CODIGO,
                                                               'PROVISION CERTIFICADOS DE DEPOSITOS', -- COM_CONCEPTO,
                                                               'D', -- COM_CRE_DEB,
                                                               suc.codigo_sucursal, -- COM_COMPROMISO,
                                                               0, -- COM_DEVEN_GA,
                                                               0, -- COM_DEVEN_IN,
                                                               0, -- NUMERO_LINEA,
                                                               1, -- CODIGO_EMPRESA,
                                                               525, -- CODIGO_TRANSACCION,
                                                               3, -- CODIGO_ACT_FINANCIERA,
                                                               2, -- CODIGO_PRODUCTO,
                                                               NULL, -- CODIGO_RUBRO,
                                                               1, -- CODIGO_MONEDA,
                                                               0, -- CODIGO_CONCEPTO,
                                                               1, -- CODIGO_TIPO_CLI,
                                                               2008, -- PER_CODIGO,
                                                               TO_NUMBER(TO_CHAR(SYSDATE, 'DDMMYY')), 
                                                               ln_total,
                                                              /*NUMERPO PLAZO FIJO,*/ -- CODIGO_MOVIMIENTO,
                                                              /*CAPITAL,*/ -- COM_VALOR,
                                                              SYSDATE, -- COM_FECHA,
                                                              suc.codigo_sucursal, --DC.CODIGO_SUCURSAL,
                                                               'N' -- CONTABILIZADO
                                                              ); 
                    EXCEPTION 
                    WHEN OTHERS THEN 
                       rollback;
                       dbms_output.put_line(sqlerrm); 
                       Pv_Codigo_Error := 'Ha ocurrido un error en la insercion del detalle de debito del asiento contable ' || sqlerrm; 
                       INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_CONT_PROV_CERT_DEPOSITO','Ha ocurrido un error en la insercion del detalle del asiento contable reclasificacion de certificados de deposito '||suc.codigo_sucursal,SYSDATE); 
                       commit;
                       return; 
                    END;      
               --     dbms_output.put_line('detalle d');
          EXCEPTION WHEN OTHERS THEN
            dbms_output.put_line(sqlerrm);
             Pv_Codigo_Error := sqlerrm;
            rollback;
             insert into PROCESOS_DIARIOS_EXITO values ('P_CONT_PROV_CERT_DEPOSITO',Pv_Codigo_Error,sysdate);                     
            commit;
            return;
          END;
   END LOOP;   

   -- CERTIFICADOS DE DEPOSITO DESMATERIALIZADOS

   FOR SUC_DES in (SELECT DISTINCT CODIGO_SUCURSAL
                   FROM (
                      SELECT CASE WHEN TRUNC(PL.FECHA_CAPTACION) >= to_date('01/03/2024','dd/mm/yyyy') THEN
                        PL.CODIGO_SUCURSAL
                        ELSE (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(cL.codigo_persona)) ss) 
                       END as  codigo_sucursal
                      FROM VIMACOOP.PERS_PERSONAS CL,CAPTA_CERTIFICADOS_DEPOSITO PL
                      WHERE PL.CODIGO_ACT_FINANCIERA=3 
                      AND PL.CODIGO_PRODUCTO=2 
                      AND PL.ESTADO IN ('P','T')
                      AND PL.CLASE_POLIZA='D'
                      AND CL.CODIGO_PERSONA=PL.CODIGO_SOCIO
                   ) TAB          
          ) 
    loop
          Begin
              select round(sum(provision_diario),2) 
              into   Ln_Total
              from (
              
                  select provision_diario, 
                    CASE WHEN TRUNC(B.FECHA_CAPTACION) >= to_date('01/03/2024','dd/mm/yyyy') THEN
                     B.CODIGO_SUCURSAL
                    ELSE (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(c.codigo_persona)) ss) 
                    END as  codigo_sucursal
                   from   CAPTA_PROVISION_DET_CERTDEP a, 
                  CAPTA_CERTIFICADOS_DEPOSITO b, VIMACOOP.PERS_PERSONAS c
                  where  b.codigo_producto=2
                  AND    a.codigo_plazo        = b.codigo_plazo 
                  and    b.codigo_socio        = c.codigo_persona
                  and trunc(a.fecha_provision) = trunc(PD_FECHA)
                  AND b.CLASE_POLIZA='D'
              ) tab 
              where codigo_sucursal = SUC_DES.codigo_sucursal;
                            
            --  dbms_output.put_line('total provision ' || ln_total);      
          EXCEPTION WHEN OTHERS THEN
            --dbms_output.put_line(sqlerrm);
             Pv_Codigo_Error := sqlerrm;
             rollback;
             insert into PROCESOS_DIARIOS_EXITO values ('P_CONT_PROV_CERT_DEPOSITO',Pv_Codigo_Error,sysdate);                     
             commit;
             return;
          END;                   
          BEGIN  
                 BEGIN
                    INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES(3, -- TIP_DOC_CODIGO,
                                                                   'PROVISION CERTIFICADOS DE DEPOSITOS DESMATERIALIZADO', -- COM_CONCEPTO,
                                                                   'P', -- COM_ESTADO,
                                                                    1, -- CODIGO_EMPRESA,
                                                                    525, -- CODIGO_TRANSACCION,
                                                                    3, -- CODIGO_ACT_FINANCIERA,
                                                                    2, -- CODIGO_PRODUCTO,
                                                                    NULL, -- RUBRO_O_TRANSACCION,
                                                                    NULL, -- CODIGO_RUBRO,
                                                                    1, -- CODIGO_MONEDA,
                                                                    1, -- CODIGO_TIPO_CLI,
                                                                    0, -- CODIGO_CONCEPTO,
                                                                    2008, -- PER_CODIGO,
                                                                    3, -- CODIGO_USUARIO,
                                                                    TO_NUMBER(TO_CHAR(SYSDATE, 'DDMMYY')), -- CODIGO_MOVIMIENTO,
                                                                    SYSDATE, -- COM_FECHA,
                                                                    SUC_DES.codigo_sucursal -- CODIGO_SUCURSAL
                                                                    );
                    EXCEPTION       
                    WHEN OTHERS THEN 
                         ROLLBACK;
                         dbms_output.put_line(sqlerrm);
                         Pv_Codigo_Error := 'Ha ocurrido un error en la insercion de la cabecera del asiento contable '||sqlerrm;
                         INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_CONT_PROV_CERT_DEPOSITO','Ha ocurrido un error en la insercion de la cabecera del asiento contable de la provision de certificados de deposito '||SUC_DES.codigo_sucursal,SYSDATE);
                         COMMIT;
                         return;
                    END;  
                  --  dbms_output.put_line('cabecera');             
                   BEGIN 
                         INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                                             3, --TIP_CUE_CODIGO,
                                                             '25011506', --CUE_CODIGO,
                                                             'PROVISION CERTIFICADOS DE DEPOSITOS DESMATERIALIZADO', -- COM_CONCEPTO,
                                                             'C', -- COM_CRE_DEB,
                                                             SUC_DES.codigo_sucursal, -- COM_COMPROMISO,
                                                             0, -- COM_DEVEN_GA,
                                                             0, -- COM_DEVEN_IN,
                                                             0, -- NUMERO_LINEA,
                                                             1, -- CODIGO_EMPRESA,
                                                             525, -- CODIGO_TRANSACCION,
                                                             3, -- CODIGO_ACT_FINANCIERA,
                                                             2, -- CODIGO_PRODUCTO,
                                                             NULL, -- CODIGO_RUBRO,
                                                             1, -- CODIGO_MONEDA,
                                                             0, -- CODIGO_CONCEPTO,
                                                             1, -- CODIGO_TIPO_CLI,
                                                             2008, -- PER_CODIGO,
                                                             TO_NUMBER(TO_CHAR(SYSDATE, 'DDMMYY')), 
                                                             Ln_Total,
                                                             SYSDATE, -- COM_FECHA,
                                                             SUC_DES.codigo_sucursal, --DC.CODIGO_SUCURSAL,
                                                             'N'); -- CONTABILIZADO); 
                  EXCEPTION 
                  WHEN OTHERS THEN 
                         rollback;
                         dbms_output.put_line(sqlerrm); 
                         Pv_Codigo_Error := 'Ha ocurrido un error en la insercion del detalle de credito del asiento contable ' ||sqlerrm; 
                         INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_CONT_PROV_CERT_DEPOSITO','Ha ocurrido un error en la insercion del detalle del asiento contable provision de certificados de deposito '||SUC_DES.codigo_sucursal,SYSDATE); 
                         COMMIT;
                         return; 
                  END; 
               --   dbms_output.put_line('detalle c');
                  BEGIN 
                      INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                                               3, --TIP_CUE_CODIGO,
                                                               '41013006', --CUE_CODIGO,
                                                               'PROVISION CERTIFICADOS DE DEPOSITOS DESMATERIALIZADO', -- COM_CONCEPTO,
                                                               'D', -- COM_CRE_DEB,
                                                               SUC_DES.codigo_sucursal, -- COM_COMPROMISO,
                                                               0, -- COM_DEVEN_GA,
                                                               0, -- COM_DEVEN_IN,
                                                               0, -- NUMERO_LINEA,
                                                               1, -- CODIGO_EMPRESA,
                                                               525, -- CODIGO_TRANSACCION,
                                                               3, -- CODIGO_ACT_FINANCIERA,
                                                               2, -- CODIGO_PRODUCTO,
                                                               NULL, -- CODIGO_RUBRO,
                                                               1, -- CODIGO_MONEDA,
                                                               0, -- CODIGO_CONCEPTO,
                                                               1, -- CODIGO_TIPO_CLI,
                                                               2008, -- PER_CODIGO,
                                                               TO_NUMBER(TO_CHAR(SYSDATE, 'DDMMYY')), 
                                                               ln_total,
                                                              /*NUMERPO PLAZO FIJO,*/ -- CODIGO_MOVIMIENTO,
                                                              /*CAPITAL,*/ -- COM_VALOR,
                                                              SYSDATE, -- COM_FECHA,
                                                              SUC_DES.codigo_sucursal, --DC.CODIGO_SUCURSAL,
                                                               'N' -- CONTABILIZADO
                                                              ); 
                    EXCEPTION 
                    WHEN OTHERS THEN 
                       rollback;
                       dbms_output.put_line(sqlerrm); 
                       Pv_Codigo_Error := 'Ha ocurrido un error en la insercion del detalle de debito del asiento contable ' || sqlerrm; 
                       INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_CONT_PROV_CERT_DEPOSITO','Ha ocurrido un error en la insercion del detalle del asiento contable reclasificacion de certificados de deposito '||SUC_DES.codigo_sucursal,SYSDATE); 
                       commit;
                       return; 
                    END;      
               --     dbms_output.put_line('detalle d');
          EXCEPTION WHEN OTHERS THEN
            dbms_output.put_line(sqlerrm);
             Pv_Codigo_Error := sqlerrm;
            rollback;
             insert into PROCESOS_DIARIOS_EXITO values ('P_CONT_PROV_CERT_DEPOSITO',Pv_Codigo_Error,sysdate);                     
            commit;
            return;
          END;
     END LOOP;   
     insert into PROCESOS_DIARIOS_EXITO values ('P_CONT_PROV_CERT_DEPOSITO','Finalizo correctamente',sysdate);                     
  /*
  set serveroutput on
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.P_CONT_PROV_CERT_DEPOSITO ( sysdate,e );
    dbms_output.put_line(e);
  end;
  */  
   END P_CONT_PROV_CERT_DEPOSITO;

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CONT_PROV_INT_CAPTACIONES  (Pd_FechaSistema  in  Date,
                                            Pv_Codigoerror   out Varchar2 )
    IS
    Ln_NumeroTrx            number;
    Ln_Total_Prov           number:=0;
    Ln_Bandera_Error        number:=0;

  BEGIN
    Pv_codigoerror:=null;
      
    SELECT secuencia3.nextval
    INTO   Ln_NumeroTrx
    FROM   sys.dual;
    if Ln_NumeroTrx = 0 then
       pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
       return;
    end if;

    --=======================================================
    ---CONTABILIZA PROVISION CAPTACIONES
    --=======================================================
    for SUCPROD in ( select CODIGO_MONEDA,CODIGO_SUCURSAL,CODIGO_PRODUCTO,CODIGO_TRANSACCION,CODIGO_PROCESO_CONTABLE
                      from sifv_sucursales a, Conf_Productos_Tipo_Cliente b
                      where a.Codigo_Sucursal<>0
                      and a.Codigo_Empresa=b.Codigo_Empresa
                      and a.codigo_empresa=1
                      and b.Codigo_Act_Financiera=1
                      and (b.Codigo_Transaccion not in (0) and b.Codigo_Transaccion is not null)
                      and (b.Codigo_Proceso_Contable not in (0) and b.Codigo_Proceso_Contable is not null)                      
                      order by codigo_sucursal,codigo_producto) 
    loop
        Ln_Bandera_Error:=0;
        Ln_Total_Prov:=0;

        Begin
          select round(sum(nvl(Provision_Saldo_Disp,0)),2)+
                 round(sum(nvl(Provision_Saldo_Encaje,0)),2)+
                 round(sum(nvl(provision_saldo_total,0)),2)  
          into   Ln_Total_Prov
          from (
              select a.Provision_Saldo_Disp,a.Provision_Saldo_Encaje,a.provision_saldo_total,a.codigo_tipo_cli,
              a.codigo_act_financiera, a.codigo_producto, a.codigo_moneda, 
              (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(a.codigo_socio)) ss) codigo_sucursal
              from   CAPTA_PROVISION_CUENTAS_X_FEC a,VIMACOOP.PERS_PERSONAS b
              where  fecha             = trunc(Pd_FechaSistema)
              and    a.codigo_socio    = b.codigo_persona
          ) where 
          codigo_sucursal = SUCPROD.CODIGO_SUCURSAL
          and    codigo_producto = SUCPROD.Codigo_Producto
          group by codigo_sucursal, codigo_act_financiera, codigo_tipo_cli, codigo_producto, codigo_moneda;
          
        exception when no_data_found then
          insert into PROCESOS_DIARIOS_EXITO values ('P_CONT_PROV_INT_CAPTACIONES','no existe sucursal '||SUCPROD.codigo_sucursal|| ' en provision ahorros prod: '||SUCPROD.Codigo_Producto,Pd_FechaSistema);
          Ln_Bandera_Error:=1;
        when others then
          Pv_CodigoError := 'Error en el select de Ahorros Prod: '||SUCPROD.Codigo_Producto||'. '||sqlerrm;
          rollback;
          insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_PROV_INT_CAPTACIONES','Provision de Contabilizacion de Captaciones..',Pv_CodigoError,sysdate);
          commit;
          return;
        end;

      --  dbms_output.put_line('sucursal. '||SUCPROD.codigo_sucursal||' total Prod.'||SUCPROD.Codigo_Producto ||': '||Ln_Total_Prov);

        if Ln_Bandera_Error=0 then
            Begin
              if Ln_Total_Prov <> 0 then
                PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA (SUCPROD.Codigo_Transaccion, --ESTO ES EL CODIGO_TRANSACCION
                                                              1, --ActividadFinanciera,
                                                              SUCPROD.Codigo_Producto,
                                                              SUCPROD.Codigo_Moneda,
                                                              1,--TipoCliente,
                                                              1,--Este es el codigo_concepto
                                                              SUCPROD.codigo_sucursal,
                                                              1,--Este es el codigo_empresa
                                                              3,--codigo_usuario
                                                              Ln_NumeroTrx,
                                                              Ln_Total_Prov,
                                                              SUCPROD.Codigo_Proceso_Contable,--ESTE ES EL CODIGO DEL PROCESO CONTABLE(Provision intereses en ahorros socios)
                                                              Pv_CodigoError  );
                if Pv_CodigoError is not null then
                  Pv_CodigoError := Pv_CodigoError;
                  return;
                end if;
              end if;  
            EXCEPTION WHEN OTHERS THEN
              Pv_CodigoError := 'Error en Cont. de Ahorros a la Vista' || sqlerrm;
              rollback;
              insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_PROV_INT_CAPTACIONES','Provision de Contabilizacion de Captaciones..',Pv_CodigoError,sysdate);
              commit;
              return;
            END;
           -- dbms_output.put_line('CONTAB AHORROS PRODUCTO '||SUCPROD.Codigo_Producto|| ' OK');
        end if;

    END LOOP;

    insert into PROCESOS_DIARIOS_EXITO values ('P_CONT_PROV_INT_CAPTACIONES','Finalizo proceso correctamente',Pd_FechaSistema);

  exception when others then
        rollback;
        Pv_CodigoError := sqlerrm;
        insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_PROV_INT_CAPTACIONES','Provision de Contabilizacion de Captaciones..',Pv_CodigoError,sysdate);
        commit;
  END P_CONT_PROV_INT_CAPTACIONES;
  
  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CONT_PROV_INT_CERTDEP (Pd_FechaSistema  in  Date,
                                          Pv_Codigoerror   out Varchar2 )
  IS
  Ln_NumeroTrx            number;
  Ln_Total_pf             number:=0;


  BEGIN
  Pv_codigoerror:=null;
  --saco la numerotrx
      SELECT secuencia3.nextval
      INTO   Ln_NumeroTrx
      FROM   sys.dual;
      if Ln_NumeroTrx = 0 then
         pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
         return;
      end if;
      --dbms_output.put_line('secuencia ok');

  --=======================================================
  ---CONTABILIZA PLAZOS_FIJOS POR SUCURSAL
  --=======================================================

  FOR SUC in ( select * 
             from sifv_sucursales 
             where codigo_sucursal<>0
             order by codigo_sucursal
            ) loop
      Begin
          select round(sum(provision_diario) ,2)
          into Ln_Total_pf
          from (
              select provision_diario, 
              (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(b.codigo_socio)) ss) codigo_sucursal   
              from   CAPTA_PROVISION_DET_CERTDEP a, CAPTA_CERTIFICADOS_DEPOSITO b, VIMACOOP.PERS_PERSONAS c
              where  b.codigo_producto=1 and 
              a.codigo_plazo        = b.codigo_plazo 
              and    b.codigo_socio        = c.codigo_persona
              and trunc(a.fecha_provision) = trunc(Pd_FechaSistema)
              --and b.codigo_plazo=199436
          ) tab 
          where codigo_sucursal = suc.codigo_sucursal;
          
          dbms_output.put_line('total provision ' || ln_total_pf);

      EXCEPTION WHEN OTHERS THEN
         dbms_output.put_line(sqlerrm);
         rollback;
         Pv_CodigoError := 'Error 1. ' || sqlerrm;               
         insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_PROV_INT_PLAZOS_FIJOS','Provision de Interes de Plazos Fijos..',Pv_CodigoError,sysdate);
         commit;
         return;
      END;

      dbms_output.put_line('Inicia proceso de contabilizacion');                      
      BEGIN  
            PK_GENERA_MOVIMIENTOS.P_PROCESOS_CONTABILIZA ( 512, --ESTO ES EL CODIGO_TRANSACCION
                                                    0,--actividad financiera
                                                    0,--Producto,
                                                    1,--moneda
                                                    0,--Tipo de cliente
                                                    1,--Este es el codigo_concepto
                                                    suc.codigo_sucursal,
                                                    1,--Este es el codigo_empresa
                                                    3,--codigo_usuario
                                                    Ln_NumeroTrx,
                                                    Ln_Total_pf,
                                                    47,--ESTE ES EL CODIGO DEL PROCESO CONTABLE(Provision intereses en ahorros socios)
                                                    Pv_CodigoError  );
            
            if Pv_CodigoError is not null then
               rollback;
               Pv_CodigoError := 'Error 2. ' || sqlerrm;               
               insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_PROV_INT_PLAZOS_FIJOS','Provision de Interes de Plazos Fijos..',Pv_CodigoError,sysdate);
               commit;
               return;
            end if;                                                     
      EXCEPTION WHEN OTHERS THEN
              rollback;
              Pv_CodigoError := 'Error 3. ' || sqlerrm;               
              insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_PROV_INT_PLAZOS_FIJOS','Provision de Interes de Plazos Fijos..',Pv_CodigoError,sysdate);
              commit;
              return;
      END;

  END LOOP;

  insert into PROCESOS_DIARIOS_EXITO values ('P_CONT_PROV_INT_PLAZOS_FIJOS','Finalizo proceso correctamente',Pd_FechaSistema);                     

  exception when others then
        dbms_output.put_line(sqlerrm);
        Pv_CodigoError := 'Atencion. Error '||sqlerrm;
        rollback;
        insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_PROV_INT_PLAZOS_FIJOS','Provision de Interes de Plazos Fijos..',Pv_CodigoError,sysdate);
        commit;
  /*
  set serveroutput on
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.P_CONT_PROV_INT_CERTDEP ( sysdate,e );
    dbms_output.put_line(e);
  end;
  */  
  END P_CONT_PROV_INT_CERTDEP;


  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CONT_VENC_CERTDEP (Pd_FechaSistema1  in  Date,
                                      Pv_Codigoerror   out Varchar2 )
  IS
    Pn_ActividadFinanciera  Number:=0;
    Pn_Producto             Number:=0;
    Pn_Moneda               Number:=1;
    Pn_TipoCliente          Number:=0;
    Ln_NumeroTrx            Number;
    Ln_Total_capital        Number:=0;
    Ln_Total_interes        Number:=0;
    Ln_Total_general        Number:=0;
    Ln_TipoDoc              Number;
    Lv_ComConcepto          Varchar2(200);
    Lv_ComEstado            Varchar2(1);
    Lv_RubroOTrx            Varchar2(1);
    Ln_PerCodigo            Number(4); 
    Ln_CodigoRubro          Number(3);
    Ln_Cantidad             Number := 0;    
    Ln_colocar              Number:=0;
    Pd_FechaSistema        DATE;
  BEGIN
  
  Pd_FechaSistema:=Pd_FechaSistema1;
  select TO_DATE((TO_CHAR(Pd_FechaSistema,'DD/MM/YYYY') || ' 05:00 AM'),'DD-MM-YYYY HH:MI AM') INTO Pd_FechaSistema  from dual;
  
  Pv_codigoerror:=null;
  --saco la numerotrx
      SELECT secuencia3.nextval
      INTO   Ln_NumeroTrx
      FROM   sys.dual;
      if Ln_NumeroTrx = 0 then
         pv_CodigoError := 'Atencion. No existe registro de secuencias ...';
         return;
      end if;
  --    dbms_output.put_line('secuencia ok');

  --=======================================================
  ---CONTABILIZA PLAZOS_FIJOS POR SUCURSAL
  --=======================================================

  for SUC in ( select * 
             from sifv_sucursales 
             where codigo_sucursal<>0
             order by codigo_sucursal
            ) loop
      Begin
          select   round(sum(capital),2), round(sum(interes),2)
          into     Ln_Total_capital, Ln_Total_interes
          from (
              select a.capital, a.interes,
              (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(a.codigo_socio)) ss) codigo_sucursal
              from     CAPTA_CERTIFICADOS_DEPOSITO  a, VIMACOOP.PERS_PERSONAS b        
              where    a.codigo_producto=1
              and      a.codigo_socio           = b.codigo_persona
              and      a.estado                 = 'C' 
      --        and      a.codigo_plazo=199436
              and      trunc(fecha_vencimiento) = trunc(Pd_FechaSistema)
          ) tab 
          where codigo_sucursal        = suc.codigo_sucursal;
          
      exception when others then
          Pv_CodigoError := 'Atencion. Error '||sqlerrm;
          rollback;
          insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_VENC_PLAZOS_FIJOS','Cont. de Vencimientos de Plazos Fijos.',Pv_CodigoError,Pd_FechaSistema);
          commit;
          return;
       end;
                        
       Pv_CodigoError := NULL;
       Ln_Total_general := Ln_Total_capital + Ln_Total_interes;
  --==========================================================================
  --=====        AQUI CONTABILIZA LOS PROCESOS CONTABLES    ==================

      if Ln_Total_general > 0 then
       begin
         SELECT tip_doc_codigo, com_concepto, com_estado, null, per_codigo, null
         INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
         FROM   CONF_CABECERA_PROCESOS_CONTA
         WHERE  codigo_proc_contable = 49
         AND    codigo_moneda        = Pn_Moneda
         AND    codigo_empresa       = 1;
       exception when others then
          Pv_CodigoError := 'Error 1 '||sqlerrm;
          rollback;
          insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_VENC_PLAZOS_FIJOS','Cont. de Vencimientos de Plazos Fijos.',Pv_CodigoError,Pd_FechaSistema);
          commit;
          return;
       end;
      
       begin
         INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                     Lv_ComConcepto,
                                                     Lv_ComEstado,
                                                     1,--codigo_empresa
                                                     511,--codigo_transaccion
                                                     Pn_ActividadFinanciera,
                                                     Pn_Producto,
                                                     Lv_RubroOTrx,
                                                     Ln_CodigoRubro,
                                                     Pn_Moneda,
                                                     Pn_TipoCliente,
                                                     1,--codigo_concepto
                                                     Ln_PerCodigo,
                                                     3,--codigo_usuario
                                                     ln_numerotrx,
                                                     Pd_FechaSistema,
                                                     suc.codigo_sucursal );
       exception when others then
          Pv_CodigoError := 'Error 2 '||sqlerrm;
          rollback;
          insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_VENC_PLAZOS_FIJOS','Cont. de Vencimientos de Plazos Fijos.',Pv_CodigoError,Pd_FechaSistema);
          commit;
          return;
       end;

       for conta in ( SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                      WHERE  codigo_proc_contable = 49
                      AND    codigo_moneda        = Pn_Moneda
                      AND    codigo_empresa       = 1 ) loop
           
           if conta.cue_codigo not in('21013505','25011505','21030505' ) then
              pv_codigoerror:='Cuenta Incorrecta '||conta.cue_codigo;
              return;
           end if;
           
           IF conta.cue_codigo = '21030505' then
                  Ln_colocar:=Ln_Total_capital;
           end if;      
           IF conta.cue_codigo = '25011505' then
                  Ln_colocar:=Ln_Total_interes;
           end if;      
           IF conta.cue_codigo = '21013505' then
                  Ln_colocar:=Ln_Total_general;
           end if;      
           Ln_Cantidad := Ln_Cantidad + 1;
           
           INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( conta.com_reingreso,
                                                      conta.tip_cue_codigo,
                                                      conta.cue_codigo,
                                                      conta.com_concepto,
                                                      conta.com_cre_deb,
                                                      conta.com_compromiso,
                                                      conta.com_deven_ga,
                                                      conta.com_deven_in,
                                                      conta.numero_linea,
                                                      1,--codigo_empresa
                                                      511,--codigo_transaccion que corresponde a vencimientos de plazos fijos.
                                                      Pn_ActividadFinanciera,
                                                      Pn_Producto,
                                                      null,
                                                      conta.codigo_moneda,
                                                      1,--codigo_concepto
                                                      Pn_TipoCliente,
                                                      conta.per_codigo,
                                                      ln_numerotrx, 
                                                      Ln_colocar,
                                                      Pd_FechaSistema,
                                                      suc.codigo_sucursal,
                                                      'N');
       end loop;
       Ln_Cantidad := Ln_Cantidad + 1;
       if Ln_Cantidad = 0 then
          Pv_CodigoError := 'No existe detalle de procesos contables ';
          rollback;
          insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_VENC_PLAZOS_FIJOS','Cont. de Vencimientos de Plazos Fijos.',Pv_CodigoError,Pd_FechaSistema);
          commit;
          return;
       end if;
  --==========================================================================
  --==========================================================================
  end if;
  END LOOP;

  insert into PROCESOS_DIARIOS_EXITO values ('P_CONT_VENC_PLAZOS_FIJOS','Finalizo proceso correctamente',Pd_FechaSistema);                     
  dbms_output.put_line('termino ok');

  exception when others then
       Pv_CodigoError := 'Error Final '||sqlerrm;
       rollback;
       insert into PROCESOS_DIARIOS_ERRORES values('P_CONT_VENC_PLAZOS_FIJOS','Cont. de Vencimientos de Plazos Fijos.',Pv_CodigoError,Pd_FechaSistema);
       commit;
  /*
  set serveroutput on
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.P_CONT_VENC_CERTDEP ( sysdate,e );
    dbms_output.put_line(e);
  end;
  */  
  END P_CONT_VENC_CERTDEP;


  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_RECLASIFICA_CERTIFICADOS(LV_FECHA IN DATE,PV_CODIGO_ERROR OUT VARCHAR2) 
  IS
  BEGIN
          --CERTIFICADOS DE DEPOSITO NORMALES
          FOR certificados_depositos IN (                                        SELECT (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(pl.codigo_socio)) ss) sucursal_socio,
                                        PL.CODIGO_SUCURSAL SUCURSAL_PLAZO,codigo_plazo, capital, fecha_vencimiento,(trunc(fecha_vencimiento) - trunc(LV_FECHA - 1)) ayer, c.cue_codigo codigoAyer,(trunc(fecha_vencimiento) - trunc(LV_FECHA)) hoy, d.cue_codigo codigoHoy 
                                        FROM CAPTA_CERTIFICADOS_DEPOSITO pl, 
                                        CONF_DETALLE_PROCESOS_CONTA c, 
                                        CONF_DETALLE_PROCESOS_CONTA d 
                                        WHERE codigo_act_financiera = 3 
                                        AND codigo_producto = 2 
                                        AND estado IN ('P','T') 
                                        AND PL.CLASE_POLIZA='N'
                                        AND (trunc(fecha_vencimiento) - trunc(LV_FECHA - 1)) BETWEEN c.rango_dias_ini 
                                        AND c.rango_dias_fin 
                                        AND c.codigo_proc_contable = 96 
                                        AND (trunc(fecha_vencimiento) - trunc(LV_FECHA)) BETWEEN d.rango_dias_ini 
                                        AND d.rango_dias_fin 
                                        AND d.codigo_proc_contable = 96 
                                        AND c.cue_codigo <> d.cue_codigo 
--                                            AND codigo_sucursal = sucursales.codigo_sucursal 
                                        ORDER BY codigo_plazo
                                        ) 
          LOOP 
              BEGIN
                INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES(3, -- TIP_DOC_CODIGO,
                                                         'RECLASIFICACION CERTIFICADOS', -- COM_CONCEPTO,
                                                         'P', -- COM_ESTADO,
                                                          1, -- CODIGO_EMPRESA,
                                                          524, -- CODIGO_TRANSACCION,
                                                          3, -- CODIGO_ACT_FINANCIERA,
                                                          2, -- CODIGO_PRODUCTO,
                                                          NULL, -- RUBRO_O_TRANSACCION,
                                                          NULL, -- CODIGO_RUBRO,
                                                          1, -- CODIGO_MONEDA,
                                                          1, -- CODIGO_TIPO_CLI,
                                                          0, -- CODIGO_CONCEPTO,
                                                          2008, -- PER_CODIGO,
                                                          3, -- CODIGO_USUARIO,
                                                          certificados_depositos.codigo_plazo, -- CODIGO_MOVIMIENTO,
                                                          LV_FECHA, -- COM_FECHA,
                                                          certificados_depositos.sucursal_socio -- CODIGO_SUCURSAL
                                                          );
                EXCEPTION       
                WHEN OTHERS THEN 
                     ROLLBACK;
                     dbms_output.put_line(sqlerrm);
                     Pv_Codigo_Error := 'Ha ocurrido un error en la insercion de la cabecera del asiento contable '||sqlerrm;
                     INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_RECLASIFICA_CERTIFICADOS','Ha ocurrido un error en la insercion de la cabecera del asiento contable de la reclasificacion de certificados de deposito '||certificados_depositos.sucursal_socio,LV_FECHA);
                     COMMIT;
                     return;
                END;               
               BEGIN 
                     INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                                         3, --TIP_CUE_CODIGO,
                                                         certificados_depositos.codigohoy, --CUE_CODIGO,
                                                         'RECLASIFICACION CERTIFICADOS', -- COM_CONCEPTO,
                                                         'C', -- COM_CRE_DEB,
                                                         certificados_depositos.sucursal_socio, -- COM_COMPROMISO,
                                                         0, -- COM_DEVEN_GA,
                                                         0, -- COM_DEVEN_IN,
                                                         0, -- NUMERO_LINEA,
                                                         1, -- CODIGO_EMPRESA,
                                                         524, -- CODIGO_TRANSACCION,
                                                         3, -- CODIGO_ACT_FINANCIERA,
                                                         2, -- CODIGO_PRODUCTO,
                                                         NULL, -- CODIGO_RUBRO,
                                                         1, -- CODIGO_MONEDA,
                                                         0, -- CODIGO_CONCEPTO,
                                                         1, -- CODIGO_TIPO_CLI,
                                                         2008, -- PER_CODIGO,
                                                         certificados_depositos.codigo_plazo, 
                                                         certificados_depositos.capital,
                                                         LV_FECHA, -- COM_FECHA,
                                                         certificados_depositos.sucursal_socio, --DC.CODIGO_SUCURSAL,
                                                         'N'); -- CONTABILIZADO); 
              EXCEPTION 
              WHEN OTHERS THEN 
                     rollback;
                     dbms_output.put_line(sqlerrm); 
                     Pv_Codigo_Error := 'Ha ocurrido un error en la insercion del detalle de credito del asiento contable ' ||sqlerrm; 
                     INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_RECLASIFICA_CERTIFICADOS','Ha ocurrido un error en la insercion del detalle del asiento contable reclasificacion de certificados de deposito '||certificados_depositos.codigo_plazo,LV_FECHA); 
                     COMMIT;
                     return; 
              END; 
              BEGIN 
                  INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                                           3, --TIP_CUE_CODIGO,
                                                           certificados_depositos.codigoayer, --CUE_CODIGO,
                                                           'RECLASIFICACION CERTIFICADOS', -- COM_CONCEPTO,
                                                           'D', -- COM_CRE_DEB,
                                                           certificados_depositos.sucursal_socio, -- COM_COMPROMISO,
                                                           0, -- COM_DEVEN_GA,
                                                           0, -- COM_DEVEN_IN,
                                                           0, -- NUMERO_LINEA,
                                                           1, -- CODIGO_EMPRESA,
                                                           524, -- CODIGO_TRANSACCION,
                                                           3, -- CODIGO_ACT_FINANCIERA,
                                                           2, -- CODIGO_PRODUCTO,
                                                           NULL, -- CODIGO_RUBRO,
                                                           1, -- CODIGO_MONEDA,
                                                           0, -- CODIGO_CONCEPTO,
                                                           1, -- CODIGO_TIPO_CLI,
                                                           2008, -- PER_CODIGO,
                                                           certificados_depositos.codigo_plazo, 
                                                           certificados_depositos.capital,
                                                          /*NUMERPO PLAZO FIJO,*/ -- CODIGO_MOVIMIENTO,
                                                          /*CAPITAL,*/ -- COM_VALOR,
                                                          LV_FECHA, -- COM_FECHA,
                                                          certificados_depositos.sucursal_socio, --DC.CODIGO_SUCURSAL,
                                                           'N' -- CONTABILIZADO
                                                          ); 
                EXCEPTION 
                WHEN OTHERS THEN 
                   rollback;
                   dbms_output.put_line(sqlerrm); 
                   Pv_Codigo_Error := 'Ha ocurrido un error en la insercion del detalle de debito del asiento contable ' || sqlerrm; 
                   INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_RECLASIFICA_CERTIFICADOS','Ha ocurrido un error en la insercion del detalle del asiento contable reclasificacion de certificados de deposito '||certificados_depositos.codigo_plazo,LV_FECHA); 
                   return; 
                END; 
          END LOOP;            

          --CERTIFICADOS DE DEPOSITO DESMATERIALIZADOS
          FOR certificados_depositos IN (SELECT (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(pl.codigo_socio)) ss) sucursal_socio,
                                        PL.CODIGO_SUCURSAL SUCURSAL_PLAZO,codigo_plazo, capital, fecha_vencimiento,(trunc(fecha_vencimiento) - trunc(LV_FECHA - 1)) ayer, c.cue_codigo codigoAyer,(trunc(fecha_vencimiento) - trunc(LV_FECHA)) hoy, d.cue_codigo codigoHoy 
                                        FROM CAPTA_CERTIFICADOS_DEPOSITO pl, CONF_DETALLE_PROCESOS_CONTA c, CONF_DETALLE_PROCESOS_CONTA d 
                                        WHERE codigo_act_financiera = 3 
                                        AND codigo_producto = 2 
                                        AND estado IN ('P','T') 
                                        AND PL.CLASE_POLIZA='D'
                                        AND (trunc(fecha_vencimiento) - trunc(LV_FECHA - 1)) BETWEEN c.rango_dias_ini 
                                        AND c.rango_dias_fin 
                                        AND c.codigo_proc_contable = 1552 
                                        AND (trunc(fecha_vencimiento) - trunc(LV_FECHA)) BETWEEN d.rango_dias_ini 
                                        AND d.rango_dias_fin 
                                        AND d.codigo_proc_contable = 1552 
                                        AND c.cue_codigo <> d.cue_codigo 
--                                            AND codigo_sucursal = sucursales.codigo_sucursal 
                                        ORDER BY codigo_plazo) 
          LOOP 
              BEGIN
                INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES(3, -- TIP_DOC_CODIGO,
                                                         'RECLASIFICACION CERTIFICADOS DESMATERIALIZADO', -- COM_CONCEPTO,
                                                         'P', -- COM_ESTADO,
                                                          1, -- CODIGO_EMPRESA,
                                                          524, -- CODIGO_TRANSACCION,
                                                          3, -- CODIGO_ACT_FINANCIERA,
                                                          2, -- CODIGO_PRODUCTO,
                                                          NULL, -- RUBRO_O_TRANSACCION,
                                                          NULL, -- CODIGO_RUBRO,
                                                          1, -- CODIGO_MONEDA,
                                                          1, -- CODIGO_TIPO_CLI,
                                                          0, -- CODIGO_CONCEPTO,
                                                          2008, -- PER_CODIGO,
                                                          3, -- CODIGO_USUARIO,
                                                          certificados_depositos.codigo_plazo, -- CODIGO_MOVIMIENTO,
                                                          LV_FECHA, -- COM_FECHA,
                                                          certificados_depositos.sucursal_socio -- CODIGO_SUCURSAL
                                                          );
                EXCEPTION       
                WHEN OTHERS THEN 
                     ROLLBACK;
                     dbms_output.put_line(sqlerrm);
                     Pv_Codigo_Error := 'Ha ocurrido un error en la insercion de la cabecera del asiento contable '||sqlerrm;
                     INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_RECLASIFICA_CERTIFICADOS','Ha ocurrido un error en la insercion de la cabecera del asiento contable de la reclasificacion de certificados de deposito '||certificados_depositos.sucursal_socio,LV_FECHA);
                     COMMIT;
                     return;
                END;               
               BEGIN 
                     INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                                         3, --TIP_CUE_CODIGO,
                                                         certificados_depositos.codigohoy, --CUE_CODIGO,
                                                         'RECLASIFICACION CERTIFICADOS DESMATERIALIZADO', -- COM_CONCEPTO,
                                                         'C', -- COM_CRE_DEB,
                                                         certificados_depositos.sucursal_socio, -- COM_COMPROMISO,
                                                         0, -- COM_DEVEN_GA,
                                                         0, -- COM_DEVEN_IN,
                                                         0, -- NUMERO_LINEA,
                                                         1, -- CODIGO_EMPRESA,
                                                         524, -- CODIGO_TRANSACCION,
                                                         3, -- CODIGO_ACT_FINANCIERA,
                                                         2, -- CODIGO_PRODUCTO,
                                                         NULL, -- CODIGO_RUBRO,
                                                         1, -- CODIGO_MONEDA,
                                                         0, -- CODIGO_CONCEPTO,
                                                         1, -- CODIGO_TIPO_CLI,
                                                         2008, -- PER_CODIGO,
                                                         certificados_depositos.codigo_plazo, 
                                                         certificados_depositos.capital,
                                                         LV_FECHA, -- COM_FECHA,
                                                         certificados_depositos.sucursal_socio, --DC.CODIGO_SUCURSAL,
                                                         'N'); -- CONTABILIZADO); 
              EXCEPTION 
              WHEN OTHERS THEN 
                     rollback;
                     dbms_output.put_line(sqlerrm); 
                     Pv_Codigo_Error := 'Ha ocurrido un error en la insercion del detalle de credito del asiento contable ' ||sqlerrm; 
                     INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_RECLASIFICA_CERTIFICADOS','Ha ocurrido un error en la insercion del detalle del asiento contable reclasificacion de certificados de deposito '||certificados_depositos.codigo_plazo,LV_FECHA); 
                     COMMIT;
                     return; 
              END; 
              BEGIN 
                  INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                                           3, --TIP_CUE_CODIGO,
                                                           certificados_depositos.codigoayer, --CUE_CODIGO,
                                                           'RECLASIFICACION CERTIFICADOS DESMATERIALIZADO', -- COM_CONCEPTO,
                                                           'D', -- COM_CRE_DEB,
                                                           certificados_depositos.sucursal_socio, -- COM_COMPROMISO,
                                                           0, -- COM_DEVEN_GA,
                                                           0, -- COM_DEVEN_IN,
                                                           0, -- NUMERO_LINEA,
                                                           1, -- CODIGO_EMPRESA,
                                                           524, -- CODIGO_TRANSACCION,
                                                           3, -- CODIGO_ACT_FINANCIERA,
                                                           2, -- CODIGO_PRODUCTO,
                                                           NULL, -- CODIGO_RUBRO,
                                                           1, -- CODIGO_MONEDA,
                                                           0, -- CODIGO_CONCEPTO,
                                                           1, -- CODIGO_TIPO_CLI,
                                                           2008, -- PER_CODIGO,
                                                           certificados_depositos.codigo_plazo, 
                                                           certificados_depositos.capital,
                                                          /*NUMERPO PLAZO FIJO,*/ -- CODIGO_MOVIMIENTO,
                                                          /*CAPITAL,*/ -- COM_VALOR,
                                                          LV_FECHA, -- COM_FECHA,
                                                          certificados_depositos.sucursal_socio, --DC.CODIGO_SUCURSAL,
                                                           'N' -- CONTABILIZADO
                                                          ); 
                EXCEPTION 
                WHEN OTHERS THEN 
                   rollback;
                   dbms_output.put_line(sqlerrm); 
                   Pv_Codigo_Error := 'Ha ocurrido un error en la insercion del detalle de debito del asiento contable ' || sqlerrm; 
                   INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_RECLASIFICA_CERTIFICADOS','Ha ocurrido un error en la insercion del detalle del asiento contable reclasificacion de certificados de deposito DESMATERIALIZADO'||certificados_depositos.codigo_plazo,LV_FECHA); 
                   return; 
                END; 
       END LOOP;            

    INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_RECLASIFICA_CERTIFICADOS',' Conluyo satisfactoriamente la reclasificacion de certificados de deposito' ,LV_FECHA);
  EXCEPTION 
  WHEN OTHERS THEN 
       rollback;
       dbms_output.put_line(sqlerrm); 
       Pv_Codigo_Error := 'Ha ocurrido un error en la reclasificacion de certificados de deposito' || sqlerrm; 
       INSERT INTO PROCESOS_DIARIOS_EXITO VALUES ('P_RECLASIFICA_CERTIFICADOS','Ha ocurrido un error en la reclasificacion de certificados de deposito ',LV_FECHA); 
       return;    
  /*
  set serveroutput on
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.P_RECLASIFICA_CERTIFICADOS ( e );
    dbms_output.put_line(e);
  end;
  */  
  END P_RECLASIFICA_CERTIFICADOS;

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_RECAR_WOCCU( PD_FECHA IN DATE, PV_ERR OUT VARCHAR2) 
  IS
    PV_ESTADO_CARPRI        VARCHAR2(2):=NULL;
    LN_DIAS_DECLARA_VENCIDO NUMBER:=0;
    PN_CODIGO_PRODUCTO      NUMBER:=0;
  begin
   PV_ERR:=NULL;      
       FOR C IN (SELECT DISTINCT (NUMERO_CREDITO)  FROM CRED_HISTORIAL_REC_CARTERA
          WHERE trunc(fgenera)=PD_FECHA)
  --        AND NUMERO_CREDITO=5959)
       LOOP   
          LN_DIAS_DECLARA_VENCIDO :=0;
          PN_CODIGO_PRODUCTO      :=0;

          SELECT CODIGO_PRODUCTO INTO PN_CODIGO_PRODUCTO
          FROM CRED_CREDITOS
          WHERE NUMERO_CREDITO=C.NUMERO_CREDITO
          AND CODIGO_EMPRESA=1;      
          
          IF PN_CODIGO_PRODUCTO = 3 THEN
             LN_DIAS_DECLARA_VENCIDO := 90;
          ELSE
             LN_DIAS_DECLARA_VENCIDO := 30;
          END IF;
                     
          PV_ESTADO_CARPRI:=NULL;
          UPDATE CRED_HISTORIAL_REC_CARTERA SET ESTADO_CARPRI='A',DIASPRI = NULL        
          WHERE TRUNC(FGENERA)=PD_FECHA
          AND NUMERO_CREDITO=C.NUMERO_CREDITO;

          UPDATE CRED_HISTORIAL_REC_CARTERA set DIASPRI=DIASSEG
          WHERE trunc(fgenera)=PD_FECHA
          and trunc(fecfin)<PD_FECHA
          and numero_credito=C.NUMERO_CREDITO;

          UPDATE CRED_HISTORIAL_REC_CARTERA set ESTADO_CARPRI='E' 
          WHERE trunc(fgenera)=PD_FECHA
          and diaspri>LN_DIAS_DECLARA_VENCIDO
          and numero_credito=C.NUMERO_CREDITO;
          
          BEGIN
            SELECT ESTADO_CARPRI INTO PV_ESTADO_CARPRI FROM CRED_HISTORIAL_REC_CARTERA
            WHERE NUMERO_CREDITO=C.NUMERO_CREDITO
            AND TRUNC(FGENERA)=PD_FECHA
            AND ESTADO_CARPRI<>'A'
            AND ROWNUM = 1;
          EXCEPTION WHEN NO_DATA_FOUND THEN
            PV_ESTADO_CARPRI:='A';
          END;  
          UPDATE CRED_HISTORIAL_REC_CARTERA set DIASPRI=DIASPRI-LN_DIAS_DECLARA_VENCIDO
          WHERE trunc(fgenera)=PD_FECHA
          and trunc(fecfin)<PD_FECHA
          AND DIASPRI>0
          and numero_credito=C.NUMERO_CREDITO;

          IF PV_ESTADO_CARPRI = 'A' THEN
            UPDATE CRED_HISTORIAL_REC_CARTERA set DIASPRI=1,ESTADO_CARPRI='I'
            WHERE trunc(fgenera)=PD_FECHA
            and trunc(fecfin)<PD_FECHA
            and diaspri<0
            and numero_credito=C.NUMERO_CREDITO;
          ELSE
            UPDATE CRED_HISTORIAL_REC_CARTERA set DIASPRI=1,ESTADO_CARPRI='D'
            WHERE trunc(fgenera)=PD_FECHA
            and trunc(fecfin)<PD_FECHA
            and diaspri<0
            and numero_credito=C.NUMERO_CREDITO;          
          END IF;

          IF PV_ESTADO_CARPRI = 'E' THEN
            UPDATE CRED_HISTORIAL_REC_CARTERA SET ESTADO_CARPRI='D'        
            WHERE NUMERO_CREDITO=C.NUMERO_CREDITO
            AND TRUNC(FGENERA)=PD_FECHA
            AND ESTADO_CARPRI = 'A';
          END IF;
          
          IF PV_ESTADO_CARPRI = 'A' THEN
            UPDATE CRED_HISTORIAL_REC_CARTERA SET ESTADO_CARPRI='I'        
            WHERE NUMERO_CREDITO=C.NUMERO_CREDITO
            AND TRUNC(FGENERA)=PD_FECHA
            AND ESTADO_CARPRI = 'A';
          END IF;

          UPDATE CRED_HISTORIAL_REC_CARTERA set DIASPRI=DIASSEG
          WHERE trunc(fgenera)=PD_FECHA
          AND DIASPRI IS NULL
          and numero_credito=C.NUMERO_CREDITO;
      END LOOP;
      INSERT INTO PROCESOS_DIARIOS_EXITO VALUES('P_RECAR_WOCCU','OK. RECLASIFICACION CARTERA DE WOCCU',SYSDATE);
      PV_ERR:=NULL;
  EXCEPTION WHEN OTHERS THEN
    PV_ERR:=SQLERRM;
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_RECAR_WOCCU','RECLASIFICACION DE CARTERA DE WOCCU',PV_ERR,sysdate);
    commit;    
  /*
  set serveroutput on
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.P_RECAR_WOCCU ( trunc(sysdate-1),e );
    dbms_output.put_line(e);
  end;
  */  
  end P_RECAR_WOCCU;

  --===================================================================================================
  --===================================================================================================
  --Proceso de notificacion de creditos vencidos
  procedure P_NOTCEVEN(Pv_Error out Varchar2)is
    ln_totc number(16,2);
    ln_tota number(16,2);
    lv_celu varchar2(50);
    ln_ultnot number;
  begin
    --RETURN;
    select nvl(max(NUMERO_NOTIFICACION),0) + 1
    INTO ln_ultnot
    from CRED_NOTIFICACIONES_CREDITO;

    for c in(
      select numero_credito,ORDENCAL ORDEN,FECFINCAL,SALDOCAP,captot
      from
      (
          SELECT NUMERO_CREDITO,ORDENCAL,CAPITALCAL saldocap,FECFINCAL,
          (select capital from CRED_TABLA_AMORTIZA_CONTRATADA i
          where i.numero_credito=a.numero_credito
          and i.orden=a.ordencal) captot
          FROM CRED_TABLA_AMORTIZA_VARIABLE a
          where estadocal='P' and TRUNC(FECFINCAL)<=trunc(sysdate)
          AND (NUMERO_CREDITO,ORDENCAL) IN
          (
           SELECT NUMERO_CREDITO,MIN(ORDENCAL)
           FROM CRED_TABLA_AMORTIZA_VARIABLE
           WHERE ESTADOCAL='P' and TRUNC(FECFINCAL)<=trunc(sysdate)
           GROUP BY NUMERO_CREDITO
          )
          and (trunc(sysdate) - TRUNC(FECFINCAL)) between 2 and 8
          AND  capitalcal>1
          and (numero_credito,ORDENCAL)
          not in
          (select numero_credito,ORDENCAL from CRED_CREDITOS_CON_NOTIFICACION)
          and (numero_credito,ORDENCAL)
          not in
          (select numero_credito,ORDENCAL from CRED_CREDITOS_OMITIDOS)
          AND NUMERO_CREDITO NOT IN
          (
            SELECT NUMERO_CREDITO FROM CRED_CREDITOS
            WHERE  JUDICIAL='S'
          )
      )
      where (saldocap/captot)>=0.85
    ) loop
    /*
      select nvl(mcli_telefono_celular,'.')
      into lv_celu
      from
      (
        select mcli_telefono_celular
        from SOCIOS_DIRECCIONES
        where codigo_socio=(select codigo_socio from CRED_CREDITOS where numero_credito=c.numero_credito)
        order by fecha_ingreso desc
      )where rownum=1;*/
      
      select numero
      into lv_celu
      from vimacoop.pers_telefonos_movil
      where codigo_persona=(select codigo_socio from CRED_CREDITOS where numero_credito=c.numero_credito);
       
--      DBMS_OUTPUT.put_line(lv_celu);
      if length(trim(lv_celu))=9 then
        --Saco los valores pendientes de pago
        select sum(round(nvl(capitalcal,0),2) + round(nvl(interescal,0),2) +
        round(nvl(moracal,0),2) + round(nvl(rubroscal,0),2))
        into ln_tota
        from CRED_TABLA_AMORTIZA_VARIABLE
        where numero_Credito=c.numero_credito
        and estadocal='P'
        and trunc(fecfincal)<=trunc(sysdate);

        select round(nvl(costo_judicial,0),2) +
          round(nvl(notificaciones,0),2) +
          round(nvl(gestion_cobro,0),2)
        into ln_totc
        from CRED_CREDITOS
        where numero_credito=c.numero_credito;
        --genero la notificacion telefonica


        insert into CRED_NOTIFICACIONES_CREDITO values(c.numero_credito,
          1,--CODIGO_EMPRESA
          ln_ultnot,--NUMERO_NOTIFICACION
          sysdate,--FECHA
          2,--VALOR
          0,--ABONO
          1,--ORDNOTIFICA
          'Por mensaje de texto',--OBSERVACIONES_E
          'enviado el' || to_char(sysdate,'dd/mm/yyyy'),--OBSERVACIONES_R
          3,--USUARIO_E
          3,--USUARIO_R
          0,-- CAPITAL_MORA,
          0,-- VALOR_MORA,
          0,-- DIAS_MORA,
          'R',-- ESTADO,
          'T',--TIPO
          null,-- fecha compromiso de pago del socio
          '3'
        );
        ln_ultnot := ln_ultnot + 1;

        insert into CRED_CREDITOS_CON_NOTIFICACION values(c.numero_credito,c.orden,sysdate,ln_tota+ln_totc,trim(lv_celu));
      end if;
    end loop;
    PV_ERROR:=null;
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:=SQLERRM;
    DBMS_OUTPUT.PUT_LINE(SQLERRM);
  END;


  --===================================================================================================
  --===================================================================================================

  PROCEDURE PTES_INFORME(Pd_fecCorte in date,Pv_CodigoError out Varchar2)
  IS
    ld_fecini Date;
    LV_DIA    VARCHAR2(25);
  BEGIN
    lv_dia:=to_char(Pd_fecCorte,'DAY');
    dbms_output.put_line(lv_dia||'|');  
  --  IF (UPPER(TRIM(LV_DIA)) IN ('DOMINGO','SUNDAY')) THEN
  --        Pd_fecCorte:=SYSDATE-1;
          ld_fecini:=trunc(Pd_fecCorte);
          Pv_CodigoError:=null;
          --Borro los datos anteriores
          DELETE FROM TES_HISVALORES WHERE trunc(FECHA_CORTE)= trunc(Pd_fecCorte);
          --Creditos efectuados en la semana
          for c in (select codigo_sucursal,sum(monto_real) valor,count(*) cuantos 
            from CRED_CREDITOS
            where estado_cred in ('L','C')
            and trunc(fecha_credito)>=trunc(ld_fecini)
            and trunc(fecha_credito)<=trunc(Pd_fecCorte)
            group by codigo_sucursal
            order by codigo_sucursal
          ) loop
            insert into TES_HISVALORES values(Pd_fecCorte,c.codigo_sucursal,'CE',c.valor);
            insert into TES_HISVALORES values(Pd_fecCorte,c.codigo_sucursal,'NC',c.cuantos);  
          end loop;
          --Pagos Realizados en la semana
          for c in (select c.codigo_sucursal,sum(capital) valor from CRED_CABECERA_PAGOS_CREDITO p,CRED_CREDITOS c
            where p.numero_credito=c.numero_credito
            and trunc(fecha)>=trunc(ld_fecini)
            and trunc(fecha)<=trunc(Pd_fecCorte)
            group by c.codigo_sucursal
            order by codigo_sucursal
          )loop
            insert into TES_HISVALORES values(Pd_fecCorte,c.codigo_sucursal,'CC',c.valor);
          end loop;
          --Saldos de la cuentas a la fecha de corte
          for c in(
            select sucursal_socio,sum(decode(codigo_producto,2,1,0)) ns,
            sum(decode(codigo_producto,1,saldo_total,0)) ah,
            sum(decode(codigo_producto,2,saldo_total,0)) ce,
            sum(case when codigo_producto in (3,4) then saldo_total else 0 end) ja
            from CAPTA_SALDOS_DIARIOS_CUENTAS 
            where trunc(fecha)=trunc(Pd_fecCorte)
            and codigo_estado=1
            group by sucursal_socio
            order by sucursal_socio
          )loop
            insert into TES_HISVALORES values(Pd_fecCorte,c.sucursal_socio,'NS',c.ns);
            insert into TES_HISVALORES values(Pd_fecCorte,c.sucursal_socio,'A',c.ah);
            insert into TES_HISVALORES values(Pd_fecCorte,c.sucursal_socio,'C',c.ce);
            insert into TES_HISVALORES values(Pd_fecCorte,c.sucursal_socio,'JA',c.ja);
          end loop;
          --Saldos de la cartera a la fecha de corte
          for c in(  SELECT codigo_sucursal,sum(CAPITAL-CAPITALPAGSEG) valor
            FROM CRED_HISTORIAL_REC_CARTERA
            WHERE TRUNC(FGENERA)=trunc(Pd_fecCorte)
            AND CAPITAL>CAPITALPAGSEG
            group by codigo_sucursal
            order by codigo_sucursal
          )loop
            insert into TES_HISVALORES values(Pd_fecCorte,c.codigo_sucursal,'SC',c.valor);
          end loop;
        --Saldos de los Plazos Fijos
          for c in(
            select codigo_sucursal,sum(capital) valor from CAPTA_CERTIFICADOS_DEPOSITO
            where trunc(fecha_captacion)<=trunc(Pd_fecCorte)
            and trunc(fecha_vencimiento)>trunc(Pd_fecCorte)
            group by codigo_sucursal
            order by codigo_sucursal
          )loop
              insert into TES_HISVALORES values(Pd_fecCorte,c.codigo_sucursal,'PF',c.valor);
          end loop;
        --Numero de Creditos pendientes
          for c in(
            select codigo_sucursal,count(*) valor from
            (
            select distinct codigo_sucursal,numero_credito 
            from CRED_HISTORIAL_REC_CARTERA
            where trunc(fgenera)=trunc(Pd_fecCorte)
            and CAPITAL>CAPITALPAGSEG
            )group by codigo_sucursal
            order by codigo_sucursal
          )loop
              insert into TES_HISVALORES values(Pd_fecCorte,c.codigo_sucursal,'CP',c.valor);
          end loop;
        
        --Cartera Morosa
          for c in(
          SELECT H.codigo_SUCURSAL,h.RANGO_CARTERA,sum(CAPITAL_enmora) valor
          FROM CRED_HISTORIAL_CREDITOS H
          WHERE trunc(H.FECHA_GENERA)= trunc(Pd_fecCorte)
          AND ROUND(H.DIAS_EM,2)>0 
          group by h.codigo_SUCURSAL,h.RANGO_CARTERA
          ORDER BY h.codigo_SUCURSAL,h.RANGO_CARTERA
          )loop
                insert into TES_HISVALORES values(Pd_fecCorte,c.codigo_sucursal,
                decode(c.rango_cartera,7,'ME7',
                8.15,'8_15',
                16.30,'16_30',
                31.60,'31_60',
                61.00,'MA60',to_char(c.rango_cartera))
                ,c.valor);
          end loop;
        
        
     COMMIT;
  --  END IF;  
  EXCEPTION WHEN OTHERS THEN
    ROLLBACK;
    Pv_CodigoError:=SQLERRM;
  END PTES_INFORME;

  /*
  set serveroutput on;
  declare 
  lv_e varchar2(500);
  begin
  PK_PROCESOS_AUTOMATICOS.PTES_INFORME(TRUNC(SYSDATE-1),lv_e);
  dbms_output.put_line(nvl(lv_e,'OK'));
  end;
  /
  select * from TES_HISVALORES 
  where trunc(FECHA_CORTE)=TRUNC(SYSDATE-1)
  and codigo_sucursal=1
  order by codigo_sucursal,id
  /
  */

--===================================================================
    procedure P_CUADRE_SALDOS_CRED(PV_ERROR  OUT varchar2) 
    is
        ln_creditos_mal     number;
    begin
        select count(*) 
        into ln_creditos_mal
        from (
              SELECT 'CREDITO CON ERROR:' MENSAJE,CODIGO_SOCIO,NUMERO_CREDITO,SALDO_CRED,SALDO_TABLA,round(SALDO_CRED,2)-round(SALDO_TABLA,2) DIFERENCIA,
              ESTADO_CRED
              FROM (
                  SELECT CODIGO_SOCIO,NUMERO_CREDITO,MONTO_REAL,MONTO_REAL-
                  (SELECT SUM(CAPITAL) FROM CRED_CABECERA_PAGOS_CREDITO WHERE NUMERO_CREDITO=CC.NUMERO_CREDITO) SALDO_CRED,
                  NVL((SELECT SUM(CAPITALCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE WHERE ESTADOCAL='P' AND NUMERO_CREDITO=CC.NUMERO_CREDITO),0) SALDO_TABLA,
                  ESTADO_CRED
                  FROM CRED_CREDITOS CC
                  WHERE ESTADO_CRED in ('L','C')
              ) WHERE round(SALDO_CRED,2)<>round(SALDO_TABLA,2)
        ) tab
        where numero_credito not in
        (select numero_credito from cred_creditos_excentos_control)        
        and  abs(diferencia)>0.05 ;  

        if ln_creditos_mal>0 then 
            pv_error:='-PK_PROCESOS_AUTOMATICOS.P_CUADRE_SALDOS_CRED- Existen Creditos con inconsistencia de saldos de la deuda....';
            rollback;
            insert into PROCESOS_DIARIOS_ERRORES values('P_CUADRE_SALDOS_CRED','CUADRE DE SALDOS DE CREDITOS',pv_error,sysdate);
            commit; 
            return;
        end if;
        --todo ok.
        INSERT INTO PROCESOS_DIARIOS_EXITO VALUES('P_CUADRE_SALDOS_CRED','OK. CUADRE SALDOS DE CREDITOS',SYSDATE);
        pv_error:=NULL;
        
    exception when others then
        pv_error:='-PK_PROCESOS_AUTOMATICOS.P_CUADRE_SALDOS_CRED- Error General...' || sqlerrm;
        rollback;
        insert into PROCESOS_DIARIOS_ERRORES values('P_CUADRE_SALDOS_CRED','CUADRE DE SALDOS DE CREDITOS',pv_error,sysdate);
        commit; 
    end P_CUADRE_SALDOS_CRED;
    

--===================================================================
  PROCEDURE P_EJECUTA_PROCESOS
  IS 
    Lv_HoraInicio               varchar2(100):=null;
    Lv_HoraFin                  varchar2(100):=null;
    Lv_HoraInicioGen            varchar2(100):=null;
    Lv_HoraFin_Gen              varchar2(100):=null;
    Lv_Estado                   varchar2(1):=null;
    Lv_E                        varchar2(1000):=null;
    c_sqlstm                    integer;
    Ok                          integer;
    Ln_ValidaProcesoAnterior    NUMBER:=0;
    Ln_ejecutado_proceso        number:=0;
    Ln_CodigoCtasProvI          number:=0;
    Ln_CodigoCtasProvF          number:=0;
  BEGIN

    --VERIFICA SI SE HA CORRIDO LOS PROCESOS EL DIA DE HOY
    BEGIN
        SELECT count(*) 
        into Ln_ejecutado_proceso 
        FROM sifv_control_procesos_auto
        where PRAU_CODIGO=99 
        AND TRUNC(FECHA_PROCESO) = TRUNC(SYSDATE);
    EXCEPTION WHEN NO_DATA_FOUND THEN
        Ln_ejecutado_proceso := 0;      
    END;  

    if Ln_ejecutado_proceso > 0 then
        delete 
        FROM sifv_control_procesos_auto
        where PRAU_CODIGO=101;
          
        insert into sifv_control_procesos_auto values (101, --se intenta ejecutar nuevamente los procesos automaticos
                                                       'Se intenta ejecutar nuevamente los procesos automaticos.. ' ||SYSDATE,
                                                       '00:00:00',
                                                       '00:00:00',
                                                       sysdate,
                                                       'E',
                                                       sysdate);
        --envia mensaje para notificar el error.
        P_ENVIA_MENSAJES('Ya esta generado los procesos automaticos y esta intentado ejecutar nuevamente el proceso ...' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss'));
        --
        c_sqlstm := dbms_sql.open_cursor;
        dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
        Ok := dbms_sql.execute ( c_sqlstm );
        

        return;
    end if;     
       
    --VALIDO SI CORRIO LOS PROCESOS EL DIA ANTERIOR
    BEGIN
      SELECT PRAU_CODIGO 
      into Ln_ValidaProcesoAnterior 
      FROM sifv_control_procesos_auto
      where PRAU_CODIGO=99 
      AND TRUNC(FECHA_PROCESO) = TRUNC(SYSDATE-1);
    EXCEPTION WHEN NO_DATA_FOUND THEN
      Ln_ValidaProcesoAnterior := 0;      
    END;  
    if Ln_ValidaProcesoAnterior <> 99 then
        insert into sifv_control_procesos_auto values (100, --no corrio los procesos del dia anterior
                                                       'No se ejecutaron los proceso del dia '|| to_char(SYSDATE-1),
                                                       '00:00:00',
                                                       '00:00:00',
                                                       sysdate,
                                                       'E',
                                                       sysdate);
        --envia mensaje para notificar el error.
        P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss'));
        --
        c_sqlstm := dbms_sql.open_cursor;
        dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
        Ok := dbms_sql.execute ( c_sqlstm );
        
   
        return;
    end if;       


    --CONTINUA LA EJECUCION NORMALMENTE   
    Lv_HoraInicioGen := to_char(sysdate,'hh24:mi:ss');
    FOR C IN (SELECT * FROM SIFV_PROCESOS_AUTOMATICOS
              WHERE 
              ESTADO = 'A'--SOLO LOS PROCESOS ACTIVOS
              ORDER BY PRAU_ORDEN)
    LOOP
      Lv_HoraInicio :=NULL;
      Lv_HoraFin    :=NULL;
      Lv_Estado     :=NULL;
      Lv_E          :=NULL;
      BEGIN
        SELECT ESTADO INTO LV_ESTADO 
        from SIFV_CONTROL_PROCESOS_AUTO 
        WHERE PRAU_CODIGO=C.PRAU_CODIGO
        AND TRUNC(FECHA_EJECUCION) = TRUNC(SYSDATE);
      EXCEPTION WHEN NO_DATA_FOUND THEN
        LV_ESTADO := null;
      END;    
      --PAGOS AUTOMATICOS(CORRE CON LA FECHA DEL SERVIDOR)
      IF C.PRAU_CODIGO = 1 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_PAGCREAUT(LV_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);

                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --        
                                                               
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );

                        return;        
          end if;      
      END IF;      
      
      --RESPALDA CRED_TABLA_AMORTIZA_VARIABLE PENDIENTES
      IF C.PRAU_CODIGO = 2 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_RESACP(trunc(sysdate-1),lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --  
                                                                               
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --HISTORIAL DE PRESTAMOS
      IF C.PRAU_CODIGO = 3 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_HISTORIAL_PRESTAMOS(trunc(sysdate-1),lv_e,false);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);

                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --  
                                                                               
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --HISTORIAL DE MOVIMIENTOS(CAPTACIONES) POR SUCURSAL DEL SOCIO
      IF C.PRAU_CODIGO = 4 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_HISMOVSUCSOCIO(SYSDATE-1,Lv_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);

                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 

                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --GENERA EL REPORTE DE CREDIREPORT
      IF C.PRAU_CODIGO = 5 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CREDIREPORT(trunc(sysdate-1),lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --CIERRE DE CUENTAS DE CAPTACIONES Y ACTUALIZACION DE SALDOS
      IF C.PRAU_CODIGO = 6 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_ACTUALIZA_CUENTAS(trunc(sysdate-1),lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );

                --================================================
                --================================================
                --ejecuta el proceso desde esta parte porq es necesario 
                --q se genere cada fin de mes 
                --Garantias de COSEDE
                COOPCREA.P_CONTAB_GARANTIAS_COSEDE(1,TRUNC(SYSDATE),lv_e);
                IF lv_e is null then
                   commit;
                end if;
                --================================================
                --================================================
                
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                                                               
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --SUBE LA CONTABILIDAD GENERAL DE TRANSACCIONES
      IF C.PRAU_CODIGO = 7 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_SUBECONT(trunc(sysdate-1),trunc(sysdate-1),LV_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
      
                --insert into PROCESOS_DIARIOS_ERRORES values('P_SUBECONT','Sube Asientos Contables..',lv_e,sysdate);
      
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --RECLASIFICACION DE CARTERA
      
      IF C.PRAU_CODIGO = 8 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.p_reclasifica_cartera(SYSDATE,lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      
      
      
      --PROVISION DE INTERES DE CUENTAS DE CAPTACIONES
      IF C.PRAU_CODIGO = 9 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');

            --si es q tiene dato quiere decir q se va a provisionar todas las cuentas
            --tanto las cuentas normales como las cuentas inactivas
            begin
              SELECT 1,3 
              into Ln_CodigoCtasProvI,Ln_CodigoCtasProvF 
              FROM Con_Parametros
              WHERE PAR_MODULO='PROV'
              AND PAR_TEXTO='S' 
              AND PER_CODIGO=to_char(sysdate,'yyyy');
            exception when no_data_found then
              Ln_CodigoCtasProvI:=1;
              Ln_CodigoCtasProvF:=1;
            end;    

            PK_PROCESOS_AUTOMATICOS.P_PROVISION_INTERES_CUENTAS( 1, 
                                                                 sysdate, 
                                                                 Ln_CodigoCtasProvI,
                                                                 Ln_CodigoCtasProvF, 
                                                                 Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --PROVISIONA INTERES DE CREDITOS
      IF C.PRAU_CODIGO = 10 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CALCULA_INTERES_CREDITOS( 1, sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --VERIFICA VENCIMIENTOS DE PAGO DE AHORRO PROGRAMADO
      IF C.PRAU_CODIGO = 11 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CALCULA_AHORRO_PROGRAMADO( 1, sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --CONTABILIZA LA PROVISION DE INTERES DE CREDITOS
      IF C.PRAU_CODIGO = 12 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CONTAB_PROV_PRES( sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --PROVISION DE INTERES DE CERTIFICADOS DE DEPOSITO
      IF C.PRAU_CODIGO = 13 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_REGISTRA_PROVISION_CERTDEP( 1,SYSDATE, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --ACREDITACION DE INTERES MENSUAL DE CERTIFICADOS DE DEPOSITO
      IF C.PRAU_CODIGO = 14 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_ACREDITA_INT_MENSUAL_CERTDEP( 1,SYSDATE, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --VENCIMIENTO DE CERTIFICADOS DE DEPOSITO
      IF C.PRAU_CODIGO = 15 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_VENCIMIENTO_CERTIFICADOS( 1,SYSDATE, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --CONTABILIZA LA PROVISION DE INTERES DE CERTIFICADOS DE DEPOSITO
      IF C.PRAU_CODIGO = 16 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CONT_PROV_CERT_DEPOSITO( sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --CONTABILIZA LA PROVISION DE INTERES DE CAPTACIONES
      IF C.PRAU_CODIGO = 17 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CONT_PROV_INT_CAPTACIONES( sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --CONTABILIZA LOS VENCIMIENTOS DE CERTIFICADOS DE DEPOSITO
      IF C.PRAU_CODIGO = 18 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CONT_VENC_CERTDEP( sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --RECLASIFICACION DE CERTIFICADOS DE DEPOSITO
      IF C.PRAU_CODIGO = 19 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_RECLASIFICA_CERTIFICADOS( SYSDATE,Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --REPORTE GERENCIA DE TESORERIA
      IF C.PRAU_CODIGO = 20 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.PTES_INFORME(TRUNC(SYSDATE-1),lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      
       ----pago de credito en base a garantia de poliza ------------------
      IF C.PRAU_CODIGO = 21 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            P_PAGCRE_POLIZA(3,lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

        --creado el 17 de FEBRERO 2018
      IF C.PRAU_CODIGO = 24 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            P_GESTION_COBRO_POR_CUOTA(LV_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;    
      
      --Mod. 26/04/2018 --envia creditos a estado pre-judicial
      IF C.PRAU_CODIGO = 25 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');

            pk_credito.p_genera_prejudicial(1, --pn_codigo_empresa
                                            3, --pn_codigo_usuario,
                                            sysdate, --
                                            Lv_E -- => :pv_error
                                            );
                                              
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      
      --  
      --CONTABILIZA LA PROVISION DE INTERES X MORA --30/11/2018
      IF C.PRAU_CODIGO = 27 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CONTAB_PROV_MORA(sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --TRANSF AHORRO PROGRAMADO A AHORRO VISTA
      IF C.PRAU_CODIGO = 28 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_TRANSF_AHO_PROG_A_AHO_VISTA(1, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --PROVISION AHORRO MOVIL
      IF C.PRAU_CODIGO = 29 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_AHORRO_MOVIL.P_PROVISION_AHORRO_MOVIL(1,sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --CONTABILIZACION PROVISION AHORRO MOVIL
      IF C.PRAU_CODIGO = 30 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_AHORRO_MOVIL.P_CONT_PROV_AHORRO_MOVIL(sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --CONTABILIZACION RENOVACION AHORRO SMART
      IF C.PRAU_CODIGO = 31 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_AHORRO_MOVIL.P_RENOVA_AHORRO_MOVIL(1,sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --CONTABILIZACION RENOVACION AHORRO SMART
      IF C.PRAU_CODIGO = 32 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_AHORRO_MOVIL.P_ACREDITA_AHORRO_MOVIL('WINDOWS','SERVER',Lv_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --CONTABILIZACION CUENTAS DE ORDEN DE POLIZAS ATADAS CON CREDITO.
      IF C.PRAU_CODIGO = 33 and (Lv_Estado is null or Lv_Estado != 'N') THEN 
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CONTAB_CTAS_ORDEN_POLI_CRED(sysdate, Lv_E );
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;                                                
      
      --26/07/2020 elimina cuentas creadas desde APP-WEB y que no han realizado transacciones 
      IF C.PRAU_CODIGO = 62 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            p_elimina_cuenta_web_app(sysdate,Lv_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;
      --creado el 4/09/2020 mv.

      -- asigna cartera a usuarios del contact center creado el 9/06/2021
      IF C.PRAU_CODIGO = 75 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            pk_bandeja_cobranzas.p_asigna_contact_center(Lv_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;

--
      -- asigna cartera a usuarios cobradores creado el 17/06/2021
      IF C.PRAU_CODIGO = 76 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            pk_bandeja_cobranzas.p_asigna_oficial_cobranzas(Lv_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;

--
--
      -- Envio de estado de cuenta de cuentas electronicas 28/04/2022
      IF C.PRAU_CODIGO = 77 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            P_GENERA_EST_CUENTA_TRX_ELEC(Lv_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            --Lv_E:=null;
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;

      -- provision Fondo Smart 24/01/2022
      IF C.PRAU_CODIGO = 78 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_FONDO_SMART.P_PROVISION_FONDO_SMART(1, trunc(SYSDATE), Lv_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;
      --

      -- vencimiento Fondo Smart 24/01/2022
      IF C.PRAU_CODIGO = 79 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_FONDO_SMART.P_VENCIMIENTO_FONDO_SMART(1, trunc(SYSDATE), Lv_E);
                                                  
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;

      --creado el 17/01/2023 mv.
      IF C.PRAU_CODIGO = 85 and (Lv_Estado is null or Lv_Estado != 'N') THEN  --envia mensajes a vinculados
            Lv_HoraInicio := to_char(current_date,'hh24:mi:ss');
            --
            p_actualiza_int_anterior(current_date,Lv_E);
            --
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               current_date,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               current_date,
                                                               'E',
                                                               current_date);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(current_date,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF; 
      
     --
      IF C.PRAU_CODIGO = 89 and (Lv_Estado is null or Lv_Estado != 'N') THEN  --envia mensajes a vinculados
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            if trunc(sysdate,'MM')=trunc(sysdate) then --solo si es primer dia del mes ejecuta proceso
               pk_vinculados.p_genera_token_auto(Lv_E);
            end if;
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;
      -- fin 4/09/2020
--
      IF C.PRAU_CODIGO = 90 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.p_calcula_seguro_desgrav_nue(1,sysdate, Lv_E);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;
      
       IF C.PRAU_CODIGO = 92 and (Lv_Estado is null or Lv_Estado != 'N') THEN
         if TRUNC(CURRENT_DATE, 'DD') = TO_DATE('31-12', 'DD-MM')  then
           Lv_HoraInicio := to_char(current_date,'hh24:mi:ss');
            P_APERTURA_PERIODO_CONTABLE(1,EXTRACT(YEAR FROM CURRENT_DATE)+1);
            Lv_HoraFin := to_char(current_date,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               current_date-1,
                                                               'N',
                                                               current_date);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               current_date-1,
                                                               'E',
                                                               current_date);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(current_date,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;
          end if;
         end if; 
      END IF;
  
   
       IF C.PRAU_CODIGO = 91 and (Lv_Estado is null or Lv_Estado != 'N') THEN
         if TRUNC(CURRENT_DATE, 'DD') = TO_DATE('01-01', 'DD-MM')  then
           Lv_HoraInicio := to_char(current_date,'hh24:mi:ss');
            P_GENERA_UNIFICAR_AGENCIAS(Lv_E);
            Lv_HoraFin := to_char(current_date,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               current_date-1,
                                                               'N',
                                                               current_date);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               current_date-1,
                                                               'E',
                                                               current_date);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(current_date,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;
          end if;
         end if; 
      END IF;
  
      --mod 22 de mayo del 2019
      IF C.PRAU_CODIGO = 94 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            --
            BEGIN
                FOR C IN (SELECT *
                          FROM CAPTA_TRANSA_AUTORIZA_WEB
                          where trunc(fecha_sistema)<trunc(sysdate-1)
                          and estado not in ('A','E')
                          ) LOOP
                            PK_SERVICIOS_WEB.P_ELIMINA_ORDEN_RETIRO(C.NUMERO_AUTORIZACION,
                                                                    Lv_E);
                            if lv_e is not null then 
                               lv_e:=null;
                            end if;
                                                                 
                END LOOP;     
            EXCEPTION WHEN OTHERS THEN 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                
                Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
                
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --  
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );                                                                               
            END;
            --
            
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                           c.prau_descripcion,
                                                           Lv_HoraInicio,
                                                           Lv_HoraFin,
                                                           sysdate-1,
                                                           'N',
                                                           sysdate);
            c_sqlstm := dbms_sql.open_cursor;
            dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
            Ok := dbms_sql.execute ( c_sqlstm );

      END IF;      
      --fin 22 de mayo del 2019      
      
      --Mod. 4 de febrerodel 2019 --genera premio en tasa de ahorros para captaciones
      IF C.PRAU_CODIGO = 95 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            pk_incentivos.p_genera_premio_tasa(lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --Mod. 4 de febrerodel 2019 --elimina solicitudes de credito
      IF C.PRAU_CODIGO = 96 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            pk_procesos_automaticos.p_elimina_solicitud_cred(lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      

      --Mod. 3 de enero del 2019 --asignacion de puntos
      /* se comenta el 5/10/2021 por cambio de proceso en linea.
      IF C.PRAU_CODIGO = 97 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_INCENTIVOS.P_GENERA_PUNTOS_WEB_APP(TRUNC(SYSDATE)-1,lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      
      */
        
      --Mod. 3 de marzo del 2018 --CUADRE SALDOS CREDITOS
      IF C.PRAU_CODIGO = 98 and (Lv_Estado is null or Lv_Estado != 'N') THEN
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            PK_PROCESOS_AUTOMATICOS.P_CUADRE_SALDOS_CRED(lv_e);
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF;      
      --    
      --CAMBIO 28/04/2020 DIST. INTERES
      IF C.PRAU_CODIGO = 70 and (Lv_Estado is null or Lv_Estado != 'N') THEN --CAMBIO 28/04/2020 DIST. INTERES
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            
            p_genera_distrib_interes(sysdate, lv_e);
            
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
            end if;      
      END IF;  
      
    
      
       IF C.PRAU_CODIGO = 93 and (Lv_Estado is null or Lv_Estado != 'N') THEN 
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            lv_e:=null;
            PK_PROCESOS_AUTOMATICOS.P_CREACION_CTA_MAYOR_EDAD(lv_e);
            
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
            end if;      
      END IF;     
      
--**--
      IF C.PRAU_CODIGO = 201 and (Lv_Estado is null or Lv_Estado != 'N') THEN  --se agrega el 23/02/2022
            Lv_HoraInicio := to_char(current_date,'hh24:mi:ss');
            P_CUADRE_TRANSF_INTERNAS(current_date-1, Lv_E ); --se cuadra las transf. del dia anterior
            Lv_HoraFin := to_char(current_date,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               current_date,
                                                               'N',
                                                               current_date);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               current_date,
                                                               'E',
                                                               current_date);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(current_date,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
          end if;      
      END IF; 
--**--
      
      --CAMBIO 30/04/2021 ACTUALIZACION DE NUEVOS SEGMENTOS DE CREDITO
      IF C.PRAU_CODIGO = 0 and (Lv_Estado is null or Lv_Estado != 'N') THEN --CAMBIO 30/04/2021
            Lv_HoraInicio := to_char(sysdate,'hh24:mi:ss');
            
            P_actualiza_grupos_credito(lv_e);
            
            Lv_HoraFin := to_char(sysdate,'hh24:mi:ss');
            if lv_e is null then
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'N',
                                                               sysdate);
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
            else
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'ROLLBACK', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                insert into sifv_control_procesos_auto values (c.prau_codigo,
                                                               c.prau_descripcion,
                                                               Lv_HoraInicio,
                                                               Lv_HoraFin,
                                                               sysdate-1,
                                                               'E',
                                                               sysdate);
                --envia mensaje para notificar el error.
                P_ENVIA_MENSAJES('No se ejecutaron los proceso del dia ' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss') || ' Proc. Nro: ' || C.PRAU_CODIGO);
                --                                                                 
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                return;        
            end if;      
      END IF;      
      --    

      --    


    END LOOP;              
    Lv_HoraFin_Gen := to_char(sysdate,'hh24:mi:ss');

    insert into sifv_control_procesos_auto values (99,
                                                   'FIN PROCESO EXITO',
                                                   Lv_HoraInicioGen,
                                                   Lv_HoraFin_Gen,
                                                   sysdate,
                                                   'N',
                                                   sysdate);
    c_sqlstm := dbms_sql.open_cursor;
    dbms_sql.parse ( c_sqlstm, 'COMMIT', 1 );
    Ok := dbms_sql.execute ( c_sqlstm );
    return;        


  END P_EJECUTA_PROCESOS;
  

  --------------
  PROCEDURE P_ENVIA_MENSAJES(pv_mensaje  in varchar2) 
  IS 
      Lv_HoraInicio               varchar2(100):=null;
      Lv_HoraFin                  varchar2(100):=null;
      Lv_HoraInicioGen            varchar2(100):=null;
      Lv_HoraFin_Gen              varchar2(100):=null;
      Lv_Estado                   varchar2(1):=null;
      Lv_E                        varchar2(1000):=null;
      c_sqlstm                    integer;
      Ok                          integer;
      Ln_ValidaProcesoAnterior    NUMBER:=0;
  BEGIN  
  
      for c in(
          select numero_celular,correo_electronico,
          (select max(nombre) FROM SIFV_EMPRESAS) nombre_empresa
          from SIFV_ADMINISTRADORES_SISTEMA
      ) loop
          BEGIN
              P_MENSA_CELULAR_NUM_CEL(c.numero_celular,
                                      c.nombre_empresa || ' ' || pv_mensaje);
          EXCEPTION WHEN OTHERS THEN 
              NULL;
          END;

          --envia correo
          BEGIN 
              if c.correo_electronico is not null then 
                  p_send_mail(c.correo_electronico,
                  'Procesos Automaticos', --pv_asunto
                  'Ejecucion de los Procesos Auto.', --pv_titulo
                  pv_mensaje, --pv_cuerpo,
                  0 --pn_codigo
                  );      
              end if;                                         
          EXCEPTION WHEN OTHERS THEN
              NULL;
          END;
      end loop;  
    
  EXCEPTION WHEN OTHERS THEN 
      RETURN;
  END P_ENVIA_MENSAJES;   

  --------------
  PROCEDURE P_ELIMINA_SOLICITUD_CRED(pv_error  out varchar2) 
  IS 
  BEGIN
       --agregado el 25/11/2019
      insert into cred_audi_anula_cred_procauto 
      select tab.*, sysdate from (
          select fecha_credito, estado_cred,trunc(sysdate)-trunc(fecha_credito) dias, 
          numero_credito, nvl((select max(tiga_codigo) from cred_garantias_creditos where numero_credito=cc.numero_credito and tiga_codigo in ('03')), '99') tipo_garantia
          from cred_creditos cc where 
          numero_credito not in (select g.numero_credito from cred_garantias_creditos g where tiga_codigo in('01','02'))
          and estado_cred='P'
          and cc.numero_credito not in (
                                    149246,
                                    149285,
                                    149336,
                                    148879,
                                    148756,
                                    148773,
                                    149282,
                                    149345,
                                    149215,
                                    148901,
                                    149315,
                                    149001,
                                    148988,
                                    149002,
                                    149360,
                                    149368,
                                    149363)
      ) tab where tipo_garantia in ('03','99') and dias > 15; --03=garantes

      --
      --elimina solicitudes de credito pendientes
      update cred_creditos set estado_cred='E', 
      codigo_usuario=3
      WHERE numero_credito in 
      (
      select numero_credito from (
          select fecha_credito, estado_cred,trunc(sysdate)-trunc(fecha_credito) dias, 
          numero_credito, nvl((select max(tiga_codigo) from cred_garantias_creditos where numero_credito=cc.numero_credito and tiga_codigo in ('03')), '99') tipo_garantia
          from cred_creditos cc where 
          numero_credito not in (select g.numero_credito from cred_garantias_creditos g where tiga_codigo  in('01','02'))
          and  estado_cred='P'
          and cc.numero_credito not in (
                                    149246,
                                    149285,
                                    149336,
                                    148879,
                                    148756,
                                    148773,
                                    149282,
                                    149345,
                                    149215,
                                    148901,
                                    149315,
                                    149001,
                                    148988,
                                    149002,
                                    149360,
                                    149368,
                                    149363)
      ) tab where tipo_garantia in ('03','99') and dias > 15 --03=gatantes
      );
   
       --agregado el 25/11/2019
      insert into cred_audi_anula_cred_procauto 
      select tab.*, sysdate from (
          select fecha_credito, estado_cred,trunc(sysdate)-trunc(fecha_credito) dias, 
          numero_credito, nvl((select max(tiga_codigo) from cred_garantias_creditos where numero_credito=cc.numero_credito and tiga_codigo in ('01','02')), '99') tipo_garantia
          from cred_creditos cc where 
          estado_cred='P'
          and cc.numero_credito not in (
                                    149246,
                                    149285,
                                    149336,
                                    148879,
                                    148756,
                                    148773,
                                    149282,
                                    149345,
                                    149215,
                                    148901,
                                    149315,
                                    149001,
                                    148988,
                                    149002,
                                    149360,
                                    149368,
                                    149363)
      ) tab where tipo_garantia in ('01', '02') 
      and dias > 30; --01=hipotecario 02=prendario     
      
      update cred_creditos set estado_cred='E',
      codigo_usuario=3
      WHERE numero_credito in 
      (
      select numero_credito from (
          select fecha_credito, estado_cred,trunc(sysdate)-trunc(fecha_credito) dias, 
          numero_credito, nvl((select max(tiga_codigo) from cred_garantias_creditos where numero_credito=cc.numero_credito and tiga_codigo in ('01','02')), '99') tipo_garantia
          from cred_creditos cc where 
          estado_cred='P'
          and cc.numero_credito not in (
                                    149246,
                                    149285,
                                    149336,
                                    148879,
                                    148756,
                                    148773,
                                    149282,
                                    149345,
                                    149215,
                                    148901,
                                    149315,
                                    149001,
                                    148988,
                                    149002,
                                    149360,
                                    149368,
                                    149363)
      ) tab where tipo_garantia in ('01', '02') 
      and dias > 30 --01=hipotecario 02=prendario     
      );
   --agregado el 25/11/2019
      insert into cred_audi_anula_cred_procauto 
      select tab.*, sysdate from (
          select fecha_credito,estado_cred,
          nvl((select trunc(sysdate)-max(trunc(fecha)) from Cred_Auditoria_Estados_Credito where NUMERO_CREDITO=CC.NUMERO_CREDITO AND estado_cred='A'),100) DIAS,      
          numero_credito, nvl((select max(tiga_codigo) from cred_garantias_creditos where numero_credito=cc.numero_credito and tiga_codigo in ('03')), '99') tipo_garantia
          from cred_creditos cc where 
           numero_credito not in (select g.numero_credito from cred_garantias_creditos g where tiga_codigo  in('01','02'))
          and estado_cred='A' --aprobado
          and cc.numero_credito not in (
                                    149246,
                                    149285,
                                    149336,
                                    148879,
                                    148756,
                                    148773,
                                    149282,
                                    149345,
                                    149215,
                                    148901,
                                    149315,
                                    149001,
                                    148988,
                                    149002,
                                    149360,
                                    149368,
                                    149363)
      ) tab where tipo_garantia in ('03','99') --03=firmas
      and DIAS  > 15;
      --elimina solicitudes de credito aprobadas. mod. el 6-jun. 2019
      update cred_creditos set estado_cred='E', 
      codigo_usuario=3
      WHERE numero_credito in 
      (
      select numero_credito from (
          select fecha_credito,estado_cred,
          nvl((select trunc(sysdate)-max(trunc(fecha)) from Cred_Auditoria_Estados_Credito where NUMERO_CREDITO=CC.NUMERO_CREDITO AND estado_cred='A'),100) DIAS,      
          numero_credito, nvl((select max(tiga_codigo) from cred_garantias_creditos where numero_credito=cc.numero_credito and tiga_codigo in ('03')), '99') tipo_garantia
          from cred_creditos cc where 
            numero_credito not in (select g.numero_credito from cred_garantias_creditos g where tiga_codigo  in('01','02'))
         and
          estado_cred='A' --aprobado
          and cc.numero_credito not in (
                                    149246,
                                    149285,
                                    149336,
                                    148879,
                                    148756,
                                    148773,
                                    149282,
                                    149345,
                                    149215,
                                    148901,
                                    149315,
                                    149001,
                                    148988,
                                    149002,
                                    149360,
                                    149368,
                                    149363)
      ) tab where tipo_garantia in ('03','99') --03=firmas
      and DIAS  > 15
      );

     --agregado el 25/11/2019
      insert into cred_audi_anula_cred_procauto 
      select tab.*, sysdate from (
          select fecha_credito,estado_cred,
          nvl((select trunc(sysdate)-max(trunc(fecha)) from Cred_Auditoria_Estados_Credito where NUMERO_CREDITO=CC.NUMERO_CREDITO AND estado_cred='A'),100) DIAS,      
          numero_credito, nvl((select max(tiga_codigo) from cred_garantias_creditos where numero_credito=cc.numero_credito and tiga_codigo in ('01','02')), '99') tipo_garantia
          from cred_creditos cc where 
          estado_cred='A' --aprobado
          and cc.numero_credito not in (
                                    149246,
                                    149285,
                                    149336,
                                    148879,
                                    148756,
                                    148773,
                                    149282,
                                    149345,
                                    149215,
                                    148901,
                                    149315,
                                    149001,
                                    148988,
                                    149002,
                                    149360,
                                    149368,
                                    149363)
      ) tab where tipo_garantia in ('01', '02') --01=hipotecario, 02=Prendario
      and DIAS  > 45;
      --
      
      update cred_creditos set estado_cred='E',
      codigo_usuario=3 
      WHERE numero_credito in 
      (
      select numero_credito from (
          select fecha_credito,estado_cred,
          nvl((select trunc(sysdate)-max(trunc(fecha)) from Cred_Auditoria_Estados_Credito where NUMERO_CREDITO=CC.NUMERO_CREDITO AND estado_cred='A'),100) DIAS,      
          numero_credito, nvl((select max(tiga_codigo) from cred_garantias_creditos where numero_credito=cc.numero_credito and tiga_codigo in ('01','02')), '99') tipo_garantia
          from cred_creditos cc where 
          estado_cred='A' --aprobado
          and cc.numero_credito not in (
                                    149246,
                                    149285,
                                    149336,
                                    148879,
                                    148756,
                                    148773,
                                    149282,
                                    149345,
                                    149215,
                                    148901,
                                    149315,
                                    149001,
                                    148988,
                                    149002,
                                    149360,
                                    149368,
                                    149363)
      ) tab where tipo_garantia in ('01', '02') --01=hipotecario, 02=Prendario
      and DIAS  > 45
      );

    

      --FIN elimina solicitudes de credito aprobadas.

  EXCEPTION WHEN OTHERS THEN 
      pv_error:='Error al tratar de eliminar solicitudes de credito.. ' || sqlerrm;
      RETURN;
  END P_ELIMINA_SOLICITUD_CRED;   

  --------------
  --contabiliza cuentas de orden del interes de plazo fijo como garantia de credito
  PROCEDURE P_CONTAB_CTAS_ORDEN_POLI_CRED(Pd_fecha_sistema        in date, 
                                          pv_error                out varchar2) 
  IS 
      Ln_Cantidad               number:=0;
      Ln_CodigoProcContable     number:=695;
  BEGIN
      FOR P IN (
                select min(numero_credito) numero_credito,max(codigo_plazo) codigo_plazo,max(codigo_empresa) codigo_empresa,max(valor_garantia) valor_garantia, 
                max(codigo_sucursal) codigo_sucursal, round(max(valor_provision),2) valor_provision
                from (                            
                select g.numero_credito,g.codigo_plazo,g.num_formaliza, g.codigo_empresa,g.valor_garantia, cc.codigo_sucursal,
                          (
                          select round(sum(provision_diario),2) 
                          from   CAPTA_PROVISION_DET_CERTDEP a, CAPTA_CERTIFICADOS_DEPOSITO b 

                          where  b.codigo_producto=2
                          AND    a.codigo_plazo        = b.codigo_plazo 
                          and trunc(a.fecha_provision) =trunc(sysdate)
                          --cambio 13/09/2022 para q saque solo la informacion de acuerdo a las fechas del credito incial y final
                          and trunc(a.fecha_provision) between (select trunc(fecha_credito) from cred_creditos where numero_credito=cc.numero_credito) and (select max(fecfincal) from cred_tabla_amortiza_variable where numero_credito=cc.numero_credito)
                          --====
                          and a.codigo_plazo=g.codigo_plazo) valor_provision
                          from cred_garantias_polizas g, cred_creditos cc
                          where cc.numero_credito=g.numero_credito 
                          and estado_cred='L'  
                          and g.valor_garantia>0 
                          --and g.codigo_plazo=25738
                ) tab group by codigo_plazo   
                   
      )LOOP
          IF P.VALOR_PROVISION>0 THEN 
                --=======================================
                --CONTABILIZA REGISTRO CTAS DE ORDEN
                --=======================================
                for cc in ( select tip_doc_codigo, com_concepto, com_estado, per_codigo
                            from Conf_Cabecera_Procesos_Conta a
                            WHERE  codigo_proc_contable = Ln_CodigoProcContable
                            AND    codigo_moneda        = 1
                            AND    codigo_empresa       = P.CODIGO_EMPRESA)
                loop
                    begin
                      INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES (cc.Tip_Doc_Codigo,
                                                                       cc.Com_Concepto,
                                                                       cc.Com_Estado,
                                                                       1,--codigo_empresa
                                                                       800,--codigo_transaccion
                                                                       0,--act fin
                                                                       0,--prod
                                                                       null,
                                                                       null,
                                                                       1,--moneda
                                                                       0,--Pn_TipoCliente,
                                                                       1,--codigo_concepto
                                                                       to_char(Pd_fecha_sistema,'YYYY'),
                                                                       3,--codigo_usuario
                                                                       P.CODIGO_PLAZO,
                                                                       Pd_fecha_sistema,
                                                                       p.codigo_sucursal);
                    exception when others then
                      Pv_Error := 'Error P_CONTAB_CTAS_ORDEN_POLI_CRED '||sqlerrm;
                      rollback;
                      insert into PROCESOS_DIARIOS_ERRORES values('P_CONTABILIZA_GARANTIAS_COSEDE','Cuentas de Orden de Depositos y otras captaciones no cubiertas por el Fondo de Seguro de Deposito.',Pv_Error,Pd_fecha_sistema);
                      commit;
                      return;
                    end;
                end loop;

                for dc in ( SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                            WHERE  codigo_proc_contable = Ln_CodigoProcContable
                            AND    codigo_moneda        = 1
                            AND    codigo_empresa       = p.codigo_empresa
                            order by cue_codigo)
                loop

                     Ln_Cantidad := Ln_Cantidad + 1;

                     INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES (dc.com_reingreso,
                                                                      dc.tip_cue_codigo,
                                                                      dc.cue_codigo,
                                                                      dc.com_concepto,
                                                                      dc.com_cre_deb,
                                                                      dc.com_compromiso,
                                                                      dc.com_deven_ga,
                                                                      dc.com_deven_in,
                                                                      dc.numero_linea,
                                                                      1,--codigo_empresa
                                                                      800,--codigo_transaccion
                                                                      0,--Pn_ActividadFinanciera,
                                                                      0,--Pn_Producto,
                                                                      P.NUMERO_CREDITO,  --en el campo codigo de rubro ponemos el numero de credito
                                                                      dc.codigo_moneda,
                                                                      1,--codigo_concepto
                                                                      0,--Pn_TipoCliente,
                                                                      to_char(Pd_fecha_sistema,'YYYY'),
                                                                      P.CODIGO_PLAZO,
                                                                      P.VALOR_PROVISION,
                                                                      Pd_fecha_sistema,
                                                                      p.codigo_sucursal,
                                                                      'N');
                 end loop;

                 if Ln_Cantidad = 0 then
                    Pv_Error := 'No existe detalle de procesos contables ';
                    rollback;
                    insert into PROCESOS_DIARIOS_ERRORES values('P_CONTAB_CTAS_ORDEN_POLI_CRED','No existen configuradas las cuentas de orden, proceso: ' || Ln_CodigoProcContable ,Pv_Error,Pd_fecha_sistema);
                    commit;
                    return;
                 end if;
          END IF; --P.VALOR_PROVISION>0 
      END LOOP;
  EXCEPTION WHEN OTHERS THEN 
    pv_error:=SQLERRM;
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_CONTAB_CTAS_ORDEN_POLIZAS_CRED','CONTABILIZA CTAS. DE ORDEN EN PLAZOS FIJOS CON CREDITO',pv_error,sysdate);
    commit; 
  END P_CONTAB_CTAS_ORDEN_POLI_CRED;   
  -------------------------------------------------------------------------------------

  --===================================================================================================
  --===================================================================================================
  PROCEDURE P_CALCULA_SEGURO_DESGRAV_NUE (Pn_CodigoEmpresa in     Number,
                                          Pd_FechaSistema  in     Date,
                                          Pv_Codigoerror   out Varchar2 )
  IS
    Ln_NumeroAnterior         Number := -1;
    Ln_PrimeraCuotaPen        Number := 0;
    Ln_NumeroCredito          Number;
    --
    ln_porc_seguro_desg       number:=0;
    ln_codigo_seg_desg        number:=0;
    Ln_seguro_desg            number:=0;
    Ln_valor_calculado        number:=0;
    Ln_valor_tabla_ori        number:=0;
    ln_saldo_capital          number:=0;
    ld_fec_ini_mes            date;
    ln_valor_seg_anterior     number;
    ln_edad                   number;
    ln_meses                  number;
    ln_dias                   number;    
    ln_dias_mora              number:=0;
    ln_saldo_tope_calcula      number:=0;
    ln_existe                  number:=0;
    ln_saldo_anterior          number:=0;
    ln_saldo_calcula           number:=0;
    ln_existe_reprograma       number:=0;
    lv_periodicidad            varchar2(2);
    ln_dias_periodo            number; 
    ln_divide_valor            number;
    lv_acumula                 varchar2(1):='S';
  BEGIN
    --Colocar el codigo de seguro de desgravamen segun cada cooperativa    
    ln_codigo_seg_desg:=3;
     
    Pv_CodigoError := NULL;

    if trunc(Pd_FechaSistema) < trunc(sysdate) then
       Pv_CodigoError := 'Atencion. Fecha no puede ser menor a la del sistema ...';
       return;
    end if;

    for c in ( 
              select P.FECHA_NACIMIENTO MCLI_FECNACI, cc.*
              from cred_creditos cc, --socios s --, cred_tabla_amortiza_variable t
              vimacoop.pers_personas_naturales p
              where cc.numero_credito not in 
              (select numero_credito from cred_seguro_sin_cobertura) 
              and estado_cred='L'
              and codigo_producto not in (15,33)
              and cc.codigo_socio=p.codigo_persona  
              --and numero_credito=189921 --quitar comentario

    ) 
    loop
        --calcula la edad
        p_calcula_edad_completo(c.mcli_fecnaci,
                                Pd_FechaSistema,
                                ln_edad,
                                ln_meses,
                                ln_dias);
    
        --obtiene la primera cuota pendiente de pago
        begin
            select saldocal, ordencal, rubroscal, diasmoracal
            into ln_saldo_capital, Ln_PrimeraCuotaPen, ln_valor_seg_anterior, ln_dias_mora
            from cred_tabla_amortiza_variable t
            where numero_credito=c.numero_credito
            and ordencal=(select min(ordencal) from CRED_TABLA_AMORTIZA_VARIABLE WHERE NUMERO_CREDITO=t.numero_credito and estadocal='P')
            and estadocal='P';
        exception when others then
            Pv_Codigoerror:='Error.. No existe ninguna cuota pendiente del credito Nro: ' || c.numero_credito;
            return;
        end;        
        
        --obtiene el porcentaje del seguro de desgravamen
        begin 
            select valor 
            into ln_porc_seguro_desg
            from cred_rubros_credito 
            where numero_credito=c.numero_credito
            and codigo_ot_rub_ad=ln_codigo_seg_desg;               
        EXCEPTION WHEN NO_DATA_FOUND THEN
            ln_porc_seguro_desg:=0;
        WHEN OTHERS THEN
            Pv_Codigoerror:= 'Error al tratar de obtener el Seguro de desgravamen del credito: ' ||c.numero_credito
            || sqlerrm;
            return;
        end;  

        if ln_porc_seguro_desg>0 then
            --verifica si los dias de mora > 180 dias porque no cubre el seguro.
            if ln_dias_mora>180 then 
               Ln_seguro_desg := 0;
            else
             --modificado el 31/03/2023 segun requerimiento Nro: 1788
               --modificado el 24/11/2023 segurn requerimiento Nro: 2404
               if c.fecha_credito < to_date('01/12/2023','dd/mm/yyyy') then
                if ln_saldo_capital>150000 then
                  ln_saldo_capital:=150000;
                end if;
               else 
                if ln_saldo_capital>250000 then
                  ln_saldo_capital:=250000;
                end if;
               end if;
               --fin 
               Ln_valor_calculado := ROUND(ln_saldo_capital*(ln_porc_seguro_desg/100),2);
               --mod. 5/03/2021 valida si existen creditos con periodos de pago menores al mes
               begin
                  SELECT rubros
                  into Ln_valor_tabla_ori
                  FROM CRED_TABLA_ORI_PER_MENOR 
                  where numero_credito=c.numero_credito
                  and orden=Ln_PrimeraCuotaPen;
               exception when others then
                  --no existe credito de este tipo
                  Ln_valor_tabla_ori:=0;
               end;                
               --
               if Ln_valor_tabla_ori=0 then --creado el if el 5/03/2021
                   begin
                     select rubros
                     into Ln_valor_tabla_ori
                     from cred_tabla_amortiza_contratada
                     where numero_credito=c.numero_credito
                     and orden=Ln_PrimeraCuotaPen;
                   exception when others then
                     --Pv_Codigoerror:='No existe credito en tabla contratada.. ' || sqlerrm;
                     --return;
                     Ln_valor_tabla_ori:=99999;
                   end;       
               end if;               
               --mod 30/09/2020 calcula el valor normal del seguro de desgravamen para los creditos reprogramados.
               select count(*)
               into ln_existe_reprograma
               from CRED_REPROGRAMACION_CREDITOS
               where numero_credito=c.numero_credito
               and estado='R';
               
               if nvl(ln_existe_reprograma,0)>0 then       
                   Ln_seguro_desg := Ln_valor_calculado;
               else
                   --verifica si el credito tiene periodicidad diferente a mensual 30/09/2020
                   lv_acumula:='S';
                   begin
                     select codigo_perioc 
                     into lv_periodicidad
                     from cred_creditos 
                     where numero_credito=c.numero_credito;
                           
                     if lv_periodicidad not in ('VC','ME') then 
                         select DIAS
                         into ln_dias_periodo 
                         from cred_periodicidad 
                         where codigo=lv_periodicidad;


                         if ln_dias_periodo>30 then --agregado la condici?n el 3/03/2021 para que haga la divisi?n ?nicamente si la periodicidad mayor a mensual
                           ln_divide_valor:=ln_dias_periodo/30;
                           Ln_valor_tabla_ori:=round(Ln_valor_tabla_ori/ln_divide_valor,2);
                         end if;                          
                     end if;
                     
                     /*comentado el 19/08/2021
                     if lv_periodicidad='VC' then
                         lv_acumula:='N'; 
                     end if;
                     */
                   exception when others then
                     Pv_Codigoerror:='No se puede encontrar la periodicidad';
                     return;
                   end;
                   -- fin 30/09/2020

                   --verifica si el valor calculado es mayor al valor del seguro contratado
                   /*mod. el 19/08/2021
                   if lv_periodicidad='VC' then
                       Ln_seguro_desg := ln_valor_tabla_ori;
                   else
                   */
                       if Ln_valor_calculado>ln_valor_tabla_ori and ln_valor_tabla_ori >0 then 
                        Ln_seguro_desg := ln_valor_tabla_ori;
                       else
                            Ln_seguro_desg := Ln_valor_calculado;
                       end if;
                   --end if;
               end if;
            end if;

            ld_fec_ini_mes:=trunc(pd_fechasistema,'MM');
            --if last_day(trunc(pd_fechasistema))=trunc(pd_fechasistema) then  --si es ultimo dia del mes guarda 

            if trunc(pd_fechasistema,'MM')=trunc(pd_fechasistema) then --primer dia del mes
                --unicamente si es el final del mes carga el valor del seguro
                if lv_acumula='S' then 
                    BEGIN
                      UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                      SET rubroscal  = nvl(rubroscal,0) + nvl(Ln_seguro_desg,0)
                      WHERE  numero_credito = c.numero_credito
                      AND    ordencal       = Ln_PrimeraCuotaPen
                      AND    estadocal      = 'P'
                      AND    codigo_empresa = c.codigo_empresa;
                    EXCEPTION WHEN OTHERS THEN 
                      Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                      return;
                    END;
               else
                    --en este caso es para los creditos al vencimiento que no acumula el seguro.
                    BEGIN
                      UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                      SET rubroscal  = nvl(Ln_seguro_desg,0)
                      WHERE  numero_credito = c.numero_credito
                      AND    ordencal       = Ln_PrimeraCuotaPen
                      AND    estadocal      = 'P'
                      AND    codigo_empresa = c.codigo_empresa;
                    EXCEPTION WHEN OTHERS THEN 
                      Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                      return;
                    END;
               end if;     
                                              
               INSERT INTO CRED_SEGURO_DESG_MENSUAL VALUES (
               c.codigo_empresa,
               c.numero_credito,                  
               Pd_FechaSistema,
               Ln_PrimeraCuotaPen,
               ln_saldo_capital,
               ln_porc_seguro_desg,
               Ln_seguro_desg,
               ln_edad,
               ln_valor_seg_anterior,
               Ln_seguro_desg+ln_valor_seg_anterior,
               ln_dias_mora,
               Ln_valor_calculado,
               ln_valor_tabla_ori
               );
               
               --graba auditoria
               if Ln_seguro_desg=0 then 
                   --auditoria
                   select count(*)
                   into ln_existe 
                   from cred_seguro_sin_cobertura
                   where numero_credito=c.numero_credito;
                       
                   if nvl(ln_existe,0)=0 then 
                       INSERT INTO CRED_SEGURO_SIN_COBERTURA VALUES (
                        1,
                        c.numero_credito,                  
                        Pd_FechaSistema,
                        0, --c.ordencal,
                        ln_saldo_capital,
                        ln_porc_seguro_desg,
                        Ln_seguro_desg,
                        ln_dias_mora,
                        0, --valor pagado
                        Ln_seguro_desg+ln_valor_seg_anterior--total seguro
                        );
                   end if;
               end if; --Ln_seguro_desg=0         
            End if; --primer dia del mes
        end if; --ln_porc_seguro_desg>0
    end loop;
             
    pk_procesos_automaticos.P_CALCULA_SEGURO_DES_CUMULO(Pn_CodigoEmpresa,trunc(Pd_FechaSistema),Pv_Codigoerror);         
    
    if Pv_Codigoerror IS NOT NULL THEN
       Pv_CodigoError:='No puede generar el calculo del seguro desgravamen' || Pv_CodigoError;
       rollback;
       insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_SEGURO_DES_CUMULO','Calculo del seguro desgravamen',Pv_CodigoError,sysdate);
       commit;
       return;
    end if;
    
    --PROCEDIMIENTO POR CUMULO DE CREDITOS SOLO CORRE EL PROCESO SOLO PARA SOCIOS MAYORES A 75 ANIOS.
    Ln_NumeroAnterior:=0;
    ln_saldo_tope_calcula:=25000;
    for cr in (
        select * from (
            select codigo_socio,max(mcli_fecnaci) fec_naci,  sum(capitalcal) saldo_capital from (
                    SELECT b.codigo_socio,p.FECHA_NACIMIENTO mcli_fecnaci,a.capitalcal,
                    F_CALCULA_EDAD_ANIOS(p.FECHA_NACIMIENTO,Pd_FechaSistema) anios,
                    F_CALCULA_EDAD_MESES(p.FECHA_NACIMIENTO,Pd_FechaSistema) meses,
                    F_CALCULA_EDAD_DIAS(p.FECHA_NACIMIENTO,Pd_FechaSistema) DIAS
                    FROM   CRED_TABLA_AMORTIZA_VARIABLE a, 
                    CRED_CREDITOS b, 
                    --socios S
                    vimacoop.pers_personas_naturales p
                    WHERE  a.numero_credito = b.numero_credito
                    AND    a.codigo_empresa = b.codigo_empresa
                    AND    B.CODIGO_SOCIO=p.codigo_persona -- S.CODIGO_SOCIO
                    AND    b.estado_cred    = 'L'
                    AND    a.estadocal      = 'P'
                    AND    a.codigo_empresa = 1 --Pn_CodigoEmpresa
                    and    b.codigo_producto not in (15,33) --VALIDA QUE LOS PRODUCTOS CON GARANTIA CONTRA POLIZA Y CREDITO SOLUCION NO CALCULE SEGURO DESG. 
                    And    b.numero_credito not in (select numero_credito from cred_seguro_sin_cobertura)
                    --and    S.SING_TIPOPERSONA in (1)
                    --and    s.codigo_socio IN (189921) --quitar comentario
                    ORDER BY a.numero_credito, a.ordencal
            ) tab where 
            anios>=75 
            group by codigo_socio
        ) tab1 --where saldo_capital>25000
    ) loop

        --calcula la edad
        p_calcula_edad_completo(cr.fec_naci,
                                Pd_FechaSistema,
                                ln_edad,
                                ln_meses,
                                ln_dias);
        /*
        ln_edad:=69;
        ln_meses:=0;
        ln_dias:=1;
        */


        --if cr.saldo_capital>25000 then 
            ln_saldo_tope_calcula:=25000;
    
            for dc in (
                  select max(cc.fecha_credito) fecha_credito, cc.numero_credito, sum(capitalcal) saldo_capital
                  from cred_creditos cc, cred_tabla_amortiza_variable tv
                  where codigo_socio=cr.codigo_socio
                  and cc.numero_credito=tv.numero_credito 
                  and estado_cred='L'
                  and tv.estadocal='P'
                  group by cc.numero_credito 
                  order by max(cc.fecha_credito) --desc 
            ) loop

                      Ln_NumeroCredito := dc.numero_credito;
                          
                      for c in ( SELECT a.ordencal, a.numero_credito, a.fecinical, fecfincal, a.saldocal, a.capitalcal, a.interescal,a.diasintcal,b.tasa_interes, b.fecha_credito, b.codigo_act_financiera, 
                                        b.codigo_tipo_cli, b.codigo_moneda, b.codigo_producto, b.codigo_socio, b.codigo_sucursal, b.codigo_agencia,
                                        b.mora, b.interes_fijo, a.codigo_empresa, b.judicial, b.fecha_gestion_cobro, a.fechamoracal, a.fechaintcal,a.estado,
                                        a.diasmoracal,b.codigo_grupo, b.mismodia --creado campo el 28/10/2013
                                 FROM   CRED_TABLA_AMORTIZA_VARIABLE a, CRED_CREDITOS b
                                 WHERE  a.numero_credito = b.numero_credito
                                 AND    a.codigo_empresa = b.codigo_empresa
                                 AND    b.estado_cred    = 'L'
                                 AND    a.estadocal      = 'P'
                                 and    a.numero_credito=dc.numero_credito 
                                 and    a.ordencal=(select min(ordencal) from CRED_TABLA_AMORTIZA_VARIABLE WHERE NUMERO_CREDITO=a.numero_credito and estadocal='P')
                                 ORDER BY a.numero_credito, a.ordencal
                      ) loop
                            if Ln_NumeroAnterior <> dc.numero_credito then
                               Ln_seguro_desg     := 0;
                               Ln_PrimeraCuotaPen := 0;
                            end if;
                            Ln_PrimeraCuotaPen := Ln_PrimeraCuotaPen + 1;

                            Ln_seguro_desg := 0;

                            --nuevo
                            begin 
                                --
                                select valor 
                                into ln_porc_seguro_desg
                                from cred_rubros_credito 
                                where numero_credito=dc.numero_credito
                                and codigo_ot_rub_ad=ln_codigo_seg_desg;               
                                --   
                            EXCEPTION WHEN NO_DATA_FOUND THEN
                                ln_porc_seguro_desg:=0;
                            WHEN OTHERS THEN
                                Pv_Codigoerror:= 'Error al tratar de obtener el Seguro de desgravamen del credito: ' ||dc.numero_credito
                                || sqlerrm;
                                return;
                            end;  
                            --nuevo 

                                if ln_edad>=75 then --antes 70
                                   if ln_edad=75 and ln_meses=0 and ln_dias=0 then --antes 70
                                      null; --no hace nada porque el proceso ejecuta si tinene 70 a?os 1 dia.
                                   else 
                                        if ln_edad = 85 and ln_meses=0 and ln_dias=0 then
                                           ln_edad:=84;
                                        else
                                           if ln_edad>=85 then 
                                              Ln_seguro_desg:=0;  --tiene mas de 85 a?os 1 dia.
                                           end if;
                                        end if;
                                                    
                                        if ln_edad < 85 then 
                                            --nuevo 1/12/2020
                                            --obtiene la primera cuota pendiente de pago
                                            begin
                                                select saldocal, ordencal, rubroscal, diasmoracal
                                                into ln_saldo_capital, Ln_PrimeraCuotaPen, ln_valor_seg_anterior, ln_dias_mora
                                                from cred_tabla_amortiza_variable t
                                                where numero_credito=c.numero_credito
                                                and ordencal=(select min(ordencal) from CRED_TABLA_AMORTIZA_VARIABLE WHERE NUMERO_CREDITO=t.numero_credito and estadocal='P')
                                                and estadocal='P';
                                            exception when others then
                                                Pv_Codigoerror:='Error.. No existe ninguna cuota pendiente del credito Nro: ' || c.numero_credito;
                                                return;
                                            end;
                                            
                                            if ln_dias_mora>180 then --verifica si los dias de mora > 180 dias porque no cubre el seguro.
                                               Ln_seguro_desg := 0;
                                            else                                                                                      
                                                if ln_saldo_tope_calcula>0 then 
                                                    if dc.saldo_capital>ln_saldo_tope_calcula then 
                                                       Ln_seguro_desg:=round(ln_saldo_tope_calcula * (ln_porc_seguro_desg/100),2);
                                                       ln_saldo_calcula:=ln_saldo_tope_calcula;
                                                       ln_saldo_tope_calcula:=0;
                                                    else
                                                       Ln_seguro_desg:=round(dc.saldo_capital * (ln_porc_seguro_desg/100),2);
                                                       ln_saldo_calcula:=dc.saldo_capital;
                                                       ln_saldo_tope_calcula:=ln_saldo_tope_calcula-dc.saldo_capital;
                                                    end if;
                                                end if;
                                            end if;
                                            
                                            Ln_valor_calculado:=ln_seguro_desg;
                                          
                                            --obtiene el valor de rubros de la tabla original
                                            --mod. 5/03/2021 valida si existen creditos con periodos de pago menores al mes
                                            begin
                                               SELECT rubros
                                               into Ln_valor_tabla_ori
                                               FROM CRED_TABLA_ORI_PER_MENOR 
                                               where numero_credito=c.numero_credito
                                               and orden=Ln_PrimeraCuotaPen;
                                            exception when others then
                                               --no existe credito de este tipo
                                               Ln_valor_tabla_ori:=0;
                                            end;                                             

                                            if Ln_valor_tabla_ori=0 then --creado el if el 5/03/2021
                                              begin
                                                select rubros
                                                into Ln_valor_tabla_ori
                                                from cred_tabla_amortiza_contratada
                                                where numero_credito=c.numero_credito
                                                and orden=Ln_PrimeraCuotaPen;
                                              exception when others then
                                                --Pv_Codigoerror:='No existe credito en tabla contratada.. ' || sqlerrm;
                                                --return;
                                                Ln_valor_tabla_ori:=99999;
                                              end; 
                                            end if; --Ln_valor_tabla_ori=0 

                                             
                                             select count(*)
                                             into ln_existe_reprograma
                                             from CRED_REPROGRAMACION_CREDITOS
                                             where numero_credito=c.numero_credito
                                             and estado='R';
                                             
                                             if nvl(ln_existe_reprograma,0)>0 then       
                                                 Ln_seguro_desg := Ln_valor_calculado;
                                             else
                                                 --verifica si el credito tiene periodicidad diferente a mensual 30/09/2020
                                                 lv_acumula:='S';
                                                 begin
                                                   select codigo_perioc 
                                                   into lv_periodicidad
                                                   from cred_creditos 
                                                   where numero_credito=c.numero_credito;
                                                         
                                                   if lv_periodicidad not in ('VC','ME') then 
                                                       select DIAS
                                                       into ln_dias_periodo 
                                                       from cred_periodicidad 
                                                       where codigo=lv_periodicidad;
                                                       
                                                       if ln_dias_periodo>30 then --agregado la condici?n el 3/03/2021 para que haga la divisi?n ?nicamente si la periodicidad mayor a mensual     
                                                         ln_divide_valor:=ln_dias_periodo/30;
                                                         Ln_valor_tabla_ori:=round(Ln_valor_tabla_ori/ln_divide_valor,2);
                                                       end if;
                                                   end if;
                                                   
                                                   /*mod. el 19/08/2021 mv.
                                                   if lv_periodicidad='VC' then
                                                       lv_acumula:='N'; 
                                                   end if;
                                                   */
                                                 exception when others then
                                                   Pv_Codigoerror:='No se puede encontrar la periodicidad';
                                                   return;
                                                 end;
                                                 -- fin 30/09/2020

                                                 --verifica si el valor calculado es mayor al valor del seguro contratado
                                                 /*comentado el 19/08/2021
                                                 if lv_periodicidad='VC' then
                                                     Ln_seguro_desg := ln_valor_tabla_ori;
                                                 else
                                                 */
                                                     if Ln_valor_calculado>ln_valor_tabla_ori then 
                                                          Ln_seguro_desg := ln_valor_tabla_ori;
                                                     else
                                                          Ln_seguro_desg := Ln_valor_calculado;
                                                     end if;
                                                 --end if;
                                             end if;
                                            --fin 1/12/2020

                                        end if; --ln_edad < 85
                                        
                                        if trunc(pd_fechasistema,'MM')=trunc(pd_fechasistema) then --corre primer dia del mes
                                             --obtiene el valor anterior del seguro
                                             begin
                                               select saldo_anterior
                                               into ln_saldo_anterior
                                               from CRED_SEGURO_DESG_MENSUAL              
                                               where trunc(fecha_calculo)=trunc(Pd_FechaSistema)
                                               and numero_credito=c.numero_credito;
                                             exception when others then 
                                               ln_saldo_anterior:=0;                                                     
                                             end;                                             

                                             BEGIN
                                               UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                                               SET rubroscal  = ln_saldo_anterior+Ln_seguro_desg
                                               WHERE  numero_credito = c.numero_credito
                                               AND    ordencal       = c.ordencal
                                               AND    estadocal      = 'P';
                                             EXCEPTION WHEN OTHERS THEN 
                                               Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                                               return;
                                             END;

                                             --auditoria
                                             INSERT INTO CRED_SEGURO_CUMULO_CREDITOS VALUES (
                                              c.codigo_empresa,
                                              cr.codigo_socio, 
                                              c.numero_credito,                  
                                              Pd_FechaSistema,
                                              c.ordencal,
                                              ln_saldo_calcula,
                                              ln_porc_seguro_desg,
                                              Ln_seguro_desg,
                                              ln_edad,
                                              0, --valor pagado
                                              Ln_seguro_desg--total seguro
                                              );

                                        end if; --trunc(pd_fechasistema,'MM')=trunc(pd_fechasistema)
                                   end if; --ln_edad=70 and ln_meses=0 and ln_dias=0
                                end if;  --ln_edad>=70
                            Ln_NumeroAnterior := c.numero_credito;
                      end loop; -- tabla amortiza
            end loop;
        --end if; --saldo capital >25000
    end loop;
          
    insert into PROCESOS_DIARIOS_EXITO values ('P_CALCULA_SEGURO_DESGRAVAMEN','Concluyo provision de seguro de desgravamende Creditos Satisfactoriamente...',sysdate);
    Pv_Codigoerror:=NULL;
  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError := 'Error en el credito nro ' || Ln_NumeroCredito  || ' ' || sqlerrm;               
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_CALCULA_SEGURO_DESGRAVAMEN','Provisiona seguro desgravamen',Pv_CodigoError,Pd_FechaSistema);
    commit;
  END P_CALCULA_SEGURO_DESGRAV_NUE;  

  -----------------------------------------------------
  PROCEDURE P_RECLASIFICA_CARTERA(PD_FECHA IN DATE,PV_ERR out VARCHAR2) 
  is
    LN_INTACT                NUMBER(16,2);
    LN_INTPER                NUMBER(16,2);
    LN_INTANT                NUMBER(16,2);
    ln_proceso_relacion      NUMBER(10);
    ln_codigo_transaccion    number(5):=0;
    ln_sin_cuenta            number(5):=0;
    LN_INTERES_CUOTA         number(16,2); --mod. 1/06/2020 
    LN_INTERES_DIST          number(16,2); --mod. 1/06/2020
    ln_existe_error          number:=0;
  begin
      FOR GRUCRE IN (
            SELECT CODIGO_GRUPO,DESCRIPCION_GRUPO,DIAS_DECLARA_VENCIDO 
            FROM CRED_GRUPO_SEGMENTOS_CREDITO
            where CODIGO_GRUPO in
            (
              select CODIGO_GRUPO 
              from CRED_CREDITOS
              where (FECHA_CREDITO)<=TRUNC(PD_FECHA)
              AND estado_cred='L' 
              --AND CODIGO_GRUPO in (24)  
              group by CODIGO_GRUPO
            )
            order by codigo_grupo
      ) LOOP
            --EXECUTE IMMEDIATE 'TRUNCATE TABLE CRED_RECLA_CARTERA_TEMPORAL';
            EXECUTE IMMEDIATE 'DELETE FROM CRED_RECLA_CARTERA_TEMPORAL';    
            --coloco los creditos con los que voy a trabajar
            INSERT INTO CRED_RECLA_CARTERA_TEMPORAL
            SELECT P.CODIGO_SUCURSAL,A.NUMERO_CREDITO,A.ORDENCAL,A.FECFINCAL,A.SALDOCAL,A.CAPITALCAL,round(A.INTERESCAL,2) ,A.DIASINTCAL,
            A.MORACAL,A.DIASMORACAL,A.RUBROSCAL,
          --  CASE WHEN TRUNC(FECFINCAL + GRUCRE.DIAS_DECLARA_VENCIDO)<TRUNC(PD_FECHA) THEN 'E' ELSE 'I' END ESTADO,
          --AGRE 15092020
          CASE WHEN TRUNC(FECFINCAL           
            -  NVL((SELECT DIAS_MORA22_MARZ FROM CRED_AUD_SUMA_DIAS_VARIABLE AU
            WHERE AU.OBSERVACION IN('APLICA')
            AND AU.NUMERO_CREDITO =A.NUMERO_CREDITO
            AND AU.ORDENCAL_VAR = A.ORDENCAL
            ),0) + GRUCRE.DIAS_DECLARA_VENCIDO)<TRUNC(PD_FECHA) THEN 'E' ELSE 'I' END ESTADO,
     
            GRUCRE.DIAS_DECLARA_VENCIDO DIAS_GRACIA,
            0 DIAS_ESTADO,'xxxxxxxxxxxxxxx' CC,
            /*COMENTO EL 23/07/2020
            NVL((SELECT SUM(VALOR) FROM CRED_INTERES_CREDITOS
              WHERE NUMERO_CREDITO=A.NUMERO_CREDITO
              AND ORDEN=A.ORDENCAL
              AND TO_CHAR(FECHA_CALCULO,'YYYY')=TO_CHAR(PD_FECHA,'YYYY')
            ),0) INTERESPER,
            NVL((SELECT SUM(VALOR) FROM CRED_INTERES_CREDITOS
              WHERE NUMERO_CREDITO=A.NUMERO_CREDITO
              AND ORDEN=A.ORDENCAL
              AND TO_CHAR(FECHA_CALCULO,'YYYY')=TO_CHAR(PD_FECHA,'YYYY')-1
            ),0) INTERES_ANIOANT,
            */
            --nuevo el 23/07/2020
            --nvl((select int_per_act from table (F_INT_PER_ACT_PER_ANT(trunc(PD_FECHA),p.numero_credito, a.ordencal))),0) INTERESPER,
            --nvl((select int_per_ant from table (F_INT_PER_ACT_PER_ANT(trunc(PD_FECHA),p.numero_credito, a.ordencal))),0) INTERES_ANIOANT,
            --nuevo el 6/08/2020
            round(nvl((select int_per_actual from CRED_PERIODOS_INTERES where numero_credito=p.numero_credito and ordencal=a.ordencal),0),2) interesper,
            round(nvl((select int_per_anterior from CRED_PERIODOS_INTERES where numero_credito=p.numero_credito and ordencal=a.ordencal),0),2) INTERES_ANIOANT,
            -- fin nuevo el 6/08/2020
            CODIGO_GRUPO, 
            interes_1, --agregado el 1/06/2020
            ROWNUM ID
            FROM CRED_TABLA_AMORTIZA_VARIABLE A,CRED_CREDITOS P
            WHERE TRUNC(P.FECHA_CREDITO)<=TRUNC(PD_FECHA)
            AND A.NUMERO_CREDITO=P.NUMERO_CREDITO
            and P.ESTADO_CRED='L'
            AND A.ESTADOCAL='P'
            AND NVL(A.ESTADO,'P')<>'S'
            AND CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
            
            --verfica si no existe ningun error el momento de llamar a la funcion de intereses 
            /*comentado el 6/08/2020
            select count(*) 
            into ln_existe_error
            from CRED_LOG_ERR_INT_RECLA
            where trunc(fecha)=trunc(sysdate);

            if ln_existe_error>0 then 
               PV_ERR := '-Pk_procesos_automaticos.P_RECLASIFICA_CARTERA- Existe error en funcion: F_INT_PER_ACT_PER_ANT';
               return;
            end if;
            */--fin comentado 6/08/2020
            --
            
            --Mantiene calificacion en operaciones reprogramadas resolucion SEPS. 17231-OFC         
            --se ejecuta hasta el 31/12/2020
           
            P_RECLA_CARTERA_MANT_VENCIDO(GRUCRE.CODIGO_GRUPO,PV_ERR);
            if PV_ERR is not null then
             PV_ERR := '-Pk_procesos_automaticos.P_RECLA_CARTERA_MANT_VENCIDO -Eror al tratar mantener vencido de la cuotas que sumaron dias de mora 22 marzo ..'||PV_ERR ;
             return;
           end if; 
           
            P_RECLA_CARTERA_CALIF_B1(PD_FECHA,PV_ERR);
           
           if PV_ERR is not null then
             PV_ERR := '-Pk_procesos_automaticos.P_RECLA_CARTERA_CALIF_B1 -Eror al tratar de reclasificar cartera calificacion B1..'||PV_ERR ;
             return;
           end if;      
  
            P_RECLA_CARTERA_CAPITAL_CERO(PV_ERR);
            if PV_ERR is not null then
             PV_ERR := '-Pk_procesos_automaticos.P_RECLA_CARTERA_CAPITAL_CERO -Eror al tratar de reclasificar cartera CAPITAL EN CERO..'||PV_ERR ;
             return;
           end if;  
           
            
            --ACTUALIZA LOS DIAS EN QUE EL CREDITO SE ENCUENTRA EN ESTADO VENCIDO ESTADO='E'
            UPDATE CRED_RECLA_CARTERA_TEMPORAL
            SET DIAS_ESTADO=TRUNC(PD_FECHA)-TRUNC(FECFINCAL+DIAS_GRACIA)
            where ESTADO='E';


            -- ACTUALIZA LOS DIAS EN LAS CUOTAS QUE NO SEAN VENCIDAS
            UPDATE CRED_RECLA_CARTERA_TEMPORAL
            SET DIAS_ESTADO=TRUNC(FECFINCAL)-TRUNC(PD_FECHA)
            where ESTADO<>'E';

            -- ACTUALIZAMOS CON 1 DIA DE ESTADO SI EL NUMERO DE DIAS ES NEGATIVO.
            UPDATE CRED_RECLA_CARTERA_TEMPORAL
            SET DIAS_ESTADO=CASE WHEN DIAS_ESTADO<1 THEN 1 ELSE DIAS_ESTADO END;

            -- CAMBIO EL ESTADO A DEVENGADO DE TODOS LOS CREDITOS QUE TENGAN UNA CUOTA VENCIDA
            UPDATE CRED_RECLA_CARTERA_TEMPORAL
            SET ESTADO='D'
            WHERE ESTADO<>'E' AND NUMERO_CREDITO IN
            (
              SELECT A.NUMERO_CREDITO
              FROM CRED_RECLA_CARTERA_TEMPORAL A
              WHERE A.ESTADO='E'
              GROUP BY A.NUMERO_CREDITO
            );
            
            

            --selecciona el proceso contable al que corresponde la maduracion de cartera VIGENTE.
            BEGIN
              SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
              into ln_proceso_relacion,ln_codigo_transaccion
              FROM CRED_RELA_PROCESOS_CARTERA 
              where codigo_rela_padre=0 AND CODIGO_RELACION=1 --maduracion cartera vigente
              and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
            exception when OTHERS then
              ln_proceso_relacion:=0;
              PV_ERR := 'No existe cofigurado el proceso de Maduracion de Cartera VIGENTE en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0 AND AND CODIGO_RELACION=1' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
              return; 
            end;
     
            --actualiza cuentas contables de cartera vigente
            update CRED_RECLA_CARTERA_TEMPORAL T set cc=
            NVL((SELECT MAX(cue_codigo)
            FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
            WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
            AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
            AND CP.CODIGO_GRUPO=T.CODIGO_GRUPO
            AND DP.COM_CRE_DEB='D' and (DIAS_ESTADO between rango_dias_ini and rango_dias_fin)
            ), 'SIN_CUENTA')
            WHERE ESTADO='I';      

            --reclasifica cartera comprada
            
            P_RECLA_CARTERA_COMPRADA(PD_FECHA,
                                     ln_proceso_relacion,
                                     PV_ERR); 
             
             if PV_ERR is not null then
                PV_ERR := '-Pk_procesos_automaticos.P_RECLA_CARTERA_COMPRADA -Eror al tratar de reclasificar cartera comprada..'||PV_ERR ;
                return;
             end if;                              
            --

            --validamos que se hayan actualizado bien las cuentas contables    
            BEGIN
                  select count(*)
                  into ln_sin_cuenta
                  from CRED_RECLA_CARTERA_TEMPORAL
                  where estado='I'
                  and cc like 'SIN_CUENTA%';
                  
                  if nvl(ln_sin_cuenta,0)>0 then
                     pv_err:='No se actualizaron las cuentas contables en maduracion cartera VIGENTE, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
                     return;
                  end if;

            exception when OTHERS then
               PV_ERR := 'Error al actualizar el codigo de cuenta contable en cartera VIGENTE, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
               return;
            end;

            --selecciona el proceso contable al que corresponde la maduracion de cartera VENCIDA.
            BEGIN
              SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
              into ln_proceso_relacion,ln_codigo_transaccion
              FROM CRED_RELA_PROCESOS_CARTERA 
              where codigo_rela_padre=0 AND CODIGO_RELACION=2 --maduracion cartera vencida
              and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
            exception when OTHERS then
              ln_proceso_relacion:=0;
              PV_ERR := 'No existe cofigurado el proceso de Maduracion de Cartera VENCIDA en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0 AND AND CODIGO_RELACION=2' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
              return; 
            end;

            --actualiza cuenta contable de maduracion de cartera vencida
            BEGIN
                  update CRED_RECLA_CARTERA_TEMPORAL set cc=
                  NVL((SELECT MAX(cue_codigo)
                  FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
                  WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
                  AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
                  AND CP.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
                  AND DP.COM_CRE_DEB='D' and (DIAS_ESTADO between rango_dias_ini and rango_dias_fin)),'SIN_CUENTA')
                  WHERE ESTADO='E'; --VENCIDA

                  --validamos que se hayan actualizado bien las cuentas contables    
                  select count(*)
                  into ln_sin_cuenta
                  from CRED_RECLA_CARTERA_TEMPORAL
                  where estado='E'
                  and cc like 'SIN_CUENTA%';
                  
                  if nvl(ln_sin_cuenta,0)>0 then
                     pv_err:='No se actualizaron las cuentas contables en maduracion cartera VENCIDA, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
                     return;
                  end if;   
                   
            exception when OTHERS then
               PV_ERR := 'Error al actualizar el codigo de cuenta contable en cartera VENCIDA, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
               return;
            end;

            --selecciona el proceso contable al que corresponde la maduracion de cartera NO DEVENGA
            BEGIN
              SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
              into ln_proceso_relacion,ln_codigo_transaccion
              FROM CRED_RELA_PROCESOS_CARTERA 
              where codigo_rela_padre=0 AND CODIGO_RELACION=3 --maduracion cartera no devenga
              and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
            exception when OTHERS then
              ln_proceso_relacion:=0;
              PV_ERR := 'No existe cofigurado el proceso de Maduracion de Cartera NO DEVENGA en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0 AND AND CODIGO_RELACION=3' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
              return; 
            end;

            --actualiza cuenta contable de maduracion de cartera no devega
            BEGIN
                  update CRED_RECLA_CARTERA_TEMPORAL set cc=
                  NVL((SELECT MAX(cue_codigo)
                  FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
                  WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
                  AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
                  AND CP.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
                  AND DP.COM_CRE_DEB='D' and (DIAS_ESTADO between rango_dias_ini and rango_dias_fin)),'SIN_CUENTA')
                  WHERE ESTADO='D'; --NO DEVENGA

                  --validamos que se hayan actualizado bien las cuentas contables    
                  select count(*)
                  into ln_sin_cuenta
                  from CRED_RECLA_CARTERA_TEMPORAL
                  where estado='D'
                  and cc like 'SIN_CUENTA%';
                  
                  if nvl(ln_sin_cuenta,0)>0 then
                     pv_err:='No se actualizaron las cuentas contables en maduracion cartera NO DEVENGA, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
                     return;
                  end if;       
            exception when OTHERS then
               PV_ERR := 'Error al actualizar el codigo de cuenta contable en cartera NO DEVENGA, CODIGO_GRUPO: '||GRUCRE.CODIGO_GRUPO || ' CODIGO PROCESO: ' || ln_proceso_relacion;
               return;
            end;

            --ACTUALIZA LOS ESTADOS EN LA TABLA DE AMORTIZACION.
            UPDATE CRED_TABLA_AMORTIZA_VARIABLE A
            SET A.ESTADO=(
                          SELECT T.ESTADO 
                          FROM CRED_RECLA_CARTERA_TEMPORAL T
                          WHERE T.NUMERO_CREDITO=A.NUMERO_CREDITO
                          AND T.ORDENCAL=A.ORDENCAL)
            WHERE NUMERO_CREDITO IN 
            (SELECT NUMERO_CREDITO
            FROM CRED_RECLA_CARTERA_TEMPORAL T
            GROUP BY NUMERO_CREDITO)
            AND A.ESTADOCAL='P'
            AND NVL(A.ESTADO,'P')<>'S';


            --GENERA TABLA HISTORICA DE RECLASIFICACION.
            INSERT INTO CRED_RECLA_CART_HISTO_TEMPORAL
            SELECT
            trunc(PD_FECHA) FECHA,CODIGO_SUCURSAL,NUMERO_CREDITO,ORDENCAL,FECFINCAL,SALDOCAL,CAPITALCAL,INTERESCAL,
            DIASINTCAL,MORACAL,DIASMORACAL,RUBROSCAL,ESTADO,DIAS_GRACIA,DIAS_ESTADO,CC,
            NVL(INTERESPER,0),NVL(INTERES_ANIOANT,0),CODIGO_GRUPO, interes_1, ID
            FROM CRED_RECLA_CARTERA_TEMPORAL;

      END LOOP;

      --LLAMA A PROCESO CONTABLE.
      P_CONTABILIZA_RECLA (PD_FECHA,
                           0, --0 para que contabilice todos los creditos o caso contrario poner el numero de credito.             
                           PV_ERR);
      if pv_err is not null then 
         pv_err:='P_CONTABILIZA_RECLA ' ||  pv_err;
         return;
      end if;
                           
      --GENERA CONTABILIZACION DE REVERSION DE INTERESES
      p_contabiliza_reversion(pd_fecha,
                              pv_err);
                              
      if pv_err is not null then 
         pv_err:='p_contabiliza_reversion ' || pv_err;
         return;
      end if;                              
      --
      
      INSERT INTO PROCESOS_DIARIOS_EXITO VALUES('P_RECAR','OK. RECLASIFICACION CARTERA NUEVO',PD_FECHA);
      PV_ERR:=NULL;

  EXCEPTION WHEN OTHERS THEN
    PV_ERR:=SQLERRM;
    rollback;
    insert into PROCESOS_DIARIOS_ERRORES values('P_RECAR','RECLASIFICACION DE CARTERA ',PV_ERR,PD_FECHA);
    commit;
  end P_RECLASIFICA_CARTERA;

  -------
  PROCEDURE P_RECLA_CARTERA_COMPRADA(PD_FECHA              IN DATE,
                                     Pn_proceso_relacion   IN NUMBER,
                                     PV_ERR                out VARCHAR2) 
  is
  begin
      IF TRUNC(PD_FECHA) = LAST_DAY(TRUNC(PD_FECHA))  THEN--TOME EL ULTIMO DIA DEL MES
           ----creditos que se acogen a lo establecido en la Resolucion No. 367-2017-F
           ----expedida el 08 de mayo de 2017, de acuerdo al Articulo Unico, numeral 7: 
            UPDATE CRED_RECLA_CARTERA_TEMPORAL T 
            SET T.ESTADO = 'I'
            WHERE T.NUMERO_CREDITO IN (
                  SELECT CP.NUMERO_CREDITO 
                  FROM CRED_COMPRA_CARTERA CP
                  WHERE CP.NUMERO_CREDITO 
                  NOT IN
                  (SELECT DISTINCT CT.NUMERO_CREDITO 
                  FROM cred_castigo_cartera CT 
                  WHERE CT.NUMERO_CREDITO = cp.numero_credito
                  AND CT.ESTADO_NUEVO ='S')
            );
            
            --actualiza las cuentas contables de mayor rango de cartera vigente
            update CRED_RECLA_CARTERA_TEMPORAL T 
            set cc =
                  NVL((SELECT cue_codigo
                  FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
                  WHERE CP.CODIGO_PROC_CONTABLE = Pn_proceso_relacion
                  AND CP.CODIGO_PROC_CONTABLE = DP.CODIGO_PROC_CONTABLE
                  AND CP.CODIGO_GRUPO = T.CODIGO_GRUPO
                  AND DP.COM_CRE_DEB = 'D'
                  AND RANGO_DIAS_FIN=
                  (select max(rango_dias_fin)
                  from CONF_DETALLE_PROCESOS_CONTA
                  where codigo_proc_contable=DP.codigo_proc_contable
                  and com_cre_deb=DP.COM_CRE_DEB)
                  ),'SIN_CUENTA')
            WHERE ESTADO='I'
            AND NUMERO_CREDITO IN(SELECT CP.NUMERO_CREDITO 
                                  FROM CRED_COMPRA_CARTERA CP
                                  WHERE CP.NUMERO_CREDITO 
                                  NOT IN
                                  (SELECT CT.NUMERO_CREDITO 
                                  FROM cred_castigo_cartera CT 
                                  WHERE CT.NUMERO_CREDITO = cp.numero_credito
                                  AND CT.ESTADO_NUEVO ='S'
                                  )
            );
            
            --actualiza                                   
            update CRED_RECLA_CARTERA_TEMPORAL T set cc=
            NVL((SELECT MAX(cue_codigo)
            FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
            WHERE CP.CODIGO_PROC_CONTABLE=Pn_proceso_relacion
            AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
            AND CP.CODIGO_GRUPO=T.CODIGO_GRUPO
            AND DP.COM_CRE_DEB='D' and (DIAS_ESTADO between rango_dias_ini and rango_dias_fin)
            ), 'SIN_CUENTA')
            WHERE ESTADO='I'
            AND NUMERO_CREDITO NOT IN (SELECT CP.NUMERO_CREDITO 
                                       FROM CRED_COMPRA_CARTERA CP
                                        WHERE CP.NUMERO_CREDITO 
                                             NOT IN
                                             (SELECT CT.NUMERO_CREDITO 
                                              FROM cred_castigo_cartera CT 
                                              WHERE CT.NUMERO_CREDITO = cp.numero_credito
                                              AND CT.ESTADO_NUEVO ='S'
                                              )
                                    ) ; 
                      
      END IF;  
  
  END P_RECLA_CARTERA_COMPRADA;  

  --------------------------------------
  PROCEDURE P_CONTABILIZA_RECLA (PD_FECHA              DATE,
                                 Pn_numero_credito     NUMBER,             
                                 PV_ERROR              OUT VARCHAR2)
  IS
     ln_codigo_transaccion     NUMBER:=0;
     ln_proceso_relacion       NUMBER:=0;
     LN_INTACT                 NUMBER:=0;
     LN_INTPER                 NUMBER:=0;
     LN_INTANT                 NUMBER:=0; 
     LN_INTERES_CUOTA          NUMBER:=0; 
     LN_INTERES_DIST           NUMBER:=0;
     ln_codigo_sucursal        NUMBER:=0;
     ln_codigo_grupo           NUMBER:=0;

  BEGIN

      
      if pn_numero_credito=0 then 
         ln_codigo_sucursal:=0;
         ln_codigo_grupo:=0;
      else
         select codigo_sucursal, codigo_grupo
         into ln_codigo_sucursal, ln_codigo_grupo
         from cred_creditos 
         where numero_credito=pn_numero_credito;
      end if;
      
      FOR SUC IN (
          SELECT *
          FROM SIFV_SUCURSALES S
          where codigo_sucursal=case when ln_codigo_sucursal=0 then CODIGO_SUCURSAL else ln_codigo_sucursal end  
          ORDER BY CODIGO_SUCURSAL
      ) LOOP
          FOR GRUCRE IN (
              SELECT *
              FROM CRED_GRUPO_SEGMENTOS_CREDITO
              where codigo_grupo=case when ln_codigo_grupo=0 then CODIGO_GRUPO else ln_codigo_grupo end
              ORDER BY CODIGO_GRUPO
          ) LOOP
              FOR RECLA IN (
                  SELECT NUMERO_CREDITO
                  FROM CRED_RECLA_CART_HISTO_TEMPORAL
                  WHERE TRUNC(FECHA)=TRUNC(PD_FECHA)
                  AND NUMERO_CREDITO= CASE WHEN PN_NUMERO_CREDITO=0 THEN NUMERO_CREDITO ELSE PN_NUMERO_CREDITO END
                  --agregado el 26/10/2020 para que no considere los creditos reprogramados el dia anterior.
                  AND NUMERO_CREDITO NOT IN (
                  select DISTINCT NUMERO_CREDITO
                  from cred_tabla_reprograma
                  WHERE Trunc(fecha_reprograma)=TRUNC(PD_FECHA)-1
                  )
                  --fin 26/102020
                  AND CODIGO_SUCURSAL=SUC.CODIGO_SUCURSAL
                  AND CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
                  GROUP BY NUMERO_CREDITO

              ) LOOP    
                      
                    --solo cambia las edades
                    DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;

                    INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
                    SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
                    CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
                    round(SUM(INTERESCAL),2) INTERES,
                    round(SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END),2) INTERESP,
                    round(SUM(INTERES_ANIOANT),2) INTERES_ANIOANT,
                    round(SUM(INTERES_1),2) INTERES_1, 
                    NUMERO_CREDITO
                    FROM(
                        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,round(NVL(T.INTERESCAL,0),2) INTERESCAL,
                        round(NVL(T.INTERESPER,0),2) INTERESPER, round(NVL(T.INTERES_ANIOANT,0),2) INTERES_ANIOANT,T.ESTADO,
                        T.CC,
                        NVL((select H.ESTADO FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.ESTADO) ESTADOA,
                        NVL((select H.CC FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.CC) CCA,
                        round(NVL(T.INTERES_1,0),2) INTERES_1
                        FROM CRED_RECLA_CART_HISTO_TEMPORAL T 
                        WHERE TRUNC(T.FECHA)=TRUNC(PD_FECHA)
                        AND T.CODIGO_SUCURSAL=SUC.CODIGO_SUCURSAL
                        AND T.NUMERO_CREDITO=RECLA.NUMERO_CREDITO
                        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
                    ) WHERE ESTADO=ESTADOA
                    AND CC<>CCA
                    GROUP BY NUMERO_CREDITO, ESTADO,CC,ESTADOA,CCA;

                    --nuevo el 8 de marzo del 2016 MV.
                    --selecciona la transaccion del proceso contable al que corresponde la maduracion de cartera
                    BEGIN
                      SELECT max(CODIGO_TRANSACCION)
                      into ln_codigo_transaccion
                      FROM CRED_RELA_PROCESOS_CARTERA 
                      where codigo_rela_padre=0 --maduracion cartera
                      and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
                    exception when OTHERS then
                      ln_proceso_relacion:=0;
                      PV_ERROR := 'No existe cofigurado el proceso de Maduracion de Cartera en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                      return; 
                    end; 

                    --GENERA HISTORIAL DE LA CONTABILIZACION
                    INSERT INTO HISTO_CONTA_RECLASIFICA
                    SELECT PD_FECHA,'PROCESO.1 MADURA',NUMERO_CREDITO, 
                    T.ESTADO_CARPRI,RANGO_CARPRI,ESTADO_CARSEG,RANGO_CARSEC,CCC,CCD,VALOR,INTERES,INTERESP,INTERES_ANIOANT,INTERES_1,
                    0 codigo_rela_padre, 
                    NULL CODIGO_RELACION,
                    ln_codigo_transaccion,GRUCRE.CODIGO_GRUPO,SUC.CODIGO_SUCURSAL,
                    1 SECUENCIA_RECLA
                    FROM CRED_REC_CART_CONTA_TEMPORAL T;
                    
                    PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,SUC.CODIGO_SUCURSAL,PV_ERROR);    

                    
                    IF PV_ERROR IS NOT NULL THEN
                       PV_ERROR:='Error al llamar -PK_CREDITO.P_CRECONTAREC- codigo grupo: ' || GRUCRE.CODIGO_GRUPO || ' Err: ' || PV_ERROR;
                       RETURN;
                    END IF;

                    --selecciona el proceso contable al que corresponde la maduracion de cartera VIGENTE.
                    BEGIN
                      SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
                      into ln_proceso_relacion,ln_codigo_transaccion
                      FROM CRED_RELA_PROCESOS_CARTERA 
                      where codigo_rela_padre=0 AND CODIGO_RELACION=1 --maduracion cartera vigente
                      and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
                    exception when OTHERS then
                      ln_proceso_relacion:=0;
                      PV_ERROR := 'No existe cofigurado el proceso de Maduracion de Cartera VIGENTE en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=0 AND AND CODIGO_RELACION=1' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                      return; 
                    end;
                    
                    --fin nuevo
                    DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;
                    --obtiene los creditos otorgados el dia antererior mod. x M.V. 21/07/2020
                    INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
                    SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
                    CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
                    SUM(INTERESCAL) INTERES,
                    SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
                    SUM(INTERES_ANIOANT) INTERES_ANIOANT,
                    SUM(INTERES_1) INTERES_1,
                    NUMERO_CREDITO
                     FROM(
                          SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,
                          NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT,T.ESTADO,
                          trim(T.CC) CC,NVL(H.ESTADO,T.ESTADO) ESTADOA,
                          NVL(T.INTERES_1,0) INTERES_1
                          ,NVL(trim(H.CC),
                              (SELECT MAX(trim(cue_codigo))
                              FROM CONF_CABECERA_PROCESOS_CONTA CP, CONF_DETALLE_PROCESOS_CONTA DP
                              WHERE CP.CODIGO_PROC_CONTABLE=ln_proceso_relacion
                              AND CP.CODIGO_PROC_CONTABLE=DP.CODIGO_PROC_CONTABLE
                              AND CP.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
                              AND DP.COM_CRE_DEB='D' and (T.DIAS_ESTADO+1 between rango_dias_ini and rango_dias_fin))
                          ) CCA, H.ESTADO ESTADO_DIA_ANT
                          FROM CRED_RECLA_CART_HISTO_TEMPORAL T 
                          LEFT OUTER JOIN CRED_RECLA_CART_HISTO_TEMPORAL H
                          ON (T.NUMERO_CREDITO=H.NUMERO_CREDITO AND T.ORDENCAL=H.ORDENCAL AND TRUNC(H.FECHA)=TRUNC(PD_FECHA)-1)
                          WHERE TRUNC(T.FECHA)=TRUNC(PD_FECHA)
                          AND T.CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
                          AND T.CODIGO_SUCURSAL=SUC.CODIGO_SUCURSAL
                          AND H.ESTADO IS NULL
                          AND T.NUMERO_CREDITO IN (
                              SELECT NUMERO_CREDITO 
                              FROM CRED_CREDITOS
                              WHERE TRUNC(FECHA_CREDITO)=TRUNC(PD_FECHA-1)
                              AND ESTADO_CRED='L'
                              AND CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
                          )
                          AND T.NUMERO_CREDITO=RECLA.NUMERO_CREDITO
                          ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
                      
                    ) WHERE ESTADO=ESTADOA
                    AND ESTADO='I'
                    AND CC<>CCA
                    GROUP BY NUMERO_CREDITO, ESTADO,CC,ESTADOA,CCA;

                    --GENERA HISTORIAL DE LA CONTABILIZACION
                    INSERT INTO HISTO_CONTA_RECLASIFICA
                    SELECT PD_FECHA,'PROCESO.2 CONTAB. CRED DIA ANTERIOR',NUMERO_CREDITO, 
                    T.ESTADO_CARPRI,RANGO_CARPRI,ESTADO_CARSEG,RANGO_CARSEC,CCC,CCD,VALOR,INTERES,INTERESP,INTERES_ANIOANT,INTERES_1,
                    0 codigo_rela_padre, 
                    1 CODIGO_RELACION,
                    ln_codigo_transaccion,GRUCRE.CODIGO_GRUPO,SUC.CODIGO_SUCURSAL,
                    2 SECUENCIA_RECLA
                    FROM CRED_REC_CART_CONTA_TEMPORAL T;

                    --
                    PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,SUC.CODIGO_SUCURSAL,PV_ERROR);    

                    IF PV_ERROR IS NOT NULL THEN
                       PV_ERROR:='1.- Error al llamar -PK_CREDITO.P_CRECONTAREC- codigo grupo: ' || GRUCRE.CODIGO_GRUPO || ' Err: ' || PV_ERROR;
                       RETURN;
                    END IF;

                  ----VIGENTE A VENCIDA Y NO DEVENGA (REVERSA PROV Y CUENTAS ORDEN)
                    DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;

                    INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
                    SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
                    CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
                    SUM(INTERESCAL) INTERES,
                    SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
                    SUM(INTERES_ANIOANT) INTERES_ANIOANT,
                    SUM(INTERES_1) INTERES_1,
                    NUMERO_CREDITO
                    FROM(
                        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,
                        NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT,T.ESTADO,
                        TRIM(T.CC) CC,
                        NVL((select H.ESTADO FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.ESTADO) ESTADOA,
                        NVL((select TRIM(H.CC) FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.CC) CCA,
                        NVL(T.INTERES_1,0) INTERES_1
                        FROM CRED_RECLA_CART_HISTO_TEMPORAL T 
                        WHERE TRUNC(T.FECHA)=TRUNC(PD_FECHA)
                        AND T.CODIGO_SUCURSAL=SUC.CODIGO_SUCURSAL
                        AND T.NUMERO_CREDITO=RECLA.NUMERO_CREDITO
                        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
                    ) WHERE ESTADOA='I' AND ESTADO IN ('E','D')
                    GROUP BY NUMERO_CREDITO, ESTADO,CC,ESTADOA,CCA;
                    
                    BEGIN
                      SELECT CODIGO_TRANSACCION
                      into ln_codigo_transaccion
                      FROM CRED_RELA_PROCESOS_CARTERA 
                      where codigo_rela_padre=9 --Obtiene los codigos de transaccion para pasar de vigente a vencida y no devenga
                      and CODIGO_RELACION=1
                      and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
                    exception when OTHERS then
                      ln_proceso_relacion:=0;
                      PV_ERROR := 'No existe cofigurado el proceso de obtener transaccion para VIGENTE A VENCIDA Y NO DEVENGA en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=9 and CODIGO_RELACION=1' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                      return; 
                    end;     

                    --GENERA HISTORIAL DE LA CONTABILIZACION
                    INSERT INTO HISTO_CONTA_RECLASIFICA
                    SELECT PD_FECHA,'PROCESO.3 VENCIDA/NO DEVENGA',NUMERO_CREDITO, 
                    T.ESTADO_CARPRI,RANGO_CARPRI,ESTADO_CARSEG,RANGO_CARSEC,CCC,CCD,VALOR,INTERES,INTERESP,INTERES_ANIOANT,INTERES_1,
                    9 codigo_rela_padre, 
                    1 CODIGO_RELACION,
                    ln_codigo_transaccion,GRUCRE.CODIGO_GRUPO,SUC.CODIGO_SUCURSAL,
                    3 SECUENCIA_RECLA
                    FROM CRED_REC_CART_CONTA_TEMPORAL T;
                    
                    --
                    PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,SUC.CODIGO_SUCURSAL,PV_ERROR);    

                    IF PV_ERROR IS NOT NULL THEN
                       PV_ERROR:='Error al llamar -PK_CREDITO.P_CRECONTAREC- VIGENTE A VENCIDA Y NO DEVENGA codigo grupo: ' || GRUCRE.CODIGO_GRUPO || ' Err: ' || PV_ERROR;
                       RETURN;
                    END IF;
                    /* comento esto el 14/07/2020 y se coloca en un proceso posterior para el tema de reversion
                    --REVERSA INTERES
                    select ROUND(saldo_interes,2),
                        case when saldo_interes <= interes_periodo then round(saldo_interes,2)
                             else round(interes_periodo,2) end interes_periodo,

                        case when saldo_interes <= interes_periodo then 0
                             else round((saldo_interes-interes_periodo),2) end interes_anio_ant,
                       interes, interes_1      
                       INTO LN_INTACT,LN_INTPER,LN_INTANT, LN_INTERES_CUOTA, LN_INTERES_DIST

                    from (
                        SELECT round(SUM(NVL(INTERES,0)),2) saldo_interes, --MOD. 8/07/2020
                        round(SUM(NVL(INTERESP,0)),2) interes_periodo,
                        round(SUM(NVL(INTERES_ANIOANT,0)),2) interes_anio_ant,
                        round(SUM(NVL(INTERES,0)),2) interes, --agregado el 1/06/2020
                        round(SUM(NVL(INTERES_1,0)),2) interes_1 --agregado el 1/06/2020
                        FROM HISTO_CONTA_RECLASIFICA
                        WHERE TRUNC(FECHA_GENERA)=TRUNC(PD_FECHA)
                        AND SECUENCIA_RECLA=3
                        AND ESTADO_CARPRI IN ('E','D')  --mod 23-dic. 2015 por L.V. y M.V.
                    );

                    --agregado el 1/06/2020
                    if ln_intant<0 then 
                       ln_intant:=0;
                    end if;
                    
                    if ln_intper<0 then 
                       ln_intper:=0;
                    end if;
                    --fin 
                                                  
                    if nvl(LN_INTACT,0)+nvl(LN_INTERES_DIST,0)>0 then  --mod 8/07/2020
                        --agregado el 19 de noviembre del 2015
                        --mod. 8/07/2020 para el tema de reversion interes a?o anterior
                        LN_INTACT:=nvl(LN_INTACT,0)+nvl(LN_INTERES_DIST,0);
                        --fin mod. 8/07/2020

                        insert into CRED_CONTA_RECLA_REV_INT
                        values (GRUCRE.CODIGO_GRUPO, LN_INTACT,LN_INTPER,LN_INTANT, SUC.CODIGO_SUCURSAL,PD_FECHA,LN_INTERES_CUOTA, LN_INTERES_DIST);
                        -- fin           
                        PK_CREDITO.P_CONTAREVINT(GRUCRE.CODIGO_GRUPO,round(LN_INTACT,2),round(LN_INTPER,2),round(LN_INTANT,2),SUC.CODIGO_SUCURSAL,PV_ERROR);--Reversa interes

                        IF PV_ERROR IS NOT NULL THEN
                           DBMS_OUTPUT.PUT_LINE('ERR CONT I-ED_RI:' || PV_ERROR);
                           RETURN;
                        END IF;
                    end if;
                    
                    --registro de la cuentas de orden de intereses
                    if nvl(LN_INTACT,0)>0 then
                        --nuevo 9 de marzo del 2016
                        begin
                            SELECT codigo_proc_contable,codigo_transaccion 
                            into ln_proceso_relacion,ln_codigo_transaccion
                            FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=2  -- este parametro es fijo RECLASIF. DE INTERES DE VIGENTE A CUENTAS DE ORDEN (P_RECAR)
                            and codigo_relacion=1 
                            and codigo_grupo=GRUCRE.CODIGO_GRUPO;
                        exception when others then
                            ln_proceso_relacion:=0;
                            PV_ERROR := 'No existe cofigurado la relacion del proceso de RECLASIF. DE INTERES DE VIGENTE A VENCIDA. CUENTAS DE ORDEN en la tabla CRED_RELA_PROCESOS_CARTERA' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                            return;
                        end;        
                        
                        PK_CREDITO.P_CRECONTAPROC (ln_proceso_relacion,SUC.CODIGO_SUCURSAL,LN_INTACT,ln_codigo_transaccion,0,PV_ERROR);--Cuentas Orden 

                        IF PV_ERROR IS NOT NULL THEN
                           PV_ERROR:='ERROR EN PK_CREDITO.P_CRECONTAREC RECLA INTERES DE VIGENTE A VENCIDA Y NO DEVENGA 
                           codigo grupo: ' || GRUCRE.CODIGO_GRUPO || ' Err: ' || PV_ERROR;
                           RETURN;
                        END IF;
                        --fin 9 de marzo del 2016
                    end if;
                    */--FIN comento esto el 14/07/2020 y se coloca en un proceso posterior para el tema de reversion
                    
                  ------------------------------------------VENCIDA A VIGENTE
                    DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;
                    
                    INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
                    SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
                    CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
                    SUM(INTERESCAL) INTERES,
                    SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
                    SUM(INTERES_ANIOANT) INTERES_ANIOANT,
                    SUM(INTERES_1) INTERES_1,
                    NUMERO_CREDITO   
                     FROM(
                        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,
                        NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT, T.ESTADO,
                        TRIM(T.CC) CC,
                        NVL((select H.ESTADO FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.ESTADO) ESTADOA,
                        NVL((select TRIM(H.CC) FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.CC) CCA,
                        NVL(T.INTERES_1,0) INTERES_1
                        FROM CRED_RECLA_CART_HISTO_TEMPORAL T 
                        WHERE TRUNC(T.FECHA)=TRUNC(PD_FECHA)
                        AND T.CODIGO_SUCURSAL=SUC.CODIGO_SUCURSAL
                        AND T.NUMERO_CREDITO=RECLA.NUMERO_CREDITO
                        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
                    ) WHERE ESTADOA='E' AND ESTADO ='I'
                    GROUP BY NUMERO_CREDITO, ESTADO,CC,ESTADOA,CCA;

                    --nuevo 9 de marzo del 2016 mv.
                    BEGIN
                      SELECT CODIGO_TRANSACCION
                      into ln_codigo_transaccion
                      FROM CRED_RELA_PROCESOS_CARTERA 
                      where codigo_rela_padre=9 --SOLO TIENE EL CODIGO DE  TRANSACCION
                      and CODIGO_RELACION=2
                      and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
                    exception when OTHERS then
                      ln_proceso_relacion:=0;
                      PV_ERROR := 'No existe cofigurado el codigo de transaccion DE VENCIDA A VIGENTE en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=9 and CODIGO_RELACION=2' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                      return; 
                    end;     

                    --GENERA HISTORIAL DE LA CONTABILIZACION
                    INSERT INTO HISTO_CONTA_RECLASIFICA
                    SELECT PD_FECHA,'PROCESO.4 VENCIDA A VIGENTE',NUMERO_CREDITO, 
                    T.ESTADO_CARPRI,RANGO_CARPRI,ESTADO_CARSEG,RANGO_CARSEC,CCC,CCD,VALOR,INTERES,INTERESP,INTERES_ANIOANT,INTERES_1,
                    9 codigo_rela_padre, 
                    2 CODIGO_RELACION,
                    ln_codigo_transaccion,GRUCRE.CODIGO_GRUPO,SUC.CODIGO_SUCURSAL,
                    4 SECUENCIA_RECLA
                    FROM CRED_REC_CART_CONTA_TEMPORAL T;

                    --
                    PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,SUC.CODIGO_SUCURSAL,PV_ERROR);    

                    IF PV_ERROR IS NOT NULL THEN
                       PV_ERROR:='ERROR EN PK_CREDITO.P_CRECONTAREC VENCIDA A VIGENTE '||PV_ERROR;
                       RETURN;
                    END IF;

                    --fin nuevo 9 de marzo del 2016 mv.        

                  ------------------------------------------DEVENGA A VIGENTE (CUENTAS ORDEN)
                    DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;

                    INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
                    SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
                    CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
                    SUM(INTERESCAL) INTERES,
                    SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
                    SUM(INTERES_ANIOANT) INTERES_ANIOANT,
                    SUM(INTERES_1) INTERES_1,
                    NUMERO_CREDITO   
                     FROM(
                        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,
                        NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT, T.ESTADO,
                        TRIM(T.CC) CC,
                        NVL((select H.ESTADO FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.ESTADO) ESTADOA,
                        NVL((select TRIM(H.CC) FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.CC) CCA,
                        NVL(T.INTERES_1,0) INTERES_1
                        FROM CRED_RECLA_CART_HISTO_TEMPORAL T 
                        WHERE TRUNC(T.FECHA)=TRUNC(PD_FECHA)
                        AND T.CODIGO_SUCURSAL=SUC.CODIGO_SUCURSAL
                        AND T.NUMERO_CREDITO=RECLA.NUMERO_CREDITO
                        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
                    ) WHERE ESTADOA='D' AND ESTADO ='I'
                    GROUP BY NUMERO_CREDITO, ESTADO,CC,ESTADOA,CCA;


                    --nuevo 9 de marzo del 2016 mv.
                    BEGIN
                      SELECT CODIGO_TRANSACCION
                      into ln_codigo_transaccion
                      FROM CRED_RELA_PROCESOS_CARTERA 
                      where codigo_rela_padre=9 --SOLO TIENE EL CODIGO DE  TRANSACCION
                      and CODIGO_RELACION=3
                      and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
                    exception when OTHERS then
                      ln_proceso_relacion:=0;
                      PV_ERROR := 'No existe cofigurado el codigo de transaccion PARA NO DEVENGA A VIGENTE en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=9 and CODIGO_RELACION=3' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                      return; 
                    end;     

                    --GENERA HISTORIAL DE LA CONTABILIZACION
                    INSERT INTO HISTO_CONTA_RECLASIFICA
                    SELECT PD_FECHA,'PROCESO.5 NO DEVENGA A VIGENTE',NUMERO_CREDITO, 
                    T.ESTADO_CARPRI,RANGO_CARPRI,ESTADO_CARSEG,RANGO_CARSEC,CCC,CCD,VALOR,INTERES,INTERESP,INTERES_ANIOANT,INTERES_1,
                    9 codigo_rela_padre, 
                    3 CODIGO_RELACION,
                    ln_codigo_transaccion,GRUCRE.CODIGO_GRUPO,SUC.CODIGO_SUCURSAL,
                    5 SECUENCIA_RECLA
                    FROM CRED_REC_CART_CONTA_TEMPORAL T;


                    PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,SUC.CODIGO_SUCURSAL,PV_ERROR);    

                    IF PV_ERROR IS NOT NULL THEN
                       PV_ERROR:='ERROR EN PK_CREDITO.P_CRECONTAREC NO DEVENGA A VIGENTE '||PV_ERROR;
                       RETURN;
                    END IF;
                    --fin nuevo 9 de marzo del 2016 mv.             

                      
                    --reversion de las cuentas de orden
                    SELECT SUM(INTERES) 
                    INTO LN_INTACT 
                    FROM HISTO_CONTA_RECLASIFICA
                    WHERE TRUNC(FECHA_GENERA)=TRUNC(PD_FECHA)
                    AND SECUENCIA_RECLA=5
                    AND NUMERO_CREDITO=RECLA.NUMERO_CREDITO;
                    
                    if nvl(LN_INTACT,0)>0 then

                        begin
                            SELECT codigo_proc_contable,codigo_transaccion 
                            into ln_proceso_relacion, ln_codigo_transaccion
                            FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=3  -- este parametro es fijo REVERSION DE CUENTAS DE ORDEN.  RECLASIF. DE INTERES DE NO DEVEGA  A VIGENTE (P_RECAR)
                            and codigo_relacion=1 
                            and codigo_grupo=GRUCRE.CODIGO_GRUPO;
                        exception when others then
                            ln_proceso_relacion:=0;
                            PV_ERROR := 'No existe cofigurado la relacion del proceso de REVERSION DE CUENTAS DE ORDEN.  RECLASIF. DE INTERES DE NO DEVEGA  A VIGENTE  en la tabla CRED_RELA_PROCESOS_CARTERA' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                            return;
                        end;        

                        PK_CREDITO.P_CRECONTAPROC (7, ln_proceso_relacion,SUC.CODIGO_SUCURSAL,LN_INTACT,ln_codigo_transaccion,RECLA.NUMERO_CREDITO,PV_ERROR);--Cuentas Orden

                        IF PV_ERROR IS NOT NULL THEN
                           PV_ERROR:='ERR CONT D-I_CO. codigo_grupo ' || grucre.codigo_grupo || ' Proceso Rela: '
                           || ln_proceso_relacion || ' Codigo TRansaccion: ' || ln_codigo_transaccion || ' Error: ' || PV_ERROR;
                           RETURN;
                        END IF;

                        --obtengo el proceso que corresponde a la provision de interes de cartera vigente
                        begin
                            SELECT codigo_proc_contable, codigo_transaccion
                            into ln_proceso_relacion,ln_codigo_transaccion
                            FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=1  -- este parametro es fijo y corresponde a la contabilizacion de provisiones de interes de credito
                            and codigo_relacion=1 
                            and codigo_grupo=GRUCRE.CODIGO_GRUPO;
                        exception when others then
                            ln_proceso_relacion:=0;
                            PV_ERROR := 'No existe cofigurado la relacion del proceso de provision de interes de cartera vigente en la tabla CRED_RELA_PROCESOS_CARTERA' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                            return;
                        end;    
                        --Nuevo 9 de marzo del 2016    
                        PK_CREDITO.P_CRECONTAPROC (7,ln_proceso_relacion,SUC.CODIGO_SUCURSAL,LN_INTACT,ln_codigo_transaccion,RECLA.NUMERO_CREDITO,PV_ERROR);--Cuentas Orden 

                        IF PV_ERROR IS NOT NULL THEN
                           PV_ERROR:='ERR CONT Interes cartera vigente. codigo_grupo ' || grucre.codigo_grupo || ' Proceso Rela: '
                           || ln_proceso_relacion || ' Codigo TRansaccion: ' || ln_codigo_transaccion || ' Error: ' || PV_ERROR;
                           RETURN;
                        END IF;
                        -- fin nuevo 9 de marzo del 2016

                    end if;

                    ------------------------------------------DEVENGA A VENCIDA
                    DELETE FROM CRED_REC_CART_CONTA_TEMPORAL;

                    INSERT INTO CRED_REC_CART_CONTA_TEMPORAL
                    SELECT ESTADO ESTADO_CARPRI,0 RANGO_CARPRI,ESTADOA ESTADO_CARSEG,0 RANGO_CARSEC,
                    CC CCC,CCA CCD,SUM(CAPITALCAL) VALOR,
                    SUM(INTERESCAL) INTERES,
                    SUM(CASE WHEN INTERESPER<=INTERESCAL THEN INTERESPER ELSE INTERESCAL END) INTERESP,
                    SUM(INTERES_ANIOANT) INTERES_ANIOANT,
                    SUM(INTERES_1) INTERES_1,
                    NUMERO_CREDITO   
                     FROM(
                        SELECT T.NUMERO_CREDITO,T.ORDENCAL,T.CAPITALCAL,NVL(T.INTERESCAL,0) INTERESCAL,
                        NVL(T.INTERESPER,0) INTERESPER,NVL(T.INTERES_ANIOANT,0) INTERES_ANIOANT, T.ESTADO,
                        TRIM(T.CC) CC,
                        NVL((select H.ESTADO FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.ESTADO) ESTADOA,
                        NVL((select TRIM(H.CC) FROM CRED_RECLA_CART_HISTO_TEMPORAL H where TRUNC(H.FECHA)=TRUNC(PD_FECHA-1) AND NUMERO_CREDITO=T.NUMERO_CREDITO AND ORDENCAL=T.ORDENCAL),T.CC) CCA,
                        NVL(T.INTERES_1,0) INTERES_1
                        FROM CRED_RECLA_CART_HISTO_TEMPORAL T 
                        WHERE TRUNC(T.FECHA)=TRUNC(PD_FECHA)
                        AND T.CODIGO_SUCURSAL=SUC.CODIGO_SUCURSAL
                        AND T.NUMERO_CREDITO=RECLA.NUMERO_CREDITO
                        ORDER BY T.NUMERO_CREDITO,T.ORDENCAL
                    ) WHERE ESTADOA='D' AND ESTADO ='E'
                    GROUP BY NUMERO_CREDITO, ESTADO,CC,ESTADOA,CCA;
                    
                    
                    --nuevo 9 de marzo del 2016 mv.
                    BEGIN
                      SELECT CODIGO_TRANSACCION
                      into ln_codigo_transaccion
                      FROM CRED_RELA_PROCESOS_CARTERA 
                      where codigo_rela_padre=9 --SOLO TIENE EL CODIGO DE  TRANSACCION
                      and CODIGO_RELACION=4
                      and CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO;
                    exception when OTHERS then
                      ln_proceso_relacion:=0;
                      PV_ERROR := 'No existe cofigurado el codigo de transaccion PARA NO DEVENGA A VENCIDA en la tabla CRED_RELA_PROCESOS_CARTERA codigo_rela_padre=9 and CODIGO_RELACION=4' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                      return; 
                    end;     

                    --GENERA HISTORIAL DE LA CONTABILIZACION
                    INSERT INTO HISTO_CONTA_RECLASIFICA
                    SELECT PD_FECHA,'PROCESO.6 NO DEVENGA A VENCIDA',NUMERO_CREDITO, 
                    T.ESTADO_CARPRI,RANGO_CARPRI,ESTADO_CARSEG,RANGO_CARSEC,CCC,CCD,VALOR,INTERES,INTERESP,INTERES_ANIOANT,INTERES_1,
                    9 codigo_rela_padre, 
                    4 CODIGO_RELACION,
                    ln_codigo_transaccion,GRUCRE.CODIGO_GRUPO,SUC.CODIGO_SUCURSAL,
                    6 SECUENCIA_RECLA
                    FROM CRED_REC_CART_CONTA_TEMPORAL T;

                    PK_CREDITO.P_CRECONTAREC(7, ln_codigo_transaccion,SUC.CODIGO_SUCURSAL,PV_ERROR);    

                    IF PV_ERROR IS NOT NULL THEN
                       PV_ERROR:='ERROR EN PK_CREDITO.P_CRECONTAREC NO DEVENGA A VENCIDA '||PV_ERROR;
                       RETURN;
                    END IF;
                    --fin nuevo 9 de marzo del 2016 mv.     
              END LOOP; --RECLA               
      END LOOP; --GRUPOS
    END LOOP;  --SUCURSALES
  EXCEPTION WHEN OTHERS THEN 
       PV_ERROR:='Error general.... ' || sqlerrm;
  END P_CONTABILIZA_RECLA;

  --------contabiliza reversion de intereses
  PROCEDURE P_CONTABILIZA_REVERSION (PD_FECHA              DATE,
                                     PV_ERROR              OUT VARCHAR2)
  IS
     ln_codigo_transaccion     NUMBER:=0;
     ln_proceso_relacion       NUMBER:=0;
     LN_INTACT                 NUMBER:=0;
     LN_INTPER                 NUMBER:=0;
     LN_INTANT                 NUMBER:=0; 
     LN_INTERES_CUOTA          NUMBER:=0; 
     LN_INTERES_DIST           NUMBER:=0;
     ln_codigo_sucursal        NUMBER:=0;
     ln_codigo_grupo           NUMBER:=0;

  BEGIN
      FOR SUC IN (
          SELECT *
          FROM SIFV_SUCURSALES S
          where codigo_sucursal=case when ln_codigo_sucursal=0 then CODIGO_SUCURSAL else ln_codigo_sucursal end  
          ORDER BY CODIGO_SUCURSAL
      ) LOOP
          FOR GRUCRE IN (
              SELECT *
              FROM CRED_GRUPO_SEGMENTOS_CREDITO
              where codigo_grupo=case when ln_codigo_grupo=0 then CODIGO_GRUPO else ln_codigo_grupo end
              ORDER BY CODIGO_GRUPO
          ) LOOP
              --REVERSA INTERES
              select ROUND(saldo_interes,2),
                 round(interes_periodo,2),
                 round(interes_anio_ant,2),
                 round(interes,2),round( interes_1,2)
                 --fin nuevo el 6/08/2020 
                 INTO LN_INTACT,LN_INTPER,LN_INTANT, LN_INTERES_CUOTA, LN_INTERES_DIST

              from (
                  SELECT round(SUM(NVL(INTERES,0)),2) saldo_interes, --MOD. 8/07/2020
                  round(SUM(NVL(INTERESP,0)),2) interes_periodo,
                  round(SUM(NVL(INTERES_ANIOANT,0)),2) interes_anio_ant,
                  round(SUM(NVL(INTERES,0)),2) interes, --agregado el 1/06/2020
                  round(SUM(NVL(INTERES_1,0)),2) interes_1 --agregado el 1/06/2020
                  FROM HISTO_CONTA_RECLASIFICA
                  WHERE TRUNC(FECHA_GENERA)=TRUNC(PD_FECHA)
                  AND CODIGO_SUCURSAL=SUC.CODIGO_SUCURSAL
                  AND CODIGO_GRUPO=GRUCRE.CODIGO_GRUPO
                  AND SECUENCIA_RECLA=3
                  AND ESTADO_CARPRI IN ('E','D')  --mod 23-dic. 2015 por L.V. y M.V.
                  --AND CODIGO_SUCURSAL=11
              );

              --agregado el 31/03/2021 por MV. 
              --se suma el interes normal + interes distribuido
              LN_INTACT:=nvl(LN_INTACT,0)+nvl(LN_INTERES_DIST,0);
              LN_INTPER:=nvl(LN_INTACT,0)-nvl(LN_INTANT,0);
              --fin 31/03/2021

              --agregado el 1/06/2020
              if nvl(ln_intant,0)<0 then 
                 ln_intant:=0;
              end if;
                            
              if nvl(ln_intper,0)<0 then 
                 ln_intper:=0;
              end if;
              --fin 
              
              /*comento el 23-07/2020
              LN_INTACT:=nvl(LN_INTACT,0)+nvl(LN_INTERES_DIST,0);
              LN_INTPER:=nvl(LN_INTPER,0)+nvl(LN_INTERES_DIST,0);
              */--fin comentario
              
              if nvl(LN_INTACT,0)>0 then  --mod 8/07/2020

                  insert into CRED_CONTA_RECLA_REV_INT
                  values (GRUCRE.CODIGO_GRUPO, LN_INTACT,LN_INTPER,LN_INTANT, SUC.CODIGO_SUCURSAL,PD_FECHA,LN_INTERES_CUOTA, LN_INTERES_DIST);

                  PK_CREDITO.P_CONTAREVINT(10, GRUCRE.CODIGO_GRUPO,round(LN_INTACT,2),round(LN_INTPER,2),round(LN_INTANT,2),SUC.CODIGO_SUCURSAL,PV_ERROR);--Reversa interes

                  IF PV_ERROR IS NOT NULL THEN
                     DBMS_OUTPUT.PUT_LINE('ERR CONT I-ED_RI:' || PV_ERROR);
                     RETURN;
                  END IF;
              end if;
                            
              --registro de la cuentas de orden de intereses
              if nvl(LN_INTACT,0)>0 then
                  --nuevo 9 de marzo del 2016
                  begin
                      SELECT codigo_proc_contable,codigo_transaccion 
                      into ln_proceso_relacion,ln_codigo_transaccion
                      FROM CRED_RELA_PROCESOS_CARTERA 
                      where codigo_rela_padre=2  -- este parametro es fijo RECLASIF. DE INTERES DE VIGENTE A CUENTAS DE ORDEN (P_RECAR)
                      and codigo_relacion=1 
                      and codigo_grupo=GRUCRE.CODIGO_GRUPO;
                  exception when others then
                      ln_proceso_relacion:=0;
                      PV_ERROR := 'No existe cofigurado la relacion del proceso de RECLASIF. DE INTERES DE VIGENTE A VENCIDA. CUENTAS DE ORDEN en la tabla CRED_RELA_PROCESOS_CARTERA' || ' Grupo Conta: '|| GRUCRE.CODIGO_GRUPO ;
                      return;
                  end;        
                                
                  PK_CREDITO.P_CRECONTAPROC (8,ln_proceso_relacion,SUC.CODIGO_SUCURSAL,LN_INTACT,ln_codigo_transaccion,0,PV_ERROR);--Cuentas Orden 

                  IF PV_ERROR IS NOT NULL THEN
                     PV_ERROR:='ERROR EN PK_CREDITO.P_CRECONTAREC RECLA INTERES DE VIGENTE A VENCIDA Y NO DEVENGA 
                     codigo grupo: ' || GRUCRE.CODIGO_GRUPO || ' Err: ' || PV_ERROR;
                     RETURN;
                  END IF;
                  --fin 9 de marzo del 2016
              end if;
          END LOOP; --GRUCRE
      END LOOP; --SUCURSALES        
 EXCEPTION WHEN OTHERS THEN 
      PV_ERROR:='Error general.... ' || sqlerrm;
 END; 
 --------

 PROCEDURE P_RECLA_CARTERA_CALIF_B1(PD_FECHA              IN DATE,
                                   PV_ERR                out VARCHAR2) 
  is
  LN_DIA NUMBER:= 0;
  begin
    
    IF TRUNC(PD_FECHA) <= TO_DATE('31/12/2020','dd/mm/yyyy') THEN  --FECHA TOMA EN BASE RESOLUCION--
       --
    
       update CRED_RECLA_CARTERA_TEMPORAL T
       set  ESTADO = 'I'       
       where t.numero_credito 
       in(
         select tab1.numero_credito 
         from 
          (select tab.numero_credito,
            (select calificacion 
             from cred_calificacion_cartera cal
             where cal.codigo_grupo = tab.codigo_grupo 
             and cal.fecha_final = to_date('30/12/2020','dd/mm/yyyy')
             and  tab.diasMora between dias_min and dias_max
           )calificacion 
          from 
            ( select c.numero_credito,
                     c.codigo_grupo, 
                     max(v.diasmoracal) AS diasMora
              from cred_tabla_amortiza_variable v ,
                   cred_creditos  c
              where v.numero_credito = c.numero_credito
              and v.estadocal ='P'
              and c.numero_credito not in (SELECT ct.numero_credito 
                                           FROM CRED_COMPRA_CARTERA ct
                                           )
              and c.numero_credito in (select r.numero_credito 
                                       from cred_tabla_reprograma r
                                       where r.NUM_ACTUALIZA is not null-- cartera reprogramada
                                       )
              group by c.numero_credito,c.codigo_grupo
            ) tab
          ) tab1
          where calificacion = 'B1'
       );
       
    END IF;
  
    --  MOD 30/06/2020  Oficio Nro. SEPS-SGD-IGT-2020-17231-OFC
     IF TRUNC(PD_FECHA) <= TO_DATE('30/09/2020','dd/mm/yyyy') THEN  --FECHA TOMA EN BASE RESOLUCION--
       --
 
       update CRED_RECLA_CARTERA_TEMPORAL T
       set  ESTADO = 'I'       
       where t.numero_credito 
       in(
         select tab1.numero_credito 
         from 
          (select tab.numero_credito,
            (select calificacion 
             from cred_calificacion_cartera cal
             where cal.codigo_grupo = tab.codigo_grupo 
             and cal.fecha_final = to_date('30/12/2020','dd/mm/yyyy')
             and  tab.diasMora between dias_min and dias_max
           )calificacion 
          from 
            ( select c.numero_credito,
                     c.codigo_grupo, 
                     max(v.diasmoracal) AS diasMora
              from cred_tabla_amortiza_variable v ,
                   cred_creditos  c
              where v.numero_credito = c.numero_credito
              and v.estadocal ='P'
              and c.numero_credito not in (SELECT ct.numero_credito 
                                           FROM CRED_COMPRA_CARTERA ct
                                           )
              and c.numero_credito in (select r.numero_credito 
                                       from cred_tabla_reprograma r
                                       where r.NUM_ACTUALIZA is null
                                       )
              group by c.numero_credito,c.codigo_grupo
            ) tab
          ) tab1
          where calificacion = 'B1'
       );
  
  ---considere creditos NOVADOS REESTRUCTURADOS REFINANCIADOS  que tiene un solo rubro----
  ---se considera tambien como creditos COVID---------------------------------------------
  --agreg 28072020  
  update CRED_RECLA_CARTERA_TEMPORAL T
  set  ESTADO = 'I'       
  where t.numero_credito in(
  select tab1.numero_credito 
         from 
          (select tab.numero_credito,
            (select calificacion 
             from cred_calificacion_cartera cal
             where cal.codigo_grupo = tab.codigo_grupo 
             and cal.fecha_final = to_date('30/12/2020','dd/mm/yyyy')
             and  tab.diasMora between dias_min and dias_max
           )calificacion 
          from 
            ( select c.numero_credito,
                     c.codigo_grupo, 
                     max(v.diasmoracal) + LN_DIA AS diasMora
              from cred_tabla_amortiza_variable v ,
                   cred_creditos  c
              where v.numero_credito = c.numero_credito
              and v.estadocal ='P'
              and NVL(credito_reestructurado,'N') <>'N'                             
              and (select  count(*) from CRED_RUBROS_CREDITO R 
                   where R.NUMERO_cREDITO = C.NUMERO_CREDITO
                   and R.VALOR_TOT > 0
                   ) = 1 
                and nvl((select max(to_char(numero_credito)) from cred_creditos_novados vv
                       where vv.numero_credito_novado=c.numero_credito
                      ),DOCUMENTO_ANTERIOR_CREDITO
                      )is not null
                and SUBSTR(NVL(DOCUMENTO_ANTERIOR_CREDITO,0),1,4) <> 'GURI'
                and c.numero_credito not in(SELECT CP.NUMERO_CREDITO FROM CRED_COMPRA_CARTERA CP
                                            where cp.numero_credito = c.numero_credito)
               group by c.numero_credito,c.codigo_grupo
            ) tab
          ) tab1
          where calificacion = 'B1'
         );
         
     END IF;

  EXCEPTION WHEN OTHERS THEN
    PV_ERR:=SQLERRM;
      
  END P_RECLA_CARTERA_CALIF_B1;
  
  --=========================================================================================
  --=============================================================================================
  
 PROCEDURE P_RECLA_CARTERA_MANT_VENCIDO(PN_CODIGO_GRUPO NUMBER, 
                                        PV_ERR  out VARCHAR2) 
     
 IS
 
 BEGIN 
   --PROCESO MANTIENE CARTERA VENCIDA CONSIDERANDO YA  CON LA SUMA
   -- DE LOS DIAS AL 22 DE MARZO ESTO APICA A LOS CREDITOS DIFERIDOS (COV)
   ----INSERTA EN LA TABLA CRED_AUD_SUMA_DIAS_VARIABLE INDENTICAR QUE CREDITOS VA SUMAR LOS DIAS DE MORA
   INSERT INTO CRED_AUD_SUMA_DIAS_VARIABLE
                   SELECT T.*,SYSDATE FROM (
                     SELECT TAB.NUMERO_CREDITO,
                     TAB1.CODIGO_SOCIO,
                     S.Numero_Identificacion MCLI_NUMERO_ID,
                     CAPITALCAL, 
                      TAB.ORDENCAL_REP, 
                      TAB1.ORDENCAL_VAR,
                      CASE WHEN TAB.DIAS_MORA22_MARZ > 0 THEN 
                        TAB.DIAS_MORA22_MARZ ELSE 0
                      END DIAS_MORA22_MARZ,
                     TAB1.ESTADO_VAR,
                     TAB1.DIASMORA_VAR,
                     CASE WHEN TAB.ORDENCAL_REP = TAB1.ORDENCAL_VAR AND DIASMORA_VAR >0 THEN
                       'APLICA'
                        WHEN TAB.ORDENCAL_REP <> TAB1.ORDENCAL_VAR AND DIASMORA_VAR >0 THEN
                        'APLICA'
                         WHEN TAB.ORDENCAL_REP = TAB1.ORDENCAL_VAR AND DIASMORA_VAR =0 THEN
                        'MANTIENE CALIF'  
                     END OBSERVACION,
                     TAB1.CODIGO_SUCURSAL,
                     TAB1.CODIGO_GRUPO,
                     1--EMPRESA 
               FROM 
                ( SELECT  REP.NUMERO_CREDITO,MIN (ORDENCAL)ORDENCAL_REP, 
                  MAX(REP.DIASMORACAL) -(MIN(TRUNC(REP.FECHA_REPROGRAMA))-TO_DATE('22/03/2020','dd/mm/yyyy'))DIAS_MORA22_MARZ
                  FROM CRED_TABLA_REPROGRAMA REP 
                  WHERE NUM_ACTUALIZA is null
                  GROUP BY REP.NUMERO_CREDITO 
                )TAB,
                                                   
                ( SELECT H.NUMERO_CREDITO , C.CODIGO_SOCIO,
                         MIN(H.Ordencal)ORDENCAL_VAR,
                         MIN(H.ESTADO)ESTADO_VAR,
                         MAX(H.DIASMORACAL) DIASMORA_VAR,
                         SUM(H.CAPITALCAL)CAPITALCAL,
                         MAX(CODIGO_SUCURSAL)CODIGO_SUCURSAL,
                         MAX(CODIGO_GRUPO)CODIGO_GRUPO
                  FROM CRED_TABLA_AMORTIZA_VARIABLE H,CRED_CREDITOS C
                  WHERE H.NUMERO_CREDITO = C.NUMERO_CREDITO
                  AND C.ESTADO_CRED='L' 
                  AND  H.ESTADOCAL = 'P'
                  GROUP  BY H.NUMERO_CREDITO,C.CODIGO_SOCIO
                )TAB1,vimacoop.pers_personas S

               WHERE TAB.NUMERO_CREDITO = TAB1.NUMERO_CREDITO
               AND TAB1.CODIGO_SOCIO = S.codigo_persona
  )T WHERE OBSERVACION= 'APLICA'
  AND T.NUMERO_CREDITO NOT IN(SELECT AUD.NUMERO_CREDITO FROM CRED_AUD_SUMA_DIAS_VARIABLE AUD); 
  
  ----------SUMA LOS DIAS DE MORA DEL 22 DE MARZO -----
  ----------A LA PRIMERA CUOTA PENDIENTE --------------
    UPDATE CRED_TABLA_AMORTIZA_VARIABLE V
    SET  V.DIASMORACAL = V.DIASMORACAL + 
                         NVL(( SELECT AUD.DIAS_MORA22_MARZ FROM CRED_AUD_SUMA_DIAS_VARIABLE AUD 
                           WHERE AUD.NUMERO_CREDITO = V.NUMERO_CREDITO
                         ),0)
    WHERE V.ORDENCAL IN(SELECT MIN(VA.ORDENCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE VA
                        WHERE VA.NUMERO_CREDITO =V.NUMERO_CREDITO
                        AND VA.ESTADOCAL = 'P'
                      )
    AND V.NUMERO_CREDITO IN(
      (SELECT AU.NUMERO_CREDITO FROM CRED_AUD_SUMA_DIAS_VARIABLE AU
       WHERE AU.OBSERVACION IN('APLICA')
       AND AU.DIAS_MORA22_MARZ >0
       AND TRUNC(AU.FECHA_SISTEMA)=TRUNC(SYSDATE)
       AND AU.CODIGO_GRUPO = PN_CODIGO_GRUPO
      )
    )
    AND V.ESTADOCAL = 'P';
 
  
    UPDATE CRED_RECLA_CARTERA_TEMPORAL VAM
    SET  VAM.ESTADO = 'E'
    WHERE (VAM.NUMERO_CREDITO,VAM.ORDENCAL) IN
    (
    SELECT TAB.NUMERO_CREDITO,ORDENCAL_VAR 
    FROM (     
      SELECT AU.NUMERO_CREDITO,
             AU.ORDENCAL_VAR, 
           ( select calificacion 
             from cred_calificacion_cartera cal
             where cal.codigo_grupo = AU.codigo_grupo 
             and cal.fecha_final = to_date('30/12/2020','dd/mm/yyyy')
             and  (AU.DIAS_MORA22_MARZ + AU.DIASMORA_VAR) between dias_min and dias_max
           ) calificacion
              
      FROM CRED_AUD_SUMA_DIAS_VARIABLE AU
       WHERE AU.OBSERVACION IN('APLICA')
       AND AU.DIAS_MORA22_MARZ >0
       AND TRUNC(AU.FECHA_SISTEMA)=TRUNC(SYSDATE)
       AND AU.ESTADO_VAR ='I'
       AND AU.CODIGO_GRUPO = PN_CODIGO_GRUPO
     )TAB --WHERE CALIFICACION NOT IN('A1','A2','A3','B1')
     WHERE CALIFICACION NOT IN('A1','A2','A3', NVL(CASE WHEN TRUNC(SYSDATE) <= TO_DATE('30/09/2020','dd/mm/yyyy') THEN 'B1' END,'A') )
     
    ) 
    AND VAM.ORDENCAL IN(SELECT MIN(VA.ORDENCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE VA
                        WHERE VA.NUMERO_CREDITO = VAM.NUMERO_CREDITO
                        AND VA.ESTADOCAL = 'P'
                       );
    
  EXCEPTION WHEN OTHERS THEN
  PV_ERR:=SQLERRM;
  
 END P_RECLA_CARTERA_MANT_VENCIDO;
  
 --=========================================================================================
 --=============================================================================================
  
 PROCEDURE P_RECLA_CARTERA_CAPITAL_CERO(PV_ERR  out VARCHAR2) 
  is
  
  begin
   -- PROCESO PARA CUANDO LAS CUOTAS ES SOLO INTERES Y VALOR DE CAPITAL EN CERO  
  UPDATE CRED_RECLA_CARTERA_TEMPORAL T 
  SET T.ESTADO = 'I'
  WHERE T.NUMERO_CREDITO IN
  ( SELECT  CT.NUMERO_CREDITO   
    FROM  CRED_RECLA_CARTERA_TEMPORAL CT
    WHERE ct.capitalcal = 0
    AND ct.numero_credito NOT  IN (SELECT  tt.numero_credito 
                                    FROM  CRED_RECLA_CARTERA_TEMPORAL tt
                                    WHERE  tt.numero_credito=ct.numero_credito
                                    AND tt.capitalcal > 0
                                    AND tt.estado ='E'
                                   )
   );
             
  
  EXCEPTION WHEN OTHERS THEN
    PV_ERR:=SQLERRM;
      
  END P_RECLA_CARTERA_CAPITAL_CERO;
   
   --=========================================================================================
  --=============================================================================================
  
PROCEDURE P_CREACION_CTA_MAYOR_EDAD(pv_error  out VARCHAR2) 
     
 IS
   LN_CUENTA_CERTIFICADOS NUMBER :=0;
   Pn_NumeroTrx         NUMBER :=0;
   lv_tipo_cuenta       varchar2(10):='Normal';
   ln_existe_cert       number:=0;
 BEGIN 
   ---PROCESO CREACION AUTOMATICO DE CTA DE CERTIFICADOS CUANDO  UN MENOR DE EDAD CUMPLE MAYORIA DE EDAD
   
   FOR C IN 
   (
        SELECT DISTINCT 
          CT.CODIGO_SOCIO ,  
          P.NUMERO_IDENTIFICACION cedula,
          case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                else op.razon_social end NOMBRES,
          (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(ct.codigo_socio)) ss) codigo_sucursal,
          1 CODIGO_AGENCIA,
          CT.CODIGO_ACT_FINANCIERA,
          CT.CUEN_NUMERO_CUENTA,
          CT.CODIGO_PRODUCTO ,
          VIMACOOP.PK_HELPERS_NUEVO_CORE.F_TIPO_IDENTIFICA_REPRE(ct.codigo_socio) SING_IDENF_REPRES,
          CANAL,
          VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_CORREO(CT.CODIGO_SOCIO) EMAIL,
          VIMACOOP.PK_HELPERS_NUEVO_CORE.F_IDENTIFICACION_REPRESENTANTE(ct.codigo_socio) SING_CEDULA_REPRESENTANTE,
          VIMACOOP.PK_HELPERS_NUEVO_CORE.F_NOMBRE_REPRESENTANTE(ct.codigo_socio) REPRESENTANTE
          FROM CAPTA_CUENTAS_SOCIOS CT
          inner join vimacoop.pers_personas p on ct.codigo_socio=p.codigo_persona
          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
          left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona

          WHERE CT.TIPO_CUENTA = 'RP'
          AND CT.CODIGO_PRODUCTO = 1
          AND CT.CODIGO_ESTADO IN (1,3)
          AND TRUNC((TO_NUMBER(TO_CHAR(trunc(sysdate),'YYYYMMDD')) -  
                        TO_NUMBER(TO_CHAR(pn.fecha_nacimiento,'YYYYMMDD') ) ) / 10000
                    )>=18
          AND CT.CUEN_NUMERO_CUENTA IN(
                  SELECT  MIN(CTS.CUEN_NUMERO_CUENTA)
                  FROM CAPTA_CUENTAS_SOCIOS CTS
                   WHERE CTS.CODIGO_SOCIO = CT.CODIGO_SOCIO 
                   AND CTS.CODIGO_PRODUCTO = 1
                   AND CTS.CODIGO_ESTADO IN (1,3)
                  )
          AND ct.CODIGO_SOCIO NOT IN (SELECT CS.CODIGO_SOCIO FROM CAPTA_CUENTAS_SOCIOS CS 
                                       WHERE CS.CODIGO_SOCIO = ct.CODIGO_SOCIO 
                                       AND CT.CODIGO_PRODUCTO =2
                                       AND CT.CODIGO_ESTADO =1
                                     )  
     ) loop
          select count(*)
          into ln_existe_cert 
          from capta_cuentas_socios  
          where codigo_socio = C.CODIGO_SOCIO
          and codigo_producto = 2
          and codigo_estado not in (2);
          
          if ln_existe_cert=0 then 
         
              update capta_cuentas_socios ct 
               set  ct.tipo_cuenta ='PR',
                    ct.cod_menor_edad =0
              where ct.codigo_socio = c.codigo_socio
              and ct.codigo_producto not in (2)
              and ct.codigo_estado not in (2);
              
              --'Socio debe realizar el proceso de actualizacion de informacion para seguir transaccionando-MAYOR DE EDAD',
               
              INSERT INTO CAPTA_MENSAJES_MAYOR_EDAD VALUES (1,C.CODIGO_SOCIO,3,SYSDATE,1,C.sing_cedula_representante,C.REPRESENTANTE,C.SING_IDENF_REPRES);
              
              BEGIN
                  if c.email is not null and length(c.email)>5  then
                      p_send_mail(c.email,
                                  'Socios mayores de edad', --pv_asunto
                                  'Socios mayores de edad', --pv_titulo
                                  'Crea le informa que su representante ha alacanzado la mayoria de edad,
                                   cuenta requiere actualizacion de informacion',
                                   1 --pn_codigo
                                  );
                  end if;
              EXCEPTION WHEN OTHERS THEN
                  NULL;
              END;
          end if; --existe certificados                            
    END LOOP;         
    

/*  EXCEPTION WHEN OTHERS THEN
  pv_error:=SQLERRM;*/
  
 END P_CREACION_CTA_MAYOR_EDAD;
 
 --=========================================================================================
 --=============================================================================================
 PROCEDURE P_PROVISION_INTERES_CUENTAS (Pn_CodigoEmpresa   in Number,
                                        Pd_FechaCalcula    in Date,
                                        Pn_CodigoCtasProvI in number,
                                        Pn_CodigoCtasProvF in number,
                                        Pv_CodigoError     out Varchar2)
  IS
              
   Ln_Bloqueo_Cheques       Number:=0;
   Ln_Interes1              Number;
   Ln_Interes2              Number;
   Ln_Interes3              Number;
   Ln_TotalInteres          Number;
   Ln_Valor                 Number;
   Lv_Periodicidad          Varchar2(10);
   Ln_NumeroTrx             Number;
   Lv_CodigoError           Varchar2(200);
   Ln_CodigoSucursal        Number;
   Ln_CodigoAgencia         Number;
   Ln_CodigoTransaccion     Number;
   Ln_CodigoConcepto        Number;
   Ln_NuevoSaldoDisp        Number;
   Ln_NuevoSaldoEncaje      Number;
   Ln_NuevoSaldoTotal       Number;
   Lv_Cadena                Varchar2(300);
   Ln_ValorCalcula          Number;
   Ld_FechaUltCapital       Date;
   Ln_Anos                  Number;
   Ln_Meses                 Number;
   Ln_Dias                  Number;
   Ln_CalculoInteres        Number;
   Lv_Cumple                Varchar2(1);
   Ln_bandera               Number;
   Pn_tiempo_Periodicidad   number(16,2):=0; --pasado a meses para el ahorro programado
   Pn_dias                  number:=0; --para el ahorro programado
   Pn_codigo_ahorro_lp      number:=0;--para el ahorro programado
   pn_codigo_periodicidad   VARCHAR2(3):=NULL;--para el ahorro programado
   Pn_NumeroCuotas          number:=0;--para el ahorro programado
   lv_tiene_finalidad_lucro varchar2(1);
   ln_tipo_persona          number:=0;
   ln_tran_ret_int          number:=0; 
   ln_concep_ret_int        number:=0;
   ln_total_interes         number:=0;
   ln_retencion             number:=0;
   ln_porcentaje_ret        number:=0;
   ln_nro_pago              number:=0;
   Ln_TasaAhorroProg        number:=0;
   ln_tasa                  number:=0;
   ln_premio_tasa           number:=0;
   ln_tasa_int1             number:=0; 
   ln_tasa_int2             number:=0; 
   ln_tasa_int3             number:=0;
   ln_tasa_fondo_smart      number:=0;
   ln_total_transa          number:=0;
  BEGIN
    --revisa que exista ejecutado el proceso de saldos_diarios_cuentas.
    P_VALIDA_PROCESO_AUTOMATICO(6,Pv_CodigoError);
    if Pv_CodigoError IS NOT NULL THEN
       Pv_CodigoError:='No puede ejecutar provision porque no se ha ejecutado el proceso 6 de saldos diarios de cuentas.';
       rollback;
       insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
       commit;
       return;
    end if;

    --fin proceso de validacion.
         
    delete from CONF_PRODUCTOS_CAPITALIZADOS;
    
    
    for s in (select codigo_empresa, codigo_moneda, codigo_act_financiera,canal,
              codigo_tipo_cli, codigo_producto,codigo_socio,codigo_estado,cuen_numero_cuenta,
              saldo_disp cuen_saldo_disp, saldo_encaje cuen_saldo_bloqueado, saldo_total cuen_saldo_total
              from capta_saldos_diarios_cuentas
              where fecha=trunc(Pd_FechaCalcula-1) --toma los saldos del dia anterior.
              --and cuen_numero_cuenta in  (62902) --quitar
              and codigo_estado not in (2)
              --and cuen_numero_cuenta||codigo_producto in 
              --(select cuen_numero_cuenta||codigo_producto from capta_cuentas_socios where codigo_estado not in (2))              
              order by codigo_producto 
     ) loop
  --      dbms_output.put_line('cta '||s.cuen_numero_cuenta||' socio '||s.codigo_socio);
        Ln_TotalInteres    := 0;
        Ln_Interes1        := 0;
        Ln_Interes2        := 0;
        Ln_Interes3        := 0;
        Ln_Bloqueo_Cheques :=0;
        ln_tasa_int1       :=0;
        ln_tasa_int2       :=0;
        ln_tasa_int3       :=0;        
        BEGIN
          SELECT (SELECT ss.codigo_agencia FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO( s.codigo_socio)) ss) codigo_sucursal, 
          1 codigo_agencia
          INTO   Ln_CodigoSucursal, Ln_CodigoAgencia
          FROM  dual;
        EXCEPTION WHEN NO_DATA_FOUND THEN
         Pv_CodigoError:=SQLERRM||' NO EXISTE EL SOCIO'|| s.codigo_socio;
        END;
        
  --      dbms_output.put_line('ok clientes');      
        BEGIN  
          SELECT codigo_transaccion, codigo_concepto
          INTO   Ln_CodigoTransaccion, Ln_CodigoConcepto
          FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
          WHERE  id_transa             = 7
          AND    codigo_act_financiera = s.codigo_act_financiera
          AND    codigo_tipo_cli       = s.codigo_tipo_cli
          AND    codigo_moneda         = s.codigo_moneda
          AND    codigo_producto       = s.codigo_producto
          AND    codigo_empresa        = s.codigo_empresa;
        EXCEPTION WHEN NO_DATA_FOUND THEN
         Pv_CodigoError:=SQLERRM || ' NO EXISTE LA TRANSACCION ID_TRANSA = 7 DEL PRODUCTO ' || s.codigo_producto;
        END;
  --     dbms_output.put_line('ok id_transa');
        BEGIN
          SELECT fecha_ult_capitalizacion
          INTO   Ld_FechaUltCapital
          FROM   CONF_PRODUCTOS_TIPO_CLIENTE
          WHERE  codigo_act_financiera = s.codigo_act_financiera
          AND    codigo_tipo_cli       = s.codigo_tipo_cli
          AND    codigo_moneda         = s.codigo_moneda
          AND    codigo_producto       = s.codigo_producto
          AND    codigo_empresa        = s.codigo_empresa;
        EXCEPTION WHEN NO_DATA_FOUND THEN
         Pv_CodigoError:=SQLERRM||' NO EXISTE LA FECHA DE CAPITALIZACION DEL PRODUCTO' || s.codigo_producto;
        END;  
  --      dbms_output.put_line('ok. produc x tipos cli');
        for p in ( SELECT * 
                   FROM   CONF_TIPOS_PRODUCTOS_CAPTA
                   WHERE  codigo_producto       = s.codigo_producto
                   AND    codigo_act_financiera = s.codigo_act_financiera
                   AND    codigo_tipo_cli       = s.codigo_tipo_cli
                   AND    codigo_moneda         = s.codigo_moneda
                   AND    codigo_empresa        = s.codigo_empresa
                   ORDER BY codigo_empresa,codigo_act_financiera,codigo_tipo_cli,codigo_moneda,codigo_producto,codigo_capta_vista ) loop
                     
            for i in ( SELECT * 
                       FROM   CONF_INTERES_PRODUCTOS_CAPTA
                       WHERE  codigo_producto       = p.codigo_producto
                       AND    codigo_act_financiera = p.codigo_act_financiera
                       AND    codigo_moneda         = p.codigo_moneda
                       AND    codigo_empresa        = p.codigo_empresa
                       AND    codigo_capta_vista    = p.codigo_capta_vista
                       AND    si_no                 = 'S' ) loop
                -- ojo ... considerar los rangos de saldos para el interes         
                -- se debe tomar el periodo (diario, Mensual, Anual)
                -- Anual=360 r.base_calculo1
                -- Mensual = 30
                -- diario = 1
                Ln_CalculoInteres := 0;
                Ln_bandera:=0;

                --=================================================================================
                --=================================================================================

                --SOLO PARA AHORRO PROGRAMADO
                IF I.CODIGO_PRODUCTO = 3 THEN --SOLO PARA AHORRO PROGRAMADO
                  Ln_bandera:=1;                           
                  Pn_tiempo_Periodicidad := 0; 
                  Pn_dias                := 0; 
                  Pn_codigo_ahorro_lp    := 0;
                  pn_codigo_periodicidad := NULL;
                  Pn_NumeroCuotas        := 0;
                  Ln_TasaAhorroProg      :=0;
                   
                  begin
                    select codigo_ahorro_lp 
                    into Pn_codigo_ahorro_lp 
                    from CAPTA_CUENTAS_AHORRO_PROG
                    where cuen_numero_cuenta=s.cuen_numero_cuenta
                    and tipo_transaccion = 'C'
                    AND codigo_empresa = s.codigo_empresa
                    and rownum=1;
                  exception when no_data_found then
                    Pn_codigo_ahorro_lp:=0;
                  end;  

                  begin
                    select codigo_periodicidad,numero_cuotas, tasa_interes
                    into pn_codigo_periodicidad,Pn_NumeroCuotas, Ln_TasaAhorroProg
                    from CAPTA_CAB_AHORRO_PROGRAMADO a
                    where a.codigo_ahorro_lp = Pn_codigo_ahorro_lp
                    and codigo_empresa = s.codigo_empresa
                    and rownum=1;
                  exception when no_data_found then
                    Ln_TasaAhorroProg:=0;
                  end;  

                  Ln_Interes1 := s.cuen_saldo_total * ( Ln_TasaAhorroProg / 100 ) / 360; 
                  Ln_TotalInteres := Ln_TotalInteres + nvl(Ln_Interes1,0);
                  Ln_CalculoInteres := Ln_CalculoInteres + 1;
                  ln_tasa_int1:=Ln_TasaAhorroProg;
                  ln_tasa_int2:=Ln_TasaAhorroProg;
                  ln_tasa_int3:=Ln_TasaAhorroProg;
                  

                --termina AHORRO PROGRAMADO
                --=================================================================================
                --=================================================================================
                ---PARA OTRAS CUENTAS DIFERENTES DEL AHORRO PROGRAMADO
                END IF; --AHORRO PROGRAMADO
                
                IF I.CODIGO_PRODUCTO = 14 THEN --PARA FONDO SMART
                  Ln_bandera:=1;
                  ln_tasa_fondo_smart      :=0;
                  --extrae contrato de fondo smart.
                  begin
                    select max(tasa_interes)
                    into ln_tasa_fondo_smart
                    from capta_fondo_smart 
                    WHERE CUEN_NUMERO_CUENTA_FS=S.CUEN_NUMERO_CUENTA
                    AND estado='N';
                  exception when no_data_found then
                    ln_tasa_fondo_smart:=0;
                  end;  
                  
                  ln_tasa_fondo_smart:=nvl(ln_tasa_fondo_smart,0);
                  
                  Ln_Interes1 := s.cuen_saldo_total * ( ln_tasa_fondo_smart / 100 ) / 360; 
                  Ln_TotalInteres := Ln_TotalInteres + nvl(Ln_Interes1,0);
                  Ln_CalculoInteres := Ln_CalculoInteres + 1;
                  ln_tasa_int1:=ln_tasa_fondo_smart;
                  ln_tasa_int2:=ln_tasa_fondo_smart;
                  ln_tasa_int3:=ln_tasa_fondo_smart;
                END IF; --FONDO SMART
                
                IF I.CODIGO_PRODUCTO NOT IN (3,14) THEN --PARA PRODUCTOS DIFERENTES A AHORRO PROG Y FONDO SMART.
                    --verifica si existe premio en la tasa de interes.
                    begin
                      SELECT max(valor_adicional) 
                      into ln_premio_tasa
                      from capta_premio_tasa 
                      where codigo_socio=s.codigo_socio
                      and to_char(fecha_carga,'MM')=to_char(Pd_FechaCalcula,'MM')
                      AND to_char(fecha_carga,'YYYY')=to_char(Pd_FechaCalcula,'YYYY');
                    exception when no_data_found then 
                      ln_premio_tasa:=0;
                    when others then 
                      Pv_CodigoError:='Error al tratar de obtener el premio por uso de APP. ' || sqlerrm;
                      return;
                    end; 
                    ---ln_premio_tasa:=nvl(ln_premio_tasa,0);
                    ln_premio_tasa:=0;--cambiado 23062022 por entraga en vigencia el nuevo instructivo de tasas req: TASAS MANUAL VR 44 12                   
                    for r in ( SELECT *   
                               FROM   CONF_RANGOS_CALC_INTERES_CAPTA
                               WHERE  codigo_producto            = i.codigo_producto
                               AND    codigo_act_financiera      = i.codigo_act_financiera
                               AND    codigo_moneda              = i.codigo_moneda
                               AND    codigo_tip_int_capta_vista = i.codigo_tip_int_capta_vista
                               AND    codigo_capta_vista         = i.codigo_capta_vista
                               AND    codigo_empresa             = i.codigo_empresa
                               AND    trunc(Pd_FechaCalcula)             >= trunc(fecha_vigencia_inicial)
                               AND    trunc(Pd_FechaCalcula)             <= trunc(fecha_vigencia_final)
                               AND     nvl(canal,'T') = nvl(s.canal,'T')) loop
                               
                               Ln_bandera:=1;                           
                           --se hace round de 0 solamente para poder comparar con enteros y no considerar los decimales 
                           --en la comparacion, ej sald disp=20.23 entonces este se comparara en el rango de 0  20,
                           --sald disp=20.65 se considerara en el rango 21 a 100 y asi susesivamente.
                            if round(s.cuen_saldo_disp,2) between r.rango_inicial and r.rango_final then
                                if i.codigo_tip_int_capta_vista    = 1 then
                                   --mod. el 4/2/2018 para premio tasa
                                   ln_tasa:=r.tasa;
                                   if i.codigo_producto=1 then --solo para ahorros vista
                                      ln_tasa:=r.tasa+ln_premio_tasa;
                                   end if;
                                   --fin mod.
                                   
                                   Ln_Interes1 := s.cuen_saldo_disp * ( ln_tasa / 100 ) / r.base_calculo1; 
                                   Ln_TotalInteres := Ln_TotalInteres + Ln_Interes1;
                                   Ln_CalculoInteres := Ln_CalculoInteres + 1;
                                   ln_tasa_int1:=ln_tasa;
                                   
                                end if;
                            end if;
                            
                            if round(s.cuen_saldo_bloqueado,2) between r.rango_inicial and r.rango_final then
                               if i.codigo_tip_int_capta_vista = 2 then
                                   --mod. el 4/2/2018 para premio tasa
                                   ln_tasa:=r.tasa;
                                   if i.codigo_producto=1 then --solo para ahorros vista
                                      ln_tasa:=r.tasa+ln_premio_tasa;
                                   end if;
                                   --fin mod.                               
                                  Ln_Interes2 := s.cuen_saldo_bloqueado * ( ln_tasa / 100 ) / r.base_calculo1; 
                                  Ln_TotalInteres := Ln_TotalInteres + Ln_Interes2;
                                  Ln_CalculoInteres := Ln_CalculoInteres + 1;
                                  ln_tasa_int2:=ln_tasa;
                               end if;
                            end if;
                               
                            if round(s.cuen_saldo_total,2) between r.rango_inicial and r.rango_final then
                               if i.codigo_tip_int_capta_vista = 3 then
                                   --mod. el 4/2/2018 para premio tasa
                                   ln_tasa:=r.tasa;
                                   if i.codigo_producto=1 then --solo para ahorros vista
                                      ln_tasa:=r.tasa+ln_premio_tasa;
                                   end if;
                                   --fin mod.
                                                                  
                                  -- nuevo para que considere el interes unicamente sobre el
                                  -- saldo total restando el valor de cheques.
                                  Ln_Bloqueo_Cheques:=0;
                                  SELECT nvl(sum(nvl(valor_bloqueo,0)),0) 
                                  INTO   Ln_Bloqueo_Cheques
                                  FROM CAPTA_CUENTAS_BLOQUEADAS 
                                  WHERE  codigo_bloqueo        = 1 -- el 1 significa que es por cheques
                                  AND    cuen_numero_cuenta    = s.cuen_numero_cuenta
                                  AND    codigo_producto       = s.codigo_producto
                                  AND    codigo_act_financiera = s.codigo_act_financiera
                                  AND    codigo_tipo_cli       = s.codigo_tipo_cli
                                  AND    codigo_moneda         = s.codigo_moneda
                                  AND    codigo_empresa        = s.codigo_empresa;
                                  -- fin nuevo
                                  Ln_Interes3 := (s.cuen_saldo_total-Ln_Bloqueo_Cheques) * (ln_tasa / 100 ) / r.base_calculo1; 
                                  Ln_TotalInteres := Ln_TotalInteres + Ln_Interes3;
                                  Ln_CalculoInteres := Ln_CalculoInteres + 1;
                                  ln_tasa_int3:=ln_tasa;

                                  --dbms_output.put_line('saldo calcula: ' || (s.cuen_saldo_total-Ln_Bloqueo_Cheques) || ' tasa: ' || r.tasa || ' Int: ' || Ln_Interes3 || ' Tot Int: ' || Ln_TotalInteres );                           
                               end if;
                            end if;
                    end loop;
                END IF;
                ln_bandera:=1; --retirar miguel
                if Ln_bandera=0 then
                  Pv_CodigoError:='No existe tasa de interes de acuerdo a condiciones especificadas. Prod: '||p.codigo_producto || 'Canal: '||s.canal;
                  rollback;
                  insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                  commit;

                  return;
                end if;
                 
                if Ln_CalculoInteres = 0 then
                   null;
                  -- insert into PROCESOS_DIARIOS_EXITO values ('P_PROVISION_INTERES_CUENTAS',' No calcula interes posible error en rangos de saldos ' || 'CUENTA:' || s.cuen_numero_cuenta || '  PRODUCTO: ' || s.codigo_producto, Pd_FechaCalcula );
                end if;
            end loop;
        end loop;

        UPDATE CAPTA_CUENTAS_SOCIOS set PROVISION = nvl(PROVISION,0) + nvl(Ln_TotalInteres,0)
        WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
        AND    codigo_producto       = s.codigo_producto
        AND    codigo_act_financiera = s.codigo_act_financiera
        AND    codigo_moneda         = s.codigo_moneda
        AND    codigo_tipo_cli       = s.codigo_tipo_cli
        AND    codigo_empresa        = s.codigo_empresa;
        if sql%notfound then
           -- dbms_output.put_line('No actualizo cuenta' || s.cuen_numero_cuenta);
           insert into PROCESOS_DIARIOS_EXITO values ('P_PROVISION_INTERES_CUENTAS','No actualizo cuenta' || s.cuen_numero_cuenta|| '  PRODUCTO: ' || s.codigo_producto, Pd_FechaCalcula );
        end if;

        
        UPDATE CAPTA_PROVISION_CUENTAS SET provision_saldo_disp   = nvl(provision_saldo_disp,0)   + NVL(Ln_Interes1,0), 
                                     provision_saldo_encaje = nvl(provision_saldo_encaje,0) + nvl(Ln_Interes2,0),
                                     provision_saldo_total  = nvl(provision_saldo_total,0)  + nvl(Ln_Interes3,0)
        WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
        AND    codigo_producto       = s.codigo_producto
        AND    codigo_act_financiera = s.codigo_act_financiera
        AND    codigo_moneda         = s.codigo_moneda
        AND    codigo_tipo_cli       = s.codigo_tipo_cli
        AND    codigo_empresa        = s.codigo_empresa
        RETURNING provision_saldo_disp, provision_saldo_encaje, provision_saldo_total 
        INTO Ln_NuevoSaldoDisp, Ln_NuevoSaldoEncaje, Ln_NuevoSaldoTotal;

        

        if sql%notfound then                                   
           Ln_NuevoSaldoDisp:=nvl(Ln_Interes1,0);
           Ln_NuevoSaldoEncaje:=nvl(Ln_Interes2,0);
           Ln_NuevoSaldoTotal:=nvl(Ln_Interes3,0);
           INSERT INTO CAPTA_PROVISION_CUENTAS VALUES ( s.codigo_empresa, s.codigo_act_financiera,s.codigo_moneda,s.codigo_tipo_cli,s.codigo_producto,s.cuen_numero_cuenta, Ln_Interes1, Ln_Interes2, Ln_Interes3);
        end if;
        INSERT INTO CAPTA_PROVISION_CUENTAS_X_FEC VALUES 
        (s.codigo_empresa, s.codigo_act_financiera, s.codigo_moneda, s.codigo_tipo_cli, s.codigo_producto, 
        s.cuen_numero_cuenta, Ln_Interes1, Ln_Interes2, Ln_Interes3, 
        nvl(userenv('terminal'),'SERVIDOR'), trunc(Pd_FechaCalcula), s.cuen_saldo_disp, 
        s.cuen_saldo_bloqueado, s.cuen_saldo_total,s.codigo_socio, ln_tasa_int1, ln_tasa_int2, ln_tasa_int3);
        
        ------------------------- Capitalizacion
        begin
          SELECT valor, periodicidad
          INTO   Ln_Valor, Lv_Periodicidad
          FROM   CONF_CAPITALIZACION_CAPTA
          WHERE  codigo_act_financiera = s.codigo_act_financiera
          AND    codigo_moneda         = s.codigo_moneda
          AND    codigo_producto       = s.codigo_producto
          AND    codigo_capta_vista    = 2
          AND    codigo_empresa        = s.codigo_empresa;
          Ln_Anos  := months_between(trunc(Pd_FechaCalcula), Ld_FechaUltCapital)/12;
          Ln_Meses := months_between(trunc(Pd_FechaCalcula), Ld_FechaUltCapital);
          Ln_Dias  := trunc(Pd_FechaCalcula) - Ld_FechaUltCapital;
          
          if Lv_Periodicidad = 'D' and Ln_Dias = Ln_Valor then
             PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( s.codigo_empresa,
                                            s.codigo_act_financiera,
                                            s.codigo_tipo_cli,
                                            s.codigo_producto,
                                            s.codigo_moneda,
                                            Ln_CodigoConcepto,
                                            s.cuen_numero_cuenta,
                                            null,  -- cedula
                                            Ln_CodigoTransaccion,
                                            'Capitaliza',
                                            Ln_TotalInteres,
                                            0,
                                            'Capitalizacion de Intereses',
                                            Ln_CodigoSucursal,   
                                            Ln_CodigoAgencia,
                                            NVL(userenv('terminal'),'SERVIDOR'),
                                            3,
                                            Ln_CodigoSucursal,
                                            null, --cuenta contable que mod. en transa
                                            Ln_NumeroTrx,
                                            Lv_CodigoError );
             --dbms_output.put_line('Ya vuelve de crear transaccion' || s.cuen_numero_cuenta);                           
             if Lv_CodigoError is not null then
                Pv_CodigoError := Lv_CodigoError;
                rollback;
                insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                commit;
                return;
             end if;
             
             UPDATE CAPTA_CUENTAS_SOCIOS 
             set PROVISION = 0
             where cuen_numero_cuenta=s.cuen_numero_cuenta
             and codigo_producto=s.codigo_producto
             AND codigo_moneda=s.codigo_moneda;
             
             UPDATE CAPTA_PROVISION_CUENTAS SET provision_saldo_disp   = 0,
                                          provision_saldo_encaje = 0,
                                          provision_saldo_total  = 0
             WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
             AND    codigo_producto       = s.codigo_producto
             AND    codigo_act_financiera = s.codigo_act_financiera
             AND    codigo_moneda         = s.codigo_moneda
             AND    codigo_tipo_cli       = s.codigo_tipo_cli
             AND    codigo_empresa        = s.codigo_empresa;

             UPDATE CONF_PRODUCTOS_CAPITALIZADOS SET codigo_empresa = s.codigo_empresa
             WHERE  codigo_producto       = s.codigo_producto
             AND    codigo_act_financiera = s.codigo_act_financiera
             AND    codigo_moneda         = s.codigo_moneda
             AND    codigo_empresa        = s.codigo_empresa
             AND    codigo_tipo_cli       = s.codigo_tipo_cli;
             if sql%notfound then
                INSERT INTO CONF_PRODUCTOS_CAPITALIZADOS VALUES ( s.codigo_producto, s.codigo_act_financiera, s.codigo_moneda, s.codigo_empresa, s.codigo_tipo_cli );
             end if;
    
          elsif Lv_Periodicidad = 'M' and Ln_Meses = Ln_Valor then
             if trunc(Pd_FechaCalcula) = last_day(trunc(Pd_FechaCalcula)) 
             and s.codigo_producto<>2 then --capitaliza todos los prod. menos cert. mod. 21/09/2012
                 ln_total_transa:=Ln_NuevoSaldoDisp + Ln_NuevoSaldoEncaje + Ln_NuevoSaldoTotal;
                 if ln_total_transa<0 then
                    insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','ACREDITA INTERES: ','cuenta: ' || s.cuen_numero_cuenta || 'p: ' || s.codigo_producto
                    || ' val: ' || ln_total_transa,sysdate);

                    ln_total_transa:=0; 
                 end if;
                 
                 PK_GENERA_MOVIMIENTOS.P_TRANSACCION (s.codigo_empresa,
                                                s.codigo_act_financiera,
                                                s.codigo_tipo_cli,
                                                s.codigo_producto,
                                                s.codigo_moneda,
                                                Ln_CodigoConcepto,
                                                s.cuen_numero_cuenta,
                                                null,  -- cedula
                                                Ln_CodigoTransaccion,
                                                'Capitaliza',
                                                ln_total_transa,
                                                0,
                                                'Capitalizacion de Intereses',
                                                Ln_CodigoSucursal,   
                                                Ln_CodigoAgencia,
                                                NVL(userenv('terminal'),'SERVIDOR'),
                                                3,
                                                Ln_CodigoSucursal,
                                                null, --cuenta contable que mod. en transa
                                                Ln_NumeroTrx,
                                                Lv_CodigoError );
                                 
                 if Lv_CodigoError is not null then
                    Ln_NuevoSaldoDisp:=Ln_NuevoSaldoDisp + Ln_NuevoSaldoEncaje + Ln_NuevoSaldoTotal;
                    Pv_CodigoError := 'cuenta: ' || s.cuen_numero_cuenta || 'p: ' || s.codigo_producto
                    || ' val: ' || Ln_NuevoSaldoDisp
                    || 'Err: ' || Lv_CodigoError;
                    rollback;
                    insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                    commit;
                    return;
                 end if;
                 
                 --28/12/2018 M.V. realiza la retencion si es persona juridica y si tiene fines de lucro
                 begin


                   /*
                   select tiene_finalidad_lucro, sing_tipopersona
                   into lv_tiene_finalidad_lucro, ln_tipo_persona
                   from socios 
                   where codigo_socio=s.codigo_socio;
                   */
                   
                   select case when finalidad_lucro='1' then 'S' else 'N' end, p.codigo_tipo_persona
                   into lv_tiene_finalidad_lucro, ln_tipo_persona
                   from vimacoop.pers_personas p
                   left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona     
                   where p.codigo_persona=s.codigo_socio;

                   
                 exception when others then 
                   Pv_CodigoError:='Error al tratar de obtener si tiene finalidad de lucro el socio. ' || sqlerrm;
                   rollback;
                   insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                   commit;
                   return;
                 end;                                                                 
                 
                 if ln_tipo_persona=2 and lv_tiene_finalidad_lucro='S' and s.codigo_producto=1 then --solo si es persona juridica genera retencion 
                    --genera transaccion de debito
                    begin --obtiene transaccion de vencimiento de intereses
                        SELECT codigo_transaccion, codigo_concepto 
                        into ln_tran_ret_int, ln_concep_ret_int
                        FROM CONF_CODIGO_CONCEPTOS_TRAN_TN 
                        where codigo_producto=s.codigo_producto
                        and id_transa=19; --19=Retencion int. 2% Ahorros
                                  
                    exception when others then
                        Pv_CodigoError:='-PK_PROCESOS_AUTOMATICOS.P_PROVISION_INTERES_CUENTAS- No existe configrado el tipo de transaccion para retencion Interes 2%.. ' || sqlerrm;
                        rollback;
                        insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                        commit;
                        return;
                    end; 
                    
                    --calcula el valor de la retencion
                    ln_total_interes:=Ln_NuevoSaldoDisp + Ln_NuevoSaldoEncaje + Ln_NuevoSaldoTotal;
                    ln_porcentaje_ret:=2;
                    ln_retencion:=round((ln_total_interes*round(ln_porcentaje_ret/100,2)),2);
                    if ln_retencion>0 then                               
                        PK_GENERA_MOVIMIENTOS.P_TRANSACCION(s.codigo_empresa,
                                                            s.codigo_act_financiera,
                                                            s.codigo_tipo_cli,
                                                            s.codigo_producto,
                                                            s.codigo_moneda,
                                                            ln_concep_ret_int,
                                                            s.cuen_numero_cuenta,
                                                            null, --numero cedula
                                                            ln_tran_ret_int,
                                                            'Ret.Int.',
                                                            ln_retencion,
                                                            0,
                                                            'Retencion Impuesto a la Renta',
                                                            Ln_CodigoSucursal,
                                                            1, --agencia
                                                            NVL(userenv('terminal'),'SERVIDOR'),
                                                            3,
                                                            Ln_CodigoSucursal,
                                                            null, --cuenta contable que mod. en transa
                                                            Ln_NumeroTrx,
                                                            Lv_CodigoError);  
                        if Lv_CodigoError is not null then
                           Pv_CodigoError := 'Err. Generar N/D Ret. ' || Lv_CodigoError;
                           rollback;
                           insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                           commit;
                           return;
                        end if;

                        --INSERTA DATOS DEL PAGO DE INTERES.
                        BEGIN
                           SELECT NVL(MAX(NRO_PAGO),0)+1
                           INTO ln_nro_pago
                           FROM CAPTA_REGISTRA_PAGO_INTERES                    
                           WHERE CODIGO_SOCIO=S.CODIGO_SOCIO;

                           INSERT INTO CAPTA_REGISTRA_PAGO_INTERES VALUES(ln_nro_pago,
                                                                         s.codigo_empresa,
                                                                         Ln_NumeroTrx, --codigo_movimiento
                                                                         sysdate, --fecha pago
                                                                         ln_total_interes,
                                                                         ln_retencion, --valor retencion
                                                                         round(ln_total_interes-ln_retencion,2), --interes neto
                                                                         NULL,
                                                                         NULL,
                                                                         3, --codigo usuario
                                                                         sysdate,
                                                                         'P', --P=PENDIENTE GENERAR RET, G=GENERADO RETENCION
                                                                         S.CODIGO_SOCIO,
                                                                         ln_porcentaje_ret  --porcentaje retencion.
                                                                         );
                       EXCEPTION
                       WHEN OTHERS THEN
                           Pv_CodigoError := 'Err. al tratar de guardar el pago de interes..' || sqlerrm;
                           rollback;
                           insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                           commit;
                           return;
                       END;                          
                    end if;--retencion>0 
                 end if; --solo si es persona juridica genera retencion 
                 
                 --fin realiza retencion.
                 
                 UPDATE CAPTA_CUENTAS_SOCIOS 
                 set PROVISION = 0
                 WHERE  cuen_numero_cuenta=s.cuen_numero_cuenta
                 and codigo_producto=s.codigo_producto
                 and codigo_moneda=s.codigo_moneda;

                 UPDATE CAPTA_PROVISION_CUENTAS SET provision_saldo_disp   = 0,
                                              provision_saldo_encaje = 0,
                                              provision_saldo_total  = 0
                 WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
                 AND    codigo_producto       = s.codigo_producto
                 AND    codigo_act_financiera = s.codigo_act_financiera
                 AND    codigo_moneda         = s.codigo_moneda
                 AND    codigo_tipo_cli       = s.codigo_tipo_cli
                 AND    codigo_empresa        = s.codigo_empresa;

                 UPDATE CONF_PRODUCTOS_CAPITALIZADOS SET codigo_empresa = s.codigo_empresa
                 WHERE  codigo_producto       = s.codigo_producto
                 AND    codigo_act_financiera = s.codigo_act_financiera
                 AND    codigo_moneda         = s.codigo_moneda
                 AND    codigo_empresa        = s.codigo_empresa
                 AND    codigo_tipo_cli       = s.codigo_tipo_cli;
                 if sql%notfound then
                    INSERT INTO CONF_PRODUCTOS_CAPITALIZADOS VALUES ( s.codigo_producto, s.codigo_act_financiera, s.codigo_moneda, s.codigo_empresa, s.codigo_tipo_cli );
                 end if;
        
             end if;

          elsif Lv_Periodicidad = 'A' and Ln_Anos = Ln_Valor then
             if trunc(Pd_FechaCalcula) = to_date('31-12-'||to_char(Pd_FechaCalcula,'yyyy'),'dd-mm-yyyy')
             and s.codigo_producto<>2 then --capitaliza todos los prod. menos cert. mod. 21/09/2012

                 PK_GENERA_MOVIMIENTOS.P_TRANSACCION (s.codigo_empresa,
                                                s.codigo_act_financiera,
                                                s.codigo_tipo_cli,
                                                s.codigo_producto,
                                                s.codigo_moneda,
                                                Ln_CodigoConcepto,
                                                s.cuen_numero_cuenta,
                                                null,  -- cedula
                                                Ln_CodigoTransaccion,
                                                'Capitaliza',
                                                Ln_NuevoSaldoDisp + Ln_NuevoSaldoEncaje + Ln_NuevoSaldoTotal,
                                                0,
                                                'Capitalizacion de Intereses',
                                                Ln_CodigoSucursal,   
                                                Ln_CodigoAgencia,
                                                NVL(userenv('terminal'),'SERVIDOR'),
                                                3,
                                                Ln_CodigoSucursal,
                                                null, --cuenta contable que mod. en transa
                                                Ln_NumeroTrx,
                                                Lv_CodigoError );
                                 
                 if Lv_CodigoError is not null then
                    Pv_CodigoError := Lv_CodigoError;
                    rollback;
                    insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                    commit;
                    return;
                 end if;

                 UPDATE CAPTA_CUENTAS_SOCIOS 
                 set PROVISION = 0
                 WHERE  cuen_numero_cuenta=s.cuen_numero_cuenta
                 and codigo_producto=s.codigo_producto;
                 
                 UPDATE CAPTA_PROVISION_CUENTAS SET provision_saldo_disp   = 0,
                                              provision_saldo_encaje = 0,
                                              provision_saldo_total  = 0
                 WHERE  cuen_numero_cuenta    = s.cuen_numero_cuenta
                 AND    codigo_producto       = s.codigo_producto
                 AND    codigo_act_financiera = s.codigo_act_financiera
                 AND    codigo_moneda         = s.codigo_moneda
                 AND    codigo_tipo_cli       = s.codigo_tipo_cli
                 AND    codigo_empresa        = s.codigo_empresa;

                 UPDATE CONF_PRODUCTOS_CAPITALIZADOS SET codigo_empresa = s.codigo_empresa
                 WHERE  codigo_producto       = s.codigo_producto
                 AND    codigo_act_financiera = s.codigo_act_financiera
                 AND    codigo_moneda         = s.codigo_moneda
                 AND    codigo_empresa        = s.codigo_empresa
                 AND    codigo_tipo_cli       = s.codigo_tipo_cli;
                 if sql%notfound then
                    INSERT INTO CONF_PRODUCTOS_CAPITALIZADOS VALUES ( s.codigo_producto, s.codigo_act_financiera, s.codigo_moneda, s.codigo_empresa, s.codigo_tipo_cli );
                 end if;
    
             end if;
          end if;
        exception when no_data_found then
          insert into PROCESOS_DIARIOS_EXITO values ('P_PROVISION_INTERES_CUENTAS',' no tiene capitalizacion ...' || ' Tipo Cliente: ' || S.CODIGO_TIPO_CLI || ' Producto ' || S.CODIGO_PRODUCTO, Pd_FechaCalcula );
          -- dbms_output.put_line(' no tiene capitalizacion ...' || ' Tipo Cliente: ' || S.CODIGO_TIPO_CLI || ' Producto ' || S.CODIGO_PRODUCTO );
        end;  --  Fin de Capitalizacion

        -- Costos de Administracion
        
        for ad in ( SELECT * 
                    FROM   CONF_COSTO_ADMINISTRAT_CAPTA
                    WHERE  codigo_producto       = s.codigo_producto
                    AND    codigo_act_financiera = s.codigo_act_financiera
                    AND    codigo_tipo_cli       = s.codigo_tipo_cli
                    AND    codigo_moneda         = s.codigo_moneda
                    AND    codigo_capta_vista    = 4
                    AND    codigo_empresa        = s.codigo_empresa ) loop
           
           Ln_ValorCalcula := 0;
           Lv_Cumple := 'S';
           for co in ( SELECT * 
                       FROM   CONF_DETALLE_CONDICIONES_TN
                       WHERE  codigo_condicion = ad.codigo_condicion
                       AND    codigo_empresa   = ad.codigo_empresa ) loop
               if co.promedio = 'S' then      
                  Lv_Cadena := 'SELECT sum('||co.campo_calcula||') FROM '||co.nombre_tabla||' '||
                               'WHERE  cuen_numero_cuenta = '||s.cuen_numero_cuenta||' '||
                               'AND    codigo_act_financiera = '||s.codigo_act_financiera||' '||
                               'AND    codigo_tipo_cli = '||s.codigo_tipo_cli||' '||
                               'AND    codigo_moneda = '||s.codigo_moneda||' ' ||
                               'AND    codigo_producto = '||s.codigo_producto||' '||
                               'AND    codigo_empresa     = '||s.codigo_empresa||' '||
                               'AND    fecha >= trunc(Pd_FechaCalcula)-'||co.dias_promedio;
               else
                  Lv_Cadena := 'SELECT '||co.campo_calcula||' FROM '||co.nombre_tabla||' '||
                               'WHERE  cuen_numero_cuenta = '||s.cuen_numero_cuenta||' '||
                               'AND    codigo_act_financiera = '||s.codigo_act_financiera||' '||
                               'AND    codigo_tipo_cli = '||s.codigo_tipo_cli||' '||
                               'AND    codigo_moneda = '||s.codigo_moneda||' ' ||
                               'AND    codigo_producto = '||s.codigo_producto||' '||
                               'AND    codigo_empresa     = '||s.codigo_empresa;
               end if;                
               --dbms_output.put_line(lv_cadena);
               
               execute immediate Lv_Cadena into Ln_ValorCalcula;             
               
               if co.promedio = 'S' then
                  Ln_ValorCalcula := Ln_ValorCalcula / co.dias_promedio;
               end if;
               if co.signo = '>' then
                  if Ln_ValorCalcula <= co.valor then
                     Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               elsif co.signo = '<' then
                   if Ln_ValorCalcula >= co.valor then
                      Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               elsif co.signo = '<=' then
                   if Ln_ValorCalcula > co.valor then
                      Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               elsif co.signo = '>=' then
                   if Ln_ValorCalcula < co.valor then
                      Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               elsif co.signo = '=' then
                   if Ln_ValorCalcula <> co.valor then
                      Ln_ValorCalcula := 0;
                      Lv_Cumple := 'N';
                   end if;
               end if;
           end loop;
           -- 
           if Lv_Cumple = 'S' then
               if ad.valor_porcent = 'V' then
                  Ln_ValorCalcula := ad.valor;
              else
                  Ln_ValorCalcula := Ln_ValorCalcula * ( ad.valor / 100 );
              end if;
            else
               Ln_ValorCalcula := 0;
           end if;
           if Ln_ValorCalcula <> 0 then
               if ad.periodicidad = 'D' then
                  PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( s.codigo_empresa,
                                                 s.codigo_act_financiera,
                                                 s.codigo_tipo_cli,
                                                 s.codigo_producto,
                                                 s.codigo_moneda,
                                                 ad.codigo_concepto,
                                                 s.cuen_numero_cuenta,
                                                 null,  -- cedula
                                                 ad.codigo_transaccion,
                                                 'Costos',
                                                 Ln_ValorCalcula,
                                                 0,
                                                 'Costos Administrativos',
                                                 Ln_CodigoSucursal,   
                                                 Ln_CodigoAgencia,
                                                 NVL(userenv('terminal'),'SERVIDOR'),
                                                 3,
                                                 Ln_CodigoSucursal,
                                                 null, --cuenta contable que mod. en transa
                                                 Ln_NumeroTrx,
                                                 Lv_CodigoError );
                 if Lv_CodigoError is not null then
                     Pv_CodigoError := Lv_CodigoError;
                    rollback;
                    insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                    commit;
                     return;
                 end if;
               elsif ad.periodicidad = 'M'  then
                   if trunc(Pd_FechaCalcula) = last_day(trunc(Pd_FechaCalcula)) then
                      PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( s.codigo_empresa,
                                                     s.codigo_act_financiera,
                                                     s.codigo_tipo_cli,
                                                     s.codigo_producto,
                                                     s.codigo_moneda,
                                                     ad.codigo_concepto,
                                                     s.cuen_numero_cuenta,
                                                     null,  -- cedula
                                                     ad.codigo_transaccion,
                                                     'Costos',
                                                     Ln_ValorCalcula,
                                                     0,
                                                     'Costos Administrativos',
                                                     Ln_CodigoSucursal,   
                                                     Ln_CodigoAgencia,
                                                     NVL(userenv('terminal'),'SERVIDOR'),
                                                     3,
                                                     Ln_CodigoSucursal,
                                                     null, --cuenta contable que mod. en transa
                                                     Ln_NumeroTrx,
                                                     Lv_CodigoError );
                     if Lv_CodigoError is not null then
                         Pv_CodigoError := Lv_CodigoError;
                        rollback;
                        insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                        commit;
                         return;
                     end if;
                   end if;
               elsif ad.periodicidad = 'A'  then
                 if trunc(Pd_FechaCalcula) = to_date('31-12-'||to_char(Pd_FechaCalcula,'yyyy'),'dd-mm-yyyy') then           
                      PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( s.codigo_empresa,
                                                     s.codigo_act_financiera,
                                                     s.codigo_tipo_cli,
                                                     s.codigo_producto,
                                                     s.codigo_moneda,
                                                     ad.codigo_concepto,
                                                     s.cuen_numero_cuenta,
                                                     null,  -- cedula
                                                     ad.codigo_transaccion,
                                                     'Costos',
                                                     Ln_ValorCalcula,
                                                     0,
                                                     'Costos Administrativos',
                                                     Ln_CodigoSucursal,   
                                                     Ln_CodigoAgencia,
                                                     NVL(userenv('terminal'),'SERVIDOR'),
                                                     3,
                                                     Ln_CodigoSucursal,
                                                     null, --cuenta contable que mod. en transa
                                                     Ln_NumeroTrx,
                                                     Lv_CodigoError );
                     if Lv_CodigoError is not null then
                        Pv_CodigoError := Lv_CodigoError;
                        rollback;
                        insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
                        commit;
                        return;
                     end if;
                 end if;
               end if;
           end if;
          end loop; 
  --   dbms_output.put_line('SIGUIENTE SOCIO');   
     end loop;  
     UPDATE CONF_PRODUCTOS_TIPO_CLIENTE set fecha_ult_capitalizacion = trunc(Pd_FechaCalcula)
     WHERE  ( codigo_producto, codigo_act_financiera, codigo_moneda, codigo_empresa, codigo_tipo_cli ) 
         in ( SELECT codigo_producto, codigo_act_financiera, codigo_moneda, codigo_empresa, codigo_tipo_cli
              FROM   CONF_PRODUCTOS_CAPITALIZADOS );
     --dbms_output.put_line('Termino el Proceso Satisfactoriamente');
     insert into PROCESOS_DIARIOS_EXITO values ('P_PROVISION_INTERES_CUENTAS','Termino el Proceso Satisfactoriamente', Pd_FechaCalcula );
     Pv_CodigoError:=NULL; 
 /*
  set serveroutput on 
  declare
    e  varchar2(200);
  begin
    PK_PROCESOS_AUTOMATICOS.p_provision_interes_cuentas ( 1, sysdate, e );
    dbms_output.put_line(e);
  end;*/
  EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError := 'Error general.. ' || sqlerrm;
      rollback;
      insert into PROCESOS_DIARIOS_ERRORES values('P_PROVISION_INTERES_CUENTAS','Provisiona interes de Cuentas de Captaciones',Pv_CodigoError,sysdate);
      commit;
      return;    
  END P_PROVISION_INTERES_CUENTAS;
  
  ---------------------
  PROCEDURE P_CALCULA_SEGURO_DES_CUMULO (Pn_CodigoEmpresa in     Number,
                                          Pd_FechaSistema  in     Date,
                                          Pv_Codigoerror   out Varchar2 )
  IS

    Ln_socioAnterior         Number := -1;
    Ln_PrimeraCuotaPen        Number := 0;
    Ln_NumeroCredito          Number;
    --
    ln_porc_seguro_desg       number:=0;
    ln_codigo_seg_desg        number:=0;
    Ln_seguro_desg            number:=0;
    Ln_valor_calculado        number:=0;
    Ln_valor_tabla_ori        number:=0;
    ln_saldo_capital          number:=0;
    ld_fec_ini_mes            date;
    ln_valor_seg_anterior     number;
    ln_edad                   number;
    ln_meses                  number;
    ln_dias                   number;    
    ln_dias_mora              number:=0;
    ln_saldo_tope_calcula      number:=0;
    ln_existe                  number:=0;
    ln_saldo_anterior          number:=0;
    ln_saldo_calcula           number:=0;
    ln_existe_reprograma       number:=0;
    lv_periodicidad            varchar2(2);
    ln_dias_periodo            number; 
    ln_divide_valor            number;
    lv_acumula                 varchar2(1):='S';
    ln_cod_soc_cumulo          number;
    Ln_saldo_calcula_cred       number;
    
  begin
  --Colocar el codigo de seguro de desgravamen  
  ln_codigo_seg_desg:=3;
  
  delete from cred_seguro_desg_cumulo;
  
  insert into cred_seguro_desg_cumulo

  --- primera condicion acumula por socio o conyuge-----
  select tab1.*,rownum as secuencia
      from (
        select codigo_socio, sum(capitalcal) saldo_capital,
                max(case when tab.codigo_estado_civil in(1,5) then 
                       (select codigo_conyuge 
                        from vimacoop.pers_personas_naturales 
                        where codigo_persona=tab.codigo_socio
                       )
                     end 
                   ) as codigo_conyuge, null codigo_socio_cumulo
                   
             from (


                SELECT p.codigo_persona codigo_socio,a.capitalcal, p.codigo_estado_civil
                FROM   CRED_TABLA_AMORTIZA_VARIABLE a, 
                CRED_CREDITOS b, 
                vimacoop.pers_personas_naturales p
                --socios S
                WHERE  a.numero_credito = b.numero_credito
                AND    a.codigo_empresa = b.codigo_empresa
                AND    B.CODIGO_SOCIO=p.codigo_persona
                AND    TRUNC(B.FECHA_CREDITO)>=  TO_DATE('01/12/2023','DD/MM/YYYY') 
               --and s.codigo_socio in (2901,15017)
             --   and    s.codigo_socio in (258508,272649)-- ( 31091,272932)
                AND    b.estado_cred    = 'L'
                AND    a.estadocal      = 'P'
                AND    a.codigo_empresa = 1 --Pn_CodigoEmpresa
                and    b.codigo_producto not in (15,33)
                            
           )tab group by codigo_socio
         )tab1;
  ---
  
   for c in 
     (select *  from cred_seguro_desg_cumulo order by secuencia  )
   loop
         select count(*) into ln_existe from cred_seguro_desg_cumulo cum
         where (cum.codigo_socio_cumulo = c.codigo_socio
               or codigo_socio_cumulo = c.codigo_conyuge
         );
         
        update cred_seguro_desg_cumulo cum 
        set codigo_socio_cumulo =  case when ln_existe > 0 then cum.codigo_conyuge else cum.codigo_socio end 
        where cum.secuencia = c.secuencia
        and codigo_socio_cumulo is null;
        ln_existe :=0;  
  end loop;
  
  --return;
  ---- fin primera condicion---       
  for c in (select codigo_socio_cumulo, sum(saldo_capital)
            from cred_seguro_desg_cumulo seg
           -- where seg.codigo_socio_cumulo = 2901
            group by codigo_socio_cumulo 
            having sum(saldo_capital) > 250000--250000
           )
  loop
          ln_saldo_tope_calcula:=250000;--25000;
          
          for cm in(select * from cred_seguro_desg_cumulo dcm 
                     where dcm.codigo_socio_cumulo = c.codigo_socio_cumulo
                   )
          loop  
            for dc in (
                 select * from ( 
                  select max(cc.fecha_credito) fecha_credito, cc.numero_credito, 
                       sum(capitalcal) saldo_capital,
                       max((select max(d.fecha_est) from cred_observ_estados d
                        where d.numero_credito = tv.numero_credito
                        and d.estado ='L'
                       ))as fecha_liquida
                  from cred_creditos cc, cred_tabla_amortiza_variable tv
                  where codigo_socio = cm.codigo_socio---cr.codigo_socio
                  and cc.numero_credito = tv.numero_credito 
                  and estado_cred='L'
                  and tv.estadocal='P'
                  group by cc.numero_credito 
                  ) order by fecha_liquida --desc 
            ) loop

                   --   Ln_NumeroCredito := dc.numero_credito;
                     ln_cod_soc_cumulo := cm.codigo_socio_cumulo;
                          
                      for c in ( SELECT a.ordencal, a.numero_credito, a.fecinical, fecfincal, a.saldocal, a.capitalcal, a.interescal,a.diasintcal,b.tasa_interes, b.fecha_credito, b.codigo_act_financiera, 
                                        b.codigo_tipo_cli, b.codigo_moneda, b.codigo_producto, b.codigo_socio, b.codigo_sucursal, b.codigo_agencia,
                                        b.mora, b.interes_fijo, a.codigo_empresa, b.judicial, b.fecha_gestion_cobro, a.fechamoracal, a.fechaintcal,a.estado,
                                        a.diasmoracal,b.codigo_grupo, b.mismodia --creado campo el 28/10/2013
                                 FROM   CRED_TABLA_AMORTIZA_VARIABLE a, CRED_CREDITOS b
                                 WHERE  a.numero_credito = b.numero_credito
                                 AND    a.codigo_empresa = b.codigo_empresa
                                 AND    b.estado_cred    = 'L'
                                 AND    a.estadocal      = 'P'
                                 and    a.numero_credito=dc.numero_credito 
                                 and    a.ordencal=(select min(ordencal) from CRED_TABLA_AMORTIZA_VARIABLE WHERE NUMERO_CREDITO=a.numero_credito and estadocal='P')
                                 ORDER BY a.numero_credito, a.ordencal
                      ) loop
                            ln_saldo_anterior :=0;
          
                            if Ln_socioAnterior <>  cm.codigo_socio_cumulo then--dc.numero_credito then
                               Ln_seguro_desg     := 0;
                               Ln_PrimeraCuotaPen := 0;
                            end if;
                            Ln_PrimeraCuotaPen := Ln_PrimeraCuotaPen + 1;

                            Ln_seguro_desg := 0;

                            --nuevo
                            begin 
                                --
                                select valor 
                                into ln_porc_seguro_desg
                                from cred_rubros_credito 
                                where numero_credito=dc.numero_credito
                                and codigo_ot_rub_ad=ln_codigo_seg_desg;               
                                --   
                            EXCEPTION WHEN NO_DATA_FOUND THEN
                                ln_porc_seguro_desg:=0;
                            WHEN OTHERS THEN
                                Pv_Codigoerror:= 'Error al tratar de obtener el Seguro de desgravamen del credito: ' ||dc.numero_credito
                                || sqlerrm;
                                return;
                          end;  
                                    --obtiene la primera cuota pendiente de pago
                                    begin
                                        select saldocal, ordencal, rubroscal, diasmoracal
                                        into ln_saldo_capital, Ln_PrimeraCuotaPen, ln_valor_seg_anterior, ln_dias_mora
                                        from cred_tabla_amortiza_variable t
                                        where numero_credito=c.numero_credito
                                        and ordencal=(select min(ordencal) from CRED_TABLA_AMORTIZA_VARIABLE WHERE NUMERO_CREDITO=t.numero_credito and estadocal='P')
                                        and estadocal='P';
                                    exception when others then
                                        Pv_Codigoerror:='Error.. No existe ninguna cuota pendiente del credito Nro: ' || c.numero_credito;
                                        return;
                                    end;
                                              
                                    if ln_dias_mora>180 then --verifica si los dias de mora > 180 dias porque no cubre el seguro.
                                       Ln_seguro_desg := 0;
                                    else                                                                                      
                                        if ln_saldo_tope_calcula>=0 then 
                                            if dc.saldo_capital>ln_saldo_tope_calcula then 
                                               Ln_seguro_desg:=round(ln_saldo_tope_calcula * (ln_porc_seguro_desg/100),2);
                                               ln_saldo_calcula:=ln_saldo_tope_calcula;
                                               Ln_saldo_calcula_cred :=ln_saldo_calcula;
                                               ln_saldo_tope_calcula:=0;
                                               
                                            else
                                               Ln_seguro_desg:=round(dc.saldo_capital * (ln_porc_seguro_desg/100),2);
                                               ln_saldo_calcula:=dc.saldo_capital;
                                               ln_saldo_tope_calcula:=ln_saldo_tope_calcula-dc.saldo_capital;
                                                Ln_saldo_calcula_cred :=dc.saldo_capital;
                                            end if;
                                        end if;
                                    end if;
                                              
                                    Ln_valor_calculado:=ln_seguro_desg;
                                            
                                    --obtiene el valor de rubros de la tabla original
                                    --mod. 5/03/2021 valida si existen creditos con periodos de pago menores al mes
                                    begin
                                       SELECT rubros
                                       into Ln_valor_tabla_ori
                                       FROM CRED_TABLA_ORI_PER_MENOR 
                                       where numero_credito=c.numero_credito
                                       and orden=Ln_PrimeraCuotaPen;
                                    exception when others then
                                       --no existe credito de este tipo
                                       Ln_valor_tabla_ori:=0;
                                    end;                                             

                                    if Ln_valor_tabla_ori=0 then --creado el if el 5/03/2021
                                      begin
                                        select rubros
                                        into Ln_valor_tabla_ori
                                        from cred_tabla_amortiza_contratada
                                        where numero_credito=c.numero_credito
                                        and orden=Ln_PrimeraCuotaPen;
                                      exception when others then
                                        Ln_valor_tabla_ori:=99999;
                                      end; 
                                    end if; --Ln_valor_tabla_ori=0 

                                               
                                     select count(*)
                                     into ln_existe_reprograma
                                     from CRED_REPROGRAMACION_CREDITOS
                                     where numero_credito=c.numero_credito
                                     and estado='R';
                                               
                                     if nvl(ln_existe_reprograma,0)>0 then       
                                         Ln_seguro_desg := Ln_valor_calculado;
                                     else
                                         --verifica si el credito tiene periodicidad diferente a mensual 30/09/2020
                                         lv_acumula:='S';
                                         begin
                                           select codigo_perioc 
                                           into lv_periodicidad
                                           from cred_creditos 
                                           where numero_credito=c.numero_credito;
                                                           
                                           if lv_periodicidad not in ('VC','ME') then 
                                               select DIAS
                                               into ln_dias_periodo 
                                               from cred_periodicidad 
                                               where codigo=lv_periodicidad;
                                                         
                                               if ln_dias_periodo>30 then --agregado la condici?n el 3/03/2021 para que haga la divisi?n ?nicamente si la periodicidad mayor a mensual     
                                                 ln_divide_valor:=ln_dias_periodo/30;
                                                 Ln_valor_tabla_ori:=round(Ln_valor_tabla_ori/ln_divide_valor,2);
                                               end if;
                                           end if;
                                                     
                                         exception when others then
                                           Pv_Codigoerror:='No se puede encontrar la periodicidad';
                                           return;
                                         end;
                                         -- fin 30/09/2020

                                             if Ln_valor_calculado>ln_valor_tabla_ori and ln_valor_tabla_ori >0 then 
                                                  Ln_seguro_desg := ln_valor_tabla_ori;
                                             else
                                                  Ln_seguro_desg := Ln_valor_calculado;
                                             end if;
                                     end if;
             
             if trunc(pd_fechasistema,'MM')=trunc(pd_fechasistema) then --primer dia del mes
                --unicamente si es el final del mes carga el valor del seguro
                if lv_acumula='S' then 
                    
                   begin
                     select saldo_anterior
                     into ln_saldo_anterior
                     from CRED_SEGURO_DESG_MENSUAL              
                     where trunc(fecha_calculo)=trunc(Pd_FechaSistema)
                     and numero_credito=c.numero_credito;
                    exception when others then 
                      ln_saldo_anterior:=0;                                                     
                    end;   
                    BEGIN
                      UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                      SET rubroscal  =  ln_saldo_anterior + nvl(Ln_seguro_desg,0)
                      WHERE  numero_credito = c.numero_credito
                      AND    ordencal       = Ln_PrimeraCuotaPen
                      AND    estadocal      = 'P'
                      AND    codigo_empresa = c.codigo_empresa;
                    EXCEPTION WHEN OTHERS THEN 
                      Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                      return;
                    END;
               else
                    --en este caso es para los creditos al vencimiento que no acumula el seguro.
                    BEGIN
                      UPDATE CRED_TABLA_AMORTIZA_VARIABLE 
                      SET rubroscal  = nvl(Ln_seguro_desg,0)
                      WHERE  numero_credito = c.numero_credito
                      AND    ordencal       = Ln_PrimeraCuotaPen
                      AND    estadocal      = 'P'
                      AND    codigo_empresa = c.codigo_empresa;
                    EXCEPTION WHEN OTHERS THEN 
                      Pv_Codigoerror:='Error al tratar de actualizar la tabla de amortizacion..' || sqlerrm;
                      return;
                    END;
               end if;     
                
               delete from CRED_SEGURO_DESG_MENSUAL   
               where NUMERO_CREDITO =c.numero_credito
               and ORDEN = Ln_PrimeraCuotaPen
               and FECHA_CALCULO =Pd_FechaSistema;
               
                                       
               INSERT INTO CRED_SEGURO_DESG_MENSUAL VALUES (
               c.codigo_empresa,
               c.numero_credito,                  
               Pd_FechaSistema,
               Ln_PrimeraCuotaPen,
               Ln_saldo_calcula_cred,
               ln_porc_seguro_desg,
               Ln_seguro_desg,
               ln_edad,
               ln_saldo_anterior,
               Ln_seguro_desg+ln_saldo_anterior,
               ln_dias_mora,
               Ln_valor_calculado,
               ln_valor_tabla_ori
               );
 
               Ln_socioAnterior := cm.codigo_socio_cumulo;--c.numero_credito;
            end if;
          end loop; -- tabla amortiza
      end loop;
  end loop;
 end loop;   

end P_CALCULA_SEGURO_DES_CUMULO; 

end PK_PROCESOS_AUTOMATICOS;
/
