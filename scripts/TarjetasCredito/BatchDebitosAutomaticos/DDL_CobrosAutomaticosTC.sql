select * from coopcrea.sifv_opciones_del_sistema where opcion_net is not null order by pertenece_a;

/*--------------------------------------------------------------------------------------------------------------------------
                                REGISTRO NUEVA OPCION EN EL MENU DE TARJETAS DE CRÉDITO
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
    'TAR_CRED_PARAMS_BATCH',
    'Parametrización Débito Automático',
    '10',
    '565',
    'TarjetasCredito/TCParametrizacionDebitoAutomatico.aspx',
    NULL,
    NULL,
    NULL,
    '0'
);

/*--------------------------------------------------------------------------------------------------------------------------
                                INSERT ROLES PARA EL NUEVO MENU
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('COOR_SE', 'TAR_CRED_PARAMS_BATCH', 'S', 1);

INSERT INTO COOPCREA.SIFV_PERMISOS_X_ROL (CODIGO_ROL, CODIGO_OPCION, TIENE_PERMISO, CODIGO_EMPRESA) VALUES('DIR_SER_EL', 'TAR_CRED_PARAMS_BATCH', 'S', 1);