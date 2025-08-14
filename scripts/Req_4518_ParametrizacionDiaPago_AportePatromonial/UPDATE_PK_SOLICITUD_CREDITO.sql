/*--------------------------------------------------------------------------------------------------------------------------
                                    ACTUALIZAR PK_SOLICITUD_CREDITO.P_TABLAS
*--------------------------------------------------------------------------------------------------------------------------*/
---Esta Validacion:
if ( Pn_Codigo_Producto  not in (33,61)) then
    if ln_dia_vencimiento in(25,26,27,28,29,30,31,1,2) then
      pv_error:='Estimado usuario no puede realizar Creditos con fecha de periocidad: ' || to_char(fechapago + Pn_NumDias,'dd/mm/yyyy') ||'<br>' ||
                'Por favor incremente o disminuya los D&iacute;as Plazo.';
      return;
    end if;
end if;  

----Reemplazar por: 
if ( Pn_Codigo_Producto  not in (33,61)) then
  if ln_dia_vencimiento NOT BETWEEN 1 AND 5 then
      pv_error:='Estimado usuario no puede realizar Creditos con fecha de periocidad: ' || to_char(fechapago + Pn_NumDias,'dd/mm/yyyy') ||'<br>' ||
                'Las fechas de Pago solo pueden ser del 1 al 5. Por favor incremente o disminuya los D&iacute;as Plazo.';
      return;
  end if;
end if;  

/*--------------------------------------------------------------------------------------------------------------------------
                                ACTUALIZAR PK_SOLICITUD_CREDITO.P_GRABAR_SOLICITUD
*--------------------------------------------------------------------------------------------------------------------------*/
---Esta Validacion:
     if ( Pn_Codigo_Producto  not in (33)) then
      if ln_dia_vencimiento in(25,26,27,28,29,30,31,1,2) then
          pv_error:='Estimado usuario no puede realizar Creditos con fecha de periocidad: ' || to_char(trunc(current_Date) + PN_NUMDIAS,'dd/mm/yyyy') ||'<br>' ||
                    'Por favor incremente o disminuya los D&iacute;as Plazo.';
          return;
      end if;
    end if;

----Reemplazar por:
   if ( Pn_Codigo_Producto  not in (33,61)) then
      if ln_dia_vencimiento NOT BETWEEN 1 AND 5 then
          pv_error:='Estimado usuario no puede realizar Creditos con fecha de periocidad: ' || to_char(fechapago + Pn_NumDias,'dd/mm/yyyy') ||'<br>' ||
                    'Las fechas de Pago solo pueden ser del 1 al 5. Por favor incremente o disminuya los D&iacute;as Plazo.';
          return;
      end if;
    end if;  


/*------------------------------------------------------------------------------------------------------------------------
                        ACTUALIZAR PK_SOLICITUD_CREDITO.P_GRABA_LIQUIDACION
*------------------------------------------------------------------------------------------------------------------------*/
---Esta Validacion:
      if ( Pn_Codigo_Producto  not in (33)) then
        if ln_dia_vencimiento in(25,26,27,28,29,30,31,1,2) then
             pv_error:='Estimado usuario no puede realizar Creditos con fecha de periocidad: ' || to_char(trunc(current_Date) + PN_NUMDIAS,'dd/mm/yyyy') ||'<br>' ||
                  'Por favor incremente o disminuya los D&iacute;as Plazo.';
         return;
        end if;  
      end if;  

----Reemplazar por:
      if ( Pn_Codigo_Producto  not in (33)) then
        if ln_dia_vencimiento NOT BETWEEN 1 AND 5 then
          pv_error:='Estimado usuario no puede realizar Creditos con fecha de periocidad: ' || to_char(trunc(current_Date) + Pn_NumDias,'dd/mm/yyyy') ||'<br>' ||
                    'Las fechas de Pago solo pueden ser del 1 al 5. Por favor incremente o disminuya los D&iacute;as Plazo.';
          return;
        end if; 
      end if;  

/*
NOTA: TODAS LAS VALIDACIONES A REEMPLAZAR ESTAN AL PRINCIPIO DE CADA PROCEDIMIENTO A MODIFICAR.
*/

