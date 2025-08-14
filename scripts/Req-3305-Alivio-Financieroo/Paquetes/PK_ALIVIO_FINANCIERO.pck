create or replace package PK_ALIVIO_FINANCIERO is
TYPE ref_cursor IS REF CURSOR;

PROCEDURE P_TABLAS_ALIVIO_ELECTRICO ( Pn_numero_credito in number,
                                         Pn_NroCuotas      in number,
                                         Pn_codigo_usuario in number,
                                         pv_terminal       in varchar2,
                                         pv_genera         in varchar2, --'C'=consulta, 'G=Grabar'
                                         Pn_Nro_cuotas_dist   in number,
                                         Pv_Forma_ini_final   in varchar,
                                         Pv_error          out varchar,
                                         C_TABLA           out ref_cursor
                                       );
procedure P_PAGCRECONT_ALIVIO_PRIM(Pn_numero_credito in Number,Pv_CodigoError out Varchar2);


PROCEDURE P_PAGCRECONT_ALIVIO_SEG(Pn_Codigo_Empresa  in number,
                                   Pn_codigo_usuario  in number,
                                   Pn_numero_credito  in number,
                                   pv_error           out varchar2
                                    );


end PK_ALIVIO_FINANCIERO;
/
create or replace package body PK_ALIVIO_FINANCIERO is

  

PROCEDURE P_TABLAS_ALIVIO_ELECTRICO( Pn_numero_credito in number,
                                      Pn_NroCuotas      in number,
                                      Pn_codigo_usuario in number,
                                      pv_terminal       in varchar2,
                                      pv_genera         in varchar2, --'C'=consulta, 'G=Grabar' 
                                      Pn_Nro_cuotas_dist   in number,
                                      Pv_Forma_ini_final   in varchar,
                                     -- Pv_gracia_especial   in varchar,
                                      Pv_error          out varchar,
                                      C_TABLA           out ref_cursor
                                   )

is
    ld_fecha_prim_cuota     date:=null;
    ln_primera_cuota        number:=0;
    ln_existe               number:=0;
    lv_estado               varchar2(1):=null;
    lv_calificacion         varchar2(10):=null;
    lv_dia_fecha            varchar2(20):=null;
    ld_fecha_nueva          date:=null;
    ld_fecha_pago           date:=null;
    ln_meses                number:=0;
    ln_ult_cuota_pagada     number:=0;
    ld_fecha_pagar          date;
    ln_codigo_producto      number:=0;
    lv_primera_vez          varchar2(1);
    ld_fecini_nueva         date;
    ln_tasa_interes         number:=0;
    ln_dias                 number:=0;
    ln_interes              number:=0;
    ln_interes_pagado       number:=0;
    ln_rubros_pagados       number:=0;
    ln_capital_pagado       number:=0;
    ld_fec_original_cuota   date:=null;
    ln_interes_menos_pagos  number:=0;
    ln_dias_int_a_la_fecha  number:=0;
    ln_interes_a_la_fecha   number:=0;
    lv_estado_actual        varchar2(1):=null;
    ld_fecha_credito        date:=null;
    ld_fechaintcal          date:=null;
    Pn_dias_gracia          NUMBER;
    Pn_valor_distribuye     number:=0;
    v_direccion_orden VARCHAR2(4);  
    ln_total_cuotas_distrib number:=0;
    ln_valor_distrib number:=0;
  --  Pn_num_cuotas_distrib   
    ln_interes_1 number :=0; 
    LN_ORDENCAL  NUMBER :=0;
    --LN_EXISTE    NUMBER :=0;
    v_secuencia NUMBER := 0;
    LN_CODIGO_GRUPO NUMBER := 0;
    ln_transaccion NUMBER:= 0; 
    ln_concepto NUMBER:= 0;
    ln_moracal_var number := 0;  
    ln_moracal_pag number := 0;
    ln_rubros_cal  number := 0;
    Pv_gracia_especial varchar2(2):=null;
    PV_LICITUD    varchar2(2):=null;
    numeroTRX   number := 0;
    Pn_SecuenciaPago number := 0;
    ln_coutas_pendientes number:= 0;
    LN_INTERES_P1        number:= 0;
    LN_INTERES_P2        number:= 0;
    LN_INTERES_S3        number:= 0;
    ln_Nro_cuotas_dist   number:=12;
    lv_Forma_ini_final   varchar(2):= 'I';
    pn_dias_mora         number:=0;
    
begin
  
    EXECUTE IMMEDIATE 'alter session set nls_date_format="dd/mm/yyyy hh24:mi:ss"';    
    
    IF pv_genera ='I' THEN
      OPEN  C_TABLA FOR
          select    
            P.FECHA_REPROGRAMA,
            P.numero_credito,
            codigo_empresa,
            ordencal,
            fecinical,
            fecfincal,
            saldocal,
            capitalcal,
            round(interescal,2) as interescal,
            diasintcal,
            fechaintcal,
            moracal,
            diasmoracal,
            fechamoracal,
            rubroscal,
            totalcal,
            estadocal,
            estado,
            gestion_cobro,
            interes_1,
            A.CUOTAS_DIFIERE
          from CRED_TABLA_REPROGRAMA P, CRED_CREDITOS_ALIVIO A
          where P.numero_credito = Pn_Numero_Credito
          AND P.NUMERO_CREDITO = A.NUMERO_CREDITO
          AND NUM_ACTUALIZA = 99
          AND estadocal ='P'
        order by ordencal;       
        return;
    END IF;
    
       select COUNT (NUMERO_CREDITO) into ln_existe
     from ( 
        select numero_credito,
            (select calificacion
             from cred_calificacion_cartera cal
             where cal.codigo_grupo = case when c.codigo_grupo IN(21,22,23,24) then c.codigo_grupo - 20
                                           when c.codigo_grupo IN(41,42,43,44) then c.codigo_grupo - 40
                                      else  c.codigo_grupo
                                      end
             and cal.fecha_inicio in 
             (select max(fecha_inicio) from cred_calificacion_cartera ca
                where ca.codigo_grupo = 
                case when c.codigo_grupo IN(21,22,23,24) then c.codigo_grupo - 20
                     when c.codigo_grupo IN(41,42,43,44) then c.codigo_grupo - 40
                else  c.codigo_grupo
                end
                and nvl((select max(v.diasmoracal) from cred_tabla_amortiza_variable v
                         where v.numero_credito = c.numero_credito
                         and v.estadocal ='P'
                         ),0)
                BETWEEN ca.dias_min AND ca.dias_max and ca.fecha_inicio <= TRUNC(CURRENT_DATE)
             )
             and   nvl((select max(v.diasmoracal) from cred_tabla_amortiza_variable v
                        where v.numero_credito = c.numero_credito
                        and v.estadocal ='P'
                       ),0)
            between dias_min and dias_max
           ) as CALIFICACION_PROPIA--,
    from cred_creditos c
      where estado_cred  = 'L'          
      and numero_Credito = Pn_numero_credito
    ) WHERE  CALIFICACION_PROPIA NOT IN ('A1','A2','A3'); 
  
   if ln_existe>0 then
      Pv_error:='No se puede diferir el credito debe tener calificacion maximo A3...';
       return;
    end if;
  
    
    --
    
    SELECT TASA_INTERES INTO ln_tasa_interes
    from cred_creditos c
    where estado_cred  = 'L'          
    and numero_Credito = Pn_numero_credito;
      
    
    delete from CRED_TABLA_REPROGRAMA_TEMP
    WHERE NUMERO_CREDITO=Pn_Numero_Credito
    and num_actualiza=99;
    
    SELECT 
     CASE 
       WHEN Pn_NroCuotas = 1 THEN 30
       WHEN Pn_NroCuotas = 2 THEN 60
       WHEN Pn_NroCuotas = 3 THEN 90
      ELSE 90
     END INTO Pn_dias_gracia
     FROM DUAL;

    --verifica si el crédito está realizado contra poliza.
    select count(*)
    into ln_existe
    from cred_garantias_polizas
    where numero_credito=Pn_Numero_Credito;

    if ln_existe>0 then
       Pv_error:='El credito tiene una poliza atada al credito...';
       return;
    end if;
    -----

    --verifica si el credito ya está reprogramado
    select count(*)
    into ln_existe
    from CRED_TABLA_REPROGRAMA
    where numero_credito=Pn_Numero_Credito
    AND NUM_ACTUALIZA=99;

    if ln_existe>0 then
       Pv_error:='El credito ya aplico el diferimiento...';
       return;
    end if;
    
    select count(v.numero_credito) into ln_coutas_pendientes
    from cred_tabla_amortiza_variable v
    where v.numero_credito= Pn_Numero_Credito
    and v.estadocal ='P';
    
    IF nvl(ln_coutas_pendientes,0) < 12 THEN
     Ln_Nro_cuotas_dist:=ln_coutas_pendientes;
    END IF;
    
    if  nvl(Ln_Nro_cuotas_dist,0) > ln_coutas_pendientes then
       Pv_error:='Las cuotas que va distribuir supera el nro de cuotas pendientes...';
       return;
    end if;  
 
    --extrae la primera cuota pendiente del crédito para verificar que no este vencido.
    select trunc(fecfincal), ordencal, estado
    into ld_fecha_prim_cuota, ln_primera_cuota, lv_estado
    from CRED_TABLA_AMORTIZA_VARIABLE t WHERE NUMERO_CREDITO=Pn_Numero_Credito
    and ordencal=(select min(ordencal) from CRED_TABLA_AMORTIZA_VARIABLE
    WHERE NUMERO_CREDITO=t.numero_credito and estadocal='P')
    and estadocal='P';
/*
    --calificacion a1 29/02/2020 --
    if trunc(ld_fecha_prim_cuota) < to_date('10/02/2020','dd/mm/yyyy')  then  --16/03/2020
       return;
    end if;
*/
    --vefifica que la primera cuota no se encuentre vencida
      INSERT INTO  CRED_TABLA_REPROGRAMA_TEMP
      SELECT 
        NUMERO_CREDITO, 
        CODIGO_EMPRESA, 
        ORDENCAL, 
        FECINICAL, 
        FECFINCAL, 
        SALDOCAL, 
        CAPITALCAL, 
        0,
        DIASINTCAL, 
        FECHAINTCAL, 
        MORACAL, 
        DIASMORACAL,
        FECHAMORACAL, 
        0 RUBROSCAL, 
        TOTALCAL, 
        ESTADOCAL, 
        ESTADO, 
        GESTION_COBRO, 
        0 INTERES_1,
        CURRENT_DATE fecha_reprograma,
        null fecha_nueva_pago,
        null fecha_inicial_nueva,
        null dias_nuevo,
        null interes,-- interes_nuevo,
        0 interes_pagado,
        0 rubros_pagados,
        0 capital_pagado,
        null ld_fec_ori_cuota,
        0 interes_a_la_fecha,
        null dias_int_a_la_fecha,
        0 interes_menos_pagos,
        0 dias_adicional_interes,
        0 interes_adi_a_la_fecha,0 ineres_recalcula,0 interes_act_tabla,
        CURRENT_DATE,0 interes_grabado_en_tabla,
        null estado_actual,
        'S' actualiza,
        0 inters_agregado,
        Pn_codigo_usuario, 
        pv_terminal,
        null interes_1, 
        null rubroscal, 
        null saldocal, 
        null capitalcal, 
        0 mora_nuevo, 
        0 gestion_cobro_nuevo, 
        99 num_actualiza
       FROM  CRED_TABLA_AMORTIZA_VARIABLE t
       WHERE T.NUMERO_CREDITO =Pn_numero_credito
       AND T.ESTADOCAL ='P';
   

    lv_primera_vez:='S';

    for CRED in (select *
              from cred_tabla_amortiza_variable
              where numero_credito=Pn_Numero_Credito
              and estadocal='P'
              ORDER BY ordencal
    ) loop
          if Pn_dias_gracia=30 then
             ln_meses:=1;
          end if;

          if Pn_dias_gracia=60 then
             ln_meses:=2;
          end if;

          if Pn_dias_gracia=90 then
             ln_meses:=3;
          end if;

          if lv_primera_vez='S' then
             ld_fecini_nueva:=cred.fecfincal;
          end if;

          ld_fecha_pago:=ADD_MONTHS(cred.fecfincal, ln_meses);
          --ld_fecha_pago:=to_date(lv_dia_fecha||'/' || to_char(ld_fecha_nueva,'mm/yyyy'),'dd/mm/yyyy');
         
          if ld_fecha_pago is null or ld_fecini_nueva is null then
             Pv_error:='No se puede ingresar fechas con valor null';
             return;
          end if;

          --suma el valores pagados de la cuota
          select nvl(sum(interes),0), nvl(sum(rubros),0), nvl(sum(capital),0)
          into ln_interes_pagado, ln_rubros_pagados, ln_capital_pagado
          from cred_detalle_pagos_credito
          where numero_credito=cred.numero_credito
          and orden=cred.ordencal;
  
          UPDATE CRED_TABLA_REPROGRAMA P
          set FECHA_REPROGRAMA=CURRENT_DATE,
          FECHA_NUEVA_PAGO=ld_fecha_pago,
          FECHA_INICIAL_NUEVA=ld_fecini_nueva,
          dias_nuevo=ln_dias,
          interes_nuevo=ln_interes,
          interes_pagado=ln_interes_pagado,
          rubros_pagados=ln_rubros_pagados,
          capital_pagado=ln_capital_pagado,
          fecha_original_cuota=ld_fec_original_cuota,
          interes_a_la_fecha=ln_interes_a_la_fecha,
          dias_int_a_la_fecha=ln_dias_int_a_la_fecha,
          interes_menos_pagos=ln_interes_menos_pagos
          where numero_credito=cred.numero_credito
          and ordencal=cred.ordencal
          and estadocal='P'
          and P.NUM_ACTUALIZA=99;

          --modifica la tabla de amortización.
          if ln_dias_int_a_la_fecha=0 then
             ld_fechaintcal:=null;
          else
             ld_fechaintcal:=trunc(CURRENT_DATE);
          end if;
        
          update CRED_TABLA_REPROGRAMA_TEMP t
          set fecinical=ld_fecini_nueva,
              fecfincal=ld_fecha_pago,
              diasintcal= ln_dias_int_a_la_fecha,
              fechaintcal=ld_fechaintcal,
              diasmoracal=0,
              moracal=0,
              fechamoracal=null,
              gestion_cobro=0,
              estado='I'
          where numero_credito=cred.numero_credito
                and ordencal=cred.ordencal
                and estadocal='P'
                and num_actualiza=99;
                
          lv_primera_vez:='N';
          ld_fecini_nueva:=ld_fecha_pago;
          
    end loop;
   
    
      SELECT 
      ROUND(V.SALDOCAL* C.TASA_INTERES /100 *( T.FECFINCAL  -V.FECFINCAL )/360,2)   
      -
      NVL((SELECT SUM(PAG.INTERES) FROM CRED_DETALLE_PAGOS_CREDITO PAG
       WHERE PAG.NUMERO_CREDITO = C.NUMERO_CREDITO
       AND PAG.ORDEN > T.ORDENCAL
      ),0) INTO Pn_valor_distribuye
      FROM CRED_TABLA_REPROGRAMA_TEMP T, CRED_TABLA_AMORTIZA_VARIABLE V, CRED_CREDITOS C
      WHERE T.NUMERO_cREDITO =Pn_Numero_Credito
          AND T.NUMERO_CREDITO = V.NUMERO_CREDITO
          AND C.NUMERO_CREDITO = V.NUMERO_CREDITO
          AND V.ESTADOCAL='P'
          AND V.ORDENCAL = T.ORDENCAL
      AND V.ORDENCAL IN (
        SELECT MIN(ORDENCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE
        WHERE NUMERO_cREDITO =Pn_Numero_Credito--6465
        AND ESTADOCAL = 'P'
        )AND T.NUM_ACTUALIZA =99;
    
      IF Pv_Forma_ini_final = 'I' THEN
       if (Pn_valor_distribuye > 0 and ln_Nro_cuotas_dist > 0) then
          ln_total_cuotas_distrib:=0;
          for tabla in (select *
                       from CRED_TABLA_REPROGRAMA_TEMP
                       WHERE CODIGO_USUARIO_REPROG = Pn_Codigo_Usuario
                       AND  NUMERO_CREDITO = Pn_Numero_Credito
                       AND NUM_ACTUALIZA =99
                       ORDER BY ORDENCAL ASC
                    ) loop
               --actualiza el interes por pagar.
                   ln_valor_distrib:=round(Pn_valor_distribuye/ln_Nro_cuotas_dist,2);
                   if ln_total_cuotas_distrib < ln_Nro_cuotas_dist then
                       ln_total_cuotas_distrib:=ln_total_cuotas_distrib+1;
                       update CRED_TABLA_REPROGRAMA_TEMP T
                       set   interes_1 = ln_valor_distrib
                       WHERE T.CODIGO_USUARIO_REPROG = Pn_Codigo_Usuario
                       AND  T.NUMERO_CREDITO = TABLA.NUMERO_CREDITO
                       AND  T.ORDENCAL = TABLA.ORDENCAL
                       AND  T.NUM_ACTUALIZA =99;
                   end if;
          end loop;
      end if;
     ELSE 
       
      if (Pn_valor_distribuye > 0 and ln_Nro_cuotas_dist > 0) then
          ln_total_cuotas_distrib:=0;
          for tabla in (select *
                       from CRED_TABLA_REPROGRAMA_TEMP
                       WHERE CODIGO_USUARIO_REPROG = Pn_Codigo_Usuario
                       AND  NUMERO_CREDITO = Pn_Numero_Credito
                       AND NUM_ACTUALIZA =99
                       ORDER BY ORDENCAL DESC
                    ) loop
               --actualiza el interes por pagar.
                   ln_valor_distrib:=round(Pn_valor_distribuye/ln_Nro_cuotas_dist,2);
                   if ln_total_cuotas_distrib < ln_Nro_cuotas_dist then
                       ln_total_cuotas_distrib:=ln_total_cuotas_distrib+1;
                       update CRED_TABLA_REPROGRAMA_TEMP T
                       set interes_1 = ln_valor_distrib
                       WHERE T.CODIGO_USUARIO_REPROG = Pn_Codigo_Usuario
                       AND  T.NUMERO_CREDITO = TABLA.NUMERO_CREDITO
                       AND  T.ORDENCAL = TABLA.ORDENCAL
                       AND T.NUM_ACTUALIZA =99;
                   end if;
          end loop;
      end if;
     END IF;
      
   --   
    select sum(interes_1) ,
           MIN (CASE WHEN T.interes_1 >0 THEN T.ORDENCAL END) 
           into ln_interes_1, LN_ORDENCAL
    from CRED_TABLA_REPROGRAMA_TEMP t
    where t.CODIGO_USUARIO_REPROG = Pn_Codigo_Usuario
    AND  T.NUMERO_CREDITO = Pn_Numero_Credito
    AND T.NUM_ACTUALIZA =99;
                                 
    if (Pn_valor_distribuye <> ln_interes_1 AND NVL(ln_interes_1,0)>0  )then
     UPDATE CRED_TABLA_REPROGRAMA_TEMP t 
     SET T.INTERES_1 = T.INTERES_1 +((Pn_valor_distribuye )-ln_interes_1)
     WHERE T.CODIGO_USUARIO_REPROG = Pn_Codigo_Usuario
     AND T.ORDENCAL = NVL(LN_ORDENCAL,0) 
     AND  T.NUMERO_CREDITO = Pn_Numero_Credito
     AND T.NUM_ACTUALIZA =99;
    end if;

    update CRED_TABLA_REPROGRAMA_TEMP t 
    set t.interescal = round(t.saldocal
                             * (select c.tasa_interes from cred_creditos c
                                 where c.numero_credito = t.numero_credito
                                )/100/360 *(fecfincal-trunc(fecinical)),2)
    where numero_credito= Pn_Numero_Credito
    and t.ordencal not in (select min(t.ordencal) from CRED_TABLA_REPROGRAMA_TEMP t
                           where numero_credito = Pn_Numero_Credito
                          )
     AND T.NUM_ACTUALIZA =99;
                            
       
      update
      CRED_TABLA_REPROGRAMA_TEMP t set t.interescal=
       (select 
         ROUND(v.INTERESCAL
           + CASE WHEN v.FECHAINTCAL IS NOT NULL  AND (v.FECFINCAL - v.FECHAINTCAL) = 0 THEN 
            0 ELSE  
          ROUND((SALDOCAL *c.tasa_interes /100  * (TRUNC(v.FECFINCAL) - NVL(v.FECHAINTCAL,TRUNC(v.FECINICAL))) / 360),6) END ,2)
        from cred_tabla_amortiza_variable v, cred_creditos c
        where v.numero_credito = t.numero_credito
        and v.ordencal  = t.ordencal
        and c.numero_credito = v.numero_credito
        and v.estadocal ='P'
        ) 
      where numero_credito= Pn_Numero_Credito
      and t.ordencal  in (select min(tt.ordencal) from CRED_TABLA_REPROGRAMA_TEMP tt
                             where tt.numero_credito=Pn_Numero_Credito
                         )
      AND T.NUM_ACTUALIZA =99;
      
      select ROUND((sum(v.capitalcal) *
      max(nvl((select  valor /100
          from cred_rubros_credito r
          where codigo_ot_rub_ad =3
          and r.numero_credito = v.numero_credito
          ),0))* Pn_NroCuotas),2)
       into ln_rubros_cal
      from cred_tabla_amortiza_variable v
      where v.numero_credito = Pn_Numero_Credito
      and v.estadocal = 'P';
      
      update CRED_TABLA_REPROGRAMA_TEMP t set t.rubroscal = t.rubroscal + NVL(ln_rubros_cal,0)
      where t.numero_credito = Pn_Numero_Credito
      and t.ordencal in (select min(tt.ordencal) from CRED_TABLA_REPROGRAMA_TEMP tt 
                         where tt.numero_credito =Pn_Numero_Credito )
       AND T.NUM_ACTUALIZA =99;
                             
      update CRED_TABLA_REPROGRAMA_TEMP T SET T.TOTALCAL = T.RUBROSCAL + T.INTERESCAL + T.CAPITALCAL + T.INTERES_1
      WHERE   T.numero_credito = Pn_Numero_Credito
      AND T.NUM_ACTUALIZA =99;
      
   IF Pv_gracia_especial = 'S' THEN
    
    FOR h IN 1..Pn_NroCuotas  LOOP
  
      INSERT INTO CRED_TABLA_REPROGRAMA_TEMP
       select --*--numero_credito,ADD_MONTHS(fecfincal, -1)
        T.NUMERO_CREDITO,
        T.CODIGO_EMPRESA,
        (SELECT MIN(TT.ORDENCAL)-1 FROM CRED_TABLA_REPROGRAMA_TEMP TT
         where TT.numero_credito = T.NUMERO_CREDITO
        ) ORDENCAL,
        ADD_MONTHS(fecfincal, -h-1) AS FECFINCAL, 
        ADD_MONTHS(fecfincal, -h) AS FECFINCAL,
        T.SALDOCAL,
        0 AS CAPITALCAL,
        0 INTERESCAL,
        T.DIASINTCAL,
        T.FECHAINTCAL,
        T.MORACAL,
        T.DIASMORACAL,
        T.FECHAMORACAL,
        T.RUBROSCAL,
        T.TOTALCAL,
        T.ESTADOCAL,
        T.ESTADO,
        T.GESTION_COBRO,
        T.INTERES_1,
        T.FECHA_REPROGRAMA,
        T.FECHA_NUEVA_PAGO,
        T.FECHA_INICIAL_NUEVA,
        T.DIAS_NUEVO,
        T.INTERES_NUEVO,
        T.INTERES_PAGADO,
        T.RUBROS_PAGADOS,
        T.CAPITAL_PAGADO,
        T.FECHA_ORIGINAL_CUOTA,
        T.INTERES_A_LA_FECHA,
        T.DIAS_INT_A_LA_FECHA,
        T.INTERES_MENOS_PAGOS,
        T.DIAS_ADICIONAL_INTERES,
        T.INTERES_ADI_A_LA_FECHA,
        T.INTERES_RECALCULA,
        T.INTERES_ACT_TABLA,
        T.FECHA_INT_TABLA,
        T.INTERES_GRABADO_EN_TABLA,
        T.ESTADO_ACTUAL,
        T.ACTUALIZA,
        T.INTERES_AGREGADO,
        T.CODIGO_USUARIO_REPROG,
        T.TERMINAL,
        T.INTERES_1_NUEVO,
        T.RUBROS_NUEVO,
        T.SALDO_CAPITAL_NUEVO,
        T.CAPITAL_NUEVO,
        T.MORA_NUEVO,
        T.GESTION_COBRO_NUEVO,
        T.NUM_ACTUALIZA
       from CRED_TABLA_REPROGRAMA_TEMP T
       where t.numero_credito = Pn_Numero_Credito
       and t.ordencal IN
       (select MIN(V.ORDENCAL) from cred_tabla_amortiza_variable V
        where v.numero_credito = Pn_Numero_Credito
        and estadocal = 'P'
        )
       AND T.NUM_ACTUALIZA =99 ;
    END LOOP; 
    
    
  END IF;--- gracia especial; 
   
  IF pv_genera = 'G' THEN
      --begin 
     
     INSERT INTO cred_tabla_reprograma (
      NUMERO_CREDITO, 
      CODIGO_EMPRESA, 
      ORDENCAL, 
      FECINICAL, 
      FECFINCAL, 
      SALDOCAL, 
      CAPITALCAL, 
      INTERESCAL, 
      DIASINTCAL, 
      FECHAINTCAL, 
      MORACAL, 
      DIASMORACAL, 
      FECHAMORACAL, 
      RUBROSCAL, 
      TOTALCAL, 
      ESTADOCAL, 
      ESTADO, 
      GESTION_COBRO, 
      INTERES_1, 
      FECHA_REPROGRAMA, 
      NUM_ACTUALIZA
    )
    SELECT 
      numero_credito,
      codigo_empresa,
      ordencal,
      fecinical,
      fecfincal,
      saldocal,
      capitalcal,
      ROUND(interescal, 2) AS interescal,
      diasintcal,
      fechaintcal,
      moracal,
      diasmoracal,
      fechamoracal,
      rubroscal+ nvl((select nvl(v.rubros,0) from cred_tabla_amortiza_contratada v
        where v.numero_credito = t.numero_credito
        and v.orden = t.ordencal
        ),0) as rubroscal,
        totalcal +
        nvl((select nvl(v.interes_1,0) from cred_tabla_amortiza_variable v
        where v.numero_credito = t.numero_credito
        and v.ordencal = t.ordencal
        and v.estadocal='P'
        ),0)+
        nvl((select nvl(v.rubros,0) from cred_tabla_amortiza_contratada v
        where v.numero_credito = t.numero_credito
        and v.orden = t.ordencal
        ),0) as totalcal,
        estadocal,
        estado,
        gestion_cobro,
        interes_1 +
        nvl((select nvl(v.interes_1,0) from cred_tabla_amortiza_variable v
        where v.numero_credito = t.numero_credito
        and v.ordencal = t.ordencal
        and v.estadocal='P'
        ),0) as interes_1,
        CURRENT_DATE AS fecha_reprograma,
        99 AS num_actualiza
      
    FROM CRED_TABLA_REPROGRAMA_TEMP t
    WHERE numero_credito = Pn_Numero_Credito
    AND estadocal = 'P'
    AND NUM_ACTUALIZA =99
    ORDER BY ordencal;
    
    insert into CRED_AUD_HIST_TABLA_CUOTAS
    select v.*,current_date from cred_tabla_amortiza_variable v
    where v.numero_credito =Pn_Numero_Credito
    and v.estadocal = 'P';

    SELECT ROUND(V.SALDOCAL * C.TASA_INTERES /100 *(TRUNC(CURRENT_DATE)- TRUNC(FECHAINTCAL))/360,8)
    INTO LN_INTERES_P1
    FROM CRED_TABLA_AMORTIZA_VARIABLE V, CRED_CREDITOS C
    WHERE  V.NUMERO_CREDITO = C.NUMERO_CREDITO
    AND V.NUMERO_CREDITO =Pn_Numero_Credito
    AND V.ESTADOCAL = 'P'
    AND  V.ORDENCAL IN (SELECT MIN(VV.ORDENCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE VV 
              WHERE VV.NUMERO_CREDITO = V.NUMERO_CREDITO
            AND VV.ESTADOCAL = 'P'
        );
          
    SELECT SUM(V.INTERESCAL) INTO LN_INTERES_P2
    FROM CRED_TABLA_AMORTIZA_VARIABLE V, CRED_CREDITOS C
    WHERE  V.NUMERO_CREDITO = C.NUMERO_CREDITO
    AND V.NUMERO_CREDITO =Pn_Numero_Credito
    AND V.ESTADOCAL = 'P'
    AND  V.ORDENCAL NOT IN (SELECT MIN(VV.ORDENCAL) FROM CRED_TABLA_AMORTIZA_VARIABLE VV 
              WHERE VV.NUMERO_CREDITO = V.NUMERO_CREDITO
            AND VV.ESTADOCAL = 'P'
        );

    LN_INTERES_S3 := NVL(LN_INTERES_P1,0) - NVL(LN_INTERES_P2,0);
    
    INSERT INTO CRED_CREDITOS_ALIVIO
    VALUES(CURRENT_DATE, PN_NUMERO_CREDITO,0,0,LN_INTERES_S3,Pn_valor_distribuye,ln_Nro_cuotas_dist,Pn_NroCuotas,0,PN_CODIGO_USUARIO,lv_Forma_ini_final,'N');

    UPDATE CRED_TABLA_AMORTIZA_VARIABLE T 
    SET  (T.FECINICAL,T.FECFINCAL) =
        (SELECT R.FECINICAL,R.FECFINCAL
         FROM CRED_TABLA_REPROGRAMA R
         WHERE R.NUMERO_CREDITO = T.NUMERO_CREDITO
         AND R.ORDENCAL = T.ORDENCAL
         AND R.NUM_ACTUALIZA = 99
        ) 
     WHERE T.NUMERO_CREDITO IN (
    SELECT A.NUMERO_CREDITO FROM CRED_CREDITOS_ALIVIO A)
    AND T.NUMERO_CREDITO = PN_NUMERO_CREDITO
    AND T.ESTADOCAL = 'P';
    
     PK_ALIVIO_FINANCIERO.P_PAGCRECONT_ALIVIO_PRIM(Pn_numero_credito,Pv_Error);
     if Pv_error is not null then
       rollback;
       Pv_Error:='Atencion. Error PK_RENEGOCIACION.CREDITO.P_CONTAB_PROV_INT_DIF ' ||Pv_Error;
       return;
     end if;
      
      PK_ALIVIO_FINANCIERO.P_PAGCRECONT_ALIVIO_SEG(1,
                                                     Pn_codigo_usuario,
                                                     Pn_numero_credito,
                                                     Pv_Error
                                                     );
      
       if Pv_error is not null then
         rollback;
         Pv_Error:='Atencion. Error PK_RENEGOCIACION.CREDITO.P_CONTAB_PROV_INT_DIF ' ||Pv_Error;
         return;
        end if;
                                                      
  END IF;-- GRABAR;
    
    OPEN  C_TABLA FOR
      select    
        CURRENT_DATE FECHA_REPROGRAMA,
        numero_credito,
        codigo_empresa,
        ordencal,
        fecinical,
        fecfincal,
        saldocal,
        capitalcal,
        round(interescal,2) as interescal,
        diasintcal,
        fechaintcal,
        moracal,
        diasmoracal,
        fechamoracal,
        rubroscal
        +
        nvl((select nvl(v.rubros,0) from cred_tabla_amortiza_contratada v
        where v.numero_credito = t.numero_credito
        and v.orden = t.ordencal
        ),0) as rubroscal,
        totalcal +
        nvl((select nvl(v.interes_1,0) from cred_tabla_amortiza_variable v
        where v.numero_credito = t.numero_credito
        and v.ordencal = t.ordencal
        and v.estadocal='P'
        ),0) +
        nvl((select nvl(v.rubros,0) from cred_tabla_amortiza_contratada v
        where v.numero_credito = t.numero_credito
        and v.orden = t.ordencal
        ),0) as totalcal,
        estadocal,
        estado,
        gestion_cobro,
        interes_1 +
        nvl((select nvl(v.interes_1,0) from cred_tabla_amortiza_variable v
        where v.numero_credito = t.numero_credito
        and v.ordencal = t.ordencal
        and v.estadocal='P'
        ),0) as interes_1,
        CURRENT_DATE AS fecha_reprograma,
        Pn_NroCuotas AS CUOTAS_DIFIERE 
      from CRED_TABLA_REPROGRAMA_TEMP t
      where numero_credito=Pn_Numero_Credito
      AND NUM_ACTUALIZA = 99
      AND estadocal ='P'
    order by ordencal;       

exception when others then
    ROLLBACK;
    Pv_error:=' error: '|| sqlerrm;
    return;      
end P_TABLAS_ALIVIO_ELECTRICO;

procedure P_PAGCRECONT_ALIVIO_PRIM(Pn_numero_credito in Number,Pv_CodigoError out Varchar2)

  is
    Pn_ValorRubro                NUMBER(16,2);
    descuadre                    NUMBER(16,2);
    LN_NUMERO_CREDITO            NUMBER;
    ENCONTRO_PAGO                NUMBER;
    lv_estado_cartera            VARCHAR2(2);
    ln_reg_configura             NUMBER(1);
    Ln_CodProcRecla              number(5);
    Ln_CodigoTransa              number(5);
    ln_proceso_relacion          number(5);
    ln_codigoRelacion            number(2);
    ln_Total_dias                number(10);
    LV_CUENTA_CAPITAL            varchar2(40);
    Lb_Inserta_Cabecera          boolean:=true;
    Lb_Inserta_detalle           boolean:=true;
    ln_cuenta_contable           varchar2(50):=null;
    Ln_codigo_empresa            number:=0;
    Ln_codigo_usuario            number:=0;
    Ln_sucursal_elabora          number:=0;

  begin

      ENCONTRO_PAGO:=0;
      --DBMS_OUTPUT.put_line('COMIENZA');
      for pg in (
            SELECT c.*
            FROM cred_creditos  c
            WHERE c.numero_credito = Pn_numero_credito
        ) loop

              Ln_codigo_empresa:=pg.codigo_empresa;
              Ln_codigo_usuario:=pg.codigo_usuario;
              Ln_sucursal_elabora:=pg.codigo_sucursal;
            --  Ld_fecha_pago:=pg.fecha;

              ENCONTRO_PAGO:=ENCONTRO_PAGO+1;
              LN_NUMERO_CREDITO:=pg.numero_credito;

              lv_estado_cartera:='I';

              --obtengo datos de la tabla de configuracion para contabilizar el detalle
              ln_reg_configura:=0;
              for CP IN
                  (
                  SELECT *
                  FROM CRED_CONF_CONTA_PAGOS_CRED
                  WHERE CODIGO_GRUPO = pg.CODIGO_GRUPO
                  AND ESTADO_CARTERA = lv_estado_cartera
                  AND CODIGO_MONEDA = 1---RegPrestamo.codigo_moneda
                  and codigo_campo = 2
                  ORDER BY CODIGO_CAMPO
                  )
              loop
                  Lb_Inserta_detalle:=true;
                  ln_reg_configura:=1;
                  Pn_ValorRubro:=0;

             BEGIN
              SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
               INTO Ln_CodProcRecla ,Ln_CodigoTransa
               FROM CRED_PROCESOS_CONTABLES_CRE
               WHERE CODIGO_GRUPO = PG.CODIGO_GRUPO
               AND CODIGO_EMPRESA = pg.codigo_empresa;
              EXCEPTION WHEN NO_DATA_FOUND THEN
               Pv_CodigoError:='No existe el Proceso de Contabilizacion. Informe a Contabilidad. Gracias.';
               rollback;
               return;
              WHEN OTHERS THEN
               Pv_CodigoError:='-PK_RENOGOCIACION.P_PAGCRECONT_ALIVIO_PRIM- Error al tratar de obtener el proceso contable ... ' || sqlerrm;
               return;
              END;

              if Lb_Inserta_Cabecera=true then
                 Lb_Inserta_Cabecera:=false;

                   INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( CP.TIP_DOC_CODIGO,
                                                                     'RECLASIFICACION ALIVIO DE CAPITAL',--CP.COM_CONCEPTO,
                                                                     CP.COM_ESTADO ,
                                                                     pg.codigo_empresa,
                                                                     Ln_CodigoTransa, -- en vez de codigo transaccion graba proceso_contable
                                                                     11, --CODIGO_ACT_FINANCIERA
                                                                     pg.codigo_producto,
                                                                     NULL,
                                                                     pg.numero_credito,--pg.pago_numero,
                                                                     pg.codigo_moneda,
                                                                     pg.codigo_tipo_cli,
                                                                     0,
                                                                     TO_CHAR(current_date,'YYYY') ,
                                                                     pg.codigo_usuario,
                                                                     pg.numero_credito,--pg.pago_numero,
                                                                     TRUNC(current_date),
                                                                     PG.Codigo_Sucursal  --sucursal donde se elaboro el credito.
                                                                     );
                        descuadre:=0;
                  end if; --inserta cabecera =true

                  if cp.codigo_campo=2 and lv_estado_cartera<>'S' then --capital
                         Lb_Inserta_detalle:=false;
                         if lv_estado_cartera='I' then
                            ln_codigoRelacion:=1; --vigente
                         end if;

                        begin
                            SELECT codigo_proc_contable--,codigo_transaccion
                            into ln_proceso_relacion--,Ln_CodigoTransa
                            FROM CRED_RELA_PROCESOS_CARTERA where codigo_rela_padre=7  -- este parametro es fijo PAGO DE CAPITAL
                            and codigo_relacion=ln_codigoRelacion
                            and codigo_grupo=pg.CODIGO_GRUPO;
                        exception when others then
                            ln_proceso_relacion:=0;
                            Pv_CodigoError := sqlerrm ||' Codigo de relacion: 7 No existe cofigurado la relacion del proceso de PAGO DE CAPITAL en la tabla CRED_RELA_PROCESOS_CARTERA .. Codigo Relacion: ' || ln_codigoRelacion || ' Grupo Conta: '|| pg.CODIGO_GRUPO ;
                            return;
                        end;
                        --cambio

                        for det in (  SELECT  * FROM CRED_AUD_HIST_TABLA_CUOTAS H
                                      WHERE H.NUMERO_CREDITO = PG.NUMERO_CREDITO
                                      AND TRUNC(H.FECHA_REPROGRAMA)=TRUNC(CURRENT_DATE)
                                      AND H.ESTADOCAL = 'P'
                                    )
                        loop
                               if det.capitalcal>0 then
                                      ln_Total_dias := trunc(det.fecfincal) - trunc(current_Date);--trunc(pg.fecha);
                                     if ln_Total_dias < 1 then
                                        ln_Total_dias := 1;
                                     end if;
                                     -- busco la cuenta contable que se encuentre en el rango dias de la cuota
                                     begin
                                           SELECT CUE_CODIGO
                                           INTO LV_CUENTA_CAPITAL
                                           FROM CONF_DETALLE_PROCESOS_CONTA
                                           WHERE  CODIGO_PROC_CONTABLE =  ln_proceso_relacion
                                           AND    (ln_Total_dias between RANGO_DIAS_INI and RANGO_DIAS_FIN)
                                           AND    codigo_EMPRESA        = pg.codigo_empresa
                                           AND    codigo_moneda         = PG.codigo_moneda;
                                           Pn_ValorRubro :=det.capitalcal;
                                     exception when others then
                                        Pv_CodigoError := 'No existe config. cta. de capital del rango de dias: ' || ln_Total_dias || ' Codigo Relacion: ' || ln_codigoRelacion || ' Grupo Conta: '|| pg.CODIGO_GRUPO || ' Cod.Proceso: '||ln_proceso_relacion;
                                        return;
                                     end;

                                   BEGIN
                                    INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES (0, --com_reingreso
                                                                              cp.tip_cue_codigo,
                                                                              trim(LV_CUENTA_CAPITAL),
                                                                              'RECLASIFICACION ALIVIO DE CAPITAL',--trim(cp.com_concepto),
                                                                              cp.debito_credito,
                                                                              PG.CODIGO_SUCURSAL,--EN EL COMPROMISO GUARDO TEMPORALMENTE LA SUCURSAL DONDE SE REALIZO ELL PAGO
                                                                              0,
                                                                              0,
                                                                              cp.numero_linea_conta,
                                                                              pg.codigo_empresa,
                                                                              Ln_CodigoTransa,--cp.codigo_transaccion,
                                                                              11, --actividad financiera
                                                                              pg.codigo_producto,
                                                                              pg.Numero_Credito,--pg.pago_numero,
                                                                              pg.codigo_moneda,
                                                                              0,
                                                                              pg.codigo_tipo_cli,
                                                                              TO_CHAR(current_date,'YYYY'),
                                                                              pg.numero_credito,
                                                                              Pn_ValorRubro,
                                                                              TRUNC(current_date),
                                                                              pg.Codigo_Sucursal,  --sucursal donde se elaboro el credito.
                                                                            'N');
                        exception when others then
                            Pv_CodigoError := 'Error al insertar cabecera del comprobante contable ' || sqlerrm;
                            return;
                        end;
                        if cp.debito_credito ='C' then
                          descuadre:=descuadre+Pn_ValorRubro;
                        else
                         descuadre:=descuadre-Pn_ValorRubro;
                        end if;
                      end if; --si la cuota tiene capital mayor a cero
                     end loop; --detalle pagos
                  end if; --campo capital

                  if Pn_ValorRubro>0 and Lb_Inserta_detalle=true then

                    if cp.codigo_campo<> 1 then --total pago
                       Ln_Cuenta_Contable:=cp.cuenta_contable;
                    end if;

                     BEGIN
                     INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES (0, --com_reingreso
                                                                  cp.tip_cue_codigo,
                                                                  trim(ln_cuenta_contable),
                                                                  'RECLASIFICACION ALIVIIO DE CAPITAL',--trim(cp.com_concepto),
                                                                  cp.debito_credito,
                                                                  PG.CODIGO_SUCURSAL,--EN EL COMPROMISO GUARDO TEMPORALMENTE LA SUCURSAL DONDE SE REALIZO ELL PAGO
                                                                  0,
                                                                  0,
                                                                  cp.numero_linea_conta,
                                                                  pg.codigo_empresa,
                                                                  Ln_CodigoTransa,--,cp.codigo_transaccion,
                                                                  11, --actividad financiera
                                                                  pg.codigo_producto,
                                                                  pg.Numero_Credito, --rubro
                                                                  pg.codigo_moneda,
                                                                  0,
                                                                  pg.codigo_tipo_cli,
                                                                  TO_CHAR(current_date,'YYYY'),
                                                                  pg.numero_credito,
                                                                  Pn_ValorRubro,
                                                                  TRUNC(current_date),
                                                                  pg.Codigo_Sucursal,  --sucursal donde se elaboro el credito.
                                                                  'N');
                       exception when others then
                             Pv_CodigoError :='Error al insertar la contabiliacion Rubro'|| sqlerrm ;
                            return;
                        end;

                        if cp.debito_credito ='C' then
                          descuadre:=descuadre+Pn_ValorRubro;
                        else
                          descuadre:=descuadre-Pn_ValorRubro;
                        end if;
                  end if;
              end loop;  -- datos configuracion del pago

              if ln_reg_configura=0 then
                  Pv_CodigoError := 'No existe cofigurado el proceso de pagos de credito en la tabla CRED_CONF_CONTA_PAGOS_CRED ' || ' Grupo Conta: '|| pg.CODIGO_GRUPO || ' Estado Cartera: ' || lv_estado_cartera;
                  return;
              end if;
      end loop; -- obtengo el numero de pago

      IF ENCONTRO_PAGO<>1 THEN
        Pv_CodigoError:=  'Se Encontraron ' || ENCONTRO_PAGO || ' documentos' ;
        return;
      end if;
      -- fin contabilizacion pago

  EXCEPTION WHEN OTHERS THEN
    Pv_CodigoError := sqlerrm ;

 end P_PAGCRECONT_ALIVIO_PRIM;

 PROCEDURE P_PAGCRECONT_ALIVIO_SEG(Pn_Codigo_Empresa  in number,
                                   Pn_codigo_usuario  in number,
                                   Pn_numero_credito  in number,
                                   pv_error           out varchar2
                                    )
    IS
         ln_codigo_act_financiera    number:=0;
         ln_codigo_producto          number:=0;
         ln_codigo_sucursal_elab     number:=0;
         ln_codigo_sucursal_socio    number:=0;
         ln_codigo_grupo             number:=0;
         ln_monto_credito            number(16,2):=0;
         ln_codigo_proc_contable     number:=0;
         ln_codigo_transaccion       number:=0;
         ln_codigo_moneda            number:=0;
         Ln_tip_doc_codigo           number:=0;
         Lv_com_concepto             varchar2(500):=null;
         Lv_Com_estado               varchar2(1):=null;
         Ln_PerCodigo                number:=0;
       --  ld_fecha_anticipo            date:=null;
         Ln_ValorConta               number:=0;
         Ln_numero_linea             number:=0;
         lv_cuenta_credito           varchar2(30):=null;
         Lv_cuenta_contable          varchar2(30):=null;
         lv_debito_credito           varchar2(1):=null;
         ln_existe_gar               number:=0;
         ln_descuadre                number:=0;
         Ln_total_debitos            number:=0;
         Ln_total_creditos           number:=0;

    BEGIN
         --Obtiene los datos del credito.
         begin
            select codigo_act_financiera,codigo_producto, codigo_moneda,c.codigo_sucursal, codigo_grupo, monto_real
            into ln_codigo_act_financiera,ln_codigo_producto,
                 ln_codigo_moneda, ln_codigo_sucursal_elab, ln_codigo_grupo, ln_monto_credito
            from cred_creditos c
            where numero_credito=pn_numero_credito;

         exception when others then
            pv_error:='-PK_RENOGOCIACION.P_PAGCRECONT_ALIVIO_SEG- Error al tratar de obtener el credito ... ' || sqlerrm;
            return;
         end;

         Ln_PerCodigo:=to_number(to_char(CURRENT_DATE,'yyyy'));
         --obiene el proceso contable para contabilizar el credito.
         BEGIN
            SELECT CODIGO_PROC_CONTABLE, CODIGO_TRANSACCION
            INTO ln_codigo_proc_contable ,ln_codigo_transaccion
            FROM CRED_PROCESOS_CONTABLES_CRE
            WHERE CODIGO_GRUPO = ln_codigo_grupo
            AND CODIGO_EMPRESA = Pn_Codigo_Empresa;
         EXCEPTION WHEN NO_DATA_FOUND THEN
            PV_ERROR:='No existe el Proceso de Contabilizacion. Informe a Contabilidad. Gracias.';
            rollback;
            return;
         WHEN OTHERS THEN
            pv_error:='-PK_RENOGOCIACION.P_PAGCRECONT_ALIVIO_SEG- Error al tratar de obtener el proceso contable ... ' || sqlerrm;
            return;
         END;

         --obtiene el tipo de documento contable que va generar la contabilizacion de acuerdo al proceso contable.
         BEGIN
             SELECT tip_doc_codigo, com_concepto, com_estado, per_codigo
             INTO   Ln_tip_doc_codigo, Lv_Com_concepto, Lv_Com_estado,Ln_PerCodigo
             FROM   CONF_CABECERA_PROCESOS_CONTA
             WHERE  CODIGO_PROC_CONTABLE = ln_codigo_proc_contable
             AND    codigo_EMPRESA        = PN_CODIGO_EMPRESA
             AND    codigo_moneda         = ln_codigo_moneda;
         EXCEPTION WHEN OTHERS THEN
            pv_error:='-PK_RENOGOCIACION.P_PAGCRECONT_ALIVIO_SEG- Error al tratar de obtener el tipo de documento contable... ' || sqlerrm;
            return;
         END;

         --Realiza el asiento contable en la oficina que realiza el credito.

        --contabiliza las cuentas 14.
        for conta in (
                      select nvl(cuenta_contable,'SIN CUENTA') cuenta_contable, sum(capital) capital,
                      'D' debito_credito
                      from (
                        select numero_credito,tv.capitalcal as  capital,
                        abs(trunc(tv.fecfincal) - trunc(CURRENT_DATE)) dias_plazo,
                        (SELECT cue_codigo FROM CONF_DETALLE_PROCESOS_CONTA
                         WHERE  CODIGO_PROC_CONTABLE = ln_codigo_proc_contable
                         AND    codigo_EMPRESA=Pn_Codigo_Empresa
                         AND    codigo_moneda=ln_codigo_moneda
                         and cue_codigo like '14%'
                         and com_cre_deb='D'
                         and abs(trunc(tv.fecfincal) - trunc(current_date)) between rango_dias_ini and rango_dias_fin) cuenta_contable
                        FROM CRED_TABLA_AMORTIZA_VARIABLE TV
                        WHERE TV.NUMERO_CREDITO = Pn_numero_credito
                        AND TV.ESTADOCAL = 'P'
                      ) tab
                      group by cuenta_contable
                      order by cuenta_contable
        )loop
            if conta.cuenta_contable='SIN CUENTA' then
               pv_error:='-PK_RENOGOCIACION.P_PAGCRECONT_ALIVIO_SEG- No existe configurado la cuenta 14 en el Codigo Proceso Nro: '
               || ln_codigo_proc_contable;
               return;
            end if;
            Ln_ValorConta:=conta.capital;
            Ln_numero_linea:=ln_numero_linea+1;
            INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(0, --com_reingreso,
                                                            3, --conta.tip_cue_codigo,
                                                            conta.cuenta_contable,
                                                           'RECLASIFICACION ALIVIO DE CAPITAL',-- Lv_Com_concepto,
                                                            conta.debito_credito,
                                                            0, --conta.com_compromiso,
                                                            0, --conta.com_deven_ga,
                                                            0, --conta.com_deven_in,
                                                            Ln_numero_linea,
                                                            PN_CODIGO_EMPRESA,
                                                            ln_codigo_transaccion, --CASE WHEN PN_CODIGO_GRUPO= 2 THEN 508 ELSE 550 END, --CODIGO_TRANSACCION
                                                            11,--ln_codigo_act_financiera,
                                                            ln_codigo_producto,
                                                            PN_NUMERO_CREDITO, --codigo rubro
                                                            ln_codigo_moneda,
                                                            0,
                                                            1,--TIPO_CLIENTE,
                                                            Ln_PerCodigo,
                                                            PN_NUMERO_CREDITO,
                                                            Ln_ValorConta,
                                                            TRUNC(CURRENT_DATE),
                                                            ln_codigo_sucursal_elab,
                                                            'N');

        end loop;
        --fin contabilizacion cuenta 14.


        --verifica que cuadre el comprobante contable.
        --suma debitos
        select sum(com_valor)
        into ln_total_debitos
        from capta_det_contabiliza_diaria
        where codigo_movimiento=PN_NUMERO_CREDITO
        and codigo_rubro=Pn_numero_credito
        and codigo_act_financiera=11
        and trunc(com_fecha)=trunc(CURRENT_DATE)
        and com_cre_deb='D'
        and codigo_sucursal=ln_codigo_sucursal_elab;

        --suma creditos
        select sum(com_valor)
        into ln_total_creditos
        from capta_det_contabiliza_diaria
        where codigo_movimiento=PN_NUMERO_CREDITO
        and codigo_rubro=Pn_numero_credito
        and codigo_act_financiera=11
        and trunc(com_fecha)=trunc(CURRENT_DATE)
        and com_cre_deb='C'
        and codigo_sucursal=ln_codigo_sucursal_elab;

        ln_descuadre:=round(ln_total_debitos-ln_total_creditos,2);

        if ln_descuadre<>0 then
          pv_error:='-PK_RENOGOCIACION.P_PAGCRECONT_ALIVIO_SEG- No cuadra Asiento contable ... Total Debitos: '
          || Ln_total_debitos || ' Total Creditos: ' || ln_total_creditos || ' Dif: ' || ln_descuadre;
          return;
         end if;

    EXCEPTION WHEN OTHERS THEN
        pv_error:='-PK_RENOGOCIACION.P_PAGCRECONT_ALIVIO_SEG- Error general ... ' || sqlerrm;
        return;
    END P_PAGCRECONT_ALIVIO_SEG;

end PK_ALIVIO_FINANCIERO;
/
