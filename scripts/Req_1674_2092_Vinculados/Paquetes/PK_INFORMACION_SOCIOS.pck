CREATE OR REPLACE PACKAGE PK_INFORMACION_SOCIOS AS
   TYPE ref_cursor IS REF CURSOR;

/*PROCEDURE P_RECUPERA_SOCIOS (Pn_CodigoSocio           in number,
                             Pn_CodigoEmpresa         in number,
                             C_BUSCA_CLIENTES         out ref_cursor,
                             C_BUSCA_CERT_VOTACION    out ref_cursor,
                             C_BUSCA_VINCULADOS       out ref_cursor,
                             C_BUSCA_CELULAR          out ref_cursor,
                             C_BUSCA_CARGAS_FAM       out ref_cursor,
                             C_BUSCA_DIRECCIONES      out ref_cursor,
                             C_BUSCA_ACTIVIDADES_PRIN out ref_cursor,
                             C_BUSCA_ACTIVIDADES_SECU out ref_cursor,
                             C_BUSCA_RED_RELACIONES   out ref_cursor,
                             C_BUSCA_REF_BANCARIAS    out ref_cursor,
                             C_BUSCA_REF_PERSONALES   out ref_cursor,
                             C_BUSCA_REF_COMERCIALES  out ref_cursor,
                             C_BUSCA_DAT_CONY_CLI     out ref_cursor,
                             C_BUSCA_DIR_CONY_CLI     out ref_cursor,
                             C_BUSCA_SOCIOS_VINCULA   out ref_cursor);*/
/*
PROCEDURE P_RECUPERA_SOCIOS (Pn_CodigoSocio           in number,
                             Pn_CodigoEmpresa         in number,
                             C_BUSCA_CLIENTES         out ref_cursor,
                             C_BUSCA_CERT_VOTACION    out ref_cursor,
                             C_BUSCA_VINCULADOS       out ref_cursor,
                             C_BUSCA_CELULAR          out ref_cursor,
                             C_BUSCA_CARGAS_FAM       out ref_cursor,
                             C_BUSCA_DIRECCIONES      out ref_cursor,
                             C_BUSCA_ACTIVIDADES_PRIN out ref_cursor,
                             C_BUSCA_ACTIVIDADES_SECU out ref_cursor,
                             C_BUSCA_RED_RELACIONES   out ref_cursor,
                             C_BUSCA_REF_BANCARIAS    out ref_cursor,
                             C_BUSCA_REF_PERSONALES   out ref_cursor,
                             C_BUSCA_REF_COMERCIALES  out ref_cursor,
                             C_BUSCA_DAT_CONY_CLI     out ref_cursor,
                             C_BUSCA_DIR_CONY_CLI     out ref_cursor,
                             C_BUSCA_SOCIOS_VINCULA   out ref_cursor,
                             C_BUSCA_SOC_BENEFICIARIOS out ref_cursor,
                             C_BUSCA_RELACION_EXT      out ref_cursor,
                             Pv_Mensajeria        OUT VARCHAR2);
                             */
  
  PROCEDURE P_RECUPERA_SOCIOS (Pn_CodigoSocio in number,
 Pn_CodigoEmpresa in number,
 C_BUSCA_CLIENTES out ref_cursor,
 C_BUSCA_CERT_VOTACION out ref_cursor,
 C_BUSCA_VINCULADOS out ref_cursor,
 C_BUSCA_CELULAR out ref_cursor,
 C_BUSCA_CARGAS_FAM out ref_cursor,
 C_BUSCA_DIRECCIONES out ref_cursor,
 C_BUSCA_ACTIVIDADES_PRIN out ref_cursor,
 C_BUSCA_ACTIVIDADES_SECU out ref_cursor,
 C_BUSCA_RED_RELACIONES out ref_cursor,
 C_BUSCA_REF_BANCARIAS out ref_cursor,
 C_BUSCA_REF_PERSONALES out ref_cursor,
 C_BUSCA_REF_COMERCIALES out ref_cursor,
 C_BUSCA_DAT_CONY_CLI out ref_cursor,
 C_BUSCA_DIR_CONY_CLI out ref_cursor,
 C_BUSCA_SOCIOS_VINCULA out ref_cursor,
 C_BUSCA_SOC_BENEFICIARIOS out ref_cursor,
 C_BUSCA_RELACION_EXT out ref_cursor,
 Pv_Mensajeria OUT VARCHAR2);

PROCEDURE P_RECUPERA_SOCIOS_GARANTES (Pn_Codigo_Socio in number,
                            Pv_Id_Garante in varchar,
                            Pn_Codigo_Empresa in number,
                            C_GARANTES_DATOS out ref_cursor,
                            C_GARANTES_DIRECCIONES out ref_cursor,
                            C_GARANTES_BIENES out ref_cursor,
                            C_GARANTES_ACTIV_PRINCIPALES out ref_cursor,
                            C_GARANTES_ACTIV_SECUNDARIAS out ref_cursor,
                            C_GARANTES_CONY_DATOS out ref_cursor,
                            C_CONY_GARANTES_DIRECCION out ref_cursor
                            )  ;
PROCEDURE P_RECUPERA_GAR_FIDUCIARIAS (Pn_CodigoSocio in number,
                            Pv_Numero_Credito in varchar,
                            Pn_Codigo_Empresa in number,
                            C_GARANTIAS_FIDUCIARIAS out ref_cursor
                            );

PROCEDURE P_TIPOS_IDENTIFICA (C_TIPOS_IDENTIFICA out ref_cursor);
PROCEDURE P_ESTADO_CIVIL (C_ESTADO_CIVIL out ref_cursor);
PROCEDURE P_GENERO (C_GENERO out ref_cursor);
PROCEDURE P_PROFESIONES (C_PROFESIONES out ref_cursor);
PROCEDURE P_INSTRUCCIONES (C_INSTRUCCIONES out ref_cursor);
PROCEDURE P_TIPO_PERSONA (C_TIPOPERSONA out ref_cursor);
PROCEDURE P_OFICIAL_CUENTA (C_OFICIAL_CUENTA out ref_cursor);
PROCEDURE P_PARENTESCO (C_PARENTESCO out ref_cursor);
PROCEDURE P_TIPO_RELACION (C_TIPO_RELACION out ref_cursor);
PROCEDURE P_CALIFICA_RELACION (C_CALIFICA_RELACION out ref_cursor);
PROCEDURE P_TIPOS_RESIDENCIA (C_TIPOS_RESIDENCIA out ref_cursor);
PROCEDURE P_TIPO_TIEMPO (C_TIPO_TIEMPO out ref_cursor);
PROCEDURE P_SECTORES(Pv_Filtro          in varchar2,
                     C_SECTOR           out ref_cursor);
PROCEDURE P_SECTOR (C_SECTOR out ref_cursor);
PROCEDURE P_SUBSECTOR (PN_CODIGO_SECTOR IN VARCHAR2, C_SUBSECTOR out ref_cursor);
PROCEDURE P_INDUSTRIA (PN_CODIGO_SECTOR IN VARCHAR2,PN_CODIGO_SUBSECTOR IN VARCHAR2, C_INDUSTRIA out ref_cursor);
PROCEDURE P_TIPO_RESIDENCIA (C_TIPO_RESIDENCIA out ref_cursor);
PROCEDURE P_RED_RELACION (C_RED_RELACION out ref_cursor);
PROCEDURE P_CATEGORIA_OCUPA (C_CATEGORIA_OCUPA OUT REF_CURSOR);
/*PROCEDURE P_DATOS_TELEFONO_SOCIO (Pn_CodigoSocio           in number,
                                  C_DATOS_SOCIO            OUT REF_CURSOR);*/

PROCEDURE P_CREA_CUENTAS_AUTO(Pn_CodigoSocio           in number,
                              Pn_Codigo_Empresa        in number,
                              Pn_Codigo_Usuario        in number,
                              Pv_Host                  in varchar2,
                              Pn_codigo_agencia        in number, 
                              Pv_canal                 in varchar2,
                              Pv_Error                 out varchar2);

PROCEDURE P_RECUPERA_TELEFONOS (Pn_CodigoSocio           in number,
                                Pv_ip_maquina            in varchar2,
                                Pn_CodigoSucursal        in number,
                                Pn_CodigoEmpresa         in number,
                                Pv_Num_Extension         out varchar2,
                                C_TELEFONOS              out ref_cursor,
                                PV_ERROR                 OUT VARCHAR2);

PROCEDURE P_TIPOS_RELACION_COOP (C_TIPOS_VINCULACION out ref_cursor);

PROCEDURE P_INGRESO_SOCIOS_NO_ACEPTADOS (Pv_NumID           in varchar2,
                                         Pv_Apellidos       in varchar2,
                                         Pv_Nombres         in varchar2,
                                         pv_Observaciones   in varchar2,
                                         Pn_CodigoSucursal  in number,
                                         Pn_CodigoUsuario   in number,
                                         Pd_Fecha           in date,
                                         pv_telefono        in varchar,
                                         pb_foto            in blob,
                                         pv_nomb_empresa    in varchar2,
                                         pv_accion          in varchar2,
                                         pv_error           out varchar2);
                                         
PROCEDURE P_LISTA_TRANSACC_GESTIONES  (pv_tipo_busqueda      in varchar2,
                                       pv_filtro             in varchar2,
                                       pd_fecha_inicial      in date,
                                       pd_fecha_final        in date,
                                       pv_error              out varchar2,
                                       C_TRANSACC_GESTION    out ref_cursor);                                         

PROCEDURE P_LISTA_SOCIOS_NO_ACEPTADOS (pv_tipo_busqueda      in varchar2,
                                       pv_filtro             in varchar2,
                                       pd_fecha_inicial      in date,
                                       pd_fecha_final        in date,
                                       pv_error              out varchar2,
                                       C_SOCIOS_NO_ACEPTADOS out ref_cursor);

PROCEDURE P_CONSUL_SOCIOS_APROB_CONSEJO (Pd_Fecha_Ini        in date,
                                         Pd_Fecha_Fin        in date,
                                         Pv_opcion           in varchar2, --GRABAR, ELIMINAR
                                         Pv_Error            out varchar2,
                                         C_CONSULTA          out ref_cursor);

PROCEDURE P_GRABA_APROB_CONSEJO (Pn_CodigoSocio      in number,
                                 Pd_Fecha_Aprob      in date,
                                 Pv_Num_Acta         in varchar2,
                                 Pn_CodUsuario       in number,
                                 Pn_Empresa          in number,
                                 Pv_opcion           in varchar2,
                                 Pv_Error            out varchar2);

  --===================================================================
  --GRABA FLUJO CAJA
  --===================================================================
  PROCEDURE P_GRABA_INF_FINANCIERA_SOCIO (Pn_Codigo_Empresa               in number,
                                          Pn_Codigo_Moneda                in number,
                                          Pn_Codigo_Socio                 in number,
                                          Pn_Monto_Endeudamiento          in number,
                                          Pn_Cuota_Paga                   in number,
                                          Pv_CodActNegocio                in varchar2,
                                          Pv_Tamano_Negocio               in varchar2,
                                          Pn_Codigo_Tipo_Negocio          in number,
                                          Pn_Ingresos_Ventas_Contado      in number,
                                          Pn_Recuperacion_Ctas_Cobrar     in number,
                                          Pn_Compras_Costos_ventas        in number,
                                          Pn_Mano_Obra_directa            in number,
                                          Pn_Gastos_Empresa               in number,
                                          Pn_Deuda_Financiera_Negocio     in number,
                                          Pv_Tipo_Nivel                   in varchar2,
                                          Pv_Nombre_negocio               in varchar2,
                                          Pv_cargo_negocio                in varchar2,
                                          Pv_fechaing_negocio             in varchar2,
                                          Pn_ingreso_negocio              in number,
                                          Pv_actividad_negocio            in varchar2,
                                          Pv_direccion_negocio            in varchar2,
                                          Pv_telefono_negocio             in varchar2);


  --===================================================================
  --===================================================================
  --GRABA INFORMACION FINANCIERA
  --===================================================================


  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_INGRESOS_SOCIOS ( Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Moneda     in number,
                                      Pn_Codigo_Socio      in number,
                                      Pv_Cue_Codigo        in varchar2,
                                      Pv_Cue_Descripcion   in varchar2,
                                      Pn_Valor             in number,
                                      Pv_Observacion       in varchar2,
                                      Pv_Primera_vez       in varchar2);
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_EGRESOS_SOCIOS (  Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Moneda     in number,
                                      Pn_Codigo_Socio      in number,
                                      Pv_Cue_Codigo        in varchar2,
                                      Pv_Cue_Descripcion   in varchar2,
                                      Pn_Valor             in number,
                                      Pv_Observacion       in varchar2,
                                      Pv_Primera_vez       in varchar2);

  --===================================================================
  --===================================================================
  --GRABA INFORMACION FINANCIERA
  --===================================================================
  PROCEDURE P_GRABA_ACTIVOS_SOCIOS (  Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Moneda     in number,
                                      Pn_Codigo_Socio      in number,
                                      Pv_Cue_Codigo        in varchar2,
                                      Pv_Cue_Descripcion   in varchar2,
                                      Pn_Valor             in number,
                                      Pv_Observacion       in varchar2,
                                      Pv_Primera_vez       in varchar2);
  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_PASIVOS_SOCIOS (  Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Moneda     in number,
                                      Pn_Codigo_Socio      in number,
                                      Pv_Cue_Codigo        in varchar2,
                                      Pv_Cue_Descripcion   in varchar2,
                                      Pn_Valor             in number,
                                      Pv_Observacion       in varchar2,
                                      Pv_Primera_vez       in varchar2);

  --===================================================================
  --===================================================================

  PROCEDURE P_INFORMACION_FINAN_CAJA( Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Socio      in number,
                                      Pn_activos           out number,
                                      Pn_pasivos           out number,
                                      Pn_patrimonio        out number,
                                      Pn_ingresos          out number,
                                      Pn_egresos           out number,
                                      C_SOCIOS_ACTIVOS     OUT ref_cursor,
                                      C_SOCIOS_PASIVOS     OUT ref_cursor,
                                      C_SOCIOS_INGRESOS    OUT ref_cursor,
                                      C_SOCIOS_EGRESOS     OUT ref_cursor,
                                      C_INFO_FINAN_SOCIO   OUT ref_cursor,
                                      Pv_Error             out varchar2);


  /*PROCEDURE P_RECUP_INFO_REPRESENTANTE(Pv_mcli_numero_id   in varchar2,
                                       C_CONSULTA          out ref_cursor,
                                       C_DATOS_REF_PERS    out ref_cursor,
                                       PV_ERROR            OUT VARCHAR2);*/

  PROCEDURE P_LST_GESTIONES_POS_SOC(pv_num_identificacion   in varchar2,
                                       C_CONSULTA          out ref_cursor,
                                       PN_NUM_GESTION      out number,
                                       PV_ERROR            OUT VARCHAR2); 

PROCEDURE P_GRABA_GESTIONES_POS_SOC( pn_num_gestion          in number,                                     
                                     pv_num_identificacion   in varchar2,
                                     pd_fecha_gestion        in date,
                                     pv_tipo_gestion         in varchar2,
                                     pv_tipo_operacion       in varchar2,
                                     pv_observacion          in varchar2,
                                     pn_codigo_sucursal      in number,
                                     pn_codigo_usuario       in number,
                                     pv_estado               in varchar2,
                                     pd_fecha_tentativa      in date,
                                     pn_capital              in number,
                                     pn_tasa                 in number,
                                     pn_plazo                in number,
                                     PV_ERROR                OUT VARCHAR2);   

  PROCEDURE P_VERIFICA_POSIBLE_SOC( pv_num_identificacion   in varchar2,
                                       PV_EXISTE            out varchar2,
                                       PV_MENSAJE           out varchar2,
                                       PV_ERROR                OUT VARCHAR2); 
  ---
  PROCEDURE P_DATOS_CONYUGE( pv_num_identificacion   in varchar2,
                             C_CONSULTA              out ref_cursor,
                             C_BUSCA_DIRECCIONES     out ref_cursor,
                             PV_ERROR                OUT VARCHAR2);
----
PROCEDURE P_GRABA_TRANSAC_GESTIONES( pn_num_gestion          in number,                                     
                                     pv_num_identificacion   in varchar2,
                                     pd_fecha_gestion        in date,
                                     pv_tipo_operacion       in varchar2,
                                     pn_codigo_usuario       in number,
                                     pn_codigo_usr_reemplaza in number,
                                     pv_estado               in varchar2,
                                     PV_ERROR                OUT VARCHAR2);
                                     
-----

PROCEDURE P_TIPOS_TELEFONIA_CELULAR (C_TIPOS_TELEFONIA_CELULAR out ref_cursor);

--======================================================================
--======================================================================
  PROCEDURE P_GUARDA_AUDI_ACT_INFO(pv_accion             in varchar2,
                                   pn_codigo_socio       in number,
                                   pn_codigo_empresa     in number,
                                   pn_codigo_sucursal    in number,
                                   pn_codigo_agencia     in number,
                                   pn_codigo_usuario     in number,
                                   pv_nombre_maquina     in varchar2,
                                   pv_campo_modificado   in varchar2,
                                   pv_datos_campo_ant    in varchar2,  
                                   pn_secuencia          in number,   
                                   pv_imprime            in varchar2,
                                   PV_ERROR              OUT VARCHAR2);
                                  
--======================================================================
--======================================================================                                 
                                  
PROCEDURE P_ACTUALIZACION_DIRECCION(pn_codigo_socio       in varchar2,
						   pv_accion       in varchar2,
  							C_DATOS      out ref_cursor,
                            pv_error     out  varchar2);
							
  --===========================================================================
  --===========================================================================
  PROCEDURE P_CONSULTA_POSIBLE_SOCIOS(pv_tipo_busqueda      in varchar2,
                                      pv_filtro             in varchar2,
                                      pd_fecha_inicial      in date,
                                      pd_fecha_final        in date,
                                      pv_codigo_rol         in varchar2,
                                      pn_codigo_usuario     in number,
                                      pn_codigo_sucursal    in number,
                                      pv_error              out varchar2,
                                      C_POSIBLES_SOCIOS     out ref_cursor);
                                     
  --===========================================================================
  --===========================================================================
  PROCEDURE P_CONSULTA_SOCIO_MAYOR_MENOR(pv_tipo_busqueda      in varchar2,
                                         pv_todas_suc          in varchar2,
                                         pn_codigo_sucursal    in number,
                                         pd_fecha_inicial      in date,
                                         pd_fecha_final        in date,
                                         pv_error              out varchar2,
                                         C_LISTA_SOCIOS     out ref_cursor);
  --======================================================================
  --======================================================================
  PROCEDURE P_GUARDAR_DOCU_ACT_INFO_SOCIOS(pv_accion             in varchar2,
                                           pn_codigo_socio       in number,
                                           pn_codigo_documento   in number,
                                           pv_codigo_opcion      in varchar2,
                                           pc_documento          in clob,
                                           pn_codigo_firma       in number,
                                           pn_codigo_empresa     in number,
                                           pn_codigo_agencia     in number,
                                           pn_codigo_sucursal    in number,
                                           pn_codigo_usuario     in number,
                                           pv_codigo_maquina     in varchar,
                                           pv_nomfirma           in varchar2,
                                           pv_pass               in varchar2,
                                           PV_ERROR              OUT VARCHAR2);
    
  --======================================================================
  --======================================================================
  
PROCEDURE P_ASIGNA_SERVICIOS_EXTERNOS (Pn_CodigoSocio           in number,
                                       ln_cuen_numero_cuenta    in number,
                                       lv_mensaje               out varchar2,
                                       pv_error                 out varchar2--,
                                      );                                                                                                        
END PK_INFORMACION_SOCIOS;
/
create or replace package body PK_INFORMACION_SOCIOS AS

/*PROCEDURE P_RECUPERA_SOCIOS (Pn_CodigoSocio           in number,
                             Pn_CodigoEmpresa         in number,
                             C_BUSCA_CLIENTES         out ref_cursor,
                             C_BUSCA_CERT_VOTACION    out ref_cursor,
                             C_BUSCA_VINCULADOS       out ref_cursor,
                             C_BUSCA_CELULAR          out ref_cursor,
                             C_BUSCA_CARGAS_FAM       out ref_cursor,
                             C_BUSCA_DIRECCIONES      out ref_cursor,
                             C_BUSCA_ACTIVIDADES_PRIN out ref_cursor,
                             C_BUSCA_ACTIVIDADES_SECU out ref_cursor,
                             C_BUSCA_RED_RELACIONES   out ref_cursor,
                             C_BUSCA_REF_BANCARIAS    out ref_cursor,
                             C_BUSCA_REF_PERSONALES   out ref_cursor,
                             C_BUSCA_REF_COMERCIALES  out ref_cursor,
                             C_BUSCA_DAT_CONY_CLI     out ref_cursor,
                             C_BUSCA_DIR_CONY_CLI     out ref_cursor,
                             C_BUSCA_SOCIOS_VINCULA   out ref_cursor)
IS

BEGIN
      OPEN C_BUSCA_CLIENTES FOR
        select codigo_socio, sing_numsoli, codigo_estado_soli,
        case when codigo_estado_soli=1 then 'Normal' when codigo_estado_soli=2 then 'Eliminado' else 'No Definido' end Nombre_estado_soli,
        codigo_identificacion,(SELECT DESCRIPCION FROM CONF_TIPOS_IDEN_T4 WHERE CODIGO=SOCIOS.CODIGO_IDENTIFICACION) NOMBRE_IDENTIFICACION,
        mcli_numero_id, mcli_apellido_mat, mcli_apellido_pat, mcli_nombres,
        codigo_estado_civil,
        (case when codigo_estado_civil=1 then 'CASADO(A)'
        when codigo_estado_civil=2 then 'SOLTERO(A)'
        when codigo_estado_civil=3 then 'DIVORCIADO(A)'
        when codigo_estado_civil=4 then 'VIUDO(A)'
        when codigo_estado_civil=5 then 'UNION LIBRE' ELSE 'NO DEFINIDO' END) NOMBRE_ESTADO_CIVIL,
        mcli_sexo,case when mcli_sexo='M' THEN 'MASCULINO' when mcli_sexo='F' then 'FEMENINO' else 'NO DEFINIDO' END NOMBRE_SEXO,
        codigo_profesion, (select descripcion from socios_profesiones where codigo_profesion=socios.codigo_profesion) NOMBRE_PROFESION,
        mcli_lugnaci, (SELECT TRIM(PAIS)||'/'||TRIM(PROVINCIA)||'/'||TRIM(PARROQUIA)||'/'||TRIM(COMUNIDAD) FROM LUGARES WHERE LPAD(CODIGO_PAIS,2,'0') || LPAD(CODIGO_PROVINCIA,2,'0') || LPAD(CODIGO_CIUDAD,2,'0')
        || LPAD(CODIGO_PARROQUIA,2,'0') || LPAD(CODIGO_COMUNIDAD,2,'0') LIKE trim(socios.mcli_lugnaci)||'%' AND ROWNUM=1) NOMBRE_LUGNACI,
        mcli_fecnaci,
        codigo_instruccion, (select descripcion from socios_instrucciones where codigo_instruccion=socios.codigo_instruccion) NOMBRE_INSTRUCCION,
        codigo_agencia, (select descripcion from sifv_agencias where codigo_sucursal=socios.codigo_sucursal and codigo_agencia=socios.codigo_agencia) nombre_agencia,
        sing_tipopersona, (SELECT DESCRIPCION FROM SOCIOS_TIPOS_PERSONAS WHERE SING_TIPOPERSONA=SOCIOS.SING_TIPOPERSONA) NOMBRE_TIPOPERSONA,
        mcli_razon_social, mcli_cargas_fami, mcli_observac,
        mcli_apellido_repres1, mcli_nombre_repres1, mcli_apellido_repres2, mcli_nombre_repres2, mcli_fecha_hora_sis,
        codigo_usuario, codigo_sucursal,
        (select descripcion  from sifv_sucursales where codigo_sucursal=socios.codigo_sucursal) NOMBRE_SUCURSAL,
        codigo_empresa, mcli_contrasena, mcli_flag, mcli_nucleo_familiar, codigo_clase_persona,
        observacion_profesion, apoderado, aponumid, aponom, codigo_anterior_migra, email, num_servicio_basico, desc_servicio_basico,
        habilidades_especiales, fecha_constitucion, codigo_oficial_credito,
        (SELECT USU_APELLIDOS||' '||USU_NOMBRES FROM SIFV_USUARIOS_SISTEMA WHERE CODIGO_USUARIO=SOCIOS.CODIGO_OFICIAL_CREDITO) NOMBRE_OFICIAL,
        sueldo_promedio_mensual, bono_gobierno
        from socios
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;


      OPEN C_BUSCA_CERT_VOTACION FOR
        select
               to_char(nvl(NUM_CERTIFICADO,0)) NUM_CERTIFICADO,
               to_char(nvl(FECHA_CERT,'01/01/2013'),'dd/mm/yyyy') FECHA_CERT,
               OBSERVA_CERT
        from  socios_cert_votacion
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;

      OPEN C_BUSCA_VINCULADOS FOR
        select CODIGO_SOCIO_V,COD_PARENTESCO,
              OBSERVACION
        from  socios_vinculados
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;

      OPEN C_BUSCA_CELULAR FOR
        select
               nvl(NUMERO,0) numero,nvl(COMPANIA,'.') COMPANIA,
               OBSERVACIONES
        from  SOCIOS_NUMEROS_CEL
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;

      OPEN C_BUSCA_CARGAS_FAM FOR
         SELECT to_char(CODIGO_PARENTESCO) CODIGO_PARENTESCO,
         (select descripcion from socios_parentesco WHERE codigo_parentesco=scf.codigo_parentesco) nombre_parentesco,
         TO_CHAR(NVL(FECHA_NACIMIENTO,'01/01/1900'),'DD/MM/YYYY') FECHA_NACIMIENTO,
         case when GENERO='M' THEN 'MASCULINO' when GENERO='F' then 'FEMENINO' else 'NO DEFINIDO' END GENERO,
         NOMBRES,
         ESCOLARIDAD,
         (select descripcion from socios_instrucciones where codigo_instruccion=SCF.ESCOLARIDAD) NOMBRE_ESCOLARIDAD,
         NOMBRE_ESTAB_EDU,
         OBSER
         from  socios_cargas_familiares scf
         where codigo_socio   = Pn_CodigoSocio
         and   codigo_empresa = Pn_CodigoEmpresa;

      OPEN C_BUSCA_DIRECCIONES FOR
        select codigo_empresa, codigo_socio, mcli_lugar_dir,
        (SELECT TRIM(PAIS)||'/'||TRIM(PROVINCIA)||'/'||TRIM(PARROQUIA)||'/'||TRIM(COMUNIDAD) FROM LUGARES WHERE LPAD(CODIGO_PAIS,2,'0') || LPAD(CODIGO_PROVINCIA,2,'0') || LPAD(CODIGO_CIUDAD,2,'0')
        || LPAD(CODIGO_PARROQUIA,2,'0') || LPAD(CODIGO_COMUNIDAD,2,'0') LIKE trim(SD.MCLI_LUGAR_DIR)||'%' AND ROWNUM=1) NOMBRE_LUGAR_DIR,
        mcli_calle_prin, mcli_calle_secu, mcli_numerocasa,
        mcli_sector, mcli_telefonos, codigo_residencia,
        case when trim(codigo_residencia)='P' then  'Propia'
        when trim(codigo_residencia)='A' then  'Alquilada'
        when trim(codigo_residencia)='F' then  'Familiares'
        when trim(codigo_residencia)='O' then  'Otros'
        end Nombre_residencia,
        fecha_ingreso, tiempo_residencia,tipo_tiempo,
        case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
        when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
        when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
        when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end  nomtipo_tiempo,
        mcli_telefono_celular, tipo_sector, num_registro, mcli_barrio, mcli_lat, mcli_long, marginal
        FROM SOCIOS_DIRECCIONES SD
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_ACTIVIDADES_PRIN FOR
        select codigo_empresa, codigo_socio, tiempo_act_principal,
        codigo_sector,
        (select descripcion from  CONF_ACTIV_ECO_SOCIO where nivel =1 and codigo=st.codigo_sector) nombre_sector,
        direccion,
        telefono, cargo, fecha_ingreso, razon_social, tipo_tiempo,
                case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
                when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
                when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
                when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end  nomtipo_tiempo,
                observaciones, num_registro,
        codigo_subsector,
        (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO  where nivel =2 and substr(codigo,1,3) = st.codigo_sector
         and codigo= st.codigo_subsector) nombre_subsector
        ,codigo_industria_nivel1,
        (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3
        and substr(codigo,1,3) = st.codigo_sector
        And substr(codigo,1,6)=st.codigo_subsector
        and  codigo=st.CODIGO_INDUSTRIA_NIVEL1) nombre_industria_nivel1
        from socios_trabajo_principal st
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa
        and   rownum = 1;

      OPEN C_BUSCA_ACTIVIDADES_SECU FOR
        select codigo_empresa, codigo_socio, tiempo_act_sec,
        codigo_sector,
        (select descripcion from  CONF_ACTIV_ECO_SOCIO where nivel =1 and codigo=st.codigo_sector) nombre_sector,
        direccion, telefono, cargo, razon_social, tipo_tiempo,
                case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
                when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
                when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
                when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end nomtipo_tiempo,
        observaciones, fecha_ingreso, num_registro,
        codigo_subsector,
        (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO  where nivel =2 and substr(codigo,1,3) = st.codigo_sector
         and codigo= st.codigo_subsector) nombre_subsector,
         CODIGO_INDUSTRIA_NIVEL1,
        (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3
        and substr(codigo,1,3) = st.codigo_sector
        And substr(codigo,1,6)=st.codigo_subsector
        and  codigo=st.CODIGO_INDUSTRIA_NIVEL1) nombre_industria_nivel1
        from socios_trabajo_secundario st
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_RED_RELACIONES FOR
        select codigo_empresa, codigo_socio, mcli_fami_o_socio, mcli_parentesco,
        mcli_direc_fami, mcli_telef_fami, socio_si_no,
        case when socio_si_no='S' then 'Si' else 'No' end nom_socio_si_no,
        tipo_relacion,
        case when tipo_relacion='F' THEN 'Fuerte' else 'Debil' end nom_tipo_relacion,
        conocido_por,
        calificacion,
        case when calificacion = 'MC' then 'Muy Confiable'
        when calificacion = 'C' then 'Confiable'
        when calificacion = 'P' then 'Poco Confiable'
        when calificacion = 'O' then 'No Definido'
        else 'No Definido' end nom_calificacion,
        num_registro
        FROM  SOCIOS_RED_RELACIONES_SOCIO
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_REF_BANCARIAS FOR
        select codigo_socio, refb_tipo_cta, refb_num_cta, refb_nom_inst, refb_cifras,
        refb_observac, codigo_empresa, num_registro
        from socios_referencias_bancarias
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_REF_PERSONALES FOR
        select codigo_socio, rper_nombre, rper_direccion, rper_telefono, codigo_empresa, num_registro
        FROM  SOCIOS_REFERENCIAS_PERSONALES
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_REF_COMERCIALES FOR
        select codigo_socio, reco_estableci, reco_deuda, reco_plazo,
        reco_per_plazo,
        case when substr(reco_per_plazo,1,1)='D' then 'Dia(s)'
        when substr(reco_per_plazo,1,1)='M' then 'Mes(es)'
        when substr(reco_per_plazo,1,1)='A' then 'A?o(s)'
        when substr(reco_per_plazo,1,1)='N' then 'No reportado' else 'No reportado' end nombre_per_plazo,
        reco_telefono, codigo_empresa, num_registro
        from socios_referencias_comerciales
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_DAT_CONY_CLI FOR
        select codigo_socio, codigo_empresa, mcli_sexo,
        case when mcli_sexo='M' THEN 'MASCULINO' when mcli_sexo='F' then 'FEMENINO' else 'NO DEFINIDO' END NOMBRE_SEXO,
        codigo_profesion, (select descripcion from socios_profesiones where codigo_profesion=sc.codigo_profesion) NOMBRE_PROFESION,
        codigo_ocupacion,
        (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3
        and substr(codigo,1,3) = sc.codigo_destino
        And substr(codigo,1,6)=sc.codigo_destino_det
        and  codigo=sc.codigo_ocupacion) nombre_ocupacion,
        codigo_instruccion,
        (select descripcion from socios_instrucciones where codigo_instruccion=sc.codigo_instruccion) NOMBRE_INSTRUCCION,
        mcli_lugnaci,
        (SELECT TRIM(PAIS)||'/'||TRIM(PROVINCIA)||'/'||TRIM(PARROQUIA)||'/'||TRIM(COMUNIDAD) FROM LUGARES WHERE LPAD(CODIGO_PAIS,2,'0') || LPAD(CODIGO_PROVINCIA,2,'0') || LPAD(CODIGO_CIUDAD,2,'0')
        || LPAD(CODIGO_PARROQUIA,2,'0') || LPAD(CODIGO_COMUNIDAD,2,'0') LIKE trim(sc.mcli_lugnaci)||'%' AND ROWNUM=1) NOMBRE_LUGNACI,
        mcli_fecnaci, codigo_identificacion,
        (SELECT DESCRIPCION FROM CONF_TIPOS_IDEN_T4 WHERE CODIGO=SC.CODIGO_IDENTIFICACION) NOMBRE_IDENTIFICACION,
        codigo_numero_id, mcli_nombres, mcli_apellidos,
        ingresos_conyuge, lugtracon, num_registro, codigo_destino codigo_sector_activ_eco,
        (select descripcion from  CONF_ACTIV_ECO_SOCIO where nivel =1 and codigo=sc.codigo_destino) nombre_sector_activ_eco,
        codigo_destino_det codigo_det_activ_eco,
        (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO  where nivel =2 and substr(codigo,1,3) = sc.codigo_destino
        and codigo= codigo_destino_det) nombre_det_activ_eco
        from socios_datos_conyuges sc
        WHERE SC.CODIGO_SOCIO   = Pn_CodigoSocio
        AND   SC.CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_DIR_CONY_CLI FOR
        SELECT Fecha_Ingreso,
               Mcli_Lugar_Dir,
               (SELECT TRIM(PAIS)||'/'||TRIM(PROVINCIA)||'/'||TRIM(PARROQUIA)||'/'||TRIM(COMUNIDAD) FROM LUGARES WHERE LPAD(CODIGO_PAIS,2,'0') || LPAD(CODIGO_PROVINCIA,2,'0') || LPAD(CODIGO_CIUDAD,2,'0')
               || LPAD(CODIGO_PARROQUIA,2,'0') || LPAD(CODIGO_COMUNIDAD,2,'0') LIKE trim(SDC.MCLI_LUGAR_DIR)||'%' AND ROWNUM=1) NOMBRE_LUGAR_DIR,
               Mcli_Calle_Prin,Mcli_Calle_Secu,
               Mcli_Numerocasa,Mcli_Sector,Mcli_Telefonos,Codigo_Residencia,
               case when trim(codigo_residencia)='P' then  'Propia'
               when trim(codigo_residencia)='A' then  'Alquilada'
               when trim(codigo_residencia)='F' then  'Familiares'
               when trim(codigo_residencia)='O' then  'Otros'
               end Nombre_residencia,
               Tiempo_Residencia,Tipo_Tiempo,
               case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
               when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
               when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
               when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end  nomtipo_tiempo,
               MCLI_BARRIO
        FROM SOCIOS_DIRECCIONES_CONYUGES sdc
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_SOCIOS_VINCULA for
          select sv.codigo_socio_v,socios.mcli_numero_id,socios.mcli_apellido_pat || ' ' || socios.mcli_apellido_mat||' '
          || socios.mcli_nombres nombre_socio_vincula,
          cod_parentesco,
          (select descripcion from socios_parentesco WHERE codigo_parentesco=SV.cod_parentesco) nombre_parentesco,
          observacion,(select max(mcli_telefonos) from socios_direcciones where codigo_socio=sv.codigo_socio_v) telefono ,
          sv.num_reg
          from socios_vinculados SV,SOCIOS
          where sv.codigo_socio_v=socios.codigo_socio and sv.codigo_socio=Pn_CodigoSocio
          AND sv.CODIGO_EMPRESA = Pn_CodigoEmpresa;

END P_RECUPERA_SOCIOS;*/

/*

PROCEDURE P_RECUPERA_SOCIOS (Pn_CodigoSocio           in number,
                             Pn_CodigoEmpresa         in number,
                             C_BUSCA_CLIENTES         out ref_cursor,
                             C_BUSCA_CERT_VOTACION    out ref_cursor,
                             C_BUSCA_VINCULADOS       out ref_cursor,
                             C_BUSCA_CELULAR          out ref_cursor,
                             C_BUSCA_CARGAS_FAM       out ref_cursor,
                             C_BUSCA_DIRECCIONES      out ref_cursor,
                             C_BUSCA_ACTIVIDADES_PRIN out ref_cursor,
                             C_BUSCA_ACTIVIDADES_SECU out ref_cursor,
                             C_BUSCA_RED_RELACIONES   out ref_cursor,
                             C_BUSCA_REF_BANCARIAS    out ref_cursor,
                             C_BUSCA_REF_PERSONALES   out ref_cursor,
                             C_BUSCA_REF_COMERCIALES  out ref_cursor,
                             C_BUSCA_DAT_CONY_CLI     out ref_cursor,
                             C_BUSCA_DIR_CONY_CLI     out ref_cursor,
                             C_BUSCA_SOCIOS_VINCULA   out ref_cursor,
                             C_BUSCA_SOC_BENEFICIARIOS out ref_cursor,
                             C_BUSCA_RELACION_EXT      out ref_cursor,
                             Pv_Mensajeria        OUT VARCHAR2
                             )
IS
 LV_ERROR                    VARCHAR2(2000):=NULL; 
 lv_continua                 varchar2(1):=null;
 
 lb_foto                    blob;
 lb_firma                   blob;
 ln_codigo_documento        number;
 ln_codigo_grupo            number;
  
BEGIN
     
     --obtiene foto del socio
    begin
      SELECT codigo_documento, codigo_grupo
      into ln_codigo_documento, ln_codigo_grupo
      FROM SOCIOS_RELACION_DOCUMENTOS 
      where cod_docu_fijo=1; --1=foto del socio
                    
    exception when no_data_found then 
      null;
    end;        
        
    --obtiene la foto
    begin
          select imagen
          into lb_foto
          from imagenes.DOCU_IMAGENES
          where codigo_socio=Pn_CodigoSocio
          and codigo_documento=ln_codigo_documento
          and codigo_opcion='B11_F_PAR11_CLI'
          and fecha_carga=(
          select max(fecha_carga)
          from imagenes.DOCU_IMAGENES 
          where codigo_socio=Pn_CodigoSocio
          and codigo_documento=ln_codigo_documento
          and codigo_opcion='B11_F_PAR11_CLI');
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
          select imagen
          into lb_firma
          from imagenes.DOCU_IMAGENES
          where codigo_socio=Pn_CodigoSocio
          and codigo_documento=ln_codigo_documento
          and codigo_opcion='B11_F_PAR11_CLI'
          and fecha_carga=(
          select max(fecha_carga)
          from imagenes.DOCU_IMAGENES
          where codigo_socio=Pn_CodigoSocio
          and codigo_documento=ln_codigo_documento
          and codigo_opcion='B11_F_PAR11_CLI');
    exception when no_data_found then
        null;
    when others then 
        null;
    end;  


      OPEN C_BUSCA_CLIENTES FOR
        select codigo_socio, sing_numsoli, codigo_estado_soli, 
        case when codigo_estado_soli=1 then 'Normal' when codigo_estado_soli=2 then 'Eliminado' else 'No Definido' end Nombre_estado_soli,
        codigo_identificacion,(SELECT DESCRIPCION FROM CONF_TIPOS_IDEN_T4 WHERE CODIGO=S.CODIGO_IDENTIFICACION) NOMBRE_IDENTIFICACION,
        mcli_numero_id, mcli_apellido_mat, mcli_apellido_pat, mcli_nombres, 
        codigo_estado_civil, 
        (case when codigo_estado_civil=1 then 'CASADO(A)' 
        when codigo_estado_civil=2 then 'SOLTERO(A)'
        when codigo_estado_civil=3 then 'DIVORCIADO(A)'
        when codigo_estado_civil=4 then 'VIUDO(A)'
        when codigo_estado_civil=5 then 'UNION LIBRE' ELSE 'NO DEFINIDO' END) NOMBRE_ESTADO_CIVIL,
        mcli_sexo,case when mcli_sexo='M' THEN 'MASCULINO' when mcli_sexo='F' then 'FEMENINO' else 'NO DEFINIDO' END NOMBRE_SEXO, 
        codigo_profesion, (select descripcion from socios_profesiones where codigo_profesion=S.codigo_profesion) NOMBRE_PROFESION,
        mcli_lugnaci,
        (select descripcion from(
        Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
        lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
        from v_lugares a where  codigo_pais='1'--ecuador
        union all
        Select  PAIS, TO_CHAR(codigo_pais)  codigo 
        from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
        ) where codigo = mcli_lugnaci
        and rownum=1)NOMBRE_LUGNACI,      
        mcli_fecnaci, 
        codigo_instruccion, (select descripcion from socios_instrucciones where codigo_instruccion=S.codigo_instruccion) NOMBRE_INSTRUCCION,
        codigo_agencia, (select descripcion from sifv_agencias where codigo_sucursal=S.codigo_sucursal and codigo_agencia=S.codigo_agencia) nombre_agencia,
        sing_tipopersona, (SELECT DESCRIPCION FROM SOCIOS_TIPOS_PERSONAS WHERE SING_TIPOPERSONA=S.SING_TIPOPERSONA) NOMBRE_TIPOPERSONA,
        mcli_razon_social, mcli_cargas_fami, mcli_observac, 
        mcli_apellido_repres1, mcli_nombre_repres1, mcli_apellido_repres2, mcli_nombre_repres2, mcli_fecha_hora_sis, 
        
        (case when codigo_usuario = 3 then (select max(codigo_usuario) from capta_cuentas_socios
        where codigo_socio = s.codigo_socio) else codigo_usuario end) codigo_usuario,         
         --codigo_sucursal, 
        /*(case when codigo_sucursal = 18 then 9 
             when codigo_sucursal=19 then 8
             when codigo_sucursal=20 then 1   else codigo_sucursal end) codigo_sucursal,
         --agreagado and codigo_empresa=socios.codigo_empresa
        (select descripcion  from sifv_sucursales where codigo_sucursal= (case when s.codigo_sucursal = 18 then 9 
             when s.codigo_sucursal=19 then 8 else s.codigo_sucursal end )       
         and codigo_empresa=S.codigo_empresa) NOMBRE_SUCURSAL,*/
        ---
/*
        codigo_sucursal,
        (select descripcion  from sifv_sucursales where codigo_sucursal=s.codigo_sucursal
         and codigo_empresa=S.codigo_empresa) NOMBRE_SUCURSAL,
         --agreagado and codigo_empresa=socios.codigo_empresa
        (select descripcion  from sifv_sucursales where codigo_sucursal=S.codigo_sucursal and codigo_empresa=S.codigo_empresa) NOMBRE_SUCURSAL,
        codigo_empresa, mcli_contrasena, mcli_flag, mcli_nucleo_familiar, codigo_clase_persona, 
        (select sing_tipo_edad_socio from socios_solisoc_pers_natural
         where codigo_socio = s.codigo_socio ) as sing_tipo_edad_socio,
        observacion_profesion, apoderado, aponumid, aponom, codigo_anterior_migra, 
        CASE WHEN SING_TIPOPERSONA=2 THEN NVL(EMAIL,(SELECT SING_EMAIL FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO)) 
        ELSE EMAIL END EMAIL,
        num_servicio_basico, desc_servicio_basico, 
        habilidades_especiales, 
        NVL((SELECT SING_FECHA_CONSTITUCION FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),trunc(sysdate)) fecha_constitucion,
        codigo_oficial_credito, 
        (SELECT USU_APELLIDOS||' '||USU_NOMBRES FROM SIFV_USUARIOS_SISTEMA WHERE CODIGO_USUARIO=S.CODIGO_OFICIAL_CREDITO) NOMBRE_OFICIAL,
        
        sueldo_promedio_mensual, bono_gobierno,proposito,benef_muerte,ORIGEN_INGRESO_ECON,CAUSAL_VINCULACION,FECHA_VINCULACION,MCLI_TIENE_SEGURO,
        nvl(TIPO_RELA_COOP,0) TIPO_RELA_COOP,EXPO_POLITICA, CARGO_POLITICO, VINCULO_POLITICO, NOMB_PERSONAPOL, VINCULO_PERSONAPOL,
        FECHA_DESVINCULACION, NVL(ES_FINANCIERA,'N') ES_FINANCIERA,
        nvl((SELECT GENERO_REPRES1 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') GENERO_REPRES1,
        NVL((SELECT GENERO_REPRES2 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') GENERO_REPRES2,

        NVL((SELECT SING_IDENF_REP1 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') SING_IDENF_REP1,
        --==
        case when SING_TIPOPERSONA=2 then
          NVL((SELECT SING_CEDULA_REP1 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M')
        else
          NVL((SELECT SING_CEDULA_REP1 FROM SOCIOS_SOLISOC_PERS_INFORMALES WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') end SING_CEDULA_REP1,
        --==
          
        NVL((SELECT SING_IDENF_REP2 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') SING_IDENF_REP2,
        
        --==
        case when SING_TIPOPERSONA=2 then
          NVL((SELECT SING_CEDULA_REP2 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M')
        else
          NVL((SELECT SING_CEDULA_REP2 FROM SOCIOS_SOLISOC_PERS_INFORMALES WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') end SING_CEDULA_REP2,
        --==  
        
        NVL(TO_CHAR((select fecha_aprobacion from socios_aprobacion_consejo where codigo_socio=S.codigo_socio and codigo_empresa=S.codigo_empresa),'dd/mm/yyyy'),'') fecha_aprob_consejo,
        (select numero_acta from socios_aprobacion_consejo where codigo_socio=S.codigo_socio and codigo_empresa=S.codigo_empresa) numero_acta_aprob,
        lb_foto as foto,lb_firma as firma,
        
        (select total_ponderado from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) ponderacion_fact_socio,
         
         (case when (select total_ponderado from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) between 1 and 1.5 then '#32CD32'
         
         when (select total_ponderado from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) between 1.6 and 2 then '#FFFF00'
          
         when (select total_ponderado from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) between 2.01 and 2.5 then '#FF9933'
         
         when (select total_ponderado from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) between 2.6 and 3 then '#CC0000' end) color_ponderacion, 
         
         (case when (select total_ponderado from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) between 1 and 1.5 then 'Riesgo Bajo'
         
         when (select total_ponderado from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) between 1.6 and 2 then 'Riesgo Medio'
          
         when (select total_ponderado from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) between 2.01 and 2.5 then 'Riesgo Alto'
         
         when (select total_ponderado from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) between 2.6 and 3 then 'Riesgo Extremo' end) descrip_riesgo, 
         
         (select nivel_riesgo_socio from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) nivel_riesgo_socio,
         
         (select codigo_riesgo from RI_MATRIZ_FACTORES
         where codigo_socio=S.Codigo_Socio) codigo_riesgo,
        
         S.Tiene_Cuen_Otr_Ins_Finan, S.Tiene_Finalidad_Lucro, s.tiene_vulnerabilidad, s.observacion_email,
          
          (select campo_modificado  from SOCIOS_AUDI_DATOS_MODIFICADOS
          where codigo_socio = S.Codigo_Socio
          and trim(campo_modificado) IN ('EMAIL')
          AND secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
          WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_EMAIL,
         
         (select campo_modificado  from SOCIOS_AUDI_DATOS_MODIFICADOS
          where codigo_socio = S.Codigo_Socio
          and trim(campo_modificado) IN ('NUMERO_CELULAR')
          AND secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
          WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_NUM_CELULAR,
         
         (select campo_modificado  from SOCIOS_AUDI_DATOS_MODIFICADOS
          where codigo_socio = S.Codigo_Socio
          and trim(campo_modificado) IN ('DIRECCION')
          AND secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
          WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_DIRECCION,
         
         (select fecha_sistema from SOCIOS_AUDI_DATOS_MODIFICADOS
          where codigo_socio = S.Codigo_Socio
          and  secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
          WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_FECHA,

         (select codigo_usuario from SOCIOS_AUDI_DATOS_MODIFICADOS
          where codigo_socio = S.Codigo_Socio
          and secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
          WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_USUARIO, 

         (select codigo_sucursal from SOCIOS_AUDI_DATOS_MODIFICADOS
          where codigo_socio = S.Codigo_Socio
          and secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
          WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_SUCURSAL,

         (select SECUENCIA from SOCIOS_AUDI_DATOS_MODIFICADOS
          where codigo_socio = S.Codigo_Socio
          and secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
          WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_SECUENCIA,
          
         (select imprime from SOCIOS_AUDI_DATOS_MODIFICADOS d
          where codigo_socio = S.Codigo_Socio
          and secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
          WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_IMPRESION,
           
          (select sing_acepta_tarjeta from socios_solisoc_pers_natural
         where codigo_socio = s.codigo_socio ) as sing_acepta_tarjeta,
         
         (select sing_motivo from socios_solisoc_pers_natural
         where codigo_socio = s.codigo_socio ) as sing_motivo,
         
          (select sing_fecsoli from socios_solisoc_datos_generales
         where codigo_socio = s.codigo_socio) sing_fecsoli,
         etnia        
        from socios S
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;

      

      OPEN C_BUSCA_CERT_VOTACION FOR
        select 
               to_char(nvl(NUM_CERTIFICADO,0)) NUM_CERTIFICADO,
               to_char(nvl(FECHA_CERT,to_date('01/01/2013','dd/mm/yyyy')),'dd/mm/yyyy') FECHA_CERT,
               OBSERVA_CERT
        from  socios_cert_votacion
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;

      OPEN C_BUSCA_VINCULADOS FOR
        select CODIGO_SOCIO_V,COD_PARENTESCO,
              OBSERVACION
        from  socios_vinculados
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;
 
      OPEN C_BUSCA_CELULAR FOR
        select 
               nvl(NUMERO,0) numero,nvl(COMPANIA,'.') COMPANIA,
               OBSERVACIONES, num_reg
        from  SOCIOS_NUMEROS_CEL
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;

      OPEN C_BUSCA_CARGAS_FAM FOR
         SELECT to_char(CODIGO_PARENTESCO) CODIGO_PARENTESCO,    
         (select descripcion from socios_parentesco WHERE codigo_parentesco=scf.codigo_parentesco) nombre_parentesco,
          to_char(nvl(FECHA_NACIMIENTO,to_date('01/01/1900','dd/mm/yyyy')),'dd/mm/yyyy') FECHA_NACIMIENTO,
         case when GENERO='M' THEN 'MASCULINO' when GENERO='F' then 'FEMENINO' else 'NO DEFINIDO' END GENERO,      
         NOMBRES,      
         ESCOLARIDAD,
         (select descripcion from socios_instrucciones where codigo_instruccion=SCF.ESCOLARIDAD) NOMBRE_ESCOLARIDAD,      
         NOMBRE_ESTAB_EDU,      
         OBSER, CEDULA, FLOOR(months_between(sysdate,FECHA_NACIMIENTO)/12) AS EDAD
         from  socios_cargas_familiares scf
         where codigo_socio   = Pn_CodigoSocio
         and   codigo_empresa = Pn_CodigoEmpresa;

      OPEN C_BUSCA_DIRECCIONES FOR
        select codigo_empresa, codigo_socio, mcli_lugar_dir, 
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
    
        mcli_calle_prin, mcli_calle_secu, mcli_numerocasa, 
        mcli_sector, mcli_telefonos, codigo_residencia,  
        case when trim(codigo_residencia)='P' then  'Propia hipotecada'  
        when trim(codigo_residencia)='N' then  'Propia no hipotecada'
        when trim(codigo_residencia)='A' then  'Arrendada'
        when trim(codigo_residencia)='S' then  'Prestada'
        when trim(codigo_residencia)='F' then  'Vive con familiares'
        end Nombre_residencia,
        fecha_ingreso, tiempo_residencia,tipo_tiempo,
        case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
        when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
        when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
        when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end  nomtipo_tiempo,        
        mcli_telefono_celular, tipo_sector, num_registro, mcli_barrio, mcli_lat, mcli_long, marginal, codigo_postal,
        num_registro,
        (select descripcion from(
        Select  PAIS||' / '||CANTON ||' / '||PARROQUIA descripcion,
        lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
        from v_lugares a where  codigo_pais='1'--ecuador
        union all
        Select  PAIS, 
        case when  length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
        else to_char(codigo_pais) end codigo 
        from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
        ) where codigo = SD.MCLI_LUGAR_DIR
        and rownum=1) PAIS_CANT_PARR_LUGAR_DIR
        
        FROM SOCIOS_DIRECCIONES SD
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa
        order by fecha_ingreso ;

      OPEN C_BUSCA_ACTIVIDADES_PRIN FOR
        select codigo_empresa, codigo_socio, tiempo_act_principal, 
        codigo_sector, 
        (select descripcion from  CONF_ACTIV_ECO_SOCIO where nivel =1 and codigo=st.codigo_sector) nombre_sector,
        direccion, 
        telefono, cargo,to_char( fecha_ingreso,'dd/MM/YYYY') fecha_ingreso, razon_social, tipo_tiempo,
                case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
                when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
                when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
                when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end  nomtipo_tiempo, 
                observaciones, num_registro, 
        codigo_subsector, 
        (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO  where nivel =2 --and substr(codigo,1,3) = st.codigo_sector
         and codigo= st.codigo_subsector) nombre_subsector
        ,codigo_industria_nivel1, 
        (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3 
       -- and substr(codigo,1,3) = st.codigo_sector
       -- And codigo=st.codigo_subsector
        and  codigo=st.CODIGO_INDUSTRIA_NIVEL1) nombre_industria_nivel1
        from socios_trabajo_principal st
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;
        --and   rownum = 1;
       
      OPEN C_BUSCA_ACTIVIDADES_SECU FOR
        select codigo_empresa, codigo_socio, tiempo_act_sec, 
        codigo_sector, 
        (select descripcion from  CONF_ACTIV_ECO_SOCIO where nivel =1 and codigo=st.codigo_sector) nombre_sector,
        direccion, telefono, cargo, razon_social, tipo_tiempo,
                case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
                when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
                when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
                when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end nomtipo_tiempo, 
        observaciones, fecha_ingreso, num_registro, 
        codigo_subsector, 
        (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO  where nivel =2 and substr(codigo,1,3) = st.codigo_sector
         and codigo= st.codigo_subsector) nombre_subsector,
         CODIGO_INDUSTRIA_NIVEL1,
        (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3 
        and substr(codigo,1,3) = st.codigo_sector
        And substr(codigo,1,6)=st.codigo_subsector
        and  codigo=st.CODIGO_INDUSTRIA_NIVEL1) nombre_industria_nivel1 
        from socios_trabajo_secundario st        
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_RED_RELACIONES FOR
        select codigo_empresa, codigo_socio, mcli_fami_o_socio, mcli_parentesco, 
        mcli_direc_fami, mcli_telef_fami, socio_si_no,
        case when socio_si_no='S' then 'Si' else 'No' end nom_socio_si_no,
        tipo_relacion,
        case when tipo_relacion='F' THEN 'Fuerte' else 'Debil' end nom_tipo_relacion,
        conocido_por, 
        calificacion, 
        case when calificacion = 'MC' then 'Muy Confiable'
        when calificacion = 'C' then 'Confiable'
        when calificacion = 'P' then 'Poco Confiable'
        when calificacion = 'O' then 'No Definido'
        else 'No Definido' end nom_calificacion,
        num_registro 
        FROM  SOCIOS_RED_RELACIONES_SOCIO
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_REF_BANCARIAS FOR
        select codigo_socio, refb_tipo_cta, refb_num_cta, refb_nom_inst, refb_cifras, 
        refb_observac, codigo_empresa, num_registro 
        from socios_referencias_bancarias
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_REF_PERSONALES FOR
        select codigo_socio, rper_nombre, rper_direccion, rper_telefono, codigo_empresa, num_registro 
        FROM  SOCIOS_REFERENCIAS_PERSONALES
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_REF_COMERCIALES FOR
        select codigo_socio, reco_estableci, reco_deuda, reco_plazo, 
        reco_per_plazo, 
        case when substr(reco_per_plazo,1,1)='D' then 'Dia(s)'
        when substr(reco_per_plazo,1,1)='M' then 'Mes(es)'
        when substr(reco_per_plazo,1,1)='A' then 'A?o(s)'
        when substr(reco_per_plazo,1,1)='N' then 'No reportado' else 'No reportado' end nombre_per_plazo,
        reco_telefono, codigo_empresa, num_registro 
        from socios_referencias_comerciales
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_DAT_CONY_CLI FOR
        select codigo_socio, codigo_empresa, mcli_sexo, 
        case when mcli_sexo='M' THEN 'MASCULINO' when mcli_sexo='F' then 'FEMENINO' else 'NO DEFINIDO' END NOMBRE_SEXO,
        codigo_profesion, (select descripcion from socios_profesiones where codigo_profesion=sc.codigo_profesion) NOMBRE_PROFESION,
        codigo_ocupacion, 
        (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3 
        and substr(codigo,1,3) = sc.codigo_destino
        And substr(codigo,1,6)=sc.codigo_destino_det
        and  codigo=sc.codigo_ocupacion) nombre_ocupacion,
        codigo_instruccion, 
        (select descripcion from socios_instrucciones where codigo_instruccion=sc.codigo_instruccion) NOMBRE_INSTRUCCION,
        mcli_lugnaci, 

        (select descripcion from(
        Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
        lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
        from v_lugares a where  codigo_pais='1'--ecuador
        union all
        Select  PAIS, 
        case when  length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
        else to_char(codigo_pais) end codigo 
        from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
        ) where codigo = to_number(sc.mcli_lugnaci)
        and rownum=1) NOMBRE_LUGNACI,

       (select descripcion from(
        Select  PAIS descripcion,
        lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
        from v_lugares a where  codigo_pais='1'--ecuador
        union all
        Select  PAIS, 
        case when  length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
        else to_char(codigo_pais) end codigo 
        from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
        ) where codigo = to_number(trim(sc.mcli_lugnaci))
        and rownum=1) NACIONALIDAD,

        mcli_fecnaci, codigo_identificacion, 
        case when codigo_identificacion='C' THEN 'CEDULA' when codigo_identificacion='P' then 'PASAPORTE' else 'RUC' END DOCUMENTO,
        (SELECT DESCRIPCION FROM CONF_TIPOS_IDEN_T4 WHERE CODIGO=SC.CODIGO_IDENTIFICACION) NOMBRE_IDENTIFICACION,
        codigo_numero_id, mcli_nombres, mcli_apellidos, 
        ingresos_conyuge, lugtracon, num_registro, codigo_destino codigo_sector_activ_eco, 
        (select descripcion from  CONF_ACTIV_ECO_SOCIO where nivel =1 and codigo=sc.codigo_destino) nombre_sector_activ_eco,
        codigo_destino_det codigo_det_activ_eco,
        (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO  where nivel =2 and substr(codigo,1,3) = sc.codigo_destino
        and codigo= codigo_destino_det) nombre_det_activ_eco
        from socios_datos_conyuges sc
        WHERE SC.CODIGO_SOCIO   = Pn_CodigoSocio
        AND   SC.CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_DIR_CONY_CLI FOR
        SELECT Fecha_Ingreso,
               Mcli_Lugar_Dir,
             (select descripcion from(
              Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
              lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
              from v_lugares a where  codigo_pais='1'--ecuador
              union all
              Select  PAIS, 
              case when  length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
              else to_char(codigo_pais) end codigo 
              from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
              ) where codigo = SDC.MCLI_LUGAR_DIR  
              and rownum=1) NOMBRE_LUGAR_DIR,
               Mcli_Calle_Prin,Mcli_Calle_Secu,
               Mcli_Numerocasa,Mcli_Sector,Mcli_Telefonos,Codigo_Residencia,
               case when trim(codigo_residencia)='P' then  'Propia Hipotecada'  
               when trim(codigo_residencia)='N' then  'Propia No Hipotecada' 
               when trim(codigo_residencia)='A' then  'Arrendada'
               when trim(codigo_residencia)='S' then  'Prestada'
               when trim(codigo_residencia)='F' then  'Familiares'
               end Nombre_residencia,
               Tiempo_Residencia,Tipo_Tiempo,
               case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
               when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
               when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
               when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end  nomtipo_tiempo,        
               MCLI_BARRIO
        FROM SOCIOS_DIRECCIONES_CONYUGES sdc
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;

      OPEN C_BUSCA_SOCIOS_VINCULA for 
          select sv.codigo_socio_v,socios.mcli_numero_id,socios.mcli_apellido_pat || ' ' || socios.mcli_apellido_mat||' '
          || socios.mcli_nombres nombre_socio_vincula,
          cod_parentesco,
          (select descripcion from socios_parentesco WHERE codigo_parentesco=SV.cod_parentesco) nombre_parentesco,
          observacion,(select max(mcli_telefonos) from socios_direcciones where codigo_socio=sv.codigo_socio_v) telefono ,
          sv.num_reg
          from socios_vinculados SV,SOCIOS
          where sv.codigo_socio_v=socios.codigo_socio and sv.codigo_socio=Pn_CodigoSocio
          AND sv.CODIGO_EMPRESA = Pn_CodigoEmpresa;
      
      OPEN C_BUSCA_SOC_BENEFICIARIOS for
          SELECT nombres_beneficiario    as nombres_apellidos, 
                 parentesco_beneficiario as parentesco, 
                 porcentaje_beneficiario as porcentaje
          FROM socios_beneficiarios
          WHERE CODIGO_SOCIO = Pn_CodigoSocio
          AND CODIGO_EMPRESA = Pn_CodigoEmpresa;
          
      OPEN C_BUSCA_RELACION_EXT FOR
          SELECT tiene_rela, recibira, enviara 
          FROM socios_rela_exterior
          WHERE codigo_socio   = Pn_CodigoSocio
          AND   codigo_empresa = Pn_CodigoEmpresa;  

   --Muestra mensajes 22/12/2016 mv.

      P_MUESTRA_MENSAJES(Pn_CodigoEmpresa,Pn_CodigoSocio,Pv_Mensajeria, Pv_Mensajeria ,lv_continua, lv_error);
      if lv_continua='N' then 
         LV_ERROR:=Pv_Mensajeria || '<br> No se puede continuar con la Transaccion....';
         return;
      end if;
  ----         
     
END P_RECUPERA_SOCIOS;
*/

PROCEDURE P_RECUPERA_SOCIOS (Pn_CodigoSocio in number,
 Pn_CodigoEmpresa in number,
 C_BUSCA_CLIENTES out ref_cursor,
 C_BUSCA_CERT_VOTACION out ref_cursor,
 C_BUSCA_VINCULADOS out ref_cursor,
 C_BUSCA_CELULAR out ref_cursor,
 C_BUSCA_CARGAS_FAM out ref_cursor,
 C_BUSCA_DIRECCIONES out ref_cursor,
 C_BUSCA_ACTIVIDADES_PRIN out ref_cursor,
 C_BUSCA_ACTIVIDADES_SECU out ref_cursor,
 C_BUSCA_RED_RELACIONES out ref_cursor,
 C_BUSCA_REF_BANCARIAS out ref_cursor,
 C_BUSCA_REF_PERSONALES out ref_cursor,
 C_BUSCA_REF_COMERCIALES out ref_cursor,
 C_BUSCA_DAT_CONY_CLI out ref_cursor,
 C_BUSCA_DIR_CONY_CLI out ref_cursor,
 C_BUSCA_SOCIOS_VINCULA out ref_cursor,
 C_BUSCA_SOC_BENEFICIARIOS out ref_cursor,
 C_BUSCA_RELACION_EXT out ref_cursor,
 Pv_Mensajeria OUT VARCHAR2
 )
IS
LV_ERROR VARCHAR2(2000):=NULL; 
lv_continua varchar2(1):=null;
lb_foto blob;
lb_firma blob;
ln_codigo_documento number;
ln_codigo_grupo number;
lv_canal        varchar2(1):='T';
Ln_cod_soc_repr number:=0;
 
BEGIN
 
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
    AND N.CODIGO_SOCIO = Pn_CodigoSocio
    AND sing_tipo_edad_socio = 2;*/
    SELECT 
          ( select prp.codigo_persona
            from VIMACOOP.pers_personas_naturales pnrp
               inner join VIMACOOP.Pers_Representantes rp on rp.codigo_persona_repres = pnrp.codigo_persona
               left  join VIMACOOP.pers_personas prp on prp.codigo_persona = pnrp.codigo_persona
            where rp.codigo_persona          = p.codigo_persona
            and rp.codigo_tipo_representante = 1 and rp.estado = 1 and rownum = 1)
    INTO LN_COD_SOC_REPR
    FROM VIMACOOP.pers_personas p
        left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
        left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
    WHERE p.codigo_persona = Pn_CodigoSocio;     
   exception when no_data_found then
    LN_COD_SOC_REPR:=0;
   end; 
 --obtiene la foto
 begin
 /*select imagen
 into lb_foto
 from imagenes.DOCU_IMAGENES
 where codigo_socio=Pn_CodigoSocio
 and codigo_documento=ln_codigo_documento
 and codigo_opcion='B11_F_PAR11_CLI'
 and fecha_carga=(
 select max(fecha_carga)
 from imagenes.DOCU_IMAGENES 
 where codigo_socio=Pn_CodigoSocio
 and codigo_documento=ln_codigo_documento
 and codigo_opcion='B11_F_PAR11_CLI');*/
 select vimacoop.F_NOMBRE_ARCHIVOS_DOCU(Pn_CodigoSocio,'B11_F_PAR11_CLI',3,3) 
 into   lb_foto 
 from   dual; --FOTO
 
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
 where codigo_socio=Pn_CodigoSocio
 and codigo_documento=ln_codigo_documento
 and codigo_opcion='B11_F_PAR11_CLI'
 and fecha_carga=(
 select max(fecha_carga)
 from imagenes.DOCU_IMAGENES
 where codigo_socio=Pn_CodigoSocio
 and codigo_documento=ln_codigo_documento
 and codigo_opcion='B11_F_PAR11_CLI');*/
 select vimacoop.F_NOMBRE_ARCHIVOS_DOCU(Pn_CodigoSocio,'B11_F_PAR11_CLI',3,174) 
 into lb_firma
 from dual; --firma
 
 exception when no_data_found then
 null;
 when others then
 null;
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
     
    OPEN C_BUSCA_CLIENTES FOR
 /*select codigo_socio, sing_numsoli, codigo_estado_soli, 
 case when codigo_estado_soli=1 then 'Normal' when codigo_estado_soli=2 then 'Eliminado'
else 'No Definido' end Nombre_estado_soli,
 codigo_identificacion,(SELECT DESCRIPCION FROM CONF_TIPOS_IDEN_T4 WHERE
CODIGO=S.CODIGO_IDENTIFICACION) NOMBRE_IDENTIFICACION,
 mcli_numero_id, mcli_apellido_mat, mcli_apellido_pat, mcli_nombres, 
 codigo_estado_civil, 
 (case when codigo_estado_civil=1 then 'CASADO(A)'
 when codigo_estado_civil=2 then 'SOLTERO(A)'
 when codigo_estado_civil=3 then 'DIVORCIADO(A)'
 when codigo_estado_civil=4 then 'VIUDO(A)'
 when codigo_estado_civil=5 then 'UNION LIBRE' ELSE 'NO DEFINIDO' END) 
NOMBRE_ESTADO_CIVIL,
 mcli_sexo,case when mcli_sexo='M' THEN 'MASCULINO' when mcli_sexo='F' then 'FEMENINO'
else 'NO DEFINIDO' END NOMBRE_SEXO, 
 codigo_profesion, (select descripcion from socios_profesiones where
codigo_profesion=S.codigo_profesion) NOMBRE_PROFESION,
 mcli_lugnaci,
 (select descripcion from(
 Select PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
 
lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
 from v_lugares a where codigo_pais='1'--ecuador
 union all
 Select PAIS, TO_CHAR(codigo_pais) codigo 
 from v_lugares a where codigo_pais<> '1'-- diferente de ecuador
 ) where codigo = mcli_lugnaci
 and rownum=1)NOMBRE_LUGNACI, 
 mcli_fecnaci, 
 codigo_instruccion, (select descripcion from socios_instrucciones where
codigo_instruccion=S.codigo_instruccion) NOMBRE_INSTRUCCION,
 codigo_agencia, (select descripcion from sifv_agencias where
codigo_sucursal=S.codigo_sucursal and codigo_agencia=S.codigo_agencia) nombre_agencia,
 sing_tipopersona, (SELECT DESCRIPCION FROM SOCIOS_TIPOS_PERSONAS WHERE
SING_TIPOPERSONA=S.SING_TIPOPERSONA) NOMBRE_TIPOPERSONA,
 mcli_razon_social, mcli_cargas_fami, mcli_observac, 
 mcli_apellido_repres1, mcli_nombre_repres1, mcli_apellido_repres2, mcli_nombre_repres2, 
mcli_fecha_hora_sis, 
 
 (case when codigo_usuario = 3 then (select max(codigo_usuario) from capta_cuentas_socios
where codigo_socio = s.codigo_socio) else codigo_usuario end) codigo_usuario, 
 --codigo_sucursal, 
 \*(case when codigo_sucursal = 18 then 9 
 when codigo_sucursal=19 then 8
 when codigo_sucursal=20 then 1 else codigo_sucursal end) codigo_sucursal,
 --agreagado and codigo_empresa=socios.codigo_empresa
 (select descripcion from sifv_sucursales where codigo_sucursal= (case when 
s.codigo_sucursal = 18 then 9 
 when s.codigo_sucursal=19 then 8 else s.codigo_sucursal end ) 
 and codigo_empresa=S.codigo_empresa) NOMBRE_SUCURSAL,*\
 ---
 codigo_sucursal,
 (select descripcion from sifv_sucursales where codigo_sucursal=s.codigo_sucursal
 and codigo_empresa=S.codigo_empresa) NOMBRE_SUCURSAL,
 --agreagado and codigo_empresa=socios.codigo_empresa
 (select descripcion from sifv_sucursales where codigo_sucursal=S.codigo_sucursal and
codigo_empresa=S.codigo_empresa) NOMBRE_SUCURSAL,
 codigo_empresa, mcli_contrasena, mcli_flag, mcli_nucleo_familiar, codigo_clase_persona, 
 (select sing_tipo_edad_socio from socios_solisoc_pers_natural
 where codigo_socio = s.codigo_socio ) as sing_tipo_edad_socio,
 observacion_profesion, apoderado, aponumid, aponom, codigo_anterior_migra, 
 CASE WHEN SING_TIPOPERSONA=2 THEN NVL(EMAIL,(SELECT SING_EMAIL FROM
SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO)) 
 ELSE EMAIL END EMAIL,
 num_servicio_basico, desc_servicio_basico, 
 habilidades_especiales, 
 NVL((SELECT SING_FECHA_CONSTITUCION FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE
CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),trunc(sysdate)) 
fecha_constitucion,
 codigo_oficial_credito, 
 (SELECT USU_APELLIDOS||' '||USU_NOMBRES FROM SIFV_USUARIOS_SISTEMA WHERE
CODIGO_USUARIO=S.CODIGO_OFICIAL_CREDITO) NOMBRE_OFICIAL, 
 sueldo_promedio_mensual, 
bono_gobierno,proposito,benef_muerte,ORIGEN_INGRESO_ECON,nvl( CAUSAL_VINCULACION,'NV')CAUSAL_VINCULACION,FECHA_VINCULACION,MCLI_TIENE_SEGURO,
 nvl(TIPO_RELA_COOP,0) TIPO_RELA_COOP,EXPO_POLITICA, CARGO_POLITICO, VINCULO_POLITICO, 
NOMB_PERSONAPOL, VINCULO_PERSONAPOL,
 FECHA_DESVINCULACION, NVL(ES_FINANCIERA,'N') ES_FINANCIERA,
 
 nvl((SELECT GENERO_REPRES1 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE
CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') GENERO_REPRES1,
 NVL((SELECT GENERO_REPRES2 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE
CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') GENERO_REPRES2,
 
 NVL((SELECT SING_IDENF_REP1 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE
CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') SING_IDENF_REP1,
 --==
 case when SING_TIPOPERSONA=2 then
 NVL((SELECT SING_CEDULA_REP1 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE
CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M')
 else
 NVL((SELECT SING_CEDULA_REP1 FROM SOCIOS_SOLISOC_PERS_INFORMALES WHERE
CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') end SING_CEDULA_REP1,
 --==
 
 NVL((SELECT SING_IDENF_REP2 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE
CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') SING_IDENF_REP2,
 
 --==
 case when SING_TIPOPERSONA=2 then
 NVL((SELECT SING_CEDULA_REP2 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE
CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M')
 else
 NVL((SELECT SING_CEDULA_REP2 FROM SOCIOS_SOLISOC_PERS_INFORMALES WHERE
CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') end SING_CEDULA_REP2,
NVL(TO_CHAR((select fecha_aprobacion from socios_aprobacion_consejo where
codigo_socio=S.codigo_socio and codigo_empresa=S.codigo_empresa),'dd/mm/yyyy'),'') 
fecha_aprob_consejo,
 (select numero_acta from socios_aprobacion_consejo where codigo_socio=S.codigo_socio and
codigo_empresa=S.codigo_empresa) numero_acta_aprob,
 lb_foto as foto,lb_firma as firma,
 
 (select total_ponderado from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) ponderacion_fact_socio,
 
 (case when (select total_ponderado from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) between 1 and 1.5 then '#32CD32'
 
 when (select total_ponderado from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) between 1.6 and 2 then '#FFFF00'
 
 when (select total_ponderado from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) between 2.01 and 2.5 then '#FF9933'
 
 when (select total_ponderado from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) between 2.6 and 3 then '#CC0000' end) 
color_ponderacion, 
 
 (case when (select total_ponderado from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) between 1 and 1.5 then 'Riesgo Bajo'
 
 when (select total_ponderado from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) between 1.6 and 2 then 'Riesgo Medio'
 
 when (select total_ponderado from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) between 2.01 and 2.5 then 'Riesgo Alto'
 
 when (select total_ponderado from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) between 2.6 and 3 then 'Riesgo Extremo' end) 
descrip_riesgo, 
 
 (select nivel_riesgo_socio from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) nivel_riesgo_socio,
 
 (select codigo_riesgo from RI_MATRIZ_FACTORES
 where codigo_socio=S.Codigo_Socio) codigo_riesgo,
 
 S.Tiene_Cuen_Otr_Ins_Finan, S.Tiene_Finalidad_Lucro, s.tiene_vulnerabilidad, 
s.observacion_email,
 
 (select campo_modificado from SOCIOS_AUDI_DATOS_MODIFICADOS
 where codigo_socio = S.Codigo_Socio
 and trim(campo_modificado) IN ('EMAIL')
 AND secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
 WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_EMAIL,
 
 (select campo_modificado from SOCIOS_AUDI_DATOS_MODIFICADOS
 where codigo_socio = S.Codigo_Socio
 and trim(campo_modificado) IN ('NUMERO_CELULAR')
 AND secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
 WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_NUM_CELULAR,
 
 (select campo_modificado from SOCIOS_AUDI_DATOS_MODIFICADOS
 where codigo_socio = S.Codigo_Socio
 and trim(campo_modificado) IN ('DIRECCION')
 AND secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
 WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_DIRECCION,
 
 (select fecha_sistema from SOCIOS_AUDI_DATOS_MODIFICADOS
 where codigo_socio = S.Codigo_Socio
 and secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_FECHA,
 (select codigo_usuario from SOCIOS_AUDI_DATOS_MODIFICADOS
 where codigo_socio = S.Codigo_Socio
 and secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
 WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_USUARIO, 
 (select codigo_sucursal from SOCIOS_AUDI_DATOS_MODIFICADOS
 where codigo_socio = S.Codigo_Socio
 and secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
 WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_SUCURSAL,
 (select SECUENCIA from SOCIOS_AUDI_DATOS_MODIFICADOS
 where codigo_socio = S.Codigo_Socio
 and secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
 WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_SECUENCIA,
 
 (select imprime from SOCIOS_AUDI_DATOS_MODIFICADOS d
 where codigo_socio = S.Codigo_Socio
 and secuencia = (SELECT MAX(secuencia) FROM SOCIOS_AUDI_DATOS_MODIFICADOS
 WHERE codigo_socio = S.Codigo_Socio) and rownum=1) as MOD_IMPRESION,
 
 (select sing_acepta_tarjeta from socios_solisoc_pers_natural
 where codigo_socio = s.codigo_socio ) as sing_acepta_tarjeta,
 
 (select sing_motivo from socios_solisoc_pers_natural
 where codigo_socio = s.codigo_socio ) as sing_motivo,
 
 (select sing_fecsoli from socios_solisoc_datos_generales
 where codigo_socio = s.codigo_socio) sing_fecsoli, nvl(s.interdicto,0) as interdicto,
 etnia, lv_canal canal,
 (select (select codigo_socio  from socios r
          where r.mcli_numero_id = n.sing_cedula_representante ) 
  from socios_solisoc_pers_natural n
  where n.codigo_socio = s.codigo_socio) as codigo_representante
 from socios S
 where codigo_socio = Pn_CodigoSocio
 and codigo_empresa = Pn_CodigoEmpresa;*/
    SELECT   p.codigo_persona as codigo_socio, 
             p.codigo_persona as sing_numsoli, 

           ( select estado from VIMACOOP.pers_personas_relacion_institucion 
             where codigo_persona = p.codigo_persona
             and codigo_relacion  = 1
           ) as codigo_estado_soli,
           
             case when (select estado from VIMACOOP.pers_personas_relacion_institucion 
                        where codigo_persona  = p.codigo_persona
                        and   codigo_relacion = 1) = 1 then 'Normal' 
                  when (select estado from VIMACOOP.pers_personas_relacion_institucion 
                        where codigo_persona  = p.codigo_persona
                        and   codigo_relacion = 1) = 2 then 'Eliminado'
             else 'No Definido' end as nombre_estado_soli,

           ( select abreviado from VIMACOOP.sifv_tipos_identificaciones 
             where codigo_tipo_identificacion = p.codigo_tipo_identificacion
           ) as codigo_identificacion,
           
           ( select observaciones 
             from VIMACOOP.sifv_tipos_identificaciones 
             where codigo_tipo_identificacion = p.codigo_tipo_identificacion 
           ) as nombre_identificacion,
           
             p.numero_identificacion as mcli_numero_id, 
             pn.apellido_materno     as mcli_apellido_mat, 
             pn.apellido_paterno     as mcli_apellido_pat, 
             pn.nombres              as mcli_nombres, 
             pn.codigo_estado_civil  as codigo_estado_civil, 
           
           ( case when pn.codigo_estado_civil  = 1 then 'CASADO(A)'
                  when pn.codigo_estado_civil  = 2 then 'SOLTERO(A)'
                  when pn.codigo_estado_civil  = 3 then 'DIVORCIADO(A)'
                  when pn.codigo_estado_civil  = 4 then 'VIUDO(A)'
                  when pn.codigo_estado_civil  = 5 then 'UNION LIBRE' 
             else 'NO DEFINIDO' end 
           ) as nombre_estado_civil,
           
             pn.codigo_genero as mcli_sexo,
             case when pn.codigo_genero = 1 then 'FEMENINO' 
                  when pn.codigo_genero = 2 then 'MASCULINO' 
             else 'NO DEFINIDO' end as nombre_sexo,
             pn.codigo_profesion, 

           ( select sp.nombre
             from VIMACOOP.Sifv_Profesiones sp
             where codigo_profesion = pn.codigo_profesion 
           ) as nombre_profesion,
           
             pn.codigo_pais_nacimiento||pn.codigo_provincia_nacimiento||
             pn.codigo_ciudad_nacimiento||pn.codigo_parroquia_nacimiento as mcli_lugnaci,

           ( select descripcion 
             from ( select pais||' - '||provincia||' - '||canton ||' - '||parroquia descripcion,
                          lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||trim(lpad(codigo_parroquia,2,'0')) codigo
                    from v_lugares a where codigo_pais = '1'  -- Ecuador
                    union all
                    select pais, to_char(codigo_pais) codigo 
                    from v_lugares a where codigo_pais <> '1' -- Diferente de Ecuador
                  ) 
             where codigo = pn.codigo_pais_nacimiento||pn.codigo_provincia_nacimiento||pn.codigo_ciudad_nacimiento||pn.codigo_parroquia_nacimiento 
             and rownum   = 1
           ) as nombre_lugnaci, 
            
             pn.fecha_nacimiento         as mcli_fecnaci,
             pn.codigo_nivel_instruccion as codigo_instruccion, 
           
           ( select nombre 
             from VIMACOOP.sifv_niveles_instruccion
             where codigo_nivel_instruccion = pn.codigo_nivel_instruccion
           ) as nombre_instruccion,
           
             ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as codigo_agencia, 
           ( select nombre_agencia
             from VIMACOOP.sifv_agencias 
             where codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
           ) as nombre_agencia,
           
             p.codigo_tipo_persona as sing_tipopersona, 
           ( select descripcion
             from VIMACOOP.Sifv_Tipos_Personas 
             where codigo_tipo_persona = p.codigo_tipo_persona
           ) as nombre_tipopersona,
           
             pnn.razon_social as mcli_razon_social, 
           ( select count(*) 
             from vimacoop.pers_familiares 
             where codigo_persona_familiar = pn.codigo_persona ) as mcli_cargas_fami, 
             
             'no_definido' as mcli_observac, 
           ( select ppnn.apellido_paterno||' '||ppnn.Apellido_Materno
             from VIMACOOP.pers_personas pp
                  left  join VIMACOOP.pers_personas_naturales  ppnn on ppnn.codigo_persona = pp.codigo_persona
                  inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona = pp.codigo_persona
                        and pr.estado = 1 and pr.codigo_tipo_apoderado =3
             where pr.codigo_persona = p.codigo_persona ) as mcli_apellido_repres1, 
           
           ( select ppnn.nombres
             from VIMACOOP.pers_personas pp
                  left  join VIMACOOP.pers_personas_naturales  ppnn on ppnn.codigo_persona = pp.codigo_persona
                  inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona = pp.codigo_persona
                        and pr.estado = 1 and pr.codigo_tipo_apoderado =3
             where pr.codigo_persona = p.codigo_persona ) as mcli_nombre_repres1, 
             
             '' as mcli_apellido_repres2, 
             '' as mcli_nombre_repres2, 
             p.fecha_usuario_registra as mcli_fecha_hora_sis, 
             
           ( case when p.codigo_usuario_registra = 3 then ( select max(codigo_usuario) from capta_cuentas_socios 
                                                            where codigo_socio = p.codigo_persona) 
             else p.codigo_usuario_registra end
           ) as codigo_usuario, 

             ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as codigo_sucursal,
           ( select nombre_agencia 
             from VIMACOOP.Sifv_Agencias 
             where codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
           ) as nombre_sucursal,
           
             '1'  as codigo_empresa, 
             null as mcli_contrasena, 
             '1'  as mcli_flag, 
             
           ( select count(*) from vimacoop.pers_familiares 
             where codigo_persona_familiar = pn.codigo_persona
           ) as mcli_nucleo_familiar, 
           
             p.codigo_tipo_persona as codigo_clase_persona, 
             
             case when (select f_edad_socio(pn.fecha_nacimiento,trunc(sysdate)) from dual) < 18 then 2
             else 1 end as sing_tipo_edad_socio,
               
             'no definido' as observacion_profesion, 
           ( select codigo_tipo_representante from VIMACOOP.Pers_Representantes
             where  codigo_persona         = pn.codigo_persona 
             and codigo_tipo_representante = 3 
             and estado                    = 1
             and codigo_tipo_apoderado =3
           ) as apoderado, 
           
           ( select pp.numero_identificacion
             from VIMACOOP.pers_personas pp
                  left  join VIMACOOP.pers_personas_naturales  ppnn on ppnn.codigo_persona = pp.codigo_persona
                  inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona = pp.codigo_persona
                      and pr.estado = 1
                      and pr.codigo_tipo_apoderado =3
             where pr.codigo_persona = p.codigo_persona 
           ) as aponumid, 
           
           ( select ppnn.apellido_paterno||' '||ppnn.apellido_materno||' '||ppnn.nombres
             from VIMACOOP.pers_personas pp
                  left  join VIMACOOP.pers_personas_naturales  ppnn on ppnn.codigo_persona = pp.codigo_persona
                  inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona = pp.codigo_persona
                      and pr.estado = 1
                      and pr.codigo_tipo_apoderado =3
             where pr.codigo_persona = p.codigo_persona 
           ) as aponom, 
           
             'no_definido' as codigo_anterior_migra, 
           ( select correo_electronico from VIMACOOP.pers_correos_electronicos
             where codigo_persona = pn.codigo_persona
             and   principal      = 1
             and   estado         = 1           
           ) as email,

           ( select codigo_referencia from vimacoop.pers_servicios_basicos psb
              where codigo_persona = p.codigo_persona
              and numero_registro in (select max(numero_registro) 
                                      from vimacoop.pers_servicios_basicos 
                                      where  codigo_persona = p.codigo_persona )
           ) as num_servicio_basico, 
           
           ( select (select descripcion from vimacoop.sifv_tipos_servicios_basicos
                     where codigo = psb.codigo_tipo_servicio)
             from vimacoop.pers_servicios_basicos psb
             where codigo_persona = p.codigo_persona
             and numero_registro in (select max(numero_registro) 
                                     from vimacoop.pers_servicios_basicos 
                                     where  codigo_persona = p.codigo_persona )
           ) as desc_servicio_basico, 
            
             'no_definido' as habilidades_especiales,
        nvl( pnn.fecha_constitucion,trunc(sysdate)) as fecha_constitucion,
             
             case when p.codigo_tipo_persona = 1 then pn.codigo_usuario_registra
             else pnn.codigo_usuario_registra 
             end as codigo_oficial_credito, 
             
             case when p.codigo_tipo_persona = 1 then 
                  ( select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema 
                    where codigo_usuario = pn.codigo_usuario_registra) 
             else ( select usu_apellidos||' '||usu_nombres from sifv_usuarios_sistema 
                    where codigo_usuario = pnn.codigo_usuario_registra) 
             end as nombre_oficial, 
           
           ( select vs.sueldo_promedio_mensual 
             from v_datos_socios vs where codigo_socio = p.codigo_persona 
           ) as sueldo_promedio_mensual,
             
             'no_definido' as bono_gobierno,
             'no_definido' as proposito,

           ( select vs.benef_muerte
             from v_datos_socios vs where codigo_socio = p.codigo_persona 
           ) as benef_muerte,     
             
           ( select vs.origen_ingreso_econ
             from v_datos_socios vs where codigo_socio = p.codigo_persona 
           ) as origen_ingreso_econ,
           
             p.codigo_causal_vinculacion as causal_vinculacion,
             trunc(p.fecha_vinculacion)  as fecha_vinculacion,
             'N' as mcli_tiene_seguro,
           
           ( select vs.tipo_rela_coop
             from v_datos_socios vs where codigo_socio = p.codigo_persona 
           ) as tipo_rela_coop,
           
           ( select vs.expo_politica
             from v_datos_socios vs where codigo_socio = p.codigo_persona 
           ) as expo_politica, 
           
           ( select cargo from VIMACOOP.Pers_Expuestas_Politicamente
             where codigo_persona = p.codigo_persona 
             and ultimo_cargo = 1
           ) as cargo_politico, 
           
           ( select institucion_publica from VIMACOOP.Pers_Expuestas_Politicamente
             where codigo_persona = p.codigo_persona 
             and ultimo_cargo = 1
           ) as vinculo_politico, 

           ( select cargo from VIMACOOP.Pers_Expuestas_Politicamente
             where codigo_persona = p.codigo_persona 
             and ultimo_cargo = 1
           ) as nomb_personapol, 
             
           ( select institucion_publica from VIMACOOP.Pers_Expuestas_Politicamente
             where codigo_persona = p.codigo_persona 
             and ultimo_cargo = 1
           ) as vinculo_personapol,
           
             trunc(p.fecha_desvinculacion) as fecha_desvinculacion, -- verificar si este campo es necesario
             case when pnn.tipo_sociedad = 4 then 'S' else 'N' end es_financiera,

       nvl(( select (select case when ppnn.codigo_genero =1 then 'F'
                                 when ppnn.codigo_genero =2 then 'M'
                            else 'no_definido' end
                     from VIMACOOP.pers_personas_naturales ppnn
                     where ppnn.codigo_persona = pr.codigo_persona_repres)
             from vimacoop.Pers_Representantes pr 
             where pr.codigo_persona          = pnn.codigo_persona
             and pr.codigo_tipo_representante = 1 
             and pr.estado                    = 1 
             and rownum                       = 1 ),'M'
           ) as genero_repres1,

       nvl(( select (select case when ppnn.codigo_genero =1 then 'F'
                                 when ppnn.codigo_genero =2 then 'M'
                            else 'no_definido' end
                     from VIMACOOP.pers_personas_naturales ppnn
                     where ppnn.codigo_persona = pr.codigo_persona_repres)
             from vimacoop.Pers_Representantes pr 
             where pr.codigo_persona          = pnn.codigo_persona
             and pr.codigo_tipo_representante = 1 
             and pr.estado                    = 1 
             and rownum                       = 1 ),'M'
           ) as genero_repres2,
                        
       nvl(( select (select (select abreviado from VIMACOOP.sifv_tipos_identificaciones 
                             where codigo_tipo_identificacion = pp.codigo_tipo_identificacion)
                     from VIMACOOP.pers_personas_naturales ppnn
                          inner join VIMACOOP.pers_personas pp on pp.codigo_persona = ppnn.codigo_persona
                     where ppnn.codigo_persona = pr.codigo_persona_repres)
             from VIMACOOP.Pers_Representantes pr 
             where pr.codigo_persona          = pnn.codigo_persona
             and pr.codigo_tipo_representante = 1 
             and pr.estado                    = 1 
             and rownum                       = 1 ),'M'
           ) as sing_idenf_rep1,

       nvl(( select (select pp.numero_identificacion
                     from VIMACOOP.pers_personas_naturales ppnn
                          inner join VIMACOOP.pers_personas pp on pp.codigo_persona = ppnn.codigo_persona
                     where ppnn.codigo_persona = pr.codigo_persona_repres)
             from VIMACOOP.Pers_Representantes pr 
             where pr.codigo_persona          = pnn.codigo_persona
             and pr.codigo_tipo_representante = 1 
             and pr.estado                    = 1 
             and rownum                       = 1 ),'M'
           ) as sing_cedula_rep1,
             
       nvl(( select (select (select abreviado from VIMACOOP.sifv_tipos_identificaciones 
                     where codigo_tipo_identificacion = pp.codigo_tipo_identificacion)
             from VIMACOOP.pers_personas_naturales ppnn
                  inner join VIMACOOP.pers_personas pp on pp.codigo_persona = ppnn.codigo_persona
             where ppnn.codigo_persona = pr.codigo_persona_repres)
             from VIMACOOP.Pers_Representantes pr 
             where pr.codigo_persona          = pnn.codigo_persona
             and pr.codigo_tipo_representante = 1 
             and pr.estado                    = 1 
             and rownum                       = 1 ),'M'
           ) as sing_idenf_rep2,

       nvl(( select (select pp.numero_identificacion
                     from VIMACOOP.pers_personas_naturales ppnn
                          inner join VIMACOOP.pers_personas pp on pp.codigo_persona = ppnn.codigo_persona
                     where ppnn.codigo_persona = pr.codigo_persona_repres)
             from VIMACOOP.Pers_Representantes pr 
             where pr.codigo_persona          = pnn.codigo_persona
             and pr.codigo_tipo_representante = 1 
             and pr.estado                    = 1 
             and rownum                       = 1 ),'M'
           ) as sing_cedula_rep2,
            
        nvl( to_char((select fecha_aprobacion 
                      from socios_aprobacion_consejo 
                      where codigo_socio = p.codigo_persona 
                      and codigo_empresa = 1 ),'dd/mm/yyyy'),''
           ) as fecha_aprob_consejo,
            
           ( select numero_acta 
             from socios_aprobacion_consejo 
             where codigo_socio   = p.codigo_persona
             and codigo_empresa   = 1
           ) as numero_acta_aprob,
           
             lb_foto  as foto,
             lb_firma as firma,
             
           ( select total_ponderado from ri_matriz_factores
             where codigo_socio = p.codigo_persona) as ponderacion_fact_socio,
             
           ( case when (select total_ponderado from ri_matriz_factores
                        where codigo_socio = p.codigo_persona) between 1 and 1.5 then '#32CD32'
                  when (select total_ponderado from ri_matriz_factores
                        where codigo_socio = p.codigo_persona) between 1.6 and 2 then '#FFFF00'
                  when (select total_ponderado from ri_matriz_factores
                        where codigo_socio = p.codigo_persona) between 2.01 and 2.5 then '#FF9933'
                  when (select total_ponderado from ri_matriz_factores
                        where codigo_socio = p.codigo_persona) between 2.6 and 3 then '#CC0000' end
           ) as color_ponderacion, 
             
           ( case when (select total_ponderado from ri_matriz_factores
                        where codigo_socio = p.codigo_persona ) between 1 and 1.5 then 'Riesgo Bajo'
                  when (select total_ponderado from ri_matriz_factores
                        where codigo_socio = p.codigo_persona ) between 1.6 and 2 then 'Riesgo Medio'
                  when (select total_ponderado from ri_matriz_factores
                        where codigo_socio = p.codigo_persona ) between 2.01 and 2.5 then 'Riesgo Alto'
                  when (select total_ponderado from ri_matriz_factores
                        where codigo_socio = p.codigo_persona ) between 2.6 and 3 then 'Riesgo Extremo' end
           ) as descrip_riesgo, 
             
           ( select nivel_riesgo_socio from ri_matriz_factores
             where codigo_socio = p.codigo_persona ) as nivel_riesgo_socio,
             
           ( select codigo_riesgo from ri_matriz_factores
             where codigo_socio = p.codigo_persona ) as codigo_riesgo,
             
             'N'                 as tiene_cuen_otr_ins_finan, 
             pnn.finalidad_lucro as tiene_finalidad_lucro, 
             pn.vulnerable       as tiene_vulnerabilidad, 
             
           ( select observaciones from VIMACOOP.pers_correos_electronicos
             where codigo_persona = pn.codigo_persona
             and   principal      = 1
             and   estado         = 1           
           ) as observacion_email,
             
             case when p.codigo_tipo_persona =1 then pn.fecha_usuario_registra 
             else pnn.fecha_usuario_registra end sing_fecsoli,
          
           ( select nvl(pr.codigo_tipo_representante,0)
             from VIMACOOP.Pers_Representantes pr
             where pr.codigo_persona = p.codigo_persona and estado=1
             and pr.codigo_tipo_apoderado =3 ) as interdicto,

             pn.codigo_tipo_etnia as etnia, 
             lv_canal as canal,
             
           ( select prp.codigo_persona
             from VIMACOOP.pers_personas_naturales pnrp
                  inner join VIMACOOP.Pers_Representantes rp on rp.codigo_persona_repres = pnrp.codigo_persona
                  left  join VIMACOOP.pers_personas prp on prp.codigo_persona = pnrp.codigo_persona
             where rp.codigo_persona          = p.codigo_persona
             and rp.codigo_tipo_representante = 1 and rp.estado = 1 and rownum = 1) as codigo_representante

    FROM VIMACOOP.pers_personas p
         left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
    WHERE p.codigo_persona = pn_codigosocio;
 
    OPEN C_BUSCA_CERT_VOTACION FOR
    select
    to_char(nvl(NUM_CERTIFICADO,0)) NUM_CERTIFICADO,
    to_char(nvl(FECHA_CERT,to_date('01/01/2013','dd/mm/yyyy')),'dd/mm/yyyy') 
   FECHA_CERT,
    OBSERVA_CERT
    from socios_cert_votacion
    where codigo_socio = Pn_CodigoSocio
    and codigo_empresa = Pn_CodigoEmpresa;
   
    OPEN C_BUSCA_VINCULADOS FOR
    select CODIGO_SOCIO_V,COD_PARENTESCO,
    OBSERVACION
    from socios_vinculados
    where codigo_socio = Pn_CodigoSocio
    and codigo_empresa = Pn_CodigoEmpresa;
 
    OPEN C_BUSCA_CELULAR FOR
 /*select
 nvl(NUMERO,0) numero,nvl(COMPANIA,'.') COMPANIA,
 OBSERVACIONES, num_reg
 from SOCIOS_NUMEROS_CEL
 where codigo_socio in ( case when Ln_cod_soc_repr > 0  then Ln_cod_soc_repr else Pn_CodigoSocio end )  
  and codigo_empresa = Pn_CodigoEmpresa;*/
    SELECT nvl(tm.numero,0) as numero,
         ( select op.nombre from vimacoop.sifv_operadoras_movil op
           where op.codigo_operadora = tm.codigo_operadora) as compania,
           tm.observaciones, tm.numero_registro as num_reg
    FROM  VIMACOOP.pers_telefonos_movil tm
    WHERE tm.codigo_persona in (case when Ln_cod_soc_repr > 0  then Ln_cod_soc_repr else Pn_CodigoSocio end ) 
    AND tm.numero_registro   = (select max(numero_registro)
                              from VIMACOOP.pers_telefonos_movil 
                              where codigo_persona in ( case when Ln_cod_soc_repr > 0 then Ln_cod_soc_repr else Pn_CodigoSocio end ))
    AND rownum = 1; 
   
    OPEN C_BUSCA_CARGAS_FAM FOR
 /*SELECT to_char(CODIGO_PARENTESCO) CODIGO_PARENTESCO, 
 (select descripcion from socios_parentesco WHERE
codigo_parentesco=scf.codigo_parentesco) nombre_parentesco,
to_char(nvl(FECHA_NACIMIENTO,to_date('01/01/1900','dd/mm/yyyy')),'dd/mm/yyyy') 
FECHA_NACIMIENTO,
 case when GENERO='M' THEN 'MASCULINO' when GENERO='F' then 'FEMENINO' else 'NO DEFINIDO'
END GENERO, 
 NOMBRES, 
 ESCOLARIDAD,
 (select descripcion from socios_instrucciones where codigo_instruccion=SCF.ESCOLARIDAD) 
NOMBRE_ESCOLARIDAD, 
 NOMBRE_ESTAB_EDU, 
 OBSER, CEDULA, FLOOR(months_between(sysdate,FECHA_NACIMIENTO)/12) AS EDAD
 from socios_cargas_familiares scf
 where codigo_socio = Pn_CodigoSocio
 and codigo_empresa = Pn_CodigoEmpresa;*/
    SELECT  pf.codigo_parentesco,
          ( select sp.nombre from VIMACOOP.sifv_parentescos sp
            where sp.codigo_parentesco = pf.codigo_parentesco ) as nombre_parentesco,
          
          ( select nvl(pn.fecha_nacimiento,to_date('01/01/1900','dd/mm/yyyy'))
            from VIMACOOP.Pers_Personas_Naturales pn
            where pn.codigo_persona = pf.codigo_persona_familiar
          ) as fecha_nacimiento,
            
          ( select case when pn.codigo_genero = 1 then 'FEMENINO' 
                        when pn.codigo_genero = 2 then 'MASCULINO' 
                   else 'NO DEFINIDO' end
            from VIMACOOP.Pers_Personas_Naturales pn
            where pn.codigo_persona = pf.codigo_persona_familiar
          ) as genero,

          ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
            from VIMACOOP.Pers_Personas_Naturales pn
            where pn.codigo_persona = pf.codigo_persona_familiar
          ) as nombres, 
          
          ( select pn.codigo_nivel_instruccion
            from VIMACOOP.Pers_Personas_Naturales pn
            where pn.codigo_persona = pf.codigo_persona_familiar
          ) as escolaridad,
          
          ( select (select nombre from VIMACOOP.Sifv_Niveles_Instruccion
                    where codigo_nivel_instruccion = pn.codigo_nivel_instruccion)
            from VIMACOOP.Pers_Personas_Naturales pn
            where pn.codigo_persona = pf.codigo_persona_familiar
          ) as nombre_escolaridad, 
          
            'no_definido'  as nombre_estab_edu, 
            pf.observacion as obser, 
          
          ( select p.numero_identificacion
            from VIMACOOP.Pers_Personas p
                 left  join VIMACOOP.pers_personas_naturales pn on p.codigo_persona = pn.codigo_persona
            where pn.codigo_persona = pf.codigo_persona_familiar
          ) as cedula, 
          
          ( select floor(months_between(sysdate,pn.fecha_nacimiento)/12) as 
            from VIMACOOP.Pers_Personas_Naturales pn 
            where pn.codigo_persona = pf.codigo_persona_familiar
          ) as edad

    FROM vimacoop.pers_familiares pf
    WHERE pf.codigo_persona = pn_codigosocio;  
   
    OPEN C_BUSCA_DIRECCIONES FOR
 /*select codigo_empresa, codigo_socio, mcli_lugar_dir, 
 (select descripcion from(
 Select PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
 
lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
 from v_lugares a where codigo_pais='1'--ecuador
 union all
 Select PAIS, 
 case when length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
 else to_char(codigo_pais) end codigo 
 from v_lugares a where codigo_pais<> '1'-- diferente de ecuador
 ) where codigo = SD.MCLI_LUGAR_DIR
 and rownum=1) NOMBRE_LUGAR_DIR,
 
 mcli_calle_prin, mcli_calle_secu, mcli_numerocasa, 
 mcli_sector, mcli_telefonos, --codigo_residencia, 
\* case when trim(codigo_residencia)='P' then 'Propia hipotecada' 
 when trim(codigo_residencia)='N' then 'Propia no hipotecada'
 when trim(codigo_residencia)='A' then 'Arrendada'
 when trim(codigo_residencia)='S' then 'Prestada'
 when trim(codigo_residencia)='F' then 'Vive con familiares'
 end Nombre_residencia,*\
  case when (select pn.sing_tipo_edad_socio from socios_solisoc_pers_natural pn where codigo_socio = Pn_CodigoSocio) =2 then 'F' 
  else codigo_residencia end as codigo_residencia, 
   case when (select case when (select pn.sing_tipo_edad_socio from socios_solisoc_pers_natural pn where codigo_socio = Pn_CodigoSocio) =2 then 'F'
            else trim(codigo_residencia) end from dual ) = 'P' then 'Propia hipotecada' 
  when (select case when (select pn.sing_tipo_edad_socio from socios_solisoc_pers_natural pn where codigo_socio = Pn_CodigoSocio) =2 then 'F'
            else trim(codigo_residencia) end from dual) ='N' then 'Propia no hipotecada'
  when (select case when (select pn.sing_tipo_edad_socio from socios_solisoc_pers_natural pn where codigo_socio = Pn_CodigoSocio) =2 then 'F'
            else trim(codigo_residencia) end from dual) ='A' then 'Arrendada'
  when (select case when (select pn.sing_tipo_edad_socio from socios_solisoc_pers_natural pn where codigo_socio = Pn_CodigoSocio) =2 then 'F'
            else trim(codigo_residencia) end from dual) ='S' then 'Prestada'
  when (select case when (select pn.sing_tipo_edad_socio from socios_solisoc_pers_natural pn where codigo_socio = Pn_CodigoSocio) =2 then 'F'
            else trim(codigo_residencia) end from dual) ='F' then 'Vive con familiares'
  end Nombre_residencia,
 fecha_ingreso, tiempo_residencia,tipo_tiempo,
 case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
 when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
 when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
 when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end 
nomtipo_tiempo, 
 mcli_telefono_celular, tipo_sector, num_registro, mcli_barrio, mcli_lat, mcli_long, 
marginal, codigo_postal,
 num_registro,
 (select descripcion from(
 Select PAIS||' / '||CANTON ||' / '||PARROQUIA descripcion,
 
lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
 from v_lugares a where codigo_pais='1'--ecuador
 union all
 Select PAIS, 
 case when length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
 else to_char(codigo_pais) end codigo 
 from v_lugares a where codigo_pais<> '1'-- diferente de ecuador
 ) where codigo = SD.MCLI_LUGAR_DIR
 and rownum=1) PAIS_CANT_PARR_LUGAR_DIR
 
 FROM SOCIOS_DIRECCIONES SD
 where codigo_socio in ( case when Ln_cod_soc_repr > 0  then Ln_cod_soc_repr else Pn_CodigoSocio end )  
  and codigo_empresa = Pn_CodigoEmpresa
 order by fecha_ingreso ;*/
    SELECT  '1' as codigo_empresa, 
            pd.codigo_persona as codigo_socio, 
            pd.codigo_pais||pd.codigo_provincia||pd.codigo_ciudad||pd.codigo_parroquia as mcli_lugar_dir, 
            
          ( select descripcion from ( select pais||' - '||provincia||' - '||canton ||' - '||parroquia descripcion,
                                      lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||trim(lpad(codigo_parroquia,2,'0')) codigo
                                      from v_lugares a where codigo_pais = '1'--ecuador
                                      union all
                                      select pais, 
                                      case when length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
                                      else to_char(codigo_pais) end codigo 
                                      from v_lugares a where codigo_pais <> '1'-- diferente de ecuador
                                    ) 
            where codigo = pd.codigo_pais||pd.codigo_provincia||pd.codigo_ciudad||pd.codigo_parroquia
            and rownum   = 1
          ) as nombre_lugar_dir,
     
            pd.calle_principal  as mcli_calle_prin, 
            pd.calle_secundaria as mcli_calle_secu, 
            pd.numero_casa      as mcli_numerocasa, 
            pd.sector           as mcli_sector, 
          
          ( select vs.mcli_telef_dir
             from v_datos_socios vs where codigo_socio = pd.codigo_persona 
          ) as mcli_telefonos, 
          
            pd.codigo_tipo_residencia as codigo_residencia,
            case when trim(pd.codigo_tipo_residencia)  = 1 then 'Propia hipotecada' 
                 when trim(pd.codigo_tipo_residencia)  = 2 then 'Propia no hipotecada'
                 when trim(pd.codigo_tipo_residencia)  = 3 then 'Arrendada'
                 when trim(pd.codigo_tipo_residencia)  = 4 then 'Prestada'
                 when trim(pd.codigo_tipo_residencia)  = 5 then 'Vive con familiares'
            end nombre_residencia,
            pd.fecha_usuario_registra as fecha_ingreso, 

          ( select vs.tiempo_resid_dir
            from v_datos_socios vs where codigo_socio = pd.codigo_persona 
          ) as tiempo_residencia,
          
          ( select vs.tipo_tiempo_dir
            from v_datos_socios vs where codigo_socio = pd.codigo_persona 
          ) as tipo_tiempo,
          
          ( select vs.nomtipo_tiempo_dir
            from v_datos_socios vs where codigo_socio = pd.codigo_persona 
          ) as nomtipo_tiempo,
          
          ( select vs.mcli_telef_cel_dir
            from v_datos_socios vs where codigo_socio = pd.codigo_persona 
          ) as mcli_telefono_celular, 
          
            pd.tipo_sector,
            pd.numero_registro as num_registro, 
            'no_definido'      as mcli_barrio, 
            pd.latitud         as mcli_lat, 
            pd.longitud        as mcli_long, 
            pd.es_marginal     as marginal, 
            pd.codigo_postal   as codigo_postal,

           ( select vl.descripcion_lugar  from VIMACOOP.vista_lugares vl
             where trim(vl.codigo_lugar) = trim(pd.codigo_pais||'-'||
                                                pd.codigo_provincia||'-'||
                                                pd.codigo_ciudad||'-'||
                                                pd.codigo_parroquia) 
           ) as pais_cant_parr_lugar_dir
     
    FROM VIMACOOP.pers_direcciones pd
    WHERE pd.codigo_persona in (case when ln_cod_soc_repr > 0 then ln_cod_soc_repr else pn_codigosocio end)
    AND   pd.numero_registro = (select max(numero_registro)
                                from VIMACOOP.pers_direcciones 
                                where codigo_persona in (case when ln_cod_soc_repr > 0 then ln_cod_soc_repr else pn_codigosocio end)
                               ) 
    AND rownum = 1
    ORDER BY fecha_ingreso;
  
 
 OPEN C_BUSCA_ACTIVIDADES_PRIN FOR
 /*select codigo_empresa, codigo_socio, tiempo_act_principal, 
 codigo_sector, 
 (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =1 and
codigo=st.codigo_sector) nombre_sector,
 direccion, 
 telefono, cargo,to_char( fecha_ingreso,'dd/MM/YYYY') fecha_ingreso, razon_social, 
tipo_tiempo,
 case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
 when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
 when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
 when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end 
nomtipo_tiempo, 
 observaciones, num_registro, 
 codigo_subsector, 
 (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO where nivel =2 --and substr(codigo,1,3) = st.codigo_sector
 and codigo= st.codigo_subsector) nombre_subsector
 ,codigo_industria_nivel1, 
 (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3
 -- and substr(codigo,1,3) = st.codigo_sector
 -- And codigo=st.codigo_subsector
 and codigo=st.CODIGO_INDUSTRIA_NIVEL1) nombre_industria_nivel1
 from socios_trabajo_principal st
 WHERE CODIGO_SOCIO = Pn_CodigoSocio
 AND CODIGO_EMPRESA = Pn_CodigoEmpresa;
 --and rownum = 1;*/
    SELECT  '1' as codigo_empresa, 
            fi.codigo_persona as codigo_socio, 
            round(case when (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 31 then (select trunc(sysdate) - trunc(fi.fecha_ingreso) from dual)
                 when (trunc(sysdate) - trunc(fi.fecha_ingreso)) >  31 and (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 360
                                      then (select months_between(trunc(sysdate),trunc(fi.fecha_ingreso)) from dual)
            else (select trunc(months_between(trunc(sysdate),trunc(fi.fecha_ingreso))/12) from dual)
            end, 2) as tiempo_act_principal, 
            fi.codigo_actividad as codigo_sector, 
            
          ( select aec.descripcion 
            from VIMACOOP.sifv_actividades_economicas aec
            where aec.codigo= fi.codigo_actividad ) as nombre_sector,
            
            fi.calle_principal||' '||fi.numero||' '||fi.calle_secundaria as direccion, 
         
          ( select nvl(numero,null) from VIMACOOP.pers_telefonos_fijo tf
            where codigo_persona   = fi.codigo_persona
            and tf.numero_registro = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo
                                      where codigo_persona = fi.codigo_persona)
            and tf.codigo_tipo_pertenece = 2
            and rownum = 1 ) as telefono, 
           
            fi.cargo,
            to_char(fi.fecha_ingreso,'dd/MM/YYYY') as fecha_ingreso, 
            fi.razon_social as razon_social, 
           
            case when (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 31 then 'A'
                 when (trunc(sysdate) - trunc(fi.fecha_ingreso)) >  31 and
                      (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 360 then 'M'
            else 'A' end as tipo_tiempo,
             
            case when (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 31 then 'Dia(s)'
                 when (trunc(sysdate) - trunc(fi.fecha_ingreso)) >  31  and
                     (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 360 then 'Mes(es)'
            else 'Año(s)' end as nomtipo_tiempo, 
           
            'no definido'      as observaciones, 
            fi.numero_registro as num_registro, 
           
          ( select ac.codigo 
            from vimacoop.sifv_actividades_economicas ac
            where ac.nivel = 2 and substr(ac.codigo,1,3) = substr(fi.codigo_actividad,1,3)
          ) as codigo_subsector, 
           
          ( select ac.descripcion 
            from vimacoop.sifv_actividades_economicas ac
            where ac.nivel = 2 and substr(ac.codigo,1,3) = substr(fi.codigo_actividad,1,3)
          ) as nombre_subsector,
           
            fi.codigo_actividad as codigo_industria_nivel1, 
           
          ( select ac.descripcion 
            from vimacoop.sifv_actividades_economicas ac
            where ac.codigo = fi.codigo_actividad ) as nombre_industria_nivel1

    FROM VIMACOOP.pers_fuentes_ingreso fi
    WHERE fi.codigo_persona = pn_codigosocio
    AND ingresos_mensuales  in (select max(ingresos_mensuales) from VIMACOOP.pers_fuentes_ingreso
                                where codigo_persona = pn_codigosocio); 
                                 
    OPEN C_BUSCA_ACTIVIDADES_SECU FOR
 /*select codigo_empresa, codigo_socio, tiempo_act_sec, 
 codigo_sector, 
 (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =1 and
codigo=st.codigo_sector) nombre_sector,
 direccion, telefono, cargo, razon_social, tipo_tiempo,
 case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
 when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
 when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
 when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end
nomtipo_tiempo, 
 observaciones, fecha_ingreso, num_registro, 
 codigo_subsector, 
 (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO where nivel =2 and substr(codigo,1,3) = st.codigo_sector
 and codigo= st.codigo_subsector) nombre_subsector,
 CODIGO_INDUSTRIA_NIVEL1,
 (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3
 and substr(codigo,1,3) = st.codigo_sector
 And substr(codigo,1,6)=st.codigo_subsector
 and codigo=st.CODIGO_INDUSTRIA_NIVEL1) nombre_industria_nivel1 
 from socios_trabajo_secundario st 
 WHERE CODIGO_SOCIO = Pn_CodigoSocio
 AND CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
    SELECT  
            '1'               as codigo_empresa, 
            fi.codigo_persona as codigo_socio, 
            
            round(case when (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 31 then (select trunc(sysdate) - trunc(fi.fecha_ingreso) from dual)
                 when (trunc(sysdate) - trunc(fi.fecha_ingreso)) >  31 and (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 360
                                        then (select months_between(trunc(sysdate),trunc(fi.fecha_ingreso)) from dual)
            else (select trunc(months_between(trunc(sysdate),trunc(fi.fecha_ingreso))/12)from dual)
            end, 2) as tiempo_act_sec, 
            
            codigo_actividad as codigo_sector, 
            
          ( select aec.descripcion  
            from vimacoop.sifv_actividades_economicas aec
            where aec.codigo= fi.codigo_actividad ) as nombre_sector,
            
            fi.calle_principal||' '||fi.numero||' '||fi.calle_secundaria as direccion, 
            
          ( select nvl(numero,null) from VIMACOOP.pers_telefonos_fijo tf
            where codigo_persona   = fi.codigo_persona
            and tf.numero_registro = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo
                                      where codigo_persona = fi.codigo_persona)
            and tf.codigo_tipo_pertenece = 2
            and rownum = 1 ) as telefono, 
            fi.cargo, 
            fi.razon_social as razon_social, 
            
            case when (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 31 then 'A'
                 when (trunc(sysdate) - trunc(fi.fecha_ingreso)) >  31 and
                      (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 360 then 'M'
            else 'A' end as tipo_tiempo,
             
            case when (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 31 then 'Dia(s)'
                 when (trunc(sysdate) - trunc(fi.fecha_ingreso)) >  31  and
                     (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 360 then 'Mes(es)'
            else 'Año(s)' end as nomtipo_tiempo, 

            'no definido' as observaciones, 
            fi.fecha_ingreso as fecha_ingreso, 
            fi.numero_registro as num_registro, 
            
          ( select ac.codigo 
            from vimacoop.sifv_actividades_economicas ac
            where ac.nivel = 2 and substr(ac.codigo,1,3) = substr(fi.codigo_actividad,1,3)
          ) as codigo_subsector, 
            
          ( select ac.descripcion 
            from vimacoop.sifv_actividades_economicas ac
            where ac.nivel = 2 and substr(ac.codigo,1,3) = substr(fi.codigo_actividad,1,3)
          ) as nombre_subsector,

          ( select ac.Codigo 
            from vimacoop.sifv_actividades_economicas ac
            where ac.codigo = fi.codigo_actividad 
          ) as codigo_industria_nivel1,

          ( select ac.descripcion 
            from vimacoop.sifv_actividades_economicas ac
            where ac.codigo = fi.codigo_actividad
          ) as nombre_industria_nivel1 

    FROM VIMACOOP.pers_fuentes_ingreso fi
    WHERE codigo_persona = Pn_CodigoSocio
    AND numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                            where codigo_persona = Pn_CodigoSocio )
    and rownum=1;  
 
    OPEN C_BUSCA_RED_RELACIONES FOR
    select codigo_empresa, codigo_socio, mcli_fami_o_socio, mcli_parentesco, 
    mcli_direc_fami, mcli_telef_fami, socio_si_no,
    case when socio_si_no='S' then 'Si' else 'No' end nom_socio_si_no,
    tipo_relacion,
    case when tipo_relacion='F' THEN 'Fuerte' else 'Debil' end nom_tipo_relacion,
    conocido_por, 
    calificacion, 
    case when calificacion = 'MC' then 'Muy Confiable'
    when calificacion = 'C' then 'Confiable'
    when calificacion = 'P' then 'Poco Confiable'
    when calificacion = 'O' then 'No Definido'
    else 'No Definido' end nom_calificacion,
    num_registro 
    FROM SOCIOS_RED_RELACIONES_SOCIO
    WHERE CODIGO_SOCIO = Pn_CodigoSocio
    AND CODIGO_EMPRESA = Pn_CodigoEmpresa;
     
    OPEN C_BUSCA_REF_BANCARIAS FOR
     /*select codigo_socio, refb_tipo_cta, refb_num_cta, refb_nom_inst, refb_cifras, 
     refb_observac, codigo_empresa, num_registro 
     from socios_referencias_bancarias
     WHERE CODIGO_SOCIO = Pn_CodigoSocio
     AND CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
    SELECT vs.codigo_socio, 
           vs.tipo_cuenta_rb  as refb_tipo_cta, 
           vs.num_cta_rb      as refb_num_cta, 
           vs.institucion_rb  as refb_nom_inst, 
           vs.cifras_rb       as refb_cifras,
           vs.observac_rb     as refb_observac, 
           '1'                as codigo_empresa, 
           vs.num_reg_rb      as num_registro
    FROM  v_datos_socios vs 
    WHERE codigo_socio = Pn_CodigoSocio;  
     
    OPEN C_BUSCA_REF_PERSONALES FOR
 /*select codigo_socio, rper_nombre, rper_direccion, rper_telefono, codigo_empresa, 
num_registro 
 FROM SOCIOS_REFERENCIAS_PERSONALES
 WHERE CODIGO_SOCIO = Pn_CodigoSocio
 AND CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
    SELECT vs.codigo_socio, 
           vs.nombre_rp    as rper_nombre, 
           vs.direccion_rp as rper_direccion, 
           vs.telefono_rp  as rper_telefono, 
           '1'             as codigo_empresa,
           vs.num_reg_rb   as num_registro
    FROM  v_datos_socios vs 
    WHERE codigo_socio = Pn_CodigoSocio; 
 
    OPEN C_BUSCA_REF_COMERCIALES FOR
 /*select codigo_socio, reco_estableci, reco_deuda, reco_plazo, 
 reco_per_plazo, 
 case when substr(reco_per_plazo,1,1)='D' then 'Dia(s)'
 when substr(reco_per_plazo,1,1)='M' then 'Mes(es)'
 when substr(reco_per_plazo,1,1)='A' then 'A?o(s)'
 when substr(reco_per_plazo,1,1)='N' then 'No reportado' else 'No reportado' end
nombre_per_plazo,
 reco_telefono, codigo_empresa, num_registro 
 from socios_referencias_comerciales
 WHERE CODIGO_SOCIO = Pn_CodigoSocio
 AND CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
    SELECT vs.codigo_socio, 
           vs.establecimiento_rc    as reco_estableci, 
           vs.valor_credito_rc      as reco_deuda, 
           vs.plazo_rc              as reco_plazo, 
           vs.plazo_peiodo_rc       as reco_per_plazo,
           case when substr(vs.plazo_peiodo_rc,1,1) = 'D' then 'Dia(s)'
                when substr(vs.plazo_peiodo_rc,1,1) = 'M' then 'Mes(es)'
                when substr(vs.plazo_peiodo_rc,1,1) = 'A' then 'A?o(s)'
                when substr(vs.plazo_peiodo_rc,1,1) = 'N' then 'No reportado' 
           else 'No reportado' end  as nombre_per_plazo, 
           vs.telef_estab_rc        as reco_telefono,        
           '1'                      as codigo_empresa,
            1                       as num_registro
    FROM  v_datos_socios vs 
    WHERE codigo_socio = Pn_CodigoSocio; 
    
    OPEN C_BUSCA_DAT_CONY_CLI FOR
 /*select codigo_socio, codigo_empresa, mcli_sexo, 
 case when mcli_sexo='M' THEN 'MASCULINO' when mcli_sexo='F' then 'FEMENINO' else 'NO 
DEFINIDO' END NOMBRE_SEXO,
 codigo_profesion, (select descripcion from socios_profesiones where
codigo_profesion=sc.codigo_profesion) NOMBRE_PROFESION,
 codigo_ocupacion, 
 (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =3
 and substr(codigo,1,3) = sc.codigo_destino
 And substr(codigo,1,6)=sc.codigo_destino_det
 and codigo=sc.codigo_ocupacion) nombre_ocupacion,
 codigo_instruccion, 
 (select descripcion from socios_instrucciones where
codigo_instruccion=sc.codigo_instruccion) NOMBRE_INSTRUCCION,
 mcli_lugnaci, 
 (select descripcion from(
 Select PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
 
lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
 from v_lugares a where codigo_pais='1'--ecuador
 union all
 Select PAIS, 
 case when length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
 else to_char(codigo_pais) end codigo 
 from v_lugares a where codigo_pais<> '1'-- diferente de ecuador
 ) where codigo = to_number(sc.mcli_lugnaci)
 and rownum=1) NOMBRE_LUGNACI,
 (select descripcion from(
 Select PAIS descripcion,
 
lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
 from v_lugares a where codigo_pais='1'--ecuador
 union all
Select PAIS, 
 case when length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
 else to_char(codigo_pais) end codigo 
 from v_lugares a where codigo_pais<> '1'-- diferente de ecuador
 ) where codigo = to_number(trim(sc.mcli_lugnaci))
 and rownum=1) NACIONALIDAD,
 mcli_fecnaci, codigo_identificacion, 
 case when codigo_identificacion='C' THEN 'CEDULA' when codigo_identificacion='P' then
'PASAPORTE' else 'RUC' END DOCUMENTO,
 (SELECT DESCRIPCION FROM CONF_TIPOS_IDEN_T4 WHERE CODIGO=SC.CODIGO_IDENTIFICACION) 
NOMBRE_IDENTIFICACION,
 codigo_numero_id, mcli_nombres, mcli_apellidos, 
 ingresos_conyuge, lugtracon, num_registro, codigo_destino codigo_sector_activ_eco, 
 (select descripcion from CONF_ACTIV_ECO_SOCIO where nivel =1 and
codigo=sc.codigo_destino) nombre_sector_activ_eco,
 codigo_destino_det codigo_det_activ_eco,
 (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO where nivel =2 and substr(codigo,1,3) = 
sc.codigo_destino
 and codigo= codigo_destino_det) nombre_det_activ_eco
 from socios_datos_conyuges sc
 WHERE SC.CODIGO_SOCIO = Pn_CodigoSocio
 AND SC.CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
    SELECT vs.codigo_socio,
           1                       as codigo_empresa,
           case when vs.mcli_sexo_cony = 1 then 'F'
                when vs.mcli_sexo_cony = 2 then 'M'
           else 'no_definido' end    as mcli_sexo,
           vs.genero_cony            as nombre_sexo,
           vs.cod_prof_cony          as codigo_profesion,
           vs.nombre_profesion_cony  as nombre_profesion, 
           vs.cod_ocupacion_cony     as codigo_ocupacion,
           vs.nombre_ocupacion_cony  as nombre_ocupacion,
           vs.codigo_instruc_cony    as codigo_instruccion,
           vs.nombre_instruc_cony    as nombre_instruccion,
           vs.mcli_lugnaci_cony      as mcli_lugnaci, 
           vs.nomb_lugnaci_cony      as nombre_lugnaci,
           vs.nacionalidad_cony      as nacionalidad,
           vs.fec_naci_cony          as mcli_fecnaci,
           
         ( select abreviado 
           from vimacoop.sifv_tipos_identificaciones tid
           where to_char(tid.codigo_tipo_identificacion) = vs.cod_identifica_cony
         ) as codigo_identificacion,
         
           case when vs.cod_identifica_cony  = '1' then 'CEDULA' 
                when vs.cod_identifica_cony  = '2' then 'RUC' 
                when vs.cod_identifica_cony = '3' then 'PASAPORTE' 
           else 'REFUGIADO' end documento,
         
           vs.nombre_identifica_cony  as nombre_identificacion,
           vs.num_identifica_cony     as codigo_numero_id,
           vs.nombre_cony             as mcli_nombres, 
           vs.apellidos_cony          as mcli_apellidos, 
           vs.ingresos_cony           as ingreso_conyuge,
           vs.lugar_trab_cony         as lugtracon, 
           vs.num_reg_cony            as num_registro,
           vs.cod_ocupacion_cony      as codigo_sector_activ_eco,
           vs.nombre_ocupacion_cony   as nombre_sector_activ_eco,
           vs.cod_det_activ_eco_cony  as codigo_det_activ_eco,
           vs.nomb_det_activ_eco_cony as nombre_det_activ_eco
    FROM   v_datos_socios vs
    WHERE  codigo_socio = Pn_CodigoSocio; 
 
    OPEN C_BUSCA_DIR_CONY_CLI FOR
     /*SELECT Fecha_Ingreso,
     Mcli_Lugar_Dir,
     (select descripcion from(
     Select PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
     
    lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
     from v_lugares a where codigo_pais='1'--ecuador
     union all
     Select PAIS, 
     case when length(to_char(codigo_pais))=1 then lpad(codigo_pais,2,'0')
     else to_char(codigo_pais) end codigo 
     from v_lugares a where codigo_pais<> '1'-- diferente de ecuador
     ) where codigo = SDC.MCLI_LUGAR_DIR 
     and rownum=1) NOMBRE_LUGAR_DIR,
     Mcli_Calle_Prin,Mcli_Calle_Secu,
     Mcli_Numerocasa,Mcli_Sector,Mcli_Telefonos,Codigo_Residencia,
     case when trim(codigo_residencia)='P' then 'Propia Hipotecada' 
     when trim(codigo_residencia)='N' then 'Propia No Hipotecada'
     when trim(codigo_residencia)='A' then 'Arrendada'
     when trim(codigo_residencia)='S' then 'Prestada'
     when trim(codigo_residencia)='F' then 'Familiares'
     end Nombre_residencia,
     Tiempo_Residencia,Tipo_Tiempo,
     case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
     when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
     when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
     when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end 
    nomtipo_tiempo, 
     MCLI_BARRIO
     FROM SOCIOS_DIRECCIONES_CONYUGES sdc
     WHERE CODIGO_SOCIO = Pn_CodigoSocio
     AND CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
    SELECT vs.fecha_ing_dir_cony    as fecha_ingreso,
           vs.cod_lugar_dir_cony    as mcli_lugar_dir,
           vs.nomb_lug_dir_cony     as nombre_lugar_dir,
           vs.mcli_calle_prin_cony  as mcli_calle_prin,
           vs.mcli_calle_secu_cony  as mcli_calle_secu,
           vs.mcli_num_casa_cony    as mcli_numerocasa,
           vs.mcli_sector_cony      as mcli_sector,
           vs.mcli_telef_dir_cony   as mcli_telefonos,
           vs.cod_resid_dir_cony    as codigo_residencia,
           vs.nombre_resid_dir_cony as nombre_residencia,
           vs.tiempo_resid_dir_cony as tiempo_residencia,
           vs.tipo_tiempo_dir_cony  as tipo_tiempo,
           vs.nom_tip_tiempo_cony   as nomtipo_tiempo,
           'no_definido'            as mcli_barrio
    FROM   v_datos_socios vs
    WHERE  codigo_socio = Pn_CodigoSocio;  
 
    OPEN C_BUSCA_SOCIOS_VINCULA for
 /*select sv.codigo_socio_v,socios.mcli_numero_id,socios.mcli_apellido_pat || ' ' || 
socios.mcli_apellido_mat||' '
 || socios.mcli_nombres nombre_socio_vincula,
 cod_parentesco,
 (select descripcion from socios_parentesco WHERE codigo_parentesco=SV.cod_parentesco) 
nombre_parentesco,
observacion,(select max(mcli_telefonos) from socios_direcciones where
codigo_socio=sv.codigo_socio_v) telefono ,
 sv.num_reg
 from socios_vinculados SV,SOCIOS
 where sv.codigo_socio_v=socios.codigo_socio and sv.codigo_socio=Pn_CodigoSocio
 AND sv.CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
    SELECT      sv.codigo_socio_v,
                p.numero_identificacion as mcli_numero_id,
                pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres as nombre_socio_vincula,

                cod_parentesco,
              ( select spp.nombre 
                from vimacoop.sifv_parentescos spp 
                where spp.codigo_parentesco = sv.cod_parentesco
              ) as nombre_parentesco,

                observacion,
              ( select vs.mcli_telef_dir
                from v_datos_socios vs where codigo_socio = sv.codigo_socio_v
              ) as telefono, 

                sv.num_reg
        FROM socios_vinculados sv
            inner join VIMACOOP.pers_personas p on p.codigo_persona = sv.codigo_socio
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = sv.codigo_socio
            left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = sv.codigo_socio
        WHERE p.codigo_persona = pn_codigosocio;
     
 OPEN C_BUSCA_SOC_BENEFICIARIOS for
 SELECT nombres_beneficiario as nombres_apellidos, 
 parentesco_beneficiario as parentesco, 
 porcentaje_beneficiario as porcentaje
 FROM socios_beneficiarios
 WHERE CODIGO_SOCIO = Pn_CodigoSocio
 AND CODIGO_EMPRESA = Pn_CodigoEmpresa;
 
 OPEN C_BUSCA_RELACION_EXT FOR
 SELECT tiene_rela, recibira, enviara 
 FROM socios_rela_exterior
 WHERE codigo_socio = Pn_CodigoSocio
 AND codigo_empresa = Pn_CodigoEmpresa; 
 --Muestra mensajes 22/12/2016 mv.
 P_MUESTRA_MENSAJES(Pn_CodigoEmpresa,Pn_CodigoSocio,Pv_Mensajeria, Pv_Mensajeria ,lv_continua, lv_error);
 if lv_continua='N' then
 LV_ERROR:=Pv_Mensajeria || '<br> No se puede continuar con la Transaccion....';
 return;
 end if;
 ---- 
 
END P_RECUPERA_SOCIOS;



PROCEDURE P_RECUPERA_SOCIOS_GARANTES (Pn_Codigo_Socio in number,
                            Pv_Id_Garante in varchar,
                            Pn_Codigo_Empresa in number,
                            C_GARANTES_DATOS out ref_cursor,
                            C_GARANTES_DIRECCIONES out ref_cursor,
                            C_GARANTES_BIENES out ref_cursor,
                            C_GARANTES_ACTIV_PRINCIPALES out ref_cursor,
                            C_GARANTES_ACTIV_SECUNDARIAS out ref_cursor,
                            C_GARANTES_CONY_DATOS out ref_cursor,
                            C_CONY_GARANTES_DIRECCION out ref_cursor
                            )

IS
BEGIN
  OPEN C_GARANTES_DATOS FOR
    select gara_sexo,codigo_profesion,codigo_ocupacion,codigo_instruccion,gara_lugnaci,gara_fecnaci,codigo_identificacion,codigo_numero_id,gara_nombres,gara_apellidos,codigo_estado_civil,ingresos_garante
      from  SOCIOS_GARANTES_DATOS_GENERAL
      WHERE CODIGO_SOCIO      = Pn_Codigo_Socio
      and   codigo_numero_id  = Pv_Id_Garante
      and   CODIGO_EMPRESA    = Pn_Codigo_Empresa;

  OPEN C_GARANTES_DIRECCIONES FOR
    select gara_lugar_dir,gara_calle_prin,gara_calle_secu,gara_numerocasa,gara_sector,gara_telefonos,codigo_residencia,fecha_ingreso,tiempo_residencia,tipo_tiempo,numero_id_garante
    from  SOCIOS_GARANTES_DIRECCIONES
    WHERE CODIGO_SOCIO      = Pn_Codigo_Socio
    and   numero_id_garante = Pv_Id_Garante
    AND   CODIGO_EMPRESA    = Pn_Codigo_Empresa;

  OPEN C_GARANTES_BIENES FOR
    select Codigo_Principal,Codigo_Bien,Descripcion,Avaluo,Prohibido,Prendado,Hipotecado,Num_Credito,Observaciones,Numero_Id_Garante
    from  SOCIOS_GARANTES_BIENES
    WHERE CODIGO_SOCIO      = Pn_Codigo_Socio
    and   numero_id_garante = Pv_Id_Garante
    and  CODIGO_EMPRESA    = Pn_Codigo_Empresa;

  OPEN C_GARANTES_ACTIV_PRINCIPALES FOR
   select TIEMPO_ACT_PRINCIPAL,ACTIVIDAD,DIRECCION,TELEFONO,CARGO,FECHA_INGRESO,RAZON_SOCIAL,TIPO_TIEMPO,Observaciones,Numero_Id_Garante
   from  SOCIOS_GARANTES_ACTIV_PRINC
   where CODIGO_SOCIO      = Pn_Codigo_Socio
   and   numero_id_garante = Pv_Id_Garante
   and  CODIGO_EMPRESA    = Pn_Codigo_Empresa;

 OPEN C_GARANTES_ACTIV_SECUNDARIAS FOR
   select TIEMPO_ACT_SEC,ACTIVIDAD,DIRECCION,TELEFONO,CARGO,FECHA_INGRESO,RAZON_SOCIAL,TIPO_TIEMPO,Observaciones,Numero_Id_Garante
   from  SOCIOS_GARANTES_ACTIV_SECU
   where CODIGO_SOCIO      = Pn_Codigo_Socio
   and   numero_id_garante = Pv_Id_Garante
   and  CODIGO_EMPRESA    = Pn_Codigo_Empresa;

 OPEN C_GARANTES_CONY_DATOS FOR
   select Cony_Gara_Sexo,Codigo_Profesion,Codigo_Ocupacion,Codigo_Instruccion,Cony_Gara_Lugnaci,Cony_Gara_Fecnaci,Codigo_Identificacion,Codigo_Numero_Id,Cony_Gara_Nombres,Cony_Gara_Apellidos,Numero_Id_Garante,Ingresos_Conyuge,Lugtracon
   from  SOCIOS_GARANTES_DATOS_GEN_CONY
   where CODIGO_SOCIO      = Pn_Codigo_Socio
   and   numero_id_garante = Pv_Id_Garante
   and  CODIGO_EMPRESA    = Pn_Codigo_Empresa;

  OPEN C_CONY_GARANTES_DIRECCION FOR
    select Cony_Gara_Lugar_Dir,Cony_Gara_Calle_Prin,Cony_Gara_Calle_Secu,Cony_Gara_Numerocasa,Cony_Gara_Sector,Cony_Gara_Telefonos,Codigo_Residencia,Fecha_Ingreso,Tiempo_Residencia,Tipo_Tiempo,Numero_Id_Garante
    from  SOCIOS_GARANTES_DIRECCION_CONY
    where CODIGO_SOCIO      = Pn_Codigo_Socio
    and   numero_id_garante = Pv_Id_Garante
    and  CODIGO_EMPRESA    = Pn_Codigo_Empresa;
END P_RECUPERA_SOCIOS_GARANTES;

PROCEDURE P_RECUPERA_GAR_FIDUCIARIAS (Pn_CodigoSocio in number,
                            Pv_Numero_Credito in varchar,
                            Pn_Codigo_Empresa in number,
                            C_GARANTIAS_FIDUCIARIAS out ref_cursor
                            )
is
BEGIN
  OPEN C_GARANTIAS_FIDUCIARIAS FOR
   select * --Numero_Id,Nombres,Apellidos,Codigo_Grupo,Estado,Num_Formaliza
   from  CRED_GARANTIAS_FIDUCIARIAS
   where CODIGO_SOCIO_GARANTE   = Pn_CodigoSocio
   and   NUMERO_CREDITO = Pv_Numero_Credito
   and   CODIGO_EMPRESA = Pn_Codigo_Empresa;
END P_RECUPERA_GAR_FIDUCIARIAS;
-----------
PROCEDURE P_TIPOS_IDENTIFICA (C_TIPOS_IDENTIFICA out ref_cursor)
IS
BEGIN

     OPEN C_TIPOS_IDENTIFICA FOR
          SELECT * FROM CONF_TIPOS_IDEN_T4 order by codigo;
END P_TIPOS_IDENTIFICA;
-----------
PROCEDURE P_ESTADO_CIVIL (C_ESTADO_CIVIL out ref_cursor)
IS
BEGIN
     OPEN C_ESTADO_CIVIL FOR
        SELECT 1 CODIGO, 'CASADO(A)' DESCRIPCION FROM DUAL UNION
        SELECT 2 CODIGO, 'SOLTERO(A)' DESCRIPCION FROM DUAL UNION
        SELECT 3 CODIGO, 'DIVORSIADO(A)' DESCRIPCION FROM DUAL UNION
        SELECT 4 CODIGO, 'VIUDO(A)' DESCRIPCION FROM DUAL UNION
        SELECT 5 CODIGO, 'UNION LIBRE' DESCRIPCION FROM DUAL;
END P_ESTADO_CIVIL;
-----------
PROCEDURE P_GENERO (C_GENERO out ref_cursor)
IS
BEGIN
     OPEN C_GENERO FOR
        SELECT 'M' CODIGO, 'MASCULINO' DESCRIPCION FROM DUAL UNION
        SELECT 'F' CODIGO, 'FEMENINO' DESCRIPCION FROM DUAL;
END P_GENERO;

-----------
PROCEDURE P_PROFESIONES (C_PROFESIONES out ref_cursor)
IS
BEGIN
     OPEN C_PROFESIONES FOR
        select * from socios_profesiones order by codigo_profesion;
END P_PROFESIONES;

-----------
PROCEDURE P_INSTRUCCIONES (C_INSTRUCCIONES out ref_cursor)
IS
BEGIN
     OPEN C_INSTRUCCIONES FOR
        select * from socios_instrucciones order by codigo_instruccion;
END P_INSTRUCCIONES;

-----------
PROCEDURE P_TIPO_PERSONA (C_TIPOPERSONA out ref_cursor)
IS
BEGIN
     OPEN C_TIPOPERSONA FOR
        SELECT * FROM SOCIOS_TIPOS_PERSONAS ORDER BY SING_TIPOPERSONA;
END P_TIPO_PERSONA;

-----------
PROCEDURE P_OFICIAL_CUENTA (C_OFICIAL_CUENTA out ref_cursor)
IS
BEGIN
     OPEN C_OFICIAL_CUENTA FOR
        SELECT CODIGO_USUARIO,USU_APELLIDOS||' '||USU_NOMBRES NOMBRES FROM SIFV_USUARIOS_SISTEMA ORDER BY USU_APELLIDOS||' '||USU_NOMBRES;
END P_OFICIAL_CUENTA;

-----------
PROCEDURE P_PARENTESCO (C_PARENTESCO out ref_cursor)
IS
BEGIN
     OPEN C_PARENTESCO FOR
       select codigo_parentesco, nombre descripcion
       from VIMACOOP.sifv_parentescos
       order by orden;

        --select codigo_parentesco,descripcion from socios_parentesco order by orden;
END P_PARENTESCO;

-----------
PROCEDURE P_TIPO_RELACION (C_TIPO_RELACION out ref_cursor)
IS
BEGIN
     OPEN C_TIPO_RELACION FOR
        select 'F' codigo,'Fuerte' descripcion from dual union
        select 'D' codigo,'Debil' descripcion from dual;

END P_TIPO_RELACION;

-----------
PROCEDURE P_CALIFICA_RELACION (C_CALIFICA_RELACION out ref_cursor)
IS
BEGIN
     OPEN C_CALIFICA_RELACION FOR
        select 'MC' codigo,'Muy Confiable' descripcion from dual union
        select 'C' codigo,'Confiable' descripcion from dual union
        select 'P' codigo,'Poco Confiable' descripcion from dual union
        select 'O' codigo,'No Definido' descripcion from dual;

END P_CALIFICA_RELACION;

-----------
PROCEDURE P_TIPOS_RESIDENCIA (C_TIPOS_RESIDENCIA out ref_cursor)
IS
BEGIN
     OPEN C_TIPOS_RESIDENCIA FOR
        select 'P' CODIGO,'Propia hipotecada' DESCRIPCION from dual union
        select 'N' CODIGO,'Propia no hipotecada' DESCRIPCION from dual union
        select 'A' CODIGO,'Arrendada' DESCRIPCION from dual union
        select 'S' CODIGO,'Prestada' DESCRIPCION from dual union
        select 'F' CODIGO,'Vive con familiares' DESCRIPCION from dual;

END P_TIPOS_RESIDENCIA;

-----------
PROCEDURE P_TIPO_TIEMPO (C_TIPO_TIEMPO out ref_cursor)
IS
BEGIN
     OPEN C_TIPO_TIEMPO FOR
        select 'D' codigo,'Dia(s)' descripcion from dual union
        select 'M' codigo,'Mes(es)' descripcion from dual union
        select 'A' codigo,'A?o(s)' descripcion from dual union
        select 'N' codigo,'No reportado' descripcion from dual;

END P_TIPO_TIEMPO;

-----------
PROCEDURE P_SECTORES(Pv_Filtro          in varchar2,
                       C_SECTOR           out ref_cursor)
  IS
  BEGIN
       OPEN C_SECTOR FOR
       /*Select codigo,descripcion
       from CONF_ACTIV_ECO_SOCIO
       where UPPER(descripcion) LIKE UPPER ( ('%'|| Pv_Filtro || '%'))
       and  nivel =1
       order by descripcion;*/
       SELECT codigo, descripcion
       FROM  VIMACOOP.sifv_actividades_economicas
       WHERE UPPER(descripcion) LIKE UPPER ( ('%'|| Pv_Filtro || '%'))
       AND nivel = 1
       ORDER BY descripcion;       
  END P_SECTORES;
-----------
PROCEDURE P_SECTOR (C_SECTOR out ref_cursor)
IS
BEGIN
     OPEN C_SECTOR FOR
        /*select codigo,descripcion from
        CONF_ACTIV_ECO_SOCIO
        where nivel =1;*/
        SELECT codigo, descripcion
        FROM VIMACOOP.sifv_actividades_economicas
        WHERE nivel = 1;         
END P_SECTOR;

-----------
PROCEDURE P_SUBSECTOR (PN_CODIGO_SECTOR IN VARCHAR2, C_SUBSECTOR out ref_cursor)
IS
BEGIN
     OPEN C_SUBSECTOR FOR
        /*select CODIGO,DESCRIPCION
        from CONF_ACTIV_ECO_SOCIO
        where nivel =2
        and codigo LIKE PN_CODIGO_SECTOR ||'%';*/
        SELECT codigo, descripcion
        FROM  VIMACOOP.sifv_actividades_economicas
        WHERE nivel = 2
        AND codigo like pn_codigo_sector ||'%';        
END P_SUBSECTOR;

-----------
PROCEDURE P_INDUSTRIA (PN_CODIGO_SECTOR IN VARCHAR2,PN_CODIGO_SUBSECTOR IN VARCHAR2, C_INDUSTRIA out ref_cursor)
IS
BEGIN
     OPEN C_INDUSTRIA FOR
        /*select CODIGO,DESCRIPCION
        from CONF_ACTIV_ECO_SOCIO
        where nivel =3
        and codigo LIKE PN_CODIGO_SECTOR ||'%'
        And codigo like PN_CODIGO_SUBSECTOR ||'%';*/
        SELECT codigo, descripcion
        FROM VIMACOOP.sifv_actividades_economicas
        WHERE nivel = 3
        AND codigo like pn_codigo_sector ||'%'
        AND codigo like pn_codigo_subsector ||'%';         
END P_INDUSTRIA;

-----------
PROCEDURE P_TIPO_RESIDENCIA (C_TIPO_RESIDENCIA out ref_cursor)
IS
BEGIN
     OPEN C_TIPO_RESIDENCIA FOR
        select 'P' CODIGO,'Propia Hipotecada' DESCRIPCION from dual union
        select 'N' CODIGO,'Propia no Hipotecada ' DESCRIPCION from dual union
        select 'A' CODIGO,'Arrendada' DESCRIPCION from dual union
        select 'S' CODIGO,'Prestada' DESCRIPCION from dual union
        select 'F' CODIGO,'Vive con Familiares' DESCRIPCION from dual ;

END P_TIPO_RESIDENCIA;

-----------
PROCEDURE P_RED_RELACION (C_RED_RELACION out ref_cursor)
IS
BEGIN
    OPEN C_RED_RELACION FOR
        select 'Amigos/Conocidos' DESCRIPCION from dual union
        select 'Parientes' DESCRIPCION from dual union
        select 'Organizaciones' DESCRIPCION from dual union
        select 'Tiendas o Comercios' DESCRIPCION from dual;
END P_RED_RELACION;
-----------
PROCEDURE P_CATEGORIA_OCUPA (C_CATEGORIA_OCUPA OUT REF_CURSOR)
IS
BEGIN
    OPEN C_CATEGORIA_OCUPA FOR
         SELECT *
         FROM SOCIOS_TIPOS_EMPLEO
         ORDER BY CODIGO;
END P_CATEGORIA_OCUPA;

-----------
/*PROCEDURE P_DATOS_TELEFONO_SOCIO (Pn_CodigoSocio           in number,
                                  C_DATOS_SOCIO            OUT REF_CURSOR)
IS
BEGIN
    OPEN C_DATOS_SOCIO FOR
         SELECT socios1.mcli_numero_id,
         case when socios1.sing_tipopersona=1 then
         mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres else
         socios1.mcli_razon_social end nombre_socio,
         (select max(mcli_telefonos) from socios_direcciones1 where codigo_socio=socios1.codigo_socio) telefono
         FROM SOCIOS1
         WHERE  CODIGO_SOCIO=Pn_CodigoSocio;

END P_DATOS_TELEFONO_SOCIO;*/

---
PROCEDURE P_CREA_CUENTAS_AUTO(Pn_CodigoSocio           in number,
                              Pn_Codigo_Empresa        in number,
                              Pn_Codigo_Usuario        in number,
                              Pv_Host                  in varchar2,
                              Pn_codigo_agencia        in number, 
                              Pv_canal                 in varchar2,
                              Pv_Error                 out varchar2)
IS
   ln_existe_cuenta        number:=0;
   ln_cupo_maximo          number:=0;
   lv_mensaje              varchar(200);
   ln_cuen_numero_cuenta   number:=0;
   ln_codigo_socio         number:=0;
   ln_cod_mon              number:=0;
   ln_cod_prod             number :=0;
   ln_fecha_apertura       date;
   ln_fecha_sistema        date;
   Lv_Cedula               varchar2(20);
   Lv_Nombres              varchar2(250);
   Ld_Fecha_Naci           date;
   Ln_Edad                 number;
   lv_crea_cuenta          varchar(10);
   ln_tipo_persona         number;   
   ld_fecha_final          date;
   lv_canal                varchar2(1):=null;
   ld_fecha_registro       date;
   lv_menor_edad           varchar2(1):='N';
   lv_cedula_repr          varchar2(15):=null;
   ln_cod_soc_repr         number; 
   
      
   lv_numregistro          varchar2(10):=null;   
   lv_agencia              varchar2(10):=null;
   ln_existe_socio         number:=0;
   
BEGIN
       FOR C IN (
         SELECT *
         FROM  CAPTA_CREA_PROD_AUTO
         ORDER BY CODIGO_PRODUCTO
       ) LOOP
           --valida que aun no este creada cuenta del producto indicado
           begin
               select nvl(COUNT(cuen_numero_cuenta),0)
               into ln_existe_cuenta
               from capta_cuentas_socios
               where codigo_socio=Pn_CodigoSocio
               and codigo_producto=c.codigo_producto
               and codigo_moneda=c.codigo_moneda
               and codigo_estado in (1,3);
           exception when OTHERS then
               ln_existe_cuenta:=0;
           end;

          if ln_existe_cuenta=0 then
                begin
                /*SELECT mcli_numero_id,
                  CASE WHEN SOCIOS.SING_TIPOPERSONA = 1 THEN mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres
                  ELSE SOCIOS.MCLI_RAZON_SOCIAL END AS SOCIO, mcli_fecnaci,sing_tipopersona
                  INTO   Lv_Cedula,Lv_Nombres, Ld_Fecha_Naci,ln_tipo_persona
                FROM   SOCIOS
                WHERE  codigo_socio = Pn_CodigoSocio
                AND    codigo_empresa = 1;*/
                SELECT mcli_numero_id,  socio, mcli_fecnaci, sing_tipopersona
                INTO   Lv_Cedula, Lv_Nombres, Ld_Fecha_Naci,ln_tipo_persona
                FROM (  select p.numero_identificacion mcli_numero_id, 
                               case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                               else op.razon_social 
                               end socio, pn.fecha_nacimiento as mcli_fecnaci, p.codigo_tipo_persona as sing_tipopersona, p.codigo_persona
                        from vimacoop.pers_personas p
                        left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                        left  join vimacoop.pers_personas_no_naturales op on op.codigo_persona=p.codigo_persona 
                    ) tab 
                WHERE codigo_persona = Pn_CodigoSocio;                
                exception when OTHERS then
                Lv_Cedula  :='.';
                Lv_Nombres :='.';
                end;
                
                ---validad que no se asignen cuentas a socios que son menores de edad(CERTIFICADOS)
                if c.codigo_producto = 2 then
                   if ln_tipo_persona=1 then
                       select F_EDAD_SOCIO(Ld_Fecha_Naci,trunc(sysdate)) into Ln_Edad FROM dual;
                       if nvl(Ln_Edad,0) >= 18 then
                          lv_crea_cuenta:='S';
                        else
                           lv_menor_edad:='S';
                           lv_crea_cuenta:='N';
                           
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
                                WHERE p.codigo_persona = Pn_CodigoSocio;*/
                                
                               select numero_identificacion
                               into lv_cedula_repr 
                                FROM VIMACOOP.pers_personas p
                                where p.codigo_persona = (select codigo_persona_repres 
                                                          from VIMACOOP.Pers_Representantes rp
                                                          WHERE rp.codigo_persona = Pn_CodigoSocio and estado = 1); 
                           exception when no_data_found then
                            lv_cedula_repr:=null;
                           end;
                           
                           if lv_cedula_repr is null then
                              Pv_Error:='Error socios menor de edad no tiene asignado cedula de representante.';
                              return;
                           end if;
                          
                           begin
                             /*select s.codigo_socio into ln_cod_soc_repr from socios s
                             where s.mcli_numero_id = lv_cedula_repr;*/
                             SELECT p.codigo_persona
                             INTO ln_cod_soc_repr 
                             FROM VIMACOOP.pers_personas p
                                 left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                             WHERE p.numero_identificacion = lv_cedula_repr;
                           exception when no_data_found then
                            ln_cod_soc_repr:=null;
                           end;
                           
                           if ln_cod_soc_repr is null then
                              Pv_Error:='Error socios menor de edad no tiene asignado como socio al representante..';
                              return;
                           end if;
                            
                        end if; 
                   else
                       lv_crea_cuenta:='S';
                   end if;
                else
                  ----PARA MENOR DE EDAD---
                  if ln_tipo_persona=1 then
                       select F_EDAD_SOCIO(Ld_Fecha_Naci,trunc(sysdate)) into Ln_Edad FROM dual;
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
                              Pv_Error:='Error socios menor de edad no tiene asignado cedula de representante. Cod.Socio: ' || Pn_CodigoSocio;
                              return;
                           end if;
                          
                           begin
                             /*select s.codigo_socio into ln_cod_soc_repr from socios s
                             where s.mcli_numero_id = lv_cedula_repr;*/
                             SELECT p.codigo_persona
                             INTO ln_cod_soc_repr 
                             FROM VIMACOOP.pers_personas p
                                left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                             WHERE p.numero_identificacion = lv_cedula_repr;
                           exception when no_data_found then
                            ln_cod_soc_repr:=null;
                           end;
                           
                           if ln_cod_soc_repr is null then
                              Pv_Error:='Error socios menor de edad no tiene asignado como socio al representante..';
                              return;
                           end if;
                            
                        end if; 
                   end if;
                   ---
                 lv_crea_cuenta:='S'; 
                end if;
                
                if lv_crea_cuenta = 'S' THEN
                   --==Obtenemos el tipo de canal de las cuentas del socio.
                 /* begin
                     select trim(canal)
                     into lv_canal
                     from  SOCIOS_CUENTAS_TIPO_CANAL
                     where codigo_socio = Pn_CodigoSocio
                     and num_registro = (
                     select max(num_registro) 
                     from SOCIOS_CUENTAS_TIPO_CANAL
                  where codigo_socio = Pn_CodigoSocio);
                  exception when others then
                    Pv_Error:='Error al momento de obtener el tipo de canal. Por favor actualice el tipo de canal en Informacion de socios.';
                    return;
                  end;  
                  
                  if lv_canal not in ('T','E') then
                    Pv_Error:='El tipo de canal no es el correcto canal: ' || lv_canal || ' verifique los datos del socio.';
                    return;
                  end if;*/
                  
                   PK_ASIGNACION_CUENTAS.P_ASIGNA_CUENTA(Pn_Codigo_Empresa,
                                                         1, --Pn_Codigo_moneda
                                                         1, --Pn_Cod_Act_Finan
                                                         1, --Pn_Codigo_Tipo_Cli  in number
                                                         c.codigo_producto, -- Pn_Codigo_Producto
                                                         Pn_CodigoSocio,
                                                         0, --Pn_CuenNumeroCuenta
                                                         Lv_Nombres, --Pv_SinonimoCuen
                                                         Lv_Cedula, --Pv_IdentificaCuen
                                                         Lv_Nombres, --Pv_BeneficiarioCuen
                                                         case when lv_menor_edad ='S' then 4 else 3 end, --Pn_Tipo_firm_codigo
                                                         Pn_Codigo_Usuario,
                                                         Pv_Host,
                                                         'NEW', --Pv_Ejecutar
                                                         case when lv_menor_edad ='S' then 'RP' else 'PR' end,
                                                         case when lv_menor_edad ='S' then ln_cod_soc_repr else 0 end,
                                                         Pn_codigo_agencia, --codigo de agencia donde esta logueado.
                                                         pv_error,
                                                         'NORMAL',
                                                         Pv_canal);
                    if pv_error is not null then
                       return;
                    end if;
                end if;  
           else
               PV_ERROR:='Socio ya tiene asignado cuentas.....';
               return;
           end if;
       END LOOP;
       
        -----Asignacion automatica de los servicios de la Cooperativa al socio
        begin
          select cuen_numero_cuenta
          into ln_cuen_numero_cuenta 
          from capta_cuentas_socios
          where codigo_socio=Pn_CodigoSocio
          and codigo_producto=1
          and codigo_estado in(1,3)
          and codigo_moneda=1
          and codigo_empresa=1;
        exception when others then
           PV_ERROR:='Error al momento de Obtener la cuenta del socio...' || sqlerrm;
           return;
        end; 

           -- Guardamos el registro en nuestra tabla de canales electronicos 
           
         
    begin          
          select cuen_numero_cuenta,
          codigo_socio,
          codigo_moneda,
          cuen_fecha_apertura,
          cuen_fecha_sistema,
          codigo_producto
          into ln_cuen_numero_cuenta ,
          ln_codigo_socio,
          ln_cod_mon,
          ln_fecha_apertura,
          ln_fecha_sistema
          ,
          ln_cod_prod
          from capta_cuentas_socios
          where codigo_socio=Pn_CodigoSocio
          and codigo_producto=1
          and codigo_estado in(1,3)
          and codigo_moneda=1
          and codigo_empresa=1;
        exception when others then
           PV_ERROR:='Error al momento de Obtener la cuenta del socio...' || sqlerrm;
           return;
        end; 
         
    if pv_host ='WEBAccount' and lv_menor_edad <>'N' then
         
       begin
       INSERT INTO "COOPCREA"."DI_CUENTA_WEB_APP" (
        codigo_socio,
        codigo_producto,
        codigo_moneda,
        cuen_numero_cuenta,
        canal,
        cuen_fecha_apertura,
        cuen_fecha_sistema,
        cuen_fecha_transaccion,
        cuen_fecha_certificado,
        codigo_movimiento,
        estado,
        fmodificacion,
        fdesde,
        fhasta
    ) VALUES (
        ln_codigo_socio,
        ln_cod_prod,
        '1',
        ln_cuen_numero_cuenta,
       pv_host,
        ln_fecha_apertura,
        ln_fecha_sistema,
        null,
        null,
        0,
        'A',
        SYSDATE,
        SYSDATE,
        TO_DATE('31/12/2999','DD/MM/YYYY')
    );
         exception when others then
           PV_ERROR:='Error al ingresar en e registro de canales electronicos' || sqlerrm;
           return;
       end;
        
    end if;
    
     PK_INFORMACION_SOCIOS.P_ASIGNA_SERVICIOS_EXTERNOS ( Pn_CodigoSocio,
                                                         ln_cuen_numero_cuenta,
                                                         lv_mensaje,
                                                         pv_error  
                                                        );
     
     if pv_error is not null then
       return;
     end if;  
     
       
exception when OTHERS then
  PV_ERROR:= 'Asignacion de cuentas automaticas: ' || SQLERRM;
END;
--

PROCEDURE P_ASIGNA_SERVICIOS_EXTERNOS (Pn_CodigoSocio           in number,
                                       ln_cuen_numero_cuenta    in number,
                                       lv_mensaje               out varchar2,
                                       pv_error                 out varchar2--,
                                      )
IS
ln_cupo_maximo NUMBER;
ld_fecha_final  DATE;
BEGIN

for serv in(
          SELECT * FROM CONF_SERVICIOS_EXTERNOS 
          where codigo_servicio in(1,3,4,6,7,11)--1 web 3 Transferencias Internas 4 Transferencias Externas, 6 ORDEN DE RETIRO VENT,7 ORDEN RETIRO ATM,  11 tarjeta debito
          ORDER BY CODIGO_SERVICIO
          )
        loop      
          
          begin--Ingreso cabecera
          if serv.codigo_servicio = 1 then
            ln_cupo_maximo:=0;
          end if;
          if serv.codigo_servicio = 3 then --transf. interna
            ln_cupo_maximo:=100000;
          end if;
          if serv.codigo_servicio = 4 then --transf. externa
            ln_cupo_maximo:=5000;
          end if;
          if serv.codigo_servicio = 6 then --orden retiro ventanilla
            ln_cupo_maximo:=5000;
          end if;
          if serv.codigo_servicio = 7 then --orden retiro atm
            ln_cupo_maximo:=600;
          end if;
          if serv.codigo_servicio = 11 then --tarjeta debito
            ln_cupo_maximo:=500;
          end if;
          
            ld_fecha_final:=ADD_MONTHS(trunc(sysdate),120); --10 a?os
            PK_SERVICIOS_CONTRATADOS.P_GRABA_SERV_CONTRATADO('GRABAR',--Pv_Accion      in varchar2,
                                                              serv.codigo_servicio,--PN_CODIGO_SERVICIO    IN NUMBER,
                                                              Pn_CodigoSocio,--PN_CODIGO_SOCIO       IN NUMBER,                                   
                                                              trunc(sysdate),--Pd_FECHAINI           IN DATE,
                                                              ADD_MONTHS(trunc(sysdate),56),--Pd_FECHAFIN           IN DATE,
                                                              ln_cupo_maximo,--Pn_CUPO_MAXIMO        IN NUMBER,
                                                              'A',--Pv_ESTADO             IN VARCHAR2,
                                                              3,--Pn_CODIGO_USUARIO     IN VARCHAR2,
                                                              1,--Pn_CODIGO_AGENCIA     IN NUMBER,
                                                              1,--Pn_CODIGO_SUCURSAL    IN NUMBER,
                                                              1,--Pn_CODIGO_EMPRESA     IN NUMBER,
                                                              lv_mensaje,--PV_Mensaje     out varchar2,
                                                              pv_error--PV_ERROR       OUT VARCHAR2
                                                              );
             IF PV_ERROR IS NOT NULL THEN 
                PV_ERROR:='Error al crear la cabecera del servicio.. ' || pv_error;
                return;
             END IF;
             
          exception when others then
             PV_ERROR:='Error al momento de Asignar los datos de la cabecera de Servicios Contratados...<br>' ||  
                       'Codigo de Servicio: ' || serv.codigo_servicio || sqlerrm;
             return;
          end;
           
        if serv.codigo_servicio <> 1 then
          begin
            PK_SERVICIOS_CONTRATADOS.P_GRABA_DET_SERV_CONT('GRABAR',--Pv_Accion                 in varchar2,
                                                            serv.codigo_servicio,--PN_CODIGO_SERVICIO       IN NUMBER,
                                                            Pn_CodigoSocio,--PN_CODIGO_SOCIO          IN NUMBER,                                   
                                                            1,--PN_CODIGO_PRODUCTO       IN NUMBER,
                                                            1,--PN_CODIGO_MONEDA         IN NUMBER,
                                                            ln_cuen_numero_cuenta,--PN_CUEN_NUMERO_CUENTA    IN NUMBER,
                                                            ln_cupo_maximo,--PN_CUPO_MAXIMO           IN NUMBER,
                                                            trunc(sysdate),--Pd_FECHA_ACTUALIZA       IN DATE,
                                                            3,--Pn_CODIGO_USUARIO        IN VARCHAR2,
                                                            1,--Pn_CODIGO_EMPRESA        IN NUMBER,
                                                            1,--PN_CODIGO_ACT_FINANCIERA  IN NUMBER,
                                                            lv_mensaje,--PV_Mensaje     out varchar2,
                                                            pv_error--PV_ERROR       OUT VARCHAR2
                                                            );
            IF PV_ERROR IS NOT NULL THEN 
               PV_ERROR:='Error al crear el detalle del servicio.. ' || pv_error;
               return;
            END IF;

          exception when others then
             PV_ERROR:='Error al asignar el detalle de los servicios contratados...<br>' ||
                       'Codigo Servicio: ' || serv.codigo_servicio || sqlerrm;
             return;
         end;
        end if;  
      end loop;  
      
END ; 
---------------------------------------------
----------------------------------------------

PROCEDURE P_RECUPERA_TELEFONOS (Pn_CodigoSocio           in number,
                                Pv_ip_maquina            in varchar2,
                                Pn_CodigoSucursal        in number,
                                Pn_CodigoEmpresa         in number,
                                Pv_Num_Extension         out varchar2,
                                C_TELEFONOS              out ref_cursor,
                                PV_ERROR                 OUT VARCHAR2)
IS
BEGIN
      begin
          SELECT NUM_EXTENSION
          INTO Pv_Num_Extension
          FROM CONF_PERMISOS_COMPUTADORAS
          WHERE TRIM(IPMAQUINA)=TRIM(PV_IP_MAQUINA)
          AND CODIGO_SUCURSAL=Pn_CodigoSucursal
          AND CODIGO_EMPRESA=PN_CODIGOEMPRESA;
      exception when OTHERS then
          Pv_Num_Extension:='0';
      end;

      OPEN C_TELEFONOS FOR
         /* SELECT * FROM (
                  select 1 CODIGO, 'SOCIO' TIPO,
                         nvl(NUMERO,0) numero,nvl(COMPANIA,'SIN OPEARADORA') COMPANIA,
                         OBSERVACIONES
                  from  SOCIOS_NUMEROS_CEL
                  where codigo_socio   = Pn_CodigoSocio
                  and   codigo_empresa = 1

                  UNION
                  
                  SELECT 1 CODIGO, 'SOCIO' TIPO, ssdg.sing_telefono_celular, 'SIN OPERADORA' COMPANIA, 'ING.SOCIOS'
                  FROM Socios_Solisoc_Datos_Generales ssdg WHERE CODIGO_SOCIO = Pn_CodigoSocio
                  and sing_telefono_celular not in 
                  (select nvl(NUMERO,0) from  SOCIOS_NUMEROS_CEL
                  where codigo_socio   = ssdg.codigo_socio
                  and   codigo_empresa = 1)
                  
                  UNION 
                                    
                  SELECT 2 CODIGO,'SOCIO' TIPO, MCLI_TELEFONOS, 'CONVENCIONAL' COMPANIA,'TELEFONO CONVENCIONAL'
                  FROM SOCIOS_DIRECCIONES
                  where codigo_socio   = Pn_CodigoSocio
                  and   codigo_empresa = 1
                  
                  UNION 
                  
                  SELECT 2 CODIGO, 'SOCIO' TIPO, ssdg.sing_telefonos, 'CONVENCIONAL' COMPANIA, 'TELEFONO CONVENCIONAL'
                  FROM Socios_Solisoc_Datos_Generales ssdg WHERE CODIGO_SOCIO = Pn_CodigoSocio
                  
                  UNION

                  SELECT 4 CODIGO, 'SOCIO TRAB.' TIPO, TELEFONO, 'GENERAL' COMPANIA, RAZON_SOCIAL
                  FROM SOCIOS_TRABAJO_PRINCIPAL WHERE CODIGO_SOCIO = Pn_CodigoSocio 

                  UNION
                  SELECT 5 CODIGO, 'CONYUGE' TIPO, MCLI_TELEFONOS, 'GENERAL' COMPANIA, 
                  (SELECT max(MCLI_APELLIDOS) || ' ' || max(MCLI_NOMBRES) FROM SOCIOS_DATOS_CONYUGES WHERE CODIGO_SOCIO = SD.CODIGO_SOCIO)
                  FROM SOCIOS_DIRECCIONES_CONYUGES SD WHERE CODIGO_SOCIO = Pn_CodigoSocio                  

                  UNION 
                  
                  SELECT 6 CODIGO, 'FAMILIAR' TIPO, MCLI_TELEF_FAMI, 'GENERAL' COMPANIA, MCLI_FAMI_O_SOCIO
                  FROM SOCIOS_RED_RELACIONES_SOCIO WHERE CODIGO_SOCIO = Pn_CodigoSocio  
                  
                  UNION
                  
                  SELECT 10 CODIGO, 'GARANTE' TIPO,GARA_TELEFONOS,'TELEFONOS' COMPANIA,
                  G.GARA_APELLIDOS || ' ' || G.GARA_NOMBRES || ' CRED #: ' || CC.NUMERO_CREDITO OBSERVACIONES
                  FROM SOCIOS_GARANTES_DIRECCIONES GD,
                  SOCIOS_GARANTES_DATOS_GENERAL G,
                  CRED_GARANTIAS_FIDUCIARIAS GF,
                  CRED_CREDITOS CC
                  WHERE G.CODIGO_SOCIO=Pn_CodigoSocio
                  AND GD.CODIGO_SOCIO=G.CODIGO_SOCIO
                  AND GD.NUMERO_ID_GARANTE=G.CODIGO_NUMERO_ID
                  AND GD.CODIGO_EMPRESA=G.CODIGO_EMPRESA
                  AND G.CODIGO_SOCIO=GF.CODIGO_SOCIO_GARANTE
                  AND G.CODIGO_NUMERO_ID=GF.NUMERO_ID
                  AND G.CODIGO_EMPRESA=GF.CODIGO_EMPRESA
                  AND CC.NUMERO_CREDITO=GF.NUMERO_CREDITO
                  AND CC.ESTADO_CRED='L'
                  AND CC.CODIGO_EMPRESA=G.CODIGO_EMPRESA
                  AND GD.CODIGO_EMPRESA=1
                  
                  UNION
                  
\*                                  
                  SELECT 10 CODIGO, 'GARANTE' TIPO, ssdg.sing_telefono_celular, 'SIN OPERADORA' COMPANIA, 'ING.SOCIOS'
                  FROM Socios_Solisoc_Datos_Generales ssdg WHERE sing_numero_id = 
                  (select max(codigo_numero_id)
                  from socios_garantes_datos_general 
                  where codigo_socio=Pn_CodigoSocio --Pn_CodigoSocio
                  )
                  and sing_telefono_celular not in 
                  (select nvl(NUMERO,0) from  SOCIOS_NUMEROS_CEL
                  where codigo_socio   = (select max(codigo_socio_garante)
                  from socios_garantes_datos_general 
                  where codigo_socio=Pn_CodigoSocio --Pn_CodigoSocio
                  ))                  
                  
                  UNION

                  select 10 CODIGO, 'GARANTE' TIPO,
                         nvl(NUMERO,0) numero,nvl(COMPANIA,'SIN OPEARADORA') COMPANIA,
                         OBSERVACIONES
                  from  SOCIOS_NUMEROS_CEL
                  where codigo_socio   = (select max(codigo_socio_garante)
                  from socios_garantes_datos_general 
                  where codigo_socio=Pn_CodigoSocio
                  )
                 
                  UNION
*\                  

                  SELECT 11 CODIGO,'CONY/GARANTE' TIPO,CONY_GARA_TELEFONOS,'TELEFONOS' COMPANIA,
                  CDG.CONY_GARA_APELLIDOS || ' ' || CDG.CONY_GARA_NOMBRES || ' CRED #: ' || CC.NUMERO_CREDITO OBSERVACIONES
                  FROM
                  SOCIOS_GARANTES_DATOS_GENERAL G,
                  SOCIOS_GARANTES_DATOS_GEN_CONY CDG,
                  SOCIOS_GARANTES_DIRECCION_CONY DCG,
                  CRED_GARANTIAS_FIDUCIARIAS GF,
                  CRED_CREDITOS CC
                  WHERE G.CODIGO_SOCIO=Pn_CodigoSocio
                  AND G.CODIGO_NUMERO_ID=CDG.NUMERO_ID_GARANTE
                  AND G.CODIGO_SOCIO=CDG.CODIGO_SOCIO
                  AND G.CODIGO_EMPRESA=CDG.CODIGO_EMPRESA

                  AND G.CODIGO_NUMERO_ID=DCG.NUMERO_ID_GARANTE
                  AND CDG.CODIGO_SOCIO=DCG.CODIGO_SOCIO
                  AND CDG.CODIGO_EMPRESA=DCG.CODIGO_EMPRESA

                  AND G.CODIGO_NUMERO_ID=GF.NUMERO_ID
                  AND G.CODIGO_SOCIO=GF.CODIGO_SOCIO_GARANTE
                  AND G.CODIGO_EMPRESA=GF.CODIGO_EMPRESA

                  AND CC.NUMERO_CREDITO=GF.NUMERO_CREDITO
                  AND CC.ESTADO_CRED='L'
                  AND CC.CODIGO_EMPRESA=G.CODIGO_EMPRESA

           ) TAB ORDER BY CODIGO;*/
      SELECT * 
      FROM (
             select  1 as codigo, 'SOCIO' as tipo, nvl(numero,null) as numero,
                   ( select opf.nombre from VIMACOOP.Sifv_Operadoras_Fijo opf
                     where opf.codigo_operadora = tf.codigo_operadora ) as compania,
                     tf.observaciones
             from  VIMACOOP.pers_telefonos_fijo tf
             where tf.codigo_persona   = pn_codigosocio
             and   tf.numero_registro  = (select max(numero_registro)
                                          from VIMACOOP.pers_telefonos_fijo 
                                          where codigo_persona = pn_codigosocio) 
             and rownum=1

             union

             select  1 as codigo, 'SOCIO' as tipo, nvl(numero,null) as sing_telefono_celular,
                   ( select opm.nombre 
                     from VIMACOOP.sifv_operadoras_movil opm
                     where opm.codigo_operadora = tm.codigo_operadora ) as compania,
                     'ING.SOCIOS'
             from  VIMACOOP.Pers_Telefonos_Movil tm
             where tm.codigo_persona = pn_codigosocio
             and tm.numero_registro  = (select max(numero_registro)
                                        from VIMACOOP.Pers_Telefonos_Movil 
                                        where codigo_persona = pn_codigosocio) 
             and rownum=1

             union 

             select 2 as codigo, 'SOCIO' as tipo, nvl(numero,null) as mcli_telefonos,
                   ( select nombre 
                     from VIMACOOP.sifv_operadoras_fijo opf
                     where opf.codigo_operadora = tf.codigo_operadora ) as compania,
                     'TELEFONO CONVENCIONAL'
             from  VIMACOOP.pers_telefonos_fijo tf
             where codigo_persona = pn_codigosocio
             and tf.numero_registro = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo
                                       where codigo_persona = pn_codigosocio)
             and tf.codigo_tipo_pertenece  = 2
             and rownum=1

             union 

             select 2 as codigo, 'SOCIO' as tipo, nvl(numero,null) as sing_telefonos,
                   ( select nombre 
                     from VIMACOOP.sifv_operadoras_fijo opf
                     where opf.codigo_operadora = tf.codigo_operadora ) as compania,
                     'TELEFONO CONVENCIONAL'
             from  VIMACOOP.pers_telefonos_fijo tf
             where codigo_persona = pn_codigosocio
             and tf.numero_registro = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo
                                      where codigo_persona = pn_codigosocio)
             and tf.codigo_tipo_pertenece  = 2
             and rownum=1
                 
             union

             select 4 as codigo, 'SOCIO TRAB.' as tipo, nvl(numero,null) as telefono,
                   ( select nombre 
                     from VIMACOOP.sifv_operadoras_fijo opf
                     where opf.codigo_operadora = tf.codigo_operadora ) as compania,
                   ( select t.razon_social
                     from VIMACOOP.pers_fuentes_ingreso t
                     where codigo_persona = pn_codigosocio
                     and numero_registro in (select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                             where codigo_persona = pn_codigosocio and principal=1)
                     and principal = 1 and rownum=1 ) as razon_social
             from  VIMACOOP.pers_telefonos_fijo tf
             where codigo_persona = pn_codigosocio
             and tf.numero_registro = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo
                                       where codigo_persona = pn_codigosocio)
             and tf.codigo_tipo_pertenece  = 2
             and rownum=1

             union

             select 5 as codigo, 'CONYUGE' as tipo,
                  ( select numero from  VIMACOOP.pers_telefonos_fijo tf
                    where tf.codigo_persona = pn.codigo_conyuge
                    and tf.numero_registro  = (select max(numero_registro)
                                               from VIMACOOP.pers_telefonos_fijo where codigo_persona = pn.codigo_conyuge)
                    and rownum = 1
                  ) as mcli_telefonos,
                      
                  ( select ( select opf.nombre  from VIMACOOP.sifv_operadoras_fijo opf
                             where opf.codigo_operadora = tf.codigo_operadora ) 
                    from  VIMACOOP.pers_telefonos_fijo tf
                    where tf.codigo_persona = pn.codigo_conyuge
                    and tf.numero_registro  = (select max(numero_registro)
                                               from VIMACOOP.pers_telefonos_fijo where codigo_persona = pn.codigo_conyuge)
                    and rownum = 1
                  ) as compania,
                      
                  ( select ppn.apellido_paterno||' '||ppn.apellido_materno||' '||ppn.nombres
                    from VIMACOOP.pers_personas_naturales ppn
                    where codigo_persona = pn.codigo_conyuge )
                    
             from VIMACOOP.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
             where p.codigo_persona = pn_codigosocio

             union 
                 
             select 6 as codigo, 'FAMILIAR' as tipo,
                  ( select numero from VIMACOOP.pers_telefonos_movil tm
                    where tm.codigo_persona = pf.codigo_persona_familiar
                    and tm.numero_registro  = (select max(numero_registro)
                                               from VIMACOOP.pers_telefonos_movil where codigo_persona = pf.codigo_persona_familiar)
                    and rownum = 1
                  ) as mcli_telef_fami,
                        
                  ( select ( select opf.nombre  from VIMACOOP.sifv_operadoras_fijo opf
                             where opf.codigo_operadora = tm.codigo_operadora ) 
                    from  VIMACOOP.pers_telefonos_movil tm
                    where tm.codigo_persona = pf.codigo_persona_familiar
                    and tm.numero_registro  = (select max(numero_registro)
                                               from VIMACOOP.pers_telefonos_movil where codigo_persona = pf.codigo_persona_familiar)
                    and rownum = 1
                  ) as compania,
                        
                  ( select ppn.apellido_paterno||' '||ppn.apellido_materno||' '||ppn.nombres
                    from VIMACOOP.pers_personas_naturales ppn
                    where codigo_persona = pf.codigo_persona_familiar 
                  ) as mcli_fami_o_socio
                        
             from VIMACOOP.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left  join VIMACOOP.Pers_Familiares pf on pf.codigo_persona = p.codigo_persona
             where p.codigo_persona = pn_codigosocio

             union
                
             select  10 as codigo, 'GARANTE' as tipo,
                   ( select numero from VIMACOOP.pers_telefonos_movil tm
                     where tm.codigo_persona = g.codigo_socio_garante
                     and tm.numero_registro  = (select max(numero_registro)
                                                from VIMACOOP.pers_telefonos_movil where codigo_persona = g.codigo_socio_garante)
                     and rownum = 1
                   ) as gara_telefonos,
                   ( select ( select opf.nombre  from VIMACOOP.sifv_operadoras_fijo opf
                              where opf.codigo_operadora = tm.codigo_operadora )
                     from VIMACOOP.pers_telefonos_movil tm
                     where tm.codigo_persona = g.codigo_socio_garante
                     and tm.numero_registro  = (select max(numero_registro)
                                                from VIMACOOP.pers_telefonos_movil where codigo_persona = g.codigo_socio_garante)
                     and rownum = 1
                   ) as compania,
                     g.gara_apellidos||' '||g.gara_nombres||' CRED #: '||gf.numero_credito as observaciones
             from VIMACOOP.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  inner join VIMACOOP.pers_direcciones pd on pd.codigo_persona = p.codigo_persona
                  inner join cred_creditos cc on cc.codigo_socio = p.codigo_persona
                  left join socios_garantes_datos_general g on g.codigo_socio = p.codigo_persona
                  left join cred_garantias_fiduciarias gf on gf.numero_credito = cc.numero_credito
             where g.codigo_socio = pn_codigosocio
             and cc.estado_cred   = 'L'

             union

             select  11 as codigo, 'CONY/GARANTE' as tipo,
                   ( select (select numero from VIMACOOP.pers_telefonos_movil tm
                             where tm.codigo_persona = ppn.codigo_conyuge
                             and tm.numero_registro  = (select max(numero_registro)
                                                        from VIMACOOP.pers_telefonos_movil where codigo_persona = ppn.codigo_conyuge)
                             and rownum = 1) 
                     from VIMACOOP.pers_personas pp
                          left  join VIMACOOP.pers_personas_naturales ppn on ppn.codigo_persona = pp.codigo_persona
                     where pp.codigo_persona = gf.codigo_socio_garante
                   ) as cony_gara_telefonos,

                   ( select (select ( select opf.nombre  from VIMACOOP.sifv_operadoras_fijo opf
                                      where opf.codigo_operadora = tm.codigo_operadora )
                             from VIMACOOP.pers_telefonos_movil tm
                             where tm.codigo_persona = ppn.codigo_conyuge
                             and tm.numero_registro  = (select max(numero_registro)
                                                        from VIMACOOP.pers_telefonos_movil where codigo_persona = ppn.codigo_conyuge)
                             and rownum = 1) 
                     from VIMACOOP.pers_personas pp
                          left  join VIMACOOP.pers_personas_naturales ppn on ppn.codigo_persona = pp.codigo_persona
                     where pp.codigo_persona = gf.codigo_socio_garante
                   ) as compania,
                       
                     cdg.cony_gara_apellidos || ' ' || cdg.cony_gara_nombres || ' CRED #: ' || cc.numero_credito as observaciones
             from VIMACOOP.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  inner join VIMACOOP.pers_direcciones pd on pd.codigo_persona = p.codigo_persona
                  inner join cred_creditos cc on cc.codigo_socio = p.codigo_persona
                  left join socios_garantes_datos_gen_cony cdg on cdg.codigo_socio = p.codigo_persona
                  left join cred_garantias_fiduciarias gf on gf.numero_credito = cc.numero_credito
             where cdg.codigo_socio = pn_codigosocio
             and cc.estado_cred     = 'L'
           ) tab 
      ORDER BY codigo; 
exception when OTHERS then
  PV_ERROR:=SQLERRM;
end P_RECUPERA_TELEFONOS;

PROCEDURE P_TIPOS_RELACION_COOP (C_TIPOS_VINCULACION out ref_cursor)
IS
BEGIN

     OPEN C_TIPOS_VINCULACION FOR
          SELECT * FROM socios_tipo_rela_coop order by TIPO_RELA;
END P_TIPOS_RELACION_COOP;

PROCEDURE P_INGRESO_SOCIOS_NO_ACEPTADOS (Pv_NumID           in varchar2,
                                         Pv_Apellidos       in varchar2,
                                         Pv_Nombres         in varchar2,
                                         pv_Observaciones   in varchar2,
                                         Pn_CodigoSucursal  in number,
                                         Pn_CodigoUsuario   in number,
                                         Pd_Fecha           in date,
                                         pv_telefono        in varchar,
                                        /* pv_tipo_operacion  in varchar,
                                         pd_fecha_tentativa in date,
                                         pn_capital         in number,
                                         pn_tasa            in number,
                                         pn_plazo           in number,*/
                                         pb_foto            in blob,
                                         pv_nomb_empresa    in varchar2,
                                         pv_accion          in varchar2,
                                         pv_error           out varchar2)
IS
   ln_existe number :=0;

BEGIN

  /*select count(*) 
  into ln_existe 
  from socios s
  where s.mcli_numero_id =Pv_NumID; -- MCLI_NUMERO_ID
   
  if ln_existe > 0 then
    Pv_Error:= 'La identificacion ya existe como socio de la cooperativa';
    return;
  end if;*/
    
   
  if pv_accion='GRABAR' then
    INSERT INTO SOCIOS_PERSONAS_NO_ACEPTADOS
    VALUES(trim(Pv_NumID),
           Pv_Apellidos,
           Pv_Nombres,
           Pv_Observaciones,
           Pn_CodigoSucursal,Pn_CodigoUsuario,
           sysdate,               --Pd_Fecha,
           pv_telefono,           --VARCHAR2(10),
           pb_foto,
           pv_nomb_empresa,
           1);
          
   else
     delete from SOCIOS_PERSONAS_NO_ACEPTADOS
     where NUM_IDENTIFICACION=Pv_NumID;
   end if;
EXCEPTION WHEN OTHERS THEN
        Pv_Error:= 'PROCEDIMIENTO : P_INGRESO_SOCIOS_NO_ACEPTADOS<br> ERROR... '||sqlerrm;
END;

PROCEDURE P_LISTA_TRANSACC_GESTIONES  (pv_tipo_busqueda      in varchar2,
                                       pv_filtro             in varchar2,
                                       pd_fecha_inicial      in date,
                                       pd_fecha_final        in date,
                                       pv_error              out varchar2,
                                       C_TRANSACC_GESTION    out ref_cursor)
IS
BEGIN
  if pv_tipo_busqueda = 'ID' then
    OPEN C_TRANSACC_GESTION FOR
       /* select  sna.num_identificacion,
                case when length(trim(sna.num_identificacion))=10 then 'CEDULA'
                     when  length(trim(sna.num_identificacion))=13 then 'RUC'
                else 'PASAPORTE' end TIPO_IDENTIFICACION,
                sna.apellidos || ' ' || sna.nombres nombres,
                gps.tipo_operacion,
                sna.codigo_usuario,
               (select usu_apellidos || ' ' || usu_nombres
                from sifv_usuarios_sistema
                where codigo_usuario=gps.codigo_usuario) as oficial_gestion,
                gps.fecha_gestion,
                TRUNC(gps.fecha_gestion)+90 as fecha_vencimiento,
                sna.codigo_sucursal,
               (select descripcion from sifv_sucursales
                where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                sna.telefono, sna.observaciones, nvl(gps.tasa,0) as tasa, gps.num_gestion, gps.estado
                
        from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
        where sna.num_identificacion=pv_filtro
        and sna.num_identificacion = gps.num_identificacion;*/
        --and  trunc(sysdate) < TRUNC(gps.fecha_gestion)+90;      
        select  sna.num_identificacion,
                case when length(trim(sna.num_identificacion))=10 then 'CEDULA'
                     when  length(trim(sna.num_identificacion))=13 then 'RUC'
                else 'PASAPORTE' end TIPO_IDENTIFICACION,
                to_char(sna.apellidos) || ' ' ||to_char(sna.nombres) nombres,
                'GESTIONES' tipo_operacion,
                sna.codigo_usuario,
               (select usu_apellidos || ' ' || usu_nombres
                from sifv_usuarios_sistema
                where codigo_usuario=sna.codigo_usuario) as oficial_gestion,
                sna.fecha fecha_gestion,
                TRUNC(sna.fecha)+90 as fecha_vencimiento,
                sna.codigo_sucursal,
               (select descripcion from sifv_sucursales
                where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                sna.telefono, to_char(sna.observaciones), 0 as tasa, 0 num_gestion, 'G' estado
        from SOCIOS_PERSONAS_NO_ACEPTADOS sna
        where sna.num_identificacion = pv_filtro
        union all
        select  gps.num_identificacion,
                case when length(trim(gps.num_identificacion)) = 10 then 'CEDULA'
                     when length(trim(gps.num_identificacion)) = 13 then 'RUC'
                else 'PASAPORTE' end TIPO_IDENTIFICACION,
                'INGRESO' nombres,
                gps.tipo_operacion,
                gps.codigo_usuario,
               (select usu_apellidos || ' ' || usu_nombres
                from sifv_usuarios_sistema
                where codigo_usuario = gps.codigo_usuario) as oficial_gestion,
                gps.fecha_gestion,
                TRUNC(gps.fecha_gestion)+90 as fecha_vencimiento,
                gps.codigo_sucursal,
               (select descripcion from sifv_sucursales
                where codigo_sucursal = gps.codigo_sucursal) descripcion_sucursal,
                'INGRESO' telefono, gps.observacion, nvl(gps.tasa,0) as tasa, gps.num_gestion, gps.estado
        from socios_gestion_posibles_soc gps
        where gps.num_identificacion = pv_filtro;
  end if;
  
  if pv_tipo_busqueda = 'NOM' then
    OPEN C_TRANSACC_GESTION FOR
        select  sna.num_identificacion,
                case when length(trim(sna.num_identificacion))=10 then 'CEDULA'
                     when  length(trim(sna.num_identificacion))=13 then 'RUC'
                else 'PASAPORTE' end TIPO_IDENTIFICACION,
                sna.apellidos || ' ' || sna.nombres nombres,
                gps.tipo_operacion,
                sna.codigo_usuario,
               (select usu_apellidos || ' ' || usu_nombres
                from sifv_usuarios_sistema
                where codigo_usuario=gps.codigo_usuario) as oficial_gestion,
                gps.fecha_gestion,
                TRUNC(gps.fecha_gestion)+90 as fecha_vencimiento,
                sna.codigo_sucursal,
               (select descripcion from sifv_sucursales
                where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                sna.telefono, sna.observaciones, nvl(gps.tasa,0) as tasa, gps.num_gestion, gps.estado
                
        from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
        where upper(sna.apellidos || sna.nombres) like '%'||upper(pv_filtro)||'%'
        and sna.num_identificacion = gps.num_identificacion 
        and  trunc(sysdate) < TRUNC(gps.fecha_gestion)+90            
        order by trim(nombres);
        
  end if;
  
  if pv_tipo_busqueda = 'FE' then
    OPEN C_TRANSACC_GESTION FOR
        select  sna.num_identificacion,
                case when length(trim(sna.num_identificacion))=10 then 'CEDULA'
                     when  length(trim(sna.num_identificacion))=13 then 'RUC'
                else 'PASAPORTE' end TIPO_IDENTIFICACION,
                sna.apellidos || ' ' || sna.nombres nombres,
                gps.tipo_operacion,
                sna.codigo_usuario,
               (select usu_apellidos || ' ' || usu_nombres
                from sifv_usuarios_sistema
                where codigo_usuario=gps.codigo_usuario) as oficial_gestion,
                gps.fecha_gestion,
                TRUNC(gps.fecha_gestion)+90 as fecha_vencimiento,
                sna.codigo_sucursal,
               (select descripcion from sifv_sucursales
                where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                sna.telefono, sna.observaciones, nvl(gps.tasa,0) as tasa, gps.num_gestion, gps.estado
                
        from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
        where trunc(sna.fecha) between pd_fecha_inicial and pd_fecha_final
        and sna.num_identificacion = gps.num_identificacion 
        --and  trunc(sysdate) < TRUNC(gps.fecha_gestion)+90            
        order by trim(nombres);
  end if;
  
  if pv_tipo_busqueda = 'USU' then
    OPEN C_TRANSACC_GESTION FOR
        select  sna.num_identificacion,
                case when length(trim(sna.num_identificacion))=10 then 'CEDULA'
                     when  length(trim(sna.num_identificacion))=13 then 'RUC'
                else 'PASAPORTE' end TIPO_IDENTIFICACION,
                sna.apellidos || ' ' || sna.nombres nombres,
                gps.tipo_operacion,
                sna.codigo_usuario,
               (select usu_apellidos || ' ' || usu_nombres
                from sifv_usuarios_sistema
                where codigo_usuario=gps.codigo_usuario) as oficial_gestion,
                gps.fecha_gestion,
                TRUNC(gps.fecha_gestion)+90 as fecha_vencimiento,
                sna.codigo_sucursal,
               (select descripcion from sifv_sucursales
                where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                sna.telefono, sna.observaciones, nvl(gps.tasa,0) as tasa, gps.num_gestion, gps.estado
                
        from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
        where sna.codigo_usuario = pv_filtro
        and sna.num_identificacion = gps.num_identificacion
        and  trunc(sysdate) < TRUNC(gps.fecha_gestion)+90        
        order by trim(nombres);
  end if;
  
  if pv_tipo_busqueda = 'TO' then
  OPEN C_TRANSACC_GESTION FOR
        select  sna.num_identificacion,
                case when length(trim(sna.num_identificacion))=10 then 'CEDULA'
                     when  length(trim(sna.num_identificacion))=13 then 'RUC'
                else 'PASAPORTE' end TIPO_IDENTIFICACION,
                sna.apellidos || ' ' || sna.nombres nombres,
                gps.tipo_operacion,
                sna.codigo_usuario,
               (select usu_apellidos || ' ' || usu_nombres
                from sifv_usuarios_sistema
                where codigo_usuario=gps.codigo_usuario) as oficial_gestion,
                gps.fecha_gestion,
                TRUNC(gps.fecha_gestion)+90 as fecha_vencimiento,
                sna.codigo_sucursal,
               (select descripcion from sifv_sucursales
                where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                sna.telefono, sna.observaciones, nvl(gps.tasa,0) as tasa, gps.num_gestion, gps.estado
                
        from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
        where gps.tipo_operacion = pv_filtro
        and sna.num_identificacion = gps.num_identificacion
        and  trunc(sysdate) < TRUNC(gps.fecha_gestion)+90        
        order by trim(nombres);
  end if;
EXCEPTION WHEN OTHERS THEN
  pv_error:='Error al momento de recuperar la informacion: ' || sqlerrm;  
END P_LISTA_TRANSACC_GESTIONES;

PROCEDURE P_LISTA_SOCIOS_NO_ACEPTADOS (pv_tipo_busqueda      in varchar2,
                                       pv_filtro             in varchar2,
                                       pd_fecha_inicial      in date,
                                       pd_fecha_final        in date,
                                       pv_error              out varchar2,
                                       C_SOCIOS_NO_ACEPTADOS out ref_cursor)
IS
     ln_existe number:= 0;
BEGIN
                                     
   select count(*) 
   into ln_existe
   from socios_gestion_posibles_soc 
   where num_identificacion = pv_filtro; 
   
  if pv_tipo_busqueda = 'ID' then
    OPEN C_SOCIOS_NO_ACEPTADOS FOR
        select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
           sna.observaciones, sna.codigo_sucursal,
           (select descripcion 
            from sifv_sucursales
            where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
            sna.codigo_usuario,
            (select usu_apellidos || ' ' || usu_nombres
            from sifv_usuarios_sistema
            where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
            sna.fecha,sna.telefono,
            tipo_operacion
        from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
        where sna.num_identificacion=pv_filtro
        and sna.num_identificacion = gps.num_identificacion (+);
   end if;
  
  if pv_tipo_busqueda = 'NOM' then
    OPEN C_SOCIOS_NO_ACEPTADOS FOR
      select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
             sna.observaciones, sna.codigo_sucursal,
             (select descripcion 
              from sifv_sucursales
              where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
              sna.codigo_usuario,
              (select usu_apellidos || ' ' || usu_nombres
              from sifv_usuarios_sistema
              where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
              sna.fecha,sna.telefono,
              tipo_operacion
          from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
          where upper(sna.apellidos || sna.nombres) like '%'||upper(pv_filtro)||'%'
          and sna.num_identificacion = gps.num_identificacion (+)
          order by trim(nombres);
        
  end if;
  
  --if pv_tipo_busqueda = 'FE' then
  --  OPEN C_SOCIOS_NO_ACEPTADOS FOR
  --    select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
  --           sna.observaciones, sna.codigo_sucursal,
  --           (select descripcion 
  --            from sifv_sucursales
  --            where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
  --            sna.codigo_usuario,
  --            (select usu_apellidos || ' ' || usu_nombres
  --            from sifv_usuarios_sistema
  --            where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
  --            sna.fecha,sna.telefono,sna.tipo_operacion
  --        from SOCIOS_PERSONAS_NO_ACEPTADOS sna
  --        where trunc(sna.fecha) between pd_fecha_inicial and pd_fecha_final
  --        order by trim(nombres);
  --end if;
  
  if pv_tipo_busqueda = 'USU' then
    OPEN C_SOCIOS_NO_ACEPTADOS FOR
      select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
             sna.observaciones, sna.codigo_sucursal,
             (select descripcion 
              from sifv_sucursales
              where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
              sna.codigo_usuario,
              (select usu_apellidos || ' ' || usu_nombres
              from sifv_usuarios_sistema
              where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
              sna.fecha,sna.telefono,
              tipo_operacion
          from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
          where sna.codigo_usuario = pv_filtro
          and sna.num_identificacion = gps.num_identificacion(+)
          order by trim(nombres);
  end if;
  
  if pv_tipo_busqueda = 'TO' then
  OPEN C_SOCIOS_NO_ACEPTADOS FOR
    select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
           sna.observaciones, sna.codigo_sucursal,
           (select descripcion 
            from sifv_sucursales
            where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
            sna.codigo_usuario,
            (select usu_apellidos || ' ' || usu_nombres
            from sifv_usuarios_sistema
            where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
            sna.fecha,sna.telefono, gps.tipo_operacion
        from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
        where gps.tipo_operacion = pv_tipo_busqueda
        and sna.num_identificacion = gps.num_identificacion (+)
        order by trim(nombres);
  end if;
EXCEPTION WHEN OTHERS THEN
  pv_error:='Error al momento de recuperar la informacion: ' || sqlerrm;  
END P_LISTA_SOCIOS_NO_ACEPTADOS;

PROCEDURE P_CONSUL_SOCIOS_APROB_CONSEJO (Pd_Fecha_Ini        in date,
                                         Pd_Fecha_Fin        in date,
                                         Pv_opcion           in varchar2,
                                         Pv_Error            out varchar2,
                                         C_CONSULTA          out ref_cursor)
IS

BEGIN
     IF Pv_opcion='P' then --pendientes de aprobacion por el consejo de administracion.
         OPEN C_CONSULTA FOR
              /*SELECT S.CODIGO_SUCURSAL, SG.CODIGO_SOCIO,
              CASE WHEN S.SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT  || ' ' || MCLI_APELLIDO_MAT|| ' ' || MCLI_NOMBRES
              ELSE MCLI_RAZON_SOCIAL END NOMBRES, SING_FECSOLI FECHA_INGRESO, NULL FECHA_APROBACION, NULL NUMERO_ACTA
              FROM SOCIOS_SOLISOC_DATOS_GENERALES SG, SOCIOS S
              WHERE TRUNC(SING_FECSOLI)>=TRUNC(Pd_Fecha_Ini)
              AND TRUNC(SING_FECSOLI)<=TRUNC(Pd_Fecha_Fin)
              AND SG.CODIGO_SOCIO NOT IN
              (SELECT CODIGO_SOCIO FROM SOCIOS_APROBACION_CONSEJO)
              AND SG.CODIGO_SOCIO=S.CODIGO_SOCIO
              order by SG.codigo_socio;*/
              SELECT ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as codigo_sucursal, p.codigo_persona as codigo_socio,
                     case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                     else pnn.razon_social 
                     end nombres, 
                     p.fecha_usuario_registra as fecha_ingreso, null fecha_aprobacion, null numero_acta
              FROM VIMACOOP.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                  left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona
              WHERE trunc(p.fecha_usuario_registra) >= TRUNC(Pd_Fecha_Ini)
              AND   trunc(p.fecha_usuario_registra) <= TRUNC(Pd_Fecha_Fin)
              AND    p.codigo_persona not in ( select codigo_socio 
                                               from socios_aprobacion_consejo ) ;              
     ELSE --todos los aprobados
         OPEN C_CONSULTA FOR
              /*SELECT S.CODIGO_SUCURSAL, SG.CODIGO_SOCIO,
              CASE WHEN S.SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT || ' ' ||  MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES
              ELSE MCLI_RAZON_SOCIAL END NOMBRES, SING_FECSOLI FECHA_INGRESO,SC.FECHA_APROBACION, SC.NUMERO_ACTA
              FROM SOCIOS_SOLISOC_DATOS_GENERALES SG, SOCIOS S, SOCIOS_APROBACION_CONSEJO SC
              WHERE TRUNC(SING_FECSOLI)>=TRUNC(Pd_Fecha_Ini)
              AND TRUNC(SING_FECSOLI)<=TRUNC(Pd_Fecha_Fin)
              AND S.CODIGO_SOCIO=SC.CODIGO_SOCIO
              AND S.CODIGO_SOCIO=SG.CODIGO_SOCIO
              ORDER BY SG.CODIGO_SOCIO;*/
              SELECT ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as codigo_sucursal, p.codigo_persona as codigo_socio,
                     case when p.codigo_tipo_persona=1 then pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                     else pnn.razon_social 
                     end nombres, 
                     p.fecha_usuario_registra as fecha_ingreso, null fecha_aprobacion, null numero_acta
              FROM vimacoop.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left  join vimacoop.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                  left  join socios_aprobacion_consejo sap on p.codigo_persona = sap.codigo_socio
              WHERE trunc(p.fecha_usuario_registra) >= TRUNC(Pd_Fecha_Ini)
              AND   trunc(p.fecha_usuario_registra) <= TRUNC(Pd_Fecha_Fin)
              ORDER BY p.codigo_persona;              
     END IF;
exception when OTHERS then
     PV_ERROR:=SQLERRM;
END P_CONSUL_SOCIOS_APROB_CONSEJO;

----
PROCEDURE P_GRABA_APROB_CONSEJO (Pn_CodigoSocio      in number,
                                 Pd_Fecha_Aprob      in date,
                                 Pv_Num_Acta         in varchar2,
                                 Pn_CodUsuario       in number,
                                 Pn_Empresa          in number,
                                 Pv_opcion           in varchar2,
                                 Pv_Error            out varchar2)

IS

BEGIN
       --Valida permisos
       p_valida_permisos_opciones(Pn_CodUsuario, --pn_codigo_usuario
                                  'B43', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos

     IF Pv_opcion='GRABAR' then --GRABAR
            
         DELETE FROM SOCIOS_APROBACION_CONSEJO WHERE CODIGO_SOCIO=Pn_CodigoSocio and CODIGO_EMPRESA=Pn_Empresa;

         INSERT INTO SOCIOS_APROBACION_CONSEJO
         VALUES (
         Pn_CodigoSocio,
         Pd_Fecha_Aprob,
         Pv_Num_Acta,
         Pn_CodUsuario,
         Pn_Empresa,
         'I');
     ELSE --ELIMINAR
         DELETE FROM SOCIOS_APROBACION_CONSEJO WHERE CODIGO_SOCIO=Pn_CodigoSocio and CODIGO_EMPRESA=Pn_Empresa;
     END IF;
exception when OTHERS then
     PV_ERROR:='Error al grabar los Datos de Aprobacion del Socio por parte del Consejo. '||SQLERRM;
END P_GRABA_APROB_CONSEJO;

  --===================================================================
  --GRABA FLUJO CAJA
  --===================================================================
  PROCEDURE P_GRABA_INF_FINANCIERA_SOCIO (Pn_Codigo_Empresa               in number,
                                          Pn_Codigo_Moneda                in number,
                                          Pn_Codigo_Socio                 in number,
                                          Pn_Monto_Endeudamiento          in number,
                                          Pn_Cuota_Paga                   in number,
                                          Pv_CodActNegocio                in varchar2,
                                          Pv_Tamano_Negocio               in varchar2,
                                          Pn_Codigo_Tipo_Negocio          in number,
                                          Pn_Ingresos_Ventas_Contado      in number,
                                          Pn_Recuperacion_Ctas_Cobrar     in number,
                                          Pn_Compras_Costos_ventas        in number,
                                          Pn_Mano_Obra_directa            in number,
                                          Pn_Gastos_Empresa               in number,
                                          Pn_Deuda_Financiera_Negocio     in number,
                                          Pv_Tipo_Nivel                   in varchar2,
                                          Pv_Nombre_negocio               in varchar2,
                                          Pv_cargo_negocio                in varchar2,
                                          Pv_fechaing_negocio             in varchar2,
                                          Pn_ingreso_negocio              in number,
                                          Pv_actividad_negocio            in varchar2,
                                          Pv_direccion_negocio            in varchar2,
                                          Pv_telefono_negocio             in varchar2)

  IS
  BEGIN

      INSERT INTO SOCIOS_INFO_FINANCIERA_CREDITO
      VALUES( Pn_Codigo_Empresa,
              Pn_Codigo_Moneda,Pn_Codigo_Socio,'S',
              Pn_Monto_Endeudamiento,Pn_Cuota_Paga,
              Pv_CodActNegocio,Pv_Tamano_Negocio,
              Pn_Codigo_Tipo_Negocio,Pn_Ingresos_Ventas_Contado,
              Pn_Recuperacion_Ctas_Cobrar,Pn_Compras_Costos_ventas,
              Pn_Mano_Obra_directa,Pn_Gastos_Empresa,
              Pn_Deuda_Financiera_Negocio,Pv_Tipo_Nivel,
              Pv_Nombre_negocio ,
              Pv_cargo_negocio ,
              Pv_fechaing_negocio,
              Pn_ingreso_negocio,
              Pv_actividad_negocio ,
              Pv_direccion_negocio ,
              Pv_telefono_negocio );

  END P_GRABA_INF_FINANCIERA_SOCIO;

  --===================================================================
  --===================================================================

  PROCEDURE P_GRABA_INGRESOS_SOCIOS ( Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Moneda     in number,
                                      Pn_Codigo_Socio      in number,
                                      Pv_Cue_Codigo        in varchar2,
                                      Pv_Cue_Descripcion   in varchar2,
                                      Pn_Valor             in number,
                                      Pv_Observacion       in varchar2,
                                      Pv_Primera_vez       in varchar2)
  IS
    ln_sing_tipo_edad_socio   number:=0;
  BEGIN
    if(Pv_Primera_vez='E')then
       DELETE FROM SOCIOS_INGRESOS_EGRESOS_CRED
       WHERE CODIGO_SOCIO= Pn_Codigo_Socio 
       --AND CODIGO = Pv_Cue_Codigo
       AND CODIGO_EMPRESA=1 
       AND TIPO='I';                               
    else
      begin
        select sing_tipo_edad_socio
        into ln_sing_tipo_edad_socio
        from socios_solisoc_pers_natural1
        where codigo_socio =Pn_Codigo_Socio;
      exception when others then
        ln_sing_tipo_edad_socio:=0;
      end;
      --==2 = Menor de edad
      --==menor de edad no tiene ingresos egresos activos pasivos.
      if ln_sing_tipo_edad_socio = 2 then
        return;
      end if;
      
      if(Pv_Primera_vez='S')then
         DELETE FROM SOCIOS_INGRESOS_EGRESOS_CRED
         WHERE CODIGO_SOCIO= Pn_Codigo_Socio 
         --AND CODIGO = Pv_Cue_Codigo
         AND CODIGO_EMPRESA=1 
         AND TIPO='I';
      end if;

      INSERT INTO SOCIOS_INGRESOS_EGRESOS_CRED
      VALUES( Pn_Codigo_Empresa,Pn_Codigo_Moneda,Pn_Codigo_Socio,
              Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'I',
              Pv_Observacion);
     end if;
  END P_GRABA_INGRESOS_SOCIOS;

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_EGRESOS_SOCIOS (  Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Moneda     in number,
                                      Pn_Codigo_Socio      in number,
                                      Pv_Cue_Codigo        in varchar2,
                                      Pv_Cue_Descripcion   in varchar2,
                                      Pn_Valor             in number,
                                      Pv_Observacion       in varchar2,
                                      Pv_Primera_vez       in varchar2)
  IS
    ln_sing_tipo_edad_socio   number:=0;
  BEGIN
    if(Pv_Primera_vez='E')then
      DELETE FROM SOCIOS_INGRESOS_EGRESOS_CRED
      WHERE CODIGO_SOCIO= Pn_Codigo_Socio 
        --AND CODIGO = Pv_Cue_Codigo
      AND CODIGO_EMPRESA=1 AND TIPO='E';
    else
      begin
        select sing_tipo_edad_socio
        into ln_sing_tipo_edad_socio
        from socios_solisoc_pers_natural1
        where codigo_socio =Pn_Codigo_Socio;
      exception when others then
        ln_sing_tipo_edad_socio:=0;
      end;
      --==2 = Menor de edad
      --==menor de edad no tiene ingresos egresos activos pasivos.
      if ln_sing_tipo_edad_socio = 2 then
        return;
      end if;
      
      if(Pv_Primera_vez='S')then
        DELETE FROM SOCIOS_INGRESOS_EGRESOS_CRED
        WHERE CODIGO_SOCIO= Pn_Codigo_Socio 
        --AND CODIGO = Pv_Cue_Codigo
        AND CODIGO_EMPRESA=1 AND TIPO='E';
      end if;

        INSERT INTO SOCIOS_INGRESOS_EGRESOS_CRED
        VALUES(  Pn_Codigo_Empresa,Pn_Codigo_Moneda,Pn_Codigo_Socio,
                Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'E',
                Pv_Observacion);
    end if;
  END P_GRABA_EGRESOS_SOCIOS;

  --===================================================================
  --===================================================================
  --GRABA INFORMACION FINANCIERA
  --===================================================================
  PROCEDURE P_GRABA_ACTIVOS_SOCIOS (  Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Moneda     in number,
                                      Pn_Codigo_Socio      in number,
                                      Pv_Cue_Codigo        in varchar2,
                                      Pv_Cue_Descripcion   in varchar2,
                                      Pn_Valor             in number,
                                      Pv_Observacion       in varchar2,
                                      Pv_Primera_vez       in varchar2)
  IS
     ln_sing_tipo_edad_socio    number:=0;
   BEGIN
     if(Pv_Primera_vez='E') then
       DELETE FROM SOCIOS_ACTIVOS_PASIVOS_CREDITO
        WHERE CODIGO_SOCIO= Pn_Codigo_Socio
        --AND CUE_CODIGO =Pv_Cue_Codigo
        AND CODIGO_EMPRESA=1 AND TIPO='A';
     else
       begin
        select sing_tipo_edad_socio
        into ln_sing_tipo_edad_socio
        from socios_solisoc_pers_natural1
        where codigo_socio =Pn_Codigo_Socio;
      exception when others then
        ln_sing_tipo_edad_socio:=0;
      end;
      --==2 = Menor de edad
      --==menor de edad no tiene ingresos egresos activos pasivos.
      if ln_sing_tipo_edad_socio = 2 then
        return;
      end if;
      
       if(Pv_Primera_vez='S')then
        DELETE FROM SOCIOS_ACTIVOS_PASIVOS_CREDITO
        WHERE CODIGO_SOCIO= Pn_Codigo_Socio
        --AND CUE_CODIGO =Pv_Cue_Codigo
        AND CODIGO_EMPRESA=1 AND TIPO='A';
       end if;

        INSERT INTO SOCIOS_ACTIVOS_PASIVOS_CREDITO
        VALUES(Pn_Codigo_Empresa,Pn_Codigo_Moneda,Pn_Codigo_Socio,
               Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'A',
               Pv_Observacion);
       end if;
  END P_GRABA_ACTIVOS_SOCIOS;

  --===================================================================
  --===================================================================
  PROCEDURE P_GRABA_PASIVOS_SOCIOS (  Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Moneda     in number,
                                      Pn_Codigo_Socio      in number,
                                      Pv_Cue_Codigo        in varchar2,
                                      Pv_Cue_Descripcion   in varchar2,
                                      Pn_Valor             in number,
                                      Pv_Observacion       in varchar2,
                                      Pv_Primera_vez       in varchar2)
  IS
    ln_sing_tipo_edad_socio   number:=0;
  BEGIN
     if(Pv_Primera_vez='E')then
         DELETE FROM SOCIOS_ACTIVOS_PASIVOS_CREDITO
         WHERE CODIGO_SOCIO= Pn_Codigo_Socio
         --AND CUE_CODIGO =Pv_Cue_Codigo
         AND CODIGO_EMPRESA=1 AND TIPO='P';
     else
       begin
        select sing_tipo_edad_socio
        into ln_sing_tipo_edad_socio
        from socios_solisoc_pers_natural1
        where codigo_socio =Pn_Codigo_Socio;
      exception when others then
        ln_sing_tipo_edad_socio:=0;
      end;
      --==2 = Menor de edad
      --==menor de edad no tiene ingresos egresos activos pasivos.
      if ln_sing_tipo_edad_socio = 2 then
        return;
      end if;
      
       if(Pv_Primera_vez='S')then
         DELETE FROM SOCIOS_ACTIVOS_PASIVOS_CREDITO
         WHERE CODIGO_SOCIO= Pn_Codigo_Socio
         --AND CUE_CODIGO =Pv_Cue_Codigo
         AND CODIGO_EMPRESA=1 AND TIPO='P';
       end if;
     
       INSERT INTO SOCIOS_ACTIVOS_PASIVOS_CREDITO
        VALUES(Pn_Codigo_Empresa,Pn_Codigo_Moneda,Pn_Codigo_Socio,
               Pv_Cue_Codigo,Pv_Cue_Descripcion,Pn_Valor,'P',
               Pv_Observacion);
     end if;
  END P_GRABA_PASIVOS_SOCIOS;

  ---==================================================================
  ---==================================================================

  PROCEDURE P_INFORMACION_FINAN_CAJA( Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_Socio      in number,
                                      Pn_activos           out number,
                                      Pn_pasivos           out number,
                                      Pn_patrimonio        out number,
                                      Pn_ingresos          out number,
                                      Pn_egresos           out number,
                                      C_SOCIOS_ACTIVOS     OUT ref_cursor,
                                      C_SOCIOS_PASIVOS     OUT ref_cursor,
                                      C_SOCIOS_INGRESOS    OUT ref_cursor,
                                      C_SOCIOS_EGRESOS     OUT ref_cursor,
                                      C_INFO_FINAN_SOCIO   OUT ref_cursor,
                                      Pv_Error             out varchar2)
      IS

      TOT_ACTIVOS  NUMBER(16, 2):=0;
      TOT_PASIVOS  NUMBER(16, 2):=0;
      TPATRIMONIO  NUMBER(16, 2):=0;
      TOT_INGRESOS NUMBER(16, 2):=0;
      TOT_EGRESOS  NUMBER(16, 2):=0;
      ln_codigo_cony            number:=0;
      ln_codigo_tipo_persona    number:=1;
      lv_error                  varchar2(2000);
      
      BEGIN
        
      --==obtenemos el tipo de persona==--
      begin
        select codigo_tipo_persona
        into ln_codigo_tipo_persona
        from vimacoop.pers_personas
        where codigo_persona = Pn_Codigo_Socio;
      exception when others then
        ln_codigo_tipo_persona:=1;
      end;
      --===
    
      /*if ln_codigo_tipo_persona = 2 then
            OPEN C_ING_EGR_CRED_I FOR 
            select 'JI.1' CODIGO, 'INGRESOS' DESCRIPCION, (ingreso + total_ingreso_no_operacionales)  VALOR, '' observacion, 'I' tipo  
            from vimacoop.pers_estados_financieros_anual
            where codigo_persona = pn_codigo_persona;
              
            OPEN C_ING_EGR_CRED_E FOR
            select 'JE.1' CODIGO, 'EGRESOS' DESCRIPCION, gasto VALOR, '' observacion, 'E' tipo  
            from vimacoop.pers_estados_financieros_anual
            where codigo_persona = pn_codigo_persona;

            OPEN C_ACT_PAS_CRED_A FOR
            select 'JA.1' CUE_CODIGO, 'ACTIVOS' DESCRIPCION, activo VALOR, '' observacion, 'A' tipo  
            from vimacoop.pers_estados_financieros_anual
            where codigo_persona = pn_codigo_persona;
            OPEN C_ACT_PAS_CRED_P FOR
            select 'JP.1' CUE_CODIGO, 'PASIVOS' DESCRIPCION, pasivo VALOR, '' observacion, 'P' tipo  
            from vimacoop.pers_estados_financieros_anual
            where codigo_persona = pn_codigo_persona;                                    
      end if;*/
            
      if ln_codigo_tipo_persona = 1 then
            OPEN C_SOCIOS_ACTIVOS FOR
              /*SELECT CUE_CODIGO,DESCRIPCION,VALOR, observacion FROM SOCIOS_ACTIVOS_PASIVOS_CREDITO
              WHERE CODIGO_SOCIO=Pn_Codigo_Socio
              AND TIPO = 'A'
              AND CODIGO_EMPRESA=Pn_Codigo_Empresa;*/
            SELECT * FROM 
            (SELECT  scef.cuenta_contable as cue_codigo, scef.descripcion, 
                    case when scef.cuenta_contable = 'C.5' then ( select coalesce(sum(pbm.avaluo_comercial), 0)
                                                                  from vimacoop.pers_bienes_muebles pbm
                                                                  where pbm.codigo_persona = pp.codigo_persona 
                                                                  and pbm.estado = '1' and pbm.tipo_bien_mueble = 1) 
                         when scef.cuenta_contable = 'C.6' then ( select coalesce(sum(pbm.avaluo_comercial), 0) as suma
                                                                  from vimacoop.pers_bienes_muebles pbm
                                                                  where pbm.codigo_persona = pp.codigo_persona
                                                                  and pbm.estado = '1' and pbm.tipo_bien_mueble = 2 ) 
                         when scef.cuenta_contable = 'C.7' then ( select coalesce(sum(pbm.avaluo_comercial), 0)
                                                                  from vimacoop.pers_bienes_muebles pbm
                                                                  where pbm.codigo_persona = pp.codigo_persona
                                                                  and pbm.estado = '1' and pbm.tipo_bien_mueble = 3 ) 
                         when scef.cuenta_contable = 'C.8' then ( select coalesce(sum(pbm.avaluo_comercial), 0) as suma
                                                                  from vimacoop.pers_bienes_muebles pbm
                                                                  where pbm.codigo_persona = pp.codigo_persona
                                                                  and pbm.estado = '1' and pbm.tipo_bien_mueble = 4 ) 
                         when scef.cuenta_contable = 'C.9' then ( select coalesce(sum(pbm.avaluo_comercial), 0)
                                                                  from vimacoop.pers_bienes_muebles pbm
                                                                  where pbm.codigo_persona = pp.codigo_persona
                                                                  and pbm.estado = '1' and pbm.tipo_bien_mueble = 5 )
                      when scef.cuenta_contable = 'C.10' then ( select coalesce(sum(pbm.avaluo_comercial), 0) as suma
                                                                   from vimacoop.pers_bienes_muebles pbm
                                                                   where pbm.codigo_persona = pp.codigo_persona 
                                                                   and pbm.estado = '1' and pbm.tipo_bien_mueble = 6 )
                         when scef.cuenta_contable = 'C.11' then ( select coalesce(sum(pbm.avaluo_comercial), 0) 
                                                                   from vimacoop.pers_bienes_muebles pbm
                                                                   where pbm.codigo_persona = pp.codigo_persona
                                                                   and pbm.estado = '1' and pbm.tipo_bien_mueble = 7 )                                                     
                         when scef.cuenta_contable = 'C.12' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                                   from vimacoop.pers_bienes_inmuebles pbi
                                                                   where pbi.codigo_persona = pp.codigo_persona 
                                                                   and pbi.estado = '1' and pbi.tipo_bien_inmueble = 1) 
                         when scef.cuenta_contable = 'C.13' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                                   from vimacoop.pers_bienes_inmuebles pbi
                                                                   where pbi.codigo_persona = pp.codigo_persona 
                                                                   and pbi.estado = '1' and pbi.tipo_bien_inmueble = 2 ) 
                         when scef.cuenta_contable = 'C.14' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                                   from vimacoop.pers_bienes_inmuebles pbi
                                                                   where pbi.codigo_persona = pp.codigo_persona 
                                                                   and pbi.estado = '1' and pbi.tipo_bien_inmueble = 3 )                                                       
                         when scef.cuenta_contable = 'C.15' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                                   from vimacoop.pers_bienes_inmuebles pbi
                                                                   where pbi.codigo_persona = pp.codigo_persona 
                                                                   and pbi.estado = '1' and pbi.tipo_bien_inmueble = 4)                                                       
                         when scef.cuenta_contable = 'C.16' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                                   from vimacoop.pers_bienes_intangibles pbi
                                                                   where pbi.codigo_persona = pp.codigo_persona
                                                                   and pbi.estado = '1' and pbi.tipo_bien_intangible = 1) 
                         when scef.cuenta_contable = 'C.17' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                                   from vimacoop.pers_bienes_intangibles pbi
                                                                   where pbi.codigo_persona = pp.codigo_persona
                                                                   and pbi.estado = '1' and pbi.tipo_bien_intangible = 2) 
                         when scef.cuenta_contable = 'C.18' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                                   from vimacoop.pers_bienes_intangibles pbi
                                                                   where pbi.codigo_persona = pp.codigo_persona
                                                                   and pbi.estado = '1' and pbi.tipo_bien_intangible = 4 )                                            
                    else pef.valor end valor,
                    pef.observacion,
                    scef.tipo_cuenta as tipo

            FROM VIMACOOP.sifv_cuentas_estado_financiero scef
                     inner join VIMACOOP.pers_personas pp on pp.codigo_persona = Pn_Codigo_Socio
                     left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                                         and pef.codigo_persona = Pn_Codigo_Socio
            WHERE scef.codigo_tipo_persona = pp.codigo_tipo_persona
            AND scef.mayor_auxiliar        = 1
            AND scef.estado                = 'A'
            AND scef.tipo_cuenta           = 'A' 
            ORDER BY scef.cuenta_contable) tab WHERE valor >0;
     else
            OPEN C_SOCIOS_ACTIVOS FOR
            select 'JA.1' CUE_CODIGO, 'ACTIVOS' DESCRIPCION, activo VALOR, '' observacion, 'A' tipo  
            from vimacoop.pers_estados_financieros_anual
            where codigo_persona = Pn_Codigo_Socio;
     end if; 
     
     if ln_codigo_tipo_persona = 1 then
        OPEN C_SOCIOS_PASIVOS FOR
        /*SELECT CUE_CODIGO,DESCRIPCION,VALOR, observacion FROM SOCIOS_ACTIVOS_PASIVOS_CREDITO
        WHERE CODIGO_SOCIO=Pn_Codigo_Socio
        AND TIPO = 'P'
        AND CODIGO_EMPRESA=Pn_Codigo_Empresa;*/
         SELECT * FROM
        ( SELECT  scef.cuenta_contable as cue_codigo, scef.descripcion, 
                case when scef.cuenta_contable = '36' then ( SELECT COOPCREA.F_PASIVOS_SOCIO(pp.codigo_persona) FROM DUAL )
                                      else pef.valor end valor,
                                      pef.observacion,
                                      scef.tipo_cuenta as tipo

        FROM VIMACOOP.sifv_cuentas_estado_financiero scef
                 inner join VIMACOOP.pers_personas pp on pp.codigo_persona = Pn_Codigo_Socio
                 left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                                     and pef.codigo_persona = Pn_Codigo_Socio
        WHERE scef.codigo_tipo_persona = pp.codigo_tipo_persona
        AND scef.mayor_auxiliar        = 1
        AND scef.estado                = 'A'
        AND scef.tipo_cuenta           = 'P' 
        ORDER BY scef.cuenta_contable ) tab WHERE valor > 0;        
     else
            OPEN C_SOCIOS_PASIVOS FOR
            select 'JP.1' CUE_CODIGO, 'PASIVOS' DESCRIPCION, pasivo VALOR, '' observacion, 'P' tipo  
            from vimacoop.pers_estados_financieros_anual
            where codigo_persona = Pn_Codigo_Socio; 
     end if;    
     
     if ln_codigo_tipo_persona = 1 then
        OPEN C_SOCIOS_INGRESOS FOR
          /*SELECT CODIGO,DESCRIPCION,VALOR AS VALOR_INGRESO, observacion
          FROM SOCIOS_INGRESOS_EGRESOS_CRED
          WHERE CODIGO_SOCIO=Pn_Codigo_Socio
          AND TIPO = 'I'
          AND CODIGO_EMPRESA=Pn_Codigo_Empresa;*/
          SELECT * FROM 
        ( SELECT  scef.cuenta_contable as codigo, scef.descripcion, 
                case 
                     when scef.cuenta_contable = 'C.19' then ( SELECT COALESCE(SUM(pt.INGRESOS_MENSUALES), 0)
                                                                      FROM vimacoop.PERS_FUENTES_INGRESO pt
                                                                      WHERE
                                                                      pt.CODIGO_PERSONA = pp.codigo_persona AND
                                                                      pt.ESTADO = '1' AND
                                                                      pt.CODIGO_TIPO_INGRESOS = 1 ) 
                     when scef.cuenta_contable = 'C.20' then ( SELECT COALESCE(SUM(pt.INGRESOS_MENSUALES), 0)
                                                                      FROM vimacoop.PERS_FUENTES_INGRESO pt
                                                                      WHERE
                                                                      pt.CODIGO_PERSONA = pp.codigo_persona AND
                                                                      pt.ESTADO = '1' AND
                                                                      pt.CODIGO_TIPO_INGRESOS = 2 )  
                     when scef.cuenta_contable = 'C.21' then ( SELECT COALESCE(SUM(pt.INGRESOS_MENSUALES), 0)
                                                                      FROM vimacoop.PERS_FUENTES_INGRESO pt
                                                                      WHERE
                                                                      pt.CODIGO_PERSONA = pp.codigo_persona AND
                                                                      pt.ESTADO = '1' AND
                                                                      pt.CODIGO_TIPO_INGRESOS = 3  ) 
                     when scef.cuenta_contable = 'C.22' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona
                                                               and pt.estado = '1' and pt.codigo_tipo_ingresos = 4 ) 
                     when scef.cuenta_contable = 'C.23' then ( SELECT COALESCE(SUM(PFI.INGRESOS_MENSUALES), 0)
                                                                FROM vimacoop.PERS_PERSONAS_NATURALES PPN
                                                                INNER JOIN vimacoop.PERS_FUENTES_INGRESO PFI ON PFI.CODIGO_PERSONA = PPN.CODIGO_CONYUGE
                                                                WHERE PPN.CODIGO_PERSONA = pp.codigo_persona AND PFI.ESTADO = '1')-- AND PFI.CODIGO_TIPO_INGRESOS = 6) 
                     when scef.cuenta_contable = 'C.24' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona
                                                               and   pt.estado = '1' and pt.codigo_tipo_ingresos=6)-- not in (4, 9, 8,7))
                     when scef.cuenta_contable = 'C.25' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona
                                                               and pt.estado = '1' and pt.codigo_tipo_ingresos = 7)
                     when scef.cuenta_contable = 'C.26' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona 
                                                               and pt.estado = '1' and pt.codigo_tipo_ingresos = 8 )  
                     when scef.cuenta_contable = 'C.27' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona 
                                                               and   pt.estado = '1' 
                                                               and   pt.codigo_tipo_ingresos = 9 )  
                                                                    
                     when scef.cuenta_contable = 'C.28' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                                from vimacoop.pers_fuentes_ingreso pt
                                                                where pt.codigo_persona = pp.codigo_persona 
                                                                and   pt.estado = '1' 
                                                                and   pt.codigo_tipo_ingresos = 10 )      
                     when scef.cuenta_contable = 'C.29' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                                from vimacoop.pers_fuentes_ingreso pt
                                                                where pt.codigo_persona = pp.codigo_persona 
                                                                and   pt.estado = '1' 
                                                                and   pt.codigo_tipo_ingresos = 11 )                                               
                else pef.valor end valor,
                pef.observacion,
                scef.tipo_cuenta as tipo

        FROM VIMACOOP.sifv_cuentas_estado_financiero scef
                 inner join VIMACOOP.pers_personas pp on pp.codigo_persona = Pn_Codigo_Socio
                 left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                                  and pef.codigo_persona = Pn_Codigo_Socio
        WHERE scef.codigo_tipo_persona = pp.codigo_tipo_persona
        AND scef.mayor_auxiliar        = 1
        AND scef.estado                = 'A'
        AND scef.tipo_cuenta           = 'I' 
        ORDER BY scef.cuenta_contable ) tab WHERE valor >0 ;    
     else
            OPEN C_SOCIOS_INGRESOS FOR
            select 'JI.1' CODIGO, 'INGRESOS' DESCRIPCION, round((ingreso + total_ingreso_no_operacionales)/12,2)  VALOR, '' observacion, 'I' tipo  
            from vimacoop.pers_estados_financieros_anual
            where codigo_persona = Pn_Codigo_Socio;
     end if;             

     if ln_codigo_tipo_persona = 1 then
        OPEN C_SOCIOS_EGRESOS FOR
          /*SELECT CODIGO,DESCRIPCION,VALOR AS VALOR_EGRESO, observacion
          FROM SOCIOS_INGRESOS_EGRESOS_CRED
          WHERE CODIGO_SOCIO=Pn_Codigo_Socio
          AND TIPO = 'E'
          AND CODIGO_EMPRESA=Pn_Codigo_Empresa;*/
        SELECT tab.*, tab.valor as VALOR_EGRESO  FROM
        ( SELECT  scef.cuenta_contable as codigo, scef.descripcion, 
                pef.valor  valor,
                pef.observacion,
                scef.tipo_cuenta as tipo

        FROM VIMACOOP.sifv_cuentas_estado_financiero scef
                 inner join VIMACOOP.pers_personas pp on pp.codigo_persona = Pn_Codigo_Socio
                 left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                                     and pef.codigo_persona = Pn_Codigo_Socio
        WHERE scef.codigo_tipo_persona = pp.codigo_tipo_persona
        AND scef.mayor_auxiliar        = 1
        AND scef.estado                = 'A'
        AND scef.tipo_cuenta           = 'G' 
        ORDER BY scef.cuenta_contable ) tab WHERE valor > 0; 
     else
            OPEN C_SOCIOS_EGRESOS FOR
            select 'JE.1' CODIGO, 'EGRESOS' DESCRIPCION, round(gasto/12,2) VALOR, '' observacion, 'E' tipo  
            from vimacoop.pers_estados_financieros_anual
            where codigo_persona = Pn_Codigo_Socio;
     end if;   

         BEGIN
           if ln_codigo_tipo_persona = 1 then
            FOR C IN (/*SELECT  VALOR
                      FROM SOCIOS_ACTIVOS_PASIVOS_CREDITO
                       WHERE CODIGO_SOCIO =Pn_Codigo_Socio
                       AND TIPO = 'A'
                       AND CODIGO_EMPRESA = 1*/
       
                       SELECT VALOR FROM 
        (SELECT  scef.cuenta_contable as cue_codigo, scef.descripcion, 
                case when scef.cuenta_contable = 'C.5' then ( select coalesce(sum(pbm.avaluo_comercial), 0)
                                                              from vimacoop.pers_bienes_muebles pbm
                                                              where pbm.codigo_persona = pp.codigo_persona 
                                                              and pbm.estado = '1' and pbm.tipo_bien_mueble = 1) 
                     when scef.cuenta_contable = 'C.6' then ( select coalesce(sum(pbm.avaluo_comercial), 0) as suma
                                                              from vimacoop.pers_bienes_muebles pbm
                                                              where pbm.codigo_persona = pp.codigo_persona
                                                              and pbm.estado = '1' and pbm.tipo_bien_mueble = 2 ) 
                     when scef.cuenta_contable = 'C.7' then ( select coalesce(sum(pbm.avaluo_comercial), 0)
                                                              from vimacoop.pers_bienes_muebles pbm
                                                              where pbm.codigo_persona = pp.codigo_persona
                                                              and pbm.estado = '1' and pbm.tipo_bien_mueble = 3 ) 
                     when scef.cuenta_contable = 'C.8' then ( select coalesce(sum(pbm.avaluo_comercial), 0) as suma
                                                              from vimacoop.pers_bienes_muebles pbm
                                                              where pbm.codigo_persona = pp.codigo_persona
                                                              and pbm.estado = '1' and pbm.tipo_bien_mueble = 4 ) 
                     when scef.cuenta_contable = 'C.9' then ( select coalesce(sum(pbm.avaluo_comercial), 0)
                                                              from vimacoop.pers_bienes_muebles pbm
                                                              where pbm.codigo_persona = pp.codigo_persona
                                                              and pbm.estado = '1' and pbm.tipo_bien_mueble = 5 )
                  when scef.cuenta_contable = 'C.10' then ( select coalesce(sum(pbm.avaluo_comercial), 0) as suma
                                                               from vimacoop.pers_bienes_muebles pbm
                                                               where pbm.codigo_persona = pp.codigo_persona 
                                                               and pbm.estado = '1' and pbm.tipo_bien_mueble = 6 )
                     when scef.cuenta_contable = 'C.11' then ( select coalesce(sum(pbm.avaluo_comercial), 0) 
                                                               from vimacoop.pers_bienes_muebles pbm
                                                               where pbm.codigo_persona = pp.codigo_persona
                                                               and pbm.estado = '1' and pbm.tipo_bien_mueble = 7 )                                                     
                     when scef.cuenta_contable = 'C.12' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                               from vimacoop.pers_bienes_inmuebles pbi
                                                               where pbi.codigo_persona = pp.codigo_persona 
                                                               and pbi.estado = '1' and pbi.tipo_bien_inmueble = 1) 
                     when scef.cuenta_contable = 'C.13' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                               from vimacoop.pers_bienes_inmuebles pbi
                                                               where pbi.codigo_persona = pp.codigo_persona 
                                                               and pbi.estado = '1' and pbi.tipo_bien_inmueble = 2 ) 
                     when scef.cuenta_contable = 'C.14' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                               from vimacoop.pers_bienes_inmuebles pbi
                                                               where pbi.codigo_persona = pp.codigo_persona 
                                                               and pbi.estado = '1' and pbi.tipo_bien_inmueble = 3 )                                                       
                     when scef.cuenta_contable = 'C.15' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                               from vimacoop.pers_bienes_inmuebles pbi
                                                               where pbi.codigo_persona = pp.codigo_persona 
                                                               and pbi.estado = '1' and pbi.tipo_bien_inmueble = 4)                                                       
                     when scef.cuenta_contable = 'C.16' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                               from vimacoop.pers_bienes_intangibles pbi
                                                               where pbi.codigo_persona = pp.codigo_persona
                                                               and pbi.estado = '1' and pbi.tipo_bien_intangible = 1) 
                     when scef.cuenta_contable = 'C.17' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                               from vimacoop.pers_bienes_intangibles pbi
                                                               where pbi.codigo_persona = pp.codigo_persona
                                                               and pbi.estado = '1' and pbi.tipo_bien_intangible = 2) 
                     when scef.cuenta_contable = 'C.18' then ( select coalesce(sum(pbi.avaluo_comercial), 0)
                                                               from vimacoop.pers_bienes_intangibles pbi
                                                               where pbi.codigo_persona = pp.codigo_persona
                                                               and pbi.estado = '1' and pbi.tipo_bien_intangible = 4 )                                            
                else pef.valor end valor,
                pef.observacion,
                scef.tipo_cuenta as tipo

        FROM VIMACOOP.sifv_cuentas_estado_financiero scef
                 inner join VIMACOOP.pers_personas pp on pp.codigo_persona = Pn_Codigo_Socio
                 left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                                     and pef.codigo_persona = Pn_Codigo_Socio
        WHERE scef.codigo_tipo_persona = pp.codigo_tipo_persona
        AND scef.mayor_auxiliar        = 1
        AND scef.estado                = 'A'
        AND scef.tipo_cuenta           = 'A' 
        ORDER BY scef.cuenta_contable) tab WHERE valor >0
                     ) LOOP
        TOT_ACTIVOS := TOT_ACTIVOS + C.VALOR;
        Pn_activos  := TOT_ACTIVOS;
                       END LOOP;
     else
         FOR C IN (
                    select activo VALOR, '' observacion, 'A' tipo  
                    from vimacoop.pers_estados_financieros_anual
                    where codigo_persona = Pn_Codigo_Socio
                   ) LOOP
        TOT_ACTIVOS := TOT_ACTIVOS + C.VALOR;
        Pn_activos  := TOT_ACTIVOS;
                       END LOOP;                   
     end if;  
                     

        if ln_codigo_tipo_persona = 1 then                        
          FOR C IN (/*SELECT  VALOR
                      FROM SOCIOS_ACTIVOS_PASIVOS_CREDITO
                       WHERE CODIGO_SOCIO =Pn_Codigo_Socio
                       AND TIPO = 'P'
                       AND CODIGO_EMPRESA = 1*/
                      
                    SELECT VALOR FROM
                            ( SELECT  scef.cuenta_contable as cue_codigo, scef.descripcion, 
                case when scef.cuenta_contable = '36' then ( SELECT COOPCREA.F_PASIVOS_SOCIO(pp.codigo_persona) FROM DUAL )
                                      else pef.valor end valor,
                                      pef.observacion,
                                      scef.tipo_cuenta as tipo

        FROM VIMACOOP.sifv_cuentas_estado_financiero scef
                 inner join VIMACOOP.pers_personas pp on pp.codigo_persona = Pn_Codigo_Socio
                 left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                                     and pef.codigo_persona = Pn_Codigo_Socio
        WHERE scef.codigo_tipo_persona = pp.codigo_tipo_persona
        AND scef.mayor_auxiliar        = 1
        AND scef.estado                = 'A'
        AND scef.tipo_cuenta           = 'P' 
        ORDER BY scef.cuenta_contable) tab WHERE valor > 0                       
                     
                   ) LOOP
            TOT_PASIVOS := TOT_PASIVOS + C.VALOR;
            Pn_pasivos  := TOT_PASIVOS;
                      END LOOP;
       else
            FOR C IN (
                       select pasivo VALOR, '' observacion, 'P' tipo  
                       from vimacoop.pers_estados_financieros_anual
                       where codigo_persona = Pn_Codigo_Socio
                     ) LOOP
            TOT_PASIVOS := TOT_PASIVOS + C.VALOR;
            Pn_pasivos  := TOT_PASIVOS;
                      END LOOP;
       end if;        
       
             Pn_patrimonio := TOT_ACTIVOS - TOT_PASIVOS;

    END;

         BEGIN
        if ln_codigo_tipo_persona = 1 then
            FOR C IN (  /*SELECT VALOR AS VALOR_INGRESO
                        FROM SOCIOS_INGRESOS_EGRESOS_CRED
                        WHERE CODIGO_SOCIO=Pn_Codigo_Socio
                        AND TIPO = 'I'
                        AND CODIGO_EMPRESA=Pn_Codigo_Empresa */

                        SELECT valor as valor_ingreso FROM 
                      ( SELECT  scef.cuenta_contable as codigo, scef.descripcion, 
                case 
                     when scef.cuenta_contable = 'C.19' then ( SELECT COALESCE(SUM(pt.INGRESOS_MENSUALES), 0)
                                                                      FROM vimacoop.PERS_FUENTES_INGRESO pt
                                                                      WHERE
                                                                      pt.CODIGO_PERSONA = pp.codigo_persona AND
                                                                      pt.ESTADO = '1' AND
                                                                      pt.CODIGO_TIPO_INGRESOS = 1 ) 
                     when scef.cuenta_contable = 'C.20' then ( SELECT COALESCE(SUM(pt.INGRESOS_MENSUALES), 0)
                                                                      FROM vimacoop.PERS_FUENTES_INGRESO pt
                                                                      WHERE
                                                                      pt.CODIGO_PERSONA = pp.codigo_persona AND
                                                                      pt.ESTADO = '1' AND
                                                                      pt.CODIGO_TIPO_INGRESOS = 2 )  
                     when scef.cuenta_contable = 'C.21' then ( SELECT COALESCE(SUM(pt.INGRESOS_MENSUALES), 0)
                                                                      FROM vimacoop.PERS_FUENTES_INGRESO pt
                                                                      WHERE
                                                                      pt.CODIGO_PERSONA = pp.codigo_persona AND
                                                                      pt.ESTADO = '1' AND
                                                                      pt.CODIGO_TIPO_INGRESOS = 3  ) 
                     when scef.cuenta_contable = 'C.22' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona
                                                               and pt.estado = '1' and pt.codigo_tipo_ingresos = 4 ) 
                     when scef.cuenta_contable = 'C.23' then ( SELECT COALESCE(SUM(PFI.INGRESOS_MENSUALES), 0)
                                                                FROM vimacoop.PERS_PERSONAS_NATURALES PPN
                                                                INNER JOIN vimacoop.PERS_FUENTES_INGRESO PFI ON PFI.CODIGO_PERSONA = PPN.CODIGO_CONYUGE
                                                                WHERE PPN.CODIGO_PERSONA = pp.codigo_persona AND PFI.ESTADO = '1')-- AND PFI.CODIGO_TIPO_INGRESOS = 6) 
                     when scef.cuenta_contable = 'C.24' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona
                                                               and   pt.estado = '1' and pt.codigo_tipo_ingresos=6)-- not in (4, 9, 8,7))
                     when scef.cuenta_contable = 'C.25' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona
                                                               and pt.estado = '1' and pt.codigo_tipo_ingresos = 7)
                     when scef.cuenta_contable = 'C.26' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona 
                                                               and pt.estado = '1' and pt.codigo_tipo_ingresos = 8 )  
                     when scef.cuenta_contable = 'C.27' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                               from vimacoop.pers_fuentes_ingreso pt
                                                               where pt.codigo_persona = pp.codigo_persona 
                                                               and   pt.estado = '1' 
                                                               and   pt.codigo_tipo_ingresos = 9 )  
                                                                    
                     when scef.cuenta_contable = 'C.28' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                                from vimacoop.pers_fuentes_ingreso pt
                                                                where pt.codigo_persona = pp.codigo_persona 
                                                                and   pt.estado = '1' 
                                                                and   pt.codigo_tipo_ingresos = 10 )      
                     when scef.cuenta_contable = 'C.29' then ( select coalesce(sum(pt.ingresos_mensuales), 0)
                                                                from vimacoop.pers_fuentes_ingreso pt
                                                                where pt.codigo_persona = pp.codigo_persona 
                                                                and   pt.estado = '1' 
                                                                and   pt.codigo_tipo_ingresos = 11 )                                               
                else pef.valor end valor,
                pef.observacion,
                scef.tipo_cuenta as tipo

        FROM VIMACOOP.sifv_cuentas_estado_financiero scef
                 inner join VIMACOOP.pers_personas pp on pp.codigo_persona = Pn_Codigo_Socio
                 left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                                  and pef.codigo_persona = Pn_Codigo_Socio
        WHERE scef.codigo_tipo_persona = pp.codigo_tipo_persona
        AND scef.mayor_auxiliar        = 1
        AND scef.estado                = 'A'
        AND scef.tipo_cuenta           = 'I' 
        ORDER BY scef.cuenta_contable ) tab WHERE valor >0   
                                            
                     ) LOOP
             
            TOT_INGRESOS := TOT_INGRESOS + C.VALOR_INGRESO;

            Pn_ingresos  := TOT_INGRESOS;
                       END LOOP;                     
     else
       FOR C IN ( 
            select round((ingreso + total_ingreso_no_operacionales)/12,2)  VALOR_ingreso, '' observacion, 'I' tipo  
            from vimacoop.pers_estados_financieros_anual
            where codigo_persona = Pn_Codigo_Socio
           ) LOOP
             
            TOT_INGRESOS := TOT_INGRESOS + C.VALOR_INGRESO;

            Pn_ingresos  := TOT_INGRESOS;
                       END LOOP;           
     end if;   
     
          if ln_codigo_tipo_persona = 1 then
          FOR C IN (/*SELECT VALOR AS VALOR_EGRESO
                    FROM SOCIOS_INGRESOS_EGRESOS_CRED
                    WHERE CODIGO_SOCIO=Pn_Codigo_Socio
                    AND TIPO = 'E'
                    AND CODIGO_EMPRESA=Pn_Codigo_Empresa*/

                      SELECT valor as valor_egreso FROM
                      ( SELECT  scef.cuenta_contable as codigo, scef.descripcion, 
                pef.valor  valor,
                pef.observacion,
                scef.tipo_cuenta as tipo

        FROM VIMACOOP.sifv_cuentas_estado_financiero scef
                 inner join VIMACOOP.pers_personas pp on pp.codigo_persona = Pn_Codigo_Socio
                 left  join VIMACOOP.pers_estados_financieros pef on pef.cuenta_contable = scef.cuenta_contable 
                                                                     and pef.codigo_persona = Pn_Codigo_Socio
        WHERE scef.codigo_tipo_persona = pp.codigo_tipo_persona
        AND scef.mayor_auxiliar        = 1
        AND scef.estado                = 'A'
        AND scef.tipo_cuenta           = 'G' 
        ORDER BY scef.cuenta_contable) tab WHERE valor > 0     
           ) LOOP
            TOT_EGRESOS := TOT_EGRESOS + C.VALOR_EGRESO;
            Pn_egresos  := TOT_EGRESOS;
                      END LOOP;           
     else
           FOR C IN (
                      select round(gasto,2) VALOR_egreso, '' observacion, 'E' tipo  
                      from vimacoop.pers_estados_financieros_anual
                      where codigo_persona = Pn_Codigo_Socio
                     ) LOOP
            TOT_EGRESOS := TOT_EGRESOS + C.VALOR_EGRESO;
            Pn_egresos  := TOT_EGRESOS;
                      END LOOP;                     
     end if ;                   

--          Pn_patrimonio := TOT_ACTIVOS - TOT_PASIVOS;

        END;

        Pn_activos     :=nvl(Pn_activos,0);
        Pn_pasivos     :=nvl(Pn_pasivos,0);
        Pn_ingresos    :=nvl(Pn_ingresos,0);
        Pn_egresos     :=nvl(Pn_egresos,0);

       OPEN C_INFO_FINAN_SOCIO FOR

        SELECT *
        FROM socios_info_financiera_credito
        WHERE codigo_socio  = Pn_Codigo_Socio
        AND codigo_moneda   = 1
        AND CODIGO_EMPRESA  = Pn_Codigo_Empresa;

exception when OTHERS then
     PV_ERROR:=' '||SQLERRM;
END P_INFORMACION_FINAN_CAJA;

----------
/*PROCEDURE P_RECUP_INFO_REPRESENTANTE(Pv_mcli_numero_id   in varchar2,
                                     C_CONSULTA          out ref_cursor,
                                     C_DATOS_REF_PERS    out ref_cursor,
                                     PV_ERROR            OUT VARCHAR2)
IS
      ln_codigo_socio     number:=0;
BEGIN
      begin
          select codigo_socio
          into ln_codigo_socio
          from socios1
          where mcli_numero_id=Pv_mcli_numero_id;
      EXCEPTION
      WHEN NO_DATA_FOUND THEN
        ln_codigo_socio:=0;
      end;
       
      OPEN C_CONSULTA FOR
      select tab.*,
      (select descripcion from  CONF_ACTIV_ECO_SOCIO where nivel =1 and codigo=tab.codigo_sector) descripcion_sector
      from (
        select s.codigo_socio, mcli_nombres, mcli_apellido_pat, mcli_apellido_mat,s.mcli_sexo, s.codigo_identificacion,s.mcli_fecnaci,
        spn.sing_direccion_comercial, spn.sing_fuente_ingresos,
        (select codigo_sector from socios_trabajo_principal1 where codigo_socio=s.codigo_socio
        and FECHA_INGRESO=(select max(FECHA_INGRESO) from socios_trabajo_principal1 where codigo_socio=s.codigo_socio) and rownum=1) codigo_sector,
        (select codigo_subsector from socios_trabajo_principal1 where codigo_socio=s.codigo_socio
        and FECHA_INGRESO=(select max(FECHA_INGRESO) from socios_trabajo_principal1 where codigo_socio=s.codigo_socio)and rownum=1) codigo_subsector,
        (select codigo_industria_nivel1 from socios_trabajo_principal1 where codigo_socio=s.codigo_socio
        and FECHA_INGRESO=(select max(FECHA_INGRESO) from socios_trabajo_principal1 where codigo_socio=s.codigo_socio)and rownum=1) codigo_industria_nivel1
        from socios1 s ,socios_solisoc_pers_natural1 spn
        where mcli_numero_id=Pv_mcli_numero_id
        and s.codigo_socio = spn.codigo_socio
      ) tab;
      
      --OBTIENE REFERENCIAS PERSONALES.
      OPEN C_DATOS_REF_PERS FOR     
      select * 
      from SOCIOS_REFERENCIAS_PERSONALES1
      where codigo_socio=ln_codigo_socio 
      order by num_registro;
      
exception when OTHERS then
  PV_ERROR:=SQLERRM;
end P_RECUP_INFO_REPRESENTANTE;*/

PROCEDURE P_LST_GESTIONES_POS_SOC(pv_num_identificacion   in varchar2,
                                     C_CONSULTA          out ref_cursor,
                                     PN_NUM_GESTION      out number,
                                     PV_ERROR            OUT VARCHAR2)
IS
BEGIN
      begin
          select nvl(max(num_gestion), 0) + 1
          into PN_NUM_GESTION
          from socios_gestion_posibles_soc
          where num_identificacion=pv_num_identificacion;
      EXCEPTION
      WHEN NO_DATA_FOUND THEN
        PN_NUM_GESTION:=0;
      end;
      
      open C_CONSULTA for
      select g.*, (select s.usu_apellidos from sifv_usuarios_sistema s where s.codigo_usuario = g.codigo_usuario) || ' ' || 
      (select s.usu_nombres from sifv_usuarios_sistema s where s.codigo_usuario = g.codigo_usuario) usuario
      from socios_gestion_posibles_soc g
      where g.num_identificacion = pv_num_identificacion
      order by g.num_gestion desc;
      
exception when OTHERS then
  PV_ERROR:=SQLERRM;
end P_LST_GESTIONES_POS_SOC;

---
PROCEDURE P_GRABA_GESTIONES_POS_SOC( pn_num_gestion          in number,                                     
                                     pv_num_identificacion   in varchar2,
                                     pd_fecha_gestion        in date,
                                     pv_tipo_gestion         in varchar2,
                                     pv_tipo_operacion       in varchar2,
                                     pv_observacion          in varchar2,
                                     pn_codigo_sucursal      in number,
                                     pn_codigo_usuario       in number,
                                     pv_estado               in varchar2,
                                     pd_fecha_tentativa      in date,
                                     pn_capital              in number,
                                     pn_tasa                 in number,
                                     pn_plazo                in number,
                                     PV_ERROR                OUT VARCHAR2)
IS
   Ln_mumero_gestion     number:=0;
BEGIN
                                     
   delete from socios_gestion_posibles_soc s
   where s.num_gestion = pn_num_gestion and s.num_identificacion = pv_num_identificacion;

    begin
        select nvl(max(num_gestion), 0) + 1
        into Ln_mumero_gestion
        from socios_gestion_posibles_soc
        where num_identificacion=pv_num_identificacion;
    EXCEPTION
    WHEN NO_DATA_FOUND THEN
      Ln_mumero_gestion:=0;
    end;   

   insert into socios_gestion_posibles_soc s
   values(
          Ln_mumero_gestion,
          pv_num_identificacion,
          sysdate,--pd_fecha_gestion,
          pv_tipo_gestion,
          pv_tipo_operacion,
          pv_observacion,
          pn_codigo_sucursal,
          pn_codigo_usuario,
          pv_estado,
          pd_fecha_tentativa,
          pn_capital,
          pn_tasa,
          pn_plazo,
          1);      
   update socios_personas_no_aceptados ccd 
   set ccd.codigo_usuario = pn_codigo_usuario
   where ccd.num_identificacion = pv_num_identificacion;

exception when OTHERS then
  PV_ERROR:=SQLERRM;
end P_GRABA_GESTIONES_POS_SOC;


---
PROCEDURE P_VERIFICA_POSIBLE_SOC( pv_num_identificacion   in varchar2,
                                     PV_EXISTE            out varchar2,
                                     PV_MENSAJE           out varchar2,
                                     PV_ERROR                OUT VARCHAR2)
IS
     ln_existe number:= 0;
     ln_existe_usr number:= 0;
     lv_codigo_usuario varchar2(500) :='';
          
BEGIN
                                     
    select count(*) 
    into ln_existe
    from SOCIOS_PERSONAS_NO_ACEPTADOS 
    where num_identificacion = pv_num_identificacion;
    
    /*select codigo_usuario 
    into ln_existe_usr
    from SOCIOS_PERSONAS_NO_ACEPTADOS 
    where num_identificacion = pv_num_identificacion
    and rownum=1;*/
   select 
        nvl((
        select nvl(codigo_usuario,0) codigo_usuario
        from SOCIOS_PERSONAS_NO_ACEPTADOS 
        where num_identificacion = pv_num_identificacion
        and rownum=1),0)
    into ln_existe_usr     
    from dual;
    
    begin
          select  nvl(gps.codigo_usuario,'0')||'^'||
                  nvl(( select usu_apellidos|| ' ' ||usu_nombres 
                  from sifv_usuarios_sistema
                  where codigo_usuario=gps.codigo_usuario and rownum=1),'NO HAY GESTIONES')
          into lv_codigo_usuario
          from socios_gestion_posibles_soc gps
          where gps.num_identificacion = pv_num_identificacion 
          and   gps.fecha_gestion in ( select max(fecha_gestion) from socios_gestion_posibles_soc
                                       where num_identificacion = gps.num_identificacion );
          
    exception when no_data_found then 
      if ln_existe_usr = 0 then
         lv_codigo_usuario:= '00^NO HAY GESTIONES';
      else
         lv_codigo_usuario:= ln_existe_usr||'^NO HAY GESTIONES';
      end if;
    end;   

   if (ln_existe > 0 /*and lv_codigo_usuario not null*/) then
     pv_existe := 'S';
     pv_mensaje := 'ESTA PERSONA YA FUE INGRESADA'||'^'||lv_codigo_usuario;
   /*else
     pv_existe := 'S';
     pv_mensaje := 'ESTA PERSONA YA FUE INGRESADA'||'^'||ln_existe_usr;*/
   end if;    

exception when OTHERS then
  PV_ERROR:=SQLERRM;
end P_VERIFICA_POSIBLE_SOC;

  ---
  PROCEDURE P_DATOS_CONYUGE( pv_num_identificacion   in varchar2,
                             C_CONSULTA              out ref_cursor,
                             C_BUSCA_DIRECCIONES     out ref_cursor,
                             PV_ERROR                OUT VARCHAR2)
  IS
       ln_codigo_socio number:= 0;
  BEGIN
    begin
      select codigo_socio 
      into ln_codigo_socio
      from v_datos_socios 
      where mcli_numero_id=pv_num_identificacion;
      
    exception when no_data_found  then
      ln_codigo_socio:=0;
    end;
      
    begin
     open C_CONSULTA for                                  
       select vs.*,  (select nvl(sum(valor),0) 
       from SOCIOS_INGRESOS_EGRESOS_CRED
       where codigo_socio=vs.codigo_socio
       and tipo = 'I') ingresos_conyuge
       from v_datos_socios vs
       where vs.codigo_socio=ln_codigo_socio;   
    exception when no_data_found  then
      PV_ERROR:=null;
      return;
    end;
    
    begin 
     OPEN C_BUSCA_DIRECCIONES FOR
        select codigo_empresa, codigo_socio, mcli_lugar_dir, 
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
    
        mcli_calle_prin, mcli_calle_secu, mcli_numerocasa, 
        mcli_sector, mcli_telefonos, codigo_residencia,  
        case when trim(codigo_residencia)='P' then  'Propia hipotecada'  
        when trim(codigo_residencia)='N' then  'Propia no hipotecada'
        when trim(codigo_residencia)='A' then  'Arrendada'
        when trim(codigo_residencia)='S' then  'Prestada'
        when trim(codigo_residencia)='F' then  'Vive con familiares'
        end Nombre_residencia,
        fecha_ingreso, tiempo_residencia,tipo_tiempo,
        case when substr(tipo_tiempo,1,1)='D' then 'Dia(s)'
        when substr(tipo_tiempo,1,1)='M' then 'Mes(es)'
        when substr(tipo_tiempo,1,1)='A' then 'A?o(s)'
        when substr(tipo_tiempo,1,1)='N' then 'No reportado' else 'No reportado' end  nomtipo_tiempo,        
        mcli_telefono_celular, tipo_sector, num_registro, mcli_barrio, mcli_lat, mcli_long, marginal, codigo_postal
        FROM SOCIOS_DIRECCIONES1 SD
        WHERE CODIGO_SOCIO   = ln_codigo_socio
        AND   CODIGO_EMPRESA = 1;
     exception when no_data_found  then
      PV_ERROR:=null;
      return;
    end;
  exception when OTHERS then
    PV_ERROR:=SQLERRM;
  end P_DATOS_CONYUGE;
  
-----
PROCEDURE P_GRABA_TRANSAC_GESTIONES( pn_num_gestion          in number,                                     
                                     pv_num_identificacion   in varchar2,
                                     pd_fecha_gestion        in date,
                                     pv_tipo_operacion       in varchar2,
                                     pn_codigo_usuario       in number,
                                     pn_codigo_usr_reemplaza in number,
                                     pv_estado               in varchar2,
                                     PV_ERROR                OUT VARCHAR2)
IS
BEGIN
            if pn_codigo_usr_reemplaza > 0 then
                   update socios_gestion_posibles_soc s
                   set    s.estado               = 'P',
                          s.codigo_usuario       = pn_codigo_usr_reemplaza
                   where  s.num_gestion          = pn_num_gestion
                   and    s.num_identificacion   = pv_num_identificacion
                   and    trunc(s.fecha_gestion) = pd_fecha_gestion;    
                   
                   update socios_personas_no_aceptados sna
                   set    sna.codigo_usuario       = pn_codigo_usr_reemplaza
                   where  sna.num_identificacion   = pv_num_identificacion;
            else
                   update socios_gestion_posibles_soc s
                   set    s.estado               = 'P',
                          s.codigo_usuario       = pn_codigo_usuario
                   where  s.num_gestion          = pn_num_gestion
                   and    s.num_identificacion   = pv_num_identificacion
                   and    trunc(s.fecha_gestion) = pd_fecha_gestion;
            end if;
          
exception when OTHERS then
  PV_ERROR:=SQLERRM;
end P_GRABA_TRANSAC_GESTIONES;

-----

PROCEDURE P_TIPOS_TELEFONIA_CELULAR (C_TIPOS_TELEFONIA_CELULAR out ref_cursor)
IS
BEGIN

     OPEN C_TIPOS_TELEFONIA_CELULAR FOR
       select id_compania,COMPANIA from SOCIOS_TIPO_TELEFONIA_CELULAR 
       where estado_compania='A' order by id_compania;
end P_TIPOS_TELEFONIA_CELULAR;

--======================================================================
--======================================================================
  PROCEDURE P_GUARDA_AUDI_ACT_INFO(pv_accion             in varchar2,
                                   pn_codigo_socio       in number,
                                   pn_codigo_empresa     in number,
                                   pn_codigo_sucursal    in number,
                                   pn_codigo_agencia     in number,
                                   pn_codigo_usuario     in number,
                                   pv_nombre_maquina     in varchar2,
                                   pv_campo_modificado   in varchar2,
                                   pv_datos_campo_ant    in varchar2,  
                                   pn_secuencia          in number,   
                                   pv_imprime            in varchar2,
                                   PV_ERROR              OUT VARCHAR2)
  IS
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        insert into SOCIOS_AUDI_DATOS_MODIFICADOS
        values(pn_codigo_socio,--     NUMBER(15),
               pn_codigo_empresa,--   NUMBER(4),
               pn_codigo_sucursal,--  NUMBER(4),
               pn_codigo_agencia,--   NUMBER(4),
               pn_codigo_usuario,--   NUMBER(5),
               pv_nombre_maquina,--   VARCHAR2(100),
               sysdate,--fecha_sistema    DATE,
               pv_campo_modificado,-- VARCHAR2(50),
               pv_datos_campo_ant,--  VARCHAR2(500),
               pn_secuencia,--        NUMBER,
               pv_imprime --          VARCHAR2(1)
               );
      exception when others then
        pv_error:='Error al momento de guardar la informacion: ' || sqlerrm;
        return;
      end;       
    end if;

    if pv_accion = 'ACTUALIZAR' then
      begin
        update SOCIOS_AUDI_DATOS_MODIFICADOS
        set imprime = 'S'
        where secuencia = pn_secuencia;
      exception when others then
        pv_error:='Error al momento de actualizar la informacion: ' || sqlerrm;
        return;
      end;
    end if;
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:= 'ERROR GUARDAR INFO.: ' || SQLERRM;
  END P_GUARDA_AUDI_ACT_INFO;
 
 
  --=============================================================================
 --=============================================================================
  PROCEDURE P_ACTUALIZACION_DIRECCION(pn_codigo_socio       in varchar2,
						    pv_accion       in varchar2,
  							C_DATOS      out ref_cursor,
                            pv_error     out  varchar2)
  IS
  BEGIN
 	if pv_accion = 'OBTENER' then
      begin
	    OPEN C_DATOS FOR
	     SELECT *   
	      FROM SOCIOS_ACTUALIZACION_COBRANZAS sac 
	      WHERE sac.CODIGO_SOCIO=pn_codigo_socio
      	  AND sac.CAMBIOS=0;
      	 END;
     END IF;
     
     if pv_accion = 'ACTUALIZAR' then
      begin
        update SOCIOS_ACTUALIZACION_COBRANZAS
        set CAMBIOS = 1
        where CODIGO_SOCIO=pn_codigo_socio;
      exception when others then
        pv_error:='Error al momento de actualizar la informacion: ' || sqlerrm;
        return;
      end;
    end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener actualizacion de socio.' || sqlerrm;
  END P_ACTUALIZACION_DIRECCION;  

  --===========================================================================
  --===========================================================================
  PROCEDURE P_CONSULTA_POSIBLE_SOCIOS(pv_tipo_busqueda      in varchar2,
                                      pv_filtro             in varchar2,
                                      pd_fecha_inicial      in date,
                                      pd_fecha_final        in date,
                                      pv_codigo_rol         in varchar2,
                                      pn_codigo_usuario     in number,
                                      pn_codigo_sucursal    in number,
                                      pv_error              out varchar2,
                                      C_POSIBLES_SOCIOS     out ref_cursor)
  IS
  BEGIN  
    
   if pv_codigo_rol in ('DIR_NEG','ASIS_NEG') then--Director de Negocios. 
      if pv_tipo_busqueda = 'TS' then--Todas la sucursales
        OPEN C_POSIBLES_SOCIOS FOR
          select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
                 sna.observaciones, sna.codigo_sucursal,
                 (select descripcion 
                  from sifv_sucursales
                  where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                  sna.codigo_usuario,
                  (select usu_apellidos || ' ' || usu_nombres
                  from sifv_usuarios_sistema
                  where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                  sna.fecha,sna.telefono,
                  tipo_operacion
          from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
          where trunc(sna.fecha) between pd_fecha_inicial and pd_fecha_final
          and sna.codigo_usuario = gps.codigo_usuario
          and  sna.num_identificacion = gps.num_identificacion (+);
      else
        if pv_tipo_busqueda = 'ID' then--cedula
          OPEN C_POSIBLES_SOCIOS FOR
            select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
                 sna.observaciones, sna.codigo_sucursal,
                 (select descripcion 
                  from sifv_sucursales
                  where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                  sna.codigo_usuario,
                  (select usu_apellidos || ' ' || usu_nombres
                  from sifv_usuarios_sistema
                  where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                  sna.fecha,sna.telefono,
                  tipo_operacion
              from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
              where sna.num_identificacion=pv_filtro
              and sna.codigo_usuario = gps.codigo_usuario
              and sna.num_identificacion = gps.num_identificacion (+);
          return;
        end if;
        
        if pv_tipo_busqueda = 'NOM' then--Nombre
          OPEN C_POSIBLES_SOCIOS FOR
            select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
                   sna.observaciones, sna.codigo_sucursal,
                   (select descripcion 
                    from sifv_sucursales
                    where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                    sna.codigo_usuario,
                    (select usu_apellidos || ' ' || usu_nombres
                    from sifv_usuarios_sistema
                    where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                    sna.fecha,sna.telefono,
                    tipo_operacion
            from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
            where upper(sna.apellidos || sna.nombres) like '%'||upper(pv_filtro)||'%'
            and sna.codigo_usuario = gps.codigo_usuario
            and  sna.num_identificacion = gps.num_identificacion (+);
         return;
        end if;
        
        OPEN C_POSIBLES_SOCIOS FOR
            select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
                   sna.observaciones, sna.codigo_sucursal,
                   (select descripcion 
                    from sifv_sucursales
                    where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                    sna.codigo_usuario,
                    (select usu_apellidos || ' ' || usu_nombres
                    from sifv_usuarios_sistema
                    where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                    sna.fecha,sna.telefono,
                    tipo_operacion
            from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
            where sna.codigo_sucursal = pn_codigo_sucursal
            and sna.codigo_usuario = pn_codigo_usuario
            and sna.codigo_usuario = gps.codigo_usuario
            and  sna.num_identificacion = gps.num_identificacion (+);
      end if;
      
      --pv_error:= ' '|| pv_codigo_rol || ' ' ||  pv_tipo_busqueda || ' ' || pn_codigo_usuario || ' ' || pn_codigo_sucursal;
    return;
   end if;

   if pv_codigo_rol in ('JEF_AGEN') then--Jefatura de agencias
     if pv_tipo_busqueda = 'ID' then--cedula
          OPEN C_POSIBLES_SOCIOS FOR
            select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
                 sna.observaciones, sna.codigo_sucursal,
                 (select descripcion 
                  from sifv_sucursales
                  where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                  sna.codigo_usuario,
                  (select usu_apellidos || ' ' || usu_nombres
                  from sifv_usuarios_sistema
                  where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                  sna.fecha,sna.telefono,
                  tipo_operacion
            from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
            where sna.num_identificacion=pv_filtro
            and sna.codigo_sucursal = pn_codigo_sucursal
            and sna.codigo_usuario = gps.codigo_usuario
            and sna.num_identificacion = gps.num_identificacion (+);
       return;
     end if;
     
     if pv_tipo_busqueda = 'NOM' then--Nombre
        OPEN C_POSIBLES_SOCIOS FOR
          select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
                 sna.observaciones, sna.codigo_sucursal,
                 (select descripcion 
                  from sifv_sucursales
                  where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                  sna.codigo_usuario,
                  (select usu_apellidos || ' ' || usu_nombres
                  from sifv_usuarios_sistema
                  where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                  sna.fecha,sna.telefono,
                  tipo_operacion
          from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
          where upper(sna.apellidos || sna.nombres) like '%'||upper(pv_filtro)||'%'
          and sna.codigo_sucursal = pn_codigo_sucursal
          and sna.codigo_usuario = gps.codigo_usuario
          and  sna.num_identificacion = gps.num_identificacion (+);
       return;
      end if;
        
     OPEN C_POSIBLES_SOCIOS FOR
          select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
                 sna.observaciones, sna.codigo_sucursal,
                 (select descripcion 
                  from sifv_sucursales
                  where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                  sna.codigo_usuario,
                  (select usu_apellidos || ' ' || usu_nombres
                  from sifv_usuarios_sistema
                  where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                  sna.fecha,sna.telefono,
                  tipo_operacion
          from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
          where sna.codigo_sucursal = pn_codigo_sucursal
          and sna.codigo_usuario = pn_codigo_usuario
          and sna.codigo_usuario = gps.codigo_usuario
          and  sna.num_identificacion = gps.num_identificacion (+)
          order by sna.fecha;    
     return;
   end if;     
   
   if pv_codigo_rol not in('JEF_AGEN','DIR_NEG') then--Usuarios que registran las gestiones.
     if pv_tipo_busqueda = 'ID' then--Identificacion
        OPEN C_POSIBLES_SOCIOS FOR
            select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
               sna.observaciones, sna.codigo_sucursal,
               (select descripcion 
                from sifv_sucursales
                where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                sna.codigo_usuario,
                (select usu_apellidos || ' ' || usu_nombres
                from sifv_usuarios_sistema
                where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                sna.fecha,sna.telefono,
                tipo_operacion
            from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
            where sna.num_identificacion=pv_filtro
            and sna.codigo_usuario = pn_codigo_usuario
            and sna.codigo_usuario = gps.codigo_usuario
            --and sna.codigo_sucursal = pn_codigo_sucursal
            and sna.num_identificacion = gps.num_identificacion (+);
      end if;
      
      if pv_tipo_busqueda = 'NOM' then
        OPEN C_POSIBLES_SOCIOS FOR
          select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
                 sna.observaciones, sna.codigo_sucursal,
                 (select descripcion 
                  from sifv_sucursales
                  where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                  sna.codigo_usuario,
                  (select usu_apellidos || ' ' || usu_nombres
                  from sifv_usuarios_sistema
                  where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                  sna.fecha,sna.telefono,
                  tipo_operacion
              from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
              where upper(sna.apellidos || sna.nombres) like '%'||upper(pv_filtro)||'%'
              and sna.codigo_usuario = pn_codigo_usuario
              and sna.codigo_usuario = gps.codigo_usuario
              --and sna.codigo_sucursal = pn_codigo_sucursal
              and sna.num_identificacion = gps.num_identificacion (+)
              order by trim(nombres);
            
      end if;
      
      if pv_tipo_busqueda = 'FE' then--Por fechas
        OPEN C_POSIBLES_SOCIOS FOR
          select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
                 sna.observaciones, sna.codigo_sucursal,
                 (select descripcion 
                  from sifv_sucursales
                  where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                  sna.codigo_usuario,
                  (select usu_apellidos || ' ' || usu_nombres
                  from sifv_usuarios_sistema
                  where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                  sna.fecha,sna.telefono,
                  tipo_operacion
              from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
              where trunc(sna.fecha) between pd_fecha_inicial and pd_fecha_final
              and sna.codigo_usuario = pn_codigo_usuario
              and sna.codigo_usuario = gps.codigo_usuario
              --and sna.codigo_sucursal = pn_codigo_sucursal
              and sna.num_identificacion = gps.num_identificacion(+)
              order by trim(nombres);
      end if;
      
      if pv_tipo_busqueda = 'TO' then--Tipo de Operacion
      OPEN C_POSIBLES_SOCIOS FOR
        select sna.num_identificacion, sna.apellidos || ' ' || sna.nombres nombres,
               sna.observaciones, sna.codigo_sucursal,
               (select descripcion 
                from sifv_sucursales
                where codigo_sucursal=sna.codigo_sucursal) descripcion_sucursal,
                sna.codigo_usuario,
                (select usu_apellidos || ' ' || usu_nombres
                from sifv_usuarios_sistema
                where codigo_usuario=sna.codigo_usuario) as nombres_usuario,
                sna.fecha,sna.telefono, gps.tipo_operacion
            from SOCIOS_PERSONAS_NO_ACEPTADOS sna, socios_gestion_posibles_soc gps
            where gps.tipo_operacion = pv_tipo_busqueda
            and sna.codigo_usuario = pn_codigo_usuario
            --and sna.codigo_sucursal = pn_codigo_sucursal
            and sna.num_identificacion = gps.num_identificacion (+)
            order by trim(nombres);
      end if;
    end if;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de recuperar la informacion: ' || sqlerrm;  
  END P_CONSULTA_POSIBLE_SOCIOS;

  --===========================================================================
  --===========================================================================
  PROCEDURE P_CONSULTA_SOCIO_MAYOR_MENOR(pv_tipo_busqueda      in varchar2,
                                         pv_todas_suc          in varchar2,
                                         pn_codigo_sucursal    in number,
                                         pd_fecha_inicial      in date,
                                         pd_fecha_final        in date,
                                         pv_error              out varchar2,
                                         C_LISTA_SOCIOS        out ref_cursor)

  IS
  BEGIN  
    
  
   if pv_tipo_busqueda = '99'  then --
       if pv_todas_suc = 'S' then      
              OPEN C_LISTA_SOCIOS FOR
              /*SELECT s.codigo_socio, s.codigo_sucursal, 
                     (select descripcion from sifv_sucursales 
                      where codigo_sucursal = s.codigo_sucursal and rownum=1) as nombre_sucursal,
                     s.mcli_apellido_pat ||' '||s.mcli_apellido_mat||' '||s.mcli_nombres nombre,
                     s.mcli_fecnaci, trunc(sysdate)-trunc(mme.fecha_ingreso) as tiempo_mayoria_edad,
                     f_calcula_edad_socio(s.mcli_fecnaci, trunc(sysdate)) edad_socio,
                     (select numero from socios_numeros_cel where codigo_socio=s.codigo_socio
                     and codigo_socio in (select max(num_reg) from socios_numeros_cel where codigo_socio=s.codigo_socio)) as numero_celular,
                     s.email, 
                     case when mme.habilitado=1 then 'PENDIENTE'
                          when mme.habilitado=0 then 'ACTUALIZADO'
                     else '--' end as habilitado,
                     (select cuen_numero_cuenta  from capta_cuentas_socios where codigo_socio=s.codigo_socio
                      and codigo_producto=1 and rownum=1 ) as cuen_numero_cuenta
              FROM socios s
                  inner join socios_solisoc_pers_natural pn on pn.codigo_socio  = s.codigo_socio 
                  left join capta_mensajes_mayor_edad mme   on mme.codigo_socio = s.codigo_socio
              WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
              AND   trunc(mme.fecha_ingreso) <= pd_fecha_final;*/
              SELECT  p.codigo_persona as codigo_socio, 
                      ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as codigo_sucursal, 
                   
                    ( select ag.nombre_agencia
                      from VIMACOOP.sifv_agencias ag
                      where ag.codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  and rownum=1
                    ) as nombre_sucursal,
                      
                      pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres as nombre,
                      pn.fecha_nacimiento                                            as mcli_fecnaci, 
                      trunc(sysdate)-trunc(mme.fecha_ingreso)                        as tiempo_mayoria_edad,
                      f_calcula_edad_socio(pn.fecha_nacimiento, trunc(sysdate))      as edad_socio,
                     
                    ( select nvl(numero,null)
                      from vimacoop.pers_telefonos_movil cel
                      where codigo_persona    = p.codigo_persona
                      and cel.numero_registro = ( select max(numero_registro)
                                                  from vimacoop.pers_telefonos_movil 
                                                  where codigo_persona = p.codigo_persona)
                    ) as numero_celular,
                   
                    ( select correo_electronico 
                      from vimacoop.pers_correos_electronicos
                      where codigo_persona = p.codigo_persona
                      and   principal      = 1
                      and   estado         = 1                    
                    ) as email, 
                     
                      case when mme.habilitado=1 then 'PENDIENTE'
                           when mme.habilitado=0 then 'ACTUALIZADO'
                      else '--' end as habilitado,
                       
                    ( select cuen_numero_cuenta  
                      from capta_cuentas_socios 
                      where codigo_socio  = p.codigo_persona
                      and codigo_producto = 1 and rownum = 1 
                    ) as cuen_numero_cuenta
              FROM VIMACOOP.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left join capta_mensajes_mayor_edad mme   on mme.codigo_socio = p.codigo_persona
              WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
              AND   trunc(mme.fecha_ingreso) <= pd_fecha_final;
              
        else
              OPEN C_LISTA_SOCIOS FOR
              /*SELECT s.codigo_socio, s.codigo_sucursal, 
                     (select descripcion from sifv_sucursales 
                      where codigo_sucursal = s.codigo_sucursal and rownum=1) as nombre_sucursal,
                     s.mcli_apellido_pat ||' '||s.mcli_apellido_mat||' '||s.mcli_nombres nombre,
                     s.mcli_fecnaci, trunc(sysdate)-trunc(mme.fecha_ingreso) as tiempo_mayoria_edad,
                     f_calcula_edad_socio(s.mcli_fecnaci, trunc(sysdate)) edad_socio,
                     (select numero from socios_numeros_cel where codigo_socio=s.codigo_socio
                     and codigo_socio in (select max(num_reg) from socios_numeros_cel where codigo_socio=s.codigo_socio)) as numero_celular,
                     s.email, 
                     case when mme.habilitado=1 then 'PENDIENTE'
                          when mme.habilitado=0 then 'ACTUALIZADO'
                     else '--' end as habilitado,
                     (select cuen_numero_cuenta  from capta_cuentas_socios where codigo_socio=s.codigo_socio
                      and codigo_producto=1 and rownum=1 ) as cuen_numero_cuenta
              FROM socios s
                  inner join socios_solisoc_pers_natural1pn on pn.codigo_socio  = s.codigo_socio 
                  left join capta_mensajes_mayor_edad mme   on mme.codigo_socio = s.codigo_socio
              WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
              AND   trunc(mme.fecha_ingreso) <= pd_fecha_final
              AND s.codigo_sucursal         = pn_codigo_sucursal;*/    
              SELECT  p.codigo_persona as codigo_socio, 
                      ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as codigo_sucursal, 
                   
                    ( select ag.nombre_agencia
                      from VIMACOOP.sifv_agencias ag
                      where ag.codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  and rownum=1
                    ) as nombre_sucursal,
                      
                     pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres as nombre,
                     pn.fecha_nacimiento                                            as mcli_fecnaci, 
                     trunc(sysdate)-trunc(mme.fecha_ingreso)                        as tiempo_mayoria_edad,
                     f_calcula_edad_socio(pn.fecha_nacimiento, trunc(sysdate))      as edad_socio,
                     
                   ( select nvl(numero,null)
                     from vimacoop.pers_telefonos_movil cel
                     where codigo_persona    = p.codigo_persona
                     and cel.numero_registro = ( select max(numero_registro)
                                                 from vimacoop.pers_telefonos_movil 
                                                 where codigo_persona = p.codigo_persona)
                   ) as numero_celular,
                   
                   ( select correo_electronico 
                     from vimacoop.pers_correos_electronicos
                     where codigo_persona = p.codigo_persona
                     and   principal      = 1
                     and   estado         = 1                   
                   ) as email, 
                     
                     case when mme.habilitado=1 then 'PENDIENTE'
                          when mme.habilitado=0 then 'ACTUALIZADO'
                     else '--' end as habilitado,
                       
                   ( select cuen_numero_cuenta  
                     from capta_cuentas_socios 
                     where codigo_socio  = p.codigo_persona
                     and codigo_producto = 1 and rownum=1 
                   ) as cuen_numero_cuenta
              FROM VIMACOOP.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left join capta_mensajes_mayor_edad mme on mme.codigo_socio = p.codigo_persona
              WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
              AND   trunc(mme.fecha_ingreso) <= pd_fecha_final
              AND   ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)           = pn_codigo_sucursal;              
        end if;
       
    else
        if pv_todas_suc = 'S' then -- 
              OPEN C_LISTA_SOCIOS FOR
              /*SELECT s.codigo_socio, s.codigo_sucursal, 
                     (select descripcion from sifv_sucursales 
                      where codigo_sucursal = s.codigo_sucursal and rownum=1) as nombre_sucursal,
                     s.mcli_apellido_pat ||' '||s.mcli_apellido_mat||' '||s.mcli_nombres nombre,
                     s.mcli_fecnaci, trunc(sysdate)-trunc(mme.fecha_ingreso) as tiempo_mayoria_edad,
                     f_calcula_edad_socio(s.mcli_fecnaci, trunc(sysdate)) edad_socio,
                     (select numero from socios_numeros_cel where codigo_socio=s.codigo_socio
                     and codigo_socio in (select max(num_reg) from socios_numeros_cel where codigo_socio=s.codigo_socio)) as numero_celular,
                     (select r.usu_nombres||' '||r.usu_apellidos from sifv_usuarios_sistema r
                      where r.codigo_usuario=mme.codigo_usuario and rownum=1) as usuario_actualiza,
                      mme.fecha_ingreso as fecha_actualiza,
                     s.email, 
                     case when mme.habilitado=1 then 'PENDIENTE'
                          when mme.habilitado=0 then 'ACTUALIZADO'
                     else '--' end as habilitado,
                     (select cuen_numero_cuenta  from capta_cuentas_socios where codigo_socio=s.codigo_socio
                      and codigo_producto=1 and rownum=1 ) as cuen_numero_cuenta
              FROM socios s
                  inner join socios_solisoc_pers_natural pn on pn.codigo_socio  = s.codigo_socio 
                  left join capta_mensajes_mayor_edad mme   on mme.codigo_socio = s.codigo_socio
              WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
              AND   trunc(mme.fecha_ingreso) <= pd_fecha_final
              AND mme.habilitado            = pv_tipo_busqueda;*/ 
              SELECT  p.codigo_persona as codigo_socio, 
                      ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as codigo_sucursal, 
                   
                    ( select ag.nombre_agencia
                      from VIMACOOP.sifv_agencias ag
                      where ag.codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  and rownum=1
                    ) as nombre_sucursal,
                      
                      pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres as nombre,
                      pn.fecha_nacimiento                                            as mcli_fecnaci, 
                      trunc(sysdate)-trunc(mme.fecha_ingreso)                        as tiempo_mayoria_edad,
                      f_calcula_edad_socio(pn.fecha_nacimiento, trunc(sysdate))      as edad_socio,
                     
                    ( select nvl(numero,null)
                      from vimacoop.pers_telefonos_movil cel
                      where codigo_persona    = p.codigo_persona
                      and cel.numero_registro = ( select max(numero_registro)
                                                  from vimacoop.pers_telefonos_movil 
                                                  where codigo_persona = p.codigo_persona)
                    ) as numero_celular,
                    
                    ( select r.usu_nombres||' '||r.usu_apellidos 
                      from sifv_usuarios_sistema r
                      where r.codigo_usuario = mme.codigo_usuario and rownum = 1
                    ) as usuario_actualiza,
   
                      mme.fecha_ingreso as fecha_actualiza,
                    ( select correo_electronico 
                      from vimacoop.pers_correos_electronicos
                      where codigo_persona = p.codigo_persona
                      and   principal      = 1
                      and   estado         = 1                    
                    ) as email, 
                     
                      case when mme.habilitado=1 then 'PENDIENTE'
                           when mme.habilitado=0 then 'ACTUALIZADO'
                      else '--' end as habilitado,
                       
                    ( select cuen_numero_cuenta  
                      from capta_cuentas_socios 
                      where codigo_socio  = p.codigo_persona
                      and codigo_producto = 1 and rownum=1 
                    ) as cuen_numero_cuenta
                    
              FROM VIMACOOP.pers_personas p
                  left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                  left join capta_mensajes_mayor_edad mme on mme.codigo_socio = p.codigo_persona
              WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
              AND   trunc(mme.fecha_ingreso) <= pd_fecha_final
              AND   mme.habilitado            = pv_tipo_busqueda;
        else
              if pv_tipo_busqueda = '1' then
                  OPEN C_LISTA_SOCIOS FOR
                  /*SELECT s.codigo_socio, s.codigo_sucursal, 
                         (select descripcion from sifv_sucursales 
                          where codigo_sucursal = s.codigo_sucursal and rownum=1) as nombre_sucursal,
                         s.mcli_apellido_pat ||' '||s.mcli_apellido_mat||' '||s.mcli_nombres nombre,
                         s.mcli_fecnaci, trunc(sysdate)-trunc(mme.fecha_ingreso) as tiempo_mayoria_edad,
                         f_calcula_edad_socio(s.mcli_fecnaci, trunc(sysdate)) edad_socio,
                         (select numero from socios_numeros_cel where codigo_socio=s.codigo_socio
                         and codigo_socio in (select max(num_reg) from socios_numeros_cel where codigo_socio=s.codigo_socio)) as numero_celular,
                         s.email, 
                         case when mme.habilitado=1 then 'PENDIENTE'
                              when mme.habilitado=0 then 'ACTUALIZADO'
                         else '--' end as habilitado,
                         (select cuen_numero_cuenta  from capta_cuentas_socios where codigo_socio=s.codigo_socio
                          and codigo_producto=1 and rownum=1 ) as cuen_numero_cuenta
                  FROM socios s
                      inner join socios_solisoc_pers_natural pn on pn.codigo_socio  = s.codigo_socio 
                      left join capta_mensajes_mayor_edad mme   on mme.codigo_socio = s.codigo_socio
                  WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
                  AND   trunc(mme.fecha_ingreso) <= pd_fecha_final
                  AND mme.habilitado            = pv_tipo_busqueda
                  AND s.codigo_sucursal         = pn_codigo_sucursal;*/
                  SELECT  p.codigo_persona as codigo_socio, 
                          ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as codigo_sucursal, 
                       
                        ( select ag.nombre_agencia
                          from VIMACOOP.sifv_agencias ag
                          where ag.codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  and rownum=1
                        ) as nombre_sucursal,
                          
                          pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres as nombre,
                          pn.fecha_nacimiento                                            as mcli_fecnaci, 
                          trunc(sysdate)-trunc(mme.fecha_ingreso)                        as tiempo_mayoria_edad,
                          f_calcula_edad_socio(pn.fecha_nacimiento, trunc(sysdate))      as edad_socio,
                         
                        ( select nvl(numero,null)
                          from vimacoop.pers_telefonos_movil cel
                          where codigo_persona    = p.codigo_persona
                          and cel.numero_registro = ( select max(numero_registro)
                                                      from vimacoop.pers_telefonos_movil 
                                                      where codigo_persona = p.codigo_persona)
                        ) as numero_celular,
                       
                        ( select correo_electronico 
                          from vimacoop.pers_correos_electronicos
                          where codigo_persona = p.codigo_persona
                          and   principal      = 1
                          and   estado         = 1                        
                        ) as email, 
                         
                          case when mme.habilitado=1 then 'PENDIENTE'
                               when mme.habilitado=0 then 'ACTUALIZADO'
                          else '--' end as habilitado,
                           
                        ( select cuen_numero_cuenta  
                          from capta_cuentas_socios 
                          where codigo_socio  = p.codigo_persona
                          and codigo_producto = 1 and rownum=1 
                        ) as cuen_numero_cuenta
                    
                  FROM VIMACOOP.pers_personas p
                      left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                      left  join capta_mensajes_mayor_edad mme on mme.codigo_socio = p.codigo_persona
                  WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
                  AND   trunc(mme.fecha_ingreso) <= pd_fecha_final
                  AND   mme.habilitado            = pv_tipo_busqueda
                  AND   ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)           = pn_codigo_sucursal;                  
              else
                  OPEN C_LISTA_SOCIOS FOR
                  /*SELECT s.codigo_socio, s.codigo_sucursal, 
                         (select descripcion from sifv_sucursales 
                          where codigo_sucursal = s.codigo_sucursal and rownum=1) as nombre_sucursal,
                         s.mcli_apellido_pat ||' '||s.mcli_apellido_mat||' '||s.mcli_nombres nombre,
                         s.mcli_fecnaci, trunc(sysdate)-trunc(mme.fecha_ingreso) as tiempo_mayoria_edad,
                         f_calcula_edad_socio(s.mcli_fecnaci, trunc(sysdate)) edad_socio,
                         (select numero from socios_numeros_cel where codigo_socio=s.codigo_socio
                         and codigo_socio in (select max(num_reg) from socios_numeros_cel where codigo_socio=s.codigo_socio)) as numero_celular,
                         (select r.usu_nombres||' '||r.usu_apellidos from sifv_usuarios_sistema r
                          where r.codigo_usuario=mme.codigo_usuario and rownum=1) as usuario_actualiza, 
                          mme.fecha_ingreso as fecha_actualiza,
                          case when mme.habilitado=1 then 'PENDIENTE'
                               when mme.habilitado=0 then 'ACTUALIZADO'
                          else '--' end as habilitado,
                         (select cuen_numero_cuenta  from capta_cuentas_socios where codigo_socio=s.codigo_socio
                          and codigo_producto=1 and rownum=1 ) as cuen_numero_cuenta
                  FROM socios s
                      inner join socios_solisoc_pers_natural pn on pn.codigo_socio  = s.codigo_socio 
                      left join capta_mensajes_mayor_edad mme   on mme.codigo_socio = s.codigo_socio
                  WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
                  AND   trunc(mme.fecha_ingreso) <= pd_fecha_final
                  AND mme.habilitado            = pv_tipo_busqueda
                  AND s.codigo_sucursal         = pn_codigo_sucursal;*/ 
                  SELECT  p.codigo_persona as codigo_socio, 
                          ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  as codigo_sucursal, 
                       
                        ( select ag.nombre_agencia
                          from VIMACOOP.sifv_agencias ag
                          where ag.codigo_agencia = ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)  and rownum=1
                        ) as nombre_sucursal,
                          
                          pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres as nombre,
                          pn.fecha_nacimiento                                            as mcli_fecnaci, 
                          trunc(sysdate)-trunc(mme.fecha_ingreso)                        as tiempo_mayoria_edad,
                          f_calcula_edad_socio(pn.fecha_nacimiento, trunc(sysdate))      as edad_socio,
                         
                        ( select nvl(numero,null)
                          from vimacoop.pers_telefonos_movil cel
                          where codigo_persona    = p.codigo_persona
                          and cel.numero_registro = ( select max(numero_registro)
                                                      from vimacoop.pers_telefonos_movil 
                                                      where codigo_persona = p.codigo_persona)
                        ) as numero_celular,
                        
                        ( select r.usu_nombres||' '||r.usu_apellidos 
                          from  sifv_usuarios_sistema r
                          where r.codigo_usuario = mme.codigo_usuario and rownum=1
                        ) as usuario_actualiza,
                           
                          mme.fecha_ingreso as fecha_actualiza,                      
                        ( select correo_electronico 
                          from vimacoop.pers_correos_electronicos
                          where codigo_persona = p.codigo_persona
                          and   principal      = 1
                          and   estado         = 1                        
                        ) as email, 
                         
                          case when mme.habilitado=1 then 'PENDIENTE'
                               when mme.habilitado=0 then 'ACTUALIZADO'
                          else '--' end as habilitado,
                           
                        ( select cuen_numero_cuenta  
                          from capta_cuentas_socios 
                          where codigo_socio  = p.codigo_persona
                          and codigo_producto = 1 and rownum=1 
                        ) as cuen_numero_cuenta
                    
                  FROM VIMACOOP.pers_personas p
                       left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                       left  join capta_mensajes_mayor_edad mme on mme.codigo_socio = p.codigo_persona
                  WHERE trunc(mme.fecha_ingreso) >= pd_fecha_inicial
                  AND   trunc(mme.fecha_ingreso) <= pd_fecha_final
                  AND   mme.habilitado            = pv_tipo_busqueda
                  AND   ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)           = pn_codigo_sucursal;
                                                 
              end if;
        end if;
    end if;
    RETURN;
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al momento de recuperar la informacion: ' || sqlerrm;  
  END P_CONSULTA_SOCIO_MAYOR_MENOR;

  --======================================================================
  --======================================================================
  PROCEDURE P_GUARDAR_DOCU_ACT_INFO_SOCIOS(pv_accion             in varchar2,
                                           pn_codigo_socio       in number,
                                           pn_codigo_documento   in number,
                                           pv_codigo_opcion      in varchar2,
                                           pc_documento          in clob,
                                           pn_codigo_firma       in number,
                                           pn_codigo_empresa     in number,
                                           pn_codigo_agencia     in number,
                                           pn_codigo_sucursal    in number,
                                           pn_codigo_usuario     in number,
                                           pv_codigo_maquina     in varchar,
                                           pv_nomfirma           in varchar2,
                                           pv_pass               in varchar2,
                                           PV_ERROR              OUT VARCHAR2)
  IS
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        insert into SOCIOS_DOCU_FIRMA_DOGITAL
        values(pn_codigo_socio,--     NUMBER(13) not null,
               pn_codigo_documento,-- NUMBER,
               pv_codigo_opcion,--    VARCHAR2(100),
               pc_documento,--        CLOB,
               pn_codigo_firma,--     NUMBER not null,
               sysdate,--fecha_sistema,--    DATE,
               pn_codigo_empresa,--   NUMBER(4),
               pn_codigo_agencia,--   NUMBER(4),
               pn_codigo_sucursal,--  NUMBER(4),
               pn_codigo_usuario,--   NUMBER(5),
               pv_codigo_maquina, --   VARCHAR2(200)
               pv_nomfirma,--         VARCHAR2(200),
               pv_pass --             VARCHAR2(200)
        );
      exception when others then
        pv_error:='Error al momento de guardar la informacion DOCUMENTO: ' || sqlerrm;
        return;
      end;       
    end if;
  EXCEPTION WHEN OTHERS THEN
    PV_ERROR:= 'Exception: GUARDAR INFO. DOCUMENTO: ' || SQLERRM;
  END P_GUARDAR_DOCU_ACT_INFO_SOCIOS;

END PK_INFORMACION_SOCIOS;



---retiro sin tarjeta, revisar porque es identico
--select * from atm_cajeros_sucursales order by numero_serie;
/
