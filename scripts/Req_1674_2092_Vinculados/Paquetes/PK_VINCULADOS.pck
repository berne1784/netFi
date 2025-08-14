create or replace package PK_VINCULADOS is

  -- Author  : PATRICIO VILLALTA
  -- Created : 25/9/2018 11:08:13
  -- Purpose : PAQUETE DE VINCULACION DE EMPLEADOS CON SOCIOS
  
  -- Public type declarations
  TYPE ref_cursor IS REF CURSOR;

  PROCEDURE P_MANT_VINCULADOS_EMPL( Pv_Accion              in varchar2,
                                    Pn_codigo_usuario      in number,
                                    Pv_CedulaEmpl          in varchar2,
                                    Pv_Nombre_Empl         in varchar2,
                                    Pn_Codigo_Parentesco   in number,
                                    Pv_NombreFamEmpl       in varchar2,
                                    Pv_CedulaFamEmpl       in varchar2,
                                    pn_codigo_socio        in number,
                                    pn_codigo_empresa      in number,
                                    pn_codigo_sucursal     in number,
                                    pn_codigo_agencia      in number,
                                    pv_nombre_maquina      in varchar2,
                                    Pv_Observacion         in varchar2,
                                    pv_tipo_identificacion in varchar2,
                                    pv_tipo_accionista     in varchar2,
                                    pn_porcentaje_acciones in number,
                                    pv_codigo_direccion    in varchar2,
                                    
                                    pv_domicilio           in varchar2,
                                    pv_email               in varchar2,
                                    pv_telefono            in varchar2,
                                    pn_nivel_instruccion   in number,
                                    pv_institucion         in varchar2,
                                    pv_especialiada        in varchar2,
                                    pv_titulo              in varchar2,
                                    
                                    Pv_CodigoError         out varchar2
                                    );
  
        --VINCULACION EMPLEADO Y FAMILIARES
  PROCEDURE P_MANT_VINCULADOS_EMPL_FINAN( Pv_Accion              in varchar2,
                                    Pn_codigo_usuario      in number,
                                    Pv_CedulaEmpl          in varchar2,
                                    Pv_Nombre_Empl         in varchar2,
                                    Pn_Codigo_Parentesco   in number,
                                    Pv_NombreFamEmpl       in varchar2,
                                    Pv_CedulaFamEmpl       in varchar2,
                                    pn_codigo_socio        in number,
                                    pn_codigo_empresa      in number,
                                    pn_codigo_sucursal     in number,
                                    pn_codigo_agencia      in number,
                                    pv_nombre_maquina      in varchar2,
                                    Pv_Observacion         in varchar2,
                                    Pv_CodigoError         out varchar2);

  PROCEDURE P_CONSULTA_VINCULADOS_EMPL( pv_tipo_consulta in varchar2,
                                        pv_cedulaEmpl    in varchar2,
                                        C_CONSULTA       out ref_cursor,
                                        PV_ERROR         OUT varchar2);
                                        
  PROCEDURE P_MANT_USUARIO_VINCULADO_RI ( Pv_Accion              in varchar2,
                                          Pn_codigo_usuario      in number,
                                          Pn_CodigoSocio         in number,
                                          Pv_Cedula              in varchar2,
                                          Pn_CodigoUsuario       in number,
                                          pn_tipo_cargo          in number,
                                          pv_tiene_cupoCred_Ind  in varchar2,
                                          pn_ValorCupoCred_ind   in number,
                                          Pv_CodigoError         in out varchar2);
                                          
  PROCEDURE P_CONSULTA_VINCULA_USUARIOS(pv_tipo_consulta in varchar2,
                                        Pn_CodigoSocio   in varchar2,
                                        C_CONSULTA       out ref_cursor,
                                        PV_ERROR         OUT varchar2);                                          
    --CUPOS DE CREDITO DE VINCULADOS
  --=============================================
  --=============================================

 PROCEDURE P_MANT_USUARIO_VINCULADO_CUPOS (Pv_Accion             in varchar2,
                                            Pn_CodigoUsuario      in number,
                                            Pn_Cupo               in number,
                                            pv_nombre_maquina     in varchar2,
                                            pn_codigo_sucursal    in number,
                                            pn_codigo_usu_sesion  in number,
                                            Pv_CodigoError        in out varchar2); 

  PROCEDURE P_CONSULTA_VINCULA_CUPOS( C_CONSULTA       out ref_cursor,
                                      PV_ERROR         OUT varchar2);
  
  --==============================================
  --==============================================
    PROCEDURE P_GENERA_TOKEN(pn_codigo_socio    number,
                           pv_mensaje         varchar2,
                           pn_codigo_usuario  number,
                           pn_codigo_sucursal number,
                           pn_codigo_agencia  number,
                           pv_codigo_maquina  varchar2,                
                           pv_error           out varchar2);
                           
  --======================================================
  --======================================================
  PROCEDURE P_VALIDA_TOKEN_WEB(pn_token           in number,
                               Pv_accion          in varchar2,
                               Pv_dispositivo     in varchar2,
                               C_DATOS            out ref_cursor,
                               pv_error           out varchar2);
                               
  --==================================================================
  --==================================================================
  PROCEDURE P_DATOS_SOCIO(pn_codigo_socio  in number,
                          C_CONSULTA       out ref_cursor,
                          PV_ERROR         OUT varchar2);

  --==================================================================
  --==================================================================
  PROCEDURE P_PARENTESCO (Pn_codigo_socio     in number,
                          C_PARENTESCO        out ref_cursor,
                          Pv_error            out varchar2);
  
  --==================================================================
  --==================================================================
  PROCEDURE P_GENERA_TOKEN_AUTO(PV_ERROR         OUT varchar2);
  
  --==================================================
  --==================================================
  PROCEDURE P_BUSCA_SOCIOS_VINCULADOS (pv_tipo_busqueda    in varchar2,
                                       pn_codigo_socio     in number,
                                       pv_condicion        in varchar2,
                                       C_DATOS             out ref_cursor,
                                       Pv_error            out varchar2);

  --==================================================================
  --==================================================================
  PROCEDURE P_DATOS_SOCIO_VINCULADO(pn_codigo_socio  in number,
                                    C_CONSULTA       out ref_cursor,
                                    PV_ERROR         OUT varchar2);

  --=============================================
  --=============================================
  PROCEDURE P_ACT_CUPOCRED_VINCULADO_RI ( Pv_Accion              in varchar2,
                                          Pn_codigo_usuario      in number,
                                          Pn_CodigoSocio         in number,
                                          pv_tiene_cupoCred_Ind  in varchar2,
                                          pn_ValorCupoCred_ind   in number,
                                          Pv_CodigoError         in out varchar2);
                                                              
end PK_VINCULADOS;
/
create or replace package body PK_VINCULADOS is
  -- Author  : PATRICIO VILLALTA
  -- Created : 25/9/2018 11:08:13
  -- Purpose : PAQUETE DE VINCULACION DE EMPLEADOS CON SOCIOS
  
  --=============================================
  --=============================================
  -- MANTENIMIENTOS DEL MODULO
  --=============================================
  --=============================================
  
  --VINCULACION EMPLEADO Y FAMILIARES
    PROCEDURE P_MANT_VINCULADOS_EMPL( Pv_Accion              in varchar2,
                                    Pn_codigo_usuario      in number,
                                    Pv_CedulaEmpl          in varchar2,
                                    Pv_Nombre_Empl         in varchar2,
                                    Pn_Codigo_Parentesco   in number,
                                    Pv_NombreFamEmpl       in varchar2,
                                    Pv_CedulaFamEmpl       in varchar2,
                                    pn_codigo_socio        in number,
                                    pn_codigo_empresa      in number,
                                    pn_codigo_sucursal     in number,
                                    pn_codigo_agencia      in number,
                                    pv_nombre_maquina      in varchar2,
                                    Pv_Observacion         in varchar2,
                                    pv_tipo_identificacion in varchar2,
                                    pv_tipo_accionista     in varchar2,
                                    pn_porcentaje_acciones in number,
                                    pv_codigo_direccion    in varchar2,
                                    
                                    pv_domicilio           in varchar2,
                                    pv_email               in varchar2,
                                    pv_telefono            in varchar2,
                                    pn_nivel_instruccion   in number,
                                    pv_institucion         in varchar2,
                                    pv_especialiada        in varchar2,
                                    pv_titulo              in varchar2,
                                    
                                    Pv_CodigoError         out varchar2
                                    )
  IS 
      Ln_Existe                     varchar2(1):='N';
      lv_valida_identifica          varchar2(1):='N';
      ln_id                         number:=0;
  BEGIN                            
      IF PV_ACCION='GRABAR' THEN 
        ---
        p_valida_cedula_ruc(Pv_CedulaFamEmpl,
                            lv_valida_identifica,
                            Pv_CodigoError);
        if nvl(lv_valida_identifica,'N')<>'S' then
           Pv_CodigoError:='Numero de Identificacion del Familiar no valido...<br>' ||
                           'ID: ' || Pv_CedulaFamEmpl || '<br>' ||
                           'Nombre: ' || Pv_NombreFamEmpl ;
           return;
        end if;                          
        --
        if Pn_Codigo_Parentesco=0 then 
           Pv_CodigoError:='No se puede guardar Informacion sin el Parentesco del Familiar...';
           return;      
        end if;
        --
        if length(trim(Pv_NombreFamEmpl))=0 then 
           Pv_CodigoError:='No se puede guardar Informacion sin el Nombre del Familiar...';
           return;      
        end if;
        
         --Valida permisos
         if nvl(pv_nombre_maquina,'WEB')<>'WEB' then --cuando se realiza actualizaion desde WEB no valida 
             p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                        'ADM_VINCULACION_EMPL_SOCIO', --pv_codigo_opcion
                                        'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                         Pv_CodigoError);
             if Pv_CodigoError is not null then 
                return;
             end if;
         end if;
         --fin validacion permisos      
         
          begin    
            select 'S' 
            into Ln_Existe
            from CRED_FAMILIA_EMPLEADOS
            where cedula_empleado=Pv_CedulaEmpl
            and ced_familiar_empl=Pv_CedulaFamEmpl;
          exception when no_data_found then
            Ln_Existe:='N';
          end;  

          if Ln_Existe='S' then
            /*
            begin
              select nvl(max(id),0) + 1
              into ln_id
              from CRED_FAMILIA_EMPLEADOS_AUDI;
              
              insert into CRED_FAMILIA_EMPLEADOS_AUDI
              select fe.*,
              pn_codigo_sucursal,--    NUMBER(4),
              pn_codigo_agencia,--     NUMBER(4),
              pn_codigo_usuario,--     NUMBER(5),
              pv_nombre_maquina,--     varchar(200),
              'A',--tipo               varchar(1),
              sysdate,--fecha_registro     date
              ln_id 
              from CRED_FAMILIA_EMPLEADOS fe
              where fe.cedula_empleado=Pv_CedulaEmpl
              and fe.ced_familiar_empl=Pv_CedulaFamEmpl;
            exception when others then
              Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de actualizar la informacion Audi. ' || sqlerrm;
              return;
            end;  
          
            */          
            begin
              --modifica
              UPDATE CRED_FAMILIA_EMPLEADOS SET ESTADO='N'
              where cedula_empleado=Pv_CedulaEmpl
              and ced_familiar_empl=Pv_CedulaFamEmpl;
            exception when others then
              Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
          else
            --nuevo
            begin
              insert into CRED_FAMILIA_EMPLEADOS
              values(Pv_CedulaEmpl, 
                     Pv_Nombre_Empl,
                     Pv_CedulaFamEmpl,
                     Pv_NombreFamEmpl, 
                     Pn_Codigo_Parentesco,
                     pn_codigo_socio,
                     pn_codigo_empresa,
                     'N',
                     null,
                     pv_tipo_identificacion,-- VARCHAR2(1),
                     pv_tipo_accionista,--     VARCHAR2(2),
                     pn_porcentaje_acciones, -- NUMBER(16,2)
                     pv_codigo_direccion,
                     pv_domicilio,--           VARCHAR2(200),
                     pv_email,--               VARCHAR2(50),
                     pv_telefono,--            VARCHAR2(15),
                     pn_nivel_instruccion,--   NUMBER,
                     pv_institucion,--         VARCHAR2(200),
                     pv_especialiada,--        VARCHAR2(200),
                     pv_titulo --              VARCHAR2(200)
                     );
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
              RETURN;
            end;  
          end if;
      END IF;
      
      IF PV_ACCION='ELIMINAR' THEN  --ELIMINAR
           --Valida permisos
           if nvl(pv_nombre_maquina,'WEB')<>'WEB' then --cuando se realiza actualizaion desde WEB no valida 
               p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                          'ADM_VINCULACION_EMPL_SOCIO', --pv_codigo_opcion
                                          'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                           Pv_CodigoError);
               if Pv_CodigoError is not null then 
                  return;
               end if;
           end if;
           --fin validacion permisos      

          begin
            select nvl(max(id),0) + 1
            into ln_id
            from CRED_FAMILIA_EMPLEADOS_AUDI;
              
            insert into CRED_FAMILIA_EMPLEADOS_AUDI
            select cedula_empleado, nombre_empleado, ced_familiar_empl, nom_familiar_empl, codigo_parentesco, codigo_socio, codigo_empresa,
            pn_codigo_sucursal,--    NUMBER(4),
            pn_codigo_agencia,--     NUMBER(4),
            pn_codigo_usuario,--     NUMBER(5),
            pv_nombre_maquina,--     varchar(200),
            'E',--tipo               varchar(1),
            sysdate,--fecha_registro     date
            ln_id
            from CRED_FAMILIA_EMPLEADOS fe
            where fe.cedula_empleado=Pv_CedulaEmpl
            and fe.ced_familiar_empl=Pv_CedulaFamEmpl;
          exception when others then
            Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de actualizar la informacion Audi. ' || sqlerrm;
            return;
          end;      
      
          begin
            UPDATE CRED_FAMILIA_EMPLEADOS SET ESTADO='E',observacion=Pv_Observacion
            where cedula_empleado=Pv_CedulaEmpl
            and ced_familiar_empl=Pv_CedulaFamEmpl;
          exception when others then
            Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de eliminar. ' || sqlerrm;
            return;
          end; 
      END IF;
      
      IF PV_ACCION='ET' THEN  --ELIMINA TODOS LOS VINCULADOS RELACIONADOS AL SOCIO
        begin
          for vin in (select * from CRED_FAMILIA_EMPLEADOS
                      where cedula_empleado=Pv_CedulaEmpl
              )
          loop
            select nvl(max(id),0) + 1
            into ln_id
            from CRED_FAMILIA_EMPLEADOS_AUDI;
            
            insert into CRED_FAMILIA_EMPLEADOS_AUDI
            select cedula_empleado, nombre_empleado, ced_familiar_empl, nom_familiar_empl, codigo_parentesco, codigo_socio, codigo_empresa,
            pn_codigo_sucursal,--    NUMBER(4),
            pn_codigo_agencia,--     NUMBER(4),
            pn_codigo_usuario,--     NUMBER(5),
            pv_nombre_maquina,--     varchar(200),
            'E',--tipo               varchar(1),
            sysdate,--fecha_registro     date
            ln_id 
            from CRED_FAMILIA_EMPLEADOS fe
            where fe.cedula_empleado=Pv_CedulaEmpl
            and fe.ced_familiar_empl=vin.ced_familiar_empl;
          end loop;
        exception when others then
          Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al momento de eliminar audi. ' || sqlerrm;
          return; 
        end;
        
        begin
            UPDATE CRED_FAMILIA_EMPLEADOS SET ESTADO='E',observacion=Pv_Observacion
            where cedula_empleado=Pv_CedulaEmpl;
          exception when others then
            Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de eliminar todos los vinculados. ' || sqlerrm;
            return;
          end; 
      END IF;
  EXCEPTION WHEN OTHERS THEN 
      Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error general. ' || sqlerrm;
      return;       
  END P_MANT_VINCULADOS_EMPL;
  
      --VINCULACION EMPLEADO Y FAMILIARES
    PROCEDURE P_MANT_VINCULADOS_EMPL_FINAN( Pv_Accion              in varchar2,
                                    Pn_codigo_usuario      in number,
                                    Pv_CedulaEmpl          in varchar2,
                                    Pv_Nombre_Empl         in varchar2,
                                    Pn_Codigo_Parentesco   in number,
                                    Pv_NombreFamEmpl       in varchar2,
                                    Pv_CedulaFamEmpl       in varchar2,
                                    pn_codigo_socio        in number,
                                    pn_codigo_empresa      in number,
                                    pn_codigo_sucursal     in number,
                                    pn_codigo_agencia      in number,
                                    pv_nombre_maquina      in varchar2,
                                    Pv_Observacion         in varchar2,
                                    Pv_CodigoError         out varchar2)
  IS 
      Ln_Existe                     varchar2(1):='N';
      lv_valida_identifica          varchar2(1):='N';
      ln_id                         number:=0;
  BEGIN                            
      IF PV_ACCION='GRABAR' THEN 
        ---
        p_valida_cedula_ruc(Pv_CedulaFamEmpl,
                            lv_valida_identifica,
                            Pv_CodigoError);
        if nvl(lv_valida_identifica,'N')<>'S' then
           Pv_CodigoError:='Numero de Identificacion del Familiar no valido...<br>' ||
                           'ID: ' || Pv_CedulaFamEmpl || '<br>' ||
                           'Nombre: ' || Pv_NombreFamEmpl ;
           return;
        end if;                          
        --
        if Pn_Codigo_Parentesco=0 then 
           Pv_CodigoError:='No se puede guardar Informacion sin el Parentesco del Familiar...';
           return;      
        end if;
        --
        if length(trim(Pv_NombreFamEmpl))=0 then 
           Pv_CodigoError:='No se puede guardar Informacion sin el Nombre del Familiar...';
           return;      
        end if;
        
         --Valida permisos
         if nvl(pv_nombre_maquina,'WEB')<>'WEB' then --cuando se realiza actualizaion desde WEB no valida 
             p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                        'ADM_VINCULACION_EMPL_SOCIO', --pv_codigo_opcion
                                        'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                         Pv_CodigoError);
             if Pv_CodigoError is not null then 
                return;
             end if;
         end if;
         --fin validacion permisos      
         
          begin    
            select 'S' 
            into Ln_Existe
            from CRED_FAMILIA_EMPLEADOS
            where cedula_empleado=Pv_CedulaEmpl
            and ced_familiar_empl=Pv_CedulaFamEmpl ;
          exception when no_data_found then
            Ln_Existe:='N';
          end;  

          if Ln_Existe='S' then
            
            begin
              select nvl(max(id),0) + 1
              into ln_id
              from CRED_FAMILIA_EMPLEADOS_AUDI;
              
              insert into CRED_FAMILIA_EMPLEADOS_AUDI
              select cedula_empleado, nombre_empleado, ced_familiar_empl, nom_familiar_empl, codigo_parentesco, codigo_socio, codigo_empresa,
              pn_codigo_sucursal,--    NUMBER(4),
              pn_codigo_agencia,--     NUMBER(4),
              pn_codigo_usuario,--     NUMBER(5),
              pv_nombre_maquina,--     varchar(200),
              'A',--tipo               varchar(1),
              sysdate,--fecha_registro     date
              ln_id 
              from CRED_FAMILIA_EMPLEADOS fe
              where fe.cedula_empleado=Pv_CedulaEmpl
              and fe.ced_familiar_empl=Pv_CedulaFamEmpl;
            exception when others then
              Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de actualizar la informacion Audi. ' || sqlerrm;
              return;
            end;  
          
          
            begin
              --modifica
              update CRED_FAMILIA_EMPLEADOS
              set nom_familiar_empl=Pv_NombreFamEmpl,
                  codigo_parentesco=Pn_Codigo_Parentesco,
                  ESTADO='N'-- FC 30-12-2020
              where cedula_empleado=Pv_CedulaEmpl
              and ced_familiar_empl=Pv_CedulaFamEmpl
              --and ESTADO='N'
              ;
            exception when others then
              Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
       
          else
            --nuevo
            begin
              insert into CRED_FAMILIA_EMPLEADOS
              values(Pv_CedulaEmpl, 
                     Pv_Nombre_Empl,
                     Pv_CedulaFamEmpl,
                     Pv_NombreFamEmpl, 
                     Pn_Codigo_Parentesco,
                     pn_codigo_socio,
                     pn_codigo_empresa,
                     'N',
                     null,
                     'C',--pv_tipo_identificacion,-- VARCHAR2(1),
                     null,--pv_tipo_accionista,--     VARCHAR2(2),
                     0, --pn_porcentaje_acciones -- NUMBER(16,2)
                     null,
                     
                     null,--pv_domicilio           in varchar2,
                     null,--pv_email               in varchar2,
                     null,--pv_telefono            in varchar2,
                     null,--pn_nivel_instruccion   in number,
                     null,--pv_institucion         in varchar2,
                     null,--pv_especialiada        in varchar2,
                     null --pv_titulo              in varchar2,
                     );
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
              RETURN;
            end;  
          end if;
      END IF;
      
      IF Pv_Accion='RESTABLECER' THEN
            begin
              --modifica
              update CRED_FAMILIA_EMPLEADOS
              SET ESTADO='N'
              where cedula_empleado=Pv_CedulaEmpl;
            exception when others then
              Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de actualizar la informacion. ' || sqlerrm;
              return;
            end;
      END IF;        
      
      IF PV_ACCION='ELIMINAR' THEN  --ELIMINAR
           --Valida permisos
           if nvl(pv_nombre_maquina,'WEB')<>'WEB' then --cuando se realiza actualizaion desde WEB no valida 
               p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                          'ADM_VINCULACION_EMPL_SOCIO', --pv_codigo_opcion
                                          'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                           Pv_CodigoError);
               if Pv_CodigoError is not null then 
                  return;
               end if;
           end if;
           --fin validacion permisos      

          begin
            select nvl(max(id),0) + 1
            into ln_id
            from CRED_FAMILIA_EMPLEADOS_AUDI;
              
            insert into CRED_FAMILIA_EMPLEADOS_AUDI
            select cedula_empleado, nombre_empleado, ced_familiar_empl, nom_familiar_empl, codigo_parentesco, codigo_socio, codigo_empresa,
            pn_codigo_sucursal,--    NUMBER(4),
            pn_codigo_agencia,--     NUMBER(4),
            pn_codigo_usuario,--     NUMBER(5),
            pv_nombre_maquina,--     varchar(200),
            'E',--tipo               varchar(1),
            sysdate,--fecha_registro     date
            ln_id 
            from CRED_FAMILIA_EMPLEADOS fe
            where fe.cedula_empleado=Pv_CedulaEmpl
            and fe.ced_familiar_empl=Pv_CedulaFamEmpl;
          exception when others then
            Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de actualizar la informacion Audi. ' || sqlerrm;
            return;
          end;      
      
          begin
            UPDATE CRED_FAMILIA_EMPLEADOS SET ESTADO='E',observacion=Pv_Observacion
            where cedula_empleado=Pv_CedulaEmpl
            and ced_familiar_empl=Pv_CedulaFamEmpl;
          exception when others then
            Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de eliminar. ' || sqlerrm;
            return;
          end; 
      END IF;
      
      IF PV_ACCION='ET' THEN  --ELIMINA TODOS LOS VINCULADOS RELACIONADOS AL SOCIO
        begin
          for vin in (select * from CRED_FAMILIA_EMPLEADOS
                      where cedula_empleado=Pv_CedulaEmpl
              )
          loop
            select nvl(max(id),0) + 1
            into ln_id
            from CRED_FAMILIA_EMPLEADOS_AUDI;
            
            insert into CRED_FAMILIA_EMPLEADOS_AUDI
            select cedula_empleado, nombre_empleado, ced_familiar_empl, nom_familiar_empl, codigo_parentesco, codigo_socio, codigo_empresa,
            pn_codigo_sucursal,--    NUMBER(4),
            pn_codigo_agencia,--     NUMBER(4),
            pn_codigo_usuario,--     NUMBER(5),
            pv_nombre_maquina,--     varchar(200),
            'E',--tipo               varchar(1),
            sysdate,--fecha_registro     date
            ln_id 
            from CRED_FAMILIA_EMPLEADOS fe
            where fe.cedula_empleado=Pv_CedulaEmpl
            and fe.ced_familiar_empl=vin.ced_familiar_empl;
          end loop;
        exception when others then
          Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al momento de eliminar audi. ' || sqlerrm;
          return; 
        end;
        
        begin
            UPDATE CRED_FAMILIA_EMPLEADOS SET ESTADO='E',observacion=Pv_Observacion
            where cedula_empleado=Pv_CedulaEmpl;
          exception when others then
            Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error al tratar de eliminar todos los vinculados. ' || sqlerrm;
            return;
          end; 
      END IF;
  EXCEPTION WHEN OTHERS THEN 
      Pv_CodigoError:='-PK_VINCULADOS.P_MANT_VINCULADOS_EMPL- Error general. ' || sqlerrm;
      return;       
  END P_MANT_VINCULADOS_EMPL_FINAN;
    
  --=============================================
  --=============================================
  
  PROCEDURE P_CONSULTA_VINCULADOS_EMPL( pv_tipo_consulta in varchar2,
                                        pv_cedulaEmpl    in varchar2,
                                        C_CONSULTA       out ref_cursor,
                                        PV_ERROR         OUT varchar2)
  IS
  BEGIN
    
  
  
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR 
      /*select a.*, b.descripcion PARENTESCO
      from CRED_FAMILIA_EMPLEADOS a,
      SOCIOS_PARENTESCO b
      where a.codigo_parentesco=b.codigo_parentesco 
      and cedula_empleado=pv_cedulaEmpl
      and a.estado='N' -- fc muestra en estado normal
      --order by NOM_FAMILIAR_EMPL;
      order by cedula_empleado,orden,NOM_FAMILIAR_EMPL;*/
      SELECT a.*, 
             p.nombre as parentesco
      FROM cred_familia_empleados a
           inner join VIMACOOP.sifv_parentescos p on p.codigo_parentesco = a.codigo_parentesco
      WHERE cedula_empleado = pv_cedulaempl
      AND a.estado          = 'N'
      ORDER BY cedula_empleado, orden, nom_familiar_empl;   
      
    end if;
        
    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
      /*select a.*, b.descripcion PARENTESCO
      from CRED_FAMILIA_EMPLEADOS a,
      SOCIOS_PARENTESCO b
      where a.codigo_parentesco=b.codigo_parentesco 
      and a.estado='N'-- fc muestra en estado normal
      --order by cedula_empleado,NOM_FAMILIAR_EMPL;
      order by cedula_empleado,orden,NOM_FAMILIAR_EMPL;*/
      SELECT a.*, 
             p.nombre as parentesco
      FROM cred_familia_empleados a
           inner join VIMACOOP.sifv_parentescos p on p.codigo_parentesco = a.codigo_parentesco
      WHERE a.estado = 'N'
      ORDER BY cedula_empleado, orden, nom_familiar_empl;
    end if;
    
  EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='-PK_VINCULADOS.P_CONSULTA_VINCULADOS_EMPL- Error general: ' || sqlerrm;
        return;    
  END P_CONSULTA_VINCULADOS_EMPL;  
  
  --EMPLEADOS CON VINCULACION A RIESGOS
  --=============================================
  --=============================================

    PROCEDURE P_MANT_USUARIO_VINCULADO_RI ( Pv_Accion              in varchar2,
                                          Pn_codigo_usuario      in number,
                                          Pn_CodigoSocio         in number,
                                          Pv_Cedula              in varchar2,
                                          Pn_CodigoUsuario       in number,
                                          pn_tipo_cargo          in number,
                                          pv_tiene_cupoCred_Ind  in varchar2,
                                          pn_ValorCupoCred_ind   in number,
                                          Pv_CodigoError         in out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
      Ln_ValorCupoCred_ind number(16,2):=0;
  BEGIN
      IF PV_ACCION='GRABAR' THEN 
         
         --Valida permisos
         p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                    'ADM_USUARIOS_RIESGO', --pv_codigo_opcion
                                    'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                     Pv_CodigoError);
         if Pv_CodigoError is not null then 
            return;
         end if;
         --fin validacion permisos
               
          begin    
            select 'S' 
            into Ln_Existe
            from CONF_USUARIOS_VINCULA_RIESGOS
            where codigo_socio=Pn_CodigoSocio;
          exception when no_data_found then
            Ln_Existe:='N';
          end;  

          if Ln_Existe='S' then
            -- -1 Viene del modulo de Nomina
            if pn_ValorCupoCred_ind = -1 then
              Pv_CodigoError:='S';
              return;
            end if;
            begin
              Pv_CodigoError:='-PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI- Ya existe el Usuario vinculado a Riesgos. ';
              return;
            end;  
          else
            --nuevo
      --TIENE CUPO DE CREDITO INDIVIDUAL
            begin 
              SELECT valor into Ln_ValorCupoCred_ind
              from CONF_USU_VINCULADOS_CUPOS
              where codigo_usuario=2000 --individual
              and estado='A';
            exception when no_data_found then
              ln_ValorCupoCred_ind:=0;
            end;  

            begin
              insert into CONF_USUARIOS_VINCULA_RIESGOS
              values(Pn_CodigoSocio, 
                     Pv_Cedula,
                     Pn_codigo_usuario,
                     pn_tipo_cargo,
                     SYSDATE,
                     1,
                     'S',
                     Ln_ValorCupoCred_ind);
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;
            
            begin
              insert into CONF_USU_VINCULA_RIESGOS_AUDI
              values( Pn_CodigoSocio,--                  NUMBER not null,
                      Pv_Cedula,--mcli_numero_id                VARCHAR2(13),
                      Pn_codigo_usuario,--codigo_usuario                NUMBER,
                      pn_tipo_cargo,--tipo_cargo                    NUMBER,
                      sysdate,-- fecha_sistema                 DATE,
                      'VINCULADO',-- dato                          VARCHAR2(15),
                      1,--codigo_empresa                NUMBER not null,
                      'S',--tiene_cupo_credito_individual VARCHAR2(2),
                      Ln_ValorCupoCred_ind --valor_cupo_credito_individual NUMBER(16,2)
                    );
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos vinculados. ' || sqlerrm;
            end;
  
          end if;
      ELSE  --ELIMINAR
         --Valida permisos
         p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                    'ADM_USUARIOS_RIESGO', --pv_codigo_opcion
                                    'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                     Pv_CodigoError);
         if Pv_CodigoError is not null then 
            return;
         end if;
         --fin validacion permisos
          
         insert into CONF_USU_VINCULA_RIESGOS_AUDI
          select codigo_socio, mcli_numero_id, Pn_codigo_usuario, tipo_cargo, SYSDATE, 
                 'ELIMINADO',1,TIENE_CUPO_CREDITO_INDIVIDUAL,VALOR_CUPO_CREDITO_INDIVIDUAL
          from conf_usuarios_vincula_riesgos   
          where codigo_socio=Pn_CodigoSocio;
             
          begin
            DELETE FROM CONF_USUARIOS_VINCULA_RIESGOS
            where codigo_socio=Pn_CodigoSocio;
          exception when others then
            Pv_CodigoError:='-PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI- Error al tratar de eliminar. ' || sqlerrm;
            return;
          end; 
      END IF;

  EXCEPTION WHEN OTHERS THEN 
      Pv_CodigoError:='-PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI- Error general. ' || sqlerrm;
      return;       
  END P_MANT_USUARIO_VINCULADO_RI;

  --=============================================
  --=============================================
  
  PROCEDURE P_CONSULTA_VINCULA_USUARIOS(pv_tipo_consulta in varchar2,
                                        Pn_CodigoSocio   in varchar2,
                                        C_CONSULTA       out ref_cursor,
                                        PV_ERROR         OUT varchar2)
  IS
  BEGIN
    if pv_tipo_consulta='C' then
      OPEN C_CONSULTA FOR 
          /*SELECT codigo_socio,mcli_numero_id,codigo_usuario,
                 (select mcli_apellido_pat||' '||mcli_apellido_mat||' '||mcli_nombres  
                  from socios where codigo_socio=a.codigo_socio and rownum=1) as nombre_usuario,
                  tipo_cargo,
                  (SELECT descripcion_campo 
                   FROM NOM_TABLAS_COMUNES  
                   where codigo_tabla=13 
                   and codigo_campo = a.tipo_cargo) descripcion_cargo
                 --(select USU_APELLIDOS||' '||USU_NOMBRES from Sifv_Usuarios_Sistema where codigo_usuario=a.codigo_usuario) nombre_usuario
          FROM CONF_USUARIOS_VINCULA_RIESGOS a
          where codigo_socio=Pn_CodigoSocio
          order by codigo_socio;*/
          SELECT codigo_socio,
                 mcli_numero_id,
                 codigo_usuario,
          
               ( select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres
                 from VIMACOOP.pers_personas p
                      left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                 where p.codigo_persona = a.codigo_socio 
                 and rownum = 1
               ) as nombre_usuario,
               
                 tipo_cargo,
               ( select descripcion_campo 
                 from nom_tablas_comunes  
                 where codigo_tabla = 13 
                 and codigo_campo   = a.tipo_cargo 
               ) as descripcion_cargo
               
          FROM  conf_usuarios_vincula_riesgos a
          WHERE codigo_socio = pn_codigosocio
          ORDER BY codigo_socio;             
    end if;
        
    if pv_tipo_consulta='T' then
      OPEN C_CONSULTA FOR
          SELECT codigo_socio,mcli_numero_id,codigo_usuario,
                 (select USU_APELLIDOS||' '||USU_NOMBRES from Sifv_Usuarios_Sistema where codigo_usuario=a.codigo_usuario) nombre_usuario
          FROM CONF_USUARIOS_VINCULA_RIESGOS a
          order by Codigo_Socio;
    end if;
    
  EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='-PK_VINCULADOS.P_CONSULTA_VINCULADOS_EMPL- Error general: ' || sqlerrm;
        return;    
  END P_CONSULTA_VINCULA_USUARIOS;  
  
   --CUPOS DE CREDITO DE VINCULADOS
  --=============================================
  --=============================================

  PROCEDURE P_MANT_USUARIO_VINCULADO_CUPOS (Pv_Accion             in varchar2,
                                            Pn_CodigoUsuario      in number,
                                            Pn_Cupo               in number,
                                            pv_nombre_maquina     in varchar2,
                                            pn_codigo_sucursal    in number,
                                            pn_codigo_usu_sesion  in number,
                                            Pv_CodigoError        in out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
  BEGIN
      IF PV_ACCION='GRABAR' THEN 
         --Valida permisos
         
         p_valida_permisos_opciones(PN_CODIGOUSUARIO, --pn_codigo_usuario
                                    'ADM_USUARIOS_RIESGO', --pv_codigo_opcion
                                    'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                     Pv_CodigoError);
         if Pv_CodigoError is not null then 
            return;
         end if;
         --fin validacion permisos
               
          begin    
            select 'S' 
            into Ln_Existe
            from CONF_USU_VINCULADOS_CUPOS
            where estado= 'A'
            and codigo_usuario = Pn_CodigoUsuario;
          exception when no_data_found then
            Ln_Existe:='N';
          end;  

          if Ln_Existe='S' then
            begin
              Pv_CodigoError:='-PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_CUPOS- No puede ingresar la informacion debido a que exite un cupo vigente... ';
              return;
            end;  
          else
            --nuevo
            begin
              insert into CONF_USU_VINCULADOS_CUPOS
              values(Pn_CodigoUsuario,
                     Pn_Cupo,
                     sysdate,
                     'A',--estado          VARCHAR2(1),
                     pv_nombre_maquina,--  VARCHAR2(200),
                     pn_codigo_sucursal, --NUMBER(5)
                     1,
                     pn_codigo_usu_sesion,
                     null,
                     null);
            exception when others then
              Pv_CodigoError:='Error al tratar de insertar datos. ' || sqlerrm;
            end;  
          end if;
      ELSE  --ELIMINAR
         --Valida permisos
         p_valida_permisos_opciones(PN_CODIGOUSUARIO, --pn_codigo_usuario
                                    'ADM_USUARIOS_RIESGO', --pv_codigo_opcion
                                    'ELIMINAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                     Pv_CodigoError);
         if Pv_CodigoError is not null then 
            return;
         end if;
         --fin validacion permisos
             
          begin
            update CONF_USU_VINCULADOS_CUPOS
            set estado = 'I',
                codigo_usu_act = pn_codigo_usu_sesion,--    NUMBER,
                fecha_actualiza = sysdate --   DATE
            where estado ='A'
            and codigo_usuario = Pn_CodigoUsuario;
          exception when others then
            Pv_CodigoError:='-PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_CUPOS- Error al tratar de eliminar. ' || sqlerrm;
            return;
          end; 
      END IF;
  EXCEPTION WHEN OTHERS THEN 
      Pv_CodigoError:='-PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_CUPOS- Error general. ' || sqlerrm;
      return;       
  END P_MANT_USUARIO_VINCULADO_CUPOS;

  --=============================================
  --=============================================
  
  PROCEDURE P_CONSULTA_VINCULA_CUPOS(C_CONSULTA       out ref_cursor,
                                     PV_ERROR         OUT varchar2)
  IS
  BEGIN
      OPEN C_CONSULTA FOR 
        SELECT a.*,
               decode(codigo_usuario, 1000,'CUPO GLOBAL', 2000,'CUPO INDIVIDUAL', '3000', 'PATRIMONIO CONSTITUIDO') tipo_cupo
        FROM CONF_USU_VINCULADOS_CUPOS a
        WHERE ESTADO='A';
  EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='-PK_VINCULADOS.P_CONSULTA_VINCULA_CUPOS- Error general: ' || sqlerrm;
        return;    
  END P_CONSULTA_VINCULA_CUPOS;  

  --============================================================
  --============================================================
  PROCEDURE P_GENERA_TOKEN(pn_codigo_socio    number,
                           pv_mensaje         varchar2,
                           pn_codigo_usuario  number,
                           pn_codigo_sucursal number,
                           pn_codigo_agencia  number,
                           pv_codigo_maquina  varchar2,                
                           pv_error           out varchar2)
  is
    Pn_pin                  number:=0;
    ln_existe_ping          number:=0;
    Pv_fechaHora_Caduca     varchar2(30):=null;
    Pv_fechaHora_CadSMS     varchar2(30):=null;
    Lv_RespuestaMensajeria  varchar2(700):=null;
    Lv_Numero_Celular       varchar2(15):=null;
    Lv_Mensaje_Celular      varchar2(200):=null;
    lv_mensaje_correo       varchar2(500):=null;
    lv_fecha_hora           varchar2(30):=null;
    lv_e_mail               varchar2(50):=null; 
    ln_tiempo_espera        number:=0;
    lv_nombres_socio        varchar2(70):=null;
    lv_mes                  varchar2(2):=null;
    lv_mensaje_texto        varchar2(160):=null;
  begin
    --borro las tuplas pendientes por verificar porq ingresa una nueva peticion
    delete from usuarios_ingreso_web
    where codigo_socio = pn_codigo_socio
    and valida_ingreso='P'
    and codigo_empresa=1
    and mes=to_char(sysdate,'mm')
    and periodo=to_char(sysdate,'yyyy');
    commit;
    --obtiene el tiempo de caducidad del pin
    begin
        SELECT to_number(contrato,'99')
        into ln_tiempo_espera 
        FROM WEB_CONFIGURACION 
        WHERE CODIGO=9  --codigo 9 es fijo para el parametro de tiempo de espera del token de vinculados
        AND ESTADO<>'I'; --I=INACTIVO
    exception when others then
        ln_tiempo_espera:=5; --5 dias
    end;
    
    select dbms_random.value(100000,999999) 
    into Pn_Pin from dual;
    
    Pn_pin:=trunc(Pn_pin);

    loop
      begin
      select count(*)
      into ln_existe_ping
      from usuarios_ingreso_web
      where pin = Pn_pin
      and valida_ingreso='P'
      and codigo_empresa=1
      and mes=to_char(sysdate,'mm')
      and periodo=to_char(sysdate,'yyyy');
    exception when others then
      pv_error:='Error la buscar el token: ' || sqlerrm;
      return;
    end;
    
      if ln_existe_ping = 1 then
        select dbms_random.value(100000,999999) 
        into Pn_Pin 
        from dual;
        
        Pn_pin:=trunc(Pn_pin);
      else
        exit;
      end if;
    end loop;
    
    select to_char(sysdate + ln_tiempo_espera,'dd/mm/yyyy')  
    into Pv_fechaHora_Caduca 
    from dual;
    select to_char(sysdate + ln_tiempo_espera,'dd/mm')  
    into Pv_fechaHora_CadSMS 
    from dual;
    
    --

    --inserto la tupla del pin generado
    --pn_pin:=123456; --quitar cuando este enproduccion.
    
    begin
      insert into usuarios_ingreso_web
      values(1, 
             pn_codigo_socio, 
             sysdate, 
             to_char(sysdate + ln_tiempo_espera / 1440,'HH24:MI:SS'), 
             to_char(sysdate + ln_tiempo_espera,'dd/mm/yyyy'), 
             Pn_pin, 
             'P',
             to_char(sysdate,'mm'),--mes            NUMBER(5) not null,
             to_char(sysdate,'yyyy'),--periodo        NUMBER not null,
             pv_mensaje,--        VARCHAR2(500)
             pn_codigo_usuario,--  NUMBER(5),
             pn_codigo_sucursal,-- NUMBER(5),
             pn_codigo_agencia,--  NUMBER(5),
             pv_codigo_maquina, --  VARCHAR2(200)
             null
             );
    exception when others then
      pv_error:='Error al momento de guardar el token Socio: ' || pn_codigo_socio || ' ' || sqlerrm;
      rollback;
      return;
    end;
    
    begin
      --Obtenemos le email del socio
       /*select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres_socio, email
       into lv_nombres_socio, lv_e_mail
       from socios
       where codigo_socio=pn_codigo_socio;*/
       SELECT case when p.codigo_tipo_persona = 1 then  pn.apellido_paterno|| ' ' ||pn.apellido_materno|| ' ' ||pn.nombres
              else pnn.razon_social end as nombres_socio, 
            ( select correo_electronico from VIMACOOP.pers_correos_electronicos
              where codigo_persona = pn.codigo_persona
              and   principal      = 1
              and   estado         = 1) as email
       INTO lv_nombres_socio, lv_e_mail
       FROM vimacoop.pers_personas p 
            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
       WHERE p.codigo_persona = pn_codigo_socio;       
       
    exception when others then
      pv_error:='Error al momento de obtener la informacion Socio: ' || pn_codigo_socio || ' ' || sqlerrm;
      return;
    end;  
    --envia correo electronico.
    
    begin
         lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');
         lv_mes:=to_char(sysdate,'mm');
         
         
         --lv_mensaje_correo:='Actualizar los datos de familiares vinculados al siguiente link <a href="https://app1.crea.fin.ec/WEBDECLARACIONVINCULADOS/">actualizacionvinculados.fin.ec</a> codigo de acceso '
        lv_mensaje_correo:='Actualizar los datos de familiares vinculados al siguiente link <a href="https://ws.crea.fin.ec/WEBDECLARACIONVINCULADOS/login</a> codigo de acceso '
         || pn_pin || ',vigente hasta el ' || Pv_fechaHora_Caduca;
         
         if length(lv_e_mail) > 0 then
            --envia correo a la persona que maneja las cuentas via app o web
            if lv_e_mail is not null then
                p_send_mail_nuevo(lv_e_mail,
                           'Actualizar Datos', --asunto
                           'Informaci&#243;n Token', --titulo
                           lv_mensaje_correo, --mensaje
                           1, --pn_codigo 1=web
                           pn_codigo_socio);
            end if;
         else
            --pv_error:='No existe el email. Por favor actualizar la informacion del socio';
            --return;
            null;
         end if;
         
    exception when others then
      pv_error:='Error al momento de enviar el Email Socio: ' || pn_codigo_socio || ' ' || sqlerrm;
      return;
    end;    


    lv_mensaje_texto:='CREA:Recuerde actualizar los datos de familiares vinculados, ingrese al link https://ws.crea.fin.ec/WEBDECLARACIONVINCULADOS codigo ' 
    || pn_pin ||' vigente hasta ' || Pv_fechaHora_CadSMS;
   --lv_mensaje_texto:='Actualizar los datos de familiares vinculados al siguiente link https://app1.crea.fin.ec/WEBDECLARACIONVINCULADOS codigo de acceso '
   --|| pn_pin || ',vigente hasta el ' || Pv_fechaHora_Caduca;

    begin
      /*select trim(numero), lv_mensaje_texto
      into Lv_Numero_Celular, Lv_Mensaje_Celular
      from socios_numeros_cel
      where codigo_socio=pn_codigo_socio
      and codigo_empresa=1
      and rownum=1;*/
      SELECT nvl(max(numero),null), lv_mensaje_texto
      INTO lv_numero_celular, lv_mensaje_celular
      FROM  VIMACOOP.pers_telefonos_movil tm
      WHERE tm.codigo_persona = pn_codigo_socio
      and principal = 1
      and estado = 1
      /*AND tm.numero_registro  = ( select max(numero_registro)
                                  from VIMACOOP.pers_telefonos_movil 
                                  where codigo_persona = pn_codigo_socio )*/
      AND ROWNUM = 1;      
    exception when no_data_found then
      Lv_Numero_Celular:=NULL; 
      Lv_Mensaje_Celular:=NULL;
    end;          
    
    IF Lv_Numero_Celular IS NOT NULL THEN
      Lv_RespuestaMensajeria:=f_soap_request(Lv_Numero_Celular,Lv_Mensaje_Celular);
      insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,pn_codigo_socio,Lv_Numero_Celular,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
    END IF;

    commit;
  end P_GENERA_TOKEN;
  
  --======================================================
  --======================================================
PROCEDURE P_VALIDA_TOKEN_WEB(pn_token           in number,
                               Pv_accion          in varchar2,
                               Pv_dispositivo     in varchar2,
                               C_DATOS            out ref_cursor,
                               pv_error           out varchar2)
  is
    ln_codigo_socio            number:=0;
    ln_codigo_usuario          number:=0;
    ln_codigo_sucursal         number:=0;
    ln_codigo_agencia          number:=0;
    Ld_fechacaduca             date:=null;
    Ld_fechaActual             date:=null;
    lv_fecha_hora              varchar2(30);
    lv_mensaje_correo          varchar2(1000);
    Lv_nombre_socio            varchar2(150);
    Lv_Numero_Celular          varchar2(20):=null;
    Lv_Mensaje_Celular         varchar2(500):=null;
    Lv_RespuestaMensajeria     varchar2(700):=null;
    lv_e_mail                  varchar2(50):=null; 
    lv_numero_id               varchar2(13):=null;
    ln_existe                  number:=0;
  begin
    
    begin
      select codigo_socio, trunc(fecha_caduca) 
      into ln_codigo_socio, Ld_fechacaduca 
      from usuarios_ingreso_web 
      where valida_ingreso='P'
      and pin=pn_token
      and codigo_empresa=1
      and periodo=to_char(sysdate,'yyyy')
      and fecha_acceso=
      (
      select max(fecha_acceso) 
      from usuarios_ingreso_web
      where pin=pn_token);
    exception when no_data_found then
      pv_error:='Token ingresado es incorrecto...';
      return;
    end;
    
    begin
      /*select codigo_usuario
      into ln_codigo_usuario 
      from sifv_usuarios_sistema
      where usu_cedula = 
      (select mcli_numero_id from socios where codigo_socio=ln_codigo_socio)
      and estado='A';*/
      SELECT codigo_usuario
      INTO  ln_codigo_usuario 
      FROM  sifv_usuarios_sistema
      WHERE usu_cedula =  ( select p.numero_identificacion
                            from VIMACOOP.pers_personas p
                                 left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona 
                                 left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                            where p.codigo_persona = ln_codigo_socio )
      AND   estado     = 'A';      
    exception when no_data_found then
      ln_codigo_usuario:=3;
     pv_error:='Errorrrrrrrrrrrrrrrrrrrrrr...';
      return;
    end;
    
    begin
      /*select codigo_sucursal, codigo_agencia 
      into ln_codigo_sucursal, ln_codigo_agencia 
      from socios
      where codigo_socio=ln_codigo_socio;*/
      SELECT( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) ,( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag) 
      INTO ln_codigo_sucursal, ln_codigo_agencia 
      FROM VIMACOOP.pers_personas p
           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
      WHERE p.codigo_persona = ln_codigo_socio;      
    exception when no_data_found then
      ln_codigo_sucursal:=1; 
      ln_codigo_agencia:=1; 
    end;
      
    select trunc(sysdate)
           into Ld_fechaActual
    from dual;
    
    --Obtenemos los datos del socio
    /*select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres_socio, email, mcli_numero_id
    into Lv_nombre_socio, lv_e_mail, lv_numero_id
    from socios
    where codigo_socio=ln_codigo_socio;*/
     SELECT case when p.codigo_tipo_persona = 1 then  pn.apellido_paterno|| ' ' ||pn.apellido_materno|| ' ' ||pn.nombres
            else pnn.razon_social end as nombres_socio, 
          ( select correo_electronico from VIMACOOP.pers_correos_electronicos
            where codigo_persona = pn.codigo_persona
            and   principal      = 1
            and   estado         = 1
          ) as email,
            p.numero_identificacion
     INTO Lv_nombre_socio, lv_e_mail, lv_numero_id
     FROM vimacoop.pers_personas p 
          left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
          left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
     WHERE p.codigo_persona = ln_codigo_socio;
          
                       
    lv_fecha_hora:=to_char(sysdate,'dd/mm/yyyy HH24:MI:SS');

    IF Pv_accion='GUARDAR' THEN
        OPEN C_DATOS FOR 
        select ln_codigo_socio codigo_socio, ln_codigo_usuario codigo_usuario,
               ln_codigo_sucursal codigo_sucursal, ln_codigo_agencia codigo_agencia
        from dual;
    END IF;

    IF Pv_accion='SINCAMBIOS' THEN
        OPEN C_DATOS FOR 
        select ln_codigo_socio codigo_socio, ln_codigo_usuario codigo_usuario,
               ln_codigo_sucursal codigo_sucursal, ln_codigo_agencia codigo_agencia
        from dual;
    END IF;

    IF Pv_accion='LOGIN' THEN --cuando se registra el socio.|
          if length(pn_token)< 6 then
             pv_error:='Token no valido....';
             return;
          end if; 



          if Ld_fechaActual <= Ld_fechacaduca then
              pv_error:=null;--OK
              
              update usuarios_ingreso_web 
              set --VALIDA_INGRESO='V'
                  fecha_registro = sysdate
              where codigo_socio = ln_codigo_socio
              and valida_ingreso='P'
              and pin=pn_token
              and codigo_empresa=1
              --and mes=to_char(sysdate,'mm')
              and periodo=to_char(sysdate,'yyyy');

              OPEN C_DATOS FOR 
                select ln_codigo_socio codigo_socio, ln_codigo_usuario codigo_usuario,
                       ln_codigo_sucursal codigo_sucursal, ln_codigo_agencia codigo_agencia
                from dual;

          else
              pv_error:='Token CADUCADO';
              
              update usuarios_ingreso_web 
              set VALIDA_INGRESO='C',
                  fecha_registro = sysdate
              where codigo_socio = ln_codigo_socio
              and valida_ingreso='P'
              and pin=pn_token
              and codigo_empresa=1
              and mes=to_char(sysdate,'mm')
              and periodo=to_char(sysdate,'yyyy');
              commit;
              
              OPEN C_DATOS FOR 
                select '' codigo_socio, '' codigo_usuario,
                       '' codigo_sucursal, '' codigo_agencia
                from dual;
          end if;

          /*           
          lv_mensaje_correo:='Se&ntilde;or(a): <b>' || Lv_nombre_socio || '</b> 
          Reciba un cordial saludo de la Cooperativa de Ahorro y Cr&#233;dito CREA. 
          Este e-mail es una notificaci&#243;n electronica informando que se ha registrado el ingreso a 
          CREAenLinea el: ' || lv_fecha_hora || '<br> 
          desde: WEB-' || Pv_dispositivo || '<br><br>
          Si Ud no realiz&#243; esta acci&#243;n comun&#237;quese inmediatamente con nuestro<br><br>' || 
          'Call Center: 072881707';

          --envia correo a la persona que maneja las cuentas via app o web
          if lv_e_mail is not null then
              p_send_mail(lv_e_mail,
                         'Bienvenido a CREAenLinea', --asunto
                         'Mensaje de Ingreso', --titulo
                         lv_mensaje_correo, --mensaje
                         1 --pn_codigo 1=web
                         );
          end if;
                                      
          --envia mensaje de texto
          begin
            select trim(numero),
                   'Cooperativa CREA informa que se ha registrado el ingreso desde WEB. CREAenLinea el: ' 
                   ||lv_fecha_hora ||
                   ', gracias por usar CREAenLinea '
            into Lv_Numero_Celular, Lv_Mensaje_Celular
            from socios_numeros_cel
            where codigo_socio=ln_codigo_socio
            and codigo_empresa=1
            and rownum=1;
          exception when no_data_found then
            Lv_Numero_Celular:=NULL; 
            Lv_Mensaje_Celular:=NULL;
          end;          
                
          IF Lv_Numero_Celular IS NOT NULL THEN
            Lv_RespuestaMensajeria:=f_soap_request(Lv_Numero_Celular,Lv_Mensaje_Celular);
            insert into CAPTA_MENS_CELULAR_ENVIADOS values (1,ln_codigo_socio,Lv_Numero_Celular,Lv_Mensaje_Celular,Lv_RespuestaMensajeria,sysdate);
          END IF;
          commit;
          */
          
      END IF; --PV_ACCION LOGIN  

      insert into SOCIOS_VINCULADOS_ACTUALIZA values (
      lv_numero_id,
      Lv_nombre_socio,
      ln_codigo_socio,
      ln_codigo_usuario,
      'WEB',
      sysdate,
      Pv_accion,
      1);
      commit;    
  end P_VALIDA_TOKEN_WEB;
  
  --==================================================================
  --==================================================================
  PROCEDURE P_DATOS_SOCIO(pn_codigo_socio  in number,
                          C_CONSULTA       out ref_cursor,
                          PV_ERROR         OUT varchar2)
  IS
  BEGIN
      OPEN C_CONSULTA FOR 
        /*SELECT s.mcli_numero_id,s.mcli_apellido_pat || ' ' ||s.mcli_apellido_mat || ' ' || s.mcli_nombres nombres_socio,
        MCLI_LUGAR_DIR,s.codigo_estado_civil,
        (case when s.codigo_estado_civil=1 then 'CASADO(A)' 
        when s.codigo_estado_civil=2 then 'SOLTERO(A)'
        when s.codigo_estado_civil=3 then 'DIVORCIADO(A)'
        when s.codigo_estado_civil=4 then 'VIUDO(A)'
        when s.codigo_estado_civil=5 then 'UNION LIBRE' ELSE 'NO DEFINIDO' END) ESTADO_CIVIL,
        s.codigo_instruccion,    
        (select descripcion from SOCIOS_INSTRUCCIONES where codigo_instruccion = s.codigo_instruccion) descripcion_instruccion,
        \*(select(select descripcion from socios_profesiones 
        where codigo_profesion = ne.codigo_profesion) 
        from nom_empleados ne 
        where ne.codigo_socio=s.codigo_socio)*\ 
        (case when (select count(*) from coopcrea.nom_empleados where codigo_socio=s.codigo_socio) = 0 then 
        (select(select descripcion from socios_profesiones 
        where codigo_profesion = sp.codigo_profesion)  from coopcrea.socios sp
        where codigo_socio=s.codigo_socio)
        else
          (select(select descripcion from socios_profesiones 
        where codigo_profesion = ne.codigo_profesion) 
        from coopcrea.nom_empleados ne 
        where ne.codigo_socio=s.codigo_socio and fecha_ingreso = (select max(fecha_ingreso) from nom_empleados where codigo_socio=s.codigo_socio))
         END) descripcion_profesion,
        (select titulo from nom_empl_estudios_superiores es
        where es.codigo_empleado = (select codigo_empleado from nom_empleados where codigo_socio = s.codigo_socio
                                    and fecha_ingreso = (select max(fecha_ingreso) from nom_empleados where codigo_socio=s.codigo_socio))  
        and es.id = (select max(id) from nom_empl_estudios_superiores 
        where codigo_empleado = es.codigo_empleado)) titulo,
        (select codigo_cargo from nom_empleados where codigo_socio=s.codigo_socio
         and fecha_ingreso = (select max(fecha_ingreso) from nom_empleados where codigo_socio=s.codigo_socio))codigo_cargo,
        (select descripcion from act_cargos
         where codigo_cargo=(select codigo_cargo from nom_empleados where codigo_socio = s.codigo_socio
                             and fecha_ingreso = (select max(fecha_ingreso) from nom_empleados where codigo_socio=s.codigo_socio)))descripcion_cargo,
         (select fecha_ingreso from nom_empleados where codigo_socio=s.codigo_socio 
          and fecha_ingreso = (select max(fecha_ingreso) from nom_empleados where codigo_socio=s.codigo_socio))fecha_ingreso,
        (select descripcion from sifv_pais where codigo_pais=to_number(substr(MCLI_LUGAR_DIR,1,2))) pais,
        (select descripcion from sifv_provincia where codigo_pais=to_number(substr(MCLI_LUGAR_DIR,1,2)) and codigo_provincia=to_number(substr(MCLI_LUGAR_DIR,3,2))) provincia,
        (select descripcion from sifv_ciudades where codigo_pais=to_number(substr(MCLI_LUGAR_DIR,1,2)) and codigo_provincia=to_number(substr(MCLI_LUGAR_DIR,3,2))
         and codigo_ciudad=to_number(substr(MCLI_LUGAR_DIR,5,2))) ciudad,
        (select descripcion from sifv_parroquias where codigo_pais=to_number(substr(MCLI_LUGAR_DIR,1,2)) and codigo_provincia=to_number(substr(MCLI_LUGAR_DIR,3,2))
        and codigo_ciudad=to_number(substr(MCLI_LUGAR_DIR,5,2)) and codigo_parroquia = to_number(substr(MCLI_LUGAR_DIR,7,2)) ) parroquia, so.mcli_calle_prin, so.mcli_calle_secu, so.mcli_numerocasa,
        (select case when count(*) = 0 then 'N' else 'S' end 
        from CONF_USUARIOS_VINCULA_RIESGOS
        where codigo_socio=s.codigo_socio)es_vinculado
        from socios_direcciones so, 
             socios s, 
             socios_numeros_cel nc 
        where so.codigo_socio=pn_codigo_socio
        and so.codigo_socio = s.codigo_socio
        and nc.codigo_socio = so.codigo_socio
        and nc.num_reg=1
        and fecha_ingreso = (select max(fecha_ingreso) from SOCIOS_DIRECCIONES where codigo_socio=so.codigo_socio); 
        --and num_registro=1;*/
        SELECT v.mcli_numero_id,
               v.nombres_socio,
               v.codigo_lugar_dir    as mcli_lugar_dir,
               v.codigo_estado_civil,
               v.estado_civil,
               v.codigo_instruccion,
               v.nivel_estudios      as descripcion_instruccion,
             
             ( case when (select count(*) from nom_empleados where codigo_socio = v.codigo_socio ) = 0 then v.nombre_profesion
               else ( select(select nombre from VIMACOOP.sifv_profesiones 
                             where codigo_profesion = ne.codigo_profesion ) 
                      from nom_empleados ne 
                      where ne.codigo_socio = v.codigo_socio
                      and fecha_ingreso     = ( select max(fecha_ingreso) 
                                                from nom_empleados where codigo_socio = v.codigo_socio))
               end
             ) as descripcion_profesion,
             
             ( select titulo 
               from nom_empl_estudios_superiores es
               where es.codigo_empleado = ( select codigo_empleado from nom_empleados 
                                            where codigo_socio = v.codigo_socio
                                            and fecha_ingreso  = ( select max(fecha_ingreso) 
                                                                   from nom_empleados where codigo_socio = v.codigo_socio))  
               and es.id                = ( select max(id) from nom_empl_estudios_superiores 
                                            where codigo_empleado = es.codigo_empleado )
             ) as titulo,
             
             ( select codigo_cargo 
               from nom_empleados 
               where codigo_socio = v.codigo_socio
               and fecha_ingreso  = (select max(fecha_ingreso) 
                                     from nom_empleados 
                                     where codigo_socio = v.codigo_socio)
             ) as codigo_cargo,     

             ( select descripcion
               from act_cargos
               where codigo_cargo = ( select codigo_cargo 
                                      from nom_empleados where codigo_socio = v.codigo_socio
               and fecha_ingreso  = ( select max(fecha_ingreso) 
                                      from nom_empleados where codigo_socio = v.codigo_socio))
             ) as descripcion_cargo,     

             ( select fecha_ingreso 
               from nom_empleados 
               where codigo_socio = v.codigo_socio 
               and fecha_ingreso  = (select max(fecha_ingreso) 
                                     from nom_empleados 
                                     where codigo_socio = v.codigo_socio)
             ) as fecha_ingreso,     
             
             ( select vl.pais
               from VIMACOOP.pers_direcciones d, VIMACOOP.vista_lugares  vl
               where codigo_persona = v.codigo_socio
               and vl.codigo_pais = d.codigo_pais
               and numero_registro = (select max(numero_registro) from VIMACOOP.pers_direcciones
                                      where codigo_persona = v.codigo_socio ) and rownum=1 
             ) as pais,
             
             ( select vl.provincia
               from VIMACOOP.pers_direcciones d, VIMACOOP.vista_lugares  vl
               where codigo_persona = v.codigo_socio
               and vl.codigo_provincia = d.codigo_provincia
               and numero_registro = (select max(numero_registro) from VIMACOOP.pers_direcciones
                                      where codigo_persona = v.codigo_socio ) and rownum=1
             ) as provincia,
             
             ( select vl.ciudad
               from VIMACOOP.pers_direcciones d, VIMACOOP.vista_lugares  vl
               where codigo_persona = v.codigo_socio
               and vl.codigo_ciudad = d.codigo_ciudad
               and numero_registro = (select max(numero_registro) from VIMACOOP.pers_direcciones
                                      where codigo_persona = v.codigo_socio ) and rownum=1
             ) as ciudad,
             
             /*( select vl.parroquia
               from VIMACOOP.pers_direcciones d, VIMACOOP.vista_lugares  vl
               where codigo_persona = v.codigo_socio
               and vl.codigo_ciudad = d.codigo_ciudad
               and numero_registro = (select max(numero_registro) from VIMACOOP.pers_direcciones
                                      where codigo_persona = v.codigo_socio ) and rownum=1
             ) as parroquia,*/
             
             (
             select parroquia from VIMACOOP.vista_lugares
              where codigo_lugar = (select dir.codigo_pais || '-' || dir.codigo_provincia || '-' || dir.codigo_ciudad || '-' || dir.codigo_parroquia 
                                    from VIMACOOP.pers_direcciones dir
                                    where codigo_persona = v.codigo_socio
                                    and estado = 1
                                    and principal = 1
                                    and rownum = 1)
             ) as parroquia,
             
               v.mcli_calle_prin, 
               v.mcli_calle_secu, 
               v.mcli_numerocasa,
             
             ( select case when count(*) = 0 then 'N' else 'S' end 
               from conf_usuarios_vincula_riesgos
               where codigo_socio = v.codigo_socio
             ) as es_vinculado       
             
        FROM v_datos_socios v
        WHERE v.codigo_socio = pn_codigo_socio;        
  EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='-PK_VINCULADOS.P_CONSULTA_VINCULADOS_EMPL- Error general: ' || sqlerrm;
        return;    
  END P_DATOS_SOCIO;  

  -----------
  PROCEDURE P_PARENTESCO (Pn_codigo_socio     in number,
                          C_PARENTESCO        out ref_cursor,
                          Pv_error            out varchar2)
  IS
       lv_cedula     varchar2(13):=null;
  BEGIN
  
       /*select mcli_numero_id
       into lv_cedula 
       from socios 
       where codigo_socio=Pn_codigo_socio; */
       SELECT p.numero_identificacion
       INTO lv_cedula 
       FROM VIMACOOP.pers_personas p
            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
       WHERE p.codigo_persona = Pn_codigo_socio;       


       OPEN C_PARENTESCO FOR
       select codigo_parentesco,descripcion,
       (select count(*) from CRED_FAMILIA_EMPLEADOS
       where cedula_empleado=lv_cedula
       and codigo_parentesco=sp.codigo_parentesco) num_registros
       from socios_parentesco sp
       order by orden;
  exception when others then 
       pv_error:='Error general... ' || sqlerrm;
  END P_PARENTESCO;
  
  --==================================================================
  --==================================================================
  PROCEDURE P_GENERA_TOKEN_AUTO(PV_ERROR         OUT varchar2)
  IS
   lv_Error          varchar2(1000);
  BEGIN
    /*for usu in (select s.codigo_socio, cf.cedula_empleado, cf.nombre_empleado, s.email 
                from CRED_FAMILIA_EMPLEADOS cf,
                     socios s
                where cf.cedula_empleado = s.mcli_numero_id 
                and cf.estado = 'N' --fc 08-06-2021
                group by cf.cedula_empleado, cf.nombre_empleado, s.codigo_socio, s.email
                order by cf.nombre_empleado
        )*/
    for usu in ( SELECT  p.codigo_persona as codigo_socio, 
                         cf.cedula_empleado, 
                         cf.nombre_empleado, 
                       ( select correo_electronico from VIMACOOP.pers_correos_electronicos
                         where codigo_persona = p.codigo_persona
                         and   principal      = 1
                         and   estado         = 1) as email 
                 FROM cred_familia_empleados cf
                      inner join VIMACOOP.Pers_Personas p on p.numero_identificacion = cf.cedula_empleado
                      left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = cf.codigo_socio
                 WHERE cf.estado = 'N'
                 GROUP BY cf.cedula_empleado, cf.nombre_empleado, p.codigo_persona
                 ORDER BY cf.nombre_empleado
               )          
        
    loop
      P_GENERA_TOKEN(usu.codigo_socio, --pn_codigo_socio    number,
                     'PROCESOS AUTOMATICOS',--pv_mensaje         varchar2,
                     3,--      pn_codigo_usuario  number,
                     1,--      pn_codigo_sucursal number,
                     1,--      pn_codigo_agencia  number,
                     'SERVER',--      pv_codigo_maquina  varchar2,                
                     lv_Error--      pv_error           out varchar2
                     );
      if lv_Error is not null then
        PV_ERROR:='Error al generar el token Socio: ' || usu.codigo_socio || ' ' || lv_Error;
        return;
      end if;                
    end loop;
    
    
  EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='-PK_VINCULADOS.P_GENERA_TOKEN_AUTO- Error general: ' || sqlerrm;
        return;    
  END P_GENERA_TOKEN_AUTO;  
  
  --==================================================
  --==================================================
  PROCEDURE P_BUSCA_SOCIOS_VINCULADOS (pv_tipo_busqueda    in varchar2,
                                       pn_codigo_socio     in number,
                                       pv_condicion        in varchar2,
                                       C_DATOS             out ref_cursor,
                                       Pv_error            out varchar2)
  IS
       
  BEGIN
       if pv_tipo_busqueda = 'COD' then
         OPEN C_DATOS FOR
            /*select s.codigo_socio, cf.cedula_empleado, cf.nombre_empleado, s.email 
            from CRED_FAMILIA_EMPLEADOS cf,
                 socios s
            where cf.cedula_empleado = s.mcli_numero_id 
            and cf.codigo_socio=pn_codigo_socio
            group by cf.cedula_empleado, cf.nombre_empleado, s.codigo_socio, s.email 
            order by cf.nombre_empleado;*/
         SELECT  p.codigo_persona as codigo_socio, 
                 cf.cedula_empleado, 
                 cf.nombre_empleado, 
               ( select correo_electronico from VIMACOOP.pers_correos_electronicos
                 where codigo_persona = p.codigo_persona
                 and   principal      = 1
                 and   estado         = 1
               ) as email 
         FROM cred_familia_empleados cf
             inner join VIMACOOP.Pers_Personas p on p.numero_identificacion = cf.cedula_empleado
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         WHERE cf.codigo_socio = pn_codigo_socio
         GROUP BY cf.cedula_empleado, cf.nombre_empleado, p.codigo_persona, 4
         ORDER BY cf.nombre_empleado;            
            
       end if;
       
       if pv_tipo_busqueda = 'CED' then
         OPEN C_DATOS FOR
            /*select s.codigo_socio, cf.cedula_empleado, cf.nombre_empleado, s.email 
            from CRED_FAMILIA_EMPLEADOS cf,
                 socios s
            where cf.cedula_empleado = s.mcli_numero_id 
            and cf.cedula_empleado=pv_condicion
            group by cf.cedula_empleado, cf.nombre_empleado, s.codigo_socio, s.email 
            order by cf.nombre_empleado;*/
         SELECT  p.codigo_persona as codigo_socio, 
                 cf.cedula_empleado, 
                 cf.nombre_empleado, 
               ( select correo_electronico from VIMACOOP.pers_correos_electronicos
                 where codigo_persona = p.codigo_persona
                 and   principal      = 1
                 and   estado         = 1
               ) as email 
         FROM cred_familia_empleados cf
             inner join VIMACOOP.Pers_Personas p on p.numero_identificacion = cf.cedula_empleado
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         WHERE cf.cedula_empleado = pv_condicion
         GROUP BY cf.cedula_empleado, cf.nombre_empleado, p.codigo_persona, 4
         ORDER BY cf.nombre_empleado;             
       end if;
       
       if pv_tipo_busqueda = 'NOM' then
         OPEN C_DATOS FOR
            /*select s.codigo_socio, cf.cedula_empleado, cf.nombre_empleado, s.email 
            from CRED_FAMILIA_EMPLEADOS cf,
                 socios s
            where cf.cedula_empleado = s.mcli_numero_id 
            and UPPER(cf.nombre_empleado) like '%' || upper(pv_condicion) || '%'
            group by cf.cedula_empleado, cf.nombre_empleado, s.codigo_socio, s.email 
            order by cf.nombre_empleado;*/
         SELECT  p.codigo_persona as codigo_socio, 
                 cf.cedula_empleado, 
                 cf.nombre_empleado, 
               ( select correo_electronico from VIMACOOP.pers_correos_electronicos
                 where codigo_persona = p.codigo_persona
                 and   principal      = 1
                 and   estado         = 1
               ) as email 
         FROM cred_familia_empleados cf
              inner join VIMACOOP.Pers_Personas p on p.numero_identificacion = cf.cedula_empleado
              left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
         WHERE UPPER(cf.nombre_empleado) like '%' || upper(pv_condicion) || '%'
         GROUP BY cf.cedula_empleado, cf.nombre_empleado, p.codigo_persona, 4
         ORDER BY cf.nombre_empleado;               
       end if;   
  exception when others then 
       pv_error:='Error general... ' || sqlerrm;
  END P_BUSCA_SOCIOS_VINCULADOS;

  --==================================================================
  --==================================================================
    PROCEDURE P_DATOS_SOCIO_VINCULADO(pn_codigo_socio  in number,
                                    C_CONSULTA       out ref_cursor,
                                    PV_ERROR         OUT varchar2)
  IS
    Ln_existeVinculado       number:=0;
    Lv_Es_Vinculado          varchar2(2):=null;
    ln_codigo_empleado       number:=0;
    ld_fecha_ini_encargo     date:=null;
    ld_fecha_fin_encargo     date:=null;
    ln_existe_encargo        number:=0;
    ln_encargo_vigente       number:=0;
    
    lv_vinculado             varchar2(1):=null;
    lv_tipo_vinculado        varchar2(10):=null;
  BEGIN
    /*begin
      select codigo_empleado 
      into  ln_codigo_empleado
      from nom_empleados 
      where codigo_socio=pn_codigo_socio;
    EXCEPTION WHEN OTHERS THEN 
      ln_codigo_empleado:=0;
    end;
      
    begin
      select (select cargo_vinculado
              from act_cargos 
              where codigo_cargo=pe.codigo_cargo),fecha_ini_encargo, fecha_fin_encargo 
      into Lv_Es_Vinculado, ld_fecha_ini_encargo, ld_fecha_fin_encargo
      from nom_empl_mov_personal_encargos pe
      where codigo_empleado=ln_codigo_empleado
      and fecha_hora_sis = (select max(fecha_hora_sis)
                              from nom_empl_mov_personal_encargos pe
                              where codigo_empleado=ln_codigo_empleado);
      ln_existe_encargo:=1;                        
    EXCEPTION WHEN OTHERS THEN 
      Lv_Es_Vinculado:='N';
      ld_fecha_ini_encargo:=null;
      ld_fecha_fin_encargo:=null;
      ln_existe_encargo:=0;
    end;
    
    if ld_fecha_ini_encargo is not null and ld_fecha_fin_encargo is not null and Lv_Es_Vinculado = 'S' then
      if trunc(ld_fecha_fin_encargo) < trunc(sysdate) then
        Lv_Es_Vinculado:='N';
      end if;
    else
      ln_existe_encargo:= 0;
    end if;
    
    --Cuando no tiene fecha final y si el cargo es vincualdo siempre sera vinculado hasta que cambien el cargo.
    if ld_fecha_ini_encargo is not null and ld_fecha_fin_encargo is null then
     ln_existe_encargo:= 1;
    end if;
    
    if Lv_Es_Vinculado = 'N' and ln_existe_encargo = 0 then
      begin
        select nvl((select cargo_vinculado
                from act_cargos 
                where codigo_cargo=nom_empleados.codigo_cargo),'N'), codigo_empleado 
        into Lv_Es_Vinculado, ln_codigo_empleado
        from nom_empleados 
        where codigo_socio=pn_codigo_socio;
      EXCEPTION WHEN OTHERS THEN 
        Lv_Es_Vinculado:='N';
      end;
      
      if Lv_Es_Vinculado = 'N' then
        select count(*) 
        into Ln_existeVinculado
        from CONF_USUARIOS_VINCULA_RIESGOS
        where codigo_socio=pn_codigo_socio;
        
        if Ln_existeVinculado > 0 then
          Lv_Es_Vinculado:='S';
        end if;
      end if;
    end if;*/
    
    P_VALIDA_SOCIO_VINCULADO(pn_codigo_socio,--     in number,
                             lv_vinculado,--        out varchar2,
                             lv_tipo_vinculado,--   out varchar2,
                             pv_error --            out varchar2
                             );
    if pv_error is null then
      Lv_Es_Vinculado:=lv_vinculado;
    else
      return;
    end if;
    
      OPEN C_CONSULTA FOR 
        /*select s.codigo_socio,  s.mcli_numero_id,s.mcli_apellido_pat || ' ' ||s.mcli_apellido_mat || ' ' || s.mcli_nombres nombres_socio,
              (select case when count(*) = 0 then 'N' else 'S' end 
              from CONF_USUARIOS_VINCULA_RIESGOS
              where codigo_socio=s.codigo_socio)es_vinculado,
              (select tipo_cargo
              from CONF_USUARIOS_VINCULA_RIESGOS
              where codigo_socio=s.codigo_socio)tipo_cargo
        from socios s
        where codigo_socio=pn_codigo_socio;*/
        SELECT p.codigo_persona        as codigo_socio,  
               p.numero_identificacion as mcli_numero_id, 
               case when p.codigo_tipo_persona = 1 then pn.apellido_paterno|| ' ' ||pn.apellido_materno|| ' ' ||pn.nombres 
               else pnn.razon_social end as nombres_socio,
                 
             /*( select case when count(*) = 0 then 'N' else 'S' end 
               from conf_usuarios_vincula_riesgos
               where codigo_socio = p.codigo_persona 
             ) as es_vinculado,*/
             
             Lv_Es_Vinculado es_vinculado,
              case when Lv_Es_Vinculado='S' then 1 else null end tipo_cargo,
             
             /*( select tipo_cargo
               from conf_usuarios_vincula_riesgos
               where codigo_socio = p.codigo_persona
             ) as tipo_cargo,*/
             
             Ln_existeVinculado existe_vinculado,
             
             nvl((select tipo_cargo
              from CONF_USUARIOS_VINCULA_RIESGOS
              where codigo_socio=p.codigo_persona),1)tipo_cargo_vin,
              
              (select tiene_cupo_credito_individual
            from CONF_USUARIOS_VINCULA_RIESGOS
            where codigo_socio=p.codigo_persona)tiene_cupo_credito_individual,
            (select valor_cupo_credito_individual
            from CONF_USUARIOS_VINCULA_RIESGOS
            where codigo_socio=p.codigo_persona)valor_cupo_credito_individual
             
        FROM VIMACOOP.pers_personas p
             left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
             left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.codigo_persona = pn_codigo_socio;        
        
  EXCEPTION WHEN OTHERS THEN 
        PV_ERROR:='-PK_VINCULADOS.P_DATOS_SOCIO_VINCULADO- Error general: ' || sqlerrm;
        return;    
  END P_DATOS_SOCIO_VINCULADO;  

  --=============================================
  --=============================================
  PROCEDURE P_ACT_CUPOCRED_VINCULADO_RI ( Pv_Accion              in varchar2,
                                          Pn_codigo_usuario      in number,
                                          Pn_CodigoSocio         in number,
                                          pv_tiene_cupoCred_Ind  in varchar2,
                                          pn_ValorCupoCred_ind   in number,
                                          Pv_CodigoError         in out varchar2)
  IS
      Ln_Existe varchar2(1):='N';
  BEGIN
      IF PV_ACCION='GRABAR' THEN 
         
         --Valida permisos
         p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                    'ADM_USUARIOS_RIESGO', --pv_codigo_opcion
                                    'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                     Pv_CodigoError);
         if Pv_CodigoError is not null then 
            return;
         end if;
         --fin validacion permisos
               
          begin    
            select 'S' 
            into Ln_Existe
            from CONF_USUARIOS_VINCULA_RIESGOS
            where codigo_socio=Pn_CodigoSocio;
          exception when no_data_found then
            Ln_Existe:='N';
          end;  

          if Ln_Existe='S' then
            update CONF_USUARIOS_VINCULA_RIESGOS
            set TIENE_CUPO_CREDITO_INDIVIDUAL=pv_tiene_cupoCred_Ind, VALOR_CUPO_CREDITO_INDIVIDUAL=pn_ValorCupoCred_ind
            where codigo_socio=Pn_CodigoSocio;
            
            insert into CONF_USU_VINCULA_RIESGOS_AUDI
            select codigo_socio, mcli_numero_id, Pn_codigo_usuario, tipo_cargo, SYSDATE, 
                   'ACTUALIZADO',1,TIENE_CUPO_CREDITO_INDIVIDUAL,VALOR_CUPO_CREDITO_INDIVIDUAL
            from conf_usuarios_vincula_riesgos   
            where codigo_socio=Pn_CodigoSocio;
          end if;   
      END IF;

  EXCEPTION WHEN OTHERS THEN 
      Pv_CodigoError:='-PK_VINCULADOS.P_ACT_CUPOCRED_VINCULADO_RI- Error general. ' || sqlerrm;
      return;       
  END P_ACT_CUPOCRED_VINCULADO_RI;
  
end PK_VINCULADOS;
/
