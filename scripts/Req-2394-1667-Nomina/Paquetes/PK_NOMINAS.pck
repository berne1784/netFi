CREATE OR REPLACE PACKAGE PK_NOMINAS IS
       TYPE ref_cursor IS REF CURSOR;

  procedure P_CARGAR_EMPLEADOS(pn_empresa             number,
                               pn_codigo_empleado     number,
                               c_cargar_empleados     out ref_cursor,
                               c_rubros_empl_especial out ref_cursor,
                               c_vinculados           out ref_cursor,
                               c_cargos               out ref_cursor,
                               c_Encargos             out ref_cursor,
                               c_Act_Sectorial_Iess   out ref_cursor);
  -----------------------------------------------------------------------------------------------------
       Procedure P_SCL_CODIGO_EMPLEADO(pn_empresa NUMBER,
                                  pn_cod_empleado out NUMBER,
                                  pv_error out varchar);   
  -----------------------------------------------------------------------------------------------------
       Procedure P_PROFESIONES (pn_codigo_empresa NUMBER,
                                c_profesiones out ref_cursor);                                                                   
  -----------------------------------------------------------------------------------------------------
       Procedure P_LST_TABLAS_COMUNES(parametro NUMBER,
                                      c_consulta out ref_cursor);      
  -----------------------------------------------------------------------------------------------------      
       Procedure F_FAC_CLIENTES_LST_NIV_INSTRUC(C_INSTRUCCION out ref_cursor);  
  -----------------------------------------------------------------------------------------------------             
      Procedure P_LST_HIST_LABORAL (pn_codigo_empleado NUMBER,
                                    pn_codigo_empresa NUMBER,
                                    c_consulta out ref_cursor);           
  -----------------------------------------------------------------------------------------------------
      Procedure P_LST_REF_PESONAL (pn_codigo_empleado NUMBER,
                                   pn_codigo_empresa NUMBER,
                                   c_consulta out ref_cursor);     
  -----------------------------------------------------------------------------------------------------      
     PROCEDURE P_LST_SOC_PARENTESCO (pn_codigo_empresa NUMBER,
                                      C_CONSULTA OUT REF_CURSOR);   
  -----------------------------------------------------------------------------------------------------              
     PROCEDURE P_LST_DATOS_HIJOS (pn_codigo_empleado NUMBER,
                                   pn_codigo_empresa NUMBER,
                                   C_CONSULTA out ref_cursor);    
  -----------------------------------------------------------------------------------------------------             
     PROCEDURE P_LST_BIEN_EFECTIVO(pn_codigo_empleado NUMBER,
                                    pn_codigo_empresa NUMBER,
                                    C_CONSULTA out ref_cursor);  
  -----------------------------------------------------------------------------------------------------
     PROCEDURE P_LST_PASIVOS (pn_codigo_empleado NUMBER,
                               pn_codigo_empresa NUMBER,
                               C_CONSULTA out ref_cursor);     
  -----------------------------------------------------------------------------------------------------
     PROCEDURE P_LST_TARJETAS_CREDITO (pn_codigo_empleado NUMBER,
                                        pn_codigo_empresa NUMBER,
                                        C_CONSULTA out ref_cursor);         
  -----------------------------------------------------------------------------------------------------      
     PROCEDURE P_LST_BIENES_INMUEBLES (pn_codigo_empleado NUMBER,
                                        pn_codigo_empresa NUMBER,
                                        C_CONSULTA out ref_cursor);   
  -----------------------------------------------------------------------------------------------------            
     PROCEDURE P_LST_BIENES_MUEBLES (pn_codigo_empleado number,
                                      pn_codigo_empresa number,
                                      C_CONSULTA out ref_cursor); 
  -----------------------------------------------------------------------------------------------------            
     Procedure P_LST_EstudiosSup_Adicionales(pn_codigo_empleado number,
                                                pn_codigo_empresa number,
                                               pv_estudios varchar,
                                               C_CONSULTA out ref_cursor);  
  -----------------------------------------------------------------------------------------------------        
     PROCEDURE P_TIPOS_IDENTIFICA (c_tipos_identifica out ref_cursor);  
  -----------------------------------------------------------------------------------------------------              
     Procedure P_ESTADO_CIVIL (c_estado_civil out ref_cursor); 
  -----------------------------------------------------------------------------------------------------              
     Procedure P_TIPO_TIEMPO (c_tipo_tiempo out ref_cursor);
  ----------------------------------------------------------------------------------------------------- 
     Procedure P_LST_TIPO_EMPLEADO (c_consulta out ref_cursor);
  -----------------------------------------------------------------------------------------------------       
     Procedure P_LST_DEPARTAMENTOS(pn_empresa number,
                                     C_LST_DEP out ref_cursor);

    -----------------------------------------------------------------------------------------------------       
     PROCEDURE P_LISTA_CUENTAS_AHORRO_EMPL(Pn_Codigo_empresa    in number,
                                           Pn_codigo_Socio      in number,
                                           C_LST_CTAS           out ref_cursor,
                                           Pv_error             out varchar2);
  -----------------------------------------------------------------------------------------------------       
     Procedure P_MANT_EMPLEADOS ( pv_accion varchar,
                          pd_mcli_fecha_hora_sis date,
                          pn_codigo_usuario number,
                          pn_codigo_empresa number,
                          pn_codigo_sucursal number,
                          pn_codigo_agencia number,
                          pn_codigo_empleado number,
                          pv_codigo_referencia varchar,
                          pn_codigo_socio number,
                          pn_codigo_estado number,
                          pv_codigo_identificacion varchar,
                          pv_numero_identificacion varchar,
                          pv_mcli_apellido_pat varchar,
                          pv_mcli_apellido_mat varchar,
                          pv_mcli_nombres varchar,
                          pn_codigo_estado_civil number,
                          pv_genero varchar,
                          pn_codigo_profesion number,
                          pn_codigo_instruccion number,
                          pv_lugnaci varchar,
                          pv_nacionalidad varchar,
                          pd_fecnaci date,
                          pn_tipo_empleado number,
                          pv_dep_codigo varchar,
                          pn_codigo_cargo number,
                          pn_sueldo number,
                          pn_base_iess number,
                          pv_tipo_sangre varchar,
                          pd_fecha_ingreso date,
                          pd_fecha_salida in out date,
                          pv_motivo_salida varchar,
                          pv_aporta_iess varchar,
                          pn_porc_aporte_iess number,
                          pn_mcli_nucleo_familiar number,
                          pn_mcli_cargas_fami number,
                          pv_habilidades_especiales varchar,
                          pv_hab_especial_Sustituto varchar,
                          pv_hab_especial_Discapacidad varchar,
                          pv_mcli_observac varchar,
                          pd_fecha_inicio_vive date,
                          pv_codigo_residencia varchar,
                          pv_tipo_tiempo varchar,
                          pn_tiempo_residencia number,
                          pv_lugar_dir varchar,
                          pv_calle_prin varchar,
                          pv_calle_secu varchar,
                          pv_numerocasa varchar,
                          pv_sector varchar,
                          pv_barrio varchar,
                          pv_referencia varchar,
                          pv_telefono_conv varchar,
                          pv_telefono_cel1 varchar,
                          pv_telefono_cel2 varchar,
                          pv_email varchar,
                          pv_mcli_lat varchar,
                          pv_mcli_long varchar,
                          pv_codigo_identif_cony varchar,
                          pv_numero_id_cony varchar,
                          pv_genero_cony varchar,
                          pn_codigo_profes_cony number,
                          pv_codigo_ocup_cony varchar,
                          pn_codigo_instruc_cony number,
                          pv_mcli_lugnaci_cony varchar,
                          pd_mcli_fecnaci_cony date,
                          pv_mcli_nombres_cony varchar,
                          pv_mcli_apellidos_cony varchar,
                          pv_trabaja_cony varchar,
                          pd_fecha_ini_trab_cony date,
                          pd_fecha_fin_trab_cony date,
                          pv_lugar_trabajo_cony varchar,
                          pv_cargo_cony varchar,
                          pv_sep_bienes_cony varchar,
                          pv_liquida_soc_conyu varchar,
                          pn_ingresos_conyuge number,
                          pv_tipo_discapacidad varchar,
                          pn_Porcentaje_Discapacidad number,
                          pv_Nombre_Sustituto varchar,
                          pv_Id_Sustituto varchar,
                          pv_nro_carnet_conadis varchar,
                          pn_tipo_propidad_vive number,
                          pv_mensaje out varchar,
                          Pv_CodigoMarcacionReloj varchar2,
                          Pn_Cuen_numero_Cuenta number,
                          Pn_Codigo_Sucursal_Labora number,
                          Pn_Codigo_Cargo_JefeInm number,
                          Pd_Fecha_Seleccion in out date,
                          Pd_Fecha_Reclutamiento in out date,
                          Pv_AplicaBoniFormacion in varchar2,
                          Pv_TipoContratoEmpleado in varchar2,
                          Pv_CodActSectorialIess in varchar2,
                          Pn_Val_Bonif_Educacion in number,
                          Pn_Val_Bonif_Responsabilidad in number,
                          pv_error out varchar);        
  -----------------------------------------------------------------------------------------------------
    Procedure P_MANT_ESTUDIOS_GEN (
                      pv_accion varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empleado number,
                      pn_codigo_empresa number,
                      pv_primaria_nombre_inst varchar,
                      pv_primaria_lugar varchar,
                      pd_primaria_fecha_ini date,
                      pd_primaria_fecha_fin date,
                      pv_primaria_observac varchar,
                      pv_secundaria_nombre_inst varchar,
                      pv_secundaria_lugar varchar,
                      pd_secundaria_fecha_ini date,
                      pd_secundaria_fecha_fin date,
                      pv_secundaria_titulo varchar,
                      pv_secundaria_observac varchar,
                      pv_mensaje out varchar,
                      pv_error out varchar); 
    -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_ESTUDIOS_SUP (
                      saccion varchar,
                      ln_primera_vez varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empresa number,
                      pn_codigo_empleado number,
                      pn_id number,
                      pv_titulo varchar,
                      pv_institucion varchar,
                      pd_fecha_ini date,
                      pd_fecha_fin date,
                      pv_tipo varchar,
                      pv_reconocido_por varchar,
                      pv_numero_registro varchar,
                      pd_fecha_registro date,
                      pv_observaciones varchar,
                      pn_codigo_tipo_est_sup in number,
                      pv_mensaje out varchar,
                      pv_error out varchar);
    -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_ESTUDIOS_ADI (
                      saccion varchar,
                      ln_primera_vez varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empresa number,
                      pn_codigo_empleado number,
                      pn_id number,
                      pn_codigo_estudio number,
                      pv_titulo varchar,
                      pv_institucion varchar,
                      pd_fecha_ini date,
                      pd_fecha_fin date,
                      pn_numero_horas number,
                      pv_tipo varchar,
                      pv_reconocido_por varchar,
                      pv_numero_registro varchar,
                      pd_fecha_registro date,
                      pv_observaciones varchar,
                      pn_puntos number,
                      pv_mensaje out varchar,
                      pv_error out varchar);
  -----------------------------------------------------------------------------------------------------
    Procedure P_MANT_HISTOLAB (
            saccion varchar,
            ln_primera_vez varchar,
            pn_codigo_usuario number,
            pn_codigo_empresa number,
            pn_codigo_empleado number,
            pv_nombre_empresa varchar,
            pv_nombre_contacto varchar,
            pv_lugar_empresa varchar,
            pv_direccion_empresa varchar,
            pv_telefono_empresa varchar,
            pd_fecha_ingreso date,
            pd_fecha_salida date,
            pv_cargo varchar,
            pv_motivo_salida varchar,
            pv_observaciones varchar,
            pn_id number,
            pv_mensaje out varchar,
            pv_error out varchar);
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_REFPERSONAL (
                                      saccion varchar,
                                      ln_primera_vez varchar,
                                      pn_codigo_usuario number,
                                      pn_codigo_empresa number,
                                      pn_codigo_empleado number,
                                      pv_numero_identificacion varchar,
                                      pv_apellido_pat varchar,
                                      pv_apellido_mat varchar,
                                      pv_nombres varchar,
                                      pv_domicilio varchar,
                                      pv_telefono varchar,
                                      pn_codigo_parentesco number,
                                      pv_lugar_trabajo varchar,
                                      pv_telefono_trab varchar,
                                      pv_observaciones varchar,
                                      pn_id number,
                                      pv_mensaje out varchar,
                                      pv_error out varchar);
  -----------------------------------------------------------------------------------------------------            
     Procedure P_MANT_DATOSHIJOS (
                          saccion varchar,
                          ln_primera_vez varchar,
                          pn_codigo_usuario number,
                          pn_codigo_empresa number,
                          pn_codigo_empleado number,
                          pv_numero_identificacion varchar,
                          pv_apellido_pat varchar,
                          pv_apellido_mat varchar,
                          pv_nombres varchar,
                          pv_lugar_nacimiento varchar,
                          pd_fecha_nacimiento date,
                          pv_observaciones varchar,
                          pn_id number,
                          pv_mensaje out varchar,
                          pv_error out varchar);
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_BIENINM (
                saccion varchar,
                ln_primera_vez varchar,
                pn_codigo_usuario number,
                pn_codigo_empresa number,
                pn_codigo_empleado number,
                pv_tipo_bien varchar,
                pd_fecha_adquisicion date,
                pd_fecha_reg_propiedad date,
                pv_num_predio varchar,
                pn_valor_del_bien number,
                pv_lugar_bien varchar,
                pv_calle_prin varchar,
                pv_calle_secu varchar,
                pv_numerocasa varchar,
                pv_sector varchar,
                pv_barrio varchar,
                pv_hipotecado varchar,
                pv_prendado varchar,
                pv_observaciones varchar,
                pv_mensaje out varchar,
                pv_error out varchar);     
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_BIENMUEB (
                                    saccion varchar,
                                    ln_primera_vez varchar,
                                    pn_codigo_usuario number,
                                    pn_codigo_empresa number,
                                    pn_codigo_empleado number,
                                    pv_tipo_bien varchar,
                                    pv_numero_placa varchar,
                                    pv_anio_fabricacion varchar,
                                    pv_marca varchar,
                                    pn_valor_del_bien number,
                                    pv_prendado varchar,
                                    pv_observaciones varchar,
                                    pv_mensaje out varchar,
                                    pv_error out varchar);
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_EFECTIVO (
                            saccion varchar,
                            ln_primera_vez varchar,
                            pn_codigo_usuario number,
                            pn_codigo_empresa number,
                            pn_codigo_empleado number,
                            pv_lugar_tiene_efec varchar,
                            pv_inst_financiera varchar,
                            pv_tipo_efectivo varchar,
                            pv_tipo_cuenta varchar,
                            pv_numero_cuenta varchar,
                            pd_fecha_inversion date,
                            pn_total number,
                            pv_observaciones varchar,
                            pn_id number,
                            pv_mensaje out varchar,
                            pv_error out varchar);
  -----------------------------------------------------------------------------------------------------
     Procedure P_MANT_PASIVOS (
                                saccion varchar,
                                ln_primera_vez varchar,
                                pn_codigo_usuario number,
                                pn_codigo_empresa number,
                                pn_codigo_empleado number,
                                pv_tipo_pasivo varchar,
                                pv_lugar_tiene_pasivo varchar,
                                pv_inst_mant_pasivo varchar,
                                pn_total number,
                                pv_observaciones varchar,
                                pn_id number,
                                pv_mensaje out varchar,
                                pv_error out varchar);
  -----------------------------------------------------------------------------------------------------
     Procedure P_MANT_TARCRED (
                                      saccion varchar,
                                      ln_primera_vez varchar,
                                      pn_codigo_usuario number,
                                      pn_codigo_empresa number,
                                      pn_codigo_empleado number,
                                      pv_institucion_finan varchar,
                                      pv_nombre_tarjeta varchar,
                                      pv_numero_tarjeta varchar,
                                      pd_fecha_expedicion date,
                                      pd_fecha_vencimiento date,
                                      pn_cupo_otorgado number,
                                      pv_observaciones varchar,
                                      pn_id number,
                                      pv_mensaje out varchar,
                                      pv_error out varchar);
  -----------------------------------------------------------------------------------------------------
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_MOV_PERSONAL_CARGO ( Pn_Codigo_Empresa          in number,
                                            Pn_Codigo_usuario          in number,
                                            Pn_Codigo_Empleado         in number,
                                            Pd_FecIni_act              in date,
                                            Pd_FecFin_act              in date,
                                            Pn_Codigo_cargo_act        in number,
                                            Pd_FecIni_nue              in date,
                                            Pd_FecFin_nue              in date,
                                            Pn_Codigo_cargo_nue        in number,
                                            Pn_Codigo_Sucursal_nue     in number,
                                            Pn_Codigo_Grupo_Trabajo    in number,
                                            Pn_Codigo_Nivel_Jerarquico in number,
                                            pv_error                   out varchar);
  -----------------------------------------------------------------------------------------------------
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_MOV_PERSONAL_ENCARGO ( Pn_Codigo_Empresa          in number,
                                              Pn_Codigo_usuario          in number,
                                              Pn_Codigo_Empleado         in number,
                                              Pd_FecIni_enc              in date,
                                              Pd_FecFin_enc              in date,
                                              Pn_Codigo_cargo_enc        in number,
                                              Pn_Codigo_Empleado_encargo in number,
                                              Pn_Codigo_Sucursal_nue     in number,
                                              pv_error                   out varchar);

  -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_MOV_PERSONAL_CARGO ( Pn_Codigo_Empresa     in number,
                                              Pn_Codigo_usuario   in number,
                                              Pn_Codigo_Empleado  in number,
                                              c_lista_cargos      out ref_cursor,
                                              pv_error            out varchar);
  -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_MOV_PERSONAL_ENCARGO ( Pn_Codigo_Empresa   in number,
                                              Pn_Codigo_usuario   in number,
                                              Pn_Codigo_Empleado  in number,
                                              c_lista_Encargos    out ref_cursor,
                                              pv_error            out varchar);
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_CLIMA_LABORAL (Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_usuario    in number,
                                      Pn_Codigo_Empleado   in number,
                                      Pd_fecha_aplicacion  in date,
                                      Pn_nota_obtenida     in number,
                                      Pn_codigo_sucursal   in number,
                                      pv_error             out varchar);

      -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_DESEMPENO_EMPLEADOS (Pn_Codigo_Empresa          in number,  
                                            Pn_Codigo_usuario          in number,
                                            Pn_Codigo_Empleado         in number,
                                            Pd_fecha_aplicacion        in date,
                                            Pn_nota_obtenida_evaluador in number,
                                            Pn_codigo_sucursal         in number,
                                            Pn_nota_obtenida_general   in number,
                                            pv_error                   out varchar);

      -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_CLIMA_LABORAL (Pn_Codigo_Empresa   in number,
                                      Pn_Codigo_usuario   in number,
                                      Pn_Codigo_Empleado  in number,
                                      c_lista_clilab      out ref_cursor,
                                      pv_error            out varchar);

      -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_DESEMPENO_EMPLEADOS ( Pn_Codigo_Empresa    in number,
                                              Pn_Codigo_usuario   in number,
                                              Pn_Codigo_Empleado  in number,
                                              c_lista_Desempeno   out ref_cursor,
                                              pv_error            out varchar);

      -----------------------------------------------------------------------------------------------------
      Procedure P_EMPLEADOS_VACACIONES (Pn_Codigo_Empresa  in number,
                                        Pn_Codigo_usuario  in number,
                                        Pn_Codigo_Empleado in number,
                                        c_dias_vacaciones  out ref_cursor,
                                        c_histo_vacaciones out ref_cursor,
                                        pv_error           out varchar);

      -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_AMONESTACIONES_EMPLEADO (Pn_Codigo_Empresa          in number,  
                                                Pn_Codigo_usuario          in number,
                                                Pn_Codigo_Empleado         in number,
                                                Pd_fecha_amonestacion      in date,
                                                Pn_Tipo_Amonestacion       in number,
                                                Pv_Motivo                  in varchar2,
                                                Pn_Porc_Amonestacion       in number,
                                                pv_error                   out varchar);

      -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_AMONESTACIONES_EMPLEADO (Pn_Codigo_Empresa     in number,
                                                Pn_Codigo_usuario     in number,
                                                Pn_Codigo_Empleado    in number,
                                                c_hist_amonestaciones out ref_cursor,
                                                pv_error              out varchar);
                                                
      ----------------------------------------    
      PROCEDURE P_MANT_HORAS_EXTRAOR_SUPLE( pn_numero_solicitud in number,
                                            PV_ACCION in varchar,
                                            pn_codigo_usuario in number,
                                            pn_codigo_empresa in number,
                                            pn_codigo_empleado_Lider in number,
                                            pn_codigo_empleado in number,
                                            pn_Horas_Extraordinarias in number,
                                            pn_horas_suplementarias in number,
                                            pn_horas_nocturnas in number,
                                            pv_solicitud_observaciones in varchar,
                                            Pd_fecha in date,
                                            pv_error out varchar);
      -----------------------------------------------------------------------------------------------------
      Procedure P_HORAS_EXTRAOR_SUPLE(Pn_Codigo_Empresa   in number,
                                      pn_numero_solicitud in number,
                                      c_horas             out ref_cursor,
                                      pv_error            out varchar);

      -----------------------------------------------------------------------------------------------------

      Procedure P_HORAS_EX_SU_APROBACION( Pn_Codigo_Empresa        in number,
                                          pn_Codigo_empleado_lider in number,
                                          c_horas                  out ref_cursor,
                                          pv_error                 out varchar);
      -----------------------------------------------------------------------------------------------------

      PROCEDURE P_APROBACION_HORAS_EXTRAOR_SUPLE( pn_numero_solicitud in number,
                                                  pn_codigo_usuario in number,
                                                  pn_codigo_empleado_Lider in number,
                                                  pn_codigo_empleado in number,
                                                  pn_Horas_Extraordinarias in number,
                                                  pn_horas_suplementarias in number,
                                                  pv_Aprobacion_observaciones in varchar,
                                                  pv_error out varchar);
      -----------------------------------------------------------------------------------------------------

      PROCEDURE P_EMPLEADO_LIDER (pn_codigo_empresa number,
                                  Pn_Codigo_Usuario number,
                                  C_EMPLEADO out ref_cursor);

      -----------------------------------------------------------------------------------------------------

      PROCEDURE P_LISTA_EMPLEADOS_LIDERES (pn_codigo_empresa number,
                                           C_LIDERES out ref_cursor);
      -----------------------------------------------------------------------------------------------------
     Procedure p_eliminar_empleado (
                            pn_codigo_empleado number,
                            pn_codigo_empresa number,
                            pv_mensaje out varchar,
                            pv_error out varchar);
  -----------------------------------------------------------------------------------------------------      
     Procedure P_GUADAR_IMAGENES_EMPLEADOS (       
                                pn_codigo_empleado NUMBER,
                                pb_imagen blob,
                                pn_codigo_empresa NUMBER,
                                pn_codigo_usuario NUMBER,
                                pv_terminal varchar,
                                pv_descripcion varchar,
                                pn_numero_imagen in out NUMBER,
                                pv_solicitud varchar,
                                pv_mensaje out varchar,
                                pv_error out varchar); 
  -----------------------------------------------------------------------------------------------------          
      Procedure P_LST_TIPOS_ROLES(pn_empresa number,
                                  C_CONSULTA out ref_cursor);

  -----------------------------------------------------------------------------------------------------                                  C_CONSULTA out ref_cursor);                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            
      Procedure P_GENERA_ROL (
                              pn_tipo_rol IN number,
                              pn_tipo_empleado IN number,
                              pd_fecha_rol IN date,
                              pv_terminal IN varchar2,
                              pn_codigo_usuario IN number,
                              pn_codigo_empresa IN number,
                              pv_mensaje OUT varchar2,
                              pv_error OUT varchar2);
      --------------------------------------------------------
      PROCEDURE P_EJECUTA_CONDICION_ROL(
                                        pd_fecha_rol          IN date,
                                        pn_tipo_rol           IN NUMBER,
                                        pn_codigo_empleado    IN NUMBER,
                                        pn_tipo_empleado      IN NUMBER,
                                        pn_rub_codigo         IN NUMBER,
                                        pn_codigo_usuario     IN NUMBER,
                                        pn_codigo_empresa     IN NUMBER,
                                        pn_valor_formula      OUT NUMBER,

                                        pv_condicion_formula  OUT VARCHAR2,
                                        pv_error              OUT VARCHAR2,
                                        pn_rub_sin_calcular   OUT NUMBER);

      ------------------------------------------------------------------------------------         
      PROCEDURE P_EJECUTA_FORMULA_ROL (
                                        pd_fecha_rol              IN date,
                                        pn_tipo_rol               IN NUMBER,
                                        pn_codigo_empleado        IN NUMBER,
                                        pn_tipo_empleado          IN NUMBER,
                                        pn_rub_codigo             IN NUMBER,
                                        pn_codigo_usuario         IN NUMBER,
                                        pn_codigo_empresa         IN NUMBER,
                                        pn_valor_formula          OUT NUMBER,
                                        pv_error                  OUT varchar2,
                                        pn_rub_sin_calcular       OUT NUMBER);

      ------------------------------------------------------------------------------------         
      
      PROCEDURE P_EJECUTA_RUBROS_ESPECIALES ( pd_fecha_rol              IN date,
                                              pn_tipo_rol               IN NUMBER,
                                              pn_codigo_empleado        IN NUMBER,
                                              pn_tipo_empleado          IN NUMBER,
                                              pn_rub_codigo             IN NUMBER,
                                              pn_codigo_usuario         IN NUMBER,
                                              pn_codigo_empresa         IN NUMBER,
                                              pn_valor_formula          OUT NUMBER,
                                              pv_error                  OUT varchar2,
                                              pn_rub_sin_calcular       OUT NUMBER);

      ------------------------------------------------------------------------------------         

      Procedure F_GEN_LUGARES (pv_filtro varchar,
                               C_LUGARES out ref_cursor);     
      ------------------------------------------------------------------------------------
      Procedure P_CONSULTA_EMPLEADOS(c_consulta out ref_cursor);    
      ------------------------------------------------------------------------------------
      Procedure P_MANT_TABLAS_COMUNES(pv_accion in out varchar,
                                      pn_codigo_tabla number,
                                      pv_descripcion_tabla varchar,
                                      pn_codigo_campo number,
                                      pv_descripcion_campo varchar,
                                      pv_mensaje out varchar,
                                      pv_error out varchar);    
      ------------------------------------------------------------------------------------                                                                                          
      Procedure P_GRABA_RUBROS_ESPECIALES_EMPL (
                                          pn_codigo_empresa NUMBER,
                                          pn_codigo_empleado NUMBER,
                                          pn_rub_codigo NUMBER,
                                          pv_rub_tipo_pago varchar,
                                          pv_rub_formula varchar,
                                          pv_solicitud varchar,
                                          pv_mensaje out varchar,
                                          pv_error out varchar);
      ------------------------------------------------------------------------------------
      Procedure P_BUSCA_EMPLEADOS (
                          pv_filtro varchar,
                          pv_tipo_busqueda varchar,
                          c_errores out ref_cursor,
                          c_busca_emp out ref_cursor);     
      ------------------------------------------------------------------------------------
      Procedure P_BUSCA_CARGOS (        
                              pv_filtro varchar,
                              pn_codigo_empresa number,
                              c_errores out ref_cursor,
                              c_cargos out ref_cursor);        
      ------------------------------------------------------------------------------------
      Procedure P_BUSCA_CREDITOS_EMP (        
                  pv_filtro varchar,
                  pn_codigo_empresa number,
                  pd_fecha_inicial date,
                  pd_fecha_final date,
                  pv_tipo_busqueda varchar,
                  c_errores out ref_cursor,
                  c_busca_cred out ref_cursor,
                  c_busca_cred_det out ref_cursor); 
      ------------------------------------------------------------------------------------
      Procedure P_BUSCA_RUBROS_INGRESOS(
                                pn_codigo_empresa number,
                                C_CONSULTA out ref_cursor); 
      ------------------------------------------------------------------------------------
      Procedure P_LST_PERIODICIDAD (
                  pn_empresa number,
                  c_periodicidad out ref_cursor);     
      ------------------------------------------------------------------------------------
      Procedure P_GRABA_CREDITOS_EMPLEADOS (        
                      pn_codigo_credito in out number,
                      pn_codigo_empleado number,
                      pd_fecha_credito date,
                      pn_monto_solicitado number,
                      pn_plazo_meses number,
                      pv_periodicidad varchar,
                      pv_observaciones varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empresa number,
                      pn_codigo_sucursal number,
                      pv_codigo_terminal varchar,
                      pv_estado_credito varchar,
                      pv_solicitud varchar,
                      pv_mensaje out varchar,
                      pv_error out varchar);
      ------------------------------------------------------------------------------------
      Procedure P_LISTA_TIPO_ROL_X_TIPO_EMP (        
                        pn_tipo_rol number,
                        pn_codigo_empresa number,
                        c_consulta out ref_cursor,
                        c_errores out ref_cursor);
      ------------------------------------------------------------------------------------
      Procedure P_GRABA_TIP_ROL_X_TIPO_EMP (        
                          pn_tipo_rol number,
                          pn_tipo_empleado number,
                          pn_codigo_usuario number,
                          pn_codigo_empresa number,
                          pv_solicitud varchar,
                          pv_mensaje out varchar,
                          pv_error out varchar); 
      ------------------------------------------------------------------------------------
      Procedure P_CONS_DET_RUBROS_ROL(        
                          pn_codigo_empresa number,
                          pn_codigo_empleado number,
                          pn_tipo_empleado number,
                          pn_tipo_rol number,
                          pn_rub_codigo number,
                          pd_fecha_ult_rol date,
                          c_det_rubros out ref_cursor,
                          c_errores out ref_cursor); 
      ------------------------------------------------------------------------------------                       
      Procedure P_MODIFICA_RUBROS_ROL(        
                            pv_opcion varchar,
                            pn_codigo_ingreso number,
                            pn_codigo_fila number,
                            pn_valor number,
                            pd_fecha date,
                            pv_observaciones varchar,
                            pv_error out varchar); 
       ------------------------------------------------------------------------------------
       Procedure P_LST_TIPO_ROL_EMPL(
                      pn_tipo_rol number,
                      pn_codigo_empresa number,
                      C_CONSULTA out ref_cursor);   
       ------------------------------------------------------------------------------------               
       Procedure P_CONSULTA_RUBROS_TIPO_ROL(                
              pn_tipo_rol number,
              C_CONSULTA out ref_cursor);       
       ------------------------------------------------------------------------------------
       Procedure VERIFICA_CARGA_PREST_EMPL(        
                      pn_tipo_rol number,
                      pn_tipo_empleado number,
                      pd_fecha_rol date,
                      pv_terminal varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empresa number,
                      pn_existe out number,
                      pv_error out varchar);    
       ------------------------------------------------------------------------------------
       PROCEDURE P_SCL_CODIGO_RUBRO(
                        pn_empresa number,
                        pn_rub_codigo out number,
                        pv_error out varchar);  
                        
       ------------------------------------------------------------------------------------
       PROCEDURE P_LST_RUBROS(
                          pn_rub_codigo number,
                          pn_codigo_empresa number,
                          pv_opcion varchar,
                          C_CONSULTA out ref_cursor);    
       ------------------------------------------------------------------------------------                   
       PROCEDURE P_LST_FORMULAS_RUBROS(
                        pn_rub_codigo number,
                        pn_codigo_empresa number,
                        C_CONSULTA out ref_cursor);
       ------------------------------------------------------------------------------------
       PROCEDURE P_LST_CONDICIONES_RUBROS(
                          pn_rub_codigo number,
                          pn_codigo_empresa number,
                          C_CONSULTA out ref_cursor);      
       ------------------------------------------------------------------------------------
       PROCEDURE P_MANT_RUBROS(
                          pv_accion varchar,
                          Pn_codigo_usuario number,
                          pn_rub_codigo number,
                          pv_rub_descripcion varchar,
                          pv_rub_abreviado varchar,
                          pv_rub_tipo varchar,
                          pn_rub_iess number,
                          pn_rub_ingresa_valor number,
                          pn_rub_tiene_formula number,
                          pv_rub_cuenta_contable varchar,
                          pv_rub_debito_credito varchar,
                          pv_rub_cuenta_presupuesto varchar,
                          pn_rub_impuesto_renta number,
                          pn_codigo_empresa number,
                          pv_rub_sumatoria varchar,
                          pv_mensaje out varchar,
                          pv_error out varchar);  
       ------------------------------------------------------------------------------------
       PROCEDURE P_MANT_FORMULAS_RUBROS(
                        pv_primera_vez number,
                        pn_rub_codigo number,
                        pn_form_orden number,
                        pv_form_operador1 varchar,
                        pv_form_tipo_dato varchar,
                        pv_form_nombre_dato varchar,
                        pv_form_nombre_campo varchar,
                        pv_form_operador2 varchar,
                        pn_codigo_empresa number,
                        pv_mensaje out varchar,
                        pv_error out varchar);      
       ------------------------------------------------------------------------------------
       PROCEDURE P_MANT_CONDICIONES_RUBROS(
                        pv_primera_vez number,
                        pn_rub_codigo number,
                        pn_cond_orden number,
                        pv_cond_operador1 varchar,
                        pv_cond_tipo_dato1 varchar,
                        pv_cond_nombre_dato1 varchar,
                        pv_cond_nombre_campo1 varchar,
                        pv_cond_operador2 varchar,
                        pv_cond_tipo_dato2 varchar,
                        pv_cond_nombre_dato2 varchar,
                        pv_cond_nombre_campo2 varchar,
                        pn_codigo_empresa number,
                        pv_mensaje out varchar,
                        pv_error out varchar);  
       ------------------------------------------------------------------------------------
       PROCEDURE P_SCL_TIPOS_EMPLEADOS(
          pn_empresa number,
          pn_tipo_empleado out number,
          pv_error out varchar);    
       ------------------------------------------------------------------------------------
       PROCEDURE P_MANT_TIPOS_DE_EMPLEADOS(
                        pv_accion varchar,
                        pn_tipo_empleado number,
                        pv_descripcion varchar,
                        pn_codigo_usuario number,
                        pn_codigo_empresa number,
                        pv_mensaje out varchar,
                        pv_error out varchar);  
       ------------------------------------------------------------------------------------
       Procedure P_SCL_TIPO_ROL (        
                    pn_empresa number,
                    pn_tipo_rol out varchar,
                    pv_error out varchar);   
       ------------------------------------------------------------------------------------             
       PROCEDURE P_MANT_TIPOS_DE_ROLES (
                    pv_accion varchar,
                    pn_tipo_rol number,
                    pv_descripcion varchar,
                    pv_codigo_periodicidad varchar,
                    pd_fecha_ultimo_rol date,
                    pn_codigo_usuario number,
                    pn_codigo_empresa number,
                    pv_mensaje out varchar,
                    pv_error out varchar);  
       ------------------------------------------------------------------------------------
       PROCEDURE P_LST_NOM_DETALLE_RUB_TIP_ROL (        
                      pn_tipo_rol number,
                      pn_codigo_empresa number,
                      c_consulta out ref_cursor,
                      c_errores out ref_cursor); 
       ------------------------------------------------------------------------------------                
       PROCEDURE P_ORDEN_DET_RUB_TIP_ROL (        
                            pn_tipo_rol number,
                            pn_codigo_empresa number,
                            pv_orden varchar,
                            c_cursor out ref_cursor,
                            c_errores out ref_cursor); 
       ------------------------------------------------------------------------------------
       PROCEDURE P_GRAB_NOM_DET_RUB_TIP_ROL (
                        pn_tipo_rol number,
                        pn_rub_codigo number,
                        pn_orden_calculo number,
                        pv_imprime varchar,
                        pn_orden_imprime number,
                        pn_codigo_empresa number,
                        pn_codigo_usuario number,
                        pv_teminal varchar,
                        pv_solicitud varchar,
                        pv_mensaje out varchar,
                        pv_error out varchar);
       ------------------------------------------------------------------------------------
       PROCEDURE P_CONS_DATOS_RUBROS_ROL (        
                          pn_codigo_empresa number,
                          pn_tipo_empleado number,
                          pn_tipo_rol number,
                          pn_rub_codigo number,
                          pd_fecha_ult_rol date,
                          c_ingresa_valores out ref_cursor,
                          c_consulta_valores out ref_cursor,
                          c_errores out ref_cursor);
       ------------------------------------------------------------------------------------
       PROCEDURE P_GRABA_RUBROS_ROL (        
                          pn_tipo_rol number,
                          pn_rub_codigo number,
                          pn_codigo_empleado number,
                          pn_valor number,
                          pd_fecha date,
                          pn_codigo_usuario number,
                          pv_terminal varchar,
                          pn_codigo_empresa number,
                          pv_observaciones varchar,
                          pn_codigo_secuencia number,
                          pn_numero_linea number,
                          pn_codigo_credito number,
                          pv_error out varchar,
                          pv_mensaje out varchar);       
       ------------------------------------------------------------------------------------
       PROCEDURE P_CONS_DET_RUBROS_INGRE (        
                  pn_cod_ingreso number,
                  c_error out ref_cursor,
                  c_consulta out ref_cursor);    
       ------------------------------------------------------------------------------------
       PROCEDURE P_BORRAR_DETALLE_INGRE(        
                  pn_cod_ingreso number,
                  pv_error out varchar);      
       ------------------------------------------------------------------------------------
       PROCEDURE P_MUESTRA_ROL(        
                        pn_tipo_rol number,
                        pn_tipo_empleado number,
                        pd_fecha_rol date,
                        pv_tipo varchar,
                        pn_codigo_usuario number,
                        pv_terminal varchar,
                        pn_codigo_empresa number,
                        pv_observaciones varchar,
                        pv_nombre_tabla_rol varchar,
                        pn_codigo_empleado_ini number,
                        pn_codigo_empleado_fin number,
                        c_errores out ref_cursor,
                        c_rol out ref_cursor);  
       ------------------------------------------------------------------------------------
       PROCEDURE P_LST_ESTUDIOS_GEN(
                          PN_CODIGO_EMPLEADO number,
                          PN_CODIGO_EMPRESA number,
                          C_CONSULTA out ref_cursor);  
       ------------------------------------------------------------------------------------
       PROCEDURE CARGA_PRESTAMOS_EMPL(
          pn_tipo_rol number,
          pn_tipo_empleado number,
          pd_fecha_rol date,
          pv_terminal varchar,
          pn_codigo_usuario number,
          pn_codigo_empresa number,
          pv_mensaje out varchar,
          pv_error out varchar);
       ------------------------------------------------------------------------------------   
        PROCEDURE P_IMPRIME_ROL(
          pn_tipo_rol number,
          pn_tipo_empleado number,
          pd_fecha_rol date,
          pn_codigo_usuario number,
          pv_terminal varchar2,
          pn_codigo_empresa number,
          pv_observaciones varchar2,
          pv_nombre_tabla_rol OUT varchar2,
          pv_error OUT varchar2,
          pv_mensaje OUT varchar2);

     --=====================================================================
     --=====================================================================
     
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
                             Pv_Mensajeria        OUT VARCHAR2,
                             Pv_Error             out varchar2
                             );
        -------------------------------------------------------------------------------------                                     

        PROCEDURE P_LISTA_TIPOS_ANTICIPO(c_consulta out ref_cursor,
                                         pv_error out varchar);
        -------------------------------------------------------------------------------------                                     
        PROCEDURE P_MANT_SOLICITUD_ANTICIPO(
          pn_numero_solicitud in number,
          PV_ACCION in varchar,
          pn_codigo_usuario in number,
          pn_codigo_empresa in number,
          pn_codigo_sucursal in number,
          pn_codigo_agencia in number,
          pn_codigo_empleado in number,
          pv_estado in varchar,
          pn_codigo_anticipo in number,
          pn_valor_anticipo in number,
          pv_solicitud_observaciones in varchar,
          pv_aprobacion_observaciones in varchar,
          pv_error out varchar);
       ----------------------------------------
        PROCEDURE P_LISTA_ANTICIPOS( pv_filtro in varchar2, -- filtro es por nombre de empleado
                                     c_consulta out ref_cursor,
                                     pv_error out varchar);
                                        
    ----------------------------------------    
    PROCEDURE P_AUTORIZACION_ANTICIPO(pn_numero_solicitud         in number,
                                      pn_codigo_usuario           in number,
                                      pn_codigo_empresa           in number,
                                      pn_codigo_sucursal          in number,
                                      pn_codigo_empleado          in number,
                                      pv_estado_autoriza          in varchar,
                                      pv_aprobacion_observaciones in varchar,
                                      pn_valor_autorizado         in number,
                                      pv_terminal                  in varchar2,  
                                      pv_error                    out varchar
                                      ); 
    ----------------------------------------
    PROCEDURE P_LISTA_ANTICIPOS_AUTORIZADOS( pd_fecha_ini                in date, 
                                             pd_fecha_fin                in date,
                                             pv_estado                   in varchar2,
                                             c_consulta                  out ref_cursor,
                                             pv_error                    out varchar);                                                                        

    --==============================================
    --==============================================
    Procedure P_CARGA_RUBROS_MANUALES ( Pn_codigoEmpresa    in number,
                                        Pn_tipo_rol         in number,
                                        Pn_rub_codigo       in number,
                                        Pn_codigo_empleado  in number,
                                        Pn_valor            in number,
                                        Pd_fecha            in date,
                                        Pn_codigo_usuario   in number,
                                        Pv_terminal         in varchar2,
                                        Pn_codigo_empresa   in number,
                                        Pv_observaciones    in varchar2,
                                        Pn_codigo_secuencia in number,
                                        Pn_numero_linea     in number,
                                        Pn_accion           in varchar2,
                                        Pv_error            out varchar2);
                 
    --==============================================
    --==============================================
    PROCEDURE P_RUBROS_CARGADOS_MANUAL( pn_codigo_empresa in number,
                                        pn_tipo_rol       in number,
                                        pd_fecha_ult_rol  in date,
                                        c_rubros_cargados in out ref_cursor); 

    --====================================================
    --====================================================

    PROCEDURE P_LISTA_DETALLE_RUBROS( pn_codigo_ingreso in number, 
                                      c_consulta        out ref_cursor,
                                      pv_error          out varchar);

    --====================================================
    --====================================================
    
    PROCEDURE P_LISTA_EMPLEADOS_VACACIONES( Pn_codigo_Empresa  in number, 
                                            Pn_codigo_empleado in number, 
                                            c_consulta         out ref_cursor,
                                            pv_error           out varchar);
                                 
    --====================================================
    --====================================================

    PROCEDURE P_SOLI_VACACIONES_PEND( Pn_codigo_Empresa    in number, 
                                      Pn_codigo_empleado   in number, 
                                      c_detalle_vacaciones out ref_cursor,
                                      pv_error             out varchar);                                                    

    --====================================================
    --====================================================

    PROCEDURE P_SOLICITUD_VACACIONES( Pn_codigo_Empresa      in number, 
                                      Pn_Codigo_Usuario      in number,
                                      Pn_codigo_solicitud    in number,
                                      Pn_codigo_empleado     in number, 
                                      Pn_codigo_cargo        in number, 
                                      Pd_fecIni              in date,
                                      Pd_FecFin              in date,
                                      Pn_Dias_Solicita       in number,
                                      Pd_fecha_Solicitud     in date,
                                      Pv_AnticipaVacaciones  in varchar2,
                                      Pv_Observaciones       in varchar2,
                                      Pv_Accion              in varchar,
                                      pv_error               out varchar);

    --====================================================
    --====================================================
    
    PROCEDURE P_LISTA_AUT_VAC_PEND( Pn_codigo_Empresa     in number, 
                                    Pn_CODIGO_USUARIO     in number, 
                                    c_autoriza_vacaciones out ref_cursor,
                                    pv_error              out varchar);

    --====================================================
    --====================================================
    
     PROCEDURE P_LISTA_VACACIONES_AUTO( Pn_codigo_Empresa         in number, 
                                        Pn_CODIGO_USUARIO         in number, 
                                        c_vacaciones_autorizadas  out ref_cursor,
                                        pv_error                  out varchar);

    --====================================================
    --====================================================
    
    PROCEDURE P_GRABA_AUT_VACACIONES( Pn_codigo_Empresa       in number, 
                                      Pn_Codigo_Usuario       in number, 
                                      Pn_Codigo_Solicitud     in number, 
                                      Pn_codigo_empleado      in number, 
                                      Pn_Dias_Solicita        in number, 
                                      Pv_Estado_Diligencia    in varchar2, 
                                      Pn_codigo_empleado_Reem in number, 
                                      Pv_Observaciones        in varchar2,
                                      c_autoriza_vacaciones   out ref_cursor,
                                      pv_error                out varchar);

    --====================================================
    --====================================================
    
    PROCEDURE P_ACTUALIZA_VACACIONES;
    
    ----------------------------------------
    PROCEDURE P_LISTA_TIPOS_PERMISOS(c_consulta out ref_cursor,
                                     pv_error out varchar);
    
    --====================================================
    --====================================================
    PROCEDURE P_SOLICITUD_PERMISOS( Pn_codigo_Empresa      in number, 
                                    Pn_Codigo_Usuario      in number,
                                    Pn_codigo_solicitud    in out number,
                                    Pn_codigo_empleado     in number, 
                                    Pn_codigo_Permiso      in number, 
                                    Pd_fecIni              in date,
                                    Pd_FecFin              in date,
                                    Pv_HoraIni             in varchar2,
                                    Pv_HoraFin             in varchar2,
                                    Pv_Observaciones       in varchar2,
                                    Pv_AdjuntaDocumento    in varchar2,
                                    Pv_Accion              in varchar,
                                    pv_error               out varchar);                                     

    --====================================================
    --====================================================

    PROCEDURE P_LISTA_PERMISOS( pv_filtro in varchar2, -- filtro es por nombre de empleado
                                c_consulta out ref_cursor,
                                pv_error out varchar);
    
    --====================================================
    --====================================================
    PROCEDURE P_LISTA_PERMISO_EMPLEADO(Pn_codigo_empresa  in number,
                                   Pn_codigo_empleado in number,
                                   c_consulta         out ref_cursor,
                                   pv_error           out varchar);
                                   
     --====================================================
    --====================================================
    
    PROCEDURE P_LISTA_PERMISOS_TODOS(Pn_codigo_empresa  in number,
                                     Pd_fecIni          in date,
                                     Pd_fecfin          in date,
                                     Pv_Sin_Documento   in varchar,
                                     Pv_TipoBusqueda    in varchar,
                                     c_consulta         out ref_cursor,
                                     pv_error           out varchar);
                                   
    --====================================================
    --====================================================
                               
    PROCEDURE P_DATOS_EMPLEADO_USUARIO( pn_codigo_usuario   in numeric,
                                        c_consulta          out ref_cursor,
                                        pv_error            out varchar);
                                
    --====================================================
    --====================================================

    PROCEDURE P_INSERTA_RUB_MANUAL_CON_CERO(Pn_codigo_empresa   IN number,
                                            Pn_tipo_rol         IN number,
                                            Pn_tipo_empleado    IN number,
                                            Pd_fecha_Ultimo_rol IN date,
                                            Pv_error            out varchar);                                    

    --====================================================
    --====================================================
    
    Procedure P_OFICINA_LABORA (Pn_Codigo_empresa in number,
                                c_empleados out ref_cursor,
                                c_sucursales out ref_cursor);

    --====================================================
    --====================================================
    
    Procedure P_EMPLEADOS (Pn_Codigo_Empresa in number,
                           c_busca_emp       out ref_cursor);

    --====================================================
    --====================================================
    
    PROCEDURE P_SOLICITUD_ENCARGO_FUNCIONES(Pn_codigo_Empresa      in number, 
                                            Pn_Codigo_Usuario      in number,
                                            Pn_codigo_solicitud    in out number,
                                            Pn_codigo_empleado     in number, 
                                            Pn_codigo_empleado_Enc in number, 
                                            Pd_fecIni              in date,
                                            Pd_FecFin              in date,
                                            Pv_Mot_Observaciones   in varchar2,
                                            Pv_Accion              in varchar,
                                            pv_error               out varchar);
                                            
    --====================================================
    --====================================================

    Procedure P_LISTA_ENCARGOS_FUNC (Pn_Codigo_Empresa in number,
                                     Pd_fecIni         in date,
                                     Pd_fecFin         in date,
                                     c_busca_emp       out ref_cursor);
    
    --====================================================
    --====================================================                                 
     Procedure P_LISTA_SOLOCITUDES_SOCIOS (pn_codigo_empleado in number,
                                         pv_error           out varchar2,
                                         c_solicitudes       out ref_cursor);
     --=============================================================================== 
      PROCEDURE P_GUARDA_TIPO_PERMISOS(pv_accion                       in varchar2,
                                       pv_nom_permiso_descripcion      in varchar2,
                                       pv_adjunta_documento            in varchar2,
                                       pn_nom_codigo_permiso           in out number,
                                       pv_error                        out varchar2);

      --=============================================================================== 

      Procedure P_LISTA_TIPO_PERMISOS (pv_tipo_busqueda     in varchar2,
                                   pv_filtro            in varchar2,
                                   pv_error             out varchar2,
                                   c_tipo_permisos      out ref_cursor);         

      --=============================================================================== 

      PROCEDURE P_ACREDITA_ROL (Pn_CodigoEmpresa    in number,
                            Pd_FechaRol         in date,
                            Pn_TipoRol          in number,
                            Pn_CodigoUsuario    in number,
                            Pv_CodigoError      out varchar2);

      --=============================================================================== 
                            
      PROCEDURE P_CONTABILIZA_ROL (Pn_CodigoEmpresa    in number,
                                   Pd_FechaRol         in date,
                                   Pn_TipoRol          in number,
                                   Pn_CodigoUsuario    in number,
                                   Pv_CodigoError      out varchar2);

  --=============================================================================== 
  
  PROCEDURE P_CONTA_ROL_DISTRIBUCION (Pn_CodigoEmpresa    in number,
                                      Pd_FechaRol         in date,
                                      Pn_TipoRol          in number,
                                      Pn_CodigoUsuario    in number,
                                      Pv_CodigoError      out varchar2);
                                        
  --=============================================================================== 

  PROCEDURE P_CALCULO_LIQUIDACION(Pn_codigo_Empresa           in number, 
                                  Pn_codigo_empleado          in number, 
                                  Pn_Tipo_Liquidacion         in number, 
                                  C_CalculoLiquidacion        out ref_cursor);

  --=============================================================================== 
  
  PROCEDURE P_GRABA_LIQUIDACION(Pn_codigo_Empresa           in number, 
                                Pn_Codigo_Usuario           in number,
                                Pn_codigo_Liquidacion       in out number,
                                Pn_codigo_empleado          in number, 
                                Pn_Tipo_Liquidacion         in number, 
                                Pn_RemuneracionMensual      in number, 
                                Pn_DecimoTercerSueldo       in number, 
                                Pn_DecimoCuartoSueldo       in number, 
                                Pn_VacacionesNoGozadas      in number, 
                                Pn_OtrosIngresos            in number, 
                                Pn_Descuentos               in number, 
                                Pn_Bonificacion             in number, 
                                Pn_ValorDespidoIntempestivo in number, 
                                Pd_fecha_Liquidacion        in date,
                                Pv_Observaciones            in varchar2,
                                Pv_Accion                   in varchar2,
                                pv_error                    out varchar2);

  --=============================================================================== 

  PROCEDURE P_LISTAR_PERIODOS(pn_codigo_empresa IN NUMBER,
                              C_LISTARPERIODOS out ref_cursor);
                              
  --=============================================================================== 

  PROCEDURE P_CALCULO_UTILIDADES( Pn_codigo_Empresa in number, 
                                  Pn_Codigo_Usuario in number,
                                  pv_error          out varchar2);

  --=============================================================================== 
  
  PROCEDURE P_ACREDITA_CUENTAS_CERTIFICADOS( Pn_CodigoEmpresa    in number,
                                             Pd_FechaRol         in date,
                                             Pn_TipoRol          in number,
                                             Pn_CodigoUsuario    in number,
                                             Pv_CodigoError      out varchar2);

  --===============================================================================   

  PROCEDURE P_REPORTE_UTILIDADES(pn_codigo_empresa IN NUMBER,
                                 C_REPUTIL out ref_cursor); 
                                

  --============================================
  --============================================

  PROCEDURE P_CONTABILIZA_ROL_PROVISION (Pn_CodigoEmpresa    in number,
                               Pd_FechaRol         in date,
                               Pn_TipoRol          in number,
                               Pn_CodigoUsuario    in number,
                               Pv_CodigoError      out varchar2);
  --============================================
  --============================================
  
  PROCEDURE P_CONTA_ROL_DIST_PROVISION (Pn_CodigoEmpresa    in number,
                                      Pd_FechaRol         in date,
                                      Pn_TipoRol          in number,
                                      Pn_CodigoUsuario    in number,
                                      Pv_CodigoError      out varchar2);

  --============================================
  --============================================
  
  FUNCTION F_FONDOS_CESANTIA (Pn_codigo_empleado in number) return number;

  --============================================
  --============================================

  FUNCTION F_FONDOS_CESANTIA_EGR (Pn_codigo_empleado in number) return number;

  --============================================
  --============================================

  FUNCTION F_FONDOS_CESANTIA_res (Pn_codigo_empleado in number) return number;

  --============================================
  --============================================

  FUNCTION F_FONDOS_CESANTIA_EGR_res (Pn_codigo_empleado in number) return number;

  --============================================
  --============================================
  
  FUNCTION F_SUELDO_EMPLEADO (Pn_codigo_empleado in number) return number; 

  --============================================
  --============================================
  
  FUNCTION F_DIAS_TRABAJADOS (Pn_codigo_empleado in number,
                              Pd_FechaFinalRol in date) return number;
                              
  --============================================
  --============================================
  
  FUNCTION F_FONDOS_RESERVA (Pn_codigo_empleado in number) return number;

  --============================================
  --============================================

  FUNCTION F_RETRIBUCION_FONDO_CESANTIA (Pn_codigo_empleado in number) return number;
  --============================================
  --============================================
    
  PROCEDURE P_DECLARACION_EMPLEADOS     ( Pn_codigo_Empresa  in number, 
                                          Pn_cedula_empleado in varchar2, 
                                          c_consulta         out ref_cursor,
                                          pv_error           out varchar);  
                                          
  --=============================================================================== 
  PROCEDURE P_VERIFICA_ACTIVOS_BIENES_CTRL(pn_codigo_empleado   in number,
                                           c_datos              out ref_cursor,                                 
                                           pv_error             out varchar2);
                                           

  --=============================================================================== 
    
  PROCEDURE P_LST_ENTRADA_SALIDA_EMP (pn_codigo_emplado number,
                                      c_consulta        out ref_cursor);

  ------------------------------------------------------------------------------------
  Procedure P_ACTUALIZA_FECHA_SALIDA_EMP( pn_codigo_empleado       in number,
                                          pv_fecha_salida          in varchar,
                                          pv_motivo_salida         in varchar,
                                          pv_solicitud             in varchar,
                                          pn_codigo_usuario        in number,
                                          pn_codigo_sucursal       in number,
                                          pv_mensaje               out varchar,
                                          pv_error                 out varchar);   

  --===============================================================================                                         
  PROCEDURE P_HORAS_LIBRES_CUMPLEANIOS(pv_mensaje out varchar,
                                       pv_error out varchar);
                                       
  --====================================================
  --====================================================
  PROCEDURE P_LISTA_TIPO_EST_SUP(C_TIP_EST_SUP     out ref_cursor,
                                 pv_error          out varchar2);

  --====================================================
  --====================================================
  PROCEDURE P_GUARDA_CAPACITACIONES(pv_accion                in varchar2,
                                    pn_id_capacitacion       in number,
                                    pn_codigo_empleado       in number,
                                    pv_institucion           in varchar2,
                                    pv_tema_capacitacion     in varchar2,
                                    pn_numero_horas          in number,
                                    pd_fecha_inicio          in date,
                                    pd_fecha_fin             in date,
                                    pv_observaciones         in varchar2,
                                    pn_num_registro          in number,
                                    pn_codigo_empresa        in number,
                                    pn_codigo_agencia        in number,
                                    pn_codigo_sucursal       in number,
                                    pn_codigo_usuario        in number,
                                    pv_nombre_maquina        in varchar2,
                                    pv_error                 out varchar2);

  --====================================================
  --====================================================
  PROCEDURE P_LISTA_CAPACITACIONES(pn_codigo_empleado   in number,
                                   C_CAPACITACIONES     out ref_cursor,
                                   pv_error             out varchar2);

  --====================================================
  --====================================================
  Procedure P_ACTUALIZA_FECHA_FIN_ENCARGO (pn_codigo_empleado number,
                                           pn_empresa number,
                                           pd_fecha_fin_encargo date,
                                           pv_error out varchar);
  
  FUNCTION F_BONIFICACION_EDUCACION (Pn_codigo_empleado in number) return number; 
  
  FUNCTION F_BONIFICACION_ANTIGUEDAD (Pn_codigo_empleado in number) return number;
  
  FUNCTION F_BONIFICACION_RESPONSABILIDAD (Pn_codigo_empleado in number) return number;
  
  FUNCTION F_MOVIMIENTOS_ENCARGOS (Pn_codigo_empleado in number) return number;
                                                   
  FUNCTION F_HORAS_EXTRAS (Pn_codigo_empleado in number) return number;
  
  FUNCTION F_HORAS_SUPLEMENTARIAS (Pn_codigo_empleado in number) return number;
  
  FUNCTION F_HORAS_NOCTURNAS (Pn_codigo_empleado in number) return number;
  
  FUNCTION F_AMONESTACIONES (Pn_codigo_empleado in number) return number;
  
  FUNCTION F_CALCULAR_PERMISO_ENF_MAT (Pn_codigo_empleado in number) RETURN NUMBER;
  
  PROCEDURE P_LISTA_HORAS_INGRESADAS_X_LIDER (pn_codigo_empresa   number,
                                                  Pn_Codigo_Emp_Lider number,                  
                                                  C_HORAS_INGRESO     out ref_cursor);
                                                  
  PROCEDURE  P_ELIMINAR_HORAS_INGRESADAS_X_LIDER(pn_numero_solicitud number,
                                                   pn_codigo_usuario number,
                                                   pn_codigo_empresa number,
                                                   pn_codigo_empleado_lider number,
                                                   pn_codigo_empleado number, 
                                                   pv_error out varchar); 
  
  Procedure P_BUSCA_EMPLEADOS_JEFE_INMEDIATO (
                          pv_filtro varchar,
                          pv_tipo_busqueda varchar,
                          pn_codigo_jefe_inmediato number,
                          c_errores out ref_cursor,
                          c_busca_emp out ref_cursor);
                                                  
END PK_NOMINAS;
/
create or replace package body PK_NOMINAS is

  procedure P_CARGAR_EMPLEADOS(pn_empresa             number,
                               pn_codigo_empleado     number,
                               c_cargar_empleados     out ref_cursor,
                               c_rubros_empl_especial out ref_cursor,
                               c_vinculados           out ref_cursor,
                               c_cargos               out ref_cursor,
                               c_Encargos             out ref_cursor,
                               c_Act_Sectorial_Iess   out ref_cursor)
    as
    begin
  
     Open C_CARGAR_EMPLEADOS for
        /*select ne.*,
        case when length(ne.lugnaci)>0 then
            (SELECT(SELECT descripcion from sifv_pais  where  LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = substr(TO_CHAR(ne.lugnaci),1,2)) || '-' || 
            (SELECT DESCRIPCION from sifv_provincia where  LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = substr(TO_CHAR(ne.lugnaci),3,2) 
                                                    and LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = substr(TO_CHAR(ne.lugnaci),1,2)) || '-' ||
            (SELECT DESCRIPCION from sifv_ciudades where LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = substr(TO_CHAR(ne.lugnaci),1,2) and 
            LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = substr(TO_CHAR(ne.lugnaci),3,2) AND LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0') = substr(TO_CHAR(ne.lugnaci),3,2)) || '-' || 
            DESCRIPCION as DESCRIP_LUG_NACI from sifv_parroquias 
                      WHERE LPAD(TO_CHAR(CODIGO_PAIS),2,'0') || 
                                  LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') || 
                                  LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0')|| 
                                  LPAD(TO_CHAR(CODIGO_PARROQUIA),2,'0') 
                  LIKE trim(TO_CHAR(ne.lugnaci))||'%')
          end DESCRIP_LUG_NACI,
          
         case when length(ne.lugar_dir)>0 then
            (SELECT(SELECT descripcion from sifv_pais  where  LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = substr(TO_CHAR(ne.lugar_dir),1,2)) || '-' || 
            (SELECT DESCRIPCION from sifv_provincia where  LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = substr(TO_CHAR(ne.lugar_dir),3,2)
                                                    and LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = substr(TO_CHAR(ne.lugar_dir),1,2)) || '-' ||
            (SELECT DESCRIPCION from sifv_ciudades where LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = substr(TO_CHAR(ne.lugar_dir),1,2) and 
            LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = substr(TO_CHAR(ne.lugar_dir),3,2) AND LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0') = substr(TO_CHAR(ne.lugar_dir),3,2)) || '-' || 
            DESCRIPCION as DESCRIP_LUGAR_DIR from sifv_parroquias 
                      WHERE LPAD(TO_CHAR(CODIGO_PAIS),2,'0') || 
                                  LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') || 
                                  LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0')|| 
                                  LPAD(TO_CHAR(CODIGO_PARROQUIA),2,'0') 
                  LIKE trim(TO_CHAR(ne.lugar_dir))||'%')
          end DESCRIP_LUGAR_DIR,
           
          case when length(ne.mcli_lugnaci_cony)>0 then
              (SELECT(SELECT descripcion from sifv_pais  where  LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = substr(TO_CHAR(ne.mcli_lugnaci_cony),1,2)) || '-' || 
              (SELECT DESCRIPCION from sifv_provincia where LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = substr(TO_CHAR(ne.mcli_lugnaci_cony),1,2) and LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = substr(TO_CHAR(ne.mcli_lugnaci_cony),3,2)) || '-' ||
              (SELECT DESCRIPCION from sifv_ciudades where LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = substr(TO_CHAR(ne.mcli_lugnaci_cony),1,2) and 
              LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = substr(TO_CHAR(ne.mcli_lugnaci_cony),3,2) AND LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0') = substr(TO_CHAR(ne.mcli_lugnaci_cony),3,2)) || '-' || 
              DESCRIPCION as DESCRIP_LUGAR_NACI_CONY 
              from sifv_parroquias 
              WHERE LPAD(TO_CHAR(CODIGO_PAIS),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0')|| 
                                    LPAD(TO_CHAR(CODIGO_PARROQUIA),2,'0') 
              LIKE trim(TO_CHAR(ne.mcli_lugnaci_cony))||'%'
              )
          end DESCRIP_LUGAR_NACI_CONY,
          
          (select descripcion from act_cargos
          where codigo_cargo=ne.codigo_cargo) descripcion_cargo,
          (select cargo_vinculado from act_cargos
          where codigo_cargo=ne.codigo_cargo) cargo_vinculado,
          
          (SELECT max(DESCRIPCION)
           FROM (select * from( 
            Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion, 
            lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(TO_CHAR(codigo_parroquia,'09')) codigo 
            from v_lugares a where  codigo_pais='1' 
            union all 
            Select  PAIS, TO_CHAR(codigo_pais)  codigo 
            from v_lugares a where  codigo_pais<> '1' 
            ))WHERE  codigo=ne.lugnaci)  PAIS,
          (SELECT max(PROVINCIA) FROM V_LUGARES a WHERE lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')
                            ||lpad(codigo_ciudad,2,'0')||TRIM(TO_CHAR(codigo_parroquia,'09'))= ne.lugnaci) PROVINCIA,
          (SELECT max(TRIM(DESCRIPCION))  FROM SOCIOS_LUGARES WHERE TRIM(CODIGO)=TRIM(SUBSTR(ne.lugnaci,1,6)))  CANTON,
          (SELECT max(TRIM(DESCRIPCION))  FROM SOCIOS_LUGARES WHERE TRIM(CODIGO)=TRIM(SUBSTR(ne.lugnaci,1,8)))  PARROQUIA,
          (SELECT max(TRIM(DESCRIPCION))  FROM SOCIOS_LUGARES WHERE TRIM(CODIGO)=TRIM(SUBSTR(ne.lugnaci,1,10))) COMUNIDAD,
          fecha_seleccion,fecha_reclutamiento,
        
        ( select descripcion from act_cargos
          where codigo_cargo = ne.codigo_cargo_jefeinm) as cargo_jefeinmediato,
          
        ( select emp.mcli_apellido_pat||' '||emp.mcli_apellido_mat||' '||emp.mcli_nombres 
          from nom_empleados emp 
          where emp.codigo_cargo = ne.codigo_cargo_jefeinm 
          and fecha_salida is null 
          and rownum=1) as nombre_jefeinmediado
          
        from nom_empleados ne
        where CODIGO_EMPRESA = pn_empresa and
        CODIGO_EMPLEADO = pn_codigo_empleado
        order by codigo_empleado;*/
        SELECT  ne.mcli_fecha_hora_sis,
                ne.codigo_usuario,
                ne.codigo_empresa,
                ne.codigo_sucursal,
                ne.codigo_agencia,
                ne.codigo_empleado,
                ne.codigo_referencia,
                ne.codigo_socio,
                ne.codigo_estado,
                ne.codigo_identificacion,
                ne.numero_identificacion,
                ne.mcli_apellido_pat,
                ne.mcli_apellido_mat,
                ne.mcli_nombres,
                ne.codigo_estado_civil,
                ne.genero,
                case when ne.codigo_profesion = 99 then 0
                  else ne.codigo_profesion end as codigo_profesion,
                ne.codigo_instruccion,
                ne.lugnaci,
                ne.nacionalidad,
                ne.fecnaci,
                ne.tipo_empleado,
                ne.dep_codigo,
                ne.codigo_cargo,
                ne.sueldo,
                ne.base_iess,
                ne.tipo_sangre,
                ne.fecha_ingreso,
                ne.fecha_salida,
                ne.motivo_salida,
                ne.aporta_iess,
                ne.porc_aporte_iess,
                ne.mcli_nucleo_familiar,
                ne.mcli_cargas_fami,
                ne.habilidades_especiales,
                ne.mcli_observac,
                ne.fecha_inicio_vive,
                ne.codigo_residencia,
                ne.tipo_tiempo,
                ne.tiempo_residencia,
                ne.lugar_dir,
                ne.calle_prin,
                ne.calle_secu,
                ne.numerocasa,
                ne.sector,
                ne.barrio,
                ne.referencia,
                ne.telefono_conv,
                ne.telefono_cel1,
                ne.telefono_cel2,
                ne.email,
                ne.mcli_lat,
                ne.mcli_long,
                ne.codigo_identif_cony,
                ne.numero_id_cony,
                ne.genero_cony,
                case when ne.codigo_profes_cony = 99 then 0
                     else ne.codigo_profes_cony end codigo_profes_cony,
                ne.codigo_ocup_cony,
                ne.codigo_instruc_cony,
                ne.mcli_lugnaci_cony,
                ne.mcli_fecnaci_cony,
                ne.mcli_nombres_cony,
                ne.mcli_apellidos_cony,
                ne.trabaja_cony,
                ne.fecha_ini_trab_cony,
                ne.fecha_fin_trab_cony,
                ne.lugar_trabajo_cony,
                ne.cargo_cony,
                ne.sep_bienes_cony,
                ne.liquida_soc_conyu,
                ne.ingresos_conyuge,
                ne.tipo_discapacidad,
                ne.nro_carnet_conadis,
                ne.tipo_propiedad_vive,
                ne.anios_antiguedad,
                ne.codigo_marcacion_reloj,
                ne.cuen_numero_cuenta,
                ne.codigo_sucursal_labora,
                ne.codigo_cargo_jefeinm,
                ne.hab_especial_sustituto,
                ne.hab_especial_discapacidad,
                ne.porcentaje_discapacidad,
                ne.id_sustituto,
                ne.nombre_sustituto,
                ne.fecha_seleccion,
                ne.fecha_reclutamiento,
                case when length(ne.lugnaci)>0 then 
                      ( select descripcion
                        from (select * 
                              from ( select pais||' - '||provincia||' - '||ciudad ||' - '||parroquia descripcion,
                                            --codigo_pais||codigo_provincia||codigo_ciudad||to_char(codigo_parroquia) codigo
                                            LPAD(codigo_pais,2,0)|| LPAD(codigo_provincia,2,0)||LPAD(codigo_ciudad,2,0)||LPAD(codigo_parroquia,2,0) codigo
                                     from VIMACOOP.vista_lugares a 
                                     where  codigo_pais='1'
                                     union all
                                     select pais, to_char(codigo_pais) codigo
                                     from VIMACOOP.vista_lugares a where codigo_pais <> '1'
                                   )
                             )
                        where codigo = ne.lugnaci
                        and rownum   = 1
                      )
                end as descrip_lug_naci,
                          
                case when length(ne.lugar_dir)>0 then 
                      ( select descripcion
                        from (select * 
                              from ( select pais||' - '||provincia||' - '||ciudad ||' - '||parroquia descripcion,
                                            codigo_pais||codigo_provincia||codigo_ciudad||to_char(codigo_parroquia) codigo
                                     from VIMACOOP.vista_lugares a 
                                     where  codigo_pais='1'
                                     union all
                                     select pais, to_char(codigo_pais) codigo
                                     from VIMACOOP.vista_lugares a where codigo_pais <> '1'
                                   )
                             )
                        where codigo = trim(to_char(ne.lugar_dir))
                        and rownum   = 1
                      )
                end as descrip_lugar_dir,
                           
                case when length(ne.mcli_lugnaci_cony)>0 then 
                      ( select descripcion
                        from ( select * 
                               from ( select pais||' - '||provincia||' - '||ciudad ||' - '||parroquia descripcion,
                                             codigo_pais||codigo_provincia||codigo_ciudad||to_char(codigo_parroquia) codigo
                                      from VIMACOOP.vista_lugares a 
                                      where  codigo_pais='1'
                                      union all
                                      select pais, to_char(codigo_pais) codigo
                                      from VIMACOOP.vista_lugares a where codigo_pais <> '1'
                                    )
                             )
                        where codigo = trim(to_char(ne.mcli_lugnaci_cony))
                        and rownum   = 1
                      )
                end as descrip_lugar_naci_cony,
                          
              ( select descripcion 
                from act_cargos
                where codigo_cargo = ne.codigo_cargo
              ) as descripcion_cargo,
              
              ( select cargo_vinculado 
                from act_cargos
                where codigo_cargo = ne.codigo_cargo
              ) as cargo_vinculado,
              
              (select decode(tipo_cargo,'F','Empleado','A','Administrador') from act_cargos
              where codigo_cargo=ne.codigo_cargo) tipo_cargo,            
              ( select max(descripcion)
                from (select * 
                      from( select  pais||' - '||provincia||' - '||canton ||' - '||parroquia descripcion, 
                                    lpad(codigo_pais,2,'0')||
                                    lpad(codigo_provincia,2,'0')||
                                    lpad(codigo_ciudad,2,'0')||
                                    trim(to_char(codigo_parroquia,'09')) codigo 
                            from v_lugares a where codigo_pais='1' 
                            union all 
                            select  pais, to_char(codigo_pais)  codigo 
                            from v_lugares a 
                            where codigo_pais <> '1' 
                          ) 
                     )
                where codigo = ne.lugnaci
              ) as pais,
                
              ( select max(provincia) 
                from v_lugares a 
                where lpad(codigo_pais,2,'0')||
                      lpad(codigo_provincia,2,'0')||
                      lpad(codigo_ciudad,2,'0')||
                      trim(to_char(codigo_parroquia,'09'))= ne.lugnaci
              ) as provincia,
              
              ( select max(trim(descripcion))  from socios_lugares where trim(codigo)=trim(substr(ne.lugnaci,1,6)))  as canton,
              ( select max(trim(descripcion))  from socios_lugares where trim(codigo)=trim(substr(ne.lugnaci,1,8)))  as parroquia,
              ( select max(trim(descripcion))  from socios_lugares where trim(codigo)=trim(substr(ne.lugnaci,1,10))) as comunidad,
                
                fecha_seleccion,
                fecha_reclutamiento,
                        
              ( select descripcion from act_cargos
                where codigo_cargo = ne.codigo_cargo_jefeinm 
              ) as cargo_jefeinmediato,
                          
              ( select emp.mcli_apellido_pat||' '||emp.mcli_apellido_mat||' '||emp.mcli_nombres 
                from nom_empleados emp 
                where emp.codigo_cargo = ne.codigo_cargo_jefeinm 
                and fecha_salida is null 
                and rownum             = 1
              ) as nombre_jefeinmediado,
          
          Aplica_Bonificacion_Formacion,Tipo_Contrato_Empleado,
          Codigo_Actividad_Sectorial_Iess,(select descripcion from nom_actividades_sectoriales_iess where codigo=ne.codigo_actividad_sectorial_iess) desc_actsectorial,
          Bonificacion_Educacion_valor,Bonificacion_Responsabilidad_valor
                          
        FROM nom_empleados ne
        WHERE codigo_empresa = pn_empresa 
        AND  codigo_empleado = pn_codigo_empleado
        ORDER BY codigo_empleado;

        
     Open c_rubros_empl_especial for        
        select re.codigo_empresa,re.codigo_empleado,re.rub_codigo,
        (select rub_descripcion from nom_rubros where rub_codigo=re.rub_codigo and codigo_empresa=re.codigo_empresa) rub_descripcion,
        re.rub_tipo_pago,re.rub_formula
        from nom_empl_rubros_especial re
        where codigo_empleado=pn_codigo_empleado
        and codigo_empresa=pn_empresa
        order by rub_codigo;

      OPEN c_vinculados FOR 
        select cf.ced_familiar_empl identificacion_vinculado,cf.nom_familiar_empl nombres_vinculado
        from CRED_FAMILIA_EMPLEADOS cf,
        nom_empleados s
        where cf.codigo_socio = s.codigo_socio
        and cf.codigo_empresa = s.codigo_empresa
        and s.codigo_empleado = pn_codigo_empleado
        and cf.codigo_empresa = pn_empresa;   

      OPEN c_Cargos FOR 
        select fecha_ini_cargo_nuevo,fecha_fin_cargo_nuevo,codigo_cargo_nuevo,
              (select cargo_vinculado from act_cargos
                where codigo_cargo=nom_empl_mov_personal_cargos.codigo_cargo_nuevo) cargo_vinculado,
               codigo_sucursal_nuevo, grupo_trabajo, nivel_jerarquico 
        from nom_empl_mov_personal_cargos
        where codigo_empleado = pn_codigo_empleado
        and secuencia=(select max(secuencia) from nom_empl_mov_personal_cargos where codigo_empleado = pn_codigo_empleado)
        and codigo_empresa = pn_empresa;

      OPEN c_Encargos FOR 
        select fecha_ini_encargo,fecha_fin_encargo,codigo_cargo,codigo_empleado_reemplaza,
               (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres from nom_empleados 
               where codigo_empleado = nom_empl_mov_personal_encargos.codigo_empleado_reemplaza) nombres_empl_reemplaza,
               codigo_sucursal_nue
        from nom_empl_mov_personal_encargos
        where codigo_empleado = pn_codigo_empleado
        and secuencia=(select max(secuencia) from nom_empl_mov_personal_encargos where codigo_empleado = pn_codigo_empleado)
        and codigo_empresa = pn_empresa;
       
      OPEN c_Act_Sectorial_Iess FOR 
        select codigo, descripcion 
        from nom_actividades_sectoriales_iess 
        order by codigo;  
  end;

  -----------------------------------------------------------------------------------------------------
  
  Procedure P_SCL_CODIGO_EMPLEADO(pn_empresa NUMBER,
                                  pn_cod_empleado out NUMBER,
                                  pv_error out varchar)
                                  
    as
    Ln_contar_empleados NUMBER(4);
    begin
      select count(codigo_empleado) 
      into Ln_contar_empleados
      from nom_empleados where CODIGO_EMPRESA=pn_empresa;
      
      if nvl(Ln_contar_empleados, 0) = 0 then
          select cast(count(codigo_empleado)+1 as int) 
            into pn_cod_empleado
            FROM NOM_EMPLEADOS
            WHERE CODIGO_EMPRESA=pn_empresa;
      ELSE
         SELECT NVL(MAX(CODIGO_EMPLEADO),0) + 1 
            into pn_cod_empleado
            FROM NOM_EMPLEADOS
            WHERE CODIGO_EMPRESA=pn_empresa;
      end if; 
      Exception when others then
            pv_error:='ERROR al obtener el codigo del empleado ' || sqlerrm;
    end;
    
    -----------------------------------------------------------------------------------------------------
    
    Procedure P_PROFESIONES (pn_codigo_empresa NUMBER,
                             c_profesiones out ref_cursor)
      as 
      BEGIN
        OPEN c_profesiones FOR
          /*select codigo_profesion,descripcion 
            from socios_profesiones 
            WHERE codigo_empresa=pn_codigo_empresa
            ORDER BY codigo_profesion;*/
            SELECT p.codigo_profesion, 
                   p.nombre as descripcion 
            FROM VIMACOOP.sifv_profesiones p
            ORDER BY codigo_profesion; 
      END;
      
    -----------------------------------------------------------------------------------------------------
          
    Procedure P_LST_TABLAS_COMUNES(parametro NUMBER,
                                   c_consulta out ref_cursor)
      as
      BEGIN
        if Parametro = 0 then
          OPEN C_CONSULTA for
              SELECT distinct codigo_tabla, descripcion_tabla FROM nom_tablas_comunes           
                order by codigo_tabla;
        end if;
               
        if Parametro != 0 then
          OPEN C_CONSULTA for
              SELECT * FROM NOM_TABLAS_COMUNES
                where codigo_tabla = Parametro
                order by codigo_campo;
        end if;
      END;
    -----------------------------------------------------------------------------------------------------      
      Procedure F_FAC_CLIENTES_LST_NIV_INSTRUC(C_INSTRUCCION out ref_cursor)
      as
      BEGIN
        OPEN C_INSTRUCCION FOR
          /*SELECT * FROM socios_instrucciones ORDER BY codigo_instruccion;*/
            SELECT codigo_nivel_instruccion as codigo_instruccion, 
                   nombre                   as descripcion,
                   codigo_alterno
            FROM VIMACOOP.Sifv_Niveles_Instruccion 
            ORDER BY codigo_nivel_instruccion;          
      END;
    -----------------------------------------------------------------------------------------------------             
      Procedure P_LST_HIST_LABORAL (pn_codigo_empleado NUMBER,
                                    pn_codigo_empresa NUMBER,
                                    c_consulta out ref_cursor)
      as                                                                        
      BEGIN
          OPEN c_consulta FOR 
            select rl.*
                    ,(select descripcion from(
                Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
                lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
                from v_lugares a where  codigo_pais='1'--ecuador
                union all
                Select  PAIS, TO_CHAR(codigo_pais)  codigo 
                from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
                ) where codigo = rl.lugar_empresa
                and rownum=1)DESCRIP_LUGAR_EMPRESA,
                (select f_calcula_edad_socio(rl.fecha_ingreso,rl.fecha_salida) from dual) tiempo_laboral
              from nom_empl_ref_laboral rl
              where codigo_empleado = pn_codigo_empleado AND
              codigo_empresa= pn_codigo_empresa;
      END;
    -----------------------------------------------------------------------------------------------------
      Procedure P_LST_REF_PESONAL (pn_codigo_empleado NUMBER,
                                   pn_codigo_empresa NUMBER,
                                   c_consulta out ref_cursor)
      as
      BEGIN
          OPEN c_consulta FOR 
            /*select rp.*,
              
              (SELECT(SELECT max(descripcion) from sifv_pais  where  LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(rp.lugar_trabajo),1,2)) || '-' || 
             (SELECT max(DESCRIPCION) from sifv_provincia where  LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(rp.lugar_trabajo),3,2)) || '-' ||
             (SELECT max(DESCRIPCION) from sifv_ciudades where LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(rp.lugar_trabajo),1,2) and 
              LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(rp.lugar_trabajo),3,2) AND LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0') = SUBSTR(TO_CHAR(rp.lugar_trabajo),3,2)) || '-' || 
              DESCRIPCION as DESCRIP_LUGAR_TRABAJO from sifv_parroquias 
                        WHERE LPAD(TO_CHAR(CODIGO_PAIS),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0')|| 
                                    LPAD(TO_CHAR(CODIGO_PARROQUIA),2,'0') 
                    LIKE trim(TO_CHAR(rp.lugar_trabajo))||'%') DESCRIP_LUGAR_TRABAJO,
             (select descripcion from socios_parentesco
               where codigo_parentesco = rp.codigo_parentesco and rownum=1) descrip_parentesco

              from nom_empl_ref_personal rp
              where codigo_empleado = pn_codigo_empleado
              and codigo_empresa = pn_codigo_empresa;*/
          SELECT  rp.*,
                ( select descripcion
                  from (select * 
                        from ( select pais||' - '||provincia||' - '||ciudad ||' - '||parroquia descripcion,
                                      codigo_pais||codigo_provincia||codigo_ciudad||to_char(codigo_parroquia) codigo
                               from VIMACOOP.vista_lugares a 
                               where  codigo_pais='1'
                               union all
                               select pais, to_char(codigo_pais) codigo
                               from VIMACOOP.vista_lugares a where codigo_pais <> '1'
                             )
                       )
                  where codigo = trim(to_char(rp.lugar_trabajo))
                  and rownum   = 1
                ) as descrip_lugar_trabajo,
                
                ( select nombre 
                  from VIMACOOP.Sifv_Parentescos 
                  where codigo_parentesco = rp.codigo_parentesco and rownum = 1
                ) as descrip_parentesco

          FROM nom_empl_ref_personal rp  
          WHERE codigo_empleado = pn_codigo_empleado
          AND   codigo_empresa  = pn_codigo_empresa;
      END;
      
    -----------------------------------------------------------------------------------------------------      
      PROCEDURE P_LST_SOC_PARENTESCO (pn_codigo_empresa NUMBER,
                                      C_CONSULTA OUT REF_CURSOR)
      AS
      begin
        Open C_CONSULTA for
                /*select * from SOCIOS_PARENTESCO
                where CODIGO_EMPRESA = PN_CODIGO_EMPRESA;*/
                SELECT '1' as codigo_empresa, codigo_parentesco, nombre as descripcion, orden  
                FROM VIMACOOP.sifv_parentescos;                   
      end;
    -----------------------------------------------------------------------------------------------------              
      PROCEDURE P_LST_DATOS_HIJOS (pn_codigo_empleado NUMBER,
                                   pn_codigo_empresa NUMBER,
                                   C_CONSULTA out ref_cursor)
      as                                 
      begin
        Open C_CONSULTA for
                /*select eh.*\*,
                
                (SELECT(SELECT descripcion from sifv_pais  where  LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(eh.lugar_nacimiento),1,2)) || '-' || 
              (SELECT DESCRIPCION from sifv_provincia where  LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(eh.lugar_nacimiento),3,2)) || '-' ||
              (SELECT DESCRIPCION from sifv_ciudades where LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(eh.lugar_nacimiento),1,2) and 
              LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(eh.lugar_nacimiento),3,2) AND LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0') = SUBSTR(TO_CHAR(eh.lugar_nacimiento),3,2)) || '-' || 
              DESCRIPCION as DESCRIP_LUGAR_NACIMIENTO from sifv_parroquias 
                        WHERE LPAD(TO_CHAR(CODIGO_PAIS),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0')|| 
                                    LPAD(TO_CHAR(CODIGO_PARROQUIA),2,'0') 
                    LIKE trim(TO_CHAR(eh.lugar_nacimiento))||'%')*\
                 ,(select descripcion from(
                Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
                lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
                from v_lugares a where  codigo_pais='1'--ecuador
                union all
                Select  PAIS, TO_CHAR(codigo_pais)  codigo 
                from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
                ) where codigo = eh.lugar_nacimiento
                and rownum=1) DESCRIP_LUGAR_NACIMIENTO
                from nom_empl_hijos eh
                where CODIGO_EMPRESA = PN_CODIGO_EMPRESA
                AND CODIGO_EMPLEADO = PN_CODIGO_EMPLEADO;*/
                
                SELECT  eh.*,
                       ( select descripcion
                         from (select * 
                               from ( select pais||' - '||provincia||' - '||ciudad ||' - '||parroquia descripcion,
                                             codigo_pais||codigo_provincia||codigo_ciudad||to_char(codigo_parroquia) codigo
                                      from VIMACOOP.vista_lugares a 
                                      where  codigo_pais='1'
                                      union all
                                      select pais, to_char(codigo_pais) codigo
                                      from VIMACOOP.vista_lugares a where codigo_pais <> '1'
                                    )
                              )
                         where codigo = trim(to_char(eh.lugar_nacimiento))
                         and rownum   = 1
                       ) as descrip_lugar_nacimiento
                FROM nom_empl_hijos eh
                WHERE codigo_empresa = pn_codigo_empresa
                AND  codigo_empleado = pn_codigo_empleado;                  
      end;
    -----------------------------------------------------------------------------------------------------             
      PROCEDURE P_LST_BIEN_EFECTIVO(pn_codigo_empleado NUMBER,
                                    pn_codigo_empresa NUMBER,
                                    C_CONSULTA out ref_cursor)
      AS
      begin
        Open C_CONSULTA for
                /*select ae.*\*,
                
               (SELECT(SELECT descripcion from sifv_pais  where  LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(ae.lugar_tiene_efec),1,2)) || '-' || 
              (SELECT DESCRIPCION from sifv_provincia where  LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(ae.lugar_tiene_efec),3,2)) || '-' ||
              (SELECT DESCRIPCION from sifv_ciudades where LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(ae.lugar_tiene_efec),1,2) and 
              LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(ae.lugar_tiene_efec),3,2) AND LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0') = SUBSTR(TO_CHAR(ae.lugar_tiene_efec),3,2)) || '-' || 
              DESCRIPCION as DESCRIP_LUGAR from sifv_parroquias 
                        WHERE LPAD(TO_CHAR(CODIGO_PAIS),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0')|| 
                                    LPAD(TO_CHAR(CODIGO_PARROQUIA),2,'0') 
                    LIKE trim(TO_CHAR(ae.lugar_tiene_efec))||'%') DESCRIP_LUGAR*\
                ,(select descripcion from(
                Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
                lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
                from v_lugares a where  codigo_pais='1'--ecuador
                union all
                Select  PAIS, TO_CHAR(codigo_pais)  codigo 
                from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
                ) where codigo = ae.lugar_tiene_efec
                and rownum=1) DESCRIP_LUGAR
                from nom_empl_act_efectivo ae
                where CODIGO_EMPRESA = PN_CODIGO_EMPRESA
                AND CODIGO_EMPLEADO = PN_CODIGO_EMPLEADO;*/
                SELECT  ae.*,
                      ( select descripcion
                        from (select * 
                              from ( select pais||' - '||provincia||' - '||ciudad ||' - '||parroquia descripcion,
                                            codigo_pais||codigo_provincia||codigo_ciudad||to_char(codigo_parroquia) codigo
                                     from VIMACOOP.vista_lugares a 
                                     where  codigo_pais='1'
                                     union all
                                     select pais, to_char(codigo_pais) codigo
                                     from VIMACOOP.vista_lugares a where codigo_pais <> '1'
                                   )
                             )
                        where codigo = trim(to_char(ae.lugar_tiene_efec))
                        and rownum   = 1
                      ) as descrip_lugar
                FROM nom_empl_act_efectivo ae
                WHERE codigo_empresa = pn_codigo_empresa
                AND  codigo_empleado = pn_codigo_empleado;                
      end;
    -----------------------------------------------------------------------------------------------------
      PROCEDURE P_LST_PASIVOS (pn_codigo_empleado NUMBER,
                               pn_codigo_empresa NUMBER,
                               C_CONSULTA out ref_cursor)
      as                               
      begin
        Open C_CONSULTA for
                /*select ep.*\*,
                
                (SELECT(SELECT descripcion from sifv_pais  where  LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(ep.lugar_tiene_pasivo),1,2)) || '-' || 
              (SELECT DESCRIPCION from sifv_provincia where  LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(ep.lugar_tiene_pasivo),3,2)) || '-' ||
              (SELECT DESCRIPCION from sifv_ciudades where LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(ep.lugar_tiene_pasivo),1,2) and 
              LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(ep.lugar_tiene_pasivo),3,2) AND LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0') = SUBSTR(TO_CHAR(ep.lugar_tiene_pasivo),3,2)) || '-' || 
              DESCRIPCION as DESC_LUGAR_PASIVO from sifv_parroquias 
                        WHERE LPAD(TO_CHAR(CODIGO_PAIS),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') || 
                                    LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0')|| 
                                    LPAD(TO_CHAR(CODIGO_PARROQUIA),2,'0') 
                    LIKE trim(TO_CHAR(ep.lugar_tiene_pasivo))||'%')*\
                ,(select descripcion from(
                Select  PAIS||' - '||provincia||' - '||CANTON ||' - '||PARROQUIA descripcion,
                lpad(codigo_pais,2,'0')||lpad(codigo_provincia,2,'0')||lpad(codigo_ciudad,2,'0')||TRIM(lpad(codigo_parroquia,2,'0')) codigo
                from v_lugares a where  codigo_pais='1'--ecuador
                union all
                Select  PAIS, TO_CHAR(codigo_pais)  codigo 
                from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
                ) where codigo = ep.lugar_tiene_pasivo
                and rownum=1)DESC_LUGAR_PASIVO
                from nom_empl_pasivos ep
                where CODIGO_EMPRESA = PN_CODIGO_EMPRESA
                AND CODIGO_EMPLEADO = PN_CODIGO_EMPLEADO;*/
              SELECT  ep.*,
                   ( select descripcion
                     from (select * 
                           from ( select pais||' - '||provincia||' - '||ciudad ||' - '||parroquia descripcion,
                                         codigo_pais||codigo_provincia||codigo_ciudad||to_char(codigo_parroquia) codigo
                                  from VIMACOOP.vista_lugares a 
                                  where  codigo_pais='1'
                                  union all
                                  select pais, to_char(codigo_pais) codigo
                                  from VIMACOOP.vista_lugares a where codigo_pais <> '1'
                                )
                          )
                     where codigo = trim(to_char(ep.lugar_tiene_pasivo))
                     and rownum   = 1
                   ) as desc_lugar_pasivo
              FROM nom_empl_pasivos ep
              WHERE codigo_empresa = pn_codigo_empresa
              AND  codigo_empleado = pn_codigo_empleado;                 
                
      end;
    -----------------------------------------------------------------------------------------------------
      PROCEDURE P_LST_TARJETAS_CREDITO (pn_codigo_empleado NUMBER,
                                        pn_codigo_empresa NUMBER,
                                        C_CONSULTA out ref_cursor)
  
      AS
      begin
        Open C_CONSULTA for
                select * from nom_empl_tarjetas_credito
                where CODIGO_EMPRESA = PN_CODIGO_EMPRESA
                AND CODIGO_EMPLEADO = PN_CODIGO_EMPLEADO;
      end;
    -----------------------------------------------------------------------------------------------------      
      PROCEDURE P_LST_BIENES_INMUEBLES (pn_codigo_empleado NUMBER,
                                        pn_codigo_empresa NUMBER,
                                        C_CONSULTA out ref_cursor)
      AS
      begin
        Open C_CONSULTA for
        /* select bi.*,
   (SELECT(SELECT descripcion from sifv_pais  where  LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(bi.lugar_bien),1,2)) || '-' || 
          (SELECT DESCRIPCION from sifv_provincia where  
           LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(bi.lugar_bien),1,2) AND LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(bi.lugar_bien),3,2)) || '-' ||
          (SELECT DESCRIPCION from sifv_ciudades where LPAD(TO_CHAR(CODIGO_PAIS),2,'0') = SUBSTR(TO_CHAR(bi.lugar_bien),1,2) and 
          LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') = SUBSTR(TO_CHAR(bi.lugar_bien),3,2) AND LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0') = SUBSTR(TO_CHAR(bi.lugar_bien),3,2)) || '-' || 
          DESCRIPCION as DESCRIP_LUG_BIENES_INM from sifv_parroquias 
                    WHERE LPAD(TO_CHAR(CODIGO_PAIS),2,'0') || 
                                LPAD(TO_CHAR(CODIGO_PROVINCIA),2,'0') || 
                                LPAD(TO_CHAR(CODIGO_CIUDAD),2,'0')|| 
                                LPAD(TO_CHAR(CODIGO_PARROQUIA),2,'0') 
                LIKE trim(TO_CHAR(bi.lugar_bien))||'%') 
          
          from nom_empl_act_bien_inm bi
          where CODIGO_EMPRESA = PN_CODIGO_EMPRESA
          AND CODIGO_EMPLEADO = PN_CODIGO_EMPLEADO;*/
          SELECT  bi.*,
               ( select descripcion
                 from (select * 
                       from ( select pais||' - '||provincia||' - '||ciudad ||' - '||parroquia descripcion,
                                     codigo_pais||codigo_provincia||codigo_ciudad||to_char(codigo_parroquia) codigo
                              from VIMACOOP.vista_lugares a 
                              where  codigo_pais='1'
                              union all
                              select pais, to_char(codigo_pais) codigo
                              from VIMACOOP.vista_lugares a where codigo_pais <> '1'
                            )
                      )
                 where codigo = trim(to_char(bi.lugar_bien))
                 and rownum   = 1
               ) 
          FROM nom_empl_act_bien_inm bi
          WHERE codigo_empresa = pn_codigo_empresa
          AND  codigo_empleado = pn_codigo_empleado;           

      end;
    -----------------------------------------------------------------------------------------------------            
      PROCEDURE P_LST_BIENES_MUEBLES (pn_codigo_empleado number,
                                      pn_codigo_empresa number,
                                      C_CONSULTA out ref_cursor)
      AS
      begin
        Open C_CONSULTA for
          select * from nom_empl_act_bien_mueb
          where CODIGO_EMPRESA = PN_CODIGO_EMPRESA
          AND CODIGO_EMPLEADO = PN_CODIGO_EMPLEADO;
      end;
    -----------------------------------------------------------------------------------------------------            
       Procedure P_LST_EstudiosSup_Adicionales(pn_codigo_empleado number,
                                               pn_codigo_empresa number,
                                               pv_estudios varchar,
                                               C_CONSULTA out ref_cursor)
        as
        begin
          if PV_ESTUDIOS = 'Sup' then
                Open C_CONSULTA for
                  select es.fecha_hora_sis,
                         es.codigo_usuario,
                         es.codigo_empresa,
                         es.codigo_empleado,
                         es.id,
                         es.titulo,
                         es.institucion,
                         es.fecha_ini,
                         es.fecha_fin,
                         es.tipo,
                         es.reconocido_por,
                         es.numero_registro,
                         es.fecha_registro,
                         es.observaciones,
                         nvl(es.codigo_tipo_est_sup, 1) codigo_tipo_est_sup,
                  (select te.descripcion_tipo_est
                  from NOM_TIPOS_ESTUDIOS_SUPERIORES te
                  where te.codigo_tipo_est_sup = nvl(es.codigo_tipo_est_sup, 1)) descripcion_tipo_est
                  from nom_empl_estudios_superiores es
                  where es.CODIGO_EMPLEADO = PN_CODIGO_EMPLEADO 
                  and es.CODIGO_EMPRESA = PN_CODIGO_EMPRESA;
             End if;
             
             if PV_ESTUDIOS = 'Adi' then
                Open C_CONSULTA for
                  select * from nom_empl_estudios_adicionales
                  where CODIGO_EMPLEADO = PN_CODIGO_EMPLEADO 
                  and CODIGO_EMPRESA = PN_CODIGO_EMPRESA;
             End if;
        end;
    -----------------------------------------------------------------------------------------------------        
       PROCEDURE P_TIPOS_IDENTIFICA (c_tipos_identifica out ref_cursor)
       as
       BEGIN
          OPEN c_tipos_identifica FOR
            /*SELECT * FROM conf_tipos_iden_t4 order by codigo;*/
          SELECT abreviado as codigo, 
                 observaciones as descripcion
          FROM VIMACOOP.sifv_tipos_identificaciones
          ORDER BY 1;
       END;
    -----------------------------------------------------------------------------------------------------              
       Procedure P_ESTADO_CIVIL (c_estado_civil out ref_cursor)
       AS
       BEGIN
        OPEN c_estado_civil FOR
          SELECT 1 CODIGO, 'CASADO(A)' DESCRIPCION FROM DUAL UNION 
              (SELECT 2 CODIGO, 'SOLTERO(A)' DESCRIPCION FROM DUAL) UNION 
              (SELECT 3 CODIGO, 'DIVORCIADO(A)' DESCRIPCION FROM DUAL) UNION 
              (SELECT 4 CODIGO, 'VIUDO(A)' DESCRIPCION FROM DUAL) UNION 
              (SELECT 5 CODIGO, 'UNION LIBRE' DESCRIPCION FROM DUAL);
       END;
    -----------------------------------------------------------------------------------------------------              
       Procedure P_TIPO_TIEMPO (c_tipo_tiempo out ref_cursor)
       AS
       BEGIN
          OPEN c_tipo_tiempo FOR
            select 'D' codigo,'Dia(s)' descripcion from dual union
                (select 'M' codigo,'Mes(es)' descripcion from dual) union
                (select 'A' codigo,'A?o(s)' descripcion from dual) union
                (select 'N' codigo,'No reportado' descripcion from dual);
       END;
    ----------------------------------------------------------------------------------------------------- 
       Procedure P_LST_TIPO_EMPLEADO (c_consulta out ref_cursor)
       AS 
       BEGIN
        
          OPEN c_consulta FOR 
            SELECT * FROM nom_tipo_empleados
              ORDER BY tipo_empleado; 
       END;
    -----------------------------------------------------------------------------------------------------       
       Procedure P_LST_DEPARTAMENTOS(pn_empresa number,
                                     C_LST_DEP out ref_cursor)
       AS
       begin
        Open C_LST_DEP for
              select * from act_departamentos where
                   codigo_empresa = pn_empresa
                   order by DEP_CODIGO;
       end;
    -----------------------------------------------------------------------------------------------------       
       PROCEDURE P_LISTA_CUENTAS_AHORRO_EMPL(Pn_Codigo_empresa    in number,
                                             Pn_codigo_Socio      in number,
                                             C_LST_CTAS           out ref_cursor,
                                             Pv_error             out varchar2)
       IS
       BEGIN 
         OPEN C_LST_CTAS for 
            SELECT CODIGO_SOCIO,CUEN_NUMERO_CUENTA 
            FROM Capta_Cuentas_Socios
            WHERE CODIGO_SOCIO=Pn_codigo_Socio
            AND CODIGO_PRODUCTO=1
            AND CODIGO_ESTADO=1
            AND CODIGO_EMPRESA=Pn_Codigo_empresa;
            Pv_error:=null;
         
       END;                                               


    -----------------------------------------------------------------------------------------------------       
    
   Procedure P_MANT_EMPLEADOS ( pv_accion varchar,
                          pd_mcli_fecha_hora_sis date,
                          pn_codigo_usuario number,
                          pn_codigo_empresa number,
                          pn_codigo_sucursal number,
                          pn_codigo_agencia number,
                          pn_codigo_empleado number,
                          pv_codigo_referencia varchar,
                          pn_codigo_socio number,
                          pn_codigo_estado number,
                          pv_codigo_identificacion varchar,
                          pv_numero_identificacion varchar,
                          pv_mcli_apellido_pat varchar,
                          pv_mcli_apellido_mat varchar,
                          pv_mcli_nombres varchar,
                          pn_codigo_estado_civil number,
                          pv_genero varchar,
                          pn_codigo_profesion number,
                          pn_codigo_instruccion number,
                          pv_lugnaci varchar,
                          pv_nacionalidad varchar,
                          pd_fecnaci date,
                          pn_tipo_empleado number,
                          pv_dep_codigo varchar,
                          pn_codigo_cargo number,
                          pn_sueldo number,
                          pn_base_iess number,
                          pv_tipo_sangre varchar,
                          pd_fecha_ingreso date,
                          pd_fecha_salida in out date,
                          pv_motivo_salida varchar,
                          pv_aporta_iess varchar,
                          pn_porc_aporte_iess number,
                          pn_mcli_nucleo_familiar number,
                          pn_mcli_cargas_fami number,
                          pv_habilidades_especiales varchar,
                          pv_hab_especial_Sustituto varchar,
                          pv_hab_especial_Discapacidad varchar,
                          pv_mcli_observac varchar,
                          pd_fecha_inicio_vive date,
                          pv_codigo_residencia varchar,
                          pv_tipo_tiempo varchar,
                          pn_tiempo_residencia number,
                          pv_lugar_dir varchar,
                          pv_calle_prin varchar,
                          pv_calle_secu varchar,
                          pv_numerocasa varchar,
                          pv_sector varchar,
                          pv_barrio varchar,
                          pv_referencia varchar,
                          pv_telefono_conv varchar,
                          pv_telefono_cel1 varchar,
                          pv_telefono_cel2 varchar,
                          pv_email varchar,
                          pv_mcli_lat varchar,
                          pv_mcli_long varchar,
                          pv_codigo_identif_cony varchar,
                          pv_numero_id_cony varchar,
                          pv_genero_cony varchar,
                          pn_codigo_profes_cony number,
                          pv_codigo_ocup_cony varchar,
                          pn_codigo_instruc_cony number,
                          pv_mcli_lugnaci_cony varchar,
                          pd_mcli_fecnaci_cony date,
                          pv_mcli_nombres_cony varchar,
                          pv_mcli_apellidos_cony varchar,
                          pv_trabaja_cony varchar,
                          pd_fecha_ini_trab_cony date,
                          pd_fecha_fin_trab_cony date,
                          pv_lugar_trabajo_cony varchar,
                          pv_cargo_cony varchar,
                          pv_sep_bienes_cony varchar,
                          pv_liquida_soc_conyu varchar,
                          pn_ingresos_conyuge number,
                          pv_tipo_discapacidad varchar,
                          pn_Porcentaje_Discapacidad number,
                          pv_Nombre_Sustituto varchar,
                          pv_Id_Sustituto varchar,
                          pv_nro_carnet_conadis varchar,
                          pn_tipo_propidad_vive number,
                          pv_mensaje out varchar,
                          Pv_CodigoMarcacionReloj varchar2,
                          Pn_Cuen_numero_Cuenta number,
                          Pn_Codigo_Sucursal_Labora number,
                          Pn_Codigo_Cargo_JefeInm number,
                          Pd_Fecha_Seleccion in out date,
                          Pd_Fecha_Reclutamiento in out date,
                          Pv_AplicaBoniFormacion in varchar2,
                          Pv_TipoContratoEmpleado in varchar2,
                          Pv_CodActSectorialIess in varchar2,
                          Pn_Val_Bonif_Educacion in number,
                          Pn_Val_Bonif_Responsabilidad in number,
                          pv_error out varchar)
                                    
    AS
      ln_existe       number;
      Lv_error        varchar2(1000):=null;
      Lv_Es_Vinculado varchar2(1):=null;
      lv_accion       varchar2(100):=null;
      ln_existe_cod_socio   number:=0;

    BEGIN

        IF pd_fecha_salida <> TO_DATE('01/01/1900','DD/MM/YYYY') THEN
          pv_error:='No puede realizar la actualizacion de informacion del empleado porque registra una de fecha salida..';
          return;
        end if;  
      
        IF pv_accion = 'GRABAR' THEN
             BEGIN
                SELECT NVL(COUNT(*),0)
                INTO ln_existe
                FROM  nom_empleados
                WHERE codigo_empleado = Pn_codigo_empleado
                AND   codigo_empresa = Pn_codigo_empresa;
                
             EXCEPTION
              WHEN others THEN
               pv_error:='PROCEDIMIENTO : p_mant_empleados<br> Error al Buscar el Registro: ' || sqlerrm;
               RETURN;
             END;
              IF ln_existe=0 THEN
                select count(*)
                into ln_existe_cod_socio 
                from nom_empleados
                where codigo_socio = Pn_codigo_socio;
                
                if ln_existe_cod_socio > 0 then
                  pv_error:='No se puede ingresar el empleado con el codigo de socio: ' || Pn_codigo_socio || ' debido a que ya se encuentra registrado.';
                  return;
                end if;
                
                     IF Pd_Fecha_Seleccion = TO_DATE('01/01/1900','DD/MM/YYYY') THEN
                       Pd_Fecha_Seleccion:=null;
                     end if;  
                     IF Pd_Fecha_Reclutamiento = TO_DATE('01/01/1900','DD/MM/YYYY') THEN
                       Pd_Fecha_Reclutamiento:=null;
                     end if;  

                     BEGIN---INGRESAMOS LA INFORMACION
                        INSERT INTO nom_empleados
                        VALUES (Pd_mcli_fecha_hora_sis,
                                  Pn_codigo_usuario,
                                  Pn_codigo_empresa,
                                  Pn_codigo_sucursal,
                                  Pn_codigo_agencia,
                                  (NVL((SELECT MAX(codigo_empleado) FROM nom_empleados
                                  WHERE codigo_empresa=Pn_codigo_empresa),0))+1,
                                  Pv_codigo_referencia,
                                  Pn_codigo_socio,
                                  Pn_codigo_estado,
                                  Pv_codigo_identificacion,
                                  Pv_numero_identificacion,
                                  Pv_mcli_apellido_pat,
                                  Pv_mcli_apellido_mat,
                                  Pv_mcli_nombres,
                                  Pn_codigo_estado_civil,
                                  Pv_genero,
                                  case when Pn_codigo_profesion = 0 then 99 ELSE Pn_codigo_profesion END,
                                  Pn_codigo_instruccion,
                                  Pv_lugnaci,
                                  Pv_nacionalidad,
                                  Pd_fecnaci,
                                  Pn_tipo_empleado,
                                  Pv_dep_codigo,
                                  Pn_codigo_cargo,
                                  Pn_sueldo,
                                  Pn_base_iess,
                                  Pv_tipo_sangre,
                                  Pd_fecha_ingreso,
                                  NULL,--Pd_fecha_salida,
                                  Pv_motivo_salida,
                                  Pv_aporta_iess,
                                  Pn_porc_aporte_iess,
                                  Pn_mcli_nucleo_familiar,
                                  Pn_mcli_cargas_fami,
                                  Pv_habilidades_especiales,
                                  Pv_mcli_observac,
                                  Pd_fecha_inicio_vive,
                                  Pv_codigo_residencia,
                                  Pv_tipo_tiempo,
                                  Pn_tiempo_residencia,
                                  Pv_lugar_dir,
                                  Pv_calle_prin,
                                  Pv_calle_secu,
                                  Pv_numerocasa,
                                  Pv_sector,
                                  Pv_barrio,
                                  Pv_referencia,
                                  Pv_telefono_conv,
                                  Pv_telefono_cel1,
                                  Pv_telefono_cel2,
                                  Pv_email,
                                  Pv_mcli_lat,
                                  Pv_mcli_long,
                                  Pv_codigo_identif_cony,
                                  Pv_numero_id_cony,
                                  Pv_genero_cony,
                                  CASE WHEN Pn_codigo_profes_cony = 0 THEN 99 ELSE Pn_codigo_profes_cony END,
                                  Pv_codigo_ocup_cony,
                                  Pn_codigo_instruc_cony,
                                  Pv_mcli_lugnaci_cony,
                                  Pd_mcli_fecnaci_cony,
                                  Pv_mcli_nombres_cony,
                                  Pv_mcli_apellidos_cony,
                                  Pv_trabaja_cony,
                                  Pd_fecha_ini_trab_cony,
                                  Pd_fecha_fin_trab_cony,
                                  Pv_lugar_trabajo_cony,
                                  Pv_cargo_cony,
                                  Pv_sep_bienes_cony,
                                  Pv_liquida_soc_conyu,
                                  Pn_ingresos_conyuge,
                                  Pv_tipo_discapacidad,
                                  Pv_nro_carnet_conadis,
                                  Pn_tipo_propidad_vive,
                                  0, --anios_antiguedad number,
                                  Pv_CodigoMarcacionReloj,
                                  Pn_Cuen_numero_Cuenta,
                                  Pn_Codigo_Sucursal_Labora,
                                  Pn_Codigo_Cargo_JefeInm,
                                  pv_hab_especial_Sustituto,
                                  pv_hab_especial_Discapacidad,
                                  pn_Porcentaje_Discapacidad,
                                  pv_Id_Sustituto,
                                  pv_Nombre_Sustituto,
                                  Pd_Fecha_Seleccion,
                                  Pd_Fecha_Reclutamiento,
                                  Pv_AplicaBoniFormacion,
                                  Pv_TipoContratoEmpleado,
                                  Pv_CodActSectorialIess,
                                  Pn_Val_Bonif_Educacion,
                                  Pn_Val_Bonif_Responsabilidad);
                                  
                                  insert into nom_control_vacaciones
                                  values (Pn_codigo_empresa, 
                                          Pn_codigo_empleado, 
                                          0, 
                                          0, 
                                          0, 
                                          0);
                                  
                         pv_mensaje := 'La Informacon se Ingreso Exitosamente...';
                     EXCEPTION
                        WHEN others THEN
                          pv_error:='PROCEDIMIENTO : p_mant_empleados<br> Error al INGRESAR la Informacion en la tabla --nom_empleados-- : ' || sqlerrm;
                          RETURN;
                     END;
                     

                ELSE
                  IF pd_fecha_salida = TO_DATE('01/01/1900','DD/MM/YYYY') THEN
                    pd_fecha_salida:=null;
                  end if;  

                  BEGIN
                        UPDATE nom_empleados
                        SET mcli_fecha_hora_sis = Pd_mcli_fecha_hora_sis,
                        codigo_usuario      = Pn_codigo_usuario,
                        codigo_empresa      = Pn_codigo_empresa,
                        codigo_sucursal     = Pn_codigo_sucursal,
                        codigo_agencia      = Pn_codigo_agencia,
                        codigo_referencia   = Pv_codigo_referencia,
                        codigo_socio        = Pn_codigo_socio,
                        codigo_estado       = Pn_codigo_estado,
                        codigo_identificacion = Pv_codigo_identificacion,
                        numero_identificacion = Pv_numero_identificacion,
                        mcli_apellido_pat     = Pv_mcli_apellido_pat,
                        mcli_apellido_mat     = Pv_mcli_apellido_mat,
                        mcli_nombres               = Pv_mcli_nombres,
                        codigo_estado_civil   = Pn_codigo_estado_civil,
                        genero                = Pv_genero,
                        codigo_profesion      = CASE WHEN Pn_codigo_profesion = 0 THEN 99 ELSE Pn_codigo_profesion END,
                        codigo_instruccion    = Pn_codigo_instruccion,
                        lugnaci               = Pv_lugnaci,
                        nacionalidad          = Pv_nacionalidad,
                        fecnaci               = Pd_fecnaci,
                        tipo_empleado         = Pn_tipo_empleado,
                        dep_codigo            = Pv_dep_codigo,
                        codigo_cargo          = Pn_codigo_cargo,
                        sueldo                = Pn_sueldo,
                        base_iess             = Pn_base_iess,
                        tipo_sangre           = Pv_tipo_sangre,
                        fecha_ingreso         = Pd_fecha_ingreso,
                        fecha_salida          = Pd_fecha_salida,
                        motivo_salida         = Pv_motivo_salida,
                        aporta_iess           = Pv_aporta_iess,
                        porc_aporte_iess      = Pn_porc_aporte_iess,
                        mcli_nucleo_familiar  = Pn_mcli_nucleo_familiar,
                        mcli_cargas_fami      = Pn_mcli_cargas_fami,
                        habilidades_especiales= Pv_habilidades_especiales,
                        mcli_observac         = Pv_mcli_observac,
                        fecha_inicio_vive     = Pd_fecha_inicio_vive,
                        codigo_residencia     = Pv_codigo_residencia,
                        tipo_tiempo           = Pv_tipo_tiempo,
                        tiempo_residencia     = Pn_tiempo_residencia,
                        lugar_dir             = Pv_lugar_dir,
                        calle_prin            = Pv_calle_prin,
                        calle_secu            = Pv_calle_secu,
                        numerocasa            = Pv_numerocasa,
                        sector                = Pv_sector,
                        barrio                = Pv_barrio,
                        referencia            = Pv_referencia,
                        telefono_conv         = Pv_telefono_conv,
                        telefono_cel1         = Pv_telefono_cel1,
                        telefono_cel2         = Pv_telefono_cel2,
                        email                 = Pv_email,
                        mcli_lat              = Pv_mcli_lat,
                        mcli_long             = Pv_mcli_long,
                        codigo_identif_cony   = Pv_codigo_identif_cony,
                        numero_id_cony        = Pv_numero_id_cony,
                        genero_cony           = Pv_genero_cony,
                        codigo_profes_cony    = CASE WHEN Pn_codigo_profes_cony = 0 THEN 99 ELSE Pn_codigo_profes_cony end,
                        codigo_ocup_cony      = Pv_codigo_ocup_cony,
                        codigo_instruc_cony   = Pn_codigo_instruc_cony,
                        mcli_lugnaci_cony     = Pv_mcli_lugnaci_cony,
                        mcli_fecnaci_cony     = Pd_mcli_fecnaci_cony,
                        mcli_nombres_cony     = Pv_mcli_nombres_cony,
                        mcli_apellidos_cony   = Pv_mcli_apellidos_cony,
                        trabaja_cony          = Pv_trabaja_cony,
                        fecha_ini_trab_cony   = Pd_fecha_ini_trab_cony,
                        fecha_fin_trab_cony   = Pd_fecha_fin_trab_cony,
                        lugar_trabajo_cony    = Pv_lugar_trabajo_cony,
                        cargo_cony            = Pv_cargo_cony,
                        sep_bienes_cony       = Pv_sep_bienes_cony,
                        liquida_soc_conyu     = Pv_liquida_soc_conyu,
                        ingresos_conyuge      = Pn_ingresos_conyuge,
                        anios_antiguedad      = 0, --anios_antiguedad number,
                        codigo_marcacion_Reloj= Pv_CodigoMarcacionReloj,
                        cuen_numero_cuenta    = Pn_Cuen_numero_Cuenta,
                        CODIGO_SUCURSAL_LABORA=Pn_Codigo_Sucursal_Labora,
                        CODIGO_CARGO_JEFEINM=Pn_Codigo_Cargo_JefeInm,
                        HAB_ESPECIAL_SUSTITUTO=pv_hab_especial_Sustituto,
                        HAB_ESPECIAL_DISCAPACIDAD=pv_hab_especial_Discapacidad,
                        PORCENTAJE_DISCAPACIDAD=pn_Porcentaje_Discapacidad,
                        ID_SUSTITUTO=pv_Id_Sustituto,
                        NOMBRE_SUSTITUTO=pv_Id_Sustituto,
                        fecha_seleccion = Pd_Fecha_Seleccion,
                        fecha_reclutamiento=Pd_Fecha_Reclutamiento,
                        Aplica_Bonificacion_Formacion=Pv_AplicaBoniFormacion,
                        Tipo_Contrato_Empleado=Pv_TipoContratoEmpleado,
                        Codigo_Actividad_Sectorial_Iess=Pv_CodActSectorialIess,
                        BONIFICACION_EDUCACION_VALOR=Pn_Val_Bonif_Educacion,
                        BONIFICACION_RESPONSABILIDAD_VALOR=Pn_Val_Bonif_Responsabilidad
                   WHERE codigo_empleado=Pn_codigo_empleado;
                        pv_mensaje := 'Registro Actualizado Satisfactoriamente...';
                    EXCEPTION
                    WHEN no_data_found THEN
                      pv_error:='PROCEDIMIENTO : p_mant_empleados<br> Error al ACTUALIZAR la Informacion en la tabla --nom_empleados-- : ' || sqlerrm;
                      RETURN;
                    END;
                END IF;
                --=======aqui


                begin 
                  select cargo_vinculado 
                  into Lv_Es_Vinculado
                  from act_cargos
                  where codigo_cargo=Pn_codigo_cargo;
                exception when no_data_found then
                  Pv_error:='PROCEDIMIENTO : P_MANT_CONCEJO_ADMINISTRACION <br>' || sqlerrm;
                  return;
                end;
                 
                if Lv_Es_Vinculado ='S' then
                  lv_accion:='GRABAR';
                else
                  lv_accion:='ELIMINAR';
                end if;
               
                PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( lv_accion,
                                                              pn_codigo_usuario,
                                                              pn_codigo_socio,
                                                              Pv_numero_identificacion,
                                                              pn_codigo_usuario,
                                                              1,--empleado
                                                              'S',
                                                              -1,
                                                              pv_error);
                  if pv_error is not null then
                    if trim(pv_error) = 'S' then
                      pv_error:=null;
                    else
                      return;
                    end if;  
                  end if;
                
        ELSE
             BEGIN
                DELETE from  nom_empleados
                WHERE codigo_empleado = Pn_codigo_empleado
                AND codigo_empresa   = Pn_codigo_empresa;
                pv_mensaje := 'La Informacion se Elimino Exitosamente...';
             EXCEPTION
              WHEN no_data_found THEN
                pv_error:='PROCEDIMIENTO : p_mant_empleados<br> Error al ELIMINAR la Informacion en la tabla --nom_empleados-- : ' || sqlerrm;
                RETURN;
             END;   
        END IF;
     
    EXCEPTION
    WHEN OTHERS THEN
      pv_error:='PROCEDIMIENTO : p_mant_empleados<br> Error general: ' || sqlerrm;
    END;   
      
  -----------------------------------------------------------------------------------------------------
    Procedure P_MANT_ESTUDIOS_GEN (
                      pv_accion varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empleado number,
                      pn_codigo_empresa number,
                      pv_primaria_nombre_inst varchar,
                      pv_primaria_lugar varchar,
                      pd_primaria_fecha_ini date,
                      pd_primaria_fecha_fin date,
                      pv_primaria_observac varchar,
                      pv_secundaria_nombre_inst varchar,
                      pv_secundaria_lugar varchar,
                      pd_secundaria_fecha_ini date,
                      pd_secundaria_fecha_fin date,
                      pv_secundaria_titulo varchar,
                      pv_secundaria_observac varchar,
                      pv_mensaje out varchar,
                      pv_error out varchar)
      AS
      begin
        Delete from nom_empl_estudios_gen
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
                             
              if PV_ACCION = 'GRABAR' then
                 insert into nom_empl_estudios_gen
                 Values(
                    sysdate,
                    PN_CODIGO_USUARIO,
                    PN_CODIGO_EMPRESA,
                    PN_CODIGO_EMPLEADO,
                    PV_PRIMARIA_NOMBRE_INST,
                    PV_PRIMARIA_LUGAR,
                    PD_PRIMARIA_FECHA_INI,
                    PD_PRIMARIA_FECHA_FIN,
                    PV_PRIMARIA_OBSERVAC,
                    PV_SECUNDARIA_NOMBRE_INST,
                    PV_SECUNDARIA_LUGAR,
                    PD_SECUNDARIA_FECHA_INI,
                    PD_SECUNDARIA_FECHA_FIN,
                    PV_SECUNDARIA_TITULO,
                    PV_SECUNDARIA_OBSERVAC
                 ); 
                 
                 PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...';                                
              end if;
              
              Exception when others then
                PV_ERROR:= 'PROCEDIMIENTO: P_MANT_ESTUDIOS_GEN<br>'|| sqlerrm;
      end;
    -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_ESTUDIOS_SUP (
                      saccion varchar,
                      ln_primera_vez varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empresa number,
                      pn_codigo_empleado number,
                      pn_id number,
                      pv_titulo varchar,
                      pv_institucion varchar,
                      pd_fecha_ini date,
                      pd_fecha_fin date,
                      pv_tipo varchar,
                      pv_reconocido_por varchar,
                      pv_numero_registro varchar,
                      pd_fecha_registro date,
                      pv_observaciones varchar,
                      pn_codigo_tipo_est_sup in number,
                      pv_mensaje out varchar,
                      pv_error out varchar)
      AS
        LD_FECHA_REGISTRO date;
      begin
        if sAccion != 'ELIMINAR' then
                  LD_FECHA_REGISTRO := PD_FECHA_REGISTRO;
                  If LD_FECHA_REGISTRO is null then
                    LD_FECHA_REGISTRO := sysdate;
                  End If;
                   
                  if Ln_primera_vez = 'S' then
                     Delete from nom_empl_estudios_superiores
                     where codigo_empleado = pn_codigo_empleado
                     and   codigo_empresa  = pn_codigo_empresa;
                  End if;             
                                     
                  insert into nom_empl_estudios_superiores
                  Values(
                     sysdate,
                     PN_CODIGO_USUARIO,
                     PN_CODIGO_EMPRESA,
                     PN_CODIGO_EMPLEADO,
                     PN_ID,
                     PV_TITULO,
                     PV_INSTITUCION,
                     PD_FECHA_INI,
                     PD_FECHA_FIN,
                     PV_TIPO,
                     PV_RECONOCIDO_POR,
                     PV_NUMERO_REGISTRO,
                     LD_FECHA_REGISTRO,
                     PV_OBSERVACIONES,
                     pn_codigo_tipo_est_sup -- NUMBER
                  ); 
                     
                     PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...';
              else
                     Delete from nom_empl_estudios_superiores
                     where codigo_empleado = pn_codigo_empleado
                     and   codigo_empresa  = pn_codigo_empresa;
                     
                     PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
              End if;                                        
              Exception when others then
                PV_ERROR:= 'PROCEDIMIENTO : P_MANT_ESTUDIOS_SUP <br>' || sqlerrm;
      end;
    -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_ESTUDIOS_ADI (
                      saccion varchar,
                      ln_primera_vez varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empresa number,
                      pn_codigo_empleado number,
                      pn_id number,
                      pn_codigo_estudio number,
                      pv_titulo varchar,
                      pv_institucion varchar,
                      pd_fecha_ini date,
                      pd_fecha_fin date,
                      pn_numero_horas number,
                      pv_tipo varchar,
                      pv_reconocido_por varchar,
                      pv_numero_registro varchar,
                      pd_fecha_registro date,
                      pv_observaciones varchar,
                      pn_puntos number,
                      pv_mensaje out varchar,
                      pv_error out varchar)
    AS
      LD_FECHA_REGISTRO DATE;
      LD_FECHA_INI DATE;
      LD_FECHA_FIN DATE;
    begin
      if sAccion != 'ELIMINAR' then
               LD_FECHA_REGISTRO := PD_FECHA_REGISTRO;
                LD_FECHA_INI := PD_FECHA_INI;
                LD_FECHA_FIN := PD_FECHA_FIN;
                
                If LD_FECHA_REGISTRO is null then
                   LD_FECHA_REGISTRO := sysdate;
                End If;
                
                If LD_FECHA_INI is null then
                   LD_FECHA_INI := sysdate;
                End If;
                
                If LD_FECHA_FIN is null then
                   LD_FECHA_FIN := sysdate;
                End If;
                     
                if Ln_primera_vez = 'S' then
                   Delete from nom_empl_estudios_adicionales
                   where codigo_empleado = pn_codigo_empleado
                   and   codigo_empresa  = pn_codigo_empresa;
                End if;                
                                       
                insert into nom_empl_estudios_adicionales
                Values(
                   sysdate,
                   PN_CODIGO_USUARIO,
                   PN_CODIGO_EMPRESA,
                   PN_CODIGO_EMPLEADO,
                   PN_ID,
                   PN_CODIGO_ESTUDIO,
                   PV_TITULO,
                   PV_INSTITUCION,
                   LD_FECHA_INI,
                   LD_FECHA_FIN,
                   PN_NUMERO_HORAS,
                   PV_TIPO,
                   PV_RECONOCIDO_POR,
                   PV_NUMERO_REGISTRO,
                   LD_FECHA_REGISTRO,
                   PV_OBSERVACIONES,
                   PN_PUNTOS
                ); 
                   
                   PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...';
            else
                   Delete from nom_empl_estudios_adicionales
                   where codigo_empleado = pn_codigo_empleado
                   and   codigo_empresa  = pn_codigo_empresa;
                   
                   PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
            End if;                                        
            
            Exception when others then
              PV_ERROR:= 'PROCEDIMIENTO : P_MANT_ESTUDIOS_ADI<br>' || sqlerrm;
    end;
  -----------------------------------------------------------------------------------------------------
    Procedure P_MANT_HISTOLAB (
            saccion varchar,
            ln_primera_vez varchar,
            pn_codigo_usuario number,
            pn_codigo_empresa number,
            pn_codigo_empleado number,
            pv_nombre_empresa varchar,
            pv_nombre_contacto varchar,
            pv_lugar_empresa varchar,
            pv_direccion_empresa varchar,
            pv_telefono_empresa varchar,
            pd_fecha_ingreso date,
            pd_fecha_salida date,
            pv_cargo varchar,
            pv_motivo_salida varchar,
            pv_observaciones varchar,
            pn_id number,
            pv_mensaje out varchar,
            pv_error out varchar)
      AS
                  LD_FECHA_INI DATE;
                  LD_FECHA_FIN DATE;
      begin
        LD_FECHA_INI := PD_FECHA_INGRESO;
        LD_FECHA_FIN := PD_FECHA_SALIDA;
        If LD_FECHA_INI is null then
                 LD_FECHA_INI := sysdate;
              End If;
              
              If LD_FECHA_FIN is null then
                 LD_FECHA_FIN := sysdate;
              End If;
                   
              if sAccion != 'ELIMINAR' then
                 if Ln_primera_vez = 'S' then
                     Delete from nom_empl_ref_laboral
                     where codigo_empleado = pn_codigo_empleado
                     and   codigo_empresa  = pn_codigo_empresa;
                  End if;             
                                         
                  insert into nom_empl_ref_laboral
                  Values(
                     sysdate,
                     PN_CODIGO_USUARIO,
                     PN_CODIGO_EMPRESA,
                     PN_CODIGO_EMPLEADO,                            
                     PV_NOMBRE_EMPRESA,
                     PV_NOMBRE_CONTACTO,
                     PV_LUGAR_EMPRESA,
                     PV_DIRECCION_EMPRESA,
                     PV_TELEFONO_EMPRESA,
                     LD_FECHA_INI,
                     LD_FECHA_FIN,
                     PV_CARGO, 
                     PV_MOTIVO_SALIDA,
                     PV_OBSERVACIONES,
                     PN_ID
                  ); 
                     
                     PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...'; 
              else
                     Delete from nom_empl_ref_laboral
                     where codigo_empleado = pn_codigo_empleado
                     and   codigo_empresa  = pn_codigo_empresa;
                     
                     PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
              End if;                                       
              
              Exception when others then
                PV_ERROR:= 'PROCEDIMIENTO: P_MANT_HISTOLAB<br>' || sqlerrm;
      end;
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_REFPERSONAL (
                                      saccion varchar,
                                      ln_primera_vez varchar,
                                      pn_codigo_usuario number,
                                      pn_codigo_empresa number,
                                      pn_codigo_empleado number,
                                      pv_numero_identificacion varchar,
                                      pv_apellido_pat varchar,
                                      pv_apellido_mat varchar,
                                      pv_nombres varchar,
                                      pv_domicilio varchar,
                                      pv_telefono varchar,
                                      pn_codigo_parentesco number,
                                      pv_lugar_trabajo varchar,
                                      pv_telefono_trab varchar,
                                      pv_observaciones varchar,
                                      pn_id number,
                                      pv_mensaje out varchar,
                                      pv_error out varchar)
            AS
            begin
              if sAccion != 'ELIMINAR' then
                       if Ln_primera_vez = 'S'  then
                           Delete from nom_empl_ref_personal
                           where codigo_empleado = pn_codigo_empleado
                           and   codigo_empresa  = pn_codigo_empresa;
                        End if;                                  
                                               
                        insert into nom_empl_ref_personal
                        Values(
                           sysdate,
                           PN_CODIGO_USUARIO,
                           PN_CODIGO_EMPRESA,
                           PN_CODIGO_EMPLEADO,                            
                           PV_NUMERO_IDENTIFICACION,
                           PV_APELLIDO_PAT,
                           PV_APELLIDO_MAT,
                           PV_NOMBRES,
                           PV_DOMICILIO,
                           PV_TELEFONO,
                           PN_CODIGO_PARENTESCO,
                           PV_LUGAR_TRABAJO, 
                           PV_TELEFONO_TRAB,
                           PV_OBSERVACIONES,
                           PN_ID
                        ); 
                           
                           PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...';
                    else
                           Delete from nom_empl_ref_personal
                           where codigo_empleado = pn_codigo_empleado
                           and   codigo_empresa  = pn_codigo_empresa;
                           
                           PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
                    End if;                                       
                    
                    Exception when others then
                      PV_ERROR:= 'PROCEDIMIENTO: P_MANT_REFPERSONAL<br>' || sqlerrm;
            end;
  -----------------------------------------------------------------------------------------------------            
     Procedure P_MANT_DATOSHIJOS (
                          saccion varchar,
                          ln_primera_vez varchar,
                          pn_codigo_usuario number,
                          pn_codigo_empresa number,
                          pn_codigo_empleado number,
                          pv_numero_identificacion varchar,
                          pv_apellido_pat varchar,
                          pv_apellido_mat varchar,
                          pv_nombres varchar,
                          pv_lugar_nacimiento varchar,
                          pd_fecha_nacimiento date,
                          pv_observaciones varchar,
                          pn_id number,
                          pv_mensaje out varchar,
                          pv_error out varchar)
        AS
        begin
          if sAccion != 'ELIMINAR' then
                   if Ln_primera_vez = 'S' then
                       Delete from nom_empl_hijos
                       where codigo_empleado = pn_codigo_empleado
                       and   codigo_empresa  = pn_codigo_empresa;
                    End if;            
                                           
                    insert into nom_empl_hijos
                    Values(
                       sysdate,
                       PN_CODIGO_USUARIO,
                       PN_CODIGO_EMPRESA,
                       PN_CODIGO_EMPLEADO,                            
                       PV_NUMERO_IDENTIFICACION,
                       PV_APELLIDO_PAT,
                       PV_APELLIDO_MAT,
                       PV_NOMBRES,
                       PV_LUGAR_NACIMIENTO,
                       PD_FECHA_NACIMIENTO,
                       PV_OBSERVACIONES,
                       PN_ID
                    ); 
                       
                       PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...';
                else
                       Delete from nom_empl_hijos
                       where codigo_empleado = pn_codigo_empleado
                       and   codigo_empresa  = pn_codigo_empresa;
                       
                       PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
                End if;                                                
                
                Exception when others then
                  PV_ERROR:= 'PROCEDIMIENTO: P_MANT_DATOSHIJOS<br>' || sqlerrm;
        end;
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_BIENINM (
                saccion varchar,
                ln_primera_vez varchar,
                pn_codigo_usuario number,
                pn_codigo_empresa number,
                pn_codigo_empleado number,
                pv_tipo_bien varchar,
                pd_fecha_adquisicion date,
                pd_fecha_reg_propiedad date,
                pv_num_predio varchar,
                pn_valor_del_bien number,
                pv_lugar_bien varchar,
                pv_calle_prin varchar,
                pv_calle_secu varchar,
                pv_numerocasa varchar,
                pv_sector varchar,
                pv_barrio varchar,
                pv_hipotecado varchar,
                pv_prendado varchar,
                pv_observaciones varchar,
                pv_mensaje out varchar,
                pv_error out varchar)
      AS
           LD_FECHA_ADQUISICION DATE;
           LD_FECHA_REG_PROPIEDAD DATE;
      begin
              LD_FECHA_ADQUISICION:= PD_FECHA_ADQUISICION;
              LD_FECHA_REG_PROPIEDAD:= PD_FECHA_REG_PROPIEDAD;
              
              if LD_FECHA_ADQUISICION is null then
                 LD_FECHA_ADQUISICION:= sysdate;
              End if;     
              
              if LD_FECHA_REG_PROPIEDAD is null then
                 LD_FECHA_REG_PROPIEDAD:= sysdate;
              End if;
              
              if sAccion != 'ELIMINAR' then
                 if Ln_primera_vez = 'S' then
                     Delete from nom_empl_act_bien_inm
                     where codigo_empleado = pn_codigo_empleado
                     and   codigo_empresa  = pn_codigo_empresa;
                  End if;                       
                                         
                  insert into nom_empl_act_bien_inm
                  Values(
                     sysdate,
                     PN_CODIGO_USUARIO,
                     PN_CODIGO_EMPRESA,
                     PN_CODIGO_EMPLEADO,                            
                     PV_TIPO_BIEN,
                     LD_FECHA_ADQUISICION,
                     LD_FECHA_REG_PROPIEDAD,
                     PV_NUM_PREDIO,
                     PN_VALOR_DEL_BIEN,
                     PV_LUGAR_BIEN,
                     PV_CALLE_PRIN,
                     PV_CALLE_SECU,
                     PV_NUMEROCASA,
                     PV_SECTOR,
                     PV_BARRIO,
                     PV_HIPOTECADO,
                     PV_PRENDADO,
                     PV_OBSERVACIONES
                  ); 
                     
                     PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...';
              else
                     Delete from nom_empl_act_bien_inm
                     where codigo_empleado = pn_codigo_empleado
                     and   codigo_empresa  = pn_codigo_empresa;
                     
                     PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
              End if;                                        
              
              Exception when others then
                PV_ERROR:= 'PROCEDIMIENTO: P_MANT_BIENINM<br>' || sqlerrm;
      end;
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_BIENMUEB (
                                    saccion varchar,
                                    ln_primera_vez varchar,
                                    pn_codigo_usuario number,
                                    pn_codigo_empresa number,
                                    pn_codigo_empleado number,
                                    pv_tipo_bien varchar,
                                    pv_numero_placa varchar,
                                    pv_anio_fabricacion varchar,
                                    pv_marca varchar,
                                    pn_valor_del_bien number,
                                    pv_prendado varchar,
                                    pv_observaciones varchar,
                                    pv_mensaje out varchar,
                                    pv_error out varchar)
          AS
          begin
            if sAccion != 'ELIMINAR' then
                     if Ln_primera_vez = 'S' then
                         Delete from nom_empl_act_bien_mueb
                         where codigo_empleado = pn_codigo_empleado
                         and   codigo_empresa  = pn_codigo_empresa;        
                      End if;                
                                             
                      insert into nom_empl_act_bien_mueb
                      Values(
                         sysdate,
                         PN_CODIGO_USUARIO,
                         PN_CODIGO_EMPRESA,
                         PN_CODIGO_EMPLEADO,                            
                         PV_TIPO_BIEN,
                         PV_NUMERO_PLACA,
                         PV_ANIO_FABRICACION,
                         PV_MARCA,
                         PN_VALOR_DEL_BIEN,
                         PV_PRENDADO,
                         PV_OBSERVACIONES           
                      ); 
                         
                         PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...';
                  else
                         Delete from nom_empl_act_bien_mueb
                         where codigo_empleado = pn_codigo_empleado
                         and   codigo_empresa  = pn_codigo_empresa;
                         
                         PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
                  End if;                                        
                  
                  Exception when others then
                    PV_ERROR:= 'PROCEDIMIENTO: P_MANT_BIENMUEB<br>' || sqlerrm;
          end;
  -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_EFECTIVO (
                            saccion varchar,
                            ln_primera_vez varchar,
                            pn_codigo_usuario number,
                            pn_codigo_empresa number,
                            pn_codigo_empleado number,
                            pv_lugar_tiene_efec varchar,
                            pv_inst_financiera varchar,
                            pv_tipo_efectivo varchar,
                            pv_tipo_cuenta varchar,
                            pv_numero_cuenta varchar,
                            pd_fecha_inversion date,
                            pn_total number,
                            pv_observaciones varchar,
                            pn_id number,
                            pv_mensaje out varchar,
                            pv_error out varchar)
        AS
          LD_FECHA_INVERSION DATE;
        begin
          LD_FECHA_INVERSION:= PD_FECHA_INVERSION;
            
            if LD_FECHA_INVERSION is null then
                   LD_FECHA_INVERSION:= sysdate;
            End if;
            
            if sAccion != 'ELIMINAR' then
                   if Ln_primera_vez = 'S' then
                       Delete from nom_empl_act_efectivo
                       where codigo_empleado = pn_codigo_empleado
                       and   codigo_empresa  = pn_codigo_empresa;
                    End if;            
                                           
                    insert into nom_empl_act_efectivo
                    Values(
                       sysdate,
                       PN_CODIGO_USUARIO,
                       PN_CODIGO_EMPRESA,
                       PN_CODIGO_EMPLEADO,                            
                       PV_LUGAR_TIENE_EFEC,
                       PV_INST_FINANCIERA,
                       PV_TIPO_EFECTIVO,
                       PV_TIPO_CUENTA,
                       PV_NUMERO_CUENTA,
                       LD_FECHA_INVERSION,
                       PN_TOTAL,
                       PV_OBSERVACIONES,
                       PN_ID           
                    ); 
                   
                   PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...';
                else
                   Delete from nom_empl_act_efectivo
                   where codigo_empleado = pn_codigo_empleado
                   and   codigo_empresa  = pn_codigo_empresa;
                   
                   PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
                End if;                                        
                
                Exception when others then
                  PV_ERROR:= 'PROCEIMIENTO: P_MANT_EFECTIVO<br>' || sqlerrm;
        end;
  -----------------------------------------------------------------------------------------------------
     Procedure P_MANT_PASIVOS (
                                saccion varchar,
                                ln_primera_vez varchar,
                                pn_codigo_usuario number,
                                pn_codigo_empresa number,
                                pn_codigo_empleado number,
                                pv_tipo_pasivo varchar,
                                pv_lugar_tiene_pasivo varchar,
                                pv_inst_mant_pasivo varchar,
                                pn_total number,
                                pv_observaciones varchar,
                                pn_id number,
                                pv_mensaje out varchar,
                                pv_error out varchar)
        AS
        begin
          if sAccion != 'ELIMINAR' then
                   if Ln_primera_vez = 'S' then
                       Delete from nom_empl_pasivos
                       where codigo_empleado = pn_codigo_empleado
                       and   codigo_empresa  = pn_codigo_empresa;
                    End if;                
                                           
                    insert into nom_empl_pasivos
                    Values(
                       sysdate,
                       PN_CODIGO_USUARIO,
                       PN_CODIGO_EMPRESA,
                       PN_CODIGO_EMPLEADO,                            
                       PV_TIPO_PASIVO,
                       PV_LUGAR_TIENE_PASIVO,
                       PV_INST_MANT_PASIVO,
                       PN_TOTAL,
                       PV_OBSERVACIONES,
                       PN_ID          
                    ); 
                       
                       PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...'; 
                else
                       Delete from nom_empl_pasivos
                       where codigo_empleado = pn_codigo_empleado
                       and   codigo_empresa  = pn_codigo_empresa;
                       
                       PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
                End if;                                       
                
                Exception when others then
                  PV_ERROR:= 'PROCEDIMIENTO: P_MANT_PASIVOS<br>' || sqlerrm;
        end;
  -----------------------------------------------------------------------------------------------------
     Procedure P_MANT_TARCRED (
                                      saccion varchar,
                                      ln_primera_vez varchar,
                                      pn_codigo_usuario number,
                                      pn_codigo_empresa number,
                                      pn_codigo_empleado number,
                                      pv_institucion_finan varchar,
                                      pv_nombre_tarjeta varchar,
                                      pv_numero_tarjeta varchar,
                                      pd_fecha_expedicion date,
                                      pd_fecha_vencimiento date,
                                      pn_cupo_otorgado number,
                                      pv_observaciones varchar,
                                      pn_id number,
                                      pv_mensaje out varchar,
                                      pv_error out varchar)
        AS
             LD_FECHA_EXPEDICION DATE;
             LD_FECHA_VENCIMIENTO DATE;
        begin
                LD_FECHA_EXPEDICION:= PD_FECHA_EXPEDICION;
                LD_FECHA_VENCIMIENTO:= PD_FECHA_VENCIMIENTO;
                
                if LD_FECHA_EXPEDICION is null then
                   LD_FECHA_EXPEDICION:= sysdate;
                End if;     
                
                if LD_FECHA_VENCIMIENTO is null then
                   LD_FECHA_VENCIMIENTO:= sysdate;
                End if;
                
                if sAccion != 'ELIMINAR' then
                   if Ln_primera_vez = 'S' then
                       Delete from nom_empl_tarjetas_credito
                       where codigo_empleado = pn_codigo_empleado
                       and   codigo_empresa  = pn_codigo_empresa;
                    End if;              
                                           
                    insert into nom_empl_tarjetas_credito
                    Values(
                       sysdate,
                       PN_CODIGO_USUARIO,
                       PN_CODIGO_EMPRESA,
                       PN_CODIGO_EMPLEADO,                            
                       PV_INSTITUCION_FINAN,
                       PV_NOMBRE_TARJETA,
                       PV_NUMERO_TARJETA,
                       LD_FECHA_EXPEDICION,
                       LD_FECHA_VENCIMIENTO,
                       PN_CUPO_OTORGADO,
                       PV_OBSERVACIONES,
                       PN_ID          
                    ); 
                       
                       PV_MENSAJE:= 'REGISTRO GUARDADO EXITOSAMENTE...';
                else
                       Delete from nom_empl_tarjetas_credito
                       where codigo_empleado = pn_codigo_empleado
                       and   codigo_empresa  = pn_codigo_empresa;
                       
                       PV_MENSAJE:= 'REGISTROS ELIMINADOS EXITOSAMENTE...';
                End if;                                        
                
                Exception when others then
                  PV_ERROR:= 'PROCEDIMIENTO: P_MANT_TARCRED<br>' || sqlerrm;
        end;

      -----------------------------------------------------------------------------------------------------
      -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_MOV_PERSONAL_CARGO ( Pn_Codigo_Empresa          in number,
                                            Pn_Codigo_usuario          in number,
                                            Pn_Codigo_Empleado         in number,
                                            Pd_FecIni_act              in date,
                                            Pd_FecFin_act              in date,
                                            Pn_Codigo_cargo_act        in number,
                                            Pd_FecIni_nue              in date,
                                            Pd_FecFin_nue              in date,
                                            Pn_Codigo_cargo_nue        in number,
                                            Pn_Codigo_Sucursal_nue     in number,
                                            Pn_Codigo_Grupo_Trabajo    in number,
                                            Pn_Codigo_Nivel_Jerarquico in number,
                                            pv_error                   out varchar)
      is
        Ln_Secuencia number:=0;
      begin
        select nvl(max(secuencia),0)+1 into Ln_Secuencia
        from nom_empl_mov_personal_cargos 
        where codigo_empleado=Pn_Codigo_Empleado 
        and codigo_empresa=Pn_Codigo_Empresa;

        insert into nom_empl_mov_personal_cargos
        values
          (sysdate, Pn_codigo_usuario, Pn_codigo_empresa, Pn_codigo_empleado, Pd_FecIni_act, Pd_FecFin_act, 
           Pn_Codigo_cargo_act, Pd_FecIni_nue, Pd_FecFin_nue, Pn_Codigo_cargo_nue, Ln_secuencia,
           Pn_Codigo_Sucursal_nue, Pn_Codigo_Grupo_Trabajo, Pn_Codigo_Nivel_Jerarquico);
        
        update nom_empleados set codigo_cargo=Pn_Codigo_cargo_nue,
                                 codigo_sucursal_labora = Pn_Codigo_Sucursal_nue,
                                 sueldo=(select remuneracion from act_cargos where codigo_cargo=Pn_Codigo_cargo_nue),
                                 base_iess=(select remuneracion from act_cargos where codigo_cargo=Pn_Codigo_cargo_nue)
        where codigo_empleado=Pn_Codigo_Empleado 
        and codigo_empresa=Pn_Codigo_Empresa;
                

      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_MANT_MOV_PERSONAL_CARGO<br>' || sqlerrm;
      end P_MANT_MOV_PERSONAL_CARGO;

      -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_MOV_PERSONAL_ENCARGO ( Pn_Codigo_Empresa          in number,
                                              Pn_Codigo_usuario          in number,
                                              Pn_Codigo_Empleado         in number,
                                              Pd_FecIni_enc              in date,
                                              Pd_FecFin_enc              in date,
                                              Pn_Codigo_cargo_enc        in number,
                                              Pn_Codigo_Empleado_encargo in number,
                                              Pn_Codigo_Sucursal_nue     in number,
                                              pv_error                   out varchar)
      is
        Ln_Secuencia number:=0;
        Lv_Es_Vinculado     varchar2(1):=null;
        ln_codigo_socio     number:=0; 
        lv_numero_identificacion  varchar2(13):=null; 
        Ln_existe_Vinculado number:=0;
        ln_codigo_cargo     number:=0;
        lv_cargo_vigente    varchar2(1):='N';
        lv_proceso          varchar2(10):=null;
        lv_cargo_prin_vin   varchar2(1):=null;
      begin
        select nvl(max(secuencia),0)+1 into Ln_Secuencia
        from nom_empl_mov_personal_encargos 
        where codigo_empleado=Pn_Codigo_Empleado 
        and codigo_empresa=Pn_Codigo_Empresa;
        
        insert into nom_empl_mov_personal_encargos
        values
          (sysdate, Pn_codigo_usuario, Pn_codigo_empresa, Pn_codigo_empleado, Pd_FecIni_enc, Pd_FecFin_enc, Pn_Codigo_cargo_enc, Pn_Codigo_Empleado_encargo,Ln_secuencia,Pn_Codigo_Sucursal_nue);
        
        begin 
          select cargo_vinculado 
          into Lv_Es_Vinculado
          from act_cargos
          where codigo_cargo=Pn_Codigo_cargo_enc;
        exception when no_data_found then
          Pv_error:='PROCEDIMIENTO : P_MANT_MOV_PERSONAL_ENCARGO <br>' || sqlerrm;
          return;
        end;
        
        begin
          select ne.codigo_socio, numero_identificacion, codigo_cargo
          into  ln_codigo_socio, lv_numero_identificacion, ln_codigo_cargo 
          from nom_empleados ne
          where ne.codigo_empleado = Pn_Codigo_Empleado;
        exception when no_data_found then
          Pv_error:='PROCEDIMIENTO : P_MANT_MOV_PERSONAL_ENCARGO <br>' || sqlerrm;
          return;
        end;
        
        begin --Verificamos si el cargo pricipal es vinculado no eliminamos.
          select nvl(cargo_vinculado, 'N')
          into lv_cargo_prin_vin
          from act_cargos
          where codigo_cargo=ln_codigo_cargo;
        exception when no_data_found then
          Pv_error:='PROCEDIMIENTO : P_MANT_CONCEJO_ADMINISTRACION <br>' || sqlerrm;
          return;
        end;
        
        begin
          SELECT count(*) 
          into Ln_existe_Vinculado  
          FROM CONF_USUARIOS_VINCULA_RIESGOS
          where codigo_socio=ln_codigo_socio;
        exception when no_data_found then
          Ln_existe_Vinculado:=0;
        end; 
          
        if Pd_FecIni_enc is not null and Pd_FecFin_enc is not null then
          if trunc(Pd_FecFin_enc) >= trunc(sysdate) then
            lv_cargo_vigente:='S';
          else
            lv_cargo_vigente:='N';
          end if;
        end if;
          
        if Pd_FecIni_enc is not null and Pd_FecFin_enc is null then
          lv_cargo_vigente:='S';
        end if;
                 
        if Lv_Es_Vinculado ='S' then
          if Ln_existe_Vinculado=0 and lv_cargo_vigente = 'S' then          
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( 'GRABAR',
                                                        pn_codigo_usuario,
                                                        ln_codigo_socio,--pn_codigo_socio,
                                                        lv_numero_identificacion,--Pv_numero_identificacion,
                                                        pn_codigo_usuario,
                                                        1,--empleado
                                                        'S',
                                                        0,
                                                        pv_error);
            if pv_error is not null then
              pv_error:= 'Error Vincula empleado: ' || pv_error;
            end if;
          end if;
          
          if Ln_existe_Vinculado > 0 and lv_cargo_vigente = 'N' and lv_cargo_prin_vin = 'N' then          
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( 'ELIMINAR',
                                                        pn_codigo_usuario,
                                                        ln_codigo_socio,--pn_codigo_socio,
                                                        lv_numero_identificacion,--Pv_numero_identificacion,
                                                        pn_codigo_usuario,
                                                        1,--empleado
                                                        'S',
                                                        0,
                                                        pv_error);
            if pv_error is not null then
              pv_error:= 'Error Vincula empleado: ' || pv_error;
            end if;
          end if;
        else
          if Ln_existe_Vinculado > 0 and  lv_cargo_vigente = 'S' then
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( 'ELIMINAR',
                                                          3,
                                                          ln_codigo_socio,--pn_codigo_socio,
                                                          lv_numero_identificacion,--Pv_numero_identificacion,
                                                          3,
                                                          1,--empleado
                                                          'S',
                                                          0,
                                                          pv_error);
            if pv_error is not null then
              pv_error:= 'ACT.ENCARGO: 3 Error Vincula empleado elimina: ' || pv_error;
            end if;
          end if;
          
          if Ln_existe_Vinculado > 0 and lv_cargo_vigente = 'N' and lv_cargo_prin_vin = 'N'  then
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( 'ELIMINAR',
                                                          3,
                                                          ln_codigo_socio,--pn_codigo_socio,
                                                          lv_numero_identificacion,--Pv_numero_identificacion,
                                                          3,
                                                          1,--empleado
                                                          'S',
                                                          0,
                                                          pv_error);
            if pv_error is not null then
              pv_error:= 'ACT.ENCARGO: 4 Error Vincula empleado elimina: ' || pv_error;
            end if;
          end if;
          --===
        end if;
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_MANT_MOV_PERSONAL_ENCARGO<br>' || sqlerrm;
      end P_MANT_MOV_PERSONAL_ENCARGO;

      -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_MOV_PERSONAL_CARGO ( Pn_Codigo_Empresa     in number,
                                              Pn_Codigo_usuario   in number,
                                              Pn_Codigo_Empleado  in number,
                                              c_lista_cargos      out ref_cursor,
                                              pv_error            out varchar)
      is
      begin
        OPEN c_lista_cargos FOR
          select codigo_cargo_actual,
                 (select descripcion from act_cargos where codigo_cargo = a.codigo_cargo_actual) nombre_cargo_actual,
                 fecha_ini_cargo_actual,a.fecha_fin_cargo_actual,
                 codigo_cargo_nuevo,
                 (select descripcion from act_cargos where codigo_cargo = a.codigo_cargo_nuevo) nombre_cargo_nuevo,
                 fecha_ini_cargo_nuevo,fecha_fin_cargo_nuevo
          from nom_empl_mov_personal_cargos a 
          where codigo_empleado=Pn_Codigo_Empleado 
          and codigo_empresa=Pn_Codigo_Empresa;
        
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_HIST_MOV_PERSONAL_ENCARGO<br>' || sqlerrm;
      end P_HIST_MOV_PERSONAL_CARGO;

      -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_MOV_PERSONAL_ENCARGO ( Pn_Codigo_Empresa   in number,
                                              Pn_Codigo_usuario   in number,
                                              Pn_Codigo_Empleado  in number,
                                              c_lista_Encargos    out ref_cursor,
                                              pv_error            out varchar)
      is
      begin
        OPEN c_lista_Encargos FOR
          select fecha_ini_encargo,fecha_fin_encargo,codigo_cargo,(select descripcion from act_cargos where codigo_cargo = nom_empl_mov_personal_encargos.codigo_cargo) nombre_cargo,
                 codigo_empleado_reemplaza,
                 (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres from nom_empleados 
                  where codigo_empleado = nom_empl_mov_personal_encargos.codigo_empleado_reemplaza) nombres_empl_reemplaza
          from nom_empl_mov_personal_encargos 
          where codigo_empleado=Pn_Codigo_Empleado 
          and codigo_empresa=Pn_Codigo_Empresa
          order by secuencia desc;
        
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_HIST_MOV_PERSONAL_ENCARGO<br>' || sqlerrm;
      end P_HIST_MOV_PERSONAL_ENCARGO;
      -----------------------------------------------------------------------------------------------------
      -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_CLIMA_LABORAL (Pn_Codigo_Empresa    in number,
                                      Pn_Codigo_usuario    in number,
                                      Pn_Codigo_Empleado   in number,
                                      Pd_fecha_aplicacion  in date,
                                      Pn_nota_obtenida     in number,
                                      Pn_codigo_sucursal   in number,
                                      pv_error             out varchar)
      is
        Ln_Secuencia number:=0;
      begin
        select max(nvl(secuencia,0))+1 into Ln_Secuencia
        from nom_empl_clima_laboral 
        where codigo_empleado=Pn_Codigo_Empleado 
        and codigo_empresa=Pn_Codigo_Empresa;

        insert into nom_empl_clima_laboral
        values
          (sysdate, Pn_codigo_usuario, Pn_codigo_empresa, Pn_codigo_empleado, Pd_fecha_aplicacion, 
           Pn_nota_obtenida, Pn_codigo_sucursal, Ln_secuencia);

      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_MANT_CLIMA_LABORAL<br>' || sqlerrm;
      end P_MANT_CLIMA_LABORAL;

      -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_DESEMPENO_EMPLEADOS (Pn_Codigo_Empresa          in number,  
                                            Pn_Codigo_usuario          in number,
                                            Pn_Codigo_Empleado         in number,
                                            Pd_fecha_aplicacion        in date,
                                            Pn_nota_obtenida_evaluador in number,
                                            Pn_codigo_sucursal         in number,
                                            Pn_nota_obtenida_general   in number,
                                            pv_error                   out varchar)
      is
        Ln_Secuencia number:=0;
      begin
        select max(nvl(secuencia,0))+1 into Ln_Secuencia
        from nom_empl_desempeno 
        where codigo_empleado=Pn_Codigo_Empleado 
        and codigo_empresa=Pn_Codigo_Empresa;
        
        insert into nom_empl_desempeno
        values
          (sysdate, Pn_codigo_usuario, Pn_codigo_empresa, Pn_codigo_empleado, 
           Pd_fecha_aplicacion, Pn_nota_obtenida_evaluador, Pn_codigo_sucursal, 
           Pn_nota_obtenida_general, Ln_secuencia);          
        
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_MANT_DESEMPENO_EMPLEADOS<br>' || sqlerrm;
      end P_MANT_DESEMPENO_EMPLEADOS;


      -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_CLIMA_LABORAL (Pn_Codigo_Empresa   in number,
                                      Pn_Codigo_usuario   in number,
                                      Pn_Codigo_Empleado  in number,
                                      c_lista_clilab      out ref_cursor,
                                      pv_error            out varchar)
      is
      begin
        OPEN c_lista_clilab FOR
          select fecha_aplicacion, nota_obtenida, codigo_sucursal, 
                 (select descripcion from sifv_sucursales 
                  where codigo_sucursal=a.codigo_sucursal 
                  and codigo_empresa=Pn_Codigo_Empresa) nombre_sucursal
          from nom_empl_clima_laboral a         
          where codigo_empleado=Pn_Codigo_Empleado 
          and codigo_empresa=Pn_Codigo_Empresa
          order by secuencia desc;
        
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_HIST_CLIMA_LABORAL<br>' || sqlerrm;
      end P_HIST_CLIMA_LABORAL;

      -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_DESEMPENO_EMPLEADOS ( Pn_Codigo_Empresa    in number,
                                              Pn_Codigo_usuario   in number,
                                              Pn_Codigo_Empleado  in number,
                                              c_lista_Desempeno   out ref_cursor,
                                              pv_error            out varchar)
      is
      begin
        OPEN c_lista_Desempeno FOR
          select fecha_aplicacion, nota_obtenida_evaluador, codigo_sucursal, 
                 (select descripcion from sifv_sucursales 
                  where codigo_sucursal=a.codigo_sucursal 
                  and codigo_empresa=Pn_Codigo_Empresa) nombre_sucursal,
                 nota_obtenida_general
          from nom_empl_desempeno a
          where codigo_empleado=Pn_Codigo_Empleado 
          and codigo_empresa=Pn_Codigo_Empresa
          order by secuencia desc;
        
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_HIST_DESEMPENO_EMPLEADOS<br>' || sqlerrm;
      end P_HIST_DESEMPENO_EMPLEADOS;

      -----------------------------------------------------------------------------------------------------
      Procedure P_EMPLEADOS_VACACIONES (Pn_Codigo_Empresa  in number,
                                        Pn_Codigo_usuario  in number,
                                        Pn_Codigo_Empleado in number,
                                        c_dias_vacaciones  out ref_cursor,
                                        c_histo_vacaciones out ref_cursor,
                                        pv_error           out varchar)
      is
      begin
        OPEN c_dias_vacaciones FOR
          select total_dias_disponibles,  
                 round((total_dias_disponibles*24),2) horas_disponobles, 
                 total_dias_utilizados 
          from nom_control_vacaciones
          where codigo_empleado=Pn_Codigo_Empleado 
          and codigo_empresa=Pn_Codigo_Empresa;

        OPEN c_histo_vacaciones FOR
          select fecha_inicial,fecha_final,dias_solicita 
          from nom_solicitud_vacaciones 
          where codigo_empleado=Pn_Codigo_Empleado
          and nvl(estado_diligencia,'A')='A'
          and ESTADO in ('P','C');
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_EMPLEADOS_VACACIONES<br>' || sqlerrm;
      end P_EMPLEADOS_VACACIONES;

      -----------------------------------------------------------------------------------------------------
      Procedure P_MANT_AMONESTACIONES_EMPLEADO (Pn_Codigo_Empresa          in number,  
                                                Pn_Codigo_usuario          in number,
                                                Pn_Codigo_Empleado         in number,
                                                Pd_fecha_amonestacion      in date,
                                                Pn_Tipo_Amonestacion       in number,
                                                Pv_Motivo                  in varchar2,
                                                Pn_Porc_Amonestacion       in number,
                                                pv_error                   out varchar)
      is
        Ln_Secuencia number:=0;
      begin
        select max(nvl(secuencia,0))+1 into Ln_Secuencia
        from nom_empl_amonestaciones 
        where codigo_empleado=Pn_Codigo_Empleado 
        and codigo_empresa=Pn_Codigo_Empresa;
        
        insert into nom_empl_amonestaciones
        values
          (sysdate, Pn_codigo_usuario, Pn_codigo_empresa, Pn_codigo_empleado, 
           Pd_fecha_amonestacion, Pn_tipo_amonestacion, Pv_motivo, Ln_secuencia,Pn_Porc_Amonestacion);
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_MANT_DESEMPENO_EMPLEADOS<br>' || sqlerrm;
      end P_MANT_AMONESTACIONES_EMPLEADO;

      -----------------------------------------------------------------------------------------------------
      Procedure P_HIST_AMONESTACIONES_EMPLEADO (Pn_Codigo_Empresa     in number,
                                                Pn_Codigo_usuario     in number,
                                                Pn_Codigo_Empleado    in number,
                                                c_hist_amonestaciones out ref_cursor,
                                                pv_error              out varchar)
      is
      begin
        OPEN c_hist_amonestaciones FOR
          select fecha_amonestacion, tipo_amonestacion, 
                 decode(tipo_amonestacion,1,'Verbal',2,'Escrita',3,'Pecuniaria') Desc_amonestacion, 
                 motivo,
                 nvl(porcentaje_amonestacion,0) porcentaje_amonestacion
          from nom_empl_amonestaciones
          where codigo_empleado=Pn_Codigo_Empleado 
          and codigo_empresa=Pn_Codigo_Empresa
          --order by secuencia desc;
          order by fecha_amonestacion desc;
        
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_HIST_AMONESTACIONES_EMPLEADO<br>' || sqlerrm;
      end P_HIST_AMONESTACIONES_EMPLEADO;


      ----------------------------------------    
      PROCEDURE P_MANT_HORAS_EXTRAOR_SUPLE( pn_numero_solicitud in number,
                                            PV_ACCION in varchar,
                                            pn_codigo_usuario in number,
                                            pn_codigo_empresa in number,
                                            pn_codigo_empleado_Lider in number,
                                            pn_codigo_empleado in number,
                                            pn_Horas_Extraordinarias in number,
                                            pn_horas_suplementarias in number,
                                            pn_horas_nocturnas in number,
                                            pv_solicitud_observaciones in varchar,
                                            Pd_fecha in date,
                                            pv_error out varchar)
        AS
          LN_EXISTE NUMBER:=0;
        begin
          If PV_ACCION = 'GRABAR' then
              /*Select NVL(count(*), 0)
              Into LN_EXISTE
              From NOM_HORAS_EXTRAOR_SUPLE
              Where codigo_empresa = pn_codigo_empresa
              And numero_solicitud = pn_numero_solicitud;            
                
              If LN_EXISTE>0 then --?MODIFICA                            
                Update NOM_HORAS_EXTRAOR_SUPLE
                Set MCLI_FECHA_HORA_SIS = sysdate,
                    CODIGO_USUARIO = pn_codigo_usuario,
                    CODIGO_EMPRESA = pn_codigo_empresa,
                    ESTADO = 'P',
                    NUMERO_HORAS_EXTRAORDINARIA  = pn_Horas_Extraordinarias,
                    NUMERO_HORAS_SUPLEMENTARIAS = pn_horas_suplementarias,
                    SOLICITUD_OBSERVACIONES = pv_solicitud_observaciones
                Where numero_solicitud = pn_numero_solicitud
                and codigo_empleado_lider=pn_codigo_empleado_Lider
                and codigo_empleado=pn_codigo_empleado
                and FECHA_ROL = trunc(Pd_fecha);
              END if; */-- Fin MODIFICA
                
              If LN_EXISTE = 0 then ---Nuevo
                 insert into NOM_HORAS_EXTRAOR_SUPLE
                 values(pn_numero_solicitud,
                        sysdate,
                        pn_codigo_usuario,
                        pn_codigo_empresa,
                        pn_codigo_empleado_lider,
                        pn_codigo_empleado,
                        pn_Horas_Extraordinarias,
                        pn_horas_suplementarias,
                        'P',
                        pv_solicitud_observaciones,
                        null,--aprobacion_observaciones
                        NULL, --USUARIO AUTORIZA
                        Pd_fecha,
                        NULL,
                        pn_horas_nocturnas);
            end if;
        END IF;      
                 
        If PV_ACCION = 'ELIMINAR' then
            delete from NOM_HORAS_EXTRAOR_SUPLE 
            Where numero_solicitud = pn_numero_solicitud
            and codigo_empleado_lider=pn_codigo_empleado_Lider
            and codigo_empleado=pn_codigo_empleado
            and FECHA_ROL = trunc(Pd_fecha);
        END IF;
      EXCEPTION WHEN OTHERS THEN
        PV_ERROR:=sqlerrm;
      END P_MANT_HORAS_EXTRAOR_SUPLE;  
      
     -----------------------------------------------------------------------------------------------------

      Procedure P_HORAS_EXTRAOR_SUPLE(Pn_Codigo_Empresa   in number,
                                      pn_numero_solicitud in number,
                                      c_horas             out ref_cursor,
                                      pv_error            out varchar)
      is
      begin
        OPEN c_horas FOR
          select * 
          from NOM_HORAS_EXTRAOR_SUPLE
          where NUMERO_SOLICITUD=pn_numero_solicitud
          and estado='P'
          and codigo_empresa=Pn_Codigo_Empresa;
      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_EMPLEADOS_VACACIONES<br>' || sqlerrm;
      end P_HORAS_EXTRAOR_SUPLE;

     -----------------------------------------------------------------------------------------------------

      Procedure P_HORAS_EX_SU_APROBACION( Pn_Codigo_Empresa        in number,
                                          pn_Codigo_empleado_lider in number,
                                          c_horas                  out ref_cursor,
                                          pv_error                 out varchar)
      is
      begin
        OPEN c_horas FOR
          /*select * 
          from NOM_HORAS_EXTRAOR_SUPLE
          where codigo_empleado_lider  = pn_Codigo_empleado_lider
          and estado='P'
          and codigo_empresa=Pn_Codigo_Empresa
          and trunc(FECHA_ROL) between (SELECT TRUNC(SYSDATE,'MM') FROM DUAL) and (SELECT LAST_DAY(TRUNC(SYSDATE))FROM DUAL);*/
          
          select nhes.*, ne.mcli_nombres||' '||ne.mcli_apellido_pat||' '||ne.mcli_apellido_mat nombre
          from NOM_HORAS_EXTRAOR_SUPLE nhes
          inner join nom_empleados ne on 
          ne.codigo_empleado = nhes.codigo_empleado
          where nhes.codigo_empleado_lider  = pn_Codigo_empleado_lider
          and nhes.estado='P'
          and nhes.codigo_empresa=Pn_Codigo_Empresa
          and trunc(FECHA_ROL) between (SELECT TRUNC(SYSDATE,'MM') FROM DUAL) and (SELECT LAST_DAY(TRUNC(SYSDATE))FROM DUAL);

      Exception when others then
        PV_ERROR:= 'PROCEDIMIENTO: P_EMPLEADOS_VACACIONES<br>' || sqlerrm;
      end P_HORAS_EX_SU_APROBACION;

     -----------------------------------------------------------------------------------------------------

      PROCEDURE P_APROBACION_HORAS_EXTRAOR_SUPLE( pn_numero_solicitud in number,
                                                  pn_codigo_usuario in number,
                                                  pn_codigo_empleado_Lider in number,
                                                  pn_codigo_empleado in number,
                                                  pn_Horas_Extraordinarias in number,
                                                  pn_horas_suplementarias in number,
                                                  pv_Aprobacion_observaciones in varchar,
                                                  pv_error out varchar)
        AS
        begin
            Update NOM_HORAS_EXTRAOR_SUPLE
            Set FECHA_SISTEMA_AUTORIZA = sysdate,
                USUARIO_APROBACION = pn_codigo_usuario,
                ESTADO = 'A',
                NUMERO_HORAS_EXTRAORDINARIA  = pn_Horas_Extraordinarias,
                NUMERO_HORAS_SUPLEMENTARIAS = pn_horas_suplementarias,
                APROBACION_OBSERVACIONES = pv_Aprobacion_observaciones
            Where numero_solicitud = pn_numero_solicitud
            and codigo_empleado_lider=pn_codigo_empleado_Lider
            and codigo_empleado=pn_codigo_empleado;
      EXCEPTION WHEN OTHERS THEN
        PV_ERROR:=sqlerrm;
      END P_APROBACION_HORAS_EXTRAOR_SUPLE;  
      
     -----------------------------------------------------------------------------------------------------
      PROCEDURE P_EMPLEADO_LIDER (pn_codigo_empresa number,
                                  Pn_Codigo_Usuario number,
                                  C_EMPLEADO out ref_cursor)
      AS
      begin
        Open C_EMPLEADO for
          select B.CODIGO_EMPLEADO,B.MCLI_APELLIDO_PAT||' '||B.MCLI_APELLIDO_MAT||' '||B.MCLI_NOMBRES NOMBRES 
          FROM SIFV_USUARIOS_SISTEMA A,NOM_EMPLEADOS B
          WHERE B.NUMERO_IDENTIFICACION = A.USU_CEDULA
          AND A.CODIGO_EMPRESA=B.CODIGO_EMPRESA
          AND A.CODIGO_USUARIO=Pn_Codigo_Usuario
          AND A.CODIGO_EMPRESA=pn_codigo_empresa;

      end P_EMPLEADO_LIDER;

     -----------------------------------------------------------------------------------------------------
      PROCEDURE P_LISTA_EMPLEADOS_LIDERES (pn_codigo_empresa number,
                                           C_LIDERES out ref_cursor)
      AS
      begin
        Open C_LIDERES for
          SELECT CODEMPL,(SELECT MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES FROM NOM_EMPLEADOS WHERE CODIGO_EMPLEADO=CODEMPL) NOMBRES 
            FROM
            (
            SELECT DISTINCT(CODIGO_EMPLEADO_LIDER) CODEMPL FROM NOM_HORAS_EXTRAOR_SUPLE
            WHERE trunc(FECHA_ROL) between (SELECT TRUNC(SYSDATE,'MM') FROM DUAL) and (SELECT LAST_DAY(TRUNC(SYSDATE))FROM DUAL)
            AND ESTADO='P'
            );
      end P_LISTA_EMPLEADOS_LIDERES;

    -----------------------------------------------------------------------------------------------------            

  -----------------------------------------------------------------------------------------------------
     Procedure p_eliminar_empleado (
                            pn_codigo_empleado number,
                            pn_codigo_empresa number,
                            pv_mensaje out varchar,
                            pv_error out varchar)
      AS  
      BEGIN

          BEGIN
              DELETE from  nom_empl_tarjetas_credito
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_tarjetas_credito-- : ' || sqlerrm;
              RETURN;
           END; 
           
           BEGIN
              DELETE from  nom_empl_estudios_gen
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_estudios_gen-- : ' || sqlerrm;
              RETURN;
           END; 
           
           BEGIN
              DELETE from  nom_empl_estudios_superiores
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_estudios_superiores-- : ' || sqlerrm;
              RETURN;
           END;
           
           BEGIN
              DELETE from  nom_empl_estudios_adicionales
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_estudios_adicionales-- : ' || sqlerrm;
              RETURN;
           END;
           
           BEGIN
              DELETE from  nom_empl_ref_laboral
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_ref_laboral-- : ' || sqlerrm;
              RETURN;
           END;
           
           BEGIN
              DELETE from  nom_empl_ref_personal
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_ref_personal-- : ' || sqlerrm;
              RETURN;
           END;
           
           BEGIN
              DELETE from  nom_empl_hijos
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_hijos-- : ' || sqlerrm;
              RETURN;
           END;
           
           BEGIN
              DELETE from  nom_empl_act_bien_inm
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_act_bien_inm-- : ' || sqlerrm;
              RETURN;
           END;
           
           BEGIN
              DELETE from  nom_empl_act_bien_mueb
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_act_bien_mueb-- : ' || sqlerrm;
              RETURN;
           END; 
           
            BEGIN
              DELETE from  nom_empl_act_efectivo
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_act_efectivo-- : ' || sqlerrm;
              RETURN;
           END;
           
           BEGIN
              DELETE from  nom_empl_pasivos
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_pasivos-- : ' || sqlerrm;
              RETURN;
           END;
           
           BEGIN
              DELETE from  nom_empleados
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --nom_empleados-- : ' || sqlerrm;
              RETURN;
           END;
           
           
           BEGIN------ELIMINAR LAS IMAGENES DEL EMPLEADO---
              DELETE from  fotos_empleados
              where codigo_empleado = pn_codigo_empleado
              and   codigo_empresa  = pn_codigo_empresa;
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error al ELIMINAR la Informacion en la tabla --fotos_empleados-- : ' || sqlerrm;
              RETURN;
           END;
           
           pv_mensaje:='Los Datos se Elimiaron Exitosamente...';       
       
      EXCEPTION
      WHEN OTHERS THEN
        pv_error:='PROCEDIMIENTO : p_eliminar_empleado<br> Error general: ' || sqlerrm;
      END;
  -----------------------------------------------------------------------------------------------------      
     Procedure P_GUADAR_IMAGENES_EMPLEADOS (       
                                pn_codigo_empleado NUMBER,
                                pb_imagen blob,
                                pn_codigo_empresa NUMBER,
                                pn_codigo_usuario NUMBER,
                                pv_terminal varchar,
                                pv_descripcion varchar,
                                pn_numero_imagen in out NUMBER,
                                pv_solicitud varchar,
                                pv_mensaje out varchar,
                                pv_error out varchar)
          AS
            ln_numero_imagen    NUMBER;
            ln_existe       NUMBER;
          BEGIN
            IF pv_solicitud = 'GRABAR' THEN
              
                BEGIN
                      SELECT NVL(count(*),0) into ln_existe  FROM fotos_empleados
                      WHERE codigo_empleado = pn_codigo_empleado;
                   EXCEPTION
                    WHEN others THEN
                     pv_error:='PROCEDIMIENTO : p_guadar_imagenes_empleados <br> Error al Buscar el Registro: ' || sqlerrm;
                     RETURN;
                   END;
              
              --(SELECT count(numero_imagen) FROM imagenes_cheques)
                  --OBTENEMOS LA SECUENCIA PARA GUARDAR LAS IMAGENES-----
                  begin
                    IF ln_existe = 0 THEN
                        SELECT count(num_id_imagen)+ 1 into ln_numero_imagen
                        from fotos_empleados
                        WHERE codigo_empleado = pn_codigo_empleado;
                   ELSE
                        SELECT max(num_id_imagen) + 1 into ln_numero_imagen
                        from fotos_empleados
                        WHERE codigo_empleado = pn_codigo_empleado;
                   END IF;
                  EXCEPTION
                    WHEN OTHERS THEN
                        pv_error:= 'PROCEDIMIENTO : p_guadar_imagenes_empleados <br> ERROR al generar la secuencia en la tabla --fotos_empleados-- '|| sqlerrm;
                        RETURN;
                  end;
                              
                  BEGIN
                    INSERT INTO fotos_empleados 
                    VALUES( pn_codigo_empleado,-- NUMBER(13,0) NOT NULL,
                            ln_numero_imagen,-- num_id_imagen NUMBER(13,0) NOT NULL,
                            pb_imagen,-- BYTEA,
                            pn_codigo_empresa,-- NUMBER(4,0) NOT NULL,
                            pn_codigo_usuario,-- NUMBER(4,0),
                            pv_terminal,-- VARCHAR(100),
                            sysdate,-- date WITHOUT TIME ZONE,
                            pv_descripcion-- VARCHAR(200) NOT NULL,           
                           );
                           pn_numero_imagen := ln_numero_imagen;
                           pv_mensaje := 'La Informacion se Ingreso Exitosamente...';
                                           
                    EXCEPTION
                      WHEN OTHERS THEN
                        pv_error:= 'PROCEDIMIENTO : p_guadar_imagenes_empleados <br> ERROR al INSERTAR la imagen del Empleado # ' || pn_codigo_empleado || ' en la tabla --fotos_empleados--' || sqlerrm;
                      RETURN;
                  END;
              ELSE--GRABAR
                   BEGIN
                      DELETE FROM fotos_empleados
                      WHERE codigo_empleado = pn_codigo_empleado
                      AND num_id_imagen = pn_numero_imagen;
                      pv_mensaje := 'La Informacon se Elimino Exitosamente...';
                  EXCEPTION
                    WHEN no_data_found THEN
                    pv_error:='PROCEDIMIENTO : p_guadar_imagenes_empleados<br> Error al ELIMINAR la imagen del Empleado # ' || pn_codigo_empleado || 'en la tabla --fotos_empleados-- : ' || sqlerrm;
                    RETURN;
                END;  
              END IF;
            EXCEPTION WHEN OTHERS THEN
                pv_error:= 'PROCEDIMIENTO : p_guadar_imagenes_empleados <br> ERROR GENERAL... Empleado # ' || pn_codigo_empleado || ' en la tabla --fotos_empleados--' || sqlerrm;
          END; 
  -----------------------------------------------------------------------------------------------------          
      Procedure P_LST_TIPOS_ROLES(pn_empresa number,
                                  C_CONSULTA out ref_cursor)
      AS
      begin
        Open C_CONSULTA for
                 select tr.*, 
                 (SELECT dias FROM cred_periodicidad where codigo=tr.codigo_periodicidad) dias,
                 ADD_MONTHS(tr.Fecha_Ultimo_Rol,1) fecha_rol_a_calcular 
                 from NOM_TIPOS_DE_ROL tr
                 where CODIGO_EMPRESA = pn_empresa
                 order by tipo_rol;
      end;
      
      -----------------------------------------------------------------------------------------------------------
      Procedure P_GENERA_ROL (pn_tipo_rol IN number,
                              pn_tipo_empleado IN number,
                              pd_fecha_rol IN date,
                              pv_terminal IN varchar2,
                              pn_codigo_usuario IN number,
                              pn_codigo_empresa IN number,
                              pv_mensaje OUT varchar2,
                              pv_error OUT varchar2
      )
      IS
          ld_fecha_ultimo_rol        date;   
          ln_existe_rub_imp_renta    number; 
          rubros_rol                 ref_cursor; 
          empl_tipo_rol              ref_cursor;
          empl_rol                   ref_cursor;
          condi_rub                  ref_cursor;
          formula_rub                ref_cursor;
          reg                        ref_cursor;
          rubros_tipo_rol            ref_cursor;
          ln_cumple_condicion        varchar2(1);
          lv_ejecuta_rub             varchar2(1);
          lv_nombre_tabla            varchar2(50);
          lv_nombre_campo            varchar2(50);
          lv_orden                   varchar2(50);
          ln_valor_tab               number;
          lv_formula                 varchar2(200);
          ln_valor_formula           number;
          ln_existe                  number;
          lv_fecha                   varchar2(20);
          ln_resultado_formula       number(16,2);
          ln_rub_codigo              number;
          ln_rub_codigo_principal    number;

          lv_condicion_formula       varchar2(50);
          lv_error                   varchar2(500);
          ln_rub_sin_calcular        number;
          
      BEGIN
          begin
              select fecha_ultimo_rol
              into ld_fecha_ultimo_rol 
              from nom_tipos_de_rol 
              where tipo_rol=pn_tipo_rol
              and codigo_empresa=pn_codigo_empresa; 

          exception when no_data_found then 
              pv_error:='-p_genera_rol- No se puede encontrar tipo de rol Nro: ' || pn_tipo_rol;
              return;          
          when others then 
              pv_error:='-p_genera_rol- Error al tratar de obtener la fecha de generacion del ultimo Rol..'  || sqlerrm;
          end;
              
          if ld_fecha_ultimo_rol >= pd_fecha_rol then 
            pv_error:='-p_genera_rol- No se puede Generar Rol de Pagos con fecha menor al cierre del Rol.. ' ||
              ' Fecha de Ultimo Cierre: ' || ld_fecha_ultimo_rol;
            return;
          end if; 

              --almacena los a?os de servicio
          begin
                update nom_empleados 
                set anios_antiguedad=f_edad_anios(fecha_ingreso,pd_fecha_rol) --f_obtener_edad(fecha_ingreso,pd_fecha_rol)
                where fecha_salida is null
                and tipo_empleado=pn_tipo_empleado
                and codigo_empresa=pn_codigo_empresa;
          exception when others then 
                pv_error:='-p_genera_rol- Error al actualizara los a?os de servicio.. ' || sqlerrm;
                return;
          end;
              
          --verifica que exista creado el rubro que corresponde al impuesto a la renta
          begin
              select count(*) 
              into ln_existe_rub_imp_renta
              from nom_rubros 
              where rub_impuesto_renta=1;

              if NVL(ln_existe_rub_imp_renta,0)=0 then
                pv_error:='-p_genera_rol- No Existe configurado un rubro para impuesto a la renta ';
                  return;
              end if;
                  
              if ln_existe_rub_imp_renta>1 then
                pv_error:='-p_genera_rol- Existen ' || ln_existe_rub_imp_renta ||
                  ' Rubros marcados como impuesto a la renta... debe existir unicamente un rubro.';
                  return;
              end if;
          exception when others then 
            pv_error:='-p_genera_rol- Error al tratar de verficar el rubro para el impuesto a la renta.. ' || sqlerrm;
              return;
          end;

          --elimina el rol calculado mayor a la fecha de generacion del ultimo rol.
          begin
            delete from nom_rol_calculado 
            where fecha_rol>ld_fecha_ultimo_rol
            and tipo_rol=pn_tipo_rol
            and tipo_empleado=pn_tipo_empleado
            and codigo_empresa=pn_codigo_empresa;
          exception when others then 
              pv_error:='-p_genera_rol- Error al eliminar el rol calculado mayor a la fecha de generacion del ultimo rol... ';
              return;
          end;
          
          --CARGO CON 0 TODOS LOS EMPLEADOS QUE NO TIENEN VALORES EN LOS RUBROS CARGADO MANUALMENTE
          --ESTO SIRVE SOLAMENTE PARA Q SE IMPRIMAN TODOS LOS RUBORS EN LA SABANA DEL ROL
          pk_nominas.p_inserta_rub_manual_con_cero(Pn_codigo_empresa,
                                                   Pn_tipo_rol,
                                                   pn_tipo_empleado,
                                                   ld_fecha_ultimo_rol,
                                                   pv_error);
          IF pv_error is not null then
             pv_error:='-p_genera_rol- Error en rubros manuales: ' || pn_tipo_rol;
             return;          
          end if;    

          --inserta los rubros ingresados manualmente en el rol calculado.
          begin
              insert into nom_rol_calculado 
              select pn_codigo_usuario, codigo_empleado, rub_codigo, sum(valor) valor, pn_tipo_rol,   
              (select tipo_empleado from nom_empleados where codigo_empleado=r.codigo_empleado) tipo_empleado,
              pd_fecha_rol, pn_codigo_empresa
              from nom_rubros_empleados r
              where fecha>ld_fecha_ultimo_rol
              --and codigo_empleado=207
              group by codigo_empleado, rub_codigo, tipo_rol;
                  
              --agrega rubros que se ingresan manualmente a todos los empleados
              for rubros_tipo_rol in (
                    select r.* from 
                    nom_detalle_rub_tip_rol rr,
                    nom_rubros r
                    where tipo_rol=pn_tipo_rol
                    and rr.rub_codigo=r.rub_codigo                    
                    and rub_ingresa_valor=1 --1=ingresa valor manualmente
                    and r.rub_codigo not in (1) --el rubro 1 es el correspondiente a prestamos a empleados.
                    order by r.rub_codigo
              ) loop
                  for empl_rol in (select * 
                                    from nom_empleados 
                                    where tipo_empleado=pn_tipo_empleado
                                    and codigo_empresa=pn_codigo_empresa
                                    --and codigo_empleado in (5)
                                    and (fecha_salida is null
                                    or fecha_salida between (select trunc(pd_fecha_rol,'MM') from dual) 
                                                      and pd_fecha_rol)
                                    order by codigo_empleado
                  ) loop
                      select count(*)
                      into ln_existe
                      from nom_rol_calculado
                      where fecha_rol>ld_fecha_ultimo_rol
                      and codigo_empleado=empl_rol.codigo_empleado
                      AND TIPO_ROL=pn_tipo_rol
                      and rub_codigo=rubros_tipo_rol.rub_codigo
                      and codigo_empresa=pn_codigo_empresa;
                          
                      if ln_existe<=0 then 
                          --inserta datos con valores en cero.
                          begin
                              insert into nom_rol_calculado 
                              select pn_codigo_usuario, empl_rol.codigo_empleado,rubros_tipo_rol.rub_codigo, 0 valor, 
                              pn_tipo_rol,pn_tipo_empleado, pd_fecha_rol, pn_codigo_empresa FROM DUAL;
                          exception when others then
                            pv_error:='-p_genera_rol- Error al insertar insertar datos en cero de rubros que no tiene el empleado.'||sqlerrm;
                              return;
                          end;
                      end if; --ln_existe<=0
                      
                  end loop; --empl_rol
              end loop; --empl_tipo_rol       
                   
          exception when others then 
            pv_error:='-p_genera_rol- Error al ingresar los rubros que se ingresan manualmente al rol calculado ... '||sqlerrm;
              return;
          end;

          --inserta los rubros correspondientes a prestamos a empleados con el codigo de rubro 99
          begin
              insert into nom_rol_calculado 
              select pn_codigo_usuario, codigo_empleado,99 as rub_codigo,  
              NVL((select sum(total) 
              from nomina_credito_empleados c,
              nomina_tabla_cred t
              where c.codigo_credito=t.codigo_credito 
              and codigo_empleado=n.codigo_empleado
              and estado_credito not in ('A')
              and fecha_vence<=pd_fecha_rol
              and estado='P'),0) total, pn_tipo_rol,pn_tipo_empleado,pd_fecha_rol, pn_codigo_empresa 
              from nom_empleados n 
              where tipo_empleado=pn_tipo_empleado
              --and codigo_empleado in (207)
              and (fecha_salida is null
              or fecha_salida between (select trunc(pd_fecha_rol,'MM') from dual) 
                                and pd_fecha_rol)
              and codigo_empresa=pn_codigo_empresa
              order by codigo_empleado;
          exception when others then 
              pv_error:='-p_genera_rol- Error al ingresar rubros correspondientes a prestamos a empleados ... '||sqlerrm;
              return;
          end;
              
          ---obtiene los tipos de empleados para el tipo de rol
          for empl_tipo_rol in (
              select * from nom_tip_rol_x_tipo_emp
              where tipo_rol=pn_tipo_rol
              and tipo_empleado=pn_tipo_empleado
          ) loop
              --obtiene los empelados que pertenecen a tipo de empleado
              for empl_rol in ( select * 
                                from nom_empleados 
                                where tipo_empleado=empl_tipo_rol.tipo_empleado
                                and codigo_empresa=pn_codigo_empresa
                                and (fecha_salida is null
                                or fecha_salida between (select trunc(pd_fecha_rol,'MM') from dual) 
                                                  and pd_fecha_rol)
                                --and codigo_empleado in (5) --quitar
                                order by codigo_empleado)
              loop
                  --otiene los rubros correspondiente al rol para realizar los calculos
                  for rubros_rol in ( select a.orden_calculo,a.rub_codigo, 
                                             b.rub_descripcion,orden_imprime,b.rub_ingresa_valor, 
                                             b.rub_impuesto_renta
                                      from nom_detalle_rub_tip_rol a,
                                      nom_rubros b
                                      where a.tipo_rol=pn_tipo_rol
                                      and a.rub_codigo=b.rub_codigo
                                      and a.codigo_empresa=b.codigo_empresa
                                      and a.codigo_empresa=pn_codigo_empresa
                                      and b.rub_tiene_formula=1 --1=tiene formula
                                      --and b.rub_codigo=10 ----comentar esta linea
                                      order by a.orden_calculo
                  ) loop  
                    --verifica si el rubro cumple condiciones

                      lv_ejecuta_rub:='S';
                      ln_rub_codigo:=rubros_rol.rub_codigo;
                      ln_rub_codigo_principal:=rubros_rol.rub_codigo;

                      WHILE lv_ejecuta_rub='S' LOOP

                          P_EJECUTA_CONDICION_ROL(
                          pd_fecha_rol,
                          pn_tipo_rol,
                          empl_rol.codigo_empleado,
                          pn_tipo_empleado,
                          ln_rub_codigo,
                          pn_codigo_usuario,
                          pn_codigo_empresa,
                          ln_valor_formula,
                          lv_condicion_formula,
                          lv_error,
                          ln_rub_sin_calcular
                          );

                              if lv_error is not null then
                                  if ln_rub_sin_calcular<>0 and ln_rub_sin_calcular is not null then
                                      ln_rub_codigo:=ln_rub_sin_calcular;                                 
                                  else 
                                      pv_error:='Error en -p_ejecuta_condicion_rol- ' || lv_error;
                                      return;
                                  end if;
                              else
                                  ln_cumple_condicion:=lv_condicion_formula;

                                  if ln_rub_codigo_principal<>ln_rub_codigo then
                                      lv_ejecuta_rub:='S';
                                      ln_rub_codigo:=ln_rub_codigo_principal;
                                  else
                                      lv_ejecuta_rub:='N';
                                  end if;

                              end if; --reg.pv_error is not null

                      END LOOP; --lv_ejecuta_rub='S'
                      --********************************************

                      --=======================================================
                        --EJECUTA LOS RUBROS ESPECIALES ATADO AL EMPLEADO
                      --=======================================================
                      if ln_rub_codigo>=8 then
                        for c in (select rub_codigo
                                  from nom_empl_rubros_especial 
                                  where codigo_empleado=empl_rol.codigo_empleado
                                  and codigo_empresa=pn_codigo_empresa)
                        loop

                            lv_ejecuta_rub:='S';
                            ln_rub_codigo:=c.rub_codigo;
                            ln_rub_codigo_principal:=c.rub_codigo;
                            
                            P_EJECUTA_RUBROS_ESPECIALES(pd_fecha_rol,
                                                        pn_tipo_rol,
                                                        empl_rol.codigo_empleado,
                                                        pn_tipo_empleado,
                                                        ln_rub_codigo,
                                                        pn_codigo_usuario,
                                                        pn_codigo_empresa,
                                                        ln_valor_formula,
                                                        lv_error,
                                                        ln_rub_sin_calcular);
                            if pv_error is not null then
                                if ln_rub_sin_calcular<>0 and ln_rub_sin_calcular is not null then
                                    ln_rub_codigo:=ln_rub_sin_calcular;
                                else 
                                    pv_error:='Error en -p_ejecuta_formula_rol- ' || lv_error;
                                    return;
                                end if;
                            else
                                ---inserta los datos resultantes de la formula en el rol calculado
                                ln_resultado_formula:=NVL(ln_valor_formula,0);
                                                        
                                begin
                                  select count(*)
                                  into ln_existe 
                                  from nom_rol_calculado
                                  where codigo_empleado=empl_rol.codigo_empleado
                                  and rub_codigo=ln_rub_codigo
                                  and tipo_rol=pn_tipo_rol
                                  and tipo_empleado=pn_tipo_empleado
                                  and codigo_empresa=pn_codigo_empresa
                                  and fecha_rol=pd_fecha_rol;
                                exception when others then
                                    pv_error:='-p_genera_rol- No existe datos en rol calculado del empleado '||empl_rol.codigo_empleado||', Rubro: '||ln_rub_codigo||' '||sqlerrm;
                                    return;
                                end;  

                                if NVL(ln_existe,0)<=0 then 
                                    begin
                                        insert into nom_rol_calculado 
                                        select pn_codigo_usuario, 
                                        empl_rol.codigo_empleado,
                                        ln_rub_codigo,
                                        ln_resultado_formula,
                                        pn_tipo_rol,
                                        pn_tipo_empleado,
                                        pd_fecha_rol,
                                        pn_codigo_empresa
                                        from dual;
                                    exception when others then
                                        pv_error:='-p_genera_rol- Error al insertar los datos en la tabla rol calculado..'||' Rubro: '||ln_rub_codigo||sqlerrm;
                                        return;
                                    end;  
                                end if; --NVL(ln_existe,0)<=0

                                if ln_rub_codigo_principal<>ln_rub_codigo then
                                    lv_ejecuta_rub:='S';
                                    ln_rub_codigo:=ln_rub_codigo_principal;
                                else
                                    lv_ejecuta_rub:='N';
                                end if;

                            end if; --reg.pv_error is not null
                        end loop;  
                      end if;  
                        --=======================================================
                        --=======================================================

                      ---solo si cumple la condicion realiza la formula-------------------------
                      if ln_cumple_condicion='S' then
                          lv_ejecuta_rub:='S';
                          ln_rub_codigo:=rubros_rol.rub_codigo;
                          ln_rub_codigo_principal:=rubros_rol.rub_codigo;
                              
                          WHILE lv_ejecuta_rub='S' LOOP
                              ----ejecuta la formula
                              P_EJECUTA_FORMULA_ROL(
                              pd_fecha_rol,
                              pn_tipo_rol,
                              empl_rol.codigo_empleado,
                              pn_tipo_empleado,
                              ln_rub_codigo,
                              pn_codigo_usuario,
                              pn_codigo_empresa,
                              ln_valor_formula,
                              lv_error,
                              ln_rub_sin_calcular
                              );       
                                    
                              if pv_error is not null then
                                  if ln_rub_sin_calcular<>0 and ln_rub_sin_calcular is not null then
                                      ln_rub_codigo:=ln_rub_sin_calcular;
                                  else 
                                      pv_error:='Error en -p_ejecuta_formula_rol- ' || lv_error;
                                      return;
                                  end if;
                              else
                                  ---inserta los datos resultantes de la formula en el rol calculado
                                  ln_resultado_formula:=NVL(ln_valor_formula,0);
                                            
                                  begin
                                    select count(*)
                                    into ln_existe 
                                    from nom_rol_calculado
                                    where codigo_empleado=empl_rol.codigo_empleado
                                    and rub_codigo=ln_rub_codigo
                                    and tipo_rol=pn_tipo_rol
                                    and tipo_empleado=pn_tipo_empleado
                                    and codigo_empresa=pn_codigo_empresa
                                    and fecha_rol=pd_fecha_rol;
                                          
                                    if NVL(ln_existe,0)<=0 then 
                                        begin
                                            insert into nom_rol_calculado 
                                            select pn_codigo_usuario, 
                                            empl_rol.codigo_empleado,
                                            ln_rub_codigo,
                                            ln_resultado_formula,
                                            pn_tipo_rol,
                                            pn_tipo_empleado,
                                            pd_fecha_rol,
                                            pn_codigo_empresa
                                            from dual;
                                        exception when others then
                                            pv_error:='-p_genera_rol- Error al insertar los datos en rol calculado..Rubro:'||ln_rub_codigo||' Emp:'||empl_rol.codigo_empleado||'  '||sqlerrm;
                                            return;
                                        end;  
                                    end if; --NVL(ln_existe,0)<=0
                                  exception when others then
                                     pv_error:='-p_genera_rol- Error al insertar los datos en rol calculado..Rubro:'||' '||ln_rub_codigo||' Emp:'||empl_rol.codigo_empleado||'  '||sqlerrm;
                                      return;
                                  end;    

                                  if ln_rub_codigo_principal<>ln_rub_codigo then
                                      lv_ejecuta_rub:='S';
                                      ln_rub_codigo:=ln_rub_codigo_principal;
                                  else
                                      lv_ejecuta_rub:='N';
                                  end if;

                              end if; --reg.pv_error is not null
                          END LOOP; --hace formula
                      end if; --ln_cumple_condicion='S'
                  end loop; --rubros_rol    

          end loop; --empl_rol
        end loop; --empl_tipo_rol
        pv_mensaje:='Rol Generado Satisfactoriamente....';
      exception when others then
         pv_error:='-p_genera_rol- Ha ocurrido error '|| sqlerrm;
      end P_GENERA_ROL;

      
      --------------------------------------------------------
      PROCEDURE P_EJECUTA_CONDICION_ROL(
                                        pd_fecha_rol          IN date,
                                        pn_tipo_rol           IN NUMBER,
                                        pn_codigo_empleado    IN NUMBER,
                                        pn_tipo_empleado      IN NUMBER,
                                        pn_rub_codigo         IN NUMBER,
                                        pn_codigo_usuario     IN NUMBER,
                                        pn_codigo_empresa     IN NUMBER,
                                        pn_valor_formula      OUT NUMBER,
                                        pv_condicion_formula  OUT VARCHAR2,
                                        pv_error              OUT VARCHAR2,
                                        pn_rub_sin_calcular   OUT NUMBER
      )
      IS
          condicion_rub          ref_cursor;
          ln_valor_tab           NUMBER;
          lv_formula             varchar(100);
          ln_valor_formula       NUMBER;
          ln_existe              NUMBER;
          ln_tiene_formula       NUMBER;
          lv_fecha               varchar(20);
          ln_existe_rubro        NUMBER;
          lv_nombre_tabla        varchar2(50);
          lv_nombre_campo        varchar(50);
          lv_orden               varchar(4000);
          c_sqlstm integer;
          Ok       integer;
          
          
      begin
            lv_formula:='';

            --verifica que exista creado el rubro 
            begin
                select count(*) 
                into ln_existe_rubro
                from nom_rubros 
                where rub_codigo=pn_rub_codigo
                and codigo_empresa=pn_codigo_empresa;

                if NVL(ln_existe_rubro,0)=0 then
                    pv_error:='-p_ejecuta_condicion_rol- No Existe configurado el Rubro Nro: '||pn_rub_codigo;
                    return;
                end if;
            exception when others then 
                pv_error:='-p_ejecuta_condicion_rol- Error al tratar de verficar la existencia del Rubro.. ' || sqlerrm;
                return;
            end;    

            for condicion_rub in ( 
                  select * 
                  from nom_condicion_rubros
                  where rub_codigo=pn_rub_codigo
                  and codigo_empresa=pn_codigo_empresa
                  order by cond_orden 
            ) loop
                  pv_error:=null;                  
                  if length(trim(condicion_rub.cond_operador1)) > 0 then 
                     lv_formula:=lv_formula || condicion_rub.cond_operador1;
                  end if;
                                    
                  ------------forumula de VARIABLE -------
                  if condicion_rub.cond_tipo_dato1='I' then
                      begin
                        select valor  
                        into ln_valor_formula
                        from nom_variables
                        where nombre=trim(condicion_rub.cond_nombre_dato1);
                        
                        lv_formula:=lv_formula||ln_valor_formula;
                                          
                        if length(trim(condicion_rub.cond_operador2))>0 then
                            lv_formula:=lv_formula||trim(condicion_rub.cond_operador2);
                        end if;

                      exception when no_data_found then
                          pv_error:='-p_ejecuta_formula_rol- Variable: ' || trim(condicion_rub.cond_nombre_dato1) || ' no existe en tabla: nom_variables del Rubro: ' || pn_rub_codigo ;
                          return;
                      when others then
                          pv_error:='-p_ejecuta_condicion_rol- Error al extraer el valor de la formula ..' || sqlerrm;
                          return;
                      end;                              
                  end if;  
                  
                  ------------forumula de RUBRO -------
                  if condicion_rub.cond_tipo_dato1='R' then
                    --verifica si el rubro que se va obtener el dato tiene formula
              begin
                        select count(*)
                        into ln_tiene_formula
                        from nom_formulas_rubros
                        where rub_codigo=to_number(trim(condicion_rub.cond_nombre_dato1),'999')
                        and codigo_empresa=pn_codigo_empresa;
              exception when others then
                        pv_error:='-p_ejecuta_condicion_rol- Error al tratar de obtener el rubro que se va obtener el valor';
                        return; 
                      end;                            
                      
                      begin
                        select valor  
                        into ln_valor_formula
                        from nom_rol_calculado
                        where fecha_rol=pd_fecha_rol
                        and codigo_empleado=pn_codigo_empleado
                        and rub_codigo=to_number(trim(condicion_rub.cond_nombre_dato1),'999')
                        and tipo_rol=pn_tipo_rol
                        and tipo_empleado=pn_tipo_empleado
                        and codigo_empresa=pn_codigo_empresa;
                        
                        pn_rub_sin_calcular:=0;

                        if ln_valor_formula is null then 
                          if ln_tiene_formula=0 then 
                            --si no tiene formula pone el valor 0
                              ln_valor_formula:=0;
                          else
                            pv_error:='Rubro No se calcula todavia';
                              pn_rub_sin_calcular:=to_number(trim(condicion_rub.cond_nombre_dato1),'999');
                              return;
                          end if;
                        end if;
                                          
                        lv_formula:=lv_formula||ln_valor_formula;

                        if length(trim(condicion_rub.cond_operador2))>0 then
                            lv_formula:=lv_formula||trim(condicion_rub.cond_operador2);
                        end if;                                      
                      exception when others then
                        pv_error:='-p_ejecuta_condicion_rol- Error al extraer el valor del rubro de la tabla nom_rol_calculado' || sqlerrm;
                        return;
                      end;                              
                  end if;                      
                                                                
                  ------------formula de TABLA -----------
                  if condicion_rub.cond_tipo_dato1='T' then
                      lv_nombre_tabla:=''||trim(condicion_rub.cond_nombre_dato1);
                      lv_nombre_campo:=trim(condicion_rub.cond_nombre_campo1);
                        
                      delete from nom_ejecuta_comando 
                      where codigo_usuario=pn_codigo_usuario;
                                        
                      lv_orden := 'insert into nom_ejecuta_comando select ' ||
                               pn_codigo_usuario || ',' || lv_nombre_campo || ',' || lv_nombre_campo || 
                               ' from ' ||
                               lv_nombre_tabla || ' where codigo_empleado = ' || pn_codigo_empleado ||
                               ' and codigo_empresa=' || pn_codigo_empresa;
                                        
                      ---ejecuta el comando
                      begin
                          c_sqlstm := dbms_sql.open_cursor;
                          dbms_sql.parse ( c_sqlstm, lv_orden, 1 );
                          Ok := dbms_sql.execute ( c_sqlstm );
                          DBMS_SQL.CLOSE_CURSOR(c_sqlstm);
                      exception when others then
                        pv_error:='-p_ejecuta_condicion_rol- Error al ejecutar el comando de formula..'||lv_orden
                        ||' '|| sqlerrm;
                        return;
                      end;

                      --extrae el dato resultado de la ejecucion de la formula  
                      begin
                        select valor  
                        into ln_valor_formula
                        from nom_ejecuta_comando
                        where codigo_usuario=pn_codigo_usuario;
                                          
                        lv_formula:=lv_formula||ln_valor_formula;

                        if length(trim(condicion_rub.cond_operador2))>0 then
                            lv_formula:=lv_formula||trim(condicion_rub.cond_operador2);
                        end if;                                      

                      exception when others then
                        pv_error:='-p_ejecuta_condicion_rol- Error al extraer el valor de la formula..';
                        return;
                      end;
                        
                  end if; --condicion_rub.form_tipo_dato='T'
            end loop; --condicion_rub      
            --ejcuta la formula
            if length(trim(lv_formula))>0 then 
                delete from nom_ejecuta_comando 
                where codigo_usuario=pn_codigo_usuario;

                lv_orden := 'insert into nom_ejecuta_comando select ' ||
                         pn_codigo_usuario || ',0,' || 'case when ' || lv_formula
                         || ' then '|| chr(39) || 'S' || chr(39) || ' else ' || chr(39) || 'N' || chr(39) || ' end from dual' ;

                ---ejecuta el comando
                begin
                    c_sqlstm := dbms_sql.open_cursor;
                    dbms_sql.parse ( c_sqlstm, lv_orden, 1 );
                    Ok := dbms_sql.execute ( c_sqlstm );  
                    DBMS_SQL.CLOSE_CURSOR(c_sqlstm);
                exception when others then
                    pv_error:='-p_ejecuta_condicion_rol- Error al ejecutar la condicion de la formula en Rubro: ' || pn_rub_codigo 
                    || ' Comando: ' || lv_orden
                    ||' '|| sqlerrm;
                    return;
                end;
                                      
                --extrae el dato resultado de la ejecucion de la formula  
                begin
                  select texto
                  into pv_condicion_formula
                  from nom_ejecuta_comando
                  where codigo_usuario=pn_codigo_usuario;
                exception when others then
                  pv_error:='-p_ejecuta_condicion_rol- Error al extraer el valor del Resultado de la Formula..';
                  return;
                end;
            else
                --- si no existe formula en condicion. cumple
                pv_condicion_formula:='S';
            end if; -- length(lv_formula)>0
                        
      exception when others then
           pv_error:='-p_ejecuta_condicion_rol- Ha ocurrido error '|| sqlerrm;
      end p_ejecuta_condicion_rol;

      ------------------------------------------------------------------------------------         
      PROCEDURE P_EJECUTA_FORMULA_ROL (
                                        pd_fecha_rol              IN date,
                                        pn_tipo_rol               IN NUMBER,
                                        pn_codigo_empleado        IN NUMBER,
                                        pn_tipo_empleado          IN NUMBER,
                                        pn_rub_codigo             IN NUMBER,
                                        pn_codigo_usuario         IN NUMBER,
                                        pn_codigo_empresa         IN NUMBER,
                                        pn_valor_formula          OUT NUMBER,
                                        pv_error                  OUT varchar2,
                                        pn_rub_sin_calcular       OUT NUMBER
      )
      IS
          formula_rub                   ref_cursor;
          lv_nombre_tabla               varchar2(50);
          lv_nombre_campo               varchar2(50);
          ln_valor_tab                  NUMBER;
          lv_formula                    varchar2(400);
          ln_valor_formula              varchar2(400);
          ln_existe                     NUMBER;
          ln_tiene_formula              NUMBER;
          lv_fecha                      varchar2(20);
          ln_existe_rubro               NUMBER;
          lv_rub_formula_especial       varchar(100);
          lv_orden                      varchar2(4000);
          c_sqlstm                      integer;
          Ok                            integer;
          
      begin
            lv_formula:='';

            --verifica que exista creado el rubro 
            begin
                select count(*) 
                into ln_existe_rubro
                from nom_rubros 
                where rub_codigo=pn_rub_codigo
                and codigo_empresa=pn_codigo_empresa;

                if NVL(ln_existe_rubro,0)=0 then
                    pv_error:='-p_ejecuta_formula_rol- No Existe configurado el Rubro Nro: '||pn_rub_codigo;
                    return;
                end if;
            exception when others then 
                pv_error:='-p_ejecuta_formula_rol- Error al tratar de verficar la existencia del Rubro.. ' || sqlerrm;
                return;
            end;    

            for formula_rub in ( 
                  select * 
                  from nom_formulas_rubros
                  where rub_codigo=pn_rub_codigo
                  and codigo_empresa=pn_codigo_empresa
                  order by form_orden 
            ) loop
                  pv_error:=null;                  
                  if length(trim(formula_rub.form_operador1)) > 0 then 
                     lv_formula:=lv_formula || formula_rub.form_operador1;
                  end if;
                                    
                  ------------forumula de VARIABLE -------
                  if formula_rub.form_tipo_dato='I' then
                      begin
                        select valor  
                        into ln_valor_formula
                        from nom_variables
                        where nombre=trim(formula_rub.form_nombre_dato);
                        
                        if ln_valor_formula IS NULL then
                          pv_error:='-p_ejecuta_formula_rol- Variable: ' || trim(formula_rub.form_nombre_dato) || ' no existe en tabla: nom_variables del Rubro: ' || pn_rub_codigo ;
                          return;
                        end if;                 
                        lv_formula:=lv_formula||ln_valor_formula;
                                          
                        if length(trim(formula_rub.form_operador2))>0 then
                            lv_formula:=lv_formula||trim(formula_rub.form_operador2);
                        end if;
                      exception when others then
                        pv_error:='-p_ejecuta_formula_rol- Error al extraer el valor de la formula..' || sqlerrm;
                        return;
                      end;                              
                  end if;           

                  ------------forumula de RUBRO -------
                  if formula_rub.form_tipo_dato='R' then
                      --verifica si el rubro que se va obtener el dato tiene formula
                      begin
                        select count(*)
                        into ln_tiene_formula
                        from nom_formulas_rubros
                        where rub_codigo=to_number(trim(formula_rub.form_nombre_dato),'999')
                        and codigo_empresa=pn_codigo_empresa;
                      exception when others then
                        pv_error:='-p_ejecuta_formula_rol- Error al tratar de obtener el rubro que se va obtener el valor';
                        return; 
                      end;                            
                      
                      begin
                        begin
                          select trim(to_char(nvl(valor,0),'999990.00'))
                          into ln_valor_formula
                          from nom_rol_calculado
                          where fecha_rol=pd_fecha_rol
                          and codigo_empleado=pn_codigo_empleado
                          and rub_codigo=to_number(trim(formula_rub.form_nombre_dato),'999')
                          and tipo_rol=1--pordefecto para q saque los valores
                          and tipo_empleado=pn_tipo_empleado
                          and codigo_empresa=pn_codigo_empresa;
                        exception when no_data_found then
                          ln_valor_formula:=0;
                        end;
                                                    
                        pn_rub_sin_calcular:=0;

                        if ln_valor_formula IS NULL then 
                          if ln_tiene_formula=0 then 
                            --si no tiene formula pone el valor 0
                              ln_valor_formula:=0;
                          else
                            pv_error:='Rubro No se calcula todavia';
                              pn_rub_sin_calcular:=to_number(trim(formula_rub.form_nombre_dato),'999');
                              return;
                          end if;
                        end if;
                                          
                        lv_formula:=lv_formula||ln_valor_formula;

                        if length(trim(formula_rub.form_operador2))>0 then
                            lv_formula:=lv_formula||trim(formula_rub.form_operador2);
                        end if;                                      
                      exception when others then
                        pv_error:='-p_ejecuta_formula_rol- Error al extraer el valor del rubro de la tabla nom_rol_calculado.. ' || sqlerrm;
                        return;
                      end;                              
                  end if;                      
                                                                
                  ------------formula de TABLA -----------
                  if formula_rub.form_tipo_dato='T' then
                      lv_nombre_tabla:=''||trim(formula_rub.form_nombre_dato);
                      lv_nombre_campo:=trim(formula_rub.form_nombre_campo);
                        
                      delete from nom_ejecuta_comando 
                      where codigo_usuario=pn_codigo_usuario;
                                        
                      lv_orden := 'insert into nom_ejecuta_comando select ' ||
                               pn_codigo_usuario || ',' || lv_nombre_campo || ',' || lv_nombre_campo ||
                               ' from ' ||
                               lv_nombre_tabla || ' where codigo_empleado = ' || pn_codigo_empleado ||
                               ' and codigo_empresa=' || pn_codigo_empresa;
                                        
                      ---ejecuta el comando
                      begin
                          c_sqlstm := dbms_sql.open_cursor;
                          dbms_sql.parse ( c_sqlstm, lv_orden, 1 );
                          Ok := dbms_sql.execute ( c_sqlstm );
                          DBMS_SQL.CLOSE_CURSOR(c_sqlstm);
                      exception when others then
                          pv_error:='-p_ejecuta_formula_rol- Error al ejecutar el comando de formula.. Rubro: '|| formula_rub.rub_codigo 
                          || ' comando: ' || lv_orden
                          ||' '|| sqlerrm;
                          return;
                      end;

                                        
                      --extrae el dato resultado de la ejecucion de la formula  
                      begin
                        select valor  
                        into ln_valor_formula
                        from nom_ejecuta_comando
                        where codigo_usuario=pn_codigo_usuario;
                                          
                        lv_formula:=lv_formula||ln_valor_formula;

                        if length(trim(formula_rub.form_operador2))>0 then
                            lv_formula:=lv_formula||trim(formula_rub.form_operador2);
                        end if;                                      

                      exception when others then
                        pv_error:='-p_ejecuta_formula_rol- Error al extraer el valor de la formula..';
                        return;
                      end;
                        
                  end if; --formula_rub.form_tipo_dato='T'
            end loop; --formula_rub      
            
            --=============================================
            --=============================================
              --=============================                
            delete nom_ejecuta_comando 
            where codigo_usuario=pn_codigo_usuario;

            lv_orden := 'insert into nom_ejecuta_comando select ' ||
                     pn_codigo_usuario || ',' || lv_formula || ',' || lv_formula ||' from dual';
                         
            ---ejecuta el comando
            begin
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, lv_orden, 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                DBMS_SQL.CLOSE_CURSOR(c_sqlstm);
            exception when others then
                pv_error:='-p_ejecuta_formula_rol- Error al ejecutar el comando de formula.. Rubro: '|| pn_rub_codigo 
                || ' comando: ' || lv_orden
                ||' '|| sqlerrm;
                return;
            end;
                
                                            
            --extrae el dato resultado de la ejecucion de la formula  
            begin
              select valor  
              into pn_valor_formula
              from nom_ejecuta_comando
              where codigo_usuario=pn_codigo_usuario;
            exception when others then
              pv_error:='-p_ejecuta_formula_rol- Error al extraer el valor del Resultado de la Formula..';
              return;
            end;
                         
      exception when others then
           pv_error:='-p_ejecuta_formula_rol- Ha ocurrido error '|| sqlerrm;
      end P_EJECUTA_FORMULA_ROL;
      
      --==============================================      
      --==============================================
      
      PROCEDURE P_EJECUTA_RUBROS_ESPECIALES ( pd_fecha_rol              IN date,
                                              pn_tipo_rol               IN NUMBER,
                                              pn_codigo_empleado        IN NUMBER,
                                              pn_tipo_empleado          IN NUMBER,
                                              pn_rub_codigo             IN NUMBER,
                                              pn_codigo_usuario         IN NUMBER,
                                              pn_codigo_empresa         IN NUMBER,
                                              pn_valor_formula          OUT NUMBER,
                                              pv_error                  OUT varchar2,
                                              pn_rub_sin_calcular       OUT NUMBER)
      IS
          formula_rub                   ref_cursor;
          lv_nombre_tabla               varchar2(50);
          lv_nombre_campo               varchar2(50);
          ln_valor_tab                  NUMBER;
          lv_formula                    varchar2(1000);
          ln_valor_formula              varchar2(1000);
          ln_existe                     NUMBER;
          ln_tiene_formula              NUMBER;
          lv_fecha                      varchar2(20);
          ln_existe_rubro               NUMBER;
          lv_rub_formula_especial       varchar(1000);
          lv_orden                      varchar2(4000);
          c_sqlstm                      integer;
          Ok                            integer;
          
      begin
            lv_formula:='';

            --verifica que exista creado el rubro 
            begin
                select count(*) 
                into ln_existe_rubro
                from nom_rubros 
                where rub_codigo=pn_rub_codigo
                and codigo_empresa=pn_codigo_empresa;

                if NVL(ln_existe_rubro,0)=0 then
                    pv_error:='-p_ejecuta_formula_rol- No Existe configurado el Rubro Nro: '||pn_rub_codigo;
                    return;
                end if;
            exception when others then 
                pv_error:='-p_ejecuta_formula_rol- Error al tratar de verficar la existencia del Rubro.. ' || sqlerrm;
                return;
            end;    

            for formula_rub in ( 
                  select * 
                  from nom_formulas_rubros
                  where rub_codigo=pn_rub_codigo
                  and codigo_empresa=pn_codigo_empresa
                  order by form_orden 
            ) loop
                  pv_error:=null;                  
                  if length(trim(formula_rub.form_operador1)) > 0 then 
                     lv_formula:=lv_formula || formula_rub.form_operador1;
                  end if;
                                    
                  ------------forumula de VARIABLE -------
                  if formula_rub.form_tipo_dato='I' then
                      begin
                        select trim(to_char(nvl(valor,0),'999990.00'))  
                        into ln_valor_formula
                        from nom_variables
                        where nombre=trim(formula_rub.form_nombre_dato);
                        
                        if ln_valor_formula IS NULL then
                          pv_error:='-p_ejecuta_formula_rol- Variable: ' || trim(formula_rub.form_nombre_dato) || ' no existe en tabla: nom_variables del Rubro: ' || pn_rub_codigo ;
                          return;
                        end if;                 
                        lv_formula:=lv_formula||ln_valor_formula;
                                          
                        if length(trim(formula_rub.form_operador2))>0 then
                            lv_formula:=lv_formula||trim(formula_rub.form_operador2);
                        end if;
                      exception when others then
                        pv_error:='-p_ejecuta_formula_rol- Error al extraer el valor de la formula..' || sqlerrm;
                        return;
                      end;                              
                  end if;           

                  ------------forumula de RUBRO -------
                  if formula_rub.form_tipo_dato='R' then
                      --verifica si el rubro que se va obtener el dato tiene formula
                      begin
                        select count(*)
                        into ln_tiene_formula
                        from nom_formulas_rubros
                        where rub_codigo=to_number(trim(formula_rub.form_nombre_dato),'999')
                        and codigo_empresa=pn_codigo_empresa;
                      exception when others then
                        pv_error:='-p_ejecuta_formula_rol- Error al tratar de obtener el rubro que se va obtener el valor';
                        return; 
                      end;                            
                      
                      begin
                        select trim(to_char(nvl(valor,0),'999990.00'))
                        into ln_valor_formula
                        from nom_rol_calculado
                        where fecha_rol=pd_fecha_rol
                        and codigo_empleado=pn_codigo_empleado
                        and rub_codigo=to_number(trim(formula_rub.form_nombre_dato),'999')
                        and tipo_rol=pn_tipo_rol
                        and tipo_empleado=pn_tipo_empleado
                        and codigo_empresa=pn_codigo_empresa;
                        
                        pn_rub_sin_calcular:=0;

                        if ln_valor_formula IS NULL then 
                          if ln_tiene_formula=0 then 
                            --si no tiene formula pone el valor 0
                              ln_valor_formula:=0;
                          else
                            pv_error:='Rubro No se calcula todavia';
                              pn_rub_sin_calcular:=to_number(trim(formula_rub.form_nombre_dato),'999');
                              return;
                          end if;
                        end if;
                                          
                        lv_formula:=lv_formula||ln_valor_formula;

                        if length(trim(formula_rub.form_operador2))>0 then
                            lv_formula:=lv_formula||trim(formula_rub.form_operador2);
                        end if;                                      
                      exception when others then
                        pv_error:='-p_ejecuta_formula_rol- Error al extraer el valor del rubro de la tabla nom_rol_calculado.. ' || sqlerrm;
                        return;
                      end;                              
                  end if;                      
                                                                
                  ------------formula de TABLA -----------
                  if formula_rub.form_tipo_dato='T' then
                      lv_nombre_tabla:=''||trim(formula_rub.form_nombre_dato);
                      lv_nombre_campo:=trim(formula_rub.form_nombre_campo);
                        
                      delete from nom_ejecuta_comando 
                      where codigo_usuario=pn_codigo_usuario;
                                        
                      lv_orden := 'insert into nom_ejecuta_comando select ' ||
                               pn_codigo_usuario || ',' || lv_nombre_campo || ',' || lv_nombre_campo ||
                               ' from ' ||
                               lv_nombre_tabla || ' where codigo_empleado = ' || pn_codigo_empleado ||
                               ' and codigo_empresa=' || pn_codigo_empresa;
                                        
                      ---ejecuta el comando
                      begin
                          c_sqlstm := dbms_sql.open_cursor;
                          dbms_sql.parse ( c_sqlstm, lv_orden, 1 );
                          Ok := dbms_sql.execute ( c_sqlstm );
                          DBMS_SQL.CLOSE_CURSOR(c_sqlstm);
                      exception when others then
                          pv_error:='-p_ejecuta_formula_rol- Error al ejecutar el comando de formula.. Rubro: '|| formula_rub.rub_codigo 
                          || ' comando: ' || lv_orden
                          ||' '|| sqlerrm;
                          return;
                      end;

                                        
                      --extrae el dato resultado de la ejecucion de la formula  
                      begin
                        select valor  
                        into ln_valor_formula
                        from nom_ejecuta_comando
                        where codigo_usuario=pn_codigo_usuario;
                                          
                        lv_formula:=lv_formula||ln_valor_formula;

                        if length(trim(formula_rub.form_operador2))>0 then
                            lv_formula:=lv_formula||trim(formula_rub.form_operador2);
                        end if;                                      

                      exception when others then
                        pv_error:='-p_ejecuta_formula_rol- Error al extraer el valor de la formula..';
                        return;
                      end;
                        
                  end if; --formula_rub.form_tipo_dato='T'
            end loop; --formula_rub      
            
            --=============================================
            --=============================================
            delete nom_ejecuta_comando 
            where codigo_usuario=pn_codigo_usuario;

            lv_orden := 'insert into nom_ejecuta_comando select ' ||
                     pn_codigo_usuario || ',' || lv_formula || ',' || lv_formula ||' from dual';
            
            ---ejecuta el comando
            begin
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, lv_orden, 1 );
                Ok := dbms_sql.execute ( c_sqlstm );
                DBMS_SQL.CLOSE_CURSOR(c_sqlstm);
            exception when others then
                pv_error:='-p_ejecuta_formula_rol- Error al ejecutar el comando de formula.. Rubro: '|| pn_rub_codigo 
                || ' comando: ' || lv_orden
                ||' '|| sqlerrm;
                return;
            end;
                
                                            
            --extrae el dato resultado de la ejecucion de la formula  
            begin
              select valor  
              into pn_valor_formula
              from nom_ejecuta_comando
              where codigo_usuario=pn_codigo_usuario;
            exception when others then
              pv_error:='-p_ejecuta_formula_rol- Error al extraer el valor del Resultado de la Formula..';
              return;
            end;
                         
      exception when others then
           pv_error:='-p_ejecuta_formula_rol- Ha ocurrido error '|| sqlerrm;
      end P_EJECUTA_RUBROS_ESPECIALES;
      
      --==============================================      
      --==============================================
            
      Procedure F_GEN_LUGARES (pv_filtro varchar,
                               C_LUGARES out ref_cursor)        

      AS
      BEGIN
        OPEN C_LUGARES FOR
            SELECT PROVINCIA || '-' ||  CIUDAD || '-' ||PARROQUIA DESCRIPCION,
            lpad(to_char(codigo_pais),2,'0') || lpad(to_char(codigo_provincia),2,'0') || 
            lpad(to_char(codigo_ciudad),2,'0')  || TRIM(to_char(codigo_parroquia,'09')) codigo
            FROM vista_lugares
            where UPPER(pais || ' ' ||
                   provincia || ' ' ||
                      ciudad || ' ' ||
                   parroquia) 
              LIKE UPPER ( '%' ||(pv_filtro) ||'%' )ORDER BY descripcion;
      END F_GEN_LUGARES;
      
      
      Procedure P_CONSULTA_EMPLEADOS(c_consulta out ref_cursor)
      AS
      BEGIN
        OPEN c_consulta FOR
          SELECT * FROM NOM_EMPLEADOS where fecha_salida is null ORDER BY codigo_empleado;
      END P_CONSULTA_EMPLEADOS;
      
      Procedure P_MANT_TABLAS_COMUNES(pv_accion in out varchar,
                                      pn_codigo_tabla number,
                                      pv_descripcion_tabla varchar,
                                      pn_codigo_campo number,
                                      pv_descripcion_campo varchar,
                                      pv_mensaje out varchar,
                                      pv_error out varchar)
        AS
          LN_EXISTE       number(4):=0;
        begin
          IF PV_ACCION='GRABAR' THEN
                   SELECT nvl(COUNT(*),0)
                   INTO LN_EXISTE
                   FROM  NOM_TABLAS_COMUNES
                   WHERE CODIGO_TABLA = PN_CODIGO_TABLA
                   AND CODIGO_CAMPO= PN_CODIGO_CAMPO;           

                   IF LN_EXISTE>0 THEN --MODIFICA
                       UPDATE NOM_TABLAS_COMUNES
                       SET  CODIGO_TABLA        = PN_CODIGO_TABLA,
                            DESCRIPCION_TABLA   = PV_DESCRIPCION_TABLA,
                            CODIGO_CAMPO        = PN_CODIGO_CAMPO,
                            DESCRIPCION_CAMPO   = PV_DESCRIPCION_CAMPO
                       WHERE CODIGO_TABLA=PN_CODIGO_TABLA
                       AND CODIGO_CAMPO = PN_CODIGO_CAMPO;
                       Pv_Mensaje:='Registro Actualizado Satisfactoriamente...';
                       return;
                   END IF;

                   IF LN_EXISTE<=0 THEN --SIGNIFICA QUE SE CREA POR PRIMERA VEZ EL REGISTRO
                       INSERT INTO
                       NOM_TABLAS_COMUNES
                       VALUES (PN_CODIGO_TABLA,
                              PV_DESCRIPCION_TABLA,
                              PN_CODIGO_CAMPO,
                              PV_DESCRIPCION_CAMPO,'',0                                                                                   
                              );
                        Pv_Mensaje:='Datos guardados Satisfactoriamente';

                   END IF;
                END IF; --GRABAR

                IF PV_ACCION='ELIMINAR' THEN
                  DELETE from  NOM_TABLAS_COMUNES
                  WHERE CODIGO_CAMPO = PN_CODIGO_CAMPO
                  AND CODIGO_TABLA   = PN_CODIGO_TABLA;

                   Pv_Mensaje:='Registro eliminado Satisfactoriamente';
                END IF; --ELIMINAR
            EXCEPTION WHEN OTHERS THEN
                Pv_Error:=sqlerrm;
        end P_MANT_TABLAS_COMUNES;
        
        
        Procedure P_GRABA_RUBROS_ESPECIALES_EMPL (
                                          pn_codigo_empresa number,
                                          pn_codigo_empleado NUMBER,
                                          pn_rub_codigo NUMBER,
                                          pv_rub_tipo_pago varchar,
                                          pv_rub_formula varchar,
                                          pv_solicitud varchar,
                                          pv_mensaje out varchar,
                                          pv_error out varchar)
        AS
          ln_existe   NUMBER;
        BEGIN
          
            IF pv_solicitud = 'GRABAR' THEN
                 BEGIN
                    SELECT NVL(count(*),0) into ln_existe  FROM nom_empl_rubros_especial
                    WHERE codigo_empleado = pn_codigo_empleado
                    AND rub_codigo = pn_rub_codigo;
                 EXCEPTION
                  WHEN others THEN
                   pv_error:='PROCEDIMIENTO : p_graba_rubros_especiales_empl<br> Error al Buscar el Registro: ' || sqlerrm;
                   RETURN;
                 END;
                  IF ln_existe=0 THEN
                         BEGIN---INGRESAMOS LA INFORMACION
                            INSERT INTO nom_empl_rubros_especial
                            VALUES(
                                   pn_codigo_empresa,--   codigo_empresa NUMBER NOT NULL,
                                   pn_codigo_empleado,--   codigo_empleado NUMBER(10,0) NOT NULL,
                                   pn_rub_codigo,--   rub_codigo NUMBER NOT NULL,
                                   pv_rub_tipo_pago,--   rub_tipo_pago VARCHAR(1),
                                   pv_rub_formula--   rub_formula VARCHAR(20),
                                   );
                             pv_mensaje := 'La Informacon se Ingreso Exitosamente...';
                          EXCEPTION
                            WHEN no_data_found THEN
                              pv_error:='PROCEDIMIENTO : p_graba_rubros_especiales_empl<br> Error al INGRESAR la Informacion en la tabla --nom_empl_rubros_especial-- : ' || sqlerrm;
                              RETURN;
                           END;
                    ELSE
                      BEGIN
                            UPDATE nom_empl_rubros_especial
                            SET rub_tipo_pago = pv_rub_tipo_pago,--   rub_tipo_pago VARCHAR(1),
                                rub_formula = pv_rub_formula--   rub_formula VARCHAR(20),
                            WHERE codigo_empleado = pn_codigo_empleado
                            AND rub_codigo = pn_rub_codigo;
                            pv_mensaje := 'La Informacon se Actualizo Exitosamente...';
                        EXCEPTION
                        WHEN no_data_found THEN
                          pv_error:='PROCEDIMIENTO : p_graba_rubros_especiales_empl<br> Error al ACTUALIZAR la Informacion en la tabla --nom_empl_rubros_especial-- : ' || sqlerrm;
                          RETURN;
                        END;
                    END IF;
            ELSE
              BEGIN
                    DELETE FROM nom_empl_rubros_especial
                    WHERE codigo_empleado = pn_codigo_empleado
                    AND rub_codigo = pn_rub_codigo;
                    pv_mensaje := 'La Informacon se Elimino Exitosamente...';
                 EXCEPTION
                  WHEN no_data_found THEN
                    pv_error:='PROCEDIMIENTO : p_graba_rubros_especiales_empl<br> Error al ELIMINAR la Informacion en la tabla --nom_empl_rubros_especial-- : ' || sqlerrm;
                    RETURN;
                 END;   
            END IF;
         
        EXCEPTION
        WHEN OTHERS THEN
          pv_error:='PROCEDIMIENTO : p_graba_rubros_especiales_empl<br> Error general: ' || sqlerrm;
        END P_GRABA_RUBROS_ESPECIALES_EMPL;
        
        Procedure P_BUSCA_EMPLEADOS (
                          pv_filtro varchar,
                          pv_tipo_busqueda varchar,
                          c_errores out ref_cursor,
                          c_busca_emp out ref_cursor)         
        AS
            lv_error      varchar2(300);
        BEGIN
          IF pv_tipo_busqueda = 'COD' THEN
                  open c_busca_emp for
                      select * from NOM_EMPLEADOS
                      where codigo_empleado=to_number(pv_filtro) AND FECHA_SALIDA IS NULL;
                            
                  open c_errores for
                    select 'ok' from dual;
          END IF;

          IF pv_tipo_busqueda = 'CED' THEN
              open c_busca_emp for
                      select * from NOM_EMPLEADOS
                      where numero_identificacion=pv_filtro AND FECHA_SALIDA IS NULL;
                            
                  open c_errores for
                    select 'ok' from dual;
          END IF;

          IF pv_tipo_busqueda = 'APE' THEN --Busca por fechas
              open c_busca_emp for
                   select * from nom_empleados
                     where mcli_apellido_pat || mcli_apellido_mat || mcli_nombres like pv_filtro || '%' AND FECHA_SALIDA IS NULL;         
                    
                  open c_errores for
                    select 'ok' from dual;
          END IF;

          if lv_error is not null then
            open c_errores for 
            select lv_error from dual;
          end if;      
        EXCEPTION WHEN others THEN
          lv_error:='-p_busca_empleados- Error general<br> ' || sqlerrm;
          open c_errores for 
          select lv_error from dual;
        END P_BUSCA_EMPLEADOS;
        
        Procedure P_BUSCA_CARGOS (        
                              pv_filtro varchar,
                              pn_codigo_empresa number,
                              c_errores out ref_cursor,
                              c_cargos out ref_cursor)
        AS
            lv_error      varchar2(300);
        BEGIN
              open c_cargos for
                  SELECT * FROM ACT_CARGOS
                  WHERE descripcion like upper('%'|| pv_filtro ||'%')
                  and CODIGO_EMPRESA=pn_codigo_empresa
                  ORDER BY CODIGO_CARGO;
                        
              open c_errores for
                select 'ok' from dual;
        EXCEPTION
        WHEN others THEN
              lv_error:='-p_busca_cargos- Error general<br> ' || sqlerrm;
              open c_errores for 
              select lv_error from dual;
        END P_BUSCA_CARGOS;
        
        
        Procedure P_BUSCA_CREDITOS_EMP (        
                  pv_filtro varchar,
                  pn_codigo_empresa number,
                  pd_fecha_inicial date,
                  pd_fecha_final date,
                  pv_tipo_busqueda varchar,
                  c_errores out ref_cursor,
                  c_busca_cred out ref_cursor,
                  c_busca_cred_det out ref_cursor)
        AS
            lv_error      varchar2(300);
        BEGIN
          IF pv_tipo_busqueda = 'CE' THEN--Busca por Codigo del Empleado
                  open c_busca_cred for
                      select nc.*,
                     (select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
                      from nom_empleados
                      where codigo_empleado=nc.codigo_empleado) nombre_empleado 
                      from nomina_credito_empleados nc
                      where nc.codigo_empleado= to_number(pv_filtro)
                      and nc.codigo_empresa = pn_codigo_empresa
                      order by nc.codigo_credito;
                        
                  open c_errores for
                    select 'ok' from dual;
            END IF;

          IF pv_tipo_busqueda = 'NC' THEN --Busca por Numero de Creditos
              open c_busca_cred for
                      select nc.*,
                     (select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
                      from nom_empleados
                      where codigo_empleado=nc.codigo_empleado) nombre_empleado 
                      from nomina_credito_empleados nc
                      where nc.codigo_credito= to_number(pv_filtro)
                      and nc.codigo_empresa = pn_codigo_empresa
                      order by nc.codigo_credito;
                        
                  open c_errores for
                    select 'ok' from dual;
            END IF;

          IF pv_tipo_busqueda = 'FE' THEN --Busca por fechas
              open c_busca_cred for
                   select nc.*,
                     (select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
                      from nom_empleados
                      where codigo_empleado=nc.codigo_empleado) nombre_empleado
                     from nomina_credito_empleados nc
                      where nc.fecha_credito BETWEEN pd_fecha_inicial and pd_fecha_final
                      and nc.codigo_empresa = pn_codigo_empresa
                      order by nc.codigo_credito;         
                
                  open c_errores for
                    select 'ok' from dual;
            END IF;
            
            IF pv_tipo_busqueda = 'CD' THEN --Busca Cabecera y detalle de los Credito
              open c_busca_cred for
                   select nc.*,
                     (select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres 
                      from nom_empleados
                      where codigo_empleado=nc.codigo_empleado) nombre_empleado,
                      
                      (select numero_identificacion
                      from nom_empleados
                      where codigo_empleado=nc.codigo_empleado) numero_identificacion 
                       
                     from nomina_credito_empleados nc
                      where nc.codigo_credito= to_number(pv_filtro)
                      and nc.codigo_empresa = pn_codigo_empresa
                      order by nc.codigo_credito;        
                
                open c_busca_cred_det for
                   select * from nomina_tabla_cred
                     where codigo_credito = to_number(pv_filtro)
                     order by numero_cuotas;
                
                
                  open c_errores for
                    select 'ok' from dual;
            END IF;                        

        EXCEPTION
        WHEN others THEN
              lv_error:='-p_busca_creditos_emp- Error general<br> ' || sqlerrm;
              open c_errores for 
              select lv_error from dual;
        END P_BUSCA_CREDITOS_EMP;
        
        
        Procedure P_BUSCA_RUBROS_INGRESOS(
                                pn_codigo_empresa number,
                                C_CONSULTA out ref_cursor)
        AS        
        begin
             OPEN C_CONSULTA for
                SELECT * FROM NOM_RUBROS
                WHERE rub_tipo='I'
                and rub_tiene_formula=1
                and CODIGO_EMPRESA = 1
                ORDER BY RUB_CODIGO;
        END P_BUSCA_RUBROS_INGRESOS;
        
        
        Procedure P_LST_PERIODICIDAD (
                  pn_empresa number,
                  c_periodicidad out ref_cursor)
        AS
        BEGIN
         OPEN c_periodicidad FOR 
              SELECT * FROM cred_periodicidad
              WHERE codigo_empresa=pn_empresa
              order by dias;
        END P_LST_PERIODICIDAD;
        
        
        Procedure P_GRABA_CREDITOS_EMPLEADOS (        
                      pn_codigo_credito in out number,
                      pn_codigo_empleado number,
                      pd_fecha_credito date,
                      pn_monto_solicitado number,
                      pn_plazo_meses number,
                      pv_periodicidad varchar,
                      pv_observaciones varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empresa number,
                      pn_codigo_sucursal number,
                      pv_codigo_terminal varchar,
                      pv_estado_credito varchar,
                      pv_solicitud varchar,
                      pv_mensaje out varchar,
                      pv_error out varchar)
        AS
          ln_existe     number;
          ln_codigo_credito number;
        BEGIN
          
            IF pv_solicitud = 'GRABAR' THEN
                 BEGIN
                    SELECT count(*) 
                    into ln_existe  
                    FROM nomina_credito_empleados
                    WHERE codigo_credito = pn_codigo_credito
                    AND codigo_empleado = pn_codigo_empleado
                    AND codigo_empresa = pn_codigo_empresa;
                 EXCEPTION
                  WHEN others THEN
                   pv_error:='PROCEDIMIENTO : p_graba_creditos_empleados<br> Error al Buscar el Registro: ' || sqlerrm;
                   RETURN;
                 END;
                  IF ln_existe=0 THEN                    
                      SELECT count(codigo_credito)+ 1 into ln_codigo_credito
                      from nomina_credito_empleados;
                    
                         BEGIN---INGRESAMOS LA INFORMACION
                            INSERT INTO nomina_credito_empleados
                            VALUES(
                                   ln_codigo_credito,-- number NOT NULL,
                                   pn_codigo_empleado,-- number,
                                   pd_fecha_credito,-- DATE,
                                   pn_monto_solicitado,--number(10,2),
                                   pn_plazo_meses,-- number,
                                   pv_periodicidad,-- VARCHAR(2),
                                   pv_observaciones,-- VARCHAR(500),
                                   sysdate,--fecha_sistema date WITHOUT TIME ZONE,
                                   pn_codigo_usuario,-- number(4,0),
                                   pn_codigo_empresa,-- number(4,0),
                                   pn_codigo_sucursal,-- number(4,0),
                                   pv_codigo_terminal,-- VARCHAR(100),
                                   pv_estado_credito-- VARCHAR(1),
                                   );
                                   pn_codigo_credito := ln_codigo_credito;----retorno el Codigo del Credito
                             pv_mensaje := 'El Credito se Guardo Exitosamente con el Nro: ' || ln_codigo_credito;
                          EXCEPTION
                            WHEN no_data_found THEN
                              pv_error:='PROCEDIMIENTO : p_graba_creditos_empleados<br> Error al INGRESAR la Informacion en la tabla --nomina_credito_empleados-- : ' || sqlerrm;
                              RETURN;
                           END;
                    ELSE
                    
                        BEGIN---ELIMINA LA INFORMACION DEL DETALLE DE CREDITO
                          DELETE FROM nomina_tabla_cred
                          WHERE codigo_credito = pn_codigo_credito
                          AND codigo_empresa = pn_codigo_empresa;
                        EXCEPTION
                          WHEN no_data_found THEN
                          pv_error:='PROCEDIMIENTO : p_graba_creditos_empleados<br> Error al ELIMINAR el detalle del Credito --nomina_tabla_cred-- : ' || sqlerrm;
                          RETURN;
                        END;  
                          
                      BEGIN
                            UPDATE nomina_credito_empleados
                            SET  fecha_credito =  pd_fecha_credito,-- DATE,
                                 monto_solicitado = pn_monto_solicitado,--number(10,2),
                                 plazo =  pn_plazo_meses,-- number,
                                 periodicidad = pv_periodicidad,-- VARCHAR(2),
                                 observaciones = pv_observaciones,-- VARCHAR(500),
                                 codigo_usuario = pn_codigo_usuario,-- number(4,0),
                                 estado_credito = pv_estado_credito-- VARCHAR(1),
                            WHERE codigo_credito = pn_codigo_credito
                        AND codigo_empleado = pn_codigo_empleado
                        AND codigo_empresa = pn_codigo_empresa;
                            pv_mensaje := 'Credito Actualizado Exitosamente...';
                        EXCEPTION
                        WHEN no_data_found THEN
                          pv_error:='PROCEDIMIENTO : p_graba_creditos_empleados<br> Error al ACTUALIZAR la Informacion en la tabla --nomina_credito_empleados-- : ' || sqlerrm;
                          RETURN;
                        END;
                    END IF;
            ELSE  --anula
              BEGIN
                    select count(*) 
                    into ln_existe
                    from nomina_tabla_cred 
                    where codigo_credito=1 
                    and estado='C';
              
                    if ln_existe > 0 then 
                      pv_error:='PROCEDIMIENTO : p_graba_creditos_empleados<br> No se puede elminar credito con cuotas canceladas..';
                        return;
                    end if;
                 EXCEPTION when others then 
                    pv_error:='PROCEDIMIENTO : p_graba_creditos_empleados<br> Error al anular el credito.. : ' || sqlerrm;
                    RETURN;
                 END;   
                            
                
              BEGIN
                    UPDATE nomina_credito_empleados
                    SET estado_credito = 'A'-- VARCHAR(1),
                    WHERE codigo_credito = pn_codigo_credito
                    AND codigo_empleado = pn_codigo_empleado
                    AND codigo_empresa = pn_codigo_empresa;
                    pv_mensaje := 'Credito Eliminado Exitosamente...';
                 EXCEPTION WHEN others then 
                    pv_error:='PROCEDIMIENTO : p_graba_creditos_empleados<br> Error al ELIMINAR la Informacion en la tabla --nomina_credito_empleados-- : ' || sqlerrm;
                    RETURN;
                 END;  

                  --agrega en auditoria de facturas eliminadas
                  begin
                      insert into fact_documentos_eliminados values (
                      'Nro. Cred: ' || pn_codigo_credito, --fact_documento,
                      pn_codigo_usuario,
                      sysdate, 
                      pv_codigo_terminal,
                      'CRED. EMPLEADOS');
                  EXCEPTION WHEN OTHERS THEN
                      pv_error:='-p_graba_creditos_empleados- no se pueden insertar datos en auditoria...' || sqlerrm;
                      return;
                  END;
                  
            END IF;
         
        EXCEPTION
        WHEN OTHERS THEN
          pv_error:='PROCEDIMIENTO : p_graba_creditos_empleados<br> Error general: ' || sqlerrm;
        END P_GRABA_CREDITOS_EMPLEADOS;
        
        
        Procedure P_LISTA_TIPO_ROL_X_TIPO_EMP (        
                        pn_tipo_rol number,
                        pn_codigo_empresa number,
                        c_consulta out ref_cursor,
                        c_errores out ref_cursor)
        AS    
            lv_error        VARCHAR2(300);
        BEGIN
          lv_error:='ok';

            OPEN c_consulta FOR 
              select tr.*,
                    (select descripcion from NOM_TIPOS_DE_ROL
                    where tipo_rol=tr.tipo_rol ) as descripcion_rol,
                    (select descripcion from nom_tipo_empleados
                    where tipo_empleado=tr.tipo_empleado) as descripcion_tipo_empleado
              from nom_tip_rol_x_tipo_emp tr
              where  tipo_rol = pn_tipo_rol
              and   codigo_empresa = pn_codigo_empresa
              order by tipo_empleado;

          open c_errores for
            select lv_error from dual;  
            
        EXCEPTION
        WHEN others THEN
          lv_error:='PROCEDIMIENTO : p_lista_tipo_rol_x_tipo_emp <br> Error al Recuperar la Informacion' || sqlerrm;
            
          open c_errores for
            select lv_error from dual;
        END P_LISTA_TIPO_ROL_X_TIPO_EMP;
        
        
        Procedure P_GRABA_TIP_ROL_X_TIPO_EMP (        
                          pn_tipo_rol number,
                          pn_tipo_empleado number,
                          pn_codigo_usuario number,
                          pn_codigo_empresa number,
                          pv_solicitud varchar,
                          pv_mensaje out varchar,
                          pv_error out varchar)
        AS        
          ln_existe   number;
        BEGIN
          
            IF pv_solicitud = 'GRABAR' THEN
              ---eliminamos para ingresar al informacion
              BEGIN
                    DELETE FROM nom_tip_rol_x_tipo_emp
                    WHERE tipo_rol = pn_tipo_rol
                    AND tipo_empleado = pn_tipo_empleado
                    AND codigo_empresa=pn_codigo_empresa;
                    
                 EXCEPTION
                  WHEN no_data_found THEN
                    pv_error:='PROCEDIMIENTO : p_graba_tip_rol_x_tipo_emp<br> Error al ELIMINAR la Informacion para el Ingreso --TABLA : nom_tip_rol_x_tipo_emp-- : ' || sqlerrm;
                    RETURN;
                 END; 
            
            
               BEGIN---INGRESAMOS LA INFORMACION
                  INSERT INTO nom_tip_rol_x_tipo_emp
                  VALUES(
                         pn_tipo_rol,-- number NOT NULL,
                         pn_tipo_empleado,-- number NOT NULL,
                         pn_codigo_usuario,-- number(5,0),
                         pn_codigo_empresa-- number(4,0) NOT NULL,);
                         );
                         
                   pv_mensaje := 'La Informacon se Ingreso Exitosamente...';
                EXCEPTION
                  WHEN no_data_found THEN
                    pv_error:='PROCEDIMIENTO : p_graba_tip_rol_x_tipo_emp<br> Error al INGRESAR la Informacion en la tabla --nom_tip_rol_x_tipo_emp-- : ' || sqlerrm;
                    RETURN;
                 END;            
            ELSE--ELMINAR
              BEGIN
                    DELETE FROM nom_tip_rol_x_tipo_emp
                    WHERE tipo_rol = pn_tipo_rol
                    AND tipo_empleado = pn_tipo_empleado
                    AND codigo_empresa=pn_codigo_empresa;
                    
                    pv_mensaje := 'La Informacon se Elimino Exitosamente...';
                 EXCEPTION
                  WHEN no_data_found THEN
                    pv_error:='PROCEDIMIENTO : p_graba_tip_rol_x_tipo_emp<br> Error al ELIMINAR la Informacion en la tabla --nom_tip_rol_x_tipo_emp-- : ' || sqlerrm;
                    RETURN;
                 END;   
            END IF;
         
        EXCEPTION
        WHEN OTHERS THEN
          pv_error:='PROCEDIMIENTO : p_graba_tip_rol_x_tipo_emp<br> Error general: ' || sqlerrm;
        END P_GRABA_TIP_ROL_X_TIPO_EMP;
        
        
        Procedure P_CONS_DET_RUBROS_ROL(        
                          pn_codigo_empresa number,
                          pn_codigo_empleado number,
                          pn_tipo_empleado number,
                          pn_tipo_rol number,
                          pn_rub_codigo number,
                          pd_fecha_ult_rol date,
                          c_det_rubros out ref_cursor,
                          c_errores out ref_cursor)
        AS   
            lv_error         VARCHAR2(300);
        BEGIN
          lv_error:='ok';

            OPEN c_det_rubros FOR 
            select * from (
                select re.*, mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres
                from nom_rubros_empleados re, 
                nom_empleados empl
                where re.codigo_empleado=empl.codigo_empleado
                and empl.tipo_empleado=pn_tipo_empleado
                and re.codigo_empleado=pn_codigo_empleado
                and re.tipo_rol=pn_tipo_rol
                and re.rub_codigo=pn_rub_codigo
                and re.fecha>pd_fecha_ult_rol
          ) tab 
            order by fecha;
            
          open c_errores for
            select lv_error from dual;  
            
        EXCEPTION
        WHEN others THEN
          lv_error:='PROCEDIMIENTO: p_cons_det_rubros_rol <br> Error al obtener el detalle de rubros ingresados .. ' || sqlerrm;
            
          open c_errores for
            select lv_error from dual;
        END P_CONS_DET_RUBROS_ROL;
        
        
        Procedure P_MODIFICA_RUBROS_ROL(        
                            pv_opcion varchar,
                            pn_codigo_ingreso number,
                            pn_codigo_fila number,
                            pn_valor number,
                            pd_fecha date,
                            pv_observaciones varchar,
                            pv_error out varchar)
        AS
        BEGIN
          if pv_opcion='M' then
                update nom_rubros_empleados set valor=pn_valor,
                fecha=pd_fecha,
                observaciones=pv_observaciones 
                where codigo_ingreso=pn_codigo_ingreso
                and codigo_fila=pn_codigo_fila;
          else
                delete from nom_rubros_empleados
                where codigo_ingreso=pn_codigo_ingreso
                and codigo_fila=pn_codigo_fila;
            end if;
        EXCEPTION
        WHEN others THEN
          pv_error:='PROCEDIMIENTO: p_modifica_rubros_rol <br> Error al tratar de guardar valor de rubro .. ' || sqlerrm;
        END P_MODIFICA_RUBROS_ROL;
        
        
        Procedure P_LST_TIPO_ROL_EMPL(
                      pn_tipo_rol number,
                      pn_codigo_empresa number,
                      C_CONSULTA out ref_cursor)
        AS
        begin
          OPEN C_CONSULTA for
                 SELECT tipo_rol, tr.tipo_empleado, te.descripcion
                 FROM nom_tip_rol_x_tipo_emp tr,
                 nom_tipo_empleados te
                 WHERE tr.tipo_rol=pn_tipo_rol 
                 and tr.tipo_empleado=te.tipo_empleado
                 and tr.codigo_empresa=pn_codigo_empresa 
                 ORDER BY tr.tipo_empleado;
        end P_LST_TIPO_ROL_EMPL;
        
        
        Procedure P_CONSULTA_RUBROS_TIPO_ROL(                
              pn_tipo_rol number,
              C_CONSULTA out ref_cursor)
        AS
        BEGIN
            Open C_CONSULTA for
              select rub.rub_codigo, rub_descripcion, rub_tipo
                from nom_detalle_rub_tip_rol tr,
                nom_rubros rub
                where tr.tipo_rol=pn_tipo_rol
                and tr.rub_codigo=rub.rub_codigo 
                --and rub_ingresa_valor=1 
                order by rub.rub_codigo;
        END P_CONSULTA_RUBROS_TIPO_ROL;
        
        
        Procedure VERIFICA_CARGA_PREST_EMPL(        
                      pn_tipo_rol number,
                      pn_tipo_empleado number,
                      pd_fecha_rol date,
                      pv_terminal varchar,
                      pn_codigo_usuario number,
                      pn_codigo_empresa number,
                      pn_existe out number,
                      pv_error out varchar)
        AS
          ln_secuencia  number;
          ln_existe     number;
        begin
              --inserta los rubros correspondientes a prestamos a empleados
            begin
                  select count(*) 
                  into pn_existe
                  from nom_rubros_empleados
                  where  fecha=pd_fecha_rol
                  and rub_codigo=1  --rubro fijo para prestamos a empleados.
                  and tipo_rol=pn_tipo_rol
                  and codigo_empleado in 
                  (select codigo_empleado 
                  from nom_empleados
                  where tipo_empleado=pn_tipo_empleado);
                  
              exception when others then 
                  pv_error:='-carga_prestamos_empl- Error al tratar de revisar si ya existe cargado el rubro 1 de prestamos a empleados ... '||sqlerrm;
                  return;
              end;
                        

        exception when others then
             pv_error:='-carga_prestamos_empl- Ha ocurrido error '|| sqlerrm;
        end VERIFICA_CARGA_PREST_EMPL;
        
        PROCEDURE P_SCL_CODIGO_RUBRO(
                        pn_empresa number,
                        pn_rub_codigo out number,
                        pv_error out varchar)
        AS
          --LN_EXISTE       number(4):=0;
        begin                    
          SELECT NVL(MAX(RUB_CODIGO), 0) + 1 
                 into pn_RUB_CODIGO
                 FROM NOM_RUBROS
                 WHERE CODIGO_EMPRESA=pn_empresa;
                 Exception when others then
                   pv_error:='ERROR al obtener el codigo del Rubro ' || sqlerrm;
        END P_SCL_CODIGO_RUBRO;
        
        
        PROCEDURE P_LST_RUBROS(
                          pn_rub_codigo number,
                          pn_codigo_empresa number,
                          pv_opcion varchar,
                          C_CONSULTA out ref_cursor)
        AS
        begin
          IF PV_OPCION = 'cod' THEN   
             OPEN C_CONSULTA for
                SELECT * FROM NOM_RUBROS
                WHERE CODIGO_EMPRESA = PN_CODIGO_EMPRESA AND
                RUB_CODIGO = PN_RUB_CODIGO
                ORDER BY RUB_CODIGO;
           ELSE
             OPEN C_CONSULTA for
                SELECT * FROM NOM_RUBROS
                WHERE CODIGO_EMPRESA = PN_CODIGO_EMPRESA
                ORDER BY RUB_CODIGO;
           END IF; 
        END P_LST_RUBROS;
        
        PROCEDURE P_LST_FORMULAS_RUBROS(
                        pn_rub_codigo number,
                        pn_codigo_empresa number,
                        C_CONSULTA out ref_cursor)
        AS
        begin
          Open C_CONSULTA for
                select * from nom_formulas_rubros
                where rub_codigo = pn_rub_codigo
                and codigo_empresa = pn_codigo_empresa; 
        END P_LST_FORMULAS_RUBROS;
        
        PROCEDURE P_LST_CONDICIONES_RUBROS(
                          pn_rub_codigo number,
                          pn_codigo_empresa number,
                          C_CONSULTA out ref_cursor)
        AS
        begin
          Open C_CONSULTA for
                select * from nom_condicion_rubros
                where rub_codigo = pn_rub_codigo 
                and codigo_empresa = pn_codigo_empresa;
        END P_LST_CONDICIONES_RUBROS;
        
        
        PROCEDURE P_MANT_RUBROS(
                          pv_accion varchar,
                          Pn_codigo_usuario number,
                          pn_rub_codigo number,
                          pv_rub_descripcion varchar,
                          pv_rub_abreviado varchar,
                          pv_rub_tipo varchar,
                          pn_rub_iess number,
                          pn_rub_ingresa_valor number,
                          pn_rub_tiene_formula number,
                          pv_rub_cuenta_contable varchar,
                          pv_rub_debito_credito varchar,
                          pv_rub_cuenta_presupuesto varchar,
                          pn_rub_impuesto_renta number,
                          pn_codigo_empresa number,
                          pv_rub_sumatoria varchar,
                          pv_mensaje out varchar,
                          pv_error out varchar)
        AS
          LN_EXISTE     number(4):= 0;
        begin
          If PV_ACCION = 'GRABAR' then
              --Valida permisos
             p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                        'NOM_RUBROS', --pv_codigo_opcion
                                        'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                         pv_error);
             if pv_error is not null then 
                return;
             end if;
             --fin validacion permisos  
             
              Select NVL(count(*), 0)
              Into LN_EXISTE
              From nom_rubros
              Where codigo_empresa = pn_codigo_empresa
              And rub_codigo = pn_rub_codigo;
              
              If LN_EXISTE>0 then --?MODIFICA
                Update nom_rubros
                Set Rub_codigo= pn_rub_codigo,
                    Rub_descripcion = pv_rub_descripcion,
                    Rub_abreviado = pv_rub_abreviado,
                    Rub_tipo = pv_rub_tipo,
                    Rub_iess = pn_rub_iess,
                    Rub_ingresa_valor = pn_rub_ingresa_valor,
                    Rub_tiene_formula = pn_rub_tiene_formula,
                    Rub_cuenta_contable = pv_rub_cuenta_contable,
                    Rub_debito_credito  = pv_rub_debito_credito,
                    Rub_cuenta_presupuesto = pv_rub_cuenta_presupuesto,
                    Rub_impuesto_renta = pn_rub_impuesto_renta,
                    codigo_empresa = pn_codigo_empresa,
                    rub_sumatoria = pv_rub_sumatoria--  rub_sumatoria VARCHAR(2),
                Where rub_codigo = pn_rub_codigo;
                PV_MENSAJE:= 'REGISTRO ACTUALIZADO...';
                --If pn_rub_tiene_formula = 1 then ? si tiene formula
                  
                --End if; --Si Tiene formula
              END if; -- Fin MODIFICA
              
              If LN_EXISTE = 0 then ---Nuevo
                 insert into nom_rubros
                 values(
                        pn_rub_codigo,
                        pv_rub_descripcion,
                        pv_rub_abreviado,
                        pv_rub_tipo,
                        pn_rub_iess,
                        pn_rub_ingresa_valor,
                        pn_rub_tiene_formula,
                        pv_rub_cuenta_contable,
                        Pv_rub_debito_credito,
                        Pv_rub_cuenta_presupuesto,
                        Pn_rub_impuesto_renta,
                        pn_codigo_empresa,
                        pv_rub_sumatoria--  rub_sumatoria VARCHAR(2),
                 );
                 PV_MENSAJE:= 'NUEVO REGISTRO CREADO CON EXITO...';
               END If; --Fin Nuevo
            End if; --Fin GRABAR
            
            If PV_ACCION = 'ELIMINAR' then
              --Valida permisos
             p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                        'NOM_RUBROS', --pv_codigo_opcion
                                        'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                         pv_error);
             if pv_error is not null then 
                return;
             end if;
             --fin validacion permisos  
              
               delete from nom_rubros 
               where rub_codigo = pn_rub_codigo
               and codigo_empresa = pn_codigo_empresa;
               PV_MENSAJE:='Registro eliminado satisfactoriamente...';
            END IF;
            
            EXCEPTION WHEN OTHERS THEN
                PV_ERROR:=sqlerrm;
        END P_MANT_RUBROS;
        
        
        PROCEDURE P_MANT_FORMULAS_RUBROS(
                        pv_primera_vez number,
                        pn_rub_codigo number,
                        pn_form_orden number,
                        pv_form_operador1 varchar,
                        pv_form_tipo_dato varchar,
                        pv_form_nombre_dato varchar,
                        pv_form_nombre_campo varchar,
                        pv_form_operador2 varchar,
                        pn_codigo_empresa number,
                        pv_mensaje out varchar,
                        pv_error out varchar)
        AS
        begin
          if pv_primera_vez=1 then 
               delete from nom_formulas_rubros
               where rub_codigo=pn_rub_codigo;
               PV_MENSAJE:= 'Formulas Borradas con exito...';
            end if;
            
            if PV_PRIMERA_VEZ != 1 then
               insert into nom_formulas_rubros
               values(
                      PN_RUB_CODIGO,
                      PN_FORM_ORDEN,
                      PV_FORM_OPERADOR1,
                      PV_FORM_TIPO_DATO,
                      PV_FORM_NOMBRE_DATO,
                      PV_FORM_NOMBRE_CAMPO,
                      PV_FORM_OPERADOR2,
                      Pn_codigo_empresa
               );
               PV_MENSAJE:= 'Registro agregado exitosamente...';
            end if;                    
            
            EXCEPTION WHEN OTHERS THEN
                PV_ERROR:=sqlerrm;
        END P_MANT_FORMULAS_RUBROS;
        
        
        PROCEDURE P_MANT_CONDICIONES_RUBROS(
                        pv_primera_vez number,
                        pn_rub_codigo number,
                        pn_cond_orden number,
                        pv_cond_operador1 varchar,
                        pv_cond_tipo_dato1 varchar,
                        pv_cond_nombre_dato1 varchar,
                        pv_cond_nombre_campo1 varchar,
                        pv_cond_operador2 varchar,
                        pv_cond_tipo_dato2 varchar,
                        pv_cond_nombre_dato2 varchar,
                        pv_cond_nombre_campo2 varchar,
                        pn_codigo_empresa number,
                        pv_mensaje out varchar,
                        pv_error out varchar)
        AS
        begin
          if pv_primera_vez=1 then 
               delete from nom_condicion_rubros
               where rub_codigo=pn_rub_codigo;
               PV_MENSAJE:= 'Condiciones eliminadas satisfactoriamente...';
            end if;
            
            if PV_PRIMERA_VEZ != 1 then
               insert into nom_condicion_rubros
               values(
                      PN_RUB_CODIGO,
                      PN_COND_ORDEN,
                      PV_COND_OPERADOR1,
                      PV_COND_TIPO_DATO1,
                      PV_COND_NOMBRE_DATO1,
                      PV_COND_NOMBRE_CAMPO1,
                      PV_COND_OPERADOR2,
                      PV_COND_TIPO_DATO2,
                      PV_COND_NOMBRE_DATO2,
                      PV_COND_NOMBRE_CAMPO2,
                      Pn_codigo_empresa
               );
               PV_MENSAJE:= 'Registro agregado exitosamente...';
            end if;                    
            
            EXCEPTION WHEN OTHERS THEN
                PV_ERROR:=sqlerrm;
        END P_MANT_CONDICIONES_RUBROS;
        
        
        PROCEDURE P_SCL_TIPOS_EMPLEADOS(
          pn_empresa number,
          pn_tipo_empleado out number,
          pv_error out varchar)
        AS        
        begin
          SELECT NVL(MAX(TIPO_EMPLEADO), 0) + 1 
                into PN_TIPO_EMPLEADO
                FROM NOM_TIPO_EMPLEADOS
                WHERE CODIGO_EMPRESA=pn_empresa;
           Exception when others then
                pv_error:='ERROR al obtener el codigo del tipo de empleado ' || sqlerrm;
        END P_SCL_TIPOS_EMPLEADOS;
        
        
        PROCEDURE P_MANT_TIPOS_DE_EMPLEADOS(
                        pv_accion varchar,
                        pn_tipo_empleado number,
                        pv_descripcion varchar,
                        pn_codigo_usuario number,
                        pn_codigo_empresa number,
                        pv_mensaje out varchar,
                        pv_error out varchar)
        AS
          LN_EXISTE       number(4):=0;
        begin
          IF PV_ACCION='GRABAR' THEN
                   SELECT nvl(COUNT(*),0)
                   INTO LN_EXISTE
                   FROM  NOM_TIPO_EMPLEADOS
                   WHERE TIPO_EMPLEADO = PN_TIPO_EMPLEADO
                   AND   CODIGO_EMPRESA = PN_CODIGO_EMPRESA;

                   IF LN_EXISTE>0 THEN --MODIFICA
                       UPDATE NOM_TIPO_EMPLEADOS
                       SET  TIPO_EMPLEADO       = PN_TIPO_EMPLEADO,
                            DESCRIPCION         = PV_DESCRIPCION,
                            CODIGO_USUARIO      = PN_CODIGO_USUARIO,
                            CODIGO_EMPRESA      = PN_CODIGO_EMPRESA
                       WHERE TIPO_EMPLEADO=PN_TIPO_EMPLEADO and CODIGO_EMPRESA = PN_CODIGO_EMPRESA;
                       Pv_Mensaje:='Registro Actualizado Satisfactoriamente...';
                       return;
                   END IF;

                   IF LN_EXISTE<=0 THEN --SIGNIFICA QUE SE CREA POR PRIMERA VEZ EL REGISTRO
                       INSERT INTO
                       NOM_TIPO_EMPLEADOS
                       VALUES (PN_TIPO_EMPLEADO,
                              PV_DESCRIPCION,
                              PN_CODIGO_USUARIO,
                              PN_CODIGO_EMPRESA                                                                                      
                              );
                        Pv_Mensaje:='Datos guardados Satisfactoriamente';

                   END IF;
                END IF; --GRABAR

                IF PV_ACCION='ELIMINAR' THEN
                  DELETE from  NOM_TIPO_EMPLEADOS
                  WHERE TIPO_EMPLEADO = PN_TIPO_EMPLEADO
                  AND CODIGO_EMPRESA   = PN_CODIGO_EMPRESA;

                   Pv_Mensaje:='Registro eliminado Satisfactoriamente';
                END IF; --ELIMINAR
            EXCEPTION WHEN OTHERS THEN
                Pv_Error:=sqlerrm;
        END P_MANT_TIPOS_DE_EMPLEADOS;
        
        
        Procedure P_SCL_TIPO_ROL (        
                    pn_empresa number,
                    pn_tipo_rol out varchar,
                    pv_error out varchar)
        AS
        BEGIN
            SELECT NVL(MAX(TIPO_ROL), 0) + 1 
                into pn_Tipo_Rol
                FROM nom_tipos_de_rol
                WHERE codigo_empresa=pn_empresa;
        EXCEPTION WHEN OTHERS THEN
          pv_error:='-p_scl_tipo_rol- Error al obtener la secuencia del Rol.. ' || sqlerrm;  
        END P_SCL_TIPO_ROL;
        
        
        PROCEDURE P_MANT_TIPOS_DE_ROLES (
                    pv_accion varchar,
                    pn_tipo_rol number,
                    pv_descripcion varchar,
                    pv_codigo_periodicidad varchar,
                    pd_fecha_ultimo_rol date,
                    pn_codigo_usuario number,
                    pn_codigo_empresa number,
                    pv_mensaje out varchar,
                    pv_error out varchar)
        AS
          LN_EXISTE       number(4):=0;
        begin
          IF PV_ACCION='GRABAR' THEN
                   SELECT NVL(COUNT(*),0)
                   INTO LN_EXISTE
                   FROM  NOM_TIPOS_DE_ROL
                   WHERE TIPO_ROL = PN_TIPO_ROL
                   AND   CODIGO_EMPRESA = PN_CODIGO_EMPRESA;

                   IF LN_EXISTE>0 THEN --MODIFICA
                       UPDATE NOM_TIPOS_DE_ROL
                       SET  TIPO_ROL            = PN_TIPO_ROL,
                            DESCRIPCION         = PV_DESCRIPCION,
                            CODIGO_PERIODICIDAD = PV_CODIGO_PERIODICIDAD,
                            FECHA_ULTIMO_ROL    = PD_FECHA_ULTIMO_ROL,
                            CODIGO_USUARIO      = PN_CODIGO_USUARIO,
                            CODIGO_EMPRESA      = PN_CODIGO_EMPRESA
                       WHERE TIPO_ROL=PN_TIPO_ROL and CODIGO_EMPRESA = PN_CODIGO_EMPRESA;
                       Pv_Mensaje:='Registro Actualizado Satisfactoriamente...';
                       return;
                   END IF;

                   IF LN_EXISTE<=0 THEN --SIGNIFICA QUE SE CREA POR PRIMERA VEZ EL REGISTRO
                       INSERT INTO
                       NOM_TIPOS_DE_ROL
                       VALUES (PN_TIPO_ROL,
                              PV_DESCRIPCION,
                              PV_CODIGO_PERIODICIDAD,
                              PD_FECHA_ULTIMO_ROL,
                              PN_CODIGO_USUARIO,
                              PN_CODIGO_EMPRESA                                                                                      
                              );
                        Pv_Mensaje:='Datos guardados Satisfactoriamente';

                   END IF;
                END IF; --GRABAR

                IF PV_ACCION='ELIMINAR' THEN
                  DELETE from  NOM_TIPOS_DE_ROL
                  WHERE TIPO_ROL = PN_TIPO_ROL
                  AND CODIGO_EMPRESA   = PN_CODIGO_EMPRESA;

                   Pv_Mensaje:='Registro eliminado Satisfactoriamente';
                END IF; --ELIMINAR
            EXCEPTION WHEN OTHERS THEN
                Pv_Error:=sqlerrm;
        END P_MANT_TIPOS_DE_ROLES;
        
        
        PROCEDURE P_LST_NOM_DETALLE_RUB_TIP_ROL (        
                      pn_tipo_rol number,
                      pn_codigo_empresa number,
                      c_consulta out ref_cursor,
                      c_errores out ref_cursor)
        AS    
            lv_error        VARCHAR2(400);
        BEGIN
          lv_error:='ok';

            OPEN c_consulta FOR 
              select nd.*,
                    (select descripcion from NOM_TIPOS_DE_ROL
                     where tipo_rol=nd.tipo_rol ) as descripcion_rol,
                    (select rub_descripcion from nom_rubros
                     where rub_codigo=nd.rub_codigo) as descripcion_rubro
              from nom_detalle_rub_tip_rol nd
              where nd.tipo_rol=pn_tipo_rol
              and nd.codigo_empresa=pn_codigo_empresa
              order by orden_calculo;

          open c_errores for
            select lv_error from dual;  
            
        EXCEPTION
        WHEN others THEN
          lv_error:='PROCEDIMIENTO : p_lista_nom_detalle_rub_tip_rol <br> Error al Recuperar la Informacion' || sqlerrm;            
          open c_errores for
            select lv_error from dual;
            
        END P_LST_NOM_DETALLE_RUB_TIP_ROL;
        
        
        PROCEDURE P_ORDEN_DET_RUB_TIP_ROL (        
                            pn_tipo_rol number,
                            pn_codigo_empresa number,
                            pv_orden varchar,
                            c_cursor out ref_cursor,
                            c_errores out ref_cursor)
        AS   
            lv_error        VARCHAR2(300);
        BEGIN
          lv_error:='ok';
            if pv_orden='rub_codigo' then
                OPEN c_cursor FOR 
                  select nd.*,
                        (select descripcion from NOM_TIPOS_DE_ROL
                         where tipo_rol=nd.tipo_rol ) as descripcion_rol,
                        (select rub_descripcion from nom_rubros
                         where rub_codigo=nd.rub_codigo) as descripcion_rubro
                  from nom_detalle_rub_tip_rol nd
                  where nd.tipo_rol=pn_tipo_rol
                  and nd.codigo_empresa=pn_codigo_empresa
                  order by orden_calculo;

                open c_errores for
                select lv_error from dual;  
            end if;
            
            if pv_orden='orden_calculo' then
                OPEN c_cursor FOR 
                  select nd.*,
                        (select descripcion from NOM_TIPOS_DE_ROL
                         where tipo_rol=nd.tipo_rol ) as descripcion_rol,
                        (select rub_descripcion from nom_rubros
                         where rub_codigo=nd.rub_codigo) as descripcion_rubro
                  from nom_detalle_rub_tip_rol nd
                  where nd.tipo_rol=pn_tipo_rol
                  and nd.codigo_empresa=pn_codigo_empresa
                  order by orden_calculo;

                open c_errores for
                select lv_error from dual;  
            end if;
            
            if pv_orden='orden_imprime' then
                OPEN c_cursor FOR 
                  select nd.*,
                        (select descripcion from NOM_TIPOS_DE_ROL
                         where tipo_rol=nd.tipo_rol ) as descripcion_rol,
                        (select rub_descripcion from nom_rubros
                         where rub_codigo=nd.rub_codigo) as descripcion_rubro
                  from nom_detalle_rub_tip_rol nd
                  where nd.tipo_rol=pn_tipo_rol
                  and nd.codigo_empresa=pn_codigo_empresa
                  order by orden_imprime;

                open c_errores for
                select lv_error from dual;  
            end if;
        EXCEPTION
        WHEN others THEN
          lv_error:='PROCEDIMIENTO : p_lista_formulas <br> Error al Recuperar la Informacion' || sqlerrm;            
          open c_errores for
            select lv_error from dual;
        END P_ORDEN_DET_RUB_TIP_ROL;
        
        
        PROCEDURE P_GRAB_NOM_DET_RUB_TIP_ROL (
                        pn_tipo_rol number,
                        pn_rub_codigo number,
                        pn_orden_calculo number,
                        pv_imprime varchar,
                        pn_orden_imprime number,
                        pn_codigo_empresa number,
                        pn_codigo_usuario number,
                        pv_teminal varchar,
                        pv_solicitud varchar,
                        pv_mensaje out varchar,
                        pv_error out varchar)
        AS
          ln_existe   number;
        BEGIN
          
            IF pv_solicitud = 'GRABAR' THEN
              ---eliminamos para ingresar al informacion
              BEGIN
                    DELETE FROM nom_detalle_rub_tip_rol
                    WHERE tipo_rol = pn_tipo_rol
                    AND rub_codigo = pn_rub_codigo
                    AND codigo_empresa=pn_codigo_empresa;
                    
                 EXCEPTION
                  WHEN no_data_found THEN
                    pv_error:='PROCEDIMIENTO : p_graba_nom_detalle_rub_tipo_rol<br> Error al ELIMINAR la Informacion para el Ingreso --TABLA : nom_detalle_rub_tip_rol-- : ' || sqlerrm;
                    RETURN;
                 END; 
            
            
               BEGIN---INGRESAMOS LA INFORMACION
                  INSERT INTO nom_detalle_rub_tip_rol
                  VALUES(
                          pn_tipo_rol,-- number NOT NULL,
                          pn_rub_codigo,-- number NOT NULL,
                          pn_orden_calculo,-- number NOT NULL,
                          pv_imprime,-- VARCHAR(1) NOT NULL,
                          pn_orden_imprime,-- number NOT NULL,
                          pn_codigo_empresa,-- number(4,0) NOT NULL,
                          sysdate,--fecha_sistema TIMESTAMP(6) WITHOUT TIME ZONE,
                          pn_codigo_usuario,-- number,
                          pv_teminal-- VARCHAR(50),
                         );
                         
                   pv_mensaje := 'La Informacion se Ingreso Exitosamente...';
                EXCEPTION
                  WHEN no_data_found THEN
                    pv_error:='PROCEDIMIENTO : p_graba_nom_detalle_rub_tipo_rol<br> Error al INGRESAR la Informacion en la tabla --nom_detalle_rub_tip_rol-- : ' || sqlerrm;
                    RETURN;
                 END;            
            END IF; --NUEVO     

            IF pv_solicitud = 'MODIFICAR' THEN
              BEGIN
                    UPDATE nom_detalle_rub_tip_rol
                    SET orden_calculo=pn_orden_calculo,
                        imprime=pv_imprime,
                        orden_imprime=pn_orden_imprime
                    WHERE tipo_rol = pn_tipo_rol
                    AND rub_codigo = pn_rub_codigo
                    AND codigo_empresa=pn_codigo_empresa;
                    
                    pv_mensaje := 'La Informacon se Actualizo Exitosamente...';
                 EXCEPTION
                  WHEN no_data_found THEN
                    pv_error:='PROCEDIMIENTO : p_graba_nom_detalle_rub_tipo_rol<br> Error al ELIMINAR la Informacion en la tabla --nom_detalle_rub_tip_rol-- : ' || sqlerrm;
                    RETURN;
                 END;   
            END IF;

            IF pv_solicitud = 'ELIMINAR' THEN 
              BEGIN
                    DELETE FROM nom_detalle_rub_tip_rol
                    WHERE tipo_rol = pn_tipo_rol
                    AND rub_codigo = pn_rub_codigo
                    AND codigo_empresa=pn_codigo_empresa;
                    
                    pv_mensaje := 'La Informacion se Elimino Exitosamente...';
                 EXCEPTION
                  WHEN no_data_found THEN
                    pv_error:='PROCEDIMIENTO : p_graba_nom_detalle_rub_tipo_rol<br> Error al ELIMINAR la Informacion en la tabla --nom_detalle_rub_tip_rol-- : ' || sqlerrm;
                    RETURN;
                 END;   
            END IF;
         
        EXCEPTION
        WHEN OTHERS THEN
          pv_error:='PROCEDIMIENTO : p_graba_nom_detalle_rub_tipo_rol<br> Error general: ' || sqlerrm;
        END P_GRAB_NOM_DET_RUB_TIP_ROL;
        
        
        PROCEDURE P_CONS_DATOS_RUBROS_ROL (        
                          pn_codigo_empresa number,
                          pn_tipo_empleado number,
                          pn_tipo_rol number,
                          pn_rub_codigo number,
                          pd_fecha_ult_rol date,
                          c_ingresa_valores out ref_cursor,
                          c_consulta_valores out ref_cursor,
                          c_errores out ref_cursor)
        AS   
            lv_error         VARCHAR2(300);
        BEGIN
          lv_error:='ok';

            OPEN c_ingresa_valores FOR
            select rownum numero_linea ,tab.* from ( 
                select codigo_empleado, mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres,
                0 valor, ' ' observaciones, sysdate fecha, 0 codigo_credito
                from nom_empleados
                where tipo_empleado=pn_tipo_empleado
                order by nombres
          ) tab 
            order by nombres;
            
          ---------  
            OPEN c_consulta_valores FOR 
            select codigo_empleado, max(nombres) nombres, sum(valor) valor, max(fecha) fecha from (
                select re.codigo_empleado, mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres,
                re.valor, re.fecha
                from nom_rubros_empleados re, 
                nom_empleados empl
                where empl.tipo_empleado=pn_tipo_empleado
                and re.codigo_empleado=empl.codigo_empleado
                and re.tipo_rol=pn_tipo_rol
                and re.rub_codigo=pn_rub_codigo
                and re.fecha>pd_fecha_ult_rol
          ) tab group by codigo_empleado
            order by nombres;

          open c_errores for
            select lv_error from dual;  
            
        EXCEPTION
        WHEN others THEN
          lv_error:='PROCEDIMIENTO : p_cons_datos_rubros_rol <br> Error al Recuperar la Informacion de los rubros ingresados .. ' || sqlerrm;
            
          open c_errores for
            select lv_error from dual;

        END P_CONS_DATOS_RUBROS_ROL;
        
        
        
        PROCEDURE P_GRABA_RUBROS_ROL (        
                          pn_tipo_rol number,
                          pn_rub_codigo number,
                          pn_codigo_empleado number,
                          pn_valor number,
                          pd_fecha date,
                          pn_codigo_usuario number,
                          pv_terminal varchar,
                          pn_codigo_empresa number,
                          pv_observaciones varchar,
                          pn_codigo_secuencia number,
                          pn_numero_linea number,
                          pn_codigo_credito number,
                          pv_error out varchar,
                          pv_mensaje out varchar)
        AS
        BEGIN
          IF pn_valor>0 THEN
                insert into nom_rubros_empleados values (
                pn_tipo_rol,
                pn_rub_codigo,
                pn_codigo_empleado,
                pn_valor,
                pd_fecha,
                sysdate, --fecha_sistema
                null, --fecha_liquidacion
                pn_codigo_usuario,
                pv_terminal,
                pn_codigo_empresa,
                pv_observaciones,
                pn_codigo_secuencia,
                pn_numero_linea,
                pn_codigo_credito-- number NOT NULL,    
                );    
          END IF;
        EXCEPTION
        WHEN others THEN
          pv_error:='PROCEDIMIENTO : p_graba_rubros_rol <br> Error al grabar la informacion del Rubro: ' 
          || pn_rub_codigo || ' del empleado: ' || pn_codigo_empleado || ' Error: ' || sqlerrm;
        END P_GRABA_RUBROS_ROL;
        
        
        PROCEDURE P_CONS_DET_RUBROS_INGRE (        
                  pn_cod_ingreso number,
                  c_error out ref_cursor,
                  c_consulta out ref_cursor)
        AS
          lv_error varchar2(300);
        BEGIN

          lv_error:= 'ok';
          
          open c_consulta for
            select * from (
                select re.*, mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres
                from nom_rubros_empleados re, 
                nom_empleados empl
                where re.codigo_ingreso = pn_cod_ingreso
                and re.codigo_empleado=empl.codigo_empleado
          ) tab 
            order by codigo_fila;
            
            open c_error FOR
               select lv_error from dual;            
            
        EXCEPTION
        WHEN others THEN
          lv_error:= 'Error procedimiento: p_cons_det_rubros_ingre ' || sqlerrm;
          
          open c_error FOR
            select lv_error from dual;            
        END P_CONS_DET_RUBROS_INGRE;
        
        
        PROCEDURE P_BORRAR_DETALLE_INGRE(        
                  pn_cod_ingreso number,
                  pv_error out varchar)
        AS
        BEGIN
          delete from nom_rubros_empleados re
          where re.codigo_ingreso = pn_cod_ingreso;
        EXCEPTION
        WHEN others THEN
          pv_error:= 'ERROR AL ELIMINAR CARGA en p_borrar_detalle_ingre ' || sqlerrm;
        END P_BORRAR_DETALLE_INGRE;

        --=====================================        
        --=====================================        

        PROCEDURE P_MUESTRA_ROL(        
                        pn_tipo_rol number,
                        pn_tipo_empleado number,
                        pd_fecha_rol date,
                        pv_tipo varchar,
                        pn_codigo_usuario number,
                        pv_terminal varchar,
                        pn_codigo_empresa number,
                        pv_observaciones varchar,
                        pv_nombre_tabla_rol varchar,
                        pn_codigo_empleado_ini number,
                        pn_codigo_empleado_fin number,
                        c_errores out ref_cursor,
                        c_rol out ref_cursor)
        AS
            lv_error      varchar2(500);
            lv_query      varchar2(500);
            lv_tabla      varchar2(500);
            lv_fecha_rol    varchar2(500);
        BEGIN
          lv_error:='ok';
            
            open c_errores for
            select lv_error from dual;

            if pv_tipo='G' then ---rol general
              lv_fecha_rol:=to_char(pd_fecha_rol,'dd/mm/yyyy');
                
                lv_tabla:=pv_nombre_tabla_rol;
                
            --lv_query := 'SELECT r.*,' || chr(39) || pv_observaciones || chr(39) || ' as observaciones FROM '
                
                lv_query := 'SELECT r.* FROM '
                || lv_tabla || ' r where fecha_rol=' 
                || 'to_date(' || chr(39) || lv_fecha_rol || chr(39) || ',' || chr(39) || 'dd/mm/yyyy' || chr(39) || ')'
                || ' and tipo_rol=' || pn_tipo_rol
                || ' and tipo_empleado=' || pn_tipo_empleado
                || ' order by nombre_empleado';
                
            OPEN c_rol FOR lv_query;
          else --rol individual
                open c_rol for
                  select orden_calculo,orden_imprime,imprime,rub_sumatoria,rub_codigo,rub_descripcion,rub_tiene_formula,numero_identificacion,empleado,
                         valor_imprime valor,tipo_rol,tipo_empleado,codigo_empresa,desc_rol,observaciones,rub_tipo
                  from (
                              select dr.orden_calculo,dr.orden_imprime,dr.imprime,n.rub_sumatoria, n.rub_codigo,n.rub_descripcion,rub_tiene_formula, 
                              numero_identificacion,mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres as empleado,
                              (case when n.rub_codigo=1 then (select sueldo from nom_empleados where codigo_empleado=em.codigo_empleado) else valor end) valor_imprime,
                              r.valor, r.tipo_rol, r.tipo_empleado,r.codigo_empresa,
                              (select descripcion from nom_tipos_de_rol where tipo_rol=r.tipo_rol and codigo_empresa=r.codigo_empresa) as desc_rol,
                              'r' observaciones, n.rub_tipo
                            from   
                            nom_rol_calculado r, 
                            nom_rubros n, 
                            nom_detalle_rub_tip_rol dr,
                            nom_empleados em 
                            where r.codigo_empleado between pn_codigo_empleado_ini and pn_codigo_empleado_fin
                            and fecha_rol=pd_fecha_rol
                            and r.tipo_rol=pn_tipo_rol
                            and r.tipo_empleado=pn_tipo_empleado
                            and r.codigo_empleado=em.codigo_empleado
                            and r.codigo_empresa=em.codigo_empresa
                            and r.rub_codigo=n.rub_codigo
                            and r.codigo_empresa=n.codigo_empresa
                            and n.rub_codigo=dr.rub_codigo
                            and r.tipo_rol=dr.tipo_rol
                            and r.codigo_empresa=dr.codigo_empresa
                ) tab where imprime='S'
                and valor<>0 
            order by rub_codigo, empleado, orden_imprime;
            end if;    
            

        EXCEPTION WHEN others THEN
            lv_error:='-p_muestra_rol- Error General: ' || sqlerrm;
          open c_errores for
            select lv_error from dual;
   
        END P_MUESTRA_ROL;
        
        --=====================================        
        --=====================================        
        
        PROCEDURE P_LST_ESTUDIOS_GEN(
                          PN_CODIGO_EMPLEADO number,
                          PN_CODIGO_EMPRESA number,
                          C_CONSULTA out ref_cursor)
        AS
        begin
          OPEN C_CONSULTA for
                SELECT * FROM nom_empl_estudios_gen
                WHERE CODIGO_EMPRESA = PN_CODIGO_EMPRESA AND
                CODIGO_EMPLEADO = PN_CODIGO_EMPLEADO
                ORDER BY CODIGO_EMPLEADO;                  
        END P_LST_ESTUDIOS_GEN;
        
        
    PROCEDURE CARGA_PRESTAMOS_EMPL (
          pn_tipo_rol number,
          pn_tipo_empleado number,
          pd_fecha_rol date,
          pv_terminal varchar,
          pn_codigo_usuario number,
          pn_codigo_empresa number,
          pv_mensaje out varchar,
          pv_error out varchar)
    IS
    BEGIN
        pv_mensaje:='';
        pv_error:='';
    END CARGA_PRESTAMOS_EMPL;
    
    ------------------------------------------
    PROCEDURE P_IMPRIME_ROL ( pn_tipo_rol number,
                              pn_tipo_empleado number,
                              pd_fecha_rol date,
                              pn_codigo_usuario number,
                              pv_terminal varchar2,
                              pn_codigo_empresa number,
                              pv_observaciones varchar2,
                              pv_nombre_tabla_rol OUT varchar2,
                              pv_error OUT varchar2,
                              pv_mensaje OUT varchar2
    )
    IS
        empl                  ref_cursor;
        rolImp                ref_cursor;
        lv_cerrado            varchar2(1);
        ln_codigo_empleado    number;
        lv_inserta_cabecera   varchar2(1);
        lv_rubros             varchar2(1500);
        lv_fecha_rol          varchar2(20);
        i                     number;
        ln_rol_generado       number;
        ln_resultado          number;
        lv_campo_val_rub      varchar2(100);
        lv_campo_abreviado    varchar2(100);
        lv_sentencia          varchar2(4000);
        lv_nombretabla        varchar2(50);
        lv_comando            varchar2(4000);
        ln_comando_cadena     number;
        lv_abreviado          varchar2(100);
        c_sqlstm              integer;
        Ok                    integer;    
        Ln_Bandera            number:=12;    
    BEGIN
        --verifica si el rol no esta cerrado.
        begin
            select count(*)
            into ln_rol_generado 
            from nom_rol_calculado 
            where tipo_rol=pn_tipo_rol
            and tipo_empleado=pn_tipo_empleado
            --and codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
            and fecha_rol=pd_fecha_rol;
            
            if ln_rol_generado<=0 then 
                pv_error:='-pk_nominas.p_imprime_rol- No Existe Generado el Tipo de Rol en la fecha indicada...  Genere primero el Rol luego puede imprimir..';
                return;
            end if;
        exception when others then
            pv_error:='-pk_nominas.p_imprime_rol- Error al tratar de obtener si el Rol esta generado..' || sqlerrm;
            return;
        end;
        ---

        --verifica si el rol no esta cerrado.
  /*        begin
              select cerrado
              into lv_cerrado 
              from  nom_rol_imprime 
              where tipo_rol=pn_tipo_rol
              and tipo_empleado=pn_tipo_empleado
              and fecha_rol=pd_fecha_rol;
              
          exception when others then
              pv_error:='-pk_nominas.p_imprime_rol- Error al tratar de obtener si el Rol esta cerrado..' || sqlerrm;
              return;
          end;
        ---
  */      
        --quitar esta variable de aqui
        lv_cerrado:='N';   
        --=======
           
        if NVL(lv_cerrado,'N') not in ('S') then 
              begin
                  delete from nom_rol_imprime 
                  where tipo_rol=pn_tipo_rol
                  and tipo_empleado=pn_tipo_empleado
                  and fecha_rol=pd_fecha_rol
                  and cerrado not in ('S');  
              exception when others then
                  pv_error:='-pk_nominas.p_imprime_rol- Error al tratar de borrar el rol generado..' || sqlerrm;
                  return;
              end;
              
              lv_inserta_cabecera:='N';
              ln_codigo_empleado:=null;
              
              for empl in ( SELECT a.codigo_empleado, c.numero_identificacion, c.mcli_apellido_pat || ' ' || c.mcli_apellido_mat || ' ' || c.mcli_nombres nombre_empleado, 
                                  c.codigo_cargo,
                                  (select descripcion from act_cargos where codigo_cargo=NVL(c.codigo_cargo,0)) as cargo, 
                                  a.rub_codigo, b.rub_descripcion, b.rub_abreviado, b.rub_tipo AS ing_egr, 
                                  TRIM(TO_CHAR(NVL(a.valor,0),'9999990.00')) valor, b.rub_debito_credito, b.rub_cuenta_presupuesto, a.tipo_rol, 
                                  a.tipo_empleado,IMPRIME,ORDEN_IMPRIME,b.rub_tipo, a.codigo_empresa,a.fecha_rol,c.dep_codigo,
                                  (select dep_descripcion from act_departamentos where dep_codigo=NVL(c.dep_codigo,'0')) as desc_depar, 
                                  c.codigo_sucursal_labora||' - '||(select descripcion from sifv_sucursales where codigo_sucursal=c.codigo_sucursal_labora) suc_labora 
                            FROM nom_rol_calculado a, nom_rubros b, nom_empleados c, nom_detalle_rub_tip_rol d 
                            Where a.fecha_rol=pd_fecha_rol 
                            --and a.codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                            and (c.fecha_salida is null
                            or c.fecha_salida between (select trunc(pd_fecha_rol,'MM') from dual) 
                                              and pd_fecha_rol)
                            and a.tipo_empleado=pn_tipo_empleado
                            and A.rub_codigo = B.rub_codigo 
                            And A.codigo_empresa = B.codigo_empresa
                            And A.codigo_empleado = C.codigo_empleado
                            And A.codigo_empresa = C.codigo_empresa
                            And A.rub_codigo = d.rub_codigo 
                            and d.tipo_rol=pn_tipo_rol
                            and a.tipo_rol=d.tipo_rol 
                            and imprime='S'
                          --  and c.codigo_empleado in (159)
                            ORDER BY c.mcli_apellido_pat, c.mcli_apellido_mat, c.mcli_nombres, 
                                     b.rub_tipo desc, ORDEN_IMPRIME)
              loop
                  if NVL(ln_codigo_empleado,0)<>empl.codigo_empleado then 
                        --ejecuta el comando del ultimo registro
                        ln_comando_cadena:=length(lv_comando);

                        if ln_comando_cadena is not null or ln_comando_cadena>0 then 
                          
                            --sirve para llenar los campos q no se utilizaron al generar el rol
                            LOOP
                              if Ln_Bandera>=135 then 
                                  exit;
                              end if;
                              lv_comando:=lv_comando || 0 || ',' ||
                                   chr(39) || 'VACIO' || chr(39) || ',' ||
                                   0 || ',';
                              ln_bandera:=ln_bandera+3;
                            end loop;
                  
                            lv_comando:=substr(lv_comando,1,length(lv_comando)-1) ||' from dual';
                            c_sqlstm := dbms_sql.open_cursor;
                            dbms_sql.parse ( c_sqlstm, lv_comando, 1 );
                            Ok := dbms_sql.execute ( c_sqlstm );  
                            --DBMS_SQL.CLOSE_CURSOR(c_sqlstm);                      
                            Ln_Bandera:=12;
                        end if;
                        lv_inserta_cabecera:='N';
                  end if;
                  
                  if lv_inserta_cabecera='N' then
                     lv_fecha_rol:=to_char(pd_fecha_rol,'dd/mm/yyyy');
                         
                     lv_comando:='insert into nom_rol_imprime select ' || 
                     empl.tipo_rol || ',' ||
                     empl.tipo_empleado || ',' ||
                     'to_date(' || chr(39) || lv_fecha_rol || chr(39) || ',' || chr(39) || 'dd/mm/yyyy' || chr(39) || ')'  || ',' || 
                     chr(39) || 'N' || chr(39) || ' as cerrado ' || ',' ||
                     empl.codigo_empleado || ',' ||
                     chr(39) || empl.nombre_empleado || chr(39) || ',' ||
                     empl.codigo_cargo || ',' ||
                     chr(39) || NVL(empl.cargo,'') || chr(39) || ',' ||
                     chr(39) || empl.dep_codigo || chr(39) || ',' ||
                     chr(39) || NVL(empl.desc_depar,'') || chr(39) || ',' ||
                     chr(39) || NVL(empl.suc_labora,'') || chr(39) || ',' ||
                     chr(39) || NVL(pv_observaciones,'') || chr(39) || ',' ||
                     empl.rub_codigo || ',' ||
                     chr(39) || empl.rub_abreviado || chr(39) || ',' ||
                     empl.valor || ',';                 
                       
                     lv_inserta_cabecera:='S';
                     ln_codigo_empleado:=empl.codigo_empleado;
                  else
                     lv_comando:=lv_comando || empl.rub_codigo || ',' ||
                     chr(39) || empl.rub_abreviado || chr(39) || ',' ||
                     empl.valor || ',';
                  end if;
                  ln_bandera:=ln_bandera+3;
                  
              end loop;
              
              --sirve para llenar los campos q no se utilizaron al generar el rol
              LOOP
                if Ln_Bandera>=135 then 
                    exit;
                end if;
                lv_comando:=lv_comando || 0 || ',' ||
                     chr(39) || 'VACIO' || chr(39) || ',' ||
                     0 || ',';
                ln_bandera:=ln_bandera+3;
              end loop;

              --ejecuta el comando del ultimo registro
              ln_comando_cadena:=length(lv_comando);
              if ln_comando_cadena is not null or ln_comando_cadena>0 then 
                  lv_comando:=substr(lv_comando,1,length(lv_comando)-1) ||' from dual';
                  c_sqlstm := dbms_sql.open_cursor;
                  dbms_sql.parse ( c_sqlstm, lv_comando, 1 );
                  Ok := dbms_sql.execute ( c_sqlstm );
                  DBMS_SQL.CLOSE_CURSOR(c_sqlstm);
              end if;
                                      
        end if;
        
        
        ------------------genera la tabla que imprime la sabana
        i:=0;
      
        begin
            select min(codigo_empleado)
            into ln_codigo_empleado
            from nom_rol_imprime
            where fecha_rol=pd_fecha_rol
            and tipo_rol=pn_tipo_rol
            and tipo_empleado=pn_tipo_empleado;
        exception when others then
            pv_error:='--pk_nominas.p_imprime_rol- Error tratar de obtener datos de tabla nom_rol_imprime ' || sqlerrm;
            return;
        end;

        lv_rubros:='';
        
        LOOP
            if i=41 then 
                exit;
            end if;
                
            lv_campo_val_rub:='codigo_rubro_' || i;
            lv_campo_abreviado:='abreviado_rub_' || i;
                 
            lv_fecha_rol:=to_char(pd_fecha_rol,'dd/mm/yyyy');

            delete from nom_ejecuta_comando 
            where codigo_usuario=pn_codigo_usuario;
                
            lv_sentencia:='insert into nom_ejecuta_comando ' 
            || 'select ' 
            || pn_codigo_usuario || ','
            || lv_campo_val_rub || ','
            || lv_campo_abreviado
            || ' from nom_rol_imprime where fecha_rol=' 
            || 'to_date(' || chr(39) || lv_fecha_rol || chr(39) || ',' || chr(39) || 'dd/mm/yyyy' || chr(39) || ')' 
            || ' and codigo_empleado=' || ln_codigo_empleado
            || ' and tipo_rol=' || pn_tipo_rol
            || 'and tipo_empleado=' || pn_tipo_empleado;

              --ejecuta el comando del ultimo registro
            begin
                c_sqlstm := dbms_sql.open_cursor;
                dbms_sql.parse ( c_sqlstm, lv_sentencia, 1 );
                Ok := dbms_sql.execute ( c_sqlstm );      
                DBMS_SQL.CLOSE_CURSOR(c_sqlstm);                  
            exception when others then
                pv_error:='--pk_nominas.p_imprime_rol-  Error al verificar si existe el rubro'
                || ' comando: ' || lv_sentencia
                ||' '|| sqlerrm;
                return;
            end;

            --extrae el dato resultado de la ejecucion de la formula  
            begin
              select valor, texto
              into ln_resultado, lv_abreviado
              from nom_ejecuta_comando
              where codigo_usuario=pn_codigo_usuario;
                                          
            exception when others then
              pv_error:='-p_ejecuta_formula_rol- Error al extraer el valor de la formula..';
              return;
            end;

            if NVL(ln_resultado,0)=0 then  
               EXIT;  -- exit loop
            end if;
            ---
                
            lv_abreviado:=trim(lv_abreviado); 
            lv_rubros:=lv_rubros || 'valor_rub_' || i || ' as ' || lv_abreviado || '_' || trim(to_char(ln_resultado,'99')) || ',';
                      
            i:=i+1;                   
        END LOOP;


       lv_nombretabla:='sabana_rol_' ||pn_codigo_usuario;
       --elimino las tabla temporal
       
       lv_comando:='select count(*) from '||lv_nombretabla;
        begin
            c_sqlstm := dbms_sql.open_cursor;
            dbms_sql.parse ( c_sqlstm, lv_comando, 1 );
            Ok := dbms_sql.execute ( c_sqlstm );  
            DBMS_SQL.CLOSE_CURSOR(c_sqlstm);                      
        exception when others then
          ln_bandera := 10000000000;
        end;

       if Ln_Bandera<>10000000000 then
          lv_comando := 'drop table ' || lv_nombretabla ;

          begin
              c_sqlstm := dbms_sql.open_cursor;
              dbms_sql.parse ( c_sqlstm, lv_comando, 1 );
              Ok := dbms_sql.execute ( c_sqlstm );      
              DBMS_SQL.CLOSE_CURSOR(c_sqlstm);                 
          exception when others then
              pv_error:='--pk_nominas.p_imprime_rol-  Error al eliminar tabla temporal'
              || ' comando: ' || lv_comando
              ||' '|| sqlerrm;
              return;
          end;
       end if;

        lv_rubros:=substr(lv_rubros,1,length(lv_rubros)-1);
            
         lv_comando:='create table '|| lv_nombretabla ||' as ' ||
        'select r.tipo_rol,  r.tipo_empleado, r.fecha_rol, r.cerrado, r.codigo_empleado,(Select n.NUMERO_IDENTIFICACION from nom_empleados n where n.codigo_empleado=r.codigo_empleado   )id, r.nombre_empleado, r.codigo_cargo, r.cargo, r.dep_codigo, r.nombre_dep,r.suc_labora,r.observaciones,'
       -- ||'(Select n.NUMERO_IDENTIFICACION from nom_empleados n where n.codigo_empleado=r.codigo_empleado   )id,'
        || lv_rubros 
        || ' from nom_rol_imprime r where r.fecha_rol=' 
        || 'to_date(' || chr(39) || lv_fecha_rol || chr(39) || ',' || chr(39) || 'dd/mm/yyyy' || chr(39) || ')' 
        || ' and r.tipo_rol=' || pn_tipo_rol
        || 'and r.tipo_empleado=' || pn_tipo_empleado ;
            
        --ejecuta el comando del ultimo registro
        begin
            c_sqlstm := dbms_sql.open_cursor;
            dbms_sql.parse ( c_sqlstm, lv_comando, 1 );
            Ok := dbms_sql.execute ( c_sqlstm );      
            DBMS_SQL.CLOSE_CURSOR(c_sqlstm);                  
        exception when others then
            pv_error:='--pk_nominas.p_imprime_rol- Error al Generar la tabla de impresion de la sabana del Rol..' 
            || ' comando: ' || lv_comando
            ||' '|| sqlerrm;
            return;
        end;            
        
        
        pv_nombre_tabla_rol:=lv_nombretabla;
        pv_mensaje:='Impresion Ok.';

    EXCEPTION WHEN others THEN
      pv_error:='Error General: ' || sqlerrm;
    END P_IMPRIME_ROL;

     --=====================================================================
     --=====================================================================
     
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
                             Pv_Mensajeria        OUT VARCHAR2,
                             Pv_Error             out varchar2
                             )
  IS
   LV_ERROR                    VARCHAR2(2000):=NULL; 
   lv_continua                 varchar2(1):=null;
   
   lb_foto                    blob;
   lb_firma                   blob;
   ln_codigo_documento        number;
   ln_codigo_grupo            number;
   ln_existe                  number;
    
  BEGIN
       
    begin
      /*select count(*)
      into ln_existe 
      from socios
      where codigo_socio=Pn_CodigoSocio;*/
      SELECT count(*)
      INTO ln_existe 
      FROM VIMACOOP.PERS_PERSONAS p
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
           left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
      WHERE p.codigo_persona = Pn_CodigoSocio;

    exception when others then
      Pv_Error:='PK_NOMINA.P_RECUPERA_SOCIOS<br>Error al verificar el codigo del socio: ' || sqlerrm;
      return;
    end;
    
    if ln_existe=0 then
      Pv_Error:='El codigo ' || Pn_CodigoSocio || ' no pertenece a ningun socio de la cooperativa.';
      return;
    end if;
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
          SELECT vimacoop.F_NOMBRE_ARCHIVOS_DOCU(p.codigo_persona,'B11_F_PAR11_CLI',3,3)
          INTO lb_foto
          FROM VIMACOOP.pers_personas p
          WHERE p.codigo_persona = Pn_CodigoSocio;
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
          SELECT vimacoop.F_NOMBRE_ARCHIVOS_DOCU(p.codigo_persona,'B11_F_PAR11_CLI',3,174)
          INTO lb_firma
          FROM VIMACOOP.pers_personas p
          WHERE p.codigo_persona = Pn_CodigoSocio;         
    exception when no_data_found then
        null;
    when others then 
        null;
    end;  


      OPEN C_BUSCA_CLIENTES FOR
        /*select codigo_socio, sing_numsoli, codigo_estado_soli, 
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
        codigo_usuario, codigo_sucursal, 
         --agreagado and codigo_empresa=socios.codigo_empresa
        (select descripcion  from sifv_sucursales where codigo_sucursal=S.codigo_sucursal and codigo_empresa=S.codigo_empresa) NOMBRE_SUCURSAL,
        codigo_empresa, mcli_contrasena, mcli_flag, mcli_nucleo_familiar, codigo_clase_persona, 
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
        NVL((SELECT SING_CEDULA_REP1 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') SING_CEDULA_REP1,
        NVL((SELECT SING_IDENF_REP2 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') SING_IDENF_REP2,
        NVL((SELECT SING_CEDULA_REP2 FROM SOCIOS_SOLISOC_PERS_JURIDICA WHERE CODIGO_SOCIO=S.CODIGO_SOCIO AND CODIGO_EMPRESA=S.CODIGO_EMPRESA),'M') SING_CEDULA_REP2,
        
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
        
         S.Tiene_Cuen_Otr_Ins_Finan, S.Tiene_Finalidad_Lucro
        
        from socios S
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;*/
        SELECT  p.codigo_persona as codigo_socio, 
                p.codigo_persona as sing_numsoli, 
              
              ( select estado 
                from VIMACOOP.sifv_tipos_relacion_institucion
                where codigo_relacion = pri.codigo_relacion 
              ) as codigo_estado_soli, 
              
              (select estado from VIMACOOP.pers_personas_relacion_institucion 
              where codigo_persona = p.codigo_persona
              and fecha_asignacion = (select max(fecha_asignacion) 
                                     from VIMACOOP.pers_personas_relacion_institucion 
                                     where codigo_persona = p.codigo_persona)) as codigo_estado_soli,
              
                case when ( select estado from VIMACOOP.sifv_tipos_relacion_institucion
                            where codigo_relacion = pri.codigo_relacion ) = 1 then 'Normal' 
                     when ( select estado from VIMACOOP.sifv_tipos_relacion_institucion
                            where codigo_relacion = pri.codigo_relacion ) = 0 then 'Eliminado' 
                else 'No Definido' end as nombre_estado_soli,
                  
                (select case when estado = 1 then 'Normal' 
                            when estado =  0 then 'Eliminado' else 'No Definido' end estado
                 from VIMACOOP.sifv_tipos_relacion_institucion
                where codigo_relacion =
                (select codigo_relacion from VIMACOOP.pers_personas_relacion_institucion 
                where codigo_persona = p.codigo_persona
                and fecha_asignacion = (select max(fecha_asignacion) 
                                       from VIMACOOP.pers_personas_relacion_institucion 
                                       where codigo_persona = p.codigo_persona))) as nombre_estado_soli,
                  
                p.numero_identificacion as nombre_identificacion,
              ( select ti.abreviado from VIMACOOP.sifv_tipos_identificaciones ti
                where ti.codigo_tipo_identificacion = p.codigo_tipo_identificacion ) as codigo_identificacion,
                
                p.numero_identificacion as mcli_numero_id, 
                pn.apellido_materno     as mcli_apellido_mat,
                pn.apellido_paterno     as mcli_apellido_pat, 
                pn.nombres              as mcli_nombres, 
                pn.codigo_estado_civil  as codigo_estado_civil,
              ( case when pn.codigo_estado_civil = 1 then 'CASADO(A)' 
                     when pn.codigo_estado_civil = 2 then 'SOLTERO(A)'
                     when pn.codigo_estado_civil = 3 then 'DIVORCIADO(A)'
                     when pn.codigo_estado_civil = 4 then 'VIUDO(A)'
                     when pn.codigo_estado_civil = 5 then 'UNION LIBRE' 
                else 'NO DEFINIDO' end
              ) as nombre_estado_civil,
              case when pn.codigo_genero = 2 then 'M' 
                     when pn.codigo_genero = 1 then 'F' 
                else 'NO DEFINIDO' end as mcli_sexo,
                  
                case when pn.codigo_genero = 2 then 'MASCULINO' 
                     when pn.codigo_genero = 1 then 'FEMENINO' 
                else 'NO DEFINIDO' end as nombre_sexo, 

                pn.codigo_profesion, 
              ( select p.nombre from VIMACOOP.sifv_profesiones p 
                where p.codigo_profesion = pn.codigo_profesion
              ) as nombre_profesion,
                
                pn.codigo_pais_nacimiento||
                pn.codigo_provincia_nacimiento||
                pn.codigo_ciudad_nacimiento||
                pn.codigo_parroquia_nacimiento as mcli_lugnaci,
                
              /*( select descripcion from (select  pais||' - '||provincia||' - '||canton ||' - '||parroquia descripcion,
                                                 lpad(codigo_pais,2,'0')||
                                                 lpad(codigo_provincia,2,'0')||
                                                 lpad(codigo_ciudad,2,'0')||
                                                 trim(lpad(codigo_parroquia,2,'0')) codigo
                                         from v_lugares a where  codigo_pais='1'--ecuador
                                         union all
                                         select pais, to_char(codigo_pais) codigo 
                                         from v_lugares a where  codigo_pais<> '1'-- diferente de ecuador
                                        ) 
                where codigo = pn.codigo_pais_nacimiento||pn.codigo_provincia_nacimiento||pn.codigo_ciudad_nacimiento||pn.codigo_parroquia_nacimiento
                and rownum   = 1 
              ) as nombre_lugnaci,*/
              
              ( select vl.pais||'/'||vl.provincia||'/'||vl.ciudad||'/'||vl.parroquia
              from VIMACOOP.VISTA_LUGARES  vl              
              where vl.codigo_lugar = pn.codigo_pais_nacimiento||'-'||pn.codigo_provincia_nacimiento||'-'||pn.codigo_ciudad_nacimiento||'-'||pn.codigo_ciudad_nacimiento
            ) as nombre_lugnaci,
              
                pn.fecha_nacimiento         as mcli_fecnaci, 
                pn.codigo_nivel_instruccion as codigo_instruccion, 
              
              ( select ni.nombre 
                from VIMACOOP.sifv_niveles_instruccion ni
                where ni.codigo_nivel_instruccion = pn.codigo_nivel_instruccion
              ) as nombre_instruccion,
              
               ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) codigo_sucursal, 
              ( select ag.nombre_agencia
                from VIMACOOP.sifv_agencias ag
                where ag.codigo_agencia =( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
              ) as nombre_agencia,
              
                p.codigo_tipo_persona as sing_tipopersona, 
              ( select tp.descripcion
                from VIMACOOP.Sifv_Tipos_Personas tp
                where tp.codigo_tipo_persona = p.codigo_tipo_persona
              ) as nombre_tipopersona,
                
                pnn.razon_social as mcli_razon_social, 
                
              ( select count(*) 
                from vimacoop.pers_familiares 
                where codigo_persona_familiar = p.codigo_persona
              ) as mcli_cargas_fami, 

                p.observaciones as mcli_observac, 
              ( select ppn.apellido_paterno||' '||ppn.apellido_materno
                from VIMACOOP.pers_personas_naturales ppn
                     inner join VIMACOOP.pers_representantes ppr on ppr.codigo_persona_repres = ppn.codigo_persona
                     left  join VIMACOOP.pers_personas pp on pp.codigo_persona = ppn.codigo_persona
                where ppr.codigo_persona = p.codigo_persona
                and ppr.codigo_tipo_representante = 1 and ppr.estado = 1 and rownum = 1
              ) as mcli_apellido_repres1,   
                     
              ( select ppn.nombres
                from VIMACOOP.pers_personas_naturales ppn
                     inner join VIMACOOP.pers_representantes ppr on ppr.codigo_persona_repres = ppn.codigo_persona
                     left  join VIMACOOP.pers_personas pp on pp.codigo_persona = ppn.codigo_persona
                where ppr.codigo_persona = p.codigo_persona
                and ppr.codigo_tipo_representante = 1 and ppr.estado = 1 and rownum = 1
              ) as mcli_nombre_repres1,   
              
                'No_Definido' as mcli_apellido_repres2, 
                'No_Definido' as mcli_nombre_repres2, 

                p.fecha_usuario_registra          as mcli_fecha_hora_sis, 
                p.codigo_usuario_registra as codigo_usuario, 
               ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)           as codigo_sucursal,
              
              ( select ag.nombre_agencia
                from VIMACOOP.sifv_agencias ag
                where ag.codigo_agencia =( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
              ) as nombre_sucursal,
              
                '1' as codigo_empresa, 
                0   as mcli_contrasena, 
                1   as mcli_flag, 
              
              ( select count(*) 
                from vimacoop.pers_familiares 
                where codigo_persona_familiar = p.codigo_persona
              ) as mcli_nucleo_familiar, 
                   
                p.codigo_tipo_persona as codigo_clase_persona, 
                'no definido'         as observacion_profesion, 
                
              ( select codigo_tipo_representante from VIMACOOP.Pers_Representantes
                where  codigo_persona         = p.codigo_persona 
                and codigo_tipo_representante = 3 
                and estado                    = 1
              ) as apoderado, 
                    
              ( select pp.numero_identificacion
                from VIMACOOP.pers_personas pp
                     left join VIMACOOP.pers_personas_naturales  ppnn on ppnn.codigo_persona = pp.codigo_persona
                     inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona = pp.codigo_persona
                           and pr.estado = 1
                where pr.codigo_persona = p.codigo_persona 
              ) as aponumid, 
              
             ( select ppnn.apellido_paterno||' '||ppnn.apellido_materno||' '||ppnn.nombres
               from VIMACOOP.pers_personas pp
                    left join VIMACOOP.pers_personas_naturales  ppnn on ppnn.codigo_persona = pp.codigo_persona
                    inner join VIMACOOP.Pers_Representantes pr on pr.codigo_persona = pp.codigo_persona
                        and pr.estado = 1
               where pr.codigo_persona = p.codigo_persona 
             ) as aponom, 
                   
               'no_definido' as codigo_anterior_migra, 
         nvl(( select correo_electronico from VIMACOOP.pers_correos_electronicos
               where codigo_persona = pn.codigo_persona
               and   principal      = 1
               and   estado         = 1
             ), ( select correo_electronico from VIMACOOP.pers_correos_electronicos
                  where codigo_persona = pnn.codigo_persona
                  and   principal      = 1
                  and   estado         = 1)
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
               from v_datos_socios vs 
               where codigo_socio = p.codigo_persona 
             ) as benef_muerte,     
                     
             ( select vs.origen_ingreso_econ
               from v_datos_socios vs 
               where codigo_socio = p.codigo_persona 
             ) as origen_ingreso_econ,
                   
               'no_definido' as causal_vinculacion,
               '0'           as fecha_vinculacion,
               'N'           as mcli_tiene_seguro,
             ( select vs.tipo_rela_coop
               from v_datos_socios vs where codigo_socio = p.codigo_persona 
             ) as tipo_rela_coop,

                
             ( select vs.expo_politica
               from v_datos_socios vs where codigo_socio = p.codigo_persona 
             ) as expo_politica, 
                   
             ( select cargo from VIMACOOP.Pers_Expuestas_Politicamente
               where codigo_persona = p.codigo_persona 
             ) as cargo_politico, 
                   
             ( select institucion_publica from VIMACOOP.Pers_Expuestas_Politicamente
               where codigo_persona = p.codigo_persona 
             ) as vinculo_politico,    
         
             ( select cargo from VIMACOOP.Pers_Expuestas_Politicamente
               where codigo_persona = p.codigo_persona 
             ) as nomb_personapol, 
                     
             ( select institucion_publica from VIMACOOP.Pers_Expuestas_Politicamente
               where codigo_persona = p.codigo_persona 
             ) as vinculo_personapol,
                   
               'no_definido' as fecha_desvinculacion, -- verificar si este campo es necesario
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
                          where codigo_socio = p.codigo_persona) between 1    and 1.5 then '#32CD32'
                    when (select total_ponderado from ri_matriz_factores
                          where codigo_socio = p.codigo_persona) between 1.6  and 2   then '#FFFF00'
                    when (select total_ponderado from ri_matriz_factores
                          where codigo_socio = p.codigo_persona) between 2.01 and 2.5 then '#FF9933'
                    when (select total_ponderado from ri_matriz_factores
                          where codigo_socio = p.codigo_persona) between 2.6  and 3   then '#CC0000' end
             ) as color_ponderacion, 
                     
             ( case when (select total_ponderado from ri_matriz_factores
                          where codigo_socio = p.codigo_persona ) between 1    and 1.5 then 'Riesgo Bajo'
                    when (select total_ponderado from ri_matriz_factores
                          where codigo_socio = p.codigo_persona ) between 1.6  and 2   then 'Riesgo Medio'
                    when (select total_ponderado from ri_matriz_factores
                          where codigo_socio = p.codigo_persona ) between 2.01 and 2.5 then 'Riesgo Alto'
                    when (select total_ponderado from ri_matriz_factores
                          where codigo_socio = p.codigo_persona ) between 2.6  and 3   then 'Riesgo Extremo' end
             ) as descrip_riesgo, 
                   
             ( select nivel_riesgo_socio from ri_matriz_factores
               where codigo_socio = p.codigo_persona ) as nivel_riesgo_socio,
                     
             ( select codigo_riesgo from ri_matriz_factores
               where codigo_socio = p.codigo_persona ) as codigo_riesgo,
                         
               'N'                 as tiene_cuen_otr_ins_finan, 
               pnn.finalidad_lucro as tiene_finalidad_lucro

        FROM VIMACOOP.Pers_Personas p
             left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona 
             left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
             inner join VIMACOOP.pers_personas_relacion_institucion pri on pri.codigo_persona = p.codigo_persona
                   and pri.codigo_relacion = 1
        WHERE p.codigo_persona   = pn_codigosocio;
      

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
        /*select 
               nvl(NUMERO,0) numero,nvl(COMPANIA,'.') COMPANIA,
               OBSERVACIONES
        from  SOCIOS_NUMEROS_CEL
        where codigo_socio   = Pn_CodigoSocio
        and   codigo_empresa = Pn_CodigoEmpresa;*/
      SELECT nvl(tm.numero,0) as numero,
           ( select op.nombre from VIMACOOP.sifv_operadoras_movil op
             where op.codigo_operadora = tm.codigo_operadora) as compania,
             tm.observaciones, tm.numero_registro as num_reg
      FROM  VIMACOOP.pers_telefonos_movil tm
      WHERE tm.codigo_persona in Pn_CodigoSocio
      AND   tm.numero_registro = ( select max(numero_registro)
                                   from VIMACOOP.pers_telefonos_movil 
                                   where codigo_persona in Pn_CodigoSocio )
      AND rownum = 1;         

      OPEN C_BUSCA_CARGAS_FAM FOR
         /*SELECT to_char(CODIGO_PARENTESCO) CODIGO_PARENTESCO,    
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
         and   codigo_empresa = Pn_CodigoEmpresa;*/
      SELECT  pf.codigo_parentesco,
            ( select sp.nombre from VIMACOOP.sifv_parentescos sp
              where sp.codigo_parentesco = pf.codigo_parentesco 
            ) as nombre_parentesco,
                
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
                
              'no_definido' as nombre_estab_edu, 
              pf.observacion as obser, 
                
            ( select p.numero_identificacion
              from VIMACOOP.Pers_Personas p
                   left join VIMACOOP.pers_personas_naturales pn on p.codigo_persona = pn.codigo_persona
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
        mcli_telefono_celular, tipo_sector, num_registro, mcli_barrio, mcli_lat, mcli_long, marginal
        FROM SOCIOS_DIRECCIONES SD
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
        SELECT  '1' as codigo_empresa, 
                pd.codigo_persona as codigo_socio, 
                pd.codigo_pais||pd.codigo_provincia||pd.codigo_ciudad||pd.codigo_parroquia as mcli_lugar_dir, 
                
              /*( select descripcion from ( select pais||' - '||provincia||' - '||canton ||' - '||parroquia descripcion,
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
              ) as nombre_lugar_dir,*/
              ( select vl.pais||'/'||vl.provincia||'/'||vl.ciudad||'/'||vl.parroquia
              from VIMACOOP.VISTA_LUGARES  vl              
              where vl.codigo_lugar = pd.codigo_pais||'-'||pd.codigo_provincia||'-'||pd.codigo_ciudad||'-'||pd.codigo_parroquia            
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

              round(( select vs.tiempo_resid_dir
                from v_datos_socios vs where codigo_socio = pd.codigo_persona 
              ),0) as tiempo_residencia,
              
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
                pd.es_marginal     as marginal
         
        FROM VIMACOOP.pers_direcciones pd
        WHERE pd.codigo_persona   = Pn_CodigoSocio
        AND   pd.numero_registro  = ( select max(numero_registro)
                                      from VIMACOOP.pers_direcciones 
                                      where codigo_persona = Pn_CodigoSocio ) 
        AND rownum                = 1
        ORDER BY fecha_ingreso;
        
      OPEN C_BUSCA_ACTIVIDADES_PRIN FOR
        /*select codigo_empresa, codigo_socio, tiempo_act_principal, 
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
        --and   rownum = 1;*/
        SELECT  '1' as codigo_empresa, 
                fi.codigo_persona as codigo_socio, 
                case when (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 31 then (select trunc(sysdate) - trunc(fi.fecha_ingreso) from dual)
                     when (trunc(sysdate) - trunc(fi.fecha_ingreso)) >  31 and (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 360
                                          then (select months_between(trunc(sysdate),trunc(fi.fecha_ingreso)) from dual)
                else (select trunc(months_between(trunc(sysdate),trunc(fi.fecha_ingreso))/12) from dual)
                end as tiempo_act_principal, 
                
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
                and rownum                   = 1 
              ) as telefono, 
               
                fi.cargo,
                to_char(fi.fecha_ingreso,'dd/MM/YYYY') as fecha_ingreso, 
                fi.razon_social                        as razon_social, 
               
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
                where ac.codigo = fi.codigo_actividad 
              ) as nombre_industria_nivel1

        FROM VIMACOOP.pers_fuentes_ingreso fi
        WHERE fi.codigo_persona = pn_codigosocio
        AND ingresos_mensuales in ( select max(ingresos_mensuales) from VIMACOOP.pers_fuentes_ingreso
                                    where codigo_persona = pn_codigosocio); 
                                           
      OPEN C_BUSCA_ACTIVIDADES_SECU FOR
        /*select codigo_empresa, codigo_socio, tiempo_act_sec, 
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
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
        SELECT  
                '1'               as codigo_empresa, 
                fi.codigo_persona as codigo_socio, 
                
                case when (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 31 then (select trunc(sysdate) - trunc(fi.fecha_ingreso) from dual)
                     when (trunc(sysdate) - trunc(fi.fecha_ingreso)) >  31 and (trunc(sysdate) - trunc(fi.fecha_ingreso)) <= 360
                                            then (select months_between(trunc(sysdate),trunc(fi.fecha_ingreso)) from dual)
                else (select trunc(months_between(trunc(sysdate),trunc(fi.fecha_ingreso))/12)from dual)
                end as tiempo_act_sec, 
                
                codigo_actividad as codigo_sector, 
                
              ( select aec.descripcion  
                from VIMACOOP.sifv_actividades_economicas aec
                where aec.codigo= fi.codigo_actividad 
              ) as nombre_sector,
                
                fi.calle_principal||' '||fi.numero||' '||fi.calle_secundaria as direccion, 
                
              ( select nvl(numero,null) from VIMACOOP.pers_telefonos_fijo tf
                where codigo_persona   = fi.codigo_persona
                and tf.numero_registro = (select max(numero_registro) from VIMACOOP.pers_telefonos_fijo
                                          where codigo_persona = fi.codigo_persona)
                and tf.codigo_tipo_pertenece = 2
                and rownum                   = 1 
              ) as telefono, 
              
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

                'no definido'      as observaciones, 
                fi.fecha_ingreso   as fecha_ingreso, 
                fi.numero_registro as num_registro, 
                
              ( select ac.codigo 
                from VIMACOOP.sifv_actividades_economicas ac
                where ac.nivel = 2 and substr(ac.codigo,1,3) = substr(fi.codigo_actividad,1,3)
              ) as codigo_subsector, 
                
              ( select ac.descripcion 
                from VIMACOOP.sifv_actividades_economicas ac
                where ac.nivel = 2 and substr(ac.codigo,1,3) = substr(fi.codigo_actividad,1,3)
              ) as nombre_subsector,

              ( select ac.Codigo 
                from VIMACOOP.sifv_actividades_economicas ac
                where ac.codigo = fi.codigo_actividad 
              ) as codigo_industria_nivel1,

              ( select ac.descripcion 
                from vimacoop.sifv_actividades_economicas ac
                where ac.codigo = fi.codigo_actividad
              ) as nombre_industria_nivel1 

        FROM VIMACOOP.pers_fuentes_ingreso fi
        WHERE codigo_persona = Pn_CodigoSocio
        AND numero_registro in ( select max(numero_registro) from VIMACOOP.pers_fuentes_ingreso
                                 where codigo_persona = Pn_CodigoSocio and principal=0 )
        AND principal = 0 and rownum = 1;        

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
        /*select codigo_socio, refb_tipo_cta, refb_num_cta, refb_nom_inst, refb_cifras, 
        refb_observac, codigo_empresa, num_registro 
        from socios_referencias_bancarias
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
      SELECT vs.codigo_socio, 
             vs.tipo_cuenta_rb  as refb_tipo_cta, 
             vs.num_cta_rb      as refb_num_cta, 
             vs.institucion_rb  as refb_nom_inst, 
             vs.cifras_rb       as refb_cifras,
             vs.observac_rb     as refb_observac, 
             '1'                as codigo_empresa, 
             vs.num_reg_rb      as num_registro
      FROM  v_datos_socios vs 
      WHERE vs.codigo_socio = Pn_CodigoSocio;
      
      OPEN C_BUSCA_REF_PERSONALES FOR
        /*select num_registro id, null numero_identificacion,null apellido_pat, null apellido_mat, 
               rper_nombre nombres, rper_direccion domicilio, rper_telefono telefono, 1 codigo_parentesco, 
               null lugar_trabajo, null descrip_lugar_trabajo, null telefono_trab, null observaciones
        FROM  SOCIOS_REFERENCIAS_PERSONALES
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
       /* SELECT      
               ( select rfp.numero_registro
                 from VIMACOOP.Pers_Referencias_Personales rfp
                 where rfp.codigo_persona = p.codigo_persona
                 and numero_registro in ( select max(numero_registro) from VIMACOOP.Pers_Referencias_Personales
                                          where codigo_persona = p.codigo_persona)
                 and rownum           = 1 
               ) as id,

               ( select rp.numero_identificacion
                 from VIMACOOP.Pers_Referencias_Personales rfp
                      inner join VIMACOOP.pers_personas rp on rp.codigo_persona = rfp.codigo_persona
                      left  join VIMACOOP.pers_personas_naturales rpn on rpn.codigo_persona = rfp.codigo_persona
                 where rfp.codigo_persona = p.codigo_persona
                 and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Referencias_Personales
                                         where codigo_persona = p.codigo_persona)
                 and rownum           = 1 
               ) as numero_identificacion,

               ( select rpn.apellido_paterno
                 from VIMACOOP.Pers_Referencias_Personales rfp
                      inner join VIMACOOP.pers_personas rp on rp.codigo_persona = rfp.codigo_persona
                      left  join VIMACOOP.pers_personas_naturales rpn on rpn.codigo_persona = rfp.codigo_persona
                 where rfp.codigo_persona = p.codigo_persona
                 and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Referencias_Personales
                                         where codigo_persona = p.codigo_persona)
                 and rownum           = 1 
               ) as apellido_pat,
               
               ( select rpn.apellido_materno
                 from VIMACOOP.Pers_Referencias_Personales rfp
                      inner join VIMACOOP.pers_personas rp on rp.codigo_persona = rfp.codigo_persona
                      left  join VIMACOOP.pers_personas_naturales rpn on rpn.codigo_persona = rfp.codigo_persona
                 where rfp.codigo_persona = p.codigo_persona
                 and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Referencias_Personales
                                         where codigo_persona = p.codigo_persona)
                 and rownum           = 1 
               ) as apellido_mat,
                    
               ( select rpn.nombres
                 from VIMACOOP.Pers_Referencias_Personales rfp
                      inner join VIMACOOP.pers_personas rp on rp.codigo_persona = rfp.codigo_persona
                      left  join VIMACOOP.pers_personas_naturales rpn on rpn.codigo_persona = rfp.codigo_persona
                 where rfp.codigo_persona = p.codigo_persona
                 and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Referencias_Personales
                                         where codigo_persona = p.codigo_persona)
                 and rownum           = 1 
               ) as nombres,     

               ( select rpn.nombres
                 from VIMACOOP.Pers_Referencias_Personales rfp
                      inner join VIMACOOP.pers_personas rp on rp.codigo_persona = rfp.codigo_persona
                      left  join VIMACOOP.pers_personas_naturales rpn on rpn.codigo_persona = rfp.codigo_persona
                 where rfp.codigo_persona = p.codigo_persona
                 and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Referencias_Personales
                                         where codigo_persona = p.codigo_persona)
                 and rownum           = 1 
               ) as nombres,     
               
               ( select vs.telefono_rp
                 from  v_datos_socios vs 
                 where codigo_socio = p.codigo_persona
               ) as domicilio,
                
               ( select vs.telefono_rp
                 from  v_datos_socios vs 
                 where codigo_socio = p.codigo_persona 
               ) as telefono,

               ( select rfp.codigo_parentesco
                 from VIMACOOP.Pers_Referencias_Personales rfp
                      inner join VIMACOOP.pers_personas rp on rp.codigo_persona = rfp.codigo_persona
                      left  join VIMACOOP.pers_personas_naturales rpn on rpn.codigo_persona = rfp.codigo_persona
                 where rfp.codigo_persona = p.codigo_persona
                 and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Referencias_Personales
                                         where codigo_persona = p.codigo_persona)
                 and rownum           = 1 
               ) as codigo_parentesco,
               
                 '1' as codigo_empresa,
               ( select rfp.numero_registro
                 from VIMACOOP.Pers_Referencias_Personales rfp
                      inner join VIMACOOP.pers_personas rp on rp.codigo_persona = rfp.codigo_persona
                      left  join VIMACOOP.pers_personas_naturales rpn on rpn.codigo_persona = rfp.codigo_persona
                 where rfp.codigo_persona = p.codigo_persona
                 and numero_registro in (select max(numero_registro) from VIMACOOP.Pers_Referencias_Personales
                                         where codigo_persona = p.codigo_persona)
                 and rownum           = 1 
               ) as num_registro,
               
               null lugar_trabajo, null descrip_lugar_trabajo, null telefono_trab, null observaciones          
            
        FROM VIMACOOP.pers_personas p
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona         
        WHERE p.codigo_persona = Pn_CodigoSocio;*/
        
        select RP.NUMERO_REGISTRO id,  null numero_identificacion,null apellido_pat, null apellido_mat,
         RP.NOMBRES, RP.DIRECCION domicilio, RP.TELEFONO, 1 codigo_parentesco, null lugar_trabajo, null descrip_lugar_trabajo, null telefono_trab, null observaciones
         from VIMACOOP.Pers_Referencias_Personales  RP WHERE codigo_persona = Pn_CodigoSocio;
        
      OPEN C_BUSCA_REF_COMERCIALES FOR
        /*select codigo_socio, reco_estableci, reco_deuda, reco_plazo, 
        reco_per_plazo, 
        case when substr(reco_per_plazo,1,1)='D' then 'Dia(s)'
        when substr(reco_per_plazo,1,1)='M' then 'Mes(es)'
        when substr(reco_per_plazo,1,1)='A' then 'A?o(s)'
        when substr(reco_per_plazo,1,1)='N' then 'No reportado' else 'No reportado' end nombre_per_plazo,
        reco_telefono, codigo_empresa, num_registro 
        from socios_referencias_comerciales
        WHERE CODIGO_SOCIO   = Pn_CodigoSocio
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
        SELECT      
               ( select rcp.codigo_persona
                 from  VIMACOOP.Pers_Referencias_Comerciales rcp
                 where rcp.codigo_persona = p.codigo_persona
                 and rcp.numero_registro in ( select max(numero_registro) from VIMACOOP.Pers_Referencias_Comerciales
                                              where codigo_persona = p.codigo_persona )
                 and rownum               = 1 
               ) as codigo_socio,
                       
               ( select rcp.establecimiento
                 from  VIMACOOP.Pers_Referencias_Comerciales rcp
                 where rcp.codigo_persona = p.codigo_persona
                 and rcp.numero_registro in ( select max(numero_registro) from VIMACOOP.Pers_Referencias_Comerciales
                                              where codigo_persona = p.codigo_persona )
                 and rownum               = 1 
               ) as reco_estableci,

               ( select rcp.monto_credito
                 from  VIMACOOP.Pers_Referencias_Comerciales rcp
                 where rcp.codigo_persona = p.codigo_persona
                 and rcp.numero_registro in ( select max(numero_registro) from VIMACOOP.Pers_Referencias_Comerciales
                                              where codigo_persona = p.codigo_persona )
                 and rownum               = 1 
               ) as reco_deuda,
               
               ( select rcp.plazo
                 from  VIMACOOP.Pers_Referencias_Comerciales rcp
                 where rcp.codigo_persona = p.codigo_persona
                 and rcp.numero_registro in ( select max(numero_registro) from VIMACOOP.Pers_Referencias_Comerciales
                                              where codigo_persona = p.codigo_persona )
                 and rownum               = 1 
               ) as reco_plazo,
               
               ( select (select descripcion from VIMACOOP.Sifv_Tipos_Tiempo
                         where codigo_tipo_tiempo = rcp.codigo_tipo_tiempo and rownum = 1)
                 from  VIMACOOP.Pers_Referencias_Comerciales rcp
                 where rcp.codigo_persona = p.codigo_persona
                 and rcp.numero_registro in ( select max(numero_registro) from VIMACOOP.Pers_Referencias_Comerciales
                                              where codigo_persona = p.codigo_persona )
                 and rownum               = 1 
               ) as reco_per_plazo,
               
               ( select case when codigo_tipo_tiempo = 1 then 'Dia(s)'
                             when codigo_tipo_tiempo = 2 then 'Mes(es)'
                             when codigo_tipo_tiempo = 3 then 'A?o(s)'
                             when codigo_tipo_tiempo = 0 then 'No reportado' 
                        else 'No reportado' end
                 from  VIMACOOP.Pers_Referencias_Comerciales rcp
                 where rcp.codigo_persona = p.codigo_persona
                 and rcp.numero_registro in ( select max(numero_registro) from VIMACOOP.Pers_Referencias_Comerciales
                                              where codigo_persona = p.codigo_persona )
                 and rownum               = 1 
               ) as nombre_per_plazo,

               ( select rcp.telefono
                 from  VIMACOOP.Pers_Referencias_Comerciales rcp
                 where rcp.codigo_persona = p.codigo_persona
                 and rcp.numero_registro in ( select max(numero_registro) from VIMACOOP.Pers_Referencias_Comerciales
                                              where codigo_persona = p.codigo_persona )
                 and rownum               = 1 
               ) as reco_telefono,
                 
                 '1'  as codigo_empresa,
               
               ( select rcp.numero_registro
                 from  VIMACOOP.Pers_Referencias_Comerciales rcp
                 where rcp.codigo_persona = p.codigo_persona
                 and rcp.numero_registro in ( select max(numero_registro) from VIMACOOP.Pers_Referencias_Comerciales
                                              where codigo_persona = p.codigo_persona )
                 and rownum               = 1 
               ) as num_registro
                 
        FROM VIMACOOP.pers_personas p
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona         
        WHERE p.codigo_persona = Pn_CodigoSocio;         

      OPEN C_BUSCA_DAT_CONY_CLI FOR
        /*select codigo_socio, codigo_empresa, mcli_sexo, 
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
        ) where codigo = mcli_lugnaci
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
        ) where codigo = trim(sc.mcli_lugnaci)
        and rownum=1) NACIONALIDAD,

        mcli_fecnaci, codigo_identificacion, 
        case when codigo_identificacion='C' THEN 'CEDULA' when codigo_identificacion='P' then 'PASAPORTE' else 'RUC' END DOCUMENTO,
        (SELECT DESCRIPCION FROM CONF_TIPOS_IDEN_T4 WHERE CODIGO=SC.CODIGO_IDENTIFICACION) NOMBRE_IDENTIFICACION,
        codigo_numero_id, mcli_nombres, mcli_apellidos, 
        ingresos_conyuge, lugtracon, num_registro, codigo_destino codigo_sector_activ_eco, 
        (select descripcion from  CONF_ACTIV_ECO_SOCIO where nivel =1 and codigo=sc.codigo_destino) nombre_sector_activ_eco,
        codigo_destino_det codigo_det_activ_eco,
        (select DESCRIPCION from CONF_ACTIV_ECO_SOCIO  where nivel =2 and substr(codigo,1,3) = sc.codigo_destino
        and codigo= codigo_destino_det) nombre_det_activ_eco,
         '2022-03-25' FECHA_INI_TRAB_CONY, '2022-03-25' FECHA_FIN_TRAB_CONY, null SEP_BIENES_CONY, null LUGAR_TRABAJO_CONY, null CARGO_CONY, null TRABAJA_CONY
        from socios_datos_conyuges sc
        WHERE SC.CODIGO_SOCIO   = Pn_CodigoSocio
        AND   SC.CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
      SELECT vs.codigo_socio,
             '1'                       as codigo_empresa,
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
             where tid.codigo_tipo_identificacion = vs.cod_id_cony
           ) as codigo_identificacion,
             
             case when vs.cod_id_cony  = '1' then 'CEDULA' 
                  when vs.cod_id_cony  = '2' then 'RUC' 
                  when vs.cod_id_cony  = '3' then 'PASAPORTE' 
             else 'REFUGIADO' end documento,
             
             vs.nombre_identifica_cony  as nombre_identificacion,
             vs.num_identifica_cony     as codigo_numero_id,
             vs.nombre_cony             as mcli_nombres, 
             vs.apellidos_cony          as mcli_apellidos, 
             vs.ingresos_cony           as ingresos_conyuge,
             vs.lugar_trab_cony         as lugtracon, 
             vs.num_reg_cony            as num_registro,
             vs.cod_ocupacion_cony      as codigo_sector_activ_eco,
             vs.nombre_ocupacion_cony   as nombre_sector_activ_eco,
             vs.cod_det_activ_eco_cony  as codigo_det_activ_eco,
             vs.nomb_det_activ_eco_cony as nombre_det_activ_eco,
             
             '2022-03-25'               as fecha_ini_trab_cony,
             '2022-03-25'               as fecha_fin_trab_cony,
             null                       as sep_bienes_cony,
             null                       as lugar_trabajo_cony,
             vs.cargo_cony              as cargo_cony,
             null                       as trabaja_cony
      FROM   v_datos_socios vs
      WHERE  codigo_socio = Pn_CodigoSocio;        

      OPEN C_BUSCA_DIR_CONY_CLI FOR
        /*SELECT Fecha_Ingreso,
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
        AND   CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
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
          /* 
          select sv.codigo_socio_v,socios.mcli_numero_id,socios.mcli_apellido_pat || ' ' || socios.mcli_apellido_mat||' '
          || socios.mcli_nombres nombre_socio_vincula,
          cod_parentesco,
          (select descripcion from socios_parentesco WHERE codigo_parentesco=SV.cod_parentesco) nombre_parentesco,
          observacion,(select max(mcli_telefonos) from socios_direcciones where codigo_socio=sv.codigo_socio_v) telefono ,
          sv.num_reg
          */
          /*select socios.mcli_numero_id identificacion_vinculado,socios.mcli_apellido_pat || ' ' || socios.mcli_apellido_mat||' '
                    || socios.mcli_nombres nombres_vinculado
          from socios_vinculados SV,SOCIOS
          where sv.codigo_socio_v=socios.codigo_socio and sv.codigo_socio=Pn_CodigoSocio
          AND sv.CODIGO_EMPRESA = Pn_CodigoEmpresa;*/
      SELECT  sv.codigo_socio_v,
              p.numero_identificacion as identificacion_vinculado,
              pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres as nombres_vinculado,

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
          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
          left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
      WHERE p.codigo_persona = pn_codigosocio;  

      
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

    ----------------------------------------
    PROCEDURE P_LISTA_TIPOS_ANTICIPO(c_consulta out ref_cursor,
                                     pv_error out varchar)
    AS    
        BEGIN
            pv_error:= '';

            OPEN c_consulta FOR 
              select * from nom_tipo_anticipos;
            
        EXCEPTION
        WHEN others THEN
          pv_error:='PROCEDIMIENTO : P_LISTA_TIPOS_ANTICIPO <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_TIPOS_ANTICIPO;     
    
    ----------------------------------------    
    PROCEDURE P_MANT_SOLICITUD_ANTICIPO(pn_numero_solicitud in number,
                                        PV_ACCION in varchar,
                                        pn_codigo_usuario in number,
                                        pn_codigo_empresa in number,
                                        pn_codigo_sucursal in number,
                                        pn_codigo_agencia in number,
                                        pn_codigo_empleado in number,
                                        pv_estado in varchar,
                                        pn_codigo_anticipo in number,
                                        pn_valor_anticipo in number,
                                        pv_solicitud_observaciones in varchar,
                                        pv_aprobacion_observaciones in varchar,
                                        pv_error out varchar)
      AS
        LN_EXISTE     number(4):= 0;
        LN_SEC        number:= 0;
        Ln_ValorMaxAnticipo number(16,2):=0;
        Lv_nombres_Empleado varchar2(100):=null; 
        Lv_cargo varchar2(100):=null; 
        Ld_FechaAnticipo date:=null; 
        
      begin
        IF to_char(sysdate,'DD') between 1 and 29 then
          BEGIN
            select round(sueldo*10/100,2),
                   mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres,
                   (select descripcion from Act_Cargos where codigo_cargo=Nom_Empleados.codigo_cargo),
                   trunc(sysdate)
            into Ln_ValorMaxAnticipo, Lv_nombres_Empleado, Lv_cargo, Ld_FechaAnticipo
            from Nom_Empleados
            where codigo_empleado=pn_codigo_empleado
            and codigo_empresa=pn_codigo_empresa;
          EXCEPTION WHEN OTHERS THEN
            Ln_ValorMaxAnticipo :=0;
            pv_error:= 'Revisar la ficha del empleado el campo Sueldo..No se realizo el anticipo...';
            return;
          END;
          
          if pn_valor_anticipo > Ln_ValorMaxAnticipo then
            pv_error:= 'El valor solicitado no corresponde al 10% de la remuneracion...';
            return;
          end if;            
                    
        else
          pv_error:= 'No puede realizar el anticipo en esta fecha..';
          return;
        end if;
        
          
        
        If PV_ACCION = 'GRABAR' then
            Select NVL(count(*), 0)
            Into LN_EXISTE
            From nom_anticipos
            Where codigo_empresa = pn_codigo_empresa
            And numero_solicitud = pn_numero_solicitud;            
              
            If LN_EXISTE>0 then --?MODIFICA                            
              Update nom_anticipos
              Set NUMERO_SOLICITUD= pn_numero_solicitud,
                  MCLI_FECHA_HORA_SIS = sysdate,
                  CODIGO_USUARIO = pn_codigo_usuario,
                  CODIGO_EMPRESA = pn_codigo_empresa,
                  CODIGO_SUCURSAL = pn_codigo_sucursal,
                  CODIGO_AGENCIA = pn_codigo_agencia,
                  CODIGO_EMPLEADO = pn_codigo_empleado,
                  ESTADO = pv_estado,
                  CODIGO_TIPO_ANTICIPO  = pn_codigo_anticipo,
                  VALOR_ANTICIPO = pn_valor_anticipo,
                  SOLICITUD_OBSERVACIONES = pv_solicitud_observaciones,
                  APROBACION_OBSERVACIONES = pv_aprobacion_observaciones
              Where numero_solicitud = pn_numero_solicitud;
              pv_error:= '';
            END if; -- Fin MODIFICA
              
            If LN_EXISTE = 0 then ---Nuevo
               select NVL(MAX(numero_solicitud), 0) + 1
               into LN_SEC
               from nom_anticipos;

               insert into nom_anticipos
               values(
                      LN_SEC,
                      sysdate,
                      pn_codigo_usuario,
                      pn_codigo_empresa,
                      pn_codigo_sucursal,
                      pn_codigo_agencia,
                      pn_codigo_empleado,
                      pv_estado,
                      pn_codigo_anticipo,
                      pn_valor_anticipo,
                      pv_solicitud_observaciones,
                      pv_aprobacion_observaciones,
                      NULL, --USUARIO AUTORIZA
                      NULL, --FECHA SISTEMA,
                      0 --VALOR AUTORIZADO
               );
               pv_error:= '';
               
               P_SEND_MAIL ('talentohumano@crea.fin.ec',
                            'Solicitud de Anticipo',
                            'Solicitud de Anticipo',
                            'Nombres: '||Lv_nombres_Empleado||
                            ' Cargo: '||Lv_cargo ||
                            ' Valor Anticipo: '||pn_valor_anticipo||
                            ' Fecha Anticipo: '||Ld_FechaAnticipo,
                            1);
                                             
             END If; --Fin Nuevo
          End if; --Fin GRABAR
            
          If PV_ACCION = 'ELIMINAR' then
             delete from nom_anticipos 
             where numero_solicitud = pn_numero_solicitud
             and codigo_empresa = pn_codigo_empresa;
             pv_error:= '';
          END IF;
            
          EXCEPTION WHEN OTHERS THEN
              PV_ERROR:=sqlerrm;
    END P_MANT_SOLICITUD_ANTICIPO;  
    
    ----------------------------------------
    PROCEDURE P_LISTA_ANTICIPOS( pv_filtro in varchar2, -- filtro es por nombre de empleado
                                 c_consulta out ref_cursor,
                                 pv_error out varchar)
    AS    
        BEGIN
            pv_error:= '';

            OPEN c_consulta FOR 
              select * from nom_anticipos a, nom_empleados e, nom_tipo_anticipos t
              where a.codigo_empleado = e.codigo_empleado 
              and upper(e.mcli_apellido_pat || ' ' || e.mcli_apellido_mat || ' ' || mcli_nombres) like upper(pv_filtro||'%') 
              and a.codigo_tipo_anticipo = t.nom_ant_codigo
              and estado = 'P'
              order by a.numero_solicitud;
            
        EXCEPTION
        WHEN others THEN
          pv_error:='PROCEDIMIENTO : P_LISTA_ANTICIPOS <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_ANTICIPOS;                      

    ----------------------------------------    
    PROCEDURE P_AUTORIZACION_ANTICIPO(pn_numero_solicitud         in number,
                                      pn_codigo_usuario           in number,
                                      pn_codigo_empresa           in number,
                                      pn_codigo_sucursal          in number,
                                      pn_codigo_empleado          in number,
                                      pv_estado_autoriza          in varchar,
                                      pv_aprobacion_observaciones in varchar,
                                      pn_valor_autorizado         in number,
                                      pv_terminal                  in varchar2,  
                                      pv_error                    out varchar
                                      )
      AS
        ln_tipo_empleado        number:=0;
        ln_tipo_rol             number:=0;
        ln_rub_codigo           number:=0;
        ln_secuencia            number:=0;
        lv_mensaje              varchar2(100):=null;
        Ln_Transaccion          number:=0;
        --Ln_Empleado             number:
      begin
            Update nom_anticipos
            Set FECHA_SISTEMA_AUTORIZA = sysdate,
                USUARIO_AUTORIZA = pn_codigo_usuario,
                ESTADO = pv_estado_autoriza,
                VALOR_AUTORIZADO = pn_valor_autorizado,
                APROBACION_OBSERVACIONES = pv_aprobacion_observaciones
            Where numero_solicitud = pn_numero_solicitud;
              
            --acreditacion del valor a la cuenta solo si es autorizado el anticipo
            if pv_estado_autoriza='A' then        
              --obtiene parametros del rubro de anticipos.
              begin
                select tipo_empleado 
                into ln_tipo_empleado
                from nom_empleados
                where codigo_empleado=pn_codigo_empleado;
              exception when others then 
                pv_error:='No se puede obtener el tipo de empleado..' || sqlerrm;
                return;
              end;     

              begin
                SELECT tipo_rol,rub_codigo
                into ln_tipo_rol,ln_rub_codigo 
                FROM NOM_PARAM_ANTICIPOS
                where tipo_empleado=ln_tipo_empleado;
              exception when others then 
                pv_error:='No existe configurado en NOM_PARAM_ANTICIPOS el codigo de rubro de anticipos..' || sqlerrm;
                return;
              end;     
                
              select seq_ing_rub_roles.nextval
              into ln_secuencia 
              from dual;
                  
              P_GRABA_RUBROS_ROL (        
                                  ln_tipo_rol, -- por omision pongo 1 pn_tipo_rol 
                                  ln_rub_codigo, --rubro del anticipo
                                  pn_codigo_empleado,
                                  pn_valor_autorizado, 
                                  sysdate,
                                  pn_codigo_usuario,
                                  pv_terminal,
                                  pn_codigo_empresa,
                                  pv_aprobacion_observaciones, 
                                  ln_secuencia,
                                  1, --numero de linea
                                  0, --pn_codigo_credito
                                  pv_error,
                                  lv_mensaje
                                  );
              if pv_error is not null then
                pv_error:='Atencion. Error al generar el anticipo. '||pv_error;
                return;
              end if; 
                                                   
              /*for c in (SELECT mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres NOMBRES,
                                codigo_empleado,codigo_sucursal,codigo_socio,numero_identificacion,cuen_numero_cuenta,email,
                               (select codigo_sucursal from socios where codigo_socio=nom_empleados.codigo_socio and codigo_empresa=1) codigo_sucursal_socio
                        FROM   nom_empleados
                        WHERE  codigo_empleado = pn_codigo_empleado
                        AND    codigo_empresa  = 1)*/
              for c in ( select  mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres nombres,
                                 codigo_empleado,
                                 codigo_sucursal,
                                 codigo_socio,
                                 numero_identificacion,
                                 cuen_numero_cuenta,
                                 email,
                                 ( select ag.codigo_agencia 
                                   from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(codigo_socio)) ag) codigo_sucursal_socio
                         from   nom_empleados
                         where  codigo_empleado = pn_codigo_empleado
                         and    codigo_empresa  = 1
                       )

              loop
                        
                  PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( pn_codigo_empresa,
                                                        1,
                                                        1,
                                                        1,
                                                        1,
                                                        46,
                                                        c.Cuen_Numero_Cuenta,
                                                        c.Numero_Identificacion,
                                                        3,
                                                        'Anticipo Sueldo Empl. '||c.codigo_empleado||' ' ||C.NOMBRES,
                                                        pn_valor_autorizado,
                                                        0,
                                                        'ANTICIPO DE SUELDO',
                                                        c.Codigo_Sucursal_Socio,
                                                        1,--agencia
                                                        'SERVER',
                                                        3,
                                                        c.Codigo_Sucursal_Socio,
                                                        null,
                                                        Ln_Transaccion,
                                                        pv_error );   
                  if pv_error is not null then
                    pv_error:='Atencion. Error en empleado '||c.Nombres||' '||pv_error;
                    return;
                  end if;
                                        
                    
                  if c.Email is not null then
                    P_SEND_MAIL ( c.Email,
                                  'Aprobacion y Acreditacion de Anticipo',
                                  'Aprobacion y Acreditacion de Anticipo',
                                  'Valor Anticipo: '||pn_valor_autorizado||
                                  ' Fecha: '||trunc(sysdate),
                                  1);
                  end if;                              
              end loop;    
          end if;                                 

      EXCEPTION WHEN OTHERS THEN
          PV_ERROR:='Error general al tratar de guardar la Autorizacion: ' || sqlerrm;
     END P_AUTORIZACION_ANTICIPO;  
    
    ----------------------------------------
    PROCEDURE P_LISTA_ANTICIPOS_AUTORIZADOS( pd_fecha_ini                in date, 
                                             pd_fecha_fin                in date,
                                             pv_estado                   in varchar2,
                                             c_consulta                  out ref_cursor,
                                             pv_error                    out varchar)
    AS    
        BEGIN
            pv_error:= '';            

            OPEN c_consulta FOR 
              select a.Codigo_Empleado Codigo_Empleado, a.numero_solicitud numero_solicitud, e.mcli_nombres mcli_nombres, e.MCLI_APELLIDO_PAT MCLI_APELLIDO_PAT, e.MCLI_APELLIDO_MAT MCLI_APELLIDO_MAT, t.NOM_ANT_CODIGO NOM_ANT_CODIGO, t.NOM_ANT_DESCRIPCION NOM_ANT_DESCRIPCION,
              a.VALOR_ANTICIPO VALOR_ANTICIPO, a.APROBACION_OBSERVACIONES APROBACION_OBSERVACIONES, 
              case when a.ESTADO = 'A' then 'APROBADO'
              when a.ESTADO = 'E' then 'ELIMINADO'
              when a.ESTADO = 'N' then 'NEGADO' end ESTADO
              from nom_anticipos a, nom_empleados e, nom_tipo_anticipos t
              where a.codigo_empleado = e.codigo_empleado
              and a.codigo_tipo_anticipo = t.nom_ant_codigo
              and a.estado = pv_estado 
              and trunc(a.fecha_sistema_autoriza) between trunc(pd_fecha_ini)   
              and trunc(pd_fecha_fin);
            
        EXCEPTION
        WHEN others THEN
          pv_error:='PROCEDIMIENTO : P_LISTA_ANTICIPOS_AUTORIZADOS <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_ANTICIPOS_AUTORIZADOS;     

    --==============================================
    --==============================================
    Procedure P_CARGA_RUBROS_MANUALES ( Pn_codigoEmpresa    in number,
                                        Pn_tipo_rol         in number,
                                        Pn_rub_codigo       in number,
                                        Pn_codigo_empleado  in number,
                                        Pn_valor            in number,
                                        Pd_fecha            in date,
                                        Pn_codigo_usuario   in number,
                                        Pv_terminal         in varchar2,
                                        Pn_codigo_empresa   in number,
                                        Pv_observaciones    in varchar2,
                                        Pn_codigo_secuencia in number,
                                        Pn_numero_linea     in number,
                                        Pn_accion           in varchar2,
                                        Pv_error            out varchar2)
        AS
          Ld_fechaUltimoRol date:=null;
        BEGIN
          if Pn_accion='INSERTAR' then
            IF pn_valor>0 THEN
              SELECT FECHA_ULTIMO_ROL INTO Ld_fechaUltimoRol FROM Nom_Tipos_De_Rol
              WHERE TIPO_ROL=Pn_tipo_rol
              AND CODIGO_EMPRESA=Pn_codigo_empresa;
              
              if Ld_fechaUltimoRol>Pd_fecha then
                Pv_error:='La fecha de carga no es valida.. Debe ser mayor a la fecha del ultimo Rol Generado.';
                return;
              else
                  insert into nom_rubros_empleados values ( pn_tipo_rol,
                                                            pn_rub_codigo,
                                                            pn_codigo_empleado,
                                                            pn_valor,
                                                            pd_fecha,
                                                            sysdate, --fecha_sistema
                                                            null, --fecha_liquidacion
                                                            pn_codigo_usuario,
                                                            pv_terminal,
                                                            pn_codigo_empresa,
                                                            pv_observaciones,
                                                            pn_codigo_secuencia,
                                                            pn_numero_linea,
                                                            0--codigo_credito
                                                            );    
              end if;
            END IF;
          end if;
      
          if Pn_accion = 'ELIMINAR' then
            delete from nom_rubros_empleados
            where codigo_ingreso=Pn_codigo_secuencia
            and codigo_empresa=Pn_codigo_empresa;
          end if;  
    EXCEPTION
    WHEN others THEN
      pv_error:='PROCEDIMIENTO : p_carga_rubros_manuales <br> Error al grabar la informacion del Rubro: ' 
      || pn_rub_codigo || ' del empleado: ' || pn_codigo_empleado || ' Error: ' || sqlerrm;
    end P_CARGA_RUBROS_MANUALES;

    --================================
    --================================

    PROCEDURE P_RUBROS_CARGADOS_MANUAL( pn_codigo_empresa in number,
                                        pn_tipo_rol       in number,
                                        pd_fecha_ult_rol  in date,
                                        c_rubros_cargados in out ref_cursor)
    AS   
        lv_error         VARCHAR2(300);
    BEGIN
      OPEN c_rubros_cargados FOR
        select distinct codigo_ingreso,rub_codigo,(select rub_descripcion 
                                                   from Nom_Rubros 
                                                   where rub_codigo=nom_rubros_empleados.Rub_Codigo) descripcion_rubro,
               fecha from nom_rubros_empleados
        where tipo_rol=pn_tipo_rol
        and trunc(fecha)>pd_fecha_ult_rol
        and codigo_empresa=pn_codigo_empresa
        order by rub_codigo,codigo_ingreso;
    EXCEPTION WHEN others THEN
      lv_error:='PROCEDIMIENTO : p_cons_datos_rubros_rol <br> Error al Recuperar la Informacion de los rubros ingresados .. ' || sqlerrm;
    END P_RUBROS_CARGADOS_MANUAL;
    
    --====================================================
    --====================================================

    PROCEDURE P_LISTA_DETALLE_RUBROS( pn_codigo_ingreso in number, 
                                      c_consulta        out ref_cursor,
                                      pv_error          out varchar)
    IS    
    BEGIN
        pv_error:= '';            

        OPEN c_consulta FOR 
          select re.*,
          (select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres  from nom_empleados
          where codigo_empleado=re.codigo_empleado) nombres_empleado
          from nom_rubros_empleados re
          where codigo_ingreso=pn_codigo_ingreso
          order by nombres_empleado;
            
    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_LISTA_DETALLE_RUBROS <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_DETALLE_RUBROS;

    --====================================================
    --====================================================
    
    PROCEDURE P_LISTA_EMPLEADOS_VACACIONES( Pn_codigo_Empresa  in number, 
                                            Pn_codigo_empleado in number, 
                                            c_consulta         out ref_cursor,
                                            pv_error           out varchar)
    IS
    lv_numero_id        varchar2(11);
  
    BEGIN
        select ne.numero_identificacion  
        into lv_numero_id
        from nom_empleados ne
        where ne.codigo_empleado = Pn_codigo_empleado; -- fc  envia el codigo del empleado
        --ne.numero_identificacion = Pn_codigo_empleado;
        pv_error:= '';  
        
        --lv_numero_id := Pn_codigo_empleado;
        OPEN c_consulta FOR 
        select  codigo_sucursal||' - '||
                (select descripcion from Sifv_Sucursales where codigo_sucursal=ne.Codigo_Sucursal and codigo_sucursal=ne.codigo_empresa) oficina,
                codigo_empleado,mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres nombres, codigo_cargo,
                (select descripcion from act_cargos
                where codigo_cargo=ne.codigo_cargo) desc_Cargo,
                (select total_dias_disponibles from nom_control_vacaciones
                where codigo_empleado=ne.Codigo_Empleado
                and codigo_empresa=ne.Codigo_Empresa) dias_vacaciones_disponibles,
                (select direccion from sifv_sucursales
                where codigo_sucursal= ne.codigo_sucursal) direcc_sucursal
        from nom_empleados ne
        where CODIGO_EMPLEADO = Pn_codigo_empleado 
        and CODIGO_EMPRESA = Pn_codigo_Empresa;
        

    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_LISTA_EMPLEADOS <br> Error al Recuperar la Informacion' ||' cod empleado:  '||Pn_codigo_empleado|| sqlerrm;                             
    END P_LISTA_EMPLEADOS_VACACIONES;

    --====================================================
    --====================================================
    
    PROCEDURE P_SOLI_VACACIONES_PEND( Pn_codigo_Empresa    in number, 
                                      Pn_codigo_empleado   in number, 
                                      c_detalle_vacaciones out ref_cursor,
                                      pv_error             out varchar)
    IS
    BEGIN
        pv_error:= '';            
        OPEN c_detalle_vacaciones FOR 
          select codigo_solicitud,fecha_solicitud,fecha_inicial,fecha_final,dias_solicita
          from nom_solicitud_vacaciones ne
          where CODIGO_EMPLEADO = Pn_codigo_empleado 
          and estado='P'
          and CODIGO_EMPRESA = Pn_codigo_Empresa;
    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_SOLI_VACACIONES_PEND <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_SOLI_VACACIONES_PEND;

    --====================================================
    --====================================================
    
    PROCEDURE P_SOLICITUD_VACACIONES( Pn_codigo_Empresa      in number, 
                                      Pn_Codigo_Usuario      in number,
                                      Pn_codigo_solicitud    in number,
                                      Pn_codigo_empleado     in number, 
                                      Pn_codigo_cargo        in number, 
                                      Pd_fecIni              in date,
                                      Pd_FecFin              in date,
                                      Pn_Dias_Solicita       in number,
                                      Pd_fecha_Solicitud     in date,
                                      Pv_AnticipaVacaciones  in varchar2,
                                      Pv_Observaciones       in varchar2,
                                      Pv_Accion              in varchar,
                                      pv_error               out varchar)
    IS
      Ln_Existe number(4):= 0;
      Ln_Secuencia number:= 0;
      Lv_nombres_Empleado varchar2(100):=null; 
      Lv_cargo varchar2(100):=null; 
      Ln_Dias_Disponibles number:=0;
      Ln_dias_solicita_modifica number:=0;
      Ln_yaExiste number:=0;
      Ln_Estado varchar2(1):=null;
    BEGIN
        begin
          select Estado into Ln_Estado
          From NOM_SOLICITUD_VACACIONES
          Where codigo_solicitud = Pn_codigo_solicitud
          and codigo_empresa = Pn_codigo_Empresa;
        exception when no_data_found then
          Ln_Estado:=0;
        end;  
        
        if length(Pv_Observaciones) = 0 then
          pv_error:= 'Tiene que ingresar las observaciones.';
          return;
        end if;

        If PV_ACCION = 'GRABAR' then
            begin
              select count(*) into Ln_yaExiste
              from nom_solicitud_vacaciones ne
              where codigo_empleado = Pn_codigo_empleado
              and estado='P'
              and CODIGO_EMPRESA = Pn_codigo_Empresa;
            exception when no_data_found then
              Ln_yaExiste:=0;
            end;  
              
            if Ln_yaExiste>0 then
                  pv_error:='TIene una solicitud pendiente de vacaciones. NO puede ingresar una nueva solicitud. Gracias..';
                  return;
            end if;          

            begin
              select TOTAL_DIAS_DISPONIBLES into Ln_Dias_Disponibles from NOM_CONTROL_VACACIONES
              where codigo_empleado=Pn_codigo_empleado
              and codigo_empresa=Pn_codigo_Empresa;
            exception when no_data_found then
              Ln_Dias_Disponibles:=0;
            end;
            
            if Pn_Dias_Solicita>Ln_Dias_Disponibles and Pv_AnticipaVacaciones='N' then
              pv_error:='Tiene disponible '||Ln_Dias_Disponibles||'dia(s).. Ingrese otro rango de fechas. Gracias..';
              return;
            end if;

            if (nvl(Pn_Dias_Solicita,0)+abs(nvl(Ln_Dias_Disponibles,0)))>30 and Pv_AnticipaVacaciones='S' then
              pv_error:='Puede acceder maximo a 15 dia(s).. Ingrese otro rango de fechas. Gracias..';
              return;
            end if;

            Select NVL(count(*), 0),max(dias_solicita)
            Into Ln_Existe,Ln_dias_solicita_modifica
            From NOM_SOLICITUD_VACACIONES
            Where codigo_solicitud = Pn_codigo_solicitud
            and estado='P'
            and codigo_empresa = Pn_codigo_Empresa;
              
            If Ln_Existe>0 then --MODIFICA
              update nom_solicitud_vacaciones
                 set fecha_inicial = Pd_fecIni,
                     fecha_final = Pd_FecFin,
                     dias_solicita = Pn_Dias_Solicita,
                     observaciones = Pv_observaciones,
                     ANTICIPA_VACACIONES=Pv_AnticipaVacaciones
              Where codigo_solicitud = Pn_codigo_solicitud
              and codigo_empresa = Pn_codigo_Empresa;

              update NOM_CONTROL_VACACIONES
              set TOTAL_DIAS_UTILIZADOS=TOTAL_DIAS_UTILIZADOS-Ln_dias_solicita_modifica,
                  TOTAL_DIAS_DISPONIBLES=TOTAL_DIAS_DISPONIBLES+Ln_dias_solicita_modifica
              where codigo_empleado=Pn_codigo_empleado
              and codigo_empresa=Pn_codigo_Empresa;

              update NOM_CONTROL_VACACIONES
              set TOTAL_DIAS_UTILIZADOS=TOTAL_DIAS_UTILIZADOS+Pn_Dias_Solicita,
                  TOTAL_DIAS_DISPONIBLES=TOTAL_DIAS_DISPONIBLES-Pn_Dias_Solicita
              where codigo_empleado=Pn_codigo_empleado
              and codigo_empresa=Pn_codigo_Empresa;

            END if; 
              
            If LN_EXISTE = 0 then ---Nuevo
                select NVL(MAX(codigo_solicitud), 0) + 1
                into Ln_Secuencia
                from nom_solicitud_vacaciones;

                insert into nom_solicitud_vacaciones
                values (Pn_codigo_empresa, 
                        Pn_codigo_usuario, 
                        Ln_Secuencia, 
                        Pn_codigo_empleado,
                        Pn_codigo_cargo, 
                        Pd_fecIni, Pd_FecFin, 
                        Pn_dias_solicita, 
                        Pd_fecha_solicitud, 
                        Pv_observaciones, 
                        'P',
                        null,
                        null,
                        null,
                        null,
                        Pv_AnticipaVacaciones,
                        null,
                        null);

                update NOM_CONTROL_VACACIONES
                set TOTAL_DIAS_UTILIZADOS=TOTAL_DIAS_UTILIZADOS+Pn_Dias_Solicita,
                    TOTAL_DIAS_DISPONIBLES=TOTAL_DIAS_DISPONIBLES-Pn_Dias_Solicita
                where codigo_empleado=Pn_codigo_empleado
                and codigo_empresa=Pn_codigo_Empresa;
             END If;

             BEGIN
                select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres,
                       (select descripcion from Act_Cargos where codigo_cargo=Nom_Empleados.codigo_cargo)
                into Lv_nombres_Empleado, Lv_cargo
                from Nom_Empleados
                where codigo_empleado=pn_codigo_empleado
                and codigo_empresa=pn_codigo_empresa;
             EXCEPTION WHEN OTHERS THEN
                pv_error:= 'Revisar la ficha del empleado el campo Sueldo..No puede continuar...';
                return;
             END;
             
             P_SEND_MAIL ('talentohumano@crea.fin.ec',
                          'Solicitud de Vacaciones',
                          'Solicitud de Vacaciones',
                          'Nombres: '||Lv_nombres_Empleado||
                          ' Cargo: '||Lv_cargo ||
                          ' F.Inicial Vacaciones: '||Pd_fecIni||
                          ' F.Final Vacaciones: '||Pd_FecFin||
                          ' # dias Vacaciones: '||Pn_Dias_Solicita,
                          1);

          End if;
            
          If PV_ACCION = 'ELIMINAR' and Ln_Estado<>'C' then
             delete from nom_solicitud_vacaciones 
             where codigo_solicitud = Pn_codigo_solicitud
             and estado='P'
             and codigo_empresa = pn_codigo_empresa;

            update NOM_CONTROL_VACACIONES
            set TOTAL_DIAS_UTILIZADOS=TOTAL_DIAS_UTILIZADOS-Pn_Dias_Solicita,
                TOTAL_DIAS_DISPONIBLES=TOTAL_DIAS_DISPONIBLES+Pn_Dias_Solicita
            where codigo_empleado=Pn_codigo_empleado
            and codigo_empresa=Pn_codigo_Empresa;
          END IF;

    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_SOLICITUD_VACACIONES <br> Error al guardar la Informacion' || sqlerrm;                             
    END P_SOLICITUD_VACACIONES;

    --====================================================
    --====================================================
    
    PROCEDURE P_LISTA_AUT_VAC_PEND( Pn_codigo_Empresa     in number, 
                                    Pn_CODIGO_USUARIO     in number, 
                                    c_autoriza_vacaciones out ref_cursor,
                                    pv_error              out varchar)
    IS
    BEGIN
         
          /*select codigo_solicitud,
                (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres 
                 from Nom_Empleados where codigo_empleado=ne.Codigo_Empleado and codigo_empresa=ne.Codigo_Empresa) nombres,
                (select descripcion from act_cargos
                where codigo_cargo=ne.codigo_cargo) desc_Cargo, fecha_solicitud,fecha_inicial,fecha_final,dias_solicita,
                CODIGO_EMPLEADO_REEMPLAZO,ESTADO_DILIGENCIA, codigo_empleado
          from nom_solicitud_vacaciones ne
          --where codigo_usuario = Pn_codigo_usuario
          where estado='P'
          and CODIGO_EMPRESA = Pn_codigo_Empresa;*/
          
          --Mod 24/08/2021 Walter
          --Se agrega el usuario 550 que tambien es director de talento humano.
          if Pn_CODIGO_USUARIO in(550,602,65,1317, 838, 1238) then
             OPEN c_autoriza_vacaciones FOR
                  select codigo_solicitud,
                      (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres 
                       from Nom_Empleados where codigo_empleado=ne.Codigo_Empleado and codigo_empresa=ne.Codigo_Empresa) nombres,
                      (select descripcion from act_cargos
                      where codigo_cargo=ne.codigo_cargo) desc_Cargo, fecha_solicitud,fecha_inicial,fecha_final,dias_solicita,
                      CODIGO_EMPLEADO_REEMPLAZO,ESTADO_DILIGENCIA, ne.codigo_empleado
                from nom_solicitud_vacaciones ne, COOPCREA.NOM_EMPLEADOS pp
                where estado='P'
                and pp.codigo_empleado=ne.codigo_empleado;
               
            else
              OPEN c_autoriza_vacaciones FOR
               select codigo_solicitud,
                    (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres 
                     from Nom_Empleados where codigo_empleado=ne.Codigo_Empleado and codigo_empresa=ne.Codigo_Empresa) nombres,
                    (select descripcion from act_cargos
                    where codigo_cargo=ne.codigo_cargo) desc_Cargo, fecha_solicitud,fecha_inicial,fecha_final,dias_solicita,
                    CODIGO_EMPLEADO_REEMPLAZO,ESTADO_DILIGENCIA, ne.codigo_empleado
              from nom_solicitud_vacaciones ne, COOPCREA.NOM_EMPLEADOS pp
              where estado='P'
              and pp.codigo_empleado=ne.codigo_empleado
              and pp.codigo_cargo_jefeinm in (SELECT EM.CODIGO_CARGO
              FROM COOPCREA.NOM_EMPLEADOS EM, SIFV_USUARIOS_SISTEMA SF
              WHERE EM.NUMERO_IDENTIFICACION=SF.USU_CEDULA
              AND SF.CODIGO_USUARIO=Pn_CODIGO_USUARIO
              and em.CODIGO_EMPRESA = 1);
          end if ;
    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_LISTA_AUT_VAC_PEND <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_AUT_VAC_PEND;

    --====================================================
    --====================================================
    
    PROCEDURE P_LISTA_VACACIONES_AUTO( Pn_codigo_Empresa         in number, 
                                       Pn_CODIGO_USUARIO         in number, 
                                       c_vacaciones_autorizadas  out ref_cursor,
                                       pv_error                  out varchar)
    IS
    BEGIN
        OPEN c_vacaciones_autorizadas FOR 
                
        select codigo_solicitud,
                 (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres 
                 from Nom_Empleados where codigo_empleado=ne.Codigo_Empleado and codigo_empresa=ne.Codigo_Empresa) nombres,
                (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres
                from nom_empleados j
                where codigo_empleado=ne.Codigo_Empleado and codigo_empresa=ne.Codigo_Empresa ) as jefe_inmediato,
                (select descripcion from act_cargos
                where codigo_cargo=ne.codigo_cargo) desc_Cargo, 
               (select 
                     (select  descripcion from act_cargos where codigo_cargo =j.codigo_cargo) 
                from nom_empleados j
                where codigo_empleado=ne.codigo_usuario_diligencia) as cargo_jefe_inmediato,
                                
                fecha_solicitud,fecha_inicial,fecha_final,dias_solicita,
                (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres 
                 from Nom_Empleados where codigo_empleado=ne.codigo_empleado_reemplazo and codigo_empresa=ne.Codigo_Empresa) nombres_reemplazo,
                CODIGO_EMPLEADO_REEMPLAZO,ESTADO_DILIGENCIA
        from nom_solicitud_vacaciones ne 
        where codigo_usuario_diligencia = Pn_CODIGO_USUARIO
        and estado='C' and estado_diligencia='A'
        and codigo_solicitud=21323423432  --quitar cuando se necesite para la impresion de la sol. de vacaciones
        and CODIGO_EMPRESA              = Pn_codigo_Empresa;       
          
    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_LISTA_VACIONES_AUT <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_VACACIONES_AUTO;
    
    --====================================================
    --====================================================
    
    PROCEDURE P_GRABA_AUT_VACACIONES( Pn_codigo_Empresa       in number, 
                                      Pn_Codigo_Usuario       in number, 
                                      Pn_Codigo_Solicitud     in number, 
                                      Pn_codigo_empleado      in number, 
                                      Pn_Dias_Solicita        in number, 
                                      Pv_Estado_Diligencia    in varchar2, 
                                      Pn_codigo_empleado_Reem in number, 
                                      Pv_Observaciones        in varchar2,
                                      c_autoriza_vacaciones   out ref_cursor,
                                      pv_error                out varchar)
    IS
      Lv_nombres_Empleado varchar2(100):=null; 
    BEGIN
        IF Pv_Estado_Diligencia='A' then
          update nom_solicitud_vacaciones 
          set ESTADO = 'C',
              CODIGO_EMPLEADO_REEMPLAZO=Pn_codigo_empleado_Reem,
              ESTADO_DILIGENCIA=Pv_Estado_Diligencia,
              CODIGO_USUARIO_DILIGENCIA=Pn_Codigo_Usuario,
              FECHA_APROBACION=TRUNC(SYSDATE)
          where codigo_solicitud = Pn_codigo_solicitud
          and estado='P'
          and codigo_empresa = pn_codigo_empresa;

          BEGIN
            select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres
            into Lv_nombres_Empleado
            from Nom_Empleados
            where codigo_empleado=pn_codigo_empleado
            and codigo_empresa=pn_codigo_empresa;
          EXCEPTION WHEN OTHERS THEN
            pv_error:= 'Revisar la ficha del empleado el campo Sueldo..No puede continuar...';
            return;
          END;
                       
          for v in (select Fecha_Inicial,Fecha_Final,Dias_Solicita from nom_solicitud_vacaciones 
                    where codigo_solicitud = Pn_codigo_solicitud
                    and codigo_empleado=Pn_codigo_empleado
                    and codigo_empresa = pn_codigo_empresa)
          loop
              P_SEND_MAIL ('coordinadortics@crea.fin.ec',
                          'Aprobacion de Vacaciones',
                          'Aprobacion de Vacaciones',
                          'Nombres: '||Lv_nombres_Empleado||
                          ' F.Inicial Vacaciones: '||v.Fecha_Inicial||
                          ' F.Final Vacaciones: '||v.Fecha_Final||
                          ' # dias Vacaciones: '||v.Dias_Solicita,
                          1);
          end loop;
        
        else
          update nom_solicitud_vacaciones 
          set ESTADO = 'E',
              CODIGO_EMPLEADO_REEMPLAZO=null,
              ESTADO_DILIGENCIA='E',
              CODIGO_USUARIO_DILIGENCIA=Pn_Codigo_Usuario,
              OBSERVACIONES_NEGADO=Pv_Observaciones,
              FECHA_APROBACION=TRUNC(SYSDATE)
          where codigo_solicitud = Pn_codigo_solicitud
          and estado='P'
          and codigo_empresa = pn_codigo_empresa;

          update NOM_CONTROL_VACACIONES
          set TOTAL_DIAS_UTILIZADOS=TOTAL_DIAS_UTILIZADOS-Pn_Dias_Solicita,
              TOTAL_DIAS_DISPONIBLES=TOTAL_DIAS_DISPONIBLES+Pn_Dias_Solicita
          where codigo_empleado=Pn_codigo_empleado
          and codigo_empresa=Pn_codigo_Empresa;

          BEGIN
            select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres
            into Lv_nombres_Empleado
            from Nom_Empleados
            where codigo_empleado=pn_codigo_empleado
            and codigo_empresa=pn_codigo_empresa;
          EXCEPTION WHEN OTHERS THEN
            pv_error:= 'Revisar la ficha del empleado el campo Sueldo..No puede continuar...';
            return;
          END;
                       
          for v in (select Fecha_Inicial,Fecha_Final,Dias_Solicita,observaciones_negado 
                    from nom_solicitud_vacaciones 
                    where codigo_solicitud = Pn_codigo_solicitud
                    and codigo_empleado=Pn_codigo_empleado
                    and codigo_empresa = pn_codigo_empresa)
          loop
              P_SEND_MAIL ('coordinadortics@crea.fin.ec',
                          'Rechazada Solicitud de Vacaciones',
                          'Rechazada Solicitud de Vacaciones',
                          'Nombres: '||Lv_nombres_Empleado||
                          ' F.Inicial Vacaciones: '||v.Fecha_Inicial||
                          ' F.Final Vacaciones: '||v.Fecha_Final||
                          ' # dias Vacaciones: '||v.Dias_Solicita||
                          ' Razon/Observacion: '||v.Observaciones_Negado ,
                          1);
          end loop;
        
          
        end if;  

                          
        OPEN c_autoriza_vacaciones FOR 
          select codigo_solicitud,
                (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres 
                 from Nom_Empleados where codigo_empleado=ne.Codigo_Empleado and codigo_empresa=ne.Codigo_Empresa) nombres,
                (select descripcion from act_cargos
                where codigo_cargo=ne.codigo_cargo) desc_Cargo, fecha_solicitud,fecha_inicial,fecha_final,dias_solicita,
                CODIGO_EMPLEADO_REEMPLAZO,ESTADO_DILIGENCIA
          from nom_solicitud_vacaciones ne
          where CODIGO_EMPLEADO = Pn_codigo_empleado 
          and estado='P'
          and CODIGO_EMPRESA = Pn_codigo_Empresa;
    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_GRABA_AUT_VACACIONES <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_GRABA_AUT_VACACIONES;

    --====================================================
    --====================================================
    
    PROCEDURE P_ACTUALIZA_VACACIONES
    IS
      LN_NUM_DIAS_UTILIZADOS NUMBER:=0;
      
       fecha date :=null;
       ultimoperiodo NUMBER :=0;
       numanios NUMBER:=0;
       obligados NUMBER :=0;
      ln_disponibles int :=0;
      ln_contador number :=0;
   BEGIN
        FOR C IN (SELECT codigo_empresa,CODIGO_EMPLEADO,TOTAL_DIAS_VACACIONES,TOTAL_DIAS_ADICIONALES,TOTAL_DIAS_UTILIZADOS,
                         (TOTAL_DIAS_VACACIONES+TOTAL_DIAS_ADICIONALES)-TOTAL_DIAS_UTILIZADOS TOTAL_DIAS_DISPONIBLES,fecha_ingreso
                  FROM 
                   (select codigo_empresa,codigo_empleado,fecha_ingreso,
                           case when (trunc(sysdate)- trunc(Fecha_Ingreso))/365 >= 1 then 
                               round((round((trunc(sysdate)- trunc(Fecha_Ingreso)),2)*15) /365,2)
                           else
                               round((round((trunc(sysdate)- trunc(Fecha_Ingreso)),2)*15) /365,2)
                           end total_dias_vacaciones,
                           case when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 5.99 then 
                                  1
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 6.99 then 
                                  3
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 7.99 then 
                                  6
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 8.99 then 
                                  10
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 9.99 then 
                                  15
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 10.99 then 
                                  21
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 11.99 then 
                                  28
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 12.99 then 
                                  36
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 13.99 then 
                                  45
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 14.99 then 
                                  55
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 15.99 then 
                                  66
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 16.99 then 
                                  78
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 17.99 then 
                                  91
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) between 5 and 18.99 then 
                                  105
                                when round((MONTHS_BETWEEN(trunc(sysdate),trunc(Fecha_Ingreso)))/12,2) >= 19 then 
                                  120
                           ELSE
                             0       
                           end total_dias_adicionales, 

                           nvl((SELECT NVL(TOTAL_DIAS_UTILIZADOS,0) 
                            FROM Nom_vacaciones_utilizadas_inicial 
                            where codigo_empleado=nom_empleados.codigo_empleado 
                            and codigo_empresa=nom_empleados.codigo_empresa),0) +
                           nvl((SELECT NVL(sum(DIAS_SOLICITA),0) 
                                      FROM nom_solicitud_vacaciones 
                            where codigo_empleado=nom_empleados.codigo_empleado 
                            and ESTADO='C'
                            and codigo_empresa=nom_empleados.codigo_empresa),0) TOTAL_DIAS_UTILIZADOS 
                    FROM Nom_Empleados 
                    where fecha_salida is null
                    --where codigo_empleado=5
                    ORDER BY FECHA_INGRESO
                  )TAB)
        LOOP 
       

            UPDATE NOM_CONTROL_VACACIONES SET Total_Dias_Vacaciones=nvl(c.total_dias_vacaciones,0),
                                              Total_Dias_Adicionales=nvl(c.total_dias_adicionales,0),
                                              Total_Dias_Disponibles=nvl(c.total_dias_vacaciones,0)+nvl(c.total_dias_adicionales,0)-nvl(c.total_dias_utilizados,0),
                                              total_dias_Utilizados=nvl(c.total_dias_utilizados,0)
            where codigo_empleado=c.Codigo_Empleado
            and codigo_empresa=c.Codigo_Empresa;
          
        END LOOP;    
        
        COMMIT;
    END P_ACTUALIZA_VACACIONES; 

    --====================================================
    --====================================================

    PROCEDURE P_LISTA_TIPOS_PERMISOS(c_consulta out ref_cursor,
                                     pv_error out varchar)
    AS    
        BEGIN
            pv_error:= '';

            OPEN c_consulta FOR 
              select nom_codigo_permiso, nom_permiso_descripcion || ':' || adjunta_documento nom_permiso_descripcion 
              from nom_tipo_permisos
              order by nom_codigo_permiso;
            
        EXCEPTION
        WHEN others THEN
          pv_error:='PROCEDIMIENTO : P_LISTA_TIPOS_ANTICIPO <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_TIPOS_PERMISOS;     

    --====================================================
    --====================================================
    
    PROCEDURE P_SOLICITUD_PERMISOS( Pn_codigo_Empresa      in number, 
                                    Pn_Codigo_Usuario      in number,
                                    Pn_codigo_solicitud    in out number,
                                    Pn_codigo_empleado     in number, 
                                    Pn_codigo_Permiso      in number, 
                                    Pd_fecIni              in date,
                                    Pd_FecFin              in date,
                                    Pv_HoraIni             in varchar2,
                                    Pv_HoraFin             in varchar2,
                                    Pv_Observaciones       in varchar2,
                                    Pv_AdjuntaDocumento    in varchar2,
                                    Pv_Accion              in varchar,
                                    pv_error               out varchar)
    IS
      Ln_Existe     number(4):= 0;
      Ln_Secuencia  number:= 0;
      Lv_nombres_Empleado varchar2(100):=null; 
    BEGIN
        If PV_ACCION = 'GRABAR' then
            Select NVL(count(*), 0)
            Into Ln_Existe
            From NOM_SOLICITUD_PERMISOS
            Where codigo_solicitud = Pn_codigo_solicitud
            and codigo_empresa = Pn_codigo_Empresa;
              
            If Ln_Existe>0 then --MODIFICA
              update NOM_SOLICITUD_PERMISOS
                 set fecha_inicial = Pd_fecIni,
                     fecha_final = Pd_FecFin,
                     Hora_inicial = Pv_HoraIni,
                     Hora_final = Pv_HoraFin,
                     observaciones = Pv_observaciones
              Where codigo_solicitud = Pn_codigo_solicitud
              and codigo_empresa = Pn_codigo_Empresa;
            END if; 
              
            If LN_EXISTE = 0 then ---Nuevo
                select NVL(MAX(codigo_solicitud), 0) + 1
                into Ln_Secuencia
                from NOM_SOLICITUD_PERMISOS;
                
                 BEGIN
                    select 
                           mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres                           
                    into  Lv_nombres_Empleado
                    from Nom_Empleados
                    where codigo_empleado=pn_codigo_empleado
                    and codigo_empresa=1;
                  EXCEPTION WHEN OTHERS THEN                   
                    pv_error:= 'No existe el empleado...';
                    return;
                  END;

                insert into NOM_SOLICITUD_PERMISOS
                values (Pn_codigo_empresa, 
                        Pn_codigo_usuario, 
                        Ln_Secuencia, 
                        Pn_codigo_empleado,
                        Pn_codigo_Permiso, 
                        Pd_fecIni, 
                        Pd_FecFin, 
                        Pv_HoraIni, 
                        Pv_HoraFin, 
                        sysdate, 
                        Pv_observaciones,
                        Pv_AdjuntaDocumento);
              Pn_codigo_solicitud:=Ln_Secuencia;
          /*    P_SEND_MAIL ('coordinadortics@crea.fin.ec',
                            'Solicitud de Permiso',
                            'Solicitud de Permiso',
                            'Nombres: '||Lv_nombres_Empleado||
                            ' Fecha Incial: '||Pd_fecIni ||Pv_HoraIni||
                            ' Fecha Final: '||Pd_FecFin ||Pv_HoraFin||
                            ' Observaciones: '||Pv_observaciones,
                            1);*/
                                     
             END If;
          End if;
            
          If PV_ACCION = 'ELIMINAR' then
             delete from NOM_SOLICITUD_PERMISOS 
             where codigo_solicitud = Pn_codigo_solicitud
             and codigo_empresa = pn_codigo_empresa;
          END IF;

    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_SOLICITUD_VACACIONES <br> Error al guardar la Informacion' || sqlerrm;                             
    END P_SOLICITUD_PERMISOS;

    --====================================================
    --====================================================

    PROCEDURE P_LISTA_PERMISOS( pv_filtro in varchar2, -- filtro es por nombre de empleado
                                c_consulta out ref_cursor,
                                pv_error out varchar)
    AS    
    BEGIN
      pv_error:= '';

      OPEN c_consulta FOR 
        select * from NOM_SOLICITUD_PERMISOS a, nom_empleados e, nom_tipo_permisos t
        where a.codigo_empleado = e.codigo_empleado 
        and upper(e.mcli_apellido_pat || ' ' || e.mcli_apellido_mat || ' ' || mcli_nombres) like upper(pv_filtro||'%') 
        and a.codigo_permiso = t.Nom_Codigo_Permiso
        order by a.codigo_solicitud;            
    EXCEPTION WHEN others THEN
          pv_error:='PROCEDIMIENTO : P_LISTA_PERMISOS <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_PERMISOS;                      

    --====================================================
    --====================================================

    PROCEDURE P_LISTA_PERMISO_EMPLEADO(Pn_codigo_empresa  in number,
                                       Pn_codigo_empleado in number,
                                       c_consulta         out ref_cursor,
                                       pv_error           out varchar)
    IS
    BEGIN
      OPEN c_consulta FOR 
        SELECT codigo_solicitud, b.Nom_Codigo_Permiso||' - '||b.Nom_Permiso_Descripcion TIPO_PERMISO,a.Fecha_Solicitud,a.Fecha_Inicial,a.Hora_Inicial, 
               a.Fecha_Final,a.Hora_Final
        FROM Nom_Solicitud_Permisos A,Nom_Tipo_Permisos B
        where a.Codigo_Permiso=b.Nom_Codigo_Permiso
        and a.Codigo_Empleado=Pn_codigo_empleado
        and a.Necesita_Adjuntar_Documento='S'
        and a.Codigo_Empresa=Pn_codigo_empresa;            
    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_LISTA_PERMISO_EMPLEADO <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_PERMISO_EMPLEADO;     
    
    --====================================================
    --====================================================
    
    PROCEDURE P_LISTA_PERMISOS_TODOS(Pn_codigo_empresa  in number,
                                     Pd_fecIni          in date,
                                     Pd_fecfin          in date,
                                     Pv_Sin_Documento   in varchar,
                                     Pv_TipoBusqueda    in varchar,
                                     c_consulta         out ref_cursor,
                                     pv_error           out varchar)
    IS
    BEGIN
      if Pv_TipoBusqueda='D' then
        if Pv_Sin_Documento='S' then
          OPEN c_consulta FOR 
            /*select codigo_solicitud,e.codigo_empleado,e.codigo_socio, upper(e.mcli_apellido_pat || ' ' || e.mcli_apellido_mat || ' ' || mcli_nombres) nombres_empleado,
                   (select descripcion from act_cargos where codigo_cargo=e.codigo_cargo) desc_Cargo,
                   (select descripcion from Sifv_Sucursales where codigo_sucursal=e.Codigo_Sucursal_Labora and codigo_empresa=a.Codigo_Empresa) sucursal_labora,
                   b.Nom_Codigo_Permiso||' - '||b.Nom_Permiso_Descripcion TIPO_PERMISO,a.Fecha_Solicitud,a.Fecha_Inicial,a.Hora_Inicial, 
                   a.Fecha_Final,a.Hora_Final,decode(a.Necesita_Adjuntar_Documento,'S','Si','N','No') Requiere_Documento
            from NOM_SOLICITUD_PERMISOS a, nom_empleados e, nom_tipo_permisos b
            where a.codigo_empleado = e.codigo_empleado 
            and a.Codigo_Empresa=e.Codigo_Empresa
            and a.codigo_permiso = b.Nom_Codigo_Permiso
            and a.Codigo_Empresa=Pn_codigo_empresa
            and a.Necesita_Adjuntar_Documento='S'
            and a.Codigo_Empleado in (select codigo_adicional from imagenes.DOCU_IMAGENES
                                          where CODIGO_OPCION='NOM_LST_PERMISOS_EMPLE' 
                                          and CODIGO_SUBOPCION='NON_DOC_EMP'
                                          and codigo_adicional=a.Codigo_Empleado
                                          and numero_operacion=a.Codigo_Solicitud)
            order by a.fecha_solicitud desc;*/   
            SELECT 
                   codigo_solicitud,
                   e.codigo_empleado,
                   e.codigo_socio, 
                   upper(e.mcli_apellido_pat || ' ' || e.mcli_apellido_mat || ' ' || mcli_nombres) as nombres_empleado,
                 
                 ( select descripcion 
                   from act_cargos 
                   where codigo_cargo = e.codigo_cargo
                 ) as desc_cargo,
                   
                 ( select descripcion 
                   from sifv_sucursales
                   where codigo_sucursal = e.codigo_sucursal_labora 
                 ) as sucursal_labora,
                 
                   b.nom_codigo_permiso||' - '||b.nom_permiso_descripcion as tipo_permiso,
                   a.fecha_solicitud,
                   a.fecha_inicial,
                   a.hora_inicial, 
                   a.fecha_final,
                   a.hora_final,
                   decode(a.necesita_adjuntar_documento,'S','Si','N','No') as requiere_documento
                   
            FROM nom_solicitud_permisos a, nom_empleados e, nom_tipo_permisos b
            WHERE a.codigo_empleado           = e.codigo_empleado 
            AND a.codigo_empresa              = e.codigo_empresa
            AND a.codigo_permiso              = b.nom_codigo_permiso
            AND a.codigo_empresa              = pn_codigo_empresa
            AND a.necesita_adjuntar_documento = 'S'
            AND a.codigo_empleado in ( select codigo_adicional from imagenes.docu_imagenes
                                       where codigo_opcion  = 'NOM_LST_PERMISOS_EMPLE' 
                                       and codigo_subopcion = 'NON_DOC_EMP'
                                       and codigo_adicional = a.codigo_empleado
                                       and numero_operacion = a.codigo_solicitud )
            ORDER BY a.fecha_solicitud desc;
            
        else              
          OPEN c_consulta FOR 
            /*select codigo_solicitud,e.codigo_empleado,e.codigo_socio, upper(e.mcli_apellido_pat || ' ' || e.mcli_apellido_mat || ' ' || mcli_nombres) nombres_empleado,
                   (select descripcion from act_cargos where codigo_cargo=e.codigo_cargo) desc_Cargo,
                   (select descripcion from Sifv_Sucursales where codigo_sucursal=e.Codigo_Sucursal_Labora and codigo_empresa=a.Codigo_Empresa) sucursal_labora,
                   b.Nom_Codigo_Permiso||' - '||b.Nom_Permiso_Descripcion TIPO_PERMISO,a.Fecha_Solicitud,a.Fecha_Inicial,a.Hora_Inicial, 
                   a.Fecha_Final,a.Hora_Final,decode(a.Necesita_Adjuntar_Documento,'S','Si','N','No') Requiere_Documento
            from NOM_SOLICITUD_PERMISOS a, nom_empleados e, nom_tipo_permisos b
            where a.codigo_empleado = e.codigo_empleado 
            and a.Codigo_Empresa=e.Codigo_Empresa
            and a.codigo_permiso = b.Nom_Codigo_Permiso
            and a.Codigo_Empresa=Pn_codigo_empresa
            and a.Necesita_Adjuntar_Documento='S'
            and a.Codigo_Empleado not in (select codigo_adicional from imagenes.DOCU_IMAGENES
                                          where CODIGO_OPCION='NOM_LST_PERMISOS_EMPLE' 
                                          and CODIGO_SUBOPCION='NON_DOC_EMP'
                                          and codigo_adicional=a.Codigo_Empleado
                                          and numero_operacion=a.Codigo_Solicitud)
            order by a.fecha_solicitud desc;*/   
            SELECT 
                   codigo_solicitud,
                   e.codigo_empleado,
                   e.codigo_socio, 
                   upper(e.mcli_apellido_pat || ' ' || e.mcli_apellido_mat || ' ' || mcli_nombres) as nombres_empleado,
                 
                 ( select descripcion 
                   from act_cargos 
                   where codigo_cargo = e.codigo_cargo
                 ) as desc_cargo,
                     
                 ( select descripcion 
                   from sifv_sucursales
                   where codigo_sucursal = e.codigo_sucursal_labora 
                 ) as sucursal_labora,
                 
                   
                   b.nom_codigo_permiso||' - '||b.nom_permiso_descripcion as tipo_permiso,
                   a.fecha_solicitud,
                   a.fecha_inicial,
                   a.hora_inicial, 
                   a.fecha_final,
                   a.hora_final,
                   decode(a.necesita_adjuntar_documento,'S','Si','N','No') as requiere_documento
                   
            FROM nom_solicitud_permisos a, nom_empleados e, nom_tipo_permisos b
            WHERE a.codigo_empleado           = e.codigo_empleado 
            AND a.codigo_empresa              = e.codigo_empresa
            AND a.codigo_permiso              = b.nom_codigo_permiso
            AND a.codigo_empresa              = pn_codigo_empresa
            AND a.necesita_adjuntar_documento = 'S'
            AND a.codigo_empleado in ( select codigo_adicional from imagenes.docu_imagenes
                                       where codigo_opcion  = 'NOM_LST_PERMISOS_EMPLE' 
                                       and codigo_subopcion = 'NON_DOC_EMP'
                                       and codigo_adicional = a.codigo_empleado
                                       and numero_operacion = a.codigo_solicitud)
            ORDER BY a.fecha_solicitud desc;            
        end if;
      end if;
      
      if Pv_TipoBusqueda='F' then
        OPEN c_consulta FOR 
          /*select codigo_solicitud,e.codigo_empleado,e.codigo_socio, upper(e.mcli_apellido_pat || ' ' || e.mcli_apellido_mat || ' ' || mcli_nombres) nombres_empleado,
                 (select descripcion from act_cargos where codigo_cargo=e.codigo_cargo) desc_Cargo,
                 (select descripcion from Sifv_Sucursales where codigo_sucursal=e.Codigo_Sucursal_Labora and codigo_empresa=a.Codigo_Empresa) sucursal_labora,
                 b.Nom_Codigo_Permiso||' - '||b.Nom_Permiso_Descripcion TIPO_PERMISO,a.Fecha_Solicitud,a.Fecha_Inicial,a.Hora_Inicial, 
                 a.Fecha_Final,a.Hora_Final,decode(a.Necesita_Adjuntar_Documento,'S','Si','N','No') Requiere_Documento
          from NOM_SOLICITUD_PERMISOS a, nom_empleados e, nom_tipo_permisos b
          where a.codigo_empleado = e.codigo_empleado 
          and a.Codigo_Empresa=e.Codigo_Empresa
          and a.codigo_permiso = b.Nom_Codigo_Permiso
          and a.Codigo_Empresa=Pn_codigo_empresa
          and trunc(a.fecha_solicitud) between Pd_fecIni and Pd_fecfin
          order by a.fecha_solicitud desc; */
          SELECT  
                  codigo_solicitud,
                  e.codigo_empleado,
                  e.codigo_socio, 
                  upper(e.mcli_apellido_pat || ' ' || e.mcli_apellido_mat || ' ' || mcli_nombres) as nombres_empleado,
                
                ( select descripcion 
                  from act_cargos 
                  where codigo_cargo = e.codigo_cargo
                ) as desc_cargo,
                
                 ( select descripcion 
                   from sifv_sucursales
                   where codigo_sucursal = e.codigo_sucursal_labora 
                 ) as sucursal_labora,
                     
                  b.nom_codigo_permiso||' - '||b.nom_permiso_descripcion as tipo_permiso,
                  a.fecha_solicitud,
                  a.fecha_inicial,
                  a.hora_inicial, 
                  a.fecha_final,
                  a.hora_final,
                  decode(a.necesita_adjuntar_documento,'S','Si','N','No') as requiere_documento
                  
          FROM nom_solicitud_permisos a, nom_empleados e, nom_tipo_permisos b
          WHERE a.codigo_empleado  = e.codigo_empleado 
          AND   a.codigo_empresa   = e.codigo_empresa
          AND   a.codigo_permiso   = b.nom_codigo_permiso
          AND   a.codigo_empresa   = pn_codigo_empresa
          AND trunc(a.fecha_solicitud) between pd_fecini and pd_fecfin
          ORDER BY a.fecha_solicitud DESC;           
      end if;        
    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_LISTA_PERMISOS_TODOS <br> Error al Recuperar la Informacion' || sqlerrm;                             
    END P_LISTA_PERMISOS_TODOS;     

    --====================================================
    --====================================================
    
    --====================================================
    --====================================================
    
    PROCEDURE P_DATOS_EMPLEADO_USUARIO( pn_codigo_usuario   in numeric,
                                        c_consulta          out ref_cursor,
                                        pv_error            out varchar)
    AS    
    BEGIN
      pv_error:= '';

      OPEN c_consulta FOR 
        SELECT codigo_empleado, 
               mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombre_empleado,
               codigo_cargo,
               (select descripcion 
               from act_cargos
               where codigo_cargo = ne.codigo_cargo) descripcion_cargo,
               codigo_socio,
               (SELECT CASE WHEN FECHA_INGRESO-(select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 ) <28 THEN to_char(TRUNC(LAST_DAY(SYSDATE)),'dd')-to_char(fecha_ingreso,'dd') 
                ELSE  to_char(TRUNC(LAST_DAY(SYSDATE)),'dd')-0
                END 
                FROM Nom_Empleados
                WHERE CODIGO_EMPLEADO=ne.codigo_empleado) as dias_laborados,
                mcli_apellido_pat || ' ' || mcli_apellido_mat as apellidos_empleado,  
                mcli_nombres nombres_empleado  
        FROM NOM_EMPLEADOS ne
        where numero_identificacion=(select usu_cedula from sifv_usuarios_sistema
        where codigo_usuario=pn_codigo_usuario)
        AND CODIGO_ESTADO=1;      
    EXCEPTION WHEN others THEN
          pv_error:='PROCEDIMIENTO : P_DATOS_EMPLEADO_USUARIO <br> Error al Recuperar la Informacion del empleado' || sqlerrm;                             
    END P_DATOS_EMPLEADO_USUARIO;                      

    --====================================================
    --====================================================
    
    PROCEDURE P_INSERTA_RUB_MANUAL_CON_CERO(Pn_codigo_empresa   IN number,
                                            Pn_tipo_rol         IN number,
                                            Pn_tipo_empleado    IN number,
                                            Pd_fecha_Ultimo_rol IN date,
                                            Pv_error            out varchar)
    AS
      Ln_codigo_empleado number:=0;
    BEGIN
      FOR R IN (select distinct(rub_codigo) rub_codigo
                from nom_rubros_empleados 
                where tipo_rol=Pn_tipo_rol
                and trunc(fecha)>Pd_fecha_Ultimo_rol
                --and codigo_empleado=188
                order by rub_codigo)
      LOOP
          FOR E IN (SELECT codigo_empleado FROM Nom_Empleados
                    where tipo_empleado=Pn_tipo_empleado
                    and codigo_empresa=Pn_codigo_empresa
                    --and codigo_empleado=188
                    order by codigo_empleado)
          LOOP
              begin
                select codigo_empleado into ln_codigo_empleado 
                from nom_rubros_empleados
                where codigo_empleado=e.Codigo_Empleado
                and tipo_rol=Pn_tipo_rol
                and trunc(fecha)>Pd_fecha_Ultimo_rol
                and rub_codigo=r.Rub_Codigo
                and rownum=1;
              exception when no_data_found then
                  ln_codigo_empleado := 0;
              end;  

              if Ln_codigo_empleado=0 then
                for I in (select * 
                          from nom_rubros_empleados 
                          where tipo_rol=Pn_tipo_rol
                          and trunc(fecha)>Pd_fecha_Ultimo_rol
                          and rub_codigo=r.Rub_Codigo
                          and rownum=1)
                loop  
                  begin        
                    insert into nom_rubros_empleados
                    values
                      (i.tipo_rol, r.rub_codigo, e.codigo_empleado, 0, i.fecha, i.fecha_sistema, 
                       i.fecha_liquidacion, i.codigo_usuario, i.teminal, i.codigo_empresa, 
                       i.observaciones, i.codigo_ingreso, 200+e.Codigo_Empleado, i.codigo_credito);
                  exception when others then
                    pv_error:='PROCEDIMIENTO : P_INSERTA_RUB_MANUAL_CON_CERO <br> Error : ' || sqlerrm||'. Empl:'||e.codigo_empleado||' Ing.'||i.codigo_ingreso||' Fila.'||200+e.Codigo_Empleado||' Rub.'||r.rub_codigo;
                    return;
                  end;  
                end loop;
              end if;
              
	        END LOOP;  
      END LOOP;                  
    EXCEPTION WHEN others THEN
          pv_error:=pv_error;
          return;
    END P_INSERTA_RUB_MANUAL_CON_CERO;                      

    --====================================================
    --====================================================
    
    Procedure P_OFICINA_LABORA (Pn_Codigo_empresa in number,
                                c_empleados out ref_cursor,
                                c_sucursales out ref_cursor)
    AS
    BEGIN
      OPEN c_empleados FOR
        SELECT CODIGO_CARGO,DESCRIPCION,CARGO_VINCULADO FROM Act_Cargos
        where codigo_empresa=Pn_Codigo_empresa
        ORDER BY CODIGO_CARGO;

      OPEN c_sucursales FOR
        SELECT CODIGO_SUCURSAL,DESCRIPCION FROM Sifv_Sucursales
        where codigo_empresa=Pn_Codigo_empresa
        ORDER BY CODIGO_SUCURSAL;
    END;

        
    --====================================================
    --====================================================

    Procedure P_EMPLEADOS (Pn_Codigo_Empresa in number,
                           c_busca_emp       out ref_cursor)
    IS
    BEGIN
      open c_busca_emp for
          select codigo_empleado,Mcli_Apellido_Pat||' '||Mcli_Apellido_Mat||' '||Mcli_nombres nombres 
          from NOM_EMPLEADOS
          where codigo_empresa=Pn_Codigo_Empresa
          order by codigo_empleado;
    END P_EMPLEADOS;

    --====================================================
    --====================================================
    
    PROCEDURE P_SOLICITUD_ENCARGO_FUNCIONES(Pn_codigo_Empresa      in number, 
                                            Pn_Codigo_Usuario      in number,
                                            Pn_codigo_solicitud    in out number,
                                            Pn_codigo_empleado     in number, 
                                            Pn_codigo_empleado_Enc in number, 
                                            Pd_fecIni              in date,
                                            Pd_FecFin              in date,
                                            Pv_Mot_Observaciones   in varchar2,
                                            Pv_Accion              in varchar,
                                            pv_error               out varchar)
    IS
      Ln_Secuencia  number:= 0;
      ln_existe     number:=0;
    BEGIN
        If PV_ACCION = 'GRABAR' then
            begin
              Select NVL(count(*), 0)
              into ln_existe 
              from NOM_ENCARGO_FUNCIONES
              where codigo_empleado_encargo=72 
              and trunc(sysdate)>trunc(fecha_final)
              and codigo_empresa=Pn_codigo_Empresa;
            exception when no_data_found then
              ln_existe:=0;
            end;
                
            If Ln_Existe>0 then 
              pv_error:='El empleado tiene un encargo en funciones..';
              return;
            END if; 
              
            If LN_EXISTE = 0 then ---Nuevo
                select NVL(MAX(codigo_solicitud), 0) + 1
                into Ln_Secuencia
                from NOM_ENCARGO_FUNCIONES;

                insert into NOM_ENCARGO_FUNCIONES
                values (Pn_codigo_empresa, 
                        Pn_codigo_usuario, 
                        Ln_Secuencia, 
                        Pn_codigo_empleado,
                        Pn_codigo_empleado_Enc, 
                        Pd_fecIni, 
                        Pd_FecFin, 
                        sysdate, 
                        Pv_Mot_Observaciones);
              Pn_codigo_solicitud:=Ln_Secuencia;
             END If;
          End if;
            
          If PV_ACCION = 'ELIMINAR' then
             delete from NOM_ENCARGO_FUNCIONES 
             where codigo_solicitud = Pn_codigo_solicitud
             and codigo_empresa = pn_codigo_empresa;
          END IF;

    EXCEPTION WHEN others THEN
      pv_error:='PROCEDIMIENTO : P_SOLICITUD_ENCARGO_FUNCIONES <br> Error al guardar la Informacion' || sqlerrm;                             
    END P_SOLICITUD_ENCARGO_FUNCIONES;

    --====================================================
    --====================================================

    Procedure P_LISTA_ENCARGOS_FUNC (Pn_Codigo_Empresa in number,
                                     Pd_fecIni         in date,
                                     Pd_fecFin         in date,
                                     c_busca_emp       out ref_cursor)
    IS
    BEGIN
      open c_busca_emp for
        select codigo_solicitud,codigo_empleado,
               (select Mcli_Apellido_Pat||' '||Mcli_Apellido_Mat||' '||Mcli_nombres from nom_empleados where codigo_empleado=a.Codigo_Empleado ) nombres_empleado,
               Codigo_Empleado_Encargo,
               (select Mcli_Apellido_Pat||' '||Mcli_Apellido_Mat||' '||Mcli_nombres from nom_empleados where codigo_empleado=a.Codigo_Empleado_Encargo ) nombres_empleado,
               fecha_inicial,fecha_final,a.Motivo_Observaciones
         from NOM_ENCARGO_FUNCIONES a
        where trunc(fecha_solicitud) between Pd_fecIni and Pd_fecFin
        and codigo_empresa=Pn_Codigo_Empresa
        ORDER BY fecha_solicitud;
    END P_LISTA_ENCARGOS_FUNC;

    --====================================================
    --====================================================
    Procedure P_LISTA_SOLOCITUDES_SOCIOS (pn_codigo_empleado in number,
                                         pv_error           out varchar2,
                                         c_solicitudes       out ref_cursor)
    IS
    BEGIN
      open c_solicitudes for
        SELECT SV.*,
        (SELECT MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES
        FROM NOM_EMPLEADOS
        WHERE CODIGO_EMPLEADO = SV.CODIGO_EMPLEADO) NOMBRE_EMPLEADO,
        DECODE(ESTADO,'P','PENDIENTE','C','APROBADO') DESCRIPCION_ESTADO,
        (select descripcion 
         from act_cargos
         where codigo_cargo = sv.codigo_cargo) descripcion_cargo
        FROM NOM_SOLICITUD_VACACIONES SV 
        WHERE CODIGO_EMPLEADO=pn_codigo_empleado 
        AND ESTADO IN ('P','C')
        ORDER BY CODIGO_SOLICITUD;
   EXCEPTION WHEN OTHERS THEN
     pv_error:='Error al obtener la solicitud de empleado. '||sqlerrm;     
   END P_LISTA_SOLOCITUDES_SOCIOS;
   
  --=============================================================================== 
  PROCEDURE P_GUARDA_TIPO_PERMISOS(pv_accion                       in varchar2,
                                   pv_nom_permiso_descripcion      in varchar2,
                                   pv_adjunta_documento            in varchar2,
                                   pn_nom_codigo_permiso           in out number,
                                   pv_error                        out varchar2)
  IS
     ln_nom_codigo_permiso      number:=0;
     ln_existe                  number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      begin
        select  count(*)
        into ln_existe
        from NOM_TIPO_PERMISOS
        where nom_codigo_permiso = pn_nom_codigo_permiso;
      exception when others then
        pv_error:='Error al momento de verificar el tipo de permiso.<br>' || sqlerrm;
        return;
      end;
    
      begin
        select  nvl(max(nom_codigo_permiso),0) + 1
        into ln_nom_codigo_permiso
        from NOM_TIPO_PERMISOS;
      exception when others then
        pv_error:='Error al genereral el codigo.<br>' || sqlerrm;
        return;
      end;
        
      if ln_existe = 0 then--INSERTAR 
          begin
            insert into NOM_TIPO_PERMISOS
            values (ln_nom_codigo_permiso,--      NUMBER,
                    pv_nom_permiso_descripcion,-- VARCHAR2(40),
                    pv_adjunta_documento --       VARCHAR2(1)
                     );
             pn_nom_codigo_permiso:= ln_nom_codigo_permiso;      
          exception when others then
            pv_error:='Error al momento de guardar el tipo de permiso: '|| sqlerrm;
            return;
          end;
      else--ACTUALIZAR
        begin
          update NOM_TIPO_PERMISOS
            set nom_permiso_descripcion = pv_nom_permiso_descripcion,-- VARCHAR2(40),
                adjunta_documento = pv_adjunta_documento --       VARCHAR2(1)
            where nom_codigo_permiso = pn_nom_codigo_permiso;
          exception when others then
              pv_error:='Error al momento de actualizar el tipo de permiso: '|| sqlerrm;
              return;
          end;
      end if;
    else--ELIMINAR
      begin
        delete from NOM_TIPO_PERMISOS
        where nom_codigo_permiso = pn_nom_codigo_permiso;
      exception when others then
        pv_error:='Error al momento de eliminar el tipo de permiso: '|| sqlerrm;
        return;
      end;  
    end if;
	EXCEPTION WHEN OTHERS THEN
     pv_error:='Error General al momento de guardar el tipo de permiso.<br>' || sqlerrm;
  END P_GUARDA_TIPO_PERMISOS;
  
  --=============================================================================== 
  Procedure P_LISTA_TIPO_PERMISOS (pv_tipo_busqueda     in varchar2,
                                   pv_filtro            in varchar2,
                                   pv_error             out varchar2,
                                   c_tipo_permisos      out ref_cursor)
    IS
    BEGIN
      if pv_tipo_busqueda = 'COD' then
        open c_tipo_permisos for
          select * from NOM_TIPO_PERMISOS
          where nom_codigo_permiso=pv_filtro;
      end if;
      
      if pv_tipo_busqueda = 'DES' then
        open c_tipo_permisos for
          select * from NOM_TIPO_PERMISOS
          where upper(nom_permiso_descripcion) like '%'|| upper(pv_filtro) || '%'
          order by nom_codigo_permiso;
      end if;
   EXCEPTION WHEN OTHERS THEN
     pv_error:='Error al obtener el listado de permisos. '||sqlerrm;     
   END P_LISTA_TIPO_PERMISOS;
        
  --=============================================================================== 

  PROCEDURE P_ACREDITA_ROL (Pn_CodigoEmpresa    in number,
                            Pd_FechaRol         in date,
                            Pn_TipoRol          in number,
                            Pn_CodigoUsuario    in number,
                            Pv_CodigoError      out varchar2)
  IS                               
    Ln_Secuencia          Number := 0;
    Lv_Nombres            Varchar2(100);
    Lv_Cedula             Varchar2(13);
    Lv_Direccion          Varchar2(200);
    Lv_Telefono           Varchar2(200);
    Lv_CuenNumeroCuenta   Varchar2(30);
    Ln_Sucursal           Number;
    Ln_Agencia            Number;
    Ln_Transaccion        Number;
    Lv_CodigoError        Varchar2(800);
    Ln_SucursalTrabaja    Number;
    Pn_codigo_socio       Number;
    LV_NUMERO_COMPROBANTE        varchar2(30);
    PARTE_INICIAL                varchar2(30);
    LV_FUENTE                    varchar2(300):='ROL PAGOS '|| Pd_FechaRol;
    LN_PERIODO                   NUMBER:=to_CHAR(sysdate,'yyyy');
    FECHA_COMPROBANTES           date := sysdate;
  BEGIN
    for rol in (SELECT codigo_empleado,valor FROM Nom_Rol_Calculado 
                where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                            where codigo_empresa=Pn_CodigoEmpresa)
                AND RUB_CODIGO=70
                --and codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                and trunc(fecha_rol)=Pd_FechaRol
                )
    loop
				     --SACA LOS DATOS DEL EMPLEADO
					begin
				     SELECT MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES, NUMERO_IDENTIFICACION,
                    CALLE_PRIN||' '||NUMEROCASA||' '||CALLE_SECU,TELEFONO_CONV||' - '||TELEFONO_CEL1,
                    Cuen_Numero_Cuenta,Codigo_Socio
				     INTO   Lv_Nombres, Lv_Cedula, Lv_Direccion, Lv_Telefono,
				            Lv_CuenNumeroCuenta, pn_codigo_socio
             FROM   Nom_Empleados
				     WHERE  codigo_empleado = rol.codigo_empleado
				     AND    codigo_empresa  = Pn_CodigoEmpresa;
				     Ln_Secuencia := Ln_Secuencia + 1;
					EXCEPTION WHEN NO_DATA_FOUND THEN
            Pv_CodigoError:='No encuentra datos del empleado '|| rol.codigo_Empleado;
					 	return;
					END;				     
					
					BEGIN
						 /*SELECT codigo_sucursal, codigo_agencia
				     INTO   Ln_Sucursal, Ln_Agencia
						 FROM   SOCIOS
						 WHERE  codigo_socio   = pn_codigo_socio
						 AND    codigo_estado_soli = 1
						 AND    codigo_empresa = Pn_CodigoEmpresa;
             SELECT( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) ,( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
             INTO   Ln_Sucursal, Ln_Agencia
             FROM   VIMACOOP.pers_personas p
                    left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                    left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                    inner join VIMACOOP.Pers_Personas_Relacion_Institucion pri on pri.codigo_persona = p.codigo_persona
                          and pri.estado = 1 and pri.codigo_relacion = 1
             WHERE  p.codigo_persona   = pn_codigo_socio;*/   
             
              SELECT( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) ,( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
             INTO   Ln_Sucursal, Ln_Agencia
             FROM   VIMACOOP.pers_personas p
                    inner join VIMACOOP.Pers_Personas_Relacion_Institucion pri on pri.codigo_persona = p.codigo_persona
                          and pri.estado = 1 and pri.codigo_relacion = 1
             WHERE  p.codigo_persona   = pn_codigo_socio;    
                       

					EXCEPTION WHEN NO_DATA_FOUND THEN
            Pv_CodigoError:='Atencion. Error en LA SUCURSAL A DONDE PERTENECE EL EMPLEADO '||rol.CODIGO_EMPLEADO||' '||sqlerrm;
					 	return;
					END;				     				

          if rol.Valor>0 then
            PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( Pn_CodigoEmpresa,
                                                  1,
                                                  1,
                                                  1,
                                                  1,
                                                  2,
                                                  Lv_CuenNumeroCuenta,
                                                  Lv_Cedula,
                                                  3,
                                                  'rol '||rol.codigo_empleado,
                                                  rol.valor,
                                                  0,
                                                  'ROL DE PAGOS DEL MES DE '||Pd_FechaRol,
                                                  Ln_Sucursal,
                                                  1,
                                                  'SERVER',
                                                  Pn_CodigoUsuario,
                                                  Ln_Sucursal,
                                                  null,
                                                  Ln_Transaccion,
                                                  Lv_CodigoError );   
            if Lv_CodigoError is not null then
              Pv_CodigoError:=Lv_CodigoError;
              rollback;   
              return;             
            end if;
          end if;  
    end loop;  
    commit;                  

  END P_ACREDITA_ROL;
    
  --============================================
  --============================================

  PROCEDURE P_CONTABILIZA_ROL (Pn_CodigoEmpresa    in number,
                               Pd_FechaRol         in date,
                               Pn_TipoRol          in number,
                               Pn_CodigoUsuario    in number,
                               Pv_CodigoError      out varchar2)
  IS                               
    Ln_sum_rub_Tot  number(16,2):=0;
    Ln_sum_rub_Tot_cre  number(16,2):=0;
    Ln_TipoDoc number:=3;
    Lv_ComConcepto  varchar2(200):='Contabilizacion Rol de '||Pd_FechaRol||'. TipoRol: '||Pn_TipoRol;
    Lv_ComEstado varchar2(1):= 'M';
    Lv_RubroOTrx varchar2(1):= 'R';
    Ln_PerCodigo number:=To_char(sysdate,'yyyy'); 
    Ln_CodigoRubro number:=1;
    Ln_Secuencia number:=0;
    Ln_Moneda number:=1;
    Ln_NumLinea number:=1;
    Lv_cue_codigo_Cred varchar2(10):='29080500';
    LV_NUMERO_COMPROBANTE        varchar2(30);
    PARTE_INICIAL                varchar2(30);
    LV_FUENTE                    varchar2(300):='ROL PAGOS '|| Pd_FechaRol;
    LN_PERIODO                   NUMBER:=to_CHAR(sysdate,'yyyy');
    FECHA_COMPROBANTES           date := sysdate;
    Ln_Codigo_sucursal number:=0;
  BEGIN
    select Secuencia3.Nextval into Ln_Secuencia from dual;
    
    for c in (select codigo_sucursal from Sifv_Sucursales 
              where codigo_empresa=Pn_CodigoEmpresa 
              and codigo_sucursal not in 0
              order by codigo_sucursal)
    loop
        Ln_Codigo_sucursal:=c.codigo_sucursal;
        
        begin 
          select codigo_sucursal into Ln_Codigo_sucursal from sifv_ventanillas_sucursales
          where codigo_ventanilla=c.codigo_sucursal
          and codigo_empresa=1;
        exception when no_data_found then
          Ln_Codigo_sucursal:=c.codigo_sucursal;
          when others then 
            Pv_CodigoError:=sqlerrm;
            rollback;
            return;
        end;
                        
        Ln_NumLinea:=1;
        Ln_sum_rub_Tot:=0;
        Ln_sum_rub_Tot_cre:=0;
        Pv_CodigoError := NULL;

        -- INICIA CONTABILIZACION POR SUCURSAL
        SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
        INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
        FROM CON_TIPODOCUMENTOS 
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=Ln_Codigo_sucursal 
        AND PER_CODIGO=LN_PERIODO
        and codigo_empresa=1;--Recupero el numero y la parte inicial
                                                    
        LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');--Armo el codigo
                      
        UPDATE CON_TIPODOCUMENTOS
        SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=Ln_Codigo_sucursal 
        AND PER_CODIGO=LN_PERIODO
        and codigo_empresa=1;--s.codigo_empresa;--Actualizo la secuencia
                      
        begin
          INSERT INTO CON_CABECERA_COMPROBANTES VALUES( Ln_TipoDoc,
                                                        1,
                                                        LV_NUMERO_COMPROBANTE,
                                                        Lv_ComConcepto,
                                                        LV_FUENTE,
                                                        55,
                                                        55,
                                                        LV_FUENTE,
                                                        '.',
                                                        0,
                                                        '.',
                                                        '.',
                                                        '.',
                                                        '.', --com_nrotran
                                                        FECHA_COMPROBANTES,
                                                        'M',
                                                        LN_PERIODO,
                                                        1,
                                                        1,
                                                        Ln_Codigo_sucursal);
        exception when others then
           Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
           return;
        end;

        for conta in ( select * from (
                          SELECT rub_codigo,
                              sum(valor) valor,
                              (select rub_cuenta_contable from nom_rubros where rub_codigo=a.Rub_Codigo and codigo_empresa=Pn_CodigoEmpresa) cue_codigo,
                              'D' Deb_cre
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_sucursal_labora=c.codigo_sucursal
                                                    and (fecha_salida is null
                                                    or fecha_salida between (select trunc(Pd_FechaRol,'MM') from dual) 
                                                                      and Pd_FechaRol)
                                                    and codigo_empresa=Pn_CodigoEmpresa)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          and codigo_empresa=Pn_CodigoEmpresa
                          and rub_codigo not in (37,39,11,12,18)
                          group by rub_codigo
                       )
                       where valor>0 
                       and cue_codigo like ('45%')
                       and cue_codigo is not null
                       
                       UNION ALL
                       
                       select * from (
                          SELECT rub_codigo,
                              sum(valor) valor,
                              (select rub_cuenta_contable from nom_rubros where rub_codigo=a.Rub_Codigo and codigo_empresa=Pn_CodigoEmpresa) cue_codigo,
                              'C' Deb_cre
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_sucursal_labora=c.codigo_sucursal
                                                    and (fecha_salida is null
                                                    or fecha_salida between (select trunc(Pd_FechaRol,'MM') from dual) 
                                                                      and Pd_FechaRol)
                                                    and codigo_empresa=Pn_CodigoEmpresa)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          and codigo_empresa=Pn_CodigoEmpresa
                          and rub_codigo in (37,39)
                          and rub_codigo not in (11,12,18)
                          group by rub_codigo
                       )
                       where valor>0 
                       and cue_codigo like ('45%')
                       and cue_codigo is not null
                       ) 
        loop
            
            if conta.Valor>0 and conta.Cue_Codigo is not null then

              if conta.Deb_Cre='D' then
                Ln_sum_rub_Tot:=Ln_sum_rub_Tot+conta.Valor;
              else
                Ln_sum_rub_Tot_cre:=Ln_sum_rub_Tot_cre+conta.Valor;
              end if;

              begin
                  INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                              1,
                                                              0,
                                                              3,
                                                              conta.cue_codigo,
                                                              Lv_ComConcepto,
                                                              conta.Deb_Cre, --deb_cre,
                                                              conta.valor,
                                                              0,
                                                              0,
                                                              0,
                                                              Ln_NumLinea,
                                                              LN_PERIODO,
                                                              1,
                                                              1,
                                                              Ln_Codigo_sucursal); 
                  Ln_NumLinea:=Ln_NumLinea+1;
              exception when others then
                 Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
                 return;
              end;
              
            end if;  

        end loop;            

        -- contabilizo el detalle de la cuenta de credito 
        
        begin
            INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                        1,
                                                        0,
                                                        3,
                                                        Lv_cue_codigo_Cred,
                                                        Lv_ComConcepto,
                                                        'C', --deb_cre,
                                                        Ln_sum_rub_Tot-Ln_sum_rub_Tot_cre,
                                                        0,
                                                        0,
                                                        0,
                                                        Ln_NumLinea,
                                                        LN_PERIODO,
                                                        1,
                                                        1,
                                                        Ln_Codigo_sucursal); 
            Ln_NumLinea:=Ln_NumLinea+1;
        exception when others then
           Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
           return;
        end;
           
    end loop;            

    commit;
    
    PK_NOMINAS.P_CONTA_ROL_DISTRIBUCION ( Pn_CodigoEmpresa,
                                          Pd_FechaRol,
                                          Pn_TipoRol,
                                          Pn_CodigoUsuario,
                                          Pv_CodigoError);
    if Pv_CodigoError is not null then
       Pv_CodigoError := 'Atencion. Error al contabilizar la distribucion del rol '||sqlerrm;
       return;
    end if;
  
    
  END P_CONTABILIZA_ROL;
  
  --============================================
  --============================================
  
  PROCEDURE P_CONTA_ROL_DISTRIBUCION (Pn_CodigoEmpresa    in number,
                                      Pd_FechaRol         in date,
                                      Pn_TipoRol          in number,
                                      Pn_CodigoUsuario    in number,
                                      Pv_CodigoError      out varchar2)
  IS                               
    Ln_TipoDoc number:=3;
    Lv_ComConcepto  varchar2(200):='Contabilizacion Rol de '||Pd_FechaRol||'. TipoRol: '||Pn_TipoRol;
    Lv_ComEstado varchar2(1):= 'M';
    Lv_RubroOTrx varchar2(1):= 'R';
    Ln_PerCodigo number:=To_char(sysdate,'yyyy'); 
    Ln_CodigoRubro number:=1;
    Ln_Secuencia number:=0;
    Ln_Moneda number:=1;
    Ln_NumLinea number:=1;
    Ln_ValRub22 number(16,2):=0;
    Ln_valor_Multas number(16,2):=0;
    LV_NUMERO_COMPROBANTE        varchar2(30);
    PARTE_INICIAL                varchar2(30);
    LV_FUENTE                    varchar2(300):='ROL PAGOS '|| Pd_FechaRol;
    FECHA_COMPROBANTES           date := sysdate;
  BEGIN
    select Secuencia3.Nextval into Ln_Secuencia from dual;
    
    -- INICIA CONTABILIZACION POR SUCURSAL
    SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
    INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
    FROM CON_TIPODOCUMENTOS 
    WHERE TIP_DOC_CODIGO=Ln_TipoDoc
    AND CODIGO_SUCURSAL=0 
    AND PER_CODIGO=Ln_PerCodigo
    and codigo_empresa=1;--Recupero el numero y la parte inicial
                                                    
    LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');--Armo el codigo
                      
    UPDATE CON_TIPODOCUMENTOS
    SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
    WHERE TIP_DOC_CODIGO=Ln_TipoDoc
    AND CODIGO_SUCURSAL=0
    AND PER_CODIGO=Ln_PerCodigo
    and codigo_empresa=1;--s.codigo_empresa;--Actualizo la secuencia
                      
    begin
      INSERT INTO CON_CABECERA_COMPROBANTES VALUES( Ln_TipoDoc,
                                                    1,
                                                    LV_NUMERO_COMPROBANTE,
                                                    Lv_ComConcepto,
                                                    LV_FUENTE,
                                                    55,
                                                    55,
                                                    LV_FUENTE,
                                                    '.',
                                                    0,
                                                    '.',
                                                    '.',
                                                    '.',
                                                    '.', --com_nrotran
                                                    FECHA_COMPROBANTES,
                                                    'M',
                                                    Ln_PerCodigo,
                                                    1,
                                                    1,
                                                    0);
    exception when others then
       Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
       return;
    end;
    
    for c1 in (select * from (
                          SELECT rub_codigo,
                              sum(valor) valor,
                              (select rub_cuenta_contable from nom_rubros where rub_codigo=a.Rub_Codigo and codigo_empresa=1) cue_codigo,
                              'D' Deb_cre, 0 codigo_sucursal
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_sucursal_labora=0
                                                    and  codigo_empresa=1)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          and codigo_empresa=Pn_CodigoEmpresa
                          group by rub_codigo
                       )
                       where valor>0 
                       and cue_codigo is not null
                       and cue_codigo in (select rub_cuenta_contable from Nom_Rubros where rub_tipo='I')
                       and (rub_codigo between 1 and 30
                       and rub_codigo not in (11,12,18))
                       order by rub_codigo) 
    loop
        if c1.Valor>0 and c1.Cue_Codigo is not null then
          begin
              INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                          1,
                                                          0,
                                                          3,
                                                          c1.cue_codigo,
                                                          Lv_ComConcepto,
                                                          c1.Deb_Cre, --deb_cre,
                                                          c1.valor,
                                                          0,
                                                          0,
                                                          0,
                                                          Ln_NumLinea,
                                                          Ln_PerCodigo,
                                                          1,
                                                          1,
                                                          c1.Codigo_Sucursal); 
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    for c2 in ( select '190805'||lpad(codigo_sucursal_labora,2,'0') cue_codigo,codigo_sucursal_labora,sum (valor) valor, 'D' com_cre_deb, 0 codigosucursal
                FROM Nom_Rol_Calculado a, Nom_Empleados b
                where a.codigo_empleado = b.codigo_empleado 
                and codigo_sucursal_labora not in (0)
                and tipo_rol=Pn_TipoRol
                and trunc(fecha_rol)=Pd_FechaRol
                and rub_codigo in (select rub_codigo from Nom_Rubros where rub_tipo='I')
                --and a.codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                and rub_codigo not in (2,11,12,18,4,22,29,30)
                and rub_codigo between 1 and 30
                and a.codigo_empresa=Pn_CodigoEmpresa
                group by codigo_sucursal_labora
                order by codigo_sucursal_labora) 
    loop
        Ln_valor_Multas:=0;

        select sum(valor) into Ln_valor_Multas from (
          SELECT rub_codigo,
              sum(valor) valor,
              (select rub_cuenta_contable from nom_rubros where rub_codigo=a.Rub_Codigo and codigo_empresa=1) cue_codigo,
              'C' Deb_cre
          FROM Nom_Rol_Calculado a
          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                    where codigo_sucursal_labora=c2.Codigo_Sucursal_Labora
                                    and (fecha_salida is null
                                    or fecha_salida between (select trunc(Pd_FechaRol,'MM') from dual) 
                                                      and trunc(Pd_FechaRol))
                                    and codigo_empresa=1)
          and tipo_rol=Pn_TipoRol
          and trunc(fecha_rol)=TRUNC(Pd_FechaRol)
          and codigo_empresa=Pn_CodigoEmpresa
          and rub_codigo in (37,39)
          and rub_codigo not in (11,12,18)
          group by rub_codigo
        )
        where valor>0 
        and cue_codigo like ('45%')
        and cue_codigo is not null;

        Ln_ValRub22:=0;
        
        select nvl(sum(valor),0) into Ln_ValRub22
        FROM Nom_Rol_Calculado a, Nom_Empleados b
        where a.codigo_empleado = b.codigo_empleado 
        and codigo_sucursal_labora = c2.Codigo_Sucursal_labora
        and tipo_rol=1
        and trunc(fecha_rol)=Pd_FechaRol
        and rub_codigo in (select rub_codigo from Nom_Rubros where rub_tipo='I')
        --and a.codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
        and rub_codigo = 22
        and a.codigo_empresa=Pn_CodigoEmpresa;        
        
        c2.Valor:=c2.Valor-Ln_ValRub22-nvl(Ln_valor_Multas,0);
        
        if c2.Valor>0 and c2.Cue_Codigo is not null then
          begin
              INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                          1,
                                                          0,
                                                          3,
                                                          c2.cue_codigo,
                                                          Lv_ComConcepto,
                                                          c2.com_cre_deb, --deb_cre,
                                                          c2.valor,
                                                          0,
                                                          0,
                                                          0,
                                                          Ln_NumLinea,
                                                          Ln_PerCodigo,
                                                          1,
                                                          1,
                                                          c2.CodigoSucursal); 
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    for c3 in ( select * from (
                          SELECT rub_codigo,
                              sum(valor) valor,
                              (select rub_cuenta_contable from nom_rubros where rub_codigo=a.Rub_Codigo and codigo_empresa=1) cue_codigo,
                              'C' Deb_cre,0 codigo_sucursal
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_empresa=1)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          and rub_codigo not in (37,39)
                          and codigo_empresa=Pn_CodigoEmpresa
                          group by rub_codigo
                       )
                       where valor>0 
                       and cue_codigo is not null
                       and (rub_codigo between 31 and 70
                       or rub_codigo in (21))
                       union all
                       select * from (
                          SELECT rub_codigo,
                              sum(valor) valor,
                              (select rub_cuenta_contable from nom_rubros where rub_codigo=a.Rub_Codigo and codigo_empresa=1) cue_codigo,
                              'C' Deb_cre,0 codigo_sucursal
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_sucursal_labora=0
                                                    and codigo_empresa=Pn_CodigoEmpresa)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          and rub_codigo in (37,39)
                          and codigo_empresa=Pn_CodigoEmpresa
                          group by rub_codigo
                       )
                       where valor>0 
                       and cue_codigo is not null
                       and (rub_codigo between 31 and 70
                       or rub_codigo in (21))
                       )
    loop
        if c3.Valor>0 and c3.Cue_Codigo is not null then
          if c3.Rub_Codigo=21 then
            c3.Cue_Codigo:='25032005';
          end if;  
          begin
              INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                          1,
                                                          0,
                                                          3,
                                                          c3.cue_codigo,
                                                          Lv_ComConcepto,
                                                          c3.Deb_Cre, --deb_cre,
                                                          c3.valor,
                                                          0,
                                                          0,
                                                          0,
                                                          Ln_NumLinea,
                                                          Ln_PerCodigo,
                                                          1,
                                                          1,
                                                          c3.Codigo_Sucursal); 
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

  END P_CONTA_ROL_DISTRIBUCION;

  --================================================
  --================================================
  
  PROCEDURE P_CONTA_ROL_DISTRIBUCION_res (Pn_CodigoEmpresa    in number,
                                      Pd_FechaRol         in date,
                                      Pn_TipoRol          in number,
                                      Pn_CodigoUsuario    in number,
                                      Pv_CodigoError      out varchar2)
  IS                               
    Ln_TipoDoc number:=3;
    Lv_ComConcepto  varchar2(200):='Contabilizacion Rol Distribuido de '||Pd_FechaRol||'. TipoRol: '||Pn_TipoRol;
    Lv_ComEstado varchar2(1):= 'M';
    Lv_RubroOTrx varchar2(1):= 'R';
    Ln_PerCodigo number:=To_char(sysdate,'yyyy'); 
    Ln_CodigoRubro number:=0;
    Ln_Secuencia number:=0;
    Ln_Moneda number:=1;
    Ln_NumLinea number:=1;
  BEGIN
    select Secuencia3.Nextval into Ln_Secuencia from dual;
    
    begin
     INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                       Lv_ComConcepto,
                                                       Lv_ComEstado,
                                                       Pn_CodigoEmpresa,
                                                       0,
                                                       1,--ActividadFinanciera,
                                                       0,
                                                       Lv_RubroOTrx,
                                                       Ln_CodigoRubro,
                                                       Ln_Moneda,
                                                       0,
                                                       0,
                                                       Ln_PerCodigo,
                                                       Pn_CodigoUsuario,
                                                       Ln_Secuencia,
                                                       SYSDATE,
                                                       0);
    exception when others then
       Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
       return;
    end;

    for c1 in (select cue_codigo,sum(com_valor) valor,'D' com_cre_deb, 0 codigo_sucursal 
               from Capta_Det_Contabiliza_Diaria
                where trunc(com_fecha)=trunc(sysdate)
                and codigo_transaccion=0
                and codigo_sucursal=0
                and com_cre_deb='D'
                and cue_codigo like ('45%')
                and codigo_rubro=Pn_TipoRol--esto es para identificar el rol
                and codigo_empresa=1
                group by cue_codigo
                order by cue_codigo) 
    loop
        if c1.Valor>0 and c1.Cue_Codigo is not null then
          begin
              INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 0,
                                                                3,--tipo_cue_codigo,
                                                                c1.cue_codigo,
                                                                Lv_ComConcepto,
                                                                c1.Com_Cre_Deb,
                                                                0, -- com_compromiso,
                                                                0, -- com_deven_ga,
                                                                0, -- com_deven_in,
                                                                Ln_NumLinea,
                                                                Pn_CodigoEmpresa,
                                                                0,
                                                                1,--ActividadFinanciera,
                                                                0,
                                                                Pn_TipoRol,  -- ojo aqui va codigo rubro
                                                                Ln_Moneda,
                                                                0,
                                                                1,--TipoCliente,
                                                                Ln_PerCodigo,
                                                                Ln_Secuencia,
                                                                c1.valor, 
                                                                SYSDATE,
                                                                c1.Codigo_Sucursal,
                                                                'N');
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    for c1 in (select cue_codigo,sum(com_valor) valor,'D' com_cre_deb, 0 codigo_sucursal 
               from Capta_Det_Contabiliza_Diaria
                where trunc(com_fecha)=trunc(sysdate)
                and codigo_transaccion=0
                and codigo_sucursal=0
                and com_cre_deb='D'
                and cue_codigo like ('45%')
                and codigo_rubro=Pn_TipoRol--esto es para identificar el rol
                and codigo_empresa=1
                group by cue_codigo
                order by cue_codigo) 
    loop
        if c1.Valor>0 and c1.Cue_Codigo is not null then
          begin
              INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 0,
                                                                3,--tipo_cue_codigo,
                                                                c1.cue_codigo,
                                                                Lv_ComConcepto,
                                                                c1.Com_Cre_Deb,
                                                                0, -- com_compromiso,
                                                                0, -- com_deven_ga,
                                                                0, -- com_deven_in,
                                                                Ln_NumLinea,
                                                                Pn_CodigoEmpresa,
                                                                0,
                                                                1,--ActividadFinanciera,
                                                                0,
                                                                Pn_TipoRol,  -- ojo aqui va codigo rubro
                                                                Ln_Moneda,
                                                                0,
                                                                1,--TipoCliente,
                                                                Ln_PerCodigo,
                                                                Ln_Secuencia,
                                                                c1.valor, 
                                                                SYSDATE,
                                                                c1.Codigo_Sucursal,
                                                                'N');
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    for c2 in ( select '190805'||lpad(codigo_sucursal,2,'0') cue_codigo,sum(com_valor) valor, 'D' com_cre_deb, 0 codigo_sucursal 
                from Capta_Det_Contabiliza_Diaria
                where trunc(com_fecha)=trunc(sysdate)
                and codigo_transaccion=0
                and com_cre_deb='C'
                and codigo_sucursal not in (0)
                and cue_codigo like ('29%')
                and codigo_rubro=Pn_TipoRol--esto es para identificar el rol
                and codigo_empresa=Pn_codigoEmpresa
                group by codigo_sucursal
                order by codigo_sucursal) 
    loop
        if c2.Valor>0 and c2.Cue_Codigo is not null then
          begin
              INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 0,
                                                                3,--tipo_cue_codigo,
                                                                c2.cue_codigo,
                                                                Lv_ComConcepto,
                                                                c2.Com_Cre_Deb,
                                                                0, -- com_compromiso,
                                                                0, -- com_deven_ga,
                                                                0, -- com_deven_in,
                                                                Ln_NumLinea,
                                                                Pn_CodigoEmpresa,
                                                                0,
                                                                1,--ActividadFinanciera,
                                                                0,
                                                                Pn_TipoRol,  -- ojo aqui va codigo rubro
                                                                Ln_Moneda,
                                                                0,
                                                                1,--TipoCliente,
                                                                Ln_PerCodigo,
                                                                Ln_Secuencia,
                                                                c2.valor, 
                                                                SYSDATE,
                                                                c2.Codigo_Sucursal,
                                                                'N');
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    for c3 in ( select cue_codigo,sum(com_valor) valor,'C' Com_Cre_Deb, 0 codigo_sucursal 
                from Capta_Det_Contabiliza_Diaria
                where trunc(com_fecha)=trunc(sysdate)
                and codigo_transaccion=0
                and codigo_sucursal=0
                and com_cre_deb='D'
                and cue_codigo like ('16%')
                and codigo_rubro=Pn_TipoRol--esto es para identificar el rol
                and codigo_empresa=Pn_codigoEmpresa
                group by cue_codigo
                order by cue_codigo) 
    loop
        if c3.Valor>0 and c3.Cue_Codigo is not null then
          begin
              INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 0,
                                                                3,--tipo_cue_codigo,
                                                                c3.cue_codigo,
                                                                Lv_ComConcepto,
                                                                c3.Com_Cre_Deb,
                                                                0, -- com_compromiso,
                                                                0, -- com_deven_ga,
                                                                0, -- com_deven_in,
                                                                Ln_NumLinea,
                                                                Pn_CodigoEmpresa,
                                                                0,
                                                                1,--ActividadFinanciera,
                                                                0,
                                                                Pn_TipoRol,  -- ojo aqui va codigo rubro
                                                                Ln_Moneda,
                                                                0,
                                                                1,--TipoCliente,
                                                                Ln_PerCodigo,
                                                                Ln_Secuencia,
                                                                c3.valor, 
                                                                SYSDATE,
                                                                c3.Codigo_Sucursal,
                                                                'N');
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            
    
    for c4 in ( select cue_codigo,sum(com_valor) valor,'C' Com_Cre_Deb, 0 codigo_sucursal 
                from Capta_Det_Contabiliza_Diaria
                where trunc(com_fecha)=trunc(sysdate)
                and codigo_transaccion=0
                and codigo_sucursal=0
                and com_cre_deb='D'
                and trim(cue_codigo) = '25030505'
                and codigo_rubro=Pn_TipoRol--esto es para identificar el rol
                and codigo_empresa=Pn_codigoEmpresa
                group by cue_codigo
                order by cue_codigo)
    loop
        if c4.Valor>0 and c4.Cue_Codigo is not null then
          begin
              INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 0,
                                                                3,--tipo_cue_codigo,
                                                                c4.cue_codigo,
                                                                Lv_ComConcepto,
                                                                c4.Com_Cre_Deb,
                                                                0, -- com_compromiso,
                                                                0, -- com_deven_ga,
                                                                0, -- com_deven_in,
                                                                Ln_NumLinea,
                                                                Pn_CodigoEmpresa,
                                                                0,
                                                                1,--ActividadFinanciera,
                                                                0,
                                                                Pn_TipoRol,  -- ojo aqui va codigo rubro
                                                                Ln_Moneda,
                                                                0,
                                                                1,--TipoCliente,
                                                                Ln_PerCodigo,
                                                                Ln_Secuencia,
                                                                c4.valor, 
                                                                SYSDATE,
                                                                c4.Codigo_Sucursal,
                                                                'N');
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    for c5 in ( select cue_codigo,sum(com_valor) valor,'C' Com_Cre_Deb, 0 codigo_sucursal 
                from Capta_Det_Contabiliza_Diaria
                where trunc(com_fecha)=trunc(sysdate)
                and codigo_transaccion=0
                and com_cre_deb='D'
                and substr(trim(cue_codigo),1,6) between '250306' and '250395'
                and codigo_rubro=Pn_TipoRol--esto es para identificar el rol
                and codigo_empresa=Pn_codigoEmpresa
                group by cue_codigo
                order by cue_codigo)
    loop
        if c5.Valor>0 and c5.Cue_Codigo is not null then
          begin
              INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 0,
                                                                3,--tipo_cue_codigo,
                                                                c5.cue_codigo,
                                                                Lv_ComConcepto,
                                                                c5.Com_Cre_Deb,
                                                                0, -- com_compromiso,
                                                                0, -- com_deven_ga,
                                                                0, -- com_deven_in,
                                                                Ln_NumLinea,
                                                                Pn_CodigoEmpresa,
                                                                0,
                                                                1,--ActividadFinanciera,
                                                                0,
                                                                Pn_TipoRol,  -- ojo aqui va codigo rubro
                                                                Ln_Moneda,
                                                                0,
                                                                1,--TipoCliente,
                                                                Ln_PerCodigo,
                                                                Ln_Secuencia,
                                                                c5.valor, 
                                                                SYSDATE,
                                                                c5.Codigo_Sucursal,
                                                                'N');
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            
    
  END P_CONTA_ROL_DISTRIBUCION_res;
  
  --=============================================================================== 
  
  PROCEDURE P_CALCULO_LIQUIDACION(Pn_codigo_Empresa           in number, 
                                  Pn_codigo_empleado          in number, 
                                  Pn_Tipo_Liquidacion         in number, 
                                  C_CalculoLiquidacion        out ref_cursor)
  IS
    Ln_RemuneracionMensual number(16,2):=0;
    Ln_DecimoTercerSueldo number(16,2):=0;
    Ln_PagadoTercerSueldo number(16,2):=0;
    Ln_DecimoCuartoSueldo number(16,2):=0;
    Ln_SueldoUnificado number(16,2):=0;
    Ln_VacacionesNoGozadas number(16,2):=0;
    Ln_OtrosIngresos number(16,2):=0;
    Ln_Descuentos number(16,2):=0;
    Ln_Bonificacion number(16,2):=0;
    Ln_ValorDespidoIntempestivo number(16,2):=0;
    Ln_anio_Anterior number:= EXTRACT(YEAR FROM sysdate)-1;
    Ln_anio_Actual number:= EXTRACT(YEAR FROM sysdate);
    Ld_DecTerSueIni date:= to_date('01/10/'||Ln_anio_Anterior,'dd/mm/yyyy');
    Ld_DecTerSueDFin date:= to_date('30/11/'||Ln_anio_Actual,'dd/mm/yyyy');
    Ld_DecCuaSueIni date:= to_date('01/08/'||Ln_anio_Anterior,'dd/mm/yyyy');
    Ld_DecCuaSueDFin date:= to_date('31/07/'||Ln_anio_Actual,'dd/mm/yyyy');
    Ln_NumDiasTrab number:=0;
    Ln_TotalVacacionesDisponibles number:=0;
    Ln_TiempoTrabajo number(16,2):=0;
    Ln_PorcBonif number(16,2):=0;
  BEGIN

    Ln_RemuneracionMensual:=0;
    Ln_DecimoTercerSueldo:=0;
    Ln_PagadoTercerSueldo:=0;
    Ln_DecimoCuartoSueldo:=0;
    Ln_SueldoUnificado:=0;
    Ln_VacacionesNoGozadas:=0;
    Ln_OtrosIngresos:=0;
    Ln_Descuentos:=0;
    Ln_Bonificacion:=0;
    Ln_ValorDespidoIntempestivo:=0;
    

    --==============================
    --PERIODO DE PRUEBA
    --==============================
    if Pn_Tipo_Liquidacion=1 then  
      
      select nvl(sum(sueldo),0) into Ln_SueldoUnificado 
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      --Decimo Tercero
      select nvl(sum(valor),0) into Ln_PagadoTercerSueldo 
      from Nom_Rol_Calculado
      where rub_codigo=29
      and fecha_rol Between Ld_DecTerSueIni and Ld_DecTerSueDFin
      and codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      if Ln_PagadoTercerSueldo>0 then
        Ln_DecimoTercerSueldo:=round(Ln_PagadoTercerSueldo/12,2);
      end if;  

      --Decimo Cuarto
      if trunc(sysdate)<Ld_DecCuaSueDFin then
        select trunc(sysdate)-Ld_DecCuaSueIni
         into Ln_NumDiasTrab
        from dual;
      else
        Ln_NumDiasTrab:=364;
      end if;
      
      if Ln_SueldoUnificado>0 then
         Ln_DecimoCuartoSueldo:=round((Ln_SueldoUnificado/360)*Ln_NumDiasTrab,2);
      end if;

      --Vacaciones NO gozadas
      select nvl(sum(total_dias_disponibles),0) into Ln_TotalVacacionesDisponibles
      from nom_control_vacaciones
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      if Ln_TotalVacacionesDisponibles>0 then
        Ln_VacacionesNoGozadas:=((Ln_SueldoUnificado*12)/360)*Ln_TotalVacacionesDisponibles;
      end if;
    
    end if; 
    
     
    --==============================
    --DESHAUCIO
    --==============================
    if Pn_Tipo_Liquidacion=2 then  
      select nvl(sum(sueldo),0) into Ln_SueldoUnificado 
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      select round((trunc(sysdate)-trunc(fecha_ingreso))/360,2) into Ln_TiempoTrabajo 
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      --Decimo Tercero
      select nvl(sum(valor),0) into Ln_PagadoTercerSueldo 
      from Nom_Rol_Calculado
      where rub_codigo=29
      and fecha_rol Between Ld_DecTerSueIni and Ld_DecTerSueDFin
      and codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      if Ln_PagadoTercerSueldo>0 then
        Ln_DecimoTercerSueldo:=round(Ln_PagadoTercerSueldo/12,2);
      end if;  

      --Decimo Cuarto
      if trunc(sysdate)<Ld_DecCuaSueDFin then
        select trunc(sysdate)-Ld_DecCuaSueIni
         into Ln_NumDiasTrab
        from dual;
      else
        Ln_NumDiasTrab:=364;
      end if;
      
      if Ln_SueldoUnificado>0 then
         Ln_DecimoCuartoSueldo:=round((Ln_SueldoUnificado/360)*Ln_NumDiasTrab,2);
      end if;

      --Vacaciones NO gozadas
      select nvl(sum(total_dias_disponibles),0) into Ln_TotalVacacionesDisponibles
      from nom_control_vacaciones
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      if Ln_TotalVacacionesDisponibles>0 then
        Ln_VacacionesNoGozadas:=((Ln_SueldoUnificado*12)/360)*Ln_TotalVacacionesDisponibles;
      end if;

      --Bonificacion
      if Ln_TiempoTrabajo>1 then--MAYOR A 1 ANIO
        Ln_PorcBonif:=(Ln_SueldoUnificado*25)/100;
        Ln_Bonificacion:=round(Ln_PorcBonif*round(Ln_TiempoTrabajo,0),2);
      end if;

    end if; 

    --==============================
    --DESPIDO INTEMPESTIVO
    --==============================
    if Pn_Tipo_Liquidacion=3 then  
      select nvl(sum(sueldo),0) into Ln_SueldoUnificado 
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      --Decimo Tercero
      select nvl(sum(valor),0) into Ln_PagadoTercerSueldo 
      from Nom_Rol_Calculado
      where rub_codigo=29
      and fecha_rol Between Ld_DecTerSueIni and Ld_DecTerSueDFin
      and codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      if Ln_PagadoTercerSueldo>0 then
        Ln_DecimoTercerSueldo:=round(Ln_PagadoTercerSueldo/12,2);
      end if;  

      --Decimo Cuarto
      if trunc(sysdate)<Ld_DecCuaSueDFin then
        select trunc(sysdate)-Ld_DecCuaSueIni
         into Ln_NumDiasTrab
        from dual;
      else
        Ln_NumDiasTrab:=364;
      end if;
      
      if Ln_SueldoUnificado>0 then
         Ln_DecimoCuartoSueldo:=round((Ln_SueldoUnificado/360)*Ln_NumDiasTrab,2);
      end if;

      --Vacaciones NO gozadas
      select nvl(sum(total_dias_disponibles),0) into Ln_TotalVacacionesDisponibles
      from nom_control_vacaciones
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      if Ln_TotalVacacionesDisponibles>0 then
        Ln_VacacionesNoGozadas:=((Ln_SueldoUnificado*12)/360)*Ln_TotalVacacionesDisponibles;
      end if;

      --Bonificacion
      if Ln_TiempoTrabajo>1 then--MAYOR A 1 ANIO
        Ln_PorcBonif:=(Ln_SueldoUnificado*25)/100;
        Ln_Bonificacion:=round(Ln_PorcBonif*round(Ln_TiempoTrabajo,0),2);
      end if;


    end if; 

    --==============================
    --VISTO BUENO
    --==============================
    if Pn_Tipo_Liquidacion=4 then  
      select nvl(sum(sueldo),0) into Ln_SueldoUnificado 
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      --Decimo Tercero
      select nvl(sum(valor),0) into Ln_PagadoTercerSueldo 
      from Nom_Rol_Calculado
      where rub_codigo=29
      and fecha_rol Between Ld_DecTerSueIni and Ld_DecTerSueDFin
      and codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      if Ln_PagadoTercerSueldo>0 then
        Ln_DecimoTercerSueldo:=round(Ln_PagadoTercerSueldo/12,2);
      end if;  

      --Decimo Cuarto
      if trunc(sysdate)<Ld_DecCuaSueDFin then
        select trunc(sysdate)-Ld_DecCuaSueIni
         into Ln_NumDiasTrab
        from dual;
      else
        Ln_NumDiasTrab:=364;
      end if;
      
      if Ln_SueldoUnificado>0 then
         Ln_DecimoCuartoSueldo:=round((Ln_SueldoUnificado/360)*Ln_NumDiasTrab,2);
      end if;

      --Vacaciones NO gozadas
      select nvl(sum(total_dias_disponibles),0) into Ln_TotalVacacionesDisponibles
      from nom_control_vacaciones
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=Pn_codigo_Empresa;
      
      if Ln_TotalVacacionesDisponibles>0 then
        Ln_VacacionesNoGozadas:=((Ln_SueldoUnificado*12)/360)*Ln_TotalVacacionesDisponibles;
      end if;
    end if; 

    open C_CalculoLiquidacion for
      select Ln_RemuneracionMensual Remuneracion_Mensual,Ln_DecimoTercerSueldo Decimo_Tercer_Sueldo,Ln_DecimoCuartoSueldo Decimo_Cuarto_Sueldo,
             Ln_VacacionesNoGozadas Vacaciones_No_Gozadas,Ln_OtrosIngresos Otros_Ingresos,Ln_Descuentos Descuentos,
             Ln_Bonificacion Bonificacion,Ln_ValorDespidoIntempestivo Valor_Despido_Intempestivo
      from dual;
  END P_CALCULO_LIQUIDACION;
  
  --=============================================================================== 
  
  PROCEDURE P_GRABA_LIQUIDACION(Pn_codigo_Empresa           in number, 
                                Pn_Codigo_Usuario           in number,
                                Pn_codigo_Liquidacion       in out number,
                                Pn_codigo_empleado          in number, 
                                Pn_Tipo_Liquidacion         in number, 
                                Pn_RemuneracionMensual      in number, 
                                Pn_DecimoTercerSueldo       in number, 
                                Pn_DecimoCuartoSueldo       in number, 
                                Pn_VacacionesNoGozadas      in number, 
                                Pn_OtrosIngresos            in number, 
                                Pn_Descuentos               in number, 
                                Pn_Bonificacion             in number, 
                                Pn_ValorDespidoIntempestivo in number, 
                                Pd_fecha_Liquidacion        in date,
                                Pv_Observaciones            in varchar2,
                                Pv_Accion                   in varchar2,
                                pv_error                    out varchar2)
  IS
      Ln_Existe     number(4):= 0;
      Ln_Secuencia  number:= 0;
  BEGIN
    If PV_ACCION = 'GRABAR' then
        Select NVL(count(*), 0)
        Into Ln_Existe
        From NOM_LIQUIDACION_EMPLEADOS
        Where codigo_empleado = Pn_codigo_empleado
        and codigo_liquidacion = Pn_codigo_Liquidacion
        and codigo_empresa = Pn_codigo_Empresa;
              
        If Ln_Existe>0 then --MODIFICA
          null;
        END if; 
              
        If LN_EXISTE = 0 then ---Nuevo
          select NVL(MAX(codigo_liquidacion), 0) + 1
          into Ln_Secuencia
          from NOM_LIQUIDACION_EMPLEADOS;

          insert into nom_liquidacion_empleados
          values (Pn_codigo_empresa, 
                  Pn_codigo_usuario, 
                  Pn_codigo_liquidacion, 
                  Pn_codigo_empleado, 
                  Pn_tipo_liquidacion, 
                  Pn_remuneracionMensual, 
                  Pn_decimoTercerSueldo, 
                  Pn_decimoCuartoSueldo, 
                  Pn_vacacionesNoGozadas, 
                  Pn_otrosIngresos, 
                  Pn_descuentos, 
                  Pn_bonificacion, 
                  Pn_valorDespidoIntempestivo, 
                  Pd_fecha_Liquidacion, 
                  Pv_Observaciones);

        END If;
    End if;
            
    If PV_ACCION = 'ELIMINAR' then
       delete from NOM_LIQUIDACION_EMPLEADOS 
       where codigo_Liquidacion = Pn_codigo_Liquidacion
       and codigo_empresa = pn_codigo_empresa;
    END IF;

  EXCEPTION WHEN others THEN
    pv_error:='PROCEDIMIENTO : P_GRABA_LIQUIDACION <br> Error al guardar la Informacion' || sqlerrm;
  END P_GRABA_LIQUIDACION;
  
  --=============================================================================== 

  PROCEDURE P_LISTAR_PERIODOS(pn_codigo_empresa IN NUMBER,
                              C_LISTARPERIODOS out ref_cursor) 
  IS
  BEGIN
    OPEN C_LISTARPERIODOS FOR
         SELECT per_codigo
           FROM CON_PERIODOS
          WHERE codigo_empresa = Pn_Codigo_Empresa
          and codigo_sucursal=0
          and per_codigo>=2018
          order by per_codigo desc;
  END P_LISTAR_PERIODOS;
  
  --=============================================================================== 

  PROCEDURE P_CALCULO_UTILIDADES( Pn_codigo_Empresa in number, 
                                  Pn_Codigo_Usuario in number,
                                  pv_error          out varchar2)
  IS
  BEGIN
    NULL;
  EXCEPTION WHEN others THEN
    pv_error:='PROCEDIMIENTO : P_CALCULO_UTILIDADES <br> Error al guardar la Informacion' || sqlerrm;
  END P_CALCULO_UTILIDADES;
  
  --=============================================================================== 
  
  PROCEDURE P_ACREDITA_CUENTAS_CERTIFICADOS( Pn_CodigoEmpresa    in number,
                                             Pd_FechaRol         in date,
                                             Pn_TipoRol          in number,
                                             Pn_CodigoUsuario    in number,
                                             Pv_CodigoError      out varchar2)
  IS                               
    Ln_Secuencia          Number := 0;
    Lv_Nombres            Varchar2(100);
    Lv_Cedula             Varchar2(13);
    Lv_Direccion          Varchar2(200);
    Lv_Telefono           Varchar2(200);
    Ln_Sucursal           Number;
    Ln_Agencia            Number;
    Ln_Transaccion        Number;
    Lv_CodigoError        Varchar2(800);
    Ln_SucursalTrabaja    Number;
    Ln_codigo_socio       Number;
    LV_NUMERO_COMPROBANTE varchar2(30);
    PARTE_INICIAL         varchar2(30);
    LV_FUENTE             varchar2(300):='ROL PAGOS '|| Pd_FechaRol;
    LN_PERIODO            NUMBER:=to_CHAR(sysdate,'yyyy');
    FECHA_COMPROBANTES    date := sysdate;
    Ln_Cuen_numero_cuenta number:=0;
  BEGIN
    for rol in (SELECT codigo_empleado,valor FROM Nom_Rol_Calculado 
                where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                            where codigo_empresa=Pn_CodigoEmpresa)
                AND RUB_CODIGO=25
                --and codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                and trunc(fecha_rol)=Pd_FechaRol
                and valor>0
                )
    loop
             --SACA LOS DATOS DEL EMPLEADO
          begin
             SELECT MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES, NUMERO_IDENTIFICACION,
                    CALLE_PRIN||' '||NUMEROCASA||' '||CALLE_SECU,TELEFONO_CONV||' - '||TELEFONO_CEL1,
                    Codigo_Socio
             INTO   Lv_Nombres, Lv_Cedula, Lv_Direccion, Lv_Telefono,Ln_codigo_socio
             FROM   Nom_Empleados
             WHERE  codigo_empleado = rol.codigo_empleado
             AND    codigo_empresa  = Pn_CodigoEmpresa;
             Ln_Secuencia := Ln_Secuencia + 1;
          EXCEPTION WHEN NO_DATA_FOUND THEN
            Pv_CodigoError:='No encuentra datos del empleado '|| rol.codigo_Empleado;
            return;
          END;             
          
          begin
            SELECT cuen_numero_cuenta
            INTO Ln_Cuen_numero_cuenta
            FROM capta_cuentas_socios
            WHERE codigo_socio = Ln_Codigo_Socio
            and codigo_producto = 2 
            and codigo_estado not in (2)
            and codigo_empresa = 1;
          EXCEPTION WHEN NO_DATA_FOUND THEN
            Pv_CodigoError:='No encuentra cuenta de certificados del empleado Nro. '|| rol.codigo_Empleado;
            return;
          END;             

          BEGIN
             SELECT( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) ,( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
             INTO   Ln_Sucursal, Ln_Agencia
             FROM   VIMACOOP.pers_personas p
                    inner join VIMACOOP.Pers_Personas_Relacion_Institucion pri on pri.codigo_persona = p.codigo_persona
                          and pri.estado = 1 and pri.codigo_relacion = 1
             WHERE  p.codigo_persona   = Ln_codigo_socio;    
                       

          EXCEPTION WHEN NO_DATA_FOUND THEN
            Pv_CodigoError:='Atencion. Error en LA SUCURSAL A DONDE PERTENECE EL EMPLEADO '||rol.CODIGO_EMPLEADO||' '||sqlerrm;
            return;
          END;                    

          if rol.Valor>0 then
            PK_GENERA_MOVIMIENTOS.P_TRANSACCION ( Pn_CodigoEmpresa,
                                                  1,
                                                  1,
                                                  2,
                                                  1,
                                                  15,
                                                  Ln_Cuen_numero_cuenta,
                                                  Lv_Cedula,
                                                  2,
                                                  'rol '||rol.codigo_empleado,
                                                  rol.valor,
                                                  0,
                                                  'ACREDITACION CESANTIA ROL DE PAGOS DEL MES DE '||Pd_FechaRol,
                                                  Ln_Sucursal,
                                                  1,
                                                  'SERVER',
                                                  Pn_CodigoUsuario,
                                                  Ln_Sucursal,
                                                  null,
                                                  Ln_Transaccion,
                                                  Lv_CodigoError );   
            if Lv_CodigoError is not null then
              Pv_CodigoError:=Lv_CodigoError;
              rollback;   
              return;             
            end if;
          end if;  
    end loop;  
    commit;                  

  EXCEPTION WHEN others THEN
    Pv_CodigoError:='PROCEDIMIENTO : P_ACREDITA_CUENTAS_CERTIFICADOS <br> Error al guardar la Informacion' || sqlerrm;
  END P_ACREDITA_CUENTAS_CERTIFICADOS;
  
  --===============================================================================   

  PROCEDURE P_REPORTE_UTILIDADES(pn_codigo_empresa IN NUMBER,
                                 C_REPUTIL out ref_cursor) 
  IS
  BEGIN
    OPEN C_REPUTIL FOR
      select codigo_empleado, cedula, nombres_empleado, tipo, valor, identificacion_carga, nombres_carga, tipo_relacion_carga, valor_carga, fecha_nacimiento, fecha_matrimonio 
      from nom_valores_utilidades_anual
      where codigo_reporte = (select max(nvl(codigo_reporte,0)) from nom_valores_utilidades_anual)
      and codigo_empresa = pn_codigo_empresa;
  END P_REPORTE_UTILIDADES;
  
  --============================================
  --============================================

  PROCEDURE P_CONTABILIZA_ROL_PROVISION (Pn_CodigoEmpresa    in number,
                                         Pd_FechaRol         in date,
                                         Pn_TipoRol          in number,
                                         Pn_CodigoUsuario    in number,
                                         Pv_CodigoError      out varchar2)
  IS                               
    Ln_sum_rub_Tot  number(16,2):=0;
    Ln_TipoDoc number:=3;
    Lv_ComConcepto  varchar2(200):='Contabilizacion Rol de Provisiones'||Pd_FechaRol||'. TipoRol: '||Pn_TipoRol;
    Lv_ComEstado varchar2(1):= 'M';
    Lv_RubroOTrx varchar2(1):= 'R';
    Ln_PerCodigo number:=To_char(sysdate,'yyyy'); 
    Ln_CodigoRubro number:=2;
    Ln_Secuencia number:=0;
    Ln_Moneda number:=1;
    Ln_NumLinea number:=1;
    Lv_cue_codigo_Cred varchar2(10):='29080500';
    LV_NUMERO_COMPROBANTE        varchar2(30);
    PARTE_INICIAL                varchar2(30);
    LV_FUENTE                    varchar2(300):='ROL PAGOS '|| Pd_FechaRol;
    LN_PERIODO                   NUMBER:=to_CHAR(sysdate,'yyyy');
    FECHA_COMPROBANTES           date := sysdate;
    Ln_Codigo_sucursal number:=0;
  BEGIN
    select Secuencia3.Nextval into Ln_Secuencia from dual;
    
    for c in (select codigo_sucursal from Sifv_Sucursales 
              where codigo_empresa=Pn_CodigoEmpresa 
              and codigo_sucursal not in (0)
              order by codigo_sucursal)
            
    loop
        Ln_NumLinea:=1;
        Ln_sum_rub_Tot:=0;
        Pv_CodigoError := NULL;

        Ln_Codigo_sucursal:=c.codigo_sucursal;
        
        begin 
          select codigo_sucursal into Ln_Codigo_sucursal from sifv_ventanillas_sucursales
          where codigo_ventanilla=c.codigo_sucursal
          and codigo_empresa=1;
        exception when no_data_found then
          Ln_Codigo_sucursal:=c.codigo_sucursal;
        end;

        -- INICIA CONTABILIZACION POR SUCURSAL
        SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
        INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
        FROM CON_TIPODOCUMENTOS 
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=Ln_Codigo_sucursal 
        AND PER_CODIGO=LN_PERIODO
        and codigo_empresa=1;--Recupero el numero y la parte inicial
                                                    
        LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');--Armo el codigo
                      
        UPDATE CON_TIPODOCUMENTOS
        SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
        WHERE TIP_DOC_CODIGO=Ln_TipoDoc
        AND CODIGO_SUCURSAL=Ln_Codigo_sucursal 
        AND PER_CODIGO=LN_PERIODO
        and codigo_empresa=1;--s.codigo_empresa;--Actualizo la secuencia
                      
        begin
          INSERT INTO CON_CABECERA_COMPROBANTES VALUES( Ln_TipoDoc,
                                                        1,
                                                        LV_NUMERO_COMPROBANTE,
                                                        Lv_ComConcepto,
                                                        LV_FUENTE,
                                                        55,
                                                        55,
                                                        LV_FUENTE,
                                                        '.',
                                                        0,
                                                        '.',
                                                        '.',
                                                        '.',
                                                        '.', --com_nrotran
                                                        FECHA_COMPROBANTES,
                                                        'M',
                                                        LN_PERIODO,
                                                        1,
                                                        1,
                                                        Ln_Codigo_sucursal);
        exception when others then
           Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
           return;
        end;

        for conta in ( select * from (
                          SELECT rub_codigo,
                              sum(valor) valor,
                              (select rub_cuenta_contable from nom_rubros where rub_codigo=a.Rub_Codigo and codigo_empresa=Pn_CodigoEmpresa) cue_codigo,
                              'D' Deb_cre
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_sucursal_labora=c.codigo_sucursal
                                                    --and codigo_sucursal_labora<>0
                                                    and codigo_empresa=Pn_CodigoEmpresa)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          and codigo_empresa=Pn_CodigoEmpresa
                          --and codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                          and rub_codigo in (201,202,203)
                          group by rub_codigo
                       )
                       where valor>0 
                       and cue_codigo like ('45%')
                       and cue_codigo is not null
                       order by rub_codigo) 
        loop
            Ln_sum_rub_Tot:=Ln_sum_rub_Tot+conta.Valor;
            
            if conta.Valor>0 and conta.Cue_Codigo is not null then

              begin
                  INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                              1,
                                                              0,
                                                              3,
                                                              conta.cue_codigo,
                                                              Lv_ComConcepto,
                                                              conta.Deb_Cre, --deb_cre,
                                                              conta.valor,
                                                              0,
                                                              0,
                                                              0,
                                                              Ln_NumLinea,
                                                              LN_PERIODO,
                                                              1,
                                                              1,
                                                              Ln_Codigo_sucursal); 
                  Ln_NumLinea:=Ln_NumLinea+1;
              exception when others then
                 Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
                 return;
              end;
            end if;  
        end loop;            

        -- contabilizo el detalle de la cuenta de credito 
        begin
            INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                        1,
                                                        0,
                                                        3,
                                                        Lv_cue_codigo_Cred,
                                                        Lv_ComConcepto,
                                                        'C', --deb_cre,
                                                        Ln_sum_rub_Tot,
                                                        0,
                                                        0,
                                                        0,
                                                        Ln_NumLinea,
                                                        LN_PERIODO,
                                                        1,
                                                        1,
                                                        Ln_Codigo_sucursal); 
            Ln_NumLinea:=Ln_NumLinea+1;
        exception when others then
           Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
           return;
        end;
            
    end loop;            
    commit;
    
    PK_NOMINAS.P_CONTA_ROL_DIST_PROVISION ( Pn_CodigoEmpresa,
                                          Pd_FechaRol,
                                          Pn_TipoRol,
                                          Pn_CodigoUsuario,
                                          Pv_CodigoError);
    if Pv_CodigoError is not null then
       Pv_CodigoError := 'Atencion. Error al contabilizar la distribucion del rol '||sqlerrm;
       return;
    end if;
    
    
  END P_CONTABILIZA_ROL_PROVISION;
  
  --============================================
  --============================================
  
  PROCEDURE P_CONTA_ROL_DIST_PROVISION (Pn_CodigoEmpresa    in number,
                                        Pd_FechaRol         in date,
                                        Pn_TipoRol          in number,
                                        Pn_CodigoUsuario    in number,
                                        Pv_CodigoError      out varchar2)
  IS                               
    Ln_TipoDoc number:=3;
    Lv_ComConcepto  varchar2(200):='Contabilizacion Rol Distribuido de Provisiones '||Pd_FechaRol||'. TipoRol: '||Pn_TipoRol;
    Lv_ComEstado varchar2(1):= 'M';
    Lv_RubroOTrx varchar2(1):= 'R';
    Ln_PerCodigo number:=To_char(sysdate,'yyyy'); 
    Ln_CodigoRubro number:=2;
    Ln_Secuencia number:=0;
    Ln_Moneda number:=1;
    Ln_NumLinea number:=1;
    Ln_ValRub22 number(16,2):=0;
    LV_NUMERO_COMPROBANTE        varchar2(30);
    PARTE_INICIAL                varchar2(30);
    LV_FUENTE                    varchar2(300):='ROL PAGOS DISTRIBUCION PROV. '|| Pd_FechaRol;
    FECHA_COMPROBANTES           date := sysdate;
  BEGIN
    select Secuencia3.Nextval into Ln_Secuencia from dual;

    -- INICIA CONTABILIZACION POR SUCURSAL
    SELECT TO_CHAR(TIP_DOC_NUMERO),TIP_DOC_PARTE_INI
    INTO LV_NUMERO_COMPROBANTE,PARTE_INICIAL
    FROM CON_TIPODOCUMENTOS 
    WHERE TIP_DOC_CODIGO=Ln_TipoDoc
    AND CODIGO_SUCURSAL=0 
    AND PER_CODIGO=Ln_PerCodigo
    and codigo_empresa=1;--Recupero el numero y la parte inicial
                                                    
    LV_NUMERO_COMPROBANTE:=PARTE_INICIAL || LPAD(LV_NUMERO_COMPROBANTE,8,'0');--Armo el codigo
                      
    UPDATE CON_TIPODOCUMENTOS
    SET TIP_DOC_NUMERO = TIP_DOC_NUMERO + 1
    WHERE TIP_DOC_CODIGO=Ln_TipoDoc
    AND CODIGO_SUCURSAL=0
    AND PER_CODIGO=Ln_PerCodigo
    and codigo_empresa=1;--s.codigo_empresa;--Actualizo la secuencia
                      
    begin
      INSERT INTO CON_CABECERA_COMPROBANTES VALUES( Ln_TipoDoc,
                                                    1,
                                                    LV_NUMERO_COMPROBANTE,
                                                    Lv_ComConcepto,
                                                    LV_FUENTE,
                                                    55,
                                                    55,
                                                    LV_FUENTE,
                                                    '.',
                                                    0,
                                                    '.',
                                                    '.',
                                                    '.',
                                                    '.', --com_nrotran
                                                    FECHA_COMPROBANTES,
                                                    'M',
                                                    Ln_PerCodigo,
                                                    1,
                                                    1,
                                                    0);
    exception when others then
       Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
       return;
    end;
    
    for c1 in (select * from (
                          SELECT rub_codigo,
                              sum(valor) valor,
                              (select rub_cuenta_contable from nom_rubros where rub_codigo=a.Rub_Codigo and codigo_empresa=1) cue_codigo,
                              'D' Deb_cre, 0 codigo_sucursal
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_sucursal_labora=0
                                                    and  codigo_empresa=1)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          --and codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                          and codigo_empresa=Pn_CodigoEmpresa
                          and rub_codigo in (201,202,203)
                          group by rub_codigo
                       )
                       where valor>0 
                       and cue_codigo is not null
                       and cue_codigo in (select rub_cuenta_contable from Nom_Rubros where rub_tipo='I')
                       order by rub_codigo) 
    loop
        if c1.Valor>0 and c1.Cue_Codigo is not null then

          begin
              INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                          1,
                                                          0,
                                                          3,
                                                          c1.cue_codigo,
                                                          Lv_ComConcepto,
                                                          c1.Deb_Cre, --deb_cre,
                                                          c1.valor,
                                                          0,
                                                          0,
                                                          0,
                                                          Ln_NumLinea,
                                                          Ln_PerCodigo,
                                                          1,
                                                          1,
                                                          c1.Codigo_Sucursal); 
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    for c1_C in (select * from (
                          SELECT case when rub_codigo=201 then '25031005' else case when rub_codigo=202 then '25031006' else case when rub_codigo=203 then '25031506' end end end cue_codigo,
                              sum(valor) valor,
                              'C' DebCre,0 codigo_sucursal,rub_codigo
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_sucursal_labora=0
                                                    and  codigo_empresa=1)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          --and codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                          and codigo_empresa=Pn_CodigoEmpresa
                          and rub_codigo in (201,202,203)
                          group by rub_codigo
                       )
                       where valor>0 
                       and cue_codigo is not null
      ) 
    loop

/*    for c1_C in (select sum(valor) valor,max(Deb_cre)debcre,max(codigo_sucursal)codigo_sucursal,'25030505' cue_codigo from (
                          SELECT rub_codigo,
                              sum(valor) valor,
                              (select rub_cuenta_contable from nom_rubros where rub_codigo=a.Rub_Codigo and codigo_empresa=1) cue_codigo,
                              'C' Deb_cre, 0 codigo_sucursal
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_sucursal_labora=0
                                                    and  codigo_empresa=1)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          --and codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                          and codigo_empresa=Pn_CodigoEmpresa
                          and rub_codigo in (201,202,203)
                          group by rub_codigo
                       )
                       where valor>0 
                       and cue_codigo is not null
                       and cue_codigo in (select rub_cuenta_contable from Nom_Rubros where rub_tipo='I')
                       order by rub_codigo) 
    loop
*/
        if c1_C.Valor>0 then

          begin
              INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                          1,
                                                          0,
                                                          3,
                                                          c1_C.cue_codigo,
                                                          Lv_ComConcepto,
                                                          c1_C.DebCre, --deb_cre,
                                                          c1_C.valor,
                                                          0,
                                                          0,
                                                          0,
                                                          Ln_NumLinea,
                                                          Ln_PerCodigo,
                                                          1,
                                                          1,
                                                          c1_C.Codigo_Sucursal); 
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    for c2 in ( select '190805'||lpad(codigo_sucursal_labora,2,'0') cue_codigo,codigo_sucursal_labora,sum (valor) valor, 'D' com_cre_deb, 0 codigosucursal
                FROM Nom_Rol_Calculado a, Nom_Empleados b
                where a.codigo_empleado = b.codigo_empleado 
                and codigo_sucursal_labora not in (0)
                and tipo_rol=Pn_TipoRol
                and trunc(fecha_rol)=Pd_FechaRol
                and rub_codigo in (select rub_codigo from Nom_Rubros where rub_tipo='I')
                --and a.codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                and rub_codigo in (201,202,203)
                and a.codigo_empresa=Pn_CodigoEmpresa
                group by codigo_sucursal_labora
                order by codigo_sucursal_labora) 
    loop
        
        if c2.Valor>0 and c2.Cue_Codigo is not null then
          begin
              INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                          1,
                                                          0,
                                                          3,
                                                          c2.cue_codigo,
                                                          Lv_ComConcepto,
                                                          c2.com_cre_deb, --deb_cre,
                                                          c2.valor,
                                                          0,
                                                          0,
                                                          0,
                                                          Ln_NumLinea,
                                                          Ln_PerCodigo,
                                                          1,
                                                          1,
                                                          c2.CodigoSucursal); 
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    for c3 in ( select * from (
                                SELECT case when rub_codigo=201 then '25031005' else case when rub_codigo=202 then '25031006' else case when rub_codigo=203 then '25031506' end end end cuenta_codigo,
                                    sum(valor) valor,
                                    'C' Deb_cre,0 codigo_sucursal
                          FROM Nom_Rol_Calculado a
                          where codigo_empleado in (select codigo_empleado from Nom_Empleados 
                                                    where codigo_sucursal_labora<>0
                                                    and codigo_empresa=1)
                          and tipo_rol=Pn_TipoRol
                          and trunc(fecha_rol)=Pd_FechaRol
                          --and codigo_empleado not in (select codigo_empleado from Nom_Empleados where fecha_salida is not null)
                          and codigo_empresa=Pn_CodigoEmpresa
                          and rub_codigo in (201,202,203)
                          group by rub_codigo
                       )
                       where valor>0) 
    loop
        if c3.Valor>0 and c3.Cuenta_Codigo is not null then
          begin
              INSERT INTO CON_DETALLE_COMPROBANTES VALUES(LV_NUMERO_COMPROBANTE,
                                                          1,
                                                          0,
                                                          3,
                                                          c3.cuenta_codigo,
                                                          Lv_ComConcepto,
                                                          c3.Deb_Cre, --deb_cre,
                                                          c3.valor,
                                                          0,
                                                          0,
                                                          0,
                                                          Ln_NumLinea,
                                                          Ln_PerCodigo,
                                                          1,
                                                          1,
                                                          c3.Codigo_Sucursal); 
              Ln_NumLinea:=Ln_NumLinea+1;
          exception when others then
             Pv_CodigoError := 'Atencion. Error al contabilizar el rol '||sqlerrm;
             return;
          end;
        end if;  
    end loop;            

    
  END P_CONTA_ROL_DIST_PROVISION;

  --============================================
  --============================================
  
  FUNCTION F_FONDOS_CESANTIA (Pn_codigo_empleado in number) return number 
  is
    Ln_Sueldo   number(16,2):=0;
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrab number:=0;
    Ln_TotaldiasTrabCalc number:=0;
    Ln_ValorCesantia number(16,2):=0;
    Ln_Bonificaciones number(16,2):=0;
    Ld_fechaSalida date:=null;
    Result number;
  begin

    begin
      select sueldo,fecha_ingreso,fecha_salida
      into Ln_Sueldo,Ld_fechaIng,Ld_fechaSalida
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
      Ld_fechaIng:=null;  
      Ld_fechaSalida:=null;
    end;
    
    --bonificacion: estudios, responsabilidad, antiguedad
    select nvl(sum(valor),0) into Ln_Bonificaciones from nom_rubros_empleados
    where codigo_empleado=Pn_codigo_empleado
    and rub_codigo in (11,12,18)
    and trunc(fecha) between (select add_months(trunc(fecha_ultimo_rol,'MM'),1) from coopcrea.Nom_Tipos_De_Rol where tipo_rol=1 )
                             and (select add_months(trunc(fecha_ultimo_rol),1) from coopcrea.Nom_Tipos_De_Rol where tipo_rol=1 );

    Ln_Sueldo:=Ln_Sueldo+Ln_Bonificaciones;
    
    if Ld_fechaSalida is not null then
      select Ld_fechaSalida-Ld_fechaIng
      into Ln_TotaldiasTrab
      from dual;
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    else
      select (select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )-Ld_fechaIng
      into Ln_TotaldiasTrab
      from dual;    
    end if;
    
    /*
    --se realiza -6 porq es anio biciesto y ademas se calcula sobre 360 dias
    if EXTRACT(YEAR FROM SYSDATE)  in (2024,2028,2032) THEN -- Año bisiesto
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab-6;
    else
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab-5;
    end if;        
    */
    
    if (Ln_TotaldiasTrab-181)<=30 then
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-181;
    else
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-181;      
    end if;      
      
    if Ln_TotaldiasTrabCalc <= 30 then
      --Ln_ValorCesantia:=round(((Ln_Sueldo/1.05)*0.05)*(Ln_TotaldiasTrab-361),2);
      --Ln_ValorCesantia:=round((Ln_Sueldo/1.05)*0.05,2)*30;
      Ln_ValorCesantia:=round(((Ln_Sueldo/1.06)*0.06)/30*(Ln_TotaldiasTrabCalc),2);
    else
        Ln_ValorCesantia:=round((Ln_Sueldo/1.06)*0.06,2);
    end if;

    --calcula desde los 180 dias bajo rol
    if Ln_TotaldiasTrab <= 181 then
       Ln_ValorCesantia:=0;  
    end if;
    
  /*
    --quitar en marzo. Empleado Amparo Robles
    if Pn_codigo_empleado = 174 then
      Ln_ValorCesantia:=0;
    end if;  
*/
    
    --si es q tiene el empleado fecha de salida ya no tiene derecho a percibir fond. ces.
    if Ld_fechaSalida is not null then
      Ln_ValorCesantia:=0;
    end if ;  

    Result:=Ln_ValorCesantia;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_FONDOS_CESANTIA;

  --============================================
  --============================================
  
  FUNCTION F_FONDOS_CESANTIA_EGR (Pn_codigo_empleado in number) return number 
  is
    Ln_Sueldo   number(16,2):=0;
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrab number:=0;
    Ln_TotaldiasTrabCalc number:=0;
    Ln_ValorCesantia number(16,2):=0;
    Ln_Bonificaciones number(16,2):=0;
    Ld_fechaSalida date:=null;
    Result number;
  begin

    begin
      select sueldo,fecha_ingreso,fecha_salida
      into Ln_Sueldo,Ld_fechaIng,Ld_fechaSalida
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
      Ld_fechaIng:=null;  
      Ld_fechaSalida:=null;
    end;
    
    --bonificacion: estudios, responsabilidad, antiguedad
    select nvl(sum(valor),0) into Ln_Bonificaciones from nom_rubros_empleados
    where codigo_empleado=Pn_codigo_empleado
    and rub_codigo in (11,12,18)
    and trunc(fecha) between (select add_months(trunc(fecha_ultimo_rol,'MM'),1) from coopcrea.Nom_Tipos_De_Rol where tipo_rol=1 )
                             and (select add_months(trunc(fecha_ultimo_rol),1) from coopcrea.Nom_Tipos_De_Rol where tipo_rol=1 );    

    Ln_Sueldo:=Ln_Sueldo+Ln_Bonificaciones;

    if Ld_fechaSalida is not null then
      select Ld_fechaSalida-Ld_fechaIng
      into Ln_TotaldiasTrab
      from dual;
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    else
      select (select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )-Ld_fechaIng
      into Ln_TotaldiasTrab
      from dual;
    end if;
    
    if (Ln_TotaldiasTrab-181)<=30 then
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-181;
    else
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-181;      
    end if;      
      
    if Ln_TotaldiasTrabCalc <= 30 then
      --Ln_ValorCesantia:=round(((Ln_Sueldo/1.05)*0.05)*(Ln_TotaldiasTrab-361),2);
      --Ln_ValorCesantia:=round((Ln_Sueldo/1.05)*0.05,2)*30;
      Ln_ValorCesantia:=round(((Ln_Sueldo/1.06)*0.06)/30*(Ln_TotaldiasTrabCalc),2);
    else
        Ln_ValorCesantia:=round((Ln_Sueldo/1.06)*0.06,2);
    end if;

    --calcula desde los 180 dias bajo rol
    if Ln_TotaldiasTrab <=181 then
       Ln_ValorCesantia:=0;  
    end if;
    
    Ln_ValorCesantia:=round(Ln_ValorCesantia*2,2);
    
    /*
    --quitar en marzo. Empleado Amparo Robles
    if Pn_codigo_empleado = 174 then
      Ln_ValorCesantia:=0;
    end if;  
    */

    --si es q tiene el empleado fecha de salida ya no tiene derecho a percibir fond. ces.
    if Ld_fechaSalida is not null then
      Ln_ValorCesantia:=0;
    end if ;  
    
    Result:=Ln_ValorCesantia;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_FONDOS_CESANTIA_EGR;

  --============================================
  --============================================
  
  FUNCTION F_FONDOS_CESANTIA_res (Pn_codigo_empleado in number) return number 
  is
    Ln_Sueldo   number(16,2):=0;
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrab number:=0;
    Ln_TotaldiasTrabCalc number:=0;
    Ln_ValorCesantia number(16,2):=0;
    Ln_Bonificaciones number(16,2):=0;
    Ld_fechaSalida date:=null;
    Result number;
  begin

    begin
      select sueldo,fecha_ingreso,fecha_salida
      into Ln_Sueldo,Ld_fechaIng,Ld_fechaSalida
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
      Ld_fechaIng:=null;  
      Ld_fechaSalida:=null;
    end;
    
    --bonificacion: estudios, responsabilidad, antiguedad
    select nvl(sum(valor),0) into Ln_Bonificaciones from nom_rubros_empleados
    where codigo_empleado=Pn_codigo_empleado
    and rub_codigo in (11,12,18)
    and trunc(fecha) between (select add_months(trunc(fecha_ultimo_rol,'MM'),1) from coopcrea.Nom_Tipos_De_Rol where tipo_rol=1 )
                             and (select add_months(trunc(fecha_ultimo_rol),1) from coopcrea.Nom_Tipos_De_Rol where tipo_rol=1 );

    Ln_Sueldo:=Ln_Sueldo+Ln_Bonificaciones;
    
    if Ld_fechaSalida is not null then
      select Ld_fechaSalida-Ld_fechaIng
      into Ln_TotaldiasTrab
      from dual;
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    else
      select (select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )-Ld_fechaIng
      into Ln_TotaldiasTrab
      from dual;    
    end if;

    if (Ln_TotaldiasTrab-91)<=30 then
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-91;
    else
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-91;      
    end if;      
      
    if Ln_TotaldiasTrabCalc <= 30 then
      --Ln_ValorCesantia:=round(((Ln_Sueldo/1.05)*0.05)*(Ln_TotaldiasTrab-91),2);
      --Ln_ValorCesantia:=round((Ln_Sueldo/1.05)*0.05,2)*30;
      Ln_ValorCesantia:=round(((Ln_Sueldo/1.06)*0.06)/30*(Ln_TotaldiasTrabCalc),2);
    else
        Ln_ValorCesantia:=round((Ln_Sueldo/1.06)*0.06,2);
    end if;

    if Ln_TotaldiasTrab <= 91 then
       Ln_ValorCesantia:=0;  
    end if;
    
  /*
    --quitar en marzo. Empleado Amparo Robles
    if Pn_codigo_empleado = 174 then
      Ln_ValorCesantia:=0;
    end if;  
*/
    
    --si es q tiene el empleado fecha de salida ya no tiene derecho a percibir fond. ces.
    if Ld_fechaSalida is not null then
      Ln_ValorCesantia:=0;
    end if ;  

    Result:=Ln_ValorCesantia;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_FONDOS_CESANTIA_res;

  --============================================
  --============================================
  
  FUNCTION F_FONDOS_CESANTIA_EGR_res (Pn_codigo_empleado in number) return number 
  is
    Ln_Sueldo   number(16,2):=0;
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrab number:=0;
    Ln_TotaldiasTrabCalc number:=0;
    Ln_ValorCesantia number(16,2):=0;
    Ln_Bonificaciones number(16,2):=0;
    Ld_fechaSalida date:=null;
    Result number;
  begin

    begin
      select sueldo,fecha_ingreso,fecha_salida
      into Ln_Sueldo,Ld_fechaIng,Ld_fechaSalida
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
      Ld_fechaIng:=null;  
      Ld_fechaSalida:=null;
    end;
    
    --bonificacion: estudios, responsabilidad, antiguedad
    select nvl(sum(valor),0) into Ln_Bonificaciones from nom_rubros_empleados
    where codigo_empleado=Pn_codigo_empleado
    and rub_codigo in (11,12,18)
    and trunc(fecha) between (select add_months(trunc(fecha_ultimo_rol,'MM'),1) from coopcrea.Nom_Tipos_De_Rol where tipo_rol=1 )
                             and (select add_months(trunc(fecha_ultimo_rol),1) from coopcrea.Nom_Tipos_De_Rol where tipo_rol=1 );    

    Ln_Sueldo:=Ln_Sueldo+Ln_Bonificaciones;

    if Ld_fechaSalida is not null then
      select Ld_fechaSalida-Ld_fechaIng
      into Ln_TotaldiasTrab
      from dual;
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    else
      select (select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )-Ld_fechaIng
      into Ln_TotaldiasTrab
      from dual;
    end if;
    
    if (Ln_TotaldiasTrab-91)<=30 then
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-91;
    else
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-91;      
    end if;      
      
    if Ln_TotaldiasTrabCalc <= 30 then
      --Ln_ValorCesantia:=round(((Ln_Sueldo/1.05)*0.05)*(Ln_TotaldiasTrab-91),2);
      --Ln_ValorCesantia:=round((Ln_Sueldo/1.05)*0.05,2)*30;
      Ln_ValorCesantia:=round(((Ln_Sueldo/1.06)*0.06)/30*(Ln_TotaldiasTrabCalc),2);
    else
        Ln_ValorCesantia:=round((Ln_Sueldo/1.06)*0.06,2);
    end if;

    if Ln_TotaldiasTrab <= 91 then
       Ln_ValorCesantia:=0;  
    end if;
    
    Ln_ValorCesantia:=round(Ln_ValorCesantia*2,2);
    
    /*
    --quitar en marzo. Empleado Amparo Robles
    if Pn_codigo_empleado = 174 then
      Ln_ValorCesantia:=0;
    end if;  
    */

    --si es q tiene el empleado fecha de salida ya no tiene derecho a percibir fond. ces.
    if Ld_fechaSalida is not null then
      Ln_ValorCesantia:=0;
    end if ;  
    
    Result:=Ln_ValorCesantia;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_FONDOS_CESANTIA_EGR_res;

  --============================================
  --============================================
  
  FUNCTION F_SUELDO_EMPLEADO (Pn_codigo_empleado in number) return number 
  is
    Ln_Sueldo   number(16,2):=0;
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrab number:=0;
    Ln_ValorSueldo number(16,2):=0;
    Ln_ValorDiarioSueldo number(16,2):=0;
    Ld_fechaSalida date:=null;
    Ld_PrimerDiaRolCalcula date:=null;
    Ln_Bonificaciones number(16,2):=0;
    Result number;
  begin
    Ln_Sueldo:=0;
    Ln_Bonificaciones:=0;
    
    begin
      select sueldo,fecha_ingreso,fecha_salida
      into Ln_Sueldo,Ld_fechaIng,Ld_fechaSalida
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
      Ld_fechaIng:=null;  
      Ld_fechaSalida:=null;
    end;
    
    --bonificacion: estudios, responsabilidad, antiguedad
    --bonificacion: estudios, responsabilidad, antiguedad
    select nvl(sum(valor),0) into Ln_Bonificaciones from nom_rol_calculado
    where fecha_rol=(select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )
    and codigo_empleado=pn_codigo_empleado
    and rub_codigo in (11,12,18)
    and tipo_rol=1--pordefecto para q saque los valores
    and tipo_empleado=1
    and codigo_empresa=1;


    Ln_Sueldo:=Ln_Sueldo+Ln_Bonificaciones;

    --LOS DIAS DE CALCULOS SIEMPRE ES POR 30 DIAS

    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') from Nom_Tipos_De_Rol where tipo_rol=1)
    into Ld_PrimerDiaRolCalcula 
    from dual;

    if Ld_fechaSalida is not null then
      --solo cuando tienen fecha de salida
      if Ld_fechaIng > Ld_PrimerDiaRolCalcula then
        -- para los empleados que trabajan menos del mes y empiezan despues del primero y salen antes de terminar el mes
        select Ld_fechaSalida-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;
      else
        --empleados q trabajan desde el primero de cada mes o completo
        select Ld_fechaSalida-Ld_PrimerDiaRolCalcula
        into Ln_TotaldiasTrab
        from dual;
      end if;
                        
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    else
      select Ld_fechaIng-Ld_PrimerDiaRolCalcula
      into Ln_TotaldiasTrab
      from dual;
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=30-Ln_TotaldiasTrab;
    end if;
       
    if Ln_TotaldiasTrab < 30 then
      Ln_ValorDiarioSueldo:=0;
      Ln_ValorDiarioSueldo:=round(ln_sueldo/30,2);
      --Ln_TotaldiasTrab:=to_char(TRUNC(LAST_DAY(SYSDATE)),'dd')-to_char(to_date(Ld_fechaIng,'dd/mm/yyyy'),'dd');
      --Ln_TotaldiasTrab:=to_char(TRUNC(LAST_DAY(SYSDATE)),'dd')-to_char(to_date(Ld_PrimerDiaRolCalcula,'dd/mm/yyyy'),'dd');
      Ln_ValorSueldo:=round(Ln_TotaldiasTrab*Ln_ValorDiarioSueldo,2);
    else  
      Ln_ValorSueldo:=Ln_Sueldo;    
    end if;

    Result:=Ln_ValorSueldo;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_SUELDO_EMPLEADO;

  --============================================
  --============================================
  
  FUNCTION F_DIAS_TRABAJADOS (Pn_codigo_empleado in number,
                              Pd_FechaFinalRol in date) return number 
  IS
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrab number:=0;
    Result number;
  BEGIN
    begin
      select fecha_ingreso 
      into Ld_fechaIng
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ld_fechaIng:=null;  
    end;
    
    select TRUNC(Pd_FechaFinalRol)-trunc(Ld_fechaIng)
    into Ln_TotaldiasTrab
    from dual;
    
    if Ln_TotaldiasTrab < to_char(TRUNC(LAST_DAY(Pd_FechaFinalRol)),'dd') then
      Ln_TotaldiasTrab:=to_char(TRUNC(LAST_DAY(Pd_FechaFinalRol)),'dd')-to_char(to_date(Ld_fechaIng,'dd/mm/yyyy'),'dd');
    else  
      Ln_TotaldiasTrab:=to_char(TRUNC(LAST_DAY(Pd_FechaFinalRol)),'dd');
    end if;


    Result:=Ln_TotaldiasTrab;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  END F_DIAS_TRABAJADOS;

  --============================================
  --============================================
  
  FUNCTION F_FONDOS_RESERVA (Pn_codigo_empleado in number) return number 
  is
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrab number:=0;
    Ln_TotaldiasTrabCalc number:=0;
    Ln_ValorF_Reserva number(16,2):=0;
    Ln_Bonificaciones number(16,2):=0;
    Ld_fechaSalida date:=null;
    ln_valor_formula number(16,2):=0;
    Result number;
    Ln_dias_laborados_anterior number:=0;
  begin

    begin
      select fecha_ingreso,fecha_salida
      into Ld_fechaIng,Ld_fechaSalida
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ld_fechaIng:=null;  
      Ld_fechaSalida:=null;
    end;

    begin
      select nvl(valor,0)
      into ln_valor_formula
      from nom_rol_calculado
      where fecha_rol=(select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )
      and codigo_empleado=pn_codigo_empleado
      and rub_codigo=29
      and tipo_rol=1--pordefecto para q saque los valores
      and tipo_empleado=1
      and codigo_empresa=1;
    exception when no_data_found then
      ln_valor_formula:=0;
    end;
        
    if Ld_fechaSalida is not null then
      Ln_dias_laborados_anterior:=0;
      --considera del historial solo estado 'S' q corresponde a la salida del empleado
      for f in (select TRUNC(fecha_salida)-(fecha_ingreso) dias_trabajados
                from nom_historial_salida_entrada 
                where codigo_empleado=Pn_codigo_empleado
                and estado='S' --
                order by fecha_ingreso)
      loop
        Ln_dias_laborados_anterior:=Ln_dias_laborados_anterior+f.dias_trabajados;
      end loop;   

      if Ld_fechaSalida is null then      
        select Ld_fechaSalida-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;
      end if;  
      --para q considere todos los dias laborados
      --Ln_TotaldiasTrab:=Ln_dias_laborados_anterior+Ln_TotaldiasTrab+1;
    else
      Ln_dias_laborados_anterior:=0;
      --considera del historial solo estado 'S' q corresponde a la salida del empleado
      for f in (select TRUNC(fecha_salida)-(fecha_ingreso) dias_trabajados
                from nom_historial_salida_entrada 
                where codigo_empleado=Pn_codigo_empleado
                and estado='S' --
                order by fecha_ingreso)
      loop
        Ln_dias_laborados_anterior:=Ln_dias_laborados_anterior+f.dias_trabajados;
      end loop;   

      if Ld_fechaSalida is null then
        select (select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;    
      end if;  
    end if;
    
    Ln_TotaldiasTrab:=Ln_TotaldiasTrab+Ln_dias_laborados_anterior;

    if (Ln_TotaldiasTrab-360)<=30 then
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-360;
    else
      Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-360;      
    end if;      
      
    if Ln_TotaldiasTrabCalc <= 30 then
      --Ln_ValorCesantia:=round(((Ln_Sueldo/1.05)*0.05)*(Ln_TotaldiasTrab-91),2);
      --Ln_ValorCesantia:=round((Ln_Sueldo/1.05)*0.05,2)*30;
      Ln_ValorF_Reserva:=round(round(((ln_valor_formula/12)/30),2)*(Ln_TotaldiasTrabCalc),2);
    else
      Ln_ValorF_Reserva:=round(ln_valor_formula/12,2);
    end if;

    if Ln_TotaldiasTrab <= 360 then
       Ln_ValorF_Reserva:=0;  
    end if;
    
/*    if Pn_codigo_empleado=124 then
      Ln_ValorF_Reserva:=0;
    end if;  
*/
    Result:=Ln_ValorF_Reserva;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_FONDOS_RESERVA;

  --============================================
  --============================================
  
  FUNCTION F_RETRIBUCION_FONDO_CESANTIA (Pn_codigo_empleado in number) return number 
  is
    Result number;
    Ln_retribucion NUMBER(16,2):=0;
    Ln_Codigo_Socio number:=0;
    Ln_totalDiasMes number:=0;
    Ln_Cuen_numero_cuenta number:=null;
    Ln_TotaldiasTrab number:=0;
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrabCalc number:=0;
    Ln_Bonificaciones number(16,2):=0;
    Ld_fechaSalida date:=null;
  BEGIN
    if Pn_codigo_empleado not in (16,167,557) then
      begin
        select fecha_ingreso,fecha_salida,codigo_socio
        into Ld_fechaIng,Ld_fechaSalida,Ln_Codigo_Socio
        from Nom_Empleados
        where codigo_empleado=Pn_codigo_empleado
        and codigo_empresa=1;
      exception when no_data_found then
        Ld_fechaIng:=null;  
        Ld_fechaSalida:=null;
      end;

      SELECT EXTRACT(DAY FROM LAST_DAY((select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )))
      into Ln_totalDiasMes
      FROM dual;
      
      Ln_Cuen_numero_cuenta:=0;

      if Ld_fechaSalida is not null then
        /*
        select Ld_fechaSalida-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;
        */
        --para q considere todos los dias laborados
        select Ld_fechaSalida - trunc((select add_months(trunc(fecha_ultimo_rol),1) from coopcrea.Nom_Tipos_De_Rol where tipo_rol=1 ),'MM')
        into Ln_TotaldiasTrab
        from dual;    

        Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
      else
        select (select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;    
      end if;
      
      if (Ln_TotaldiasTrab-181)<=30 then
        Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-181;
      else
        Ln_TotaldiasTrabCalc:=Ln_TotaldiasTrab-181;      
      end if;      
        
      if Ln_TotaldiasTrabCalc <= 30 then
          SELECT cuen_numero_cuenta
          INTO Ln_Cuen_numero_cuenta
          FROM capta_cuentas_socios
          WHERE codigo_socio = Ln_Codigo_Socio
          and codigo_producto = 2 
          and codigo_estado not in (2)
          and codigo_empresa = 1;

          select nvl(round((sum(a.movi_total_efec) * (6.5/100)/360)* Ln_TotaldiasTrab,2),0) 
          INTO ln_retribucion
          from coopcrea.capta_transacciones_tn a
          where movi_fecha_transa>=to_date('30/04/2024','dd/mm/yyyy')--esta fecha es fija porq desde aqui esta las tranf de cesantia
          and codigo_producto=2
          and codigo_transaccion=2 
          and codigo_concepto in (14,15)
          and cuen_numero_cuenta=Ln_Cuen_numero_cuenta
          and (substr(movi_numero_comprob,1,15) in ('TRANSF CESANTIA')
          or substr(movi_numero_comprob,1,11) not in ('Rep.#: 1285','Rep.#: 1289'))
          and codigo_empresa=1;
      else
          SELECT cuen_numero_cuenta
          INTO Ln_Cuen_numero_cuenta
          FROM capta_cuentas_socios
          WHERE codigo_socio = Ln_Codigo_Socio
          and codigo_producto = 2 
          and codigo_estado not in (2)
          and codigo_empresa = 1;

          select nvl(round((sum(a.movi_total_efec) * (6.5/100)/360)* Ln_totalDiasMes,2),0) 
          INTO ln_retribucion
          from coopcrea.capta_transacciones_tn a
          where movi_fecha_transa>=to_date('30/04/2024','dd/mm/yyyy')--esta fecha es fija porq desde aqui esta las tranf de cesantia
          and codigo_producto=2
          and codigo_transaccion=2 
          and codigo_concepto in (14,15)
          and cuen_numero_cuenta=Ln_Cuen_numero_cuenta
          and (substr(movi_numero_comprob,1,15) in ('TRANSF CESANTIA')
          or substr(movi_numero_comprob,1,11) not in ('Rep.#: 1285','Rep.#: 1289'))
          --or substr(movi_numero_comprob,1,11) not in ('Rep.#: 1290',''))
          and codigo_empresa=1;
      end if;

      --calcula desde los 180 dias bajo rol
      if Ln_TotaldiasTrab <= 181 and Ld_fechaSalida is null then
         Ln_retribucion:=0;  
      end if;
      
      --si es q tiene el empleado fecha de salida ya no tiene derecho a percibir fond. ces.
      if Ld_fechaSalida is not null and Ln_totalDiasMes > 31 then
        Ln_retribucion:=0;
      end if ;  
    end if;
      
    --QUITAR
    --Ln_retribucion:=0;
    
    RETURN Ln_retribucion;
    return (Result);
  EXCEPTION WHEN NO_DATA_FOUND THEN
          RETURN 0; -- Si no se encuentra ningún certificado de aportación para el empleado, se devuelve 0.
  end F_RETRIBUCION_FONDO_CESANTIA;

  --============================================
  --============================================
    
  PROCEDURE P_DECLARACION_EMPLEADOS     ( Pn_codigo_Empresa  in number, 
                                          Pn_cedula_empleado in varchar2, 
                                          c_consulta         out ref_cursor,
                                          pv_error           out varchar)
                                          IS  
     lv_numero_id        varchar2(13);
    BEGIN 
    SELECT ne.numero_identificacion INTO lv_numero_id 
    FROM nom_empleados ne 
    WHERE ne.numero_identificacion = Pn_cedula_empleado 
    AND fecha_ingreso = (
        SELECT MAX(fecha_ingreso) 
        FROM nom_empleados 
        WHERE numero_identificacion = Pn_cedula_empleado
    ); 

    pv_error := ''; 

    OPEN c_consulta FOR 
    SELECT p.NUMERO_IDENTIFICACION AS mcli_numero_id,
        sti.DESCRIPCION AS codigo_identificacion,
        (CASE 
            WHEN p.CODIGO_TIPO_PERSONA = 1 THEN ppn.APELLIDO_PATERNO || ' ' || ppn.APELLIDO_MATERNO ||' '|| ppn.NOMBRES 
            ELSE ppnn.RAZON_SOCIAL 
        END) AS nombres_socio,
        vds.CODIGO_LUGAR_DIR AS mcli_lugar_dir,
        ppn.CODIGO_ESTADO_CIVIL,
        stec.DESCRIPCION AS estado_civil,
        ppn.CODIGO_NIVEL_INSTRUCCION AS codigo_instruccion,
        vds.NIVEL_ESTUDIOS AS descripcion_instruccion,
        (
            CASE 
                WHEN (
                    SELECT COUNT(*) 
                    FROM COOPCREA.nom_empleados 
                    WHERE codigo_socio = p.codigo_persona
                ) = 0 THEN (
                    SELECT vs.nombre_profesion 
                    FROM v_datos_socios vs 
                    WHERE vs.codigo_socio = p.codigo_persona
                ) 
                ELSE (
                    SELECT (
                        SELECT sp.nombre 
                        FROM VIMACOOP.Sifv_Profesiones sp 
                        WHERE sp.codigo_profesion = ne.codigo_profesion 
                    ) 
                    FROM COOPCREA.nom_empleados ne 
                    WHERE ne.codigo_socio = p.codigo_persona 
                    AND fecha_ingreso = (
                        SELECT MAX(fecha_ingreso) 
                        FROM nom_empleados 
                        WHERE codigo_socio = p.codigo_persona
                    )
                ) 
            END
        ) AS descripcion_profesion,
        (
            SELECT titulo 
            FROM nom_empl_estudios_superiores es 
            WHERE es.codigo_empleado = (
                SELECT codigo_empleado 
                FROM nom_empleados 
                WHERE codigo_socio = p.codigo_persona 
                AND fecha_ingreso = (
                    SELECT MAX(fecha_ingreso) 
                    FROM nom_empleados 
                    WHERE codigo_socio = p.codigo_persona
                )
            ) 
            AND es.id = (
                SELECT MAX(id) 
                FROM nom_empl_estudios_superiores 
                WHERE codigo_empleado = es.codigo_empleado
            )
        ) AS titulo,
        (
            SELECT codigo_cargo 
            FROM nom_empleados 
            WHERE codigo_socio = p.codigo_persona 
            AND fecha_ingreso = (
                SELECT MAX(fecha_ingreso) 
                FROM nom_empleados 
                WHERE codigo_socio = p.codigo_persona
            )
        ) AS codigo_cargo,
        (
            SELECT descripcion 
            FROM act_cargos 
            WHERE codigo_cargo = (
                SELECT codigo_cargo 
                FROM nom_empleados 
                WHERE codigo_socio = p.codigo_persona 
                AND fecha_ingreso = (
                    SELECT MAX(fecha_ingreso) 
                    FROM nom_empleados 
                    WHERE codigo_socio = p.codigo_persona
                )
            )
        ) AS descripcion_cargo,
        (
            SELECT fecha_ingreso 
            FROM nom_empleados 
            WHERE codigo_socio = p.codigo_persona 
            AND fecha_ingreso = (
                SELECT MAX(fecha_ingreso) 
                FROM nom_empleados 
                WHERE codigo_socio = p.codigo_persona
            )
        ) AS fecha_ingreso,
        vl.PAIS,
        vl.PROVINCIA,
        vl.CIUDAD,
        vl.PARROQUIA,
        vds.mcli_calle_prin AS mcli_calle_prin,
        vds.mcli_calle_secu AS mcli_calle_secu,
        vds.mcli_numerocasa AS mcli_numerocasa,
        (
            SELECT CASE WHEN COUNT(*) = 0 THEN 'N' ELSE 'S' END 
            FROM conf_usuarios_vincula_riesgos 
            WHERE codigo_socio = p.codigo_persona
        ) AS es_vinculado 
    FROM VIMACOOP.PERS_PERSONAS p 
    INNER JOIN VIMACOOP.SIFV_TIPOS_IDENTIFICACIONES sti 
        ON sti.CODIGO_TIPO_IDENTIFICACION = p.CODIGO_TIPO_IDENTIFICACION 
    LEFT JOIN VIMACOOP.PERS_PERSONAS_NATURALES ppn 
        ON ppn.CODIGO_PERSONA = p.CODIGO_PERSONA 
    LEFT JOIN VIMACOOP.PERS_PERSONAS_NO_NATURALES ppnn 
        ON ppnn.CODIGO_PERSONA = p.CODIGO_PERSONA 
    INNER JOIN V_DATOS_SOCIOS vds 
        ON vds.CODIGO_SOCIO = p.CODIGO_PERSONA 
    INNER JOIN VIMACOOP.SIFV_TIPOS_ESTADOS_CIVILES stec 
        ON stec.CODIGO_TIPO_ESTADO_CIVIL = ppn.CODIGO_ESTADO_CIVIL 
    INNER JOIN VIMACOOP.PERS_DIRECCIONES d 
        ON d.CODIGO_PERSONA = p.CODIGO_PERSONA 
        AND d.ESTADO = '1' 
    INNER JOIN VISTA_LUGARES vl 
        ON vl.CODIGO_PAIS = d.CODIGO_PAIS 
        AND vl.CODIGO_PROVINCIA = d.CODIGO_PROVINCIA 
        AND vl.CODIGO_CIUDAD = d.CODIGO_CIUDAD 
        AND vl.CODIGO_PARROQUIA = d.CODIGO_PARROQUIA 
    WHERE p.NUMERO_IDENTIFICACION = pn_cedula_empleado 
    ORDER BY d.PRINCIPAL DESC 
    FETCH NEXT 1 ROWS ONLY; 
EXCEPTION 
    WHEN others THEN 
        pv_error := 'PROCEDIMIENTO : P_LISTA_DECLARACION_EMPLEADOS <br> Error al Recuperar la Informacion' || SQLERRM; 
       
    END P_DECLARACION_EMPLEADOS;

  --=============================================================================== 
  PROCEDURE P_VERIFICA_ACTIVOS_BIENES_CTRL(pn_codigo_empleado   in number,
                                           c_datos              out ref_cursor,                                 
                                           pv_error             out varchar2)
  IS
  ln_activos_asignados           number:=0;
  ln_bienes_control_asignados    number:=0;
  ln_activos_pendientes          number:=0;
  ln_bienes_control              number:=0;
  lv_numero_identificacion       varchar2(13);
  ln_codigo_usuario              number:=0;
  BEGIN
    begin 
      select numero_identificacion
      into lv_numero_identificacion
      from NOM_EMPLEADOS
      where codigo_empleado = pn_codigo_empleado;
    exception when no_data_found then
      pv_error:='No existe la informacion del empleado. Verifique los datos.';
      return;
    end;
    
    begin
      select codigo_usuario
      into ln_codigo_usuario 
      from sifv_usuarios_sistema
      where usu_cedula = lv_numero_identificacion
      and estado = 'A';
    exception when no_data_found then
      pv_error:='No existe el codigo del usuario, es posible que no este actualizado la informacion del usuario.';
      return;
    end;  
    
    select count(*)--Verificamos los activos asignados al usuario
    into ln_activos_asignados
    from ACT_BIENES
    where usu_codigo = ln_codigo_usuario
    and bie_as = 'A'
    and estado_bien='A';
    
    select count(*)--Verificamos los Bienes de control asignados al usuario
    into ln_bienes_control_asignados
    from ACT_BIENES
    where usu_codigo = ln_codigo_usuario
    and bie_as = 'B'
    and estado_bien='A';

    select COUNT(*)--Verificamos los activos pendientes de recibir. 
    into ln_activos_pendientes
    from  ACT_ASIGNACION_BIENES ab
    where codigo_usuario_asignado=ln_codigo_usuario
    and estado='P'
    and tipo_proceso='A' --A = Asignacion de Activos B = Asignacion de Bienes de control
    order by ab.numero_solicitud,ab.id;

    select COUNT(*)--Verificamos los bienes de control pendientes de recibir. 
    into ln_bienes_control
    from  ACT_ASIGNACION_BIENES ab
    where codigo_usuario_asignado=ln_codigo_usuario
    and estado='P'
    and tipo_proceso='B' --A = Asignacion de Activos B = Asignacion de Bienes de control
    order by ab.numero_solicitud,ab.id;
  
    open c_datos for
      select ln_activos_asignados activos_asignados,ln_bienes_control_asignados bienes_control_asignados, 
             ln_activos_pendientes activos_pendientes, ln_bienes_control bienes_control
      from dual;
  EXCEPTION WHEN OTHERS THEN
     pv_error:='Error: al verificar la informacion de activos y bienes de control.' || sqlerrm;  
  END P_VERIFICA_ACTIVOS_BIENES_CTRL;

  --=============================================================================== 
    
  PROCEDURE P_LST_ENTRADA_SALIDA_EMP (pn_codigo_emplado number,
                                      c_consulta        out ref_cursor)
  AS    
  BEGIN
    OPEN c_consulta FOR 
      select fecha_ingreso,fecha_salida,motivo_salida from nom_historial_salida_entrada
      where codigo_empleado=pn_codigo_emplado
      order by mcli_fecha_hora_sis;
              
  END P_LST_ENTRADA_SALIDA_EMP;

  --=============================================================================== 

    Procedure P_ACTUALIZA_FECHA_SALIDA_EMP( pn_codigo_empleado       in number,
                                          pv_fecha_salida          in varchar,
                                          pv_motivo_salida         in varchar,
                                          pv_solicitud             in varchar,
                                          pn_codigo_usuario        in number,
                                          pn_codigo_sucursal       in number,
                                          pv_mensaje               out varchar,
                                          pv_error                 out varchar)
  AS
    ln_existe   number;
    Lv_Cod_depar varchar2(30):=null; 
    Ln_Cod_Cargo  number:=0; 
    Ln_num_linea number:=0;
    Ld_fecha_ingreso date:=null;
    Ld_fecha_Salida date:=null;
    Pd_fecha_ingreso_histo date:=null;
    ln_codigo_socio number:=0;
    lv_numero_identificacion varchar2(20):=null;
    ln_codigo_cargo number:=0;
  BEGIN
          
      IF pv_solicitud = 'ACTUALIZAR' THEN

        select dep_codigo,codigo_cargo,fecha_ingreso,fecha_salida  into Lv_Cod_depar,Ln_Cod_Cargo,Ld_fecha_ingreso,Ld_fecha_Salida 
        from nom_empleados
        where codigo_empleado=pn_codigo_empleado
        and codigo_empresa=1;

        select nvl(max(fecha_ingreso),to_date('01/01/1900','dd/mm/yyyy')) into Pd_fecha_ingreso_histo
        from nom_historial_salida_entrada
        where codigo_empleado=pn_codigo_empleado
        and trunc(fecha_ingreso)=trunc(Ld_fecha_ingreso)
        and codigo_empresa=1;
              
        select nvl(count(*),0)+1 into Ln_num_linea
        from nom_historial_salida_entrada
        where codigo_empleado=pn_codigo_empleado
        and codigo_empresa=1;

        if Ld_fecha_Salida is null then
          insert into nom_historial_salida_entrada
            (mcli_fecha_hora_sis, codigo_usuario, codigo_empresa, codigo_sucursal, codigo_agencia, codigo_empleado, fecha_ingreso, fecha_salida, motivo_salida, dep_codigo, codigo_cargo, num_linea,estado)
          values
            (sysdate, pn_codigo_usuario, 1, pn_codigo_sucursal, 1, pn_codigo_empleado, Ld_fecha_ingreso , to_date(pv_fecha_salida,'dd/mm/yyyy'), pv_motivo_salida, Lv_Cod_depar, Ln_Cod_Cargo, Ln_num_linea,'S');
        else
            pv_Error:= 'No puede ingresar la fecha de salida porque ya existe en el Historial..';
          --return;
        end if;                

        BEGIN
            UPDATE nom_empleados
            SET fecha_salida = to_date(pv_fecha_salida),
                motivo_salida = pv_motivo_salida
            WHERE codigo_empleado = pn_codigo_empleado;
            pv_mensaje := 'La Informacion se Actualizo Exitosamente...';
        EXCEPTION
        WHEN no_data_found THEN
          pv_error:='PROCEDIMIENTO : p_actualiza_fecha_salida_emp<br> Error al ACTUALIZAR la Informacion en la tabla --nom_empleados-- : ' || sqlerrm;
          RETURN;
        END;
        
        begin
          select ne.codigo_socio, numero_identificacion, codigo_cargo
          into  ln_codigo_socio, lv_numero_identificacion, ln_codigo_cargo 
          from nom_empleados ne
          where ne.codigo_empleado = Pn_Codigo_Empleado;
        exception when no_data_found then
          Pv_error:='PROCEDIMIENTO : P_MANT_MOV_PERSONAL_ENCARGO <br>' || sqlerrm;
          return;
        end;
          
        begin
          select count(*)
          into Ln_Existe
          from CONF_USUARIOS_VINCULA_RIESGOS
          where codigo_socio=ln_codigo_socio;
        exception when others then
          Ln_Existe:=0;
        end;  
        
        if Ln_Existe > 0 then  
          PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ('ELIMINAR',
                                                     pn_codigo_usuario,
                                                     ln_codigo_socio,--pn_codigo_socio,
                                                     lv_numero_identificacion,--Pv_numero_identificacion,
                                                     pn_codigo_usuario,
                                                     1,--empleado
                                                     'S',
                                                     0,
                                                     pv_error);
          if pv_error is not null then
            pv_error:= 'Error Vincula empleado ACT.SALIDA: ' || pv_error;
            return;
          end if;
        end if;

      ELSE
        BEGIN
              UPDATE nom_empleados
              SET fecha_salida = null,
                  motivo_salida = ''
              WHERE codigo_empleado = pn_codigo_empleado;
              pv_mensaje := 'La Informacion se Elimino Exitosamente...';
           EXCEPTION
            WHEN no_data_found THEN
              pv_error:='PROCEDIMIENTO : p_actualiza_fecha_salida_emp<br> Error al ELIMINAR la Informacion en la tabla --nom_empleados-- : ' || sqlerrm;
              RETURN;
           END;   

          insert into nom_historial_salida_entrada
            (mcli_fecha_hora_sis, codigo_usuario, codigo_empresa, codigo_sucursal, codigo_agencia, codigo_empleado, fecha_ingreso, fecha_salida, motivo_salida, dep_codigo, codigo_cargo, num_linea, estado)
          values
            (sysdate, pn_codigo_usuario, 1, pn_codigo_sucursal, 1, pn_codigo_empleado, null , null, pv_motivo_salida, Lv_Cod_depar, Ln_Cod_Cargo, Ln_num_linea,'E');
                 
      END IF;
                  
         
  EXCEPTION
  WHEN OTHERS THEN
    pv_error:='PROCEDIMIENTO : p_actualiza_fecha_salida_emp<br> Error general: ' || sqlerrm;
  END P_ACTUALIZA_FECHA_SALIDA_EMP;

 
  --=============================================================================== 
 
    PROCEDURE P_HORAS_LIBRES_CUMPLEANIOS(pv_mensaje out varchar,
                                        pv_error out varchar)   
    AS      
    ln_horas_base_id number;    
    BEGIN        
        for us in (select user_directorio_activo from        
                    "COOPCREA"."SIFV_USUARIOS_SISTEMA" where user_directorio_activo not in (select usuario from "COOPCREA"."T_PERM_HORAS_BASE" where estado='A') and        
                    user_directorio_activo not in ('Taxis','.','OK','z') and user_directorio_activo is not null)        
        loop  
            
            insert into "COOPCREA"."T_PERM_HORAS_BASE"( USUARIO, TIEMPO_TOTAL, FINICIO, USUARIO_CREACION, FDESDE, FHASTA, ESTADO, USUARIO_MODIFICACION)            
            values            
            (us.user_directorio_activo, 960, sysdate,'ADMIN',sysdate,to_date('31/12/2999'),'A','ADMIN'); 
            
            insert into "COOPCREA"."T_PERM_RECARGA"(ID_HORAS_BASE,USUARIO,TIEMPO,MOTIVO,USUARIO_CREACION,FDESDE,FHASTA,ESTADO,USUARIO_MODIFICACION) 
            values 
            ((select MAX(ID_HORAS_BASE) from "COOPCREA"."T_PERM_HORAS_BASE"),us.user_directorio_activo,960,'Horas iniciales de permiso','ADMIN',to_date('13/02/2023'),to_date('31/12/2999'),'A','ADMIN');
        end loop;        
        for us in (select user_directorio_activo,fecnaci from        
                    "COOPCREA"."SIFV_USUARIOS_SISTEMA" us, "COOPCREA"."NOM_EMPLEADOS" nm where        
                    nm.numero_identificacion=us.usu_cedula and to_char (fecnaci,'DD') = to_char (sysdate,'DD') and to_char (fecnaci,'MM') = to_char (sysdate,'MM') and
                    user_directorio_activo not in ('Taxis','.','OK','z') and user_directorio_activo is not null)        
        loop  
            update "COOPCREA"."T_PERM_HORAS_BASE" set tiempo_total=(tiempo_total+240) where id_horas_base=(select id_horas_base from "COOPCREA"."T_PERM_HORAS_BASE" 
            where usuario=us.user_directorio_activo);            
            insert into "COOPCREA"."T_PERM_RECARGA" ( ID_HORAS_BASE, TIEMPO, usuario, MOTIVO, USUARIO_CREACION, FDESDE, FHASTA, ESTADO, USUARIO_MODIFICACION)           
            values            
            ((select id_horas_base from "COOPCREA"."T_PERM_HORAS_BASE" where usuario=us.user_directorio_activo), 240,us.user_directorio_activo, 'CUMPLEANIOS 4 HORAS','ADMIN',sysdate,to_date('31/12/2999'),'A','ADMIN');       
        end loop;    
        EXCEPTION WHEN others THEN
          pv_error:='PROCEDIMIENTO : P_HORAS_LIBRES_CUMPLEANIOS ERROR '|| sqlerrm;    
    END P_HORAS_LIBRES_CUMPLEANIOS;
    
  --====================================================
  --====================================================
  PROCEDURE P_LISTA_TIPO_EST_SUP(C_TIP_EST_SUP     out ref_cursor,
                                 pv_error          out varchar2)
  IS
  BEGIN
    OPEN C_TIP_EST_SUP FOR
      select es.codigo_tipo_est_sup, es.descripcion_tipo_est
      from NOM_TIPOS_ESTUDIOS_SUPERIORES es
      where es.estado = 'A'
      order by es.orden;
  EXCEPTION WHEN others THEN
    pv_error:='Exception BD: TIPO EST SUPERIORES: ' || sqlerrm;
  END P_LISTA_TIPO_EST_SUP;

  --====================================================
  --====================================================
  PROCEDURE P_GUARDA_CAPACITACIONES(pv_accion                in varchar2,
                                    pn_id_capacitacion       in number,
                                    pn_codigo_empleado       in number,
                                    pv_institucion           in varchar2,
                                    pv_tema_capacitacion     in varchar2,
                                    pn_numero_horas          in number,
                                    pd_fecha_inicio          in date,
                                    pd_fecha_fin             in date,
                                    pv_observaciones         in varchar2,
                                    pn_num_registro          in number,
                                    pn_codigo_empresa        in number,
                                    pn_codigo_agencia        in number,
                                    pn_codigo_sucursal       in number,
                                    pn_codigo_usuario        in number,
                                    pv_nombre_maquina        in varchar2,
                                    pv_error                 out varchar2)
  IS
    ln_codigo_capacitacion    number:=0;
  BEGIN
    if pv_accion = 'GRABAR' then
      if pn_num_registro = 1 then
        delete from NOM_EMPL_CAPACITACIONES
        where codigo_empleado = pn_codigo_empleado;
      end if;
      
      insert into NOM_EMPL_CAPACITACIONES
      values( pn_id_capacitacion,
              pn_codigo_empleado,
              pv_institucion,--        VARCHAR2(100),
              pv_tema_capacitacion,--  VARCHAR2(200),
              pn_numero_horas,--       NUMBER,
              pd_fecha_inicio,--       DATE,
              pd_fecha_fin,--          DATE,
              pv_observaciones,--      VARCHAR2(500),
              pn_num_registro,--       NUMBER,
              sysdate,-- fecha_sistema      DATE,
              pn_codigo_empresa,--     NUMBER,
              pn_codigo_agencia,--     NUMBER(4),
              pn_codigo_sucursal,--    NUMBER(4),
              pn_codigo_usuario,--     NUMBER(5),
              pv_nombre_maquina --     VARCHAR2(200)
            );      
    end if;      
  EXCEPTION WHEN others THEN
    pv_error:='Exception BD: GUARDAR CAPACITACIONES: ' || sqlerrm;
  END P_GUARDA_CAPACITACIONES;

  --====================================================
  --====================================================
  PROCEDURE P_LISTA_CAPACITACIONES(pn_codigo_empleado   in number,
                                   C_CAPACITACIONES     out ref_cursor,
                                   pv_error             out varchar2)
  IS
  BEGIN
    OPEN C_CAPACITACIONES FOR
      select *
      from NOM_EMPL_CAPACITACIONES
      where codigo_empleado = pn_codigo_empleado
      order by num_registro;
  EXCEPTION WHEN others THEN
    pv_error:='Exception BD: LISTA CAPACITACIONES: ' || sqlerrm;
  END P_LISTA_CAPACITACIONES;

  --====================================================
  --====================================================
  Procedure P_ACTUALIZA_FECHA_FIN_ENCARGO (pn_codigo_empleado number,
                                           pn_empresa number,
                                           pd_fecha_fin_encargo date,
                                           pv_error out varchar)  
  
  IS
   Ln_Secuencia number:=0;
   Lv_Es_Vinculado     varchar2(1):=null;
   ln_codigo_socio     number:=0; 
   lv_numero_identificacion  varchar2(13):=null; 
   Ln_existe_Vinculado number:=0;
   ln_codigo_cargo     number:=0;
   lv_cargo_vigente    varchar2(1):='N';
   lv_proceso          varchar2(10):=null;
   lv_cargo_prin_vin   varchar2(1):=null;
   ln_Codigo_cargo_enc number:=0;
   ld_FecIni_enc       date:=null;
   ld_FecFin_enc       date:=null;
  BEGIN
    
        UPDATE nom_empl_mov_personal_encargos set fecha_fin_encargo = pd_fecha_fin_encargo
        where codigo_empleado = pn_codigo_empleado
        and secuencia=(select max(secuencia) from nom_empl_mov_personal_encargos where codigo_empleado = pn_codigo_empleado)
        and codigo_empresa = pn_empresa;
        
        begin
          select pe.codigo_cargo, pe.fecha_ini_encargo, pe.fecha_fin_encargo
          into ln_Codigo_cargo_enc, ld_FecIni_enc, ld_FecFin_enc
          from nom_empl_mov_personal_encargos pe
          where pe.codigo_empleado = pn_codigo_empleado
          and secuencia=(select max(secuencia) from nom_empl_mov_personal_encargos where codigo_empleado = pn_codigo_empleado);
        exception when no_data_found then
          Pv_error:='PROCEDIMIENTO : DATOS EMPL. P_ACTUALIZA_FECHA_FIN_ENCARGO <br>' || sqlerrm;
          return;
        end;

        begin 
          select cargo_vinculado 
          into Lv_Es_Vinculado
          from act_cargos
          where codigo_cargo=ln_Codigo_cargo_enc;
        exception when no_data_found then
          Pv_error:='PROCEDIMIENTO : 1 P_ACTUALIZA_FECHA_FIN_ENCARGO <br>' || sqlerrm;
          return;
        end;
        
        begin
          select ne.codigo_socio, numero_identificacion, codigo_cargo
          into  ln_codigo_socio, lv_numero_identificacion, ln_codigo_cargo 
          from nom_empleados ne
          where ne.codigo_empleado = Pn_Codigo_Empleado;
        exception when no_data_found then
          Pv_error:='PROCEDIMIENTO : 2 P_ACTUALIZA_FECHA_FIN_ENCARGO <br>' || sqlerrm;
          return;
        end;
        
        begin --Verificamos si el cargo pricipal es vinculado no eliminamos.
          select nvl(cargo_vinculado, 'N')
          into lv_cargo_prin_vin
          from act_cargos
          where codigo_cargo=ln_codigo_cargo;
        exception when no_data_found then
          Pv_error:='PROCEDIMIENTO : 3 P_ACTUALIZA_FECHA_FIN_ENCARGO <br>' || sqlerrm;
          return;
        end;
        
        begin
          SELECT count(*) 
          into Ln_existe_Vinculado  
          FROM CONF_USUARIOS_VINCULA_RIESGOS
          where codigo_socio=ln_codigo_socio;
        exception when no_data_found then
          Ln_existe_Vinculado:=0;
        end;
        
        if ld_FecIni_enc is not null and ld_FecFin_enc is not null then
          if trunc(ld_FecFin_enc) >= trunc(sysdate) then
            lv_cargo_vigente:='S';
          else
            lv_cargo_vigente:='N';
          end if;
        end if;
          
        if ld_FecIni_enc is not null and ld_FecFin_enc is null then
          lv_cargo_vigente:='S';
        end if;
                   
        if Lv_Es_Vinculado ='S' then
          if Ln_existe_Vinculado=0 and lv_cargo_vigente = 'S' then          
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( 'GRABAR',
                                                        3,
                                                        ln_codigo_socio,--pn_codigo_socio,
                                                        lv_numero_identificacion,--Pv_numero_identificacion,
                                                        3,
                                                        1,--empleado
                                                        'S',
                                                        0,
                                                        pv_error);
            if pv_error is not null then
              pv_error:= 'ACT.ENCARGO: 1 Error Vincula empleado: ' || pv_error;
            end if;
          end if;
          
          if Ln_existe_Vinculado > 0 and lv_cargo_vigente = 'N' and lv_cargo_prin_vin = 'N' then          
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( 'ELIMINAR',
                                                        3,
                                                        ln_codigo_socio,--pn_codigo_socio,
                                                        lv_numero_identificacion,--Pv_numero_identificacion,
                                                        3,
                                                        1,--empleado
                                                        'S',
                                                        0,
                                                        pv_error);
            if pv_error is not null then
              pv_error:= 'ACT.ENCARGO: 2 Error Vincula empleado: ' || pv_error;
            end if;
          end if;
        else
          if Ln_existe_Vinculado > 0 and lv_cargo_vigente = 'S' then
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( 'ELIMINAR',
                                                          3,
                                                          ln_codigo_socio,--pn_codigo_socio,
                                                          lv_numero_identificacion,--Pv_numero_identificacion,
                                                          3,
                                                          1,--empleado
                                                          'S',
                                                          0,
                                                          pv_error);
            if pv_error is not null then
              pv_error:= 'ACT.ENCARGO: 3 Error Vincula empleado elimina: ' || pv_error;
            end if;
          end if;
          
          if Ln_existe_Vinculado > 0 and lv_cargo_vigente = 'N' and lv_cargo_prin_vin = 'N'  then
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( 'ELIMINAR',
                                                          3,
                                                          ln_codigo_socio,--pn_codigo_socio,
                                                          lv_numero_identificacion,--Pv_numero_identificacion,
                                                          3,
                                                          1,--empleado
                                                          'S',
                                                          0,
                                                          pv_error);
            if pv_error is not null then
              pv_error:= 'ACT.ENCARGO: 4 Error Vincula empleado elimina: ' || pv_error;
            end if;
          end if;
          
          --===
          /*if lv_cargo_prin_vin = 'N' then
            PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI ( 'ELIMINAR',
                                                        pn_codigo_usuario,
                                                        ln_codigo_socio,--pn_codigo_socio,
                                                        lv_numero_identificacion,--Pv_numero_identificacion,
                                                        pn_codigo_usuario,
                                                        1,--empleado
                                                        'S',
                                                        0,
                                                        pv_error);
            if pv_error is not null then
              pv_error:= 'Error Vincula empleado elimina: ' || pv_error;
            end if;
          end if;*/
          --===
        end if;

                                               
  Exception when others then
      pv_error:= 'ERROR EN PROCEDIMIENTO: PRIN. P_ACTUALIZA_FECHA_FIN_ENCARGO<br>' || sqlerrm;
  end P_ACTUALIZA_FECHA_FIN_ENCARGO;
  
  FUNCTION F_BONIFICACION_EDUCACION (Pn_codigo_empleado in number) return number 
  is
    Ln_Sueldo   number(16,2):=0;
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrab number:=0;
    Ln_ValorBonifEduca number(16,2):=0;
    Ln_ValorDiarioSueldo number(16,2):=0;
    Ld_fechaSalida date:=null;
    Ld_PrimerDiaRolCalcula date:=null;
    Ln_Bonificacion number(16,2):=0;
    Result number;
    Ld_fechaRol date:=null;
  begin
    Ln_Bonificacion:=0;
    
    begin
      select BONIFICACION_EDUCACION_VALOR,fecha_ingreso,fecha_salida
      into Ln_Bonificacion,Ld_fechaIng,Ld_fechaSalida
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
      Ld_fechaIng:=null;  
      Ld_fechaSalida:=null;
    end;

    --LOS DIAS DE CALCULOS SIEMPRE ES POR 30 DIAS

    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') 
    from Nom_Tipos_De_Rol where tipo_rol=1)
    into Ld_PrimerDiaRolCalcula 
    from dual;

    select (select trunc(add_months(trunc(fecha_ultimo_rol),1)) 
    from Nom_Tipos_De_Rol where tipo_rol=1)
    into Ld_fechaRol 
    from dual;
    
    if Ld_fechaSalida is not null then
      --solo cuando tienen fecha de salida
      if Ld_fechaIng > Ld_PrimerDiaRolCalcula then
        -- para los empleados que trabajan menos del mes y empiezan despues del primero y salen antes de terminar el mes
        --select Ld_fechaRol-Ld_fechaIng
        select Ld_fechaSalida-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;
      else
        --empleados q trabajan desde el primero de cada mes o completo
        select Ld_fechaSalida-Ld_PrimerDiaRolCalcula
        into Ln_TotaldiasTrab
        from dual;
      end if;
                        
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    else
      if Ld_fechaIng > Ld_PrimerDiaRolCalcula then
        -- para los empleados que trabajan menos del mes y empiezan despues del primero y salen antes de terminar el mes
        select Ld_fechaRol-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;
      else
        --empleados q trabajan desde el primero de cada mes o completo
        select (Ld_fechaRol-Ld_PrimerDiaRolCalcula)
        into Ln_TotaldiasTrab
        from dual;
      end if;
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    end if;
       
    if Ln_TotaldiasTrab <= 30 then
      SELECT round(Ln_Bonificacion/(select EXTRACT(DAY FROM LAST_DAY(TO_DATE(Ld_fechaRol, 'DD-MM-YYYY'))) from dual) * Ln_TotaldiasTrab,2)
      into Ln_ValorBonifEduca
      FROM dual;
    else  
      SELECT round(Ln_Bonificacion/(select EXTRACT(DAY FROM LAST_DAY(TO_DATE(Ld_fechaRol, 'DD-MM-YYYY'))) from dual) * Ln_TotaldiasTrab,2)
      into Ln_ValorBonifEduca
      FROM dual;
    end if;

    Result:=Ln_ValorBonifEduca;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_BONIFICACION_EDUCACION;
  
  FUNCTION F_BONIFICACION_ANTIGUEDAD (Pn_codigo_empleado in number) return number 
  is
    Result number;
    Ln_anio_cumplido NUMBER; -- A o en el que se cumplen los 3 a os
    Ld_fecha_pago DATE; -- Fecha de inicio del pago de la bonificacion
    Ln_valor_base NUMBER := 30; -- Valor base de la bonificacion en d lares
    Ln_valor_adicional NUMBER := 10; -- Valor adicional por cada a o cumplido
    Ln_ValorAntiguedad NUMBER; -- Valor total del bonificacion a pagar
    Ld_fechaIng date:=null; -- Fecha de inicio para calcular los 3 a os
    Ld_fechaRolActual date:=null;
    Ln_anios number:=0;
    Ld_fechaSalida date:=null;
    Ld_PrimerDiaRolCalcula date:=null;
    Ln_TotaldiasTrab number:=0;
  begin
    select (select trunc(add_months(trunc(fecha_ultimo_rol),1)) 
    from Nom_Tipos_De_Rol where tipo_rol=1)
    into Ld_fechaRolActual 
    from dual;

    begin
      select fecha_ingreso,fecha_salida
      into Ld_fechaIng,Ld_fechaSalida
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ld_fechaIng:=null;  
    end;

    --Ld_fechaIng:=TO_DATE('20-01-2018', 'DD-MM-YYYY');

    -- Calcular el a o en el que se cumplen los 3 a os
    Ln_anio_cumplido := EXTRACT(YEAR FROM ADD_MONTHS(Ld_fechaIng, 36));
    
    -- Calcular la fecha de inicio del pago del bono
    Ld_fecha_pago := TO_DATE('01-01-' || (Ln_anio_cumplido + 1), 'DD-MM-YYYY');
    
    -- Verificar si la fecha actual es igual o posterior a la fecha de inicio del pago del bono
    IF Ld_fechaRolActual >= Ld_fecha_pago THEN
      Ln_anios := ROUND(MONTHS_BETWEEN(Ld_fechaRolActual, Ld_fechaIng) / 12);
      IF (Ln_anios-1)>=4 THEN
        --a partir del cuarto anio se suma $10 adicionales por cada anio
        -- Calcular el valor total del bono a pagar
        Ln_ValorAntiguedad := Ln_valor_base + (Ln_valor_adicional * (EXTRACT(YEAR FROM Ld_fechaRolActual) - (Ln_anio_cumplido+1)));
      else
        --cumple 3 anios se paga la base de $30          
        Ln_ValorAntiguedad := Ln_valor_base;
      end if;  
      --pv_mensaje:=('A partir de ' || TO_CHAR(Ld_fecha_pago, 'DD-MM-YYYY') || ', se pagar  el bono de $' || Ln_ValorAntiguedad || ' a las personas que cumplieron 3 a os desde noviembre ' || TO_CHAR(Ld_fechaIng, 'YYYY') || ' a noviembre ' || TO_CHAR(Ld_fechaIng + INTERVAL '3' YEAR, 'YYYY') || '.');
    ELSE
      Ln_ValorAntiguedad:=0;
    END IF;
    
    --fecha de salida
    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') from Nom_Tipos_De_Rol where tipo_rol=1)
    into Ld_PrimerDiaRolCalcula 
    from dual;

    if Ld_fechaSalida is not null then
      --solo cuando tienen fecha de salida
      if Ld_fechaIng > Ld_PrimerDiaRolCalcula then
        -- para los empleados que trabajan menos del mes y empiezan despues del primero y salen antes de terminar el mes
        select Ld_fechaSalida-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;
      else
        --empleados q trabajan desde el primero de cada mes o completo
        select Ld_fechaSalida-Ld_PrimerDiaRolCalcula
        into Ln_TotaldiasTrab
        from dual;
      end if;
                        
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    else
      select Ld_fechaIng-Ld_PrimerDiaRolCalcula
      into Ln_TotaldiasTrab
      from dual;
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=30-Ln_TotaldiasTrab;
    end if;
       
    if Ln_TotaldiasTrab < 31 then
      Ln_ValorAntiguedad:=round(((Ln_ValorAntiguedad/30)*Ln_TotaldiasTrab),2);
    end if;


    Result:=Ln_ValorAntiguedad;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_BONIFICACION_ANTIGUEDAD;
  
  
  
  FUNCTION F_BONIFICACION_RESPONSABILIDAD (Pn_codigo_empleado in number) return number 
  is
    Ln_Sueldo   number(16,2):=0;
    Ld_fechaIng date:=null;
    Ln_TotaldiasTrab number:=0;
    Ln_ValorBonifRespon number(16,2):=0;
    Ln_ValorDiarioSueldo number(16,2):=0;
    Ld_fechaSalida date:=null;
    Ld_PrimerDiaRolCalcula date:=null;
    Result number;
    Ld_fechaRol date:=null;
  begin
    Ln_ValorBonifRespon:=0;
    
    begin
      select BONIFICACION_RESPONSABILIDAD_VALOR,fecha_ingreso,fecha_salida
      into Ln_ValorBonifRespon,Ld_fechaIng,Ld_fechaSalida
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
      Ld_fechaIng:=null;  
      Ld_fechaSalida:=null;
    end;

    --LOS DIAS DE CALCULOS SIEMPRE ES POR 30 DIAS

    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') 
    from Nom_Tipos_De_Rol where tipo_rol=1)
    into Ld_PrimerDiaRolCalcula 
    from dual;

    select (select trunc(add_months(trunc(fecha_ultimo_rol),1)) 
    from Nom_Tipos_De_Rol where tipo_rol=1)
    into Ld_fechaRol 
    from dual;
    
    if Ld_fechaSalida is not null then
      --solo cuando tienen fecha de salida
      if Ld_fechaIng > Ld_PrimerDiaRolCalcula then
        -- para los empleados que trabajan menos del mes y empiezan despues del primero y salen antes de terminar el mes
        --select Ld_fechaRol-Ld_fechaIng
        select Ld_fechaSalida-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;
      else
        --empleados q trabajan desde el primero de cada mes o completo
        select Ld_fechaSalida-Ld_PrimerDiaRolCalcula
        into Ln_TotaldiasTrab
        from dual;
      end if;
                        
      --para q considere todos los dias laborados
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    else
      if Ld_fechaIng > Ld_PrimerDiaRolCalcula then
        -- para los empleados que trabajan menos del mes y empiezan despues del primero y salen antes de terminar el mes
        select Ld_fechaRol-Ld_fechaIng
        into Ln_TotaldiasTrab
        from dual;
      else
        --empleados q trabajan desde el primero de cada mes o completo
        select (Ld_fechaRol-Ld_PrimerDiaRolCalcula)
        into Ln_TotaldiasTrab
        from dual;
      end if;
      Ln_TotaldiasTrab:=Ln_TotaldiasTrab+1;
    end if;
       
    if Ln_TotaldiasTrab <= 30 then
      Ln_ValorBonifRespon:=round(((Ln_ValorBonifRespon/30)*Ln_TotaldiasTrab),2);
    end if;

    Result:=Ln_ValorBonifRespon;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_BONIFICACION_RESPONSABILIDAD;

  
  
  
  FUNCTION F_MOVIMIENTOS_ENCARGOS (Pn_codigo_empleado in number) return number 
  is
    Ld_FechaIniRol date:=null;
    Ld_FechafinRol date:=null;
    Result number;
    Ln_codigo_cargo number:=0;
    Ln_SueldoCargo number(16,2):=0;
    Ln_NumeroDiasEncargo number:=0;
    Ln_ValorEncargo number(16,2):=0;
    Ln_existe number:=0;
    Ln_fechaIniEncargo date:=null;
    Ln_Secuencia number:=0;
    Ln_sueldo_empleado_real number:=0;
    Ld_fecha_salida date:=null;
    Ld_PrimerDiaRolCalcula date:=null;
    Ln_TotaldiasTrab number:=0;
  begin

    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') 
            from Nom_Tipos_De_Rol where tipo_rol=1),
           (select trunc(add_months(trunc(fecha_ultimo_rol),1)) 
            from Nom_Tipos_De_Rol where tipo_rol=1)            
    into Ld_FechaIniRol,Ld_FechafinRol 
    from dual;

    select nvl(max(secuencia),0) 
    into Ln_Secuencia 
    from nom_empl_mov_personal_encargos 
    where codigo_empleado=Pn_codigo_empleado 
    and fecha_ini_encargo between Ld_FechaIniRol and Ld_FechafinRol;    
    
    if Ln_Secuencia = 0 then
      select nvl(max(secuencia),0) 
      into Ln_Secuencia 
      from nom_empl_mov_personal_encargos 
      where codigo_empleado=Pn_codigo_empleado 
      and trunc(fecha_ini_encargo) < Ld_FechaIniRol
      and trunc(fecha_fin_encargo) between Ld_FechaIniRol and Ld_FechafinRol;
    end if;  

    if Ln_Secuencia = 0 then
      select nvl(max(secuencia),0) 
      into Ln_Secuencia 
      from nom_empl_mov_personal_encargos 
      where codigo_empleado=Pn_codigo_empleado 
      and trunc(fecha_ini_encargo) < Ld_FechaIniRol
      and fecha_fin_encargo is null;
    end if;  

    if Ln_Secuencia = 0 then
      select nvl(max(secuencia),0)  
      into Ln_Secuencia 
      from nom_empl_mov_personal_encargos 
      where codigo_empleado=Pn_codigo_empleado 
      and trunc(fecha_ini_encargo) >= Ld_FechaIniRol
      and fecha_fin_encargo is null;
    end if;  

    if Ln_Secuencia = 0 then
      select nvl(max(secuencia),0) 
      into Ln_Secuencia 
      from nom_empl_mov_personal_encargos 
      where codigo_empleado=Pn_codigo_empleado 
      and trunc(fecha_fin_encargo) between Ld_FechaIniRol and Ld_FechafinRol;
    end if;  

    if Ln_Secuencia > 0 then
      begin
        select (select remuneracion from act_cargos where codigo_cargo=nom_empleados.codigo_cargo),fecha_salida 
        into Ln_sueldo_empleado_real, Ld_fecha_salida 
        from nom_empleados 
        where codigo_empleado=Pn_codigo_empleado
        and codigo_empresa=1;
      exception when others then
        Ln_sueldo_empleado_real:=0;
      end;
        
      for c in (select a.*, nvl((select nvl(remuneracion,0) from act_cargos where codigo_cargo=a.codigo_cargo),0) sueldo_cargo
                from nom_empl_mov_personal_encargos a
                where codigo_empleado=Pn_codigo_empleado 
                and secuencia=Ln_Secuencia)
      loop
          if c.fecha_ini_encargo<Ld_FechaIniRol and c.fecha_fin_encargo is null then
            Ln_NumeroDiasEncargo:=30;
          end if;
                   
          if c.fecha_ini_encargo<Ld_FechaIniRol and c.fecha_fin_encargo<=Ld_FechafinRol then
            Ln_NumeroDiasEncargo:=(c.fecha_fin_encargo-Ld_FechaIniRol)+1;
          end if;
                   
          if (c.fecha_ini_encargo between Ld_FechaIniRol and Ld_FechafinRol) and (c.fecha_fin_encargo between Ld_FechaIniRol and Ld_FechafinRol) then
            Ln_NumeroDiasEncargo:=(c.fecha_fin_encargo-c.fecha_ini_encargo)+1;
          end if;
                   
          if (c.fecha_ini_encargo between Ld_FechaIniRol and Ld_FechafinRol) and (c.fecha_fin_encargo > Ld_FechafinRol or c.fecha_fin_encargo is null) then
            Ln_NumeroDiasEncargo:=(Ld_FechafinRol-c.fecha_ini_encargo)+1;
          end if;
          
          Ln_TotaldiasTrab:=0;
          --valida la fecha de salida del empleado 
          if Ld_fecha_salida is not null then
            select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') from Nom_Tipos_De_Rol where tipo_rol=1)
            into Ld_PrimerDiaRolCalcula 
            from dual;
            --empleados q trabajan desde el primero de cada mes o completo
            select (Ld_fecha_Salida-Ld_PrimerDiaRolCalcula)+1
            into Ln_TotaldiasTrab
            from dual;                              

            Ln_ValorEncargo:=(round(((c.sueldo_cargo-nvl(Ln_sueldo_empleado_real,0))/30)*Ln_TotaldiasTrab,2));
          else 
            Ln_ValorEncargo:=(round(((c.sueldo_cargo-nvl(Ln_sueldo_empleado_real,0))/30)*Ln_NumeroDiasEncargo,2));
          end if;              

      end loop;
    else
      Ln_ValorEncargo:=0;
    end if;
        
    Result:=Ln_ValorEncargo;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_MOVIMIENTOS_ENCARGOS;

  
  
   FUNCTION F_HORAS_EXTRAS (Pn_codigo_empleado in number) return number 
  is
    Ln_NumeroHoras number(16,2):=0;
    Ln_ValorHoras number(16,2):=0;
    Ld_FechaIniRol date:=null;
    Ld_FechafinRol date:=null;
    Ln_Bonificaciones number(16,2):=0;
    Ln_Sueldo number(16,2):=0;
    Result number;
  begin
    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') 
            from Nom_Tipos_De_Rol where tipo_rol=1),
           (select trunc(add_months(trunc(fecha_ultimo_rol),1)) 
            from Nom_Tipos_De_Rol where tipo_rol=1)            
    into Ld_FechaIniRol,Ld_FechafinRol 
    from dual;

    select nvl(sum(numero_horas_extraordinaria),0) into Ln_NumeroHoras from nom_horas_extraor_suple
    where estado='A'
    and codigo_empleado=Pn_codigo_empleado
    and trunc(fecha_sistema_autoriza) between Ld_FechaIniRol and Ld_FechaFinRol
    and codigo_empresa=1;

    begin
      select (select remuneracion from act_cargos where codigo_cargo=nom_empleados.codigo_cargo)
      into Ln_Sueldo
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
    end;

    --bonificacion: estudios, responsabilidad, antiguedad
    select nvl(sum(valor),0) into Ln_Bonificaciones from nom_rol_calculado
    where fecha_rol=(select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )
    and codigo_empleado=pn_codigo_empleado
    and rub_codigo in (11,12,18)
    and tipo_rol=1--pordefecto para q saque los valores
    and tipo_empleado=1
    and codigo_empresa=1;
    
    select round((((nvl(Ln_Sueldo,0)+nvl(Ln_Bonificaciones,0))/240)*2)*Ln_NumeroHoras,2) into Ln_ValorHoras from dual;

    
    Result:=Ln_ValorHoras;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_HORAS_EXTRAS;

  --============================================
  --============================================
  
  FUNCTION F_HORAS_SUPLEMENTARIAS (Pn_codigo_empleado in number) return number 
  is
    Ln_NumeroHoras number(16,2):=0;
    Ln_ValorHoras number(16,2):=0;
    Ld_FechaIniRol date:=null;
    Ld_FechafinRol date:=null;
    Ln_Bonificaciones number(16,2):=0;
    Ln_Sueldo number(16,2):=0;
    Result number;
  begin
    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') 
            from Nom_Tipos_De_Rol where tipo_rol=1),
           (select trunc(add_months(trunc(fecha_ultimo_rol),1)) 
            from Nom_Tipos_De_Rol where tipo_rol=1)            
    into Ld_FechaIniRol,Ld_FechafinRol 
    from dual;

    select nvl(sum(numero_horas_suplementarias),0) into Ln_NumeroHoras from nom_horas_extraor_suple
    where estado='A'
    and codigo_empleado=Pn_codigo_empleado
    and trunc(fecha_sistema_autoriza) between Ld_FechaIniRol and Ld_FechaFinRol
    and codigo_empresa=1;

    --sueldo 
    begin
      select (select remuneracion from act_cargos where codigo_cargo=nom_empleados.codigo_cargo)
      into Ln_Sueldo
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
    end;

    --bonificacion: estudios, responsabilidad, antiguedad
    select nvl(sum(valor),0) into Ln_Bonificaciones from nom_rol_calculado
    where fecha_rol=(select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )
    and codigo_empleado=pn_codigo_empleado
    and rub_codigo in (11,12,18)
    and tipo_rol=1--pordefecto para q saque los valores
    and tipo_empleado=1
    and codigo_empresa=1;
    
    select round((((nvl(Ln_Sueldo,0)+nvl(Ln_Bonificaciones,0))/240)*1.5)*Ln_NumeroHoras,2) into Ln_ValorHoras from dual;
    
    Result:=Ln_ValorHoras;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_HORAS_SUPLEMENTARIAS;

  FUNCTION F_HORAS_NOCTURNAS (Pn_codigo_empleado in number) return number 
  is
    Ln_NumeroHoras number(16,2):=0;
    Ln_ValorHoras number(16,2):=0;
    Ld_FechaIniRol date:=null;
    Ld_FechafinRol date:=null;
    Ln_Bonificaciones number(16,2):=0;
    Ln_Sueldo number(16,2):=0;
    Result number;
  begin
    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') 
            from Nom_Tipos_De_Rol where tipo_rol=1),
           (select trunc(add_months(trunc(fecha_ultimo_rol),1)) 
            from Nom_Tipos_De_Rol where tipo_rol=1)            
    into Ld_FechaIniRol,Ld_FechafinRol 
    from dual;

    select nvl(sum(numero_horas_nocturnas),0) into Ln_NumeroHoras from nom_horas_extraor_suple
    where estado='A'
    and codigo_empleado=Pn_codigo_empleado
    and trunc(fecha_sistema_autoriza) between Ld_FechaIniRol and Ld_FechaFinRol
    and codigo_empresa=1;

    --sueldo 
    begin
      select (select remuneracion from act_cargos where codigo_cargo=nom_empleados.codigo_cargo)
      into Ln_Sueldo
      from Nom_Empleados
      where codigo_empleado=Pn_codigo_empleado
      and codigo_empresa=1;
    exception when no_data_found then
      Ln_Sueldo:=0;
    end;

    --bonificacion: estudios, responsabilidad, antiguedad
    select nvl(sum(valor),0) into Ln_Bonificaciones from nom_rol_calculado
    where fecha_rol=(select add_months(trunc(fecha_ultimo_rol),1) from Nom_Tipos_De_Rol where tipo_rol=1 )
    and codigo_empleado=pn_codigo_empleado
    and rub_codigo in (11,12,18)
    and tipo_rol=1--pordefecto para q saque los valores
    and tipo_empleado=1
    and codigo_empresa=1;
    
    select round((((nvl(Ln_Sueldo,0)+nvl(Ln_Bonificaciones,0))/240)*0.25)*Ln_NumeroHoras,2) into Ln_ValorHoras from dual;
    
    Result:=Ln_ValorHoras;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_HORAS_NOCTURNAS;

  
  FUNCTION F_AMONESTACIONES (Pn_codigo_empleado in number) return number 
  is
    Ld_FechaIniRol date:=null;
    Ld_FechafinRol date:=null;
    Result number;
    Ln_Sueldo number(16,2):=0;
    Ln_PorcentajeAmonestacion number(16,2):=0;
    Ln_ValorAmonestacion number(16,2):=0;
  begin

    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') 
            from Nom_Tipos_De_Rol where tipo_rol=1),
           (select trunc(add_months(trunc(fecha_ultimo_rol),1)) 
            from Nom_Tipos_De_Rol where tipo_rol=1)            
    into Ld_FechaIniRol,Ld_FechafinRol 
    from dual;

    SELECT nvl(sum(porcentaje_amonestacion),0), NVL(MAX((select MAX(remuneracion) from act_cargos where codigo_cargo=b.codigo_cargo)),0) sueldo
    into Ln_PorcentajeAmonestacion,Ln_Sueldo
    from nom_empl_amonestaciones a,nom_empleados b
    where a.codigo_empleado=b.codigo_empleado
    and a.codigo_empleado=Pn_codigo_empleado 
    and trunc(fecha_amonestacion) between Ld_FechaIniRol and Ld_FechafinRol;        

    if Ln_PorcentajeAmonestacion > 0 then
      Ln_ValorAmonestacion:=round(Ln_Sueldo*(Ln_PorcentajeAmonestacion/100),2);
    else
      Ln_ValorAmonestacion:=0;
    end if;
        
    Result:=Ln_ValorAmonestacion;
    return (Result);

  EXCEPTION WHEN OTHERS THEN
       RETURN NULL;
  end F_AMONESTACIONES;

  
  FUNCTION F_CALCULAR_PERMISO_ENF_MAT (Pn_codigo_empleado in number) RETURN NUMBER
  IS
    Ln_total_dias NUMBER := 0;
    Ln_total_pago_enfermedad NUMBER(16,2) := 0;
    Ln_total_pago_Maternidad NUMBER(16,2) := 0;
    Ln_porcentaje NUMBER(16,2):=0;
    Ln_dias_Acumulados number:=0;
    Ln_dias_FechaRol_Enf number:=0;
    Ln_dias_FechaRol_Mat number:=0;
    Ld_FechaIniRol date:=null;
    Ld_FechafinRol date:=null;
    Ln_Promedio_dia number(16,2):=0;
  BEGIN

    select (select trunc(add_months(trunc(fecha_ultimo_rol),1),'MM') 
            from Nom_Tipos_De_Rol where tipo_rol=1),
           (select trunc(add_months(trunc(fecha_ultimo_rol),1)) 
            from Nom_Tipos_De_Rol where tipo_rol=1)            
    into Ld_FechaIniRol,Ld_FechafinRol 
    from dual;
    
    --ENFERMEDAD    
    -- Dias de permiso dentro del periodo del rol
    select nvl(sum(trunc(fecha_final)-trunc(fecha_inicial)+1),0)
    into Ln_dias_FechaRol_Enf
    from nom_solicitud_permisos
    where codigo_empleado=Pn_codigo_empleado
    and codigo_permiso=1
    and trunc(fecha_inicial) between Ld_FechaIniRol and Ld_FechafinRol;

    if Ln_dias_FechaRol_Enf>0 then
        --Dias de permiso acumulados ultimos 90 dias
        select nvl(sum(dias),0) 
        into Ln_dias_Acumulados
        from (
              select nvl(trunc(fecha_final)-trunc(fecha_inicial)+1,0) dias
              from nom_solicitud_permisos
              where codigo_empleado=Pn_codigo_empleado
              and codigo_permiso=1
              and trunc(fecha_inicial) between Ld_FechaIniRol-90 and Ld_FechaIniRol
        );

        select round(sum(valor/3)/30,2) into Ln_Promedio_dia from (
        select valor
        from nom_rol_calculado
        where codigo_empleado=Pn_codigo_empleado
        and rub_codigo=29
        order by fecha_rol desc
        )
        where rownum<=3;
      
        -- Calcular el porcentaje y valor de pago por los d as de permiso
        IF Ln_total_dias <= 3 THEN
            Ln_porcentaje := 0.5;
        ELSIF Ln_total_dias <= 70 THEN
            Ln_porcentaje := 0.75;
        ELSE
            Ln_porcentaje := 0.66;
        END IF;

        Ln_total_pago_Enfermedad := Ln_Promedio_dia * (Ln_dias_FechaRol_Enf * Ln_porcentaje);
    else  
      Ln_dias_FechaRol_Enf:=0;
    end if;    
    
    --MATERNIDAD
    -- Dias de permiso dentro del periodo del rol
    select nvl(sum(trunc(fecha_final)-trunc(fecha_inicial)+1),0)
    into Ln_dias_FechaRol_Mat
    from nom_solicitud_permisos
    where codigo_empleado=Pn_codigo_empleado
    and codigo_permiso=5
    and trunc(fecha_inicial) between Ld_FechaIniRol and Ld_FechaFinRol;
    
    if Ln_dias_FechaRol_Mat>0 then
      Ln_total_pago_Maternidad := Ln_Promedio_dia * (Ln_dias_FechaRol_Mat * 0.75);
    else     
      Ln_total_pago_Maternidad :=0;
    end if;
      
    RETURN Ln_total_pago_Maternidad+Ln_dias_FechaRol_Enf;
  END F_CALCULAR_PERMISO_ENF_MAT;
  
  PROCEDURE P_LISTA_HORAS_INGRESADAS_X_LIDER (pn_codigo_empresa   number,
                                                  Pn_Codigo_Emp_Lider number,                  
                                                  C_HORAS_INGRESO     out ref_cursor)
  AS
  begin
    Open C_HORAS_INGRESO for
      SELECT NUMERO_SOLICITUD,CODEMP,
             (SELECT MCLI_APELLIDO_PAT||' '||MCLI_APELLIDO_MAT||' '||MCLI_NOMBRES FROM NOM_EMPLEADOS WHERE CODIGO_EMPLEADO=CODEMP) NOMBRES,
             NUMERO_HORAS_EXTRAORDINARIA,NUMERO_HORAS_SUPLEMENTARIAS,NUMERO_HORAS_NOCTURNAS 
        FROM
        (
        SELECT NUMERO_SOLICITUD,CODIGO_EMPLEADO CODEMP,NUMERO_HORAS_EXTRAORDINARIA,NUMERO_HORAS_SUPLEMENTARIAS,NUMERO_HORAS_NOCTURNAS FROM NOM_HORAS_EXTRAOR_SUPLE B
        WHERE trunc(FECHA_ROL) between (SELECT TRUNC(SYSDATE,'MM') FROM DUAL) and (SELECT LAST_DAY(TRUNC(SYSDATE))FROM DUAL)
        AND ESTADO='P'
        and CODIGO_EMPLEADO_LIDER=Pn_COdigo_Emp_Lider
        );
  end P_LISTA_HORAS_INGRESADAS_X_LIDER;
  
  PROCEDURE  P_ELIMINAR_HORAS_INGRESADAS_X_LIDER(pn_numero_solicitud number,
                                                   pn_codigo_usuario number,
                                                   pn_codigo_empresa number,
                                                   pn_codigo_empleado_lider number,
                                                   pn_codigo_empleado number, 
                                                   pv_error out varchar)
    IS 
    BEGIN 
      update NOM_HORAS_EXTRAOR_SUPLE set estado = 'E' 
      where numero_solicitud = pn_numero_solicitud
      and   codigo_usuario = pn_codigo_usuario
      and   codigo_empresa = pn_codigo_empresa 
      and   codigo_empleado_lider = pn_codigo_empleado_lider 
      and   codigo_empleado = pn_codigo_empleado;
    Exception when others then
        pv_error:= 'ERROR EN PROCEDIMIENTO: P_ELIMINAR_HORAS_INGRESADAS_X_LIDER<br>' || sqlerrm;
    END P_ELIMINAR_HORAS_INGRESADAS_X_LIDER;
  
  Procedure P_BUSCA_EMPLEADOS_JEFE_INMEDIATO (
                          pv_filtro varchar,
                          pv_tipo_busqueda varchar,
                          pn_codigo_jefe_inmediato number,
                          c_errores out ref_cursor,
                          c_busca_emp out ref_cursor)         
        AS
            lv_error      varchar2(300);
        BEGIN
          
          IF LENGTH(TRIM(pv_filtro)) > 0 then 
        
              IF pv_tipo_busqueda = 'COD' THEN
                      open c_busca_emp for
                          select * from NOM_EMPLEADOS
                          where codigo_empleado=to_number(pv_filtro) AND FECHA_SALIDA IS NULL
                          and CODIGO_CARGO_JEFEINM = pn_codigo_jefe_inmediato;
                                
                      open c_errores for
                        select 'ok' from dual;
              END IF;

              IF pv_tipo_busqueda = 'CED' THEN
                  open c_busca_emp for
                          select * from NOM_EMPLEADOS
                          where numero_identificacion=pv_filtro AND FECHA_SALIDA IS NULL
                          and CODIGO_CARGO_JEFEINM = pn_codigo_jefe_inmediato;
                                
                      open c_errores for
                        select 'ok' from dual;
              END IF;

              IF pv_tipo_busqueda = 'APE' THEN --Busca por fechas
                  open c_busca_emp for
                       select * from nom_empleados
                         where mcli_apellido_pat || mcli_apellido_mat || mcli_nombres like '%'||pv_filtro || '%' AND FECHA_SALIDA IS NULL
                         and CODIGO_CARGO_JEFEINM = pn_codigo_jefe_inmediato;         
                        
                      open c_errores for
                        select 'ok' from dual;
              END IF;
          else 
             
             open c_busca_emp for
                select * from NOM_EMPLEADOS
                where FECHA_SALIDA IS NULL
                and CODIGO_CARGO_JEFEINM = pn_codigo_jefe_inmediato;
                                
             open c_errores for
                select 'ok' from dual;  
          
          end if;

          if lv_error is not null then
            open c_errores for 
            select lv_error from dual;
          end if;      
        EXCEPTION WHEN others THEN
          lv_error:='-p_busca_empleados- Error general<br> ' || sqlerrm;
          open c_errores for 
          select lv_error from dual;
        END P_BUSCA_EMPLEADOS_JEFE_INMEDIATO;

  
end PK_NOMINAS;
/
