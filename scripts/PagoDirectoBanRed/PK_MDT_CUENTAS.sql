
-------------------------------------------------------------------------------
-- Creado por: Ing. Diana Sinchi
-- Fecha creacion: 15-SEPTIEMBRE-2022
-- Cambios: Se agrego un nuevo procedimiento, y campos MDT_PAGOSERVICIOS.PK_MDT_CUENTAS
-------------------------------------------------------------------------------

--EJECUTAR LOS SIGUIENTES GRANDS

GRANT EXECUTE ON CAPTA_CUENTAS_SOCIOS TO MDT_PAGOSERVICIOS;
GRANT EXECUTE ON V_DATOS_SOCIOS TO MDT_PAGOSERVICIOS;
GRANT EXECUTE ON SOCIOS_CLIENTES_CUENTAS TO MDT_PAGOSERVICIOS;

/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_CUENTAS
*									DECLARACION									
*---------------------------------------------------------------------------------*/

CREATE OR REPLACE PACKAGE MDT_PAGOSERVICIOS.PK_MDT_CUENTAS
AS
  TYPE ref_cursor IS REF CURSOR;
  PROCEDURE P_CUENTAS_SOCIOS (Pn_Codigo_producto          IN     NUMBER,
                               Pn_Codigo_moneda            IN     NUMBER,
                               Pn_Tipo_cliente             IN     NUMBER,
                               Pn_Codigo_Empresa           IN     NUMBER,
                               Pv_Filtro                   IN     VARCHAR2,
                               Pv_Filtro_Cedula            IN     VARCHAR2,
                               Pv_Filtro_Codigo            IN     VARCHAR2,
                               C_SOCIOS_CLIENTES_CUENTAS      OUT ref_cursor);
END PK_MDT_CUENTAS;
	
/*---------------------------------------------------------------------------------
*                         MDT_PAGOSERVICIOS.PK_MDT_CUENTAS
*									CUERPO									
*---------------------------------------------------------------------------------*/
CREATE OR REPLACE PACKAGE BODY MDT_PAGOSERVICIOS.PK_MDT_CUENTAS
AS
 --===========================================================================
--Descripcion: Obtener cuentas disponibles de socios sin cuentas cerradas
 --===========================================================================
   PROCEDURE P_CUENTAS_SOCIOS (Pn_Codigo_producto          IN     NUMBER,
                               Pn_Codigo_moneda            IN     NUMBER,
                               Pn_Tipo_cliente             IN     NUMBER,
                               Pn_Codigo_Empresa           IN     NUMBER,
                               Pv_Filtro                   IN     VARCHAR2,
                               Pv_Filtro_Cedula            IN     VARCHAR2,
                               Pv_Filtro_Codigo            IN     VARCHAR2,
                               C_SOCIOS_CLIENTES_CUENTAS      OUT ref_cursor)
   IS
   BEGIN
     if Pv_Filtro is not null then
        OPEN C_SOCIOS_CLIENTES_CUENTAS FOR
           SELECT CUEN_NUMERO_CUENTA, 
           ( select case when NVL(p.tipo_cuenta,'PR') ='PR' THEN (SELECT NOMBRES_SOCIO
                                                                  FROM  COOPCREA.V_DATOS_SOCIOS 
                                                                  WHERE CODIGO_SOCIO=P.CODIGO_SOCIO)
                         when p.tipo_cuenta ='ME' THEN P.CUEN_NOMBRE_BENE
                    else 'PR' end
             from COOPCREA.CAPTA_CUENTAS_SOCIOS p
             where cuen_numero_cuenta  = c.cuen_numero_cuenta    and codigo_producto = c.codigo_producto
             and codigo_act_financiera = c.codigo_act_financiera and codigo_estado   = c.codigo_estado) NOMBRES, CODIGO_SOCIO,

           ( select case when NVL(p.tipo_cuenta,'PR') ='PR' THEN 'PRINCIPAL'
                         when p.tipo_cuenta ='ME' THEN 'MENOR'
                    ELSE 'OTROS' END
             from COOPCREA.CAPTA_CUENTAS_SOCIOS p
             where cuen_numero_cuenta = c.cuen_numero_cuenta and codigo_producto = c.codigo_producto
             and codigo_act_financiera = c.codigo_act_financiera and codigo_estado = c.codigo_estado) tipo_cuenta,
           ( select p.cod_menor_edad from COOPCREA.CAPTA_CUENTAS_SOCIOS p
             where cuen_numero_cuenta = c.cuen_numero_cuenta and codigo_producto = c.codigo_producto 
             and codigo_act_financiera = c.codigo_act_financiera and codigo_estado = c.codigo_estado) cod_menor_edad,
             
             case when (select canal 
              from COOPCREA.CAPTA_CUENTAS_SOCIOS
              where codigo_socio = c.codigo_socio
              and codigo_producto = c.codigo_producto
              and cuen_numero_cuenta =c.cuen_numero_cuenta) = 'T' then 'TRADICIONAL' else 'ELECTRONICA' end canal           

            FROM COOPCREA.SOCIOS_CLIENTES_CUENTAS c
            WHERE codigo_producto = Pn_Codigo_producto
                  and codigo_moneda = Pn_Codigo_moneda
                  and codigo_empresa = Pn_Codigo_Empresa
                  and codigo_act_financiera = 1
                  and codigo_tipo_cliente = Pn_Tipo_cliente
                  --and c.codigo_estado in (1,3)
                  and UPPER (nombres)like upper(('%'||replace(trim(Pv_Filtro), ' ', '%')||'%'));
     end if;

     if Pv_Filtro_Cedula is not null then
        OPEN C_SOCIOS_CLIENTES_CUENTAS FOR
         SELECT CUEN_NUMERO_CUENTA, 
           ( select case when NVL(p.tipo_cuenta,'PR') ='PR' THEN (SELECT NOMBRES_SOCIO
                                                                  FROM  COOPCREA.V_DATOS_SOCIOS 
                                                                  WHERE CODIGO_SOCIO=P.CODIGO_SOCIO)
                         when p.tipo_cuenta ='ME' THEN P.CUEN_NOMBRE_BENE
                    else 'PR' end
             from COOPCREA.CAPTA_CUENTAS_SOCIOS p
             where cuen_numero_cuenta  = c.cuen_numero_cuenta    and codigo_producto = c.codigo_producto
             and codigo_act_financiera = c.codigo_act_financiera and codigo_estado   = c.codigo_estado) NOMBRES, CODIGO_SOCIO,

           ( select case when NVL(p.tipo_cuenta,'PR') ='PR' THEN 'PRINCIPAL'
                         when p.tipo_cuenta ='ME' THEN 'MENOR'
                    ELSE 'OTROS' END
             from COOPCREA.CAPTA_CUENTAS_SOCIOS p
             where cuen_numero_cuenta = c.cuen_numero_cuenta and codigo_producto = c.codigo_producto
             and codigo_act_financiera = c.codigo_act_financiera and codigo_estado = c.codigo_estado) tipo_cuenta,
           ( select p.cod_menor_edad from COOPCREA.CAPTA_CUENTAS_SOCIOS p
             where cuen_numero_cuenta = c.cuen_numero_cuenta and codigo_producto = c.codigo_producto 
             and codigo_act_financiera = c.codigo_act_financiera and codigo_estado = c.codigo_estado) cod_menor_edad,
             
             case when (select canal 
              from COOPCREA.CAPTA_CUENTAS_SOCIOS
              where codigo_socio = c.codigo_socio
              and codigo_producto = c.codigo_producto
              and cuen_numero_cuenta =c.cuen_numero_cuenta) = 'T' then 'TRADICIONAL' else 'ELECTRONICA' end canal           

            FROM COOPCREA.SOCIOS_CLIENTES_CUENTAS c
            WHERE codigo_producto = Pn_Codigo_producto
            and codigo_moneda = Pn_Codigo_moneda
            and codigo_empresa = Pn_Codigo_Empresa
            and codigo_act_financiera = 1
            and codigo_tipo_cliente = Pn_Tipo_cliente
            --and c.codigo_estado in (1,3)
            and UPPER (mcli_numero_id)like upper(('%'||replace(trim(Pv_Filtro_Cedula), ' ', '%')||'%'));
     end if;      

     if Pv_Filtro_Codigo is not null then
           OPEN C_SOCIOS_CLIENTES_CUENTAS FOR
           SELECT CUEN_NUMERO_CUENTA, 
           ( select case when NVL(p.tipo_cuenta,'PR') ='PR' THEN (SELECT NOMBRES_SOCIO
                                                                  FROM  COOPCREA.V_DATOS_SOCIOS 
                                                                  WHERE CODIGO_SOCIO=P.CODIGO_SOCIO)
                         when p.tipo_cuenta ='ME' THEN P.CUEN_NOMBRE_BENE
                    else 'PR' end
             from COOPCREA.CAPTA_CUENTAS_SOCIOS p
             where cuen_numero_cuenta  = c.cuen_numero_cuenta    and codigo_producto = c.codigo_producto
             and codigo_act_financiera = c.codigo_act_financiera and codigo_estado   = c.codigo_estado) NOMBRES, CODIGO_SOCIO,
  
          ( select case when NVL(p.tipo_cuenta,'PR') ='PR' THEN 'PRINCIPAL'
                         when p.tipo_cuenta ='ME' THEN 'MENOR'
                    ELSE 'PR' END
             from COOPCREA.CAPTA_CUENTAS_SOCIOS p
             where cuen_numero_cuenta = c.cuen_numero_cuenta and codigo_producto = c.codigo_producto
             and codigo_act_financiera = c.codigo_act_financiera and codigo_estado = c.codigo_estado) tipo_cuenta,
           ( select p.cod_menor_edad from COOPCREA.CAPTA_CUENTAS_SOCIOS p
             where cuen_numero_cuenta = c.cuen_numero_cuenta and codigo_producto = c.codigo_producto 
             and codigo_act_financiera = c.codigo_act_financiera and codigo_estado = c.codigo_estado) cod_menor_edad,
             
             case when (select canal 
              from COOPCREA.CAPTA_CUENTAS_SOCIOS
              where codigo_socio = c.codigo_socio
              and codigo_producto = c.codigo_producto
              and cuen_numero_cuenta =c.cuen_numero_cuenta) = 'T' then 'TRADICIONAL' else 'ELECTRONICA' end canal           

            FROM COOPCREA.SOCIOS_CLIENTES_CUENTAS c
            WHERE codigo_producto = Pn_Codigo_producto
            and codigo_moneda = Pn_Codigo_moneda
            and codigo_empresa = Pn_Codigo_Empresa
            and codigo_act_financiera = 1
            and codigo_tipo_cliente = Pn_Tipo_cliente
            --and c.codigo_estado in (1,3)
            and UPPER (codigo_socio)like upper(('%'||replace(trim(Pv_Filtro_Codigo), ' ', '%')||'%'));
                       
     end if;          
   END P_CUENTAS_SOCIOS;
END PK_MDT_CUENTAS;