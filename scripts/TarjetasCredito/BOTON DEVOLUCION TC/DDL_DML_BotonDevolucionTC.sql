----------------------------------------------------------------------
-- Creado por: Ing. Adrian Carchipulla
-- Fecha creacion: 09-ENERO-2023
-- Descripcion: BOTON DEVOLUTIVA TARJETAS DE CREDITO Y TIPO DE PAGO 
----------------------------------------------------------------------

/*--------------------------------------------------------------------------------------------------------------------------
                                    SE AGREGA NUEVA OPCION EN EL MENU Tarjetas de Credito
*--------------------------------------------------------------------------------------------------------------------------*/
INSERT INTO coopcrea.sifv_opciones_del_sistema (
    codigo_opcion,
    descripcion,
    pertenece_a,
    orden,
    opcion_net,
    opcion_java,
    opcion_escritorio,
    nivel
) VALUES (
    'TAR_CRED_CAMBIO_TIPO_PAGO',
    'Cambio Tipo de Pago',
    '10',
    '561',
    'TarjetasCredito/ActualizacionTipoPagoTC.aspx',
    NULL,
    NULL,
    NULL
);

/*--------------------------------------------------------------------------------------------------------------------------
                                    Se agrega  nuevo a la tabla: tc_historico_tipo_pago_socio --Se ejecuta el 19/01/2023
*--------------------------------------------------------------------------------------------------------------------------*/

ALTER TABLE coopcrea.tc_historico_tipo_pago_socio ADD codigo_usuario NUMBER DEFAULT 3;
COMMENT ON COLUMN coopcrea.tc_historico_tipo_pago_socio.codigo_usuario IS 'Codigo de usuario que realiza el cambio';


/*--------------------------------------------------------------------------------------------------------------------------
                                    Se agrega  nuevo a la tabla: tc_estados_solicitud_tc
*--------------------------------------------------------------------------------------------------------------------------*/

/*ALTER TABLE coopcrea.tc_estados_solicitud_tc ADD env_bandeja_analista NUMBER DEFAULT 0;
COMMENT ON COLUMN COOPCREA.tc_estados_solicitud_tc.env_bandeja_analista  IS 'Identifica si la solicitud en estado R=Revision es enviado a la Bandeja del Analista';


ALTER TABLE coopcrea.tc_solicitud_tc ADD env_bandeja_analista NUMBER DEFAULT 0;
COMMENT ON COLUMN COOPCREA.tc_solicitud_tc.env_bandeja_analista  IS 'Identifica si la solicitud en estado R=Revision es enviado a la Bandeja del Analista';
*/


/*--------------------------------------------------------------------------------------------------------------------------
                                    Se agrega permisos a la opcion de Cambio Tipo de Pago
*--------------------------------------------------------------------------------------------------------------------------*/
---Coordinador de Servicios Electronicos
INSERT INTO coopcrea.sifv_permisos_x_rol (
    codigo_rol,
    codigo_opcion,
    tiene_permiso,
    codigo_empresa
) VALUES (
    'COOR_SE',
    'TAR_CRED_CAMBIO_TIPO_PAGO',
    'S',
    1
);

---Ejecutivo de Servicios Electronicos
INSERT INTO coopcrea.sifv_permisos_x_rol (
    codigo_rol,
    codigo_opcion,
    tiene_permiso,
    codigo_empresa
) VALUES (
    'EJE_SER_EL',
    'TAR_CRED_CAMBIO_TIPO_PAGO',
    'S',
    1
);

---Jefe de Agencia
/*INSERT INTO coopcrea.sifv_permisos_x_rol (
    codigo_rol,
    codigo_opcion,
    tiene_permiso,
    codigo_empresa
) VALUES (
    'JEF_AGEN',
    'TAR_CRED_CAMBIO_TIPO_PAGO',
    'S',
    1
);*/