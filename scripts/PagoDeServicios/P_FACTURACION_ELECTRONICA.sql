

--======================================================================================

--Agregar las siguientes lineas dentro del procedimiento COOPCREA.P_FACTURACION_ELECTRONICA en la linea 108

--======================================================================================


lv_procedimiento:='p_factura_etapa';
      p_factura_etapa(pv_codigo_error);
      
      if PV_CODIGO_ERROR is not null then 
         rollback;
         insert into procesos_diarios_errores values ('p_factura_etapa','Factura Electronica Recaudacion Etapa',PV_CODIGO_ERROR,sysdate);
         commit;
         --envia mensaje para notificar el error.
          PK_PROCESOS_AUTOMATICOS.P_ENVIA_MENSAJES('No se generaron las facturas electronica Recaudacion Etapa' || to_char(SYSDATE,'dd/mm/yyyy hh24:mi:ss'));
         --    
         return;   
      end if;