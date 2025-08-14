create or replace package PK_ADMIN_LICITUD is

  -- Author  : JOSE VILLALTA
  -- Created : 6/9/2020 5:00:34 PM
  -- Purpose : Autenticacion y autorizacion en la app y web.
  
  -- Public type declarations
  TYPE ref_cursor IS REF CURSOR;
  
  -- Excepciones
  Pn_excep_restriccion_unica  EXCEPTION;
  PRAGMA EXCEPTION_INIT(Pn_excep_restriccion_unica, -1);
  
  Pn_excep_clave_foranea exception;
  pragma exception_init(Pn_excep_clave_foranea, -2291);
  
  Pn_excep_restriccion_violada EXCEPTION;
  PRAGMA EXCEPTION_INIT(Pn_excep_restriccion_violada, -2290);


  -----------------------------------------------------------
  PROCEDURE P_GENERA_LICITUD(Pv_modulo             IN VARCHAR2,
                             Pn_codigo_socio       IN NUMBER,
                             Pn_codigo_producto    IN NUMBER,
                             Pn_codigo_transaccion IN NUMBER,
                             Pn_codigo_concepto    IN NUMBER,
                             Pn_Codigo_Moneda      IN NUMBER,
                             Pn_codigo_movimiento  IN NUMBER,
                             Pn_Codigo_Empresa     IN NUMBER,
                             Pn_Codigo_Usuario     IN NUMBER,
                             Pn_codigo_sucursal    IN NUMBER,
                             Pn_codigo_soc_origen  IN NUMBER, 
                             Pv_Mensaje            OUT varchar2,
                             Pv_Error              OUT VARCHAR2);

  -----------------------------------------------------------
  PROCEDURE P_IMPRIME_LICITUD(Pn_codigo_socio       IN NUMBER,
                              Pn_Codigo_Usuario     IN NUMBER,
                              Pn_codigo_sucursal    IN NUMBER,
                              Pn_secuencia          IN NUMBER,
                              Pv_Error              OUT VARCHAR2);                             

  -----------------------------------------------------------
PROCEDURE P_BUSCA_LICITUD(pv_tipo_busqueda      in varchar2,
                             pv_filtro             in varchar2,
                             pd_fecha_inicial      in date,
                             pd_fecha_final        in date,
                             pv_estado             in varchar2,
                             pn_codigo_sucursal    in number,
                             pn_tipo_agencia       in varchar2,
                             pn_codigo_usuario     in number,
                             c_datos               out ref_cursor,
                             Pv_Error              out varchar2);

  -----------------------------------------------------------
  PROCEDURE P_CREDITOS_OTROGADOS(Pn_codigo_socio       IN NUMBER,
                                 Pn_cuen_numero_cuenta IN NUMBER, 
                                 Pn_total_credito      OUT NUMBER,
                                 Pv_Error              OUT VARCHAR2);    
                                 
    PROCEDURE P_GRABA_LICITUD(   Pn_CUEN_NUMERO_CUENTA         in number,
                                 Pn_SALDO_TRANSA               in number,
                                 Pd_MOVI_FECHA_IMPRESION       in date,
                                 Pn_CODIGO_MONEDA              in number,
                                 Pn_CODIGO_EMPRESA             in number,
                                 Pn_CODIGO_SOCIO               in number,
                                 Pn_CODIGO_USUARIO             in number,
                                 Pn_CODIGO_SUCURSAL            in number,
                                 Pn_CODIGO_AGENCIA             in number,
                                 Pv_NOMBRE_REALTRANSAC         in varchar2,
                                 Pv_DIRECC_REALTRANSAC         in varchar2,
                                 Pn_CI_RUC_REALTRANSAC         in varchar2,
                                 Pv_CIUDAD_REALTRANSAC         in varchar2,
                                 Pv_TELEF_REALTRANSAC          in varchar2,
                                 Pv_COD_OCUP_REALTRANSAC       in varchar2,
                                 Pv_COD_OCUP_PRIN_REALTRANSAC  in varchar2,
                                 Pv_COD_DEST_DET_REALTRANSAC   in varchar2,
                                 Pv_COD_PROF_REALTRANSAC       in varchar2,-- profesion
                                 Pv_LUG_TRAB_REALTRANSAC       in varchar2,
                                 Pv_DIREC_TRAB_REALTRANSAC     in varchar2,
                                 Pv_ORIGEN_FONDOS              in varchar2,
                                 Pv_UTLIZACION_FONDOS          in varchar2,
                                 PN_SECUENCIA                  in number,
                                 PN_COD_FONDOS_DESTINO         in number,
                                 PN_COD_FONDS_PROVE            in number,
                                 Pv_ORIGEN_FONDOS_OTROS        in varchar2,
                                 Pv_UTLIZACION_FONDOS_OTROS    in varchar2, 
                                 Pv_TIPO_IDEN_REALTRANSAC      in varchar2, 
                                 pv_mismo_ingreso              in varchar2,
                                 pv_descripcion_nuevo_ingreso  in varchar2,                           
                                 Pv_CodigoError                out Varchar2);  
                                 
    PROCEDURE P_OBTIENE_PERSONA_IMAGEN( Pn_Codigo_Empresa    in number,
                                        Pv_Filtro_Cedula     IN VARCHAR2,                                  
                                        C_OBTIENE_DATOS      out ref_cursor); 
                                 
    PROCEDURE P_GRABA_LICITUD_ORIGEN ( Pn_secuencia                  in number,
                                       Pn_CUEN_NUMERO_CUENTA         in number,
                                       Pv_VVplaca                    VARCHAR2,
                                       Pv_VVmarca                    in varchar2,
                                       Pv_VVmodelo                   in varchar2,
                                       Pv_VVanio                     in varchar2,
                                       Pv_VItipo                     in varchar2,
                                       Pv_VIdireccion                in varchar2,
                                       Pv_VIduenio                   in varchar2,
                                       Pv_Gremesadora                in varchar2,
                                       Pv_Gpais_proc                 in varchar2,
                                       Pv_Gnombre_remi               in varchar2,
                                       Pv_Llugar_trabajo             in varchar2,
                                       Pv_Ltiempo_aho                in varchar2,
                                       Pv_Lubicacion_aho             in varchar2,
                                       Pv_Hantecesor                 in varchar2,
                                       Pv_Potorgante                 in varchar2,
                                       Pv_Ddeudor                    in varchar2,
                                       Pv_COMPRADOR                  in varchar2,
                                       Pv_PARENTESCO                 in varchar2,
                                       Pv_MOTIVO                     in varchar2,
                                       
                                       pv_actividad_eco_nego         in varchar2,
                                       pv_lugar_negocio              in varchar2,
                                       pv_periodo_venta              in varchar2,
                                       pv_ins_mant_inversion         in varchar2,
                                       pv_nombre_prestamista         in varchar2,
                                       
                                       Pv_CodigoError                out Varchar2); 
  
  PROCEDURE P_GRABA_RECHAZO_LICITUDES_APP_WEB(Pn_codigo_empresa in number,
                                                 Pn_Codigo_Socio   in number,
                                                 pv_esRechazo      in varchar2,
                                                 pv_Dispositivo    in varchar2,
                                                 Pv_error          out varchar2);
                                                 
  PROCEDURE P_VERIFICA_LICITUDES_APP_WEB(Pn_codigo_empresa in number,
                                                 Pn_Codigo_Socio   in number,
                                                 Pn_NumeroLicitudes out number,
                                                 Pv_Forzar out varchar2,
                                                 Pv_Mensaje        out varchar2,
                                                 Pv_error          out varchar2);
                                                                                      
  PROCEDURE P_OBTIENE_LICITUDES_APP_WEB(pn_codigo_socio           in number,
                                        c_datos               out ref_cursor,
                                        Pv_CodigoError        out varchar2);
                                           
  PROCEDURE P_GRABA_LICITUD_APP_WEB(PN_SECUENCIA               in number,
                                 Pn_CODIGO_SOCIO               in number,
                                 Pv_ORIGEN_FONDOS              in varchar2,
                                 Pv_UTLIZACION_FONDOS          in varchar2,
                                 PN_COD_FONDOS_DESTINO         in number,
                                 PN_COD_FONDS_PROVE            in number,
                                 Pv_ORIGEN_FONDOS_OTROS        in varchar2,
                                 Pv_UTLIZACION_FONDOS_OTROS    in varchar2,
                                 Pn_CODIGO_EMPRESA             in number,
                                 Pv_CodigoError                out Varchar2);  
                                 
  PROCEDURE P_REPORTE_LICITUD           (pv_tipo_busqueda      in varchar2,
                                         pv_filtro             in varchar2,
                                         pd_fecha_inicial      in date,
                                         pd_fecha_final        in date,
                                         pv_estado             in varchar2,
                                         pn_codigo_sucursal    in number,
                                         pn_tipo_agencia       in varchar2,
                                         c_datos               out ref_cursor,
                                         Pv_Error              out varchar2);   
                                       
  PROCEDURE P_PERMISOS_LICITUD_USU(  pn_codigo_empresa      in number,
                                     pn_codigo_usuario      in number,
                                     pv_codigo_rol          in varchar2,                                  
                                     c_datos                out ref_cursor,
                                     Pv_Error               out varchar2)   ; 
                                     
    PROCEDURE P_GRABA_LICITUD_ORI_MOD   (Pn_secuencia                  in number,
                                         Pn_cuen_numero_cuenta         in number,
                                         Pn_codigo_usuario             in number,
                                         Pn_codigo_sucursal            in number,
                                         Pn_codigo_origen_fondos       in number,
                                         Pv_VVplaca                    VARCHAR2,
                                         Pv_VVmarca                    in varchar2,
                                         Pv_VVmodelo                   in varchar2,
                                         Pv_VVanio                     in varchar2,
                                         Pv_VItipo                     in varchar2,
                                         Pv_VIdireccion                in varchar2,
                                         Pv_VIduenio                   in varchar2,
                                         Pv_Gremesadora                in varchar2,
                                         Pv_Gpais_proc                 in varchar2,
                                         Pv_Gnombre_remi               in varchar2,
                                         Pv_Llugar_trabajo             in varchar2,
                                         Pv_Ltiempo_aho                in varchar2,
                                         Pv_Lubicacion_aho             in varchar2,
                                         Pv_Hantecesor                 in varchar2,
                                         Pv_Potorgante                 in varchar2,
                                         Pv_Ddeudor                    in varchar2,
                                         Pv_COMPRADOR                  in varchar2,
                                         Pv_PARENTESCO                 in varchar2,
                                         Pv_MOTIVO                     in varchar2,
                                         pv_actividad_eco_nego         in varchar2,
                                         pv_lugar_negocio              in varchar2,
                                         pv_periodo_venta              in varchar2,
                                         pv_ins_mant_inversion         in varchar2,
                                         pv_nombre_prestamista         in varchar2, 
                                         Pv_CodigoError                out Varchar2);
                                         
  PROCEDURE P_VALIDA_TRANSAC_ACUMULADAS(Pn_codigo_socio       IN NUMBER,
                                        ln_cuen_numero_cuenta in number,
                                        ln_codigo_producto    in number,
                                        Pv_fecha_inicial      IN VARCHAR2,
                                        Pv_deb_cred           IN VARCHAR2,
                                        Pn_cod_movi_ult_licit IN NUMBER,
                                        Pn_acumula_transa     OUT NUMBER, 
                                        Pv_Error              OUT VARCHAR2) ; 
                                         
  PROCEDURE P_OBTIENE_ULT_LICITUD(Pn_codigo_socio       IN NUMBER,
                                  Pv_debito_credito     IN VARCHAR2,
                                  Pv_control            IN VARCHAR2, --agregado el parametro el 29/08/2022 para que saque la ultima licitud de acuerdo al tipo de control
                                  Pv_fecha_incial       OUT VARCHAR2,
                                  Pv_modulo             OUT VARCHAR2,
                                  Pn_cod_movi_ult_lic   OUT NUMBER,
                                  Pv_Error              OUT VARCHAR2);                       

  --==============================================================================
  --==============================================================================
  PROCEDURE P_VERIFICA_PERSONA_REALIZA_TRANSA(pn_codigo_movimiento    in number,
                                              pv_realiza_licitud      out varchar2,
                                              Pv_Error                OUT VARCHAR2);

  --==============================================================================
  --==============================================================================
  PROCEDURE P_GUARDA_LICITUD_DESTINO(pv_accion                   in varchar2,
                                     pn_secuencia                in number,
                                     pn_cuen_numero_cuenta       in number,
                                     pv_inv_prod_servicio        in varchar2,
                                     pv_adq_equipo_maquinaria    in varchar2,
                                     pv_pago_publicidad          in varchar2,
                                     pv_sueldo                   in varchar2,
                                     pv_bonificaciones           in varchar2,
                                     pv_decimo_xiii              in varchar2,
                                     pv_decimo_xiv               in varchar2,
                                     pv_error                    OUT VARCHAR2);

  --==============================================================================
  --==============================================================================
  PROCEDURE P_REPORTE_LICITUD_FONDOS(pv_tipo_busqueda           in varchar2,
                                     pd_fecha_inicial           in date,
                                     pd_fecha_final             in date,
                                     pn_codigo_sucursal         in number,
                                     pn_codigo_usuario          in number,
                                     C_LICITUDES                out ref_cursor,
                                     pv_error                   OUT VARCHAR2);
                                    
end PK_ADMIN_LICITUD;
/
create or replace package body PK_ADMIN_LICITUD is


  ----------------------------------------------------------- 
  PROCEDURE P_GENERA_LICITUD(Pv_modulo             IN VARCHAR2,
                             Pn_codigo_socio       IN NUMBER,
                             Pn_codigo_producto    IN NUMBER,
                             Pn_codigo_transaccion IN NUMBER,
                             Pn_codigo_concepto    IN NUMBER,
                             Pn_Codigo_Moneda      IN NUMBER,
                             Pn_codigo_movimiento  IN NUMBER,
                             Pn_Codigo_Empresa     IN NUMBER,
                             Pn_Codigo_Usuario     IN NUMBER,
                             Pn_codigo_sucursal    IN NUMBER,
                             Pn_codigo_soc_origen  IN NUMBER, 
                             Pv_Mensaje            OUT varchar2,
                             Pv_Error              OUT VARCHAR2) 
  IS
    lv_fecha_inicial         varchar2(20):=to_char(trunc(sysdate,'MM'),'dd/mm/yyyy hh24:mi:ss');
    ln_total_transa_mes      number:=0;
    ln_valor_restar_banred   number:=0;
    ln_acumula_transa_mes    number:=0;
    ln_cuen_numero_cuenta    number:=0; 
    ln_codigo_producto       number:=0; 
    lv_abreviado             varchar2(50);
    ln_saldo_transa          number:=0;
    lv_fecha_ult_licitud     varchar2(20):=null;
    ln_techo_licitud         number:=5000;
    lv_fecha                 varchar2(20):=null;
    ln_secuencia             number:=0;
    ln_total_transa_cony     number:=0;
    Ln_codigo_socio_cony     number:=0;
    Ln_codigo_socio          number:=Pn_codigo_socio;
    Ln_cuenta_origen         number:=0; 
    Ln_producto_origen       number:=0;
    ln_socio_origen_transf   number:=0;
    ln_total_transa          number:=0;
    lv_deb_cred              varchar2(1):=null;
    ln_cod_prod_cred         number:=0; 
    ln_cod_tran_cred         number:=0; 
    ln_cod_concep_cred       number:=0;
    ln_total_credito         number:=0;
    lv_tipo_calculo          varchar2(10):=null; 
    lv_control               varchar2(10):=null;
    lv_tipo_transa           varchar2(10):=null;
    lv_genera_licitud        varchar2(1):='N';
    lv_especial              varchar2(1):=null;
    ln_poliza_renovacion     number:=0;
    lv_num_comprob           varchar2(100):=null;
    lv_obliga_licitud        varchar2(1):='N';
    ln_codigo_sucursal       number:=Pn_codigo_sucursal;
    ln_codigo_suc_transa     number:=0;
    lv_tipo_licitud          varchar2(1):='A';
    ln_saldo_devuelto        number:=0;
    ln_saldo_devuelto_excep  number:=0;
    ln_existe_excepcion      number:=0;
    lv_estado_excepcion      varchar2(1):='N'; 
    lv_estado_excepcion_gen  varchar2(1):='N'; 
    Lv_modulo_ult_lic        varchar2(50):=null;
    Ln_cod_movi_ult_lic      number:=0;
    LN_SALDO_EXCEPCION  number;
    ln_cupo_mensual_excep number;
    ln_existe_licitud_mes    number:=0;
   dif_licitudes NUMBER:= 0;
  BEGIN
    /*Temporal pra capturar tiempos*/  
    --INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, 'ENTRA:' || Pn_codigo_movimiento || ' Modulo:' || pv_modulo,  'PK_ADMIN_LICITUD.P_GENERA_LICITUD');
    --mod. el 22/01/2025 segun requerimiento Nro: 3437
    
    ln_techo_licitud:=5000;

    BEGIN 
        select l.cupo_mensual 
        into ln_techo_licitud
        from socios_exentos_licitudes l
        where l.codigo_socio = Pn_codigo_socio
        and trunc(sysdate) between fecha_desde and fecha_hasta
        and estado NOT IN ('E');
        
        --verifica si ya existe alguna licitud generada en el mes, 
        --en caso de existir significa que ha se ha cubierto la exepcion para el mes
        --y el resto de licitudes se generan con el techo normal de los 5000
        SELECT count(*)
        into ln_existe_licitud_mes
        FROM CAPTA_TRANSA_LICITUD_ACUMULADO
        WHERE codigo_socio = Pn_codigo_socio
        AND estado NOT IN ('A')
        AND MOVI_FECHA_SISTEMA >= TRUNC(SYSDATE, 'MM')
        AND MOVI_FECHA_SISTEMA < ADD_MONTHS(TRUNC(SYSDATE, 'MM'), 1);
        
        if ln_existe_licitud_mes>0 then
           ln_techo_licitud := 5000;  
        end if;
    EXCEPTION WHEN OTHERS THEN
        ln_techo_licitud := 5000;
    END;
        
  --IF Pn_codigo_socio NOT IN('') THEN
    if pv_modulo='SOLICITA_TRANSF' then
         --obtiene la ?ltima licitud generada.
         begin 
            SELECT to_char(max(movi_fecha_sistema),'dd/mm/yyyy hh24:mi:ss')
            into lv_fecha_ult_licitud 
            FROM CAPTA_TRANSA_LICITUD_ACUMULADO 
            where codigo_socio=Ln_codigo_socio
            and estado not in ('A');

         exception when others then
            lv_fecha_ult_licitud:=lv_fecha_inicial;
         end;
              
         if lv_fecha_ult_licitud is null then 
             lv_fecha_ult_licitud:=lv_fecha_inicial;
         end if;
         
         --agregado el 25/01/2022 para que tome licitudes solo del mes actual
         if to_date(lv_fecha_ult_licitud,'dd/mm/yyyy hh24:mi:ss')<to_date(lv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss') then     
             lv_fecha_ult_licitud:=lv_fecha_inicial;
         end if;
         --fin 25/01/2022 para que tome licitudes solo del mes actual
         
         if to_date(lv_fecha_ult_licitud,'dd/mm/yyyy hh24:mi:ss')>to_date(lv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss') then
            --para que tome las transacciones posteriores a la ?ltima licitud.
            lv_fecha_inicial:=lv_fecha_ult_licitud;       
         end if;
         
         begin
           SELECT cuen_numero_cuenta, codigo_producto 
           into ln_cuen_numero_cuenta, ln_codigo_producto 
           FROM CAPTA_TRANSACCIONES_TRANSFP 
           WHERE CODIGO_MOVIMIENTO=Pn_codigo_movimiento; 
         exception when others then
           pv_error:='No se puede encontrar transf. para verificar licitud.';
           return;
         end;
                  
         select NVL(sum(movi_total_efec),0)
         into ln_total_transa_mes
         from CAPTA_TRANSACCIONES_TRANSFP
         where to_date(to_char(movi_fecha_transa,'dd/mm/yyyy hh24:mi:ss'),'dd/mm/yyyy hh24:mi:ss') > to_date(lv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss')
         and to_date(to_char(movi_fecha_transa,'dd/mm/yyyy hh24:mi:ss'),'dd/mm/yyyy hh24:mi:ss')<= to_date(to_char(sysdate,'dd/mm/yyyy hh24:mi:ss'),'dd/mm/yyyy hh24:mi:ss')
         and cuen_numero_cuenta=ln_cuen_numero_cuenta
         and codigo_producto=ln_codigo_producto;     

         if ln_total_transa_mes >= ln_techo_licitud --CASE WHEN ln_techo_licitud > 5000 THEN (ln_techo_licitud + 5000) ELSE ln_techo_licitud END
         then
            ln_acumula_transa_mes:=ln_total_transa_mes;
            ln_total_transa:=ln_acumula_transa_mes;
            lv_abreviado:='SOLI SPI';
            lv_tipo_calculo:='A';
            lv_control:='I';
            lv_genera_licitud:='S';
         end if; --ln_acumula_transa_mes>=5000             

          --verifica si existen ingresos por creditos otorgados.
          PK_ADMIN_LICITUD.P_CREDITOS_OTROGADOS(Pn_codigo_socio, ln_cuen_numero_cuenta,ln_total_credito, Pv_Error); 
          
          --verifica el valor del debito con relaci?n al valor del credito.
          if ln_total_credito>=ln_total_transa then 
             --no genera licitud.
             lv_genera_licitud:='N'; 
          end if;
          
          lv_genera_licitud:='N'; --cuando es spi no genera licitud por solicitud de Lorena el 7/02/2022
    end if;
    
    if Pv_modulo='TRANSACCIONES' then 
      pv_mensaje:='N';
      
      --obtiene la transaccion que genera la licitud.
      begin 
        select cuen_numero_cuenta, codigo_producto, abreviado, saldo_transa, movi_total_transa , movi_numero_comprob,codigo_sucursal
        into ln_cuen_numero_cuenta, ln_codigo_producto, lv_abreviado, ln_saldo_transa, ln_total_transa , lv_num_comprob,ln_codigo_suc_transa
        from capta_transacciones_tn 
        where codigo_movimiento=Pn_codigo_movimiento;             
      exception when others then
        Pv_Error:='No sepuede obtener transaccion...' || sqlerrm;
      end;
      
                
      --for c in (
      begin
          select tipo_calculo, control, tipo_transa,especial, 
          codigo_producto, codigo_transaccion, codigo_concepto , tipo_licitud
          into lv_tipo_calculo, lv_control, lv_tipo_transa,lv_especial,
          ln_cod_prod_cred,ln_cod_tran_cred, ln_cod_concep_cred , lv_tipo_licitud
          from CAPTA_CONF_TRANSA_LICITUD
          where modulo=Pv_modulo
          and codigo_act_financiera=1
          and codigo_producto=Pn_codigo_producto
          and codigo_transaccion=Pn_codigo_transaccion
          and codigo_concepto=Pn_codigo_concepto;
      exception when others then
          --Pv_Error:=SQLERRM;
          return;
      end;
     
      
      if Lv_especial='S' then --con esta condici?n en la configuraci?n hace que se genere la licitud sin interesar ningun par?metro.
         lv_obliga_licitud:='S';
      end if; 
      
       if lv_especial = 'R' then --con esta condicion en R no genera licitud. normalmente se utilizar?a para novacion de polizas
        begin 
           select count(1)
           into ln_poliza_renovacion  
           from capta_certificados_deposito 
           where codigo_plazo = substr(lv_num_comprob,16,length(lv_num_comprob))--Cert.Deposito#:
           and renovacion ='S';
          
           if ln_poliza_renovacion >0 then
              lv_genera_licitud:='N';
              return;
           end if;
        exception when others then
            return;
        end;
       end if;  
       --verifica si la transaccion es un debito o credito
       begin 
           SELECT deb_cre
           into lv_deb_cred
           FROM CONF_TRANSACCIONES_TN 
           where codigo_act_financiera=1
           and codigo_producto=Pn_codigo_producto
           and codigo_transaccion=Pn_codigo_transaccion
           and codigo_tipo_cli=1;
       exception when others then
           pv_error:='No se puede encontrar el tipo de transaccion..';
           return;
       end;       
       
       /*Temporal pra capturar tiempos*/  
       --INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, '1 P_OBTIENE_ULT_LICITUD:' || Pn_codigo_movimiento || ' Modulo:' || pv_modulo,  'PK_ADMIN_LICITUD.P_GENERA_LICITUD');
       
      --toma la fecha de la ultima licitud.
       begin
         P_OBTIENE_ULT_LICITUD(ln_codigo_socio, lv_deb_cred,lv_control,lv_fecha_inicial,Lv_modulo_ult_lic,Ln_cod_movi_ult_lic,Pv_Error);
           
         if Pv_Error is not null then
            return; 
         end if;    
       exception when others then
         Pv_Error:= 'Exception : P_OBTIENE_ULT_LICITUD: ' || sqlerrm;
         return;
       end;         
       --validaci?n especial para debitos o retiros
       if lv_deb_cred='D' then 
         begin
          --verifica si existen ingresos por creditos otorgados.
          PK_ADMIN_LICITUD.P_CREDITOS_OTROGADOS(Pn_codigo_socio, ln_cuen_numero_cuenta,ln_total_credito, Pv_Error); 

               
          --verifica el valor del debito con relaci?n al valor del credito.
          if ln_total_credito>=ln_total_transa then 
             --no genera licitud.
             lv_genera_licitud:='N'; 
          end if;
         exception when others then
           Pv_Error:= 'Exception : PK_ADMIN_LICITUD.P_CREDITOS_OTROGADOS: ' || sqlerrm;
           return;
         end; 
       end if; --lv_deb_cred='D'
             
       if NVL(lv_tipo_transa,'N')='TI' then --si se trata de transferencia interna
                    
              if Ln_codigo_socio=nvl(Pn_codigo_soc_origen,0) then
                  lv_genera_licitud:='N'; --no genera licitud. 
              end if;  
       end if; --c.tipo_transa='TI' 
       
       if NVL(lv_tipo_transa,'N')='CR' then --si la transacion es credito, agregado el 8/03/2022
         begin 
            --para tomar la sucursal donde se liquida el credito.
            select max(CODIGO_SUCURSAL_ELABORA)
            into ln_codigo_sucursal  
            from CRED_AUDITORIA_CONTAB_CRED 
            where numero_credito=lv_num_comprob
            and PROCESO LIKE 'LIQUIDACION';
         exception when others then
            ln_codigo_sucursal:=Pn_codigo_sucursal;
         end;
       end if; --CR
       
       
       /*Temporal pra capturar tiempos*/  
       --INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, '2 CAPTA_TRANSA_LICITUD_ACUMULADO:' || Pn_codigo_movimiento || ' Modulo:' || pv_modulo,  'PK_ADMIN_LICITUD.P_GENERA_LICITUD');
       
       --obtiene la ?ltima licitud generada.
       begin 
          SELECT to_char(max(movi_fecha_sistema),'dd/mm/yyyy hh24:mi:ss')
          into lv_fecha_ult_licitud 
          FROM CAPTA_TRANSA_LICITUD_ACUMULADO 
          where codigo_socio=Ln_codigo_socio
          and estado not in ('A')          
          and control=lv_control  --G=GENERAL, I=INDIVIDUAL
          and tipo_calculo=lv_TIPO_CALCULO; --  'A'

       exception when others then
          lv_fecha_ult_licitud:=lv_fecha_inicial;
       end;
              
       if lv_fecha_ult_licitud is null then 
           lv_fecha_ult_licitud:=lv_fecha_inicial;
       end if;

         --agregado el 25/01/2022 para que tome licitudes solo del mes actual
         if to_date(lv_fecha_ult_licitud,'dd/mm/yyyy hh24:mi:ss')<to_date(lv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss') then     
             lv_fecha_ult_licitud:=lv_fecha_inicial;
         end if;
         --fin 25/01/2022 para que tome licitudes solo del mes actual
                       
       if to_date(lv_fecha_ult_licitud,'dd/mm/yyyy hh24:mi:ss')>to_date(lv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss') then
          --para que tome las transacciones posteriores a la ?ltima licitud.
          lv_fecha_inicial:=lv_fecha_ult_licitud;       
       end if;
             
       if lv_tipo_calculo='A' then --A=acumulable T=por transaccion
          if lv_control='G' then --G=general toma todos los conceptos de transacciones, I=individual es que toma unicamente el codigo de concepto de la trans.
              
          
          /*Temporal pra capturar tiempos*/  
          --INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, '3 P_VALIDA_TRANSAC_ACUMULADAS:' || Pn_codigo_movimiento || ' Modulo:' || pv_modulo,  'PK_ADMIN_LICITUD.P_GENERA_LICITUD');
      
              --busca las transacciones que se han realizado en el mes.
              ln_acumula_transa_mes:=0;
              begin
                PK_ADMIN_LICITUD.P_VALIDA_TRANSAC_ACUMULADAS(Ln_codigo_socio, 
                                                              ln_cuen_numero_cuenta,
                                                              ln_codigo_producto,
                                                              lv_fecha_inicial,
                                                              Lv_deb_cred,
                                                              Ln_cod_movi_ult_lic,
                                                              ln_acumula_transa_mes, --out
                                                              Pv_Error);
               if Pv_Error is not null then
                  return; 
               end if;
               exception when others then
                 Pv_Error:= 'Exception : PK_ADMIN_LICITUD.P_VALIDA_TRANSAC_ACUMULADAS: ' || sqlerrm;
                 return;
             end;
            
             /*Temporal pra capturar tiempos*/  
          --INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, '31 SALE P_VALIDA_TRANSAC_ACUMULADAS:' || Pn_codigo_movimiento || ' Modulo:' || pv_modulo,  'PK_ADMIN_LICITUD.P_GENERA_LICITUD');

          else
            BEGIN
              
                --acumulable por concepto de transaccion.
                select NVL(sum(movi_total_transa),0)
                into ln_total_transa_mes
                from capta_transacciones_tn tr, capta_cuentas_socios sc 
                where movi_fecha_transa > to_date(lv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss')
                and movi_fecha_transa <= sysdate
                and sc.codigo_socio=Ln_codigo_socio
                and tr.cuen_numero_cuenta=ln_cuen_numero_cuenta  --agregado el 25/01/2022
                and tr.codigo_producto=ln_codigo_producto        --agregado el 25/01/2022         
                and tr.cuen_numero_cuenta=sc.cuen_numero_cuenta
                and tr.codigo_producto=sc.codigo_producto
                and tr.codigo_producto=pn_codigo_producto -- t.codigo_producto
                and tr.codigo_transaccion=pn_codigo_transaccion --t.codigo_transaccion
                -- ================================= TEMPORAL POR PROBLEMA BANRED =================================
                and tr.codigo_concepto in case when tr.codigo_transaccion=2 then tr.codigo_concepto else  Pn_codigo_concepto end;
                
                --aclaraci?n: se compara con la transacci?n=2 para que acumule todos los conceptos de retiros que existan. 
               /*if (ln_total_transa_mes - ln_valor_restar_banred)>0 then
                   ln_acumula_transa_mes:=ln_acumula_transa_mes+(ln_total_transa_mes - ln_valor_restar_banred);
                end if;*/
                 ln_acumula_transa_mes:=ln_acumula_transa_mes+ln_total_transa_mes;
             exception when others then
               Pv_Error:='Exception BD: LICITUD ACUMULA: ' || sqlerrm;
               return;
             end;   

          end if; --if c.control='G' then
       else
           --Por numero de transaccion 
           select sum(movi_total_transa) 
           into ln_acumula_transa_mes
           from capta_transacciones_tn 
           where codigo_movimiento=Pn_codigo_movimiento;             
       end if;  --acumulable
       
       ln_acumula_transa_mes:=ln_acumula_transa_mes-ln_total_transa_cony;

       if ln_acumula_transa_mes>=ln_techo_licitud -- CASE WHEN ln_techo_licitud > 5000 THEN ln_techo_licitud +5000 ELSE 5000 END 
       then
         
          lv_genera_licitud:='S';
          --ln_acumula_transa_mes := ln_acumula_transa_mes - ln_techo_licitud;
       end if; --ln_acumula_transa_mes>=5000
       
      /* select l.cupo_mensual 
        into dif_licitudes
        from socios_exentos_licitudes l
        where l.codigo_socio = Pn_codigo_socio
        and trunc(sysdate) between fecha_desde and fecha_hasta
        and estado NOT IN ('E');
       
       IF dif_licitudes >= 5000 AND ln_existe_licitud_mes = 0 THEN 
       ln_acumula_transa_mes := ln_acumula_transa_mes - dif_licitudes;
       END IF;*/
       
    end if; --TRANSACCIONES.
    if ln_codigo_sucursal = 0 then 
     begin
     SELECT ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) as codigo_sucursal 
      INTO ln_codigo_sucursal  
      FROM VIMACOOP.pers_personas p
           left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona  
      WHERE p.codigo_persona = Ln_codigo_socio;        
        EXCEPTION WHEN OTHERS THEN
       null;
      end;
    end if; 
   
    
    /*Temporal pra capturar tiempos*/  
  --INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, '4 GRABA LICITUD:' || Pn_codigo_movimiento || ' Modulo:' || pv_modulo,  'PK_ADMIN_LICITUD.P_GENERA_LICITUD');
    
    ---------------------------------------graba licitud.
    IF lv_genera_licitud='S' or lv_obliga_licitud='S' then 
     begin
      /*

      SELECT sum(saldo_transa) INTO  LN_SALDO_EXCEPCION
      FROM  capta_transa_licitud_acumulado L
      WHERE L.CODIGO_SOCIO = ln_codigo_socio
      AND L.MES = to_char(sysdate,'mm')
      AND L.PERIODO = to_char(sysdate,'yyyy')
      AND ESTADO = 'X';
    
    
     BEGIN 
      select l.cupo_mensual into ln_cupo_mensual_excep
      from socios_exentos_licitudes l
      where l.codigo_socio = ln_codigo_socio
      and estado = 'N'
      and trunc(sysdate) between fecha_desde and fecha_hasta;
     EXCEPTION
     WHEN no_data_found THEN
      ln_cupo_mensual_excep := 0;
     END; 
     
     ln_saldo_devuelto := nvl(ln_cupo_mensual_excep,0) - nvl(LN_SALDO_EXCEPCION,0);
     */
       ln_secuencia:=sec_licitud_fon.NEXTVAL;
       begin
          insert into capta_transa_licitud_acumulado values (
          ln_codigo_producto,
          ln_cuen_numero_cuenta, 
          ln_acumula_transa_mes, 
          null, --movi_fecha_impresion, 
          pn_codigo_moneda, 
          pn_codigo_empresa, 
          Ln_codigo_socio, 
          pn_codigo_usuario, 
          nvl(ln_codigo_sucursal,ln_codigo_suc_transa), --pn_codigo_sucursal, 
          1, --codigo_agencia 
          ln_secuencia, --secuencia, 
          lv_abreviado, 
          to_char(sysdate,'mm'), --mes, 
          to_char(sysdate,'yyyy'), --periodo, 
          sysdate,
          Pv_modulo,
          'N', --ESTADO N=No impreso-- X EXCEPCION NO CONSIDERA COMO LICITUD
          lv_fecha_inicial,
          lv_tipo_calculo,
          lv_control,
          null, --usuario imprime
          null, --sucursal imprime
          pn_codigo_transaccion,
          pn_codigo_concepto,
          ln_total_transa,
          Pn_codigo_movimiento,
          Pn_codigo_soc_origen,
          lv_tipo_licitud        
          );                  
              
          Pv_Mensaje:='S'||trim(to_char(ln_secuencia));
      end;
       
     EXCEPTION WHEN OTHERS THEN
          Pv_Error:= 'Error al generar la licitud' || SQLERRM;
          return;
      end;        
    end if;  
    
    /*Temporal pra capturar tiempos*/  
  --INSERT INTO coopcrea.TMP_ERRORES (FECHA, error, PARAMETROS) VALUES (sysdate, 'SALIDA:' || Pn_codigo_movimiento || ' Modulo:' || pv_modulo,  'PK_ADMIN_LICITUD.P_GENERA_LICITUD');

  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:='Error general en licitudes..... ' || sqlerrm;
  END P_GENERA_LICITUD;  



  ----------------------------------------------------------- 


  -----------------------------------------------------------
  PROCEDURE P_IMPRIME_LICITUD(Pn_codigo_socio       IN NUMBER,
                              Pn_Codigo_Usuario     IN NUMBER,
                              Pn_codigo_sucursal    IN NUMBER,
                              Pn_secuencia          IN NUMBER,
                              Pv_Error              OUT VARCHAR2)  
  is
  
  BEGIN
        update CAPTA_TRANSA_LICITUD_ACUMULADO 
        set MOVI_FECHA_IMPRESION=sysdate,
        estado='I',
        CODIGO_USER_IMPRIME=Pn_Codigo_Usuario,
        SUCURSAL_IMPRIME=pn_codigo_sucursal
        where codigo_socio=Pn_codigo_socio
        and secuencia=Pn_secuencia;

        if SQL%ROWCOUNT <= 0 THEN
          pv_error := 'No se pudo actualizar el estado de la licitud. Secuencia #' || pn_secuencia;
          return;
        end if;        
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='Error al imprimir la Licitud...' || sqlerrm;
  END P_IMPRIME_LICITUD;

  -----------------------------------------------------------
 PROCEDURE P_BUSCA_LICITUD(pv_tipo_busqueda      in varchar2,
                             pv_filtro             in varchar2,
                             pd_fecha_inicial      in date,
                             pd_fecha_final        in date,
                             pv_estado             in varchar2,
                             pn_codigo_sucursal    in number,
                             pn_tipo_agencia       in varchar2,
                             pn_codigo_usuario     in number,
                             c_datos               out ref_cursor,
                             Pv_Error              out varchar2)  
  is
  LN_CODIGO_ROL VARCHAR2(200);
  BEGIN
    
   SELECT MAX(SR.CODIGO_ROL) INTO LN_CODIGO_ROL 
   FROM SIFV_USUARIOS_ROLES SR
   WHERE sr.CODIGO_USUARIO = pn_codigo_usuario 
   AND  sr.codigo_sucursal = pn_codigo_sucursal ;
   
    if pv_tipo_busqueda = 'TO' then--Recupera todas las licitudes pendientes 
      OPEN c_datos FOR 
        select la.codigo_socio,(f_nombre_socio(la.codigo_socio)) nombre_socio,
               la.secuencia, la.abrevi_transa,la.movi_fecha_sistema,la.movi_fecha_impresion,
               la.modulo, la.cuen_numero_cuenta, la.saldo_transa, la.codigo_socio_origen,
               la.codigo_usuario,la.codigo_producto,
               (select descripcion from conf_productos
                where codigo_producto = la.codigo_producto
                and codigo_act_financiera = 1) descripcion_producto,
                la.codigo_concepto,
                la.codigo_sucursal, (f_nombre_sucursal(la.Codigo_Sucursal)) nombre_sucursal,
                CASE WHEN ( select COUNT (*)  
                            from imagenes.docu_imagenes
                            where CODIGO_OPCION ='C10_F_LICITUD_GENERAR'
                            AND codigo_socio = la.codigo_socio 
                            and numero_operacion = la.secuencia)  >0 THEN 'S' ELSE 'N' end as digitalizado
                
        from capta_transa_licitud_acumulado la
        where estado =  case when pv_estado ='T' THEN estado
                        ELSE pv_estado end  
        and codigo_sucursal = case when pn_tipo_agencia ='TS' THEN codigo_sucursal 
                              else pn_codigo_sucursal 
                             end 
       AND estado != 'A'
        order by codigo_socio, movi_fecha_sistema;
    end if;
    
    if pv_tipo_busqueda = 'SO' then--Recupera las licitudes del socio y fechas
      OPEN c_datos FOR 
        select * from(
        select la.codigo_socio,(f_nombre_socio(la.codigo_socio)) nombre_socio,
               la.secuencia, la.abrevi_transa,la.movi_fecha_sistema,la.movi_fecha_impresion,
               la.modulo, la.cuen_numero_cuenta, la.saldo_transa, la.codigo_socio_origen,
               la.codigo_usuario,la.codigo_producto,
               (select descripcion from conf_productos
                where codigo_producto = la.codigo_producto
                and codigo_act_financiera = 1) descripcion_producto,
                la.codigo_concepto,
                la.codigo_sucursal, (f_nombre_sucursal(la.Codigo_Sucursal)) nombre_sucursal,
                CASE WHEN ( select COUNT (*)  
                            from imagenes.docu_imagenes
                            where CODIGO_OPCION ='C10_F_LICITUD_GENERAR'
                            AND codigo_socio = la.codigo_socio 
                            and numero_operacion = la.secuencia)  >0 THEN 'S' ELSE 'N' end as digitalizado
        from capta_transa_licitud_acumulado la
        where  estado = case when pv_estado ='T' THEN estado
                        ELSE pv_estado end 
        and codigo_sucursal = case when pn_tipo_agencia ='TS' THEN codigo_sucursal 
                               else pn_codigo_sucursal 
                               end 
        and trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final                     
        AND estado != 'A'
        order by codigo_socio, movi_fecha_sistema
        ) tab where upper(nombre_socio) like '%'||upper(pv_filtro)||'%';
    end if;

    if pv_tipo_busqueda = 'FE' then--Busqueda por fecha
      OPEN c_datos FOR 
        select la.codigo_socio,(f_nombre_socio(la.codigo_socio)) nombre_socio,
               la.secuencia, la.abrevi_transa,la.movi_fecha_sistema,la.movi_fecha_impresion,
               la.modulo, la.cuen_numero_cuenta, la.saldo_transa, la.codigo_socio_origen,
               la.codigo_usuario,la.codigo_producto,
               (select descripcion from conf_productos
                where codigo_producto = la.codigo_producto
                and codigo_act_financiera = 1) descripcion_producto,
                la.codigo_concepto,
                la.codigo_sucursal, (f_nombre_sucursal(la.Codigo_Sucursal)) nombre_sucursal,
                CASE WHEN ( select COUNT (*)  
                            from imagenes.docu_imagenes
                            where CODIGO_OPCION ='C10_F_LICITUD_GENERAR'
                            AND codigo_socio = la.codigo_socio 
                            and numero_operacion = la.secuencia)  >0 THEN 'S' ELSE 'N' end as digitalizado
        from capta_transa_licitud_acumulado la
        where  estado = case when pv_estado ='T' THEN estado
                        ELSE pv_estado end 
        and codigo_sucursal = case when pn_tipo_agencia ='TS' THEN codigo_sucursal 
                               else pn_codigo_sucursal 
                               end 
        and trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final
    AND estado != 'A'
        order by codigo_socio, movi_fecha_sistema;
    end if;
    
    
    if pv_tipo_busqueda = 'USU' then  
      if pv_estado = 'N' then 
        OPEN c_datos FOR 
             select la.codigo_socio,(f_nombre_socio(la.codigo_socio)) nombre_socio,
                 la.secuencia, la.abrevi_transa,la.movi_fecha_sistema,la.movi_fecha_impresion,
                 la.modulo, la.cuen_numero_cuenta, la.saldo_transa, la.codigo_socio_origen,
                 la.codigo_usuario,la.codigo_producto,
                 (select descripcion from conf_productos
                  where codigo_producto = la.codigo_producto
                  and codigo_act_financiera = 1) descripcion_producto,
                  la.codigo_concepto,
                  la.codigo_sucursal, (f_nombre_sucursal(la.Codigo_Sucursal)) nombre_sucursal,
                  CASE WHEN ( select COUNT (*)  
                              from imagenes.docu_imagenes
                              where CODIGO_OPCION ='C10_F_LICITUD_GENERAR'
                              AND codigo_socio = la.codigo_socio 
                              and numero_operacion = la.secuencia)  >0 THEN 'S' ELSE 'N' end as digitalizado
                  
          from capta_transa_licitud_acumulado la
          where estado =  case when pv_estado ='T' THEN estado
                          ELSE pv_estado end  
          and codigo_sucursal = case when pn_tipo_agencia ='TS' THEN codigo_sucursal 
                                else pn_codigo_sucursal 
                               end 
          and codigo_usuario = pn_codigo_usuario
          and trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final
          order by codigo_socio, movi_fecha_sistema; 
       end if; 
       
       if pv_estado = 'I' then 
         ---
        --- AQUI
          IF LN_CODIGO_ROL IN ('CAJ_FIN', 'CAJ_FINT') THEN
            OPEN c_datos FOR 

                select la.codigo_socio,(f_nombre_socio(la.codigo_socio)) nombre_socio,
                       la.secuencia, la.abrevi_transa,la.movi_fecha_sistema,la.movi_fecha_impresion,
                       la.modulo, la.cuen_numero_cuenta, la.saldo_transa, la.codigo_socio_origen,
                       la.codigo_usuario,la.codigo_producto,
                       (select descripcion from conf_productos
                        where codigo_producto = la.codigo_producto
                        and codigo_act_financiera = 1) descripcion_producto,
                        la.codigo_concepto,
                        la.codigo_sucursal, (f_nombre_sucursal(la.Codigo_Sucursal)) nombre_sucursal,
                        CASE WHEN ( select COUNT (*)  
                                    from imagenes.docu_imagenes
                                    where CODIGO_OPCION ='C10_F_LICITUD_GENERAR'
                                    AND codigo_socio = la.codigo_socio 
                                    and numero_operacion = la.secuencia)  >0 THEN 'S' ELSE 'N' end as digitalizado
                        
                from capta_transa_licitud_acumulado la
                where estado =  case when pv_estado ='T' THEN estado
                                ELSE pv_estado end  
                and codigo_sucursal = case when pn_tipo_agencia ='TS' THEN codigo_sucursal 
                                      else pn_codigo_sucursal 
                                     end 
                and codigo_user_imprime = pn_codigo_usuario
                and trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final
                AND (la.codigo_socio , la.secuencia) not in (
                                                            select codigo_socio, numero_operacion
                                                            from imagenes.docu_imagenes im
                                                            where im.codigo_socio = la.codigo_socio
                                                            and CODIGO_OPCION ='C10_F_LICITUD_GENERAR')
                order by codigo_socio, movi_fecha_sistema; 
          ELSE
          
         OPEN c_datos FOR 
              select la.codigo_socio,(f_nombre_socio(la.codigo_socio)) nombre_socio,
                     la.secuencia, la.abrevi_transa,la.movi_fecha_sistema,la.movi_fecha_impresion,
                     la.modulo, la.cuen_numero_cuenta, la.saldo_transa, la.codigo_socio_origen,
                     la.codigo_usuario,la.codigo_producto,
                     (select descripcion from conf_productos
                      where codigo_producto = la.codigo_producto
                      and codigo_act_financiera = 1) descripcion_producto,
                      la.codigo_concepto,
                      la.codigo_sucursal, (f_nombre_sucursal(la.Codigo_Sucursal)) nombre_sucursal,
                      CASE WHEN ( select COUNT (*)  
                                  from imagenes.docu_imagenes
                                  where CODIGO_OPCION ='C10_F_LICITUD_GENERAR'
                                  AND codigo_socio = la.codigo_socio 
                                  and numero_operacion = la.secuencia)  >0 THEN 'S' ELSE 'N' end as digitalizado
                      
              from capta_transa_licitud_acumulado la
              where estado =  case when pv_estado ='T' THEN estado
                              ELSE pv_estado end  
              and codigo_sucursal = case when pn_tipo_agencia ='TS' THEN codigo_sucursal 
                                    else pn_codigo_sucursal 
                                   end 
              and codigo_user_imprime = pn_codigo_usuario
              and trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final
              order by codigo_socio, movi_fecha_sistema; 
          END IF;
       end if;
       
       if pv_estado = 'T' then 
         OPEN c_datos FOR 
          select la.codigo_socio,(f_nombre_socio(la.codigo_socio)) nombre_socio,
                 la.secuencia, la.abrevi_transa,la.movi_fecha_sistema,la.movi_fecha_impresion,
                 la.modulo, la.cuen_numero_cuenta, la.saldo_transa, la.codigo_socio_origen,
                 la.codigo_usuario,la.codigo_producto,
                 (select descripcion from conf_productos
                  where codigo_producto = la.codigo_producto
                  and codigo_act_financiera = 1) descripcion_producto,
                  la.codigo_concepto,
                  la.codigo_sucursal, (f_nombre_sucursal(la.Codigo_Sucursal)) nombre_sucursal,
                  CASE WHEN ( select COUNT (*)  
                              from imagenes.docu_imagenes
                              where CODIGO_OPCION ='C10_F_LICITUD_GENERAR'
                              AND codigo_socio = la.codigo_socio 
                              and numero_operacion = la.secuencia)  >0 THEN 'S' ELSE 'N' end as digitalizado
                  
          from capta_transa_licitud_acumulado la
          where estado =  case when pv_estado ='T' THEN estado
                          ELSE pv_estado end  
          and codigo_sucursal = case when pn_tipo_agencia ='TS' THEN codigo_sucursal 
                                else pn_codigo_sucursal 
                               end 
          and (codigo_user_imprime = pn_codigo_usuario or codigo_usuario = pn_codigo_usuario)
          and trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final
          order by codigo_socio, movi_fecha_sistema; 
          
       end if;
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='Error al imprimir la Licitudes pendientes...' || sqlerrm;
  END P_BUSCA_LICITUD;

  -----------------------------------------------------------
  PROCEDURE P_CREDITOS_OTROGADOS(Pn_codigo_socio       IN NUMBER,
                                 Pn_cuen_numero_cuenta IN NUMBER, 
                                 Pn_total_credito      OUT NUMBER,
                                 Pv_Error              OUT VARCHAR2)  
  is
       ln_cod_prod_cred         number:=0; 
       ln_cod_tran_cred         number:=0; 
       ln_cod_concep_cred       number:=0;
       ln_total_credito         number:=0;
       ld_fec_ini_creditos      date:=trunc(sysdate-30);
  BEGIN
          --verifica si existen ingresos por creditos otorgados.
          begin
            select codigo_producto, codigo_transaccion, codigo_concepto
            into ln_cod_prod_cred, ln_cod_tran_cred, ln_cod_concep_cred
            from CAPTA_CONF_TRANSA_LICITUD 
            where tipo_transa='CR';
          exception when others then
            Pv_Error:='No existe configurado la transaccion para realizar la licitud por credito otorgado.';
          end;           
          
          --considera los cr?ditos otorgados 90 dias antes      
          select nvl(sum(movi_total_transa),0)
          into ln_total_credito        
          from capta_transacciones_tn tr, capta_cuentas_socios sc 
          where --to_date(to_char(movi_fecha_transa,'dd/mm/yyyy hh24:mi:ss'),'dd/mm/yyyy hh24:mi:ss') > to_date(lv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss')
          to_date(to_char(movi_fecha_transa,'dd/mm/yyyy hh24:mi:ss'),'dd/mm/yyyy hh24:mi:ss') > to_date(to_char(ld_fec_ini_creditos,'dd/mm/yyyy hh24:mi:ss'),'dd/mm/yyyy hh24:mi:ss')
          and to_date(to_char(movi_fecha_transa,'dd/mm/yyyy hh24:mi:ss'),'dd/mm/yyyy hh24:mi:ss')<=to_date(to_char(sysdate,'dd/mm/yyyy hh24:mi:ss'),'dd/mm/yyyy hh24:mi:ss')
          and sc.codigo_socio=Pn_codigo_socio
          and tr.cuen_numero_cuenta=Pn_cuen_numero_cuenta
          and tr.cuen_numero_cuenta=sc.cuen_numero_cuenta
          and tr.codigo_producto=sc.codigo_producto
          and tr.codigo_producto=ln_cod_prod_cred
          and tr.codigo_transaccion=ln_cod_tran_cred
          and tr.codigo_concepto=ln_cod_concep_cred;
          
          Pn_total_credito:=ln_total_credito;
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='Error al imprimir la Licitud...' || sqlerrm;
  END P_CREDITOS_OTROGADOS;
  
  ----
  
  
  PROCEDURE P_GRABA_LICITUD  (   Pn_CUEN_NUMERO_CUENTA         in number,
                                 Pn_SALDO_TRANSA               in number,
                                 Pd_MOVI_FECHA_IMPRESION       in date,
                                 Pn_CODIGO_MONEDA              in number,
                                 Pn_CODIGO_EMPRESA             in number,
                                 Pn_CODIGO_SOCIO               in number,
                                 Pn_CODIGO_USUARIO             in number,
                                 Pn_CODIGO_SUCURSAL            in number,
                                 Pn_CODIGO_AGENCIA             in number,
                                 Pv_NOMBRE_REALTRANSAC         in varchar2,
                                 Pv_DIRECC_REALTRANSAC         in varchar2,
                                 Pn_CI_RUC_REALTRANSAC         in varchar2,
                                 Pv_CIUDAD_REALTRANSAC         in varchar2,
                                 Pv_TELEF_REALTRANSAC          in varchar2,
                                 Pv_COD_OCUP_REALTRANSAC       in varchar2,
                                 Pv_COD_OCUP_PRIN_REALTRANSAC  in varchar2,
                                 Pv_COD_DEST_DET_REALTRANSAC   in varchar2,
                                 Pv_COD_PROF_REALTRANSAC       in varchar2,-- profesion
                                 Pv_LUG_TRAB_REALTRANSAC       in varchar2,
                                 Pv_DIREC_TRAB_REALTRANSAC     in varchar2,
                                 Pv_ORIGEN_FONDOS              in varchar2,
                                 Pv_UTLIZACION_FONDOS          in varchar2,
                                 PN_SECUENCIA                  in number,
                                 PN_COD_FONDOS_DESTINO         in number,
                                 PN_COD_FONDS_PROVE            in number,
                                 Pv_ORIGEN_FONDOS_OTROS        in varchar2,
                                 Pv_UTLIZACION_FONDOS_OTROS    in varchar2,
                                 Pv_TIPO_IDEN_REALTRANSAC      in varchar2,
                                 pv_mismo_ingreso              in varchar2,
                                 pv_descripcion_nuevo_ingreso  in varchar2,
                                 Pv_CodigoError                out Varchar2)
  IS
       ln_existe_lic    number:=0;
  BEGIN
    
    PK_ADMIN_LICITUD.P_IMPRIME_LICITUD(Pn_codigo_socio,
                                       Pn_Codigo_Usuario,
                                       Pn_codigo_sucursal,
                                       Pn_secuencia,
                                       Pv_CodigoError);
                                      
                                            
    if Pv_CodigoError is not null then
      Pv_CodigoError :='Error al imprimir licitud de Fondos..'|| Pv_CodigoError;
      return;
    end if; 
    
    select count(*)
    into ln_existe_lic
    from CAPTA_LICITUD_DATOS
    where secuencia=PN_SECUENCIA;
    
    if ln_existe_lic<=0 then 
        begin
              INSERT INTO CAPTA_LICITUD_DATOS
              VALUES( Pn_CUEN_NUMERO_CUENTA,Pn_SALDO_TRANSA,sysdate,Pn_CODIGO_MONEDA,
                      Pn_CODIGO_EMPRESA,Pn_CODIGO_SOCIO,Pn_CODIGO_USUARIO,Pn_CODIGO_SUCURSAL,
                      Pn_CODIGO_AGENCIA,Pv_NOMBRE_REALTRANSAC,Pv_DIRECC_REALTRANSAC,Pn_CI_RUC_REALTRANSAC,
                      Pv_CIUDAD_REALTRANSAC,Pv_TELEF_REALTRANSAC,Pv_COD_OCUP_REALTRANSAC,Pv_COD_OCUP_PRIN_REALTRANSAC,
                      Pv_COD_DEST_DET_REALTRANSAC,Pv_COD_PROF_REALTRANSAC,Pv_LUG_TRAB_REALTRANSAC,Pv_DIREC_TRAB_REALTRANSAC,
                      Pv_ORIGEN_FONDOS,Pv_UTLIZACION_FONDOS,PN_COD_FONDOS_DESTINO,PN_COD_FONDS_PROVE,PN_SECUENCIA,Pv_ORIGEN_FONDOS_OTROS,
                      Pv_UTLIZACION_FONDOS_OTROS , Pv_TIPO_IDEN_REALTRANSAC, pv_mismo_ingreso, pv_descripcion_nuevo_ingreso);
        exception when others then
            Pv_CodigoError := SQLERRM;
            return;
        end;
    end if;

  EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError := (sqlerrm);
  END P_GRABA_LICITUD;
  
  ---
  PROCEDURE P_GRABA_LICITUD_ORIGEN ( Pn_secuencia                  in number,
                                     Pn_CUEN_NUMERO_CUENTA         in number,
                                     Pv_VVplaca                    VARCHAR2,
                                     Pv_VVmarca                    in varchar2,
                                     Pv_VVmodelo                   in varchar2,
                                     Pv_VVanio                     in varchar2,
                                     Pv_VItipo                     in varchar2,
                                     Pv_VIdireccion                in varchar2,
                                     Pv_VIduenio                   in varchar2,
                                     Pv_Gremesadora                in varchar2,
                                     Pv_Gpais_proc                 in varchar2,
                                     Pv_Gnombre_remi               in varchar2,
                                     Pv_Llugar_trabajo             in varchar2,
                                     Pv_Ltiempo_aho                in varchar2,
                                     Pv_Lubicacion_aho             in varchar2,
                                     Pv_Hantecesor                 in varchar2,
                                     Pv_Potorgante                 in varchar2,
                                     Pv_Ddeudor                    in varchar2,
                                     Pv_COMPRADOR                  in varchar2,
                                     Pv_PARENTESCO                 in varchar2,
                                     Pv_MOTIVO                     in varchar2,
                                     
                                     pv_actividad_eco_nego         in varchar2,
                                     pv_lugar_negocio              in varchar2,
                                     pv_periodo_venta              in varchar2,
                                     pv_ins_mant_inversion         in varchar2,
                                     pv_nombre_prestamista         in varchar2,
                                      
                                     Pv_CodigoError                out Varchar2)
  IS
  ln_CUEN_NUMERO_CUENTA number;
  BEGIN
      select cuen_numero_cuenta
             into ln_CUEN_NUMERO_CUENTA
        from capta_transa_licitud_acumulado la
        where secuencia=PN_SECUENCIA;
    begin
         insert into capta_licitud_datos_origen
                  (secuencia, cuen_numero_cuenta, vvplaca, vvmarca, vvmodelo, vvanio, vitipo, 
                  vidireccion, viduenio, gremesadora, gpais_proc, 
                  gnombre_remi, llugar_trabajo, ltiempo_aho, lubicacion_aho, hantecesor, 
                  potorgante, ddeudor, comprador, parentesco, motivo,
                  
                  actividad_eco_nego,-- VARCHAR2(200),
                  lugar_negocio,--      VARCHAR2(200),
                  periodo_venta,--      VARCHAR2(200),
                  ins_mant_inversion,-- VARCHAR2(200),
                  nombre_prestamista -- VARCHAR2(200)
                  )
          values(  pn_secuencia ,  ln_cuen_numero_cuenta ,pv_vvplaca , pv_vvmarca  , pv_vvmodelo  ,pv_vvanio  ,  pv_vitipo    ,
                   pv_vidireccion  , pv_viduenio , pv_gremesadora  ,  pv_gpais_proc   ,   
                   pv_gnombre_remi  , pv_llugar_trabajo , pv_ltiempo_aho  , pv_lubicacion_aho  ,   pv_hantecesor  , 
                   pv_potorgante  ,  pv_ddeudor   ,  pv_comprador  , pv_parentesco  , pv_motivo,
                   
                   pv_actividad_eco_nego,-- VARCHAR2(200),
                   pv_lugar_negocio,--      VARCHAR2(200),
                   pv_periodo_venta,--      VARCHAR2(200),
                   pv_ins_mant_inversion,-- VARCHAR2(200),
                   pv_nombre_prestamista
                     );

    exception when others then
        Pv_CodigoError := SQLERRM;
        return;
    end;

  EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError := (sqlerrm);
  END P_GRABA_LICITUD_ORIGEN;
  
  PROCEDURE P_OBTIENE_PERSONA_IMAGEN( Pn_Codigo_Empresa    in number,
                                      Pv_Filtro_Cedula     IN VARCHAR2,                                  
                                      C_OBTIENE_DATOS      out ref_cursor)
  IS
    ln_codigo_socio  number:=0;
    lb_foto varchar2(100);
    lb_firma varchar2(100);
    ln_codigo_grupo number;
    Ln_cod_soc_repr number:=0;
    ln_codigo_documento number;
  BEGIN
    begin
       /*SELECT codigo_socio into ln_codigo_socio
       from SOCIOS A
       WHERE trim(mcli_numero_id) LIKE (Pv_Filtro_Cedula || '%')
       and rownum =1;*/
       SELECT p.codigo_persona
       INTO ln_codigo_socio
       from VIMACOOP.pers_personas p
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left  join VIMACOOP.Pers_Personas_No_Naturales pnn on pnn.codigo_persona = p.codigo_persona
       WHERE trim(p.numero_identificacion) LIKE (Pv_Filtro_Cedula || '%')
       AND   rownum = 1;
    exception when no_data_found then
     ln_codigo_socio:=0;
     end; 
     
      --obtiene foto del socio
     begin
     SELECT codigo_documento, codigo_grupo
     into ln_codigo_documento, ln_codigo_grupo
     FROM SOCIOS_RELACION_DOCUMENTOS 
     where cod_docu_fijo=1; --1=foto del socio
     
     exception when no_data_found then
     null;
     end; 
 
      begin
        /*SELECT S.CODIGO_SOCIO 
         INTO LN_COD_SOC_REPR
        FROM 
         SOCIOS_SOLISOC_PERS_NATURAL N, 
         SOCIOS S
        WHERE N.SING_CEDULA_REPRESENTANTE = S.MCLI_NUMERO_ID
        AND N.CODIGO_SOCIO = ln_codigo_socio
        AND sing_tipo_edad_socio = 2;*/
        SELECT  
                case when p.codigo_tipo_persona = 1 then ( select rpn.codigo_persona
                                                           from vimacoop.pers_personas rp
                                                               inner join vimacoop.pers_representantes pr on pr.codigo_persona=rp.codigo_persona
                                                               left join vimacoop.pers_personas_naturales rpn  on rpn.codigo_persona=rp.codigo_persona
                                                           where rp.codigo_persona       = p.codigo_persona 
                                                           and codigo_tipo_representante = 3 and estado = 1)   

                     when p.codigo_tipo_persona = 2 then ( select pn.codigo_persona
                                                           from VIMACOOP.pers_personas_naturales pn
                                                               inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona_repres = pn.codigo_persona
                                                               left  join VIMACOOP.pers_personas p on p.codigo_persona = pn.codigo_persona
                                                           where pr.codigo_persona          = p.codigo_persona
                                                           and pr.codigo_tipo_representante = 1 and pr.estado = 1 and rownum = 1 )
                else 0
                end  
        INTO ln_cod_soc_repr
        FROM VIMACOOP.pers_personas p
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left join  VIMACOOP.Pers_Personas_No_Naturales pnn on pnn.codigo_persona = p.codigo_persona  
        WHERE p.codigo_persona= ln_codigo_socio;          
       exception when no_data_found then
        LN_COD_SOC_REPR:=0;
       end; 
       --obtiene la foto
       begin
         /*select imagen
         into lb_foto
         from imagenes.DOCU_IMAGENES
         where codigo_socio=ln_codigo_socio
         and codigo_documento=ln_codigo_documento
         and codigo_opcion='B11_F_PAR11_CLI'
         and fecha_carga=(
         select max(fecha_carga)
         from imagenes.DOCU_IMAGENES 
         where codigo_socio=ln_codigo_socio
         and codigo_documento=ln_codigo_documento
         and codigo_opcion='B11_F_PAR11_CLI');*/
         
         SELECT vimacoop.F_NOMBRE_ARCHIVOS_DOCU(p.codigo_persona,'B11_F_PAR11_CLI',3,3)
         INTO lb_foto
         FROM VIMACOOP.pers_personas p
         WHERE p.codigo_persona = ln_codigo_socio;         
       exception when no_data_found then
       null;
       when others then
       null;
       end;
       --obtiene firma del socio
       begin
       SELECT codigo_documento, codigo_grupo
       into ln_codigo_documento, ln_codigo_grupo
       FROM SOCIOS_RELACION_DOCUMENTOS 
       where cod_docu_fijo=2; --1=firma del socio
       exception when no_data_found then
       null;
       end; 
 
       --obtiene la firma 
       begin
         /*select imagen
         into lb_firma
         from imagenes.DOCU_IMAGENES
         where codigo_socio=ln_codigo_socio
         and codigo_documento=ln_codigo_documento
         and codigo_opcion='B11_F_PAR11_CLI'
         and fecha_carga=(
         select max(fecha_carga)
         from imagenes.DOCU_IMAGENES
         where codigo_socio=ln_codigo_socio
         and codigo_documento=ln_codigo_documento
         and codigo_opcion='B11_F_PAR11_CLI');*/
          SELECT vimacoop.F_NOMBRE_ARCHIVOS_DOCU(p.codigo_persona,'B11_F_PAR11_CLI',3,174)
         INTO lb_firma
         FROM VIMACOOP.pers_personas p
         WHERE p.codigo_persona = ln_codigo_socio; 
       exception when no_data_found then
       null;
       when others then
       null;
       end;
      
      if Pv_Filtro_Cedula is not null then
          OPEN C_OBTIENE_DATOS FOR
            /*SELECT CASE WHEN A.SING_TIPOPERSONA=1 THEN A.MCLI_APELLIDO_PAT||' '||A.MCLI_APELLIDO_MAT||' '||A.MCLI_NOMBRES ELSE A.MCLI_RAZON_SOCIAL END NOMBRES,
            CODIGO_SOCIO,A.MCLI_NUMERO_ID , a.codigo_identificacion,lb_foto as foto ,lb_firma as firma 
            from SOCIOS A
            WHERE trim(mcli_numero_id) LIKE (Pv_Filtro_Cedula || '%');*/
            SELECT 
                   case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres 
                   else pnn.razon_social 
                   end as nombres,
                 
                   p.codigo_persona as codigo_socio,
                   p.numero_identificacion as mcli_numero_id, 
                 
                 ( select abreviado 
                   from vimacoop.sifv_tipos_identificaciones tid
                   where tid.codigo_tipo_identificacion = p.codigo_tipo_identificacion
                 ) as codigo_identificacion,
                   
                   lb_foto  as foto,
                   lb_firma as firma 
                   
            FROM VIMACOOP.pers_personas p
                left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                left join  VIMACOOP.Pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona  
            WHERE trim(p.numero_identificacion) like (pv_filtro_cedula || '%');            
      end if;
      
     
      
  END P_OBTIENE_PERSONA_IMAGEN;

  
  ---
  
    
  
  PROCEDURE P_GRABA_RECHAZO_LICITUDES_APP_WEB(Pn_codigo_empresa in number,
                                                 Pn_Codigo_Socio   in number,
                                                 pv_esRechazo      in varchar2,
                                                 pv_Dispositivo    in varchar2,
                                                 Pv_error          out varchar2)
is
     ln_existe     number:=0;
     ln_existe_persona    number:=0;
     ln_lic_pendientes    number:=0;
     lv_firm_telefonos    varchar2(20);
     Lv_Numero_Celular    varchar2(20);
     Lv_Mensaje_Celular   varchar2(100);
     Lv_RespuestaMensajeria varchar2(2000);
     ln_numero_intentos     number:=0;     
begin
  
    select COUNT(*)
    into ln_lic_pendientes
    from capta_transa_licitud_acumulado la
    where codigo_socio=Pn_Codigo_Socio
    and estado = 'N';

    select count(*) into ln_existe
    from SOCIOS_INTENTO_LICITUDES_WEB_APP
    where codigo_socio=Pn_Codigo_Socio;
    
   
    SELECT count(*)
     into ln_existe_persona 
     FROM CAPTA_CUENTAS_TRANSA_APP_WEB 
     where codigo_socio_titular=Pn_Codigo_Socio
     and tipo_usuario = 'N';
             
    if ln_existe>0 then
       if pv_esRechazo='1' then
          update SOCIOS_INTENTO_LICITUDES_WEB_APP 
          set numero_rechazo=numero_rechazo+1, fecha_ultimo_intento=current_date, dispositivo_ultimo_intento = pv_Dispositivo
          where codigo_socio=Pn_Codigo_Socio;
        else
          if ln_lic_pendientes=0 then
            update SOCIOS_INTENTO_LICITUDES_WEB_APP 
            set numero_rechazo=0, fecha_ultimo_intento=current_date, dispositivo_ultimo_intento = pv_Dispositivo
            where codigo_socio=Pn_Codigo_Socio;
          end if;           
        end if;
        select numero_rechazo into ln_numero_intentos
        from SOCIOS_INTENTO_LICITUDES_WEB_APP
        where codigo_socio=Pn_Codigo_Socio;
    else
        ln_numero_intentos:=1;
        if pv_esRechazo='1' then
           insert into SOCIOS_INTENTO_LICITUDES_WEB_APP values(Pn_Codigo_Socio,1,current_date,pv_Dispositivo);
        else
          if ln_lic_pendientes=0 then
            insert into SOCIOS_INTENTO_LICITUDES_WEB_APP values(Pn_Codigo_Socio,0,current_date,pv_Dispositivo);
          end if;
        end if;
    end if;
    
    if pv_esRechazo='1'then
       --envia mensaje de texto
       
        begin
          /*select trim(numero),
                 'Cooperativa CREA: ?Acceso N. ' ||ln_numero_intentos||
                 ' sin llenar las licitudes pendientes'
          into Lv_Numero_Celular, Lv_Mensaje_Celular
          from socios_numeros_cel
          where codigo_socio=Pn_Codigo_Socio
          and codigo_empresa=1
          and rownum=1;*/
          SELECT
                ( select nvl(numero,null) from  vimacoop.pers_telefonos_movil cel
                  where codigo_persona = p.codigo_persona
                  and cel.numero_registro = ( select max(numero_registro)
                                              from vimacoop.pers_telefonos_movil 
                                              where codigo_persona = p.codigo_persona )
                  and rownum = 1),
                  
                  'Cooperativa CREA: ?Acceso N. ' ||ln_numero_intentos||
                  ' sin llenar las licitudes pendientes'                  
                  
          INTO Lv_Numero_Celular, Lv_Mensaje_Celular
          FROM VIMACOOP.pers_personas p 
               left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
               left join VIMACOOP.Pers_Personas_No_Naturales pnn on pnn.codigo_persona = p.codigo_persona
          WHERE p.codigo_persona = Pn_Codigo_Socio;          
        exception when no_data_found then
          Lv_Numero_Celular:=NULL; 
          Lv_Mensaje_Celular:=NULL;
        end;            
           
        
        if ln_existe_persona>0 then
            --cuando existe una persona diferente al socio para el manejo de cuenta app web.
            IF lv_firm_telefonos IS NOT NULL THEN
              --Lv_RespuestaMensajeria:=f_soap_request(lv_firm_telefonos,Lv_Mensaje_Celular);
              insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,Pn_Codigo_Socio,lv_firm_telefonos,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
              
            END IF;
        else
            IF Lv_Numero_Celular IS NOT NULL THEN
              --Lv_RespuestaMensajeria:=f_soap_request(Lv_Numero_Celular,Lv_Mensaje_Celular);
              insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,Pn_Codigo_Socio,Lv_Numero_Celular,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
              
            END IF;
        end if;
        
        commit;
       end if;
    
exception when others then
    Pv_error:='Error al grabar rechazo licitudes pendientes..';
end P_GRABA_RECHAZO_LICITUDES_APP_WEB;



  PROCEDURE P_VERIFICA_LICITUDES_APP_WEB(Pn_codigo_empresa in number,
                                                 Pn_Codigo_Socio   in number,
                                                 Pn_NumeroLicitudes out number,
                                                 Pv_Forzar out varchar2,
                                                 Pv_Mensaje        out varchar2,
                                                 Pv_error          out varchar2)
  is
     ln_existe     number:=0;
     ld_fecha      date;
     ln_existe_impresas           number:=0;
     ln_existe_digitalizacion     number:=0;
     ln_pend_digitalizacion       number:=0;
     ld_fecha_sistema             date;
     ld_fecha_digitalizacion      date;
  begin
    Pn_NumeroLicitudes:=0;
  
    select COUNT(*), min (movi_fecha_sistema)
    into ln_existe , ld_fecha
    from capta_transa_licitud_acumulado la
    where codigo_socio=pn_codigo_socio
    and estado = 'N';

    if ln_existe>0 then
       pv_mensaje:='Estimado Socio Ud. tiene ' || ln_existe || ' licitudes pendientes por firmar desde ' || ld_fecha;
       
       Pn_NumeroLicitudes:=ln_existe;       
       begin
          select case when nvl(numero_rechazo,0)>=3 then '1' else '0' end into Pv_Forzar 
          from SOCIOS_INTENTO_LICITUDES_WEB_APP 
          where codigo_socio=Pn_Codigo_Socio;
       exception when no_data_found then
          Pv_Forzar:='0';
       end;      
       return;
    end if;
    
    /*--digitalizacion 
    select --count(*) into ln_pend_digitalizacion
          COUNT(*), min (movi_fecha_sistema) into
          ln_pend_digitalizacion , ld_fecha_digitalizacion
          from capta_transa_licitud_acumulado la
          where codigo_socio= pn_codigo_socio
          and estado = 'I' -- IPMRESAS
          and  trunc(la.movi_fecha_sistema)>= to_date('01/06/2023','dd/mm/yyyy')
          and (la.codigo_socio, la.secuencia)not in(select codigo_socio, numero_operacion 
                                                    from imagenes.docu_imagenes im
                                                    where im.codigo_socio = la.codigo_socio 
                                                    and CODIGO_OPCION ='C10_F_LICITUD_GENERAR'
                                                   );  

        if ln_pend_digitalizacion >0 then
              Pn_NumeroLicitudes:=ln_pend_digitalizacion;
            if  length( pv_mensaje) >0 then
              pv_mensaje:= pv_mensaje  || '<br />' || ' Estimado Socio Ud. tiene ' || ln_pend_digitalizacion || ' licitud(es)  pendiente(s) por Digitalizar ';            
            else
             pv_mensaje:=  'Estimado Socio Ud. tiene ' || ln_pend_digitalizacion || ' licitud(es)  pendiente(s) por Digitalizar desde ' || ld_fecha_digitalizacion;
            end if;
            begin
              select case when nvl(numero_rechazo,0)>=3 then '1' else '0' end into Pv_Forzar 
              from SOCIOS_INTENTO_LICITUDES_WEB_APP 
              where codigo_socio=Pn_Codigo_Socio;
            exception when no_data_found then
              Pv_Forzar:='0';
             end;      
            return;
        end if;*/
  exception when others then
    Pv_error:='Error al revisar licitudes pendientes..';
  end P_VERIFICA_LICITUDES_APP_WEB;

  PROCEDURE P_OBTIENE_LICITUDES_APP_WEB(pn_codigo_socio           in number,
                                           c_datos               out ref_cursor,
                                           Pv_CodigoError        out varchar2
    )
    IS
    BEGIN
      OPEN c_datos FOR 
      select la.secuencia as codigo,la.movi_fecha_sistema as fecha, la.saldo_transa as acumulado, conf.descripcion, la.tipo_licitud
             from capta_transa_licitud_acumulado la
             inner join CONF_CODIGO_CONCEPTOS_TRAN_TN conf 
                   on conf.codigo_producto= la.codigo_producto 
                   and conf.codigo_transaccion= la.codigo_Transaccion 
                   and conf.codigo_concepto = la.codigo_concepto
                   and codigo_tipo_cli=1
                   and codigo_act_financiera=1
             where estado = 'N' 
                   and codigo_socio=pn_codigo_socio
             order by movi_fecha_sistema desc;
    EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError := (sqlerrm);
  END P_OBTIENE_LICITUDES_APP_WEB;
  
  PROCEDURE P_GRABA_LICITUD_APP_WEB(PN_SECUENCIA               in number,
                                 Pn_CODIGO_SOCIO               in number,
                                 Pv_ORIGEN_FONDOS              in varchar2,
                                 Pv_UTLIZACION_FONDOS          in varchar2,
                                 PN_COD_FONDOS_DESTINO         in number,
                                 PN_COD_FONDS_PROVE            in number,
                                 Pv_ORIGEN_FONDOS_OTROS        in varchar2,
                                 Pv_UTLIZACION_FONDOS_OTROS    in varchar2,
                                 Pn_CODIGO_EMPRESA             in number,
                                 Pv_CodigoError                out Varchar2)
  IS
       ln_codigo_producto number;
       ln_CUEN_NUMERO_CUENTA number;
       ln_SALDO_TRANSA number;
       ld_MOVI_FECHA_IMPRESION date;
       ln_CODIGO_MONEDA number;
       ln_CODIGO_USUARIO number:=3;
       ln_CODIGO_SUCURSAL number;
       ln_CODIGO_AGENCIA number;
       lv_NOMBRE_REALTRANSAC varchar2(400);
       lv_DIRECC_REALTRANSAC varchar2(1000);
       lv_CI_RUC_REALTRANSAC varchar2(50);
       lv_CIUDAD_REALTRANSAC varchar2(100);
       lv_TELEF_REALTRANSAC varchar2(50);
       lv_COD_OCUP_REALTRANSAC varchar2(20);
       lv_COD_OCUP_PRIN_REALTRANSAC varchar2(20);
       lv_COD_DEST_DET_REALTRANSAC varchar2(20);
       lv_COD_PROF_REALTRANSAC varchar2(20);
       lv_LUG_TRAB_REALTRANSAC varchar2(200):='';
       lv_DIREC_TRAB_REALTRANSAC varchar2(1000);
       lv_TIPO_IDEN_REALTRANSAC varchar2(20);
       ln_codigo_tipo_persona number;
  BEGIN           
    
    begin
        select codigo_producto, cuen_numero_cuenta, codigo_moneda,saldo_transa,current_date
        into ln_codigo_producto,ln_CUEN_NUMERO_CUENTA,ln_CODIGO_MONEDA,ln_SALDO_TRANSA,ld_MOVI_FECHA_IMPRESION
        from capta_transa_licitud_acumulado la
        where secuencia=PN_SECUENCIA
        and CODIGO_SOCIO=Pn_CODIGO_SOCIO
        and CODIGO_EMPRESA=Pn_CODIGO_EMPRESA;
    exception when others then
      Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(01) ' || (sqlerrm);
      return;
    end;        
       
	-- cambio 26/10/2024    
   begin   
          
        select 1, codigo_agencia 
        into ln_codigo_agencia, ln_codigo_sucursal
        from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(pn_codigo_socio));        
         
        select codigo_tipo_persona
        into ln_codigo_tipo_persona
        from vimacoop.pers_personas
        where codigo_persona=pn_codigo_socio;
        
        if ln_codigo_tipo_persona=1 then -- naturales
          
          begin
            
            select p.apellido_paterno||' '||p.apellido_materno||' '||p.nombres, pp.numero_identificacion, (select abreviado 
                           from VIMACOOP.sifv_tipos_identificaciones tid
                           where tid.codigo_tipo_identificacion = pp.codigo_tipo_identificacion)
            into lv_nombre_realtransac, lv_ci_ruc_realtransac, lv_tipo_iden_realtransac
            from vimacoop.pers_representantes r
            inner join vimacoop.pers_personas_naturales p
            on p.codigo_persona=r.codigo_persona_repres
            inner join vimacoop.pers_personas pp
            on pp.codigo_persona=p.codigo_persona
            where r.codigo_persona=pn_codigo_socio
            and r.codigo_tipo_representante=3
            and r.estado='1';
            
          exception when no_data_found then
            
            select p.apellido_paterno||' '||p.apellido_materno||' '||p.nombres, pp.numero_identificacion, (select abreviado 
                           from VIMACOOP.sifv_tipos_identificaciones tid
                           where tid.codigo_tipo_identificacion = pp.codigo_tipo_identificacion)
            into lv_nombre_realtransac, lv_ci_ruc_realtransac, lv_tipo_iden_realtransac
            from vimacoop.pers_personas_naturales p
            inner join vimacoop.pers_personas pp
            on pp.codigo_persona=p.codigo_persona
            where p.codigo_persona=pn_codigo_socio;
            
          end;
          
        else -- juridica
          
          select p.apellido_paterno||' '||p.apellido_materno||' '||p.nombres, pp.numero_identificacion, (select abreviado 
                         from VIMACOOP.sifv_tipos_identificaciones tid
                         where tid.codigo_tipo_identificacion = pp.codigo_tipo_identificacion)
          into lv_nombre_realtransac, lv_ci_ruc_realtransac, lv_tipo_iden_realtransac
          from vimacoop.pers_representantes r
          inner join vimacoop.pers_personas_naturales p
          on p.codigo_persona=r.codigo_persona_repres
          inner join vimacoop.pers_personas pp
          on pp.codigo_persona=p.codigo_persona
          where r.codigo_persona=pn_codigo_socio
          and r.codigo_tipo_representante=1
          and r.estado='1';
          
        end if;                
    exception when others then
      Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(02)' || (sqlerrm);
      return;
    end;  
   
    begin
        /*select mcli_telefonos
        into lv_TELEF_REALTRANSAC
        from SOCIOS_DIRECCIONES 
        where codigo_socio=Pn_CODIGO_SOCIO and rownum = 1 
        order by fecha_ingreso desc;*/
        SELECT 
              ( select numero 
                from vimacoop.pers_telefonos_fijo tf
                where tf.codigo_persona = p.codigo_persona
                and tf.numero_registro  = ( select max(numero_registro)
                                            from vimacoop.pers_telefonos_fijo 
                                            where codigo_persona = p.codigo_persona ) 
                and rownum = 1 )
        INTO lv_telef_realtransac
        FROM VIMACOOP.pers_personas p 
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left  join VIMACOOP.Pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.codigo_persona = pn_codigo_socio;        
    exception when others then
      Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(03)' || (sqlerrm);
      return;
    end;    
     
     begin
       /*select codigo_sector, codigo_subsector,codigo_industria_nivel1, direccion, razon_social
       into lv_COD_OCUP_REALTRANSAC,lv_COD_OCUP_PRIN_REALTRANSAC, lv_COD_DEST_DET_REALTRANSAC, lv_DIREC_TRAB_REALTRANSAC, lv_LUG_TRAB_REALTRANSAC
       from socios_trabajo_principal
       where codigo_socio=Pn_CODIGO_SOCIO and rownum = 1 
       order by fecha_ingreso desc;*/
        SELECT 
              ( select codigo_actividad
                from VIMACOOP.pers_fuentes_ingreso
                where codigo_persona = p.codigo_persona
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = p.codigo_persona and principal=1)
                and principal=1 and rownum=1
              ) as codigo_sector,
              
              ( select (select ac.codigo from vimacoop.sifv_actividades_economicas ac
                        where ac.nivel = 2 and substr(ac.codigo,1,3) = substr(t.codigo_actividad,1,3))
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = p.codigo_persona
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = p.codigo_persona and principal=1)
                and principal=1 and rownum=1
              ) as codigo_subsector,
              
              ( select t.codigo_actividad
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = p.codigo_persona
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = p.codigo_persona and principal=1)
                and principal=1 and estado = 1 and rownum = 1 
              ) as codigo_industria_nivel1,

              ( select calle_principal||' '||numero||' '||calle_secundaria
                from VIMACOOP.pers_fuentes_ingreso
                where codigo_persona = p.codigo_persona
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = p.codigo_persona) and principal=1
                and rownum=1
              ) as direccion,
              
              ( select t.razon_social
                from VIMACOOP.pers_fuentes_ingreso t
                where codigo_persona = p.codigo_persona
                and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                        where codigo_persona = p.codigo_persona and principal=1)
                and principal = 1 and rownum=1
              ) as razon_social
              
        INTO lv_cod_ocup_realtransac,
             lv_cod_ocup_prin_realtransac, 
             lv_cod_dest_det_realtransac, 
             lv_direc_trab_realtransac, 
             lv_lug_trab_realtransac      
             
        FROM VIMACOOP.pers_personas p 
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left  join VIMACOOP.Pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.codigo_persona = pn_codigo_socio;       
     exception when no_data_found then
       lv_COD_OCUP_REALTRANSAC:='';
       lv_COD_OCUP_PRIN_REALTRANSAC:=''; 
       lv_COD_DEST_DET_REALTRANSAC:='';
       lv_DIREC_TRAB_REALTRANSAC:='';
       lv_LUG_TRAB_REALTRANSAC:='';
     when others then
       Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(04)' || (sqlerrm);
       return;
     end;     
     
    begin
       /*select ' Calle Principal :    ' || mcli_calle_prin || '    No:    ' ||mcli_numerocasa || '        Calle Secundaria:   '|| mcli_calle_secu ||' - '|| mcli_sector 
       into  lv_DIRECC_REALTRANSAC
       from socios_direcciones
              where codigo_socio=Pn_CODIGO_SOCIO
              and rownum = 1 
       order by fecha_ingreso desc;*/
       SELECT
              ( select ' Calle Principal :    '||d.calle_principal||'    No:    '||d.Numero_Casa||'        Calle Secundaria:   '||d.Calle_Secundaria||' - '||d.sector 
                from VIMACOOP.Pers_Direcciones d
                where codigo_persona = p.codigo_persona
                and numero_registro = ( select max(numero_registro) 
                                        from VIMACOOP.Pers_Direcciones
                                        where codigo_persona = p.codigo_persona ) and rownum=1
              ) as direccion

        INTO lv_direcc_realtransac      
        FROM VIMACOOP.pers_personas p 
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left  join VIMACOOP.Pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.codigo_persona = pn_codigo_socio;       
    exception when others then
      Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(05)' || (sqlerrm);
      return;
    end;
     
     begin
     /*select trim(descripcion) 
          into lv_CIUDAD_REALTRANSAC
     from socios_direcciones,
            socios_lugares
            where codigo_socio=Pn_CODIGO_SOCIO 
            and fecha_ingreso=
            (select max(fecha_ingreso) 
            from socios_direcciones where codigo_socio=Pn_CODIGO_SOCIO)            
            and trim(codigo)=trim(substr(mcli_lugar_dir,1,6)) and rownum=1; */ 
       SELECT vsd.ciudad 
       INTO  lv_ciudad_realtransac 
       FROM  vsociosdirecciones vsd
       WHERE vsd.codigo_socio = pn_codigo_socio;            
      exception when no_data_found then
      lv_CIUDAD_REALTRANSAC:='.';
      --else
        --Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(06)' || (sqlerrm);
        --return;
     end;      
       
     begin      
      /*select codigo_profesion 
      into lv_COD_PROF_REALTRANSAC
         from SOCIOS_SOLISOC_PERS_NATURAL 
         where codigo_socio = Pn_CODIGO_SOCIO;*/  
      SELECT
             pn.codigo_profesion
      INTO lv_COD_PROF_REALTRANSAC
      FROM VIMACOOP.pers_personas p 
          left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
          left  join VIMACOOP.Pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
      WHERE p.codigo_persona = pn_codigo_socio;           
      exception when no_data_found then
      lv_COD_PROF_REALTRANSAC:='.';
      --else
        --Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(07)' || (sqlerrm);
        --return;
     end;      

      P_GRABA_RECHAZO_LICITUDES_APP_WEB(
         Pn_CODIGO_EMPRESA,
         Pn_CODIGO_SOCIO,
         '0',
         'Desde Licitud',
         Pv_CodigoError
      );
      
      if Pv_CodigoError is not null then
        Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(08) ' || Pv_CodigoError;
        return;
      end if;
         
      P_GRABA_LICITUD(ln_CUEN_NUMERO_CUENTA,
         ln_SALDO_TRANSA,
         ld_MOVI_FECHA_IMPRESION,
         ln_CODIGO_MONEDA,
         Pn_CODIGO_EMPRESA,
         Pn_CODIGO_SOCIO,
         ln_CODIGO_USUARIO,
         ln_CODIGO_SUCURSAL,
         ln_CODIGO_AGENCIA,
         lv_NOMBRE_REALTRANSAC,
         lv_DIRECC_REALTRANSAC,
         lv_CI_RUC_REALTRANSAC,
         lv_CIUDAD_REALTRANSAC,
         lv_TELEF_REALTRANSAC,
         lv_COD_OCUP_REALTRANSAC,
         lv_COD_OCUP_PRIN_REALTRANSAC,
         lv_COD_DEST_DET_REALTRANSAC,
         lv_COD_PROF_REALTRANSAC,-- profesion
         lv_LUG_TRAB_REALTRANSAC,
         lv_DIREC_TRAB_REALTRANSAC,
         Pv_ORIGEN_FONDOS,
         Pv_UTLIZACION_FONDOS,
         PN_SECUENCIA,
         PN_COD_FONDOS_DESTINO,
         PN_COD_FONDS_PROVE,
         Pv_ORIGEN_FONDOS_OTROS,
         Pv_UTLIZACION_FONDOS_OTROS,
         lv_TIPO_IDEN_REALTRANSAC,
         --==#region LICITUD DE FONDOS MODIFICADOS
         'S',
         '',
         --==#endregion LICITUD DE FONDOS MODIFICADOS
         Pv_CodigoError);
         
      if Pv_CodigoError is not null then
        Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(09) ' || Pv_CodigoError;
        return;
      end if;
         
   EXCEPTION WHEN OTHERS THEN
      Pv_CodigoError := 'P_GRABA_LICITUD_APP_WEB(Error general)' || (sqlerrm);
      return;
  END P_GRABA_LICITUD_APP_WEB;  
  
  
PROCEDURE P_REPORTE_LICITUD           (pv_tipo_busqueda      in varchar2,
                                       pv_filtro             in varchar2,
                                       pd_fecha_inicial      in date,
                                       pd_fecha_final        in date,
                                       pv_estado             in varchar2,
                                       pn_codigo_sucursal    in number,
                                       pn_tipo_agencia       in varchar2,
                                       c_datos               out ref_cursor,
                                       Pv_Error              out varchar2)  
  is
  
  BEGIN
    
   
    if pv_tipo_busqueda = 'SO' then--Recupera las licitudes del socio y fechas
      OPEN c_datos FOR 
        select tab.*, ROWNUM ORDEN  from(
        select la.codigo_socio,(f_nombre_socio(la.codigo_socio)) nombre_socio,
               la.secuencia, la.abrevi_transa,la.movi_fecha_sistema,la.movi_fecha_impresion,
               la.modulo, la.cuen_numero_cuenta, la.saldo_transa, la.codigo_socio_origen,
               la.codigo_usuario,la.codigo_producto,
               (select descripcion from conf_productos
                where codigo_producto = la.codigo_producto
                and codigo_act_financiera = 1) descripcion_producto,
                la.codigo_concepto,
                la.codigo_sucursal, (f_nombre_sucursal(la.Codigo_Sucursal)) nombre_sucursal,
                la.sucursal_imprime, (f_nombre_sucursal(la.sucursal_imprime))nombre_sucursal_imprime,
                la.codigo_user_imprime, (f_nombre_usuario(la.codigo_user_imprime))nombre_usuario_imprime,
                (select descripcion from CONF_CODIGO_CONCEPTOS_TRAN_TN conf
              where conf.codigo_producto= la.codigo_producto 
              and conf.codigo_transaccion= la.codigo_Transaccion 
              and conf.codigo_concepto = la.codigo_concepto
              and codigo_tipo_cli=1
              and codigo_act_financiera=1 and rownum =1) descripcion_Transaccion,
              la.valor_transaccion,          
             ( select descripcion from CONF_TIPOS_FONDOS ct
              where ct.tipo =2 and  ct.codigo in 
              (select (cod_fonds_prove) from capta_licitud_datos   
              where secuencia= la.secuencia ))origen_fondos,
              ( select descripcion from CONF_TIPOS_FONDOS ct
              where ct.tipo =1 and  ct.codigo in 
              (select max(cod_fondos_destino) from capta_licitud_datos   
              where secuencia= la.secuencia))destino_fondos,
              /*(select max(descripcion) from CONF_ACTIV_ECO_SOCIO conf
              where conf.codigo in (
              select codigo_industria_nivel1 from socios_trabajo_principal1 st
              where st.codigo_socio = la.codigo_socio  and fecha_ingreso in 
              (  select max(fecha_ingreso) from socios_trabajo_principal1 st1
              where st1.codigo_socio= st.codigo_socio))) actividad_economica,*/
            ( select max(conf.descripcion) 
              from VIMACOOP.sifv_actividades_economicas conf
              where conf.codigo in ( select codigo_industria_nivel1 from socios_trabajo_principal1 st
                                     where st.codigo_socio = la.codigo_socio  and fecha_ingreso in 
                                   ( select max(fecha_ingreso) from socios_trabajo_principal1 st1
                                     where st1.codigo_socio= st.codigo_socio))
             ) as actividad_economica,
             
               (select ct.descripcion from CAPTA_LICITUD_DATOS_ORIGEN_AUDI aud, CONF_TIPOS_FONDOS ct
               where ct.tipo =2 and aud.codigo_ori_fondos = ct.codigo and  ROWNUM=1 
               and aud.secuencia = la.secuencia)regulacion
        from capta_transa_licitud_acumulado la
        where la.codigo_socio = pv_filtro
        and la.estado  = case when pv_estado ='T' then estado
                         else pv_estado end
        and la.codigo_sucursal = case when pn_tipo_agencia ='TS' THEN codigo_sucursal 
                               else pn_codigo_sucursal  end 
        and trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final                     
        order by codigo_socio, movi_fecha_sistema
        ) tab --where upper(nombre_socio) like '%'||upper(pv_filtro)||'%'
        ;
    end if;

    if pv_tipo_busqueda = 'FE' then--Busqueda por fecha
      OPEN c_datos FOR 
               select ROWNUM ORDEN, la.codigo_socio,(f_nombre_socio(la.codigo_socio)) nombre_socio,
               la.secuencia, la.abrevi_transa,la.movi_fecha_sistema,la.movi_fecha_impresion,
               la.modulo, la.cuen_numero_cuenta, la.saldo_transa, la.codigo_socio_origen,
               la.codigo_usuario,la.codigo_producto,
               (select descripcion from conf_productos
                where codigo_producto = la.codigo_producto
                and codigo_act_financiera = 1) descripcion_producto,
                la.codigo_concepto,
                la.codigo_sucursal, (f_nombre_sucursal(la.Codigo_Sucursal)) nombre_sucursal,
                la.sucursal_imprime, (f_nombre_sucursal(la.sucursal_imprime))nombre_sucursal_imprime,
                la.codigo_user_imprime, (f_nombre_usuario(la.codigo_user_imprime))nombre_usuario_imprime,
                (select descripcion from CONF_CODIGO_CONCEPTOS_TRAN_TN conf
              where conf.codigo_producto= la.codigo_producto 
              and conf.codigo_transaccion= la.codigo_Transaccion 
              and conf.codigo_concepto = la.codigo_concepto
              and codigo_tipo_cli=1
              and codigo_act_financiera=1 and rownum =1) descripcion_Transaccion,
              la.valor_transaccion,          
             ( select descripcion from CONF_TIPOS_FONDOS ct
              where ct.tipo =2 and  ct.codigo in 
              (select (cod_fonds_prove) from capta_licitud_datos   
              where secuencia= la.secuencia ))origen_fondos,
              ( select descripcion from CONF_TIPOS_FONDOS ct
              where ct.tipo =1 and  ct.codigo in 
              (select max(cod_fondos_destino) from capta_licitud_datos   
              where secuencia= la.secuencia))destino_fondos,
              /*(select max(descripcion) from CONF_ACTIV_ECO_SOCIO conf
              where conf.codigo in (
              select codigo_industria_nivel1 from socios_trabajo_principal1 st
              where st.codigo_socio = la.codigo_socio  and fecha_ingreso in (  select max(fecha_ingreso) from socios_trabajo_principal1 st1
              where st1.codigo_socio= st.codigo_socio))) actividad_economica,*/
            ( select max(conf.descripcion) 
              from VIMACOOP.sifv_actividades_economicas conf
              where conf.codigo in ( select codigo_industria_nivel1 from socios_trabajo_principal1 st
                                     where st.codigo_socio = la.codigo_socio  and fecha_ingreso in 
                                   ( select max(fecha_ingreso) from socios_trabajo_principal1 st1
                                     where st1.codigo_socio= st.codigo_socio))
            ) as actividad_economica,              
              
              (select ct.descripcion from CAPTA_LICITUD_DATOS_ORIGEN_AUDI aud, CONF_TIPOS_FONDOS ct
               where ct.tipo =2 and aud.codigo_ori_fondos = ct.codigo and  ROWNUM=1 
               and aud.secuencia = la.secuencia)regulacion
        from capta_transa_licitud_acumulado la
        where la.estado  = case when pv_estado ='T' then estado
                         else pv_estado end
        and codigo_sucursal = case when pn_tipo_agencia ='TS' THEN codigo_sucursal 
                               else pn_codigo_sucursal 
                               end 
        and trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final
        order by codigo_socio, movi_fecha_sistema;
    end if;
    
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='Error al imprimir reporte de Licitudes...' || sqlerrm;
  END P_REPORTE_LICITUD;
  
  
  PROCEDURE P_PERMISOS_LICITUD_USU(  pn_codigo_empresa      in number,
                                     pn_codigo_usuario      in number,
                                     pv_codigo_rol          in varchar2,                                  
                                     c_datos                out ref_cursor,
                                     Pv_Error               out varchar2)  
  is
  
  BEGIN       
 
      OPEN c_datos FOR 
       select cp.ROL_LICITUD, cp.codigo_rol from SIFV_LICITUD_ROLES cp 
       where upper(cp.codigo_rol) = upper( pv_codigo_rol) and codigo_empresa= pn_codigo_empresa;
    
  EXCEPTION WHEN OTHERS THEN
    Pv_error:='Error al obtener tipo de permiso...' || sqlerrm;
  END P_PERMISOS_LICITUD_USU;
  
  ------
  
    PROCEDURE P_GRABA_LICITUD_ORI_MOD   (Pn_secuencia                  in number,
                                         Pn_cuen_numero_cuenta         in number,
                                         Pn_codigo_usuario             in number,
                                         Pn_codigo_sucursal            in number,
                                         Pn_codigo_origen_fondos       in number,
                                         Pv_VVplaca                    VARCHAR2,
                                         Pv_VVmarca                    in varchar2,
                                         Pv_VVmodelo                   in varchar2,
                                         Pv_VVanio                     in varchar2,
                                         Pv_VItipo                     in varchar2,
                                         Pv_VIdireccion                in varchar2,
                                         Pv_VIduenio                   in varchar2,
                                         Pv_Gremesadora                in varchar2,
                                         Pv_Gpais_proc                 in varchar2,
                                         Pv_Gnombre_remi               in varchar2,
                                         Pv_Llugar_trabajo             in varchar2,
                                         Pv_Ltiempo_aho                in varchar2,
                                         Pv_Lubicacion_aho             in varchar2,
                                         Pv_Hantecesor                 in varchar2,
                                         Pv_Potorgante                 in varchar2,
                                         Pv_Ddeudor                    in varchar2,
                                         Pv_COMPRADOR                  in varchar2,
                                         Pv_PARENTESCO                 in varchar2,
                                         Pv_MOTIVO                     in varchar2,
                                         pv_actividad_eco_nego         in varchar2,
                                         pv_lugar_negocio              in varchar2,
                                         pv_periodo_venta              in varchar2,
                                         pv_ins_mant_inversion         in varchar2,
                                         pv_nombre_prestamista         in varchar2,
                                         Pv_CodigoError                out Varchar2)
  IS
  ln_rol_permitido   number:=0;
  ln_existe_mod      number:=0;
  lv_desripcion      varchar2(200);
  BEGIN
 
  select count (*) into ln_rol_permitido
  from SIFV_LICITUD_ROLES sl , sifv_usuarios_roles  su
  where su.codigo_usuario= Pn_codigo_usuario and su.codigo_sucursal = Pn_codigo_sucursal
  and   su.codigo_rol = sl.codigo_rol;
  
  if ln_rol_permitido =0 then
    Pv_CodigoError:='No tiene permisos para modificar la licitud';
    return;
  end if;
  
  select count(*) into ln_existe_mod 
  from CAPTA_LICITUD_DATOS_ORIGEN_AUDI
  where secuencia = Pn_secuencia;
  
  if ln_existe_mod>0 then
    Pv_CodigoError:='Solo se puede modificar el origen de los fondos una vez.';
    return;
  end if;

    begin
      
       insert into CAPTA_LICITUD_DATOS_ORIGEN_AUDI
      select cl.secuencia,  cd.COD_FONDS_PROVE,  cl.vvplaca, cl.vvmarca, cl.vvmodelo,
             cl.vvanio, cl.vitipo,  cl.vidireccion, cl.viduenio, cl.gremesadora,
             cl.gpais_proc,  cl.gnombre_remi, cl.llugar_trabajo, cl.ltiempo_aho, cl.lubicacion_aho,
             cl.hantecesor,  cl.potorgante,  cl.ddeudor,  cl.comprador,  cl.parentesco,
             cl.motivo, Pn_codigo_usuario, Pn_codigo_sucursal, sysdate, 
             cl.actividad_eco_nego,
             cl.lugar_negocio,
             cl.periodo_venta,
             cl.ins_mant_inversion,
             cl.nombre_prestamista 
             from capta_licitud_datos_origen cl , capta_licitud_datos cd
      where cl.secuencia = cd.secuencia and cl.secuencia = Pn_secuencia;
      
        select upper(descripcion) into lv_desripcion from CONF_TIPOS_FONDOS ct
        where ct.tipo =2 and ct.codigo = Pn_codigo_origen_fondos;
              
          UPDATE CAPTA_LICITUD_DATOS
          SET COD_FONDS_PROVE = Pn_codigo_origen_fondos,
          ORIGEN_FONDOS       = lv_desripcion
          where secuencia     = Pn_secuencia;
         
         update  capta_licitud_datos_origen
         set     secuencia     =  pn_secuencia,
                 vvplaca       =  pv_vvplaca, 
                 vvmarca       =  pv_vvmarca,
                 vvmodelo      =  pv_vvmodelo,
                 vvanio        =  pv_vvanio,
                 vitipo        =  pv_vitipo, 
                 vidireccion   =  pv_vidireccion,
                 viduenio      =  pv_viduenio,
                 gremesadora   =  pv_gremesadora,
                 gpais_proc    =  pv_gpais_proc,
                 gnombre_remi  =  pv_gnombre_remi,
                 llugar_trabajo=  pv_llugar_trabajo, 
                 ltiempo_aho   =  pv_ltiempo_aho,
                 lubicacion_aho=  pv_lubicacion_aho,
                 hantecesor    =  pv_hantecesor,
                 potorgante    =  pv_potorgante,
                 ddeudor       =  pv_ddeudor,
                 comprador     =  pv_comprador,
                 parentesco    =  pv_parentesco,
                 motivo        =  pv_motivo,
                 actividad_eco_nego = pv_actividad_eco_nego,-- VARCHAR2(200),
                 lugar_negocio = pv_lugar_negocio,--      VARCHAR2(200),
                 periodo_venta = pv_periodo_venta,--      VARCHAR2(200),
                 ins_mant_inversion = pv_ins_mant_inversion,-- VARCHAR2(200),
                 nombre_prestamista = pv_nombre_prestamista -- VARCHAR2(200)         
          where secuencia = Pn_secuencia;
         
    exception when others then
        Pv_CodigoError := SQLERRM;
        return;
    end;

  EXCEPTION WHEN OTHERS THEN
     Pv_CodigoError := (sqlerrm);
  END P_GRABA_LICITUD_ORI_MOD;
  
  ---
  PROCEDURE P_VALIDA_TRANSAC_ACUMULADAS(Pn_codigo_socio       IN NUMBER,
                                        ln_cuen_numero_cuenta in number,
                                        ln_codigo_producto    in number,
                                        Pv_fecha_inicial      IN VARCHAR2,
                                        Pv_deb_cred           IN VARCHAR2,
                                        Pn_cod_movi_ult_licit IN NUMBER,
                                        Pn_acumula_transa     OUT NUMBER, 
                                        Pv_Error              OUT VARCHAR2)   
  IS
     ln_total_transa_mes       number:=0;
     ln_valor_restar_banred   number:=0;
     ln_acumula_transa_mes     number:=0;
     lv_fecha_incial           date:=to_date(Pv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss');
     
  BEGIN 

       for t in (
              select * from (
                  select ct.*,
                         (SELECT deb_cre
                         FROM CONF_TRANSACCIONES_TN 
                         where codigo_act_financiera=ct.codigo_act_financiera
                         and codigo_producto=ct.codigo_producto
                         and codigo_transaccion=ct.codigo_transaccion
                         and codigo_tipo_cli=1) DEBITO_CREDITO                          
                  from CAPTA_CONF_TRANSA_LICITUD ct
                  where control='G'
              ) tab where debito_credito=Pv_deb_cred
       ) loop
            --ACUMULADO POR SOCIO
            if Pn_cod_movi_ult_licit<>0 then --esto se coloca el 29/11/2022 para evitar que no haga licitudes cuando las transacciones se generan a la misma fecha y hora, caso de acreditacion de spi
                
                SELECT NVL(SUM(tr.movi_total_transa), 0) /*+ USE_NL(sc tr) */
                into ln_total_transa_mes
                --FROM capta_transacciones_tn tr
                FROM COOPCREA.CAPTA_TRANSACCIONES_TN_LICITUD tr
                JOIN capta_cuentas_socios sc ON tr.cuen_numero_cuenta = sc.cuen_numero_cuenta
                  AND tr.codigo_producto = sc.codigo_producto
                WHERE sc.codigo_socio = Pn_codigo_socio
                AND tr.cuen_numero_cuenta = ln_cuen_numero_cuenta -- agregado el 25/01/2022
                AND tr.movi_fecha_transa >= lv_fecha_incial
                AND tr.movi_fecha_transa <= SYSDATE
                AND tr.codigo_producto=t.codigo_producto
                and tr.codigo_transaccion=t.codigo_transaccion
                and tr.codigo_concepto=t.codigo_concepto
              -- ================================= TEMPORAL POR PROBLEMA BANRED =================================                    
                and tr.codigo_movimiento > Pn_cod_movi_ult_licit;
            ELSE

                SELECT NVL(SUM(tr.movi_total_transa), 0) /*+ USE_NL(sc tr) */
                into ln_total_transa_mes
                --FROM capta_transacciones_tn tr
                FROM COOPCREA.CAPTA_TRANSACCIONES_TN_LICITUD tr
                JOIN capta_cuentas_socios sc ON tr.cuen_numero_cuenta = sc.cuen_numero_cuenta
                  AND tr.codigo_producto = sc.codigo_producto
                WHERE sc.codigo_socio = Pn_codigo_socio
                AND tr.cuen_numero_cuenta = ln_cuen_numero_cuenta -- agregado el 25/01/2022
                AND tr.movi_fecha_transa >= lv_fecha_incial
                AND tr.movi_fecha_transa <= SYSDATE
                AND tr.codigo_producto=t.codigo_producto
                and tr.codigo_transaccion=t.codigo_transaccion
                and tr.codigo_concepto=t.codigo_concepto
                and tr.codigo_producto=ln_codigo_producto;          
                          
            end if; 

            /*if (ln_total_transa_mes - ln_valor_restar_banred)>0 then
                   ln_acumula_transa_mes:=ln_acumula_transa_mes+(ln_total_transa_mes - ln_valor_restar_banred);
            end if;*/
            ln_acumula_transa_mes:=ln_acumula_transa_mes+ln_total_transa_mes;
       end loop; 
       
       Pn_acumula_transa:=ln_acumula_transa_mes;
       
        
  EXCEPTION WHEN OTHERS THEN
       Pv_Error:='Error al verificar transacciones acumuladas...' || sqlerrm;
       return;
  END P_VALIDA_TRANSAC_ACUMULADAS;
  ---
  
  PROCEDURE P_OBTIENE_ULT_LICITUD(Pn_codigo_socio       IN NUMBER,
                                  Pv_debito_credito     IN VARCHAR2,
                                  Pv_control            IN VARCHAR2, --agregado el parametro el 29/08/2022 para que saque la ultima licitud de acuerdo al tipo de control
                                  Pv_fecha_incial       OUT VARCHAR2,
                                  Pv_modulo             OUT VARCHAR2,
                                  Pn_cod_movi_ult_lic   OUT NUMBER,
                                  Pv_Error              OUT VARCHAR2)
                                   
  IS  
     lv_fecha_ult_licitud     varchar2(20):=null;
     lv_fecha_inicial         varchar2(20):=to_char(trunc(sysdate,'MM'),'dd/mm/yyyy hh24:mi:ss');
  BEGIN
     --MOD. EL 5/05/2022 obtiene la ?ltima licitud generada. 
     begin 
        select to_char(max(movi_fecha_sistema),'dd/mm/yyyy hh24:mi:ss'), MAX(modulo), MAX(codigo_movimiento)
        into lv_fecha_ult_licitud, Pv_modulo, Pn_cod_movi_ult_lic 
        from CAPTA_TRANSA_LICITUD_ACUMULADO 
        where codigo_socio=Pn_codigo_socio
        and movi_fecha_sistema=
        (SELECT max(movi_fecha_sistema) 
        FROM CAPTA_TRANSA_LICITUD_ACUMULADO 
        where codigo_socio=Pn_codigo_socio
        --and debito_credito=Pv_debito_credito
        and estado not in ('A')
        and control=Pv_control); --G o I
                
        if Pv_modulo not in ('TRANSACCIONES') then
           Pn_cod_movi_ult_lic:=0;
        end if; 

          
     exception when others then
        lv_fecha_ult_licitud:=lv_fecha_inicial;
        Pn_cod_movi_ult_lic:=0;
     end;
              
     if lv_fecha_ult_licitud is null then 
         lv_fecha_ult_licitud:=lv_fecha_inicial;
     end if;
         
     --agregado el 25/01/2022 para que tome licitudes solo del mes actual
     if to_date(lv_fecha_ult_licitud,'dd/mm/yyyy hh24:mi:ss')<to_date(lv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss') then     
         lv_fecha_ult_licitud:=lv_fecha_inicial;
     end if;
     --fin 25/01/2022 para que tome licitudes solo del mes actual
         
     if to_date(lv_fecha_ult_licitud,'dd/mm/yyyy hh24:mi:ss')>to_date(lv_fecha_inicial,'dd/mm/yyyy hh24:mi:ss') then
        --para que tome las transacciones posteriores a la ?ltima licitud.
        lv_fecha_inicial:=lv_fecha_ult_licitud;       
     end if;
     
     Pv_fecha_incial:=lv_fecha_inicial;
     /*
     IF Pn_codigo_socio=16893 THEN
       pv_fecha_incial:=to_date('01/06/2022','dd/mm/yyyy'); 
     END IF;
     */
   EXCEPTION WHEN OTHERS THEN
      Pv_Error:= 'Error al generar la licitud' || SQLERRM;
      return;     
   END P_OBTIENE_ULT_LICITUD;
   

  --==============================================================================
  --==============================================================================
  PROCEDURE P_VERIFICA_PERSONA_REALIZA_TRANSA(pn_codigo_movimiento    in number,
                                              pv_realiza_licitud      out varchar2,
                                              Pv_Error                OUT VARCHAR2)
                                   
  IS  
    lv_cedula_realiza_transa     varchar2(20):=null;
    ln_codigo_persona            number:=0;
    ld_fecha_naci                date:=null;
    ln_edad                      number:=0;
  BEGIN
    pv_realiza_licitud:='S';
    
    begin
      select cedula_realiza_transa
      into lv_cedula_realiza_transa
      from CAPTA_TRANSA_DATOS_ADIC
      where codigo_movimiento = pn_codigo_movimiento;
    exception when others then
      Pv_Error:= 'ERROR DATOS ADIC: ' || pn_codigo_movimiento || '---' ||  sqlerrm;
      lv_cedula_realiza_transa:=null;
      return;
    end;
    
    begin
      select codigo_persona
      into ln_codigo_persona
      from vimacoop.pers_personas
      where numero_identificacion = lv_cedula_realiza_transa;
    exception when no_data_found then
      ln_codigo_persona:=0;
      when others then
       pv_error:= 'Exception LICITUD: Obtener informacion del socio: ' || sqlerrm;
       return; 
    end;
    
    if ln_codigo_persona <> 0 then
      begin
        select fecha_nacimiento
        into ld_fecha_naci 
        from VIMACOOP.pers_personas_naturales pn
        where pn.codigo_persona = ln_codigo_persona;
      exception when others then
        ld_fecha_naci:=sysdate;
      end;
        
      select F_EDAD_SOCIO(ld_fecha_naci,trunc(sysdate)) 
      into ln_edad 
      FROM dual;
      
      if ln_edad > 0 then
        if nvl(ln_edad,0) < 18 then
          pv_realiza_licitud:='N';
        end if;
      end if;
    else
      begin
        select F_EDAD_SOCIO(to_date(rc2.fecha_nacim,'dd/MM/yyyy'),trunc(sysdate)) edad
        into ln_edad
        from cg_personas_rc2 rc2
        where rc2.cedula = lv_cedula_realiza_transa;
      exception when others then
        ln_edad:=0;
      end;
      
      if ln_edad > 0 then
        if nvl(ln_edad,0) < 18 then
          pv_realiza_licitud:='N';
        end if;
      end if;
    end if;
     
   EXCEPTION WHEN OTHERS THEN
      Pv_Error:= 'Exception BD: VERIFICA PERSONA REALIZA TRANSA LICITUD: ' || SQLERRM;
      return;     
   END P_VERIFICA_PERSONA_REALIZA_TRANSA;

  --==============================================================================
  --==============================================================================
  PROCEDURE P_GUARDA_LICITUD_DESTINO(pv_accion                   in varchar2,
                                     pn_secuencia                in number,
                                     pn_cuen_numero_cuenta       in number,
                                     pv_inv_prod_servicio        in varchar2,
                                     pv_adq_equipo_maquinaria    in varchar2,
                                     pv_pago_publicidad          in varchar2,
                                     pv_sueldo                   in varchar2,
                                     pv_bonificaciones           in varchar2,
                                     pv_decimo_xiii              in varchar2,
                                     pv_decimo_xiv               in varchar2,
                                     pv_error                    OUT VARCHAR2)
                                   
  IS  
  BEGIN
    if pv_accion = 'GRABAR' then
      insert into CAPTA_LICITUD_DATOS_DESTINO
      values(pn_secuencia,--             NUMBER not null,
             pn_cuen_numero_cuenta,--    NUMBER not null,
             pv_inv_prod_servicio,--     VARCHAR2(500),
             pv_adq_equipo_maquinaria,-- VARCHAR2(500),
             pv_pago_publicidad,--       VARCHAR2(500),
             pv_sueldo,--                VARCHAR2(400),
             pv_bonificaciones,--        VARCHAR2(400),
             pv_decimo_xiii,--           VARCHAR2(400),
             pv_decimo_xiv --            VARCHAR2(400)
            );
    else
      null;
    end if;      
     
   EXCEPTION WHEN OTHERS THEN
      Pv_Error:= 'Exception BD: GUARDAR LICITUD DESTINO: ' || SQLERRM;
      return;     
   END P_GUARDA_LICITUD_DESTINO;

  --==============================================================================
  --==============================================================================
  PROCEDURE P_REPORTE_LICITUD_FONDOS(pv_tipo_busqueda           in varchar2,
                                     pd_fecha_inicial           in date,
                                     pd_fecha_final             in date,
                                     pn_codigo_sucursal         in number,
                                     pn_codigo_usuario          in number,
                                     C_LICITUDES                out ref_cursor,
                                     pv_error                   OUT VARCHAR2)
                                   
  IS
      ln_codigo_suc_fin      number:=0;
      lv_codigo_rol          varchar2(50):=null;
      lv_tipo_reporte        varchar2(3):=null;
      ln_existe              number:=0;
  BEGIN
    --Valida permisos
     p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                'CAJA_REP_LICITUD', --pv_codigo_opcion
                                'IMPRIMIR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                 pv_error);
     if pv_error is not null then 
        return;
     end if;
     --fin validacion permisos
     
     select count(*) 
     into ln_existe 
     from CAPTA_CONF_USU_PERMISO_REPORT_LICITUD
     where codigo_usuario = pn_codigo_usuario
     and codigo_sucursal = pn_codigo_sucursal
     and estado = 'A'
     and tipo_permiso = 'USU';
       
     if ln_existe > 0 then
       select tipo_reporte 
       into lv_tipo_reporte 
       from CAPTA_CONF_USU_PERMISO_REPORT_LICITUD
       where codigo_usuario = pn_codigo_usuario
       and codigo_sucursal = pn_codigo_sucursal
       and estado = 'A'
       and tipo_permiso = 'USU';
       
       if lv_tipo_reporte = 'SUC' then
         ln_codigo_suc_fin:=pn_codigo_sucursal;
       else
         ln_codigo_suc_fin:=9999;
       end if;
     else
       select codigo_rol
       into lv_codigo_rol
       from sifv_usuarios_roles
       where codigo_usuario = pn_codigo_usuario
       and codigo_sucursal = pn_codigo_sucursal;
       
       ln_existe:=0;
       
       select count(*) 
       into ln_existe 
       from CAPTA_CONF_USU_PERMISO_REPORT_LICITUD
       where codigo_rol = lv_codigo_rol
       and codigo_sucursal = pn_codigo_sucursal
       and estado = 'A'
       and tipo_permiso = 'ROL';
       
       if ln_existe > 0 then
         select tipo_reporte 
         into lv_tipo_reporte 
         from CAPTA_CONF_USU_PERMISO_REPORT_LICITUD
         where codigo_rol = lv_codigo_rol
         and codigo_sucursal = pn_codigo_sucursal
         and estado = 'A'
         and tipo_permiso = 'ROL';
         
         if lv_tipo_reporte = 'SUC' then
           ln_codigo_suc_fin:=pn_codigo_sucursal;
         else
           ln_codigo_suc_fin:=9999;
         end if;
       else
         pv_error:='No puede generar el reporte debido a que su usuario o rol no esta configurado.';
         return;
       end if;
     end if;
     
    /*if pn_codigo_sucursal = -1 then
      ln_codigo_suc_fin:=9999;
    end if;*/
      
    if pv_tipo_busqueda = 'TO' then--todas la licitudes por fechas
      OPEN C_LICITUDES FOR
        select la.movi_fecha_sistema,
               la.codigo_socio,
               f_nombre_socio(la.codigo_socio) nombre_socio,
               la.abrevi_transa,
               F_DESCRIPCION_TRANSACCION_TN('TRX',--pv_tipo_busqueda      in varchar2,
                                            la.codigo_producto,--pn_codigo_producto    in number,
                                            la.codigo_transaccion,--pn_codigo_transaccion in number,
                                            la.codigo_concepto,--n_codigo_concepto    in number,
                                            0 -- pn_codigo_movimiento  in number
                                            ) descripcion_transaccion,
               
               la.valor_transaccion,
               (case when la.tipo_calculo = 'A' then 'ACUMULABLE'
                    when la.tipo_calculo = 'T' then 'TRANSACCION'
                      else 'NO DEFINIDO' end) tipo,
               
               la.codigo_usuario,
               f_nombre_usuario(la.codigo_usuario) nombre_usuario,
               la.codigo_sucursal,
               f_nombre_sucursal(la.codigo_sucursal) sucursal
        from capta_transa_licitud_acumulado la
        where trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final 
        and la.estado in('N','I')
        and la.codigo_sucursal in (select pn_codigo_sucursal from dual 
                                   union 
                                   select codigo_sucursal 
                                   from sifv_sucursales
                                   where codigo_sucursal between 0 and  ln_codigo_suc_fin)
        order by la.movi_fecha_sistema;
    end if;
    
    if pv_tipo_busqueda = 'US' then--Por Usuario
      OPEN C_LICITUDES FOR
        select la.movi_fecha_sistema,
               la.codigo_socio,
               f_nombre_socio(la.codigo_socio) nombre_socio,
               la.abrevi_transa,
               F_DESCRIPCION_TRANSACCION_TN('TRX',--pv_tipo_busqueda      in varchar2,
                                            la.codigo_producto,--pn_codigo_producto    in number,
                                            la.codigo_transaccion,--pn_codigo_transaccion in number,
                                            la.codigo_concepto,--n_codigo_concepto    in number,
                                            0 -- pn_codigo_movimiento  in number
                                            ) descripcion_transaccion,
               
               la.valor_transaccion,
               (case when la.tipo_calculo = 'A' then 'ACUMULABLE'
                    when la.tipo_calculo = 'T' then 'TRANSACCION'
                      else 'NO DEFINIDO' end) tipo,
               
               la.codigo_usuario,
               f_nombre_usuario(la.codigo_usuario) nombre_usuario,
               la.codigo_sucursal,
               f_nombre_sucursal(la.codigo_sucursal) sucursal
        from capta_transa_licitud_acumulado la
        where trunc(la.movi_fecha_sistema) between pd_fecha_inicial and pd_fecha_final 
        and la.estado in('N','I')
        and la.codigo_usuario = pn_codigo_usuario
        and la.codigo_sucursal in (select pn_codigo_sucursal from dual 
                                   union 
                                   select codigo_sucursal 
                                   from sifv_sucursales
                                   where codigo_sucursal between 0 and  ln_codigo_suc_fin)
        order by la.movi_fecha_sistema;
    end if;
    
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:= 'Exception BD: REPORTE LICITUD FONDOS: ' || SQLERRM;
    return;     
  END P_REPORTE_LICITUD_FONDOS;
   
end PK_ADMIN_LICITUD;
/
