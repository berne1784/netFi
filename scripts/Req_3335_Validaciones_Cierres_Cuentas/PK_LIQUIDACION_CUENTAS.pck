CREATE OR REPLACE PACKAGE PK_LIQUIDACION_CUENTAS is

  -- Author  : PATRICIO VILLALTA
  -- Created : 22/02/2006 09:51:36
  -- Purpose : LIQUIDA LAS CUENTAS DEL SOCIO

  TYPE ref_cursor IS REF CURSOR;
  
  PROCEDURE P_OBTIENE_CUENTAS(Pn_Codigo_Empresa in number,
                              Pn_Codigo_moneda  in  number,
                              Pn_Codigo_Socio   in number,
                              Pv_NombresSocio   out varchar2,
                              Pv_Identificacion out varchar2,
                              C_CUENTAS         out ref_cursor,
                              C_CUENTAS_DISP    out ref_cursor,
                              C_CUENTAS_NO_LIQUIDA out ref_cursor);

  PROCEDURE P_VALIDACIONES_GENERALES( Pn_codigo_empresa     in number,
                                      Pn_codigo_socio       in number,
                                      Pn_cuen_numero_cuenta in number,
                                      Pn_Codigo_Producto    in number,
                                      Pv_codigoerror        out varchar2);
                                                                    
  PROCEDURE P_GRABAR_CABECERA( Pn_Codigo_Empresa     in number,
                               Pn_codigo_usuario     in number,
                                 Pn_Codigo_Sucursal    in number,
                                 Pn_Codigo_Agencia     in number,
                                 Pn_Codigo_Moneda      in number,
                                 Pn_Codigo_Socio       in number,
                                 Pv_Motivo_Deduccion   in varchar2,
                                 Pn_Total_Cuentas      in number,
                                 Pn_Total_Deduccion    in number,
                                 Pn_Total_Efectivo     in number,
                                 Pn_Total_Liquidacion  in number,
                                 Pv_Observaciones      in varchar2,
                                 Pn_Codigo_Liquidacion out number,
                                 Pv_Motivo_salida      in varchar2,
                                 Pv_Error              out varchar2);
                                 
  PROCEDURE P_GRABAR_DETALLE( Pn_Codigo_Empresa         in number,
                              Pn_Codigo_Sucursal       in number,
                              Pn_Codigo_Agencia        in number,
                              Pn_Codigo_Tipo_Cli       in number,
                              Pn_Codigo_Act_financiera in number,
                              Pn_Codigo_Moneda         in number,
                              Pn_Codigo_Producto       in number,
                              Pn_Codigo_Socio          in number,
                              Pn_Codigo_Usuario        in number,
                              Pn_Cuen_Numero_cuenta    in number,
                              Pn_Cuen_saldo_Total      in number,
                              Pn_Cuen_saldo_Disp       in number,
                              Pn_Cuen_Provision        in number,
                              Pv_Cuen_Nombre           in varchar2,
                              Pn_Total_Deduccion       in number,
                              Pv_Observaciones         in varchar2,
                              Pv_Host                  in varchar2,
                              Pn_Codigo_Liquidacion    in number,
                              Pn_NumeroTrx             out number,
                              PV_LICITUD               OUT VARCHAR2,
                              Pv_Estado_Deb_Ded        in out varchar2,--controla para q genere solamente una vez el debito de la deduccion
                              Pv_Error                 out varchar2); 
                                                           
  PROCEDURE P_COMPLETA_DESGLOSE_EFECTIVO ( Pn_Codigo_Empresa       in number,
                                             Pn_Codigo_moneda        in number,
                                             Pn_codigo_Desglose      in number,
                                             Pn_Cantidad             in number,
                                             Pn_Tipo_cliente         in number,
                                             Pn_Codigo_Producto      in number,
                                             Pn_Codigo_Transaccion   in number,
                                             Pn_Codigo_Concepto      in number,
                                             Pn_NumeroTrx            in Number,
                                             Pv_Error                out Varchar2 );
                                                                  
  PROCEDURE P_LISTA_LIQUIDACION( Pn_Codigo_Empresa    in number,
                                 Pn_Codigo_Socio      in number,
                                 C_LISTA_LIQUIDACION  out ref_cursor);

  PROCEDURE P_BUSCA_LIQUIDACION(Pn_Codigo_Empresa     in number,
                                Pn_Codigo_Liquidacion in number,
                                C_BUSCA_LIQUIDACION   out ref_cursor,
                                C_BUSCA_CUENTA_LIQ    out ref_cursor);
                                
  PROCEDURE P_VALIDA_PRESTAMOS( Pn_codigo_empresa     in number,
                                Pn_codigo_socio       in number,
                                Pn_cuen_numero_cuenta in number,
                                Pv_estado             out varchar2,
                                Pv_codigoerror        out varchar2);
                                  
  PROCEDURE P_VALIDA_CTAS_BLOQUEADASCRED( Pn_codigo_empresa     in number,
                                          Pn_cuen_numero_cuenta in number,
                                          Pn_codigo_producto    in number,
                                          Pv_estado             out varchar2,
                                          Pv_codigoerror        out varchar2);
                                  
  PROCEDURE P_VALIDA_CTAS_BLOQUEADASCHEQ( Pn_codigo_empresa     in number,
                                          Pn_cuen_numero_cuenta in number,
                                          Pn_codigo_producto    in number,
                                          Pv_estado             out varchar2,
                                          Pv_codigoerror        out varchar2);

  PROCEDURE P_VALIDA_AH_PROGRAMADO( Pn_codigo_empresa  in number,
                                   Pn_codigo_socio    in number,
                                   Pn_cuenta          in number,
                                   Pv_estado          out varchar2,
                                   Pv_codigoerror     out varchar2);
                                          
  PROCEDURE P_VALIDA_PLAZOFIJO( Pn_codigo_empresa  in number,
                                Pn_codigo_socio    in number,
                                Pn_cuenta          in number,
                                Pv_estado          out varchar2,
                                Pn_codigo_producto in number,
                                Pv_codigoerror     out varchar2);

  PROCEDURE P_VALIDA_CUENTAS( Pn_codigo_empresa     in number,
                              Pn_codigo_socio  in number,
                              Pn_cuen_numero_cuenta in number,
                              Pn_codigo_producto    in number,
                              Pv_estado             out varchar2,
                              Pv_codigoerror        out varchar2);
                              
                              

  PROCEDURE P_MOTIVOS_SALIDA(PV_ERROR     OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                              C_CONSULTA  OUT ref_cursor);      
  
  PROCEDURE P_GRABAR_SOLI_LIQ_CUENTA(  Pn_Codigo_Empresa     in number,
                                       Pn_codigo_usuario     in number,
                                       Pn_Codigo_Sucursal    in number,
                                       Pn_Codigo_Agencia     in number,
                                       Pn_Codigo_Moneda      in number,
                                       Pn_Codigo_Socio       in number,
                                       Pv_Numero_id          in varchar2,
                                       Pn_Estado             in varchar2,
                                       Pv_Motivo_salida      in varchar2,
                                       Pv_Otro_Motivo_salida in varchar2,
                                       Pv_Error              out varchar2);                              

  PROCEDURE  P_SOLICITUDES_LIQ_CTAS  ( PV_ERROR              OUT VARCHAR2,
                                       C_CONSULTA            OUT ref_cursor);
                                       
  PROCEDURE P_ACT_SOLICITUD_LIQ_CTAS (  Pn_CODIGO_SOLICITUD   in number,
                                        Pn_codigo_usuario     in number,
                                        Pn_Codigo_Socio       in number,
                                        Pv_observacion        in VARCHAR2,
                                        Pv_estado             in VARCHAR2,
                                        PV_ERROR              OUT VARCHAR2);                                     
 
   --====================================================================
  --====================================================================
  PROCEDURE P_ACT_ESTADO_SOCIO (pn_codigo_socio   in number,
                                pv_liquida_cuenta in varchar2,
                                PV_ERROR          OUT VARCHAR2);

  --====================================================================
  --====================================================================
  --SOLO CARGA LA PLANTILLA DE EXCEL
  PROCEDURE P_CARGA_MASIVA_CUENTAS (Pn_CodigoEmpresa    in number,
                                    Pd_FechaAprobacion  in date,
                                    Pv_NroActa          in varchar2,
                                    Pn_CodigoSocio      in number,
                                    Pn_CodigoMotivo     in varchar2,
                                    Pv_Observacion      in varchar2,
                                    Pn_codigoUsuario    in varchar2,
                                    pn_bandera          in number,
                                    PV_ERROR            OUT VARCHAR2);

  --====================================================================
  --====================================================================
  --SOLO CARGA LA PLANTILLA DE EXCEL
  PROCEDURE P_CARGA_MASIVA_CUENTAS_DET (Pn_CodigoEmpresa    in number,
                                        Pd_FechaAprobacion  in date,
                                        Pv_NroActa          in varchar2,
                                        Pn_CodigoSocio      in number,
                                        Pn_CodigoMotivo     in varchar2,
                                        Pv_Observacion      in varchar2,
                                        Pn_codigoUsuario    in varchar2,
                                        PV_ERROR            OUT VARCHAR2);

  --====================================================================
  --====================================================================
  --MUESTRA EL DETALLE DE LA CARGA
  PROCEDURE P_LISTA_CARGA_PENDIENTES_DET ( Pn_CodigoEmpresa   in number,
                                           Pv_NroActa         in varchar2,
                                           C_LISTA_DETALLE    OUT ref_cursor,
                                           PV_ERROR           OUT VARCHAR2);

  --====================================================================
  --====================================================================
  --ENVIA TODOS LAS CARGAS EN ESTADO PENDIENTE
  PROCEDURE P_LISTA_CARGA_CTAS_PENDIENTES ( Pn_CodigoEmpresa    in number,
                                            C_LISTA_CARGAS      OUT ref_cursor,
                                            PV_ERROR            OUT VARCHAR2); 

  --====================================================================
  --====================================================================
  --ELIMINA LA CARGA DEL DETALLE Y ACTUALIZA LA CABEBERA COMO AUDITORIA A ELIMINADO  
  PROCEDURE P_ELIMINA_CARGA_MASIVA_CUENTAS (Pn_CodigoEmpresa    in number,
                                            Pv_NroActa          in varchar2,
                                            Pn_codigoUsuario    in varchar2,
                                            PV_ERROR            OUT VARCHAR2);
                                            
  --====================================================================
  --====================================================================
  
  --UNA VEZ CARGADO A LA BANDEJA YA NO PUEDE ELIMINAR
  PROCEDURE P_CARGA_MASIVA_A_LIQUIDAR ( Pn_CodigoEmpresa    in number,
                                        Pv_NroActa          in varchar2,
                                        Pn_Codigo_Sucursal  in number,
                                        Pn_Codigo_Agencia   in number,
                                        Pn_codigoUsuario    in number,
                                        PV_ERROR            OUT VARCHAR2);
  --====================================================================
  --====================================================================
  --debe correr al fin de dia 21:00
  -- CONDICIONES PARA EL CIERRE DE CUENTAS
  PROCEDURE P_CONDICIONES ( Pn_CodigoEmpresa    in number,
                            Pn_codigoUsuario    in varchar2,
                            PV_ERROR            OUT VARCHAR2);
                                                                    
  --====================================================================
  --====================================================================
  -- CONTROL DE LOS CERTFICADOS DE APORTACION POR CADA LIQUIDACION DE CUENTA
  PROCEDURE P_REPORTE ( Pn_ValorLiquidacion in number);
  
  --====================================================================
  --====================================================================
  -- MENSAJE DE LIMITE DE LOS CERTFICADOS DE APORTACION 
  PROCEDURE P_MENSAJES (Pn_CodigoEmpresa in number,
                        Pv_NroActa       in varchar2, 
                        Pv_error         out varchar2);

  --=====================================
  --=====================================
  PROCEDURE P_VALIDA_CIERRE_CUENTAS(pn_codigo_socio         in number,
                                    pn_codigo_empresa       in number,
                                    pn_codigo_producto      in number,
                                    pn_cuen_numero_cuenta   in number,
                                    pv_error                out varchar2);                        

  --=====================================
  --=====================================
  PROCEDURE P_VERIFICA_USUARIO_WEB(pn_codigo_socio         in number,
                                   C_DATOS                 OUT ref_cursor,
                                   pv_error                out varchar2);
                                                                                                                                                                                                                                                                                                              
end PK_LIQUIDACION_CUENTAS;
/
create or replace package body PK_LIQUIDACION_CUENTAS
IS
   PROCEDURE P_OBTIENE_CUENTAS (Pn_Codigo_Empresa      IN     NUMBER,
                                Pn_Codigo_moneda       IN     NUMBER,
                                Pn_Codigo_Socio        IN     NUMBER,
                                Pv_NombresSocio           OUT VARCHAR2,
                                Pv_Identificacion         OUT VARCHAR2,
                                C_CUENTAS                 OUT ref_cursor,
                                C_CUENTAS_DISP            OUT ref_cursor,
                                C_CUENTAS_NO_LIQUIDA      OUT ref_cursor)
   IS
   BEGIN
      OPEN C_CUENTAS FOR
         SELECT codigo_producto,
                (SELECT descripcion
                   FROM conf_productos
                  WHERE codigo_producto =
                        CAPTA_CUENTAS_SOCIOS.codigo_producto
                        AND codigo_act_financiera = 1
                        AND codigo_empresa = 1)
                nombre_producto,
                cuen_nombre,
                cuen_numero_cuenta,
                cuen_saldo_total,
                cuen_saldo_bloqueado,
                cuen_saldo_disp
          FROM CAPTA_CUENTAS_SOCIOS
          WHERE     codigo_socio = Pn_Codigo_Socio
                AND codigo_estado = 1
                --AND codigo_producto <> 2
                AND codigo_act_financiera = 1
                AND codigo_tipo_cli = 1
                AND codigo_moneda = Pn_Codigo_moneda
                AND codigo_empresa = Pn_Codigo_Empresa;

      OPEN C_CUENTAS_NO_LIQUIDA FOR
         --CUENTAS CON CREDITOS
         SELECT * FROM (
         SELECT cu.codigo_producto,
                (SELECT descripcion
                   FROM conf_productos
                  WHERE codigo_producto = cu.codigo_producto
                        AND codigo_act_financiera = 1
                        AND codigo_empresa = Pn_Codigo_Empresa)
                nombre_producto,
                'Cuenta con credito.' cuen_nombre,
                cu.cuen_numero_cuenta,
                ROUND (cu.cuen_saldo_total, 2) cuen_saldo_total,
                ROUND (cu.cuen_saldo_bloqueado, 2) cuen_saldo_bloqueado
           FROM CRED_RELACION_CUENTAS_CAPTA A,
                CRED_CREDITOS B,
                capta_cuentas_socios cu
          WHERE a.numero_credito = b.numero_credito
                AND a.codigo_moneda = b.codigo_moneda
                AND a.codigo_empresa = b.codigo_empresa
                AND a.ncuenta = cu.cuen_numero_cuenta
                AND a.codigo_producto = cu.codigo_producto
                AND a.codigo_empresa = cu.codigo_empresa
                AND a.codigo_moneda = cu.codigo_moneda
                AND b.estado_cred = 'L'
                AND b.codigo_socio = Pn_Codigo_Socio
                AND a.acredita = 'S'
                AND a.codigo_producto = 1                           --ah.vista
                AND a.codigo_moneda = Pn_Codigo_moneda
                AND a.codigo_empresa = Pn_Codigo_Empresa
         UNION
         --CUENTAS CON SALDOS BLOQUEADOS
         SELECT codigo_producto,
                (SELECT descripcion
                   FROM conf_productos
                  WHERE     codigo_producto = A.codigo_producto
                        AND codigo_act_financiera = 1
                        AND codigo_empresa = Pn_Codigo_Empresa)
                nombre_producto,
                'Saldo Bloqueado.' cuen_nombre,
                cuen_numero_cuenta,
                ROUND (cuen_saldo_total, 2) cuen_saldo_total,
                ROUND (cuen_saldo_bloqueado, 2) cuen_saldo_bloqueado
           FROM CAPTA_CUENTAS_SOCIOS A
           WHERE 
           codigo_socio = Pn_Codigo_Socio
           and cuen_saldo_bloqueado>0
           and A.codigo_estado=1
           ) TAB ORDER BY CODIGO_PRODUCTO, CUEN_NUMERO_CUENTA;
           
      OPEN C_CUENTAS_DISP FOR
          SELECT codigo_producto,
                (SELECT descripcion
                 FROM conf_productos
                 WHERE  codigo_producto =CAPTA_CUENTAS_SOCIOS.codigo_producto
                        AND codigo_act_financiera = 1
                        AND codigo_empresa = Pn_Codigo_Empresa)
                nombre_producto,
                cuen_numero_cuenta,
                ROUND (cuen_saldo_total, 2) cuen_saldo_total,
                CASE WHEN CODIGO_PRODUCTO = 2 THEN 0
                ELSE ROUND (provision, 2) END provision,
                
                CASE WHEN CODIGO_PRODUCTO = 2 THEN  ROUND (cuen_saldo_total, 2) 
                ELSE ROUND (cuen_saldo_total + provision, 2)
                END total,
                ( SELECT ESTADO
                  FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS CL
                  WHERE CL.CODIGO_SOCIO = CAPTA_CUENTAS_SOCIOS.CODIGO_SOCIO
                  AND CL.IDENTIFICACION = CAPTA_CUENTAS_SOCIOS.CUEN_CEDULA_BENE
                  AND   CL.ESTADO       = 'A' ) AS ESTADO_APROBACION,
                  ( SELECT cl.motivo_salida
                  FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS CL
                  WHERE CL.CODIGO_SOCIO = CAPTA_CUENTAS_SOCIOS.CODIGO_SOCIO
                  AND CL.IDENTIFICACION = CAPTA_CUENTAS_SOCIOS.CUEN_CEDULA_BENE
                  AND   CL.ESTADO       = 'A' ) AS MOTIVO_SALIDA,
                  ( SELECT cl.observacion
                  FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS CL
                  WHERE CL.CODIGO_SOCIO = CAPTA_CUENTAS_SOCIOS.CODIGO_SOCIO
                  AND CL.IDENTIFICACION = CAPTA_CUENTAS_SOCIOS.CUEN_CEDULA_BENE
                  AND   CL.ESTADO       = 'A' ) AS OBSERVACION,
                  codigo_estado,
                  (case when codigo_estado = 1 then 'ACTIVA' 
                       when codigo_estado = 3 then 'INACTIVA'
                         else 'NO DEFINIDO' end) descripcion_estado_cuenta
          FROM CAPTA_CUENTAS_SOCIOS
          WHERE codigo_socio = Pn_Codigo_Socio
                AND    codigo_empresa
                    || codigo_moneda
                    || codigo_producto
                    || cuen_numero_cuenta NOT IN
                       (SELECT    A.CODIGO_EMPRESA
                               || A.CODIGO_MONEDA
                               || A.CODIGO_PRODUCTO
                               || A.NCUENTA
                         FROM CRED_RELACION_CUENTAS_CAPTA A, CRED_CREDITOS B
                         WHERE     a.numero_credito = b.numero_credito
                               AND a.codigo_moneda = b.codigo_moneda
                               AND a.codigo_empresa = b.codigo_empresa
                               AND b.estado_cred = 'L'
                               AND b.codigo_socio = Pn_Codigo_Socio
                               AND a.acredita = 'S'
                               AND a.codigo_producto = 1            --ah.vista
                               AND a.codigo_empresa = Pn_Codigo_Empresa)
                AND codigo_estado in (1,3)
                AND codigo_act_financiera = 1
                AND codigo_tipo_cli = 1
                AND CUEN_SALDO_BLOQUEADO=0
                AND codigo_moneda = Pn_Codigo_moneda
                AND codigo_empresa = Pn_Codigo_Empresa;

      /*SELECT CASE
             WHEN SING_TIPOPERSONA = 1
             THEN
                  MCLI_APELLIDO_PAT
                  || ' '
                  || MCLI_APELLIDO_MAT
                  || ' '
                  || MCLI_NOMBRES
             ELSE
                  MCLI_RAZON_SOCIAL
             END NOMBRES,
             MCLI_NUMERO_ID
        INTO Pv_NombresSocio, Pv_Identificacion
        FROM SOCIOS
       WHERE     codigo_empresa = Pn_Codigo_Empresa
       AND CODIGO_SOCIO = Pn_Codigo_Socio;*/
        SELECT 
               case when p.codigo_tipo_persona = 1 then 
                    pn.apellido_paterno|| ' ' || pn.apellido_materno || ' ' || pn.nombres
               else pnn.razon_social
               end  nombres,
               p.numero_identificacion as mcli_numero_id
        INTO Pv_NombresSocio, Pv_Identificacion
        FROM VIMACOOP.pers_personas p
            left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
            left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
        WHERE p.codigo_persona = pn_codigo_socio;
   END P_OBTIENE_CUENTAS;

   PROCEDURE P_VALIDACIONES_GENERALES (
      Pn_codigo_empresa       IN     NUMBER,
      Pn_codigo_socio         IN     NUMBER,
      Pn_cuen_numero_cuenta   IN     NUMBER,
      Pn_Codigo_Producto      IN     NUMBER,
      Pv_codigoerror             OUT VARCHAR2)
   IS
      Ln_bloqueo   NUMBER := 0;
   BEGIN
      Ln_bloqueo := 0;

      BEGIN
         --creditos pendientes
         SELECT d.numero_credito
           INTO Pv_codigoerror
           FROM CAPTA_CUENTAS_SOCIOS c,
                (SELECT a.codigo_moneda,
                        a.codigo_producto,
                        a.ncuenta,
                        a.numero_credito
                   FROM CRED_RELACION_CUENTAS_CAPTA a, CRED_CREDITOS b
                  WHERE     a.numero_credito = b.numero_credito
                        AND b.estado_cred = 'L'
                        AND A.ACREDITA = 'S') d
          WHERE     c.codigo_moneda = d.codigo_moneda
                AND c.codigo_producto = d.codigo_producto
                AND c.cuen_numero_cuenta = d.ncuenta
                AND codigo_socio = Pn_codigo_socio
                AND cuen_numero_cuenta = Pn_cuen_numero_cuenta
                AND C.CODIGO_PRODUCTO= Pn_Codigo_Producto
                AND codigo_empresa = Pn_codigo_empresa
                AND ROWNUM = 1;

         Pv_codigoerror :=
               'No puede liquidar esta cuenta porque el Credito # '
            || Pv_codigoerror
            || ' no esta cancelado en su totalidad..';
         RETURN;
      EXCEPTION
         WHEN NO_DATA_FOUND
         THEN
            Pv_codigoerror := NULL;
      END;

      BEGIN
         --Cuenta Bloqueada por cualquier motivo
         SELECT (SELECT descripcion
                   FROM CAPTA_CONCEPTOS_BLOQUEOS
                  WHERE codigo_bloqueo =
                           CAPTA_CUENTAS_BLOQUEADAS.Codigo_Bloqueo)
           INTO Pv_codigoerror
           FROM CAPTA_CUENTAS_BLOQUEADAS
          WHERE     cuen_numero_cuenta = Pn_cuen_numero_cuenta
                AND codigo_producto = Pn_codigo_producto
                AND valor_bloqueo > 0
                AND codigo_empresa = Pn_codigo_empresa
                AND ROWNUM = 1;

         Pv_codigoerror :=
               'Esta cuenta se encuentra Bloqueada por el motivo de: '
            || Pv_codigoerror;
         RETURN;
      EXCEPTION
         WHEN NO_DATA_FOUND
         THEN
            Pv_codigoerror := NULL;
      END;
      --Lili agrega el if para que no valide cuando sea encaje 30-12-2019
     IF(Pn_Codigo_Producto!=4) THEN 
      BEGIN
        
         --tiene Ahorro Prog. Pendiente
         SELECT a.codigo_ahorro_lp
           INTO Pv_codigoerror
           FROM CAPTA_CAB_AHORRO_PROGRAMADO a, CAPTA_CUENTAS_AHORRO_PROG b
          WHERE     a.codigo_ahorro_lp = b.codigo_ahorro_lp
                AND b.cuen_numero_cuenta = Pn_cuen_numero_cuenta
                AND a.codigo_socio = Pn_codigo_socio
                AND a.estado = 'N'
                AND a.codigo_empresa = Pn_codigo_empresa
                AND ROWNUM = 1;

         Pv_codigoerror :=
               'No puede liquidar esta cuenta porque el Ahorro Programado # '
            || Pv_codigoerror
            || ' se encuentra Pendiente';
         RETURN;
      EXCEPTION
         WHEN NO_DATA_FOUND
         THEN
            Pv_codigoerror := NULL;
      END;
   END IF;
      BEGIN
         --tiene Plazo Fijo Pendiente
         SELECT a.codigo_plazo
           INTO Pv_codigoerror
           FROM CAPTA_CERTIFICADOS_DEPOSITO a, CAPTA_CUENTAS_CERT_DEPOSITO b
          WHERE     a.codigo_plazo = b.codigo_plazo
                AND b.cuen_numero_cuenta = Pn_cuen_numero_cuenta
                AND a.codigo_socio = Pn_codigo_socio
                AND a.estado = 'P'
                AND a.codigo_empresa = Pn_codigo_empresa
                AND b.codigo_producto = Pn_codigo_producto
                AND ROWNUM = 1;

         Pv_codigoerror :=
               'No puede liquidar esta cuenta porque el Plazo Fijo # '
            || Pv_codigoerror
            || ' se encuentra Pendiente';
         RETURN;
      EXCEPTION
         WHEN NO_DATA_FOUND
         THEN
            Pv_codigoerror := NULL;
      END;
       BEGIN
         -- Lilia Urgiles 14-12-2019
         --tiene cargas masivas pendientes
         select 'Carga # '||bb.num_rep ||' por el valor '|| bb.valor||' motivo: '|| bb.concepto as concepto
         INTO Pv_codigoerror 
          from CAPTA_DATOS_ACRED_GRUPORG bb
          where  estado='P'  and tipo='T'
          AND TRUNC(FECHA_REGISTRO)<=trunc(sysdate)
          and bb.cuen_numero_cuenta=Pn_cuen_numero_cuenta
          and codigo_socio = Pn_codigo_socio
          and codigo_producto = Pn_codigo_producto
          and ROWNUM = 1;
        Pv_codigoerror :=
               'No puede liquidar esta cuenta valor pendiente de cobro '
            || Pv_codigoerror;
         RETURN;
      EXCEPTION
         WHEN NO_DATA_FOUND
         THEN
            Pv_codigoerror := NULL;
      END;

      BEGIN
         --cuentas con bloqueo por si acaso
         SELECT a.cuen_saldo_bloqueado
           INTO Ln_bloqueo
           FROM CAPTA_CUENTAS_SOCIOS a
          WHERE     a.codigo_socio = Pn_codigo_socio
                AND a.codigo_producto = Pn_codigo_producto
                AND a.cuen_numero_cuenta = Pn_cuen_numero_cuenta
                AND a.codigo_empresa = Pn_codigo_empresa
                AND ROWNUM = 1;
      EXCEPTION
         WHEN NO_DATA_FOUND
         THEN
            Ln_bloqueo := 0;
      END;

      IF Ln_bloqueo <> 0
      THEN
         Pv_codigoerror :=
               'No puede liquidar esta cuenta porque tiene Saldo Bloqueado de $'
            || Ln_bloqueo;
         RETURN;
      END IF;
  END P_VALIDACIONES_GENERALES;


    --================================================================  
  PROCEDURE P_GRABAR_CABECERA( Pn_Codigo_Empresa     in number,
                               Pn_codigo_usuario     in number,
                                 Pn_Codigo_Sucursal    in number,
                                 Pn_Codigo_Agencia     in number,
                                 Pn_Codigo_Moneda      in number,
                                 Pn_Codigo_Socio       in number,
                                 Pv_Motivo_Deduccion   in varchar2,
                                 Pn_Total_Cuentas      in number,
                                 Pn_Total_Deduccion    in number,
                                 Pn_Total_Efectivo     in number,
                                 Pn_Total_Liquidacion  in number,
                                 Pv_Observaciones      in varchar2,
                                 Pn_Codigo_Liquidacion out number,
                                 Pv_Motivo_salida      in varchar2,
                                 Pv_Error              out varchar2) 
  IS      

            
      CURSOR c_numero_liquidacion IS
             SELECT secuencia
             FROM   CONF_SECUENCIAS_SISTEMA
             WHERE  codigo_empresa   = Pn_Codigo_Empresa
             AND    codigo_secuencia = 15  --Secuencia de la Liaquidacion de cuentas
             FOR UPDATE OF secuencia;
  BEGIN     
       --Valida permisos
       p_valida_permisos_opciones(Pn_codigo_usuario, --pn_codigo_usuario

                                  'C12_F_CAJ10_LC', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos  
  /*Pv_Error:=  Pn_Total_Efectivo ;
                 return; */
      for s in c_numero_liquidacion loop
           Pn_Codigo_Liquidacion := s.secuencia + 1;
           UPDATE CONF_SECUENCIAS_SISTEMA
           SET    secuencia = Pn_Codigo_Liquidacion
           WHERE  current of c_numero_liquidacion;
      end loop;

    IF Pn_Total_Efectivo = Pn_Total_Liquidacion THEN
        begin
          insert into CAPTA_CUENTAS_LIQUIDADAS 
                 values(Pn_Codigo_Liquidacion,Pn_Codigo_Socio,sysdate,Pv_Observaciones,Pv_Motivo_Deduccion,
                        Pn_Total_Deduccion,Pn_Total_Cuentas,Pn_Codigo_Empresa,Pn_Codigo_Sucursal,
                        Pn_Codigo_Agencia,Pn_Codigo_Moneda,Pn_Total_Liquidacion,Pv_Motivo_salida,Pn_codigo_usuario);
        exception when others then
            Pv_error:='Error al Grabar la cabecera de la Liquidacion. '||sqlerrm;
            return;
        end;    
      end if;
      
      --PARA RESTAR EL EL VALOR DEL LIMITE DEL 5% DE LOS CERTIFICADOS DE APROTACION
      PK_LIQUIDACION_CUENTAS.P_REPORTE ( Pn_Total_Liquidacion );
  
  END P_GRABAR_CABECERA;

    --================================================================  
  PROCEDURE P_GRABAR_DETALLE( Pn_Codigo_Empresa         in number,
                              Pn_Codigo_Sucursal       in number,
                              Pn_Codigo_Agencia        in number,
                              Pn_Codigo_Tipo_Cli       in number,
                              Pn_Codigo_Act_financiera in number,
                              Pn_Codigo_Moneda         in number,
                              Pn_Codigo_Producto       in number,
                              Pn_Codigo_Socio          in number,
                              Pn_Codigo_Usuario        in number,
                              Pn_Cuen_Numero_cuenta    in number,
                              Pn_Cuen_saldo_Total      in number,
                              Pn_Cuen_saldo_Disp       in number,
                              Pn_Cuen_Provision        in number,
                              Pv_Cuen_Nombre           in varchar2,
                              Pn_Total_Deduccion       in number,
                              Pv_Observaciones         in varchar2,
                              Pv_Host                  in varchar2,
                              Pn_Codigo_Liquidacion    in number,
                              Pn_NumeroTrx             out number,
                              PV_LICITUD               OUT VARCHAR2,
                              Pv_Estado_Deb_Ded        in out varchar2,--controla para q genere solamente una vez el debito de la deduccion
                              Pv_Error                 out varchar2) 
                              
  IS
    Ln_transaccion           number:=0;
    Ln_ConceptoTransaccion   number:=0;
    Lv_Cedula                varchar2(30):=null;
    Ln_SucursalSocio         number:=0;
    LN_CTAS_ACTIVAS          number:=0;  
    Ln_codigo_socio          number:=0;
    
    ln_codigo_estado         number:=0;
  BEGIN
    begin
      /*select mcli_numero_id,codigo_sucursal into Lv_Cedula,Ln_SucursalSocio from socios 
      where codigo_socio=Pn_Codigo_Socio
      and codigo_empresa=Pn_Codigo_Empresa;*/
      SELECT p.numero_identificacion,( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag)
      INTO Lv_Cedula, Ln_SucursalSocio
      FROM VIMACOOP.pers_personas p
           left  join VIMACOOP.pers_personas_naturales pn     on pn.codigo_persona  = p.codigo_persona
           left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
      WHERE p.codigo_persona = Pn_Codigo_Socio;      
    exception when no_data_found then
      Pv_Error:='NO existe el socio..';
    end;
    
        --==ACTIVAR LAS CUENTAS INACTIVAS
    begin
      select codigo_estado
      into ln_codigo_estado
      from capta_cuentas_socios
      where codigo_socio = pn_codigo_socio
      and codigo_producto = pn_codigo_producto
      and cuen_numero_cuenta = pn_cuen_numero_cuenta;
    exception when others then
      Pv_Error:='Exception: Obtener estado de la cuenta: SOCIO: ' || pn_codigo_socio || ' PRODUCTO: ' || pn_codigo_producto || ' CUENTA: ' || pn_cuen_numero_cuenta || ' -- ' || sqlerrm;
      return;
    end;
    
    if ln_codigo_estado = 2 then
      Pv_Error:='No se puede liquida una cuenta cerrada: SOCIO: ' || pn_codigo_socio || ' PRODUCTO: ' || pn_codigo_producto || ' CUENTA: ' || pn_cuen_numero_cuenta;
      return;
    end if;
    --==FIN ACTIVAR LAS CUENTAS INACTIVAS
    
    if pn_codigo_producto = 2 then
      --===Eliminamos al usuario de la pagina web
      begin
        PK_SERVICIOS_WEB.P_RESETEA_USUARIO (pn_codigo_empresa,--     in number,
                                            pn_codigo_socio,--       in number,
                                            Lv_Cedula,--         in varchar2,
                                            pn_codigo_sucursal,--   in number,
                                            pn_codigo_usuario,--    in number,
                                            Pv_Host,--pv_nombre_maquina    in varchar2,
                                            'RESETEO POR LIQUIDACION DE CUENTAS.',--pv_observaciones     in varchar2,
                                            Pv_Error --             out varchar2
                                            );
        if Pv_Error is not null then
          Pv_Error:= 'Error ELIMINA USUARIO: ' ||  Pv_Error;
          return;
        end if;
      exception when others then
        Pv_Error:= 'Exception BD ELIMINA USUARIO: ' ||  sqlerrm;
        return;
      end;
      --=====
    end if;
    
    begin
      P_VALIDA_CIERRE_CUENTAS(pn_codigo_socio,--         in number,
                              pn_codigo_empresa,--       in number,
                              pn_codigo_producto,--      in number,
                              pn_cuen_numero_cuenta,--   in number,
                              pv_error --                out varchar2
                              );
      if pv_error is not null then
        return;
      end if;
    exception when others then
      pv_error:='Exception BD: Valida cierre cuenta procedimiento: ' || sqlerrm;
      return;
    end;  
      
    --PROVISION POR C/U DE LAS CUENTAS DIFERENTES AL PRODCUTO DE CERTIFICADOS Y SI ES CERO YA NO HACE NADA
    IF Pn_Cuen_Provision > 0 AND Pn_Codigo_Producto NOT IN (2) THEN
      --este select es para sacar la transaccion CON EL TIP0_ID=7
      begin
       SELECT codigo_transaccion,codigo_concepto
       INTO   Ln_transaccion, Ln_ConceptoTransaccion
       FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
       WHERE  codigo_empresa        = Pn_Codigo_Empresa
       AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
       AND    codigo_act_financiera = Pn_Codigo_Act_financiera
       AND    codigo_producto       = Pn_Codigo_Producto
       AND    id_transa             = 7
       AND    rownum                = 1;
      EXCEPTION WHEN OTHERS THEN
        Pv_Error := 'No existe la transaccion del producto '||Pn_Codigo_Producto|| ' con id7..';
        return;
      END;  

      PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                           Pn_Codigo_Act_financiera,
                                           Pn_Codigo_Tipo_Cli,
                                           Pn_Codigo_Producto,
                                           Pn_Codigo_Moneda,
                                           Ln_ConceptoTransaccion,
                                           Pn_Cuen_Numero_cuenta,
                                           Lv_Cedula,
                                           Ln_transaccion,
                                           'LIQ_CTA_INT'||Pn_Codigo_Liquidacion,
                                           round(nvl(Pn_Cuen_Provision,0),2),
                                           '0',
                                           Pv_Observaciones,
                                           Pn_Codigo_Sucursal,
                                           Pn_Codigo_Agencia,
                                           Pv_Host,
                                           Pn_Codigo_Usuario,
                                           Ln_SucursalSocio,
                                           null, --cuenta contable que mod. en transa
                                           Pn_NumeroTrx,
                                           Pv_Error);
      if Pv_Error is not null then
        Pv_Error:=Pv_Error;
        return;
      end if; 
    end if;

  --genera el costo de deduccion
    IF Pn_Cuen_saldo_Disp>=Pn_Total_Deduccion and Pv_Estado_Deb_Ded='T' THEN
      --este select es para sacar la transaccion CON EL TIP0_ID=9
      begin
        SELECT codigo_transaccion,codigo_concepto
        INTO   Ln_transaccion, Ln_ConceptoTransaccion
        FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
        WHERE  codigo_empresa        = Pn_Codigo_Empresa
        AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
        AND    codigo_act_financiera = Pn_Codigo_Act_financiera
        AND    codigo_producto       = Pn_Codigo_Producto
        AND    id_transa             = 9
        AND    rownum                = 1;
      EXCEPTION WHEN OTHERS THEN
        Pv_Error:='No existe la transaccion del producto '||Pn_Codigo_Producto|| ' con id 9..';
        return;
      END;  

      PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                           Pn_Codigo_Act_financiera,
                                           Pn_Codigo_Tipo_Cli,
                                           Pn_Codigo_Producto,
                                           Pn_Codigo_Moneda,
                                           Ln_ConceptoTransaccion,
                                           Pn_Cuen_Numero_cuenta,
                                           Lv_Cedula,
                                           Ln_transaccion,
                                           'LIQ_CTA_DEDUCCION'||Pn_Codigo_Liquidacion,
                                           round(nvl(Pn_Total_Deduccion,0),2),
                                           '0',
                                           Pv_Observaciones,
                                           Pn_Codigo_Sucursal,
                                           Pn_Codigo_Agencia,
                                           Pv_Host,
                                           Pn_Codigo_Usuario,
                                           Ln_SucursalSocio,
                                           null, --cuenta contable que mod. en transa
                                           Pn_NumeroTrx,
                                           Pv_Error);
      if Pv_Error is not null then
        Pv_Error:=Pv_Error;
        return;
      end if; 
      Pv_Estado_Deb_Ded:='F';
    END IF;
    
    --GENERO LAS TRANSACCIONES DEL TOTAL PARA CADA CUENTA
    --este select es para sacar la transaccion CON EL TIP0_ID=8
    begin
      SELECT codigo_transaccion,codigo_concepto
      INTO   Ln_transaccion, Ln_ConceptoTransaccion
      FROM   CONF_CODIGO_CONCEPTOS_TRAN_TN
      WHERE  codigo_empresa        = Pn_Codigo_Empresa
      AND    codigo_tipo_cli       = Pn_Codigo_Tipo_Cli
      AND    codigo_act_financiera = Pn_Codigo_Act_financiera
      AND    codigo_producto       = Pn_Codigo_Producto
      AND    id_transa             = 8
      AND    rownum                = 1;
    EXCEPTION WHEN OTHERS THEN
      Pv_Error:='No existe la transaccion del producto '||Pn_Codigo_Producto|| ' con id 8..';
      return;
    END;  
          
    PK_GENERA_MOVIMIENTOS.P_TRANSACCION (Pn_Codigo_Empresa,
                                         Pn_Codigo_Act_financiera,
                                         Pn_Codigo_Tipo_Cli,
                                         Pn_Codigo_Producto,
                                         Pn_Codigo_Moneda,
                                         Ln_ConceptoTransaccion,
                                         Pn_Cuen_Numero_cuenta,
                                         Lv_Cedula,
                                         Ln_transaccion,
                                         'LIQ_CTA'||Pn_Codigo_Liquidacion,
                                         Pn_Cuen_saldo_Total+Pn_Cuen_Provision,
                                         '0',
                                         Pv_Observaciones,
                                         Pn_Codigo_Sucursal,
                                         Pn_Codigo_Agencia,
                                         Pv_Host,
                                         Pn_Codigo_Usuario,
                                         Ln_SucursalSocio,
                                         null, --cuenta contable que mod. en transa
                                         Pn_NumeroTrx,
                                         PV_LICITUD,
                                         Ln_codigo_socio,
                                         Pv_Error);
    if Pv_Error is not null then
      Pv_Error:=Pv_Error;
      return;
    end if; 
    
     BEGIN
       INSERT INTO CAPTA_DET_CUENTAS_LIQUIDADAS  values (Pn_Codigo_Socio, 
                                                        Pn_Codigo_Producto, 
                                                        Pn_Codigo_Moneda, 
                                                        Pn_Cuen_Numero_cuenta,
                                                        Pn_Cuen_saldo_Total, 
                                                        Pn_Cuen_saldo_Disp, 
                                                        Pv_Cuen_Nombre, 
                                                        Pn_Codigo_Act_financiera,
                                                        Pn_Codigo_Empresa, 
                                                        Pn_Codigo_Tipo_Cli, 
                                                        Pn_Codigo_Usuario, 
                                                        Pv_Host, 
                                                        Pv_Observaciones,
                                                        Pn_Cuen_Provision, 
                                                        sysdate, 
                                                        Pn_Codigo_Liquidacion,
                                                        'LIQ_CTA '||Pn_Codigo_Liquidacion);
    exception when others then
      Pv_Error := 'Error al grabar el detalle de la Liquidacion...'||sqlerrm;
      return;
    END;
    
     -- coloca el estado de cerrada.
    update capta_cuentas_socios
    set codigo_estado=2, cuen_fecha_cierre=sysdate
    where cuen_numero_cuenta=Pn_Cuen_Numero_cuenta
    and codigo_producto=Pn_Codigo_Producto
    and codigo_act_financiera=Pn_Codigo_Act_financiera
    and codigo_socio=Pn_Codigo_Socio;
   
  
    SELECT COUNT(*) INTO LN_CTAS_ACTIVAS 
    FROM CAPTA_CUENTAS_SOCIOS
    WHERE codigo_socio = Pn_Codigo_Socio
    AND CODIGO_ESTADO IN(1,3);
   
    if LN_CTAS_ACTIVAS = 0 then
       P_ACT_ESTADO_SOCIO(Pn_Codigo_Socio,'S',Pv_Error);
       IF Pv_Error IS NOT NULL THEN
        Pv_Error:=Pv_Error;
        RETURN;
       END IF;
    end if;
    
  END P_GRABAR_DETALLE;

    --=================================================================
  PROCEDURE P_COMPLETA_DESGLOSE_EFECTIVO ( Pn_Codigo_Empresa       in number,
                                             Pn_Codigo_moneda        in number,
                                             Pn_codigo_Desglose      in number,
                                             Pn_Cantidad             in number,
                                             Pn_Tipo_cliente         in number,
                                             Pn_Codigo_Producto      in number,
                                             Pn_Codigo_Transaccion   in number,
                                             Pn_Codigo_Concepto      in number,
                                             Pn_NumeroTrx            in Number,
                                             Pv_Error                out Varchar2 )
  IS
  BEGIN
      Pv_Error := null;
      begin
      INSERT INTO CAPTA_TRANSA_DESGLOSE_EFEC_TN VALUES (Pn_Codigo_moneda,
                                                        Pn_codigo_Desglose,
                                                        nvl(Pn_Cantidad,0),
                                                        Pn_Codigo_Producto,
                                                        Pn_Codigo_Empresa,
                                                        1,--actividad_financiera
                                                        Pn_Tipo_cliente,
                                                        Pn_Codigo_Transaccion,
                                                        Pn_Codigo_Concepto,
                                                        Pn_NumeroTrx );
      exception when others then
        Pv_Error := 'Error al insertar el desglose de Efectivo.. '||(sqlerrm);
      end;
  END P_COMPLETA_DESGLOSE_EFECTIVO;

    PROCEDURE P_LISTA_LIQUIDACION (Pn_Codigo_Empresa     IN     NUMBER,
                                  Pn_Codigo_Socio       IN     NUMBER,
                                  C_LISTA_LIQUIDACION      OUT ref_cursor)
    IS
    BEGIN
      OPEN C_LISTA_LIQUIDACION FOR
         SELECT codigo_liquidacion, 
          to_char(fecha_liquidacion,'dd/mm/yyyy') fecha_liquidacion,
          total_liquidacion
           FROM CAPTA_CUENTAS_LIQUIDADAS
          WHERE     CODIGO_SOCIO = Pn_Codigo_Socio
                AND CODIGO_EMPRESA = Pn_Codigo_Empresa;
    END P_LISTA_LIQUIDACION;


    PROCEDURE P_BUSCA_LIQUIDACION (Pn_Codigo_Empresa       IN     NUMBER,
                                  Pn_Codigo_Liquidacion   IN     NUMBER,
                                  C_BUSCA_LIQUIDACION        OUT ref_cursor,
                                  C_BUSCA_CUENTA_LIQ         OUT ref_cursor)
    IS
    BEGIN
      OPEN C_BUSCA_LIQUIDACION FOR
         /*SELECT a.codigo_liquidacion,
                a.codigo_socio,
                   c.mcli_apellido_pat
                || ' '
                || c.mcli_apellido_mat
                || ' '
                || c.mcli_nombres
                   AS nombres,
                c.mcli_numero_id,
                b.codigo_moneda,
                b.descripcion_moneda,
                to_char(a.fecha_liquidacion,'dd/mm/yyyy')fecha_liquidacion,
                a.motivo_deduccion,
                a.valor_deduccion,
                a.total_liquidacion,
                a.saldo_total_cuenta,
                a.observaciones,
                a.motivo_salida
          FROM CAPTA_CUENTAS_LIQUIDADAS a, CONF_MONEDAS b, socios c
          WHERE     a.codigo_socio = c.codigo_socio
                AND a.codigo_moneda = b.codigo_moneda
                AND a.codigo_liquidacion = Pn_Codigo_Liquidacion
                AND a.codigo_empresa = Pn_Codigo_Empresa;*/
         SELECT a.codigo_liquidacion,
                p.codigo_persona as codigo_socio,
                case when p.codigo_tipo_persona = 1 then 
                    pn.apellido_paterno|| ' ' || pn.apellido_materno || ' ' || pn.nombres
                else pnn.razon_social
                end as nombres,
                p.numero_identificacion as mcli_numero_id,
                b.codigo_moneda,
                b.descripcion_moneda,
                to_char(a.fecha_liquidacion,'dd/mm/yyyy') as fecha_liquidacion,
                a.motivo_deduccion,
                a.valor_deduccion,
                a.total_liquidacion,
                a.saldo_total_cuenta,
                a.observaciones,
                a.motivo_salida
           FROM VIMACOOP.pers_personas p
                left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona            
                left join capta_cuentas_liquidadas a on a.codigo_socio = p.codigo_persona 
                left join conf_monedas b on b.codigo_moneda = a.codigo_moneda
          WHERE a.codigo_liquidacion = Pn_Codigo_Liquidacion;                

      OPEN C_BUSCA_CUENTA_LIQ FOR
          SELECT (SELECT codigo_producto
                     FROM conf_productos
                    WHERE     codigo_act_financiera = 1
                          AND codigo_producto =
                                 capta_det_cuentas_liquidadas.codigo_producto
                          AND codigo_empresa = 1)
                     codigo_producto,
                  (SELECT descripcion
                     FROM conf_productos
                    WHERE     codigo_act_financiera = 1
                          AND codigo_producto =
                                 capta_det_cuentas_liquidadas.codigo_producto
                          AND codigo_empresa = 1)
                  nombre_producto,
                  cuen_numero_cuenta,
                  cuen_saldo_total,
                  provision,
                  cuen_saldo_total + provision total,
                ( select  ct.codigo_estado 
                  from capta_cuentas_socios ct
                  where ct.cuen_numero_cuenta = capta_det_cuentas_liquidadas.cuen_numero_cuenta
                  and ct.codigo_producto = capta_det_cuentas_liquidadas.codigo_producto
                  ) as codigo_estado,
                nvl(( select case when ct.codigo_estado = 1 then 'ACTIVA' 
                              when ct.codigo_estado = 3 then 'INACTIVA'
                         else 'NO DEFINIDO' end 
                  from capta_cuentas_socios ct
                  where ct.cuen_numero_cuenta = capta_det_cuentas_liquidadas.cuen_numero_cuenta
                  and ct.codigo_producto = capta_det_cuentas_liquidadas.codigo_producto
                  and ct.codigo_estado in (1,3) 
                ),'NO_DEFINIDO') as descripcion_estado_cuenta
             FROM capta_det_cuentas_liquidadas
            WHERE     codigo_liquidacion = Pn_Codigo_Liquidacion
                  AND codigo_empresa = Pn_Codigo_Empresa
         ORDER BY CODIGO_PRODUCTO;
    END P_BUSCA_LIQUIDACION;

   PROCEDURE P_VALIDA_PRESTAMOS (Pn_codigo_empresa       IN     NUMBER,
                                 Pn_codigo_socio         IN     NUMBER,
                                 Pn_cuen_numero_cuenta   IN     NUMBER,
                                 Pv_estado                  OUT VARCHAR2,
                                 Pv_codigoerror             OUT VARCHAR2)
   IS
      Pn_cuenta   NUMBER (10);
   BEGIN
      Pv_codigoerror := NULL;
      Pv_estado := NULL;

      SELECT c.cuen_numero_cuenta
        INTO Pn_cuenta
        FROM CAPTA_CUENTAS_SOCIOS c,
             (SELECT a.codigo_moneda, a.codigo_producto, a.ncuenta
                FROM CRED_RELACION_CUENTAS_CAPTA a, CRED_CREDITOS b
               WHERE     a.numero_credito = b.numero_credito
                     AND b.estado_cred = 'L'
                     AND A.ACREDITA = 'S') d
       WHERE     c.codigo_moneda = d.codigo_moneda
             AND c.codigo_producto = d.codigo_producto
             AND c.cuen_numero_cuenta = d.ncuenta
             AND codigo_socio = Pn_codigo_socio
             AND cuen_numero_cuenta = Pn_cuen_numero_cuenta
             AND codigo_empresa = Pn_codigo_empresa
             AND ROWNUM = 1;

      Pv_estado := 'N';
      Pv_codigoerror :=
         'No puede liquidar esta cuenta porque tiene Credito Pendiente';
   EXCEPTION
      WHEN OTHERS
      THEN
         Pv_estado := 'S';
   END;

   PROCEDURE P_VALIDA_CTAS_BLOQUEADASCRED (
      Pn_codigo_empresa       IN     NUMBER,
      Pn_cuen_numero_cuenta   IN     NUMBER,
      Pn_codigo_producto      IN     NUMBER,
      Pv_estado                  OUT VARCHAR2,
      Pv_codigoerror             OUT VARCHAR2)
   IS
      Pn_cuenta   NUMBER (10);
   BEGIN
      Pv_codigoerror := NULL;
      Pv_estado := NULL;

      BEGIN
         SELECT cuen_numero_cuenta
           INTO Pn_cuenta
           FROM CAPTA_CUENTAS_BLOQUEADAS
          WHERE     cuen_numero_cuenta = Pn_cuen_numero_cuenta
                AND codigo_producto = Pn_codigo_producto
                AND codigo_bloqueo = 2
                AND valor_bloqueo > 0
                AND codigo_empresa = Pn_codigo_empresa
                AND ROWNUM = 1;

         Pv_estado := 'N';
         Pv_codigoerror :=
            'Esta cuenta se encuentra Bloqueada por Pignoracion';
         RETURN;
      EXCEPTION
         WHEN OTHERS
         THEN
            Pv_estado := 'S';
      END;

      BEGIN
         SELECT cuen_numero_cuenta
           INTO Pn_cuenta
           FROM CAPTA_CUENTAS_BLOQUEADAS
          WHERE     cuen_numero_cuenta = Pn_cuen_numero_cuenta
                AND codigo_producto = Pn_codigo_producto
                AND codigo_bloqueo = 8
                AND valor_bloqueo > 0
                AND codigo_empresa = Pn_codigo_empresa
                AND ROWNUM = 1;

         Pv_estado := 'N';
         Pv_codigoerror :=
            'Esta cuenta se encuentra Bloqueada por Minimo en Ahorros';
         RETURN;
      EXCEPTION
         WHEN OTHERS
         THEN
            Pv_estado := 'S';
      END;

      BEGIN
         SELECT cuen_numero_cuenta
           INTO Pn_cuenta
           FROM CAPTA_CUENTAS_BLOQUEADAS
          WHERE     cuen_numero_cuenta = Pn_cuen_numero_cuenta
                AND codigo_producto = Pn_codigo_producto
                AND valor_bloqueo > 0
                AND codigo_empresa = Pn_codigo_empresa
                AND ROWNUM = 1;

         Pv_estado := 'N';
         Pv_codigoerror :=
            'Esta cuenta se encuentra Bloqueada por Algun Motivo.. Por favor revise la cuenta...';
         RETURN;
      EXCEPTION
         WHEN OTHERS
         THEN
            Pv_estado := 'S';
      END;
   EXCEPTION
      WHEN OTHERS
      THEN
         Pv_estado := 'S';
   END;

   PROCEDURE P_VALIDA_CTAS_BLOQUEADASCHEQ (
      Pn_codigo_empresa       IN     NUMBER,
      Pn_cuen_numero_cuenta   IN     NUMBER,
      Pn_codigo_producto      IN     NUMBER,
      Pv_estado                  OUT VARCHAR2,
      Pv_codigoerror             OUT VARCHAR2)
   IS
      Pn_cuenta   NUMBER (10);
   BEGIN
      Pv_codigoerror := NULL;
      Pv_estado := NULL;

      SELECT cuen_numero_cuenta
        INTO Pn_cuenta
        FROM CAPTA_CUENTAS_BLOQUEADAS
       WHERE     cuen_numero_cuenta = Pn_cuen_numero_cuenta
             AND codigo_producto = Pn_codigo_producto
             AND codigo_bloqueo = 1
             AND valor_bloqueo > 0
             AND codigo_empresa = Pn_codigo_empresa
             AND ROWNUM = 1;

      Pv_estado := 'N';
      Pv_codigoerror :=
         'Esta cuenta se encuentra Bloqueada por Cheques Pendientes';
   EXCEPTION
      WHEN OTHERS
      THEN
         Pv_estado := 'S';
   END;

   PROCEDURE P_VALIDA_AH_PROGRAMADO (Pn_codigo_empresa   IN     NUMBER,
                                     Pn_codigo_socio     IN     NUMBER,
                                     Pn_cuenta           IN     NUMBER,
                                     Pv_estado              OUT VARCHAR2,
                                     Pv_codigoerror         OUT VARCHAR2)
   IS
      Pn_socio   NUMBER (10);
   BEGIN
      Pv_codigoerror := NULL;
      Pv_estado := NULL;

      SELECT a.codigo_socio
        INTO Pn_socio
        FROM CAPTA_CAB_AHORRO_PROGRAMADO a, CAPTA_CUENTAS_AHORRO_PROG b
       WHERE     a.codigo_ahorro_lp = b.codigo_ahorro_lp
             AND b.cuen_numero_cuenta = Pn_cuenta
             AND a.codigo_socio = Pn_codigo_socio
             AND a.estado = 'N'
             AND a.codigo_empresa = Pn_codigo_empresa
             AND ROWNUM = 1;


      Pv_estado := 'N';
      Pv_codigoerror :=
         'No puede liquidar esta cuenta porque tiene Ahorro Prog. Pendiente';
   EXCEPTION
      WHEN OTHERS
      THEN
         Pv_estado := 'S';
   END;


   PROCEDURE P_VALIDA_PLAZOFIJO (Pn_codigo_empresa    IN     NUMBER,
                                 Pn_codigo_socio      IN     NUMBER,
                                 Pn_cuenta            IN     NUMBER,
                                 Pv_estado               OUT VARCHAR2,
                                 Pn_codigo_producto   IN     NUMBER,
                                 Pv_codigoerror          OUT VARCHAR2)
   IS
      Pn_socio   NUMBER (10);
   BEGIN
      Pv_codigoerror := NULL;
      Pv_estado := NULL;

      SELECT a.codigo_socio
        INTO Pn_socio
        FROM CAPTA_CERTIFICADOS_DEPOSITO a, CAPTA_CUENTAS_CERT_DEPOSITO b
       WHERE     a.codigo_plazo = b.codigo_plazo
             AND b.cuen_numero_cuenta = Pn_cuenta
             AND a.codigo_socio = Pn_codigo_socio
             AND a.estado = 'P'
             AND a.codigo_empresa = Pn_codigo_empresa
             AND b.codigo_producto = Pn_codigo_producto
             AND ROWNUM = 1;


      Pv_estado := 'N';
      Pv_codigoerror :=
         'No puede liquidar esta cuenta porque tiene Plazo Fijo Pendiente';
   EXCEPTION
      WHEN OTHERS
      THEN
         Pv_estado := 'S';
   END;


   PROCEDURE P_VALIDA_CUENTAS (Pn_codigo_empresa       IN     NUMBER,
                               Pn_codigo_socio         IN     NUMBER,
                               Pn_cuen_numero_cuenta   IN     NUMBER,
                               Pn_codigo_producto      IN     NUMBER,
                               Pv_estado                  OUT VARCHAR2,
                               Pv_codigoerror             OUT VARCHAR2)
   IS
      Pn_bloqueo                 NUMBER (10);
      ln_codigo_act_financiera   NUMBER;
      ln_estado                  NUMBER;
   BEGIN
      Pv_codigoerror := NULL;
      Pv_estado := NULL;

      BEGIN
         SELECT a.cuen_saldo_bloqueado,
                a.codigo_act_financiera,
                codigo_estado
           INTO Pn_bloqueo, ln_codigo_act_financiera, ln_estado
           FROM CAPTA_CUENTAS_SOCIOS a
          WHERE     a.codigo_socio = Pn_codigo_socio
                AND a.codigo_producto = Pn_codigo_producto
                AND a.cuen_numero_cuenta = Pn_cuen_numero_cuenta
                AND a.codigo_empresa = Pn_codigo_empresa
                AND ROWNUM = 1;
      EXCEPTION
         WHEN NO_DATA_FOUND
         THEN
            Pn_bloqueo := 0;
      END;

      IF Pn_bloqueo <> 0
      THEN
         Pv_estado := 'N';
         Pv_codigoerror :=
               'No puede liquidar esta cuenta porque tiene Saldo Bloqueado de $'
            || Pn_bloqueo;
      ELSE
         Pv_estado := 'S';
      END IF;

      IF Pn_bloqueo <> 0
      THEN
         Pv_estado := 'N';
         Pv_codigoerror :=
               'No puede liquidar esta cuenta porque tiene Saldo Bloqueado de $'
            || Pn_bloqueo;
      ELSE
         Pv_estado := 'S';
      END IF;
   EXCEPTION
      WHEN OTHERS
      THEN
         Pv_estado := 'S';
   END;
   --------------------------------
    PROCEDURE P_MOTIVOS_SALIDA(PV_ERROR                  OUT VARCHAR2, -- ERROR QUE DEVUELVE EL PAQUETE
                              C_CONSULTA                OUT ref_cursor)                                                              
    IS  
    BEGIN

           OPEN C_CONSULTA for
                 SELECT * FROM SEPS_T33_MOTIVO_SALIDA               
                 ORDER BY ORDEN;

    EXCEPTION WHEN OTHERS THEN
        Pv_Error:=sqlerrm;
    END P_MOTIVOS_SALIDA; 

  --=================================================================================
  PROCEDURE P_GRABAR_SOLI_LIQ_CUENTA(  Pn_Codigo_Empresa     in number,
                                       Pn_codigo_usuario     in number,
                                       Pn_Codigo_Sucursal    in number,
                                       Pn_Codigo_Agencia     in number,
                                       Pn_Codigo_Moneda      in number,
                                       Pn_Codigo_Socio       in number,
                                       Pv_Numero_id          in varchar2,
                                       Pn_Estado             in varchar2,
                                       Pv_Motivo_salida      in varchar2,
                                       Pv_Otro_Motivo_salida in varchar2,
                                       Pv_Error              out varchar2)
  IS
  ln_existe number :=0;
  LN_EDAD number:= null;
  Lv_Cedula varchar2(30):=null;
  BEGIN
        --Valida permisos
        p_valida_permisos_opciones(Pn_codigo_usuario, --pn_codigo_usuario
                                  'B36_F_SOLI_LIQUID_CTA', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
        if pv_error is not null then 
          return;
        end if;
       --fin validacion permisos

        BEGIN
          /*SELECT to_number(TRUNC(SYSDATE)-SING_FECNACI)/365 , s.mcli_numero_id
          INTO LN_EDAD, Lv_Cedula
          FROM SOCIOS_SOLISOC_PERS_NATURAL NAT,SOCIOS S
          WHERE NAT.CODIGO_SOCIO = S.CODIGO_SOCIO
          AND NAT.CODIGO_SOCIO=Pn_Codigo_Socio;*/
          SELECT to_number(TRUNC(SYSDATE)-pn.fecha_nacimiento)/365, 
                 p.numero_identificacion
          INTO ln_edad, Lv_Cedula
          FROM VIMACOOP.pers_personas p
               left  join VIMACOOP.pers_personas_naturales pn     on pn.codigo_persona  = p.codigo_persona
               left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
          WHERE p.codigo_persona = Pn_Codigo_Socio;                               
        EXCEPTION WHEN NO_DATA_FOUND THEN
          LN_EDAD :=20;
        END;
              IF (LN_EDAD<18) THEN  -- menor de edad
                    SELECT COUNT(*) 
                    INTO ln_existe 
                    FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS s
                    WHERE s.codigo_socio = Pn_codigo_socio
                    AND estado           = 'P';
                                       
                    IF(ln_existe<=2) THEN
                    
                        INSERT INTO CAPTA_SOLI_CUENTAS_LIQUIDADAS
                        VALUES((SELECT 
                        nvl(MAX(CODIGO_SOL_LIQUIDACION),0)+1 
                        FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS
                        WHERE codigo_empresa=Pn_codigo_Empresa),nvl(Pn_codigo_socio,0), Lv_Cedula, 
                        trunc(sysdate), Pn_codigo_Empresa, Pn_Codigo_Sucursal,Pn_Codigo_Agencia, Pn_Codigo_Moneda, Pv_Motivo_salida,
                        nvl(Pv_Otro_Motivo_salida,0),'',Pn_Estado,Pn_codigo_usuario,null,null,
                        NULL,NULL,null);
                        
                     ELSE
                        Pv_Error:= 'Socio ya tiene 2 solicitudes de cierre de cuenta (menor de edad)';
                        RETURN;
                     END IF;  
                                                          
               ELSE --socio mayor de edad
                    SELECT COUNT(*) 
                    INTO ln_existe 
                    FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS s
                    WHERE s.codigo_socio = Pn_codigo_socio
                    AND estado           = 'P';
                                       
                    IF(ln_existe=0) THEN

                        INSERT INTO CAPTA_SOLI_CUENTAS_LIQUIDADAS
                        VALUES((SELECT 
                        nvl(MAX(CODIGO_SOL_LIQUIDACION),0)+1 
                        FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS
                        WHERE codigo_empresa=Pn_codigo_Empresa),nvl(Pn_codigo_socio,0), Lv_Cedula, 
                        trunc(sysdate), Pn_codigo_Empresa, Pn_Codigo_Sucursal,Pn_Codigo_Agencia, Pn_Codigo_Moneda, Pv_Motivo_salida,
                        nvl(Pv_Otro_Motivo_salida,0),'',Pn_Estado,Pn_codigo_usuario,null,null,
                        NULL,NULL,null);
                        
                    ELSE
                        Pv_Error:= 'Socio ya tiene solicitud de cierre de cuenta Socio:'|| Pn_codigo_socio;
                        RETURN;
                    END IF;
                END IF; 
  EXCEPTION WHEN OTHERS THEN
    Pv_Error:=sqlerrm;
  END P_GRABAR_SOLI_LIQ_CUENTA;        

 
  PROCEDURE  P_SOLICITUDES_LIQ_CTAS ( PV_ERROR            OUT VARCHAR2,
                                      C_CONSULTA          OUT ref_cursor)                                                              
  IS  
  BEGIN
           OPEN C_CONSULTA for
    /*      SELECT  CODIGO_SOL_LIQUIDACION, CODIGO_SOCIO, IDENTIFICACION, FECHA_SOLICITUD, CODIGO_SUCURSAL,
                  (SELECT DESCRIPCION FROM SIFV_SUCURSALES 
                   WHERE CODIGO_SUCURSAL=CL.CODIGO_SUCURSAL
                   AND CODIGO_AGENCIA=CL.CODIGO_AGENCIA AND ROWNUM=1) AS SUCURSAL,
                  (SELECT CASE WHEN S.SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT  || ' ' || MCLI_APELLIDO_MAT|| ' ' || MCLI_NOMBRES
                   ELSE S.MCLI_RAZON_SOCIAL  END NOMBRES_SOCIO
                   FROM SOCIOS S
                   WHERE CODIGO_SOCIO=CL.CODIGO_SOCIO ) AS NOMBRES_SOCIO,
                   MOTIVO_SALIDA, OTRO_MOTIVO_SALIDA, OBSERVACION, ESTADO
          FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS CL
          WHERE ESTADO='P';*/
                    /*SELECT  CODIGO_SOL_LIQUIDACION, CODIGO_SOCIO, IDENTIFICACION, FECHA_SOLICITUD, CODIGO_SUCURSAL,
                  (SELECT DESCRIPCION FROM SIFV_SUCURSALES 
                    WHERE CODIGO_SUCURSAL=CL.CODIGO_SUCURSAL
                    AND CODIGO_AGENCIA=CL.CODIGO_AGENCIA AND ROWNUM=1) AS SUCURSAL,
                  (SELECT CASE WHEN S.SING_TIPOPERSONA=1 THEN MCLI_APELLIDO_PAT  || ' ' || MCLI_APELLIDO_MAT|| ' ' || MCLI_NOMBRES
                    ELSE S.MCLI_RAZON_SOCIAL  END NOMBRES_SOCIO
                    FROM SOCIOS S
                    WHERE CODIGO_SOCIO=CL.CODIGO_SOCIO ) AS NOMBRES_SOCIO,
                   MOTIVO_SALIDA, OTRO_MOTIVO_SALIDA, OBSERVACION, ESTADO,
                  
                  (SELECT LISTAGG(cuen_numero_cuenta, ', ') WITHIN GROUP (ORDER BY cuen_numero_cuenta) 
                   FROM CAPTA_CUENTAS_SOCIOS 
                   WHERE CODIGO_SOCIO=CL.CODIGO_SOCIO
                   AND CODIGO_PRODUCTO IN (SELECT CODIGO_PRODUCTO 
                                           FROM CONF_PRODUCTOS
                                           WHERE CODIGO_PRODUCTO=2
                                           AND CODIGO_GRUPO=5 
                                           AND ESTADO='A')) AS COD_CERTIFICADO,
                  
                  (SELECT SUM(NVL(CUEN_SALDO_TOTAL,0)) FROM CAPTA_CUENTAS_SOCIOS 
                   WHERE CODIGO_SOCIO=CL.CODIGO_SOCIO
                   AND CODIGO_PRODUCTO IN (SELECT CODIGO_PRODUCTO 
                                           FROM CONF_PRODUCTOS
                                           WHERE CODIGO_PRODUCTO=2 
                                           AND CODIGO_GRUPO=5 
                                           AND ESTADO='A')) AS TOT_CERTIFICADOS
          FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS CL
          WHERE ESTADO IN ('P','E');*/
           SELECT  codigo_sol_liquidacion, 
                   codigo_socio, 
                   identificacion, 
                   fecha_solicitud, 
                   codigo_sucursal,
                 
                 ( select descripcion from sifv_sucursales 
                   where codigo_sucursal = cl.codigo_sucursal
                   and codigo_agencia    = cl.codigo_agencia and rownum=1
                 ) as sucursal,

                 ( select case when p.codigo_tipo_persona = 1 then 
                                pn.apellido_paterno|| ' ' || pn.apellido_materno || ' ' || pn.nombres
                          else pnn.razon_social
                          end  nombres
                   from VIMACOOP.pers_personas p
                        left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                        left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                   where p.codigo_persona = cl.codigo_socio 
                 ) as nombres_socio,
                     
                   motivo_salida, 
                   otro_motivo_salida, 
                   observacion, 
                   estado,
                   
                 ( select listagg(cuen_numero_cuenta, ', ') within group (order by cuen_numero_cuenta) 
                   from capta_cuentas_socios 
                   where codigo_socio = cl.codigo_socio
                   and codigo_producto in (select codigo_producto 
                                           from conf_productos
                                           where codigo_producto = 2
                                           and codigo_grupo      = 5 
                                           and estado            = 'A')
                 ) as cod_certificado,
                                      
                 ( select sum(nvl(cuen_saldo_total,0)) from capta_cuentas_socios 
                   where codigo_socio = cl.codigo_socio
                   and codigo_producto in (select codigo_producto 
                                           from conf_productos
                                           where codigo_producto = 2 
                                           and codigo_grupo      = 5 
                                           and estado            = 'A')
                 ) as tot_certificados
                                             
           FROM capta_soli_cuentas_liquidadas cl
           WHERE estado in ('P','E');          

  EXCEPTION WHEN OTHERS THEN
      Pv_Error:=sqlerrm;
  END P_SOLICITUDES_LIQ_CTAS; 
  
  --====================================================================
  --====================================================================
  PROCEDURE P_ACT_SOLICITUD_LIQ_CTAS (  Pn_CODIGO_SOLICITUD   in number,
                                        Pn_codigo_usuario     in number,
                                        Pn_Codigo_Socio       in number,
                                        Pv_observacion        in VARCHAR2,
                                        Pv_estado             in VARCHAR2,
                                        PV_ERROR              OUT VARCHAR2)
   IS
   BEGIN

       --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'B37_F_APROB_LIQUID_CTA', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   pv_error);
       if pv_error is not null then 
          return;
       end if;
       --fin validacion permisos
       if Pv_estado='A' then --aprobado
         UPDATE CAPTA_SOLI_CUENTAS_LIQUIDADAS SET  ESTADO        =  Pv_estado,
                                                   OBSERVACION   =  Pv_observacion,
                                                   fecha_aprobacion=sysdate,
                                                   fecha_caduca=trunc(sysdate+90) 
                WHERE CODIGO_SOL_LIQUIDACION  =  Pn_CODIGO_SOLICITUD 
                AND CODIGO_SOCIO              =  Pn_Codigo_Socio;
                Pv_error:= '';
       end if;
              
       if Pv_estado='E' then --eliminado
         UPDATE CAPTA_SOLI_CUENTAS_LIQUIDADAS SET  ESTADO = Pv_estado,
                                                   OBSERVACION = Pv_observacion,
                                                   FECHA_ANULA_CIERRE = sysdate,
                                                   USUARIO_ANULA_CIERRE = Pn_codigo_usuario
                WHERE CODIGO_SOL_LIQUIDACION  =  Pn_CODIGO_SOLICITUD 
                AND CODIGO_SOCIO              =  Pn_Codigo_Socio;
                Pv_error:= '';
       end if;
              
       if Pv_estado not in ('A','E') then 
         UPDATE CAPTA_SOLI_CUENTAS_LIQUIDADAS SET  ESTADO        =  Pv_estado,
                                                   OBSERVACION   =  Pv_observacion
                WHERE CODIGO_SOL_LIQUIDACION  =  Pn_CODIGO_SOLICITUD 
                AND CODIGO_SOCIO              =  Pn_Codigo_Socio;
                Pv_error:= '';
              
       end if;                                         
  EXCEPTION WHEN OTHERS THEN
      Pv_Error:=sqlerrm;
  END P_ACT_SOLICITUD_LIQ_CTAS; 
  
    --====================================================================
  --====================================================================
  PROCEDURE P_ACT_ESTADO_SOCIO (pn_codigo_socio   in number,
                                pv_liquida_cuenta in varchar2,
                                PV_ERROR          OUT VARCHAR2)
                                
   IS
    LN_CTAS_ACTIVAS number:=0;
   
   BEGIN
     
     if pv_liquida_cuenta='S' then
      SELECT COUNT(*) INTO LN_CTAS_ACTIVAS 
      FROM CAPTA_CUENTAS_SOCIOS
      WHERE codigo_socio = Pn_Codigo_Socio
      AND CODIGO_ESTADO IN(1,3);
       
       /*if LN_CTAS_ACTIVAS =0 then
        update socios_solisoc_datos_generales
        set sing_estado_soli = 2-- 2 socio eliminado
        where codigo_socio = pn_codigo_socio
        and sing_estado_soli =1;
       end if;*/
     end if;
     
  EXCEPTION WHEN OTHERS THEN
      Pv_Error:='Error al momento de actualizar el estado del socio...' ||sqlerrm;
  END P_ACT_ESTADO_SOCIO; 

  --====================================================================
  --====================================================================
  --SOLO CARGA LA PLANTILLA DE EXCEL
  PROCEDURE P_CARGA_MASIVA_CUENTAS (Pn_CodigoEmpresa    in number,
                                    Pd_FechaAprobacion  in date,
                                    Pv_NroActa          in varchar2,
                                    Pn_CodigoSocio      in number,
                                    Pn_CodigoMotivo     in varchar2,
                                    Pv_Observacion      in varchar2,
                                    Pn_codigoUsuario    in varchar2,
                                    pn_bandera          in number,
                                    PV_ERROR            OUT VARCHAR2)
  IS
  BEGIN

    if pn_bandera=0 then
      insert into capta_cab_carga_ctas_x_liq
      values (Pn_CodigoEmpresa, Pv_NroActa, Pd_FechaAprobacion, sysdate,'P',Pn_codigoUsuario,null,null,null);
      
      insert into capta_det_carga_ctas_x_liq
      values
        (Pn_CodigoEmpresa, Pv_NroActa, Pn_CodigoSocio, Pn_CodigoMotivo, 
         Pv_observacion,Pn_codigoUsuario);
    end if;
  
    if pn_bandera>=1 then
      insert into capta_det_carga_ctas_x_liq
      values
        (Pn_CodigoEmpresa, Pv_NroActa, Pn_CodigoSocio, Pn_CodigoMotivo, 
         Pv_observacion,Pn_codigoUsuario);
    end if;                                   
    
    
  EXCEPTION WHEN OTHERS THEN
      Pv_Error:='Error al momento de insertar, el archivo ya se encuentra cargado con el Nro de acta. '||Pv_NroActa ||'. CABECERA' ||sqlerrm;
  END P_CARGA_MASIVA_CUENTAS; 

  --====================================================================
  --====================================================================
  --SOLO CARGA LA PLANTILLA DE EXCEL
  PROCEDURE P_CARGA_MASIVA_CUENTAS_DET (Pn_CodigoEmpresa    in number,
                                        Pd_FechaAprobacion  in date,
                                        Pv_NroActa          in varchar2,
                                        Pn_CodigoSocio      in number,
                                        Pn_CodigoMotivo     in varchar2,
                                        Pv_Observacion      in varchar2,
                                        Pn_codigoUsuario    in varchar2,
                                        PV_ERROR            OUT VARCHAR2)
  IS
    ln_existe_cab number:=0;
  BEGIN
      
      begin
        select count(*) into ln_existe_cab 
        from capta_cab_carga_ctas_x_liq
        where nro_acta_concejoadm=Pv_NroActa 
        and codigo_empresa=Pn_CodigoEmpresa;
      exception when others then
        ln_existe_cab:=0;
      end;
      
      if ln_existe_cab = 0 then
        Pv_Error:='No existe el Nro. de Acta ingresado en la carga del archivo actual..';
        return;
      end if;          

      insert into capta_det_carga_ctas_x_liq
      values
        (Pn_CodigoEmpresa, Pv_NroActa, Pn_CodigoSocio, Pn_CodigoMotivo, 
         Pv_observacion,Pn_codigoUsuario);
    
    
  EXCEPTION WHEN OTHERS THEN
      Pv_Error:='Error al momento de insertar, el archivo ya se encuentra cargado con el Nro de acta. '||Pv_NroActa ||'. DETALLE ' ||sqlerrm;
  END P_CARGA_MASIVA_CUENTAS_DET; 

  --====================================================================
  --====================================================================
  --MUESTRA EL DETALLE DE LA CARGA
  PROCEDURE P_LISTA_CARGA_PENDIENTES_DET ( Pn_CodigoEmpresa   in number,
                                           Pv_NroActa         in varchar2,
                                           C_LISTA_DETALLE    OUT ref_cursor,
                                           PV_ERROR           OUT VARCHAR2)
  IS
  BEGIN
    OPEN C_LISTA_DETALLE FOR
      SELECT * FROM capta_det_carga_ctas_x_liq 
      where nro_acta_concejoadm=Pv_NroActa 
      and codigo_empresa=Pn_CodigoEmpresa;
    
  EXCEPTION WHEN OTHERS THEN
      Pv_Error:='Error...' ||sqlerrm;
  END P_LISTA_CARGA_PENDIENTES_DET; 
  --====================================================================
  --====================================================================
  --ENVIA TODOS LAS CARGAS EN ESTADO PENDIENTE
  PROCEDURE P_LISTA_CARGA_CTAS_PENDIENTES ( Pn_CodigoEmpresa    in number,
                                            C_LISTA_CARGAS      OUT ref_cursor,
                                            PV_ERROR            OUT VARCHAR2)
  IS
  BEGIN
    OPEN C_LISTA_CARGAS FOR
      SELECT * FROM CAPTA_CAB_CARGA_CTAS_X_LIQ 
      where estado_carga='P'
      and codigo_empresa=Pn_CodigoEmpresa;    
  EXCEPTION WHEN OTHERS THEN
      Pv_Error:='Error...' ||sqlerrm;
  END P_LISTA_CARGA_CTAS_PENDIENTES; 

  --====================================================================
  --====================================================================
  --ELIMINA LA CARGA DEL DETALLE Y ACTUALIZA LA CABEBERA COMO AUDITORIA A ELIMINADO  
  PROCEDURE P_ELIMINA_CARGA_MASIVA_CUENTAS (Pn_CodigoEmpresa    in number,
                                            Pv_NroActa          in varchar2,
                                            Pn_codigoUsuario    in varchar2,
                                            PV_ERROR            OUT VARCHAR2)
  IS
  BEGIN
    begin
      delete from CAPTA_DET_CARGA_CTAS_X_LIQ
      where nro_acta_concejoadm=Pv_NroActa
      and codigo_empresa=Pn_CodigoEmpresa;
    exception when others then
      Pv_Error:='Error al momento de Eliminar el detalle de la carga...' ||sqlerrm;
    end;
    
    begin
      update CAPTA_CAB_CARGA_CTAS_X_LIQ set codigo_usuario_elimina=Pn_codigoUsuario, 
                                            fecha_elimina=sysdate,
                                            estado_carga='E'
      where nro_acta_concejoadm=Pv_NroActa 
      and estado_carga='P'
      and codigo_empresa=Pn_CodigoEmpresa;
    exception when others then
      Pv_Error:='Error al momento de actualizar como eliminado la carga ...' ||sqlerrm;
    end;
    
  EXCEPTION WHEN OTHERS THEN
      Pv_Error:='Error al momento de insertar...' ||sqlerrm;
  END P_ELIMINA_CARGA_MASIVA_CUENTAS; 

  --====================================================================
  --====================================================================
  
  --UNA VEZ CARGADO A LA BANDEJA YA NO PUEDE ELIMINAR
  PROCEDURE P_CARGA_MASIVA_A_LIQUIDAR ( Pn_CodigoEmpresa    in number,
                                        Pv_NroActa          in varchar2,
                                        Pn_Codigo_Sucursal  in number,
                                        Pn_Codigo_Agencia   in number,
                                        Pn_codigoUsuario    in number,
                                        PV_ERROR            OUT VARCHAR2)
  IS
    ln_existe number :=0;
    LN_EDAD number:= null;
    Lv_Cedula varchar2(30):=null;
  BEGIN
    for c in (select a.*,b.fecha_aprobacion from capta_det_carga_ctas_x_liq a,capta_cab_carga_ctas_x_liq b,capta_cuentas_socios c
              where a.nro_acta_concejoadm=b.nro_acta_concejoadm
              and a.codigo_empresa=a.codigo_empresa
              and a.codigo_socio=c.codigo_socio
              and a.codigo_empresa=c.codigo_empresa
              and c.codigo_producto=2
              and c.codigo_estado<>2
              and b.estado_carga='P'
              and a.nro_acta_concejoadm=Pv_NroActa 
              and a.codigo_empresa=Pn_CodigoEmpresa)
    loop
        
        BEGIN
          /*SELECT to_number(TRUNC(SYSDATE)-SING_FECNACI)/365 , s.mcli_numero_id
          INTO LN_EDAD, Lv_Cedula
          FROM SOCIOS_SOLISOC_PERS_NATURAL NAT,SOCIOS S
          WHERE NAT.CODIGO_SOCIO = S.CODIGO_SOCIO
          AND NAT.CODIGO_SOCIO=c.codigo_socio;*/
          SELECT to_number(TRUNC(SYSDATE)-pn.fecha_nacimiento)/365, 
                 p.numero_identificacion
          INTO ln_edad, Lv_Cedula
          FROM VIMACOOP.pers_personas p
               left  join VIMACOOP.pers_personas_naturales pn     on pn.codigo_persona  = p.codigo_persona
               left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
          WHERE p.codigo_persona = c.codigo_socio;           
        EXCEPTION WHEN NO_DATA_FOUND THEN
          LN_EDAD :=20;
        END;
        
        IF (LN_EDAD<18) THEN  -- menor de edad
          SELECT COUNT(*) 
          INTO ln_existe 
          FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS s
          WHERE s.codigo_socio = c.codigo_socio
          AND estado           IN  ('P','A');
                                        
          IF(ln_existe<=2) THEN
            INSERT INTO CAPTA_SOLI_CUENTAS_LIQUIDADAS
            VALUES((SELECT nvl(MAX(CODIGO_SOL_LIQUIDACION),0)+1 
                    FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS
                    WHERE codigo_empresa=Pn_codigoEmpresa),
                    nvl(c.codigo_socio,0), 
                    Lv_Cedula, 
                    trunc(sysdate), 
                    Pn_codigoEmpresa, 
                    Pn_Codigo_Sucursal,
                    Pn_Codigo_Agencia, 
                    1,--codigo_moneda, 
                    c.codigo_motivo,
                    null,
                    c.observacion,
                    'A',--aprobado
                    Pn_codigoUsuario,
                    c.fecha_aprobacion,
                    trunc(c.fecha_aprobacion+90),
                    NULL,
                    NULL,
                    c.nro_acta_concejoadm);
          ELSE
            UPDATE CAPTA_SOLI_CUENTAS_LIQUIDADAS SET ESTADO =  'A',
                                                     OBSERVACION = c.observacion,
                                                     fecha_aprobacion=c.fecha_aprobacion,
                                                     fecha_caduca=trunc(c.fecha_aprobacion+90)
            WHERE CODIGO_SOCIO=c.codigo_socio
            and codigo_empresa=Pn_CodigoEmpresa;
            Pv_error:= '';
          END IF;  
                                                                      
        ELSE --socio mayor de edad
          SELECT COUNT(*) 
          INTO ln_existe 
          FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS s
          WHERE s.codigo_socio = c.codigo_socio
          AND estado           IN  ('P','A');
                                                             
          IF(ln_existe=0) THEN
            INSERT INTO CAPTA_SOLI_CUENTAS_LIQUIDADAS
            VALUES((SELECT 
                    nvl(MAX(CODIGO_SOL_LIQUIDACION),0)+1 
                    FROM CAPTA_SOLI_CUENTAS_LIQUIDADAS
                    WHERE codigo_empresa=Pn_codigoEmpresa),
                    nvl(c.codigo_socio,0), 
                    Lv_Cedula, 
                    trunc(sysdate), 
                    Pn_codigoEmpresa, 
                    Pn_Codigo_Sucursal,
                    Pn_Codigo_Agencia, 
                    1,--codigo_moneda, 
                    c.codigo_motivo,
                    null,
                    c.observacion,
                    'A',--aprobado
                    Pn_codigoUsuario,
                    c.fecha_aprobacion,
                    trunc(c.fecha_aprobacion+90),
                    NULL,
                    NULL,
                    c.nro_acta_concejoadm);
          ELSE
            UPDATE CAPTA_SOLI_CUENTAS_LIQUIDADAS SET ESTADO =  'A',
                                                     OBSERVACION = c.observacion,
                                                     fecha_aprobacion=c.fecha_aprobacion,
                                                     fecha_caduca=trunc(c.fecha_aprobacion+90)
            WHERE CODIGO_SOCIO=c.codigo_socio
            and codigo_empresa=Pn_CodigoEmpresa;
            Pv_error:= '';
          END IF;
        END IF; 
    end loop;              

    begin
      update CAPTA_CAB_CARGA_CTAS_X_LIQ set estado_carga='C',
                                            codigo_usuario_confirma_carga=Pn_codigoUsuario
      where nro_acta_concejoadm=Pv_NroActa 
      and estado_carga='P'
      and codigo_empresa=Pn_CodigoEmpresa;
    exception when others then
      Pv_Error:='Error al momento de actualizar como eliminado la carga ...' ||sqlerrm;
    end;
    

    
  EXCEPTION WHEN OTHERS THEN
      Pv_Error:='Error al momento de insertar...' ||sqlerrm;
  END P_CARGA_MASIVA_A_LIQUIDAR; 

  --====================================================================
  --====================================================================
  --debe correr al fin de dia 21:00
  -- CONDICIONES PARA EL CIERRE DE CUENTAS
  PROCEDURE P_CONDICIONES ( Pn_CodigoEmpresa    in number,
                            Pn_codigoUsuario    in varchar2,
                            PV_ERROR            OUT VARCHAR2)
  IS
  BEGIN
  
    for c in (select *
              from CAPTA_SOLI_CUENTAS_LIQUIDADAS a
              where estado='A'
              and fecha_caduca<=trunc(sysdate)
              and codigo_empresa=Pn_CodigoEmpresa)
    loop
          UPDATE CAPTA_SOLI_CUENTAS_LIQUIDADAS SET  ESTADO = 'E',
                                                   OBSERVACION = 'Anulacion Automatica pasado 90 dias desde la fecha de aprobacion',
                                                   FECHA_ANULA_CIERRE = sysdate,
                                                   USUARIO_ANULA_CIERRE = Pn_codigoUsuario
          WHERE CODIGO_SOL_LIQUIDACION = c.codigo_sol_liquidacion
          AND CODIGO_SOCIO = c.codigo_socio
          AND CODIGO_EMPRESA = Pn_CodigoEmpresa;
      
    end loop;            
    
  EXCEPTION WHEN OTHERS THEN
      Pv_Error:='Error al momento de insertar...' ||sqlerrm;
  END P_CONDICIONES; 

  --====================================================================
  --====================================================================
  -- CONTROL DE LOS CERTFICADOS DE APORTACION POR CADA LIQUIDACION DE CUENTA
  PROCEDURE P_REPORTE ( Pn_ValorLiquidacion in number)
  IS
  BEGIN
    
    update CAPTA_PARAM_LIQ_CTAS_310305 a set a.valor_para_control=valor_para_control-Pn_ValorLiquidacion;
    --commit;
    
  END P_REPORTE; 

  
  --====================================================================
  --====================================================================
  -- MENSAJE DE LIMITE DE LOS CERTFICADOS DE APORTACION 
  PROCEDURE P_MENSAJES (Pn_CodigoEmpresa in number,
                        Pv_NroActa       in varchar2, 
                        Pv_error         out varchar2)
  IS
    Ln_Valor NUMBER(16,2):=0;
    Ln_ValorCarga  number:=0;
  BEGIN

    select VALOR_PARA_CONTROL INTO LN_VALOR FROM CAPTA_PARAM_LIQ_CTAS_310305;    



    select sum(cuen_saldo_total)  
    into Ln_ValorCarga
    from capta_cab_carga_ctas_x_liq a,capta_det_carga_ctas_x_liq b, capta_cuentas_socios c
    where a.nro_acta_concejoadm=b.nro_acta_concejoadm
    and a.codigo_empresa=b.codigo_empresa
    and a.estado_carga in ('P','C')
    and b.codigo_socio=c.codigo_socio
    and a.codigo_empresa=c.codigo_empresa
    and codigo_producto=2 
    and codigo_estado<>2
    and trim(upper(codigo_motivo)) not in ('RF');
    
    Ln_valor := Ln_valor-Ln_ValorCarga;
    --Ln_valor := 0;
    Pv_error:=null;
    
    --Se elimina la validacion 
    --Solicita Maria Eugenia mediante un correo 02/08/2023 W.A.
    /*if Ln_valor <= 0 then
      Pv_error := 'No puede realizar la carga ha superado el limite maximo del 5% permitido..';-- V.Carga '|| Ln_ValorCarga || ' C. ' ||LN_VALOR;
    end if;*/
    
  END P_MENSAJES; 

  --=====================================
  --=====================================
    PROCEDURE P_VALIDA_CIERRE_CUENTAS(pn_codigo_socio         in number,
                                    pn_codigo_empresa       in number,
                                    pn_codigo_producto      in number,
                                    pn_cuen_numero_cuenta   in number,
                                    pv_error                out varchar2)
  IS
    --==VALIDACION CIERRE CUENTA
    ln_existe_repre             number:=0;
    ln_codigo_socio_me          number:=0;
    ln_existe_tarjetas          number:=0;
    Lv_Cedula                   varchar2(15):=null;
    lv_mensaje_cuentas          varchar2(32000):=null;
    ln_existe_cuentas_repre     number:=0;
    ln_edad                     number:=0;
    ln_secuencia_tarjeta_coop   number:=0;
    ln_existe_val_TD            number:=0;
    --==
  BEGIN
    begin
      SELECT P1.NUMERO_IDENTIFICACION
      into Lv_Cedula 
      FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_DATOS_PRIN_PERSONA(pn_codigo_socio)) P1;
      
    exception when no_data_found then
      Pv_Error:='No existe el socio: ' || pn_codigo_socio || ' por favor verifique la informacion.';
    end;
    
    --==VALIDACION CIERRE CUENTA
    if pn_codigo_producto = 2 then
      
      --==Verificamos si existen cuentas activas.
      lv_mensaje_cuentas:=null;
      for cta in (select cs.codigo_socio, cs.codigo_producto, cp.descripcion,cs.cuen_numero_cuenta, 
                         (case when cs.codigo_estado  = 1 then 'ACTIVA'
                              when cs.codigo_estado  = 2 then 'CERRADA'
                              when cs.codigo_estado  = 3 then 'INACTIVA'
                                else 'NO DEFINIDO' end) estado_cuenta
                  from capta_cuentas_socios cs,
                       conf_productos cp
                  where  cs.codigo_socio = pn_codigo_socio
                  and cs.codigo_estado in (1, 3)
                  and cs.codigo_producto not in (2)
                  and cs.codigo_producto = cp.codigo_producto
                  and cp.codigo_act_financiera = 1)
      loop
        lv_mensaje_cuentas:=lv_mensaje_cuentas || ' Producto: ' || cta.codigo_producto || ' ' || cta.descripcion || ' Cuenta: ' ||  cta.cuen_numero_cuenta || ' Estado: ' || cta.estado_cuenta || '<br>'; 
      end loop;
      
      if lv_mensaje_cuentas is not null then
        pv_error:= 'No se puede realizar el cierre de certificados debido a que las siguientes cuentas estan activas: <br>' || lv_mensaje_cuentas;
        return;
      end if; 
      --====
      
      --====Verificamos is existe contratos de debitos automaticos===--
      lv_mensaje_cuentas:=null;
      for cont in(select pp.codigo_contrato, pp.cuenta_tarjeta_debito
                  from MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO pp
                  where estado = 'A'
                  and codigo_socio = pn_codigo_socio)
      loop
        lv_mensaje_cuentas:=lv_mensaje_cuentas || ' Nro. Contrato: ' || cont.codigo_contrato || ' Cuenta: ' ||  cont.cuenta_tarjeta_debito || '<br>'; 
      end loop;
      
      if lv_mensaje_cuentas is not null then
        pv_error:= 'No se puede realizar el cierre de certificados debido a que las siguientes contratos de debitos automaticos estan activos: <br>' || lv_mensaje_cuentas;
        return;
      end if; 
      --======
      
                 
      --==Menor de edad==--
      /*select count(*)
      into ln_existe_repre 
      from capta_cuentas_socios
      where tipo_cuenta = 'ME'
      and cod_menor_edad = pn_codigo_socio;
      
      begin
        if ln_existe_repre > 0 then
          select codigo_socio
          into ln_codigo_socio_me 
          from capta_cuentas_socios
          where tipo_cuenta = 'ME'
          and cod_menor_edad = pn_codigo_socio;
          
          Pv_Error:= 'El socios es representa de un menor de edad, codigo del menor: ' || ln_codigo_socio_me;
          return;
        end if;
      exception when others then
        Pv_Error:= 'Exception BD: Datos menor edad: ' || sqlerrm;
        return;
      end;*/
      --===
      
      --==Representates==--
      ln_codigo_socio_me:=0;
      begin
        for rep in (SELECT rp.CODIGO_PERSONA, 
                    (SELECT DESCRIPCION 
                     FROM VIMACOOP.SIFV_TIPOS_REPRESENTANTES 
                     WHERE CODIGO = CODIGO_TIPO_REPRESENTANTE) TIPO,
                    pn.fecha_nacimiento
                    FROM VIMACOOP.PERS_REPRESENTANTES rp
                    inner join vimacoop.pers_personas_naturales pn on pn.codigo_persona = rp.codigo_persona
                    WHERE rp.CODIGO_PERSONA_REPRES = pn_codigo_socio
                    and rp.codigo_tipo_representante = 1)
        loop
          select count(*)
          into ln_existe_repre 
          from VIMACOOP.PERS_PERSONAS
          where codigo_tipo_persona = 1
          and codigo_persona = rep.codigo_persona;
          
          if ln_existe_repre > 0 then
            select f_edad_socio(rep.fecha_nacimiento,sysdate)
            into ln_edad 
            from dual;
            
            if ln_edad < 18 then
              select count(*)--Verificamos que las cuentas del menor esten activas o inactivas
              into ln_existe_cuentas_repre
              from capta_cuentas_socios
              where codigo_socio = rep.codigo_persona
              and codigo_estado not in(2);
              
              if ln_existe_cuentas_repre > 0 then
                Pv_Error:= 'No se puede cerrar la cuenta de certificados debido a que es '|| rep.tipo||' del socio ' || rep.codigo_persona;
                return;
              end if;
            end if;
          end if;
          
          /*select count(*)--Verificamos que las cuentas del representante esten activas.
          into ln_existe_cuentas_repre
          from capta_cuentas_socios
          where codigo_socio = rep.codigo_persona
          and codigo_estado not in(2);

          if ln_existe_cuentas_repre > 0 then
            Pv_Error:= 'No se puede cerrar la cuenta de certificados debido a que es '|| rep.tipo||' del socio ' || rep.codigo_persona;
          end if;
          return;*/
        end loop;
        
      exception when no_data_found then
        ln_codigo_socio_me:=0;
      end;
      --====
    end if;
    
    
    if pn_codigo_producto not in (2) then
      --==Valida tarjeta de credito==--
      begin
        --0 - NORMAL
        --4 - TARJETA EXTRAVIADA: Bloqueo temporal permitido a pesar de tener deudas pendientes.
        --5 - TARJETA ROBADA: Bloqueo temporal permitido a pesar de tener deudas pendientes.
        --6 - CANCELADA POR FRAUDE: Bloqueo temporal permitido a pesar de tener deudas pendientes.
        --99 - BLOQUEO TEMPORAL: Bloqueo temporal permitido a pesar de tener deudas pendientes.
        
        --Obtenemos la ultima secuencia del registro de socio.
        select nvl(max(secuencia_tarjeta_coop),0)
        into ln_secuencia_tarjeta_coop
        from tc_tarjetas_activas
        where codigo_socio = Pn_Codigo_Socio;

     /*   select count(*)
        into ln_existe_tarjetas
        from tc_tarjetas_activas
        where codigo_socio = Pn_Codigo_Socio
        and estado_tarjeta in (0, 4, 5, 6, 99)
        and cuen_numero_cuenta = pn_cuen_numero_cuenta
        and secuencia_tarjeta_coop = ln_secuencia_tarjeta_coop;
        
        if ln_existe_tarjetas > 0 then
          Pv_Error:= 'No se puede cerrar la cuenta: ' || Pn_Cuen_Numero_cuenta || ' debido a que tiene activo una tarjeta de credito.';
          return;
        end if;
        
      exception when others then
        Pv_Error:= 'Exception BD: Verifica tarjetas credito: ' || sqlerrm;
        return;
      end; */
      --=====
      
      --==Valida Tarjeta de debito==--
  /*    ln_existe_tarjetas:=0;
      begin
        select count(*)
        into ln_existe_tarjetas
        from T_TARJETAS_ACT_CMS
        where numidentificacion = Lv_Cedula
        and estado = 'N'
        and cuenta = Pn_Cuen_Numero_cuenta;
        
        if ln_existe_tarjetas > 0 then
          Pv_Error:= 'No se puede cerrar la cuenta: ' || Pn_Cuen_Numero_cuenta || ' debido a que tiene activo una tarjeta de debito.';
          return;
        end if;
      exception when others then
        Pv_Error:= 'Exception BD: Verifica tarjetas debito: ' || sqlerrm;
        return;
      end;*/
      --===
       
       
       -- cambio 02082024
       --==Req 3335 VALIDACION CIERRE DE CUENTAS
       --= 1 CANCELADO POR CLIENTE
       --= 2 CANCELADO POR EMISOR
       --= 3 CLIENTE NO DESEA TARJETA
       --==
       if pn_codigo_producto = 1 then
         select count(*)
         into ln_existe_tarjetas
         from tc_tarjetas_activas
         where codigo_socio = Pn_Codigo_Socio
         and estado_tarjeta not in (1, 2, 3)
         and cuen_numero_cuenta = pn_cuen_numero_cuenta
         and secuencia_tarjeta_coop = ln_secuencia_tarjeta_coop;
         
         if ln_existe_tarjetas > 0 then
           Pv_Error:= 'TCR No se puede cerrar la cuenta: ' || Pn_Cuen_Numero_cuenta || ' debido a que tiene activo una tarjeta de credito.';
           return;
         end if;
       end if;
     exception when others then
       Pv_Error:= 'Exception BD: Verifica tarjetas credito: ' || sqlerrm;
       return;
     end;
     --=====
     
     --==Valida Tarjeta de debito==--
     ln_existe_tarjetas:=0;
     BEGIN
       if pn_codigo_producto = 1 then
         for td in(select tab.*
                     from (select a.valor_cobro, 
                                   a.fecha_renovacion, 
                                 ( select min(cuenta) from T_TARJETAS_ACT_CMS 
                                   where trim(numidentificacion) = trim(a.identificacion)
                                   and trim(tarjetaformateada)   = trim(a.tarjeta_formateada)
                                   and emitida='Y' 
                                   and entregada='Y' 
                                   and estado='N'
                                 ) as cuen_numero_cuenta,
                                       p.codigo_persona        as codigo_socio
                              from VIMACOOP.pers_personas p
                                   left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                   left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                   left  join tjdebit_renovacion_tarjeta a on  a.identificacion = p.numero_identificacion
                              where a.estado_cobro = 'P'
                              and   a.tipo_gestion = 'C' --cobro o debito
                              and   trunc(fecha_renovacion)<=trunc(sysdate)
                           ) tab where tab.cuen_numero_cuenta is not null
                     and tab.codigo_socio = Pn_Codigo_Socio
                     and tab.cuen_numero_cuenta = Pn_Cuen_Numero_cuenta
           )
         loop
           lv_mensaje_cuentas:= lv_mensaje_cuentas || ' SOCIO MANTIENE DEUDA PENDIENTE EN SU TARJETA DE DÉBITO VALOR: ' || td.valor_cobro || '<br>';
         end loop;
         
         if lv_mensaje_cuentas is not null then
           pv_error:= ' ' || lv_mensaje_cuentas;
           return;
         end if;
           
         select count(*)
         into ln_existe_tarjetas
         from T_TARJETAS_ACT_CMS
         where numidentificacion = Lv_Cedula
         and estado = 'N'
         and cuenta = Pn_Cuen_Numero_cuenta;
           
         if ln_existe_tarjetas > 0 then
           Pv_Error:= 'No se puede cerrar la cuenta: ' || Pn_Cuen_Numero_cuenta || ' debido a que tiene activo una tarjeta de debito.';
           return;
         end if;
       end if;
     exception when others then
       Pv_Error:= 'Exception BD: Verifica tarjetas debito: ' || sqlerrm;
       return;
     end;
     --===

      
      --==Verificamos los creditos atados a la cuentas de ahorros.
      lv_mensaje_cuentas:=null;
      for cred in (select cr.numero_credito, cr.ncuenta, cc.estado_cred 
                   from cred_relacion_cuentas_capta cr,
                        cred_creditos cc
                   where cr.ncuenta = Pn_Cuen_Numero_cuenta
                   and cc.codigo_socio = pn_codigo_socio
                   and cr.acredita = 'S'
                   and cr.numero_credito = cc.numero_credito
                   and cc.estado_cred not in ('C', 'E', 'N'))
      loop
        lv_mensaje_cuentas:=lv_mensaje_cuentas || ' Credito: ' || cred.numero_credito || ' Estado: ' ||  cred.estado_cred || '<br>'; 
      end loop;
      
      if lv_mensaje_cuentas is not null then
        pv_error:= 'No se puede realizar el cierre de la cuenta ' || Pn_Cuen_Numero_cuenta || ' debido a que estan vigentes los siguientes creditos: <br>' || lv_mensaje_cuentas;
        return;
      end if;
      --=====
      
      --===Validamos los DPF´s pendientes del socio.
      lv_mensaje_cuentas:=null;
      for dpf in (select cd.codigo_plazo, cd.fecha_vencimiento, cc.cuen_numero_cuenta   
                  from capta_certificados_deposito cd,
                       capta_cuentas_cert_deposito cc
                  where cd.estado in ('P')
                  and cd.codigo_plazo = cc.codigo_plazo
                  and cc.cuen_numero_cuenta = Pn_Cuen_Numero_cuenta
                  and cd.codigo_socio = Pn_Codigo_Socio)
      loop
        lv_mensaje_cuentas:=lv_mensaje_cuentas || ' Codigo Plazo: ' || dpf.codigo_plazo || ' Fecha Vencimiento: ' ||  dpf.fecha_vencimiento || '<br>'; 
      end loop;
      
      if lv_mensaje_cuentas is not null then
        pv_error:= 'No se puede realizar el cierre de la cuenta ' || Pn_Cuen_Numero_cuenta || ' debido a que estan vigentes los siguientes certificados de plazo fijo: <br>' || lv_mensaje_cuentas;
        return;
      end if;
      --=====
      
      --==Verificamos si tiene ahorros programados.
      lv_mensaje_cuentas:=null;
      for ahr in (select ap.codigo_ahorro_lp, apc.cuen_numero_cuenta
                  from capta_cab_ahorro_programado ap,
                       CAPTA_CUENTAS_AHORRO_PROG apc
                  where ap.codigo_socio = Pn_Codigo_Socio
                  and ap.estado = 'N'
                  and ap.codigo_ahorro_lp = apc.codigo_ahorro_lp
                  and apc.cuen_numero_cuenta = Pn_Cuen_Numero_cuenta)
     loop
       lv_mensaje_cuentas:=lv_mensaje_cuentas || ' Codigo Ahorro: ' || ahr.codigo_ahorro_lp || '<br>';  
     end loop;             
     
     if lv_mensaje_cuentas is not null then
       pv_error:= 'No se puede realizar el cierre de la cuenta ' || Pn_Cuen_Numero_cuenta || ' debido a que estan vigentes los siguientes ahorros programados: <br>' || lv_mensaje_cuentas;
       return;
     end if;
     --=========
     
     --==Verificamos si tiene ahorros Moviles.
      lv_mensaje_cuentas:=null;
     for ahomov in (select am.codigo_ahorro_movil, am.cuen_numero_cuenta 
                    from CAPTA_AHORRO_MOVIL am
                    where am.cuen_numero_cuenta = Pn_Cuen_Numero_cuenta
                    and am.estado in ('P', 'S'))
     loop
       lv_mensaje_cuentas:=lv_mensaje_cuentas || ' Codigo Ahorro Mov.: ' || ahomov.codigo_ahorro_movil || '<br>';
     end loop;
     
     if lv_mensaje_cuentas is not null then
       pv_error:= 'No se puede realizar el cierre de la cuenta ' || Pn_Cuen_Numero_cuenta || ' debido a que esta vigente el siguiente ahorro movil: <br>' || lv_mensaje_cuentas;
       return;
     end if;
     --======
     
     for fsm in (select fs.codigo_secuencia, fs.cuen_numero_cuenta_av, fs.cuen_numero_cuenta_fs, fs.fecha_vencimiento 
                 from capta_fondo_smart fs
                 where fs.codigo_act_financiera = 1
                 and fs.codigo_socio = Pn_Codigo_Socio
                 and fs.cuen_numero_cuenta_fs = Pn_Cuen_Numero_cuenta
                 and fs.estado = 'N')
     loop
       lv_mensaje_cuentas:=lv_mensaje_cuentas || ' Codigo Fondo Smart: ' || fsm.codigo_secuencia || ' Fecha Vencimiento: ' || fsm.fecha_vencimiento || '<br>';
     end loop;            
     
     if lv_mensaje_cuentas is not null then
       pv_error:= 'No se puede realizar el cierre de la cuenta ' || Pn_Cuen_Numero_cuenta || ' debido a que esta vigente el siguiente Fondo Smart: <br>' || lv_mensaje_cuentas;
       return;
     end if;                
    end if;-- pn_codigo_producto = 1 
    --=====
    
    --=====Verificamos si existe un contrato de debito automatico activo==--
    if pn_codigo_producto = 1 then
      for cont in(select pp.codigo_contrato, pp.cuenta_tarjeta_debito
                    from MDT_PAGOSERVICIOS.PP_CONTRATO_SOCIO pp
                    where estado = 'A'
                    and codigo_socio = pn_codigo_socio
                    and cuenta_tarjeta_debito = Pn_Cuen_Numero_cuenta)
      loop
        pv_error:= 'No se puede realizar el cierre de la cuenta ' || Pn_Cuen_Numero_cuenta ||  ' debido a que esta vigente un contrato de debito automatico Nro. Contrato: '|| cont.codigo_contrato;
        return;
      end loop;
    end if;
    --=====
    
    --=====Verificamos si existe valores pendientes de carga masiva==--
    if pn_codigo_producto = 1 then
      lv_mensaje_cuentas:=null;
      for cm in (select nvl(sum(ag.valor),0) valor
                  from CAPTA_DATOS_ACRED_GRUPORG ag
                  where ag.codigo_socio = pn_codigo_socio
                  --and ag.cuen_numero_cuenta = Pn_Cuen_Numero_cuenta
                  and ag.estado = 'P'
                  --and ag.tipo = 'T'
                  )
      loop
        if cm.valor > 0 then
          lv_mensaje_cuentas:= lv_mensaje_cuentas || 'El socio tiene pendientes cuentas por cobrar de proveedores por valor de:  $ '|| cm.valor || '<br>';
          -- 
        end if;
      end loop;
      
      if lv_mensaje_cuentas is not null then
        pv_error:= ' ' || lv_mensaje_cuentas;
        return;
      end if;
    end if;
    
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD VALIDA CIERRE CUENTAS: ' || sqlerrm;
  END P_VALIDA_CIERRE_CUENTAS; 

  --=====================================
  --=====================================
  PROCEDURE P_VERIFICA_USUARIO_WEB(pn_codigo_socio         in number,
                                   C_DATOS                 OUT ref_cursor,
                                   pv_error                out varchar2)
  IS
  BEGIN
    OPEN C_DATOS FOR
      select * 
      from socios_claves 
      where codigo_socio = pn_codigo_socio;
  EXCEPTION WHEN OTHERS THEN
    pv_error:= 'Exception BD: VERIFICA USUARIO WEB ' || sqlerrm;
  END P_VERIFICA_USUARIO_WEB; 


  
END PK_LIQUIDACION_CUENTAS;
/
