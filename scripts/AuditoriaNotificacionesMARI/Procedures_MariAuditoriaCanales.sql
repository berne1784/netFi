-------------------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 27-MAYO-2022
-- Descripcion: Ejecución de Procedimientos, Auditoria para notificaciones MARI
-------------------------------------------------------------------------------

spool Procedures_MariAuditoriaCanales.log

/*--------------------------------------------------------------------------------------------------------------------------
                                                CREACION DE PK_MARI
*--------------------------------------------------------------------------------------------------------------------------*/

/*---------------------------------------------------------------------------------
*                         COOPCREA.PK_MARI DECLARACION
*---------------------------------------------------------------------------------*/

----Declaracion PK_MARI
CREATE OR REPLACE PACKAGE coopcrea.pk_mari AS
  -- Author  : ADRIAN CARCHIPULLA
  -- Created : 26-05-2022
    TYPE ref_cursor IS REF CURSOR;
    PROCEDURE p_mant_auditoria_mari (
        pv_opcion         IN OUT VARCHAR2, --GRABAR
        pn_codigo_canal   IN NUMBER, --CODIGO DEL CANAL
        pn_codigo_socio   IN NUMBER, --CODIGO DEL SOCIO
        pv_numero_celular IN VARCHAR2, --NUMERO DE CELULAR DEL SOCIO
        pv_solicitud      IN VARCHAR2, --JSON REQUEST
        pv_respuesta      IN VARCHAR2, --JSON RESPONSE
        pv_plantilla      IN VARCHAR2, --NOMBRE DE LA PLANTILLA
        pv_origen         IN VARCHAR2, --NOMBRE DEL PROCESO DESDE SE ENVIA LA NOTIFICACION,
        pv_estado         IN VARCHAR2, --ESTADO DE LA AUDITORIA EN=Enviado, NE=No enviado, SD=Sin datos, DE=Datos erroneos
        pv_error          OUT VARCHAR2 -- ERROR QUE DEVUELVE EL PAQUETE
    );
    
    --Para obtener el numero de celular por codigo_socio o numero de cedula
    PROCEDURE p_obtiene_numero_celular (
        pv_tipo_busqueda IN VARCHAR2, -- TIPO DE BUSQUEDA POR CODIGO DE SOCIO O NUMERO DE CEDULA
        pv_filtro        IN VARCHAR2, --VALOR A BUSCAR POR CODIGO DE SOCIO O NUMERO DE CEDULA
        c_datos          OUT ref_cursor, --CURSOR QUE DEVUELVE LOS DATOS DEL SOCIO
        pv_error         OUT VARCHAR2 --ERROR QUE DEVUELVE EL PAQUETE
    );

END pk_mari;


/*---------------------------------------------------------------------------------
*                   COOPCREA.PK_MARI BODY
*---------------------------------------------------------------------------------*/

CREATE OR REPLACE PACKAGE BODY coopcrea.pk_mari AS

 --===========================================================================
 --===========================================================================  
    PROCEDURE p_mant_auditoria_mari (
        pv_opcion         IN OUT VARCHAR2,
        pn_codigo_canal   IN NUMBER,
        pn_codigo_socio   IN NUMBER,
        pv_numero_celular IN VARCHAR2,
        pv_solicitud      IN VARCHAR2,
        pv_respuesta      IN VARCHAR2,
        pv_plantilla      IN VARCHAR2,
        pv_origen         IN VARCHAR2,
        pv_estado         IN VARCHAR2,
        pv_error          OUT VARCHAR2
    ) IS
        pn_codigo_mari_audit NUMBER := 0;
    BEGIN
        
    
    ---Se obtiene el codigo de la auditoria
        BEGIN
            SELECT
                MAX(codigo_mari_auditoria)
            INTO pn_codigo_mari_audit
            FROM
                coopcrea.audi_mari_canales;

        EXCEPTION
            WHEN OTHERS THEN
                pv_error := 'No se pudo obtener el siguiente codigo de la auditoria ' || sqlerrm;
                RETURN;
        END;

        IF pn_codigo_mari_audit IS NULL OR pn_codigo_mari_audit = 0 THEN
            pn_codigo_mari_audit := 1;
        ELSE
            pn_codigo_mari_audit := pn_codigo_mari_audit + 1;
        END IF;

        IF pv_opcion = 'I' THEN
            BEGIN
                INSERT INTO coopcrea.audi_mari_canales (
                    codigo_mari_auditoria,
                    fecha_sistema,
                    codigo_canal,
                    codigo_socio,
                    numero_celular,
                    codigo_empresa,
                    solicitud,
                    respuesta,
                    plantilla,
                    origen,
                    estado
                ) VALUES (
                    pn_codigo_mari_audit,
                    systimestamp,
                    pn_codigo_canal,
                    pn_codigo_socio,
                    pv_numero_celular,
                    1,
                    pv_solicitud,
                    pv_respuesta,
                    pv_plantilla,
                    pv_origen,
                    pv_estado
                );

            EXCEPTION
                WHEN OTHERS THEN
                    pv_error := 'Error al tratar de guardar la auditoria de MARI ' || sqlerrm;
                    RETURN;
            END;
        END IF;

    END p_mant_auditoria_mari;
    
 --===========================================================================
 --===========================================================================  
    PROCEDURE p_obtiene_numero_celular (
        pv_tipo_busqueda IN VARCHAR2,
        pv_filtro        IN VARCHAR2,
        c_datos          OUT ref_cursor,
        pv_error         OUT VARCHAR2
    ) IS
    BEGIN
        OPEN c_datos FOR SELECT
                             socios.codigo_socio,
                             socios.mcli_numero_id                                                      cedula,
                             decode(socios.sing_tipopersona, 1, mcli_nombres, socios.mcli_razon_social) nombre_socio,
                             snc.numero                                                                 celular,
                             snc.compania                                                               operadora
                         FROM
                                  socios socios
                             INNER JOIN socios_numeros_cel snc ON snc.codigo_socio = socios.codigo_socio
                                                                  AND snc.num_reg = 1
                         WHERE
                             (
                                 CASE
                                     WHEN pv_tipo_busqueda = 'CODIGO_SOCIO'
                                          AND socios.codigo_socio = pv_filtro THEN
                                         1
                                     WHEN pv_tipo_busqueda = 'CEDULA'
                                          AND socios.mcli_numero_id = pv_filtro THEN
                                         1
                                     ELSE
                                         0
                                 END
                             ) = 1;

    EXCEPTION
        WHEN OTHERS THEN
            pv_error := 'Error al obtener los datos del socio.' || sqlerrm;
    END p_obtiene_numero_celular;

END pk_mari;


prompt Done. 
spool off