CREATE OR REPLACE package body COOPCREA.PK_ESTRUCTURA_SEPS is
  PROCEDURE P_GENERA_DATOS_D01 (Pd_fechaInicial      in  date,
  
                                Pd_fechaFinal        in  date,
                                pv_error             out varchar2) 
  IS
        Lv_CodigoError         varchar2(800):=null;
        ld_hora_inicial        date:=sysdate;
        ld_fecha_anterior      date:=null;
        ld_fecha_emision       date;  --jorge
        ld_fecha_vencimiento   date;  --jorge
        ln_numero_credito      number(10); --jorge
        Lv_cuenta_banda         varchar2(20):=null; --jorge
  BEGIN
--return;
        delete from Temp_D01;
        commit;
        
        if trunc(Pd_fechaFinal)=to_date('31/03/2016','dd/mm/yyyy') then
           ld_fecha_anterior:= to_date('01/01/1900','dd/mm/yyyy');
        else
           ld_fecha_anterior:=Pd_fechaInicial-1;
        end if;
        --  
        delete from seps_tiempo_ejecucion where codigo_estructura like '%D01%';
        commit; 
        
        ld_hora_inicial:=sysdate;
--
        INSERT INTO TEMP_D01   
        select 
        s.codigo_identificacion tipoIdentificacion,
        S.mcli_numero_id identificacion, s.codigo_socio codIdentificacion,
        (SELECT TIPO_CUENTA FROM SIFV_RELA_PROD_CUENTAS_CONTAB where codigo_act_financiera=sc.codigo_act_financiera and codigo_producto=sc.codigo_producto) TIPOCUENTA,
        null  bandaMaduracion,
        --'NV' estadoOperacion,
        'VG' estadoOperacion,
        to_char(ct.codigo_producto||'-'||ct.cuen_numero_cuenta) numCuenta,
        (select codigo_prov from tes_sb07 t where t.codigo_sucursal=s.codigo_sucursal)provincia,
        (select codigo_cant from tes_sb07 t where t.codigo_sucursal=s.codigo_sucursal)canton,
        (select codigo_parr from tes_sb07 t where t.codigo_sucursal=s.codigo_sucursal)parroquia,
        0 saldoInicial, 0 valorIngresos, 0 valorEgresos, saldo_total saldo, 
        
        CASE WHEN ( SELECT COUNT(CF.CODIGO_PRODUCTO) FROM CONF_CAPITALIZACION_CAPTA CF
        WHERE CF.PERIODICIDAD <> 'M' AND CF.CODIGO_CAPTA_VISTA=2 AND CF.CODIGO_ACT_FINANCIERA=1
        AND CF.CODIGO_PRODUCTO <> 2
        AND CF.CODIGO_PRODUCTO = CT.CODIGO_PRODUCTO
        ) > 0 THEN SC.PROVISION_ACUMULADA
        ELSE 0 END  interesesPorPagar, 
          
        CASE WHEN CT.CODIGO_PRODUCTO =  3 THEN 
        nvl((SELECT MAX(C.TASA_INTERES) fROM CAPTA_CUENTAS_AHORRO_PROG P, CAPTA_CAB_AHORRO_PROGRAMADO C
        WHERE  P.CODIGO_AHORRO_LP = C.CODIGO_AHORRO_LP
        AND  P.CUEN_NUMERO_CUENTA =  CT.CUEN_NUMERO_CUENTA
        AND P.CODIGO_PRODUCTO = CT.CODIGO_PRODUCTO
        AND TRUNC(C.FECHA_HORA_SISTEMA) < = Pd_fechaFinal        
        ),0)
        ELSE
        nvl((select max(tasa)from conf_rangos_calc_interes_capta 
        where codigo_producto=sc.codigo_producto
--        and codigo_tip_int_capta_vista=3 -- se quita porque no esta saliendo la tasa del 7
        and (codigo_tip_int_capta_vista=3 or (codigo_producto=7 and codigo_tip_int_capta_vista=1))
        and trunc(fecha_vigencia_final)>=Pd_fechaFinal
        ),0)
        END tasaInteres,
           
        0 numeroIngresos,0 numeroEgresos,            

        nvl((select to_char(max(trunc(movi_fecha_transa)),'dd/mm/yyyy') from capta_transacciones_tn tn                   
        where trunc(movi_fecha_transa)<=Pd_fechaFinal
        and tn.cuen_numero_cuenta=sc.cuen_numero_cuenta
        and tn.codigo_producto=sc.codigo_producto
        and tn.codigo_transaccion in (1,2) --considera dep. o retiros
        ),
        (select to_char(max(trunc(movi_fecha_transa)),'dd/mm/yyyy') from capta_transacciones_tn tn
        where trunc(movi_fecha_transa)<=Pd_fechaFinal
        and tn.cuen_numero_cuenta=sc.cuen_numero_cuenta
        and tn.codigo_producto=sc.codigo_producto
        and tn.codigo_transaccion in (3)) --considera n/c           
        ) fechaUltTransaccion,
                    
       (select to_char(trunc(cuen_fecha_apertura),'dd/mm/yyyy') from capta_cuentas_socios ct
       where ct.codigo_producto=sc.codigo_producto and 
       ct.cuen_numero_cuenta=sc.cuen_numero_cuenta
       )fechaEmisionAper,
                    
       case when ct.codigo_producto<>3 then --ahorro programado
            null 
       else
           --(select max(fecha_vence) from capta_cab_ahorro_programado ca, CAPTA_TABLA_AMORTIZA_AHOPROG da
           --where ca.codigo_ahorro_lp=da.codigo_ahorro_lp and codigo_socio=s.codigo_socio)
           null
       end  fecha_vencimiento,
       
       0 plazo,                                      
        --cambio Lili 10-05-2019 se cambia la sucursal porque esta tomando el actual y sale mal los datos 
        --estaba s.codigo_sucursal se cambia por sc.sucursal_socio
       (SELECT codigo_super FROM SIFV_SUCURSALES WHERE CODIGO_SUCURSAL=sc.sucursal_socio) codigoOficina,
       ct.codigo_producto,SC.CODIGO_ACT_FINANCIERA, ct.cuen_numero_cuenta,s.codigo_socio
                    
       from  capta_cuentas_socios ct, socios s,capta_saldos_diarios_cuentas sc
       where fecha=Pd_fechaFinal
       and sc.codigo_socio=s.codigo_socio
       and ct.cuen_numero_cuenta = sc.cuen_numero_cuenta
       and ct.codigo_producto = sc.codigo_producto
       and ct.codigo_producto not in 
       (SELECT codigo_producto
        FROM PRODUCTOS_EXCENTOS
        where codigo_act_financiera=1)
       and saldo_total>0;
    
       commit;

       insert into seps_tiempo_ejecucion values ('INSERTA D01',ld_hora_inicial,sysdate);
       commit;
       
        --productos con capitalizacion diferente a mensual
      /*  UPDATE TEMP_D01 D SET INTERESESPORPAGAR=
        round(nvl((select sum(provision_saldo_total) from capta_provision_cuentas_x_fec cfec
        where trunc(cfec.fecha) >=to_date('01'||'/'||'01'||'/'|| to_char(Pd_fechaFinal,'yyyy'),'dd/mm/yyyy')
        and trunc(cfec.fecha) <=Pd_fechaFinal 
        and cfec.cuen_numero_cuenta=D.cuen_numero_cuenta
        and cfec.codigo_producto   =D.codigo_producto
        and cfec.codigo_producto in (SELECT CODIGO_PRODUCTO FROM CONF_CAPITALIZACION_CAPTA WHERE PERIODICIDAD<>'M' AND CODIGO_CAPTA_VISTA=2 AND CODIGO_ACT_FINANCIERA=1)
        ),0),2)
        WHERE D.CODIGO_PRODUCTO IN(SELECT CODIGO_PRODUCTO FROM CONF_CAPITALIZACION_CAPTA 
                                   WHERE PERIODICIDAD<>'M' AND CODIGO_CAPTA_VISTA=2 AND CODIGO_ACT_FINANCIERA=1
                                   AND CODIGO_PRODUCTO<>2);
                                   
  */     insert into seps_tiempo_ejecucion values ('INTERES D01',ld_hora_inicial,sysdate);

       --actualiza saldo inicial, valor ingresos, valor egresos
       if trunc(Pd_fechaFinal)=to_date('31/03/2016','dd/mm/yyyy') then
          --primera vez que se realiza la carga
          UPDATE TEMP_D01 D SET SALDOINICIAL=D.SALDO,
          VALORINGRESOS=0,
          VALOREGRESOS=0,
          NUMEROINGRESOS=0,
          NUMEROEGRESOS=0; 

       else
       
          UPDATE TEMP_D01 D SET SALDOINICIAL=
          round(nvl((select saldo_total from capta_saldos_diarios_cuentas 
          where fecha=trunc(ld_fecha_anterior) 
          and codigo_socio =d.codigo_socio
          and cuen_numero_cuenta=D.cuen_numero_cuenta 
          and  codigo_producto=D.CODIGO_PRODUCTO 
          AND CODIGO_ACT_FINANCIERA=1),0),2);

          -- PARA EFECTOS DE INDICES SE CAMBIO ORDEN EN WHERE FECHAS PRIMERO
          UPDATE TEMP_D01 D SET VALORINGRESOS=
          NVL((SELECT SUM(MOVI_TOTAL_TRANSA) 
          FROM CAPTA_TRANSACCIONES_TN
          WHERE TRUNC(MOVI_FECHA_TRANSA)>=trunc(Pd_fechaInicial)
          AND TRUNC(MOVI_FECHA_TRANSA)<=trunc(Pd_fechaFinal) --TRUNC(FECHA_CORTE)
          AND  CUEN_NUMERO_CUENTA=D.CUEN_NUMERO_CUENTA
          AND CODIGO_PRODUCTO=D.CODIGO_PRODUCTO
          AND CODIGO_TIPO_CLI=1
          AND CODIGO_ACT_FINANCIERA=1
          AND CODIGO_MONEDA=1
          AND CODIGO_EMPRESA=1
          AND DEB_CRE='C'),0);

          UPDATE TEMP_D01 D SET VALOREGRESOS=
          NVL((SELECT SUM(MOVI_TOTAL_TRANSA) 
          FROM CAPTA_TRANSACCIONES_TN
          WHERE TRUNC(MOVI_FECHA_TRANSA)>=trunc(Pd_fechaInicial)
          AND TRUNC(MOVI_FECHA_TRANSA)<=trunc(Pd_fechaFinal) --TRUNC(FECHA_CORTE)
          AND CUEN_NUMERO_CUENTA=D.CUEN_NUMERO_CUENTA
          AND CODIGO_PRODUCTO=D.CODIGO_PRODUCTO
          AND CODIGO_TIPO_CLI=1
          AND CODIGO_ACT_FINANCIERA=1
          AND CODIGO_MONEDA=1
        --  AND MOVI_OBSERVAC NOT LIKE 'GURIT%' --CAMBIO LILI QUITAR
          AND CODIGO_EMPRESA=1
          AND DEB_CRE='D'),0);

          UPDATE TEMP_D01 D SET NUMEROINGRESOS=
          NVL((SELECT COUNT(MOVI_TOTAL_TRANSA) 
          FROM CAPTA_TRANSACCIONES_TN
          WHERE TRUNC(MOVI_FECHA_TRANSA)>=trunc(Pd_fechaInicial)
          AND TRUNC(MOVI_FECHA_TRANSA)<=trunc(Pd_fechaFinal) --TRUNC(FECHA_CORTE)
          AND CUEN_NUMERO_CUENTA=D.CUEN_NUMERO_CUENTA
          AND CODIGO_PRODUCTO=D.CODIGO_PRODUCTO
          AND CODIGO_TIPO_CLI=1
          AND CODIGO_ACT_FINANCIERA=1
          AND CODIGO_MONEDA=1      
          AND CODIGO_EMPRESA=1
          AND DEB_CRE='C'),0);

          UPDATE TEMP_D01 D SET NUMEROEGRESOS=
          NVL((SELECT COUNT(MOVI_TOTAL_TRANSA) 
          FROM CAPTA_TRANSACCIONES_TN
          WHERE TRUNC(MOVI_FECHA_TRANSA)>=trunc(Pd_fechaInicial)
          AND TRUNC(MOVI_FECHA_TRANSA)<=trunc(Pd_fechaFinal) --TRUNC(FECHA_CORTE)
          AND CUEN_NUMERO_CUENTA=D.CUEN_NUMERO_CUENTA
          AND CODIGO_PRODUCTO=D.CODIGO_PRODUCTO
          AND CODIGO_TIPO_CLI=1
          AND CODIGO_ACT_FINANCIERA=1
        --  AND MOVI_OBSERVAC NOT LIKE 'GURIT%' --CAMBIO LILI QUITAR
          AND CODIGO_MONEDA=1
          AND CODIGO_EMPRESA=1
          AND DEB_CRE='D'),0);

       end if;
       commit; 
        ----CAMBIO LILI SOLO PARA EL MES DE JUNIO POR LA CACIQUE
      /*update temp_d01 d01 set d01.saldoinicial=d01.saldo+d01.valoregresos-d01.valoringresos
       where d01.saldoinicial+d01.valoringresos-d01.valoregresos!=d01.saldo;
      */
       
       insert into seps_tiempo_ejecucion values ('SALDOS D01',ld_hora_inicial,sysdate);
       commit; 
/*
       (select to_char(trunc(cuen_fecha_apertura),'dd/mm/yyyy') from capta_cuentas_socios ct
       where ct.codigo_producto=sc.codigo_producto and 
       ct.cuen_numero_cuenta=sc.cuen_numero_cuenta
       )fechaEmisionAper,
 */
 --cuentas vista
        for ct in 
          ( SELECT * from capta_cuentas_socios 
           WHERE CUEN_FECHA_APERTURA BETWEEN Pd_fechaInicial AND Pd_fechaFinal )
        loop

          update temp_d01 t
             set t.estadooperacion = 'NV'
           where t.codigo_producto = ct.codigo_producto
             and t.codigo_socio = ct.codigo_socio
             and t.cuen_numero_cuenta = ct.cuen_numero_cuenta;
       
       end loop;
    
       ---para los de la cacique LILI el proximo mes quitar en julio
        /* for cttt in 
          ( 
              select d01.codigo_producto, d01.cuen_numero_cuenta,d01.codigo_socio
               from migra_cuentas_crea bb, temp_d01 d01
              where bb.codigo_producto_nuevo=d01.codigo_producto
              and bb.cuen_numero_cuenta_nue=d01.cuen_numero_cuenta
              and bb.codigo_socio_nuevo=d01.codigo_socio 
            )
        loop

          update temp_d01 tt
             set tt.estadooperacion = 'NV'
           where tt.codigo_producto = cttt.codigo_producto
             and tt.codigo_socio = cttt.codigo_socio
             and tt.cuen_numero_cuenta = cttt.cuen_numero_cuenta;
       
       end loop;*/
       ----------
       ---para reportar de la Daniel Alvarez LILI para el proximo mes de enero quitar 
       for cttt in 
          (
              select cp.codigo_producto,cp.cuen_numero_cuenta,cp.codigo_socio
              from capta_cuentas_socios cp, temp_d01_v_3 d01
              where cp.observaciones like 'D.A%CODPROD%'
              and cp.codigo_socio=d01.codigo_socio
              and cp.codigo_producto=d01.codigo_producto
              and cp.cuen_numero_cuenta=d01.cuen_numero_cuenta
         )
        loop

          update temp_d01_v_3 tt
             set tt.estadooperacion = 'NV'
           where tt.codigo_producto = cttt.codigo_producto
             and tt.codigo_socio = cttt.codigo_socio
             and tt.cuen_numero_cuenta = cttt.cuen_numero_cuenta;
       
       end loop;
       commit;
       --actualiza fecha de vencimiento de los restringidos y garantias

       for ct in (select * from TEMP_D01 WHERE TIPOCUENTA IN ('R','G')) loop
          
          select max(numero_credito) into ln_numero_credito
          from cred_creditos c where c.codigo_socio = ct.codigo_socio
            and c.estado_cred in('L','C')
            and c.fecha_credito <= Pd_fechaFinal ;
          
          select max(v.fecfincal) , min(v.fecinical)
            into ld_fecha_vencimiento, ld_fecha_emision
           from cred_tabla_amortiza_variable v
          where numero_credito = ln_numero_credito;
                  
          if ld_fecha_vencimiento <= Pd_fechaFinal then
               ld_fecha_vencimiento := Pd_fechaFinal +1;
               ld_fecha_emision := ld_fecha_emision;
          end if;

          if ld_fecha_vencimiento is null then
               ld_fecha_vencimiento := Pd_fechaFinal +1;
               ld_fecha_emision := ld_fecha_vencimiento -720;
          end if;
          
          
          --ld_fecha_vencimiento :=  to_date('31/12/2016','dd/mm/yyyy');
          --ld_fecha_ultima_trx := ld_fecha_emision;          
          --ln_plazo := ld_fecha_vencimiento - ld_fecha_emision;
          
          update temp_d01 t
             set t.fechavencimiento = ld_fecha_vencimiento,
                 --t.fechaemision = to_char(ld_fecha_emision,'dd/mm/yyyy'),
                 --t.fechaulttransaccion =  to_char(ld_fecha_ultima_trx,'dd/mm/yyyy'),
                 t.plazo = ld_fecha_vencimiento - to_date(t.fechaemision,'dd/mm/yyyy')
           where t.codigo_producto = ct.codigo_producto
             and t.codigo_socio = ct.codigo_socio
             and t.cuen_numero_cuenta = ct.cuen_numero_cuenta;
       
       end loop;
      
/*       UPDATE TEMP_D01 D
       SET FECHAVENCIMIENTO=
       NVL((SELECT MAX(FECFINCAL)
       FROM HISTO_TABLA_AMORTIZA_VARIABLE T, CRED_CREDITOS CC
       WHERE TRUNC(FECHA_GENERA)=trunc(Pd_fechaFinal)
       AND CC.NUMERO_CREDITO=T.NUMERO_CREDITO
       AND CC.CODIGO_SOCIO=D.CODIGO_SOCIO),Pd_fechaFinal)
       WHERE TIPOCUENTA IN ('R','G'); */        
       commit;

       insert into seps_tiempo_ejecucion values ('FECHA_VENC D01',ld_hora_inicial,sysdate);
       COMMIT;
       
       -- actualiza el plazo e los restringidos y garantias.
/*       UPDATE TEMP_D01 D
       SET D.PLAZO = TRUNC(FECHAVENCIMIENTO)-trunc(Pd_fechaInicial)
       WHERE TIPOCUENTA IN ('R','G');        
 */

       --- PLAZOS FIJOS 
        INSERT INTO TEMP_D01  
        SELECT 
        a.codigo_identificacion tipoIdentificacion
        ,a.mcli_numero_id identificacion, 
         a.codigo_socio  codIdentificacion,
        'P' tipoCuenta,
         
     case when Pd_fechaFinal  <=to_Date('31/10/2019','dd/mm/yyyy') then
      case when (NVL((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
                WHERE A.CODIGO_PLAZO = B.CODIGO_PLAZO
                AND A.TIPO='ANTERIOR'),TRUNC(FECHA_VENCIMIENTO)
               )-Pd_fechaFinal<31
           ) 
      THEN '210305'
      when (NVL((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
            WHERE A.CODIGO_PLAZO = B.CODIGO_PLAZO
            AND A.TIPO='ANTERIOR'),TRUNC(FECHA_VENCIMIENTO))-Pd_fechaFinal
            ) BETWEEN 31 AND   90 
      THEN '210310'
      when (NVL((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
                 WHERE A.CODIGO_PLAZO = B.CODIGO_PLAZO
                AND A.TIPO='ANTERIOR'),TRUNC(FECHA_VENCIMIENTO))-Pd_fechaFinal
           ) BETWEEN 91 AND  180 
      THEN '210315'
      when (NVL((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
                 WHERE A.CODIGO_PLAZO = B.CODIGO_PLAZO
                 AND A.TIPO='ANTERIOR'),TRUNC(FECHA_VENCIMIENTO))-Pd_fechaFinal
           )  BETWEEN 181 AND 360 
      THEN '210320'
      when (NVL((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
                 WHERE A.CODIGO_PLAZO = B.CODIGO_PLAZO
                 AND A.TIPO='ANTERIOR'),TRUNC(FECHA_VENCIMIENTO))-Pd_fechaFinal) > 360 
      THEN '210325' 
    end 
    else 
      case when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal<31)    THEN '210305'
         when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) BETWEEN 31 AND   90 THEN '210310'
         when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) BETWEEN 91 AND  180 THEN '210315'
         when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal)  BETWEEN 181 AND 360 THEN '210320'
         when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) > 360 THEN '210325'
     end --- bandaMaduracion,
    end  bandaMaduracion,      
      
    
         
         case when b.renovacion='S'then 'RV'
         when b.renovacion='N'then 'VG' 
         end estadoOperacion,
        --'NV' estadoOperacion,
         to_char(codigo_plazo) numCuenta,
         (select codigo_prov from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)provincia,
         (select codigo_cant from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)canton,
         (select codigo_parr from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)parroquia,
         b.capital saldoInicial, --0
        0 valorIngresos,  
        0 valorEgresos, 
        b.capital saldo,--P Depositos a plazoDebe ser igual a2103 - 210330 250115
        
        nvl(round((select sum(provision_diario) from CAPTA_PROVISION_DET_CERTDEP where codigo_plazo=b.codigo_plazo and 
          TRUNC(FECHA_PROVISION)<=Pd_fechaFinal
          and TRUNC(fecha_provision) >  
          nvl((select TRUNC(max(fecha_pago)) from caja_registra_pago_interes where codigo_plazo=b.codigo_plazo
           and trunc(fecha_pago)<=Pd_fechaFinal and codigo_empresa=b.codigo_empresa),to_date('01/01/1900','dd/mm/yyyy'))
        ),2),0) interesesPorPagar,
       
  /*      case
            when b.forma_pago_interes = 'ME' then
                (
                 select round((b.capital*(b.tasa_interes/100/360)*(mod(count(det.codigo_plazo),30))),2)
                   from capta_provision_det_certdep det
                  where det.fecha_provision <= Pd_fechaFinal
                    and det.codigo_plazo = b.codigo_plazo
                )
            when b.forma_pago_interes = 'VC' then
                (
                 select round((b.capital*(b.tasa_interes/100/360)*(count(det.codigo_plazo))),2)
                  from capta_provision_det_certdep det
                 where det.fecha_provision <= Pd_fechaFinal
                   and det.codigo_plazo = b.codigo_plazo
                )
        end as  interes_x_pagar,        
  */      nvl(b.tasa_interes,0) tasaInteres,
        0 numeroIngresos,
        0 numeroEgresos,  
        TO_CHAR(b.fecha_captacion,'dd/mm/yyyy') fechaTransaccion, 
        TO_CHAR(b.fecha_captacion,'dd/mm/yyyy') fechaEmision,  
        b.fecha_vencimiento fechaVencimiento,
        trunc(b.fecha_vencimiento) -trunc(b.fecha_captacion) plazo,
        (SELECT codigo_super FROM SIFV_SUCURSALES WHERE CODIGO_SUCURSAL=A.CODIGO_SUCURSAL) codigoOficina,
        b.codigo_producto,b.CODIGO_ACT_FINANCIERA,0,a.codigo_socio
        from socios a, capta_certificados_deposito b
        where a.codigo_socio=b.codigo_socio
        and (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) >0
        and trunc(fecha_captacion)<=Pd_fechaFinal    
        and estado not in('A','D')
        and a.codigo_empresa=b.codigo_empresa;
        
        COMMIT;
        
     /*   --Jorge corrige bandas, fechas de vencimiento y plazo de precancelaciones
       for ct in (select * from TEMP_D01 WHERE TIPOCUENTA IN ('P')) loop

          begin     
          select max(p.fecha_vencimiento_anterior) into ld_fecha_vencimiento
            from capta_certdep_precancela p
          where p.codigo_plazo = ct.numcuenta
            and p.fecha_vencimiento_ultima = ct.fechavencimiento;
          exception when NO_DATA_FOUND then
            ld_fecha_vencimiento := null;
          when others then 
              pv_error:='Error en corregir bandas plazo fijo';
          end;
          
          if ld_fecha_vencimiento is not null 
             and ct.fechavencimiento > Pd_fechaFinal
          then

             case when (ld_fecha_vencimiento-Pd_fechaFinal<31)    THEN Lv_cuenta_banda := '210305';
                when (ld_fecha_vencimiento-Pd_fechaFinal) BETWEEN 31 AND   90 THEN Lv_cuenta_banda :=  '210310';
                when (ld_fecha_vencimiento-Pd_fechaFinal) BETWEEN 91 AND  180 THEN Lv_cuenta_banda := '210315';
                when (ld_fecha_vencimiento-Pd_fechaFinal)  BETWEEN 181 AND 360 THEN Lv_cuenta_banda := '210320';
                when (ld_fecha_vencimiento-Pd_fechaFinal) > 360 THEN Lv_cuenta_banda := '210325';
             end case;
                    
             update temp_d01 t
                set t.bandamaduracion = Lv_cuenta_banda,
                    t.fechavencimiento = ld_fecha_vencimiento,
                    t.plazo = ld_fecha_vencimiento - to_date(t.fechaemision,'dd/mm/yyyy')
              where t.codigo_producto = ct.codigo_producto
                and t.codigo_socio = ct.codigo_socio
                and t.numcuenta = ct.numcuenta;
          end if;
          
          if  to_date(ct.fechaemision,'dd/mm/yyyy') >= Pd_fechaInicial
             and to_date(ct.fechaemision,'dd/mm/yyyy') <= Pd_fechaFinal
             and ct.estadooperacion = 'VG'
          then
             update temp_d01 t
                set t.estadooperacion = 'NV',
                    t.saldoinicial = 0,
                    t.numeroingresos = 1,
                    t.valoringresos = t.saldo
              where t.codigo_producto = ct.codigo_producto
                and t.codigo_socio = ct.codigo_socio
                and t.numcuenta = ct.numcuenta
                and t.estadooperacion = 'VG';                                    
          end if;
          
       end loop;        
       commit;     */
       ----para la cacique LILI quitar en julio 
       /*  for cttt in 
          ( 
              
              select D01.CODIGO_SOCIO,D01.NUMCUENTA
               from capta_certificados_deposito bb, temp_d01 d01
              where  to_CHAR(bb.codigo_plazo)=d01.numcuenta
              and bb.codigo_socio=d01.codigo_socio 
              AND BB.CODIGO_PLAZO>= 28501 AND BB.CODIGO_PLAZO<=28679
            )
        loop

          update temp_d01 tt
             set tt.estadooperacion = 'NV'
           where tt.codigo_socio = cttt.codigo_socio
             and tt.Numcuenta = cttt.NUMCUENTA;
       
       end loop;    
        commit;*/
       ---------------------------------------------------
       --------ahorro smart---------------
       INSERT INTO TEMP_D01   
        SELECT 
        a.codigo_identificacion tipoIdentificacion
        ,a.mcli_numero_id identificacion, 
         a.codigo_socio  codIdentificacion,
        'V' tipoCuenta,
         null bandaMaduracion,
         case when fecha_captacion BETWEEN Pd_fechaInicial AND Pd_fechaFinal then 'NV'
       --   when b.renovacion='S'then 'RV'
      --   when b.renovacion='N'then 'VG' 
         end estadoOperacion,
         to_char(b.codigo_socio||B.CODIGO_AHORRO_MOVIL) numCuenta,
         (select codigo_prov from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)provincia,
         (select codigo_cant from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)canton,
         (select codigo_parr from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)parroquia,
         0 saldoInicial, --0
        b.capital valorIngresos,  
        0 valorEgresos, 
        b.capital saldo,        
        nvl((
          SELECT  SUM(round(VALOR_PROVISION,2)) FROM CAPTA_PROVI_INT_AHORRO_MOVIL hh
          WHERE TRUNC(FECHA_PROVISION)<=Pd_fechaFinal
          and hh.codigo_ahorro_movil=b.codigo_ahorro_movil),0) interesesPorPagar,  
        nvl(b.tasa_interes,0) tasaInteres,
        1 numeroIngresos,
        0 numeroEgresos,  
        TO_CHAR(b.fecha_captacion,'dd/mm/yyyy') fechaTransaccion, 
        TO_CHAR(b.fecha_captacion,'dd/mm/yyyy') fechaEmision,  
        null fechaVencimiento,
        0 plazo,
        (SELECT codigo_super FROM SIFV_SUCURSALES WHERE CODIGO_SUCURSAL=A.CODIGO_SUCURSAL) codigoOficina,
        10 as codigo_producto,
        --'3-3' as codigo_producto,--ANTES ESTABA 10 CAMBIA 20/07/2020 A 3-3 para distinguir que es ahorro smart
        1 as CODIGO_ACT_FINANCIERA,
        to_number(b.codigo_socio||B.CODIGO_AHORRO_MOVIL) as cuen_numero_cuenta ,a.codigo_socio
        from socios a, capta_ahorro_movil b
        where a.codigo_socio=b.codigo_socio
        and (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) >0
        and trunc(fecha_captacion)<=Pd_fechaFinal   
        and a.codigo_empresa=b.codigo_empresa
        and (b.fecha_precancela is null or trunc(b.fecha_precancela)>Pd_fechaFinal);
        commit;
        ------cuentas ahorro smart
       for ctt in 
          ( SELECT * from capta_ahorro_movil 
           WHERE trunc(fecha_captacion) BETWEEN Pd_fechaInicial AND Pd_fechaFinal 
            and (fecha_precancela is null or trunc(fecha_precancela)>Pd_fechaFinal))
        loop

          update temp_d01 t
             set t.estadooperacion = 'NV'
           where t.codigo_socio = ctt.codigo_socio
             and t.numcuenta = ctt.codigo_socio||ctt.codigo_ahorro_movil;
       
       end loop; 
       commit;
        
  EXCEPTION WHEN OTHERS THEN
     Lv_CodigoError:=(sqlerrm)||'NO SE PUEDE INSERTAR D01' ;
     pv_error:=Lv_CodigoError;
     rollback;
  END P_GENERA_DATOS_D01;
  -------
  PROCEDURE P_D01 (Pd_fechaInicial        in  date,
                   Pd_fechaFinal          in  date,
                   pv_error               out varchar2) 
  IS
        ln_existe              number:=0;
        Lv_CodigoError         varchar2(800):=null;
        lv_cuenta_contable     varchar2(30):=null;
        lv_cuenta_conta_int    varchar2(30):=null;
        ln_total_financiero    number:=0;
        ln_total_interes       number:=0;
        ln_saldo_contable      number:=0;
        ln_diferencia          number:=0;
        --variable para ejecucion dinamica.
        lv_orden               varchar2(2000):=null;
        c_sqlstm               integer;
        Ok                     integer;  
        --      
  BEGIN
  
  --return;
      EXECUTE IMMEDIATE 'alter session set nls_date_format="dd/mm/yyyy hh24:mi:ss"';    
     
      p_genera_datos_D01(Pd_fechaInicial,Pd_fechaFinal,pv_error);
        --ejecuta actualizaciones especiales
        for i in (
            select * 
            from SEPS_CAMBIOS_ESPECIALES 
            where fecha_corte=Pd_fechaFinal
            and estructura='D01'
            order by orden
            )
        loop
            lv_orden := i.instruccion;
            BEGIN
              c_sqlstm := dbms_sql.open_cursor;
              dbms_sql.parse ( c_sqlstm, lv_ORDEN, 1 );
              Ok := dbms_sql.execute ( c_sqlstm );
              commit;
            exception when others then
              Ok:=0;
            END;
        end loop; 

              
        --BORRA LA ESTRUCTURA_ANTERIOR
        DELETE FROM seps_historico_d01
        WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_fechaFinal
        AND ENVIADO_SEPS='N';

        insert into seps_historico_d01
        SELECT Pd_fechaInicial, Pd_fechaFinal, D.*,'N', SYSDATE,to_number(to_char(Pd_fechaFinal,'mm')), to_number(to_char(Pd_fechaFinal,'yyyy'))
        FROM TEMP_D01 D;
        COMMIT;

 
        --VALIDACIONES
        

        --Validacion contable.
        for p in (
            select distinct codigo_producto  
            from temp_d01
            where codigo_act_financiera=1
            and codigo_producto!=10---se puso este producto para ahorro smart porque no es vista
            order by codigo_producto
        ) loop
            begin            
                select cuenta_contable, cuenta_conta_int  
                into lv_cuenta_contable, lv_cuenta_conta_int
                from sifv_rela_prod_cuentas_contab
                where codigo_producto=p.codigo_producto;
            exception when others then
                pv_error:='No existe configurado cuenta en contable en la tabla <sifv_rela_prod_cuentas_contab> producto: '||p.codigo_producto;
                return;      
            end;    

            --toma el valor total financiero
            select sum(saldo), sum(interesesporpagar) 
            into ln_total_financiero, ln_total_interes
            from temp_d01
            where codigo_producto in (
                                    select codigo_producto
                                    from sifv_rela_prod_cuentas_contab
                                    where cuenta_contable=lv_cuenta_contable
                                    and codigo_act_financiera=1);
                         
            --toma el valor contable del total de la captacion
            P_VALIDA_CONTA(lv_cuenta_contable,to_number(to_char(Pd_fechaFinal,'YYYY')),Pd_fechaFinal,ln_saldo_contable,Lv_CodigoError);
            if round(abs(ln_saldo_contable),2)<>round(abs(ln_total_financiero),2) then
               ln_diferencia:=round(abs(ln_saldo_contable),2)-round(abs(ln_total_financiero),2);
               --QUITAR pv_error:='Diferencia con saldo contable en total Capatacion producto: '|| p.codigo_producto || ' Total Reporte: ' ||  ln_total_financiero || ' VALOR CONTABLE: ' || ln_saldo_contable || ' Diferencia: '||ln_diferencia;
               --QUITAR return;
            end if;            

            --toma el valor contable del total de intereses por pagar
            P_VALIDA_CONTA(lv_cuenta_conta_int,to_number(to_char(Pd_fechaFinal,'YYYY')),Pd_fechaFinal,ln_saldo_contable,Lv_CodigoError);
            if round(abs(ln_saldo_contable),2)<>round(abs(ln_total_interes),2) then
               ln_diferencia:=round(abs(ln_saldo_contable),2)-round(abs(ln_total_interes),2);
               --QUITAR pv_error:='Diferencia saldo contable en total Interes por pagar producto: '|| p.codigo_producto || ' Total Reporte: ' ||  ln_total_interes || ' VALOR CONTABLE: ' || ln_saldo_contable || ' Diferencia: '||ln_diferencia;
               --QUITAR return;
            end if;                           
               
        end loop;
                  
        --validacion contable plazos fijos
        for p in (
            select bandamaduracion
            from temp_d01
            where codigo_act_financiera=3 
            group by bandamaduracion          
        ) loop
            begin            
                select cuenta_contable, cuenta_conta_int 
                into lv_cuenta_contable, lv_cuenta_conta_int 
                from sifv_rela_prod_cuentas_contab
                where codigo_act_financiera=3 
                and cuenta_contable like p.bandamaduracion || '%';              
            exception when others then
                pv_error:='No existe configurado cuenta en contable en la tabla <sifv_rela_prod_cuentas_contab> Plazos Fijos banda: '||p.bandamaduracion;
                return;      
                null;
            end;    

            --toma el valor total financiero
            select sum(saldo), sum(interesesporpagar) 
            into ln_total_financiero, ln_total_interes
            from temp_d01
            where codigo_act_financiera=3
            and bandamaduracion=p.bandamaduracion;
              
            --toma el valor contable del total de la captacion

            P_VALIDA_CONTA(lv_cuenta_contable,to_number(to_char(Pd_fechaFinal,'YYYY')),Pd_fechaFinal,ln_saldo_contable,Lv_CodigoError);
            if round(abs(ln_saldo_contable),2)<>round(abs(ln_total_financiero),2) then
               ln_diferencia:=round(abs(ln_saldo_contable),2)-round(abs(ln_total_financiero),2);
               --pv_error:='Diferencia con saldo contable Plazos Fijos Banda: '|| p.bandamaduracion || ' Total Reporte: ' ||  ln_total_financiero || ' VALOR CONTABLE: ' || ln_saldo_contable || ' Diferencia: '||ln_diferencia;
               --return;
            end if;            

        end loop;

        --valida el interes de los plazos fijos
        select sum(interesesporpagar) 
        into ln_total_interes
        from temp_d01
        where codigo_act_financiera=3;

        --toma el valor contable del total de intereses por pagar
        P_VALIDA_CONTA(lv_cuenta_conta_int,to_number(to_char(Pd_fechaFinal,'YYYY')),Pd_fechaFinal,ln_saldo_contable,Lv_CodigoError);
        if round(abs(ln_saldo_contable),2)<>round(abs(ln_total_interes),2) then
           ln_diferencia:=round(abs(ln_saldo_contable),2)-round(abs(ln_total_interes),2);
           --pv_error:='Diferencia saldo contable en total Interes Plazos: '||  ' Total Reporte: ' ||  ln_total_interes || ' VALOR CONTABLE: ' || ln_saldo_contable || ' Diferencia: '||ln_diferencia;
           --return;
        end if;                           
                                  
        --valida que el saldo final sea igual al saldo incial + ingresos - egresos
        SELECT count(*)
        into ln_existe
        FROM TEMP_D01 
        WHERE ROUND((SALDOINICIAL+VALORINGRESOS-VALOREGRESOS),2)<>ROUND(SALDO,2);

        if ln_existe>0 then
           pv_error:='No cuadran los valores del saldo final segun los saldos iniciales + ingresos - egresos.  total reg: '||ln_existe;
           return;
        end if;        
        --valida el los saldo total  entre inicial, ingresos y  egresos
        SELECT count(*)
        into ln_existe 
        FROM TEMP_D01 
        WHERE SALDOINICIAL+VALORINGRESOS-VALOREGRESOS<>SALDO;

        if ln_existe>0 then
           pv_error:='No Cuadra el Saldo final entre saldo inicial, ingresos y egresos en: ' || ln_existe || ' Cuentas..';
           return;
        end if;  
                 

        --valida el tipo de cuenta
        SELECT count(*)
        into ln_existe 
        FROM TEMP_D01 
        WHERE NVL(TIPOCUENTA,'S') not in ('V','R','P');

        if ln_existe>0 then
           pv_error:='Tipo de cuenta no valido. Debe ser V o R.  total reg: '||ln_existe;
           return;
        end if;  

        --valida la fecha de emision que exista.
        --CONSULTA PAR ACTUALIZAR LAS FECHA DE APERTURA DE LA CUENTA PARA LA D01 FECHAEMISION
        /*
        update capta_cuentas_socios z set cuen_fecha_apertura=nvl((
        select trunc(mcli_fecha_hora_sis) from socios where codigo_socio=z.codigo_socio),to_date('01/01/2000','dd/mm/yyyy'))
         where cuen_fecha_apertura is null         
         */
        SELECT count(*)
        into ln_existe 
        FROM TEMP_D01 
        WHERE fechaemision is null;

        if ln_existe>0 then
           pv_error:='No existen fechas de emision..  total reg: '||ln_existe;
           return;
        end if;  
                 
       
        --Actualiza las fechas.
        UPDATE  
        TEMP_D01
        SET FECHAVENCIMIENTO=TO_DATE('31/12/2018','DD/MM/YYYY') 
        WHERE TIPOCUENTA in ('R','G')
        AND TRUNC(FECHAVENCIMIENTO)<=Pd_fechaFinal;        

        
        --valida la fecha de vencimiento de los depositos restringidos y en garantia 
        SELECT count(*)
        into ln_existe 
        FROM TEMP_D01 
        WHERE TIPOCUENTA in ('R','G')
        AND TRUNC(FECHAVENCIMIENTO)<=Pd_fechaFinal;

        if ln_existe>0 then
           pv_error:='La fecha de vencimniento no puede ser menor o igual a la fecha de corte..  total reg: '||ln_existe;
           return;
        end if;
   
     
        commit;
  EXCEPTION WHEN OTHERS THEN
     Lv_CodigoError:=(sqlerrm)||'NO SE PUEDE INSERTAR D01' ;
     pv_error:=Lv_CodigoError;
     rollback;
  END P_D01;
  ------------
  
  PROCEDURE P_D01_V_3 (Pd_fechaInicial        in  date,
                       Pd_fechaFinal          in  date,
                       pv_error               out varchar2
                       ) 
  IS 
  ld_fecha_anterior      date:=null; 
  Lv_CodigoError         varchar2(800):=null;
   
   --variable para ejecucion dinamica.
  lv_orden               varchar2(2000):=null;
  c_sqlstm               integer;
  Ok                     integer;  
  

  lv_cuenta_contable     varchar2(30):=null;
  lv_cuenta_conta_int    varchar2(30):=null;
  ln_total_financiero    number:=0;
  ln_total_interes       number:=0;
  ln_saldo_contable      number:=0;
  ln_diferencia          number:=0;
        
  BEGIN
  --RETURN;
/*  
   if trunc(Pd_fechaFinal)=to_date('31/10/2019','dd/mm/yyyy') then
      NULL;
      --Pd_fechaInicial:= to_date('01/10/2019','dd/mm/yyyy');
   end if;*/
 
  P_CIERRA_ESTRUCTURAS_D01_V_3(Pd_fechaInicial-1,Pv_Error);
 
  delete from TEMP_D01_V_3;
  --commit; 
 
  delete from tmp_d01_fechas_transac;

  insert into tmp_d01_fechas_transac
  select codigo_empresa, movi_fecha_transa, cuen_numero_cuenta, codigo_producto, deb_cre, movi_total_transa 
  from capta_transacciones_tn
  where TRUNC(MOVI_FECHA_TRANSA) between Pd_fechaInicial and Pd_fechaFinal
  and codigo_empresa=1;
 
  INSERT INTO TEMP_D01_V_3
  select 
      tipoidentificacion,identificacion,paisnacimiento,codidentificacion, tipocuenta, 
      bandamaduracion, estadooperacion,numcuenta,provincia,canton,
      --cambio Lili 09-12-2019 cambio de solano a deleg 
      case when (select cp.cuen_fecha_apertura from capta_cuentas_socios cp
                  where cp.cuen_numero_cuenta=tab.cuen_numero_cuenta
                  and cp.codigo_socio=tab.codigo_socio
                  and cp.codigo_producto=tab.codigo_producto)<=to_date('31-10-2019','dd-mm-yyyy') 
        and codigooficina=18146  
        then '51' else parroquia end as 
          parroquia, 
      case when estadooperacion = 'VG' then 
       case when valoringresos -valoregresos < 0 then
        abs(saldo + abs(valoringresos -valoregresos))
       else
         abs(saldo - abs(valoringresos -valoregresos))
       end 
      else 0   
      end   saldoinicial,
      valoringresos, valoregresos, saldo,
      interesesporpagar,tasainteres,  
      numeroingresos, numeroegresos,  
      fechaulttransaccion,fechaEmisionAper fechaemision,  
      fechavencimiento, plazo,codigooficina,
      tipodeposito, estadocuenta,  
      fechacierrecuenta, 
      case when fechacierrecuenta is not null then
      case when NVL(causalcierre,'RV') in('RV','PF') then 1
           when causalcierre in('PE')      then 2
           else 3
      end end causalcierre,
      tarjetadebito,
      codigo_producto,  
      codigo_act_financiera,
      cuen_numero_cuenta,
      codigo_socio , codigo_sucursal
      
from (
select s.codigo_identificacion tipoIdentificacion,S.mcli_numero_id identificacion, 
    case when s.sing_tipopersona = 1 then
    case when  
      (select substr(nat.sing_lugnaci,1,2)from  socios_solisoc_pers_natural nat
        where nat.codigo_socio =s.codigo_socio) = '01' 
    then 'ECU' 
    else 
      (select (select nacionalidad from sifv_pais sf
       where sf.codigo_pais= nat.sing_lugnaci)
       from  socios_solisoc_pers_natural nat
       where nat.codigo_socio =s.codigo_socio
      )
    end
    end paisNacimiento,
 
     s.codigo_socio codIdentificacion,
    (SELECT TIPO_CUENTA FROM SIFV_RELA_PROD_CUENTAS_CONTAB where codigo_act_financiera=sc.codigo_act_financiera and codigo_producto=sc.codigo_producto) TIPOCUENTA,
    null  bandaMaduracion,
    case when trunc(cuen_fecha_apertura) between Pd_fechaInicial and Pd_fechaFinal then
    'NV' else 'VG' end estadoOperacion,
    to_char(ct.codigo_producto||'-'||ct.cuen_numero_cuenta) numCuenta,
    (select codigo_prov from tes_sb07 t where t.codigo_sucursal=s.codigo_sucursal)provincia,
    (select codigo_cant from tes_sb07 t where t.codigo_sucursal=s.codigo_sucursal)canton,
    (select codigo_parr from tes_sb07 t where t.codigo_sucursal=s.codigo_sucursal)parroquia,
    0 saldoInicial, 

    NVL((SELECT SUM(MOVI_TOTAL_TRANSA) 
    FROM tmp_d01_fechas_transac
    WHERE CUEN_NUMERO_CUENTA = SC.CUEN_NUMERO_CUENTA
    AND CODIGO_PRODUCTO = SC.CODIGO_PRODUCTO
    AND DEB_CRE='C'
    AND CODIGO_EMPRESA=1),0)
    valorIngresos,
     
    NVL((SELECT SUM(MOVI_TOTAL_TRANSA) 
    FROM tmp_d01_fechas_transac
    WHERE CUEN_NUMERO_CUENTA = SC.CUEN_NUMERO_CUENTA
    AND CODIGO_PRODUCTO = SC.CODIGO_PRODUCTO
    AND DEB_CRE='D'
    AND CODIGO_EMPRESA=1),0)
    valorEgresos, 
    
    saldo_total saldo, 
   
    case when(SELECT TIPO_CUENTA FROM SIFV_RELA_PROD_CUENTAS_CONTAB where codigo_act_financiera=sc.codigo_act_financiera and codigo_producto=sc.codigo_producto) in ('R','G')and sc.saldo_total = 0 THEN
     0
    else       
    CASE WHEN(( SELECT COUNT(CF.CODIGO_PRODUCTO) FROM CONF_CAPITALIZACION_CAPTA CF
    WHERE CF.PERIODICIDAD <> 'M' AND CF.CODIGO_CAPTA_VISTA=2 AND CF.CODIGO_ACT_FINANCIERA=1
    AND CF.CODIGO_PRODUCTO NOT IN(2)
    AND CF.CODIGO_PRODUCTO = CT.CODIGO_PRODUCTO
    ) > 0 OR  CT.CODIGO_PRODUCTO = 14 ) THEN ROUND(SC.PROVISION_ACUMULADA,2)
    ELSE 0 END end  interesesPorPagar, 
              
    CASE WHEN CT.CODIGO_PRODUCTO =  3 THEN 
    nvl((SELECT MAX(C.TASA_INTERES) fROM CAPTA_CUENTAS_AHORRO_PROG P, CAPTA_CAB_AHORRO_PROGRAMADO C
    WHERE  P.CODIGO_AHORRO_LP = C.CODIGO_AHORRO_LP
    AND  P.CUEN_NUMERO_CUENTA =  CT.CUEN_NUMERO_CUENTA
    AND P.CODIGO_PRODUCTO = CT.CODIGO_PRODUCTO
    AND TRUNC(C.FECHA_HORA_SISTEMA) < = Pd_fechaFinal       
    ),0)
    ELSE
    nvl((select max(tasa)from conf_rangos_calc_interes_capta 
    where codigo_producto=sc.codigo_producto
    and (codigo_tip_int_capta_vista=3 or (codigo_producto=7 and codigo_tip_int_capta_vista=1))
    and trunc(fecha_vigencia_final)>=Pd_fechaInicial
    ),0)
    END tasaInteres,
               
    NVL((SELECT COUNT(*) 
    FROM tmp_d01_fechas_transac
    WHERE CUEN_NUMERO_CUENTA = SC.CUEN_NUMERO_CUENTA
    AND CODIGO_PRODUCTO = SC.CODIGO_PRODUCTO
    AND DEB_CRE='C'
    AND CODIGO_EMPRESA=1),0)
    numeroIngresos,

    NVL((SELECT COUNT(*) 
    FROM tmp_d01_fechas_transac
    WHERE CUEN_NUMERO_CUENTA = SC.CUEN_NUMERO_CUENTA
    AND CODIGO_PRODUCTO = SC.CODIGO_PRODUCTO
    AND DEB_CRE='D'
    AND CODIGO_EMPRESA=1),0)
    numeroEgresos,            

    nvl((select to_char(max(trunc(movi_fecha_transa)),'dd/mm/yyyy') from capta_transacciones_tn tn                   
    where trunc(movi_fecha_transa)<=Pd_fechaFinal
    and tn.cuen_numero_cuenta=sc.cuen_numero_cuenta
    and tn.codigo_producto=sc.codigo_producto
    AND (TN.CODIGO_PRODUCTO,TN.CODIGO_TRANSACCION,TN.CODIGO_CONCEPTO) NOT IN
    (SELECT I.CODIGO_PRODUCTO,I.CODIGO_TRANSACCION,I.CODIGO_CONCEPTO FROM CAPTA_TRANSA_INACTIVAS I)    
    ), to_char(trunc(cuen_fecha_apertura),'dd/mm/yyyy')) fechaUltTransaccion,
    to_char(trunc(cuen_fecha_apertura),'dd/mm/yyyy') fechaEmisionAper,
    
    case when(SELECT TIPO_CUENTA FROM SIFV_RELA_PROD_CUENTAS_CONTAB where codigo_act_financiera=sc.codigo_act_financiera and codigo_producto=sc.codigo_producto) in ('R','G') THEN
     nvl(case 
       when sc.codigo_producto =3 then
         (select  max(fecha_vence) from  CAPTA_TABLA_AMORTIZA_AHOPROG da   
           where da.codigo_ahorro_lp in(
                                     select ct.codigo_ahorro_lp from capta_cuentas_ahorro_prog ct
                                     where ct.cuen_numero_cuenta = sc.cuen_numero_cuenta
                                     and ct.codigo_producto =3
                                    )
         ) 
    else
    ( select max(v.fecfincal)--min(v.fecinical)
        from cred_tabla_amortiza_variable v
         where v.numero_credito 
           in (select c.numero_credito
               from cred_creditos c 
                where c.codigo_socio = sc.codigo_socio
                and c.estado_cred in('L','C')
                and c.fecha_credito <= Pd_fechaInicial
             )
          and v.fecfincal >  Pd_fechaInicial  
    )
   end,Pd_fechaFinal +1)end fechavencimiento,
    
   case when (SELECT TIPO_CUENTA FROM SIFV_RELA_PROD_CUENTAS_CONTAB where codigo_act_financiera=sc.codigo_act_financiera and codigo_producto=sc.codigo_producto) in ('R','G') THEN
   nvl(case 
    when sc.codigo_producto =3 then
    (select (select max(fecha_vence) from capta_tabla_amortiza_ahoprog ta
              where ta.codigo_ahorro_lp = da.codigo_ahorro_lp
             ) - fecha_inicial
       from  capta_cab_ahorro_programado da   
       where da.estado IN ('N','C')
       and da.codigo_ahorro_lp 
                 in(select max(ct.codigo_ahorro_lp) from capta_cuentas_ahorro_prog ct
                    where ct.cuen_numero_cuenta = sc.cuen_numero_cuenta
                    and ct.codigo_producto = sc.codigo_producto
                    )
      )
   else 
   (select  max(trunc(v.fecfincal)) - min(trunc(v.fecinical)) 
    from cred_tabla_amortiza_variable v
     where v.numero_credito 
       in (select c.numero_credito from cred_creditos c 
            where  c.codigo_socio = sc.codigo_socio
            and c.estado_cred in('L','C')
            and c.fecha_credito <= Pd_fechaInicial
         )
      and v.fecfincal >  Pd_fechaInicial       
  )
  end,30)else 0 end plazo,
   (SELECT codigo_super FROM SIFV_SUCURSALES SF 
      WHERE SF.CODIGO_SUCURSAL IN(
         nvl((select f.codigo_sucursal from sifv_ventanillas_sucursales f 
             where f.codigo_ventanilla = sc.sucursal_socio),sc.sucursal_socio)
    )) as codigooficina,
   sc.sucursal_socio as codigo_sucursal,
  ( select tipo_deposito from  sifv_rela_prod_cuentas_contab 
    where codigo_act_financiera=sc.codigo_act_financiera 
    and codigo_producto=sc.codigo_producto
    and tipo_cuenta in ('V') 
   )tipoDeposito,
  case when 
  (select count(*) from CAPTA_TIPOS_ESTADOS_CUENTAS
  where codigo_estado = 3
  ) > 0
  then
  decode(sc.codigo_estado,1,1,2,3,3,2)
  else
  case 
  when sc.codigo_estado = 2 then
  3---cancelada
  when sc.codigo_estado = 1 then 
  case 
  when F_GET_CUENTA_ACTIVA(sc.cuen_numero_cuenta, sc.codigo_producto,Pd_fechaFinal) ='INACTIVA' then
  2---inactiva
  else 1 ---activa
  end 
  end end estadocuenta,
  (case when sc.codigo_estado = 2 then trunc(ct.cuen_fecha_cierre) end) fechacierrecuenta,
  (case when sc.codigo_estado = 2 then
   (select max(motivo_salida) from capta_cuentas_liquidadas liq, CAPTA_DET_CUENTAS_LIQUIDADAS det
    where liq.codigo_liquidacion = det.codigo_liquidacion
    and det.cuen_numero_cuenta = sc.cuen_numero_cuenta
    and det.codigo_producto = sc.codigo_producto
   )
  end
  ) causalcierre,
 
 case when (select  count(*) from capta_socios_tarjetas
 where fecha_corte = Pd_fechaFinal
 and cuen_numero_cuenta =sc.cuen_numero_cuenta ) > 0 and sc.codigo_producto = 1 then  
 'S'
 else
 'X'  
 end  tarjetadebito,
 
  ct.codigo_producto, SC.CODIGO_ACT_FINANCIERA, ct.cuen_numero_cuenta,s.codigo_socio
                    
  from  capta_cuentas_socios ct, socios s,capta_saldos_diarios_cuentas sc
  where trunc(fecha)=Pd_fechaFinal
  and sc.codigo_socio=s.codigo_socio
  and sc.saldo_total > =0 
  and ct.cuen_numero_cuenta = sc.cuen_numero_cuenta
  and ct.codigo_producto = sc.codigo_producto
  --and ct.cuen_numero_cuenta=59692 ---ojo borrar
  and ct.codigo_producto not in (SELECT codigo_producto FROM PRODUCTOS_EXCENTOS where codigo_act_financiera=1)
  and (ct.cuen_fecha_cierre is null or ct.cuen_fecha_cierre > = Pd_fechaInicial)
  )tab;
  --commit ; --ojo-------------------------
  
  --where not(tipocuenta <> 'V' and fechacierrecuenta is not null);
  
-----AHORRO SMART-------
 INSERT INTO TEMP_D01_V_3
  
  SELECT 
    a.codigo_identificacion tipoIdentificacion,
    a.mcli_numero_id identificacion, 
    case when a.sing_tipopersona = 1 then
    case when  
      (select substr(nat.sing_lugnaci,1,2)from  socios_solisoc_pers_natural nat
        where nat.codigo_socio =a.codigo_socio) = '01' 
    then 'ECU' 
    else 
      (select (select nacionalidad from sifv_pais sf
       where sf.codigo_pais= nat.sing_lugnaci)
       from  socios_solisoc_pers_natural nat
       where nat.codigo_socio =a.codigo_socio
      )
    end
    end paisNacimiento,
    a.codigo_socio  codIdentificacion,
    'V' tipoCuenta,
    null bandaMaduracion,
    case when trunc(fecha_captacion) BETWEEN Pd_fechaInicial AND Pd_fechaFinal then 'NV'
    else 'VG'--RV
    end estadoOperacion,
    to_char(b.codigo_socio||B.CODIGO_AHORRO_MOVIL) numCuenta,
    (select codigo_prov from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)provincia,
    (select codigo_cant from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)canton,
    (select codigo_parr from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)parroquia,
    0 saldoInicial, --0
    b.capital valorIngresos,  
    0 valorEgresos, 
    b.capital saldo,        
    nvl((SELECT  SUM(round(VALOR_PROVISION,2)) FROM CAPTA_PROVI_INT_AHORRO_MOVIL hh
     WHERE TRUNC(FECHA_PROVISION)<=Pd_fechaFinal
     and hh.codigo_ahorro_movil=b.codigo_ahorro_movil
    ),0) interesesPorPagar,  
    nvl(b.tasa_interes,0) tasaInteres,
    1 numeroIngresos,
    0 numeroEgresos,  
    TO_CHAR(b.fecha_captacion,'dd/mm/yyyy') fechaTransaccion, 
    TO_CHAR(b.fecha_captacion,'dd/mm/yyyy') fechaEmision,  
    null fechaVencimiento,
              
    0 plazo,
    (SELECT codigo_super FROM SIFV_SUCURSALES SF 
      WHERE SF.CODIGO_SUCURSAL IN(
         nvl((select f.codigo_sucursal from sifv_ventanillas_sucursales f 
             where f.codigo_ventanilla = a.codigo_sucursal),a.CODIGO_SUCURSAL)
    )) as codigooficina,
    'DA' tipoDeposito,
    1 estadocuenta,
    null fechacierrecuenta,
    null causalcierre,
    'X' tarjetadebito,
    10 as codigo_producto,
    --'3-3' as codigo_producto,--ANTES ESTABA 10 CAMBIA 20/07/2020 A 3-3 para distinguir que es ahorro smart
    3 as CODIGO_ACT_FINANCIERA,
    to_number(b.codigo_socio||B.CODIGO_AHORRO_MOVIL) as cuen_numero_cuenta ,
    a.codigo_socio,
    A.CODIGO_SUCURSAL
 from socios a, capta_ahorro_movil b
 where a.codigo_socio=b.codigo_socio
 and (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) >0
 and trunc(fecha_captacion)<=Pd_fechaFinal   
 and a.codigo_empresa=b.codigo_empresa
 and (b.fecha_precancela is null or trunc(b.fecha_precancela)>Pd_fechaFinal);
 
 --- PLAZOS FIJOS 
 
 INSERT INTO TEMP_D01_V_3  
    SELECT 
    a.codigo_identificacion tipoIdentificacion,
    a.mcli_numero_id identificacion,  
     case when a.sing_tipopersona = 1 then
    case when  
      (select substr(nat.sing_lugnaci,1,2)from  socios_solisoc_pers_natural nat
        where nat.codigo_socio =a.codigo_socio) = '01' 
    then 'ECU' 
    else 
      (select (select nacionalidad from sifv_pais sf
       where sf.codigo_pais= nat.sing_lugnaci)
       from  socios_solisoc_pers_natural nat
       where nat.codigo_socio =a.codigo_socio
      )
    end
    end paisNacimiento,
    a.codigo_socio  codIdentificacion,
    'P' tipoCuenta,
     case when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal<31)    THEN '210305'
             when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) BETWEEN 31 AND   90 THEN '210310'
             when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) BETWEEN 91 AND  180 THEN '210315'
             when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal)  BETWEEN 181 AND 360 THEN '210320'
             when (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) > 360 THEN '210325'
    end bandaMaduracion,
    
    case when  trunc(fecha_captacion)>= Pd_fechaInicial  and trunc(fecha_captacion) <= Pd_fechaFinal 
               and codigo_plazo not in (select codigo_plazo from CAPTA_POLIZAS_RENOVADAS )then
    'NV'
    else
      --case when b.renovacion='S' then 'RV'
      case when trunc(fecha_captacion)>= Pd_fechaInicial  and trunc(fecha_captacion) <= Pd_fechaFinal 
                 and codigo_plazo  in (select codigo_plazo from CAPTA_POLIZAS_RENOVADAS ) then 'RV'
      else  'VG' 
      end 
    end estadoOperacion,
    to_char(codigo_plazo) numCuenta,
    (select codigo_prov from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)provincia,
    (select codigo_cant from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)canton,
    case when trunc(fecha_captacion)<=to_date('31-10-2019','dd-mm-yyyy')and 
      (SELECT codigo_super FROM SIFV_SUCURSALES WHERE CODIGO_SUCURSAL=A.CODIGO_SUCURSAL)=18146  
        then '51' else 
    (select codigo_parr from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal) end as parroquia,
    
    b.capital saldoInicial, --0
    0 valorIngresos,  
    0 valorEgresos, 
    b.capital saldo,--P Depositos a plazoDebe ser igual a2103 - 210330 250115
               
    nvl(round((select sum(provision_diario) from CAPTA_PROVISION_DET_CERTDEP where codigo_plazo=b.codigo_plazo and 
    TRUNC(FECHA_PROVISION)<=Pd_fechaFinal
    and TRUNC(fecha_provision) >  
    nvl((select TRUNC(max(fecha_pago)) from caja_registra_pago_interes where codigo_plazo=b.codigo_plazo
    and trunc(fecha_pago)<=Pd_fechaFinal and codigo_empresa=b.codigo_empresa),to_date('01/01/1900','dd/mm/yyyy'))
    ),2),0) interesesPorPagar,
                      
    nvl(b.tasa_interes,0) tasaInteres,
    0 numeroIngresos,
    0 numeroEgresos,  
    TO_CHAR(b.fecha_captacion,'dd/mm/yyyy') fechaTransaccion, 
    TO_CHAR(b.fecha_captacion,'dd/mm/yyyy') fechaEmision,  
    b.fecha_vencimiento fechaVencimiento,
    trunc(b.fecha_vencimiento) -trunc(b.fecha_captacion) plazo,
   (SELECT codigo_super FROM SIFV_SUCURSALES SF 
      WHERE SF.CODIGO_SUCURSAL IN(
         nvl((select f.codigo_sucursal from sifv_ventanillas_sucursales f 
             where f.codigo_ventanilla = a.codigo_sucursal),a.codigo_sucursal)
    )) as codigooficina,
   
    null tipoDeposito,
    1 estadocuenta,
    null fechacierrecuenta,
    null causalcierre,
    'X' tarjetadebito,
    b.codigo_producto,b.CODIGO_ACT_FINANCIERA,0,a.codigo_socio,A.CODIGO_SUCURSAL
   from socios a, capta_certificados_deposito b
   where a.codigo_socio=b.codigo_socio
   and (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) >0
   and trunc(fecha_captacion)<=Pd_fechaFinal
   and estado NOT IN('A','D')
   and a.codigo_empresa=b.codigo_empresa;
  --commit;        
  --Lili 09-04-2020
  --si son RV y la fecha de emision es menor o igual a la fecha de corte va con VG
  
  
  ---ahorro movil cancelados
  INSERT INTO TEMP_D01_V_3   
    select tipoIdentificacion,identificacion,paisNacimiento,codIdentificacion,tipocuenta, bandamaduracion,estadooperacion,
    numcuenta, provincia, canton, parroquia, 
    case when fecha_captacion <Pd_fechaInicial then  saldoInicial else 0 end as  saldoInicial,
    case when fecha_captacion >=Pd_fechaInicial and  fecha_captacion <=Pd_fechaFinal then  saldoInicial else valorIngresos end as valorIngresos,
    case when fecha_captacion >=Pd_fechaInicial and  fecha_captacion <=Pd_fechaFinal 
      and (fecha_precancela is not null or (fecha_vencimiento >=Pd_fechaInicial and  fecha_vencimiento <=Pd_fechaFinal ))
      then  saldoInicial else valorEgresos end as valorEgresos,
     saldo,
     interesesPorPagar,
     tasaInteres,
     case when fecha_captacion >=Pd_fechaInicial and  fecha_captacion <=Pd_fechaFinal then  1 else 0 end as numeroIngresos,
     case when (fecha_precancela is not null or (fecha_vencimiento >=Pd_fechaInicial and  fecha_vencimiento <=Pd_fechaFinal ))
      then  1 else 0 end as numeroEgresos,
        fechaTransaccion,
        fechaEmision,
        fechaVencimiento,
        plazo,
        codigoOficina,
        tipodeposito,
      estadocuenta,
      fechacierrecuenta,
      causalcierre,
      tarjetadebito,
      codigo_producto,
      CODIGO_ACT_FINANCIERA,
      cuen_numero_cuenta,
      codigo_socio,CODIGO_SUCURSAL
    from 
    (    
     SELECT 
      a.codigo_identificacion tipoIdentificacion,a.mcli_numero_id identificacion, 
       case when a.sing_tipopersona = 1 then
        case when  
          (select substr(nat.sing_lugnaci,1,2)from  socios_solisoc_pers_natural nat
            where nat.codigo_socio =a.codigo_socio) = '01' 
        then 'ECU' 
        else 
          (select (select nacionalidad from sifv_pais sf
           where sf.codigo_pais= nat.sing_lugnaci)
           from  socios_solisoc_pers_natural nat
           where nat.codigo_socio =a.codigo_socio
          )
        end
        end paisNacimiento,
         a.codigo_socio  codIdentificacion,
        'V' tipoCuenta,
         null bandaMaduracion,
         case when fecha_captacion BETWEEN Pd_fechaInicial AND Pd_fechaFinal then 'NV' else 'VG'
         end estadoOperacion,
         to_char(b.codigo_socio||B.CODIGO_AHORRO_MOVIL) numCuenta,
         (select codigo_prov from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)provincia,
         (select codigo_cant from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal)canton,
         case when trunc(fecha_captacion)<=to_date('31-10-2019','dd-mm-yyyy')and (SELECT codigo_super FROM SIFV_SUCURSALES WHERE CODIGO_SUCURSAL=A.CODIGO_SUCURSAL)=18146  
            then '51' else 
        (select codigo_parr from tes_sb07 t where t.codigo_sucursal=a.codigo_sucursal) end as parroquia,
         b.capital as  saldoInicial, --0
        0 valorIngresos,  
        b.capital valorEgresos, 
        0 saldo,        
       0 interesesPorPagar,  
        nvl(b.tasa_interes,0) tasaInteres,
        0 numeroIngresos,
        1 numeroEgresos,  
        case when fecha_precancela is null then  TO_CHAR(b.fecha_vencimiento,'dd/mm/yyyy') else 
        TO_CHAR(b.fecha_precancela,'dd/mm/yyyy') end as fechaTransaccion, 
        TO_CHAR(b.fecha_captacion,'dd/mm/yyyy') fechaEmision,  
        null fechaVencimiento,
        0 plazo,
        --(SELECT codigo_super FROM SIFV_SUCURSALES WHERE CODIGO_SUCURSAL=A.CODIGO_SUCURSAL) codigoOficina,
        (SELECT codigo_super FROM SIFV_SUCURSALES SF 
         WHERE SF.CODIGO_SUCURSAL IN(
         nvl((select f.codigo_sucursal from sifv_ventanillas_sucursales f 
         where f.codigo_ventanilla = a.codigo_sucursal),a.codigo_sucursal)
         )) as codigooficina,
           
        'DA' as tipodeposito,3 as  estadocuenta,  
         case when fecha_precancela is null then  TO_CHAR(b.fecha_vencimiento,'dd/mm/yyyy') else 
        TO_CHAR(b.fecha_precancela,'dd/mm/yyyy') end as fechacierrecuenta,  
        1 causalcierre,
        'X' as tarjetadebito,
        10 as codigo_producto,
        --'3-3' as codigo_producto,--ANTES ESTABA 10 CAMBIA 20/07/2020 A 3-3 para distinguir que es ahorro smart
        3 as CODIGO_ACT_FINANCIERA,
        to_number(b.codigo_socio||B.CODIGO_AHORRO_MOVIL) as cuen_numero_cuenta ,a.codigo_socio,A.CODIGO_SUCURSAL,
        trunc(b.fecha_captacion) as fecha_captacion , trunc(b.fecha_precancela) as fecha_precancela,trunc(b.fecha_vencimiento) as fecha_vencimiento, b.estado
        from socios a, capta_ahorro_movil b
        where a.codigo_socio=b.codigo_socio   
       and ( (trunc(b.fecha_precancela) between Pd_fechaInicial and Pd_fechaFinal) or 
        ( b.estado='C' and b.fecha_vencimiento between Pd_fechaInicial and Pd_fechaFinal and b.fecha_precancela is null ))       
        and a.codigo_empresa=b.codigo_empresa
        ) vv;
        
        --commit;
    
    /******* 06/01/2021 Actualiza datos originales en cuentas menores de edad *******/
    update TEMP_D01_V_3 V
    set v.tipoidentificacion=(select l.tipoidentificacion from D01_CUENTASMENORESEDAD l where l.numcuenta=V.NUMCUENTA),
    v.identificacion=(select l.identificacion from D01_CUENTASMENORESEDAD l where l.numcuenta=V.NUMCUENTA),
    v.paisnacimiento=(select l.paisnacimiento from D01_CUENTASMENORESEDAD l where l.numcuenta=V.NUMCUENTA),
    v.codidentificacion=(select l.codidentificacion from D01_CUENTASMENORESEDAD l where l.numcuenta=V.NUMCUENTA),
    v.provincia=(select l.provincia from D01_CUENTASMENORESEDAD l where l.numcuenta=V.NUMCUENTA),
    v.canton=(select l.canton from D01_CUENTASMENORESEDAD l where l.numcuenta=V.NUMCUENTA),
    v.parroquia=(select l.parroquia from D01_CUENTASMENORESEDAD l where l.numcuenta=V.NUMCUENTA),
    v.codigooficina=(select l.codigooficina from D01_CUENTASMENORESEDAD l where l.numcuenta=V.NUMCUENTA)
    where v.numcuenta in (select numcuenta from D01_CUEN_MEN_ACTUALIZA);
    /**/
      update temp_d01_v_3 v set fechavencimiento = 
                            (select trunc(cuen_fecha_cierre) from capta_cuentas_socios  ct
                            where ct.cuen_numero_cuenta = v.cuen_numero_cuenta
                            and ct.codigo_producto = v.codigo_producto),
                            plazo = (select trunc(cuen_fecha_cierre) from capta_cuentas_socios  ct
                            where ct.cuen_numero_cuenta = v.cuen_numero_cuenta
                            and ct.codigo_producto = v.codigo_producto) -to_date(fechaemision,'dd/mm/yyyy')
      where tipocuenta='R' and saldo = 0
      and (v.codigo_producto,v.cuen_numero_cuenta) in(
      select ct.codigo_producto,ct.cuen_numero_cuenta from capta_cuentas_socios ct
      where ct.codigo_estado=2
      and trunc(ct.cuen_fecha_cierre) > Pd_fechaInicial
      )and fechavencimiento is not null;
     
       update temp_d01_v_3 v set fechavencimiento = Pd_fechaFinal+1,
                                 plazo = (Pd_fechaFinal+1) - to_date(fechaemision,'dd/mm/yyyy')
       where fechavencimiento <= Pd_fechafinal;     
   
      update temp_d01_v_3 v3
      set (v3.provincia,v3.canton,v3.parroquia,v3.codigooficina,v3.paisnacimiento) =
      ( select d.provincia,d.canton,d.parroquia,d.codigooficina,d.paisnacimiento
      from seps_historico_d01_v_3 d
      where fecha_corte_reporte= Pd_fechaInicial -1
      and d.cuen_numero_cuenta = v3.cuen_numero_cuenta
      and d.codigo_producto = v3.codigo_producto
      and d.numcuenta = v3.numcuenta
      and D.enviado_seps ='S'
      )
      where (v3.numcuenta,v3.cuen_numero_cuenta,v3.codigo_producto,v3.provincia,v3.canton,v3.parroquia,v3.codigooficina,v3.paisnacimiento)
      not in(select v.numcuenta,v.cuen_numero_cuenta,v.codigo_producto,v.provincia,v.canton,v.parroquia,v.codigooficina,v.paisnacimiento
      From seps_historico_d01_v_3 v
      where fecha_corte_reporte = Pd_fechaInicial -1
      and v.enviado_seps ='S'
      )
      and (v3.cuen_numero_cuenta,v3.codigo_producto,v3.numcuenta) in
      (select v.cuen_numero_cuenta,v.codigo_producto,v.numcuenta
      From seps_historico_d01_v_3 v
      where fecha_corte_reporte = Pd_fechaInicial -1
      and v.enviado_seps ='S'
      );
      
      ----------------------------06/01/2020
      
      
      ----------------------------------------------------------------------
   -----------------
  --validacion contable plazos fijos
        for p in (
            select distinct bandamaduracion
            from Temp_D01_v_3
            where codigo_act_financiera=3
            and bandamaduracion is not null 
               
        ) loop
            begin            
                select cuenta_contable, cuenta_conta_int 
                into lv_cuenta_contable, lv_cuenta_conta_int 
                from sifv_rela_prod_cuentas_contab
                where codigo_act_financiera=3 
                and cuenta_contable like p.bandamaduracion || '%';              
            exception when others then
                rollback;
                pv_error:='No existe configurado cuenta en contable en la tabla <sifv_rela_prod_cuentas_contab> Plazos Fijos banda: '||p.bandamaduracion;
                return;      
               
            end;    

            --toma el valor total financiero
            select sum(saldo), sum(interesesporpagar) 
            into ln_total_financiero, ln_total_interes
            from temp_d01_v_3
            where codigo_act_financiera=3
            and bandamaduracion=p.bandamaduracion;
              
            --toma el valor contable del total de la captacion

            P_VALIDA_CONTA(lv_cuenta_contable,to_number(to_char(Pd_fechaFinal,'YYYY')),Pd_fechaFinal,ln_saldo_contable,Lv_CodigoError);
            if round(abs(ln_saldo_contable),2)<>round(abs(ln_total_financiero),2) then
             --  ln_diferencia:=round(abs(ln_saldo_contable),2)-round(abs(ln_total_financiero),2);
              -- pv_error:='Diferencia con saldo contable Plazos Fijos Banda: '|| p.bandamaduracion || ' Total Reporte: ' ||  ln_total_financiero || ' VALOR CONTABLE: ' || ln_saldo_contable || ' Diferencia: '||ln_diferencia;
              update temp_d01_v_3 v3
              set v3.bandamaduracion = 
              nvl(case when ((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
              WHERE A.CODIGO_PLAZO = v3.NUMCUENTA
              AND A.TIPO='ANTERIOR') - Pd_fechaFinal) <31 THEN 
              '210305'
              when ((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
              WHERE A.CODIGO_PLAZO = v3.NUMCUENTA
              AND A.TIPO='ANTERIOR') - Pd_fechaFinal )BETWEEN 31 AND   90 
              THEN '210310'
              when ((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
              WHERE A.CODIGO_PLAZO = v3.NUMCUENTA
              AND A.TIPO='ANTERIOR') - Pd_fechaFinal) BETWEEN 91 AND  180 
              THEN '210315'
              when ((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
              WHERE A.CODIGO_PLAZO = v3.NUMCUENTA
              AND A.TIPO='ANTERIOR') - Pd_fechaFinal) BETWEEN 181 AND 360 
              THEN '210320'
              when ((SELECT MAX(FECHA_VENCIMIENTO) FROM CAPTA_AUDIT_CERT_DEP A
              WHERE A.CODIGO_PLAZO = v3.NUMCUENTA
              AND A.TIPO='ANTERIOR') - Pd_fechaFinal) > 360 
              THEN '210325' 
              end,v3.bandamaduracion
              ) 
             where  v3.bandaMaduracion =  p.bandamaduracion;
                
             --return;
            end if;            

        end loop;
        
   ----------------
   --Agreg 13012021 por ja. 
   update temp_d01_v_3 v3
   SET V3.FECHAULTTRANSACCION = 
      CASE WHEN TO_DATE(V3.FECHAULTTRANSACCION,'dd/mm/yyyy') <
      nvl(
      (
      select max(trunc(movi_fecha_transa))
      from capta_transacciones_tn t
      WHERE substr(t.movi_observac,1,5) in('D.A.:','GURIT')
      AND T.CODIGO_PRODUCTO = 1 
      AND T.CODIGO_TRANSACCION = 3
      AND T.CODIGO_CONCEPTO = 1
      and t.cuen_numero_cuenta = v3.cuen_numero_cuenta
      and t.codigo_producto = v3.codigo_producto
      ), 
      V3.FECHAULTTRANSACCION
      ) 
      
    then
    nvl((
    select TO_CHAR(max(trunc(movi_fecha_transa)),'dd/mm/yyyy')
    from capta_transacciones_tn t
    WHERE substr(t.movi_observac,1,5) in('D.A.:','GURIT')
    AND T.CODIGO_PRODUCTO = 1 
    AND T.CODIGO_TRANSACCION = 3
    AND T.CODIGO_CONCEPTO = 1
    and t.cuen_numero_cuenta = v3.cuen_numero_cuenta
    and t.codigo_producto = v3.codigo_producto
    ), V3.FECHAULTTRANSACCION)
    else 
      V3.FECHAULTTRANSACCION
    end 
   where  
    (v3.cuen_numero_cuenta,v3.codigo_producto) 
    in (select distinct t.cuen_numero_cuenta,t.codigo_producto--max(trunc(movi_fecha_transa))
    from capta_transacciones_tn t
    WHERE substr(t.movi_observac,1,5) in('D.A.:','GURIT')
    AND T.CODIGO_PRODUCTO = 1 
    AND T.CODIGO_TRANSACCION = 3
    AND T.CODIGO_CONCEPTO = 1
    and t.cuen_numero_cuenta = v3.cuen_numero_cuenta
    and t.codigo_producto = v3.codigo_producto
    )
    and v3.tipocuenta ='V'
    and v3.codigo_producto =1; 
    ---
   
    ---Mod J.A 23/03/2021
    update temp_d01_v_3 d
     set (d.provincia,d.canton,d.parroquia ) 
      =
      (select codigo_prov, t.codigo_cant, t.codigo_parr 
       from tes_sb07 t where t.codigo_sucursal= 
       case 
         when d.codigo_sucursal in(17,20) then 1  
         when d.codigo_sucursal IN(15,21) then 2  
         when d.codigo_sucursal in (16,18) then 9    
         when d.codigo_sucursal in (19) then 8 
         when d.codigo_sucursal in (22) then 13 
      else   
       d.codigo_sucursal
       end 
      ),
     d.codigooficina = (SELECT codigo_super FROM SIFV_SUCURSALES WHERE CODIGO_SUCURSAL =
                        case 
                           when d.codigo_sucursal in (17,20) then 1  
                           when d.codigo_sucursal IN( 15,21) then 2  
                           when d.codigo_sucursal in (16,18) then 9    
                           when d.codigo_sucursal in (19) then 8 
                           when d.codigo_sucursal in (22) then 13 
                        else   
                         d.codigo_sucursal
                         end
                       )     
     where d.codigo_sucursal in(15,16,17,18,19,20,21,22);
    /* 28/07/2021 por MV. comento por que est? actualizando la sucursal en base al codigo de oficina seg?n la seps y esta existiendo incompatibilidad para el cuadre contable
    update  temp_d01_v_3 v 
    set v.codigo_sucursal = nvl((select f.codigo_sucursal 
                                 from sifv_sucursales f
                                where f.codigo_super = v.codigooficina
                                and f.codigo_sucursal not in(17,15,16,18,19,20,21)
                                ), 
                                v.codigo_sucursal
                                );
   */
   -----------------
  
   --ejecuta actualizaciones especiales
        for i in (
            select * 
            from SEPS_CAMBIOS_ESPECIALES 
            where fecha_corte=Pd_fechaFinal
            and estructura='D01_V_3'
            order by orden
            )
        loop
            lv_orden := i.instruccion;
            BEGIN
              c_sqlstm := dbms_sql.open_cursor;
              dbms_sql.parse ( c_sqlstm, lv_ORDEN, 1 );
              Ok := dbms_sql.execute ( c_sqlstm );
              --commit;
            exception when others then
              Ok:=0;
              rollback;
            END;
        end loop; 
----------LILI-QUITAR PARA QUE SAQUE LA CONTABILIDAD 
       --se aumenta este cambio porque se ha hecho cambios de oficina en noviembre        
      /* UPDATE temp_d01_v_3 SET CODIGOOFICINA=1182
        WHERE NUMCUENTA IN ('1-23228','4-23228','1-52633');

        UPDATE temp_d01_v_3 SET CODIGOOFICINA=9176
        WHERE NUMCUENTA IN ('1-60742');*/
     -------------------------------------------------------------------------
     ---LILI CAMBIOS SOLO PARA DICIEMBRE 2019
     
    /*     UPDATE temp_d01_v_3 C01 set c01.CODIGOOFICINA=1182
         where c01.CODIGOOFICINA =18768;*/
        
        ---OJOOOOOOO PARA ESTA SE?ORA HAY QUE MODIFICAR SIEMPRE
                
        UPDATE temp_d01_v_3 b SET b.saldoinicial=b.saldoinicial+(select saldoinicial from temp_d01_v_3 bb where bb.numcuenta='1-567'),
        b.valoringresos=b.valoringresos+(select valoringresos from temp_d01_v_3 bb where bb.numcuenta='1-567'),
        b.valoregresos=b.valoregresos+(select valoregresos from temp_d01_v_3 bb where bb.numcuenta='1-567'),
        b.saldo=b.saldo+(select saldo from temp_d01_v_3 bb where bb.numcuenta='1-567')
        WHERE NUMCUENTA IN ('1-28728');
        
        delete from  temp_d01_v_3 
        WHERE NUMCUENTA IN ('1-567');
        
        
      /*  update temp_d01_v_3 d01 set d01.estadooperacion='NV'
        where d01.tipocuenta='P' 
        and d01.estadooperacion='RV'
        and d01.numcuenta  in (
        '34110',
        '33913',
        '33824',
        '34100',
        '33905',
        '33825',
        '34093',
        '33735',
        '33731',
        '34072',
        '33696',
        '33811',
        '33698',
        '33662',
        '33853',
        '33979',
        '33845',
        '33914',
        '33724',
        '33823',
        '33663',
        '33775'
        );
        commit;
        */
             /*Actualiza ESTADOOPERACION A NV PARA EL 30/04/2020*/
       /*  update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where 
           d01.tipocuenta='P' and 
          d01.estadooperacion='RV'  
          and d01.numcuenta in (
          '34231',
            '34199',
            '34619',
            '34612',
            '34534',
            '34611',
            '34360',
            '34508',
            '34339',
            '34444',
            '34300',
            '34317',
            '34278',
            '34618',
            '34572',
            '34454',
            '34427',
            '34510',
            '34483',
            '34426',
            '34536',
            '34498',
            '34207',
            '34320',
            '34306',
            '34269',
            '34603',
            '34557',
            '34354');*/
            
            --FIN ACTUALIZA ABRIL
              /*Actualiza ESTADOOPERACION A NV PARA EL 31/05/2020*/
             update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where 
           d01.tipocuenta='P' and 
          d01.estadooperacion='RV'  
          and d01.numcuenta in (
          '34772',
          '347723',
          '34683',
          '34647',
          '34749',
          '34797',
          '34771',
          '34918',
          '34959',
          '34623',
          '34628',
          '35099',
          '34638',
          '34702',
          '34760',
          '35106',
          '34941',
          '34923',
          '34626',
          '34763',
          '34976',
          '34687',
          '34939',
          '34863',
          '35137',
          '35140',
          '34625',
          '34670',
          '34629',
          '34944',
          '35129',
          '34707',
          '34989',
          '34893',
          '35083',
          '34850',
          '34695',
          '34951',
          '35011',
          '34648',
          '34624',
          '34970',
          '35141',
          '35102',
          '34996'
          );
            
            
        
     /*Actualiza ESTADOOPERACION A NV PARA EL 09/07/2020*/
     
     update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where 
           d01.tipocuenta='P' and 
          d01.estadooperacion='RV'  
          and d01.numcuenta in (
          '35339',
          '35803',
          '35401',
          '35372',
          '35542',
          '35682',
          '35817',
          '35420',
          '35525',
          '35303',
          '35703',
          '35226',
          '35522',
          '35816',
          '35369',
          '35393',
          '35454',
          '35521',
          '35446',
          '35514',
          '35702',
          '35715',
          '35390',
          '35591',
          '35203',          
          '35815'
          
          );
     
     /*ACTUALIZACON A NV POR PETICION DE DDURAN MEDIANTE CORREO EL 1508202*/
      update temp_d01_v_3 d01 set d01.estadooperacion='NV'
        where d01.tipocuenta='P' 
        and d01.estadooperacion='RV'
        and d01.numcuenta  in (
        '35975',
        '36570',
        '36013',
        '35983',
        '35989',
        '35874',
        '35873',
        '36432',
        '36104',
        '36338',
        '36073',
        '36258',
        '35868',
        '36074',
        '36359',
        '36102',
        '36481',
        '36491',
        '36482',
        '36404',
        '35886',
        '35988',
        '35889',
        '36385',
        '36536',
        '35862',
        '36558',
        '36127',
        '36148',
        '35897',
        '35996',
        '36160',
        '36465',
        '35859',
        '35871'
        );
     
     update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where 
           d01.tipocuenta='P' and 
          d01.estadooperacion='RV'  
          and d01.numcuenta in ('37286','36687','36652','36877','36702','36630','37033','36666','36667','36720','36735','36802','36911','36810','36840','36733','36873','37118','36841','36633','37117','36592','36856','37007','36668','37016','36769','36730','37100','36953','36719','36950');
          
          /*Se actualizan por pedido de DDuran, por error en validacion desde la SEPS*/
           update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where 
           d01.tipocuenta='P' and 
          d01.estadooperacion='RV'  
          and d01.numcuenta in ('37518','37314','37769','38035','37915','37435','37726','37695','37488','37373','37411','37495','37441','37739','37350','37507','37747','37655','37440','37481','37899','37492','37608','37609','37830');
     
     /*Pedido Diana Dur?n 9-11-2020*/
          update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where 
           d01.tipocuenta='P' and 
          d01.estadooperacion='RV'
         and d01.numcuenta  in ('38188','38921',
         '38136','38466','38539','38363','38212','38340','38215','38193','38174','38560','38922','38601','38947',
         '38211','38948','38616','38336','38266','38789','38834');
         
         /*04/02/2021*/
          update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where 
           d01.tipocuenta='P' and 
          d01.estadooperacion='RV'
         and d01.numcuenta  in ('41210','41170','40960','41053','41351','41009','41143','41408','41596','41413','40877','41423','41076','41315','41240','40855','40852','40923','40817','41244','41597','41285','40759','40757','41057','40761','41172','41021','41040','40945','40735','40919','41354','41136','41407','40869','40828','41643','41644','41151','41083','40745','40747','40749','41632','41379');
         
         update temp_d01_v_3 d01 set d01.estadooperacion='NV'
         where d01.numcuenta='1-65881';
         
         update temp_d01_v_3 d01 
         set d01.estadooperacion='VG',d01.Tipoidentificacion='P'
         where d01.numcuenta='1-65881';
     
     
      
      
     /*Pedido Diana Dur?n 04-12-2020*/
          update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where d01.tipocuenta='P' and 
          d01.estadooperacion='RV'
          and d01.numcuenta  in ('39161','39162','39051','39703','39305','39176','39440','38952','39043','39429','39196','39398','39435','39680','39594','39066','39092','38985','39667','39104','39311','39244','39491','39245','39141','39734','38963','39733');
          
         update temp_d01_v_3 d01 set d01.tipoidentificacion='P' where identificacion='1106239096'; 
        
     /*PEDIDO DE YADIRA NOBLECILLA 15/01/2021-----------*/
     update temp_d01_v_3 d01 set d01.estadooperacion='NV'
      where d01.numcuenta  in ('39824','39780','39846','40350','39789','39856','39817','39862','40480','40226','40052','39796','39898','40029','39760','40010',
      '40669','40549','40321','39924','39955','40094','40132','39895','39961','40158','40462','39907','39830','40529','39866','40649','40317','39857',
      '40681','39765','40164','40335','39882','40283','39763','39794','39748','40274','40374','40028','40020','39909');
      
      update temp_d01_v_3 d01 set d01.tipoidentificacion='C',d01.identificacion='0150358117',d01.paisnacimiento='ECU',d01.codidentificacion='245590',d01.tipocuenta='V',
      d01.numcuenta='2455903449',d01.provincia='01',d01.canton='01',d01.parroquia='03',d01.codigooficina='9181'
      WHERE d01.numcuenta='2520023449';

      update temp_d01_v_3 d01 set d01.tipoidentificacion='C',d01.identificacion='0941354599',d01.paisnacimiento='ECU',d01.codidentificacion='36783',d01.tipocuenta='V',
      d01.numcuenta='367833710',d01.provincia='01',d01.canton='01',d01.parroquia='07',d01.codigooficina='17330'
      WHERE d01.numcuenta='308163710';   
      
      /*---PEDIDO YADIRA NOBLECILLA 05/02/2021 -----*/
      update temp_d01_v_3 d01 set d01.estadooperacion='VG'
      WHERE d01.numcuenta in ('39824','40529','39780','39846','39866','40649','40317','40350','39856','39857','39862','40226','39765','40052',
      '39796','40029','40164','39760','40335','39882','40010','40669','40283','40321','39924','39763','39955','40094','39748','40132','40274','39895','40374','40028','40020','39961',
      '40462','39907','39909');
      
      /*---PEDIDO YADIRA NOBLECILLA 05/03/2021 -----*/
      ----se comenta todo el 07-04-2021 a pedido de YADIRA NOBLECILLA
      /*update temp_d01_v_3 d01 set d01.estadooperacion='NV'
      WHERE d01.numcuenta in ('42393','42436','41814','41821','41895','41759','41788','41812','41835','42096','42151','42177',
      '41955','41956','41744','41762','42148','42040','42351','42353','42027','42128','42282','42573','42335','41789','41840',
      '41849','42071','42531','42457','42399','42149','41824','41986','41831','41948');*/
      
      /*----PEDIDO YADIRA NOBLECILLA 08/03/2021------*/
      ----se comenta todo el 07-04-2021 a pedido de YADIRA NOBLECILLA
/*      update temp_d01_v_3 d01 
set d01.estadooperacion='NV'
where d01.numcuenta in ('1-1001252',
'1-1001254',
'1-2000033',
'1-1001255',
'1-1001256',
'1-1001068',
'1-1001069',
'4-4001069',
'1-3000437',
'1-3000321',
'1-1001072',
'1-1001212',
'1-2001139',
'1-1001213',
'4-4001266',
'1-1001267',
'1-1001268',
'1-1001074',
'1-1001138',
'1-1001139',
'1-1001140',
'4-4001140',
'1-1001141',
'1-1001142',
'4-4001142',
'1-1000697',
'1-1000438',
'1-1000478',
'1-1000102',
'4-4000651',
'1-1000505',
'1-1000390',
'1-1000292',
'1-1000609',
'1-1000423',
'4-4000241',
'1-1000878',
'1-1001240',
'4-4001240',
'1-1001242',
'1-1001243',
'1-1001244',
'1-1001245',
'1-1001057',
'1-1001058',
'4-4000727',
'1-1000587',
'1-1001574',
'1-1001575',
'1-1001684',
'1-1001686',
'1-1001687',
'1-1001689',
'1-1001690',
'1-1001692',
'1-1001696',
'1-1001542',
'1-1001543',
'1-2000598',
'1-2000844',
'1-1001547',
'1-1001653',
'1-1001656',
'1-1001657',
'1-1001895',
'1-1001588',
'1-1001589',
'1-1001590',
'1-1001591',
'1-1001593',
'1-1001594',
'1-1001595',
'1-1001710',
'1-1001241',
'1-1001713',
'1-1001714',
'1-1001715',
'1-1001700',
'1-1000206',
'1-1000808',
'1-1000055',
'1-1000033',
'1-1000744',
'1-1000850',
'1-1000464',
'1-1000353',
'1-1001306',
'1-1001307',
'1-1001308',
'1-1001310',
'1-1001313',
'1-1001314',
'1-1001316',
'1-1001317',
'1-1001032',
'1-2000441',
'1-1001033',
'1-2001004',
'1-1001035',
'1-1001036',
'1-1001037',
'1-1001022',
'1-1001023',
'1-1001024',
'1-1001025',
'1-2000013',
'1-1000848',
'1-1000024',
'1-1000623',
'1-1000496',
'4-4000716',
'1-1000286',
'1-1000373',
'1-1000146',
'1-1000803',
'1-3000751',
'1-1000289',
'1-1000392',
'4-4000742',
'4-4000676',
'4-4000519',
'4-4000738',
'1-1000241',
'1-1000196',
'1-1000572',
'1-1000829',
'1-1000788',
'1-1000884',
'1-1000134',
'1-3000457',
'4-4000530',
'1-1000216',
'1-1000726',
'1-1000889',
'1-2000015',
'1-1000904',
'1-1000907',
'1-1000821',
'1-1000841',
'1-2000590',
'1-1000063',
'1-1000646',
'1-1000827',
'1-1000137',
'1-1000394',
'1-1000866',
'1-1000771',
'4-4000610',
'1-1000861',
'1-1000342',
'1-1000852',
'1-1000585',
'1-1000326',
'1-1000802',
'1-1000735',
'1-1000877',
'1-1001526',
'1-1001527',
'1-1001528',
'1-1001529',
'1-1001530',
'1-1001531',
'1-1001628',
'1-1001659',
'1-2001651',
'1-1001663',
'1-1001664',
'1-1001775',
'1-1001776',
'1-1001778',
'1-1001779',
'1-1001676',
'1-1001783',
'1-1001784',
'1-1001785',
'1-1001443',
'1-1001444',
'1-1001445',
'1-1001718',
'1-1001719',
'1-1001402',
'1-1001403',
'1-1002000',
'1-1002001',
'1-1002003',
'1-1002004',
'1-1002005',
'1-1002009',
'1-1002013',
'1-1002014',
'1-1002015',
'1-1001318',
'1-1001319',
'1-1001321',
'4-4001321',
'1-1001322',
'1-1001323',
'1-1001324',
'1-1001325',
'1-2000444',
'4-4001166',
'1-1001168',
'1-1001221',
'4-4001221',
'1-1001222',
'1-1001223',
'4-4001223',
'1-1001446',
'1-1001447',
'1-1001448',
'1-1001548',
'1-1001549',
'1-1001550',
'1-1001556',
'1-1000828',
'1-1000296',
'1-1000393',
'4-5000498',
'1-1000315',
'1-1000813',
'1-1000871',
'1-1000856',
'1-1000949',
'1-1000712',
'1-1000605',
'1-1000553',
'1-1000825',
'1-1000255',
'1-1000942',
'1-1000940',
'1-1000916',
'1-1000879',
'1-2000359',
'1-1000325',
'1-1000936',
'1-1000240',
'1-1000323',
'1-1000662',
'1-1000396',
'1-1000271',
'1-1000006',
'1-1000536',
'1-1000444',
'1-1000645',
'1-1000939',
'1-1000943',
'1-1000919',
'1-1000870',
'1-1000768',
'1-1000685',
'1-1000465',
'1-1000445',
'4-4000259',
'1-1000462',
'1-1000668',
'1-1000519',
'1-1000430',
'1-1000157',
'1-1000506',
'1-1000667',
'1-1000630',
'1-1000762',
'1-1000411',
'1-1000724',
'1-1000362',
'1-1001697',
'1-2001428',
'1-3000993',
'1-1001630',
'1-1001631',
'1-2001018',
'1-1001632',
'1-1001634',
'1-1001635',
'1-1001637',
'1-1001558',
'1-1001559',
'1-1001665',
'1-1001667',
'1-1001668',
'1-1001669',
'1-1002016',
'1-1001983',
'1-1002019',
'1-1002020',
'1-1002024',
'1-1002026',
'1-1001896',
'1-1001897',
'1-11001893',
'1-1001898',
'1-1001900',
'1-1001901',
'1-3001109',
'4-6001109',
'1-1001224',
'4-4000042',
'4-4000810',
'4-4000934',
'4-4000953',
'4-4000962',
'1-1000881',
'1-1000638',
'1-1000010',
'1-2000243',
'1-1000064',
'1-1000713',
'1-1000782',
'1-2000006',
'1-1000204',
'1-1000268',
'1-2000435',
'1-2000786',
'1-2000543',
'1-1000816',
'1-1000013',
'1-2000498',
'1-1000002',
'1-1000337',
'1-1000427',
'1-1000359',
'1-1000467',
'1-1000621',
'1-1000015',
'1-1000005',
'1-1001670',
'1-1000360',
'1-1000494',
'1-1000913',
'1-1000307',
'1-1000911',
'1-1000947',
'1-1000657',
'1-1000543',
'1-2000148',
'1-1000546',
'1-1000900',
'1-1000679',
'1-1000502',
'1-1000749',
'1-1000285',
'4-4001268',
'1-1001269',
'1-1001270',
'4-4001270',
'1-1001088',
'1-1001089',
'1-1001090',
'1-1001091',
'1-1001154',
'4-5000655',
'1-2001022',
'1-1001156',
'1-1001157',
'1-1001158',
'1-1000303',
'1-1000486',
'1-1000386',
'1-1000338',
'1-1000313',
'1-1000633',
'1-1000673',
'1-1000714',
'1-1000123',
'1-1000611',
'1-2000010',
'1-1000283',
'1-1000186',
'1-1000644',
'1-1000150',
'1-1000530',
'1-1000539',
'1-1000215',
'1-1000628',
'1-3000191',
'1-1000481',
'1-1000418',
'1-1000629',
'1-1001609',
'1-1001610',
'1-1001611',
'1-3000512',
'1-3000621',
'1-3000057',
'1-3001194',
'1-2001718',
'1-1001728',
'1-1001729',
'1-1001617',
'1-1001485',
'1-1001671',
'1-1001672',
'1-1001787',
'1-1001788',
'1-1001155',
'1-1001789',
'1-1001790',
'1-1001791',
'1-1001793',
'1-1001449',
'1-3000491',
'1-1001450',
'1-3001260',
'4-6001260',
'1-1001451',
'1-1001902',
'1-1001904',
'1-1001905',
'1-1001907',
'1-2001821',
'1-1001911',
'1-1001912',
'1-1001913',
'1-1001914',
'1-1001915',
'1-1001916',
'1-1001404',
'1-1001478',
'4-4000517',
'4-4000022',
'4-5000006',
'4-5000243',
'4-5000337',
'4-6000751',
'1-1000556',
'1-1000318',
'1-1000917',
'1-1000854',
'1-1000906',
'1-1000847',
'1-1000951',
'1-1000348',
'1-1000783',
'1-1000707',
'1-1000590',
'1-1000001',
'1-1000019',
'1-1000008',
'1-1000148',
'1-2000057',
'1-1001112',
'1-3000091',
'1-1000344',
'1-1000718',
'1-1000104',
'1-1000416',
'1-1000380',
'1-1000487',
'1-1000094',
'1-1000299',
'1-1000573',
'1-1001143',
'1-1001202',
'1-3001104',
'1-1001203',
'4-4001203',
'4-6001104',
'1-1001204',
'4-4001204',
'1-3000742',
'4-6000742',
'1-1001257',
'1-1001258',
'1-1001260',
'1-1001261',
'4-4001213',
'1-1001214',
'1-1001215',
'1-1001216',
'4-6000289',
'1-1000440',
'1-1000880',
'1-1000428',
'1-3000002',
'1-3000204',
'1-1000497',
'1-1001059',
'1-1001061',
'1-1001062',
'1-1001126',
'1-1001127',
'1-1001128',
'1-1001129',
'1-1001130',
'4-4001130',
'1-1001131',
'4-4001190',
'1-1001191',
'1-1001075',
'4-4001075',
'1-1001076',
'1-1001077',
'1-2001435',
'1-1001508',
'1-1001753',
'1-1001755',
'1-1001756',
'1-1001757',
'1-1001759',
'1-1001731',
'1-1001412',
'4-4001412',
'1-1001113',
'1-1001175',
'1-1001176',
'1-1001178',
'1-2001085',
'1-1001179',
'1-1001180',
'1-1001231',
'1-1001232',
'1-1001233',
'1-1001452',
'4-6001309',
'3-2000077',
'3-2000096',
'3-2000071',
'3-2000085',
'3-2000092',
'3-2000083',
'3-2000098',
'3-2000081',
'3-2000091',
'3-2000095',
'3-2000099',
'3-2000097',
'3-2000090',
'3-2000089',
'1-19083227',
'1-19083228',
'1-19083229',
'1-1001480',
'1-1001486',
'1-1001488',
'1-1001491',
'1-1001492',
'1-1001597',
'1-1001598',
'1-1001599',
'1-1001601',
'1-1001603',
'1-1001720',
'1-1001721',
'1-1001723',
'1-1001048',
'1-1001079',
'1-1000901',
'1-1000789',
'1-1000287',
'1-1000046',
'4-4000374',
'4-4000315',
'4-6000148',
'1-1000249',
'1-1000540',
'1-1000805',
'4-4000808',
'4-4000744',
'4-4000591',
'1-1001192',
'1-1001193',
'1-1001194',
'1-1001195',
'1-1001246',
'1-1001247',
'1-1001248',
'1-1000822',
'1-1000370',
'1-1000042',
'1-1000093',
'1-3000848',
'1-1000433',
'1-1000273',
'1-1000666',
'4-4000534',
'4-4000764',
'1-1000819',
'1-1000923',
'1-1000806',
'1-1000510',
'1-1000602',
'1-1000237',
'1-1000452',
'1-1000242',
'4-4000705',
'1-1000562',
'1-1000811',
'1-1000705',
'1-1000044',
'1-1000874',
'1-1000213',
'4-4000006',
'1-1000568',
'1-1000774',
'1-1000195',
'1-1001414',
'1-1001415',
'1-1001416',
'1-1001418',
'4-4001418',
'1-1001502',
'1-1001504',
'1-1001505',
'1-3000055',
'1-1001760',
'1-1001433',
'1-2000766',
'4-5000766',
'4-5000021',
'1-1001435',
'1-1000023',
'1-1000205',
'1-1000322',
'1-1000456',
'1-1000818',
'4-4000378',
'1-1000266',
'1-1000223',
'1-1000245',
'1-1000429',
'1-1000311',
'1-1000522',
'1-1000482',
'1-1000648',
'1-1000229',
'1-1000279',
'1-1000198',
'1-1000485',
'1-1000282',
'1-1000336',
'1-1000401',
'1-1000058',
'1-1000247',
'1-1000747',
'1-1000329',
'1-1000269',
'1-1000419',
'1-1001234',
'1-1001235',
'1-3000765',
'1-1001049',
'1-1001050',
'1-1001051',
'1-1001052',
'1-1000054',
'4-6001308',
'1-1000248',
'1-1000219',
'1-1000235',
'1-1000846',
'1-1000518',
'1-1000294',
'1-1000812',
'1-3000456',
'1-1000737',
'1-2000008',
'1-2000001',
'1-2000204',
'1-2000489',
'4-4000826',
'4-4000573',
'4-4000303',
'4-4000417',
'4-4000823',
'4-4000850',
'4-4000508',
'4-4000779',
'4-4000412',
'4-4000608',
'4-4000416',
'4-4000502',
'4-5000427',
'4-6000848',
'4-6000464',
'1-2000816',
'1-1000898',
'1-1000379',
'1-2000064',
'1-1000212',
'1-1000068',
'1-1000449',
'1-1000824',
'4-4000772',
'1-1000890',
'1-1000547',
'1-1000559',
'1-1000728',
'1-1000378',
'1-1000711',
'1-1000944',
'4-5000713',
'1-1000550',
'1-1000349',
'1-1000872',
'1-1000838',
'1-1000265',
'1-3000131',
'1-1001509',
'1-1001517',
'1-1001613',
'4-4000351',
'1-1000432',
'1-1000105',
'1-1000604',
'4-4000747',
'1-1000031',
'1-1000634',
'4-4000832',
'4-4000003',
'4-4000776',
'1-1000532',
'1-1000649',
'1-1000569',
'1-1000589',
'1-1000366',
'1-1000509',
'1-1000128',
'1-1000591',
'1-1000420',
'1-1000659',
'1-1000531',
'1-1000797',
'1-1000791',
'1-1000582',
'1-1000736',
'1-1000741',
'1-1000720',
'1-1000717',
'1-3000330',
'1-1001115',
'4-4001115',
'1-1001116',
'1-1001117',
'1-1001118',
'1-1001724',
'1-1002028',
'1-1002029',
'1-1002030',
'1-1002031',
'1-1002036',
'1-1002034',
'1-1001950',
'1-1002042',
'1-1001454',
'1-3000489',
'4-6000489',
'1-3000820',
'1-3000479',
'1-1001455',
'4-4001455',
'1-3000827',
'1-1000351',
'1-1000088',
'1-1000331',
'1-1000434',
'1-1000192',
'1-1000832',
'1-1000776',
'1-1000794',
'1-1000391',
'1-3000562',
'1-1001327',
'4-4001327',
'4-6001307',
'1-1001329',
'1-1001328',
'1-3001307',
'1-1001332',
'1-1001333',
'1-1001334',
'1-1001335',
'1-1000810',
'1-1000959',
'1-1000743',
'1-1000960',
'1-1000119',
'1-1000163',
'1-1000765',
'1-1000130',
'1-1000937',
'1-1000948',
'1-1000408',
'1-1000864',
'1-1000753',
'1-3000289',
'1-1000899',
'1-1000298',
'1-1000189',
'1-1000246',
'1-1000651',
'1-1000734',
'1-1000376',
'1-1000224',
'1-1000406',
'1-1000552',
'1-1000691',
'1-1000277',
'1-1000347',
'1-1000261',
'1-1000339',
'1-1000421',
'1-1000152',
'1-2000005',
'1-1000504',
'1-1000527',
'1-1000320',
'1-1000664',
'1-1000250',
'1-1000352',
'1-1000745',
'1-1000631',
'1-1000606',
'1-1001217',
'1-1001272',
'1-1001273',
'4-4001273',
'1-1001274',
'1-1001275',
'1-1001276',
'1-1001094',
'1-1001095',
'1-1001096',
'1-1001098',
'1-1001159',
'1-1001160',
'1-1001161',
'1-1001162',
'1-1000581',
'1-1001614',
'1-3001328',
'1-1001119',
'1-1001181',
'1-1001183',
'1-1001184',
'4-4001184',
'1-1001185',
'1-1001465',
'1-1001467',
'1-1001468',
'1-1001576',
'1-1001577',
'1-1001579',
'1-1001580',
'1-1001584',
'1-1001585',
'1-1001698',
'1-1001699',
'1-1001956',
'1-1001957',
'1-1001958',
'1-1001959',
'1-1001568',
'1-1001675',
'1-1001666',
'1-1001679',
'1-1001682',
'1-1001683',
'1-1001794',
'1-1001795',
'1-1001796',
'1-1001797',
'1-1001800',
'1-11001139',
'1-11000046',
'1-11001735',
'1-1000781',
'1-1000484',
'1-1000555',
'1-1000321',
'1-1000503',
'1-1000293',
'1-1000635',
'1-1000598',
'1-1000354',
'1-1000826',
'1-1000784',
'1-1001347',
'1-2001328',
'1-2000625',
'1-2001307',
'4-5001307',
'1-2000705',
'1-1000962',
'1-1000979',
'1-1000980',
'1-1000981',
'1-1000982',
'1-1000984',
'4-4000371',
'1-3001918',
'1-3001917',
'1-11001499',
'1-3001931',
'1-1001943',
'1-1001944',
'1-1001945',
'1-1001946',
'1-1001947',
'1-1001456',
'1-1001561',
'1-1001562',
'1-1001563',
'1-1001917',
'1-1001918',
'1-1001919',
'1-1001928',
'1-1001929',
'1-1001931',
'1-1001932',
'1-1001933',
'1-1001934',
'1-2001182',
'1-1001336',
'1-1001337',
'1-1001338',
'4-4001338',
'1-1001339',
'1-1001340',
'1-1001341',
'1-1001345',
'4-4001345',
'4-4000964',
'4-4000967',
'4-4000970',
'4-4000978',
'4-4000981',
'4-4000982',
'1-2000348',
'4-5000543',
'4-5000799',
'1-2000824',
'1-1000389',
'1-1000297',
'1-1000363',
'1-1000642',
'1-1000346',
'1-1000453',
'1-1000448',
'1-1000455',
'1-1000730',
'1-1000151',
'1-1000650',
'1-1000425',
'1-1000862',
'1-1000957',
'1-1000934',
'1-1000920',
'1-1000945',
'1-1000925',
'1-1000927',
'1-1000954',
'1-1000958',
'1-1000953',
'1-1000932',
'1-1000950',
'1-2000782',
'1-3000934',
'1-1000251',
'1-1000405',
'1-1000463',
'1-1000327',
'1-1000472',
'1-1001144',
'1-1001145',
'4-4001146',
'1-2000655',
'1-1001147',
'1-1001148',
'1-2001147',
'1-1001205',
'4-6000007',
'1-1001206',
'1-1001208',
'1-1001262',
'1-2000871',
'4-5000871',
'1-1001163',
'1-1001164',
'1-1000549',
'1-1000952',
'1-1000891',
'1-1000875',
'1-1000764',
'1-1001352',
'1-1001353',
'1-1001354',
'1-2001196',
'4-5001196',
'1-1001357',
'1-1001363',
'1-1001237',
'1-3000392',
'1-1001238',
'4-4001238',
'1-1001053',
'1-3000056',
'1-3000564',
'1-1001056',
'1-2000799',
'1-1000305');

update temp_d01_v_3 d01 
set d01.estadooperacion='NV'
where d01.numcuenta in ('1-1000371',
'1-1000490',
'1-1000511',
'1-1000592',
'1-1000610',
'1-1000626',
'1-1000682',
'1-1000715',
'1-1000740',
'1-1000757',
'1-1000777',
'1-1000836',
'1-1001960',
'1-1001961',
'1-1001962',
'1-11001901',
'1-1001963',
'1-1001964',
'1-1001966',
'1-1001968',
'1-1001969',
'1-1001970',
'1-11001916',
'1-1001973',
'1-1001971',
'1-1001977',
'1-11001277',
'1-11000055',
'1-11000296',
'1-1001942',
'1-11001843',
'1-11001922',
'1-11001939',
'1-1001921',
'1-1001951',
'1-1001953',
'1-1001831',
'1-1001834',
'1-1001836',
'1-1001837',
'1-1001838',
'1-11001681',
'1-11001248',
'1-1001840',
'1-1001841',
'1-1001842',
'1-1001843',
'1-1001844',
'1-1001935',
'1-1001936',
'1-1001937',
'1-1001938',
'1-1001939',
'1-1001940',
'1-3001929',
'1-3001925',
'1-1001941',
'1-1001726',
'1-3001143',
'1-1001727',
'1-3001663',
'1-1001406',
'1-1001407',
'1-1001408',
'4-5000824',
'1-2000254',
'1-2000845',
'1-1000987',
'1-1000988',
'1-1000992',
'1-1000993',
'1-1000994',
'1-1000995',
'1-1000996',
'1-1000997',
'1-1000998',
'1-1000999',
'1-1001000',
'1-2000034',
'1-1000941',
'1-1000571',
'1-1000426',
'1-1000830',
'1-1000807',
'1-1000003',
'1-1000842',
'1-1000243',
'4-4001248',
'1-1001249',
'1-1001250',
'1-1001065',
'1-1001066',
'1-2001045',
'1-1001067',
'1-1001132',
'4-4001132',
'1-1001133',
'1-1001263',
'1-1001264',
'4-4001264',
'1-1001265',
'1-1001266',
'1-1001080',
'4-4000737',
'4-5000013',
'1-1000201',
'4-4000604',
'4-4000854',
'4-4000775',
'4-4000818',
'1-1000596',
'1-1000908',
'1-1000374',
'1-1000773',
'1-1000883',
'1-1000738',
'1-1000647',
'4-4000704',
'4-4000531',
'1-3001517',
'1-3001533',
'1-1001615',
'1-1001616',
'1-1001618',
'1-1001733',
'1-1001732',
'1-1001736',
'1-1001737',
'1-1001923',
'1-1001924',
'1-1001925',
'1-1001926',
'1-1001927',
'1-1001378',
'1-1001379',
'1-1001366',
'1-1001367',
'1-1001368',
'1-1001369',
'1-3001196',
'1-2001109',
'4-5001109',
'1-1001348',
'1-1001349',
'1-1001350',
'1-1001351',
'1-1001001',
'4-4000995',
'1-1001003',
'1-1001004',
'1-1000849',
'1-1000867',
'1-1000933',
'1-1000963',
'1-1000964',
'1-1000965',
'1-1000966',
'1-1000968',
'1-1000969',
'1-1000970',
'1-1000971',
'1-1000972',
'1-1000973',
'1-1000974',
'1-1000975',
'1-1000978',
'4-4000322',
'1-1001851',
'1-1001853',
'1-1001855',
'1-1001859',
'1-1001860',
'1-1001861',
'1-1001862',
'1-1001863',
'1-1001864',
'1-1001867',
'1-1001868',
'1-1001870',
'1-1000515',
'1-1000480',
'1-1000043',
'1-1000030',
'1-1000332',
'1-1000769',
'1-1000588',
'1-1000887',
'1-1000306',
'1-1000542',
'1-1000335',
'1-1000655',
'1-1000624',
'1-1000804',
'1-1000561',
'1-1000304',
'1-1000563',
'1-1000310',
'1-1000637',
'1-1000228',
'1-1000244',
'1-1000725',
'1-1001845',
'1-1001846',
'1-1001847',
'1-1001848',
'1-1001849',
'1-2001502',
'1-1001850',
'1-1001384',
'4-4001384',
'1-1001386',
'1-1001390',
'1-1001391',
'1-1001393',
'1-1001463',
'1-1001464',
'1-1001410',
'1-1001411',
'1-1001493',
'1-3000401',
'1-1001494',
'1-1001495',
'1-1001497',
'1-1001498',
'1-1001499',
'1-1001500',
'1-1001501',
'1-1001604',
'1-1001608',
'1-1001564',
'1-1001873',
'1-3001182',
'1-1001382',
'1-1001383',
'1-1001459',
'4-4001459',
'1-1001286',
'4-4001286',
'1-1001287',
'1-2000424',
'1-1001288',
'1-2001263',
'1-1001290',
'4-4001290',
'1-1001291',
'1-1001293',
'1-1001295',
'1-1001297',
'1-1001008',
'1-1001011',
'1-1001012',
'1-2000946',
'1-2000903',
'4-5000903',
'1-1001014',
'1-3000944',
'1-2000948',
'1-1001015',
'1-1001016',
'1-1001017',
'1-1001018',
'1-1001019',
'1-1001020',
'1-1000752',
'1-1000710',
'1-1000706',
'1-11001869',
'1-1001874',
'1-1001875',
'1-1001701',
'1-1001702',
'1-1001704',
'1-1001706',
'1-1001707',
'1-1001709',
'1-1001394',
'1-1001395',
'1-1001396',
'1-1001398',
'1-1001399',
'1-1001298',
'1-1001567',
'4-4000652',
'4-4000544',
'4-4000596',
'1-1000397',
'1-1000447',
'1-1000365',
'1-1000815',
'1-1000885',
'1-1000025',
'1-1000221',
'4-4000509',
'4-4000353',
'4-4000565',
'4-4000046',
'1-1000653',
'1-1000473',
'1-1000052',
'1-1000704',
'1-1000709',
'1-1001104',
'1-1001105',
'1-1001107',
'1-1001108',
'1-1001134',
'1-1001135',
'1-1001136',
'1-1001137',
'1-2000842',
'1-1001196',
'1-1001197',
'1-1001198',
'1-1000785',
'1-2000467',
'1-1000431',
'1-2000427',
'1-1000375',
'1-1000863',
'1-1000174',
'1-1000022',
'1-1000512',
'1-1000896',
'1-1001109',
'1-1001170',
'1-1001171',
'1-1001172',
'1-1001173',
'1-1001174',
'1-1001225',
'1-1001226',
'1-2000988',
'1-1001739',
'1-1001740',
'1-1001420',
'1-1001299',
'1-1001300',
'1-1001302',
'1-1001303',
'1-1001304',
'1-1001305',
'1-2001126',
'1-1001218',
'1-1001219',
'1-1001220',
'4-4001220',
'1-3000734',
'1-3000988',
'1-1001277',
'1-1001278',
'1-1000778',
'1-1000750',
'1-1000698',
'1-1000654',
'1-1000640',
'1-1000681',
'1-1000661',
'1-1000584',
'1-1000622',
'1-1000665',
'1-1000575',
'1-1000614',
'1-1000577',
'1-1000586',
'1-1000617',
'1-1000580',
'1-1000618',
'1-1000680',
'1-1000517',
'1-1000652',
'1-1000538',
'1-1000529',
'1-1000535',
'1-1000620',
'1-1000377',
'1-1000132',
'1-1000491',
'1-1001400',
'1-1001469',
'1-1001470',
'1-1001473',
'1-1001474',
'1-1001475',
'1-1001477',
'1-1001978',
'1-1001979',
'1-3000729',
'1-1001227',
'1-1001228',
'1-1001283',
'1-1001284',
'1-6901044',
'1-6891046',
'1-1000632',
'1-1000092',
'1-1000131',
'1-1000855',
'1-3000845',
'1-1000857',
'1-2000621',
'1-1000100',
'1-1000893',
'1-1000886',
'1-1000694',
'1-3000766',
'1-1000565',
'1-1000202',
'4-4000698',
'1-3000148',
'1-1000156',
'1-1000676',
'1-3000424',
'1-1000703',
'4-4000773',
'1-1000674',
'1-1000688',
'1-3000464',
'4-4000642',
'1-1000009',
'1-1000029',
'1-1000382',
'1-11000242',
'1-1001810',
'1-1001735',
'1-1001655',
'1-1001555',
'1-687915',
'1-692916',
'1-793918',
'1-253234',
'1-14872344',
'1-17033548',
'1-15723563',
'1-8143181',
'1-18993213',
'1-4023214',
'1-19033215',
'1-19083226',
'1-11001264',
'1-11001189',
'1-11001143',
'1-1001802',
'1-1001803',
'1-1001804',
'1-1001805',
'1-1001421',
'1-1001423',
'1-1001519',
'1-1001520',
'1-1001522',
'1-1001524',
'1-1001619',
'1-3001405',
'1-1001621',
'1-1001622',
'1-1001980',
'1-1001981',
'1-1001985',
'1-1001986',
'1-1001279',
'4-4001279',
'1-1001281',
'4-4001281',
'4-4001098',
'1-1001099',
'1-1001100',
'1-1001102',
'4-4001102',
'4-4001164',
'1-1001165',
'1-1001166',
'4-4000692',
'1-1000330',
'1-1000897',
'1-1000892',
'1-1000798',
'1-1000756',
'1-1000319',
'1-1000199',
'1-1000208',
'1-1000324',
'1-1000658',
'1-1000141',
'1-1000699',
'1-1000833',
'1-1000500',
'1-1000663',
'1-1000787',
'1-1000284',
'1-1001121',
'1-1001122',
'1-1001123',
'1-1001124',
'1-1001125',
'1-1001186',
'1-1001188',
'1-1001189',
'1-3000033',
'4-6000033',
'1-1001190',
'1-1001253',
'1-1001987',
'1-1001988',
'1-1001989',
'1-1001990',
'1-1001991',
'1-13123269',
'1-15813755',
'1-18543760',
'1-19083230',
'1-1001952',
'1-1001993',
'1-1002017',
'1-1002018',
'1-1001405',
'1-2001029',
'1-11001526',
'1-1001920',
'1-1001922',
'1-1000014',
'4-4000092',
'4-4000908',
'1-1000340',
'1-1000823',
'1-1000161',
'1-1000475',
'1-1000702',
'1-1000424',
'1-1000843',
'1-2000002',
'1-1000328',
'1-3000001',
'4-4000925',
'1-1000613',
'4-4000919',
'4-4000879',
'1-1000594',
'1-1000603',
'1-1000599',
'1-1000441',
'1-1000627',
'1-1000020',
'1-1000471',
'1-1000845',
'1-1000924',
'1-1000259',
'1-1000435',
'1-1000263',
'1-1000844',
'1-1000007',
'1-1000544',
'1-1000770',
'4-4000702',
'1-1000809',
'1-1000695',
'1-1001533',
'1-1001537',
'1-1001453',
'1-1001538',
'1-1001539',
'1-1001540',
'1-1001638',
'1-1001640',
'1-1001808',
'1-1001813',
'1-1001816',
'1-1001817',
'1-1001818',
'1-1001819',
'1-11001529',
'1-1001825',
'1-1001826',
'1-1001828',
'1-1001460',
'1-2001379',
'1-3001212',
'1-1001992',
'1-1001994',
'1-1001995',
'1-1001996',
'1-1001997',
'1-1001998',
'1-1001876',
'1-1001877',
'1-1001878',
'1-1000461',
'1-1000792',
'1-1000404',
'1-1000149',
'1-1000136',
'1-1000258',
'1-1000955',
'1-1000921',
'1-1001376',
'1-1001039',
'1-3000211',
'1-1001043',
'1-1001045',
'1-1001110',
'4-4001110',
'4-4001351',
'1-1001358',
'4-4001358',
'1-1001641',
'1-1001644',
'1-1001646',
'1-1001647',
'1-1001649',
'1-1001651',
'1-1001761',
'1-1001762',
'1-1001763',
'1-1001765',
'1-1001766',
'1-1001770',
'1-1001771',
'1-1001772',
'1-1001773',
'1-1001438',
'1-1001879',
'1-1001880',
'1-1001881',
'1-1001882',
'1-1001883',
'1-1001884',
'1-11001875',
'1-1001885',
'1-1000775',
'1-1000300',
'1-1000545',
'1-1000197',
'4-4000932',
'1-1000915',
'1-1000820',
'1-1000142',
'1-1001280',
'1-1001006',
'1-2001006',
'1-1001360',
'1-1001029',
'1-2000127',
'1-1000129',
'1-1000291',
'1-1000489',
'1-2000922',
'1-1000355',
'1-1000127',
'1-3000195',
'1-2000291',
'1-1000564',
'1-2000268',
'1-1000708',
'1-2000129',
'1-3000129',
'1-1000922',
'1-1000831',
'1-1000727',
'1-1000779',
'1-1000795',
'1-1000865',
'1-1000729',
'1-1000173',
'1-2000337',
'1-1000578',
'1-1000230',
'1-1000111',
'1-1000209',
'1-1000498',
'1-1000761',
'1-1000101',
'1-1001625',
'1-1001626',
'1-1001627',
'1-1001744',
'1-1001749',
'1-2001731',
'1-1001750',
'1-1001887',
'1-1001890',
'1-1001891',
'1-1001892',
'1-1001893',
'1-1001894',
'1-1000748',
'1-1000483',
'1-1000158',
'1-1000766',
'1-1000686',
'1-1000742',
'1-1000641',
'1-1000583',
'4-4000419',
'1-1000759',
'1-1000767',
'1-1000570',
'1-1000763',
'1-1000387',
'1-1000281',
'1-1000021',
'1-1000514',
'1-1000270',
'1-1000860',
'1-1000660',
'1-1000457',
'1-1000534',
'1-1000295',
'1-1000560',
'1-1000361',
'1-1000541',
'1-1001359',
'1-1001361',
'1-1001362',
'1-1001372',
'1-1001373',
'4-4001373',
'1-1001374',
'1-1001111',
'1-1001027',
'4-4001027',
'1-3000420',
'4-6000420',
'1-1001028',
'1-1001030',
'1-2001212',
'1-1001439',
'1-1001441',
'1-1001442',
'1-2001405',
'1-2000713',
'1-1000356',
'1-1000417',
'1-1000233',
'1-1000399',
'1-1000476',
'1-1000684',
'1-1000078',
'1-1000409',
'1-1000751',
'1-1000786',
'1-1000772',
'1-1000903',
'1-1000888',
'1-1001083',
'1-1001085',
'1-1001086',
'1-1001087',
'1-1001149',
'1-1001150',
'4-4001150',
'1-1001151',
'1-1001152',
'1-1001153',
'1-1001210',
'1-1001211',
'1-1001209',
'1-1000625',
'1-1000525',
'1-1000053',
'1-1000801',
'1-1000057',
'1-1000929',
'1-1001199',
'1-1001251',
'1-1001462',
'1-3000871',
'1-1001571',
'1-1001489',
'1-1001573',
'1-1001751',
'1-1001752',
'1-1001427',
'4-4001427',
'1-1001428',
'1-1001431',
'1-1001525',
'42559',
'42561',
'42563',
'42566',
'42567',
'42568',
'42571',
'42554',
'42552');*/

update temp_d01_v_3 d01 
set d01.estadooperacion='NV'
where d01.numcuenta in ('42756',
'42884',
'42891',
'42638',
'42726',
'42656',
'42732',
'42749',
'42787',
'42596',
'42601',
'42646',
'43134',
'43505',
'43499',
'43250',
'43276',
'42805',
'42806',
'43390',
'43388',
'42849',
'43379',
'43455',
'43004',
'42640',
'43248',
'43303',
'42678',
'42733',
'43205',
'43222',
'42728',
'42824',
'42892',
'43272',
'42633',
'43256',
'43364',
'42580',
'43000',
'43076',
'42667',
'42668',
'43158',
'42971',
'43292',
'43311');

update temp_d01_v_3 d01 
set d01.tipoidentificacion='F'
where d01.numcuenta in ('1-70324','41806');       
     ----------------------------    
-----------PEDIDO YADIRA NOBLECILLA 05-05-2021
update temp_d01_v_3 d01 
set d01.estadooperacion='NV'
where d01.numcuenta in ('43691',
'43773',
'44065',
'43877',
'43713',
'44183',
'43551',
'44035',
'43566',
'43791',
'43887',
'43948',
'43855',
'43557',
'43729',
'43763',
'44188',
'44127',
'44442',
'43728',
'44385',
'44320',
'44181',
'43758',
'44006',
'43975',
'43542',
'43586',
'43701',
'44398',
'43953',
'43982',
'43986',
'43864',
'43956',
'44177',
'43570',
'44178',
'44179',
'43914',
'44392',
'43588',
'43676',
'44137',
'43983',
'44035',
'43948',
'43855',
'43887',
'44127',
'44442',
'43728',
'43557',
'43729',
'43763',
'44188',
'44385',
'44320',
'44181',
'43758',
'43713',
'44183',
'43953',
'43982',
'43986',
'43570',
'44178',
'44179',
'43588',
'43914',
'44392',
'43676',
'43691',
'43773',
'44065',
'43877',
'43551',
'43566',
'43791',
'44137',
'43983',
'44006',
'43975',
'43864',
'43956',
'43542',
'43586',
'43701',
'44177',
'44398');

update temp_d01_v_3 d01 
set d01.estadooperacion='RV'
where d01.numcuenta in ('42667',
'42668',
'43311',
'43000',
'42596',
'42601',
'42884',
'42891',
'43455',
'42638',
'42726',
'42756',
'43134',
'43505',
'43499',
'42646',
'43250',
'43276',
'42805',
'42806',
'42849',
'42640',
'43390',
'43303',
'42733',
'42678',
'43205',
'43222',
'42824',
'42728',
'43388',
'43272',
'42633',
'43256',
'42656',
'43364',
'42749',
'42787',
'43076');

update temp_d01_v_3 d01 
set d01.estadooperacion='VG'
where d01.numcuenta in ('43076',
'42756',
'43364',
'42596',
'42824',
'43303',
'42728',
'43390',
'42749',
'43505',
'43455',
'42656',
'42726',
'43222',
'42640',
'43311',
'43000',
'43388',
'43134',
'42633',
'43205',
'43272',
'43499',
'42667',
'42668',
'42678',
'42805',
'43276',
'42806',
'42884',
'42787',
'42849',
'43256',
'42601',
'42891',
'42638',
'42733',
'42646',
'43250');

--------------PEDIDO YADIRA NOBLECILLA 08/06/2021
update temp_d01_v_3 d01 
set d01.estadooperacion='NV'
where d01.numcuenta in
('44500',
'44502',
'44528',
'44550',
'44553',
'44558',
'44578',
'44583',
'44593',
'44632',
'44633',
'44664',
'44666',
'44667',
'44668',
'44698',
'44715',
'44727',
'44728',
'44730',
'44733',
'44775',
'44779',
'44798',
'44821',
'44822',
'44834',
'44848',
'44912',
'44914',
'44923',
'45009',
'45020',
'45046',
'45047',
'45052',
'45133',
'45186',
'45191',
'45220',
'45229',
'45325',
'45345',
'45395',
'45406',
'45430',
'45474');

update temp_d01_v_3 d01 
set d01.estadooperacion='VG'
where d01.numcuenta in ('43557',
'43570',
'43588',
'43676',
'43691',
'43701',
'43713',
'43729',
'43758',
'43763',
'43773',
'43791',
'43855',
'43864',
'43887',
'43914',
'43953',
'43956',
'43975',
'43986',
'44006',
'44035',
'44065',
'44137',
'44177',
'44178',
'44179',
'44183',
'44188',
'44320',
'44385',
'44392',
'44398',
'44442',
'44181');

update temp_d01_v_3 d01 
set D01.PAISNACIMIENTO=''
where d01.numcuenta='1-19085989';

-----------------PEDIDO YADIRA NOBLECILLA 06/07/2021
update temp_d01_v_3 d01 
set d01.estadooperacion='NV'
where d01.numcuenta in ('45520',
'45523',
'45531',
'45542',
'45560',
'45561',
'45564',
'45569',
'45570',
'45573',
'45575',
'45578',
'45580',
'45584',
'45595',
'45617',
'45647',
'45648',
'45667',
'45676',
'45699',
'45718',
'45720',
'45749',
'45818',
'45830',
'45841',
'45867',
'45883',
'45996',
'46150',
'46193',
'46207',
'46251',
'46341',
'46382',
'46412',
'46415',
'46420',
'46439',
'46457',
'46514',
'46542',
'46544');

update temp_d01_v_3 d01 
set d01.estadooperacion='VG'
where d01.numcuenta in ('44500',
'44528',
'44550',
'44553',
'44558',
'44578',
'44583',
'44664',
'44668',
'44698',
'44715',
'44727',
'44730',
'44775',
'44779',
'44798',
'44821',
'44822',
'44848',
'44912',
'44914',
'44923',
'45009',
'45046',
'45047',
'45052',
'45133',
'45186',
'45191',
'45325',
'45345',
'45395',
'45474');


-----------------PEDIDO YADIRA NOBLECILLA 05/08/2021
update temp_d01_v_3 d01 
set d01.estadooperacion='NV'
where d01.numcuenta in ('46805',
'46759',
'46877',
'47510',
'47481',
'47272',
'46636',
'46616',
'47194',
'46730',
'46615',
'47092',
'46862',
'46564',
'46604',
'46669',
'46594',
'46655',
'47088',
'46699',
'46711',
'46738',
'47442',
'47141',
'46598',
'47081',
'47142',
'46633',
'47083',
'46767',
'46981',
'46579',
'46576',
'46586',
'46950',
'47417',
'46593',
'46770',
'46905',
'46812',
'46911',
'47439');

update temp_d01_v_3 d01 
set d01.estadooperacion='VG'
where d01.numcuenta in ('45667',
'45569',
'45578',
'45830',
'45883',
'45542',
'45647',
'46251',
'46415',
'46341',
'45570',
'46207',
'46544',
'45575',
'45996',
'46439',
'45595',
'45720',
'46382',
'45531',
'46542',
'45699',
'46193',
'46420',
'45573',
'45520',
'45648',
'45617',
'46457',
'46514',
'45818',
'45841',
'45676',
'45749',
'46150',
'45718',
'45867',
'45564',
'45584');

----------------------------------06 Septiembre------------------------------------

update temp_d01_v_3 d01 
set d01.estadooperacion='NV'
where d01.numcuenta in ('48055',
'47672',
'47673',
'47858',
'47978',
'47991',
'48060',
'48062',
'47993',
'47593',
'47627',
'47628',
'47721',
'47906',
'47995',
'47679',
'47783',
'47973',
'47860',
'47636',
'47809',
'47920',
'47998',
'47594',
'47660',
'48129',
'48225',
'48226',
'48326',
'48233',
'47675',
'47812',
'48266',
'47625',
'48066',
'48487',
'47922',
'48209',
'48440',
'47678',
'47994',
'48012',
'48239');

update temp_d01_v_3 d01 
set d01.estadooperacion='VG'
where d01.numcuenta in ('47481',
'46616',
'46564',
'47442',
'46636',
'46598',
'46730',
'46604',
'47081',
'47142',
'46862',
'46805',
'46633',
'47083',
'46950',
'47417',
'46767',
'46905',
'46981',
'47439',
'46759',
'46877',
'47510',
'46669',
'47272',
'46594',
'46655',
'47194',
'46615',
'46579',
'46586',
'46911',
'46711',
'46738');

-------------------------11 octubre 2021 ------------------------------
update temp_d01_v_3 d01 
set d01.estadooperacion='NV'
where d01.numcuenta in ('48883','48561','49486','48527','48826','48816','48878','49264','48584','48626','48541','48542','48536','48635','48530','48951','48533','49388','48739','48778','49302','48690','49369','48520',
'48595','49092','48501','48568','49226','49346','48515','48910','48539','48538','48600','48760','48763','48779','48793','48975','49064','48624','48753','48754','49120','48919','49438','49477','48598','48570','48657');


update temp_d01_v_3 d01 
set d01.estadooperacion='RV'
where d01.numcuenta in ('47860','47636','47809','47920','47858','47978','47991','48055','47993','47906','47679','47721','47675','48326','47625','48066','47922','47678',
'47994','48012','48233','48239','47672','48266','48060','48062','48487','47593','47627','47628','47973','47995','47660','48129','48440','47998','48225','48226');

update temp_d01_v_3 d01 
set d01.estadooperacion='VG'
where d01.numcuenta in ('47860','47636','47809','47920','47858','47978','47991','48055','47993','47906','47679','47721','47998','48440','48225','48226','47675','47625',
'48066','48326','47922','47678','47994','48012','47672','48233','48239','48266','48060','48062','47593','47627','47628','48487','47973','47995','47660','48129');

-------------------------9 noviembre 2021 ------------------------------
update temp_d01_v_3 d01 set d01.estadooperacion='VG'
          where d01.tipocuenta='P' and
          d01.estadooperacion='NV' 
          and d01.numcuenta in ('48520','48595','49092','48527','48826','48501','48568','49226','49346','48515','48910','49438','49477','48598','48538','48600','48561','49486','48878','49264','48760','48584',
        '48763','48626','48541','48542','48779','48793','48975','49064','48624','48635','48530','48951','48753','48754','48919','48739','48778','49302','48570','48657','48883','49369','48816','49388','48690');
        
        
update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where d01.tipocuenta='P' and
          d01.estadooperacion='RV' 
          and d01.numcuenta in ('49685','50271','49884','50225','49558','49758','49765','50372','49696','49649','49766','49831','49773','49909','49865','49797','49549','49713','49548','50092',
            '49726','50305','49888','49552','49658','49643','49920','49590','49636','49619','49899','50340','49830','49977','50057','49606','49585','49965');


-------------------------7 diciembre 2021 ------------------------------

update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where
           d01.tipocuenta='P' and
          d01.estadooperacion='RV' 
          and d01.numcuenta in ('51199','50909','50910','50554','50737','50697','51201','51204','51330','50710','51010','50397','51205','50714','51368','51397','50976','51023','50647','51097','51131',
            '51206','51235','51059','50655','51166','51167','50557','51412','51186','50711','50792','50837','51211','50689','50446','50453','50564','51227','50906','50749','50403','50918');

------------------------------------------------------------------------------   


 
    --COMMIT; 
        --BORRA LA ESTRUCTURA_ANTERIOR
        DELETE FROM seps_historico_d01_v_3
        WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_fechaFinal
        AND ENVIADO_SEPS='N';

        insert into seps_historico_d01_v_3
        SELECT Pd_fechaInicial, Pd_fechaFinal, 
        d.tipoidentificacion,d.identificacion,d.paisnacimiento,CODIDENTIFICACION,TIPOCUENTA,BANDAMADURACION,
        d.estadooperacion,d.numcuenta,d.provincia,d.canton,d.parroquia,d.saldoinicial,d.valoringresos,
        d.valoregresos,d.saldo,d.interesesporpagar,d.tasainteres,d.numeroingresos,d.numeroegresos,
        d.fechaulttransaccion,d.fechaemision,d.fechavencimiento,d.plazo, d.codigooficina,d.tipodeposito,
        d.estadocuenta,d.fechacierrecuenta,d.causalcierre,d.tarjetadebito,d.codigo_producto,d.codigo_act_financiera,
        d.cuen_numero_cuenta,d.codigo_socio,
        'N', SYSDATE,to_number(to_char(Pd_fechaFinal,'mm')), to_number(to_char(Pd_fechaFinal,'yyyy')),d.codigo_sucursal
        FROM TEMP_D01_V_3 D;
        COMMIT;

       
       --AGREGADO 14 01 22 POR VICTOR CACERES SOLICITADO VIA EMAIL POR ADRIANA PINOS
       update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where
          d01.tipocuenta='P' and
          d01.estadooperacion='RV' 
          and d01.numcuenta in ('51497','51591','51729','51446','51891','51686','52501','51481','52146','51578','51677','51822','51546','52310','51543','51459','51491','51568','52303','51443','52027','51775','52022','52060','51866','51899','52107','51542','51735','51530','52354','52003','52446','51794','52255','51558','51906','52133','52289','52007','51512');

/*  EXCEPTION
  WHEN OTHERS THEN
    Pv_Error:=('Error General '||SQLERRM);
    rollback;
    
    
    
*/
         --AGREGADO 04 02 22 POR VICTOR CACERES SOLICITADO VIA EMAIL POR ADRIANA PINOS
         update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where
          d01.tipocuenta='P' and
          d01.estadooperacion='RV' 
          and d01.numcuenta in ('52899','52587','52690','52999','53016','52621','52802','53162','53333','53388','52657','52569','52785','53202','53668','52927','52640','52710','52546','53175','53320','53212','52760','52763','53325','53169','53512','53168','53098','52535','52857','52593','52627','52629','52630','53284','53634','52843','53182','53281','52663','52659','53551','52842','52977','53638','53258','52988','52591','52595','52682','52779','52737','52750','52788','53321','53318','53356','53357');

         ----------------------------- AGREGADO POR ADRIANA PINOS FECHA 07/MAR/2022 SOLICITA ERIKA BUESTÁN----------------
		 update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where
          d01.tipocuenta='P' and
          d01.estadooperacion='RV' 
          and d01.numcuenta in ('54147','53978','54579','54202','54278','53693','53715','54205','53876','54204','54330','53919','54072','54070','54391','54381','53688','53710','54603','54217','53872','54099','54247','53871','54590','54198','54422','54378','53967','54073','54260','53990','54188','54731','53739','54040','54162','54400','53755','54629','54696','53979','53837','53725','54667','54520','54112','54734','54327','53761','54396','53696','54237');

         
         update temp_d01_v_3 d01 
		set d01.tipoidentificacion='F'
		where d01.numcuenta in ('54073');  
         -----------------------------------------------AGREGADO POR ADRIANA PINOS FECHA 07/04/2022 SOLICITA ERIKA BUESTAN----------------------------
         
	 	update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where
          d01.tipocuenta='P' and
          d01.estadooperacion='RV' 
          and d01.numcuenta in ( '54809','55354','55297','54936','54878','55282','55733','55071','54914','55527','55616','54741','55389','55718','54810','54918','55534','54977','54745','54935','54785','55930','55734','55332','54771','55114','55796','55032','55526','55014','55909','54930','55423','55033','55712','55567','55737','55079','54789','54761','55120','55393','55524','54827','54963','54881','54767','54987','54791','54779','55078','55925','54877','54835','55016','55368','55936','55547' );

	    update temp_d01_v_3 d01 set d01.estadocuenta='1', d01.fechacierrecuenta= null , CAUSALCIERRE=NULL
		WHERE d01.numcuenta in ('14-44','14-51','14-50','14-49');
	  -----------------------------------------------AGREGADO POR ADRIANA PINOS FECHA 05/05/2022 SOLICITA ERIKA BUESTAN----------------------------
        
	update temp_d01_v_3 d01 set provincia='17' , canton='01' , parroquia='30' where identificacion ='1707776421'; 
	update temp_d01_v_3 d01 set provincia='01' , canton='01' , parroquia='51' where identificacion  in ('0101596591','0104498621','0106494370' ); 
	update temp_d01_v_3 d01 set provincia='01' , canton='01' , parroquia='53' where identificacion  in ('010165548');
	update temp_d01_v_3 d01 set provincia='01' , canton='02' , parroquia='50' where identificacion  in ('0105171409', '0701344632');
	update temp_d01_v_3 d01 set provincia='01' , canton='01' , parroquia='63' where identificacion  in ('0105257588');
	update temp_d01_v_3 d01 set provincia='01' , canton='01' , parroquia='11' where identificacion  in ('0105909071');
	update temp_d01_v_3 d01 set provincia='09' , canton='01' , parroquia='03' where identificacion  in ('0906306014');
	update temp_d01_v_3 d01 set provincia='13' , canton='03' , parroquia='01' where identificacion  in ('0950619106');
	update temp_d01_v_3 d01 set provincia='09' , canton='01' , parroquia='15' where identificacion  in ('0960945400');
	update temp_d01_v_3 d01 set provincia='18' , canton='01' , parroquia='07' where identificacion  in ('1801666858');
	update temp_d01_v_3 d01 set provincia='01' , canton='01' , parroquia='53' where identificacion  in ('0101655488');
	
 update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where
          d01.tipocuenta='P' and
          d01.estadooperacion='RV' 
          and d01.numcuenta in ( '56353','56292','56284','56545','56698','56392','56451','56542','56557','56561','57197','57203','56723','56621','56193','56767','56778','56325','56269','56153','56089','56114','56311','56186','56185','56029','56058','56090','56154','56245','56763','56971','56333','56620','57107','57294','56039','56043','56307' );

--Estimado Victor buenos días, por favor su apoyo agregando los Scripts que contiene el archivo adjunto en el paquete PK_ESTRUCTURA_SEPS.P_D01_V_3 
         -- fecha 06062022 
         -- from angel Puzhi
         --VC
         
   update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where
          d01.tipocuenta='P' and
          d01.estadooperacion='RV' 
          and d01.numcuenta in (
            '57442',
            '58062',
            '58163',
'58432',
'57441',
'58376',
'57887',
'57313',
'57365',
'57528',
'57602',
'58430',
'57898',
'57607',
'57751',
'57564',
'58194',
'58253',
'57414',
'57659',
'57712',
'57325',
'57911',
'58205',
'58120',
'57576',
'58240',
'57640');

update temp_d01_v_3 d01 
set d01.tipoidentificacion='F'
where d01.numcuenta in ('1-60547');       
         
update temp_d01_v_3 set estadooperacion='NV'
where
         tipocuenta='P' and
          estadooperacion='RV' 
          AND NUMCUENTA IN (
'59406',
'59543',
'58724',
'59222',
'58843',
'59652',
'58695',
'58563',
'58977',
'59175',
'59530',
'58888',
'58863',
'59262',
'59071',
'58684',
'58726',
'59007',
'58881',
'58839',
'58639',
'58942',
'59313',
'59300',
'59228',
'58513',
'58935',
'59526',
'58534',
'58851',
'58852',
'59009',
'59128',
'59461',
'58956',
'59331',
'59671',
'58672');


--actualización es necesario AGREGAR un update en el paquete PK_ESTRUCTURA_SEPS.P_D01_V_3 y se solicita generar la D01 nuevamente.
update temp_d01_v_3 d01 set provincia=05 , canton=01 , parroquia=03 where identificacion ='0503854812'; 
update temp_d01_v_3 d01 set provincia=05 , canton=01 , parroquia=03 where identificacion ='0502343288'; 
update temp_d01_v_3 d01 set provincia=18 , canton=01 , parroquia=55 where identificacion  in ('1716383979');
update temp_d01_v_3 d01 set provincia=05 , canton=01 , parroquia=04 where identificacion  in ('0504449356');
update temp_d01_v_3 d01 set provincia=05 , canton=01 , parroquia=51 where identificacion  in ('0503434839');
update temp_d01_v_3 d01 set provincia=18 , canton=01 , parroquia=55 where identificacion  in ('1716383979');
update temp_d01_v_3 d01 set provincia=05 , canton=01 , parroquia=04 where identificacion  in ('0550447247');

UPDATE temp_d01_v_3 SET PROVINCIA = '05' , CANTON= '01' , PARROQUIA = '03' WHERE IDENTIFICACION = '0503854812';
UPDATE temp_d01_v_3 SET CANTON= '01' WHERE IDENTIFICACION = '1716383979';
UPDATE temp_d01_v_3 SET PROVINCIA = '05' , CANTON= '01' , PARROQUIA = '03' WHERE IDENTIFICACION = '0502343288';
UPDATE temp_d01_v_3 SET PROVINCIA = '05' , CANTON= '01' , PARROQUIA = '04' WHERE IDENTIFICACION = '0504449356';
UPDATE temp_d01_v_3 SET PROVINCIA = '05' , CANTON= '01' , PARROQUIA = '51' WHERE IDENTIFICACION = '0503434839';
UPDATE temp_d01_v_3 SET CANTON= '01' WHERE IDENTIFICACION = '1716383979';
UPDATE temp_d01_v_3 SET PROVINCIA = '05' , CANTON= '01' , PARROQUIA = '04' WHERE IDENTIFICACION = '0550447247';

update temp_d01_v_3 d01 set d01.estadooperacion='NV'
          where
          d01.tipocuenta='P' and
          d01.estadooperacion='RV' 
          and d01.numcuenta IN
('60692',
'59692',
'59899',
'60901',
'59893',
'59946',
'60904',
'60333',
'60816',
'59851',
'60065',
'59886',
'60711',
'60207',
'60146',
'59740',
'60915',
'60371',
'60028',
'60353',
'59734',
'60913',
'59724',
'60445',
'59949',
'60215',
'60442',
'60634',
'59915',
'59829',
'60178',
'60476',
'60142',
'60062',
'60594',
'59800',
'60582',
'60171',
'60666',
'60335',
'60212',
'60731',
'59911',
'60226',
'60213',
'59927',
'60079',
'59978',
'59824',
'60293');


 commit;
	
END P_D01_V_3;

  ------------
  PROCEDURE P_S01 (Pd_fechaInicial      in  date,
                  Pd_fechaFinal        in  date,
                  pv_error             out varchar2) 
  IS
      ln_existe            number:=0;
      Lv_CodigoError       varchar2(800):=null;
      ld_fecha_anterior    date:=null;
      ln_suma_reporte      number(16,2):=0;
      ln_saldo_contable    number(16,2):=0;
      ln_diferencia        number(16,2):=0;
      lv_cuenta_contable   varchar2(30):=null;
      --variable para ejecucion dinamica.
      lv_orden               varchar2(2000):=null;
      c_sqlstm               integer;
      Ok                     integer;  
      --            
  BEGIN
 
  EXECUTE IMMEDIATE 'alter session set nls_date_format="dd/mm/yyyy hh24:mi:ss"';    
--return;   
  DELETE TEMP_S01;
  COMMIT;

    --obtiene la fecha anterior
    /*lv_fecha_anterior:=to_char(ADD_MONTHS(Pd_fechaFinal,-1),'dd/mm/yyyy');
    
    lv_fecha_anterior:='01/'||to_char(ADD_MONTHS(Pd_fechaFinal,-1),'mm') || '/' || to_char(ADD_MONTHS(Pd_fechaFinal,-1),'yyyy');
    ld_fecha_anterior:=last_day(lv_fecha_anterior);
    */

    if trunc(Pd_fechaFinal)=to_date('31/03/2016','dd/mm/yyyy') then
       ld_fecha_anterior:= to_date('01/01/1900','dd/mm/yyyy');
    else
       ld_fecha_anterior:=Pd_fechaInicial-1;
    end if;  

    --INGRESOS SOCIOS, CLIENTES
    insert into TEMP_S01
    select ss.codigo_identificacion tipoIdentificacion,
           mcli_numero_id numeroIdentificacion,
           CASE WHEN cp.saldo_total = 0 THEN 'C'
               WHEN cp.saldo_total > 0 THEN 'S'
             END clasificacionSujeto, --S=Socio C=Cliente
        case when ss.sing_tipopersona = 1 then
        case when  
          (select substr(nat.sing_lugnaci,1,2)from  socios_solisoc_pers_natural nat
            where nat.codigo_socio =ss.codigo_socio) = '01' 
        then 'ECU' 
        else 
          (select (select nacionalidad from sifv_pais sf
           where sf.codigo_pais= nat.sing_lugnaci)
           from  socios_solisoc_pers_natural nat
           where nat.codigo_socio =ss.codigo_socio
          )
        end
        end paisNacimiento,
           
           case ss.codigo_identificacion
           when 'C' then 'N'
           when 'P' Then 'N'
           when 'R' then 'J' 
           when 'F' then 'N' 
           else 'Z' end tipoPersona, --N=NATUAL J=JURIDICA
           
        case when ss.SING_TIPOPERSONA = 1 then
              case when INSTR(TRIM(ss.mcli_nombres),' ', 1, 1) =0 then
                 trim(ss.mcli_nombres)
               else substr(TRIM(ss.mcli_nombres),1,INSTR(trim(ss.mcli_nombres),' '))end         
        else ss.mcli_razon_social
        end primerNombre,  

        case when ss.sing_tipopersona = 1 then
             substr(TRIM(ss.mcli_nombres),length((substr(TRIM(ss.mcli_nombres),1,INSTR(trim(ss.mcli_nombres),' ')))),length(trim(ss.mcli_nombres)))
         else null
       end segundoNombre,  

       case when ss.SING_TIPOPERSONA = 1 then
         ss.mcli_apellido_pat else null
       end primerApellido,  

      case when ss.SING_TIPOPERSONA = 1 then
      ss.mcli_apellido_mat else null
      end segundoApellido,  

      case when ss.SING_TIPOPERSONA = 1 then
       (select sing_fecnaci from socios_solisoc_pers_natural pn where pn.codigo_socio=ss.codigo_socio)
       else null
       end fechaNacimiento,  

      case when ss.SING_TIPOPERSONA = 1 then
        (select sing_sexo from socios_solisoc_pers_natural pn where pn.codigo_socio=ss.codigo_socio) 
        else null
      end genero,  

      CASE WHEN cp.saldo_total = 0 THEN null
               WHEN cp.saldo_total > 0 THEN cp.cuen_numero_cuenta
      END numCuentaCertifAportacion,
   
      case when (cp.codigo_estado) = 1 then 'I'
      else case when (select count(*)
                  from capta_saldos_diarios_cuentas cp1
                  where cp1.fecha = Pd_fechaFinal
                  and cp1.codigo_socio = ss.codigo_socio
                  and cp1.codigo_producto = 1
                  and cp1.codigo_estado = 1)>0
           then 'I'
            else 
             'S'
            end
        end estadoSocio,
       
     case when (cp.codigo_estado) = 1 then  'NS'
      else case when (select count(*)
                  from capta_saldos_diarios_cuentas cp1
                  where cp1.fecha = Pd_fechaFinal
                  and cp1.codigo_socio = ss.codigo_socio
                  and cp1.codigo_producto = 1
                  and cp1.codigo_estado = 1)>0
           then 'NS'
            else 
             'RV'
            end
        end motivoIngSal,
      case when trunc(Pd_fechaFinal)=to_date('31/03/2016','dd/mm/yyyy') then  0 
      else 
      round(nvl((select saldo_total from capta_saldos_diarios_cuentas
      where fecha = trunc(ld_fecha_anterior) 
      and cuen_numero_cuenta=cta.cuen_numero_cuenta and  codigo_producto=2),0),2)
    
      end valorCertifAportPeriodoAnt,
      
      round(cp.saldo_total,2)   valorCertifAportPeriodoAct,
    
     case when (cp.codigo_estado) = 1 then
          trunc(cuen_fecha_apertura) 
     else 
     (select trunc(ct.cuen_fecha_cierre) from capta_cuentas_socios ct
                                     where ct.cuen_numero_cuenta=cp.cuen_numero_cuenta
                                     and ct.codigo_producto= cp.codigo_producto
     )
     end fechaIngresoSalida,

     (select trunc(fecha_aprobacion) from socios_aprobacion_consejo where codigo_socio=ss.codigo_socio) fechaAprobacionConsejo,  
    trunc(sysdate )fechaRegistro,
    
    case when causal_vinculacion is null or causal_vinculacion='NV' 
         then 'NO' else 'SI'
    end  representanteAsamblea,
    case when ss.codigo_identificacion in('C') then
              DECODE (f_valida_cedula(substr(MCLI_NUMERO_ID,1,10)),1,'CORRECTA','INCORECTA') --hay que validar ruc tambien
         when ss.codigo_identificacion in('R') then
              DECODE (f_valida_ruc(substr(MCLI_NUMERO_ID,1,13)),1,'CORRECTA','INCORECTA')
         when ss.codigo_identificacion in('P','F') then
              'CORRECTA'
    else
      'SIN CEDUL'
    end VALIDAR,    
    (select descripcion from sifv_sucursales s
    where s.codigo_sucursal=ss.codigo_sucursal)sucursal,
    ss.codigo_socio,
    FLOOR(months_between(Pd_fechaFinal,ss.mcli_fecnaci)/12)  AS EDAD,
    
    case when ss.SING_TIPOPERSONA = 1 then
         DECODE (F_BUSCA_CARACTER_ESPECIAL_EST(ss.mcli_apellido_pat||NVL(ss.mcli_apellido_mat,'NADA')||ss.mcli_nombres),'OK',' ','CORREGIR')
    end validarNombre,
    cta.codigo_estado,
    ld_fecha_anterior,
    cta.cuen_numero_cuenta,
    cta.codigo_producto, ss.codigo_sucursal
    from capta_saldos_diarios_cuentas cp,CAPTA_CUENTAS_SOCIOS cta, socios ss ,socios_solisoc_datos_generales ssd
    where cp.fecha           = Pd_fechaFinal --to_date('30/04/2016')
    and   cp.codigo_socio    = ssd.codigo_socio
    and   cp.codigo_producto = 2  
    and   ss.codigo_socio    = ssd.codigo_socio
    and   cp.cuen_numero_cuenta = cta.cuen_numero_cuenta
    and   cp.codigo_producto = cta.codigo_producto
    and   cta.cuen_fecha_apertura between Pd_fechaInicial and Pd_fechaFinal
     
union    
    --------------clientes q no tenga cta de certificados
     select ss.codigo_identificacion tipoIdentificacion,
         mcli_numero_id numeroIdentificacion
         ,'C' clasificacionSujeto,
         case when ss.sing_tipopersona = 1 then
            case when  
              (select substr(nat.sing_lugnaci,1,2)from  socios_solisoc_pers_natural nat
                where nat.codigo_socio =ss.codigo_socio) = '01' 
            then 'ECU' 
            else 
              (select (select nacionalidad from sifv_pais sf
               where sf.codigo_pais= nat.sing_lugnaci)
               from  socios_solisoc_pers_natural nat
               where nat.codigo_socio =ss.codigo_socio
              )
            end
            end paisNacimiento,
          case ss.Sing_Tipopersona
          when 1 then 'N'
          when 2 then 'J' 
          else 'Z' end tipoPersona, --N=NATUAL J=JURIDICA
       case when ss.SING_TIPOPERSONA = 1 then
              case when INSTR(TRIM(ss.mcli_nombres),' ', 1, 1) =0 then
                 trim(ss.mcli_nombres)
               else substr(TRIM(ss.mcli_nombres),1,INSTR(trim(ss.mcli_nombres),' '))end         
        else ss.mcli_razon_social
        end primerNombre, 

        case when ss.sing_tipopersona = 1 then
             substr(TRIM(ss.mcli_nombres),length((substr(TRIM(ss.mcli_nombres),1,INSTR(trim(ss.mcli_nombres),' ')))),length(trim(ss.mcli_nombres)))
         else null
       end segundoNombre,  

       case when ss.SING_TIPOPERSONA = 1 then
         ss.mcli_apellido_pat else null
       end primerApellido,  

      case when ss.SING_TIPOPERSONA = 1 then
      ss.mcli_apellido_mat else null
      end segundoApellido,  

      case when ss.SING_TIPOPERSONA = 1 then
       (select sing_fecnaci from socios_solisoc_pers_natural pn where pn.codigo_socio=ss.codigo_socio)
       else null
       end fechaNacimiento,  

      case when ss.SING_TIPOPERSONA = 1 then
        (select sing_sexo from socios_solisoc_pers_natural pn where pn.codigo_socio=ss.codigo_socio) 
        else null
      end genero,  
     null numCuentaCertifAportacion,
    'I' estadoSocio,
    'NS' motivoIngSal, 

      0 valorCertifAportPeriodoAnt,
      0 valorCertifAportPeriodoAct,
    
     trunc(ssd.SING_FECHA_HORA_SIS) fechaIngresoSalida,
    
    null fechaAprobacionConsejo,
    trunc(sysdate )fechaRegistro,
    'NO' representanteAsamblea,
    case when ss.codigo_identificacion in('C') then
              DECODE (f_valida_cedula(substr(MCLI_NUMERO_ID,1,10)),1,'CORRECTA','INCORECTA') --hay que validar ruc tambien
         when ss.codigo_identificacion in('R') then
              DECODE (f_valida_ruc(substr(MCLI_NUMERO_ID,1,13)),1,'CORRECTA','INCORECTA')
         when ss.codigo_identificacion in('P','F') then
              'CORRECTA'
    else
      'SIN CEDUL'
    end VALIDAR,    
    (select descripcion from sifv_sucursales s
    where s.codigo_sucursal=ss.codigo_sucursal)sucursal,
    ss.codigo_socio,
   FLOOR(months_between(Pd_fechaFinal,ss.mcli_fecnaci)/12)  AS EDAD,
    case when ss.SING_TIPOPERSONA = 1 then
         DECODE (F_BUSCA_CARACTER_ESPECIAL_EST(ss.mcli_apellido_pat||NVL(ss.mcli_apellido_mat,'NADA')||ss.mcli_nombres),'OK',' ','CORREGIR')
    end validarNombre,
    1 codigo_estado,ld_fecha_anterior,
    0 cuen_numero_cuenta,
    0 codigo_producto,ss.codigo_sucursal
    from socios ss ,socios_solisoc_datos_generales ssd
    where ss.codigo_socio   = ssd.codigo_socio
    and ss.codigo_socio = ssd.codigo_socio
    and trunc(ssd.sing_fecsoli) >=Pd_fechaInicial
    and trunc(ssd.sing_fecsoli) <=Pd_fechaFinal
    and ss.codigo_estado_soli=1
    and ss.codigo_socio not in(select cp.codigo_socio                         
                            from capta_saldos_diarios_cuentas cp,CAPTA_CUENTAS_SOCIOS cta
                            where cp.fecha           = Pd_fechaFinal 
                            and   cp.codigo_socio = cta.codigo_socio
                            and   cp.codigo_producto = 2  
                            and   cp.cuen_numero_cuenta = cta.cuen_numero_cuenta
                            and   cp.codigo_producto = cta.codigo_producto
                            and   cta.cuen_fecha_apertura 
                            between Pd_fechaInicial and Pd_fechaFinal
                            )
    --commit;
  union

  --SALIDA DE SOCIOS Y CLIENTES
  select ss.codigo_identificacion tipoIdentificacion,
         mcli_numero_id numeroIdentificacion
         ,'S' clasificacionSujeto,
          case when ss.sing_tipopersona = 1 then
        case when  
          (select substr(nat.sing_lugnaci,1,2)from  socios_solisoc_pers_natural nat
            where nat.codigo_socio =ss.codigo_socio) = '01' 
        then 'ECU' 
        else 
          (select (select nacionalidad from sifv_pais sf
           where sf.codigo_pais= nat.sing_lugnaci)
           from  socios_solisoc_pers_natural nat
           where nat.codigo_socio =ss.codigo_socio
          )
        end
        end paisNacimiento,
        case ss.codigo_identificacion
        when 'C' then 'N'
        when 'P' Then 'N'
        when 'R' then 'J' 
        when 'F' then 'N' 
        else 'Z' end tipoPersona, --N=NATUAL J=JURIDICA
           
         case when ss.SING_TIPOPERSONA = 1 then
              case when INSTR(TRIM(ss.mcli_nombres),' ', 1, 1) =0 then
                 trim(ss.mcli_nombres)
               else substr(TRIM(ss.mcli_nombres),1,INSTR(trim(ss.mcli_nombres),' '))end         
        else ss.mcli_razon_social
        end primerNombre,  

        case when ss.sing_tipopersona = 1 then
             substr(TRIM(ss.mcli_nombres),length((substr(TRIM(ss.mcli_nombres),1,INSTR(trim(ss.mcli_nombres),' ')))),length(trim(ss.mcli_nombres)))
         else null
       end segundoNombre,
   
       case when ss.SING_TIPOPERSONA = 1 then
         ss.mcli_apellido_pat else null
       end primerApellido,  

      case when ss.SING_TIPOPERSONA = 1 then
      ss.mcli_apellido_mat else null
      end segundoApellido,  

      case when ss.SING_TIPOPERSONA = 1 then
       (select sing_fecnaci from socios_solisoc_pers_natural pn where pn.codigo_socio=ss.codigo_socio)
       else null
       end fechaNacimiento,  

      case when ss.SING_TIPOPERSONA = 1 then
        (select sing_sexo from socios_solisoc_pers_natural pn where pn.codigo_socio=ss.codigo_socio) 
        else null
      end genero,  
     h.cuen_numero_cuenta numCuentaCertifAportacion,
    'S' estadoSocio,
     'RV' motivoIngSal, 
     case when trunc(Pd_fechaFinal)=to_date('31/03/2016','dd/mm/yyyy') then  0 else 
 
      round(nvl((select saldo_total from capta_saldos_diarios_cuentas 
      where fecha=trunc(ld_fecha_anterior) 
      and cuen_numero_cuenta=S.cuen_numero_cuenta and  codigo_producto=2),0),2) end
      valorCertifAportPeriodoAnt,
      0 valorCertifAportPeriodoAct,
    
     --ssd.SING_FECHA_HORA_SIS fechaIngresoSalida,
     trunc(S.CUEN_FECHA_CIERRE) fechaIngresoSalida,
    
     case when (h.codigo_estado) = 1 then
          trunc(cuen_fecha_apertura) 
     else 
     (select trunc(ct.cuen_fecha_cierre) from capta_cuentas_socios ct
                                     where ct.cuen_numero_cuenta=h.cuen_numero_cuenta
                                     and ct.codigo_producto= h.codigo_producto
     )
     end fechaAprobacionConsejo,
    trunc(sysdate )fechaRegistro,
    'NO' representanteAsamblea,
    case when ss.codigo_identificacion in('C') then
              DECODE (f_valida_cedula(substr(MCLI_NUMERO_ID,1,10)),1,'CORRECTA','INCORECTA') --hay que validar ruc tambien
         when ss.codigo_identificacion in('R') then
              DECODE (f_valida_ruc(substr(MCLI_NUMERO_ID,1,13)),1,'CORRECTA','INCORECTA')
         when ss.codigo_identificacion in('P','F') then
              'CORRECTA'
    else
      'SIN CEDUL'
    end VALIDAR,    
    (select descripcion from sifv_sucursales s
    where s.codigo_sucursal=ss.codigo_sucursal)sucursal,
    ss.codigo_socio,
    FLOOR(months_between(Pd_fechaFinal,ss.mcli_fecnaci)/12)  AS EDAD,
    case when ss.SING_TIPOPERSONA = 1 then
         DECODE (F_BUSCA_CARACTER_ESPECIAL_EST(ss.mcli_apellido_pat||NVL(ss.mcli_apellido_mat,'NADA')||ss.mcli_nombres),'OK',' ','CORREGIR')
    end validarNombre,
    1 codigo_estado,
    ld_fecha_anterior,
    h.cuen_numero_cuenta cuen_numero_cuenta,
    h.codigo_producto codigo_producto, ss.codigo_sucursal
    from capta_saldos_diarios_cuentas h, 
    CAPTA_CUENTAS_SOCIOS S, socios ss ,
    socios_solisoc_datos_generales ssd
    where h.fecha = Pd_fechaFinal
    and h.codigo_producto= 2 
    AND H.CUEN_NUMERO_CUENTA  = S.CUEN_NUMERO_CUENTA
    AND H.CODIGO_PRODUCTO = S.CODIGO_PRODUCTO
    AND h.CODIGO_SOCIO = s.CODIGO_SOCIO
    AND NOT(S.CUEN_FECHA_APERTURA) BETWEEN Pd_fechaInicial And Pd_fechaFinal
    AND trunc(S.CUEN_FECHA_CIERRE) BETWEEN Pd_fechaInicial And Pd_fechaFinal
    and ss.codigo_socio = s.codigo_socio
    and ssd.codigo_socio = ss.codigo_socio;
    
    commit;
    
       -----------------
           
   --union
 
    --INCREMENTO - DISMINUCION DE CERTIFICADOS
    insert into TEMP_S01
    select ss.codigo_identificacion tipoIdentificacion 
         , mcli_numero_id numeroIdentificacion
         , 'S' clasificacionSujeto, --S=Socio C=Cliente
        case when ss.sing_tipopersona = 1 then
         case when  
        (select substr(nat.sing_lugnaci,1,2)from  socios_solisoc_pers_natural nat
          where nat.codigo_socio =ss.codigo_socio) = '01' 
        then 'ECU' 
        else 
        (select (select nacionalidad from sifv_pais sf
         where sf.codigo_pais= nat.sing_lugnaci)
         from  socios_solisoc_pers_natural nat
         where nat.codigo_socio =ss.codigo_socio
        )
        end
         end paisNacimiento , 
          case ss.codigo_identificacion
           when 'C' then 'N'
           when 'P' Then 'N'
           when 'R' then 'J' 
           when 'F' then 'N' 
           else 'Z' end tipoPersona , 
             case when ss.SING_TIPOPERSONA = 1 then
              case when INSTR(TRIM(ss.mcli_nombres),' ', 1, 1) =0 then
                 trim(ss.mcli_nombres)
               else substr(TRIM(ss.mcli_nombres),1,INSTR(trim(ss.mcli_nombres),' '))end         
          else ss.mcli_razon_social
          end primerNombre
         , case when ss.sing_tipopersona = 1 then
             substr(TRIM(ss.mcli_nombres),length((substr(TRIM(ss.mcli_nombres),1,INSTR(trim(ss.mcli_nombres),' ')))),length(trim(ss.mcli_nombres)))
         else null
       end segundoNombre,  
       case when ss.SING_TIPOPERSONA = 1 then
         ss.mcli_apellido_pat else null
       end primerApellido,  
      case when ss.SING_TIPOPERSONA = 1 then
      ss.mcli_apellido_mat else null
      end segundoApellido,  
      case when ss.SING_TIPOPERSONA = 1 then
       (select sing_fecnaci from socios_solisoc_pers_natural pn where pn.codigo_socio=ss.codigo_socio)
       else null
       end fechaNacimiento,  
      case when ss.SING_TIPOPERSONA = 1 then
        (select sing_sexo from socios_solisoc_pers_natural pn where pn.codigo_socio=ss.codigo_socio) 
        else null
      end genero,  
      cp.cuen_numero_cuenta numCuentaCertifAportacion,
      'I' estadoSocio,
     null motivoIngSal,
     
      case when trunc(Pd_fechaFinal)=to_date('31/03/2016','dd/mm/yyyy') then  0 else 
      round(nvl((select saldo_total from capta_saldos_diarios_cuentas where fecha=trunc(ld_fecha_anterior) 
      and cuen_numero_cuenta=cp.cuen_numero_cuenta and  codigo_producto=2),0),2) end
      valorCertifAportPeriodoAnt,
      
      /*   round(nvl((
          SELECT VALORCERTIFAPORTPERIODOACT 
          FROM SEPS_HISTORICO_S01 
          WHERE NUMEROIDENTIFICACION = ss.mcli_numero_id
          and CLASIFICACIONSUJETO='S'
          AND ENVIADO_SEPS = 'S'
          AND trunc(FECHA_CORTE_REPORTE) = ( SELECT MAX(FECHA_CORTE_REPORTE) 
                                            FROM SEPS_HISTORICO_S01 
                                            WHERE  trunc(FECHA_CORTE_REPORTE)<=Pd_fechaFinal
                                            and NUMEROIDENTIFICACION = ss.mcli_numero_id
                                            and CLASIFICACIONSUJETO='S'
                                            AND ENVIADO_SEPS = 'S'
                                            )
       ),0),2) end valorCertifAportPeriodoAnt,*/
       
     round(cp.saldo_total,2)   valorCertifAportPeriodoAct,
     case when (cp.codigo_estado) = 1 then
          trunc(cuen_fecha_apertura) 
     else 
     (select trunc(ct.cuen_fecha_cierre) from capta_cuentas_socios ct
                                     where ct.cuen_numero_cuenta=cp.cuen_numero_cuenta
                                     and ct.codigo_producto= cp.codigo_producto
     )
     end fechaIngresoSalida,
     case when (cp.codigo_estado) = 1 then
          trunc(cuen_fecha_apertura) 
     else 
     (select trunc(ct.cuen_fecha_cierre) from capta_cuentas_socios ct
                                     where ct.cuen_numero_cuenta=cp.cuen_numero_cuenta
                                     and ct.codigo_producto= cp.codigo_producto
     )
     end fechaAprobacionConsejo,
    trunc(sysdate )fechaRegistro,
    case when causal_vinculacion is null or causal_vinculacion='NV' 
         then 'NO' else 'SI'
    end  representanteAsamblea,
    case when ss.codigo_identificacion in('C') then
              DECODE (f_valida_cedula(substr(MCLI_NUMERO_ID,1,10)),1,'CORRECTA','INCORECTA') --hay que validar ruc tambien
         when ss.codigo_identificacion in('R') then
              DECODE (f_valida_ruc(substr(MCLI_NUMERO_ID,1,13)),1,'CORRECTA','INCORECTA')
         when ss.codigo_identificacion in('P','F') then
              'CORRECTA'
    else
      'SIN CEDUL'
    end VALIDAR,    
    (select descripcion from sifv_sucursales s
    where s.codigo_sucursal=ss.codigo_sucursal)sucursal,
    ss.codigo_socio,

    FLOOR(months_between(Pd_fechaFinal,ss.mcli_fecnaci)/12)  AS EDAD,
    case when ss.SING_TIPOPERSONA = 1 then
         DECODE (F_BUSCA_CARACTER_ESPECIAL_EST(ss.mcli_apellido_pat||NVL(ss.mcli_apellido_mat,'NADA')||ss.mcli_nombres),'OK',' ','CORREGIR')
    end validarNombre,
    cp.codigo_estado,
    ld_fecha_anterior,
    cp.cuen_numero_cuenta,
    cp.codigo_producto,  ss.codigo_sucursal
    FROM (SELECT tn.CUEN_NUMERO_CUENTA, sum(CASE WHEN deb_cre = 'D' THEN movi_total_transa ELSE 0 END) debito, sum(CASE WHEN deb_cre = 'C' THEN movi_total_transa ELSE 0 END) credito
    FROM CAPTA_TRANSACCIONES_TN tn
    WHERE trunc(tn.movi_fecha_transa) BETWEEN Pd_fechaInicial And Pd_fechaFinal
    and tn.codigo_producto = 2
    and tn.deb_cre in ('D','C')
    --AND CODIGO_PRODUCTO || codigo_transaccion || codigo_concepto IN ('212','213','222','228','231')
    AND tn.CUEN_NUMERO_CUENTA NOT IN (SELECT CUEN_NUMERO_CUENTA FROM temp_s01 WHERE CODIGO_PRODUCTO = 2)
    GROUP BY tn.CUEN_NUMERO_CUENTA) tr, capta_saldos_diarios_cuentas cp, CAPTA_CUENTAS_SOCIOS cs, socios ss, socios_solisoc_datos_generales ssd
    WHERE tr.CUEN_NUMERO_CUENTA = cp.CUEN_NUMERO_CUENTA
    AND cp.fecha = Pd_fechaFinal
    AND cp.CODIGO_PRODUCTO = 2
    AND tr.CUEN_NUMERO_CUENTA = cs.CUEN_NUMERO_CUENTA
    AND cs.CODIGO_PRODUCTO = 2
    AND cs.codigo_socio = ss.codigo_socio
    AND cs.codigo_socio = ssd.codigo_socio;
                     
    COMMIT;                    
   -- return;
    --borra las cuentas cerradas cuendo es la primera carga
    if trunc(Pd_fechaFinal)=to_date('31/03/2016','dd/mm/yyyy') then
       delete from TEMP_S01 
       where codigo_estado=2
       and valorcertifaportperiodoact<=0 ;
       commit; 
    end if;
--return;

    --Actualiza el primero nombre cuando es null
   -- update temp_s01 set primernombre='SIN NOMBRE' WHERE primernombre is null AND TIPOIDENTIFICACION='C';
    
    --elimina el segundo apellido si tiene punto o un solo caracter.
    update temp_s01 set segundoapellido=null where length(trim(segundoapellido))=1;

    
    --deja en nulo los campos de personas juridicos
    update temp_s01 set fechanacimiento=null, SEGUNDONOMBRE=NULL,PRIMERAPELLIDO=NULL,SEGUNDOAPELLIDO=NULL,
    GENERO='N' 
    WHERE tipopersona='J';

    --buscar fecha de nacimiento si es que es persona natural
    UPDATE TEMP_S01 t
    SET FECHANACIMIENTO = (SELECT MCLI_FECNACI FROM SOCIOS WHERE CODIGO_SOCIO = t.CODIGO_SOCIO)
    WHERE t.TIPOPERSONA = 'N' 
    AND t.FECHANACIMIENTO IS NULL;

    --buscar genero de personas naturales
    UPDATE TEMP_S01 t
    SET t.GENERO = (SELECT MCLI_SEXO FROM SOCIOS WHERE CODIGO_SOCIO = t.CODIGO_SOCIO)
    WHERE t.TIPOPERSONA = 'N' 
    AND t.GENERO IS NULL ;

    ---
    update temp_s01 t set VALIDA_NOMBRE= 
    DECODE (F_BUSCA_CARACTER_ESPECIAL_EST(primerapellido||segundoapellido||primernombre||segundonombre),'OK',' ','CORREGIR')
    WHERE TIPOPERSONA='N';

    
    --actualiza el estado con ingreso
    update temp_s01 set estadosocio='I', motivoingsal='NS' 
    where valorcertifaportperiodoact>valorcertifaportperiodoant
    and valorcertifaportperiodoant=0;  

    
    update temp_s01 set estadosocio='I', motivoingsal='CA' 
    where valorcertifaportperiodoact>valorcertifaportperiodoant
    and valorcertifaportperiodoant<>0;  

    
    update temp_s01 set estadosocio='I', motivoingsal='CD' 
    where valorcertifaportperiodoact<valorcertifaportperiodoant
    and valorcertifaportperiodoant<>0;  
    
    update temp_s01 set motivoingsal = case when valorcertifaportperiodoact > valorcertifaportperiodoant then 'CA'
                                            when valorcertifaportperiodoact < valorcertifaportperiodoant then 'CD'
                                        end 
    where  motivoingsal is null;
    
    commit;

    delete from temp_S01 
    where motivoingsal is null
    and valorcertifaportperiodoact = valorcertifaportperiodoant;
    
    commit;
    
    delete from temp_s01 s
    where s.codigo_producto=2 
    and s.clasificacionsujeto ='S'
    and s.cuen_numero_cuenta not in (select t.cuen_numero_cuenta from capta_transacciones_tn t
                                     where t.codigo_producto=2
                                     and  t.movi_total_transa >0
                                     and trunc(t.movi_fecha_transa) <= Pd_fechaFinal
                                     );
    delete from temp_s01
    where   CLASIFICACIONSUJETO = 'C'
    and numeroidentificacion in(
    select numeroidentificacion from (
    select numeroidentificacion,ESTADOSOCIO 
    from temp_s01 
    group by numeroidentificacion,ESTADOSOCIO
    having count(*)>1));

                                                                          
   commit;                                     
   

                                   
    --actualiza el estado con SALIDA
    update temp_s01 set estadosocio='S' 
    where valorcertifaportperiodoant>valorcertifaportperiodoact
    and valorcertifaportperiodoact=0;  


    --actualiza del motivo de salida
    update temp_s01 t set motivoingsal=
    NVL((SELECT MOTIVO_SALIDA FROM CAPTA_DET_CUENTAS_LIQUIDADAS DL, CAPTA_CUENTAS_LIQUIDADAS CL WHERE CUEN_NUMERO_CUENTA=t.cuen_numero_cuenta AND CODIGO_PRODUCTO=2
    AND DL.CODIGO_LIQUIDACION=CL.CODIGO_LIQUIDACION
    and rownum=1),'RV'
    )
    where ESTADOSOCIO='S'; --cuenta cerrada
    update temp_s01 set fechaAprobacionConsejo=null
    where CLASIFICACIONSUJETO='C';
    commit;
    
    --ejecuta actualizaciones especiales
    for i in (
        select * 
        from SEPS_CAMBIOS_ESPECIALES 
        where fecha_corte=Pd_fechaFinal
        and estructura='S01'
        order by orden
        )
    loop
        lv_orden := i.instruccion;
        BEGIN
          c_sqlstm := dbms_sql.open_cursor;
          dbms_sql.parse ( c_sqlstm, lv_ORDEN, 1 );
          Ok := dbms_sql.execute ( c_sqlstm );
          commit;
        exception when others then
          Ok:=0;
        END;
    end loop; 
    
    update temp_s01 set representanteasamblea =null where clasificacionsujeto='C';
    
    UPDATE temp_s01 SET FECHAAPROBACIONCONSEJO=NULL
    where MOTIVOINGSAL <> 'NS'AND ESTADOSOCIO  = 'I';

    DELETE from temp_s01
    WHERE ESTADOSOCIO='S'
    AND VALORCERTIFAPORTPERIODOANT=VALORCERTIFAPORTPERIODOACT;
    
     UPDATE temp_s01 SET
     PRIMERAPELLIDO=replace(PRIMERAPELLIDO,'.','');
         
     UPDATE temp_s01 SET
     SEGUNDOAPELLIDO=replace(SEGUNDOAPELLIDO,'.','');

    
   /* UPDATE TEMP_S01 SET FECHAAPROBACIONCONSEJO=FECHAINGRESOSALIDA+29
    where estadosocio='I' and motivoingsal='NS'
    and TRUNC(FECHAINGRESOSALIDA)+30<=TRUNC(FECHAAPROBACIONCONSEJO);
    commit; */
    
    
    --GENERA HISTORICOS
    DELETE FROM seps_historico_S01
    WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_fechaFinal
    AND ENVIADO_SEPS='N';

    insert into seps_historico_S01
    SELECT Pd_fechaInicial, Pd_fechaFinal, D.TIPOIDENTIFICACION,D.NUMEROIDENTIFICACION,D.CLASIFICACIONSUJETO,
           D.PAISNACIMIENTO,D.TIPOPERSONA,D.PRIMERNOMBRE,D.SEGUNDONOMBRE,D.PRIMERAPELLIDO,D.SEGUNDOAPELLIDO,
           D.FECHANACIMIENTO,D.GENERO,D.NUMCUENTACERTIFAPORTACION,D.ESTADOSOCIO,D.MOTIVOINGSAL,D.VALORCERTIFAPORTPERIODOANT,
           D.VALORCERTIFAPORTPERIODOACT,D.FECHAINGRESOSALIDA,D.FECHAAPROBACIONCONSEJO,D.FECHAREGISTRO,
           D.REPRESENTANTEASAMBLEA,D.VALIDAR,D.SUCURSAL,D.CODIGO_SOCIO,D.EDAD,D.VALIDA_NOMBRE,D.CODIGO_ESTADO,
           D.FECHA_ANTERIOR,D.CUEN_NUMERO_CUENTA,D.CODIGO_PRODUCTO,'N', SYSDATE,to_number(to_char(Pd_fechaFinal,'mm')),
           to_number(to_char(Pd_fechaFinal,'yyyy'))
    FROM TEMP_S01 D;
    COMMIT;
          
    --VALIDACIONES
    --Valida valor contable
    select sum(valorcertifaportperiodoact)
    into ln_suma_reporte
    from temp_s01;

    --Validacion contable.
    begin            
        select cuenta_contable
        into lv_cuenta_contable
        from sifv_rela_prod_cuentas_contab
        where codigo_producto=2
        and codigo_act_financiera=1;
    exception when others then
        pv_error:='No existe configurado cuenta en contable en la tabla <sifv_rela_prod_cuentas_contab> producto: 2';
        return;      
    end;    
        
              
    /*P_VALIDA_CONTA(lv_cuenta_contable,to_number(to_char(Pd_fechaFinal,'YYYY')),Pd_fechaFinal,ln_saldo_contable,Lv_CodigoError);
    if round(abs(ln_saldo_contable),2)<>round(abs(ln_suma_reporte),2) then
       ln_diferencia:=round(abs(ln_saldo_contable),2)-round(abs(ln_suma_reporte),2);
       pv_error:='Saldo contable diferente. VALOR REPORTE: '|| ln_suma_reporte || ' VALOR CONTABLE: ' || ln_saldo_contable || ' Diferencia: '||ln_diferencia;
       return;
    end if;*/

    --valida el genero.
    select count(*)
    into ln_existe
    from temp_s01 
    where tipopersona ='N'
    AND nvl(genero,'SG') not in ('M','F');
     
    if ln_existe>0 then
       pv_error:='Existen Socios personas naturales con Generos no aceptados. Total Registros: ' || ln_existe ;
       return;
    end if;
 
    --valida lugar de nacimiento

    select count(*)
    into ln_existe 
    from temp_s01 
    where NVL(PAISNACIMIENTO,'SIN') IN ('SIN')
    AND TIPOPERSONA IN ('N');    

    if ln_existe>0 then
       pv_error:='Existen Socios con lugar de nacimiento no valido ... Total Registros: ' || ln_existe ;
       return;
    end if;
           
    --VALIDA TIPO DE PERSONA
    select count(*)
    into ln_existe
    from temp_s01 
    where NVL(tipopersona,'Z') NOT IN ('N','J');

    if ln_existe>0 then
       pv_error:='Existen Socios con tipo de persona diferente a Natural o Juridico. Total Registros: ' || ln_existe ;
       return;
    end if;

    --valida la fecha de aprobacion del consejo
/*     select count(*)
    into ln_existe
    from temp_s01
    where codigo_producto=2 and fechaAprobacionConsejo is null
    and CLASIFICACIONSUJETO='S'
    and MOTIVOINGSAL = 'NS'
    and ESTADOSOCIO  ='I';

    if ln_existe>0 then
       pv_error:='No existen registrado la fecha de aprobacion del consejo de administracion en: '||ln_existe || ' Socios.';
       return;
    end if;*/


    --Valida que los nombres sean correctos
/*    select count(*)
    into ln_existe
    from temp_s01
    where VALIDA_NOMBRE='CORREGIR';

    if ln_existe>0 then
       pv_error:='Existen nombres de socios con caracteres especiales en: '||ln_existe || ' Socios.';
       return;
    end if;*/


   --valida que no existan numeros de identificacion repetidas
   for r in ( 
      select numeroidentificacion||ESTADOSOCIO NUMERO_IDENTIFICA
      from temp_s01 
      group by numeroidentificacion||ESTADOSOCIO
      having count(*)>1
    )loop
    
         pv_error:='Numero de Identificacion repetida: '||r.NUMERO_IDENTIFICA ;
    end loop;

   
    --valida la fecha de aprobacion del consejo que no sea mayor a 30 dias de ingresado el socio
    
    select count(*)
    into ln_existe
    from temp_s01 
    where estadosocio='I' and motivoingsal='NS'
    and TRUNC(FECHAINGRESOSALIDA)+30<=TRUNC(FECHAAPROBACIONCONSEJO);


    if ln_existe>0 then
       pv_error:='Existen registros con Fecha de aprobacion del consejo mayor a los 30 dias establecidos en la ley total reg: '||ln_existe;
       return;
    end if;
 EXCEPTION WHEN OTHERS THEN
                Lv_CodigoError:=(sqlerrm)||'NO SE PUEDE INSERTAR S01' ;
                pv_error:=Lv_CodigoError;
                rollback;
  END P_S01;

 
 
  PROCEDURE P_C01(Pd_fechaInicial    in  date,
                  Pd_fechaFinal        in  date,
                  Pv_Error             out varchar2)
  IS
    LVS_PROV              VARCHAR2(2);
    LVS_CANTON            VARCHAR2(2);
    LN_TIR                NUMBER:=0;
    LN_TEA                NUMBER:=0;
    LN_VALIDA             NUMBER;
    LN_TIENE_GARANTIA_F   NUMBER:=0;
    LN_TIENE_GARANTIA_R   NUMBER:=0;
    ln_existe             number:=0;
    LN_FRECUENCIA_DE_PAGO number:=0;
    LV_TIPO_GARANTIA_SEPS      VARCHAR2(2):=0;
    ln_valor_ing_neg      NUMBER:=0;
    ln_valor_ingresos     NUMBER:=0;
    ln_valor_egresos      NUMBER:=0;
    LV_GARANTIA_SISTEMA   VARCHAR2(20):=NULL;
    --variable para ejecucion dinamica.
    lv_orden               varchar2(2000):=null;
    c_sqlstm               integer;
    Ok                     integer;  
    LN_GARANTIA_AHORRO  number:=0;
    LN_CODEUDOR         number:=0;
    LN_GARANTIA_POLIZA  number:=0;
    LN_GARANTIA_PREND   number:=0;
    LN_GARANTIA_PERSONAL_TER number:=0;
    LN_GARANTIA_REAL number:=0;
    LN_GARAN_REAL_FINAN   number:=0;
    --          
  BEGIN
--  return;
    EXECUTE IMMEDIATE 'alter session set nls_date_format="dd/mm/yyyy hh24:mi:ss"';
    delete from TEMP_C01;
    
    --return;
    insert into TEMP_C01
    SELECT * FROM (
     SELECT s.codigo_identificacion tipo_identificacion,s.mcli_numero_id identificacion,c.numero_credito numero_operacion,c.monto_real valor_operacion,
     c.tasa_interes,
    (select max(TI1.TEA)
     from  CRED_REGISTRA_TASA_TIR_TEA TI1 WHERE  TI1.NUMERO_CREDITO = C.NUMERO_CREDITO 
     and  FECHA_GENERACION IN (SELECT MAX(FECHA_GENERACION) FROM CRED_REGISTRA_TASA_TIR_TEA TE WHERE TE.NUMERO_CREDITO=C.NUMERO_CREDITO
     and  TEA >0))tea, 

    trunc(h.fecha_credito) fecha_concesion, --poner c.
    (select trunc(max(fecfincal)) from cred_tabla_amortiza_variable where numero_credito=c.numero_credito) fecha_vencimiento,
    (select codigo_seps from cred_tipos_recursos_economicos where codigo=c.codigo_orirec) linea_credito,
    c.codigo_perioc periodicidad_pago,
    0 frecuencia_revision,
    (SELECT codigo_super FROM SIFV_SUCURSALES SF 
      WHERE SF.CODIGO_SUCURSAL IN(
         nvl((select f.codigo_sucursal from sifv_ventanillas_sucursales f 
             where f.codigo_ventanilla = h.codigo_sucursal),h.CODIGO_SUCURSAL)
    )) as codigooficina,
         
     null garantes_garantias, --tabla 12
     NVL((SELECT CODIGO_OPERACION FROM BCE_SEG_OPER_CREDITOS
      WHERE (CASE WHEN c.credito_reestructurado ='E' THEN
             CODIGO_SEGMENTO + 20
           ELSE 
             CASE WHEN c.credito_reestructurado ='F' THEN
             CODIGO_SEGMENTO + 40 ELSE CODIGO_SEGMENTO
            END  
          END 
           ) = h.CODIGO_GRUPO
          AND CODIGO = (SELECT MAX(CODIGO)
                   FROM CRED_REGISTRA_SEGMENTO_CRED_BC DE
                   WHERE DE.NUMERO_CREDITO = C.NUMERO_CREDITO 
                   AND DE.FECHA_GENERACION IN 
                    (SELECT MAX(DC.FECHA_GENERACION) 
                    FROM CRED_REGISTRA_SEGMENTO_CRED_BC DC WHERE DC.NUMERO_CREDITO=c.NUMERO_CREDITO)
                   )
      ),
      (SELECT CODIGO_OPERACION
      FROM BCE_SEG_OPER_CREDITOS B
      WHERE B.CODIGO_SEGMENTO = h.CODIGO_GRUPO
      AND B.CODIGO_SUBGRUPO =c.CODIGO_SUBGRUPO
      )
      ) TIPO_CREDITO, 
   
    'I' CLASE_CREDITO, --inidividual
    
---    CASE WHEN DOCUMENTO_ANTERIOR_CREDITO IS NOT  NULL AND C.CODIGO_GRUPO NOT IN (22,42)
--     THEN 'N' ELSE NVL(c.credito_reestructurado,'N') 
    credito_reestructurado estado_operacion, -- tabla 15

     CASE WHEN NVL(c.credito_reestructurado,'N')<>'N' -- AND C.CODIGO_GRUPO  IN (22,42)
     THEN nvl((select max(numero_credito) from cred_creditos_novados vv
              where vv.numero_credito_novado=c.numero_credito),DOCUMENTO_ANTERIOR_CREDITO)
     ELSE null END NUMERO_OPERACION_ANT,
     nvl(c.estado,'N') origen_operacion,
     --------------
    F_OBTIENE_TIPO_OPERACION(Pd_fechaFinal,c.numero_credito)TIPO_OPERACION,
   
    NVL(C.CAUSAL_VINCULACION,'NV')  causal_vinculacion, --tabla 9
    SUBSTR(c.codigo_destino_financiero,1,2) destino_financiero, --tabla 18 se relaciona con tabla CRED_DESTINO_FINANCIERO_CRE
    TRIM(c.codigo_clasificacion_credito) actividad_economica, --tabla 19 ojo revisar la tabla 19
    SUBSTR(C.DESTINO_GEOGRAFICO,3,2) destino_geo_provincia,SUBSTR(C.DESTINO_GEOGRAFICO,5,2) destino_geo_canton,
    SUBSTR(C.DESTINO_GEOGRAFICO,7,2) destino_geo_parroquia,
    
    (select sum(valor) valor from CRED_INGRESOS_EGRESOS_CREDITO
     where NUMERO_CREDITO=c.numero_credito and tipo = 'I' and CODIGO_EMPRESA =1) TOTAL_INGRESOS,
    
    (select sum(valor) valor from CRED_INGRESOS_EGRESOS_CREDITO
    where NUMERO_CREDITO=c.numero_credito and tipo = 'E' and CODIGO_EMPRESA =1) TOTAL_EGRESOS,
    
    (SELECT SUM(VALOR) FROM CRED_ACTIVOS_PASIVOS_CREDITO WHERE NUMERO_CREDITO=C.NUMERO_CREDITO AND TIPO='A')- 
    (SELECT SUM(VALOR) FROM CRED_ACTIVOS_PASIVOS_CREDITO WHERE NUMERO_CREDITO=C.NUMERO_CREDITO AND TIPO='P') PATRIMONIO_SUJETO,                
    
    NVL((SELECT max(SUBSTR(codigo_sector,1,3)) FROM SOCIOS_TRABAJO_PRINCIPAL WHERE CODIGO_SOCIO=C.CODIGO_SOCIO AND FECHA_INGRESO=(SELECT MAX(FECHA_INGRESO)
    FROM SOCIOS_TRABAJO_PRINCIPAL WHERE CODIGO_SOCIO=C.CODIGO_SOCIO)),'S05') ACTIVIDAD_SUJETO, --TAB. 37 RELACIONA CON TABLA SISTEMA SELECT * FROM CONF_ACTIV_ECO_SOCIO WHERE NIVEL=1
    NVL((SELECT CODIGO_EXTERNO FROM SOCIOS_INSTRUCCIONES WHERE CODIGO_INSTRUCCION=S.CODIGO_INSTRUCCION),'N') NIVEL_ESTUDIOS,
    --
    NVL((SELECT max(CODIGO_RESIDENCIA) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s.codigo_socio and codigo_empresa=s.codigo_empresa and fecha_ingreso=
    (SELECT MAX(FECHA_INGRESO) FROM SOCIOS_DIRECCIONES WHERE CODIGO_SOCIO=s.codigo_socio and codigo_empresa=s.codigo_empresa)),'F') TIPO_VIVIENDA,
    --
    CASE WHEN h.CODIGO_GRUPO IN (6,26,46,66) THEN 'G' ELSE NULL END NIVEL_ESTUDIOS_ESPERADO, --SOLO SI ES EDUCATIVO ESTE CAMPO ES OBLIGATORIO
    NULL NUMERO_PARTICIPA_CRED_SOL,
    s.codigo_socio,c.codigo_sucursal, 
    ROWNUM num_registro,
    'SIN GARANTIA'TIP_GARANTIA
    from SOCIOS s,CRED_CREDITOS c,CRED_HISTORIAL_CREDITOS h
    where s.codigo_socio=c.codigo_socio
    and c.numero_credito=h.NUMERO_CREDITO
    and h.estado_cred IN ('L')
    and TRUNC(h.fecha_genera) = Pd_fechaFinal
    and TRUNC(h.fecha_credito) BETWEEN Pd_fechaInicial AND Pd_fechaFinal
    and C.CANT_SOLI>0
--       AND C.NUMERO_CREDITO=149382
    and c.codigo_empresa=1
    )
    order by identificacion;


   --actualiza las fechas de vencimiento cuando el credito es la misma fecha de concesion, este caso se da en los creditos automaticos.
   update temp_c01 set fecha_vencimiento=Pd_fechaFinal+1 where  trunc(fecha_vencimiento)<=trunc(Pd_fechaFinal);    
   
   
   FOR C01 IN (SELECT * 
               FROM TEMP_C01 
               )
   LOOP
    select sum(NVL(INGRESOS_VENTAS_CONTADO,0))---
           --(sum(NVL(COMPRAS_COSTOS_VENTAS,0))+sum(NVL(MANO_OBRA_DIRECTA,0))+sum(NVL(GASTOS_EMPRESA,0))+sum(NVL(deuda_financieras_negocio,0))) 
           valor 
    into ln_valor_ing_neg
    from CRED_INFO_FINANCIERA_CREDITO
    where NUMERO_CREDITO=c01.numero_operacion
    and CODIGO_EMPRESA=1;-- valor_ingreso_negocio,
          
   ln_valor_ingresos:=nvl(nvl(ln_valor_ing_neg,0)+ c01.total_ingresos,0);
   
   ln_valor_egresos :=nvl(c01.total_egresos,0);

   update TEMP_C01 t  set 
       total_ingresos=ln_valor_ingresos,
       total_egresos=ln_valor_egresos
   where t.numero_operacion=c01.numero_operacion;

   ln_valor_ing_neg:=0;
   ln_valor_egresos :=0;

 

   begin
    select per.dias
     into LN_FRECUENCIA_DE_PAGO
     from cred_periodicidad per
     where per.codigo = C01.periodicidad_pago;
   exception when others then
        Pv_Error:='No existe Periodicidad en CRED_PERIODICIDAD en Cred: Nro. '||C01.NUMERO_OPERACION;
    end;

   IF C01.TEA is null then
       LN_TEA := F_TEA(C01.numero_operacion);
    end if;
    
    update temp_c01 set tea=round(ln_tea,2) 
     where numero_operacion=c01.numero_operacion and tea is null;
    
    CASE
      WHEN C01.TIPO_IDENTIFICACION IN ('C','O') THEN LN_VALIDA:=F_VALIDA_CEDULA(c01.identificacion);
      WHEN C01.TIPO_IDENTIFICACION ='R' THEN LN_VALIDA:=F_VALIDA_RUC(c01.identificacion);
      WHEN C01.TIPO_IDENTIFICACION ='P' THEN LN_VALIDA:=1;
    ELSE
      LN_VALIDA:=-1;
    END CASE;
    
    IF LN_VALIDA = -1 THEN
       Pv_Error:='Error en la validacion del numero de identificacion tipo: ' || c01.TIPO_IDENTIFICACION || ' Nro: ' || c01.identificacion;
       return;
    END IF;

    SELECT COUNT(*) INTO LN_CODEUDOR 
    FROM CRED_GARANTIAS_CREDITOS
    WHERE FIRMA_CONY_SOCIO ='S'
    AND ESTADO_CIVIL_SOCIO IN (1,5)
    AND NUMERO_CREDITO = C01.NUMERO_OPERACION
    and NUMERO_FORMALIZACION > 0;
    
  --garantias reales
    SELECT COUNT(*) INTO LN_GARANTIA_REAL
    FROM CRED_GARANTIAS_REALES
    where NUMERO_CREDITO=C01.NUMERO_OPERACION
    AND NUM_FORMALIZA >0;
      
    SELECT COUNT(*) INTO LN_GARANTIA_PERSONAL_TER
    FROM CRED_GARANTIAS_FIDUCIARIAS F
    WHERE F.NUMERO_CREDITO=C01.NUMERO_OPERACION
    AND F.NUM_FORMALIZA >0
    AND F.NUMERO_ID IN (SELECT SG.CODIGO_NUMERO_ID
                        FROM SOCIOS_GARANTES_DATOS_GENERAL SG
                        WHERE SG.CODIGO_NUMERO_ID = F.NUMERO_ID
                        );
    SELECT COUNT(*) INTO LN_GARANTIA_PREND
    FROM CRED_GARANTIAS_PRENDARIAS
    WHERE  NUMERO_CREDITO = C01.NUMERO_OPERACION
    AND NUM_FORMALIZA >0;
   
    SELECT COUNT(*)INTO LN_GARANTIA_POLIZA
    FROM CRED_GARANTIAS_POLIZAS
    WHERE NUMERO_CREDITO=C01.NUMERO_OPERACION
    AND VALOR_GARANTIA > 0
    AND NUM_FORMALIZA  >0;
   
         
    select count(*) into LN_GARANTIA_AHORRO
    from cred_garantias_cuentas
    where numero_credito =C01.NUMERO_OPERACION
    AND VALOR_GARANTIA > 0;
        
    LN_GARAN_REAL_FINAN := NVL(LN_GARANTIA_AHORRO,0) + NVL(LN_GARANTIA_POLIZA,0) + NVL(LN_GARANTIA_PREND,0) + NVL(LN_GARANTIA_REAL,0);
    
    /*TABLA 12 GARANTES, CODEUDORES O GARANTIAS
    GR Garantias reales y/o financieras
    GP Garantia personal de un tercero
    GT Garantia personal de un tercero y garantia reales y/o financieras
    GQ Garantia quirografaria
    CO Codeudores
    GC Garantia personal de un tercero y codeudor
    */
    SELECT 
    CASE 
       WHEN LN_CODEUDOR >= 1 AND LN_GARAN_REAL_FINAN >= 1 AND  LN_GARANTIA_PERSONAL_TER >= 1 THEN 'GT'
       WHEN LN_CODEUDOR >= 1 AND LN_GARAN_REAL_FINAN >= 1 AND LN_GARANTIA_PERSONAL_TER  = 0 THEN 'GT'
       WHEN LN_CODEUDOR >= 1 AND LN_GARAN_REAL_FINAN = 0  AND LN_GARANTIA_PERSONAL_TER >= 1 THEN 'GC'
       WHEN LN_CODEUDOR = 1  AND LN_GARAN_REAL_FINAN = 0  AND LN_GARANTIA_PERSONAL_TER  = 0 THEN 'CO'
       WHEN LN_CODEUDOR = 0  AND LN_GARAN_REAL_FINAN >= 1 AND LN_GARANTIA_PERSONAL_TER >= 1 THEN 'GT'
       WHEN LN_CODEUDOR = 0  AND LN_GARAN_REAL_FINAN >= 1 AND LN_GARANTIA_PERSONAL_TER  = 0 THEN 'GR'
       WHEN LN_CODEUDOR = 0  AND LN_GARAN_REAL_FINAN = 0  AND LN_GARANTIA_PERSONAL_TER >= 1 THEN 'GP'
       WHEN LN_CODEUDOR = 0  AND LN_GARAN_REAL_FINAN = 0  AND LN_GARANTIA_PERSONAL_TER = 0  THEN 'GQ'
    END GARANTIAS INTO LV_TIPO_GARANTIA_SEPS
    FROM DUAL;
   
    update temp_c01 C1 
    set garantes_garantias=LV_TIPO_GARANTIA_SEPS,
     TIPO_GARANTIA=CASE 
                    WHEN LV_TIPO_GARANTIA_SEPS ='CO' THEN 'CODEUDOR'
                    WHEN LV_TIPO_GARANTIA_SEPS ='GP' THEN 'GARANTIA_PERSONAL'
                    WHEN LV_TIPO_GARANTIA_SEPS ='GT' THEN 
                      CASE WHEN LN_GARANTIA_POLIZA > 0 THEN 'POLIZA-FIDUCIARIA' 
                       ELSE
                      'HIPOTECA-FIDUCIARIA'
                      END  
                    WHEN LV_TIPO_GARANTIA_SEPS ='GC' THEN 'CODEUDOR-FIDUCIARIA'
                    WHEN LV_TIPO_GARANTIA_SEPS ='GR' THEN 
                     CASE WHEN LN_GARANTIA_POLIZA > 0 THEN 'POLIZA' 
                       ELSE
                      'HIPOTECA'
                      END
                    WHEN LV_TIPO_GARANTIA_SEPS ='GQ' THEN 'SIN-GARANTIA'
                  END,
    DESTINO_FINANCIERO = case when DESTINO_FINANCIERO IN ('VH','HG') then 'OT' else DESTINO_FINANCIERO end 
    where C1.NUMERO_OPERACION = c01.NUMERO_OPERACION;
    
    
    
    LV_TIPO_GARANTIA_SEPS :=NULL;
    LN_GARANTIA_AHORRO  :=0;
    LN_CODEUDOR         :=0;
    LN_GARANTIA_POLIZA  :=0;
    LN_GARANTIA_PREND   :=0;
    LN_GARANTIA_PERSONAL_TER :=0;
    LN_GARANTIA_REAL :=0;
    LN_GARAN_REAL_FINAN   :=0;


   end loop;

    --actualiza la informacion del tipo de vivienda a los socios que no tienen ingresado direcciones
    update temp_c01 set TIPO_VIVIENDA='F' where TIPO_VIVIENDA is null;
    
    --actuliza el tipo de vivienda y nivel de estudios en null cuando se trata de personas con RUC
    update temp_c01 set nivel_estudios=null where tipo_identificacion='R';
    update temp_c01 set tipo_vivienda=null  where tipo_identificacion='R';  
    
    --Elimina los creditos que no deben salir en las estructuras.
    delete from temp_c01 where numero_operacion in (select nvl(numero_credito,0) from CRED_EXENTOS_ESTRUC);
 
   --02/12/2021-- Agreg J.A
     update temp_c01  set total_egresos = 50
     where nvl(total_egresos,0)=0;  
    
     update temp_c01 t set 
     t.patrimonio_sujeto= case when (t.total_ingresos-t.total_egresos) > 0 then t.total_ingresos-t.total_egresos
                         else
                           1
                         end  
     where nvl(patrimonio_sujeto,0)<=0;  


 --ejecuta actualizaciones especiales
    for i in (
        select * 
        from SEPS_CAMBIOS_ESPECIALES 
        where fecha_corte=Pd_fechaFinal
        and estructura='C01'
        order by orden
        )
    loop
        lv_orden := i.instruccion;
        BEGIN
          c_sqlstm := dbms_sql.open_cursor;
          dbms_sql.parse ( c_sqlstm, lv_ORDEN, 1 );
          Ok := dbms_sql.execute ( c_sqlstm );
          commit;
        exception when others then
          Ok:=0;
        END;
    end loop; 
    
       
    --valida la estructura
    --valida que existan los tipos de credito
      SELECT count(*)
      into ln_existe 
      FROM TEMP_C01 where tipo_credito is null;
          
      if ln_existe<>0 then
         PV_ERROR:='Existen nulos en el campo TIPO_CREDITO ... total reg.: '||ln_existe;
         return;
      end if;      

    --Valida en que no existen duplicados
      select count(*)
      into ln_existe
      from (
          select tipo_identificacion,identificacion,numero_operacion
          from temp_c01
          group by
          tipo_identificacion,identificacion,numero_operacion
          having count(*)>1
        ) tab ;

    if ln_existe<>0 then
       PV_ERROR:='Existen tipos de identificacion, Identificaciones y numero de operacion duplicadas.. total reg.: '||ln_existe;
       return;
    end if;

    --valida destino geografico
   
    select count(*)
    into ln_existe 
    from temp_c01 
    where destino_geo_provincia||destino_geo_canton||destino_geo_parroquia
    not in 
    (select lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||lpad(codigo_parroquia,2,'0')
    from sifv_parroquias);

    if ln_existe<>0 then
       PV_ERROR:='Existen Destinos Geograficos que no existen en lugares.. .. total reg.: '||ln_existe;
       return;
    end if;    
     
    commit;
    --Valida destinos financieros
    select count(*)
    into ln_existe
    from temp_c01 where destino_financiero not in
    (select distinct codigo from CRED_DESTINO_FINANCIERO_CRE);

    if ln_existe<>0 then
       PV_ERROR:='Existen Destinos Finacieros que no existen en la tabla CRED_DESTINO_FINANCIERO_CRE segun tabla 18 .. total reg.: '||ln_existe;
       return;
    end if;    
    
    --Fecha de concesion no puede ser mayor a la fecha de corte
    select nvl(count(*),0)
    into ln_existe
    from temp_c01
    where trunc(fecha_concesion )>trunc(Pd_fechaFinal);

    if ln_existe<>0 then
       PV_ERROR:='Fecha de concesion no puede ser mayor a la fecha de corte.. total reg.: '||ln_existe;
       return;
    end if;

    --Fecha de vencimiento debe ser mayor a la fecha de concesion
    select nvl(count(*),0)
    into ln_existe
    from temp_c01
    where trunc(fecha_vencimiento)<trunc(fecha_concesion);


    if ln_existe<>0 then
       PV_ERROR:='Fecha de vencimiento debe ser mayor a la fecha de concesion .. total reg.: '||ln_existe;
       return;
    end if;

    --Valor de la operacion debe ser mayor a cero
    select nvl(count(*),0)
    into ln_existe
    from temp_c01
    where valor_operacion<=0;


    if ln_existe<>0 then
       PV_ERROR:='Valor de la operacion debe ser mayor a cero .. total reg.: '||ln_existe;
       return;
    end if;

    -- valida causal de vinculacion.
    select nvl(count(*),0)
    into ln_existe
    from temp_c01 
    where causal_vinculacion not in 
    (select codigo_vinculacion
    from socios_causal_vinculacion_26);

    if ln_existe<>0 then
       PV_ERROR:='Existen Creditos con causal de Vinculacion no valido.. segun la tabla 9 de la seps y la tabla socios_causal_vinculacion_26 del sistema .. total reg.: '||ln_existe;
       return;
    end if;    
/*    --  validacion del tipo de credito
    select nvl(count(*),0)
    into ln_existe
    from temp_c01
    where TIPO_CREDITO NOT IN (SELECT codigo FROM SEPS_T_13_TIPO_CREDITO);
    
    if ln_existe<>0 then
       PV_ERROR:='Tipo de Credito no existe en la tabla 13 de la SEPS .. total reg.: '||ln_existe;
       return;
    end if;*/


    --valida NIVEL DE ESTUDIOS

    select nvl(count(*),0)
    into ln_existe
    from temp_c01
    WHERE TIPO_CREDITO = 'EV'
    AND NIVEL_ESTUDIOS NOT IN ('N','P','S','T','U','G');

    if ln_existe<>0 then
       PV_ERROR:='NIVEL DE ESTUDIOS DIFERENTES A: N,P,S,T,U,G en tipo de credito "EV" .. total reg.: '||ln_existe;
       return;
    end if;


    --valida CLASE DE CREDITO PARA GRUPOS SOLIDARIOS

    select nvl(count(*),0)
    into ln_existe
    from temp_C01
    WHERE CLASE_CREDITO = 'S'
    AND NVL(NUMERO_PARTICIPA_CRED_SOL,0)<=0;

    if ln_existe<>0 then
       PV_ERROR:='NO EXISTE NUMERO DE PARTICIPANTES EN CREDITOS SOLIDARIOS, CLASE_CREDITO="S" .. total reg.: '||ln_existe;
       return;
    end if;
     
    update temp_c01 set
    ACTIVIDAD_ECONOMICA= 'N000000'
    where  TIPO_CREDITO IN ('NM','PN','CO');

    update temp_c01 set
    ACTIVIDAD_ECONOMICA= 'V000000'
    where TIPO_CREDITO IN ('IN');
    
     update temp_c01 set
    ACTIVIDAD_ECONOMICA= 'E000000'
    WHERE  TIPO_CREDITO IN ('EC');


    --VALIDA LAS ACTIVIDADES ECONOMICAS
    SELECT nvl(count(*),0)
    into ln_existe 
    FROM TEMP_C01 
    WHERE NVL(ACTIVIDAD_ECONOMICA,'SIN ACT') NOT IN
    (select CODIGO
    from CRED_ACT_ECO_DEST_CRE
    where NIVEL = 5);    

    if ln_existe<>0 then
       PV_ERROR:='Existen Actividades Economicas no aceptadas en la estructura segun tabla 19. Total Registros: '||ln_existe ;
       return;
    end if;
    

    -- VALIDA TIPOS DE VIVIENDA
    select nvl(count(*),0)
    into ln_existe 
    from temp_c01 
    WHERE tipo_identificacion<>'R'
    AND NVL(TIPO_VIVIENDA,'O') NOT IN
    ('P','N','A','S','F'); 
  

    if ln_existe<>0 then
       
       PV_ERROR:='Existen tipos de vivienda no aceptados. Total Registros: '||ln_existe ;
       return;
    end if;

    -- VALIDA LA ACTVIDAD ECONONICA DEL SUJETO
    select nvl(count(*),0)
    into ln_existe 
    from temp_c01 
    WHERE NVL(ACTIVIDAD_SUJETO,'A') NOT IN 
    (select SUBSTR(codigo,1,3) 
    FROM CONF_ACTIV_ECO_SOCIO
    where nivel =1);    

    if ln_existe<>0 then
       PV_ERROR:='Existen Actividades Economicas del Sujeto no aceptadas en la estructura segun tabla 37. Total Registros: '||ln_existe ;
       return;
    end if;
        
    --VERIFICA QUE LOS CREDITOS CON RUC SEAN SOLO LOS ACEPTADOS EN TIPO DE CREDITO
    select nvl(count(*),0)
    into ln_existe
    from temp_C01
    where tipo_identificacion='R'
    AND tipo_credito in ('NM','VD','EV');

    if ln_existe<>0 then
       PV_ERROR:='Existen RUC con tipo de credito no aceptado.. total: '||ln_existe || ' Reg. Cambiar en CRED_CREDITOS campo: codigo_grupo';
       --return;
    end if;
    --- EN EL CASO Q SALGA ESTE MENSAJE SEPS
    ---El "numero de operacion anterior" no existe en la base de datos de la estructura C01 o no corresponde al "tipo de identificacion del sujeto" e "identificacion del sujeto" reportado previamente.
      UPDATE TEMP_C01 
      SET ESTADO_OPERACION='N',NUMERO_OPERACION_ANT=NULL,
      TIPO_OPERACION ='CDC'
      WHERE NUMERO_OPERACION_ANT 
      IN( SELECT  c.numero_credito 
      FROM  
      (SELECT NUMERO_CREDITO,TRUNC(MAX(FECHA)) FECHA_CANCELACION  from cred_cabecera_pagos_credito GROUP BY NUMERO_CREDITO) 
      CA,temp_c01 c01 ,Cred_Historial_Creditos c
      where TRUNC(c.FECHA_GENERA) = Pd_fechaFinal
      and c01.numero_operacion_ant = c.numero_credito
      and ca.numero_credito = c.numero_credito
      and  TRUNC(CA.FECHA_CANCELACION) BETWEEN Pd_fechaInicial AND Pd_fechaFinal
      AND c.ESTADO_CRED='C'
      and  trunc(c.fecha_credito)  BETWEEN Pd_fechaInicial AND Pd_fechaFinal);
      
   ---Mod J.A 23/03/2021
    update temp_c01 c
     set c.oficina_concesion = (SELECT codigo_super FROM SIFV_SUCURSALES WHERE CODIGO_SUCURSAL =
                        case 
                           when c.codigo_sucursal IN (17,20) then 1  
                           when c.codigo_sucursal IN( 15,21) then 2  
                           when c.codigo_sucursal in (16,18) then 9    
                           when c.codigo_sucursal in (19) then 8 
                           when c.codigo_sucursal in (22) then 13 
                        else   
                         c.codigo_sucursal
                         end
                       )     
     where c.codigo_sucursal in(17,15,16,18,19,20,21,22);
      
      
      
     ---CAMBIOS PARA DICIEMBRE 2019
     --Lili 14-01-2020 las siguientes operaciones de la LOJA no se acojen a la provision porque estan castigadas
    /* UPDATE TEMP_C01 C01 set c01.origen_operacion='L'
     where c01.numero_operacion in (145815,145632,146121,145693,145695,145765);*/
    /* UPDATE TEMP_C01 C01 set c01.OFICINA_CONCESION=1182
     where c01.OFICINA_CONCESION =18768;*/

  
    
    
    
 
    --BORRA LA ESTRUCTURA_ANTERIOR
    DELETE FROM seps_historico_C01
    WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_fechaFinal
    AND ENVIADO_SEPS='N';

    insert into seps_historico_C01
    SELECT Pd_fechaInicial, Pd_fechaFinal, C01.*,'N', SYSDATE,to_number(to_char(Pd_fechaFinal,'mm')), to_number(to_char(Pd_fechaFinal,'yyyy'))
    FROM TEMP_C01 C01;
    COMMIT;

  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Error General: ' || sqlerrm;
    rollback;
  END P_C01;

  --====================================================
  --====================================================
  PROCEDURE P_C02(Pn_CodigoEmpresa     in number,
                  Pd_fechaFinal        in  date,
                  Pv_Error             out varchar2)
  IS
    Ld_fechaInicial        date;
    Lv_fechaInicial        varchar2(20);
    Lv_mes                 varchar2(4):=null;
    Lv_anio                varchar2(4):=null;
    Ln_provision_reducida number(16,2):=0; --JORGE
    lv_error               varchar2(500);
    ln_existe              number:=0;
    Lv_tipo_amortiza       varchar2(2);
    Ln_saldo_total_adeuda  number(16,2):=0;

    LN_TIENE_GARANTIA_C   NUMBER:=0; --JORGE
    LN_TIENE_GARANTIA_R   NUMBER:=0; --JORGE
    LN_TIENE_GARANTIA_G   NUMBER:=0; --JORGE
    --variable para ejecucion dinamica.
    lv_orden               varchar2(2000):=null;
    c_sqlstm               integer;
    Ok                     integer;
    --
    LN_TEA                NUMBER:=0; --jorge
    LN_FRECUENCIA_DE_PAGO number:=0; --jorge
    Ln_provision_requerida number:=0;

  BEGIN
  --RETURN;
    DELETE FROM TEMP_C02 PURGE;

   --prueba
   
    select to_char(Pd_fechaFinal,'mm') into lv_mes from dual;
    select to_char(Pd_fechaFinal,'yyyy') into lv_anio from dual;

    if lv_mes='03' and lv_anio='2016' then
      Ld_fechaInicial:=to_date('01/01/1900','dd/mm/yyyy');
    else
      Lv_fechaInicial:='01/'||Lv_mes||'/'||Lv_anio;
      Ld_fechaInicial:=to_date(Lv_fechaInicial,'dd/mm/yyyy');
    end if;

    --INSERT INTO TEMP_C02
    FOR C02 IN (SELECT
                 TABDAT.TIPO_IDENTIFICACION,
                 TABDAT.IDENTIFICACION,
                 TABCRE.NUMERO_CREDITO NUMERO_OPERACION,
               --  case when TABCRE.NUMERO_CREDITO in (select numero_credito from CRED_TABLA_REPROGRAMA) 
                 --  then ( select tt.calificacion_propia from coopcrea.seps_historico_c02_marzo tt
                   --       where tt.numero_operacion=TABCRE.NUMERO_CREDITO)
                   --else 
                      CASE WHEN VALOR_DEMANDA_JUDICIAL > 0  THEN
                      (select CALIFICACION from CRED_CALIFICACION_CARTERA  ca
                       where ca.CODIGO_GRUPO = TABDAT.CODIGO_GRUPO
                        and ca.dias_declara_vencido =tabcre.dias_gracia 
                        and (case when dias_morocidad > (select dias_max from cred_calificacion_cartera c
                                                      where c.codigo_grupo = TABDAT.CODIGO_GRUPO
                                                      and c.dias_declara_vencido =tabcre.dias_gracia 
                                                      and c.calificacion = 'D')
                              then dias_morocidad
                         else
                         (select dias_max from cred_calificacion_cartera c
                          where c.codigo_grupo = TABDAT.CODIGO_GRUPO 
                         and c.dias_declara_vencido =tabcre.dias_gracia 
                          and c.calificacion = 'D'
                         )
                         end
                        )BETWEEN dias_min AND dias_max
                       )
                      ELSE
                         CASE WHEN TABDAT.CREDITO_REESTRUCTURADO in('E') AND TABDAT.DOCUMENTO_ANTERIOR_CREDITO IS NOT NULL THEN
                         (select CALIFICACION from CRED_CALIFICACION_CARTERA  ca 
                          where ca.codigo_grupo= tabdat.codigo_grupo
                          and ca.dias_declara_vencido =tabcre.dias_gracia 
                          and  F_CALIFICA_REESTRUCTURADA(Pd_fechaFinal ,TABCRE.NUMERO_CREDITO) BETWEEN dias_min AND dias_max)
                         ELSE (select CALIFICACION from CRED_CALIFICACION_CARTERA  ca
                               where CA.CODIGO_GRUPO=TABDAT.CODIGO_GRUPO
                                and ca.dias_declara_vencido =tabcre.dias_gracia 
                                and nvl(DIAS_MOROCIDAD,0) BETWEEN dias_min AND dias_max)
                         END
                      --END 
                      end  CALIFICACION_PROPIA,

                null CALIFICACION_HOMOLOGADA,TABCRE.TASA TASA_INTERES,
                 VALOR_POR_VENCER_1_30,VALOR_POR_VENCER_31_90,VALOR_POR_VENCER_91_180,VALOR_POR_VENCER_181_360,VALOR_POR_VENCER_MAS_360,
                 VALOR_NO_DEVENGA_1_30,VALOR_NO_DEVENGA_31_90,VALOR_NO_DEVENGA_91_180,VALOR_NO_DEVENGA_181_360,VALOR_NO_DEVENGA_MAS_360,
                 VALOR_VENCIDO_1_30,VALOR_VENCIDO_31_90,VALOR_VENCIDO_91_180,VALOR_VENCIDO_181_360,VALOR_VENCIDO_MAS_360,
                 VALOR_VENCIDO_181_270,VALOR_VENCIDO_MAS_270,
                 VALOR_VENCIDO_91_270,VALOR_VENCIDO_271_360,VALOR_VENCIDO_361_720,VALOR_VENCIDO_MAS_720,
                 nvl(TABDAT.notificacionessal+TABDAT.gestion_cobrosal,0) VALOR_GTOS_RECUP_CART_EXTJUD,
                 nvl(TABDAT.costos_judicialessal,0) VALOR_GTOS_RECUP_CART_JUD,
                 TABDAT.INTERES_ORDINARIO,TABCRE.INTERES_SOBRE_MORA,TABCRE.VALOR_DEMANDA_JUDICIAL,TABCRE.VALOR_CARTERA_CASTIGADA,
                 --================
                case when tabcre.VALOR_CARTERA_CASTIGADA > 0
                then 1
                else

                 --PARA ASIGNAR LA CALIFICACION DEL 30/04/2020
                                  --SOLICITA MLEON PARA PROVISION AL 30/06/2020
                 /*case when TABCRE.NUMERO_CREDITO in (select bb.numero_credito from CRED_TABLA_REPROGRAMA bb , cred_creditos cr
                                   where cr.numero_credito=bb.numero_credito
                                   and cr.fecha_credito<=to_date('30-06-2020','dd-mm-yyyy'))
                    then 
                     (  select
                        CASE WHEN TABDAT.CREDITO_REESTRUCTURADO in('E') AND TABDAT.DOCUMENTO_ANTERIOR_CREDITO IS NOT NULL THEN
                         round((TOTAL_DEUDA*(select ca.porcentaje_coop from CRED_CALIFICACION_CARTERA  ca where ca.codigo_grupo= tabdat.codigo_grupo
                           and  COOPCREA.F_CALIFICA_REESTRUCTURADA(to_date('30-06-2020','dd-mm-yyyy') ,TABCRE.NUMERO_CREDITO) BETWEEN dias_min AND dias_max)/100),2)
                        else
                      round((TOTAL_DEUDA*PORCENTAJE_COOP/100),2) 
                      end                     
                      from cred_calificacion_cartera  ca
                      where ca.codigo_grupo = tabdat.codigo_grupo
                      --and nvl((select dias_morocidad from coopcrea.seps_historico_c02_marzo tt where tt.numero_operacion=TABCRE.NUMERO_CREDITO
                      and nvl((select dias_morocidad from coopcrea.seps_historico_c02_junio2020 tt where tt.numero_operacion=TABCRE.NUMERO_CREDITO --cambio solicita M.LEON para que tome historico de Junio 
                      --seps_historico_c02_junio2020
                      ),dias_morocidad) BETWEEN dias_min AND dias_max
                    )
                    else*/--cambio hasta aqui borrar si se quiere quitar la asignacion por fecha
                    
                    
                    --CRED_REPROGRAMACION_CREDITOS
                                  --SOLICITA MLEON PARA PROVISION AL 30/06/2020 EN CREDITO REPROGRAMADOS DESDE SEPTIEMBRE
                 /*
                 case when TABCRE.NUMERO_CREDITO in (select bb.numero_credito from CRED_TABLA_REPROGRAMA bb , cred_creditos cr
                                   where cr.numero_credito=bb.numero_credito
                                   AND bb.estado='R'
                                   and cr.fecha_credito<=to_date('30-06-2020','dd-mm-yyyy'))
                    then 
                     (  select
                        CASE WHEN TABDAT.CREDITO_REESTRUCTURADO in('E') AND TABDAT.DOCUMENTO_ANTERIOR_CREDITO IS NOT NULL THEN
                         round((TOTAL_DEUDA*(select ca.porcentaje_coop from CRED_CALIFICACION_CARTERA  ca 
                         where ca.codigo_grupo= tabdat.codigo_grupo
                          and ca.dias_declara_vencido =tabcre.dias_gracia 
                          and  COOPCREA.F_CALIFICA_REESTRUCTURADA(to_date('30-06-2020','dd-mm-yyyy') ,TABCRE.NUMERO_CREDITO) BETWEEN dias_min AND dias_max)/100),2)
                        else
                      round((TOTAL_DEUDA*PORCENTAJE_COOP/100),2) 
                      end                     
                      from cred_calificacion_cartera  ca
                      where ca.codigo_grupo = tabdat.codigo_grupo
                       and ca.dias_declara_vencido =tabcre.dias_gracia 
                      --and nvl((select dias_morocidad from coopcrea.seps_historico_c02_marzo tt where tt.numero_operacion=TABCRE.NUMERO_CREDITO
                      and nvl((select dias_morocidad from coopcrea.seps_historico_c02_junio2020 tt where tt.numero_operacion=TABCRE.NUMERO_CREDITO --cambio solicita M.LEON para que tome historico de Junio 
                      --seps_historico_c02_junio2020
                      ),dias_morocidad) BETWEEN dias_min AND dias_max
                    )
                    else--cambio hasta aqui borrar si se quiere quitar la asignacion por fecha*/
                ( select
                    case when PORCENTAJE_COOP is null then
                      case when calificacion in ('E')  then  TOTAL_DEUDA
                      when calificacion in ('A1') then round((TOTAL_DEUDA*PORCENTAJE_MIN/100),2)
                      else  round((TOTAL_DEUDA* ((((PORCENTAJE_MAX-PORCENTAJE_MIN)/(DIAS_MAX-DIAS_MIN))) * (dias_morocidad - DIAS_MIN) + PORCENTAJE_MIN )/100),2)
                      end
                    else
                      CASE WHEN TABDAT.CREDITO_REESTRUCTURADO in('E') AND TABDAT.DOCUMENTO_ANTERIOR_CREDITO IS NOT NULL THEN
                         round((TOTAL_DEUDA*(select ca.porcentaje_coop 
                         from CRED_CALIFICACION_CARTERA  ca 
                         where ca.codigo_grupo= tabdat.codigo_grupo
                          and ca.dias_declara_vencido =tabcre.dias_gracia 
                          and  COOPCREA.F_CALIFICA_REESTRUCTURADA(Pd_fechaFinal ,TABCRE.NUMERO_CREDITO) BETWEEN dias_min AND dias_max)/100),2)
                        else
                      round((TOTAL_DEUDA*PORCENTAJE_COOP/100),2) end 
                    end
                  from cred_calificacion_cartera  ca
                  where ca.codigo_grupo = tabdat.codigo_grupo
                  and ca.dias_declara_vencido =tabcre.dias_gracia 
                  and dias_morocidad BETWEEN dias_min AND dias_max
                --)end end  PROVISION_ESPECIFICA,
              )end PROVISION_ESPECIFICA,


                 0 PROVISION_CONST_AUTOLIQ,
                 round(nvl((select max(TI1.TEA)
                 from  CRED_REGISTRA_TASA_TIR_TEA TI1 WHERE  TI1.NUMERO_CREDITO = TABCRE.NUMERO_CREDITO
                 and  FECHA_GENERACION IN (SELECT MAX(FECHA_GENERACION)
                 FROM CRED_REGISTRA_TASA_TIR_TEA TE
                 WHERE TE.NUMERO_CREDITO=TABCRE.NUMERO_CREDITO
                 and  TEA >0)), tabdat.tasa_interes),2)tea,
               -- F_TEA(TABCRE.numero_credito)

               case when tabcre.VALOR_CARTERA_CASTIGADA > 0
                then 1
                else
                ( select
                    case when PORCENTAJE_COOP is null then
                      case when calificacion in ('E')  then  TOTAL_DEUDA
                      when calificacion in ('A1') then round((TOTAL_DEUDA*PORCENTAJE_MIN/100),2)
                      else  round((TOTAL_DEUDA* ((((PORCENTAJE_MAX-PORCENTAJE_MIN)/(DIAS_MAX-DIAS_MIN))) * (dias_morocidad - DIAS_MIN) + PORCENTAJE_MIN )/100),2)
                      end
                    else
                      round((TOTAL_DEUDA*PORCENTAJE_COOP/100),2)
                    end
                  from cred_calificacion_cartera  ca
                  where ca.codigo_grupo = tabdat.codigo_grupo
                  and ca.dias_declara_vencido =tabcre.dias_gracia 
                  and dias_morocidad BETWEEN dias_min AND dias_max
                )end PROVISION_CONSTITUIDA,
                 0 PROVISION_REQUERIDA,
                 --Mod 12082020
                 F_OBTIENE_TIPO_OPERACION(Pd_fechaFinal,TABCRE.NUMERO_CREDITO)TIPO_OPERACION,
                 --
                 NULL OBJETO_FIDEICOMISO,0 PRIMA_DESCUENTO,
                  nvl((select round(sum(capitalcal+ interescal+rubroscal),2)
                  from cred_tabla_amortiza_variable h
                  WHERE NUMERO_CREDITO=TABCRE.NUMERO_CREDITO
                  and ordencal in (select max( ordencal ) from cred_tabla_amortiza_variable v
                                where TRUNC(fecfincal) BETWEEN Ld_fechaInicial AND Pd_fechaFinal
                                and NUMERO_CREDITO=TABCRE.NUMERO_CREDITO)
                  AND TRUNC(fecfincal) BETWEEN Ld_fechaInicial AND Pd_fechaFinal
                  and estadocal <> 'R'
                  ),0) CUOTA_CREDITO,

                  CASE WHEN tabcre.VALOR_CARTERA_CASTIGADA>0 THEN
                  NVL((SELECT max(trunc(fecha_castigo)) FROM cred_castigo_cartera
                   where numero_credito=TABCRE.NUMERO_CREDITO
                  -- and trunc(fecha_castigo)<=Pd_fechaFinal
                   and estado_nuevo='S'),to_date('01/01/2000','dd/mm/yyyy'))
                  ELSE NULL END FECHA_CASTIGO,
                  nvl((select MAX(TRUNC(FECHA)) from CRED_DETALLE_PAGOS_CREDITO
                  WHERE NUMERO_CREDITO=TABCRE.NUMERO_CREDITO
                  AND TRUNC(FECHA) <= Pd_fechaFinal), TABCRE.FECHA_CREDITO)
                  FECHA_ULT_CUOTA_PAGADA,

                 CODIGO_SUCURSAL,TABDAT.CODIGO_SOCIO,TOTAL_DEUDA,
                 DIAS_MOROCIDAD,TABDAT.CODIGO_GRUPO,
                 periodicidad_pago,tab_amortiza,
                 (select CALIFICACION from CRED_CALIFICACION_CARTERA  ca
                   where CA.CODIGO_GRUPO=TABDAT.CODIGO_GRUPO
                   --and ca.dias_declara_vencido =tabcre.dias_gracia 
                   and ca.fecha_inicio<=to_date('30/11/2020','dd/mm/yyyy')
                   And nvl((SELECT MAX( REP.DIASMORACAL) FROM CRED_TABLA_REPROGRAMA REP
                        WHERE REP.NUMERO_CREDITO =TABCRE.NUMERO_CREDITO),0) BETWEEN dias_min AND dias_max
                   )CALIFICACION_REPROGRAMA
                FROM
                (
                    SELECT CC.CODIGO_SUCURSAL,CC.CODIGO_SOCIO, CC.NUMERO_CREDITO,CC.CODIGO_PRODUCTO,cc.JUDICIAL,
                           (select max(sd.MCLI_CALLE_PRIN||' '||sd.MCLI_NUMEROCASA||' '||sd.MCLI_CALLE_SECU) from SOCIOS_DIRECCIONES SD WHERE
                               SD.CODIGO_SOCIO= CC.CODIGO_SOCIO) AS DIRECCION,
                           S.CODIGO_IDENTIFICACION AS TIPO_IDENTIFICACION,
                           S.MCLI_NUMERO_ID AS IDENTIFICACION,
                           S.MCLI_SEXO AS SEXO, S.CODIGO_ESTADO_CIVIL AS ESTADOCIV,
                           case when s.codigo_identificacion = 'R' then s.mcli_razon_social else
                           (S.MCLI_APELLIDO_PAT||' '||S.MCLI_APELLIDO_MAT||' '||S.MCLI_NOMBRES)
                           end  AS NOMBRE,costos_judicialessal,notificacionessal,gestion_cobrosal,
                           cc.CODIGO_GRUPO,
                           decode(cd.tab_amortiza,'P','FR','AL') tab_amortiza,
                           cc.codigo_perioc periodicidad_pago,
                           cc.interessal +nvl(cc.interes_1_sal,0) INTERES_ORDINARIO,
                           cd.tasa_interes,CREDITO_REESTRUCTURADO,DOCUMENTO_ANTERIOR_CREDITO,
                           CC.DIAS_EM DIAS_MOROCIDAD

                     FROM SOCIOS S,CRED_CREDITOS CD, CRED_HISTORIAL_CREDITOS CC
                     WHERE  TRUNC(CC.FECHA_GENERA)=Pd_fechaFinal
                     AND CC.NUMERO_CREDITO = CD.NUMERO_CREDITO
                     AND S.CODIGO_SOCIO = CC.CODIGO_SOCIO
                   --  and cc.numero_credito=132181
                     AND CC.ESTADO_CRED='L'
                ) TABDAT
                ,

               (
              SELECT
              TH.VALOR_REAL,TH.NUMERO_CREDITO,TH.TASA,
              (
              SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)CODIGO_GRUPO,

                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,0,30,'I'),0)    VALOR_POR_VENCER_1_30,
                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,30,90,'I'),0)   VALOR_POR_VENCER_31_90,
                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'I'),0)  VALOR_POR_VENCER_91_180,
                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,360,'I'),0) VALOR_POR_VENCER_181_360,
                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,9999999,'I'),0)  VALOR_POR_VENCER_MAS_360,

                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,0,30,'D'),0)    VALOR_NO_DEVENGA_1_30,
                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,30,90,'D'),0)   VALOR_NO_DEVENGA_31_90,
                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'D'),0)  VALOR_NO_DEVENGA_91_180,
                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,360,'D'),0) VALOR_NO_DEVENGA_181_360,
                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,9999999,'D'),0) VALOR_NO_DEVENGA_MAS_360,

                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO, 0,30,'E'),0)VALOR_VENCIDO_1_30,
                 NVL(F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,30,90,'E'),0)VALOR_VENCIDO_31_90,

                 NVL(CASE (
                 SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                     WHEN 1 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')
                     when 2 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')
                     when 4 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')
                     when 6 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')
                     WHEN 7 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')
                     when 8 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')
                     when 22 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')
                     when 42 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')
                     when 24 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')
                     when 44 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,180,'E')

                END,0) VALOR_VENCIDO_91_180,

                 NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                     WHEN 1 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,360,'E')
                     when 4 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,360,'E')
                     when 6 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,360,'E')
                     when 7 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,360,'E')
                     WHEN 8 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,360,'E')
                     when 24 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,360,'E')
                     when 44 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,360,'E')

                 END,0) VALOR_VENCIDO_181_360,

                 NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                     WHEN 1 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,99999,'E')
                     when 4 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,99999,'E')
                     when 6 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,99999,'E')
                     when 7 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,99999,'E')
                     WHEN 8 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,99999,'E')
                     when 24 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,99999,'E')
                     when 44 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,99999,'E')

                 END,0) VALOR_VENCIDO_MAS_360,

                 NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                     when 2   THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,270,'E')
                     when 22 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,270,'E')
                     when 42 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,180,270,'E')

                 END,0) VALOR_VENCIDO_181_270,

                 NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                     when 2   THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,270,99999,'E')
                     when 22 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,270,99999,'E')
                     when 42 THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,270,99999,'E')

                 END,0) VALOR_VENCIDO_MAS_270,

                 NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                     when 3   THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,90,270,'E')
                 END,0) VALOR_VENCIDO_91_270,

                 NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                     when 3   THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,270,360,'E')
                 END,0) VALOR_VENCIDO_271_360,

                 NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                     when 3  THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,360,720,'E')
                 END,0) VALOR_VENCIDO_361_720,

                 NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                     when 3   THEN F_CLASIFICA_CARTERA (Pd_fechaFinal ,TH.NUMERO_CREDITO,720,99999,'E')
                  END,0) VALOR_VENCIDO_MAS_720,

                 ROUND(sum(TH.INTERES_SOBRE_MORA),2) INTERES_SOBRE_MORA,
                 SUM(CASE WHEN TH.JUDICIAL  IN('S') THEN TH.SCAPITAL ELSE 0 END) AS VALOR_DEMANDA_JUDICIAL,
                 SUM(CASE WHEN TH.CASTIGADA IN('S') THEN TH.SCAPITAL ELSE 0 END) AS VALOR_CARTERA_CASTIGADA,
                 TRUNC(MAX(FECHA_CREDITO)) FECHA_CREDITO,

                 SUM(CASE WHEN TH.ESTADO_CARSEG IN('I') THEN TH.SCAPITAL ELSE 0 END) AS TOTAL_X_VENCER,
                 SUM(CASE WHEN TH.ESTADO_CARSEG IN('D') THEN TH.SCAPITAL ELSE 0 END) AS NO_DEVENGA,
                 SUM(CASE WHEN TH.ESTADO_CARSEG IN('E') THEN TH.SCAPITAL ELSE 0 END) AS TOTAL_VENCIDO,

                 SUM(CASE WHEN TH.ESTADO_CARSEG IN('I')
                 OR (TH.ESTADO_CARSEG IN('D'))
                 OR (TH.ESTADO_CARSEG IN('E'))
                 THEN TH.SCAPITAL ELSE CASE WHEN TH.ESTADO_CARSEG IN('S') THEN 1 END
                  END) AS TOTAL_DEUDA,
                  max(dias_gracia)dias_gracia

                  FROM(
                        SELECT CC.NUMERO_CREDITO, CH.ESTADO_CARSEG, SUM(CAPITAL) AS SCAPITAL,
                               MAX(CC.CODIGO_SUCURSAL) AS SUCURSAL,
                               MAX(CC.MONTO_REAL)VALOR_REAL,
                               MAX(CC.CODIGO_GRUPO) AS CODGRUPO,
                               MAX(CC.CODIGO_PERIOC) AS PERIODO,
                               MAX(CC.TASA_INTERES) AS TASA,
                               MAX(CC.CODIGO_USUARIO) AS CODIGO_USUARIO,
                               MAX(CC.OFICRE) AS CODIGO_OFICIAL,
                               SUM(CH.MORACT) AS INTERES_SOBRE_MORA,
                               MAX(CC.NUM_CUOTAS) AS PLAZO,
                               MAX(CH.ESTADO_CARSEG) CASTIGADA, MAX(CC.JUDICIAL) JUDICIAL,
                               max(cc.fecha_credito) FECHA_CREDITO,
                               max(ch.dias_gracia)dias_gracia
                          FROM CRED_HISTORIAL_CREDITOS CC, CRED_HISTORIAL_REC_CARTERA CH
                         WHERE  trunc(CH.FGENERA) = Pd_fechaFinal
                           AND trunc(CC.FECHA_GENERA)=Pd_fechaFinal
                           AND  CC.NUMERO_CREDITO = CH.NUMERO_CREDITO
                           AND (ESTADO_CRED='L')
                           AND CC.CODIGO_EMPRESA=Pn_CodigoEmpresa
                           AND CC.CANT_SOLI>0
--                            AND CC.NUMERO_CREDITO=124440
                        --   and cc.numero_credito=132181                  
                         GROUP BY CC.NUMERO_CREDITO, CH.ESTADO_CARSEG
                    )TH
                    GROUP BY TH.NUMERO_CREDITO,TH.VALOR_REAL,TH.CODGRUPO, TH.PERIODO, TH.TASA, TH.CODIGO_USUARIO, TH.CODIGO_OFICIAL, TH.PLAZO

                ) TABCRE
                WHERE TABCRE.NUMERO_CREDITO = TABDAT.NUMERO_CREDITO
            )
    LOOP
         --jorge inicio provision especifica y reducida
         -- SI TIENE GARANTIA DE CERTIFICADOS

            SELECT nvl(SUM(VALOR_GARANTIA),0)
            INTO LN_TIENE_GARANTIA_C
            FROM CRED_GARANTIAS_POLIZAS
            WHERE NUMERO_CREDITO=c02.NUMERO_OPERACION
            AND NUM_FORMALIZA >0;

        -- SI TIENE GARANTIA REAL
            SELECT nvl(COUNT(*),0)
            INTO LN_TIENE_GARANTIA_R
            FROM CRED_GARANTIAS_REALES
            WHERE NUMERO_CREDITO=c02.NUMERO_OPERACION
            AND NUM_FORMALIZA >0;

         -- SI TIENE GARANTIA FIDUCIARIA

            SELECT nvl(COUNT(*),0)
            INTO LN_TIENE_GARANTIA_G
            FROM CRED_GARANTIAS_FIDUCIARIAS
            WHERE NUMERO_CREDITO=c02.NUMERO_OPERACION
            AND NUM_FORMALIZA >0;
          
         -- PROVISION_CONSTITUIDA,*/
                    
          
       insert into TEMP_C02 values (
            C02.TIPO_IDENTIFICACION, C02.IDENTIFICACION, C02.NUMERO_OPERACION, C02.DIAS_MOROCIDAD,
            C02.CALIFICACION_PROPIA, C02.CALIFICACION_HOMOLOGADA,
            C02.tea,
            C02.tab_amortiza,
            C02.VALOR_POR_VENCER_1_30,C02.VALOR_POR_VENCER_31_90, C02.VALOR_POR_VENCER_91_180, C02.VALOR_POR_VENCER_181_360,
            C02.VALOR_POR_VENCER_MAS_360, C02.VALOR_NO_DEVENGA_1_30, C02.VALOR_NO_DEVENGA_31_90, C02.VALOR_NO_DEVENGA_91_180,
            C02.VALOR_NO_DEVENGA_181_360, C02.VALOR_NO_DEVENGA_MAS_360,
            C02.VALOR_VENCIDO_1_30, C02.VALOR_VENCIDO_31_90, C02.VALOR_VENCIDO_91_180, C02.VALOR_VENCIDO_181_360,C02.VALOR_VENCIDO_MAS_360,
            C02.VALOR_VENCIDO_181_270,C02.VALOR_VENCIDO_MAS_270,
            C02.VALOR_VENCIDO_91_270, C02.VALOR_VENCIDO_271_360, C02.VALOR_VENCIDO_361_720,C02.VALOR_VENCIDO_MAS_720,
            C02.TOTAL_DEUDA,
            NULL ,
            C02.VALOR_GTOS_RECUP_CART_EXTJUD, C02.VALOR_GTOS_RECUP_CART_JUD,
            C02.INTERES_ORDINARIO, C02.INTERES_SOBRE_MORA,C02.VALOR_DEMANDA_JUDICIAL,
            C02.VALOR_CARTERA_CASTIGADA, C02.FECHA_CASTIGO,c02.provision_especifica,Ln_provision_requerida,C02.PROVISION_CONSTITUIDA,C02.TIPO_OPERACION,
            C02.OBJETO_FIDEICOMISO, C02.PRIMA_DESCUENTO, C02.CUOTA_CREDITO,
            C02.FECHA_ULT_CUOTA_PAGADA, C02.CODIGO_SUCURSAL, C02.CODIGO_SOCIO, C02.CODIGO_GRUPO,C02.CALIFICACION_REPROGRAMA);
    end loop;

    /*--AREG. 01SEP2020 
         PK_ESTRUCTURA_SEPS.P_PRIMERA_FASE_DIFERIMIENTO(Pd_fechaFinal,
                                                        lv_error);
        if lv_error is not null then
         pv_error:='PK_ESTRUCTURA_SEPS.P_PRIMERA_FASE_DIFERIMIENTO'||lv_error;
         return;
        end if;
    ---*/
    -- Lili 08-04-2020
    --se aumenta este cambio para las calificacion y provisiones al 22 de marzo
    
    /*SE AUMENTA POR SOLICITUD M.LEON 02/07/2020 CALIFICACION AL 22 DE */
    --update coopcrea.TEMP_C02 gg set gg.calificacion_propia=nvl(( select tt.calificacion_propia from coopcrea.seps_historico_c02_marzo tt
    /*update coopcrea.TEMP_C02 gg set gg.calificacion_propia=nvl(( select tt.calificacion_propia from coopcrea.seps_historico_c02_junio2020 tt
                                                    where tt.numero_operacion=gg.numero_operacion),gg.calificacion_propia)
     where gg.numero_operacion in (select bb.numero_credito from CRED_TABLA_REPROGRAMA bb , cred_creditos cr
                                   where cr.numero_credito=bb.numero_credito
                                   and cr.fecha_credito<=to_date('30-06-2020','dd-mm-yyyy'));*/ --se comenta por solicitud de D. Duran.
                                  -- and cr.fecha_credito<=to_date('31-07-2020','dd-mm-yyyy'));--MLEON 03082020
     commit;
     ---fin cambio Juan 11-05-2020
    --jorge calificacion homologada

    for m in (
        select t.identificacion, t.codigo_grupo, max(t.calificacion_propia) homologada
        from TEMP_C02 t,
        (
               select identificacion, codigo_grupo, count(numero_operacion )
               from TEMP_C02 having count(numero_operacion ) > 1
               group by identificacion, codigo_grupo
        ) g
        where t.identificacion = g.identificacion
          and t.codigo_grupo = g.codigo_grupo
        group by t.identificacion, t.codigo_grupo
        order by 1,2, 3 desc
    ) loop
           update TEMP_C02 set calificacion_homologada = m.homologada
           where identificacion = m.identificacion and codigo_grupo = m.codigo_grupo;
    end loop;

 

    --actualiza la forma de cancelacion en null cuando es la primera carga.
    if lv_mes='03' and lv_anio='2016' then
       update temp_c02 set forma_cancelacion=null;
    end if;

    ---
    PK_ESTRUCTURA_SEPS.P_GENERA_PROVISION_CONSTITUIDA(Pn_CodigoEmpresa,
                                                       Pd_fechaFinal,
                                                       lv_error);
    if lv_error is not null then
       pv_error:='Error en genera provision constituida: '||lv_error;
       return;
    end if;
    -- eliminar
    /*
    update temp_c02  c
    set PROVISION_ESPECIFICA = PROVISION_ESPECIFICA *20/100
    where c.numero_operacion  IN( select numero_credito  from cred_creditos
    where NUMERO_CREDITO_ANTERIOR like'%PROF-%');

    update temp_c02  c---ELECTRO PAUTE
    set PROVISION_ESPECIFICA = PROVISION_ESPECIFICA *20/100
    where c.numero_operacion between 115340 and 115362 ;

    update temp_c02  c---MACODES
    set PROVISION_ESPECIFICA = PROVISION_ESPECIFICA *20/100
    where c.numero_operacion between 109864 and 109873 ;
    --guritave----
    update temp_c02  c
    set PROVISION_ESPECIFICA = PROVISION_ESPECIFICA *10/100
    where c.numero_operacion IN (SELECT NUMERO_CREDITO FROM CRED_CREDITOS WHERE DOCUMENTO_ANTERIOR_CREDITO LIKE 'GURI%'
    );
*/
-- fin eliminar
    /* update temp_c02 set provision_constituida=1
     where FECHA_CASTIGO is not null and VALOR_CARTERA_CASTIGADA >1;

     update temp_c02 set provision_constituida=provision_especifica
     where provision_constituida < =0
     and forma_cancelacion is null;

     update temp_c02 set provision_constituida=SALDO_TOTAL
     where provision_constituida > SALDO_TOTAL
     and forma_cancelacion is null;
    commit;*/


--me
    --actualiza las provision especifica en caso de que existan filas en la tabla
   /* select count(*)
    into ln_existe
    from cred_C02_prov_const
    where provision_especifica>=0
    and  trunc(FECHA_CORTE)=Pd_fechaFinal;

    if ln_existe>0 then
        update temp_c02 t
        set provision_especifica=0;

        update temp_c02 t
        set provision_especifica=(select MAX(provision_especifica) from cred_C02_prov_const where fecha_corte=Pd_fechaFinal
        and numero_credito=t.numero_operacion)
        where numero_operacion in
        (select numero_credito
        from cred_C02_prov_const
        where fecha_corte=Pd_fechaFinal
        and provision_especifica>=0);
    end if;*/
    commit;

 


    --LLAMA A VALIDAR EL TOTAL DE LA CARTERA
    PK_ESTRUCTURA_SEPS.P_VALIDA_TOTAL_CARTERA(Pd_FechaFinal,lv_error);
    if length(lv_error)>0 then
       pv_error:=lv_error;
    end if;


   PK_ESTRUCTURA_SEPS.P_CORRIGE_CALIFICACION_PROPIA(lv_error);
   if length(lv_error)>0 then
       pv_error:=lv_error;
   end if;


  --VALIDA CALIFICACION PROPIA

      /*Si el tipo de credito (estructura R02) corresponde a los codigos: ?CM?, ?NM?, ?VD?,?MD?, ?EV?,
    y si existe un saldo mayor a cero en cualquier campo de valores vencidos
    no puede existir una calificacion propia: ?A1?, ?A2?, ?A3?.*/

  SELECT nvl(count(*),0)
         into ln_existe
  FROM (
    SELECT IDENTIFICACION, NUMERO_OPERACION,
    (SELECT TIPO_CREDITO FROM
    (
    SELECT TIPO_CREDITO,NUMERO_OPERACION,IDENTIFICACION FROM SEPS_HISTORICO_C01 where ENVIADO_SEPS='S'
    UNION
    SELECT TIPO_CREDITO,NUMERO_OPERACION,IDENTIFICACION FROM TEMP_C01
    )
    WHERE identificacion=R.IDENTIFICACION AND NUMERO_OPERACION=R.NUMERO_OPERACION
    ) TIPO_CREDITO,
    CALIFICACION_PROPIA,
    VALOR_VENCIDO_1_30+VALOR_VENCIDO_31_90+VALOR_VENCIDO_91_180+VALOR_VENCIDO_181_360+VALOR_VENCIDO_MAS_360+
    VALOR_VENCIDO_181_270+VALOR_VENCIDO_MAS_270+VALOR_VENCIDO_91_270+VALOR_VENCIDO_271_360
    +VALOR_VENCIDO_361_720+VALOR_VENCIDO_MAS_720 VALOR_VENCIDO
    FROM TEMP_C02 R
  ) WHERE VALOR_VENCIDO>0 AND CALIFICACION_PROPIA IN ('A1','A2','A3');



  if ln_existe>0 then
    PV_ERROR:='No cumple el control de Calificacion Propia A1 A2 A3 total creditos: ' || ln_existe;
    --return;
  end if;


    --ACTUALIZO LOS CREDITOS Q SERAN CASTIGADOS EL PROXIMO MES. SE ACTUALIZA EL CAMPO PROVISION CONSTITUIDA POR LA PROVISION REQUERIDA
    --actualiza los valores por demanda judicial
    --COMENTADO JORGE
     /*
    update temp_C02 t
    set Valor_Demanda_Judicial=nvl((select capitalsal
    --nvl((select capitalsal+interessal+morasal+rubrossal+costos_judicialessal+notificacionessal+gestion_cobrosal
    from cred_historial_creditos b
    where trunc(fecha_genera)=Pd_fechaFinal
    AND b.judicial='S'
    and numero_credito=t.numero_operacion),0)
    where numero_operacion in
    (select numero_credito from cred_historial_creditos b where trunc(fecha_genera)=Pd_fechaFinal
    AND b.judicial='S');*/

    --COMENTADO JORGE
    /*
    update TEMP_C02
    set provision_constituida=provision_especifica
    where numero_operacion in (select numero_credito from cred_creditos where codigo_grupo=3);
    commit;
    */

    --actualiza la calificacion propia si esta en demanda el credito. mv. 11-05/2016
--    update temp_c02 set calificacion_propia='D' where valor_demanda_judicial>0;
--    COMMIT;
    --

    /*
    Si el valor de este campo es mayor a cero, entonces la calificacion propia debe ser ?E?
    y debe colocarse el valor de 1 (un dolar) en la casilla que corresponda a cartera vencida,
    dependiendo del tipo de credito:
    */

    --ACTUALIZA CREDITOS COMERCIALES
    update TEMP_C02
    set CALIFICACION_PROPIA='E',
    VALOR_VENCIDO_MAS_360=1
    WHERE FECHA_CASTIGO IS NOT NULL
    AND CODIGO_GRUPO = 1;



    --ACTUALIZA CREDITOS DE CONSUMO PRIORITARIO "PN"
    update TEMP_C02
    set CALIFICACION_PROPIA='E',
    VALOR_VENCIDO_MAS_270=1
    WHERE FECHA_CASTIGO IS NOT NULL
    AND CODIGO_GRUPO = 2;


    --ACTUALIZA CREDITOS DE INMOBILIARIO "IN"
    update TEMP_C02
    set CALIFICACION_PROPIA='E',
    VALOR_VENCIDO_MAS_720=1
    WHERE FECHA_CASTIGO IS NOT NULL
    AND CODIGO_GRUPO = 3;


    --ACTUALIZA CREDITOS DE MICROCREDITO "MM","MS","MA"
    update TEMP_C02
    set CALIFICACION_PROPIA='E',
    VALOR_VENCIDO_MAS_360=1
    WHERE FECHA_CASTIGO IS NOT NULL
    AND CODIGO_GRUPO = 4;



--return;----
  -- fin VALIDA CALIFICACION PROPIA

     --ejecuta actualizaciones especiales
  --===================================CREDITOS CANCELADOS===================

   insert into TEMP_C02
   SELECT TIPO_ID, IDEN,numero_credito,DIAS_MORA,
      (select calificacion
        from cred_calificacion_cartera  ca
        where ca.codigo_grupo = cod_grupo
        and DIAS_MORA BETWEEN dias_min AND dias_max
        and fecha_inicio in (select max(fecha_inicio) from cred_calificacion_cartera ca
                             where ca.codigo_grupo = cod_grupo
                             and nvl(DIAS_MORA,0) BETWEEN dias_min AND dias_max
                             and ca.fecha_inicio <= pd_fechafinal
                             )
      ) calificacion_propia,null  CAL_HOMOLOGADA,
      TASA_INTERES,TIP_AMORTIZA,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
      'N' FORM_CANCELA,0,0,0,0,0,0,NULL FECHA_CASTIGO,0,0,0,
      F_OBTIENE_TIPO_OPERACION(Pd_fechaFinal,tab.NUMERO_CREDITO)TIPO_OPERACION,
  
      NULL OBJ_FIDEICOMISO,0, cuota_credito,fecha_ult_cuota_pagada,
      codigo_sucursal,codigo_socio,cod_grupo,NULL
      FROM (
      SELECT
      S.CODIGO_IDENTIFICACION TIPO_ID, S.MCLI_NUMERO_ID IDEN,c.numero_credito,
      c.dias_em DIAS_MORA,
      C.TASA_INTERES, decode(cd.TAB_AMORTIZA,'P','FR','AL') TIP_AMORTIZA,
       0 CUOTA_CREDITO,

      nvl((select MAX(TRUNC(FECHA)) from CRED_DETALLE_PAGOS_CREDITO
      WHERE NUMERO_CREDITO=c.NUMERO_CREDITO
      AND TRUNC(FECHA) <=  Pd_fechaFinal), c.FECHA_CREDITO)
      FECHA_ULT_CUOTA_PAGADA,

      c.codigo_sucursal,
      c.codigo_socio,
      c.codigo_grupo cod_grupo,NULL
      FROM
      (SELECT NUMERO_CREDITO,TRUNC(MAX(FECHA)) FECHA_CANCELACION  from cred_cabecera_pagos_credito GROUP BY NUMERO_CREDITO)
      CA ,Cred_Historial_Creditos c,socios s,cred_creditos cd
      WHERE TRUNC(CA.FECHA_CANCELACION) BETWEEN Ld_fechaInicial AND Pd_fechaFinal
      AND TRUNC(c.FECHA_GENERA)=Pd_fechaFinal
      AND c.numero_Credito=CA.NUMERO_CREDITO
      and cd.numero_credito = c.numero_credito
      AND c.ESTADO_CRED='C'
      AND c.CODIGO_SOCIO=s.CODIGO_SOCIO
      and trunc(c.fecha_credito)<=Pd_fechaFinal
      and  trunc(c.fecha_credito) not BETWEEN Ld_fechaInicial AND Pd_fechaFinal-- que no saque los cancelados en las fechas del mes de reporte;
      )tab;

 
    PK_ESTRUCTURA_SEPS.P_C02_ESTADO_OPERACION(Pn_CodigoEmpresa,
                                              Pd_fechaFinal,
                                              lv_error);
    if lv_error is not null then
     pv_error:='Error Novados/reestructurados/refinanciados: '||lv_error;
    return;
    end if;

   -- FIN NUEVO 28 DE JULIO DEL 2016

    --ACTUALIZA CREDITOS DE CONSUMO PRIORITARIO "PN"
    update TEMP_C02
    set SALDO_TOTAL=1 ,
    VALOR_VENCIDO_MAS_270=1
    WHERE SALDO_TOTAL = 0
    AND FORMA_CANCELACION IN('O','L')
    AND CODIGO_GRUPO = 2;

     update TEMP_C02
    set SALDO_TOTAL=1 ,
    VALOR_VENCIDO_MAS_360=1
    WHERE SALDO_TOTAL = 0
    AND FORMA_CANCELACION IN('O','L')
    AND CODIGO_GRUPO = 4;



    ---
    --Elimina los creditos que no deben salir en las estructuras.
    delete from temp_c02 where numero_operacion in (select nvl(numero_credito,0) from CRED_EXENTOS_ESTRUC);

  /*  update temp_c02 C02
    set provision_especifica =
    ( select round((C02.SALDO_TOTAL*PORCENTAJE_MIN/100),2)
      from cred_calificacion_cartera  ca
      where ca.codigo_grupo = C02.codigo_grupo
      and C02.DIAS_MOROCIDAD BETWEEN dias_min AND dias_max
    )where C02.FORMA_CANCELACION IS NULL;*/

--SE COMENTA PORQUE SON CREDITOS QUE PERTENECEN A COMPRA DE CARTERA, CON OPERACION ANTERIOR DE PRO FUTURO. 1/07/2020
/*   update temp_c02
      set tipo_operacion='AEL'
      where numero_operacion in(
      select DISTINCT NUMERO_OPERACION
      from seps_historico_c01
      where origen_operacion not in('N')
      AND ENVIADO_SEPS='S');*/

   ----PARA COMPRA DE CARTERA ----------------

  IF Pd_fechaFinal = LAST_DAY(Pd_fechaFinal)  THEN

     UPDATE TEMP_C02
      SET  VALOR_POR_VENCER_MAS_360 =
      (
        VALOR_POR_VENCER_1_30  +  VALOR_POR_VENCER_31_90   +
        VALOR_POR_VENCER_91_180  + VALOR_POR_VENCER_181_360 +
        VALOR_POR_VENCER_MAS_360 + valor_vencido_1_30   +
        valor_vencido_31_90  +  valor_vencido_91_180 +
        valor_vencido_181_360 + valor_vencido_mas_360 +
        valor_vencido_181_270 + valor_vencido_mas_270 +
        valor_vencido_91_270 + valor_vencido_271_360 +
        valor_vencido_361_720 + valor_vencido_mas_720 +
        valor_no_devenga_1_30 + valor_no_devenga_31_90 +
        valor_no_devenga_91_180 +  valor_no_devenga_181_360 +
        valor_no_devenga_mas_360
       ),
       VALOR_POR_VENCER_1_30   = 0, VALOR_POR_VENCER_31_90   = 0,
       VALOR_POR_VENCER_91_180 = 0, VALOR_POR_VENCER_181_360 = 0,
       valor_vencido_1_30      = 0, valor_vencido_31_90      = 0,
       valor_vencido_91_180    = 0, valor_vencido_181_360    = 0,
       valor_vencido_mas_360   = 0, valor_vencido_181_270    = 0,
       valor_vencido_mas_270   = 0, valor_vencido_91_270     = 0,
       valor_vencido_271_360   = 0,   valor_vencido_361_720    = 0,
       valor_vencido_mas_720   = 0,   valor_no_devenga_1_30    = 0,
       valor_no_devenga_31_90  = 0,  valor_no_devenga_91_180  = 0,
       valor_no_devenga_181_360 = 0, valor_no_devenga_mas_360 = 0
      where tipo_operacion in ('AEL')
      and numero_operacion in (select numero_credito from cred_compra_cartera);

     END IF;
    -------------------------------------------

    -- valida que le identificacion y el numero de operacion
    -- existan en la base de datos R02
    for sg in (
        select *
        from TEMP_C02
        order by numero_operacion
    )loop
        --VERIFICA QUE TODOS LOS CREDITOS EXISTAN EN LA C01
        select nvl(count(*),0)
        into ln_existe
        FROM
        (
            select NUMERO_OPERACION, IDENTIFICACION, TIPO_IDENTIFICACION
            from SEPS_HISTORICO_C01
            where enviado_seps='S'
            UNION
            select NUMERO_OPERACION, IDENTIFICACION, TIPO_IDENTIFICACION
            from TEMP_C01
        ) TAB
        where numero_operacion=sg.numero_operacion
        and identificacion=sg.identificacion
        and tipo_identificacion=sg.tipo_identificacion;

        /*if ln_existe=0 then
            PV_ERROR:='Existen creditos en la <C02>  que no existen en la <C01> Num:Cred:: '||sg.numero_operacion || ' Tipo Identifica:' || sg.tipo_identificacion || ' Numero Identificacion: '||sg.identificacion;
            return;
        end if;*/
    end loop;
  

  
  ------------------------------EDGAR MOSQUERA COLOCA AQUI 
  update temp_c02  c
      set PROVISION_ESPECIFICA =
      ( select  round((C.SALDO_TOTAL*PORCENTAJE_COOP/100),2) 
        from cred_calificacion_cartera  ca
        where ca.codigo_grupo = C.codigo_grupo
        and ca.fecha_inicio in (select max(fecha_inicio) from cred_calificacion_cartera ca
                                 where ca.codigo_grupo =  C.codigo_grupo
                                 AND CA.CALIFICACION = C.CALIFICACION_PROPIA
                                 and ca.fecha_inicio <= Pd_fechaFinal
                                )
        AND CA.CALIFICACION = C.CALIFICACION_PROPIA
     ) 
    where calificacion_propia  in ('D','E')
    AND C.VALOR_DEMANDA_JUDICIAL >0;
   
   --LILI 10-01-2020 AGREGAR MOMENTANEAMENTE PARA EL MES DE DICIEMBRE 2019 POR LA COMPRA DE CARTERA DE LOJA
  
    update temp_c02 C02
    set provision_especifica =round((C02.Provision_Especifica/10/12),2)* (select cantidad from cred_porcentaje_compra 
                                                                          where fecha_reporte=Pd_fechaFinal)
    where c02.tipo_operacion='AEL'
    and c02.codsuc=13;
    
    ----AGREGA EDGAR MOSQUERA 2021-02-28 A PEDIDO DE MA. EUGENIA LEON
    ---SE QUITA VALIDACION A PEDIDO DE MA. EUGENIA LEON EL 29-03-2021
    /*update temp_c02 C02
    set provision_especifica =round((C02.Provision_Especifica/10/12),2)* (select cantidad from cred_porcentaje_compra_ss 
                                                                          where fecha_reporte=Pd_fechaFinal)
    where --c02.tipo_operacion='AEL'
     c02.codsuc=14;*/
        
    delete from temp_c02 where numero_operacion in (145881,145925);
    
    UPDATE coopcrea.temp_c02  C02  SET C02.PROVISION_ESPECIFICA=C02.PROVISION_ESPECIFICA*0.60
    where calificacion_propia not in ('D','E')
    AND C02.NUMERO_OPERACION IN (SELECT NUMERO_CREDITO FROM coopcrea.CRED_GARANTIAS_REALES);
/*    
    UPDATE coopcrea.temp_c02  C02  
    SET C02.PROVISION_ESPECIFICA = C02.SALDO_TOTAL*0.60
    where calificacion_propia  in ('D','E')
    AND C02.VALOR_DEMANDA_JUDICIAL >0;
    */
    
    -------EDGAR MOSQUERA COMENTA ESTA PARTE Y LA COLOCA ANTES DE VALIDACION DE LOJA
    /*
     update temp_c02  c
      set PROVISION_ESPECIFICA =
      ( select  round((C.SALDO_TOTAL*PORCENTAJE_COOP/100),2) 
        from cred_calificacion_cartera  ca
        where ca.codigo_grupo = C.codigo_grupo
        and ca.fecha_inicio in (select max(fecha_inicio) from cred_calificacion_cartera ca
                                 where ca.codigo_grupo =  C.codigo_grupo
                                 AND CA.CALIFICACION = C.CALIFICACION_PROPIA
                                 and ca.fecha_inicio <= Pd_fechaFinal
                                )
        AND CA.CALIFICACION = C.CALIFICACION_PROPIA
     ) 
    where calificacion_propia  in ('D','E')
    AND C.VALOR_DEMANDA_JUDICIAL >0;*/
    
  
  
    --Lili 27-02-2020
    ---Se modifica la provision especifica de los creditos con respaldo de polizas en donde la garantia es mayor que el valor del credito    
    UPDATE  coopcrea.temp_c02 c02         SET C02.PROVISION_ESPECIFICA=0
    WHERE C02.NUMERO_OPERACION IN (
    SELECT NUMERO_OPERACION FROM 
    (
    SELECT C02.NUMERO_OPERACION, C02.SALDO_TOTAL, PP.CODIGO_PLAZO, PP.VALOR_GARANTIA, BB.CAPITAL, BB.FECHA_CAPTACION, BB.FECHA_VENCIMIENTO,
    (SELECT CR.MONTO_REAL FROM CRED_CREDITOS CR WHERE CR.NUMERO_CREDITO=C02.NUMERO_OPERACION) AS MONTOcREDITO,
    (SELECT CR.FECHA_CREDITO FROM CRED_CREDITOS CR WHERE CR.NUMERO_CREDITO=C02.NUMERO_OPERACION) AS FECHAcREDITO
    from coopcrea.temp_c02 c02, COOPCREA.CRED_GARANTIAS_POLIZAS PP, COOPCREA.CAPTA_CERTIFICADOS_DEPOSITO BB
    WHERE C02.NUMERO_OPERACION=PP.NUMERO_CREDITO
    AND PP.CODIGO_PLAZO=BB.CODIGO_PLAZO
    AND PP.NUM_FORMALIZA>0
    AND TRUNC(BB.FECHA_VENCIMIENTO)>Pd_fechaFinal
    AND TRUNC(BB.FECHA_CAPTACION)<=Pd_fechaFinal
    ) V
    WHERE VALOR_GARANTIA>=MONTOCREDITO
    );
    commit;
    ---
    for ss in (
      select NUMERO_OPERACION, round((DIFERENCIA*PORCENTAJE_COOP/100),2) as valor
      from (

          SELECT NUMERO_OPERACION,CALIFICACION_PROPIA,SALDO_TOTAL-VALOR_GARANTIA AS DIFERENCIA,
          (select ca.porcentaje_coop
          from CRED_CALIFICACION_CARTERA  ca
           where CA.CODIGO_GRUPO=v.CODIGO_GRUPO
           and ca.fecha_final = to_date('30/06/2021','dd/mm/yyyy')
           and ca.calificacion=CALIFICACION_PROPIA) as PORCENTAJE_COOP
        FROM 
          (
          SELECT C02.NUMERO_OPERACION,c02.codigo_grupo, C02.CALIFICACION_PROPIA, C02.DIAS_MOROCIDAD,C02.PROVISION_ESPECIFICA, C02.SALDO_TOTAL, PP.CODIGO_PLAZO, PP.VALOR_GARANTIA, BB.CAPITAL, BB.FECHA_CAPTACION, BB.FECHA_VENCIMIENTO,
          (SELECT CR.MONTO_REAL FROM CRED_CREDITOS CR WHERE CR.NUMERO_CREDITO=C02.NUMERO_OPERACION) AS MONTOcREDITO,
          (SELECT CR.FECHA_CREDITO FROM CRED_CREDITOS CR WHERE CR.NUMERO_CREDITO=C02.NUMERO_OPERACION) AS FECHAcREDITO
          from coopcrea.temp_c02 c02, COOPCREA.CRED_GARANTIAS_POLIZAS PP, COOPCREA.CAPTA_CERTIFICADOS_DEPOSITO BB
          WHERE C02.NUMERO_OPERACION=PP.NUMERO_CREDITO
          AND PP.CODIGO_PLAZO=BB.CODIGO_PLAZO
          AND PP.NUM_FORMALIZA>0
          AND TRUNC(BB.FECHA_VENCIMIENTO)>Pd_fechaFinal
          AND TRUNC(BB.FECHA_CAPTACION)<=Pd_fechaFinal
          ) V
          WHERE VALOR_GARANTIA<MONTOCREDITO
          AND SALDO_TOTAL >0
        
         ) v1
     )loop
         update coopcrea.temp_c02 c02 set c02.provision_especifica=ss.valor
         where c02.numero_operacion=ss.numero_operacion;
       
     end loop;
     --SOLO PARA FEBRERO DEL 2020
     update coopcrea.temp_c02 c02 set saldo_total=0.22, VALOR_VENCIDO_MAS_270=0.22, c02.provision_especifica=0.22, 
     c02.VALOR_CARTERA_CASTIGADA=0, c02.fecha_castigo = null
     where c02.numero_operacion=102809 AND FECHA_CASTIGO IS NOT NULL;
     
     update coopcrea.temp_c02 c02 set VALOR_CARTERA_CASTIGADA=318.24
     where c02.numero_operacion=76218;
     
     update  coopcrea.temp_c02 set tipo_identificacion = 'C',identificacion='0102244811'
     where numero_operacion in(149629,149632,149633);
 
    ---DESDE  ENERO 2020 SE CAMBIA EL PORCENTAJE DE LA A1 A 1
    --UPDATE CRED_CALIFICACION_CARTERA SET PORCENTAJE_COOP=1
    --where calificacion='A1' ;
    COMMIT;
    ----------OJOOOOOOOOOOOOOOOOOOOOO PARA MARZO SE DEBE CAMBIAR EN LA TABLA cred_calificacion_cartera
    ---PARA CALIFICACION='A1' EL PROCENTAJE_COOP=1
    ---------------------------------------
    --SE COMENTA PORQUE SE MANDARON EN MAYO PARA LA ESTRUCTURA DE ABRIL
    /*UPDATE TEMP_C02 C02 SET c02.tipo_operacion = 'COV' WHERE c02.numero_operacion IN (149597,149524,149492,149609,149542,149614,149552,149572,149582,149514,149574,149509,149560,149576,149578,149531,149565,149439,149612,149551,149452,149485,149515,149592,149530,149601,149545,149487);
    COMMIT;*/
    
    --SE ACTUALIZA COMO COV POR PETICION DE D DURAN 14/07/2020
    UPDATE TEMP_C02 C02 SET c02.tipo_operacion = 'COV' WHERE c02.numero_operacion IN (137098);
    COMMIT;
    --BORRA LA ESTRUCTURA_ANTERIOR
    DELETE FROM SEPS_HISTORICO_C02
    WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_fechaFinal
    AND ENVIADO_SEPS='N';

    ---------------UPDATE 10/05/2020 SOLICITA M. LEON TEAMS
/*    update  coopcrea.temp_c02 set provision_especifica = provision_especifica + 10000
    where numero_operacion in(116189);--SE QUITA POR PETICION DE D DURAN*/
    
    ---------------UPDATE 14/07/2020 SOLICITA D. DURAN TEAMS
        --update  coopcrea.temp_c02 set provision_especifica = provision_especifica + 10000
    --where numero_operacion in(116091);--D DURAN PIDE QUE SE CAMBIE 18/08/2020
    --where numero_operacion in(144051);--D DURAN PIDE QUE SE CAMBIE 18/08/2020
  
    --SE COMENTA PORQUE SE REVISO CON VIMA Y NO SE ENCONTRO PORQUE SE ACTUALIZO A CDC
/*    UPDATE TEMP_C02 SET TIPO_OPERACION='CDC'
    WHERE NUMERO_OPERACION=149703; */
    --------
    ---------ACTUALIZA PROVISION ESPECIFICA SOLICITA D DURAN PARA ENVIAR LAS ESTRUCTURAS DE JUNIO 14/07/2020
    --se quita el 03/09/2020
    --update temp_c02 C02 set provision_especifica = 82.74 WHERE NUMERO_OPERACION = 141004;
    --update temp_c02 C02 set provision_especifica = 105.39 WHERE NUMERO_OPERACION = 119534;
    update temp_c02 C02 set dias_morocidad = 50, calificacion_propia='B1' WHERE NUMERO_OPERACION = 139811;
   
   update  coopcrea.temp_c02 set provision_especifica = 2228.16
    where numero_operacion in(129691);--D DURAN PIDE QUE SE CAMBIE 11/09/2020
    --update  coopcrea.temp_c02 set provision_especifica = 447.89 where numero_operacion in(130201);--D DURAN PIDE QUE SE CAMBIE 11/09/2020, M LEON 05/11/2020, 10447.89, D DURAN SOLICITA CAMBIO A 447.89 EL 9/11/2020 , EL 01-03-2021 COMENTO PEDIDO MA. EUGENIA LEON
   --06/10/2020

   
   
   --- COV A CDC. Solicita D. Duran 10/11/2020
/*  --comentado 03/092021 j.a en base observacion de yadira
 update temp_c02 set tipo_operacion ='CDC' where tipo_operacion='COV';
   update temp_c02 t set t.dias_morocidad =0 where t.numero_operacion in (131691,121959);
   */
   -----SOLICITA CAMBIO MARIA EUGENIA LEON 2021-01-06 Y COMENTO EL 01-03-2021
   --update  coopcrea.temp_c02 set provision_especifica=25945.84 where numero_operacion in(150787);
   -------
   ------------SOLICITA YADIRA NOBLECILLA 01/02/2021
   UPDATE TEMP_C02 a SET A.TIPO_OPERACION='CDC' where a.tipo_operacion IN ('REP','COV');
   
   ---------SOLICITA MARIA EUGENIA LEON 04-03-2021
   --update  coopcrea.temp_c02 set provision_especifica=4515.92 where numero_operacion=142934;
   --COMENTO PEDIDO MARIA EUGENIA LEON 03-06-2021
  

  

  
  --------CALCULA PROVISION CONSTITUIDA
   PK_ESTRUCTURA_SEPS.P_CALC_P_CONSTITUIDA(lv_error);
   
   COMMIT;
    ---- 
  ----------------------------------------------------------------------------
  --CAMBIO REALIZADO POR VICTOR CACERES 06 DICIEMBRE 2021 ---
    --SOLICITA MARIA EUGENIA LEON Y YADIRA NOBLECILLA CON APROBACION DE EDGAR MOSQUERA
  ----------------------------------------------------------------------------
  
  
    update  coopcrea.temp_c02 set PROVISION_CONSTITUIDA = (PROVISION_CONSTITUIDA + 500)
    where numero_operacion in(
144584,
151383,
151353,
149551,
151934,
150790);


  update  coopcrea.temp_c02 set PROVISION_CONSTITUIDA = (PROVISION_CONSTITUIDA + 250)
  where numero_operacion in(
144777);

 update  coopcrea.temp_c02 set PROVISION_CONSTITUIDA = (PROVISION_CONSTITUIDA + 750)
  where numero_operacion in(
145947);

--------------------------------------------------------------------------------------

   
   
   -- AGREGADO POR LUIS GARZON 14-01-2022
   UPDATE coopcrea.temp_c02 set PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA;
  
  ----------------------------------------------------------------------------
  --CAMBIO REALIZADO POR VICTOR CACERES 06 DICIEMBRE 2021 ---
    --SOLICITA MARIA EUGENIA LEON via teams 07022022
  ----------------------------------------------------------------------------


UPDATE coopcrea.TEMP_C02 tc SET PROVISION_CONSTITUIDA = 82.25
WHERE NUMERO_OPERACION = 92137;
-----------CAMBIO REALIZADO POR ADRIANA PINOS SOLICITA MARIA EUGENIA LEON 08/03/2022

UPDATE coopcrea.TEMP_C02 tc SET PROVISION_CONSTITUIDA = 43.71
WHERE NUMERO_OPERACION = 92137;
----------------------------------------------------------------------------

-----------CAMBIO REALIZADO POR ADRIANA PINOS SOLICITA DIANA DURAN 06/04/2022

UPDATE coopcrea.TEMP_C02 tc SET PROVISION_CONSTITUIDA = 125.24, PROVISION_ESPECIFICA=125.24
WHERE NUMERO_OPERACION = 156115;

---------------------------------------------------------------------------------

-----------CAMBIO REALIZADO POR ADRIANA PINOS SOLICITA DIANA DURAN 07/04/2022

UPDATE coopcrea.TEMP_C02 tc SET PROVISION_CONSTITUIDA = 43.71, PROVISION_ESPECIFICA=43.71
WHERE NUMERO_OPERACION = 92137;

------------------- AGREGADO POR ADRIANA PINOS SOLICITADO POR MA EUGENIA LEÓN CORREO 09 DE MAYO 2022
UPDATE coopcrea.TEMP_C02 tc SET PROVISION_CONSTITUIDA = 1660.97
WHERE NUMERO_OPERACION = 152567;

UPDATE coopcrea.TEMP_C02 tc SET PROVISION_CONSTITUIDA = 0.00
WHERE NUMERO_OPERACION IN (
151197,
167818,
168903,
149566,
155176,
167888,
154573,
161487,
152551,
167861);

-----AGREGADO POR ADRIANA PINOS 07/06/2022 SOLICITADO POR DIANA DURAN

UPDATE COOPCREA.TEMP_C02 C SET C.PROVISION_CONSTITUIDA= 306.88  WHERE C.NUMERO_OPERACION IN (131799);

UPDATE COOPCREA.TEMP_C02 C SET C.PROVISION_CONSTITUIDA= 0  WHERE C.NUMERO_OPERACION IN (
162488,
169725,
151310,
171833,
173343,
168897,
154646,
151725,
152265,
167827,
151055,
165653,
164113,
161471,
161658,
150617,
143098,
169964,
152536,
162585,
162516,
150234,
140818,
162526,
149906,
151284,
149092,
169425,
149861,
151303,
162287,
163424,
151757,
170605,
169657,
151755,
150126,
162563,
133272,
162533,
155555,
118384,
151732,
164019,
163566,
146530,
155333,
164862,
170396,
162472,
123996,
166323,
162430,
152248,
148801,
154704,
155798,
140434,
155994,
128665,
163291,
167501,
168455,
150415,
113157,
154325,
165952,
154442);
---------------------------------------------------------------------------------

   
   --actualiza las provision constituida en caso de que existan filas en la tabla
    select count(*)
    into ln_existe
    from cred_C02_prov_const
    where provision_constituida>=0
    and  trunc(FECHA_CORTE)=Pd_fechaFinal;

    if ln_existe>0 then
        update temp_c02 t
        set provision_constituida=0;

        update temp_c02 t
        set provision_constituida=(select MAX(provision_constituida) from cred_C02_prov_const where fecha_corte=Pd_fechaFinal
        and numero_credito=t.numero_operacion)
        where numero_operacion in
        (select numero_credito
        from cred_C02_prov_const
        where fecha_corte=Pd_fechaFinal
        and provision_constituida>=0);
    end if;
    ---
    
  UPDATE TEMP_C02 C SET C.PROVISION_CONSTITUIDA = NVL(C.PROVISION_CONSTITUIDA,0),
   C.PROVISION_ESPECIFICA = NVL(C.PROVISION_ESPECIFICA,0),
   C.PROVISION_REQUERIDA_REDUCIDA = NVL(C.PROVISION_REQUERIDA_REDUCIDA,0);
   
     -- ACTUALIZA LA TABLA CON CAMBIOS ESPECIALES.
    for i in (
        select *
        from SEPS_CAMBIOS_ESPECIALES
        where fecha_corte=Pd_fechaFinal
        and estructura='C02'
        order by orden
        )
    loop
        lv_orden := i.instruccion;
        BEGIN
          c_sqlstm := dbms_sql.open_cursor;
          dbms_sql.parse ( c_sqlstm, lv_ORDEN, 1 );
          Ok := dbms_sql.execute ( c_sqlstm );
          commit;
        exception when others then
          Ok:=0;
        END;
    end loop;
 
    INSERT INTO SEPS_HISTORICO_C02
    SELECT Pd_fechaFinal,  tipo_identificacion,
      identificacion,
      numero_operacion,
      dias_morocidad,
      calificacion_propia,
      calificacion_homologada,
      tasa_interes,
      tipo_amortizacion,
      valor_por_vencer_1_30,
      valor_por_vencer_31_90,
      valor_por_vencer_91_180,
      valor_por_vencer_181_360,
      valor_por_vencer_mas_360,
      valor_no_devenga_1_30,
      valor_no_devenga_31_90,
      valor_no_devenga_91_180,
      valor_no_devenga_181_360,
      valor_no_devenga_mas_360,
      valor_vencido_1_30,
      valor_vencido_31_90,
      valor_vencido_91_180,
      valor_vencido_181_360,
      valor_vencido_mas_360,
      valor_vencido_181_270,
      valor_vencido_mas_270,
      valor_vencido_91_270,
      valor_vencido_271_360,
      valor_vencido_361_720,
      valor_vencido_mas_720,
      saldo_total,
      forma_cancelacion,
      valor_gtos_recup_cart_extjud,
      valor_gtos_recup_cart_jud,
      interes_ordinario,
      interes_sobre_mora,
      valor_demanda_judicial,
      valor_cartera_castigada,
      fecha_castigo,
      provision_especifica,
      provision_requerida_reducida,
      provision_constituida,
      tipo_operacion,
      objeto_fideicomiso,
      prima_descuento,
      cuota_credito,
      fecha_ult_cuota_completa,
      codsuc,
      codcl,
      codigo_grupo,
      'N',SYSDATE,to_number(to_char(Pd_fechaFinal,'mm')), to_number(to_char(Pd_fechaFinal,'yyyy'))
    FROM TEMP_C02 EC2;
    COMMIT;

  EXCEPTION
  WHEN OTHERS THEN
    Pv_Error:=('Error General '||SQLERRM);
    rollback;
  END P_C02;
  
 PROCEDURE P_C02_ESTADO_OPERACION(Pn_CodigoEmpresa     in number,
                          Pd_fechaFinal    in  date,
                          Pv_Error             out varchar2)
  IS
   Ld_fechaInicial        date;
   
  BEGIN
  
   FOR C02V IN (select nvl((select max(numero_credito) from cred_creditos_novados vv
                      where vv.numero_credito_novado=c.numero_credito),DOCUMENTO_ANTERIOR_CREDITO)
                       NUMERO_OPERACION_ANT , H.FECHA_CREDITO fecha_concesion,
                       CASE WHEN CREDITO_REESTRUCTURADO IN ('V') THEN 'O' ELSE 
                         CASE WHEN CREDITO_REESTRUCTURADO IN ('E','F')THEN 'L' 
                         END 
                       END FORMA_CANCELACION
                from CRED_CREDITOS C,CRED_HISTORIAL_CREDITOS h
                where TRUNC(h.fecha_genera) = Pd_fechaFinal
                and H.NUMERO_CREDITO = C.NUMERO_CREDITO
                and H.ESTADO_CRED IN ('L')
                and CREDITO_REESTRUCTURADO in ('V','E','F')
                and TRUNC(h.fecha_credito) 
                BETWEEN to_date('01/'||to_char(Pd_fechaFinal,'mm')||'/'||to_char(Pd_fechaFinal,'yyyy'),'dd/mm/yyyy') 
                AND Pd_fechaFinal
                ) --V Novada E Reestructurada F Refinanciada
  LOOP
      FOR C02 IN (SELECT
                 TABDAT.TIPO_IDENTIFICACION,
                 TABDAT.IDENTIFICACION,
                 TABCRE.NUMERO_CREDITO NUMERO_OPERACION,
                 --TABCRE.CALIFICACION_PROPIA,
                 (select CALIFICACION from CRED_CALIFICACION_CARTERA  ca
                  where ca.CODIGO_GRUPO = TABDAT.CODIGO_GRUPO
                  and ca.dias_declara_vencido = tabcre.dias_gracia 
                  and DIAS_MOROCIDAD BETWEEN dias_min AND dias_max
                  )CALIFICACION_PROPIA,
                  null CALIFICACION_HOMOLOGADA,TABCRE.TASA TASA_INTERES,
                 VALOR_POR_VENCER_1_30,VALOR_POR_VENCER_31_90,VALOR_POR_VENCER_91_180,VALOR_POR_VENCER_181_360,VALOR_POR_VENCER_MAS_360,
                 VALOR_NO_DEVENGA_1_30,VALOR_NO_DEVENGA_31_90,VALOR_NO_DEVENGA_91_180,VALOR_NO_DEVENGA_181_360,VALOR_NO_DEVENGA_MAS_360,
                 VALOR_VENCIDO_1_30,VALOR_VENCIDO_31_90,VALOR_VENCIDO_91_180,VALOR_VENCIDO_181_360,VALOR_VENCIDO_MAS_360,
                 VALOR_VENCIDO_181_270,VALOR_VENCIDO_MAS_270,
                 VALOR_VENCIDO_91_270,VALOR_VENCIDO_271_360,VALOR_VENCIDO_361_720,VALOR_VENCIDO_MAS_720,
                 nvl(TABDAT.notificacionessal+TABDAT.gestion_cobrosal,0) VALOR_GTOS_RECUP_CART_EXTJUD,
                 nvl(TABDAT.costos_judicialessal,0) VALOR_GTOS_RECUP_CART_JUD,
                 TABCRE.INTERES_ORDINARIO,TABCRE.INTERES_SOBRE_MORA,TABCRE.VALOR_DEMANDA_JUDICIAL,TABCRE.VALOR_CARTERA_CASTIGADA,
                 --================
                 0 PROVISION_REQUERIDA,
                 0 PROVISION_CONST_AUTOLIQ,
                 0 PROVISION_CONSTITUIDA,
                 --================
                  F_OBTIENE_TIPO_OPERACION(Pd_fechaFinal,TABCRE.NUMERO_CREDITO)TIPO_OPERACION,
                  NULL OBJETO_FIDEICOMISO,0 PRIMA_DESCUENTO,

                 CASE WHEN tabcre.VALOR_CARTERA_CASTIGADA>0 THEN
                  NVL((SELECT max(trunc(fecha_castigo)) FROM cred_castigo_cartera
                   where numero_credito=TABCRE.NUMERO_CREDITO
                   and trunc(fecha_castigo)<=C02V.FECHA_CONCESION -1
                   and estado_nuevo='S'),to_date('01/01/2000','dd/mm/yyyy'))
                  ELSE NULL END FECHA_CASTIGO,
                  nvl((select MAX(TRUNC(FECHA)) from CRED_DETALLE_PAGOS_CREDITO
                  WHERE NUMERO_CREDITO=TABCRE.NUMERO_CREDITO
                  AND TRUNC(FECHA) <= C02V.FECHA_CONCESION -1), TABCRE.FECHA_CREDITO)
                  FECHA_ULT_CUOTA_PAGADA,

                 CODIGO_SUCURSAL,TABDAT.CODIGO_SOCIO,TOTAL_DEUDA,
                 DIAS_MOROCIDAD,TABDAT.CODIGO_GRUPO
                FROM
                (
                    SELECT CC.CODIGO_SUCURSAL,CC.CODIGO_SOCIO, CC.NUMERO_CREDITO,CC.CODIGO_PRODUCTO,JUDICIAL,
                           (select max(sd.MCLI_CALLE_PRIN||' '||sd.MCLI_NUMEROCASA||' '||sd.MCLI_CALLE_SECU) from SOCIOS_DIRECCIONES SD WHERE
                               SD.CODIGO_SOCIO= CC.CODIGO_SOCIO) AS DIRECCION,
                           S.CODIGO_IDENTIFICACION AS TIPO_IDENTIFICACION,
                           S.MCLI_NUMERO_ID AS IDENTIFICACION,
                           S.MCLI_SEXO AS SEXO, S.CODIGO_ESTADO_CIVIL AS ESTADOCIV,
                           case when s.codigo_identificacion = 'R' then s.mcli_razon_social else
                           (S.MCLI_APELLIDO_PAT||' '||S.MCLI_APELLIDO_MAT||' '||S.MCLI_NOMBRES)
                           end  AS NOMBRE,costos_judicialessal,notificacionessal,gestion_cobrosal, CODIGO_GRUPO
                     FROM SOCIOS S, CRED_HISTORIAL_CREDITOS CC
                     WHERE S.CODIGO_SOCIO = CC.CODIGO_SOCIO
                        AND TRUNC(CC.FECHA_GENERA)=C02V.FECHA_CONCESION -1
                        AND CC.ESTADO_CRED='L'
                        AND CC.NUMERO_CREDITO = C02V.NUMERO_OPERACION_ANT
                ) TABDAT
                ,

                (
                    SELECT
                        TH.VALOR_REAL,TH.NUMERO_CREDITO,TH.TASA,

                        (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)CODIGO_GRUPO,

                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,0,30,'I'),0)    VALOR_POR_VENCER_1_30,
                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,30,90,'I'),0)   VALOR_POR_VENCER_31_90,
                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'I'),0)  VALOR_POR_VENCER_91_180,
                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,360,'I'),0) VALOR_POR_VENCER_181_360,
                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,360,9999999,'I'),0)  VALOR_POR_VENCER_MAS_360,

                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,0,30,'D'),0)    VALOR_NO_DEVENGA_1_30,
                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,30,90,'D'),0)   VALOR_NO_DEVENGA_31_90,
                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'D'),0)  VALOR_NO_DEVENGA_91_180,
                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,360,'D'),0) VALOR_NO_DEVENGA_181_360,
                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,360,9999999,'D'),0) VALOR_NO_DEVENGA_MAS_360,

                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO, 0,30,'E'),0)VALOR_VENCIDO_1_30,
                         NVL(F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,30,90,'E'),0)VALOR_VENCIDO_31_90,

                         NVL(CASE (
                         SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                             WHEN 1 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'E')
                             when 2 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'E')
                             when 3 THEN 0
                             when 4 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'E')
                             WHEN 7 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'E')
                             when 8 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'E')
                             when 22 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'E')
                             when 42 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'E')
                             when 24 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'E')
                             when 44 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,180,'E')

                        END,0) VALOR_VENCIDO_91_180,

                         NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                             WHEN 1 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,360,'E')
                             when 4 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,360,'E')
                             when 7 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,360,'E')
                             WHEN 8 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,360,'E')
                             when 24 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,360,'E')
                             when 44 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,360,'E')

                         END,0) VALOR_VENCIDO_181_360,

                         NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                             WHEN 1 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,360,99999,'E')
                             when 4 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,360,99999,'E')
                             when 7 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,360,99999,'E')
                             WHEN 8 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,360,99999,'E')
                             when 24 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,360,99999,'E')
                             when 44 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,360,99999,'E')

                         END,0) VALOR_VENCIDO_MAS_360,

                         NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                             when 2   THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,270,'E')
                             when 22 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,270,'E')
                             when 42 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,180,270,'E')

                         END,0) VALOR_VENCIDO_181_270,

                         NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                             when 2   THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,270,99999,'E')
                             when 22 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,270,99999,'E')
                             when 42 THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,270,99999,'E')

                         END,0) VALOR_VENCIDO_MAS_270,

                         NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                             when 3   THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,90,270,'E')
                         END,0) VALOR_VENCIDO_91_270,

                         NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                             when 3   THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,270,360,'E')
                         END,0) VALOR_VENCIDO_271_360,

                         NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                             when 3  THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,360,720,'E')
                         END,0) VALOR_VENCIDO_361_720,

                         NVL(CASE (SELECT CODIGO_GRUPO FROM CRED_GRUPO_SEGMENTOS_CREDITO WHERE CODIGO_GRUPO=TH.CODGRUPO)
                             when 3   THEN F_CLASIFICA_CARTERA (C02V.FECHA_CONCESION -1 ,TH.NUMERO_CREDITO,720,99999,'E')
                          END,0) VALOR_VENCIDO_MAS_720,


                           ROUND(sum(TH.INTERES_ORDINARIO),2) INTERES_ORDINARIO,
                           ROUND(sum(TH.INTERES_SOBRE_MORA),2) INTERES_SOBRE_MORA,
                           SUM(CASE WHEN TH.JUDICIAL IN('S') THEN TH.SCAPITAL ELSE 0 END) AS VALOR_DEMANDA_JUDICIAL,
                           NVL(CASE WHEN MAX(TH.CASTIGADA) IN('S') THEN sum(TH.SCAPITAL) ELSE 0 END,0) AS VALOR_CARTERA_CASTIGADA,
                           TRUNC(MAX(FECHA_CREDITO)) FECHA_CREDITO,
                           SUM(CASE WHEN TH.ESTADO_CARSEG IN('I') THEN TH.SCAPITAL ELSE 0 END) AS TOTAL_X_VENCER,
                           SUM(CASE WHEN TH.ESTADO_CARSEG IN('D') THEN TH.SCAPITAL ELSE 0 END) AS NO_DEVENGA,
                           SUM(CASE WHEN TH.ESTADO_CARSEG IN('E') THEN TH.SCAPITAL ELSE 0 END) AS TOTAL_VENCIDO,
                           SUM(CASE WHEN TH.ESTADO_CARSEG IN('I')
                           OR (TH.ESTADO_CARSEG IN('D'))
                           OR (TH.ESTADO_CARSEG IN('E'))
                           THEN TH.SCAPITAL ELSE CASE WHEN TH.ESTADO_CARSEG IN('S') THEN 1 END
                            END) AS TOTAL_DEUDA,
                           MAX(DIASMORAPD) DIAS_MOROCIDAD,
                           max(dias_gracia)dias_gracia

                    FROM(
                        SELECT CC.NUMERO_CREDITO, CH.ESTADO_CARSEG, SUM(CAPITAL) AS SCAPITAL,
                               MAX(CC.DIAS_EM)AS DIASMORAPD,SUM(CH.DIAMORACT) AS DIASMORAAC,
                               MAX(CC.CODIGO_SUCURSAL) AS SUCURSAL,
                               MAX(CC.MONTO_REAL)VALOR_REAL,
                               MAX(CC.CODIGO_GRUPO) AS CODGRUPO,
                               MAX(CC.CODIGO_PERIOC) AS PERIODO,
                               MAX(CC.TASA_INTERES) AS TASA,
                               MAX(CC.CODIGO_USUARIO) AS CODIGO_USUARIO,
                               MAX(CC.OFICRE) AS CODIGO_OFICIAL,
                               SUM(CH.INTACT) AS INTERES_ORDINARIO,
                               SUM(CH.MORACT) AS INTERES_SOBRE_MORA,
                               MAX(CC.NUM_CUOTAS) AS PLAZO,
                               MAX(CH.ESTADO_CARSEG) CASTIGADA, MAX(CC.JUDICIAL) JUDICIAL,
                               max(cc.fecha_credito) FECHA_CREDITO,
                               max(ch.dias_gracia)dias_gracia
                          FROM CRED_HISTORIAL_CREDITOS CC, CRED_HISTORIAL_REC_CARTERA CH
                         WHERE  TRUNC(CH.FGENERA) = C02V.FECHA_CONCESION -1
                          AND TRUNC(CC.FECHA_GENERA) =C02V.FECHA_CONCESION -1
                          AND CH.NUMERO_CREDITO = CC.NUMERO_CREDITO
                          AND  CC.NUMERO_CREDITO = C02V.NUMERO_OPERACION_ANT
                          AND (ESTADO_CRED='L')
                          AND CC.CODIGO_EMPRESA=Pn_CodigoEmpresa
                        --   and cc.numero_credito in (2700)
                          AND CC.CANT_SOLI>0
                          GROUP BY CC.NUMERO_CREDITO, CH.ESTADO_CARSEG
                    )TH
                    GROUP BY TH.NUMERO_CREDITO,TH.VALOR_REAL,TH.CODGRUPO, TH.PERIODO, TH.TASA, TH.CODIGO_USUARIO, TH.CODIGO_OFICIAL, TH.PLAZO

                ) TABCRE
                WHERE TABCRE.NUMERO_CREDITO = TABDAT.NUMERO_CREDITO
           )   LOOP

           UPDATE  TEMP_C02 c2 SET
             dias_morocidad           = c02.DIAS_MOROCIDAD,
             calificacion_propia      = c02.CALIFICACION_PROPIA,
             valor_por_vencer_1_30    = C02.valor_por_vencer_1_30,
             valor_por_vencer_31_90   = C02.valor_por_vencer_31_90,
             valor_por_vencer_91_180  = C02.valor_por_vencer_91_180,
             valor_por_vencer_181_360 = C02.valor_por_vencer_181_360,
             valor_por_vencer_mas_360 = C02.valor_por_vencer_mas_360 ,
             valor_no_devenga_1_30    = C02.valor_no_devenga_1_30 ,
             valor_no_devenga_31_90   = C02.valor_no_devenga_31_90,
             valor_no_devenga_91_180  = C02.valor_no_devenga_91_180,
             valor_no_devenga_181_360 = C02.valor_no_devenga_181_360,
             valor_no_devenga_mas_360 = C02.valor_no_devenga_mas_360,
             valor_vencido_1_30       = C02.valor_vencido_1_30,
             valor_vencido_31_90      = C02.valor_vencido_31_90,
             valor_vencido_91_180     = C02.valor_vencido_91_180,
             valor_vencido_181_360    = C02.valor_vencido_181_360,
             valor_vencido_mas_360    = C02.valor_vencido_mas_360,
             valor_vencido_181_270    = C02.valor_vencido_181_270,
             valor_vencido_mas_270    = C02.valor_vencido_mas_270,
             valor_vencido_91_270     = C02.valor_vencido_91_270,
             valor_vencido_271_360    = C02.valor_vencido_271_360,
             valor_vencido_361_720    = C02.valor_vencido_361_720,
             valor_vencido_mas_720    = C02.valor_vencido_mas_720,
             saldo_total              =(C02.valor_por_vencer_1_30 +
                                       C02.valor_por_vencer_31_90+
                                       C02.valor_por_vencer_91_180 +
                                       C02.valor_por_vencer_181_360+
                                       C02.valor_por_vencer_mas_360 +
                                       C02.valor_no_devenga_1_30  +
                                       C02.valor_no_devenga_31_90+
                                       C02.valor_no_devenga_91_180+
                                       C02.valor_no_devenga_181_360+
                                       C02.valor_no_devenga_mas_360+
                                       C02.valor_vencido_1_30      +
                                       C02.valor_vencido_31_90     +
                                       C02.valor_vencido_91_180    +
                                       C02.valor_vencido_181_360   +
                                       C02.valor_vencido_mas_360   +
                                       C02.valor_vencido_181_270   +
                                       C02.valor_vencido_mas_270   +
                                       C02.valor_vencido_91_270    +
                                       C02.valor_vencido_271_360   +
                                       C02.valor_vencido_361_720   +
                                       C02.valor_vencido_mas_720   ),
           forma_cancelacion = c02V.FORMA_CANCELACION

           where c2.numero_operacion = c02V.NUMERO_OPERACION_ANT
           and  c2.forma_cancelacion = 'N';
--           and c2.numero_operacion not in (7915,2669,1221,353,5056,7481,4785,506,1811);
        
  end loop;
 end loop;
 commit;
  exception when others then
    pv_error:='Error Generar bandas novados/refinanciado/reestructurado '||SQLERRM;
 END P_C02_ESTADO_OPERACION;
 

  --===============================================
  --===============================================
  PROCEDURE P_C03 (Pn_CodigoEmpresa         in number,
                  Pd_fechaInicial           in  date,
                  Pd_fechaFinal             in  date,
                  Pv_Error                  out varchar2)
  IS
    Lv_Numero_Id          varchar2(15):=null;
    Ln_Commit             number:=0;
    Lv_CodigoError        varchar2(500):=null;
    Ln_Valida             number:=0;
    pv_error_G            varchar2(230):=null;
    LN_EXISTE             number:=0;
    LV_EMPRESAS           VARCHAR2(200);
    --variable para ejecucion dinamica.
    lv_orden               varchar2(2000):=null;
    c_sqlstm               integer;
    Ok                     integer;  
    --          
  BEGIN
 -- RETURN;
     
     select count(*)
      into LN_EXISTE
      from TEMP_C01
      WHERE FECHA_CONCESION >= Pd_fechaInicial
      AND FECHA_CONCESION <= Pd_fechaFinal;
      
      if nvl(ln_existe,0)<=0 then
         Pv_Error:='No existe generado la estructura C01... Genere primero la estructura indicada para continuar...';
         return;
      end if;
           
      DELETE FROM TEMP_C03 PURGE;  
      -----INGRESO DE GARANTES PERSONAL TERCEROS----   
      
      INSERT INTO TEMP_C03     
      SELECT  distinct C1.TIPO_IDENTIFICACION TIPO_IDENTIFICACION,
      C1.IDENTIFICACION,
      C1.NUMERO_OPERACION,
      'G' TIPO_GARANTE,
      SG.CODIGO_IDENTIFICACION TIPO_IDENTIFICACION_GARANTE,
      SG.CODIGO_NUMERO_ID IDENTIFICACION_GARANTE,
      NULL CAUSA_ELIMINACION,  
      NULL FECHA_ELIMINACION,
      9999999999 NUMERO_GARANTIA,
      NULL tipo_garantia,
      'GARANTIA-PERSONAL' descripcion_garantia,
      NULL provincia,
      NULL canton,
      NULL parroquia ,
      9999999999 valor_avaluo_titulo,
      9999999999 valor_avaluo_comercial,
      9999999999 valor_avaluo_catastral,
      NULL fecha_avaluo,
      9999999999 num_reg_garantia,
      NULL fec_contab_garantia,
      9999999999 porc_cubre_garantia ,
      NULL estado_registro,
      C1.codigo_socio,
      0 edad                      ,
      'GARANTIA-PERSONAL' tipo_garantia_sis     
      FROM SOCIOS_GARANTES_DATOS_GENERAL SG,  CRED_GARANTIAS_FIDUCIARIAS  F ,TEMP_C01 C1
      WHERE F.NUMERO_CREDITO = C1.NUMERO_OPERACION
      AND C1.GARANTES_GARANTIAS  IN('GC','GP','GT')
      AND SG.CODIGO_SOCIO = C1.CODIGO_SOCIO
      AND F.NUM_FORMALIZA > 0
      AND SG.CODIGO_NUMERO_ID =F.NUMERO_ID;    
      
           
      --------INGRESO DE CODEUDORES----------------
        
      INSERT INTO TEMP_C03     
      SELECT  distinct C1.TIPO_IDENTIFICACION TIPO_IDENTIFICACION,
      C1.IDENTIFICACION,
      C1.NUMERO_OPERACION,
      'C' TIPO_GARANTE,
      (SELECT  CODIGO_IDENTIFICACION 
           FROM socios_datos_conyuges d
           WHERE D.CODIGO_SOCIO = C1.CODIGO_SOCIO
            AND D.CODIGO_NUMERO_ID =(SELECT CEDULA_CONY_SOCIO FROM CRED_GARANTIAS_CREDITOS GAR
                                     WHERE GAR.NUMERO_CREDITO = C1.NUMERO_OPERACION
                                     AND GAR.ESTADO_CIVIL_SOCIO IN (1,5)
                                     AND gar.firma_cony_socio= 'S'
                                     AND NUMERO_FORMALIZACION > 0
                                     AND ROWNUM = 1
                                     )
       )TIPO_IDENTIFICACION_GARANTE,
      
      (SELECT CEDULA_CONY_SOCIO FROM CRED_GARANTIAS_CREDITOS GAR
       WHERE GAR.NUMERO_CREDITO = C1.NUMERO_OPERACION
       AND GAR.ESTADO_CIVIL_SOCIO IN (1,5)
       AND GAR.FIRMA_CONY_SOCIO= 'S'
       AND  NUMERO_FORMALIZACION > 0
       AND ROWNUM = 1
      )IDENTIFICACION_GARANTE,
      NULL CAUSA_ELIMINACION,  
      NULL FECHA_ELIMINACION,
      9999999999 NUMERO_GARANTIA,
      NULL tipo_garantia,
      'CODEUDOR' descripcion_garantia,
      NULL provincia,
      NULL canton,
      NULL parroquia ,
      9999999999 valor_avaluo_titulo,
      9999999999 valor_avaluo_comercial,
      9999999999 valor_avaluo_catastral,
      NULL fecha_avaluo,
      9999999999 num_reg_garantia,
      NULL fec_contab_garantia,
      9999999999 porc_cubre_garantia ,
      NULL estado_registro,
      C.codigo_socio,
      0 edad                      ,
      'CODEUDOR' tipo_garantia_sis     
      FROM  CRED_CREDITOS C, TEMP_C01 C1
      WHERE C.NUMERO_CREDITO = C1.NUMERO_OPERACION
      AND C1.GARANTES_GARANTIAS  IN('GC','CO','GT')
      AND C1.NUMERO_OPERACION IN ( SELECT GAR.NUMERO_CREDITO FROM CRED_GARANTIAS_CREDITOS GAR
                                               WHERE GAR.NUMERO_CREDITO =  C1.NUMERO_OPERACION
                                               AND GAR.ESTADO_CIVIL_SOCIO IN (1,5)
                                               AND gar.firma_cony_socio= 'S'
                                               AND NUMERO_FORMALIZACION > 0
                                   );
                                   
      -----INGRESO DE GARANTES CONYUGE GARANTES----   
      INSERT INTO TEMP_C03     
      SELECT  distinct C1.TIPO_IDENTIFICACION TIPO_IDENTIFICACION,
      C1.IDENTIFICACION,
      C1.NUMERO_OPERACION,
      'G' TIPO_GARANTE,
      SG.CODIGO_IDENTIFICACION TIPO_IDENTIFICACION_GARANTE,
      F.CEDULA_CONY_GARANTE IDENTIFICACION_GARANTE,
      NULL CAUSA_ELIMINACION,  
      NULL FECHA_ELIMINACION,
      9999999999 NUMERO_GARANTIA,
      NULL tipo_garantia,
      'CONYUGE-GARANTE' descripcion_garantia,
      NULL provincia,
      NULL canton,
      NULL parroquia ,
      9999999999 valor_avaluo_titulo,
      9999999999 valor_avaluo_comercial,
      9999999999 valor_avaluo_catastral,
      NULL fecha_avaluo,
      9999999999 num_reg_garantia,
      NULL fec_contab_garantia,
      9999999999 porc_cubre_garantia ,
      NULL estado_registro,
      C1.codigo_socio,
      0 edad                      ,
      'GARANTIA-PERSONAL' tipo_garantia_sis     
      FROM SOCIOS_GARANTES_DATOS_GENERAL SG,  
      SOCIOS_GARANTES_DATOS_GEN_CONY GC,CRED_GARANTIAS_FIDUCIARIAS  F ,TEMP_C01 C1
      WHERE F.NUMERO_CREDITO = C1.NUMERO_OPERACION
      AND C1.GARANTES_GARANTIAS  IN('GC','GP','GT')
      AND GC.CODIGO_SOCIO = SG.CODIGO_SOCIO
       AND SG.CODIGO_NUMERO_ID = GC.NUMERO_ID_GARANTE
      AND SG.CODIGO_NUMERO_ID =F.NUMERO_ID
      AND FIRMA_CONY_GARANTE ='S'
      AND CEDULA_CONY_GARANTE <>'no existe'
      AND LENGTH(F.CEDULA_CONY_GARANTE)>3 
      AND F.NUM_FORMALIZA > 0;                             
                                   
    -----INGRESO DE GARANTES REALES----   
      
      INSERT INTO TEMP_C03     
      SELECT  distinct C1.TIPO_IDENTIFICACION TIPO_IDENTIFICACION,
      C1.IDENTIFICACION,
      C1.NUMERO_OPERACION,
      NULL TIPO_GARANTE,
      NULL TIPO_IDENTIFICACION_GARANTE,
      NULL IDENTIFICACION_GARANTE,
      NULL CAUSA_ELIMINACION,  
      NULL FECHA_ELIMINACION,
     -- SUBSTR(NVL(NVL(TO_CHAR(NUM_FORMALIZA),NUM_DOCUMENTO_GARA),0),1,20) NUMERO_GARANTIA
      G.NUM_REGISTRO||NUM_FORMALIZA ,
      'A13' tipo_garantia, 
      G.GARA_DESCRIP DESCRIPCION_GARANTIA,
      NVL(SUBSTR(GARA_LUGAR_DIRECCION,3,2),(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,3,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_PROVINCIA,
      NVL(SUBSTR(GARA_LUGAR_DIRECCION,5,2),(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,5,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_CANTON,
      NVL(SUBSTR(GARA_LUGAR_DIRECCION,7,2),(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,7,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_PARROQUIA,
      G.GARA_AVALUO VALOR_AVALUO, 
      G.GARA_AVALUO_COMERCIAL VALOR_AVALUO_COMERCIAL, 
      G.GARA_AVALUO_CATASTRAL AVALUO_CATASTRAL,
      NVL((G.GARA_FECHA_CONS), (C1.FECHA_CONCESION)) FECHA_AVALUO, 
      SUBSTR(NVL((G.NUM_DOCUMENTO_GARA),0),1,20) NUMERO_REGISTRO_PROPIEDAD,
      NVL( (G.GARA_FECHA_CONS), (C1.FECHA_CONCESION )) FECHA_CONTABILIZA_GARANTIA,
      round((G.GARA_AVALUO*100) /VALOR_OPERACION,0) PORCENTAGE_CUBRE_GARANTIA, 
      'N' ESTADO_REGISTRO,
      C1.codigo_socio,
      0 edad                      ,
      C1.TIPO_GARANTIA tipo_garantia_sis     
      FROM  CRED_GARANTIAS_REALES  G ,TEMP_C01 C1
      WHERE G.NUMERO_CREDITO = C1.NUMERO_OPERACION
      AND C1.GARANTES_GARANTIAS  IN('GR','GT')
      AND G.NUM_FORMALIZA > 0;  
      
      -----INGRESO DE GARANTES PRENDARIAS----   
      
      INSERT INTO TEMP_C03     
      SELECT  distinct C1.TIPO_IDENTIFICACION TIPO_IDENTIFICACION,
      C1.IDENTIFICACION,
      C1.NUMERO_OPERACION,
      NULL TIPO_GARANTE,
      NULL TIPO_IDENTIFICACION_GARANTE,
      NULL IDENTIFICACION_GARANTE,
      NULL CAUSA_ELIMINACION,  
      NULL FECHA_ELIMINACION,
      NUM_FORMALIZA NUMERO_GARANTIA,
      'A12' tipo_garantia, 
      'GARANTIA-PRENDARIAS' DESCRIPCION_GARANTIA,
      NVL(C1.DESTINO_GEO_PROVINCIA,(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,3,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_PROVINCIA,
      NVL(C1.DESTINO_GEO_CANTON,(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,5,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_CANTON,
      NVL(C1.DESTINO_GEO_PARROQUIA,(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,7,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_PARROQUIA,
      G.VALOR_AVALUO VALOR_AVALUO, 
      VALOR_COMERCIAL VALOR_AVALUO_COMERCIAL, 
      0 AVALUO_CATASTRAL,
       C1.FECHA_CONCESION FECHA_AVALUO, 
      0 NUMERO_REGISTRO_PROPIEDAD,
      C1.FECHA_CONCESION FECHA_CONTABILIZA_GARANTIA,
      round((G.VALOR_AVALUO*100) /VALOR_OPERACION,0) PORCENTAGE_CUBRE_GARANTIA, 
      'N' ESTADO_REGISTRO,
      C1.codigo_socio,
      0 edad                      ,
      C1.TIPO_GARANTIA tipo_garantia_sis     
      FROM  CRED_GARANTIAS_PRENDARIAS  G ,TEMP_C01 C1
      WHERE G.NUMERO_CREDITO = C1.NUMERO_OPERACION
      AND C1.GARANTES_GARANTIAS  IN('GR','GT')
      AND G.NUM_FORMALIZA > 0;
      
     -----INGRESO DE GARANTES AHORROS----   
      
      INSERT INTO TEMP_C03     
      SELECT  distinct C1.TIPO_IDENTIFICACION TIPO_IDENTIFICACION,
      C1.IDENTIFICACION,
      C1.NUMERO_OPERACION,
      NULL TIPO_GARANTE,
      NULL TIPO_IDENTIFICACION_GARANTE,
      NULL IDENTIFICACION_GARANTE,
      NULL CAUSA_ELIMINACION,  
      NULL FECHA_ELIMINACION,
       CODIGO_PLAZO NUMERO_GARANTIA,
      'A22' tipo_garantia, 
      'GARANTIA-POLIZA' DESCRIPCION_GARANTIA,
      NVL(C1.DESTINO_GEO_PROVINCIA,(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,3,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_PROVINCIA,
      NVL(C1.DESTINO_GEO_CANTON,(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,5,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_CANTON,
      NVL(C1.DESTINO_GEO_PARROQUIA,(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,7,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_PARROQUIA,
      VALOR_GARANTIA  VALOR_AVALUO,
      9999999999 VALOR_AVALUO_COMERCIAL,
      9999999999 AVALUO_CATASTRAL,
      fecha_concesion FECHA_AVALUO,
      9999999999 NUMERO_REGISTRO_PROPIEDAD,
      FECHA_CONCESION FECHA_CONTABILIZA_GARANTIA,
       round(( VALOR_GARANTIA*100)/valor_operacion,2)PORCENTAGE_CUBRE_GARANTIA, 
      'N' ESTADO_REGISTRO,
       codigo_socio,
      0 edad,                   
      C1.TIPO_GARANTIA tipo_garantia_sis     
      FROM  CRED_GARANTIAS_POLIZAS  G ,TEMP_C01 C1
      WHERE G.NUMERO_CREDITO = C1.NUMERO_OPERACION
      AND C1.GARANTES_GARANTIAS  IN('GR','GT')
      AND G.NUM_FORMALIZA > 0;
      
      INSERT INTO TEMP_C03     
      SELECT  distinct 
      TIPO_IDENTIFICACION,
      IDENTIFICACION,
      NUMERO_OPERACION,
      NULL TIPO_GARANTE,
      NULL TIPO_IDENTIFICACION_GARANTE,
      NULL IDENTIFICACION_GARANTE,
      NULL CAUSA_ELIMINACION,  
      NULL FECHA_ELIMINACION,
      NUMERO_GARANTIA,
      'A22' tipo_garantia, 
      'GARANTIA-AHORROS' DESCRIPCION_GARANTIA,
      UBICACION_GARANTIA_PROVINCIA,
      UBICACION_GARANTIA_CANTON,
      UBICACION_GARANTIA_PARROQUIA,
      VALOR_AVALUO,
      9999999999 VALOR_AVALUO_COMERCIAL,
      9999999999 AVALUO_CATASTRAL,
      FECHA_AVALUO,
      9999999999 NUMERO_REGISTRO_PROPIEDAD,
      FECHA_CONTABILIZA_GARANTIA,
      PORCENTAGE_CUBRE_GARANTIA, 
      'N' ESTADO_REGISTRO,
      codigo_socio,
      0 edad,                   
     'GARANTIA-AHORROS' tipo_garantia_sis 
      
      FROM  
      (
      SELECT 
      distinct C1.TIPO_IDENTIFICACION ,
      C1.IDENTIFICACION,
      C1.NUMERO_OPERACION,
      MAX(G.CUEN_NUMERO_CUENTA) NUMERO_GARANTIA,
      NVL(MAX(C1.DESTINO_GEO_PROVINCIA),(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,3,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_PROVINCIA,
      NVL(MAX(C1.DESTINO_GEO_CANTON),(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,5,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_CANTON,
      NVL(MAX(C1.DESTINO_GEO_PARROQUIA),(SELECT MAX(SUBSTR(SD.MCLI_LUGAR_DIR,7,2)) FROM SOCIOS_DIRECCIONES SD WHERE CODIGO_SOCIO=C1.CODIGO_SOCIO)) UBICACION_GARANTIA_PARROQUIA,
      SUM(VALOR_GARANTIA)  VALOR_AVALUO,
      MAX(fecha_concesion) FECHA_AVALUO,
      MAX(FECHA_CONCESION) FECHA_CONTABILIZA_GARANTIA,
      round(( SUM(VALOR_GARANTIA)*100)/MAX(valor_operacion),2)PORCENTAGE_CUBRE_GARANTIA, 
      C1.codigo_socio     
      FROM  CRED_GARANTIAS_CUENTAS  G ,TEMP_C01 C1
      WHERE G.NUMERO_CREDITO = C1.NUMERO_OPERACION
      AND C1.GARANTES_GARANTIAS  IN('GR','GT')
      AND G.NUM_FORMALIZA > 0
      AND G.VALOR_GARANTIA>0
      GROUP BY C1.TIPO_IDENTIFICACION,C1.IDENTIFICACION,C1.NUMERO_OPERACION,C1.CODIGO_SOCIO
      )TAB;
       

    UPDATE TEMP_C03 C3
      SET (C3.NUMERO_GARANTIA,
           C3.TIPO_GARANTIA,
           C3.PROVINCIA,
           C3.CANTON,
           C3.PARROQUIA,
           C3.VALOR_AVALUO_TITULO,
           C3.VALOR_AVALUO_COMERCIAL,
           C3.VALOR_AVALUO_CATASTRAL,
           C3.FECHA_AVALUO,
           C3.NUM_REG_GARANTIA,
           C3.FEC_CONTAB_GARANTIA,
           C3.PORC_CUBRE_GARANTIA,
           C3.ESTADO_REGISTRO
      )= 
      (
      SELECT C03.NUMERO_GARANTIA,
         C03.TIPO_GARANTIA,
         C03.PROVINCIA,
         C03.CANTON,
         C03.PARROQUIA,
         C03.VALOR_AVALUO_TITULO,
         C03.VALOR_AVALUO_COMERCIAL,
         C03.VALOR_AVALUO_CATASTRAL,
         C03.FECHA_AVALUO,
         C03.NUM_REG_GARANTIA,
         C03.FEC_CONTAB_GARANTIA,
         C03.PORC_CUBRE_GARANTIA,
         C03.ESTADO_REGISTRO
      fROM TEMP_C03 C03 
      WHERE C03.NUMERO_OPERACION = C3.NUMERO_OPERACION
      AND C03.TIPO_GARANTIA_SIS NOT IN( 'GARANTIA-PERSONAL','CODEUDOR')
      AND ROWNUM=1
      )
      WHERE TIPO_GARANTIA_SIS IN( 'GARANTIA-PERSONAL','CODEUDOR')
      AND  C3.NUMERO_OPERACION IN(SELECT NUMERO_OPERACION FROM TEMP_C01
                                  WHERE  GARANTES_GARANTIAS  IN('GT')
                                  );
    
     DELETE FROM TEMP_C03 
     WHERE TIPO_GARANTE IS NULL
     AND NUMERO_OPERACION IN(SELECT NUMERO_OPERACION FROM TEMP_C01
                               WHERE  GARANTES_GARANTIAS  IN('GT')
                               );
     ----SE DEBE REPORTAR UN SOLO TIPO GARANTIA BIEN CODEUDOR O GARANTE
    DELETE FROM  TEMP_C03
    WHERE (NUMERO_OPERACION,NUMERO_GARANTIA,TIPO_GARANTIA,NUM_REG_GARANTIA) IN
    (SELECT NUMERO_OPERACION,NUMERO_GARANTIA,TIPO_GARANTIA,NUM_REG_GARANTIA FROM TEMP_C03
    WHERE NUMERO_OPERACION IN(
    SELECT NUMERO_OPERACION FROM temp_c01
    WHERE GARANTES_GARANTIAS='GT'
    )
    GROUP BY NUMERO_OPERACION,NUMERO_GARANTIA,TIPO_GARANTIA,NUM_REG_GARANTIA
    HAVING COUNT(*) > 1
    )
    AND TIPO_GARANTE='C';
      update temp_c03 c03 set TIPO_IDENTIFICACION_GARANTE='C'
      where c03.numero_operacion=147483;
      commit;   


 --ejecuta actualizaciones especiales
        for i in (
            select * 
            from SEPS_CAMBIOS_ESPECIALES 
            where fecha_corte=Pd_fechaFinal
            and estructura='C03'
            order by orden
            )
        loop
            lv_orden := i.instruccion;
            BEGIN
              c_sqlstm := dbms_sql.open_cursor;
              dbms_sql.parse ( c_sqlstm, lv_ORDEN, 1 );
              Ok := dbms_sql.execute ( c_sqlstm );
              commit;
            exception when others then
              Ok:=0;
            END;
        end loop; 
            
        --VALIDACIONES
        
        update temp_c03 set porc_cubre_garantia=999
        where porc_cubre_garantia<>9999999999
        and porc_cubre_garantia>999;
        
        update temp_c03 c03 set VALOR_AVALUO_CATASTRAL =9999999999
        where  TIPO_GARANTIA ='A12';
        
--ACTUALIZACION DE avaluo comercial Y avaluo  catastral. SOLICITA D.DURAN
        update temp_c03 c03 set VALOR_AVALUO_CATASTRAL ='9999999999'
        where c03.numero_operacion=149625 and c03.identificacion='0100857515';
        -------------------------------------------

        update temp_c03 c03 set c03.tipo_identificacion_garante='C'
        where c03.numero_operacion=145143 and c03.tipo_garante='C';
        ----------07/09/2020 M.ALVEAR
        update temp_c03 c03 set c03.NUM_REG_GARANTIA='8232'
        where c03.numero_operacion=151982 and c03.tipo_garante='C' and c03.NUM_REG_GARANTIA='04/10/2016';
       ----------------FIN
        update  coopcrea.temp_c03 set tipo_identificacion = 'C',
          identificacion='0102244811'
         where numero_operacion in(149629,149632,149633);

        UPDATE TEMP_C03 
        SET TIPO_IDENTIFICACION_GARANTE = (CASE WHEN F_VALIDA_CEDULA(IDENTIFICACION_GARANTE) = 1 THEN 'C' END)
        WHERE IDENTIFICACION_GARANTE IS NOT NULL
        AND TIPO_IDENTIFICACION_GARANTE IS NULL;


        --BORRA LA ESTRUCTURA_ANTERIOR
        DELETE FROM SEPS_HISTORICO_C03
        WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_fechaFinal
        AND ENVIADO_SEPS='N';
            
        INSERT INTO SEPS_HISTORICO_C03
        SELECT Pd_fechaInicial, Pd_fechaFinal, C03.*,'N', SYSDATE,to_number(to_char(Pd_fechaFinal,'mm')), to_number(to_char(Pd_fechaFinal,'yyyy'))
        FROM TEMP_C03 C03;
        
        COMMIT ;
           

  EXCEPTION
  WHEN OTHERS THEN
    Pv_Error:=('6 '||SQLERRM||' '||Lv_CodigoError);
  END P_C03;

  --===============================================
  --===============================================
  ---- MODIFICACION Y/O ACTUALIZACION DE OPERACIONES (C01A)

PROCEDURE P_C01_A (Pn_CodigoEmpresa         in number,
                  Pd_fechaInicial           in  date,
                  Pd_fechaFinal             in  date,
                  Pv_nro_tramite            in varchar2,
                  Pv_Error                  out varchar2)
IS
    Lv_CodigoError varchar2(250);
   --variable para ejecucion dinamica.
    lv_orden               varchar2(2000):=null;
    c_sqlstm               integer;
    Ok                     integer;      
BEGIN
  
    insert into temp_cab_c01_A  values (Pv_nro_tramite,Pd_fechaFinal,sysdate);
    return;   

    delete from TEMP_C01_A;
    --delete from temp_cab_c01_A;
       
   /* INSERT INTO TEMP_C01_A
    select 'C' tipo_registro, tipo_identificacion, identificacion, numero_operacion, 'GP' garantes_garantias,
    'A' ESTADOREGISTRO
    From RESP_TEMP_C03_062019
    where causa_eliminacion ='D';*/
    
    
    DELETE FROM seps_historico_C01_A
    WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_fechaFinal
    AND ENVIADO_SEPS='N';
                
    INSERT INTO seps_historico_C01_A
    SELECT tipo_registro ,tipo_identificacion , identificacion  , numero_operacion ,  garantes_garantias 
    ,'N', Pd_fechaInicial, Pd_fechaFinal,  SYSDATE
    FROM TEMP_C01_A C03;
    
    COMMIT;
    --ejecuta actualizaciones especiales
        for i in (
            select * 
            from SEPS_CAMBIOS_ESPECIALES 
            where fecha_corte=Pd_fechaFinal
            and estructura='C01_A'
            order by orden
            )
        loop
            lv_orden := i.instruccion;
            BEGIN
              c_sqlstm := dbms_sql.open_cursor;
              dbms_sql.parse ( c_sqlstm, lv_ORDEN, 1 );
              Ok := dbms_sql.execute ( c_sqlstm );
              commit;
            exception when others then
              Ok:=0;
            END;
        end loop; 
        
            
EXCEPTION
  WHEN OTHERS THEN
    Pv_Error:=('7 '||SQLERRM||' '||Lv_CodigoError);
  END P_C01_A;


  PROCEDURE P_VALIDA_CONTA(Pv_CuentaContable    in varchar2,
                         Pn_periodo           in number,
                         Pd_fechaCorte        in  date,
                         Pn_Saldo             out number,
                         pv_error             out varchar2) 
  IS
  BEGIN
          SELECT SUM(DEBITO)-SUM(CREDITO) 
          INTO Pn_Saldo
          FROM (
          
              SELECT CASE WHEN D.COM_CRE_DEB='D' THEN d.com_valor ELSE 0 END  AS DEBITO,
                                      CASE WHEN D.COM_CRE_DEB='C' THEN d.com_valor ELSE 0 END  AS CREDITO
                                      FROM con_cabecera_comprobantes C,con_detalle_comprobantes D
                                      WHERE d.cue_codigo=Pv_CuentaContable --plan.cue_codigo
                                      AND trunc(c.com_fecha)<=trunc(Pd_fechaCorte)
                                      AND C.PER_CODIGO=Pn_periodo
                                      AND c.com_estado='M' --NVL(Lv_Estado,com_estado)
                                      AND c.codigo_empresa=1 --plan.codigo_empresa
                                      AND c.com_numero=d.com_numero
                                      AND c.per_codigo=d.per_codigo
                                      AND c.codigo_sucursal=d.codigo_sucursal
                                      AND c.codigo_agencia=d.codigo_agencia
                                      AND c.codigo_empresa=d.codigo_empresa
          );

  EXCEPTION WHEN OTHERS THEN
      PV_ERROR:='Error al intentar obtener saldo contable... '||sqlerrm;                
  END P_VALIDA_CONTA;
  

  --================================================================================
  --================================================================================
 
 

 PROCEDURE P_GENERA_PROVISION_CONSTITUIDA(Pn_CodigoEmpresa     in number,
                                           Pd_fechaFinal        in  date,
                                           pv_error             out varchar2)
  IS
     
   BEGIN
 --    RETURN;
    /* PROCESO PARA GENERA LA PROVISION CONSTUIDA EN BASE AL BALANCE*/ 
    ----------------------------------------------------------------
    ----------------------------------------------------------------
    DELETE FROM  TEMP_CUADRE_CARTERA_CO2;
    DELETE FROM  TEMP_CUADRE_CARTERA WHERE CODIGO_USUARIO =3;
    
    INSERT INTO TEMP_CUADRE_CARTERA_CO2
    SELECT NUMERO_CREDITO, TOTAL_DEUDA ,
     CASE WHEN  TOTAL_DEUDA = 1 
      THEN 1 
      ELSE
      ( SELECT
           round((TOTAL_DEUDA*PORCENTAJE_MIN/100),2)
        FROM CRED_CALIFICACION_CARTERA CA
        WHERE CA.CODIGO_GRUPO = CODGRUPO
        AND DIAS_MOROCIDAD BETWEEN DIAS_MIN AND DIAS_MAX
        and ca.fecha_inicio in (select max(fecha_inicio) from cred_calificacion_cartera ca
        where ca.codigo_grupo = CODGRUPO
        and DIAS_MOROCIDAD BETWEEN ca.dias_min AND ca.dias_max
        and ca.fecha_inicio <= Pd_fechaFinal
        )
      )END PROVISION_ESPECIFICA,
      CASE WHEN  TOTAL_DEUDA = 1 
      THEN 1 
      ELSE
      ( SELECT
           round((TOTAL_DEUDA*PORCENTAJE_MIN/100),2)
        FROM CRED_CALIFICACION_CARTERA CA
        WHERE CA.CODIGO_GRUPO = CODGRUPO
        AND DIAS_MOROCIDAD BETWEEN DIAS_MIN AND DIAS_MAX
        and ca.fecha_inicio in (select max(fecha_inicio) from cred_calificacion_cartera ca
        where ca.codigo_grupo = CODGRUPO
        and DIAS_MOROCIDAD BETWEEN ca.dias_min AND ca.dias_max
        and ca.fecha_inicio <= Pd_fechaFinal
        )
      )END PROVISION_CONSTITUIDA,NULL,
      (SELECT CALIFICACION from CRED_CALIFICACION_CARTERA  CA
       WHERE CA.CODIGO_GRUPO = CODGRUPO
       AND DIAS_MOROCIDAD BETWEEN dias_min AND dias_max
           and ca.fecha_inicio in (select max(fecha_inicio) from cred_calificacion_cartera ca
        where ca.codigo_grupo = CODGRUPO
        and DIAS_MOROCIDAD BETWEEN ca.dias_min AND ca.dias_max
        and ca.fecha_inicio <= Pd_fechaFinal
        ))CALIFICACION_PROPIA,
       DIAS_MOROCIDAD ,SUCURSAL ,CODGRUPO
    FROM (SELECT 
           NUMERO_CREDITO,SUM(CASE WHEN TH.ESTADO_CARSEG IN('I','D','E') THEN TH.SCAPITAL 
          ELSE CASE WHEN TH.ESTADO_CARSEG IN('S') THEN 1 END    
          END) AS TOTAL_DEUDA,   
          MAX(DIASMORAPD) DIAS_MOROCIDAD,
          MAX(SUCURSAL)SUCURSAL,
          MAX(CODGRUPO)CODGRUPO
       FROM
       (SELECT CH.NUMERO_CREDITO, CH.ESTADO_CARSEG,SUM(CAPITAL) AS SCAPITAL, MAX(CH.CODIGO_GRUPO) AS CODGRUPO,
           MAX(CH.DIAMORACT)AS DIASMORAPD,  MAX(CH.CODIGO_SUCURSAL) AS SUCURSAL
         FROM  CRED_HISTORIAL_REC_CARTERA CH
         WHERE TRUNC(CH.FGENERA) = Pd_fechaFinal 
         GROUP BY CH.NUMERO_CREDITO, CH.ESTADO_CARSEG
       )TH
       GROUP BY TH.NUMERO_CREDITO
    )TAB;
              
    -----------------------------------------------------------------------
    -----------------------------------------------------------------------
    INSERT INTO TEMP_CUADRE_CARTERA
      select CODIGO_SUCURSAL, CUE_CODIGO,DESC_CUENTA,
      (SELECT RANGO FROM CONF_CUADRE_CARTERA WHERE CUE_CODIGO=TAB.CUE_CODIGO) RANGO,
      (SELECT ESTADO_CARTERA FROM CONF_CUADRE_CARTERA WHERE CUE_CODIGO=TAB.CUE_CODIGO) ESTADO, 
      SALDO,(SELECT CODIGO_GRUPO FROM CONF_CUADRE_CARTERA WHERE CUE_CODIGO=TAB.CUE_CODIGO) CODIGO_GRUPO,  3
      from (
      SELECT CODIGO_SUCURSAL,CUE_CODIGO,
      (SELECT MAX(CUE_DESCRIPCION)  FROM CON_PLAN  WHERE CUE_CODIGO=CONTA.CUE_CODIGO AND PER_CODIGO = TO_CHAR(Pd_fechaFinal,'YYYY')) DESC_CUENTA,
      SUM(DEBITO)-SUM(CREDITO) AS SALDO  
      FROM (
        SELECT D.CODIGO_SUCURSAL,TRIM(D.CUE_CODIGO)CUE_CODIGO,C.COM_FECHA,D.COM_CONCEPTO,
        DECODE(D.COM_CRE_DEB,'D',COM_VALOR,0) DEBITO,
        DECODE(D.COM_CRE_DEB,'C',COM_VALOR,0) CREDITO,
        C.COM_NUMERO
        FROM CON_DETALLE_COMPROBANTES D,CON_CABECERA_COMPROBANTES C
        WHERE D.COM_NUMERO=C.COM_NUMERO
        AND D.CODIGO_EMPRESA=C.CODIGO_EMPRESA
        AND D.PER_CODIGO=C.PER_CODIGO
        AND D.CODIGO_SUCURSAL=C.CODIGO_SUCURSAL
        AND D.CUE_CODIGO>='14990505'
        AND D.CUE_CODIGO<='14995010'
        AND C.COM_ESTADO='M'
        AND TRUNC(C.COM_FECHA)<=Pd_fechaFinal
        AND C.PER_CODIGO= TO_CHAR(Pd_fechaFinal,'YYYY')--Pn_periodo
                 
      )  CONTA
      GROUP BY CODIGO_SUCURSAL,CUE_CODIGO 
      ORDER BY CODIGO_SUCURSAL,CUE_CODIGO
      ) tab  where saldo<>0;   
    --------------------------------------------------------------------------
    --------------------------------------------------------------------------  
    
   UPDATE TEMP_CUADRE_CARTERA_CO2
    SET CODIGO_GRUPO =4
    WHERE CODIGO_GRUPO IN(SELECT DISTINCT CODIGO_GRUPO  FROM TEMP_CUADRE_CARTERA_CO2
                          WHERE CODIGO_GRUPO NOT IN
                            (SELECT CODIGO_GRUPO FROM TEMP_CUADRE_CARTERA
                               WHERE CUE_CODIGO>='14990505'
                               AND CUE_CODIGO<='14995010'
                               GROUP BY CODIGO_GRUPO
                            )
    AND CODIGO_GRUPO IN(24,44)
    );
 
    UPDATE TEMP_CUADRE_CARTERA_CO2
    SET CODIGO_GRUPO =2
    WHERE CODIGO_GRUPO IN(SELECT DISTINCT CODIGO_GRUPO  FROM TEMP_CUADRE_CARTERA_CO2
                          WHERE CODIGO_GRUPO NOT IN
                            (SELECT CODIGO_GRUPO FROM TEMP_CUADRE_CARTERA
                               WHERE CUE_CODIGO>='14990505'
                               AND CUE_CODIGO<='14995010'
                               GROUP BY CODIGO_GRUPO
                            )
    AND CODIGO_GRUPO IN(22,42)
    );
   --------------------------------------------------------------------------
   --------------------------------------------------------------------------  
   
  FOR C2_PROV IN 
     (SELECT TAB.CODIGO_GRUPO,PROVISION_ESPECIFICA ,SALDO_PROV_CONTA
       FROM 
       (SELECT CODIGO_GRUPO, SUM(PROVISION_ESPECIFICA) PROVISION_ESPECIFICA 
         FROM TEMP_CUADRE_CARTERA_CO2
         GROUP BY CODIGO_GRUPO
       )T_CO2,
       (
        SELECT CODIGO_GRUPO, ABS(SUM(SALDO)) SALDO_PROV_CONTA
         FROM TEMP_CUADRE_CARTERA
         WHERE CUE_CODIGO>='14990505'
           AND CUE_CODIGO<='14995010'
           AND CODIGO_USUARIO = 3
         GROUP BY CUE_CODIGO,CODIGO_GRUPO
       ) TAB 
       WHERE TAB.CODIGO_GRUPO = T_CO2.CODIGO_GRUPO
       AND   SALDO_PROV_CONTA < PROVISION_ESPECIFICA
      ) LOOP
       UPDATE TEMP_CUADRE_CARTERA_CO2 C
        SET C.PROVISION_ESPECIFICA = C.PROVISION_ESPECIFICA / 2
        WHERE C.CODIGO_GRUPO = C2_PROV.CODIGO_GRUPO;
      --  AND SALDO_CAPITAL <>PROVISION_ESPECIFICA;
  END LOOP;
   --------------------------------------------------------------------------
   --------------------------------------------------------------------------   
     UPDATE TEMP_CUADRE_CARTERA_CO2 C02 SET 
      PROVISION_CONSTITUIDA =  PROVISION_ESPECIFICA /      
       NVL ((SELECT (
                     SELECT SUM(PROVISION_ESPECIFICA) FROM TEMP_CUADRE_CARTERA_CO2
                     WHERE CODIGO_GRUPO = TAB.CODIGO_GRUPO
                     AND SALDO_CAPITAL <> PROVISION_ESPECIFICA 
                     )*100/(SALDO_PROV_CONTA - nvl((SELECT  SUM(PROVISION_ESPECIFICA)  
                                                   FROM TEMP_CUADRE_CARTERA_CO2 
                                                    WHERE CODIGO_GRUPO =TAB.CODIGO_GRUPO
                                                    AND SALDO_CAPITAL = PROVISION_ESPECIFICA 
                                                   ),0)
                             )  as prov
                                           
                   FROM 
                  (SELECT CODIGO_GRUPO, ABS(SUM(SALDO)) SALDO_PROV_CONTA
                    FROM TEMP_CUADRE_CARTERA
                    WHERE CUE_CODIGO>='14990505'
                    AND CUE_CODIGO<='14995010'
                    AND CODIGO_USUARIO = 3
                    GROUP BY CUE_CODIGO,CODIGO_GRUPO
                  )TAB WHERE CODIGO_GRUPO = C02.CODIGO_GRUPO AND SALDO_PROV_CONTA>0 
           ),1)*100
      WHERE C02.CODIGO_GRUPO IN
        ( SELECT TAB1.CODIGO_GRUPO 
        FROM 
        (
         SELECT CODIGO_GRUPO,SUM(PROVISION_CONSTITUIDA) PROVISION_C02
         FROM TEMP_CUADRE_CARTERA_CO2 T
         GROUP BY CODIGO_GRUPO
         )TAB1,
        (
         SELECT CODIGO_GRUPO, ABS(SUM(SALDO)) SALDO_PROV_CONTA
         FROM TEMP_CUADRE_CARTERA
         WHERE CUE_CODIGO>='14990505'
           AND CUE_CODIGO<='14995010'
           AND CODIGO_USUARIO = 3
         GROUP BY CUE_CODIGO,CODIGO_GRUPO
        )TAB2
        WHERE TAB1.CODIGO_GRUPO =TAB2.CODIGO_GRUPO
        AND PROVISION_C02 <> TAB2.SALDO_PROV_CONTA
        AND SALDO_CAPITAL <> PROVISION_ESPECIFICA 
       
        );                       
     --- LA PROVISION NO PUEDE SER MAYOR  AL SALDO DE LA CUENTA---
     UPDATE TEMP_CUADRE_CARTERA_CO2 set PROVISION_CONSTITUIDA=PROVISION_ESPECIFICA
     WHERE PROVISION_CONSTITUIDA > SALDO_CAPITAL;
   --------------------------------------------------------------------------
   --------------------------------------------------------------------------   
   FOR C2_PROV IN (
     SELECT TAB.CODIGO_GRUPO, PROV_CONSTITUIDA -SALDO_PROV_CONTA  AS PROVISION  FROM 
     (SELECT CODIGO_GRUPO, SUM(PROVISION_CONSTITUIDA) PROV_CONSTITUIDA FROM TEMP_CUADRE_CARTERA_CO2
      GROUP BY CODIGO_GRUPO
     )T_CO2,
     (
     SELECT CODIGO_GRUPO, ABS(SUM(SALDO)) SALDO_PROV_CONTA
         FROM TEMP_CUADRE_CARTERA
         WHERE CUE_CODIGO>='14990505'
           AND CUE_CODIGO<='14995010'
           AND CODIGO_USUARIO = 3
         GROUP BY CUE_CODIGO,CODIGO_GRUPO
     ) TAB 
     WHERE TAB.CODIGO_GRUPO =T_CO2.CODIGO_GRUPO
     )
    LOOP
      UPDATE TEMP_CUADRE_CARTERA_CO2  C2 set  
      PROVISION_CONSTITUIDA = PROVISION_CONSTITUIDA + (C2_PROV.PROVISION *-1)
      WHERE C2.CODIGO_GRUPO = C2_PROV.CODIGO_GRUPO
      AND PROVISION_CONSTITUIDA > 1
      AND SALDO_CAPITAL <> PROVISION_ESPECIFICA
      AND PROVISION_CONSTITUIDA + (C2_PROV.PROVISION *-1) <= SALDO_CAPITAL   
      AND CALIFICACION_PROPIA NOT IN('E')
      AND ROWNUM=1 ;
    END LOOP;
    
    UPDATE TEMP_C02 C02
    SET C02.PROVISION_CONSTITUIDA =NVL((SELECT T.PROVISION_CONSTITUIDA 
                                        FROM TEMP_CUADRE_CARTERA_CO2 T
                                        WHERE T.NUMERO_CREDITO = C02.NUMERO_OPERACION),C02.PROVISION_CONSTITUIDA);
     
   commit;
  exception when others then 
    pv_error:='Error Provision constituida '||SQLERRM;
 
  END P_GENERA_PROVISION_CONSTITUIDA;

  --================================================================================
  --================================================================================

  -- Purpose : Validaciones de todas las estructuras

  PROCEDURE P_VALIDA_ESTRUCTURAS( 
                                  Pv_error     out Varchar2,
                                  c_validacion out ref_cursor)
  IS
    --Lv_error  varchar2(300):=null;
    Ln_Existe varchar2(300):=null;
  BEGIN
      delete from temp_validaciones_r;
      commit;
      --Validaci?n del tipo de identificaci?n
      SELECT COUNT(*) into ln_existe
      FROM TEMP_D01_V_3 D01
       WHERE D01.TIPOIDENTIFICACION NOT IN ('C','R','P','F');    

      if ln_existe<>0 then
        for c in (select identificacion
                  FROM TEMP_D01_V_3 D01
                  WHERE D01.TIPOIDENTIFICACION NOT IN ('C','R','P','F'))
        loop
            insert into temp_validaciones_r values('D01','Tipo Identificacion Incorrecta: '||c.identificacion);
        end loop;

        PV_ERROR:='Existen Identificaciones duplicadas.. total reg.: '||ln_existe;
        open c_validacion for select * from temp_validaciones_r;
        commit;
        return;
      end if;
      ln_existe :=null;
      select sum(ca) into ln_existe
      from
      (
        SELECT nvl(COUNT(*),0)  as ca
        FROM TEMP_D01_V_3 D01
        WHERE D01.TIPOIDENTIFICACION  IN ('C')
        and length(d01.identificacion)!=10
        union all 
        SELECT nvl(COUNT(*),0) as ca
        FROM TEMP_D01_V_3 D01
        WHERE D01.TIPOIDENTIFICACION  IN ('R')
        and length(d01.identificacion)!=13
        union all 
        SELECT nvl(COUNT(*),0)  as ca
        FROM TEMP_D01_V_3 D01
        WHERE d01.identificacion is null
       )v;
      
      if ln_existe<>0 then
            insert into temp_validaciones_r values('D01','Identificacion Incorrecta: '||ln_existe);
        PV_ERROR:='Existen Identificaciones duplicadas.. total reg.: '||ln_existe;
        open c_validacion for select * from temp_validaciones_r;
        commit;
        return;
      end if;
      ln_existe :=null;
      
      select NVL(COUNT(*),0) INTO ln_existe
      from temp_d01_v_3 d01
      where d01.paisnacimiento is  null 
      and d01.tipoidentificacion in ('C','P','F');
       if ln_existe<>0 then
            insert into temp_validaciones_r values('D01','Pais Nacimiento Incorrecto: '||ln_existe);
        PV_ERROR:='Existen Identificaciones duplicadas.. total reg.: '||ln_existe;
        open c_validacion for select * from temp_validaciones_r;
        commit;
        return;
      end if;
      ln_existe :=null;
      
      
      select NVL(COUNT(*),0) INTO ln_existe
      from temp_d01_v_3 d01
      where d01.codidentificacion is  null;
      if ln_existe<>0 then
            insert into temp_validaciones_r values('D01','Codigo Identificacion NUll: '||ln_existe);
        PV_ERROR:='Existen Identificaciones duplicadas.. total reg.: '||ln_existe;
        open c_validacion for select * from temp_validaciones_r;
        commit;
        return;
      end if;
      ln_existe :=null;
      
      select NVL(COUNT(*),0) INTO ln_existe
      from temp_d01_v_3 d01
      where( d01.tipocuenta NOT in ('V','P','R') OR D01.TIPOCUENTA IS NULL );
      if ln_existe<>0 then
            insert into temp_validaciones_r values('D01','Tipo Cuenta incorrecto o null: '||ln_existe);
        PV_ERROR:='Existen Identificaciones duplicadas.. total reg.: '||ln_existe;
        open c_validacion for select * from temp_validaciones_r;
        commit;
        return;
      end if;
      ln_existe :=null;
      
      SELECT SUM(CANT) INTO ln_existe
      FROM (
        select NVL(COUNT(*),0) AS CANT
        from temp_d01_v_3 d01
        where d01.bandamaduracion is null 
        and tipocuenta='P'
        union all
        select NVL(COUNT(*),0) AS CANT
        from temp_d01_v_3 d01
        where d01.bandamaduracion is not null 
        and tipocuenta in ('R','V')
      ) V;
       if ln_existe<>0 then
            insert into temp_validaciones_r values('D01','Banda de Maduracion Incorrecta: '||ln_existe);
        PV_ERROR:='Existen Identificaciones duplicadas.. total reg.: '||ln_existe;
        open c_validacion for select * from temp_validaciones_r;
        commit;
        return;
      end if;
      ln_existe :=null;
      
  END P_VALIDA_ESTRUCTURAS;
------

PROCEDURE P_VALIDA_TOTAL_CARTERA(Pd_FechaFinal    in date,
                                 Pv_error     out Varchar2)
IS
   LN_SALDOCONTA   NUMBER(16,2):=0; 
   LN_SALDO_R04    NUMBER(16,2):=0; 
   LN_DIFERENCIA   NUMBER(16,2):=0;
BEGIN

      SELECT SUM(SALDOSEG),SUM(SALDO_R04), SUM(DIFERENCIA)
      INTO
      LN_SALDOCONTA, LN_SALDO_R04, LN_DIFERENCIA
      FROM ( 
          SELECT NUMERO_CREDITO, TAB1.*, SALDOSEG-NVL(SALDO_R04,0) DIFERENCIA 
          FROM (
          --
              SELECT NUMERO_CREDITO,SALDOSEG,
              (SELECT SUM(VALOR_POR_VENCER_1_30)+SUM(VALOR_POR_VENCER_31_90)+SUM(VALOR_POR_VENCER_91_180) +
              SUM(VALOR_POR_VENCER_181_360)+SUM(VALOR_POR_VENCER_MAS_360)+SUM(VALOR_NO_DEVENGA_1_30)+
              SUM(VALOR_NO_DEVENGA_31_90)+SUM(VALOR_NO_DEVENGA_91_180)+SUM(VALOR_NO_DEVENGA_181_360)+
              SUM(VALOR_NO_DEVENGA_MAS_360)+SUM(VALOR_VENCIDO_1_30)+SUM(VALOR_VENCIDO_31_90)+
              SUM(VALOR_VENCIDO_91_180)+SUM(valor_vencido_181_360)+SUM(valor_vencido_mas_360)+
              SUM( valor_vencido_181_270)+SUM(valor_vencido_mas_270)+
              SUM(valor_vencido_91_270)+SUM(valor_vencido_271_360)+SUM(valor_vencido_361_720)+SUM(valor_vencido_mas_720)
              FROM TEMP_C02 WHERE NUMERO_OPERACION=TAB.NUMERO_CREDITO) SALDO_R04  
              FROM (
                    SELECT h.numero_credito,
                    SUM(H.CAPITAL-H.CAPITALPAGSEG) SALDOSEG
                  FROM  CRED_HISTORIAL_REC_CARTERA H,CRED_HISTORIAL_CREDITOS P
                  WHERE TRUNC(H.FGENERA)= TRUNC(Pd_FechaFinal)
                  AND H.NUMERO_CREDITO=P.NUMERO_CREDITO
                  AND H.CAPITAL>H.CAPITALPAGSEG
                  AND H.ESTADO_CARSEG<>'S'
                  AND P.ESTADO_CRED='L'
                  AND TRUNC(P.FECHA_GENERA)=TRUNC(Pd_FechaFinal)
                    GROUP BY h.numero_credito
                    ORDER BY h.numero_credito
              ) TAB
          ) TAB1
      ) TAB2;

      IF LN_DIFERENCIA> 0 THEN
         PV_ERROR:='Existe diferencia entre el reporte contable: '|| ' TOTAL REP.CONTABLE: ' || LN_SALDOCONTA || ' REPORTE R04: ' || LN_SALDO_R04 || ' DIFERENCIA: ' || LN_DIFERENCIA;
      END IF;
EXCEPTION  WHEN OTHERS THEN
    Pv_Error:=SQLERRM;
END P_VALIDA_TOTAL_CARTERA;           
----
PROCEDURE P_CORRIGE_CALIFICACION_PROPIA(Pv_error     out Varchar2)
IS
BEGIN
return;
--ACTUALIZA CRED. EDUCATIVO
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='B1',
DIAS_MOROCIDAD=66
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT C2.*,
    valor_no_devenga_1_30+valor_no_devenga_31_90+ valor_no_devenga_91_180+ 
    valor_no_devenga_181_360+ valor_no_devenga_mas_360+ 
    valor_vencido_1_30+ valor_vencido_31_90+ valor_vencido_91_180+ 
    valor_vencido_181_360+ valor_vencido_mas_360+
    valor_vencido_181_270+ valor_vencido_mas_270+ 
    valor_vencido_91_270+  valor_vencido_271_360+
    valor_vencido_361_720+ valor_vencido_mas_720  TOTAL_VENCIDO

    FROM TEMP_C02  C2, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    C2.NUMERO_OPERACION=C2.NUMERO_OPERACION
    AND TIPO_CREDITO IN ('EV')
) TAB WHERE  TOTAL_VENCIDO>0
AND CALIFICACION_PROPIA IN
('A1', 'A2', 'A3')
);

--ACTUALIZA CRED. DE VIVIENDA
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='B1',
DIAS_MOROCIDAD=66
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT C2.*,

    valor_no_devenga_1_30+valor_no_devenga_31_90+ valor_no_devenga_91_180+ 
    valor_no_devenga_181_360+ valor_no_devenga_mas_360+ 
    valor_vencido_1_30+ valor_vencido_31_90+ valor_vencido_91_180+ 
    valor_vencido_181_360+ valor_vencido_mas_360+
    valor_vencido_181_270+ valor_vencido_mas_270+ 
    valor_vencido_91_270+  valor_vencido_271_360+
    valor_vencido_361_720+ valor_vencido_mas_720 
    
    TOTAL_VENCIDO
    FROM TEMP_C02  C2, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE C2.NUMERO_OPERACION=R2.NUMERO_OPERACION
    AND TIPO_CREDITO IN ('VD')
) TAB WHERE  TOTAL_VENCIDO>0
AND CALIFICACION_PROPIA IN
('A1', 'A2', 'A3')
);

--ACTUALIZA COMERCIAL
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='B1',
DIAS_MOROCIDAD=36
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT R4.*,
    
    valor_no_devenga_1_30+valor_no_devenga_31_90+ valor_no_devenga_91_180+ 
    valor_no_devenga_181_360+ valor_no_devenga_mas_360+ 
    valor_vencido_1_30+ valor_vencido_31_90+ valor_vencido_91_180+ 
    valor_vencido_181_360+ valor_vencido_mas_360+
    valor_vencido_181_270+ valor_vencido_mas_270+ 
    valor_vencido_91_270+  valor_vencido_271_360+
    valor_vencido_361_720+ valor_vencido_mas_720  TOTAL_VENCIDO

    FROM TEMP_C02  R4, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    R4.NUMERO_OPERACION=R2.NUMERO_OPERACION
    AND TIPO_CREDITO IN ('CM')
) TAB WHERE  TOTAL_VENCIDO>0
AND CALIFICACION_PROPIA IN
('A1', 'A2', 'A3')
);

--ACTUALIZA DE CONSUMO
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='B1',
DIAS_MOROCIDAD=36
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT R4.*,

    valor_no_devenga_1_30+valor_no_devenga_31_90+ valor_no_devenga_91_180+ 
    valor_no_devenga_181_360+ valor_no_devenga_mas_360+ 
    valor_vencido_1_30+ valor_vencido_31_90+ valor_vencido_91_180+ 
    valor_vencido_181_360+ valor_vencido_mas_360+
    valor_vencido_181_270+ valor_vencido_mas_270+ 
    valor_vencido_91_270+  valor_vencido_271_360+
    valor_vencido_361_720+ valor_vencido_mas_720 TOTAL_VENCIDO

    FROM TEMP_C02  R4, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    R4.NUMERO_OPERACION=R2.NUMERO_OPERACION
    AND TIPO_CREDITO IN ('NM','PN')
) TAB WHERE  TOTAL_VENCIDO>0
AND CALIFICACION_PROPIA IN
('A1', 'A2', 'A3')
);

--ACTUALIZA DE MICRO
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='B1',
DIAS_MOROCIDAD=36
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT R4.*,

    valor_no_devenga_1_30+valor_no_devenga_31_90+ valor_no_devenga_91_180+ 
    valor_no_devenga_181_360+ valor_no_devenga_mas_360+ 
    valor_vencido_1_30+ valor_vencido_31_90+ valor_vencido_91_180+ 
    valor_vencido_181_360+ valor_vencido_mas_360+
    valor_vencido_181_270+ valor_vencido_mas_270+ 
    valor_vencido_91_270+  valor_vencido_271_360+
    valor_vencido_361_720+ valor_vencido_mas_720 
    TOTAL_VENCIDO

    FROM TEMP_C02  R4, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    R4.NUMERO_OPERACION=R2.NUMERO_OPERACION
    AND TIPO_CREDITO IN ('MD','MS','MM','MA')
) TAB WHERE  TOTAL_VENCIDO>0
AND CALIFICACION_PROPIA IN
('A1', 'A2', 'A3')
);
commit;

-- POR VENCER
--ACTUALIZA CART. COMERCIAL
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='A3',
DIAS_MOROCIDAD=21
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT R4.*,
    VALOR_POR_VENCER_1_30+VALOR_POR_VENCER_31_90+VALOR_POR_VENCER_91_180 +
    VALOR_POR_VENCER_181_360+VALOR_POR_VENCER_MAS_360 TOTAL_POR_VENCER

    FROM TEMP_C02  R4, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    R4.NUMERO_OPERACION=R2.NUMERO_OPERACION
    AND TIPO_CREDITO IN ('CM')
) TAB WHERE  TOTAL_POR_VENCER>0
AND CALIFICACION_PROPIA IN
('B1', 'B2', 'C1', 'C2', 'D','E')
);

--ACTUALIZA CART. CONSUMO
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='A3',
DIAS_MOROCIDAD=21
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT R4.*,
    VALOR_POR_VENCER_1_30+VALOR_POR_VENCER_31_90+VALOR_POR_VENCER_91_180 +
    VALOR_POR_VENCER_181_360+VALOR_POR_VENCER_MAS_360 TOTAL_POR_VENCER

    FROM TEMP_C02  R4, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    R4.NUMERO_OPERACION=R2.NUMERO_OPERACION
    AND TIPO_CREDITO IN ('NM','PN')
) TAB WHERE  TOTAL_POR_VENCER>0
AND CALIFICACION_PROPIA IN
('B1', 'B2', 'C1', 'C2', 'D','E')
);

--ACTUALIZA CART. VIVIENDA
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='A3',
DIAS_MOROCIDAD=36
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT R4.*,
    VALOR_POR_VENCER_1_30+VALOR_POR_VENCER_31_90+VALOR_POR_VENCER_91_180 +
    VALOR_POR_VENCER_181_360+VALOR_POR_VENCER_MAS_360 TOTAL_POR_VENCER

    FROM TEMP_C02  R4, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    R4.NUMERO_OPERACION=R2.NUMERO_OPERACION
    AND TIPO_CREDITO IN ('VD')
) TAB WHERE  TOTAL_POR_VENCER>0
AND CALIFICACION_PROPIA IN
('B1', 'B2', 'C1', 'C2', 'D','E')
);

--ACTUALIZA CART. MICRO
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='A3',
DIAS_MOROCIDAD=21
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT R4.*,
    VALOR_POR_VENCER_1_30+VALOR_POR_VENCER_31_90+VALOR_POR_VENCER_91_180 +
    VALOR_POR_VENCER_181_360+VALOR_POR_VENCER_MAS_360 TOTAL_POR_VENCER

    FROM TEMP_C02  R4, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    R4.NUMERO_OPERACION=R2.NUMERO_OPERACION
    AND  TIPO_CREDITO IN ('MD','MS','MM','MA')
) TAB WHERE  TOTAL_POR_VENCER>0
AND CALIFICACION_PROPIA IN
('B1', 'B2', 'C1', 'C2', 'D','E')
);

--ACTUALIZA CART. EDUCATIVO
UPDATE TEMP_C02 SET CALIFICACION_PROPIA='A3',
DIAS_MOROCIDAD=36
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT R4.*,
    VALOR_POR_VENCER_1_30+VALOR_POR_VENCER_31_90+VALOR_POR_VENCER_91_180 +
    VALOR_POR_VENCER_181_360+VALOR_POR_VENCER_MAS_360 TOTAL_POR_VENCER

    FROM TEMP_C02  R4, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    R4.NUMERO_OPERACION=R2.NUMERO_OPERACION
    AND TIPO_CREDITO IN ('EV')
) TAB WHERE  TOTAL_POR_VENCER>0
AND CALIFICACION_PROPIA IN
('B1', 'B2', 'C1', 'C2', 'D','E')
);
COMMIT;
/*
Si el valor de este campo es mayor a cero, entonces la calificacion propia debe ser ?E?
y debe colocarse el valor de 1 (un dolar) en la casilla que corresponda a cartera vencida,
dependiendo del tipo de credito:
*/

--ACTUALIZA CREDITOS COMERCIALES
update TEMP_C02
set CALIFICACION_PROPIA='E',
VALOR_VENCIDO_MAS_720=1
WHERE FECHA_CASTIGO IS NOT NULL
AND CODIGO_GRUPO = 1;
commit;

--ACTUALIZA CREDITOS DE CONSUMO PRIORITARIO "PN"
update TEMP_C02
set CALIFICACION_PROPIA='E',
VALOR_VENCIDO_MAS_270=1
WHERE FECHA_CASTIGO IS NOT NULL
AND CODIGO_GRUPO = 2;
commit;

--ACTUALIZA CREDITOS DE INMOBILIARIO "IN"
update TEMP_C02
set CALIFICACION_PROPIA='E',
VALOR_VENCIDO_MAS_720=1
WHERE FECHA_CASTIGO IS NOT NULL
AND CODIGO_GRUPO = 3;
commit;

--ACTUALIZA CREDITOS DE MICROCREDITO "MM","MS","MA"
update TEMP_C02
set CALIFICACION_PROPIA='E',
VALOR_VENCIDO_MAS_360=1
WHERE FECHA_CASTIGO IS NOT NULL
AND CODIGO_GRUPO = 4;
commit;

UPDATE TEMP_C02 T
  SET T.CALIFICACION_PROPIA = 'D'
WHERE T.VALOR_DEMANDA_JUDICIAL > 0 
AND T.CALIFICACION_PROPIA NOT IN('D','E');




/*
Si el valor de este campo es mayor a cero, entonces la calificacion propia debe ser ?D? o ?E?,
siempre y cuando el campo tipo de credito (estructura R02) corresponda creditos comerciales, codigos: ?CM?.
*/

/*UPDATE TEMP_C02 SET VALOR_DEMANDA_JUDICIAL=0
WHERE NUMERO_OPERACION IN
(
SELECT NUMERO_OPERACION FROM (
    SELECT R4.*
    FROM TEMP_C02  R4, (SELECT NUMERO_OPERACION, TIPO_CREDITO FROM TEMP_C01
    UNION SELECT  NUMERO_OPERACION, TIPO_CREDITO FROM SEPS_HISTORICO_C01) r2
    WHERE
    R4.NUMERO_OPERACION=R2.NUMERO_OPERACION
   -- AND TIPO_CREDITO IN ('CM','PN')
    AND CALIFICACION_PROPIA NOT IN ('D','E')
) TAB WHERE VALOR_DEMANDA_JUDICIAL>0
);*/


commit;
EXCEPTION  WHEN OTHERS THEN
    Pv_Error:=SQLERRM;
END P_CORRIGE_CALIFICACION_PROPIA;

  --================================================================================
  --================================================================================

  PROCEDURE P_ID_REPRESENTANTE( Pn_CodigoEmpresa  in number,
                                Pn_CodigoSocio    in number,
                                Pv_NumeroId       out varchar2,
                                Pv_CodigoError    out number)
  IS
  BEGIN
    SELECT NVL(SO.SING_CEDULA_REPRESENTANTE,CC.APONUMID)
    INTO PV_NUMEROID
    FROM SOCIOS_SOLISOC_PERS_NATURAL SO,SOCIOS CC
    WHERE CC.CODIGO_SOCIO=SO.CODIGO_SOCIO
    AND CC.CODIGO_EMPRESA=SO.CODIGO_EMPRESA
    AND CC.CODIGO_SOCIO=Pn_CodigoSocio
    AND CC.CODIGO_EMPRESA=Pn_CodigoEmpresa;
  EXCEPTION
  WHEN OTHERS THEN
    Pv_CodigoError:=SQLERRM;
  END;
  --================================================================================
  --================================================================================

  PROCEDURE P_ID( Pn_CodigoEmpresa  in number,
                  Pn_CodigoSocio    in number,
                  Pv_NumeroId       out varchar2,
                  Pv_CodigoError    out number)
  IS
  BEGIN
    SELECT CC.MCLI_NUMERO_ID
    INTO PV_NUMEROID
    FROM SOCIOS CC
    WHERE CC.CODIGO_SOCIO=PN_CODIGOSOCIO
    AND CODIGO_EMPRESA=Pn_CodigoEmpresa;
  EXCEPTION
  WHEN OTHERS THEN
    Pv_CodigoError:=SQLERRM;
  END;
---
PROCEDURE P_CIERRA_ESTRUCTURAS(Pd_FechaFinal    in date,
                               Pv_error     out Varchar2)
IS
  LN_EXISTE             number:=0;
  
BEGIN
---RETURN;
 
     select count(*) into LN_EXISTE
      from SEPS_HISTORICO_C01
      WHERE FECHA_INICIO_REPORTE=TO_DATE('01/'||to_char(Pd_fechaFinal,'mm')||'/'||to_char(Pd_fechaFinal,'yyyy'),'DD/MM/yyyy')
      AND fecha_corte_reporte=Pd_fechaFinal
      and ENVIADO_SEPS='S';
      
      if nvl(ln_existe,0)<=0 then
         UPDATE  SEPS_HISTORICO_C01 SET ENVIADO_SEPS='S'
         WHERE  FECHA_INICIO_REPORTE=TO_DATE('01/'||to_char(Pd_fechaFinal,'mm')||'/'||to_char(Pd_fechaFinal,'yyyy'),'DD/MM/yyyy')
         AND TRUNC(FECHA_CORTE_REPORTE)=Pd_FechaFinal;
      end if;

      select count(*) into LN_EXISTE
      from SEPS_HISTORICO_C02
      WHERE fecha_corte_reporte=Pd_fechaFinal
      and ENVIADO_SEPS='S';

     if nvl(ln_existe,0)<=0 then
          UPDATE  SEPS_HISTORICO_C02 SET ENVIADO_SEPS='S'
          WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_FechaFinal;
      end if;
      
     select count(*) into LN_EXISTE
      from SEPS_HISTORICO_C03
      WHERE fecha_corte_reporte=Pd_fechaFinal
      and ENVIADO_SEPS='S';

      if nvl(ln_existe,0)<=0 then
          UPDATE  SEPS_HISTORICO_C03 SET ENVIADO_SEPS='S'
          WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_FechaFinal;
      end if;

    COMMIT;

EXCEPTION WHEN OTHERS THEN
  Pv_error:=SQLERRM;
END;

PROCEDURE P_CIERRA_ESTRUCTURAS_S01(Pd_FechaFinal    in date,
                                   Pv_error     out Varchar2)
IS
ln_contador number:=0;
BEGIN

   select count(*) into ln_contador from SEPS_HISTORICO_S01
   where  TRUNC(FECHA_CORTE_REPORTE)=Pd_FechaFinal
   and ENVIADO_SEPS='S';
   
   if ln_contador =0 then
    update  SEPS_HISTORICO_S01 SET ENVIADO_SEPS='S'
    where TRUNC(FECHA_CORTE_REPORTE)=Pd_FechaFinal;
    commit;
    else 
    Pv_error:='La estructura S01 ya ha sido cerrada anteriormente';
   end if;
 
EXCEPTION WHEN OTHERS THEN
  Pv_error:=SQLERRM;
END;

PROCEDURE P_CIERRA_ESTRUCTURAS_D01(Pd_FechaFinal    in date,
                               Pv_error     out Varchar2)
IS
ln_contador number:=0;
BEGIN

   select count(*) into ln_contador from coopcrea.seps_historico_d01_v_3
   where  TRUNC(FECHA_CORTE_REPORTE)=Pd_FechaFinal
   and ENVIADO_SEPS='S';
   
   if ln_contador =0 then
    update  seps_historico_d01_v_3 SET ENVIADO_SEPS='S'
    where TRUNC(FECHA_CORTE_REPORTE)=Pd_FechaFinal;
    commit;
    else 
    Pv_error:='La estructura D01 ya ha sido cerrada anteriormente';
   end if;

EXCEPTION WHEN OTHERS THEN
  Pv_error:=SQLERRM;
END;

PROCEDURE P_CIERRA_ESTRUCTURAS_D01_V_3(Pd_FechaFinal    in date,
                                     Pv_error     out Varchar2)
IS
ln_contador number:=0;
BEGIN

   select count(*) into ln_contador from seps_historico_d01_v_3
   where  TRUNC(FECHA_CORTE_REPORTE)=Pd_FechaFinal
   and ENVIADO_SEPS='S';
   
   if ln_contador =0 then
    update  seps_historico_d01_v_3 SET ENVIADO_SEPS='S'
    where TRUNC(FECHA_CORTE_REPORTE)=Pd_FechaFinal;
    commit;
   end if;

EXCEPTION WHEN OTHERS THEN
  Pv_error:=SQLERRM;
END;

PROCEDURE P_S01_V_2 (Pd_fechaInicial      in  date,
                     Pd_fechaFinal        in  date,
                     pv_error             out varchar2) 
  IS
      ln_existe            number:=0;
      Lv_CodigoError       varchar2(800):=null;
      ld_fecha_anterior    date:=null;
      ln_suma_reporte      number(16,2):=0;
      ln_saldo_contable    number(16,2):=0;
      ln_diferencia        number(16,2):=0;
      lv_cuenta_contable   varchar2(30):=null;
      --variable para ejecucion dinamica.
      lv_orden               varchar2(2000):=null;
      c_sqlstm               integer;
      Ok                     integer;  
      --            
  BEGIN
  EXECUTE IMMEDIATE 'alter session set nls_date_format="dd/mm/yyyy hh24:mi:ss"';    
     
  DELETE TEMP_S01_V_2;
  COMMIT;
   
    if trunc(Pd_fechaFinal)=to_date('31/03/2017','dd/mm/yyyy') then
       ld_fecha_anterior:= to_date('01/01/1900','dd/mm/yyyy');
    else
       ld_fecha_anterior:=Pd_fechaInicial-1;
    end if;  

    --INGRESOS SOCIOS, CLIENTES
    insert into TEMP_S01_V_2
    
      ----------------------------------------------------------------
      --------------------personas naturales--------------------------
      ----------------------------------------------------------------
      select tipoIdentificacion,numeroIdentificacion,apellidosnombres,fechaNacimiento,paisNacimiento,
      genero,valorCertifAportPeriodoAct,fechaIngreso,VALIDAR_CED_RUC,sucursal,codigo_socio,edad,
      case when edad <18 then 'MENOR_EDAD'
          when edad > 99 then 'EDAD_SUP_99'
      end menor_edad,
      case when paisNacimiento = 'SIN' then
      'revisarLugarNacmiento'  
      end revisarLugarNac,
      validarNombre,codigo_estado,cuen_numero_cuenta,codigo_producto, sucursal_socio

      from (
      select ss.codigo_identificacion tipoIdentificacion,
             mcli_numero_id numeroIdentificacion,
             trim(ss.mcli_apellido_pat) ||' '|| trim(ss.mcli_apellido_mat)||' '|| trim(ss.mcli_nombres) apellidosnombres,
             --sing_fecnaci fechaNacimiento, 
             mcli_fecnaci fechaNacimiento, 
             (case when substr(pn.sing_lugnaci,1,2) = '01'then 'ECU' 
             else (select nacionalidad from sifv_pais where codigo_pais =pn.sing_lugnaci)
             end ) paisNacimiento,
             sing_sexo genero,  
             round(cp.saldo_total,2)   valorCertifAportPeriodoAct,
             trunc(cta.cuen_fecha_apertura )  fechaIngreso,

      case when ss.codigo_identificacion in('C') then
      DECODE (f_valida_cedula(substr(MCLI_NUMERO_ID,1,10)),1,'CORRECTA','INCORECTA') --hay que validar ruc tambien
      when ss.codigo_identificacion in('R') then
      DECODE (f_valida_ruc(substr(MCLI_NUMERO_ID,1,13)),1,'CORRECTA','INCORECTA')
      end VALIDAR_CED_RUC,   
      (select descripcion from sifv_sucursales s where s.codigo_sucursal=cp.sucursal_socio)sucursal,
      ss.codigo_socio,
      FLOOR(months_between(Pd_fechaFinal,ss.mcli_fecnaci)/12)  AS EDAD,
      case when ss.SING_TIPOPERSONA = 1 then
      DECODE (F_BUSCA_CARACTER_ESPECIAL_EST(replace(ss.mcli_apellido_pat||ss.mcli_apellido_mat||ss.mcli_nombres,'.',null)),'OK',' ','CORREGIR')end validarNombre,
      cp.codigo_estado,cta.cuen_numero_cuenta,cta.codigo_producto, cp.sucursal_socio
      from capta_saldos_diarios_cuentas cp,capta_cuentas_socios cta, socios ss ,socios_solisoc_datos_generales ssd,
      socios_solisoc_pers_natural pn
      where cp.fecha           = Pd_fechaFinal
      and  cp.codigo_socio    = ssd.codigo_socio
      and  pn.codigo_socio    = ssd.codigo_socio  
      and  cp.codigo_producto = 2  
      and  cp.codigo_estado   = 1
      and  cp.saldo_total >0 
      and  ss.codigo_socio    = ssd.codigo_socio
      and  cp.cuen_numero_cuenta = cta.cuen_numero_cuenta
      and  cp.codigo_producto = cta.codigo_producto
      and  trunc(cta.cuen_fecha_apertura)  between Pd_fechaInicial and Pd_fechaFinal
      ) 
      UNION ALL
      ----------------------------------------------------------------
      --------------------personas juridica---------------------------
      ----------------------------------------------------------------
      select tipoIdentificacion,numeroIdentificacion,razonSocial,fechaNacimiento,paisNacimiento,
      genero,valorCertifAportPeriodoAct,fechaIngreso,VALIDAR_CED_RUC,sucursal,codigo_socio,
      edad,
      case when edad <18 then 'MENOR_EDAD'
          when edad > 99 then 'EDAD_SUP_99'
      end menor_edad,
      case when paisNacimiento = 'SIN' then
      'revisarLugarNacmiento'  
      end revisarLugarNac,
      validarNombre,codigo_estado,cuen_numero_cuenta,codigo_producto, sucursal_socio

      from (
      select ss.codigo_identificacion tipoIdentificacion,
             mcli_numero_id numeroIdentificacion,
             trim(ju.sing_razon_social) razonSocial,
             
             null fechaNacimiento, 
             null paisNacimiento, 
             'N' genero,  
             round(cp.saldo_total,2)   valorCertifAportPeriodoAct,
             trunc(cta.cuen_fecha_apertura )  fechaIngreso,

      case when ss.codigo_identificacion in('C') then
      DECODE (f_valida_cedula(substr(MCLI_NUMERO_ID,1,10)),1,'CORRECTA','INCORECTA') --hay que validar ruc tambien
      when ss.codigo_identificacion in('R') then
      DECODE (f_valida_ruc(substr(MCLI_NUMERO_ID,1,13)),1,'CORRECTA','INCORECTA')
      end VALIDAR_CED_RUC,    
      (select descripcion from sifv_sucursales s where s.codigo_sucursal=cp.sucursal_socio)sucursal,
      ss.codigo_socio,
      null as edad,
      case when ss.SING_TIPOPERSONA = 1 then
      DECODE (F_BUSCA_CARACTER_ESPECIAL_EST(trim(ju.sing_razon_social)),'OK',' ','CORREGIR')
      end validarNombre,
      cp.codigo_estado,cta.cuen_numero_cuenta,cta.codigo_producto, cp.sucursal_socio
          
      from capta_saldos_diarios_cuentas cp,capta_cuentas_socios cta, socios ss ,socios_solisoc_datos_generales ssd,
      socios_solisoc_pers_juridica ju
      where cp.fecha   = Pd_fechaFinal
      and  cp.codigo_socio    = ssd.codigo_socio
      and  ju.codigo_socio    = ssd.codigo_socio  
      and  cp.codigo_producto = 2  
      and  cp.codigo_estado   = 1
      and  cp.saldo_total >0 
      and  ss.codigo_socio    = ssd.codigo_socio
      and  cp.cuen_numero_cuenta = cta.cuen_numero_cuenta
      and  cp.codigo_producto = cta.codigo_producto
      and  trunc(cta.cuen_fecha_apertura) between Pd_fechaInicial and Pd_fechaFinal
      )
      
      /*UNION ALL
      ----considerar para los socios de abosorbidos de PROFUTURO DESDE EL CODIGO---
      --SOCIO 20001 and  cp.codigo_socio <=  27000   ------------------------------     
 select tipoIdentificacion,numeroIdentificacion,apellidosnombres,fechaNacimiento,paisNacimiento,
      genero,valorCertifAportPeriodoAct,fechaIngreso,VALIDAR_CED_RUC,sucursal,codigo_socio,edad,
      case when edad <18 then 'MENOR_EDAD'
          when edad > 99 then 'EDAD_SUP_99'
      end menor_edad,
      case when paisNacimiento = 'SIN' then
      'revisarLugarNacmiento'  
      end revisarLugarNac,
      validarNombre,codigo_estado,cuen_numero_cuenta,codigo_producto

      from (
      select ss.codigo_identificacion tipoIdentificacion,
             mcli_numero_id numeroIdentificacion,
             trim(ss.mcli_apellido_pat) ||' '|| trim(ss.mcli_apellido_mat)||' '|| trim(ss.mcli_nombres) apellidosnombres,
             sing_fecnaci fechaNacimiento, 
             (case when substr(pn.sing_lugnaci,1,2) = '01'then 'ECU' 
             else (select nacionalidad from sifv_pais where codigo_pais =pn.sing_lugnaci)
             end ) paisNacimiento,
             sing_sexo genero,  
             round(cp.saldo_total,2)   valorCertifAportPeriodoAct,
             trunc(cta.cuen_fecha_apertura )  fechaIngreso,

      case when ss.codigo_identificacion in('C') then
      DECODE (f_valida_cedula(substr(MCLI_NUMERO_ID,1,10)),1,'CORRECTA','INCORECTA') --hay que validar ruc tambien
      when ss.codigo_identificacion in('R') then
      DECODE (f_valida_ruc(substr(MCLI_NUMERO_ID,1,13)),1,'CORRECTA','INCORECTA')
      end VALIDAR_CED_RUC,   
      (select descripcion from sifv_sucursales s where s.codigo_sucursal=ss.codigo_sucursal)sucursal,
      ss.codigo_socio,
      FLOOR(months_between(Pd_fechaFinal,ss.mcli_fecnaci)/12)  AS EDAD,
      case when ss.SING_TIPOPERSONA = 1 then
      DECODE (F_BUSCA_CARACTER_ESPECIAL_EST(replace(ss.mcli_apellido_pat||ss.mcli_apellido_mat||ss.mcli_nombres,'.',null)),'OK',' ','CORREGIR')end validarNombre,
      cp.codigo_estado,cta.cuen_numero_cuenta,cta.codigo_producto
      from capta_saldos_diarios_cuentas cp,capta_cuentas_socios cta, socios ss ,socios_solisoc_datos_generales ssd,
      socios_solisoc_pers_natural pn
      where cp.fecha           = Pd_fechaFinal
      and  cp.codigo_socio    = ssd.codigo_socio
      and  pn.codigo_socio    = ssd.codigo_socio  
      and  cp.codigo_producto = 2  
      and  cp.codigo_estado   = 1
      and  cp.saldo_total >0 
      and  ss.codigo_socio    = ssd.codigo_socio
      and  cp.cuen_numero_cuenta = cta.cuen_numero_cuenta
      and  cp.codigo_producto = cta.codigo_producto
      and cp.codigo_socio > = 20001 and  cp.codigo_socio <=  27000     

     -- and  cta.cuen_fecha_apertura  between Pd_fechaInicial and Pd_fechaFinal
      ) 
      UNION ALL
      ----------------------------------------------------------------
      --------------------personas juridica---------------------------
      ----------------------------------------------------------------
      select tipoIdentificacion,numeroIdentificacion,razonSocial,fechaNacimiento,paisNacimiento,
      genero,valorCertifAportPeriodoAct,fechaIngreso,VALIDAR_CED_RUC,sucursal,codigo_socio,
      edad,
      case when edad <18 then 'MENOR_EDAD'
          when edad > 99 then 'EDAD_SUP_99'
      end menor_edad,
      case when paisNacimiento = 'SIN' then
      'revisarLugarNacmiento'  
      end revisarLugarNac,
      validarNombre,codigo_estado,cuen_numero_cuenta,codigo_producto

      from (
      select ss.codigo_identificacion tipoIdentificacion,
             mcli_numero_id numeroIdentificacion,
             trim(ju.sing_razon_social) razonSocial,
             
             null fechaNacimiento, 
             null paisNacimiento, 
             'N' genero,  
             round(cp.saldo_total,2)   valorCertifAportPeriodoAct,
             trunc(cta.cuen_fecha_apertura )  fechaIngreso,

      case when ss.codigo_identificacion in('C') then
      DECODE (f_valida_cedula(substr(MCLI_NUMERO_ID,1,10)),1,'CORRECTA','INCORECTA') --hay que validar ruc tambien
      when ss.codigo_identificacion in('R') then
      DECODE (f_valida_ruc(substr(MCLI_NUMERO_ID,1,13)),1,'CORRECTA','INCORECTA')
      end VALIDAR_CED_RUC,    
      (select descripcion from sifv_sucursales s where s.codigo_sucursal=ss.codigo_sucursal)sucursal,
      ss.codigo_socio,
      null as edad,
      case when ss.SING_TIPOPERSONA = 1 then
      DECODE (F_BUSCA_CARACTER_ESPECIAL_EST(trim(ju.sing_razon_social)),'OK',' ','CORREGIR')
      end validarNombre,
      cp.codigo_estado,cta.cuen_numero_cuenta,cta.codigo_producto
          
      from capta_saldos_diarios_cuentas cp,capta_cuentas_socios cta, socios ss ,socios_solisoc_datos_generales ssd,
      socios_solisoc_pers_juridica ju
      where cp.fecha           = Pd_fechaFinal
      and  cp.codigo_socio    = ssd.codigo_socio
      and  ju.codigo_socio    = ssd.codigo_socio  
      and  cp.codigo_producto = 2  
      and  cp.codigo_estado   = 1
      and  cp.saldo_total >0 
      and  ss.codigo_socio    = ssd.codigo_socio
      and  cp.cuen_numero_cuenta = cta.cuen_numero_cuenta
      and  cp.codigo_producto = cta.codigo_producto
      and cp.codigo_socio > = 20001 and  cp.codigo_socio <=  27000     
     
      );        */           
                   
    COMMIT;                       

---return;
    
    --ejecuta actualizaciones especiales
    for i in (
        select * 
        from SEPS_CAMBIOS_ESPECIALES 
        where fecha_corte=Pd_fechaFinal
        and estructura='S01_V_2'
        order by orden
        )
    loop
        lv_orden := i.instruccion;
        BEGIN
          c_sqlstm := dbms_sql.open_cursor;
          dbms_sql.parse ( c_sqlstm, lv_ORDEN, 1 );
          Ok := dbms_sql.execute ( c_sqlstm );
          commit;
        exception when others then
          Ok:=0;
        END;
    end loop; 
            
     UPDATE TEMP_S01_V_2 v2
     SET VALORCERTIFAPORTPERIODO
           =(select sum(VALORCERTIFAPORTPERIODO)
              from TEMP_S01_V_2 v
              where v.numeroidentificacion = v2.numeroidentificacion )
      
      where v2.numeroidentificacion in(select numeroidentificacion
                                       from TEMP_S01_V_2 
                                        group by numeroidentificacion
                                         having count(*)>1);
                                         
      
      delete from TEMP_S01_V_2
      where numeroidentificacion in (select numeroidentificacion  from TEMP_S01_V_2 
                                      group by numeroidentificacion
                                       having count(*)>1)
      and cuen_numero_cuenta not in 
                            (select min(v.cuen_numero_cuenta)
                            from TEMP_S01_V_2 v, (select numeroidentificacion from TEMP_S01_V_2 
                                                   group by numeroidentificacion
                                                     having count(*)>1)tab
                            where v.numeroidentificacion =tab.numeroidentificacion
                            group by v.numeroidentificacion);

    
    --GENERA HISTORICOS
    DELETE FROM seps_historico_S01_V_2
    WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_fechaFinal
    AND ENVIADO_SEPS='N';

    insert into seps_historico_S01_V_2
    SELECT Pd_fechaInicial, Pd_fechaFinal, D.TIPOIDENTIFICACION,D.NUMEROIDENTIFICACION,D.APELLIDOSNOMBRES,D.FECHANACIMIENTO,
           D.PAISNACIMIENTO,D.GENERO,D.VALORCERTIFAPORTPERIODO,D.FECHAINGRESO,D.VALIDAR_CED_RUC,D.SUCURSAL,
           D.CODIGO_SOCIO,D.EDAD,D.MENOR_EDAD,D.REVISARLUGARNAC,D.VALIDARNOMBRE,D.CODIGO_ESTADO,D.CUEN_NUMERO_CUENTA,
           D.CODIGO_PRODUCTO,'N', SYSDATE,to_number(to_char(Pd_fechaFinal,'mm')), to_number(to_char(Pd_fechaFinal,'yyyy'))
    FROM TEMP_S01_V_2 D;
    COMMIT;
          
    --VALIDACIONES
    --Valida valor contable
    select sum(valorcertifaportperiodo)
    into ln_suma_reporte
    from TEMP_S01_V_2;

    --Validacion contable.
    begin            
        select cuenta_contable
        into lv_cuenta_contable
        from sifv_rela_prod_cuentas_contab
        where codigo_producto=2
        and codigo_act_financiera=1;
    exception when others then
        pv_error:='No existe configurado cuenta en contable en la tabla <sifv_rela_prod_cuentas_contab> producto: 2';
        return;      
    end;    
       --Valida que los nombres sean correctos
 

    update TEMP_S01_V_2
    set  APELLIDOSNOMBRES =replace(APELLIDOSNOMBRES,'.',null)
    where TIPOIDENTIFICACION NOT IN ('R');
    
    update TEMP_S01_V_2
    set  APELLIDOSNOMBRES = trim(APELLIDOSNOMBRES);
    commit;
  --cambios lili solo para junio
  
    update  TEMP_S01_V_2 vv set vv.valorcertifaportperiodo=38.75
    where vv.numeroidentificacion ='0300414752';

    delete from  TEMP_S01_V_2 vv
    where vv.numeroidentificacion ='306';
    commit;

   --valida que no existan numeros de identificacion repetidas
    /*for r in ( 
      select numeroidentificacion
      from TEMP_S01_V_2 
      group by numeroidentificacion
      having count(*)>1
    )loop
         pv_error:='Numero de Identificacion repetida: '||r.numeroidentificacion ;
         return;
    end loop;*/
    
   
    EXCEPTION WHEN OTHERS THEN
                Lv_CodigoError:=(sqlerrm)||'NO SE PUEDE INSERTAR S01' ;
                pv_error:=Lv_CodigoError;
                rollback;
 END P_S01_V_2;
 
 
 PROCEDURE P_F01_SERV_FINAN (Pd_fechaInicial      in  date,
                            Pd_fechaFinal        in  date,
                            pv_error             out varchar2) 
  IS
      ln_existe            number:=0;
      Lv_CodigoError       varchar2(800):=null;
      ld_fecha_anterior    date:=null;
      ln_suma_reporte      number(16,2):=0;
      ln_saldo_contable    number(16,2):=0;
      ln_diferencia        number(16,2):=0;
      lv_cuenta_contable   varchar2(30):=null;
      Ln_valor_cob_gest    number(16,2):=0;
      Ln_valor_gest        number(16,2):=0;
      Ln_dif_cob_gest      number(16,2):=0;
      Ln_valor_tarifa      number(16,2):=0;
      ln_nro_trasa         number:=0;
      --variable para ejecucion dinamica.
      lv_orden               varchar2(2000):=null;
      c_sqlstm               integer;
      Ok                     integer;  
      Ln_minValor            number(16,2):=0;
      ln_gestionCobro        number:=0;
      --            
  BEGIN
-- return;
  --SELECT * FROM TEMP_F01;
  ---------------------------------------------------------------------------
    ---- SERVICIOS FINANCIEROS DE TRANSACCIONES NORMALES-----------------------
    ---  CONF_CODIGO_TRANSA_SERV_FINAN EN ESTA TABLA SE ENCUENTRA LAS NOTAS
    -----DE DEBITO QUE SE APLICA PARA CADA SERVICIO-----------------------------    
    
    DELETE FROM TEMP_F01;
 
   INSERT INTO TEMP_F01 
    SELECT SUBSTR (CODIGOSERVICIO,1,3)TIPOSERVICIO,CODIGOSERVICIO,TIPOCANAL,
    CASE WHEN TIPOSERVICIO ='SFB' THEN 0
    ELSE ROUND(INGRESOTOTAL/NUMEROTRANSACCIONES,2)   
    END VALORTARIFA,
    NUMEROTRANSACCIONES,
    CASE WHEN TIPOSERVICIO ='SFB' THEN 0
    ELSE INGRESOTOTAL END INGRESOTOTAL,
    DESCRIPCION
    FROM (
        SELECT FI.CODIGO_SEPS_T_52 TIPOSERVICIO,
              FI.CODIGO_SEPS_T_56 CODIGOSERVICIO,
              FI.CODIGO_SEPS_T_53 TIPOCANAL, 
              COUNT(*)NUMEROTRANSACCIONES,
              SUM(TN.MOVI_TOTAL_TRANSA)INGRESOTOTAL,
              MAX(T56.DESCRIPCION)DESCRIPCION
        FROM CAPTA_TRANSACCIONES_TN TN, CONF_CODIGO_TRANSA_SERV_FINAN FI, SEPS_T_56_SER_FINAN T56
        where tn.codigo_producto  =FI.codigo_producto 
        and tn.codigo_transaccion =FI.codigo_transaccion
        and tn.codigo_concepto    = FI.CODIGO_CONCEPTO
        and T56.CODIGO=FI.CODIGO_SEPS_T_56
       -- AND 1=2
        --and codigo_movimiento not  in 10279562
       --- and tn.movi_observac not like 'GURI%'--AGREGO LILI PARA QUITAR LA CACIQUE
        and trunc(movi_fecha_transa)>= Pd_fechaInicial--TO_DATE('01/01/2017','dd/mm/yyyy')
        and trunc(movi_fecha_transa)<= Pd_fechaFinal
        and tn.codigo_movimiento not in
        (        
        SELECT  tn1.codigo_movimiento
        FROM CAPTA_TRANSACCIONES_TN TN1
        WHERE (TN1.CUEN_NUMERO_CUENTA, TN1.CODIGO_PRODUCTO, TN1.MOVI_NUMERO_COMPROB, TN1.MOVI_OBSERVAC, TRUNC(TN1.MOVI_FECHA_TRANSA)) 
        IN (select TN.CUEN_NUMERO_CUENTA, TN.CODIGO_PRODUCTO, TN.MOVI_NUMERO_COMPROB, TN.MOVI_OBSERVAC, TRUNC(TN.MOVI_FECHA_TRANSA)
         from SIFV_AUDI_TRANSA_WEB_APP WA,CAPTA_TRANSACCIONES_TRANSF D,CAPTA_TRANSACCIONES_TRANSFP P1,CAPTA_TRANSACCIONES_TN TN 
            where D.estado_valor='D'
            and d.codigo_movimiento   = p1.codigo_movimiento
            and p1.cuen_numero_cuenta = tn.cuen_numero_cuenta
            and p1.codigo_producto    = tn.codigo_producto
            and(P1.MOVI_OBSERVAC||'Sec.'||SECUENCIA||'Mov.'||p1.codigo_movimiento = tn.movi_observac
                  or 
                  ( P1.MOVI_OBSERVAC||'Sec.'||SECUENCIA = tn.movi_observac
                  or ( P1.MOVI_OBSERVAC =  tn.movi_observac 
                  or P1.MOVI_OBSERVAC||'Mov.'||p1.codigo_movimiento = tn.movi_observac
                  )
                  ) 
            )
            and d.codigo_movimiento = wa.codigo_referencia
            and P1.MOVI_NUMERO_COMPROB=tn.movi_numero_comprob
            and P1.MOVI_TOTAL_EFEC=tn.movi_total_transa
            and tn.cuen_numero_cuenta = cuenta_origen 
            and tn.codigo_producto = wa.producto_origen
            and WA.SERVICIO='TRANSF_SPI'
            and tn.movi_fecha_transa between Pd_fechaInicial and Pd_fechaFinal
            ) 
            AND TN1.CODIGO_TRANSACCION = 4
            AND TN1.CODIGO_CONCEPTO = 5
         )                                  
        AND TN.MOVI_OBSERVAC NOT LIKE '%Web-%'

        GROUP BY CODIGO_SEPS_T_52,CODIGO_SEPS_T_56,CODIGO_SEPS_T_53
      )   
      
      union all
      select 
      'SFB' AS TIPOSERVICIO,'SFB002' AS CODIGOSERVICIO,'OF' AS TIPOCANAL,
      0 VALORTARIFA, COUNT(*) AS NUMEROTRANSACCIONES,0 INGRESOTOTAL,'APERTURA AHORROS' as DESCRIPCION
      from capta_cuentas_socios cp, capta_saldos_diarios_cuentas sd
      where cp.codigo_socio=sd.codigo_socio
      and cp.cuen_numero_cuenta=sd.cuen_numero_cuenta
      and cp.codigo_producto=sd.codigo_producto
      and cp.codigo_act_financiera=sd.codigo_act_financiera
      and cp.codigo_empresa =sd.codigo_empresa
      and trunc(sd.fecha)=Pd_fechaFinal
      and sd.codigo_estado in (1,3)
      and cp.cuen_fecha_apertura between Pd_fechaInicial and Pd_fechaFinal
      and cp.codigo_producto=1
      union all
      select 'SFB' AS TIPOSERVICIO,'SFB004' AS CODIGOSERVICIO,'OF' AS TIPOCANAL,
             0 VALORTARIFA, COUNT(*) AS NUMEROTRANSACCIONES,0 INGRESOTOTAL,'APERTURA PLAZO FIJO' as DESCRIPCION
      from socios a, capta_certificados_deposito b
         where a.codigo_socio=b.codigo_socio
         and (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) >0
         and trunc(fecha_captacion)<=Pd_fechaFinal
         and estado not in('A','D')
         and trunc(b.fecha_captacion) between Pd_fechaInicial and Pd_fechaFinal
         and a.codigo_empresa=b.codigo_empresa
         union all
      SELECT TIPOSERVICIO,CODIGOSERVICIO,TIPOCANAL,
      ROUND(INGRESOTOTAL/NUMEROTRANSACCIONES,2)   AS VALORTARIFA,
          NUMEROTRANSACCIONES,
          INGRESOTOTAL,
          'SPI CELULAR ' AS DESCRIPCION
    FROM 
    (
     SELECT  'SFM' AS TIPOSERVICIO,'SFM019' AS CODIGOSERVICIO,'BC' AS TIPOCANAL,
                 COUNT(*)NUMEROTRANSACCIONES,
                 SUM(TN1.MOVI_TOTAL_TRANSA)INGRESOTOTAL
    FROM CAPTA_TRANSACCIONES_TN TN1
     WHERE (TN1.CUEN_NUMERO_CUENTA, TN1.CODIGO_PRODUCTO, TN1.MOVI_NUMERO_COMPROB, TN1.MOVI_OBSERVAC, TRUNC(TN1.MOVI_FECHA_TRANSA)) 
   IN (select TN.CUEN_NUMERO_CUENTA, TN.CODIGO_PRODUCTO, TN.MOVI_NUMERO_COMPROB, TN.MOVI_OBSERVAC, TRUNC(TN.MOVI_FECHA_TRANSA)
     from SIFV_AUDI_TRANSA_WEB_APP WA,CAPTA_TRANSACCIONES_TRANSF D,CAPTA_TRANSACCIONES_TRANSFP P1,CAPTA_TRANSACCIONES_TN TN 
        where D.estado_valor='D'
        and d.codigo_movimiento   = p1.codigo_movimiento
        and p1.cuen_numero_cuenta = tn.cuen_numero_cuenta
        and p1.codigo_producto    = tn.codigo_producto
        and(P1.MOVI_OBSERVAC||'Sec.'||SECUENCIA||'Mov.'||p1.codigo_movimiento = tn.movi_observac
              or 
              ( P1.MOVI_OBSERVAC||'Sec.'||SECUENCIA = tn.movi_observac
              or ( P1.MOVI_OBSERVAC =  tn.movi_observac 
              or P1.MOVI_OBSERVAC||'Mov.'||p1.codigo_movimiento = tn.movi_observac
              )
              ) 
         )
        and d.codigo_movimiento = wa.codigo_referencia
        and P1.MOVI_NUMERO_COMPROB=tn.movi_numero_comprob
        and P1.MOVI_TOTAL_EFEC=tn.movi_total_transa
        and tn.cuen_numero_cuenta = cuenta_origen 
        and tn.codigo_producto = wa.producto_origen
        and WA.SERVICIO='TRANSF_SPI'
        and tn.movi_fecha_transa between Pd_fechaInicial and Pd_fechaFinal
        and wa.plataforma NOT IN ('WEB')--CONSIDERAR APP
        ) 
        AND TN1.CODIGO_TRANSACCION = 4
        AND TN1.CODIGO_CONCEPTO = 5
 ) V
 UNION ALL 
     SELECT TIPOSERVICIO,CODIGOSERVICIO,TIPOCANAL,
    ROUND(SUM(INGRESOTOTAL)/SUM(NUMEROTRANSACCIONES),2)   AS VALORTARIFA,
        SUM(NUMEROTRANSACCIONES) NUMEROTRANSACCIONES,
        SUM(INGRESOTOTAL) INGRESOTOTAL,
        'SPI INTERNET ' AS DESCRIPCION
    FROM 
    (
      SELECT  'SFM' AS TIPOSERVICIO,'SFM019' AS CODIGOSERVICIO,'IT' AS TIPOCANAL,
                   COUNT(*)NUMEROTRANSACCIONES,
                   SUM(TN1.MOVI_TOTAL_TRANSA)INGRESOTOTAL
      FROM CAPTA_TRANSACCIONES_TN TN1
       WHERE (TN1.CUEN_NUMERO_CUENTA, TN1.CODIGO_PRODUCTO, TN1.MOVI_NUMERO_COMPROB, TN1.MOVI_OBSERVAC, TRUNC(TN1.MOVI_FECHA_TRANSA)) 
       IN (select TN.CUEN_NUMERO_CUENTA, TN.CODIGO_PRODUCTO, TN.MOVI_NUMERO_COMPROB, TN.MOVI_OBSERVAC, TRUNC(TN.MOVI_FECHA_TRANSA)
         from SIFV_AUDI_TRANSA_WEB_APP WA,CAPTA_TRANSACCIONES_TRANSF D,CAPTA_TRANSACCIONES_TRANSFP P1,CAPTA_TRANSACCIONES_TN TN 
            where D.estado_valor='D'
            and d.codigo_movimiento   = p1.codigo_movimiento
            and p1.cuen_numero_cuenta = tn.cuen_numero_cuenta
            and p1.codigo_producto    = tn.codigo_producto
            and(P1.MOVI_OBSERVAC||'Sec.'||SECUENCIA||'Mov.'||p1.codigo_movimiento = tn.movi_observac
              or 
              ( P1.MOVI_OBSERVAC||'Sec.'||SECUENCIA = tn.movi_observac
              or ( P1.MOVI_OBSERVAC =  tn.movi_observac 
              or P1.MOVI_OBSERVAC||'Mov.'||p1.codigo_movimiento = tn.movi_observac
              )
              ) 
            ) 
            and d.codigo_movimiento = wa.codigo_referencia
            and P1.MOVI_NUMERO_COMPROB=tn.movi_numero_comprob
            and P1.MOVI_TOTAL_EFEC=tn.movi_total_transa
            and tn.cuen_numero_cuenta = cuenta_origen 
            and tn.codigo_producto = wa.producto_origen
            and WA.SERVICIO='TRANSF_SPI'
            and tn.movi_fecha_transa between Pd_fechaInicial and Pd_fechaFinal
            and wa.plataforma  IN ('WEB')--CONSIDERAR APP
            ) 
            AND TN1.CODIGO_TRANSACCION = 4
            AND TN1.CODIGO_CONCEPTO = 5
            
            UNION ALL
            SELECT FI.CODIGO_SEPS_T_52 TIPOSERVICIO,
              FI.CODIGO_SEPS_T_56 CODIGOSERVICIO,
              'IT' TIPOCANAL, 
              COUNT(*)NUMEROTRANSACCIONES,
              SUM(TN.MOVI_TOTAL_TRANSA)INGRESOTOTAL
              FROM CAPTA_TRANSACCIONES_TN TN, CONF_CODIGO_TRANSA_SERV_FINAN FI, SEPS_T_56_SER_FINAN T56
              where tn.codigo_producto  =FI.codigo_producto 
              and tn.codigo_transaccion =FI.codigo_transaccion
              and tn.codigo_concepto    = FI.CODIGO_CONCEPTO
              and T56.CODIGO=FI.CODIGO_SEPS_T_56
              and codigo_movimiento not  in 10279562
              and tn.movi_observac not like 'GURI%'--AGREGO LILI PARA QUITAR LA CACIQUE
              and trunc(movi_fecha_transa)>= Pd_fechaInicial--TO_DATE('01/01/2017','dd/mm/yyyy')
              and trunc(movi_fecha_transa)<= Pd_fechaFinal
              and tn.codigo_movimiento not in(        
                    SELECT  tn1.codigo_movimiento
                    FROM CAPTA_TRANSACCIONES_TN TN1
                     WHERE (TN1.CUEN_NUMERO_CUENTA, TN1.CODIGO_PRODUCTO, TN1.MOVI_NUMERO_COMPROB, TN1.MOVI_OBSERVAC, TRUNC(TN1.MOVI_FECHA_TRANSA)) 
                     IN (select TN.CUEN_NUMERO_CUENTA, TN.CODIGO_PRODUCTO, TN.MOVI_NUMERO_COMPROB, TN.MOVI_OBSERVAC, TRUNC(TN.MOVI_FECHA_TRANSA)
                       from SIFV_AUDI_TRANSA_WEB_APP WA,CAPTA_TRANSACCIONES_TRANSF D,CAPTA_TRANSACCIONES_TRANSFP P1,CAPTA_TRANSACCIONES_TN TN 
                          where D.estado_valor='D'
                          and d.codigo_movimiento   = p1.codigo_movimiento
                          and p1.cuen_numero_cuenta = tn.cuen_numero_cuenta
                          and p1.codigo_producto    = tn.codigo_producto
                          and(P1.MOVI_OBSERVAC||'Sec.'||SECUENCIA||'Mov.'||p1.codigo_movimiento = tn.movi_observac
                          or 
                          ( P1.MOVI_OBSERVAC||'Sec.'||SECUENCIA = tn.movi_observac
                          or ( P1.MOVI_OBSERVAC =  tn.movi_observac 
                          or P1.MOVI_OBSERVAC||'Mov.'||p1.codigo_movimiento = tn.movi_observac
                          )
                          ) 
                          )
                          and d.codigo_movimiento = wa.codigo_referencia
                          and P1.MOVI_NUMERO_COMPROB=tn.movi_numero_comprob
                          and P1.MOVI_TOTAL_EFEC=tn.movi_total_transa
                          and tn.cuen_numero_cuenta = cuenta_origen 
                          and tn.codigo_producto = wa.producto_origen
                          and WA.SERVICIO='TRANSF_SPI'
                          and tn.movi_fecha_transa between Pd_fechaInicial and Pd_fechaFinal
                          ) 
                          AND TN1.CODIGO_TRANSACCION = 4
                          AND TN1.CODIGO_CONCEPTO = 5
                          )                                  
                          AND TN.MOVI_OBSERVAC LIKE '%Web-%'
                          AND T56.CODIGO='SFM019'
                          GROUP BY CODIGO_SEPS_T_52,CODIGO_SEPS_T_56,CODIGO_SEPS_T_53
     ) V
     GROUP  BY TIPOSERVICIO,CODIGOSERVICIO,TIPOCANAL
     union all
     select  'SFB' AS TIPOSERVICIO,'SFB092' AS CODIGOSERVICIO,'IT' AS TIPOCANAL,
      0 VALORTARIFA, count(ss.mcli_numero_id) AS NUMEROTRANSACCIONES,0 INGRESOTOTAL,'UUARIOS PLATAFORMA' as DESCRIPCION 
      from 
      (
      select min(fecha_crea_modifica) as fecha, mcli_numero_id
      from  coopcrea.historial_socios_claves_web
      group by mcli_numero_id
      ) v, coopcrea.socios ss, coopcrea.sifv_sucursales su
       where trunc(v.fecha)>=Pd_fechaInicial and trunc(v.fecha)<=Pd_fechaFinal
      and ss.codigo_sucursal=su.codigo_sucursal
      and ss.mcli_numero_id=v.mcli_numero_id
      UNION ALL
      
     /* select 'SFB' AS TIPOSERVICIO,'SFB091' AS CODIGOSERVICIO,'IT' AS TIPOCANAL,
            0 VALORTARIFA, count(V.mcli_numero_id) AS NUMEROTRANSACCIONES,0 INGRESOTOTAL,'CAMBIO CLAVES PLATAFORMA' as DESCRIPCION
      from (
      select max(fecha_crea_modifica) as fecha, mcli_numero_id
      from  coopcrea.historial_socios_claves_web
      group by mcli_numero_id
      )v
      where trunc(v.fecha)>=Pd_fechaInicial and trunc(v.fecha)<=Pd_fechaFinal*/
      --fc 07-04-2022
      select  'SFB' AS TIPOSERVICIO,'SFB091' AS CODIGOSERVICIO,'IT' AS TIPOCANAL,
            0 VALORTARIFA,
            count(NUMEROTRANSACCIONES),
            0 INGRESOTOTAL,'CAMBIO CLAVES PLATAFORMA' as DESCRIPCION             
      from (
     select count(mcli_numero_id) AS NUMEROTRANSACCIONES
      from  coopcrea.historial_socios_claves_web web
      where  trunc(web.fecha_crea_modifica ) between TO_DATE('01/03/2022','dd/mm/yyyy')   and TO_DATE('31/03/2022','dd/mm/yyyy')
      group by mcli_numero_id)v
      
      UNION ALL 
      select 'SFB' AS TIPOSERVICIO,'SFB022' AS CODIGOSERVICIO,'OF' AS TIPOCANAL,
      0 VALORTARIFA, count(*) AS NUMEROTRANSACCIONES,0 INGRESOTOTAL,'ACTIVACION CUENTAS' as DESCRIPCION
      from CAPTA_AUDI_ACTIVA_CUENTA mm
      where trunc(fecha_cambia) between Pd_fechaInicial and Pd_fechaFinal
      ;
  COMMIT;
 ------------------------------------------------------------------
 ------PROCEOSO OBTENER SERVICIOS RECUADACION EMPRESA ELECTRICA----
 /*INSERT INTO TEMP_F01 
  SELECT 'SFM' TIPOSERVICIO,'SFM130' CODIGOSERVICIO,'OF' TIPOCANAL, 
        (SELECT VALOR_RUBRO FROM CAPTA_SRP_CUENTAS CSRP
        where codigo_ip=1)VALORTARIFA,
          NUMEROTRANSACCIONES,
         (SELECT VALOR_RUBRO FROM CAPTA_SRP_CUENTAS CSRP
         where codigo_ip=1) * NUMEROTRANSACCIONES INGRESOTOTAL,
         (SELECT  MAX(T56.DESCRIPCION) FROM SEPS_T_56_SER_FINAN T56 WHERE T56.CODIGO='SFM0130')DESCRIPCION
  FROM ( SELECT  COUNT(*)NUMEROTRANSACCIONES--SUM(MOVI_TOTAL_TRANSA)INGRESOTOTAL
       FROM CAPTA_TRANSA_RECAUDA_PUB,CAPTA_TRANSACCIONES_OT
       WHERE CODIGO_TRANSACCION_IP=MOVI_NUMERO_COMPROB
       AND TIPO_PROCESO='R'
       AND ESTADO <> 'E'
       AND TRUNC(MOVI_FECHA_TRANSA)>=Pd_fechaInicial
       AND TRUNC(MOVI_FECHA_TRANSA)<= Pd_fechaFinal 
     );
 */
 
/* INSERT INTO TEMP_F01 
  SELECT 'SFM' TIPOSERVICIO,'SFM130' CODIGOSERVICIO,'OF' TIPOCANAL, 
        (SELECT VALOR_RUBRO FROM CAPTA_SRP_CUENTAS CSRP
        where codigo_ip=1)VALORTARIFA,
          NUMEROTRANSACCIONES,
         (SELECT VALOR_RUBRO FROM CAPTA_SRP_CUENTAS CSRP
         where codigo_ip=1) * NUMEROTRANSACCIONES INGRESOTOTAL,
         (SELECT  MAX(T56.DESCRIPCION) FROM SEPS_T_56_SER_FINAN T56 WHERE T56.CODIGO='SFM0130')DESCRIPCION
  FROM ( SELECT  COUNT(*)NUMEROTRANSACCIONES--SUM(MOVI_TOTAL_TRANSA)INGRESOTOTAL
       FROM CAPTA_TRANSA_RECAUDA_PUB,CAPTA_TRANSACCIONES_OT
       WHERE CODIGO_TRANSACCION_IP=MOVI_NUMERO_COMPROB
       AND TIPO_PROCESO='R'
       AND ESTADO <> 'E'
      );
     
*/   
/*LILIA URGILES: SE MODIFICA PARA QUE OBTENGA LA ESTRUCTURA CON LOS VALORES DE LA APP Y WEB */  
  /*
  INSERT INTO TEMP_F01 
  SELECT 'SFM' TIPOSERVICIO,'SFM130' CODIGOSERVICIO,'OF' TIPOCANAL, 
          ROUND(VALORTARIFA / NUMEROTRANSACCIONES,2) VALORTARIFA,
          NUMEROTRANSACCIONES,
          VALORTARIFA  INGRESOTOTAL,
         (SELECT  MAX(T56.DESCRIPCION) FROM SEPS_T_56_SER_FINAN T56 WHERE T56.CODIGO='SFM0130')DESCRIPCION
  FROM ( 
    select SUM(MOVI_TOTAL_TRANSA)  VALORTARIFA,
          COUNT(CODIGO_MOVIMIENTO_OT) NUMEROTRANSACCIONES 
     from capta_transacciones_ot
      where codigo_ot_transaccion in(2)
      and codigo_concepto_ot in (9,13)
      AND TRUNC(MOVI_FECHA_TRANSA)>=Pd_fechaInicial
      AND TRUNC(MOVI_FECHA_TRANSA)<= Pd_fechaFinal 
     );*/
     
    INSERT INTO TEMP_F01 
    SELECT 'SFM' TIPOSERVICIO,'SFM130' CODIGOSERVICIO,'OF' TIPOCANAL, 
          (ROUND(SUM(VALORTARIFA) / SUM(NUMEROTRANSACCIONES),2)) VALORTARIFA,
          SUM(NUMEROTRANSACCIONES),
          SUM(VALORTARIFA) INGRESOTOTAL,
          MAX((SELECT  MAX(T56.DESCRIPCION) FROM SEPS_T_56_SER_FINAN T56 WHERE T56.CODIGO='SFM0130'))DESCRIPCION
     FROM (
     
        select 
        sum(case when socio = 'N' then 
            p.valor_comision -(p.valor_comision - ROUND(p.valor_comision /(ROUND( 
            (SELECT valor FROM FACT_PARAM_GENERALES  WHERE valor_defecto=1  and codigo_parametro=1) /100,2)+1),2
            )
            )
        else p.valor_comision end) VALORTARIFA,
        count(*)NUMEROTRANSACCIONES
        from Capta_Transa_Recauda_Pub p
        where trunc(fecha)>= Pd_fechaInicial
        and trunc(fecha)<=  Pd_fechaFinal
        and trim(tipo_proceso)='R' 
        and p.cod_transa_ot_comision in
          (
            select ot.codigo_movimiento_ot from capta_transacciones_ot ot
            where codigo_ot_transaccion in(2)
            and codigo_concepto_ot in (9,13)
            and TRUNC(MOVI_FECHA_TRANSA)>=  Pd_fechaInicial
            and TRUNC(MOVI_FECHA_TRANSA)<=  Pd_fechaFinal
          )
      union all  
      ( 
        SELECT SUM(MOVI_TOTAL_TRANSA -(MOVI_TOTAL_TRANSA - ROUND(MOVI_TOTAL_TRANSA /(ROUND( 
            (SELECT valor FROM FACT_PARAM_GENERALES  WHERE valor_defecto=1  and codigo_parametro=1) /100,2)+1),2
            )
            ))VALORTARIFA,
              COUNT(*) NUMEROTRANSACCIONES
        FROM CAPTA_TRANSACCIONES_OT
        WHERE TRUNC(MOVI_FECHA_TRANSA)>= Pd_fechaInicial
        AND TRUNC(MOVI_FECHA_TRANSA)<=   Pd_fechaFinal
        AND CODIGO_OT_TRANSACCION=2 AND CODIGO_CONCEPTO_OT =24
      )
       union all  
      ( 
        SELECT SUM(MOVI_TOTAL_TRANSA),
              COUNT(*) NUMEROTRANSACCIONES
        FROM CAPTA_TRANSACCIONES_OT
        WHERE TRUNC(MOVI_FECHA_TRANSA)>= Pd_fechaInicial
        AND TRUNC(MOVI_FECHA_TRANSA)<=   Pd_fechaFinal
        AND CODIGO_OT_TRANSACCION=2 AND CODIGO_CONCEPTO_OT in(93,94,95,96,97,98)
      )
     );

      
     INSERT INTO TEMP_F01 
     SELECT 'SFM' TIPOSERVICIO,'SFM128' CODIGOSERVICIO,'BC' TIPOCANAL, 
          (ROUND(SUM(VALORTARIFA) / SUM(NUMEROTRANSACCIONES),2)) VALORTARIFA,
          SUM(NUMEROTRANSACCIONES),
          SUM(VALORTARIFA)  INGRESOTOTAL,
         MAX((SELECT  MAX(T56.DESCRIPCION) FROM SEPS_T_56_SER_FINAN T56 WHERE T56.CODIGO='SFM0130'))DESCRIPCION
     FROM ( 
      select sum(tn.movi_total_transa) as VALORTARIFA, 
      count(*) NUMEROTRANSACCIONES
      from capta_transacciones_tn tn
      where trunc(tn.movi_fecha_transa) >=Pd_fechaInicial
      and trunc(tn.movi_fecha_transa) <= Pd_fechaFinal
      and codigo_producto=1
      and codigo_transaccion=4
      and codigo_concepto=100
      and tn.deb_cre='D'
      );
 
    INSERT INTO  TEMP_F01   ------AGREGA EDGAR MOSQUERA 01/02/2021
    SELECT 'SFM' AS TIPOSERVICIO,'SFM130' AS CODIGOSERVICIO, 'OF' AS TIPOCANAL,0.50 AS VALORTARIFA,
    COUNT(CEC.NUMERO_AUTORIZACION) AS NUMEROTRANSACCIONES,SUM(cec.totalsinimpuestos) AS INGRESOTOTAL,'COM. EMOV-MUNICIPIO' DESCRIPCION
    FROM cc_elec_cabeceran CEC, coopcrea.cc_elec_detalle dd
    WHERE TRUNC(cec.fechaemision) >= Pd_fechaInicial
    and TRUNC(cec.fechaemision) <= Pd_fechaFinal
    and cec.secuencial=dd.secuencial
    and cec.ruc_empresa=dd.ruc_empresa
    and cec.establecimiento=dd.establecimiento
    and cec.puntoemision=dd.puntoemision
    and cec.documento=dd.documento
    AND DD.codigoprincipal IN ('C13','C14');
/* INSERT INTO TEMP_F01 
  SELECT 'SFM' TIPOSERVICIO,'SFM130' CODIGOSERVICIO,'OF' TIPOCANAL, 
          ROUND(VALORTARIFA / NUMEROTRANSACCIONES,2) VALORTARIFA,
          NUMEROTRANSACCIONES,
          VALORTARIFA  INGRESOTOTAL,
         (SELECT  MAX(T56.DESCRIPCION) FROM SEPS_T_56_SER_FINAN T56 WHERE T56.CODIGO='SFM0130')DESCRIPCION
  FROM ( 
    select SUM(RP.VALOR_COMISION)  VALORTARIFA,
          COUNT(RP.CODIGO_MOVIMIENTO) NUMEROTRANSACCIONES 
    from capta_transa_recauda_pub rp, capta_srp_transacciones st
    where  rp.codigo_movimiento=st.codigo_movimiento
    AND RP.TIPO_PROCESO = 'R'
    AND ESTADO <> 'E'
    AND RP.CODIGO_IP    =  1
    AND TRUNC(ST.FECHA)>= Pd_fechaInicial
    AND TRUNC(ST.FECHA)<= Pd_fechaFinal
     );*/
     
       
  /*INSERT INTO TEMP_F01 
  SELECT 'SFD' TIPOSERVICIO,'SFD015' CODIGOSERVICIO,'OF' TIPOCANAL, 
        (SELECT VALOR_RUBRO -0.01
         FROM CAPTA_SRP_CUENTAS CSRP
        where codigo_ip=2) VALORTARIFA,
          NUMEROTRANSACCIONES,
         (SELECT VALOR_RUBRO -0.01 FROM CAPTA_SRP_CUENTAS CSRP
         where codigo_ip=2)  * NUMEROTRANSACCIONES INGRESOTOTAL,
         (SELECT  MAX(T56.DESCRIPCION) FROM SEPS_T_56_SER_FINAN T56 WHERE T56.CODIGO='SFD015')DESCRIPCION
  FROM ( SELECT  COUNT(*)NUMEROTRANSACCIONES--SUM(MOVI_TOTAL_TRANSA)INGRESOTOTAL
       FROM CAPTA_TRANSACCIONES_OT
       WHERE TRUNC(MOVI_FECHA_TRANSA)>=Pd_fechaInicial
       AND TRUNC(MOVI_FECHA_TRANSA)<= Pd_fechaFinal 
       AND CODIGO_OT_TRANSACCION=2 AND CODIGO_CONCEPTO_OT =24
       );*/
--------------------------------------------------------
--------------------------------------------------------      
--------------PROCESO PARA OBTENER  GESTION EXTRAJUDICIAL
  DELETE FROM CRED_GESTION_COBRO_PAGOS;
  COMMIT;
  
  INSERT INTO CRED_GESTION_COBRO_PAGOS
  SELECT O.NUMERO_CREDITO, O.CODIGO_GESTION, O.ORDENCAL,O.FECFINCAL, O.FECHA_GESTION_COBRO, O.VALOR_GESTION_SIN_IVA, O.VALOR_IVA, 'P', NULL
  FROM CRED_TABLA_AMOR_GEST_COBRO O;
  
   P_REVISA_GESTION_COBRANZA (Pd_fechaInicial ,Pd_fechaFinal);
   p_actualiza_fechas_cobro (Pd_fechaFinal);


 INSERT INTO TEMP_F01  
  SELECT 'SFM' TIPO_SERVICIO, 
    G.CODIGO_SEPS_T56, 'OF' CANAL,
    ROUND(AVG(A.VALOR_GESTION_SIN_IVA ),2) TARIFA,
    COUNT (A.CODIGO_GESTION)NUM_TRA,
    SUM(A.VALOR_GESTION_SIN_IVA)ING_TOTAL,
    (select APLICA from SEPS_T_56_SER_FINAN SF where SF.CODIGO = G.CODIGO_SEPS_T56)DESCRIPCION
    FROM  CRED_GESTION_COBRO_PAGOS a,  CRED_VALORES_GESTION_COBRANZA G
    where  a.estadocal <>'P'
    AND TRUNC( A.FECHA_PAGO) BETWEEN  Pd_fechaInicial  AND Pd_fechaFinal
    AND A.CODIGO_GESTION = G.CODIGO_GESTION
    GROUP BY  G.CODIGO_SEPS_T56;
  -------------------------------------------
  ----------PROCESO CUADRE CON LOS VALORES DE PAGOS DE CREIDTO
  -------------------------------------------
  ----------PROCESO CUADRE CON LOS VALORES DE PAGOS DE CREIDTO
  
   if Pd_fechaFinal =  to_date('28/02/2021','dd/mm/yyyy')  then
       SELECT  sum(PAG.gestion_cobro)
        into ln_gestionCobro --- gestion cobro san sebastian
        FROM CRED_CABECERA_PAGOS_CREDITO pag ,cred_Creditos c1
        WHERE pag.numero_credito = c1.numero_Credito
        and c1.codigo_sucursal = 14
       and pag.gestion_cobro > 0
       and TRUNC(pag.FECHA)>=to_date('01/02/2021','dd/mm/yyyy')
       AND TRUNC(pag.FECHA)<=to_date('28/02/2021','dd/mm/yyyy')
       and pago_numero < 1416589;
     end if;   
     
  
      SELECT SUM(GESTION_COBRO) into  Ln_valor_cob_gest
      FROM CRED_CABECERA_PAGOS_CREDITO
      WHERE TRUNC(FECHA)>=Pd_fechaInicial
      AND TRUNC(FECHA)<=Pd_fechaFinal;
      
      Ln_valor_cob_gest :=Ln_valor_cob_gest - ln_gestionCobro;
     
      -------------------------------------------
  ----------PROCESO CUADRE CON LOS VALORES DE PAGOS DE CREIDTO

    SELECT SUM(INGRESOTOTAL) into Ln_valor_gest
      FROM TEMP_F01
      WHERE UPPER(DESCRIPCION)  LIKE'%COBRANZA EXTRAJUDICIAL%';
      
      if Ln_valor_cob_gest > Ln_valor_gest then
      
         Ln_dif_cob_gest := Ln_valor_cob_gest-Ln_valor_gest;
      
        SELECT MIN(VALORTARIFA) into Ln_valor_tarifa
        FROM TEMP_F01
        WHERE UPPER(DESCRIPCION)  LIKE'%COBRANZA EXTRAJUDICIAL%'
        AND VALORTARIFA>0;
        
        if (Ln_dif_cob_gest > (Ln_valor_tarifa)*2) then
           ln_nro_trasa := round(Ln_dif_cob_gest/Ln_valor_tarifa);
          UPDATE TEMP_F01 SET NUMEROTRANSACCIONES = NUMEROTRANSACCIONES + ln_nro_trasa,
                              INGRESOTOTAL = VALORTARIFA*(NUMEROTRANSACCIONES + ln_nro_trasa)
           WHERE VALORTARIFA =Ln_valor_tarifa;
        end if;
      end if;
     commit;
      

--------------------------------------------------------------
------------MODIFICACION DE LA F01 ENERO 2020--------------------------------------------------
  /* UPDATE  TEMP_F01 F01 SET F01.NUMEROTRANSACCIONES=83, F01.INGRESOTOTAL=F01.INGRESOTOTAL-1242, F01.VALORTARIFA=0.27
   WHERE F01.TIPOSERVICIO='SFM'
   AND F01.CODIGOSERVICIO='SFM128'
   AND F01.TIPOCANAL='OF';
   
   UPDATE  TEMP_F01 F01 SET F01.INGRESOTOTAL=F01.INGRESOTOTAL-454.41, F01.VALORTARIFA=4.59
   WHERE F01.TIPOSERVICIO='SFM'
   AND F01.CODIGOSERVICIO='SFM032';
   
   UPDATE  TEMP_F01 F01 SET F01.NUMEROTRANSACCIONES=623, F01.INGRESOTOTAL=F01.INGRESOTOTAL-37.65, F01.VALORTARIFA=0.33
   WHERE F01.TIPOSERVICIO='SFM'
   AND F01.CODIGOSERVICIO='SFM004';
   
    
   UPDATE  TEMP_F01 F01 SET F01.NUMEROTRANSACCIONES=1376, F01.INGRESOTOTAL=F01.INGRESOTOTAL-0.36
   WHERE F01.TIPOSERVICIO='SFM'
   AND F01.CODIGOSERVICIO='SFM019'
   AND F01.TIPOCANAL='BC';

*/

--------------------------------------------------------------
------------MODIFICACION DE LA F01 FEBRERO 2020--------------------------------------------------
    /*UPDATE  TEMP_F01 F01 SET F01.NUMEROTRANSACCIONES=776, F01.INGRESOTOTAL=F01.INGRESOTOTAL-0.95
       WHERE F01.TIPOSERVICIO='SFM'
       AND F01.CODIGOSERVICIO='SFM004';*/ ---se quita para reportar Mayo en Junio
    
------------MODIFICACION DE LA F01 MAYO 2020 SOLICITA D. DURAN Y OPERACIONES-------------------------------------------------- 
--SE QUITA PARA ENVIAR LAS ESTRUCTURAS DE JUNIO
   /* UPDATE  TEMP_F01 F01 SET F01.NUMEROTRANSACCIONES=326, F01.INGRESOTOTAL=F01.INGRESOTOTAL-1.92
       WHERE F01.TIPOSERVICIO='SFM'
       AND F01.CODIGOSERVICIO='SFM019';*/
       
       /*UPDATE  TEMP_F01 F01 SET F01.INGRESOTOTAL=F01.INGRESOTOTAL+1.50
       WHERE F01.TIPOSERVICIO='SFM'
       AND F01.CODIGOSERVICIO='SFM130';*/
------------FIN MODIFICACION DE LA F01 MAYO 2020 SOLICITA D. DURAN Y OPERACIONES-------------------------------------------------- 

------------MODIFICACION DE LA F01 07 Julio 2020 SOLICITA D. DURAN-------------------------------------------------- 
/*UPDATE TEMP_F01 F01 
   --SET F01.NUMEROTRANSACCIONES=367, F01.INGRESOTOTAL=F01.INGRESOTOTAL-1.08
   SET F01.NUMEROTRANSACCIONES=367, F01.INGRESOTOTAL=F01.INGRESOTOTAL --SE QUITA POR PETICION DE D. DURAN EN TEAMS 04082020
   WHERE F01.TIPOSERVICIO='SFM'
   AND F01.CODIGOSERVICIO='SFM019'
   AND F01.TIPOCANAL='IT';*/ -- SE QUITA POR PETICION DE D. DURAN EN TEAMS 09/09/2020
------------ FIN MODIFICACION DE LA F01 07 Julio 2020 SOLICITA D. DURAN-------------------------------------------------- 


------------MODIFICACION DE LA F01 09 Septiembre 2020 SOLICITA D. DURAN-------------------------------------------------- 
/*UPDATE TEMP_F01 F01 
   --SET F01.NUMEROTRANSACCIONES=367, F01.INGRESOTOTAL=F01.INGRESOTOTAL-1.08
   SET F01.NUMEROTRANSACCIONES=7, F01.INGRESOTOTAL=17.43 --SE QUITA POR PETICION DE D. DURAN EN TEAMS 04082020
   WHERE F01.TIPOSERVICIO='SFM'
   AND F01.CODIGOSERVICIO='SFM003'
   AND F01.TIPOCANAL='OF'; -- SE QUITA POR PETICION DE D. DURAN EN TEAMS 09/09/2020
*/------------ FIN MODIFICACION DE LA F01 07 Julio 2020 SOLICITA D. DURAN-------------------------------------------------- 

------------MODIFICACION DE LA F01 07 Julio 2020 SOLICITA D. DURAN-------------------------------------------------- 
UPDATE TEMP_F01 F01 
   --SET F01.NUMEROTRANSACCIONES=367, F01.INGRESOTOTAL=F01.INGRESOTOTAL-1.08
   --SET F01.NUMEROTRANSACCIONES=367, F01.INGRESOTOTAL=F01.INGRESOTOTAL --SE QUITA POR PETICION DE D. DURAN EN TEAMS 04082020
   SET F01.CODIGOSERVICIO='SFM020'
   WHERE F01.TIPOSERVICIO='SFM'
   AND F01.CODIGOSERVICIO='SFM019'
   AND F01.TIPOCANAL='OF'; -- SE QUITA POR PETICION DE D. DURAN EN TEAMS 09/09/2020
------------ FIN MODIFICACION DE LA F01 07 Julio 2020 SOLICITA D. DURAN-------------------------------------------------- 

/*UPDATE  TEMP_F01 F01 SET F01.VALORTARIFA=8
   WHERE F01.TIPOSERVICIO='SFM'
   AND F01.CODIGOSERVICIO='SFM032';*/
 ----
 
    DELETE FROM TEMP_F01_AUX;
    INSERT INTO TEMP_F01_AUX
    SELECT TIPOSERVICIO,CODIGOSERVICIO, TIPOCANAL,MAX(VALORTARIFA), SUM(NUMEROTRANSACCIONES), SUM(INGRESOTOTAL),MAX(DESCRIPCION) 
    FROM TEMP_F01
    WHERE (TIPOSERVICIO,CODIGOSERVICIO, TIPOCANAL)
     IN(
    SELECT TIPOSERVICIO,CODIGOSERVICIO, TIPOCANAL 
    FROM TEMP_F01
    GROUP BY TIPOSERVICIO,CODIGOSERVICIO, TIPOCANAL
    HAVING COUNT(*)>1)
    GROUP BY TIPOSERVICIO,CODIGOSERVICIO,TIPOCANAL;


    DELETE FROM TEMP_F01
    WHERE (TIPOSERVICIO,CODIGOSERVICIO, TIPOCANAL)
     IN(
    SELECT TIPOSERVICIO,CODIGOSERVICIO, TIPOCANAL 
    FROM TEMP_F01
    GROUP BY TIPOSERVICIO,CODIGOSERVICIO, TIPOCANAL
    HAVING COUNT(*)>1);

    INSERT INTO TEMP_F01
    SELECT * FROM TEMP_F01_AUX;

    INSERT INTO TEMP_F01 
    SELECT tiposervicio, codigoservicio, tipocanal, valortarifa, numerotransacciones, ingresototal, descripcion
    FROM TEMP_F01_TARJETAS_CREDITO 
    WHERE FECHA_CARGA =Pd_fechaFinal;
    
 -----
    commit;

-----------------------------------------------------------------------------------------------
 --ejecuta actualizaciones especiales
    for i in (
        select * 
        from SEPS_CAMBIOS_ESPECIALES 
        where fecha_corte=Pd_fechaFinal
        and estructura='F01'
        order by orden
        )
    loop
        lv_orden := i.instruccion;
        BEGIN
          c_sqlstm := dbms_sql.open_cursor;
          dbms_sql.parse ( c_sqlstm, lv_ORDEN, 1 );
          Ok := dbms_sql.execute ( c_sqlstm );
          commit;
        exception when others then
          Ok:=0;
        END;
    end loop; 
    
    DELETE FROM SEPS_HISTORICO_F01
    WHERE TRUNC(FECHA_CORTE_REPORTE)=Pd_fechaFinal
    AND ENVIADO_SEPS='N';

    INSERT INTO SEPS_HISTORICO_F01
    SELECT F01.* ,Pd_fechainicial,Pd_fechaFinal, 'N',SYSDATE
    FROM TEMP_F01 F01 ;
    COMMIT;

 
END;        

PROCEDURE P_CARGAR_PROVISION_CONSTITUIDA (Pn_numero_credito        in number,
                                          Pn_provision_constituida in number,
                                          Pn_provision_especifica  in number,
                                          Pn_provision_requerida   in number,
                                          Pd_fecha_corte           in  date,
                                          pv_error                 out varchar2)
IS
BEGIN

  delete cred_C02_prov_const where numero_credito = Pn_numero_credito and fecha_corte =Pd_fecha_corte;

  begin
    insert into cred_C02_prov_const(numero_credito,provision_especifica,provision_constituida,fecha_corte,provision_requerida)
    values(Pn_numero_credito,Pn_provision_especifica ,Pn_provision_constituida,Pd_fecha_corte,Pn_provision_requerida);
  exception when others then

    pv_error:='Error al insertar: valores Provision:' || sqlerrm;
    rollback;
  end;

END;

PROCEDURE P_PRIMERA_FASE_DIFERIMIENTO (Pd_fechaFinal date , 
                                       pv_error out varchar2)
IS
---
BEGIN
RETURN;
   -- MODF 01/09/2020 J.A 
    IF Pd_fechaFinal >= to_date('31/08/2020','dd/mm/yyyy') THEN
          
         ---MANTEGA LA CALIFICACION Y DIAS MOROCIDAD DEL CORTE 22 DE MARZO
         --- SOLO DE LOS CREDITOS QUE AUN MANTIENEN LA MISMA CUOTA PENDIENTE
         --- Y SIN DIAS DE MOROCIDAD----------------------------------------
         UPDATE TEMP_C02  C2
            SET C2.CALIFICACION_PROPIA  =  
                 nvl((SELECT M.CALIFICACION_PROPIA FROM SEPS_HISTO_C02_22_MARZO M
                  WHERE M.NUMERO_OPERACION = C2.NUMERO_OPERACION
                 ),C2.CALIFICACION_PROPIA
                 ),
               C2.DIAS_MOROCIDAD =
               nvl((SELECT M.DIAS_MOROCIDAD
                    FROM SEPS_HISTO_C02_22_MARZO M
                    WHERE M.NUMERO_OPERACION = C2.NUMERO_OPERACION
                   ),C2.DIAS_MOROCIDAD
                   )    
              WHERE C2.NUMERO_OPERACION IN
             ( SELECT TAB.NUMERO_CREDITO 
               FROM 
                ( SELECT REP.NUMERO_CREDITO,MIN (ORDENCAL)ORDENCAL 
                  FROM CRED_TABLA_REPROGRAMA REP 
                  GROUP BY REP.NUMERO_CREDITO 
                )TAB,
                ( SELECT H.NUMERO_CREDITO , MIN(H.ORDEN)ORDENCAL FROM CRED_HISTORIAL_REC_CARTERA H
                  WHERE TRUNC(H.FGENERA) = Pd_fechaFinal
                  AND H.DIAMORACT = 0
                  GROUP  BY H.NUMERO_CREDITO
                )TAB1
               WHERE TAB.NUMERO_CREDITO = TAB1.NUMERO_CREDITO
               AND TAB.ORDENCAL  = TAB1.ORDENCAL
             ) ;             
          ---SUMAR LOS DIAS DE MORA( 22 DE MARZO) MAS A LO QUE YA TIENE ACTUALES DE LA FECHA DE CORTE INGRESADA
       
          UPDATE TEMP_C02  C2
            SET  C2.DIAS_MOROCIDAD  = C2.DIAS_MOROCIDAD +  
                 NVL((SELECT M.DIAS_MOROCIDAD
                   FROM SEPS_HISTO_C02_22_MARZO M
                  WHERE M.NUMERO_OPERACION = C2.NUMERO_OPERACION
                 ),C2.DIAS_MOROCIDAD),
                C2.CALIFICACION_PROPIA =--- CA.CALIFICACION
                NVL((SELECT CALIFICACION from CRED_CALIFICACION_CARTERA  ca
                 WHERE ca.CODIGO_GRUPO = C2.codigo_grupo 
                 AND (C2.DIAS_MOROCIDAD
                       + 
                       (SELECT M.DIAS_MOROCIDAD
                        FROM SEPS_HISTO_C02_22_MARZO M
                        WHERE M.NUMERO_OPERACION = C2.NUMERO_OPERACION
                       )
                     )BETWEEN CA.DIAS_MIN AND CA.DIAS_MAX
                  ),C2.CALIFICACION_PROPIA)
              WHERE C2.NUMERO_OPERACION IN
             ( SELECT TAB.NUMERO_CREDITO 
               FROM 
                ( SELECT REP.NUMERO_CREDITO,MIN (ORDENCAL)ORDENCAL 
                  FROM CRED_TABLA_REPROGRAMA REP 
                  GROUP BY REP.NUMERO_CREDITO 
                )TAB,
                                                   
                ( SELECT H.NUMERO_CREDITO , MIN(H.ORDEN)ORDENCAL FROM CRED_HISTORIAL_REC_CARTERA H
                  WHERE TRUNC(H.FGENERA) = Pd_fechaFinal
                  AND H.DIAMORACT > 0
                  GROUP  BY H.NUMERO_CREDITO
                )TAB1
               WHERE TAB.NUMERO_CREDITO = TAB1.NUMERO_CREDITO
               AND TAB.ORDENCAL  <> TAB1.ORDENCAL
             );
            --------------------------
             UPDATE TEMP_C02  C2
            SET  C2.DIAS_MOROCIDAD  = C2.DIAS_MOROCIDAD +  
                 NVL((SELECT M.DIAS_MOROCIDAD
                   FROM SEPS_HISTO_C02_22_MARZO M
                  WHERE M.NUMERO_OPERACION = C2.NUMERO_OPERACION
                 ),C2.DIAS_MOROCIDAD),
                C2.CALIFICACION_PROPIA =--- CA.CALIFICACION
                NVL((SELECT CALIFICACION from CRED_CALIFICACION_CARTERA  ca
                 WHERE ca.CODIGO_GRUPO = C2.codigo_grupo 
                 AND (C2.DIAS_MOROCIDAD
                       + 
                       (SELECT M.DIAS_MOROCIDAD
                        FROM SEPS_HISTO_C02_22_MARZO M
                        WHERE M.NUMERO_OPERACION = C2.NUMERO_OPERACION
                       )
                     )BETWEEN CA.DIAS_MIN AND CA.DIAS_MAX
                  ),C2.CALIFICACION_PROPIA)
              WHERE C2.NUMERO_OPERACION IN
             ( SELECT TAB.NUMERO_CREDITO 
               FROM 
                ( SELECT REP.NUMERO_CREDITO,MIN (ORDENCAL)ORDENCAL 
                  FROM CRED_TABLA_REPROGRAMA REP 
                  GROUP BY REP.NUMERO_CREDITO 
                )TAB,
                                                   
                ( SELECT H.NUMERO_CREDITO , MIN(H.ORDEN)ORDENCAL FROM CRED_HISTORIAL_REC_CARTERA H
                  WHERE TRUNC(H.FGENERA) = Pd_fechaFinal
                  AND H.DIAMORACT > 0
                  GROUP  BY H.NUMERO_CREDITO
                )TAB1
               WHERE TAB.NUMERO_CREDITO = TAB1.NUMERO_CREDITO
               AND TAB.ORDENCAL  = TAB1.ORDENCAL
             );
             
    UPDATE TEMP_C02 C02
    SET C02.PROVISION_ESPECIFICA = 
     ( select
             CASE WHEN (SELECT COUNT(*) FROM CRED_CREDITOS C
               WHERE C.NUMERO_CREDITO = C02.NUMERO_OPERACION 
               AND CREDITO_REESTRUCTURADO in('E') 
               AND DOCUMENTO_ANTERIOR_CREDITO IS NOT NULL
              )>0 THEN
                 round((C02.SALDO_TOTAL * (select ca.porcentaje_coop from CRED_CALIFICACION_CARTERA  ca where ca.codigo_grupo= C02.codigo_grupo
                   and  COOPCREA.F_CALIFICA_REESTRUCTURADA(Pd_fechaFinal ,C02.NUMERO_OPERACION) BETWEEN dias_min AND dias_max)/100),2)
                else
               round((C02.SALDO_TOTAL * PORCENTAJE_COOP/100),2) 
               end 
          from cred_calificacion_cartera  ca
          
          where ca.codigo_grupo = C02.codigo_grupo
          and dias_morocidad BETWEEN dias_min AND dias_max
    )
    WHERE C02.FORMA_CANCELACION IS NULL;

  END IF;          

  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:= sqlerrm;
    
END;      

PROCEDURE P_RIESGO_LIQUIDEZ ( Pd_fechaInicial in  date,
                              Pd_fechaFinal  in  date--,
                            )
IS
 LN_M NUMBER:= 0;
 ln_dia_semana NUMBER;
 Lv_fechaInicial date; 
 Pv_error varchar2(250);
BEGIN

    update TEMP_SEPS_RIESGO_LIQUIDEZ 
    SET LUNES = NULL,
        MARTES = NULL,
        MIERCOLES = NULL,
        JUEVES = NULL,
        VIERNES = NULL,
        PROMEDIO = NULL;
        
  LN_M := abs(Pd_fechaInicial - Pd_fechaFinal);
   FOR  C IN 0..LN_M  LOOP
     
     Lv_fechaInicial:= Pd_fechaInicial + C;
    
     PK_REPORTES_SEPS.P_BALANCE_COMPROB ('1',--Pv_Cuenta_Inicial-- IN VARCHAR2,
                                        '9999999',--Pv_Cuenta_Final IN VARCHAR2,
                                        to_char(Lv_fechaInicial,'dd/mm/yyyy'),
                                        to_char(Lv_fechaInicial,'dd/mm/yyyy'),
                                        6,-- Pn_Nivel-- 
                                        to_char(Lv_fechaInicial,'yyyy'), --periodo,
                                        1 ,
                                        NULL , --codigo sucursal mandar null si es consolidado
                                        3,--Pn_Usuario
                                        'REPORTES',--Pv_maquina
                                        PV_ERROR  
                                      );
                                  
    if PV_ERROR is not null then
     return;
    end if;
     
      select  DECODE(RTRIM(LTRIM(to_char(Lv_fechaInicial,'DAY', 'NLS_DATE_LANGUAGE=AMERICAN'))),
      'MONDAY', 0, 'TUESDAY', 1, 'WEDNESDAY', 2, 'THURSDAY', 3,
      'FRIDAY', 4, 'SATURDAY', 5, 6) Into ln_dia_semana
      from dual;
      
      /*---------------------------------------*/
       ---- Activos liquidos de primera linea----
      /*----------------------------------------*/
     IF ln_dia_semana = 0 then---lunes
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET LUNES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES = ( select trim(to_char(sum(case when codigom in ('11') then  b.saldo end) - 
                              sum(case when codigom in ('1105') then b.saldo end),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('11','1105')
                     )
        WHERE CODIGO = 'NPL01';
     
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES =    
              (select trim(to_char(
                          sum(case when codigom in ('1201','1202') then  b.saldo end)
                       - 
                      sum(case when codigom in ('2201','2102','2202') then b.saldo end)
                       ,'999999999990.00'))
              from temp_b11 b
              where codigom in ('1201','2201','1202','2102','2202')
              )
             
        WHERE CODIGO = 'NPL02';
      
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES = (select trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('130105','130110','130150','130155','130205','130210')
                      )
        WHERE CODIGO = 'NPL03';
     
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                        from temp_b11 b
                       where codigom in ('130305','130310','130350','130355','130405','130410')
                      )
        WHERE CODIGO = 'NPL04';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES =(select  trim(to_char(sum(b.saldo),'999999999990.00'))
                from temp_b11 b
                where codigom in ('190286')
               )
        WHERE CODIGO = 'NPL05';
            
       update TEMP_SEPS_RIESGO_LIQUIDEZ SET LUNES =(
        select  trim(to_char(round(sum(saldo)/2,2),'999999999990.00'))
        from (
          select codigo_socio,sum( saldo)SALDO,row_number() over (order by sum(saldo) desc) orden
          from (
            select c.codigo_socio, sum(c.saldo_total) +
                  nvl((select sum(d.capital) from capta_certificados_deposito d
                  where d.codigo_socio=c.codigo_socio
                  and (TRUNC(FECHA_VENCIMIENTO)- Lv_fechaInicial ) >0
                  and trunc(fecha_captacion)<=Lv_fechaInicial
                  and d.diasplazo <=90
                  ),0) saldo
            from capta_saldos_diarios_cuentas c 
            where  c.codigo_producto  not in(2)--in(1,4,5,6)
            and TRUNC(c.fecha)= Lv_fechaInicial
            group by c.codigo_socio
            ) group by codigo_socio
        ) 
        where orden  <=100
        )
        WHERE CODIGO = 'CONC';
  
    end if; 
    -----------FIN NPL DE LUNES-------------
    ----------------------------------------
    
     IF ln_dia_semana = 1 then---MARTES
       
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET MARTES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES = ( select trim(to_char(sum(case when codigom in ('11') then  b.saldo end) - 
                              sum(case when codigom in ('1105') then b.saldo end),'999999999990.00'))
                from temp_b11 b--    as NPL01
                where codigom in ('11','1105')
                )
        WHERE CODIGO = 'NPL01';
       -- AND to_date(MARTES,'dd/mm/yyyy') = Lv_fechaInicial ;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES =    
              (select trim(to_char(sum(case when codigom in ('1201','1202') then  b.saldo end)
                       - 
                       sum(case when codigom in ('2201','2102','2202') then b.saldo end),'999999999990.00'))
              from temp_b11 b
              where codigom in ('1201','2201','1202','2102','2202')
              )
              WHERE CODIGO = 'NPL02';
  
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES = (select trim(to_char(sum(b.saldo),'999999999990.00'))
                         from temp_b11 b
                         where codigom in ('130105','130110','130150','130155','130205','130210')
                       )
        WHERE CODIGO = 'NPL03';
     
       UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                         from temp_b11 b
                         where codigom in ('130305','130310','130350','130355','130405','130410')
                       )
        WHERE CODIGO = 'NPL04';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES =(select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('190286')
                      )
        WHERE CODIGO = 'NPL05';
     
        update TEMP_SEPS_RIESGO_LIQUIDEZ SET MARTES =(
        select  trim(to_char(round(sum(saldo/2),2),'999999999990.00'))
        from (
          select codigo_socio,sum( saldo)SALDO,row_number() over  (order by sum(saldo) desc) orden
          from (
            select c.codigo_socio, sum(c.saldo_total) +
                  nvl((select sum(d.capital) from capta_certificados_deposito d
                  where d.codigo_socio=c.codigo_socio
                  and (TRUNC(FECHA_VENCIMIENTO)- Lv_fechaInicial ) >0
                  and trunc(fecha_captacion)<=Lv_fechaInicial
                  and d.diasplazo <=90
                  ),0) saldo
            from capta_saldos_diarios_cuentas c 
            where  c.codigo_producto  not in(2)--in(1,4,5,6)
            and TRUNC(c.fecha)= Lv_fechaInicial
            group by c.codigo_socio
            ) group by codigo_socio
        ) 
        where orden  <=100
        )
        WHERE CODIGO = 'CONC';
        
     end if; 
     
      IF ln_dia_semana = 2 then---MIERCOLES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET MIERCOLES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES = ( select trim(to_char(sum(case when codigom in ('11') then  b.saldo end) 
                                   - 
                                 sum(case when codigom in ('1105') then b.saldo end),'999999999990.00'))
                from temp_b11 b
                where codigom in ('11','1105')
                )
        WHERE CODIGO = 'NPL01';
    
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES =    
              (select trim(to_char(
                         sum(case when codigom in ('1201','1202') then  b.saldo end)
                         - 
                        sum(case when codigom in ('2201','2102','2202') then b.saldo end
                        ),'999999999990.00'))
              from temp_b11 b
              where codigom in ('1201','2201','1202','2102','2202')
              )
        WHERE CODIGO = 'NPL02';
      --  AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial ;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES = (select trim(to_char(sum(b.saldo),'999999999990.00'))         
                          from temp_b11 b
                         where codigom in ('130105','130110','130150','130155','130205','130210')
                )-- as NPL03

        WHERE CODIGO = 'NPL03';
     --   AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                  from temp_b11 b
                  where codigom in ('130305','130310','130350','130355','130405','130410')
                 )
        WHERE CODIGO = 'NPL04';
     --   AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial;
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES =(select   trim(to_char(sum(b.saldo),'999999999990.00'))
                from temp_b11 b
                where codigom in ('190286')
               )
        WHERE CODIGO = 'NPL05';
     ---   AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial;
    
       update TEMP_SEPS_RIESGO_LIQUIDEZ SET MIERCOLES =(
        select  trim(to_char(round(sum(saldo/2),2),'999999999990.00'))
        from (
          select codigo_socio,sum( saldo)SALDO,row_number() over  (order by sum(saldo) desc) orden
          from (
            select c.codigo_socio, sum(c.saldo_total) +
                  nvl((select sum(d.capital) from capta_certificados_deposito d
                  where d.codigo_socio=c.codigo_socio
                  and (TRUNC(FECHA_VENCIMIENTO)- Lv_fechaInicial ) >0
                  and trunc(fecha_captacion)<=Lv_fechaInicial
                  and d.diasplazo <=90
                  ),0) saldo
            from capta_saldos_diarios_cuentas c 
            where  c.codigo_producto  not in(2)--in(1,4,5,6)
            and TRUNC(c.fecha)= Lv_fechaInicial
            group by c.codigo_socio
            ) group by codigo_socio
        ) 
        where orden  <=100
        )
        WHERE CODIGO = 'CONC';
        
      end if; 
      
      IF ln_dia_semana = 3 then---JUEVES
         
       UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET JUEVES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES = ( select trim(to_char(sum(case when codigom in ('11') then  b.saldo end) 
                                 - 
                                sum(case when codigom in ('1105') then b.saldo end),'999999999990.00')
                                )
                from temp_b11 b
                where codigom in ('11','1105')
                )
        WHERE CODIGO = 'NPL01';
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES =    
              (select trim(to_char(sum(case when codigom in ('1201','1202') then  b.saldo end)
               - 
               sum(case when codigom in ('2201','2102','2202') then b.saldo end),'999999999990.00'))
              from temp_b11 b
              where codigom in ('1201','2201','1202','2102','2202')
              )
        WHERE CODIGO = 'NPL02';
     ---   AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial ;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES = (select  trim(to_char(sum(b.saldo),'999999999990.00'))
                 from temp_b11 b
                 where codigom in ('130105','130110','130150','130155','130205','130210')
                )-- as NPL03

        WHERE CODIGO = 'NPL03';
    --    AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES = ( select trim(to_char(sum(b.saldo),'999999999990.00'))          
                  from temp_b11 b
                  where codigom in ('130305','130310','130350','130355','130405','130410')
                 )
        WHERE CODIGO = 'NPL04';
      --  AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial;
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES =(select  trim(to_char(sum(b.saldo),'999999999990.00'))
                from temp_b11 b
                where codigom in ('190286')
               )
        WHERE CODIGO = 'NPL05';
     --   AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial; 
     
        update TEMP_SEPS_RIESGO_LIQUIDEZ SET JUEVES =(
        select  trim(to_char(round(sum(saldo/2),2),'999999999990.00'))
        from (
          select codigo_socio,sum( saldo)SALDO,row_number() over  (order by sum(saldo) desc) orden
          from (
            select c.codigo_socio, sum(c.saldo_total) +
                  nvl((select sum(d.capital) from capta_certificados_deposito d
                  where d.codigo_socio=c.codigo_socio
                  and (TRUNC(FECHA_VENCIMIENTO)- Lv_fechaInicial ) >0
                  and trunc(fecha_captacion)<=   Lv_fechaInicial
                  and d.diasplazo <=90
                  ),0) saldo
            from capta_saldos_diarios_cuentas c 
            where  c.codigo_producto  not in(2)--in(1,4,5,6)
            and TRUNC(c.fecha)= Lv_fechaInicial
            group by c.codigo_socio
            ) group by codigo_socio
        ) 
        where orden  <=100
        )
        WHERE CODIGO = 'CONC';
    
      end if; 

       IF ln_dia_semana = 4 then---VIERNES
          
       UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET VIERNES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES = ( select  trim(to_char(sum(case when codigom in ('11') then  b.saldo end) - 
                                 sum(case when codigom in ('1105') then b.saldo end),'999999999990.00'))
                from temp_b11 b
                where codigom in ('11','1105')
                )
        WHERE CODIGO = 'NPL01';
      --  AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial ;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES =    
              (select  trim(to_char(sum(case when codigom in ('1201','1202') then  b.saldo end)
                        - 
                       sum(case when codigom in ('2201','2102','2202') then b.saldo end),'999999999990.00'))
              from temp_b11 b
              where codigom in ('1201','2201','1202','2102','2202')
              )
        WHERE CODIGO = 'NPL02';
    ---    AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial ;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES = (select trim(to_char(sum(b.saldo),'999999999990.00'))         
                        from temp_b11 b
                        where codigom in ('130105','130110','130150','130155','130205','130210')
                        )

        WHERE CODIGO = 'NPL03';
     --   AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                  from temp_b11 b
                  where codigom in ('130305','130310','130350','130355','130405','130410')
                 )
        WHERE CODIGO = 'NPL04';
      --  AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial;
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES =(select  trim(to_char(sum(b.saldo),'999999999990.00'))
                from temp_b11 b
                where codigom in ('190286')
               )-- as NPL05
        WHERE CODIGO = 'NPL05';
     --   AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial;
     
        update TEMP_SEPS_RIESGO_LIQUIDEZ SET VIERNES =(
        select  trim(to_char(round(sum(saldo/2),2),'999999999990.00'))
        from (
          select codigo_socio,sum( saldo)SALDO,row_number() over  (order by sum(saldo) desc) orden
          from (
            select c.codigo_socio, sum(c.saldo_total) +
                  nvl((select sum(d.capital) from capta_certificados_deposito d
                  where d.codigo_socio=c.codigo_socio
                  and (TRUNC(FECHA_VENCIMIENTO)- Lv_fechaInicial ) >0
                  and trunc(fecha_captacion)<=Lv_fechaInicial
                  and d.diasplazo <=90
                  ),0) saldo
            from capta_saldos_diarios_cuentas c 
            where  c.codigo_producto  not in(2)--in(1,4,5,6)
            and TRUNC(c.fecha)= Lv_fechaInicial
            group by c.codigo_socio
            ) group by codigo_socio
        ) 
        where orden  <=100
        )
        WHERE CODIGO = 'CONC';
       
        END IF; 

      /*---------------------------------------*/
       ---- Pasivos exigibles de primera linea----
      /*----------------------------------------*/
      
      
        IF ln_dia_semana = 0 then---lunes
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET LUNES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES = ( select trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2101')
                     )
        WHERE CODIGO = 'DPL01';
      --  AND to_date(LUNES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('210305','210310')
              )
        WHERE CODIGO = 'DPL02';
      --  AND to_date(LUNES,'dd/mm/yyyy') = Lv_fechaInicial ;
        

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES = (select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2601','260205','260210','260250','260255','260305',
                                         '260310','260405','260410','260450','260455','260605', 
                                         '260610','260705','260710','260905','260910','261005', 
                                         '261010' 
                                        )
                         )
        WHERE CODIGO = 'DPL03';
     --   AND to_date(LUNES,'dd/mm/yyyy') = Lv_fechaInicial;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                        from temp_b11 b
                       where codigom in ('23','24','27','2903')
                      )
        WHERE CODIGO = 'DPL04';
      --  AND to_date(LUNES,'dd/mm/yyyy') = Lv_fechaInicial;
         
    end if; 
  
  
      IF ln_dia_semana = 1 then---MARTES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET MARTES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES = ( select trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2101')
                     )
        WHERE CODIGO = 'DPL01';
        --AND to_date(MARTES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('210305','210310')
              )
        WHERE CODIGO = 'DPL02';
    --    AND to_date(MARTES,'dd/mm/yyyy') = Lv_fechaInicial ;
        

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                         from temp_b11 b
                         where codigom in ('2601','260205','260210','260250','260255','260305',
                                           '260310','260405','260410','260450','260455','260605', 
                                           '260610','260705','260710','260905','260910','261005', 
                                           '261010' 
                                          )
                        )

        WHERE CODIGO = 'DPL03';
     --   AND to_date(MARTES,'dd/mm/yyyy') = Lv_fechaInicial;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES = ( select trim(to_char(sum(b.saldo),'999999999990.00'))
                        from temp_b11 b
                        where codigom in ('23','24','27','2903')
                      )
        WHERE CODIGO = 'DPL04';
    --    AND to_date(MARTES,'dd/mm/yyyy') = Lv_fechaInicial;

        
            
    end if; 
       
       IF ln_dia_semana = 2 then---MIERCOLES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET MIERCOLES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2101')
                     )
        WHERE CODIGO = 'DPL01';
      --  AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('210305','210310')
              )
        WHERE CODIGO = 'DPL02';
       -- AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial ;
        

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES = 
                (select  trim(to_char(sum(b.saldo),'999999999990.00'))
                  
                 from temp_b11 b
                 where codigom in ('2601','260205','260210','260250','260255','260305',
                                   '260310','260405','260410','260450','260455','260605', 
                                   '260610','260705','260710','260905','260910','261005', 
                                   '261010' 
                                  )
                )

        WHERE CODIGO = 'DPL03';
      --  AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                        from temp_b11 b
                       where codigom in ('23','24','27','2903')
                      )
        WHERE CODIGO = 'DPL04';
      --  AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial;
          
    end if; 

       IF ln_dia_semana = 3 then---JUEVES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET JUEVES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2101')
                     )
        WHERE CODIGO = 'DPL01';
     --   AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('210305','210310')
              )
        WHERE CODIGO = 'DPL02';
      --  AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial ;
        

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))                 
                         from temp_b11 b
                         where codigom in ('2601','260205','260210','260250','260255','260305',
                                           '260310','260405','260410','260450','260455','260605', 
                                           '260610','260705','260710','260905','260910','261005', 
                                           '261010' 
                                          )
                        )

        WHERE CODIGO = 'DPL03';
      --  AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                        from temp_b11 b
                         where codigom in ('23','24','27','2903')
                      )
        WHERE CODIGO = 'DPL04';
      --  AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial;

        
        IF ln_dia_semana = 4 then---VIERNES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET VIERNES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2101')
                     )
        WHERE CODIGO = 'DPL01';
       -- AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('210305','210310')
              )
        WHERE CODIGO = 'DPL02';
    --    AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial ;
        

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES = 
                (select trim(to_char(sum(b.saldo),'999999999990.00'))
                 from temp_b11 b
                 where codigom in ('2601','260205','260210','260250','260255','260305',
                                   '260310','260405','260410','260450','260455','260605', 
                                   '260610','260705','260710','260905','260910','261005', 
                                   '261010' 
                                  )
                )

        WHERE CODIGO = 'DPL03';
     --   AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial;

        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES = ( select trim(to_char(sum(b.saldo),'999999999990.00'))
                        from temp_b11 b
                         where codigom in ('23','24','27','2903')
                      )
        WHERE CODIGO = 'DPL04';
       --- AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial;

        
            
    end if; 
            
    end if; 
   
       /*---------------------------------------*/
       ---- Activos liquidos de segunda linea----
      /*----------------------------------------*/
      
       IF ln_dia_semana = 0 then---lunes
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET LUNES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('130115','130160','130215')
                     )
        WHERE CODIGO = 'NSL01';
     
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('130315','130360','130415')
              )
        WHERE CODIGO = 'NSL02';
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('30505','130510','130515','130550','130555','130560','130605','130610','130615')
              )
        WHERE CODIGO = 'NSL03';
         
    end if; 
    
     IF ln_dia_semana = 1 then---MARTES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET MARTES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('130115','130160','130215')
                     )
        WHERE CODIGO = 'NSL01';
     
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('130315','130360','130415')
              )
        WHERE CODIGO = 'NSL02';
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('30505','130510','130515','130550','130555','130560','130605','130610','130615')
              )
        WHERE CODIGO = 'NSL03';
         
    end if; 
    
     IF ln_dia_semana = 2 then---MIERCOLES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET MIERCOLES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('130115','130160','130215')
                     )
        WHERE CODIGO = 'NSL01';
     
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('130315','130360','130415')
              )
        WHERE CODIGO = 'NSL02';
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('30505','130510','130515','130550','130555','130560','130605','130610','130615')
              )
        WHERE CODIGO = 'NSL03';
         
    end if; 
  
  
     IF ln_dia_semana = 3 then---JUEVES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET JUEVES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('130115','130160','130215')
                     )
        WHERE CODIGO = 'NSL01';
     
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('130315','130360','130415')
              )
        WHERE CODIGO = 'NSL02';
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('30505','130510','130515','130550','130555','130560','130605','130610','130615')
              )
        WHERE CODIGO = 'NSL03';
         
    end if; 
    
     IF ln_dia_semana = 4 then---VIERNES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET VIERNES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET VIERNES = ( select  trim(to_char(sum(b.saldo),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('130115','130160','130215')
                     )
        WHERE CODIGO = 'NSL01';
     
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('130315','130360','130415')
              )
        WHERE CODIGO = 'NSL02';
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('30505','130510','130515','130550','130555','130560','130605','130610','130615')
              )
        WHERE CODIGO = 'NSL03';
         
    end if; 
  
       /*---------------------------------------*/
       ---- Pasivos exigibles de segunda linea----
      /*----------------------------------------*/
      
       IF ln_dia_semana = 0 then---lunes
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET LUNES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES = ( select  trim(to_char(sum(case when codigom in ('2103') then  b.saldo end) - 
                              sum(case when codigom in ('210305','210310') then b.saldo end),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2103', '210305','210310')
                     )
        WHERE CODIGO = 'DSL01';
       -- AND to_date(LUNES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('2105')
              )
        WHERE CODIGO = 'DSL02';
    --    AND to_date(LUNES,'dd/mm/yyyy') = Lv_fechaInicial ;
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  LUNES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
               from temp_b11 b
                where codigom in ('260215','260220','260260','260265','260315','260320', 
                                  '260415','260420','260460','260465','260615','260620','260715',
                                 '260720','260915','260920')
              )
        WHERE CODIGO = 'DSL03';
      ---  AND to_date(LUNES,'dd/mm/yyyy') = Lv_fechaInicial;
        
    end if; 
    
      IF ln_dia_semana = 1 then---MARTES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET MARTES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES = ( select trim(to_char(sum(case when codigom in ('2103') then  b.saldo end) - 
                              sum(case when codigom in ('210305','210310') then b.saldo end),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2103', '210305','210310')
                     )
        WHERE CODIGO = 'DSL01';
       -- AND to_date(MARTES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('2105')
              )
        WHERE CODIGO = 'DSL02';
       -- AND to_date(MARTES,'dd/mm/yyyy') = Lv_fechaInicial ;
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MARTES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
               from temp_b11 b
                where codigom in ('260215','260220','260260','260265','260315','260320', 
                                  '260415','260420','260460','260465','260615','260620','260715',
                                 '260720','260915','260920')
              )
        WHERE CODIGO = 'DSL03';
   ---     AND to_date(MARTES,'dd/mm/yyyy') = Lv_fechaInicial;
        
    end if;
    
      IF ln_dia_semana = 2 then---MIERCOLES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET MIERCOLES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES = ( select trim(to_char(sum(case when codigom in ('2103') then  b.saldo end) - 
                              sum(case when codigom in ('210305','210310') then b.saldo end),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2103', '210305','210310')
                     )
        WHERE CODIGO = 'DSL01';
       -- AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('2105')
              )
        WHERE CODIGO = 'DSL02';
      --  AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial ;
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  MIERCOLES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
               from temp_b11 b
                where codigom in ('260215','260220','260260','260265','260315','260320', 
                                  '260415','260420','260460','260465','260615','260620','260715',
                                 '260720','260915','260920')
              )
        WHERE CODIGO = 'DSL03';
       -- AND to_date(MIERCOLES,'dd/mm/yyyy') = Lv_fechaInicial;
        
    end if;
    
     IF ln_dia_semana = 3 then---JUEVES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET JUEVES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES = ( select   trim(to_char(sum(case when codigom in ('2103') then  b.saldo end) - 
                              sum(case when codigom in ('210305','210310') then b.saldo end),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2103', '210305','210310')
                     )
        WHERE CODIGO = 'DSL01';
     --   AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('2105')
              )
        WHERE CODIGO = 'DSL02';
      --  AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial ;
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  JUEVES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
               from temp_b11 b
                where codigom in ('260215','260220','260260','260265','260315','260320', 
                                  '260415','260420','260460','260465','260615','260620','260715',
                                 '260720','260915','260920')
              )
        WHERE CODIGO = 'DSL03';
      --  AND to_date(JUEVES,'dd/mm/yyyy') = Lv_fechaInicial;
        
    end if;
    
    IF ln_dia_semana = 4 then---VIERNES
         
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ SET VIERNES = to_char(Lv_fechaInicial,'dd/mm/yyyy')
        WHERE CODIGO = 'FECH';
             
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES = ( select   trim(to_char(sum(case when codigom in ('2103') then  b.saldo end) - 
                              sum(case when codigom in ('210305','210310') then b.saldo end),'999999999990.00'))
                       from temp_b11 b
                       where codigom in ('2103', '210305','210310')
                     )
        WHERE CODIGO = 'DSL01';
      --  AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial ;


        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES =    
              (select  trim(to_char(sum(b.saldo),'999999999990.00'))
              from temp_b11 b
              where codigom in ('2105')
              )
        WHERE CODIGO = 'DSL02';
       -- AND to_date(VIERNES,'dd/mm/yyyy') = Lv_fechaInicial ;
        
        UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
        SET  VIERNES =    
              (select trim(to_char(sum(b.saldo),'999999999990.00'))
               from temp_b11 b
                where codigom in ('260215','260220','260260','260265','260315','260320', 
                                  '260415','260420','260460','260465','260615','260620','260715',
                                 '260720','260915','260920')
              )
        WHERE CODIGO = 'DSL03';
     
        
    end if;
   END LOOP;
   
    UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
    SET LUNES =  (SELECT SUM(TO_NUMBER(LUNES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                  WHERE  CODIGO IN ('NPL01','NPL02','NPL03','NPL04','NPL05')),
        MARTES =  (SELECT SUM(TO_NUMBER(MARTES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                  WHERE  CODIGO IN ('NPL01','NPL02','NPL03','NPL04','NPL05')),
        MIERCOLES = (SELECT SUM(TO_NUMBER(MIERCOLES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                     WHERE  CODIGO IN ('NPL01','NPL02','NPL03','NPL04','NPL05')),
        JUEVES =  (SELECT SUM(TO_NUMBER(JUEVES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                    WHERE  CODIGO IN ('NPL01','NPL02','NPL03','NPL04','NPL05')),
        VIERNES =  (SELECT SUM(TO_NUMBER(VIERNES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                    WHERE  CODIGO IN ('NPL01','NPL02','NPL03','NPL04','NPL05'))
    WHERE CODIGO = 'NPLT';
      
      UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
      SET LUNES =  (SELECT SUM(TO_NUMBER(LUNES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                    WHERE  CODIGO IN ('DPL01','DPL02','DPL03','DPL04','DPL05')),
          MARTES =  (SELECT SUM(TO_NUMBER(MARTES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                    WHERE  CODIGO IN ('DPL01','DPL02','DPL03','DPL04','DPL05')),
          MIERCOLES = (SELECT SUM(TO_NUMBER(MIERCOLES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                       WHERE  CODIGO IN ('DPL01','DPL02','DPL03','DPL04','DPL05')),
          JUEVES =  (SELECT SUM(TO_NUMBER(JUEVES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                      WHERE  CODIGO IN ('DPL01','DPL02','DPL03','DPL04','DPL05')),
          VIERNES =  (SELECT SUM(TO_NUMBER(VIERNES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                      WHERE  CODIGO IN ('DPL01','DPL02','DPL03','DPL04','DPL05'))
      WHERE CODIGO = 'DPLT';
      
     UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
      SET LUNES =  (SELECT SUM(TO_NUMBER(LUNES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                    WHERE  CODIGO IN ('NSL01','NSL02','NSL03','NPLT')),
          MARTES =  (SELECT SUM(TO_NUMBER(MARTES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                     WHERE  CODIGO IN ('NSL01','NSL02','NSL03','NPLT')),
          MIERCOLES = (SELECT SUM(TO_NUMBER(MIERCOLES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                      WHERE  CODIGO IN ('NSL01','NSL02','NSL03','NPLT')),
          JUEVES =  (SELECT SUM(TO_NUMBER(JUEVES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                      WHERE  CODIGO IN ('NSL01','NSL02','NSL03','NPLT')),
          VIERNES =  (SELECT SUM(TO_NUMBER(VIERNES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                       WHERE  CODIGO IN ('NSL01','NSL02','NSL03','NPLT'))
      WHERE CODIGO = 'NSLT';    
        
     UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ 
      SET LUNES =  (SELECT SUM(TO_NUMBER(LUNES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                    WHERE  CODIGO IN ('DSL01','DSL02','DSL03','DPLT')),
          MARTES =  (SELECT SUM(TO_NUMBER(MARTES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                    WHERE  CODIGO IN ('DSL01','DSL02','DSL03','DPLT')),
          MIERCOLES = (SELECT SUM(TO_NUMBER(MIERCOLES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                       WHERE  CODIGO IN ('DSL01','DSL02','DSL03','DPLT')),
          JUEVES =  (SELECT SUM(TO_NUMBER(JUEVES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                      WHERE  CODIGO IN ('DSL01','DSL02','DSL03','DPLT')),
          VIERNES =  (SELECT SUM(TO_NUMBER(VIERNES)) FROM TEMP_SEPS_RIESGO_LIQUIDEZ
                      WHERE  CODIGO IN ('DSL01','DSL02','DSL03','DPLT'))
      WHERE CODIGO = 'DSLT';    
      
     UPDATE TEMP_SEPS_RIESGO_LIQUIDEZ
     SET LUNES = trim(to_char(LUNES ,'999999999990.00')),
        MARTES =    trim(to_char(MARTES,'999999999990.00')),
        MIERCOLES = trim(to_char(MIERCOLES,'999999999990.00')),
        JUEVES =    trim(to_char(JUEVES,'999999999990.00')),
        VIERNES =   trim(to_char(VIERNES,'999999999990.00'))
      WHERE CODIGO IN ('NPLT','DPLT','NSLT','DSLT');
        

    update  TEMP_SEPS_RIESGO_LIQUIDEZ r
    set  promedio = 
      (select trim(to_char(round(((to_number(nvl(lunes,0)) +to_number(nvl(martes,0)) +to_number(nvl(miercoles,0)) +to_number(nvl(jueves,0)) +
                       to_number(nvl(viernes,0)))/5),2),'999999999990.00'))
         from TEMP_SEPS_RIESGO_LIQUIDEZ lq
         where lq.codigo = r.codigo
      )                      
    where codigo  <>'FECH'
    and codigo in (select l.codigo from TEMP_SEPS_RIESGO_LIQUIDEZ l);
    
    
    commit;
   
  EXCEPTION WHEN OTHERS THEN
      PV_ERROR:= sqlerrm; 
      rollback;
  END;
 
 	PROCEDURE P_CALC_P_CONSTITUIDA(Pv_Error out varchar2)
	IS
	
		LN_SALDO_B13 number:=0;
		LN_SALDO_B13_AUX number:=0;
		LN_SUMA_C02 NUMBER:=0;
		LN_TOTAL_REG NUMBER:=0;
		LN_DIFERENCIA NUMBER:=0;
		LN_AUX NUMBER:=0;
		LN_SALDO_DIFERENCIA NUMBER:=0;
		LN_PROV_ESPECIFICA NUMBER:=0;
	
	BEGIN
	
		-- OBTENENOS EL SALDO DE LA B13
		SELECT
			(SELECT NVL(ABS(SUM(SALDO)), 0)
				FROM TEMP_B13
				WHERE CODIGOM = '1499') -
			(SELECT NVL(ABS(SUM(SALDO)), 0)
				FROM TEMP_B13
				WHERE CODIGOM = '149980') -
			(SELECT NVL(ABS(SUM(SALDO)), 0)
				FROM TEMP_B13
				WHERE CODIGOM = '149987') -
			(SELECT NVL(ABS(SUM(SALDO)), 0)
				FROM TEMP_B13
				WHERE CODIGOM = '149990')
			INTO LN_SALDO_B13
		FROM DUAL;
		
		dbms_output.put_line('SALDO INICIAL B13: ' || LN_SALDO_B13);
	
		IF LN_SALDO_B13 <= 0 THEN
			PV_ERROR:='SALDO B13 INICIAL <= 0';
			RETURN;
		END IF;
	
		
		-- CALIFICACION PROPIA = E
		SELECT NVL(SUM(PROVISION_ESPECIFICA), 0)
		INTO LN_SUMA_C02
		FROM TEMP_C02 WHERE CALIFICACION_PROPIA = 'E';
	
		dbms_output.put_line('SUMA CALIF E: ' || LN_SUMA_C02);
	
		IF (LN_SALDO_B13 - LN_SUMA_C02) >= 0 THEN
			dbms_output.put_line('CUBRE EL 100% DE LA CALIFICACION E');
			
			--RESTAMOS AL SALDO B13 LA SUMA DE LA C02
			LN_SALDO_B13:=LN_SALDO_B13 - LN_SUMA_C02;
		
			--ACTUALIZAMOS C02 CALIFICACON = E
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
			WHERE CALIFICACION_PROPIA = 'E';
		ELSE
			PV_ERROR:='NO CUBRE EL 100% DE LA CALIFICACION E FALTA: ' || (LN_SALDO_B13 - LN_SUMA_C02);
		END IF;
		
	
		--CALIFICACION PROPIA = D
		SELECT NVL(SUM(PROVISION_ESPECIFICA), 0)
		INTO LN_SUMA_C02
		FROM TEMP_C02 WHERE CALIFICACION_PROPIA = 'D';
	
		dbms_output.put_line('SUMA CALIF D: ' || LN_SUMA_C02);
	
		IF (LN_SALDO_B13 - LN_SUMA_C02) >= 0 THEN
			dbms_output.put_line('CUBRE EL 100% DE LA CALIFICACION D');
			
			--RESTAMOS AL SALDO B13 LA SUMA DE LA C02
			LN_SALDO_B13:=LN_SALDO_B13 - LN_SUMA_C02;
		
			--ACTUALIZAMOS C02 CALIFICACON = D
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
			WHERE CALIFICACION_PROPIA = 'D';
		ELSE
			PV_ERROR:='NO CUBRE EL 100% DE LA CALIFICACION D FALTA: ' || (LN_SALDO_B13 - LN_SUMA_C02);
		END IF;
	
		
		--CALIFICACION PROPIA = C2
		SELECT NVL(SUM(PROVISION_ESPECIFICA), 0)
		INTO LN_SUMA_C02
		FROM TEMP_C02 WHERE CALIFICACION_PROPIA = 'C2';
	
		dbms_output.put_line('SUMA CALIF C2: ' || LN_SUMA_C02);
	
		IF (LN_SALDO_B13 - LN_SUMA_C02) >= 0 THEN
			dbms_output.put_line('CUBRE EL 100% DE LA CALIFICACION C2');
			
			--RESTAMOS AL SALDO B13 LA SUMA DE LA C02
			LN_SALDO_B13:=LN_SALDO_B13 - LN_SUMA_C02;
		
			--ACTUALIZAMOS C02 CALIFICACON = C2
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
			WHERE CALIFICACION_PROPIA = 'C2';
		ELSE
			PV_ERROR:='NO CUBRE EL 100% DE LA CALIFICACION C2 FALTA: ' || (LN_SALDO_B13 - LN_SUMA_C02);
		END IF;
	
	
		--CALIFICACION PROPIA = C1
		SELECT NVL(SUM(PROVISION_ESPECIFICA), 0)
		INTO LN_SUMA_C02
		FROM TEMP_C02 WHERE CALIFICACION_PROPIA = 'C1';
	
		dbms_output.put_line('SUMA CALIF C1: ' || LN_SUMA_C02);
	
		IF (LN_SALDO_B13 - LN_SUMA_C02) >= 0 THEN
			dbms_output.put_line('CUBRE EL 100% DE LA CALIFICACION C1');
			
			--RESTAMOS AL SALDO B13 LA SUMA DE LA C02
			LN_SALDO_B13:=LN_SALDO_B13 - LN_SUMA_C02;
		
			--ACTUALIZAMOS C02 CALIFICACON = C1
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
			WHERE CALIFICACION_PROPIA = 'C1';
		ELSE
			PV_ERROR:='NO CUBRE EL 100% DE LA CALIFICACION C1 FALTA: ' || (LN_SALDO_B13 - LN_SUMA_C02);
		END IF;
	
	
		--CALIFICACION PROPIA = B2
		SELECT NVL(SUM(PROVISION_ESPECIFICA), 0)
		INTO LN_SUMA_C02
		FROM TEMP_C02 WHERE CALIFICACION_PROPIA = 'B2';
	
		dbms_output.put_line('SUMA CALIF B2: ' || LN_SUMA_C02);
	
		IF (LN_SALDO_B13 - LN_SUMA_C02) >= 0 THEN
			dbms_output.put_line('CUBRE EL 100% DE LA CALIFICACION B2');
			
			--RESTAMOS AL SALDO B13 LA SUMA DE LA C02
			LN_SALDO_B13:=LN_SALDO_B13 - LN_SUMA_C02;
		
			--ACTUALIZAMOS C02 CALIFICACON = B2
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
			WHERE CALIFICACION_PROPIA = 'B2';
		ELSE
			PV_ERROR:='NO CUBRE EL 100% DE LA CALIFICACION B2 FALTA: ' || (LN_SALDO_B13 - LN_SUMA_C02);
		END IF;
	
	
		--CALIFICACION PROPIA = B1
		SELECT NVL(SUM(PROVISION_ESPECIFICA), 0)
		INTO LN_SUMA_C02
		FROM TEMP_C02 WHERE CALIFICACION_PROPIA = 'B1';
	
		dbms_output.put_line('SUMA CALIF B1: ' || LN_SUMA_C02);
	
		IF (LN_SALDO_B13 - LN_SUMA_C02) >= 0 THEN
			dbms_output.put_line('CUBRE EL 100% DE LA CALIFICACION B1');
			
			--RESTAMOS AL SALDO B13 LA SUMA DE LA C02
			LN_SALDO_B13:=LN_SALDO_B13 - LN_SUMA_C02;
		
			--ACTUALIZAMOS C02 CALIFICACON = B1
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
			WHERE CALIFICACION_PROPIA = 'B1';
		ELSE
			PV_ERROR:='NO CUBRE EL 100% DE LA CALIFICACION B1 FALTA: ' || (LN_SALDO_B13 - LN_SUMA_C02);
		END IF;
	
	
		--CALIFICACION PROPIA = A3
		SELECT NVL(SUM(PROVISION_ESPECIFICA), 0)
		INTO LN_SUMA_C02
		FROM TEMP_C02 WHERE CALIFICACION_PROPIA = 'A3';
	
		dbms_output.put_line('SUMA CALIF A3: ' || LN_SUMA_C02);
	
		IF (LN_SALDO_B13 - LN_SUMA_C02) >= 0 THEN
			dbms_output.put_line('CUBRE EL 100% DE LA CALIFICACION A3');
			
			--RESTAMOS AL SALDO B13 LA SUMA DE LA C02
			LN_SALDO_B13:=LN_SALDO_B13 - LN_SUMA_C02;
		
			--ACTUALIZAMOS C02 CALIFICACON = A3
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
			WHERE CALIFICACION_PROPIA = 'A3';
		ELSE
			PV_ERROR:='NO CUBRE EL 100% DE LA CALIFICACION A3 FALTA: ' || (LN_SALDO_B13 - LN_SUMA_C02);
		END IF;
	
	
		--CALIFICACION PROPIA = A2
		SELECT NVL(SUM(PROVISION_ESPECIFICA), 0)
		INTO LN_SUMA_C02
		FROM TEMP_C02 WHERE CALIFICACION_PROPIA = 'A2';
	
		dbms_output.put_line('SUMA CALIF A2: ' || LN_SUMA_C02);
	
		IF (LN_SALDO_B13 - LN_SUMA_C02) >= 0 THEN
			dbms_output.put_line('CUBRE EL 100% DE LA CALIFICACION A2');
			
			--RESTAMOS AL SALDO B13 LA SUMA DE LA C02
			LN_SALDO_B13:=LN_SALDO_B13 - LN_SUMA_C02;
		
			--ACTUALIZAMOS C02 CALIFICACON = A2
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
			WHERE CALIFICACION_PROPIA = 'A2';
		ELSE
			PV_ERROR:='NO CUBRE EL 100% DE LA CALIFICACION A2 FALTA: ' || (LN_SALDO_B13 - LN_SUMA_C02);
		END IF;
	
	
		--CALIFICACION PROPIA = A1
		SELECT NVL(SUM(PROVISION_ESPECIFICA), 0)
		INTO LN_SUMA_C02
		FROM TEMP_C02 WHERE CALIFICACION_PROPIA = 'A1';
	
		dbms_output.put_line('SUMA CALIF A1: ' || LN_SUMA_C02);
	
		IF (LN_SALDO_B13 - LN_SUMA_C02) >= 0 THEN
			dbms_output.put_line('CUBRE EL 100% DE LA CALIFICACION A1');
			
			--RESTAMOS AL SALDO B13 LA SUMA DE LA C02
			LN_SALDO_B13:=LN_SALDO_B13 - LN_SUMA_C02;
		
			--ACTUALIZAMOS C02 CALIFICACON = A1
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
			WHERE CALIFICACION_PROPIA = 'A1';
		ELSE
			PV_ERROR:='NO CUBRE EL 100% DE LA CALIFICACION A1 FALTA: ' || (LN_SALDO_B13 - LN_SUMA_C02);
		
			-- PROCESO PARA DISTRIBURIR SI NO CUBRE EL 100%
			LN_SALDO_B13_AUX:=LN_SALDO_B13;
			dbms_output.put_line('TOTAL SALDO A DISTRUBUIR: ' || LN_SALDO_B13_AUX);
		
			UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = 0.00
			WHERE CALIFICACION_PROPIA = 'A1';
		
			FOR C02 IN (SELECT NUMERO_OPERACION,
							PROVISION_ESPECIFICA, 
							PROVISION_CONSTITUIDA, 
							CALIFICACION_PROPIA 
						FROM TEMP_C02
						WHERE CALIFICACION_PROPIA = 'A1'
						ORDER BY DIAS_MOROCIDAD DESC)
			LOOP
				LN_PROV_ESPECIFICA:=NVL(C02.PROVISION_ESPECIFICA, 0);
				LN_SALDO_B13:=LN_SALDO_B13_AUX;
				LN_SALDO_B13_AUX:=LN_SALDO_B13_AUX-LN_PROV_ESPECIFICA;
				
				IF LN_SALDO_B13_AUX <= 0 THEN
					UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = LN_SALDO_B13
					WHERE NUMERO_OPERACION = C02.NUMERO_OPERACION;	
					RETURN;
				END IF;
				
				UPDATE TEMP_C02 SET PROVISION_CONSTITUIDA = PROVISION_ESPECIFICA
				WHERE NUMERO_OPERACION = C02.NUMERO_OPERACION;
			
			END LOOP;
		
		END IF;
	  
		exception when others then
	    	pv_error:='Error general al calcular la provision constituida'||SQLERRM;
	END P_CALC_P_CONSTITUIDA;
  
  
  PROCEDURE P_CRS701 (Pd_fechaInicial      in  date,
                      Pd_fechaFinal        in  date,
                      Pv_tipoMensaje       in varchar2, --CRS701
                      Pn_codigoUsuario     in varchar2,
                      Pv_mensaje           out varchar2,
                      Pv_Error             out varchar2
                     )
  IS
  ln_cont number :=0;
 -- ld_fecha date :=null;
  ln_contAnexoCabecera number :=0;
  ln_contAnexoDetalle  number :=0;

  BEGIN
   --- 2323
  --  return;
  delete from TEMP_CRS_DATOS_PERSONA_NATURAL;
  delete from TEMP_CRS_DATOS_COOPERATIVA;


 if Pd_fechaFinal in (to_date ('31/12/2021','dd/mm/yyyy') )  then
       
    insert into temp_crs_datos_cooperativa 
    select d.sendingcompanyin,
           d.transmittingcountry,
           d.receivingcountry,
           d.messagetype,
           d.messagerefid,
           d.messagetypeindic,
           d.reportingperiod,
           d.rescountrycode,
           d.rin,
           d.issuedby,
           d.intype,
           d.sucursal,
           d.nametype,
           d.legaladdresstype,
           d.countrycode,
           d.addressfree,
           d.doctypeindic,
           d.docrefid
      from TEMP_CRS_MANUAL_DATOS_COOP d
    where fecha_corte =Pd_fechaFinal;


    insert into TEMP_CRS_DATOS_PERSONA_NATURAL
    select n.doctypeindic2,
           n.docrefid3,
           n.accountnumber,
           n.acctnumbertype,
           n.closedaccount,
           n.preexistingaccount,
           n.dormantaccount,
           n.rescountrycode,
           n.tin,
           n.issuedby5,
           n.intype6,
           n.nametype7,
           n.firtsname,
           n.xnlnametype,
           n.middlename,
           n.xnlnametype8,
           n.lastname,
           n.xnlnametype9,
           n.legaladdresstype10,
           n.countrycode11,
           n.addressfree12,
           n.birthdate,
           n.countrycode13,
           n.accountbalance,
           n.currcode,
           n.type,
           n.paymentamnt,
           n.currcode14,
           n.city,
           n.codigo_socio,
           n.undocumentedaccount
           
    from TEMP_CRS_MANUAL_PERS_NATURAL n
    where fecha_corte =Pd_fechaFinal;
    
    update  TEMP_CRS_DATOS_PERSONA_NATURAL 
    set lastname = REGEXP_REPLACE(lastname, '  *', ' '),
    addressfree12 = REGEXP_REPLACE(addressfree12, '  *', ' ');

    UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL N SET N.ACCOUNTBALANCE = 
     trim(to_char(nvl(( SELECT D.SALDO_TOTAL
      FROM CAPTA_SALDOS_DIARIOS_CUENTAS D
       WHERE TRUNC(D.FECHA)=Pd_fechaFinal
       AND 1 ||'-'||D.CUEN_NUMERO_CUENTA = N.ACCOUNTNUMBER
       AND D.CODIGO_PRODUCTO =1
         ),0),'999999990.99'))
    WHERE  N.ACCOUNTNUMBER LIKE '%-%';

     UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL N SET N.ACCOUNTBALANCE = 
      trim(to_char(
              nvl((SELECT sum(CC.capital) from capta_certificados_deposito cc
                where CC.codigo_socio= N.CODIGO_SOCIO
                and (TRUNC(FECHA_VENCIMIENTO)- Pd_fechaFinal) >0
                and trunc(fecha_captacion)<=   Pd_fechaFinal
                and estado<>'A'
                and cc.codigo_plazo = N.ACCOUNTNUMBER 
                ),0),'999999990.99'
       ))
    WHERE  N.ACCOUNTNUMBER NOT LIKE '%-%';

     UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL N SET N.paymentAmnt = 
            trim(to_char(nvl((
        SELECT
          sum(provision_diario) 
         from CAPTA_PROVISION_DET_CERTDEP 
         where codigo_plazo=N.ACCOUNTNUMBER 
         and TRUNC(FECHA_PROVISION)<=Pd_fechaFinal
          and TRUNC(fecha_provision) >   
          nvl((select TRUNC(max(fecha_pago)) 
               from caja_registra_pago_interes where codigo_plazo=N.ACCOUNTNUMBER
                and trunc(fecha_pago)<=Pd_fechaFinal 
                and codigo_empresa=1--b.codigo_empresa
                ),to_date('01/01/1900','dd/mm/yyyy')
              )
       ),0),'999999990.99'))
    WHERE  N.ACCOUNTNUMBER NOT LIKE '%-%';
    
    commit;
    return;
 end if;



  /*IF Pd_fechaFinal = to_date('30/09/2019','dd/mm/yyyy')then
    ld_fecha:= to_date('31/12/2019','dd/mm/yyyy');
  END IF;*/
 BEGIN
   select ULTIMOANEXO_CAB,ULTIMOANEXO_DET
     into ln_contAnexoCabecera,ln_contAnexoDetalle
     from TEMP_CRS_SECUENCIAS;
   --  where FECHA_DESDE <> Pd_FechaInicial
   --  and  FECHA_HASTA <> Pd_FechaFinal
    -- order by ULTIMOANEXO_CAB
   --);

  exception when NO_DATA_FOUND then
      ln_contAnexoCabecera :=1;
      ln_contAnexoDetalle  :=1;
  end;
  
      ln_contAnexoCabecera :=2;
      ln_contAnexoDetalle  :=0;
      
  INSERT INTO TEMP_CRS_DATOS_COOPERATIVA
    select--datos cooperativa
    sf.ruc sendingcompanyin,
    'EC' transmittingcountry,
    'EC' receivingcountry,
    'CRS' messagetype,
    'EC'||to_char(Pd_fechaFinal,'yyyy')||'.'||sf.ruc ||'.'|| lpad(ln_contAnexoCabecera +1 ,9,0)  messagerefid,-- cambiar periodo corte
    Pv_tipoMensaje messagetypeindic,--'CRS701'
    to_char(Pd_fechaFinal,'yyyy-mm-dd') reportingperiod,-- cambiar periodo corte
    'EC' rescountrycode,
    --SF.RUC g.organisation_id,
     SF.RUC RIN, --"IN",
    'EC' ISSUEDBY,
    'RUC' INTYPE ,
    'COOPERATIVA DE AHORRO Y CREDITO CREA LTDA', --SF.NOMBRE_COMPLETO,
    'OECD207' nameType,
    'OECD303'LEGALADDRESSTYPE,
    'EC'COUNTRYCODE,
    UPPER(SF.DIRECCION) ADDRESSFREE,
    'OECD1' doctypeindic,
    'EC'||to_char(Pd_fechaFinal,'yyyy')||'.'||sf.ruc ||'.'|| lpad(ln_contAnexoCabecera + 1,9,0) docrefid-- cambiar periodo corte
   from sifv_empresas  sf
   WHERE SF.CODIGO_EMPRESA=1;

  IF Pv_tipoMensaje IN ('CRS701','CRS708') THEN
   for C IN(

   SELECT * FROM
   (
     select
      'OECD1' DOCTYPEINDIC2,
      NULL DOCREFID3,
      codigo_producto||'-' || cuen_numero_cuenta  accountnumber,
      'OECD602' ACCTNUMBERTYPE,
      decode(codigo_estado,'2','true','false')CLOSEDACCOUNT,
      case when g.sing_fecsoli < TO_DATE('01/10/2019','dd/mm/yyyy') then--fecha figa
      'true'
      else
      'false'
      end PREEXISTINGACCOUNT, --

      decode(codigo_estado,'1','true','false')DORMANTACCOUNT,

      case when
         ( select count(*)
           from SOCIOS_RESIDENCIA_FISCAL f
           where f.codigo_socio = s.codigo_socio
           and f.pregunta1 = 'S'
          ) > 0 then
     'US' -- por defecto cuando la pregunta1 es 'S' colocar USA
     else

      (select substr(sf.nacionalidad,1,2) from temp_sifv_pais sf
      where sf.codigo_pais = (
      select max(pais) from socios_paises_r_fiscal r
      where r.codigo_socio = s.codigo_socio
      )
      ) end RESCOUNTRYCODE, --pais reside --SE DEBE EXCLUIR EC

--      s.mcli_numero_id as TIN ,
    nvl( ( select f.respuesta1
    from  SOCIOS_RESIDENCIA_FISCAL f
    where pregunta1='S'
    and f.codigo_Socio= s.codigo_socio),(SELECT max(r.id_fiscal)
    FROM SOCIOS_PAISES_R_FISCAL r
    where r.pais<> '1'
    and r.codigo_socio=s.codigo_socio
    ))as TIN ,
      'EC' ISSUEDBY5, -- ISSUEDBY5
      case when s.codigo_identificacion = 'C' then 'CDI'
      when s.codigo_identificacion = 'P' then 'PAS'
      else 'OTH'
      END INType6, --INType6
      'OECD202' nameType7, --nameType7
      case when s.SING_TIPOPERSONA = 1 then
      case when INSTR(TRIM(s.mcli_nombres),' ', 1, 1) =0 then
      trim(s.mcli_nombres)
      else substr(TRIM(s.mcli_nombres),1,INSTR(trim(s.mcli_nombres),' '))end
      else s.mcli_razon_social
      end  FirtsName,
      'Nombre' xnlNameType,
      case when s.sing_tipopersona = 1 then
      TRIM(substr(TRIM(s.mcli_nombres),length((substr(TRIM(s.mcli_nombres),1,INSTR(trim(s.mcli_nombres),' ')))),length(trim(s.mcli_nombres))))
      else null
      end MIDDLENAME,
      'Segundo Nombre' xnlNameType8,--xnlNameType8
      s.mcli_apellido_pat ||' ' ||s.mcli_apellido_mat lastname,
      'Apellido' xnlNameType9,--xnlNameType8
      'OECD301' legalAddressType10,
     /* case when
         ( select count(*)
           from SOCIOS_RESIDENCIA_FISCAL f
           where f.codigo_socio = s.codigo_socio
           and f.pregunta1 = 'S'
          ) > 0 then
     'US' -- por defecto cuando la pregunta1 es 'S' colocar USA
     else
    */  (
      select
        ( select  substr(sf.nacionalidad,1,2)
            from temp_sifv_pais sf
            where sf.codigo_pais =
                            substr(to_number(dr.mcli_lugar_dir),1,length((select max(pais)
                                                                          from socios_paises_r_fiscal r
                                                                         where r.codigo_socio = dr.codigo_socio))
                                  )
        )
      from socios_direcciones dr
      where dr.codigo_socio = s.codigo_socio
      and substr(dr.mcli_lugar_dir,1,2) <> '01'
      and  substr(to_number(dr.mcli_lugar_dir),1,length((select max(pais)
                                                        from socios_paises_r_fiscal r
                                                        where r.codigo_socio = dr.codigo_socio)))

      in
       (
        select max(pais) from socios_paises_r_fiscal r
        where r.codigo_socio = dr.codigo_socio
       )
       and rownum = 1
       )countryCode11,---CODIGO PAIS DE RESIDENCIA---------------

      (
      select
        case when dr.codigo_postal is  null then
        UPPER(trim(dr.mcli_sector||' '||mcli_calle_prin||' '|| dr.mcli_calle_secu ||' '||dr.mcli_numerocasa))
        else
        UPPER(trim(dr.mcli_sector||' '||mcli_calle_prin||' '|| dr.mcli_calle_secu ||' '||dr.mcli_numerocasa ||' CODIGO POSTAL '||  dr.codigo_postal ))
        end
      from socios_direcciones dr
      where dr.codigo_socio = s.codigo_socio
      and substr(dr.mcli_lugar_dir,1,2) <> '01'
      and  substr(to_number(dr.mcli_lugar_dir),1,length((select max(pais)
                                                        from socios_paises_r_fiscal r
                                                        where r.codigo_socio = dr.codigo_socio)))

      in
       (
        select max(pais) from socios_paises_r_fiscal r
        where r.codigo_socio = dr.codigo_socio
       )
       and rownum = 1
       )ADDRESSFREE12,-------CONSIDERE LA DIRECCION DE RESIDENCIA FISCAL-----

      TO_CHAR(nat.sing_fecnaci,'YYYY-MM-DD')birthDate,
       case when s.sing_tipopersona = 1 then
      case when
        substr(nat.sing_lugnaci,1,2)= '01'
      then 'EC'
      else
        (select  substr(nacionalidad,1,2) from temp_sifv_pais sf
         where sf.codigo_pais= nat.sing_lugnaci)
       end
      end countryCode13,
      trim(to_char(saldo_total ,'999999990.99'))Accountbalance,

      'USD' currCode,
      'CRS502' Type,
       trim(to_char(nvl(provision_acumulada  ,0),'999999990.99'))paymentAmnt,
      'USD' currCode14,
      null countryofbirth,
      s.codigo_socio

      from
       socios s,
        socios_solisoc_datos_generales g,
        socios_solisoc_pers_natural nat,
        capta_saldos_diarios_cuentas c
      where trunc(fecha)=  Pd_fechaFinal
      and  nat.codigo_socio = s.codigo_socio
      and g.codigo_socio = s.codigo_socio
       and s.codigo_socio = c.codigo_socio
      and trunc(g.sing_fecsoli) >= Pd_fechaInicial
      and trunc(g.sing_fecsoli) <= Pd_fechaFinal
      and codigo_estado <> 2
      and codigo_producto <> 2
      and g.codigo_socio in (
           ( SELECT r.codigo_socio
             FROM SOCIOS_PAISES_R_FISCAL r
             where r.pais<> '1'
             and r.codigo_socio
             in( select f.codigo_socio
                 from  SOCIOS_RESIDENCIA_FISCAL f
                 where pregunta2='S'
               )
             union
             select f.codigo_socio
             from  SOCIOS_RESIDENCIA_FISCAL f
             where pregunta1='S'--considere estados unidos
              and f.respuesta1 is not null
           )
         )
         union

       --------AGRE 18/05/

      select
      'OECD1' DOCTYPEINDIC2,
      NULL DOCREFID3,
      to_char(b.codigo_plazo)  accountnumber,
      'OECD602' ACCTNUMBERTYPE,
      decode(1,'2','true','false')CLOSEDACCOUNT,
      case when g.sing_fecsoli < TO_DATE('01/10/2019','dd/mm/yyyy') then--fecha figa
      'true'
      else
      'false'
      end PREEXISTINGACCOUNT, --
     -- decode(codigo_estado,'1','true','false')DORMANTACCOUNT,
     decode(1,'1','true','false')DORMANTACCOUNT,

      case when
         ( select count(*)
           from SOCIOS_RESIDENCIA_FISCAL f
           where f.codigo_socio = s.codigo_socio
           and f.pregunta1 = 'S'
          ) > 0 then
     'US' -- por defecto cuando la pregunta1 es 'S' colocar USA
     else

      (select substr(sf.nacionalidad,1,2) from temp_sifv_pais sf
      where sf.codigo_pais = (
      select max(pais) from socios_paises_r_fiscal r
      where r.codigo_socio = s.codigo_socio
      )
      ) end RESCOUNTRYCODE, --pais reside --SE DEBE EXCLUIR EC

--      s.mcli_numero_id as TIN ,
      nvl( ( select f.respuesta1
      from  SOCIOS_RESIDENCIA_FISCAL f
      where pregunta1='S'
      and f.codigo_Socio= s.codigo_socio),(SELECT max(r.id_fiscal)
      FROM SOCIOS_PAISES_R_FISCAL r
      where r.pais<> '1'
      and r.codigo_socio=s.codigo_socio
       ))as TIN ,
      'EC' ISSUEDBY5, -- ISSUEDBY5
      case when s.codigo_identificacion = 'C' then 'CDI'
      when s.codigo_identificacion = 'P' then 'PAS'
      else 'OTH'
      END INType6, --INType6
      'OECD202' nameType7, --nameType7
      case when s.SING_TIPOPERSONA = 1 then
      case when INSTR(TRIM(s.mcli_nombres),' ', 1, 1) =0 then
      trim(s.mcli_nombres)
      else substr(TRIM(s.mcli_nombres),1,INSTR(trim(s.mcli_nombres),' '))end
      else s.mcli_razon_social
      end  FirtsName,
      'Nombre' xnlNameType,
      case when s.sing_tipopersona = 1 then
      TRIM(substr(TRIM(s.mcli_nombres),length((substr(TRIM(s.mcli_nombres),1,INSTR(trim(s.mcli_nombres),' ')))),length(trim(s.mcli_nombres))))
      else null
      end MIDDLENAME,
      'Segundo Nombre' xnlNameType8,--xnlNameType8
      s.mcli_apellido_pat ||' ' ||s.mcli_apellido_mat lastname,
      'Apellido' xnlNameType9,--xnlNameType8
      'OECD301' legalAddressType10,
     /* case when
         ( select count(*)
           from SOCIOS_RESIDENCIA_FISCAL f
           where f.codigo_socio = s.codigo_socio
           and f.pregunta1 = 'S'
          ) > 0 then
     'US' -- por defecto cuando la pregunta1 es 'S' colocar USA
     else
    */  (
      select
        ( select  substr(sf.nacionalidad,1,2)
            from temp_sifv_pais sf
            where sf.codigo_pais =
                            substr(to_number(dr.mcli_lugar_dir),1,length((select max(pais)
                                                                          from socios_paises_r_fiscal r
                                                                         where r.codigo_socio = dr.codigo_socio))
                                  )
        )
      from socios_direcciones dr
      where dr.codigo_socio = s.codigo_socio
      and substr(dr.mcli_lugar_dir,1,2) <> '01'
      and  substr(to_number(dr.mcli_lugar_dir),1,length((select max(pais)
                                                        from socios_paises_r_fiscal r
                                                        where r.codigo_socio = dr.codigo_socio)))

      in
       (
        select max(pais) from socios_paises_r_fiscal r
        where r.codigo_socio = dr.codigo_socio
       )
       and rownum = 1
       )countryCode11,---CODIGO PAIS DE RESIDENCIA---------------

      (
      select
        case when dr.codigo_postal is  null or dr.codigo_postal = '.' then
         case when length(dr.mcli_sector||mcli_calle_prin|| dr.mcli_calle_secu||dr.mcli_numerocasa) < 6 then
          ---
            (
            select
              ( select  substr(sf.nacionalidad,1,2)
                  from temp_sifv_pais sf
                  where sf.codigo_pais =
                                  substr(to_number(dr.mcli_lugar_dir),1,length((select max(pais)
                                                                                from socios_paises_r_fiscal r
                                                                               where r.codigo_socio = dr.codigo_socio))
                                        )
              )
            from socios_direcciones dr
            where dr.codigo_socio = s.codigo_socio
            and substr(dr.mcli_lugar_dir,1,2) <> '01'
            and  substr(to_number(dr.mcli_lugar_dir),1,length((select max(pais)
                                                              from socios_paises_r_fiscal r
                                                              where r.codigo_socio = dr.codigo_socio)))

            in
             (
              select max(pais) from socios_paises_r_fiscal r
              where r.codigo_socio = dr.codigo_socio
             )
             and rownum = 1
             )
          ----
         else
          UPPER(trim(dr.mcli_sector||' '||mcli_calle_prin||' '|| dr.mcli_calle_secu ||' '||dr.mcli_numerocasa))
         end
        else
        UPPER(trim(dr.mcli_sector||' '||mcli_calle_prin||' '|| dr.mcli_calle_secu ||' '||dr.mcli_numerocasa ||' CODIGO POSTAL '||  dr.codigo_postal ))
        end
      from socios_direcciones dr
      where dr.codigo_socio = s.codigo_socio
      and substr(dr.mcli_lugar_dir,1,2) <> '01'
      and  substr(to_number(dr.mcli_lugar_dir),1,length((select max(pais)
                                                        from socios_paises_r_fiscal r
                                                        where r.codigo_socio = dr.codigo_socio)))

      in
       (
        select max(pais) from socios_paises_r_fiscal r
        where r.codigo_socio = dr.codigo_socio
       )
       and rownum = 1
       )ADDRESSFREE12,-------CONSIDERE LA DIRECCION DE RESIDENCIA FISCAL-----

      TO_CHAR(nat.sing_fecnaci,'YYYY-MM-DD')birthDate,
       case when s.sing_tipopersona = 1 then
      case when
        substr(nat.sing_lugnaci,1,2)= '01'
      then 'EC'
      else
        (select  substr(nacionalidad,1,2) from temp_sifv_pais sf
         where sf.codigo_pais= nat.sing_lugnaci)
       end
      end countryCode13,
       trim(to_char(b.capital,'999999990.99'))

  /*    trim(to_char(saldo_total +
              nvl((SELECT sum(b.capital) from capta_certificados_deposito cc
                where b.codigo_socio=s.codigo_socio
                and (TRUNC(FECHA_VENCIMIENTO)- Pd_fechaFinal) >0
                and trunc(fecha_captacion)<=   Pd_fechaFinal
                and estado<>'A'
                and cc.codigo_plazo = b.codigo_plazo
                ),0),'999999990.99'
       ))*/   Accountbalance,

      'USD' currCode,
      'CRS502' Type,

       trim(to_char(nvl((
        SELECT
          sum(provision_diario)
         from CAPTA_PROVISION_DET_CERTDEP
         where codigo_plazo=b.codigo_plazo
         and TRUNC(FECHA_PROVISION)<=Pd_fechaFinal
          and TRUNC(fecha_provision) >
          nvl((select TRUNC(max(fecha_pago))
               from caja_registra_pago_interes where codigo_plazo=b.codigo_plazo
                and trunc(fecha_pago)<=Pd_fechaFinal
                and codigo_empresa=b.codigo_empresa
                ),to_date('01/01/1900','dd/mm/yyyy')
              )
       ),0),'999999990.99'))paymentAmnt,

      'USD' currCode14,
      null countryofbirth,
      s.codigo_socio

      from
       socios s,
        socios_solisoc_datos_generales g,
        socios_solisoc_pers_natural nat,
       -- capta_saldos_diarios_cuentas
       capta_certificados_deposito b
      where  nat.codigo_socio = s.codigo_socio
      and g.codigo_socio = s.codigo_socio
      and b.codigo_socio = nat.codigo_socio
      and (TRUNC(FECHA_VENCIMIENTO)-Pd_fechaFinal) >0
      and trunc(fecha_captacion)<=Pd_fechaFinal
      and estado<>'A'
       and g.codigo_socio in (
           ( SELECT r.codigo_socio
             FROM SOCIOS_PAISES_R_FISCAL r
             where r.pais<> '1'
             and r.codigo_socio
             in( select f.codigo_socio
                 from  SOCIOS_RESIDENCIA_FISCAL f
                 where pregunta2='S'
               )
             union
             select f.codigo_socio
             from  SOCIOS_RESIDENCIA_FISCAL f
             where pregunta1='S'--considere estados unidos
             and f.respuesta1 is not null
           )
         )
    )order by codigo_socio
   )LOOP

   ln_contAnexoDetalle := ln_contAnexoDetalle + 1;
     ----------

    insert into TEMP_CRS_DATOS_PERSONA_NATURAL
    values
       (C.DOCTYPEINDIC2,
        'EC'||to_char(Pd_fechaFinal,'yyyy')||'.'||
        (select sf.ruc from sifv_empresas sf where sf.codigo_empresa = 1)
        ||'.'||lpad(ln_contAnexoDetalle,9,0)/*DOCREFID3*/,
        C.ACCOUNTNUMBER,
        C.ACCTNUMBERTYPE,
        C.CLOSEDACCOUNT,
        C.PREEXISTINGACCOUNT,
        C.DORMANTACCOUNT,
        C.RESCOUNTRYCODE,
        C.TIN,
        C.ISSUEDBY5,
        C.INTYPE6,
        C.NAMETYPE7,
        C.FIRTSNAME,
        C.XNLNAMETYPE,
        C.MIDDLENAME,
        C.XNLNAMETYPE8,
        C.LASTNAME,
        C.XNLNAMETYPE9,
        C.LEGALADDRESSTYPE10,
        C.COUNTRYCODE11,
        C.ADDRESSFREE12,
        C.BIRTHDATE,
        C.COUNTRYCODE13,
        C.ACCOUNTBALANCE,
        C.CURRCODE,
        C.TYPE,
        C.PAYMENTAMNT,
        C.CURRCODE14,
        c.countryofbirth,
        c.codigo_socio,
       -- null--'true'
        case when UPPER(C.PREEXISTINGACCOUNT) ='TRUE' then
          'true'
         else
          'false'
        end
        );

/*
        if c.COUNTRYCODE11 is null then
         pv_mensaje:= 'No existe datos de la direccion del socio '|| c.codigo_socio ;
        end if;

       if c.LASTNAME is null then
         pv_mensaje:= 'No existe datos del segundo Apellido del socio '|| c.codigo_socio ;
        end if;*/
   END LOOP;
 ---direccion estados unidos

 UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL S
   SET ADDRESSFREE12 =
   trim(TRANSLATE((
   select case when dr.codigo_postal is  null then
      UPPER(trim(dr.mcli_sector||' '||mcli_calle_prin||' '|| dr.mcli_calle_secu ||' '||dr.mcli_numerocasa))
      else
      UPPER(trim(dr.mcli_sector||' '||mcli_calle_prin||' '|| dr.mcli_calle_secu ||' '||dr.mcli_numerocasa ||' CODIGO POSTAL '||  dr.codigo_postal ))
      end
      from socios_direcciones dr
      where dr.fecha_ingreso = ( select max(fecha_ingreso)
                                          from socios_direcciones  d
                                          where d.codigo_socio = dr.codigo_socio
                                          and substr(mcli_lugar_dir,1,2) = '04' --considere estados unidos
                                          and d.codigo_socio in(
                                           select f.codigo_socio
                                           from  SOCIOS_RESIDENCIA_FISCAL f
                                           where pregunta1='S'
                                        )--considere estados unidos
                                  )
      and dr.codigo_socio = s.codigo_socio
      and substr(dr.mcli_lugar_dir,1,2) ='04'  
      and rownum  =1
    ),'?????????????????????????????????????????????????.-\/.,?&%$@#&???;:_[]()+*''',
                                                 'aeiouaeiouaoaeiooaeioucnAEIOUAEIOUAOAEIOOAEIOUCNN '))
   WHERE  ADDRESSFREE12 IS NULL;
  ---fin residencia estados unidos

   -----
   UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL S
   SET ADDRESSFREE12 =
   trim(TRANSLATE((
   select case when dr.codigo_postal is  null then
      UPPER(trim(dr.mcli_sector||' '||mcli_calle_prin||' '|| dr.mcli_calle_secu ||' '||dr.mcli_numerocasa))
      else
      UPPER(trim(dr.mcli_sector||' '||mcli_calle_prin||' '|| dr.mcli_calle_secu ||' '||dr.mcli_numerocasa ||' CODIGO POSTAL '||  dr.codigo_postal ))
      end
      from socios_direcciones dr
      where (dr.fecha_ingreso) = ( select max(fecha_ingreso)
                                          from socios_direcciones  d
                                          where d.codigo_socio = dr.codigo_socio
                                          and substr(d.mcli_lugar_dir,1,2) ='01' -- considere ecuador
                                       )
      and dr.codigo_socio = s.codigo_socio
      and substr(dr.mcli_lugar_dir,1,2) = '01' -- considere ecuador
       and rownum  =1
    ),'?????????????????????????????????????????????????.-\/.,?&%$@#&???;:_[]()+*''',
                                                 'aeiouaeiouaoaeiooaeioucnAEIOUAEIOUAOAEIOOAEIOUCNN '))
   WHERE  ADDRESSFREE12 IS NULL;

   -----



   UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL S
   SET S.COUNTRYCODE11 =
    (select substr(sf.nacionalidad,1,2) from sifv_pais sf
       where sf.codigo_pais =
       (select  substr(max(mcli_lugar_dir),1,2)
        from socios_direcciones dr
        where dr.fecha_ingreso =
                       ( select max(fecha_ingreso)
                          from socios_direcciones  d
                          where d.codigo_socio = dr.codigo_socio
                          and substr(mcli_lugar_dir,1,2) = '04'
                          and d.codigo_socio in(
                               select f.codigo_socio
                                from  SOCIOS_RESIDENCIA_FISCAL f
                                where pregunta1='S'
                       )
                       )
        and dr.codigo_socio = s.codigo_socio
        and substr(mcli_lugar_dir,1,2) = '04'
        and rownum =1
        )
      )
    WHERE S.COUNTRYCODE11 IS NULL;


   -----


   UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL S
   SET S.COUNTRYCODE11 =
    (select substr(sf.nacionalidad,1,2) from sifv_pais sf
       where sf.codigo_pais =
        (select max(case when substr(dr.mcli_lugar_dir,1,2) = 01 then 1
                            else to_number(dr.mcli_lugar_dir) end
                    )
        from socios_direcciones dr
        where (dr.fecha_ingreso) =
                       ( select max(fecha_ingreso)
                          from socios_direcciones  d
                          where d.codigo_socio = dr.codigo_socio
                           and substr(d.mcli_lugar_dir,1,2) = '01'
                         )
        and dr.codigo_socio = s.codigo_socio
        and substr(dr.mcli_lugar_dir,1,2) = '01'
        )
      )
    WHERE S.COUNTRYCODE11 IS NULL;

   UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL S
   SET ADDRESSFREE12 = 
       (select  g.sing_calle_prin||' ' ||g.sing_calle_secu||' ' ||g.sing_sector ||' ' ||g.sing_numerocasa
       from socios_solisoc_datos_generales  g where g.codigo_socio = s.codigo_socio )
    WHERE S.ADDRESSFREE12 IS NULL;
    
   UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL S
   SET COUNTRYCODE11 = 
       case
       when (select count(*)  --g.sing_calle_prin||' ' ||g.sing_calle_secu||' ' ||g.sing_sector ||' ' ||g.sing_numerocasa
        from socios_solisoc_datos_generales  g where g.codigo_socio = s.codigo_socio 
       and  substr(g.sing_lugdir,1,2) ='01'
       )>0 then   'EC' end
    WHERE S.COUNTRYCODE11 IS NULL;
    
    

    UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL A
    SET A.ADDRESSFREE12  = REPLACE (A.ADDRESSFREE12,'/',NULL);

    UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL A
    SET A.ADDRESSFREE12  = REPLACE (A.ADDRESSFREE12,'.',NULL);

    UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL A
    SET A.ADDRESSFREE12  = REPLACE (A.ADDRESSFREE12,'0',NULL);

    UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL A
    SET A.ADDRESSFREE12  = TRIM(REPLACE (A.ADDRESSFREE12,'0',NULL));
    
    UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL A
    SET A.Lastname  = TRIM(REPLACE (A.Lastname,'.',NULL));

    UPDATE  TEMP_CRS_DATOS_PERSONA_NATURAL SET COUNTRYCODE13='SE'
    WHERE COUNTRYCODE11 ='SW';

    UPDATE  TEMP_CRS_DATOS_PERSONA_NATURAL SET COUNTRYCODE13='SE'
    WHERE COUNTRYCODE13 ='SW';

    insert into SRI_HISTORICO_CRS701
   SELECT CRS.*,SYSDATE ,Pn_codigoUsuario,'N',Pd_fechaInicial, Pd_fechaFinal
   FROM TEMP_CRS_DATOS_PERSONA_NATURAL CRS;

   insert into SRI_HISTORICO_CRS_DATOS
   SELECT CRS.*,SYSDATE ,Pn_codigoUsuario,'N',Pd_fechaInicial, Pd_fechaFinal
   FROM TEMP_CRS_DATOS_COOPERATIVA CRS;

   --TEMP_CRS_DATOS_COOPERATIVA

  END IF;-- HASTA AQUI CRS701

/*  UPDATE TEMP_CRS_DATOS_PERSONA_NATURAL T
   SET ADDRESSFREE12 =
   (
    SELECT MAX(ADDRESSFREE12) FROM SRI_HISTORICO_CRS701 SR
    WHERE SR.FECHA_GENERA  IN(
          SELECT  MAX(SH.FECHA_GENERA) FROM SRI_HISTORICO_CRS701 SH
          WHERE SH.CODIGO_SOCIO  = T.CODIGO_SOCIO
          AND  ADDRESSFREE12 IS NOT NULL
          )
     AND  ADDRESSFREE12 IS NOT NULL
     AND SR.CODIGO_SOCIO = T.CODIGO_SOCIO

   )
    WHERE T.CODIGO_SOCIO  IN(
          SELECT N.CODIGO_SOCIO FROM TEMP_CRS_DATOS_PERSONA_NATURAL N
          WHERE N.ADDRESSFREE12 IS NULL
          );*/


 /*   INSERT INTO SOCIOS_DIRECCIONES
    SELECT 1,CODIGO_SOCIO,G.SING_LUGDIR,G.SING_CALLE_PRIN,G.SING_CALLE_SECU,G.SING_NUMEROCASA, G.SING_SECTOR, G.SING_TELEFONOS, G.SING_TIPO_RESID,
    G.SING_FECHA_HORA_SIS ,10 ,'A',G.SING_TELEFONO_CELULAR , G.TIPO_SECTOR ,

    (SELECT COUNT(D.CODIGO_SOCIO) FROM SOCIOS_DIRECCIONES D
    WHERE D.CODIGO_SOCIO = G.CODIGO_SOCIO )+1,NULL,NULL,NULL,'N',593

    FROM SOCIOS_SOLISOC_DATOS_GENERALES G
    WHERE CODIGO_SOCIO IN (SELECT N.CODIGO_SOCIO FROM  TEMP_CRS_DATOS_PERSONA_NATURAL N
    WHERE N.ADDRESSFREE12 IS NULL
    )*/
 COMMIT;
/*
EXCEPTION WHEN OTHERS THEN
   PV_ERROR:='Error General: ' || sqlerrm;
  rollback;*/
END;

  PROCEDURE P_C04(Pn_CodigoEmpresa   in  number,
                    Pd_fechaFinal        in  date,
                    Pv_Error             out varchar2)
  IS 
  BEGIN
  NULL;  
                  
  END; 
  
  --====================================================
  --====================================================
  
  PROCEDURE P_C05(Pn_CodigoEmpresa     in number,
                  Pd_fechaInicial    in  date,
                  Pd_fechaFinal        in  date,
                  Pv_Error             out varchar2)
  IS
  BEGIN
  /*
 DELETE FROM temp_c05;
  
 insert into temp_c05
 select tipoidentificacionsujeto,identificacionsujeto,numerotarjeta,marcatarjeta,clasetarjeta,
        fechaemision,fechavencimiento,numtarjetasadicionales ,
       (SELECT codigo_super FROM SIFV_SUCURSALES SF 
         WHERE SF.CODIGO_SUCURSAL IN(
         nvl((select f.codigo_sucursal from sifv_ventanillas_sucursales f 
             where f.codigo_ventanilla = tab.codigo_sucursal),tab.CODIGO_SUCURSAL)
         ))as oficinaconcesion, tipocredito,estadoregistro,totalingresossujeto,totalegresossujeto
 from( 
  select  tipoidentificacionsujeto, 
           identificacionsujeto, 
           numerotarjeta, 
           marcatarjeta, 
           clasetarjeta, 
           fechaemision, 
           fechavencimiento, 
           numtarjetasadicionales, 
           tipocredito, 
           estadoregistro, 
           NVL((select NVL(SUM(ig.VALOR),0) from socios_ingresos_egresos_cred ig
             where ig.codigo_socio in ( select s.codigo_socio from socios s
                                         where s.mcli_numero_id = c05.identificacionsujeto
                                       )
             and tipo ='I'
            ),0)as totalingresossujeto, 
            
            NVL((select NVL(SUM(ig.VALOR),0) from socios_ingresos_egresos_cred ig
             where ig.codigo_socio in ( select s.codigo_socio from socios s
                                         where s.mcli_numero_id = c05.identificacionsujeto
                                       )
             and tipo ='E'
             ),0)as  totalegresossujeto,
             ( select s.codigo_sucursal from socios s
                where s.mcli_numero_id = c05.identificacionsujeto
             ) AS CODIGO_SUCURSAL    
             
    from  temp_c05_tarjetas_credito c05
    where  c05.fecha_carga in
      (select max(t.fecha_carga) from temp_c05_tarjetas_credito t
        where t.fecha_carga <= Pd_fechaFinal
      )
   )tab;
   commit;
  */
	 commit;
	  
  EXCEPTION
  WHEN OTHERS THEN
    Pv_Error:= 'PK_ESTRUCTURAS_SEPS.P_C06 '||SQLERRM; 
    rollback; 
  
  END P_C05;
  --====================================================
  --====================================================
  
  PROCEDURE P_C06(Pn_CodigoEmpresa     in number,
                  Pd_fechaInicial    in  date,
                  Pd_fechaFinal        in  date,
                  Pv_Error             out varchar2)
  IS
  BEGIN
  
  DELETE FROM temp_c06;
  
  insert into temp_c06
  select tipoidentificacionsujeto, 
         identificacionsujeto, 
         numerotarjeta, 
         cupotarjeta, 
         capitalconsumo, 
         tasaefectivaanual, 
         estadooperacion, 
         formapago, 
         capitalvencer1_30, 
         capitalvencer31_90, 
         capitalvencer91_180, 
         capitalvencer181_360, 
         capitalvencermas360, 
         costooperativovencer, 
         valornodevintereses1_30, 
         valornodevintereses31_90, 
         valornodevintereses91_180,
         valornodevintereses181_360, 
         valornodevinteresesmas360, 
         capitalvencido1_30, 
         capitalvencido31_90, 
         capitalvencido91_180, 
         capitalvencido181_360, 
         capitalvencidomas360, 
         capitalvencido181_270, 
         capitalvencidomas270, 
         saldototal, 
         case when formacancelacion ='0' then null else formacancelacion end , 
         interesvencido1_30, 
         interesvencido31_60, 
         interesvencido61_90, 
         interesvencido91_180, 
         interesvencido181_270, 
         interesvencidomas270, 
         totalcostoopervencidos, 
         interessobremora, 
         valordemandajudicial, 
         carteracastigada, 
         objetofideicomiso, 
         origenoperacion, 
         tipooperacion
    from temp_c06_tarjetas_credito c06   
    where c06.fecha_carga in
      (select max(t.fecha_carga) from temp_c06_tarjetas_credito t
        where t.fecha_carga <= Pd_fechaFinal
      );
   commit;
  EXCEPTION
  WHEN OTHERS THEN
    Pv_Error:= 'PK_ESTRUCTURAS_SEPS.P_C06 '||SQLERRM;  
    rollback;
   END P_C06;
   
   --====================================================
  --====================================================
  
  PROCEDURE P_C07(Pn_CodigoEmpresa     in number,
                  Pd_fechaInicial    in  date,
                  Pd_fechaFinal        in  date,
                  Pv_Error             out varchar2)
  IS
  BEGIN
  /*
  DELETE FROM temp_c07;
  
  insert into temp_c07
  select  
      tipoIdentificacionSujeto,
      identificacionSujeto,
      numeroTarjeta,
      diasMorosidad,
      calificacion ,
      calificacionHomologada,
      provisionEspecifica,
      0 provisionConstituida,
      valorMinimoPagar,
      valorPagado 
    from temp_c07_tarjetas_credito   c07 
    where c07.fecha_carga in
      (select max(t.fecha_carga) from temp_c07_tarjetas_credito t
        where t.fecha_carga <= Pd_fechaFinal
      );
      */
  commit;
  
  EXCEPTION
  WHEN OTHERS THEN
    Pv_Error:= 'PK_ESTRUCTURAS_SEPS.P_C06 '||SQLERRM;
    rollback;  
   END P_C07;
                  
END PK_ESTRUCTURA_SEPS;
