create or replace package PK_CERTIFICADO_DEPOSITO is
  TYPE ref_cursor IS REF CURSOR;

  PROCEDURE P_PROC_CONTAB_CAPTACION_CD(Pn_CodigoTransaccion   in Number,
                                       Pn_ActividadFinanciera in Number,
                                       Pn_Producto            in Number,
                                       Pn_Moneda              in Number,
                                       Pn_TipoCliente         in Number,
                                       Pn_CodigoConcepto      in Number,
                                       Pn_CodigoSucursal      in Number,
                                       Pn_CodigoEmpresa       in Number,
                                       Pn_CodigoUsuario       in Number,
                                       Pn_CodigoTrx           in Number,
                                       Pn_ValorRubro          in Number,
                                       Pn_CodigoProcContable  in Number,
                                       Pd_FechaMovimiento     in Date,
                                       Pn_Cuenta_Contable_Cre in Varchar2,
                                       Pv_CodigoError         out Varchar2);

  PROCEDURE P_PROC_CONTAB_CAPTACION_CD1(Pn_CodigoTransaccion   in Number,
                                        Pn_ActividadFinanciera in Number,
                                        Pn_Producto            in Number,
                                        Pn_Moneda              in Number,
                                        Pn_TipoCliente         in Number,
                                        Pn_CodigoConcepto      in Number,
                                        Pn_CodigoSucursal      in Number,
                                        Pn_CodigoEmpresa       in Number,
                                        Pn_CodigoUsuario       in Number,
                                        Pn_CodigoTrx           in Number,
                                        Pn_ValorRubro          in Number,
                                        Pn_CodigoProcContable  in Number,
                                        Pd_FechaMovimiento     in Date,
                                        Pn_Cuenta_Contable_Cre in Varchar2,
                                        Pv_CodigoError         out Varchar2);
                                 

  PROCEDURE P_CAB_CONTROL_CERTIFICADOS(PN_CODIGO_EMPRESA       IN NUMBER,
                                       PN_SECUENCIA_ID         IN NUMBER,
                                       PN_RANGO_DESDE_CH       IN NUMBER,
                                       PN_RANGO_HASTA_CH       IN NUMBER,
                                       PN_CODIGO_SUCURSAL      IN NUMBER,
                                       PN_CODIGO_AGENCIA       IN NUMBER,
                                       PN_CODIGO_SUCURSAL_DEST IN NUMBER,
                                       PN_CODIGO_AGENCIA_DEST  IN NUMBER,
                                       PN_CODIGO_USUARIO       IN NUMBER,
                                       PD_FECHA_INGRESO        IN DATE,
                                       Pv_codigoerror          OUT VARCHAR2);

  PROCEDURE P_DETALLE_CONTROL_CERTIFICADOS (  PN_CODIGO_EMPRESA         IN NUMBER,
                                              PN_SECUENCIA_ID           IN NUMBER,
                                              PN_CODIGO_SUCURSAL        IN NUMBER,
                                              PN_CODIGO_AGENCIA         IN NUMBER,
                                              PN_CODIGO_SUCURSAL_DEST   IN NUMBER,
                                              PN_CODIGO_AGENCIA_DEST    IN NUMBER,
                                              PN_CODIGO_USUARIO         IN NUMBER,
                                              PD_FECHA_INGRESO          IN DATE,
                                              PV_ESTADO                 IN VARCHAR2,
                                              PN_NUMERO_CERTIFICADO     IN NUMBER,
                                              Pv_codigoerror            OUT VARCHAR2);
                                              
  PROCEDURE P_ACTUALIZA_ESTADO_IMPRESIO(pn_codigo_plazo IN NUMBER,
                                        pn_nro_pago     IN NUMBER);                                                                             

  PROCEDURE P_ACTUALIZA_ESTADO_DOCUMENTO(pn_numero_certificado IN NUMBER,
                                         pn_nuevo_certificado  IN NUMBER,
                                         pn_codigo_sucursal    IN NUMBER,
                                         pn_codigo_usuario     IN NUMBER,
                                         pv_codigo_error       OUT VARCHAR2);         

  PROCEDURE P_PRECANCELACION_CERTDEP( pn_codigo_empresa    IN NUMBER,
                                        pn_codigo_sucursal   IN NUMBER,
                                        pn_codigo_agencia    IN NUMBER,
                                        pn_codigo_usuario    IN NUMBER,
                                        pn_codigo_plazo      IN NUMBER,
                                        pn_codigo_socio      IN NUMBER,
                                        pd_fecha_vence_nue   IN DATE,
                                        pv_razon_precancela  in varchar,
                                        pv_clase_poliza      in varchar2,
                                        pv_error             OUT VARCHAR2);
                                        
  procedure P_ANULA_CERTDEP(PN_CODIGO_PLAZO       IN NUMBER,
                            PN_CODIGO_EMPRESA     IN NUMBER,
                            PN_CODIGO_USUARIO     IN NUMBER,
                            PN_CODIGO_SUCURSAL    IN NUMBER,
                            PV_MAQUINA            IN VARCHAR2,
                            PN_DIAS_PLAZO         IN NUMBER,
                            PN_CODIGO_SUCURSAL_SOCIO IN NUMBER,
                            PV_CODIGO_ERROR OUT VARCHAR2);
                            

  PROCEDURE P_OBTIENE_NOMBRE_SOCIO(PN_CODIGO_SOCIO IN NUMBER,
                                 PV_NOMBRE_SOCIO OUT VARCHAR2,
                                 PV_CODIGO_ERROR OUT VARCHAR2);

  PROCEDURE P_IMPRIME_RET_PF(PV_CODIGO_ERROR         OUT VARCHAR2,
                             PN_CODIGO_SUCURSAL      IN NUMBER,
                             C_LISTA_RET_PF          OUT REF_CURSOR);

  PROCEDURE P_GRABA_RET_PF(PN_CODIGO_PLAZO         IN NUMBER,
                           PN_NRO_PAGO             IN NUMBER,
                           PV_NRO_AUTORIZACION     IN VARCHAR2,
                           PV_NRO_COMPROBANTE      IN VARCHAR2,
                           PN_CODIGO_USUARIO       IN NUMBER,
                           PV_CODIGO_ERROR         OUT VARCHAR2);
                             

PROCEDURE P_PROC_CONTAB_CAPTACION_OPS ( Pn_CodigoTransaccion       in Number,
                                          Pn_ActividadFinanciera     in Number,
                                          Pn_Producto                in Number,
                                          Pn_Moneda                  in Number,
                                          Pn_TipoCliente             in Number,
                                          Pn_CodigoConcepto          in Number,
                                          Pn_CodigoSucursal          in Number,
                                          Pn_CodigoEmpresa           in Number,
                                          Pn_CodigoUsuario           in Number,                             
                                          Pn_CodigoTrx               in Number,
                                          Pn_ValorRubro              in Number,                             
                                          Pn_CodigoProcContable      in Number,
                                          Pd_FechaMovimiento         in Date,
                                          Pn_Cuenta_Contable_Cre     in Varchar2,
                                          Pv_CodigoError                out Varchar2 );
                                          
                                          
PROCEDURE P_CONTAB_CD_ADMIN ( Pn_Codigo_Empresa               in number,
                              Pn_codigo_usuario               in number,
                              ln_codigo_proc_contable         in number,
                              PN_CODIGO_PLAZO                 in number,
                              Pn_NumeroTrx                    in number,
                              pv_error                        out varchar2
                            );


PROCEDURE P_BANDEJA_PRECANCELACIONES(pn_codigo_sucursal   IN NUMBER,
                                     pn_codigo_usuario    IN NUMBER,
                                     pn_codigo_plazo      IN NUMBER,
                                     pn_codigo_socio      IN NUMBER,
                                     pd_fecha_precancelacion IN DATE,  
                                     pv_razon_precancela  VARCHAR2,  
                                     pv_clase_poliza      VARCHAR2,
                                     pv_observaciones     in varchar,
                                     pv_estado_bandeja    in varchar2,
                                     LN_SECUECIA_BANDEJA  OUT VARCHAR2,
                                     Pv_mensaje           out varchar2,
                                     pv_error             OUT VARCHAR2);
                                                                                                         
end PK_CERTIFICADO_DEPOSITO;
/
create or replace package body PK_CERTIFICADO_DEPOSITO is

   PROCEDURE P_PROC_CONTAB_CAPTACION_CD ( Pn_CodigoTransaccion       in Number,
                                          Pn_ActividadFinanciera     in Number,
                                          Pn_Producto                in Number,
                                          Pn_Moneda                  in Number,
                                          Pn_TipoCliente             in Number,
                                          Pn_CodigoConcepto          in Number,
                                          Pn_CodigoSucursal          in Number,
                                          Pn_CodigoEmpresa           in Number,
                                          Pn_CodigoUsuario           in Number,                             
                                          Pn_CodigoTrx               in Number,
                                          Pn_ValorRubro              in Number,                             
                                          Pn_CodigoProcContable      in Number,
                                          Pd_FechaMovimiento         in Date,
                                          Pn_Cuenta_Contable_Cre     in Varchar2,
                                          Pv_CodigoError                out Varchar2 ) is
    Ln_TipoDoc       Number;
    Lv_ComConcepto   Varchar2(400);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number; 
    Ln_CodigoRubro   Number;
    Ln_Cantidad      Number := 0;    
   BEGIN
      Pv_CodigoError := NULL;
      begin
       SELECT tip_doc_codigo, com_concepto, com_estado, null, per_codigo, null
       INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
       FROM   CONF_CABECERA_PROCESOS_CONTA
       WHERE  codigo_proc_contable = Pn_CodigoProcContable
       AND    codigo_moneda        = Pn_Moneda
       AND    codigo_empresa       = Pn_CodigoEmpresa;
      exception when no_data_found then
         Pv_CodigoError := 'No existe definido cabecera de proceso comprobantes '||Pn_CodigoProcContable;
         return;
      end;
     begin
       INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                   trim(Lv_ComConcepto),
                                                   Lv_ComEstado,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoTransaccion,
                                                   Pn_ActividadFinanciera,
                                                   Pn_Producto,
                                                   Lv_RubroOTrx,
                                                   Ln_CodigoRubro,
                                                   Pn_Moneda,
                                                   Pn_TipoCliente,
                                                   Pn_CodigoConcepto,
                                                   Ln_PerCodigo,
                                                   Pn_CodigoUsuario,
                                                   Pn_CodigoTrx,
                                                   Pd_FechaMovimiento,
                                                   Pn_CodigoSucursal );
     exception when others then
         Pv_CodigoError := 'Atencion. Error cab cmpte'||sqlerrm;
         return;
     end;

     for conta in ( SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                    WHERE  codigo_proc_contable = Pn_CodigoProcContable
                    AND    codigo_moneda        = Pn_Moneda
                    AND    codigo_empresa       = Pn_CodigoEmpresa order by numero_linea) loop
         Ln_Cantidad := Ln_Cantidad + 1;
         if conta.com_cre_deb = 'D' then         
           begin  
             INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 1,-- guardo este campo con 1 cuando corresponde a proceso contable conta.com_reingreso,
                                                        conta.tip_cue_codigo,
                                                        conta.cue_codigo,
                                                        conta.com_concepto,
                                                        conta.com_cre_deb,
                                                        conta.com_compromiso,
                                                        conta.com_deven_ga,
                                                        conta.com_deven_in,
                                                        conta.numero_linea,
                                                        Pn_CodigoEmpresa,
                                                        Pn_CodigoProcContable, -- se guarda el codigo del proceso contable Pn_CodigoTransaccion,
                                                        Pn_ActividadFinanciera,
                                                        Pn_Producto,
                                                        null,
                                                        conta.codigo_moneda,
                                                        Pn_CodigoConcepto, 
                                                        Pn_TipoCliente,
                                                        conta.per_codigo,
                                                        Pn_CodigoTrx, 
                                                        Pn_ValorRubro,
                                                        Pd_FechaMovimiento,
                                                        Pn_CodigoSucursal,
                                                        'N');
           exception when others then
               Pv_CodigoError := 'Atencion. Error detalle'||sqlerrm;
               return;
           end;
         end if;
         
         if conta.cue_codigo = Pn_Cuenta_Contable_Cre then
           begin
             INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 1,-- guardo este campo con 1 cuando corresponde a proceso contable conta.com_reingreso,
                                                        conta.tip_cue_codigo,
                                                        conta.cue_codigo,
                                                        conta.com_concepto,
                                                        conta.com_cre_deb,
                                                        conta.com_compromiso,
                                                        conta.com_deven_ga,
                                                        conta.com_deven_in,
                                                        conta.numero_linea,
                                                        Pn_CodigoEmpresa,
                                                        Pn_CodigoProcContable, -- se guarda el codigo del proceso contable Pn_CodigoTransaccion,
                                                        Pn_ActividadFinanciera,
                                                        Pn_Producto,
                                                        null,
                                                        conta.codigo_moneda,
                                                        Pn_CodigoConcepto, 
                                                        Pn_TipoCliente,
                                                        conta.per_codigo,
                                                        Pn_CodigoTrx, 
                                                        Pn_ValorRubro,
                                                        Pd_FechaMovimiento,
                                                        Pn_CodigoSucursal,
                                                        'N');
           exception when others then
               Pv_CodigoError := 'Atencion. Error detalle1'||sqlerrm;
               return;
           end;
         end if;                                                        

     end loop;
     Ln_Cantidad := Ln_Cantidad + 1;
     if Ln_Cantidad = 0 then
         Pv_CodigoError := 'No existe detalle de procesos contables ';
         return;
     end if;
   END;                                      


   PROCEDURE P_PROC_CONTAB_CAPTACION_CD1 ( Pn_CodigoTransaccion       in Number,
                                          Pn_ActividadFinanciera     in Number,
                                          Pn_Producto                in Number,
                                          Pn_Moneda                  in Number,
                                          Pn_TipoCliente             in Number,
                                          Pn_CodigoConcepto          in Number,
                                          Pn_CodigoSucursal          in Number,
                                          Pn_CodigoEmpresa           in Number,
                                          Pn_CodigoUsuario           in Number,                             
                                          Pn_CodigoTrx               in Number,
                                          Pn_ValorRubro              in Number,                             
                                          Pn_CodigoProcContable      in Number,
                                          Pd_FechaMovimiento         in Date,
                                          Pn_Cuenta_Contable_Cre     in Varchar2,
                                          Pv_CodigoError                out Varchar2 ) is
    Ln_TipoDoc       Number;
    Lv_ComConcepto   Varchar2(400);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number; 
    Ln_CodigoRubro   Number;
    Ln_Cantidad      Number := 0;    
   BEGIN
      Pv_CodigoError := NULL;
      begin
       SELECT tip_doc_codigo, com_concepto, com_estado, null, per_codigo, null
       INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
       FROM   CONF_CABECERA_PROCESOS_CONTA
       WHERE  codigo_proc_contable = Pn_CodigoProcContable
       AND    codigo_moneda        = Pn_Moneda
       AND    codigo_empresa       = Pn_CodigoEmpresa;
      exception when no_data_found then
         Pv_CodigoError := 'No existe definido cabecera de proceso comprobantes '||Pn_CodigoProcContable;
         return;
      end;
     begin
       INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                   trim(Lv_ComConcepto),
                                                   Lv_ComEstado,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoTransaccion,
                                                   Pn_ActividadFinanciera,
                                                   Pn_Producto,
                                                   Lv_RubroOTrx,
                                                   Ln_CodigoRubro,
                                                   Pn_Moneda,
                                                   Pn_TipoCliente,
                                                   Pn_CodigoConcepto,
                                                   Ln_PerCodigo,
                                                   Pn_CodigoUsuario,
                                                   Pn_CodigoTrx,
                                                   Pd_FechaMovimiento,
                                                   Pn_CodigoSucursal );
     exception when others then
         Pv_CodigoError := 'Atencion. Error cab cmpte'||sqlerrm;
         return;
     end;

     for conta in ( SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                    WHERE  codigo_proc_contable = Pn_CodigoProcContable
                    AND    codigo_moneda        = Pn_Moneda
                    AND    codigo_empresa       = Pn_CodigoEmpresa order by numero_linea) loop
         Ln_Cantidad := Ln_Cantidad + 1;
         if conta.com_cre_deb = 'D' then         
           begin  
             INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 1,-- guardo este campo con 1 cuando corresponde a proceso contable conta.com_reingreso,
                                                        conta.tip_cue_codigo,
                                                        conta.cue_codigo,
                                                        conta.com_concepto,
                                                        conta.com_cre_deb,
                                                        conta.com_compromiso,
                                                        conta.com_deven_ga,
                                                        conta.com_deven_in,
                                                        conta.numero_linea,
                                                        Pn_CodigoEmpresa,
                                                        Pn_CodigoProcContable, -- se guarda el codigo del proceso contable Pn_CodigoTransaccion,
                                                        Pn_ActividadFinanciera,
                                                        Pn_Producto,
                                                        null,
                                                        conta.codigo_moneda,
                                                        Pn_CodigoConcepto, 
                                                        Pn_TipoCliente,
                                                        conta.per_codigo,
                                                        Pn_CodigoTrx, 
                                                        Pn_ValorRubro,
                                                        Pd_FechaMovimiento,
                                                        Pn_CodigoSucursal,
                                                        'N');
           exception when others then
               Pv_CodigoError := 'Atencion. Error detalle'||sqlerrm;
               return;
           end;
         end if;
         
         if conta.cue_codigo = Pn_Cuenta_Contable_Cre then
           begin
             INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 1,-- guardo este campo con 1 cuando corresponde a proceso contable conta.com_reingreso,
                                                        conta.tip_cue_codigo,
                                                        conta.cue_codigo,
                                                        conta.com_concepto,
                                                        conta.com_cre_deb,
                                                        conta.com_compromiso,
                                                        conta.com_deven_ga,
                                                        conta.com_deven_in,
                                                        conta.numero_linea,
                                                        Pn_CodigoEmpresa,
                                                        Pn_CodigoProcContable, -- se guarda el codigo del proceso contable Pn_CodigoTransaccion,
                                                        Pn_ActividadFinanciera,
                                                        Pn_Producto,
                                                        null,
                                                        conta.codigo_moneda,
                                                        Pn_CodigoConcepto, 
                                                        Pn_TipoCliente,
                                                        conta.per_codigo,
                                                        Pn_CodigoTrx, 
                                                        Pn_ValorRubro,
                                                        Pd_FechaMovimiento,
                                                        Pn_CodigoSucursal,
                                                        'N');
           exception when others then
               Pv_CodigoError := 'Atencion. Error detalle1'||sqlerrm;
               return;
           end;
         end if;                                                        

     end loop;
     Ln_Cantidad := Ln_Cantidad + 1;
     if Ln_Cantidad = 0 then
         Pv_CodigoError := 'No existe detalle de procesos contables ';
         return;
     end if;
   END; 
   
   ----------------
   ----------------      
  ---------------------
  --------------------
  PROCEDURE P_CAB_CONTROL_CERTIFICADOS( PN_CODIGO_EMPRESA       IN NUMBER,
                                        PN_SECUENCIA_ID         IN NUMBER,
                                        PN_RANGO_DESDE_CH       IN NUMBER,
                                        PN_RANGO_HASTA_CH       IN NUMBER,
                                        PN_CODIGO_SUCURSAL      IN NUMBER,
                                        PN_CODIGO_AGENCIA       IN NUMBER,
                                        PN_CODIGO_SUCURSAL_DEST IN NUMBER,
                                        PN_CODIGO_AGENCIA_DEST  IN NUMBER,
                                        PN_CODIGO_USUARIO       IN NUMBER,
                                        PD_FECHA_INGRESO        IN DATE,
                                        Pv_codigoerror          OUT VARCHAR2) IS

  begin  
    Pv_codigoerror:=NULL;
    --Valida permisos
       p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                  'C4_F_PAR_ENTREGA_CERT_DEPOSITO', --pv_codigo_opcion
                                  'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                   Pv_codigoerror);
       if Pv_codigoerror is not null then 
          return;
       end if;
       --fin validacion permisos
    insert into CAPTA_CAB_CONTROLDOC_CERTDEP values(PN_CODIGO_EMPRESA,                                        
                                                    PN_SECUENCIA_ID,
                                                    PN_RANGO_DESDE_CH,
                                                    PN_RANGO_HASTA_CH,
                                                    PN_CODIGO_SUCURSAL,
                                                    PN_CODIGO_AGENCIA,
                                                    PN_CODIGO_SUCURSAL_DEST,
                                                    PN_CODIGO_AGENCIA_DEST,
                                                    PN_CODIGO_USUARIO,
                                                    PD_FECHA_INGRESO);

  exception when others then
      Pv_codigoerror:=('error en CAPTA_CAB_CONTROLDOC_CERTDEP'||' '||sqlerrm);
      rollback;
      RETURN;
  end;                                              

---=====================================================================================================================================
---=====================================================================================================================================


  PROCEDURE P_DETALLE_CONTROL_CERTIFICADOS (  PN_CODIGO_EMPRESA         IN NUMBER,
                                              PN_SECUENCIA_ID           IN NUMBER,
                                              PN_CODIGO_SUCURSAL        IN NUMBER,
                                              PN_CODIGO_AGENCIA         IN NUMBER,
                                              PN_CODIGO_SUCURSAL_DEST   IN NUMBER,
                                              PN_CODIGO_AGENCIA_DEST    IN NUMBER,
                                              PN_CODIGO_USUARIO         IN NUMBER,
                                              PD_FECHA_INGRESO          IN DATE,
                                              PV_ESTADO                 IN VARCHAR2,
                                              PN_NUMERO_CERTIFICADO     IN NUMBER,
                                              Pv_codigoerror            OUT VARCHAR2) is
  begin
    Pv_codigoerror:=NULL;
    insert into CAPTA_DET_CONTROLDOC_CERTDEP VALUES ( PN_CODIGO_EMPRESA,
                                                      PN_SECUENCIA_ID,
                                                      PN_CODIGO_SUCURSAL,
                                                      PN_CODIGO_AGENCIA,
                                                      PN_CODIGO_SUCURSAL_DEST,
                                                      PN_CODIGO_AGENCIA_DEST,
                                                      PN_CODIGO_USUARIO,
                                                      PD_FECHA_INGRESO,
                                                      PN_NUMERO_CERTIFICADO,
                                                      NULL,
                                                      NULL,
                                                      0,
                                                      PV_ESTADO,
                                                      null,
                                                      NULL,
                                                      NULL
                                                      );
  exception when others then
      Pv_codigoerror:=('error en P_DETALLE_CONTROL_CERTIFICADOS'||' '||sqlerrm);
      rollback;
      RETURN;
  end;  

  --------------------------------------
    PROCEDURE P_ACTUALIZA_ESTADO_IMPRESIO(pn_codigo_plazo IN NUMBER,
                                          pn_nro_pago     IN NUMBER) IS
    BEGIN                                          
          UPDATE CAJA_REGISTRA_PAGO_INTERES
          SET ESTADO_IMPRIME='S'
          WHERE CODIGO_PLAZO=PN_CODIGO_PLAZO
          AND NRO_PAGO=PN_NRO_PAGO;
      COMMIT;
    END;
    -------------------------
    PROCEDURE P_ACTUALIZA_ESTADO_DOCUMENTO(pn_numero_certificado IN NUMBER,
                                         pn_nuevo_certificado  IN NUMBER,
                                         pn_codigo_sucursal    IN NUMBER,
                                         pn_codigo_usuario     IN NUMBER,
                                         pv_codigo_error       OUT VARCHAR2) IS                                                                                     
    ln_codigo_socio        NUMBER;
    ln_numero_cuenta       NUMBER;                                         
    ln_valor      NUMBER;
    ln_codigo_certificado  NUMBER;
    
    BEGIN
         BEGIN
                  SELECT de.codigo_socio,de.cuen_numero_cuenta,de.codigo_certificado,de.valor
                  INTO ln_codigo_socio,ln_numero_cuenta,ln_codigo_certificado,ln_valor
                  FROM CAPTA_DET_CONTROLDOC_CERTDEP de
                  WHERE numero_certificado=pn_numero_certificado
                  AND   codigo_sucursal_dest=pn_codigo_sucursal;
                  
                  UPDATE CAPTA_DET_CONTROLDOC_CERTDEP
                  SET ESTADO='A'
                  WHERE numero_certificado=pn_numero_certificado
                  AND   codigo_sucursal_dest=pn_codigo_sucursal;
         EXCEPTION
         WHEN OTHERS THEN              
                  pv_codigo_error:='No se ha podido actualizar los nros. de documento '||sqlerrm;
                  RETURN;
         END;
         COMMIT;
         BEGIN
                  UPDATE CAPTA_DET_CONTROLDOC_CERTDEP
                  SET ESTADO='C',
                      codigo_socio=ln_codigo_socio,
                      cuen_numero_cuenta=ln_numero_cuenta,
                      codigo_certificado=ln_codigo_certificado,
                      codigo_usuario_entrega=pn_codigo_usuario,
                      valor=ln_valor,
                      fecha_entrega=sysdate
                  WHERE numero_certificado=pn_nuevo_certificado
                  AND   codigo_sucursal_dest=pn_codigo_sucursal;
         EXCEPTION
         WHEN OTHERS THEN              
                  pv_codigo_error:='2No se ha podido actualizar los nros. de documento '||sqlerrm;
                  RETURN;
         END;
         COMMIT;  
         BEGIN
                  UPDATE CAPTA_CERTIFICADOS_DEPOSITO
                  SET NUMERO_CERTIFICADO=pn_nuevo_certificado
                  WHERE codigo_socio=ln_codigo_socio
                  AND   codigo_plazo=ln_codigo_certificado;
         EXCEPTION
         WHEN OTHERS THEN              
                  pv_codigo_error:='No se ha podido actualizar los nros. de documento '||sqlerrm;
                  RETURN;
         END;
         COMMIT;                  
    END;

    -------------------------------------------------------------------------------
    --modificado el 4 de enero del 2017 por M.V.
    PROCEDURE P_PRECANCELACION_CERTDEP( pn_codigo_empresa    IN NUMBER,
                                        pn_codigo_sucursal   IN NUMBER,
                                        pn_codigo_agencia    IN NUMBER,
                                        pn_codigo_usuario    IN NUMBER,
                                        pn_codigo_plazo      IN NUMBER,
                                        pn_codigo_socio      IN NUMBER,
                                        pd_fecha_vence_nue   IN DATE,
                                        pv_razon_precancela  in varchar,
                                        pv_clase_poliza      in varchar2,
                                        pv_error             OUT VARCHAR2) 
    IS
         ln_dias                number:=0;
         ln_nuevo_interes       number:=0;
         ln_nuevo_valor_ret     number:=0;
         Lv_Cuenta_Contable_Cre varchar2(30):=null;
         ln_codigo_movimiento   number:=0;
         lv_concepto            varchar2(200);
         ln_dias_plazo_r         number:=0;
    BEGIN
          PV_ERROR:=null;
          --Valida permisos
          p_valida_permisos_opciones(PN_CODIGO_USUARIO, --pn_codigo_usuario
                                     'B29_F_CAJ_PRECANCELA_CERTDEP', --pv_codigo_opcion
                                     'GRABAR', --pv_permiso, --NUEVO,BUSCAR,GRABAR,ELIMINAR,EDITAR,IMPRIMIR
                                      pv_error);
          if pv_error is not null then 
             return;
          end if;
          
          begin
            select par_valor into ln_dias_plazo_r  from con_parametros 
            where par_modulo='PLZO_F' and par_codigo ='PLZO_3' and per_codigo = TO_CHAR(SYSDATE,'YYYY');
          exception when others then 
             pv_error:=('No existe parametrizado dias que se aplica retencion...');
             return;
          end; 
    
         --fin validacion permisos
                 
          --verifica que la fecha de precancelación sea mayor a la fecha del sistema
          if trunc(pd_fecha_vence_nue)<=trunc(sysdate) then 
              pv_error:='No puede precancelar una Poliza con la fecha menor o igual a la de hoy..';
              return;
          end if;
          --OBTIENE EL PLAZO FIJO                               
         /*FOR C IN (select d.*, nvl(s.es_financiera,'N')es_financiera
                    from capta_certificados_deposito d,socios s
                    where d.codigo_socio = s.codigo_socio
                    and d.codigo_plazo=pn_codigo_plazo
                    and d.codigo_socio=pn_codigo_socio
          ) */
          FOR C IN (  select d.*, case when pnn.tipo_sociedad = 4 then 'S' else 'N' end es_financiera
                      from capta_certificados_deposito d
                           left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = d.codigo_socio
                           left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = d.codigo_socio
                      where d.codigo_plazo = pn_codigo_plazo
                      and   d.codigo_socio = pn_codigo_socio
                    )           
          LOOP
               ln_codigo_movimiento:=c.codigo_movimiento;
               
               if c.fecha_vencimiento<=pd_fecha_vence_nue then 
                  pv_error:='No puede precancelar una Poliza con fecha de vencimiento menor a la fecha nueva de vencimiento..';
                  return;
               end if;
               --inserta en auditoria los datos de la poliza actual.
               begin
                   insert into capta_audit_precancela_pf
                   select   pn_codigo_usuario, --usuario precancela
                   pn_codigo_sucursal, --sucursal precancela
                   pd_fecha_vence_nue, --nueva fecha de vencimiento 
                   sysdate, --fecha hora precancela,
                   codigo_plazo, codigo_sucursal, codigo_agencia, codigo_empresa, codigo_act_financiera, 
                   codigo_producto, codigo_moneda, codigo_usuario, codigo_maquina, codigo_socio, codigo_tipo_cli, 
                   fecha_sis_liquida, capital, tasa_interes, diasplazo, interes, total, fecha_captacion, fecha_vencimiento, 
                   fecha_sistema, forma_liquidacion, codigo_transa_acred, concepto_transa_acred, estado, retencion_imp_renta, 
                   interes_mensual, forma_pago_interes, bloqueado, numero_certificado, tiene_retencion, renovacion, 
                   codigo_usuario_asesor, porcentaje_impuesto_renta, clase_poliza
                   from capta_certificados_deposito
                   where codigo_plazo=pn_codigo_plazo;
               exception when others then 
                   pv_error:='--PK_CERTIFICADO_DEPOSITO.P_PRECANCELACION_CERTDEP-- Error al tratar de gragar auditoria.. ' || sqlerrm;
                   return;
               end;               
               --c.porcentaje_impuesto_renta
               if c.tiene_retencion = 'N' and c.diasplazo >= ln_dias_plazo_r and c.forma_pago_interes = 'ME'  then
                 if c.es_financiera = 'S' then
                  c.porcentaje_impuesto_renta := 1;
                 else  
                   c.porcentaje_impuesto_renta := 2;
                 end if;
                 c.tiene_retencion := 'S';
               end if;  
               
               --actualiza poliza con nuevos parametros.
               ln_dias:=trunc(pd_fecha_vence_nue)-trunc(c.fecha_captacion);
               --ln_nuevo_interes:=round(c.capital*(c.tasa_interes/100/c.base_calculo) * ln_dias,2);
               ln_nuevo_interes:=round((c.capital*(c.tasa_interes/100) * ln_dias) / c.base_calculo,2);
               ln_nuevo_valor_ret:=round(ln_nuevo_interes*(c.porcentaje_impuesto_renta/100),2);
               
               begin
                   UPDATE CAPTA_CERTIFICADOS_DEPOSITO
                   SET FECHA_VENCIMIENTO = trunc(pd_fecha_vence_nue),
                   diasplazo=ln_dias,
                   interes=ln_nuevo_interes,
                   total=(capital + ln_nuevo_interes)-ln_nuevo_valor_ret,
                   retencion_imp_renta=ln_nuevo_valor_ret, 
                   porcentaje_impuesto_renta = c.porcentaje_impuesto_renta,
                   tiene_retencion = c.tiene_retencion
                   WHERE CODIGO_PLAZO = pn_codigo_plazo
                   AND CODIGO_SOCIO = pn_codigo_socio
                   AND CODIGO_EMPRESA = pn_codigo_empresa;
               exception when others then 
                   pv_error:='--PK_CERTIFICADO_DEPOSITO.P_PRECANCELACION_CERTDEP-- Error al guardar los nuevos datos de la poliza.. ' || sqlerrm;
                   return;       
               end;    
               
              UPDATE CAPTA_TABLA_PLAZOFIJO T 
                     SET T.VALOR_RETIMPRET = T.VALOR_INTERES *
                                            NVL(ROUND((SELECT PORCENTAJE_IMPUESTO_RENTA /100
                                            FROM CAPTA_CERTIFICADOS_DEPOSITO D
                                            WHERE D.CODIGO_PLAZO = T.CODIGO_PLAZO),2),0),
                                            
                         T.TOTAL = T.VALOR_INTERES - (T.VALOR_INTERES * NVL(ROUND((SELECT PORCENTAJE_IMPUESTO_RENTA /100
                                            FROM CAPTA_CERTIFICADOS_DEPOSITO D
                                            WHERE D.CODIGO_PLAZO = T.CODIGO_PLAZO),2),0) 
                                            )                 
                                           
              WHERE CODIGO_PLAZO =pn_codigo_plazo
              AND (CODIGO_PLAZO,T.ORDEN_CUOTA) NOT IN(
              SELECT P.CODIGO_PLAZO,NRO_PAGO FROM CAJA_REGISTRA_PAGO_INTERES P
              WHERE P.CODIGO_PLAZO = T.CODIGO_PLAZO );


                            
               INSERT into CAPTA_CERTDEP_PRECANCELA values ( pn_codigo_empresa,
                                                                pn_codigo_sucursal,
                                                                pn_codigo_agencia,
                                                                pn_codigo_usuario,
                                                                pn_codigo_plazo,
                                                                pn_codigo_socio,
                                                                sysdate,
                                                                c.fecha_vencimiento,
                                                                pd_fecha_vence_nue,
                                                                pv_razon_precancela,
                                                                pv_clase_poliza);
              
          END LOOP;

          ---CONTABILIZA LA PRECANCELACION

          --procedimientos para efectuar la contabilizacion
          for dp in (  SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                      WHERE  CODIGO_PROC_CONTABLE  = 96 --proceso_contable
                      AND    codigo_EMPRESA        = Pn_Codigo_Empresa
                      AND    codigo_moneda         = 1 )
          loop
                  IF ln_dias >= dp.rango_dias_ini AND ln_dias <= dp.rango_dias_fin THEN
                      Lv_Cuenta_Contable_Cre := dp.cue_codigo;
                  END IF;
          end loop;
          
          if lv_cuenta_contable_cre is null then 
             pv_error:='--PK_CERTIFICADO_DEPOSITO.P_PRECANCELACION_CERTDEP-- No existe cuenta contable para precancelar la poliza.. comunique a sistemas..';
             return;
          end if;
          
          
          lv_concepto:='PRECANCELACION PLAZO FIJO Nro: ' || pn_codigo_plazo;
          
          --contabiliza la cabecera del comprobante contable.
          begin
              insert into capta_cab_contabiliza_diaria           
              select tip_doc_codigo, lv_concepto, com_estado, codigo_empresa, codigo_transaccion, codigo_act_financiera, 
              codigo_producto, rubro_o_transaccion, codigo_rubro, codigo_moneda, codigo_tipo_cli, codigo_concepto, 
              to_number(to_char(pd_fecha_vence_nue,'yyyy')) per_codigo, pn_codigo_usuario, codigo_movimiento, 
              pd_fecha_vence_nue com_fecha, codigo_sucursal
              from capta_cab_contabiliza_diaria
              where codigo_TRANSACCION =96 
              and codigo_movimiento=ln_codigo_movimiento;
         exception when others then
             Pv_Error := 'Atencion. Error al insertar la cabecera contable en precancelación..' ||sqlerrm;
             return;
         end;          

          --obtiene la cuenta de credito con la que fue contabilizada la poliza original
          for conta in (
              select * 
              from CAPTA_DET_CONTABILIZA_DIARIA 
              where codigo_movimiento=ln_codigo_movimiento
              and codigo_transaccion=96 --96 es el codigo de proceso contable
              and com_cre_deb='C'
          ) loop
                 --primero reversa el movimiento original
                 begin
                   INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES (conta.com_reingreso,
                                                              conta.tip_cue_codigo,
                                                              conta.cue_codigo,
                                                              lv_concepto, --conta.com_concepto,
                                                              'D', --conta.com_cre_deb,
                                                              conta.com_compromiso,
                                                              conta.com_deven_ga,
                                                              conta.com_deven_in,
                                                              1, --numero_linea,
                                                              conta.codigo_empresa,
                                                              conta.codigo_transaccion,
                                                              conta.codigo_act_financiera,
                                                              conta.codigo_producto, 
                                                              conta.codigo_rubro, --
                                                              conta.codigo_moneda,
                                                              conta.codigo_concepto, -- Pn_CodigoConcepto, 
                                                              conta.codigo_tipo_cli, -- Pn_TipoCliente,
                                                              to_number(to_char(pd_fecha_vence_nue,'yyyy')), --conta.per_codigo,
                                                              conta.codigo_movimiento, -- Pn_CodigoTrx, 
                                                              conta.com_valor, -- Pn_ValorRubro,
                                                              pd_fecha_vence_nue, --Pd_FechaMovimiento,
                                                              conta.codigo_sucursal, -- Pn_CodigoSucursal,
                                                              'N');
                 exception when others then
                     Pv_Error := 'Atencion. Error al insertar el debito en precancelación..' ||sqlerrm;
                     return;
                 end;

                 --inserta la cuenta en la nueva banda que corresponde al plazo fijo
                 begin
                   INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES (conta.com_reingreso,
                                                              conta.tip_cue_codigo,
                                                              lv_cuenta_contable_cre,
                                                              lv_concepto, --conta.com_concepto,
                                                              'C', --conta.com_cre_deb,
                                                              conta.com_compromiso,
                                                              conta.com_deven_ga,
                                                              conta.com_deven_in,
                                                              2, --numero_linea,
                                                              conta.codigo_empresa,
                                                              conta.codigo_transaccion,
                                                              conta.codigo_act_financiera,
                                                              conta.codigo_producto, 
                                                              conta.codigo_rubro, --
                                                              conta.codigo_moneda,
                                                              conta.codigo_concepto, -- Pn_CodigoConcepto, 
                                                              conta.codigo_tipo_cli, -- Pn_TipoCliente,
                                                              to_number(to_char(pd_fecha_vence_nue,'yyyy')), --conta.per_codigo,
                                                              conta.codigo_movimiento, -- Pn_CodigoTrx, 
                                                              conta.com_valor, -- Pn_ValorRubro,
                                                              pd_fecha_vence_nue, --Pd_FechaMovimiento,
                                                              conta.codigo_sucursal, -- Pn_CodigoSucursal,
                                                              'N');
                 exception when others then
                     Pv_Error := 'Atencion. Error al insertar el debito en precancelación..' ||sqlerrm;
                     return;
                 end;

          end loop;          
             
    exception when others then
       PV_ERROR := 'Exception BD: error al precancelar la poliza: ' || sqlerrm;
    END P_PRECANCELACION_CERTDEP;
    
    ---------------------------------------------------------------------------
    procedure P_ANULA_CERTDEP(PN_CODIGO_PLAZO       IN NUMBER,
                              PN_CODIGO_EMPRESA     IN NUMBER,
                              PN_CODIGO_USUARIO     IN NUMBER,
                              PN_CODIGO_SUCURSAL    IN NUMBER,
                              PV_MAQUINA            IN VARCHAR2,
                              PN_DIAS_PLAZO         IN NUMBER,
                              PN_CODIGO_SUCURSAL_SOCIO IN NUMBER,
                              PV_CODIGO_ERROR OUT VARCHAR2) is
         LN_CONCEPTO           NUMBER;
         LN_TRANSACCION        NUMBER;
         LV_NRO_CEDULA         VARCHAR2(13);
         LN_CUEN_NUMERO_CUENTA NUMBER;
         LN_TIPO_CLIENTE       NUMBER;
         LN_CODIGO_SUCURSAL    NUMBER;
         LN_CAPITAL            NUMBER;
         LN_AGENCIA            NUMBER;
         LN_NUMERO_TRX         NUMBER;
         LV_CODIGO_ERROR       VARCHAR2(200);
         LV_CUENTA_DEBITO      VARCHAR2(25);
         LV_CUENTA_CREDITO      VARCHAR2(25);
    begin
         ----CONCEPTOS CAMBIAR CON CADA COOPERATIVA
         LN_CONCEPTO:=28;
         LN_TRANSACCION:=3;
         BEGIN
             SELECT DISTINCT CT.CUEN_NUMERO_CUENTA,BU.MCLI_NUMERO_ID,PL.CODIGO_TIPO_CLI,PL.CODIGO_SUCURSAL,PL.CAPITAL,PL.CODIGO_AGENCIA
             INTO LN_CUEN_NUMERO_CUENTA,LV_NRO_CEDULA,LN_TIPO_CLIENTE,LN_CODIGO_SUCURSAL,LN_CAPITAL,LN_AGENCIA
             FROM CAPTA_CERTIFICADOS_DEPOSITO PL,CAPTA_CUENTAS_CERT_DEPOSITO CT,SOCIOS_CLIENTES_CUENTAS BU
             WHERE PL.CODIGO_PRODUCTO=2
             AND   PL.CODIGO_PLAZO=PN_CODIGO_PLAZO
             AND   CT.CODIGO_PLAZO=PL.CODIGO_PLAZO
             AND   BU.CODIGO_SOCIO=PL.CODIGO_SOCIO
             AND CT.ACREDITA=1;
         EXCEPTION
         WHEN OTHERS THEN
              PV_CODIGO_ERROR:='Ha ocurrido un error 3'||sqlerrm;
              return;
         END;
            PK_GENERA_MOVIMIENTOS.P_TRANSACCION(PN_CODIGO_EMPRESA, --Pn_CodigoEmpresa
                                                 1, --Pn_ActividadFinanciera
                                                 LN_TIPO_CLIENTE, --Pn_TipoCliente
                                                 1, --Pn_Producto
                                                 1, --Pn_Moneda
                                                 ln_concepto, --Pn_CodigoConcepto
                                                 ln_CUEN_NUMERO_cuenta, --Pv_Cuenta
                                                 lv_nro_cedula, --Pv_Cedula
                                                 ln_transaccion, --Pn_CodigoTrx
                                                 'N/C  '||to_char(pn_codigo_PLAZO), --Pv_NumeroCmpte
                                                 LN_CAPITAL, --Pn_ValorEfectivo
                                                 0, --Pn_ValorCheque
                                                 'Anulacion de Certificado de Deposito', --Pv_Observaciones
                                                 pn_codigo_sucursal, --Pn_CodigoSucursal
                                                 ln_agencia, --Pn_CodigoAgencia
                                                 pv_maquina, --Pv_Maquina
                                                 pn_codigo_usuario, --Pn_CodigoUsuario
                                                 LN_CODIGO_SUCURSAL, --Pn_SucursalSocio
                                                 null, --cuenta contable que mod. en transa
                                                 ln_numero_trx, --Pn_NumeroTrx
                                                 lv_codigo_error); --Pv_CodigoError
         IF (LV_CODIGO_ERROR IS NOT NULL) THEN
            ROLLBACK;
            PV_CODIGO_ERROR:=LV_CODIGO_ERROR;
            RETURN;
         END IF;
         BEGIN
             UPDATE CAPTA_CERTIFICADOS_DEPOSITO PF
             SET    PF.ESTADO='A'
             WHERE  PF.CODIGO_PLAZO=PN_CODIGO_PLAZO
             AND    PF.CODIGO_PRODUCTO=2;
         EXCEPTION
         WHEN OTHERS THEN
              PV_CODIGO_ERROR:='Ha ocurrido un error 1 '||sqlerrm;
              return;
          END;
          INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES(3, -- TIP_DOC_CODIGO,
                                                   'REVERSO CERTIFICADOS', -- COM_CONCEPTO,
                                                   'P', -- COM_ESTADO,
                                                    PN_CODIGO_EMPRESA, -- CODIGO_EMPRESA,
                                                    96, -- CODIGO_TRANSACCION,
                                                    3, -- CODIGO_ACT_FINANCIERA,
                                                    2, -- CODIGO_PRODUCTO,
                                                    NULL, -- RUBRO_O_TRANSACCION,
                                                    NULL, -- CODIGO_RUBRO,
                                                    1, -- CODIGO_MONEDA,
                                                    LN_TIPO_CLIENTE, -- CODIGO_TIPO_CLI,
                                                    1, -- CODIGO_CONCEPTO,
                                                    EXTRACT(YEAR FROM SYSDATE), -- PER_CODIGO,
                                                    PN_CODIGO_USUARIO, -- CODIGO_USUARIO,
                                                    PN_CODIGO_PLAZO, -- CODIGO_MOVIMIENTO,
                                                    SYSDATE, -- COM_FECHA,
                                                    PN_CODIGO_SUCURSAL -- CODIGO_SUCURSAL
                                                    );
           SELECT DE.CUE_CODIGO,CR.CUE_CODIGO
           INTO   LV_CUENTA_DEBITO,LV_CUENTA_CREDITO
           FROM CONF_DETALLE_PROCESOS_CONTA DE,CONF_DETALLE_PROCESOS_CONTA CR
           WHERE PN_DIAS_PLAZO BETWEEN DE.RANGO_DIAS_INI AND DE.RANGO_DIAS_FIN
           AND DE.CODIGO_PROC_CONTABLE=96
           AND CR.CODIGO_PROC_CONTABLE=96
           AND DE.COM_CRE_DEB='C'
           AND CR.COM_CRE_DEB='D';
    --       INSERT INTO DETALLE_COMPROB_CONTA
           INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                             3, --TIP_CUE_CODIGO,
                                             LV_CUENTA_DEBITO, --CUE_CODIGO,
                                             'ANULACION CERTIFICADOS', -- COM_CONCEPTO,
                                             'D', -- COM_CRE_DEB,
                                             PN_CODIGO_SUCURSAL_SOCIO, -- COM_COMPROMISO,
                                             0, -- COM_DEVEN_GA,
                                             0, -- COM_DEVEN_IN,
                                             0, -- NUMERO_LINEA,
                                             1, -- CODIGO_EMPRESA,
                                             524, -- CODIGO_TRANSACCION,
                                             3, -- CODIGO_ACT_FINANCIERA,
                                             2, -- CODIGO_PRODUCTO,
                                             NULL, -- CODIGO_RUBRO,
                                             1, -- CODIGO_MONEDA,
                                             0, -- CODIGO_CONCEPTO,
                                             1, -- CODIGO_TIPO_CLI,
                                             EXTRACT(YEAR FROM SYSDATE), -- PER_CODIGO,
                                             PN_CODIGO_PLAZO,
                                             LN_CAPITAL,
                                            /*NUMERPO PLAZO FIJO,*/ -- CODIGO_MOVIMIENTO,
                                            /*CAPITAL,*/ -- COM_VALOR,
                                            SYSDATE, -- COM_FECHA,
                                            PN_CODIGO_SUCURSAL, --DC.CODIGO_SUCURSAL,
                                             'N' -- CONTABILIZADO
                                            );
           INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(1, --COM_REINGRESO,
                                             3, --TIP_CUE_CODIGO,
                                             LV_CUENTA_CREDITO, --CUE_CODIGO,
                                             'ANULACION CERTIFICADOS', -- COM_CONCEPTO,
                                             'C', -- COM_CRE_DEB,
                                             PN_CODIGO_SUCURSAL_SOCIO, -- COM_COMPROMISO,
                                             0, -- COM_DEVEN_GA,
                                             0, -- COM_DEVEN_IN,
                                             0, -- NUMERO_LINEA,
                                             1, -- CODIGO_EMPRESA,
                                             524, -- CODIGO_TRANSACCION,
                                             3, -- CODIGO_ACT_FINANCIERA,
                                             2, -- CODIGO_PRODUCTO,
                                             NULL, -- CODIGO_RUBRO,
                                             1, -- CODIGO_MONEDA,
                                             0, -- CODIGO_CONCEPTO,
                                             1, -- CODIGO_TIPO_CLI,
                                             EXTRACT(YEAR FROM SYSDATE), -- PER_CODIGO,
                                             PN_CODIGO_PLAZO,
                                             LN_CAPITAL,
                                            /*NUMERPO PLAZO FIJO,*/ -- CODIGO_MOVIMIENTO,
                                            /*CAPITAL,*/ -- COM_VALOR,
                                            SYSDATE, -- COM_FECHA,
                                            PN_CODIGO_SUCURSAL, --DC.CODIGO_SUCURSAL,
                                             'N' -- CONTABILIZADO
                                            );
         COMMIT;
    EXCEPTION
    WHEN OTHERS THEN
          ROLLBACK;
          PV_CODIGO_ERROR:='Ha ocurrido un error 2'||sqlerrm;
          RETURN;
    end P_ANULA_CERTDEP;

    PROCEDURE P_OBTIENE_NOMBRE_SOCIO(PN_CODIGO_SOCIO IN NUMBER,
                                                       PV_NOMBRE_SOCIO OUT VARCHAR2,
                                                       PV_CODIGO_ERROR OUT VARCHAR2) is
    begin
      SELECT DISTINCT NOMBRES
      INTO PV_NOMBRE_SOCIO
      FROM SOCIOS_CLIENTES_CUENTAS
      WHERE CODIGO_SOCIO=PN_CODIGO_SOCIO;
    EXCEPTION
    WHEN NO_DATA_FOUND THEN
         pv_codigo_Error:='No se ha encontrado nombre para este socio';
         RETURN;   
    WHEN TOO_MANY_ROWS THEN
         pv_codigo_Error:='Ha ocurrido un error ';
         RETURN;
    WHEN OTHERS THEN
         pv_codigo_Error:='Ha ocurrido un error '||SQLERRM;
         RETURN;
    end P_OBTIENE_NOMBRE_SOCIO;

  PROCEDURE P_IMPRIME_RET_PF(PV_CODIGO_ERROR         OUT VARCHAR2,
                             PN_CODIGO_SUCURSAL      IN NUMBER,
                             C_LISTA_RET_PF          OUT REF_CURSOR) is
  BEGIN                             
              OPEN C_LISTA_RET_PF FOR
              /*select cr.fecha_pago,NRO_PAGO,cd.capital,
              CASE WHEN SING_TIPOPERSONA=1 THEN 
              MCLI_APELLIDO_PAT || ' ' || MCLI_APELLIDO_MAT || ' ' || MCLI_NOMBRES 
              ELSE MCLI_RAZON_SOCIAL END SOCIO,
              cd.codigo_plazo,interes_acreditado,
              cr.retencion_imp_renta,nro_autorizacion_sri, nro_comprobante,
              mcli_numero_id,
              (
               SELECT D.MCLI_CALLE_PRIN ||' '||D.MCLI_NUMEROCASA ||' ' ||D.MCLI_CALLE_SECU
               FROM SOCIOS_DIRECCIONES D 
               WHERE D.CODIGO_SOCIO = S.CODIGO_SOCIO
               AND D.FECHA_INGRESO = (SELECT MAX(D1.FECHA_INGRESO) 
                                        FROM SOCIOS_DIRECCIONES D1 
                                        WHERE D1.CODIGO_SOCIO = S.CODIGO_SOCIO)
               AND NUM_REGISTRO = 1
               AND ROWNUM = 1                            
               ) AS DIRECCION,
              (
               SELECT MCLI_TELEFONOS
               FROM SOCIOS_DIRECCIONES D 
               WHERE D.CODIGO_SOCIO = S.CODIGO_SOCIO
               AND D.FECHA_INGRESO = (SELECT MAX(D1.FECHA_INGRESO) 
                                        FROM SOCIOS_DIRECCIONES D1 
                                        WHERE D1.CODIGO_SOCIO = S.CODIGO_SOCIO)
               AND NUM_REGISTRO = 1
               AND ROWNUM = 1                            
               ) AS TELEFONO,
               'Por Rendimientos Financieros' CONCEPTO_CAB,
               TO_CHAR(FECHA_PAGO,'YYYY') PERIODO_FISCAL,
               'RF' TIPO, '323E' CLASE,'RF: DEPOSITOS A PLAZO' CONCEPTO_DET,
               cd.porcentaje_impuesto_renta || '%' PORCENTAJE
               from caja_registra_pago_interes cr,
               capta_certificados_deposito cd, socios s
               where cr.codigo_plazo=cd.codigo_plazo
               and cd.codigo_socio=s.codigo_socio
               and cd.codigo_sucursal=PN_CODIGO_SUCURSAL
               and cr.retencion_imp_renta>0
               AND estado_imprime<>'S'
               ORDER BY FECHA_PAGO,SOCIO;*/
              SELECT  cr.fecha_pago,
                      nro_pago,
                      cd.capital,
                      case when p.codigo_tipo_persona=1 then  pn.apellido_paterno|| ' ' ||pn.apellido_materno|| ' ' ||pn.nombres
                      else pnn.razon_social
                      end as socio,
                      cd.codigo_plazo,
                      interes_acreditado,
                      cr.retencion_imp_renta,
                      nro_autorizacion_sri, 
                      nro_comprobante,
                      p.numero_identificacion as mcli_numero_id,
                      
                    ( select d.calle_principal||' '||d.numero_casa||' '||d.calle_secundaria
                      from VIMACOOP.PERS_DIRECCIONES d
                      where codigo_persona = p.codigo_persona
                      and numero_registro = (select max(numero_registro) from VIMACOOP.PERS_DIRECCIONES
                                             where codigo_persona = p.codigo_persona) and rownum=1
                    ) as direccion,
                      
                    ( select numero from VIMACOOP.Pers_Telefonos_Fijo tf
                      where tf.codigo_persona = p.codigo_persona
                      and  tf.numero_registro = (select max(numero_registro)
                                                 from VIMACOOP.PERS_TELEFONOS_FIJO where codigo_persona = p.codigo_persona) 
                      and rownum=1
                     ) as telefono,
                      
                      'Por Rendimientos Financieros' as concepto_cab,
                       to_char(fecha_pago,'YYYY')    as periodo_fiscal,
                      'RF'                           as tipo, 
                      '323E'                         as clase,
                      'RF: DEPOSITOS A PLAZO'        as concepto_det,
                      cd.porcentaje_impuesto_renta || '%' as porcentaje
                        
              FROM caja_registra_pago_interes cr
                   left join capta_certificados_deposito cd on cd.codigo_plazo = cr.codigo_plazo
                   inner join VIMACOOP.pers_personas p on p.codigo_persona = cd.codigo_socio
                   left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                   left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
              WHERE cd.codigo_sucursal     = pn_codigo_sucursal
              AND   cr.retencion_imp_renta > 0
              AND   estado_imprime        <> 'S'
              ORDER BY fecha_pago, socio;               
   EXCEPTION
   WHEN OTHERS THEN
         pv_codigo_Error:='Ha ocurrido un error '||SQLERRM;
         RETURN;
   END;  
----
  PROCEDURE P_GRABA_RET_PF(PN_CODIGO_PLAZO         IN NUMBER,
                           PN_NRO_PAGO             IN NUMBER,
                           PV_NRO_AUTORIZACION     IN VARCHAR2,
                           PV_NRO_COMPROBANTE      IN VARCHAR2,
                           PN_CODIGO_USUARIO       IN NUMBER,
                           PV_CODIGO_ERROR         OUT VARCHAR2
                            ) 
  is
      lv_cadena VARCHAR2(17);
      ln_ancho  NUMBER;
      ln_contador  NUMBER;
      ln_ascii     NUMBER;
      lb_bandera  BOOLEAN:=true;
  BEGIN    
      --Valida el numero de autorizacion.          
      ln_ancho:=length(PV_NRO_AUTORIZACION);
      lv_cadena:=PV_NRO_AUTORIZACION;
      lb_bandera:=TRUE;
      IF (ln_ancho=10) THEN
        FOR ln_contador IN 1..10
        LOOP
          ln_ascii:=ASCII(SUBSTR(lv_cadena,ln_contador,1));
          IF (ln_ascii<ascii(0) OR ln_ascii>ascii(9)) THEN
              lb_bandera:=false;
          END IF;          
        END LOOP;
      ELSE
        lb_bandera:=false;
      END IF;  
      IF lb_bandera=FALSE THEN
             pv_codigo_Error:='Numero de Autorizacion No valido... debe tener 10 digitos..';
             RETURN;
      END IF;
      -- valida el numero de comprobante
      ln_ancho:=length(PV_NRO_COMPROBANTE);
      lv_cadena:=PV_NRO_COMPROBANTE;
      lb_bandera:=TRUE;
      IF (ln_ancho=15 OR ln_ancho=17) THEN
          FOR ln_contador IN 1..17
          LOOP
            ln_ascii:=ASCII(SUBSTR(lv_cadena,ln_contador,1));
            IF (ln_contador<>4 and ln_contador<>8) THEN
              IF (ln_ascii<ascii(0) OR ln_ascii>ascii(9)) THEN
                  lb_bandera:=false;
              END IF;          
            ELSE
              IF (ln_ascii<>45) THEN
                  lb_bandera:=false;
              END IF;    
            END IF;
          END LOOP;
      ELSE
          lb_bandera:=false;
      END IF;  
      IF lb_bandera=FALSE THEN
          pv_codigo_Error:='Numero de comprobante no valido... formato: 001-001-123456789 y debe tener 17 caracteres.. '||SQLERRM;
          RETURN;
      END IF;  

      -- Actualiza los datos..
      UPDATE CAJA_REGISTRA_PAGO_INTERES
      SET
      NRO_AUTORIZACION_SRI=PV_NRO_AUTORIZACION ,
      NRO_COMPROBANTE=PV_NRO_COMPROBANTE,
      CODIGO_USUARIO=PN_CODIGO_USUARIO,
      FECHA_REPORTE=SYSDATE,
      ESTADO_IMPRIME='S'
      WHERE CODIGO_PLAZO=PN_CODIGO_PLAZO
      AND NRO_PAGO=PN_NRO_PAGO;   
  EXCEPTION
  WHEN OTHERS THEN
         pv_codigo_Error:='Ha ocurrido un error '||SQLERRM;
         RETURN;
  END;  

PROCEDURE P_PROC_CONTAB_CAPTACION_OPS ( Pn_CodigoTransaccion       in Number,
                                          Pn_ActividadFinanciera     in Number,
                                          Pn_Producto                in Number,
                                          Pn_Moneda                  in Number,
                                          Pn_TipoCliente             in Number,
                                          Pn_CodigoConcepto          in Number,
                                          Pn_CodigoSucursal          in Number,
                                          Pn_CodigoEmpresa           in Number,
                                          Pn_CodigoUsuario           in Number,                             
                                          Pn_CodigoTrx               in Number,
                                          Pn_ValorRubro              in Number,                             
                                          Pn_CodigoProcContable      in Number,
                                          Pd_FechaMovimiento         in Date,
                                          Pn_Cuenta_Contable_Cre     in Varchar2,
                                          Pv_CodigoError                out Varchar2 ) is
    Ln_TipoDoc       Number;
    Lv_ComConcepto   Varchar2(400);
    Lv_ComEstado     Varchar2(1);
    Lv_RubroOTrx     Varchar2(1);
    Ln_PerCodigo     Number; 
    Ln_CodigoRubro   Number;
    Ln_Cantidad      Number := 0;    
   BEGIN
      Pv_CodigoError := NULL;
      begin
       SELECT tip_doc_codigo, com_concepto, com_estado, null, per_codigo, null
       INTO   Ln_TipoDoc, Lv_ComConcepto, Lv_ComEstado, Lv_RubroOTrx, Ln_PerCodigo, Ln_CodigoRubro
       FROM   CONF_CABECERA_PROCESOS_CONTA
       WHERE  codigo_proc_contable = Pn_CodigoProcContable
       AND    codigo_moneda        = Pn_Moneda
       AND    codigo_empresa       = Pn_CodigoEmpresa;
      exception when no_data_found then
         Pv_CodigoError := 'No existe definido cabecera de proceso comprobantes '||Pn_CodigoProcContable;
         return;
      end;
     begin
       INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES ( Ln_TipoDoc,
                                                   trim(Lv_ComConcepto),
                                                   Lv_ComEstado,
                                                   Pn_CodigoEmpresa,
                                                   Pn_CodigoTransaccion,
                                                   Pn_ActividadFinanciera,
                                                   Pn_Producto,
                                                   Lv_RubroOTrx,
                                                   Ln_CodigoRubro,
                                                   Pn_Moneda,
                                                   Pn_TipoCliente,
                                                   Pn_CodigoConcepto,
                                                   Ln_PerCodigo,
                                                   Pn_CodigoUsuario,
                                                   Pn_CodigoTrx,
                                                   Pd_FechaMovimiento,
                                                   Pn_CodigoSucursal );
     exception when others then
         Pv_CodigoError := 'Atencion. Error cab cmpte'||sqlerrm;
         return;
     end;

     for conta in ( SELECT * FROM CONF_DETALLE_PROCESOS_CONTA
                    WHERE  codigo_proc_contable = Pn_CodigoProcContable
                    AND    codigo_moneda        = Pn_Moneda
                    AND    codigo_empresa       = Pn_CodigoEmpresa order by numero_linea) loop
         Ln_Cantidad := Ln_Cantidad + 1;
         if conta.com_cre_deb = 'D' then         
           begin  
             INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 1,-- guardo este campo con 1 cuando corresponde a proceso contable conta.com_reingreso,
                                                        conta.tip_cue_codigo,
                                                        conta.cue_codigo,
                                                        conta.com_concepto,
                                                        conta.com_cre_deb,
                                                        conta.com_compromiso,
                                                        conta.com_deven_ga,
                                                        conta.com_deven_in,
                                                        conta.numero_linea,
                                                        Pn_CodigoEmpresa,
                                                        Pn_CodigoProcContable, -- se guarda el codigo del proceso contable Pn_CodigoTransaccion,
                                                        Pn_ActividadFinanciera,
                                                        Pn_Producto,
                                                        null,
                                                        conta.codigo_moneda,
                                                        Pn_CodigoConcepto, 
                                                        Pn_TipoCliente,
                                                        conta.per_codigo,
                                                        Pn_CodigoTrx, 
                                                        Pn_ValorRubro,
                                                        Pd_FechaMovimiento,
                                                        Pn_CodigoSucursal,
                                                        'N');
           exception when others then
               Pv_CodigoError := 'Atencion. Error detalle'||sqlerrm;
               return;
           end;
         end if;
         
       --  if conta.cue_codigo = Pn_Cuenta_Contable_Cre then
         if conta.com_cre_deb = 'C' then         

           begin
             INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES ( 1,-- guardo este campo con 1 cuando corresponde a proceso contable conta.com_reingreso,
                                                        conta.tip_cue_codigo,
                                                        conta.cue_codigo,
                                                        conta.com_concepto,
                                                        conta.com_cre_deb,
                                                        conta.com_compromiso,
                                                        conta.com_deven_ga,
                                                        conta.com_deven_in,
                                                        conta.numero_linea,
                                                        Pn_CodigoEmpresa,
                                                        Pn_CodigoProcContable, -- se guarda el codigo del proceso contable Pn_CodigoTransaccion,
                                                        Pn_ActividadFinanciera,
                                                        Pn_Producto,
                                                        null,
                                                        conta.codigo_moneda,
                                                        Pn_CodigoConcepto, 
                                                        Pn_TipoCliente,
                                                        conta.per_codigo,
                                                        Pn_CodigoTrx, 
                                                        Pn_ValorRubro,
                                                        Pd_FechaMovimiento,
                                                        Pn_CodigoSucursal,
                                                        'N');
           exception when others then
               Pv_CodigoError := 'Atencion. Error detalle1'||sqlerrm;
               return;
           end;
         end if;                                                        

     end loop;
     Ln_Cantidad := Ln_Cantidad + 1;
     if Ln_Cantidad = 0 then
         Pv_CodigoError := 'No existe detalle de procesos contables ';
         return;
     end if;
   END;
   
   PROCEDURE P_CONTAB_CD_ADMIN ( Pn_Codigo_Empresa               in number,
                              Pn_codigo_usuario               in number,
                              ln_codigo_proc_contable         in number,
                              PN_CODIGO_PLAZO                 in number,
                              Pn_NumeroTrx                    in number,
                              pv_error                        out varchar2
                            ) 
    IS
         ln_codigo_act_financiera    number:=0;
         ln_codigo_producto          number:=0;
         ln_codigo_sucursal_elab     number:=0;
         ln_codigo_sucursal_socio    number:=0;
         ln_codigo_grupo             number:=0;
        --- ln_codigo_proc_contable     number := 3092;
         ln_codigo_transaccion       number:=0;
         ln_codigo_moneda            number:=0;
         Ln_tip_doc_codigo           number:=0; 
         Lv_com_concepto             varchar2(500):=null; 
         Lv_Com_estado               varchar2(1):=null;
         Ln_PerCodigo                number:=0;
         ld_fecha_captacion            date:=null;
         Ln_ValorConta               number:=0;
         Ln_numero_linea             number:=0;
         lv_cuenta_credito           varchar2(30):=null;
         Lv_cuenta_contable          varchar2(30):=null;
         lv_debito_credito           varchar2(1):=null;
         ln_existe_gar               number:=0;
         ln_existe                   number:=0;
         ln_descuadre                number:=0;
         Ln_total_debitos            number:=0;
         Ln_total_creditos           number:=0;
        -- ln_codigo_proc_contable 
         
    BEGIN
         --Obtiene los datos del credito.
         begin   
            select C.FECHA_CAPTACION,c.codigo_sucursal,
            ( select ag.codigo_agencia from table(vimacoop.pk_helpers_nuevo_core.f_obtener_agencia_socio(p.codigo_persona)) ag),
            c.codigo_act_financiera ,c.codigo_moneda,
            c.capital
            into ld_fecha_captacion,ln_codigo_sucursal_elab,
            ln_codigo_sucursal_socio, ln_codigo_act_financiera,
            ln_codigo_moneda,  Ln_ValorConta              
            from capta_certificados_deposito c
            INNER JOIN VIMACOOP.pers_personas p ON P.CODIGO_PERSONA = C.CODIGO_SOCIO
            where C.CODIGO_PLAZO = PN_CODIGO_PLAZO;

         exception when others then 
            pv_error:='-PK_CONTAB_CD_ADMIN.P_CONTAB_CRED_ADMIN- Error al tratar de obtener el credito ... ' || sqlerrm;
            return;         
         end; 
         
         Ln_PerCodigo:=TO_CHAR(ld_fecha_captacion,'YYYY');
         BEGIN
             SELECT tip_doc_codigo, com_concepto, com_estado
             INTO   Ln_tip_doc_codigo, Lv_Com_concepto, Lv_Com_estado
             FROM   CONF_CABECERA_PROCESOS_CONTA
             WHERE  CODIGO_PROC_CONTABLE = ln_codigo_proc_contable
             AND    codigo_EMPRESA        = PN_CODIGO_EMPRESA
             AND    codigo_moneda         = ln_codigo_moneda;
         EXCEPTION WHEN OTHERS THEN 
            pv_error:='-PK_SOLICITUD_CREDITO.P_CONTAB_CRED_ADMIN- Error al tratar de obtener el tipo de documento contable... ' || sqlerrm;         
            return;
         END;
         
         --Realiza el asiento contable en la oficina que realiza el credito.
         INSERT INTO CAPTA_CAB_CONTABILIZA_DIARIA VALUES (Ln_tip_doc_codigo,
                                                          Lv_Com_concepto,
                                                          Lv_Com_estado,
                                                          PN_CODIGO_EMPRESA,
                                                          ln_codigo_transaccion, --CASE WHEN PN_CODIGO_GRUPO = 2 THEN 508 WHEN PN_CODIGO_GRUPO = 2 THEN 550 ELSE 565 END,
                                                          ln_codigo_act_financiera,
                                                          ln_codigo_producto ,
                                                          NULL,
                                                          pn_codigo_plazo, --codigo rubro
                                                          ln_codigo_moneda,
                                                          1,--tipo_cliente,
                                                          0,
                                                          Ln_PerCodigo,
                                                          Pn_codigo_usuario,
                                                          Pn_NumeroTrx,
                                                          ld_fecha_captacion,
                                                          0 --administracion
                                                          );  

        --contabiliza el detalle de la contabilizacion.
        SELECT count(*)
        into ln_existe
        FROM CONF_DETALLE_PROCESOS_CONTA
        WHERE  CODIGO_PROC_CONTABLE = ln_codigo_proc_contable
        AND    codigo_EMPRESA=1
        AND    codigo_moneda=1;

            
        if nvl(ln_existe,0)=0 then 
          pv_error:='-PK_SOLICITUD_CREDITO.P_CONTAB_CRED_ADMIN- No existe configurado las cuentas en el Proceso Nro: ' ||
          ln_codigo_proc_contable;
          return;        
        end if; 

        --obtiene el valor de garantias reales del credito.
                                                
        for conta in (
            SELECT *
            FROM CONF_DETALLE_PROCESOS_CONTA
            WHERE  CODIGO_PROC_CONTABLE = ln_codigo_proc_contable
            AND codigo_EMPRESA=1
            AND codigo_moneda=1
            order by cue_codigo 
        )loop
        
            if SUBSTR(CONTA.CUE_CODIGO, -3, LENGTH(CONTA.CUE_CODIGO)) not in ('BBP','BBE') then
                pv_error:='La cuenta contable no esta cofigurada de la forma correcta, debe iniciar con OE=Oficina Elabora o PS=Pertenece Socio.';
                return;             
            end if;
            
            if SUBSTR(CONTA.CUE_CODIGO, -3, LENGTH(CONTA.CUE_CODIGO)) = 'BBE' then 
               Lv_cuenta_contable:=trim(substr(conta.cue_codigo,1,6)) || lpad(ln_codigo_sucursal_elab,2,'0');
            else
               Lv_cuenta_contable:=trim(substr(conta.cue_codigo,1,6)) || lpad(ln_codigo_sucursal_socio,2,'0');
            end if;

            Ln_numero_linea:=ln_numero_linea+1;
            INSERT INTO CAPTA_DET_CONTABILIZA_DIARIA VALUES(0, --com_reingreso,
                                                            3, --conta.tip_cue_codigo,
                                                            Lv_cuenta_contable,
                                                            Lv_Com_concepto,
                                                            conta.com_cre_deb,
                                                            0, --conta.com_compromiso,
                                                            0, --conta.com_deven_ga,
                                                            0, --conta.com_deven_in,
                                                            Ln_numero_linea,
                                                            PN_CODIGO_EMPRESA,
                                                            ln_codigo_transaccion, --CASE WHEN PN_CODIGO_GRUPO= 2 THEN 508 ELSE 550 END, --CODIGO_TRANSACCION
                                                            ln_codigo_act_financiera,
                                                            ln_codigo_producto,
                                                            pn_codigo_plazo,--codigo rubro
                                                            ln_codigo_moneda,
                                                            0,
                                                            1,--TIPO_CLIENTE,
                                                            Ln_PerCodigo,
                                                            Pn_NumeroTrx,
                                                            Ln_ValorConta,
                                                            ld_fecha_captacion,
                                                            0, --sucursal de administracion
                                                            'N');

        end loop;

        --fin contabilizacion cuentas de orden
 
        --verifica que cuadre el comprobante contable.
        --suma debitos
        select sum(com_valor) 
        into ln_total_debitos
        from capta_det_contabiliza_diaria 
        where codigo_movimiento=Pn_NumeroTrx
        and codigo_rubro=pn_codigo_plazo 
        and codigo_act_financiera=2 
        and trunc(com_fecha)=trunc(ld_fecha_captacion) 
        and com_cre_deb='D'
        and codigo_sucursal=0;
        
        --suma creditos
        select sum(com_valor) 
        into ln_total_creditos
        from capta_det_contabiliza_diaria 
        where codigo_movimiento=Pn_NumeroTrx
        and codigo_rubro=pn_codigo_plazo 
        and codigo_act_financiera=2 
        and trunc(com_fecha)=trunc(ld_fecha_captacion) 
        and com_cre_deb='C'
        and codigo_sucursal=0;
        
        ln_descuadre:=round(ln_total_debitos-ln_total_creditos,2);
        
        if ln_descuadre<>0 then
          pv_error:='-PK_SOLICITUD_CREDITO.P_CONTAB_CRED_ADMIN- No cuadra Asiento contable ... Total Debitos: '
          || Ln_total_debitos || ' Total Creditos: ' || ln_total_creditos || ' Dif: ' || ln_descuadre;
          return;
         end if;
                                                                 
                 
    EXCEPTION WHEN OTHERS THEN 
        pv_error:='... ' || sqlerrm;
        return;    
    END P_CONTAB_CD_ADMIN;
   
PROCEDURE P_BANDEJA_PRECANCELACIONES(pn_codigo_sucursal   IN NUMBER,
                                     pn_codigo_usuario    IN NUMBER,
                                     pn_codigo_plazo      IN NUMBER,
                                     pn_codigo_socio      IN NUMBER,
                                     pd_fecha_precancelacion IN DATE,  
                                     pv_razon_precancela  VARCHAR2,  
                                     pv_clase_poliza      VARCHAR2,
                                     pv_observaciones     in varchar,
                                     pv_estado_bandeja    in varchar2,
                                     LN_SECUECIA_BANDEJA  OUT VARCHAR2,
                                     Pv_mensaje           out varchar2,
                                     pv_error             OUT VARCHAR2) 
            
    IS 
     LN_SEC_BANDEJA NUMBER:=0;
     lv_estado_cred  varchar2(2):=null;
     ln_coactivas   number;
     LV_ESTADO varchar2(2):=null;
     LN_BANDEJA_PENDIENTE number; 
     lv_email_enviocorreo varchar2(200):=null;
     lv_mensaje_correo varchar2(500):=null;
    BEGIN      
    
      for nc in(select numero_credito
            from cred_garantias_polizas g
            where g.codigo_plazo =  Pn_Codigo_Plazo
            and nvl(g.num_formaliza,0) > 0)
      loop
        select estado_cred 
        into lv_estado_cred
        from cred_creditos
        where numero_credito = nc.numero_credito;
       if lv_estado_cred not in('C','E') then
        Pv_mensaje:=('No se puede continuar con la precancelacion de poliza ya que la misma  es garantia del credito: ' || nc.numero_credito);
        return;
       end if;
      end loop;
        
      
      select count(*) into ln_coactivas from capta_cuentas_bloqueadas b
      inner join capta_cuentas_socios  c on b.cuen_numero_cuenta = c.cuen_numero_cuenta and b.codigo_producto= c.codigo_producto
      where codigo_bloqueo =11
      and valor_bloqueo >0
      and c.codigo_socio =pn_codigo_socio;
      
       if nvl(ln_coactivas,0) >0 then
        Pv_mensaje:=('No se puede continuar con la precancelacion de poliza ya que el socio tiene COACTIVAS... ' );
        return;
       end if;
       
       SELECT DEP.ESTADO INTO LV_ESTADO FROM CAPTA_CERTIFICADOS_DEPOSITO DEP
       WHERE DEP.CODIGO_PLAZO = pn_codigo_plazo;
       
       if LV_ESTADO ='T' then
        Pv_mensaje:=('No se puede continuar con la precancelacion de poliza es de CESION... ' );
        return;
       end if;
       
       
       if LV_ESTADO ='C' then
        Pv_mensaje:=('Poliza se encuentra vencido ' );
        return;
       end if;
       
        SELECT MAX(SECUENCIA_BANDEJA) INTO LN_SEC_BANDEJA 
        FROM  CAPTA_CERTDEP_BANDEJA
        WHERE CODIGO_PLAZO = pn_codigo_plazo
        AND PROCESADO ='N';
        
        IF pv_estado_bandeja = 'P' then
          
          SELECT COUNT(*) INTO LN_BANDEJA_PENDIENTE
          FROM  CAPTA_CERTDEP_BANDEJA B
          WHERE CODIGO_PLAZO = pn_codigo_plazo
          AND PROCESADO ='N'
          AND B.ESTADO_BANDEJA ='P';
          
          IF LN_BANDEJA_PENDIENTE > 0 THEN
              Pv_mensaje:=('Poliza ya se encuentra con solicitud de bandeja pendiente...' );
               return;
          END IF;
        END IF;
        
        IF LN_SEC_BANDEJA IS NULL THEN
          SELECT MAX(NVL(SECUENCIA_BANDEJA,0)) +1  INTO LN_SEC_BANDEJA 
          FROM  CAPTA_CERTDEP_BANDEJA;
          IF LN_SEC_BANDEJA IS NULL THEN
            LN_SEC_BANDEJA:=1;
          END IF;
        END IF;
      
        INSERT INTO CAPTA_CERTDEP_BANDEJA VALUES 
        (LN_SEC_BANDEJA,
         pn_codigo_plazo,
         pn_codigo_sucursal,
         pn_codigo_usuario,
         pv_estado_bandeja, 
         SYSDATE,
         pv_observaciones,
         pd_fecha_precancelacion,  
         pv_razon_precancela,  
         pv_clase_poliza,  
         pn_codigo_socio,'N');
         
         IF pv_estado_bandeja IN ('N','A') THEN
          UPDATE CAPTA_CERTDEP_BANDEJA B SET B.PROCESADO = 'S' 
          WHERE  B.SECUENCIA_BANDEJA = LN_SEC_BANDEJA
          AND B.CODIGO_PLAZO = pn_codigo_plazo;
         END IF;  
         
         LN_SECUECIA_BANDEJA := LN_SEC_BANDEJA;
         
         
        EXCEPTION WHEN OTHERS THEN 
            pv_error:='... ' || sqlerrm;
            return;    
    END P_BANDEJA_PRECANCELACIONES;
      
end PK_CERTIFICADO_DEPOSITO;
/
