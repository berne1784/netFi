
-------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 15-SEPTIEMBRE-2022
-- Cambios: Se agrego un nuevo procedimiento, y campos MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS
-------------------------------------------------------------------------------

/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS
*									DECLARACION									
*---------------------------------------------------------------------------------*/

/**
* Se modifica la declaracion de siguiente procedimiento P_GRABAR_TRANSA_RECAUDACION
*/
PROCEDURE P_GRABAR_TRANSA_RECAUDACION(  pv_acccion  in varchar2,
                                            pv_secuencia_pago           in varchar2,
                                            pv_tipo_id                  in varchar2,
                                            pv_id_contribuyente         in varchar2,
                                            pv_nombre_contribuyente     in varchar2,
                                            pv_es_socio                 in varchar2,
                                            pn_codigo_socio             in number,
                                            pn_porcentaje_iva           in number,
                                            pn_total_rubros             in number,
                                            pn_comision                 in number,
                                            pn_total_pagar              in number,
                                            pn_codigo_movimiento        in number,
                                            pn_codigo_movimiento_ot     in number,                                            
                                            pv_autorizacion             in varchar2,
                                            pn_codigo_empresa           in number,
                                            pn_codigo_sucursal          in number,
                                            pn_codigo_agencia           in number,
                                            pn_codigo_usuario           in number,       
                                            pv_nombre_maquina           in varchar2,
                                            pv_plataforma               in varchar2,
                                            pv_telefono                 in varchar2,
                                            pv_e_mail                   in varchar2,
                                            pv_observaciones_anula      in varchar2,
                                            pv_secuencia                in varchar2,
                                            pn_codigo_ip                in number,
                                            pn_entidad                  in number,
                                            pn_canal                    in varchar2,
                                            pn_forma_pago               in varchar2,
                                            pn_codigo_movimiento_cre    in number,
                                            pn_secuencial_entidad    in varchar2,
                                            pn_id_propietario           in varchar2,
                                            pn_nombre_propietario       in varchar2,
                                            pn_codigo_debito            in number,
                                        	pv_tipo_pago       			in varchar2,
                                        	pn_Cuen_Numero_Cuenta		in number,
                                            pv_error                    out varchar2);
											
											
/*
* Se agrega un nuevo procedimiento
*/											
											
PROCEDURE P_CARGAR_DATOS_SOLI(PV_NUMERO_CEDULA   IN  VARCHAR2,
                                C_DATOS            out ref_cursor,
                                Pv_error           out varchar2);  											
											
											
/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS
*									CUERPO									
*---------------------------------------------------------------------------------*/

/*
* Remplazar el siguiente procedimiento P_GRABAR_TRANSA_RECAUDACION
*/

--============================================================================================  
   --Descripcion: Se guarda el pago en la tabla MDT_TRANSA_RECAUDACION que es la tabla general.
--=============================================================================================       
      PROCEDURE P_GRABAR_TRANSA_RECAUDACION(pv_acccion                  in varchar2,
                                        pv_secuencia_pago           in varchar2,
                                        pv_tipo_id                  in varchar2,
                                        pv_id_contribuyente         in varchar2,
                                        pv_nombre_contribuyente     in varchar2,
                                        pv_es_socio                 in varchar2,
                                        pn_codigo_socio             in number,
                                        pn_porcentaje_iva           in number,
                                        pn_total_rubros             in number,
                                        pn_comision                 in number,
                                        pn_total_pagar              in number,
                                        pn_codigo_movimiento        in number,
                                        pn_codigo_movimiento_ot     in number,
                                        pv_autorizacion             in varchar2,
                                        pn_codigo_empresa           in number, 
                                        pn_codigo_sucursal          in number,
                                        pn_codigo_agencia           in number,
                                        pn_codigo_usuario           in number,       
                                        pv_nombre_maquina           in varchar2,
                                        pv_plataforma               in varchar2,
                                        pv_telefono                 in varchar2,
                                        pv_e_mail                   in varchar2,
                                        pv_observaciones_anula      in varchar2,
                                        pv_secuencia                in varchar2,
                                        pn_codigo_ip                in number,
                                        pn_entidad                  in number,
                                        pn_canal                    in varchar2,
                                        pn_forma_pago               in varchar2,                                        
                                        pn_codigo_movimiento_cre    in number,
                                        pn_secuencial_entidad       in varchar2,
                                        pn_id_propietario           in varchar2,
                                        pn_nombre_propietario       in varchar2,
                                        pn_codigo_debito            in number,
                                        pv_tipo_pago       			in varchar2,
                                        pn_Cuen_Numero_Cuenta		in number,
                                        pv_error                    out varchar2)
                                   
  IS
    ln_codigo_movimiento            number; 
    lv_estado                       varchar2(1);
    ln_cierre_caja            number; 
    Ld_fechaTransaccion        date:=null;
  BEGIN
    if pv_acccion = 'GRABAR' then
      
    	BEGIN
          select estado
          into lv_estado 
          from coopcrea.CAPTA_CIERRE_RECAUDACION_IP
          where trunc(fecha_sistema_cierre) = trunc(sysdate) 
          and estado = 'C'
          and codigo_ip = pn_codigo_ip;
        exception when no_data_found then
          lv_estado:='';
        end;    
       
       BEGIN
          select CIERRE_CAJA
          into ln_cierre_caja 
          from MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD 
          where id_entidad = pn_codigo_ip;
        exception when no_data_found then
          ln_cierre_caja:='';
        end;
       /*
       IF ln_cierre_caja = 1 and pn_codigo_ip='102' THEN 
       	if lv_estado = 'C' then
          pv_error := 'No se puede realizar la recaudacion debido a que se realizo el cierre.';
          return;
        end if;
       END IF; 
      */
      if lv_estado IN ('C','G') then
        Ld_fechaTransaccion:=trunc(sysdate+1);
      else
        Ld_fechaTransaccion:= sysdate;
      end if;
      
      begin 
        insert into MDT_TRANSA_RECAUDACION 
               values (pv_secuencia_pago,--       VARCHAR2(10) not null,
                       pv_tipo_id,--              VARCHAR2(1),
                       pv_id_contribuyente,--     VARCHAR2(13),
                       pv_nombre_contribuyente,-- VARCHAR2(70),
                       pv_es_socio,--             VARCHAR2(1),
                       pn_codigo_socio,--         NUMBER(13),
                       pn_porcentaje_iva,--       NUMBER(16,2),
                       pn_total_rubros,--         NUMBER(16,2),
                       pn_comision,--             NUMBER(16,2),
                       pn_total_pagar,--          NUMBER(16,2),10
                       pn_codigo_movimiento,--    NUMBER(15) not null,
                       pn_codigo_movimiento_ot,-- NUMBER(15),                      
                       pv_autorizacion,--         VARCHAR2(50),
                       pn_codigo_empresa,--       NUMBER(4),
                       pn_codigo_sucursal,--      NUMBER(4),
                       pn_codigo_agencia,--       NUMBER(4),
                       pn_codigo_usuario,--       NUMBER(5),
                       pv_nombre_maquina,--       VARCHAR2(100),
                       pv_plataforma,--           VARCHAR2(1),
                       sysdate,-- fecha_registro       DATE,20
                       pv_telefono,--             VARCHAR2(15),
                       pv_e_mail, --               VARCHAR2(20)
                       null,--codigo_movi_reverso  NUMBER(15),
                       null,--codigo_suc_anula,--     NUMBER(4),
                       null,--codigo_usu_anula,--     NUMBER(5),
                       null,--autorizacion_anula --  VARCHAR2(50)
                       null,--pv_secuencia,--secuencia_anula      VARCHAR2(10),
                       null, --observaciones_anula 28
                       'N',
                       null,
                       pn_entidad,
                       pn_canal,
                       pn_forma_pago,
                       pn_codigo_movimiento_cre,
                       pn_secuencial_entidad,
                       pn_id_propietario,
                       pn_nombre_propietario,
                       Ld_fechaTransaccion,
                       pn_codigo_debito,
                       pv_tipo_pago,
                       pn_Cuen_Numero_Cuenta);
      exception when others then
        pv_error:='Error al momento de guardar la informacion del pago(TRANSACCIONES)' || sqlerrm;
        return;
      end;
      
    else--REVERSO
      begin--Actualizamos los datos del reverso
        update MDT_TRANSA_RECAUDACION
        set codigo_movi_reverso = pn_codigo_movimiento,--  NUMBER(15),
            codigo_suc_anula = pn_codigo_sucursal,--     NUMBER(4),
            codigo_usu_anula = pn_codigo_usuario,--     NUMBER(5),
            secuencia_anula = pv_secuencia_pago,
            observaciones_anula = pv_observaciones_anula,
            estado = 'R',
            fecha_anula = sysdate
        where secuencia_pago = pv_secuencia;
      exception when others then
        pv_error:='Error al momento de actualizar la informacion del pago(TRANSACCIONES)' || sqlerrm;
        return;
      end;
      
      begin--recuperamos el codigo del movimiento para eliminar le registro del SRP 
        select codigo_movimiento
        into ln_codigo_movimiento 
        from MDT_TRANSA_RECAUDACION
        where secuencia_pago = pv_secuencia;
      exception when others then
        pv_error:='Error al momento de obtener el codigo para la anulacion del pago' || sqlerrm;
        return;
      end;
      
      if ln_codigo_movimiento is null then
        pv_error:='No existe el codigo de movimiento para anular el pago.';
        return;
      end if;
      
      begin
        delete from coopcrea.CAPTA_SRP_TRANSACCIONES
        where codigo_movimiento = ln_codigo_movimiento
        and codigo_ip = pn_codigo_ip;
      exception when others then
        pv_error:='Error al momento de eliminar el registro SRP' || sqlerrm;
        return;
      end;                         
    end if;--GRABAR
            
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error generar al Guardar la informacion del pago(TRANSACCIONES)' || sqlerrm;
  END P_GRABAR_TRANSA_RECAUDACION; 
  
  
  
  /**
  * Cambiar el cuerpo del siguiente procedimiento
  **/
  
  --=============================================================================
 -- Descripcion: Obtiene datos importantes para hacer la impresion del comprobante
 --=============================================================================
 
  PROCEDURE P_CONSULTA_PAGOS_IMPRESION(pv_secuencia_pago    in varchar2,
                                       C_CABECERA           out ref_cursor,
                                       C_DETALLE            out ref_cursor,
                                       pv_error             out  varchar2)
  IS
  BEGIN

      OPEN C_CABECERA FOR
        select tr.id_contribuyente, tr.nombre_contribuyente,tr.autorizacion, tr.es_socio,tr.codigo_socio,
               tr.porcentaje_iva,tr.telefono,tr.e_mail,
               tr.total_rubros, tr.comision, tr.total_pagar, tr.fecha_registro,
               tr.codigo_usuario, usu_apellidos || ' ' || usu_nombres nombre_usuario,
               da.cedula_realiza_transa,da.nombre_realiza_transa, tr.TIPO_PAGO, tr.CUENTA_DEBITO,
               tr.ID_PROPIETARIO, tr.NOMBRE_PROPIETARIO
        from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION tr, 
             COOPCREA.sifv_usuarios_sistema us,
             COOPCREA.CAPTA_TRANSA_DATOS_ADIC da 
        where tr.secuencia_pago = pv_secuencia_pago
        and tr.codigo_usuario = us.codigo_usuario
        and tr.codigo_movimiento = da.codigo_movimiento;
   
      
      OPEN C_DETALLE FOR
        select rp.*
        from MDT_PAGOSERVICIOS.MDT_RUBRO_PAGADO rp
        where rp.secuencia_pago=pv_secuencia_pago
        order by rp.num_registro; 
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:='Error al obtener los datos de la impresi&oacute;n' || sqlerrm;
  END P_CONSULTA_PAGOS_IMPRESION;
  
  /*
  * Se agrega el cuerpo del nuevo procedimiento
  */
  
--===========================================================================
 --Descripcion: Se agrega un nuevo procedimiento para sacar informacion del socio en el registro civil
--=========================================================================== 
   
 PROCEDURE P_CARGAR_DATOS_SOLI(PV_NUMERO_CEDULA   IN  VARCHAR2,
                                C_DATOS            out ref_cursor,
                                Pv_error           out varchar2)
  IS

  BEGIN    
      OPEN C_DATOS FOR 
      SELECT  *
      from coopcrea.SOCIOS_CONSULTA_REG_CIVIL RC
      where numero_cedula=PV_NUMERO_CEDULA
      and fecha_consulta=(select max(fecha_consulta) from coopcrea.socios_consulta_reg_civil where numero_cedula=PV_NUMERO_CEDULA);                    

  EXCEPTION WHEN OTHERS THEN 
      pv_error:='Error al consultar Registro Civil : ' || sqlerrm;
      return;
  END P_CARGAR_DATOS_SOLI;   