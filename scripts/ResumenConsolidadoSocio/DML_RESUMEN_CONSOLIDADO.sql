/*--------------------------------------------------------------------------------------------------------------------------
                                REGISTRO NUEVA OPCION EN EL MENU DE CRÉDITOS
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.sifv_opciones_del_sistema (
    codigo_opcion,
    descripcion,
    pertenece_a,
    orden,
    opcion_net,
    opcion_java,
    opcion_escritorio,
    nivel,
    esnuevocore
) VALUES (
    'RESUMEN_CONSOLIDADO',
    'Consolidado',
    'B',
    '250',
    'Mantenimiento/ResumenConsolidado.aspx',
    NULL,
    NULL,
    NULL,
    '0'
);

/*--------------------------------------------------------------------------------------------------------------------------
                                PARAMETRIZACION DEL NUEVO MENU POR ROLES
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('ANL_CRED', 'RESUMEN_CONSOLIDADO', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('OFC_SR', 'RESUMEN_CONSOLIDADO', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('DIR_NEG', 'RESUMEN_CONSOLIDADO', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('ASIS_NEG', 'RESUMEN_CONSOLIDADO', 'S', 1);

/*------------------------------------------------------------------------------------------------------------------------
                        PARAMETRIZACION TIPOS DOCUMENTOS PARA CR?DITOS (DIGITALIZACION DOCUMENTOS)
*------------------------------------------------------------------------------------------------------------------------*/
---1.- SE PARAMETRIZA DOCUMENTO CONSOLIDADO
INSERT INTO coopcrea.docu_tipos_documentos (
    codigo_documento,
    descripcion,
    dias_validez_docu,
    codigo_empresa,
    codigo_usuario
) VALUES (
    204,
    'CONSOLIDADO',
    365,
    1,
    65
);

/*------------------------------------------------------------------------------------------------------------------------
                        PARAMETRIZACION GRUPOS DE DOCUMENTOS, DIGTIALIZACION DOCUMENTOS
*------------------------------------------------------------------------------------------------------------------------*/
---1.- DOC CONSOLIDADO - SOCIO TITULAR
INSERT INTO docu_opciones_grupos_tipos_doc (
    codigo_opcion,
    codigo_subopcion,
    codigo_grupo,
    codigo_documento,
    codigo_empresa,
    codigo_usuario,
    orden
) VALUES (
    'D1_F_CRE_SOL',
    'SOLICITUD_CREDITO',
    3,
    204,
    1,
    65,
    59
);

---2.- DOC CONSOLIDADO - CONYUGE SOCIO TITULAR
INSERT INTO docu_opciones_grupos_tipos_doc (
    codigo_opcion,
    codigo_subopcion,
    codigo_grupo,
    codigo_documento,
    codigo_empresa,
    codigo_usuario,
    orden
) VALUES (
    'D1_F_CRE_SOL',
    'SOLICITUD_CREDITO',
    11,
    204,
    1,
    65,
    60
);

---3.- DOC CONSOLIDADO - SOCIO GARANTE UNO
INSERT INTO docu_opciones_grupos_tipos_doc (
    codigo_opcion,
    codigo_subopcion,
    codigo_grupo,
    codigo_documento,
    codigo_empresa,
    codigo_usuario,
    orden
) VALUES (
    'D1_F_CRE_SOL',
    'SOLICITUD_CREDITO',
    6,
    204,
    1,
    65,
    61
);

---4.- DOC CONSOLIDADO - CONYUGE SOCIO GARANTE UNO
INSERT INTO docu_opciones_grupos_tipos_doc (
    codigo_opcion,
    codigo_subopcion,
    codigo_grupo,
    codigo_documento,
    codigo_empresa,
    codigo_usuario,
    orden
) VALUES (
    'D1_F_CRE_SOL',
    'SOLICITUD_CREDITO',
    4,
    204,
    1,
    65,
    62
);