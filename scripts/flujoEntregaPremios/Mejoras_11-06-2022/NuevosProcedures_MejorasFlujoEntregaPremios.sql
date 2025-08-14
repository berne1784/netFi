------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 11-JUNIO-2022
-- Descripcion: Mejoras - Flujo entrega de Premios
------------------------------------------------------

spool NuevoProcedures_MejorasFlujoEntregaPremios.log

/*--------------------------------------------------------------------------------------------------------------------------
------------------------   AGREGAR EL PROCEDIMIENTO EN COOPCREA.PK_COMPRAS  -------------------------------
*--------------------------------------------------------------------------------------------------------------------------*/


/*--------------------------------------------------------------------------------------------------------------------------
                                        DECLARACION DEL PROCEDIMIENTO
*--------------------------------------------------------------------------------------------------------------------------*/
    --===========================================================================
  	--=========================================================================== 
	PROCEDURE P_INGRESOS_OTROS_ING_ENG_CAB_PREMIOS (PN_CODIGO_EMPRESA IN  NUMBER,
                                        PN_CODIGO_SUCURSAL      IN  NUMBER,
                                        PN_CODIGO_AGENCIA       IN  NUMBER,
                                        PN_CODIGO_USUARIO       IN  NUMBER,
                                        PV_CODIGO_DOCUMENTO     IN OUT VARCHAR2,
                                        PV_DESCRIPCION          IN  VARCHAR2,
                                        PV_TIPO_DOCUMENTO       IN  VARCHAR2,
                                        PV_FECHA                IN  DATE,
                                        PN_CODIGO_BODEGA        IN  NUMBER,
                                        PN_VALOR_IVA            IN  NUMBER,
                                        PN_VALOR_SIN_IVA        IN  NUMBER,
                                        PN_PORC_IVA             IN  NUMBER,
                                        PN_COSTO_IVA            IN  NUMBER,
                                        PV_MOTIVO               IN  VARCHAR2,
                                        PV_ESTADO               IN  VARCHAR2,
                                        PN_TOTAL_INGRESO        IN  NUMBER,
                                        PV_CCOM_DOCUMENTO       IN VARCHAR2,
                                        PV_TIPO                 IN  VARCHAR2,
                                        PN_CODIGO_SUC_LOGEO     IN NUMBER,
                                        PV_CODIGO_MAQUINA       IN VARCHAR2,
                                        PV_ERROR                OUT VARCHAR2);

/*--------------------------------------------------------------------------------------------------------------------------
                                        BODY DEL PROCEDIMIENTO
*--------------------------------------------------------------------------------------------------------------------------*/
  --===========================================================================
  --=========================================================================== 
	PROCEDURE P_INGRESOS_OTROS_ING_ENG_CAB_PREMIOS (PN_CODIGO_EMPRESA       IN  NUMBER,
                                        PN_CODIGO_SUCURSAL      IN  NUMBER,
                                        PN_CODIGO_AGENCIA       IN  NUMBER,
                                        PN_CODIGO_USUARIO       IN  NUMBER,
                                        PV_CODIGO_DOCUMENTO     IN OUT VARCHAR2,
                                        PV_DESCRIPCION          IN  VARCHAR2,
                                        PV_TIPO_DOCUMENTO       IN  VARCHAR2,
                                        PV_FECHA                IN  DATE,
                                        PN_CODIGO_BODEGA        IN  NUMBER,
                                        PN_VALOR_IVA            IN  NUMBER,
                                        PN_VALOR_SIN_IVA        IN  NUMBER,
                                        PN_PORC_IVA             IN  NUMBER,
                                        PN_COSTO_IVA            IN  NUMBER,
                                        PV_MOTIVO               IN  VARCHAR2,
                                        PV_ESTADO               IN  VARCHAR2,
                                        PN_TOTAL_INGRESO        IN  NUMBER,
                                        PV_CCOM_DOCUMENTO       IN VARCHAR2,
                                        PV_TIPO                 IN  VARCHAR2,
                                        PN_CODIGO_SUC_LOGEO     IN NUMBER,
                                        PV_CODIGO_MAQUINA       IN VARCHAR2,
                                        PV_ERROR                OUT VARCHAR2)
    IS
    numero number;
    BEGIN
      if PV_CODIGO_DOCUMENTO='NEW' then
          begin
            select TIPO_DOC_NUMERA+1 
            into numero 
            from COMP_TIPO_DOCUMENTOS 
            where CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
            AND TIPO_DOC_CODIGO=PV_TIPO_DOCUMENTO;
          exception when others then
            PV_ERROR:='Error al generar el codigo del ergreso:<br>' || sqlerrm;
            return;
          end; 
           
          if numero is null then
             numero:=1;
          end if;
          
          IF PV_TIPO='I' THEN
            begin
              INSERT INTO COMP_CABECERA_OTROS_INGRESOS(CODIGO_EMPRESA, CODIGO_SUCURSAL, CODIGO_AGENCIA,
                                                       CODIGO_USUARIO, CODIGO_DOCUMENTO, DESCRIPCION,
                                                       TIPO_DOCUMENTO, FECHA, CODIGO_BODEGA, VALOR_IVA,
                                                       VALOR_SIN_IVA, PORC_IVA, COSTO_IVA,
                                                       MOTIVO, ESTADO, TOTAL_INGRESO,CCOM_DOCUMENTO,
                                                       CI_FACTURA, NUM_LINEA)
                                            VALUES(PN_CODIGO_EMPRESA, PN_CODIGO_SUCURSAL, PN_CODIGO_AGENCIA,
                                                   PN_CODIGO_USUARIO, numero, PV_DESCRIPCION,
                                                   PV_TIPO_DOCUMENTO, PV_FECHA, PN_CODIGO_BODEGA, 
                                                   PN_VALOR_IVA, PN_VALOR_SIN_IVA, PN_PORC_IVA,
                                                   PN_COSTO_IVA, PV_MOTIVO, PV_ESTADO,
                                                   PN_TOTAL_INGRESO, PV_CCOM_DOCUMENTO,'.',0);
            exception when others then
              PV_ERROR:='Error al momento de guardar la cabecera de otros ingresos......:<br>' || sqlerrm;
              return;
            end;
         ELSE
           begin
              INSERT INTO COMP_CABECERA_OTROS_EGRESOS(CODIGO_EMPRESA,CODIGO_SUCURSAL,CODIGO_AGENCIA,CODIGO_USUARIO,
                                                      CODIGO_DOCUMENTO,DESCRIPCION,TIPO_DOCUMENTO,FECHA,CODIGO_BODEGA,
                                                      VALOR_IVA,VALOR_SIN_IVA,PORC_IVA,COSTO_IVA,MOTIVO,ESTADO,
                                                      TOTAL_EGRESO,DEP_CODIGO,COM_NUMERO,INVENTARIO,CODIGO_SUC_LOGEO, CODIGO_MAQUINA, FECHA_SISTEMA)
                                            VALUES(PN_CODIGO_EMPRESA,PN_CODIGO_SUCURSAL,PN_CODIGO_AGENCIA,PN_CODIGO_USUARIO,
                                                  numero,PV_DESCRIPCION,PV_TIPO_DOCUMENTO,PV_FECHA,PN_CODIGO_BODEGA,
                                                  PN_VALOR_IVA,PN_VALOR_SIN_IVA,PN_PORC_IVA,PN_COSTO_IVA,PV_MOTIVO,PV_ESTADO,
                                                  PN_TOTAL_INGRESO,0,'Sin Conta','.',PN_CODIGO_SUC_LOGEO, PV_CODIGO_MAQUINA, sysdate);
           exception when others then
              PV_ERROR:='Error al momento de guardar la cabecera de otros egresos:<br>' || sqlerrm;
              return;
           end;
         END IF;
         
         begin
           update COMP_TIPO_DOCUMENTOS 
           set TIPO_DOC_NUMERA=TIPO_DOC_NUMERA+1 
           where CODIGO_EMPRESA=PN_CODIGO_EMPRESA 
           AND TIPO_DOC_CODIGO=PV_TIPO_DOCUMENTO;
           PV_CODIGO_DOCUMENTO:=NUMERO;
         exception when others then
            PV_ERROR:='Error al momento de actualizar la secuencia del documento:<br>' || sqlerrm;
            return;
         end;                        
       end if;
    END P_INGRESOS_OTROS_ING_ENG_CAB_PREMIOS;  

prompt Done. 
spool off