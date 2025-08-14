create or replace package PK_BANDEJA_CREDITOS is

  -- Author  : USER
  -- Created : 13/12/2024 14:09:57
  -- Purpose : 
  
  -- Public type declarations
  TYPE ref_cursor IS REF CURSOR;
  
  --===========================================================
  --===========================================================
  PROCEDURE P_LISTA_ESTADOS_BANDEJA(pv_codigo_bandeja     in varchar2,
                                    C_ESTADOS             out ref_cursor,
                                    pv_error              out varchar2);

  --=======================================================================
  --=======================================================================
  PROCEDURE P_GUARDA_CREDITOS_BANDEJA(pv_accion                 in varchar2,
                                      pn_numero_credito         in number,     
                                      pv_codigo_bandeja         in varchar2,
                                      pv_estado_cred_bandeja    in varchar2,
                                      pv_observaciones          in varchar2,
                                      pn_codigo_empresa         in number,
                                      pn_codigo_agencia         in number,
                                      pn_codigo_sucursal        in number,
                                      pn_codigo_usuario         in number,
                                      pv_nombre_maquina         in varchar2,
                                      pv_error                  out varchar2);

  --===========================================================
  --===========================================================
  PROCEDURE P_LISTA_CREDITOS_APROBADOS(pv_tipo_busqueda      in varchar2,
                                       pn_codigo_usuario     in number,
                                       pd_fecha_inicial      in date,
                                       pd_fecha_final        in date,
                                       C_CREDITOS            out ref_cursor,
                                       pv_error              out varchar2);
                                       
  --=======================================================================
  --=======================================================================
  PROCEDURE P_GUARDA_ACTAS_BAN_CAB(pv_accion             in varchar2,
                                   pv_observaciones      in varchar2,
                                   pv_estado_acta        in varchar2,
                                   pn_codigo_empresa     in number,
                                   pn_codigo_agencia     in number,
                                   pn_codigo_sucursal    in number,
                                   pn_codigo_usuario     in number,
                                   pv_nombre_maquina     in varchar2,
                                   pd_fecha_acta         in date,
                                   pn_codigo_acta        in out number,
                                   pv_codigo_acta_ger    in out varchar2,
                                   pv_error              out varchar2);
                               
  --=======================================================================
  --=======================================================================
  PROCEDURE P_GUARDA_ACTAS_BAN_DET(pv_accion             in varchar2,
                                   pn_codigo_acta        in number,
                                   pn_numero_credito     in number,
                                   pv_estado_det         in varchar2,
                                   pn_num_registro       in number,
                                   pv_error              out varchar2);
                                   
  --===========================================================
  --===========================================================
  PROCEDURE P_GUARDA_ACTAS_BAN_FIRMADAS(pv_accion             in varchar2,
                                        pn_codigo_acta        in number,
                                        pv_firma              in varchar2,
                                        pc_documento          in clob,
                                        pv_codigo_rol         in varchar2,
                                        pn_codigo_empresa     in number,
                                        pn_codigo_sucursal    in number,
                                        pn_codigo_agencia     in number,
                                        pn_codigo_usuario     in number,
                                        pv_nombre_maquina     in varchar2,
                                        pv_estado             in varchar2,
                                        pv_error              out varchar2);
                               
  --===========================================================
  --===========================================================
  PROCEDURE P_BUSCA_ACTAS(pv_tipo_busqueda     in varchar2,
                          pd_fecha_inicial     in date,
                          pd_fecha_final       in date,
                          pn_codigo_acta       in number,
                          pv_firma             in varchar2,
                          pv_firma_completa    in varchar2,
                          C_ACTAS              OUT ref_cursor,
                          pv_error             out varchar2);
                          
  --===========================================================
  --===========================================================
  PROCEDURE P_VALIDA_BANDEJAS(pv_codigo_bandeja       in varchar2,
                              pv_codigo_est_bandeja   in varchar2,
                              pn_numero_credito       in number,
                              pv_error                out varchar2);                          

  --===========================================================
  --===========================================================
  PROCEDURE P_LISTA_CREDITOS_BANDEJAS(pv_codigo_bandeja       in varchar2,
                                      pn_codigo_empresa       in number,
                                      C_CRED_BANDEJAS         out ref_cursor,
                                      pv_error                out varchar2);
                                      
  --===========================================================
  --===========================================================
  PROCEDURE P_LISTA_OBS_BANDEJAS(pn_numero_credito       in number,
                                 C_OBSERVACIONES         out ref_cursor,
                                 pv_error                out varchar2);

  --===========================================================
  --===========================================================
  PROCEDURE P_BUSCA_CERTIFICADO_USUARIO(pn_codigo_usuario       in number,
                                        pn_codigo_sucursal      in number,
                                        pv_firma                in varchar2,
                                        C_CERTIFICADO           out ref_cursor,
                                        pv_error                out varchar2);
                                        
  --===========================================================
  --===========================================================
  PROCEDURE P_BUSCA_DOC_BAN_FIRMADOS(pn_codigo_acta    in number,
                                     pv_firma          in varchar2,
                                     pn_existe_act     out number,
                                     C_DOCUMENTO       out ref_cursor,
                                     pv_error          out varchar2);                                        

end PK_BANDEJA_CREDITOS;
/
create or replace package body PK_BANDEJA_CREDITOS is

  --===========================================================
  --===========================================================
  PROCEDURE P_LISTA_ESTADOS_BANDEJA(pv_codigo_bandeja     in varchar2,
                                    C_ESTADOS             out ref_cursor,
                                    pv_error              out varchar2)
  IS
  BEGIN
    --==BA = Bandeja del Analista.
    if pv_codigo_bandeja = 'BA' then
      OPEN C_ESTADOS FOR
       select * from (
        select cr.codigo_est_ban, eb.descripcion
        from  CRED_RELA_ESTADOS_BANDEJA cr,
              CRED_ESTADOS_BANDEJA eb      
        where cr.codigo_bandeja = pv_codigo_bandeja
        and cr.codigo_est_ban = eb.codigo_est_ban
        union
        select codigo, descripcion 
        from cred_estados_credito
        where codigo in('P', 'A', 'N', 'T', 'R', 'V'));
    end if;
    
    --==BG = Bandeja Gerencia
    if pv_codigo_bandeja = 'BG' then
      OPEN C_ESTADOS FOR
        select * from(
          select cr.codigo_est_ban, eb.descripcion
          from  CRED_RELA_ESTADOS_BANDEJA cr,
                CRED_ESTADOS_BANDEJA eb      
          where cr.codigo_bandeja = pv_codigo_bandeja
          and cr.codigo_est_ban = eb.codigo_est_ban
          union
          select codigo, descripcion 
          from cred_estados_credito
          where codigo in('A','N'));
    end if;  
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: LISTA ESTADOS BANDEJA : ' || sqlerrm;
  END P_LISTA_ESTADOS_BANDEJA;

  --=======================================================================
  --=======================================================================
  PROCEDURE P_GUARDA_CREDITOS_BANDEJA(pv_accion                 in varchar2,
                                      pn_numero_credito         in number,     
                                      pv_codigo_bandeja         in varchar2,
                                      pv_estado_cred_bandeja    in varchar2,
                                      pv_observaciones          in varchar2,
                                      pn_codigo_empresa         in number,
                                      pn_codigo_agencia         in number,
                                      pn_codigo_sucursal        in number,
                                      pn_codigo_usuario         in number,
                                      pv_nombre_maquina         in varchar2,
                                      pv_error                  out varchar2)
  IS
    ln_cod_cred_bandeja  number:=0;
    ln_existe            number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      P_VALIDA_BANDEJAS(pv_codigo_bandeja,--       in varchar2,
                        pv_estado_cred_bandeja,--pv_codigo_est_bandeja   in varchar2,
                        pn_numero_credito,--       in number,
                        pv_error --                out varchar2
                        );
      if pv_error is not null then
        pv_error:= 'VALIDA BANDEJAS: ' || pv_error;
        return;
      end if;
                              
      select count(*)
      into ln_existe 
      from CRED_CREDITOS_BANDEJAS
      where numero_credito = pn_numero_credito;
      
      if ln_existe = 0 then
        begin
          select nvl(max(cod_cred_bandeja),0)+1
          into ln_cod_cred_bandeja
          from CRED_CREDITOS_BANDEJAS;

          insert into CRED_CREDITOS_BANDEJAS
          values(ln_cod_cred_bandeja,--    NUMBER not null,
                 pn_numero_credito,--      NUMBER(10) not null,
                 pv_codigo_bandeja,--      VARCHAR2(5),
                 pv_estado_cred_bandeja,-- VARCHAR2(1),
                 pv_observaciones,
                 pn_codigo_empresa,--      NUMBER(4),
                 pn_codigo_agencia,--      NUMBER(4),
                 pn_codigo_sucursal,--     NUMBER(4),
                 pn_codigo_usuario,--      NUMBER(5),
                 pv_nombre_maquina,--      VARCHAR2(200),
                 sysdate -- fecha_registro      DATE
                );
        exception when others then
          pv_error:= 'Exception BD: INSERT CREDITOS BANDEJA: ' || sqlerrm;
          return;
        end;
      else
        begin
        update CRED_CREDITOS_BANDEJAS
        set codigo_bandeja = pv_codigo_bandeja,--      VARCHAR2(5),
            estado_cred_bandeja = pv_estado_cred_bandeja,-- VARCHAR2(1),
            observaciones = pv_observaciones,
            codigo_agencia = pn_codigo_agencia,--      NUMBER(4),
            codigo_sucursal = pn_codigo_sucursal,--     NUMBER(4),
            codigo_usuario = pn_codigo_usuario,--      NUMBER(5),
            nombre_maquina = pv_nombre_maquina,
            fecha_registro = sysdate
        where numero_credito = pn_numero_credito;
      exception when others then
        pv_error:= 'Exception BD: ACTUALIZAR CREDITOS BANDEJA: ' || sqlerrm;
        return;
      end;
      end if;      
    else
      pv_error:= 'Evento no programado.';
      return;
    end if;      
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception GENERAL BD: GUARDAR CREDITOS BANDEJA: ' || sqlerrm;
  END P_GUARDA_CREDITOS_BANDEJA;

  --===========================================================
  --===========================================================
  PROCEDURE P_LISTA_CREDITOS_APROBADOS(pv_tipo_busqueda      in varchar2,
                                       pn_codigo_usuario     in number,
                                       pd_fecha_inicial      in date,
                                       pd_fecha_final        in date,
                                       C_CREDITOS            out ref_cursor,
                                       pv_error              out varchar2)
  IS
  BEGIN
    if pv_tipo_busqueda = 'FE' then
      OPEN C_CREDITOS FOR
        select cc.codigo_socio,
               f_nombre_socio(cc.codigo_socio) nombre_socio,
               da.numero_credito,  
               cc.codigo_sucursal, 
               f_sucursal(cc.codigo_sucursal) sucursal,
               f_producto(cc.codigo_producto, 2) tipo_credito, 
               cc.cant_soli,
               cc.cant_soli cantidad_aprobada,
               cc.num_cuotas, 
               codigo_perioc,  
              (select descripcion
              from CRED_PERIODICIDAD
              where codigo =  cc.codigo_perioc
              and codigo_empresa = 1)descripcion_periodo,
              nvl((select cali_riesgo_titular from CRED_EQUIFAX_CALI_RIESGO where numero_credito=cc.numero_credito),0) calificacion, 
              cc.oficre, 
              f_nombre_usuario(cc.oficre) nombre_ofi_cred,
              da.fecha_registro
        from CRED_CREDITOS_BANDEJAS da, 
             cred_creditos cc
        where da.numero_credito=cc.numero_credito
        and trunc(da.fecha_registro) between pd_fecha_inicial and pd_fecha_final
        and cc.estado_cred = 'A'
        and da.codigo_usuario = pn_codigo_usuario
        and da.numero_credito not in (select numero_credito
                                      from CRED_ACTAS_BANDEJAS_DET det
                                      where det.ESTADO_DET = 'A')
        order by da.fecha_registro;
      end if;
   
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: LISTA CREDITOS APROBADOS: ' || sqlerrm;
  END P_LISTA_CREDITOS_APROBADOS;


  --=======================================================================
  --=======================================================================
  PROCEDURE P_GUARDA_ACTAS_BAN_CAB(pv_accion             in varchar2,
                                   pv_observaciones      in varchar2,
                                   pv_estado_acta        in varchar2,
                                   pn_codigo_empresa     in number,
                                   pn_codigo_agencia     in number,
                                   pn_codigo_sucursal    in number,
                                   pn_codigo_usuario     in number,
                                   pv_nombre_maquina     in varchar2,
                                   pd_fecha_acta         in date,
                                   pn_codigo_acta        in out number,
                                   pv_codigo_acta_ger    in out varchar2,
                                   pv_error              out varchar2)
  IS
    ln_codigo_acta       number:=0;
    lv_codigo_acta_ger   varchar(16):=null;
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        select nvl(max(codigo_acta),0)+1
        into ln_codigo_acta
        from CRED_ACTAS_BANDEJAS_CAB;
        
        lv_codigo_acta_ger:= 'G-' || LPAD(ln_codigo_acta, 4, '0');

        insert into CRED_ACTAS_BANDEJAS_CAB
        values( ln_codigo_acta,--     NUMBER not null,
                pv_observaciones,--   VARCHAR2(500),
                pv_estado_acta,--     VARCHAR2(1),
                pn_codigo_empresa,--  NUMBER(4),
                pn_codigo_agencia,--  NUMBER(4),
                pn_codigo_sucursal,-- NUMBER(4),
                pn_codigo_usuario,--  NUMBER(5),
                pv_nombre_maquina,--  VARCHAR2(200),
                sysdate, -- fecha_registro  DATE
                'N',
                pd_fecha_acta,
                lv_codigo_acta_ger
              );
         
         pn_codigo_acta:=ln_codigo_acta;
         pv_codigo_acta_ger:=lv_codigo_acta_ger;
         
      exception when others then
        pv_error:= 'Exception BD: INSERT ACTAS CAB.: ' || sqlerrm;
        return;
      end;      
    else
      begin
        update CRED_ACTAS_BANDEJAS_CAB
        set observaciones = pv_observaciones,
            estado_acta = pv_estado_acta,
            codigo_agencia = pn_codigo_agencia,--  NUMBER(4),
            codigo_sucursal = pn_codigo_sucursal,-- NUMBER(4),
            codigo_usuario = pn_codigo_usuario,--  NUMBER(5),
            nombre_maquina = pv_nombre_maquina
        where codigo_acta = pn_codigo_acta;
      exception when others then
        pv_error:= 'Exception BD: ACTUALIZAR ACTAS CAB.: ' || sqlerrm;
        return;
      end;
    end if;      
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception GENERAL BD: GUARDAR ACTAS CAB.: ' || sqlerrm;
  END P_GUARDA_ACTAS_BAN_CAB;

  --=======================================================================
  --=======================================================================
  PROCEDURE P_GUARDA_ACTAS_BAN_DET(pv_accion             in varchar2,
                                   pn_codigo_acta        in number,
                                   pn_numero_credito     in number,
                                   pv_estado_det         in varchar2,
                                   pn_num_registro       in number,
                                   pv_error              out varchar2)
  IS
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        insert into CRED_ACTAS_BANDEJAS_DET
        values(pn_codigo_acta,--    NUMBER not null,
               pn_numero_credito,-- NUMBER(13) not null,
               pv_estado_det,--     VARCHAR2(1),
               pn_num_registro --   NUMBER
              );
      exception when others then
        pv_error:= 'Exception BD: INSERT GUARDAR ACTAS DET: ' || sqlerrm;
        return;
      end;      
    else
      begin
        update CRED_ACTAS_BANDEJAS_DET
        set estado_det = pv_estado_det
        where codigo_acta = pn_codigo_acta;
      exception when others then
        pv_error:= 'Exception BD: UPDATE GUARDAR ACTAS DET: ' || sqlerrm;
        return;
      end;
    end if;      
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception GENERAL BD : GUARDAR ACTAS DET. ' || sqlerrm;
  END P_GUARDA_ACTAS_BAN_DET;

  --===========================================================
  --===========================================================
  PROCEDURE P_GUARDA_ACTAS_BAN_FIRMADAS(pv_accion             in varchar2,
                                        pn_codigo_acta        in number,
                                        pv_firma              in varchar2,
                                        pc_documento          in clob,
                                        pv_codigo_rol         in varchar2,
                                        pn_codigo_empresa     in number,
                                        pn_codigo_sucursal    in number,
                                        pn_codigo_agencia     in number,
                                        pn_codigo_usuario     in number,
                                        pv_nombre_maquina     in varchar2,
                                        pv_estado             in varchar2,
                                        pv_error              out varchar2)
  IS
     lv_firma_completa      varchar2(1):='N';
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        select firma_completa
        into lv_firma_completa
        from CRED_ACTAS_BANDEJAS_CAB
        where codigo_acta = pn_codigo_acta
        and estado_acta= 'A';
        
        if lv_firma_completa = 'S' then
          pv_error:= 'Las firmas del acta : ' || pn_codigo_acta  || ' estan completas.';
          return;
        end if;
      exception when others then
        pv_error:= 'Exception BD: DATOS DEL ACTA: ' || sqlerrm;
        return;
      end;
                  
      insert into CRED_BANDEJAS_DOC_FIRMADOS
      values(pn_codigo_acta,--     NUMBER not null,
             pv_firma,--           VARCHAR2(2) not null,
             pc_documento,--       CLOB,
             pv_codigo_rol,--      VARCHAR2(20),
             pn_codigo_empresa,--  NUMBER(4),
             pn_codigo_sucursal,-- NUMBER(4),
             pn_codigo_agencia,--  NUMBER(4),
             pn_codigo_usuario,--  NUMBER(5) not null,
             pv_nombre_maquina,--  VARCHAR2(100),
             sysdate,-- fecha_sistema   DATE,
             pv_estado --          VARCHAR2(1)
            );
            
      update CRED_ACTAS_BANDEJAS_CAB
      set firma_completa = 'S'
      where codigo_acta = pn_codigo_acta;
      
    else
      update CRED_BANDEJAS_DOC_FIRMADOS
      set estado = pv_estado
      where codigo_acta = pn_codigo_acta;
    end if;      
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: DOCUMENTOS FIRMADOS : ' || sqlerrm;
  END P_GUARDA_ACTAS_BAN_FIRMADAS;

  --===========================================================
  --===========================================================
  PROCEDURE P_BUSCA_ACTAS(pv_tipo_busqueda     in varchar2,
                          pd_fecha_inicial     in date,
                          pd_fecha_final       in date,
                          pn_codigo_acta       in number,
                          pv_firma             in varchar2,
                          pv_firma_completa    in varchar2,
                          C_ACTAS              OUT ref_cursor,
                          pv_error             out varchar2)
  IS
  BEGIN
    if pv_firma = 'FG' then
      if pv_tipo_busqueda = 'FEC' then
        OPEN C_ACTAS FOR
          select cc.codigo_acta,
                 cc.codigo_acta_ger,
                 cc.observaciones,
                 cc.estado_acta,
                 cc.fecha_sistema,
                 cc.firma_completa,
                 (select count(*) 
                  from CRED_BANDEJAS_DOC_FIRMADOS
                  where codigo_acta = cc.codigo_acta
                  and firma = pv_firma
                  and estado = 'A')existe_firma
          from CRED_ACTAS_BANDEJAS_CAB cc
          where trunc(fecha_sistema) between pd_fecha_inicial and pd_fecha_final
          and cc.estado_acta = 'A'
          and cc.firma_completa = pv_firma_completa
          /*and cc.codigo_acta not in (select codigo_acta 
                                     from CRED_BANDEJAS_DOC_FIRMADOS
                                     where codigo_acta = cc.codigo_acta
                                     and firma = pv_firma)*/
          order by cc.fecha_sistema;
      end if;
        
      if pv_tipo_busqueda = 'ACT' then
        OPEN C_ACTAS FOR
          select cc.codigo_acta,
                 cc.codigo_acta_ger,
                 cc.observaciones,
                 cc.estado_acta,
                 cc.fecha_sistema,
                 cc.firma_completa,
                 (select count(*) 
                  from CRED_BANDEJAS_DOC_FIRMADOS
                  where codigo_acta = cc.codigo_acta
                  and firma = pv_firma
                  and estado = 'A')existe_firma
          from CRED_ACTAS_BANDEJAS_CAB cc
          where cc.codigo_acta = pn_codigo_acta
          and cc.estado_acta = 'A'
          and cc.firma_completa = pv_firma_completa
          /*and cc.codigo_acta not in (select codigo_acta 
                                     from CRED_BANDEJAS_DOC_FIRMADOS
                                     where codigo_acta = cc.codigo_acta
                                     and firma = pv_firma)*/
          order by cc.fecha_sistema;
      end if;
    end if;
    
    if pv_tipo_busqueda = 'DET' then
      OPEN C_ACTAS FOR
        select cab.codigo_acta_ger,
               cab.fecha_acta,
               cc.codigo_socio,
               f_nombre_socio(cc.codigo_socio) nombre_socio,
               det.numero_credito,  
               cc.codigo_sucursal, 
               f_sucursal(cc.codigo_sucursal) sucursal,
               f_producto(cc.codigo_producto, 2) tipo_credito, 
               cc.cant_soli,
               cc.cant_soli cantidad_aprobada,
               cc.num_cuotas, 
               codigo_perioc,  
              (select descripcion
              from CRED_PERIODICIDAD
              where codigo =  cc.codigo_perioc
              and codigo_empresa = 1)descripcion_periodo,
              cab.observaciones observaciones_cab,
              nvl((select cali_riesgo_titular from CRED_EQUIFAX_CALI_RIESGO where numero_credito=cc.numero_credito),0) calificacion, 
              cc.oficre, 
              f_nombre_usuario(cc.oficre) nombre_ofi_cred
        from CRED_ACTAS_BANDEJAS_CAB cab,
             CRED_ACTAS_BANDEJAS_DET det, 
             cred_creditos cc
        where cab.codigo_acta = det.codigo_acta
        and det.numero_credito=cc.numero_credito
        and cab.codigo_acta = pn_codigo_acta
        order by det.num_registro;
    end if;
      
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: BUSCA ACTAS: ' || sqlerrm;
  END P_BUSCA_ACTAS;

  --===========================================================
  --===========================================================
  PROCEDURE P_VALIDA_BANDEJAS(pv_codigo_bandeja       in varchar2,
                              pv_codigo_est_bandeja   in varchar2,
                              pn_numero_credito       in number,
                              pv_error                out varchar2)
  IS
    lv_credito_reestructurado   varchar2(1):=null;
  BEGIN
    begin
      select credito_reestructurado
      into lv_credito_reestructurado
      from cred_creditos
      where numero_credito = pn_numero_credito;
    exception when others then
      pv_error:= 'Exception BD: Busca tipo credito: ' || sqlerrm;
      return;
    end;
    
    if pv_codigo_bandeja = 'BA' then
      if pv_codigo_est_bandeja in('RF', 'RS') then
        if lv_credito_reestructurado not in ('E','F') then
          pv_error:= 'Solo se puede pasar creditos REESTRUCTURADOS y REFINANCIADOS a la bandeja de Generencia, por favor revisar.' 
                     || ' Nro.Credito: ' || pn_numero_credito || ' Tipo Credito: ' || lv_credito_reestructurado;
          return;
        else
          if (lv_credito_reestructurado = 'E' and pv_codigo_est_bandeja = 'RF') or (lv_credito_reestructurado = 'F' and pv_codigo_est_bandeja = 'RS') then
            pv_error:= 'El estado no corresponde al tipo de credito, por favor seleccionar el estado correcto para el credito.';
            return;
          end if;
        end if;
      else
        if lv_credito_reestructurado in ('E','F') then
          if pv_codigo_est_bandeja not in('RF', 'RS') then
            pv_error:= 'El Credito: ' || pn_numero_credito || ' no se puede cambiar de estado, tiene que pasar a la bandeja de gerencia.';
            return;
          end if;
        end if; 
      end if;
    end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: VALIDA BANDEJAS: ' || sqlerrm;
  END P_VALIDA_BANDEJAS;

  --===========================================================
  --===========================================================
  PROCEDURE P_LISTA_CREDITOS_BANDEJAS(pv_codigo_bandeja       in varchar2,
                                      pn_codigo_empresa       in number,
                                      C_CRED_BANDEJAS         out ref_cursor,
                                      pv_error                out varchar2)
  IS
  BEGIN
   OPEN C_CRED_BANDEJAS FOR
     SELECT  case when fecha_revision is null then fecha_credito 
             else fecha_revision 
             end as fecha_revision,
                         
             codigo_sucursal, 
             codigo_socio, 
             nombre_sucursal, 
             numero_credito, 
             fecha_credito, 
             cant_soli, 
             num_cuotas, 
             tasa_interes,
             estado_cred, 
             obs, 
             oficre, 
             codigo_moneda, 
             descripcion_moneda, 
             codigo_producto, 
             descrip_producto, 
             nombre_socio, 
             cedula_socio,
             periodicidad, 
             oficial_credito,
     CAUSAL_VINCULACION, DESC_CRED_VINC,
       nvl(( select orden 
             from cred_bandeja_orden_prod 
             where codigo_producto = tab.codigo_producto
           ),999) as orden,
                       
             f_dias_tramite_cred(tab.numero_credito) as dias_tramite
    FROM (
             select  ( select max(fecha) 
                       from cred_auditoria_estados_credito
                       where numero_credito = c.numero_credito
                       and estado_cred      = 'R'
                     ) as fecha_revision,
                                 
                       c.codigo_sucursal, 
                       c.codigo_socio,
                                   
                     ( select ag.nombre_agencia 
                       from VIMACOOP.sifv_agencias ag 
                       where ag.codigo_agencia = c.codigo_sucursal
                     ) as nombre_sucursal,
                                
                      c.numero_credito,
                      fecha_credito,
                      cant_soli,
                      num_cuotas,
                      tasa_interes,
                      b.estado_cred_bandeja estado_cred,
                      obs,
                      oficre,
                      codigo_moneda,
                                 
                    ( select descripcion_moneda from conf_monedas
                      where  codigo_moneda  = c.codigo_moneda
                      and    codigo_empresa = c.codigo_empresa
                    ) as descripcion_moneda,
                               
                      c.codigo_producto,
                    ( select descripcion from conf_productos
                      where  codigo_producto       = c.codigo_producto
                      and    codigo_act_financiera = 2
                      and    codigo_moneda         = c.codigo_moneda
                      and    codigo_empresa        = c.codigo_empresa
                    ) as descrip_producto,

                    ( select  case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                              else pnn.razon_social end
                      from VIMACOOP.pers_personas p
                           left join VIMACOOP.Pers_Personas_Naturales pn on pn.codigo_persona = p.codigo_persona
                           left join VIMACOOP.Pers_Personas_No_Naturales pnn on pnn.codigo_persona = p.codigo_persona
                      where p.codigo_persona = c.codigo_socio
                    ) as nombre_socio,

                    ( select p.numero_identificacion
                      from VIMACOOP.pers_personas p
                           left join VIMACOOP.Pers_Personas_Naturales pn on pn.codigo_persona = p.codigo_persona
                           left join VIMACOOP.Pers_Personas_No_Naturales pnn on pnn.codigo_persona = p.codigo_persona
                      where p.codigo_persona = c.codigo_socio
                    ) as cedula_socio,

                    ( select descripcion from cred_periodicidad
                      where codigo = c.codigo_perioc) as periodicidad,

                   ( select usu_apellidos || ' ' || usu_nombres  from ca_usuarios_sistema
                     where codigo_usuario = c.oficre
                     and codigo_empresa   = c.codigo_empresa) as oficial_credito,
                                 
                     c.CAUSAL_VINCULACION,
                        DECODE(CAUSAL_VINCULACION,'NV','NORMAL','VINCULADO') DESC_CRED_VINC
            from  cred_creditos c, 
                  CRED_CREDITOS_BANDEJAS b
            where c.numero_credito = b.numero_credito
            and c.codigo_empresa   = b.codigo_empresa 
            and c.codigo_empresa   = pn_codigo_empresa
            and b.estado_cred_bandeja in (select codigo_est_ban
                                          from CRED_RELA_ESTADOS_BANDEJA
                                          where codigo_bandeja = pv_codigo_bandeja
                                          and estado = 'A')
         ) tab
    ORDER BY orden,fecha_revision; 
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: LISTA CREDITOS BANDEJAS: ' || sqlerrm;
  END P_LISTA_CREDITOS_BANDEJAS;

  --===========================================================
  --===========================================================
  PROCEDURE P_LISTA_OBS_BANDEJAS(pn_numero_credito       in number,
                                 C_OBSERVACIONES         out ref_cursor,
                                 pv_error                out varchar2)
  IS
  BEGIN
    OPEN C_OBSERVACIONES FOR
      select cb.cod_cred_bandeja,
             cb.numero_credito,
             cb.codigo_bandeja,
             ban.descripcion descrip_bandeja,
             cb.estado_cred_bandeja,
             cb.observaciones,
             cb.codigo_sucursal,
             cb.codigo_usuario,
             cb.fecha_registro
      from CRED_HITORIAL_CRED_BANDEJAS cb,
           CRED_BANDEJAS ban
      where cb.numero_credito = pn_numero_credito
      and cb.codigo_bandeja = ban.codigo_bandeja
      order by cb.fecha_registro;
   
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: OBSERVACIONES BANDEJAS: ' || sqlerrm;
  END P_LISTA_OBS_BANDEJAS;
 
  --===========================================================
  --===========================================================
  PROCEDURE P_BUSCA_CERTIFICADO_USUARIO(pn_codigo_usuario       in number,
                                        pn_codigo_sucursal      in number,
                                        pv_firma                in varchar2,
                                        C_CERTIFICADO           out ref_cursor,
                                        pv_error                out varchar2)
  IS
     lv_codigo_rol   varchar2(20):=null;
  BEGIN
    select codigo_rol
    into lv_codigo_rol
    from sifv_usuarios_roles
    where codigo_usuario = pn_codigo_usuario
    and codigo_sucursal = pn_codigo_sucursal;
    
    if pv_firma = 'FG' then
      if lv_codigo_rol = 'GERENCIA' and pv_firma = 'FG' then
        OPEN C_CERTIFICADO FOR
          select archivo_firma, clave
          from cred_firmas_acta
          where codigo_usuario = pn_codigo_usuario;
      else
        pv_error:= 'Usuario no tiene permisos para generar la firma.';
        return;
      end if;
    end if;
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: FIRMAS USUARIOS: ' || sqlerrm;
  END P_BUSCA_CERTIFICADO_USUARIO;

  --===========================================================
  --===========================================================
  PROCEDURE P_BUSCA_DOC_BAN_FIRMADOS(pn_codigo_acta    in number,
                                     pv_firma          in varchar2,
                                     pn_existe_act     out number,
                                     C_DOCUMENTO       out ref_cursor,
                                     pv_error          out varchar2)
  IS
     ln_existe_doc     number:=0;
  BEGIN    
    select count(*)
    into ln_existe_doc
    from CRED_BANDEJAS_DOC_FIRMADOS df
    where df.codigo_acta = pn_codigo_acta
    and df.firma = pv_firma
    and estado = 'A';
    
    pn_existe_act:=ln_existe_doc;
    
    if ln_existe_doc = 0 then
      pv_error:= 'No existe ningun documento firmado.';
      return;
    end if;
    
    OPEN C_DOCUMENTO FOR
      select df.codigo_acta,
             df.firma,
             df.documento,
             df.estado
      from CRED_BANDEJAS_DOC_FIRMADOS df
      where df.codigo_acta = pn_codigo_acta
      and df.firma = pv_firma
      and estado = 'A';
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: FIRMA USUARIO  DOCUMENTOS: ' || sqlerrm;
  END P_BUSCA_DOC_BAN_FIRMADOS;
 
end PK_BANDEJA_CREDITOS;
/
