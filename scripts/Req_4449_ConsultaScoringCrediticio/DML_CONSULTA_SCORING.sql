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
    'CONSULTA_SCORING',
    'Consulta de Scoring',
    'D',
    '202',
    'Credito/ConsultaScoringCrediticio.aspx',
    NULL,
    NULL,
    NULL,
    '0'
);

/*--------------------------------------------------------------------------------------------------------------------------
                                PARAMETRIZACION DEL NUEVO MENU POR ROLES
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('ANL_CRED', 'CONSULTA_SCORING', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('OFC_SR', 'CONSULTA_SCORING', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('DIR_NEG', 'CONSULTA_SCORING', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA)
VALUES('ASIS_NEG', 'CONSULTA_SCORING', 'S', 1);