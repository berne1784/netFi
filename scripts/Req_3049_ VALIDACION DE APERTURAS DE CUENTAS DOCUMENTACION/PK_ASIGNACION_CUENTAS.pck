CREATE OR REPLACE Package PK_ASIGNACION_CUENTAS is

  -- Author  : PATRICIO VILLALTA
  -- Created : 26/11/2012 09:34:39 a.m.
  -- Purpose : PAQUETE PARA LA ASIGNACION DE CUENTAS Y NUMEROS DE LIBRETA

  TYPE ref_cursor IS REF CURSOR;
 
 /*

  PROCEDURE P_OBTIENE_CUENTAS(Pn_Codigo_Empresa in number,
                              Pn_Codigo_moneda  in  number,
                              Pn_CodigoSocio    in number,
                              Pv_NombresSocio   out varchar2,
                              Pv_Identificacion out varchar2,
                              Pv_Error          out varchar2,
                              C_CUENTAS         out ref_cursor);
                              
                              */
 
  PROCEDURE P_OBTIENE_CUENTAS(Pn_Codigo_Empresa in number,
 Pn_Codigo_moneda in number,
 Pn_CodigoSocio in number,
 Pv_NombresSocio out varchar2,
 Pv_Identificacion out varchar2,
 Pv_Error out varchar2,
 C_CUENTAS out ref_cursor);


  PROCEDURE P_CUENTA_SELECCION( Pn_Codigo_Empresa   in number,
                                Pn_Codigo_moneda    in number,
                                Pn_CodigoSocio      in number,
                                Pn_CuenNumeroCuenta in number,
                                Pn_Codigo_Producto  in number,
                                C_CUENTAS           out ref_cursor);

   PROCEDURE P_FIRMANTES (Pn_CuenNumeroCuenta   IN     NUMBER,
                          Pn_Codigo_producto    IN     NUMBER,
                          Pn_Codigo_moneda      IN     NUMBER,
                          Pn_Tipo_cliente       IN     NUMBER,
                          Pn_Codigo_Empresa     IN     NUMBER,
                          C_FIRMANTES           OUT ref_cursor);

  PROCEDURE P_FIRMANTES_SELECCION(Pn_CuenNumeroCuenta  IN     NUMBER,
                                  Pn_Codigo_producto   IN     NUMBER,
                                  Pv_firm_numero_id    IN     VARCHAR2,
                                  Pn_Codigo_moneda     IN     NUMBER,
                                  Pn_Tipo_cliente      IN     NUMBER,
                                  Pn_Codigo_Empresa    IN     NUMBER,
                                  C_FIRMANTES       out ref_cursor);

  PROCEDURE P_TIPOS_FIRMANTES(C_TiposFimantes   out ref_cursor);

  PROCEDURE P_ASIGNA_CUENTA(Pn_Codigo_Empresa   in number,
                            Pn_Codigo_moneda    in number,
                            Pn_Cod_Act_Finan    in number,
                            Pn_Codigo_Tipo_Cli  in number,
                            Pn_Codigo_Producto  in number,
                            Pn_CodigoSocio      in number,
                            Pn_CuenNumeroCuenta in number,
                            Pv_SinonimoCuen     in varchar2,
                            Pv_IdentificaCuen   in varchar2,
                            Pv_BeneficiarioCuen in varchar2,
                            Pn_Tipo_firm_codigo in number,
                            Pn_Codigo_Usuario   in number,
                            Pv_Host             in varchar2,
                            Pv_Ejecutar         in varchar2,
                            Pv_Tipo_cuenta      in varchar2,
                            Pv_Cod_menor_edad   in number,
                            Pn_codigo_agencia   in number,
                            Pv_Error            out varchar2,
                            Pv_observaciones    in varchar2 default 'NORMAL',
                            pv_canal            in varchar2 default 'T');

  PROCEDURE P_ASIGNA_FIRMANTE(Pn_Codigo_Empresa     in number,
                              Pn_Codigo_moneda      in number,
                              Pn_Cod_Act_Finan      in number,
                              Pn_Codigo_Tipo_Cli    in number,
                              Pn_Codigo_Producto    in number,
                              Pn_CuenNumeroCuenta   in number,
                              Pv_iden_codigo        in varchar2,
                              Pv_firm_numero_id_nue in varchar2,
                              Pv_firm_numero_id_ant in varchar2,
                              Pv_firm_apellido_mat  in varchar2,
                              Pv_firm_apellido_pat  in varchar2,
                              Pv_firm_nombres       in varchar2,
                              Pv_firm_lugar_dir     in varchar2,
                              Pv_firm_calle_prin    in varchar2,
                              Pv_firm_calle_secu    in varchar2,
                              Pv_firm_sector        in varchar2,
                              Pv_firm_numerocasa    in varchar2,
                              Pv_firm_telefonos     in varchar2,
                              Pn_firm_principal     in number,
                              Pv_firm_sexo          in varchar2,
                              Pn_Codigo_Usuario     in number,
                              pv_terminal           in varchar2,
                              pv_es_socio           in varchar2,
                              pn_codigo_socio       in number,
                              pv_e_mail             in varchar2,
                              Pv_Ejecutar           in varchar2,
                              Pv_Error              out varchar2);
  
  --==================
  --==================
  PROCEDURE P_ELIMINA_FIRMANTE(pv_firm_numero_id       in varchar2,
                               pn_codigo_producto      in number,                        
                               pn_cuen_numero_cuenta   in number,
                               pn_codigo_usuario       in number,
                               pn_codigo_sucursal      in number,
                               pn_codigo_agencia       in number,
                               pv_codigo_terminal      in varchar2,
                               Pv_Error                out varchar2);
                              

  PROCEDURE P_ASIGNA_LIBRETA(Pn_Codigo_Empresa    in number,
                             Pn_Codigo_moneda     in number,
                             Pn_Cod_Act_Finan     in number,
                             Pn_Codigo_Tipo_Cli   in number,
                             Pn_Codigo_Producto   in number,
                             Pn_CodigoSocio       in number,
                             Pn_CuenNumeroCuenta  in number,
                             Pv_CuenNumeroLibreta in varchar2,
                             Pn_Codigo_Usuario   in number,
                             Pv_Host             in varchar2,
                             Pv_Error            out varchar2);


  --============================================================================
  --============================================================================
  
  PROCEDURE P_GUARDA_CUENTAS_APP_WEB(Pn_Codigo_Empresa     in number,
                                      Pn_Codigo_moneda      in number,
                                      Pn_Cod_Act_Finan      in number,
                                      Pn_Codigo_Tipo_Cli    in number,
                                      Pn_Codigo_Producto    in number,
                                      Pn_CuenNumeroCuenta   in number,
                                      Pv_iden_codigo        in varchar2,
                                      Pv_firm_numero_id_nue in varchar2,
                                      Pv_firm_numero_id_ant in varchar2,
                                      Pv_firm_apellido_mat  in varchar2,
                                      Pv_firm_apellido_pat  in varchar2,
                                      Pv_firm_nombres       in varchar2,
                                      Pv_firm_lugar_dir     in varchar2,
                                      Pv_firm_calle_prin    in varchar2,
                                      Pv_firm_calle_secu    in varchar2,
                                      Pv_firm_sector        in varchar2,
                                      Pv_firm_numerocasa    in varchar2,
                                      Pv_firm_telefonos     in varchar2,
                                      Pn_firm_principal     in number,
                                      Pv_firm_sexo          in varchar2,
                                      Pn_Codigo_Usuario     in number,
                                      pv_terminal           in varchar2,
                                      pv_es_socio           in varchar2,
                                      pn_codigo_socio       in number,
                                      pv_e_mail             in varchar2,
                                      pn_codigo_socio_titular  in number,
                                      Pv_Ejecutar           in varchar2,
                                      pv_tipo_usuario       in varchar2, 
                                      pv_usuario            in varchar2,
                                      pv_clave              in varchar2,
                                      pn_codigo_sucursal    in number,   
                                      pn_codigo_agencia     in number,
                                      pv_estado             in varchar2,
                                      Pv_Error              out varchar2);
  
   --=========================================================================
  --=========================================================================
  
     PROCEDURE P_LISTA_CUENTAS_APP_WEB (Pn_CuenNumeroCuenta   IN     NUMBER,
                                        Pn_Codigo_producto    IN     NUMBER,
                                        Pn_Codigo_moneda      IN     NUMBER,
                                        Pn_Tipo_cliente       IN     NUMBER,
                                        Pn_Codigo_Empresa     IN     NUMBER,
                                        C_FIRMANTES           OUT ref_cursor);
                                        
   --=========================================================================
  --=========================================================================
  
     PROCEDURE P_DATOS_SOCIOS_CUENTAS (pn_codigo_socio     IN  NUMBER,
                                       pn_codigo_empresa   IN  NUMBER,
                                       C_DATOS_SOCIO       OUT ref_cursor);
   --=========================================================================
  --=========================================================================
  
     PROCEDURE P_DATOS_SOCIOS_MENORES_EDAD (pn_codigo_socio      IN  NUMBER,
                                            pn_codigo_empresa    IN  NUMBER,
                                            C_DATOS_SOCIO_MENOR  OUT ref_cursor);
                                       
  --=========================================================================
  --=========================================================================
  /*PROCEDURE P_LISTA_CUENTAS_X_FECHA(pn_codigo_socio    in number,
                                    pn_codigo_empresa  in  number,
                                    pd_fecha_inicial   in date,
                                    pd_fecha_final     in date,
                                    Pv_Error           out varchar2,
                                    C_CUENTAS          out ref_cursor);*/
                                    
  --=========================================================================
  --=========================================================================
  PROCEDURE P_GUARDA_SOCIOS_CTA_TIPO_CANAL(pn_codigo_socio    in number,
                                           pv_canal           in varchar2,
                                           pn_codigo_empresa  in number,
                                           pn_codigo_sucursal in number,
                                           pn_codigo_agencia  in number,
                                           pn_codigo_usuario  in number,
                                           pv_nombre_maquina  in varchar2,
                                           Pv_Error           out varchar2);
                                           
  --=========================================================================
  --=========================================================================
  PROCEDURE P_LISTA_TIPO_CANAL(C_CANAL            out ref_cursor,
                               Pv_Error           out varchar2);

 --=========================================================================
  --=========================================================================
  PROCEDURE P_BUSQUEDA_CUENTAS_APERTURA(pv_tipo_busqueda   in varchar2,
                                        pd_fecha_inicial   in date,
                                        pd_fecha_final     in date,
                                        pn_codigo_estado   in number,
                                        C_CUENTAS          out ref_cursor,
                                        Pv_Error           out varchar2);
                                        
  --=========================================================================
  --=========================================================================
  PROCEDURE P_GUARDA_VERIFICACION_CUENTAS(pv_accion               in varchar2,
                                          pn_codigo_socio         in number,
                                          pn_codigo_producto      in number,
                                          pn_cuen_numero_cuenta   in number,
                                          pv_observaciones        in varchar2,
                                          pv_estado               in varchar2,
                                          pn_codigo_empresa       in number,
                                          pn_codigo_agencia       in number,
                                          pn_codigo_sucursal      in number,
                                          pn_codigo_usuario       in number,
                                          pv_nombre_maquina       in varchar2,
                                          Pv_Error                out varchar2);
                                          
  --=========================================================================
  --=========================================================================
  PROCEDURE P_BUSQUEDA_CUENTAS_VERIFICADAS(pv_tipo_busqueda   in varchar2,
                                           pd_fecha_inicial   in date,
                                           pd_fecha_final     in date,
                                           pn_codigo_estado   in number,
                                           C_CUENTAS          out ref_cursor,
                                           Pv_Error           out varchar2);
                                           
  --=========================================================================
  --=========================================================================
  PROCEDURE P_OBSERVACIONES_CUEN_VERIFICADAS(pn_codigo_socio           in number,
                                             pn_codigo_producto        in number,
                                             pn_cuen_numero_cuenta     in number,
                                             C_OBSERVACIONES           out ref_cursor,
                                             Pv_Error                  out varchar2);

  --=========================================================================
  --=========================================================================
  PROCEDURE P_ASIGNA_CUENTA_SOCIOS_RECAUDACION(Pn_Codigo_Empresa   in number,
                                               Pn_Codigo_moneda    in number,
                                               Pn_Cod_Act_Finan    in number,
                                               Pn_Codigo_Tipo_Cli  in number,
                                               Pn_Codigo_Producto  in number,
                                               Pn_CodigoSocio      in number,
                                               Pn_CuenNumeroCuenta in number,
                                               Pv_SinonimoCuen     in varchar2,
                                               Pv_IdentificaCuen   in varchar2,
                                               Pv_BeneficiarioCuen in varchar2,
                                               Pn_Tipo_firm_codigo in number,
                                               Pn_Codigo_Usuario   in number,
                                               Pv_Host             in varchar2,
                                               Pv_Ejecutar         in varchar2,
                                               Pv_Tipo_cuenta      in varchar2,
                                               pv_genera_secuencia in varchar2,
                                               Pv_Error            out varchar2,
                                               Pv_observaciones    in varchar2 default 'NORMAL',
                                               pv_canal            in varchar2 default 'T',
                                               pn_codigo_sucursal  in number default 1);

  --=========================================================================
  PROCEDURE P_ASIGNA_CUENTA_CESANTIA(Pv_Error            out varchar2);                                               

end PK_ASIGNACION_CUENTAS;
/
create or replace package body PK_ASIGNACION_CUENTAS is

  /*PROCEDURE P_OBTIENE_CUENTAS(Pn_Codigo_Empresa in number,
                              Pn_Codigo_moneda  in  number,
                              Pn_CodigoSocio    in number,
                              Pv_NombresSocio   out varchar2,
                              Pv_Identificacion out varchar2,
                              Pv_Error          out varchar2,
                              C_CUENTAS         out ref_cursor)
  IS
  BEGIN
    IF Pn_CodigoSocio IS NULL or Pn_CodigoSocio <= 0 THEN
       Pv_Error:=('Atencion. Debe ingresar primeramente el socio..');
       return;
    END IF;

    SELECT CASE WHEN SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ELSE MCLI_RAZON_SOCIAL END NOMBRES,MCLI_NUMERO_ID
    INTO Pv_NombresSocio,Pv_Identificacion
    from SOCIOS
    WHERE   codigo_empresa = Pn_Codigo_Empresa
    AND CODIGO_SOCIO=Pn_CodigoSocio;

    OPEN C_CUENTAS FOR
      SELECT codigo_producto,
      (SELECT descripcion FROM conf_productos where codigo_producto =a.codigo_producto and codigo_act_financiera = a.codigo_act_financiera and codigo_empresa = a.codigo_empresa) nombre_producto,
      cuen_numero_cuenta, cuen_numero_libreta, tipo_firm_codigo,
      (SELECT TIPO_FIRM_DESCRIPCION FROM CRED_TIPOS_FIRMANTES WHERE TIPO_FIRM_CODIGO = A.TIPO_FIRM_CODIGO)TIPO_FIRMANTE,
      cuen_nombre, cuen_cedula_bene, cuen_nombre_bene,
      
      ( select imagen from imagenes.DOCU_IMAGENES
       where codigo_socio=Pn_CodigoSocio
       and codigo_opcion='B11_F_PAR11_CLI'
       and codigo_grupo=3
       and codigo_documento=3
       and numero_imagen=1) imagen_socio,
      
      ( select imagen from imagenes.DOCU_IMAGENES
       where codigo_socio=Pn_CodigoSocio
       and codigo_opcion='B11_F_PAR11_CLI'
       and codigo_grupo=3
       and codigo_documento=55
       and numero_imagen=1) imagen_firma,
      nvl(a.tipo_cuenta,'PR')tipo_cuenta, a.cuen_fecha_apertura, nvl(a.cod_menor_edad,0) cod_menor_edad,
       (select codigo_sucursal from socios where codigo_socio=a.codigo_socio and rownum=1) as suc_socio,
       decode(canal,'T','TRADICIONAL', 'E','ELECTRONICA') canal/*,
       (select apoderado from socios where codigo_socio=a.codigo_socio and rownum=1) as Apoderado,
       (select interdicto from socios where codigo_socio=a.codigo_socio and rownum=1) as Interdicto,
       (select aponumid from socios where codigo_socio=a.codigo_socio and rownum=1) as Id_Apod_Interdic,
       (select aponom from socios where codigo_socio=a.codigo_socio and rownum=1) as Nomb_Apod_Interdic*/
 /*
      FROM   CAPTA_CUENTAS_SOCIOS a
      WHERE  codigo_socio          = Pn_CodigoSocio
      AND     codigo_estado        = 1
      AND    codigo_act_financiera = 1
      AND    codigo_tipo_cli       = 1
      AND    codigo_moneda         = Pn_Codigo_moneda
      AND    codigo_empresa        = Pn_Codigo_Empresa
      order by codigo_producto;


  END P_OBTIENE_CUENTAS;
*/
--

PROCEDURE P_OBTIENE_CUENTAS(Pn_Codigo_Empresa in number,
                             Pn_Codigo_moneda in number,
                             Pn_CodigoSocio in number,
                             Pv_NombresSocio out varchar2,
                             Pv_Identificacion out varchar2,
                             Pv_Error out varchar2,
                             C_CUENTAS out ref_cursor)
 IS
   ln_existe_cuenta      number:=0;
   lv_canal              varchar2(1):='T';
 BEGIN
     IF Pn_CodigoSocio IS NULL or Pn_CodigoSocio <= 0 THEN
       Pv_Error:=('Atencion. Debe ingresar primeramente el socio..');
       return;
     END IF;
     
     --==Verificamos si el socio tiene cuentas.
    begin
      select nvl(COUNT(cuen_numero_cuenta),0)
      into ln_existe_cuenta
      from capta_cuentas_socios
      where codigo_socio=Pn_CodigoSocio
      and codigo_producto in (1,2,10)--==1 Ahorros 2 certificados
      and codigo_moneda=1
      and codigo_estado in (1,3);
    exception when others then
      ln_existe_cuenta:=0;
    end;
    
    --==Obtenemos el tipo de canal de las cuentas del socio.
    begin
       select trim(canal)
       into lv_canal 
       from  SOCIOS_CUENTAS_TIPO_CANAL
       where codigo_socio = Pn_CodigoSocio
       and num_registro = (
       select max(num_registro) 
       from SOCIOS_CUENTAS_TIPO_CANAL
    where codigo_socio = Pn_CodigoSocio);
    exception when others then
      lv_canal:='T';
    end;
     
     /*SELECT CASE WHEN SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT||' 
    '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES ELSE MCLI_RAZON_SOCIAL END
    NOMBRES,MCLI_NUMERO_ID
     INTO Pv_NombresSocio,Pv_Identificacion
     from SOCIOS
     WHERE codigo_empresa = Pn_Codigo_Empresa
     AND CODIGO_SOCIO=Pn_CodigoSocio;*/
     SELECT nombres,  mcli_numero_id
     INTO Pv_NombresSocio, Pv_Identificacion
     FROM (
              select p.numero_identificacion MCLI_NUMERO_ID, case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' ||(case when trim(pn.apellido_materno)='S/A' then '' else pn.apellido_materno end)|| ' ' || pn.nombres 
              else op.razon_social end nombres, p.codigo_persona
              from VIMACOOP.pers_personas p
                 left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                 left  join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona
          ) tab 
     WHERE codigo_persona = Pn_CodigoSocio;      
     
     if ln_existe_cuenta = 0 then
       OPEN C_CUENTAS FOR
        select ln_existe_cuenta existe_cuentas, lv_canal canal from dual;
     else
       OPEN C_CUENTAS FOR
         /*SELECT codigo_producto,
         (SELECT descripcion FROM conf_productos where codigo_producto 
        =a.codigo_producto and codigo_act_financiera = a.codigo_act_financiera and
        codigo_empresa = a.codigo_empresa) nombre_producto,
         cuen_numero_cuenta, cuen_numero_libreta, tipo_firm_codigo,
         (SELECT TIPO_FIRM_DESCRIPCION FROM CRED_TIPOS_FIRMANTES WHERE
        TIPO_FIRM_CODIGO = A.TIPO_FIRM_CODIGO)TIPO_FIRMANTE,
         cuen_nombre, cuen_cedula_bene, cuen_nombre_bene,
         
         ( select imagen from imagenes.DOCU_IMAGENES
         where codigo_socio=Pn_CodigoSocio
         and codigo_opcion='B11_F_PAR11_CLI'
         and codigo_grupo=3
         and codigo_documento=3
         and numero_imagen=1) imagen_socio,
         
         ( select imagen from imagenes.DOCU_IMAGENES
         where codigo_socio=Pn_CodigoSocio
         and codigo_opcion='B11_F_PAR11_CLI'
         and codigo_grupo=3
         and codigo_documento=55
         and numero_imagen=1) imagen_firma,
         nvl(a.tipo_cuenta,'PR')tipo_cuenta, a.cuen_fecha_apertura, 
        nvl(a.cod_menor_edad,0) cod_menor_edad,
         (select codigo_sucursal from socios where codigo_socio=a.codigo_socio 
        and rownum=1) as suc_socio,
         decode(canal,'T','TRADICIONAL', 'E','ELECTRONICA') canal,
         (select nvl(apoderado,0) from socios where codigo_socio=a.codigo_socio 
        and rownum=1) as Apoderado,
         (select nvl(interdicto,0) from socios where
        codigo_socio=a.codigo_socio and rownum=1) as Interdicto, (select
        aponumid from socios where codigo_socio=a.codigo_socio and rownum=1) as
        Id_Apod_Interdic,
         (select aponom from socios where codigo_socio=a.codigo_socio and
        rownum=1) as Nomb_Apod_Interdic,
        ln_existe_cuenta existe_cuentas
         FROM CAPTA_CUENTAS_SOCIOS a
         WHERE codigo_socio = Pn_CodigoSocio
         AND codigo_estado = 1
         AND codigo_act_financiera = 1
         AND codigo_tipo_cli = 1
         AND codigo_moneda = Pn_Codigo_moneda
         AND codigo_empresa = Pn_Codigo_Empresa
         order by codigo_producto;*/
         
SELECT
                    max(codigo_producto) as codigo_producto,
              max(( select descripcion
                    from conf_productos 
                    where codigo_producto = a.codigo_producto 
                    and codigo_act_financiera = a.codigo_act_financiera 
                    and codigo_empresa = a.codigo_empresa 
                  )) as nombre_producto,
                    
                    max(cuen_numero_cuenta)  as cuen_numero_cuenta, 
                    max(cuen_numero_libreta) as cuen_numero_libreta, 
                    max(tipo_firm_codigo)    as tipo_firm_codigo,
                  
                  max(( select TIPO_FIRM_DESCRIPCION 
                    from CRED_TIPOS_FIRMANTES 
                    where TIPO_FIRM_CODIGO = A.TIPO_FIRM_CODIGO 
                  )) as TIPO_FIRMANTE,
                    
                    max(cuen_nombre)       as cuen_nombre, 
                    max(cuen_cedula_bene)  as cuen_cedula_bene, 
                    max(cuen_nombre_bene)  as cuen_nombre_bene,
                  
                  /*( select nombre_archivo from imagenes.DOCU_IMAGENES
                    where codigo_socio = Pn_CodigoSocio
                    and codigo_opcion  = 'B11_F_PAR11_CLI'
                    and codigo_grupo   = 3 and codigo_documento = 3  and numero_imagen = 1 
                  )*/ vimacoop.F_NOMBRE_ARCHIVOS_DOCU(334229,'B11_F_PAR11_CLI',3,3) as imagen_socio,
                  
                  /*( select nombre_archivo from imagenes.DOCU_IMAGENES
                    where codigo_socio = Pn_CodigoSocio
                    and codigo_opcion  = 'B11_F_PAR11_CLI'
                    and codigo_grupo   = 3 and codigo_documento = 55 and numero_imagen = 1 
                  )*/ vimacoop.F_NOMBRE_ARCHIVOS_DOCU(334229,'B11_F_PAR11_CLI',3,174) as imagen_firma,
                    
                    nvl(max(a.tipo_cuenta),'PR') as tipo_cuenta, 
                    max(a.cuen_fecha_apertura)   as cuen_fecha_apertura, 
                    nvl(max(a.cod_menor_edad),0) as cod_menor_edad,
                    max(( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag))  as suc_socio,
                    decode(max(canal),'T','TRADICIONAL', 'E','ELECTRONICA') as canal,
                  
                    nvl(max(case when rep.codigo_tipo_representante = 3 
                         then ( select codigo from VIMACOOP.sifv_tipos_representantes 
                                where codigo = rep.codigo_tipo_representante and rownum=1 )
                    end),0) as Apoderado,
                    
                    nvl(max(case when rep.codigo_tipo_representante = 2 
                         then ( select codigo  from VIMACOOP.sifv_tipos_representantes
                              where codigo = rep.codigo_tipo_representante and rownum=1 )
                    end),0) as Interdicto,          
                    
                  max(( select pp.numero_identificacion
                    from VIMACOOP.pers_personas pp
                         left join VIMACOOP.pers_personas_naturales ppnn on ppnn.codigo_persona = pp.codigo_persona                  
                    where pp.codigo_persona = rep.codigo_persona_repres )) Id_Apod_Interdic,
                    
                  max(( select ppnn.apellido_paterno||' '||ppnn.apellido_materno||' '||ppnn.nombres
                    from VIMACOOP.pers_personas pp
                         left join VIMACOOP.pers_personas_naturales ppnn on ppnn.codigo_persona = pp.codigo_persona                  
                    where pp.codigo_persona = rep.codigo_persona_repres )) Nomb_Apod_Interdic,
                    
                    ln_existe_cuenta as existe_cuentas
          FROM  capta_cuentas_socios a 
                inner join VIMACOOP.pers_personas p on a.codigo_socio = p.codigo_persona 
                left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = a.codigo_socio
                left join VIMACOOP.pers_personas_no_naturales op on op.codigo_persona = a.codigo_socio          
                left join VIMACOOP.pers_representantes rep on rep.codigo_persona = a.codigo_socio
                     and rep.estado = 1
          WHERE  A.Codigo_Socio          = Pn_CodigoSocio
          AND    A.codigo_estado         = 1
          AND    A.codigo_act_financiera = 1
          AND    A.codigo_tipo_cli       = 1
          AND    A.codigo_moneda         = 1
          AND    A.codigo_empresa        = 1
          GROUP BY codigo_producto, cuen_numero_cuenta
          ORDER BY codigo_producto;        
     end if;
 END P_OBTIENE_CUENTAS;

  PROCEDURE P_CUENTA_SELECCION( Pn_Codigo_Empresa   in number,
                                Pn_Codigo_moneda    in number,
                                Pn_CodigoSocio      in number,
                                Pn_CuenNumeroCuenta in number,
                                Pn_Codigo_Producto  in number,
                                C_CUENTAS           out ref_cursor)
  IS
  BEGIN

    OPEN C_CUENTAS FOR
      SELECT codigo_producto,
      (SELECT descripcion FROM conf_productos where codigo_producto =a.codigo_producto and codigo_act_financiera = a.codigo_act_financiera and codigo_empresa = a.codigo_empresa) nombre_producto,
      cuen_numero_cuenta, cuen_numero_libreta, tipo_firm_codigo,
      (SELECT TIPO_FIRM_DESCRIPCION FROM CRED_TIPOS_FIRMANTES WHERE TIPO_FIRM_CODIGO = A.TIPO_FIRM_CODIGO)TIPO_FIRMANTE,
      cuen_nombre, cuen_cedula_bene, cuen_nombre_bene, 
      case when (tipo_cuenta='ME' OR tipo_cuenta='RP') then 'RP' 
      else 'PR' end as tipo_cuenta,
      cod_menor_edad, a.observaciones, a.canal
      FROM   CAPTA_CUENTAS_SOCIOS a
      WHERE  codigo_socio          = Pn_CodigoSocio
      AND    cuen_numero_cuenta    = Pn_CuenNumeroCuenta
      AND    codigo_producto       = Pn_Codigo_Producto
      AND    codigo_estado         = 1
      AND    codigo_act_financiera = 1
      AND    codigo_tipo_cli       = 1
      AND    codigo_moneda         = Pn_Codigo_moneda
      AND    codigo_empresa        = Pn_Codigo_Empresa;

  END P_CUENTA_SELECCION;

   PROCEDURE P_FIRMANTES (Pn_CuenNumeroCuenta   IN     NUMBER,
                          Pn_Codigo_producto    IN     NUMBER,
                          Pn_Codigo_moneda      IN     NUMBER,
                          Pn_Tipo_cliente       IN     NUMBER,
                          Pn_Codigo_Empresa     IN     NUMBER,
                          C_FIRMANTES           OUT ref_cursor)
   IS
   BEGIN
      OPEN C_FIRMANTES FOR
           SELECT DECODE(iden_codigo,'C','CEDULA','R','RUC','P','PASAPORTE') iden_codigo,
                  firm_numero_id,
                  firm_apellido_pat,
                  firm_apellido_mat,
                  firm_nombres,
                  decode(firm_principal,1,'PRINCIPAL','ADICIONAL') firm_principal,
                  Pn_CuenNumeroCuenta CuenNumeroCuenta,
                  Pn_Codigo_producto Codigo_producto
             FROM capta_firmantes
            WHERE     CUEN_NUMERO_CUENTA = Pn_CuenNumeroCuenta
                  AND CODIGO_PRODUCTO = Pn_Codigo_producto
                  AND CODIGO_TIPO_CLI = Pn_Tipo_cliente
                  AND CODIGO_MONEDA = Pn_Codigo_moneda
                  AND CODIGO_ACT_FINANCIERA = 1
                  AND CODIGO_EMPRESA = Pn_Codigo_Empresa
         ORDER BY FIRM_PRINCIPAL;
   END P_FIRMANTES;

  PROCEDURE P_FIRMANTES_SELECCION(Pn_CuenNumeroCuenta  IN     NUMBER,
                                  Pn_Codigo_producto   IN     NUMBER,
                                  Pv_firm_numero_id    IN     VARCHAR2,
                                  Pn_Codigo_moneda     IN     NUMBER,
                                  Pn_Tipo_cliente      IN     NUMBER,
                                  Pn_Codigo_Empresa    IN     NUMBER,
                                  C_FIRMANTES       out ref_cursor)
  IS
  BEGIN
      OPEN C_FIRMANTES FOR
        select iden_codigo, 
               firm_numero_id, 
               firm_apellido_pat, 
               firm_apellido_mat, 
               firm_nombres,
               firm_principal,
               firm_lugar_dir,
               (select descripcion from(
                Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
                lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
                from v_lugares a where  codigo_pais='1'--ecuador
                union all
                Select  PAIS, 
                case when  length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
                else to_char(codigo_pais) end codigo 
                from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
                ) where codigo = firm_lugar_dir
                and rownum=1) NOMBRE_LUGAR_DIR, 
               firm_calle_prin, 
               firm_numerocasa, 
               firm_calle_secu, 
               firm_sector, 
               firm_telefonos, 
               firm_sexo,
               es_socio,
               codigo_socio,
               e_mail
        from capta_firmantes a
         WHERE     CUEN_NUMERO_CUENTA = Pn_CuenNumeroCuenta
          AND CODIGO_PRODUCTO = Pn_Codigo_producto
          AND FIRM_NUMERO_ID = Pv_firm_numero_id
          AND CODIGO_TIPO_CLI = Pn_Tipo_cliente
          AND CODIGO_MONEDA = Pn_Codigo_moneda
          AND CODIGO_ACT_FINANCIERA = 1
          AND CODIGO_EMPRESA = Pn_Codigo_Empresa
         ORDER BY FIRM_PRINCIPAL;
  END P_FIRMANTES_SELECCION;

  PROCEDURE P_TIPOS_FIRMANTES(C_TiposFimantes   out ref_cursor)
  IS
  BEGIN
    OPEN C_TiposFimantes FOR
      SELECT TIPO_FIRM_CODIGO,TIPO_FIRM_DESCRIPCION
      FROM CRED_TIPOS_FIRMANTES
      ORDER BY TIPO_FIRM_CODIGO;
  END P_TIPOS_FIRMANTES;

  PROCEDURE P_ASIGNA_CUENTA(Pn_Codigo_Empresa   in number,
                            Pn_Codigo_moneda    in number,
                            Pn_Cod_Act_Finan    in number,
                            Pn_Codigo_Tipo_Cli  in number,
                            Pn_Codigo_Producto  in number,
                            Pn_CodigoSocio      in number,
                            Pn_CuenNumeroCuenta in number,
                            Pv_SinonimoCuen     in varchar2,
                            Pv_IdentificaCuen   in varchar2,
                            Pv_BeneficiarioCuen in varchar2,
                            Pn_Tipo_firm_codigo in number,
                            Pn_Codigo_Usuario   in number,
                            Pv_Host             in varchar2,
                            Pv_Ejecutar         in varchar2,
                            Pv_Tipo_cuenta      in varchar2,
                            Pv_Cod_menor_edad   in number,
                            Pn_codigo_agencia   in number,
                            Pv_Error            out varchar2,
                            Pv_observaciones    in varchar2 default 'NORMAL',
                            pv_canal            in varchar2 default 'T')
  IS
    Ln_Secuencia            Number;
    ln_cuenta               Number;
    Ld_Fecha_Naci           date;
    Ln_Edad                 number;
    ln_tipo_persona         number;
    ln_existe               number;
    lv_canal                varchar2(1);
    ln_cuen_numero_cuenta   number:=0;
    lv_menor_edad           varchar2(1):='N';
    lv_cedula_repr          varchar2(15):=null;
    ln_cod_soc_repr         number; 
    lv_mensaje              varchar2(250):=null;
    ln_existe_socio         number;
    
    CURSOR c_cuenta IS
    SELECT * FROM CONF_PRODUCTOS_TIPO_CLIENTE
    WHERE  codigo_producto       = Pn_Codigo_Producto
    AND    codigo_moneda         = Pn_Codigo_moneda
    AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
    AND    codigo_act_financiera = Pn_Cod_Act_Finan
    AND    codigo_empresa        = Pn_Codigo_Empresa
    FOR UPDATE OF secuencia_numero_cuenta;

  BEGIN
    
    if upper(Pv_Ejecutar) = 'NEW' then --si es nuevo registro

        if Pn_CodigoSocio is null then
           Pv_Error:='Atencion. Debe escoger el cliente primero ...';
           return;
        end if;
        if Pv_SinonimoCuen is null then
           Pv_Error:='Atencion. Debe ingresar el sinonimo de la cuenta ...';
           return;
        end if;
        if Pv_IdentificaCuen is null then
           Pv_Error:='Atencion. Debe ingresar la cedula del beneficiario ...';
           return;
        end if;
        if Pv_BeneficiarioCuen is null then
           Pv_Error:='Atencion. Debe ingresar la el nombre del beneficiario ...';
           return;
        end if;
        
        if pv_canal = '0' then
          Pv_Error:='Atencion. Tiene que seleccionar el tipo canal.';
          return;
        end if;
   
         /*SELECT mcli_fecnaci,sing_tipopersona
          into Ld_Fecha_Naci,ln_tipo_persona
          FROM   SOCIOS
          WHERE  codigo_socio = Pn_CodigoSocio
          AND    codigo_empresa = 1;*/
          SELECT  pn.fecha_nacimiento, p.codigo_tipo_persona
          INTO    Ld_Fecha_Naci, ln_tipo_persona
          FROM vimacoop.pers_personas p
              left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
              left  join vimacoop.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona 
          WHERE  p.codigo_persona = Pn_CodigoSocio; 
                    
          if ln_tipo_persona=1 then 
             select F_EDAD_SOCIO(Ld_Fecha_Naci,trunc(sysdate)) into Ln_Edad FROM dual;
          end if;   
                     
  /*      if Pv_Tipo_cuenta = 'RP' then
            select count(*) into ln_existe
            from capta_cuentas_socios
            where cod_menor_edad = Pv_Cod_menor_edad
            and   tipo_cuenta    = 'RP'
            and CODIGO_ESTADO NOT IN ('2');

            if ln_existe >= 1 then
               Pv_Error:='Atencion. Ya existe una Cuenta creada para el Menor ' || Pv_SinonimoCuen|| '.' ||' Codigo menor : '|| Pv_Cod_menor_edad;
               return;
            end if;
        end if;*/
        
       /* ln_existe:=0;
        if Pv_Tipo_cuenta = 'PR' then
            select count(*)
            into ln_existe
            from capta_cuentas_socios
            where codigo_socio = Pn_CodigoSocio
            and codigo_producto = 1
            and tipo_cuenta = 'PR';

            if ln_existe >= 1 then
               Pv_Error:='Atencion. Ya existe una Cuenta creada una cuenta principal, por favor verifique la informacion : ';
               return;
            end if;
        end if;*/
        
        
        if Pn_Codigo_Producto = 2 and ln_tipo_persona=1 then
            if nvl(Ln_Edad,0) < 18 then
                Pv_Error:='No se puede aperturar cuentas de Certificados a socios que son menores de edad.';
                return;
             end if; 
        end if;
        
        
        for cta in c_cuenta loop

            begin
              select nvl(max(cuen_numero_cuenta),0) into ln_cuenta
              from capta_cuentas_socios
              WHERE  codigo_producto       = Pn_Codigo_Producto
              AND    codigo_moneda         = Pn_Codigo_moneda
              AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
              AND    codigo_act_financiera = Pn_Cod_Act_Finan
              AND    codigo_empresa        = Pn_Codigo_Empresa;
            exception when no_data_found then
              ln_cuenta:=0;
            end;
            Ln_Secuencia := ln_cuenta + 1;

            if Ln_secuencia<=ln_cuenta then
              Pv_Error:='La secuencia de la cuenta del producto '||Pn_Codigo_Producto ||' ya existe con el numero '||Ln_secuencia;
              return;
            end if;

            UPDATE CONF_PRODUCTOS_TIPO_CLIENTE SET secuencia_numero_cuenta = Ln_secuencia
            WHERE current of c_cuenta;
            
            --==Obtenemos la informacion para verificar que el canal de CERTIFICADOS sea igual a AHORROS A AL VISTA
            --==Esto es cuando se apertura la primera cuenta.
            if Pn_Codigo_Producto = 2 then
              begin
                SELECT min(cuen_numero_cuenta) 
                into ln_cuen_numero_cuenta
                FROM   capta_cuentas_socios
                WHERE  codigo_socio = Pn_CodigoSocio
                and codigo_producto = 1
                and codigo_estado in(1,3);
              exception when others then
                pv_error:='Error al momento de recuperar la informacion la cuenta del socio: ' || sqlerrm;
                return;
              end;
                
              begin
                SELECT canal
                into lv_canal
                FROM   capta_cuentas_socios
                WHERE  codigo_socio = Pn_CodigoSocio
                and codigo_producto = 1
                and cuen_numero_cuenta = ln_cuen_numero_cuenta;
              exception when others then
                pv_error:='Error al momento de recuperar el tipo de cuenta: ' || sqlerrm;
                return;
              end;
                
              if lv_canal <> pv_canal then
                pv_error:='El canal del producto CERTIFICADOS tiene que ser igual al canal de AHORROS A LA VISTA, por favor verificar la informacion. ';
                return;
              end if;
            end if;--Pn_Codigo_Producto = 2
            ----
            ----PARA MENOR DE EDAD---
            if ln_tipo_persona=1 then
                 if nvl(Ln_Edad,0) < 18 then
                     lv_menor_edad:='S';
                     begin
                      /*select nat.sing_cedula_representante into lv_cedula_repr
                      from socios_solisoc_pers_natural nat
                      where nat.codigo_socio = Pn_CodigoSocio;*/
                      /*SELECT 
                            ( select prp.numero_identificacion
                              from VIMACOOP.pers_personas_naturales pnrp
                                 inner join VIMACOOP.Pers_Representantes rp on rp.codigo_persona_repres = pnrp.codigo_persona
                                 left  join VIMACOOP.pers_personas prp on prp.codigo_persona = pnrp.codigo_persona
                              where rp.codigo_persona          = p.codigo_persona
                              and rp.codigo_tipo_representante = 1 and rp.estado = 1 and rownum = 1)
                      INTO lv_cedula_repr
                      FROM VIMACOOP.pers_personas p
                          left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                          left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
                      WHERE p.codigo_persona = Pn_CodigoSocio;*/
                      select numero_identificacion
                      into lv_cedula_repr 
                      FROM VIMACOOP.pers_personas p
                      where p.codigo_persona = (select codigo_persona_repres 
                                                from VIMACOOP.Pers_Representantes rp
                                                WHERE rp.codigo_persona = Pn_CodigoSocio AND ESTADO = 1);
                     exception when no_data_found then
                      lv_cedula_repr:=null;
                     end;
                               
                     if lv_cedula_repr is null then
                        Pv_Error:='Error socios menor de edad no tiene asignado cedula de representante...';
                        return;
                     end if;
                              
                     begin
                       /*select s.codigo_socio into ln_cod_soc_repr from socios s
                       where s.mcli_numero_id = lv_cedula_repr;*/
                        SELECT p.codigo_persona
                        INTO   ln_cod_soc_repr 
                        FROM vimacoop.pers_personas p
                            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                            left  join vimacoop.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona 
                        WHERE  p.numero_identificacion = lv_cedula_repr; 
                     exception when no_data_found then
                      ln_cod_soc_repr:=null;
                     end;
                               
                     if ln_cod_soc_repr is null then
                        Pv_Error:='Error socios menor de edad no tiene asignado como socio al representante..';
                        return;
                     end if;
                                
                  end if;
                 
                  if lv_menor_edad ='N' and Pv_Tipo_cuenta ='RP' then
                     Pv_Error:='Cuenta Mayor de edad no puede tener representante(RP)...';
                     return;
                  end if;
                   
             end if;
          
             
            ----
            begin
              /*if Pv_Tipo_cuenta is null then
                Pv_Error:='No existe el tipo de cuenta, por favor verique la informacion.';
                return;
              end if;*/
              INSERT INTO CAPTA_CUENTAS_SOCIOS
                   VALUES ( Pn_CodigoSocio,Pn_Codigo_Producto,Pn_Codigo_moneda,Ln_Secuencia,0,0,0,0,
                            Pv_SinonimoCuen,
                            nvl(Pv_IdentificaCuen,null),
                            nvl(Pv_BeneficiarioCuen,null),
                            null, -- numero libreta
                            trunc(sysdate),
                            sysdate,
                            1, --estado
                            Pn_Cod_Act_Finan,
                            Pn_Codigo_Empresa,
                            Pn_Codigo_Tipo_Cli,
                            Pn_Tipo_firm_codigo,
                            Pn_Codigo_Usuario,
                            Pv_Host,
                            null,   -- fecha cierre
                            0, -- provision
                            Pv_observaciones, --'CREADO POR EL USUARIO '||Pn_Codigo_Usuario,
                            case when lv_menor_edad ='S' then 'RP' else Pv_Tipo_cuenta end,
                            case when lv_menor_edad ='S' then ln_cod_soc_repr else 0 end,
                            pv_canal,
                            Pn_codigo_agencia--En esta parametro se obtiene el codigo de la sucursal
                            ); 
                            
            
            exception when others then
                 Pv_Error := 'Atencion. Error '||sqlerrm;
                 return;
            END;
            
            ----
            IF Pn_Codigo_Producto = 1 THEN
                PK_INFORMACION_SOCIOS.P_ASIGNA_SERVICIOS_EXTERNOS ( Pn_CodigoSocio,
                                                                    Ln_Secuencia,
                                                                    lv_mensaje,
                                                                    pv_error  
                                                                   );
                     
                if pv_error is not null then
                 return;
                end if;  
            END IF;           
            ----
        end loop;
    else
      if pv_canal = '0' then
        Pv_Error:='Atencion. Tiene que seleccionar el tipo canal.';
        return;
      end if;
        
      begin
        select canal
        into lv_canal 
        from capta_cuentas_socios
        WHERE  cuen_numero_cuenta    = Pn_CuenNumeroCuenta
        AND    codigo_socio          = Pn_CodigoSocio
        AND    codigo_producto       = Pn_Codigo_Producto
        AND    codigo_moneda         = Pn_Codigo_moneda
        AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
        AND    codigo_act_financiera = Pn_Cod_Act_Finan
        AND    codigo_empresa        = Pn_Codigo_Empresa;
      exception when others then
        Pv_Error:= 'Error al momento de obtener el tipo de canal. Cuenta: ' || Pn_CuenNumeroCuenta || ' Socio: ' || Pn_CodigoSocio || ' ' || sqlerrm;
        return; 
      end;
      
      --Una cuenta electronica no puede cambiar a un tradicional.
      if lv_canal = 'E' and pv_canal = 'T' then
        pv_error:='No se puede realizar el cambio de canal de una cuenta electronica a un cuenta tradicional.';
        return;
      end if;
 /*     
      ln_existe:=0;
      if Pv_Tipo_cuenta = 'PR' then
          select count(*)
          into ln_existe
          from capta_cuentas_socios
          where codigo_socio = Pn_CodigoSocio
          and codigo_producto = 1
          and tipo_cuenta = 'PR';

          if ln_existe >= 1 then
             Pv_Error:='Atencion. Ya existe una Cuenta creada una cuenta principal, por favor verifique la informacion : ';
             return;
          end if;
      end if;*/
        
      begin
        
        update capta_cuentas_socios
        set cuen_nombre = Pv_SinonimoCuen,
            cuen_cedula_bene = Pv_IdentificaCuen,
            cuen_nombre_bene = Pv_BeneficiarioCuen,
            cuen_fecha_sistema = sysdate,
            tipo_firm_codigo = Pn_Tipo_firm_codigo,
            codigo_maquina = Pv_Host,
            tipo_cuenta = case when tipo_cuenta in('RP') and Pv_Tipo_cuenta <>'ME' then tipo_cuenta else Pv_Tipo_cuenta end,
            canal = pv_canal
        WHERE  cuen_numero_cuenta    = Pn_CuenNumeroCuenta
        AND    codigo_socio          = Pn_CodigoSocio
        AND    codigo_producto       = Pn_Codigo_Producto
        AND    codigo_moneda         = Pn_Codigo_moneda
        AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
        AND    codigo_act_financiera = Pn_Cod_Act_Finan
        AND    codigo_empresa        = Pn_Codigo_Empresa;
        
       insert into capta_audi_tipo_canal
         values  (Pn_Cod_Act_Finan, -- codigo_act_financiera,
                   Pn_Codigo_Empresa, --codigo_empresa,
                   Pn_Codigo_Tipo_Cli,--codigo_tipo_cli,
                   Pn_Codigo_Producto,--codigo_producto,
                   Pn_Codigo_moneda,--codigo_moneda,
                   Pn_CodigoSocio,--codigo_socio,
                   Pn_CuenNumeroCuenta,--cuen_numero_cuenta,
                   Pn_Codigo_Usuario,--usuario_cambia,
                   current_date,--fecha_cambia,
                   Pv_Tipo_cuenta,--tipo cuenta
                   pv_canal--canal_cambia                                     
                 ); 
      exception when others then
        Pv_Error:= 'Error al momento de actualizar la informacion cuenta: ' || Pn_CuenNumeroCuenta || ' Socio: ' || Pn_CodigoSocio || ' ' || sqlerrm;
        return; 
      end;  
    end if;
    
    begin
        if pn_codigo_producto=2 or nvl(Ln_Edad,0) < 18 then --certificados.
            SELECT count(*)
            INTO ln_existe_socio
            FROM VIMACOOP.pers_personas_relacion_institucion
            WHERE codigo_persona  = Pn_CodigoSocio
            AND   codigo_relacion = 1;
                
            if ln_existe_socio <= 0 then                     
                INSERT  INTO VIMACOOP.pers_personas_relacion_institucion
                        VALUES ( '1', --socio
                                 Pn_CodigoSocio,
                                 sysdate,
                                 Pn_Codigo_Usuario,
                                 Pn_CodigoSocio,
                                 '1',
                                 Pn_codigo_agencia 
                               );     
            end if; 
        end if;
    exception when others then
      Pv_Error:='Error al momento de guardar Persona. Usuario (VIMACOOP.pers_personas_relacion_institucion ). ' || sqlerrm;
      return;
    end;             
    
    /*begin
      update socios_solisoc_datos_generales g
      set g.sing_estado_soli = 1
      where g.codigo_socio = Pn_CodigoSocio
      and g.sing_estado_soli =2
      and g.codigo_socio in 
      (select cp.codigo_socio from capta_cuentas_socios  cp
       where cp.codigo_socio = g.codigo_socio 
       and cp.codigo_estado in (1,3) 
      );
    exception when others then
      Pv_Error:= 'Error al momento de actualizar la informacion Socio: ' || Pn_CodigoSocio || ' ' || sqlerrm;
      return; 
    end;*/
    
  END P_ASIGNA_CUENTA;


  PROCEDURE P_ASIGNA_FIRMANTE(Pn_Codigo_Empresa     in number,
                              Pn_Codigo_moneda      in number,
                              Pn_Cod_Act_Finan      in number,
                              Pn_Codigo_Tipo_Cli    in number,
                              Pn_Codigo_Producto    in number,
                              Pn_CuenNumeroCuenta   in number,
                              Pv_iden_codigo        in varchar2,
                              Pv_firm_numero_id_nue in varchar2,
                              Pv_firm_numero_id_ant in varchar2,
                              Pv_firm_apellido_mat  in varchar2,
                              Pv_firm_apellido_pat  in varchar2,
                              Pv_firm_nombres       in varchar2,
                              Pv_firm_lugar_dir     in varchar2,
                              Pv_firm_calle_prin    in varchar2,
                              Pv_firm_calle_secu    in varchar2,
                              Pv_firm_sector        in varchar2,
                              Pv_firm_numerocasa    in varchar2,
                              Pv_firm_telefonos     in varchar2,
                              Pn_firm_principal     in number,
                              Pv_firm_sexo          in varchar2,
                              Pn_Codigo_Usuario     in number,
                              pv_terminal           in varchar2,
                              pv_es_socio           in varchar2,
                              pn_codigo_socio       in number,
                              pv_e_mail             in varchar2,
                              Pv_Ejecutar           in varchar2,
                              Pv_Error              out varchar2)
  IS
  ln_valida_mail                  number:=0;
  BEGIN
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'C14_F_CAJ12_AC', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
       
       ln_valida_mail:=f_valida_email(pv_e_mail);
	      if ln_valida_mail=0 then
	         pv_error:='El formato del E-MAIL es incorrecto....!!! ';
	         return;
	      end if;  
         
    if upper(Pv_Ejecutar) = 'NEW' then --si es nuevo registro
        if Pv_iden_codigo is null then
           Pv_Error:='Atencion. No existe el codigo de identificacion ...';
           return;
        end if;
        if Pv_firm_numero_id_nue is null then
           Pv_Error:='Atencion. Debe ingresar la identificacion del Firmante...';
           return;
        end if;
        if Pv_firm_nombres is null then
           Pv_Error:='Atencion. Debe ingresar los nombres del Firmante ...';
           return;
        end if;
        if Pv_firm_apellido_pat is null then
           Pv_Error:='Atencion. Debe ingresar el apellido del Firmante ...';
           return;
        end if;
            begin
              INSERT INTO CAPTA_FIRMANTES
                   VALUES (Pv_iden_codigo, 
                           Pv_firm_numero_id_nue, 
                           Pv_firm_apellido_mat,
                           Pv_firm_apellido_pat, 
                           Pv_firm_nombres, 
                           Pv_firm_lugar_dir,
                           Pv_firm_calle_prin, 
                           Pv_firm_calle_secu, 
                           Pv_firm_sector,
                           Pv_firm_numerocasa, 
                           Pv_firm_telefonos, 
                           'CREADO POR EL USUARIO '||Pn_Codigo_Usuario,
                           Pn_firm_principal, 
                           Pv_firm_sexo, 
                           Pn_codigo_producto,
                           Pn_codigo_moneda, 
                           Pn_CuenNumeroCuenta, 
                           Pn_codigo_empresa,
                           Pn_Cod_Act_Finan, 
                           Pn_codigo_tipo_cli, 
                           Pn_codigo_usuario,
                           sysdate,
                           pv_terminal,
                           pv_es_socio,--                 VARCHAR2(1),
                           pn_codigo_socio,--          NUMBER(13),
                           pv_e_mail--                 VARCHAR2(50)
                           );

            exception when others then
                 Pv_Error := 'Atencion. Error '||sqlerrm;
                 return;
            END;
    else
        update CAPTA_FIRMANTES
         set iden_codigo = Pv_iden_codigo,
             firm_numero_id = Pv_firm_numero_id_nue,
             firm_apellido_mat = Pv_firm_apellido_mat,
             firm_apellido_pat = Pv_firm_apellido_pat,
             firm_nombres = Pv_firm_nombres,
             firm_lugar_dir = Pv_firm_lugar_dir,
             firm_calle_prin = Pv_firm_calle_prin,
             firm_calle_secu = Pv_firm_calle_secu,
             firm_sector = Pv_firm_sector,
             firm_numerocasa = Pv_firm_numerocasa,
             firm_telefonos = Pv_firm_telefonos,
             firm_principal = Pn_firm_principal,
             firm_sexo = Pv_firm_sexo,
             codigo_usuario = Pn_codigo_usuario,
             firm_fecha_sistema = sysdate,
             terminal = pv_terminal,
             es_socio = pv_es_socio,
             codigo_socio = pn_codigo_socio,
             e_mail = pv_e_mail
        WHERE CUEN_NUMERO_CUENTA = Pn_CuenNumeroCuenta
        AND CODIGO_PRODUCTO = Pn_Codigo_producto
        AND FIRM_NUMERO_ID = Pv_firm_numero_id_ant
        AND CODIGO_TIPO_CLI = Pn_Codigo_Tipo_Cli
        AND CODIGO_MONEDA = Pn_Codigo_moneda
        AND CODIGO_ACT_FINANCIERA = 1
        AND CODIGO_EMPRESA = Pn_Codigo_Empresa;
        --AND CODIGO_SOCIO = pn_codigo_socio;

    end if;
  END P_ASIGNA_FIRMANTE;
  
  --==================
  --==================
  PROCEDURE P_ELIMINA_FIRMANTE(pv_firm_numero_id       in varchar2,
                               pn_codigo_producto      in number,                        
                               pn_cuen_numero_cuenta   in number,
                               pn_codigo_usuario       in number,
                               pn_codigo_sucursal      in number,
                               pn_codigo_agencia       in number,
                               pv_codigo_terminal      in varchar2,
                               Pv_Error                out varchar2)
  IS

  BEGIN
    begin
      insert into AUDI_CAPTA_FIRMANTES
      select cf.*,
             pn_codigo_usuario,
             pn_codigo_sucursal,
             pn_codigo_agencia,
             pv_codigo_terminal,
             'E',
             sysdate
      from capta_firmantes cf
      where cf.firm_numero_id=pv_firm_numero_id
      and cf.codigo_producto=pn_codigo_producto
      and cf.cuen_numero_cuenta=pn_cuen_numero_cuenta;   
    exception when others then
      Pv_Error := 'Auditoria: ' ||sqlerrm;
      return;
    END;    
  
    begin
      delete from capta_firmantes
      where firm_numero_id=pv_firm_numero_id
      and codigo_producto=pn_codigo_producto
      and cuen_numero_cuenta=pn_cuen_numero_cuenta;   
    exception when others then
      Pv_Error := 'Error al momento de eliminar le firmante. Cedula: ' || pv_firm_numero_id || ' ' ||sqlerrm;
      return;
    END;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error General: Eliminar Firmante: ' || sqlerrm;
    return; 
  END P_ELIMINA_FIRMANTE;


  PROCEDURE P_ASIGNA_LIBRETA(Pn_Codigo_Empresa    in number,
                             Pn_Codigo_moneda     in number,
                             Pn_Cod_Act_Finan     in number,
                             Pn_Codigo_Tipo_Cli   in number,
                             Pn_Codigo_Producto   in number,
                             Pn_CodigoSocio       in number,
                             Pn_CuenNumeroCuenta  in number,
                             Pv_CuenNumeroLibreta in varchar2,
                             Pn_Codigo_Usuario   in number,
                             Pv_Host             in varchar2,
                             Pv_Error            out varchar2)
  IS
    Lv_Existe  Varchar2(1);
  BEGIN
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'C14_F_CAJ12_AC', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
         
      if Pv_CuenNumeroLibreta is null then
         Pv_Error:='Atencion. Debe ingresar un Numero de Libreta valido...';
         return;
      end if;

      begin
        SELECT 'S'
        INTO   Lv_Existe
        FROM   CAPTA_HISTORIAL_LIBRETAS
        WHERE  cuen_numero_libreta   = Pv_CuenNumeroLibreta
        AND    codigo_producto       = Pn_Codigo_Producto
        AND    codigo_moneda         = Pn_Codigo_moneda
        AND    codigo_act_financiera = Pn_Cod_Act_Finan
        AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
        AND    codigo_empresa        = Pn_Codigo_Empresa;
      exception when NO_DATA_FOUND THEN
        Lv_Existe := null;
      end;

      IF Lv_Existe is not null then
        Pv_Error:='Atencion. Este numero de libreta ya esta asignada a otra cuenta ...';
        return;
      ELSE
        update capta_cuentas_socios
        set Cuen_numero_Libreta = Pv_CuenNumeroLibreta
        WHERE  cuen_numero_cuenta    = Pn_CuenNumeroCuenta
        AND    codigo_socio          = Pn_CodigoSocio
        AND    codigo_producto       = Pn_Codigo_Producto
        AND    codigo_moneda         = Pn_Codigo_moneda
        AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
        AND    codigo_act_financiera = Pn_Cod_Act_Finan
        AND    codigo_empresa        = Pn_Codigo_Empresa;

        INSERT INTO CAPTA_HISTORIAL_LIBRETAS
             VALUES ( Pn_Codigo_Empresa,Pn_Cod_Act_Finan,Pn_Codigo_moneda,Pn_Codigo_Producto,
                      Pn_CuenNumeroCuenta,Pv_CuenNumeroLibreta,sysdate,'N',Pn_Codigo_Tipo_Cli,
                      Pn_Codigo_Usuario,Pv_Host );
      END IF;

  END P_ASIGNA_LIBRETA;

  --============================================================================
  --============================================================================
  
  PROCEDURE P_GUARDA_CUENTAS_APP_WEB(Pn_Codigo_Empresa     in number,
                                      Pn_Codigo_moneda      in number,
                                      Pn_Cod_Act_Finan      in number,
                                      Pn_Codigo_Tipo_Cli    in number,
                                      Pn_Codigo_Producto    in number,
                                      Pn_CuenNumeroCuenta   in number,
                                      Pv_iden_codigo        in varchar2,
                                      Pv_firm_numero_id_nue in varchar2,
                                      Pv_firm_numero_id_ant in varchar2,
                                      Pv_firm_apellido_mat  in varchar2,
                                      Pv_firm_apellido_pat  in varchar2,
                                      Pv_firm_nombres       in varchar2,
                                      Pv_firm_lugar_dir     in varchar2,
                                      Pv_firm_calle_prin    in varchar2,
                                      Pv_firm_calle_secu    in varchar2,
                                      Pv_firm_sector        in varchar2,
                                      Pv_firm_numerocasa    in varchar2,
                                      Pv_firm_telefonos     in varchar2,
                                      Pn_firm_principal     in number,
                                      Pv_firm_sexo          in varchar2,
                                      Pn_Codigo_Usuario     in number,
                                      pv_terminal           in varchar2,
                                      pv_es_socio           in varchar2,
                                      pn_codigo_socio       in number,
                                      pv_e_mail             in varchar2,
                                      pn_codigo_socio_titular  in number,
                                      Pv_Ejecutar           in varchar2,
                                      pv_tipo_usuario       in varchar2, 
                                      pv_usuario            in varchar2,
                                      pv_clave              in varchar2,
                                      pn_codigo_sucursal    in number,   
                                      pn_codigo_agencia     in number,
                                      pv_estado             in varchar2,
                                      Pv_Error              out varchar2)
  IS
  lv_encrip_decrip_usuario        varchar2(100);
  lv_encrip_decrip_clave          varchar2(100);
  ln_usuarios_consulta            number:=0;
  lv_fecha_hora                   varchar2(30):=null;
  lv_mensaje_correo               varchar2(500):=null;
  lv_e_mail                       varchar2(50):=null;
  ln_existe_usuario_clave         number:=0;
  ln_secuencia_usu                number:=0;
  lv_tipo_usuario                 varchar2(1):=null;
  lv_usuario                      varchar2(500):=null;
  lv_clave                        varchar2(500):=null;
  ln_valida_mail                  number:=0;
  lv_clave_temp                   varchar2(2000):=null;
  BEGIN
       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'C14_F_CAJ12_AC', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
       
       ln_valida_mail:=f_valida_email(pv_e_mail);
	      if ln_valida_mail=0 then
	         pv_error:='El formato del E-MAIL es incorrecto....!!! ';
	         return;
	      end if;     
         
    begin
        if upper(Pv_Ejecutar) = 'NEW' then --si es nuevo registro
            if Pv_iden_codigo is null then
               Pv_Error:='Atencion. No existe el codigo de identificacion ...';
               return;
            end if;
            if Pv_firm_numero_id_nue is null then
               Pv_Error:='Atencion. Debe ingresar la identificacion del Firmante...';
               return;
            end if;
            if Pv_firm_nombres is null then
               Pv_Error:='Atencion. Debe ingresar los nombres del Firmante ...';
               return;
            end if;
            if Pv_firm_apellido_pat is null then
               Pv_Error:='Atencion. Debe ingresar el apellido del Firmante ...';
               return;
            end if;
            
            begin--Encriptamos el usuario y la contrasena
              lv_encrip_decrip_usuario:=F_ENCRIPTA_USUARIO(1,pv_usuario);
              lv_encrip_decrip_clave:=F_ENCRIPTA_USUARIO(1,pv_clave);
            exception when others then
              Pv_Error:='Error al momento de procesar los datos del usuario: ' || sqlerrm;
              return;
            end;
            
                begin
                  if pv_tipo_usuario <> 'N' then--Validamos cuando se crea el usuario de consulta o administrador.
                    select count(*)
                    into ln_existe_usuario_clave
                    from CAPTA_CUENTAS_TRANSA_APP_WEB
                    where usuario = lv_encrip_decrip_usuario;
                    
                    if ln_existe_usuario_clave > 0 then
                      Pv_Error:='El usuario o la contrase&ntilde;a se encuentra registrado, por favor genere nuevamente las credenciales.';
                      return;
                    end if;
                    
                    ln_existe_usuario_clave:=0;
                    select count(*)
                    into ln_existe_usuario_clave
                    from CAPTA_CUENTAS_TRANSA_APP_WEB
                    where clave = lv_encrip_decrip_clave;
                    
                    if ln_existe_usuario_clave > 0 then
                      Pv_Error:='El usuario o la contrase&ntilde;a se encuentra registrado, por favor genere nuevamente las credenciales..';
                      return;
                    end if;
                    
                    if pv_tipo_usuario = 'C' then
                      select count(*)
                      into ln_usuarios_consulta 
                      from CAPTA_CUENTAS_TRANSA_APP_WEB
                      where codigo_socio_titular = pn_codigo_socio_titular
                      and tipo_usuario = 'C';
                      
                      if ln_usuarios_consulta >= 3 then
                        Pv_Error:='Solo puede ingresar 3 usuarios de consulta';
                        return;
                      end if;
                    end if;
                    
                    if pv_tipo_usuario = 'A' then
                      ln_usuarios_consulta:=0;
                      select count(*)
                      into ln_usuarios_consulta 
                      from CAPTA_CUENTAS_TRANSA_APP_WEB
                      where codigo_socio_titular = pn_codigo_socio_titular
                      and tipo_usuario = 'A';
                      
                      if ln_usuarios_consulta >= 2 then
                        Pv_Error:='Solo puede ingresar 2 usuarios administradores.';
                        return;
                      end if;
                    end if;
                  end if;--<>N
                  
                  if pv_tipo_usuario = 'N' then
                    select SEQ_CTA_USU_APP_WEB.Nextval 
                    into ln_secuencia_usu
                    from dual;
                  end if;

                  INSERT INTO CAPTA_CUENTAS_TRANSA_APP_WEB
                       VALUES (Pv_iden_codigo, 
                               Pv_firm_numero_id_nue, 
                               Pv_firm_apellido_mat,
                               Pv_firm_apellido_pat, 
                               Pv_firm_nombres, 
                               Pv_firm_lugar_dir,
                               Pv_firm_calle_prin, 
                               Pv_firm_calle_secu, 
                               Pv_firm_sector,
                               Pv_firm_numerocasa, 
                               Pv_firm_telefonos, 
                               'CREADO POR EL USUARIO '||Pn_Codigo_Usuario,
                               Pn_firm_principal, 
                               Pv_firm_sexo, 
                               Pn_codigo_producto,
                               Pn_codigo_moneda, 
                               Pn_CuenNumeroCuenta, 
                               Pn_codigo_empresa,
                               Pn_Cod_Act_Finan, 
                               Pn_codigo_tipo_cli, 
                               Pn_codigo_usuario,
                               sysdate,
                               pv_terminal,
                               pv_es_socio,--                 VARCHAR2(1),
                               pn_codigo_socio,--          NUMBER(13),
                               pv_e_mail,--                 VARCHAR2(50)
                               pn_codigo_socio_titular,
                               pv_tipo_usuario,--          VARCHAR2(1),
                               case when pv_tipo_usuario = 'N' then to_char(ln_secuencia_usu)  else lv_encrip_decrip_usuario end,--pv_usuario,--               VARCHAR2(50),
                               case when pv_tipo_usuario = 'N' then to_char(ln_secuencia_usu) else lv_encrip_decrip_clave end,--pv_clave,--                 VARCHAR2(50),
                               pn_codigo_sucursal,--       NUMBER(4),
                               pn_codigo_agencia, --        NUMBER(4)
                               pv_estado,
                               0
                               );
                               
                               --Enviamos un correo al titular cuando se crea un usario administrado o de consulta.
                               if pv_tipo_usuario <> 'N' then
                                 /*select s.email
                                 into lv_e_mail 
                                 from socios s
                                 where codigo_socio = pn_codigo_socio_titular;*/
                                 
                                 SELECT correo_electronico 
                                 INTO  lv_e_mail 
                                 FROM  VIMACOOP.pers_correos_electronicos
                                 WHERE codigo_persona =  pn_codigo_socio_titular
                                 AND   Principal      = 1
                                 AND   Estado         = 1;
                                 lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
           
                                 lv_mensaje_correo:='Estimado socio, ha solicitado la creacion de un usuario de ' || case when pv_tipo_usuario = 'C' then 'CONSULTA' else 'ADMINISTRACION' end  || '</b><br>' ||
                                 'Fecha de Creacion:' || lv_fecha_hora || '</b><br>' ||
                                 
                                 'Gracias por utilizar los servicios Virtuales de su cooperativa CREA.';
         
                                  p_send_mail_nuevo(lv_e_mail,
                                             'Creacion Usuario', --asunto
                                             'Creacion Usuario', --titulo
                                             lv_mensaje_correo, --mensaje
                                             0, --pn_codigo
                                             pn_codigo_socio_titular);
                                   
                                  --==Enviamos las credenciales a los usuarios del consulta y administracion           
                                  lv_mensaje_correo:='Estimado usuario, le enviamos suscredenciales de acceso a la pagina web:<br><br>' ||
                                 'Usuario: ' || pv_usuario || '<br>' ||
                                 'Clave: ' ||pv_clave || '<br><br>' ||
                                 'Fecha de Creacion:' || lv_fecha_hora || '</b><br>' ||
                                 
                                 'Gracias por utilizar los servicios Virtuales de su cooperativa CREA.';
         
                                  p_send_mail_nuevo(pv_e_mail,
                                             'Creacion Usuario', --asunto
                                             'Creacion Usuario', --titulo
                                             lv_mensaje_correo, --mensaje
                                             0, --pn_codigo
                                             pn_codigo_socio_titular);            
                               end if;            
                exception when others then
                     Pv_Error := 'Atencion. Error '||sqlerrm;
                     return;
                END;
        end if;
    Exception when others then
      Pv_Error:= 'PK_ASIGNACION_CUENTAS.P_GUARDA_CUENTAS_APP_WEB<br> Error al momento de agregar la cuenta. ' || sqlerrm;
      return;
    end;
    
    begin
        if upper(Pv_Ejecutar) = 'EDIT' then-- cuando se actualizar la informaci?n
        begin
          select tipo_usuario, usuario, clave 
          into lv_tipo_usuario, lv_usuario, lv_clave
          from CAPTA_CUENTAS_TRANSA_APP_WEB
          WHERE CUEN_NUMERO_CUENTA = Pn_CuenNumeroCuenta
          AND CODIGO_PRODUCTO = Pn_Codigo_producto
          AND FIRM_NUMERO_ID = Pv_firm_numero_id_ant
          AND CODIGO_TIPO_CLI = Pn_Codigo_Tipo_Cli
          AND CODIGO_MONEDA = Pn_Codigo_moneda
          AND CODIGO_ACT_FINANCIERA = 1
          AND CODIGO_EMPRESA = Pn_Codigo_Empresa
          AND CODIGO_SOCIO=pn_codigo_socio;
        exception when others then
          Pv_Error:='UPDATE 12: ' || SQLERRM||' Pn_CuenNumeroCuenta :'||Pn_CuenNumeroCuenta||' Pn_Codigo_producto: '||Pn_Codigo_producto
          ||'Pv_firm_numero_id_ant: '||Pv_firm_numero_id_ant||' Pn_Codigo_Tipo_Cli: '||Pn_Codigo_Tipo_Cli||' pn_codigo_socio: '||pn_codigo_socio;
          RETURN;
        end;    
        begin--Encriptamos el usuario y la contrasena
          if pv_tipo_usuario = 'N' then
            if pv_tipo_usuario <> lv_tipo_usuario then
              select SEQ_CTA_USU_APP_WEB.Nextval 
              into ln_secuencia_usu
              from dual;
              
              lv_encrip_decrip_usuario:=to_char(ln_secuencia_usu);
              lv_encrip_decrip_clave:=to_char(ln_secuencia_usu);
            else
              lv_encrip_decrip_usuario:=lv_usuario;
              lv_encrip_decrip_clave:=lv_usuario;  
            end if;
            
          else
            lv_encrip_decrip_usuario:=F_ENCRIPTA_USUARIO(1,pv_usuario);
            lv_encrip_decrip_clave:=F_ENCRIPTA_USUARIO(1,pv_clave);
          end if; 
          
        exception when others then
          Pv_Error:='Error al momento de procesar los datos del usuario update: ' || sqlerrm;
          return;
        end;
        if (pv_clave='********') then
          update CAPTA_CUENTAS_TRANSA_APP_WEB
             set iden_codigo = Pv_iden_codigo,
                 firm_numero_id = Pv_firm_numero_id_nue,
                 firm_apellido_mat = Pv_firm_apellido_mat,
                 firm_apellido_pat = Pv_firm_apellido_pat,
                 firm_nombres = Pv_firm_nombres,
                 firm_lugar_dir = Pv_firm_lugar_dir,
                 firm_calle_prin = Pv_firm_calle_prin,
                 firm_calle_secu = Pv_firm_calle_secu,
                 firm_sector = Pv_firm_sector,
                 firm_numerocasa = Pv_firm_numerocasa,
                 firm_telefonos = Pv_firm_telefonos,
                 firm_principal = Pn_firm_principal,
                 firm_sexo = Pv_firm_sexo,
                 codigo_usuario = Pn_codigo_usuario,
                 firm_fecha_sistema = sysdate,
                 terminal = pv_terminal,
                 es_socio=pv_es_socio,
                 codigo_socio=pn_codigo_socio,
                 e_mail=pv_e_mail,
                 tipo_usuario=pv_tipo_usuario,
                 usuario=lv_encrip_decrip_usuario,
                 estado = pv_estado,
                 numero_intentos = case when pv_estado = 'N' then 0 else 3 end
            WHERE CUEN_NUMERO_CUENTA = Pn_CuenNumeroCuenta
            AND CODIGO_PRODUCTO = Pn_Codigo_producto
            AND FIRM_NUMERO_ID = Pv_firm_numero_id_ant
            AND CODIGO_TIPO_CLI = Pn_Codigo_Tipo_Cli
            AND CODIGO_MONEDA = Pn_Codigo_moneda
            AND CODIGO_ACT_FINANCIERA = 1
            AND CODIGO_EMPRESA = Pn_Codigo_Empresa
            AND CODIGO_SOCIO=pn_codigo_socio;
            
            select F_ENCRIPTA_USUARIO(2,clave) into lv_clave_temp
            from CAPTA_CUENTAS_TRANSA_APP_WEB
            WHERE CUEN_NUMERO_CUENTA = Pn_CuenNumeroCuenta
            AND CODIGO_PRODUCTO = Pn_Codigo_producto
            AND FIRM_NUMERO_ID = Pv_firm_numero_id_ant
            AND CODIGO_TIPO_CLI = Pn_Codigo_Tipo_Cli
            AND CODIGO_MONEDA = Pn_Codigo_moneda
            AND CODIGO_ACT_FINANCIERA = 1
            AND CODIGO_EMPRESA = Pn_Codigo_Empresa
            AND CODIGO_SOCIO=pn_codigo_socio;
            
          else
            update CAPTA_CUENTAS_TRANSA_APP_WEB
             set iden_codigo = Pv_iden_codigo,
                 firm_numero_id = Pv_firm_numero_id_nue,
                 firm_apellido_mat = Pv_firm_apellido_mat,
                 firm_apellido_pat = Pv_firm_apellido_pat,
                 firm_nombres = Pv_firm_nombres,
                 firm_lugar_dir = Pv_firm_lugar_dir,
                 firm_calle_prin = Pv_firm_calle_prin,
                 firm_calle_secu = Pv_firm_calle_secu,
                 firm_sector = Pv_firm_sector,
                 firm_numerocasa = Pv_firm_numerocasa,
                 firm_telefonos = Pv_firm_telefonos,
                 firm_principal = Pn_firm_principal,
                 firm_sexo = Pv_firm_sexo,
                 codigo_usuario = Pn_codigo_usuario,
                 firm_fecha_sistema = sysdate,
                 terminal = pv_terminal,
                 es_socio=pv_es_socio,
                 codigo_socio=pn_codigo_socio,
                 e_mail=pv_e_mail,
                 tipo_usuario=pv_tipo_usuario,
                 usuario=lv_encrip_decrip_usuario,
                 clave= lv_encrip_decrip_clave,
                 estado = pv_estado,
                 numero_intentos = case when pv_estado = 'N' then 0 else 3 end
            WHERE CUEN_NUMERO_CUENTA = Pn_CuenNumeroCuenta
            AND CODIGO_PRODUCTO = Pn_Codigo_producto
            AND FIRM_NUMERO_ID = Pv_firm_numero_id_ant
            AND CODIGO_TIPO_CLI = Pn_Codigo_Tipo_Cli
            AND CODIGO_MONEDA = Pn_Codigo_moneda
            AND CODIGO_ACT_FINANCIERA = 1
            AND CODIGO_EMPRESA = Pn_Codigo_Empresa
            AND CODIGO_SOCIO=pn_codigo_socio;
            
            select pv_clave into lv_clave_temp
            from dual;
        end if;
            
            
            --Enviamos un correo al titular cuando se crea un usario administrado o de consulta.
            if pv_tipo_usuario <> lv_tipo_usuario then
              if pv_tipo_usuario <> 'N' then
                 /*select s.email
                 into lv_e_mail 
                 from socios s
                 where codigo_socio = pn_codigo_socio_titular;*/
                 SELECT correo_electronico 
                 INTO  lv_e_mail 
                 FROM  VIMACOOP.pers_correos_electronicos
                 WHERE codigo_persona =  pn_codigo_socio_titular
                 AND   Principal      = 1
                 AND   Estado         = 1;                
                                   
                 lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
             
                 lv_mensaje_correo:='Estimado socio, ha solicitado la creacion de un usuario de ' || case when pv_tipo_usuario = 'C' then 'CONSULTA' else 'ADMINISTRACION' end  || '</b><br>' ||
                 'Fecha de Creacion:' || lv_fecha_hora || '</b><br>' ||
                                   
                 'Gracias por utilizar los servicios Virtuales de su cooperativa CREA.';
           
                  p_send_mail_nuevo(lv_e_mail,
                             'Creacion Usuario', --asunto
                             'Creacion Usuario', --titulo
                             lv_mensaje_correo, --mensaje
                             0, --pn_codigo
                             pn_codigo_socio_titular
                             );
                             
                   --==Enviamos las credenciales a los usuarios del consulta y administracion           
                  lv_mensaje_correo:='Estimado usuario, le enviamos suscredenciales de acceso a la pagina web:<br><br>' ||
                 'Usuario: ' || pv_usuario || '<br>' ||
                 'Clave: ' ||lv_clave_temp || '<br><br>' ||
                 'Fecha de Creacion:' || lv_fecha_hora || '</b><br>' ||
                                   
                 'Gracias por utilizar los servicios Virtuales de su cooperativa CREA.';
           
                  p_send_mail_nuevo(pv_e_mail,
                             'Creacion Usuario', --asunto
                             'Creacion Usuario', --titulo
                             lv_mensaje_correo, --mensaje
                             0, --pn_codigo
                             pn_codigo_socio_titular);           
               end if;
             else
               if lv_clave <> lv_encrip_decrip_clave then--==Si la clave es diferente significa que la resetearon y enviamo un correo con las credenciales
                 --==Enviamos las credenciales a los usuarios del consulta y administracion           
                  lv_mensaje_correo:='Estimado usuario, le enviamos suscredenciales de acceso a la pagina web:<br><br>' ||
                 'Usuario: ' || pv_usuario || '<br>' ||
                 'Clave: ' ||lv_clave_temp || '<br><br>' ||
                 'Fecha de Creacion:' || lv_fecha_hora || '</b><br>' ||
                                   
                 'Gracias por utilizar los servicios Virtuales de su cooperativa CREA.';
           
                  p_send_mail_nuevo(pv_e_mail,
                             'Creacion Usuario', --asunto
                             'Creacion Usuario', --titulo
                             lv_mensaje_correo, --mensaje
                             0, --pn_codigo
                             pn_codigo_socio_titular);  
               end if;  
             end if; 
        end if;
    Exception when others then
      Pv_Error:= 'PK_ASIGNACION_CUENTAS.P_GUARDA_CUENTAS_APP_WEB<br> Error al momento de actualizar la cuenta. ' || sqlerrm;
      return;
    end;
    
    begin
        if upper(Pv_Ejecutar) = 'DELETE' then-- para eliminar la informacion
            DELETE FROM CAPTA_CUENTAS_TRANSA_APP_WEB
            WHERE CUEN_NUMERO_CUENTA = Pn_CuenNumeroCuenta
            AND CODIGO_PRODUCTO = Pn_Codigo_producto
            AND FIRM_NUMERO_ID = Pv_firm_numero_id_ant
            AND CODIGO_TIPO_CLI = Pn_Codigo_Tipo_Cli
            AND CODIGO_MONEDA = Pn_Codigo_moneda
            AND CODIGO_ACT_FINANCIERA = 1
            AND CODIGO_EMPRESA = Pn_Codigo_Empresa
            AND CODIGO_SOCIO=pn_codigo_socio;
        end if;
    Exception when others then
      Pv_Error:= 'PK_ASIGNACION_CUENTAS.P_GUARDA_CUENTAS_APP_WEB<br> Error al momento de eliminar la cuenta. ' || sqlerrm;
      return;
    end;
  END P_GUARDA_CUENTAS_APP_WEB;
  
  --=========================================================================
  --=========================================================================
  
  PROCEDURE P_LISTA_CUENTAS_APP_WEB (Pn_CuenNumeroCuenta   IN     NUMBER,
                                        Pn_Codigo_producto    IN     NUMBER,
                                        Pn_Codigo_moneda      IN     NUMBER,
                                        Pn_Tipo_cliente       IN     NUMBER,
                                        Pn_Codigo_Empresa     IN     NUMBER,
                                        C_FIRMANTES           OUT ref_cursor)
   IS
   BEGIN
      OPEN C_FIRMANTES FOR
           SELECT iden_codigo,
                  DECODE(iden_codigo,'C','CEDULA','R','RUC','P','PASAPORTE') identificacion,
                  firm_numero_id,
                  firm_apellido_pat,
                  firm_apellido_mat,
                  firm_nombres,
                  decode(firm_principal,1,'PRINCIPAL','ADICIONAL') firm_principal,
                  firm_lugar_dir,
                  (select descripcion from(
                  Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
                  lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
                  from v_lugares a where  codigo_pais='1'--ecuador
                  union all
                  Select  PAIS, 
                  case when  length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
                  else to_char(codigo_pais) end codigo 
                  from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
                  ) where codigo = firm_lugar_dir
                  and rownum=1) NOMBRE_LUGAR_DIR,
                  firm_calle_prin,
                  firm_calle_secu,
                  firm_sector,
                  firm_numerocasa,
                  firm_telefonos,
                  firm_sexo,
                  es_socio,
                  codigo_socio,
                  e_mail,
                  codigo_socio_titular,
                  Pn_CuenNumeroCuenta CuenNumeroCuenta,
                  Pn_Codigo_producto Codigo_producto,
                  tipo_usuario, 
                  F_ENCRIPTA_USUARIO(2,usuario) usuario,
                  '********' clave ,--F_ENCRIPTA_USUARIO(2,clave) clave,
                  estado,
                  numero_intentos
             FROM CAPTA_CUENTAS_TRANSA_APP_WEB
            WHERE     CUEN_NUMERO_CUENTA = Pn_CuenNumeroCuenta
                  AND CODIGO_PRODUCTO = Pn_Codigo_producto
                  AND CODIGO_TIPO_CLI = Pn_Tipo_cliente
                  AND CODIGO_MONEDA = Pn_Codigo_moneda
                  AND CODIGO_ACT_FINANCIERA = 1
                  AND CODIGO_EMPRESA = Pn_Codigo_Empresa
         ORDER BY FIRM_PRINCIPAL;
   END P_LISTA_CUENTAS_APP_WEB;
   
  --=========================================================================
  --=========================================================================
  
  PROCEDURE P_DATOS_SOCIOS_CUENTAS (pn_codigo_socio     IN  NUMBER,
                                       pn_codigo_empresa   IN  NUMBER,
                                       C_DATOS_SOCIO       OUT ref_cursor)
   IS
   BEGIN
      OPEN C_DATOS_SOCIO FOR
           /*select s.codigo_identificacion, s.mcli_numero_id,
                 s.mcli_apellido_pat, s.mcli_apellido_mat,
                 s.mcli_nombres, sd.mcli_lugar_dir, 
                  (select descripcion from(
                  Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
                  lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
                  from v_lugares a where  codigo_pais='1'--ecuador
                  union all
                  Select  PAIS, 
                  case when  length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
                  else to_char(codigo_pais) end codigo 
                  from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
                  ) where codigo = SD.MCLI_LUGAR_DIR
                  and rownum=1) NOMBRE_LUGAR_DIR,
                  sd.mcli_calle_prin,sd.mcli_numerocasa, sd.mcli_calle_secu,  
                  sd.mcli_sector, trim(sc.numero) numero_celular,s.email, s.mcli_sexo
            from socios1  s, socios_direcciones1 sd, socios_numeros_cel1 sc
            where s.codigo_socio=pn_codigo_socio
            and s.codigo_empresa=pn_codigo_empresa
            and sd.codigo_socio = s.codigo_socio
            and sc.codigo_socio = s.codigo_socio;*/ 
            
            /*--------------------------------------------*/
            
            select (select abreviado 
                   from vimacoop.sifv_tipos_identificaciones sti
                   where p.codigo_tipo_identificacion = sti.codigo_tipo_identificacion ) as codigo_identificacion,  
                   p.numero_identificacion as mcli_numero_id,
                   case when p.codigo_tipo_persona= 1 
                   then pn.apellido_paterno
                   else ''
                   end  as mcli_apellido_pat, 
                   case when p.codigo_tipo_persona= 1 
                   then (case when trim(pn.apellido_materno)='S/A' then '' else pn.apellido_materno end)
                   else ''
                   end  as mcli_apellido_mat,
                   case when p.codigo_tipo_persona= 1 
                   then pn.nombres 
                   else ''
                   end  as mcli_nombres, 
                   (select vl.codigo_pais||'-'||vl.codigo_provincia||'-'||vl.codigo_ciudad||'-'||vl.codigo_parroquia
                    from VIMACOOP.Vista_Lugares vl
                    where vl.codigo_pais = pd.codigo_pais 
                    and vl.codigo_provincia = pd.codigo_provincia 
                    and vl.codigo_ciudad = pd.codigo_ciudad 
                    and vl.codigo_parroquia = pd.codigo_parroquia) as mcli_lugar_dir, 
                   (select vl.pais||'-'||vl.provincia||'-'||vl.ciudad||'-'||vl.parroquia 
                    from VIMACOOP.Vista_Lugares vl
                    where vl.codigo_pais = pd.codigo_pais 
                    and vl.codigo_provincia = pd.codigo_provincia 
                    and vl.codigo_ciudad = pd.codigo_ciudad 
                    and vl.codigo_parroquia = pd.codigo_parroquia) as NOMBRE_LUGAR_DIR, 
                    pd.calle_principal as mcli_calle_prin, 
                    pd.numero_casa as mcli_numerocasa, 
                    pd.calle_secundaria as mcli_calle_secu, 
                    pd.sector as mcli_sector, 
                    (select ptm.numero from VIMACOOP.Pers_Telefonos_Movil ptm 
                    where ptm.codigo_persona = pn_codigo_socio 
                    and ptm.numero_registro = (select max(numero_registro) from VIMACOOP.Pers_Telefonos_Movil
                                           where codigo_persona = pn_codigo_socio ) and rownum=1) as numero_celular,
                    (select pce.correo_electronico from VIMACOOP.Pers_Correos_Electronicos pce 
                     where pce.codigo_persona = pn_codigo_socio 
                     and   pce.Principal      = 1
                     and   pce.Estado         = 1) as email,
                     case when pn.codigo_genero = 1  
                     then 'M' 
                     else 'F'
                     end  as mcli_sexo
                    
          from VIMACOOP.pers_personas p
          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
          left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
          inner join VIMACOOP.PERS_DIRECCIONES pd on pd.codigo_persona = p.codigo_persona
          and pd.numero_registro = (select max(pd.numero_registro) 
                                    from VIMACOOP.PERS_DIRECCIONES
                                    where codigo_persona = p.codigo_persona )
          where p.codigo_persona = pn_codigo_socio;
            
             
            /*--------------------------------------------*/
   END P_DATOS_SOCIOS_CUENTAS;  

   --=========================================================================
  --=========================================================================
  
  PROCEDURE P_DATOS_SOCIOS_MENORES_EDAD ( pn_codigo_socio      IN  NUMBER,
                                          pn_codigo_empresa    IN  NUMBER,
                                          C_DATOS_SOCIO_MENOR  OUT ref_cursor)
   IS
   BEGIN
       OPEN C_DATOS_SOCIO_MENOR FOR
       SELECT TAB.*,
       (SELECT SOCIOS1.MCLI_NUMERO_ID FROM socios1 
        WHERE CODIGO_SOCIO = TAB.COD_SOCIO_MENOR_EDAD) CI_MENOR_EDAD
         
       FROM (
             SELECT P.CODIGO_SOCIO AS COD_SOCIO_MENOR_EDAD,  
                    P.SING_APELLIDO_PAT||' '||P.SING_APELLIDO_MAT||' '||P.SING_NOMBRES AS NOMBRE_MENOR,
                    P.SING_FECNACI AS FEC_NAC_MENOR
             FROM socios1 S, SOCIOS_SOLISOC_PERS_NATURAL1 P
             WHERE S.CODIGO_SOCIO              = pn_codigo_socio
             AND   P.SING_CEDULA_REPRESENTANTE = S.MCLI_NUMERO_ID
             AND   S.CODIGO_EMPRESA            = pn_codigo_empresa 
             --AND ROWNUM <= 5
       )TAB;
       
  END P_DATOS_SOCIOS_MENORES_EDAD;  

  --=========================================================================
  --=========================================================================
  /*PROCEDURE P_LISTA_CUENTAS_X_FECHA(pn_codigo_socio    in number,
                                    pn_codigo_empresa  in  number,
                                    pd_fecha_inicial   in date,
                                    pd_fecha_final     in date,
                                    Pv_Error           out varchar2,
                                    C_CUENTAS          out ref_cursor)
  IS
  BEGIN
    OPEN C_CUENTAS FOR
      SELECT codigo_producto,
            (SELECT descripcion FROM conf_productos where codigo_producto =a.codigo_producto and codigo_act_financiera = a.codigo_act_financiera and codigo_empresa = a.codigo_empresa) nombre_producto,
            cuen_numero_cuenta, cuen_numero_libreta, tipo_firm_codigo,
            (SELECT TIPO_FIRM_DESCRIPCION FROM CRED_TIPOS_FIRMANTES WHERE TIPO_FIRM_CODIGO = A.TIPO_FIRM_CODIGO)TIPO_FIRMANTE,
            cuen_nombre, cuen_cedula_bene, cuen_nombre_bene,
            nvl(a.tipo_cuenta,'PR')tipo_cuenta, a.cuen_fecha_apertura, nvl(a.cod_menor_edad,0) cod_menor_edad,
             (select codigo_sucursal from socios1 where codigo_socio=a.codigo_socio and rownum=1) as suc_socio,
             decode(canal,'T','TRADICIONAL', 'E','ELECTRONICA') canal,\*
             (select apoderado from socios where codigo_socio=a.codigo_socio and rownum=1) as Apoderado,
             (select interdicto from socios where codigo_socio=a.codigo_socio and rownum=1) as Interdicto,
             (select aponumid from socios where codigo_socio=a.codigo_socio and rownum=1) as Id_Apod_Interdic,
             (select aponom from socios where codigo_socio=a.codigo_socio and rownum=1) as Nomb_Apod_Interdic,*\
             a.cuen_fecha_sistema, a.cuen_fecha_apertura
      FROM   CAPTA_CUENTAS_SOCIOS a
      WHERE  codigo_socio          = pn_codigo_socio
      AND    codigo_estado        = 1
      AND    codigo_act_financiera = 1
      AND    codigo_tipo_cli       = 1
      AND    codigo_moneda         = 1
      AND    codigo_empresa        = pn_codigo_empresa
      AND    trunc(cuen_fecha_sistema) between pd_fecha_inicial and pd_fecha_final
      order by codigo_producto;
  
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error al momento de obtener las cuentas del socio.' || sqlerrm;
  END P_LISTA_CUENTAS_X_FECHA;*/

  --=========================================================================
  --=========================================================================
  PROCEDURE P_GUARDA_SOCIOS_CTA_TIPO_CANAL(pn_codigo_socio    in number,
                                           pv_canal           in varchar2,
                                           pn_codigo_empresa  in number,
                                           pn_codigo_sucursal in number,
                                           pn_codigo_agencia  in number,
                                           pn_codigo_usuario  in number,
                                           pv_nombre_maquina  in varchar2,
                                           Pv_Error           out varchar2)
  IS
    ln_num_regsitro     number:=0;
  BEGIN
    select nvl(max(num_registro),0)+1 
    into ln_num_regsitro
    from SOCIOS_CUENTAS_TIPO_CANAL;
    
    insert into SOCIOS_CUENTAS_TIPO_CANAL
    values(pn_codigo_socio,--    NUMBER(13),
           pv_canal,--           VARCHAR2(1),
           pn_codigo_empresa,--  NUMBER(4),
           pn_codigo_sucursal,-- NUMBER(4),
           pn_codigo_agencia,--  NUMBER(4),
           pn_codigo_usuario,--  NUMBER(5),
           pv_nombre_maquina,--  VARCHAR2(200),
           sysdate, --fecha_registro  DATE
           ln_num_regsitro);
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error al momento de guardar la informacion: ' || sqlerrm;
  END P_GUARDA_SOCIOS_CTA_TIPO_CANAL;

  --=========================================================================
  --=========================================================================
  PROCEDURE P_LISTA_TIPO_CANAL(C_CANAL            out ref_cursor,
                               Pv_Error           out varchar2)
  IS
  BEGIN
    OPEN C_CANAL FOR
      select * 
      from CAPTA_CUENTAS_TIPO_CANAL
      where estado = 'A'
      order by orden;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Error al momento de guardar la informacion: ' || sqlerrm;
  END P_LISTA_TIPO_CANAL;

  --==VERIFICACION DE CUENTAS
  --=========================================================================
  --=========================================================================
  PROCEDURE P_BUSQUEDA_CUENTAS_APERTURA(pv_tipo_busqueda   in varchar2,
                                        pd_fecha_inicial   in date,
                                        pd_fecha_final     in date,
                                        pn_codigo_estado   in number,
                                        C_CUENTAS          out ref_cursor,
                                        Pv_Error           out varchar2)
  IS
  BEGIN
    if pv_tipo_busqueda = 'FE' then--Busqueda por fechas
      OPEN C_CUENTAS FOR
        /*select cc.cuen_numero_cuenta,
               cc.codigo_producto,
               cp.descripcion descripcion_producto,
               cc.codigo_socio,
               (case when s.sing_tipopersona=1 then s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat || ' ' || s.mcli_nombres
                else s.mcli_razon_social end )nombre_socio,
               s.mcli_numero_id,
               s.codigo_sucursal,
               ss.descripcion descripcion_sucursal,
               cc.codigo_usuario,
               us.usu_apellidos || ' ' || us.usu_nombres nombres_usuario
        from capta_cuentas_socios cc,
             socios1 s,
             sifv_sucursales ss,
             sifv_usuarios_sistema us,
             conf_productos cp
        where cc.codigo_socio = s.codigo_socio
        and ss.codigo_sucursal = s.codigo_sucursal
        and cc.codigo_usuario = us.codigo_usuario
        and cc.codigo_producto in(1)
        --and cc.tipo_cuenta = 'PR'
        and cc.codigo_producto = cp.codigo_producto
        and cc.codigo_act_financiera = cp.codigo_act_financiera
        and cc.codigo_estado in(1,3)
        and trunc(cc.cuen_fecha_apertura) between pd_fecha_inicial and pd_fecha_final
        and cc.cuen_numero_cuenta not in(select cuen_numero_cuenta 
                                         from CAPTA_CUENTAS_VERIFICADAS cv
                                         where cuen_numero_cuenta = cc.cuen_numero_cuenta
                                         and cv.estado = 'V'
                                         and codigo_producto = cc.codigo_producto)
        order by s.codigo_socio;*/
        SELECT cc.cuen_numero_cuenta,
               cc.codigo_producto,
               cp.descripcion as descripcion_producto,
               cc.codigo_socio,
             
             ( case when P.CODIGO_TIPO_PERSONA=1 then pn.apellido_paterno||' '||(case when trim(pn.apellido_materno)='S/A' then '' else pn.apellido_materno end)||' '||pn.nombres
               else pnn.razon_social end 
             ) as nombre_socio,
               
               p.numero_identificacion as mcli_numero_id,
               (SELECT ss.CODIGO_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.CODIGO_PERSONA)) ss) as codigo_sucursal,
               (SELECT ss.NOMBRE_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.CODIGO_PERSONA)) ss)  as descripcion_sucursal,
               
               cc.codigo_usuario,
               us.usu_apellidos || ' ' || us.usu_nombres nombres_usuario
               
        FROM capta_cuentas_socios cc
             inner join VIMACOOP.pers_personas p on p.codigo_persona = cc.codigo_socio --socios1 s,
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
             inner join VIMACOOP.sifv_agencias ag on ag.codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) --ss,
             inner join sifv_usuarios_sistema us on us.codigo_usuario = cc.codigo_usuario
             inner join conf_productos cp on cp.codigo_producto = cc.codigo_producto
                   and  cp.codigo_act_financiera = cc.codigo_act_financiera
        WHERE cc.codigo_producto in(1)
        AND   cc.codigo_estado in(1,3)
        AND   trunc(cc.cuen_fecha_apertura) between pd_fecha_inicial and pd_fecha_final
        AND   cc.cuen_numero_cuenta not in ( select cuen_numero_cuenta 
                                             from CAPTA_CUENTAS_VERIFICADAS cv
                                             where cuen_numero_cuenta = cc.cuen_numero_cuenta
                                             and cv.estado            = 'V'
                                             and codigo_producto      = cc.codigo_producto)
        ORDER BY p.codigo_persona;        
    end if;
    
    if pv_tipo_busqueda = 'ES' then--Busqueda por estados    
      if pn_codigo_estado = 1 then--Pendiente sin observaciones
        OPEN C_CUENTAS FOR
          /*select cc.cuen_numero_cuenta,
                 cc.codigo_producto,
                 cp.descripcion descripcion_producto,
                 cc.codigo_socio,
                 (case when s.sing_tipopersona=1 then s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat || ' ' || s.mcli_nombres
                  else s.mcli_razon_social end )nombre_socio,
                 s.mcli_numero_id,
                 s.codigo_sucursal,
                 ss.descripcion descripcion_sucursal,
                 cc.codigo_usuario,
                 us.usu_apellidos || ' ' || us.usu_nombres nombres_usuario
          from capta_cuentas_socios cc,
               socios1 s,
               sifv_sucursales ss,
               sifv_usuarios_sistema us,
               conf_productos cp
          where cc.codigo_socio = s.codigo_socio
          and ss.codigo_sucursal = s.codigo_sucursal
          and cc.codigo_usuario = us.codigo_usuario
          and cc.codigo_producto in(1)
          --and cc.tipo_cuenta = 'PR'
          and cc.codigo_producto = cp.codigo_producto
          and cc.codigo_act_financiera = cp.codigo_act_financiera
          and cc.codigo_estado in(1,3)
          and trunc(cc.cuen_fecha_apertura) between pd_fecha_inicial and pd_fecha_final
          and cc.cuen_numero_cuenta not in(select cuen_numero_cuenta 
                                           from CAPTA_CUENTAS_VERIFICADAS cv
                                           where cv.cuen_numero_cuenta = cc.cuen_numero_cuenta
                                           and cv.estado = 'V'
                                           and cv.codigo_producto = cc.codigo_producto)
          order by s.codigo_socio;*/
          SELECT cc.cuen_numero_cuenta,
                 cc.codigo_producto,
                 cp.descripcion as descripcion_producto,
                 cc.codigo_socio,

               ( case when p.codigo_tipo_persona=1 then pn.apellido_paterno||' '||(case when trim(pn.apellido_materno)='S/A' then '' else pn.apellido_materno end)||' '||pn.nombres
                 else pnn.razon_social end 
               ) as nombre_socio,
               (SELECT ss.CODIGO_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.CODIGO_PERSONA)) ss) as codigo_sucursal,
               (SELECT ss.NOMBRE_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.CODIGO_PERSONA)) ss)  as descripcion_sucursal,
                 cc.codigo_usuario,
                 us.usu_apellidos || ' ' || us.usu_nombres nombres_usuario
          FROM capta_cuentas_socios cc
               inner join VIMACOOP.pers_personas p on p.codigo_persona = cc.codigo_socio
               left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
               left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
               inner join VIMACOOP.sifv_agencias ag on ag.codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)
               inner join sifv_usuarios_sistema us on us.codigo_usuario = cc.codigo_usuario
               inner join conf_productos cp on cp.codigo_producto = cc.codigo_producto
                     and  cp.codigo_act_financiera = cc.codigo_act_financiera
          WHERE cc.codigo_producto in (1)
          AND   cc.codigo_estado   in (1,3)
          AND   trunc(cc.cuen_fecha_apertura) between pd_fecha_inicial and pd_fecha_final
          AND   cc.cuen_numero_cuenta not in ( select cuen_numero_cuenta 
                                               from capta_cuentas_verificadas cv
                                               where cv.cuen_numero_cuenta = cc.cuen_numero_cuenta
                                               and cv.estado               = 'V'
                                               and cv.codigo_producto      = cc.codigo_producto )
          ORDER BY p.codigo_persona;
          
      end if;
      
      if pn_codigo_estado = 2 then--Pendiente con observacines
          OPEN C_CUENTAS FOR
          /*select cc.cuen_numero_cuenta,
                 cc.codigo_producto,
                 cp.descripcion descripcion_producto,
                 cc.codigo_socio,
                 (case when s.sing_tipopersona=1 then s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat || ' ' || s.mcli_nombres
                  else s.mcli_razon_social end )nombre_socio,
                 s.mcli_numero_id,
                 s.codigo_sucursal,
                 ss.descripcion descripcion_sucursal,
                 cc.codigo_usuario,
                 us.usu_apellidos || ' ' || us.usu_nombres nombres_usuario
          from capta_cuentas_socios cc,
               socios1 s,
               sifv_sucursales ss,
               sifv_usuarios_sistema us,
               conf_productos cp
          where cc.codigo_socio = s.codigo_socio
          and ss.codigo_sucursal = s.codigo_sucursal
          and cc.codigo_usuario = us.codigo_usuario
          and cc.codigo_producto in(1)
          --and cc.tipo_cuenta = 'PR'
          and cc.codigo_producto = cp.codigo_producto
          and cc.codigo_act_financiera = cp.codigo_act_financiera
          and cc.codigo_estado in(1,3)
          and cc.cuen_numero_cuenta in (select cuen_numero_cuenta 
                                           from CAPTA_CUENTAS_VERIFICADAS cv
                                           where cv.cuen_numero_cuenta = cc.cuen_numero_cuenta
                                           and cv.estado = 'P'
                                           and cv.codigo_producto = cc.codigo_producto
                                           and trunc(cv.fecha_sistema) between pd_fecha_inicial and pd_fecha_final)
          order by s.codigo_socio;*/
          SELECT cc.cuen_numero_cuenta,
                 cc.codigo_producto,
                 cp.descripcion descripcion_producto,
                 cc.codigo_socio,
               
               ( case when p.codigo_tipo_persona=1 then pn.apellido_paterno||' '||(case when trim(pn.apellido_materno)='S/A' then '' else pn.apellido_materno end)||' '||pn.nombres
                 else pnn.razon_social end 
               ) as nombre_socio,
                 
                 p.numero_identificacion as mcli_numero_id,
               (SELECT ss.CODIGO_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.CODIGO_PERSONA)) ss) as codigo_sucursal,
               (SELECT ss.NOMBRE_AGENCIA FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(p.CODIGO_PERSONA)) ss)  as descripcion_sucursal,

                 cc.codigo_usuario,
                 us.usu_apellidos || ' ' || us.usu_nombres nombres_usuario

          FROM capta_cuentas_socios cc
               inner join VIMACOOP.pers_personas p on p.codigo_persona = cc.codigo_socio
               left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
               left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
               inner join VIMACOOP.sifv_agencias ag on ag.codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)
               inner join sifv_usuarios_sistema us on us.codigo_usuario = cc.codigo_usuario
               inner join conf_productos cp on cp.codigo_producto = cc.codigo_producto
                     and  cp.codigo_act_financiera = cc.codigo_act_financiera
          WHERE cc.codigo_producto    in (1)
          AND   cc.codigo_estado      in (1,3)
          AND   cc.cuen_numero_cuenta in ( select cuen_numero_cuenta 
                                           from capta_cuentas_verificadas cv
                                           where cv.cuen_numero_cuenta = cc.cuen_numero_cuenta
                                           and cv.estado               = 'P'
                                           and cv.codigo_producto      = cc.codigo_producto
                                           and trunc(cv.fecha_sistema) between pd_fecha_inicial and pd_fecha_final)
          ORDER BY p.codigo_persona;
          
      end if;
    end if;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Exception BD: cuentas apertura obtener informacion: ' || sqlerrm;
  END P_BUSQUEDA_CUENTAS_APERTURA;

  --=========================================================================
  --=========================================================================
  PROCEDURE P_GUARDA_VERIFICACION_CUENTAS(pv_accion               in varchar2,
                                          pn_codigo_socio         in number,
                                          pn_codigo_producto      in number,
                                          pn_cuen_numero_cuenta   in number,
                                          pv_observaciones        in varchar2,
                                          pv_estado               in varchar2,
                                          pn_codigo_empresa       in number,
                                          pn_codigo_agencia       in number,
                                          pn_codigo_sucursal      in number,
                                          pn_codigo_usuario       in number,
                                          pv_nombre_maquina       in varchar2,
                                          Pv_Error                out varchar2)
  IS
    ln_codigo_verificacion   number:=0;
    ln_codigo_men_veri       number:=0;
    ln_existe_verificacion   number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      select count(*)
      into ln_existe_verificacion 
      from CAPTA_CUENTAS_VERIFICADAS
      where codigo_socio = pn_codigo_socio
      and codigo_producto = pn_codigo_producto
      and cuen_numero_cuenta = pn_cuen_numero_cuenta;
      
      begin
        if ln_existe_verificacion = 0 then
          select nvl(max(codigo_verificacion),0) + 1
          into ln_codigo_verificacion
          from CAPTA_CUENTAS_VERIFICADAS;
        
          insert into CAPTA_CUENTAS_VERIFICADAS
          values(ln_codigo_verificacion,-- NUMBER not null,
                 pn_codigo_socio,--        NUMBER(13),
                 pn_codigo_producto,--     NUMBER(4) not null,
                 pn_cuen_numero_cuenta,--  NUMBER(10) not null,
                 pv_observaciones,--       VARCHAR2(500),
                 pv_estado,--estado,--              VARCHAR2(1),
                 sysdate,--fecha_sistema,--       DATE,
                 pn_codigo_empresa,--      NUMBER(4),
                 pn_codigo_agencia,--      NUMBER(4),
                 pn_codigo_sucursal,--     NUMBER(4),
                 pn_codigo_usuario,--      NUMBER(5),
                 pv_nombre_maquina --      VARCHAR2(200)
                 );
        else
          begin
            select codigo_verificacion
            into ln_codigo_verificacion 
            from CAPTA_CUENTAS_VERIFICADAS
            where codigo_socio = pn_codigo_socio
            and codigo_producto = pn_codigo_producto
            and cuen_numero_cuenta = pn_cuen_numero_cuenta;
          exception when others then
            Pv_Error:= 'Exception BD : OBTIENE CODIGO VERIFICACION: ' || sqlerrm;
            return;
          end;
          
          if pv_estado = 'V' then
            update CAPTA_CUENTAS_VERIFICADAS
            set estado = pv_estado
            where codigo_verificacion = ln_codigo_verificacion;
          end if;
        end if;
      exception when others then
        Pv_Error:= 'Exception BD : GUARDAR VERIFICACION: ' || sqlerrm;
        return;
      end;
      
      
      begin       
        select nvl(max(codigo_men_veri),0) + 1
        into ln_codigo_men_veri
        from CAPTA_MENSAJES_CUENTAS_VERIFICADAS;
        
        insert into CAPTA_MENSAJES_CUENTAS_VERIFICADAS
        values(ln_codigo_men_veri,--     NUMBER not null,
               ln_codigo_verificacion,-- NUMBER not null,
               pv_observaciones,--       VARCHAR2(500),
               pv_estado,--              VARCHAR2(1),
               sysdate,--fecha_sistema       DATE,
               pn_codigo_empresa,--      NUMBER(4),
               pn_codigo_agencia,--      NUMBER(4),
               pn_codigo_sucursal,--     NUMBER(4),
               pn_codigo_usuario,--      NUMBER(5),
               pv_nombre_maquina --      VARCHAR2(200)
              );
      exception when others then
        Pv_Error:= 'Exception BD : GUARDAR VERIFICACION OBSERVACIONES: ' || sqlerrm;
        return;
      end;      
    end if;       
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Exception BD : al momento de guardar la informacion: ' || sqlerrm;
  END P_GUARDA_VERIFICACION_CUENTAS;

  --=========================================================================
  --=========================================================================
  PROCEDURE P_BUSQUEDA_CUENTAS_VERIFICADAS(pv_tipo_busqueda   in varchar2,
                                           pd_fecha_inicial   in date,
                                           pd_fecha_final     in date,
                                           pn_codigo_estado   in number,
                                           C_CUENTAS          out ref_cursor,
                                           Pv_Error           out varchar2)
  IS
  BEGIN  
    if pv_tipo_busqueda = 'FE' then--Busqueda por fechas
      OPEN C_CUENTAS FOR
        /*select s.codigo_socio, 
               (case when s.sing_tipopersona=1 then s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat || ' ' || s.mcli_nombres
                else s.mcli_razon_social end )nombre_socio,
               s.mcli_numero_id,
               cv.codigo_sucursal,
               f_nombre_sucursal(s.codigo_sucursal) descripcion_sucursal,
               f_nombre_usuario(cc.codigo_usuario) nombres_usu_apertura,
               f_nombre_usuario(cv.codigo_usuario) nombres_usu_verificador,
               cv.fecha_sistema,
               cc.codigo_producto,
               cp.descripcion descripcion_producto,
               cv.cuen_numero_cuenta
        from CAPTA_CUENTAS_VERIFICADAS cv,
             socios1 s,
             capta_cuentas_socios cc,
             conf_productos cp
        where cv.codigo_socio = s.codigo_socio
        and cc.cuen_numero_cuenta = cv.cuen_numero_cuenta
        and cc.codigo_socio = cv.codigo_socio
        and cc.codigo_producto = cv.codigo_producto
        and cc.codigo_producto = cp.codigo_producto
        and cc.codigo_act_financiera = cp.codigo_act_financiera
        and cv.estado = 'V'
        and trunc(cv.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
        order by s.codigo_socio;*/
        SELECT  p.codigo_persona as codigo_socio, 
              ( case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||(case when trim(pn.apellido_materno)='S/A' then '' else pn.apellido_materno end)||' '||pn.nombres
                else pnn.razon_social end 
              ) as nombre_socio,
                p.numero_identificacion as mcli_numero_id,
                cv.codigo_sucursal,
                f_nombre_sucursal(( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)) as descripcion_sucursal,
                f_nombre_usuario(cc.codigo_usuario) as nombres_usu_apertura,
                f_nombre_usuario(cv.codigo_usuario) as nombres_usu_verificador,
                cv.fecha_sistema,
                cc.codigo_producto,
                cp.descripcion as descripcion_producto,
                cv.cuen_numero_cuenta
        FROM capta_cuentas_verificadas cv
             inner join VIMACOOP.pers_personas p on p.codigo_persona = cv.codigo_socio--socios1 s,
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
             inner join capta_cuentas_socios cc on cc.cuen_numero_cuenta = cv.cuen_numero_cuenta
                      and cv.codigo_socio    = cc.codigo_socio
                      and cv.codigo_producto = cc.codigo_producto
             inner join conf_productos cp on cp.codigo_producto = cc.codigo_producto
                      and cp.codigo_act_financiera = cc.codigo_act_financiera
        WHERE cv.estado = 'V'
        AND trunc(cv.fecha_sistema) between pd_fecha_inicial and pd_fecha_final
        ORDER BY p.codigo_persona;        
    end if;

    if pv_tipo_busqueda = 'ES' then--Busqueda por Estados
      OPEN C_CUENTAS FOR
        /*select s.codigo_socio, 
               (case when s.sing_tipopersona=1 then s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat || ' ' || s.mcli_nombres
                else s.mcli_razon_social end )nombre_socio,
               s.mcli_numero_id,
               cv.codigo_sucursal,
               f_nombre_sucursal(s.codigo_sucursal) descripcion_sucursal,
               f_nombre_usuario(cc.codigo_usuario) nombres_usu_apertura,
               f_nombre_usuario(cv.codigo_usuario) nombres_usu_verificador,
               cv.fecha_sistema,
               cc.codigo_producto,
               cp.descripcion descripcion_producto,
               cv.cuen_numero_cuenta
        from CAPTA_CUENTAS_VERIFICADAS cv,
             socios1 s,
             capta_cuentas_socios cc,
             conf_productos cp
        where cv.codigo_socio = s.codigo_socio
        and cc.cuen_numero_cuenta = cv.cuen_numero_cuenta
        and cc.codigo_socio = cv.codigo_socio
        and cc.codigo_producto = cv.codigo_producto
        and cc.codigo_producto = cp.codigo_producto
        and cc.codigo_act_financiera = cp.codigo_act_financiera
        and cc.codigo_estado = pn_codigo_estado
        and cv.estado = 'V'
        order by s.codigo_socio;*/
        SELECT  p.codigo_persona as codigo_socio, 
              ( case when p.codigo_tipo_persona = 1 then pn.apellido_paterno||' '||(case when trim(pn.apellido_materno)='S/A' then '' else pn.apellido_materno end)||' '||pn.nombres
                else pnn.razon_social end 
              ) as nombre_socio,
                p.numero_identificacion as mcli_numero_id,
                cv.codigo_sucursal,
                f_nombre_sucursal(( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)) as descripcion_sucursal,
                f_nombre_usuario(cc.codigo_usuario) as nombres_usu_apertura,
                f_nombre_usuario(cv.codigo_usuario) as nombres_usu_verificador,
                cv.fecha_sistema,
                cc.codigo_producto,
                cp.descripcion as descripcion_producto,
                cv.cuen_numero_cuenta
        FROM capta_cuentas_verificadas cv
             inner join VIMACOOP.pers_personas p on p.codigo_persona = cv.codigo_socio--socios1 s,
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
             inner join capta_cuentas_socios cc on cc.cuen_numero_cuenta = cv.cuen_numero_cuenta
                      and cv.codigo_socio    = cc.codigo_socio
                      and cv.codigo_producto = cc.codigo_producto
             inner join conf_productos cp on cp.codigo_producto = cc.codigo_producto
                      and cp.codigo_act_financiera = cc.codigo_act_financiera
        WHERE cc.codigo_estado = pn_codigo_estado
        AND   cv.estado = 'V'
        ORDER BY p.codigo_persona; 
        
    end if;

  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Exception BD: cuentas verificadas : ' || sqlerrm;
  END P_BUSQUEDA_CUENTAS_VERIFICADAS;

  --=========================================================================
  --=========================================================================
  PROCEDURE P_OBSERVACIONES_CUEN_VERIFICADAS(pn_codigo_socio           in number,
                                             pn_codigo_producto        in number,
                                             pn_cuen_numero_cuenta     in number,
                                             C_OBSERVACIONES           out ref_cursor,
                                             Pv_Error                  out varchar2)
  IS
    ln_codigo_verificacion    number:=0;
  BEGIN
    begin
      select codigo_verificacion
      into ln_codigo_verificacion 
      from CAPTA_CUENTAS_VERIFICADAS
      where codigo_socio = pn_codigo_socio
      and codigo_producto = pn_codigo_producto
      and cuen_numero_cuenta = pn_cuen_numero_cuenta;
    exception when others then
      ln_codigo_verificacion:=0;
    end;
          
    OPEN C_OBSERVACIONES FOR
      select cv.codigo_men_veri, cv.codigo_verificacion, 
             cv.observaciones,cv.estado, 
             decode(cv.estado,'P','PENDIENTE','V','VERIFICADO') descripcion_estado,
             cv.fecha_sistema 
      from CAPTA_MENSAJES_CUENTAS_VERIFICADAS cv
      where cv.codigo_verificacion = ln_codigo_verificacion
      order by cv.fecha_sistema;
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:='Exception BD: Observaciones cuentas verificadas : ' || sqlerrm;
  END P_OBSERVACIONES_CUEN_VERIFICADAS;


  --=========================================================================
  --=========================================================================
  PROCEDURE P_ASIGNA_CUENTA_SOCIOS_RECAUDACION(Pn_Codigo_Empresa   in number,
                                               Pn_Codigo_moneda    in number,
                                               Pn_Cod_Act_Finan    in number,
                                               Pn_Codigo_Tipo_Cli  in number,
                                               Pn_Codigo_Producto  in number,
                                               Pn_CodigoSocio      in number,
                                               Pn_CuenNumeroCuenta in number,
                                               Pv_SinonimoCuen     in varchar2,
                                               Pv_IdentificaCuen   in varchar2,
                                               Pv_BeneficiarioCuen in varchar2,
                                               Pn_Tipo_firm_codigo in number,
                                               Pn_Codigo_Usuario   in number,
                                               Pv_Host             in varchar2,
                                               Pv_Ejecutar         in varchar2,
                                               Pv_Tipo_cuenta      in varchar2,
                                               pv_genera_secuencia in varchar2,
                                               Pv_Error            out varchar2,
                                               Pv_observaciones    in varchar2 default 'NORMAL',
                                               pv_canal            in varchar2 default 'T',
                                               pn_codigo_sucursal  in number default 1)
  IS
    Ln_Secuencia            Number;
    ln_cuenta               Number;
    
    CURSOR c_cuenta IS
      SELECT * FROM CONF_PRODUCTOS_TIPO_CLIENTE
      WHERE  codigo_producto       = Pn_Codigo_Producto
      AND    codigo_moneda         = Pn_Codigo_moneda
      AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
      AND    codigo_act_financiera = Pn_Cod_Act_Finan
      AND    codigo_empresa        = Pn_Codigo_Empresa
      FOR UPDATE OF secuencia_numero_cuenta;

  BEGIN
    
    if upper(Pv_Ejecutar) = 'NEW' then --si es nuevo registro
      if Pn_CodigoSocio is null then
         Pv_Error:='Atencion. Debe escoger el cliente primero ...';
         return;
      end if;
      if Pv_SinonimoCuen is null then
         Pv_Error:='Atencion. Debe ingresar el sinonimo de la cuenta ...';
         return;
      end if;
      if Pv_IdentificaCuen is null then
         Pv_Error:='Atencion. Debe ingresar la cedula del beneficiario ...';
         return;
      end if;
      if Pv_BeneficiarioCuen is null then
         Pv_Error:='Atencion. Debe ingresar la el nombre del beneficiario ...';
         return;
      end if;
        
      if pv_canal = '0' then
        Pv_Error:='Atencion. Tiene que seleccionar el tipo canal.';
        return;
      end if;
        
      for cta in c_cuenta loop
        if pv_genera_secuencia = 'S' then
          begin
            select nvl(max(cuen_numero_cuenta),0) 
            into ln_cuenta
            from capta_cuentas_socios
            WHERE  codigo_producto       = Pn_Codigo_Producto
            AND    codigo_moneda         = Pn_Codigo_moneda
            AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
            AND    codigo_act_financiera = Pn_Cod_Act_Finan
            AND    codigo_empresa        = Pn_Codigo_Empresa;
          exception when no_data_found then
            ln_cuenta:=0;
          end;
          
          Ln_Secuencia := ln_cuenta + 1;

          if Ln_secuencia<=ln_cuenta then
            Pv_Error:='La secuencia de la cuenta del producto '||Pn_Codigo_Producto ||' ya existe con el numero '||Ln_secuencia;
            return;
          end if;

          UPDATE CONF_PRODUCTOS_TIPO_CLIENTE 
          SET secuencia_numero_cuenta = Ln_secuencia
          WHERE current of c_cuenta;
        else
          Ln_secuencia:=Pn_CuenNumeroCuenta;
        end if;
        begin
          INSERT INTO CAPTA_CUENTAS_SOCIOS
          VALUES ( Pn_CodigoSocio,--codigo_socio
                   Pn_Codigo_Producto,--codigo_producto
                   Pn_Codigo_moneda,--codigo_moneda
                   Ln_Secuencia,--cuen_numero_cuenta
                   0,--cuen_saldo_total
                   0,--cuen_saldo_disp
                   0,--cuen_saldo_bloqueado
                   0,--cuen_saldo_iniciodia
                   Pv_SinonimoCuen,--cuen_nombre
                   nvl(Pv_IdentificaCuen,null),--cuen_cedula_bene
                   nvl(Pv_BeneficiarioCuen,null),--cuen_nombre_bene
                   null, -- cuen_numero_libreta
                   trunc(sysdate),--cuen_fecha_apertura
                   sysdate,--cuen_fecha_sistema
                   1, --codigo_estado
                   Pn_Cod_Act_Finan,--codigo_act_financiera
                   Pn_Codigo_Empresa,--codigo_empresa
                   Pn_Codigo_Tipo_Cli,--codigo_tipo_cli
                   Pn_Tipo_firm_codigo,--tipo_firm_codigo
                   Pn_Codigo_Usuario,--codigo_usuario
                   Pv_Host,--codigo_maquina
                   null,   -- cuen_fecha_cierre
                   0, -- provision
                   Pv_observaciones, --observaciones
                   Pv_Tipo_cuenta,--tipo_cuenta
                   0,--cod_menor_edad
                   pv_canal,--canal
                   pn_codigo_sucursal
                 ); 
        exception when others then
          Pv_Error := 'Atencion. Error '||sqlerrm;
          return;
        END;
      end loop;
    end if;
    
    begin
      update socios_solisoc_datos_generales1 g
      set g.sing_estado_soli = 1
      where g.codigo_socio = Pn_CodigoSocio
      and g.sing_estado_soli =2
      and g.codigo_socio in 
      (select cp.codigo_socio from capta_cuentas_socios  cp
       where cp.codigo_socio = g.codigo_socio 
       and cp.codigo_estado in (1,3) 
      );
    exception when others then
      Pv_Error:= 'Error al momento de actualizar la informacion Socio: ' || Pn_CodigoSocio || ' ' || sqlerrm;
      return; 
    end;
    
  END P_ASIGNA_CUENTA_SOCIOS_RECAUDACION;

  ---nuevo 3/04/2024
  --=========================================================================
  --=========================================================================
  PROCEDURE P_ASIGNA_CUENTA_CESANTIA(Pv_Error            out varchar2)
  IS
    Ln_Secuencia            Number;
    ln_cuenta               Number;
  BEGIN
    FOR C IN (
          select tab3.*,(select cuen_numero_cuenta from capta_cuentas_socios where codigo_socio=tab3.codigo_socio and codigo_producto=7 and codigo_estado<>2) cuenta_cesantia  
          from ( 
             select cuen_numero_cuenta, sum(movi_total_transa) total, codigo_socio, max(cuen_cedula_bene) cuen_cedula_bene, max(cuen_nombre) cuen_nombre
              from (
                  select * from (
                  select t.*, cs.codigo_socio, cs.cuen_cedula_bene, cs.cuen_nombre from capta_transacciones_tn t
                  inner join capta_cuentas_socios cs on cs.cuen_numero_cuenta=t.cuen_numero_cuenta and t.codigo_producto=cs.codigo_producto 
                  where trunc(movi_fecha_transa)>=to_date('29/02/2024') 
                  --cuen_numero_cuenta=91 and codigo_producto=2 
                  and movi_observac like 'TRANSF CESANTIA #:%A CTA CERTIF. #:%Socio:%' --order by movi_fecha_sistema 
                  and t.codigo_producto=2 or (movi_numero_comprob in  ('Rep.#: 1241','Rep.#: 1262')) --472
                  ) tab where codigo_producto=2
              ) tab2 group by codigo_socio,cuen_numero_cuenta
          ) tab3
    ) LOOP
        --CREA LA CUENTA
               coopcrea.PK_ASIGNACION_CUENTAS.P_ASIGNA_CUENTA(1, --Pn_Codigo_Empresa => :Pn_Codigo_Empresa,
                                                 1, --Pn_Codigo_moneda => :Pn_Codigo_moneda,
                                                 1,--Pn_Cod_Act_Finan => :Pn_Cod_Act_Finan,
                                                 1,--Pn_Codigo_Tipo_Cli => :Pn_Codigo_Tipo_Cli,
                                                 7, --Pn_Codigo_Producto => :Pn_Codigo_Producto,
                                                 c.codigo_socio, -- Pn_CodigoSocio => :Pn_CodigoSocio,
                                                 0, --Pn_CuenNumeroCuenta => :Pn_CuenNumeroCuenta,
                                                 'CESANTIA', --Pv_SinonimoCuen => :Pv_SinonimoCuen,
                                                 c.cuen_cedula_bene, --Pv_IdentificaCuen => :Pv_IdentificaCuen,
                                                 c.cuen_nombre, -- Pv_BeneficiarioCuen => :Pv_BeneficiarioCuen,
                                                 3, --Pn_Tipo_firm_codigo => :Pn_Tipo_firm_codigo,
                                                 3, --Pn_Codigo_Usuario => :Pn_Codigo_Usuario,
                                                 'SERVER', --Pv_Host => :Pv_Host,
                                                 'NEW', --Pv_Ejecutar => :Pv_Ejecutar,
                                                 'PR', --Pv_Tipo_cuenta => :Pv_Tipo_cuenta,
                                                 NULL, --Pv_Cod_menor_edad => :Pv_Cod_menor_edad,
                                                 1, --Pn_codigo_agencia => :Pn_codigo_agencia,
                                                 Pv_Error, -- => :Pv_Error,
                                                 'Creacion automatica', --Pv_observaciones => :Pv_observaciones,
                                                 'T'
                                                 );
                                                 --pv_canal => :pv_canal);
               IF Pv_Error IS NOT NULL THEN
                  pv_error:='Error al crear cuenta del socio: ' || c.codigo_socio || ' Err: ' || Pv_Error;
                  return; 
               end if;                                  
    END LOOP;  
  EXCEPTION WHEN OTHERS THEN 
    pv_error:=sqlerrm;  
  END P_ASIGNA_CUENTA_CESANTIA;  
end PK_ASIGNACION_CUENTAS;
/
