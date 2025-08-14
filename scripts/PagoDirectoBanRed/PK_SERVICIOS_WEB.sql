--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 20-JULIO-2022
-- Descripcion: Se modifica procedimientos para el pago de BanRed
--------------------------------------------------------------------------------


--===========================================================================================================================
--
-- CUERPO PK_SERVICIOS_WEB.P_GRABA_CUENTA_DEST_TR_EXT
-- Modificar el procedimiento P_GRABA_CUENTA_DEST_TR_EXT las siguientes lineas en el cuerpo 
--===========================================================================================================================

  PROCEDURE P_GRABA_CUENTA_DEST_TR_EXT(PV_OPCION                    IN VARCHAR2,
                                       PN_CODIGO_SOCIO_ORIGEN       IN NUMBER, --CODIGO DEL SOCIO QUE TRANSFIERE
                                       PV_TIPO                      IN VARCHAR2, --C=CUENTA, T=TARJETA DE CREDITO
                                       PV_ALIAS_CUENTA_DESTINO      IN VARCHAR2, --NOMBRE LA CUENTA DESTINO DE LA TRANSF
                                       PV_TIPO_INSTFINAN_DESTINO    IN VARCHAR2, 
                                       PV_NOMBRE_INSTFINAN_DESTINO  IN VARCHAR2, 
                                       PV_NOMBRE_BENEF_DESTINO      IN VARCHAR2, 
                                       PV_TIPOID_BENEF_DESTINO      IN VARCHAR2, 
                                       PV_NUMEROID_BENEF_DESTINO    IN VARCHAR2, 
                                       PV_TIPOCTA_BENEF_DESTINO     IN VARCHAR2, 
                                       PV_NUMEROCTA_BENEF_DESTINO   IN VARCHAR2, 
                                       PV_E_MAIL                    IN VARCHAR2,
                                       Pv_numero_cuenta_finan       IN VARCHAR2,
                                       Pn_numero_id                 in number,
                                       PV_ERROR                     out varchar2)
  IS
      ln_existe_cuenta     number:=0;
      ln_numero_id         number:=0;
      ln_valida_mail       number:=0;
      Lv_habilitado        varchar2(1):='N';
  BEGIN   

      --Valida mail
      ln_valida_mail:=f_valida_email(PV_E_MAIL);
      if ln_valida_mail=0 then
         pv_error:='El formato del E-MAIL es incorrecto....!!! ';
         return;
      end if;
      --valida documento de identificacion
      if PV_TIPOID_BENEF_DESTINO in ('C','R') then 
          begin
              p_valida_cedula_ruc(PV_NUMEROID_BENEF_DESTINO,
                                  Lv_habilitado,
                                  pv_error);
              
              IF PV_ERROR IS NOT NULL THEN 
                 pv_error:='Error al validar el numero de identificacion.. revice la informaci&oacute;n.';
                 RETURN;
              END IF;
              
              if lv_habilitado='N' then 
                 pv_error:='Numero de Identificacion del Beneficiario esta incorrecto...';
                 return;
              end if;
          end;      
      end if;        
          
      IF PV_OPCION='N' then 
          --verfica que aun no exista creada la cuenta indicada.
          select count(*)
          into ln_existe_cuenta
          from CAPTA_CUENTAS_TRANSF_WEB_EXT
          where codigo_socio_Origen=Pn_codigo_socio_origen
          and NUMEROCTA_BENEF_DESTINO=PV_NUMEROCTA_BENEF_DESTINO
          and tipocta_benef_destino=PV_TIPOCTA_BENEF_DESTINO;      

          if ln_existe_cuenta>0 then 
             pv_error:='La cuenta ingresada ya se encuentra registrada.. ';
             return;
          end if;
          
          --genera el nuevo numero de id para la cuenta.
          select nvl(MAX(ID),0)+1
          into ln_numero_id 
          from capta_cuentas_transf_web_ext
          where codigo_socio_origen=Pn_codigo_socio_origen;
          begin                          
              insert into capta_cuentas_transf_web_ext values (Pn_codigo_socio_origen, 
                                                               PV_TIPO,
                                                               Pv_alias_cuenta_destino, 
                                                               Pv_tipo_instfinan_destino, 
                                                               Pv_nombre_instfinan_destino, 
                                                               Pv_nombre_benef_destino, 
                                                               Pv_tipoid_benef_destino, 
                                                               Pv_numeroid_benef_destino, 
                                                               Pv_tipocta_benef_destino, 
                                                               Pv_numerocta_benef_destino, 
                                                               Pv_e_mail,
                                                               Pv_numero_cuenta_finan,
                                                               ln_numero_id,
                                                               sysdate, null);
                 insert into audi_capta_cuen_trans_web_ext values (Pn_codigo_socio_origen, 
                                                               PV_TIPO,
                                                               Pv_alias_cuenta_destino, 
                                                               Pv_tipo_instfinan_destino, 
                                                               Pv_nombre_instfinan_destino, 
                                                               Pv_nombre_benef_destino, 
                                                               Pv_tipoid_benef_destino, 
                                                               Pv_numeroid_benef_destino, 
                                                               Pv_tipocta_benef_destino, 
                                                               Pv_numerocta_benef_destino, 
                                                               Pv_e_mail,
                                                               Pv_numero_cuenta_finan,
                                                               ln_numero_id,
                                                               sysdate,
                                                               'I', null);
           exception when others then 
               if SQLCODE=-1 then --error primary key
                 PV_ERROR:='Ya existe registrada una cuenta destino con el nombre: ' || Pv_alias_cuenta_destino; 
               else
                 PV_ERROR:='-PK_SERVICIOS_WEB.P_GRABA_CUENTA_DEST_Tr_Ext- Error al guardar cuenta destino para transf. interna ' || sqlerrm;
               end if;
           end;
      END IF; 

      --modifica cuentas
      IF PV_OPCION='M' then 
          --primero elimina la cuenta existente
          delete from CAPTA_CUENTAS_TRANSF_WEB_EXT
          where codigo_socio_Origen=Pn_codigo_socio_origen
          and id=Pn_numero_id;
          
          --verfica que aun no exista creada la cuenta indicada.
          select count(*)
          into ln_existe_cuenta
          from CAPTA_CUENTAS_TRANSF_WEB_EXT
          where codigo_socio_Origen=Pn_codigo_socio_origen
          and NUMEROCTA_BENEF_DESTINO=PV_NUMEROCTA_BENEF_DESTINO
          and tipocta_benef_destino=PV_TIPOCTA_BENEF_DESTINO;      

          if ln_existe_cuenta>0 then 
             pv_error:='La cuenta ingresada ya se encuentra registrada.. ';
             return;
          end if;
          
          begin                          
              insert into capta_cuentas_transf_web_ext values (Pn_codigo_socio_origen, 
                                                               PV_TIPO,
                                                               Pv_alias_cuenta_destino, 
                                                               Pv_tipo_instfinan_destino, 
                                                               Pv_nombre_instfinan_destino, 
                                                               Pv_nombre_benef_destino, 
                                                               Pv_tipoid_benef_destino, 
                                                               Pv_numeroid_benef_destino, 
                                                               Pv_tipocta_benef_destino, 
                                                               Pv_numerocta_benef_destino, 
                                                               Pv_e_mail,
                                                               Pv_numero_cuenta_finan,
                                                               Pn_numero_id,
                                                               sysdate, null);
             insert into audi_capta_cuen_trans_web_ext values (Pn_codigo_socio_origen, 
                                                               PV_TIPO,
                                                               Pv_alias_cuenta_destino, 
                                                               Pv_tipo_instfinan_destino, 
                                                               Pv_nombre_instfinan_destino, 
                                                               Pv_nombre_benef_destino, 
                                                               Pv_tipoid_benef_destino, 
                                                               Pv_numeroid_benef_destino, 
                                                               Pv_tipocta_benef_destino, 
                                                               Pv_numerocta_benef_destino, 
                                                               Pv_e_mail,
                                                               Pv_numero_cuenta_finan,
                                                               ln_numero_id,
                                                               sysdate,
                                                               'M', null);
           exception when others then 
               if SQLCODE=-1 then --error primary key
                 PV_ERROR:='Ya existe registrada una cuenta destino con el nombre: ' || Pv_alias_cuenta_destino; 
               else
                 PV_ERROR:='-PK_SERVICIOS_WEB.P_GRABA_CUENTA_DEST_Tr_Ext- Error al guardar cuenta destino para transf. interna ' || sqlerrm;
               end if;
           end;
      END IF; 

      --Elimina cuenta
      IF PV_OPCION='E' then 
          --primero elimina la cuenta existente
          begin
             insert into audi_capta_cuen_trans_web_ext 
            select vv.codigo_socio_origen,
           vv.tipo,
           vv.alias_cuenta_destino,
           vv.tipo_instfinan_destino,
           vv.nombre_instfinan_destino,
           vv.nombre_benef_destino,
           vv.tipoid_benef_destino,
           vv.numeroid_benef_destino,
           vv.tipocta_benef_destino,
           vv.numerocta_benef_destino,
           vv.e_mail,
           vv.cuenta_corriente,
           vv.id,
           vv.fecha_sistema,'E', null
        from coopcrea.CAPTA_CUENTAS_TRANSF_WEB_EXT vv
                    where codigo_socio_Origen=Pn_codigo_socio_origen
                    and id=Pn_numero_id;
                    
          delete from CAPTA_CUENTAS_TRANSF_WEB_EXT
            where codigo_socio_Origen=Pn_codigo_socio_origen
            and id=Pn_numero_id;
            
          exception when others then 
            pv_error:='No se puede eliminar cuenta indicada.. ' || sqlerrm;
            return;
          end;
      END IF;
      
  EXCEPTION WHEN OTHERS THEN
      PV_ERROR:='-PK_SERVICIOS_WEB.P_GRABA_CUENTA_DEST_TR_EXT- Error general.. ' || sqlerrm; 
  END P_GRABA_CUENTA_DEST_TR_EXT;  


