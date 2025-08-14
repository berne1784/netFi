create or replace package PK_CONTABILIZACION_MASIVA is

  -- Author  : USER
  -- Created : 4/2/2025 11:33:27
  -- Purpose : 
  
  TYPE ref_cursor IS REF CURSOR;
  
  PROCEDURE P_GUARDA_CAB_CONTA_MASIVA(pv_accion               in varchar2,
                                      pn_tip_doc_codigo       in number,
                                      pd_com_fecha            in date,
                                      pv_com_concepto         in varchar2,
                                      pv_estado               in varchar2,
                                      pn_codigo_empresa       in number,
                                      pn_codigo_agencia       in number,
                                      pn_codigo_sucursal      in number,
                                      pn_codigo_usuario       in number,
                                      pv_nombre_maquina       in varchar2,
                                      pn_codigo_conta_masiva  in out number,
                                      pv_error                out varchar2);
                                      
  --==================================================
  --==================================================
  PROCEDURE P_GUARDA_DET_CONTA_MASIVA(pn_codigo_conta_masiva    in number,
                                      pn_codigo_sucursal        in number,
                                      pv_cue_codigo             in varchar2,
                                      pv_com_concepto           in varchar2,
                                      pv_com_cred_deb           in varchar2,
                                      pn_com_valor              in number,
                                      pn_num_registro           in number,
                                      pv_error                  out varchar2);
                                      
  --==================================================
  --==================================================
  PROCEDURE P_BUSCA_CARGA_MASIVA(pv_tipo_busqueda         in varchar2,
                                 pn_codigo_conta_masiva   in number,
                                 pd_fecha_inicial         in date,
                                 pd_fecha_final           in date,
                                 pv_estado                in varchar2,
                                 pv_error                 out varchar2,
                                 C_DATOS                  out ref_cursor);
                                 
  --==================================================
  --==================================================
  PROCEDURE P_GENERA_COMPROBANTES_MASIVO(pn_codigo_conta_masiva   in number,
                                         pn_codigo_usuario        in number,
                                         pn_per_codigo            in number,
                                         pn_codigo_empresa        in number,
                                         pn_codigo_agencia        in number,
                                         pn_codigo_sucursal       in number,
                                         pv_nombre_maquina        in varchar2,
                                         pv_error                 out varchar2);

end PK_CONTABILIZACION_MASIVA;
/
create or replace package body PK_CONTABILIZACION_MASIVA is

  PROCEDURE P_GUARDA_CAB_CONTA_MASIVA(pv_accion               in varchar2,
                                      pn_tip_doc_codigo       in number,
                                      pd_com_fecha            in date,
                                      pv_com_concepto         in varchar2,
                                      pv_estado               in varchar2,
                                      pn_codigo_empresa       in number,
                                      pn_codigo_agencia       in number,
                                      pn_codigo_sucursal      in number,
                                      pn_codigo_usuario       in number,
                                      pv_nombre_maquina       in varchar2,
                                      pn_codigo_conta_masiva  in out number,
                                      pv_error                out varchar2)
  IS
    ln_codigo_conta_masiva   number:=0;
    ln_existe                number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      select count(*)
      into ln_existe 
      from CON_CABECERA_CONTA_MASIVA
      where codigo_conta_masiva = pn_codigo_conta_masiva;
      
      if ln_existe = 0 then
        select nvl(max(codigo_conta_masiva),0) + 1
        into ln_codigo_conta_masiva
        from CON_CABECERA_CONTA_MASIVA;
        
        insert into CON_CABECERA_CONTA_MASIVA
        values(ln_codigo_conta_masiva,-- NUMBER not null,
               pn_tip_doc_codigo,--      NUMBER(10),
               pd_com_fecha,--           DATE,
               pv_com_concepto,--        VARCHAR2(1000),
               pv_estado,--              VARCHAR2(1),
               pn_codigo_empresa,--      NUMBER(4),
               pn_codigo_agencia,--      NUMBER(4),
               pn_codigo_sucursal,--     NUMBER(4),
               pn_codigo_usuario,--      NUMBER(5),
               pv_nombre_maquina,--     VARCHAR2(200),
               sysdate,-- fecha_registra      DATE,
               null,--codigo_age_act      NUMBER(4),
               null,--codigo_suc_act      NUMBER(4),
               null,--codigo_usu_act      NUMBER(5),
               null,--nombre_maquina_act  VARCHAR2(200),
               null--fecha_actualiza     DATE
              );
        pn_codigo_conta_masiva:=ln_codigo_conta_masiva;
      else
        delete from CON_DETALLE_CONTA_MASIVA
        where codigo_conta_masiva = pn_codigo_conta_masiva;
        
        update CON_CABECERA_CONTA_MASIVA
        set tip_doc_codigo = pn_tip_doc_codigo,--      NUMBER(10),
            com_fecha = pd_com_fecha,--           DATE,
            com_concepto = pv_com_concepto,--        VARCHAR2(1000),
            estado = pv_estado,--              VARCHAR2(1),
            codigo_agencia = pn_codigo_agencia,--      NUMBER(4),
            codigo_sucursal = pn_codigo_sucursal,--     NUMBER(4),
            codigo_usuario = pn_codigo_usuario,--      NUMBER(5),
            nombre_maquina = pv_nombre_maquina
        where codigo_conta_masiva = pn_codigo_conta_masiva;
      end if;      
    else
      ln_existe:=0;
      
      select count(*)
      into ln_existe
      from CON_CABECERA_CONTA_MASIVA cab
      where cab.codigo_conta_masiva = pn_codigo_conta_masiva
      and cab.estado in ('G');
      
      if ln_existe > 0 then
        pv_error:='No se puede eliminar una carga generada.';
        return;
      end if;
    
      update CON_CABECERA_CONTA_MASIVA
      set estado = pv_estado,--              VARCHAR2(1),
          codigo_age_act = pn_codigo_agencia,--      NUMBER(4),
          codigo_suc_act = pn_codigo_sucursal,--     NUMBER(4),
          codigo_usu_act = pn_codigo_usuario,--    NUMBER(5),
          nombre_maquina_act = pv_nombre_maquina,--  VARCHAR2(200),
          fecha_actualiza = current_date --    DATE
      where codigo_conta_masiva = pn_codigo_conta_masiva;
    end if;      
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD GENERAL: Guarda Cabecera Contabilizacion Masiva' || sqlerrm;
  END P_GUARDA_CAB_CONTA_MASIVA;
  
  --==================================================
  --==================================================
  PROCEDURE P_GUARDA_DET_CONTA_MASIVA(pn_codigo_conta_masiva    in number,
                                      pn_codigo_sucursal        in number,
                                      pv_cue_codigo             in varchar2,
                                      pv_com_concepto           in varchar2,
                                      pv_com_cred_deb           in varchar2,
                                      pn_com_valor              in number,
                                      pn_num_registro           in number,
                                      pv_error                  out varchar2)
  IS
  ln_existe               number:=0;
  BEGIN    
   BEGIN
       SELECT count(*)
        into ln_existe
       FROM CON_PLAN 
       WHERE CUE_CODIGO = pv_cue_codigo
       AND PER_CODIGO = to_char(current_date,'yyyy') 
       and codigo_sucursal =pn_codigo_sucursal;

       IF ln_existe= 0 THEN 
        pv_error:='No existe cuenta '||pv_cue_codigo||' en el plan de cuentas....!!!'||' Sucursal:  '||pn_codigo_sucursal;
        RETURN;
       END IF;
    EXCEPTION  WHEN OTHERS THEN 
       pv_error:='EXCEPTION BUSCA CUENTAS: '||pv_cue_codigo|| SQLERRM;
       RETURN;
    END;
     
  
    insert into CON_DETALLE_CONTA_MASIVA
    values(pn_codigo_conta_masiva,-- NUMBER not null,
           pn_codigo_sucursal,--     NUMBER(4) not null,
           pv_cue_codigo,--          VARCHAR2(30) not null,
           pv_com_concepto,--        VARCHAR2(1000),
           pv_com_cred_deb,--        VARCHAR2(1),
           pn_com_valor,--           NUMBER(16,2),
           null,--          VARCHAR2(15),
           pn_num_registro --        NUMBER
          );
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD GENERAL: Guarda Detalle Contabilizacion Masiva' || sqlerrm;
  END P_GUARDA_DET_CONTA_MASIVA;

  --==================================================
  --==================================================
  PROCEDURE P_BUSCA_CARGA_MASIVA(pv_tipo_busqueda         in varchar2,
                                 pn_codigo_conta_masiva   in number,
                                 pd_fecha_inicial         in date,
                                 pd_fecha_final           in date,
                                 pv_estado                in varchar2,
                                 pv_error                 out varchar2,
                                 C_DATOS                  out ref_cursor)
  IS
  BEGIN
    if pv_tipo_busqueda = 'CAB' then
      OPEN C_DATOS FOR
        select cm.codigo_conta_masiva,
               cm.tip_doc_codigo,
               (select td.tip_doc_descripcion
                from con_tipodocumentos td
                where td.tip_doc_codigo = cm.tip_doc_codigo
                and td.per_codigo=2024 
                and td.codigo_empresa=1 
                and td.codigo_sucursal=1 
                and td.codigo_agencia=1 
                and td.mon_codigo=1) tip_doc_descripcion,
               cm.com_fecha,
               cm.com_concepto,
               cm.estado,
               cm.codigo_sucursal,
               cm.codigo_usuario,
               cm.fecha_registra 
        from CON_CABECERA_CONTA_MASIVA cm
        where cm.estado = pv_estado
        and trunc(cm.fecha_registra) between pd_fecha_inicial and pd_fecha_final
        order by cm.codigo_conta_masiva;
      end if;
      
      if pv_tipo_busqueda = 'DET' then
        OPEN C_DATOS FOR
          select cm.codigo_conta_masiva,
                 cm.codigo_sucursal,
                 f_nombre_sucursal(cm.codigo_sucursal) nombre_sucursal,
                 cm.cue_codigo,
                 cm.com_concepto,
                 cm.com_cred_deb,
                 cm.com_valor,
                 nvl(cm.com_numero,'SIN CONTABILIZAR') com_numero,
                 cm.num_registro
          from CON_DETALLE_CONTA_MASIVA cm
          where cm.codigo_conta_masiva = pn_codigo_conta_masiva
          order by cm.num_registro;
      end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD GENERAL: Guarda Detalle Contabilizacion Masiva' || sqlerrm;
  END P_BUSCA_CARGA_MASIVA;

  --==================================================
  --==================================================
  PROCEDURE P_GENERA_COMPROBANTES_MASIVO(pn_codigo_conta_masiva   in number,
                                         pn_codigo_usuario        in number,
                                         pn_per_codigo            in number,
                                         pn_codigo_empresa        in number,
                                         pn_codigo_agencia        in number,
                                         pn_codigo_sucursal       in number,
                                         pv_nombre_maquina        in varchar2,
                                         pv_error                 out varchar2)
  IS
    lv_numerocom     varchar2(30):='NEW';
    lv_mensaje       varchar2(32000):=null;
    ln_snret         number:=0;
    ln_existe        number:=0;
    ln_codigo_sucursal  number:=0;
    lv_conta_concepto   varchar2(1000):=null;
    --
    ln_valor_d          number(16,2):=0;
    ln_valor_c          number(16,2):=0;
    LN_DIFERENCIAS      number(16,2):=0;
  BEGIN
    select count(*)
    into ln_existe
    from CON_CABECERA_CONTA_MASIVA cab
    where cab.codigo_conta_masiva = pn_codigo_conta_masiva
    and cab.estado not in ('N');
    
    if ln_existe > 0 then
      pv_error:='La carga ' || pn_codigo_conta_masiva || ' ya se encuentra generada.' ;
      return;
    end if;
    
    BEGIN
      select SUM(M.COM_VALOR) 
      INTO ln_valor_d
      from CON_DETALLE_CONTA_MASIVA M 
      WHERE M.CODIGO_CONTA_MASIVA = pn_codigo_conta_masiva
      AND M.COM_CRED_DEB = 'D';
       
      select SUM(M.COM_VALOR) 
      INTO ln_valor_c
      from CON_DETALLE_CONTA_MASIVA M 
      WHERE M.CODIGO_CONTA_MASIVA = pn_codigo_conta_masiva
      AND M.COM_CRED_DEB = 'C';
       
      SELECT ln_valor_c - ln_valor_d 
      INTO LN_DIFERENCIAS
      FROM DUAL;
    EXCEPTION  WHEN OTHERS THEN 
      pv_error:='EXCEPTION VALIDA CUADRE CONTABILIZA: '||pn_codigo_conta_masiva|| SQLERRM;
      RETURN;
    END;
    
    IF LN_DIFERENCIAS <> 0 THEN 
      pv_error:= 'No se puede contabilizar ya que existe descuadre con el archivo cargado';
      return;
    END IF;
        
    FOR CONTA IN (select cm.codigo_conta_masiva,
                         cm.codigo_sucursal,
                         cab.com_concepto,
                         cab.tip_doc_codigo,
                         cab.com_fecha
                  from CON_DETALLE_CONTA_MASIVA cm,
                     CON_CABECERA_CONTA_MASIVA cab
                  where cm.codigo_conta_masiva = pn_codigo_conta_masiva
                  and cm.codigo_conta_masiva = cab.codigo_conta_masiva
                  and cab.estado = 'N'
                  group by cm.codigo_sucursal, cm.codigo_conta_masiva, cab.com_concepto, 
                          cab.tip_doc_codigo, cab.com_fecha)
    LOOP
      begin
        lv_numerocom:='NEW';
        ln_codigo_sucursal:= conta.codigo_sucursal;
        lv_conta_concepto:=conta.com_concepto;
        PK_CONTABILIDAD.ingmodelicomprobantes (pn_codigo_usuario,-- in number,
                                                conta.tip_doc_codigo,-- codigotipodoc     IN numeric,
                                                1,--codigomenada      IN numeric,
                                                lv_numerocom,--numerocom         IN OUT varchar2,
                                                conta.com_concepto,-- conceptocom       IN varchar2,
                                                conta.com_concepto,--funetecom         IN varchar2,
                                                pn_codigo_usuario,--contabilizadocom  IN numeric,
                                                pn_codigo_usuario,--revisadocom       IN numeric,
                                                '.',--benificiariocom   IN varchar2,
                                                '.',--facturacom        IN varchar2,
                                                0,--codigobanco1      IN numeric,
                                                '.',--chequecom         IN varchar2,
                                                '.',--numerocue         IN varchar2,
                                                '.',--cliprovcom        IN varchar2,
                                                '.',-- notrancom         IN varchar2,
                                                conta.com_fecha,-- fechacom          IN date,
                                                'M',-- estadocom         IN varchar2,
                                                pn_per_codigo,-- codigoperiodo     IN numeric,
                                                pn_codigo_empresa,--codigoempresa     IN numeric,
                                                conta.codigo_sucursal,-- codigosucursal    IN numeric,
                                                1,--codigoagencia     IN numeric,
                                                'GRABAR',--tipo              IN varchar2,
                                                lv_mensaje,--           OUT varchar2,
                                                pv_error, --          out varchar2,
                                                ln_snret --             OUT numeric
                                                );
        if pv_error is not null then
          pv_error:= 'ERROR GUARDAR CABECERA COMPROBANTES: SUCURSAL: ' || conta.codigo_sucursal ||  ' '  || pv_error;
          return;
        end if;
      Exception when others then
        pv_error:= 'Exeption GENERA CABECETA COMPROBANTES: SUCURSAL: ' || conta.codigo_sucursal  || sqlerrm;
        return;
      end;
         
      begin
        update CON_CABECERA_CONTA_MASIVA
        set estado = 'G',--              VARCHAR2(1),
            codigo_age_act = pn_codigo_agencia,--      NUMBER(4),
            codigo_suc_act = pn_codigo_sucursal,--     NUMBER(4),
            codigo_usu_act = pn_codigo_usuario,--    NUMBER(5),
            nombre_maquina_act = pv_nombre_maquina,--  VARCHAR2(200),
            fecha_actualiza = current_date --    DATE
        where codigo_conta_masiva = pn_codigo_conta_masiva;
      exception when others then
        pv_error:= 'Exception UPDATE CAB.CONTA MASIVA: ' || sqlerrm;
        return;
      end;
         
      for det in (select cm.codigo_conta_masiva,
                         cm.codigo_sucursal,
                         cm.cue_codigo,
                         cm.com_concepto,
                         cm.com_cred_deb,
                         cm.com_valor,
                         cm.num_registro
                  from CON_DETALLE_CONTA_MASIVA cm
                  where cm.codigo_conta_masiva = pn_codigo_conta_masiva
                  and cm.codigo_sucursal = ln_codigo_sucursal
                  order by cm.num_registro)
       loop
         begin
         PK_CONTABILIDAD.ingdetallecomprobantes(lv_numerocom,--numerocom in varchar2,
                                                1,--codigomenada IN numeric,
                                                pn_per_codigo,--codigoperiodo IN numeric,
                                                1,--codigoempresa IN numeric,
                                                1,--codigoagencia IN numeric,
                                                det.codigo_sucursal,--codigosucursal IN numeric,
                                                'N',--reingreso IN varchar2,
                                                3,--codigotipocue IN numeric,
                                                det.cue_codigo,-- codigocue IN varchar2,
                                                det.com_concepto,-- conceptocomdet IN varchar2,
                                                det.com_cred_deb,-- credevcom IN varchar2,
                                                det.com_valor,-- valorcom IN numeric,
                                                'N',--compromisocom IN varchar2,
                                                'N',--devengacom IN varchar2,
                                                'N',--devenincom IN varchar2,
                                                1--indice in numeric
                                                );
         exception when others then
           pv_error:= 'Exeption GENERA DETALLE COMPROBANTES: SUCURSAL: ' || det.codigo_sucursal  || sqlerrm;
           return;
         end;
             
         begin
           update CON_DETALLE_CONTA_MASIVA
           set com_numero = lv_numerocom
           where codigo_conta_masiva = det.codigo_conta_masiva
           and codigo_sucursal = det.codigo_sucursal
           and num_registro = det.num_registro;
         exception when others then
           pv_error:= 'Exception UPDATE DET.CONTA MASIVA:' || sqlerrm;
           return;
         end;
       end loop;
     END LOOP;
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD GENERAL: Guarda Detalle Contabilizacion Masiva' || sqlerrm;
  END P_GENERA_COMPROBANTES_MASIVO;

end PK_CONTABILIZACION_MASIVA;
/
