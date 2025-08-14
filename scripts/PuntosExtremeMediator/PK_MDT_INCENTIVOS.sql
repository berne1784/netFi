--------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 27-septiembre-2022
-- Descripcion: Se crea paquete para la asignacion de puntos cuando se use ExtremeMediator
--------------------------------------------------------------------------------
grant insert on SIFV_AUDI_TRANSA_WEB_APP to mdt_pagoservicios;
grant execute  on f_nombre_socio to mdt_pagoservicios;
grant update on SIFV_AUDI_TRANSA_WEB_APP to mdt_pagoservicios;
grant select  on SEC_MNF_TRANSACCIONES to mdt_pagoservicios;
grant insert on MNF_TRANSACCIONES to mdt_pagoservicios;
grant select on mnf_transacciones to mdt_pagoservicios;


/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_INCENTIVOS
*									DECLARACION									
*---------------------------------------------------------------------------------*/



create or replace PACKAGE PK_MDT_INCENTIVOS
AS
 --===================================================================================================
 --Descripcion: Grabar en tabla de auditoria
 --===================================================================================================

 PROCEDURE P_GUARDA_AUDITORIA(PV_SERVICIO           IN VARCHAR2,
                               PV_PLATAFORMA        IN VARCHAR2,
                               PV_CODIGO_MAQUINA    IN VARCHAR2,
                               PN_CODIGO_SOCIO      IN NUMBER,
                               PN_NUMERO_CUENTA     IN NUMBER,
                               PN_CODIGO_PRODUCTO   IN NUMBER,
                               PV_SECUENCIA_PAGO 	IN VARCHAR2,
                               PV_CODIGO_REFERENCIA IN VARCHAR2,   
                               Pv_error             out varchar2);
                               
 --===================================================================================================
 --Descripcion: Asignacion de puntos
 --===================================================================================================

    PROCEDURE P_GENERA_PUNTOS_WEB_APP(PD_FECHA        IN DATE,
                                      PN_CODIGO_SOCIO IN NUMBER,
                                      PV_ERROR        OUT VARCHAR2);
                                     
 --===================================================================================================
 --Descripcion: Mantenimiento en la tabla para asignacion de puntos
 --===================================================================================================  
  
      PROCEDURE P_MANT_TRANSA(PV_ACCION              IN OUT VARCHAR2, --GRABAR, ELIMINAR
                            PN_CODIGO_SOCIO        IN NUMBER,
                            PN_CODIGO_INCEN        IN NUMBER,
                            PV_NUM_COMPRO          IN VARCHAR2,
                            PD_FECHA_TRANSA        DATE,
                            PV_INGRESO_EGRESO      IN VARCHAR2,
                            PN_TOTAL_TRANSACCION   IN NUMBER,
                            PV_OBERVACIONES        IN VARCHAR2,
                            PN_CODIGO_EMPRESA      IN NUMBER,
                            PN_CODIGO_SUCURSAL     IN NUMBER,
                            PN_CODIGO_USUARIO      IN NUMBER,
                            PV_CODIGO_MAQUINA      IN VARCHAR2,
                            PN_SALDO_TRANSA        IN NUMBER, --en este parametro viene la sucursal en la que va retirar el premio
                            PN_USUARIO_ELIMINA     IN NUMBER,
                            PD_FECHA_ELIMINA       IN DATE,
                            PV_MOVI_ESTADO         IN VARCHAR,
                            PN_CODIGO_OBSEQUIO     IN NUMBER,
                            PN_CODIGO_MOVI         IN OUT NUMBER,                
                            PV_MENSAJE             OUT VARCHAR2,
                            PV_ERROR               OUT VARCHAR2);        
                           
 --===================================================================================================
 --Descripcion: Guarda datos cuando no se realiza alguna asignacion de puntos
 --===================================================================================================  
                            
 PROCEDURE P_GUARDA_AUDITORIA_ERROR(PV_SECUENCIA_PAGO 	IN VARCHAR2,
 							   PV_DESCRIPCION_ERROR 	IN VARCHAR2,
 							   PV_IDENTIDAD          	IN VARCHAR2,
                               PV_DISPOSITIVO        	IN VARCHAR2,                               
                               PN_CODIGO_SOCIO      IN NUMBER,
                               PN_NUMERO_CUENTA     IN NUMBER,
                               PV_CODIGO_REFERENCIA IN VARCHAR2,
                               PV_ESTADO   			IN VARCHAR2,                               
                               PV_PLATAFORMA		IN VARCHAR2,   
                               Pv_error             out varchar2);
                               
--===================================================================================================
 --Descripcion: Grabar en tabla de auditoria
 --===================================================================================================

 PROCEDURE P_GUARDA_AUDITORIA_TRANSFERENCIA(PV_SERVICIO          IN VARCHAR2,
                               PV_PLATAFORMA        IN VARCHAR2,
                               PV_CODIGO_MAQUINA    IN VARCHAR2,
                               PN_CODIGO_SOCIO      IN NUMBER,
                               PN_NUMERO_CUENTA     IN NUMBER,
                               PN_CODIGO_PRODUCTO   IN NUMBER,
                               PV_SECUENCIA_PAGO 	IN VARCHAR2,
                               PV_CODIGO_REFERENCIA IN VARCHAR2,   
                               Pv_error             out varchar2);                              
                               
--===================================================================================================
 --Descripcion: Asignacion de puntos para transferencias
 --===================================================================================================

 PROCEDURE P_GENERA_PUNTOS_WEB_APP_TRANSFER(PD_FECHA        IN DATE,
                                      PN_CODIGO_SOCIO IN NUMBER,
                                      PV_ERROR        OUT VARCHAR2);                               
--===================================================================================================
 --===================================================================================================                            
END PK_MDT_INCENTIVOS;


/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_INCENTIVOS
*									CUERPO									
*---------------------------------------------------------------------------------*/

create or replace PACKAGE BODY PK_MDT_INCENTIVOS
AS
 --===================================================================================================
 --Descripcion: Grabar en tabla de auditoria
 --===================================================================================================

 PROCEDURE P_GUARDA_AUDITORIA(PV_SERVICIO          IN VARCHAR2,
                               PV_PLATAFORMA        IN VARCHAR2,
                               PV_CODIGO_MAQUINA    IN VARCHAR2,
                               PN_CODIGO_SOCIO      IN NUMBER,
                               PN_NUMERO_CUENTA     IN NUMBER,
                               PN_CODIGO_PRODUCTO   IN NUMBER,
                               PV_SECUENCIA_PAGO 	IN VARCHAR2,
                               PV_CODIGO_REFERENCIA IN VARCHAR2,   
                               Pv_error             out varchar2)
  IS
		 lv_codigo_movimiento               varchar2(10):=null;
  BEGIN  
	  
	    begin
           select mtr.CODIGO_MOVIMIENTO
          into lv_codigo_movimiento
           from MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr
           where mtr.SECUENCIA_PAGO =PV_SECUENCIA_PAGO;
       --    and fecha_salida is null;
         exception when others then
           Pv_error:='Error al obtener codigo movimiento del socio';
          return;
         end; 
	  
       insert into COOPCREA.SIFV_AUDI_TRANSA_WEB_APP 
       (SERVICIO, PLATAFORMA, ID_DISPOSITIVO, CODIGO_SOCIO, CUENTA_ORIGEN, PRODUCTO_ORIGEN, CODIGO_MOVIMIENTO, CODIGO_REFERENCIA, FECHA_SISTEMA, ESTADO)
       values (
       PV_SERVICIO, --'RECARGAS' 
       PV_PLATAFORMA, --pv_plataforma,
       PV_CODIGO_MAQUINA, --pv_codigo_maquina, 
       PN_CODIGO_SOCIO, 
       PN_NUMERO_CUENTA,
       PN_CODIGO_PRODUCTO,
       lv_codigo_movimiento,
       PV_CODIGO_REFERENCIA,  --es el numero de la transferencia.
       sysdate,
       'N' --NO EJECUTADO LA CARGA DE PUNTOS
       );
       --agregado el 5/10/2021 por MV. 
       P_GENERA_PUNTOS_WEB_APP(TRUNC(SYSDATE), PN_CODIGO_SOCIO,PV_ERROR);
       if pv_error is not null then
          return;
       end if;  
        
     
      
      
  EXCEPTION WHEN OTHERS THEN 
      pv_error:='-PK_SERVICIOS_WEB.P_GUARDA_AUDITORIA- Error al tratar de guardar datos para auditoria. ' || sqlerrm;
      return;
  END P_GUARDA_AUDITORIA;
 
 --===================================================================================================
 --Descripcion: Asignacion de puntos
 --===================================================================================================

    PROCEDURE P_GENERA_PUNTOS_WEB_APP(PD_FECHA        IN DATE,
                                      PN_CODIGO_SOCIO IN NUMBER,
                                      PV_ERROR        OUT VARCHAR2) -- ERROR QUE DEVUELVE EL PAQUETE  
    IS

         Lv_observaciones        varchar2(1000):=null;
         Lv_accion               varchar2(10):=null;
         Ln_codigo_movi          number:=0;
         ld_fec_ini_mes          date:=null;
         ln_total_transa_mes     number:=0;
         lv_es_empleado          varchar2(1):='N';
         ln_total_puntos         number:=0;
    BEGIN
       --  begin
       --    select 'S'
       --   into lv_es_empleado
       --    from nom_empleados
       --    where codigo_socio=PN_CODIGO_SOCIO
       --    and fecha_salida is null;
       --  exception when others then
       --    lv_es_empleado:='N';
       --  end; 

         FOR APP IN (
             select codigo_socio,servicio,valor,codigo_referencia,codigo_sucursal, count(*) total_movimientos, nvl(sum(total_puntos),0) total_puntos  from (
                select case when valor between 5 and 999999 then 0.5
                end total_puntos,
                tab.*
                from (
                    select --CODIGO_SOCIO,
                    --aqui entran solo los servicios especiales que no se encuentran en capta_transacciones_tn
                    nvl((SELECT mtr.TOTAL_PAGAR FROM MDT_PAGOSERVICIOS.MDT_TRANSA_RECAUDACION mtr WHERE TO_CHAR(mtr.CODIGO_MOVIMIENTO)=TO_CHAR(APP.CODIGO_MOVIMIENTO)),0) VALOR, 
                    APP.*,
                    coopcrea.f_nombre_socio(CODIGO_SOCIO) SOCIO,
                    (select codigo_sucursal from COOPCREA.socios where codigo_socio=app.codigo_socio) codigo_sucursal
                    from coopcrea.SIFV_AUDI_TRANSA_WEB_APP APP
                    where codigo_socio=PN_CODIGO_SOCIO
                    and trunc(fecha_sistema)=TRUNC(sysdate)
                    -- Se comento esta linea para que se agrege puntaje a los DPF con estado = P __ 1/02/2022
                    AND ESTADO='N'
                --    and servicio not in ('ORDEN_RETIRO','AUT.RET.CREDITO','S-TRANSF_SPI','PRECANCELA_AMOVIL','TRANSF_INTERNA','CREDITO_LINEA')
                ) tab
                where nvl(valor,0) >=5
              ) tab1 where plataforma in ('APP','ANDROID','IOS','WEB')
              group by codigo_socio,servicio,valor,codigo_referencia, codigo_sucursal
         ) LOOP
 
              Lv_observaciones:='Asignacion Puntos por: ' || app.servicio || ' valor: ' || app.valor || ' referencia: '
              || app.codigo_referencia || ' fecha: ' || to_char(pd_fecha,'dd/mm/yyyy') || ' Empl: ' || lv_es_empleado;
              
              --if lv_es_empleado='S' then
                -- ln_total_puntos:=round(app.total_puntos/1);
              --else
                -- ln_total_puntos:=app.total_puntos;
              --end if;
			 ln_total_puntos:=app.total_puntos;
			
             Lv_accion:='GRABAR';
              if ln_total_puntos>0 then
                  P_MANT_TRANSA(Lv_accion, --PV_ACCION
                                              APP.CODIGO_SOCIO, -- PN_CODIGO_SOCIO
                                              10, --PN_CODIGO_INCEN
                                              trim(substr(app.codigo_referencia,1,30)), --'PROC.AUTO', --PV_NUM_COMPRO
                                              PD_FECHA, --PD_FECHA_TRANSA
                                              'I', --PV_INGRESO_EGRESO
                                              ln_total_puntos, -- PN_TOTAL_TRANSACCION
                                              Lv_observaciones, --PV_OBERVACIONES
                                              1, --PN_CODIGO_EMPRESA
                                              app.codigo_sucursal, -- PN_CODIGO_SUCURSAL
                                              3, --PN_CODIGO_USUARIO 
                                              'SERVER', --PV_CODIGO_MAQUINA
                                              0, --        IN NUMBER,
                                              null, --PN_USUARIO_ELIMINA
                                              null, --PD_FECHA_ELIMINA
                                              'N', --PV_MOVI_ESTADO
                                              0, --PN_CODIGO_OBSEQUIO
                                              Ln_codigo_movi, --PN_CODIGO_MOVI                
                                              pv_error, --PV_MENSAJE
                                              PV_ERROR
                                              );
                                 if pv_error is not null then
                                    pv_error:='T1. Socio: ' || APP.CODIGO_SOCIO || ' Observ : ' || Lv_observaciones || ' ' || pv_error;
                                    return;
                                 end if;
              end if;    
                            
              --ACTUALIZA EL SERVICIO COMO EJECUTADO LOS PUNTOS agregado el 16/11/2021
              UPDATE COOPCREA.SIFV_AUDI_TRANSA_WEB_APP APP
              SET ESTADO='E'
              WHERE CODIGO_SOCIO=APP.CODIGO_SOCIO
              AND CODIGO_REFERENCIA=APP.CODIGO_REFERENCIA
              AND TRUNC(FECHA_SISTEMA)=TRUNC(SYSDATE)
              AND SERVICIO=APP.SERVICIO
              AND ESTADO='N'; 
             --  Cuando realizamos un insert en DPF se multilpica por el numero de loop, lo cual se debe controlar
             --  en el caso de ser un DPF al primer insert hacemos que se termine el bucle
             EXIT WHEN app.servicio='DPF_SMART';
         END LOOP; 
 
    EXCEPTION WHEN OTHERS THEN
         PV_ERROR:='Error General. ' || SQLERRM;
   END P_GENERA_PUNTOS_WEB_APP; 
   
 --===================================================================================================
 --Descripcion: Mantenimiento en la tabla para asignacion de puntos
 --===================================================================================================  
  
      PROCEDURE P_MANT_TRANSA(PV_ACCION              IN OUT VARCHAR2, --GRABAR, ELIMINAR
                            PN_CODIGO_SOCIO        IN NUMBER,
                            PN_CODIGO_INCEN        IN NUMBER,
                            PV_NUM_COMPRO          IN VARCHAR2,
                            PD_FECHA_TRANSA        DATE,
                            PV_INGRESO_EGRESO      IN VARCHAR2,
                            PN_TOTAL_TRANSACCION   IN NUMBER,
                            PV_OBERVACIONES        IN VARCHAR2,
                            PN_CODIGO_EMPRESA      IN NUMBER,
                            PN_CODIGO_SUCURSAL     IN NUMBER,
                            PN_CODIGO_USUARIO      IN NUMBER,
                            PV_CODIGO_MAQUINA      IN VARCHAR2,
                            PN_SALDO_TRANSA        IN NUMBER, --en este parametro viene la sucursal en la que va retirar el premio
                            PN_USUARIO_ELIMINA     IN NUMBER,
                            PD_FECHA_ELIMINA       IN DATE,
                            PV_MOVI_ESTADO         IN VARCHAR,
                            PN_CODIGO_OBSEQUIO     IN NUMBER,
                            PN_CODIGO_MOVI         IN OUT NUMBER,                
                            PV_MENSAJE             OUT VARCHAR2,
                            PV_ERROR               OUT VARCHAR2)
    IS
       NumTransa            NUMBER(15):=0;
       Ln_Saldo_Disp        number:=0;
       LN_SALDO_TRANSA      NUMBER:=0;
       lv_codigo_producto   varchar2(30):=null;
       lv_mensaje_correo            varchar2(1000);
       lv_nombres_socio            varchar2(1000);
       lv_nombre_premio            varchar2(1000);
       lv_sucursal                 varchar2(1000);
       lv_e_mail                    varchar2(50):=null;
    BEGIN
        IF PV_ACCION='GRABAR' THEN
             --Valida permisos
             COOPCREA.p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                        'I3_MAN_TRANSA_INCENTIVOS', --pv_codigo_opcion
                                        'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                         pv_error);
             if pv_error is not null then
                return;
             end if;
             --fin validacion permisos       
 
              --toma el saldo en incentivos que tiene el socio
              SELECT
              NVL((select sum(total_transaccion)  from coopcrea.mnf_transacciones where codigo_socio=PN_CODIGO_SOCIO and INGRESO_EGRESO='I' AND MOVI_estado='N'),0) -
              NVL((select sum(total_transaccion)  from coopcrea.mnf_transacciones where codigo_socio=PN_CODIGO_SOCIO and INGRESO_EGRESO='E' AND MOVI_estado='N'),0) SALDO_INCENTIVOS
              INTO ln_saldo_disp
              FROM DUAL;     
                                  
              IF PV_INGRESO_EGRESO='E' THEN
                  if PN_TOTAL_TRANSACCION>ln_saldo_disp then
                     PV_ERROR:='No se puede grabar transaccion.. Saldo Total menor al valor de la transaccion..';
                     return;
                  end if;
                  LN_SALDO_TRANSA:=nvl(ln_saldo_disp,0)-PN_TOTAL_TRANSACCION;  
              ELSE --INGRESO
                  LN_SALDO_TRANSA:=nvl(ln_saldo_disp,0)+PN_TOTAL_TRANSACCION;
              END IF;
 
              BEGIN
                 SELECT coopcrea.SEC_MNF_TRANSACCIONES.NEXTVAL INTO NumTransa  FROM DUAL;
                 PN_CODIGO_MOVI := NumTransa;
              END;
 
 
              INSERT INTO 
              COOPCREA.MNF_TRANSACCIONES
              VALUES (
              NumTransa,
              PN_CODIGO_SOCIO,
              PN_CODIGO_INCEN,
              PV_NUM_COMPRO,
              PD_FECHA_TRANSA,
              SYSDATE,
              PV_INGRESO_EGRESO,
              PN_TOTAL_TRANSACCION,
              PV_OBERVACIONES,
              PN_CODIGO_EMPRESA,
              PN_CODIGO_SUCURSAL,
              PN_CODIGO_USUARIO,
              PV_CODIGO_MAQUINA,
              LN_SALDO_TRANSA,
              PN_USUARIO_ELIMINA,
              PD_FECHA_ELIMINA,
              PV_MOVI_ESTADO,
              PN_CODIGO_OBSEQUIO);
             
              --genera bandeja de entrega de premios, unicamente si es desde la web o la app             
   
        END IF; --GRABAR
       
    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;
       
    END P_MANT_TRANSA;
    --===================================================================================================
 --Descripcion: Guarda datos cuando no se realiza alguna asignacion de puntos
 --===================================================================================================

 PROCEDURE P_GUARDA_AUDITORIA_ERROR(PV_SECUENCIA_PAGO 	IN VARCHAR2,
 							   PV_DESCRIPCION_ERROR 	IN VARCHAR2,
 							   PV_IDENTIDAD          	IN VARCHAR2,
                               PV_DISPOSITIVO        	IN VARCHAR2,                               
                               PN_CODIGO_SOCIO      IN NUMBER,
                               PN_NUMERO_CUENTA     IN NUMBER,
                               PV_CODIGO_REFERENCIA IN VARCHAR2,
                               PV_ESTADO   			IN VARCHAR2,                               
                               PV_PLATAFORMA		IN VARCHAR2,   
                               Pv_error             out varchar2)
  IS
  BEGIN  	  
	  
       insert INTO MDT_PAGOSERVICIOS.MDT_AUDI_INCENTIIVOS       
       values (
       PV_SECUENCIA_PAGO, --'RECARGAS' 
       PV_DESCRIPCION_ERROR,
       PV_IDENTIDAD, --pv_plataforma,
       PV_DISPOSITIVO, --pv_codigo_maquina, 
       PN_CODIGO_SOCIO, 
       PN_NUMERO_CUENTA,
       PV_CODIGO_REFERENCIA,
       sysdate,
       PV_ESTADO,
       PV_PLATAFORMA );
      
       if pv_error is not null then
          return;
       end if;  
        
     
      
      
  EXCEPTION WHEN OTHERS THEN 
      pv_error:='-PK_SERVICIOS_WEB.P_GUARDA_AUDITORIA_ERROR- Error al tratar de guardar datos para auditoria cuando existe error en los puntos. ' || sqlerrm;
      return;
  END P_GUARDA_AUDITORIA_ERROR;
 
 --===================================================================================================
 --===================================================================================================   
  
--===================================================================================================
 --Descripcion: Grabar en tabla de auditoria
 --===================================================================================================

 PROCEDURE P_GUARDA_AUDITORIA_TRANSFERENCIA(PV_SERVICIO          IN VARCHAR2,
                               PV_PLATAFORMA        IN VARCHAR2,
                               PV_CODIGO_MAQUINA    IN VARCHAR2,
                               PN_CODIGO_SOCIO      IN NUMBER,
                               PN_NUMERO_CUENTA     IN NUMBER,
                               PN_CODIGO_PRODUCTO   IN NUMBER,
                               PV_SECUENCIA_PAGO 	IN VARCHAR2,
                               PV_CODIGO_REFERENCIA IN VARCHAR2,   
                               Pv_error             out varchar2)
  IS
		 lv_codigo_movimiento               varchar2(10):=null;
  BEGIN  
	  
	    begin           
           select ctt.codigo_movimiento 
           into lv_codigo_movimiento
           from MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSFP ctt
            where ctt.movi_numero_comprob = PV_SECUENCIA_PAGO
            and ctt.CODIGO_TRANSACCION = 4;
       --    and fecha_salida is null;
         exception when others then
           Pv_error:='Error al obtener codigo movimiento del socio';
          return;
         end; 
	  
       insert into COOPCREA.SIFV_AUDI_TRANSA_WEB_APP 
       (SERVICIO, PLATAFORMA, ID_DISPOSITIVO, CODIGO_SOCIO, CUENTA_ORIGEN, PRODUCTO_ORIGEN, CODIGO_MOVIMIENTO, CODIGO_REFERENCIA, FECHA_SISTEMA, ESTADO)
       values (
       PV_SERVICIO, --'RECARGAS' 
       PV_PLATAFORMA, --pv_plataforma,
       PV_CODIGO_MAQUINA, --pv_codigo_maquina, 
       PN_CODIGO_SOCIO, 
       PN_NUMERO_CUENTA,
       PN_CODIGO_PRODUCTO,
       lv_codigo_movimiento,
       PV_CODIGO_REFERENCIA,  --es el numero de la transferencia.
       sysdate,
       'N' --NO EJECUTADO LA CARGA DE PUNTOS
       );
       P_GENERA_PUNTOS_WEB_APP_TRANSFER(TRUNC(SYSDATE), PN_CODIGO_SOCIO,PV_ERROR);
       if pv_error is not null then
          return;
       end if;  
        
     
      
      
  EXCEPTION WHEN OTHERS THEN 
      pv_error:='-PK_SERVICIOS_WEB.P_GUARDA_AUDITORIA_TRANSFERENCIA- Error al tratar de guardar datos para auditoria en transferencias. ' || sqlerrm;
      return;
  END P_GUARDA_AUDITORIA_TRANSFERENCIA;
  
   --===================================================================================================
 --Descripcion: Asignacion de puntos para transferencias
 --===================================================================================================

    PROCEDURE P_GENERA_PUNTOS_WEB_APP_TRANSFER(PD_FECHA        IN DATE,
                                      PN_CODIGO_SOCIO IN NUMBER,
                                      PV_ERROR        OUT VARCHAR2) -- ERROR QUE DEVUELVE EL PAQUETE  
    IS

         Lv_observaciones        varchar2(1000):=null;
         Lv_accion               varchar2(10):=null;
         Ln_codigo_movi          number:=0;
         ld_fec_ini_mes          date:=null;
         ln_total_transa_mes     number:=0;
         lv_es_empleado          varchar2(1):='N';
         ln_total_puntos         number:=0;
    BEGIN
       --  begin
       --    select 'S'
       --   into lv_es_empleado
       --    from nom_empleados
       --    where codigo_socio=PN_CODIGO_SOCIO
       --    and fecha_salida is null;
       --  exception when others then
       --    lv_es_empleado:='N';
       --  end; 

         FOR APP IN (
             select codigo_socio,servicio,valor,codigo_referencia,codigo_sucursal, count(*) total_movimientos, nvl(sum(total_puntos),0) total_puntos  from (
                select case when valor between 5 and 100 then 0.5
                when valor between 100.01 and 1000 then 1
                when valor between 1000.01 and 10000 then 1.5
                when valor between 10000.01 and 20000 then 2
                when valor between 20000.01 and 999999 then 2.5
                end total_puntos,
                tab.*
                from (
                    select --CODIGO_SOCIO,
                    --aqui entran solo los servicios especiales que no se encuentran en capta_transacciones_tn
                    nvl((SELECT ctt.movi_total_efec FROM MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSFP ctt where TO_CHAR(ctt.codigo_movimiento)=TO_CHAR(APP.CODIGO_MOVIMIENTO)),0) VALOR, 
                    APP.*,
                    coopcrea.f_nombre_socio(CODIGO_SOCIO) SOCIO,
                    (select codigo_sucursal from COOPCREA.socios where codigo_socio=app.codigo_socio) codigo_sucursal
                    from coopcrea.SIFV_AUDI_TRANSA_WEB_APP APP
                    where codigo_socio=PN_CODIGO_SOCIO
                    and trunc(fecha_sistema)=TRUNC(sysdate)
                    -- Se comento esta linea para que se agrege puntaje a los DPF con estado = P __ 1/02/2022
                    AND ESTADO='N'
                --    and servicio not in ('ORDEN_RETIRO','AUT.RET.CREDITO','S-TRANSF_SPI','PRECANCELA_AMOVIL','TRANSF_INTERNA','CREDITO_LINEA')
                ) tab
                where nvl(valor,0) >=5
              ) tab1 where plataforma in ('APP','ANDROID','IOS','WEB')
              group by codigo_socio,servicio,valor,codigo_referencia, codigo_sucursal
         ) LOOP
 
              Lv_observaciones:='Asignacion Puntos por: ' || app.servicio || ' valor: ' || app.valor || ' referencia: '
              || app.codigo_referencia || ' fecha: ' || to_char(pd_fecha,'dd/mm/yyyy') || ' Empl: ' || lv_es_empleado;
              
              --if lv_es_empleado='S' then
                -- ln_total_puntos:=round(app.total_puntos/1);
              --else
                -- ln_total_puntos:=app.total_puntos;
              --end if;
			 ln_total_puntos:=app.total_puntos;
			
             Lv_accion:='GRABAR';
              if ln_total_puntos>0 then
                  P_MANT_TRANSA(Lv_accion, --PV_ACCION
                                              APP.CODIGO_SOCIO, -- PN_CODIGO_SOCIO
                                              10, --PN_CODIGO_INCEN
                                              trim(substr(app.codigo_referencia,1,30)), --'PROC.AUTO', --PV_NUM_COMPRO
                                              PD_FECHA, --PD_FECHA_TRANSA
                                              'I', --PV_INGRESO_EGRESO
                                              ln_total_puntos, -- PN_TOTAL_TRANSACCION
                                              Lv_observaciones, --PV_OBERVACIONES
                                              1, --PN_CODIGO_EMPRESA
                                              app.codigo_sucursal, -- PN_CODIGO_SUCURSAL
                                              3, --PN_CODIGO_USUARIO 
                                              'SERVER', --PV_CODIGO_MAQUINA
                                              0, --        IN NUMBER,
                                              null, --PN_USUARIO_ELIMINA
                                              null, --PD_FECHA_ELIMINA
                                              'N', --PV_MOVI_ESTADO
                                              0, --PN_CODIGO_OBSEQUIO
                                              Ln_codigo_movi, --PN_CODIGO_MOVI                
                                              pv_error, --PV_MENSAJE
                                              PV_ERROR
                                              );
                                 if pv_error is not null then
                                    pv_error:='T1. Socio: ' || APP.CODIGO_SOCIO || ' Observ : ' || Lv_observaciones || ' ' || pv_error;
                                    return;
                                 end if;
              end if;    
                            
              --ACTUALIZA EL SERVICIO COMO EJECUTADO LOS PUNTOS agregado el 16/11/2021
              UPDATE COOPCREA.SIFV_AUDI_TRANSA_WEB_APP APP
              SET ESTADO='E'
              WHERE CODIGO_SOCIO=APP.CODIGO_SOCIO
              AND CODIGO_REFERENCIA=APP.CODIGO_REFERENCIA
              AND TRUNC(FECHA_SISTEMA)=TRUNC(SYSDATE)
              AND SERVICIO=APP.SERVICIO
              AND ESTADO='N'; 
             --  Cuando realizamos un insert en DPF se multilpica por el numero de loop, lo cual se debe controlar
             --  en el caso de ser un DPF al primer insert hacemos que se termine el bucle
             EXIT WHEN app.servicio='DPF_SMART';
         END LOOP; 
 
    EXCEPTION WHEN OTHERS THEN
         PV_ERROR:='Error General. ' || SQLERRM;
   END P_GENERA_PUNTOS_WEB_APP_TRANSFER; 
  
------------------------------------------------------------------------------------------------------------------------------
------------------------------------------------------------------------------------------------------------------------------
END PK_MDT_INCENTIVOS;
