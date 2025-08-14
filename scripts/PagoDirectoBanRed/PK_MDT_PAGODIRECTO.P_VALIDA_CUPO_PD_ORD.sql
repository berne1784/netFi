
--------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 21-SEPTIEMBRE-2023
-- Descripcion: Cambio para validar que no se valide monto cuando la trx sea por ventanilla
--------------------------------------------------------------------------------------



-- DECLARACION PAQUETE PK_MDT_PAGODIRECTO.P_VALIDA_CUPO_PD_ORD

--===========================================================================
--Descripcion: Metodo actual para validar cupo
--=========================================================================== 
                           
    PROCEDURE P_VALIDA_CUPO_PD_ORD (PN_CODIGO_SOCIO          IN NUMBER,
	                              PN_CODIGO_PRODUCTO       IN NUMBER,
	                              PN_NUMERO_CUENTA         IN NUMBER,
	                              PN_MONEDA                IN  NUMBER,
	                              PN_VALOR_TRANSF          IN NUMBER,
	                              pv_canal				   IN NUMBER,
	                              Pv_CodigoError           out NUMBER,
	                              Pv_MensajeError           out Varchar2);













-- CUERPO PAQUETE PK_MDT_PAGODIRECTO.P_VALIDA_CUPO_PD_ORD


--===========================================================================
--Descripcion: Metodo actual para validar cupo
--21/09/23 dsinchi: cambio para que en ventanilla no se valide monto 
--===========================================================================                      
    PROCEDURE P_VALIDA_CUPO_PD_ORD (PN_CODIGO_SOCIO          IN NUMBER,
	                              PN_CODIGO_PRODUCTO       IN NUMBER,
	                              PN_NUMERO_CUENTA         IN NUMBER,
	                              PN_MONEDA                IN  NUMBER,
	                              PN_VALOR_TRANSF          IN NUMBER,
	                              pv_canal				   IN NUMBER,
	                              Pv_CodigoError           out NUMBER,
	                              Pv_MensajeError          out Varchar2)
	 IS
       Ln_Cupo                 VARCHAR2(50);
       ln_LimiteTransferencia  number(16,2):=0;
       ln_total_Transf         number(16,2):=0;
       Ln_Existe_ctas          number(10):=0;
      
       Ln_CupoMaximoDia           number(16,2):=0;
       Ln_CupoMaximoTrx           number(16,2):=0;
          
      --Validaciones Servicio Contratado
      ln_LimiteTransfInterbancariaCoop  number(16,2):=0;
      Ln_CupoMaximo                     number(16,2):=0;
    BEGIN
        --VALIDA EL CUPO DE TRANSFERENCIAS POR DIA
      SELECT a.MONTO_TRF INTO Ln_Cupo
      FROM MDT_PAGOSERVICIOS.MDT_SRP_ENTIDAD a
      WHERE a.id_entidad = 103;
     
      ---Montos Banred
      Ln_CupoMaximoTrx := TO_NUMBER(substr(Ln_Cupo, 0, instr(Ln_Cupo, '/') - 1)); --Valor de 15000                                      
      Ln_CupoMaximoDia := TO_NUMBER(substr(Ln_Cupo, instr(Ln_Cupo, '/') + 1)); --Valor de 30000
     
       --Modificado por Adrian 
       --Fecha: 17/02/2023
              
        --verifica si existe configurado el cupo por socio y servicio
      IF pv_canal <> 2 THEN            
        begin
	        SELECT COUNT(*)
            INTO Ln_Existe_ctas
            FROM COOPCREA.socios_servicios_contratados
            WHERE CODIGO_SOCIO=PN_CODIGO_SOCIO
            AND CODIGO_SERVICIO=4 --codigo fijo para tranf. entre socio de la coop.
            AND CODIGO_EMPRESA=1
            AND ESTADO = 'A';
        exception when no_data_found then
            Ln_Existe_ctas:=0;
        end;
	
        if Ln_Existe_ctas<>0 then
            --significa que los cupos los tiene asignado por cuenta y producto.
            begin
              
             SELECT nvl(cupo_maximo,0)
	         INTO Ln_CupoMaximoTrx
	         FROM COOPCREA.socios_servicios_contratados
	         WHERE CODIGO_SOCIO=PN_CODIGO_SOCIO
	         AND CODIGO_SERVICIO=4;
            exception when no_data_found then
                Ln_CupoMaximoTrx:=0;
            end;         	
        end if;
       END IF;
       --Fin Cambio: Validaciones por Servicio Contratado en la Cooperativa
       
      --Valida si tiene cupo maximo o es null
       IF Ln_Existe_ctas<>0 AND Ln_CupoMaximoTrx = 0 THEN 
            Pv_CodigoError :='9000';
       		Pv_CodigoError:='El cupo máximo de transferencia es 0, no puede realizar la transacción';
         	return;
       END IF;

      --totaliza el valor diario de transferencias.
      if Ln_CupoMaximoTrx>0 then
          begin
                select nvl(sum(movi_total_efec),0)
                into ln_total_Transf
                from MDT_PD_CAPTA_TRANSACCIONES_TRANSFP a
                where trunc(movi_fecha_transa)=trunc(sysdate)
                and cuen_numero_cuenta=PN_NUMERO_CUENTA
                and codigo_producto=PN_CODIGO_PRODUCTO
                and CODIGO_TRANSACCION = 4
              and not exists(SELECT 1
                       FROM MDT_PAGOSERVICIOS.MDT_PD_CAPTA_TRANSACCIONES_TRANSFP b
                       where a.cuen_numero_cuenta = b.CUEN_NUMERO_CUENTA
                       and a.MOVI_NUMERO_COMPROB = b.MOVI_NUMERO_COMPROB
                       and instr(upper(b.MOVI_OBSERVAC), 'REV') > 0);
          exception when no_data_found then
                ln_total_Transf:=0;
          end;
      ELSE
         Pv_MensajeError:='El cupo de transferencia para BANRED no configurado';
         return;
      end if;
   
     --Se valida que si el monto contratado por el socio es mayor a $30000 la trx se realiza por SPI
     if Ln_CupoMaximoTrx > Ln_CupoMaximoDia THEN
     	if PN_VALOR_TRANSF > Ln_CupoMaximoDia THEN
         Pv_CodigoError :='9003';
         Pv_MensajeError:='Transaccion por SPI';
         return;
      end if;
     END IF;
   
     --Validaciones BANRED Pago Directo
     ln_LimiteTransferencia:=round(nvl(Ln_CupoMaximoDia,0)-nvl(ln_total_Transf,0),2);
      if PN_VALOR_TRANSF < 1 then
         Pv_CodigoError :='9001';
         Pv_MensajeError:='El cupo de transferencia menor al permitido por transacción (1)';
         return;
      end if;         
     
      if PN_VALOR_TRANSF>ln_LimiteTransferencia then
         Pv_CodigoError :='9002';
         Pv_MensajeError:='El cupo de transferencia supera el limite permitido por dia, cupo restante:' || ln_LimiteTransferencia;
         return;
      end if;
     
     if PN_VALOR_TRANSF > Ln_CupoMaximoTrx then
         Pv_CodigoError :='9002';
         Pv_MensajeError:='El cupo de transferencia mayor al permitido por transacción (' ||Ln_CupoMaximoTrx||')';
         return;
      end if;
     
    exception when others then
      Pv_MensajeError:= 'Error al validar cupo de pago Directo ERROR_DB' || sqlerrm ;
      return;                                                  
	END P_VALIDA_CUPO_PD_ORD;
 