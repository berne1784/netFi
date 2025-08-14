-----PROCEDIMIENTO PARA CONSULTAR PRODUCTOS POR ENTIDAD
---DENTRO DEL PAQUETE MDT_PAGOSERVICIOS.PK_MDT_TRANSA_RECAUDACION SE AGREGA UN NUEVO PRODEDIMIENTO
-------DECLARACION
 PROCEDURE P_LISTA_PRODUCTOS_ENTIDAD (pn_codigo_entidad       in number,
                                      pv_error                out varchar2,
                                      c_datos                 out ref_cursor);
                                  
-------CUERPO
    PROCEDURE P_LISTA_PRODUCTOS_ENTIDAD(pn_codigo_entidad       in number,
                                        pv_error                out varchar2,
                                        c_datos                 out ref_cursor)
    IS
    BEGIN
        OPEN c_datos FOR
            SELECT
                tpe.*,
                entidad.nombre_entidad AS nombre_entidad
            FROM
                     mdt_pagoservicios.mdt_productos_entidad tpe
                INNER JOIN mdt_pagoservicios.mdt_srp_entidad entidad ON entidad.id_entidad = tpe.id_entidad
            WHERE
                    tpe.id_entidad = pn_codigo_entidad
                AND tpe.estado_producto = 'A'; 
        EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al obtener los productos de la entidad.' || sqlerrm;
          
    END P_LISTA_PRODUCTOS_ENTIDAD;
	
-----------------------------------------------------------------------------------------------------------------------------------------------------------------
	
-----PROCEDIMIENTO PARA CONSULTAR CODIGOS POR ENTIDAD DEL MEDIATOR
---DENTRO DEL PAQUETE MDT_PAGOSERVICIOS.PK_MDT_TRANSA_RECAUDACION SE AGREGA UN NUEVO PRODEDIMIENTO
-------DECLARACION	

 PROCEDURE P_LISTAS_CODIGOS_MEDIATOR(pn_codigo_entidad       in number,
                                     pv_error                out varchar2,
                                     c_datos                 out ref_cursor);
									 
									 
-------CUERPO

  PROCEDURE P_LISTAS_CODIGOS_MEDIATOR(pn_codigo_entidad       in number,
                                        pv_error                out varchar2,
                                        c_datos                 out ref_cursor)
    IS
    BEGIN
        OPEN c_datos FOR
            SELECT
                *
            FROM
                mdt_pagoservicios.MDT_CODIGOS_MEDIATOR mcm
            WHERE
                    mcm.id_entidad = pn_codigo_entidad;
        EXCEPTION WHEN OTHERS THEN
        pv_error:='Error al obtener los codigos de la entidad.' || sqlerrm;
          
    END P_LISTAS_CODIGOS_MEDIATOR;
	
	
-----------------------------------------------------------------------------------------------------------------------------------------------------------------
	
	
--- SE MODIFICA UN PROCEDIMIENTO DEL PAQUETE 
-- DENTRO DEL PAQUETE MDT_PAGOSERVICIOS.PK_MDT_TRANSA_RECAUDACION
--Agregar dos variables en el metodo de la declaración de paquete PK_MDT_SERVICIOS.MDT P_GRABAR_TRANSA_RECAUDACION luego de la variable pn_secuencial_entidad,
--Linea 87
pn_id_propietario in varchar2,
pn_nombre_propietario in varchar2,



--Agregar dos variables en el metodo del cuerpo de paquete PK_MDT_SERVICIOS.MDT P_GRABAR_TRANSA_RECAUDACION luego de la variable pn_secuencial_entidad,
--Linea 279
pn_id_propietario in varchar2,
pn_nombre_propietario in varchar2,



--Agregar dos cammpos al metodo insert into MDT_TRANSA_RECAUDACION dentro del cuerpo P_GRABAR_TRANSA_RECAUDACION luego de la palabra pn_secuencial_entidad,
--Linea 339
pn_id_propietario,
pn_nombre_propietario