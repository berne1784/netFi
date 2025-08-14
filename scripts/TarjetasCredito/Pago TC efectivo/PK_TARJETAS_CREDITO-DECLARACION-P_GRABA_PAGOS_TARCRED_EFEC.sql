  
   --------------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 20-DICIEMBRE-2023
-- Descripcion: Prodecimiento nuevo para el pago en efectivo 
--------------------------------------------------------------------------------------
  
  
  --AGREGAR NUEVO PROCEDIMIENTO PARA PAGO
  
  --===============================================================
 --Descipción: Procedimiento para el pago con efectivo
  --===============================================================
  PROCEDURE P_GRABA_PAGOS_TARCRED_EFEC (Pn_codigo_empresa    in number,
                                  Pn_codigo_sucursal   in number,
                                  Pn_codigo_usuario    in number,
                                  Pv_Id_numero_tarjeta in varchar2,
                                  Pn_ValorPagoTar      in number,
                                  Pv_Error             out varchar2,
                                  pn_Sec_NumPago	   OUT number,
                                  pn_codigo_canal       IN number default 4,
    						  	  pv_motivo_pago       IN varchar2 DEFAULT 'OK'
);